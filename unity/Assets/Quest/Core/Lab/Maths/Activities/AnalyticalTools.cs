using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What several activities of Analytical geometry need: exact roots, lines across the window, and marks for angles.</summary>
    static class AnalyticalTools
    {
        /// <summary>Space between two equations in the formula.</summary>
        public const string Apart = "\u00a0 \u00a0 \u00a0";
        /// <summary>A coordinate that a grip can have, as an exact fraction.</summary>
        public static Fraction Fr(double v) => new Fraction((long)Math.Round(v * 1000), 1000);
        public static Fraction Sq(Fraction a) => a * a;
        public static Fraction Far2(Fraction x1, Fraction y1, Fraction x2, Fraction y2) => Sq(x2 - x1) + Sq(y2 - y1);
        public static double Far(double x1, double y1, double x2, double y2) => Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));

        /// <summary>The root of a fraction in simplest form: 13/4 gives sqrt(13)/2, and 8 gives 2sqrt(2).</summary>
        public static string Root(Fraction n)
        {
            var (k, m) = Exact.Surd(n.Top * n.Low); if (n.Top == 0) return "0"; var out1 = new Fraction(k, n.Low);
            if (m == 1) return out1.ToString();
            string top = (out1.Top == 1 ? "" : out1.Top.ToString()) + $"sqrt({m})"; return out1.IsWhole ? top : $"({top})/{out1.Low}";
        }

        /// <summary>The equation of the line through two points: y = 2/3 x + 1, or x = 4.</summary>
        public static string Line(Fraction x1, Fraction y1, Fraction x2, Fraction y2)
        {
            if (x1 == x2) return $"x = {x1}"; var m = (y2 - y1) / (x2 - x1); return Line(m, y1 - m * x1);
        }
        public static string Line(Fraction m, Fraction c) => $"y = {Exact.Sum((m, "x"), (c, ""))}";
        /// <summary>ax + by + c = 0 with whole numbers, and a positive first number.</summary>
        public static string General(Fraction m, Fraction c)
        {
            long k = m.Low / Exact.Gcd(m.Low, c.Low) * c.Low; Fraction a = m * k, b = -k, d = c * k; if (a.Top < 0) { a = -a; b = -b; d = -d; }
            return $"{Exact.Sum((a, "x"), (b, "y"), (d, ""))} = 0";
        }

        /// <summary>The two points where the line through (x ; y) with this direction leaves the window.</summary>
        public static (double x, double y)[] Across(Plane p, double x, double y, double dx, double dy)
        {
            if (Math.Abs(dx) + Math.Abs(dy) < 1e-9) return new (double, double)[0]; double low = double.NegativeInfinity, high = double.PositiveInfinity;
            void Cut(double at, double d, double a, double b) { if (Math.Abs(d) < 1e-12) { if (at < a - 1e-9 || at > b + 1e-9) high = double.NegativeInfinity; return; } double s = (a - at) / d, t = (b - at) / d; low = Math.Max(low, Math.Min(s, t)); high = Math.Min(high, Math.Max(s, t)); }
            Cut(x, dx, p.X0, p.X1); Cut(y, dy, p.Y0, p.Y1);
            return low < high ? new[] { (x + dx * low, y + dy * low), (x + dx * high, y + dy * high) } : new (double, double)[0];
        }

        /// <summary>The angle of inclination of a direction, from 0° up to but not 180°.</summary>
        public static double Inclination(double dx, double dy) { double a = Math.Atan2(dy, dx) * 180 / Math.PI; if (a < 0) a += 180; return a >= 180 - 1e-9 ? 0 : a; }

        /// <summary>The small square of a right angle at (x ; y), between two directions.</summary>
        public static (double x, double y)[] Corner(double x, double y, double ux, double uy, double vx, double vy, double size)
        {
            double u = Math.Sqrt(ux * ux + uy * uy), v = Math.Sqrt(vx * vx + vy * vy); if (u < 1e-9 || v < 1e-9) return new (double, double)[0];
            ux *= size / u; uy *= size / u; vx *= size / v; vy *= size / v; return new[] { (x + ux, y + uy), (x + ux + vx, y + uy + vy), (x + vx, y + vy) };
        }

        /// <summary>Leans the view of a map on the ground a little, so that the learner sees that it is 3D. Call it after Fill.</summary>
        public static void Lean(Scene s, double pitch = 64) { s.Pitch = pitch; s.Distance *= 1.03; }

        /// <summary>Adds a known mistake, unless these values happen to make it the right answer.</summary>
        public static Question Known(this Question q, string code, string typed, string help)
        { if (q.Reply.Judge(typed).Is == Judged.Wrong && !q.Slips.Any(s => q.Reply.Same(typed, s.Typed()))) q.Slips.Add(new Slip { Code = code, Typed = () => typed, Help = help }); return q; }

        /// <summary>The gradient and y-intercept of the straight line that a learner typed as y = …, or null.</summary>
        public static (double m, double c)? Typed(Question q)
        {
            var side = q.Typed.Split('='); if (side.Length != 2) return null;
            try { var e = Expr.Read(side[1]); double c = e.At(_ => 0), m = e.At(_ => 1) - c; return Expr.Real(m) && Expr.Real(c) && Expr.Near(e.At(_ => 3), 3 * m + c) ? (m, c) : ((double, double)?)null; } catch (MathError) { return null; }
        }

        /// <summary>The distance from a point to the segment AB.</summary>
        public static double FromSegment(double x, double y, (double x, double y) a, (double x, double y) b)
        {
            double dx = b.x - a.x, dy = b.y - a.y, l = dx * dx + dy * dy, t = l < 1e-12 ? 0 : Math.Min(1, Math.Max(0, ((x - a.x) * dx + (y - a.y) * dy) / l));
            return Far(x, y, a.x + dx * t, a.y + dy * t);
        }
    }
}
