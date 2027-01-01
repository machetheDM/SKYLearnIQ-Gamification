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

    /// <summary>The set where q·x(x − w)/(x − p) has the given sign to the right of everything, written as the problem writes it.</summary>
    static string FunctionsExamPartsWhere(int right, double w, double p)
    {
        var all = new[] { (0.0, false), (w, false), (p, true) }.OrderBy(o => o.Item1).ToArray(); var parts = new List<string>(); int sign = right; string E(bool open) => open ? "" : "="; string N(double v) => Exact.Num(v);
        for (int i = all.Length; i >= 0; i--, sign = -sign)
            if (sign > 0) parts.Insert(0, i == all.Length ? $"x >{E(all[i - 1].Item2)} {N(all[i - 1].Item1)}" : i == 0 ? $"x <{E(all[0].Item2)} {N(all[0].Item1)}" : $"{N(all[i - 1].Item1)} <{E(all[i - 1].Item2)} x <{E(all[i].Item2)} {N(all[i].Item1)}");
        return string.Join(" or ", parts);
    }
}
