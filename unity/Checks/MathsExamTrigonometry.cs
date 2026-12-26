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
    }
}
