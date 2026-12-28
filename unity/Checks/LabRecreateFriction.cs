using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateFriction()
    {
        yield return ("friction-recreate-graph: up the line, a drop at μsN to μkN, and the normal force from the block and the load together", () =>
        {
            foreach (var s in RecreateFrictionGraph.All())
            {
                var p = new RecreateFrictionGraph.Pull(s); var c = p.Curve().ToList();
                Is(c.Where(x => x.x < p.Static).All(x => Math.Abs(x.y - x.x) < 1e-9) && Math.Abs(c.Max(x => x.y) - p.Static) < 1e-9 && Math.Abs(c.Last().y - p.Kinetic) < 1e-9 && p.Static < 40, "f = F, then μsN, then μkN");
                for (int k = 0; k < RecreateFrictionGraph.Count; k++)
                    Is(Enumerable.Range(0, k == 2 ? 2 : 3).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateFrictionGraph.Pull(o).Same(p); }) == 1, $"setting {k} alone has one answer");
            }
            Is(new RecreateFrictionGraph.Pull(new[] { 1, 1, 0 }).Same(new RecreateFrictionGraph.Pull(new[] { 0, 1, 1 })), "2 kg alone is 1 kg with 1 kg on top");
            string[] ids = { "block", "surface", "load" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("friction-recreate-graph", seed); var e = (RecreateFrictionGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateFrictionGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    var want = new RecreateFrictionGraph.Pull(t); var other = free.Length == 3 ? RecreateFrictionGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateFrictionGraph.Pull(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("peak", "The weight of the block").Pick("drop", "Kinetic friction is smaller than the maximum static friction"); b.E.Record(); Is(e.Message.StartsWith("Up to the peak"), e.Message);
                    b.Pick("peak", "The maximum static friction, μsN").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
