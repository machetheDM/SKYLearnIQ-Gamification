using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreatePh()
    {
        yield return ("ph-recreate-curve: the steep part at caVa/cb, 7 for a strong acid, above 7 for a weak one, and one setting for each curve", () =>
        {
            var all = RecreatePhCurve.All().Select(s => new RecreatePhCurve.Titration(s)).ToList();
            foreach (var t in all)
            {
                var c = t.Curve().ToList();
                Is(c.Zip(c.Skip(1), (a, b) => b.y >= a.y - 1e-6).All(x => x) && c.First().y < 4 && c.Last().y > 12 && c.Last().y < 14, "rises from acidic to basic");
                Is(Math.Abs(-Math.Log10(Math.Pow(10, -t.Ph(0))) - t.Ph(0)) < 1e-9 && (t.Weak ? Math.Abs(t.Ph(0) - 0.5 * (4.745 - Math.Log10(t.Ca))) < 0.05 : Math.Abs(t.Ph(0) + Math.Log10(t.Ca)) < 0.01), $"start pH {t.Ph(0)}");
                double eq = t.Ph(t.Equivalence); Is(t.Weak ? eq > 8 && eq < 9.5 : Math.Abs(eq - 7) < 0.05, $"pH {eq} at equivalence");
                Is(t.Ph(t.Equivalence + 1) - t.Ph(t.Equivalence - 1) > 3, "steep at equivalence");
                if (t.Weak) Is(Math.Abs(t.Ph(t.Equivalence / 2) - 4.745) < 0.05, "pH = pKa halfway");
                Is(all.Count(o => o.Curve().Zip(c, (a, b) => Math.Abs(a.y - b.y)).Max() < 0.3) == 1, "no other setting draws the same curve");
            }
            string[] ids = { "strength", "concentration", "volume" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("ph-recreate-curve", seed); var e = (RecreatePhCurve)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreatePhCurve.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.EndsWith("?"), e.Message);
                    b.Pick(ids[w], C(w).Options[t[w]]).Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("steep", "The point where the acid is used up halfway").Pick("start", "The strength and the concentration of the acid"); b.E.Record(); Is(e.Message.StartsWith("The pH changes fastest"), e.Message);
                    b.Pick("steep", "The equivalence point: the moles of base equal the moles of acid").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
