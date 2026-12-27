using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateRate()
    {
        yield return ("rate-recreate-graph: the acid is always in excess, the syringe never fills, and one free setting has one answer", () =>
        {
            foreach (var s in RecreateRateGraph.All())
            {
                var r = new RecreateRateGraph.Reaction(s); Is(r.Final > 10 && r.Final < 100, $"final {r.Final}");
                double zinc = new[] { 0.05, 0.10, 0.15 }[s[1]] / 65, acid = new[] { 0.5, 1.0, 2.0 }[s[2]] * 0.05; Is(acid > 2 * zinc, "acid in excess");
                for (int k = 0; k < RecreateRateGraph.Count; k++)
                {
                    int same = Enumerable.Range(0, k == 0 ? 2 : 3).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateRateGraph.Reaction(o).Same(r); });
                    Is(same == 1, $"setting {k} alone has one answer");
                }
            }
            // Other settings can give the same rate: every one of them is right.
            Is(RecreateRateGraph.All().GroupBy(s => Math.Round(new RecreateRateGraph.Reaction(s).K, 9)).Any(g => g.Count() > 1), "some rates are made in more than one way");
        });
        yield return ("rate-recreate-graph: a wrong setting gets a hint, the right one matches, and the graph is read", () =>
        {
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("rate-recreate-graph", seed); var e = (RecreateRateGraph)b.E; string[] ids = { "form", "mass", "conc", "temp" };
                for (int round = 0; round < 7; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateRateGraph.Count).Where(i => e.Free[i]).ToArray();
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    // A wrong value for the first free setting.
                    foreach (int k in free) b.Pick(ids[k], e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]).Options[t[k]]);
                    int w = free[0]; var c0 = e.Controls.OfType<LabChoice>().First(c => c.Id == ids[w]); b.Pick(ids[w], c0.Options[(t[w] + 1) % c0.Options.Length]);
                    b.Press("draw").Until(() => !e.Running);
                    Is(e.Message.Contains(w == 1 ? "flat" : "gradient is the rate"), e.Message);
                    // Any setting that makes the same graph is right: in the free round, use another one if there is one.
                    var want = new RecreateRateGraph.Reaction(t); var other = free.Length == 4 ? RecreateRateGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateRateGraph.Reaction(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("gradient", "Mass of the zinc").Pick("flat", "All the zinc has reacted"); b.E.Record(); Is(e.Message.Contains("change in volume"), e.Message);
                    b.Pick("gradient", "Rate of the reaction").Pick("flat", "All the acid has reacted"); b.E.Record(); Is(e.Message.Contains("excess"), e.Message);
                    b.Pick("flat", "All the zinc has reacted").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
