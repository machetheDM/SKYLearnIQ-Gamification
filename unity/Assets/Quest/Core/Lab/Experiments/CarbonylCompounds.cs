using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An alkane, an aldehyde, a ketone and an alcohol with almost the same molar mass: functional groups, isomers, boiling points and vapour pressure.</summary>
    public class CarbonylCompounds : OrganicProblem
    {
        const int Alkane = 0, Aldehyde = 1, Ketone = 2, Alcohol = 3;
        class Set { public (string code, string name, string condensed)[] Compounds; public int[] Boiling; public double Ketone, Alcohol; public (string, string, string)[] Wrong; }
        /// <summary>
        /// Boiling points in °C at 101,3 kPa: CRC Handbook and NIST WebBook. Vapour pressures of the ketone and the alcohol at 25 °C in kPa: Poling,
        /// McGarry and Perry. All are tables in the Python package "chemicals".
        /// </summary>
        static readonly Set[] sets =
        {
            new Set { Compounds = new[] { ("CCCCC", "pentane", "CH3CH2CH2CH2CH3"), ("CCCC(=O)", "butanal", "CH3CH2CH2CHO"), ("CC(=O)CC", "butan-2-one", "CH3COCH2CH3"), ("CCCCO", "butan-1-ol", "CH3CH2CH2CH2OH") }, Boiling = new[] { 36, 75, 80, 118 }, Ketone = 12.1, Alcohol = 0.91, Wrong = new[] { ("butanal", "aldehyde-for-ketone", "In an aldehyde, the C atom of C=O is at the end of the chain."), ("butan-3-one", "numbered-from-wrong-end", "Number the chain from the end that is nearer to C=O."), ("propan-2-one", "carbonyl-carbon-forgotten", "The C atom of C=O is part of the chain. Count it too.") } },
            new Set { Compounds = new[] { ("CCCCCC", "hexane", "CH3CH2CH2CH2CH2CH3"), ("CCCCC(=O)", "pentanal", "CH3CH2CH2CH2CHO"), ("CC(=O)CCC", "pentan-2-one", "CH3COCH2CH2CH3"), ("CCCCCO", "pentan-1-ol", "CH3CH2CH2CH2CH2OH") }, Boiling = new[] { 69, 103, 102, 138 }, Ketone = 4.7, Alcohol = 0.3, Wrong = new[] { ("pentanal", "aldehyde-for-ketone", "In an aldehyde, the C atom of C=O is at the end of the chain."), ("pentan-4-one", "numbered-from-wrong-end", "Number the chain from the end that is nearer to C=O."), ("butan-2-one", "carbonyl-carbon-forgotten", "The C atom of C=O is part of the chain. Count it too.") } },
            new Set { Compounds = new[] { ("CCCCCCC", "heptane", "CH3CH2CH2CH2CH2CH2CH3"), ("CCCCCC(=O)", "hexanal", "CH3CH2CH2CH2CH2CHO"), ("CC(=O)CCCC", "hexan-2-one", "CH3COCH2CH2CH2CH3"), ("CCCCCCO", "hexan-1-ol", "CH3CH2CH2CH2CH2CH2OH") }, Boiling = new[] { 98, 129, 128, 157 }, Ketone = 1.5, Alcohol = 0.1, Wrong = new[] { ("hexanal", "aldehyde-for-ketone", "In an aldehyde, the C atom of C=O is at the end of the chain."), ("hexan-5-one", "numbered-from-wrong-end", "Number the chain from the end that is nearer to C=O."), ("pentan-2-one", "carbonyl-carbon-forgotten", "The C atom of C=O is part of the chain. Count it too.") } }
        };
        static readonly string[] letters = { "A", "B", "C", "D" };

        Set set; OrganicStructure[] all; int[] order;                       // order[row] is the kind of compound with that letter
        LabChoice compound, look; OrganicModel model; OrganicPage page; OrganicPair pair; Shape rim, card, row, shelf; Shape[] glass, liquid, stoppers; Sign title, key; Sign[] legend, under, over; OrganicForce[] samples;
        double apart; bool pulled, glow; (int, int, bool) shown = (-1, 0, false); Question group, ketone, name, isomers, vapour;

        public override string Id => "exam-organic-carbonyl";
        public override string Title => "Aldehydes and ketones: the C=O group";
        public override string Aim => "Identify aldehydes and ketones, and explain their boiling points and vapour pressures with intermolecular forces.";
        public override string[] Problem => new[]
        {
            "A laboratory buys four liquids for its store: compounds A, B, C and D. None of the molecules has a branched chain. They belong to four different homologous series.",
            "The table in the scene gives the condensed structural formula, the molar mass and the boiling point of each compound. The boiling points were measured at the same air pressure.",
            "Look at one molecule, or at the forces between two molecules. Then use the table to answer the questions."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 3", "NSC November 2023 P2, question 3", "NSC May/June 2021 P2, question 3", "NSC November 2020 P2, question 3", "NSC February/March 2018 P2, question 3", "NSC November 2015 P2, question 4" };
        public override string Model => "Two molecules stand for a whole liquid. In a real liquid each molecule has many neighbours, and London forces act between all of them, also when the scene only shows the lines between the functional groups. In the flasks, the numbers of dots are in the same ratio as the two vapour pressures.";
        public override string[] DataSheet => new[] { "Black: C. White: H. Red: O.", "Blue lines: hydrogen bonds. Violet lines: dipole-dipole forces. Orange lines: London forces." };

        string Letter(int kind) => letters[Array.IndexOf(order, kind)];
        int Kind_ => order[compound.Index];

        protected override void Build()
        {
            set = sets[Random.Next(sets.Length)]; order = Enumerable.Range(0, 4).OrderBy(_ => Random.Next()).ToArray(); all = set.Compounds.Select(c => new OrganicStructure(c.code, c.name, c.condensed)).ToArray();
            Scene.Room = ""; Scene.Look(0, 3.8, 0, 15.6, 0, 4); OrganicArt.Card(Scene, 0, 0.72, 0, 10.4, 2.95);
            row = Scene.Shape("DBEAFE", 1, true); row.Panel(10.1, 0.5); double[] at = { -4.3, -1.35, 2.05, 4.1 }; string[] head = { "Compound", "Formula", "M (g·mol⁻¹)", "Boiling point (°C)" };
            for (int k = 0; k < 4; k++) Scene.Label(head[k], at[k], 1.92, -0.1, 0.22, "475569");
            for (int i = 0; i < 4; i++) { var m = all[order[i]]; string[] cells = { letters[i], m.Condensed, Num(m.Mass), set.Boiling[order[i]].ToString() }; for (int k = 0; k < 4; k++) Scene.Label(cells[k], at[k], Row(i), -0.1, 0.27); }

            rim = Scene.Shape("94A3B8", 1, true); rim.Panel(10.5, 1.95).At = new V3(0, 3.42, 0.03); card = Scene.Shape("FFFFFF", 1, true); card.Panel(10.4, 1.85).At = new V3(0, 3.42, 0);
            model = new OrganicModel(Scene, 1); page = new OrganicPage(Scene); pair = new OrganicPair(Scene, 0.6, 30); title = Scene.Label("", 0, 4.42, -0.3, 0.32, "1D4ED8"); key = Scene.Label("", 0, 8.02, -0.3, 0.32, "1D4ED8");
            var forces = new[] { (OrganicPair.Hydrogen, "Hydrogen bond"), (OrganicPair.Dipole, "Dipole-dipole"), (OrganicPair.London, "London force") };
            samples = forces.Select(f => new OrganicForce(Scene, f.Item1, 0.05)).ToArray(); legend = forces.Select((f, i) => Scene.Label(f.Item2, -2.95 + 3.4 * i, 2.58, -0.1, 0.27, f.Item1)).ToArray();

            // Two closed flasks: the ketone and the alcohol.
            shelf = Scene.Shape("94A3B8"); shelf.Spin(new[] { (0.0, 0.0), (1.9, 0.0), (1.9, 0.1), (0.0, 0.1) }, 28); shelf.At = new V3(0, 3.0, 0); shelf.Scale = new V3(2.55, 1, 0.9);
            glass = new Shape[2]; liquid = new Shape[2]; stoppers = new Shape[2];
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -2.4 : 2.4; glass[i] = Scene.Shape("BFDBFE", 0.3); glass[i].Spin(new[] { (0.0, 0.0), (1.6, 0.0), (1.65, 0.15), (0.5, 2.75), (0.5, 3.35) }, 28).At = new V3(x, 3.12, 0);
                liquid[i] = Scene.Shape("7DD3FC", 0.75); liquid[i].Spin(new[] { (0.0, 0.0), (1.55, 0.0), (1.59, 0.15), (1.33, 0.75), (0.0, 0.75) }, 28).At = new V3(x, 3.15, 0); stoppers[i] = Scene.Shape("475569"); stoppers[i].Spin(new[] { (0.0, 0.0), (0.44, 0.0), (0.56, 0.55), (0.0, 0.55) }, 20).At = new V3(x, 6.2, 0);
            }
            under = new[] { -2.4, 2.4 }.Select(x => Scene.Label("", x, 2.62, -1.2, 0.3)).ToArray(); over = new[] { -2.4, 2.4 }.Select(x => Scene.Label("", x, 7.25, -0.3, 0.3, "1D4ED8")).ToArray();

            compound = Choice("compound", "Compound", letters, () => { pulled = glow = false; Say(); }); look = Choice("look", "Look at", new[] { "One molecule", "Two molecules", "Closed flasks" }, () => { pulled = glow = false; Say(); }); compound.Visible = () => look.Index < 2;
            var pull = Button("pull", "", () => { pulled = !pulled; Message = pulled ? "This happens when the liquid boils. The bonds inside each molecule are still there." : "The molecules are together again, as in the liquid."; }, true); pull.Text = () => pulled ? "Put the molecules together" : "Pull the molecules apart"; pull.Visible = () => look.Index == 1;
            Ask(); Say();
        }
        static double Row(int i) => 1.38 - 0.53 * i;

        void Say() => Message = look.Index == 0 ? $"This is one molecule of compound {letters[compound.Index]}. Find its functional group." : look.Index == 1 ? $"These are two molecules of compound {letters[compound.Index]}. Which lines are between them?"
            : vapour.Closed ? "Both flasks are at 25 °C. Compare the vapour above the two liquids." : $"Each flask is closed and at 25 °C. The vapour appears after question {vapour.Number}.";

        protected override void Pose(double dt)
        {
            clock += dt; int view = look.Index, kind = Kind_; var m = all[kind]; bool light = glow || Known(kind); var now = (view, kind, light);
            if (now != shown)
            {
                if (view != shown.Item1 || kind != shown.Item2) apart = 0; shown = now;
                if (view == 0) { page.Show(m, new V3(0, 3.3, -0.02), 10, 1.55, 0.7, light ? m.Group : new int[0]); model.Show(m, null, light ? m.Group : new int[0]); }
                if (view == 1) { if (kind == Alkane) pair.Chains(m); else pair.Groups(m); }
            }
            bool one = view == 0, two = view == 1, flasks = view == 2; page.Visible = model.Visible = rim.Visible = card.Visible = one; pair.Visible = two;
            row.At = new V3(0, Row(compound.Index), -0.01); row.Visible = !flasks;
            title.Text = one ? $"Compound {letters[compound.Index]}{(Named(kind) ? ": " + m.Name : "")}" : ""; key.Text = two ? $"Two molecules of compound {letters[compound.Index]}" : "";
            if (one) model.Put(new V3(0, 6.45, 0), Rock(28, -10), Math.Min(0.85, Math.Min(9.6 / (m.Long + 1), 3.4 / (m.Tall + 0.7))));
            apart = Ease(apart, pulled ? 4 : 0, 2, dt); if (pulled && apart > 3.95) apart = 4;
            if (two)
            {
                double wide = kind == Alkane ? 0 : 4.5, size = Math.Min(1.05, Math.Min(9.8 / ((pair.Width + 0.8) * 0.6), 4.4 / (pair.Height * 0.6))), small = Math.Min(size, Math.Min(9.8 / ((pair.Width + wide + 0.8) * 0.6), 4.4 / ((pair.Height + (kind == Alcohol ? 1 : 4)) * 0.6)));
                pair.Put(new V3(0, 5.25, 0), Rock(18, -8), size + (small - size) * apart / 4, apart, 0.06, clock);
            }
            for (int i = 0; i < 3; i++) { legend[i].Visible = two; double x = -4.5 + 3.4 * i; if (two) samples[i].Show(new V3(x, 2.58, 0), new V3(x + 0.6, 2.58, 0)); else samples[i].Hide(); }
            shelf.Visible = flasks; bool open = flasks && vapour.Closed; Scene.Dots.Clear();
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -2.4 : 2.4, p = i == 0 ? set.Ketone : set.Alcohol; glass[i].Visible = liquid[i].Visible = stoppers[i].Visible = flasks; under[i].Text = flasks ? "Compound " + Letter(i == 0 ? Ketone : Alcohol) : ""; over[i].Text = !flasks ? "" : open ? $"Vapour pressure: {Num(p, 2)} kPa" : "Vapour pressure: ?";
                if (open) OrganicGas.Fill(Scene.Dots, new V3(x - 0.6, 4.05, -0.55), new V3(x + 0.6, 5.35, 0.55), Count(p), clock, 0.075, "0369A1", 0.8, 70 * i);
            }
        }
        /// <summary>Sixty dots for the ketone, and as many for the alcohol as its vapour pressure asks for.</summary>
        int Count(double p) => (int)Math.Round(60 * p / set.Ketone);
        bool Known(int kind) => kind == Aldehyde ? group.Closed : kind == Ketone && ketone.Closed;
        bool Named(int kind) => kind == Ketone && name.Closed;

        Action At(int view, int kind, string say, bool open = false, bool lit = false) => () => { look.Index = view; compound.Index = Array.IndexOf(order, kind); pulled = open; glow = lit; Message = say; };

        void Ask()
        {
            string a = Letter(Alkane), d = Letter(Aldehyde), k = Letter(Ketone), o = Letter(Alcohol); int[] t = set.Boiling; string Dg(int kind) => t[kind] + " °C"; string Pair_(string x, string y) => string.CompareOrdinal(x, y) < 0 ? $"{x} and {y}" : $"{y} and {x}";
            Pick("1.1", "Define a functional group", 2, "Define the term functional group.", "The functional group decides how all the compounds of one homologous series behave.", "A bond, or an atom, or a group of atoms that determines the physical and chemical properties of a group of organic compounds",
                ("A series of similar compounds in which each member differs from the next by a CH₂ group", "homologous-for-functional", "That defines a homologous series."), ("A group of compounds with the same molecular formula, but different structural formulae", "isomer-for-functional", "That defines structural isomers."), ("A group of C and H atoms that is bonded to the main chain of a molecule", "alkyl-for-functional", "That describes an alkyl group, such as methyl."));

            group = Pick("1.2", "Functional group of an aldehyde", 1, $"Write down the NAME of the functional group of compound {d}.", "The C atom of C=O is at the end of the chain and holds an H atom. This is the formyl group, –CHO, of the aldehydes.", "Formyl group",
                ("Carbonyl group", "carbonyl-for-formyl", "That name is for C=O between two C atoms. Is there an H atom on this C atom?"), ("Hydroxyl group", "hydroxyl-for-formyl", "A hydroxyl group is –OH. Is the H atom bonded to O or to C?"), ("Carboxyl group", "carboxyl-for-formyl", "A carboxyl group is –COOH. How many O atoms do you see?"));
            group.Show = At(0, Aldehyde, "Find the O atom. Which atoms are bonded to the C atom of the double bond?"); group.Prove = At(0, Aldehyde, "The formyl group glows. It is at the end of the chain, and its C atom holds an H atom.", false, true);

            ketone = InOrder("1.3", "Recognise a ketone", 1, "Which compound (A, B, C or D) is a KETONE?", $"In {k}, the carbonyl group is bonded to two C atoms.", letters, Array.IndexOf(order, Ketone),
                (Array.IndexOf(order, Aldehyde), "aldehyde-for-ketone", "In a ketone, the C atom of C=O is bonded to two other C atoms."), (Array.IndexOf(order, Alcohol), "alcohol-for-ketone", "Does this molecule have a double bond?"), (Array.IndexOf(order, Alkane), "alkane-for-ketone", "Does this molecule have an O atom?"));
            ketone.Show = () => { At(0, order[0], "Look at the four molecules one after the other. In which one is C=O between two C atoms?")(); }; ketone.Prove = At(0, Ketone, "The carbonyl group glows. It is between two C atoms.", false, true);

            name = Pick("1.4", "Name a ketone", 2, $"Write down the IUPAC name of the ketone.", "The C atom of C=O is part of the chain, and it gets the lowest number.", all[Ketone].Name, set.Wrong[0], set.Wrong[1], set.Wrong[2]);
            name.Show = At(0, Ketone, "Count all the C atoms. Then number the chain from the end that is nearer to the O atom.", false, false); name.Prove = At(0, Ketone, $"From the nearer end, C=O is at C2: {all[Ketone].Name}.", false, true);

            isomers = Pick("1.5", "Functional isomers", 2, "Which TWO compounds are FUNCTIONAL ISOMERS? Give a reason.", $"Both are {all[Ketone].Formula}. {d} has a formyl group, and {k} has a carbonyl group between two C atoms.",
                $"{Pair_(d, k)}: they have the same molecular formula, but different functional groups", ($"{Pair_(k, o)}: they have the same number of C atoms, but different functional groups", "formula-not-checked", "Count the H atoms in both molecules too."), ($"{Pair_(a, d)}: they have the same molar mass, but different functional groups", "same-mass-for-isomers", "Isomers must have the same atoms. Does each of these molecules have an O atom?"), ($"{Pair_(d, k)}: they have the same functional group on different C atoms", "positional-for-functional", "Aldehydes and ketones are two different homologous series."));
            isomers.Show = At(0, Aldehyde, "Count the C, H and O atoms of each molecule. Which two have the same numbers?"); isomers.Prove = At(0, Ketone, $"Compounds {Pair_(d, k)} are both {all[Ketone].Formula}, but they are joined in different ways.", false, true);

            Pick("1.6", "Fair comparison", 1, "Why are compounds with almost the same molar mass used to compare the effect of the functional group?", "London forces depend on the size of the molecules. When the size is almost the same, only the functional group makes the difference.", "The London forces are then about equally strong in all four",
                ("The compounds then all have the same boiling point", "", ""), ("The compounds are then all isomers of each other", "same-mass-for-isomers", "Isomers need the same molecular formula, not only about the same molar mass."), ("The compounds then all have the same functional group", "variables-confused", "The functional group is the independent variable. It changes."));

            var low = Pick("1.7", "Ketone and alkane: explain the boiling points", 3, $"Explain why the boiling point of {k} ({Dg(Ketone)}) is higher than the boiling point of {a} ({Dg(Alkane)}). Refer to the TYPES of intermolecular forces.", "Name the forces in each compound, compare their strength, and then compare the energy.",
                $"{a} has only London forces. {k} has dipole-dipole forces in addition to London forces. The forces in {k} are stronger, so more energy is needed to overcome them.",
                ($"{a} has only London forces. {k} has hydrogen bonds in addition to London forces. The forces in {k} are stronger, so more energy is needed to overcome them.", "ketone-hydrogen-bond", "Is there an H atom that is bonded to the O atom of the ketone?"),
                ($"{a} has only single bonds. {k} has a double bond, which is stronger. More energy is needed to break it.", "covalent-bonds-break", "Do bonds inside a molecule break when a liquid boils?"),
                ($"{a} has only London forces. {k} has dipole-dipole forces in addition to London forces. The forces in {k} are weaker, so more energy is needed to overcome them.", "force-strength-reversed", "Weaker forces need less energy."));
            low.Show = At(1, Ketone, $"Look at the lines between the C=O groups. Then choose compound {a}, and compare."); low.Prove = At(1, Ketone, "The C=O groups of two molecules attract each other. An alkane has no such group.");

            var high = Pick("1.8", "Ketone and alcohol: explain the boiling points", 3, $"Explain why the boiling point of {k} ({Dg(Ketone)}) is lower than the boiling point of {o} ({Dg(Alcohol)}). Refer to the TYPES of intermolecular forces.", "Name the strongest force in each compound, compare their strength, and then compare the energy. An aldehyde has the same types of forces as a ketone.",
                $"{k} has dipole-dipole forces between its molecules, and {o} has hydrogen bonds. Dipole-dipole forces are weaker than hydrogen bonds, so less energy is needed to overcome them.",
                ($"{k} has only London forces between its molecules, and {o} has hydrogen bonds. London forces are weaker than hydrogen bonds, so less energy is needed to overcome them.", "carbonyl-only-london", "The C=O group is polar. Which force acts between polar groups?"),
                ($"Both have hydrogen bonds, but {k} has only one site for them. Its forces are weaker, so less energy is needed to overcome them.", "ketone-hydrogen-bond", "For a hydrogen bond between its own molecules, an H atom must be bonded to the O atom."),
                ($"The molecules of {k} are much smaller than those of {o}. Its forces are weaker, so less energy is needed to overcome them.", "molar-mass-ignored", "Compare the molar masses in the table."));
            high.Show = At(1, Alcohol, $"Blue lines are hydrogen bonds. Then choose compound {k}, and compare."); high.Prove = At(1, Alcohol, "The H atom of –OH makes a hydrogen bond with the O atom of the other molecule. A ketone has no –OH group.");

            Pick("1.9", "Define vapour pressure", 2, "Define the term vapour pressure.", "Two parts earn marks: equilibrium between the vapour and its liquid, and a closed system.", "The pressure exerted by a vapour at equilibrium with its liquid in a closed system",
                ("The pressure exerted by a vapour above its liquid in an open container", "closed-system-forgotten", "In an open container the vapour escapes, so equilibrium is not reached."), ("The temperature at which a vapour is at equilibrium with its liquid", "temperature-for-pressure", "Is vapour pressure a temperature or a pressure?"), ("The air pressure at which a liquid starts to boil in a closed system", "boiling-for-vapour-pressure", "A liquid also has a vapour pressure when it does not boil."));

            vapour = Pick("1.10", "Compare vapour pressures", 2, $"Which compound has the higher vapour pressure at 25 °C: {k} or {o}? Give a reason.", $"{k} has the lower boiling point, so its molecules leave the liquid more easily.", $"{k}: its intermolecular forces are weaker, so more molecules leave the liquid",
                ($"{o}: its boiling point is higher, so more molecules leave the liquid", "vapour-pressure-reversed", "Does a high boiling point mean that molecules leave the liquid easily?"), ($"{o}: its intermolecular forces are stronger, so the pressure is higher", "vapour-pressure-reversed", "Do strong forces make it easier or harder for molecules to leave the liquid?"), ($"{k}: its intermolecular forces are stronger, so more molecules leave the liquid", "force-strength-reversed", "Compare the boiling points again. Which compound has the stronger forces?"));
            vapour.Show = At(1, Ketone, $"Pull the molecules apart. Then do the same with compound {o}. Which molecules leave the liquid more easily?"); vapour.Prove = At(2, Ketone, $"Flask {k} has much more vapour: {Num(set.Ketone, 2)} kPa, against {Num(set.Alcohol, 2)} kPa for {o}.");
        }
    }
}
