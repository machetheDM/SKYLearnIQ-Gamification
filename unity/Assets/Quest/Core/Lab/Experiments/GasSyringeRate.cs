using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Zinc and hydrochloric acid with a gas syringe. Zn + 2HCl → ZnCl₂ + H₂.
    /// Rate = k × surface area × [HCl]; the limiting reagent sets the final volume.
    /// </summary>
    public class GasSyringeRate : Experiment
    {
        const double AcidVolume = 0.05, MolarMass = 65, K = 4e-4, Energy = 40;   // dm³, g·mol⁻¹, mol of H₂ per s per g at 1 mol·dm⁻³, kJ·mol⁻¹
        static readonly string[] Colours = { "2563EB", "DC2626", "059669", "D97706", "7C3AED", "DB2777" };

        class Run
        {
            public string Form; public double Mass, C, T, Early, Final; public Cell[] Row;
            public readonly List<(double t, double v)> Curve = new List<(double, double)> { (0, 0) };
            public string Name => $"{Num(Mass)} g {Form.ToLowerInvariant()}, {Num(C)} mol·dm⁻³, {Num(T)} °C";
        }
        readonly List<Run> kept = new List<Run>();
        Run run;

        bool running, done, recorded;
        double lead, clock, made;           // lead is the time before the stopper is in; made is mol of H₂
        double zincMoles, acidMoles, sample;

        LabChoice form; LabSlider mass, acid, temp;
        Prop flask, bung, syringe, boat, granules, powder, plate;
        Shape hose, gas;
        Sign plateText;
        Emitter bubbles, grains;
        readonly V3 boatHome = new V3(-2.2, 0, -0.75);
        double plungerAt;

        public override string Id => "rate-gas-syringe";
        public override string Title => "Rate and extent: zinc, acid and a gas syringe";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Measure how surface area, concentration, temperature and mass change the rate of a reaction and the volume of gas it makes.";
        public override string[] Method => new[]
        {
            "Choose the form and mass of the zinc, and the concentration and temperature of 50 cm³ of acid.",
            "Drop the zinc in, close the stopper and watch the plunger. The graph draws itself.",
            "Wait until no more gas forms, then record the run.",
            "Change one variable only and do another run. Compare the slopes and the final volumes.",
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "One of: surface area, concentration, temperature, mass of zinc"), ("Dependent", "Volume of hydrogen gas"),
            ("Controlled", "The other three, the volume of acid, and the room's temperature and pressure")
        };
        public override string[] Safety => new[] { "Hydrogen burns and can explode. Keep flames away.", "Hydrochloric acid harms skin and eyes. Wear goggles.", "Use a syringe that is large enough, or the stopper may shoot out." };
        public override string Model => "The rate is directly proportional to the zinc's surface area and to the acid's concentration. Real zinc is often slower to start, and a little copper sulphate is added to speed it up. The clock runs faster than real time. The gas cools to 20 °C in the syringe.";
        public override string[] DataSheet => new[] { "Zn + 2HCl → ZnCl₂ + H₂", "n = m / M, with M(Zn) = 65 g·mol⁻¹", "n = V / V<sub>m</sub>", "V<sub>m</sub> = 24,0 dm³·mol⁻¹ at 20 °C and 101,3 kPa (at STP it is 22,4 dm³·mol⁻¹)", "Rate = ΔV / Δt" };

        double Volume => made * MolarVolume * 1000;    // cm³

        protected override void Build()
        {
            Scene.Look(0.42, 1.2, 0, 9.1, 0, 12);
            plate = Scene.Add("HotPlate", -1.35, 0, 0); plate.Tap = "temp"; plateText = Scene.Display(plate, "Display", 0.12, "FDBA74");
            flask = Scene.Add("FlaskSmall", -1.35, 0.3, 0); flask.Tap = "go"; flask.Liquid.Volume = 50; flask.Liquid.Colour = "DCEBF3"; flask.Liquid.Alpha = 0.45;
            bung = Scene.Add("Bung", -1.35, 1.6, 0); bung.Tap = "go";
            var stand = Scene.Add("SyringeStand", 1.82, 0, 0);
            syringe = Scene.Add("GasSyringe", 0.75, 1.75, 0);
            hose = Scene.Shape("9A3B1E"); gas = Scene.Shape("EAF6FF", 0.25);
            boat = Scene.Add("PowderBoat", boatHome.X, boatHome.Y, boatHome.Z); boat.Tap = "mass";
            granules = Scene.Add("Granules"); powder = Scene.Add("Powder");
            var b = Scene.Add("Bottle", -2.5, 0, 0.7); b.Tap = "acid"; Scene.Display(b, "Label", 0.19).Text = "HCl";
            foreach (int v in new[] { 0, 20, 40, 60, 80, 100 })
                Scene.Signs.Add(new Sign { Id = "scale" + v, Parent = syringe, Text = v.ToString(), Size = 0.13, At = new V3(-0.75 + v * 0.016, 0.26, -0.17), Colour = "0F172A" });
            bubbles = Scene.Emit(new Emitter { Size = 0.018, Colour = "FFFFFF", Alpha = 0.9, Speed = new V3(0, 0.5, 0), Spread = 0.16, Wander = 0.1, Life = 2 });
            grains = Scene.Emit(new Emitter { Size = 0.022, Colour = "8D949C", Gravity = 12, Life = 0.45, Spread = 0.03 });

            bool Free() => !running && !done;
            form = Choice("form", "Zinc", new[] { "Granules", "Powder" }, Changed); form.Visible = Free;
            mass = Slider("mass", "Mass of zinc", 0.05, 0.25, 0.05, 0.1, "g", Changed); mass.Visible = Free;
            acid = Slider("acid", "Acid concentration", 0.1, 0.5, 0.1, 0.5, "mol·dm⁻³", Changed); acid.Visible = Free;
            temp = Slider("temp", "Acid temperature", 20, 50, 10, 20, "°C", Changed); temp.Visible = Free;
            var go = Button("go", "Start", Go, true);
            go.Text = () => running ? "Gas is being collected…" : done ? "Set up the next run" : "Drop the zinc in and start";
            go.Enabled = () => !running;
            Read("Time", () => Num(clock, 0) + " s");
            Read("Volume of gas", () => Num(Volume, 0) + " cm³");
            Table.Columns = new[] { new Column("Zinc"), new Column("Mass", "g", 2), new Column("Acid", "mol·dm⁻³", 1), new Column("Temperature", "°C", 0), new Column("Gas after 30 s", "cm³", 0), new Column("Final volume", "cm³", 0) };
            Table.Needed = 3; Table.MaxRows = 6;
            Message = "Set up the first run, then drop the zinc in.";
            Ask();
        }

        List<Run> Kept { get { kept.RemoveAll(r => !Table.Rows.Contains(r.Row)); return kept; } }
        int Differences(Run r) => (r.Form != form.Picked ? 1 : 0) + (r.Mass != mass.Value ? 1 : 0) + (r.C != acid.Value ? 1 : 0) + (r.T != temp.Value ? 1 : 0);

        void Changed()
        {
            if (Kept.Count == 0) { Message = "Set up the run, then drop the zinc in."; return; }
            int least = Kept.Min(Differences);
            Message = least == 0 ? "This is the same as a run you have recorded. Repeating checks your result, or change one variable."
                : least == 1 ? "Good: one variable is different from a recorded run." : "You have changed more than one variable since your recorded runs. Then you can't tell which one caused the difference.";
        }

        void Go()
        {
            if (done) { done = false; clock = 0; made = 0; run = null; Changed(); return; }
            running = true; lead = 0; clock = 0; made = 0; recorded = false;
            sample = mass.Value * (1 + Wobble(0.01));
            zincMoles = sample / MolarMass; acidMoles = acid.Value * AcidVolume;
            run = new Run { Form = form.Picked, Mass = mass.Value, C = acid.Value, T = temp.Value };
            Message = "The zinc goes in and the stopper closes the flask.";
        }

        double Most => Math.Min(zincMoles, acidMoles / 2);
        double Rate()
        {
            double left = Math.Max(0, 1 - made / zincMoles), c = Math.Max(0, (acidMoles - 2 * made) / AcidVolume);
            return K * Boost(Energy, 273 + run.T, 293) * (run.Form == "Powder" ? 4 : 1) * sample * Math.Pow(left, 2 / 3.0) * c;
        }

        protected override void Tick(double dt)
        {
            double rate = 0;
            if (running)
            {
                lead += dt;
                if (lead > 1.7)
                {
                    // Ten times real time at first, then faster while the end of the reaction creeps along.
                    if (clock == 0) Message = "The gas pushes the plunger out. Wait until it stops.";
                    double step = dt * (clock < 60 ? 10 : clock < 200 ? 20 : clock < 600 ? 50 : 200) / 10;
                    for (int i = 0; i < 10; i++)
                    {
                        rate = Rate(); double before = clock;
                        made = Math.Min(Most, made + rate * step); clock += step;
                        if (before < 30 && clock >= 30) run.Early = Volume;
                    }
                    if (clock - run.Curve[run.Curve.Count - 1].t >= (clock < 60 ? 2 : clock < 200 ? 5 : clock < 600 ? 20 : 60)) run.Curve.Add((clock, Volume));
                    if (made >= Most * 0.99 && clock > 30 || clock > 9000)
                    {
                        run.Curve.Add((clock, Volume)); run.Final = Volume; running = false; done = true;
                        Message = "No more gas is forming. Record this run.";
                    }
                }
            }
            Show(dt, rate);
        }

        void Show(double dt, double rate)
        {
            bool inFlask = running && lead > 0.85 || done;
            double tip = running ? Smooth(lead / 0.6) * (1 - Smooth((lead - 1.1) / 0.5)) : 0;
            boat.At = V3.Lerp(boatHome, new V3(-1.72, 1.45, -0.1), tip) + V3.Up * (Math.Sin(Math.PI * tip) * 0.25);
            boat.Turn = new V3(0, 0, -75 * tip);
            // The stopper is off until the zinc is in.
            double open = running ? 1 - Smooth((lead - 1.2) / 0.4) : done ? 0 : 1;
            bung.At = flask.Anchor("Mouth") + new V3(0, 0.4 * open, 0.4 * open);
            hose.Hose(0.05, bung.Anchor("Outlet"), bung.Anchor("Outlet") + new V3(0.35, 0.0, 0), syringe.Anchor("Nozzle") - new V3(0.25, 0.02, 0), syringe.Anchor("Nozzle") + new V3(0.08, 0, 0));

            var solid = form.Picked == "Powder" ? powder : granules; granules.Visible = powder.Visible = false; solid.Visible = true;
            string part = solid == powder ? "Heap" : "Metal";
            double left = inFlask && zincMoles > 0 ? Math.Max(0, 1 - made / zincMoles) : 1, size = Math.Pow((inFlask ? sample : mass.Value) / 0.2 * left, 1 / 3.0);
            if (inFlask) { solid.At = flask.At + new V3(0, 0.05, 0); solid.Turn = V3.Zero; }
            else { solid.At = boat.Place(new V3(0, 0.015, 0)); solid.Turn = boat.Turn; }
            if (left < 0.02) solid.Visible = false;
            solid[part].Scale = V3.One * Math.Max(0.05, size);
            grains.At = new V3(-1.38, 1.45, 0); grains.Rate = running && lead > 0.6 && lead < 1.0 ? 60 : 0;

            bubbles.At = flask.At + new V3(0, 0.07, 0); bubbles.Ceiling = flask.Surface.Y - 0.01;
            bubbles.Rate = Math.Min(90, rate * 1e6 * 2.2 + (rate > 1e-8 ? 3 : 0));
            plungerAt = Math.Min(1.6, Volume / 100 * 1.6);
            syringe["Plunger"].Move = new V3(plungerAt, 0, 0);
            gas.At = syringe.Place(new V3(-0.86, 0, 0)); gas.Visible = plungerAt > 0.01; if (gas.Visible) gas.Rod(0.15, plungerAt + 0.02);
            plateText.Text = temp.Value > 20 ? Num(temp.Value) + " °C" : "Off";
            plate["Plate"].Glow = (temp.Value - 20) / 40; plate["Plate"].Colour = Mix("4A3B38", "E4572E", (temp.Value - 20) / 40);
        }

        protected override Cell[] Measure()
        {
            if (!done) { Message = running ? "Wait until no more gas forms." : "Do a run first."; return null; }
            if (recorded) { Message = "You have already recorded this run. Set up the next one."; return null; }
            recorded = true;
            run.Row = new Cell[] { run.Form, run.Mass, run.C, run.T, Math.Round(run.Early + Wobble(0.6)), Math.Round(run.Final + Wobble(0.8)) };
            kept.Add(run);
            Message = Table.Rows.Count + 1 < Table.Needed ? "Recorded. Now change one variable and compare." : "Recorded. Compare the slopes and the final volumes on the graph.";
            return run.Row;
        }

        public override Graph Graph()
        {
            var all = Kept.ToList(); if (run != null && !all.Contains(run)) all.Add(run);
            if (all.Count == 0) return null;
            var g = new Graph { Title = "Volume of gas against time", X = "Time (s)", Y = "Volume of H₂ (cm³)", MinX = 0, MinY = 0 };
            double end = Math.Max(120, all.Max(r => r.Curve[r.Curve.Count - 1].t));
            g.MaxX = Math.Ceiling(end / 60) * 60; g.MaxY = Math.Max(40, Math.Ceiling(all.Max(r => r.Curve[r.Curve.Count - 1].v) / 20) * 20);
            for (int i = 0; i < all.Count; i++)
            {
                var s = new Series { Name = all[i].Name, Colour = Colours[i % Colours.Length], Line = true };
                s.Points.AddRange(all[i].Curve);
                // A finished run stays flat to the end of the axis.
                if (all[i] != run || done) s.Points.Add((g.MaxX.Value, all[i].Final));
                g.Series.Add(s);
            }
            return g;
        }

        // The questions use the first recorded run. Before there is one, they use a typical run.
        double FirstFinal => Table.Rows.Count > 0 ? Math.Max(1, Table.Rows[0][5].Number) : 37;
        double FirstEarly => Table.Rows.Count > 0 ? Math.Max(1, Table.Rows[0][4].Number) : 14;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Reading a volume–time graph", Marks = 1, Ask = "What does the gradient (slope) of the graph of volume against time show?",
                Options = new[] { "The rate of the reaction", "The total volume of gas", "The concentration of the acid" },
                Right = 0, Why = "Gradient = ΔV/Δt, the volume of gas formed each second. A steeper curve means a faster reaction, and a flat curve means the reaction has stopped."
            });
            Questions.Add(new Question
            {
                Concept = "Average rate", Marks = 2, Unit = "cm³·s⁻¹", Within = 0.03, Ask = "Use the first row of your table. Calculate the average rate of the reaction during the first 30 s.",
                Answer = () => FirstEarly / 30,
                Slips = { new Slip { Code = "rate-upside-down", Value = () => 30 / FirstEarly, Help = "Rate is volume divided by time." } },
                Working = () => new[] { "Rate = ΔV / Δt", $"= {Num(FirstEarly)} ÷ 30", $"= {Num(FirstEarly / 30, 3)} cm³·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Moles of gas", Marks = 2, Unit = "mol", Within = 0.03, Ask = "Use the final volume in the first row of your table. How many moles of hydrogen formed? The gas is at room temperature.",
                Answer = () => FirstFinal / 1000 / MolarVolume,
                Slips =
                {
                    new Slip { Code = "used-stp", Value = () => FirstFinal / 1000 / 22.4, Help = "The gas is at 20 °C, not at STP. Look for the right molar volume on the data sheet." },
                    new Slip { Code = "cm3-not-dm3", Value = () => FirstFinal / MolarVolume, Help = "Change cm³ to dm³ first: divide by 1 000." }
                },
                Working = () => new[] { "n = V / V<sub>m</sub>", $"= {Num(FirstFinal / 1000, 4)} ÷ 24,0", $"= {Num(FirstFinal / 1000 / MolarVolume * 1000, 2)} × 10<sup>−3</sup> mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Limiting reagent", Marks = 4, Unit = "cm³", Within = 0.02, Ask = "0,24 g of zinc is added to 50 cm³ of hydrochloric acid of concentration 0,1 mol·dm⁻³. Calculate the maximum volume of hydrogen at 20 °C, in cm³. First find the limiting reagent.",
                Answer = () => 60,
                Slips =
                {
                    new Slip { Code = "used-excess", Value = () => 0.24 / 65 * 24000, Help = "You used the zinc, but there is not enough acid for all of it. Compare the moles of both reactants." },
                    new Slip { Code = "mole-ratio", Value = () => 120, Help = "Look at the balanced equation: two moles of HCl give one mole of H₂." }
                },
                Working = () => new[] { "n(Zn) = 0,24 ÷ 65 = 0,0037 mol", "n(HCl) = cV = (0,1)(0,05) = 0,005 mol", "0,0037 mol of Zn needs 0,0074 mol of HCl, so HCl is the limiting reagent", "n(H₂) = 0,005 ÷ 2 = 0,0025 mol", "V = nV<sub>m</sub> = (0,0025)(24,0) = 0,06 dm³ = 60 cm³" }
            });
            Questions.Add(new Question
            {
                Concept = "Rate and extent", Marks = 2, Ask = "The same mass of zinc is used once as granules and once as powder, both with excess acid. How do the two curves compare?",
                Options = new[] { "The powder's curve is steeper at first, and both end at the same volume", "The powder's curve is steeper and ends at a larger volume", "Both curves are the same, because the mass is the same" },
                Right = 0, Why = "Powder has a larger surface area, so there are more collisions per second. The moles of zinc are the same, so the final volume is the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "faster-is-more", Help = "Faster does not mean more. What decides how much gas can form?" },
                    new Slip { Option = 2, Code = "surface-ignored", Help = "Think about how much zinc touches the acid in each case." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Sources of error", Marks = 2, Ask = "A learner drops the zinc in and closes the stopper five seconds later. How does this change the measured final volume?",
                Options = new[] { "It is too small", "It is too large", "It does not change" },
                Right = 0, Why = "Some hydrogen escapes before the flask is closed, so it never reaches the syringe.",
                Slips = { new Slip { Option = 1, Code = "error-direction", Help = "Where does the gas go while the flask is open?" }, new Slip { Option = 2, Code = "error-ignored", Help = "The reaction starts at once. Where does the first gas go?" } }
            });
        }
    }
}
