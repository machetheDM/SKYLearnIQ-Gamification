using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The table of organic compounds that opens the organic questions of every paper. 1 ångström is about 0,8 units.</summary>
    public class OrganicTable : OrganicProblem
    {
        class Entry { public OrganicStructure M; public bool FromRight; public string[] Wrong = new string[0]; }
        static Entry E(string name, bool fromRight = false, params string[] wrong) => new Entry { M = OrganicNames.Get(name), FromRight = fromRight, Wrong = wrong };

        // Each wrong name is one that examiners see: counted from the wrong end, prefixes in the wrong order or incomplete, or a wrong chain.
        static Entry[] Haloalkanes => new[]
        {
            E("3-bromo-2-methylpentane", false, "3-bromo-4-methylpentane", "2-methyl-3-bromopentane", "3-bromo-2-methylhexane"),
            E("4-chloro-2,2-dimethylpentane", true, "2-chloro-4,4-dimethylpentane", "2,2-dimethyl-4-chloropentane", "4-chloro-2,2-dimethylhexane"),
            E("2-bromo-3,4-dimethylpentane", false, "4-bromo-2,3-dimethylpentane", "3,4-dimethyl-2-bromopentane", "2-bromo-3,4-dimethylhexane")
        };
        static Entry[] Alkynes => new[]
        {
            E("4,4-dimethylpent-2-yne", true, "2,2-dimethylpent-3-yne", "4,4-dimethylpent-2-ene", "4-methylpent-2-yne"),
            E("4-methylpent-2-yne", true, "2-methylpent-3-yne", "4-methylpent-2-ene", "4-methylhex-2-yne"),
            E("4-methylhex-2-yne", true, "3-methylhex-4-yne", "4-methylhex-2-ene", "4-methylpent-2-yne")
        };
        static (Entry, Entry)[] Pairs => new[]
        {
            (E("butanal"), E("butan-2-one")), (E("pentanal"), E("pentan-2-one")),
            (E("3-methylbutanal"), E("pentan-3-one"))
        };
        static (Entry, Entry, int)[] Alcohols => new[]
        {
            (E("2-methylpropan-2-ol"), E("2-methylpropan-1-ol"), 2),
            (E("butan-2-ol"), E("butan-1-ol"), 1),
            (E("propan-1-ol"), E("propan-2-ol"), 0)
        };
        static Entry[] Esters => new[]
        {
            E("ethyl propanoate", false, "propyl ethanoate", "ethyl ethanoate", "ethyl propanoic acid"),
            E("methyl butanoate", false, "butyl methanoate", "methyl propanoate", "methyl butanoic acid"),
            E("propyl ethanoate", false, "ethyl propanoate", "propyl methanoate", "propyl ethanoic acid")
        };

        static readonly string[] letters = { "A", "B", "C", "D", "E", "F" };
        Entry[] all; Entry other; int kind;
        LabChoice compound;
        OrganicModel one, two; OrganicPage pageOne, pageTwo; Sign nameOne, nameTwo, info; readonly Sign[] numbers = new Sign[8];
        int pair = -1;                      // what stands on the right: a compound, 9 for the other alcohol, or -1 for nothing
        int[] chain = new int[0]; bool counting, settled, lit; double tour = -1; int[] glow = new int[0];
        readonly Question[] named = new Question[6]; Question isomers, moved;

        public override string Id => "exam-organic-table";
        public override string Title => "Six compounds in a table";
        public override string Aim => "See six molecules in space and on the page. Find their functional groups, names and isomers.";
        public override string[] Problem => new[]
        {
            "The letters A to F represent six organic compounds:",
            $"A: {all[0].M.Condensed}; B: {all[1].M.Condensed}; C: {all[2].M.Condensed}",
            $"D: {all[3].M.Condensed}; E: {all[4].M.Condensed}; F: {all[5].M.Condensed}",
            "The scene shows each compound as a model and as a structural formula. Choose a letter to see it."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 2", "NSC November 2025 P2, question 2", "NSC May/June 2025 P2, question 2", "NSC November 2024 P2, question 2", "NSC May/June 2024 P2, question 2", "NSC November 2023 P2, question 2" };
        public override string Model => "The model shows the middles of the atoms and the bonds. Real atoms touch each other, and a molecule keeps twisting about its single bonds. The structural formula is flat, so its angles are not the real ones.";
        public override string[] DataSheet => new[] { "Black: carbon. White: hydrogen. Red: oxygen. Green: chlorine. Brown: bromine." };

        protected override void Build()
        {
            int a = Random.Next(3), b = Random.Next(3), c = Random.Next(3), e = Random.Next(3), f = Random.Next(3);
            kind = Alcohols[e].Item3; other = Alcohols[e].Item2;
            all = new[] { Haloalkanes[a], Alkynes[b], Pairs[c].Item1, Pairs[c].Item2, Alcohols[e].Item1, Esters[f] };
            Scene.Room = ""; Scene.Look(0, 3.65, 0, 15, 0, 4);
            OrganicArt.Card(Scene, 0, 1.75, 0, 10, 4.1);
            one = new OrganicModel(Scene, 0.8); two = new OrganicModel(Scene, 0.6); pageOne = new OrganicPage(Scene); pageTwo = new OrganicPage(Scene);
            nameOne = Scene.Label("", 0, 0, 0, 0.34); nameTwo = Scene.Label("", 0, 0, 0, 0.34);
            info = Scene.Label("", 0, -0.42, -0.4, 0.3, "334155");
            for (int i = 0; i < numbers.Length; i++) { numbers[i] = Scene.Label("", 0, 0, 0, 0.26, "1D4ED8"); numbers[i].Visible = false; }
            compound = Choice("compound", "Compound", letters, () => { pair = -1; Plain(); Draw(); });
            Ask();
            Message = "Choose a letter. The model and the structural formula show the same molecule.";
            Draw();
        }

        string Known() => named[compound.Index] != null && !named[compound.Index].Closed ? "?" : compound.Index == 4 && !moved.Closed || (compound.Index == 2 || compound.Index == 3) && !isomers.Closed ? "?" : all[compound.Index].M.Name;
        void Plain() { counting = settled = lit = false; tour = -1; glow = new int[0]; }

        void Draw()
        {
            var m = all[compound.Index].M; var n = pair < 0 ? null : pair == 9 ? other.M : all[pair].M; bool both = n != null;
            glow = lit && glow.Length == 0 || both ? m.Group : glow;
            one.Show(m, null, glow); two.Visible = both; pageTwo.Visible = both; nameTwo.Visible = both;
            pageOne.Show(m, new V3(both ? -2.5 : 0, 1.75, -0.02), both ? 4.7 : 9.4, 3.7, 0.85, glow);
            nameOne.Text = $"{letters[compound.Index]}: {m.Condensed}"; nameOne.Size = both ? 0.25 : 0.36; nameOne.At = new V3(both ? -2.5 : 0, 4.05, -0.4);
            if (both) { two.Show(n, null, n.Group); two.Visible = true; pageTwo.Show(n, new V3(2.5, 1.75, -0.02), 4.7, 3.7, 0.85, n.Group); pageTwo.Visible = true; nameTwo.Text = $"{(pair == 9 ? "Isomer" : letters[pair])}: {n.Condensed}"; nameTwo.Size = 0.25; nameTwo.At = new V3(2.5, 4.05, -0.4); }
            var g = m.Atoms.Select((at, i) => (at, i)).Where(x => x.at.El == "C" && m.Next(x.i).Any(k => m.Atoms[k.atom].El != "C" && m.Atoms[k.atom].El != "H" || k.order > 1 && m.Atoms[k.atom].El == "C")).Select(x => x.i).ToArray();
            chain = m.Longest(compound.Index == 5 ? new int[0] : g).ToArray();
        }

        protected override void Pose(double dt)
        {
            clock += dt;
            if (tour >= 0) { tour += dt; int i = Math.Min(5, (int)(tour / 2.2)); if (i != compound.Index) { compound.Index = i; pair = -1; Draw(); } if (tour > 13) tour = -1; }
            bool both = pair >= 0; var m = all[compound.Index].M; var turn = Rock(28, -14);
            
            double Fit(OrganicStructure s, double scale) => Math.Min((both ? 4.3 : 7.8) / (s.Long + 0.9), 3.1 / (s.Tall + 0.4)) / scale; one.Put(new V3(both ? -2.5 : 0, 5.9, 0), turn, Math.Min(1, Fit(m, one.Scale)));
            if (both) { var n = pair == 9 ? other.M : all[pair].M; two.Put(new V3(2.5, 5.9, 0), turn, Math.Min(1, Fit(n, two.Scale))); }
            info.Text = string.Join(", ", new[] { "C", "H", "O", "Cl", "Br" }.Where(x => m.Count(x) > 0).Select(x => m.Count(x) + " " + x)) + ". IUPAC name: " + Known();
            bool right = settled ? all[compound.Index].FromRight : clock % 6 > 3;
            for (int i = 0; i < numbers.Length; i++)
            {
                bool on = counting && i < chain.Length; numbers[i].Visible = on; if (!on) continue;
                numbers[i].Text = (right ? chain.Length - i : i + 1).ToString(); numbers[i].Colour = settled ? "15803D" : right ? "C2410C" : "1D4ED8"; numbers[i].At = pageOne.Point(chain[i]) + new V3(0.36, -0.36, -0.2) * pageOne.Scale;
            }
        }

        Action Look(int i, string say, bool count = false, int with = -1, Action also = null) => () =>
        { Plain(); compound.Index = i; pair = with; counting = count; also?.Invoke(); Draw(); Message = say; };

        void Ask()
        {
            Pick("1.1", "Define unsaturated compound", 2, "Define the term unsaturated compound.",
                "Only bonds between carbon atoms count. A double or a triple bond between two carbon atoms makes a compound unsaturated.",
                "A compound with one or more multiple bonds between C atoms in its hydrocarbon chain",
                ("A compound with only single bonds between C atoms in its hydrocarbon chain", "saturated-instead", "That is a saturated compound."),
                ("A compound that consists of hydrogen and carbon only", "hydrocarbon-instead", "That is a hydrocarbon."),
                ("A compound in which more solute can dissolve", "unsaturated-solution", "That is about solutions. Here the word describes the bonds in a molecule."));
            InOrder("1.2", "Find the unsaturated hydrocarbon", 1, "Which letter represents an unsaturated hydrocarbon?", "B has a triple bond between two carbon atoms, and it has only carbon and hydrogen atoms.", letters, 1,
                (2, "carbonyl-unsaturated", "Its double bond is between carbon and oxygen."), (3, "carbonyl-unsaturated", "Its double bond is between carbon and oxygen.")).Show =
                () => { Plain(); pair = -1; tour = 0; compound.Index = 0; Draw(); Message = "Look at each compound. Which bonds are between two carbon atoms? Which atoms are there?"; };
            isomers = InOrder("1.3", "Functional isomers", 2, "Which TWO compounds are functional isomers of each other? Choose both letters.", $"C and D are both {all[2].M.Formula}, but C has a formyl group and D has a carbonyl group bonded to two carbon atoms.", letters, 0);
            isomers.Rights = new[] { 2, 3 }; isomers.Slips.Add(new Slip { Option = 5, Code = "atoms-not-counted", Help = "Functional isomers have the same number of each kind of atom. Count the oxygen atoms." });
            isomers.Show = () => { Plain(); pair = -1; tour = 0; compound.Index = 0; Draw(); Message = "Compare the numbers of atoms in the models. Then compare the functional groups."; };
            isomers.Prove = Look(2, $"Both molecules are {all[2].M.Formula}. The functional groups glow, and they are different.", with: 3);
            var x = all[0]; var y = all[1]; var z = all[5];
            named[0] = Pick("1.4", "Name a haloalkane", 3, "Write down the IUPAC name of compound A.", $"The longest chain has {(x.M.Name.Contains("pent") ? 5 : 6)} carbon atoms. Count from the end that gives the lower numbers, and write the side groups in alphabetical order: bromo or chloro comes before methyl.",
                x.M.Name, (x.Wrong[0], "numbered-from-wrong-end", "Count the carbon atoms from both ends. Which end gives the lower numbers?"), (x.Wrong[1], "alphabetical-order", "Side groups are written in alphabetical order. Di and tri don't count."), (x.Wrong[2], "wrong-chain", "Count the carbon atoms in the longest chain again."));
            named[0].Show = Look(0, "The numbers run along the longest chain, first from one end and then from the other. Which end is better?", true);
            named[0].Prove = Look(0, "These are the right numbers. Read off where each side group is.", true, also: () => { settled = lit = true; glow = Sides(all[0].M); });
            named[1] = Pick("1.5", "Name an alkyne", 3, "Write down the IUPAC name of compound B.", "The triple bond gets the lowest possible number, so count from the end nearest to it. The ending -yne shows a triple bond.",
                y.M.Name, (y.Wrong[0], "numbered-from-wrong-end", "The functional group must get the lowest number. Which end is nearer to it?"), (y.Wrong[1], "ene-for-yne", "How many bonds are between the two carbon atoms of the functional group?"), (y.Wrong[2], "wrong-chain", "Count the carbon atoms in the chain and the side groups again."));
            named[1].Show = Look(1, "The numbers run along the longest chain, first from one end and then from the other. Which end is nearer to the functional group?", true);
            named[1].Prove = Look(1, "These are the right numbers. The functional group glows.", true, also: () => settled = lit = true);
            named[5] = Pick("1.6", "Name an ester", 2, "Write down the IUPAC name of compound F.", "The part joined to the single-bonded O atom comes from the alcohol and is named first. The part with C=O comes from the carboxylic acid, and it ends in -oate.",
                z.M.Name, (z.Wrong[0], "ester-parts-swapped", "Which part has the C=O group? That part comes from the acid, and its name comes last."), (z.Wrong[1], "wrong-chain", "Count the carbon atoms in each part. The carbon atom of C=O belongs to the acid part."), (z.Wrong[2], "ester-as-acid", "Is there an O–H bond in this molecule?"));
            named[5].Show = Look(5, "The single-bonded O atom joins two parts. Count the carbon atoms in the glowing part, and then in the other part.", also: () => { lit = true; glow = AcidPart(all[5].M); });
            named[5].Prove = Look(5, $"The glowing part comes from the acid. The other part comes from the alcohol: {all[5].M.Name}.", also: () => { lit = true; glow = AcidPart(all[5].M); });
            string[] sorts = { "Primary", "Secondary", "Tertiary" }, many = { "one other C atom", "two other C atoms", "three other C atoms" };
            string Sort(int s) => $"{sorts[s]}: the –OH group is bonded to a C atom that is bonded to {many[s]}";
            var alcohol = InOrder("1.7", "Kind of alcohol", 2, "Is compound E a primary, secondary or tertiary alcohol? Choose the answer with the right reason.", $"Find the C atom that holds the –OH group. It is bonded to {many[kind]}.",
                new[] { Sort(0), Sort(1), Sort(2), "Tertiary: the molecule has three or more C atoms" }, kind, (3, "counted-all-carbons", "Don't count all the carbon atoms. Start at the C atom that holds the –OH group."), ((kind + 1) % 3, "wrong-carbon", "Start at the C atom that holds the –OH group. Count the C atoms that it is bonded to."));
            alcohol.Show = Look(4, "The C atom that holds the –OH group glows. Which atoms is it bonded to?", also: () => { lit = true; glow = Holder(all[4].M); });
            alcohol.Prove = Look(4, $"The glowing C atoms are bonded to the C atom that holds the –OH group: {many[kind]}.", also: () => { lit = true; int h = Holder(all[4].M)[0]; glow = all[4].M.Next(h).Where(k => all[4].M.Atoms[k.atom].El == "C").Select(k => k.atom).Concat(new[] { h }).ToArray(); });
            var fourth = kind == 2 ? ("butan-2-ol", "chain-isomer", "Its chain has four C atoms. A positional isomer has the same chain.") : kind == 1 ? ("2-methylpropan-1-ol", "chain-isomer", "Its chain has three C atoms. A positional isomer has the same chain.") : ("butan-1-ol", "atoms-not-counted", "Isomers have the same number of C atoms.");
            moved = Pick("1.8", "Positional isomer", 2, "Write down the IUPAC name of the positional isomer of compound E.", $"The chain stays the same, but the –OH group moves to another C atom. E is {all[4].M.Name}.",
                other.M.Name, (all[4].M.Name, "same-molecule", "That is compound E itself."), fourth, (kind == 2 ? "methoxypropane" : kind == 1 ? "butanal" : "propanal", "other-group", "A positional isomer has the same functional group."));
            moved.Show = Look(4, "Imagine that you take the –OH group off and put it on another C atom of the chain. H takes the open place.", also: () => { lit = true; });
            moved.Prove = Look(4, "The same atoms and the same chain. Only the place of the –OH group is different.", with: 9);
        }

        static int[] Holder(OrganicStructure m) => new[] { m.Bonds.Where(b => m.Atoms[b.a].El == "O" && m.Atoms[b.b].El == "C" || m.Atoms[b.b].El == "O" && m.Atoms[b.a].El == "C").Select(b => m.Atoms[b.a].El == "C" ? b.a : b.b).First() };
        /// <summary>Halogen atoms and methyl groups beside the main chain.</summary>
        static int[] Sides(OrganicStructure m) => Enumerable.Range(0, m.Atoms.Count).Where(i => !m.Atoms[i].Main && m.Atoms[i].El != "H").ToArray();
        /// <summary>The carbon atoms and the C=O group that an ester gets from its acid.</summary>
        static int[] AcidPart(OrganicStructure m) { int o = Enumerable.Range(0, m.Atoms.Count).First(i => m.Atoms[i].El == "O" && m.Atoms[i].Main); return Enumerable.Range(0, m.Atoms.Count).Where(i => m.Atoms[i].El != "H" && (i < o)).ToArray(); }
    }
}
