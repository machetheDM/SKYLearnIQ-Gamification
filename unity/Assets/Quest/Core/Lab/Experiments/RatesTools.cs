using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Shapes and movements that the rates and equilibrium experiments share.</summary>
    static class RatesTools
    {
        public const double R = 8.31;               // J·K⁻¹·mol⁻¹
        public const double MolarVolume = 24.0;     // dm³·mol⁻¹ at 20 °C and 101,3 kPa

        /// <summary>How many times larger a rate or equilibrium constant is at T than at T0. Energy is in kJ·mol⁻¹.</summary>
        public static double Boost(double energy, double t, double t0) => Math.Exp(-energy * 1000 / R * (1 / t - 1 / t0));

        /// <summary>A number with a fixed count of decimals, as an instrument shows it.</summary>
        public static string Fix(double v, int places)
        {
            string s = Text.Num(v, places); int comma = s.IndexOf(',');
            if (places <= 0) return s;
            if (comma < 0) { s += ","; comma = s.Length - 1; }
            return s.PadRight(comma + 1 + places, '0');
        }

        public static double Smooth(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }

        /// <summary>Lifts something, carries it across and puts it down, as t goes from 0 to 1.</summary>
        public static V3 Carry(V3 from, V3 to, double t, double top)
        {
            double across = Smooth((t - 0.25) / 0.5), y = t < 0.5 ? from.Y + (top - from.Y) * Smooth(t / 0.35) : top + (to.Y - top) * Smooth((t - 0.65) / 0.35);
            return new V3(from.X + (to.X - from.X) * across, y, from.Z + (to.Z - from.Z) * across);
        }

        /// <summary>A rubber hose or pipe with rounded corners.</summary>
        public static Shape Hose(this Shape s, double radius, params V3[] path) => s.Tube(Rounded(path), radius);

        /// <summary>The same path with its corners rounded off.</summary>
        public static V3[] Rounded(params V3[] path)
        {
            var p = path.ToList();
            for (int round = 0; round < 3; round++)
            {
                var q = new List<V3> { p[0] };
                for (int i = 0; i + 1 < p.Count; i++) { if (i > 0) q.Add(V3.Lerp(p[i], p[i + 1], 0.25)); if (i + 2 < p.Count) q.Add(V3.Lerp(p[i], p[i + 1], 0.75)); }
                q.Add(p[p.Count - 1]); p = q;
            }
            return p.ToArray();
        }

        /// <summary>A block with its middle at the shape's At.</summary>
        public static Shape Block(this Shape s, double w, double h, double d)
        {
            var points = new List<V3>(); var tri = new List<int>();
            void Face(V3 n, V3 up)
            {
                var side = V3.Cross(up, n); int k = points.Count;
                V3 P(double a, double b) { var v = n + side * a + up * b; return new V3(v.X * w / 2, v.Y * h / 2, v.Z * d / 2); }
                points.AddRange(new[] { P(-1, -1), P(-1, 1), P(1, 1), P(1, -1) });
                tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
            }
            V3 x = new V3(1, 0, 0), y = V3.Up, z = new V3(0, 0, 1);
            Face(z * -1, y); Face(z, y); Face(x, y); Face(x * -1, y); Face(y, z); Face(y * -1, z);
            return s.Set(points, tri);
        }

        /// <summary>A round bar of gas or water lying along x, from the shape's At.</summary>
        public static Shape Rod(this Shape s, double radius, double length, int sides = 24)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var (x, r) in new[] { (0.0, 0.0), (0.0, radius), (length, radius), (length, 0.0) })
                for (int k = 0; k < sides; k++) { double a = 2 * Math.PI * k / sides; points.Add(new V3(x, Math.Cos(a) * r, Math.Sin(a) * r)); }
            for (int i = 1; i < 4; i++)
                for (int k = 0; k < sides; k++) { int q = (k + 1) % sides, n = i * sides; tri.AddRange(new[] { n + k - sides, n + q - sides, n + k, n + q - sides, n + q, n + k }); }
            return s.Set(points, tri);
        }

        /// <summary>A flat line that faces the viewer, for graphs on a WallScreen.</summary>
        public static Shape Ribbon(this Shape s, IList<V3> path, double width)
        {
            if (path.Count < 2) return s.Set(new V3[0], new int[0]);
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < path.Count; i++)
            {
                var d = (path[Math.Min(i + 1, path.Count - 1)] - path[Math.Max(i - 1, 0)]).Unit; var up = new V3(-d.Y, d.X, 0) * (width / 2);
                points.Add(path[i] - up); points.Add(path[i] + up);
                if (i > 0) { int n = i * 2; tri.AddRange(new[] { n - 2, n - 1, n + 1, n - 2, n + 1, n }); }
            }
            return s.Set(points, tri);
        }

        /// <summary>The area between a curve and a level, such as the shaded part of a distribution curve.</summary>
        public static Shape Area(this Shape s, IList<V3> top, double floor)
        {
            if (top.Count < 2) return s.Set(new V3[0], new int[0]);
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < top.Count; i++)
            {
                points.Add(new V3(top[i].X, floor, top[i].Z)); points.Add(top[i]);
                if (i > 0) { int n = i * 2; tri.AddRange(new[] { n - 2, n - 1, n + 1, n - 2, n + 1, n }); }
            }
            return s.Set(points, tri);
        }
    }

    /// <summary>Places graph points on the WallScreen model. Curves are children of the screen, in its own space.</summary>
    class ScreenPlot
    {
        readonly Prop screen; readonly Scene scene; readonly V3 origin, corner;
        public double MaxX = 1, MinX, MaxY = 1;
        public ScreenPlot(Scene scene, Prop screen) { this.scene = scene; this.screen = screen; origin = screen.Model.Anchors["Origin"]; corner = screen.Model.Anchors["Corner"]; }

        public V3 At(double x, double y, double lift = 0)
        {
            double a = Math.Min(1, Math.Max(0, (x - MinX) / (MaxX - MinX))), b = Math.Min(1.04, Math.Max(0, y / MaxY));
            return new V3(origin.X + (corner.X - origin.X) * a, origin.Y + (corner.Y - origin.Y) * b, origin.Z - lift);
        }
        public Shape Curve(string colour, double alpha = 1) { var s = scene.Shape(colour, alpha, true); s.Parent = screen; return s; }
        public Sign Text(string text, V3 at, double size, string colour = "334155") => Add(text, at, size, colour);
        Sign Add(string text, V3 at, double size, string colour)
        {
            var s = new Sign { Id = "p" + (scene.Signs.Count + 1), Text = text, At = at, Size = size, Colour = colour, Parent = screen };
            scene.Signs.Add(s); return s;
        }
        public Sign Label(string anchor, string text, double size = 0.17) => Add(text, screen.Model.Anchors[anchor], size, "334155");
    }
}
