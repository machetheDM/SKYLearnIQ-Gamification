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
        yield return ("exam-patterns-stadium-block: the answers are right when every run is measured", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-patterns-stadium-block", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; int Model(string concept) => (int)Expr.Read(b.Q(concept).Reply.Model).Value; int Asked(string concept, int which = 0) => (int)NumbersList(b.Q(concept).Ask)[which];
                // Walk along the line as the text says: there and back for each block.
                var line = NumbersList(e.Problem[0]); int first = (int)line[0], further = (int)line[1]; var run = new List<int> { 0 }; var total = new List<int> { 0 };
                for (int n = 1, place = first; n <= 60; n++, place += further) { run.Add(place + place); total.Add(total[n - 1] + run[n]); }
                Is(NumbersList(e.Problem[2]).Take(3).SequenceEqual(run.Skip(1).Take(3).Select(v => (double)v)), at + "the sequence in the text");
                var rule = Expr.Read(b.Q("General term of an arithmetic sequence").Reply.Model.Split('=')[1]); for (int n = 1; n <= 60; n++) Close(rule.At(_ => n), run[n], 1e-9, at + "T_n");
                int all = run.IndexOf(Asked("The number of terms")); Is(all == Model("The number of terms"), at + "the number of blocks"); Is(Model("The sum of all the terms") == total[all], at + "the whole race");
                var show = Expr.Read(AlgebraIn(b.Q("Show the formula for the sum").Ask).Last().Split('=')[1]); for (int n = 1; n <= 60; n++) Close(show.At(_ => n), total[n], 1e-9, at + "S_n"); foreach (string m in b.Q("Show the formula for the sum").Steps.Lines) { var r = Expr.Read(m.Trim('`').Split('=')[1].Replace('[', '(').Replace(']', ')')); for (int n = 1; n < 9; n++) Close(r.At(_ => n), total[n], 1e-9, at + m); }
                Is(total.IndexOf(Asked("The number of terms from the sum")) == Model("The number of terms from the sum"), at + "the water"); int change = Asked("The sum of the last terms"); Is(run.Skip(change + 1).Take(all - change).Sum() == Model("The sum of the last terms"), at + "Thabo");
                int lerato = 0, m0 = 0; while (lerato < total[all] - lerato) lerato += run[++m0]; Is(m0 == Model("Share the distance fairly"), at + "the fair race");
                if (seed > 40) continue;
                // The strips on the grass are as long as the runs, all in the same scale. A box has 24 corners, from low to high.
                double[] Strips(string colour) => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == colour).SelectMany(s => Enumerable.Range(0, s.Points.Length / 72).Select(k => { var x = s.Points.Skip(72 * k).Take(72).Where((_, i) => i % 3 == 0).ToArray(); return x.Max() - x.Min(); })).ToArray();
                b.Set("n", 8).Wait(0.05); var there = Strips("1D4ED8"); Is(there.Length == 8 && Strips("93C5FD").Length == 8, at + "eight runs"); for (int n = 1; n <= 8; n++) Close(there[n - 1] / there[0], (double)run[n] / run[1], 1e-6, at + "the length of a run"); Is(b.Read("All the runs") == "?", at + "the sum must be hidden");
                b.Set("n", 2).Press("fetch").Wait(0.3); Is(b.E.Scene.Props.First(p => p.Model.Name == "StatisticsRunner").At.X > -5.5, at + "she runs"); b.Wait(4); Is(b.Read("Blocks in the box") == "3", at + "block 3 is in the box");
                foreach (var q in b.E.Questions) { Bench.Answer(q); q.Prove?.Invoke(); b.Wait(0.05); if (q.Number == "1.2") Is(Strips("1D4ED8").Length == all, at + "all the runs"); if (q.Number == "1.6") Is(Strips("B91C1C").Length == all - change, at + "Thabo's runs"); if (q.Number == "1.7") Is(Strips("1D4ED8").Sum() >= Strips("B91C1C").Sum() && Strips("1D4ED8").Length == m0, at + "the fair race in the scene"); }
            }
        });
        yield return ("exam-patterns-stadium-block: a wrong number of blocks still earns the marks after it", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                int first, step, n = 27; { var line = NumbersList(((ExamProblem)new Bench("exam-patterns-stadium-block", seed).E).Problem[0]); first = (int)line[0]; step = (int)line[1]; } int Sum(int k) => Enumerable.Range(0, k).Sum(i => 2 * (first + i * step));
                AlgebraFollows("exam-patterns-stadium-block", seed, "The number of terms", n.ToString(), "The sum of all the terms", _ => Sum(n).ToString());
                AlgebraFollows("exam-patterns-stadium-block", seed, "The number of terms", n.ToString(), "The sum of the last terms", b => (Sum(n) - Sum((int)NumbersList(b.Q("The sum of the last terms").Ask)[0])).ToString());
                AlgebraFollows("exam-patterns-stadium-block", seed, "The number of terms", n.ToString(), "Share the distance fairly", _ => Enumerable.Range(1, n).First(k => 2 * Sum(k) >= Sum(n)).ToString());
            }
        });
    }
}
