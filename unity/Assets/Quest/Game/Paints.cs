using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Quest
{
    /// <summary>
    /// Turns Blender's material names, such as "Paint_1F8A70", into materials. This is the only place that
    /// knows about shaders, so it is the only code to change if the project moves to URP.
    /// </summary>
    public static class Paints
    {
        static readonly Dictionary<string, Material> made = new Dictionary<string, Material>();
        static readonly int ColorId = Shader.PropertyToID("_Color");

        public static void Clear() => made.Clear();

        public static Material Get(string name)
        {
            name = name.Split(' ', '.')[0];     // drop "(Instance)" and Blender's ".001"
            if (made.TryGetValue(name, out var found) && found) return found;
            int split = name.LastIndexOf('_');
            string kind = split < 0 ? name : name.Substring(0, split);
            if (split < 0 || !ColorUtility.TryParseHtmlString("#" + name.Substring(split + 1), out var colour)) colour = Color.magenta;
            return made[name] = Make(kind, colour);
        }

        static Material Make(string kind, Color colour)
        {
            bool flat = kind == "Flat" || kind == "Glass" || kind == "Beam";
            var m = new Material(Resources.Load<Shader>("Quest/Shaders/" + (flat ? "Flat" : "Solid")));
            if (kind == "Glass" || kind == "Beam")
            {
                colour.a = kind == "Glass" ? 0.32f : 0.16f;
                m.SetFloat("_Src", (float)BlendMode.SrcAlpha);
                m.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0);
                m.renderQueue = (int)RenderQueue.Transparent;
            }
            if (!flat)
            {
                m.SetFloat("_Shine", kind == "Paint" ? 0.55f : kind == "Metal" ? 0.7f : 0);
                m.SetFloat("_Glow", kind == "Glow" ? 0.45f : 0);
            }
            m.SetColor(ColorId, colour);
            return m;
        }

        /// <summary>Recolours one object without touching others that share its material.</summary>
        public static void Tint(Renderer r, Color? colour)
        {
            if (colour == null) { r.SetPropertyBlock(null); return; }
            var block = new MaterialPropertyBlock();
            block.SetColor(ColorId, colour.Value);
            r.SetPropertyBlock(block);
        }
    }
}
