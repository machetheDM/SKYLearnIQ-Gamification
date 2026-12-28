using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreateField()
    {
        yield return ("field-recreate-graph: a straight line with gradient kQ, and sharing the charge halves it", () =>
        {
            foreach (var s in RecreateFieldGraph.All())
            {
                var f = new RecreateFieldGraph.Field(s); var c = f.Line().ToList();
                Is(c.All(p => Math.Abs(p.y - f.Gradient * p.x) < 1e-6) && Math.Abs(c.Last().x - f.Most) < 1e-9 && c.Max(p => p.y) < 6000, "a line through the origin with gradient kQ, ending at the closest point");
                for (int k = 0; k < RecreateFieldGraph.Count; k++)
                    Is(Enumerable.Range(0, k == 1 ? 2 : 3).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateFieldGraph.Field(o).Same(f); }) == 1, $"setting {k} alone has one answer");
            }
            Is(new RecreateFieldGraph.Field(new[] { 1, 1, 0 }).Same(new RecreateFieldGraph.Field(new[] { 0, 0, 0 })), "4 nC shared is 2 nC");
            string[] ids = { "charge", "touched", "closest" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("field-recreate-graph", seed); var e = (RecreateFieldGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateFieldGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    var want = new RecreateFieldGraph.Field(t); var other = free.Length == 3 ? RecreateFieldGraph.All().FirstOrDefault(s => !s.SequenceEqual(t) && new RecreateFieldGraph.Field(s).Same(want)) ?? t : t;
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[other[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("gradient", "Q: the charge alone").Pick("doubles", "It becomes a quarter as strong"); b.E.Record(); Is(e.Message.StartsWith("E = kQ"), e.Message);
                    b.Pick("gradient", "kQ: the constant times the charge").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
