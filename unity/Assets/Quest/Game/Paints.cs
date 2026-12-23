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
            bool lab = kind.StartsWith("Lab");
            if (lab) kind = kind.Substring(3);
            if (lab && (kind == "Clear" || kind == "Glass"))
            {
                var glass = new Material(Resources.Load<Shader>("Quest/Shaders/Glass"));
                glass.SetFloat("_Low", kind == "Clear" ? 0.07f : 0.35f);
                glass.SetFloat("_High", kind == "Clear" ? 0.62f : 0.8f);
                glass.SetColor(ColorId, colour);
                return glass;
            }
            bool flat = kind == "Flat" || kind == "Glass" || kind == "Beam";
            var m = new Material(Resources.Load<Shader>("Quest/Shaders/" + (flat ? "Flat" : "Solid")));
            if (kind == "Glass" || kind == "Beam")
            {
                colour.a = kind == "Glass" ? 0.32f : lab ? 0.4f : 0.16f;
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

        /// <summary>A surface the lab makes in code: wires, rays and liquids.</summary>
        public static Material Sheet(Color colour, bool bright)
        {
            var m = new Material(Resources.Load<Shader>("Quest/Shaders/" + (bright ? "Flat" : "Sheet")));
            Repaint(m, colour);
            return m;
        }

        public static void Repaint(Material m, Color colour)
        {
            bool see = colour.a < 0.995f;
            m.SetColor(ColorId, colour);
            m.SetFloat("_Src", (float)(see ? BlendMode.SrcAlpha : BlendMode.One));
            m.SetFloat("_Dst", (float)(see ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
            m.SetFloat("_ZWrite", see ? 0 : 1);
            m.renderQueue = (int)(see ? RenderQueue.Transparent : RenderQueue.Geometry);
        }

        /// <summary>Recolours and lights one part. A null colour keeps its own.</summary>
        public static void Tint(Renderer r, Color? colour, float glow)
        {
            if (colour == null && glow <= 0) { r.SetPropertyBlock(null); return; }
            var block = new MaterialPropertyBlock();
            if (colour is Color c) { c.a = r.sharedMaterial.GetColor(ColorId).a; block.SetColor(ColorId, c); }
            if (glow > 0) block.SetFloat("_Glow", glow);
            r.SetPropertyBlock(block);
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
