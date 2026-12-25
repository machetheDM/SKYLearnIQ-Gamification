// Checks of the science and the course of ph-scale, neutralisation, oxidation-numbers and cell-goes-flat.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> AtpIons()
    {
        yield return ("ph-scale: indicators and meter agree for every everyday solution", AtpIonsEveryday);
        yield return ("ph-scale: one dilution is one step, and water never makes an acid basic", AtpIonsDilute);
        yield return ("ph-scale: weak acids and bases have the pH of their Ka and Kb", AtpIonsWeak);
        yield return ("ph-scale: a careful learner records eight solutions and gets full marks", AtpIonsScaleLearner);
        yield return ("neutralisation: all 23 pairs balance, atom by atom", AtpIonsEquations);
        yield return ("neutralisation: the solution at the equivalence point is right for each kind of pair", AtpIonsNature);
        yield return ("neutralisation: end point and equivalence point", AtpIonsEndPoint);
        yield return ("neutralisation: a learner builds an equation with the hints, and gets full marks", AtpIonsPairsLearner);
        yield return ("oxidation-numbers: each reaction can be solved, and only four are redox", AtpIonsOxidation);
        yield return ("cell-goes-flat: ions, masses and emf until equilibrium, and back", AtpIonsFlat);
        yield return ("cell-goes-flat: concentration changes the emf, the size of the strips does not", AtpIonsEmf);
    }

    static double AtpIonsNumber(string s) => double.Parse(s.Split(' ')[0].Replace(',', '.').Replace('−', '-'), CultureInfo.InvariantCulture);

    static void AtpIonsEveryday()
    {
        for (int seed = 1; seed <= 6; seed++)
        {
            var b = new Bench("ph-scale", seed); double before = -1;
            var names = new[] { "Lemon juice", "Vinegar", "Rainwater", "Pure water", "Sea water", "Household ammonia", "Limewater" };
            var words = new[] { "red, yellow, colourless", "red, yellow, colourless", "yellow, yellow, colourless", "yellow, green, colourless", "yellow, blue, colourless", "yellow, blue, pink", "yellow, blue, pink" };
            for (int i = 0; i < names.Length; i++)
            {
                b.Pick("sample", names[i]).Wait(0.2); Is(b.Read("pH meter") == "–", "the meter must not show the pH before it is used");
                int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "nothing to record yet");
                b.Press("drop").Wait(5); Is(b.Read("pH meter") == "–", "the pH is still hidden"); b.Press("dip").Wait(3).Record();
                var row = b.E.Table.Rows.Last(); Is(row[1].Text == words[i], $"{names[i]}: {row[1].Text}"); Is(row[2].Number > before - 0.05, "the solutions are in the order of their pH"); before = row[2].Number;
            }
        }
    }

    static void AtpIonsDilute()
    {
        foreach (var acid in new[] { true, false })
        {
            var b = new Bench("ph-scale"); b.Pick("part", "2 Add water").Wait(1); if (!acid) b.Pick("strong", "NaOH").Wait(2);
            for (int n = 0; n <= 7; n++)
            {
                double ph = AtpIonsNumber(b.Read("pH meter")), simple = acid ? 1 + n : 13 - n;
                if (n <= 5) Close(ph, simple, 0.05, $"after {n} dilutions"); else Close(ph, 7, 0.25, $"after {n} dilutions, close to 7");
                Is(acid ? ph <= 7 : ph >= 7, "dilution can't pass 7"); if (n < 7) b.Press("dilute").Wait(4);
            }
        }
    }

    static void AtpIonsWeak()
    {
        var b = new Bench("ph-scale"); b.Pick("part", "3 Weak acids and bases").Wait(2);
        foreach (var (name, k, basic) in new[] { ("Methanoic acid", 1.8e-4, false), ("Ethanoic acid", 1.8e-5, false), ("Hypochlorous acid", 2.9e-8, false), ("Methylamine", 4.4e-4, true), ("Ammonia", 1.8e-5, true), ("Phenylamine", 4.3e-10, true) })
            foreach (var (label, c) in new[] { ("0,1 mol·dm⁻³", 0.1), ("0,01 mol·dm⁻³", 0.01) })
            {
                b.Pick("weak", name).Wait(1).Pick("amount", label).Wait(3);
                double x = (-k + Math.Sqrt(k * k + 4 * k * c)) / 2, p = -Math.Log10(x); Close(AtpIonsNumber(b.Read("pH meter")), basic ? 14 - p : p, 0.07, name + ", " + label);      // x² = K(c − x)
            }
    }

    static void AtpIonsScaleLearner()
    {
        for (int seed = 1; seed <= 5; seed++)
        {
            var b = new Bench("ph-scale", seed);
            foreach (var s in new[] { "Vinegar", "Rainwater", "Sea water", "Limewater" }) { b.Pick("sample", s).Wait(0.2).Press("drop").Wait(5).Set("place", 5).Press("dip").Wait(3).Record(); Is(!b.E.QuestionsOpen, "the questions wait for the other parts"); }
            b.Pick("part", "2 Add water").Wait(2).Record().Press("dilute").Wait(4).Record(); b.Pick("part", "3 Weak acids and bases").Wait(2).Record().Pick("amount", "0,01 mol·dm⁻³").Wait(3).Record();
            Is(b.E.QuestionsOpen, "eight solutions are enough"); Is(b.E.Graph() != null, "two dilutions make a graph");
            Is(b.AnswerAll() == b.E.Total && b.E.Total == 15, $"{b.E.Got} of {b.E.Total}");
        }
        var w = new Bench("ph-scale"); w.Press("drop").Wait(5).Set("place", 7).Press("dip").Wait(3); Is(w.E.Message.Contains("methyl orange would be yellow") && w.E.Message.Contains("but your tube is red"), "a wrong place gets help: " + w.E.Message);
        w = new Bench("ph-scale"); w.Press("drop").Wait(5).Set("place", 2).Press("dip").Wait(3); Is(w.E.Message.StartsWith("Your place fits"), w.E.Message);
    }

    /// <summary>The atoms on one side of an equation, such as 2HCl + Na₂CO₃.</summary>
    static SortedDictionary<string, int> AtpIonsAtomsOf(string side)
    {
        var all = new SortedDictionary<string, int>();
        int Digits(string s, ref int i, string digits) { int n = 0; while (i < s.Length && digits.IndexOf(s[i]) >= 0) n = n * 10 + digits.IndexOf(s[i++]); return n == 0 ? 1 : n; }
        foreach (var term in side.Split(" + "))
        {
            int i = 0, many = Digits(term, ref i, "0123456789"); var groups = new Stack<Dictionary<string, int>>(); groups.Push(new Dictionary<string, int>());
            while (i < term.Length)
            {
                if (term[i] == '(') { groups.Push(new Dictionary<string, int>()); i++; continue; }
                if (term[i] == ')') { i++; int k = Digits(term, ref i, "₀₁₂₃₄₅₆₇₈₉"); var g = groups.Pop(); foreach (var x in g) groups.Peek()[x.Key] = groups.Peek().GetValueOrDefault(x.Key) + x.Value * k; continue; }
                Is(char.IsUpper(term[i]), "can't read " + term); string e = term[i++].ToString(); while (i < term.Length && char.IsLower(term[i])) e += term[i++];
                groups.Peek()[e] = groups.Peek().GetValueOrDefault(e) + Digits(term, ref i, "₀₁₂₃₄₅₆₇₈₉");
            }
            foreach (var x in groups.Pop()) all[x.Key] = all.GetValueOrDefault(x.Key) + x.Value * many;
        }
        return all;
    }

    static void AtpIonsEquations()
    {
        var b = new Bench("neutralisation"); var e = (NeutralisationPairs)b.E; int pairs = 0;
        foreach (var acid in new[] { "HCl", "HNO₃", "H₂SO₄", "CH₃COOH", "(COOH)₂" })
            foreach (var other in new[] { "NaOH", "KOH", "NH₃", "NaHCO₃", "Na₂CO₃" })
            {
                b.Pick("base", "NaOH").Pick("acid", acid).Pick("base", other); if (!e.Equation.StartsWith(acid) && !e.Equation.StartsWith("2" + acid)) { Is(other == "NH₃", "only ammonia changes the acid"); continue; }
                pairs++; var sides = e.Equation.Split(" → "); var l = AtpIonsAtomsOf(sides[0]); var r = AtpIonsAtomsOf(sides[1]); Is(l.SequenceEqual(r), $"not balanced: {e.Equation}");
                for (int s = 0; s < 4; s++) b.Wait(2).Press("next");
            }
        Is(pairs == 23, pairs + " pairs");
        string Of(string acid, string other) { b.Pick("base", "NaOH").Pick("acid", acid).Pick("base", other); return e.Equation; }
        Is(Of("H₂SO₄", "NaOH") == "H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O", e.Equation); Is(Of("HCl", "Na₂CO₃") == "2HCl + Na₂CO₃ → 2NaCl + H₂O + CO₂", e.Equation);
        Is(Of("(COOH)₂", "KOH") == "(COOH)₂ + 2KOH → (COO)₂K₂ + 2H₂O", e.Equation); Is(Of("H₂SO₄", "NH₃") == "H₂SO₄ + 2NH₃ → (NH₄)₂SO₄", e.Equation); Is(Of("CH₃COOH", "Na₂CO₃") == "2CH₃COOH + Na₂CO₃ → 2CH₃COONa + H₂O + CO₂", e.Equation);
    }

    static void AtpIonsNature()
    {
        var b = new Bench("neutralisation"); var e = (NeutralisationPairs)b.E; b.Pick("part", "3 Add the base");
        foreach (var (acid, other, volume, nature, ph) in new[] { ("HCl", "NaOH", 20, "Neutral", 7.0), ("HNO₃", "KOH", 20, "Neutral", 7.0), ("H₂SO₄", "NaOH", 40, "Neutral", 7.0), ("HCl", "NH₃", 20, "Acidic", 5.28), ("CH₃COOH", "NaOH", 20, "Basic", 8.72), ("(COOH)₂", "NaOH", 40, "Basic", 8.37), ("HCl", "Na₂CO₃", 10, "Acidic", 3.92) })
        {
            b.Pick("base", "NaOH").Pick("acid", acid).Pick("base", other); Close(e.Equivalence, volume, 1e-9, acid + " with " + other); Is(e.Nature == nature, $"{acid} with {other} is {e.Nature}"); Close(e.PH(e.Equivalence), ph, 0.06, $"pH of {acid} with {other}");
            double last = 0; for (double v = 0; v <= 50; v += 0.5) { double p = e.PH(v); Is(p > last - 1e-6 && p > 0 && p < 14, $"{acid} with {other}: the pH can't fall from {last} to {p} at {v} cm³"); last = p; }
        }
        b.Pick("acid", "CH₃COOH").Pick("base", "Na₂CO₃"); Is(b.E.Message.StartsWith("Sodium carbonate is a weak base"), b.E.Message);
    }

    static void AtpIonsEndPoint()
    {
        var b = new Bench("neutralisation"); var e = (NeutralisationPairs)b.E; b.Pick("part", "3 Add the base").Pick("acid", "CH₃COOH").Pick("indicator", "Methyl orange").Pick("predict", "Basic").Press("run").Until(() => e.Message.StartsWith("End point"));
        double v = AtpIonsNumber(b.Read("Base added")); Is(v > 1 && v < 3, "methyl orange changes far too early: " + v); b.Press("run").Until(() => e.Message.StartsWith("Equivalence")); Is(b.Read("Base added") == "20,0 cm³" && e.Message.Contains("prediction was right"), e.Message);
        b.Press("run").Until(() => e.Message.Contains("poor choice")); b.Pick("indicator", "Phenolphthalein").Press("run").Until(() => e.Message.StartsWith("Equivalence")); Is(e.Message.Contains("changes here too"), e.Message); b.Press("run").Until(() => e.Message.Contains("good choice"));
    }

    static void AtpIonsPairsLearner()
    {
        for (int seed = 1; seed <= 5; seed++) { var x = new Bench("neutralisation", seed); Is(x.AnswerAll() == x.E.Total && x.E.Total == 12, $"{x.E.Got} of {x.E.Total}"); }
        var b = new Bench("neutralisation"); b.Pick("part", "2 Equation and salt").Pick("acid", "H₂SO₄").Pick("base", "KOH").Press("check"); Is(b.E.Message.Contains("comes from the base"), b.E.Message);
        b.Pick("first", "potassium").Press("check"); Is(b.E.Message.Contains("comes from the acid"), b.E.Message); b.Pick("second", "sulphate").Press("check"); Is(b.E.Message.Contains("no charge"), b.E.Message);
        b.Pick("ions", "2 : 1").Press("check"); Is(b.E.Message.Contains("Count the protons"), b.E.Message); b.Pick("ratio", "1 : 2").Press("check"); Is(b.E.Message.StartsWith("Right.") && b.E.Message.Contains("potassium sulphate"), b.E.Message);
    }

    static void AtpIonsOxidation()
    {
        int redox = 0;
        foreach (var (name, numbers, answer) in new[]
        {
            ("Mg + HCl", new[] { 0, 2, 1, 0 }, "The element of A and B"), ("MnO₂ + HCl", new[] { 4, 2, -1, 0 }, "The element of C and D"), ("MnO₄⁻ + Fe²⁺", new[] { 7, 2, 2, 3 }, "The element of C and D"),
            ("Cr₂O₇²⁻ + SO₂", new[] { 6, 3, 4, 6 }, "The element of C and D"), ("HCl + NaOH", new[] { -1, -1, -2, -2 }, "Nothing"), ("AgNO₃ + NaCl", new[] { 1, 1, 5, 5 }, "Nothing")
        })
        {
            var b = new Bench("oxidation-numbers"); b.Pick("reaction", name);
            for (int i = 0; i < 4; i++)
            {
                b.Pick("atom", "ABCD"[i].ToString()).Set("number", numbers[i] == 7 ? 6 : numbers[i] + 1).Press("check"); Is(b.E.Message.StartsWith("Not yet"), b.E.Message); string first = b.E.Message; b.Press("check"); Is(b.E.Message != first, "the second hint must say more");
                b.Set("number", numbers[i]).Press("check"); Is(b.E.Message.StartsWith("Right"), $"{name} {i}: {b.E.Message}");
            }
            b.Press("run").Wait(5); foreach (var wrong in new[] { "The element of A and B", "The element of C and D", "Nothing" }.Where(o => o != answer)) { b.Pick("oxidised", wrong).Press("tell"); Is(!b.E.Message.StartsWith("Right"), $"{name}: {wrong}"); }
            b.Pick("oxidised", answer).Press("tell").Wait(0.2); Is(b.E.Message.StartsWith("Right"), $"{name}: {b.E.Message}");
            var lines = b.E.Scene.Signs.Select(s => s.Text).ToList(); bool is_ = lines.Any(t => t.StartsWith("Oxidation: ")); Is(is_ == (answer != "Nothing"), name + ": half-reactions on the board"); if (is_) redox++;
        }
        Is(redox == 4, "four redox reactions");
        for (int seed = 1; seed <= 5; seed++) { var x = new Bench("oxidation-numbers", seed); Is(x.AnswerAll() == x.E.Total && x.E.Total == 10, $"{x.E.Got} of {x.E.Total}"); }
    }

    static void AtpIonsFlat()
    {
        var b = new Bench("cell-goes-flat"); var e = (CellGoesFlat)b.E; Close(e.Vcell, 1.10, 1e-9, "1 mol·dm⁻³ on both sides"); b.Press("run"); double v = 2, cu = 2; int seconds = 0;
        while (!e.Message.StartsWith("The cell is flat"))
        {
            b.Wait(0.5); Is(++seconds < 200, "the cell must go flat"); Is(e.Vcell <= v + 1e-9 && e.CuIons <= cu, "Vcell and the Cu²⁺ ions only decrease"); v = e.Vcell; cu = e.CuIons;
            Close(e.ZnIons + e.CuIons, 2, 1e-6, "one Zn²⁺ for each Cu²⁺"); Close((50 - e.ZnMass) / 65, (e.CuMass - 50) / 63.5, 1e-9, "one mole for one mole");
        }
        Is(seconds > 20 && seconds < 80, $"it takes {seconds / 2} s"); Is(b.Read("Voltmeter").StartsWith("0,0"), b.Read("Voltmeter")); Close(e.Emf, 0, 1e-3, "the Nernst emf at the end"); Close(e.ZnIons / e.CuIons / Math.Pow(10, 2 * 1.10 / 0.0592), 1, 0.01, "the equilibrium constant");
        Close(e.ZnMass, 50 - 0.315 * 65, 0.01, "zinc left"); Close(e.CuMass, 50 + 0.315 * 63.5, 0.01, "copper"); Is(b.E.Graph().Series.Count == 3, "three graphs");
        b.Press("recharge").Wait(1); Is(e.Vcell > e.Emf, "the supply must push harder than the cell"); b.Until(() => e.Message.StartsWith("The cell is charged")); Close(e.ZnMass, 50, 1e-9, "the zinc is back"); Close(e.CuIons, 1, 1e-9, "the ions are back");
        for (int seed = 1; seed <= 5; seed++) { var x = new Bench("cell-goes-flat", seed); Is(x.AnswerAll() == x.E.Total && x.E.Total == 12, $"{x.E.Got} of {x.E.Total}"); }
    }

    static void AtpIonsEmf()
    {
        var b = new Bench("cell-goes-flat"); var e = (CellGoesFlat)b.E;
        b.Pick("size", "Large"); Close(e.Vcell, 1.10, 1e-9, "large strips"); Is(e.Message.Contains("does not change"), e.Message);
        b.Pick("copper", "2"); Close(e.Vcell, 1.10 + 0.0296 * Math.Log10(2), 1e-9, "more reactant ions"); Is(e.Message.Contains("reactant"), e.Message); b.Pick("copper", "1").Pick("zinc", "2"); Close(e.Vcell, 1.10 - 0.0296 * Math.Log10(2), 1e-9, "more product ions"); Is(e.Message.Contains("product"), e.Message);
        foreach (var c in new[] { "0,5", "1", "2" }) foreach (var z in new[] { "0,5", "2" }) foreach (var s in new[] { "Small", "Large" })
                { var x = new Bench("cell-goes-flat"); x.Pick("copper", c).Pick("zinc", z).Pick("size", s).Press("run").Until(() => x.E.Message.StartsWith("The cell is flat")); Is(((CellGoesFlat)x.E).ZnMass > 5, "the zinc must not run out"); }
    }
}
