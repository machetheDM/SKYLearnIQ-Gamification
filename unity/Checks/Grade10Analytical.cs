// Tests of the Grade 10 Analytical geometry activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Analytical()
    {
        yield return ("farm-pipes: each job is recorded at one post only, and that post does the job", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
            {
                var b = new Bench("farm-pipes", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    int hits = 0, before = b.E.Table.Rows.Count;
                    for (int x = -8; x <= 8 && b.E.Table.Rows.Count == before; x++) for (int y = -5; y <= 6 && b.E.Table.Rows.Count == before; y++) { b.Set("px", x).Set("py", y); b.E.Record(); if (b.E.Table.Rows.Count > before) hits++; }
                    Is(hits == 1, at + "job " + (round + 1));
                    var r = b.E.Table.Rows.Last(); var A = NumbersList(r[1].Text); var B = NumbersList(r[2].Text); var P = NumbersList(r[3].Text);
                    if (round == 0) { Close(P[0], (A[0] + B[0]) / 2, 0, at + "midpoint x"); Close(P[1], (A[1] + B[1]) / 2, 0, at + "midpoint y"); }
                    else
                    {
                        double m1 = (B[1] - A[1]) / (B[0] - A[0]), m2 = (P[1] - B[1]) / (P[0] - B[0]);
                        if (round == 1) Close(m2, m1, 1e-12, at + "straight on"); else Close(m1 * m2, -1, 1e-12, at + "at 90°");
                    }
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three jobs");
            }
        });
        yield return ("farm-pipes: the answers agree with the formulas, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("farm-pipes", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                { var n = N("The length of a pipe"); Close(Answer("The length of a pipe"), Math.Sqrt((n[2] - n[0]) * (n[2] - n[0]) + (n[3] - n[1]) * (n[3] - n[1])), 1e-9, at + "distance"); }
                { var n = N("The midpoint of a pipe"); var m = NumbersList(b.Q("The midpoint of a pipe").Reply.Model); Close(m[0], (n[0] + n[2]) / 2, 1e-9, at + "midpoint x"); Close(m[1], (n[1] + n[3]) / 2, 1e-9, at + "midpoint y"); }
                { var n = N("The other end of a pipe"); var k = NumbersList(b.Q("The other end of a pipe").Reply.Model); Close((n[2] + k[0]) / 2, n[0], 1e-9, at + "M is the midpoint, x"); Close((n[3] + k[1]) / 2, n[1], 1e-9, at + "M is the midpoint, y"); }
                { var n = N("The gradient of a pipe"); Close(Answer("The gradient of a pipe"), (n[3] - n[1]) / (n[2] - n[0]), 1e-9, at + "gradient"); }
                { var n = N("Three posts in a straight line"); double t = Answer("Three posts in a straight line"); Close((t - n[3]) / (n[4] - n[2]), (n[3] - n[1]) / (n[2] - n[0]), 1e-9, at + "collinear"); }
                { var n = N("A pipe at 90°"); Close(Answer("A pipe at 90°") * (n[4] - n[2] == 0 ? double.NaN : (n[4] - n[2]) / (n[3] - n[1])), -1, 1e-9, at + "perpendicular"); }
                { var n = N("A missing coordinate from a length"); double w = Answer("A missing coordinate from a length"); Close(Math.Sqrt((n[2] - n[0]) * (n[2] - n[0]) + (w - n[1]) * (w - n[1])), n[3], 1e-9, at + "the length"); Is(w > n[1], at + "above Q"); }
            }
        });
    }
}
