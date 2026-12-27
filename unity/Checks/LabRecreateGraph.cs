using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>A gas mixture worked out on its own, without the code of the lab: only n, V, the coefficients, ΔH and Kc.</summary>
    static double[] Settled(double[] n, int[] nu, double v, double kc)
    {
        double low = -1e9, high = 1e9; for (int i = 0; i < n.Length; i++) { if (nu[i] < 0) high = Math.Min(high, n[i] / -nu[i]); else low = Math.Max(low, -n[i] / nu[i]); }
        double Q(double x) { double q = 0; for (int i = 0; i < n.Length; i++) q += nu[i] * Math.Log(Math.Max(1e-300, (n[i] + nu[i] * x) / v)); return q; }
        for (int k = 0; k < 200; k++) { double m = (low + high) / 2; if (Q(m) < Math.Log(kc)) low = m; else high = m; }
        return n.Select((a, i) => a + nu[i] * low).ToArray();
    }

    static readonly string[] When = { "t₁", "t₂", "t₃" }, FactorNames = { "Concentration", "Volume", "Temperature", "Catalyst" };
    static int FactorNumber(string change) => change.StartsWith("Add a catalyst") ? 3 : change.StartsWith("Add") || change.StartsWith("Remove") ? 0 : change.EndsWith("volume") ? 1 : 2;
    static void Choose(Bench b, int k, string change)
    {
        if (b.E.Controls.First(c => c.Id == "time").Visible()) b.Pick("time", When[k]);
        int f = FactorNumber(change); b.Pick("factor", FactorNames[f]); if (f < 3) b.Pick("how", change);
    }
    static (string left, string right) Sides(string equation) { var p = equation.Split('⇌'); return (p[0], p[1]); }
    static int GasMoles(string side) => side.Split('+').Select(t => t.Trim()).Sum(t => char.IsDigit(t[0]) ? t[0] - '0' : 1);

    /// <summary>The reaction that is favoured, worked out from the text of the problem only.</summary>
    static string FavouredBy(string change, string equation, bool exothermic, Func<string, bool> isLeft)
    {
        var (left, right) = Sides(equation); int gas = GasMoles(right) - GasMoles(left);
        if (change == "Add a catalyst") return "Neither"; if (change.EndsWith("volume")) return gas == 0 ? "Neither" : gas < 0 == change.StartsWith("Smaller") ? "Forward" : "Reverse";
        if (change == "Heat" || change == "Cool") return exothermic == (change == "Cool") ? "Forward" : "Reverse";
        return isLeft(change.Split(' ').Last()) == change.StartsWith("Add") ? "Forward" : "Reverse";
    }

    public static IEnumerable<(string, Action)> RecreateGraph()
    {
        yield return ("equilibrium-recreate-graph: right changes lay the lines on each other, and the reasons agree with the equation", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("equilibrium-recreate-graph", seed); var e = (RecreateEquilibriumGraph)b.E;
                b.Press("example").Wait(4.2).Press("next");
                for (int graph = 1; graph <= 6; graph++)
                {
                    var words = e.TargetWords(); string equation = b.Read("Reaction"); bool exo = equation.Contains("ΔH < 0"); equation = equation.Substring(0, equation.IndexOf(", ΔH")); var (left, right) = Sides(equation);
                    for (int k = 0; k < words.Length; k++) Choose(b, k, words[k]);
                    b.Press("draw").Until(() => e.Controls.First(c => c.Id == "favoured").Visible(), 12);
                    for (int i = 0; i < (e.Board.Plane.NameY.StartsWith("Rate") ? 2 : equation.Contains("N₂O₄") ? 2 : 3); i++)
                    { var (given, mine) = e.Board.Curves(i); Is(given.Length == mine.Length, "the same points"); for (int j = 0; j < given.Length; j++) { Close(given[j].x, mine[j].x, 1e-6, "time"); Close(given[j].y, mine[j].y, 1e-6, "height"); } }
                    // Which gas has which letter? The odd one out is asked for by name.
                    var which = e.Controls.OfType<LabChoice>().First(c => c.Id == "which"); int rows = e.Table.Rows.Count;
                    for (int k = 0; k < words.Length; k++)
                    {
                        if (which.Visible()) { bool found = false; foreach (var x in which.Options) { b.Pick("which", x).Pick("favoured", "Neither").Pick("because", "Both rates change equally").Pick("kc", "Increases"); e.Record(); if (!e.Message.Contains("alone")) { found = true; break; } } Is(found, "one letter is the odd gas"); }
                        string change = words[k]; bool IsLeft(string gas) => gas == "reactant" || left.Contains(gas) && gas != "product"; string want = null;
                        foreach (string f in new[] { "Forward", "Reverse", "Neither" }) foreach (string why in e.Controls.OfType<LabChoice>().First(c => c.Id == "because").Options) foreach (string way in new[] { "Increases", "Decreases", "Stays the same" })
                        {
                            if (want != null) continue; b.Pick("favoured", f).Pick("because", why).Pick("kc", way); e.Record(); if (e.Table.Rows.Count == rows + k + 1) want = f + "|" + why + "|" + way;
                        }
                        Is(want != null, "one reason is accepted"); var got = want.Split('|'); var row = e.Table.Rows[rows + k]; string named = row[1].Text;
                        Is(got[0] == FavouredBy(named, equation, exo, IsLeft), $"seed {seed}: {named} in {equation}, exothermic {exo}: {got[0]}");
                        string kc = named == "Heat" ? exo ? "Decreases" : "Increases" : named == "Cool" ? exo ? "Increases" : "Decreases" : "Stays the same"; Is(got[2] == kc, $"{named}: Kc {got[2]}");
                        Is(got[1].StartsWith("Both") == (got[0] == "Neither"), got[1]); if (named == "Heat") Is(got[1].Contains("endothermic"), got[1]); if (named == "Cool") Is(got[1].Contains("exothermic"), got[1]); if (named == "Smaller volume" && got[0] != "Neither") Is(got[1].Contains("fewer"), got[1]);
                    }
                    if (graph < 6) b.Press("next");
                }
                Is(b.AnswerAll() == e.Total, "full marks");
            }
        });
        yield return ("equilibrium-recreate-graph: every other change is refused with a hint, and none of them fits what the problem tells", () =>
        {
            int hints = 0; var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 9; seed++)
            {
                var b = new Bench("equilibrium-recreate-graph", seed); var e = (RecreateEquilibriumGraph)b.E; b.Press("example").Wait(4.2).Press("next");
                for (int graph = 1; graph <= 1 + seed % 4; graph++)
                {
                    var words = e.TargetWords(); string told = e.Formula();
                    for (int k = 0; k < words.Length; k++)
                    {
                        var menu = new List<string>(); foreach (int f in new[] { 0, 1, 2, 3 }) { if (e.Controls.First(c => c.Id == "time").Visible()) b.Pick("time", When[k]); b.Pick("factor", FactorNames[f]); menu.AddRange(f == 3 ? new[] { "Add a catalyst" } : e.Controls.OfType<LabChoice>().First(c => c.Id == "how").Options); }
                        Is(!(told.Contains("temperature") && FactorNumber(words[k]) == 2) && !(told.Contains("volume") && FactorNumber(words[k]) == 1) && !(told.Contains("catalyst") && FactorNumber(words[k]) == 3), "the answer agrees with what is told");
                        string same = null;
                        if (k == words.Length - 1 || seed % 3 == 0) foreach (string other in menu.Where(m => m != words[k]))
                        {
                            Choose(b, k, other); b.Press("draw").Until(() => !e.Controls.OfType<LabButton>().First(c => c.Id == "draw").Caption.EndsWith("…"), 12); Is(!e.Message.Contains("match") && e.Message.Length > 20, $"{other} for {words[k]}: {e.Message}"); Is(!e.Message.Contains(words[k]), "the hint gives the answer: " + e.Message);
                            hints++; kinds.Add(string.Concat(e.Message.Where(char.IsLetter).Take(30))); if (e.Message.Contains("the problem says")) { same = other; Is(told != "", "told"); }
                        }
                        Choose(b, k, words[k]); b.Press("draw").Until(() => !e.Controls.OfType<LabButton>().First(c => c.Id == "draw").Caption.EndsWith("…"), 12); Is(e.Message.Contains("match"), words[k] + ": " + e.Message);
                    }
                    // Give the reasons by trying them, to come to the next graph.
                    var which = e.Controls.OfType<LabChoice>().First(c => c.Id == "which"); int all = e.Table.Rows.Count + words.Length;
                    foreach (string _ in words) { int n = e.Table.Rows.Count; for (int w = 0; w < (which.Visible() ? 3 : 1); w++) for (int i = 0; i < 63 && e.Table.Rows.Count == n; i++) { if (which.Visible()) which.Set(w); foreach (var (id, v) in new[] { ("favoured", i % 3), ("because", i / 3 % 7), ("kc", i / 21) }) e.Controls.OfType<LabChoice>().First(c => c.Id == id).Set(v); e.Record(); } }
                    Is(e.Table.Rows.Count == all, "every reason is found"); if (graph < 1 + seed % 4) b.Press("next");
                }
            }
            Is(hints > 90 && kinds.Count >= 7, $"{hints} hints of {kinds.Count} kinds");
        });
        yield return ("equilibrium-recreate-graph: the heights before and after each change agree with Kc worked out in another way", () =>
        {
            // The table of the design: what jumps, for each kind of graph.
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("equilibrium-recreate-graph", seed); var e = (RecreateEquilibriumGraph)b.E; var q = b.Q("Build a graph"); q.Show(); b.Wait(0.1); var words = e.TargetWords(); string equation = b.Read("Reaction").Split(new[] { ", ΔH" }, StringSplitOptions.None)[0];
                var terms = equation.Replace("(g)", "").Split('⇌').SelectMany((side, s) => side.Split('+').Select(t => t.Trim()).Select(t => (gas: t.TrimStart('2', '3'), nu: (s == 0 ? -1 : 1) * (char.IsDigit(t[0]) ? t[0] - '0' : 1)))).ToArray();
                var curves = Enumerable.Range(0, 3).Take(terms.Length).Select(i => e.Board.Curves(i).given).ToArray();
                if (terms[0].nu > 0 || terms.Length != curves.Length) throw new Exception("reading the equation");
                // The curves are in the order of the names of the reaction, which can be the other way round for a turned equation.
                double C(int i, double t, bool after) { var p = curves[i].Where(v => Math.Abs(v.x - t) < 1e-6).ToArray(); return (after ? p.Last() : p.First()).y; }
                var names = terms.Select(t => t.gas).ToArray(); if (words.Any(w => w.StartsWith("Add") || w.StartsWith("Remove")) && equation.IndexOf("2SO₃") == 0) names = new[] { "SO₂", "O₂", "SO₃" }; if (equation.IndexOf("2NH₃") == 0) names = new[] { "N₂", "H₂", "NH₃" }; if (equation.IndexOf("2SO₃") == 0) names = new[] { "SO₂", "O₂", "SO₃" }; if (equation.IndexOf("2AB") == 0) names = new[] { "A₂", "B₂", "AB" };
                var nu = names.Select(n => terms.First(t => t.gas == n).nu).ToArray(); double K(double t, bool after) { double k = 1; for (int i = 0; i < nu.Length; i++) k *= Math.Pow(C(i, t, after), nu[i]); return k; }
                double k0 = K(0, true);
                for (int k = 0; k < 3; k++)
                {
                    double t = 8 + 20 * k, k1 = K(t, false), end = k == 2 ? 68 : t + 20, k2 = K(end, false); var jump = Enumerable.Range(0, nu.Length).Select(i => C(i, t, true) / C(i, t, false)).ToArray();
                    if (FactorNumber(words[k]) == 0) { int g = Array.IndexOf(names, words[k].Split(' ')[1]); Is(jump[g] > 1.1 == words[k].StartsWith("Add") && jump.Where((_, i) => i != g).All(j => Math.Abs(j - 1) < 1e-9), $"{words[k]} moves only one curve"); Close(k2 / k1, 1, 0.08, words[k] + " does not change Kc"); }
                    else if (FactorNumber(words[k]) == 1) { double f = words[k] == "Smaller volume" ? 1 / 0.62 : 1 / 1.5; Is(jump.All(j => Math.Abs(j - f) < 1e-9), "all the concentrations change by the same factor"); Close(k2 / k1, 1, 0.08, words[k] + " does not change Kc"); }
                    else { Is(jump.All(j => Math.Abs(j - 1) < 1e-9), "temperature makes no jump"); bool exo = b.Read("Reaction").Contains("ΔH < 0"); Is(k2 / k1 > 1.8 == ((words[k] == "Cool") == exo) && Math.Abs(Math.Log(k2 / k1)) > 0.6, $"{words[k]} {equation}: Kc changes {k2 / k1}"); }
                    // The end of the period is the equilibrium of the mixture just after the change.
                    var from = nu.Select((_, i) => C(i, t, true)).ToArray(); var settled = Settled(from, nu, 1, k2); for (int i = 0; i < nu.Length; i++) Close(C(i, end, false), settled[i], 0.02 * settled.Max(), "the equilibrium after " + words[k]);
                }
                Is(q.Check().Is == Judged.Unread, "nothing chosen yet"); for (int k = 0; k < 3; k++) { b.Pick("time", When[k]); Choose(b, k, words[k]); } Is(q.Check().Is == Judged.Right, "the right choices");
                Choose(b, 1, words[1] == "Heat" ? "Cool" : "Heat"); if (e.TargetWords()[1] != words[1]) throw new Exception(); var v2 = q.Check(); Is(v2.Is == Judged.Wrong && Math.Abs(v2.Part - 2 / 3.0) < 1e-9 && !v2.Help.Contains(words[1]), v2.Help);
            }
        });
    }
}
