using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateDoppler()
    {
        yield return ("doppler-recreate-graph: high before, low after, the siren's note beside the listener, and one setting for each graph", () =>
        {
            var all = RecreateDopplerGraph.All().Select(s => new RecreateDopplerGraph.Drive(s)).ToList();
            foreach (var d in all)
            {
                var c = d.Curve().ToList();
                Is(c.First().y > d.F && c.Last().y < d.F && Math.Abs(d.Heard(RecreateDopplerGraph.Passes) - d.F) < 1e-9, "high, then the siren's note, then low");
                Is(c.Zip(c.Skip(1), (a, b) => b.y <= a.y + 1e-9).All(x => x) && c.Max(p => p.y) < 900 && c.Min(p => p.y) > 300, "falls all the way, and fits the board");
                Is(all.Count(o => o.Curve().Zip(c, (a, b) => Math.Abs(a.y - b.y)).Max() < 3) == 1, "no other setting draws the same graph");
            }
            string[] ids = { "siren", "speed", "distance" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("doppler-recreate-graph", seed); var e = (RecreateDopplerGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateDopplerGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % 3]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("middle", "The speed of sound").Pick("side", e.Controls.OfType<LabChoice>().First(x => x.Id == "side").Options[0]); b.E.Record(); Is(e.Message.StartsWith("Right beside"), e.Message);
                    b.Pick("middle", "Close to the frequency of the siren").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
