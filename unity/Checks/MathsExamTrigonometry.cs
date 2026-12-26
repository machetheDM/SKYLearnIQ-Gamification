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
    }
}
