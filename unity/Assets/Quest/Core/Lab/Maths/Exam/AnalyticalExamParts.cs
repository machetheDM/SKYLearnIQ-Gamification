using System;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>What several exam problems about circles need: the two forms of the equation, and points that a learner typed.</summary>
    static class AnalyticalExamParts
    {
        /// <summary>x² + y² − 2ax − 2by + (a² + b² − r²) = 0</summary>
        public static string Expanded(Fraction a, Fraction b, Fraction r2) => $"{Sum((1, "x^2"), (1, "y^2"), (-2 * a, "x"), (-2 * b, "y"), (a * a + b * b - r2, ""))} = 0";
        /// <summary>(x − a)² + (y − b)² = r²</summary>
        public static string Centred(Fraction a, Fraction b, Fraction r2) => $"{Square("x", a)} + {Square("y", b)} = {r2}";
        public static string Square(string x, Fraction c) => c == 0 ? $"{x}^2" : $"({Shift(x, c)})^2";

        /// <summary>The point that the learner typed for an earlier question, if it was wrong and has whole coordinates.</summary>
        public static (int x, int y)? WrongPoint(Question q)
        {
            if (!q.Missed) return null; var part = q.Typed.Replace("−", "-").Trim().TrimStart('(').TrimEnd(')').Split(';'); if (part.Length != 2) return null;
            return Expr.TryValue(part[0], out double x) && Expr.TryValue(part[1], out double y) && Math.Abs(x) < 100 && Math.Abs(y) < 100 && x == Math.Round(x) && y == Math.Round(y) ? ((int)x, (int)y) : ((int, int)?)null;
        }
    }
}
