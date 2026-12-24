using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>A white board that stands in the scene and faces the viewer. Things on it are placed from its middle, in the scene's units.</summary>
    class AtpForcesBoard
    {
        readonly Scene scene;
        readonly V3 middle;
        readonly List<Shape> shapes = new List<Shape>();
        readonly List<Sign> signs = new List<Sign>();

        public AtpForcesBoard(Scene scene, V3 middle, double width, double height, double edge = 0.04)
        {
            this.scene = scene; this.middle = middle;
            var back = scene.Shape("334155", 1, true).Panel(width + 2 * edge, height + 2 * edge); back.At = middle + new V3(0, 0, 0.02);
            var white = scene.Shape("FFFFFF", 1, true).Panel(width, height); white.At = middle;
            shapes.Add(back); shapes.Add(white);
        }

        /// <summary>Where a point of the board is in the scene.</summary>
        public V3 At(double x, double y, double front = 0.03) => middle + new V3(x, y, -front);

        public Sign Words(string text, double x, double y, double size, string colour = "0F172A")
        { var p = At(x, y, 0.05); var s = scene.Label(text, p.X, p.Y, p.Z, size, colour); s.Floats = false; signs.Add(s); return s; }

        public Shape Line(string colour, double width, V3 from, V3 to)
        {
            V3 d = (to - from).Unit, n = new V3(-d.Y, d.X, 0) * (width / 2);
            var s = scene.Shape(colour, 1, true).Set(new[] { from - n, from + n, to + n, to - n }, new[] { 0, 1, 2, 0, 2, 3 });
            s.At = middle + new V3(0, 0, -0.02); shapes.Add(s); return s;
        }

        /// <summary>A round mark, such as the dot of a free-body diagram.</summary>
        public Shape Mark(string colour, double radius, double x, double y)
        {
            var p = new List<V3> { V3.Zero }; var tri = new List<int>(); const int n = 18;
            for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; p.Add(new V3(Math.Cos(a) * radius, Math.Sin(a) * radius, 0)); tri.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); }
            var s = scene.Shape(colour, 1, true).Set(p, tri); s.At = At(x, y, 0.06); shapes.Add(s); return s;
        }

        /// <summary>Shows or hides the board with its fixed words and lines. Arrows on it are the owner's.</summary>
        public void Show(bool on) { foreach (var s in shapes) s.Visible = on; foreach (var s in signs) s.Visible = on; }
    }

    /// <summary>An arrow for a force on a board. A short one is thin, so that its length stays true.</summary>
    class AtpForcesVector
    {
        public readonly Shape Shape;
        readonly double radius;
        V3 made;
        public AtpForcesVector(Scene scene, string colour, double radius) { Shape = scene.Shape(colour, 1, true); this.radius = radius; Shape.Visible = false; }
        public void Show(V3 from, V3 along, bool visible = true)
        {
            Shape.At = from; Shape.Visible = visible && along.Length > 0.03;
            if (!Shape.Visible || (along - made).Length < 0.008) return;
            made = along; Shape.Arrow(V3.Zero, along, Math.Min(radius, along.Length * 0.13));
        }
    }

    /// <summary>An arrow with its name beside it, for a force, a velocity or a momentum.</summary>
    class AtpForcesArrow
    {
        public readonly AtpForcesVector Arrow; public readonly Sign Name;
        public AtpForcesArrow(Scene scene, string name, string colour, string dark, double radius, double size)
        { Arrow = new AtpForcesVector(scene, colour, radius); Name = scene.Label(name, 0, 0, 0, size, dark); Name.Visible = false; }

        /// <summary>The name is placed from the arrow's end, or from its middle.</summary>
        public void Show(V3 from, V3 along, V3 name, bool visible = true, bool atMiddle = false)
        { Arrow.Show(from, along, visible); Name.Visible = Arrow.Shape.Visible; Name.At = from + along * (atMiddle ? 0.5 : 1) + name; }
        public void Hide() { Arrow.Shape.Visible = Name.Visible = false; }
    }
}
