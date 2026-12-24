using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The formal galvanic cell. First zinc and copper with a motor to run, then other metals and an unknown one.
    /// The reading is E(red lead) − E(black lead), each half-cell following the Nernst equation at 25 °C.
    /// </summary>
    public class GalvanicCell : Experiment
    {
        const double Volume = 0.315, Resistance = 55, Day = 86400;   // dm³ in each beaker, Ω of the cell and motor together, s

        /// <summary>One side of the cell.</summary>
        class Half
        {
            public Metal Metal;
            public double Concentration = 1, Strip, Coat, Cloud;     // mol·dm⁻³, moles of metal in the solution that have dissolved, moles deposited, 0 to 1
            public Prop Jar, Electrode;
            public Sign Label, Pole;
            public Emitter Specks, Bubbles;
            public double X;
            public double Potential => Metal.Potential + 0.0592 / Metal.Charge * Math.Log10(Concentration) - 0.05 * Cloud;
        }

        static readonly string[] Names = { "Mg", "Zn", "Fe", "Pb", "Cu", "Ag", "X" };
        Metal unknown;
        Half left, right;
        LabChoice leftMetal, rightMetal, bridge, lead;
        Prop meter, tube, fan;
        Lead red, black, motorIn, motorOut;
        Sign display, salt, ions, electrons;
        double shown, error, days, phase, rest;
        bool running, more;

        public override string Id => "galvanic-cell";
        public override string Title => "Build a galvanic cell and measure its emf";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find out what a galvanic cell needs, and how the choice of metals affects its emf.";
        public override string[] Method => new[]
        {
            "Connect the voltmeter leads to the zinc and copper strips. Put a salt bridge between the beakers.",
            "Record the emf. If the reading is negative, the leads are the wrong way round.",
            "Run the motor for some days. Watch the strips, the blue colour and the ions. Then read the emf again.",
            "Try other pairs of metals. Record at least three more pairs. One of them must have the unknown metal X.",
            "Compare each emf with E°<sub>cell</sub> from the table of standard reduction potentials."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Metals (and their ions) in the two half-cells"), ("Dependent", "Reading on the voltmeter"),
            ("Controlled", "Concentration of the solutions (1 mol·dm⁻³), temperature (25 °C)")
        };
        public override string[] Safety => new[]
        {
            "Lead and copper solutions are poisonous. Wash your hands, and don't pour them down the drain.",
            "Silver nitrate stains skin and hurts eyes. Wear gloves and goggles."
        };
        public override string Model => "The strips are clean and the solutions are fresh. In a real laboratory magnesium has an oxide layer and reacts with the water, so its cells read much lower than here. One second with the motor is one day, because a small cell takes weeks to use up its ions.";
        public override string[] DataSheet => new[]
        {
            "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "Mg²⁺ + 2e⁻ ⇌ Mg: −2,36 V", "Al³⁺ + 3e⁻ ⇌ Al: −1,66 V", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V",
            "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Pb²⁺ + 2e⁻ ⇌ Pb: −0,13 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V"
        };

        protected override void Build()
        {
            // Cadmium, nickel or tin, under the name X.
            var (potential, solution) = new[] { (-0.40, "DCECF4"), (-0.27, "7CC79B"), (-0.14, "DCECF4") }[Random.Next(3)];
            unknown = new Metal { Name = "X", Symbol = "X", Ion = "X²⁺", Charge = 2, Potential = potential, MolarMass = 60, Colour = "B7B3AA", Solution = solution };

            Scene.Look(0, 1.5, 0, 9.6, 8, 11);
            left = Make(-1); right = Make(1);
            tube = Scene.Add("SaltBridge"); tube.Tap = "bridge";
            Scene.Add("MeterStool", 0, 0, 1.05);
            meter = Scene.Add("Meter", 0, 1.5, 1.05); meter.Tap = "lead";
            display = Scene.Display(meter, "Display", 0.21);
            Scene.Label("V", 0, 0, 0, 0.15).Parent = meter; Scene.Signs.Last().At = new V3(0.42, 0.72, -0.2);
            fan = Scene.Add("CellFan", 0, 0, -1.25); fan.Tap = "motor"; fan.Visible = false;
            red = new Lead(Scene, Redox.Red, 0.35); black = new Lead(Scene, Redox.Black, 0.35);
            motorIn = new Lead(Scene, "64748B", 0.1); motorOut = new Lead(Scene, "64748B", 0.1);
            salt = Scene.Label("", 0, 1.17, -0.1, 0.13);
            ions = Scene.Label("", 0, 0.96, -0.1, 0.13, "334155");
            electrons = Scene.Label("", 0, 0.62, -1.3, 0.14, "8A5A00");

            leftMetal = Choice("left", "Metal on the left", Names, Fresh); leftMetal.Index = 1; leftMetal.Visible = () => more;
            rightMetal = Choice("right", "Metal on the right", Names, Fresh); rightMetal.Index = 4; rightMetal.Visible = () => more;
            bridge = Choice("bridge", "Salt bridge", new[] { "None", "KNO₃", "KCl" }, () =>
            {
                running = false; rest = 0; Wrong();
                Message = bridge.Index == 0 ? "Without the bridge there is a gap in the circuit." : "The bridge is in place. Potassium and " + (bridge.Index == 1 ? "nitrate" : "chloride") + " ions can move through it.";
            });
            lead = Choice("lead", "Red lead of the voltmeter", new[] { "Loose", "Left", "Right" }, () =>
            {
                running = false; Wrong();
                Message = lead.Index == 0 ? "The leads are loose." : $"The red lead is on the {(lead.Index == 1 ? "left" : "right")} strip. The black lead is on the other one.";
            });
            var motor = Button("motor", "Run the motor", () =>
            {
                running = !running; fan.Visible = true;
                Message = running ? "The motor lets a current flow. The voltmeter on its own takes almost none." : "The motor is off. Read the emf now.";
            });
            motor.Text = () => running ? "Stop the motor" : "Run the motor";
            motor.Enabled = () => Complete && left.Metal.Symbol == "Zn" && right.Metal.Symbol == "Cu" && right.Concentration > 0.06;
            motor.Visible = () => !more;
            var next = Button("more", "Try other metals", () => { more = true; Fresh(); Message = "Fresh beakers. Choose a metal for each side."; }, true);
            next.Visible = () => !more; next.Enabled = () => Table.Rows.Count > 0;

            Read("Voltmeter", () => Num(shown, 2) + " V");
            Read("Time with the motor", () => Num(days, 1) + " days");
            Readings.Last().Name = "Motor has run for";
            Table.Columns = new[] { new Column("Left"), new Column("Right"), new Column("Bridge"), new Column("Red lead"), new Column("Reading", "V") };
            Table.Needed = 4; Table.MaxRows = 10;
            Fresh();
            Message = "Connect the leads and add a salt bridge.";
            Ask(); Questions.Shuffle(Random);
        }

        Half Make(int side)
        {
            var h = new Half { X = side };
            h.Jar = Scene.Add("CellBeaker", side); h.Jar.Liquid.Volume = 315;
            h.Electrode = Scene.Add("MetalStrip", side * 1.12, 0.13, 0, side < 0 ? 0 : 180);
            h.Label = Scene.Label("", side * 1.05, 0.1, -0.62, 0.15);
            h.Pole = Scene.Label("", side * 1.5, 1.62, 0, 0.15);
            h.Specks = Scene.Emit(new Emitter { At = new V3(side * 0.74, 0.24, 0), Colour = "FFFFFF", Size = 0.022, Life = 5, Spread = 0.05, Wander = 0.07, Speed = new V3(side * 0.02, -0.05, 0), Floor = 0.07, Alpha = 1 });
            h.Bubbles = Scene.Emit(new Emitter { Colour = "FFFFFF", Size = 0.014, Life = 2, Spread = 0.13, Speed = new V3(0, 0.35, 0), Ceiling = 0.6, Alpha = 0.7 });
            return h;
        }

        Metal Find(int index) => Names[index] == "X" ? unknown : Redox.Get(Names[index]);

        /// <summary>New strips and new solutions.</summary>
        void Fresh()
        {
            running = false; days = 0; rest = 0;
            foreach (var (h, m) in new[] { (left, Find(leftMetal.Index)), (right, Find(rightMetal.Index)) })
            {
                h.Metal = m; h.Concentration = 1; h.Strip = h.Coat = h.Cloud = 0; h.Specks.Clear(); h.Bubbles.Clear();
                h.Label.Text = m.Symbol + " in " + m.Ion;
                h.Electrode["Dipped"].Colour = h.Electrode["Top"].Colour = m.Colour;
            }
            Wrong();
            Message = left.Metal == right.Metal ? "Both sides are the same metal, so there is no difference in potential." : "Fresh strips and solutions, 1 mol·dm⁻³.";
        }
        void Wrong() => error = Wobble(0.014);

        bool Complete => bridge.Index > 0 && lead.Index > 0;
        Half RedSide => lead.Index == 1 ? left : right;
        Half BlackSide => lead.Index == 1 ? right : left;
        double Emf => left.Metal == right.Metal ? 0 : RedSide.Potential - BlackSide.Potential;
        Half Anode => left.Potential <= right.Potential ? left : right;
        Half Cathode => Anode == left ? right : left;
        bool Solid(Half h) => bridge.Index == 2 && (h.Metal.Symbol == "Ag" || h.Metal.Symbol == "Pb");
        bool Live => Complete && left.Metal != right.Metal;

        protected override void Tick(double dt)
        {
            // With the motor, only part of the emf is left across the strips.
            double current = running ? Math.Abs(Emf) / Resistance : 0;
            if (running)
            {
                days += dt;
                double moles = current * dt * Day / (2 * Redox.Faraday);
                Anode.Concentration += moles / Volume; Anode.Strip += moles;
                Cathode.Concentration -= moles / Volume; Cathode.Coat += moles;
                if (Cathode.Concentration <= 0.06) { running = false; Message = "Most of the copper(II) ions are used up. The motor has stopped. Read the emf."; }
            }
            foreach (var h in new[] { left, right })
            {
                if (Solid(h) && h.Cloud == 0) Message = $"A white solid forms where the bridge meets the {h.Metal.Ion} ions. The reading is not reliable.";
                if (Solid(h)) h.Cloud = Math.Min(1, h.Cloud + dt / 12 + 1e-6);
            }

            rest += dt;
            double target = !Complete || left.Metal == right.Metal ? 0 : (Emf + error) * (running ? 0.6 : 1);
            shown = Ease(shown, target, 5, dt); if (Math.Abs(shown) < 0.004) shown = 0;
            display.Text = shown.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',').Replace('-', '−');
            Draw(dt, current);
        }

        void Draw(double dt, double current)
        {
            tube.At = bridge.Index > 0 ? V3.Zero : new V3(0, 0.09, -2.1); tube.Turn = bridge.Index > 0 ? V3.Zero : new V3(90, 0, 0);
            tube["Filling"].Colour = bridge.Index == 0 ? "C8D3D9" : "EFF3F4";
            salt.Text = bridge.Index > 0 ? bridge.Picked + " salt bridge" : ""; salt.At = new V3(0, 1.17, -0.1);
            fan["Fan"].Turn = new V3(0, 0, spin += current * 18000 * dt);

            V3 l = left.Electrode.Anchor("Clip"), r = right.Electrode.Anchor("Clip"), plus = meter.Anchor("Plus"), minus = meter.Anchor("Minus");
            red.Join(plus, lead.Index == 0 ? new V3(-0.75, 0.03, -0.7) : lead.Index == 1 ? l : r);
            black.Join(minus, lead.Index == 0 ? new V3(0.75, 0.03, -0.7) : lead.Index == 1 ? r : l);
            motorIn.Visible = motorOut.Visible = running;
            if (running) { motorIn.Join(l, fan.Anchor("A")); motorOut.Join(fan.Anchor("B"), r); }

            Scene.Dots.Clear();
            phase += dt * (running ? 1.6 : 0.35);
            if (running)
            {
                motorIn.Carry(Scene.Dots, phase, Anode == left, 8); motorOut.Carry(Scene.Dots, phase, Anode == left, 8);
                electrons.Text = Anode == left ? "electrons →" : "← electrons";
            }
            else electrons.Text = "";
            if (Live)
            {
                // Negative ions go to the anode side and positive ions to the cathode side.
                double toRight = Anode == left ? 1 : -1;
                var path = Enumerable.Range(0, 15).Select(i => { double t = i / 14.0 * 2 - 1; return Math.Abs(t) > 0.62 ? new V3(Math.Sign(t) * 0.74, 0.2 + (1 - Math.Abs(t)) / 0.38 * 0.98, -0.06) : new V3(t / 0.62 * 0.6, 1.4, -0.06); }).ToList();
                double slow = running ? phase * 0.5 : phase * 0.35; int n = running ? 7 : 3;
                Redox.Along(Scene.Dots, path.Select(p => p + new V3(0, 0.022, 0)).ToList(), toRight * slow, n, "9333EA", 0.042);
                Redox.Along(Scene.Dots, path.Select(p => p - new V3(0, 0.022, 0)).ToList(), -toRight * slow + 0.5, n, bridge.Index == 1 ? "EA580C" : "16A34A", 0.042);
                string negative = bridge.Index == 1 ? "NO₃⁻" : "Cl⁻";
                ions.Text = Anode == left ? $"← {negative}    K⁺ →" : $"← K⁺    {negative} →";
                if (running) foreach (var h in new[] { left, right }) Around(h, h == Anode);
            }
            else ions.Text = "";
            foreach (var h in new[] { left, right })
            {
                h.Pole.Text = running ? h == Anode ? "− anode" : "+ cathode" : "";
                h.Jar.Liquid.Colour = Mix(Mix("DCECF4", h.Metal.Solution, h.Metal.Symbol == "Zn" ? 1 : Math.Pow(h.Concentration, 0.8)), "F8FAFC", h.Cloud * 0.55);
                h.Jar.Liquid.Alpha = 0.5 + h.Cloud * 0.3 + (h.Metal.Symbol == "Cu" ? 0.12 * h.Concentration : 0);
                // The dipped part of the strip holds about 0,9 mol of zinc.
                double kept = Math.Sqrt(Math.Max(0.05, 1 - h.Strip / 0.6));
                h.Electrode["Dipped"].Scale = new V3(0.35 + 0.65 * kept, 1, kept);
                h.Electrode["Coat"].Visible = h.Coat > 0.002;
                double grown = Math.Min(1, h.Coat / 0.3);
                h.Electrode["Coat"].Scale = new V3(0.95 + 0.17 * grown, 1, 0.78 + 0.9 * grown);
                h.Electrode["Coat"].Colour = "B4582F";
                h.Specks.Rate = Solid(h) ? 14 : 0;
                h.Bubbles.At = new V3(h.X * 1.12, 0.16, 0); h.Bubbles.Rate = h.Metal.Symbol == "Mg" ? 10 : 0;
            }
        }
        double spin;

        /// <summary>Metal ions leaving the anode, or reaching the cathode.</summary>
        void Around(Half h, bool leaving)
        {
            for (int i = 0; i < 7; i++)
            {
                double t = (phase * 0.35 + i / 7.0) % 1, k = leaving ? t : 1 - t, a = i * 2.4;
                var from = new V3(h.X * 1.12 + 0.13 * Math.Cos(a), 0.2 + 0.055 * i, -0.05);
                Scene.Dots.Add(new Dot { At = from + new V3(0.17 * Math.Cos(a) * k, 0.05 * Math.Sin(a * 3) * k, -0.24 * k), Size = 0.035, Colour = leaving ? "8D99A3" : "1D5FBF", Alpha = Math.Min(1, 6 * (1 - k)) });
            }
        }

        protected override Cell[] Measure()
        {
            if (lead.Index == 0) { Message = "The leads are loose. Connect the voltmeter first."; return null; }
            if (bridge.Index == 0) { Message = "The reading is 0,00 V. Something in the circuit is missing."; return null; }
            if (left.Metal == right.Metal) { Message = "The two sides are the same. Choose two different metals."; return null; }
            if (running) { Message = "Stop the motor first. The voltmeter gives the emf only when almost no current flows."; return null; }
            string a = left.Metal.Symbol, b = right.Metal.Symbol, salts = bridge.Picked, on = lead.Picked;
            double value = Math.Round(Emf + error, 2);
            if (Table.Rows.Any(q => q[0].Text == a && q[1].Text == b && q[2].Text == salts && q[3].Text == on && Math.Abs(q[4].Number - value) < 0.005)) { Message = "You have already recorded this cell."; return null; }
            Message = value < 0 ? "The reading is negative: the red lead is on the negative electrode. Swap the leads, or keep the minus sign." : !more ? "Recorded. Run the motor to see the cell work, or try other metals." : "Recorded. Try another pair.";
            Table.Needed = Math.Min(Table.MaxRows, a == "X" || b == "X" || Unknown != null ? 4 : Math.Max(4, Table.Rows.Count + 2));
            if (Table.Rows.Count >= 3 && Table.Needed > 4) Message = "Recorded. You still need a cell with the unknown metal X.";
            return new Cell[] { a, b, salts, on, value };
        }

        // ---- results
        /// <summary>The learner's row with the unknown metal, or null.</summary>
        Cell[] Unknown => Table.Rows.FirstOrDefault(r => (r[0].Text == "X" || r[1].Text == "X") && r[2].Text == "KNO₃") ?? Table.Rows.FirstOrDefault(r => r[0].Text == "X" || r[1].Text == "X");
        static string RedMetal(Cell[] r) => r[3].Text == "Left" ? r[0].Text : r[1].Text;
        static string BlackMetal(Cell[] r) => r[3].Text == "Left" ? r[1].Text : r[0].Text;
        double Other => Redox.Get(Unknown == null ? "Cu" : RedMetal(Unknown) == "X" ? BlackMetal(Unknown) : RedMetal(Unknown)).Potential;
        bool UnknownIsRed => Unknown != null && RedMetal(Unknown) == "X";
        double Reading => Unknown == null ? 0.34 - unknown.Potential : Unknown[4].Number;
        /// <summary>The potential of X from the learner's own reading. Without one, a cell with copper is used.</summary>
        double Found => UnknownIsRed ? Other + Reading : Other - Reading;
        string[] FoundWorking()
        {
            bool cathode = UnknownIsRed == Reading > 0;   // X is the cathode if the red lead is on it and the reading is positive
            double size = Math.Abs(Reading);
            return new[]
            {
                (Unknown == null ? "You have no reading for X. With copper it would give " : "Your reading: ") + Num(size, 2) + " V, with X as the " + (cathode ? "cathode" : "anode") + ".",
                "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>",
                cathode ? $"{Num(size, 2)} = E°<sub>X</sub> − ({Num(Other, 2)})" : $"{Num(size, 2)} = ({Num(Other, 2)}) − E°<sub>X</sub>",
                $"E°<sub>X</sub> = {Num(Found, 2)} V"
            };
        }

        public override Graph Graph()
        {
            var points = Table.Rows.Where(r => r[0].Text != "X" && r[1].Text != "X").Select(r => (Math.Abs(Redox.Get(r[0].Text).Potential - Redox.Get(r[1].Text).Potential), Math.Abs(r[4].Number))).ToList();
            return points.Count < 2 ? null : new Graph { Title = "Is the measured emf equal to E°cell?", X = "E°cell from the table (V)", Y = "Measured emf (V)", Series = { new Series { Points = points, Fit = true } } };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The salt bridge", Marks = 1, Ask = "Without the salt bridge the voltmeter reads zero. What does the bridge do?",
                Options = new[] { "It completes the circuit and keeps both solutions neutral", "It carries electrons from one beaker to the other", "It lets the two metal ions mix" },
                Right = 0, Why = "Ions move through the bridge. They complete the circuit and balance the charge in each half-cell. Electrons move only in the metal leads.",
                Slips = { new Slip { Option = 1, Code = "electrons-in-bridge", Help = "Electrons do not move through a solution. Think about what does." } }
            });
            Questions.Add(new Question
            {
                Concept = "Half-reaction at the anode", Marks = 2, Ask = "Which half-reaction takes place at the anode of the zinc–copper cell?",
                Options = new[] { "Zn → Zn²⁺ + 2e⁻", "Cu²⁺ + 2e⁻ → Cu", "Zn²⁺ + 2e⁻ → Zn", "Cu → Cu²⁺ + 2e⁻" }, Right = 0,
                Why = "Oxidation takes place at the anode. Zinc loses electrons and goes into solution, so the strip gets thinner. The anode is the negative electrode.",
                Slips =
                {
                    new Slip { Option = 1, Code = "anode-cathode-swapped", Help = "That is a reduction. Which process takes place at the anode?" }, new Slip { Option = 2, Code = "reduction-at-anode", Help = "Did the zinc strip get thicker or thinner?" },
                    new Slip { Option = 3, Code = "wrong-metal-oxidised", Help = "Which of the two metals became thinner?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "E° of a cell", Marks = 3, Unit = "V", Within = 0, WithinAmount = 0.011, Ask = "Calculate the initial emf of an aluminium–copper cell under standard conditions.",
                Answer = () => 2.00,
                Slips =
                {
                    new Slip { Code = "added-potentials", Value = () => -1.32, Help = "Subtract the potential of the anode. Its minus sign matters." }, new Slip { Code = "sign-lost", Value = () => 1.32, Help = "Subtracting a negative number is the same as adding." },
                    new Slip { Code = "anode-minus-cathode", Value = () => -2.00, Help = "The emf of a working cell is positive. Which electrode is the cathode?" }
                },
                Working = () => new[] { "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "= 0,34 − (−1,66)", "= 2,00 V" }
            });
            Questions.Add(new Question
            {
                Concept = "The unknown metal", Marks = 4, Unit = "V", Within = 0, WithinAmount = 0.031, Ask = "Use your reading for the cell with X. Calculate the standard reduction potential of X.",
                Answer = () => Found,
                Slips = { new Slip { Code = "x-sign", Value = () => UnknownIsRed ? Other - Reading : Other + Reading, Help = "Decide first whether X was the anode or the cathode. The red lead is on the cathode when the reading is positive." }, new Slip { Code = "emf-as-potential", Value = () => -Math.Abs(Reading), Help = "The reading is the difference between two potentials. Use the potential of the other metal too." } },
                Working = FoundWorking
            });
            Questions.Add(new Question
            {
                Concept = "Emf of a working cell", Marks = 2, Ask = "The zinc–copper cell runs a motor for many days. Its emf slowly becomes smaller. Why?",
                Options = new[] { "The concentration of Cu²⁺ decreases and that of Zn²⁺ increases", "The copper strip becomes too thick", "The electrons are used up by the motor", "The salt bridge becomes shorter" }, Right = 0,
                Why = "The forward reaction becomes weaker as its reactant ions are used and its product ions build up. At equilibrium the emf is zero: the cell is flat.",
                Slips = { new Slip { Option = 1, Code = "electrode-size", Help = "The size of an electrode does not change the emf. What happens in the solutions?" }, new Slip { Option = 2, Code = "charge-used-up", Help = "Electrons are not used up. They carry energy to the motor and go on to the other strip." } }
            });
            Questions.Add(new Question
            {
                Concept = "Choosing a salt", Marks = 2, Ask = "Why is potassium chloride a poor choice for the bridge of a cell with silver ions?",
                Options = new[] { "Chloride ions form solid silver chloride with silver ions", "Potassium ions oxidise the silver", "Potassium chloride does not conduct" }, Right = 0,
                Why = "Ag⁺ + Cl⁻ → AgCl(s). The white solid removes silver ions and blocks the end of the bridge. Potassium nitrate works because nitrates dissolve.",
                Slips = { new Slip { Option = 1, Code = "spectator-ion", Help = "Find K⁺ on the table of reduction potentials. Is it a strong oxidising agent?" }, new Slip { Option = 2, Code = "salt-conducts", Help = "It dissolves into ions, so it does conduct. What else can those ions do?" } }
            });
        }
    }
}
