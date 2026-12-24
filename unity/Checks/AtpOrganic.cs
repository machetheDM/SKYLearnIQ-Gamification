using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static string AtpOrganicRight(Question q) => q.Options[q.Right];
    static LabChoice AtpOrganicChoice(Bench b, string id) => (LabChoice)b.E.Controls.First(c => c.Id == id);
    static int AtpOrganicOpen(Bench b) => int.Parse(b.Read("Open roads").Split(' ')[0]);

    public static IEnumerable<(string, Action)> AtpOrganic()
    {
        // ---- the road map
        // What a learner must know: the reagents and conditions of the examination guidelines, CAPS and the marking guidelines.
        var need = new (string[] reagents, string[] conditions, string words)[]
        {
            (new[] { "HBr" }, new[] { "No water present" }, "Addition: hydrohalogenation"), (new[] { "Br₂" }, new[] { "Room temperature, no light needed" }, "Addition: halogenation"),
            (new[] { "H₂O" }, new[] { "Excess water, a little strong acid as catalyst" }, "Addition: hydration"), (new[] { "H₂" }, new[] { "Pt, Pd or Ni as catalyst" }, "Addition: hydrogenation"),
            (new[] { "NaOH or KOH" }, new[] { "Concentrated, in ethanol, strong heat" }, "Elimination: dehydrohalogenation"), (new[] { "H₂SO₄ or H₃PO₄" }, new[] { "Concentrated, with heat" }, "Elimination: dehydration"),
            (new[] { "Nothing else" }, new[] { "High temperature and high pressure", "A catalyst, at a lower temperature and pressure" }, "Elimination: cracking"), (new[] { "NaOH or KOH", "H₂O" }, new[] { "Dilute, in water, mild heat" }, "Substitution: hydrolysis"),
            (new[] { "HBr" }, new[] { "High temperature" }, "Substitution"), (new[] { "Br₂" }, new[] { "Light or heat" }, "Substitution: halogenation"), (new[] { "Ethanoic acid" }, new[] { "Concentrated H₂SO₄ as catalyst, heat" }, "Esterification"), (new[] { "Excess O₂" }, new[] { "A flame or a spark" }, "Combustion")
        };
        yield return ("reaction-map: only the right reagent with the right condition opens a road", () =>
        {
            for (int seed = 1; seed <= 3; seed++) for (int n = 1; n <= 12; n++)
            {
                var b = new Bench("reaction-map", seed); b.Pick("road", n.ToString()); var a = AtpOrganicChoice(b, "reagent" + n); var c = AtpOrganicChoice(b, "condition" + n);
                foreach (string x in a.Options) foreach (string y in c.Options)
                {
                    var one = new Bench("reaction-map", seed); one.Pick("road", n.ToString()).Pick("reagent" + n, x).Pick("condition" + n, y).Press("go"); bool right = need[n - 1].reagents.Contains(x) && need[n - 1].conditions.Contains(y);
                    Is(AtpOrganicOpen(one) == (right ? 1 : 0), $"road {n} with {x} and {y}: {one.E.Message}"); if (right) { Is(one.E.Message.StartsWith(need[n - 1].words + "."), one.E.Message); }
                    one.Wait(7); Is(one.E.Message.Length > 20, one.E.Message);
                }
            }
        });
        yield return ("reaction-map: every equation is balanced, and shows the molecules that react", () =>
        {
            for (int n = 1; n <= 12; n++) foreach (string way in new[] { "Major product", "Minor product" }) foreach (string alcohol in n == 9 ? new[] { "Butan-1-ol (primary)", "Butan-2-ol (secondary)", "2-methylpropan-2-ol (tertiary)" } : new[] { "" }) foreach (string x in need[n - 1].reagents)
            {
                var b = new Bench("reaction-map"); b.Pick("road", n.ToString()); if (n == 9) b.Pick("alcohol", alcohol);
                b.Pick("reagent" + n, x).Pick("condition" + n, alcohol.Contains("tertiary") ? "Room temperature" : need[n - 1].conditions[0]).Press("go"); Is(AtpOrganicOpen(b) == 1, b.E.Message);
                if (way == "Minor product") { if (!AtpOrganicChoice(b, "course").Visible()) continue; b.Pick("course", way); }
                b.Wait(0.1); string eq = b.E.Scene.Signs.Select(s => s.Text).Single(t => t.Contains(" → ") && t.Contains("H") && (t.Contains("+ H") || t.Contains("+ Na") || t.Contains("+ C") || t.Contains(" + "))).Replace(" + energy", "");
                OrganicBalanced(eq); b.Wait(7);
                // The number of atoms that are drawn is the number of atoms in the equation.
                int atoms = OrganicCount(string.Concat(Regex.Replace(eq.Split('→')[0], @"(?<=^|\+ )(\d)(\S+)", m => string.Concat(Enumerable.Repeat(m.Groups[2].Value, int.Parse(m.Groups[1].Value)))).Split('+'))).Values.Sum();
                int balls = b.E.Scene.Shapes.Count(s => s.Visible && s.Points.Length == 14 * 8 * 3 && Math.Abs(s.Scale.X - s.Scale.Y) < 1e-9 && s.Scale.X < 0.5); Is(balls == atoms, $"road {n}: {eq} has {atoms} atoms, and {balls} are drawn");
            }
        });
        yield return ("reaction-map: a primary alcohol needs a high temperature, and a tertiary alcohol doesn't", () =>
        {
            foreach (var (alcohol, right, wrong) in new[] { ("Butan-1-ol (primary)", "High temperature", "Room temperature"), ("Butan-2-ol (secondary)", "High temperature", "Room temperature"), ("2-methylpropan-2-ol (tertiary)", "Room temperature", "High temperature") })
                foreach (string t in new[] { wrong, right }) { var b = new Bench("reaction-map").Pick("road", "9").Pick("alcohol", alcohol).Pick("reagent9", "HBr").Pick("condition9", t).Press("go"); Is(AtpOrganicOpen(b) == (t == right ? 1 : 0), alcohol + " at " + t); }
        });
        yield return ("reaction-map: the base goes along the other road when its conditions are swapped", () =>
        {
            var b = new Bench("reaction-map").Pick("road", "5").Pick("reagent5", "NaOH or KOH").Pick("condition5", "Dilute, in water, mild heat").Press("go").Wait(7); Is(AtpOrganicOpen(b) == 0 && b.E.Scene.Signs.Any(s => s.Text == "This is road 8, not road 5"), b.E.Message);
            b.Press("back").Pick("condition5", "Concentrated, in ethanol, strong heat").Press("go"); Is(AtpOrganicOpen(b) == 1, b.E.Message);
            b = new Bench("reaction-map").Pick("road", "8").Pick("reagent8", "NaOH or KOH").Pick("condition8", "Concentrated, in ethanol, strong heat").Press("go").Wait(7); Is(b.E.Scene.Signs.Any(s => s.Text == "This is road 5, not road 8"), b.E.Message);
        });
        yield return ("reaction-map: the taxi points along its road, with its roof to the viewer", () =>
        {
            for (int a = 0; a < 360; a += 15)
            {
                var d = new V3(Math.Cos(a * Math.PI / 180), Math.Sin(a * Math.PI / 180), 0); var turn = AtpOrganicHeading(d); var front = new V3(1, 0, 0).Turned(turn); var roof = new V3(0, 1, 0).Turned(turn);
                Is((front - d).Length < 0.01 && (roof - new V3(0, 0, -1)).Length < 0.01, $"{a}°: {front.X} {front.Y} {front.Z}");
            }
        });
        yield return ("reaction-map: all 12 roads and all questions", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("reaction-map", seed); for (int n = 1; n <= 12; n++) b.Pick("road", n.ToString()).Pick("reagent" + n, need[n - 1].reagents[0]).Pick("condition" + n, need[n - 1].conditions[0]).Press("go").Wait(6.2);
                Is(b.Read("Open roads") == "12 of 12" && b.E.Message.Contains("Go to the questions"), b.E.Message);
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, q.Concept); b.AnswerAll(); Is(b.E.Percent == 100, "all right");
            }
        });
        // ---- naming
        // Names that are certain, each with a drawing of the molecule in some direction.
        var certain = new[]
        {
            ("CC(C)CC", "2-methylbutane"), ("CCC(C)C", "2-methylbutane"), ("CC(C)(_C)C", "2,2-dimethylpropane"), ("CC(CC)CC", "3-methylpentane"), ("CC(CC)CCC", "3-methylhexane"), ("CC(CC)CC(C)C", "2,4-dimethylhexane"), ("CC(CC)C(_C)C", "2,3-dimethylpentane"),
            ("CC(C)CC(C)(_C)C", "2,2,4-trimethylpentane"), ("CCC(C)(_C)C(C)C", "2,3,3-trimethylpentane"), ("CC(C)(_C)C(C)CC", "2,2,3-trimethylpentane"), ("CC(C)C(_C)C(C)C", "2,3,4-trimethylpentane"), ("CCC(CC)CCC", "3-ethylhexane"), ("CCC(CC)CC", "3-ethylpentane"), ("CCC(CC)C(_C)C", "3-ethyl-2-methylpentane"), ("CCC(C)(_CC)CC", "3-ethyl-3-methylpentane"),
            ("CC=C", "propene"), ("CCC=C", "but-1-ene"), ("CC=CC", "but-2-ene"), ("CC(C)=C", "2-methylpropene"), ("CC(C)C=CC", "4-methylpent-2-ene"), ("CC(C)=CC", "2-methylbut-2-ene"), ("CCC(C)C=C", "3-methylpent-1-ene"), ("C#C", "ethyne"), ("CCC#C", "but-1-yne"), ("CC(C)CC#C", "4-methylpent-1-yne"), ("CC(C)(_C)C#C", "3,3-dimethylbut-1-yne"), ("CC(C)C#CC", "4-methylpent-2-yne"),
            ("CCC(Br)C", "2-bromobutane"), ("CC(C)CC(Cl)C", "2-chloro-4-methylpentane"), ("CC(C)C(_Br)C", "2-bromo-3-methylbutane"), ("CCC(Br)CC(C)C", "4-bromo-2-methylhexane"), ("CCC(Cl)CCC(C)C", "5-chloro-2-methylheptane"), ("CC(C)(_Br)C", "2-bromo-2-methylpropane"), ("CCC(Cl)C(_Br)C", "2-bromo-3-chloropentane"), ("CC(Cl)C(_Br)CC", "3-bromo-2-chloropentane"), ("CC(Cl)CC(Br)C", "2-bromo-4-chloropentane"), ("CC(Br)(_Br)C(Cl)C", "2,2-dibromo-3-chlorobutane"), ("CC(C)CC(Cl)(_Cl)C", "2,2-dichloro-4-methylpentane"), ("CCC(C)C(_Cl)CC", "3-chloro-4-methylhexane"), ("CCC(Br)C(_C)(C)C", "3-bromo-2,2-dimethylpentane"),
            ("CO", "methanol"), ("CCO", "ethanol"), ("CC(O)C", "propan-2-ol"), ("CC(C)C(_O)C", "3-methylbutan-2-ol"), ("CCC(O)(_C)C", "2-methylbutan-2-ol"), ("CCC(C)CO", "2-methylbutan-1-ol"), ("CC(C)CC(O)C", "4-methylpentan-2-ol"),
            ("C=O", "methanal"), ("CC(=O)", "ethanal"), ("CC(C)CC(=O)", "3-methylbutanal"), ("CCC(C)C(=O)", "2-methylbutanal"), ("CC(=O)C", "propan-2-one"), ("CCC(=O)C", "butan-2-one"), ("CC(C)CC(=O)C", "4-methylpentan-2-one"), ("CCC(=O)C(C)C", "2-methylpentan-3-one"), ("CCC(C)C(=O)C", "3-methylpentan-2-one"),
            ("C(=O)O", "methanoic acid"), ("CC(C)C(=O)O", "2-methylpropanoic acid"), ("CC(C)CC(=O)O", "3-methylbutanoic acid"), ("CC(=O)OC", "methyl ethanoate"), ("C(=O)OCC", "ethyl methanoate"), ("CCCC(=O)OCC", "ethyl butanoate"), ("CCC(=O)OCCC", "propyl propanoate")
        };
        yield return ("name-the-molecule: the naming code gives names that are certain", () => { foreach (var (code, name) in certain) { string got = new AtpOrganicNamer(new OrganicStructure(code)).Name; Is(got == name, $"{code} is {name}, not {got}"); } });
        yield return ("name-the-molecule: the naming code agrees with a second way of naming, for many molecules", () =>
        {
            var random = new Random(5); int n = 0; var codes = NameTheMolecule.Pools.SelectMany(p => p).Concat(OrganicNames.All.Select(k => OrganicNames.Get(k).Code)).ToList(); string[] side = { "C", "C", "C", "CC", "Br", "Cl" }, end = { "", "", "O", "(=O)", "(=O)O", "(=O)C", "=C", "#C", "=CC" };
            while (codes.Count < 700)
            {
                int row = 3 + random.Next(4), sides = random.Next(4); string e = end[random.Next(end.Length)]; string code = "C"; bool halogen = e == "";
                for (int i = 1; i < row; i++) { int free = i == row - 1 ? e == "#C" ? 0 : e == "" || e == "(=O)C" ? 0 : e == "(=O)O" || e == "(=O)" ? 0 : 1 : 2; string s = ""; for (int k = 0; k < free && sides > 0; k++) if (random.Next(3) == 0) { sides--; string x; do x = side[random.Next(side.Length)]; while (!halogen && (x == "Br" || x == "Cl")); s += k == 0 && s == "" ? $"({x})" : $"(_{x})"; } code += "C" + s; }
                codes.Add(code + e);
            }
            foreach (string code in codes.Distinct())
            {
                OrganicStructure m; string second; try { m = new OrganicStructure(code); second = OrganicName(m); } catch (Exception) { continue; }        // side chains that are not straight
                if (m.Count("C") > 8) continue; var namer = new AtpOrganicNamer(m); n++; Is(namer.Name == second, $"{code}: {namer.Name} or {second}?");
                var c = OrganicCount(AtpOrganicNamer.Condensed(m)); foreach (string el in new[] { "C", "H", "O", "Br", "Cl" }) Is(c.GetValueOrDefault(el) == m.Count(el), $"{code}: {AtpOrganicNamer.Condensed(m)}");
            }
            Is(n > 200, n + " molecules");
        });
        yield return ("name-the-molecule: every molecule in every pool can be named, and each wrong step gets a hint", () =>
        {
            Is(NameTheMolecule.Pools.SelectMany(p => p).All(c => new OrganicStructure(c).Count("C") <= 8), "up to 8 C atoms"); foreach (string c in NameTheMolecule.Pools.SelectMany(p => p)) AtpOrganicApart(new OrganicStructure(c)); var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("name-the-molecule", seed); var step = (LabChoice)b.E.Controls.First(c => c.Id.StartsWith("step-")); var series = new HashSet<string>(); int rows = 0;
                for (int i = 1; i <= 12; i++)
                {
                    if (i > 1) b.Pick("molecule", i.ToString()); int wrong = 0;
                    for (int guard = 0; step.Visible(); guard++)
                    {
                        Is(guard < 7, "too many steps"); string id = step.Id; var options = step.Options; Is(options.Distinct().Count() == options.Length && options.Length >= 2, string.Join(" | ", options)); bool on = false;
                        // Try the options one by one. Every wrong one must give a hint that isn't the answer.
                        for (int k = 0; k < options.Length && !on; k++) { step.Set(k); b.Wait(0.04); b.Press("check"); on = !b.E.Message.StartsWith("Not yet."); if (!on) { wrong++; Is(b.E.Message.Length > 25, b.E.Message); Is(b.Read("Wrong steps") == wrong.ToString(), "wrong steps"); } else if (id == "step-series") series.Add(options[k]); else if (id == "step-kind") kinds.Add(options[k]); }
                        Is(on, id + " has no right option");
                        // The C atom of –CHO and –COOH is always C1.
                        if (id == "step-number" && (i == 7 || i == 9)) { Is(b.E.Message.Contains("on C1."), b.E.Message); }
                    }
                    b.Wait(0.1).Record(); rows++; var row = b.E.Table.Rows.Last(); string code = NameTheMolecule.Pools[i - 1].First(c => new AtpOrganicNamer(new OrganicStructure(c)).Name == row[1].Text); string sure = certain.Where(c => c.Item1 == code).Select(c => c.Item2).DefaultIfEmpty("").First(); Is((sure != "" ? sure : OrganicName(new OrganicStructure(code))) == row[1].Text && row[2].Text == new OrganicStructure(code).Formula, row[1].Text); seen.Add(code);
                    Is(b.E.Scene.Signs.Any(s => s.Text == row[1].Text), "the name stands on the card"); int before = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == before, "each molecule once");
                }
                Is(series.Count == 9, "all nine series: " + string.Join(", ", series)); b.AnswerAll(); Is(b.E.Percent == 100, "all right"); Is(b.E.Table.Rows.Count == 12, "all named");
            }
            Is(seen.Count == NameTheMolecule.Pools.Sum(p => p.Length), "every molecule was tried: " + seen.Count); Is(kinds.Count == 3, "primary, secondary and tertiary");
        });
        yield return ("name-the-molecule: the answers to the questions are right", () =>
        {
            var formula = new Dictionary<string, string> { ["CH₃CH₂CHBrCH₂CH(CH₃)CH₃"] = "CCC(Br)CC(C)C", ["CH₃CH(CH₃)CH₂CHClCH₃"] = "CC(C)CC(Cl)C", ["CH₃CH₂CHClCH(CH₃)CH₂CH₃"] = "CCC(Cl)C(_C)CC", ["CH₃CH₂CH₂COCH₃"] = "CCCC(=O)C", ["CH₃CH(CH₃)C≡CCH₃"] = "CC(C)C#CC", ["CH₃CH₂CH(CH₃)CH₂CHO"] = "CCC(C)CC(=O)" };
            var named = new Dictionary<string, string> { ["2-ethylbutane"] = "CC(CC)CC", ["2-ethylpentane"] = "CC(CC)CCC", ["2-ethylpropane"] = "CC(CC)C", ["2,3-dimethylpentane"] = "CC(C)C(_C)CC", ["ethyl propanoate"] = "CCC(=O)OCC", ["2-chloro-3-methylbutane"] = "CC(Cl)C(_C)C" }; var tried = new HashSet<string>();
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("name-the-molecule", seed);
                foreach (string concept in new[] { "Name a haloalkane", "Name from the functional group" }) { var q = b.Q(concept); string f = q.Ask.Substring(q.Ask.IndexOf("of ") + 3).TrimEnd('.'); var m = new OrganicStructure(formula[f]); Is(AtpOrganicNamer.Condensed(m) == f, f + " " + AtpOrganicNamer.Condensed(m)); Is(OrganicName(m) == AtpOrganicRight(q), f); tried.Add(f); }
                var e = b.Q("Find the mistake in a name"); string bad = Regex.Match(e.Ask, @"molecule (\S+)\. Draw").Groups[1].Value; Is(OrganicName(new OrganicStructure(named[bad])) == AtpOrganicRight(e), bad); tried.Add(bad);
                var a = b.Q("Molecular formula from a name"); string n = a.Ask.Substring(a.Ask.IndexOf("of ", 25) + 3).TrimEnd('.'); Is(new OrganicStructure(named[n]).Formula == AtpOrganicRight(a), n); tried.Add(n);
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, q.Concept);
            }
            Is(tried.Count == 12, "every question was tried: " + tried.Count);
        });
        // ---- aldehydes and ketones
        yield return ("exam-organic-carbonyl: the answers follow from the table in the scene", () =>
        {
            var ketones = new HashSet<string>(); var places = new HashSet<int>();
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-organic-carbonyl", seed); var signs = b.E.Scene.Signs; Question No(string n) => b.E.Questions.First(q => q.Number == n);
                // Read the table as a learner does, and work the answers out again.
                var rows = new[] { "A", "B", "C", "D" }.Select(letter => { var first = signs.First(s => s.Text == letter); var line = signs.Where(s => Math.Abs(s.At.Y - first.At.Y) < 0.01 && s != first).OrderBy(s => s.At.X).Select(s => s.Text).ToArray(); return (letter, formula: line[0], m: double.Parse(line[1]), boils: double.Parse(line[2])); }).ToArray();
                Is(rows.Max(r => r.m) - rows.Min(r => r.m) <= 2, "about the same molar mass"); foreach (var r in rows) { var n = OrganicCount(r.formula); Close(12 * n["C"] + n["H"] + 16 * n.GetValueOrDefault("O"), r.m, 0.01, r.formula); }
                var ald = rows.Single(r => r.formula.EndsWith("CHO")); var ket = rows.Single(r => r.formula.Contains("CO") && !r.formula.EndsWith("O") && !r.formula.Contains("OH")); var ol = rows.Single(r => r.formula.EndsWith("OH")); var an = rows.Single(r => !r.formula.Contains("O"));
                Is(an.boils < ald.boils && an.boils < ket.boils && ald.boils < ol.boils && ket.boils < ol.boils, "the C=O compounds are in the middle"); Is(No("1.2").Ask.Contains("compound " + ald.letter) && AtpOrganicRight(No("1.2")) == "Formyl group", "1.2");
                Is(AtpOrganicRight(No("1.3")) == ket.letter, "1.3"); places.Add(ket.letter[0]); int c = OrganicCount(ket.formula)["C"]; string name = Molecule.Stem[c] + "an-2-one"; Is(AtpOrganicRight(No("1.4")) == name, name); ketones.Add(name); Is(OrganicName(new OrganicStructure("CC(=O)" + new string('C', c - 2))) == name, name);
                string pair = string.CompareOrdinal(ald.letter, ket.letter) < 0 ? $"{ald.letter} and {ket.letter}:" : $"{ket.letter} and {ald.letter}:"; string iso = AtpOrganicRight(No("1.5")); Is(iso.StartsWith(pair) && iso.EndsWith("different functional groups"), iso); var x = OrganicCount(ald.formula); var y = OrganicCount(ket.formula); Is(x["C"] == y["C"] && x["H"] == y["H"] && x["O"] == y["O"], "isomers");
                Is(No("1.7").Ask.Contains($"{ket.letter} ({ket.boils} °C) is higher than the boiling point of {an.letter} ({an.boils} °C)") && No("1.8").Ask.Contains($"{ket.letter} ({ket.boils} °C) is lower than the boiling point of {ol.letter} ({ol.boils} °C)"), "1.7 and 1.8"); Is(AtpOrganicRight(No("1.10")).StartsWith(ket.letter + ":"), "1.10");
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, q.Number);
                // The flasks keep their secret until the question is closed. Then the dots have the ratio of the vapour pressures.
                b.Pick("look", "Closed flasks").Wait(0.1); Is(signs.Count(s => s.Text == "Vapour pressure: ?") == 2 && b.E.Scene.Dots.Count == 0, "still secret"); b.AnswerAll(); b.Wait(0.1); Is(b.E.Percent == 100, "all right");
                var p = signs.Where(s => s.Text.StartsWith("Vapour pressure")).OrderBy(s => s.At.X).Select(s => double.Parse(Regex.Match(s.Text, @"[\d,]+").Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int left = b.E.Scene.Dots.Count(d => d.At.X < 0), right = b.E.Scene.Dots.Count(d => d.At.X > 0); Is(p[0] > 8 * p[1] && left == 60, "the ketone has the higher vapour pressure"); Close(right, 60 * p[1] / p[0], 0.51, "dots");
            }
            Is(ketones.Count == 3 && places.Count == 4, "every set and every letter");
        });
        yield return ("exam-organic-carbonyl: only the alcohol has hydrogen bonds, and only the alkane has nothing but London forces", () =>
        {
            foreach (var (code, colour) in new[] { ("CCCC(=O)", OrganicPair.Dipole), ("CC(=O)CC", OrganicPair.Dipole), ("CCCCO", OrganicPair.Hydrogen), ("CCCCCC(=O)", OrganicPair.Dipole), ("CC(=O)CCCC", OrganicPair.Dipole) }) { var pair = new OrganicPair(new Scene(), 0.6, 30).Groups(new OrganicStructure(code)); Is(pair.Lines.Count > 0 && pair.Lines.All(l => l.colour == colour), code); }
            Is(new OrganicPair(new Scene(), 0.6, 30).Chains(new OrganicStructure("CCCCCCC")).Lines.Count is int n && n > 5 && n <= 30, "lines of heptane");
        });
    }
    /// <summary>No two atoms of a structural formula may lie on top of each other.</summary>
    static void AtpOrganicApart(OrganicStructure m)
    { for (int i = 0; i < m.Atoms.Count; i++) for (int j = 0; j < i; j++) Is(Math.Abs(m.Atoms[i].X - m.Atoms[j].X) > 0.9 || Math.Abs(m.Atoms[i].Y - m.Atoms[j].Y) > 0.9, $"{m.Code}: two atoms are in the same place on the page"); }
    static V3 AtpOrganicHeading(V3 d) => (V3)typeof(Experiment).Assembly.GetType("Quest.Lab.AtpOrganicRoads").GetMethod("Heading").Invoke(null, new object[] { d });
}
