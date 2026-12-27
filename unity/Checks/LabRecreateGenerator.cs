using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateGenerator()
    {
        yield return ("generator-recreate-graph: one free setting has one answer, and a wrong one gets a hint", () =>
        {
            foreach (var s in RecreateGeneratorGraph.All())
            {
                var o = new RecreateGeneratorGraph.Output(s);
                for (int k = 0; k < RecreateGeneratorGraph.Count; k++) { var x = (int[])s.Clone(); x[k] = 1 - x[k]; Is(!new RecreateGeneratorGraph.Output(x).Same(o), $"setting {k} changes the graph"); }
                Is(o.Dc ? o.Curve().All(p => p.y >= -1e-9) : o.Curve().Any(p => p.y < -0.1), "AC goes below zero, DC never");
            }
            Is(RecreateGeneratorGraph.All().GroupBy(s => { var o = new RecreateGeneratorGraph.Output(s); return (o.Peak, o.F, o.Phase, o.Dc); }).Any(g => g.Count() > 1), "the turns and the field can stand in for each other");
            string[] ids = { "contacts", "speed", "turns", "field", "start" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("generator-recreate-graph", seed); var e = (RecreateGeneratorGraph)b.E;
                for (int round = 0; round < 7; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateGeneratorGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    int w = free[0]; b.Pick(ids[w], C(w).Options[1 - t[w]]);
                    b.Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.Length > 40 && e.Message.EndsWith("?"), e.Message);
                    var want = new RecreateGeneratorGraph.Output(t); var other = free.Length == 5 ? RecreateGeneratorGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateGeneratorGraph.Output(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("peak", "At right angles to the field").Pick("faster", "Only the peak emf doubles"); b.E.Record(); Is(e.Message.Contains("cut straight across"), e.Message);
                    b.Pick("peak", "Along the field"); b.E.Record(); Is(e.Message.Contains("half the time"), e.Message);
                    b.Pick("faster", "The peak emf doubles and the period halves").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
