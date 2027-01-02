using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> TableFour()
    {
        yield return ("Table 4 equations: every pair balances atoms, charge and electrons, and the higher E° is reduced", () =>
        {
            Is(TableFourEquations.All.Zip(TableFourEquations.All.Skip(1), (a, b) => a.E < b.E).All(x => x), "the table runs from the weakest oxidising agent up");
            int pairs = 0;
            foreach (var a in TableFourEquations.All) foreach (var b in TableFourEquations.All)
            {
                if (!TableFourEquations.Fits(a, b)) continue; pairs++;
                var p = TableFourEquations.Make(a, b);
                Is(p.Cathode.E > p.Anode.E && p.Emf > 0, $"{a.Name} and {b.Name}: the higher E° is the cathode, and E°cell is positive");
                Is(p.KC * p.Cathode.N == p.KA * p.Anode.N, $"{a.Name} and {b.Name}: the electrons balance");
                var sides = p.Net.Split('→'); Is(Charge(sides[0]) == Charge(sides[1]), $"{p.Net}: the charge balances");
                foreach (var el in new[] { "Mg", "Al", "Zn", "Fe", "Ni", "Pb", "H", "Cu", "I", "Ag", "Br", "Cl", "Mn", "O" }) Is(Atoms(sides[0], el) == Atoms(sides[1], el), $"{p.Net}: {el} balances");
                Is(p.Net != p.Backwards && p.Net != TableFourEquations.NotTurned(p), p.Net + ": the wrong options differ");
            }
            Is(pairs > 100, "many pairs to practise");
            var al = TableFourEquations.Make(TableFourEquations.All.First(c => c.Name == "Al³⁺/Al"), TableFourEquations.All.First(c => c.Name == "Cu²⁺/Cu"));
            Is(al.Net == "3Cu²⁺ + 2Al → 3Cu + 2Al³⁺", "aluminium and copper: " + al.Net);
            var mn = TableFourEquations.Make(TableFourEquations.All.First(c => c.Name == "MnO₄⁻/Mn²⁺"), TableFourEquations.All.First(c => c.Name == "Fe³⁺/Fe²⁺"));
            Is(mn.Net == "MnO₄⁻ + 8H⁺ + 5Fe²⁺ → Mn²⁺ + 4H₂O + 5Fe³⁺", "permanganate and iron(II): " + mn.Net);
        });
        yield return ("Table 4 equations: Next step builds the equation, a shared species is refused, and the questions can be answered", () =>
        {
            var b = new Bench("table4-equations", 3); var e = (TableFourEquations)b.E;
            Is(e.Now.Cathode.Name == "Cu²⁺/Cu" && e.Line(0) == "", "zinc and copper at first, with nothing worked out");
            for (int i = 0; i < 6; i++) b.Press("next");
            Is(e.Line(0) == "Reduction (cathode): Cu²⁺ + 2e⁻ → Cu" && e.Line(1) == "Oxidation (anode): Zn → Zn²⁺ + 2e⁻" && e.Line(4) == "Net: Cu²⁺ + Zn → Cu + Zn²⁺" && e.Line(5).EndsWith("+1,10 V"), "the steps: " + e.Line(5));
            b.Pick("first", "Fe²⁺/Fe").Pick("second", "Fe³⁺/Fe²⁺"); Is(e.Now == null, "Fe²⁺ in both is refused");
            for (int i = 0; i < 10; i++) { b.Press("pair"); Is(e.Now != null, "a new pair always fits"); }
            Is(b.AnswerAll() == b.E.Questions.Sum(q => q.Marks), "right answers earn every mark");
            foreach (var q in b.E.Questions.Where(q => q.Gaps != null)) foreach (var g in q.Gaps.All) Is(g.Options.Distinct().Count() == g.Options.Length, q.Concept + ": the options of a gap differ");
        });
    }

    static int Charge(string side)
    {
        int total = 0;
        foreach (var term in side.Split('+').Select(t => t.Trim()).Where(t => t != ""))
        {
            int k = int.TryParse(new string(term.TakeWhile(char.IsDigit).ToArray()), out var n) ? n : 1; string s = new string(term.SkipWhile(char.IsDigit).ToArray());
            int q = s.EndsWith("⁻") ? -1 : s.EndsWith("⁺") ? 1 : 0; if (q != 0) { char d = s.Length > 1 ? s[s.Length - 2] : ' '; int m = "¹²³⁴⁵".IndexOf(d) + 1; q *= m > 0 ? m : 1; }
            total += k * q;
        }
        return total;
    }

    static int Atoms(string side, string el)
    {
        const string subs = "₀₁₂₃₄₅₆₇₈₉"; int total = 0;
        foreach (var term in side.Split('+').Select(t => t.Trim()).Where(t => t != ""))
        {
            int k = int.TryParse(new string(term.TakeWhile(char.IsDigit).ToArray()), out var n) ? n : 1; string s = new string(term.SkipWhile(char.IsDigit).ToArray());
            for (int i = 0; i < s.Length; i++)
            {
                if (!char.IsUpper(s[i])) continue; int j = i + 1; while (j < s.Length && char.IsLower(s[j])) j++;
                if (s.Substring(i, j - i) != el) continue; int c = 0; while (j < s.Length && subs.IndexOf(s[j]) >= 0) { c = c * 10 + subs.IndexOf(s[j]); j++; }
                total += k * (c == 0 ? 1 : c);
            }
        }
        return total;
    }
}
