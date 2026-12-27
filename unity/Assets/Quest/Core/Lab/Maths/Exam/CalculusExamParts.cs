using System;
using System.Collections.Generic;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>Small helpers that the exam problems of the topic Calculus share.</summary>
    static class CalculusExamParts
    {
        public const string Lim = "lim_(h->0)";
        /// <summary>A limit of a fraction. The empty col( ; …) keeps lim on the line of the fraction.</summary>
        public static string LimOf(string top, string under) => $"{Lim} col( ; ({top})/({under}))";

        /// <summary>Where a line through (x ; y) with gradient m leaves the window of a plane.</summary>
        public static (double x, double y)[] Ends(this Plane p, double x, double y, double m)
        {
            double a = p.X0, b = p.X1; if (Math.Abs(m) > 1e-9) { double u = x + (p.Y0 - y) / m, v = x + (p.Y1 - y) / m; a = Math.Max(a, Math.Min(u, v)); b = Math.Min(b, Math.Max(u, v)); }
            return a < b ? new[] { (a, y + m * (a - x)), (b, y + m * (b - x)) } : new (double, double)[0];
        }

        /// <summary>What a learner typed after the last = sign, or null when it can't be read or has other letters in it.</summary>
        public static Expr Learners(string typed, params string[] letters)
        {
            try { var e = Expr.Read(After(typed)); return new HashSet<string>(e.Vars()).IsSubsetOf(letters) ? e : null; } catch (MathError) { return null; }
        }
        public static string After(string typed) => typed.Substring(typed.LastIndexOf('=') + 1).Trim();

        /// <summary>The expression as m x + c when it is a straight line in x, for answers that follow from a learner's own derivative.</summary>
        public static bool IsLine(Expr e, out double m, out double c)
        {
            c = e.At(_ => 0); m = e.At(_ => 1) - c; double far = e.At(_ => 7);
            return Expr.Real(c) && Expr.Real(m) && Expr.Real(far) && Math.Abs(far - (7 * m + c)) < 1e-9 * (1 + Math.Abs(far));
        }

        /// <summary>A number as a fraction with a small number below the line, or as a decimal when there is none.</summary>
        public static string Neat(double v) { for (int k = 1; k <= 60; k++) if (Math.Abs(v * k - Math.Round(v * k)) < 1e-9) return new Fraction((long)Math.Round(v * k), k).ToString(); return Num(v, 6); }

        /// <summary>The places between −20 and 20 where a function is 0 and changes its sign.</summary>
        public static List<double> Zeros(Func<double, double> f)
        {
            var all = new List<double>(); const double step = 0.0137;
            for (double a = -20; a < 20; a += step) if (f(a) > 0 != f(a + step) > 0) { double low = a, high = a + step; bool up = f(high) > 0; for (int i = 0; i < 50; i++) { double mid = (low + high) / 2; if (f(mid) > 0 == up) high = mid; else low = mid; } all.Add((low + high) / 2); }
            return all;
        }
    }

    /// <summary>Solid ground under a graph of a plane that stands upright: its front, and its top that runs back.</summary>
    class CalculusSolid
    {
        readonly Plane plane; readonly Shape front, top; string key = "";
        public CalculusSolid(Scene scene, Plane plane, string face, string upper) { this.plane = plane; front = scene.Shape(face, 1, true); top = scene.Shape(upper); }
        public void Colour(string face, string upper) { front.Colour = face; top.Colour = upper; }
        /// <summary>Name is anything that changes when the graph changes, so that nothing is built again without a reason.</summary>
        public void Draw(string name, Func<double, double> f, double from, double to, double back = 2.6)
        {
            string now = $"{name}|{from}|{to}"; if (now == key) return; key = now;
            double X(double x) => plane.Origin.X + x * plane.UnitX; double F(double at) => plane.Origin.Y + f((at - plane.Origin.X) / plane.UnitX) * plane.UnitY;
            double low = plane.Origin.Y, high = plane.Origin.Y + plane.Y1 * plane.UnitY; front.Front(F, X(from), X(to), low, high, 0.02, 80); top.Top(F, X(from), X(to), low, high, 0.02, back, 80);
        }
    }
}
