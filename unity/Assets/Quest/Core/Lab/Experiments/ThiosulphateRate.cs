using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// The disappearing cross. Na₂S₂O₃ + 2HCl → 2NaCl + S + SO₂ + H₂O, first order in thiosulphate.
    /// The learner judges the moment when the sulphur hides the cross, and stops the watch.
    /// </summary>
    public class ThiosulphateRate : Experiment
    {
        const double Stock = 0.15, Full = 50, Acid = 5, FullTime = 25, Energy = 50, Speed = 5;
        enum Phase { Ready, Pouring, Running, Stopped }

        class Run { public double C, Volume, T, Time; public Cell[] Row; }
        readonly List<Run> runs = new List<Run>();
        Run now;

        Phase phase;
        double move, clock, hides, flaskAt, camera;     // hides is when the cross disappears, in seconds of the experiment
        bool recorded;
        LabSlider thio, water, temp;
        LabChoice axis;
        Prop flask, acid, watch, bath;
        Sign display, bathDisplay;
        Emitter stream;
        V3 acidHome = new V3(1.75, 0, -0.5);

        public override string Id => "rate-thiosulphate";
        public override string Title => "Rate of reaction: the disappearing cross";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find out how concentration and temperature change the rate of the reaction between sodium thiosulphate and hydrochloric acid.";
        public override string[] Method => new[]
        {
            "Choose the volume of thiosulphate. Add water so that the total is always 50 cm³.",
            "Add the acid. The clock starts, and you look straight down at the cross.",
            "Stop the clock as soon as you can no longer see the cross. Record the time.",
            "Rinse the flask. Repeat with at least three concentrations at the same temperature.",
            "Then keep the concentration the same and change only the temperature. Dilute solutions are easier to time."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Concentration of thiosulphate, or temperature. Change one at a time"), ("Dependent", "Time for the cross to disappear, used to find the rate"),
            ("Controlled", "Total volume, volume and concentration of the acid, the same flask and cross")
        };
        public override string[] Safety => new[] { "Sulphur dioxide is poisonous and can start an asthma attack. Work in a fume cupboard or near an open window.", "Never heat the solutions above 50 °C. Pour the used mixture away at once.", "Hydrochloric acid harms skin and eyes. Wear goggles." };
        public override string Model => "The clock runs five times faster than real time. The rate is directly proportional to the thiosulphate concentration, and the activation energy is 50 kJ·mol⁻¹. Real flasks cool a little while you time them. This one does not.";
        public override string[] DataSheet => new[] { "Na₂S₂O₃ + 2HCl → 2NaCl + S + SO₂ + H₂O", "Rate is proportional to 1/t", "c<sub>1</sub>V<sub>1</sub> = c<sub>2</sub>V<sub>2</sub>", "Stock solution: 0,15 mol·dm⁻³ sodium thiosulphate" };

        double Mixed => thio.Value + water.Value;
        double C => Stock * thio.Value / Mixed;

        protected override void Build()
        {
            Scene.Look(-0.2, 0.62, 0, 8.1, 6, 20);
            Scene.Add("CrossCard", 0, 0, 0);
            flask = Scene.Add("WideFlask", 0, 0.025, 0); flask.Tap = "go";
            bath = Scene.Add("WaterBath", -2.15, 0, 0.35); bath.Tap = "temp";
            bathDisplay = Scene.Display(bath, "Display", 0.21, "FDBA74");
            var pool = Scene.Shape("8CC4E8", 0.45).Block(1.7, 0.46, 1.3); pool.At = bath.At + new V3(0, 0.39, 0);
            acid = Scene.Add("CylinderSmall", acidHome.X, acidHome.Y, acidHome.Z); acid.Tap = "go"; acid.Liquid.Volume = Acid; acid.Liquid.Colour = "E4EEF4";
            var a = Scene.Add("Bottle", 2.3, 0, 0.5); Scene.Display(a, "Label", 0.19).Text = "HCl";
            var b = Scene.Add("Bottle", 0.45, 0, 1.7); b.Tap = "thio"; Scene.Display(b, "Label", 0.15).Text = "Na₂S₂O₃";
            var c = Scene.Add("Bottle", 1.4, 0, 1.6); c.Tap = "water"; c["Label"].Colour = "BFE0F5"; Scene.Display(c, "Label", 0.18).Text = "Water";
            watch = Scene.Add("Stopwatch", 1.15, 0.08, -0.85); watch.Turn = new V3(90, 0, 0); watch.Scale = 0.9; watch.Tap = "go";
            display = Scene.Display(watch, "Display", 0.2, "A7F3D0");
            stream = Scene.Emit(new Emitter { Size = 0.028, Colour = "E4EEF4", Alpha = 0.95, Gravity = 14, Life = 0.4, Spread = 0.02 });

            bool Free() => phase == Phase.Ready;
            thio = Slider("thio", "Thiosulphate solution", 10, 50, 10, 50, "cm³", Changed); thio.Visible = Free;
            water = Slider("water", "Water", 0, 40, 10, 0, "cm³", Changed); water.Visible = Free;
            temp = Slider("temp", "Temperature", 20, 50, 10, 20, "°C", Changed); temp.Visible = Free;
            var go = Button("go", "Start", Go, true);
            go.Text = () => phase == Phase.Ready ? "Add the acid and start the clock" : phase == Phase.Pouring ? "Pouring the acid…" : phase == Phase.Running ? "Stop! The cross is gone" : "Rinse the flask for the next run";
            go.Enabled = () => phase != Phase.Pouring;
            axis = Choice("axis", "Graph of 1/t against", new[] { "Concentration", "Temperature" }); axis.Visible = () => runs.Count >= 2 && phase != Phase.Running && phase != Phase.Pouring;
            Read("Stopwatch", () => Fix(clock, 1) + " s");
            Read("Mixture", () => $"{Num(Mixed)} cm³ at {Num(temp.Value)} °C");
            Table.Columns = new[] { new Column("Concentration", "mol·dm⁻³", 2), new Column("Total volume", "cm³", 0), new Column("Temperature", "°C", 0), new Column("Time", "s", 1), new Column("1/t", "s⁻¹", 4) };
            Table.Needed = 5; Table.MaxRows = 12;
            Message = "Choose the mixture. Keep thiosulphate and water at 50 cm³ in total.";
            Ask();
        }

        void Changed()
        {
            if (Mixed != Full) Message = $"Thiosulphate and water add up to {Num(Mixed)} cm³. Make the total 50 cm³ for a fair test.";
            else if (Muddled(C, Mixed, temp.Value)) Message = "Careful: you have changed more than one thing since your recorded runs. Change one variable at a time.";
            else Message = "The mixture is ready. Add the acid when you are ready to watch the cross.";
        }

        /// <summary>True when no recorded run differs from this one in a single variable, so no fair comparison is possible.</summary>
        bool Muddled(double c, double volume, double t) => Kept.Count > 0 && !Kept.Any(r => (r.C != c ? 1 : 0) + (r.Volume != volume ? 1 : 0) + (r.T != t ? 1 : 0) <= 1);
        List<Run> Kept { get { runs.RemoveAll(r => !Table.Rows.Contains(r.Row)); return runs; } }

        void Go()
        {
            if (phase == Phase.Ready)
            {
                phase = Phase.Pouring; move = 0; clock = 0; recorded = false;
                // The cross is hidden by a fixed amount of sulphur under each square centimetre, so t = constant ÷ (rate × depth).
                hides = FullTime * (Full / thio.Value) / Boost(Energy, 273 + temp.Value + Wobble(0.4), 293) * (1 + Wobble(0.02));
                Message = "Look down through the flask at the cross.";
            }
            else if (phase == Phase.Running)
            {
                phase = Phase.Stopped;
                now = new Run { C = Math.Round(C, 4), Volume = Mixed, T = temp.Value, Time = Math.Round(clock, 1) };
                Message = clock < hides * 0.75 ? "You stopped early: the cross was still visible. Rinse the flask and try this mixture again."
                    : clock > hides * 1.35 ? "The cross was gone some time ago. Rinse the flask and try this mixture again."
                    : $"The cross disappeared after {Num(clock, 1)} s. Record it.";
            }
            else if (phase == Phase.Stopped) { phase = Phase.Ready; clock = 0; now = null; Changed(); }
        }

        /// <summary>How clearly the cross shows through the mixture, from 1 to 0. The eye loses it at about 0,02.</summary>
        double Contrast => phase < Phase.Running ? 1 : Math.Exp(-3.9 * Math.Pow(clock / hides, 2));

        protected override void Tick(double dt)
        {
            if (phase == Phase.Pouring)
            {
                move += dt;
                if (move > 2.2) { phase = Phase.Running; Message = "Watch the cross. Stop the clock when you can't see it any more."; }
            }
            if (phase == Phase.Running) { clock += dt * Speed; if (clock > hides * 3) { Go(); } }

            // A warm mixture waits in the water bath, then moves onto the cross.
            double wait = phase == Phase.Ready && temp.Value > 20 ? 1 : 0;
            flaskAt = Ease(flaskAt, wait, 6, dt);
            V3 card = new V3(0, 0.025, 0), tank = bath.Anchor("Floor");
            flask.At = Carry(card, tank, flaskAt, 1.1);
            double p = Smooth((move - 0.7) / 0.5) * (phase == Phase.Ready ? 0 : 1 - Smooth((move - 1.9) / 0.5));
            if (phase == Phase.Running || phase == Phase.Stopped) move += dt;
            acid.At = V3.Lerp(acidHome, new V3(0.62, 1.42, 0), p) + V3.Up * (Math.Sin(p * Math.PI) * 0.4);
            double pour = phase == Phase.Pouring ? Smooth((move - 1.2) / 0.4) : 1;
            acid.Turn = new V3(0, 0, 105 * p * Smooth((move - 1.0) / 0.4));
            double poured = phase == Phase.Ready ? 0 : pour;
            acid.Liquid.Volume = Acid * (1 - poured);
            stream.At = new V3(-0.1, 1.2, 0); stream.Rate = phase == Phase.Pouring && pour > 0.02 && pour < 0.98 ? 70 : 0;

            double sulphur = 1 - Math.Sqrt(Contrast);       // light passes the top and the bottom of the liquid
            flask.Liquid.Volume = Mixed + Acid * poured;
            flask.Liquid.Colour = Mix("DDECF4", "F0E9B8", Math.Min(1, sulphur * 2.5));
            flask.Liquid.Alpha = Math.Max(0.16, sulphur);
            display.Text = Fix(clock, 1) + " s";
            bathDisplay.Text = temp.Value > 20 ? Num(temp.Value) + " °C" : "Off";
            bath["Lamp"].Glow = temp.Value > 20 ? 1 : 0; bath["Lamp"].Colour = temp.Value > 20 ? "FF7A1A" : "4A3426";

            // Look straight down while the reaction runs.
            bool above = phase == Phase.Running || phase == Phase.Pouring && move > 1.7;
            if (above != camera > 0.5 || dt == 0) { camera = above ? 1 : 0; if (above) Scene.Look(0.3, 0.2, -0.1, 4.6, 0, 80); else Scene.Look(-0.2, 0.62, 0, 8.1, 6, 20); }
        }

        protected override Cell[] Measure()
        {
            if (phase != Phase.Stopped) { Message = phase == Phase.Running ? "Stop the clock first." : "Do a run first: add the acid and time the cross."; return null; }
            if (recorded) { Message = "You have already recorded this run. Rinse the flask for the next one."; return null; }
            recorded = true;
            Message = now.Volume != Full ? "Recorded, but the total volume was not 50 cm³, so you can't compare this run fairly with the others."
                : Muddled(now.C, now.Volume, now.T) ? "Recorded, but you changed the concentration and the temperature together. You can't tell which one changed the rate."
                : clock < hides * 0.75 ? "Recorded, but the cross was still visible, so the time is too short." : "Recorded. Rinse the flask and change one variable.";
            now.Row = new Cell[] { now.C, now.Volume, now.T, now.Time, 1 / now.Time };
            runs.Add(now);
            return now.Row;
        }

        // ---- fair groups of runs: everything the same except one variable
        List<Run> Fair(bool byTemperature)
        {
            var good = Kept.Where(r => r.Volume == Full);
            var group = byTemperature ? good.GroupBy(r => r.C).OrderByDescending(g => g.Select(r => r.T).Distinct().Count()).FirstOrDefault()
                : good.GroupBy(r => r.T).OrderByDescending(g => g.Select(r => r.C).Distinct().Count()).FirstOrDefault();
            return group == null ? new List<Run>() : group.ToList();
        }

        public override Graph Graph()
        {
            if (Kept.Count == 0) return null;
            bool byT = axis.Index == 1; var fair = Fair(byT); double X(Run r) => byT ? r.T : r.C;
            var g = new Graph { Title = byT ? "1/t against temperature" : "1/t against concentration", X = byT ? "Temperature (°C)" : "Concentration of Na₂S₂O₃ (mol·dm⁻³)", Y = "1/t (s⁻¹)", MinX = byT ? 10 : (double?)null };
            string same = fair.Count == 0 ? "" : byT ? $"All at {Num(fair[0].C)} mol·dm⁻³" : $"All at {Num(fair[0].T)} °C";
            var main = new Series { Name = same, Colour = "2563EB", Fit = !byT };
            main.Points.AddRange(fair.Select(r => (X(r), 1 / r.Time)));
            g.Series.Add(main);
            var rest = Kept.Where(r => !fair.Contains(r)).ToList();
            if (rest.Count > 0) { var s = new Series { Name = "Other runs", Colour = "94A3B8" }; s.Points.AddRange(rest.Select(r => (X(r), 1 / r.Time))); g.Series.Add(s); }
            return g;
        }

        /// <summary>The time the learner's own straight line gives for a concentration. Without a good line, the true value.</summary>
        double Predict(double c)
        {
            var fair = Fair(false);
            if (fair.Select(r => r.C).Distinct().Count() >= 3) { var (m, b) = Lab.Graph.BestFit(fair.Select(r => (r.C, 1 / r.Time)).ToList()); if (m * c + b > 0) return 1 / (m * c + b); }
            return FullTime * Stock / c;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Observing the reaction", Marks = 1, Ask = "Why does the cross disappear?",
                Options = new[] { "Solid sulphur forms and makes the mixture cloudy", "Sulphur dioxide gas fills the flask", "The acid dissolves the ink of the cross" },
                Right = 0, Why = "Sulphur does not dissolve in water. Tiny solid bits of it spread through the mixture and block the light."
            });
            double v = 35;
            Questions.Add(new Question
            {
                Concept = "Dilution", Marks = 2, Unit = "mol·dm⁻³", Ask = "A learner mixes 35 cm³ of the 0,15 mol·dm⁻³ thiosulphate solution with 15 cm³ of water. Calculate the new concentration of thiosulphate.",
                Answer = () => Stock * v / 50,
                Slips =
                {
                    new Slip { Code = "water-only", Value = () => Stock * v / 15, Help = "Divide by the total volume, not by the volume of water." },
                    new Slip { Code = "used-water", Value = () => Stock * 15 / 50, Help = "You used the volume of water. How much thiosulphate solution was there?" }
                },
                Working = () => new[] { "c<sub>1</sub>V<sub>1</sub> = c<sub>2</sub>V<sub>2</sub>", "(0,15)(35) = c<sub>2</sub>(50)", "c<sub>2</sub> = 0,105 mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Reading the graph", Marks = 3, Unit = "s", Within = 0.08, Ask = "Use the straight line on your graph of 1/t against concentration. How long would the cross take to disappear at a concentration of 0,105 mol·dm⁻³, at the temperature of that line?",
                Answer = () => Predict(0.105),
                Slips = { new Slip { Code = "gave-rate", Value = () => 1 / Predict(0.105), Help = "That is 1/t. Now find t." } },
                Working = () => new[] { "Read 1/t from the line at 0,105 mol·dm⁻³", $"1/t = {Num(1 / Predict(0.105), 4)} s⁻¹", $"t = 1 ÷ {Num(1 / Predict(0.105), 4)} = {Num(Predict(0.105), 1)} s" }
            });
            Questions.Add(new Question
            {
                Concept = "Fair test", Marks = 2, Ask = "Why must the total volume in the flask be the same in every run?",
                Options = new[] { "So that the depth of liquid over the cross and the acid's concentration stay the same", "So that the reaction makes the same mass of sulphur each time", "So that the activation energy stays the same" },
                Right = 0, Why = "You look through the whole depth of the mixture. A deeper mixture hides the cross with less sulphur in each cm³, and more water also dilutes the acid.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-products", Help = "Diluted mixtures hold less thiosulphate, so the final mass of sulphur is not the same. Think about what you look through." },
                    new Slip { Option = 2, Code = "ea-changes", Help = "Volume does not change the activation energy. Think about what you look through." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Temperature and collisions", Marks = 2, Ask = "What is the main reason why the reaction is faster at a higher temperature?",
                Options = new[] { "More particles have enough kinetic energy to react when they collide", "The activation energy becomes lower", "There are more particles in each cm³" },
                Right = 0, Why = "At a higher temperature more particles have kinetic energy equal to or larger than the activation energy, so there are more effective collisions per second.",
                Slips =
                {
                    new Slip { Option = 1, Code = "heat-lowers-ea", Help = "Only a catalyst gives a path with a lower activation energy." },
                    new Slip { Option = 2, Code = "heat-is-concentration", Help = "That would be a higher concentration. Heating does not add particles." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Sources of error", Marks = 2, Ask = "A learner always waits a few seconds after the cross is gone before stopping the clock. How does this change the calculated rate, 1/t?",
                Options = new[] { "It is too low", "It is too high", "It does not change" },
                Right = 0, Why = "The time is too long, and 1 divided by a larger number is smaller. The fastest runs have the largest percentage error.",
                Slips = { new Slip { Option = 1, Code = "error-direction", Help = "The recorded time is too long. What happens to 1/t?" }, new Slip { Option = 2, Code = "error-ignored", Help = "The recorded time is wrong, so 1/t must change too." } }
            });
        }
    }
}
