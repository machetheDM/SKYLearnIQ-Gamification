using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    // ---- works out an IUPAC name from the atoms and bonds alone, as a second opinion on every name that is shown
    static readonly string[] organicMany = { "", "", "di", "tri", "tetra" };

    static string OrganicName(OrganicStructure m)
    {
        string El(int i) => m.Atoms[i].El; var carbons = Enumerable.Range(0, m.Atoms.Count).Where(i => El(i) == "C").ToList();
        int[] Near(int i, string el, int order = 0) => m.Next(i).Where(n => El(n.atom) == el && (order == 0 || n.order == order)).Select(n => n.atom).ToArray();
        // An ester is two parts, joined at an oxygen atom.
        foreach (int c in carbons) foreach (int o in Near(c, "O", 1)) if (Near(c, "O", 2).Length == 1 && Near(o, "C").Length == 2)
        {
            int next = Near(o, "C").First(k => k != c), n = 0, from = o; for (int at = next; at >= 0;) { n++; var on = Near(at, "C").Where(k => k != from).ToArray(); Is(on.Length <= 1, "the alcohol part is straight"); from = at; at = on.Length == 0 ? -1 : on[0]; }
            return Molecule.Stem[n] + "yl " + Chain(carbons.Where(k => Reach(m, c, k, o)).ToList(), k => k == c, "oate", true);
        }
        int[] with(Func<int, bool> f) => carbons.Where(f).ToArray();
        var acid = with(c => Near(c, "O", 2).Length == 1 && Near(c, "O", 1).Length == 1); if (acid.Length > 0) return Chain(carbons, acid.Contains, "oic acid", true);
        var aldehyde = with(c => Near(c, "O", 2).Length == 1 && m.Hydrogens(c) > 0); if (aldehyde.Length > 0) return Chain(carbons, aldehyde.Contains, "al", true);
        var ketone = with(c => Near(c, "O", 2).Length == 1); if (ketone.Length > 0) return Chain(carbons, ketone.Contains, "one", false);
        var alcohol = with(c => Near(c, "O", 1).Length == 1); return Chain(carbons, alcohol.Contains, alcohol.Length > 0 ? "ol" : "", false);

        string Chain(List<int> some, Func<int, bool> main, string end, bool ends)
        {
            var paths = new List<List<int>>();
            void Walk(List<int> p) { paths.Add(p.ToList()); foreach (int n in Near(p[p.Count - 1], "C")) if (some.Contains(n) && !p.Contains(n)) { p.Add(n); Walk(p); p.RemoveAt(p.Count - 1); } }
            foreach (int c in some) Walk(new List<int> { c });
            var multiple = m.Bonds.Where(b => b.order > 1 && El(b.a) == "C" && El(b.b) == "C").ToArray();
            var good = paths.Where(p => some.Where(main).All(p.Contains) && multiple.All(b => p.Contains(b.a) && p.Contains(b.b))).ToList(); int longest = good.Max(p => p.Count);
            var best = good.Where(p => p.Count == longest).Select(p =>
            {
                var side = new List<(string name, int at)>();
                for (int i = 0; i < p.Count; i++) foreach (var (n, _) in m.Next(p[i]))
                {
                    if (El(n) == "Br") side.Add(("bromo", i + 1)); if (El(n) == "Cl") side.Add(("chloro", i + 1));
                    if (El(n) == "C" && !p.Contains(n) && some.Contains(n)) { Is(Near(n, "C").Length <= 2, "side chains are straight"); side.Add((Molecule.Stem[Near(n, "C").Length] + "yl", i + 1)); }
                }
                int group = p.FindIndex(c => main(c)) + 1, bond = multiple.Length == 0 ? 0 : p.FindIndex(c => c == multiple[0].a || c == multiple[0].b) + 1;
                string key = $"{9 - side.Count}{group}{bond}" + string.Concat(side.Select(s => s.at).OrderBy(x => x)) + "|" + string.Concat(side.OrderBy(s => s.name, StringComparer.Ordinal).Select(s => s.at)); return (side, group, bond, key);
            }).OrderBy(x => x.key, StringComparer.Ordinal).First();
            string before = string.Join("-", best.side.GroupBy(s => s.name).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => string.Join(",", g.Select(s => s.at).OrderBy(x => x)) + "-" + organicMany[g.Count()] + g.Key));
            string stem = Molecule.Stem.Concat(new[] { "non" }).ElementAt(longest), an = best.bond == 0 ? "an" : multiple[0].order == 2 ? "en" : "yn";
            if (best.bond > 0) return before + (longest > 3 ? $"{stem}-{best.bond}-{an}e" : stem + an + "e");
            return before + (end == "" ? stem + "ane" : ends || longest < 3 ? stem + "an" + end : $"{stem}an-{best.group}-{end}");
        }
    }
    static bool Reach(OrganicStructure m, int from, int to, int not) { var seen = new HashSet<int> { from, not }; var next = new Queue<int>(new[] { from }); while (next.Count > 0) { int i = next.Dequeue(); if (i == to) return true; foreach (var (n, _) in m.Next(i)) if (seen.Add(n)) next.Enqueue(n); } return false; }

    /// <summary>Counts the atoms in a condensed formula such as CH₃C(CH₃)₂CH₂OH.</summary>
    static Dictionary<string, int> OrganicCount(string condensed)
    {
        string s = string.Concat(condensed.Select(c => c >= '₀' && c <= '₉' ? (char)(c - '₀' + '0') : c)); int i = 0;
        Dictionary<string, int> Part()
        {
            var n = new Dictionary<string, int>(); void Add(string el, int k) => n[el] = n.GetValueOrDefault(el) + k;
            int Number() { var d = Regex.Match(s.Substring(i), @"^\d+").Value; i += d.Length; return d == "" ? 1 : int.Parse(d); }
            while (i < s.Length && s[i] != ')')
            {
                if (s[i] == '(') { i++; var inner = Part(); i++; int k = Number(); foreach (var x in inner) Add(x.Key, x.Value * k); continue; }
                if (!char.IsLetter(s[i])) { i++; continue; }
                string el = Regex.Match(s.Substring(i), "^(Br|Cl|Na|[A-Z])").Value; i += el.Length; Add(el, Number());
            }
            return n;
        }
        return Part();
    }

    public static IEnumerable<(string, Action)> ExamOrganic()
    {
        yield return ("exam-organic: every IUPAC name follows from its structure", () => { foreach (string name in OrganicNames.All) { string worked = OrganicName(OrganicNames.Get(name)); Is(worked == name, $"{name} should be called {worked}"); } });
        yield return ("exam-organic: every condensed formula has the atoms of its structure, and the model looks right", () =>
        {
            foreach (string name in OrganicNames.All)
            {
                var m = OrganicNames.Get(name); var count = OrganicCount(m.Condensed);
                foreach (string el in new[] { "C", "H", "O", "Cl", "Br" }) Is(count.GetValueOrDefault(el) == m.Count(el), $"{name}: {m.Condensed} has {count.GetValueOrDefault(el)} {el} and the structure has {m.Count(el)}");
                for (int i = 0; i < m.Atoms.Count; i++)
                {
                    int bonds = m.Next(i).Sum(n => n.order); Is(bonds == (m.Atoms[i].El == "C" ? 4 : m.Atoms[i].El == "O" ? 2 : 1), $"{name}: an atom {m.Atoms[i].El} has {bonds} bonds");
                    for (int j = 0; j < i; j++)
                    {
                        Is(Math.Abs(m.Atoms[i].X - m.Atoms[j].X) + Math.Abs(m.Atoms[i].Y - m.Atoms[j].Y) > 0.9, $"{name}: two letters overlap on the page");
                        if (!m.Next(i).Any(n => n.atom == j)) Is((m.Atoms[i].At - m.Atoms[j].At).Length > 1.5, $"{name}: atoms {m.Atoms[i].El} and {m.Atoms[j].El} are {(m.Atoms[i].At - m.Atoms[j].At).Length} Å apart");
                    }
                }
            }
        });
        yield return ("exam-organic-table: each answer follows from the molecules", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-organic-table", seed);
                var words = string.Join(" ", ((ExamProblem)b.E).Problem); var six = Regex.Matches(words, @"([A-F]): ([^\s;]+)").Select(x => x.Groups[2].Value).ToArray(); Is(six.Length == 6, words);
                var made = six.Select(f => OrganicNames.Get(OrganicNames.All.First(n => OrganicNames.Condensed(n) == f))).ToArray();
                bool Unsaturated(OrganicStructure s) => s.Bonds.Any(x => x.order > 1 && s.Atoms[x.a].El == "C" && s.Atoms[x.b].El == "C") && s.Count("O") == 0;
                Is(made.Count(Unsaturated) == 1 && Unsaturated(made[b.Q("Find the unsaturated hydrocarbon").Right]), "the unsaturated hydrocarbon");
                var same = Enumerable.Range(0, 6).Where(i => made.Count(x => x.Formula == made[i].Formula) > 1).ToArray(); Is(same.SequenceEqual(b.Q("Functional isomers").Rights), $"seed {seed}: compounds with the same molecular formula: {string.Join(" ", same)}");
                foreach (var (concept, i) in new[] { ("Name a haloalkane", 0), ("Name an alkyne", 1), ("Name an ester", 5) }) { var q = b.Q(concept); Is(q.Options[q.Right] == OrganicName(made[i]) && q.Options.Distinct().Count() == q.Options.Length, q.Options[q.Right]); }
                var alcohol = made[4]; int o = alcohol.Atoms.FindIndex(a => a.El == "O"), holder = alcohol.Next(o).First(n => alcohol.Atoms[n.atom].El == "C").atom, others = alcohol.Next(holder).Count(n => alcohol.Atoms[n.atom].El == "C");
                Is(b.Q("Kind of alcohol").Right == others - 1 || others == 0, "primary, secondary or tertiary");
                var moved = b.Q("Positional isomer"); var isomer = OrganicNames.Get(moved.Options[moved.Right]); Is(isomer.Formula == alcohol.Formula && isomer.Name != alcohol.Name && isomer.Longest().Count == alcohol.Longest().Count, isomer.Name);
                bool Hidden() { b.Wait(0.05); return b.E.Scene.Signs.Any(s => s.Text.EndsWith("IUPAC name: ?")); }
                foreach (string letter in new[] { "A", "B", "C", "D", "E", "F" }) { b.Pick("compound", letter); Is(Hidden(), letter + " has a name too early"); } b.AnswerAll(); Is(b.E.Percent == 100, "all right"); foreach (string letter in new[] { "A", "B", "C", "D", "E", "F" }) { b.Pick("compound", letter); Is(!Hidden(), letter + " has no name"); }
            }
        });
        yield return ("exam-organic-flow: the reactions keep every atom, and each answer follows from them", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-flow", seed); string words = string.Join(" ", ((ExamProblem)b.E).Problem);
                var alkane = OrganicNames.Get(Regex.Match(words, @"Compound A is (\w+)").Groups[1].Value); int n = alkane.Count("C"); string X = words.Contains("bromine") ? "Br" : "Cl";
                var acid = OrganicNames.Get(Regex.Match(words, @"\w+ acid").Value); string Right(string concept) { var q = b.Q(concept); return q.Options[q.Right]; }
                var B = OrganicNames.Get(Right("Name the haloalkane")); Is(B.Count("C") == n && B.Count(X) == 1 && B.Hydrogens(B.Next(B.Atoms.FindIndex(a => a.El == X)).First().atom) == 2, "a primary haloalkane");
                var D = OrganicNames.Get(Right("Name the ester")); Is(D.Count("C") == n + acid.Count("C") && D.Mass == 14 * n + 18 + acid.Mass - 18, "the ester is the alcohol and the acid without water: " + D.Name);
                Is(OrganicName(D).EndsWith(acid.Name.Replace("ic acid", "ate")), D.Name); OrganicBalanced(Right("Balanced equation for an elimination"));
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, string.Join(" | ", q.Options));
                b.AnswerAll(); foreach (string r in new[] { "1", "2", "3", "4", "5", "6" }) { b.Pick("reaction", r); Is(b.E.Message.Contains("follow the atoms"), b.E.Message); b.Press("play").Wait(6); }
            }
        });
        yield return ("exam-organic-major: the major products follow the rules for H atoms", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-major", seed); string words = string.Join(" ", ((ExamProblem)b.E).Problem); string X = words.Contains("HBr") ? "Br" : "Cl"; string Right(string concept) { var q = b.Q(concept); return q.Options[q.Right]; }
                var P = OrganicNames.Get(Regex.Match(words, @"the alkene (\S+),").Groups[1].Value); var Q = OrganicNames.Get(Right("Name the major haloalkane")); var S = OrganicNames.Get(OrganicNames.All.First(k => OrganicNames.Condensed(k) == Right("Structure of the major alkene")));
                var open = P.Bonds.Single(k => k.order == 2); int most = new[] { open.a, open.b }.OrderByDescending(P.Hydrogens).First(), least = most == open.a ? open.b : open.a; Is(P.Hydrogens(most) > P.Hydrogens(least), "one C atom has more H atoms");
                int holder = Q.Next(Q.Atoms.FindIndex(a => a.El == X)).Single().atom; Is(Q.Count("C") == P.Count("C") && Q.Count("H") == P.Count("H") + 1 && Q.Hydrogens(holder) == P.Hydrogens(least), $"{X} joins the C atom with fewer H atoms: {Q.Name}");
                int others = Q.Next(holder).Count(k => Q.Atoms[k.atom].El == "C"); Is(b.Q("Kind of haloalkane").Right == others - 1, "primary, secondary or tertiary");
                // The most C atoms round the double bond means that H left the C atom with fewest H atoms.
                Is(S.Formula == P.Formula && S.Name != P.Name && S.Longest().Count == P.Longest().Count, "positional isomers"); var d = S.Bonds.Single(k => k.order == 2); Is(S.Hydrogens(d.a) + S.Hydrogens(d.b) < P.Hydrogens(open.a) + P.Hydrogens(open.b), "the major alkene has fewer H atoms at its double bond");
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, string.Join(" | ", q.Options));
                b.AnswerAll(); foreach (string r in new[] { "1", "3", "4" }) foreach (string way in new[] { "A", "B" }) { b.Pick("reaction", r).Pick("path", way).Press("play").Wait(6); }
            }
        });
        yield return ("exam-organic: molecules lie beside each other at real distances", () =>
        {
            var scene = new Scene(); var pair = new OrganicPair(scene, 1, 24); int Lines(string name) => pair.Chains(OrganicNames.Get(name)).Lines.Count;
            foreach (var set in new[] { new[] { "pentane", "2-methylbutane", "2,2-dimethylpropane" }, new[] { "hexane", "2-methylpentane", "2,2-dimethylbutane" } })
            { var n = set.Select(Lines).ToArray(); Is(n[0] > n[1] && n[1] > n[2] && n[2] > 0 && n[0] <= 24, $"places where {set[0]} and its isomers touch: {string.Join(" ", n)}"); }
            foreach (var set in new[] { new[] { "methanal", "ethanal", "propanal", "butanal", "pentanal" }, new[] { "methanol", "ethanol", "propan-1-ol", "butan-1-ol", "pentan-1-ol" }, new[] { "methanoic acid", "ethanoic acid", "propanoic acid", "butanoic acid", "pentanoic acid" } })
            {
                var n = set.Select(Lines).ToArray(); for (int i = 1; i < 5; i++) Is(n[i] >= n[i - 1], $"a longer chain touches at more places: {set[i]} {string.Join(" ", n)}"); Is(n[4] > n[1], "and in the end at more");
                foreach (string name in set)
                {
                    var m = OrganicNames.Get(name); pair.Groups(m); bool acid = name.EndsWith("acid"), alcohol = name.EndsWith("ol"); Is(pair.Lines.Count == (alcohol ? 1 : 2), name);
                    foreach (var (a, b, colour) in pair.Lines) { double d = pair.Between(a, b); if (acid || alcohol) Is(Math.Abs(d - 1.8) < 0.05 && colour == OrganicPair.Hydrogen, $"{name}: hydrogen bond {d} Å"); else Is(d > 3 && d < 4.6, $"{name}: C and O are {d} Å apart"); }
                    for (int i = 0; i < m.Atoms.Count; i++) for (int j = 0; j < m.Atoms.Count; j++) Is(pair.Between(i, j) > (m.Atoms[i].El == "H" || m.Atoms[j].El == "H" ? 1.7 : 2.6), $"{name}: atoms of two molecules are {pair.Between(i, j)} Å apart");
                }
            }
        });
        yield return ("exam-organic-branch: boiling points and vapour pressures agree with published values", () =>
        {
            foreach (var (name, t) in new[] { ("pentane", 36.1), ("2-methylbutane", 27.8), ("2,2-dimethylpropane", 9.5), ("hexane", 68.7), ("2-methylpentane", 60.3), ("2,2-dimethylbutane", 49.7) }) Is(Math.Abs(OrganicBranch.Boils(name, 101.3) - t) < 0.4, $"{name} boils at {OrganicBranch.Boils(name, 101.3)}");
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-organic-branch", seed); var g = b.E.Graph(); double At(string curve, double t) => g.Series.First(s => s.Name == curve).Points.First(p => p.x == t).y;
                double start = g.MinX.Value; var q = b.Q("Match a curve to a compound"); string top = new[] { "X", "Y", "Z" }.OrderByDescending(c => At(c, start)).First(); Is(q.Options[q.Right] == top, "the most branched compound has the highest curve");
                // The learner can check the reading: the flask of B boils just above the answer, and not just below it.
                var read = b.Q("Read a boiling point"); double t = read.Answer(); bool Boils() => b.E.Scene.Signs.Where(x => x.Text == "It boils" || x.Text == "Liquid" || x.Text == "Liquid and vapour").ElementAt(1).Text == "It boils"; b.Pick("lid", "Open"); b.Set("temperature", Math.Ceiling(t)).Wait(0.1); Is(Boils(), "B boils"); b.Set("temperature", Math.Floor(t) - 1).Wait(0.1); Is(!Boils(), "B does not boil yet");
                b.AnswerAll();
            }
        });
        yield return ("exam-organic-forces: stronger forces and longer chains give higher boiling points", () =>
        {
            for (int k = 0; k < 3; k++) for (int n = 0; n < 5; n++)
            {
                var m = OrganicNames.Get(OrganicForces.Compounds[k][n]); Is(m.Count("C") == n + 1, m.Name); if (n > 0) Is(OrganicForces.Boiling[k][n] > OrganicForces.Boiling[k][n - 1], m.Name); if (k > 0) Is(OrganicForces.Boiling[k][n] > OrganicForces.Boiling[k - 1][n], m.Name);
            }
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-forces", seed); var g = b.E.Graph(); var q = b.Q("Match a curve to a series"); Is(q.Options[q.Right] == g.Series.Where(s => s.Line).OrderByDescending(s => s.Points[0].y).First().Name, "the acids are the highest curve");
                var find = b.Q("Name a compound from its boiling point"); double t = double.Parse(Regex.Match(find.Ask, @"at (\d+) °C").Groups[1].Value); var middle = g.Series.Where(s => s.Line).OrderBy(s => s.Points[0].y).ElementAt(1); Is(OrganicNames.Get(find.Options[find.Right]).Count("C") == middle.Points.First(p => p.y == t).x, "the graph gives the name");
                foreach (var x in b.E.Questions) Is(x.Options.Distinct().Count() == x.Options.Length, string.Join(" | ", x.Options));
                Is(b.Read("Boiling point") == "?", "hidden"); b.AnswerAll(); Is(b.Read("Boiling point") != "?", "shown"); b.Pick("series", "Acids").Set("carbons", 5).Wait(0.5).Press("pull").Wait(4);
            }
        });
        yield return ("exam-organic-bottles: the composition gives the formula, and the names fit it", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-bottles", seed); var words = ((ExamProblem)b.E).Problem; double Value(string pattern) => double.Parse(Regex.Match(string.Join(" ", words), pattern).Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double c = Value(@"([\d,]+)% carbon") / 12, h = Value(@"([\d,]+)% hydrogen"), o = Value(@"([\d,]+)% oxygen") / 16, M = Value(@"molar mass of ([\d,]+)"); string Right(string concept) { var q = b.Q(concept); return q.Options[q.Right]; }
                Is(Math.Abs(12 * c + h + 16 * o - 100) < 0.02, "the percentages add up"); var ratio = OrganicCount(Right("Empirical formula")); Is(Math.Abs(c / o - (double)ratio["C"] / ratio["O"]) < 0.01 && Math.Abs(h / o - (double)ratio["H"] / ratio["O"]) < 0.01, "empirical formula");
                var whole = OrganicCount(Right("Molecular formula")); Is(12 * whole["C"] + whole["H"] + 16 * whole["O"] == M && whole["C"] * ratio["H"] == whole["H"] * ratio["C"], "molecular formula"); var ester = OrganicNames.Get(Right("Name the ester")); Is(ester.Formula == Right("Molecular formula") && ester.Name.StartsWith("methyl "), ester.Name);
                double p = Value(@"are ([\d,]+) kPa for P"), q2 = Value(@"and ([\d,]+) kPa for Q"); Is(Right("Use vapour pressure to identify a compound").StartsWith(p < q2 ? "P" : "Q"), "the acid has the lower vapour pressure"); Is(Math.Abs(b.Q("Amount of an element in a compound").Answer() - c) < 0.01, "amount of carbon");
                foreach (var x in b.E.Questions) Is(x.Options.Distinct().Count() == x.Options.Length, string.Join(" | ", x.Options)); b.Pick("look", "The molecules").Wait(1); b.AnswerAll(); b.Wait(1);
            }
        });
        yield return ("exam-organic-cracking: no atom is lost, and the equations balance", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-cracking", seed); string words = string.Join(" ", ((ExamProblem)b.E).Problem); string Right(string concept) { var q = b.Q(concept); return q.Options[q.Right]; }
                string z = Regex.Match(words, @"molecule of (\w+), compound Z").Groups[1].Value; var A = OrganicNames.Get(Regex.Match(words, @"Compound A is (\w+)").Groups[1].Value); var Z = OrganicNames.Get(z); OrganicBalanced($"{A.Formula} → 2{Right("Formula of the alkene")} + {Z.Formula}");
                var Y = OrganicNames.Get(Right("Name the dibromoalkane")); OrganicBalanced($"{Right("Formula of the alkene")} + Br₂ → {Y.Condensed}");
                var burn = b.Q("Equation for complete combustion"); OrganicBalanced(burn.Options[burn.Right]); Is(burn.Options[burn.Right].Contains(Z.Formula) && !burn.Options[burn.Right].Contains("CO +"), "complete combustion of Z"); Is(burn.Options.Where((o, k) => k != burn.Right).All(o => !OrganicIsBalanced(o) || o.Contains("CO +") || o.EndsWith("H₂")), "the others are wrong");
                foreach (var x in b.E.Questions) Is(x.Options.Distinct().Count() == x.Options.Length, string.Join(" | ", x.Options)); b.AnswerAll(); foreach (string r in new[] { "1", "2" }) b.Pick("reaction", r).Press("play").Wait(6); b.Press("shake").Wait(3);
            }
        });
        yield return ("exam-organic-piston: gas volumes follow the balanced equation", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-organic-piston", seed); string words = string.Join(" ", ((ExamProblem)b.E).Problem); var v = Regex.Matches(words, @"(\d+) cm³").Select(m => double.Parse(m.Groups[1].Value)).ToArray(); double fuel = v[0], first = v[1], second = v[3];
                var q = b.Q("Balanced equation for combustion"); string eq = q.Options[q.Right]; OrganicBalanced(eq); int N(string f) { var m = Regex.Match(eq, "([0-9]*)" + f + "( |$)"); return m.Groups[1].Value == "" ? 1 : int.Parse(m.Groups[1].Value); }
                Is(first > fuel * N("O₂") && second < fuel * N("O₂") && second > 0, "excess first, and too little later"); Is(OrganicNames.Get(Regex.Match(words, @"the gas (\S+),").Groups[1].Value).Formula == eq.Split(' ')[0], "the fuel");
                Is(b.Q("Volume of oxygen that reacts").Answer() == fuel * N("O₂"), "oxygen"); double total = fuel * (N("CO₂") + N("H₂O")) + first - fuel * N("O₂"); Is(b.Q("Total volume of gas after a reaction").Answer() == total, $"total {total}"); Is(Math.Abs(b.Q("Volume of fuel that is left").Answer() - (fuel - second / N("O₂"))) < 1e-9, "fuel left");
                Is(b.Q("Volume of fuel that is left").Answer() > 0 && b.Q("Volume of fuel that is left").Answer() != second / N("O₂"), "left and burnt are different numbers");
                b.AnswerAll(); b.Pick("oxygen", ((LabChoice)b.E.Controls.First(c => c.Id == "oxygen")).Options[0]).Press("play").Wait(6); Is(b.E.Scene.Dots.Count == total, $"{b.E.Scene.Dots.Count} dots for {total} cm³");
            }
        });
    }

    /// <summary>True if an equation such as C₂H₄ + H₂ → C₂H₆ has the same atoms on both sides. Numbers in front count.</summary>
    static bool OrganicIsBalanced(string equation)
    {
        var sides = equation.Split('→').Select(side =>
        {
            var n = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (string term in side.Split('+')) { var m = Regex.Match(term.Trim(), @"^([0-9]*)(.*)$"); int k = m.Groups[1].Value == "" ? 1 : int.Parse(m.Groups[1].Value); foreach (var x in OrganicCount(m.Groups[2].Value)) n[x.Key] = n.GetValueOrDefault(x.Key) + k * x.Value; }
            return string.Join(" ", n.Select(x => x.Key + x.Value));
        }).ToArray();
        return sides.Length == 2 && sides[0] == sides[1];
    }
    static void OrganicBalanced(string equation) => Is(OrganicIsBalanced(equation), "not balanced: " + equation);
}
