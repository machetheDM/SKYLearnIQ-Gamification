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
        yield return ("exam-algebra-hidden-quadratic: every root is found by a search, and the bar in the scene has the right length", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-hidden-quadratic", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var start = NumbersList(e.Problem[2])[0]; bool triple = e.Problem[1].Contains("3 times");
                // The numbers in the dishes, hour by hour, from the words of the problem only.
                var a = new List<double> { 1 }; var c = new List<double> { start }; for (int h = 0; h < 9; h++) { a.Add(a[h] * (triple ? 3 : 2)); c.Add(c[h] / (triple ? 3 : 2)); }
                var times = b.Q("Go back from k to x"); double total = AlgebraIn(times.Ask).Where(m => m.Contains('=')).Select(m => Expr.Read(m.Split('=')[1]).Value).First(); var hours = Enumerable.Range(0, 10).Where(h => Math.Abs(a[h] + c[h] - total) < 1e-9).Select(h => (double)h).ToArray();
                Is(hours.Length == 2 && hours.SequenceEqual(AlgebraAnswers(times)) && hours[0] > 1, at + ": the two times");
                // Dish B in terms of k.
                var inK = Expr.Read(b.Q("A power in terms of k").Reply.Model); for (int h = 0; h < 6; h++) Close(inK.At(_ => a[h]), c[h], 1e-9, at + ": dish B");
                List<double> Zeros(string equation, string letter, double from, double to) => AlgebraZeros(AlgebraSides(equation, letter), from, to, 9000);
                AlgebraSameRoots(at + " k", Zeros(AlgebraIn(b.Q("Multiply by k to get a quadratic").Ask)[1], "k", 0.0137, 300), b.Q("Multiply by k to get a quadratic").Reply.Model);
                AlgebraSameRoots(at + " exponent", Zeros(AlgebraWith(b.Q("An exponent with 2x: the k-method"), "="), "x", -6.0137, 9), b.Q("An exponent with 2x: the k-method").Reply.Model);
                AlgebraSameRoots(at + " root", Zeros(AlgebraWith(b.Q("A quadratic in the root of x"), "="), "x", 0.0037, 90), b.Q("A quadratic in the root of x").Reply.Model);
                double g = triple ? 3 : 2, low = Enumerable.Range(0, 80001).Min(i => { double v = Math.Pow(g, i / 10000.0); return v + start / v; }); Close(Expr.Read(b.Q("The smallest total, with the discriminant").Reply.Model).Value, low, 1e-4, at + ": the smallest total");
                // The scene: Show never tells the time or a number, and after question 1.3 the bar is as long as the total.
                foreach (var q in b.E.Questions.Where(q => q.Show != null)) { q.Show(); b.Wait(1); Is(b.E.Controls.OfType<LabSlider>().First(s => s.Id == "x").Max == 1, at + ": the learner can run to the answer"); } if (seed > 30) continue;
                double Right(string colour) => b.E.Scene.Shapes.First(s => s.Colour == colour).Points.Where((_, i) => i % 3 == 0).Max(); times.Type(times.Reply.Model); Is(times.Got == times.Marks, times.Feedback); times.Prove(); b.Wait(3); Close(b.E.Controls.OfType<LabSlider>().First(s => s.Id == "x").Value, hours[1], 1e-9, at + ": Prove shows the second time"); Is(b.E.Readings.Any(r => r.Value() == "?"), at + ": the readings give the smallest total away");
                foreach (double h in hours) { b.Set("x", h).Wait(3); Close(Right("EF4444"), Right("0F172A") - 0.02, 0.01, $"{at}: the bar ends at the line after {h} hours"); int Domes(string colour) => b.E.Scene.Shapes.First(s => s.Colour == colour).Points.Length / 24; Is(Domes("2563EB") == a[(int)h] && Domes("DC2626") == c[(int)h], $"{at}: {Domes("2563EB")} and {Domes("DC2626")} dots after {h} hours"); }
            }
        });
        yield return ("exam-algebra-hidden-quadratic: wrong values of k still earn the marks for x", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-algebra-hidden-quadratic", seed, "Multiply by k to get a quadratic", ((ExamProblem)new Bench("exam-algebra-hidden-quadratic", seed).E).Problem[1].Contains("3 times") ? "k = 3 or k = -9" : "k = 2 or k = -8", "Go back from k to x", b => "x = 1");
        });
        yield return ("exam-algebra-two-pumps: a wrong root still earns the marks for pump B", () => { for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-algebra-two-pumps", seed, "The quadratic formula", "x = -1,11 or x = 3,33", "Reject a root and answer the question", b => Exact.Fixed(3.33 + NumbersList(((ExamProblem)b.E).Problem[0])[0], 2)); });
        yield return ("exam-algebra-ladder-surd: the height is found by a search with a real ladder, and every root is tested", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-ladder-surd", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; double longer = NumbersList(e.Problem[1])[0], rule = NumbersList(e.Problem[2])[0]; bool less = e.Problem[2].Contains("less than");
                // The foot is moved along the ground until a ladder of the right length reaches the height.
                double Foot(double h) => Seek(f => Math.Sqrt(h * h + f * f) - h - longer, 0, 0, 40); double Wanted(double h) => less ? h - rule : rule - h;
                var fits = new List<double>(); for (double h = 0.5; h <= 60; h += 0.5) if (Math.Abs(Foot(h) - Wanted(h)) < 1e-6) fits.Add(h); var solve = b.Q("Square both sides and test the roots"); Is(fits.Count == 1, at + ": one height"); Close(AlgebraAnswer(solve), fits[0], 1e-9, at + ": the height"); AlgebraSameRoots(at, AlgebraZeros(AlgebraSides(AlgebraWith(solve, "=")), 0.0037, 80), solve.Reply.Model);
                AlgebraTruth(at, b.Q("A root is never negative"), h => Wanted(h) >= 0); var show = b.Q("An equation with a root from Pythagoras"); var root = Expr.Read(AlgebraWith(show, "f =").Split('=')[1]); foreach (double h in new[] { 1.5, 4, 13 }) Close(root.At(_ => h), Foot(h), 1e-6, at + ": f");
                foreach (string name in new[] { "Get the root alone first", "A root inside a root" }) { var q = b.Q(name); double from = name.StartsWith("Get") ? -8 : 0.0021; AlgebraSameRoots(at + " " + name, AlgebraZeros(AlgebraSides(AlgebraWith(q, "=")), from, name.StartsWith("Get") ? 92 : 2, 20000), q.Reply.Model); }
                // Show never lets the learner slide the foot to the post.
                var slider = b.E.Controls.OfType<LabSlider>().First(); foreach (var q in b.E.Questions.Where(q => q.Show != null)) { q.Show(); b.Wait(0.05); bool post = b.E.Scene.Shapes.Any(s => s.Visible && s.Colour == "10B981" && s.Alpha == 1); Is(!post || fits[0] < slider.Min || fits[0] > slider.Max, at + ": the learner can slide to the answer"); Is(!b.E.Scene.Signs.Any(l => l.Visible && l.Text.Contains("f =")), at + ": a label gives f"); }
                if (seed > 40) continue;
                double Edge(string colour, bool most) { var x = b.E.Scene.Shapes.Where(s => s.Colour == colour && s.Alpha == 1).SelectMany(s => s.Points.Where((_, i) => i % 3 == 0)); return most ? x.Max() : x.Min(); }
                solve.Type(solve.Reply.Model); Is(solve.Got == solve.Marks, solve.Feedback); solve.Prove(); b.Wait(0.05); Close(slider.Value, fits[0], 1e-9, at + ": Prove"); Close(Edge("F59E0B", false), Edge("10B981", false), 0.08, at + ": the foot is at the post");
                // At the rejected root the post is as far from the wall as the foot, but on the other side.
                var why = b.Q("Why a root is rejected"); why.Pick(why.Right); why.Prove(); b.Wait(0.05); double no = slider.Value; Is(no != fits[0], at + ": the other root"); Close(Foot(no), -Wanted(no), 1e-6, at + ": opposite signs"); Close(Edge("F59E0B", false), -Edge("10B981", true), 0.08, at + ": equal distances"); Is(Edge("10B981", true) > 0.5, at + ": the other side of the wall"); Is(b.E.Scene.Shapes.Count(s => s.Visible && s.Alpha == 0.55) == 2, at + ": two squares");
            }
        });
        yield return ("exam-algebra-two-paths: the kraals are found by building every kraal, and the paths meet at their corners", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-two-paths", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var given = NumbersList(e.Problem[2]); double l = given[0], a = given[1];
                // Walk with the fence: away from the wall, along it, and back.
                double Long(double wide) => l - wide - wide; var fits = Enumerable.Range(1, 400).Select(i => i / 4.0).Where(w => Long(w) > 0 && Math.Abs(Long(w) * w - a) < 1e-9).ToArray(); Is(fits.Length == 2, at + ": two kraals");
                var solve = b.Q("Substitute the linear equation into the other one"); Is(fits.Zip(AlgebraAnswers(solve), (u, v) => Math.Abs(u - v) < 1e-9).All(ok => ok), at + ": the widths"); foreach (var w in fits) foreach (var (name, x, y) in new[] { ("An equation from the length of a fence", Long(w), w), ("An equation from an area", Long(w), w) }) { var p = b.Q(name).Reply.Model.Split('='); double V(string t) => Expr.Read(t).At(n => n == "x" ? x : y); Close(V(p[0]), V(p[1]), 1e-9, at + ": " + name); }
                Is(b.Q("Each value has its own partner").Reply.Same($"({Exact.Num(Long(fits[0]))} ; {Exact.Num(fits[0])})", b.Q("Each value has its own partner").Reply.Model), at + ": the long kraal");
                double most = Enumerable.Range(0, 20001).Max(i => { double w = l / 2 * i / 20000; return Long(w) * w; }); Close(Expr.Read(b.Q("When do the paths still meet?").Reply.Model).Value, most, 1e-5, at + ": the largest area");
                // The other pair, with powers worked out in full.
                var other = b.Q("A linear equation that hides in the exponents"); var parts = AlgebraIn(other.Ask); var one = parts.First(m => m.Contains("^y")).Split('='); var two = parts.First(m => m.Contains("xy")).Split('='); double At(string t, double x, double y) => Expr.Read(t).At(n => n == "x" ? x : y);
                var xs = AlgebraAnswers(other); var ys = AlgebraAnswers(b.Q("The values of the other letter")); Is(xs.Length == 2 && ys.Length == 2, at + ": two pairs"); for (int i = 0; i < 2; i++) { Close(At(one[0], xs[i], ys[i]), At(one[1], xs[i], ys[i]), 1e-6, at + ": powers"); Close(At(two[0], xs[i], ys[i]), At(two[1], xs[i], ys[i]), 1e-9, at + ": the quadratic equation"); }
                double gap = Math.Log(At(one[1], 0, 0)) / Math.Log(At(one[0], 1, 0)); AlgebraSameRoots(at, AlgebraZeros(x => x * x + x * (x - gap) - At(two[1], 0, 0), -20.0137, 20, 4000), other.Reply.Model);
                if (seed > 30) continue;
                foreach (var q in b.E.Questions.Where(q => q.Show != null)) { q.Show(); b.Wait(0.3); Is(!b.E.Scene.Planes[0].Numbers, at + ": Show gives numbers away in " + q.Number); bool lines = b.E.Scene.Shapes.Any(s => s.Visible && s.Colour == "B45309") && b.E.Scene.Shapes.Any(s => s.Visible && s.Colour == "1D4ED8"); var width = b.E.Controls.OfType<LabSlider>().First(); Is(!lines || !width.Visible() || b.E.Readings.Any(r => r.Value() == "?"), at + ": both paths and the width in " + q.Number); }
                solve.Type(solve.Reply.Model); Is(solve.Got == solve.Marks, solve.Feedback); solve.Prove(); b.Wait(0.05); double Read(int i) => NumbersList(b.E.Readings[i].Value())[0]; Close(Read(1), fits[0], 1e-9, at + ": the first kraal"); Close(Read(2), l, 1e-9, at + ": the fence"); Close(Read(3), a, 1e-9, at + ": the area"); b.Set("y", fits[1]).Wait(0.05); Close(Read(3), a, 1e-9, at + ": the second kraal");
                var last = b.Q("When do the paths still meet?"); last.Type(last.Reply.Model); last.Prove(); b.Wait(0.05); Close(Read(3), most, 0.006, at + ": Prove shows the largest kraal"); Close(Read(2), l, 1e-9, at + ": Prove uses the whole fence");
            }
        });
        yield return ("exam-algebra-two-paths: wrong values still earn the marks for the other letter", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                AlgebraFollows("exam-algebra-two-paths", seed, "Substitute the linear equation into the other one", "y = 1,5 or y = 2", "Each value has its own partner", b => $"({Exact.Num(NumbersList(((ExamProblem)b.E).Problem[2])[0] - 3)} ; 1,5)");
                AlgebraFollows("exam-algebra-two-paths", seed, "A linear equation that hides in the exponents", "x = 7 or x = -9", "The values of the other letter", b => { var y = AlgebraAnswers(b.Q("The values of the other letter"))[0]; var x = AlgebraAnswers(b.Q("A linear equation that hides in the exponents"))[0]; return $"y = {Exact.Num(7 - x + y)} or y = {Exact.Num(-9 - x + y)}"; });
            }
        });
        yield return ("exam-algebra-surd-tiles: tiles are built one after the other, and every sum, root and power is worked out in full", () =>
        {
            // The longest sides of the tiles, one after the other, with Pythagoras.
            var spoke = new List<double> { 0, 1 }; for (int k = 1; k < 200; k++) spoke.Add(Math.Sqrt(spoke[k] * spoke[k] + 1));
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-surd-tiles", seed); string at = $"seed {seed}"; var area = b.Q("Add surds from the areas of tiles"); var which = NumbersList(area.Ask); Close(AlgebraAnswer(area), spoke[(int)which[0]] / 2 + spoke[(int)which[1]] / 2, 1e-9, at + ": the areas");
                var show = b.Q("Make the denominator rational"); double Side(string line, double v) => Expr.Read(line.Trim('`').Split('=').Last()).At(_ => v); foreach (double v in new[] { 1, 2.5, 7, 40 }) { foreach (string line in show.Steps.Lines) Close(Side(line, v), 1 / (Math.Sqrt(v) + Math.Sqrt(v + 1)), 1e-9, at + ": " + line); Is(Math.Abs(Side(show.Steps.Extra[0], v) - Side(show.Steps.Lines[2], v)) > 0.01, at + ": the extra line is right"); }
                var sum = b.Q("A long sum in which terms cancel"); var roots = NumbersList(AlgebraIn(sum.Ask)[0]); double from = roots[1], to = roots.Last(), total = 0; Is(from >= 4 && to > from + 20, $"{at}: from {from} to {to}"); for (double k = from; k < to; k++) total += 1 / (spoke[(int)k] + spoke[(int)k + 1]); Close(AlgebraAnswer(sum), total, 1e-9, at + ": the sum");
                foreach (string name in new[] { "A fraction with a root under the line", "The product of two roots" }) { var solve = b.Q(name); var own = AlgebraSides(AlgebraWith(solve, "=")); AlgebraSameRoots(at + " " + name, AlgebraZeros(own, -9.4873, 70, 20000), solve.Reply.Model); }
                var power = b.Q("Powers that are too large for a calculator"); var part = System.Text.RegularExpressions.Regex.Match(AlgebraIn(power.Ask)[0], @"sqrt\(\((\d+)\^(\d+) ([+-]) \d+\^(\d+)\)/\((\d+) \* \d+\^(\d+)\)\)"); System.Numerics.BigInteger N(int k) => System.Numerics.BigInteger.Parse(part.Groups[k].Value); System.Numerics.BigInteger P(int k) => System.Numerics.BigInteger.Pow(N(1), (int)N(k));
                var top = part.Groups[3].Value == "+" ? P(2) + P(4) : P(2) - P(4); var low = N(5) * P(6); Is(top % low == 0, at + ": not whole"); double answer = AlgebraAnswer(power); Is(answer > 1 && top / low == new System.Numerics.BigInteger(answer * answer), at + ": the powers");
                // Show stops the slider before the answer, and no reading or label has a decimal number that gives it away.
                var x = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "x"); foreach (string name in new[] { "A fraction with a root under the line", "The product of two roots" }) { var q = b.Q(name); q.Show(); b.Wait(0.05); Is(x.Max < AlgebraAnswers(q).Max() && b.Read("Area") == "?" && b.Read("Sides") == "?", at + ": Show gives the answer away"); Is(b.E.Scene.Signs.Where(g => g.Visible).All(g => !g.Text.Contains("=")), at + ": a label gives a length"); }
                if (seed > 20) continue;
                (double wide, double deep) Size(string colour) { var g = b.E.Scene.Shapes.First(c => c.Visible && c.Colour == colour).Points; var u = g.Where((_, i) => i % 3 == 0); var v = g.Where((_, i) => i % 3 == 2); return (u.Max() - u.Min(), v.Max() - v.Min()); }
                var tile = b.Q("A fraction with a root under the line"); tile.Type(tile.Reply.Model); Is(tile.Got == 5, tile.Feedback); tile.Prove(); b.Wait(0.05); var s1 = Size("C97B5C"); Close(s1.wide, s1.deep, 1e-6, at + ": 45°"); Is(b.E.Scene.Signs.Any(g => g.Visible && g.Text == "45°"), at + ": the angle");
                var panel = b.Q("The product of two roots"); panel.Type(panel.Reply.Model); Is(panel.Got == 4, panel.Feedback); panel.Prove(); b.Wait(0.05); var s2 = Size("6FB7D9"); Close(s2.wide * s2.deep / (2.6 * 2.6), x.Value, 1e-6, at + ": the area of the panel"); Close(x.Value, AlgebraAnswer(panel), 1e-9, at + ": Prove");
                // The floor: the pieces of the ruler are as long as the fractions, and the tiles go round once without a gap or an overlap.
                sum.Type(sum.Reply.Model); sum.Prove(); b.Wait(0.05); double Low(string colour, int k) { var g = b.E.Scene.Shapes.First(c => c.Visible && c.Colour == colour).Points; return g.Where((_, i) => i % 3 == 0).Skip(24 * k).Take(24).Min(); } double High(string colour, int k) { var g = b.E.Scene.Shapes.First(c => c.Visible && c.Colour == colour).Points; return g.Where((_, i) => i % 3 == 0).Skip(24 * k).Take(24).Max(); }
                for (int k = 1; k <= 15; k++) { string colour = k % 2 == 1 ? "DC2626" : "FBBF24"; int place = (k - 1) / 2; Close((High(colour, place) - Low(colour, place)) / 2, 1 / (spoke[k] + spoke[k + 1]), 1e-6, $"{at}: piece {k} of the ruler"); }
                Is(Enumerable.Range(1, 16).Sum(k => Math.Asin(1 / spoke[k + 1])) < 2 * Math.PI, "the tiles overlap");
            }
        });
        yield return ("exam-algebra-drone-net: the drone is flown along its path over every cable, and roots are found by a search", () =>
        {
            // The least height of a path above a cable, from a search that gets finer. Negative: the path goes through the cable.
            double Least(Func<double, double> above) { double at = 0, step = 8; while (step > 1e-7) { foreach (double v in new[] { at - step, at + step }) if (above(v) < above(at)) { at = v; step *= 2; break; } step /= 2; } return above(at); }
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-drone-net", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Func<double, double, double> Read(string t) { var x = Expr.Read(t.Substring(t.IndexOf('=') + 1)); return (v, k) => x.At(n => n == "x" ? v : k); }
                var monday = AlgebraIn(e.Problem[1]).Where(t => t.StartsWith("y =")).ToArray(); var friday = AlgebraIn(e.Problem[2]).Where(t => t.StartsWith("y =")).ToArray(); var path = Read(monday[0]); var cable = Read(monday[1]); var path2 = Read(friday[0]); var cable2 = Read(friday[1]);
                (double low, double high) Meet(double k) { double F(double v) => path(v, 0) - cable(v, k); var z = AlgebraZeros(F, -3.0137, 14, 4000); Is(z.Count == 2, $"{at}: {z.Count} places at k = {k}"); return (z[0], z[1]); }
                // The discriminant is the square of the distance between the two roots, because the number before x² is 1.
                var one = b.Q("The discriminant where two graphs meet"); double k1 = NumbersList(one.Ask)[0], delta = AlgebraAnswer(one); var (l, h) = Meet(k1); Close((h - l) * (h - l), delta, 1e-4, at + ": Delta");
                bool Whole(double v) => Math.Abs(v - Math.Round(v)) < 1e-4; bool Rational(double v) => Whole(2 * v); var words = b.Q("Real, rational and equal roots"); var right = words.Rights.Select(i => words.Options[i]).ToArray(); Is(right.Contains("real") && right.Contains("unequal") && right.Contains(Rational(l) ? "rational" : "irrational") && right.Length == 3, at + ": the words");
                var never = b.Q("Values of k for roots that are not real"); AlgebraTruth(at, never, k => Least(v => path(v, 0) - cable(v, k)) > 1e-6, -2, 20, 0.25);
                var whole = b.Q("Values of k for rational roots"); var range = NumbersList(whole.Ask.Substring(whole.Ask.IndexOf("number from"))); var found = new List<double>(); for (double k = range[0]; k <= range[1]; k++) if (Least(v => path(v, 0) - cable(v, k)) < -1e-6) { var (u, w) = Meet(k); if (Rational(u) && Rational(w)) found.Add(k); } Is(found.Count == 3 && found.SequenceEqual(AlgebraAnswers(whole)), $"{at}: rational for {string.Join(" ", found)}, not {whole.Reply.Model}");
                AlgebraTruth(at, b.Q("Values of m for roots that are not real"), m => Least(v => path2(v, 0) - cable2(v, m)) > 1e-6, -9, 9, 0.25);
                // The proof: every line that the learner keeps is true for many numbers, and the line to leave out is not.
                var proof = b.Q("Prove that roots are never real"); int gap = proof.Ask.Contains("whole") ? 1 : 2, first = proof.Ask.Contains("even") ? 4 : proof.Ask.Contains("odd") ? 3 : 2; var bound = NumbersList(proof.Steps.Lines[3]).Last();
                for (int n = first; n < 60; n += gap) { double d = (double)n * n - 4.0 * (n - gap) * (n + gap); Is(d < 0 && d <= bound + 1e-9 && (n > first || d == bound), at + ": the bound"); foreach (int i in new[] { 1, 2 }) foreach (var t in proof.Steps.Lines[i].Trim('`').Split('=').Skip(1)) Close(Expr.Read(t).At(_ => n), d, 1e-6, at + ": " + t); foreach (var t in proof.Steps.Extra[0].Trim('`').Split('=').Skip(1)) Is(Math.Abs(Expr.Read(t).At(_ => n) - d) > 1, at + ": the extra line is right"); }
                // Before the question is closed no control, reading or axis says how high the cable is; Prove for 1.3 and 1.5 puts it where the path touches it.
                var sliders = b.E.Controls.OfType<LabSlider>().ToArray(); foreach (var q in b.E.Questions.Where(q => q.Show != null)) { q.Show(); b.Wait(0.05); Is(!b.E.Scene.Planes[0].Numbers && sliders.All(c => c.Text == "?") && b.E.Readings.Count(r => r.Value() == "?") == 2, at + ": Show gives numbers away in " + q.Number); }
                if (seed > 40) continue;
                foreach (var (q, id, f, g) in new[] { (never, "k", path, cable), (b.Q("Values of m for roots that are not real"), "m", path2, cable2) })
                {
                    q.Type(q.Reply.Model); Is(q.Got == q.Marks, q.Feedback); q.Prove(); b.Wait(0.05); var slide = sliders.First(c => c.Id == id); Close(Least(v => f(v, 0) - g(v, slide.Value)), 0, 1e-6, at + ": the path must touch the cable"); Is(b.Read("Path meets cable") == "once", at + ": once");
                    foreach (double k in new[] { slide.Min, slide.Min + 1.5, slide.Value, slide.Max - 0.5, slide.Max }) { b.Set(id, k).Wait(0.02); double top = Least(v => f(v, 0) - g(v, slide.Value)); string says = b.Read("Path meets cable"); Is(says == (top > 1e-6 ? "never" : top < -1e-6 ? "twice" : "once"), $"{at}: {says} at {id} = {slide.Value}"); Is(b.E.Scene.Props.All(p => Expr.Real(p.At.X) && Expr.Real(p.At.Y) && p.At.Y > -0.01 && p.At.Y < 16.2), at + ": the drone is lost"); }
                }
            }
        });
        yield return ("exam-algebra-digits-and-powers: every answer, worked out another way", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>(); System.Numerics.BigInteger Pow(int k, int e) => System.Numerics.BigInteger.Pow(k, e);
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-digits-and-powers", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; seen.Add(e.Problem[1] + string.Join("", e.Questions.Select(k => k.Ask)));
                // 1.1: look for the places where both sides of the equation are equal.
                double L = NumbersList(Notation.Split(e.Problem[1]).Last(s => s.StartsWith("x + y")))[0]; var sides = Notation.Split(e.Problem[2]).First(s => s.StartsWith("1/x")).Split('='); double sum = Expr.Read(sides[1]).Value; var roots = new List<double>(); double Off(double x) => 1 / x + 1 / (L - x) - sum;
                for (double x = 0.105; x < L - 0.2; x += 0.1) if (Off(x) > 0 != Off(x + 0.1) > 0) { double low = x, high = x + 0.1; for (int i = 0; i < 50; i++) { double half = (low + high) / 2; if (Off(half) > 0 == Off(low) > 0) low = half; else high = half; } roots.Add(low); }
                Is(roots.Count == 2, at + "two places"); var mine = b.Q("Simultaneous equations with 1/x and 1/y").Reply.Model.Split(new[] { " or " }, StringSplitOptions.None).Select(s => Expr.Read(s.Split('=')[1]).Value).OrderBy(v => v).ToArray(); Close(mine[0], roots[0], 1e-6, at + "x"); Close(mine[1], roots[1], 1e-6, at + "x");
                var point = NumbersIn(b.Q("Which solution fits the picture").Reply.Model); Is(point.y > point.x && Math.Abs(point.x - roots[0]) < 1e-6 && Math.Abs(point.x + point.y - L) < 1e-9, at + "the larger picture");
                // 1.3 and 1.4: the whole number, with all its digits.
                var q = b.Q("The number of digits of a large product"); var m = System.Text.RegularExpressions.Regex.Match(q.Ask, @"2\^(\d+) \* 5\^(\d+)"); Is((Pow(2, int.Parse(m.Groups[1].Value)) * Pow(5, int.Parse(m.Groups[2].Value))).ToString().Length == (int)Expr.Read(q.Reply.Model).Value, at + q.Ask);
                q = b.Q("Zeros at the end of a long product"); int last = int.Parse(System.Text.RegularExpressions.Regex.Match(q.Ask, @"\* (\d+)`").Groups[1].Value); System.Numerics.BigInteger all = 1; for (int k = 2; k <= last; k++) all *= k; string text = all.ToString(); Is(text.Length - text.TrimEnd('0').Length == (int)Expr.Read(q.Reply.Model).Value, at + q.Ask);
                // 1.5: the first examples, and every line of the proof has the same value.
                q = b.Q("Prove that a number ends in 0"); var ten = Expr.Read(Notation.Split(q.Ask).First(s => s.Contains("^"))); kinds.Add(q.Ask); for (int n = 1; n <= 6; n++) { double v = Math.Round(ten.At(_ => n)); Is(v > 0 && v % 10 == 0, at + q.Ask); foreach (string line in q.Steps.Lines.Take(3)) foreach (string part in Notation.Split(line).First(s => s.Contains("=")).Split('=').Where(s => s.Trim() != "")) Close(Expr.Read(part).At(_ => n) / v, 1, 1e-9, at + line); Is(Math.Abs(Expr.Read(Notation.Split(q.Steps.Extra[0]).First(s => s.Contains("=")).Split('=')[1]).At(_ => n) - v) > 0.5, at + "the wrong line is wrong"); }
                // 1.6: try all the small integers.
                q = b.Q("One equation with two different bases"); var both = Notation.Split(q.Ask).First(s => s.Contains("=")).Split('=').Select(s => Expr.Read(s)).ToArray(); var found = new List<int>(); for (int u = -12; u <= 14; u++) { double left = both[0].At(_ => u); for (int v = -12; v <= 14; v++) if (Math.Abs(left / both[1].At(_ => v) - 1) < 1e-9) found.Add(u + v); } Is(found.Count == 1 && found[0] == (int)Expr.Read(q.Reply.Model).Value, $"{at}{q.Ask}: {string.Join(", ", found)}"); kinds.Add(q.Ask);
            }
            Is(seen.Count > 190, $"{seen.Count} different problems"); Is(kinds.Count > 60, $"{kinds.Count} kinds of equations");
        });
        yield return ("exam-algebra-digits-and-powers: the code is the only pair of whole numbers that fits the card, and each slip is wrong", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("exam-algebra-digits-and-powers", seed); string at = $"seed {seed}: "; var q = b.Q("Two numbers from two sentences"); var nums = NumbersList(q.Ask); int k = (int)nums[0], squares = (int)nums[1];
                var fits = new List<(int, int)>(); for (int x = -100; x <= 100; x++) for (int y = -100; y <= 100; y++) if (x == 2 * y + k && x * x + y * y == squares) fits.Add((x, y));
                Is(fits.Count == 1, $"{at}one pair of whole numbers: {fits.Count}"); var code = NumbersList(q.Reply.Model); Is(fits.Count == 1 && code[0] == fits[0].Item1 && code[1] == fits[0].Item2, at + "the code");
                foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code + " is wrong");
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
            }
        });
        yield return ("exam-algebra-digits-and-powers: the two exhibits show what the equations say", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("exam-algebra-digits-and-powers", seed); var e = b.E; string at = $"seed {seed}: "; Is(e.Controls.OfType<LabSlider>().First(c => c.Id == "x").Text == "?", at + "the place of the lens is hidden"); var p = NumbersIn(b.Q("Which solution fits the picture").Reply.Model); double L = p.x + p.y;
                // The three rays meet on the screen only at the two solutions.
                double Apart(double x) { b.Set("x", x); b.Wait(0.04); var ray = e.Scene.Shapes.First(s => s.Colour == "F59E0B"); var ends = Enumerable.Range(0, ray.Points.Length / 3).Where(i => ray.Points[3 * i] > 5.55).Select(i => ray.Points[3 * i + 1]).ToArray(); return ends.Max() - ends.Min(); }
                double thin = Apart(p.x); Is(thin < 0.06 && Math.Abs(Apart(p.y) - thin) < 0.02, at + "sharp"); foreach (double x in new[] { p.x + 0.75, L / 2, p.y - 0.5 }) Is(Apart(x) > thin + 0.01, $"{at}not sharp at {x}");
                b.Pick("look", "The machine"); foreach (var (u, v) in new[] { (0, 0), (7, 3), (12, 12), (0, 12), (4, 9) })
                {
                    b.Set("a", u).Set("b", v).Wait(0.04); string text = System.Numerics.BigInteger.Multiply(System.Numerics.BigInteger.Pow(2, u), System.Numerics.BigInteger.Pow(5, v)).ToString(); var shown = e.Scene.Signs.Where(s => s.Visible && s.Pixels == 20 && s.Text != "").OrderBy(s => s.At.X).ToArray(); Is(string.Join("", shown.Select(s => s.Text)) == text, at + "the wheels show " + text); Is(shown.Count(s => s.Colour == "047857") == Math.Min(u, v), at + "one zero for each pair");
                }
                foreach (var q in e.Questions) { Bench.Answer(q); Is(q.Got == q.Marks, at + q.Concept); q.Prove(); b.Wait(1.5); }
                b = new Bench("exam-algebra-digits-and-powers", seed); var first = b.Q("Simultaneous equations with 1/x and 1/y"); first.Type($"x = 1 or x = {L - 1}"); first.Type($"x = 1 or x = {L - 1}"); Is(first.Missed, at + "wrong"); var next = b.Q("Which solution fits the picture"); next.Type($"(1 ; {L - 1})"); Is(next.Got == next.Marks, at + "the larger picture follows");
            }
        });
    }
}
