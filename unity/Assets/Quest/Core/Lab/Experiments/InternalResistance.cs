using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The formal experiment: V = emf − Ir for a battery, with a rheostat to change the current.</summary>
    public class InternalResistance : ElectricityBase
    {
        const double RheostatMax = 20, Leads = 0.15;    // Ω, the leads and ammeter together
        double emf, r;              // the battery's values when it is rested
        double tired;               // 0 when rested. It grows while a current flows, and falls again when the switch is open.
        double current, volts, closedFor;
        bool closed;

        Prop sw, rheostat, battery; LabSlider slider; Dial ammeter, voltmeter;
        Lead plus, toRheostat, toSwitch, minus; readonly Flow loop = new Flow();

        public override string Id => "internal-resistance";
        public override string Title => "Find the emf and internal resistance of a battery";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the emf and the internal resistance of a battery from a graph of potential difference against current.";
        public override string[] Method => new[]
        {
            "Move the rheostat slider to choose a resistance.",
            "Close the switch. Record the ammeter and voltmeter readings quickly.",
            "Open the switch at once, so that the battery stays cool.",
            "Repeat for at least five different currents, from small to large.",
            "Use the line of best fit on the graph to answer the questions."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Current, changed with the rheostat"), ("Dependent", "Potential difference across the battery"),
            ("Controlled", "The same battery, kept at the same temperature")
        };
        public override string[] Safety => new[] { "With the rheostat near zero the current is large. The leads, rheostat and battery can burn you.", "Open the switch between readings." };
        public override string Model => "A real battery tires and recovers in a more complicated way. " + DotsShow;
        public override string[] DataSheet => new[] { "emf = I(R + r)", "emf = V + Ir", "R = V / I" };

        double Outside => RheostatMax * slider.Value / 100 + Leads;
        double Emf => emf - 0.35 * tired;
        double Inner => r * (1 + 0.3 * tired);

        protected override void Build()
        {
            emf = 5.8 + 0.05 * Random.Next(0, 9); r = 0.8 + 0.1 * Random.Next(0, 8);
            Scene.Look(-0.45, 0.6, 0.1, 11.6, 5, 27);
            battery = Scene.Add("Battery6V", -2.2, 0, -0.9);
            sw = Scene.Add("Switch", -0.35, 0, -0.9); sw.Tap = "switch";
            rheostat = Scene.Add("Rheostat", 1.9, 0, -0.9); rheostat.Tap = "slider";
            voltmeter = Meter("V", -3.5, 0.9, () => volts, 0.012);
            ammeter = Meter("A", 1.5, 1.3, () => current, 0.006);

            plus = Wire(battery.Anchor("Plus"), Pin(ammeter, "Plus"), Red, new V3(-2.45, 0, 0.6), new V3(-1.2, 0, 1.5));
            toRheostat = Wire(Pin(ammeter, "Minus"), rheostat.Anchor("B"), Blue, new V3(2.9, 0, 0.9));
            toSwitch = Wire(rheostat.Anchor("A"), sw.Anchor("B"), Black);
            minus = Wire(sw.Anchor("A"), battery.Anchor("Minus"), Black);
            Drape(Pin(voltmeter, "Plus"), battery.Anchor("Plus"), Red);
            Drape(Pin(voltmeter, "Minus"), battery.Anchor("Minus"), Black);

            slider = Slider("slider", "Rheostat slider", 0, 100, 5, 100, "", Path);
            slider.Format = v => v == 0 ? "Least resistance" : v == 100 ? "Most resistance" : Num(v) + "%";
            var b = Button("switch", "Switch", () =>
            {
                closed = !closed; Settle(); ReadNow();
                Message = closed ? "Current flows. Record the readings, then open the switch." : "Switch open. Move the slider for the next reading.";
            }, true);
            b.Text = () => closed ? "Open the switch" : "Close the switch";
            Read("Ammeter", () => Fix(ammeter.Shown, 2) + " A");
            Read("Voltmeter", () => Fix(voltmeter.Shown, 2) + " V");
            Read("Battery", () => Num(22 + 14 * tired, 0) + " °C");
            Table.Columns = new[] { new Column("Current", "A"), new Column("Potential difference", "V") };
            Table.Needed = 5; Table.MaxRows = 10;
            Message = "Close the switch to start. Watch both meters.";
            Path(); Settle(); Ask();
        }

        void Path()
        {
            double x = -0.75 + 1.5 * slider.Value / 100;
            rheostat["Slider"].Move = new V3(x, 0, 0);
            // From the rail to the slider, down to the coil, and along the part of the coil in use.
            loop.Set(plus.Path, ThroughMeter(ammeter.Prop), toRheostat.Path, Through(rheostat, "B", "A", new V3(1, 0.65, 0), new V3(x, 0.65, 0), new V3(x, 0.5, 0), new V3(-0.95, 0.5, 0)),
                toSwitch.Path, Through(sw, "B", "A", new V3(0.26, 0.25, 0), new V3(-0.24, 0.25, 0)), minus.Path, new[] { battery.Place(new V3(0.27, 0.8, 0)), battery.Place(new V3(-0.27, 0.8, 0)) });
        }

        void Settle()
        {
            current = closed ? Emf / (Outside + Inner) : 0;
            volts = Emf - current * Inner;
        }

        protected override void Tick(double dt)
        {
            closedFor = closed ? closedFor + dt : 0;
            // Heating goes with the square of the current. An open switch lets the battery rest.
            tired = Math.Min(2.5, tired + (0.0075 * current * current - (closed ? 0 : 0.09) * tired) * dt);
            Settle(); ReadMeters(dt);
            sw["Lever"].Turn = new V3(0, 0, Ease(sw["Lever"].Turn.Z, closed ? 0 : 45, 14, dt == 0 ? 1 : dt));
            Scene.Dots.Clear(); Move(loop, current * 1.5, dt);
            if (closed && tired > 0.35) Message = "The battery is getting warm and running down, so the readings are drifting. Open the switch and let it rest.";
            else if (closed && closedFor > 12) Message = "The switch has been closed for a long time. Open it between readings.";
        }

        protected override Cell[] Measure()
        {
            if (!closed) { Message = "Close the switch first, so that there is a current."; return null; }
            double i = ammeter.Shown, v = voltmeter.Shown;
            if (Table.Rows.Any(q => Math.Abs(q[0].Number - i) < 0.03)) { Message = "You already have a point at almost this current. Move the slider."; return null; }
            Message = tired > 0.35 ? "Recorded, but the battery is warm. This point may not fit the line." : "Recorded. Open the switch while you move the slider.";
            return new Cell[] { i, v };
        }

        List<(double x, double y)> Points => Table.Rows.Select(q => (q[0].Number, q[1].Number)).ToList();
        // Before there are two points, use the battery's true values so that the questions can still be answered.
        (double m, double c) Line { get { var p = Points; return p.Count < 2 ? (-r, emf) : Quest.Lab.Graph.BestFit(p); } }

        public override Graph Graph() => Table.Rows.Count == 0 ? null : new Graph { Title = "Potential difference against current", X = "Current (A)", Y = "Potential difference (V)", MinX = 0, MinY = 0, Series = { new Series { Points = Points, Fit = true } } };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Terminal potential difference", Marks = 1, Ask = "The switch is closed. What does the voltmeter measure?",
                Options = new[] { "The potential difference across the battery's terminals", "The emf of the battery", "The potential difference across the internal resistance only" }, Right = 0,
                Why = "The voltmeter is across the terminals. With a current, some energy is used inside the battery, so the reading is less than the emf.",
                Slips = { new Slip { Option = 1, Code = "terminal-is-emf", Help = "That is only true when there is no current." }, new Slip { Option = 2, Code = "terminal-is-lost", Help = "The voltmeter can't reach inside the battery." } }
            });
            Questions.Add(new Question
            {
                Concept = "Reading the graph", Marks = 2, Ask = "What does the size of the gradient of your graph represent?",
                Options = new[] { "The resistance of the rheostat", "The emf of the battery", "The internal resistance of the battery", "The power of the battery" }, Right = 2,
                Why = "V = −rI + emf has the form y = mx + c. The gradient is −r and the y-intercept is the emf.",
                Slips = { new Slip { Option = 0, Code = "gradient-external", Help = "You changed the rheostat, but the gradient stayed the same for every point." }, new Slip { Option = 1, Code = "gradient-emf", Help = "Compare V = emf − Ir with y = mx + c." } }
            });
            Questions.Add(new Question
            {
                Concept = "emf from the graph", Marks = 2, Unit = "V", Within = 0.02, Ask = "Use your graph to find the emf of the battery.", Answer = () => Line.c,
                Slips = { new Slip { Code = "largest-reading", Value = () => Table.Rows.Count == 0 ? 0 : Points.Max(p => p.y), Help = "The largest reading still has a current. Extend the line to where the current is zero." } },
                Working = () => new[] { "Extend the line to I = 0.", $"emf = y-intercept = {Num(Line.c)} V" }
            });
            Questions.Add(new Question
            {
                Concept = "Internal resistance", Marks = 4, Unit = "Ω", Within = 0.08, Ask = "Use your graph to calculate the internal resistance of the battery.", Answer = () => -Line.m,
                Slips =
                {
                    new Slip { Code = "negative-resistance", Value = () => Line.m, Help = "The gradient is negative, but a resistance is positive. Use gradient = −r." },
                    new Slip { Code = "gradient-upside-down", Value = () => -1 / Line.m, Help = "Gradient is Δy ÷ Δx, so it is ΔV ÷ ΔI." },
                    new Slip { Code = "ratio-not-gradient", Value = () => Table.Rows.Count == 0 ? 99 : Points[0].y / Points[0].x, Help = "V ÷ I gives the resistance outside the battery. You need the gradient." }
                },
                Working = () =>
                {
                    double a = 0.2, b = Math.Max(1, Points.Select(p => p.x).DefaultIfEmpty(1).Max()), ya = Line.c + Line.m * a, yb = Line.c + Line.m * b;
                    return new[] { "gradient = ΔV ÷ ΔI, from two points on the line", $"= ({Num(yb)} − {Num(ya)}) ÷ ({Num(b)} − {Num(a)})", $"= {Num(Line.m)}", $"r = {Num(-Line.m)} Ω" };
                }
            });
            Questions.Add(new Question
            {
                Concept = "emf = I(R + r)", Marks = 3, Unit = "A", Within = 0.05, Ask = "A resistor of 4 Ω is connected to this battery. Use your emf and internal resistance to calculate the current.", Answer = () => Line.c / (4 - Line.m),
                Slips = { new Slip { Code = "ignored-internal", Value = () => Line.c / 4, Help = "The current also flows through the internal resistance." } },
                Working = () => new[] { "emf = I(R + r)", $"{Num(Line.c)} = I(4 + {Num(-Line.m)})", $"I = {Num(Line.c / (4 - Line.m))} A" }
            });
            Questions.Add(new Question
            {
                Concept = "Controlled variables", Marks = 2, Ask = "Why must the switch be opened between readings?",
                Options = new[] { "So that the battery stays cool and its emf and internal resistance do not change", "So that the voltmeter can go back to zero", "So that the rheostat gets more resistance" }, Right = 0,
                Why = "A battery that supplies current for a long time warms up and runs down. Then the points no longer belong to one straight line.",
                Slips = { new Slip { Option = 1, Code = "meter-reset", Help = "Look at the voltmeter when the switch is open. Is it zero?" }, new Slip { Option = 2, Code = "switch-changes-r", Help = "Only the slider changes the rheostat." } }
            });
        }
    }
}
