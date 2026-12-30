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

    /// <summary>A known mistake must never be marked as right, whatever the numbers are.</summary>
    static void FunctionsSlips(Experiment e, string at)
    { foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips.Where(s => s.Typed != null)) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}{q.Number}: the slip {s.Code} ({s.Typed()}) is right"); }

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
        yield return ("exam-functions-hyperbola-line: the answers are right when the map is searched", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-hyperbola-line", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); var given = Notation.Split(e.Problem[1]); var f = FunctionsRead(Notation.Split(Q("Equation of a hyperbola from its intercepts").Ask)[3]); var g = FunctionsRead(Notation.Split(e.Problem[2])[1]);
                var K = NumbersIn(given.First(t => t.StartsWith("K("))); var N = NumbersIn(given.First(t => t.StartsWith("N("))); double p = FunctionsRead(given.First(t => t.Contains("!=")).Replace("!=", "="))(0); seen.Add(e.Problem[1] + Q("A line that misses a hyperbola").Ask);
                Close(f(K.x), 0, 1e-9, at + "K"); Close(K.y, 0, 1e-9, at + "K"); Close(f(0), N.y, 1e-9, at + "N"); Close(N.x, 0, 1e-9, at + "N"); Is(!Expr.Real(f(p)) || Math.Abs(f(p + 1e-7)) > 1e5, at + "the domain"); FunctionsSlips(e, at); Close(g(K.x), 0, 1e-9, at + "g goes through K");
                // The equation has only one a and one q: they come from K and N with Cramer's rule.
                double q = f(1e8), det = 1 / (K.x - p) + 1 / p, a = -N.y / det; Close(a, (f(p + 1) - q), 1e-5, at + "a"); Close(-a / (K.x - p), q, 1e-5, at + "q");
                var range = NumberLine.Read(Q("Range of a hyperbola").Reply.Model.Replace("y", "x")); for (int y = -9; y <= 9; y++) Is(range.Has(y) == (FunctionsZeros(x => (f(x) - y) * (x - p), -60.0137, 60).Count == 1), $"{at}the range at {y}");
                // The shifted line: the mirror image of every point of f is on f, and so is the image of K.
                var shift = Q("A line shifted to an axis of symmetry"); var line = FunctionsRead(Notation.Split(shift.Ask)[1]); double t = AlgebraAnswer(shift) * (shift.Ask.Contains("units up") ? 1 : -1), c = line(0) + t, m = line(1) - line(0); Is(AlgebraAnswer(shift) > 0 && Math.Abs(Math.Abs(m) - 1) < 1e-12, at + "t");
                (double x, double y) Image(double x, double y) { double r = (x + m * (y - c)) / 2; return (2 * r - x, 2 * (m * r + c) - y); }
                foreach (double d in new[] { -5.3, -2.1, -0.7, 0.9, 1.7, 4.4 }) { var i = Image(p + d, f(p + d)); Close(f(i.x), i.y, 1e-6, at + "the axis of symmetry"); }
                var image = NumbersIn(Q("Reflection in an axis of symmetry").Reply.Model); var own = Image(K.x, 0); Close(image.x, own.x, 1e-9, at + "K'"); Close(image.y, own.y, 1e-9, at + "K'"); Close(f(image.x), image.y, 1e-9, at + "K' is on f");
                var half = Q("An inequality read from a hyperbola"); string text = Notation.Split(half.Ask).First(w => w.Contains("=") && w.Contains("/")); bool more = text.Contains(">="); var sides = text.Split(new[] { more ? ">=" : "<=" }, StringSplitOptions.None); var left = Expr.Read(sides[0]); double right = Expr.Read(sides[1]).Value;
                AlgebraTruth(at, half, x => { double y = left.At(_ => x); return Expr.Real(y) && (more ? y >= right - 1e-9 : y <= right + 1e-9); });
                AlgebraTruth(at, Q("f(x) + g(x) ≥ 0 from the graphs"), x => { double y = f(x) + g(x); return Expr.Real(y) && y >= -1e-9; });
                // The new road: count the places where it meets the banks.
                var miss = Q("A line that misses a hyperbola"); string way = Notation.Split(miss.Ask).First(w => w.StartsWith("y =")).Replace("+ k", ""); double slope = FunctionsRead(way)(1); var dry = NumberLine.Read(miss.Reply.Model.Replace("k", "x")); double low = dry.Pieces[0].Low, high = dry.Pieces[0].High; Is(dry.Pieces.Count == 1 && !dry.Has(low) && !dry.Has(high), at + "the ends are left out");
                int Cuts(double k) => FunctionsZeros(x => (f(x) - slope * x - k) * (x - p), -100.0137, 100, 0.05).Count;
                foreach (double k in new[] { low - 3, low - 0.3, high + 0.3, high + 3 }) Is(Cuts(k) == 2, $"{at}k = {k} should cut a bank twice"); foreach (double k in new[] { low + 0.05, (low + high) / 2, high - 0.05 }) Is(Cuts(k) == 0, $"{at}k = {k} should miss the banks");
                if (seed > 40) continue;
                b.Pick("mode", "The new road"); foreach (var (k, n) in new[] { (low, "1"), (high, "1"), (low + 0.5, "0"), (high + 0.5, "2") }) { b.Set("k", k).Wait(0.04); Is(b.Read("Road meets `f`") == n, $"{at}the reading for k = {k}"); }
                foreach (var s in e.Scene.Props.Where(s => s.Model.Name is "AlgebraExamReeds" or "FunctionsExamCrane")) { double x = s.At.X + p, y = s.At.Z + q; Is((f(x) - q) * (y - f(x)) > 0, at + "reeds and cranes stand in the water"); }
                b.Pick("mode", "The ranger, along the bank"); foreach (int step in new[] { -1, 1 }) { var s = (LabSlider)e.Controls.First(z => z.Id == "x"); for (int i = 0; i < 80; i++) s.Set(s.Value + step * 0.25); Close(s.Value, p + step * 8, 1e-9, at + "the ranger is stuck"); }
            }
            Is(seen.Count > 45, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-hyperbola-line: a wrong t still earns the marks for K'", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-functions-hyperbola-line", seed, "A line shifted to an axis of symmetry", "t = 13", "Reflection in an axis of symmetry", b =>
            {
                var shift = b.Q("A line shifted to an axis of symmetry"); var line = FunctionsRead(Notation.Split(shift.Ask)[1]); double c = line(0) + (shift.Ask.Contains("units up") ? 13 : -13), x = NumbersIn(Notation.Split(((ExamProblem)b.E).Problem[1]).First(t => t.StartsWith("K("))).x;
                return line(1) > line(0) ? $"({-c} ; {x + c})" : $"({c} ; {c - x})";
            });
        });
        yield return ("exam-functions-hyperbola: the third bed has the asymptotes of g and passes through its y-intercept, and each slip is wrong", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("exam-functions-hyperbola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr g = Expr.Read(Notation.Split(e.Problem[0])[1].Split('=')[1]);
                var q = b.Q("Equation of a hyperbola from its asymptotes and a point"); var r = Expr.Read(q.Reply.Model.Split('=')[1]); var y0 = NumbersList(Notation.Split(q.Ask)[5]);
                Close(r.At(_ => 0), y0[1], 1e-9, at + "the y-intercept"); foreach (double x in new[] { 1e6, -1e6 }) Close(r.At(_ => x), g.At(_ => x), 1e-4, at + "the same horizontal asymptote");
                double pole = Expr.Read(e.Questions[0].Reply.Model.Trim('(', ')').Split(';')[0]).Value; Is(Math.Abs(r.At(_ => pole + 1e-7)) > 1e5, at + "the same vertical asymptote");
                Is(Math.Abs(r.At(_ => 1.37) - g.At(_ => 1.37)) > 1e-6, at + "a different graph from g");
                foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code + " is wrong");
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
            }
        });
        yield return ("exam-functions-exponential-parabola: the answers are right when the graphs are searched", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-exponential-parabola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); var second = Notation.Split(e.Problem[1]); var f = FunctionsRead(Notation.Split(e.Problem[0])[1]); seen.Add(string.Join(" ", e.Problem)); FunctionsSlips(e, at);
                string domain = second.First(t => t.Contains("<= x <")), model = Q("Equation of an exponential graph from its asymptote").Reply.Model; var ends = domain.Split(new[] { "<=", "<" }, StringSplitOptions.None); double from = Expr.Read(ends[0]).Value, to = Expr.Read(ends[2]).Value, pillar = Expr.Read(Notation.Split(e.Problem[2]).First(t => t.StartsWith("DT =")).Split('=')[1]).Value;
                double top = double.MinValue, place = 0; for (int i = -1600; i <= 1600; i++) if (f(i / 160.0) > top + 1e-12) { top = f(i / 160.0); place = i / 160.0; }
                var D = NumbersIn(Q("Turning point of the arch").Reply.Model); Close(D.x, place, 1e-9, at + "D"); Close(D.y, top, 1e-9, at + "D");
                AlgebraTruth(at, Q("Where the arch increases"), x => f(x + 1e-6) > f(x) + 1e-12);
                var two = NumberLine.Read(Q("f(x) = k with two positive roots").Reply.Model.Replace("k", "x")); var never = NumberLine.Read(Q("f(x) − k is always negative").Reply.Model.Replace("k", "x"));
                for (double k = -3.0625; k < 12; k += 0.625) { var r = FunctionsZeros(x => f(x) - k, -14.0137, 14); Is(two.Has(k) == (r.Count == 2 && r[0] > 0), $"{at}two positive roots for k = {k}"); Is(never.Has(k) == (r.Count == 0 && f(0) < k), $"{at}always negative for k = {k}"); }
                Is(!two.Has(f(0)) && !two.Has(top) && !never.Has(top) && two.Has(f(0) + 0.01) && two.Has(top - 0.01) && never.Has(top + 0.01), at + "the ends for k");
                // The slide: it has the form that the problem gives, its asymptote is as high as D, and the pillar is as long as the problem says.
                var g = FunctionsRead(model); double steps = (g(1) - g(2)) / (g(0) - g(1)); string given = second.First(t => t.StartsWith("g(x) =")); Close(steps, Expr.Read(given.Substring(given.IndexOf("* (") + 2).Split(new[] { "^x" }, StringSplitOptions.None)[0]).Value, 1e-9, at + "the base"); Close(g(60), top, 1e-9, at + "the asymptote"); Close(g(place) - top, pillar, 1e-9, at + "DT");
                var range = NumberLine.Read(Q("Range when the domain has ends").Reply.Model.Replace("y", "x")); double most = double.MinValue, least = double.MaxValue; for (int i = 0; i < 4000; i++) { double y = g(from + (to - from) * i / 4000); most = Math.Max(most, y); least = Math.Min(least, y); Is(range.Has(y - 1e-9), at + "every height of the slide is in the range"); }
                Is(range.Pieces.Count == 1 && !range.Has(most + 1e-4) && !range.Has(g(to)) && Math.Abs(range.Pieces[0].Low - least) < 0.01 && Math.Abs(range.Pieces[0].High - most) < 1e-9 && range.Has(range.Pieces[0].High), at + "the range");
                var always = NumberLine.Read(Q("g(x) − k is always positive").Reply.Model.Replace("k", "x")); foreach (double k in new[] { top - 5, top - 0.01, top, top + 0.01, g(to), top + 3 }) Is(always.Has(k) == Enumerable.Range(-30, 61).All(i => g(i) > k), $"{at}g(x) − k for k = {k}");
                if (seed > 40) continue;
                b.Pick("mode", "A rope at the height `k`"); foreach (var (k, n) in new[] { (top, "1"), (top - 0.25, "2"), (top + 0.25, "0") }) { b.Set("k", k).Wait(0.04); Is(b.Read("Rope meets `f`") == n, $"{at}the reading for k = {k}"); }
                // The child sits on the slide from the first point to the last one, and never touches the arch.
                b.Pick("mode", "The child on the slide"); var plane = e.Scene.Planes[0]; var child = e.Scene.Props.First(p => p.Model.Name == "FunctionsExamTube"); for (double x = from; x <= to; x += 0.5) { b.Set("x", x).Wait(0.02); var here = plane.Of(child.At); Close(here.x, x, 1e-9, at + "the child"); Close(here.y, g(x), 0.1, at + "the child"); Is(g(x) > f(x) + 0.05, at + "the slide goes through the arch"); }
            }
            Is(seen.Count > 45, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-exponential-parabola: the beam touches the arch where the gradient of the arch is the gradient of the beam", () =>
        {
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("exam-functions-exponential-parabola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr of = Expr.Read(Notation.Split(e.Problem[0])[1].Split('=')[1]); double F(double x) => of.At(_ => x);
                var q = b.Q("The point on a parabola with a given gradient"); double m = Expr.Read(Notation.Split(q.Ask)[1]).Value; var p = NumbersList(q.Reply.Model);
                Close((F(p[0] + 1e-5) - F(p[0] - 1e-5)) / 2e-5, m, 1e-6, at + "the gradient there"); Close(F(p[0]), p[1], 1e-9, at + "on the arch"); Is(p[1] > 0, at + "above the ground");
                foreach (var slip in q.Slips) { q.Type(slip.Typed()); Is(!q.Closed || q.Got < q.Marks, at + slip.Code); b = new Bench("exam-functions-exponential-parabola", seed); q = b.Q("The point on a parabola with a given gradient"); }
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
            }
        });
        yield return ("exam-functions-exponential-parabola: g(x) is at least g(0) exactly on the part of the slide that the answer gives", () =>
        {
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("exam-functions-exponential-parabola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: ";
                var g = Expr.Read(b.Q("Equation of an exponential graph from its asymptote").Reply.Model.Split('=')[1]); var q = b.Q("An exponential inequality read from the graph");
                double level = Expr.Read(Notation.Split(q.Ask)[3].Split(new[] { ">=" }, StringSplitOptions.None)[1]).Value; var ends = NumbersList(Notation.Split(e.Problem[1])[3]); var line = NumberLine.Read(q.Reply.Model);
                for (int i = (int)Math.Round(ends[0] * 100); i < ends[1] * 100; i++) { double x = i / 100.0; Is(line.Has(x) == (g.At(_ => x) >= level - 1e-9), $"{at}x = {x}"); }
                foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code + " is wrong");
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
            }
        });
        yield return ("exam-functions-exponential-parabola: a wrong D or a wrong equation still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-exponential-parabola", first = "Turning point of the arch", g = "Equation of an exponential graph from its asymptote"; AlgebraFollows(id, seed, first, "(5 ; 11)", "Where the arch increases", _ => "x < 5"); AlgebraFollows(id, seed, first, "(5 ; 11)", "f(x) − k is always negative", _ => "k > 11");
                AlgebraFollows(id, seed, first, "(5 ; 11)", "f(x) = k with two positive roots", b => $"{Exact.Num(FunctionsRead(Notation.Split(((ExamProblem)b.E).Problem[0])[1])(0))} < k < 11");
                AlgebraFollows(id, seed, first, "(5 ; 11)", g, b => { var p = ((ExamProblem)b.E).Problem; string low = new[] { "(1/2)", "(1/3)", "(2/3)" }.First(t => p[1].Contains(t + "^x")); return $"y = ({Notation.Split(p[2]).First(t => t.StartsWith("DT =")).Split('=')[1].Trim()}) * {low}^(x - 5) + 11"; });
                AlgebraFollows(id, seed, g, "y = 2^x + 20", "Range when the domain has ends", b => { var n = Notation.Split(((ExamProblem)b.E).Problem[1]).First(t => t.Contains("<= x <")).Split(new[] { "<=", "<" }, StringSplitOptions.None); return $"2^({n[0]}) + 20 <= y < 2^({n[2]}) + 20"; });
                AlgebraFollows(id, seed, g, "y = 3 * (1/2)^x + 20", "g(x) − k is always positive", _ => "k <= 20");
            }
        });
        yield return ("exam-functions-parabola-hyperbola: the answers are right when the two graphs are searched", () =>
        {
            var seen = new HashSet<string>(); var shapes = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-parabola-hyperbola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); var g = FunctionsRead(Notation.Split(e.Problem[0]).First(t => t.StartsWith("g(x) ="))); FunctionsSlips(e, at); seen.Add(e.Problem[0] + e.Problem[1]);
                var D = NumbersIn(Notation.Split(e.Problem[1]).First(t => t.StartsWith("D("))); var f = FunctionsRead(Q("Equation of a parabola from its turning point").Reply.Model); bool left = e.Problem[2].Contains("to the left of P"); Is(left != e.Problem[2].Contains("to the right of P"), at + "the side of M");
                // The asymptotes, far away and very near, and the turning point, by a search. They must be the same point P.
                double q = Math.Round(g(1e8), 5), p = Enumerable.Range(-9, 19).First(i => !Expr.Real(g(i)) || Math.Abs(g(i + 1e-7)) > 1e5); double best = 0, place = 0; int way = f(p) > f(p + 1) ? 1 : -1; for (int i = -1200; i <= 1200; i++) if (i == -1200 || way * f(i / 80.0) > best) { best = way * f(i / 80.0); place = i / 80.0; }
                Close(place, p, 1e-9, at + "the turning point is on the asymptote"); Close(way * best, q, 1e-6, at + "the turning point is on the other asymptote"); Close(f(D.x), D.y, 1e-9, at + "D is on f"); Close(g(D.x), D.y, 1e-9, at + "D is on g"); shapes.Add($"{way}{left}");
                var domain = NumberLine.Read(Q("Domain of the hyperbola").Reply.Model); for (int i = -9; i <= 9; i++) Is(domain.Has(i) == (i != p), at + "the domain");
                var range = NumberLine.Read(Q("Range of the parabola").Reply.Model); foreach (double y in new[] { q - 5, q - 0.3, q + 0.3, q + 5 }) Is(range.Has(y) == (FunctionsZeros(v => f(v) - y, step: 0.2).Count == 2), at + "the range"); Is(range.Has(q), at + "P belongs to the range");
                var below = Q("Where one graph is below the other"); bool under = below.Ask.Contains("<="); AlgebraTruth(at, below, v => Expr.Real(g(v)) && (under ? g(v) <= f(v) + 1e-9 : g(v) >= f(v) - 1e-9));
                var roots = FunctionsZeros(f); Is(roots.Count == 2, at + "two x-intercepts"); double M = roots.First(r => r < p == left), T = FunctionsZeros(g).Single(); Close(NumbersIn(Q("The x-intercept M of the parabola").Reply.Model).x, M, 1e-6, at + "M"); Close(AlgebraAnswer(Q("The length between two x-intercepts")), Math.Abs(M - T), 1e-6, at + "MT"); Is(T < p != left, at + "T is on the other side of P");
                AlgebraTruth(at, Q("Where the product of two functions is not positive"), v => Expr.Real(g(v)) && f(v) * g(v) <= 1e-9, -20, 20, 0.125);
                // The banner: its corners from the text, and its area with the shoelace formula, for every place of the post.
                var area = Q("A right-angled triangle on a line"); var words = Notation.Split(area.Ask); var h = FunctionsRead(words.First(t => t.StartsWith("h(x) ="))); double size = Expr.Read(area.Ask.Split(new[] { "banner is " }, StringSplitOptions.None)[1].Split(' ')[0]).Value; Close(h(M), 0, 1e-6, at + "h goes through M");
                double Shoe(double k) => Math.Abs(M * (0 - h(k)) + k * (h(k) - 0) + k * (0 - 0)) / 2; var posts = FunctionsZeros(k => Shoe(k) - size); var own = AlgebraAnswers(area); Is(posts.Count == 2 && own.Length == 2 && Math.Abs(posts[0] - own[0]) < 1e-6 && Math.Abs(posts[1] - own[1]) < 1e-6, $"{at}the banner: {string.Join(", ", posts)}");
                if (seed > 40) continue;
                // The scene: the technician stands on the walkway, and the arrows show f and g. The reading of the area is right.
                var plane = e.Scene.Planes[0]; var man = e.Scene.Props.First(o => o.Model.Name == "FunctionsPerson"); foreach (double v in new[] { p - 0.5, p, p + 0.75 }) { b.Set("x", v).Wait(0.04); var here = plane.Of(man.At); Close(here.x, v, 1e-9, at + "the technician"); Close(here.y, 0, 1e-9, at + "the technician"); }
                foreach (var o in new[] { M, T, D.x }) Is(plane.Inside(o, 0), at + "a point is outside the picture"); foreach (var o in e.Questions) Bench.Answer(o); b.Pick("mode", "The post of the banner"); foreach (double k in own) { b.Set("k", k).Wait(0.04); Is(b.Read("Area of the banner") == Quest.Text.Num(size) + " m²", at + "the reading of the area"); Is(plane.Inside(k, h(k)), at + "the banner is outside the picture"); }
            }
            Is(seen.Count > 45 && shapes.Count == 4, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-parabola-hyperbola: a wrong equation or a wrong M still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-parabola-hyperbola", first = "Equation of a parabola from its turning point", zero = "The x-intercept M of the parabola"; double T(Bench b) => FunctionsZeros(FunctionsRead(Notation.Split(((ExamProblem)b.E).Problem[0]).First(t => t.StartsWith("g(x) =")))).Single(); bool Left(Bench b) => ((ExamProblem)b.E).Problem[2].Contains("to the left of P");
                AlgebraFollows(id, seed, first, "y = x^2 - 121", zero, b => Left(b) ? "(-11 ; 0)" : "(11 ; 0)");
                FunctionsFollows(id, seed, zero, b => Left(b) ? "(-15 ; 0)" : "(15 ; 0)", "The length between two x-intercepts", b => Exact.Num(Math.Abs(T(b) + (Left(b) ? 15 : -15)), 6));
                // With M at ±15 the other intercept is just as far on the other side of the asymptote, and T lies between them.
                FunctionsFollows(id, seed, zero, b => Left(b) ? "(-15 ; 0)" : "(15 ; 0)", "Where the product of two functions is not positive", b =>
                {
                    double p = NumbersIn(b.Q("Domain of the hyperbola").Reply.Model.Replace("x != ", "(") + " ; 0)").x, m = Left(b) ? -15 : 15, n = 2 * p - m, t = T(b); string N(double v) => Exact.Num(v, 6); return Left(b) ? $"x <= {N(m)} or {N(p)} < x <= {N(t)} or x >= {N(n)}" : $"x <= {N(n)} or {N(t)} <= x < {N(p)} or x >= {N(m)}";
                });
            }
        });
        yield return ("exam-functions-inverse-line: the answers are right when the kite is measured", () =>
        {
            var seen = new HashSet<string>(); var shapes = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-inverse-line", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); var given = Notation.Split(e.Problem[1]); var E = NumbersIn(given.First(t => t.StartsWith("E("))); var H = NumbersIn(given.First(t => t.StartsWith("H("))); seen.Add(e.Problem[1]); FunctionsSlips(e, at);
                var g = FunctionsRead(Q("Equation of a line from a point on its inverse").Reply.Model); var i = FunctionsRead(Q("Equation of the inverse of a line").Reply.Model); Close(g(E.x), E.y, 1e-9, at + "E is on g"); Close(i(H.x), H.y, 1e-9, at + "H is on the inverse"); Close(g(3) - g(2), g(1) - g(0), 1e-9, at + "g is a line");
                foreach (double v in new[] { -7.3, -1, 0, 2.5, 8 }) { Close(i(g(v)), v, 1e-9, at + "the inverse undoes g"); Close(g(i(v)), v, 1e-9, at + "g undoes the inverse"); }
                var meet = FunctionsZeros(v => g(v) - i(v)); var A = NumbersIn(Q("Where a line meets its inverse").Reply.Model); Is(meet.Count == 1 && Math.Abs(meet[0] - A.x) < 1e-6, at + "A"); Close(g(A.x), A.y, 1e-9, at + "A is on g");
                var C = NumbersIn(Q("The x-intercept of the inverse").Reply.Model); Close(C.x, FunctionsZeros(i).Single(), 1e-6, at + "C"); Close(C.y, 0, 1e-9, at + "C"); double B = g(0);
                var higher = Q("Where a line is above its inverse"); bool above = higher.Ask.Contains(">="); AlgebraTruth(at, higher, v => above ? g(v) >= i(v) - 1e-9 : g(v) <= i(v) + 1e-9); shapes.Add($"{g(1) - g(0) > 1}{A.x > 0}{above}");
                // Lengths by walking along the edges in small steps, and the area by counting narrow strips of the cloth.
                double Walk(double x0, double y0, double x1, double y1) { double sum = 0; for (int n = 0; n < 50; n++) sum += Math.Sqrt(Math.Pow((x1 - x0) / 50, 2) + Math.Pow((y1 - y0) / 50, 2)); return sum; }
                Close(AlgebraAnswer(Q("The length of an edge on g")), Walk(A.x, A.y, 0, B), 1e-9, at + "AB"); Close(AlgebraAnswer(Q("The length between the two intercepts")), Walk(0, B, C.x, 0), 1e-9, at + "BC");
                double cloth = 0, from = new[] { 0, A.x, C.x }.Min(), to = new[] { 0, A.x, C.x }.Max(); const int strips = 3000; for (int n = 0; n < strips; n++)
                {   // The three sides cross the strip in two places.
                    double v = from + (to - from) * (n + 0.5) / strips; var cuts = new List<double>(); foreach (var (p, q) in new[] { ((A.x, A.y), (0.0, B)), ((0.0, B), (C.x, 0.0)), ((C.x, 0.0), (A.x, A.y)) }) if ((p.Item1 - v) * (q.Item1 - v) < 0) cuts.Add(p.Item2 + (q.Item2 - p.Item2) * (v - p.Item1) / (q.Item1 - p.Item1)); cloth += Math.Abs(cuts[0] - cuts[1]) * (to - from) / strips;
                }
                double area = AlgebraAnswer(Q("The area of a triangle between a line and its inverse")); Close(cloth, area, area * 2e-3, at + "the area");
                if (seed > 40) continue;
                var plane = e.Scene.Planes[0]; foreach (var (x, y) in new[] { (A.x, A.y), (0, B), (C.x, 0), E, H }) Is(plane.Inside(x, y), at + "a point is outside the picture");
                // When the kite is folded, the bead H lies on the line g, and the reading of P' has the numbers of P in the other order.
                foreach (var q in e.Questions) Bench.Answer(q); b.Set("fold", 180).Wait(0.04); var bead = e.Scene.Shapes.First(s => s.Colour == "DC2626" && s.Visible && Math.Abs(plane.Of(s.At).x - H.y) < 1e-6 && Math.Abs(plane.Of(s.At).y - H.x) < 1e-6); Close(g(plane.Of(bead.At).x), plane.Of(bead.At).y, 1e-6, at + "the bead lands on g");
                b.Set("x", E.x).Wait(0.04); var P = NumbersIn(b.Read("P on `g`").Trim('`')); var image = NumbersIn(b.Read("`P'` on `g^-1`").Trim('`')); Is(P == E && image == (E.y, E.x), at + "the readings");
            }
            Is(seen.Count > 45 && shapes.Count == 8, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-inverse-line: a wrong g, A or C still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-inverse-line", g = "Equation of a line from a point on its inverse", meet = "Where a line meets its inverse"; double B(Bench b) => FunctionsRead(b.Q(g).Reply.Model)(0); string N(double v) => Exact.Num(v, 6);
                AlgebraFollows(id, seed, g, "y = 5x + 11", "Equation of the inverse of a line", _ => "y = x/5 - 11/5"); AlgebraFollows(id, seed, g, "y = 5x + 11", "The x-intercept of the inverse", _ => "(11 ; 0)"); AlgebraFollows(id, seed, g, "y = 5x + 11", meet, _ => "(-11/4 ; -11/4)");
                AlgebraFollows(id, seed, meet, "(20 ; 23)", "Where a line is above its inverse", b => { var f = FunctionsRead(b.Q(g).Reply.Model); return f(1) - f(0) > 1 == b.Q("Where a line is above its inverse").Ask.Contains(">=") ? "x >= 20" : "x <= 20"; });
                AlgebraFollows(id, seed, meet, "(20 ; 23)", "The length of an edge on g", b => $"sqrt(400 + ({N(23 - B(b))})^2)"); AlgebraFollows(id, seed, "The x-intercept of the inverse", "(20 ; 1)", "The length between the two intercepts", b => $"sqrt(400 + ({N(1 - B(b))})^2)");
                // The shoelace formula with the learner's A, and the right B and C.
                AlgebraFollows(id, seed, meet, "(20 ; 23)", "The area of a triangle between a line and its inverse", b => { double c = B(b); return N(Math.Abs(20 * (c - 0) + 0 * (0 - 23) + c * (23 - c)) / 2); });
            }
        });
        yield return ("exam-functions-log-graph: the answers are right when the beach is measured", () =>
        {
            var seen = new HashSet<string>(); var signs = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-log-graph", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var given = Notation.Split(e.Problem[1]);
                var B = NumbersIn(given.First(t => t.StartsWith("B("))); double h = Expr.Read(given.First(t => t.StartsWith("P(k")).Split(';')[1].Trim(' ', ')')).Value; var zone = Q("Where a logarithm lies between two values"); var product = Q("The sign of x·f(x)"); seen.Add(e.Problem[1] + zone.Ask); signs.Add(AlgebraIn(product.Ask)[1]);
                // The base by a search, and then only this f, which is worked out with natural logarithms.
                double a = Seek(t => Math.Pow(t, B.y) - B.x, 0, 1.01, 20); Close(AlgebraAnswer(Q("The base of a logarithm from a point")), a, 1e-6, at + "the base"); Func<double, double> f = x => x > 0 ? Math.Log(x) / Math.Log(a) : double.NaN; Close(f(B.x), B.y, 1e-6, at + "B is on f");
                double Where(double height) => Seek(x => f(x) - height, 0, 1e-6, 60); var A = NumbersIn(Q("The x-intercept of a logarithm").Reply.Model); Close(A.x, Where(0), 1e-6, at + "A"); Close(A.y, 0, 1e-9, at + "A"); double k = AlgebraAnswer(Q("A point on a logarithm")); Close(k, Where(h), 1e-5, at + "k");
                AlgebraTruth(at, Q("Domain of a logarithm"), v => Expr.Real(f(v)));
                // The mirror y = x stands in the middle between P and its image, and at 90° to the line that joins them.
                var image = NumbersIn(Q("The image of a point in y = x").Reply.Model); Close((k + image.x) / 2, (h + image.y) / 2, 1e-9, at + "the middle is on the mirror"); Close(image.y - h, -(image.x - k), 1e-9, at + "90° to the mirror"); Is(Math.Abs(image.x - k) > 0.5, at + "P' is P");
                var g = FunctionsRead(Q("The inverse of a logarithm").Reply.Model); foreach (double v in new[] { -3, -0.4, 0, 1, 2.3 }) { Close(f(g(v)), v, 1e-6, at + "f undoes g"); Is(g(v) > v, at + "the wave does not cut the mirror"); } Close(g(image.x), image.y, 1e-6, at + "P' is on g");
                var asked = AlgebraIn(zone.Ask).First(t => t.Contains("f(x)")); bool closed = asked.Contains("<="); var ends = asked.Split(new[] { closed ? "<=" : "<" }, StringSplitOptions.None); double low = Expr.Read(ends[0]).Value, high = Expr.Read(ends[2]).Value; Is(low < 0 && high > 0 && low != B.y, at + "the tides");
                AlgebraTruth(at, zone, v => f(v) > low && f(v) < high, -2.0031, 20, 0.0125); var wet = NumberLine.Read(zone.Reply.Model).Pieces.Single(); Close(wet.Low, Where(low), 1e-5, at + "low tide"); Close(wet.High, Where(high), 1e-5, at + "high tide"); Is(NumberLine.Read(zone.Reply.Model).Has(wet.Low) == closed && NumberLine.Read(zone.Reply.Model).Has(wet.High) == closed, at + "the ends");
                string sign = AlgebraIn(product.Ask)[1]; AlgebraTruth(at, product, v => { double y = v * f(v); return sign.Contains("<=") ? y <= 1e-12 : sign.Contains(">=") ? y >= -1e-12 : sign.Contains("<") ? y < -1e-12 : y > 1e-12; }, -5, 20, 0.125);
                // The sail with the shoelace formula, from the place that the text gives for K.
                var K = (x: image.x, y: h); double sail = Math.Abs(k * (K.y - image.y) + K.x * (image.y - h) + image.x * (h - K.y)) / 2; Close(AlgebraAnswer(Q("The area of a triangle between a graph and its inverse")), sail, 1e-6, at + "the sail"); Is(f(K.x) < h - 0.3, at + "the sail is above the sand");
                if (seed > 40) continue;
                var plane = e.Scene.Planes[0]; foreach (var (x, y) in new[] { (A.x, A.y), B, (k, h), image }) Is(plane.Inside(x, y), at + "a point is outside the picture"); foreach (var q in e.Questions) Bench.Answer(q); var rover = e.Scene.Props.First(p => p.Model.Name == "FunctionsExamRover");
                foreach (double y in new[] { low, 0.5, h }) { b.Set("y", y).Set("tide", y).Wait(0.04); var here = plane.Of(rover.At); Close(f(here.x), y, 1e-6, at + "the robot is on the sand"); Close(here.y, y, 1e-9, at + "the height of the robot"); Close(Expr.Read(b.Read("The sea ends at").Trim('`').Split('=')[1]).Value, Where(y), 1e-3, at + "the edge of the water"); }
            }
            Is(seen.Count > 25 && signs.Count == 4, $"only {seen.Count} different problems and {signs.Count} signs");
        });
        yield return ("exam-functions-log-graph: a wrong base, k or P' still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-log-graph", first = "The base of a logarithm from a point", far = "A point on a logarithm", image = "The image of a point in y = x", area = "The area of a triangle between a graph and its inverse"; string H(Bench b) => Notation.Split(((ExamProblem)b.E).Problem[1]).First(t => t.StartsWith("P(k")).Split(';')[1].Trim(' ', ')');
                AlgebraFollows(id, seed, first, "9", far, b => $"9^({H(b)})"); AlgebraFollows(id, seed, first, "9", "The inverse of a logarithm", _ => "y = 9^x"); AlgebraFollows(id, seed, far, "20", image, b => $"({H(b)} ; 20)"); AlgebraFollows(id, seed, far, "20", area, b => $"(20 - {H(b)})^2/2");
                AlgebraFollows(id, seed, first, "9", "Where a logarithm lies between two values", b => { var t = AlgebraIn(b.Q("Where a logarithm lies between two values").Ask).First(s => s.Contains("f(x)")).Split(' '); return $"9^({t[0]}) {t[1]} x {t[3]} 9^({t[4]})"; });
                FunctionsFollows(id, seed, image, b => $"({H(b)} ; 30)", area, b => $"(30 - {H(b)}) * ({b.Q(far).Reply.Model} - {H(b)})/2");
            }
        });
        yield return ("exam-functions-log-inverse: the answers are right when the soup is measured", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-log-inverse", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var given = Notation.Split(e.Problem[1]); var f = FunctionsRead(given.First(t => t.StartsWith("f(x) ="))); double s = Expr.Read(given.First(t => t.StartsWith("x >=")).Substring(4)).Value, top = f(s);
                double End(Question q, string letter) { var t = q.Reply.Model.Split('='); Is(t[0].Trim() == letter, at + "the letter of the asymptote"); return Expr.Read(t[1]).Value; } double low = End(Q("The asymptote of an exponential function"), "y"); Close(f(40), low, 1e-6, at + "the asymptote of f"); Close(End(Q("The asymptote of the inverse"), "x"), low, 1e-9, at + "the asymptote of the inverse");
                var B = NumbersIn(Q("The x-intercept of an exponential function").Reply.Model); Close(B.x, FunctionsZeros(f, -6.0137, 12).Single(), 1e-6, at + "B"); Close(B.y, 0, 1e-9, at + "B"); Is(B.x > s, at + "B is on the graph");
                // The time at a temperature, by a search on f alone. The formula for the inverse must give the same time.
                double Time(double y) => Seek(f, y, s - 1e-9, 60); var inverse = FunctionsRead(Q("The inverse of an exponential function with a shift").Reply.Model); foreach (double y in new[] { low + 0.02, low + 0.7, low + 1, 0, top / 2, top }) Close(inverse(y), Time(y), 1e-5, at + "the inverse"); Is(!Expr.Real(inverse(low - 0.5)), at + "colder than the freezer");
                bool Exists(double y) => y > low + 1e-9 && y <= top + 1e-9; AlgebraTruth(at, Q("The domain of the inverse"), y => Exists(y) && Math.Abs(f(Time(y)) - y) < 1e-6);
                var sign = Q("The sign of the inverse"); bool before = sign.Ask.Contains("< 0"); AlgebraTruth(at, sign, y => Exists(y) && (before ? Time(y) < -1e-6 : Time(y) >= -1e-6));
                // h: walk over all its points to the right of the given place, and collect the heights.
                var range = Q("The y-values of the shifted inverse"); double d = double.Parse(range.Ask.Split(new[] { "moved " }, StringSplitOptions.None)[1].Split(' ')[0]); string from = AlgebraIn(range.Ask).Last(); bool open = !from.Contains("="); double start = Expr.Read(from.Split('>')[1].Trim('=', ' ')).Value; var answer = NumberLine.Read(range.Reply.Model.Replace("y", "x"));
                double most = double.MinValue, least = double.MaxValue; for (int i = 1; i <= 2000; i++) { double y = start - d + (top - start + d) * i / 2000, x = Time(y); most = Math.Max(most, x); least = Math.Min(least, x); if (i < 2000) Is(answer.Has(x), at + "a height of h"); } var piece = answer.Pieces.Single(); Close(piece.Low, least, 1e-4, at + "the lowest"); Close(piece.High, Time(start - d), 1e-5, at + "the highest"); Is(piece.High - most < 0.03 && answer.Has(piece.High) == !open && answer.Has(piece.Low), at + "the ends"); Is(start - d > low + 0.5, at + "the place is on the graph");
                seen.Add(e.Problem[1] + sign.Ask + range.Ask); kinds.Add($"{before}{open}"); if (seed > 40) continue;
                // The drawing: before 1.2 nothing can be drawn. Then the three points, placed with the sliders, are images of points on f, and each one earns a mark.
                var draw = Q("Draw the graph of the inverse"); draw.CheckDrawing(); Is(!draw.Closed && draw.Got == 0 && e.Scene.Handles.Where(h => h.Id != "time").All(h => !h.Visible), at + "the drawing is closed at first"); Bench.Answer(Q("The x-intercept of an exponential function")); Bench.Answer(Q("The asymptote of the inverse")); b.Wait(0.04); Is(e.Scene.Handles.Count(h => h.Visible) == 4, at + "now the learner can draw");
                b.Pick("point", "J, on the `x`-axis").Set("px", f(0)).Pick("point", "`D'`").Set("px", top).Set("py", s); draw.CheckDrawing(); Is(!draw.Closed && draw.Codes.Last() == "points-wrong", at + "K is still wrong"); b.Pick("point", "K, on the `y`-axis").Set("py", Time(0)); draw.CheckDrawing(); Is(draw.Closed && draw.Got > 0, $"{at}the drawing: {draw.Feedback}");
                foreach (var q in e.Questions.Where(q => !q.Closed)) Bench.Answer(q); b.Set("t", 0.5).Set("shift", 0).Wait(0.04); var image = NumbersIn(b.Read("On the graph of `f^-1`").Trim('`')); Close(image.x, f(0.5), 0.0051, at + "the reading"); Close(image.y, 0.5, 1e-9, at + "the reading"); Is(b.Read("The clock") == "12:30", at + "the clock"); Is(b.Read("The soup") == Quest.Text.Num(f(0.5) * 10, 0) + " °C", at + "the temperature");
                foreach (var (x, y) in new[] { (s, top), (top, s), (top + d, s), (B.x, 0), (0, f(0)) }) Is(e.Scene.Planes[0].Inside(x, y), at + "a point is outside the picture");
            }
            Is(seen.Count > 45 && kinds.Count == 4, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-log-inverse: a wrong asymptote or a wrong B still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-log-inverse", zero = "The x-intercept of an exponential function"; AlgebraFollows(id, seed, "The asymptote of an exponential function", "y = 9", "The asymptote of the inverse", _ => "x = 9");
                var b = new Bench(id, seed); b.Q(zero).Type("(1.5 ; 0)"); b.Q(zero).Type("(1.5 ; 0)"); Bench.Answer(b.Q("The asymptote of the inverse")); var draw = b.Q("Draw the graph of the inverse"); draw.Solve(); b.Pick("point", "K, on the `y`-axis").Set("py", 1.5); draw.CheckDrawing(); Is(draw.Got == draw.Marks, $"seed {seed}: K follows from B, but {draw.Feedback}");
            }
        });
        yield return ("exam-functions-draw-graphs: the answers are right when the two graphs are searched", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-draw-graphs", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var h = FunctionsRead(AlgebraIn(e.Problem[1])[0]); var g = FunctionsRead(AlgebraIn(e.Problem[2])[0]);
                // The asymptotes of h: the place where it jumps, and the height far away. The drawing takes them from its solution.
                double jump = Enumerable.Range(-20, 41).Single(i => !Expr.Real(h(i))), far = Math.Round(h(1e7), 4), low = Math.Round(Math.Min(g(-90), g(90)), 6), x0 = FunctionsZeros(h, -9.0137, 9, 0.05).Single(), r0 = FunctionsZeros(g, -6.0137, 6).Single();
                AlgebraTruth(at, Q("Domain of a hyperbola"), x => Expr.Real(h(x))); var B = NumbersIn(Q("y-intercept of a hyperbola").Reply.Model); Close(B.x, 0, 1e-9, at + "B"); Close(B.y, h(0), 1e-9, at + "B"); var A = NumbersIn(Q("x-intercept of a hyperbola").Reply.Model); Close(A.x, x0, 1e-6, at + "A"); Close(A.y, 0, 1e-9, at + "A"); Is((x0 - jump) * jump < 0, at + "both intercepts are on one part");
                var less = Q("An inequality read from a hyperbola"); string rule = AlgebraIn(less.Ask).Last(), rel = rule.Split(' ')[1]; double k = Expr.Read(rule.Split(' ')[2]).Value; AlgebraTruth(at, less, x => Expr.Real(h(x)) && (rel == "<" ? h(x) < k - 1e-9 : rel == ">" ? h(x) > k + 1e-9 : rel == "<=" ? h(x) <= k + 1e-9 : h(x) >= k - 1e-9)); Is(FunctionsZeros(x => h(x) - k, -9.0137, 9, 0.05).Count == 1, at + "the line cuts the graph once");
                // Stretched graphs: take many heights of g, multiply them, and look which ones are there.
                var heights = Enumerable.Range(-400, 801).Select(i => g(i / 20.0)).ToArray(); var range = Q("The range of a·f(x)"); double m = Expr.Read(AlgebraIn(range.Ask)[1].Split('=')[1].Replace("* g(x)", "")).Value; var ys = NumberLine.Read(range.Reply.Model.Replace("y", "x")); foreach (double y in heights) Is(ys.Has(m * y) || Math.Abs(m * (y - low)) < 1e-9, at + "a height of w"); Is(ys.Pieces.Count == 1 && !ys.Has(m * low) && ys.Has(m * (low + 0.001)) && !ys.Has(m * (low - 0.001)), at + "the end of the range");
                var miss = Q("A stretched graph that misses a line"); double c = Expr.Read(AlgebraIn(miss.Ask).Last().Split('=')[1]).Value; var free = NumberLine.Read(miss.Reply.Model.Replace("a", "x")); Is(!free.Has(0), at + "a is not 0");
                foreach (double f in Enumerable.Range(-72, 145).Where(i => i != 0).Select(i => i / 24.0)) { double y = c / f; bool meets = y > low + 1e-9; Is(free.Has(f) == !meets, $"{at}a = {f}"); if (seed <= 40 && meets && y < 1e5) Close(f * g(Seek(g, y, -40, 40)), c, 1e-6, at + "the graph meets the line there"); }
                seen.Add(e.Problem[1] + e.Problem[2] + less.Ask + range.Ask + miss.Ask); kinds.Add($"{jump > 0}{far > 0}{g(1) > g(0)}{c > 0}"); if (seed > 60) continue;

                // The drawing of h: closed before the ribbons are right, one mark for each point, and T on the wrong part is wrong.
                var ribbons = Q("Draw the asymptotes of a hyperbola"); var drawH = Q("Draw a hyperbola"); var drawG = Q("Draw an exponential graph"); drawH.CheckDrawing(); Is(drawH.Codes.Count == 0 && !b.E.Controls.First(o => o.Id == "tx").Visible(), at + "first the ribbons"); b.Set("v", jump); ribbons.CheckDrawing(); Is(!ribbons.Closed, at + "one ribbon is wrong"); b.Set("w", far); ribbons.CheckDrawing(); Is(ribbons.Closed && ribbons.Got > 0, at + "the ribbons");
                b.Wait(0.04); Is(e.Scene.Handles.Count(o => o.Visible) == 3, at + "three sweets to move"); b.Set("ax", x0).Set("by", h(0)); double T(int side) => Enumerable.Range(1, 40).Select(i => jump + side * i / 2.0).First(x => x != 0 && x != Math.Round(x0, 4) && Math.Abs(x) <= 5.5 && Math.Abs(h(x)) <= 5.5 && Math.Abs(h(x) * 2 - Math.Round(h(x) * 2)) < 1e-9);
                int same = -Math.Sign(jump); bool near = Enumerable.Range(1, 40).Select(i => jump + same * i / 2.0).Any(x => x != 0 && Math.Abs(x) <= 5.5 && Math.Abs(h(x)) <= 5.5 && Math.Abs(h(x) * 2 - Math.Round(h(x) * 2)) < 1e-9 && Math.Abs(x - x0) > 0.1); double t = near ? T(same) : 0; if (near) { b.Set("tx", t).Set("ty", h(t)); drawH.CheckDrawing(); Is(drawH.Codes.Last() == "one-part-only", at + "T on the same part"); }
                t = T(-same); b.Set("tx", t).Set("ty", h(t)); var red = e.Scene.Shapes; drawH.CheckDrawing(); Is(drawH.Closed && drawH.Got > 0, $"{at}the drawing of h: {drawH.Feedback}");
                b.Pick("cake", "Cake 2: `g`").Wait(0.04); Is(e.Scene.Handles.Count(o => o.Visible) == 3, at + "a ribbon and two sweets"); b.Set("u", low).Set("dy", g(0)).Set("cx", -r0); drawG.CheckDrawing(); Is(drawG.Codes.Last() == "increasing-or-decreasing", at + "the wrong side"); b.Set("cx", r0); drawG.CheckDrawing(); Is(drawG.Closed && drawG.Got == 2, $"{at}the drawing of g: {drawG.Feedback}");
                foreach (var (x, y) in new[] { (x0, 0), (0, h(0)), (r0, 0), (0, g(0)), (jump, far), (0, k), (0, c), (0, m * low) }) Is(e.Scene.Planes[0].Inside(x, y), at + "a point is outside the cake");
            }
            Is(seen.Count > 150 && kinds.Count >= 14, $"only {seen.Count} different problems and {kinds.Count} kinds");
        });
        yield return ("exam-functions-draw-graphs: the red line is the graph when the points are right, and a wrong intercept still earns the drawing", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-draw-graphs", first = "y-intercept of a hyperbola"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; var h = FunctionsRead(AlgebraIn(e.Problem[1])[0]); var g = FunctionsRead(AlgebraIn(e.Problem[2])[0]); var plane = e.Scene.Planes[0];
                // The red shape follows the true graph: every point of the thin tube is near it.
                void Red(Func<double, double> f, string what) { b.Wait(0.04); var red = e.Scene.Shapes.Where(s => s.Visible && s.Colour == "DC2626" && s.Points.Length > 600).ToArray(); Is(red.Length == 1, $"seed {seed}: {red.Length} red lines for {what}"); for (int i = 0; i + 2 < red[0].Points.Length; i += 30) { var (x, y) = plane.Of(new V3(red[0].Points[i], red[0].Points[i + 1], red[0].Points[i + 2])); double least = Enumerable.Range(-10, 21).Min(j => { double u = x + j * 0.02, d = f(u) - y; return Expr.Real(d) ? Math.Sqrt(d * d + j * j * 0.0004) : 9; }); Is(least < 0.25, $"seed {seed}: the red line of {what} at {x:0.00} is {least:0.00} from the graph"); } }
                Bench.Answer(b.Q("Draw the asymptotes of a hyperbola")); b.Q("Draw a hyperbola").Solve(); Red(h, "h"); b.Q("Draw an exponential graph").Solve(); Red(g, "g");
                b.Q(first).Type("(0 ; 5.5)"); b.Q(first).Type("(0 ; 5.5)"); if (b.Q(first).Got > 0) continue; b.Q("Draw a hyperbola").Solve(); b.Set("by", 5.5); b.Q("Draw a hyperbola").CheckDrawing(); Is(b.Q("Draw a hyperbola").Got == 3, $"seed {seed}: B follows from the wrong y-intercept, but {b.Q("Draw a hyperbola").Feedback}");
            }
        });
        yield return ("exam-functions-shift-reflect: the answers are right when the graphs are searched", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-shift-reflect", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var given = Notation.Split(e.Problem[1]); var f = FunctionsRead(given.First(t => t.StartsWith("f(x) ="))); var g = FunctionsRead(given.First(t => t.StartsWith("g(x) =")));
                (double x, double y) Peak(Func<double, double> u) { double low = -30, high = 30; for (int i = 0; i < 90; i++) { double s = low + (high - low) / 3, t = high - (high - low) / 3; if (u(s) < u(t)) low = s; else high = t; } return (low, u(low)); } var T = Peak(f); var own = NumbersIn(Q("The highest point of the jump").Reply.Model); Close(own.x, T.x, 1e-5, at + "T"); Close(own.y, T.y, 1e-9, at + "T");
                // The words of the right option, put into numbers, must move every point of f onto r.
                var words = Q("Describe a translation in words"); var r = FunctionsRead(AlgebraIn(words.Ask).First(t => t.StartsWith("r(x)"))); (double x, double y) Way(string s) { var m = System.Text.RegularExpressions.Regex.Match(s, @"^(\d+) units? to the (right|left) and (\d+) units? (up|down)$"); Is(m.Success, at + s); return ((m.Groups[2].Value == "left" ? -1 : 1) * double.Parse(m.Groups[1].Value), (m.Groups[4].Value == "down" ? -1 : 1) * double.Parse(m.Groups[3].Value)); }
                bool Moves(string s) { var o = Way(s); return new[] { -3, 0, 1.5, 4 }.All(v => Math.Abs(f(v) + o.y - r(v + o.x)) < 1e-9); } for (int i = 0; i < words.Options.Length; i++) Is(Moves(words.Options[i]) == (i == words.Right), $"{at}option {words.Options[i]}"); Is(words.Options.Distinct().Count() == 4, at + "four options");
                var shift = Q("f(x + p) + q from its maximum"); var max = AlgebraIn(shift.Ask); double V = Expr.Read(max[1]).Value, U = Expr.Read(max[2].Split('=')[1]).Value; var pq = NumbersIn(shift.Reply.Model); var k = Peak(v => f(v + pq.x) + pq.y); Close(k.x, U, 1e-5, at + "the place of the maximum"); Close(k.y, V, 1e-9, at + "the maximum");
                var reflect = Q("The length between a point and its image"); var w = FunctionsRead(AlgebraIn(reflect.Ask).First(t => t.StartsWith("w(x)"))); foreach (double v in new[] { -2, 0.5, 3 }) Close(w(-v), f(v), 1e-9, at + "w is the mirror image"); Close(AlgebraAnswer(reflect), Math.Abs(Peak(w).x - T.x), 1e-5, at + "TT'");
                Func<double, double> h = v => -f(v); var rises = NumberLine.Read(Q("Where the reflected graph increases").Reply.Model); for (double v = -9.875; v < 10; v += 0.25) Is(rises.Has(v) == h(v + 0.001) > h(v), at + "where h increases");
                // PQ on a fine grid inside the interval. The longest is between the ends, and it is not at the turning point.
                var longest = Q("The longest distance to a reflected graph"); var ends = NumbersList(AlgebraIn(longest.Ask).Single()); double from = ends[0], to = ends[1], best = 0, place = 0; for (int i = 0; i <= 2520; i++) { double v = from + (to - from) * i / 2520, d = g(v) - h(v); Is(d > 0 && g(v) > 0 && f(v) > -1e-9, at + "the swallow and the fish are above the water"); if (d > best) { best = d; place = v; } } Close(AlgebraAnswer(longest), best, 1e-5, at + "PQ"); Is(place > from + 0.5 && place < to - 0.5 && Math.Abs(place - T.x) > 0.4 && Math.Abs(from + to - 2 * T.x) > 0.5, at + "the place of the longest PQ");
                // The tangent: the moved path is nowhere above g on one side and touches it once, so the largest value of f(x + m) - g(x) is 0.
                double m = AlgebraAnswer(Q("Shift a parabola until a line is a tangent")); var gap = Peak(v => f(v + m) - g(v)); Close(gap.y, 0, 1e-9, at + "the line is a tangent"); foreach (double other in new[] { m - 0.25, m + 0.25 }) Is(Math.Abs(Peak(v => f(v + other) - g(v)).y) > 0.05, at + "only one m");
                seen.Add(e.Problem[1]); kinds.Add($"{T.x > 0}{g(1) > g(0)}"); if (seed > 40) continue;
                // The scene: the fish is on f, its image is straight below it, and the swallow is on g. The readings are right.
                var plane = e.Scene.Planes[0]; foreach (var q in e.Questions) Bench.Answer(q); double x = Math.Round(place * 4) / 4; b.Set("x", x).Wait(0.04); Is(b.Read("PQ") == Quest.Text.Num(g(x) + f(x), 3), at + "the reading of PQ"); Is(b.Read("The fish") == $"{Quest.Text.Num(f(x) * 10, 0)} cm high", at + "the reading of the height");
                foreach (var (u, v) in new[] { T, (T.x, -T.y), (-T.x, T.y), Peak(r), (U, V), (from, g(from)), (to, g(to)), (gap.x, g(gap.x)) }) Is(plane.Inside(u, v), at + "a point is outside the picture");
                b.Pick("mode", "The whole jump, sideways"); foreach (double s in new[] { m, m + 1, m - 1 }) { b.Set("m", s).Wait(0.04); double over = Peak(v => f(v + s) - g(v)).y; Is(b.Read("Places where the path meets `g`") == (Math.Abs(over) < 1e-9 ? "1" : over > 0 ? "2" : "0"), at + "how often they meet"); }
            }
            Is(seen.Count > 45 && kinds.Count == 4, $"only {seen.Count} different problems and {kinds.Count} kinds");
        });
        yield return ("exam-functions-shift-reflect: a wrong T still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-shift-reflect", first = "The highest point of the jump", shift = "f(x + p) + q from its maximum"; AlgebraFollows(id, seed, first, "(9 ; 11)", "The length between a point and its image", _ => "18"); AlgebraFollows(id, seed, first, "(9 ; 11)", "Where the reflected graph increases", _ => "x >= 9");
                AlgebraFollows(id, seed, first, "(9 ; 11)", shift, b => { var t = AlgebraIn(b.Q(shift).Ask); return $"(9 - ({t[2].Split('=')[1]}) ; {t[1]} - 11)"; }); FunctionsFollows(id, seed, first, b => b.Q(first).Reply.Model.Replace(" ; ", " ; 1"), shift, b => { var t = AlgebraIn(b.Q(shift).Ask); var o = b.Q(first).Reply.Model.Trim('(', ')').Split(';'); return $"({o[0]} - ({t[2].Split('=')[1]}) ; {t[1]} - 1{o[1].Trim()})"; });
            }
        });
        yield return ("exam-functions-bridge-cable: the answers are right when the cable is measured", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-bridge-cable", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var given = Notation.Split(e.Problem[1]); (double x, double y) P(string name) => NumbersIn(given.First(t => t.StartsWith(name + "(")).Substring(2));
                var show = Q("Equation of a parabola from its turning point"); var f = FunctionsRead(AlgebraWith(show, "f(x) =")); var C = P("C"); var B = P("B"); double d = NumbersList(given.Last(t => t.StartsWith("x = "))).Single(), n = NumbersIn(Notation.Split(e.Problem[2]).First(t => t.StartsWith("L(")).Substring(2)).y;
                // C and B are on the graph, the graph is lowest at C, and only one parabola does this. The last line of the proof is the equation, and the wrong lines are false.
                Close(f(C.x), C.y, 1e-9, at + "C"); Close(f(B.x), B.y, 1e-9, at + "B"); foreach (double w in new[] { 0.01, 1, 6 }) { Is(f(C.x + w) > C.y, at + "C is the lowest point"); Close(f(C.x + w), f(C.x - w), 1e-9, at + "the axis of symmetry"); }
                var last = AlgebraIn(show.Steps.Lines[4])[0].Split('='); foreach (double w in new[] { -3, 0.5, 4 }) { Close(Expr.Read(last[1]).At(_ => w), f(w), 1e-9, at + "the last line"); Close(Expr.Read(last[2]).At(_ => w), f(w), 1e-9, at + "the last line"); Close(FunctionsRead(AlgebraIn(show.Steps.Lines[3])[0])(w), f(w), 1e-9, at + "line 4"); }
                var falls = NumberLine.Read(Q("Where the cable decreases").Reply.Model); var product = NumberLine.Read(Q("Where x times the gradient is negative").Reply.Model); double Steep(double w) => (f(w + 1e-5) - f(w - 1e-5)) / 2e-5;
                for (double w = -11.875; w < 12; w += 0.25) { Is(falls.Has(w) == f(w + 0.001) < f(w), at + "where f decreases"); Is(product.Has(w) == w * Steep(w) < 0, at + "where x f'(x) is negative"); } Is(!product.Has(0) && !product.Has(C.x), at + "the ends");
                // The average gradient is the mean of very many small gradients between B and D. The tangent has no other point of f, and its gradient is not the average gradient.
                double sum = 0; for (int i = 0; i < 400; i++) sum += Steep(B.x + (d - B.x) * (i + 0.5) / 400); double average = AlgebraAnswer(Q("Average gradient between two points of the cable")); Close(average, sum / 400, 1e-6, at + "the average gradient"); var line = FunctionsRead(Q("Equation of the tangent at a point").Reply.Model); Close(line(d), f(d), 1e-9, at + "the tangent goes through D"); foreach (double w in new[] { 0.01, 1, 5 }) Is(f(d + w) > line(d + w) && f(d - w) > line(d - w), at + "the tangent touches f only at D"); Is(Math.Abs(line(1) - line(0) - average) > 0.05, at + "the two gradients are different");
                // Moved cables, and beams with many gradients: count the places in common by a search.
                var none = NumberLine.Read(Q("f(x) + k with no real roots").Reply.Model); double Lowest(Func<double, double> h) { double low = -40, high = 40; for (int i = 0; i < 90; i++) { double s = low + (high - low) / 3, t = high - (high - low) / 3; if (h(s) > h(t)) low = s; else high = t; } return h(low); } for (double k = -12; k <= 12; k += 0.5) Is(none.Has(k) == Lowest(w => f(w) + k) > 1e-9, $"{at}k = {k}");
                var both = AlgebraAnswers(Q("The gradients of the two tangents from a point")); Is(both.Length == 2 && both[0] < 0 && both[1] > 0, at + "one beam to the left and one to the right"); foreach (double m in both) { Close(Lowest(w => f(w) - m * w - n), 0, 1e-9, at + "the beam is a tangent"); foreach (double o in new[] { m - 0.1, m + 0.1 }) Is(Math.Abs(Lowest(w => f(w) - o * w - n)) > 0.01, at + "no other m"); }
                Is(new HashSet<double> { C.x, B.x, d, 0 }.Count == 4 && Steep(d) != 0, at + "different points"); seen.Add(e.Problem[1] + e.Problem[2]); kinds.Add($"{C.x > 0} {f(C.x + 1) - C.y:0.###}"); if (seed > 40) continue;
                // The scene: Nomvula hangs on the cable, the readings are right, and every point is in the picture.
                foreach (var q in e.Questions) Bench.Answer(q); var plane = e.Scene.Planes[0]; foreach (double w in new[] { C.x, B.x, d, -Math.Sqrt((f(0) - n) / (f(C.x + 1) - C.y)), Math.Sqrt((f(0) - n) / (f(C.x + 1) - C.y)) }) Is(plane.Inside(w, f(w)), at + "a point is outside the picture"); Is(plane.Inside(0, n), at + "L");
                foreach (double w in new[] { C.x, d }) { b.Pick("mode", "Nomvula, along the cable").Set("x", w).Wait(0.04); Is(b.Read("Nomvula") == $"`({Exact.Num(w)} ; {Exact.Num(f(w), 2)})`" && b.Read("Gradient there") == Quest.Text.Num(Math.Round(Steep(w), 5), 3), at + "the readings"); }
                b.Pick("mode", "The whole cable, up or down"); foreach (var (k, count) in new[] { (-C.y, "1"), (-C.y + 0.5, "0"), (-C.y - 0.5, "2") }) { b.Set("k", k).Wait(0.04); Is(b.Read("Places in common") == count, at + "the cable and the deck"); }
                b.Pick("mode", "The beam of the lamp"); foreach (double m in both) foreach (int o in new[] { -1, 0, 1 }) { b.Set("m", m + o * 0.25).Wait(0.04); double low = Lowest(w => f(w) - (m + o * 0.25) * w - n); Is(b.Read("Places in common") == (Math.Abs(low) < 1e-9 ? "1" : low > 0 ? "0" : "2"), at + "the beam and the cable"); }
            }
            Is(seen.Count > 80 && kinds.Count == 8, $"only {seen.Count} different problems and {kinds.Count} parabolas");
        });
        yield return ("exam-functions-bridge-cable: a wrong place for the turn still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-bridge-cable", first = "Where the cable decreases", then = "Where x times the gradient is negative"; AlgebraFollows(id, seed, first, "x < 9", then, _ => "0 < x < 9"); AlgebraFollows(id, seed, first, "x < -9", then, _ => "-9 < x < 0");
            }
        });
        yield return ("exam-functions-mirror-parabola: the answers are right when the leaf is measured", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-mirror-parabola", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); var A = NumbersIn(Notation.Split(e.Problem[1]).First(t => t.StartsWith("A(")));
                // a by a search, and the inverse by a search on f alone, on both halves of the parabola.
                double a = Seek(t => t * A.x * A.x, A.y, 0, 20); Close(AlgebraAnswer(Q("The number a of the parabola")), a, 1e-9, at + "a"); Func<double, double> f = x => a * x * x; var g = FunctionsRead(Q("The equation of the upper edge").Reply.Model); var other = FunctionsRead(Q("The inverse of the other half").Reply.Model);
                foreach (double y in new[] { 0.01, 0.5, 1, 2.7, 6 }) { Close(g(y), Seek(f, y, 0, 60), 1e-6, at + "the inverse"); Close(other(y), Seek(f, y, -60, 0), 1e-6, at + "the inverse of the other half"); } Close(g(0), 0, 1e-9, at + "the origin");
                var L = NumbersIn(Q("Where a parabola meets its inverse").Reply.Model); var meet = FunctionsZeros(x => f(x) - g(x), 0.0137, 30); Is(meet.Count == 1, at + "one tip"); Close(L.x, meet[0], 1e-6, at + "L"); Close(L.y, f(L.x), 1e-9, at + "L is on f");
                // The strip: walk along it, reflect each point, and collect the x-values of the images.
                var domain = Q("The domain of the inverse of a part"); var ends = AlgebraIn(domain.Ask).First(t => t.Contains("<= x <=")).Split(new[] { "<= x <=" }, StringSplitOptions.None).Select(t => Expr.Read(t).Value).ToArray(); var images = Enumerable.Range(0, 201).Select(i => f(ends[0] + (ends[1] - ends[0]) * i / 200)).ToArray(); var set = NumberLine.Read(domain.Reply.Model).Pieces.Single();
                Close(set.Low, images.Min(), 1e-9, at + "the domain"); Close(set.High, images.Max(), 1e-9, at + "the domain"); Is(set.WithLow && set.WithHigh && ends[1] < L.x, at + "the ends of the strip");
                // The width: the mirror image is found with the line y = x (the middle of PP' is on it, and PP' is at 90° to it), and all the places are tried.
                double best = 0, place = 0; for (int i = 0; i <= 2000; i++) { double x = L.x * i / 2000, y = f(x), foot = (x + y) / 2, px = 2 * foot - x, py = 2 * foot - y, long_ = Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y)); if (i % 200 == 100) Close(g(px), py, 1e-6, at + "P' is on the inverse"); if (long_ > best) { best = long_; place = x; } }
                Close(AlgebraAnswer(Q("The widest place of the leaf")), best, 1e-6, at + "the width"); seen.Add(e.Problem[1] + domain.Ask); if (seed > 40) continue;
                // The scene: the ends of the metal leaf are at the origin and at L, and the readings are the coordinates.
                foreach (var q in e.Questions) Bench.Answer(q); b.Set("x", Math.Round(place * 4) / 4).Wait(0.04); var P = NumbersIn(b.Read("P").Trim('`')); var P2 = NumbersIn(b.Read("`P'`").Trim('`')); Close(P.y, f(P.x), 0.0051, at + "P"); Is(P2 == (P.y, P.x), at + "P'"); Close(Expr.Read(b.Read("`PP'`").Replace("−", "-")).Value, best, 0.0051, at + "the reading of PP'");
                var plane = e.Scene.Planes[0]; var leaf = e.Scene.Props.First(p => p.Model.Name == "FunctionsExamLeaf"); foreach (double u in new[] { 0, 0.5, 1 }) { var edge = plane.Of(leaf.Place(new V3(u, u * u, 0))); Close(edge.y, f(edge.x), 0.03 * L.x, at + "the edge of the metal leaf is on f"); } Is(plane.Inside(L.x, L.y) && plane.Inside(A.x, A.y), at + "a point is outside the picture");
            }
            Is(seen.Count > 45, $"only {seen.Count} different problems");
        });
        yield return ("exam-functions-mirror-parabola: a wrong a still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-functions-mirror-parabola", first = "The number a of the parabola"; void Then(string then, Func<Bench, string> typed) => AlgebraFollows(id, seed, first, "1/16", then, typed); Then("The equation of the upper edge", _ => "y = 4sqrt(x)"); Then("The inverse of the other half", _ => "y = -4sqrt(x)"); Then("Where a parabola meets its inverse", _ => "(16 ; 16)"); Then("The widest place of the leaf", _ => "4sqrt(2)");
                Then("The domain of the inverse of a part", b => { var t = AlgebraIn(b.Q("The domain of the inverse of a part").Ask).First(o => o.Contains("<= x <=")).Split(new[] { "<= x <=" }, StringSplitOptions.None); return $"({t[0]})^2/16 <= x <= ({t[1]})^2/16"; });
            }
        });
    }
}
