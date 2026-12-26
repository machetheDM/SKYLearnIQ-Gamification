// Tests of the Mathematics exam problems of the topic Functions. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Reads f(x) = ... as a function that can be calculated.</summary>
    static Func<double, double> FunctionsRead(string text) { var e = Expr.Read(text.Substring(text.IndexOf('=') + 1)); return x => e.At(_ => x); }
    /// <summary>The places where a function changes its sign, found by a search.</summary>
    static List<double> FunctionsZeros(Func<double, double> f, double from = -30.0137, double to = 30, double step = 0.1)
    { var all = new List<double>(); for (double x = from; x < to; x += step) { double u = f(x), v = f(x + step); if (Expr.Real(u) && Expr.Real(v) && u * v < 0 && Math.Abs(u - v) < 40) all.Add(Seek(f, 0, x, x + step)); } return all; }

    public static IEnumerable<(string, Action)> MathsExamFunctions()
    {
        yield return ("exam-functions-line-parabola: the answers are right when the two graphs are searched", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-line-parabola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); double V(string c) => Expr.Read(Q(c).Reply.Model).Value;
                var f = FunctionsRead(Notation.Split(e.Problem[0])[1]); var C = NumbersIn(Notation.Split(e.Problem[1]).First(t => t.StartsWith("C("))); seen.Add(e.Problem[0] + e.Problem[1]);
                var roots = FunctionsZeros(f); var typed = AlgebraAnswers(Q("x-intercepts of a parabola")); Is(roots.Count == 2 && Math.Abs(roots[0] - typed[0]) < 1e-6 && Math.Abs(roots[1] - typed[1]) < 1e-6, at + "the x-intercepts");
                double low = double.MaxValue, place = 0; for (int i = -800; i <= 800; i++) if (f(i / 80.0) < low) { low = f(i / 80.0); place = i / 80.0; }
                var d = NumbersIn(Q("Turning point of a parabola").Reply.Model); Close(d.x, place, 1e-9, at + "D"); Close(d.y, low, 1e-9, at + "D");
                var range = NumberLine.Read(Q("Range of a parabola").Reply.Model); foreach (double y in new[] { low - 6, low - 0.3, low + 0.3, low + 11 }) Is(range.Has(y) == (FunctionsZeros(x => f(x) - y, step: 0.2).Count > 0), at + "the range"); Is(range.Has(low), at + "D belongs to the range");
                // The line goes through C and through the x-intercept of f that the picture calls A.
                var g = FunctionsRead(Q("Equation of a line through two points").Reply.Model); Close(g(C.x), C.y, 1e-9, at + "g at C"); Close(f(C.x), C.y, 1e-9, at + "C on f"); double A = FunctionsZeros(g)[0]; Is(roots.Any(r => Math.Abs(r - A) < 1e-6), at + "g at A"); Is(Math.Abs(A - C.x) > Math.Abs(roots.First(r => Math.Abs(r - A) > 1e-6) - C.x), at + "B lies between A and C");
                AlgebraTruth(at, Q("f(x) − g(x) > 0 from the graphs"), x => f(x) - g(x) > 1e-9);
                double most = Enumerable.Range(-1600, 3201).Max(i => g(i / 80.0) - f(i / 80.0)); Close(V("The longest vertical distance"), most, 1e-9, at + "PQ");
                double n = V("A line that is moved until it is a tangent"); Is(FunctionsZeros(x => f(x) - g(x) + n - 0.05).Count == 2 && FunctionsZeros(x => f(x) - g(x) + n + 0.05).Count == 0, at + "the tangent");
                var both = NumberLine.Read(Q("Roots when both graphs are shifted").Reply.Model); if (seed <= 60) for (double c = -9.75; c < 10; c += 1.5) { var r = FunctionsZeros(x => f(x + c) - g(x + c)); Is(r.Count == 2 && both.Has(c) == (r[0] < 0 && r[1] > 0), $"{at}c = {c}"); }
                if (seed > 25) continue;
                // The scene: the rider hangs on the line, and the lowered line meets the ground as often as the reading says.
                b.Q("x-intercepts of a parabola"); b.Pick("mode", "The cable, straight down").Set("n", n).Wait(0.1); Is(b.E.Readings.Any(r => r.Value() == "1"), at + "one place with the ground"); b.Set("n", n + 0.25).Wait(0.1); Is(b.E.Readings.Any(r => r.Value() == "0"), at + "no place");
            }
            Is(seen.Count > 25, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-line-parabola: a wrong line or a wrong PQ still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-line-parabola"; double MostOf(Func<double, double> f) => Enumerable.Range(-3000, 6001).Max(i => i / 900.0 + 9 - f(i / 300.0)); Func<double, double> F(Bench b) => FunctionsRead(Notation.Split(((ExamProblem)b.E).Problem[0])[1]);
                AlgebraFollows(id, seed, "Equation of a line through two points", "y = x/3 + 9", "The longest vertical distance", b => Exact.Num(MostOf(F(b)), 2));
                AlgebraFollows(id, seed, "The longest vertical distance", "3", "A line that is moved until it is a tangent", _ => "3");
                AlgebraFollows(id, seed, "Turning point of a parabola", "(7 ; -30)", "Range of a parabola", _ => "y >= -30");
                AlgebraFollows(id, seed, "x-intercepts of a parabola", "x = -9 or x = 9", "Equation of a line through two points", b => { var c = NumbersIn(Notation.Split(((ExamProblem)b.E).Problem[1]).First(t => t.StartsWith("C("))); bool left = AlgebraAnswers(b.Q("x-intercepts of a parabola")).Max() < c.x; int a = left ? -9 : 9; return $"y = {Exact.Num(c.y, 6)}/({Exact.Num(c.x - a, 6)}) * (x - ({a}))"; });
            }
        });
    }
}
