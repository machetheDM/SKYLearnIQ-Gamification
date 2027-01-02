using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static double[] Numbers(string s) => Regex.Matches(s.Replace("−", "-"), @"-?\d+(\.\d+)?").Select(m => double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
    static string MathWith(string ask, string sign) => Notation.Split(ask).Where((t, i) => i % 2 == 1 && t.Contains(sign)).Last();

    public static IEnumerable<(string, Action)> Grade10Equations()
    {
        yield return ("taxi-fare-equations: each round takes only the trip where both fares are the same", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("taxi-fare-equations", seed);
                for (int round = 0; round < 3; round++)
                {
                    int before = b.E.Table.Rows.Count, hits = 0;
                    for (int v = 0; v <= 20 && b.E.Table.Rows.Count == before; v++) { b.Set("x", v); b.Wait(0.05); b.E.Record(); if (b.E.Table.Rows.Count > before) hits++; }
                    Is(hits == 1, $"seed {seed}: round {round + 1} is recorded at one trip");
                    var r = b.E.Table.Rows.Last(); double trip = r[3].Number, fare = r[4].Number; var a = Numbers(r[1].Text); var c = Numbers(r[2].Text);
                    Close(a[0] * trip + a[1], fare, 1e-9, "company A's fare"); Close(c[0] * trip + c[1], fare, 1e-9, "company B's fare"); Is(a[0] != c[0], "the lines are not parallel");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, "three rounds");
            }
        });
        yield return ("taxi-fare-equations: every answer solves its equation, and every slip is marked wrong", () =>
        {
            var rnd = new Random(3);
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("taxi-fare-equations", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply.Model != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                // equations in x: the roots make both sides equal
                foreach (var c in new[] { "A linear equation with fractions", "A quadratic equation by factors", "An exponential equation", "A rational exponent" })
                {
                    var q = b.Q(c); var sides = MathWith(q.Ask, "=").Split('='); Expr l = Expr.Read(sides[0]), r = Expr.Read(sides[1]);
                    foreach (var x in Numbers(q.Reply.Model)) Close(l.At(_ => x), r.At(_ => x), 1e-6 * Math.Max(1, Math.Abs(r.At(_ => x))), at + c + " at x = " + x);
                }
                { var q = b.Q("A quadratic equation by factors"); Is(Numbers(q.Reply.Model).Length == 2, at + "two roots"); }
                // change the subject: x = g(y) undoes y = f(x)
                {
                    var q = b.Q("Change the subject"); var f = Expr.Read(MathWith(q.Ask, "=").Split('=')[1]); var g = Expr.Read(q.Reply.Model.Split('=')[1]);
                    for (int i = 0; i < 5; i++) { double y = rnd.NextDouble() * 50 - 10; double x = g.At(_ => y); Close(f.At(_ => x), y, 1e-9, at + "the formula undone"); }
                }
                // two equations at once: the point is on both lines, and A is cheaper before it
                {
                    var q = b.Q("Two equations at once"); var lines = Notation.Split(q.Ask).Where((t, i) => i % 2 == 1 && t.StartsWith("y =")).Select(t => Expr.Read(t.Substring(3))).ToArray(); Is(lines.Length == 2, at + "two lines");
                    var p = Numbers(q.Reply.Model); foreach (var line in lines) Close(line.At(_ => p[0]), p[1], 1e-9, at + "the point is on the line");
                    var less = b.Q("When is company A cheaper"); double meet = Numbers(less.Reply.Model)[0]; Close(meet, p[0], 1e-9, at + "the same trip");
                    Is(lines[0].At(_ => meet - 0.5) < lines[1].At(_ => meet - 0.5) && lines[0].At(_ => meet + 0.5) > lines[1].At(_ => meet + 0.5), at + "A is cheaper only for shorter trips");
                }
                // the inequality with a negative number: true just below the answer, false just above
                {
                    var q = b.Q("An inequality with a negative number"); var sides = MathWith(q.Ask, ">").Split('>'); Expr l = Expr.Read(sides[0]), r = Expr.Read(sides[1]); double end = Numbers(q.Reply.Model)[0];
                    Is(l.At(_ => end - 0.25) > r.At(_ => end - 0.25) && !(l.At(_ => end + 0.25) > r.At(_ => end + 0.25)), at + "the inequality turns around at " + end);
                    Is(q.Reply.Judge($"x < {end}").Is == Judged.Right && q.Reply.Judge($"x ∈ (−∞ ; {end})").Is == Judged.Right && q.Reply.Judge($"x > {end}").Is == Judged.Wrong, at + "the sign must turn around");
                }
                // count the integers by trying them all
                {
                    var q = b.Q("Count the integers"); var m = Regex.Match(MathWith(q.Ask, "<=").Replace("−", "-"), @"^(-?\d+) <= (.+) < (-?\d+)$"); Is(m.Success, at + "the double inequality");
                    var middle = Expr.Read(m.Groups[2].Value); int lo = int.Parse(m.Groups[1].Value), hi = int.Parse(m.Groups[3].Value);
                    int count = Enumerable.Range(-50, 101).Count(v => { double t = middle.At(_ => v); return lo <= t && t < hi; }); Is(count.ToString() == q.Reply.Model, at + "the count");
                }
            }
        });
    }
}
