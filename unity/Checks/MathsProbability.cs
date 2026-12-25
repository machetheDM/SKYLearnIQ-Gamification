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
        yield return ("tree-roads: the people who arrive agree with drawing every pair of balls", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("tree-roads", seed); var s = b.E.Scene;
                for (int round = 0; round < 3; round++)
                {
                    var n = NumbersList(b.E.Message); bool back = b.E.Message.Contains("puts the first ball back"); int R = (int)n[1], B = (int)n[2], T = R + B;
                    b.Set("up-red", R).Set("up-blue", back ? B - 1 : B).Press("gate"); Is(b.E.Message.StartsWith("The gate stays closed"), "wrong baskets must not open the gate");
                    b.Set("up-red", back ? R : R - 1).Set("up-blue", B).Set("low-red", R).Set("low-blue", back ? B : B - 1).Press("gate"); string words = b.E.Message.Split(new[] { "every end where " }, StringSplitOptions.None)[1].Split('.')[0]; b.Wait(14);
                    // Draw every pair of balls, one by one. Balls 0 to R-1 are red.
                    var ends = new int[4]; int all = 0; for (int i = 0; i < T; i++) for (int j = 0; j < T; j++) if (back || i != j) { all++; ends[(i < R ? 0 : 2) + (j < R ? 0 : 1)]++; }
                    // Count the people who stand on each place.
                    var people = s.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityLearner").ToArray(); Is(people.Length == all, $"{people.Length} people for {all} pairs");
                    for (int e = 0; e < 4; e++) { string tap = "tap end" + e; Is(people.Count(p => s.Pick(new V3(p.At.X, 20, p.At.Z), new V3(0, -1, 0), 0) == tap) == ends[e], $"seed {seed}, round {round + 1}, end {e}"); }
                    bool Want(int e) => words switch { "both balls are red" => e == 0, "the two balls have different colours" => e == 1 || e == 2, "at least one ball is blue" => e > 0, "at least one ball is red" => e < 3, _ => throw new Exception(words) };
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "nothing is yellow yet"); for (int e = 0; e < 4; e++) if (Want(e)) b.Press("end" + e);
                    double hit = Enumerable.Range(0, 4).Where(Want).Sum(e => ends[e]); var f = b.E.Formula().Trim('`').Split('='); Close(Expr.Read(f[1]).Value, hit / all, 1e-9, "the products in the formula"); Close(Expr.Read(f[2]).Value, hit / all, 1e-9, "the formula");
                    b.Record(); Close(b.E.Table.Rows[round][2].Number, hit, 0, "people"); Close(Expr.Read(b.E.Table.Rows[round][3].Text.Trim('`').Split('=')[0]).Value, hit / all, 1e-9, "probability"); if (round < 2) b.Press("next").Wait(0.1);
                }
            }
        });
        yield return ("tree-roads: the answers agree with drawing every pair of balls", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("tree-roads", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask); string at = $"seed {seed}: ";
                var n = N("A branch without putting back"); int R = (int)n[0], T = R + (int)n[1], blue = 0, then = 0, same = 0, all = 0;
                for (int i = 0; i < T; i++) for (int j = 0; j < T; j++) if (i != j) { all++; if (i >= R) { blue++; if (j < R) then++; } if (i < R == j < R) same++; }
                Close(A("A branch without putting back"), (double)then / blue, 1e-9, at + "branch"); Close(A("Two ends without putting back"), (double)same / all, 1e-9, at + "same colour");
                var w = N("A tree about the weather"); int late = 0; for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) if (j < (i < w[0] * 10 - 1e-9 ? w[1] : w[2]) * 10 - 1e-9) late++; Close(A("A tree about the weather"), late / 100.0, 1e-9, at + "late");
                int m = (int)NumbersList(b.Q("At least one").Ask.Split(new[] { "question has" }, StringSplitOptions.None)[1])[0], some = 0; for (int i = 0; i < m * m * m; i++) if (i % m == 0 || i / m % m == 0 || i / m / m == 0) some++; Close(A("At least one"), (double)some / (m * m * m), 1e-9, at + "at least one");
                var q = N("How many blue balls"); double red = q[0], left = A("How many blue balls"); Close(red / (red + left) * (red / (red + left)), q[1], 1e-9, at + "blue balls"); Is(left > 0 && left == Math.Floor(left), at + "whole");
            }
        });
    }
}
