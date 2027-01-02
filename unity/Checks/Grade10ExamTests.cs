// Tests of the Grade 10 exam problems. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The model answer and every slip: right and wrong, for every question with a reply.</summary>
    static void ModelsAndSlips(Bench b, string at)
    {
        foreach (var q in b.E.Questions.Where(q => q.Reply != null))
        {
            Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Number + " " + q.Concept + ": the model answer is right");
            foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Number + " " + q.Concept + ": slip " + s.Code + " is marked wrong");
        }
    }

    public static IEnumerable<(string, Action)> Grade10ExamProblems()
    {
        yield return ("exam-g10-algebra-garden-plots: every answer equals the expression it comes from, at many points", () =>
        {
            var rnd = new Random(5);
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("exam-g10-algebra-garden-plots", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                string areaA = Notation.Split(e.Problem[1])[1].Replace(" m^2", ""); int m = int.Parse(System.Text.RegularExpressions.Regex.Match(e.Problem[1], @"square of (\d+) m by").Groups[1].Value);
                var pairs = new List<(string given, string number)> { (areaA, "1.1"), ($"x^2 - {m * m}", "1.2") };
                foreach (var n in new[] { "1.3", "1.4", "1.5", "1.6", "1.7" }) pairs.Add((Notation.Split(b.E.Questions.First(q => q.Number == n).Ask).Where((t, i) => i % 2 == 1).Last(), n));
                foreach (var (given, number) in pairs)
                {
                    var q = b.E.Questions.First(x => x.Number == number); var g = Expr.Read(given); var a = Expr.Read(q.Reply.Model);
                    for (int i = 0; i < 12; i++)
                    {
                        double x = rnd.NextDouble() * 6 + m + 0.37, y = rnd.NextDouble() * 4 - 2.1, u = rnd.NextDouble() * 3 + 0.2, v = rnd.NextDouble() * 3 - 1.4;
                        double Val(string name) => name == "x" ? x : name == "y" ? y : name == "a" ? u : v;
                        double want = g.At(Val), got = a.At(Val); Close(got, want, 1e-7 * Math.Max(1, Math.Abs(want)), at + number + " at x = " + x);
                    }
                }
                var r = b.E.Questions.First(q => q.Number == "1.8"); var c = NumbersList(Notation.Split(r.Ask)[1]); Close(Expr.Read(r.Reply.Model).Value, Math.Pow(c[0], 2.0 / 3), 1e-9, at + "1.8");
            }
        });
    }
}
