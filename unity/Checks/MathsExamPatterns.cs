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
                foreach (var q in b.E.Questions) { Bench.Answer(q); q.Prove?.Invoke(); b.Wait(0.05); if (q.Number == "1.5") Is(Drawn("F97316") == gap + all[pairs[0]] - all[pairs[0] - 1], at + "the proof of 1.4"); if (q.Number == "1.6") Is(Drawn("F97316") == used, at + "the proof of 1.5"); if (q.Number == "1.7") Is(Drawn("2563EB") - Drawn("F8FAFC") == extra, at + "the proof of 1.6"); }
            }
        });
        yield return ("exam-patterns-tile-border: the general term of the first differences is T(n + 1) − T(n), and each slip is wrong", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("exam-patterns-tile-border", seed); string at = $"seed {seed}: "; var rule = Expr.Read(b.Q("General term of a quadratic pattern").Reply.Model.Split('=')[1]);
                var q = b.Q("General term of the first differences"); var d = Expr.Read(q.Reply.Model);
                for (int n = 1; n <= 30; n++) Close(d.At(_ => n), rule.At(_ => n + 1) - rule.At(_ => n), 1e-9, $"{at}n = {n}");
                foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code + " is wrong");
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks");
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
        yield return ("exam-patterns-diver-depth: the answers are right when the dive is built step by step", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-patterns-diver-depth", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; int Model(string concept) => (int)Expr.Read(b.Q(concept).Reply.Model).Value;
                // Try every x: only one gives four terms with equal second differences.
                string four = AlgebraIn(e.Problem[1]).Last(); var given = NumbersList(four); int one = (int)given[0], three = (int)given[1], more = (int)given[2]; Is(NumbersList(e.Problem[2]).Last() == more || e.Problem[2].Contains($"was {more} m deeper"), at + "the text");
                var fits = Enumerable.Range(-200, 400).Where(v => three - v - (v - one) == v + more - three - (three - v)).ToArray(); Is(fits.Length == 1 && fits[0] == Model("Missing terms of a quadratic pattern"), at + "x"); int x = fits[0];
                // Then add the differences on, until she is at the surface.
                var dive = new List<int> { 0, one, x, three, x + more }; int step = x + more - three, bend = step - (three - x); Is(bend < 0, at + "the steps get smaller"); while (dive[dive.Count - 1] + (step += bend) > 0) dive.Add(dive[dive.Count - 1] + step);
                Is(dive.Skip(1).All(v => v > 0 && v <= 40) && dive.Count <= 14, at + "a sensible dive"); var rule = Expr.Read(b.Q("General term with a negative second difference").Reply.Model.Split('=')[1]); for (int n = 1; n < dive.Count; n++) Close(rule.At(_ => n), dive[n], 1e-9, at + "T_n");
                int most = dive.Max(); Is(Model("The largest term of a quadratic pattern") == most && dive.Count(v => v == most) == 1 && dive.IndexOf(most) > 4, at + "the greatest depth");
                int turtle = (int)NumbersList(b.Q("Two equal terms of a quadratic pattern").Ask)[0]; Is(dive.LastIndexOf(dive[turtle]) == Model("Two equal terms of a quadratic pattern") && dive.LastIndexOf(dive[turtle]) > turtle, at + "the turtle");
                // Try many values of m, whole and not whole, and count the positive readings.
                var add = b.Q("Add a number to every term"); int want = (int)NumbersList(add.Ask)[0]; var good = NumberLine.Read(add.Reply.Model); int some = 0; for (double m = -45; m <= 5; m += 0.25) { bool right = dive.Skip(1).Count(v => v + m > 0) == want; if (right) some++; Is(right == good.Has(m), at + $"m = {m}"); } Is(some > 3, at + "some values of m");
                // The robot: add its steps one by one, from the last reading back to the first.
                var ask = b.Q("A term from the next term and the first differences"); var r = NumbersList(AlgebraIn(ask.Ask)[0]); var said = NumbersList(ask.Ask); int last = (int)said[said.Count - 3], depth = (int)said[said.Count - 2]; Is((int)said[said.Count - 1] == last - 1, at + "the reading before"); double jump = r[0]; for (int i = 2; i < last; i++) jump += r[1] - r[0]; Is(depth - jump == Model("A term from the next term and the first differences"), at + "the robot"); double start = depth; for (int i = 1; i < last; i++) start -= r[0] + (i - 1) * (r[1] - r[0]); Is(start > 20 && start < 150 && depth < 4000, at + $"the robot starts at {start} cm");
                if (seed > 40) continue;
                // In the scene, the diver's height is the depth of the reading, always in the same scale. Before 1.1 is closed, readings 2 and 4 say nothing.
                var diver = b.E.Scene.Props.First(p => p.Model.Name == "PatternsExamDiver"); double Y(int n) { b.Set("n", n).Wait(6); return diver.At.Y; }
                Close(Y(3) / Y(1), (double)three / one, 1e-6, at + "the scale"); b.Set("n", 2).Wait(1); Is(b.Read("Depth").Contains("x") && !b.Read("Depth").Contains(x.ToString()), at + "reading 2 is hidden"); b.Set("n", 9); Is(((LabSlider)b.E.Controls.First(c => c.Id == "n")).Max == 4, at + "the rest of the dive is hidden");
                foreach (var q in b.E.Questions) { q.Show?.Invoke(); b.Wait(0.1); Bench.Answer(q); q.Prove?.Invoke(); b.Wait(0.1); }
                Y(2); double unit = Y(1) / one; for (int n = 1; n < dive.Count; n += 3) Close(Y(n), dive[n] * unit, 1e-6, at + "the diver");
            }
        });
        yield return ("exam-patterns-diver-depth: wrong answers still earn the marks after them", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-patterns-diver-depth"; var b = new Bench(id, seed); int top = 0; var rule = Expr.Read(b.Q("General term with a negative second difference").Reply.Model.Split('=')[1]); while (rule.At(_ => top + 1) > rule.At(_ => top)) top++; int most = (int)rule.At(_ => top), x = (int)rule.At(_ => 2), one = (int)rule.At(_ => 1), three = (int)rule.At(_ => 3);
                // A wrong x gives another pattern through the first three terms.
                int w = x + 2; double p = (one - 2 * w + three) / 2.0, q = w - one - 3 * p; AlgebraFollows(id, seed, "Missing terms of a quadratic pattern", w.ToString(), "General term with a negative second difference", _ => FormattableString.Invariant($"{p}n^2 + ({q})n + ({one - p - q})"));
                // A wrong c moves the whole dive down, and keeps its shape.
                string wrong = b.Q("General term with a negative second difference").Reply.Model + " + 4"; AlgebraFollows(id, seed, "General term with a negative second difference", wrong, "The largest term of a quadratic pattern", _ => (most + 4).ToString());
                var m = NumbersList(b.Q("Add a number to every term").Reply.Model); AlgebraFollows(id, seed, "General term with a negative second difference", wrong, "Add a number to every term", _ => $"{-Math.Abs(m[0]) - 4} < m <= {-Math.Abs(m[1]) - 4}");
            }
        });
        yield return ("exam-patterns-sigma-shelves: the answers are right when the boxes are counted", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-patterns-sigma-shelves", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; long Model(string concept) => (long)Math.Round(Expr.Read(b.Q(concept).Reply.Model).Value);
                int shelves = (int)NumbersList(e.Problem[0])[0]; var term = Expr.Read(AlgebraIn(e.Problem[1])[1]); int On(int p) => (int)Math.Round(term.At(_ => p)); int Count(int low, int high) { int v = 0; for (int p = low; p <= high; p++) v += On(p); return v; }
                Is(Enumerable.Range(1, 30).All(p => On(p) > 0 && On(p + 1) > On(p)), at + "the shelves"); var two = NumbersList(b.Q("The difference between two terms").Ask); Is(two[0] <= shelves && On((int)two[0]) - On((int)two[1]) == Model("The difference between two terms"), at + "two shelves"); Is(Count(1, shelves) == Model("The value of a sum in sigma notation"), at + "all the boxes");
                // Try every lower value.
                string pipe = b.Q("An unknown lower value").Ask; Is(pipe.Contains($"to shelf {shelves} get wet"), at + pipe); int wet = (int)NumbersList(AlgebraIn(pipe).First(m => m.Contains("=k"))).Last(); var lows = Enumerable.Range(1, shelves).Where(k => Count(k, shelves) == wet).ToArray(); Is(lows.Length == 1 && lows[0] == Model("An unknown lower value") && lows[0] > 4 && lows[0] < shelves - 2, at + "k");
                // The equation for the new shelves, from its parts.
                var g = b.Q("Added terms in sigma notation"); var said = NumbersList(g.Ask); int more = (int)said[1], all = (int)said[2]; Is(all == Count(1, more), at + "the new total"); string Part(int i) => g.Gaps.All[i].Options[g.Gaps.All[i].Right].Trim('`'); Is(int.Parse(Part(0).Split('=')[1]) == shelves + 1 && int.Parse(Part(1)) == more && int.Parse(Part(3).Trim('=', ' ')) == Count(shelves + 1, more), at + "the new shelves"); var inside = Expr.Read(Part(2)); for (int p = 1; p < 9; p++) Close(inside.At(_ => p), On(p), 1e-9, at + "the general term");
                foreach (var gap in g.Gaps.All) Is(gap.Options.Distinct().Count() == gap.Options.Length, at + "options that are the same");
                // The advert: add day after day.
                string net = b.Q("An unknown upper value").Ask; var people = Expr.Read(AlgebraIn(net)[1]); double total = NumbersList(AlgebraIn(net).Last(m => m.Contains("=1"))).Last(), sum = 0; int day = 0; while (sum < total - 0.5) { day++; sum += people.At(_ => day); } Close(sum, total, 1e-6, at + "the people"); Is(day == Model("An unknown upper value"), at + $"{day} days"); Is(total < 60000, at + "too many people");
                foreach (var w in b.E.Questions) foreach (string row in w.Working()) foreach (string m in AlgebraIn(row)) if (m.Contains("k^2") && m.EndsWith("= 0")) Close(Expr.Read(m.Split('=')[0]).At(_ => lows[0]), 0, 1e-9, at + "the quadratic equation");
                if (seed > 40) continue;
                // The boxes in the scene are the boxes in the text. A box has 24 corners.
                int Drawn(string colour) => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == colour).Sum(s => s.Points.Length / 72);
                b.Set("to", 9).Set("from", 5).Wait(0.05); Is(Drawn("2563EB") == Count(5, 9) && Drawn("D9A86C") == Count(1, 4) + Count(10, shelves), at + "the blue boxes"); Is(b.Read("Blue boxes") == "?", at + "the sum must be hidden"); b.Set("from", 11).Wait(0.05); Is(Drawn("2563EB") == On(11), at + "one blue shelf");
                foreach (var w in b.E.Questions)
                {
                    w.Show?.Invoke(); b.Wait(0.05); if (w.Number == "1.3") Is(Drawn("2563EB") != wet, at + "the example gives the answer"); Bench.Answer(w); w.Prove?.Invoke(); b.Wait(0.05);
                    if (w.Number == "1.1") Is(Drawn("F59E0B") == Model("The difference between two terms"), at + "the orange boxes"); if (w.Number == "1.3") Is(Drawn("2563EB") == wet && b.Read("Blue boxes") == wet.ToString(), at + "the wet boxes"); if (w.Number == "1.4") Is(Drawn("2563EB") == Count(shelves + 1, more) && Drawn("D9A86C") == Count(1, shelves), at + "the new boxes"); if (w.Number == "1.5") Is(Drawn("7C3AED") == day, at + "a bar for each day");
                }
            }
        });
        yield return ("exam-patterns-two-facts: the answers are right when the baskets are sewn and the jars are filled", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                const string id = "exam-patterns-two-facts", two = "General term from two terms", part = "A term from the sum", ratio = "Constant ratio from two sums", under = "First term under a value"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Model(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value;
                // Try every first round and every difference, and sew the basket round by round. Only one basket fits the two facts.
                var facts = NumbersList(e.Problem[1]); Is(facts.Count == 4 && b.Q(two).Ask.Contains($"{facts[0]} stitches in round {facts[1]}, and {facts[2]} stitches in round {facts[3]}"), at + "the facts"); var fits = new List<int[]>();
                for (int one = 1; one <= 40; one++) for (int more = 1; more <= 30; more++) { var round = new int[61]; round[1] = one; for (int n = 2; n <= 60; n++) round[n] = round[n - 1] + more; if (round[(int)facts[1]] == facts[0] && round[(int)facts[3]] == facts[2]) fits.Add(round); }
                Is(fits.Count == 1, at + "one basket"); var rule = Expr.Read(b.Q(two).Reply.Model.Split('=')[1]); for (int n = 1; n <= 60; n++) Close(rule.At(_ => n), fits[0][n], 1e-9, at + "T_n");
                // Basket B: the round is what the sum grows by.
                string ask = b.Q(part).Ask; var sum = Expr.Read(AlgebraIn(ask).First(m => m.StartsWith("S_n")).Split('=')[1]); double S(int n) => n == 0 ? 0 : sum.At(_ => n); int lastRound = (int)NumbersList(ask).Last(); var ends = Enumerable.Range(1, 200).Where(n => Math.Abs(S(n) - S(n - 1) - lastRound) < 1e-9).ToArray();
                Is(ends.Length == 1 && S(ends[0]) == Model(part) && S(1) == Math.Round(S(1)) && S(2) == Math.Round(S(2)), at + "basket B");
                // Every line of the two proofs, with numbers.
                for (int n = 1; n <= 7; n++) { double a = 5, d = 3, l = a + (n - 1) * d, total = 0, r0 = 0.7, geo = 0; for (int i = 0; i < n; i++) { total += a + i * d; geo += a * Math.Pow(r0, i); } double V(string m) => Expr.Read(m.Replace("[", "(").Replace("]", ")").Replace("S_n", $"({total})")).At(c => c == "a" ? a : c == "d" ? d : c == "l" ? l : n); foreach (var (lines, right) in new[] { (b.E.Questions[0].Steps.Lines, true), (b.E.Questions[0].Steps.Extra, false) }) foreach (string text in lines) { bool all = true; foreach (string m in AlgebraIn(text)) if (m.Contains("=") && !m.Contains("...")) all &= Math.Abs(V(m.Split('=')[0]) - V(m.Split('=')[1])) < 1e-9; Is(all == right, at + text); } double G(string m) => Expr.Read(m.Replace("S_n", $"({geo})")).At(c => c == "a" ? a : c == "r" ? r0 : n); var geometric = b.Q("Proof of the sum of a geometric series").Steps; foreach (var (lines, right) in new[] { (geometric.Lines, true), (geometric.Extra, false) }) foreach (string text in lines) { var sums = AlgebraIn(text).Where(m => m.Contains("=") && !m.Contains("!=") && !m.Contains("...")).ToList(); if (sums.Count == 0) continue; Is(sums.All(m => Math.Abs(G(m.Split('=')[0]) - G(m.Split('=')[1])) < 1e-9) == right, at + text); } }
                // The jars: rinse again and again with every simple r, and compare the sums with the text.
                double whole = NumbersList(b.Q(ratio).Ask)[0], pair = NumbersList(b.Q(ratio).Ask).Last(), few = NumbersList(b.Q(under).Ask)[0]; Is(e.Problem[2].Replace("\u00a0", "").Contains($"There is {whole} mg") , at + "the dye in the text"); var good = new List<double>();
                for (int k = 1; k < 60; k++) { double r = k / 60.0, left = whole, out2 = 0; for (int i = 1; i <= 2; i++) { double jar = left * (1 - r); out2 += jar; left -= jar; } if (Math.Abs(out2 - pair) < 1e-6) good.Add(r); } Is(good.Count == 1 && Math.Abs(good[0] - Model(ratio)) < 1e-12, at + "r");
                double rest = whole; int which = 0; double mass; do { mass = rest * (1 - good[0]); rest -= mass; which++; } while (mass >= few); Is(which == Model(under) && which >= 7 && which < 30, at + $"jar {which}");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is == Judged.Wrong, at + slip.Code);
                Is(b.Q(ratio).Reply.Judge(Math.Round(good[0], 2).ToString(System.Globalization.CultureInfo.InvariantCulture)).Is == Judged.Right, at + "r as a decimal"); Is(b.Q("Proof of the sum of a geometric series").Steps.Lines.Length == 5, at + "the lines of the proof");
                if (seed > 25) continue;
                // The stitches in the scene. A block without its underside has 20 corners.
                int Drawn(params string[] colours) => b.E.Scene.Shapes.Where(s => s.Visible && colours.Contains(s.Colour)).Sum(s => s.Points.Length / 60);
                b.Set("n", 7).Set("d", 5).Wait(0.1); Is(Drawn("E3BE7A", "7C3F1D") == 7 * 8 + 5 * 21 && b.Read("`T_n`") == "38 stitches", at + "the example basket"); b.Press("open").Wait(3); Is(Drawn("DC2626") == 56 && Drawn("2563EB") == 105, at + "the open rounds");
                foreach (var q in b.E.Questions)
                {
                    q.Show?.Invoke(); b.Wait(4); string seen = b.E.Message + " " + b.E.Formula() + " " + string.Join(" ", b.E.Scene.Signs.Where(s => s.Visible).Select(s => s.Text));
                    if (q.Number == "1.1") { int yellow = Drawn("FBBF24"); Is(yellow > 0 && yellow == Drawn("DC2626", "2563EB"), at + "the copy"); }
                    if (q.Number == "1.3") Is(Drawn("F97316", "7C3F1D") == 0 || Drawn("F97316", "FBBF24") == facts[0] + facts[2], at + "only the two rounds have stitches"); if (q.Number == "1.6") Is(!NumbersList(seen).Contains(which), at + "Show gives the jar");
                    Bench.Answer(q); q.Prove?.Invoke(); b.Wait(4);
                    if (q.Number == "1.3") Is(Drawn("DC2626", "2563EB") == fits[0].Skip(1).Take((int)facts[3]).Sum(), at + "basket A in the scene");
                    if (q.Number == "1.6") { var water = b.E.Scene.Shapes.First(s => s.Visible && s.Colour == "C2410C"); double line = b.E.Scene.Shapes.First(s => s.Visible && s.Colour == "047857").Points.Where((_, i) => i % 3 == 1).Average(); int per = 56 * 3; var tops = Enumerable.Range(0, water.Points.Length / per).Select(k => Enumerable.Range(0, 56).Max(i => water.Points[k * per + 3 * i + 1])).ToArray(); Is(tops.Length == 6 && tops.Take(4).All(t => t > line) && tops.Skip(4).All(t => t < line), at + "the green line"); }
                }
            }
        });
        yield return ("exam-patterns-two-facts: a wrong ratio still earns the marks after it", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-patterns-two-facts", seed, "Constant ratio from two sums", "0.55", "First term under a value", _ => { var b = new Bench("exam-patterns-two-facts", seed); double mass = 0.45 * NumbersList(b.Q("Constant ratio from two sums").Ask)[0], few = NumbersList(b.Q("First term under a value").Ask)[0]; int n = 1; while (mass >= few) { mass *= 0.55; n++; } return n.ToString(); });
        });
        yield return ("exam-patterns-savings-chain: the answers are right when the messages are sent round by round", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                const string sum = "How many more terms give a sum", lower = "An unknown lower value"; var b = new Bench("exam-patterns-savings-chain", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; long Model(string concept) => (long)Math.Round(Expr.Read(b.Q(concept).Reply.Model).Value);
                // Send the messages with every r, and see which one gives the number in the text.
                int first = (int)NumbersList(e.Problem[0]).Last(), given = (int)NumbersList(e.Problem[2])[0]; long people = (long)NumbersList(e.Problem[2])[1]; long[] Chain(int q) { var c = new long[21]; c[1] = first; for (int n = 2; n <= 20; n++) for (int k = 0; k < q; k++) c[n] += c[n - 1]; return c; }
                var fits = Enumerable.Range(2, 30).Where(q => Chain(q)[given] == people).ToArray(); Is(fits.Length == 1 && fits[0] == Model("The common ratio from two terms"), at + "r"); int r = fits[0]; var round = Chain(r); long Total(int low, int high) { long v = 0; for (int n = low; n <= high; n++) v += round[n]; return v; }
                var rule = Expr.Read(b.Q("General term of a geometric sequence").Reply.Model.Split('=')[1]); for (int n = 1; n <= 20; n++) Close(rule.At(_ => n), round[n], 1e-6, at + "T_n");
                var power = AlgebraIn(b.Q("A term as a power").Ask)[0]; int asked = int.Parse(power.Split('=')[0].Trim().Substring(2)), root = int.Parse(power.Split('=')[1].Split('^')[0]); long v2 = 1; for (int i = 0; i < Model("A term as a power"); i++) v2 *= root; Is(v2 == round[asked] && asked != given, at + "the power");
                var goal = NumbersList(b.Q(sum).Ask); Is((int)goal[0] == given, at + "the round before"); long all = Total(1, given); int more = 0; while (all < (long)goal[1]) all += round[given + ++more]; Is(all == (long)goal[1] && more == Model(sum) && all < 200000, at + $"{more} more rounds");
                var some = b.Q(lower); string part = AlgebraIn(some.Ask).Last(m => m.StartsWith("sum")); int high = int.Parse(part.Split('^')[1].Split(')')[0].Trim('(')); long wanted = (long)NumbersList(part).Last(); var lows = Enumerable.Range(1, high).Where(k => Total(k, high) == wanted).ToArray(); Is(lows.Length == 1 && lows[0] == Model(lower) && some.Ask.Replace("\u00a0", "").Contains($"to round {high}, the message goes to {wanted} people"), at + "k");
                // T_(n+1) = (r - 1)S_n + a, and every line of the proof.
                var show = b.Q("A new term and the sum before it"); for (int n = 1; n < 12; n++) Is(round[n + 1] == (r - 1) * Total(1, n) + first && round[n + 1] > Total(1, n) && show.Ask.Contains($"= {(r == 2 ? "" : $"{r - 1}")}S_n + {first}"), at + "the next round");
                double Side(string m, int n) => Expr.Read(m.Replace("T_(n+1)", $"({round[n + 1]})").Replace("S_n", $"({Total(1, n)})")).At(_ => n); foreach (var (lines, right) in new[] { (show.Steps.Lines, true), (show.Steps.Extra, false) }) foreach (string m in lines.SelectMany(l => AlgebraIn(l))) for (int n = 1; n < 9; n++) Is((Math.Abs(Side(m.Split('=')[0], n) - Side(m.Split('=')[1], n)) < 1e-6) == right, at + m);
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code);
                if (seed > 40) continue;
                // In the scene, a ring has as much ground as its round has people. The disc is flat, so its triangles give the area.
                double Ground(string colour) { var s = b.E.Scene.Shapes.First(x => x.Colour == colour); double t = 0; for (int i = 0; i < s.Triangles.Length; i += 3) { double X(int k) => s.Points[3 * s.Triangles[i + k]]; double Z(int k) => s.Points[3 * s.Triangles[i + k] + 2]; t += Math.Abs((X(1) - X(0)) * (Z(2) - Z(0)) - (X(2) - X(0)) * (Z(1) - Z(0))) / 2; } return t; }
                b.Set("r", 3).Set("n", 1).Wait(0.1); Is(b.Read("New people in it") == first.ToString(), at + "round 1"); b.Press("next").Wait(3); Is(b.Read("New people in it") == (3 * first).ToString(), at + "the r that the learner tries"); Close(Ground("BFDBFE") / Ground("93C5FD"), 3, 1e-6, at + "the rings");
                foreach (var q in b.E.Questions)
                {
                    q.Show?.Invoke(); b.Wait(0.1); if (q.Number == "1.5") Is(!b.E.Message.Contains($"k = {lows[0]}`"), at + "the example gives the answer"); if (q.Number == "1.1") Is(((LabSlider)b.E.Controls.First(c => c.Id == "n")).Max < given, at + "round " + given + " is seen too early");
                    Bench.Answer(q); q.Prove?.Invoke(); b.Wait(0.1); double disc = Ground("BFDBFE") + Ground("93C5FD") + Ground("2563EB") + Ground("F59E0B") + Ground("CBD5E1");
                    if (q.Number == "1.4") Close(Ground("2563EB") / disc, (double)Total(1, given) / all, 0.02, at + "the first rounds"); if (q.Number == "1.5") Close(Ground("2563EB") / disc, (double)wanted / Total(1, high), 0.05, at + "the blue rings"); if (q.Number == "1.6") Is(Ground("F59E0B") > 0.9 * Ground("2563EB"), at + "the orange ring");
                }
                b.Set("n", 99).Wait(0.1); Is(b.Read("All the rounds").Replace("\u00a0", "") == all.ToString(), at + "all the rounds in the scene");
            }
        });
        yield return ("exam-patterns-savings-chain: wrong answers still earn the marks after them", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-patterns-savings-chain", term = "General term of a geometric sequence"; var b = new Bench(id, seed); int first = (int)NumbersList(((ExamProblem)b.E).Problem[0]).Last();
                AlgebraFollows(id, seed, "The common ratio from two terms", "7", term, _ => $"T_n = {first} * 7^(n-1)");
                // With r^n in place of r^(n - 1), the power gets one more r.
                string right = b.Q(term).Reply.Model; var power = AlgebraIn(b.Q("A term as a power").Ask)[0]; int asked = int.Parse(power.Split('=')[0].Trim().Substring(2)), root = int.Parse(power.Split('=')[1].Split('^')[0]); double x = Math.Log(Expr.Read(right.Split('=')[1]).At(_ => asked + 1)) / Math.Log(root); int six = (int)Math.Round(6 * x);
                AlgebraFollows(id, seed, term, right.Replace("n-1", "n"), "A term as a power", _ => $"{six}/6");
            }
        });
        yield return ("exam-patterns-converge-x: the answers are right when the camera makes hundreds of moves", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                const string id = "exam-patterns-converge-x", values = "Values of x for convergence"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Model(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value;
                // Try every t: only one makes the three brackets a geometric series.
                var three = System.Text.RegularExpressions.Regex.Matches(AlgebraIn(e.Problem[2])[0], @"\((t[^)]*)\)").Cast<System.Text.RegularExpressions.Match>().Select(m => Expr.Read(m.Groups[1].Value)).ToArray(); Is(three.Length == 3, at + "three terms");
                var fits = Enumerable.Range(-60, 121).Where(v => { double[] w = three.Select(f => f.At(_ => v)).ToArray(); return w[0] != 0 && w[1] != 0 && Math.Abs(w[1] * w[1] - w[0] * w[2]) < 1e-9; }).ToArray(); Is(fits.Length == 1 && fits[0] == Model("An unknown in three terms"), at + "t"); var move = three.Select(f => f.At(_ => fits[0])).ToArray(); double q = move[1] / move[0];
                Is(q > -1 && q < 0 && move[0] > 0 && move[0] <= 20 && b.Q("Convergent or not").Options[b.Q("Convergent or not").Right].Contains("-1 < r < 1"), at + "it converges");
                (double place, double way) Roll(double one, double ratio) { double place = 0, way = 0, m = one; for (int i = 0; i < 3000; i++) { place += m; way += Math.Abs(m); m *= ratio; if (way > 1e6) return (double.NaN, double.NaN); } return (place, way); }
                var end = Roll(move[0], q); Close(Model("The sum to infinity"), end.place, 1e-9, at + "the place of rest"); Close(Model("The whole distance"), end.way, 1e-9, at + "the whole distance");
                // Try many values of x with the two moves in the question.
                var ask = AlgebraIn(b.Q(values).Ask); Expr one = Expr.Read(ask[1]), two = Expr.Read(ask[2]); int hole = int.Parse(ask[3].Split('=')[1]); Close(one.At(_ => hole), 0, 1e-9, at + "the hole"); var set = NumberLine.Read(b.Q(values).Reply.Model); double goal = NumbersList(b.Q("The value of x from the sum to infinity").Ask).Last(); var found = new List<double>();
                for (double x = -15; x <= 15; x += 0.125) { if (Math.Abs(one.At(_ => x)) < 1e-9) continue; double ratio = two.At(_ => x) / one.At(_ => x); bool rests = Math.Abs(ratio) < 1; Is(rests == set.Has(x), at + $"x = {x}"); if (rests && Math.Abs(Roll(one.At(_ => x), ratio).place - goal) < 1e-6) found.Add(x); } Is(found.Count == 1 && found[0] == Model("The value of x from the sum to infinity"), at + "x from the sum");
                // Both ways to write the interval, with and without the number where all the moves are 0.
                var r = b.Q(values).Reply; string all = r.Model, low = all.Split('<')[0].Trim(), high = all.Split('<')[2].Trim(); foreach (string typed in new[] { all, $"{all} ; x != {hole}", $"{all}, x ≠ {hole}", $"{low} < x < {hole} or {hole} < x < {high}", $"x > {low} and x < {high}" }) Is(r.Judge(typed).Is == Judged.Right, at + typed); foreach (string typed in new[] { $"{low} <= x <= {high}", $"{all} ; x != {hole + 1}", $"x < {high}", $"{low} < x < {hole}" }) Is(r.Judge(typed).Is == Judged.Wrong, at + typed);
                foreach (var w in b.E.Questions.Where(w => w.Reply != null)) foreach (var slip in w.Slips) Is(w.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code);
                if (seed > 40) continue;
                // In the scene: the camera stands where the moves bring it, all in the same scale. Before the questions are closed, it says nothing about t and the place of rest.
                var cart = b.E.Scene.Props.First(p => p.Model.Name == "PatternsExamCamera"); var animal = b.E.Scene.Props.First(p => p.Model.Name == "AlgebraGiraffe"); double At(int n) { b.Set("n", n).Wait(0.05); return cart.At.X; }
                double zero = At(0), unit = (At(1) - zero) / move[0]; Close(At(3), zero + (move[0] + move[1] + move[2]) * unit, 1e-6, at + "three moves"); Is(b.Read("Last move") == "?" && b.Read("Place, from O") == "?" && !animal.Visible, at + "the moves are hidden"); b.Set("n", 0).Press("move").Wait(0.5); Is(cart.At.X > zero, at + "the camera moves"); b.Wait(4); Is(b.Read("Moves") == "1", at + "one move");
                foreach (var w in b.E.Questions)
                {
                    w.Show?.Invoke(); b.Wait(0.05); if (w.Number == "1.3") Is(((LabSlider)b.E.Controls.First(c => c.Id == "n")).Max == 4 && !animal.Visible, at + "the place of rest is hidden"); Bench.Answer(w); w.Prove?.Invoke(); b.Wait(0.05);
                    if (w.Number == "1.3") { Close(animal.At.X, zero + end.place * unit, 1e-6, at + "the giraffe"); Is(Math.Abs(cart.At.X - animal.At.X) < 0.12 * unit * move[0], at + "the camera is near the giraffe"); }
                    if (w.Number == "1.6") Is(animal.Visible && cart.At.X <= animal.At.X + 1e-6 && animal.At.X - cart.At.X < 0.8, at + "the camera at the setting x");
                }
            }
        });
        yield return ("exam-patterns-converge-x: any other interval is marked wrong and not refused", () =>
        {
            for (int seed = 1; seed <= 40; seed++) foreach (var typed in new[] { "x > 98765", "x < -98765 or x > 98765", "-98765 < x < 98765", "x = 98765" })
            {
                var b = new Bench("exam-patterns-converge-x", seed); var q = b.Q("Values of x for convergence"); q.Type(typed); Is(q.Codes.Count == 1 && q.Codes[0] != "correct" && !q.Closed, $"seed {seed}: {typed} gave {q.Feedback}");
            }
        });
        yield return ("exam-patterns-converge-x: a wrong t still earns the marks after it", () =>
        {
            int some = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-patterns-converge-x", first = "An unknown in three terms"; var b = new Bench(id, seed); int t = (int)Expr.Read(b.Q(first).Reply.Model).Value + 40;
                var two = System.Text.RegularExpressions.Regex.Matches(AlgebraIn(((ExamProblem)b.E).Problem[2])[0], @"\((t[^)]*)\)").Cast<System.Text.RegularExpressions.Match>().Select(m => Expr.Read(m.Groups[1].Value).At(_ => t)).ToArray(); if (two[1] >= two[0] || two[1] <= 0) continue; some++;
                AlgebraFollows(id, seed, first, t.ToString(), "The sum to infinity", _ => $"{(int)(two[0] * two[0])}/{(int)(two[0] - two[1])}"); AlgebraFollows(id, seed, first, t.ToString(), "The whole distance", _ => $"{(int)(two[0] * two[0])}/{(int)(two[0] - two[1])}");
            }
            Is(some > 10, "the wrong t was not tried");
        });
        yield return ("exam-patterns-bounce-forever: the answers are right when the tower is built cube by cube", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                const string id = "exam-patterns-bounce-forever"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Model(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value;
                // Build the tower as the text says, with 600 cubes.
                int a = (int)NumbersList(e.Problem[1])[0]; double r = Expr.Read(AlgebraIn(e.Problem[1])[0]).Value; Is(a > 40 && r > 0.5 && r < 1, at + "the text"); var edge = new List<double> { a }; for (int i = 1; i < 600; i++) edge.Add(edge[i - 1] * r); double high = edge.Sum();
                Close(Model("A term of a geometric sequence"), edge[2], 1e-9, at + "cube 3"); int some = (int)NumbersList(b.Q("The sum of areas").Ask)[0]; double paper = 0; for (int i = 0; i < some; i++) paper += edge[i] * edge[i]; Close(Model("The sum of areas"), paper, 0.00501, at + "the gold paper");
                double ribbon = Expr.Read(AlgebraIn(b.Q("Which term has this value?").Ask)[0]).Value; var found = Enumerable.Range(1, 600).Where(i => Math.Abs(4 * edge[i - 1] - ribbon) < 1e-9 * ribbon).ToArray(); Is(found.Length == 1 && found[0] == Model("Which term has this value?"), at + "the ribbon");
                var never = b.Q("A value that the sum never reaches"); int goal = (int)NumbersList(never.Ask).Last(); Is(goal > high + 3 && goal < high + 14, at + "the height of the question"); var limits = never.Options.Select(o => o.StartsWith("No") && o.Contains("S_oo") ? Expr.Read(AlgebraIn(o)[0].Split('=')[1]).Value : double.NaN).ToArray(); Close(limits[never.Right], high, 1e-6, at + "S_oo"); Is(limits.Count(v => Math.Abs(v - high) < 1e-6) == 1, at + "one right option");
                double outside = 0; for (int i = 0; i < 599; i++) outside += 4 * edge[i] * edge[i] + edge[i] * edge[i] - edge[i + 1] * edge[i + 1]; Close(Model("The outside of a tower without end"), outside, 1e-6, at + "the painted area"); Is(b.Q("The outside of a tower without end").Reply.Judge(Exact.Fixed(outside, 2)).Is == Judged.Right, at + "the rounded area");
                var rule = Expr.Read(AlgebraIn(b.Q("The sum of 1/T_n").Ask)[0].Split('=')[1]); double litres = 0; for (int i = 1; i <= 60; i++) litres += 1 / rule.At(_ => i); Close(Model("The sum of 1/T_n"), litres, 1e-9, at + "the paint");
                foreach (var w in b.E.Questions.Where(w => w.Reply != null)) foreach (var slip in w.Slips) Is(w.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code);
                if (seed > 40) continue;
                // The cubes in the scene, from their corners. Before the questions are closed, the readings hide the answers.
                List<(double low, double high, double wide)> Drawn() => b.E.Scene.Shapes.Take(4).SelectMany(s => Enumerable.Range(0, s.Points.Length / 72).Select(k => { var c = s.Points.Skip(72 * k).Take(72).ToArray(); double[] P(int j) => c.Where((_, i) => i % 3 == j).ToArray(); return (P(1).Min(), P(1).Max(), P(0).Max() - P(0).Min()); })).OrderBy(x => x.Item1).ToList();
                b.Set("n", 9).Wait(0.05); var cubes = Drawn(); double unit = cubes[0].wide / a; Is(cubes.Count == 9, at + "nine cubes"); for (int i = 0; i < 9; i++) { Close(cubes[i].wide, edge[i] * unit, 1e-6, at + "an edge"); Close(cubes[i].high - cubes[i].low, edge[i] * unit, 1e-6, at + "a height"); Close(cubes[i].low, i == 0 ? 0 : cubes[i - 1].high, 1e-6, at + "on top of the cube below"); }
                Is(b.Read("Edge of the top cube") == "?" && b.Read("Height") == "?", at + "the readings are hidden"); b.Set("n", 3).Wait(0.05); Is(b.Read("Edge of the top cube") == "?", at + "cube 3 is hidden");
                foreach (var w in b.E.Questions)
                {
                    w.Show?.Invoke(); b.Wait(0.05); if (w.Number == "1.4") Is(b.Read("Height") == "?" && !b.E.Scene.Signs.Any(s => s.Visible && s.Text == $"{Quest.Text.Num(high, 2)} cm"), at + "the height is hidden");
                    Bench.Answer(w); w.Prove?.Invoke(); b.Wait(0.05);
                    if (w.Number == "1.3") Close(NumbersList(b.Read("Edge of the top cube"))[0], ribbon / 4, 0.0051, at + "the cube with the ribbon");
                    if (w.Number == "1.4") { Close(Drawn().Last().high, high * unit, 0.001, at + "the height of the tower"); Close(NumbersList(b.Read("Height"))[0], high, 0.0051, at + "the reading of the height"); }
                    if (w.Number == "1.6") { var row = Drawn(); for (int i = 1; i < 5; i++) Close(Math.Pow(row.OrderByDescending(x => x.wide).ElementAt(i - 1).wide / row.OrderByDescending(x => x.wide).ElementAt(i).wide, 2), rule.At(_ => i + 1) / rule.At(_ => i), 1e-6, at + "the areas of the loose cubes"); }
                }
            }
        });
        yield return ("exam-patterns-two-in-one: the answers are right when every pipe and every light is counted", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                const string id = "exam-patterns-two-in-one", mixed = "An unknown from the sum of a mixed pattern", same = "Two sequences with the same first term", powers = "The terms that are not powers of another number"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Model(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value;
                // Go on with the row pipe by pipe, for any x: a blue pipe comes from the blue one before it, and an orange pipe from the orange one before it.
                var six = AlgebraIn(e.Problem[1])[0].Split('=')[1].Split(';').Take(6).Select(s => Expr.Read(s)).ToArray();
                double[] Garden(double x, int many) { var row = six.Select(s => s.At(_ => x)).ToList(); Close(row[4] - row[2], row[2] - row[0], 1e-9, at + "arithmetic"); Close(row[5] / row[3], row[3] / row[1], 1e-9, at + "geometric"); while (row.Count < many) { int i = row.Count; row.Add(i % 2 == 0 ? 2 * row[i - 2] - row[i - 4] : row[i - 2] * row[i - 2] / row[i - 4]); } return row.Take(many).ToArray(); }
                var pair = b.Q("The next two terms of a mixed pattern").Reply; var terms = pair.Model.Split(';').Select(s => Expr.Read(s)).ToArray(); foreach (double v in new[] { 3.0, 17, 40 }) { Close(terms[0].At(_ => v), Garden(v, 8)[6], 1e-9, at + "P_7"); Close(terms[1].At(_ => v), Garden(v, 8)[7], 1e-9, at + "P_8"); }
                Is(pair.Judge($"{Garden(0, 8)[6]} + x ; {Garden(0, 8)[7]}").Is == Judged.Right && pair.Judge($"x ; {Garden(0, 8)[7]}") is var half && half.Is == Judged.Wrong && half.Part == 0.5 && pair.Judge("x + 1").Is == Judged.Unread, at + "the marking of two terms");
                int place = int.Parse(AlgebraIn(b.Q("A term with a large position").Ask)[0].Substring(2)); Close(Model("A term with a large position"), Garden(1, place)[place - 1], 1e-9, at + "the orange pipe");
                var said = NumbersList(b.Q(mixed).Ask); int many = (int)said[0]; double total = said[1]; var fits = Enumerable.Range(1, 200).Where(v => Math.Abs(Garden(v, many).Sum() - total) < 1e-6).ToArray(); Is(fits.Length == 1 && fits[0] == Model(mixed) && Garden(fits[0], many).All(v => v >= 1) && place <= many, at + "x");
                // The two rows: add the pipes one by one, for every a.
                var ask = AlgebraIn(b.Q(same).Ask); double d = Expr.Read(ask[1].Split('=')[1]).Value, r = Expr.Read(ask[2].Split('=')[1]).Value; var plain = NumbersList(b.Q(same).Ask.Substring(b.Q(same).Ask.IndexOf("The sum of"))); int first = (int)plain[0];
                double More(double one) { double s = 0, p = one, q = one; for (int i = 0; i < first; i++) { s += p; p += d; } for (int i = 0; i < 300; i++) { s -= q; q *= r; } return s; } var starts = Enumerable.Range(1, 300).Where(v => Math.Abs(More(v) - plain[1]) < 1e-6).ToArray(); Is(starts.Length == 1 && starts[0] == Model(same), at + "a");
                // The light show: try for every number if it is a power.
                var rule = Expr.Read(AlgebraIn(b.Q(powers).Ask)[1].Split('=')[1]); var text = b.Q(powers).Ask; int four = (int)NumbersList(text).Last(), steps = (int)NumbersList(text.Substring(text.IndexOf("The show has")))[0]; bool Power(long v) { while (v % four == 0) v /= four; return v == 1; } long yellow = 0; for (int i = 1; i <= steps; i++) { long v = (long)Math.Round(rule.At(_ => i)); if (!Power(v)) yellow += v; } Is(yellow == Model(powers), at + "the yellow lights");
                foreach (var w in b.E.Questions) foreach (var slip in w.Slips) { Is(w.Reply.Judge(slip.Typed()).Is == Judged.Wrong, at + slip.Code); Is(w.Reply.Same(slip.Typed(), slip.Typed()), at + "the slip is found: " + slip.Code); }
                if (seed > 40) continue;
                // The pipes in the scene: 48 corners for each one. The row and the two groups have the same pipes.
                (double at, double high)[] Pipes(int s) => Enumerable.Range(0, b.E.Scene.Shapes[s].Points.Length / 144).Select(k => { var c = b.E.Scene.Shapes[s].Points.Skip(144 * k).Take(144).ToArray(); return (c.Where((_, i) => i % 3 == 0).Take(12).Average(), c.Where((_, i) => i % 3 == 1).Max()); }).ToArray();
                void Same(double x, string what) { var row = Garden(x, many); var blue = Pipes(0); var orange = Pipes(1); Is(blue.Length == (many + 1) / 2 && orange.Length == many / 2, at + "the number of pipes" + what); double unit = blue[0].high / row[0]; for (int i = 0; i < many; i++) Close((i % 2 == 0 ? blue : orange)[i / 2].high, Math.Max(row[i] * unit, 0.02), 1e-6, at + "a pipe" + what); }
                b.Set("x", 100).Set("n", many).Wait(0.05); if (Garden(100, many).All(v => v > 0)) Same(100, " in the row"); Is(Pipes(0)[1].at > Pipes(1)[0].at, at + "they take turns"); b.Press("sort").Wait(2); Is(Pipes(0).Max(p => p.at) < Pipes(1).Min(p => p.at), at + "they are sorted"); Is(b.E.Scene.Signs.Count(s => s.Visible && s.Text == "?") == many - 6, at + "the hidden lengths");
                foreach (var w in b.E.Questions)
                {
                    w.Show?.Invoke(); b.Wait(0.05); Bench.Answer(w); w.Prove?.Invoke(); b.Wait(2);
                    if (w.Number == "1.3") Same(fits[0], " with x");
                    if (w.Number == "1.4") { var blue = Pipes(0); var orange = Pipes(1); double unit = blue[0].high / starts[0]; Close(orange[0].high, blue[0].high, 1e-9, at + "the same first pipe"); for (int i = 0; i < 8; i++) { Close(blue[i].high, (starts[0] + d * i) * unit, 1e-6, at + "row A"); Close(orange[i].high, Math.Max(starts[0] * Math.Pow(r, i) * unit, 0.02), 1e-6, at + "row B"); } }
                    if (w.Number == "1.5") { long square = 0, other = 0; for (int i = 1; rule.At(_ => i) <= (four == 4 ? 130 : 250); i++) { long v = (long)Math.Round(rule.At(_ => i)); if (Power(v)) square += v; else other += v; } int Lamps(string colour) => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == colour).Sum(s => s.Points.Length / 72); Is(Lamps("F8FAFC") == square && Lamps("FBBF24") == other, at + "the lights in the scene"); }
                }
            }
        });
    }
}
