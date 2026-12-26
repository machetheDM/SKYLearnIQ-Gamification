// Tests of the Mathematics exam problems of the topic Algebra. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The numbers of a typed model answer such as x = 2 or x = -3, in order of size.</summary>
    static double[] AlgebraAnswers(Question q) => q.Reply.Model.Split(new[] { " or " }, StringSplitOptions.None).Select(p => Expr.Read(p.Substring(p.IndexOf('=') + 1)).Value).OrderBy(v => v).ToArray();
    static double AlgebraAnswer(Question q) => Expr.Read(q.Reply.Model.Substring(q.Reply.Model.IndexOf('=') + 1)).Value;
    /// <summary>The first piece of mathematics in a question that has this sign in it.</summary>
    static string AlgebraWith(Question q, string sign) => AlgebraIn(q.Ask).First(t => t.Contains(sign));
    /// <summary>Tries many numbers in an inequality, and compares them with the model answer.</summary>
    static void AlgebraTruth(string at, Question q, Func<double, bool> isTrue, double from = -30, double to = 30, double step = 0.25)
    { var set = NumberLine.Read(q.Reply.Model); for (double x = from; x <= to; x += step) Is(set.Has(x) == isTrue(x), $"{at}: {q.Reply.Model} is wrong at {x}"); }
    /// <summary>Follow: a wrong first answer closes the earlier question without marks, and then this typed answer earns full marks.</summary>
    static void AlgebraFollows(string id, int seed, string first, string wrong, string then, Func<Bench, string> typed)
    { var b = new Bench(id, seed); var p = b.Q(first); p.Type(wrong); p.Type(wrong); Is(p.Closed && p.Got == 0, $"{id}: {wrong} should be wrong"); var q = b.Q(then); q.Type(typed(b)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"{id} seed {seed}: {typed(b)} should follow from {wrong}, but {q.Feedback}"); }

    public static IEnumerable<(string, Action)> MathsExamAlgebra()
    {
        yield return ("exam-algebra-garden-path: the answers are right when the garden is measured", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-garden-path", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var size = NumbersList(e.Problem[0]); double l = size[0], w = size[1], planted = NumbersList(e.Problem[2])[0];
                double Bed(double x) => (l - 2 * x) * (w - 2 * x); bool Fits(double x) => x > 0 && 2 * x < w;
                var roots = AlgebraAnswers(b.Q("Solve by factors")); Is(roots.Length == 2 && roots.All(r => Math.Abs(Bed(r) - planted) < 1e-9) && Fits(roots[0]) && !Fits(roots[1]), at + ": the roots"); AlgebraSameRoots(at, AlgebraZeros(AlgebraSides(AlgebraWith(b.Q("Solve by factors"), "="))), b.Q("Solve by factors").Reply.Model);
                var most = b.Q("A quadratic inequality in a real place"); double least = NumbersList(most.Ask)[0]; AlgebraTruth(at, most, x => Fits(x) && Bed(x) >= least - 1e-9, -5, 25, 0.125);
                Close(AlgebraAnswer(b.Q("Quadratic formula in a problem")), Seek(x => l * w - 2 * Bed(x), 0, 0, w / 2), 0.0051, at + ": equal areas");
                var wrong = b.Q("One side must be zero before you use factors"); var f = AlgebraSides(AlgebraIn(wrong.Options[0])[0]); foreach (var t in AlgebraIn(wrong.Options[2])) Is(Math.Abs(f(Expr.Read(t.Split('=')[1]).Value)) > 0.5, at + ": Lwazi's answers must be wrong");
                // The bed in the scene has the size that the text says.
                b.Set("x", 1).Wait(0.05); var plants = b.E.Scene.Props.Where(p => p.Visible).ToArray(); Is(plants.Length > 3 && plants.Length < 96, $"{at}: {plants.Length} plants"); double unit = Math.Min(12.4 / l, 9.6 / w); Is(plants.All(p => Math.Abs(p.At.X) < (l / 2 - 1) * unit), at + ": the plants stand on the path");
            }
        });
        yield return ("exam-algebra-two-pumps: the dam is full at the right time, and only allowed roots are kept", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-two-pumps", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; double d = NumbersList(e.Problem[0])[0], t = NumbersList(e.Problem[1])[0];
                double After(double x, double hours) => hours / x + hours / (x + d); double x = Seek(v => After(v, t), 1, t / 2, 10 * t);
                Close(AlgebraAnswers(b.Q("The quadratic formula"))[1], x, 0.0051, at + ": pump A"); Close(AlgebraAnswer(b.Q("Reject a root and answer the question")), x + d, 0.0051, at + ": pump B"); AlgebraSameRoots(at, AlgebraZeros(AlgebraSides(AlgebraWith(b.Q("The quadratic formula"), "="))), b.Q("The quadratic formula").Reply.Model, 0.0051);
                foreach (double v in AlgebraAnswers(b.Q("Values that are not allowed"))) Is(v == 0 || v + d == 0, at + ": not allowed");
                // Every number that makes the equation true, found by a search, is in the answer; the root of the simplified equation that is not allowed is not.
                var sides = AlgebraWith(b.Q("A root that makes a denominator zero"), "=").Split('='); Expr l = Expr.Read(sides[0]), r = Expr.Read(sides[1]); double F(double v) => l.At(_ => v) - r.At(_ => v); double only = AlgebraAnswer(b.Q("A root that makes a denominator zero")); Close(F(only), 0, 1e-9, at + ": the root");
                for (int i = -400; i <= 400; i++) { double v = i / 20.0 + 0.0003, w = F(v), z = F(v + 0.05); if (Expr.Real(w) && Expr.Real(z) && Math.Abs(w - z) < 1 && w * z < 0) Close(v, only, 0.06, at + ": another root"); }
                // The proof: the discriminant of the equation in the question is positive for every k.
                string text = AlgebraIn(b.Q("Prove that roots are always real").Ask).Last(m => m.Contains('=')).Split('=')[0]; var g = Expr.Read(text); foreach (double k in new[] { 0.01, 0.5, d / 2, 1, 3, 20 }) { double G(double v) => g.At(n => n == "k" ? k : v); double c = G(0), a = (G(1) + G(-1)) / 2 - c, m = (G(1) - G(-1)) / 2; Close(m * m - 4 * a * c, d * d + 4 * k * k, 1e-6 * (1 + k * k), at + ": Delta"); }
                if (seed > 20) continue;
                b.Set("x", Math.Round(x, 1)).Set("time", t).Wait(0.1); double top = b.E.Scene.Shapes.Where(s => s.Visible && (s.Colour == "3B82F6" || s.Colour == "14B8A6")).Max(s => s.Points.Where((_, i) => i % 3 == 1).Max()); Close(top, 4.3, 0.2, at + ": the dam is full");
            }
        });
        yield return ("exam-algebra-safe-depth: every place in the river is tested with the formula that the learner reads", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-safe-depth", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; string rule = AlgebraIn(e.Problem[1]).First(m => m.StartsWith("d =")).Substring(3); var f = Expr.Read(rule); double D(double x) => f.At(n => n == "x" ? x : throw new Exception(n));
                var size = NumbersList(e.Problem[2]); double wide = size[0], needs = size[1]; var banks = AlgebraAnswers(b.Q("Where the product is zero")); AlgebraSameRoots(at, AlgebraZeros(D), b.Q("Where the product is zero").Reply.Model); double l = banks[0], r = banks[1]; Is(l < -2 && r > 2, at + ": the pole must stand in the water");
                bool Enough(double x, double d) => x >= l && x <= r && D(x) >= d - 1e-9;
                var deep = b.Q("Deep enough: a negative x²"); Close(NumbersList(deep.Ask.Substring(deep.Ask.IndexOf("least")))[0], needs, 1e-9, at + ": the same depth"); AlgebraTruth(at, deep, x => Enough(x, needs));
                // The whole bottom of the boat, tested at many places.
                AlgebraTruth(at, b.Q("The whole boat must fit"), x => Enumerable.Range(0, 41).All(i => Enough(x + wide * i / 40, needs)));
                var reeds = b.Q("Outside the critical values, but in the river"); double h = NumbersList(reeds.Ask)[0]; Is(h < needs, at + ": reeds in the way of the boat"); AlgebraTruth(at, reeds, x => x >= l && x <= r && D(x) <= h + 1e-9);
                var free = b.Q("Don't divide an inequality by x"); var side = AlgebraWith(free, ">").Split('>'); Expr u = Expr.Read(side[0]), v = Expr.Read(side[1]); AlgebraTruth(at, free, x => u.At(_ => x) > v.At(_ => x) + 1e-9, -9.9973, 11, 0.01);
                double most = Enumerable.Range(0, 3001).Max(i => D(l + (r - l) * i / 3000)); var none = NumberLine.Read(b.Q("An inequality without a solution").Reply.Model); Is(!none.Has(most - 1e-6) && !none.Has(most) && none.Has(most + 1e-4), $"{at}: the deepest place is {most}");
                // The scene: before question 1.3 the water hides the bottom, and afterwards the reading is the least depth under the boat.
                var first = b.Q("Where the product is zero"); first.Type(first.Reply.Model); b.Set("x", 0.5).Wait(0.05); Is(b.E.Scene.Shapes.Any(s => s.Visible && s.Colour == "8C7A55" && s.Alpha == 1), at + ": the water must be muddy"); if (seed > 30) continue;
                foreach (var q in b.E.Questions) { q.Show(); b.Wait(0.05); Is(b.E.Scene.Planes[0].Numbers == false, at + ": Show gives numbers away in " + q.Number); }
                var fits = b.Q("The whole boat must fit"); fits.Type(fits.Reply.Model); Is(fits.Closed && fits.Got == fits.Marks, fits.Feedback); fits.Prove(); b.Wait(0.05); double left = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "x").Value; Close(D(left + wide), needs, 1e-9, at + ": the boat touches the ground on its right side");
            }
        });
        yield return ("exam-algebra-safe-depth: a wrong range still earns the marks for the boat", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-algebra-safe-depth", seed, "Deep enough: a negative x²", "-1,5 < x < 22", "The whole boat must fit", b => $"-1,5 < x < {22 - NumbersList(((ExamProblem)b.E).Problem[2])[0]}");
        });
        yield return ("exam-algebra-two-pumps: a wrong root still earns the marks for pump B", () => { for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-algebra-two-pumps", seed, "The quadratic formula", "x = -1,11 or x = 3,33", "Reject a root and answer the question", b => Exact.Fixed(3.33 + NumbersList(((ExamProblem)b.E).Problem[0])[0], 2)); });
    }
}
