// Tests of the Grade 10 Euclidean geometry activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Euclid()
    {
        yield return ("midpoint-ladder: only a bar on both midpoints is recorded, and then it is half the floor and parallel to it", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("midpoint-ladder", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    b.Set("d", 45).Set("e", 50); b.Wait(0.05); int n = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == n, at + "not with D off the midpoint");
                    b.Set("d", 50).Set("e", 55); b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == n, at + "not with E off the midpoint");
                    b.Set("e", 50); b.Wait(0.05); b.Record(); var r = b.E.Table.Rows.Last();
                    Close(r[4].Number, r[3].Number / 2, 1e-6, at + "DE is half of BC"); Close(r[5].Number, r[6].Number, 0, at + "corresponding angles");
                    Is(r[1].Number + r[2].Number > r[3].Number && r[1].Number + r[3].Number > r[2].Number && r[2].Number + r[3].Number > r[1].Number, at + "a real triangle");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three ladders");
            }
        });
        yield return ("midpoint-ladder: the answers agree with the theorems, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("midpoint-ladder", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                Expr Side(Question q, string name) => Expr.Read(Notation.Split(q.Ask).Where((t, i) => i % 2 == 1 && t.StartsWith(name)).First().Split('=')[1].Replace("°", "").Trim('(', ')'));
                { var q = b.Q("The midpoint theorem with an unknown"); double x = Answer(q.Concept); Close(2 * Side(q, "DE").At(_ => x), Side(q, "BC").At(_ => x), 1e-9, at + "DE = BC/2"); Is(Side(q, "DE").At(_ => x) > 0, at + "a real length"); }
                { var q = b.Q("The converse of the midpoint theorem"); var n = NumbersList(q.Ask); Close(Answer(q.Concept), n[1] / 2, 1e-9, at + "half of BC"); }
                { var q = b.Q("The triangle of midpoints"); var n = NumbersList(q.Ask); Close(Answer(q.Concept), (n[0] + n[1] + n[2]) / 2, 1e-9, at + "half the perimeter"); }
                {
                    var q = b.Q("Angles of a parallelogram"); double x = Answer(q.Concept); var parts = Notation.Split(q.Ask).Where((t, i) => i % 2 == 1 && t.Contains("hat")).Select(t => Expr.Read(t.Split('=')[1].Replace("°", ""))).ToArray();
                    double A = parts[0].At(_ => x), B = parts[1].At(_ => x); Close(A + B, 180, 1e-9, at + "co-interior angles"); Is(A > 0 && B > 0 && A != B, at + "two different angles");
                }
                { var q = b.Q("Angles in a rhombus"); double y = NumbersList(q.Ask).Last(); Close(Answer(q.Concept), 90 - y, 1e-9, at + "angle sum with 90° at O"); }
            }
        });
    }
}
