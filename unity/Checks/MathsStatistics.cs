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
    }

    static double StatisticsMedian(IEnumerable<double> x) { var s = x.ToList(); while (s.Count > 2) { s.Remove(s.Max()); s.Remove(s.Min()); } return s.Average(); }
}
