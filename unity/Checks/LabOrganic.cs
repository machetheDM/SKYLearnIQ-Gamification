using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Organic()
    {
        // ---- esters
        yield return ("esters: three careful esters have the right smells", () =>
        {
            var pairs = new[] { ("Methanol", "Butanoic acid", "Apples", "methyl butanoate"), ("Pentan-1-ol", "Ethanoic acid", "Ripe bananas", "pentyl ethanoate"), ("Octan-1-ol", "Ethanoic acid", "Oranges", "octyl ethanoate"), ("Ethanol", "Butanoic acid", "Pineapple", "ethyl butanoate") };
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("esters", seed);
                foreach (var (alcohol, acid, smell, name) in pairs)
                {
                    Ester(b, alcohol, acid, true, "Hot water bath", 25); Is(b.E.Message.Contains(name), b.E.Message);
                    b.Record(); Is(b.E.Table.Rows.Last()[4].Text == smell, name + " smells of " + b.E.Table.Rows.Last()[4].Text); b.Press("fresh");
                }
                Full(b);
            }
        });
        yield return ("esters: without the catalyst or without heat there is little ester", () =>
        {
            var b = new Bench("esters");
            Ester(b, "Ethanol", "Ethanoic acid", false, "Hot water bath", 25); b.Record(); Is(b.E.Table.Rows[0][4].Text == "Only the alcohol", b.E.Table.Rows[0][4].Text); b.Press("fresh");
            Ester(b, "Ethanol", "Ethanoic acid", true, "Not warmed", 25); b.Record(); Is(!b.E.Table.Rows[1][4].Text.StartsWith("Nail"), b.E.Table.Rows[1][4].Text);
        });
        yield return ("esters: a flame sets the alcohol alight and the tube is lost", () =>
        {
            var b = new Bench("esters").Press("mix").Press("drops").Wait(2).Pick("warm", "Burner flame");
            b.Until(() => b.E.Message.Contains("caught fire"), 20); Is(b.Read("Mixture") == "None", b.Read("Mixture"));
        });
        // ---- bromine
        yield return ("bromine: only the alkene reacts in the dark, and X is found", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("alkane-alkene-bromine", seed);
                string Test(string liquid, string add, string light, double wait)
                {
                    b.Pick("sample", liquid).Pick("reagent", add).Pick("light", light).Press("mix").Wait(wait); if (light == "Dark") b.Press("look").Wait(0.5);
                    b.Record().Press("next"); return b.E.Table.Rows.Last()[4].Text;
                }
                Is(Test("Hexane", "Bromine water", "Dark", 25) == "Orange-brown", "hexane reacted in the dark");
                Is(Test("Hexane", "Bromine water", "Bright light", 3) != "Colourless", "hexane reacted too fast"); Is(Test("Hexane", "Bromine water", "Bright light", 35) == "Colourless", "hexane did not react in bright light");
                Is(Test("Hex-1-ene", "Bromine water", "Dark", 3) == "Colourless" && Test("Hex-1-ene", "Bromine water", "Bright light", 3) == "Colourless", "hexene was slow");
                Is(Test("Hexane", "KMnO₄ with acid", "Bright light", 20) == "Purple", "hexane changed permanganate");
                Is(Test("Hex-1-ene", "KMnO₄ with acid", "Bright light", 6) == "Colourless" && Test("Hex-1-ene", "KMnO₄, neutral", "Bright light", 6) == "Brown solid", "hexene and permanganate");
                string x = Test("Liquid X", "Bromine water", "Dark", 4) == "Colourless" ? "An alkene" : "An alkane"; seen.Add(x);
                var q = b.Q("Unknown liquid"); Is(q.Options[q.Right] == x, $"X looks like {x}"); Close(b.Q("General formula").Answer(), x == "An alkene" ? 98 : 100, 0.01, "molar mass of X");
                Full(b);
            }
            Is(seen.Count == 2, "X is always the same");
        });
        // ---- boiling points
        yield return ("boiling points: steady readings agree with the data tables", () =>
        {
            var data = new Dictionary<string, double> { ["Pentane"] = 36.1, ["Hexane"] = 68.7, ["Heptane"] = 98.4, ["Octane"] = 125.7, ["Methanol"] = 64.7, ["Butan-1-ol"] = 117.7, ["Propanoic acid"] = 141.1, ["2,2-dimethylbutane"] = 49.7 };
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("boiling-points", seed);
                void Run(string set, string pick, string name)
                {
                    b.Pick("set", set).Pick(pick, name).Press("load").Set("heat", Math.Round(data[name] / 10) * 10 + 30).Until(() => b.E.Message.Contains("steady"), 60).Wait(1).Record();
                    var r = b.E.Table.Rows.Last(); Is(r[3].Text == "Steady", name + " is not steady"); Close(r[2].Number, data[name], 1, name); b.Press("empty");
                }
                foreach (var n in new[] { "Pentane", "Hexane", "Heptane", "Octane" }) Run("Chain length: alkanes", "pick1", n);
                Close(b.Q("Rate of change").Answer(), (b.E.Table.Rows[3][2].Number - b.E.Table.Rows[0][2].Number) / 3, 0.001, "rise for each carbon atom");
                var q = b.Q("Rate of change"); q.Type(((b.E.Table.Rows[3][2].Number - b.E.Table.Rows[0][2].Number) / 8).ToString(System.Globalization.CultureInfo.InvariantCulture)); Is(q.Codes[0] == "divided-by-n", q.Codes[0]);
                Run("Chain length: alcohols", "pick2", "Methanol"); Run("Functional groups", "pick3", "Butan-1-ol"); Run("Functional groups", "pick3", "Propanoic acid"); Run("Branched chains", "pick4", "2,2-dimethylbutane");
            }
            Full(Boiled());
        });
        yield return ("boiling points: a reading before it boils is not steady", () =>
        {
            var b = new Bench("boiling-points").Press("load").Set("heat", 80).Wait(1.5).Record(); Is(b.E.Table.Rows[0][3].Text == "Not steady", "an early reading passed"); Is(b.E.Graph() == null, "the graph shows it");
        });
        // ---- slime
        yield return ("slime: more borax flows less and bounces more, and 5 cm³ stretches furthest", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("slime", seed);
                foreach (double v in new double[] { 0, 2, 5, 10, 18 })
                {
                    b.Set("amount", v).Press("stir").Wait(3);
                    foreach (var t in new[] { "flow", "stretch", "bounce" }) b.Press(t).Until(() => b.E.Controls.First(c => c.Id == "fresh").Enabled(), 20);
                    b.Record().Press("fresh");
                }
                var r = b.E.Table.Rows; for (int i = 1; i < 5; i++) { Is(r[i][1].Number < r[i - 1][1].Number, "flow does not fall"); Is(r[i][3].Number >= r[i - 1][3].Number, "bounce does not rise"); }
                Is(r.OrderByDescending(x => x[2].Number).First()[0].Number == 5, "best stretch"); Close(b.Q("Reading results").Answer(), 5, 0.001, "best volume");
                Full(b);
            }
        });
        // ---- cracking
        yield return ("cracking: paraffin leaves bromine water alone, and the gas decolourises it", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("cracking", seed).Press("test").Wait(2).Record();
                b.Pick("flame", "Under the catalyst"); for (int i = 1; i <= 3; i++) { b.Until(() => b.E.Message.Contains("full"), 90); b.Press("next").Press("test").Wait(2).Record(); }
                b.Press("lift").Wait(2).Pick("flame", "Out").Wait(40);
                var seen = b.E.Table.Rows.Select(r => r[3].Text).ToList(); Is(seen[0] == "Stays orange-brown" && seen[1] != "Turns colourless" && seen[2] == "Turns colourless" && seen[3] == "Turns colourless", string.Join(", ", seen));
                Is(!b.E.Controls.First(c => c.Id == "again").Visible(), "the glass broke although the tube was lifted"); Full(b);
            }
        });
        yield return ("cracking: a cold catalyst makes no alkene, and suck-back breaks the glass", () =>
        {
            var b = new Bench("cracking").Pick("flame", "Under the wool").Wait(9); Is(Amount(b.Read("Gas in this tube")) < 5, "gas came off at " + b.Read("Catalyst"));
            b.Pick("flame", "Under the catalyst").Wait(15).Pick("flame", "Out").Until(() => b.E.Message.Contains("suck-back"), 40);
            b.Press("again").Wait(1); Is(b.E.Controls.First(c => c.Id == "flame").Enabled(), "new apparatus does not work");
        });
        // ---- molecules
        yield return ("molecules: names, formulae and condensed formulae are right", () =>
        {
            void M(Homologous s, int n, int place, bool branched, string name, string condensed, string formula)
            { var m = Molecule.Make(s, n, place, branched); Is(m.Name == name && m.Condensed == condensed && m.Formula == formula, $"{m.Name} {m.Condensed} {m.Formula} should be {name} {condensed} {formula}"); }
            M(Homologous.Alkane, 1, 1, false, "methane", "CH₄", "CH₄"); M(Homologous.Alkane, 4, 1, true, "2-methylpropane", "CH₃CH(CH₃)CH₃", "C₄H₁₀");
            M(Homologous.Alkene, 2, 1, false, "ethene", "CH₂=CH₂", "C₂H₄"); M(Homologous.Alkene, 4, 2, false, "but-2-ene", "CH₃CH=CHCH₃", "C₄H₈"); M(Homologous.Alkene, 5, 1, true, "3-methylbut-1-ene", "CH₃CH(CH₃)CH=CH₂", "C₅H₁₀");
            M(Homologous.Alkyne, 3, 1, false, "propyne", "CH₃C≡CH", "C₃H₄"); M(Homologous.Alkyne, 5, 2, false, "pent-2-yne", "CH₃CH₂C≡CCH₃", "C₅H₈");
            M(Homologous.Haloalkane, 2, 1, false, "chloroethane", "CH₃CH₂Cl", "C₂H₅Cl"); M(Homologous.Haloalkane, 4, 1, true, "1-chloro-2-methylpropane", "CH₃CH(CH₃)CH₂Cl", "C₄H₉Cl");
            M(Homologous.Alcohol, 1, 1, false, "methanol", "CH₃OH", "CH₄O"); M(Homologous.Alcohol, 6, 3, false, "hexan-3-ol", "CH₃CH₂CH₂CH(OH)CH₂CH₃", "C₆H₁₄O");
            M(Homologous.Aldehyde, 1, 1, false, "methanal", "HCHO", "CH₂O"); M(Homologous.Aldehyde, 3, 1, false, "propanal", "CH₃CH₂CHO", "C₃H₆O");
            M(Homologous.Ketone, 3, 2, false, "propanone", "CH₃COCH₃", "C₃H₆O"); M(Homologous.Ketone, 5, 3, false, "pentan-3-one", "CH₃CH₂COCH₂CH₃", "C₅H₁₀O"); M(Homologous.Ketone, 5, 2, true, "3-methylbutan-2-one", "CH₃CH(CH₃)COCH₃", "C₅H₁₀O");
            M(Homologous.CarboxylicAcid, 1, 1, false, "methanoic acid", "HCOOH", "CH₂O₂"); M(Homologous.CarboxylicAcid, 4, 1, true, "2-methylpropanoic acid", "CH₃CH(CH₃)COOH", "C₄H₈O₂");
            M(Homologous.Ester, 2, 1, false, "methyl methanoate", "HCOOCH₃", "C₂H₄O₂"); M(Homologous.Ester, 5, 2, false, "ethyl propanoate", "CH₃CH₂COOCH₂CH₃", "C₅H₁₀O₂"); M(Homologous.Ester, 5, 1, true, "methyl 2-methylpropanoate", "CH₃CH(CH₃)COOCH₃", "C₅H₁₀O₂");
        });
        yield return ("molecules: every molecule has the right bonds, angles and general formula", () =>
        {
            foreach (Homologous s in Enum.GetValues(typeof(Homologous)))
                for (int n = Molecule.Least(s); n <= 6; n++) for (int p = Molecule.FirstPlace(s); p <= Molecule.LastPlace(s, n); p++) foreach (bool side in new[] { false, true })
                {
                    if (side && (n < Molecule.LeastBranched(s) || p > Molecule.FirstPlace(s))) continue;
                    var m = Molecule.Make(s, n, p, side); string at = m.Name + ": ";
                    int h = s switch { Homologous.Alkane => 2 * n + 2, Homologous.Alcohol => 2 * n + 2, Homologous.Haloalkane => 2 * n + 1, Homologous.Alkyne => 2 * n - 2, _ => 2 * n };
                    Is(m.Count("C") == n && m.Count("H") == h, at + m.Formula); Is(m.Bonds.Count == m.Atoms.Count - 1, at + "bonds");
                    for (int i = 0; i < m.Atoms.Count; i++)
                    {
                        var mine = m.Bonds.Where(b => b.a == i || b.b == i).ToList(); int valence = m.Atoms[i].el switch { "C" => 4, "O" => 2, _ => 1 }; Is(mine.Sum(b => b.order) == valence, $"{at}{m.Atoms[i].el} has {mine.Sum(b => b.order)} bonds");
                        double angle = mine.Max(b => b.order) == 3 ? 180 : mine.Max(b => b.order) == 2 ? 120 : 109.47; var ends = mine.Select(b => b.a == i ? b.b : b.a).ToList();
                        for (int j = 0; j < ends.Count; j++) for (int k = 0; k < j; k++) Close(m.Angle(ends[j], i, ends[k]), angle, 0.5, at + "angle");
                        for (int j = 0; j < i; j++) Is((m.Atoms[i].at - m.Atoms[j].at).Length > (mine.Any(b => b.a == j || b.b == j) ? 0.9 : 1.5), at + $"atoms {j} and {i} are too close");
                    }
                }
        });
        yield return ("molecules: both isomers have the same molecular formula", () =>
        {
            var b = new Bench("molecule-builder"); var series = (LabChoice)b.E.Controls.First(c => c.Id == "series"); int pairs = 0;
            foreach (var s in series.Options) for (int n = 1; n <= 6; n++) foreach (var kind in new[] { "Chain isomer", "Positional isomer", "Functional isomer" })
            {
                b.Pick("isomer", "No isomer").Pick("series", s).Set("carbons", n).Pick("isomer", kind).Wait(0.1);
                var names = b.E.Scene.Signs.Where(x => x.Text.Contains("\n") && x.Colour != OrganicPage.GroupColour).Select(x => x.Text).ToList(); if (names.Count == 2) { pairs++; Is(names[0] != names[1], names[0]); Is(b.E.Message.Contains("Both molecules are " + b.Read("Molecular formula")), b.E.Message); }
                else Is(!b.E.Message.Contains("Both"), b.E.Message);
            }
            Is(pairs > 25, pairs + " pairs"); Full(b);
        });
        // ---- fuels
        yield return ("fuels: carbon monoxide builds up in a closed room, and fresh air clears it", () =>
        {
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("fuel-safety", seed);
                foreach (var stove in new[] { "Gas stove", "Paraffin stove" })
                {
                    b.Pick("place", stove).Set("air", 100).Press("light").Wait(30); Is(Amount(b.Read("CO")) < 35, stove + " with an open window: " + b.Read("CO"));
                    b.Set("air", 0).Wait(40); Is(Amount(b.Read("CO")) > 200, stove + " with a closed window: " + b.Read("CO")); b.Set("air", 100).Wait(20); Is(Amount(b.Read("CO")) < 35, "it did not clear: " + b.Read("CO"));
                }
                b.Pick("place", "Taxi in a garage").Set("air", 100).Press("light").Wait(30); Is(Amount(b.Read("CO")) > 100, "an open garage looks safe: " + b.Read("CO"));
                b.Set("air", 0).Wait(30); Is(Amount(b.Read("CO")) > 1000, "a closed garage: " + b.Read("CO"));
                Full(b);
            }
        });
        yield return ("fuels: the energy fits the fuel that burnt", () =>
        {
            foreach (var (place, best) in new[] { ("Gas stove", 46.4), ("Paraffin stove", 44.2) })
            { var b = new Bench("fuel-safety").Pick("place", place).Set("air", 100).Press("light").Wait(60); Close(Amount(b.Read("Energy")) * 1000 / Amount(b.Read("Fuel")), best, 0.8, place); }
        });
        yield return ("organic questions: every listed mistake is recognised", () =>
        {
            foreach (var id in new[] { "molecule-builder", "esters", "alkane-alkene-bromine", "boiling-points", "slime", "cracking", "fuel-safety" }) for (int seed = 1; seed <= 12; seed++)
            {
                int count = new Bench(id, seed).E.Questions.Count;
                for (int i = 0; i < count; i++)
                {
                    int slips = new Bench(id, seed).E.Questions[i].Slips.Count;
                    for (int k = 0; k < slips; k++)
                    {
                        var q = new Bench(id, seed).E.Questions[i]; var s = q.Slips[k];
                        if (q.IsNumber) { double v = s.Value(); if (v < 0) continue; q.Type(v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); } else { Is(q.Options.Distinct().Count() == q.Options.Length, $"{id}: two answers are the same in {q.Concept}"); q.Pick(s.Option); }
                        Is(q.Codes.Count == 1 && q.Codes[0] == s.Code && !q.Closed, $"{id} {seed}: {q.Concept} does not recognise {s.Code}");
                    }
                }
            }
        });
    }

    static void Full(Bench b) => Is(b.AnswerAll() == b.E.Total, $"{b.E.Id}: {b.E.Got} of {b.E.Total} marks");
    static double Amount(string reading) { var s = new string(reading.Where(c => char.IsDigit(c) || c == ',').ToArray()); return double.Parse(s.Replace(',', '.').TrimEnd('.'), System.Globalization.CultureInfo.InvariantCulture); }
    static void Ester(Bench b, string alcohol, string acid, bool catalyst, string warm, double wait)
    {
        b.Pick("alcohol", alcohol).Pick("acid", acid).Press("mix").Wait(0.2); if (catalyst) b.Press("drops").Wait(2);
        b.Pick("warm", warm); b.Wait(wait).Press("pour").Wait(3).Press("smell").Wait(0.5);
    }
    static Bench Boiled()
    {
        var b = new Bench("boiling-points", 9);
        for (int i = 0; i < 3; i++) b.Press("load").Set("heat", new[] { 70, 100, 130 }[i]).Until(() => b.E.Message.Contains("steady"), 60).Wait(1).Record().Press("empty");
        return b;
    }
}
