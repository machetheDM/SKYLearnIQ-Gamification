// Tests of the Mathematics exam problems of the topic Calculus. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamCalculus()
    {
        yield return ("exam-calculus-first-principles: the answers agree with the rides, measured another way", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-first-principles", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var given = Notation.Split(e.Problem[1]);
                Expr Given(string name) => Expr.Read(given.First(t => t.StartsWith(name + "(x) =")).Split('=')[1]); double On(Expr of, double x, double h = 0) => of.At(n => n == "x" ? x : h);
                Expr f = Given("f"), g = Given("g"), p = Given("p"); double Gradient(Expr of, double x) => (On(of, x + 1e-5) - On(of, x - 1e-5)) / 2e-5;
                Expr sum = Expr.Read(b.Q("First principles: f(x + h)").Reply.Model), over = Expr.Read(b.Q("First principles: the difference divided by h").Reply.Model), slope = Expr.Read(b.Q("First principles: let h go to 0").Reply.Model);
                foreach (double x in new[] { 0.3, 1.7, 4.1 })
                {
                    foreach (double h in new[] { 0.2, -1.3, 2.9 }) { Close(On(sum, x, h), On(f, x + h), 1e-9, at + "f(x + h)"); Close(On(over, x, h), (On(f, x + h) - On(f, x)) / h, 1e-9, at + "the quotient"); }
                    Close(On(slope, x), Gradient(f, x), 1e-5, at + "f'(x)");
                }
                // Every line of 1.2 has the value of the gradient of a secant, and only the last one has no h. One of the extra lines is wrong, and the other has no lim.
                var steps = b.Q("First principles for a hyperbola, with notation").Steps; string Inner(string line) { string t = Notation.Split(line)[1]; int c = t.IndexOf("col( ; "); return c >= 0 ? t.Substring(c + 7, t.Length - c - 8) : t.Split('=').Last(); }
                Is(steps.Lines.Length == 6 && steps.Lines.Take(5).All(l => l.Contains("lim_(h->0)")) && !steps.Lines[5].Contains("lim") && !steps.Extra[0].Contains("lim"), at + "notation");
                foreach (double x in new[] { 0.8, 2.3 }) { double want = (On(g, x + 0.4) - On(g, x)) / 0.4; for (int i = 1; i < 5; i++) Close(On(Expr.Read(Inner(steps.Lines[i])), x, 0.4), want, 1e-9, $"{at}line {i + 1}"); Close(On(Expr.Read(Inner(steps.Lines[5])), x), Gradient(g, x), 1e-4, at + "g'(x)"); Is(Math.Abs(On(Expr.Read(Inner(steps.Extra[1])), x, 0.4) - want) > 0.01, at + "the extra line is wrong"); }
                var gaps = b.Q("First principles for a straight line").Gaps.All; string Right(int i) => Notation.Split(gaps[i].Options[gaps[i].Right])[1].Replace("lim_(h->0) ", "");
                Close(On(Expr.Read(Right(0)), 1.3, 0.7), On(p, 2), 1e-9, at + "p(x + h)"); Close(On(Expr.Read(Right(1)), 1.3, 0.7), On(p, 2) - On(p, 1.3), 1e-9, at + "p(x + h) - p(x)"); foreach (int i in new[] { 2, 3 }) Close(Expr.Read(Right(i)).Value, Gradient(p, 1), 1e-6, at + "p'(x)");
                // The highest line with the gradient of the ramp that still meets the hill touches it at T.
                double fall = On(p, 0) - On(p, 1), best = double.MinValue, where = 0; for (int i = 0; i <= 14000; i++) { double x = i / 2000.0, v = On(f, x) + fall * x; if (v > best) { best = v; where = x; } }
                var touch = b.Q("Where the tangent is parallel to a line"); double t = Expr.Read(touch.Reply.Model).Value; Close(t, where, 0.001, at + "T"); Is(On(f, t) > 1, at + "T is on the hill, above the ground");
                var limit = b.Q("Recognise a limit as a derivative"); string of = Notation.Split(limit.Ask)[1]; double near = On(Expr.Read(Inner("`" + of + "`")), 0, 1e-6); Close(Expr.Read(limit.Reply.Model).Value, near, 1e-4, at + "the limit");
                foreach (var way in new[] { touch, limit }) { Bench.Answer(way); way.Prove(); b.Wait(0.1); Close(NumbersList(b.Read("Gradient"))[0], way == touch ? -fall : near, 0.001, at + "the scene shows " + way.Concept); }
            }
        });
        yield return ("exam-calculus-first-principles: the gradient is hidden while it would answer a question", () =>
        {
            var b = new Bench("exam-calculus-first-principles", 4); foreach (int r in new[] { 0, 1, 2 }) { b.Pick("ride", b.E.Controls.OfType<LabChoice>().First().Options[r]); b.Wait(0.1); Is(b.Read("Gradient") == "?", "ride " + r); }
            Bench.Answer(b.Q("First principles: let h go to 0")); b.Q("First principles: let h go to 0").Prove(); b.Wait(0.1); Is(b.Read("Gradient") != "?", "Prove shows it"); b.Set("x", 2); b.Wait(0.1); Is(b.Read("Gradient") == "?", "P has moved, so the gradient would help with T");
        });
        yield return ("exam-calculus-first-principles: a wrong f(x + h) still earns the marks that follow from it", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-calculus-first-principles", seed); void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed, q.Concept + " is closed"); }
                Question one = b.Q("First principles: f(x + h)"), two = b.Q("First principles: the difference divided by h"), three = b.Q("First principles: let h go to 0"), four = b.Q("Where the tangent is parallel to a line");
                var f = Expr.Read(Notation.Split(((ExamProblem)b.E).Problem[1])[1].Split('=')[1]); double F(double x) => f.At(_ => x); double a = -(F(1) + F(-1)) / 2, c = F(1) + a, m = -NumbersList(Notation.Split(((ExamProblem)b.E).Problem[1])[7].Split('=')[1])[0];
                Twice(one, one.Slips.First(s => s.Code == "square-of-a-sum").Typed()); Is(one.Got == 0, "a wrong square");
                Twice(two, $"-{Exact.Num(a)}h + {Exact.Num(c)}"); Is(two.Got == two.Marks && two.Codes.Contains("follow-through"), $"seed {seed}: 1.1.2 follows: {two.Got} {two.Feedback}");
                // With a wrong derivative of kx + c, the place of T follows from it.
                b = new Bench("exam-calculus-first-principles", seed); three = b.Q("First principles: let h go to 0"); four = b.Q("Where the tangent is parallel to a line"); Twice(three, $"{Exact.Num(a)}x + {Exact.Num(c)}"); Is(three.Got == 0, "a wrong derivative");
                Twice(four, new Fraction((long)Math.Round(-m - c), (long)Math.Round(a)).ToString()); Is(four.Got == four.Marks && four.Codes.Contains("follow-through"), $"seed {seed}: 1.4 follows: {four.Feedback}");
            }
        });
    }
}
