// Tests of the Grade 10 Number patterns activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Patterns()
    {
        yield return ("match-patterns: the matches in the scene follow the rule that is recorded, and only that rule is recorded", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
            {
                var b = new Bench("match-patterns", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    // count the matches that the scene draws for stages 1 and 2
                    int Drawn(int n) { b.Set("stage", n); b.Wait(0.05); var things = (System.Collections.IEnumerable)typeof(Plane).GetField("things", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E.Scene.Planes[0]); return things.OfType<Outline>().Count(o => o.Visible && o.Colour == "B45309" && o.Points.Length == 2); }
                    int one = Drawn(1), two = Drawn(2), d = two - one, c = one - d; Is(Drawn(5) == 5 * d + c, at + "linear in the scene");
                    b.Set("a", d).Set("b", c + 1); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, at + "not with a wrong b");
                    b.Set("b", c); b.Record(); var r = b.E.Table.Rows.Last(); Is(r[1].Number == one && r[2].Number == two && r[5].Number == 20 * d + c, at + "the table");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three patterns");
            }
        });
        yield return ("match-patterns: the answers agree with the patterns, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("match-patterns", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                List<double> Terms(string c) => NumbersList(Notation.Split(b.Q(c).Ask).Where((t, i) => i % 2 == 1 && t.Contains(";")).First());
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                { var t = Terms("The next term"); Close(Answer("The next term"), 2 * t[3] - t[2], 1e-9, at + "next term"); }
                { var t = Terms("The general term"); var rule = Expr.Read(b.Q("The general term").Reply.Model.Split('=')[1]); for (int n = 1; n <= 4; n++) Close(rule.At(_ => n), t[n - 1], 1e-9, at + "T_" + n); }
                { var q = b.Q("A stage far away"); var n = NumbersList(q.Ask); double d = n[3] - n[1]; Close(Answer(q.Concept), n[1] + (n[6] - 1) * d, 1e-9, at + "far stage"); }
                { var q = b.Q("Which stage"); var n = NumbersList(q.Ask); Close(n[1] + (Answer(q.Concept) - 1) * n[2], n[3], 1e-9, at + "which stage"); }
                { var t = Terms("The first term larger than a number"); var n = NumbersList(b.Q("The first term larger than a number").Ask); double lim = n.Last(), k = Answer("The first term larger than a number"), d = t[1] - t[0]; Is(t[0] + (k - 1) * d > lim && t[0] + (k - 2) * d <= lim, at + "first past " + lim); }
            }
        });
    }
}
