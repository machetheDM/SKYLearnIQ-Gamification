using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Hydrogen peroxide with and without manganese dioxide. 2H₂O₂ → 2H₂O + O₂, collected over water.
    /// First order in peroxide; the rate constant is proportional to the mass (surface) of the catalyst.
    /// </summary>
    public class PeroxideCatalyst : Experiment
    {
        const double Peroxide = 0.05 * 0.15, K = 0.03;          // mol in the flask, and s⁻¹ with 0,5 g of catalyst
        const double Without = 75, With = 58, Heat = -98;       // kJ for each mole of H₂O₂
        static readonly string[] Colours = { "2563EB", "DC2626", "059669", "D97706", "7C3AED", "DB2777" };

        class Run { public double Mass, Early, Final; public Cell[] Row; public readonly List<(double t, double v)> Curve = new List<(double, double)> { (0, 0) }; }
        readonly List<Run> kept = new List<Run>();
        Run run;

        bool running, done, recorded, weighed; string splintResult = "Not tested";
        double lead, clock, made, splintAt = -1, weighAt = -1, dry;   // made is mol of O₂
        LabSlider mass; LabChoice graph;
        Prop flask, bung, boat, powder, jar, trough, balance, splint, dish;
        Shape hose, column;
        Sign scale;
        Emitter fizz, stream, grains;
        readonly V3 boatHome = new V3(-0.62, 0, -1.15);

        public override string Id => "rate-catalyst";
        public override string Title => "A catalyst at work: hydrogen peroxide";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See what manganese dioxide does to the rate at which hydrogen peroxide breaks down, and find out if it is used up.";
        public override string[] Method => new[]
        {
            "Start with no catalyst. Close the flask and watch the measuring cylinder.",
            "Set up again with a mass of manganese dioxide.",
            "When the gas stops, test it with a glowing splint. Then filter, dry and weigh the black powder.",
            "Record the run. Repeat with other masses of catalyst."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Mass of manganese dioxide"), ("Dependent", "Volume of gas in a given time"), ("Controlled", "Volume and concentration of the peroxide, temperature, size of the powder's grains") };
        public override string[] Safety => new[] { "Hydrogen peroxide burns skin and bleaches clothes. Wear goggles and gloves.", "Manganese dioxide is harmful if you breathe in the dust.", "Tie back long hair when you use a splint." };
        public override string Model => "The rate is directly proportional to the peroxide left and to the mass of catalyst. The clock runs five times faster than real time, and faster again when little happens. Filtering and drying take a day in real life. Published values for the lower activation energy vary: this lab uses 58 kJ·mol⁻¹.";
        public override string[] DataSheet => new[] { "2H₂O₂ → 2H₂O + O₂", "V<sub>m</sub> = 24,0 dm³·mol⁻¹ at 20 °C and 101,3 kPa", "ΔH = E<sub>p</sub>(products) − E<sub>p</sub>(reactants)" };

        double Volume => made * MolarVolume * 1000;

        protected override void Build()
        {
            Scene.Look(-0.85, 0.95, 0, 8.6, 0, 14);
            flask = Scene.Add("FlaskSmall", -1.35, 0, 0); flask.Tap = "go"; flask.Liquid.Volume = 50; flask.Liquid.Alpha = 0.45;
            bung = Scene.Add("Bung"); bung.Tap = "go";
            trough = Scene.Add("Trough", 0.95, 0, 0);
            var pool = Scene.Shape("7FB7DB", 0.35).Block(1.9, 0.6, 1.2); pool.At = new V3(0.95, 0.34, 0);
            var jarStand = Scene.Add("JarStand", 1.3, 0, 0.02); jarStand["Clamp"].Move = new V3(0, 0.98, 0);
            jar = Scene.Add("GasJar", 1.3, 0.2, 0);
            column = Scene.Shape("5FA3D0", 0.6); column.At = new V3(1.3, 0, 0);
            hose = Scene.Shape("9A3B1E");
            balance = Scene.Add("Balance", -3.0, 0, 0.1); balance.Tap = "weigh"; scale = Scene.Display(balance, "Display", 0.17, "A7F3D0");
            dish = Scene.Add("PowderBoat"); dish.At = balance.Anchor("Pan");
            boat = Scene.Add("PowderBoat", boatHome.X, boatHome.Y, boatHome.Z); boat.Tap = "mass";
            powder = Scene.Add("Powder"); powder["Heap"].Colour = "17181B";
            splint = Scene.Add("Splint", -0.6, 2.4, -0.3, 0); splint.Tap = "splint"; splint.Turn = new V3(0, 0, -30);
            var b = Scene.Add("Bottle", -2.0, 0, 1.3); Scene.Display(b, "Label", 0.2).Text = "H₂O₂";
            fizz = Scene.Emit(new Emitter { Size = 0.02, Colour = "FFFFFF", Alpha = 0.9, Speed = new V3(0, 0.45, 0), Spread = 0.2, Wander = 0.1, Life = 2 });
            stream = Scene.Emit(new Emitter { At = new V3(1.3, 0.24, 0), Size = 0.03, Colour = "FFFFFF", Alpha = 0.85, Speed = new V3(0, 0.9, 0), Spread = 0.05, Wander = 0.12, Life = 2 });
            grains = Scene.Emit(new Emitter { Size = 0.02, Colour = "17181B", Gravity = 12, Life = 0.4, Spread = 0.03 });

            mass = Slider("mass", "Manganese dioxide", 0, 1, 0.2, 0, "g", () => Message = mass.Value == 0 ? "This run has no catalyst." : "The black powder is ready.");
            mass.Format = v => v == 0 ? "None" : Num(v) + " g"; mass.Visible = () => !running && !done;
            var go = Button("go", "Start", Go, true); go.Visible = () => !done; go.Enabled = () => !running;
            go.Text = () => running ? "Gas is being collected…" : mass.Value == 0 ? "Close the flask and start" : "Tip the powder in and start";
            var s = Button("splint", "Test the gas with a glowing splint", () => { splintAt = 0; bungOff = true; Message = "The splint goes into the flask."; }); s.Visible = () => done; s.Enabled = () => splintAt < 0;
            var w = Button("weigh", "Filter, dry and weigh the black powder", () => { weighAt = 0; Message = "Filtering and drying…"; }); w.Visible = () => done && run.Mass > 0; w.Enabled = () => weighAt < 0 && (splintAt < 0 || splintAt > 3);
            var n = Button("next", "Set up the next run", Next); n.Visible = () => done; n.Enabled = () => (splintAt < 0 || splintAt > 3) && (weighAt < 0 || weighed);
            graph = Choice("graph", "Graph", new[] { "Volume of gas", "Energy" });
            Read("Time", () => Num(clock, 0) + " s");
            Read("Volume of gas", () => Num(Volume, 0) + " cm³");
            Table.Columns = new[] { new Column("MnO₂ at the start", "g", 2), new Column("Gas after 20 s", "cm³", 0), new Column("Gas at the end", "cm³", 0), new Column("MnO₂ at the end", "g", 2), new Column("Splint test") };
            Table.Needed = 3; Table.MaxRows = 6;
            Message = "The flask holds 50 cm³ of hydrogen peroxide. Start without a catalyst.";
            Ask();
        }
        bool bungOff = true;

        List<Run> Kept { get { kept.RemoveAll(r => !Table.Rows.Contains(r.Row)); return kept; } }

        void Go()
        {
            running = true; bungOff = false; lead = clock = made = 0; recorded = weighed = false; splintAt = weighAt = -1; splintResult = "Not tested";
            run = new Run { Mass = mass.Value };
            Message = run.Mass == 0 ? "The flask is closed. Watch the measuring cylinder." : "The powder goes in and the stopper closes the flask.";
        }

        void Next()
        {
            done = false; clock = made = 0; run = null; splintAt = weighAt = -1; weighed = false; bungOff = true;
            Message = "Fresh peroxide in the flask, and the cylinder is full of water again. Choose a mass of catalyst.";
        }

        protected override void Tick(double dt)
        {
            double rate = 0;
            if (running)
            {
                lead += dt;
                if (lead > 1.7)
                {
                    if (clock == 0 && run.Mass > 0) Message = "The mixture fizzes. The gas pushes the water out of the cylinder.";
                    double k = run.Mass > 0 ? K * run.Mass / 0.5 : 1e-7, step = dt * (clock < 60 ? 5 : 15), before = clock;
                    double left = Peroxide / 2 - made, next = left * Math.Exp(-k * step);
                    rate = k * left; made += left - next; clock += step;
                    if (before < 20 && clock >= 20) run.Early = Volume;
                    if (clock - run.Curve[run.Curve.Count - 1].t >= (clock < 60 ? 1.5 : 6)) run.Curve.Add((clock, Volume));
                    if (next < Peroxide / 2 * 0.006 || clock > (run.Mass > 0 ? 600 : 300))
                    {
                        run.Final = Volume; run.Curve.Add((clock, Volume)); running = false; done = true;
                        Message = run.Mass == 0 ? "Five minutes have passed and you can't see any gas in the cylinder." : "The fizzing has stopped. Test the gas, then weigh the powder.";
                    }
                }
            }
            if (splintAt >= 0 && splintAt < 4)
            {
                splintAt += dt;
                if (splintAt >= 2.2 && splintResult == "Not tested")
                {
                    splintResult = Volume > 5 ? "Bursts into flame" : "Only glows";
                    Message = Volume > 5 ? "The glowing splint burst into flame." : "The splint only glows, as it does in air.";
                }
            }
            if (weighAt >= 0 && !weighed)
            {
                weighAt += dt;
                if (weighAt > 2.5) { weighed = true; dry = Math.Round(run.Mass + Wobble(0.008), 2); Message = $"The dry powder has a mass of {Num(dry)} g."; }
            }
            Show(dt, rate);
        }

        void Show(double dt, double rate)
        {
            double used = run?.Mass ?? mass.Value; bool inFlask = (running && lead > 0.85 || done) && !weighed;
            double tip = running && used > 0 ? Smooth(lead / 0.6) * (1 - Smooth((lead - 1.1) / 0.5)) : 0;
            boat.At = V3.Lerp(boatHome, new V3(-0.98, 1.14, -0.1), tip) + V3.Up * (Math.Sin(Math.PI * tip) * 0.3); boat.Turn = new V3(0, 0, 75 * tip);
            grains.At = new V3(-1.32, 1.12, 0); grains.Rate = running && used > 0 && lead > 0.6 && lead < 1 ? 70 : 0;
            double open = bungOff ? 1 : running ? 1 - Smooth((lead - 1.2) / 0.4) : 0;
            if (dt == 0) lift = open; lift = running ? open : Ease(lift, open, 8, dt);
            bung.At = flask.Anchor("Mouth") + new V3(0.25 * lift, 0.35 * lift, 0.4 * lift);
            var o = bung.Anchor("Outlet");
            hose.Hose(0.045, o, o + new V3(0.45, 0.05, 0), new V3(-0.32, 1.2, 0.1), new V3(-0.2, 0.95, 0.05), new V3(0.15, 0.95, 0), new V3(0.2, 0.12, -0.1), new V3(1.0, 0.09, 0), new V3(1.3, 0.1, 0), new V3(1.3, 0.2, 0));

            powder.Visible = used > 0;
            powder.At = weighed ? dish.At + V3.Up * 0.015 : inFlask ? flask.At + new V3(0, 0.05, 0) : boat.Place(new V3(0, 0.015, 0));
            powder.Turn = inFlask || weighed ? V3.Zero : boat.Turn;
            powder["Heap"].Scale = V3.One * Math.Max(0.1, Math.Pow(Math.Max(used, 0.02) / 0.7, 1 / 3.0));
            dish.Visible = weighed; scale.Text = Fix(weighed ? dry : 0, 2) + " g";

            double busy = rate * 1e6;       // up to about 230
            flask.Liquid.Colour = inFlask && used > 0 && done == false ? "8E969C" : "DCEBF3"; flask.Liquid.Alpha = inFlask && used > 0 && running ? 0.7 : 0.45;
            fizz.At = flask.At + new V3(0, 0.07, 0); fizz.Ceiling = flask.Surface.Y + 0.02; fizz.Rate = busy < 0.01 ? 0 : Math.Min(90, 4 + busy * 0.8);
            double zero = jar.Anchor("Zero").Y, hundred = jar.Anchor("Hundred").Y, level = zero - (zero - hundred) * Volume / 100;
            column.Spin(new[] { (0.0, 0.22), (0.164, 0.22), (0.164, level), (0.0, level) }, 24);
            stream.Ceiling = level; stream.Rate = busy < 0.01 ? 0 : Math.Min(50, 3 + busy * 0.4);

            // The splint comes down into the neck, flares in oxygen and goes out again.
            bool test = splintAt >= 0 && splintAt < 3.8; double down = test ? Smooth(splintAt / 1.8) * (1 - Smooth((splintAt - 3.2) / 0.6)) : 0;
            splint.Visible = test; bungOff = bungOff || test;
            splint.At = V3.Lerp(new V3(-0.9, 2.1, -0.4), new V3(-1.35, 0.62, 0), down); splint.Turn = new V3(0, 0, -22 + 14 * down);
            bool flare = test && splintAt > 1.9 && Volume > 5;
            splint["Flame"].Visible = splint["Heart"].Visible = flare; splint["Ember"].Glow = 1;
            if (flare) splint["Flame"].Scale = new V3(1, 1.1 + 0.15 * Math.Sin(splintAt * 31), 1);
        }
        double lift;

        protected override Cell[] Measure()
        {
            if (!done) { Message = running ? "Wait until the gas stops." : "Do a run first."; return null; }
            if (recorded) { Message = "You have already recorded this run. Set up the next one."; return null; }
            if (run.Mass > 0 && !weighed) { Message = "Filter, dry and weigh the black powder first."; return null; }
            recorded = true;
            double Gas(double v) => Math.Max(0, Math.Round(v + (v < 0.5 ? 0 : Wobble(0.8))));
            run.Row = new Cell[] { run.Mass, Gas(run.Early), Gas(run.Final), run.Mass > 0 ? (Cell)dry : "None", splintResult };
            kept.Add(run); Message = "Recorded. Set up the next run.";
            return run.Row;
        }

        public override Graph Graph()
        {
            if (graph.Index == 1)
            {
                // Reactants at 100, products at 2, and a smooth hill between them for each path.
                var e = new Graph { Title = "Energy profile for one mole of H₂O₂", X = "Course of the reaction", Y = "Potential energy (kJ·mol⁻¹)", MinX = 0, MaxX = 10, MinY = 0, MaxY = 200 };
                double Hill(double x, double top)
                {
                    const double a = 100; double b = a + Heat;
                    return x < 2 ? a : x < 5 ? a + (top - a) * Smooth((x - 2) / 3) : x < 8 ? b + (top - b) * Smooth((8 - x) / 3) : b;
                }
                foreach (var (name, colour, top) in new[] { ("Without a catalyst", "DC2626", 100 + Without), ("With manganese dioxide", "2563EB", 100 + With) })
                { var s = new Series { Name = name, Colour = colour, Line = true }; for (int i = 0; i <= 60; i++) s.Points.Add((i / 6.0, Hill(i / 6.0, top))); e.Series.Add(s); }
                return e;
            }
            var all = Kept.ToList(); if (run != null && !all.Contains(run)) all.Add(run);
            if (all.Count == 0) return null;
            var g = new Graph { Title = "Volume of gas against time", X = "Time (s)", Y = "Volume of gas (cm³)", MinX = 0, MinY = 0, MaxY = 100 };
            double end = Math.Max(60, all.Max(r => r.Curve[r.Curve.Count - 1].t));
            for (int i = 0; i < all.Count; i++)
            {
                var s = new Series { Name = all[i].Mass == 0 ? "No catalyst" : Num(all[i].Mass) + " g", Colour = Colours[i % Colours.Length], Line = true };
                s.Points.AddRange(all[i].Curve); if (all[i] != run || done) s.Points.Add((end, all[i].Final));
                g.Series.Add(s);
            }
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Test for the gas", Marks = 1, Ask = "Which gas forms? Use the splint test.",
                Options = new[] { "Oxygen", "Hydrogen", "Carbon dioxide" }, Right = 0, Why = "Oxygen makes a glowing splint burst into flame. Hydrogen burns with a pop, and carbon dioxide puts a flame out."
            });
            Questions.Add(new Question
            {
                Concept = "What a catalyst does", Marks = 2, Ask = "How does manganese dioxide make the reaction faster?",
                Options = new[] { "It gives a different path with a lower activation energy", "It gives the peroxide molecules more kinetic energy", "It makes the reaction give out more energy" },
                Right = 0, Why = "With a lower activation energy, more of the collisions are effective. The kinetic energy of the molecules and ΔH stay the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "catalyst-heats", Help = "That is what heating does. Look at the energy graph and compare the two paths." },
                    new Slip { Option = 2, Code = "catalyst-changes-dh", Help = "Compare the start and end of both paths on the energy graph." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Extent of the reaction", Marks = 2, Ask = "Runs with 0,2 g and 0,8 g of manganese dioxide end with the same volume of gas. Why?",
                Options = new[] { "The moles of hydrogen peroxide are the same", "Some of the 0,8 g did not have time to react", "The larger mass absorbs some of the gas" },
                Right = 0, Why = "The peroxide is the reactant, so it decides how much oxygen can form. The catalyst only decides how fast.",
                Slips = { new Slip { Option = 1, Code = "catalyst-reacts", Help = "Look at the mass of the powder at the start and at the end. Is it a reactant?" }, new Slip { Option = 2, Code = "gas-lost", Help = "Nothing in your results shows that. Which substance forms the gas?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Stoichiometry", Marks = 3, Unit = "mol", Within = 0.03, Ask = "In another experiment, peroxide breaks down completely and gives 72 cm³ of oxygen at 20 °C. Calculate the moles of hydrogen peroxide at the start.",
                Answer = () => 0.006,
                Slips =
                {
                    new Slip { Code = "mole-ratio", Value = () => 0.003, Help = "That is the moles of oxygen. Two moles of H₂O₂ give one mole of O₂." },
                    new Slip { Code = "ratio-upside-down", Value = () => 0.0015, Help = "The ratio is the other way round: there are more moles of H₂O₂ than of O₂." },
                    new Slip { Code = "used-stp", Value = () => 2 * 0.072 / 22.4, Help = "The gas is at 20 °C, not at STP. Look at the data sheet." }
                },
                Working = () => new[] { "n(O₂) = V / V<sub>m</sub> = 0,072 ÷ 24,0 = 0,003 mol", "n(H₂O₂) = 2 × 0,003", "= 0,006 mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Energy profile", Marks = 3, Unit = "kJ·mol⁻¹", Within = 0.02, Ask = "The activation energy of the forward reaction with manganese dioxide is 58 kJ·mol⁻¹, and ΔH = −98 kJ·mol⁻¹. Calculate the activation energy of the reverse reaction with the catalyst.",
                Answer = () => 156,
                Slips = { new Slip { Code = "sign-of-dh", Value = () => -40, Help = "Draw the profile. The products lie below the reactants, so the hill is higher from their side." }, new Slip { Code = "subtracted", Value = () => 40, Help = "Draw the profile. The products lie below the reactants, so the hill is higher from their side." }, new Slip { Code = "dh-only", Value = () => 98, Help = "That is only the energy difference between reactants and products. Go all the way to the top of the hill." } },
                Working = () => new[] { "E<sub>a</sub>(reverse) = E<sub>a</sub>(forward) − ΔH", "= 58 − (−98)", "= 156 kJ·mol⁻¹" }
            });
        }
    }
}
