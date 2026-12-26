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

    /// <summary>The numbers u and w in h(x) = g(x + u) + w.</summary>
    static (double u, double w) FunctionsShift(string text)
    { var m = System.Text.RegularExpressions.Regex.Match(text, @"g\(x ([+-]) (\d+)\) ([+-]) (\d+)$"); double N(int i) => (m.Groups[i].Value == "-" ? -1 : 1) * double.Parse(m.Groups[i + 1].Value); return (N(1), N(3)); }
    /// <summary>Like AlgebraFollows, for a point with one right coordinate: it earns some marks, and the later answer still follows from it.</summary>
    static void FunctionsFollows(string id, int seed, string first, string wrong, string then, Func<Bench, string> typed) => FunctionsFollows(id, seed, first, _ => wrong, then, typed);
    static void FunctionsFollows(string id, int seed, string first, Func<Bench, string> wrong, string then, Func<Bench, string> typed)
    { var b = new Bench(id, seed); var p = b.Q(first); p.Type(wrong(b)); p.Type(wrong(b)); Is(p.Closed && p.Got < p.Marks, $"{id}: {wrong(b)} should not earn all the marks"); var q = b.Q(then); q.Type(typed(b)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"{id} seed {seed}: {typed(b)} should follow from {wrong(b)}, but {q.Feedback}"); }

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
                FunctionsFollows(id, seed, "Turning point of a parabola", b => $"({Notation.Split(b.Q("Turning point of a parabola").Reply.Model)[0].Trim('(').Split(';')[0]}; -30)", "Range of a parabola", _ => "y >= -30");
                AlgebraFollows(id, seed, "x-intercepts of a parabola", "x = -9 or x = 9", "Equation of a line through two points", b => { var c = NumbersIn(Notation.Split(((ExamProblem)b.E).Problem[1]).First(t => t.StartsWith("C("))); bool left = AlgebraAnswers(b.Q("x-intercepts of a parabola")).Max() < c.x; int a = left ? -9 : 9; return $"y = {Exact.Num(c.y, 6)}/({Exact.Num(c.x - a, 6)}) * (x - ({a}))"; });
            }
        });
        yield return ("exam-functions-hyperbola: the answers are right when the graph is searched", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-hyperbola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); string text = Notation.Split(e.Problem[0])[1]; var g = FunctionsRead(text); seen.Add(text);
                // Very far away and very near the path, the graph shows its asymptotes.
                var M = NumbersIn(Q("Asymptotes of a hyperbola").Reply.Model); Close(g(1e7), M.y, 1e-5, at + "y = q"); Is(Math.Abs(g(M.x + 1e-6)) > 1e5 && Math.Abs(g(M.x - 1e-6)) > 1e5, at + "x = p");
                var domain = NumberLine.Read(Q("Domain of a hyperbola").Reply.Model); for (int x = -12; x <= 12; x++) Is(domain.Has(x) == Expr.Real(g(x)), $"{at}the domain at {x}");
                var C = NumbersIn(Q("x-intercept of a hyperbola").Reply.Model); var zeros = FunctionsZeros(g); Is(zeros.Count == 1 && Math.Abs(zeros[0] - C.x) < 1e-6, at + "the x-intercept");
                var sign = Q("Where a hyperbola is above or below the x-axis"); bool under = sign.Ask.Contains("<="); AlgebraTruth(at, sign, x => { double y = g(x); return Expr.Real(y) && (under ? y <= 1e-9 : y >= -1e-9); }, -20, 20, 0.125);
                // The axis of symmetry: the mirror image of each point of the graph is on the graph too.
                var line = FunctionsRead(Q("Axis of symmetry of a hyperbola").Reply.Model); double c = line(0), m = line(1) - c; Is(Q("Axis of symmetry of a hyperbola").Ask.Contains(m > 0 ? "positive" : "negative"), at + "the gradient");
                foreach (double d in new[] { -5.3, -2.1, -0.7, 0.9, 1.7, 4.4 }) { double x = M.x + d, y = g(x), t = (x + m * (y - c)) / (1 + m * m); Close(g(2 * t - x), 2 * (m * t + c) - y, 1e-6, at + "the axis of symmetry"); }
                double best = double.MaxValue, near = 0; for (int i = 1; i <= 2400; i++) { double x = M.x + i / 200.0, f = (x - M.x) * (x - M.x) + (g(x) - M.y) * (g(x) - M.y); if (f < best) { best = f; near = x; } }
                var A = NumbersIn(Q("The point nearest to M").Reply.Model); Close(A.x, near, 1e-9, at + "A"); Close(A.y, g(near), 1e-9, at + "A");
                // h is worked out from g as the question writes it, and k as it is given.
                var move = Q("Asymptotes after a translation"); string h = Notation.Split(move.Ask)[1]; var (u, w) = FunctionsShift(h);
                var N = NumbersIn(move.Reply.Model); Close(g(1e7 + u) + w, N.y, 1e-5, at + "h far away"); Is(Math.Abs(g(N.x + 1e-6 + u)) > 1e5, at + "the asymptote of h");
                var mirror = Q("Which reflection keeps the asymptotes"); var k = FunctionsRead(Notation.Split(mirror.Ask)[1]);
                for (int i = 0; i < mirror.Options.Length; i++)
                {
                    string o = mirror.Options[i]; var parts = Notation.Split(o); string l = parts[1]; bool all = true;
                    foreach (double d in new[] { -3.3, -1.1, 1.3, 2.9 })
                    {
                        double x = M.x + d, y = g(x), X = x, Y = y; if (l == "x" && o.Contains("-axis")) Y = -y; else if (l == "y" && o.Contains("-axis")) X = -x; else if (l.StartsWith("x =")) X = 2 * FunctionsRead(l)(0) - x; else { var f = FunctionsRead(l); double n = f(0), s = f(1) - n, t = (x + s * (y - n)) / (1 + s * s); X = 2 * t - x; Y = 2 * (s * t + n) - y; }
                        if (Math.Abs(k(X) - Y) > 1e-6) all = false;
                    }
                    Is(all == mirror.Rights.Contains(i), $"{at}{o}");
                }
                if (seed > 40) continue;
                var tap = e.Scene.Props.First(q => q.Model.Name == "AnalyticalTap"); Close(tap.At.X, C.x - M.x, 1e-9, at + "the tap"); Is(e.Scene.Props.Count(q => q.Model.Name == "FunctionsExamAgapanthus") is > 40 and < 84, at + "flowers");
                foreach (var q in e.Scene.Props.Where(q => q.Model.Name == "FunctionsExamAgapanthus")) { double x = q.At.X + M.x, y = q.At.Z + M.y; Is(Enumerable.Range(-20, 41).Min(i => Math.Abs(g(x + i / 40.0) - y)) < 0.45, at + "flowers stand next to the graph"); }
                // The visitor goes from one part to the other with small steps, and back again.
                foreach (int way in new[] { -1, 1 }) { for (int i = 0; i < 80; i++) { var s = (LabSlider)e.Controls.First(z => z.Id == "x"); s.Set(s.Value + way * 0.25); } Close(((LabSlider)e.Controls.First(z => z.Id == "x")).Value, M.x + way * 8, 1e-9, at + "the visitor is stuck"); }
            }
            Is(seen.Count > 40, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-hyperbola: a wrong M or C still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-hyperbola", first = "Asymptotes of a hyperbola"; AlgebraFollows(id, seed, first, "(7 ; -8)", "Domain of a hyperbola", _ => "x != 7");
                AlgebraFollows(id, seed, first, "(7 ; -8)", "Axis of symmetry of a hyperbola", b => b.Q("Axis of symmetry of a hyperbola").Ask.Contains("positive") ? "y = x - 15" : "y = -x - 1");
                AlgebraFollows(id, seed, first, "(7 ; -8)", "Asymptotes after a translation", b => { var (u, w) = FunctionsShift(Notation.Split(b.Q("Asymptotes after a translation").Ask)[1]); return $"({7 - u} ; {-8 + w})"; });
                // C at (30 ; 0): the learner's own number and the right path are the ends of the answer.
                FunctionsFollows(id, seed, "x-intercept of a hyperbola", "(30 ; 0)", "Where a hyperbola is above or below the x-axis", b => { double p = NumbersIn(b.Q(first).Reply.Model).x; bool between = b.Q("Where a hyperbola is above or below the x-axis").Ask.Contains("<=") == NumbersIn(b.Q(first).Reply.Model).y > 0; return between ? $"{p} < x <= 30" : $"x < {p} or x >= 30"; });
            }
        });
    }
}
