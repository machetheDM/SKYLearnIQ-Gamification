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
        yield return ("molecule-builder: the functional group of every series is drawn as a structural formula, with its name", () =>
        {
            var want = new System.Collections.Generic.Dictionary<Homologous, (string name, int c, int h, int o, int cl, int open)>
            {
                [Homologous.Alkene] = ("Carbon–carbon double bond", 2, 0, 0, 0, 4), [Homologous.Alkyne] = ("Carbon–carbon triple bond", 2, 0, 0, 0, 2), [Homologous.Haloalkane] = ("Halogen atom (here Cl)", 1, 0, 0, 1, 3),
                [Homologous.Alcohol] = ("Hydroxyl group", 0, 1, 1, 0, 1), [Homologous.Aldehyde] = ("Formyl group", 1, 1, 1, 0, 1), [Homologous.Ketone] = ("Carbonyl group", 1, 0, 1, 0, 2),
                [Homologous.CarboxylicAcid] = ("Carboxyl group", 1, 1, 2, 0, 1), [Homologous.Ester] = ("Ester group", 1, 0, 2, 0, 2)
            };
            Is(MoleculeBuilder.GroupDrawing(Homologous.Alkane) == null, "an alkane has no functional group");
            foreach (var (s, w) in want)
            {
                var m = MoleculeBuilder.GroupDrawing(s);
                Is(MoleculeBuilder.Groups[(int)s].name == w.name, w.name);
                Is(m.Count("C") == w.c && m.Count("H") == w.h && m.Count("O") == w.o && m.Count("Cl") == w.cl && m.Count("Z") == w.open, $"{w.name}: {m.Count("C")} C, {m.Count("H")} H, {m.Count("O")} O, {m.Count("Z")} open bonds");
                Is(m.Atoms.Where(a => a.El == "C").All(a => m.Next(m.Atoms.IndexOf(a)).Sum(n => n.order) == 4), w.name + ": four bonds on each carbon");
            }
            var b = new Bench("molecule-builder", 1); b.Pick("series", "Aldehyde"); Is(b.E.Scene.Signs.Any(x => x.Text == "Formyl group"), "the card names the formyl group");
        });
    }
}
