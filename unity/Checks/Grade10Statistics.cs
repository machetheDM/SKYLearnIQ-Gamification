// Tests of the Grade 10 Statistics activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Statistics()
    {
        yield return ("school-trip-times: a survey is recorded only when every bar is its count", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("school-trip-times", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    // the times beside the bars, read from the activity, and counted into classes here
                    var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var set = ((Array)b.E.GetType().GetField("sets", flags).GetValue(b.E)).GetValue(round);
                    var shown = ((int[])set.GetType().GetField("Times").GetValue(set)).ToList(); Is(shown.Count == 20 && shown.All(t => t >= 0 && t < 50), at + "twenty times");
                    var f = Enumerable.Range(0, 5).Select(i => shown.Count(t => t / 10 == i)).ToArray(); Is(f.All(v => v >= 1), at + "every class has a time");
                    b.Set("f0", f[0] + 1); for (int i = 1; i < 5; i++) b.Set("f" + i, f[i]); int n = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == n, at + "not with a wrong bar");
                    b.Set("f0", f[0]); b.Record(); var r = b.E.Table.Rows.Last(); for (int i = 0; i < 5; i++) Is(r[i + 1].Number == f[i], at + "frequency " + i);
                    int mode = Array.IndexOf(f, f.Max()); Is(f.Count(v => v == f.Max()) == 1 && r[6].Text.StartsWith($"{10 * mode} ≤"), at + "the modal class");
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three surveys");
            }
        });
        yield return ("school-trip-times: the answers agree with the data, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("school-trip-times", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double Answer(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                int[] Frequencies(string ask) => System.Text.RegularExpressions.Regex.Matches(ask, @"< \d+`: (\d+)").Select(m => int.Parse(m.Groups[1].Value)).ToArray();
                {
                    var f = Frequencies(b.Q("The estimated mean of grouped data").Ask); Is(f.Length == 5, at + "five classes"); double mean = f.Select((v, i) => v * (10 * i + 5.0)).Sum() / f.Sum();
                    Close(Answer("The estimated mean of grouped data"), Math.Round(mean, 1, MidpointRounding.AwayFromZero), 1e-9, at + "estimated mean");
                    var m = b.Q("The modal class"); Is(m.Options[m.Right].StartsWith($"`{10 * Array.IndexOf(f, f.Max())} <="), at + "modal class");
                }
                {
                    var q = b.Q("The class of the median"); var f = Frequencies(q.Ask); int n = f.Sum(); var sorted = f.SelectMany((v, i) => Enumerable.Repeat(i, v)).ToArray();
                    int lo = sorted[(n - 1) / 2], hi = sorted[n / 2]; Is(lo == hi && q.Options[q.Right].StartsWith($"`{10 * lo} <="), at + "the class of the median");
                }
                {
                    var q = b.Q("The median from a stem-and-leaf diagram"); var rows = System.Text.RegularExpressions.Regex.Matches(q.Ask, @"`(\d) \| ([\d ]+)`").Select(m => m.Groups[2].Value.Split(' ').Select(l => 10 * int.Parse(m.Groups[1].Value) + int.Parse(l))).ToList();
                    var marks = rows.Take(rows.Count - 1).SelectMany(x => x).Select(v => (double)v).ToList(); // the last match is the key
                    Is(marks.SequenceEqual(marks.OrderBy(v => v)), at + "leaves in order"); Close(Answer(q.Concept), StatisticsTool.Median(marks), 1e-9, at + "median");
                    Close(Answer("The range from a stem-and-leaf diagram"), marks.Max() - marks.Min(), 1e-9, at + "range");
                }
                {
                    var q = b.Q("The interquartile range"); var x = NumbersList(q.Ask.Substring(q.Ask.IndexOf(':'))).Where(v => v >= 0).ToList(); x = x.Take(x.Count).ToList();
                    var s = x.OrderBy(v => v).ToArray(); int h = s.Length / 2; double q1 = StatisticsTool.Median(s.Take(h)), q3 = StatisticsTool.Median(s.Skip(s.Length - h)); Close(Answer(q.Concept), q3 - q1, 1e-9, at + "IQR");
                }
                {
                    var q = b.Q("A missing value from the mean"); var nums = NumbersList(q.Ask); int n = (int)nums[0]; double mean = nums.Last(); var given = nums.Skip(1).Take(n - 1).ToList();
                    Close((given.Sum() + Answer(q.Concept)) / n, mean, 1e-9, at + "the mean with x");
                }
            }
        });
    }
}
