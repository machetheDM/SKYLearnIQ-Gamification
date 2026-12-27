// Tests of the Mathematics activities of the topic Statistics. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsStatistics()
    {
        yield return ("move-the-mean: every round can be solved, and the beam is level exactly at the mean", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("move-the-mean", seed);
                // The balls and the pivot in the scene say where the beam is level: the distances must cancel.
                double Turning() { double at = b.E.Scene.Props[0].At.X; return b.E.Scene.Props.Where(p => p.Model.Name == "StatisticsNetball" && p.Visible).Sum(p => p.At.X - at); }
                b.E.Record(); Is(b.E.Table.Rows.Count == 0, "the first pivot must not be right"); Is(Math.Abs(Turning()) > 0.5, "the beam starts tilted");
                var goals = NumbersList(b.Read("Goals")); double lowest = Enumerable.Range(0, 41).Select(i => i / 2.0).OrderBy(p => goals.Sum(g => (g - p) * (g - p))).First();        // the mean has the smallest sum of squares
                b.Set("pivot", lowest).Wait(6); Close(Turning(), 0, 0.02, $"seed {seed}: balance"); Close(b.E.Scene.Props[1].Turn.Z, 0, 0.05, "level"); b.Record(); b.Press("next").Wait(0.1);
                double given = NumbersList(b.E.Message.Split(new[] { "is " }, StringSplitOptions.None)[1])[0]; int hits = 0, right = -1; for (int g = 0; g <= 20; g++) { b.Set("value", g).Wait(0.02); int n = b.E.Table.Rows.Count; if (Math.Abs(NumbersList(b.Read("Goals")).Average() - given) < 1e-9) { hits++; right = g; } }
                Is(hits == 1 && right != 10, $"seed {seed}: one place for the lost ball"); b.Set("value", right).Wait(6); Close(Turning(), 0, 0.02, "balance in round 2"); b.Record(); b.Press("next").Wait(0.1);
                b.E.Record(); Is(b.E.Table.Rows.Count == 2, "the third round is not solved at the start"); double mean = NumbersList(b.Read("Goals")).Average(); for (int i = 1; i <= 7; i++) b.Set("which", i).Set("value", mean); b.Wait(0.1).Record();
                Close(b.E.Table.Rows[2][3].Number, 0, 1e-9, "no spread"); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("move-the-mean: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("move-the-mean", seed); Question Q(string c) => b.Q(c); double A(string c) => Expr.Read(Q(c).Reply.Model).Value; List<double> After(string text, string word) => NumbersList(text.Substring(text.IndexOf(word) + word.Length));
                var x = After(Q("Mean of a list").Ask, "matches:"); Is(x.Count == 8, "eight values"); Close(x.Sum(v => v - A("Mean of a list")), 0, 1e-9, "the distances to the mean cancel");
                double pairs = 0; for (int i = 0; i < 8; i++) for (int j = 0; j < i; j++) pairs += (x[i] - x[j]) * (x[i] - x[j]); double sd = Math.Sqrt(pairs) / 8;            // σ from the differences between the values, without the mean
                Close(A("Standard deviation with a calculator"), sd, 0.005 + 1e-9, "sigma"); Close(A("Variance"), pairs / 64, 0.005 + 1e-9, "variance"); Is(Q("Variance").Reply.Judge(Quest.Text.Num(Math.Round(sd, 2) * Math.Round(sd, 2), 2)).Is == Judged.Right, "the square of the rounded standard deviation"); Close(x.Count(v => (v - x.Average()) * (v - x.Average()) < pairs / 64), A("Within one standard deviation"), 1e-9, "inside");
                var six = After(Q("Missing value from a given mean").Ask, "scored"); double m = After(Q("Missing value from a given mean").Ask, "mean is")[0]; var fits = Enumerable.Range(0, 60).Where(v => Math.Abs((six.Take(6).Sum() + v) / 7 - m) < 1e-9).ToArray(); Is(fits.Length == 1 && fits[0] == A("Missing value from a given mean"), "the lost value");
                var far = After(Q("One far value and the mean").Ask, "scored"); var old = far.Take(7).ToList(); var now = old.ToList(); Is(far[8] == old.Max(), "it is the largest value"); now[now.LastIndexOf(old.Max())] = far[7]; Close(now.Average() - old.Average(), 1, 1e-9, "the mean goes up by 1"); Close(StatisticsMedian(now), StatisticsMedian(old), 1e-9, "the same median"); Is(Q("One far value and the mean").Options[Q("One far value and the mean").Right].StartsWith("The mean becomes 1 larger, and the median stays"), "words");
                var two = After(Q("Mean of two groups together").Ask, "first"); var all = Enumerable.Repeat(two[1], (int)two[0]).Concat(Enumerable.Repeat(two[3], (int)two[2])).ToList(); Is(all.Count == 10, "ten matches"); Close(all.Average(), A("Mean of two groups together"), 1e-9, "both groups");
                Is(Q("Adding the same number to every value").Options[Q("Adding the same number to every value").Right].EndsWith("the standard deviation stays the same"), "words");
            }
        });
        yield return ("move-the-mean: a wrong mean still earns the marks for counting, and balls can be dragged", () =>
        {
            var b = new Bench("move-the-mean", 5); var s = b.E.Scene; var x = NumbersList(b.Q("Mean of a list").Ask.Split(':')[1]).ToList(); double wrong = x.Average() + 3, sd = Expr.Read(b.Q("Standard deviation with a calculator").Reply.Model).Value;
            b.Q("Mean of a list").Type($"{wrong}".Replace('.', ',')); b.Q("Mean of a list").Type($"{wrong}".Replace('.', ',')); Is(b.Q("Mean of a list").Closed && b.Q("Mean of a list").Got == 0, "a wrong mean"); Bench.Answer(b.Q("Standard deviation with a calculator"));
            b.Q("Within one standard deviation").Type($"{x.Count(v => Math.Abs(v - wrong) < sd)}"); Is(b.Q("Within one standard deviation").Got == 2, "consistent accuracy");
            var eye = new V3(0, 4, -30); s.Drag("pivot", eye, new V3(-3, 0.75, -1.1) - eye); b.Wait(0.1); Close(s.Props[0].At.X, -3, 1e-6, "the pivot follows the finger");
        });
        yield return ("box-and-whisker: every round can be solved by looking at the taxis", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("box-and-whisker", seed);
                // What a learner sees: the signs above the taxis, from left to right.
                List<double> Row() => b.E.Scene.Signs.Where(s => s.Visible && s.At.Y > 7 && s.Text.All(char.IsDigit) && s.Text != "").OrderBy(s => s.At.X).Select(s => double.Parse(s.Text)).ToList();
                for (int round = 0; round < 3; round++)
                {
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "nothing to record yet"); var start = Row(); Is(start.Count == 11 && start.Distinct().Count() == 11, "eleven different times");
                    if (round < 2)
                    {
                        Is(!start.SequenceEqual(start.OrderBy(v => v)), "not in order at first"); int moves = 0; while (!Row().SequenceEqual(start.OrderBy(v => v))) { b.Press("one").Wait(2); Is(++moves <= 4, "four moves are enough"); }
                        Is(b.Read("Median") == "?" && b.Read("`IQR`") == "?", "hidden"); foreach (int wrong in new[] { 5, 7 }) { b.Set("spot", wrong).Press("choose"); Is(b.Read("Median") == "?", "a wrong tap does not count"); }
                        foreach (int bay in new[] { 6, 3, 9 }) b.Set("spot", bay).Press("choose"); b.Wait(0.1);
                    }
                    // The five numbers in another way: at a quartile, 3 of 11 values are at most this large, and 9 are at least this large.
                    var x = Row(); double At(int most) => x.Single(v => x.Count(u => u <= v) == most); double q1 = At(3), q3 = At(9), limit = q3 + 1.5 * (q3 - q1);
                    Is(b.Read("`Q_1`") == Quest.Text.Num(q1) && b.Read("Median") == Quest.Text.Num(At(6)) && b.Read("`Q_3`") == Quest.Text.Num(q3) && b.Read("`IQR`") == Quest.Text.Num(q3 - q1), $"seed {seed}: the five numbers");
                    if (round == 1) { Is(x.Count(v => v > limit || v < q1 - 1.5 * (q3 - q1)) == 1 && x.Max() > limit, "one outlier"); b.Set("spot", 4).Press("choose"); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "not the outlier"); b.Set("spot", 11).Press("choose"); }
                    if (round == 2) { Is(limit < 59.5 && x.Max() < limit, "it fits on the wall"); for (int t = 40; t <= 60 && b.E.Table.Rows.Count == 2; t++) { b.Set("last", t); b.E.Record(); if (b.E.Table.Rows.Count == 3) Is(t > limit && t - 1 <= limit, $"seed {seed}: the first outlier is {t}, limit {limit}"); } }
                    else b.Record();
                    Is(b.E.Table.Rows.Count == round + 1, $"seed {seed}: round {round + 1} is recorded, {b.E.Message}"); if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("box-and-whisker: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("box-and-whisker", seed); Question Q(string c) => b.Q(c); double A(string c) => Expr.Read(Q(c).Reply.Model).Value;
                var x = NumbersList(Q("Median of a list").Ask.Split(':')[1]); Is(x.Count == 11, "eleven"); double At(int most) => x.Single(v => x.Count(u => u <= v) == most); double q1 = At(3), m = At(6), q3 = At(9);
                Close(A("Median of a list"), m, 1e-9, "median"); Close(A("Interquartile range"), q3 - q1, 1e-9, "IQR"); Close(A("Limit for outliers"), 2.5 * q3 - 1.5 * q1, 1e-9, "limit"); Is(x.Max() > A("Limit for outliers") && x.Count(v => v > A("Limit for outliers")) == 1, "one outlier");
                var skew = Q("Skewness from a box"); var s = NumbersList(skew.Ask.Split('(')[1].Split(')')[0]); bool right = s[4] - s[2] > s[2] - s[0] && s[3] - s[2] > s[2] - s[1]; bool even = s[4] - s[2] == s[2] - s[0] && s[3] - s[2] == s[2] - s[1]; Is(even || right || s[4] - s[2] < s[2] - s[0] && s[3] - s[2] < s[2] - s[1], "clearly skewed"); string words = skew.Options[skew.Right]; Is(even ? words.StartsWith("Symmetrical") : words.StartsWith(right ? "Skewed to the right" : "Skewed to the left") && words.Contains(right ? "above the median are" : "below the median are"), "skewness");
                var pull = Q("Skewness from the mean and the median"); var mm = NumbersList(pull.Ask); Is(pull.Options[pull.Right].StartsWith(mm[1] > mm[0] + 1 ? "Skewed to the right" : mm[1] < mm[0] - 1 ? "Skewed to the left" : "Symmetrical"), "mean and median");
                var both = Q("Comparing two boxes"); var g = both.Ask.Split('('); var a = NumbersList(g[1].Split(')')[0]); var c = NumbersList(g[2].Split(')')[0]); Is(c[2] > a[2] && c[3] - c[1] > a[3] - a[1] && both.Rights.Length == 3, "Rank B"); foreach (int r in both.Rights) Is(!both.Options[r].Contains("mean") && !both.Options[r].StartsWith("There were"), "the right statements"); Is(both.Rights.Any(r => both.Options[r].Contains($"longer than {a[3]} minutes")), "the upper quartile of A");
                var part = Q("Quarters of the data"); var n = NumbersList(part.Ask); double edge = n[n.Count - 1]; bool above = part.Ask.Contains("longer than"); int cut = n.GetRange(1, 5).IndexOf(edge); Close(A("Quarters of the data"), n[0] * (above ? 4 - cut : cut) / 4, 1e-9, "quarters");
            }
        });
        yield return ("box-and-whisker: taxis can be dragged and tapped", () =>
        {
            var b = new Bench("box-and-whisker", 4); var s = b.E.Scene; List<double> Row() => s.Signs.Where(t => t.Visible && t.At.Y > 7 && t.Text != "" && t.Text.All(char.IsDigit)).OrderBy(t => t.At.X).Select(t => double.Parse(t.Text)).ToList();
            for (int i = 0; i < 11; i++) { var now = Row(); double least = now.OrderBy(v => v).ElementAt(i); var sign = s.Signs.First(t => t.Visible && t.Text == $"{least}" && t.At.Y > 7); var grip = s.Handles.OrderBy(h => Math.Abs(h.At.X - sign.At.X)).First(); var eye = new V3(0, 6, -35); if (!grip.Enabled()) break; s.Drag(grip.Id, eye, new V3(i * 2 - 10, 6.4, -0.2) - eye); b.Wait(2); }
            Is(Row().SequenceEqual(Row().OrderBy(v => v)), "in order after dragging"); foreach (int bay in new[] { 5, 2, 8 }) { var taxi = s.Props.Where(p => p.Tap != "").OrderBy(p => p.At.X).ElementAt(bay); ((LabButton)b.E.Controls.First(c => c.Id == taxi.Tap)).Press(); } b.Record();
        });
        yield return ("histogram-to-ogive: the ogive can be built from the bars, and read", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("histogram-to-ogive", seed); var plane = b.E.Scene.Planes[0];
                var bars = b.E.Scene.Signs.Where(s => s.Visible && s.At.Y > 8 && s.Text != "" && s.Text.All(char.IsDigit) && s.Colour == "1D4ED8").OrderBy(s => s.At.X).Select(s => int.Parse(s.Text)).ToArray(); Is(bars.Length == 5 && bars.Sum() == 60, $"seed {seed}: {string.Join(",", bars)}");
                b.E.Record(); Is(b.E.Table.Rows.Count == 0, "nothing to read yet"); int so = bars[0];
                for (int k = 1; k < 5; k++)
                {
                    foreach (var (t, n) in new[] { (17.5 + 5 * k, so + bars[k]), (20.0 + 5 * k, bars[k]), (15.0 + 5 * k, so) }) { string task = b.E.Message; b.Set("time", t).Set("count", n).Press("plot"); Is(b.E.Message != task && !b.E.Message.StartsWith("Next") && !b.E.Message.StartsWith("All 60"), $"seed {seed}: a wrong point ({t} ; {n}) must not count"); }
                    so += bars[k]; b.Set("time", 20 + 5 * k).Set("count", so).Press("plot"); Is(b.E.Message.StartsWith(k < 4 ? "Next point" : "All 60"), b.E.Message); b.Wait(3);
                    Is(b.Read("Finished") == $"{so} of 60", $"seed {seed}: the runners who crossed the line: {b.Read("Finished")}");
                }
                b.Set("time", 15).Set("count", 0).Press("plot"); double before = 0;
                foreach (int n in new[] { 15, 30, 45 })
                {
                    b.Set("runner", n - 3); b.E.Record(); b.Set("runner", n).Wait(4).Record(); double time = b.E.Table.Rows[b.E.Table.Rows.Count - 1][2].Number; Is(time > before, "later"); before = time;
                    Is(b.Read("Finished") == $"{n} of 60", $"seed {seed}: at that time {n} runners are in, not {b.Read("Finished")}"); int at = Enumerable.Range(1, 5).First(i => bars.Take(i).Sum() >= n) - 1; Is(time >= 15 + 5 * at - 1e-6 && time <= 20 + 5 * at + 1e-6, "in the right class");
                }
                Is(b.E.Table.Rows.Count == 3, "three rows"); var eye = plane.At(30, 30) + new V3(0, 0, -30); b.E.Scene.Drag("point", eye, plane.At(10, 21, 8) - eye); Is(b.E.Controls.OfType<LabSlider>().First(c => c.Id == "runner").Value == 21, "the grip on the axis moves the reader"); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("histogram-to-ogive: the polygon can be drawn by hand, and each mistake has its own help", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("histogram-to-ogive", seed); var q = b.Q("Draw a frequency polygon"); var f = b.Q("Cumulative frequency").Gaps.Rows.Select(r => int.Parse(Gaps.Columns(r)[1])).ToArray(); var plane = b.E.Scene.Planes[0];
                q.CheckDrawing(); Is(!q.Closed && q.Codes.Count == 0 && !b.E.Controls.First(c => c.Id == "left").Visible(), "press Show me first");
                void Draw(Bench on, double shift, Func<int, double> high, bool ground) { on.Q("Draw a frequency polygon").Show(); for (int i = 0; i < 7; i++) on.Pick("corner", "ABCDEFG".Substring(i, 1)).Set("left", i == 0 ? 12.5 : i == 6 ? 42.5 : 10 + 5 * i + shift).Set("high", i == 0 || i == 6 ? ground ? 0 : 1 : high(i - 1)); }
                foreach (var (code, shift, high, ground) in new (string, double, Func<int, double>, bool)[] { ("polygon-in-the-air", 2.5, i => f[i], false), ("polygon-at-end", 5, i => f[i], true), ("polygon-at-start", 0, i => f[i], true), ("polygon-cumulative", 2.5, i => f.Take(i + 1).Sum(), true) })
                { var c = new Bench("histogram-to-ogive", seed); Draw(c, shift, high, ground); var w = c.Q(q.Concept); w.CheckDrawing(); Is(!w.Closed && w.Codes[0] == code, $"seed {seed}: {w.Codes[0]} is not {code}"); }
                // Drag every point with the pointer, in another order.
                q.Show(); b.Wait(0.2); for (int i = 0; i < 7; i++) { int to = 6 - i; var h = b.E.Scene.Handles.First(x => x.Id == "corner" + i); var eye = h.At + new V3(0, 0, -30); b.E.Scene.Drag("corner" + i, eye, plane.At(12.5 + 5 * to, to == 0 || to == 6 ? 0 : f[to - 1], 8) - eye); b.Wait(0.05); }
                q.CheckDrawing(); Is(q.Got == 2, $"seed {seed}: dragged: {q.Feedback}"); b.Press("back"); b.Wait(0.2); Is(!b.E.Controls.First(c => c.Id == "left").Visible(), "back to the fun run");
            }
        });
        yield return ("histogram-to-ogive: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("histogram-to-ogive", seed); Question Q(string c) => b.Q(c); double A(string c) => Expr.Read(Q(c).Reply.Model).Value;
                var gaps = Q("Cumulative frequency").Gaps; var f = gaps.Rows.Select(r => int.Parse(Gaps.Columns(r)[1])).ToArray(); Is(f.Sum() == 50, "fifty runners"); for (int i = 0; i < 3; i++) Is(gaps.All[i].Options[gaps.All[i].Right] == $"{50 - f.Skip(i + 2).Sum()}", "counted from the end");
                var all = f.SelectMany((n, i) => Enumerable.Repeat(17.5 + 5 * i, n)).ToList(); Is(all.Count == 50, "one time for each runner"); Close(A("Estimated mean"), all.Average(), 0.005 + 1e-9, "mean");
                // Straight lines between the points of the ogive are another good reading: they must be marked right too.
                double Straight(double n) { int i = 0; double sum = 0; while (sum + f[i] < n) sum += f[i++]; return 15 + 5 * i + 5 * (n - sum) / f[i]; }
                Is(Q("Median from an ogive").Reply.Judge(Quest.Text.Num(Straight(25), 1)).Is == Judged.Right, $"seed {seed}: median {Straight(25)} against {A("Median from an ogive")}"); double iqr = Straight(37.5) - Straight(12.5); Is(Q("Interquartile range from an ogive").Reply.Judge(Quest.Text.Num(iqr, 1)).Is == Judged.Right, $"seed {seed}: IQR {iqr} against {A("Interquartile range from an ogive")}");
                var modal = NumberLine.Read(Q("Modal class").Reply.Model); int most = all.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Count(); foreach (var g in all.GroupBy(v => v)) Is(modal.Has(g.Key) == (g.Count() == most), "modal class");
                var asked = NumbersList(Notation.Split(Q("Point on the ogive").Ask)[1]); var p = NumbersIn(Q("Point on the ogive").Reply.Model); Close(p.x, asked[1], 1e-9, "the end of the class"); Close(p.y, all.Count(v => v < asked[1]), 1e-9, "everybody so far");
                // The right polygon has as much area below it as the bars, and a corner at each time and height that the list gives.
                var draw = Q("Draw a frequency polygon"); draw.Solve(); b.Wait(0.1); double Of(string id) => b.E.Controls.OfType<LabSlider>().First(c => c.Id == id).Value; var corner = new List<(double x, double y)>(); for (int i = 0; i < 7; i++) { b.Pick("corner", "ABCDEFG".Substring(i, 1)); corner.Add((Of("left"), Of("high"))); }
                foreach (var (x, y) in corner) Close(y, all.Count(v => v == x), 1e-9, "corner"); Close(corner.Zip(corner.Skip(1), (u, v) => (v.x - u.x) * (u.y + v.y) / 2).Sum(), 250, 1e-9, "area"); draw.CheckDrawing(); Is(draw.Got == 2, "drawn");
                double cut = NumbersList(Q("Percentage above a value").Ask)[1]; Close(A("Percentage above a value"), 100.0 * all.Count(v => v > cut) / 50, 1e-9, "percentage");
            }
        });
        yield return ("regression-line: no other line has a smaller sum, and the table shows the point M", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("regression-line", seed); double Sum() => NumbersList(b.Read("Sum of the squares"))[0]; b.E.Step(0.02);
                // Look for the smallest sum as a patient learner does: one grip and then the other, down to one step.
                double l = 60, r = 60, best = Sum(); b.Record(); foreach (int step in new[] { 20, 8, 3, 1 }) for (int turn = 0; turn < 12; turn++) foreach (var (dl, dr) in new[] { (step, 0), (-step, 0), (0, step), (0, -step), (step, step), (-step, -step), (step, -step), (-step, step) }) { b.Set("left", l + dl).Set("right", r + dr); double now = Sum(); if (now < best) { best = now; l = Math.Max(0, Math.Min(120, l + dl)); r = Math.Max(0, Math.Min(120, r + dr)); } }
                b.Set("left", l).Set("right", r).Wait(0.1).Record(); b.Set("left", l > 60 ? l - 9 : l + 9).Wait(0.1).Record(); b.Set("right", r > 60 ? r - 9 : r + 9).Wait(0.1); b.E.Record(); Is(b.E.Table.Rows.Count == 3 && !b.E.QuestionsOpen, "the questions need the least squares line"); b.Press("least").Wait(0.1).Record(); var rows = b.E.Table.Rows;
                Is(rows[3][3].Number <= best + 0.51 && rows.Take(3).All(q => q[3].Number > rows[3][3].Number - 1e-9), $"seed {seed}: {best} by searching, {rows[3][3].Number} from the formula"); Is(best < rows[3][3].Number * 1.03 + 6, "searching comes close"); Close(rows[3][4].Number, 0, 1e-6, "through M"); Close(rows[1][1].Number + 19 * rows[1][2].Number, l, 1e-6, "a and b belong to the grips");
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("regression-line: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("regression-line", seed); Question Q(string c) => b.Q(c); var pairs = Q("The mean point").Ask.Split('(').Skip(2).Select(t => NumbersIn(t.Split(')')[0])).ToArray(); var x = pairs.Select(q => q.x).ToList(); var y = pairs.Select(q => q.y).ToList(); Is(x.Count == 10 && y.Count == 10, "ten pairs");
                // The normal equations, solved with Cramer's rule, and r from the two gradients.
                double sx = x.Sum(), sy = y.Sum(), sxx = x.Sum(v => v * v), syy = y.Sum(v => v * v), sxy = x.Zip(y, (u, v) => u * v).Sum(), det = 10 * sxx - sx * sx, a = (sy * sxx - sx * sxy) / det, g = (10 * sxy - sx * sy) / det, other = (10 * sxy - sx * sy) / (10 * syy - sy * sy), r = Math.Sign(g) * Math.Sqrt(g * other);
                var m = NumbersIn(Q("The mean point").Reply.Model); Close(m.x, sx / 10, 1e-9, "mean x"); Close(m.y, sy / 10, 1e-9, "mean y"); Close(a + g * m.x, m.y, 1e-9, "the line passes through M");
                var own = Q("Equation of the least squares line").Reply; string D(double v, int n) => v.ToString("F" + n, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ','); Is(own.Judge($"y = {D(a, 2)} - {D(-g, 2)}x").Is == Judged.Right && own.Judge($"ŷ = {D(g, 4)}x + {D(a, 4)}").Is == Judged.Right && own.Judge($"{D(a, 2)}{D(g, 2)}x").Is == Judged.Right, $"seed {seed}: {own.Model}"); Is(own.Judge($"y = {D(a, 2)} + {D(-g, 2)}x").Is == Judged.Wrong && own.Judge($"y = {D(g, 2)} + {D(a, 2)}x").Code == "a-and-b-swapped", "wrong lines"); Is(own.Judge("y = a + bx").Is == Judged.Unread, "letters");
                Close(Expr.Read(Q("Correlation coefficient").Reply.Model).Value, r, 0.005 + 1e-9, "r"); double at = NumbersList(Q("Predicting with the line").Ask)[0]; Is(at > x.Min() && at < x.Max() && !x.Contains(at), "inside the data"); var guess = Q("Predicting with the line").Reply; foreach (double v in new[] { a + g * at, Math.Round(a, 2) + Math.Round(g, 2) * at }) Is(guess.Judge(D(v, 2)).Is == Judged.Right, "prediction");
                var lines = Q("Predicting with the line").Working(); var said = NumbersList(lines[0]); Close(NumbersList(lines[1]).Last(), said[0] - Math.Abs(said[1]) * at, 0.005 + 1e-9, "the working agrees with its own substitution"); Close(NumbersList(lines[2])[0], a + g * at, 0.005 + 1e-9, "all the digits");
                Is(Q("Strength and direction").Options[Q("Strength and direction").Right].StartsWith("Strong and negative") && r < -0.85, "words"); Is(Q("What the gradient means").Options[Q("What the gradient means").Right].Contains(D(-g, 1)) || Math.Abs(g - Math.Round(g)) < 0.051, "gradient");
            }
        });
        yield return ("regression-line: points can be dragged, and a wrong line still earns the marks for the prediction", () =>
        {
            var b = new Bench("regression-line", 3); foreach (int h in new[] { 40, 50, 70 }) b.Set("left", h).Record(); b.Press("least").Wait(0.1).Record(); b.Press("points").Wait(0.1); var s = b.E.Scene; var plane = s.Planes[0];
            for (int i = 1; i <= 8; i++) b.Set("day", i).Set("sold", 100 - 9 * i); double before = NumbersList(b.Read("`r`"))[0]; var grip = s.Handles.First(h => h.Id == "day1"); b.Wait(0.1); var eye = grip.At + new V3(0, 0, -30); s.Drag("day1", eye, plane.At(20, 111, 9) - eye); b.Wait(0.1); Is(s.Handles.First(h => h.Id == "day1").At.Y > plane.At(0, 110).Y, "dragged");
            var q = b.Q("Equation of the least squares line"); q.Type("y = 90 - 1,5x"); q.Type("y = 90 - 1,5x"); Is(q.Closed && q.Got == 0, "a wrong line"); var p = b.Q("Predicting with the line"); double at = NumbersList(p.Ask)[0]; p.Type((90 - 1.5 * at).ToString(System.Globalization.CultureInfo.InvariantCulture)); Is(p.Got == 2, "consistent accuracy");
        });
        yield return ("predict-or-not: the line is close inside the data and far off outside, and the soil changes r but not the line", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("predict-or-not", seed); var s = b.E.Scene; var plane = s.Planes[0]; double One(string n) => NumbersList(b.Read(n))[0];
                Is(b.Read("Real plant") == "?", "hidden"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "decide first");
                foreach (int x in new[] { 6, 9 }) { b.Set("age", x).Press("trust"); double off = Math.Abs(One("Line says") - One("Real plant")); Is(b.E.Message.Contains($"the line is {off} cm off"), $"seed {seed}: {b.E.Message}"); b.Record(); Close(b.E.Table.Rows.Last()[3].Number, off, 1e-9, "the table agrees with the readings"); } b.Set("age", 8).Press("trust"); b.E.Record(); Is(b.E.Table.Rows.Count == 2, "two ages inside are enough"); b.Set("age", 20).Press("doubt").Wait(3);
                // The plant beside the pole is as high as the reading says, on the scale of the axis.
                var plant = s.Props.Single(p => p.Visible && p.Model.Name.StartsWith("StatisticsMaize")); Close(plant.Scale * 10, plane.At(0, One("Real plant")).Y, 0.05, "the plant on the scale of the axis"); b.Record(); b.Set("age", 1).Press("doubt").Record(); Is(b.E.QuestionsOpen, "open");
                var rows = b.E.Table.Rows; double Off(int i) => rows[i][3].Number; Is(Off(0) <= 20 && Off(1) <= 20 && Off(2) >= 100, $"seed {seed}: {Off(0)}, {Off(1)}, {Off(2)}"); foreach (var row in rows) Close(Math.Abs(row[1].Number - row[2].Number), row[3].Number, 1e-9, "the difference");
                // The heights that the learner sees rise with the age, and the line in the formula gives the readings.
                double last = -1; for (int x = 0; x <= 20; x++) { b.Set("age", x == 0 ? 1 : 0).Set("age", x); b.Press("trust"); double h = One("Real plant"); Is(h >= last - 14 && h >= 0 && h < 330, $"seed {seed}: {h} cm at {x} weeks"); last = h; var f = NumbersList(b.E.Formula()); Is(Math.Abs(f.Last() - One("Line says")) <= 0.51, b.E.Formula()); }
                // Other soil: the same line by the normal equations from the points in the scene, and a smaller r.
                b.Press("uneven"); double before = 1, a0 = 0, g0 = 0;
                for (int k = 1; k <= 5; k++)
                {
                    b.Set("soil", k).Wait(0.05); var p = StatisticsDots(b.E).ToList(); Is(p.Count == 10 && p.All(q => q.y > 0), $"seed {seed}: ten plants above the ground"); var (a, g, r) = StatisticsNormal(p); if (k == 1) { a0 = a; g0 = g; }
                    Close(a, a0, 1e-6, "a stays"); Close(g, g0, 1e-6, "b stays"); Is(r < before, "r falls"); before = r; Close(One("`r`"), r, 0.0051, "r"); Is(k > 1 || r > 0.98, "strong"); Is(k < 5 || r < 0.8, "weaker");
                    double x = 9; b.Set("age", x); var range = NumbersList(b.Read("Real plant")); Is(p.Where(q => q.x == x).All(q => q.y >= range[0] - 0.51 && q.y <= range[1] + 0.51), "the plants of that age are in the range");
                }
                b.Press("odd").Wait(0.05); double with = One("`r`"); Is(with < 0.9, $"seed {seed}: the odd plant makes r {with}"); b.Press("out").Wait(0.05); Is(One("`r`") >= 0.98, "without it"); b.Press("back");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 15, "100%");
            }
        });
        yield return ("predict-or-not: the answers are right by another method", () =>
        {
            string D(double v, int n) => v.ToString("F" + n, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("predict-or-not", seed); Question Q(string c) => b.Q(c); var first = Q("The line without the outlier"); var nine = first.Ask.Split('(').Skip(2).Take(9).Select(t => NumbersIn(t.Split(')')[0])).ToList(); Is(nine.Count == 9 && nine.Select(p => p.x).Distinct().Count() == 9, "nine deliveries");
                // The outlier is the point that leaves the strongest correlation when it is taken out.
                var gone = nine.OrderByDescending(p => StatisticsNormal(nine.Where(q => q.x != p.x)).r).First(); var eight = nine.Where(q => q.x != gone.x).ToList(); var (a, g, r) = StatisticsNormal(eight); var all = StatisticsNormal(nine); Is(first.Working()[0].Contains($"({gone.x} ; {gone.y})"), $"seed {seed}: outlier {gone.x} ; {gone.y}, not {first.Working()[0]}");
                Is(first.Reply.Judge($"y = {D(a, 2)} + {D(g, 2)}x").Is == Judged.Right && first.Reply.Judge($"y = {D(g, 5)}x + {D(a, 5)}").Is == Judged.Right && first.Reply.Judge($"y = {D(all.a, 2)} + {D(all.b, 2)}x").Is == Judged.Wrong, "the line");
                Is(g > all.b && 1 - r < 1 - all.r && r > 0.95 && Q("What an outlier does").Options[Q("What an outlier does").Right] == "The line becomes steeper, and `r` moves closer to 1", "steeper, and stronger");
                var more = Q("Using the gradient"); double km = NumbersList(more.Ask)[0], near = eight.Average(p => p.x); double At(double x) => a + g * x; foreach (double v in new[] { At(near + km) - At(near), km * Math.Round(g, 2), km * Math.Round(g, 2) + 0.05 }) Is(more.Reply.Judge(D(v, 2)).Is == Judged.Right, "longer"); Is(more.Reply.Judge(D(At(km), 2)).Is == Judged.Wrong, "not the time itself"); Close(NumbersList(more.Working()[1]).Last(), km * NumbersList(more.Working()[1])[1], 1e-6, "the working agrees with itself");
                var span = Q("Interpolation").Reply; double lo = eight.Min(p => p.x), hi = eight.Max(p => p.x); Is(gone.x > lo && gone.x < hi, "the outlier is no end"); Is(span.Judge($"{lo} ≤ x ≤ {hi}").Is == Judged.Right && span.Judge($"x ∈ [{lo} ; {hi}]").Is == Judged.Right && span.Judge($"0 ≤ x ≤ {hi}").Is == Judged.Wrong, "interval"); Is(NumbersList(Q("Extrapolation").Ask)[0] > 3 * hi - 1, "far outside");
                var s = Q("Strength of the correlation"); var rs = s.Options.Select(o => Math.Abs(NumbersList(o)[0])).ToList(); Is(rs.IndexOf(rs.Max()) == s.Right && rs.Distinct().Count() == 4, "strongest");
            }
        });
        yield return ("predict-or-not: the odd plant can be dragged, follow-through, and the way back from the questions", () =>
        {
            var b = new Bench("predict-or-not", 4); foreach (int x in new[] { 5, 10, 2, 18 }) b.Set("age", x).Press("doubt").Record(); var s = b.E.Scene; var plane = s.Planes[0]; b.Press("odd").Wait(0.1); double middle = NumbersList(b.E.Formula()).Last();
            var eye = s.Handles.First(h => h.Id == "oddplant").At + new V3(0, 0, -30); s.Drag("oddplant", eye, plane.At(20, 60, 8) - eye); b.Wait(0.1); Is(b.Read("Real plant").StartsWith("60") && NumbersList(b.E.Formula()).Last() < middle, "far to the right the odd plant turns the line more"); b.E.Record(); Is(b.E.Table.Rows.Count == 4, "no record here");
            var q = b.Q("The line without the outlier"); q.Type("y = 9 + 1,4x"); q.Type("y = 9 + 1,4x"); Is(q.Closed && q.Got == 0, "a wrong line"); var p = b.Q("Using the gradient"); p.Type((1.4 * NumbersList(p.Ask)[0]).ToString(System.Globalization.CultureInfo.InvariantCulture)); Is(p.Got == 2, "consistent accuracy");
            foreach (var one in b.E.Questions) { one.Show?.Invoke(); b.Wait(0.1); if (one.Show != null && one.Concept != "Strength of the correlation") Is(b.Read("`r`") == "?" , one.Concept); one.Prove?.Invoke(); b.Wait(0.1); }
            b.Press("back").Set("age", 7).Press("trust").Record(); Is(StatisticsDots(b.E).Count() == 10, "the plants are back");
        });
    }

    /// <summary>The black points of the data that are seen on the plane.</summary>
    static IEnumerable<(double x, double y)> StatisticsDots(Experiment e) => e.Scene.Shapes.Where(q => q.Visible && q.Colour == "0F172A" && q.At.Length > 0.01).Select(q => e.Scene.Planes[0].Of(q.At)).Select(q => (Math.Round(q.x, 6), q.y));
    /// <summary>a, b and r from the normal equations, with Cramer's rule.</summary>
    static (double a, double b, double r) StatisticsNormal(IEnumerable<(double x, double y)> data)
    {
        double n = 0, sx = 0, sy = 0, sxx = 0, syy = 0, sxy = 0; foreach (var (x, y) in data) { n++; sx += x; sy += y; sxx += x * x; syy += y * y; sxy += x * y; }
        double det = n * sxx - sx * sx, g = (n * sxy - sx * sy) / det, other = (n * sxy - sx * sy) / (n * syy - sy * sy); return ((sy * sxx - sx * sxy) / det, g, Math.Sign(g) * Math.Sqrt(g * other));
    }

    static double StatisticsMedian(IEnumerable<double> x) { var s = x.ToList(); while (s.Count > 2) { s.Remove(s.Max()); s.Remove(s.Min()); } return s.Average(); }
}
