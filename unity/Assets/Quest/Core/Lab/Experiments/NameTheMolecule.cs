using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>The learner names twelve molecules, one step at a time. A wrong step gets a hint, and counts in the table.</summary>
    public class NameTheMolecule : OrganicExperiment
    {
        class Option { public string Text, Help = ""; public bool Right; public int[] Glow; public AtpOrganicNamer.Way Way; }
        class Step_ { public string Key, Label, Say = ""; public Option[] Options; }
        class Task { public OrganicStructure M; public AtpOrganicNamer N; public Step_ Now; public int At, Steps, Wrong; public AtpOrganicNamer.Way Way; public string Words = ""; public bool Done; public int[] Glow = new int[0]; }

        /// <summary>The molecules for each place. One is chosen from each row, so every attempt has all nine homologous series.</summary>
        public static readonly string[][] Pools =
        {
            new[] { "CC(CC)CC", "CC(CC)CCC", "CC(CC)CC(C)C", "CC(CC)C(_C)C" },                              // an alkane whose longest chain turns a corner
            new[] { "CCC(Br)CC(C)C", "CCC(Cl)CC(C)C", "CCC(Br)C(_C)(C)C", "CCC(Cl)CCC(C)C" },              // the alkyl group is nearer to an end than the halogen
            new[] { "CC(C)CC(Cl)C", "CC(C)C(_Br)C", "CC(C)CCC(Br)C", "CCC(C)C(_Cl)CC" },                   // the alphabet decides
            new[] { "CC(C)C=CC", "CC(C)CC=C", "CCC(C)C=C" },
            new[] { "CC(C)CC#C", "CC(C)(_C)C#C", "CCC(C)C#CC" },
            new[] { "CC(C)C(_O)C", "CC(C)CC(O)C", "CCC(O)(_C)C", "CCC(C)CO" },
            new[] { "CC(C)CC(=O)", "CCC(C)CC(=O)", "CCC(C)C(=O)" },
            new[] { "CC(C)CC(=O)C", "CCC(=O)C(C)C", "CCC(C)C(=O)C" },
            new[] { "CC(C)C(=O)O", "CCC(C)C(=O)O", "CC(C)CC(=O)O" },
            new[] { "CCC(=O)OC", "CC(=O)OCCC", "CCCC(=O)OCC", "C(=O)OCC", "CCC(=O)OCCC" },
            new[] { "CCC(CC)C(_C)C", "CC(C)CC(C)(_C)C", "CC(C)C(_C)C(C)C", "CCC(C)(_CC)CC" },            // three branches, or ethyl and methyl
            new[] { "CC(Br)(_Br)C(Cl)C", "CC(Cl)CC(Br)C", "CCC(Cl)C(_Br)C", "CC(C)CC(Cl)(_Cl)C" }          // two halogens, or di in the name
        };
        static readonly string[] rowNames = { "structural formula", "condensed structural formula", "molecular formula" };

        Task[] tasks; LabChoice molecule, view, pick; LabButton check; OrganicPage page; OrganicModel model; Sign name, words; Sign[] numbers; double clock;
        Task T => tasks[molecule.Index];
        bool Written => Table.Rows.Any(r => r[0].Text == (molecule.Index + 1).ToString());

        public override string Id => "name-the-molecule";
        public override string Title => "Name the molecule";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use the IUPAC rules, one step at a time, to name molecules from nine homologous series.";
        public override (string, string)[] Variables => new[] { ("Independent", "The structure of the molecule"), ("Dependent", "Its IUPAC name"), ("Controlled", "The IUPAC rules, used in the same order each time") };
        public override string[] Method => new[]
        {
            "Look at the functional group, and choose the homologous series.",
            "Find the longest chain of C atoms that holds the functional group. It may turn a corner.",
            "Number the chain from the end that gives the lowest numbers.",
            "Name the side groups in alphabetical order, each with its number. Then name the chain.",
            "Record each molecule that you have named. Name at least 5, from different series."
        };
        public override string[] DataSheet => new[]
        {
            "Lowest numbers go first to the functional group, then to the double or triple bond, and then to the side groups.", "Br and Cl do not get preference over alkyl groups. If both ends give the same numbers, the alphabet decides.",
            "Order of side groups: bromo, chloro, ethyl, methyl. Ignore di and tri.", "1 C: meth. 2 C: eth. 3 C: prop. 4 C: but. 5 C: pent. 6 C: hex. 7 C: hept. 8 C: oct."
        };
        public override string Model => "The angles and bond lengths are average values. A structural formula is flat, so it shows which atoms are bonded, but not the shape. Real molecules also twist about their single bonds.";

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.75, 0, 15.6, 0, 4); OrganicArt.Card(Scene, 0, 1.6, 0, 10.6, 4.1);
            tasks = Pools.Select(p => p[Random.Next(p.Length)]).Select(c => { var m = new OrganicStructure(c); return new Task { M = m, N = new AtpOrganicNamer(m) }; }).ToArray();
            foreach (var t in tasks) { t.Steps = t.N.Series == "Ester" ? 4 : t.N.Degree != "" ? 6 : 5; t.Now = Next(t); }
            page = new OrganicPage(Scene); model = new OrganicModel(Scene, 1); name = Scene.Label("", 0, 3.78, -0.3, 0.33, "1D4ED8"); words = Scene.Label("", 0, 1.6, -0.3, 0.5); numbers = Enumerable.Range(0, 8).Select(_ => Scene.Label("", 0, 0, 0, 0.2, "1D4ED8")).ToArray();

            molecule = Choice("molecule", "Molecule", tasks.Select((_, i) => (i + 1).ToString()).ToArray(), Show);
            pick = Choice("step", "", new string[0], Preview);
            pick.Visible = () => !T.Done;
            check = Button("check", "", () => { if (T.Done && !Written) Record(); else if (T.Done) { molecule.Index = Enumerable.Range(1, tasks.Length).Select(k => (molecule.Index + k) % tasks.Length).Where(k => !tasks[k].Done).DefaultIfEmpty((molecule.Index + 1) % tasks.Length).First(); Show(); } else Check(); }, true);
            check.Text = () => T.Done && !Written ? "Record this molecule" : T.Done ? "Go to the next molecule" : "Check this step"; check.Enabled = () => T.Done || pick.Index >= 0;
            view = Choice("view", "On the card", new[] { "Structural formula", "Condensed formula", "Molecular formula" }, () => Message = new[] { "A structural formula shows all the atoms and all the bonds.", "A condensed structural formula shows how the atoms are grouped, but not every bond.", "A molecular formula shows only the kinds of atoms, and how many there are." }[view.Index]);
            Read("Step", () => T.Done ? "Done" : $"{T.At + 1} of {T.Steps}"); Read("Wrong steps", () => T.Wrong.ToString());
            Table.Columns = new[] { new Column("Molecule"), new Column("IUPAC name"), new Column("Molecular formula"), new Column("Wrong steps") }; Table.Needed = 5; Table.MaxRows = 12;
            Ask_(); Show(); Message = "Look at the molecule from all sides. To which homologous series does it belong?";
        }

        // ---- the steps
        Option O(string text, bool right, string help = "", int[] glow = null, AtpOrganicNamer.Way way = null) => new Option { Text = text, Right = right, Help = help, Glow = glow, Way = way };
        Option[] Mix(IEnumerable<Option> all) => all.OrderBy(_ => Random.Next()).ToArray();
        /// <summary>The right option with the first three wrong ones that differ from it and from each other.</summary>
        Option[] Four(string right, IEnumerable<Option> wrong) => Mix(new[] { O(right, true) }.Concat(wrong.Where(w => w.Text != right && w.Text != "").GroupBy(w => w.Text).Select(g => g.First()).Take(3)));

        Step_ Next(Task t)
        {
            if (t.At == 0) return new Step_ { Key = "series", Label = "1. Which homologous series is it?", Options = AtpOrganicNamer.AllSeries.Select(s => O(s, s == t.N.Series, Clue(t.N.Series))).ToArray(), Say = Group(t) };
            if (t.N.Series == "Ester") return t.At == 1 ? Parts(t) : EsterWord(t, t.At == 2);
            return t.At == 1 ? Chain(t) : t.At == 2 ? Number(t) : t.At == 3 ? Sides(t) : t.At == 4 ? Ending(t) : Degree(t);
        }

        static string Clue(string series)
        {
            switch (series)
            {
                case "Alkane": return "There are only C and H atoms here. Look at the bonds between the C atoms: is there a double or a triple bond?";
                case "Alkene": case "Alkyne": return "There are only C and H atoms here. Count the lines between the C atoms: is there a double or a triple bond?";
                case "Haloalkane": return "Look for an atom that is not C or H. What is the group of the periodic table called that it belongs to?";
                case "Alcohol": return "Find the O atom. Does it have an H atom, and is there a double bond to O?";
                case "Aldehyde": case "Ketone": return "There is a C=O group, and no other O atom. Is its C atom at the end of the chain, or between two C atoms?";
                default: return "There are two O atoms. What is bonded to the O atom that has only single bonds: an H atom, or another C atom?";
            }
        }
        static string Group(Task t)
        {
            switch (t.N.Series)
            {
                case "Alkane": return "All the bonds are single bonds, so it is saturated."; case "Alkene": return "Its functional group is the double bond between two C atoms."; case "Alkyne": return "Its functional group is the triple bond between two C atoms.";
                case "Haloalkane": return "Its functional group is a halogen atom."; case "Alcohol": return "Its functional group is the hydroxyl group, –OH."; case "Aldehyde": return "Its functional group is the formyl group, –CHO, at the end of the chain.";
                case "Ketone": return "Its functional group is the carbonyl group, bonded to two C atoms."; case "Carboxylic acid": return "Its functional group is the carboxyl group, –COOH."; default: return "Its functional group is –COO–. An O atom joins two parts.";
            }
        }

        bool Fits(Task t, int[] chain) => new[] { chain, chain.Reverse().ToArray() }.Any(c => t.N.Compare(t.N.Read(c), t.N.Best) == 0);
        Step_ Chain(Task t)
        {
            var all = t.N.Chains().OrderBy(_ => Random.Next()).ToList(); var right = all.Where(c => Fits(t, c)).OrderByDescending(c => c.Count(i => t.M.Atoms[i].Main)).First(); var wrong = all.Where(c => !Fits(t, c)).GroupBy(c => c.Length).OrderByDescending(g => g.Key).Select(g => g.First()).Take(2).ToList();
            if (wrong.Count == 0) wrong.Add(t.N.Best.Chain.Skip(1).ToArray());        // no branch: leave out one atom
            string Help(int[] c) => !t.N.Holds(c) ? "This chain leaves out the functional group. The main chain must hold it." : c.Length < right.Length ? $"This chain has {c.Length} C atoms. Look for a longer one. It may turn a corner." : "Another chain is just as long, and has more side groups. Choose that one.";
            var both = Mix(wrong.Select(c => O("", false, Help(c), c)).Concat(new[] { O("", true, "", right) })); for (int i = 0; i < both.Length; i++) both[i].Text = "Chain " + "XYZ"[i];
            return new Step_ { Key = "chain", Label = "2. Which chain gives the main name?", Options = both, Say = $"The main chain has {right.Length} C atoms." };
        }
        Step_ Number(Task t)
        {
            var one = t.Glow; if (t.M.Atoms[one[0]].X > t.M.Atoms[one[one.Length - 1]].X) one = one.Reverse().ToArray();
            var ways = new[] { t.N.Read(one), t.N.Read(one.Reverse().ToArray()) }; var best = ways.First(w => t.N.Compare(w, t.N.Best) == 0);
            string Help(AtpOrganicNamer.Way w)
            {
                if (w.Group != best.Group) return $"Now the functional group is on C{w.Group}. It must get the lowest number.";
                if (w.Bond != best.Bond) return $"Now the {(t.N.Series == "Alkene" ? "double" : "triple")} bond starts at C{w.Bond}. It must get the lowest number.";
                if (!w.Numbers.SequenceEqual(best.Numbers)) return $"Now the side {(w.Sides.Length == 1 ? "group is" : "groups are")} on {List(w.Numbers)}. The other end gives a lower number at the first difference." + (t.N.Series == "Haloalkane" ? " A halogen does not get preference over an alkyl group." : "");
                return $"Both ends give the numbers {List(w.Numbers)}. Then the side group that is first in the alphabet gets the lower number.";
            }
            string say = best.Group > 0 ? $"The functional group is on C{best.Group}." : best.Bond > 0 ? $"The functional group starts at C{best.Bond}." : best.Sides.Length == 1 ? $"The side group is on C{best.Numbers[0]}." : $"The side groups are on {List(best.Numbers)}.";
            return new Step_ { Key = "number", Label = "3. From which end do you number?", Options = ways.Select((w, i) => O(i == 0 ? "Start at end P" : "Start at end Q", t.N.Compare(w, best) == 0, Help(w), one, w)).ToArray(), Say = say };
        }
        static string List(int[] n) => n.Length == 1 ? "C" + n[0] : string.Join(", ", n.Take(n.Length - 1).Select(x => "C" + x)) + " and C" + n[n.Length - 1];

        Step_ Sides(Task t)
        {
            var w = t.Way; var back = t.N.Read(w.Chain.Reverse().ToArray()); var kinds = w.Groups; bool more = w.Sides.GroupBy(s => s.name).Any(g => g.Count() > 1); var wrong = new List<Option>();
            string Swap(string s, string a, string b) => s.Replace(a, "#").Replace(b, a).Replace("#", b);
            if (kinds.Length > 1) wrong.Add(O(AtpOrganicNamer.Join(kinds.Reverse()), false, "The side groups must be in alphabetical order." + (more ? " Do not count di and tri." : "")));
            if (more) wrong.Add(O(AtpOrganicNamer.Join(w.Sides.GroupBy(s => s.name).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Min(s => s.at) + "-" + g.Key)), false, "Count the side groups. Each one needs its own number, and di or tri shows how many are the same."));
            wrong.Add(O(back.Before, false, "Read the numbers on the card again. Which C atoms hold the side groups?"));
            wrong.Add(w.Sides.Any(s => s.name.EndsWith("yl")) ? O(Swap(w.Before, "methyl", "ethyl"), false, "Count the C atoms in the side chain. One C atom is methyl, and two C atoms are ethyl.") : O(Swap(w.Before, "bromo", "chloro"), false, "Look at the colours. Br is brown, and Cl is green."));
            wrong.Add(O("No side groups", false, "Look for atoms or groups that are not on the glowing chain. H atoms do not count."));
            return new Step_ { Key = "sides", Label = "4. Which side groups are there?", Options = Four(w.Before, wrong), Say = kinds.Length > 1 ? "The side groups are in alphabetical order." : "The side group has its number and its name." };
        }
        Step_ Ending(Task t)
        {
            var w = t.Way; var back = t.N.Read(w.Chain.Reverse().ToArray()); int n = w.Chain.Length, at = Math.Max(w.Group, w.Bond), all = t.M.Count("C"); string count = "Count only the C atoms on the glowing chain."; string stem = w.Stem;
            string End(int length) => t.N.Ending(w, length, at);
            string other = t.N.Series == "Alkene" ? w.End.Replace("ene", "yne") : t.N.Series == "Alkyne" ? w.End.Replace("yne", "ene") : t.N.Series == "Alcohol" ? w.End.Substring(0, w.End.Length - 2) + "one" : t.N.Series == "Ketone" ? stem + "anal" : t.N.Series == "Aldehyde" ? stem + "anol" : t.N.Series == "Carboxylic acid" ? stem + "anal" : stem + "ene";
            var wrong = new[] { O(back.End, false, "Read the number of the functional group on the card again."), O(other, false, "That ending belongs to another homologous series."), O(End(all > n ? all : n - 1), false, count), O(End(n - 1), false, count), O(n < 8 ? End(n + 1) : "", false, count) };
            return new Step_ { Key = "ending", Label = "5. How does the name end?", Options = Four(w.End, wrong), Say = $"The name is {t.N.Name}." };
        }
        Step_ Degree(Task t)
        {
            string x = t.N.Series == "Alcohol" ? "–OH group" : "halogen atom";
            return new Step_ { Key = "kind", Label = $"6. What kind of {t.N.Series.ToLowerInvariant()} is it?", Options = new[] { "Primary", "Secondary", "Tertiary" }.Select(k => O(k, k == t.N.Degree, $"Find the C atom that holds the {x}. To how many other C atoms is it bonded?", new[] { t.N.Holder })).ToArray(), Say = $"The C atom that holds the {x} is bonded to {(t.N.Degree == "Primary" ? "one other C atom" : t.N.Degree == "Secondary" ? "two other C atoms" : "three other C atoms")}: {t.N.Degree.ToLowerInvariant()}." };
        }
        Step_ Parts(Task t)
        {
            var parts = new[] { t.N.FromAlcohol, t.N.FromAcid }.OrderBy(p => p.Min(i => t.M.Atoms[i].X)).ToArray();
            return new Step_ { Key = "part", Label = "2. Which part gives the FIRST word?", Options = parts.Select((p, i) => O(i == 0 ? "Part P" : "Part Q", p == t.N.FromAlcohol, "This part has the C=O group. It comes from the acid, and gives the last word of the name.", p)).ToArray(), Say = "This part comes from the alcohol. The other part, with C=O, comes from the acid." };
        }
        Step_ EsterWord(Task t, bool first)
        {
            string right = first ? t.N.First : t.N.Last, other = first ? t.N.Last : t.N.First; int n = (first ? t.N.FromAlcohol : t.N.FromAcid).Count(i => t.M.Atoms[i].El == "C"), m = (first ? t.N.FromAcid : t.N.FromAlcohol).Count(i => t.M.Atoms[i].El == "C");
            string Word(int k) => new[] { "", "meth", "eth", "prop", "but", "pent" }[k] + (first ? "yl" : "anoate"); string help = first ? "Count the C atoms in the part that glows." : "Count the C atoms in the part that glows. The C atom of C=O counts too.";
            var wrong = new List<Option> { O(Word(m), false, help), first ? O(Word(n).Replace("yl", "anol"), false, "That is the name of the alcohol itself. In the ester, the ending is -yl.") : O(Word(n).Replace("anoate", "anoic acid"), false, "That is the name of the acid itself. In the ester, the ending is -anoate.") };
            wrong.AddRange(new[] { n + 1, n - 1, n + 2 }.Where(k => k > 0 && k < 6).Select(k => O(Word(k), false, help)));
            return new Step_ { Key = first ? "first" : "last", Label = first ? "3. What is the first word?" : "4. What is the last word?", Options = Four(right, wrong), Say = first ? "Now look at the other part." : $"The name is {t.N.Name}." };
        }

        // ---- what the learner does
        void Check()
        {
            var t = T; var o = t.Now.Options[pick.Index];
            if (!o.Right) { t.Wrong++; Message = "Not yet. " + o.Help; return; }
            string say = "Right. " + t.Now.Say, key = t.Now.Key; if (key == "chain") t.Glow = o.Glow; if (key == "number") t.Way = o.Way; if (key == "part") t.Glow = t.N.FromAlcohol; if (key == "first") t.Glow = t.N.FromAcid;
            if (key == "sides") t.Words = t.Way.Before + "…"; if (key == "first") t.Words = t.N.First + " …"; if (key == "ending" || key == "last") t.Words = t.N.Name;
            t.At++; if (t.At == t.Steps) { t.Done = true; t.Now = null; say += " Record this molecule in the table."; } else t.Now = Next(t);
            Show(); Message = say;
        }
        /// <summary>Shows the molecule and the step that the learner has reached. The control gets a new id, because its options are new.</summary>
        void Show()
        {
            var t = T; double size = 3.7; page.Show(t.M, new V3(0, 1.55, -0.02), 10.2, 3.6, 0.95, new int[0]); model.Show(t.M);
            scale = Math.Min(0.78, Math.Min(7.6 / (t.M.Long + 1), size / (t.M.Tall + 0.7)));
            if (!t.Done) { pick.Id = "step-" + t.Now.Key; pick.Label = t.Now.Label; pick.Options = t.Now.Options.Select(o => o.Text).ToArray(); }
            pick.Index = -1; Light(); Message = t.Done ? "This molecule has its name. Record it, or go to the next one." : "Do the next step for this molecule.";
        }
        double scale = 0.7;
        void Preview() { var o = T.Now.Options[pick.Index]; Light(); if (o.Glow != null && T.Now.Key != "kind") Message = T.Now.Key == "number" ? "Look at the numbers. Then check this step." : "Look at the part that glows. Then check this step."; }
        void Light()
        {
            var t = T; var o = pick.Index >= 0 ? t.Now.Options[pick.Index] : null; var glow = t.Done ? t.M.Group.Length > 0 ? t.M.Group : t.Glow : o?.Glow ?? (t.Now.Key == "kind" ? new[] { t.N.Holder } : t.Glow);
            page.Light(glow); model.Light(t.M, null, glow);
            // P and Q mark the ends or parts until the learner chooses, and then the numbers of the C atoms.
            var way = o?.Way ?? t.Way; var put = new List<(int atom, string text)>();
            if (way != null) put = way.Chain.Select((a, i) => (a, (i + 1).ToString())).ToList();
            else if (!t.Done && t.Now.Key == "number") put = new[] { (t.Now.Options[0].Way.Chain[0], "P"), (t.Now.Options[1].Way.Chain[0], "Q") }.ToList();
            else if (!t.Done && t.Now.Key == "part") put = t.Now.Options.Select((p, i) => (p.Glow.First(a => t.M.Atoms[a].El == "C"), i == 0 ? "P" : "Q")).ToList();
            for (int i = 0; i < numbers.Length; i++) { numbers[i].Text = i < put.Count ? put[i].text : ""; if (i < put.Count) { numbers[i].At = page.Point(put[i].atom) + new V3(0.34, -0.32, 0) * page.Scale - new V3(0, 0, 0.1); numbers[i].Size = Math.Max(0.2, 0.4 * page.Scale); } }
        }

        protected override Cell[] Measure()
        {
            var t = T; string row = (molecule.Index + 1).ToString(); if (!t.Done) { Message = "Finish all the steps for this molecule first."; return null; }
            if (Written) { Message = "This molecule is already in the table. Go to the next one."; return null; }
            int left = Table.Needed - Table.Rows.Count - 1; Message = left > 0 ? $"Recorded. Name {left} more." : "Recorded. You can answer the questions now, or name more molecules."; return new Cell[] { row, t.N.Name, t.M.Formula, t.Wrong.ToString() };
        }

        protected override void Tick(double dt)
        {
            clock += dt; var t = T; model.Put(new V3(1.5, 5.95, 0), new V3(-10, 32 * Math.Sin(clock * 0.5), 0), scale);
            name.Text = t.Words == "" ? $"Molecule {molecule.Index + 1}" : t.Words; bool flat = view.Index == 0; page.Visible = flat;
            words.Text = flat ? "" : view.Index == 1 ? AtpOrganicNamer.Condensed(t.M) : t.M.Formula; foreach (var n in numbers) n.Visible = flat && n.Text != "";
        }

        // ---- questions
        void Ask_()
        {
            var form = new (string what, int right)[] { ("CH₃CH(CH₃)CH₂Br", 1), ("C₄H₉Br", 2) }[Random.Next(2)];
            Ask("Kinds of formulae", 1, $"What kind of formula is {form.what}?", form.right == 1 ? "It shows how the atoms are grouped on the chain, but it does not show every bond." : "It shows only the kinds of atoms and how many there are.", Up(rowNames[form.right]), rowNames.Where((_, i) => i != form.right).Select((r, i) => (Up(r), "kind-of-formula-confused", r[0] == 's' ? "That formula shows ALL the bonds." : form.right == 1 ? "Can you see which atoms are bonded to each other?" : "Can you see how the atoms are grouped?")).Concat(new[] { ("General formula", "general-formula", "A general formula has the letter n, and stands for a whole homologous series.") }).ToArray());

            var halo = new (string f, string right, string why, string prefer, string order, string count)[]
            {
                ("CH₃CH₂CHBrCH₂CH(CH₃)CH₃", "4-bromo-2-methylhexane", "From the right, the side groups are on C2 and C4. From the left, they are on C3 and C5.", "3-bromo-5-methylhexane", "2-methyl-4-bromohexane", "4-bromo-2-methylheptane"),
                ("CH₃CH(CH₃)CH₂CHClCH₃", "2-chloro-4-methylpentane", "Both ends give the numbers 2 and 4. C comes before M in the alphabet, so chloro gets the lower number.", "4-chloro-2-methylpentane", "4-methyl-2-chloropentane", "2-chloro-4-methylhexane"),
                ("CH₃CH₂CHClCH(CH₃)CH₂CH₃", "3-chloro-4-methylhexane", "Both ends give the numbers 3 and 4. C comes before M in the alphabet, so chloro gets the lower number.", "4-chloro-3-methylhexane", "4-methyl-3-chlorohexane", "3-chloro-4-methylheptane")
            }[Random.Next(3)];
            Ask("Name a haloalkane", 3, $"Write down the IUPAC name of {halo.f}.", halo.why, halo.right, (halo.prefer, "numbered-from-wrong-end", "Number from both ends, and compare the two sets of numbers."), (halo.order, "not-alphabetical", "Write the side groups in alphabetical order."), (halo.count, "chain-counted-wrong", "Count only the C atoms on the longest chain."));

            var group = new (string f, string right, string why, string end, string series, string help)[]
            {
                ("CH₃CH₂CH₂COCH₃", "pentan-2-one", "The carbonyl group is between two C atoms, so it is a ketone. From the right, it is on C2.", "pentan-4-one", "pentanal", "In an aldehyde, the C=O group is at the end of the chain."),
                ("CH₃CH(CH₃)C≡CCH₃", "4-methylpent-2-yne", "The triple bond gets the lowest number. From the right it starts at C2.", "2-methylpent-3-yne", "4-methylpent-2-ene", "Count the lines between the two C atoms."),
                ("CH₃CH₂CH(CH₃)CH₂CHO", "3-methylpentanal", "The C atom of the formyl group is C1. It counts as part of the chain.", "3-methylpentan-5-al", "3-methylpentan-1-ol", "–CHO is not the same as –OH.")
            }[Random.Next(3)];
            Ask("Name from the functional group", 2, $"Write down the IUPAC name of {group.f}.", group.why, group.right, (group.end, "numbered-from-wrong-end", "The functional group must get the lowest number."), (group.series, "wrong-series", group.help));

            var error = new (string wrong, string right, string why, string a, string b)[]
            {
                ("2-ethylbutane", "3-methylpentane", "The ethyl group is part of a longer chain of 5 C atoms. The side group is then methyl, on C3.", "2-ethylpentane", "2-methylpentane"), ("2-ethylpentane", "3-methylhexane", "The ethyl group is part of a longer chain of 6 C atoms. The side group is then methyl, on C3.", "2-ethylhexane", "2-methylhexane"),
                ("2-ethylpropane", "2-methylbutane", "The ethyl group is part of a longer chain of 4 C atoms. The side group is then methyl, on C2.", "2-ethylbutane", "2,2-dimethylpropane")
            }[Random.Next(3)];
            Ask("Find the mistake in a name", 2, $"A learner names a molecule {error.wrong}. Draw it. What is the correct IUPAC name of this molecule?", error.why, error.right, (error.a, "longest-chain", "Find the longest chain. It may turn a corner."), (error.b, "wrong-position", "Draw the longest chain in a straight line, and number it again."), (error.wrong, "longest-chain", "Count the C atoms on the longest chain. It may turn a corner."));

            var kind = new (string what, string ask, string right, string why, string prim, string sec, string sec2)[]
            {
                ("alcohol", "–OH", "2-methylbutan-2-ol", "Its –OH group is on C2, which is bonded to C1, C3 and the methyl group: three C atoms.", "2-methylbutan-1-ol", "butan-2-ol", "3-methylbutan-2-ol"), ("haloalkane", "Br", "2-bromo-2-methylpropane", "Its Br atom is on C2, which is bonded to C1, C3 and the methyl group: three C atoms.", "1-bromo-2-methylpropane", "2-bromobutane", "2-bromo-3-methylbutane")
            }[Random.Next(2)];
            Ask("Primary, secondary and tertiary", 2, $"Which one is a TERTIARY {kind.what}?", kind.why, kind.right, (kind.prim, "primary-for-tertiary", $"Count the C atoms that are bonded to the C atom that holds {kind.ask}."), (kind.sec, "secondary-for-tertiary", $"Count the C atoms that are bonded to the C atom that holds {kind.ask}."), (kind.sec2, "branch-means-tertiary", $"A branch alone is not enough. Look at the C atom that holds {kind.ask}."));

            var atoms = new (string name, string right, string why, string a, string b, string c)[]
            {
                ("2,3-dimethylpentane", "C₇H₁₆", "Pentane has 5 C atoms, and the two methyl groups have 2. An alkane is CₙH₂ₙ₊₂.", "C₅H₁₂", "C₇H₁₄", "C₆H₁₄"), ("ethyl propanoate", "C₅H₁₀O₂", "Ethyl has 2 C atoms and propanoate has 3. An ester is CₙH₂ₙO₂.", "C₃H₆O₂", "C₅H₁₂O₂", "C₅H₁₀O"), ("2-chloro-3-methylbutane", "C₅H₁₁Cl", "Butane has 4 C atoms and methyl has 1. Cl takes the place of one H atom.", "C₄H₉Cl", "C₅H₁₂Cl", "C₅H₁₀Cl")
            }[Random.Next(3)];
            Ask("Molecular formula from a name", 2, $"Write down the molecular formula of {atoms.name}.", atoms.why, atoms.right, (atoms.a, "side-groups-forgotten", "Count the C atoms in every part of the name."), (atoms.b, "hydrogen-count", "Draw the structure. Each C atom has four bonds."), (atoms.c, "atoms-not-counted", "Draw the structure, and count all the atoms."));
        }
        static string Up(string s) => char.ToUpper(s[0]) + s.Substring(1);
    }
}
