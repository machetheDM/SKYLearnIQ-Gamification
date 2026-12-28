using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreatePlating()
    {
        yield return ("plating-recreate-graph: m = MIt ÷ 2F, the anode loses what the cathode gains, the line is flat after switching off, and one cell for each graph", () =>
        {
            var all = RecreatePlatingGraph.All().Select(s => new RecreatePlatingGraph.Plating(s)).ToList();
            foreach (var p in all)
            {
                double m = 63.5 * p.I * Math.Min(20, p.T) * 60 / (2 * 96500);
                Is(Math.Abs(Math.Abs(p.Change(20)) - m) < 1e-9 && (p.Change(20) > 0) == p.Cathode, "m = MIt ÷ 2F");
                Is(Math.Abs(p.Change(p.T) - p.Change(30)) < 1e-12 && Math.Abs(p.Change(0)) < 1e-12, "flat after switching off");
                Is(all.Count(o => o.Line().Zip(p.Line(), (a, b) => Math.Abs(a.y - b.y)).Max() < 0.02) == 1, "one cell for each graph");
            }
            string[] ids = { "electrode", "current", "runs" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("plating-recreate-graph", seed); var e = (RecreatePlatingGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreatePlatingGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("gradient", "The voltage of the supply only").Pick("loss", "Cu atoms at the anode are oxidised to Cu²⁺ ions, which go into the solution"); b.E.Record(); Is(e.Message.StartsWith("Each second"), e.Message);
                    b.Pick("gradient", "The current").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
