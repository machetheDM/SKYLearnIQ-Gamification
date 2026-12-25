// Tests of the Mathematics activities of the topic Probability. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsProbability()
    {
        yield return ("venn-field: the counts, the taps and the table agree with where the learners stand", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("venn-field", seed); var s = b.E.Scene; b.Wait(4); int most = 0;
                for (int round = 0; round < 6; round++)
                {
                    // Which rings is a learner in? Measure it from the ropes, which are the first coloured tubes.
                    var ropes = s.Shapes.Where(x => x.Visible && x.Tap == "" && !x.Bright).Select(x => { var p = Enumerable.Range(0, x.Points.Length / 3).Select(i => (x: x.Points[3 * i], z: x.Points[3 * i + 2])).ToArray(); double u = (p.Min(q => q.x) + p.Max(q => q.x)) / 2, v = (p.Min(q => q.z) + p.Max(q => q.z)) / 2; return (u, v, r: (p.Max(q => q.x) - p.Min(q => q.x)) / 2 - 0.085); }).ToArray();
                    var people = s.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityLearner").ToArray(); bool In(V3 at, int i) => i < ropes.Length && Math.Sqrt(Math.Pow(at.X - ropes[i].u, 2) + Math.Pow(at.Z - ropes[i].v, 2)) < ropes[i].r;
                    string e = Notation.Split(b.E.Message)[1]; int Number(V3 p) => (In(p, 0) ? 1 : 0) + (In(p, 1) ? 1 : 0) + (In(p, 2) ? 1 : 0);
                    Func<V3, bool> want = e switch
                    {
                        "S \"and\" C" => p => In(p, 0) && In(p, 1), "A \"and\" B" => p => In(p, 0) && In(p, 1), "S \"or\" C" => p => In(p, 0) || In(p, 1), "\"not\" S" => p => !In(p, 0), "\"not\" C" => p => !In(p, 1), "\"at least two clubs\"" => p => Number(p) >= 2,
                        "\"exactly one club\"" => p => Number(p) == 1, "S \"and\" C \"but not\" D" => p => In(p, 0) && In(p, 1) && !In(p, 2), "\"not\" (S \"or\" C)" => p => !In(p, 0) && !In(p, 1), _ => throw new Exception("an event that the test does not know: " + e)
                    };
                    // A finger straight above a learner's feet touches the part in which that learner stands. Touch each part once.
                    var done = new HashSet<string>(); int n = 0; most = Math.Max(most, ropes.Length);
                    foreach (var p in people) { var at = new V3(p.At.X, 0, p.At.Z); for (int i = 0; i < ropes.Length; i++) Is(Math.Abs(Math.Sqrt(Math.Pow(at.X - ropes[i].u, 2) + Math.Pow(at.Z - ropes[i].v, 2)) - ropes[i].r) > 0.35, "a learner stands on a rope"); if (!want(at)) continue; n++; string tap = s.Pick(at + new V3(0, 20, 0), new V3(0, -1, 0), 0); Is(tap.StartsWith("tap part"), "a tap: " + tap); if (done.Add(tap)) b.Press(tap.Substring(4)); }
                    foreach (var p in people) foreach (var q in people) if (p != q) Is((p.At - q.At).Length > 0.55, $"seed {seed}, round {round + 1}: two learners stand on the same place");
                    b.Record(); var row = b.E.Table.Rows[round]; Close(row[1].Number, n, 0, e); Close(row[2].Number, people.Length, 0, "all"); Close(Expr.Read(Notation.Split(row[3].Text)[1].Split('=')[0]).Value, (double)n / people.Length, 1e-9, "probability");
                    if (e.Contains("\"or\" C") && !e.Contains("not")) { b.Wait(0.1); Is(s.Props.Count(p => p.Visible && p.Model.Name == "ProbabilityBalloon") == people.Count(p => In(p.At, 0)) + people.Count(p => In(p.At, 1)), "one balloon for each ring that a learner is in"); }
                    if (round < 5) b.Press("next").Wait(5);
                }
                Is(most == 3, "three rings");
            }
        });
        yield return ("venn-field: wrong shading is not recorded", () =>
        {
            var b = new Bench("venn-field"); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.StartsWith("Not yet"), b.E.Message); b.Press("part3").Press("part1"); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("only soccer"), b.E.Message); b.Press("part1").Record();
        });
        yield return ("venn-field: the answers agree with counting", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("venn-field", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; string at = $"seed {seed}: "; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                var g = N("The addition rule").Select(v => (int)Math.Round(v * 20)).ToArray(); int union = Enumerable.Range(0, 60).Count(i => i < g[0] || i >= g[0] - g[2] && i < g[0] - g[2] + g[1]); Close(A("The addition rule"), union / 20.0, 1e-9, at + "or"); Is(union <= 20, at + "too many");
                var x = N("Mutually exclusive: a missing probability"); Close(x[0] + A("Mutually exclusive: a missing probability"), x[1], 1e-9, at + "exclusive");
                var f = N("Independent events and the addition rule"); int hit = 0; for (int i = 0; i < 20; i++) for (int j = 0; j < 20; j++) if (i < f[0] * 20 - 1e-9 || j < f[1] * 20 - 1e-9) hit++; Close(A("Independent events and the addition rule"), hit / 400.0, 1e-9, at + "independent");
                var t = N("Three events with an unknown").Select(v => (int)v).ToArray(); var fits = new List<int>();
                for (int k = 0; k <= 60; k++) { int sc = t[4] - k, sd = t[5] - k, cd = t[6] - k, so = t[1] - sc - sd - k, co = t[2] - sc - cd - k, dr = t[3] - sd - cd - k; if (new[] { sc, sd, cd, so, co, dr }.Min() >= 0 && sc + sd + cd + so + co + dr + k + t[7] == t[0]) { fits.Add(k); Close(A("At least two of three"), (double)(sc + sd + cd + k) / t[0], 1e-9, at + "at least two"); } }
                Is(fits.Count == 1 && fits[0] == A("Three events with an unknown"), at + "x is " + string.Join(", ", fits));
            }
        });
        yield return ("venn-field: a wrong x still earns the marks that follow from it", () =>
        {
            int earned = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("venn-field", seed); var q = b.Q("Three events with an unknown"); var t = NumbersList(q.Ask).Select(v => (int)v).ToArray(); int right = int.Parse(q.Reply.Model), mine = right == 1 ? 2 : right - 1; q.Type($"{mine}"); q.Type($"{mine}");
                var next = b.Q("At least two of three"); next.Type($"{t[4] + t[5] + t[6] - 2 * mine}/{t[0]}"); if (next.Got == 2 && next.Codes[0] == "follow-through") earned++;
            }
            Is(earned == 20, $"only {earned} of 20");
        });
    }
}
