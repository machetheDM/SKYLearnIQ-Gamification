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
        yield return ("exam-calculus-rules: the answers agree with the patterns, measured another way", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-rules", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var parts = Notation.Split(e.Problem[2]).Where((_, i) => i % 2 == 1).Skip(1).ToArray(); Is(parts.Length == 4, at + "four patterns");
                var of = parts.Select(t => Expr.Read(t.Substring(t.IndexOf('=') + 1))).ToArray(); double On(Expr x, double v) => x.At(_ => v); double Gradient(Expr x, double v) => (On(x, v + 1e-5) - On(x, v - 1e-5)) / 2e-5;
                string[] names = { "Derivative of a cubic", "Derivative of a fraction with one term below the line", "Derivative of a cube root", "Derivative of a product with a root" };
                for (int p = 0; p < 4; p++)
                {
                    var q = b.Q(names[p]); var right = Expr.Read(q.Reply.Model); foreach (double x in new[] { 0.7, 1, 2.6, 4.4 }) Close(On(right, x), Gradient(of[p], x), 1e-4, $"{at}{q.Concept} at {x}");
                    Bench.Answer(q); q.Prove(); b.Wait(0.1); Close(NumbersList(b.Read("Gradient of the blade"))[0], Gradient(of[p], 1), 0.001, at + "the blade"); Is(p == 0 || On(of[p], 1) < 6 && On(of[p], 1) >= 0, at + "on the sheet");
                    // The hint says that the blade lies level somewhere: walk along the pattern with the slider.
                    var x0 = b.E.Controls.OfType<LabSlider>().First(); bool turns = false; for (double x = x0.Min; x + 0.05 <= x0.Max + 1e-9; x += 0.05) { Is(On(of[p], x + 0.05) <= 6 && On(of[p], x + 0.05) >= -1e-9, at + "the pattern stays on the sheet"); if (x > 0.01 && Gradient(of[p], x) * Gradient(of[p], x + 0.05) <= 1e-9) turns = true; } Is(turns, $"{at}pattern {p} is level somewhere");
                }
                // The tangent meets f at the point, and stays on one side of it nearby.
                var line = b.Q("Equation of the tangent to a cubic"); double k = NumbersList(Notation.Split(line.Ask)[1])[0]; var tangent = Expr.Read(line.Reply.Model.Split('=')[1]); double Gap(double x) => On(of[0], x) - On(tangent, x);
                Close(Gap(k), 0, 1e-9, at + "the point of contact"); Close(Gap(k + 0.001), 0, 1e-4, at + "tangent"); Close(Gap(k - 0.001), 0, 1e-4, at + "tangent"); Is(Math.Abs(Gap(k + 1)) > 0.01 || Math.Abs(Gap(k - 1)) > 0.01, at + "a curve");
                // v with these two numbers meets the tangent only at K: on both sides it lies on the same side of the line.
                var first = b.Q("A common tangent: find a"); double a = Expr.Read(first.Reply.Model).Value, w = Expr.Read(b.Q("A common tangent: find b").Reply.Model).Value; var v = Expr.Read(Notation.Split(first.Ask)[1].Split('=')[1]);
                double V(double x) => v.At(t => t == "a" ? a : t == "b" ? w : x) - On(tangent, x); Close(V(k), 0, 1e-9, at + "v passes through K"); for (int i = 1; i < 40; i++) Is(V(k + i / 10.0) * a > 0 && V(k - i / 10.0) * a > 0, at + "the line is a tangent to v");
                seen.Add(line.Reply.Model);
            }
            Is(seen.Count >= 12, $"only {seen.Count} different tangents");
        });
        yield return ("exam-calculus-rules: the derivative with respect to t treats x as a number, and each slip is wrong", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-calculus-rules", seed); var q = b.Q("Derivative with respect to another letter"); string at = $"seed {seed}: ";
                var y = Expr.Read(Notation.Split(q.Ask)[3].Split('=')[1]); var right = Expr.Read(q.Reply.Model);
                foreach (var (x, t) in new[] { (0.7, 1.3), (2.0, -1.5), (-3.1, 2.2) })
                {
                    double Y(double tt) => y.At(v => v == "x" ? x : tt); Close(right.At(v => v == "x" ? x : t), (Y(t + 1e-5) - Y(t - 1e-5)) / 2e-5, 1e-4, at + "dy/dt");
                    foreach (var slip in q.Slips) Is(Math.Abs(Expr.Read(slip.Typed()).At(v => v == "x" ? x : t) - right.At(v => v == "x" ? x : t)) > 1e-6, at + slip.Code + " is wrong");
                }
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
            }
        });
        yield return ("exam-calculus-rules: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed && q.Got == 0, $"seed {seed}: {q.Concept} is closed, with no marks: {t} got {q.Got}"); } void Follows(Question q, string t) { q.Type(t); Is(q.Got == q.Marks && q.Codes.Contains("follow-through"), $"seed {seed}: {q.Concept}: {t} follows: {q.Feedback}"); }
                Bench b = null; Question f = null, line = null, one = null, two = null; void Fresh() { b = new Bench("exam-calculus-rules", seed); f = b.Q("Derivative of a cubic"); line = b.Q("Equation of the tangent to a cubic"); one = b.Q("A common tangent: find a"); two = b.Q("A common tangent: find b"); }
                Fresh(); double k = NumbersList(Notation.Split(line.Ask)[1])[0], y = Expr.Read(Notation.Split(f.Ask)[3].Split('=')[1]).At(_ => k); var v = Expr.Read(Notation.Split(one.Ask)[1].Split('=')[1]); double c = v.At(_ => 0);
                if (Math.Abs(Expr.Read(f.Reply.Model).At(_ => k) - k * k - 1) < 1e-9) continue; double m = k * k + 1;                                     // the learner's f'(x) is x² + 1
                Twice(f, "x^2 + 1"); Follows(line, $"y = {Exact.Num(m)}x + ({Exact.Num(y - m * k)})");
                Fresh(); if (line.Reply.Same("y = 7x - 9", line.Reply.Model)) continue; Twice(line, "y = 7x - 9"); double a = (c + 9) / (k * k); string Text(double n) => Exact.Num(Math.Round(n * k * k)) + "/" + Exact.Num(k * k); Follows(one, Text(a)); Follows(two, Text(7 - 2 * a * k));
                Fresh(); Twice(one, "17"); double real = Expr.Read(f.Reply.Model).At(_ => k); Follows(two, Exact.Num(real - 34 * k));
            }
        });
        yield return ("exam-calculus-tangent-road: the answers agree with the two roads, measured another way", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-tangent-road", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr of = Expr.Read(Notation.Split(e.Problem[0])[1].Split('=')[1]); double F(double x) => of.At(_ => x); double Gradient(double x) => (F(x + 1e-5) - F(x - 1e-5)) / 2e-5; { var der = Expr.Read(b.Q("Derivative of a cubic").Reply.Model.Split('=')[1]); for (int i = -3; i <= 3; i++) Close(der.At(_ => i), Gradient(i), 1e-4, at + "f'(x)"); }
                Question line = b.Q("Equation of a tangent to a cubic"), where = b.Q("Where the tangent meets the curve again"), angle = b.Q("Angle of inclination of the tangent"), other = b.Q("Another tangent with the same gradient"), values = b.Q("Lines that cut a cubic three times");
                double p = NumbersList(Notation.Split(e.Problem[1])[1])[0]; var own = Expr.Read(line.Reply.Model.Split('=')[1]); double G(double x) => own.At(_ => x); double m = G(1) - G(0), c = G(0); double[] Pair(Question q) => q.Reply.Model.Trim('(', ')').Split(';').Select(t => Expr.Read(t).Value).ToArray();
                Close(G(p), F(p), 1e-9, at + "the tangent passes through P"); Close(m, Gradient(p), 1e-4, at + "the gradient at P");
                // Every place where the two roads meet: walk along the difference in small steps. It touches 0 at P, and changes its sign at Q only.
                var cross = new List<double>(); for (int i = -20000; i < 20000; i++) { double x = i / 1000.0 + 0.0005, u = F(x) - G(x), v = F(x + 0.001) - G(x + 0.001); if (u * v <= 0) cross.Add(x + 0.0005); }
                var q = Pair(where); Is(cross.Count == 1, at + "one more meeting point"); Close(q[0], cross[0], 0.002, at + "Q"); Close(q[1], F(q[0]), 1e-9, at + "Q on the old road"); Close(q[1], G(q[0]), 1e-9, at + "Q on the new road"); Is(q[0] != p, at + "Q is not P");
                double theta = Expr.Read(angle.Reply.Model).Value, turn = Math.Atan2(m > 0 ? q[1] - F(p) : F(p) - q[1], m > 0 ? q[0] - p : p - q[0]) * 180 / Math.PI; Close(theta, (turn + 360) % 180, 0.0051, at + "theta from P and Q");
                var r = Pair(other); Close(r[1], F(r[0]), 1e-9, at + "R on the old road"); Close(Gradient(r[0]), m, 1e-4, at + "the gradient at R"); Is(r[0] != p, at + "R is not P"); for (int i = -900; i <= 900; i++) { double x = i / 100.0; if (Math.Abs(x - p) > 0.02 && Math.Abs(x - r[0]) > 0.02) Is(Math.Abs(Gradient(x) - m) > 1e-3, at + "no third place with this gradient"); }
                // Count the meeting points of each third road, and compare with the interval and with the reading in the scene.
                var range = NumberLine.Read(values.Reply.Model); foreach (var part in e.Questions) { Bench.Answer(part); part.Prove(); b.Wait(0.05); } b.Pick("mode", "A third road, parallel to the new one"); var k = b.E.Controls.OfType<LabSlider>().First(s => s.Id == "k");
                for (double v = k.Min; v <= k.Max; v += 0.5)
                {
                    int count = 0; double tiny = 0.0001; for (int i = -1000; i < 1000; i++) { double x = i / 50.0 + 0.0071, g = F(x) - m * x - v, h = F(x + 0.02) - m * (x + 0.02) - v; if (g * h < 0) count++; else if (Math.Abs(g) < 0.01 && Math.Abs(Gradient(x) - m) < 0.4) for (int j = 0; j < 200; j++) if (Math.Abs(F(x + j * tiny) - m * (x + j * tiny) - v) < 1e-8) { count++; break; } }
                    b.Set("k", v); b.Wait(0.02); Is((count == 3) == range.Has(v), $"{at}k = {v}: {count} meeting points"); Is(b.Read("Meeting points with the old road") == $"{count}", $"{at}k = {v}: the scene says {b.Read("Meeting points with the old road")}, not {count}");
                }
                seen.Add(line.Reply.Model + where.Reply.Model);
            }
            Is(seen.Count >= 35, $"only {seen.Count} different roads");
        });
        yield return ("exam-calculus-tangent-road: the scene hides the answers until they are found", () =>
        {
            var b = new Bench("exam-calculus-tangent-road", 3); var x = b.E.Controls.OfType<LabSlider>().First(s => s.Id == "x"); var k = b.E.Controls.OfType<LabSlider>().First(s => s.Id == "k"); b.Wait(0.1); var plane = b.E.Scene.Planes[0];
            Is(b.Read("Gradient under the taxi") == "?" && x.Format(1) == "?" && k.Format(1) == "?" && !plane.Numbers, "hidden at first"); foreach (var q in b.E.Questions) { q.Show(); b.Wait(0.1); Is(!plane.Numbers, "Show hides " + q.Concept); }
            Bench.Answer(b.E.Questions[2]); b.Wait(0.1); Is(!plane.Numbers, "R is still open"); Bench.Answer(b.E.Questions[1]); Bench.Answer(b.E.Questions[4]); b.Wait(0.1); Is(plane.Numbers && x.Format(1) != "?" && k.Format(1) == "?", "Q and R are found, and k is open"); b.Pick("mode", "A taxi on the old road"); Is(b.Read("Gradient under the taxi") != "?", "the gradient");
            var fresh = new Bench("exam-calculus-tangent-road", 3); Bench.Answer(fresh.E.Questions[2]); fresh.E.Questions[2].Prove(); fresh.Wait(6); var taxi = fresh.E.Scene.Props.First(p => p.Id.StartsWith("AnalyticalTaxi")); var o = fresh.E.Scene.Planes[0].Of(taxi.At); var want = fresh.E.Questions[2].Reply.Model.Trim('(', ')').Split(';'); Close(o.x, Expr.Read(want[0]).Value, 0.01, "the taxi reaches Q"); Close(o.y, Expr.Read(want[1]).Value, 0.01, "the taxi reaches Q");
        });
        yield return ("exam-calculus-tangent-road: wrong answers earn the marks that follow from them", () =>
        {
            int points = 0, others = 0;
            for (int seed = 1; seed <= 40; seed++)
            {
                Bench b = null; Question[] q = null; void Fresh() { b = new Bench("exam-calculus-tangent-road", seed); q = b.E.Questions.ToArray(); } void Miss(Question a, string t) { a.Type(t); if (!a.Closed) a.Type(t); Is(a.Closed && a.Missed, $"seed {seed}: {a.Concept}: {t} is wrong"); }
                void Follows(Question a, string t) { a.Type(t); Is(a.Got == a.Marks && a.Codes.Contains("follow-through"), $"seed {seed}: {a.Concept}: {t} follows: {a.Feedback}"); }
                Fresh(); Expr of = Expr.Read(Notation.Split(((ExamProblem)b.E).Problem[0])[1].Split('=')[1]); double F(double x) => of.At(_ => x); double p = NumbersList(Notation.Split(((ExamProblem)b.E).Problem[1])[1])[0], y = F(p); string N(double v) => Exact.Num(v, 6);
                double m = Expr.Read(q[1].Reply.Model.Split('=')[1]).At(_ => 1) - Expr.Read(q[1].Reply.Model.Split('=')[1]).At(_ => 0);
                Miss(q[1], $"y = {N(m)}x + 11,5"); Follows(q[5], $"{N(Math.Min(11.5, F(R(q[4])) - m * R(q[4])))} < k < {N(Math.Max(11.5, F(R(q[4])) - m * R(q[4])))}");
                Fresh(); Miss(q[1], $"y = -5x + {N(y + 5 * p)}"); Follows(q[3], "101,31");
                // With this line through P, the other meeting points are the roots of a quadratic equation: divide by x − p.
                double s = (F(3) - 3 * F(2) + 3 * F(1) - F(0)) / 6, b2 = (F(1) + F(-1)) / 2 - F(0), b1 = F(1) - F(0) - s - b2, w = b2 + s * p, u = b1 + 5 + w * p, d = w * w - 4 * s * u; if (d > 0.01) { double x = (-w + Math.Sqrt(d)) / (2 * s); if (Math.Abs(x) < 19 && Math.Abs(x - p) > 0.1) { Follows(q[2], $"({Exact.Fixed(x, 2)} ; {Exact.Fixed(-5 * x + y + 5 * p, 2)})"); points++; } }
                double e2 = b2 * b2 - 3 * s * (b1 + 5); if (e2 > 0.01) { double x = (-b2 - Math.Sqrt(e2)) / (3 * s); if (Math.Abs(x - p) > 0.1) { Follows(q[4], $"({Exact.Fixed(x, 2)} ; {Exact.Fixed(F(x), 2)})"); others++; } }
                Fresh(); Miss(q[4], "(20 ; 3)"); double c = Expr.Read(q[1].Reply.Model.Split('=')[1]).At(_ => 0), z = 3 - 20 * m; Follows(q[5], $"{N(Math.Min(c, z))} < k < {N(Math.Max(c, z))}");
            }
            Is(points > 5 && others > 5, $"{points} and {others} answers were tried"); static double R(Question a) => Expr.Read(a.Reply.Model.Trim('(', ')').Split(';')[0]).Value;
        });
        yield return ("exam-calculus-cubic-graph: the answers agree with the ground, measured another way", () =>
        {
            var seen = new HashSet<string>(); int seeds = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-cubic-graph", seed); var e = (ExamProblem)b.E; var q = e.Questions; string at = $"seed {seed}: "; Expr of = Expr.Read(Notation.Split(e.Problem[1])[1].Split('=')[1]); double F(double x) => of.At(_ => x); { var der = Expr.Read(b.Q("Derivative of a cubic").Reply.Model.Split('=')[1]); for (int i = -3; i <= 3; i++) Close(der.At(_ => i), (F(i + 1e-5) - F(i - 1e-5)) / 2e-5, 1e-4, at + "f'(x)"); }
                double[] Values(Question a) => a.Reply.Model.Split(new[] { "or" }, StringSplitOptions.None).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray(); double Bend(double x) => (F(x + 0.01) - 2 * F(x) + F(x - 0.01)) / 1e-4;
                // Walk over the ground in steps of 0.01: where it changes its sign, and where it turns.
                var cross = new List<double>(); var tops = new List<double>(); for (int i = -1500; i < 1500; i++) { double x = i / 100.0 + 0.003, u = F(x), v = F(x + 0.01), w = F(x + 0.02); if (u * v < 0) cross.Add(x + 0.005); if ((v - u) * (w - v) < 0) tops.Add(x + 0.01); }
                double[] zeros = Values(q[0]), turns = Values(q[2]); Is(cross.Count == 3 && tops.Count == 2, at + "a cubic with three intercepts and two turning points"); for (int i = 0; i < 3; i++) { Close(zeros[i], cross[i], 0.006, at + "intercept"); Close(F(zeros[i]), 0, 1e-9, at + "intercept"); } for (int i = 0; i < 2; i++) Close(turns[i], tops[i], 0.011, at + "turning point");
                double given = NumbersList(Notation.Split(q[3].Ask)[7])[0]; Is(turns.Count(t => Math.Abs(t - Math.Round(t)) > 0.1 && Math.Abs(F(t) - given) < 0.0051) == 1 && turns.Count(t => Math.Abs(t - Math.Round(t)) < 1e-9 && Math.Abs(F(t) - Math.Round(F(t))) < 1e-9) == 1, at + "the given height, and the other one is a whole number");
                NumberLine hollow = NumberLine.Read(q[4].Reply.Model), opposite = NumberLine.Read(q[5].Reply.Model), range = NumberLine.Read(q[7].Reply.Model); bool up = q[4].Ask.Contains("concave up");
                for (int i = -400; i <= 400; i++) { double x = i / 25.0 + 0.0137; if (Math.Abs(Bend(x)) > 0.1) Is(hollow.Has(x) == (Bend(x) > 0 == up), $"{at}concavity at {x}"); if (Math.Abs(F(x) * Bend(x)) > 0.1) Is(opposite.Has(x) == F(x) * Bend(x) < 0, $"{at}f f'' at {x}"); }
                int plus = q[7].Ask.Contains("THREE different positive") ? 3 : q[7].Ask.Contains("TWO different positive") ? 2 : q[7].Ask.Contains("TWO different negative") ? 1 : 0;
                for (int k = -45; k <= 45; k++) { int left = 0, right = 0; for (int i = -1600; i < 1600; i++) { double x = i / 100.0 + 0.0031; if ((F(x) - k - 0.001) * (F(x + 0.01) - k - 0.001) < 0) { if (x < 0) left++; else right++; } } if (k != (int)F(0) && k != Math.Round(F(turns[0])) && k != Math.Round(F(turns[1]))) Is(range.Has(k) == (left + right == 3 && right == plus), $"{at}k = {k}: {left} negative and {right} positive roots"); }
                Is(!range.Has(F(0)), at + "a root of 0 is not positive and not negative"); seen.Add(q[0].Reply.Model + q[7].Reply.Model); seeds++;
            }
            Is(seen.Count >= 30, $"only {seen.Count} different coasts");
        });
        yield return ("exam-calculus-cubic-graph: at the height of the lower turning point f(x) = k has two different roots", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("exam-calculus-cubic-graph", seed); var e = (ExamProblem)b.E; Expr of = Expr.Read(Notation.Split(e.Problem[1])[1].Split('=')[1]); double F(double x) => of.At(_ => x);
                var turns = e.Questions[2].Reply.Model.Split(new[] { "or" }, StringSplitOptions.None).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray(); double low = turns.Select(F).Min(); var q = b.Q("The number of roots of f(x) = k at a turning point");
                int roots = 0; for (double x = -30; x < 30; x += 0.001) if ((F(x) - low - 1e-4) * (F(x + 0.001) - low - 1e-4) <= 0) roots++;
                Is(roots == 3, $"seed {seed}: just above the lower turning point there are three crossings, so at it there are two roots: {roots}");
                Is(q.Options[q.Right].StartsWith("Two"), $"seed {seed}: the right option"); Bench.Answer(q); Is(q.Got == q.Marks, $"seed {seed}: full marks");
            }
        });
        yield return ("exam-calculus-cubic-graph: the drawing is marked point by point, and the fog hides the ground until it is done", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                Bench b = null; Question[] q = null; double[] zeros = null, turns = null; Func<double, double> F = null; double[] Values(Question a) => a.Reply.Model.Split(new[] { "or" }, StringSplitOptions.None).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray();
                void Fresh() { b = new Bench("exam-calculus-cubic-graph", seed); q = b.E.Questions.ToArray(); zeros = Values(q[0]); turns = Values(q[2]); Expr of = Expr.Read(Notation.Split(((ExamProblem)b.E).Problem[1])[1].Split('=')[1]); F = x => of.At(_ => x); }
                void Put(string p, double x, double y = 0) { b.Pick("point", p); b.Set("px", x); if (p == "D" || p == "E") b.Set("py", y); } Shape Ground() => b.E.Scene.Shapes.First(s => s.Colour == "C9A877");
                void Cuts() { Put("A", zeros[0]); Put("B", zeros[1]); Put("C", zeros[2]); } void Top(int i, double sign = 1) => Put(i == 0 ? "D" : "E", turns[i], sign * F(turns[i]));
                Fresh(); b.Wait(0.05); Is(!Ground().Visible, "fog"); Cuts(); Top(0, -1); Top(1, -1); q[3].CheckDrawing(); Is(!q[3].Closed && q[3].Codes[0] == "upside-down", $"seed {seed}: upside down: {q[3].Feedback}"); Top(0); q[3].CheckDrawing(); Is(q[3].Closed && q[3].Got == 2, $"seed {seed}: one turning point wrong: {q[3].Got}");
                b.Wait(0.05); Is(!Ground().Visible, "1.1 and 1.2 are open"); Bench.Answer(q[0]); Bench.Answer(q[2]); b.Wait(0.05); Is(Ground().Visible, "the fog is gone");
                Fresh(); Cuts(); Top(0); Top(1); q[3].CheckDrawing(); Is(q[3].Got == 4, $"seed {seed}: by hand: {q[3].Feedback}");
                // The drawing passes through its points, and lies above the axis where the ground does.
                Fresh(); Cuts(); Top(0); Top(1); b.Wait(0.05); foreach (var p in b.E.Scene.Shapes.Where(s => s.Colour == "B45309" && s.Visible && s.Points.Length > 600)) for (int i = 0; i + 2 < p.Points.Length; i += 3) { var (x, y) = b.E.Scene.Planes[0].Of(new V3(p.Points[i], p.Points[i + 1], 0)); if (Math.Abs(F(x)) > 6) Is(F(x) * y > 0, $"seed {seed}: the drawing at {x} is {y}, and the ground is {F(x)}"); }
                // The learner's own wrong intercepts give a right drawing.
                Fresh(); string wrong = $"x = {Exact.Num(zeros[0] - 1)} or x = {Exact.Num(zeros[1])} or x = {Exact.Num(zeros[2])}"; q[0].Type(wrong); q[0].Type(wrong); Put("A", zeros[0] - 1); Put("B", zeros[1]); Put("C", zeros[2]); Top(0); Top(1); q[3].CheckDrawing(); Is(q[3].Got == 4 && q[3].Feedback.Contains("your own"), $"seed {seed}: own intercepts: {q[3].Feedback}");
            }
        });
        yield return ("exam-calculus-cubic-graph: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                Bench b = null; Question[] q = null; void Fresh() { b = new Bench("exam-calculus-cubic-graph", seed); q = b.E.Questions.ToArray(); } void Miss(Question a, string t) { a.Type(t); if (!a.Closed) a.Type(t); Is(a.Closed && a.Missed, $"seed {seed}: {t} is wrong"); } string N(double v) => Exact.Num(Math.Round(v, 2));
                void Follows(string t) { q[5].Type(t); Is(q[5].Got == 3 && q[5].Codes.Contains("follow-through"), $"seed {seed}: {t} follows: {q[5].Feedback}"); }
                Fresh(); double[] z = q[0].Reply.Model.Split(new[] { "or" }, StringSplitOptions.None).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray(); double bend = z.Sum() / 3; bool more = q[4].Reply.Model.Contains(">");
                string Between(double c, double y) => $"{N(z[0])} < x < {N(Math.Min(c, y))} or {N(Math.Max(c, y))} < x < {N(z[2])}";
                Miss(q[4], $"x {(more ? ">" : "<")} {N(z[1] + 1)}"); Follows(Between(z[1], z[1] + 1));                                                        // another point of inflection
                Fresh(); Miss(q[4], q[4].Slips.First(s => s.Code == "other-concavity").Typed()); Follows($"x < {N(z[0])} or {N(Math.Min(z[1], bend))} < x < {N(Math.Max(z[1], bend))} or x > {N(z[2])}");   // up and down exchanged
                Fresh(); Miss(q[0], $"x = {N(z[0])} or x = {N(z[1] + 2)} or x = {N(z[2])}"); Follows(Between(z[1] + 2, bend));
            }
        });
        yield return ("exam-calculus-shifted-cubic: the answers agree with the curve on the wall, measured another way", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-shifted-cubic", seed); var e = (ExamProblem)b.E; var q = e.Questions; string at = $"seed {seed}: "; var of = Expr.Read(Notation.Split(e.Problem[1])[1].Split('=')[1]); double F(double x) => of.At(_ => x);
                // The turning points of a curve, by walking along it.
                List<(double x, double y)> Turns(Func<double, double> f) { var all = new List<(double, double)>(); for (int i = -48; i <= 48; i++) { double x = i / 4.0, u = f(x - 0.004), v = f(x), w = f(x + 0.004); if ((v - u) * (w - v) < 0) all.Add((x, v)); } return all; }
                var turns = Turns(F); var given = Notation.Split(e.Problem[2]).Where(m => m.StartsWith("D(") || m.StartsWith("E(")).Select(m => NumbersIn(m.Substring(1))).ToArray(); Is(turns.Count == 2 && given.Length == 2, at + "two turning points"); for (int i = 0; i < 2; i++) { Close(turns[i].x, given[i].Item1, 1e-9, at + "D or E"); Close(turns[i].y, given[i].Item2, 1e-9, at + "D or E"); }
                var slope = Expr.Read(q[0].Reply.Model.Split('=')[1]); for (double x = -6; x < 6; x += 0.7) Close(slope.At(_ => x), (F(x + 1e-4) - F(x - 1e-4)) / 2e-4, 1e-4, at + "the derivative");
                var (zero, cuts) = NumbersIn(q[1].Reply.Model); Is(zero == 0 && Math.Abs(F(0) - cuts) < 1e-9 && cuts != 0, at + "the y-intercept");
                var (fx, fy) = NumbersIn(q[2].Reply.Model); var over = Turns(x => -F(x)); Close(over[0].x, fx, 1e-9, at + "the image of D"); Close(over[0].y, fy, 1e-9, at + "the image of D"); string moved = Notation.Split(q[3].Ask).First(m => m.StartsWith("y =")); var inside = Expr.Read(moved.Substring(moved.IndexOf("f(") + 1)); double M(double x) => F(inside.At(_ => x)); var (sx, sy) = NumbersIn(q[3].Reply.Model); var slid = Turns(M); Close(slid[1].x, sx, 1e-9, at + "the image of E"); Close(slid[1].y, sy, 1e-9, at + "the image of E");
                // The line through P: it makes a right angle with a very short piece of the curve.
                var (px, py) = NumbersIn(Notation.Split(q[4].Ask).First(m => m.StartsWith("P(")).Substring(1)); Close(F(px), py, 1e-9, at + "P is on the curve"); var right = Expr.Read(q[4].Reply.Model.Split('=')[1]); Close(right.At(_ => px), py, 1e-9, at + "through P"); Close(1 + (right.At(_ => 1) - right.At(_ => 0)) * (F(px + 1e-4) - F(px - 1e-4)) / 2e-4, 0, 1e-5, at + "a right angle");
                // The tangent: the angle is right, it touches the curve once and cuts it once, and it touches at the place in the text.
                string ask = q[5].Ask; double angle = double.Parse(System.Text.RegularExpressions.Regex.Match(ask, @"([0-9]+,[0-9]+)°").Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); var tan = Expr.Read(q[5].Reply.Model.Split('=')[1]); double m2 = tan.At(_ => 1) - tan.At(_ => 0), turned = Math.Atan2(m2, 1) * 180 / Math.PI; Close(turned < 0 ? turned + 180 : turned, angle, 0.0051, at + "the angle"); Close(Math.Round(Math.Tan(angle * Math.PI / 180)), m2, 1e-9, at + "the rounded gradient");
                var touch = Turns(x => F(x) - tan.At(_ => x)).Where(p => Math.Abs(p.y) < 1e-6).ToArray(); Is(touch.Length == 1, at + "it touches once"); double place = touch[0].x; Is(ask.Contains("left of D") ? place < given[0].Item1 : ask.Contains("right of E") ? place > given[1].Item1 : ask.Contains("where `x <") ? place < NumbersList(Notation.Split(ask).First(s => s.StartsWith("x <")))[0] : place > NumbersList(Notation.Split(ask).First(s => s.StartsWith("x >")))[0], at + "where it touches");
                var range = NumberLine.Read(q[6].Reply.Model); int left = q[6].Ask.Contains("ONE negative") ? 1 : 2; Is(q[6].Ask.Contains(moved.Substring(4)), at + "the same slide"); var wall = Enumerable.Range(0, 1401).Select(i => M(-14 + i / 50.0 + 0.0031)).ToArray();
                for (int k = -45; k <= 45; k++) { int minus = 0, plus = 0; for (int i = 0; i < 1400; i++) if ((wall[i] - k) * (wall[i + 1] - k) < 0) { if (i < 700) minus++; else plus++; } if (k != Math.Round(M(0)) && k != turns[0].y && k != turns[1].y) Is(range.Has(k) == (minus == left && plus == 3 - left), $"{at}k = {k}: {minus} negative and {plus} positive"); } Is(!range.Has(M(0)) && !range.Has(turns[0].y) && !range.Has(turns[1].y), at + "the ends of the interval");
                foreach (var w in q.Where(w => w.Reply != null)) foreach (var slip in w.Slips) Is(w.Reply.Judge(slip.Typed()).Is == Judged.Wrong, at + w.Number + " " + slip.Code);
                Is(b.AnswerAll() == 20, at + "20 marks"); seen.Add(e.Problem[1] + q[7].Ask);
            }
            Is(seen.Count > 100, $"only {seen.Count} different problems");
        });
        yield return ("exam-calculus-shifted-cubic: the drawing of g is marked point by point, from the facts alone", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                Bench b = null; Question w = null; void Fresh() { b = new Bench("exam-calculus-shifted-cubic", seed); w = b.E.Questions.Last(); } Fresh(); string at = $"seed {seed}: "; var facts = Notation.Split(w.Ask); double Of(string m) => NumbersList(m.Substring(m.IndexOf('(')))[0];
                // Build the cubic from the zeros, with either sign, and keep the one that goes up or down where the text says so.
                var zeros = facts.Where(m => m.StartsWith("g(") && m.EndsWith("= 0")).Select(Of).ToArray(); var level = facts.Where(m => m.StartsWith("g'(") && m.EndsWith("= 0") && !m.Contains("x")).Select(Of).ToArray(); double twice = zeros.Intersect(level).Single(), once = zeros.Except(level).Single(), other = level.Except(zeros).Single(); string sign = facts.First(m => m.StartsWith("g'(x) ") && !m.EndsWith("= 0")); var part = NumberLine.Read(facts.First(m => m.Contains("< x <"))); double G(double x, int s) => s * (x - twice) * (x - twice) * (x - once);
                var fits = new[] { 1, -1 }.Where(s => { for (double x = -9.05; x < 9; x += 0.1) if ((G(x + 0.001, s) > G(x - 0.001, s)) != (part.Has(x) == sign.Contains(">"))) return false; return true; }).ToArray(); Is(fits.Length == 1, at + "one graph fits all the facts"); double high = Math.Sign(G(other, fits[0])) * 10;
                void Put(string p, double x, double y = 0) { b.Pick("mode", "Draw stencil g").Pick("point", p); b.Set("px", x); if (p != "A") b.Set("py", y); }
                void Ends(int got, string code) { w.CheckDrawing(); Is(!w.Closed && w.Codes.Last() == code, $"{at}{code}, but it says {w.Feedback}"); w.CheckDrawing(); Is(w.Closed && w.Got == got, $"{at}{code} gave {w.Got}"); }
                Put("A", once); Put("B", twice); Put("C", other, high); b.Wait(0.05); foreach (var p in b.E.Scene.Shapes.Where(s => s.Colour == "B45309" && s.Visible && s.Points.Length > 600)) for (int i = 0; i + 2 < p.Points.Length; i += 3) { var (x, y) = b.E.Scene.Planes[0].Of(new V3(p.Points[i], p.Points[i + 1], 0)); if (Math.Abs(G(x, fits[0])) > 1 && Math.Abs(y) > 1 && Math.Abs(x) < 6) Is(G(x, fits[0]) * y > 0, $"{at}the drawing at {x} is {y}"); }
                w.CheckDrawing(); Is(w.Got == 4, at + "by hand: " + w.Feedback); Fresh(); Put("A", once); Put("C", twice); Put("B", other, high); w.CheckDrawing(); Is(w.Got == 4, at + "B and C exchanged");
                Fresh(); Put("A", once); Put("B", twice); Put("C", other, -high); Ends(2, "upside-down"); Fresh(); Put("A", other); Put("B", twice); Put("C", once, high); Ends(1, "intercept"); Fresh(); Put("A", twice); Put("B", once); Put("C", other, high); Ends(1, "intercept"); Fresh(); b.Pick("mode", "Draw stencil g"); w.CheckDrawing(); Is(!w.Correct, at + "the first drawing");
            }
        });
        yield return ("exam-calculus-shifted-cubic: the scene keeps the new points to itself, and a wrong derivative earns the marks after it", () =>
        {
            for (int seed = 1; seed <= 14; seed++)
            {
                var b = new Bench("exam-calculus-shifted-cubic", seed); string at = $"seed {seed}: "; var q = b.E.Questions; var plane = b.E.Scene.Planes[0]; string Names() => string.Join(" ", b.E.Scene.Signs.Where(s => s.Visible).Select(s => s.Text));
                b.Set("slide", 2).Wait(0.1); Is(!plane.Numbers && !Names().Contains(";"), at + "the slide shows numbers"); b.Set("slide", 0).Press("turn").Wait(3); Is(!plane.Numbers && !Names().Contains(";"), at + "the flip shows numbers"); b.Press("turn").Wait(3); Is(plane.Numbers && Names().Contains(";"), at + "the first position");
                foreach (var w in q) { w.Show?.Invoke(); b.Wait(2); string say = b.E.Message; if (w.Number == "1.4") Is(!say.Contains(w.Reply.Model), at + "1.4 is shown"); Bench.Answer(w); w.Prove?.Invoke(); b.Wait(2); if (w.Number is "1.3" or "1.4") { var (x, y) = NumbersIn(w.Reply.Model); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text.Contains($"({Exact.Num(x)} ; {Exact.Num(y)})")), at + "the image in the scene of " + w.Number + ": " + Names()); } }
                // f'(x) with a wrong middle term: the gradient at P, and then the perpendicular line, follow from it.
                b = new Bench("exam-calculus-shifted-cubic", seed); q = b.E.Questions; string wrong = q[0].Reply.Model.Split('=')[1] + " + 7"; q[0].Type(wrong); q[0].Type(wrong); Is(q[0].Missed, at + "7 more is wrong"); var (px, py) = NumbersIn(Notation.Split(q[4].Ask).First(m => m.StartsWith("P(")).Substring(1)); double m1 = Expr.Read(wrong).At(_ => px); if (m1 == 0) continue; q[4].Type($"y = -1/({Exact.Num(m1)}) * (x - ({Exact.Num(px)})) + ({Exact.Num(py)})"); Is(q[4].Got == 3 && q[4].Codes[0] == "follow-through", at + "the line follows: " + q[4].Feedback);
            }
        });
        yield return ("exam-calculus-cubic-concave: the answers agree with the two strips, measured another way", () =>
        {
            var seen = new HashSet<string>(); int ups = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-cubic-concave", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var f = Expr.Read(Notation.Split(e.Problem[1])[1].Split('=')[1]); double F(double x) => f.At(_ => x); double Slope(double x) => (F(x + 1e-4) - F(x - 1e-4)) / 2e-4; { var der = Expr.Read(b.Q("Derivative of a cubic").Reply.Model.Split('=')[1]); for (int i = -3; i <= 3; i++) Close(der.At(_ => i), Slope(i), 1e-5, at + "f'(x)"); }
                // Where f rises and where it bends up, from the heights of three points that are close together.
                var grows = b.Q("Where a cubic increases or decreases"); bool up = grows.Ask.Contains("increasing"); var part = NumberLine.Read(grows.Reply.Model);
                for (double x = -8.03; x < 8; x += 0.1) { bool rises = F(x + 0.001) > F(x - 0.001); Is(part.Pieces.Any(p => x > p.Low && x < p.High) == (rises == up), $"{at}{grows.Reply.Model} at {x}"); }
                double Bend(double x) => F(x + 0.01) + F(x - 0.01) - 2 * F(x); var way = b.Q("The concavity at a point, with a reason"); double here = NumbersList(Notation.Split(way.Ask).First(o => o.StartsWith("x =")))[0]; string good = way.Options[way.Right];
                Is(good.StartsWith(Bend(here) > 0 ? "Concave up" : "Concave down"), at + good); Close(NumbersList(Notation.Split(good)[1].Split('=')[1])[0], Bend(here) / 1e-4, 1e-3, at + "the second derivative"); Is(way.Options.Distinct().Count() == 4, at + "four options"); if (Bend(here) > 0) ups++;
                // The point of inflection is where the gradient is largest or smallest; and the graph has half a turn of symmetry around it.
                var (px, py) = NumbersIn(b.Q("The coordinates of the point of inflection").Reply.Model); double sense = Math.Sign(Bend(9)); for (double x = -8.03; x < 8; x += 0.1) { double g = sense * Slope(x), low = sense * Slope(px); if (Math.Abs(x - px) > 0.05) Is(g > low, at + "the gradient is an extreme at the connector"); }
                Close(F(px), py, 1e-9, at + "on the strip"); foreach (double t in new[] { 0.7, 2.2 }) Close(F(px + t) + F(px - t), 2 * py, 1e-9, at + "symmetry");
                // The rail meets the strip only once, and the difference is a cube.
                var rail = Expr.Read(b.Q("The tangent at the point of inflection").Reply.Model.Split('=')[1]); double cube = F(px + 1) - rail.At(_ => px + 1); foreach (double t in new[] { -2, 0, 0.5, 3 }) Close(F(px + t) - rail.At(_ => px + t), cube * t * t * t, 1e-9, at + "the rail");
                var ends = NumbersList(Notation.Split(e.Problem[3])[1]); double u = ends[0], v = ends[1], best = 0, side = 0; for (double x = u + 0.001; x < v - 0.0005; x += 0.001) { double now = F(x) - Slope(x); if (side == 0) side = Math.Sign(now); Is(now * side > 0, at + "the strips don't cross between the ends"); best = Math.Max(best, now * side); }
                var last = b.Q("The largest vertical distance between f and its derivative"); Close(Expr.Read(last.Reply.Model).Value, best, 2e-5, at + "the longest string"); Is(Math.Abs(F(u) - Slope(u)) < best - 0.2 && Math.Abs(F(v) - Slope(v)) < best - 0.2, at + "the longest one is not at an end"); Is(v - u >= 2, at + "the interval");
                Is(b.AnswerAll() == 21, at + "21 marks"); seen.Add(string.Join(" ", e.Problem) + grows.Ask);
            }
            Is(seen.Count > 60 && ups > 40 && ups < 160, $"{seen.Count} different problems, {ups} concave up");
        });
        yield return ("exam-calculus-cubic-concave: the wall has no numbers until they are calculated, and shows the same answers then", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-cubic-concave", seed); string at = $"seed {seed}: "; var modes = b.E.Controls.OfType<LabChoice>().First(c => c.Id == "mode").Options; var x = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "x"); var w = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "w"); var plane = b.E.Scene.Planes[0];
                foreach (var q in b.E.Questions) { q.Show(); b.Wait(0.05); Is(!plane.Numbers && b.Read("Place") is "?" or "–" && b.Read("Gradient") is "?" or "–" && b.Read("String") is "?" or "–" && (w.Visible() ? w : x).Format(1) == "?", at + "nothing to read off"); }
                var bend = NumbersIn(b.Q("The coordinates of the point of inflection").Reply.Model); double steep = Expr.Read(b.Q("The tangent at the point of inflection").Reply.Model.Split('=')[1]).At(_ => 1) - Expr.Read(b.Q("The tangent at the point of inflection").Reply.Model.Split('=')[1]).At(_ => 0);
                b.AnswerAll(); b.Pick("mode", modes[0]); b.Set("x", bend.Item1); b.Wait(0.05); Is(plane.Numbers, at + "numbers"); var (px, py) = NumbersIn(b.Read("Place")); Close(px, bend.Item1, 1e-9, at + "x"); Close(py, bend.Item2, 1e-9, at + "y"); Close(NumbersList(b.Read("Gradient"))[0], steep, 1e-9, at + "the gradient of the rail");
                var last = b.Q("The largest vertical distance between f and its derivative"); last.Prove(); b.Wait(0.05); double best = NumbersList(b.Read("String"))[0]; Close(best, Expr.Read(last.Reply.Model).Value, 0.03, at + "the longest string"); for (double v = w.Min; v <= w.Max; v += 0.2) { b.Set("w", v); Is(NumbersList(b.Read("String"))[0] <= best + 1e-9, $"{at}the string at {v}"); }
            }
        });
        yield return ("exam-calculus-cubic-concave: the rail follows from a wrong point of inflection", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-cubic-concave", seed); string at = $"seed {seed}: "; var f = Expr.Read(Notation.Split(((ExamProblem)b.E).Problem[1])[1].Split('=')[1]); double F(double x) => f.At(_ => x); var point = b.Q("The coordinates of the point of inflection"); var rail = b.Q("The tangent at the point of inflection");
                string wrong = point.Slips.First(o => o.Code == (seed % 2 == 0 ? "signs-of-roots" : "y-from-derivative")).Typed(); point.Type(wrong); if (!point.Closed) point.Type(wrong); Is(point.Closed && point.Missed, at + "wrong"); var (px, py) = NumbersIn(wrong);
                double g = Math.Round((F(px + 1e-4) - F(px - 1e-4)) / 2e-4, 3); rail.Type($"y = {Exact.Num(g)}x + ({Exact.Num(py - g * px)})"); Is(rail.Got == rail.Marks && rail.Codes.Contains("follow-through"), $"{at}{wrong} then {rail.Typed}: {rail.Feedback}");
            }
        });
        yield return ("exam-calculus-derivative-graph: the answers agree with the level, added up from the rate", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-derivative-graph", seed); var e = (ExamProblem)b.E; var q = e.Questions; string at = $"seed {seed}: "; List<double> In(string text, int part) => NumbersList(Notation.Split(text)[part].Trim('P', 'Q', 'R'));
                double p = In(e.Problem[2], 5)[0], z = In(e.Problem[2], 7)[0], r = In(e.Problem[2], 11)[1], d = NumbersList(Notation.Split(e.Problem[3])[1].Split('=')[1])[0];
                // The rate comes from the three points. The level is the sum of many small steps from midnight.
                double Rate(double x) => r * (x - p) * (x - z) / (p * z); const double h = 0.01; const int far = 1200; var level = new double[2 * far + 1]; level[far] = d; for (int i = 1; i <= far; i++) { level[far + i] = level[far + i - 1] + h * Rate((i - 0.5) * h); level[far - i] = level[far - i + 1] - h * Rate(-(i - 0.5) * h); }
                double L(int i) => level[far + i];
                NumberLine rises = NumberLine.Read(q[1].Reply.Model), hollow = NumberLine.Read(q[4].Reply.Model); bool up = q[1].Ask.Contains("INCREASE"), cup = q[4].Ask.Contains("concave up"), highest = q[2].Ask.Contains("MAXIMUM"); int tops = 0, bends = 0;
                double local = Expr.Read(q[2].Reply.Model.Split('=')[1]).Value, bend = Expr.Read(q[3].Reply.Model.Split('=')[1]).Value; var f = Expr.Read(q[6].Reply.Model.Split('=')[1]);
                for (int i = -far + 2; i < far - 2; i++)
                {
                    double x = i * h, step = L(i + 1) - L(i), before = L(i) - L(i - 1), curl = step - before, next = L(i + 2) - 2 * L(i + 1) + L(i); if (Math.Abs(step) > 1e-3) Is(rises.Has(x + h / 2) == step > 0 == up, $"{at}rise at {x}"); if (Math.Abs(curl) > 1e-3) Is(hollow.Has(x) == curl > 0 == cup, $"{at}concave at {x}");
                    if ((highest ? before > 1e-9 && step < -1e-9 : before < -1e-9 && step > 1e-9)) { tops++; Close(local, x, 0.011, at + "the local maximum or minimum"); } if (curl * next < 0 || Math.Abs(curl) < 1e-9) { bends++; Close(bend, x, 0.011, at + "the point of inflection"); }
                    if (i % 50 == 0) Close(f.At(_ => x), L(i), 0.02 + 1e-4 * Math.Abs(L(i)), $"{at}the level at {x}");
                }
                Is(tops == 1 && bends >= 1, $"{at}{tops} turning points and {bends} bends"); foreach (var t in new[] { q[1].Reply.Model.Replace("<", "≤").Replace(">", "≥") }) { q[1].Type(t); Is(q[1].Got == 2, at + "end points may belong to the interval"); }
                // Move the rate up or down in steps of 0.25: does the level still fall, or rise?
                var never = NumberLine.Read(q[7].Reply.Model); bool fall = q[7].Ask.Contains("NEVER fall"); for (double t = 0; t <= 40; t += 0.25) { bool ok = true; for (int i = -far; i <= far; i++) { double v = Rate(i * h) + (fall ? t : -t); if (fall ? v < -1e-9 : v > 1e-9) { ok = false; break; } } Is(never.Has(t) == ok, $"{at}t = {t}"); }
                seen.Add(q[6].Reply.Model);
            }
            Is(seen.Count >= 100, $"only {seen.Count} different reservoirs");
        });
        yield return ("exam-calculus-derivative-graph: the drawing is marked in four parts, and the tank stays closed until it is done", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                Bench b = null; Question[] q = null; double p = 0, z = 0, d = 0, m = 0; string at = $"seed {seed}: "; Expr f = null; LabSlider py = null;
                void Fresh() { b = new Bench("exam-calculus-derivative-graph", seed); q = b.E.Questions.ToArray(); f = Expr.Read(q[6].Reply.Model.Split('=')[1]); d = f.At(_ => 0); m = f.At(_ => 3) - 3 * f.At(_ => 2) + 3 * f.At(_ => 1) - d; var n = Notation.Split(((ExamProblem)b.E).Problem[2]); p = NumbersList(n[5])[0]; z = NumbersList(n[7])[0]; py = b.E.Controls.OfType<LabSlider>().First(s => s.Id == "py"); }
                void Put(string n, double x, double part) { b.Pick("point", n); if (n != "C") b.Set("px", x); b.Set("py", n == "C" ? part : py.Min + part * (py.Max - py.Min)); }
                Shape Water() => b.E.Scene.Shapes.First(s => s.Colour == "3B9BD4");
                Fresh(); double high = m > 0 ? 0.7 : 0.3; Put("A", p, high); Put("B", z, 1 - high); Put("C", 0, d); q[5].CheckDrawing(); Is(q[5].Got == 4, at + "by hand: " + q[5].Feedback); b.Wait(0.05); Is(!Water().Visible && b.Read("Water level") == "?", at + "the other questions are open"); foreach (int i in new[] { 1, 2, 3, 4 }) Bench.Answer(q[i]); b.Wait(0.05); Is(Water().Visible, at + "the tank is open");
                foreach (double part in new[] { 0.1, 0.5, 0.9 })
                {   // The water stands as high as the graph, on the same scale as the plane.
                    var x = b.E.Controls.OfType<LabSlider>().First(s => s.Id == "x"); b.Set("x", x.Min + part * (x.Max - x.Min)); b.Wait(0.05); var w = Water(); double rim = -99; for (int i = 1; i < w.Points.Length; i += 3) rim = Math.Max(rim, w.Points[i]); Close(b.E.Scene.Planes[0].Of(new V3(0, rim, 0)).y, f.At(_ => x.Value), 0.01, at + "the water level"); Close(NumbersList(b.Read("Water level"))[0], f.At(_ => x.Value), 0.051, at + "the reading");
                }
                Fresh(); Put("A", z, 1 - high); Put("B", p, high); Put("C", 0, d); q[5].CheckDrawing(); Is(q[5].Got == 4, at + "A and B may change places: " + q[5].Feedback);
                Fresh(); Put("A", p, 1 - high); Put("B", z, high); Put("C", 0, d); q[5].CheckDrawing(); Is(!q[5].Closed && q[5].Codes[0] == "upside-down", at + "upside down: " + q[5].Feedback); q[5].CheckDrawing(); Is(q[5].Got == 2, $"{at}upside down gets {q[5].Got}");
                Fresh(); Put("A", p, high); Put("B", z, 1 - high); Put("C", 0, d + (d > 0 ? -8 : 8)); q[5].CheckDrawing(); Is(q[5].Codes[0] == "y-intercept", at + "y-intercept: " + q[5].Feedback);
                Fresh(); Put("A", (p + z) / 2, high); Put("B", z + 1, 1 - high); q[5].CheckDrawing(); Is(q[5].Codes[0] == "turning-point-of-derivative", at + "the turning point of the derivative: " + q[5].Feedback);
            }
        });
        yield return ("exam-calculus-derivative-graph: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                Bench b = null; Question[] q = null; void Fresh() { b = new Bench("exam-calculus-derivative-graph", seed); q = b.E.Questions.ToArray(); } void Miss(Question a, string t) { a.Type(t); if (!a.Closed) a.Type(t); Is(a.Closed && a.Missed, $"seed {seed}: {t} is wrong"); }
                void Follows(Question a, string t) { a.Type(t); Is(a.Got == a.Marks && a.Codes.Contains("follow-through"), $"seed {seed}: {t} follows: {a.Feedback}"); }
                Fresh(); string sign = q[4].Reply.Model.Contains(">") ? ">" : "<"; Miss(q[3], "x = 11"); Follows(q[4], $"x {sign} 11");
                // Twice the right function has twice the lowest rate, and with another constant nothing changes.
                Fresh(); string f = q[6].Reply.Model.Split('=')[1]; double limit = NumbersList(q[7].Reply.Model.Replace("t >=", ""))[0]; Miss(q[6], $"f(x) = 2({f})"); Follows(q[7], $"t ≥ {Exact.Num(2 * limit)}"); Fresh(); Miss(q[6], $"f(x) = {f} + 100"); q[7].Type(q[7].Reply.Model); Is(q[7].Got == 3, "the right limit is still right");
            }
        });
        yield return ("exam-calculus-motion: the answers agree with two trips, driven step by step", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-motion", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr Given(int line, string name) => Expr.Read(Notation.Split(e.Problem[line]).First(o => o.StartsWith(name)).Split('=')[1]); var sOf = Given(1, "s(t) ="); var vOf = Given(2, "d'(t) ="); double S(double t) => sOf.At(_ => t); double Fast(double t) => vOf.At(_ => t);
                double end = NumbersList(Notation.Split(e.Problem[1]).First(o => o.StartsWith("0 <=")))[1]; double Right(string of) => Expr.Read(b.Q(of).Reply.Model).Value; double When(string of) => NumbersList(Notation.Split(b.Q(of).Ask).First(o => o.StartsWith("t =")))[0];
                Close(Right("The distance at the start"), S(0), 1e-9, at + "start"); double t1 = When("The speed at a time"), t2 = When("The acceleration at a time"); Close(Right("The speed at a time"), (S(t1 + 1e-4) - S(t1 - 1e-4)) / 2e-4, 1e-5, at + "speed"); Is(Right("The speed at a time") > 0, at + "a speed is positive"); Close(Right("The acceleration at a time"), (S(t2 + 0.01) + S(t2 - 0.01) - 2 * S(t2)) / 1e-4, 1e-5, at + "acceleration");
                // Drive A in small steps: add every step for the total distance, and note when it goes back.
                double way = 0, low = 99, high = 0; int parts = 0; bool was = false; for (int i = 0; i < 3000; i++) { double u = end * i / 3000, v = end * (i + 1) / 3000, step = S(v) - S(u); way += Math.Abs(step); if (step < 0) { low = Math.Min(low, u); high = Math.Max(high, v); } if (step < 0 != was) { parts++; was = step < 0; } Is(S(v) > 1.9, at + "the robot never meets the table"); }
                var home = NumberLine.Read(b.Q("When something moves back").Reply.Model).Pieces.Single(); Close(home.Low, low, 0.004, at + "turns back"); Close(home.High, high, 0.004, at + "turns again"); Is(parts == 2 && high < end - 0.5, at + "two turns"); Close(Right("The total distance with turns"), way, 2e-3, at + "total distance");
                // Drive B until it stands still: the distance is the sum of speed times time.
                double top = 0, sum = 0, h = 0.004, t = 0; do { top = Math.Max(top, Fast(t)); sum += Fast(t + h / 2) * h; t += h; } while (Fast(t) > 1e-6); Close(Right("The maximum speed"), top, 1e-3, at + "maximum speed"); Close(Right("The distance when the speed is given"), sum, 1e-3, at + "from P to Q"); Is(Fast(0) == 0 && top < 61, at + "from rest");
                Is(b.AnswerAll() == 20, at + "20 marks"); seen.Add(string.Join(" ", e.Problem));
            }
            Is(seen.Count > 100, $"{seen.Count} different problems");
        });
        yield return ("exam-calculus-motion: the scene hides its numbers until they are calculated, and then agrees", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-motion", seed); string at = $"seed {seed}: "; var qs = b.E.Questions; var a = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "t"); var u = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "u"); string[] names = { "Time", "Distance", "Speed" };
                foreach (var q in qs) { q.Show(); b.Wait(0.05); Is(names.All(n => b.Read(n) == "?") && (a.Visible() ? a : u).Format(1) == "?" && b.E.Scene.Planes.All(o => !o.Numbers), at + "nothing to read off for " + q.Concept); }
                b.AnswerAll(); double Of(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Now(string n) => NumbersList(b.Read(n))[0];
                b.Q("The distance at the start").Prove(); b.Wait(0.02); Close(Now("Distance"), Of("The distance at the start"), 0.01, at + "start"); b.Q("The speed at a time").Prove(); b.Wait(0.02); Close(Now("Speed"), Of("The speed at a time"), 0.01, at + "speed");
                b.Q("The maximum speed").Prove(); b.Wait(0.02); Close(Now("Speed"), Of("The maximum speed"), 0.051, at + "maximum"); b.Q("The distance when the speed is given").Prove(); b.Wait(0.02); Close(Now("Distance"), Of("The distance when the speed is given"), 0.051, at + "at Q"); Close(Now("Speed"), 0, 0.01, at + "at rest");
                // A press on Drive takes the robot to the end, and it stops there.
                b.Press("play"); b.Wait(8); Close(Now("Time"), u.Max, 1e-9, at + "the trip ends");
            }
        });
        yield return ("exam-calculus-motion: the total distance follows from wrong times for turning round", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-motion", seed); string at = $"seed {seed}: "; var back = b.Q("When something moves back"); var s = Expr.Read(Notation.Split(((ExamProblem)b.E).Problem[1]).First(o => o.StartsWith("s(t) =")).Split('=')[1]); double S(double t) => s.At(_ => t); double end = NumbersList(Notation.Split(((ExamProblem)b.E).Problem[1]).First(o => o.StartsWith("0 <=")))[1];
                string wrong = back.Slips.First(o => o.Code == "acceleration-for-velocity").Typed(); back.Type(wrong); if (!back.Closed) back.Type(wrong); Is(back.Closed && back.Missed, at + "wrong"); double turn = NumbersList(wrong)[1]; var far = b.Q("The total distance with turns");
                double mine = Math.Abs(S(turn) - S(0)) + Math.Abs(S(end) - S(turn)); if (Math.Abs(mine - Expr.Read(far.Reply.Model).Value) < 0.01) continue; far.Type(Exact.Num(mine, 4)); Is(far.Got == far.Marks && far.Codes.Contains("follow-through"), $"{at}{wrong} then {far.Typed}: {far.Feedback}");
            }
        });
        yield return ("exam-calculus-find-cubic: the equations have the points that the problem gives, checked by walking along the graphs", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-find-cubic", seed); var e = (ExamProblem)b.E; var q = e.Questions; string at = $"seed {seed}: "; double[] Points(string text) => System.Text.RegularExpressions.Regex.Matches(text, @"[ACDTI]\((-?\d+) ; (-?\d+)\)").Cast<System.Text.RegularExpressions.Match>().SelectMany(o => new[] { double.Parse(o.Groups[1].Value), double.Parse(o.Groups[2].Value) }).ToArray();
                Func<double, double> Of(Question a) { var f = Expr.Read(a.Reply.Model.Split('=')[1]); return x => f.At(_ => x); } Func<double, double> f = Of(q[1]), g = Of(q[3]), h = Of(q[4]); double[] s = Points(e.Problem[1]), t = Points(e.Problem[2]), i = Points(e.Problem[3]), o = q[2].Reply.Model.Trim('(', ')').Split(';').Select(v => Expr.Read(v).Value).ToArray();
                // The snake: it is 0 at A and at C only, has the same sign on both sides of A, and turns at A and at B only.
                Close(f(s[0]), 0, 1e-9, at + "A"); Close(f(s[2]), 0, 1e-9, at + "C"); Close(f(0), s[5], 1e-9, at + "D"); Is(f(s[0] - 0.01) * f(s[0] + 0.01) > 0, at + "it touches at A"); Is(f(s[2] - 0.01) * f(s[2] + 0.01) < 0, at + "it crosses at C"); Close(f(o[0]), o[1], 1e-9, at + "B lies on the snake"); Is(o[1] > 0, at + "B is above the ground");
                var turns = new List<double>(); for (int k = -1000; k < 1000; k++) { double x = k / 100.0 + 0.003; if ((f(x + 0.01) - f(x)) * (f(x + 0.02) - f(x + 0.01)) < 0) turns.Add(x + 0.01); } Is(turns.Count == 2 && turns.Any(x => Math.Abs(x - s[0]) < 0.011) && turns.Any(x => Math.Abs(x - o[0]) < 0.011), at + "the turning points");
                // The arch turns at T, and every other pair of numbers misses T or is not level there. The slide is steepest at I.
                Close(g(0), 0, 1e-9, at + "O"); Close(g(t[0]), t[1], 1e-9, at + "T"); foreach (double d in new[] { 0.01, 0.1, 0.5 }) Is(g(t[0] - d) < t[1] && g(t[0] + d) < t[1], at + "T is the highest point near it"); bool square = q[3].Ask.Contains("nx^2"); Is(Math.Abs(square ? g(1) + g(-1) - 2 * g(0) : g(1) + g(-1)) > 0.5 == square, at + "the form of g");
                Close(h(i[0]), i[1], 1e-9, at + "I"); double Slope(double x) => (h(x + 0.001) - h(x - 0.001)) / 0.002; double low = i[0] - 0.5, high = i[0] + 0.5, steep = Math.Abs(Slope(i[0])); for (double x = low; x <= high; x += 0.05) Is(Math.Abs(Slope(x)) <= steep + 1e-6, at + "the slide is steepest at I"); Close(Slope(low), Slope(high), 1e-5, at + "equal slopes on both sides of I");
                var form = Expr.Read(Notation.Split(e.Problem[3])[1].Split('=')[1]); Close(form.At(_ => 0), h(0), 1e-9, at + "the number without x"); double lead = form.At(v => v == "x" ? 1 : 0) - h(0); Close((h(3) - 3 * h(2) + 3 * h(1) - h(0)) / 6, lead, 1e-9, at + "the number in front of x^3");
                seen.Add(q[1].Reply.Model); seen.Add(q[3].Reply.Model); seen.Add(q[4].Reply.Model);
            }
            Is(seen.Count >= 50, $"only {seen.Count} different pipes");
        });
        yield return ("exam-calculus-find-cubic: the pipes stand on their graphs, and the red line fits only for the right numbers", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-calculus-find-cubic", seed); var q = b.E.Questions; string at = $"seed {seed}: "; var plane = b.E.Scene.Planes[0]; string[] pipes = { "15803D", "1D4ED8", "7C3AED" }; var parts = new[] { 1, 3, 4 };
                for (int k = 0; k < 3; k++)
                {
                    b.E.Controls.OfType<LabChoice>().First(c => c.Id == "mode").Set(k); b.Wait(0.05); Is(!plane.Numbers && !plane.Grid, at + "no scale before the answer"); var f = Expr.Read(q[parts[k]].Reply.Model.Split('=')[1]); var pipe = b.E.Scene.Shapes.First(s => s.Colour == pipes[k] && s.Visible && s.Points.Length > 900);
                    int n = 0; for (int i = 0; i + 29 < pipe.Points.Length; i += 30, n++) { double x = 0, y = 0; for (int c = 0; c < 10; c++) { x += pipe.Points[i + 3 * c] / 10; y += pipe.Points[i + 3 * c + 1] / 10; } var (u, v) = plane.Of(new V3(x, y, 0)); if (v > plane.Y0 + 0.5 && v < plane.Y1 - 0.5) Close(v, f.At(_ => u), 0.02 * (plane.Y1 - plane.Y0), $"{at}pipe {k} at {u}"); if (n > 170) break; } Is(n > 20, at + "a whole pipe");
                    foreach (var c in b.E.Controls.OfType<LabSlider>().Where(c => c.Visible())) Is(c.Format(1) == "?", at + "the sliders hide their numbers"); q[parts[k]].Show(); b.Wait(0.05); Is(!plane.Numbers, at + "Show hides the scale");
                }
                foreach (var a in q) Bench.Answer(a); q[1].Prove(); b.Wait(0.05); Is(plane.Numbers, at + "the scale is there after the answer"); double Reading(string name) => NumbersList(b.Read(name).Split('=')[1])[0]; double Wanted(int part, string letter) => double.Parse(System.Text.RegularExpressions.Regex.Match(((ExamProblem)b.E).Problem[part], letter + @"\(-?\d+ ; (-?\d+)\)").Groups[1].Value);
                Close(Reading("Red line, height"), Wanted(1, "D"), 1e-9, at + "D"); q[3].Prove(); b.Wait(0.05); Close(Reading("Red line, height"), Wanted(2, "T"), 1e-9, at + "T"); Close(Reading("Red line, derivative"), 0, 1e-9, at + "level at T"); q[4].Prove(); b.Wait(0.05); Close(Reading("Red line, height"), Wanted(3, "I"), 1e-9, at + "I"); Close(Reading("Red line, derivative"), 0, 1e-9, at + "inflection at I");
            }
        });
        yield return ("exam-calculus-find-cubic: a wrong equation still earns the marks for its own turning point", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-find-cubic", seed); var q = b.E.Questions; string f = q[1].Reply.Model.Split('=')[1]; double[] o = q[2].Reply.Model.Trim('(', ')').Split(';').Select(v => Expr.Read(v).Value).ToArray();
                for (int k = 0; k < 2; k++) q[1].Type($"f(x) = 3({f})"); Is(q[1].Closed && q[1].Missed, "a wrong equation"); q[2].Type($"({Exact.Num(o[0])} ; {Exact.Num(3 * o[1])})"); Is(q[2].Got == 4 && q[2].Codes.Contains("follow-through"), $"seed {seed}: {q[2].Feedback}");
            }
        });
        yield return ("exam-calculus-truck-and-tube: the answers agree with a search through all speeds and all tubes", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("exam-calculus-truck-and-tube", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: ";
                var trip = NumbersList(e.Problem[1]); double d = trip[1], n = 2 / trip[2], w = trip[3]; double Cost(double v) => d / v * (v * v / n + w);
                double best = 0, low = double.MaxValue; for (double v = 1; v <= 300; v += 0.01) if (Cost(v) < low) { low = Cost(v); best = v; }
                Close(Expr.Read(b.Q("A time in terms of a speed").Reply.Model).At(_ => 70), d / 70, 1e-9, at + "time");
                var c = Expr.Read(Notation.Split(b.Q("A cost in terms of a speed").Ask)[1].Split('=')[1]); foreach (double v in new[] { 40.0, 77.0, 130.0 }) Close(c.At(_ => v), Cost(v), 1e-6, at + "C(v)");
                Close(Expr.Read(b.Q("The speed for the lowest cost").Reply.Model).Value, best, 0.011, at + "the best speed"); Close(Expr.Read(b.Q("The lowest cost").Reply.Model).Value, low, 0.0051, at + "the lowest cost");
                double p = NumbersList(e.Problem[2])[1]; double Vol(double x) { double r = x / (2 * Math.PI); return Math.PI * r * r * (p / 2 - x); }
                double side = 0, most = 0; for (double x = 0.001; x < p / 2; x += 0.001) if (Vol(x) > most) { most = Vol(x); side = x; }
                Close(Expr.Read(b.Q("A radius from a circumference").Reply.Model.Split('=')[1]).At(_ => 10), 10 / (2 * Math.PI), 1e-9, at + "r");
                var vx = Expr.Read(Notation.Split(b.Q("A volume in terms of one variable").Ask)[1].Split('=')[1]); foreach (double x in new[] { 5.0, 17.0, 23.5 }) Close(vx.At(_ => x), Vol(x), 1e-6, at + "V(x)");
                Close(Expr.Read(b.Q("The value of x for the largest volume").Reply.Model).Value, side, 0.0011, at + "the best side"); Close(Expr.Read(b.Q("The largest volume").Reply.Model).Value, most, 0.051, at + "the largest volume");
                foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var slip in q.Slips) { var t = slip.Typed(); Is(q.Reply.Judge(t).Is != Judged.Right, at + q.Concept + ": " + slip.Code + " is wrong"); }
                seen.Add($"{d} {n} {w} {p}");
            }
            Is(seen.Count >= 30, $"only {seen.Count} different problems");
        });
        yield return ("exam-calculus-truck-and-tube: a wrong speed or a wrong side still earns the marks after it", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-truck-and-tube", seed); var e = (ExamProblem)b.E; var trip = NumbersList(e.Problem[1]); double d = trip[1], n = 2 / trip[2], w = trip[3]; double p = NumbersList(e.Problem[2])[1];
                var speed = b.Q("The speed for the lowest cost"); var cost = b.Q("The lowest cost"); double best = Expr.Read(speed.Reply.Model).Value; string wrong = Exact.Num(best + 10);
                speed.Type(wrong); if (!speed.Closed) speed.Type(wrong); Is(speed.Missed, $"seed {seed}: a wrong speed"); cost.Type(Exact.Num(Math.Round(d / (best + 10) * ((best + 10) * (best + 10) / n + w), 2)));
                Is(cost.Got == cost.Marks, $"seed {seed}: the cost follows from the wrong speed: {cost.Feedback}");
                var side = b.Q("The value of x for the largest volume"); var most = b.Q("The largest volume"); double x = p / 3 - 2; double r = x / (2 * Math.PI);
                side.Type(Exact.Num(x)); if (!side.Closed) side.Type(Exact.Num(x)); Is(side.Missed, $"seed {seed}: a wrong side"); most.Type(Exact.Num(Math.Round(Math.PI * r * r * (p / 2 - x), 1)));
                Is(most.Got == most.Marks, $"seed {seed}: the volume follows from the wrong side: {most.Feedback}");
            }
        });
        yield return ("exam-calculus-water-tank: the answers agree with a search through all troughs and tanks", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-water-tank", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double k = NumbersList(Notation.Split(e.Problem[1])[5])[0], hold = NumbersList(e.Problem[2]).First(n => n > 2), floor = NumbersList(e.Problem[3])[0], rest = NumbersList(e.Problem[3]).Last(n => n > 100);
                double Value(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value;
                // The trough: the metal that the ends don't use is a rectangle around half a circle. Water is a half circle times a length.
                double Water(double r) => r * r * Math.PI / 2 * ((k * Math.PI - Math.PI * r * r) / (Math.PI * r)); double top = 0, best = 0; for (double r = 1; r * r < k; r += 0.01) if (Water(r) > top) { top = Water(r); best = r; }
                Close(Value("The value of x for the largest volume"), best, 0.011, at + "x"); Close(Value("The largest volume"), top / 1000, 0.051, at + "litres"); Is(best > 20 && best < 45 && Math.Abs(k - 1200) > 1, at + "a sensible trough");
                var steps = b.Q("A volume in terms of one variable").Steps; Expr End(string line) => Expr.Read(Notation.Split(line).Last(t => t.Contains("=")).Split('=').Last());
                foreach (double r in new[] { 11, best, best * 1.4 }) { Close(End(steps.Lines[0]).At(_ => r), Water(r) / (Math.PI * r * r / 2), 1e-6, at + "h"); Close(End(steps.Lines[2]).At(_ => r), Water(r), 1e-5, at + "V, substituted"); Close(End(steps.Lines[3]).At(_ => r), Water(r), 1e-5, at + "V"); Is(steps.Extra.All(x => Math.Abs(End(x).At(_ => r) - (x.Contains("h =") ? Water(r) / (Math.PI * r * r / 2) : Water(r))) > 0.1), at + "the extra lines are wrong"); }
                // The tank: every piece of metal on its own.
                double Pay(double u) { double h = hold / u / (2 * u); return u * 2 * u * floor + u * 2 * u * rest + (u * h + 2 * u * h) * 2 * rest; } var own = Expr.Read(b.Q("The cost in terms of x").Reply.Model.Split('=')[1]); var tall = Expr.Read(b.Q("The height in terms of x").Reply.Model.Split('=')[1]); double low = 1e9, wide = 0;
                for (double u = 0.3; u < 5; u += 0.001) if (Pay(u) < low) { low = Pay(u); wide = u; } foreach (double u in new[] { 0.7, 1.3, 2.9 }) { Close(own.At(_ => u), Pay(u), 1e-6, at + "cost"); Close(tall.At(_ => u) * u * 2 * u, hold, 1e-9, at + "height"); }
                Close(Value("The value of x for the lowest cost"), wide, 0.0061, at + "width"); var last = b.Q("The lowest cost when x is limited"); double stand = NumbersList(last.Ask)[0]; for (double u = 0.3; u < stand - 0.01; u += 0.05) Is(Pay(u) > Pay(stand), at + "the widest tank is the cheapest"); Is(stand < wide - 0.2 && last.Options[last.Right].Contains($"x = {Exact.Num(stand)}") && last.Options[last.Right].Contains("decreases"), at + "the block");
                Is(b.AnswerAll() == 20, at + "20 marks"); seen.Add($"{k} {hold} {floor} {rest}");
            }
            Is(seen.Count > 150, $"only {seen.Count} different problems");
        });
        yield return ("exam-calculus-water-tank: the metal in the scene has the area and the price of the problem, folded and flat", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("exam-calculus-water-tank", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double k = NumbersList(Notation.Split(e.Problem[1])[5])[0], hold = NumbersList(e.Problem[2]).First(n => n > 2), floor = NumbersList(e.Problem[3])[0], rest = NumbersList(e.Problem[3]).Last(n => n > 100);
                double Area(string colour)
                {
                    var s = e.Scene.Shapes.First(x => x.Colour == colour && x.Points.Length > 0); V3 P(int i) => new V3(s.Points[i * 3], s.Points[i * 3 + 1], s.Points[i * 3 + 2]); double sum = 0; for (int i = 0; i < s.Triangles.Length; i += 3) sum += V3.Cross(P(s.Triangles[i + 1]) - P(s.Triangles[i]), P(s.Triangles[i + 2]) - P(s.Triangles[i])).Length / 2; return sum;
                }
                double best = Math.Sqrt(k / 3), one = Math.Pow(0.85 / best, 2), side = Expr.Read(b.Q("The value of x for the lowest cost").Reply.Model).Value; var x = e.Controls.OfType<LabSlider>().First(c => c.Id == "x"); var w = e.Controls.OfType<LabSlider>().First(c => c.Id == "w");
                foreach (double r in new[] { x.Min, best, x.Max }) foreach (int turn in new[] { 0, 1 }) { b.Set("x", r); b.Press("open"); b.Wait(turn == 0 ? 2.5 : 0.3); Close((Area("9DB4C8") + Area("5FA8A0")) / one, k * Math.PI, 0.012 * k * Math.PI, $"{at}metal at {r}"); }
                Is(b.Read("Volume of the trough") == "?" && b.Read("Cost of the tank") == "–", at + "the volume waits"); b.Pick("job", "The tank"); Is(b.Read("Cost of the tank") == "?", at + "the cost waits"); Is(!e.Controls.First(c => c.Id == "view").Visible(), at + "no graph yet");
                b.AnswerAll(); var least = b.Q("The value of x for the lowest cost"); least.Prove(); b.Wait(0.2); double cheap = NumbersList(b.Read("Cost of the tank"))[0]; b.Pick("view", "The metal"); double price = 0, scale = 0;
                foreach (double u in new[] { w.Min, w.Max }) { b.Set("w", u); b.Press("open"); b.Wait(2.5); double orange = Area("F59E0B"); scale = orange / (2 * w.Value * w.Value); price = orange / scale * floor + Area("9DB4C8") / scale * rest; Close(price, NumbersList(b.Read("Cost of the tank"))[0], 1, at + "price of the metal"); Is(price > cheap, at + "the best tank is cheaper"); b.Press("open"); b.Wait(2.5); }
                Close(scale, Math.Pow(0.78 / side, 2), 0.01 * scale, at + "scale"); var litres = b.Q("The largest volume"); litres.Prove(); b.Wait(0.1); Close(NumbersList(b.Read("Volume of the trough"))[0], Expr.Read(litres.Reply.Model).Value, 0.051, at + "litres in the scene");
            }
        });
        yield return ("exam-calculus-water-tank: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed && q.Got == 0, $"seed {seed}: {q.Concept} is closed, with no marks: {t} got {q.Got}"); } void Follows(Question q, string t) { q.Type(t); Is(q.Got == q.Marks && q.Codes.Contains("follow-through"), $"seed {seed}: {q.Concept}: {t} follows: {q.Feedback}"); }
                var b = new Bench("exam-calculus-water-tank", seed); var e = (ExamProblem)b.E; double k = NumbersList(Notation.Split(e.Problem[1])[5])[0], hold = NumbersList(e.Problem[2]).First(n => n > 2), floor = NumbersList(e.Problem[3])[0], rest = NumbersList(e.Problem[3]).Last(n => n > 100);
                Twice(b.Q("The value of x for the largest volume"), "10"); Follows(b.Q("The largest volume"), Exact.Fixed(Math.PI * 50 * (k / 10 - 10) / 1000, 1));
                Twice(b.Q("The height in terms of x"), $"{hold}/x^2"); double a = 2 * (floor + rest), c = 6 * rest * hold; Follows(b.Q("The cost in terms of x"), $"{a}x^2 + {c}/x");
                b = new Bench("exam-calculus-water-tank", seed); Twice(b.Q("The cost in terms of x"), $"{2 * floor}x^2 + {c / 2}/x"); Follows(b.Q("The value of x for the lowest cost"), Exact.Fixed(Math.Pow(c / 2 / (4 * floor), 1 / 3.0), 2));
            }
        });
        yield return ("exam-calculus-rectangle-under-curve: the answers agree with a search along the shore and the path", () =>
        {
            var seen = new HashSet<string>(); int left = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-rectangle-under-curve", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr Given(int line) => Expr.Read(Notation.Split(e.Problem[line]).First(o => o.Contains("(x) =")).Split('=')[1]); var f = Given(0); var g = Given(2); double F(double x) => f.At(_ => x); double G(double x) => g.At(_ => x);
                double End(int n) => NumbersList(Notation.Split(e.Problem[2]).Where(o => o.StartsWith("x =")).ElementAt(n))[0]; double s = End(0), t = End(1); var (bx, by) = NumbersIn(Notation.Split(e.Problem[3]).First(o => o.StartsWith("B(")));
                var area = Expr.Read(b.Q("The area of a rectangle under a graph").Reply.Model.Split('=')[1]); double best = 0, wide = 0; for (double x = 0.001; F(x) > 0; x += 0.001) { double now = (x - -x) * F(x); if (now > best) { best = now; wide = x; } } foreach (double x in new[] { 0.4, 1.7 }) Close(area.At(_ => x), 2 * x * F(x), 1e-9, at + "A(x)"); Close(Expr.Read(b.Q("The largest rectangle under a parabola").Reply.Model).Value, best, 0.0052, at + "the largest area");
                // The path starts and ends at the shore, and is on the land between.
                Close(G(s), F(s), 1e-9, at + "S"); Close(G(t), F(t), 1e-9, at + "T"); Is(t > s && F(s) > 0.4 && F(t) > 0.4, at + "S and T are not at the wall"); double gap = 0; for (double x = s + 0.001; x < t - 0.0005; x += 0.001) { double now = G(x) - F(x); Is(now > 0, at + "the path is on the land"); gap = Math.Max(gap, now); } Close(Expr.Read(b.Q("The largest vertical distance between two graphs").Reply.Model).Value, gap, 1e-5, at + "from path to shore");
                double Far(double x) => Math.Sqrt((x - bx) * (x - bx) + (F(x) - by) * (F(x) - by)); var square = Expr.Read(b.Q("The square of a distance in terms of x").Reply.Model.Split('=').Last()); foreach (double x in new[] { -1.3, 0.6, 2.2 }) Close(square.At(_ => x), Far(x) * Far(x), 1e-9, at + "BP squared");
                double near = 99, where = 0; for (double x = -12; x < 12; x += 0.001) if (Far(x) < near) { near = Far(x); where = x; } Close(Expr.Read(b.Q("The shortest distance from a point to a graph").Reply.Model).Value, near, 1e-5, at + "the shortest pipe"); Is(F(where) > 0.4 && F(bx) < by && by > 0.4, at + "P is on the shore and B is on the land"); Is(Math.Abs(Math.Abs(where) - wide) > 0.05 && Math.Abs(where - s) > 0.9 && Math.Abs(where - t) > 0.9, at + "the three places are different"); if (bx < 0) left++;
                // The line BP is perpendicular to the tangent, the second method of the marking guidelines.
                Close((F(where) - by) / (where - bx) * (F(where + 1e-4) - F(where - 1e-4)) / 2e-4, -1, 0.02, at + "perpendicular"); Is(b.AnswerAll() == 20, at + "20 marks"); seen.Add(string.Join(" ", e.Problem));
            }
            Is(seen.Count > 60 && left > 50 && left < 150, $"{seen.Count} different problems, {left} with B on the left");
        });
        yield return ("exam-calculus-rectangle-under-curve: the scene measures the same, and hides it until the question is closed", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-rectangle-under-curve", seed); string at = $"seed {seed}: "; var modes = b.E.Controls.OfType<LabChoice>().First(c => c.Id == "mode").Options; string[] names = { "Area", "Path to shore", "Pipe" }, sliders = { "x", "w", "p" }, asks = { "The largest rectangle under a parabola", "The largest vertical distance between two graphs", "The shortest distance from a point to a graph" };
                for (int i = 0; i < 3; i++) { b.Pick("mode", modes[i]); b.Wait(0.05); Is(b.Read(names[i]) == "?", at + names[i] + " waits"); } b.AnswerAll();
                for (int i = 0; i < 3; i++)
                {
                    var q = b.Q(asks[i]); q.Prove(); b.Wait(0.05); double best = NumbersList(b.Read(names[i]))[0]; Close(best, Expr.Read(q.Reply.Model).Value, 0.0101, at + names[i]); var by = b.E.Controls.OfType<LabSlider>().First(c => c.Id == sliders[i]);
                    for (double v = by.Min; v <= by.Max; v += by.Step * 4) { b.Set(sliders[i], v); double now = NumbersList(b.Read(names[i]))[0]; Is(i == 2 ? now >= best - 1e-9 : now <= best + 1e-9, $"{at}{names[i]} at {v}: {now} against {best}"); }
                }
            }
        });
        yield return ("exam-calculus-rectangle-under-curve: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed && q.Got == 0, $"seed {seed}: {q.Concept} is closed, with no marks: {t} got {q.Got}"); } void Follows(Question q, string t) { q.Type(t); Is(q.Got == q.Marks && q.Codes.Contains("follow-through"), $"seed {seed}: {q.Concept}: {t} follows: {q.Feedback}"); }
                var b = new Bench("exam-calculus-rectangle-under-curve", seed); var area = b.Q("The area of a rectangle under a graph"); string half = area.Slips.First(o => o.Code == "half-of-the-width").Typed(); var own = Expr.Read(half); double best = 0; for (double x = 0; x < 6; x += 0.0005) best = Math.Max(best, own.At(_ => x)); Twice(area, half); Follows(b.Q("The largest rectangle under a parabola"), Exact.Fixed(best, 2));
                var square = b.Q("The square of a distance in terms of x"); Twice(square, "x^2 - 6x + 25"); Follows(b.Q("The shortest distance from a point to a graph"), "4");
            }
        });
        yield return ("exam-calculus-filling-dam: the answers agree with a dam that is filled and emptied in small steps", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-filling-dam", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var given = Expr.Read(Notation.Split(e.Problem[1]).First(o => o.StartsWith("D(t) =")).Split('=')[1]); double D(double t) => given.At(_ => t); double end = NumbersList(Notation.Split(e.Problem[1]).First(o => o.StartsWith("0 <=")))[1]; { var depth = Expr.Read(Notation.Split(e.Problem[1])[1].Split('=')[1]); var der = Expr.Read(b.Q("Derivative of a cubic").Reply.Model.Split('=')[1]); for (int i = 0; i <= 6; i++) Close(der.At(_ => i), (depth.At(_ => i + 1e-5) - depth.At(_ => i - 1e-5)) / 2e-5, 1e-4, $"seed {seed}: D'(t)"); }
                double Right(string of) => Expr.Read(b.Q(of).Reply.Model).Value; double[] When(string of) => Notation.Split(b.Q(of).Ask).Where(o => o.StartsWith("t =") || o.StartsWith("h =")).Select(o => NumbersList(o)[0]).ToArray();
                var span = When("An average rate of change"); double u = span[0], v = span[1], x = When("The rate of change at one moment")[0]; Is(v > u && v <= end && x > 0 && x < end, at + "times inside the weeks"); Close(Right("An average rate of change") * (v - u), D(v) - D(u), 1e-9, at + "average"); Close(Right("The rate of change at one moment"), (D(x + 1e-4) - D(x - 1e-4)) / 2e-4, 1e-6, at + "rate");
                // Go through the weeks in small steps: where is the level lowest, in which step does it fall most, and in which steps does it fall less than in the step before?
                const int n = 4000; double w = end / n, low = 99, lowAt = 0, most = 0, mostAt = 0, first = 99, last = 0, high = 0; for (int i = 0; i <= n; i++) { double t = i * w; high = Math.Max(high, D(t)); if (D(t) < low) { low = D(t); lowAt = t; } double fall = D(t) - D(t + w), before = D(t - w) - D(t); if (i < n && fall > most) { most = fall; mostAt = t + w / 2; } if (i > 0 && i < n && fall > 0 && fall < before) { first = Math.Min(first, t); last = Math.Max(last, t); } }
                Close(Right("When something is at its lowest"), lowAt, 0.01, at + "lowest"); Close(Right("When something falls fastest"), mostAt, 0.01, at + "fastest"); var slow = NumberLine.Read(b.Q("When something falls more and more slowly").Reply.Model).Pieces.Single(); Close(slow.Low, first, 0.01, at + "slower from"); Close(slow.High, last, 0.01, at + "slower to");
                // The dam: sum thin layers of water, each as long as the floor allows at that height.
                double width = NumbersList(e.Problem[2])[0], full = NumbersList(e.Problem[3])[0], reach = NumbersList(e.Problem[3])[1]; Is(low > 1 && high < full, at + "never dry, and never over the wall"); double Fill(double h) { double sum = 0; const int m = 2000; for (int i = 0; i < m; i++) sum += h / m * width * reach * ((i + 0.5) * h / m / full); return sum; }
                var own = Expr.Read(b.Q("The volume of a wedge in terms of its depth").Reply.Model.Split('=')[1]); foreach (double h in new[] { 0.7, 2.6, full }) Close(own.At(_ => h) / Fill(h), 1, 1e-6, at + "volume"); double deep = When("The rate of change of a volume")[0]; Close(Right("The rate of change of a volume"), (Fill(deep + 0.01) - Fill(deep - 0.01)) / 0.02, 0.01, at + "rate of the volume");
                double found = Right("The depth when a rate is given"), rate = NumbersList(b.Q("The depth when a rate is given").Ask)[0]; Close((Fill(found + 0.01) - Fill(found - 0.01)) / 0.02, rate, 0.01, at + "the depth for this rate"); Is(found > 1 && found < full && found != deep, at + "a depth inside the dam");
                Is(b.AnswerAll() == 21, at + "21 marks"); seen.Add(string.Join(" ", e.Problem));
            }
            Is(seen.Count > 150, $"only {seen.Count} different problems");
        });
        yield return ("exam-calculus-filling-dam: the scene hides its numbers until they are calculated, and the water agrees with the graph", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-calculus-filling-dam", seed); string at = $"seed {seed}: "; var qs = b.E.Questions; string[] names = { "Rate", "Volume", "Surface" }; foreach (var q in qs) { q.Show(); b.Wait(0.05); Is(names.All(n => b.Read(n) == "?" || b.Read(n) == "–") && b.E.Scene.Planes.All(o => !o.Numbers), at + "nothing to read off for " + q.Concept); if (q.Unit == "weeks") Is(b.Read("Time") == "?", at + "the time is hidden"); }
                b.AnswerAll(); double Of(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Now(string n) => NumbersList(b.Read(n))[0]; void Prove(string c) { b.Q(c).Prove(); b.Wait(0.05); }
                var plane = b.E.Scene.Planes[0]; double Level() => plane.Of(new V3(0, b.E.Scene.Shapes.First(s => s.Colour == "7CC4F2" || s.Colour == "F59E0B").Points[1], 0)).y;
                Prove("The rate of change at one moment"); Close(Now("Rate"), Of("The rate of change at one moment"), 0.0006, at + "rate"); Close(Level(), Now("Depth"), 0.006, at + "the water stands at the height of the graph"); Prove("When something is at its lowest"); Close(Now("Time"), Of("When something is at its lowest"), 1e-9, at + "lowest"); Close(Now("Rate"), 0, 1e-9, at + "level"); Prove("When something falls fastest"); Close(Now("Time"), Of("When something falls fastest"), 1e-9, at + "fastest");
                Prove("The rate of change of a volume"); Close(Now("Surface"), Of("The rate of change of a volume"), 0.51, at + "surface"); Prove("The depth when a rate is given"); Close(Now("Depth"), Of("The depth when a rate is given"), 0.001, at + "depth"); Close(Now("Surface"), NumbersList(b.Q("The depth when a rate is given").Ask)[0], 0.51, at + "the given rate"); Close(Level(), Now("Depth"), 0.006, at + "the water has this depth");
                b.Pick("mode", "The depth in time"); b.Press("play"); b.Wait(9); Close(Now("Time"), b.E.Controls.OfType<LabSlider>().First(c => c.Id == "t").Max, 1e-9, at + "the weeks end");
            }
        });
        yield return ("exam-calculus-filling-dam: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed && q.Got == 0, $"seed {seed}: {q.Concept} is closed, with no marks: {t} got {q.Got}"); } void Follows(Question q, string t) { q.Type(t); Is(q.Got == q.Marks && q.Codes.Contains("follow-through"), $"seed {seed}: {q.Concept}: {t} follows: {q.Feedback}"); }
                var b = new Bench("exam-calculus-filling-dam", seed); var low = b.Q("When something is at its lowest"); string end = low.Slips.First(o => o.Code == "end-for-lowest").Typed(); Twice(low, end); Follows(b.Q("When something falls more and more slowly"), $"{b.Q("When something falls fastest").Reply.Model} < t < {end}");
                var volume = b.Q("The volume of a wedge in terms of its depth"); string twice = volume.Slips.First(o => o.Code == "half-forgotten").Typed(); double c = Expr.Read(twice).At(_ => 1), rate = NumbersList(b.Q("The depth when a rate is given").Ask)[0], deep = NumbersList(Notation.Split(b.Q("The rate of change of a volume").Ask).First(o => o.StartsWith("h =")))[0]; Twice(volume, twice); Follows(b.Q("The rate of change of a volume"), Exact.Num(2 * c * deep)); Follows(b.Q("The depth when a rate is given"), Exact.Num(rate / (2 * c)));
            }
        });
        yield return ("exam-calculus-cone-and-sphere: the answers agree with a search through all mountains and money boxes, cut into slices", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-calculus-cone-and-sphere", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double ball = NumbersList(e.Problem[1]).First(n => n > 2), space = NumbersList(Notation.Split(e.Problem[2]).First(t => t.EndsWith("pi")))[0] * Math.PI;
                double Value(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value; Expr End(string line) => Expr.Read(Notation.Split(line).Last(t => t.Contains("=")).Split('=').Last());
                // A solid as many thin discs. The mountain gets thinner in a straight line from the circle where the glass cuts the ground.
                double Discs(Func<double, double> r2, double low, double high) { const int n = 400; double d = (high - low) / n, sum = 0; for (int i = 0; i < n; i++) sum += Math.PI * r2(low + (i + 0.5) * d) * d; return sum; }
                double Glass(double y) => ball * ball - y * y; double Hill(double x) { double floor = ball - x, wide = Glass(floor); return Discs(y => wide * Math.Pow((ball - y) / x, 2), floor, ball); }
                double whole = Discs(Glass, -ball, ball); Close(Value("The volume of a sphere"), whole, 1e-4 * whole, at + "the ball");
                double top = 0, best = 0; for (double x = ball; x < 2 * ball; x += 0.02) { double v = Hill(x); if (v > top) { top = v; best = x; } } Close(Value("The value of x for the largest volume"), best, 0.03, at + "the largest mountain"); Close(Value("The part of a sphere that the largest cone fills"), top / whole, 1e-3, at + "the part");
                var cone = b.Q("The volume of a cone in a sphere").Steps; foreach (double x in new[] { 1.1 * ball, best, 1.8 * ball }) { double v = Hill(x), r2 = Glass(ball - x); Close(End(cone.Lines[1]).At(_ => x), r2, 1e-6, at + "r squared"); foreach (int i in new[] { 2, 3 }) Close(End(cone.Lines[i]).At(_ => x), v, 1e-4 * v, at + "V, line " + i); Is(Math.Abs(x * x + r2 - ball * ball) > 1 && Math.Abs(End(cone.Extra[1]).At(_ => x) - v) > 1, at + "the extra lines are wrong"); }
                // The money box: the height comes from the space that is left under half a ball. The top is measured as thin bands.
                double Under(double x) => (space - Discs(y => x * x - y * y, 0, x)) / (Math.PI * x * x); double Bands(double x) { double sum = 0; for (int i = 0; i < 400; i++) { double a = Math.PI / 2 * (i + 0.5) / 400; sum += 2 * Math.PI * x * Math.Cos(a) * x * Math.PI / 800; } return sum; } double Paint(double x) => Math.PI * x * x + 2 * Math.PI * x * Under(x) + Bands(x);
                double low = 1e9, width = 0; for (double x = 2; x < 12; x += 0.01) if (Under(x) > 0 && Paint(x) < low) { low = Paint(x); width = x; } Close(Value("The value of x for the smallest surface"), width, 0.02, at + "the best money box"); Close(Under(width), width, 0.05, at + "it is as high as its radius");
                var skin = b.Q("The surface of a shape made of two shapes").Steps; var half = Expr.Read(b.Q("The area of half a sphere").Reply.Model); foreach (double x in new[] { 0.7 * width, width, 1.2 * width }) { double s = Paint(x); Close(half.At(_ => x), Bands(x), 1e-3, at + "the top"); Close(End(skin.Lines[1]).At(_ => x), Under(x), 1e-3, at + "h"); foreach (int i in new[] { 2, 3 }) Close(End(skin.Lines[i]).At(_ => x), s, 1e-4 * s, at + "S, line " + i); Is(Math.Abs(End(skin.Extra[1]).At(_ => x) - s) > 1, at + "the extra line is wrong"); }
                Is(b.AnswerAll() == 20, at + "20 marks"); seen.Add($"{ball} {space:0}");
            }
            Is(seen.Count > 150, $"only {seen.Count} different problems");
        });
        yield return ("exam-calculus-cone-and-sphere: the gifts in the scene touch the glass and have the area and the volume of the readings", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-calculus-cone-and-sphere", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double ball = NumbersList(e.Problem[1]).First(n => n > 2); var x = e.Controls.OfType<LabSlider>().First(c => c.Id == "x"); var w = e.Controls.OfType<LabSlider>().First(c => c.Id == "w");
                Shape Of(string colour) => e.Scene.Shapes.First(s => s.Colour == colour && s.Points.Length > 0); V3[] At(Shape s) => Enumerable.Range(0, s.Points.Length / 3).Select(i => new V3(s.Points[i * 3], s.Points[i * 3 + 1], s.Points[i * 3 + 2]) + s.At).ToArray();
                double Area(string colour) { var s = Of(colour); var p = At(s); double sum = 0; for (int i = 0; i < s.Triangles.Length; i += 3) sum += V3.Cross(p[s.Triangles[i + 1]] - p[s.Triangles[i]], p[s.Triangles[i + 2]] - p[s.Triangles[i]]).Length / 2; return sum; }
                foreach (double v in new[] { x.Min, 1.4 * ball, x.Max }) { b.Set("x", v); b.Wait(0.1); var glass = Of("BFE3F5"); foreach (var p in new[] { At(Of("F8FAFC")).OrderBy(p => p.Y).Last(), At(Of("4E8F4A")).OrderBy(p => p.X).Last() }) Close((p - glass.At).Length, 1.5, 1e-6, $"{at}the mountain of {v} touches the glass"); }
                Is(b.Read("Volume of the mountain") == "?" && b.Read("Area to paint") == "–" && !e.Controls.First(c => c.Id == "view").Visible(), at + "the volume waits"); b.Pick("job", "The money box"); b.Wait(0.1); Is(b.Read("Area to paint") == "?", at + "the area waits"); b.AnswerAll();
                foreach (double v in new[] { w.Min, w.Max }) foreach (int turn in new[] { 0, 1 })
                {
                    b.Set("w", v); b.Press("open"); b.Wait(turn == 0 ? 2.5 : 0.3); double scale = Math.Pow(At(Of("8C5A3C")).Max(p => p.X) / w.Value, 2), painted = (Area("D08A5B") + Area("E3B04B") + Area("8C5A3C")) / scale; Close(painted, NumbersList(b.Read("Area to paint"))[0], 0.01 * painted, $"{at}area at {v}"); if (turn == 1) { b.Press("open"); b.Wait(2.5); b.Press("open"); b.Wait(2.5); }
                }
                double Reading(string concept, string name) { b.Q(concept).Prove(); b.Wait(0.2); return NumbersList(b.Read(name))[0]; } double most = Reading("The value of x for the largest volume", "Volume of the mountain"), least = Reading("The value of x for the smallest surface", "Area to paint");
                foreach (double v in new[] { 1.2 * ball, 1.45 * ball }) { b.Pick("job", "The glass ball"); b.Set("x", v); b.Wait(0.1); Is(NumbersList(b.Read("Volume of the mountain"))[0] < most, at + "other mountains are smaller"); } foreach (double v in new[] { w.Min, w.Max }) { b.Pick("job", "The money box"); b.Set("w", v); b.Wait(0.1); Is(NumbersList(b.Read("Area to paint"))[0] > least, at + "other boxes need more paint"); }
            }
        });
        yield return ("exam-calculus-cone-and-sphere: the part of the ball follows from a wrong height", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-calculus-cone-and-sphere", seed); double ball = NumbersList(((ExamProblem)b.E).Problem[1]).First(n => n > 2); var one = b.Q("The value of x for the largest volume"); var two = b.Q("The part of a sphere that the largest cone fills"); string wrong = Exact.Num(1.5 * ball); for (int i = 0; i < 2 && !one.Closed; i++) one.Type(wrong); Is(one.Closed && one.Got == 0, $"seed {seed}: {wrong} is wrong");
                two.Type("9/32"); Is(two.Got == two.Marks && two.Codes.Contains("follow-through"), $"seed {seed}: 1.1.5 follows: {two.Feedback}");      // r^2 = 3/4 R^2, so V = 3/8 pi R^3
            }
        });
    }
}
