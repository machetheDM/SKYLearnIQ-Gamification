using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateCircuit()
    {
        yield return ("circuit-recreate-graph: each V–I graph has one setting, the intercept is the emf and the gradient is r", () =>
        {
            var all = RecreateCircuitGraph.All().Select(s => new RecreateCircuitGraph.Line(s)).ToList();
            foreach (var l in all)
            {
                var p = l.Points().ToList();
                Is(Math.Abs(p[0].y - l.E) < 1e-9 && Math.Abs((p.Last().y - p[0].y) / (p.Last().x - p[0].x) + l.R) < 1e-9 && p.Last().x <= 10 && p.Last().y > 0, "starts at the emf, falls by r, fits the board");
                Is(all.Count(o => Math.Abs(o.E - l.E) < 1e-9 && Math.Abs(o.R - l.R) < 1e-9 && Math.Abs(o.Most - l.Most) < 1e-9) == 1, "no other setting draws the same line");
            }
            string[] ids = { "emf", "r", "smallest" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("circuit-recreate-graph", seed); var e = (RecreateCircuitGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateCircuitGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % 3]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("intercept", "The lost volts").Pick("gradient", "The internal resistance"); b.E.Record(); Is(e.Message.StartsWith("At I = 0"), e.Message);
                    b.Pick("intercept", "The emf of the battery").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
