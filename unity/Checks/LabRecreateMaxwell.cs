using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateMaxwell()
    {
        yield return ("maxwell-recreate-graph: each graph has one setting, heating spreads the curve, and a catalyst moves only the line", () =>
        {
            var all = RecreateMaxwellGraph.All().Select(s => new RecreateMaxwellGraph.Distribution(s)).ToList();
            foreach (var d in all)
            {
                Is(d.Curve().Max(c => c.y) < 100 && d.Curve().Last().y < 5, "the curve fits the board and falls to the axis");
                Is(all.Count(o => o.Curve().Zip(d.Curve(), (a, b) => Math.Abs(a.y - b.y)).Max() < 2 && Math.Abs(o.Ea - d.Ea) < 1e-9) == 1, "no other setting draws the same graph");
            }
            var cold = new RecreateMaxwellGraph.Distribution(new[] { 0, 0, 0 }); var hot = new RecreateMaxwellGraph.Distribution(new[] { 2, 0, 0 }); var cat = new RecreateMaxwellGraph.Distribution(new[] { 0, 0, 1 }); var more = new RecreateMaxwellGraph.Distribution(new[] { 0, 1, 0 });
            Is(hot.Curve().Max(c => c.y) < cold.Curve().Max(c => c.y) && hot.Peak > cold.Peak, "hotter: lower and further right");
            Is(hot.Above > 3 * cold.Above && cat.Above > 3 * cold.Above, $"more particles above Ea when hot ({hot.Above}) or with a catalyst ({cat.Above}), against {cold.Above}");
            Is(Math.Abs(more.Above - cold.Above) < 1e-9, "more gas, the same fraction above Ea");
            double Area(RecreateMaxwellGraph.Distribution d) { double s = 0; for (int i = 1; i <= 4000; i++) s += d.N(400.0 * i / 4000) * 0.1; return s; }
            Is(Math.Abs(Area(hot) - Area(cold)) / Area(cold) < 0.01 && Math.Abs(Area(more) / Area(cold) - 1.5) < 0.01, "heating keeps the area; more gas makes it larger");

            string[] ids = { "temperature", "amount", "catalyst" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("maxwell-recreate-graph", seed); var e = (RecreateMaxwellGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateMaxwellGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("area", "All the particles in the gas").Pick("cause", "More particles have a kinetic energy equal to or above the activation energy"); b.E.Record(); Is(e.Message.Contains("Eₐ line divides"), e.Message);
                    b.Pick("area", "The particles with enough kinetic energy to react").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
