// Tests of the Grade 10 Finance and growth activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Finance()
    {
        yield return ("hire-purchase-shop: a deal is recorded only at the instalment that pays back the loan with its simple interest", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("hire-purchase-shop", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    var n = NumbersList(b.E.Formula().Replace("R", " ")); double price = n[0], deposit = n[1], rate = n[2], years = n[3];
                    double owe = price * (1 - deposit / 100) * (1 + rate / 100 * years), each = owe / (12 * years); Is(Math.Abs(each - Math.Round(each)) < 1e-9, at + "a whole instalment");
                    b.Set("each", each + 1); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, at + "not one rand too much");
                    b.Set("each", each); b.Record(); var r = b.E.Table.Rows.Last(); Close(r[3].Number, owe, 1e-6, at + "owed"); Close(r[5].Number, price * deposit / 100 + owe - price, 1e-6, at + "extra cost");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three deals");
            }
        });
        yield return ("hire-purchase-shop: the answers agree with the formulas, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("hire-purchase-shop", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask.Replace("R", " ").Replace("£", " ").Replace("$", " "));
                { var n = N("The monthly instalment"); double loan = n[0] * (1 - n[1] / 100); Close(Answer("The monthly instalment"), Math.Round(loan * (1 + n[3] / 100 * n[2]) / (12 * n[2]), 2), 0.005, at + "instalment"); }
                { var n = N("How much more than cash"); Close(Answer("How much more than cash"), n[1] + n[2] * n[3] - n[0], 0.005, at + "extra"); }
                { var n = N("The rate of a hire purchase deal"); double years = n[1] / 12; Close(Answer("The rate of a hire purchase deal") / 100, (n[1] * n[2] / n[0] - 1) / years, 1e-9, at + "rate"); }
                { var n = N("Inflation into the future"); Close(Answer("Inflation into the future"), n[0] * Math.Pow(1 + n[2] / 100, n[1]), 0.005, at + "inflation"); }
                { var n = N("Population growth"); Close(Answer("Population growth"), Math.Round(n[0] * Math.Pow(1 + n[1] / 100, n[2])), 0.5, at + "population"); }
                { var n = N("Rand to dollars"); Close(Answer("Rand to dollars"), n[2] / n[1], 0.005, at + "dollars"); }
                { var n = N("Cheaper here or there"); Close(Answer("Cheaper here or there"), Math.Abs(n[0] * n[3] - n[1]), 0.005, at + "cheaper"); }
            }
        });
    }
}
