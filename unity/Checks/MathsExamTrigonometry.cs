// Tests of the Mathematics exam problems of the topic Trigonometry. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>All the angles between two limits, in degrees, where a function of the angle is 0. The function changes its sign there.</summary>
    static List<double> AnglesWhere(Func<double, double> f, double from, double to)
    {
        var all = new List<double>();
        for (double t = from + 0.25; t < to - 0.5; t += 0.5) { double a = t, b = t + 0.5; if (f(a) * f(b) > 0) continue; for (int i = 0; i < 50; i++) { double m = (a + b) / 2; if (f(a) * f(m) <= 0) b = m; else a = m; } all.Add((a + b) / 2); }
        return all;
    }

    public static IEnumerable<(string, Action)> MathsExamTrigonometry()
    {
        yield return ("exam-trig-terminal-arm: the answers agree with angles measured with a calculator", () =>
        {
            const double rad = Math.PI / 180; double Read(string s) => Expr.Read(s).Value; var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-terminal-arm", seed); var e = (ExamProblem)b.E; Question Q(string c) => b.Q(c); string at = $"seed {seed}: ";
                // The angles come from the words of the problem.
                var (x, y) = NumbersIn(Notation.Split(e.Problem[1])[1]); double theta = Math.Atan2(y, x) / rad; if (theta < 0) theta += 360; Is(theta > 90, at + "P is not in the first quadrant");
                var words = Notation.Split(e.Problem[2]); var left = Expr.Read(words[5].Split('=')[0]); var limits = Regex.Matches(words[7], @"\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray();
                var betas = AnglesWhere(t => left.At(_ => t), limits[0], limits[1]); Is(betas.Count == 1, $"{at}{betas.Count} angles fit beta"); double beta = betas[0];
                double Of(string text) => Expr.Read(text).At(n => n == "θ" ? theta : beta);
                double r = Read(Q("Length of the arm").Reply.Model); Close(r * Math.Cos(theta * rad), x, 1e-9, at + "OP and x"); Close(r * Math.Sin(theta * rad), y, 1e-9, at + "OP and y");
                Close(Read(Q("tan from a point").Reply.Model), Math.Tan(theta * rad), 1e-9, at + "tan");
                foreach (var c in new[] { "Reduce, and then use the point", "Double angle from a point", "Compound angle with two arms" }) { var q = Q(c); string asked = Notation.Split(q.Ask)[1]; kinds.Add(asked); Close(Read(q.Reply.Model), Of(asked), 1e-7, at + asked); }
                Close(Read(Q("One ratio from another").Reply.Model), Math.Tan(beta * rad), 1e-6, at + "tan beta");
                // Turn the crane in the scene to Q, and read where the hook hangs.
                var stop = Q("Where the arm stops"); double phi = double.Parse(Regex.Match(stop.Ask, @"turns (\d+)°").Groups[1].Value); var crane = e.Scene.Props.First(p => p.Model.Name == "TrigonometryCrane"); var plane = e.Scene.Planes[0];
                (double x, double y) Hook() => plane.Of(new V3(4.6, 0, 0).Turned(crane["Jib"].Turn)); b.Wait(0.1); var (hx, hy) = Hook(); Close(hx, x, 1e-6, at + "the hook is above P"); Close(hy, y, 1e-6, at + "the hook is above P");
                if (seed > 60) { Close(Read(stop.Reply.Model), stop.Ask.Contains("the `x`-coordinate") ? r * Math.Cos((theta + phi) * rad) : r * Math.Sin((theta + phi) * rad), 1e-9, at + "Q"); continue; }
                b.Set("turn", phi).Wait(4); (hx, hy) = Hook(); Close(Read(stop.Reply.Model), stop.Ask.Contains("the `x`-coordinate") ? hx : hy, 1e-6, at + "the hook is above Q");
                var bricks = plane.Of(e.Scene.Props.First(p => p.Model.Name == "TrigonometryBricks").At); double away = Math.Atan2(bricks.y, bricks.x) / rad; Close((away + 360) % 360, beta, 1e-3, at + "the bricks lie on the arm of beta");
            }
            Is(kinds.Count == 9, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-terminal-arm: other forms are right, and a wrong OP still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-terminal-arm", seed); var op = b.Q("Length of the arm"); var next = b.Q("Reduce, and then use the point"); var two = b.Q("Double angle from a point"); var gap = b.Q("Compound angle with two arms"); string at = $"seed {seed}: ";
                string n = Regex.Match(op.Reply.Model, @"\d+").Value; double value = Expr.Read(next.Reply.Model).Value; long side = (long)Math.Round(value * Math.Sqrt(int.Parse(n)));
                Is(next.Reply.Judge($"{side}√{n}/{n}").Is == Judged.Right, at + "a rational bottom is right"); Is(next.Reply.Judge(Quest.Text.Num(value, 3)).Is == Judged.Wrong, at + "a rounded value is wrong");
                op.Type("OP = 12"); op.Type("12"); Is(op.Closed && op.Got == 0, at + "OP is wrong"); double was = Expr.Read(two.Reply.Model).Value;
                next.Type($"{side}/12"); Is(next.Got == 2 && next.Codes[0] == "follow-through", at + "follows from r = 12");
                gap.Type(gap.Reply.Model.Replace($"sqrt({n})", "*12").Replace("/*", "/")); Is(gap.Got == 4 && gap.Codes[0] == "follow-through", $"{at}{gap.Typed} follows from r = 12");
            }
        });
        yield return ("exam-trig-reduction: the answers agree with a calculator and with the blades", () =>
        {
            const double rad = Math.PI / 180; var kinds = new HashSet<string>(); string[] inP = { "Reduction in terms of a letter", "Co-function and the missing side", "Double angle in terms of a letter", "Compound angle with a special angle", "Half of the angle" };
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-reduction", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var given = Notation.Split(e.Problem[2])[1].Split('='); double p = Expr.Read(given[0]).Value, a = NumbersList(given[0])[0]; Is(p > 0 && p < 1 && given[1].Trim() == "p", at + "p");
                foreach (var c in inP)
                {
                    var q = b.Q(c); string asked = Notation.Split(q.Ask)[1]; Close(Expr.Read(q.Reply.Model).At(n => n == "p" ? p : double.NaN), Expr.Read(asked).Value, 1e-9, at + asked + " = " + q.Reply.Model); kinds.Add(c + Regex.Replace(asked, @"\d+", ""));
                    foreach (var s in q.Slips) Is(Math.Abs(Expr.Read(s.Typed()).At(_ => p) - Expr.Read(asked).Value) > 1e-3, at + s.Code + " is not a wrong answer here");
                }
                // The expression with x has the same value for every x.
                var last = b.Q("Reductions and special angles in one expression"); var whole = Expr.Read(Notation.Split(last.Ask)[3]); double value = Expr.Read(last.Reply.Model).Value; foreach (double x in new[] { 17.0, 100, 203, 311, -50 }) Close(whole.At(_ => x), value, 1e-9, at + last.Ask);
                Is(!Regex.IsMatch(last.Reply.Model, @"/.*√|/sqrt"), at + "a root below the line");
                // The tips of the blades in the scene.
                var turbine = e.Scene.Props.First(t => t.Model.Name == "TrigonometryTurbine"); var plane = e.Scene.Planes[0]; b.Wait(0.1);
                (double x, double y) Tip(int k) => plane.Of(plane.Origin + new V3(3 * Math.Cos(k * 120 * rad), 3 * Math.Sin(k * 120 * rad), 0).Turned(turbine["Rotor"].Turn));
                Close(given[0].Contains("sin") ? Tip(0).y : Tip(0).x, p, 1e-9, at + "the tip of A"); var other = b.Q("Compound angle with a special angle"); var tip = Tip(other.Ask.Contains("OB") ? 1 : 2); Close(other.Ask.Contains("`y`") ? tip.y : tip.x, Expr.Read(other.Reply.Model).At(_ => p), 1e-9, at + "the tip of the other blade");
            }
            Is(kinds.Count >= 4 + 4 + 2 + 2, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-reduction: other forms of the answers are right", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-trig-reduction", seed); string given = Notation.Split(((ExamProblem)b.E).Problem[2])[1], at = $"seed {seed}: "; bool sin = given.StartsWith("sin");
                var two = b.Q("Double angle in terms of a letter").Reply; if (!two.Model.Contains("sqrt")) Is(two.Judge(sin ? "(1 - p²) - p²" : "p² - (1 - p²)").Is == Judged.Right, at + "cos² − sin²"); else Is(two.Judge("2√(1 − p²)·p").Is == Judged.Right, at + "2sin·cos");
                var half = b.Q("Half of the angle").Reply; bool cos = half.Model.Contains("+"); Is(half.Judge(cos ? "√(1/2 + p/2)" : "√(1/2 − p/2)").Is == Judged.Right && half.Judge(cos ? "-√((p+1)/2)" : "-√((1-p)/2)").Is == Judged.Wrong, at + "half");
                var q = b.Q("Compound angle with a special angle"); string m = q.Reply.Model, first = m.Contains("(-p") ? "p" : "√(1-p²)", second = first == "p" ? "√(1-p²)" : "p"; string sign = Regex.IsMatch(m, @" \+ sqrt\(3\)") ? "+" : "−"; Is(q.Reply.Judge($"{first}·(−1/2) {sign} {second}·√3/2").Is == Judged.Right, at + m);
            }
        });
        yield return ("exam-trig-exact-values: the answers agree with a calculator, and with the ladder in the scene", () =>
        {
            const double rad = Math.PI / 180; var kinds = new HashSet<string>(); var random = new Random(5);
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-exact-values", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Is(e.Questions.Sum(x => x.Marks) == 20 && e.Questions.Where(x => x.Level == 1).Sum(x => x.Marks) == 5, at + "marks");
                // The two proofs, with a triangle of any size: the right option is equal, and the wrong ones are not.
                double r = 2 + random.NextDouble(), th = 20 + 20 * random.NextDouble(); double At(string t, double angle) => Expr.Read(t.Trim('`')).At(n => n == "r" ? r : n == "x" ? r * Math.Cos(angle * rad) : n == "y" ? r * Math.Sin(angle * rad) : angle);
                void Same(Gap g, string of) { for (int k = 0; k < 3; k++) Is((Math.Abs(At(g.Options[k], th) - At(of, th)) < 1e-9) == (k == g.Right), at + g.Options[k] + " for " + of); }
                var one = b.Q("Where tan = sin/cos comes from").Gaps.All; Same(one[0], "sin theta"); Same(one[1], "cos theta"); Same(one[2], "tan theta"); var two = b.Q("Where sin² + cos² = 1 comes from").Gaps.All; Same(two[0], "1"); Is(two[1].Options[two[1].Right] == "Pythagoras", at + "reason");
                // The letter k, from the words of the question.
                var co = b.Q("Co-function in terms of a letter"); var words = Notation.Split(co.Ask); double k0 = Expr.Read(words[1].Split('=')[0]).Value; Close(Expr.Read(co.Reply.Model).At(_ => k0), Expr.Read(words[3]).Value, 1e-9, at + co.Ask);
                var square = b.Q("Square of a ratio from a double angle"); string asked = Notation.Split(square.Ask)[1]; Close(Expr.Read(square.Reply.Model).At(_ => k0), Expr.Read(asked).Value, 1e-9, at + asked); kinds.Add("square " + asked.Substring(0, 4));
                foreach (var s in co.Slips.Concat(square.Slips)) Is(Math.Abs(Expr.Read(s.Typed()).At(_ => k0) - (co.Slips.Contains(s) ? k0 : Expr.Read(asked).Value)) > 1e-3, at + s.Code);
                var ratio = b.Q("A value from two double angles"); string text = Notation.Split(ratio.Ask)[1]; double value = Expr.Read(ratio.Reply.Model).Value; Close(value, Expr.Read(text).Value, 1e-9, at + text); foreach (var s in ratio.Slips) Is(ratio.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code); kinds.Add("ratio " + System.Text.RegularExpressions.Regex.Replace(text, @"\d+°", ""));
                // The half angle, for several values of beta.
                var half = b.Q("Half angles with 45°"); words = Notation.Split(half.Ask); var given = Expr.Read(words[1].Split('=')[0]); var whole = Expr.Read(words[5]); foreach (double beta in new[] { 11.0, 36, 52, 83 }) { double p = given.At(_ => beta); Close(Expr.Read(half.Reply.Model).At(_ => p), whole.At(_ => beta), 1e-9, at + words[5]); foreach (var s in half.Slips) Is(Math.Abs(Expr.Read(s.Typed()).At(_ => p) - whole.At(_ => beta)) > 1e-3, at + s.Code); }
                kinds.Add("half " + words[5].Substring(1));
                // The product, one factor after another.
                var product = b.Q("A long product of tan"); var n = Regex.Matches(Notation.Split(product.Ask)[1], @"\d+").Cast<Match>().Select(m => int.Parse(m.Value)).ToArray(); Is(n.Length == 4 && n[2] - n[1] == n[1] - n[0] && (n[3] - n[0]) % (n[1] - n[0]) == 0 && n[3] > n[2] && product.Ask.Contains($"steps of {n[1] - n[0]}°"), at + product.Ask);
                double all = 1; int count = 0; for (int t = n[0]; t <= n[3]; t += n[1] - n[0]) { all *= Math.Tan(t * rad); count++; } Close(Expr.Read(product.Reply.Model).Value, all, 1e-9, at + product.Ask); kinds.Add("product " + n[0] + n[1]);
                if (seed > 14) continue;
                // The scene: the top of the ladder, and the same height and reach in the other order.
                var plane = e.Scene.Planes[0]; var engine = e.Scene.Props.First(x => x.Model.Name == "TrigonometryFireEngine"); (double x, double y) Top() => plane.Of(plane.Origin + new V3(4.4, 0, 0).Turned(engine["Ladder"].Turn));
                b.Set("raise", 71).Wait(4); var (tx, ty) = Top(); Close(tx, Math.Cos(71 * rad), 1e-6, at + "reach"); Close(ty, Math.Sin(71 * rad), 1e-6, at + "height");
                co.Show(); b.Wait(4); (tx, ty) = Top(); Close(ty, k0, 1e-6, at + "k is the height of the ladder");
                product.Prove(); b.Wait(4); bool Line(Shape q) { var far = Enumerable.Range(0, q.Points.Length / 3).Select(i => Math.Sqrt(Math.Pow(q.Points[3 * i], 2) + Math.Pow(q.Points[3 * i + 1] - 2, 2))).ToArray(); return far.Length > 1 && far.Min() < 0.1 && Math.Abs(far.Max() - 4.4) < 0.1; } int lines = e.Scene.Shapes.Count(q => q.Visible && Line(q)); Is(lines == count, $"{at}{lines} lines for {count} factors");
                foreach (var q in e.Questions) { q.Show(); b.Wait(3); Apart(b, at + q.Number + " show"); q.Prove(); b.Wait(3); Apart(b, at + q.Number + " prove"); }
            }
            Is(kinds.Count > 40, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-exact-values: other forms are right, and an own wrong ratio still earns the square", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-trig-exact-values", seed); string at = $"seed {seed}: "; var co = b.Q("Co-function in terms of a letter"); var square = b.Q("Square of a ratio from a double angle"); var m = Regex.Match(Notation.Split(square.Ask)[1], @"^(\d+)(sin|cos)"); int h = int.Parse(m.Groups[1].Value) / 2; string s = m.Groups[2].Value == "sin" ? "−" : "+";
                Is(square.Reply.Judge($"{h} {s} {h}k").Is == Judged.Right, at + "without brackets"); var half = b.Q("Half angles with 45°").Reply; string open = half.Model.Contains("(") ? Regex.Replace(half.Model, @"^(\d+)\(1 ([-+]) p\)$", "$1 $2 $1p") : half.Model.Replace("p", "·p"); Is(half.Judge(open).Is == Judged.Right, at + open);
                var product = b.Q("A long product of tan").Reply; Is(product.Judge(product.Model.EndsWith("/3") ? "1/√3" : "3/√3").Is == Judged.Right && product.Judge(product.Model.EndsWith("/3") ? "0,577" : "1,73").Is == Judged.Wrong, at + "product");
                co.Type("-k"); co.Type("-k"); Is(co.Closed && co.Got == 0, at + "a wrong sign"); square.Type($"{h}(1 {(s == "+" ? "−" : "+")} k)"); Is(square.Got == 3 && square.Codes[0] == "follow-through", $"{at}{square.Typed} follows from -k");
            }
        });
        yield return ("exam-trig-prove-identity: every line is equal, and the undefined angles are where the formula divides by 0", () =>
        {
            const double rad = Math.PI / 180; var kinds = new HashSet<string>(); var some = new[] { 17.0, 52, 111, 163, 201, 256, 287, 349 };
            bool Equal(Expr f, Expr g) => some.All(t => Math.Abs(f.At(_ => t) - g.At(_ => t)) < 1e-8 * Math.Max(1, Math.Abs(g.At(_ => t))));
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-prove-identity", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: ", formula = Notation.Split(e.Problem[3])[1]; var left = Expr.Read(formula); kinds.Add(formula);
                Is(Equal(left, Expr.Read("tan x")), at + formula + " is not tan x");
                // The proof with gaps: a right option is true, and a wrong one is not.
                var gaps = b.Q("Prove an identity with double angles").Gaps; string[] start = { "sin 2x", "cos 2x", formula, formula };
                for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) Is(Equal(Expr.Read(gaps.All[i].Options[k].Trim('`')), Expr.Read(start[i])) == (k == gaps.All[i].Right), at + gaps.All[i].Options[k]);
                // The angles where the formula itself has no value, or where it stands alone.
                var q = b.Q("Where an identity is undefined"); var ends = Regex.Match(q.Ask, @"\[(-?\d+)° ; (-?\d+)°\]"); int low = int.Parse(ends.Groups[1].Value), high = int.Parse(ends.Groups[2].Value);
                string under = formula.Substring(formula.IndexOf(")/(") + 3).TrimEnd(')'); var bottom = Expr.Read(under); var holes = Enumerable.Range(low, high - low + 1).Where(t => Math.Abs(bottom.At(_ => t)) < 1e-9).ToArray();
                double Below(double t) => bottom.At(_ => t); int turns = 0; for (double t = low + 0.25; t < high - 0.5; t += 0.5) if (Below(t) * Below(t + 0.5) < 0) turns++; Is(turns == holes.Length && holes.Length == 4, $"{at}{turns} zeros");
                Is(Regex.Matches(q.Reply.Model, @"-?\d+").Cast<Match>().Select(x => int.Parse(x.Value)).SequenceEqual(holes), at + q.Reply.Model);
                // The equation, with a search through the interval.
                var solve = b.Q("Use an identity to solve, and test the values"); var sides = Notation.Split(solve.Ask)[5].Split('='); double value = Expr.Read(sides[1]).Value;
                var found = Enumerable.Range(low, high - low + 1).Where(t => !holes.Contains(t) && Math.Abs(left.At(_ => t) - value) < 1e-9).ToArray(); Is(found.Length == 1 && solve.Reply.Model == $"x = {found[0]}°", at + solve.Reply.Model);
                // The proof in lines.
                var steps = b.Q("Prove an identity with a fraction"); Expr Side(string line) { var parts = line.Trim('`').Split('='); return Expr.Read(parts[1]); } var first = Expr.Read(Notation.Split(steps.Ask)[7].Split('=')[0]);
                foreach (var line in steps.Steps.Lines) Is(Equal(Side(line), first), at + line); foreach (var line in steps.Steps.Extra) Is(!Equal(Side(line), first), at + line + " is not wrong");
                // The ratio, from the angle that a search finds, and the places in the scene.
                var ratio = b.Q("Use an identity to find a ratio"); double sum = Expr.Read(Notation.Split(ratio.Ask)[3].Split('=')[1]).Value; var angles = AnglesWhere(t => first.At(_ => t) - sum, 0, 90); Is(angles.Count == 1, at + "one angle");
                Close(Expr.Read(ratio.Reply.Model).Value, Math.Cos(angles[0] * rad), 1e-7, at + "cos x"); foreach (var s in ratio.Slips) Is(ratio.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code);
                if (seed > 40) continue;
                b.Set("turn", found[0]).Wait(3); var beam = e.Scene.Props.First(x => x.Model.Name == "TrigonometryLighthouse")["Lamp"].Turn.Y; Close(Math.Tan(-beam * rad), value, 1e-6, at + "the lamp points at the ring");
            }
            Is(kinds.Count == 10, $"{kinds.Count} formulas");
        });
        yield return ("exam-trig-prove-identity: other forms are right, and an undefined angle is not a solution", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-prove-identity", seed); string at = $"seed {seed}: "; var q = b.Q("Where an identity is undefined"); var solve = b.Q("Use an identity to solve, and test the values"); var n = Regex.Matches(q.Reply.Model, @"-?\d+").Cast<Match>().Select(x => x.Value).Reverse().ToArray();
                Is(q.Reply.Judge(string.Join("; ", n)).Is == Judged.Right, at + "another order"); q.Type(q.Slips[0].Typed()); Is(!q.Closed && q.Codes[0] == "only-tan", at + "only tan"); q.Type(q.Reply.Model); Is(q.Got == 2, at + "a second try");
                foreach (var s in solve.Slips) { var v = solve.Reply.Judge(s.Typed()); Is(v.Is == Judged.Wrong, at + s.Code); } solve.Type(solve.Slips[0].Typed()); Is(solve.Codes[0] == "undefined-kept", at + "both angles");
            }
        });
        yield return ("exam-trig-general-solution: a search finds the same angles, and the lamps in the scene agree", () =>
        {
            var kinds = new HashSet<string>(); string[] concepts = { "General solution of a quadratic equation", "General solution with a co-function", "General solution with a common factor" };
            // All the angles of a general solution between two limits, from its text.
            List<double> All(string model, double from, double to)
            {
                var all = new List<double>(); foreach (var part in model.Split(new[] { " or " }, StringSplitOptions.None)) { var n = Regex.Matches(part, @"-?\d+(,\d+)?").Cast<Match>().Select(m => double.Parse(m.Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray(); for (int k = -9; k <= 9; k++) { double v = n[0] + k * n[1]; if (v >= from && v <= to) all.Add(v); } }
                return all.OrderBy(v => v).ToList();
            }
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-general-solution", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var designs = new List<(Expr a, Expr b, List<double> all)>();
                foreach (var c in concepts)
                {
                    var q = b.Q(c); var parts = Notation.Split(q.Ask); string equation = parts[c.Contains("quadratic") ? 1 : 5]; var sides = equation.Split('='); var left = Expr.Read(sides[0]); var right = Expr.Read(sides[1]); kinds.Add(c + Regex.Replace(equation, @"\d+°", ""));
                    double F(double t) => left.At(_ => t) - right.At(_ => t); var found = AnglesWhere(F, -400.13, 760.2); var said = All(q.Reply.Model, -398.503, 758.503); found = found.Where(v => v > -398.503 && v < 758.503).ToList();
                    Is(found.Count == said.Count && found.Zip(said, (u, v) => Math.Abs(u - v)).All(g => g < 0.0051), $"{at}{equation}: {q.Reply.Model}: {found.Count} and {said.Count}"); foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code + " " + s.Typed()); designs.Add((left, right, found));
                }
                // The lines of the first question: each one has the same solutions, and a wrong one has not.
                var steps = b.Q("Write the equation with one ratio").Steps; bool Fits(string line) { var p = line.Trim('`').Split('='); var u = Expr.Read(p[0]); var v = Expr.Read(p[1]); return designs[0].all.All(t => Math.Abs(u.At(_ => t) - v.At(_ => t)) < 1e-6); }
                foreach (var line in steps.Lines) Is(Fits(line), at + line); foreach (var line in steps.Extra) Is(!Fits(line), at + line + " is not wrong");
                // The interval.
                var inside = b.Q("Solutions in an interval"); var ends = Regex.Match(inside.Ask, @"\[(-?\d+)° ; (-?\d+)°\]"); double lo = double.Parse(ends.Groups[1].Value), hi = double.Parse(ends.Groups[2].Value); var want = designs[1].all.Where(v => v >= lo && v <= hi).ToArray();
                Is(want.Length == 3 && inside.Reply.Judge(string.Join("; ", want.Select(v => Math.Round(v)))).Is == Judged.Right, at + inside.Reply.Model); Is(inside.Reply.Judge(inside.Slips[0].Typed() is var few && few != "" ? few : "0").Is == Judged.Wrong, at + "only k = 0");
                if (seed > 40) continue;
                // Show doesn't put the wheels near an answer.
                foreach (var c in concepts) { b.Q(c).Show(); double now = b.E.Controls.OfType<LabSlider>().First(x => x.Id == "turn").Value; int d = Array.IndexOf(concepts, c); Is(designs[d].all.Min(v => Math.Abs(v - now)) > 6, $"{at}{c}: Show at {now}"); }
                // The lamps of the scene, at an angle where they must have the same height, and at one where they must not.
                var plane = e.Scene.Planes[0]; var red = b.E.Scene.Props.First(p => p.Model.Name == "TrigonometryBeltWheel"); var blue = b.E.Scene.Props.First(p => p.Model.Name == "TrigonometryBeltWheelSmall");
                for (int d = 0; d < 3; d++)
                {
                    b.Pick("set", $"1.{d + 1}").Set("turn", 0).Wait(5); double a0 = red["Wheel"].Turn.Z, b0 = blue["Wheel"].Turn.Z; b.Set("turn", 70).Wait(5); Close(red["Wheel"].Turn.Z - a0, 70, 1e-6, at + "the big wheel"); Close(blue["Wheel"].Turn.Z - b0, 140, 1e-6, at + "the small wheel");
                    // The height of a lamp is its distance from O times the sine of its angle.
                    double Height(Expr h) => h.At(_ => 70); double most = Enumerable.Range(0, 360).Max(t => designs[d].a.At(_ => t + 0.0)), top = Enumerable.Range(0, 360).Max(t => designs[d].b.At(_ => t + 0.0)), low = Enumerable.Range(0, 360).Min(t => designs[d].b.At(_ => t + 0.0));
                    Close(most * Math.Sin(red["Wheel"].Turn.Z * Math.PI / 180), Height(designs[d].a), 0.02, at + "the height of A"); Close((top + low) / 2 + (top - low) / 2 * Math.Sin(blue["Wheel"].Turn.Z * Math.PI / 180), Height(designs[d].b), 0.02, at + "the height of B");
                }
            }
            Is(kinds.Count == 8 + 4 + 10, $"{kinds.Count} different equations");
        });
        yield return ("exam-trig-general-solution: other forms are right, and own wrong angles still earn the interval", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-general-solution", seed); string at = $"seed {seed}: "; var q = b.Q("General solution with a co-function"); var inside = b.Q("Solutions in an interval"); var n = Regex.Matches(q.Reply.Model, @"-?\d+").Cast<Match>().Select(m => int.Parse(m.Value)).ToArray();
                Is(q.Reply.Judge($"x = {n[2] + 360}° + k·360°, k ∈ ℤ or x = {n[0] - 120}° + 120°k").Is == Judged.Right, at + "another first angle");
                var ends = Regex.Match(inside.Ask, @"\[(-?\d+)° ; (-?\d+)°\]"); int lo = int.Parse(ends.Groups[1].Value), hi = int.Parse(ends.Groups[2].Value);
                q.Type($"x = {n[0]}° + k·120°"); Is(!q.Closed && q.Codes[0] == "second-case-lost", at + "one part"); q.Type($"x = {n[0]}° + k·120°, k ∈ ℤ"); Is(q.Closed && q.Got < 5, at + "closed");
                var own = Enumerable.Range(-6, 13).Select(k => n[0] + 120 * k).Where(v => v >= lo && v <= hi).ToArray(); if (inside.Reply.Judge(string.Join("; ", own)).Is == Judged.Right) continue;
                inside.Type(string.Join("; ", own)); Is(inside.Got == 3 && inside.Codes[0] == "follow-through", at + "follows from one part");
            }
        });
        yield return ("exam-trig-double-in-terms: the answers agree with a calculator, a search and the dome", () =>
        {
            var kinds = new HashSet<string>(); var some = new[] { 7.0, 33, 71, 104, 152, 199, 247, 301, 344 };
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-double-in-terms", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var given = Notation.Split(e.Problem[2])[3].Split('='); double k = Expr.Read(given[0]).Value, a = NumbersList(given[0])[0]; Is(given[1].Trim() == "k", at + "k");
                foreach (var c in new[] { "One ratio from tan, in terms of a letter", "Double angles backwards, in terms of a letter" })
                {
                    var q = b.Q(c); string asked = Notation.Split(q.Ask)[1]; double v = Expr.Read(asked).Value; Close(Expr.Read(q.Reply.Model).At(n => n == "k" ? k : double.NaN), v, 1e-9, at + asked + " = " + q.Reply.Model); kinds.Add(c + Regex.Replace(asked, @"\d+°", ""));
                    foreach (var s in q.Slips) Is(Math.Abs(Expr.Read(s.Typed()).At(_ => k) - v) > 1e-3, at + s.Code + " is not a wrong answer here");
                    foreach (var line in q.Working()) foreach (var m in Notation.Split(line).Where((_, i) => i % 2 == 1 && _.Contains("=") && !_.StartsWith("r"))) { var all = m.Split('=').Select(p => Expr.Read(p).At(_ => k)).ToArray(); Is(all.All(p => Math.Abs(p - all[0]) < 1e-9), at + m); }
                }
                // The ratio is equal to the expression at every angle, and the root is real exactly where a search finds it.
                var one = b.Q("Simplify to one ratio"); string text = Notation.Split(one.Ask)[1]; var whole = Expr.Read(text); var ratio = Expr.Read(one.Reply.Model); kinds.Add(text); Is(text != "(sin 3x + sin x)/(cos 2x + 1)", at + "an expression of a paper");
                foreach (double x in some) Close(ratio.At(_ => x), whole.At(_ => x), 1e-9, at + text + " = " + one.Reply.Model); foreach (var s in one.Slips) { var w = Expr.Read(s.Typed()); Is(some.Any(x => Math.Abs(w.At(_ => x) - whole.At(_ => x)) > 1e-3), at + s.Code); }
                foreach (var line in one.Working().Skip(1)) foreach (var m in Notation.Split(line).Where((_, i) => i % 2 == 1)) { var all = m.Split('=').Where(p => p.Trim() != "").Select(p => Expr.Read(p)).ToArray(); foreach (double x in some) Is(all.All(p => Math.Abs(p.At(_ => x) - all[0].At(_ => x)) < 1e-9), at + m); }
                var root = b.Q("When a root is real"); var under = Expr.Read(Notation.Split(root.Ask)[7]); Is(Notation.Split(root.Ask)[7] == $"sqrt({text})", at + "the same expression"); var range = NumberLine.Read(root.Reply.Model);
                string bottom = text.Substring(text.IndexOf(")/(") + 3).TrimEnd(')'); var low = Expr.Read(bottom); bool open = root.Ask.Contains("(0° ; 360°)");
                for (int t = 0; t <= 720; t++) { double x = t / 2.0; bool real = !(open && (t == 0 || t == 720)) && Math.Abs(low.At(_ => x)) > 1e-9 && whole.At(_ => x) > -1e-9; Is(range.Has(x) == real, $"{at}{text} at {x}: {root.Reply.Model}"); } Is(!range.Has(-1) && !range.Has(361), at + "only the interval");
                foreach (var s in root.Slips) Is(root.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code);
                // The greatest or smallest value, from a search.
                var most = b.Q("Greatest or smallest value of an expression"); string rule = Notation.Split(most.Ask)[1].Split(new[] { '=' }, 2)[1]; var g = Expr.Read(rule); bool high = most.Ask.Contains("maximum"); kinds.Add(high + Regex.Replace(rule, @"\d+", "")); var all2 = Enumerable.Range(1, 720).Select(t => (x: t / 2.0, y: g.At(_ => t / 2.0))).ToArray();
                double best = high ? all2.Max(p => p.y) : all2.Min(p => p.y); Close(Expr.Read(most.Reply.Model).Value, best, 1e-9, at + rule); foreach (var s in most.Slips) Is(most.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code + " " + s.Typed());
                var place = b.Q("Where the greatest or smallest value is"); Close(NumbersList(place.Reply.Model)[0], all2.First(p => Math.Abs(p.y - best) < 1e-9).x, 1e-9, at + "the place"); Is(place.Ask.Contains(high ? "maximum" : "minimum"), at + "the word");
                if (seed > 40) continue;
                // The length that the scene measures is a multiple of the ratio.
                string side = one.Reply.Model.Contains("sin") ? "BP" : "AP"; double size = 2 / Math.Abs(ratio.At(_ => side == "BP" ? 90.0 : 0)); foreach (double x in new[] { 20.0, 65 }) { b.Set("star", x).Wait(4); Is(b.Read("Angle at O").Contains($"2x = {2 * x}"), at + "2x"); Close(NumbersList(b.Read(side))[0], size * Math.Abs(ratio.At(_ => x)), 0.0051, at + side); }
            }
            Is(kinds.Count >= 4 + 20 + 16 + 7, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-double-in-terms: other forms are right, and an own ratio still earns the root", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-trig-double-in-terms", seed); string at = $"seed {seed}: "; var first = b.Q("One ratio from tan, in terms of a letter").Reply; string top = first.Model.Split('/')[0]; Is(first.Judge(top == "k" ? "k√(k²+1)/(k²+1)" : "√(k²+1)/(k²+1)").Is == Judged.Right, at + "a rational bottom");
                var one = b.Q("Simplify to one ratio"); string text = Notation.Split(one.Ask)[1], f = one.Reply.Model.Contains("sin") ? "sin" : "cos", o = f == "sin" ? "cos" : "sin"; Is(one.Reply.Judge(text).Is == Judged.Unread, at + "the question itself"); Is(one.Reply.Judge(one.Reply.Model.Replace($"{f} x", $"sin 2x/(2{o} x)")).Is == Judged.Unread, at + "two ratios"); Is(one.Reply.Judge("= " + one.Reply.Model).Is == Judged.Right, at + "with =");
                // The sign is lost twice: then the other half of the interval follows.
                var root = b.Q("When a root is real"); string lost = one.Slips[1].Typed(), other = root.Slips[1].Typed(); one.Type(lost); one.Type(lost); Is(one.Closed && one.Codes[0] == "sign-lost", at + "the sign"); root.Type(other); Is(root.Got == root.Marks && root.Codes[0] == "follow-through", at + other);
                b = new Bench("exam-trig-double-in-terms", seed); root = b.Q("When a root is real"); root.Type(root.Slips[0].Typed()); Is(root.Codes[0] == "undefined-angle-kept" && !root.Closed, at + root.Codes[0]);
                string pieces = string.Join(" ∪ ", Regex.Split(root.Reply.Model, " or ").Select(p => { var n = Regex.Matches(p, @"\d+").Cast<Match>().Select(m => m.Value).ToArray(); return $"{(p.Contains("° <=") ? "[" : "(")}{n[0]}° ; {n[1]}°{(p.Contains("x <=") ? "]" : ")")}"; })); Is(root.Reply.Judge("x ∈ " + pieces).Is == Judged.Right, at + pieces);
            }
        });
        yield return ("exam-trig-compound: every line is equal, and a search finds the same angles and values", () =>
        {
            var kinds = new HashSet<string>(); var some = new[] { (a: 17.0, b: 52.0), (111, 23), (163, -40), (201, 77), (256, 131), (349, 12) }; double At(Expr e, double a, double b) => e.At(v => v == "A" || v == "x" ? a : v == "B" || v == "y" ? b : double.NaN);
            bool Equal(Expr f, Expr g) => some.All(t => Math.Abs(At(f, t.a, t.b) - At(g, t.a, t.b)) < 1e-9); Expr Side(string line) => Expr.Read(line.Trim('`').Split('=')[1]);
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-compound", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: ";
                // The derivation: every line is equal to the ratio, and the two wrong lines are not. Both formulae are true.
                var derive = b.Q("Derive a compound angle formula"); var texts = Notation.Split(derive.Ask); kinds.Add(texts[1].Split('=')[0] + texts[3].Split('=')[0]); foreach (int i in new[] { 1, 3 }) Is(Equal(Expr.Read(texts[i].Split('=')[0]), Side(texts[i])), at + texts[i]); Is(!texts[1].StartsWith("cos(A - B)"), at + "the formula of a paper");
                var target = Expr.Read(texts[3].Split('=')[0]); foreach (var line in derive.Steps.Lines) Is(Equal(Side(line), target), at + line); foreach (var line in derive.Steps.Extra) Is(!Equal(Side(line), target), at + line + " is not wrong"); Is(Regex.Replace(derive.Steps.Lines[3], "[`= ]", "") == Regex.Replace(texts[3].Split('=')[1], " ", ""), at + "the last line");
                // The two products.
                foreach (var c in new[] { "Sum or difference of two compound angles", "Two angles as a sum and a difference" })
                { var q = b.Q(c); string text = Notation.Split(q.Ask)[1]; var left = Expr.Read(text); Is(Equal(left, Expr.Read(q.Reply.Model)), at + text + " = " + q.Reply.Model); Is(q.Reply.Judge(text).Is == Judged.Unread, at + "the question itself"); foreach (var s in q.Slips) Is(!Equal(left, Expr.Read(s.Typed())), at + s.Code + " " + s.Typed()); kinds.Add(Regex.Replace(text, @"\d+", "")); }
                // The equation, with a search. A solution at 0° is found by its value.
                var solve = b.Q("Equation from a sum of two ratios"); string equation = Notation.Split(solve.Ask)[1]; var sides = equation.Split('=').Select(Expr.Read).ToArray(); double end = double.Parse(Regex.Match(solve.Ask, @"; (\d+)°\]").Groups[1].Value); double F(double t) => sides[0].At(_ => t) - sides[1].At(_ => t);
                var found = new List<double>(); if (Math.Abs(F(0)) < 1e-9) found.Add(0); const double step = 0.0503; for (double t = 0.01; t < end - 0.01; t += step) { double u = t, w = Math.Min(end - 0.01, t + step); if (F(u) * F(w) > 0) continue; for (int i = 0; i < 50; i++) { double mid = (u + w) / 2; if (F(u) * F(mid) <= 0) w = mid; else u = mid; } found.Add(u); } Is(Math.Abs(F(end)) > 1e-9, at + "nothing at the end");
                var said = Regex.Matches(solve.Reply.Model, @"\d+(,\d+)?").Cast<Match>().Select(x => double.Parse(x.Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray(); Is(said.Length == found.Count && said.Zip(found, (u, v) => Math.Abs(u - v)).All(d => d < 0.0051), $"{at}{equation}: {solve.Reply.Model}, but {string.Join(" ", found)}"); Is(said.Length >= 3 && said.Length <= 4, at + said.Length);
                foreach (var s in solve.Slips) Is(solve.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code + " " + s.Typed()); Is(!equation.StartsWith("sin 10x - sin 4x"), at + "the equation of a paper"); kinds.Add(Regex.Replace(equation, @"\d+x", "x"));
                // The number k, from one angle, and the value.
                var number = b.Q("An unknown number in an identity"); var parts = Notation.Split(number.Ask)[3].Split('='); var whole = Expr.Read(parts[0]); var ratio = Expr.Read(parts[1].Trim().Substring(2)); double k = Expr.Read(number.Reply.Model).Value; foreach (var (a, _) in some) Close(whole.At(_ => a), k * ratio.At(_ => a), 1e-9, at + parts[0]); foreach (var s in number.Slips) Is(number.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code); kinds.Add(Regex.Replace(parts[0], @"\d*x", "x"));
                var value = b.Q("A value from a product of compound angles"); var split = Notation.Split(value.Ask); var same = split[1].Split('=').Select(Expr.Read).ToArray(); Is(Equal(same[0], same[1]), at + split[1]); Close(Expr.Read(split[3]).Value, Expr.Read(value.Reply.Model).Value, 1e-9, at + split[3]); Is(split[3] != "1 - sin^2 45° - sin^2 15°", at + "the value of a paper"); foreach (var s in value.Slips) Is(value.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code + " " + s.Typed()); kinds.Add(split[3]);
                if (seed > 30) continue;
                // The fan in the scene: its grip has the angle of the middle rib, and the readings are the ratios of the edges.
                b.Set("middle", 71).Set("open", 33).Wait(5); Close(e.Scene.Props.First(x => x.Model.Name == "TrigonometryFanGrip")["Grip"].Turn.Z, 71, 1e-6, at + "the middle rib"); string f = Notation.Split(b.Q("Sum or difference of two compound angles").Ask)[1].Substring(0, 3); Close(NumbersList(b.Read($"`{f}(A + B)`"))[0], Expr.Read($"{f} 104°").Value, 0.0051, at + "the edge P"); Close(NumbersList(b.Read($"`{f}(A - B)`"))[0], Expr.Read($"{f} 38°").Value, 0.0051, at + "the edge Q");
            }
            Is(kinds.Count >= 6 + 4 + 4 + 20 + 20 + 14, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-compound: other forms are right, and own wrong terms still earn the later marks", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-trig-compound", seed); string at = $"seed {seed}: "; var one = b.Q("Sum or difference of two compound angles"); var two = b.Q("Two angles as a sum and a difference"); var solve = b.Q("Equation from a sum of two ratios"); var swap = Regex.Match(one.Reply.Model, @"2(\w+ A) \* (\w+ B)");
                Is(one.Reply.Judge($"{swap.Groups[2].Value}·2{swap.Groups[1].Value}").Is == Judged.Right, at + "another order"); Is(solve.Reply.Judge(string.Join("; ", Regex.Matches(solve.Reply.Model, @"\d+(,\d+)?").Cast<Match>().Select(x => x.Value).Reverse())).Is == Judged.Right, at + "angles in another order");
                // The 2 is forgotten twice. Then the next answer without the 2 follows, and so do the solutions of the own equation.
                string few = one.Slips[1].Typed(); one.Type(few); one.Type(few); string own = two.Reply.Model.Substring(1); two.Type(own); Is(two.Got == 2 && two.Codes[0] == "follow-through", at + own + " follows");
                string equation = Notation.Split(solve.Ask)[1], right = equation.Split('=')[1]; double end = double.Parse(Regex.Match(solve.Ask, @"; (\d+)°\]").Groups[1].Value); var left = Expr.Read(own); var other = Expr.Read(right); double F(double t) => left.At(_ => t) - other.At(_ => t);
                // Without the 2, the first ratio must be 1, a root or 0: all the solutions are parts of 90°.
                var parts = Regex.Matches(own, @"(\d*)x").Cast<Match>().Select(x => x.Groups[1].Value == "" ? 1 : int.Parse(x.Groups[1].Value)); var mine = parts.SelectMany(c => Enumerable.Range(0, 40).Select(i => 90.0 * i / c)).Where(t => t <= end && Math.Abs(F(t)) < 1e-9).OrderBy(t => t).ToList(); mine = mine.Where((t, i) => i == 0 || t - mine[i - 1] > 1e-6).ToList();
                if (mine.Count == 0 || mine.Count > 8) continue; string typed = string.Join("; ", mine.Select(v => Quest.Text.Num(v, 2))); if (solve.Reply.Judge(typed).Is == Judged.Right) continue; solve.Type(typed); Is(solve.Codes[0] == "follow-through" && solve.Got == 5, $"{at}{own} = {right}: {typed}");
            }
        });
        // ---- exam-trig-graph-shift
        yield return ("exam-trig-graph-shift: tables of values give the same answers as the questions", () =>
        {
            var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-graph-shift", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Expr Of(string name) => Expr.Read(Notation.Split(e.Problem.First(t => t.Contains($"`{name}(x) = "))).First(t => t.StartsWith(name + "(x) = ")).Substring(7)); var f = Of("f"); var g = Of("g"); double F(double v) => f.At(_ => v); double G(double v) => g.At(_ => v); var (low, high) = Limits(e.Problem.Last());
                string both = e.Problem[1] + e.Problem[2]; Is(!both.Contains("tan(x - 45°)") && !(low == -90 && high == 180 && both.Contains("`g(x) = -cos 2x`")), at + "the graphs of a paper"); kinds.Add(both + low + high);
                // The period: the values come back after it, and not after a half or a third of it.
                var one = b.Q("Period of a graph"); double period = Expr.Read(one.Reply.Model).Value; Func<double, double> of = one.Ask.Contains("`g`") ? G : F; bool Back(double d) => Enumerable.Range(0, 60).All(i => Math.Abs(of(i * 7.3 + 0.17 + d) - of(i * 7.3 + 0.17)) < 1e-6); Is(Back(period) && !Back(period / 2) && !Back(period / 3), at + one.Ask);
                // The range, from a table of values with the equation of the question.
                var range = b.Q("Range after a change"); var y = Notation.Split(range.Ask)[1].Substring(4).Split(new[] { "g(x)" }, StringSplitOptions.None); var values = Enumerable.Range(-1440, 2881).Select(i => Expr.Read($"{y[0]} ({Exact.Num(G(i / 4.0), 12)}) {y[1]}").Value).ToArray(); var ends = range.Reply.Model.Split(new[] { "<= y <=" }, StringSplitOptions.None).Select(t => Expr.Read(t).Value).ToArray(); Close(ends[0], values.Min(), 1e-6, at + range.Ask); Close(ends[1], values.Max(), 1e-6, at + range.Ask);
                // The shift: h has at every x the height that g has so many degrees earlier or later.
                var shift = b.Q("Equation after a shift"); double by = Moves(shift.Ask); var h = Expr.Read(shift.Reply.Model); foreach (double v in new[] { -71.0, 13, 38, 104, 155 }) Close(h.At(_ => v + by), G(v), 1e-9, at + shift.Ask); Is(!shift.Reply.Model.Contains("+") && !shift.Reply.Model.Contains("°"), at + shift.Reply.Model); kinds.Add(shift.Reply.Model + by);
                // The two inequalities, tested at every quarter of a degree.
                var tan = b.Q("Inequality with tan from the graph"); var (l1, h1) = Limits(tan.Ask); var said = Notation.Split(tan.Ask).First(t => t.StartsWith("f(x) ")).Substring(5).Split(' '); Is(True(said[0]), at + tan.Ask); bool True(string sign) { double c = Expr.Read(said[1]).Value; return Same(tan.Reply.Model, l1, h1, v => Holds(F(v), sign, c), at + tan.Ask); }
                var wave = b.Q("Trigonometric inequality with a graph"); var (l2, h2) = Limits(wave.Ask); string text = Notation.Split(wave.Ask).Last(t => t.EndsWith(" 0")); var word = text.Split(' '); var left = Expr.Read(string.Join(" ", word.Take(word.Length - 2))); Same(wave.Reply.Model, l2, h2, v => Holds(left.At(_ => v), word[word.Length - 2], 0), at + wave.Ask); Is(!text.StartsWith("2cos 2x - 1"), at + "the inequality of a paper"); kinds.Add(text + l2 + h2);
                // The asymptotes: the shifted function is larger than a million there, on both sides, and nowhere else.
                var gone = b.Q("Asymptotes after a shift"); double d = Moves(gone.Ask); var walls = Enumerable.Range((int)low, (int)(high - low) + 1).Where(v => Math.Abs(F(v - d + 1e-5)) > 1e6 && Math.Abs(F(v - d - 1e-5)) > 1e6).ToArray(); Is(NumbersList(gone.Reply.Model.Replace("°", " ")).OrderBy(v => v).SequenceEqual(walls.Select(v => (double)v)) && walls.Length == 2, $"{at}{gone.Ask} {gone.Reply.Model} {string.Join(" ", walls)}");
                foreach (var q in e.Questions) if (q.Reply != null) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + s.Code + " " + s.Typed());
            }
            Is(kinds.Count > 300, $"only {kinds.Count} different questions");
        });
        yield return ("exam-trig-graph-shift: the drawing is marked by its shape, and the machines agree with the graphs", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-graph-shift", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var plane = e.Scene.Planes[0]; string text = Notation.Split(e.Problem[2]).First(t => t.StartsWith("g(x) = ")).Substring(7); var g = Expr.Read(text); double G(double v) => g.At(_ => v); var (low, high) = Limits(e.Problem.Last());
                // The turning points, found on a table of values: higher or lower than both neighbours.
                var turns = Enumerable.Range((int)low / 15, (int)(high - low) / 15 + 1).Select(i => i * 15.0).Where(v => (G(v) - G(v - 1)) * (G(v) - G(v + 1)) > 1e-9).ToArray(); var draw = b.Q("Draw a sine or cosine graph"); void Drag(int i, double u, double v) => e.Scene.Handles[i].Moved(plane.At(u, v)); void Again(string what, string code) { draw.CheckDrawing(); Is(draw.Codes.Last() == code, $"{at}{what}: {draw.Codes.Last()} {draw.Feedback}"); }
                b.Pick("mode", "The lamp: `g`"); int k = turns.Length - 2; double half = turns[1] - turns[0];
                int way = seed % 6; if (way == 0) { Drag(0, turns[0], -G(turns[0])); Drag(1, turns[1], -G(turns[1])); Again("upside down", "upside-down"); }
                if (way == 1) { double u = turns[k] - 15; Drag(0, u, G(turns[k])); Drag(1, u + half, G(turns[k + 1])); Again("moved", "intercepts"); }
                if (way == 2) { Drag(0, turns[0], G(turns[0]) / 2); Drag(1, turns[1], G(turns[1]) / 2); Again("too small", "amplitude"); }
                if (way == 3 && half == 60) { Drag(0, turns[0], G(turns[0])); Drag(1, turns[0] + 90, G(turns[1])); Again("too wide", "period"); }
                if (way == 4) { Drag(0, 0, 1); Drag(1, 0, -1); draw.CheckDrawing(); Is(draw.Codes.Count == 0, at + "a drawing that can't be read costs nothing"); }
                int tries = draw.Codes.Count; Drag(1, turns[k], G(turns[k])); Drag(0, turns[k + 1], G(turns[k + 1])); draw.CheckDrawing(); Is(draw.Got == (tries == 0 ? 3 : 2), $"{at}{text}: two other turning points are right too: {draw.Feedback}");
                if (seed > 40) continue;
                // The lamp in the scene has the height of g, and the light on the screen the height of f.
                foreach (double v in new[] { -75.0, 20, 85 }) { b.Set("x", v).Wait(0.1); var wheel = e.Scene.Props.First(q => q.Model.Name == "TrigonometryLampWheel"); Close(wheel.Scale * Math.Sin(wheel["Wheel"].Turn.Z * Math.PI / 180), G(v), 1e-9, at + "the lamp"); Close(NumbersList(b.Read("`g(x)`"))[0], G(v), 0.0051, at + "the reading"); }
                b.Pick("mode", "The laser: `f`"); var f = Expr.Read(Notation.Split(e.Problem[1]).First(t => t.StartsWith("f(x) = ")).Substring(7)); foreach (double v in new[] { -80.0, 5, 70 }) { b.Set("x", v).Wait(0.1); double turn = e.Scene.Props.First(q => q.Model.Name == "TrigonometryLaser")["Tube"].Turn.Z * Math.PI / 180, y = Math.Tan(turn); if (Math.Abs(y) < 1e6) Close(NumbersList(b.Read("`f(x)`"))[0], y, 0.0051, at + "the light"); Is(Math.Abs(y) > 1e6 || Math.Abs(y - f.At(_ => v)) < 1e-9, at + "the beam"); }
            }
        });
        yield return ("exam-trig-graph-shift: the tan graph after the shift is marked by an x-intercept and the point 45° further on", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-graph-shift", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var plane = e.Scene.Planes[0]; var f = Expr.Read(Notation.Split(e.Problem[1]).First(t => t.StartsWith("f(x) = ")).Substring(7)); var (low, high) = Limits(e.Problem.Last());
                var draw = b.Q("Draw a tan graph after a shift"); double by = Moves(draw.Ask); double New(double v) => f.At(_ => v - by);
                Is(draw.Marks == 3 && Moves(b.Q("Asymptotes after a shift").Ask) == by, at + "the same shift as 1.6");
                // The x-intercepts of the new graph, from a table of values: 0 there, and positive 45° later.
                var cuts = Enumerable.Range((int)low, (int)(high - low) + 1).Where(v => Math.Abs(New(v)) < 1e-9).Select(v => (double)v).ToArray(); Is(cuts.Length >= 1 && cuts.All(v => v % 5 == 0), $"{at}{string.Join(" ", cuts)}");
                double zero = cuts.First(v => v + 45 <= high), old = Enumerable.Range((int)low, (int)(high - low) + 1).First(v => Math.Abs(f.At(_ => v)) < 1e-9 && Math.Abs(New(v)) > 1e-6 && v + 45 <= high);
                void Drag(int i, double u, double v) => e.Scene.Handles[2 + i].Moved(plane.At(u, v)); void Again(string what, string code) { draw.CheckDrawing(); Is(draw.Codes.Last() == code, $"{at}{what}: {draw.Codes.Last()} {draw.Feedback}"); }
                b.Pick("mode", "The laser: `f`"); int way = seed % 5;
                if (way == 0) { Drag(0, old, 0); Drag(1, old + 45, 1); Again("not moved", "not-moved"); }
                if (way == 1) { Drag(0, zero, 0); Drag(1, zero + 45, -1); Again("upside down", "height"); }
                if (way == 2) { Drag(0, zero, 0); Drag(1, zero + 90, 1); Again("too wide", "spacing"); }
                if (way == 3) { Drag(0, zero, 0.5); Drag(1, zero + 45, 1); Again("off the axis", "intercept"); }
                if (way == 4) { Drag(0, zero, 0); Drag(1, zero, 1); draw.CheckDrawing(); Is(draw.Codes.Count == 0, at + "a drawing that can't be read costs nothing"); }
                int tries = draw.Codes.Count; bool left = zero - 45 >= low && seed % 2 == 0; Drag(0, zero, 0); Drag(1, left ? zero - 45 : zero + 45, left ? -1 : 1); draw.CheckDrawing(); Is(draw.Got == (tries == 0 ? 3 : 2), $"{at}{draw.Ask}: {draw.Feedback}");
            }
        });
        yield return ("exam-trig-graph-shift: other ways to write the answers", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("exam-trig-graph-shift", seed); string at = $"seed {seed}: "; var shift = b.Q("Equation after a shift"); Is(shift.Reply.Judge("h(x) = " + shift.Reply.Model).Is == Judged.Right, at + "with h(x) ="); string brackets = Regex.Match(string.Join(" ", shift.Working()), @"= ([^=`]*\(\dx [+-] \d+°\))`").Groups[1].Value;
                Is(shift.Reply.Judge(brackets).Is == Judged.Unread, $"{at}{brackets} is equal, but not simple yet"); shift.Type(shift.Slips.First(s => s.Code == "shift-not-multiplied").Typed()); Is(shift.Codes[0] == "shift-not-multiplied", at + shift.Codes[0]);
                var tan = b.Q("Inequality with tan from the graph"); var m = Regex.Match(tan.Reply.Model, @"^(-?\d+)° (<=?) x (<=?) (-?\d+)°$"); Is(tan.Reply.Judge($"x ∈ {(m.Groups[2].Value == "<" ? "(" : "[")}{m.Groups[1].Value}; {m.Groups[4].Value}{(m.Groups[3].Value == "<" ? ")" : "]")}").Is == Judged.Right, at + tan.Reply.Model);
            }
        });
        // ---- exam-trig-graphs-cross
        yield return ("exam-trig-rule-proof: the answers agree with triangles that are drawn and measured", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-rule-proof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var two = NumbersList(e.Problem[2].Substring(8)); var three = NumbersList(e.Problem[3].Substring(8)); (double, double) V(Dictionary<string, (double x, double y, double radius)> of, string s) => (of[s].x, of[s].y);
                // Figure 1: the pins at three places of C, and the letters measured there.
                foreach (double c in seed <= 40 ? new[] { 2.5, 4.25, 5.5 } : new[] { 5.0 })
                {
                    b.Pick("figure", "Figure 1").Set("c", c).Wait(0.04); var p = Pins(b); double A = EuclidBoard.Angle(V(p, "B"), V(p, "A"), V(p, "C")), B = EuclidBoard.Angle(V(p, "A"), V(p, "B"), V(p, "C")), C = EuclidBoard.Angle(V(p, "A"), V(p, "C"), V(p, "B")); Is(A < 89 && B < 89 && C < 89, at + "acute");
                    double Of(string text) => Expr.Read(text).At(n => n == "A" ? A : n == "B" ? B : n == "C" ? C : n == "a" ? Far(p["B"], p["C"]) : n == "b" ? Far(p["A"], p["C"]) : Far(p["A"], p["B"]));
                    double shoelace = Math.Abs((p["B"].x - p["A"].x) * (p["C"].y - p["A"].y) - (p["C"].x - p["A"].x) * (p["B"].y - p["A"].y)) / 2, cd = Far(p["C"], p["D"]); Close(p["D"].x, p["C"].x, 1e-9, at + "the plumb line is vertical");
                    Close(Of(b.Q("The height with sin A").Reply.Model), cd, 1e-9, at + "CD"); Close(Of(b.Q("Proof of the area rule").Reply.Model), shoelace, 1e-9, at + "area rule"); Close(Of(b.Q("The area from one side and two angles").Reply.Model), shoelace, 1e-9, at + "area from c, A and B");
                    // The gaps: only the first option of AE is the height from A.
                    var foot = EuclidBoard.Foot(V(p, "A"), V(p, "B"), V(p, "C")); double ae = EuclidBoard.Length(V(p, "A"), foot); var gaps = b.Q("Proof of the sine rule").Gaps.All;
                    foreach (int g in new[] { 1, 2 }) for (int i = 0; i < 3; i++) Is(i == gaps[g].Right == Math.Abs(Of(gaps[g].Options[i].Trim('`')) - ae) < 0.01, at + gaps[g].Options[i]);
                }
                // Figure 2: Q slides along the ground until QR is right.
                double rad = Math.PI / 180, angle = two[0], pr = two[1], qr = two[2]; var top = (pr * Math.Cos(angle * rad), pr * Math.Sin(angle * rad)); double lo = top.Item1, hi = 20; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (EuclidBoard.Length((m, 0), top) > qr) hi = m; else lo = m; }
                double size = EuclidBoard.Angle((0, 0), (lo, 0), top); var sine = b.Q("An angle with the sine rule"); Is(sine.Reply.Judge(Quest.Text.Num(size, 2)).Is == Judged.Right, $"{at}Q is {size}, not {sine.Reply.Model}"); Is(EuclidBoard.Length((0, 0), top) < qr, at + "only one triangle fits");
                sine.Show(); b.Wait(0.04); var s2 = Pins(b); Close(Far(s2["P"], s2["R"]), pr, 1e-9, at + "PR"); Close(Far(s2["Q"], s2["R"]), qr, 1e-9, at + "QR"); Close(EuclidBoard.Angle(V(s2, "Q"), V(s2, "P"), V(s2, "R")), angle, 1e-9, at + "P");
                // Figure 3: M moves along the ray from K until LM is d longer than KM.
                double k = three[0], n = three[1], d = NumbersList(Notation.Split(e.Problem[3])[9])[0]; double Gap(double x) => EuclidBoard.Length((x * Math.Cos(k * rad), x * Math.Sin(k * rad)), (n, 0)) - x - d; lo = 0; hi = 30; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (Gap(m) > 0) lo = m; else hi = m; }
                var cosine = b.Q("An equation from the cosine rule"); Is(cosine.Reply.Judge(Quest.Text.Num(lo, 2)).Is == Judged.Right, $"{at}x is {lo}, not {cosine.Reply.Model}"); Is(cosine.Ask.Contains($"x + {d}"), at + "x + d");
                b.Pick("figure", "Figure 3"); for (double km = 3; km <= 6; km += 0.5) { b.Set("km", km).Wait(0.04); Is(Math.Abs(NumbersList(e.Formula().Substring(e.Formula().LastIndexOf('=')))[0] - d) > 0.02, at + "the slider doesn't give the answer"); }
                Bench.Answer(cosine); cosine.Prove(); b.Wait(0.04); var s3 = Pins(b); Close(Far(s3["K"], s3["M"]), lo, 1e-6, at + "KM in the scene"); Close(Far(s3["L"], s3["M"]) - lo, d, 1e-6, at + "LM in the scene"); Close(Far(s3["K"], s3["L"]), n, 1e-9, at + "KL in the scene");
            }
        });
        yield return ("exam-trig-rule-proof: other forms of the area are right, and early rounding is seen", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-trig-rule-proof", seed); var last = b.Q("The area from one side and two angles").Reply; foreach (var t in new[] { "1/2 c * c sin B/(sin(A+B)) * sin A", "c^2 sin A sin B/(2 sin(180° - A - B))", "0,5 c² sin(A) sin(B)/sin(B + A)" }) Is(last.Judge(t).Is == Judged.Right, t); Is(last.Judge("1/2 b c sin A").Is == Judged.Unread, "b isn't measured");
                var h = b.Q("The height with sin A").Reply; Is(h.Judge("CD = sin A * b").Is == Judged.Right, "CD = sin A * b"); Is(h.Judge("a sin B").Is != Judged.Right, "a sin B is not in terms of b and A"); Is(b.Q("Proof of the area rule").Reply.Judge("(c b sin A)/2").Is == Judged.Right, "half at the end");
            }
        });
        yield return ("exam-trig-two-dimensions: the answers agree with a figure that is drawn from the given values", () =>
        {
            const double rad = Math.PI / 180; static bool Ok(Question q, double v, int places) => q.Reply.Judge(Quest.Text.Num(v, places)).Is == Judged.Right; int early = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-two-dimensions", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); double Number(int line, int part) => NumbersList(Notation.Split(e.Problem[line])[part].Split('=')[1])[0];
                double ab = Number(1, 1), bc = Number(1, 3), atB = Number(2, 1), atC = Number(2, 3), atD = Number(2, 5), ae = NumbersList(e.Problem[3])[0];
                // Draw it: C is the origin, D lies to the right. Turn BA around B until the angle is right, and move D until its angle is right.
                (double x, double y) B = (bc * Math.Cos(atC * rad), bc * Math.Sin(atC * rad)); double turn = Math.Atan2(-B.y, -B.x) + atB * rad; (double x, double y) A = (B.x + ab * Math.Cos(turn), B.y + ab * Math.Sin(turn)), C = (0, 0); Close(EuclidBoard.Angle(A, B, C), atB, 1e-9, at + "B");
                double lo = A.x - 5, hi = 40; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (EuclidBoard.Angle(A, (m, 0), (m - 1, 0)) > atD) lo = m; else hi = m; } (double x, double y) D = (lo, 0);
                double s = 0; while (EuclidBoard.Length(A, (s, 0)) > ae) s += 0.001; hi = s; lo = s - 0.001; for (int i = 0; i < 40; i++) { double m = (lo + hi) / 2; if (EuclidBoard.Length(A, (m, 0)) > ae) lo = m; else hi = m; } Is(lo > 0.9 && lo < D.x, at + "E lies on CD"); Is(EuclidBoard.Angle(A, (lo, 0), C) > 95, at + "obtuse at E");
                double shoelace = Math.Abs(A.x * B.y - B.x * A.y + B.x * C.y - C.x * B.y + C.x * D.y - D.x * C.y + D.x * A.y - A.x * D.y) / 2, ac = EuclidBoard.Length(A, C), bca = EuclidBoard.Angle(B, C, A), ad = EuclidBoard.Length(A, D);
                Question q1 = Q("The shared side with the cosine rule"), q2 = Q("An angle in the first triangle"), q3 = Q("A side of the second triangle"), q4 = Q("The area of a quadrilateral"), q5 = Q("The first of two places");
                Is(Ok(q1, ac, 2), $"{at}AC {ac} {q1.Reply.Model}"); Is(Ok(q2, bca, 2), $"{at}BCA {bca} {q2.Reply.Model}"); Is(Ok(q3, ad, 2), $"{at}AD {ad} {q3.Reply.Model}"); Is(Ok(q4, shoelace, 1), $"{at}area {shoelace} {q4.Reply.Model}"); Is(Ok(q5, lo, 2), $"{at}CE {lo} {q5.Reply.Model}");
                // A learner who writes down two decimals each time, and goes on with them, gets full marks. A result that is wrong by more is still wrong.
                double Two(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero); double c2 = Two(ac), b2 = Two(Math.Asin(ab * Math.Sin(atB * rad) / c2) / rad), g2 = atC - b2, d2 = Two(c2 * Math.Sin(g2 * rad) / Math.Sin(atD * rad)), e2 = Two(180 - Math.Asin(c2 * Math.Sin(g2 * rad) / ae) / rad);
                Is(Ok(q2, b2, 2) && Ok(q3, d2, 2) && Ok(q4, 0.5 * ab * bc * Math.Sin(atB * rad) + 0.5 * c2 * d2 * Math.Sin((180 - atD - g2) * rad), 1) && Ok(q5, ae * Math.Sin((180 - g2 - e2) * rad) / Math.Sin(g2 * rad), 2), at + "rounded values"); if (d2 != Two(ad)) early++; Is(!Ok(q3, ad + 0.04, 2) && !Ok(q4, shoelace + 0.3, 1) && !Ok(q5, lo + 0.07, 2), at + "too far away");
                // The scene has the same figure, and the beacon doesn't give a distance away.
                b.Wait(0.04); var p = Pins(b); foreach (var (n, w) in new[] { ("A", A), ("B", B), ("C", C), ("D", D), ("E", (lo, 0.0)) }) Close(EuclidBoard.Length((p[n].x, p[n].y), w), 0, 1e-6, at + n + " in the scene");
                if (seed > 60) continue; foreach (int v in new[] { 0, 30, 60, 100 }) { b.Set("drive", v).Wait(0.04); var shown = NumbersList(b.Read("Robot to beacon")); Is(shown.Count == 1 && shown[0] == ae, at + b.Read("Robot to beacon")); }
                foreach (var q in e.Questions) Bench.Answer(q); q5.Prove(); b.Wait(8); Is(NumbersList(b.Read("Robot to beacon"))[0] == ae, $"{at}the robot stops at {b.Read("Robot to beacon")}"); q3.Prove(); b.Wait(8); Close(NumbersList(b.Read("Robot to beacon"))[0], ad, 0.0051, at + "the robot stops at D");
            }
            Is(early > 5, $"{early} sets where the rounded values give another last digit");
        });
        yield return ("exam-trig-two-dimensions: marks for going on with an own wrong length or angle", () =>
        {
            const double rad = Math.PI / 180;
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-two-dimensions", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var q = e.Questions; double Number(int line, int part) => NumbersList(Notation.Split(e.Problem[line])[part].Split('=')[1])[0]; double ab = Number(1, 1), bc = Number(1, 3), atB = Number(2, 1), atC = Number(2, 3), atD = Number(2, 5);
                double ac = Expr.Read(q[0].Reply.Model).Value + 0.4; q[0].Type(Quest.Text.Num(ac, 2)); q[0].Type(Quest.Text.Num(ac, 2)); Is(q[0].Closed && q[0].Got < q[0].Marks, at + "AC is wrong"); ac = Math.Round(ac, 2);
                double bca = Math.Round(Math.Asin(ab * Math.Sin(atB * rad) / ac) / rad, 2); q[1].Type(Quest.Text.Num(bca, 2)); Is(q[1].Got == 3 && q[1].Codes[0] == "follow-through", at + "the angle follows"); double ad = ac * Math.Sin((atC - bca) * rad) / Math.Sin(atD * rad); q[2].Type(Quest.Text.Num(ad, 2)); Is(q[2].Got == 4, $"{at}AD follows: {ad}, {q[2].Got}");
                double area = 0.5 * ab * bc * Math.Sin(atB * rad) + 0.5 * ac * Math.Round(ad, 2) * Math.Sin((180 - atD - atC + bca) * rad); q[3].Type(Quest.Text.Num(area, 1)); Is(q[3].Got == 4, $"{at}the area follows: {area}, {q[3].Got}");
            }
        });
        yield return ("exam-trig-graphs-cross: a search on the graphs finds the same answers", () =>
        {
            var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-graphs-cross", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; string Text(string start) => Notation.Split(e.Problem[1]).First(t => t.StartsWith(start)).Substring(7);
                var letter = b.Q("The shift of a graph"); double a = Expr.Read(letter.Reply.Model).Value; var f = Expr.Read(Text("f(x) = ")); var g = Expr.Read(Text("g(x) = ")); double F(double v) => f.At(n => n == "a" ? a : v); double G(double v) => g.At(_ => v);
                // P is a turning point, and no other a between -90 and 90 puts one there.
                var P = NumbersIn(Notation.Split(e.Problem[2]).First(t => t.StartsWith("P(")).Substring(1)); Close(F(P.x), P.y, 1e-9, at + "P"); Is(Enumerable.Range(-89, 179).Count(c => Math.Abs(f.At(n => n == "a" ? c : P.x) - P.y) < 1e-9) == 1 && Math.Abs(P.y) >= Math.Abs(F(P.x + 1)) && Math.Abs(P.y) >= Math.Abs(F(P.x - 1)), at + "the turning point"); Is(!(Math.Abs(F(45) - 1) < 1e-9 && Text("g(x) = ") == "sin 2x"), at + "the graphs of a paper");
                double xB = NumbersList(Notation.Split(e.Problem[2]).First(t => t.StartsWith("B(")).Substring(1))[0], k = Expr.Read(b.Q("The height of a point where graphs meet").Reply.Model).Value; Close(F(xB), k, 1e-9, at + "B on f"); Close(G(xB), k, 1e-9, at + "B on g");
                // All the points where the graphs meet: where the difference is smallest, on steps of a tenth of a degree.
                double[] Zeros(Func<double, double> d, double low, double high) { var all = new List<double>(); for (int i = (int)(low * 10); i <= (int)(high * 10); i++) if (Math.Abs(d(i / 10.0)) < 1e-9) all.Add(i / 10.0); for (double v = low; v < high; v += 0.1) { double u = Math.Round(v, 1) + 0.03, w = u + 0.1; if (w < high && d(u) * d(w) < 0) Is(all.Any(z => z > u && z < w), $"{at}a zero between {u} and {w} is not a tenth of a degree"); } return all.ToArray(); }
                double[] Said(Question q) => NumbersList(q.Reply.Model.Replace("°", " ").Replace("x = ", "")).OrderBy(v => v).ToArray(); var cross = b.Q("Where two trigonometric graphs meet"); var meet = Zeros(v => F(v) - G(v), -180, 180); Is(Said(cross).SequenceEqual(meet) && meet.Length >= 3, $"{at}{cross.Reply.Model}, but {string.Join(" ", meet)}"); Is(Zeros(v => F(v) - G(v), -180, 180).Contains(xB), at + "B is one of them"); kinds.Add(e.Problem[1] + a);
                // The lines of the solution: both sides of the second line are the sides of the first, and x fits the general solution.
                var lines = cross.Working().Select(l => Notation.Split(l)).ToArray(); var second = lines[1][1].Split('=').Select(t => Expr.Read(t)).ToArray(); var firstLine = lines[0][3].Split('=').Select(t => Expr.Read(t)).ToArray(); foreach (double v in new[] { -133.0, -20, 57, 171 }) for (int i = 0; i < 2; i++) Close(second[i].At(_ => v), firstLine[i].At(_ => v), 1e-9, at + lines[1][1]);
                var general = lines[3].Where(t => t.StartsWith("x = ")).Select(t => Expr.Read(t.Substring(4))).ToArray(); Is(general.Length == 2 && Enumerable.Range(-5, 11).SelectMany(n => general.Select(x => x.At(_ => n))).Where(v => Math.Abs(v) <= 180).Distinct().OrderBy(v => v).SequenceEqual(meet), at + string.Join(" ", lines[3])); foreach (var t in new[] { lines[2][1], lines[2][3] }) { var two = t.Split('=').Select(Expr.Read).ToArray(); Is(meet.Any(v => Enumerable.Range(-3, 7).Any(n => Math.Abs(two[0].At(_ => v) - two[1].At(m => m == "k" ? n : v)) < 1e-9)), at + t); }
                // Increasing or decreasing, and which graph is above: at every quarter of a degree.
                var slope = b.Q("Where a graph increases or decreases"); double sign = slope.Ask.Contains("increasing") ? 1 : -1; Same(slope.Reply.Model, -180, 180, v => sign * (F(v + 1e-3) - F(v - 1e-3)) > 1e-9, at + slope.Ask);
                var above = b.Q("Where one graph is above the other"); var (l1, h1) = Limits(above.Ask); string says = Notation.Split(above.Ask).First(t => t.StartsWith("f(x) ")).Split(' ')[1]; Same(above.Reply.Model, l1, h1, v => Holds(F(v) - G(v), says, 0), at + above.Ask); kinds.Add(above.Reply.Model + says);
                var shift = b.Q("Solutions after a shift of both graphs"); var (l2, h2) = Limits(shift.Ask); double by = NumbersList(Regex.Match(shift.Ask, @"f\(x ([+-] \d+)°\)").Groups[1].Value.Replace(" ", "").Replace("+", ""))[0]; var found = Zeros(v => F(v + by) - G(v + by), l2, h2); Is(Said(shift).SequenceEqual(found) && found.Length == 2, $"{at}{shift.Ask} {shift.Reply.Model}"); kinds.Add(shift.Reply.Model + by);
                // The values of p: count the solutions for many heights of the level line.
                var roots = b.Q("The number of solutions from a graph"); var side = Expr.Read(Notation.Split(roots.Ask).First(t => t.EndsWith(" = p")).Replace(" = p", "")); double size = Enumerable.Range(0, 361).Max(v => side.At(_ => v)); int want = roots.Ask.Contains("NO") ? 0 : roots.Ask.Contains("TWO") ? 2 : 3; var model = roots.Reply.Model.Replace("p", "").Replace("=", ""); double[] table = Enumerable.Range(-1800, 3601).Select(i => side.At(_ => i / 10.0)).ToArray();
                for (int i = -24; i <= 24; i++) { double p = size * i / 20; int n = 0; for (int j = 0; j < table.Length; j++) { if (Math.Abs(table[j] - p) < 1e-9) n++; else if (j > 0 && Math.Abs(table[j - 1] - p) > 1e-9 && (table[j - 1] - p) * (table[j] - p) < 0) n++; } bool inside = want == 0 ? Math.Abs(p) > NumbersList(model).Max() + 1e-9 : NumbersList(model).Any(v => Math.Abs(v - p) < 1e-9); Is(inside == (n == want), $"{at}{roots.Ask} {roots.Reply.Model}: {n} solutions for p = {p}"); }
                kinds.Add(roots.Ask); foreach (var q in e.Questions) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}{q.Number} {s.Code} {s.Typed()}");
                if (seed > 40) continue;
                foreach (double v in new[] { -120.0, xB, 95 }) { b.Set("x", Math.Round(v / 5) * 5 + 5).Set("x", v).Wait(0.1); V3 At(string name) => e.Scene.Props.First(q => q.Model.Name == name).At; double unit = e.Scene.Planes[0].UnitY; Close((At("TrigonometryNeedle").Y - 3.9) / unit, F(v), 1e-9, at + "the needle"); Close((At("TrigonometryThreadLever").Y - 3.9) / unit, G(v), 1e-9, at + "the lever"); }
            }
            Is(kinds.Count > 200, $"only {kinds.Count} different questions");
        });
        yield return ("exam-trig-graphs-cross: marks for going on with an own wrong angle", () =>
        {
            int used = 0; for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("exam-trig-graphs-cross", seed); string at = $"seed {seed}: "; var letter = b.Q("The shift of a graph"); var cross = b.Q("Where two trigonometric graphs meet"); double wrong = -Expr.Read(letter.Reply.Model).Value; letter.Type($"{wrong}"); letter.Type($"{wrong}"); var problem = ((ExamProblem)b.E).Problem[1]; string Text(string start) => Notation.Split(problem).First(t => t.StartsWith(start)).Substring(7); var f = Expr.Read(Text("f(x) = ")); var g = Expr.Read(Text("g(x) = "));
                var own = Enumerable.Range(-180, 361).Where(v => Math.Abs(f.At(n => n == "a" ? wrong : v) - g.At(_ => v)) < 1e-9).ToArray(); cross.Type(string.Join("; ", own.Select(v => $"{v}°"))); Is(cross.Codes[0] == "follow-through" && cross.Got == 5 && cross.Missed, $"{at}{string.Join(" ", own)}: {cross.Feedback}");
                // Then every later answer uses the own angles.
                var right = NumbersList(cross.Reply.Model.Replace("°", " ").Replace("x = ", "")).OrderBy(v => v).ToArray(); if (right.Length != own.Length) continue; var above = b.Q("Where one graph is above the other"); string mine = Regex.Replace(above.Reply.Model, @"-?\d+(?=°)", m => { int i = Array.IndexOf(right, double.Parse(m.Value)); return i < 0 ? m.Value : $"{own[i]}"; }); var ends = Regex.Matches(mine, @"-?\d+(?=°)"); if (int.Parse(ends[0].Value) < int.Parse(ends[1].Value) && above.Reply.Judge(mine).Is == Judged.Wrong) { above.Type(mine); Is(above.Codes[0] == "follow-through", at + mine); used++; }
                var shift = b.Q("Solutions after a shift of both graphs"); var (low, high) = Limits(shift.Ask); double by = Moves(string.Join(" ", shift.Working())); string moved = string.Join("; ", own.SelectMany(v => new[] { v + by - 360, v + by, v + by + 360 }).Where(v => v >= low && v <= high)); if (moved != "" && shift.Reply.Judge(moved).Is == Judged.Wrong) { shift.Type(moved); Is(shift.Codes[0] == "follow-through", at + moved); used++; }
            }
            Is(used > 20, $"only {used} answers followed");
        });
        // ---- exam-trig-tower-letters: every formula is compared with a figure of points in space that is made from the given angles
        yield return ("exam-trig-tower-letters: the formulas agree with the points in the scene", () =>
        {
            const double D = Math.PI / 180;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-tower-letters", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; int r = (int)NumbersList(e.Problem[2])[0]; Is(r == 30 || r == 60, at + "R"); b.Wait(0.02);
                double x0 = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "x").Value; Is(x0 == 50, at + "x");
                foreach (var (x, y, t) in new[] { (40, 65, 30), (50, 45, 60), (65, 55, 45) })
                {
                    b.Set("x", x == 50 ? 55 : x).Set("y", y).Set("theta", t); double xs = x == 50 ? 55 : x; b.Wait(0.02); var p = Points3(b); V3 T = p["T"], M = p["M"], P = p["P"], Q = p["Q"], R = p["R"];
                    Is(new[] { M, P, Q, R }.All(v => Math.Abs(v.Y) < 1e-9) && Math.Abs(T.X) + Math.Abs(T.Z) < 1e-9, at + "level ground and a vertical mast"); Close(At(M, P, Q), xs, 1e-6, at + "x"); Close(At(M, Q, R), t, 1e-6, at + "theta"); Close(At(M, R, Q), r, 1e-6, at + "R"); Close((M - P).Length, (M - Q).Length, 1e-9, at + "MP = MQ"); Close(At(new V3(Q.X, T.Y, Q.Z), T, Q), y, 1e-6, at + "the angle of depression");
                    double h = T.Y; double Of(string text) => Expr.Read(text).At(n => n == "h" ? h : n == "x" ? xs : n == "y" ? y : n == "θ" ? t : throw new Exception(n)); string Goal(Question q) => Notation.Split(q.Ask).First(s => s.Contains(" = ")).Split(new[] { " = " }, StringSplitOptions.None)[1];
                    Close(Of(b.Q("A length on the ground from a vertical triangle").Reply.Model), (M - Q).Length, 1e-9, at + "MQ"); Close(Of(Goal(e.Questions[1])), (P - Q).Length, 1e-9, at + "PQ"); Close(Of(b.Q("An area in letters").Reply.Model), V3.Cross(P - M, Q - M).Length / 2, 1e-9, at + "the area"); Close(Of(Goal(e.Questions[3])), (Q - R).Length, 1e-9, at + "QR");
                    // Every line in the solution is true in the scene, and the extra lines are false.
                    double Letters(string text) { foreach (var (n, v) in new[] { ("MQ", (M - Q).Length), ("PQ", (P - Q).Length) }) text = text.Replace("2" + n, "2 * " + n).Replace(n, "(" + v.ToString("0.############", System.Globalization.CultureInfo.InvariantCulture) + ")"); return Of(text); }
                    bool True(string line) { var parts = Notation.Split(line).Last(s => s.Contains(" = ")).Split(new[] { " = " }, StringSplitOptions.None); return parts.All(s => Math.Abs(Letters(s) - Letters(parts[0])) < 1e-6); }
                    var steps = e.Questions[1].Steps; Is(steps.Lines.Skip(1).All(True) && !steps.Extra.Any(True), at + "the lines of 1.2");
                    var gaps = e.Questions[3].Gaps.All; string sinM = Math.Sin(At(Q, M, R) * D).ToString("0.############", System.Globalization.CultureInfo.InvariantCulture); bool Fits(string option, double value) => Math.Abs(Of(option.Trim('`')) - value) < 1e-6; for (int g = 0; g < 5; g++) if (g != 1) for (int i = 0; i < 3; i++) if (!(Math.Abs(At(Q, M, R) - 90) < 1 || g == 4 && t == 45 || g > 1 && Math.Abs(t - (90 - 2 * r)) < 1)) Is(Fits(gaps[g].Options[i], g == 0 ? At(Q, M, R) : double.Parse(sinM, System.Globalization.CultureInfo.InvariantCulture)) == (i == gaps[g].Right), $"{at}gap {g}: {gaps[g].Options[i]} at theta = {t}");
                }
                // The numbers: turn P around the mast until PQ is right. Heron gives the area of the cloth.
                var angle = b.Q("An angle from the formula"); var n = NumbersList(angle.Ask.Substring(angle.Ask.IndexOf("given that"))); double hn = n[0], yn = n[1], pq = n[2], foot = 0; { double lo = 0.1, hi = 50; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (Math.Atan2(hn, m) / D > yn) lo = m; else hi = m; } foot = lo; }
                double open = 0, wide = 180; for (int i = 0; i < 60; i++) { double m = (open + wide) / 2; if ((new V3(foot, 0, 0) - new V3(foot * Math.Cos(m * D), 0, foot * Math.Sin(m * D))).Length < pq) open = m; else wide = m; }
                V3 q1 = new V3(foot, 0, 0), p1 = new V3(foot * Math.Cos(open * D), 0, foot * Math.Sin(open * D)), t1 = V3.Up * hn; Is(angle.Reply.Judge(Quest.Text.Num(At(V3.Zero, p1, q1), 2)).Is == Judged.Right, $"{at}x is {At(V3.Zero, p1, q1)}, not {angle.Reply.Model}");
                double u = (t1 - q1).Length, v2 = (t1 - p1).Length, s2 = (u + v2 + pq) / 2, area = Math.Sqrt(s2 * (s2 - u) * (s2 - v2) * (s2 - pq)); var cloth = b.Q("The area of a sloping triangle"); Is(cloth.Reply.Judge(Quest.Text.Num(area, 1)).Is == Judged.Right, $"{at}the cloth is {area}, not {cloth.Reply.Model}"); Is(cloth.Ask.Contains(angle.Ask.Split("given that ")[1].Split('.')[0]), at + "the same numbers");
                // Rounded values on the way, as a learner writes them down.
                double tq = Math.Round(u, 2, MidpointRounding.AwayFromZero), h2 = Math.Round(Math.Sqrt(tq * tq - pq * pq / 4), 2, MidpointRounding.AwayFromZero); Is(cloth.Reply.Judge(Quest.Text.Num(pq * h2 / 2, 1)).Is == Judged.Right, at + "rounded on the way"); Is(cloth.Reply.Judge(Quest.Text.Num(area + 0.3, 1)).Is == Judged.Wrong, at + "too far away");
                foreach (var q in e.Questions) Bench.Answer(q); Is(e.Total == 20 && e.Percent == 100, $"{at}{e.Got} of {e.Total}"); cloth.Prove(); b.Wait(0.02); var end = Points3(b); Close((end["P"] - end["Q"]).Length * 2, pq, 1e-9, at + "PQ in the scene"); Close(end["T"].Y * 2, hn, 1e-9, at + "h in the scene");
                b.Set("x", 65).Set("y", 45).Set("theta", 30); foreach (var (name, line) in new[] { ("PQ", "P"), ("QR", "R") }) { b.Pick("view", name == "PQ" ? "Straight at `tri MPQ` (on the ground)" : "Straight at `tri MQR` (on the ground)").Wait(0.02); var f = e.Formula(); Close(NumbersList(f.Substring(f.LastIndexOf('=')))[0], NumbersList(b.Read(name))[0], 0.0051, at + f); }
            }
        });
        yield return ("exam-trig-tower-letters: names stay apart in every view, and each triangle is seen straight on", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-trig-tower-letters", seed); var e = (ExamProblem)b.E; Straight3(b, $"seed {seed}: ");
                foreach (var q in e.Questions) { q.Show(); Apart(b, $"seed {seed}: {q.Number} Show: "); Bench.Answer(q); q.Prove(); Apart(b, $"seed {seed}: {q.Number} Prove: "); }
                Straight3(b, $"seed {seed}, at the end: "); foreach (int x in new[] { 40, 65 }) foreach (int y in new[] { 45, 65 }) foreach (int t in new[] { 30, 60 }) { b.Set("x", x).Set("y", y).Set("theta", t); Straight3(b, $"seed {seed}, {x} {y} {t}: "); }
            }
        });
        yield return ("exam-trig-tower-letters: other forms are right, and an own wrong length still earns the area", () =>
        {
            var b = new Bench("exam-trig-tower-letters", 2); var q1 = b.Q("A length on the ground from a vertical triangle"); var q3 = b.Q("An area in letters"); foreach (var t in new[] { "MQ = h/tan(y)", "(h cos y)/(sin y)", "h tan(90° - y)" }) Is(q1.Reply.Judge(t).Is == Judged.Right, t);
            foreach (var t in new[] { "1/2 (h/(tan y))^2 sin(2x)", "(h^2 sin x cos x)/(tan^2 y)", "h² sin 2x/(2 tan² y)", "(h^2 sin(180° - 2x))/(2 tan^2 y)" }) Is(q3.Reply.Judge(t).Is == Judged.Right, t); Is(q3.Reply.Judge("1/2 h^2 sin 2x").Is == Judged.Wrong, "no tan");
            q1.Type("h tan y"); Is(q1.Codes[0] == "tan-upside-down", q1.Codes[0]); q1.Type("h tan y"); q3.Type("1/2 h^2 tan^2 y sin 2x"); Is(q3.Got == 3 && q3.Codes[0] == "follow-through", q3.Feedback);
        });
        // ---- exam-trig-net-stage: the figure is built from the words of the problem with searches, and then measured
        yield return ("exam-trig-net-stage: the answers agree with a figure that is built from the problem", () =>
        {
            const double D = Math.PI / 180; static bool Ok(Question q, double v) => q.Reply.Judge(Quest.Text.Num(v, 2)).Is == Judged.Right; static double Two(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero); int early = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-net-stage", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var one = NumbersList(e.Problem[1]); double area = one[0], times = one[1], atK = NumbersList(e.Problem[2])[0]; var three = NumbersList(e.Problem[3]); double atC = three[0], bl = three[1];
                double lo = 0, hi = 50; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (m * m * times < area) lo = m; else hi = m; } double ab = lo, bc = times * ab;
                // K turns around B, on the circle through C, until it sees BC at the given angle.
                V3 B = V3.Zero, C = new V3(bc, 0, 0), A = V3.Up * ab, D4 = C + A, K = B; lo = 1; hi = 179; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; K = new V3(bc * Math.Cos(m * D), 0, -bc * Math.Sin(m * D)); if (At(B, K, C) > atK) lo = m; else hi = m; }
                V3 way = new V3(-Math.Cos(atC * D), 0, -Math.Sin(atC * D)); lo = 0; hi = 50; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if ((C + way * m - B).Length < bl) lo = m; else hi = m; } double cl = lo; Close(At(B, C, C + way * cl), atC, 1e-6, at + "C"); Is((C - B).Length < bl, at + "only one place for L");
                Question q2 = b.Q("A side from an area and a ratio"), q3 = b.Q("Pythagoras in a vertical triangle"), q4 = b.Q("The sine rule on the ground"), q5 = b.Q("An angle in a sloping triangle"), q6 = b.Q("A quadratic equation from the cosine rule");
                Is(q2.Reply.Judge(Quest.Text.Num(ab, 2)).Is == Judged.Right && q2.Reply.Judge($"{Exact.Num(Math.Round(ab, 3), 2)}").Is == Judged.Right, $"{at}AB {ab} {q2.Reply.Model}"); Is(Ok(q3, (A - C).Length), $"{at}AC {q3.Reply.Model}"); Is(Ok(q4, (K - C).Length), $"{at}KC {(K - C).Length} {q4.Reply.Model}"); Is(Ok(q5, At(K, A, C)), $"{at}KAC {At(K, A, C)} {q5.Reply.Model}"); Is(Ok(q6, cl), $"{at}CL {cl} {q6.Reply.Model}"); Is(q6.Ask.Contains($"= {atC}°") && NumbersList(q6.Ask.Split("BL")[1])[0] == bl, at + q6.Ask);
                // The angle with lengths that are rounded on the way, as a learner writes them down.
                double r1 = Two((A - C).Length), r2 = Two((K - C).Length), early5 = Math.Acos((2 * r1 * r1 - r2 * r2) / (2 * r1 * r1)) / D; Is(Ok(q5, early5), at + "rounded on the way"); if (Two(early5) != Two(At(K, A, C))) early++; Is(!Ok(q5, At(K, A, C) + 0.12), at + "too far away");
                // The proof: every right option is true in this figure with KE perpendicular to BC, and the others are false.
                double k = bc, c = bc, side = (K - C).Length, be = K.X, ke = -K.Z; double Of(string s) => Expr.Read(s.Trim('`').Replace("BE", $"({be.ToString("0.############", System.Globalization.CultureInfo.InvariantCulture)})")).At(n => n == "k" ? k : n == "c" ? c : n == "b" ? side : At(K, B, C)); var gaps = e.Questions[0].Gaps.All; double[] value = { 0, ke * ke, bc - be, side * side, be };
                Is(At(K, B, C) < 89 && At(K, C, B) < 89 && atK < 89, at + "acute"); foreach (int g in new[] { 1, 2, 3 }) for (int i = 0; i < 3; i++) Is(Math.Abs(Of(gaps[g].Options[i]) - value[g]) < 1e-6 == (i == gaps[g].Right), $"{at}{gaps[g].Options[i]}"); Close(Of(gaps[4].Options[gaps[4].Right]), be, 1e-6, at + "BE"); Is(gaps[4].Options[gaps[4].Right].Contains("c cos"), at + "BE in the triangle BKE"); Close(Of("c^2 + k^2 - 2 c k cos B"), side * side, 1e-6, at + "the cosine rule");
                // The scene has the same figure.
                b.Wait(0.02); var p = Points3(b); double Far(string s) => (p[$"{s[0]}"] - p[$"{s[1]}"]).Length * 2; foreach (var (name, v) in new[] { ("AB", ab), ("BC", bc), ("CD", ab), ("AD", bc), ("AC", (A - C).Length), ("AK", (A - K).Length), ("BK", bc), ("CK", side) }) Close(Far(name), v, 1e-6, at + name + " in the scene"); Close(At(p["K"], p["A"], p["C"]), At(K, A, C), 1e-6, at + "KAC in the scene"); Close(At(p["B"], p["C"], p["L"]), atC, 1e-6, at + "BCL in the scene"); Close(At(p["K"], p["E"], p["C"]), 90, 1e-6, at + "E"); Is("BCKL".All(n => Math.Abs(p[$"{n}"].Y) < 1e-9), at + "level ground");
                b.Pick("view", "Straight at `tri BCL` (on the ground)"); if (seed <= 40) for (double w = 2; w <= 9; w += 0.5) { b.Set("walk", w).Wait(0.02); p = Points3(b); Is(Math.Abs(Far("BL") - bl) > 0.02, at + "the slider doesn't give the answer"); }
                foreach (var q in e.Questions) Bench.Answer(q); Is(e.Total == 20 && e.Percent == 100, $"{at}{e.Got} of {e.Total}"); q6.Prove(); b.Wait(0.02); p = Points3(b); Close(Far("BL"), bl, 1e-6, at + "BL at the end"); Close(Far("CL"), cl, 1e-6, at + "CL at the end");
            }
            Is(early > 5, $"{early} sets where the rounded values give another last digit");
        });
        yield return ("exam-trig-net-stage: names stay apart in every view, and each face is seen straight on", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-trig-net-stage", seed); var e = (ExamProblem)b.E; Straight3(b, $"seed {seed}: "); foreach (var q in e.Questions) { q.Show(); Apart(b, $"seed {seed}: {q.Number} Show: "); Bench.Answer(q); q.Prove(); Apart(b, $"seed {seed}: {q.Number} Prove: "); }
                Straight3(b, $"seed {seed}, at the end: "); foreach (double w in new[] { 2.0, 9 }) { b.Set("walk", w); Straight3(b, $"seed {seed}, {w} m: "); }
            }
        });
        yield return ("exam-trig-net-stage: marks for going on with an own wrong height or length", () =>
        {
            const double D = Math.PI / 180;
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-net-stage", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var q = e.Questions; double times = NumbersList(e.Problem[1])[1], atK = NumbersList(e.Problem[2])[0], atC = NumbersList(e.Problem[3])[0], bl = NumbersList(e.Problem[3])[1];
                void Mine(Question x, double v) { string s = Quest.Text.Num(v, 2); x.Type(s); if (!x.Closed) x.Type(s); }
                double h = Expr.Read(q[1].Reply.Model).Value - 0.3, w = times * h; Mine(q[1], h); Is(q[1].Missed, at + "AB is wrong"); double ac = Math.Round(Math.Sqrt(h * h + w * w), 2); Mine(q[2], ac); Is(q[2].Got == 2 && q[2].Codes[0] == "follow-through", $"{at}AC follows"); double kc = Math.Round(w * Math.Sin((180 - 2 * atK) * D) / Math.Sin(atK * D), 2); Mine(q[3], kc); Is(q[3].Got == 3, at + "KC follows");
                double ak = Math.Sqrt(h * h + w * w), angle = Math.Acos((ak * ak + ac * ac - kc * kc) / (2 * ak * ac)) / D; Mine(q[4], angle); Is(q[4].Got == 4, $"{at}the angle follows: {angle} {q[4].Feedback}"); double lo = 0, hi = 50; for (int i = 0; i < 60; i++) { double m = (lo + hi) / 2; if (Math.Sqrt(w * w + m * m - 2 * w * m * Math.Cos(atC * D)) < bl) lo = m; else hi = m; } Mine(q[5], lo); Is(q[5].Got == 4, $"{at}CL follows: {lo} {q[5].Feedback}");
                b = new Bench("exam-trig-net-stage", seed); q = b.E.Questions; kc = Expr.Read(q[3].Reply.Model).Value + 0.5; Mine(q[3], kc); ak = Expr.Read(q[2].Reply.Model).Value; angle = Math.Acos(1 - kc * kc / (2 * ak * ak)) / D; if (Math.Abs(angle - Expr.Read(q[4].Reply.Model).Value) > 0.2 && !new[] { angle }.Any(double.IsNaN)) { var exact = Math.Sqrt(Math.Pow(NumbersList(((ExamProblem)b.E).Problem[1])[0] / times, 1) * (1 + times * times)); Mine(q[4], Math.Acos(1 - kc * kc / (2 * exact * exact)) / D); Is(q[4].Got == 4, $"{at}only KC was wrong: {q[4].Feedback}"); }
            }
        });
        yield return ("exam-trig-conditions: a search finds every answer, and the balls and the light in the scene agree", () =>
        {
            const double rad = Math.PI / 180; var inv = System.Globalization.CultureInfo.InvariantCulture; var kinds = new HashSet<string>(); double Num1(string v) => double.Parse(v.Replace(',', '.').Replace('−', '-'), inv);
            // The angles from 0° to 360° of a general solution, from its text.
            List<double> Turn(string model) => model.Split(new[] { " or " }, StringSplitOptions.None).SelectMany(part => { var m = Regex.Matches(part, @"-?\d+(,\d+)?"); return Enumerable.Range(-3, 7).Select(i => Num1(m[0].Value) + i * Num1(m[1].Value)); }).Where(v => v >= 0 && v < 360).OrderBy(v => v).ToList();
            void Same(List<double> found, List<double> said, string at) => Is(found.Count == said.Count && found.Zip(said, (u, v) => Math.Abs(u - v)).All(g => g < 0.0051), $"{at}: {string.Join(" ", found)} and {string.Join(" ", said)}");
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-trig-conditions", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Is(e.Questions.Sum(x => x.Marks) == 22 && e.Questions.Where(x => x.Level == 1).Sum(x => x.Marks) == 5, at + "marks");
                foreach (var x in e.Questions.Where(x => x.Reply != null)) foreach (var s in x.Slips) Is(x.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}{x.Number} {s.Code}: {s.Typed()}");
                // 1.1 to 1.4, from the two formulas in the problem.
                var words = Notation.Split(e.Problem[1]); var f = Expr.Read(words.First(w => w.StartsWith("f(x)")).Split('=')[1]); var g = Expr.Read(words.First(w => w.StartsWith("g(x)")).Split('=')[1]); double F(double t) => f.At(_ => t); double PQ(double t) => F(t) - g.At(_ => t);
                var degrees = Enumerable.Range(0, 361).ToArray(); double least = degrees.Min(t => F(t)), most = degrees.Max(t => F(t)); Is(b.Q("Range of a trigonometric function").Reply.Judge($"[{least:0};{most:0}]").Is == Judged.Right, at + "range"); Is(degrees.All(t => Math.Abs(F(t + 180) - F(t)) < 1e-9) && Math.Abs(F(90) - F(0)) > 1, at + "period"); Is(degrees.Min(t => PQ(t)) > 0.9, at + "Q is always below P");
                var length = b.Q("Vertical distance between two graphs"); Close(Expr.Read(length.Reply.Model).Value, PQ(double.Parse(Regex.Match(length.Ask, @"(\d+)°").Groups[1].Value)), 1e-9, at + "PQ");
                var top = b.Q("Where the distance between two trigonometric graphs is greatest"); var ends = Regex.Matches(top.Ask, @"\d+(?=°)"); double lo = double.Parse(ends[0].Value), hi = double.Parse(ends[1].Value), best = lo; for (double t = lo; t <= hi; t += 0.01) if (PQ(t) > PQ(best)) best = t;
                Is(best > lo + 1 && best < hi - 1, at + "the longest cord is inside the interval"); Close(Num1(top.Reply.Model), best, 0.02, at + "the longest cord"); kinds.Add("PQ" + (words.First(w => w.StartsWith("g(x)")).Contains("sin") ? "sin" : "cos") + lo + hi);
                // 1.5: the equation, all its solutions, and those with cos x < 0.
                var only = b.Q("Show that there is only one solution"); var parts = Notation.Split(only.Ask); var two = parts[1].Split('=').Select(Expr.Read).ToArray(); var found = AnglesWhere(t => Math.Cos(t * rad) * (two[0].At(_ => t) - two[1].At(_ => t)), -0.13, 360.2); Is(found.Count == 2, at + parts[1]);
                double sin = Expr.Read(parts[3].Split('=')[1]).Value; Is(found.All(t => Math.Abs(Math.Sin(t * rad) - sin) < 1e-6), at + parts[3]); bool Fits(string line) { var p = Notation.Split(line)[1].Split('=').Select(Expr.Read).ToArray(); return found.All(t => Math.Abs(p[0].At(_ => t) - p[1].At(_ => t)) < 1e-5); }
                foreach (var x in only.Steps.Lines.Take(5)) Is(Fits(x), at + x); Is(!Fits(only.Steps.Extra[0]), at + only.Steps.Extra[0]); Is(only.Steps.Lines[5].Contains(parts[3]) && only.Steps.Lines[6].Contains(parts[3]) && !only.Steps.Extra[1].Contains(parts[3]), at + "the last lines"); kinds.Add("light" + parts[1]);
                var general = b.Q("General solution with a condition"); Same(found.Where(t => Math.Cos(t * rad) < 0).ToList(), Turn(general.Reply.Model), at + general.Reply.Model);
                // 1.6: every angle where three equal steps are possible, without those where all the steps are 0.
                var line = b.Q("Group four terms, and then use tan"); var three = Notation.Split(line.Ask).Where((_, i) => i == 1 || i == 3 || i == 5).Select(Expr.Read).ToArray(); double T(int i, double t) => three[i].At(_ => t); var steps = AnglesWhere(t => T(0, t) + T(2, t) - 2 * T(1, t), -0.13, 360.1);
                var some = steps.Where(t => Math.Abs(T(1, t) - T(0, t)) > 1e-3).ToList(); Is(steps.Count == 2 && some.Count == 2, $"{at}{steps.Count} and {some.Count}"); var flat = degrees.Take(360).Where(t => Math.Abs(T(0, t) + T(2, t) - 2 * T(1, t)) < 1e-9).ToArray(); Is(flat.Length == 1 && Enumerable.Range(0, 3).All(i => Math.Abs(T(i, flat[0])) < 1e-9) && line.Slips[0].Typed().StartsWith($"x = {flat[0]}°"), at + "the level stick"); Same(some, Turn(line.Reply.Model), at + line.Reply.Model); kinds.Add("three" + Notation.Split(line.Ask)[1] + Notation.Split(line.Ask)[3]);
                foreach (var t in some) { double d = T(1, t) - T(0, t); Close(T(2, t) - T(1, t), d, 1e-6, at + "equal steps"); }
                if (seed > 40) continue;
                // The scene. Balls and light are measured where they are drawn.
                Prop[] Balls() => e.Scene.Props.Where(x => x.Model.Name == "TrigonometryArtBall" && x.Visible).ToArray(); double High(int i) => Balls()[i].At.Y - 3.9;
                b.Pick("work", "Two balls").Set("turn", 40).Wait(4); double a1 = High(0) - High(1); b.Set("turn", 200).Wait(4); double a2 = High(0) - High(1); Close(a1 / a2, PQ(40) / PQ(200), 1e-6, at + "the cord in the scene");
                b.Pick("work", "The light"); top.Show(); only.Show(); b.Wait(4); var lamp = e.Scene.Props.First(x => x.Model.Name == "TrigonometryArtLight"); var wall = e.Scene.Props.First(x => x.Model.Name == "TrigonometryArtWall");
                double Apart(double t) { b.Set("turn", t).Wait(4); return (wall.At.X - lamp.At.X) * Math.Tan(lamp["Bar"].Turn.Z * rad) - High(0); } double before = Apart(Turn(general.Reply.Model)[0] - 3), after = Apart(Turn(general.Reply.Model)[0] + 3); Is(before * after < 0, at + "the light passes the ball");
                b.Pick("work", "Three balls"); double Bend(double t) { b.Set("turn", t).Wait(4); return High(0) + High(2) - 2 * High(1); } Is(Balls().Length == 3 || Bend(10) is var _ && Balls().Length == 3, at + "three balls"); foreach (var t in some) Is(Bend(t - 3) * Bend(t + 3) < 0, at + "the stick passes the middle ball"); Close(Balls()[1].At.X * 2, Balls()[0].At.X + Balls()[2].At.X, 1e-9, at + "equal distances");
                foreach (var x in e.Questions.Skip(3)) { x.Show(); double now = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "turn").Value; Is(new[] { best }.Concat(found).Concat(some).Where((_, i) => x.Number == "1.4" ? i == 0 : x.Number == "1.6" ? i > 2 : i == 1 || i == 2).Min(t => Math.Abs(t - now)) > 5, $"{at}{x.Number}: Show at {now}"); }
            }
            Is(kinds.Count(x => x.StartsWith("PQ")) == 5 && kinds.Count(x => x.StartsWith("light")) == 8 && kinds.Count(x => x.StartsWith("three")) >= 40, $"{kinds.Count} different questions");
        });
        yield return ("exam-trig-conditions: other forms are right", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-trig-conditions", seed); string at = $"seed {seed}: "; var general = b.Q("General solution with a condition").Reply; var line = b.Q("Group four terms, and then use tan").Reply; var inv = System.Globalization.CultureInfo.InvariantCulture; double First(Reply r) => double.Parse(Regex.Match(r.Model, @"\d+,\d+").Value.Replace(',', '.'), inv); string Two(double v) => v.ToString("0.00", inv).Replace('.', ',').Replace('-', '−');
                double t = First(line); Is(line.Judge($"x = {Two(t)}° + k·360° or x = {Two(t + 180)}° + k·360°, k ∈ ℤ").Is == Judged.Right, at + "two parts of 360°"); Is(line.Judge($"x = {Two(t - 180)}° + k·180°").Is == Judged.Right, at + "a negative angle"); Is(general.Judge($"{Two(First(general))}° + 360°k").Is == Judged.Right, at + "k behind"); Is(general.Judge($"x = {Two(First(general) - 360)}° + k·360°, k ∈ ℤ").Is == Judged.Right, at + "a negative angle");
                var range = b.Q("Range of a trigonometric function").Reply; var n = Regex.Matches(range.Model, @"-?\d+"); Is(range.Judge($"y ∈ [{n[0].Value} ; {n[1].Value}]").Is == Judged.Right && range.Judge($"{n[1].Value} ≥ y ≥ {n[0].Value}").Is == Judged.Right, at + "range"); var top = b.Q("Where the distance between two trigonometric graphs is greatest").Reply; Is(top.Judge("x = " + top.Model + "°").Is == Judged.Right, at + "with x = and °");
            }
        });
    }

    /// <summary>The places in the scene of the letters of a figure in three dimensions: the dots, in the order in which their names were made.</summary>
    static Dictionary<string, V3> Points3(Bench b)
    {
        var solid = b.E.GetType().GetField("solid", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E); var at = (Dictionary<char, V3>)solid.GetType().GetField("At").GetValue(solid); var dots = b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == "0F172A" && at.Values.Any(v => (v - s.At).Length < 1e-9)).Select(s => s.At).ToList();
        Is(b.E.Scene.Signs.Where(s => s.Visible && s.Text.Length == 1).Select(s => s.Text[0]).All(c => dots.Any(d => (d - at[c]).Length < 1e-9)), "every letter has a dot"); return at.ToDictionary(p => p.Key.ToString(), p => p.Value);
    }
    /// <summary>Looks at the whole figure and then straight at each face. The camera must look along the normal, and the kind of the face must be true.</summary>
    static void Straight3(Bench b, string what)
    {
        var view = b.E.Controls.OfType<LabChoice>().First(c => c.Id == "view"); foreach (string option in view.Options)
        {
            b.Pick("view", option); Apart(b, what + option + ": "); if (option == view.Options[0]) continue; var p = Points3(b); string face = Regex.Match(option, "[A-Z]{3,4}").Value; V3 normal = V3.Cross(p[$"{face[1]}"] - p[$"{face[0]}"], p[$"{face[2]}"] - p[$"{face[0]}"]).Unit; var s = b.E.Scene;
            Close(Math.Abs(V3.Dot(new V3(0, 0, 1).Turned(new V3(s.Pitch, -s.Yaw, 0)), normal)), 1, 1e-6, what + option); double tilt = Math.Abs(normal.Y); Is(option.Contains("(vertical)") ? tilt < 1e-9 : option.Contains("ground") ? tilt > 1 - 1e-9 : option.Contains("(sloping)") && tilt > 0.05 && tilt < 0.99, $"{what}{option}: {tilt}");
        }
        b.Pick("view", view.Options[0]);
    }

    /// <summary>The limits of the last interval in a text, such as x elem [-90° ; 180°].</summary>
    static (double low, double high) Limits(string text) { var m = Regex.Match(text, @"x elem \[(-?\d+)° ; (-?\d+)°\]", RegexOptions.RightToLeft); return (double.Parse(m.Groups[1].Value), double.Parse(m.Groups[2].Value)); }
    /// <summary>How far a graph moves, from the words: 30° to the left is -30.</summary>
    static double Moves(string text) { var m = Regex.Match(text, @"(\d+)° to the (left|right)"); return double.Parse(m.Groups[1].Value) * (m.Groups[2].Value == "left" ? -1 : 1); }
    static bool Holds(double y, string sign, double than) => Expr.Real(y) && (Math.Abs(y - than) < 1e-9 ? sign.EndsWith("=") : sign[0] == '>' ? y > than : y < than);
    /// <summary>At every quarter of a degree in the interval, a statement is true if and only if the answer has this angle in it.</summary>
    static bool Same(string answer, double low, double high, Func<double, bool> says, string what)
    {
        var parts = Regex.Matches(answer, @"(-?\d+)° (<=?) x (<=?) (-?\d+)°").Cast<Match>().Select(m => (a: double.Parse(m.Groups[1].Value), with: m.Groups[2].Value == "<=", to: m.Groups[3].Value == "<=", b: double.Parse(m.Groups[4].Value))).ToArray(); Is(parts.Length > 0, what + " " + answer);
        for (double v = low; v <= high; v += 0.25) { bool inside = parts.Any(p => (v > p.a || p.with && v == p.a) && (v < p.b || p.to && v == p.b)); Is(inside == says(v), $"{what} {answer} at {v}°"); }
        return parts.All(p => p.a >= low && p.b <= high);
    }
}
