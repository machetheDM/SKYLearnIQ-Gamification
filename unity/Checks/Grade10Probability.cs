// Tests of the Grade 10 Probability activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Probability()
    {
        yield return ("tuck-shop-venn: a survey is recorded only when the diagram fits it, and the parts add up", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("tuck-shop-venn", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    // read the survey from the message, as a learner would
                    var n = NumbersList(b.E.Message.Substring(b.E.Message.IndexOf(':') + 1)); int all = (int)n[0], onlyC, both, onlyJ, neither;
                    if (round == 0) { both = (int)n[3]; onlyC = (int)n[1] - both; onlyJ = (int)n[2] - both; neither = all - onlyC - both - onlyJ; }
                    else if (round == 1) { both = 0; onlyC = (int)n[1]; onlyJ = (int)n[2]; neither = all - onlyC - onlyJ; }
                    else { onlyC = (int)n[1]; onlyJ = (int)n[2]; neither = (int)n[3]; both = all - onlyC - onlyJ - neither; }
                    Is(new[] { onlyC, both, onlyJ, neither }.All(v => v >= 0), at + "a survey that fits");
                    b.Set("onlyc", onlyC).Set("both", both + 1).Set("onlyj", onlyJ).Set("neither", neither); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, at + "not with a wrong middle");
                    b.Set("both", both); b.Record(); var r = b.E.Table.Rows.Last(); Is(r[5].Text == $"{onlyC + both + onlyJ}/{all}", at + "P(C or J) from the parts");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three surveys");
            }
        });
        yield return ("tuck-shop-venn: the answers agree with the rules of probability, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("tuck-shop-venn", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                { var n = N("The addition rule"); Close(Answer("The addition rule"), n[0] + n[1] - n[2], 1e-9, at + "addition rule"); Is(n[2] <= Math.Min(n[0], n[1]), at + "P(A and B) fits"); }
                { var n = N("The complement of an event"); Close(Answer("The complement of an event"), 1 - n[0], 1e-9, at + "complement"); }
                { var n = N("Mutually exclusive: a missing probability"); double pb = Answer("Mutually exclusive: a missing probability"); Close(n[0] + pb, n[1], 1e-9, at + "mutually exclusive"); Is(pb > 0 && n[1] <= 1, at + "probabilities"); }
                { var n = N("A Venn diagram with an unknown"); double x = Answer("A Venn diagram with an unknown"); Close((n[1] - x) + x + (n[2] - x) + n[3], n[0], 1e-9, at + "the parts add up"); Is(x >= 1 && x < Math.Min(n[1], n[2]), at + "x fits"); }
                {
                    var q = b.Q("The addition rule on cards"); var n = NumbersList(q.Ask); int top = (int)n[1], p = (int)n[2], r = (int)n[3];
                    Close(Answer(q.Concept), Enumerable.Range(1, top).Count(k => k % p == 0 || k % r == 0) / (double)top, 1e-9, at + "count the cards");
                }
                { var q = b.Q("Are the events mutually exclusive?"); bool none = q.Ask.Contains("bought both.") ? false : true; Is(q.Options[q.Right].StartsWith(none ? "Yes" : "No"), at + "mutually exclusive or not"); }
            }
        });
    }
}
