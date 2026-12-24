using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A flow diagram from an alkane to an ester and back. The atoms of each reaction can be followed from side to side.</summary>
    public class OrganicFlow : OrganicProblem
    {
        class Stage { public string From, To, On = ""; public OrganicStructure[] Before, After; public Func<string> Over; }
        static readonly string[] stems = { "", "meth", "eth", "prop", "but" };
        string x, alkane, haloalkane, alcohol, acid, ester, alkene; int n, k;
        Stage[] steps; int shown = -1; bool ready;
        LabChoice reaction; OrganicReaction stage; OrganicMap map; Sign title, wait;
        Question type, nameB, terms, nameD, bath, minusWater, plusHydrogen, direct;

        public override string Id => "exam-organic-flow";
        public override string Title => "From an alkane to an ester";
        public override string Aim => "Follow the atoms through a flow diagram. Name the reactions, their conditions and the compounds.";
        string Halogen => x == "Br" ? "bromine" : "chlorine";
        public override string[] Problem => new[]
        {
            "In the flow diagram in the scene, the letters A to E are organic compounds and the numbers 1 to 6 are reactions.",
            $"Compound A is {alkane}. In reaction 1, A reacts with {Halogen}, {F(x + "2")}. One of the products is B, a PRIMARY haloalkane.",
            $"In reaction 2, B reacts with dilute sodium hydroxide, NaOH(aq), to form C. In reaction 3, C reacts with {acid} in the presence of a catalyst to form D.",
            "C can also be changed to E in reaction 4. E can be changed back to A in reaction 5. In reaction 6, B is changed directly to E."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 4", "NSC May/June 2025 P2, question 4", "NSC May/June 2024 P2, question 4.1", "NSC November 2020 P2, question 4", "NSC November 2019 P2, question 4" };
        public override string Model => "Each picture follows one set of molecules, and shows which bonds break and which form. Real reactions happen in several steps, and they also give other products. In real solutions, many water molecules surround the ions.";
        public override string[] DataSheet => new[] { "Orange: a bond that breaks. Green: a bond that forms.", "Black: C. White: H. Red: O. " + (x == "Br" ? "Brown: Br." : "Green: Cl.") + " Violet: Na⁺." };

        protected override void Build()
        {
            n = 3 + Random.Next(2); x = Random.Next(2) == 0 ? "Br" : "Cl"; k = 1 + Random.Next(3);
            string stem = stems[n]; alkane = stem + "ane"; haloalkane = "1-" + (x == "Br" ? "bromo" : "chloro") + alkane; alcohol = stem + "an-1-ol"; acid = stems[k] + "anoic acid"; ester = stem + "yl " + stems[k] + "anoate"; alkene = n == 3 ? "propene" : "but-1-ene";
            string c = new string('C', n); OrganicStructure O(string name, string code = null) => OrganicNames.Get(name, code); OrganicStructure I(string code) => new OrganicStructure(code);
            string acidCode = new string('C', k) + "(=O)O:2";
            steps = new[]
            {
                new Stage { From = "A", To = "B", Before = new[] { O(alkane), I(x + x) }, After = new[] { O(haloalkane), I("H" + x) }, Over = () => type.Closed ? "Reaction 1: heat or light" : "Reaction 1" },
                new Stage { From = "B", To = "C", Before = new[] { O(haloalkane), I("[Na+]"), I("[OH-]") }, After = new[] { O(alcohol), I("[Na+]"), I("[" + x + "-]") }, Over = () => "Reaction 2: dilute NaOH, mild heat" },
                new Stage { From = "C", To = "D", Before = new[] { O(acid, acidCode), O(alcohol, "O" + c) }, After = new[] { O(ester), I("O:2") }, Over = () => bath.Closed ? "Reaction 3: concentrated H₂SO₄, heat" : "Reaction 3" },
                new Stage { From = "C", To = "E", Before = new[] { O(alcohol, "O" + c) }, After = new[] { I("O"), O(alkene) }, Over = () => minusWater.Closed ? "Reaction 4: concentrated H₂SO₄, heat" : "Reaction 4" },
                new Stage { From = "E", To = "A", Before = new[] { O(alkene), I("HH") }, After = new[] { O(alkane) }, Over = () => plusHydrogen.Closed ? "Reaction 5: Pt as catalyst" : "Reaction 5" },
                new Stage { From = "B", To = "E", Before = new[] { I("[OH-]"), I("[Na+]"), O(haloalkane, x + c) }, After = new[] { I("O"), I("[Na+]"), I("[" + x + "-]"), O(alkene) }, Over = () => "Reaction 6: concentrated NaOH, heat" }
            };
            Scene.Room = ""; Scene.Look(0, 3.75, 0, 15.6, 0, 4);
            map = new OrganicMap(Scene, ("A", -3.6, 0.95, 2.5), ("B", 0, 0.95, 2.7), ("C", 3.6, 0.95, 2.3), ("E", -1.6, -0.55, 2.2), ("D", 3.0, -0.55, 3.6));
            map.Arrow("A", "B", "1", 0, 0.3); map.Arrow("B", "C", "2", 0, 0.3); map.Arrow("C", "D", "3", 0.3, 0); map.Arrow("C", "E", "4", 0.3, -0.12); map.Arrow("E", "A", "5", -0.3, -0.05); map.Arrow("B", "E", "6", -0.33, 0.02);
            OrganicArt.Card(Scene, 0, 3.15, 0, 10.4, 2.5);
            title = Scene.Label("", 0, 4.55, -0.3, 0.3, "1D4ED8"); wait = Scene.Label("", 0, 6.1, -0.3, 0.5, "B45309");
            stage = new OrganicReaction(Scene);
            reaction = Choice("reaction", "Reaction", new[] { "1", "2", "3", "4", "5", "6" }, () => Go(reaction.Index, 0, 0));
            Timeline(5, 1, "s", 1);
            Ask();
            Message = "Press Play to follow the atoms of reaction 1. Orange bonds break, and green bonds form.";
        }

        bool Known(string box) => box == "A" || (box == "B" ? nameB : box == "C" ? terms : box == "D" ? nameD : minusWater).Closed;
        string Waiting(string box) => box == "B" ? nameB.Number : box == "C" ? terms.Number : box == "D" ? nameD.Number : minusWater.Number;

        /// <summary>Puts a reaction on the stage, and runs it from one part of its time to another.</summary>
        void Go(int i, double from, double to, string say = "")
        {
            reaction.Index = i; (to > from ? Run(() => from * End, () => to * End, say) : Freeze(() => from * End, say))();
            if (!Known(steps[i].From)) Message = $"Compound {steps[i].From} is still unknown. Answer question {Waiting(steps[i].From)} first, and then come back.";
            else if (say == "") Message = Known(steps[i].To) ? "Press Play to follow the atoms." : $"Press Play. The bonds that break turn orange. Answer question {Waiting(steps[i].To)} to see the rest.";
        }

        protected override void Pose(double dt)
        {
            clock += dt; int i = reaction.Index; var s = steps[i]; bool known = Known(s.From);
            if (shown != i) { shown = i; ready = !known; stage.Load(s.Before, s.After, 9.6, 0.72, new V3(0, 3.1, -0.02), 9.9, 2.2, 0.66); }
            if (known != ready) { stage.Visible = known; ready = known; }
            double t = Now / End; bool end = Known(s.To) && (i != 5 || direct.Closed); if (!end) t = Math.Min(t, 0.27);
            stage.Pose(new V3(0, 6.15, 0), Rock(16, -12), t);
            title.Text = s.Over(); wait.Text = !known ? $"Compound {s.From} = ?" : !end && t > 0.26 ? "Where do they join?" : ""; wait.At = known ? new V3(2.8, 7.75, -0.3) : new V3(0, 6.1, -0.3); wait.Size = known ? 0.34 : 0.5;
            map.Light(i); map.Name("A", "A: " + alkane); map.Name("B", Known("B") ? haloalkane : "B"); map.Name("C", Known("C") ? alcohol : "C"); map.Name("D", Known("D") ? ester : "D"); map.Name("E", Known("E") ? alkene : "E");
        }

        void Ask()
        {
            string X2 = F(x + "2"), NaX = "Na" + x;
            type = Pick("1.1", "Type of reaction and its condition", 2, "Which type of reaction is reaction 1, and which condition does it need?", $"A halogen atom takes the place of a hydrogen atom, so it is a substitution. An alkane only reacts with {Halogen} in light or when it is heated.",
                "Substitution, in sunlight or with heat", ("Addition, in sunlight or with heat", "addition-to-alkane", "Can anything be added to a compound that has only single bonds?"), ("Elimination, with concentrated sulphuric acid", "elimination-for-substitution", "In an elimination, atoms leave and a double bond forms."), ("Substitution, with water as catalyst", "wrong-condition", "The halogen molecule must be broken first. What gives the energy?"));
            type.Show = () => Go(0, 0, 0.27, "Watch which bonds break. How many molecules of product will there be?"); type.Prove = () => Go(0, 0, 1, Known("B") ? $"One {x} atom takes the place of one H atom. The H atom leaves with the other {x} atom." : $"An H atom leaves the chain, and its place is open for a {x} atom.");
            string two = haloalkane.Replace("1-", "2-"), other = stems[7 - n] + "ane";
            nameB = Pick("1.2", "Name the haloalkane", 2, "Write down the IUPAC name of compound B.", $"In a primary haloalkane, the C atom that holds the {x} atom is bonded to only one other C atom. It is the end of the chain.",
                haloalkane, (two, "secondary-haloalkane", $"In that compound, the C atom with the {x} atom is bonded to two other C atoms."), ("1-" + (x == "Br" ? "bromo" : "chloro") + other, "wrong-chain", "The carbon chain does not get longer or shorter in this reaction."), ("1,2-di" + haloalkane.Substring(2), "two-halogens", "In a substitution, one halogen atom takes the place of one hydrogen atom."));
            nameB.Show = () => Go(0, 0, 0.27, $"The H atom leaves a C atom, and a {x} atom takes its place. To how many C atoms is that C atom bonded?"); nameB.Prove = () => Go(0, 0, 1, $"B is {haloalkane}. The other product is hydrogen {(x == "Br" ? "bromide, HBr" : "chloride, HCl")}.");
            terms = PickAll("1.3", "Terms for a reaction", 2, "Which TWO terms describe reaction 2?", $"The –OH group takes the place of the {x} atom: a substitution. When this happens to a haloalkane in water or a dilute base, it is also called hydrolysis.",
                new[] { "Substitution", "Hydrolysis" }, ("Hydration", "hydration-for-hydrolysis", "Hydration is the addition of water to an alkene."), ("Elimination", "elimination-for-substitution", "A dilute base in water gives an alcohol, not an alkene."), ("Addition", "addition-to-haloalkane", "Can anything be added to a compound that has only single bonds?"));
            terms.Show = () => Go(1, 0, 0.27, $"The bond between C and {x} breaks. Look at the OH⁻ ion on the right. What will it do?"); terms.Prove = () => Go(1, 0, 1, $"The –OH group takes the place of the {x} atom. C is {alcohol}. The Na⁺ ion only watches.");
            string swapped = k == n ? ester.Replace("anoate", "anoic acid") : stems[k] + "yl " + stems[n] + "anoate";
            nameD = Pick("1.4", "Name the ester", 2, "Write down the IUPAC name of compound D.", $"The alcohol gives the first part of the name, {stems[n]}yl. The acid gives the last part, {stems[k]}anoate.",
                ester, (swapped, "ester-parts-swapped", "The part that comes from the alcohol is named first."), (stems[n] + "yl " + stems[k == 1 ? 2 : k - 1] + "anoate", "wrong-chain", $"Count the C atoms of {acid}, with the C atom of the –COOH group."), (stems[n] + "yl " + stems[k == 1 ? 3 : k + 1] + "anoate", "wrong-chain", $"Count the C atoms of {acid}, with the C atom of the –COOH group."));
            nameD.Show = () => Go(2, 0, 0.27, "The –OH of the acid and the H of the alcohol leave as water. Which two atoms join?"); nameD.Prove = () => Go(2, 0, 1, $"The two parts join through an O atom: {ester}, and water.");
            bath = PickAll("1.5", "Why a water bath", 2, "In reaction 3, the test tube is heated in a water bath and not over a flame. Which TWO reasons are right?", "The alcohol is the danger: it burns easily and it evaporates easily. A water bath has no flame at the tube, and it heats slowly and evenly.",
                new[] { "The alcohol is flammable", "The mixture is heated evenly" }, ("Water is a reactant in reaction 3", "water-is-product", "Water forms in this reaction."), ("The water is the catalyst", "water-as-catalyst", "The catalyst is concentrated sulphuric acid."), ("The mixture must be hotter than 100 °C", "bath-temperature", "How hot can water get before it boils?"));
            minusWater = Pick("1.6", "Type of elimination and its reagent", 2, "Which type of elimination is reaction 4, and which reagent is used?", "The –OH group and an H atom from the next C atom leave as water. Concentrated sulphuric acid (or phosphoric acid) does this when it is heated with an alcohol.",
                "Dehydration, with concentrated sulphuric acid", ("Dehydrohalogenation, with concentrated sodium hydroxide", "wrong-elimination", "Which atoms leave? Compound C is an alcohol."), ("Dehydrogenation, with platinum", "wrong-elimination", "A dehydrogenation takes away H₂. Look at the bonds that break."), ("Hydration, with dilute sulphuric acid", "hydration-for-dehydration", "Hydration adds water. It is the opposite reaction."));
            minusWater.Show = () => Go(3, 0, 0.27, "Which two pieces leave the molecule? Put them together. What do they make?"); minusWater.Prove = () => Go(3, 0, 1, "The pieces join to form water, and a double bond forms between the two C atoms.");
            plusHydrogen = Pick("1.7", "Hydrogenation", 2, "Which reagent and which catalyst change compound E to compound A in reaction 5?", "E is an alkene. One H atom is added to each C atom of the double bond. This is a hydrogenation, with platinum, palladium or nickel as catalyst.",
                "H₂, with platinum", ("H₂O, with dilute sulphuric acid", "hydration-for-hydrogenation", "That gives an alcohol. Compound A is an alkane."), ("HCl, without a catalyst", "hydrohalogenation-for-hydrogenation", "That gives a haloalkane. Compound A is an alkane."), ("H₂, with concentrated sodium hydroxide", "wrong-catalyst", "The catalyst is a metal."));
            plusHydrogen.Show = () => { Go(4, 0, 0, "Compare compounds E and A. Which atoms does A have that E does not have?"); }; plusHydrogen.Prove = () => Go(4, 0, 1, "One of the two bonds of the double bond opens, and each C atom gets an H atom.");
            string b = OrganicNames.Condensed(haloalkane), e = OrganicNames.Condensed(alkene), a = OrganicNames.Condensed(alcohol);
            direct = Pick("1.8", "Balanced equation for an elimination", 4, "Compound B is heated with concentrated sodium hydroxide in reaction 6. Choose the balanced equation.", $"This elimination is a dehydrohalogenation. H and {x} leave, and the base takes them up: water and {NaX} form.",
                $"{b} + NaOH → {e} + {NaX} + H₂O", ($"{b} + NaOH → {a} + {NaX}", "dilute-for-concentrated", "That is the reaction with dilute NaOH(aq). A hot, concentrated base gives an alkene."), ($"{b} + NaOH → {e} + NaH + HO{x}", "wrong-inorganic-products", "The base takes an H atom from the chain. What does OH⁻ become?"), ($"{b} → {e} + {F(x + "2")}", "equation-not-balanced", "Count each kind of atom on both sides."));
            direct.Show = () => Go(5, 0, 0.27, $"The OH⁻ ion comes close to an H atom, and the {x} atom leaves. Which substances can the pieces form?"); direct.Prove = () => Go(5, 0, 1, $"The atoms become {alkene}, water, Na⁺ and {x}⁻.");
        }
    }
}
