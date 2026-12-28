using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The series worked out from the atoms and bonds only, without the name.</summary>
    static string SeriesFromAtoms(OrganicStructure m)
    {
        bool Bond(int a, int b, int order) => m.Bonds.Any(x => (x.a == a && x.b == b || x.a == b && x.b == a) && x.order == order);
        if (m.Count("Cl") + m.Count("Br") > 0) return "Haloalkanes";
        var o = Enumerable.Range(0, m.Atoms.Count).Where(i => m.Atoms[i].El == "O").ToList(); bool oh = o.Any(i => m.Hydrogens(i) > 0);
        if (o.Count == 0) return m.Bonds.Any(b => m.Atoms[b.a].El == "C" && m.Atoms[b.b].El == "C" && b.order > 1) ? "Alkenes" : "Alkanes";
        if (o.Count == 2) return oh ? "Carboxylic acids" : "Esters";
        if (oh) return "Alcohols";
        int c = Enumerable.Range(0, m.Atoms.Count).First(i => m.Atoms[i].El == "C" && Bond(i, o[0], 2)); return m.Hydrogens(c) > 0 ? "Aldehydes" : "Ketones";
    }

    public static IEnumerable<(string, Action)> Passports()
    {
        yield return ("organic-passports: every field has one right answer, and it agrees with the atoms of the molecule", () =>
        {
            var b = new Bench("organic-passports", 1); var e = (OrganicPassports)b.E; var seen = new HashSet<string>(); var given = new HashSet<int>();
            for (int k = 0; k < OrganicPassports.AllCards.Count(); k++)
            {
                string name = e.CardName; seen.Add(name); given.Add(e.GivenWay); var m = OrganicNames.Get(name);
                Is(e.RightOf("molecular") == m.Formula, $"{name}: molecular formula");
                string series = SeriesFromAtoms(m); Is(e.RightOf("series") == series, $"{name}: {e.RightOf("series")} is not {series}");
                bool cc = m.Bonds.Any(x => m.Atoms[x.a].El == "C" && m.Atoms[x.b].El == "C" && x.order > 1); Is(e.RightOf("saturated") == (cc ? "Unsaturated" : "Saturated"), $"{name}: saturated");
                string force = series == "Alcohols" || series == "Carboxylic acids" ? "Hydrogen bonds" : series == "Alkanes" || series == "Alkenes" ? "London forces" : "Dipole–dipole forces"; Is(e.RightOf("force") == force, $"{name}: force");
                // The isomer: the same molecular formula and another structure, or none at all among the molecules the lab knows.
                string iso = e.RightOf("isomer");
                if (iso == OrganicPassports.NotPossible) Is(!OrganicNames.All.Any(o => o != name && OrganicNames.Get(o).Formula == m.Formula), $"{name} has an isomer");
                else { var p = iso.Split(':'); var other = OrganicNames.Get(p[0]); Is(other.Formula == m.Formula && p[0] != name, $"{name}: {iso}"); Is(p[1].Contains("functional") == (SeriesFromAtoms(other) != series), $"{name}: {iso}"); }
                // Each choice has one right option, and every other one has a hint.
                foreach (var c in e.Controls.OfType<LabChoice>().Where(c => c.Visible() && c.Id != "mode"))
                {
                    Is(c.Options.Distinct().Count() == c.Options.Length && c.Options.Length >= 2, $"{name}: options of {c.Id}");
                    string right = e.RightOf(c.Id); Is(c.Options.Count(x => x == right) == 1, $"{name}: one right option in {c.Id}");
                    foreach (var x in c.Options.Where(x => x != right)) { b.Pick(c.Id, x).Press("check"); Is(e.Message.Contains(":") && !e.Message.StartsWith("This passport"), $"{name}, {c.Id}: {e.Message}"); }
                    b.Pick(c.Id, right);
                }
                Is(e.Controls.First(c => c.Id == "degree").Visible() == (series == "Alcohols" || series == "Haloalkanes" && m.Count("Cl") + m.Count("Br") == 1), $"{name}: degree shown");
                b.Press("check"); Is(e.Message.StartsWith("This passport is complete"), $"{name}: {e.Message}");
                if (k < 4) b.Record(); b.Press("next");
            }
            Is(seen.Count == OrganicPassports.AllCards.Count() && given.Count == 3, "every card, given in all three ways");
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("organic-passports: the kinds of isomer are right for known pairs", () =>
        {
            foreach (var (a, c, kind) in new[] { ("butan-1-ol", "butan-2-ol", "positional"), ("butan-1-ol", "2-methylpropan-1-ol", "chain"), ("butanal", "butan-2-one", "functional"), ("propanoic acid", "methyl ethanoate", "functional"), ("pent-1-ene", "2-methylbut-1-ene", "chain"), ("2-bromopentane", "2-bromo-2-methylbutane", "chain"), ("pentan-2-one", "pentan-3-one", "positional") })
                Is(OrganicPassports.IsomerKind(a, c) == kind + " isomer", $"{a} and {c}: {OrganicPassports.IsomerKind(a, c)}");
            Is(OrganicPassports.IsomerKind("butane", "pentane") == null, "not isomers");
        });
    }
}
