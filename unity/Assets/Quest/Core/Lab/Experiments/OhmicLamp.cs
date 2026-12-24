using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Ohm's law: a resistor at constant temperature against a filament lamp.</summary>
    public class OhmicLamp : ElectricityBase
    {
        double resistance, current, heat;       // heat is the lamp's steady potential difference, which follows the supply a little late
        LabChoice part; LabSlider supply;
        Prop psu, resistor; Bulb lamp; Sign screen; Dial ammeter, voltmeter;
        Lead into, back, probeA, probeB, plus; readonly Flow loop = new Flow();

        public override string Id => "ohms-law-lamp";
        public override string Title => "Ohmic resistor or filament lamp?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out whether the current is directly proportional to the potential difference, for a resistor and for a filament lamp.";
        public override string[] Method => new[] { "Connect the resistor.", "Raise the supply voltage in steps. Record at least four readings, from small to large.", "Connect the lamp and do the same.", "Compare the shapes of the two graphs." };
        public override (string, string)[] Variables => new[] { ("Independent", "Potential difference across the component"), ("Dependent", "Current through the component"), ("Controlled", "The component used. The resistor's temperature must also stay the same.") };
        public override string[] Safety => new[] { "The lamp gets hot. Don't touch it.", "Don't go above the voltage marked on the lamp." };
        public override string Model => "The resistor stays at one temperature. The lamp's resistance follows a simple curve like that of a real 6 V lamp. " + DotsShow;
        public override string[] DataSheet => new[] { "R = V / I", "Ohm's law: I ∝ V at constant temperature" };

        const string Resistor = "Resistor", Lamp = "Filament lamp";
        bool IsLamp => part.Index == 1;
        static double LampResistance(double v) => 2 + 10 * Math.Pow(Math.Max(0, v) / 6, 0.6);

        protected override void Build()
        {
            resistance = 8 + 0.5 * Random.Next(0, 9);
            Scene.Look(-0.55, 0.5, 0.1, 10.6, 4, 28);
            psu = Scene.Add("PowerSupply", -2.6, 0, 0.5); psu.Tap = "supply"; screen = Scene.Display(psu, "Display", 0.24, "7CFC9A");
            ammeter = Meter("A", -0.5, 1.4, () => current, 0.003, 3);
            voltmeter = Meter("V", 1.6, 1.4, () => supply.Value - current * 0.05, 0.012);
            resistor = Scene.Add("Resistor"); lamp = AddLamp(0, 0); resistor.Tap = lamp.Prop.Tap = "part";
            Lead New(string colour) => new Lead { Shape = Scene.Shape(colour) };
            plus = Wire(Front(psu, "Plus"), Pin(ammeter, "Plus"), Red, new V3(-3.9, 0, -0.4), new V3(-3.9, 0, 1.8), new V3(-1.4, 0, 1.8));
            into = New(Red); back = New(Black); probeA = New(Blue); probeB = New(Blue);
            part = Choice("part", "Component in the circuit", new[] { Resistor, Lamp }, () => { supply.Value = 0; heat = 0; Connect(); Message = $"The {part.Picked.ToLowerInvariant()} is connected. Raise the supply voltage."; });
            supply = Slider("supply", "Supply voltage", 0, 6, 0.5, 0, "V", () => { Solve(); ReadNow(); });
            Read("Ammeter", () => Fix(ammeter.Shown, 3) + " A");
            Read("Voltmeter", () => Fix(voltmeter.Shown, 2) + " V");
            Table.Columns = new[] { new Column("Component"), new Column("V", "V"), new Column("I", "A", 3) };
            Table.Needed = 8; Table.MaxRows = 16;
            Message = "Raise the supply voltage, then record the readings.";
            Connect(); Ask();
        }

        void Connect()
        {
            var used = IsLamp ? lamp.Prop : resistor; var spare = IsLamp ? resistor : lamp.Prop;
            used.At = new V3(1.3, 0, -0.8); spare.At = new V3(-0.6, 0, -1.0);
            Lay(into, Pin(ammeter, "Minus"), used.Anchor("A")); Lay(back, used.Anchor("B"), Front(psu, "Minus"), new V3(2.1, 0, -1.9), new V3(-2.6, 0, -1.9));
            Drape(probeA, Pin(voltmeter, "Plus"), used.Anchor("A")); Drape(probeB, Pin(voltmeter, "Minus"), used.Anchor("B"));
            loop.Set(plus.Path, ThroughMeter(ammeter.Prop), into.Path, IsLamp ? ThroughLamp(lamp.Prop) : Through(resistor, "A", "B"), back.Path);
            Solve(); ReadNow();
        }

        void Solve()
        {
            double v = supply.Value;
            current = v / ((IsLamp ? LampResistance(heat) : resistance) + 0.05);
            screen.Text = v == 0 ? "OFF" : Fix(v, 1) + " V";
        }

        protected override void Tick(double dt)
        {
            heat = Ease(heat, supply.Value, 9, dt); Solve(); ReadMeters(dt);
            psu["Knob"].Turn = new V3(0, 0, 135 - 45 * supply.Value);
            Shine(lamp, IsLamp ? Math.Pow(heat / 6, 2.4) : 0);
            Scene.Dots.Clear(); Move(loop, current * 3, dt);
        }

        protected override Cell[] Measure()
        {
            if (supply.Value == 0) { Message = "Raise the supply voltage first."; return null; }
            if (Table.Rows.Any(q => q[0].Text == part.Picked && Math.Abs(q[1].Number - voltmeter.Shown) < 0.2)) { Message = "You already have this point. Change the voltage."; return null; }
            int n = Table.Rows.Count(q => q[0].Text == part.Picked) + 1;
            Message = n < 4 ? $"Recorded. {4 - n} more for the {part.Picked.ToLowerInvariant()}." : Points(IsLamp ? Resistor : Lamp).Count < 4 ? "Good. Now connect the other component." : "You have enough readings for both graphs.";
            return new Cell[] { part.Picked, voltmeter.Shown, ammeter.Shown };
        }

        List<(double x, double y)> Points(string name) => Table.Rows.Where(q => q[0].Text == name).Select(q => (q[1].Number, q[2].Number)).OrderBy(q => q.Item1).ToList();
        List<(double x, double y)> Filament => Points(Lamp).Count > 0 ? Points(Lamp) : new List<(double, double)> { (1, 1 / LampResistance(1)), (6, 6 / LampResistance(6)) };
        double Slope => Points(Resistor).Count > 1 ? Quest.Lab.Graph.BestFit(Points(Resistor)).gradient : 1 / resistance;

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            var g = new Graph { Title = "Current against potential difference", X = "Potential difference (V)", Y = "Current (A)", MinX = 0, MinY = 0 };
            g.Series.Add(new Series { Name = Resistor, Colour = "2563EB", Points = Points(Resistor), Fit = true });
            g.Series.Add(new Series { Name = Lamp, Colour = "EA580C", Points = Points(Lamp) });
            g.Series.Add(new Series { Colour = "EA580C", Points = Points(Lamp), Line = true });
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Ohmic conductors", Marks = 2, Ask = "Which component is ohmic, and how does the graph show it?",
                Options = new[] { "The resistor, because its graph is a straight line through the origin", "The lamp, because its graph is a curve", "Both, because the current increases for both" }, Right = 0,
                Why = "For an ohmic conductor the current is directly proportional to the potential difference, so V ÷ I stays the same.",
                Slips = { new Slip { Option = 1, Code = "curve-is-ohmic", Help = "Directly proportional means a straight line through the origin." }, new Slip { Option = 2, Code = "increase-is-proportional", Help = "Increasing is not enough. Does the current double when the potential difference doubles?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Resistance from a graph", Marks = 3, Unit = "Ω", Within = 0.04, Ask = "Use the gradient of the resistor's graph to calculate its resistance.", Answer = () => 1 / Slope,
                Slips = { new Slip { Code = "gradient-is-r", Value = () => Slope, Help = "On this graph the gradient is I ÷ V. How is that related to R?" } },
                Working = () => new[] { "gradient = ΔI ÷ ΔV = 1/R", $"= {Num(Slope, 4)}", $"R = 1 ÷ {Num(Slope, 4)} = {Num(1 / Slope)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "Resistance of the lamp", Marks = 2, Unit = "Ω", Within = 0.03, Ask = "Calculate the resistance of the lamp at the highest potential difference in your table.", Answer = () => Filament.Last().x / Filament.Last().y,
                Slips = { new Slip { Code = "wrong-row", Value = () => Filament[0].x / Filament[0].y, Help = "That is for the lowest potential difference." }, new Slip { Code = "upside-down", Value = () => Filament.Last().y / Filament.Last().x, Help = "Resistance is V ÷ I." } },
                Working = () => new[] { "R = V ÷ I", $"= {Num(Filament.Last().x)} ÷ {Num(Filament.Last().y, 3)} = {Num(Filament.Last().x / Filament.Last().y)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "Temperature and resistance", Marks = 2, Ask = "Why does the lamp's resistance change?",
                Options = new[] { "The filament gets hotter, so its resistance increases", "The filament gets hotter, so its resistance decreases", "Some of the current is changed into light" }, Right = 0,
                Why = "In a hot metal the particles vibrate more, so they get in the way of the moving charge more often.",
                Slips = { new Slip { Option = 1, Code = "hot-means-less", Help = "Calculate V ÷ I for a small and for a large potential difference." }, new Slip { Option = 2, Code = "current-used-up", Help = "Charge is conserved. The same current leaves the lamp." } }
            });
            Questions.Add(new Question
            {
                Concept = "Ohm's law", Marks = 1, Ask = "Which quantity must stay constant when we use Ohm's law?",
                Options = new[] { "The current", "The potential difference", "The temperature of the conductor" }, Right = 2,
                Why = "Ohm's law: the potential difference across a conductor is directly proportional to the current in it, at constant temperature."
            });
        }
    }
}
