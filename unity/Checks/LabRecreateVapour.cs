using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateVapour()
    {
        yield return ("vapour-recreate-graph: the curve reaches 101,3 kPa at the boiling point, the forces order the series, and one compound for each graph", () =>
        {
            var all = RecreateVapourGraph.All().Select(s => new RecreateVapourGraph.Liquid(s)).ToList();
            foreach (var l in all)
            {
                Is(Math.Abs(l.P(l.Boil) - RecreateVapourGraph.Air) < 1e-9 && l.P(l.Boil + 10) > l.P(l.Boil), l.Name + ": boils at its boiling point");
                Is(all.Count(o => o.Same(l)) == 1 && all.Count(o => Math.Abs(o.Boil - l.Boil) < 1e-9) == 1, l.Name + ": one compound for each graph");
            }
            for (int c = 0; c < 3; c++) for (int b = 0; b < 2; b++)
            {
                var a = new RecreateVapourGraph.Liquid(new[] { 0, c, b }); var al = new RecreateVapourGraph.Liquid(new[] { 1, c, b }); var ol = new RecreateVapourGraph.Liquid(new[] { 2, c, b });
                Is(a.Boil < al.Boil && al.Boil < ol.Boil && a.P(50) > al.P(50) && al.P(50) > ol.P(50), "alkane, aldehyde, alcohol: stronger forces, higher boiling point, lower vapour pressure");
            }
            for (int s = 0; s < 3; s++) for (int b = 0; b < 2; b++) Is(new RecreateVapourGraph.Liquid(new[] { s, 0, b }).Boil < new RecreateVapourGraph.Liquid(new[] { s, 2, b }).Boil, "longer chain, higher boiling point");
            for (int s = 0; s < 3; s++) for (int c = 0; c < 3; c++) Is(new RecreateVapourGraph.Liquid(new[] { s, c, 1 }).Boil < new RecreateVapourGraph.Liquid(new[] { s, c, 0 }).Boil, "a branch lowers the boiling point");
            string[] ids = { "series", "chain", "branch" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("vapour-recreate-graph", seed); var e = (RecreateVapourGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateVapourGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("crossing", "The temperature of the room").Pick("higher", "Weaker intermolecular forces"); b.E.Record(); Is(e.Message.StartsWith("A liquid boils"), e.Message);
                    b.Pick("crossing", "The boiling point of the liquid").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
