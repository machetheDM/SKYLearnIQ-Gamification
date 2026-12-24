using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>emf and terminal potential difference: three lamps in parallel, switched on one at a time.</summary>
    public class LostVolts : ElectricityBase
    {
        double emf, r, current, volts;
        readonly bool[] on = new bool[3]; readonly double[] bright = new double[3];
        Prop battery; readonly Prop[] switches = new Prop[3]; readonly Bulb[] lamps = new Bulb[3];
        Dial ammeter, voltmeter;
        readonly Flow supply = new Flow(), back = new Flow(); readonly Flow[] rows = { new Flow(), new Flow(), new Flow() }, left = { new Flow(), new Flow() }, right = { new Flow(), new Flow() };

        public override string Id => "emf-terminal-pd";
        public override string Title => "Why do lamps dim when more are switched on?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare the emf of a battery with its terminal potential difference as the current grows.";
        public override string[] Method => new[] { "Record the readings with all the lamps off.", "Switch on one lamp. Record the readings and look at its brightness.", "Switch on the second and third lamps, and record each time.", "Compare the voltmeter readings." };
        public override (string, string)[] Variables => new[] { ("Independent", "Number of lamps switched on"), ("Dependent", "Current and terminal potential difference"), ("Controlled", "The same battery and identical lamps") };
        public override string[] Safety => new[] { "Lamps get hot. Let them cool before you touch them.", "Never short-circuit a battery with a single lead." };
        public override string Model => "The battery does not run down here. A real battery slowly would. " + DotsShow;
        public override string[] DataSheet => new[] { "emf = I(R + r)", "emf = V<sub>external</sub> + V<sub>internal</sub>", "W = Vq" };

        int Count => on.Count(x => x);
        // A filament is hotter, and so has more resistance, when the potential difference is larger. About 12 Ω at 6 V.
        static double LampCurrent(double v) => v <= 0 ? 0 : v / (3 + 9 * Math.Pow(v / 6, 0.6));

        protected override void Build()
        {
            emf = 6 + 0.05 * Random.Next(0, 7); r = 1.3 + 0.1 * Random.Next(0, 6);
            Scene.Look(-0.55, 0.5, 0, 12, 4, 31);
            battery = Scene.Add("Battery6V", -2.6, 0, -0.9);
            voltmeter = Meter("V", -3.8, 1.0, () => volts, 0.012);
            ammeter = Meter("A", -1.2, 1.5, () => current, 0.006);
            for (int i = 0; i < 3; i++)
            {
                double z = 1.2 - 1.25 * i; int n = i;
                switches[i] = Scene.Add("Switch", 0.75, 0, z); lamps[i] = AddLamp(2.3, z); switches[i].Tap = lamps[i].Prop.Tap = "lamp" + (i + 1);
                var b = Button("lamp" + (i + 1), "Lamp " + (i + 1), () => { on[n] = !on[n]; Solve(); ReadNow(); Message = Count == 0 ? "All the lamps are off, so no current flows." : Count == 1 ? "One lamp is on. Compare the voltmeter with its first reading." : $"{Count} lamps are on. Look at their brightness and at both meters."; });
                b.Text = () => $"Switch lamp {n + 1} {(on[n] ? "off" : "on")}";
            }
            V3 A(int i) => switches[i].Anchor("A"); V3 B(int i) => lamps[i].Prop.Anchor("B");
            var plus = Wire(battery.Anchor("Plus"), Pin(ammeter, "Plus"), Red, new V3(-2.75, 0, 0.7), new V3(-2.3, 0, 1.4));
            var into = Wire(Pin(ammeter, "Minus"), A(0), Red);
            var minus = Wire(B(2), battery.Anchor("Minus"), Black, new V3(2.9, 0, -2.25), new V3(-1.7, 0, -2.25));
            supply.Set(plus.Path, ThroughMeter(ammeter.Prop), into.Path); back.Set(minus.Path);
            for (int i = 0; i < 3; i++)
            {
                var link = Wire(switches[i].Anchor("B"), lamps[i].Prop.Anchor("A"), Green);
                rows[i].Set(Through(switches[i], "A", "B", new V3(-0.24, 0.25, 0), new V3(0.26, 0.25, 0)), link.Path, ThroughLamp(lamps[i].Prop));
                if (i == 2) break;
                left[i].Set(Wire(A(i), A(i + 1), Red).Path); right[i].Set(Wire(B(i), B(i + 1), Black).Path);
            }
            Drape(Pin(voltmeter, "Plus"), battery.Anchor("Plus"), Blue);
            Drape(Pin(voltmeter, "Minus"), battery.Anchor("Minus"), Blue);
            Read("Ammeter", () => Fix(ammeter.Shown, 2) + " A");
            Read("Voltmeter", () => Fix(voltmeter.Shown, 2) + " V");
            Table.Columns = new[] { new Column("Lamps on", "", 0), new Column("Current", "A"), new Column("Voltmeter reading", "V") };
            Table.Needed = 4; Table.MaxRows = 4;
            Message = "All the lamps are off. Record the voltmeter reading first.";
            Solve(); Ask();
        }

        void Solve()
        {
            double low = 0, high = emf;
            for (int i = 0; i < 40; i++) { double v = (low + high) / 2; if (v + Count * LampCurrent(v) * r < emf) low = v; else high = v; }
            volts = (low + high) / 2; current = Count * LampCurrent(volts);
        }

        protected override void Tick(double dt)
        {
            ReadMeters(dt); double each = LampCurrent(volts);
            Scene.Dots.Clear();
            const double k = 2.2;
            for (int i = 0; i < 3; i++)
            {
                switches[i]["Lever"].Turn = new V3(0, 0, Ease(switches[i]["Lever"].Turn.Z, on[i] ? 0 : 45, 14, dt == 0 ? 1 : dt));
                // Light grows much faster than the potential difference.
                bright[i] = Ease(bright[i], on[i] ? Math.Pow(volts / 5.6, 3.4) : 0, 9, dt); Shine(lamps[i], bright[i]);
                Move(rows[i], on[i] ? each * k : 0, dt);
                if (i == 2) break;
                double beyond = on.Skip(i + 1).Count(x => x) * each, before = on.Take(i + 1).Count(x => x) * each;
                Move(left[i], beyond * k, dt); Move(right[i], before * k, dt);
            }
            Move(supply, current * k, dt); Move(back, current * k, dt);
        }

        protected override Cell[] Measure()
        {
            if (Table.Numbers("Lamps on").Contains(Count)) { Message = Table.Rows.Count == 4 ? "You have all four rows. Go to the questions." : "You already have this row. Switch another lamp on or off."; return null; }
            Message = Table.Rows.Count == 3 ? "You have all four rows. Go to the questions." : "Recorded. Change the number of lamps.";
            return new Cell[] { (double)Count, ammeter.Shown, voltmeter.Shown };
        }

        double Volts(int lamps)
        {
            var row = Table.Rows.FirstOrDefault(q => q[0].Number == lamps); if (row != null) return row[2].Number;
            return lamps == 0 ? emf : emf * 0.75;
        }
        double Amps3 { get { var row = Table.Rows.FirstOrDefault(q => q[0].Number == 3); return row != null ? row[1].Number : emf * 0.25 / r; } }

        public override Graph Graph() => Table.Rows.Count == 0 ? null : new Graph { Title = "Terminal potential difference against current", X = "Current (A)", Y = "Voltmeter reading (V)", MinY = 0, MinX = 0, Series = { new Series { Points = Table.Rows.Select(q => (q[1].Number, q[2].Number)).ToList(), Fit = true } } };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "emf", Marks = 1, Ask = "All the lamps are off. What does the voltmeter show?",
                Options = new[] { "Zero, because there is no current", "The emf of the battery", "The lost volts" }, Right = 1,
                Why = "With no current, no energy is used inside the battery. The voltmeter then shows the emf.",
                Slips = { new Slip { Option = 0, Code = "no-current-no-volts", Help = "Look at the first row of your table." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lost volts", Marks = 2, Unit = "V", Within = 0.02, WithinAmount = 0.03, Ask = "Use your table. Calculate the potential difference across the internal resistance (the lost volts) with three lamps on.", Answer = () => Volts(0) - Volts(3),
                Slips = { new Slip { Code = "terminal-not-lost", Value = () => Volts(3), Help = "That is the terminal potential difference. How much smaller is it than the emf?" } },
                Working = () => new[] { "V<sub>internal</sub> = emf − V<sub>external</sub>", $"= {Num(Volts(0))} − {Num(Volts(3))} = {Num(Volts(0) - Volts(3))} V" }
            });
            Questions.Add(new Question
            {
                Concept = "Internal resistance", Marks = 3, Unit = "Ω", Within = 0.04, Ask = "Use the same readings to calculate the internal resistance of the battery.", Answer = () => (Volts(0) - Volts(3)) / Amps3,
                Slips =
                {
                    new Slip { Code = "used-external", Value = () => Volts(3) / Amps3, Help = "V ÷ I with the voltmeter reading gives the resistance of the lamps. Use the lost volts." },
                    new Slip { Code = "used-emf", Value = () => Volts(0) / Amps3, Help = "emf ÷ I gives R + r together." }
                },
                Working = () => new[] { "r = V<sub>internal</sub> ÷ I", $"= {Num(Volts(0) - Volts(3))} ÷ {Num(Amps3)} = {Num((Volts(0) - Volts(3)) / Amps3)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "Total resistance", Marks = 1, Ask = "What happens to the external resistance of the circuit when another lamp is switched on in parallel?",
                Options = new[] { "It increases", "It decreases", "It stays the same" }, Right = 1, Why = "Another branch gives the current another path, so the total resistance decreases and the current increases."
            });
            Questions.Add(new Question
            {
                Concept = "Why the lamps dim", Marks = 2, Ask = "Why does each lamp become dimmer when more lamps are switched on?",
                Options = new[]
                {
                    "The battery always gives the same current, and the lamps share it",
                    "The battery's emf becomes smaller",
                    "The larger current gives more lost volts, so the potential difference across each lamp is smaller",
                    "The lamps nearest the battery use up the current"
                }, Right = 2,
                Why = "emf = V + Ir. When I increases, Ir increases, so the potential difference V across the lamps decreases.",
                Slips =
                {
                    new Slip { Option = 0, Code = "constant-current", Help = "Look at the ammeter column in your table. Did the current stay the same?" },
                    new Slip { Option = 1, Code = "emf-changes", Help = "The emf belongs to the battery. Switch all the lamps off and look at the voltmeter again." },
                    new Slip { Option = 3, Code = "current-used-up", Help = "The three lamps have the same brightness." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Lost volts in a car", Marks = 2, Ask = "A driver starts a car with the headlights on. The headlights become dim for a moment. Why?",
                Options = new[] { "The starter motor takes a very large current, so the lost volts in the car battery are large", "The starter motor is in series with the headlights", "The battery's internal resistance becomes zero" }, Right = 0,
                Why = "A starter motor can take more than 100 A. Even a very small internal resistance then gives a large Ir.",
                Slips = { new Slip { Option = 1, Code = "series-with-motor", Help = "The headlights also work when the starter motor is off, so they are not in series." }, new Slip { Option = 2, Code = "r-zero", Help = "With no internal resistance there would be no lost volts at all." } }
            });
        }
    }
}
