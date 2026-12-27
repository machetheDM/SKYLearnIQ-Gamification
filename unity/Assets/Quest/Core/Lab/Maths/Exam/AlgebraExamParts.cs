using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>What the exam problems of the topic Algebra share: working by the quadratic formula, and marks that follow from an earlier answer.</summary>
    static class AlgebraExamParts
    {
        /// <summary>The answer that follows from the learner's own wrong answer to an earlier question, or null.</summary>
        public static Reply After(Question earlier, Func<string, Reply> make)
        {
            if (!earlier.Missed || earlier.Typed == "") return null;
            try { return make(earlier.Typed); } catch (MathError) { return null; } catch (ArithmeticException) { return null; }
        }

        /// <summary>The numbers in "x = 2 or x = -3", or in one value.</summary>
        public static double[] Values(string typed) => System.Text.RegularExpressions.Regex.Split(typed, @"\bor\b|\band\b|;")
            .Select(p => p.IndexOf('=') >= 0 ? p.Substring(p.LastIndexOf('=') + 1) : p).Select(p => Expr.Read(p).Value).ToArray();

        /// <summary>Flat tiles in one surface, each a shape without hollow sides that lies on the ground, with its corners from above against the clock. The faces stay flat.</summary>
        public static Shape Slabs(this Shape s, IEnumerable<V3[]> tiles, double high)
        {
            var at = new List<V3>(); var tri = new List<int>(); var up = new V3(0, high, 0);
            void Face(params V3[] c) { int n = at.Count; at.AddRange(c); for (int i = 1; i + 1 < c.Length; i++) tri.AddRange(new[] { n, n + i, n + i + 1 }); }
            foreach (var tile in tiles) { var c = tile.Reverse().ToArray(); Face(c.Select(v => v + up).ToArray()); for (int i = 0; i < c.Length; i++) { var a = c[i]; var b = c[(i + 1) % c.Length]; Face(b, b + up, a + up, a); } }
            return s.Set(at, tri);
        }

        public static double Delta(double a, double b, double c) => b * b - 4 * a * c;
        /// <summary>The two roots, the smaller one first.</summary>
        public static (double low, double high) Solve(double a, double b, double c) { double q = Math.Sqrt(Delta(a, b, c)), u = (-b - q) / (2 * a), v = (-b + q) / (2 * a); return (Math.Min(u, v), Math.Max(u, v)); }
        public static string Two(double x, double y) => $"x = {Fixed(Math.Min(x, y), 2)} or x = {Fixed(Math.Max(x, y), 2)}";

        /// <summary>The lines of a solution with the quadratic formula, as the marking guidelines have them.</summary>
        public static string[] ByFormula(int a, int b, int c)
        {
            var (x, y) = Solve(a, b, c);
            return new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", $"`x = (-{Sub(b)} +- sqrt({Sub(b)}^2 - 4({a})({c})))/(2({a}))`", $"`x = ({-b} +- sqrt({b * b - 4 * a * c}))/{2 * a}`", $"`x = {Fixed(x, 2)}` or `x = {Fixed(y, 2)}`" };
        }
        /// <summary>The usual mistakes with the formula: the sign of b, and 2a under the root only.</summary>
        public static Slip[] FormulaSlips(int a, int b, int c)
        {
            var (x, y) = Solve(a, b, c); double q = Math.Sqrt(Delta(a, b, c)) / (2 * a);
            return new[] { new Slip { Code = "sign-of-b", Typed = () => Two(-x, -y), Help = "The formula starts with `-b`. What is `b` in this equation?" }, new Slip { Code = "divided-root-only", Typed = () => Two(-b - q, -b + q), Help = "`2a` divides everything on top: `-b` too, and not only the root." } };
        }
    }
}
