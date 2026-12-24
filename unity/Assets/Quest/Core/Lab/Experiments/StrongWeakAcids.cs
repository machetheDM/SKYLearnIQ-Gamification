using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Strength is how far an acid ionises. Concentration is how much acid is in each dm³. Two acids at two
    /// concentrations are tested in three ways: conductivity, pH and the rate with magnesium.
    /// </summary>
    public class StrongWeakAcids : AcidsExperiment
    {
        const double Volts = 6, LampOhms = 20, CellConstant = 1, Limit = 30;   // V, Ω, cm⁻¹, s
        static readonly string[] acids = { "Hydrochloric acid", "Ethanoic acid" }, formulas = { "HCl", "CH₃COOH" };
        static readonly double[] amounts = { 1, 0.1 };

        double current, shownPh, gas, clock, level = 1, coil;
        bool reacting, tested, recorded;
        LabChoice acid, amount;
        Prop beaker, flask, lamp, syringe, magnesium, bung;
        Sign ammeter, meterDisplay, watch, beakerName, flaskName;
        Emitter bubbles;
        ParticleLens lens; Shape halo;

        public override string Id => "strong-weak-acids";
        public override string Title => "Strong or weak, concentrated or dilute?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare a strong and a weak acid, each concentrated and dilute, and keep the two ideas apart.";
        public override string[] Method => new[]
        {
            "Choose an acid and a concentration. The beaker and the flask are filled with it.",
            "Look at the lamp, the ammeter and the pH meter. Look at the particles in the lens.",
            "Drop in a coil of magnesium. The syringe collects the gas for 30 s.",
            "Record. Test all four solutions. Change only one thing at a time when you compare."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The acid; its concentration"), ("Dependent", "Current, pH, volume of hydrogen in 30 s"),
            ("Controlled", "Volume of acid, temperature, voltage, distance between the rods, mass and shape of the magnesium")
        };
        public override string[] Safety => new[] { "Acids burn skin and eyes. Wear goggles and rinse splashes with water.", "Hydrogen explodes with air near a flame. Keep flames away.", "Use a low voltage only." };
        public override string Model => "The lens shows only a few particles and leaves out the water molecules. In real ethanoic acid of 1 mol·dm⁻³ only about 4 in every 1 000 molecules are ions at one time, so the lens shows ions too often. The rates with magnesium are estimates. The magnesium runs three times faster than in real life.";
        public override string[] DataSheet => new[] { "HCl + H₂O → H₃O⁺ + Cl⁻", "CH₃COOH + H₂O ⇌ CH₃COO⁻ + H₃O⁺", "pH = −log[H₃O⁺]", "Mg + 2H₃O⁺ → Mg²⁺ + H₂ + 2H₂O" };

        double C => amounts[amount.Index];
        bool Strong => acid.Index == 0;
        double PHNow => Strong ? AcidBase.PH(0, C) : AcidBase.PH(0, 0, new AcidBase.Weak(C, 0, AcidBase.Ethanoic));
        double Ions => Math.Pow(10, -PHNow);

        /// <summary>In mA. The solution and the lamp are in series. Molar conductivities: H⁺ 350, Cl⁻ 76, CH₃COO⁻ 41 S·cm²·mol⁻¹.</summary>
        double CurrentNow()
        {
            double conductivity = Ions / 1000 * (350 + (Strong ? 76 : 41));
            return 1000 * Volts / (LampOhms + CellConstant / conductivity);
        }

        /// <summary>cm³ of hydrogen per second. Mostly from H₃O⁺, and a little straight from the molecules of the weak acid.</summary>
        double RateNow => 1.2 * Ions + (Strong ? 0 : 0.075 * (C - Ions));

        protected override void Build()
        {
            Scene.Look(-0.05, 2.75, 0, 15, 5, 9);
            var supply = Scene.Add("PowerSupply", -4.15, 0, 1.35);
            Scene.Display(supply, "Display", 0.24, "8CF5B0").Text = "6 V ~";
            lamp = Scene.Add("Lamp", -4.05, 0, -0.95); lamp.Scale = 1.25;
            halo = Scene.Shape("FFE27A", 0.5, true).Ball(0.26); halo.At = lamp.Place(new V3(0, 0.62, 0));
            var meter = Scene.Add("Meter", -1.2, 0, 0.75); ammeter = Scene.Display(meter, "Display", 0.19);
            beaker = Scene.Add("Beaker", -2.5, 0, -0.1); beaker.Tap = "acid";
            var rods = Scene.Add("ElectrodePair", -2.5, 0.99, -0.1);
            var probe = Scene.Add("PhProbe", -2.42, 0.24, -0.33); probe.Turn = new V3(-7, 0, -9);
            var ph = Scene.Add("PhMeter", 0.1, 0, -0.35); meterDisplay = Scene.Display(ph, "Display", 0.24);
            Scene.Cable(probe.Anchor("Cable"), ph.Anchor("Socket"), "1F2937", 0.3);
            Scene.Cable(supply.Anchor("Plus"), lamp.Anchor("A"), "DC2626", 0.2);
            Scene.Cable(lamp.Anchor("B"), rods.Anchor("A"), "DC2626", 0.3);
            Scene.Cable(rods.Anchor("B"), meter.Anchor("Plus"), "1F2937", 0.25);
            Scene.Cable(meter.Anchor("Minus"), supply.Anchor("Minus") + new V3(0, 0, 0), "1F2937", 0.7);

            flask = Scene.Add("Flask", 1.6, 0, 0); flask.Tap = "magnesium";
            bung = Scene.Add("SideBung", 1.6, 1.36, 0);
            magnesium = Scene.Add("MagnesiumCoil", 2.1, 0.12, -1.0); magnesium.Tap = "magnesium"; magnesium.Scale = 1.3;
            var stand = Scene.Add("Stand", 3.45, 0, 0.1); stand["Clamp"].Move = new V3(0, 2.55, 0);
            syringe = Scene.Add("GasSyringe", 3.4, 2.55, 0.1);
            var end = bung.Anchor("End"); var into = syringe.Anchor("Nozzle");
            V3 p1 = end + new V3(0.65, 0, 0), p2 = into - new V3(0.65, 0, 0);
            Scene.Shape("7C8A96").Tube(Enumerable.Range(0, 17).Select(i => i / 16.0).Select(t => V3.Lerp(V3.Lerp(V3.Lerp(end, p1, t), V3.Lerp(p1, p2, t), t), V3.Lerp(V3.Lerp(p1, p2, t), V3.Lerp(p2, into, t), t), t)).ToList(), 0.034);
            var stop = Scene.Add("Stopwatch", 3.1, 0, -0.9); watch = Scene.Display(stop, "Display", 0.17, "8CF5B0");
            bubbles = Scene.Emit(new Emitter { Size = 0.022, Colour = "FFFFFF", Speed = new V3(0, 0.45, 0), Spread = 0.1, Wander = 0.12, Life = 2, Alpha = 0.95 });
            beakerName = Scene.Label("", -2.5, 2.2, -0.1, 0.2); flaskName = Scene.Label("", 0.7, 1.95, 0, 0.2);
            lens = new ParticleLens(Scene, 1.3, 4.7, 0.6, -58, false, 1.1);

            acid = Choice("acid", "Acid", acids, Fill); amount = Choice("concentration", "Concentration", new[] { "1,0 mol·dm⁻³", "0,1 mol·dm⁻³" }, Fill);
            acid.Enabled = amount.Enabled = () => !Busy && !reacting;
            Button("magnesium", "Drop in the magnesium", Drop, true).Enabled = () => !Busy && !reacting && !tested;
            Read("Current", () => Num(current, current < 20 ? 1 : 0) + " mA"); Read("pH", () => One(shownPh)); Read("Gas", () => One(gas) + " cm³");
            Table.Columns = new[] { new Column("Acid"), new Column("Concentration", "mol·dm⁻³", 1), new Column("Current", "mA", 1), new Column("pH", "", 1), new Column("Gas in 30 s", "cm³", 1) };
            Table.Needed = 4; Table.MaxRows = 8;
            Set(); shownPh = PHNow; current = CurrentNow();
            Message = "The beaker and the flask hold the same acid. Look at the lamp and the meters, then drop in the magnesium.";
            Ask();
        }

        void Set()
        {
            tested = recorded = false; gas = clock = 0; coil = 1;
            magnesium.At = new V3(2.1, 0.12, -1.0); magnesium.Turn = V3.Zero; bung.At = flask.Anchor("Mouth");
            beakerName.Text = flaskName.Text = $"{formulas[acid.Index]}\n{amount.Picked}";
            if (Strong) lens.Show(("H₃O⁺", amount.Index == 0 ? 20 : 2), ("Cl⁻", amount.Index == 0 ? 20 : 2));
            else { lens.Show(("CH₃COOH", amount.Index == 0 ? 20 : 2)); lens.Splits("CH₃COOH", "H₃O⁺", "CH₃COO⁻"); }
        }

        void Fill()
        {
            Then(0.45, k => level = 1 - k);
            Then(Set);
            Then(0.55, k => level = k);
            Then(() => Message = $"{acid.Picked}, {amount.Picked}. What does the lens show?");
        }

        void Drop()
        {
            Message = "Magnesium goes into the flask.";
            Carry(0.35, bung, flask.Anchor("Mouth") + new V3(0.1, 0.55, 0), new V3(0, 0, -15));
            Carry(0.4, magnesium, flask.Anchor("Mouth") + V3.Up * 0.25, new V3(0, 40, 0), 0.4);
            Carry(0.35, magnesium, flask.Place(new V3(0, 0.12, 0)), new V3(70, 60, 0));
            Carry(0.3, bung, flask.Anchor("Mouth"), V3.Zero);
            Then(() => { reacting = true; Message = "The stopwatch is running. The syringe collects hydrogen."; });
        }

        protected override void Tick(double dt)
        {
            StepMoves(dt); lens.Step(dt);
            beaker.Liquid.Volume = 185 * level; flask.Liquid.Volume = 70 * level;
            beaker.Liquid.Colour = flask.Liquid.Colour = "D6ECF5";
            bool wet = level > 0.6;
            current = Ease(current, wet ? CurrentNow() : 0, 9, dt); shownPh = wet ? Ease(shownPh, PHNow, 5, dt) : shownPh;
            // The power in the lamp decides how brightly it shines. Below a tenth of its power it does not glow at all.
            double power = current / 1000 * current / 1000 * LampOhms / (Volts * Volts / LampOhms);
            double glow = Math.Min(1, Math.Max(0, (power - 0.02) * 1.6));
            lamp["Filament"].Glow = glow * 3; lamp["Filament"].Colour = Mix("8A6A3A", "FFE9A8", Math.Min(1, glow * 1.6));
            halo.Alpha = 0.12 + 0.55 * glow; halo.Visible = glow > 0.02; double size = 0.75 + 0.6 * glow; halo.Scale = new V3(size, size, size);

            if (reacting)
            {
                clock = Math.Min(Limit, clock + dt * 3);
                // The coil loses mass: 100 cm³ of hydrogen would use up all of it.
                gas = RateNow * clock; coil = Math.Pow(1 - gas / 110, 0.5);
                if (clock >= Limit) { reacting = false; tested = true; gas = Math.Max(0.5, Math.Round((gas + Wobble(0.25)) * 2) / 2);   // every acid makes some gas, so a small error never hides it
                    Message = "30 s are over. Record the results for this solution."; }
            }
            magnesium["Ribbon"].Scale = new V3(coil, coil, coil);
            bubbles.At = magnesium.At; bubbles.Ceiling = flask.Surface.Y;
            bubbles.Rate = reacting ? Math.Min(70, 2 + RateNow * 58) : 0;
            syringe["Plunger"].Move = new V3(1.6 * gas / 100, 0, 0);
            ammeter.Text = Num(current, current < 20 ? 1 : 0) + " mA"; meterDisplay.Text = "pH " + One(shownPh); watch.Text = Num(clock, 0) + " s";
        }

        protected override Cell[] Measure()
        {
            if (Busy || reacting) { Message = "Wait until the test is finished."; return null; }
            if (!tested) { Message = "Test this solution with magnesium too, then record."; return null; }
            if (recorded) { Message = "You have already recorded this solution. Choose another one."; return null; }
            recorded = true;
            Message = Table.Rows.Count < 3 ? "Now choose another solution. Change only the acid, or only the concentration." : "Compare rows that differ in only one thing.";
            return new Cell[] { acids[acid.Index], C, Math.Round(CurrentNow() * (1 + Wobble(0.01)), 1), Math.Abs(Math.Round(PHNow, 1)), gas };
        }

        static readonly double WeakPh = Math.Round(AcidBase.PH(0, 0, new AcidBase.Weak(1, 0, AcidBase.Ethanoic)), 1);

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Strong acid", Marks = 1, Ask = "What makes hydrochloric acid a strong acid?",
                Options = new[] { "It ionises almost completely in water", "There is a lot of it in each dm³ of solution", "Its pH is always 1" },
                Right = 0, Why = "Strength tells how far an acid ionises. It does not tell how much acid there is.",
                Slips = { new Slip { Option = 1, Code = "strength-is-concentration", Help = "That is concentration." } }
            });
            Questions.Add(new Question
            {
                Concept = "Name the solution", Marks = 2, Ask = "Which description fits the 1,0 mol·dm⁻³ ethanoic acid?",
                Options = new[] { "A concentrated solution of a weak acid", "A dilute solution of a weak acid", "A concentrated solution of a strong acid", "A dilute solution of a strong acid" },
                Right = 0, Why = "Compared with the 0,1 mol·dm⁻³ solution it holds more acid in each dm³, so it is more concentrated. But only a few of its molecules ionise, so the acid is weak.",
                Slips =
                {
                    new Slip { Option = 1, Code = "weak-means-dilute", Help = "Look at the number of particles in the lens for 1,0 and for 0,1 mol·dm⁻³." },
                    new Slip { Option = 2, Code = "strength-is-concentration", Help = "How many of the molecules in the lens split into ions?" },
                    new Slip { Option = 3, Code = "both-mixed-up", Help = "Think about the two ideas one at a time: how much acid, and how far it ionises." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "[H₃O⁺] from pH", Marks = 3, Unit = "mol·dm⁻³", Within = 0.03, Ask = $"The pH of 1,0 mol·dm⁻³ ethanoic acid is {Num(WeakPh)}. Calculate the concentration of its H₃O⁺ ions.",
                Answer = () => Math.Pow(10, -WeakPh),
                Slips = { new Slip { Code = "used-acid-concentration", Value = () => 1, Help = "Only a small part of the acid ionises. Use the pH." }, new Slip { Code = "pH-not-power", Value = () => WeakPh, Help = "pH is a logarithm. Undo it with 10 to the power −pH." } },
                Working = () => new[] { "pH = −log[H₃O⁺]", $"[H₃O⁺] = 10<sup>−{Num(WeakPh)}</sup>", $"= {Num(Math.Pow(10, -WeakPh), 4)} mol·dm⁻³", "This is far less than 1,0 mol·dm⁻³, so very little of the acid is ionised." }
            });
            Questions.Add(new Question
            {
                Concept = "A fair comparison", Marks = 2, Ask = "Which two solutions must you compare to see the effect of strength only?",
                Options = new[] { "0,1 mol·dm⁻³ HCl and 0,1 mol·dm⁻³ CH₃COOH", "1,0 mol·dm⁻³ HCl and 0,1 mol·dm⁻³ HCl", "1,0 mol·dm⁻³ HCl and 0,1 mol·dm⁻³ CH₃COOH" },
                Right = 0, Why = "The concentration is the same, so any difference in current, pH or rate comes from the strength of the acid.",
                Slips = { new Slip { Option = 1, Code = "compared-concentration", Help = "Here the acid is the same. What did you change?" }, new Slip { Option = 2, Code = "two-variables", Help = "Two things are different here, so you can't tell which one causes the effect." } }
            });
            Questions.Add(new Question
            {
                Concept = "Adding water", Marks = 2, Ask = "Water is added to hydrochloric acid until it is 0,000 1 mol·dm⁻³. What is the solution now?",
                Options = new[] { "Dilute, but still a strong acid", "A weak acid, because its pH is higher", "Neutral, because it is mostly water" },
                Right = 0, Why = "Almost all the HCl is still ionised, so it is still a strong acid. There is just less of it in each dm³. Its pH is 4.",
                Slips = { new Slip { Option = 1, Code = "weak-means-dilute", Help = "Do the HCl molecules stop ionising when you add water?" }, new Slip { Option = 2, Code = "dilute-means-neutral", Help = "It still has more H₃O⁺ than pure water." } }
            });
            Questions.Add(new Question
            {
                Concept = "Neutralising", Marks = 2, Ask = "You titrate 25 cm³ of 0,1 mol·dm⁻³ HCl and 25 cm³ of 0,1 mol·dm⁻³ CH₃COOH with the same sodium hydroxide. Which one needs more base?",
                Options = new[] { "Both need the same volume", "HCl needs more, because it is strong", "CH₃COOH needs more, because it is weak" },
                Right = 0, Why = "Both samples hold the same number of moles of acid. As the base uses up H₃O⁺, more ethanoic acid molecules ionise until all have reacted.",
                Slips = { new Slip { Option = 1, Code = "strong-needs-more", Help = "Calculate n = cV for each acid." }, new Slip { Option = 2, Code = "weak-needs-more", Help = "Calculate n = cV for each acid." } }
            });
        }
    }
}
