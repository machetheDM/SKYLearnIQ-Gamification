using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Many small blocks in one surface, such as the seats of a stadium. One surface is much lighter for a phone than many props.</summary>
    class PatternsMesh
    {
        readonly List<V3> points = new List<V3>(); readonly List<int> triangles = new List<int>();
        /// <summary>Applied to every corner, for blocks that are built in one place and drawn in another.</summary>
        public Func<V3, V3> To = p => p;

        static readonly V3[] Axis = { new V3(1, 0, 0), new V3(0, 1, 0), new V3(0, 0, 1) };

        /// <summary>A flat piece with four corners. Seen from outside they go round with the clock.</summary>
        void Quad(V3 a, V3 b, V3 c, V3 d)
        {
            int n = points.Count; points.AddRange(new[] { To(a), To(b), To(c), To(d) }); triangles.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
        }

        /// <summary>A block. Without its underside when nobody can see that.</summary>
        public PatternsMesh Box(V3 middle, V3 size, bool under = false)
        {
            V3 h = size * 0.5;
            for (int i = 0; i < 3; i++) foreach (int s in new[] { -1, 1 })
            {
                if (i == 1 && s < 0 && !under) continue;
                V3 u = Axis[(i + 1) % 3], v = Axis[(i + 2) % 3]; if (s < 0) (u, v) = (v, u);
                V3 P(int p, int q) { var k = Axis[i] * s + u * p + v * q; return middle + new V3(k.X * h.X, k.Y * h.Y, k.Z * h.Z); }
                Quad(P(-1, -1), P(1, -1), P(1, 1), P(-1, 1));
            }
            return this;
        }

        /// <summary>A flat tile with a sloping edge around its top, so that each tile can be seen and counted.</summary>
        public PatternsMesh Tile(V3 middle, V3 size, double edge)
        {
            double x = size.X / 2, y = size.Y / 2, z = size.Z / 2, e = edge;
            V3 P(double px, double py, double pz) => middle + new V3(px, py, pz);
            Quad(P(-x + e, y, -z + e), P(-x + e, y, z - e), P(x - e, y, z - e), P(x - e, y, -z + e));
            var low = new[] { (-x, -z), (-x, z), (x, z), (x, -z) }; var top = new[] { (-x + e, -z + e), (-x + e, z - e), (x - e, z - e), (x - e, -z + e) };
            for (int i = 0; i < 4; i++)
            {
                var (ax, az) = low[i]; var (bx, bz) = low[(i + 1) % 4]; var (cx, cz) = top[(i + 1) % 4]; var (dx, dz) = top[i];
                Quad(P(bx, y - e, bz), P(ax, y - e, az), P(dx, y, dz), P(cx, y, cz)); Quad(P(bx, -y, bz), P(ax, -y, az), P(ax, y - e, az), P(bx, y - e, bz));
            }
            return this;
        }

        /// <summary>A small person: a body that is narrow at the top, and a round head. At is between the feet.</summary>
        public PatternsMesh Pawn(V3 at, double high)
        {
            const int Sides = 7; var outline = new[] { (0.2, 0.0), (0.21, 0.12), (0.11, 0.62), (0.05, 0.68), (0.14, 0.76), (0.15, 0.86), (0.09, 0.97), (0.0, 1.0) }; int first = points.Count;
            foreach (var (r, y) in outline) for (int i = 0; i < Sides; i++) { double w = 2 * Math.PI * i / Sides; points.Add(To(at + new V3(r * Math.Sin(w), y, r * Math.Cos(w)) * high)); }
            for (int k = 0; k + 1 < outline.Length; k++) for (int i = 0; i < Sides; i++) { int p = first + k * Sides + i, q = first + k * Sides + (i + 1) % Sides; triangles.AddRange(new[] { p, q, q + Sides, p, q + Sides, p + Sides }); }
            return this;
        }

        public Shape Into(Shape shape) => shape.Set(points, triangles);
    }

    /// <summary>What the activities of the topic Patterns share.</summary>
    static class PatternsParts
    {
        // The same colours in every activity: the first term is red, the difference or ratio is blue, and the number of terms is green.
        public const string First = "DC2626", Change = "1D4ED8", Count = "047857", Amber = "F59E0B", Good = "10B981";
        // Lighter, for the dark strip of the formula.
        public const string InkFirst = "F87171", InkChange = "7DB4FF", InkCount = "4ADE9C", InkSum = "FBBF24";
        public static string Ink(string colour, object text) => $"col({colour} ; {text})";

        /// <summary>
        /// Moves the camera so that a piece of the scene fits on this screen, whatever its shape. Wide and high are its size as the
        /// camera sees it. The spaces around it are in points of the screen: the readings stand at the top and the formula at the bottom.
        /// </summary>
        public static void Frame(Scene s, V3 middle, double wide, double high, double yaw, double pitch, double top = 66, double bottom = 64, double left = 16, double right = 16)
        {
            double w = s.ScreenWide, h = s.ScreenHigh, unit = Math.Max(wide / Math.Max(60, w - left - right), high / Math.Max(60, h - top - bottom)), a = yaw * Math.PI / 180, b = pitch * Math.PI / 180;
            V3 up = new V3(-Math.Sin(a) * Math.Sin(b), Math.Cos(b), Math.Cos(a) * Math.Sin(b)), side = new V3(Math.Cos(a), 0, Math.Sin(a));
            var at = middle + up * ((top - bottom) / 2 * unit) + side * ((right - left) / 2 * unit);
            s.Look(at.X, at.Y, at.Z, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), yaw, pitch);
        }

        /// <summary>The first terms of a pattern as printed in the papers: 5 ; 8 ; 11 ; ...</summary>
        public static string Row(IEnumerable<string> terms, bool on = true) => string.Join(" ; ", terms) + (on ? " ; ..." : "");
        public static string Row(params Fraction[] terms) => Row(terms.Select(t => t.ToString()));
        /// <summary>A series with its signs: 5 + 8 - 11 + ...</summary>
        public static string Series(IEnumerable<Fraction> terms, bool on = true) => string.Concat(terms.Select((t, i) => i == 0 ? t.ToString() : t.Top < 0 ? $" - {-t}" : $" + {t}")) + (on ? " + ..." : "");

        /// <summary>A smooth start and a smooth stop, for t from 0 to 1.</summary>
        public static double Smooth(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }

        /// <summary>An answer with the keys that patterns need.</summary>
        public static Reply InN(string right, string letter = "n") { var r = Reply.Expression(right); r.Keys = new[] { letter, "^", "/", "(", ")", "−" }; r.Hint = $"in terms of {letter}"; return r; }
        public static Reply Whole(Func<string> right, string hint = "a whole number") { var r = Reply.Exact(right); r.Hint = hint; r.Keys = new[] { "/", "(", ")", "−" }; return r; }
        public static Reply Whole(long right, string hint = "a whole number") => Whole(() => right.ToString(), hint);
    }
}
