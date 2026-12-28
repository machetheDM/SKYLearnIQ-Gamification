using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateMomentum()
    {
        yield return ("momentum-recreate-graph: the area is the impulse, padding lowers the peak, and one free setting has one answer", () =>
        {
            foreach (var s in RecreateMomentumGraph.All())
            {
                var p = new RecreateMomentumGraph.Pulse(s); double area = 0; foreach (var (x, y) in p.Curve()) area += y * 0.001;
                Is(Math.Abs(area - p.Impulse) / p.Impulse < 0.02 && p.Curve().Max(c => c.y) < 200 && p.Curve().Last().y == 0, $"area {area} against impulse {p.Impulse}");
                for (int k = 0; k < RecreateMomentumGraph.Count; k++)
                    Is(Enumerable.Range(0, 3).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateMomentumGraph.Pulse(o).Same(p); }) == 1, $"setting {k} alone has one answer");
            }
            var hard = new RecreateMomentumGraph.Pulse(new[] { 1, 0, 0 }); var mat = new RecreateMomentumGraph.Pulse(new[] { 1, 0, 2 });
            Is(Math.Abs(hard.Impulse - mat.Impulse) < 1e-9 && mat.Peak < hard.Peak / 3, "a mat spreads the same impulse with a lower peak");
            Is(RecreateMomentumGraph.All().GroupBy(s => { var p = new RecreateMomentumGraph.Pulse(s); return (p.Impulse, p.T); }).Any(g => g.Count() > 1), "stopping fast and bouncing slowly can give the same impulse");
            string[] ids = { "speed", "bounce", "padding" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("momentum-recreate-graph", seed); var e = (RecreateMomentumGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateMomentumGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(c => c.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % 3]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    var want = new RecreateMomentumGraph.Pulse(t); var other = free.Length == 3 ? RecreateMomentumGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateMomentumGraph.Pulse(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("area", "The average force").Pick("longer", "The peak force is lower, and the impulse stays the same"); b.E.Record(); Is(e.Message.StartsWith("Force × time"), e.Message);
                    b.Pick("area", "The impulse: the change in momentum of the ball").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
