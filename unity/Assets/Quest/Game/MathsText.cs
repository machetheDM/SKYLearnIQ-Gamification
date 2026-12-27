using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>
    /// A text that may have mathematics between ` signs. The words and the pieces of mathematics flow together and start a new
    /// line where they must. Core/Lab/Maths/Notation.cs lays the mathematics out, so that Unity and the browser agree.
    /// </summary>
    public class MathsText : VisualElement
    {
        readonly Label plain = new Label { enableRichText = true, pickingMode = PickingMode.Ignore };
        string text = ""; float built;

        public MathsText(string text = "")
        {
            pickingMode = PickingMode.Ignore; Add(plain); Text = text;
            RegisterCallback<GeometryChangedEvent>(_ => { if (Lab.Notation.Has(this.text) && Mathf.Abs(resolvedStyle.fontSize - built) > 0.1f) Build(); });
        }

        public string Text
        {
            get => text;
            set { value = value ?? ""; if (value == text) return; text = value; built = 0; Build(); }
        }

        void Build()
        {
            bool maths = Lab.Notation.Has(text);
            for (int i = childCount - 1; i >= 0; i--) if (this[i] != plain) RemoveAt(i);
            plain.style.display = DisplayStyle.Flex; style.flexDirection = FlexDirection.Column; style.flexWrap = Wrap.NoWrap;
            plain.text = maths ? Lab.Notation.Words(text) : Quest.Text.Tie(text);
            float size = panel == null ? 0 : resolvedStyle.fontSize;
            if (!maths || !(size > 1)) return;                  // until the size is known, plain characters stand here
            built = size; plain.style.display = DisplayStyle.None;
            style.flexDirection = FlexDirection.Row; style.flexWrap = Wrap.Wrap; style.alignItems = Align.Center;
            var parts = Lab.Notation.Split(text); bool space = false;
            for (int i = 0; i < parts.Length; i++)
            {
                if (i % 2 == 1) { foreach (var b in Lab.Notation.Lay(parts[i])) { Add(new Piece(b, size, space)); space = true; } space = false; continue; }
                foreach (var word in parts[i].Split(' '))
                {
                    if (word != "") { var l = new Label(word) { enableRichText = true, pickingMode = PickingMode.Ignore }; if (space) l.style.marginLeft = size * 0.22f; Add(l); }
                    space = true;
                }
                space = parts[i].EndsWith(" ");
            }
        }

        /// <summary>One piece of mathematics. Its middle is where the middle of a line of words is, so that both stand on one line of writing.</summary>
        class Piece : VisualElement
        {
            const float Middle = 0.4f;                          // the middle of a line of words, above the line of writing, in letter heights
            readonly Lab.MathBox box; readonly float size, half;

            public Piece(Lab.MathBox box, float size, bool space)
            {
                this.box = box; this.size = size; pickingMode = PickingMode.Ignore;
                half = Mathf.Max((float)box.Up - Middle, (float)box.Down + Middle, 0.6f) + 0.04f;
                style.width = (float)(box.Width + 0.06) * size; style.height = half * 2 * size; style.flexShrink = 0; if (space) style.marginLeft = size * 0.22f;
                foreach (var r in box.Runs)
                {
                    var l = new Label(r.Text) { enableRichText = false, pickingMode = PickingMode.Ignore };
                    l.style.position = Position.Absolute; l.style.whiteSpace = WhiteSpace.NoWrap; l.style.fontSize = (float)r.Size * size;
                    l.style.left = (float)r.X * size; l.style.top = (half + Middle - (float)(r.Y + Lab.MathBox.Ascent * r.Size)) * size;
                    if (r.Italic) l.style.unityFontStyleAndWeight = FontStyle.Italic;
                    if (r.Colour != null && ColorUtility.TryParseHtmlString("#" + r.Colour, out var c)) l.style.color = c;
                    Add(l);
                }
                if (box.Strokes.Count > 0) generateVisualContent += Paint;
            }

            void Paint(MeshGenerationContext context)
            {
                var corners = new List<Vertex>(); var triangles = new List<ushort>();
                foreach (var s in box.Strokes)
                {
                    Color ink = s.Colour != null && ColorUtility.TryParseHtmlString("#" + s.Colour, out var c) ? c : resolvedStyle.color;
                    Vector2 At(int i) => new Vector2((float)s.Points[i].x * size, (half + Middle - (float)s.Points[i].y) * size);
                    for (int i = 1; i < s.Points.Length; i++)
                    {
                        Vector2 a = At(i - 1), b = At(i), d = (b - a).normalized * ((float)s.Thick * size / 2), side = new Vector2(-d.y, d.x); int n = corners.Count;
                        foreach (var p in new[] { a - d - side, b + d - side, b + d + side, a - d + side }) corners.Add(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = ink });
                        foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) triangles.Add((ushort)(n + k));
                    }
                }
                var mesh = context.Allocate(corners.Count, triangles.Count); mesh.SetAllVertices(corners.ToArray()); mesh.SetAllIndices(triangles.ToArray());
            }
        }
    }
}
