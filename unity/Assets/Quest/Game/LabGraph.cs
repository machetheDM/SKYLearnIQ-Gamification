using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>Draws a lab graph. The axes and points are already worked out by Core/Lab/Graph.cs.</summary>
    public class LabGraph : VisualElement
    {
        const float Left = 48, Right = 14, Top = 8, Bottom = 24;
        readonly Label title = new Label(), up = new Label(), along = new Label();
        readonly VisualElement plot = new VisualElement(), marks = new VisualElement(), keys = new VisualElement();
        readonly List<Vertex> corners = new List<Vertex>();
        readonly List<ushort> triangles = new List<ushort>();
        Lab.Drawing drawing;
        string shown;

        public LabGraph()
        {
            AddToClassList("lab-graph");
            title.AddToClassList("small-title"); up.AddToClassList("note"); along.AddToClassList("along"); plot.AddToClassList("lab-plot"); keys.AddToClassList("keys");
            Add(title); Add(up); Add(plot); Add(along); Add(keys);
            marks.style.position = Position.Absolute; marks.style.left = marks.style.right = marks.style.top = marks.style.bottom = 0;
            plot.Add(marks);
            plot.generateVisualContent += Paint;
            plot.RegisterCallback<GeometryChangedEvent>(_ => { shown = null; Numbers(); });
        }

        public void Show(Lab.Drawing d)
        {
            drawing = d;
            title.text = d.Title == "" ? "Graph" : d.Title; up.text = d.Y; along.text = d.X;
            Numbers();
            plot.MarkDirtyRepaint();
        }

        Vector2 At(double x, double y)
        {
            var r = plot.contentRect;
            return new Vector2(Left + (float)x * (r.width - Left - Right), r.height - Bottom - (float)y * (r.height - Top - Bottom));
        }

        void Numbers()
        {
            if (drawing == null || !(plot.contentRect.width > 0)) return;
            var key = new System.Text.StringBuilder();
            foreach (var t in drawing.XTicks) key.Append(t.text).Append('|').Append(t.at.ToString("0.000"));
            foreach (var t in drawing.YTicks) key.Append(t.text).Append('/').Append(t.at.ToString("0.000"));
            foreach (var k in drawing.Keys) key.Append(k.name).Append(k.colour);
            if (shown == key.ToString()) return;
            shown = key.ToString();
            marks.Clear(); keys.Clear();
            foreach (var t in drawing.XTicks) Number(t.text, At(t.at, 0) + new Vector2(-30, 3), TextAnchor.UpperCenter, 60);
            foreach (var t in drawing.YTicks) Number(t.text, At(0, t.at) + new Vector2(-Left, -9), TextAnchor.UpperRight, Left - 6);
            if (drawing.Keys.Count < 2) return;
            foreach (var k in drawing.Keys)
            {
                var row = new VisualElement(); row.AddToClassList("key");
                var box = new VisualElement(); box.AddToClassList("key-box");
                ColorUtility.TryParseHtmlString("#" + k.colour, out var c); box.style.backgroundColor = c;
                row.Add(box); row.Add(new Label(k.name)); keys.Add(row);
            }
        }

        void Number(string text, Vector2 at, TextAnchor align, float width)
        {
            var l = new Label(text); l.AddToClassList("tick");
            l.style.left = at.x; l.style.top = at.y; l.style.width = width; l.style.unityTextAlign = align;
            marks.Add(l);
        }

        // ---- lines and points, as one mesh
        void Paint(MeshGenerationContext c)
        {
            if (drawing == null) return;
            corners.Clear(); triangles.Clear();
            Color grid = new Color32(0xCB, 0xD5, 0xE1, 255), ink = new Color32(0x0F, 0x17, 0x2A, 255);
            foreach (var t in drawing.XTicks) Line(At(t.at, 0), At(t.at, 1), 1, grid);
            foreach (var t in drawing.YTicks) Line(At(0, t.at), At(1, t.at), 1, grid);
            Line(At(0, 0), At(0, 1), 1.5f, ink); Line(At(0, 0), At(1, 0), 1.5f, ink);
            foreach (var l in drawing.Lines)
            {
                ColorUtility.TryParseHtmlString("#" + l.colour, out var tone);
                for (int i = 1; i < l.points.Count; i++) Line(At(l.points[i - 1].x, l.points[i - 1].y), At(l.points[i].x, l.points[i].y), 2, tone);
            }
            foreach (var m in drawing.Marks)
            {
                ColorUtility.TryParseHtmlString("#" + m.colour, out var tone);
                foreach (var p in m.points) Spot(At(p.x, p.y), 4, tone);
            }
            var mesh = c.Allocate(corners.Count, triangles.Count);
            mesh.SetAllVertices(corners.ToArray());
            mesh.SetAllIndices(triangles.ToArray());
        }

        void Corner(Vector2 p, Color tone) => corners.Add(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = tone });
        void Triangle(int a, int b, int c) { triangles.Add((ushort)a); triangles.Add((ushort)b); triangles.Add((ushort)c); }

        void Line(Vector2 a, Vector2 b, float width, Color tone)
        {
            if (corners.Count > 60000) return;
            var d = (b - a).normalized * (width / 2); var side = new Vector2(-d.y, d.x);
            int n = corners.Count;
            Corner(a - d - side, tone); Corner(b + d - side, tone); Corner(b + d + side, tone); Corner(a - d + side, tone);
            Triangle(n, n + 1, n + 2); Triangle(n, n + 2, n + 3);
        }

        void Spot(Vector2 at, float radius, Color tone)
        {
            if (corners.Count > 60000) return;
            int n = corners.Count;
            for (int i = 0; i < 10; i++) { float a = i * Mathf.PI / 5; Corner(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, tone); }
            for (int i = 2; i < 10; i++) Triangle(n, n + i - 1, n + i);
        }
    }
}
