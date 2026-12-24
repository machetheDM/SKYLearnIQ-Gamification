using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A kettle and a bar heater on the same 220 V supply: rms values, power, energy and cost.</summary>
    public class TwoAppliances : ElectrodynamicsProblem
    {
        const double Volts = 220, Hertz = 50, Period = 1 / Hertz;
        double peak, heaterWatts, rate; int minutes, hours;
        Prop kettle, heater, ammeter; readonly Prop[] sockets = new Prop[2]; LabChoice kettleOn, heaterOn, screen; ElectrodynamicsBoard board; Sign display, steady, steadyName, across;
        readonly ElectrodynamicsFlow supply = new ElectrodynamicsFlow(), first = new ElectrodynamicsFlow(), second = new ElectrodynamicsFlow(); Emitter steam; double warm, hot;
        Question meaning, kettleRms, heaterRms, total, energy;

        public override string Id => "exam-kettle-and-heater";
        public override string Title => "A kettle and a heater on 220 V";
        public override string Aim => "Change a maximum current to an rms current. Then use rms values to find resistance, total current, energy and cost.";
        public override string[] Problem => new[]
        {
            "In the Dlamini family's kitchen, a kettle and a bar heater are connected in parallel to the AC mains supply. The supply is 220 V (rms), with a frequency of 50 Hz.",
            $"When only the kettle is on, the maximum (peak) current in it is {Num(peak)} A. The heater is marked {Num(heaterWatts)} W; 220 V.",
            "An ammeter in the supply cable measures the total rms current. Ignore the resistance of the cables, and assume that the resistance of each appliance stays the same."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 9.3", "NSC May/June 2025 P1, question 9.2", "NSC November 2023 P1, question 9.2", "NSC May/June 2023 P1, question 9.2", "NSC November 2022 P1, question 9.2", "NSC November 2016 P1, question 9.2" };
        public override string Model => "Each cable has a live wire and a neutral wire inside, but the picture shows the current as one row of dots. The dots move to and fro much more slowly than the real 50 times each second.";
        public override string[] DataSheet => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", "I<sub>rms</sub> = I<sub>max</sub> / √2", "P<sub>ave</sub> = V<sub>rms</sub> I<sub>rms</sub>", "P<sub>ave</sub> = I<sup>2</sup><sub>rms</sub> R", "P<sub>ave</sub> = V<sup>2</sup><sub>rms</sub> / R", "W = P Δt" };

        double KettleRms => peak / Math.Sqrt(2);
        double HeaterRms => heaterWatts / Volts;
        double KettleNow => kettleOn.Index * KettleRms;
        double HeaterNow => heaterOn.Index * HeaterRms;
        static double Wave(double t) => Math.Sin(2 * Math.PI * Hertz * t);
        bool Power => screen.Index == 1;

        protected override void Build()
        {
            peak = 11.8 + 0.4 * Random.Next(0, 5); heaterWatts = 900 + 100 * Random.Next(0, 5); minutes = Random.Next(3, 7); hours = Random.Next(2, 6); rate = 3.1 + 0.05 * Random.Next(0, 17);
            Scene.Room = "ElectrodynamicsKitchen";
            kettle = Scene.Add("ElectrodynamicsKettle", -2.45, 0, 0.1); kettle.Tap = "kettle"; heater = Scene.Add("ElectrodynamicsHeater", 2.35, 0, 0.1); heater.Tap = "heater";
            ammeter = Scene.Add("ElectrodynamicsAmmeter", -2.6, 3.62, 2.2); ammeter.Scale = 1.15; display = Scene.Display(ammeter, "Display", 0.44, "7CFC9A");
            for (int i = 0; i < 2; i++) { sockets[i] = Scene.Add("ElectrodynamicsSocket", i == 0 ? -0.62 : 0.62, 2.3, 2.2); sockets[i].Scale = 0.95; sockets[i].Tap = i == 0 ? "kettle" : "heater"; }
            V3 split = new V3(0, 3.62, 2.06);
            supply.Set(Pipe(new V3(-6.5, 3.62, 2.06), ammeter.Anchor("In")), Pipe(ammeter.Anchor("Out"), split));
            first.Set(Pipe(split, new V3(-0.62, 3.62, 2.06), sockets[0].Anchor("Feed")), Cable(sockets[0].Anchor("Cable"), kettle.Anchor("Cable"), -1.0));
            second.Set(Pipe(split, new V3(0.62, 3.62, 2.06), sockets[1].Anchor("Feed")), Cable(sockets[1].Anchor("Cable"), heater.Anchor("Cable"), 0.85));
            board = new ElectrodynamicsBoard(Scene, new V3(0.55, 6.02, 2.0), 1.05) { Left = -1.75 }; board.Prop["Legs"].Visible = false;
            steady = board.Name("", "B45309", 0.22); steadyName = board.Name("", "B45309", 0.19); across = Scene.Label("220 V (rms), 50 Hz", -3.1, 4.55, 2.0, 0.24, "0F766E");
            steam = Scene.Emit(new Emitter { Speed = new V3(-0.35, 0.9, 0), Life = 1.5, Size = 0.09, Grow = 0.16, Spread = 0.12, Wander = 0.3, Alpha = 0.35, Colour = "FFFFFF" });
            kettleOn = Choice("kettle", "Kettle", new[] { "Off", "On" }, Tell); kettleOn.Index = 1;
            heaterOn = Choice("heater", "Heater", new[] { "Off", "On" }, Tell);
            screen = Choice("screen", "The screen shows the kettle's", new[] { "Current", "Power" });
            Ask();
            Timeline(2 * Period, 0.008, places: 3);
            Scene.Look(0, 3.6, 0.5, 14.1, 5, 8); Message = "Switch the appliances on and off. Press Play and look at how the dots move in the cables.";
        }

        static readonly Func<IList<V3>, List<V3>> Curved = p => ElectrodynamicsDraw.Bend(p, 0.25);
        /// <summary>A cable on the wall.</summary>
        IEnumerable<V3> Pipe(params V3[] points) { var p = Curved(points); Scene.Shape("475569").Tube(p, 0.055, 8); return Out(p); }
        /// <summary>A loose cable from a plug, down the wall and over the counter to an appliance.</summary>
        IEnumerable<V3> Cable(V3 from, V3 to, double x) { var p = ElectrodynamicsDraw.Bend(new[] { from, new V3(from.X, 0.06, from.Z), new V3((from.X + to.X) / 2, 0.06, 1.35), new V3(to.X - 0.3 * Math.Sign(to.X), 0.06, to.Z), to }, 0.3); Scene.Shape("1F2937").Tube(p, 0.055, 8); return Out(p); }
        /// <summary>The dots run on the front of a cable, where the learner sees them.</summary>
        static IEnumerable<V3> Out(IEnumerable<V3> p) => p.Select(v => v + new V3(0, 0.03, -0.05)).ToList();

        void Tell() => Message = (kettleOn.Index, heaterOn.Index) switch { (0, 0) => "Both appliances are off. There is no current.", (1, 0) => "Only the kettle is on. The ammeter measures the current in the kettle.", (0, 1) => "Only the heater is on. The ammeter measures the current in the heater.", _ => "Both are on. The supply cable carries the current of both appliances." };
        Action Set(int k, int h, int view = 0) => () => { kettleOn.Index = k; heaterOn.Index = h; screen.Index = view; };
        string Meter()
        {
            bool known = (kettleOn.Index == 0 || kettleRms.Closed) && (heaterOn.Index == 0 || heaterRms.Closed) && (kettleOn.Index + heaterOn.Index < 2 || total.Closed);
            return known ? Fix(KettleNow + HeaterNow, 2) + " A" : "? A";
        }

        protected override void Pose(double dt)
        {
            bool k = kettleOn.Index == 1, h = heaterOn.Index == 1; double ease = dt <= 0 ? 0 : 1 - Math.Exp(-2.5 * dt);
            warm += ((k ? 1 : 0) - warm) * ease; hot += ((h ? 1 : 0) - hot) * ease;
            kettle["Light"].Glow = k ? 1 : 0; steam.At = kettle.Anchor("Spout"); steam.Rate = warm > 0.7 ? 26 : 0;
            foreach (string bar in new[] { "Bar1", "Bar2" }) { heater[bar].Colour = hot > 0.08 ? "FF5A1F" : null; heater[bar].Glow = hot; }
            sockets[0]["Rocker"].Turn = new V3(k ? 12 : -12, 0, 0); sockets[1]["Rocker"].Turn = new V3(h ? 12 : -12, 0, 0);
            display.Text = Meter();

            double go = Playing ? Wave(Now) * 0.2 : 0; Scene.Dots.Clear();
            if (k || h) supply.Move(Scene, go * (KettleNow + HeaterNow), dt, 0.075);
            if (k) first.Move(Scene, go * KettleNow, dt, 0.075);
            if (h) second.Move(Scene, go * HeaterNow, dt, 0.075);

            // The kettle's current, or its power. The steady line is the direct current that heats the kettle equally fast.
            string key = screen.Index + "" + k; double on = k ? 1 : 0, max = Power ? 2 * KettleRms * Volts : peak; bool named = Power ? energy.Closed : true, level = k && (Power ? meaning.Closed : kettleRms.Closed);
            Func<double, double> f = Power ? t => on * Wave(t) * Wave(t) : (Func<double, double>)(t => on * Wave(t));
            board.Axes(k ? Power ? "Power of the kettle (W)" : "Current in the kettle (A)" : "The kettle is off", "Time (s)", 2 * Period, Power ? -0.3 : -1.25, 1.12, new[] { (0.01, "0,01"), (0.02, "0,02"), (0.03, "0,03"), (0.04, "0,04") },
                !k ? new (double, string)[0] : Power ? new[] { (1.0, named ? Num(max, 0) : "") } : new[] { (1.0, Num(peak)), (-1.0, "−" + Num(peak)) });
            board.Curve(0, key, "CBD5E1", f, 0, 2 * Period, 200); board.Curve(1, key, Power ? "C2410C" : "2563EB", f, 0, Now, 200); board.Mark(Now, f(Now), k);
            if (level) board.Curve(2, key + "s", "B45309", t => Power ? 0.5 : 1 / Math.Sqrt(2), 0, 2 * Period, 4, 0.03); else board.Hide(2);
            steady.Text = Power ? energy.Closed ? Num(max / 2, 0) + " W" : "average" : Num(KettleRms) + " A"; board.Put(steady, 0, Power ? 0.5 : 1 / Math.Sqrt(2), level, 0); steady.At = new V3(-2.18, steady.At.Y, steady.At.Z);
            steadyName.Text = Power ? "the same average power with a direct current" : "rms: a direct current that heats equally fast"; board.Put(steadyName, 0, 0, level); steadyName.At = new V3(-0.35, -1.14, -0.06);
        }

        public override Graph Graph()
        {
            if (kettleOn.Index + heaterOn.Index == 0) return null;
            var g = new Graph { Title = "Current against time", X = "Time (s)", Y = "Current (A)", MinX = 0, MaxX = 2 * Period };
            void Add(double top, string colour, string name) { var s = new Series { Line = true, Colour = colour, Name = name }; for (int i = 0; i <= 120; i++) s.Points.Add((2 * Period * i / 120, top * Wave(2 * Period * i / 120))); g.Series.Add(s); }
            if (kettleOn.Index == 1) Add(peak, "2563EB", "Kettle");
            if (heaterOn.Index == 1 && heaterRms.Closed) Add(HeaterRms * Math.Sqrt(2), "EA580C", "Heater");
            if (kettleOn.Index + heaterOn.Index == 2 && total.Closed) Add((KettleRms + HeaterRms) * Math.Sqrt(2), "15803D", "Total");
            return g.Series.Count == 0 ? null : g;
        }

        void Ask()
        {
            double root = Math.Sqrt(2), r = Volts / KettleRms, watts = Volts * KettleRms, seconds = minutes * 60, kilo = heaterWatts / 1000, all = kilo * hours * 30;
            Questions.Add(meaning = new Question
            {
                Number = "5.1", Concept = "Define rms current", Marks = 2, Ask = "Define the term root mean square (rms) value of an alternating current.",
                Options = new[] { "The alternating current that dissipates energy at the same rate as an equivalent direct current", "The largest current that is reached in one cycle", "The average of the alternating current over one full cycle", "The direct current that a rectifier makes from an alternating current" },
                Why = "The word energy (or heat, or power) must be in your definition, and you must compare the alternating current with a direct current.",
                Slips = { new Slip { Option = 1, Code = "rms-is-peak", Help = "That is the maximum or peak value." }, new Slip { Option = 2, Code = "rms-is-mean", Help = "The current is positive for as long as it is negative. What is its average over a full cycle?" } },
                Show = Run(() => 0, () => End, "The screen shows the power of the kettle. The current changes direction, but does the kettle ever give heat back? Which effect of the current can you compare with a direct current?", Set(1, 0, 1)),
                Prove = Run(() => 0, () => End, "The screen shows the power of the kettle. AC heats it in pulses. The flat line is a direct current that gives the same energy in the same time.", Set(1, 0, 1))
            });
            Questions.Add(kettleRms = new Question
            {
                Number = "5.2", Concept = "rms current from the maximum", Marks = 3, Unit = "A", Ask = "Calculate the rms current in the kettle.", Answer = () => KettleRms,
                Slips = { new Slip { Code = "times-root-two", Value = () => peak * root, Help = "The rms value must be smaller than the maximum value." }, new Slip { Code = "divide-by-two", Value = () => peak / 2, Help = "Divide the maximum by √2, not by 2." } },
                Working = () => new[] { "I<sub>rms</sub> = I<sub>max</sub> / √2", $"= {Num(peak)} / √2", $"= {Num(KettleRms)} A" },
                Show = Run(() => 0, () => Period, "Only the kettle is on. Read the highest point of its graph. Is that the rms value?", Set(1, 0)),
                Prove = Freeze(() => Period / 8, "The ammeter reads the rms current. On the graph, the flat line is at the same value.", Set(1, 0))
            });
            Questions.Add(new Question
            {
                Number = "5.3", Concept = "Resistance of an appliance", Marks = 3, Unit = "Ω", Ask = "Calculate the resistance of the kettle's element.", Answer = () => r,
                Slips = { new Slip { Code = "peak-with-rms", Value = () => Volts / peak, Help = "220 V is an rms value. Use the rms current with it." }, new Slip { Code = "upside-down", Value = () => KettleRms / Volts, Help = "R = V ÷ I, not I ÷ V." } },
                Working = () => new[] { "R = V<sub>rms</sub> / I<sub>rms</sub>", $"= 220 / {Num(KettleRms)}", $"= {Num(r)} Ω" }
            });
            Questions.Add(heaterRms = new Question
            {
                Number = "5.4", Concept = "Current from the power rating", Marks = 3, Unit = "A", Ask = "Calculate the rms current in the heater when it is on.", Answer = () => HeaterRms,
                Slips = { new Slip { Code = "divide-again", Value = () => HeaterRms / root, Help = "The power and the 220 V already give an rms current. Don't divide by √2 again." }, new Slip { Code = "peak-for-rms", Value = () => HeaterRms * root, Help = "That is the maximum current." }, new Slip { Code = "upside-down", Value = () => Volts / heaterWatts, Help = "I = P ÷ V, not V ÷ P." } },
                Working = () => new[] { "P<sub>ave</sub> = V<sub>rms</sub> I<sub>rms</sub>", $"{Num(heaterWatts)} = (220) I<sub>rms</sub>", $"I<sub>rms</sub> = {Num(HeaterRms)} A" },
                Show = Run(() => 0, () => End, "Only the heater is on. Its label gives its average power and its rms voltage. The question mark on the ammeter is the current that you must find.", Set(0, 1)),
                Prove = Run(() => 0, () => End, "Only the heater is on, and the ammeter shows its rms current.", Set(0, 1))
            });
            Questions.Add(total = new Question
            {
                Number = "5.5", Concept = "Total current in parallel", Marks = 2, Unit = "A", Ask = "Both appliances are now on. Calculate the reading on the ammeter.", Answer = () => KettleRms + HeaterRms,
                Slips = { new Slip { Code = "peak-plus-rms", Value = () => peak + HeaterRms, Help = "Add two rms values. Don't use the kettle's maximum current." }, new Slip { Code = "kettle-only", Value = () => KettleRms, Help = "That is the current in the kettle alone. What does the supply cable carry?" } },
                Working = () => new[] { "The appliances are in parallel, so their currents add.", "I = I<sub>kettle</sub> + I<sub>heater</sub>", $"= {Num(KettleRms)} + {Num(HeaterRms)}", $"= {Num(KettleRms + HeaterRms)} A" },
                Show = Run(() => 0, () => End, "Follow the dots from the ammeter to the place where the cable splits. The supply cable carries the current of both branches.", Set(1, 1)),
                Prove = Run(() => 0, () => End, "Both appliances are on, and the ammeter shows the total rms current.", Set(1, 1))
            });
            Questions.Add(new Question
            {
                Number = "5.6", Concept = "One appliance is switched off", Marks = 1, Ask = "The heater is switched off while the kettle stays on. What happens to the rms current in the kettle?",
                Options = new[] { "It stays the same", "It increases", "It decreases" },
                Why = "The kettle still has 220 V across it and its resistance is the same, so I = V / R gives the same current. Only the total current decreases.",
                Slips = { new Slip { Option = 1, Code = "current-is-shared", Help = "The supply does not share out a fixed current. What is the voltage across the kettle now?" } },
                Show = Run(() => 0, () => End, "Both are on. Each appliance has its own branch from the supply. Does the voltage across the kettle depend on the heater?", Set(1, 1)),
                Prove = Run(() => 0, () => End, "Only the kettle is on now. The ammeter shows the same current for the kettle as before.", Set(1, 0))
            });
            Questions.Add(energy = new Question
            {
                Number = "5.7", Concept = "Energy of an appliance", Marks = 3, Unit = "J", Ask = $"The kettle is on for {minutes} minutes. Calculate the electrical energy that it uses.", Answer = () => watts * seconds,
                Slips = { new Slip { Code = "minutes", Value = () => watts * minutes, Help = "Change the minutes to seconds." }, new Slip { Code = "peak-current", Value = () => Volts * peak * seconds, Help = "Use the rms current for the average power, not the maximum current." } },
                Working = () => new[] { "W = P<sub>ave</sub> Δt = V<sub>rms</sub> I<sub>rms</sub> Δt", $"= (220)({Num(KettleRms)})({minutes} × 60)", $"= {Num(watts * seconds)} J" }
            });
            Questions.Add(new Question
            {
                Number = "5.8", Concept = "Cost of electricity", Marks = 3, Unit = "R", Ask = $"The heater is on for {hours} hours every day. Electricity costs R{Fix(rate, 2)} per kWh. Calculate the cost of using the heater for 30 days, in rand.", Answer = () => all * rate,
                Slips = { new Slip { Code = "one-day", Value = () => kilo * hours * rate, Help = "That is the cost for one day." }, new Slip { Code = "watts-for-kilowatts", Value = () => heaterWatts * hours * 30 * rate, Help = "Change the power to kilowatts first: 1 kW = 1 000 W." }, new Slip { Code = "no-hours", Value = () => kilo * 30 * rate, Help = "A kilowatt-hour is power in kW × time in hours. Did you use the hours?" } },
                Working = () => new[] { "Energy in kWh = P (in kW) × t (in hours)", $"= {Num(kilo)} × {hours} × 30 = {Num(all)} kWh", $"Cost = {Num(all)} × {Fix(rate, 2)}", $"= R{Fix(all * rate, 2)}" }
            });
        }
    }
}
