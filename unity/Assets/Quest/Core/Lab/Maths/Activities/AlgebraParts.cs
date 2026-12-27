using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>Surfaces and ways of writing that several activities of the topic Algebra share.</summary>
    static class AlgebraParts
    {
        /// <summary>Many boxes in one surface, each from its lowest to its highest corner. The faces stay flat.</summary>
        public static Shape Boxes(this Shape s, IEnumerable<(V3 low, V3 high)> boxes)
        {
            var at = new List<V3>(); var tri = new List<int>();
            void Face(V3 a, V3 b, V3 c, V3 d) { int n = at.Count; at.AddRange(new[] { a, b, c, d }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            foreach (var (l, h) in boxes)
            {
                V3 P(int x, int y, int z) => new V3(x == 0 ? l.X : h.X, y == 0 ? l.Y : h.Y, z == 0 ? l.Z : h.Z);
                Face(P(0, 0, 0), P(0, 1, 0), P(1, 1, 0), P(1, 0, 0)); Face(P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), P(0, 0, 1));      // front and back
                Face(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0)); Face(P(0, 0, 1), P(0, 0, 0), P(1, 0, 0), P(1, 0, 1));      // top and bottom
                Face(P(0, 0, 1), P(0, 1, 1), P(0, 1, 0), P(0, 0, 0)); Face(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1));      // left and right
            }
            return s.Set(at, tri);
        }

        /// <summary>
        /// The space between two graphs, pulled out from z0 to z1: a front, a top, a bottom and the two ends. Its faces have their own corners, so that they stay flat.
        /// </summary>
        public static Shape Between(this Shape s, Func<double, double> under, Func<double, double> top, double from, double to, double z0, double z1, double[] places = null)
        {
            var at = new List<V3>(); var tri = new List<int>(); var xs = places ?? Places(from, to, 60); int steps = xs.Length - 1; from = xs[0]; to = xs[steps];
            void Strip(Func<double, V3> a, Func<double, V3> b) { int n = at.Count; foreach (double x in xs) { at.Add(a(x)); at.Add(b(x)); } for (int i = 0; i < steps; i++) { int k = n + 2 * i; tri.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); } }
            Strip(x => new V3(x, under(x), z0), x => new V3(x, top(x), z0)); Strip(x => new V3(x, top(x), z0), x => new V3(x, top(x), z1)); Strip(x => new V3(x, under(x), z1), x => new V3(x, under(x), z0));
            foreach (double x in new[] { from, to }) { int n = at.Count; at.AddRange(new[] { new V3(x, under(x), z0), new V3(x, top(x), z0), new V3(x, top(x), z1), new V3(x, under(x), z1) }); tri.AddRange(x == to ? new[] { n, n + 1, n + 2, n, n + 2, n + 3 } : new[] { n, n + 2, n + 1, n, n + 3, n + 2 }); }
            return s.Set(at, tri);
        }

        /// <summary>Only the top of such a space: the skin of grass or tar on it.</summary>
        public static Shape Skin(this Shape s, Func<double, double> top, double z0, double z1, double[] places)
        {
            var at = new List<V3>(); var tri = new List<int>(); foreach (double x in places) { at.Add(new V3(x, top(x), z0)); at.Add(new V3(x, top(x), z1)); }
            for (int i = 0; i + 1 < places.Length; i++) { int k = 2 * i; tri.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); }
            return s.Set(at, tri);
        }
        /// <summary>Places from one number to another, with the same steps between them.</summary>
        public static double[] Places(double from, double to, int steps) => Enumerable.Range(0, steps + 1).Select(i => from + (to - from) * i / steps).ToArray();
        /// <summary>ax^2 + bx + c with decimal commas, for numbers that change while the learner drags.</summary>
        public static string Quadratic(double a, double b, double c)
        {
            string s = a == 1 ? "x^2" : a == -1 ? "-x^2" : Num(a) + "x^2"; if (b != 0) s += (b < 0 ? " - " : " + ") + (Math.Abs(b) == 1 ? "" : Num(Math.Abs(b))) + "x";
            return c == 0 ? s : s + (c < 0 ? " - " : " + ") + Num(Math.Abs(c));
        }

        /// <summary>A factor such as (2x + 3), or 2x when there is nothing to add.</summary>
        public static string Bracket(int k, int add, string x = "x") => add == 0 ? Sum((k, x)) : $"({Sum((k, x), (add, ""))})";
        /// <summary>The product of two factors as a person writes it: (x + 2)(x + 3), x(x + 3) or x^2.</summary>
        public static string Product(string a, string b) => a == b ? a + "^2" : b[0] != '(' && a[0] == '(' ? b + a : a[0] != '(' && b[0] != '(' ? a + " * " + b : a + b;
        /// <summary>"1 strip" or "3 strips".</summary>
        public static string Count(int n, string one, string many = null) => $"{n} {(n == 1 ? one : many ?? one + "s")}";
        /// <summary>Two roots as an answer: x = -2 or x = 3. Equal roots are written once.</summary>
        public static string Roots(Fraction a, Fraction b) => a == b ? $"x = {a}" : a.Value < b.Value ? $"x = {a} or x = {b}" : $"x = {b} or x = {a}";
    }
}
