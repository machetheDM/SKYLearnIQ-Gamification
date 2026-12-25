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
                Close(A("Standard deviation with a calculator"), sd, 0.005 + 1e-9, "sigma"); Close(x.Count(v => (v - x.Average()) * (v - x.Average()) < pairs / 64), A("Within one standard deviation"), 1e-9, "inside");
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
                var skew = Q("Skewness from a box"); var s = NumbersList(skew.Ask.Split('(')[1].Split(')')[0]); bool right = s[4] - s[2] > s[2] - s[0] && s[3] - s[2] > s[2] - s[1]; Is(right || s[4] - s[2] < s[2] - s[0] && s[3] - s[2] < s[2] - s[1], "clearly skewed"); string words = skew.Options[skew.Right]; Is(words.StartsWith(right ? "Skewed to the right" : "Skewed to the left") && words.Contains(right ? "above the median are" : "below the median are"), "skewness");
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
    }

    static double StatisticsMedian(IEnumerable<double> x) { var s = x.ToList(); while (s.Count > 2) { s.Remove(s.Max()); s.Remove(s.Min()); } return s.Average(); }
}
