using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The formal experiment: three resistors in series, in parallel and in a series–parallel network.</summary>
    public class SeriesParallel : ElectricityBase
    {
        const double Trip = 4;                      // A, where the supply switches itself off
        static readonly string[] Networks = { "Series", "Parallel", "Series–parallel" };
        static readonly string[] Places = { "Whole network", "R₁", "R₂", "R₃" };
        static readonly double[][] Sets = { new double[] { 4, 6, 12 }, new double[] { 5, 10, 15 }, new double[] { 6, 10, 15 }, new double[] { 8, 6, 12 }, new double[] { 5, 12, 12 } };

        double[] marked; readonly double[] real = new double[3];
        double current; readonly double[] amps = new double[3], volts = new double[3];
        LabChoice network, place; LabSlider supply;
        Prop psu; readonly Prop[] resistors = new Prop[3]; readonly Sign[] names = new Sign[3]; Sign screen;
        Dial ammeter, voltmeter;
        Lead toAmmeter, into, back, probeA, probeB; readonly Lead[] links = new Lead[4];
        readonly Flow[] flows = Enumerable.Range(0, 9).Select(_ => new Flow()).ToArray();

        public override string Id => "series-parallel";
        public override string Title => "Resistors in series and in parallel";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Measure the equivalent resistance of a series–parallel network, and compare it with the calculated value.";
        public override string[] Method => new[]
        {
            "Choose a network. The leads move to connect it.",
            "Choose where to connect the voltmeter.",
            "Set the supply voltage and record both meters.",
            "Measure the whole of each network. Then measure each resistor in the series–parallel network.",
            "Compare the measured resistance with the value you calculate."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "How the resistors are connected"), ("Dependent", "Current and potential difference"), ("Controlled", "The same three resistors, supply voltage, temperature")
        };
        public override string[] Safety => new[] { "Resistors get hot when the current is large. Don't touch them.", "Switch the supply off before you change the leads." };
        public override string Model => "The leads connect themselves when you choose a network. The resistors are within 2% of the marked values, and their temperature stays the same. " + DotsShow;
        public override string[] DataSheet => new[] { "R = V / I", "R<sub>s</sub> = R₁ + R₂ + ...", "1/R<sub>p</sub> = 1/R₁ + 1/R₂ + ..." };

        protected override void Build()
        {
            marked = Sets[Random.Next(Sets.Length)];
            for (int i = 0; i < 3; i++) real[i] = marked[i] * (1 + Wobble(0.02));
            Scene.Look(-0.3, 0.5, 0, 12.2, 4, 31);
            psu = Scene.Add("PowerSupply", -3.1, 0, 0.6); psu.Tap = "supply";
            screen = Scene.Display(psu, "Display", 0.24, "7CFC9A");
            ammeter = Meter("A", -1.1, 1.5, () => current, 0.006);
            voltmeter = Meter("V", 1.4, 1.6, () => Across, 0.012); voltmeter.Prop.Tap = "place";
            for (int i = 0; i < 3; i++) { resistors[i] = Scene.Add("Resistor"); names[i] = Scene.Label($"R{"₁₂₃"[i]} = {Num(marked[i])} Ω", 0, 0, 0, 0.21); }
            Lead New(string colour) => new Lead { Shape = Scene.Shape(colour) };
            toAmmeter = New(Red); into = New(Red); back = New(Black); probeA = New(Blue); probeB = New(Blue);
            for (int i = 0; i < 4; i++) links[i] = New(Green);

            network = Choice("network", "Network", Networks, () => { Connect(); Message = "Connected in " + (network.Index == 2 ? "a series–parallel network." : network.Picked.ToLowerInvariant() + "."); });
            place = Choice("place", "Voltmeter across", Places, Probe);
            supply = Slider("supply", "Supply voltage", 0, 12, 1, 0, "V", () => { Solve(); ReadNow(); });
            Read("Ammeter", () => Fix(ammeter.Shown, 2) + " A");
            Read("Voltmeter", () => Fix(voltmeter.Shown, 2) + " V");
            Table.Columns = new[] { new Column("Network"), new Column("Voltmeter across"), new Column("V", "V"), new Column("I", "A") };
            Table.Needed = 4; Table.MaxRows = 12;
            Message = "Raise the supply voltage and watch the meters.";
            Connect(); Ask();
        }

        /// <summary>Moves the resistors and leads into the chosen network. Current enters each resistor at A, on its left.</summary>
        void Connect()
        {
            int n = network.Index;
            var at = n == 0 ? new[] { new V3(-0.2, 0, -0.9), new V3(1.15, 0, -0.9), new V3(2.5, 0, -0.9) }
                : n == 1 ? new[] { new V3(1.4, 0, 0.1), new V3(1.4, 0, -0.75), new V3(1.4, 0, -1.6) }
                : new[] { new V3(-0.1, 0, -0.75), new V3(1.65, 0, -0.2), new V3(1.65, 0, -1.3) };
            for (int i = 0; i < 3; i++) { resistors[i].At = at[i]; names[i].At = at[i] + (n == 0 || n == 2 && i == 0 ? new V3(0, 0.62, 0) : new V3(1.12, 0.3, 0)); }
            V3 A(int i) => resistors[i].Anchor("A"); V3 B(int i) => resistors[i].Anchor("B");
            for (int i = 0; i < 4; i++) links[i].Shape.Visible = n != 0 || i < 2;
            var R = resistors; const double front = -2.45;
            List<V3> In(int i) => Through(R[i], "A", "B");
            if (n == 0) { Lay(links[0], B(0), A(1)); Lay(links[1], B(1), A(2)); }
            else if (n == 1) { Lay(links[0], A(0), A(1)); Lay(links[1], A(1), A(2)); Lay(links[2], B(0), B(1)); Lay(links[3], B(1), B(2)); }
            else { Lay(links[0], B(0), A(1)); Lay(links[1], A(1), A(2)); Lay(links[2], B(1), B(2)); links[3].Shape.Visible = false; }

            int last = 2;
            Lay(toAmmeter, Front(psu, "Plus"), Pin(ammeter, "Plus"), new V3(-4.4, 0, -0.3), new V3(-4.4, 0, 1.9), new V3(-2.0, 0, 1.9));
            Lay(into, Pin(ammeter, "Minus"), A(0));
            Lay(back, B(last), Front(psu, "Minus"), new V3(B(last).X + 0.35, 0, front), new V3(-3.0, 0, front));
            var start = toAmmeter.Path.Concat(ThroughMeter(ammeter.Prop)).Concat(into.Path);
            if (n == 0) { flows[0].Set(start, In(0), links[0].Path, In(1), links[1].Path, In(2), back.Path); }
            else if (n == 1)
            {
                // Resistor currents, then the shared links, which carry what the resistors beyond them take.
                flows[0].Set(start); flows[1].Set(In(0)); flows[2].Set(In(1)); flows[3].Set(In(2)); flows[4].Set(links[0].Path); flows[5].Set(links[1].Path); flows[6].Set(links[2].Path); flows[7].Set(links[3].Path); flows[8].Set(back.Path);
            }
            else { flows[0].Set(start, In(0), links[0].Path); flows[1].Set(In(1), links[2].Path); flows[2].Set(links[1].Path, In(2)); flows[3].Set(back.Path); }
            Probe();
        }

        void Probe()
        {
            int p = place.Index, from = p == 0 ? 0 : p - 1, to = p == 0 ? 2 : p - 1;
            Drape(probeA, Pin(voltmeter, "Plus"), resistors[from].Anchor("A")); Drape(probeB, Pin(voltmeter, "Minus"), resistors[to].Anchor("B"));
            Solve(); ReadNow();
        }

        static double Parallel(double a, double b) => a * b / (a + b);
        static double Equivalent(int n, double[] r) => n == 0 ? r.Sum() : n == 1 ? 1 / r.Sum(x => 1 / x) : r[0] + Parallel(r[1], r[2]);

        void Solve()
        {
            double v = supply.Value; int n = network.Index;
            current = v / (Equivalent(n, real) + 0.05);
            if (current > Trip) { supply.Value = 0; current = 0; v = 0; Message = "The current was above 4 A, so the supply switched itself off. Use a lower voltage."; }
            if (n == 0) for (int i = 0; i < 3; i++) amps[i] = current;
            else if (n == 1) for (int i = 0; i < 3; i++) amps[i] = current * Equivalent(1, real) / real[i];
            else { amps[0] = current; amps[1] = current * real[2] / (real[1] + real[2]); amps[2] = current - amps[1]; }
            for (int i = 0; i < 3; i++) volts[i] = amps[i] * real[i];
            screen.Text = v == 0 ? "OFF" : Fix(v, 1) + " V";
        }
        double Across => place.Index == 0 ? current * Equivalent(network.Index, real) : volts[place.Index - 1];

        protected override void Tick(double dt)
        {
            ReadMeters(dt);
            psu["Knob"].Turn = new V3(0, 0, 135 - 22.5 * supply.Value);
            Scene.Dots.Clear();
            const double k = 1.4;
            if (network.Index == 0) Move(flows[0], current * k, dt);
            else if (network.Index == 2) { Move(flows[0], current * k, dt); Move(flows[1], amps[1] * k, dt); Move(flows[2], amps[2] * k, dt); Move(flows[3], current * k, dt); }
            else
            {
                double[] i = { current, amps[0], amps[1], amps[2], amps[1] + amps[2], amps[2], amps[0], amps[0] + amps[1], current };
                for (int f = 0; f < 9; f++) Move(flows[f], i[f] * k, dt);
            }
        }

        protected override Cell[] Measure()
        {
            if (supply.Value == 0) { Message = "Raise the supply voltage first."; return null; }
            string n = network.Picked, p = place.Picked;
            Message = p == "Whole network" && network.Index != 2 ? "Recorded. Now try another network." : p == "Whole network" ? "Recorded. Now move the voltmeter to one resistor." : "Recorded. What do the readings across the parts add up to?";
            return new Cell[] { n, p, voltmeter.Shown, ammeter.Shown };
        }

        /// <summary>The learner's last reading of the whole series–parallel network, or what a careful learner would get at 6 V.</summary>
        (double v, double i) Whole
        {
            get
            {
                var row = Table.Rows.LastOrDefault(r => r[0].Text == Networks[2] && r[1].Text == Places[0]);
                if (row != null) return (row[2].Number, row[3].Number);
                double i = Math.Round(6 / Equivalent(2, real), 2); return (Math.Round(i * Equivalent(2, real), 2), i);
            }
        }
        bool HasWhole => Table.Rows.Any(r => r[0].Text == Networks[2] && r[1].Text == Places[0]);

        void Ask()
        {
            double a = marked[0], b = marked[1], c = marked[2], p = Parallel(b, c), total = a + p;
            string values = $"R₁ = {Num(a)} Ω, R₂ = {Num(b)} Ω and R₃ = {Num(c)} Ω";
            Questions.Add(new Question
            {
                Concept = "Connecting meters", Marks = 1, Ask = "How must an ammeter and a voltmeter be connected to measure the current in a resistor and the potential difference across it?",
                Options = new[] { "Both in series with the resistor", "Ammeter in series, voltmeter in parallel", "Ammeter in parallel, voltmeter in series" }, Right = 1,
                Why = "The current must pass through the ammeter. The voltmeter compares the two ends of the resistor.",
                Slips = { new Slip { Option = 2, Code = "meters-swapped", Help = "An ammeter in parallel would short-circuit the resistor." } }
            });
            Questions.Add(new Question
            {
                Concept = "Equivalent resistance", Marks = 4, Unit = "Ω", Within = 0.01, WithinAmount = 0.05, Ask = $"In the series–parallel network R₂ and R₃ are in parallel, and R₁ is in series with them. {values}. Calculate the equivalent resistance.", Answer = () => total,
                Slips =
                {
                    new Slip { Code = "all-series", Value = () => a + b + c, Help = "R₂ and R₃ are in parallel, so don't just add them." },
                    new Slip { Code = "all-parallel", Value = () => Equivalent(1, marked), Help = "R₁ carries the whole current. It is in series with the other two." },
                    new Slip { Code = "forgot-to-invert", Value = () => a + 1 / p, Help = "You found 1/R<sub>p</sub>. Turn it over to get R<sub>p</sub>." },
                    new Slip { Code = "parallel-part-only", Value = () => p, Help = "That is the parallel part. Now add R₁." }
                },
                Working = () => new[] { "1/R<sub>p</sub> = 1/R₂ + 1/R₃", $"= 1/{Num(b)} + 1/{Num(c)}, so R<sub>p</sub> = {Num(p)} Ω", $"R = R₁ + R<sub>p</sub> = {Num(a)} + {Num(p)} = {Num(total)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "Measured resistance", Marks = 2, Unit = "Ω", Within = 0.02, Ask = "Use your last readings with the voltmeter across the whole series–parallel network. Calculate the measured equivalent resistance.", Answer = () => Whole.v / Whole.i,
                Slips = { new Slip { Code = "upside-down", Value = () => Whole.i / Whole.v, Help = "Resistance is potential difference divided by current." } },
                Working = () => new[] { HasWhole ? "R = V ÷ I" : "You did not record this. A careful learner would get:", $"= {Num(Whole.v)} ÷ {Num(Whole.i)} = {Num(Whole.v / Whole.i)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "Current in a parallel branch", Marks = 3, Unit = "A", Within = 0.03, Ask = "In those readings the ammeter showed the total current. Use it to calculate the current in R₂ alone.", Answer = () => Whole.i * c / (b + c),
                Slips =
                {
                    new Slip { Code = "same-current", Value = () => Whole.i, Help = "The total current splits between R₂ and R₃." },
                    new Slip { Code = "ratio-swapped", Value = () => Whole.i * b / (b + c), Help = "That is the current in R₃. The smaller resistor takes the larger current." }
                },
                Working = () => new[] { $"V<sub>p</sub> = IR<sub>p</sub> = ({Num(Whole.i)})({Num(p)}) = {Num(Whole.i * p)} V", "The potential difference is the same across R₂ and R₃.", $"I₂ = V<sub>p</sub> ÷ R₂ = {Num(Whole.i * p)} ÷ {Num(b)} = {Num(Whole.i * p / b)} A" }
            });
            Questions.Add(new Question
            {
                Concept = "Comparing networks", Marks = 2, Ask = "The supply voltage stays the same. Which network takes the largest current, and why?",
                Options = new[] { "Series, because the current goes through every resistor", "Parallel, because the equivalent resistance is the smallest", "They all take the same current, because the resistors are the same" }, Right = 1,
                Why = "Each extra branch gives the current another path. The equivalent resistance of a parallel network is smaller than its smallest resistor.",
                Slips = { new Slip { Option = 0, Code = "series-largest", Help = "Compare your ammeter readings for the three networks." }, new Slip { Option = 2, Code = "current-from-supply", Help = "The current also depends on the equivalent resistance." } }
            });
            Questions.Add(new Question
            {
                Concept = "Sources of error", Marks = 2, Ask = "The measured and calculated resistances differ slightly. Which is the best reason?",
                Options = new[] { "Current is used up in the resistors", "The resistors are not exactly their marked values", "Ohm's law does not work for networks" }, Right = 1,
                Why = "Resistors are made to a tolerance, such as 5%. Meters and leads also add small errors.",
                Slips = { new Slip { Option = 0, Code = "current-used-up", Help = "Charge is conserved. The same current returns to the supply." }, new Slip { Option = 2, Code = "ohm-fails", Help = "If this were true, the values would not be close at all." } }
            });
        }
    }
}
