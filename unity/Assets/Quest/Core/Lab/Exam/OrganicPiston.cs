using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A gas burns in a cylinder with a piston that moves freely. At constant temperature and pressure the volume of each gas
    /// follows its number of molecules, so the piston shows the total amount of gas.
    /// </summary>
    public class OrganicPiston : OrganicProblem
    {
        class Set { public string Fuel, Eq; public int O2, CO2, H2O; public (string text, string code, string help)[] Wrong; }
        static readonly Set[] sets =
        {
            new Set { Fuel = "propane", O2 = 5, CO2 = 3, H2O = 4, Eq = "C3H8 + 5O2 → 3CO2 + 4H2O", Wrong = new[] { ("C3H8 + 3O2 → 3CO2 + 4H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("2C3H8 + 7O2 → 6CO + 8H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C3H8 + 3O2 → 3CO2 + 4H2", "wrong-combustion-products", "Hydrogen atoms end up in water.") } },
            new Set { Fuel = "ethene", O2 = 3, CO2 = 2, H2O = 2, Eq = "C2H4 + 3O2 → 2CO2 + 2H2O", Wrong = new[] { ("C2H4 + 2O2 → 2CO2 + 2H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("C2H4 + 2O2 → 2CO + 2H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C2H4 + 2O2 → 2CO2 + 2H2", "wrong-combustion-products", "Hydrogen atoms end up in water.") } },
            new Set { Fuel = "but-1-ene", O2 = 6, CO2 = 4, H2O = 4, Eq = "C4H8 + 6O2 → 4CO2 + 4H2O", Wrong = new[] { ("C4H8 + 4O2 → 4CO2 + 4H2O", "equation-not-balanced", "Count the O atoms on both sides."), ("C4H8 + 4O2 → 4CO + 4H2O", "incomplete-combustion", "Carbon monoxide forms when there is too little oxygen."), ("C4H8 + 4O2 → 4CO2 + 4H2", "wrong-combustion-products", "Hydrogen atoms end up in water.") } }
        };
        const string FuelColour = "1F2937", Oxygen = "DC2626", Carbon = "7C8798", Water = "0EA5E9"; const double Radius = 1.75, Floor = 0.25, Left = -2.3;
        static readonly string[] colours = { FuelColour, Oxygen, Carbon, Water };
        Set set; double fuel, extra, burnt2; LabChoice oxygen; Question equation, used, total, left; double height = -1;
        OrganicReaction reaction; OrganicModel model; OrganicPage page; Shape rim, mat, piston, rod, glow; Sign[] volumes; Sign caption, sum; readonly double[] now = new double[4];

        public override string Id => "exam-organic-piston";
        public override string Title => "A gas burns under a piston";
        public override string Aim => "Balance the equation for a combustion. Use it to work out volumes of gas.";
        double Given => oxygen.Index == 0 ? fuel * set.O2 + extra : burnt2 * set.O2;
        double Burnt => oxygen.Index == 0 ? fuel : burnt2;
        public override string[] Problem => new[]
        {
            $"A cylinder with a piston that moves freely holds {Num(fuel)} cm³ of the gas {set.Fuel}, {OrganicNames.Condensed(set.Fuel)}, and {Num(fuel * set.O2 + extra)} cm³ of oxygen, O₂. The oxygen is in EXCESS.",
            "A spark starts the reaction, and the fuel burns completely. All volumes are measured at the same temperature and pressure. The temperature is above 100 °C, so the water is a gas.",
            $"The experiment is done again with {Num(fuel)} cm³ of {set.Fuel}, but with only {Num(burnt2 * set.O2)} cm³ of oxygen. Assume that the part that burns still burns completely."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 2.3", "NSC May/June 2026 P2, question 2.6", "NSC May/June 2025 P2, question 4.5", "NSC May/June 2024 P2, question 2.5" };
        public override string Model => "One dot stands for 1 cm³ of gas. Equal volumes of gas hold equal numbers of molecules at the same temperature and pressure. A real burning gas gets very hot and expands first. The picture leaves this out. With too little oxygen, real fuels also give carbon monoxide and soot.";
        public override string[] DataSheet => new[] { "At the same temperature and pressure, the volume ratio of gases is the same as the mole ratio in the balanced equation.", "Scene: black is fuel, red is oxygen, grey is carbon dioxide and blue is water vapour." };

        protected override void Build()
        {
            set = sets[Random.Next(3)]; fuel = 10 + 2 * Random.Next(4); extra = 10 + 5 * Random.Next(4); burnt2 = fuel - 3 - Random.Next(3);
            Scene.Room = ""; Scene.Look(0, 3.75, 0, 15.6, 0, 6); rim = Scene.Shape("94A3B8", 1, true); rim.Panel(4.7, 2.5).At = new V3(2.75, 6.35, 0.03); mat = Scene.Shape("FFFFFF", 1, true); mat.Panel(4.6, 2.4).At = new V3(2.75, 6.35, 0);
            var m = OrganicNames.Get(set.Fuel); model = new OrganicModel(Scene, 0.62).Show(m); page = new OrganicPage(Scene); page.Show(m, new V3(2.75, 6.35, -0.02), 4.4, 2.2, 0.72);
            reaction = new OrganicReaction(Scene, false) { Gap = 1.15 }; OrganicStructure[] Many(params (int n, string code)[] some) => some.SelectMany(s => Enumerable.Repeat(new OrganicStructure(s.code), s.n)).ToArray();
            reaction.Load(new[] { m }.Concat(Many((set.O2, "O=O"))).ToArray(), Many((set.CO2, "C(=O)=O"), (set.H2O, "O")), 9.6, 0.5);
            var glass = Scene.Shape("BFDBFE", 0.28); glass.Spin(new[] { (0.0, 0.0), (Radius, 0.0), (Radius, 4.75) }, 36).At = new V3(Left, Floor - 0.05, 0); piston = Scene.Shape("64748B"); piston.Spin(new[] { (0.0, 0.0), (Radius - 0.04, 0.0), (Radius - 0.04, 0.28), (0.0, 0.28) }, 36); rod = Scene.Shape("94A3B8"); rod.Spin(new[] { (0.12, 0.0), (0.12, 1.1), (0.45, 1.1), (0.45, 1.22), (0.0, 1.22) }, 20);
            glow = Scene.Shape("FDBA74", 0.55, true); glow.Ball(1, 18);
            volumes = Enumerable.Range(0, 4).Select(i => Scene.Label("", 2.75, 3.6 - 0.72 * i, -0.3, 0.32, new[] { FuelColour, "B91C1C", "475569", "0369A1" }[i])).ToArray(); sum = Scene.Label("", 2.75, 0.55, -0.3, 0.36); caption = Scene.Label("", 0, 5.3, -0.3, 0.27, "1D4ED8");
            oxygen = Choice("oxygen", "Oxygen", new[] { $"{Num(fuel * set.O2 + extra)} cm³", $"{Num(burnt2 * set.O2)} cm³" }, () => { Freeze(() => 0, oxygen.Index == 0 || left.Closed ? "Press Play to let the gas burn." : $"Press Play to let the gas burn. Answer question {left.Number} to see the end.")(); });
            Timeline(5, 1, "s", 1); Ask(); Message = "Each dot is 1 cm³ of gas. Press Play to let the gas burn, and watch the piston.";
        }

        protected override void Pose(double dt)
        {
            clock += dt; bool held = oxygen.Index == 1 && !left.Closed; double t = held ? Math.Min(Now / End, 0.5) : Now / End, p = Smooth((t - 0.15) / 0.7), burnt = Burnt * p; bool eq = equation.Closed;
            now[0] = fuel - burnt; now[1] = Given - burnt * set.O2; now[2] = burnt * set.CO2; now[3] = burnt * set.H2O; double all = now.Sum(), most = fuel * (1 + Math.Max(set.O2, set.CO2 + set.H2O)) + extra;
            double want = 3.5 * all / most; height = want; double top = Floor + 0.1 + height; piston.At = new V3(Left, top, 0); rod.At = new V3(Left, top + 0.28, 0);
            Scene.Dots.Clear(); int first = 0;
            for (int i = 0; i < 4; i++) { int n = (int)Math.Round(now[i]); OrganicGas.Fill(Scene.Dots, new V3(Left - 1.15, Floor + 0.12, -1.1), new V3(Left + 1.15, top - 0.1, 1.1), n, clock, i == 1 ? 0.07 : 0.08, colours[i], 1.3, first, 1); first += 160; }
            double fire = t > 0.15 && t < 0.85 ? Math.Sin(Math.PI * (t - 0.15) / 0.7) : 0; glow.Visible = fire > 0.05; double r = 0.9 * fire * (1 + 0.08 * Math.Sin(clock * 19)); glow.At = new V3(Left, Floor + 0.1 + height / 2, 0); glow.Scale = new V3(1.3 * r, Math.Min(r, height / 2), 1.1 * r);
            // Volumes are known at the start. Later ones appear when their questions are closed.
            bool start = t <= 0.15, end = t >= 0.85, open = oxygen.Index == 0 ? total.Closed : left.Closed; string V(int i) => start || end && open ? Num(now[i], 1) + " cm³" : "?";
            string[] names = { set.Fuel, "O₂", "CO₂", "H₂O gas" }; for (int i = 0; i < 4; i++) volumes[i].Text = $"{names[i]}: {V(i)}"; sum.Text = $"Total: {(start || end && open ? Num(all, 1) + " cm³" : "?")}";
            // The molecules above: the fuel alone, or the whole equation once it is known.
            model.Visible = page.Visible = mat.Visible = rim.Visible = !eq; reaction.Visible = eq; model.Put(new V3(-2.3, 6.5, 0), Rock(24, -10), Math.Min(1, 3.8 / (OrganicNames.Get(set.Fuel).Long * 0.62 + 0.6))); if (eq) reaction.Pose(new V3(0, 6.5, 0), Rock(8, -10), t);
            caption.At = eq ? new V3(0, 7.65, -0.3) : new V3(2.75, 4.85, -0.3); caption.Text = eq ? OrganicCracking.F2(set.Eq) : $"{set.Fuel}, {OrganicNames.Condensed(set.Fuel)}";
        }

        void Ask()
        {
            bool open = set.Fuel != "propane"; string f = OrganicNames.Get(set.Fuel).Formula;
            Pick("1.1", "Define hydrocarbon", 2, "Define the term hydrocarbon.", "Hydro is for hydrogen, and carbon is for carbon. No other element is allowed.", "An organic compound that consists of hydrogen and carbon only",
                ("An organic compound that contains hydrogen, carbon and oxygen", "hydrocarbon-other-elements", "Which elements does the word hydrocarbon name?"), ("An organic compound with only single bonds between C atoms", "saturated-instead", "That is a saturated compound."), ("A compound that forms when carbon burns", "combustion-product", "That is carbon dioxide."));
            var kind = InOrder("1.2", "Saturated or unsaturated", 2, $"Is {set.Fuel} SATURATED or UNSATURATED? Choose the answer with the right reason.", open ? "It has a double bond between two C atoms." : "It has only single bonds between C atoms.",
                new[] { "Saturated: it has only single bonds between C atoms", "Unsaturated: it has a multiple bond between C atoms", "Saturated: it has the largest possible number of C atoms", "Unsaturated: it can react with oxygen" }, open ? 1 : 0, (open ? 0 : 1, "saturated-swapped", "Look at the bonds between the C atoms in the structural formula."), (2, "saturated-reason", "The word is about bonds between C atoms."), (3, "burning-for-unsaturated", "All hydrocarbons can burn."));
            kind.Show = Freeze(() => 0, "Look at the bonds between the C atoms, in the model and in the structural formula."); 
            equation = Pick("1.3", "Balanced equation for combustion", 3, $"Choose the balanced equation for the complete combustion of {set.Fuel}.", $"{set.Fuel[0].ToString().ToUpper() + set.Fuel.Substring(1)} is {f}. Balance C first, then H, and O last.", OrganicCracking.F2(set.Eq), set.Wrong.Select(w => (OrganicCracking.F2(w.text), w.code, w.help)).ToArray());
            equation.Show = Freeze(() => 0, "Count the C atoms and the H atoms in the model. Each C atom needs one CO₂, and every two H atoms need one H₂O."); equation.Prove = Run(() => 0, () => End, "Follow the atoms: every atom of the fuel and the oxygen is in a molecule of product.");
            used = Number("1.4", "Volume of oxygen that reacts", 2, "Calculate the volume of oxygen that REACTS in the first experiment.", () => fuel * set.O2, $"1 molecule of {set.Fuel} needs {set.O2} molecules of oxygen, so 1 cm³ needs {set.O2} cm³.",
                () => new[] { $"V(O₂) : V({set.Fuel}) = {set.O2} : 1", $"V(O₂) = {set.O2} × {Num(fuel)} = {Num(fuel * set.O2)} cm³" }, (() => fuel * set.O2 + extra, "excess-ignored", "That is all the oxygen in the cylinder. Some of it is in excess."), (() => fuel, "mole-ratio-ignored", "Use the numbers in the balanced equation."), (() => fuel / set.O2, "mole-ratio-inverted", "Does the fuel need more or less oxygen than its own volume?"));
            used.Show = () => { oxygen.Index = 0; Freeze(() => 0, equation.Closed ? "Count the oxygen molecules that ONE molecule of fuel needs. Then think of the volume of the fuel." : "First balance the equation. It gives the ratio of the volumes.")(); };
            total = Number("1.5", "Total volume of gas after a reaction", 5, "Calculate the TOTAL volume of gas in the cylinder at the end of the FIRST experiment.", () => fuel * (set.CO2 + set.H2O) + extra, "The gas at the end is the carbon dioxide, the water vapour and the oxygen that did not react.",
                () => new[] { $"V(CO₂) = {set.CO2} × {Num(fuel)} = {Num(set.CO2 * fuel)} cm³", $"V(H₂O) = {set.H2O} × {Num(fuel)} = {Num(set.H2O * fuel)} cm³", $"V(O₂ left) = {Num(fuel * set.O2 + extra)} − {Num(fuel * set.O2)} = {Num(extra)} cm³", $"V(total) = {Num(set.CO2 * fuel)} + {Num(set.H2O * fuel)} + {Num(extra)} = {Num(fuel * (set.CO2 + set.H2O) + extra)} cm³" },
                (() => fuel * (set.CO2 + set.H2O), "excess-ignored", "Some oxygen did not react. It is still in the cylinder."), (() => fuel * set.CO2 + extra, "water-forgotten", "The water is a gas here, so it also takes up space."), (() => fuel * (1 + set.O2) + extra, "no-reaction", "That is the total volume at the start."));
            total.Show = () => { oxygen.Index = 0; Freeze(() => End, "The reaction is over. Which three gases are in the cylinder now?")(); }; total.Prove = () => { oxygen.Index = 0; Run(() => 0, () => End, "The fuel is used up. Carbon dioxide, water vapour and the excess oxygen fill the cylinder.")(); };
            left = Number("1.6", "Volume of fuel that is left", 3, "In the second experiment there is too little oxygen. Calculate the volume of fuel that is LEFT in the cylinder.", () => fuel - burnt2, $"The oxygen is the limiting reactant. {Num(burnt2 * set.O2)} cm³ of oxygen can only burn {Num(burnt2)} cm³ of {set.Fuel}.",
                () => new[] { $"V({set.Fuel} that reacts) = {Num(burnt2 * set.O2)} ÷ {set.O2} = {Num(burnt2)} cm³", $"V({set.Fuel} left) = {Num(fuel)} − {Num(burnt2)} = {Num(fuel - burnt2)} cm³" }, (() => burnt2, "used-for-left", "That is the volume that burns. How much is left?"), (() => 0, "limiting-reactant-wrong", "Which gas is used up first?"));
            left.Show = () => { oxygen.Index = 1; Freeze(() => 0, "Compare the volumes of fuel and oxygen. How much fuel can this oxygen burn?")(); }; left.Prove = () => { oxygen.Index = 1; Run(() => 0, () => End, $"The oxygen is used up first, and {Num(fuel - burnt2)} cm³ of fuel is left.")(); };
        }

        Question Number(string number, string concept, int marks, string ask, Func<double> answer, string why, Func<string[]> working, params (Func<double> value, string code, string help)[] slips)
        {
            var q = new Question { Number = number, Concept = concept, Marks = marks, Ask = ask, Unit = "cm³", Answer = answer, Within = 0.01, Why = why, Working = working };
            foreach (var s in slips) q.Slips.Add(new Slip { Value = s.value, Code = s.code, Help = s.help }); Questions.Add(q); return q;
        }
    }
}
