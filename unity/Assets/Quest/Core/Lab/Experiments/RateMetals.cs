using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Four strips of the same size, one each of magnesium, zinc, iron and copper, fall into the same acid at the same moment.
    /// The hydrogen pushes up the plunger of a syringe on each flask. M + 2H⁺ → M²⁺ + H₂.
    /// </summary>
    public class RateMetals : Experiment
    {
        const double Area = 5, WoolArea = 150, AcidMoles = 0.04, PerCm3 = 1.13 / 60, Acetic = 0.12;   // cm², cm², mol, plunger height for 1 cm³ (see AtpChangeSyringe), weak acid compared with strong
        static readonly double[] Stops = { 30, 300, 900 };          // s
        class Metal
        {
            public string Name, Symbol, Colour; public double Rate, Moles;      // mol·cm⁻²·s⁻¹ in 1 mol·dm⁻³ of HCl at 25 °C, and mol in the strip
            public double Luck = 1, Made, Now; public Prop Strip, Flask, Syringe; public Emitter Bubbles; public Sign Volume; public readonly List<(double t, double v)> Curve = new List<(double, double)>();
        }
        // A strip of 2,5 cm × 1 cm × 0,1 mm has a volume of 0,025 cm³. Moles = volume × density ÷ molar mass.
        readonly Metal[] metals =
        {
            new Metal { Name = "Magnesium", Symbol = "Mg", Colour = "D5D9DE", Rate = 7e-6, Moles = 0.025 * 1.74 / 24.3 }, new Metal { Name = "Zinc", Symbol = "Zn", Colour = "8C99A8", Rate = 8e-8, Moles = 0.025 * 7.14 / 65.4 },
            new Metal { Name = "Iron", Symbol = "Fe", Colour = "6B6F76", Rate = 1.5e-8, Moles = 0.025 * 7.87 / 55.8 }, new Metal { Name = "Copper", Symbol = "Cu", Colour = "C0693A", Rate = 0, Moles = 0.025 * 8.96 / 63.5 }
        };
        static readonly string[] Colours = { "2563EB", "059669", "7C3AED", "D97706" };

        LabChoice acid, iron; Prop wool; double drop = -1, clock; int stop; bool waiting, done, recorded;
        readonly List<(double t, double v)> other = new List<(double, double)>(); int otherAcid = -1, runAcid;

        public override string Id => "rate-metals";
        public override string Title => "Four metals in the same acid";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the kind of substance changes the rate of a reaction. Race magnesium, zinc, iron and copper in the same acid.";
        public override string[] Method => new[]
        {
            "Each flask holds 40 cm³ of the same acid. A strip of metal hangs above it on a thread.",
            "Predict the order. Then let all four strips fall into the acid at the same moment.",
            "The clock stops after 30 s, 5 min and 15 min. Record the four volumes of gas each time.",
            "Repeat with ethanoic acid of the same concentration, and compare the magnesium.",
            "Try an unfair race: use steel wool in place of the strip of iron."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The kind of metal (then the kind of acid)"), ("Dependent", "Volume of hydrogen gas in a certain time"), ("Controlled", "Size of the strips, concentration of the acid (1 mol·dm⁻³), volume of the acid, temperature (25 °C)") };
        public override string[] Safety => new[] { "Hydrogen burns and can explode. Keep flames away.", "Acids harm skin and eyes. Wear goggles.", "Use a syringe that is large enough, or its plunger may shoot out." };
        public override string Model => "The rates have the right order and about the right size, but real strips differ a lot. Impurities in zinc and iron make them react faster, and a layer of oxide makes a metal slow to start. The clock runs faster than real time: ten times at first, and sixty times after one minute. The gas is measured at 25 °C.";
        public override string[] DataSheet => new[] { "M(s) + 2H⁺(aq) → M²⁺(aq) + H₂(g)", "Rate = ΔV / Δt", "Standard reduction potentials:", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "2H⁺ + 2e⁻ ⇌ H₂: 0,00 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Mg²⁺ + 2e⁻ ⇌ Mg: −2,36 V" };

        bool Wool => iron.Index == 1; bool Weak => acid.Index == 1; bool Running => drop >= 0 && !waiting && !done;
        static double Cm3(double moles) => moles * 24470;            // at 25 °C and 101,3 kPa

        protected override void Build()
        {
            Scene.Look(-0.3, 2.16, 0, 9.4, 0, 9);
            Scene.Add("AtpChangeRail");
            for (int i = 0; i < 4; i++)
            {
                var m = metals[i]; double x = -1.8 + i * 1.2;
                m.Flask = Scene.Add("FlaskSmall", x, 0, 0); m.Flask.Tap = "go"; m.Flask.Liquid.Volume = 40; m.Flask.Liquid.Alpha = 0.45;
                m.Syringe = Scene.Add("AtpChangeSyringe", x, 0.98, 0); m.Syringe.Tap = "go"; m.Strip = Scene.Add("AtpChangeStrip", x, 0.42, 0); m.Strip["Metal"].Colour = m.Colour;
                m.Volume = Scene.Label("", x, 3, -0.1, 0.19); Scene.Label(m.Name, x, -0.02, -0.75, 0.2);
                m.Bubbles = Scene.Emit(new Emitter { Size = 0.017, Colour = "FFFFFF", Alpha = 0.9, Speed = new V3(0, 0.4, 0), Spread = 0.09, Wander = 0.08, Life = 1.5 });
                if (m.Rate > 0) m.Luck = 1 + Wobble(0.08);
            }
            wool = Scene.Add("AtpChangeWool", metals[2].Flask.At.X, 0.42, 0);
            bool Free() => drop < 0;
            acid = Choice("acid", "Acid, 1 mol·dm⁻³", new[] { "Hydrochloric acid", "Ethanoic acid" }, () => Fresh()); acid.Visible = Free;
            iron = Choice("iron", "Shape of the iron", new[] { "Strip", "Steel wool" }, () => { Fresh(); if (Wool) Message = "The iron is now a ball of very thin wires with the same mass as the strip. Is this still a fair race?"; }); iron.Visible = Free;
            var go = Button("go", "Go", Go, true); go.Text = () => drop < 0 ? "Drop the metals into the acid" : waiting ? "Go on" : done ? "Set up the next race" : "The metals react…"; go.Enabled = () => !Running;
            Read("Time", () => clock < 60 ? Num(clock, 0) + " s" : Num(clock / 60, 1) + " min");
            Table.Columns = new[] { new Column("Acid"), new Column("Iron"), new Column("Time", "min", 1), new Column("Mg", "cm³", 1), new Column("Zn", "cm³", 1), new Column("Fe", "cm³", 1), new Column("Cu", "cm³", 1) };
            Table.Needed = 4; Table.MaxRows = 10;
            Fresh(); Ask();
        }

        void Fresh()
        {
            drop = -1; clock = 0; stop = 0; waiting = done = recorded = false;
            foreach (var m in metals) { m.Made = m.Now = 0; m.Curve.Clear(); m.Curve.Add((0, 0)); }
            Message = "Which metal will make gas the fastest? Predict the order, then drop them all at the same moment.";
        }

        void Go()
        {
            if (done)
            {
                other.Clear(); other.AddRange(metals[0].Curve); otherAcid = runAcid; Fresh();
                Message = "Change the acid or the shape of the iron. Change one thing at a time."; return;
            }
            if (waiting) { waiting = recorded = false; stop++; Message = "The reactions go on."; return; }
            drop = 0; runAcid = acid.Index; Message = "All four strips fall at the same moment. Look at the bubbles.";
        }

        double Rate(Metal m)
        {
            double left = Math.Max(0, 1 - m.Made / m.Moles); if (left <= 0) return 0;
            return m.Rate * m.Luck * (m == metals[2] && Wool ? WoolArea : Area) * (Weak ? Acetic : 1) * Math.Pow(left, 0.4) * Math.Max(0, 1 - 2 * m.Made / AcidMoles);
        }

        protected override void Tick(double dt)
        {
            if (Running)
            {
                drop += dt;
                if (drop > 0.5)
                {
                    double step = dt * (clock < 60 ? 10 : 60), end = Stops[stop]; bool arrive = clock + step >= end; if (arrive) step = end - clock;
                    foreach (var m in metals) for (int i = 0; i < 10; i++) m.Made = Math.Min(m.Moles, m.Made + Rate(m) * step / 10);
                    clock += step; var last = metals[0].Curve; if (clock - last[last.Count - 1].t > (clock < 90 ? 3 : 20) || arrive) foreach (var m in metals) m.Curve.Add((clock, Cm3(m.Made)));
                    if (arrive) { recorded = false; if (stop == Stops.Length - 1) done = true; else waiting = true; Message = stop == 0 ? "The clock stops at 30 s. Record the four volumes, then go on." : stop == 1 ? "5 min have passed. Record again. Which metals still make bubbles?" : "15 min have passed. Record the last row. Only the kind of metal was different" + (Wool ? ", and also the surface area of the iron." : "."); }
                }
            }
            double fall = drop < 0 ? 0 : Math.Min(1, drop / 0.45); fall *= fall;
            foreach (var m in metals)
            {
                bool loose = m == metals[2] && Wool; var hang = loose ? wool : m.Strip; m.Now = Running && drop > 0.5 ? Rate(m) : 0; double left = 1 - m.Made / m.Moles, x = m.Flask.At.X;
                m.Strip.Visible = hang == m.Strip && left > 0.01; if (m == metals[2]) wool.Visible = loose && left > 0.01;
                hang.At = new V3(x + (loose ? 0 : -0.1 * fall), 0.44 - (loose ? 0.43 : 0.385) * fall, 0); hang.Turn = new V3(loose ? 0 : 14 * fall, 0, loose ? 0 : -58 * fall); hang["Thread"].Visible = drop < 0;
                string part = loose ? "Wool" : "Metal"; hang[part].Scale = loose ? V3.One * Math.Pow(Math.Max(0.05, left), 0.4) : new V3(0.35 + 0.65 * left, Math.Max(0.2, left), 0.35 + 0.65 * left);
                m.Bubbles.At = new V3(x, 0.08, 0); m.Bubbles.Ceiling = m.Flask.Surface.Y - 0.005; m.Bubbles.Rate = m.Now <= 0 ? 0 : Math.Min(90, 85 * Math.Pow(m.Now / 3.5e-5, 0.45));
                double v = Math.Min(60, Cm3(m.Made)); m.Syringe["Plunger"].Move = new V3(0, v * PerCm3, 0); m.Volume.At = new V3(x, 3.05 + v * PerCm3, -0.1); m.Volume.Text = Fix(Half(v), 1) + " cm³"; m.Flask.Liquid.Colour = Weak ? "EEF3E6" : "DCEBF3";
            }
        }

        /// <summary>A person reads this syringe to the nearest half a cubic centimetre.</summary>
        static double Half(double v) => Math.Round(v * 2) / 2;

        protected override Cell[] Measure()
        {
            if (!waiting && !done) { Message = drop < 0 ? "Drop the metals into the acid first." : "Wait until the clock stops."; return null; }
            if (recorded) { Message = "You have already recorded this moment."; return null; }
            recorded = true; Message = done ? Table.Rows.Count + 1 < Table.Needed ? "Recorded. Now set up a race with the other acid." : "Recorded. Compare the rows, or set up another race." : "Recorded. Let the reactions go on.";
            return new Cell[] { Weak ? "Ethanoic" : "Hydrochloric", Wool ? "Wool" : "Strip", clock / 60, Half(Cm3(metals[0].Made)), Half(Cm3(metals[1].Made)), Half(Cm3(metals[2].Made)), Half(Cm3(metals[3].Made)) };
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Volume of gas against time", X = "Time (min)", Y = "Volume of H₂ (cm³)", MinX = 0, MaxX = 15, MinY = 0, MaxY = 50 };
            for (int i = 0; i < 4; i++) { var s = new Series { Name = metals[i].Name, Colour = Colours[i], Line = true }; s.Points.AddRange(metals[i].Curve.Select(p => (p.t / 60, p.v))); g.Series.Add(s); }
            if (otherAcid >= 0 && otherAcid != acid.Index) { var s = new Series { Name = "Magnesium in the other acid", Colour = "93C5FD", Line = true }; s.Points.AddRange(other.Select(p => (p.t / 60, p.v))); g.Series.Add(s); }
            return g;
        }

        // The first row with the longest time. Before there is one, a typical row.
        (double t, double v) Longest() { if (Table.Rows.Count == 0) return (15, 8.5); var r = Table.Rows.OrderByDescending(x => x[2].Number).First(); return (r[2].Number, r[4].Number); }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Average rate", Marks = 2, Unit = "cm³·min⁻¹", Within = 0.04, WithinAmount = 0.02, Ask = "Find the row of your table with the longest time. If there are two such rows, use the first one. Calculate the average rate at which ZINC made gas.",
                Answer = () => Longest().v / Longest().t,
                Slips = { new Slip { Code = "rate-upside-down", Value = () => Longest().t / Math.Max(0.5, Longest().v), Help = "Rate is the volume divided by the time." }, new Slip { Code = "seconds", Value = () => Longest().v / Longest().t / 60, Help = "Look at the unit: the answer must be in cm³ per minute." } },
                Working = () => new[] { "Rate = ΔV / Δt", $"= {Num(Longest().v, 1)} ÷ {Num(Longest().t, 1)}", $"= {Num(Longest().v / Longest().t, 2)} cm³·min⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Metals and hydrogen ions", Marks = 2, Ask = "Copper made no gas at all. Use the standard reduction potentials to explain why.",
                Options = new[] { "Copper is a weaker reducing agent than hydrogen, so it cannot reduce H⁺ ions", "Copper is a stronger reducing agent than hydrogen, so it cannot reduce H⁺ ions", "Copper reacts too slowly, and it would make gas after a longer time", "Copper needs a higher concentration of H⁺ ions to start" },
                Why = "The reduction potential of copper (+0,34 V) is higher than that of hydrogen (0,00 V), so copper does not give its electrons to H⁺ ions. Magnesium, zinc and iron have negative values, and they do.",
                Slips = { new Slip { Option = 1, Code = "agent-swapped", Help = "Which way round? A strong reducing agent gives electrons away easily." }, new Slip { Option = 2, Code = "slow-not-impossible", Help = "Iron is slow. Is copper slow too, or is this reaction not spontaneous at all?" }, new Slip { Option = 3, Code = "slow-not-impossible", Help = "Find Cu and H₂ in the list of potentials. Which one gives electrons away more easily?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Collision theory", Marks = 2, Ask = "H⁺ ions hit each strip about equally often. Why does magnesium still react faster than iron?",
                Options = new[] { "A larger fraction of the collisions is effective, because the activation energy is lower for magnesium", "The H⁺ ions move faster near the magnesium", "The H⁺ ions hit the magnesium with more energy, because its solution has a higher concentration", "Every collision with magnesium leads to a reaction" },
                Why = "A collision is effective only if the particles have enough energy and the correct orientation. The kind of substance decides how much energy is enough.",
                Slips = { new Slip { Option = 1, Code = "faster-particles", Help = "The speed of the ions depends on the temperature. Was it different?" }, new Slip { Option = 2, Code = "concentration-energy", Help = "The acid was the same in all four flasks." }, new Slip { Option = 3, Code = "all-collisions", Help = "Even in fast reactions, most collisions don't have enough energy or the right orientation." } }
            });
            Questions.Add(new Question
            {
                Concept = "A fair race", Marks = 2, Ask = "In another class, steel wool made gas faster than a strip of zinc in the same acid. A learner says: “So iron is a more reactive metal than zinc.” What is wrong with this conclusion?",
                Options = new[] { "The steel wool has a much larger surface area, so two factors were different", "Nothing is wrong, because the acid was the same", "The race should last longer, because the strip of zinc needs time to win", "The mass of the zinc should be larger, because zinc has a larger molar mass" },
                Why = "To see the effect of the kind of metal alone, every other factor must be the same: the surface area, the concentration and the temperature.",
                Slips = { new Slip { Option = 1, Code = "fair-test", Help = "The acid was the same. What about the shape of the metals?" }, new Slip { Option = 2, Code = "time-not-factor", Help = "Compare the two shapes. How much metal touches the acid in each?" }, new Slip { Option = 3, Code = "mass-not-surface", Help = "Only the metal at the surface can react. Think about how much metal touches the acid." } }
            });
            Questions.Add(new Question
            {
                Concept = "Strong and weak acid", Marks = 2, Ask = "Both acids had a concentration of 1 mol·dm⁻³. How does magnesium in ethanoic acid compare with magnesium in hydrochloric acid?",
                Options = new[] { "It reacts more slowly, but makes the same volume of gas in the end", "It reacts more slowly, and makes less gas in the end", "It reacts at the same rate, because the concentrations are the same", "It reacts faster, because ethanoic acid is an organic acid" },
                Why = "Ethanoic acid is a weak acid. Only a few of its molecules are ionised at any moment, so there are fewer H⁺ ions to collide with the metal. All the magnesium still reacts, so the volume of gas is the same.",
                Slips = { new Slip { Option = 1, Code = "slower-is-less", Help = "What decides how much gas can form? Compare the magnesium in the rows for 15 min." }, new Slip { Option = 2, Code = "acid-kind-ignored", Help = "Compare the rows for 30 s. Which acid has more H⁺ ions?" }, new Slip { Option = 3, Code = "misread-table", Help = "Compare the magnesium in the rows for 30 s." } }
            });
            Questions.Add(new Question
            {
                Concept = "Factors that affect the rate", Marks = 3, Ask = "Choose EVERY factor that can change the rate of a chemical reaction.",
                Options = new[] { "The nature (kind) of the reacting substances", "The surface area of a solid", "The concentration of a solution, or the pressure of a gas", "The temperature", "A catalyst", "The size of the syringe that collects the gas", "The number of moles of product that can form" },
                Rights = new[] { 0, 1, 2, 3, 4 },
                Why = "These are the five factors: nature of the reacting substances, surface area, concentration (pressure for gases), temperature and the presence of a catalyst.",
                Slips = { new Slip { Option = 5, Code = "apparatus-factor", Help = "The syringe only measures. Does it change how the particles collide?" }, new Slip { Option = 6, Code = "rate-and-extent", Help = "The amount of product is the extent of a reaction, not its rate." } }
            });
        }
    }
}
