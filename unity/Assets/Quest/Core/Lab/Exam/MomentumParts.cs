using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>
    /// The white board that the momentum problems draw graphs, bars and vectors on. It is 6 wide and 4,2 high. Everything on it
    /// is placed in the board's own units from its middle, or in the units of its graph with At.
    /// </summary>
    class MomentumBoard
    {
        public const double Left = -2.1, Right = 2.6, Bottom = -1.35, Top = 1.2, Front = -0.12;
        public readonly Prop Prop;
        readonly Scene scene;
        double x0, x1 = 1, y0, y1 = 1;

        public MomentumBoard(Scene scene, double x, double y, double z, double scale = 1, double turn = 0, bool legs = true)
        { this.scene = scene; Prop = scene.Add("MomentumBoard", x, y, z, turn); Prop.Scale = scale; Prop["Legs"].Visible = legs; }

        /// <summary>Draws axes that cross at x = x0 and y = 0. Name the axes as quantity (unit).</summary>
        public void Axes(string title, string x, string y, double x0, double x1, double y0, double y1)
        {
            this.x0 = x0; this.x1 = x1; this.y0 = y0; this.y1 = y1;
            Line("334155", 0.035, new V3(Left, Bottom, 0), new V3(Left, Top, 0)); Line("334155", 0.035, At(x0, 0), At(x1, 0));
            Words(title, 0.1, 1.82, 0.34); Words(y, Left + 1.05, 1.42, 0.27, "475569"); Words(x, 0.45, -1.82, 0.27, "475569");
        }
        public void TickX(double v, string text, bool below = true) { var p = At(v, 0); Line("334155", 0.03, p, p + new V3(0, below ? -0.1 : 0.1, 0)); Words(text, p.X, p.Y + (below ? -0.28 : 0.28), 0.28); }
        public void TickY(double v, string text) { var p = At(x0, v); Line("334155", 0.03, p, p + new V3(-0.1, 0, 0)); Words(text, Left - 0.45, p.Y, 0.28); }

        /// <summary>A point of the graph, on the board.</summary>
        public V3 At(double x, double y) => new V3(Left + (Right - Left) * (x - x0) / (x1 - x0), Bottom + (Top - Bottom) * (y - y0) / (y1 - y0), 0);

        public Sign Words(string text, double x, double y, double size, string colour = "0F172A")
        { var s = scene.Label(text, x, y, Front - 0.05, size, colour); s.Floats = false; s.Parent = Prop; return s; }

        public Shape Line(string colour, double width, params V3[] points) => Redraw(On(colour), width, points);
        public Shape Dashes(string colour, double width, V3 from, V3 to)
        {
            int n = Math.Max(1, (int)((to - from).Length / 0.2)); var s = On(colour); var p = new List<V3>();
            for (int i = 0; i < n; i++) { p.Add(V3.Lerp(from, to, (i + 0.1) / n)); p.Add(V3.Lerp(from, to, (i + 0.65) / n)); }
            return Draw(s, width, p, 2);
        }
        Shape On(string colour, double alpha = 1) { var s = scene.Shape(colour, alpha, true); s.Parent = Prop; s.At = new V3(0, 0, Front); return s; }

        /// <summary>A line through the points, in a shape that Line made.</summary>
        public static Shape Redraw(Shape s, double width, params V3[] points) => Draw(s, width, points, 1);
        static Shape Draw(Shape s, double width, IList<V3> points, int step)
        {
            var p = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i + 1 < points.Count; i += step)
            {
                V3 a = points[i], b = points[i + 1], d = (b - a).Unit, n = new V3(-d.Y, d.X, 0) * (width / 2), more = d * (width * 0.3); int k = p.Count;
                p.AddRange(new[] { a - more - n, a - more + n, b + more + n, b + more - n }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
            }
            return s.Set(p, tri);
        }

        /// <summary>A block of colour that Stretch gives a size. Its corner is at the bottom left.</summary>
        public Shape Bar(string colour, double alpha = 1)
        { var s = On(colour, alpha); return s.Set(new[] { new V3(0, 0, 0), new V3(0, 1, 0), new V3(1, 1, 0), new V3(1, 0, 0) }, new[] { 0, 1, 2, 0, 2, 3 }); }
        public static void Stretch(Shape bar, V3 from, V3 to, bool visible = true)
        {
            double w = Math.Abs(to.X - from.X), h = Math.Abs(to.Y - from.Y);
            bar.Visible = visible && w > 0.004 && h > 0.004; bar.At = new V3(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Front + 0.02); bar.Scale = new V3(Math.Max(w, 0.001), Math.Max(h, 0.001), 1);
        }

        /// <summary>A round mark. Move it with Put.</summary>
        public Shape Mark(string colour, double radius = 0.1)
        {
            var p = new List<V3> { V3.Zero }; var tri = new List<int>(); const int n = 16;
            for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; p.Add(new V3(Math.Cos(a) * radius, Math.Sin(a) * radius, 0)); tri.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); }
            return On(colour).Set(p, tri);
        }
        public static void Put(Shape mark, V3 at) => mark.At = new V3(at.X, at.Y, Front - 0.03);

        /// <summary>An arrow on the board. Show it from a point of the board.</summary>
        public VectorArrow Arrow(string colour, double radius = 0.06) { var a = new VectorArrow(scene, colour, radius); a.Shape.Parent = Prop; return a; }
    }

    /// <summary>An arrow with its name, for the forces and velocities in the scene.</summary>
    class MomentumArrow
    {
        public readonly VectorArrow Arrow; public readonly Sign Name;
        readonly double lift;
        public MomentumArrow(Scene scene, string name, string colour, string dark, double radius, double size)
        { Arrow = new VectorArrow(scene, colour, radius); Name = scene.Label(name, 0, 0, 0, size, dark); lift = size * 0.95 + radius * 2; }
        public void Show(V3 from, V3 along, bool visible = true)
        { Arrow.Show(from, along, visible); Name.Visible = Arrow.Shape.Visible; Name.At = from + along * 0.5 + new V3(0, lift, 0); }
    }

    static class MomentumRules
    {
        public const string Unit = "kg·m·s⁻¹";
        /// <summary>The words that the marking guidelines accept for the principle, with close wordings that lose marks.</summary>
        public static readonly string[] Conservation =
        {
            "The total linear momentum of an isolated system remains constant", "The linear momentum of an object always remains constant",
            "The total linear momentum of a system is equal to the net force on it", "The total kinetic energy of an isolated system remains constant"
        };
        public static List<Slip> ConservationSlips() => new List<Slip>
        {
            new Slip { Option = 1, Code = "one-object", Help = "The momentum of one object changes in a collision. Which momentum stays the same, and for which kind of system?" },
            new Slip { Option = 2, Code = "momentum-is-force", Help = "Momentum and force are different quantities. The principle says what happens to the total momentum." },
            new Slip { Option = 3, Code = "energy-for-momentum", Help = "This is about kinetic energy. The principle is about momentum." }
        };
    }
}
