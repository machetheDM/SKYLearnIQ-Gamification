using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> OrganicColours()
    {
        yield return ("organic colours: the functional group and the branches are marked, and nothing else", () =>
        {
            int Kinds(OrganicStructure m, int k) { var p = OrganicPage.Parts(m); return m.Bonds.Count(b => OrganicPage.Kind(m, p, b.a, b.b) == k); }
            var yne = OrganicNames.Get("4-methylhex-2-yne"); var p1 = OrganicPage.Parts(yne);
            Is(p1.group.Count == 2 && p1.group.All(i => yne.Atoms[i].El == "C"), "the two C atoms of the triple bond");
            Is(yne.Bonds.Where(b => OrganicPage.Kind(yne, p1, b.a, b.b) == 1).All(b => b.order == 3) && Kinds(yne, 1) == 1, "only the triple bond is in the group");
            Is(p1.branch.Count(i => yne.Atoms[i].El == "C") == 1 && p1.branch.Count(i => yne.Atoms[i].El == "H") == 3 && Kinds(yne, 2) == 4, "the methyl branch: one C, three H, four bonds");
            var hexane = OrganicNames.Get("hexane"); var p2 = OrganicPage.Parts(hexane);
            Is(p2.group.Count == 0 && p2.branch.Count == 0, "hexane: nothing to colour");
            var ol = OrganicNames.Get("butan-1-ol"); var p3 = OrganicPage.Parts(ol);
            Is(p3.group.Select(i => ol.Atoms[i].El).OrderBy(e => e).SequenceEqual(new[] { "H", "O" }) && Kinds(ol, 1) == 2 && p3.branch.Count == 0, "butan-1-ol: C–O and O–H");
            var br = OrganicNames.Get("3-bromo-2-methylpentane"); var p4 = OrganicPage.Parts(br);
            Is(p4.group.Count == 1 && Kinds(br, 1) == 1 && p4.branch.Count(i => br.Atoms[i].El == "C") == 1, "a bromo group and one methyl branch");
        });
    }
}
