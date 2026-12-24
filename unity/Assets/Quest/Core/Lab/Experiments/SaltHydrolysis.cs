using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The pH of salt solutions with universal indicator. Ions of a weak acid or a weak base react with water
    /// (hydrolysis); ions of strong ones don't.
    /// </summary>
    public class SaltHydrolysis : AcidsExperiment
    {
        const double C = 0.1;       // mol·dm⁻³
        class Salt
        {
            public string Formula, Positive, Negative, Product, Extra, Equation; public double PH; public int Kind;      // −1 acidic, 0 neutral, 1 basic
        }
        static readonly Salt[] known =
        {
            new Salt { Formula = "NaCl", Positive = "Na⁺", Negative = "Cl⁻", PH = 7, Equation = "Na⁺ and Cl⁻ do not react with water." },
            new Salt { Formula = "NH₄Cl", Positive = "NH₄⁺", Negative = "Cl⁻", Product = "NH₃", Extra = "H₃O⁺", Kind = -1, PH = AcidBase.PH(0, C, new AcidBase.Weak(C, 1, AcidBase.Ammonium)), Equation = "NH₄⁺ + H₂O ⇌ NH₃ + H₃O⁺" },
            new Salt { Formula = "CH₃COONa", Positive = "Na⁺", Negative = "CH₃COO⁻", Product = "CH₃COOH", Extra = "OH⁻", Kind = 1, PH = AcidBase.PH(C, 0, new AcidBase.Weak(C, 0, AcidBase.Ethanoic)), Equation = "CH₃COO⁻ + H₂O ⇌ CH₃COOH + OH⁻" },
            new Salt { Formula = "Na₂CO₃", Positive = "Na⁺", Negative = "CO₃²⁻", Product = "HCO₃⁻", Extra = "OH⁻", Kind = 1, PH = AcidBase.PH(2 * C, 0, new AcidBase.Weak(C, 0, AcidBase.Carbonic1, AcidBase.Carbonic2)), Equation = "CO₃²⁻ + H₂O ⇌ HCO₃⁻ + OH⁻" },
            new Salt { Formula = "KNO₃", Positive = "K⁺", Negative = "NO₃⁻", PH = 7, Equation = "K⁺ and NO₃⁻ do not react with water." },
        };
        static readonly string[] guesses = { "Acidic", "Neutral", "Basic" };

        int hidden;                     // which kind of salt X is
        readonly double[] drops = new double[6];
        readonly bool[] done = new bool[6];
        readonly Prop[] tubes = new Prop[6];
        readonly V3[] places = new V3[6];
        LabChoice salt, guess; LabSlider match;
        Prop chart, pipette, dropper;
        Sign equation; Emitter tears; ParticleLens lens;
        int held;

        public override string Id => "hydrolysis-salts";
        public override string Title => "Are salt solutions neutral?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the pH of different salt solutions and explain it with hydrolysis.";
        public override string[] Method => new[]
        {
            "Choose a salt. Predict if its solution is acidic, neutral or basic.",
            "Add universal indicator to the test tube.",
            "Move the tube along the colour chart until the colours match. Record the pH.",
            "Test all six tubes. Tube X holds an unknown salt."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The salt that is dissolved"), ("Dependent", "pH of the solution"), ("Controlled", "Concentration (0,1 mol·dm⁻³) and volume of the solutions, indicator, temperature")
        };
        public override string[] Safety => new[] { "Sodium carbonate solution irritates the eyes. Wear goggles.", "Universal indicator contains ethanol, which burns easily. Keep it away from flames." };
        public override string Model => "The pH is calculated from the ionisation constants at 25 °C. The lens shows many more of the new ions than there really are, and leaves out the water.";
        public override string[] DataSheet => new[] { "Strong acids: HCl, HNO₃, H₂SO₄", "Weak acids: CH₃COOH, H₂CO₃", "Strong bases: NaOH, KOH", "Weak base: NH₃", "Hydrolysis: the reaction of a salt with water" };

        Salt Of(int i) => i < 5 ? known[i] : known[hidden];
        string Name(int i) => i < 5 ? known[i].Formula : "Salt X";

        protected override void Build()
        {
            hidden = 1 + Random.Next(3);
            Scene.Look(-0.2, 2.1, 0, 12, 4, 9);
            var rack = Scene.Add("TubeRack", -1.8, 0, 0.1); rack.Scale = 1.2;
            for (int i = 0; i < 6; i++)
            {
                places[i] = rack.Anchor("Tube" + (i + 1));
                var t = tubes[i] = Scene.Add("TestTube", places[i].X, places[i].Y, places[i].Z); t.Scale = 1.2; t.Tap = "salt";
                t.Liquid.Volume = 14; 
                Scene.Label(Name(i), places[i].X, i % 2 == 0 ? -0.08 : -0.34, places[i].Z - 0.4, 0.15);
            }
            chart = Scene.Add("ColourChart", 1.8, 0, 0.1); chart.Tap = "match";
            dropper = Scene.Add("Dropper", -3.85, 0, 0.1); dropper.Tap = "drop"; dropper["Contents"].Colour = "3F9B4F";
            Scene.Label("Universal\nindicator", -3.85, 1.5, 0.1, 0.14);
            pipette = Scene.Add("DropPipette"); pipette.Tap = "drop"; pipette["Contents"].Colour = "3F9B4F"; Rest();
            tears = Scene.Emit(new Emitter { Size = 0.035, Colour = "3F9B4F", Gravity = 18, Life = 0.4 });
            lens = new ParticleLens(Scene, -0.55, 3.55, 0.5, -58, true);
            equation = Scene.Label("", 1.25, 4.95, 0.5, 0.18);

            salt = Choice("salt", "Test tube", Enumerable.Range(0, 6).Select(Name).ToArray(), Pick);
            guess = Choice("guess", "I predict that the solution is", new[] { "Acidic", "Neutral", "Basic" }); guess.Visible = () => !done[salt.Index]; guess.Index = 1;
            var add = Button("drop", "Add universal indicator", Add, true); add.Visible = () => !done[salt.Index];
            match = Slider("match", "Match the colour: pH", 1, 14, 1, 7); match.Visible = () => done[salt.Index];
            salt.Enabled = guess.Enabled = add.Enabled = match.Enabled = () => !Busy;
            Read("Solution", () => Name(salt.Index)); Read("Concentration", () => "0,1 mol·dm⁻³");
            Table.Columns = new[] { new Column("Salt"), new Column("My prediction"), new Column("pH", "", 0), new Column("Result") };
            Table.Needed = 5; Table.MaxRows = 8;
            Pick(); Message = "Choose a test tube and make a prediction. Then add universal indicator.";
            Ask();
        }

        void Rest() { pipette.At = new V3(0.7, 0.08, -1.7); pipette.Turn = new V3(0, 0, -90); }

        void Pick()
        {
            int old = held, now = salt.Index;
            if (old != now) Carry(0.3, tubes[old], places[old], V3.Zero, 0.3);
            Then(() => { held = now; Show(); });
            if (done[now]) { Lift(); Message = $"{Name(now)}: match the colour on the chart."; }
            else Message = $"{Name(now)}. Is the solution acidic, neutral or basic? Make a prediction.";
        }

        V3 AtChart => chart.At + new V3(-1.56 + 0.24 * (match.Value - 1), 1.0, -0.12);
        void Lift() => Carry(0.5, tubes[salt.Index], AtChart, V3.Zero, 0.6);

        void Add()
        {
            int i = salt.Index; var mouth = tubes[i].Anchor("Mouth");
            Message = "Three drops of universal indicator.";
            Carry(0.45, pipette, mouth + V3.Up * 0.12, V3.Zero, 0.6);
            Then(0.8, k => { tears.At = pipette.Anchor("Tip"); tears.Rate = 4; tears.Floor = tubes[i].Surface.Y; drops[i] = k; });
            Then(() => { tears.Rate = 0; done[i] = true; match.Set(7); Show(); });
            Then(0.4, k => { var from = mouth + V3.Up * 0.12; pipette.At = V3.Lerp(from, new V3(0.7, 0.08, -1.7), k) + V3.Up * (1.6 * k * (1 - k)); pipette.Turn = new V3(0, 0, -90 * k); });
            Lift();
            Then(() => Message = "Move the tube along the chart until the colours match. Then record.");
        }

        /// <summary>The lens shows the salt's ions, and the new ions once the indicator has shown that they are there.</summary>
        void Show()
        {
            int i = salt.Index; var s = Of(i);
            if (i == 5) { lens.Show(); equation.Text = "Salt X: which ions?"; return; }
            int plus = s.Formula == "Na₂CO₃" ? 14 : 10, minus = s.Formula == "Na₂CO₃" ? 7 : 10, change = s.Kind == 0 || !done[i] ? 0 : s.Formula == "Na₂CO₃" ? 3 : 2;
            var all = new List<(string, int)> { (s.Positive, s.Kind < 0 ? plus - change : plus), (s.Negative, s.Kind > 0 ? minus - change : minus) };
            if (change > 0) { all.Add((s.Product, change)); all.Add((s.Extra, change)); }
            lens.Show(all.ToArray());
            equation.Text = done[i] ? s.Equation : "";
        }

        protected override void Tick(double dt)
        {
            StepMoves(dt); lens.Step(dt);
            for (int i = 0; i < 6; i++) tubes[i].Liquid.Colour = Mix("E8F2F7", AcidBase.Universal(Of(i).PH), drops[i]);
            for (int i = 0; i < 6; i++) tubes[i].Liquid.Alpha = 0.6 + 0.37 * drops[i];
            chart["Pointer"].Move = new V3(0.24 * (match.Value - 1), 0, 0); chart["Pointer"].Visible = done[salt.Index];
            if (!Busy && done[salt.Index]) { var t = tubes[salt.Index]; t.At = V3.Lerp(t.At, AtChart, 1 - Math.Exp(-12 * dt)); }
        }

        protected override Cell[] Measure()
        {
            int i = salt.Index; double ph = match.Value, off = ph - Of(i).PH;
            if (Busy) { Message = "Wait a moment."; return null; }
            if (!done[i]) { Message = "Add universal indicator first."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Name(i))) { Message = $"{Name(i)} is already in your table. Choose another tube."; return null; }
            if (Math.Abs(off) > 0.95) { Message = "The colours don't match yet. Compare the tube with the patch below it."; return null; }
            string result = ph < 7 ? "Acidic" : ph > 7 ? "Basic" : "Neutral";
            Message = guess.Picked == result ? "Your prediction was right." : "Your prediction was different. Look at the ions in the lens: which one reacts with water?";
            string mine = guess.Picked; guess.Index = 1;
            return new Cell[] { Name(i), mine, ph, result };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Hydrolysis", Marks = 1, Ask = "What is the hydrolysis of a salt?",
                Options = new[] { "The reaction of the salt with water", "The salt dissolves in water", "The salt loses its crystal water" },
                Right = 0, Why = "Dissolving only separates the ions. In hydrolysis an ion reacts with water and makes H₃O⁺ or OH⁻.",
                Slips = { new Slip { Option = 1, Code = "hydrolysis-is-dissolving", Help = "NaCl dissolves too, but it has no hydrolysis." } }
            });
            Questions.Add(new Question
            {
                Concept = "Which ion reacts?", Marks = 2, Ask = "Ammonium nitrate, NH₄NO₃, is a fertiliser. Which ion of this salt reacts with water?",
                Options = new[] { "NH₄⁺, because it comes from a weak base", "NO₃⁻, because it comes from a strong acid", "Both ions" },
                Right = 0, Why = "NH₄⁺ is the conjugate acid of the weak base NH₃. NO₃⁻ comes from the strong acid HNO₃ and does not react with water.",
                Slips = { new Slip { Option = 1, Code = "strong-ion-reacts", Help = "Look at KNO₃. Did its nitrate ion change the pH?" }, new Slip { Option = 2, Code = "both-ions", Help = "Look at KNO₃. Did its nitrate ion change the pH?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Write the equation", Marks = 2, Ask = "Potassium ethanoate, CH₃COOK, dissolves in water. Which equation shows its hydrolysis?",
                Options = new[] { "CH₃COO⁻ + H₂O ⇌ CH₃COOH + OH⁻", "K⁺ + 2H₂O ⇌ KOH + H₃O⁺", "CH₃COOH + H₂O ⇌ CH₃COO⁻ + H₃O⁺" },
                Right = 0, Why = "The ethanoate ion takes H⁺ from a water molecule. OH⁻ ions are left, so the solution is basic.",
                Slips = { new Slip { Option = 1, Code = "strong-ion-reacts", Help = "KOH is a strong base, so K⁺ does not react with water." }, new Slip { Option = 2, Code = "acid-not-salt", Help = "This is the ionisation of the acid. The salt gives CH₃COO⁻ ions." } }
            });
            Questions.Add(new Question
            {
                Concept = "Predict the pH", Marks = 2, Ask = "What is true for a solution of ammonium sulphate, (NH₄)₂SO₄?",
                Options = new[] { "pH < 7: salt of a strong acid and a weak base", "pH = 7: salt of a strong acid and a strong base", "pH > 7: salt of a weak acid and a strong base" },
                Right = 0, Why = "H₂SO₄ is a strong acid and NH₃ is a weak base. The NH₄⁺ ions react with water and make H₃O⁺.",
                Slips = { new Slip { Option = 1, Code = "all-salts-neutral", Help = "Is ammonia a strong base?" }, new Slip { Option = 2, Code = "strength-swapped", Help = "Check the lists of strong acids and weak bases on the data sheet." } }
            });
            var options = new[] { "A strong acid and a weak base", "A strong acid and a strong base", "A weak acid and a strong base" };
            int right = known[hidden].Kind < 0 ? 0 : 2;
            Questions.Add(new Question
            {
                Concept = "The unknown salt", Marks = 2, Ask = "Use the pH that you measured for salt X. From which acid and base was it made?",
                Options = options, Right = right, Why = right == 0 ? "Salt X gave an acidic solution, so its positive ion reacts with water and makes H₃O⁺." : "Salt X gave a basic solution, so its negative ion reacts with water and makes OH⁻.",
                Slips = { new Slip { Option = 1, Code = "all-salts-neutral", Help = "Such a salt gives pH 7. Look at the colour of tube X again." }, new Slip { Option = 2 - right, Code = "strength-swapped", Help = "The strong one wins: a strong acid with a weak base gives an acidic solution." } }
            });
            Questions.Add(new Question
            {
                Concept = "Salts at work", Marks = 1, Ask = "A blocked drain is cleaned with washing soda, Na₂CO₃. Why can washing soda help to break down grease?",
                Options = new[] { "Its solution is basic", "Its solution is acidic", "Its solution is neutral" },
                Right = 0, Why = "The carbonate ion makes OH⁻ ions in water. Basic solutions turn grease into soap-like substances that dissolve."
            });
        }
    }
}
