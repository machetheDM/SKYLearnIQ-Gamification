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
    }
}
