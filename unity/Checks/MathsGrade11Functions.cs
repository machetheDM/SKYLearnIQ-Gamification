using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The Grade 11 problems of MathsTopic.Functions.</summary>
    public static IEnumerable<(string, Action)> MathsGrade11Functions()
    {
        yield return ("exam-functions-g11-neon-sign: the answers are right when the tube is searched", () =>
        {
            var seen = new HashSet<string>(); var shapes = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-functions-g11-neon-sign", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); seen.Add(e.Problem[0]);
                var f = FunctionsRead(Notation.Split(e.Problem[0]).First(t => t.StartsWith("f(x) =")));
                // The asymptotes by a search: far away, and where f has no value or becomes very large.
                double q = Math.Round(f(1e8), 5), p = Enumerable.Range(-9, 19).First(i => !Expr.Real(f(i)) || Math.Abs(f(i + 1e-7)) > 1e5); Close(Math.Round(f(-1e8), 5), q, 1e-6, at + "the same asymptote on both sides");
                // 1.1: the last line of the solution is the same function, and is the form that the question asks.
                var form = Q("A hyperbola as one fraction and in the form a/(x − p) + q"); var said = FunctionsRead(Notation.Split(form.Ask).First(t => t.StartsWith("f(x) ="))); var last = FunctionsRead("y" + form.Steps.Lines.Last().Trim('`'));
                foreach (double v in new[] { -7.3, -1.5, 0.25, 2.75, 9.1 }) if (Math.Abs(v - p) > 0.1) { Close(said(v), f(v), 1e-9, at + "the form in the question"); Close(last(v), f(v), 1e-9, at + "the last line"); }
                foreach (var extra in form.Steps.Extra) { var wrong = FunctionsRead(extra.Trim('`')); Is(new[] { -3.3, 1.7, 6.1 }.Any(v => Math.Abs(v - p) > 0.1 && Math.Abs(wrong(v) - f(v)) > 1e-6), at + "the wrong line is wrong"); }
                // 1.2: y is in the range exactly when f(x) = y has a root.
                var range = NumberLine.Read(Q("Range of a hyperbola").Reply.Model); foreach (double y in new[] { q - 4.5, q - 0.25, q + 0.25, q + 4.5 }) Is(range.Has(y) == (FunctionsZeros(v => f(v) - y, step: 0.05).Count >= 1), at + "the range"); Is(!range.Has(q), at + "q is not in the range");
                // 1.3: the only x-intercept.
                var zeros = FunctionsZeros(f, step: 0.05); Is(zeros.Count == 1, at + "one x-intercept"); double A = zeros[0]; var own = NumbersIn(Q("x-intercept of a hyperbola").Reply.Model); Close(own.x, A, 1e-6, at + "A"); Close(own.y, 0, 1e-9, at + "A");
                // 1.4: y = a/x moved as the right answer says is f.
                var move = Q("Describe a translation of a hyperbola"); double a = Expr.Read(Regex.Match(move.Ask, @"y = (-?\d+)/x").Groups[1].Value).Value;
                var m = Regex.Match(move.Options[move.Right], @"^(\d+) units? to the (right|left) and (\d+) units? (up|down)$"); Is(m.Success, at + "the words of the translation");
                double dx = double.Parse(m.Groups[1].Value) * (m.Groups[2].Value == "right" ? 1 : -1), dy = double.Parse(m.Groups[3].Value) * (m.Groups[4].Value == "up" ? 1 : -1);
                foreach (double v in new[] { -6.2, -0.7, 1.3, 4.4 }) if (Math.Abs(v - p) > 0.1) Close(a / (v - dx) + dy, f(v), 1e-9, at + "the translation");
                for (int i = 0; i < move.Options.Length; i++) if (i != move.Right) { var w = Regex.Match(move.Options[i], @"^(\d+) units? to the (right|left) and (\d+) units? (up|down)$"); double wx = double.Parse(w.Groups[1].Value) * (w.Groups[2].Value == "right" ? 1 : -1), wy = double.Parse(w.Groups[3].Value) * (w.Groups[4].Value == "up" ? 1 : -1); Is(wx != dx || wy != dy, at + "a wrong translation is the right one"); }
                // 1.5: g(x) = f(−x) has a value exactly in the domain.
                var domain = NumberLine.Read(Q("Domain after a reflection in the y-axis").Reply.Model); for (int i = -12; i <= 12; i++) Is(domain.Has(i) == Expr.Real(f(-i)), at + "the domain of g");
                // 1.6: the range of h(x) = −f(x) + t, by a search.
                var second = Q("Range after a reflection and a shift"); double t = Expr.Read(Regex.Match(second.Ask, @"-f\(x\) ([+-] \d+)").Groups[1].Value.Replace(" ", "")).Value; double H(double v) => -f(v) + t;
                var hr = NumberLine.Read(second.Reply.Model); double gap = Math.Round(H(1e8), 5); foreach (double y in new[] { gap - 3.5, gap - 0.25, gap + 0.25, gap + 3.5 }) Is(hr.Has(y) == (FunctionsZeros(v => H(v) - y, step: 0.05).Count >= 1), at + "the range of h"); Is(!hr.Has(gap), at + "the asymptote of h");
                // 1.7: the sign of x·f(x) at every quarter.
                var product = Q("Where x times a hyperbola is not negative or not positive"); bool more = product.Ask.Contains(">="); AlgebraTruth(at, product, v => Expr.Real(f(v)) && (more ? v * f(v) >= -1e-9 : v * f(v) <= 1e-9), -20, 20, 0.125);
                // 1.8: A′ is on the graph, and the fold line through the meeting point of the asymptotes is the perpendicular bisector of AA′.
                var image = Q("Image of a point in an axis of symmetry of a hyperbola"); var P = NumbersIn(image.Reply.Model); bool up = image.Ask.Contains("positive gradient"); double s = up ? 1 : -1;
                Close(f(P.x), P.y, 1e-9, at + "A′ is on f"); double mx = (A + P.x) / 2, my = P.y / 2; Close(my, q + s * (mx - p), 1e-9, at + "the middle of AA′ is on the axis"); Close((P.x - A) + s * P.y, 0, 1e-9, at + "AA′ is perpendicular to the axis");
                Is(Math.Abs(P.x - A) + Math.Abs(P.y) > 1e-6, at + "A′ is another point"); shapes.Add($"{up}{more}{Math.Sign(a)}{Math.Sign(q)}");
                if (seed > 40) continue;
                // The scene: the technician stands on the floor at x, the reading is f(x), and the points are inside the picture.
                var plane = e.Scene.Planes[0]; var man = e.Scene.Props.First(o => o.Model.Name == "FunctionsPerson"); foreach (var o in e.Questions) Bench.Answer(o);
                foreach (double v in new[] { p - 1.5, p + 0.75, A }) { if (v < b.E.Controls.OfType<LabSlider>().First().Min || v > b.E.Controls.OfType<LabSlider>().First().Max) continue; b.Set("x", Math.Round(v * 4) / 4).Wait(0.04); var here = plane.Of(man.At); Close(here.x, Math.Round(v * 4) / 4, 1e-9, at + "the technician"); Close(here.y, 0, 1e-9, at + "the technician"); }
                foreach (var (x, y) in new[] { (A, 0.0), (P.x, P.y), (0, 0), (p, q) }) Is(plane.Inside(x, y), $"{at}({x} ; {y}) is outside the picture");
            }
            Is(seen.Count > 100 && shapes.Count == 16, $"only {seen.Count} different problems and {shapes.Count} kinds");
        });
        yield return ("exam-functions-g11-neon-sign: a wrong A still earns the marks for the inequality and the image", () =>
        {
            const string id = "exam-functions-g11-neon-sign", zero = "x-intercept of a hyperbola";
            for (int seed = 1; seed <= 20; seed++)
            {
                double P(Bench b) => Enumerable.Range(-9, 19).First(i => !Expr.Real(FunctionsRead(Notation.Split(((ExamProblem)b.E).Problem[0]).First(t => t.StartsWith("f(x) =")))(i)));
                double Q(Bench b) => Math.Round(FunctionsRead(Notation.Split(((ExamProblem)b.E).Problem[0]).First(t => t.StartsWith("f(x) =")))(1e8), 5);
                // A wrong x-intercept at 11 (or −11 when the asymptote is at 11's side) keeps the same asymptote.
                double W(Bench b) => P(b) == 11 ? -11 : 11; string Wrong(Bench b) => $"({W(b)} ; 0)";
                FunctionsFollows(id, seed, zero, Wrong, "Image of a point in an axis of symmetry of a hyperbola", b =>
                {
                    bool up = b.Q("Image of a point in an axis of symmetry of a hyperbola").Ask.Contains("positive gradient"); double p = P(b), q = Q(b), w = W(b);
                    return up ? $"({Exact.Num(p - q)} ; {Exact.Num(w - p + q)})" : $"({Exact.Num(p + q)} ; {Exact.Num(p + q - w)})";
                });
                FunctionsFollows(id, seed, zero, Wrong, "Where x times a hyperbola is not negative or not positive", b =>
                {
                    var asked = b.Q("Where x times a hyperbola is not negative or not positive"); bool more = asked.Ask.Contains(">="); double p = P(b), q = Q(b), w = W(b);
                    return FunctionsExamPartsWhere(more ? Math.Sign(q) : -Math.Sign(q), w, p);
                });
            }
        });
    }

    /// <summary>The Grade 11 parabola and line: the dolphin and the fishing line.</summary>
    public static IEnumerable<(string, Action)> MathsGrade11Parabola()
    {
        const string id = "exam-functions-g11-dolphin-line";
        /// The turning point D, the y-intercept B, the rail g and the gradient n of the tangent in question 1.6, read from the words of the problem.
        (double p, double q, double b, Func<double, double> g, double n) Given(Bench b)
        {
            var e = (ExamProblem)b.E; var words = Notation.Split(e.Problem[0]); var bb = NumbersIn(words.First(t => t.StartsWith("B(")));
            // With the roots given, D is halfway between them, on a parabola y = a(x − x1)(x − x2) through B.
            (double x, double y) d; if (words.Any(t => t.StartsWith("D("))) d = NumbersIn(words.First(t => t.StartsWith("D("))); else { double x1 = NumbersIn(words.First(t => t.StartsWith("A("))).x, x2 = NumbersIn(words.First(t => t.StartsWith("N("))).x, a = bb.y / (x1 * x2), m = (x1 + x2) / 2; d = (m, a * (m - x1) * (m - x2)); }
            var g = FunctionsRead(Notation.Split(e.Problem[2]).First(t => t.StartsWith("g(x) ="))); double n = double.Parse(Regex.Match(b.Q("A line that touches a parabola").Ask, @"`y = (-?\d+)x \+ c`").Groups[1].Value);
            return (d.x, d.y, bb.y, g, n);
        }
        (double a, double b, double c) Coefficients(Func<double, double> f) => ((f(1) + f(-1) - 2 * f(0)) / 2, (f(1) - f(-1)) / 2, f(0));
        yield return (id + ": the answers are right when the path and the fishing line are searched", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); FunctionsSlips(e, at); seen.Add(string.Join("|", e.Problem) + Q("Where a quotient of two graphs is positive or negative").Ask + Q("A line that touches a parabola").Ask);
                var (p, q, yb, g, n) = Given(b);
                // 1.1: the equation goes through B, has its turning point at D, opens downwards, and is in the form y = ax^2 + bx + c.
                var equation = Q("Equation of a parabola from its turning point or its roots, and a point"); var f = FunctionsRead(equation.Reply.Model); Is(!equation.Reply.Model.Contains("("), at + "the form ax^2 + bx + c");
                Close(f(0), yb, 1e-9, at + "B is on f"); Close(f(p), q, 1e-9, at + "D is on f"); Close(f(p - 1.3), f(p + 1.3), 1e-9, at + "D is on the axis of symmetry"); Is(f(p + 0.5) < q && f(p - 0.5) < q, at + "D is the highest point");
                var zeros = FunctionsZeros(f, step: 0.05); Is(zeros.Count == 2, at + "two x-intercepts"); double A = zeros[0], N = zeros[1]; Close(g(A), 0, 1e-9, at + "the rail goes through A");
                // 1.2: the average gradient from A to D.
                Close(Expr.Read(Q("Average gradient of a parabola between two points").Reply.Model).Value, (f(p) - f(A)) / (p - A), 1e-9, at + "the average gradient");
                // 1.3: E is the other place where the rail meets the jet.
                var meet = FunctionsZeros(v => f(v) - g(v), step: 0.05).Where(v => Math.Abs(v - A) > 1e-6).ToList(); Is(meet.Count == 1, at + "one more meeting point"); var E = NumbersIn(Q("Where a line meets a parabola again").Reply.Model);
                Close(E.x, meet[0], 1e-6, at + "E"); Close(E.y, g(meet[0]), 1e-6, at + "E");
                // 1.4: the sign of g(x)/f(x) at every eighth.
                var quotient = Q("Where a quotient of two graphs is positive or negative"); bool less = quotient.Ask.Contains("< 0");
                AlgebraTruth(at, quotient, v => Math.Abs(f(v)) > 1e-9 && (less ? g(v) / f(v) < 0 : g(v) / f(v) > 0), -20, 20, 0.125);
                // 1.5: f(x) = k has two roots of opposite signs exactly for the values of k in the answer.
                var ks = NumberLine.Read(Q("Values of k for roots with opposite signs").Reply.Model);
                Is(!ks.Has(yb) && ks.Has(yb - 1e-6), at + "B is the end of the values of k"); foreach (double k in new[] { yb - 6, yb - 0.25, yb + 0.25, (yb + q) / 2, q + 0.5 }) { var r = FunctionsZeros(v => f(v) - k, step: 0.01); Is(ks.Has(k) == (r.Count == 2 && r[0] * r[1] < 0), $"{at}the roots for k = {k}"); }
                // 1.6: f(x) − (nx + c) has a double root.
                double c = Expr.Read(Q("A line that touches a parabola").Reply.Model).Value; var (ka, kb, kc) = Coefficients(v => f(v) - n * v - c); Close(kb * kb - 4 * ka * kc, 0, 1e-7, at + "the tangent");
                // 1.7: the line goes through D and is perpendicular to g.
                var across = FunctionsRead(Q("Line through a point, perpendicular to another line").Reply.Model); Close(across(p), q, 1e-9, at + "the line through D"); Close((across(1) - across(0)) * (g(1) - g(0)), -1, 1e-9, at + "perpendicular");
                // 1.8: the greatest vertical distance between A and E, by a search.
                double most = double.MinValue; for (double v = Math.Min(A, E.x); v <= Math.Max(A, E.x); v += 0.001) most = Math.Max(most, f(v) - g(v)); Close(Expr.Read(Q("Greatest vertical distance between a parabola and a line").Reply.Model).Value, most, 1e-5, at + "the greatest distance");
                kinds.Add($"{less}{Math.Sign(g(1) - g(0))}{Math.Sign(p)}{e.Problem[0].Contains("D(")}");
                if (seed > 40) continue;
                // The scene: the dolphin is on its path at x, and the points are inside the picture.
                var plane = e.Scene.Planes[0]; var dolphin = e.Scene.Props.First(o => o.Model.Name == "FunctionsDolphin"); foreach (var o in e.Questions) Bench.Answer(o); var slider = b.E.Controls.OfType<LabSlider>().First();
                foreach (double v in new[] { A, p, E.x }) { if (v < slider.Min || v > slider.Max) continue; double u = Math.Round(v * 4) / 4; b.Set("x", u).Wait(0.04); var here = plane.Of(dolphin.At); Close(here.x, u, 1e-6, at + "the dolphin"); Close(here.y, f(u), 1e-6, at + "the dolphin"); }
                foreach (var (x, y) in new[] { (A, 0.0), (N, 0.0), (p, q), (0, yb), (E.x, E.y) }) Is(plane.Inside(x, y), $"{at}({x} ; {y}) is outside the picture");
            }
            Is(seen.Count > 100 && kinds.Count == 16, $"only {seen.Count} different problems and {kinds.Count} kinds");
        });
        yield return (id + ": a wrong equation of the path still earns the marks for what follows from it", () =>
        {
            const string first = "Equation of a parabola from its turning point or its roots, and a point";
            string Wrong(Bench b) { var m = b.Q(first).Reply.Model; return $"y = 2({m.Substring(m.IndexOf('=') + 1).Trim()})"; }
            for (int seed = 1; seed <= 20; seed++)
            {
                Func<double, double> Twice(Bench b) { var f = FunctionsRead(b.Q(first).Reply.Model); return v => 2 * f(v); }
                FunctionsFollows(id, seed, first, Wrong, "Average gradient of a parabola between two points", b => { var (p, q, _, g, _) = Given(b); var f = Twice(b); double A = FunctionsZeros(f, step: 0.05)[0]; return Exact.Num((f(p) - f(A)) / (p - A)); });
                FunctionsFollows(id, seed, first, Wrong, "Where a line meets a parabola again", b =>
                {
                    var (_, _, _, g, _) = Given(b); var f = Twice(b); double A = FunctionsZeros(f, step: 0.05)[0]; double u = FunctionsZeros(v => f(v) - g(v), step: 0.01).First(v => Math.Abs(v - A) > 1e-6);
                    return $"({Exact.Num(u)} ; {Exact.Num(g(u))})";
                });
                FunctionsFollows(id, seed, first, Wrong, "Greatest vertical distance between a parabola and a line", b => { var (_, _, _, g, _) = Given(b); var (a, bb, c) = Coefficients(v => Twice(b)(v) - g(v)); return Exact.Num(c - bb * bb / (4 * a)); });
                FunctionsFollows(id, seed, first, Wrong, "A line that touches a parabola", b => { var (_, _, _, _, n) = Given(b); var (a, bb, c) = Coefficients(Twice(b)); bb -= n; return Exact.Num(c - bb * bb / (4 * a)); });
            }
        });
    }

    /// <summary>The Grade 11 exponential graph and a line: the mural on the hall wall.</summary>
    public static IEnumerable<(string, Action)> MathsGrade11Exponential()
    {
        const string id = "exam-functions-g11-school-mural";
        yield return (id + ": the answers are right when the curve and the line are searched", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var bench = new Bench(id, seed); var e = (ExamProblem)bench.E; string at = $"seed {seed}: "; Question Q(string c) => bench.Q(c); FunctionsSlips(e, at);
                var words = Notation.Split(e.Problem[0]); string given = words.First(w => w.StartsWith("f(x) =")); var C = NumbersIn(words.First(w => w.StartsWith("C(")));
                // 1.2: b is positive, and with it the curve goes through C.
                double b = Expr.Read(Q("Base of an exponential graph from a point").Reply.Model).Value; Is(b > 0 && Math.Abs(b - 1) > 1e-9, at + "b"); var f = FunctionsRead(given.Replace("b", $"({Q("Base of an exponential graph from a point").Reply.Model})"));
                Close(f(C.x), C.y, 1e-9, at + "C is on f"); seen.Add(e.Problem[0] + Q("Where an exponential graph is below or above a line").Ask + Q("Equation after a reflection in the y-axis and a shift").Ask);
                // 1.1: the asymptote, far away on the flat side.
                double far = b > 1 ? -60 : 60, q = f(far); Is(Regex.IsMatch(Q("Asymptote of an exponential graph").Reply.Model, @"^y = "), at + "a horizontal asymptote"); Close(Expr.Read(Q("Asymptote of an exponential graph").Reply.Model.Substring(4)).Value, q, 1e-6, at + "the asymptote");
                // 1.3 and 1.4: the intercepts.
                var B = NumbersIn(Q("y-intercept of an exponential graph").Reply.Model); Close(B.x, 0, 1e-12, at + "B"); Close(B.y, f(0), 1e-9, at + "B");
                var zeros = FunctionsZeros(f, step: 0.01); Is(zeros.Count == 1, at + "one x-intercept"); var A = NumbersIn(Q("x-intercept of an exponential graph").Reply.Model); Close(A.x, zeros[0], 1e-6, at + "A"); Close(A.y, 0, 1e-12, at + "A");
                // 1.5: y is in the range exactly when f(x) = y has a root.
                var range = NumberLine.Read(Q("Range of an exponential graph").Reply.Model); foreach (double y in new[] { q - 5, q - 0.5, q + 0.5, q + 5 }) Is(range.Has(y) == (FunctionsZeros(v => f(v) - y, -40.0137, 40, 0.05).Count == 1), $"{at}the range at {y}"); Is(!range.Has(q), at + "the asymptote is not in the range");
                // 1.6: g goes through A and B.
                var g = FunctionsRead(Q("Equation of a line through two intercepts").Reply.Model); Close(g(A.x), 0, 1e-9, at + "g through A"); Close(g(0), B.y, 1e-9, at + "g through B");
                // 1.7: at every eighth.
                var ask = Q("Where an exponential graph is below or above a line"); bool under = ask.Ask.Contains("<="); AlgebraTruth(at, ask, v => under ? f(v) <= g(v) + 1e-9 : f(v) >= g(v) - 1e-9, -20, 20, 0.125);
                // 1.8: h(x) = f(−x) − t.
                var last = Q("Equation after a reflection in the y-axis and a shift"); double t = double.Parse(Regex.Match(last.Ask, @"moved (\d+) unit").Groups[1].Value); var h = FunctionsRead(last.Reply.Model);
                foreach (double v in new[] { -3.5, -1, 0.5, 2.25, 4 }) Close(h(v), f(-v) - t, 1e-6 * Math.Max(1, Math.Abs(f(-v))), at + "h");
                kinds.Add($"{b > 1}{f(1) > f(0)}{under}");
                if (seed > 40) continue;
                // The scene: P is on f and Q is on g at x, and the points are inside the picture.
                var plane = e.Scene.Planes[0]; foreach (var o in e.Questions) Bench.Answer(o); var slider = bench.E.Controls.OfType<LabSlider>().First();
                foreach (var (x, y) in new[] { (A.x, 0.0), (0, B.y), (C.x, C.y), (0, q) }) Is(plane.Inside(x, y), $"{at}({x} ; {y}) is outside the picture");
                Is(slider.Min <= Math.Min(A.x, 0) && slider.Max >= Math.Max(A.x, 0), at + "the painter reaches A and B");
            }
            Is(seen.Count > 100 && kinds.Count == 8, $"only {seen.Count} different problems and {kinds.Count} kinds");
        });
        yield return (id + ": a wrong b or a wrong B still earns the marks for what follows from it", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                Func<double, double> With(Bench bench, double b) => FunctionsRead(Notation.Split(((ExamProblem)bench.E).Problem[0]).First(w => w.StartsWith("f(x) =")).Replace("b", $"({b})"));
                FunctionsFollows(id, seed, "Base of an exponential graph from a point", "5", "y-intercept of an exponential graph", bench => $"(0 ; {Exact.Num(With(bench, 5)(0), 6)})");
                FunctionsFollows(id, seed, "y-intercept of an exponential graph", "(0 ; 11)", "Equation of a line through two intercepts", bench => { double xa = NumbersIn(bench.Q("x-intercept of an exponential graph").Reply.Model).x; return $"y = {Exact.Num(-11 / xa, 6)}x + 11"; });
            }
        });
    }

    /// <summary>The set where q·x(x − w)/(x − p) has the given sign to the right of everything, written as the problem writes it.</summary>
    static string FunctionsExamPartsWhere(int right, double w, double p)
    {
        var all = new[] { (0.0, false), (w, false), (p, true) }.OrderBy(o => o.Item1).ToArray(); var parts = new List<string>(); int sign = right; string E(bool open) => open ? "" : "="; string N(double v) => Exact.Num(v);
        for (int i = all.Length; i >= 0; i--, sign = -sign)
            if (sign > 0) parts.Insert(0, i == all.Length ? $"x >{E(all[i - 1].Item2)} {N(all[i - 1].Item1)}" : i == 0 ? $"x <{E(all[0].Item2)} {N(all[0].Item1)}" : $"{N(all[i - 1].Item1)} <{E(all[i - 1].Item2)} x <{E(all[i].Item2)} {N(all[i].Item1)}");
        return string.Join(" or ", parts);
    }
}
