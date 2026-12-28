using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Pairs()
    {
        yield return ("pairs and salts: every equation has one of each role, and a proton apart in each pair", () =>
        {
            int H(string s) => s.Contains("H₄") ? 4 : s.Contains("H₃") ? (s.StartsWith("CH₃") ? (s.Contains("COOH") ? 4 : 3) : 3) : s.Contains("H₂") ? 2 : s.Contains("H") ? 1 : 0;
            foreach (var r in AcidsPairs.Reactions)
            {
                Is(r.Role.OrderBy(x => x).SequenceEqual(new[] { 0, 1, 2, 3 }) && r.Role[0] <= 1 && r.Role[1] <= 1, string.Join(" ", r.Species));
                int a = Array.IndexOf(r.Role, AcidsPairs.Acid), cb = Array.IndexOf(r.Role, AcidsPairs.ConjugateBase), b = Array.IndexOf(r.Role, AcidsPairs.Base), ca = Array.IndexOf(r.Role, AcidsPairs.ConjugateAcid);
                Is(H(r.Species[a]) == H(r.Species[cb]) + 1 && H(r.Species[ca]) == H(r.Species[b]) + 1, $"{string.Join(" ", r.Species)}: a proton apart");
            }
            var bench = new Bench("acids-pairs", 2); var e = (AcidsPairs)bench.E;
            for (int k = 0; k < 10; k++)
            {
                var r = AcidsPairs.Reactions[e.Equation];
                for (int i = 0; i < 4; i++) bench.Pick("r" + i, AcidsPairs.Roles[(r.Role[i] + 1) % 4]);
                bench.Press("check"); int before = e.Right;
                for (int i = 0; i < 4; i++) bench.Pick("r" + i, AcidsPairs.Roles[r.Role[i]]);
                bench.Press("check"); Is(e.Right == before + 1, string.Join(" ", r.Species) + " checks out");
                bench.Press("next");
            }
        });
        yield return ("pairs and salts: each salt measures as its kind, and the questions never repeat an option", () =>
        {
            var b = new Bench("acids-pairs", 2); var e = (AcidsPairs)b.E; b.Pick("part", "3 Salts in water");
            foreach (var s in AcidsPairs.Salts)
            {
                b.Pick("salt", s.formula).Pick("predict", AcidsPairs.Kinds[s.kind]).Press("test").Wait(2);
                Is(e.Tested && (s.kind == 0 ? s.ph < 7 : s.kind == 2 ? s.ph > 7 : s.ph == 7), s.formula);
                Is(b.E.Scene.Signs.Any(x => x.Visible && x.Text == s.equation), s.formula + " shows its equation");
            }
            Is(e.Right == AcidsPairs.Salts.Length, "every prediction right");
            foreach (var a in AcidsPairs.Ampholytes) Is(a.asAcid.StartsWith(a.formula + " ") && a.asBase.StartsWith(a.formula + " "), a.formula);
            for (int seed = 1; seed <= 40; seed++)
                foreach (var q in new Bench("acids-pairs", seed).E.Questions)
                {
                    if (q.Options.Length > 0) Is(q.Options.Distinct().Count() == q.Options.Length, $"{q.Concept}: {string.Join(" / ", q.Options)}");
                    if (q.Gaps != null) foreach (var g in q.Gaps.All) Is(g.Options.Distinct().Count() == g.Options.Length, $"{q.Concept}: {string.Join(" / ", g.Options)}");
                }
        });
    }
}
