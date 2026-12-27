using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateEnergy()
    {
        yield return ("energy-recreate-graph: one free setting has one answer, an impossible diagram is refused, and the diagram is read", () =>
        {
            foreach (var s in RecreateEnergyGraph.All())
            {
                var p = new RecreateEnergyGraph.Profile(s); if (!p.Valid) { Is(p.H > 0 && p.Ea <= p.H + 10, "only an endothermic one with a low peak is impossible"); continue; }
                Is(p.Curve().Max(c => c.y) == p.Peak && p.Peak > p.Products && p.Products > 0 && p.Peak < 320, "the peak is the highest point");
                for (int k = 0; k < RecreateEnergyGraph.Count; k++)
                    Is(Enumerable.Range(0, k == 0 ? 4 : k == 1 ? 3 : 2).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateEnergyGraph.Profile(o).Same(p); }) == 1, $"setting {k} alone has one answer");
            }
            Is(RecreateEnergyGraph.All().GroupBy(s => { var p = new RecreateEnergyGraph.Profile(s); return (p.H, p.Ea); }).Any(g => g.Count() > 1), "a catalyst can stand in for a lower activation energy");
            string[] ids = { "change", "barrier", "catalyst" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("energy-recreate-graph", seed); var e = (RecreateEnergyGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateEnergyGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    int w = free[0];
                    for (int v = 0; v < C(w).Options.Length; v++)
                    {
                        if (v == t[w]) continue; var x = (int[])t.Clone(); x[w] = v; b.Pick(ids[w], C(w).Options[v]); b.Press("draw");
                        if (!new RecreateEnergyGraph.Profile(x).Valid) { Is(e.Message.Contains("can't happen"), e.Message); continue; }
                        b.Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message); break;
                    }
                    var want = new RecreateEnergyGraph.Profile(t); var other = free.Length == 3 ? RecreateEnergyGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateEnergyGraph.Profile(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("height", "The heat of reaction, ΔH").Pick("kind", want.H < 0 ? "Endothermic: the products have more energy" : "Exothermic: the products have less energy"); b.E.Record(); Is(e.Message.Contains("activated complex"), e.Message);
                    b.Pick("height", "The activation energy"); b.E.Record(); Is(e.Message.Contains("given out or taken in"), e.Message);
                    b.Pick("kind", want.H < 0 ? "Exothermic: the products have less energy" : "Endothermic: the products have more energy").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
