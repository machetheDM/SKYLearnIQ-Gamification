// Tests of the Mathematics exam problems of the topic Patterns. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamPatterns()
    {
        yield return ("exam-patterns-tile-border: the answers are right when the tiles are counted", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-patterns-tile-border", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; int Model(string concept) => (int)Expr.Read(b.Q(concept).Reply.Model).Value;
                // Build the panels as the text says, and count the tiles one by one.
                int edge = (int)NumbersList(e.Problem[0])[0]; var plan = NumbersList(e.Problem[1]); Is(plan.Count == 5 && plan[0] == 1 && plan[1] == 1 && plan[3] == 1, at + "the text"); int first = (int)plan[2], wider = (int)plan[4];
                var all = new List<int> { 0 }; var blue = new List<int> { 0 };
                for (int n = 1, high = 1, wide = first; n <= 40; n++, high++, wide += wider) { int t = 0, m = 0; for (int x = -edge; x < wide + edge; x++) for (int y = -edge; y < high + edge; y++) { t++; if (x >= 0 && y >= 0 && x < wide && y < high) m++; } all.Add(t); blue.Add(m); }
                Is(NumbersList(e.Problem[2]).Take(4).SequenceEqual(all.Skip(1).Take(4).Select(v => (double)v)), at + "the pattern in the text"); Is(Model("The next term") == all[5], at + "panel 5");
                var rule = Expr.Read(b.Q("General term of a quadratic pattern").Reply.Model.Split('=')[1]); for (int n = 1; n <= 40; n++) Close(rule.At(_ => n), all[n], 1e-9, at + "T_n");
                int gap = (int)NumbersList(b.Q("Two terms that follow each other").Ask)[0]; var pairs = Enumerable.Range(1, 39).Where(n => all[n + 1] - all[n] == gap).ToArray(); Is(pairs.Length == 1 && Model("Two terms that follow each other") == all[pairs[0] + 1], at + "the larger panel");
                int more = (int)NumbersList(b.Q("The sum of the first differences").Ask).Last(), used = 0, times = 0; while (used <= more) { times++; used += all[times + 1] - all[times]; } Is(Model("The sum of the first differences") == times, at + $"{times} times");
                int extra = (int)NumbersList(b.Q("Compare the middle and the border").Ask)[0]; var found = Enumerable.Range(1, 40).Where(n => blue[n] - (all[n] - blue[n]) == extra).ToArray(); Is(found.Length == 1 && found[0] == Model("Compare the middle and the border"), at + "blue and white");
                foreach (string line in b.Q("Show that a pattern is increasing").Steps.Lines) foreach (string m in AlgebraIn(line)) if (m.StartsWith("T_(n+1) - T_n")) { var d = Expr.Read(m.Split('=')[2]); for (int n = 1; n < 40; n++) Close(d.At(_ => n), all[n + 1] - all[n], 1e-9, at + "the first differences"); }
                if (seed > 40) continue;
                // The tiles in the scene are the tiles in the text. A box has 24 corners.
                int Drawn(string colour) => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == colour).Sum(s => s.Points.Length / 72);
                b.Wait(0.05); Is(Drawn("2563EB") == blue.Skip(1).Take(4).Sum() && Drawn("F8FAFC") == all.Take(5).Sum() - blue.Take(5).Sum() && Drawn("F97316") == 0, at + "the tiles in the scene");
                b.Pick("view", "Added to the panel before").Wait(0.05); Is(Drawn("F97316") == all[4] - all[1], at + "the orange tiles"); b.Pick("view", "Added since panel 1").Wait(0.05); Is(Drawn("F97316") == all[2] + all[3] + all[4] - 3 * all[1], at + "all the orange tiles");
                foreach (var q in b.E.Questions) { Bench.Answer(q); q.Prove?.Invoke(); b.Wait(0.05); if (q.Number == "1.4") Is(Drawn("F97316") == gap + all[pairs[0]] - all[pairs[0] - 1], at + "the proof of 1.4"); if (q.Number == "1.5") Is(Drawn("F97316") == used, at + "the proof of 1.5"); if (q.Number == "1.6") Is(Drawn("2563EB") - Drawn("F8FAFC") == extra, at + "the proof of 1.6"); }
            }
        });
        yield return ("exam-patterns-tile-border: a wrong general term still earns the marks after it", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                // A wrong c changes the number of tiles in a panel, but not the differences.
                var b = new Bench("exam-patterns-tile-border", seed); string right = b.Q("General term of a quadratic pattern").Reply.Model; int larger = (int)Expr.Read(b.Q("Two terms that follow each other").Reply.Model).Value;
                AlgebraFollows("exam-patterns-tile-border", seed, "General term of a quadratic pattern", right + " + 3", "Two terms that follow each other", _ => (larger + 3).ToString());
            }
        });
    }
}
