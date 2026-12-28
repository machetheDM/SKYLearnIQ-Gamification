using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateSlope()
    {
        yield return ("slope-recreate-graph: Ep starts at mgh and ends at zero, Ek ends at mgh less the work against friction, and one trolley for each graph", () =>
        {
            var all = RecreateSlopeGraph.All().Select(s => new RecreateSlopeGraph.Run(s)).ToList();
            foreach (var r in all)
            {
                Is(Math.Abs(r.Ep(0) - r.M * 9.8 * r.H) < 1e-9 && Math.Abs(r.Ep(r.L)) < 1e-9, "Ep from mgh to zero");
                Is(Math.Abs(r.Ek(r.L) - (r.M * 9.8 * r.H - r.F * r.L)) < 1e-9 && r.Ek(r.L) > 0, "Ek at the bottom = mgh − fL, and the trolley moves");
                if (r.F == 0) Is(r.EpLine().Zip(r.EkLine(), (a, b) => Math.Abs(a.y + b.y - r.M * 9.8 * r.H)).Max() < 1e-9, "without friction Ep + Ek stays the same");
                Is(all.Count(o => o.Same(r)) == 1 && all.Count(o => Math.Abs(o.L - r.L) < 1e-9 && Math.Abs(o.Ep(0) - r.Ep(0)) < 1e-9 && Math.Abs(o.Ek(o.L) - r.Ek(r.L)) < 1e-9) == 1, "one trolley for each graph");
                Is(r.Ep(0) < 62 && r.L <= RecreateSlopeGraph.Wide, "fits on the board");
            }
            string[] ids = { "height", "mass", "friction" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("slope-recreate-graph", seed); var e = (RecreateSlopeGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateSlopeGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("sum", "The trolley moves at a constant speed").Pick("loss", "The work done against friction, which becomes heat"); b.E.Record(); Is(e.Message.StartsWith("Ep + Ek stays"), e.Message);
                    b.Pick("sum", "No friction acts, so mechanical energy is conserved").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
