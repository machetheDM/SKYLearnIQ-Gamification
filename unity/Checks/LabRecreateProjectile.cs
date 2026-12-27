using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static readonly string[] Settings = { "positive", "zero", "start", "height", "bounce" };

    /// <summary>The motion worked out on its own, from the words of the settings only, without the code of the lab.</summary>
    static double Own(string kind, int[] set, double t)
    {
        double s = set[0] == 0 ? 1 : -1, v0 = new[] { 10.0, 5, 0, -5, -10 }[set[2]], h = new[] { 10.0, 15, 20 }[set[3]], keep = new[] { 0, 0.5, 0.75 }[set[4]], zero = set[1] == 0 ? h : 0;
        double land = (v0 + Math.Sqrt(v0 * v0 + 19.6 * h)) / 9.8, up = keep * Math.Sqrt(v0 * v0 + 19.6 * h);
        double y = t <= land ? h + v0 * t - 4.9 * t * t : up * (t - land) - 4.9 * (t - land) * (t - land), v = t <= land ? v0 - 9.8 * t : up - 9.8 * (t - land);
        return kind == "Position" ? s * (Math.Max(0, y) - zero) : s * v;
    }

    static IEnumerable<int[]> AllSettings()
    {
        for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) for (int c = 0; c < 5; c++) for (int d = 0; d < 3; d++) for (int e = 0; e < 3; e++) yield return new[] { a, b, c, d, e };
    }

    /// <summary>Two settings give the same graph when the curves agree at every time, and end at the same time.</summary>
    static bool SameGraph(string kind, int[] a, int[] b)
    {
        var p = RecreateProjectileGraph.CurveOf(kind, a).ToArray(); var q = RecreateProjectileGraph.CurveOf(kind, b).ToArray();
        if (Math.Abs(p.Last().x - q.Last().x) > 1e-6) return false;
        double end = p.Last().x; for (double t = 0.013; t < end; t += 0.037) if (Math.Abs(Own(kind, a, t) - Own(kind, b, t)) > 0.05) return false; return true;
    }

    static void SetUp(Bench b, RecreateProjectileGraph e, int[] set)
    {
        var free = e.Free(); for (int i = 0; i < 5; i++) if (free[i]) b.Pick(Settings[i], RecreateProjectileGraph.OptionsOf(i)[set[i]]);
    }

    public static IEnumerable<(string, Action)> RecreateProjectile()
    {
        yield return ("projectile-recreate-graph: the right launch lays the line on the given one, and no other launch makes the same graph", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("projectile-recreate-graph", seed); var e = (RecreateProjectileGraph)b.E;
                b.Press("example").Until(() => e.Controls.First(c => c.Id == "next").Visible(), 20).Press("next");
                for (int graph = 1; graph <= 7; graph++)
                {
                    var target = e.Target(); var free = e.Free(); string kind = e.GraphKind;
                    // What the graph shows has one answer: every other launch with a setting that it shows gives another graph.
                    foreach (var other in AllSettings()) if (Enumerable.Range(0, 5).Any(i => other[i] != target[i] && (i != 1 || kind == "Position"))) Is(!SameGraph(kind, target, other), $"seed {seed}: {string.Join(",", other)} looks like {string.Join(",", target)} on a {kind} graph");
                    Is(free.Any(f => f), "something to choose"); Is(!free[1] || kind == "Position", "the zero point is asked only on a position graph");
                    SetUp(b, e, target); b.Press("draw").Until(() => e.Controls.First(c => c.Id == "gradient").Visible(), 20);
                    var (given, mine) = e.Board.Curves(0); Is(given.Length == mine.Length && given.Length > 20, "the same points");
                    for (int j = 0; j < given.Length; j++) { Close(given[j].y, mine[j].y, 1e-9, "the lines"); if (j > 0 && j < given.Length - 1 && given[j].x != given[j - 1].x && given[j].x != given[j + 1].x) Close(given[j].y, Own(kind, target, given[j].x), 1e-6, $"seed {seed}: {kind} at {given[j].x} s"); }
                    // The gradient is the velocity or the acceleration, and the feature has one answer.
                    int rows = e.Table.Rows.Count; string want = null;
                    foreach (string g in e.Controls.OfType<LabChoice>().First(c => c.Id == "gradient").Options) foreach (string f in e.Controls.OfType<LabChoice>().First(c => c.Id == "feature").Options)
                    { if (want != null) continue; b.Pick("gradient", g).Pick("feature", f); e.Record(); if (e.Table.Rows.Count == rows + 1) want = g + "|" + f; }
                    Is(want != null, "one answer is recorded"); var got = want.Split('|');
                    Is(got[0] == (kind == "Position" ? "Velocity" : "Acceleration"), $"{kind}: the gradient is the {got[0]}");
                    Is(e.HasLetters ? got[1].StartsWith("The ball") : got[1] == "Is at its highest point", got[1]);
                    if (graph < 7) b.Press("next");
                }
                Is(b.AnswerAll() == e.Total, "full marks");
            }
        });
        yield return ("projectile-recreate-graph: every wrong setting is refused with a hint that doesn't give the answer", () =>
        {
            var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("projectile-recreate-graph", seed); var e = (RecreateProjectileGraph)b.E; b.Press("example").Until(() => e.Controls.First(c => c.Id == "next").Visible(), 20).Press("next");
                for (int graph = 1; graph <= 5; graph++)
                {
                    var target = e.Target(); var free = e.Free();
                    for (int i = 0; i < 5; i++)
                    {
                        if (!free[i]) continue; var options = RecreateProjectileGraph.OptionsOf(i);
                        for (int k = 0; k < options.Length; k++)
                        {
                            if (k == target[i]) continue; var set = (int[])target.Clone(); set[i] = k; SetUp(b, e, set);
                            b.Press("draw").Until(() => e.Controls.First(c => c.Id == "draw").Visible() && e.Controls.First(c => c.Id == "draw").Enabled(), 20);
                            string m = e.Message; Is(!m.StartsWith("Your graph matches") && m.Length > 30, $"a hint for {Settings[i]}: {m}");
                            string answer = options[target[i]]; Is(answer.Length < 5 || !m.ToLowerInvariant().Contains(answer.ToLowerInvariant()), $"the hint gives the answer: {m}");
                            Is(!e.Controls.First(c => c.Id == "gradient").Visible(), "not matched"); kinds.Add(Settings[i]);
                        }
                    }
                    SetUp(b, e, target); b.Press("draw").Until(() => e.Controls.First(c => c.Id == "gradient").Visible(), 20);
                    b.Pick("gradient", e.GraphKind == "Position" ? "Velocity" : "Acceleration");
                    int before = e.Table.Rows.Count; foreach (string f in e.Controls.OfType<LabChoice>().First(c => c.Id == "feature").Options) { if (e.Table.Rows.Count > before) break; b.Pick("feature", f); e.Record(); }
                    b.Press("next");
                }
            }
            Is(kinds.Count == 5, "hints for every setting: " + string.Join(", ", kinds));
        });
        yield return ("projectile-recreate-graph: four settings of five right in the question give part of the marks", () =>
        {
            var b = new Bench("projectile-recreate-graph", 4); var e = (RecreateProjectileGraph)b.E; var q = b.Q("Build a graph");
            q.Show(); var target = e.Target(); var set = (int[])target.Clone(); set[3] = (set[3] + 1) % 3;
            for (int i = 0; i < 5; i++) b.Pick(Settings[i], RecreateProjectileGraph.OptionsOf(i)[set[i]]);
            for (int k = 0; k < 6 && !q.Closed; k++) q.CheckDrawing();
            Is(q.Closed && q.Got > 0 && q.Got <= q.Marks / 2, $"part marks: {q.Got} of {q.Marks}: {q.Feedback}");
        });
    }
}
