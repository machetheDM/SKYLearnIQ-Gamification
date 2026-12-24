using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An acid and an ester with the same molecular formula. The learner works out the formula, and then which bottle holds which.</summary>
    public class OrganicBottles : OrganicProblem
    {
        class Set { public string Acid, Ester, Empirical, Other; public double AcidPressure, EsterPressure; public (string, string, string)[] Wrong; }
        // Vapour pressures at 25 °C in kPa. Checked against Poling and Perry (tables in the Python package "chemicals").
        static readonly Set[] sets =
        {
            new Set { Acid = "propanoic acid", Ester = "methyl ethanoate", Other = "ethyl methanoate", Empirical = "C3H6O2", AcidPressure = 0.47, EsterPressure = 28.8, Wrong = new[] { ("C2H3O", "ratio-rounded", "The ratio of C to O is 1,5 to 1. Multiply to get whole numbers. Don't round 1,5."), ("C6HO5", "mass-ratio", "That is the ratio of the masses. First divide each mass by the molar mass."), ("CH2O", "ratio-rounded", "The ratio of C to O is 1,5 to 1. Multiply to get whole numbers. Don't round 1,5.") } },
            new Set { Acid = "butanoic acid", Ester = "methyl propanoate", Other = "propyl methanoate", Empirical = "C2H4O", AcidPressure = 0.10, EsterPressure = 11.3, Wrong = new[] { ("C4H8O2", "molecular-for-empirical", "Divide by the largest whole number that goes into all three."), ("C6HO4", "mass-ratio", "That is the ratio of the masses. First divide each mass by the molar mass."), ("CH2O", "ratio-rounded", "Divide each amount by the smallest amount. The ratio of C to O is 2 to 1.") } },
            new Set { Acid = "pentanoic acid", Ester = "methyl butanoate", Other = "butyl methanoate", Empirical = "C5H10O2", AcidPressure = 0.026, EsterPressure = 4.3, Wrong = new[] { ("C3H5O", "ratio-rounded", "The ratio of C to O is 2,5 to 1. Multiply to get whole numbers. Don't round 2,5."), ("C6HO3", "mass-ratio", "That is the ratio of the masses. First divide each mass by the molar mass."), ("C2H5O", "ratio-rounded", "The ratio of C to O is 2,5 to 1. Multiply to get whole numbers. Don't round 2,5.") } }
        };
        static readonly (string el, double mass, string colour)[] elements = { ("C", 12, "374151"), ("H", 1, "94A3B8"), ("O", 16, "DC2626") };
        static readonly double[] xs = { -2.6, 2.6 };

        Set set; OrganicStructure acid, ester; int acidIn; LabChoice look; OrganicPair[] pairs; OrganicPage[] pages; Shape[] bars; Sign[] amounts, tops, letters; double grow; int bar;
        Question moles, empirical, molecular, which; Shape mat, rim; Sign pageHint;

        public override string Id => "exam-organic-bottles";
        public override string Title => "Two bottles, one formula";
        public override string Aim => "Work out a molecular formula. Then use vapour pressures to decide which bottle holds the acid.";
        double Share(int i) => 100 * elements[i].mass * acid.Count(elements[i].el) / acid.Mass;
        string Pressure(int bottle) => Num(bottle == acidIn ? set.AcidPressure : set.EsterPressure, 3) + " kPa";
        public override string[] Problem => new[]
        {
            "Two bottles, P and Q, each hold a pure liquid. One liquid is an unbranched carboxylic acid. The other is an ester that was made from methanol. The labels are lost.",
            $"Both compounds have the same composition by mass: {Num(Share(0), 2)}% carbon, {Num(Share(1), 2)}% hydrogen and {Num(Share(2), 2)}% oxygen. Both have a molar mass of {Num(acid.Mass)} g·mol⁻¹.",
            $"The vapour pressures at 25 °C are {Pressure(0)} for P and {Pressure(1)} for Q."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 3", "NSC May/June 2023 P2, question 2.4", "NSC November 2022 P2, question 2.3", "NSC November 2018 P2, question 2" };
        public override string Model => "The dots show the vapour above each liquid: about one dot for each 0,7 kPa, and at least one dot. The two molecules lie at real distances from each other, but a real liquid has many molecules that keep moving.";
        public override string[] DataSheet => new[] { "Molar masses: C 12, H 1, O 16 g·mol⁻¹", "n = m ÷ M" };

        protected override void Build()
        {
            set = sets[Random.Next(3)]; acid = OrganicNames.Get(set.Acid); ester = OrganicNames.Get(set.Ester); acidIn = Random.Next(2);
            Scene.Room = ""; Scene.Look(0, 3.8, 0, 15.6, 0, 4); rim = Scene.Shape("94A3B8", 1, true); rim.Panel(10.3, 2.1).At = new V3(0, 3.3, 0.03); mat = Scene.Shape("FFFFFF", 1, true); mat.Panel(10.2, 2).At = new V3(0, 3.3, 0);
            pairs = xs.Select(_ => new OrganicPair(Scene, 0.45, 2)).ToArray(); pages = xs.Select(_ => new OrganicPage(Scene)).ToArray();
            tops = xs.Select(x => Scene.Label("", x, 4.55, -0.3, 0.28)).ToArray(); letters = xs.Select((x, i) => Scene.Label(i == 0 ? "P" : "Q", x, -0.2, -1.3, 0.36)).ToArray();
            pairs[0].Groups(acid); pairs[1].Groups(ester); pages[0].Show(acid, new V3(xs[0], 3.3, -0.02), 4.8, 1.9, 0.62, acid.Group); pages[1].Show(ester, new V3(xs[1], 3.3, -0.02), 4.8, 1.9, 0.62, ester.Group);
            for (int i = 0; i < 2; i++)
            {
                var glass = Scene.Shape("BFDBFE", 0.3); glass.Spin(new[] { (0.0, 0.0), (1.5, 0.0), (1.5, 1.65) }).At = new V3(xs[i], 0.05, 0); var liquid = Scene.Shape("7DD3FC", 0.75); liquid.Spin(new[] { (0.0, 0.0), (1.44, 0.0), (1.44, 0.5), (0.0, 0.5) }).At = new V3(xs[i], 0.08, 0);
                var lid = Scene.Shape("64748B"); lid.Spin(new[] { (0.0, 0.0), (1.56, 0.0), (1.56, 0.13), (0.0, 0.13) }).At = new V3(xs[i], 1.7, 0);
            }
            bars = elements.Select((e, i) => { var s = Scene.Shape(e.colour); s.Spin(new[] { (0.0, 0.0), (0.75, 0.0), (0.75, 1.0), (0.0, 1.0) }); s.At = new V3(-3 + 3 * i, 2.8, 0); return s; }).ToArray();
            amounts = elements.Select((e, i) => Scene.Label("", -3 + 3 * i, 2.4, -0.8, 0.27)).ToArray(); pageHint = Scene.Label("", 0, 7.7, -0.3, 0.32, "1D4ED8");
            look = Choice("look", "Look at", new[] { "100 g of P", "The molecules" }, () => { bar = 0; Say(); });
            Ask(); Say();
        }
        void Say() => Message = look.Index == 0 ? "The bars show the mass of each element in 100 g of compound P." : molecular.Closed ? "These are the acid and the ester. Compare the lines between their molecules, and then the vapour in the bottles." : $"Answer question {molecular.Number} first. Then you can see the molecules.";

        protected override void Pose(double dt)
        {
            clock += dt; bool mol = look.Index == 1 && molecular.Closed, mass = look.Index == 0; grow = Ease(grow, bar, 3, dt); if (Math.Abs(grow - bar) < 0.005) grow = bar;
            for (int i = 0; i < 2; i++)
            {
                pairs[i].Visible = mol; pages[i].Visible = mol; tops[i].Visible = mol; string series = i == 0 ? "Carboxylic acid" : "Ester"; tops[i].Text = which.Closed ? $"{((i == 0) == (acidIn == 0) ? "P" : "Q")}: {(i == 0 ? acid : ester).Name}" : series;
                if (mol) pairs[i].Put(new V3(xs[i], 6.3, 0), Rock(18, -8), Math.Min(1.1, Math.Min(4.7 / (pairs[i].Width * 0.45), 2.8 / (pairs[i].Height * 0.45))), 0, 0.05, clock);
            }
            mat.Visible = rim.Visible = mol;
            // Bars: first the mass, and later the amount in mole. Both fill the same height at most.
            double most = Enumerable.Range(0, 3).Max(k => Share(k) / elements[k].mass);
            for (int i = 0; i < 3; i++)
            {
                double n = Share(i) / elements[i].mass, h = 0.05 + 4.2 * (Share(i) / 60 * (1 - grow) + n / most * grow); bars[i].Visible = amounts[i].Visible = mass; bars[i].Scale = new V3(1, h, 1);
                bool done = bar == 1 && empirical.Closed; amounts[i].Text = done ? $"{elements[i].el}: {Num(n, 2)} mol" : $"{elements[i].el}: {Num(Share(i), 2)} g";
            }
            pageHint.Visible = mass; pageHint.Text = bar == 1 && empirical.Closed ? "Amount of each element" : "Mass of each element in 100 g";
            Scene.Dots.Clear(); for (int i = 0; i < 2; i++) { int n = Math.Max(1, (int)Math.Round((i == acidIn ? set.AcidPressure : set.EsterPressure) / 0.7)); OrganicGas.Fill(Scene.Dots, new V3(xs[i] - 1, 0.75, -0.9), new V3(xs[i] + 1, 1.55, 0.9), n, clock, 0.065, "0369A1", 1, 60 * i); }
        }

        Action At(int what, int show, string say) => () => { look.Index = what; bar = show; Message = what == 1 && !molecular.Closed ? $"Answer question {molecular.Number} first. Then you can see the molecules." : say; };

        void Ask()
        {
            string A = "PQ"[acidIn].ToString(), E = "PQ"[1 - acidIn].ToString(); double n = Share(0) / 12, o = Share(2) / 16, h = Share(1);
            moles = new Question
            {
                Number = "1.1", Concept = "Amount of an element in a compound", Marks = 2, Ask = "Calculate the amount of carbon atoms, in mole, in 100 g of compound P.", Unit = "mol", Answer = () => n, Within = 0.02,
                Working = () => new[] { $"In 100 g of P: m(C) = {Num(Share(0), 2)} g", $"n = m ÷ M = {Num(Share(0), 2)} ÷ 12 = {Num(n, 2)} mol" }, Why = "A percentage by mass gives the mass in 100 g. Divide it by the molar mass of the element.",
                Show = At(0, 0, "Read the mass of carbon from the scene. The molar mass of carbon is on the data sheet."), Prove = At(0, 0, "This mass of carbon, divided by 12 g·mol⁻¹, gives the amount.")
            };
            moles.Slips.Add(new Slip { Value = () => Share(0), Code = "mass-for-moles", Help = "That is the mass in gram. Divide by the molar mass." }); moles.Slips.Add(new Slip { Value = () => Share(0) / acid.Mass, Code = "wrong-molar-mass", Help = "Use the molar mass of carbon, not of the whole compound." }); moles.Slips.Add(new Slip { Value = () => 12 / Share(0), Code = "upside-down", Help = "n = m ÷ M. The mass is on top." });
            Questions.Add(moles);
            empirical = Pick("1.2", "Empirical formula", 3, "Determine the empirical formula of compound P.", $"C : H : O = {Num(n, 2)} : {Num(h, 2)} : {Num(o, 2)}. Divide by the smallest, {Num(o, 2)}: {Num(n / o, 1)} : {Num(h / o, 1)} : 1.{(n / o % 1 > 0.2 && n / o % 1 < 0.8 ? " Multiply by 2 to get whole numbers." : "")} The empirical formula is {F(set.Empirical)}.",
                F(set.Empirical), (F(set.Wrong[0].Item1), set.Wrong[0].Item2, set.Wrong[0].Item3), (F(set.Wrong[1].Item1), set.Wrong[1].Item2, set.Wrong[1].Item3), (F(set.Wrong[2].Item1), set.Wrong[2].Item2, set.Wrong[2].Item3));
            empirical.Show = At(0, 0, "Divide each mass by the molar mass of its element. Then divide all three answers by the smallest one."); empirical.Prove = At(0, 1, "The bars now show amounts in mole. Compare their heights: they are the ratio in the formula.");
            var no = new[] { "C2H4O2", "C3H6O2", "C4H8O2", "C5H10O2", "C6H12O2" }.Where(f => F(f) != acid.Formula).ToArray(); int size = acid.Count("C");
            molecular = Pick("1.3", "Molecular formula", 2, "Determine the molecular formula of the two compounds.", $"The molar mass of {F(set.Empirical)} is {Num(size == 4 ? 44 : acid.Mass)} g·mol⁻¹. {Num(acid.Mass)} ÷ {Num(size == 4 ? 44 : acid.Mass)} = {(size == 4 ? 2 : 1)}, so the molecular formula is {acid.Formula}.",
                acid.Formula, (F(no[size - 3]), "molar-mass-wrong", "Calculate the molar mass of this formula, and compare it with the given molar mass."), (F(no[size - 2]), "molar-mass-wrong", "Calculate the molar mass of this formula, and compare it with the given molar mass."), (size == 4 ? F("C2H4O") : F($"C{size * 2}H{size * 4}O4"), size == 4 ? "empirical-for-molecular" : "molar-mass-wrong", size == 4 ? "The molar mass of the compound is larger than the molar mass of this formula." : "Calculate the molar mass of this formula, and compare it with the given molar mass."));
            molecular.Prove = At(1, 0, $"Count the atoms: each molecule is {acid.Formula}.");
            Pick("1.4", "Define functional isomers", 2, "The two compounds are functional isomers. Define the term functional isomers.", "The atoms are the same, but they are joined in another way, so the compounds belong to different homologous series.",
                "Compounds with the same molecular formula, but different functional groups", ("Compounds with the same molecular formula, but different positions of the functional group", "positional-isomer", "That defines positional isomers."), ("Compounds with the same functional group, but different molecular formulae", "homologous-for-isomers", "Isomers always have the same molecular formula."), ("Compounds with the same molecular formula, but different types of chains", "chain-isomer", "That defines chain isomers."));
            which = Pick("1.5", "Use vapour pressure to identify a compound", 2, "Which bottle holds the carboxylic acid? Give a reason.", $"{A} has the lower vapour pressure, {Pressure(acidIn)}. The strong forces between acid molecules keep them in the liquid.",
                $"{A}, because it has the lower vapour pressure and so the stronger intermolecular forces", ($"{E}, because it has the higher vapour pressure and so the stronger intermolecular forces", "vapour-pressure-reversed", "Do strong forces make it easier or harder for molecules to leave the liquid?"), ($"{A}, because it has the lower vapour pressure and so the weaker intermolecular forces", "force-strength-reversed", "Weak forces let many molecules leave the liquid."), ($"{E}, because an acid always gives more vapour", "vapour-pressure-reversed", "Compare the forces between the molecules."));
            which.Show = At(1, 0, "Compare the forces in the two pairs of molecules. Then compare the vapour in the bottles. Which belong together?"); which.Prove = At(1, 0, $"Bottle {A} has almost no vapour. It holds {set.Acid}.");
            Pick("1.6", "Strongest force between acid molecules", 1, "Name the STRONGEST intermolecular force between the molecules of the acid.", "In the –COOH group an H atom is bonded to an O atom, so it can form a hydrogen bond with an O atom of another molecule.", "Hydrogen bonds", ("Dipole-dipole forces", "dipole-for-hydrogen", "The acid has an H atom that is bonded to an O atom."), ("London forces", "london-for-hydrogen", "All molecules have these forces, but they are not the strongest here."), ("Covalent bonds", "covalent-bonds-break", "Those bonds are inside the molecules."));
            var why = Pick("1.7", "Explain a difference in vapour pressure", 3, "Explain why the vapour pressures of the two compounds are different.", "Name the forces in each compound, compare their strength, and then compare the energy.",
                "Acid molecules have hydrogen bonds, and ester molecules have dipole-dipole forces. The forces between ester molecules are weaker, so less energy is needed to overcome them, and more vapour forms.",
                ("Acid molecules are larger than ester molecules. The forces between ester molecules are weaker, so less energy is needed to overcome them, and more vapour forms.", "mass-of-isomers", "Isomers have the same molar mass."), ("Ester molecules have weaker covalent bonds. Less energy is needed to break them, and more vapour forms.", "covalent-bonds-break", "Do bonds inside a molecule break when a liquid evaporates?"), ("Both compounds have hydrogen bonds, but the ester has only one site. The forces between its molecules are weaker, and more vapour forms.", "ester-hydrogen-bond", "Is any H atom of the ester bonded to an O atom?"));
            why.Show = At(1, 0, "Blue lines are hydrogen bonds, and violet lines are dipole-dipole forces. Which pair is held together more strongly?"); why.Prove = At(1, 0, "The hydrogen bonds of the acid are stronger than the dipole-dipole forces of the ester.");
            var name = Pick("1.8", "Name the ester", 2, "The ester was made from methanol. Write down its IUPAC name.", $"Methanol gives the first part, methyl. The other {acid.Count("C") - 1} carbon atoms come from the acid.",
                set.Ester, (set.Other, "ester-parts-swapped", "Which part of the name comes from the alcohol?"), (new[] { "methyl methanoate", "methyl ethanoate", "methyl propanoate" }[size - 3], "wrong-chain", $"Count all the carbon atoms. The ester has {size}."), (new[] { "methyl propanoate", "methyl butanoate", "methyl pentanoate" }[size - 3], "wrong-chain", $"Count all the carbon atoms. The ester has {size}."));
            name.Prove = At(1, 0, $"The CH₃ group after the O atom comes from methanol. This is {set.Ester}.");
        }
    }
}
