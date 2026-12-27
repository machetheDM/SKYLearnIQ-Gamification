using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The atoms of one side of an equation: organic names from the lab's list, and inorganic formulae such as H₂O or NaBr.</summary>
    static Dictionary<string, int> Atoms(string side)
    {
        var all = new Dictionary<string, int>(); void Put(string el, int n) { all[el] = all.TryGetValue(el, out var k) ? k + n : n; }
        foreach (var part in side.Split('+').Select(p => p.Trim()).Where(p => p != ""))
        {
            if (OrganicNames.All.Contains(part)) { var m = OrganicNames.Get(part); foreach (var el in new[] { "C", "H", "O", "Cl", "Br" }) Put(el, m.Count(el)); continue; }
            string f = string.Concat(part.Select(c => c >= '₀' && c <= '₉' ? (char)('0' + c - '₀') : c));
            foreach (System.Text.RegularExpressions.Match x in System.Text.RegularExpressions.Regex.Matches(f, @"([A-Z][a-z]?)(\d*)")) Put(x.Groups[1].Value, x.Groups[2].Value == "" ? 1 : int.Parse(x.Groups[2].Value));
        }
        return all.Where(p => p.Value != 0).ToDictionary(p => p.Key, p => p.Value);
    }
    static bool Unsaturated(string name) { var m = OrganicNames.Get(name); return m.Bonds.Any(b => m.Atoms[b.a].El == "C" && m.Atoms[b.b].El == "C" && b.order > 1); }

    public static IEnumerable<(string, Action)> Moves()
    {
        yield return ("organic-three-moves: every equation balances, the move agrees with the C–C bonds, and one term is accepted", () =>
        {
            var b = new Bench("organic-three-moves", 2); var e = (OrganicMoves)b.E; var moves = new HashSet<string>();
            for (int k = 0; k < e.Rounds; k++)
            {
                b.Wait(0.1); var (from, to, move, term) = e.Now; string piece = "", others = "";
                // The arrow on the card shows the whole equation.
                string arrow = b.E.Scene.Signs.First(s => s.Text.Contains("→")).Text; var sides = arrow.Split('→'); piece = sides[0].Replace("+", " + "); others = sides[1];
                var left = Atoms(from + " " + piece); var right = Atoms(to + " " + others);
                foreach (var el in left.Keys.Union(right.Keys).Where(x => x != "Na" && x != "K")) Is(left.TryGetValue(el, out var p) && right.TryGetValue(el, out var q) && p == q, $"{from} {piece} → {to} {others}: {el} doesn't balance");
                string change = Unsaturated(from) ? Unsaturated(to) ? "?" : "Unsaturated → saturated" : Unsaturated(to) ? "Saturated → unsaturated" : "Saturated → saturated";
                string want = change.StartsWith("Uns") ? OrganicMoves.Add : change.EndsWith("unsaturated") ? OrganicMoves.TakeOut : OrganicMoves.Swap; Is(want == move, $"{from} → {to}: {move}"); moves.Add(move);
                int accepted = 0;
                foreach (var t in e.Controls.OfType<LabChoice>().First(c => c.Id == "term").Options)
                {
                    b.Pick("change", change).Pick("move", move).Pick("term", t).Press("check");
                    if (e.Message.StartsWith("Right")) { accepted++; Is(t == term, t); if (k < 3) b.Record(); b.Press("next"); break; }
                    Is(e.Message.Length > 20, "a hint");
                }
                Is(accepted == 1, $"{from} → {to}: one term");
            }
            Is(moves.Count == 3, "all three moves");
            b.Pick("part", "2. Base twins");
            for (int i = 0; i < 5; i++)
            {
                var t = e.Twin; var h = OrganicNames.Get(t.halo); var a = OrganicNames.Get(t.alcohol); var n = OrganicNames.Get(t.alkene);
                Is(a.Count("C") == h.Count("C") && n.Count("C") == h.Count("C") && a.Count("O") == 1 && Unsaturated(t.alkene) && !Unsaturated(t.alcohol), t.halo);
                b.Press("react").Wait(1).Pick("dilute", t.alkene).Pick("strong", t.alkene).Pick("diluteKind", "Swap: substitution (hydrolysis)").Pick("strongKind", "Take out: elimination (dehydrohalogenation)").Press("checkTwins");
                Is(e.Message.Contains("–OH"), e.Message);
                b.Pick("dilute", t.alcohol).Pick("strong", t.alcohol).Press("checkTwins"); Is(e.Message.Contains("double bond"), e.Message);
                b.Pick("strong", t.alkene).Press("checkTwins"); Is(e.Message.StartsWith("Right"), e.Message);
                if (i == 0) b.Record(); b.Press("nextTwins");
            }
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
    }
}
