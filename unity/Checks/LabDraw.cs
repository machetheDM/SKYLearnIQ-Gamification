using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Every drawing with up to two branches whose formula is that of the given molecule, with its name.</summary>
    static IEnumerable<(OrganicDraw.Plan plan, string name)> SameFormula(string given)
    {
        var g = OrganicNames.Get(given); int c = g.Count("C"), o = g.Count("O"), br = g.Count("Br"), cl = g.Count("Cl"); string f = g.Formula;
        for (int n = 1; n <= c; n++)
            for (int bond = 0; bond <= 2; bond++) for (int bondAt = 1; bondAt <= Math.Max(1, n - 1); bondAt++)
                for (int grp = 0; grp < OrganicDraw.Groups.Length; grp++) for (int grpAt = 1; grpAt <= n; grpAt++)
                {
                    if (bond == 0 && bondAt > 1 || (grp != 1 && grp != 3) && grpAt > 1) continue;
                    int oxygens = grp == 0 ? 0 : grp == 4 ? 2 : 1; if (oxygens != o) continue;
                    var kinds = new List<(int, int)> { (0, 1) }; for (int k = 1; k < OrganicDraw.BranchKinds.Length; k++) for (int at = 1; at <= n; at++) kinds.Add((k, at));
                    for (int i = 0; i < kinds.Count; i++) for (int j = i; j < kinds.Count; j++)
                    {
                        var (k1, a1) = kinds[i]; var (k2, a2) = kinds[j]; if (k1 == 0 && k2 != 0) continue;
                        int C = n + (k1 == 1 ? 1 : k1 == 2 ? 2 : 0) + (k2 == 1 ? 1 : k2 == 2 ? 2 : 0); if (C != c) continue;
                        if ((k1 == 3 ? 1 : 0) + (k2 == 3 ? 1 : 0) != br || (k1 == 4 ? 1 : 0) + (k2 == 4 ? 1 : 0) != cl) continue;
                        var p = new OrganicDraw.Plan { N = n, Bond = bond, BondAt = bondAt, Group = grp, GroupAt = grpAt, Branches = new[] { (k1, a1), (k2, a2), (0, 2) } };
                        var code = OrganicDraw.Code(p).code; if (code == null) continue;
                        OrganicStructure m; try { m = new OrganicStructure(code); } catch (ArgumentException) { continue; }
                        if (m.Formula != f) continue; var name = OrganicDraw.NameOf(p); if (name != null) yield return (p, name);
                    }
                }
    }

    public static IEnumerable<(string, Action)> Draw()
    {
        yield return ("organic-draw-structure: every compound of the list but the esters can be drawn, and impossible drawings are explained", () =>
        {
            var all = OrganicDraw.Drawable.ToList(); Is(all.Count >= 60, $"{all.Count} drawable");
            foreach (var n in OrganicNames.All.Where(n => !n.EndsWith("oate") && OrganicPassports.Chain(n) <= OrganicDraw.Most)) Is(all.Contains(n), n + " can be drawn");
            OrganicDraw.Plan P(int n, int bond = 0, int bondAt = 1, int grp = 0, int grpAt = 1, params (int, int)[] br) => new OrganicDraw.Plan { N = n, Bond = bond, BondAt = bondAt, Group = grp, GroupAt = grpAt, Branches = br.Concat(Enumerable.Repeat((0, 2), 3 - br.Length)).ToArray() };
            Is(OrganicDraw.Code(P(3, br: new[] { (1, 2), (1, 2), (1, 2) })).problem.Contains("four"), "five bonds on C2");
            Is(OrganicDraw.Code(P(4, grp: 3, grpAt: 1)).problem.Contains("aldehyde"), "a ketone at the end");
            Is(OrganicDraw.Code(P(3, bond: 1, bondAt: 3)).problem.Contains("ends"), "a bond past the end");
            Is(OrganicDraw.Code(P(3, bond: 1, grp: 1)).problem.Contains("one functional group"), "two groups");
            Is(OrganicDraw.Code(P(3, br: new[] { (1, 5) })).problem.Contains("no C5"), "a branch past the end");
            Is(OrganicDraw.NameOf(P(4, br: new[] { (1, 1) })) == "pentane", "a methyl on C1 makes the chain longer");
        });
        yield return ("organic-draw-structure: every isomer that is asked exists, and every Not possible is true", () =>
        {
            foreach (var (name, kind, possible) in OrganicDraw.AllIsomerTasks)
            {
                var found = SameFormula(name).Where(d => d.name != name && OrganicDraw.KindOf(name, d.name) == kind).Select(d => d.name).Distinct().ToList();
                Is(possible ? found.Count > 0 : found.Count == 0, $"{kind} of {name}: {string.Join(", ", found)}");
            }
        });
        yield return ("organic-draw-structure: the right drawing is accepted, a wrong one is named, and the same molecule is caught", () =>
        {
            var b = new Bench("organic-draw-structure", 2); var e = (OrganicDraw)b.E;
            for (int k = 0; k < 12; k++)
            {
                var want = OrganicDraw.Parse(e.Target); var wrong = OrganicDraw.Parse(e.Target); wrong.N += 1;
                if (OrganicDraw.Code(wrong).code != null && OrganicDraw.NameOf(wrong) != null && OrganicDraw.NameOf(wrong) != e.Target) { e.Set(wrong); b.Press("check"); Is(e.Message.StartsWith("You drew") && !e.Done, e.Message); }
                e.Set(want); b.Press("check"); Is(e.Message.StartsWith("Right") && e.Done, e.Target + ": " + e.Message);
                if (k < 3) b.Record(); b.Press("next");
            }
            b.Pick("part", "2. Draw an isomer");
            for (int k = 0; k < OrganicDraw.AllIsomerTasks.Count(); k++)
            {
                var (name, kind, possible) = e.Isomer;
                b.Press("check"); Is(e.Message.Contains("same molecule"), name + ": " + e.Message);
                if (possible)
                {
                    b.Press("none"); Is(e.Message.Contains("does exist"), e.Message);
                    var d = SameFormula(name).First(x => x.name != name && OrganicDraw.KindOf(name, x.name) == kind);
                    var other = SameFormula(name).FirstOrDefault(x => x.name != name && OrganicDraw.KindOf(name, x.name) is string q && q != kind);
                    if (other.plan != null) { e.Set(other.plan); b.Press("check"); Is(e.Message.Contains("The question asks for"), e.Message); }
                    e.Set(d.plan); b.Press("check"); Is(e.Message.StartsWith("Right"), $"{kind} of {name}: {d.name}: {e.Message}");
                }
                else { b.Press("none"); Is(e.Message.StartsWith("Right"), e.Message); }
                if (k < 2) b.Record(); b.Press("next");
            }
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
    }
}
