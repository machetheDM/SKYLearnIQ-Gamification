using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Which product forms the most when an atom can join, or leave, at two places? The learner tries both paths.</summary>
    public class OrganicMajor : OrganicDiagram
    {
        class Set { public string P, Stem, Alcohol, S, Minor, MinorCode; public int Degree; }
        static readonly Set[] sets =
        {
            new Set { P = "but-1-ene", Stem = "butane", Alcohol = "butan-2-ol", S = "but-2-ene", Minor = "1-{0}butane", MinorCode = "C({0})CCC", Degree = 1 },
            new Set { P = "pent-1-ene", Stem = "pentane", Alcohol = "pentan-2-ol", S = "pent-2-ene", Minor = "1-{0}pentane", MinorCode = "C({0})CCCC", Degree = 1 },
            new Set { P = "2-methylbut-1-ene", Stem = "2-methylbutane", Alcohol = "2-methylbutan-2-ol", S = "2-methylbut-2-ene", Minor = "1-{0}-2-methylbutane", MinorCode = "C({0})C(C)CC", Degree = 2 }
        };
        Set set; string x, haloalkane, minor; Sign one, other;
        Question terms, nameQ, why, degree, reagent, dehydration, nameS, isomers, direct;

        public override string Id => "exam-organic-major";
        public override string Title => "The major product";
        public override string Aim => "Run a reaction along both possible paths. Decide which product forms the most, and say why.";
        string Acid => x == "Br" ? "hydrogen bromide, HBr" : "hydrogen chloride, HCl";
        public override string[] Problem => new[]
        {
            $"The flow diagram in the scene starts with the alkene {set.P}, compound P. In reaction 1, P reacts with {Acid}. The MAJOR product is haloalkane Q.",
            "In reaction 2, Q is changed to alcohol R. In reaction 3, R is heated with concentrated sulphuric acid. The MAJOR product is alkene S. In reaction 4, Q is changed directly to S.",
            "Reactions 1, 3 and 4 can each follow two paths, A and B. Run both paths in the scene. The scene does not say which product is the major one."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 4.1", "NSC November 2024 P2, question 4", "NSC November 2023 P2, question 4.2", "NSC November 2022 P2, question 4", "NSC May/June 2022 P2, question 4.1", "NSC November 2021 P2, question 4" };
        public override string Model => "The picture shows which bonds break and form, but real reactions happen in several steps. In a real flask both paths happen, and one product forms in a larger amount than the other.";
        public override string[] DataSheet => new[] { "Orange: a bond that breaks. Green: a bond that forms.", "Black: C. White: H. Red: O. " + (x == "Br" ? "Brown: Br." : "Green: Cl.") + " Violet: Na⁺." };

        protected override void Build()
        {
            set = sets[Random.Next(3)]; x = Random.Next(2) == 0 ? "Br" : "Cl"; string halo = x == "Br" ? "bromo" : "chloro";
            haloalkane = set.Degree == 2 ? $"2-{halo}-2-methylbutane" : $"2-{halo}{set.Stem}"; minor = string.Format(set.Minor, halo);
            var p = M(set.P); var q = M(haloalkane); var r = M(set.Alcohol); var s = M(set.S); var u = M(minor, string.Format(set.MinorCode, x)); var ion = I("[" + x + "-]"); var na = I("[Na+]"); var oh = I("[OH-]");
            stages = new[]
            {
                new Stage { From = "P", To = "Q", Before = new[] { p, I("H" + x) }, After = new[] { q }, Other = new[] { u }, Free = () => true, Over = () => $"Reaction 1, path {path.Picked}: H joins C{(path.Index == 0 ? 1 : 2)}" },
                new Stage { From = "Q", To = "R", Before = new[] { q, na, oh }, After = new[] { r, na, ion }, Over = () => reagent.Closed ? "Reaction 2: dilute NaOH, mild heat" : "Reaction 2" },
                new Stage { From = "R", To = "S", Before = new[] { r }, After = new[] { p, I("O") }, Other = new[] { s, I("O") }, Free = () => true, Over = () => $"Reaction 3, path {path.Picked}: H leaves C{(path.Index == 0 ? 1 : 3)}" },
                new Stage { From = "Q", To = "S", Before = new[] { q, na, oh }, After = new[] { p, na, ion, I("O") }, Other = new[] { s, na, ion, I("O") }, Free = () => direct.Closed, Held = () => !direct.Closed, Over = () => (direct.Closed ? "Hot, concentrated NaOH in ethanol" : "Reaction 4") + $", path {path.Picked}: H leaves C{(path.Index == 0 ? 1 : 3)}" }
            };
            map = new OrganicMap(Scene, ("P", -3.35, 0.95, 3.5), ("Q", 2.6, 0.95, 4.2), ("S", -3.35, -0.55, 3.3), ("R", 2.6, -0.55, 3.3));
            map.Arrow("P", "Q", "1", 0, 0.3); map.Arrow("Q", "R", "2", 0.33, 0); map.Arrow("R", "S", "3", 0, 0.3); map.Arrow("Q", "S", "4", -0.1, 0.26);
            Set_(new[] { "A", "B" });
            one = Scene.Label("", 0, 0, 0, 0.23, "7C2D12"); other = Scene.Label("", 0, 0, 0, 0.23, "7C2D12");
            Ask();
            boxes["P"] = (() => set.P, null); boxes["Q"] = (() => haloalkane, nameQ); boxes["R"] = (() => set.Alcohol, reagent); boxes["S"] = (() => set.S, nameS);
            Message = "Press Play to run reaction 1 along path A. Then choose path B, and compare the products.";
        }

        // The number of H atoms on the two C atoms that compete, before the reaction starts.
        protected override void Pose(double dt)
        {
            base.Pose(dt); int i = reaction.Index; bool on = Seen && Moment < 0.1 && i != 1; one.Visible = other.Visible = on; if (!on) return;
            var m = stages[i].Before[0]; int a = 0, b = i == 0 ? 1 : m.Atoms.FindIndex(k => k.El == "C" && k.Main && k != m.Atoms[0] && k != m.Atoms[1]);
            Put(one, m, a, 1); Put(other, m, b, i == 0 ? 2 : 3);
        }
        void Put(Sign s, OrganicStructure m, int atom, int number)
        {
            int h = m.Hydrogens(atom); s.Text = $"C{number}: {(h == 0 ? "no" : h.ToString())} H"; s.Size = 0.23; var at = stage.Page(atom); s.At = new V3(at.X + (reaction.Index > 0 ? 0 : atom == 0 ? -0.42 : 0.42), 2.12, -0.2);
        }

        void Ask()
        {
            string hx = "H" + x, halogen = x == "Br" ? "bromine" : "chlorine"; int n = set.P.Contains("pent") ? 5 : 4;
            terms = PickAll("1.1", "Terms for the first reaction", 2, "Which TWO terms describe reaction 1?", $"The double bond opens, and H and {x} are added to its two C atoms. {hx} is a hydrogen halide, so this addition is called a hydrohalogenation.",
                new[] { "Addition", "Hydrohalogenation" }, ("Substitution", "substitution-for-addition", "Does any atom leave the alkene?"), ("Hydration", "wrong-addition", "In a hydration, water is added."), ("Halogenation", "wrong-addition", $"In a halogenation, a molecule such as {F(x + "2")} is added."));
            terms.Show = () => Go(0, 0, Hold, "One of the two bonds of the double bond breaks. Does an atom leave the alkene?", 0); terms.Prove = () => Go(0, 0, 1, $"The atoms H and {x} are added. Nothing leaves.", 0);
            nameQ = Pick("1.2", "Name the major haloalkane", 2, "Write down the IUPAC name of Q, the MAJOR product of reaction 1.", $"C1 has 2 H atoms and C2 has {(set.Degree == 2 ? "none" : "only 1")}. The H atom joins C1, and the {x} atom joins C2.",
                haloalkane, (minor, "minor-product-chosen", "Compare the H atoms on C1 and C2 before the reaction. To which one does the H atom of " + hx + " go most easily?"), (set.Degree == 2 ? minor.Replace("1-", "3-") : haloalkane.Replace("2-", "1,2-di"), set.Degree == 2 ? "wrong-carbon" : "two-halogens", set.Degree == 2 ? "The halogen atom can only join a C atom of the double bond." : $"One molecule of {hx} has only one {halogen} atom."), (set.Stem, "wrong-addition", $"The {halogen} atom also joins the molecule."));
            nameQ.Show = () => Go(0, 0, 0, "Count the H atoms on C1 and C2. Then run path A and path B. Which one gives the major product?", 0); nameQ.Prove = () => Go(0, 0, 1, $"Path A gives the major product, {haloalkane}. The H atom joins the C atom that has more H atoms.", 0);
            why = Pick("1.3", "Reason for the major addition product", 2, "Why is Q the major product of reaction 1?", "This is the rule for adding HX or H₂O to an alkene: the C atom that already has more H atoms gets another one.",
                "The H atom bonds to the C atom of the double bond that already has the greater number of H atoms", ("The H atom bonds to the C atom of the double bond that has the smaller number of H atoms", "addition-rule-reversed", "Compare Q with compound P. Which C atom has an extra H atom?"), ($"The {halogen} atom always bonds to the first C atom of the chain", "addition-rule-reversed", "Look at the number in the name of Q."), ("The molecule with the longest chain forms most easily", "chain-length-reason", "Both possible products have the same chain."));
            string[] sorts = { "Primary", "Secondary", "Tertiary" }, many = { "one other C atom", "two other C atoms", "three other C atoms" };
            string Sort(int k) => $"{sorts[k]}: the C atom with the {x} atom is bonded to {many[k]}";
            degree = InOrder("1.4", "Kind of haloalkane", 2, "Is Q a primary, secondary or tertiary haloalkane? Choose the answer with the right reason.", $"Start at the C atom that holds the {x} atom. It is bonded to {many[set.Degree]}.", new[] { Sort(0), Sort(1), Sort(2) }, set.Degree,
                (set.Degree == 1 ? 0 : 1, "wrong-carbon", $"Start at the C atom that holds the {x} atom, and count every C atom that it is bonded to."), (set.Degree == 1 ? 2 : 0, "wrong-carbon", $"Count only the C atoms that are bonded to the C atom with the {x} atom."));
            degree.Show = () => Go(1, 0, 0, $"Find the C atom that holds the {x} atom. How many C atoms is it bonded to?");
            reagent = Pick("1.5", "Reagent and condition for a substitution", 2, "Which reagent and condition change Q to alcohol R in reaction 2?", $"A dilute strong base in water, with mild heat, puts an –OH group in the place of the {x} atom. Concentrated base with strong heat takes away H and {x}, and gives an alkene.",
                "Dilute NaOH(aq), with mild heat", ("Concentrated NaOH in ethanol, with strong heat", "conditions-swapped", "Those conditions make a double bond."), ("Concentrated H₂SO₄, with heat", "wrong-reagent", "That reagent takes water away from an alcohol."), ("H₂ gas, with platinum", "wrong-reagent", "That reagent adds hydrogen to an alkene."));
            reagent.Show = () => Go(1, 0, Hold, $"The {x} atom leaves. Which group must take its place to make an alcohol?"); reagent.Prove = () => Go(1, 0, 1, $"The –OH group takes the place of the {x} atom. R is {set.Alcohol}.");
            dehydration = Pick("1.6", "Type of elimination", 1, "Which type of elimination is reaction 3?", "An –OH group and an H atom leave an alcohol, and together they are water.", "Dehydration", ("Dehydrohalogenation", "wrong-elimination", "R has no halogen atom."), ("Dehydrogenation", "wrong-elimination", "Two different pieces leave the alcohol. What do they make?"), ("Hydration", "hydration-for-dehydration", "Hydration adds water."));
            dehydration.Show = () => Go(2, 0, Hold, "Two pieces leave the alcohol. What do they make together?", 0);
            string low = OrganicNames.Condensed(set.S), high = OrganicNames.Condensed(set.P); string twoBonds = n == 5 ? "CH₃CH=C=CHCH₃" : set.Degree == 2 ? "CH₃CH(CH₃)CH=CH₂" : "CH₂=CHCH=CH₂";
            nameS = Pick("1.7", "Structure of the major alkene", 2, "Choose the condensed structural formula of S, the MAJOR product of reaction 3.", $"C1 has 3 H atoms and C3 has 2. The H atom leaves C3, the C atom with fewer H atoms, so the double bond is between C2 and C3. S is {set.S}.",
                low, (high, "minor-product-chosen", "Compare the H atoms on C1 and C3 of the alcohol. From which one does an H atom leave to give the major product?"), (twoBonds, set.Degree == 2 ? "wrong-carbon" : "two-double-bonds", set.Degree == 2 ? "One C atom of the double bond must be the C atom that held the –OH group." : "One molecule of water leaves, so one double bond forms."), (OrganicNames.Condensed(set.Stem), "alkane-for-alkene", "A double bond forms when water leaves."));
            nameS.Show = () => Go(2, 0, 0, "Count the H atoms on C1 and C3. They are the neighbours of the C atom that holds the –OH group. Then run both paths.", 0); nameS.Prove = () => Go(2, 0, 1, $"Path B gives the major product, {set.S}. The H atom leaves the C atom that has fewer H atoms.", 1);
            isomers = Pick("1.8", "Define positional isomers", 2, "P and S are positional isomers. Define the term positional isomers.", $"{set.P} and {set.S} have the same atoms and the same chain, but the double bond is in another position.",
                "Compounds with the same molecular formula, but different positions of the side chain, substituents or functional groups on the parent chain", ("Compounds with the same molecular formula, but different types of chains", "chain-isomer", "That defines chain isomers."), ("Compounds with the same molecular formula, but different functional groups", "functional-isomer", "That defines functional isomers."), ("Compounds with the same general formula, but different numbers of C atoms", "homologous-for-isomers", "Isomers always have the same molecular formula."));
            direct = Pick("1.9", "Reagent and name for an elimination", 2, "Which conditions does reaction 4 need, and what is this type of elimination called?", $"A concentrated strong base in ethanol, with strong heat, takes H and {x} away from a haloalkane. The name says what leaves: hydrogen and a halogen.",
                "Concentrated NaOH in ethanol, with strong heat: dehydrohalogenation", ("Dilute NaOH in water, with mild heat: hydrolysis", "conditions-swapped", "Those conditions give an alcohol. S is an alkene."), ("Concentrated H₂SO₄, with heat: dehydration", "wrong-elimination", "Water leaves an alcohol. Q is a haloalkane."), ("Concentrated NaOH in ethanol, with strong heat: dehydration", "wrong-elimination", "Which two atoms leave Q?"));
            direct.Show = () => Go(3, 0, Hold, "Which atoms leave Q? Which ion takes up the H atom?", 1); direct.Prove = () => Go(3, 0, 1, $"H and {x} leave Q, and a double bond forms. The base turns into water.", 1);
        }
    }
}
