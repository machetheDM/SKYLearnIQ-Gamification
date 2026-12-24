using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A small membrane cell with concentrated sodium chloride solution. Left, the anode: 2Cl⁻ → Cl₂ + 2e⁻. Right, the
    /// cathode: 2H₂O + 2e⁻ → H₂ + 2OH⁻. Only positive ions cross the membrane. Gas volumes are given at STP.
    /// </summary>
    public class BrineElectrolysis : Experiment
    {
        const double Speed = 30, Full = 96, TubeHeight = 1.62;    // s of the experiment in one second; cm³; units for 100 cm³
        static readonly string[] Tests = { "None", "Litmus, left tap", "Litmus, right tap", "Flame, right tap" };
        double seconds, hydrogen, madeChlorine, chlorine, hydroxide, phase, pink, test, flash;
        bool on, indicator, recorded;
        Prop cell, supply, paper, splint, dropper, pipette;
        LabSlider current;
        LabChoice tests;
        Lead red, black;
        Shape leftLiquid, rightLiquid, leftColumn, rightColumn, chlorineGas;
        Emitter bubblesLeft, bubblesRight, leak, drops;
        Sign amps, sodium;
        double dripping = -1;

        public override string Id => "electrolysis-brine";
        public override string Title => "Electrolysis of concentrated salt water";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Make hydrogen, chlorine and sodium hydroxide from salt water in a membrane cell, and test for each one.";
        public override string[] Method => new[]
        {
            "Add phenolphthalein to the right-hand side.", "Set the current and switch on. Watch both electrodes and both gas tubes.",
            "Record the gas volumes at four or more different times.", "Test the gases at the taps: damp blue litmus paper for chlorine, and a flame for hydrogen."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Time that the current flows"), ("Dependent", "Volumes of the two gases, colour of the indicator"), ("Controlled", "Current, concentration of the salt water, temperature") };
        public override string[] Safety => new[] { "Chlorine is poisonous. Work in a fume cupboard.", "Hydrogen explodes when it burns in air. Test only a very small amount.", "Sodium hydroxide burns skin and eyes. Wear goggles." };
        public override string Model => "One second is half a minute. Gas volumes are given at STP. The sodium sulphate only helps the water to conduct. In a factory, fresh brine flows in all the time and the cells are much larger. Coloured dots stand for ions, which are far too small to see.";
        public override string[] DataSheet => new[] { "2H₂O + 2e⁻ ⇌ H₂ + 2OH⁻: −0,83 V", "Na⁺ + e⁻ ⇌ Na: −2,71 V", "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V", "1 mol of gas has a volume of 22,4 dm³ at STP", "M(NaOH) = 40 g·mol⁻¹" };

        protected override void Build()
        {
            Scene.Look(0, 1.75, 0, 9.2, 16, 9);
            cell = Scene.Add("MembraneCell");
            Scene.Add("MeterStool", 0, 0, 1.4);
            supply = Scene.Add("PowerSupply", 0, 1.5, 1.4); supply.Scale = 0.65; supply.Tap = "switch";
            amps = Scene.Display(supply, "Display", 0.2, "7CF29A");
            Scene.Signs.Add(new Sign { Id = "p1", Text = "+", Parent = supply, At = new V3(-0.6, 0.55, -0.64), Size = 0.22, Colour = "B91C1C" });
            Scene.Signs.Add(new Sign { Id = "p2", Text = "−", Parent = supply, At = new V3(-0.2, 0.55, -0.64), Size = 0.22, Colour = "111827" });
            red = new Lead(Scene, Redox.Red, 0.1); black = new Lead(Scene, Redox.Black, 0.1);

            leftLiquid = Scene.Block("DCECF4", 0.4); leftLiquid.At = new V3(-0.635, 0.15, 0); leftLiquid.Scale = new V3(1.22, 1.03, 0.8);
            rightLiquid = Scene.Block("DCECF4", 0.4); rightLiquid.At = new V3(0.635, 0.15, 0); rightLiquid.Scale = new V3(1.22, 1.03, 0.8);
            Shape Column(string colour, double alpha) => Scene.Shape(colour, alpha).Spin(new[] { (0.0, 0.0), (0.134, 0.0), (0.134, 1.0), (0.0, 1.0) }, 22);
            leftColumn = Column("DCECF4", 0.5); rightColumn = Column("DCECF4", 0.5); chlorineGas = Column("C6D65C", 0.35);
            Scene.Label("chlorine side", -0.92, -0.14, -0.7, 0.13); Scene.Label("hydroxide side", 0.92, -0.14, -0.7, 0.13);
            Scene.Label("anode +", -0.5, 0.86, -0.46, 0.12, "B91C1C"); Scene.Label("cathode −", 0.52, 0.86, -0.46, 0.12);
            Scene.Label("membrane", 0, 0.3, -0.46, 0.11, "8A5A00");
            sodium = Scene.Label("", 0, 0.58, -0.46, 0.13, "6D28D9");
            bubblesLeft = Scene.Emit(new Emitter { Colour = "E7EFA6", Size = 0.016, Life = 2.2, Spread = 0.05, Wander = 0.05, Speed = new V3(-0.2, 0.42, 0), Ceiling = 1.17, Alpha = 0.95 });
            bubblesRight = Scene.Emit(new Emitter { Colour = "FFFFFF", Size = 0.016, Life = 2.2, Spread = 0.05, Wander = 0.05, Speed = new V3(0.2, 0.42, 0), Ceiling = 1.17, Alpha = 0.95 });
            leak = Scene.Emit(new Emitter { Size = 0.04, Grow = 0.12, Life = 1.1, Spread = 0.01, Wander = 0.06, Alpha = 0.3 });
            paper = Scene.Add("RedoxLitmus"); paper.Visible = false;
            splint = Scene.Add("RedoxSplint"); splint.Visible = false;
            dropper = Scene.Add("Dropper", 2.15, 0, -0.3); dropper.Tap = "indicator"; Scene.Label("phenolphthalein", 2.15, -0.14, -0.7, 0.12);
            pipette = Scene.Add("RedoxPipette"); pipette.Visible = false; pipette["Fill"].Colour = "F1F5F9";
            drops = Scene.Emit(new Emitter { Colour = "F1F5F9", Size = 0.026, Gravity = 18, Life = 0.4, Alpha = 1 });

            Button("indicator", "Add phenolphthalein on the right", () => { indicator = true; dripping = 0; Message = "Phenolphthalein is colourless in salt water. It turns pink when hydroxide ions form."; }, true).Enabled = () => !indicator;
            current = Slider("current", "Current", 0.5, 2, 0.5, 1, "A"); current.Enabled = () => seconds == 0;
            var sw = Button("switch", "Switch on", () => { on = !on; Message = on ? "Gas forms at both electrodes." : "Switched off."; }, true);
            sw.Text = () => on ? "Switch off" : "Switch on"; sw.Enabled = () => hydrogen < Full;
            tests = Choice("tests", "Test at the taps", Tests, Test); tests.Enabled = () => hydrogen > 5;
            Button("fresh", "Refill the cell", Fresh).Visible = () => hydrogen >= Full;
            Read("Time", () => Num(seconds / 60, 1) + " min");
            Read("Hydrogen", () => Num(hydrogen, 0) + " cm³");
            Read("Chlorine", () => Num(chlorine, 0) + " cm³");
            Table.Columns = new[] { new Column("Time", "min", 1), new Column("Hydrogen", "cm³", 0), new Column("Chlorine", "cm³", 0), new Column("Right-hand liquid") };
            Table.Needed = 4; Table.MaxRows = 8;
            Message = "Concentrated salt water is on the left. The right side holds water with a little sodium sulphate. Add the indicator.";
            Ask(); Questions.Shuffle(Random);
        }

        void Fresh()
        {
            on = false; seconds = hydrogen = madeChlorine = chlorine = hydroxide = pink = 0; indicator = false; tests.Set(0);
            Message = "The cell has fresh liquids. Your readings are still in the table.";
        }

        void Test()
        {
            test = 0; flash = 0;
            Message = tests.Index == 0 ? "The taps are closed." : tests.Index == 3 ? "A little gas comes out near the flame." : "A little gas comes out over the damp paper.";
        }

        protected override void Tick(double dt)
        {
            if (on)
            {
                double step = dt * Speed, e = current.Value * step / Redox.Faraday, volume = e / 2 * 22400;
                if (hydrogen + volume > Full) { on = false; Message = "The gas tubes are full, so the supply switched off. Test the gases, or refill the cell."; }
                else
                {
                    seconds += step; hydrogen += volume; madeChlorine += volume; hydroxide += e;
                    // Some chlorine dissolves in the water before it can collect.
                    chlorine = Math.Max(0, madeChlorine - 5 * (1 - Math.Exp(-madeChlorine / 12)));
                }
            }
            if (tests.Index > 0)
            {
                double before = test; test += dt;
                if (tests.Index == 1 && before < 4.2 && test >= 4.2) Message = "The paper turned red, and then it lost its colour.";
                if (tests.Index == 2 && before < 3 && test >= 3) Message = "The paper stays blue.";
                if (tests.Index == 3 && before < 1.2 && test >= 1.2) { flash = 1; Message = "Pop! The gas burns with a short, high sound."; }
            }
            flash = Math.Max(0, flash - dt * 2.5);
            Draw(dt);
        }

        void Draw(double dt)
        {
            double Gas(double v) => Math.Min(1, v / 100) * TubeHeight;
            void Fill(Shape s, double x, double bottom, double top) { s.At = new V3(x, bottom, 0); s.Scale = new V3(1, Math.Max(0.001, top - bottom), 1); }
            Fill(leftColumn, -0.92, 1.28, 2.99 - Gas(chlorine)); Fill(rightColumn, 0.92, 1.28, 2.99 - Gas(hydrogen));
            Fill(chlorineGas, -0.92, 2.99 - Gas(chlorine), 2.99); chlorineGas.Visible = chlorine > 0.4;
            pink = Ease(pink, indicator && hydroxide > 1e-5 ? Math.Min(1, 0.35 + hydroxide * 260) : 0, 1.5, dt);
            leftLiquid.Colour = leftColumn.Colour = Mix("DCECF4", "E4EDB9", Math.Min(1, madeChlorine / 25));
            rightLiquid.Colour = rightColumn.Colour = Mix("DCECF4", "E0218A", pink);
            rightLiquid.Alpha = 0.4 + 0.25 * pink; rightColumn.Alpha = 0.5 + 0.2 * pink;

            red.Join(supply.Anchor("Plus"), cell.Anchor("Plus")); black.Join(supply.Anchor("Minus"), cell.Anchor("Minus"));
            string a = Num(on ? current.Value : 0, 1); amps.Text = (a.Contains(",") ? a : a + ",0") + " A";
            supply["Knob"].Turn = new V3(0, 0, -200 * (current.Value - 0.5) / 1.5);
            bubblesLeft.At = new V3(-0.47, 0.3, bubble); bubblesRight.At = new V3(0.47, 0.3, bubble); bubble = bubble > 0.28 ? -0.28 : bubble + 0.13;
            bubblesLeft.Rate = bubblesRight.Rate = on ? 22 + 14 * current.Value : 0;

            Scene.Dots.Clear();
            sodium.Text = on ? "Na⁺ →" : "";
            if (on)
            {
                phase += dt * (0.7 + 0.5 * current.Value);
                red.Carry(Scene.Dots, phase, false, 7); black.Carry(Scene.Dots, phase, true, 7);
                for (int i = 0; i < 9; i++)
                {
                    double t = (phase * 0.16 + i / 9.0) % 1, y = 0.28 + 0.085 * (i * 4 % 9), z = -0.3 + 0.06 * (i * 7 % 9), show = Math.Min(1, Math.Min(6 * t, 6 * (1 - t)));
                    Scene.Dots.Add(new Dot { At = new V3(-0.34 + 0.68 * t, y, z), Size = 0.034, Colour = "8B5CF6", Alpha = show });              // Na⁺ crosses to the cathode side
                    Scene.Dots.Add(new Dot { At = new V3(-1.15 + 0.7 * t, y + 0.04, z), Size = 0.034, Colour = "22A34A", Alpha = show });          // Cl⁻ moves to the anode
                    Scene.Dots.Add(new Dot { At = new V3(0.47 + 0.68 * t, y + 0.02, z), Size = 0.034, Colour = "1D4ED8", Alpha = show });          // OH⁻ builds up and stays on the right
                }
            }

            bool litmus = tests.Index == 1 || tests.Index == 2; double side = tests.Index == 1 ? -1 : 1;
            V3 tap = cell.Anchor(tests.Index == 1 ? "TapLeft" : "TapRight");
            paper.Visible = litmus; paper.At = tap + V3.Up * 0.1; paper.Turn = new V3(0, tests.Index == 1 ? 0 : 180, 0);
            paper["Paper"].Colour = tests.Index != 1 ? "4B6FC4" : test < 1.4 ? Mix("4B6FC4", "D9455F", test / 1.2) : Mix("D9455F", "F6F1EC", (test - 1.6) / 2.4);
            splint.Visible = tests.Index == 3; splint.At = tap + new V3(0.03, 0.12, 0); splint["Flame"].Scale = V3.One * (1 + 2.6 * flash); splint["Flame"].Visible = true;
            leak.At = tap; leak.Rate = tests.Index > 0 && test < 5 ? 10 : 0; leak.Colour = side < 0 ? "D3DE7A" : flash > 0 ? "FFB02E" : "FFFFFF"; leak.Speed = new V3(0, 0.35, 0); leak.Alpha = side < 0 ? 0.35 : 0.2;

            if (dripping >= 0)
            {
                dripping += dt; if (dripping > 2.4) dripping = -1;
            }
            // The drops go in through the water pipe on the right.
            pipette.Visible = dripping >= 0; pipette.At = new V3(1.62, 1.25, 0); drops.At = pipette.At; drops.Rate = dripping > 0.5 && dripping < 1.9 ? 6 : 0; drops.Floor = 1.0;
        }
        double bubble = -0.28;

        protected override Cell[] Measure()
        {
            if (seconds == 0) { Message = "No current has flowed yet. Switch on first."; return null; }
            if (Table.Rows.Any(r => Math.Abs(r[0].Number - Math.Round(seconds / 60, 1)) < 0.35)) { Message = "Wait a little longer before the next reading."; return null; }
            Message = !indicator ? "Recorded. You added no indicator, so the right-hand liquid looks the same." : "Recorded. Let the current flow for longer.";
            return new Cell[] { Math.Round(seconds / 60, 1), Math.Round(hydrogen + Wobble(0.8)), Math.Round(Math.Max(0, chlorine + Wobble(0.8))), pink > 0.7 ? "Dark pink" : pink > 0.15 ? "Pink" : "Colourless" };
        }

        public override Graph Graph() => Table.Rows.Count < 2 ? null : new Graph
        {
            Title = "Gas volumes against time", X = "Time (min)", Y = "Volume at STP (cm³)",
            Series =
            {
                new Series { Name = "Hydrogen", Colour = "1D4ED8", Points = Table.Rows.Select(r => (r[0].Number, r[1].Number)).ToList() },
                new Series { Name = "Chlorine", Colour = "4D7C0F", Points = Table.Rows.Select(r => (r[0].Number, r[2].Number)).ToList() }
            }
        };

        double Largest => Table.Rows.Count == 0 ? 56 : Math.Max(1, Table.Rows.Max(r => r[1].Number));

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Half-reaction at the cathode", Marks = 2, Ask = "Which half-reaction takes place at the cathode?",
                Options = new[] { "2H₂O + 2e⁻ → H₂ + 2OH⁻", "Na⁺ + e⁻ → Na", "2Cl⁻ → Cl₂ + 2e⁻", "2H₂O → O₂ + 4H⁺ + 4e⁻" }, Right = 0,
                Why = "Water is a stronger oxidising agent than Na⁺, so water is reduced. The OH⁻ ions turn phenolphthalein pink.",
                Slips = { new Slip { Option = 1, Code = "sodium-forms", Help = "Compare Na⁺ with water on the data sheet. Which is reduced more easily?" }, new Slip { Option = 2, Code = "anode-cathode-swapped", Help = "This is an oxidation. Where does it take place?" }, new Slip { Option = 3, Code = "oxidation-at-cathode", Help = "This half-reaction gives electrons away. What happens at a cathode?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The membrane", Marks = 2, Ask = "Which statement about the membrane is correct?",
                Options = new[] { "Na⁺ ions pass through it, but Cl⁻ and OH⁻ ions do not", "Cl⁻ ions pass through it to the cathode", "Electrons pass through it to the cathode", "Hydrogen and chlorine mix through it" }, Right = 0,
                Why = "The membrane lets positive ions through. So the sodium hydroxide stays pure, and chlorine can't react with it or with the hydrogen.",
                Slips = { new Slip { Option = 1, Code = "ion-direction", Help = "Cl⁻ is negative. Which electrode attracts it?" }, new Slip { Option = 2, Code = "electrons-in-solution", Help = "Electrons move in the leads. What carries charge in a solution?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Net equation", Marks = 2, Ask = "Choose the balanced equation for the whole cell.",
                Options = new[] { "2NaCl + 2H₂O → 2NaOH + H₂ + Cl₂", "NaCl + H₂O → NaOH + H₂ + Cl₂", "2NaCl → 2Na + Cl₂", "2H₂O → 2H₂ + O₂" }, Right = 0,
                Why = "The half-reactions each have two electrons. Add them, and add the two Na⁺ ions.",
                Slips = { new Slip { Option = 1, Code = "not-balanced", Help = "Count the chlorine atoms on each side." }, new Slip { Option = 2, Code = "molten-salt", Help = "That happens in molten salt. What did you find in this solution?" }, new Slip { Option = 3, Code = "water-only", Help = "Which gas bleached the litmus paper?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Amount of sodium hydroxide", Marks = 4, Unit = "mol", Within = 0.03, Ask = "Use the largest volume of hydrogen in your table. Calculate the amount, in mol, of sodium hydroxide that formed.",
                Answer = () => Largest / 22400 * 2,
                Slips =
                {
                    new Slip { Code = "mole-ratio", Value = () => Largest / 22400, Help = "That is the amount of hydrogen. How many OH⁻ ions form with each H₂?" },
                    new Slip { Code = "cm3-not-dm3", Value = () => Largest / 22.4 * 2, Help = "Change cm³ to dm³ first: divide by 1 000." }, new Slip { Code = "ratio-upside-down", Value = () => Largest / 44800, Help = "The ratio is the other way round." }
                },
                Working = () => new[] { $"n(H₂) = V / 22,4 = {Num(Largest / 1000, 3)} ÷ 22,4 = {Sci(Largest / 22400)} mol", "2H₂O + 2e⁻ → H₂ + 2OH⁻, so n(NaOH) = 2 × n(H₂)", $"= {Sci(Largest / 11200)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Comparing the volumes", Marks = 1, Ask = "The equation gives equal volumes of the two gases. Why did you collect a little less chlorine?",
                Options = new[] { "Some chlorine dissolves in the water", "Chlorine molecules are larger", "Fewer electrons flow at the anode" }, Right = 0,
                Why = "Chlorine dissolves in water much better than hydrogen does. The same number of electrons flows at both electrodes."
            });
            Questions.Add(new Question
            {
                Concept = "Uses of the products", Marks = 1, Ask = "Which use belongs to chlorine from this process?",
                Options = new[] { "Making drinking water safe, and making PVC pipes", "Making soap from fats", "Fuel for rockets" }, Right = 0, Why = "Chlorine kills germs in water and is used to make PVC. Sodium hydroxide is used for soap, and hydrogen can be a fuel."
            });
        }

        /// <summary>A small number as 2,5 × 10⁻³.</summary>
        static string Sci(double v)
        {
            int p = (int)Math.Floor(Math.Log10(v));
            return $"{Num(v / Math.Pow(10, p), 2)} × 10{string.Concat(p.ToString().Select(c => c == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']))}";
        }
    }
}
