using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A long alkane is cracked, and its two gaseous products are tested with bromine water.</summary>
    public class OrganicCracking : OrganicDiagram
    {
        class Set { public string A, X, Y, Z; public string Eq; public (string text, string code, string help)[] Wrong; }
        static readonly Set[] sets =
        {
            new Set { A = "octane", X = "ethene", Y = "1,2-dibromoethane", Z = "butane", Eq = "2C4H10 + 13O2 → 8CO2 + 10H2O", Wrong = new[] { ("C4H10 + 6O2 → 4CO2 + 5H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("2C4H10 + 9O2 → 8CO + 10H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C4H10 + 4O2 → 4CO2 + 5H2", "wrong-combustion-products", "In a combustion, hydrogen atoms end up in water.") } },
            new Set { A = "heptane", X = "ethene", Y = "1,2-dibromoethane", Z = "propane", Eq = "C3H8 + 5O2 → 3CO2 + 4H2O", Wrong = new[] { ("C3H8 + 3O2 → 3CO2 + 4H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("2C3H8 + 7O2 → 6CO + 8H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C3H8 + 3O2 → 3CO2 + 4H2", "wrong-combustion-products", "In a combustion, hydrogen atoms end up in water.") } },
            new Set { A = "octane", X = "propene", Y = "1,2-dibromopropane", Z = "ethane", Eq = "2C2H6 + 7O2 → 4CO2 + 6H2O", Wrong = new[] { ("C2H6 + 3O2 → 2CO2 + 3H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("2C2H6 + 5O2 → 4CO + 6H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C2H6 + 2O2 → 2CO2 + 3H2", "wrong-combustion-products", "In a combustion, hydrogen atoms end up in water.") } }
        };
        const string Brown = "C2570C", Clear = "E8F1F5"; Set set; Question formula, test, nameY; Shape[] water; double shaken = -1; Sign[] seen;

        public override string Id => "exam-organic-cracking";
        public override string Title => "Cracking and bromine water";
        public override string Aim => "Follow the atoms when a long alkane is cracked. Then tell the products apart with bromine water.";
        public override string[] Problem => new[]
        {
            $"Compound A is {set.A}, {M(set.A).Formula}, a compound in crude oil. In reaction 1, A is heated strongly over aluminium oxide, Al₂O₃.",
            $"One molecule of A breaks up into TWO molecules of alkene X and ONE molecule of {set.Z}, compound Z. In reaction 2, X reacts with bromine, Br₂, to form compound Y.",
            "To tell X and Z apart, each gas is shaken with bromine water in a dark room."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 4.2", "NSC November 2024 P2, question 4", "NSC November 2023 P2, question 4.1", "NSC May/June 2022 P2, question 4.2", "NSC November 2018 P2, question 4" };
        public override string Model => "Real cracking gives a mixture of many short alkanes and alkenes. The picture follows one molecule that breaks in one of these ways. Bromine water also contains water, which can take part in the reaction. The picture leaves this out.";
        public override string[] DataSheet => new[] { "Orange: a bond that breaks. Green: a bond that forms.", "Black: C. White: H. Brown: Br." };

        protected override void Build()
        {
            set = sets[Random.Next(3)];
            stages = new[]
            {
                new Stage { From = "A", To = "X", Before = new[] { M(set.A) }, After = new[] { M(set.X), M(set.X), M(set.Z) }, Over = () => "Reaction 1: heat, Al₂O₃" },
                new Stage { From = "X", To = "Y", Before = new[] { M(set.X), I("BrBr") }, After = new[] { M(set.Y) }, Over = () => "Reaction 2: bromine" }
            };
            map = new OrganicMap(Scene, ("A", -3.95, 0.2, 2.1), ("X", -0.65, 0.95, 2.1), ("Z", -0.65, -0.55, 2.1), ("Y", 3.2, 0.95, 3.5));
            map.Arrow("A", "X", "1", -0.1, 0.3); map.Arrow("X", "Y", "2", 0, 0.3); map.Arrow("A", "Z", "1", -0.1, -0.3);
            Set_();
            water = new Shape[2]; seen = new Sign[2];
            for (int i = 0; i < 2; i++)
            {
                double x = 2.05 + 1.85 * i; var glass = Scene.Shape("BFDBFE", 0.35); glass.Spin(new[] { (0.0, 0.0), (0.14, 0.04), (0.23, 0.18), (0.23, 1.12) }, 20).At = new V3(x, -0.78, 0);
                water[i] = Scene.Shape(Brown, 0.9); water[i].Spin(new[] { (0.0, 0.03), (0.12, 0.06), (0.2, 0.19), (0.2, 0.72), (0.0, 0.72) }, 20).At = new V3(x, -0.78, 0); seen[i] = Scene.Label("", x + 0.8, -0.3, -0.2, 0.24);
            }
            Button("shake", "Shake X and Z with bromine water", () => { shaken = 0; Message = "Look at the colour of the bromine water in the two tubes."; }).Enabled = () => test.Closed;
            Ask();
            boxes["A"] = (() => set.A, null); boxes["Z"] = (() => set.Z, null); boxes["X"] = (() => set.X, formula); boxes["Y"] = (() => set.Y, nameY);
            Message = "Press Play. Watch where the long chain breaks.";
        }

        protected override void Pose(double dt)
        {
            base.Pose(dt); if (shaken >= 0) shaken += dt; double left = shaken < 0 ? 1 : Math.Max(0, 1 - Math.Max(0, shaken - 0.4) / 1.6); string now = Mix(Clear, Brown, Math.Round(left * 12) / 12);
            if (water[0].Colour != now) water[0].Colour = now;
            for (int i = 0; i < 2; i++) { double shake = shaken >= 0 && shaken < 1.6 ? 8 * Math.Sin(shaken * 26) : 0; water[i].Turn = new V3(0, 0, shake); seen[i].Text = (i == 0 ? "gas X" : "gas Z"); }
        }

        Action Tubes(string say) => () => { Go(1, 0, 0, say); shaken = 0; Message = say; };

        void Ask()
        {
            var x = M(set.X); int c = x.Count("C"); string X = x.Formula, big = M(set.A).Formula;
            var define = Pick("1.1", "Define cracking", 2, "Reaction 1 is called cracking. Define the term cracking.", "Long chains are less useful as fuels. Cracking makes short alkanes for fuels, and alkenes for other products.",
                "The chemical process in which longer chain hydrocarbon molecules are broken down to shorter, more useful molecules", ("The physical process in which crude oil is separated into parts with different boiling points", "distillation-for-cracking", "That is fractional distillation. No bonds break in it."), ("The chemical process in which short molecules join to form one long chain", "polymerisation-for-cracking", "That is the opposite: polymerisation."), ("The reaction of a hydrocarbon with oxygen, which gives carbon dioxide and water", "combustion-for-cracking", "That is combustion."));
            define.Show = () => Go(0, 0, Hold, "Watch the long molecule. What happens to it when it is heated over the catalyst?");
            define.Prove = () => Go(0, 0, 1, formula.Closed ? "One long molecule becomes three shorter ones." : "The bonds that hold the long chain together break.");
            Pick("1.2", "Function of the aluminium oxide", 1, "What is the function of the aluminium oxide in reaction 1?", "Aluminium oxide is not used up. With it, the bonds break at a lower temperature and the reaction is faster.", "It is a catalyst", ("It is a reactant", "catalyst-as-reactant", "No aluminium is found in the products."), ("It takes up the water that forms", "dehydrating-agent", "No water forms in this reaction."), ("It is the solvent", "catalyst-as-solvent", "It is a solid that does not dissolve anything here."));
            string more = F($"C{c + 1}H{2 * c + 2}"), alkane = F($"C{c}H{2 * c + 2}"); int cA = M(set.A).Count("C"), cZ = M(set.Z).Count("C");
            formula = Pick("1.3", "Formula of the alkene", 2, "Determine the molecular formula of X.", $"Two molecules of X have {cA} − {cZ} = {2 * c} C atoms and {2 * cA + 2} − {2 * cZ + 2} = {4 * c} H atoms. So one molecule is {X}: {set.X}.",
                X, (F($"C{2 * c}H{4 * c}"), "coefficient-forgotten", "TWO molecules of X form."), (alkane, "alkane-for-alkene", "Count the H atoms that are left. An alkene has the general formula CₙH₂ₙ."), (more, "atoms-not-counted", "Count the C atoms in A and Z again."));
            formula.Show = () => Go(0, 0, Hold, $"Count the C atoms and H atoms of A. Then take away the atoms of {set.Z}. The rest makes TWO molecules of X."); formula.Prove = () => Go(0, 0, 1, $"The atoms of A become 2 {set.X} + {set.Z}. No atom is lost.");
            test = Pick("1.4", "Observation with bromine water", 2, "What will be observed when gas X and gas Z are shaken with bromine water in a dark room?", "The alkene reacts with the bromine at once, so its colour goes. The alkane needs light or heat to react.",
                "With X, the bromine water turns from orange-brown to colourless. With Z, it stays orange-brown.", ("With Z, the bromine water turns from orange-brown to colourless. With X, it stays orange-brown.", "bromine-test-swapped", "Which gas has a double bond, to which bromine can be added?"), ("With both gases, the bromine water turns from orange-brown to colourless.", "alkane-in-dark", "An alkane only reacts with bromine in light or with heat."), ("With X, the bromine water turns from colourless to orange-brown. With Z, it stays colourless.", "colour-change-reversed", "What colour is bromine itself?"));
            test.Prove = Tubes("The orange-brown colour goes with X, and it stays with Z.");
            var terms = PickAll("1.5", "Terms for the bromine reaction", 2, "Which TWO terms describe reaction 2?", "The double bond opens, and one Br atom is added to each of its C atoms. Bromine is a halogen, so this addition is called halogenation.", new[] { "Addition", "Halogenation" },
                ("Substitution", "substitution-for-addition", "Does any atom leave X?"), ("Hydrogenation", "wrong-addition", "In a hydrogenation, H₂ is added."), ("Hydrohalogenation", "wrong-addition", "In a hydrohalogenation, HBr or HCl is added."));
            terms.Show = () => Go(1, 0, Hold, "The Br–Br bond breaks, and so does one of the two bonds of the double bond. Will any atom be left over?"); terms.Prove = () => Go(1, 0, 1, "Both Br atoms are added to the same molecule. Nothing leaves.");
            string stem = c == 2 ? "ethane" : "propane";
            nameY = Pick("1.6", "Name the dibromoalkane", 2, "Write down the IUPAC name of compound Y.", $"One Br atom bonds to each C atom of the double bond, C1 and C2: {set.Y}.", set.Y, ("1,1-dibromo" + stem, "same-carbon", "Each C atom of the double bond gets one Br atom."), (c == 2 ? "bromoethane" : "2-bromopropane", "one-halogen", "The Br₂ molecule has two atoms. Where does the other one go?"), ("1,2-dibromo" + (c == 2 ? "ethene" : "propene"), "still-unsaturated", "One bond of the double bond opened. Is there still a double bond?"));
            nameY.Show = () => Go(1, 0, Hold, "Which two C atoms have a free place when the bond opens?"); nameY.Prove = () => Go(1, 0, 1, $"There is one Br atom on C1 and one on C2: {set.Y}.");
            var fast = Pick("1.7", "Explain the reactivity of an alkene", 2, "Explain why X reacts faster with bromine than Z does.", "One of the two bonds of a double bond opens easily, and new atoms can join there. In an alkane, a strong C–H bond must break first.",
                "X is unsaturated. One bond of its double bond opens easily, so atoms can be added.", ("X is a smaller molecule, so it moves faster.", "size-reason", "Compare the bonds between the C atoms in X and Z."), ("X is saturated. Its single bonds break easily.", "saturated-swapped", "Which compound has only single bonds?"), ("X has stronger intermolecular forces than Z.", "forces-for-reactivity", "Those forces are between molecules. A reaction changes the bonds inside molecules."));
            fast.Show = () => Go(1, 0, 0, "Look at the bond between C1 and C2 of X. Z has only single bonds.");
            Pick("1.8", "Equation for complete combustion", 3, $"Choose the balanced equation for the COMPLETE combustion of Z, {set.Z}.", "Balance C first, then H, and O last. If the number of O₂ molecules is not a whole number, double everything.", F2(set.Eq), set.Wrong.Select(w => (F2(w.text), w.code, w.help)).ToArray());
        }
        /// <summary>Writes an equation with subscripts, but leaves the numbers in front of the formulae.</summary>
        internal static string F2(string equation) => string.Join(" ", equation.Split(' ').Select(w => { int i = 0; while (i < w.Length && char.IsDigit(w[i])) i++; return w.Substring(0, i) + OrganicStructure.Low(w.Substring(i)); }));
    }
}
