using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What rms means: a lamp on AC is matched with the DC voltage that makes it equally bright.</summary>
    public class AcRms : ElectricityBase
    {
        const double PerDivision = 5, Division = 0.12, Rated = 12;
        double[] peaks; double clock, bright, shownPeak, acLight = -1, settled;
        LabChoice source; LabSlider ac, dc;
        Prop pack, scope; Bulb lamp; Sign screen; Shape trace; Dial light; double drawn = double.NaN;
        Lead first, second; readonly Flow loop = new Flow(), home = new Flow();

        public override string Id => "ac-rms";
        public override string Title => "Which DC voltage does the same work as AC?";
        public override string Topic => "Electrodynamics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare the maximum value of an AC voltage with the DC voltage that makes a lamp equally bright.";
        public override string[] Method => new[]
        {
            "Run the lamp on AC. Read the maximum voltage on the oscilloscope and the light on the light meter.",
            "Run the same lamp on DC. Change the DC voltage until the light meter shows the same light.",
            "Record the result.",
            "Repeat for at least four different AC settings."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Maximum AC voltage"), ("Dependent", "DC voltage that gives the same light"), ("Controlled", "The same lamp and the same distance to the light meter") };
        public override string[] Safety => new[] { "Use a low-voltage supply. Never do this with mains electricity, because it can kill.", "The lamp gets hot." };
        public override string Model => "The lamp has the same resistance on AC and on DC at the same brightness. The dots move to and fro much more slowly than the real 50 times each second.";
        public override string[] DataSheet => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", "I<sub>rms</sub> = I<sub>max</sub> / √2", "P<sub>ave</sub> = V<sub>rms</sub> I<sub>rms</sub>", "P<sub>ave</sub> = ½ V<sub>max</sub> I<sub>max</sub>" };

        bool IsAc => source.Index == 0;
        double Peak => peaks[(int)ac.Value - 1];
        /// <summary>The steady voltage that gives the lamp the same average power as the supply does now.</summary>
        double Heating => IsAc ? Peak / Math.Sqrt(2) : dc.Value;

        protected override void Build()
        {
            peaks = Enumerable.Range(0, 6).Select(i => Math.Round(6 + 2 * i + Wobble(0.6), 1)).ToArray();
            Scene.Look(-0.2, 0.55, 0, 11, 4, 24);
            pack = Scene.Add("PowerPack", -2.6, 0, 1.0); pack.Tap = "source"; screen = Scene.Display(pack, "Display", 0.24, "7CFC9A");
            scope = Scene.Add("Oscilloscope", 2.35, 0, 1.0);
            lamp = AddLamp(-0.95, -1.1);
            var meter = Scene.Add("LightMeter", 0.62, 0, -1.1);
            light = Digital(meter, "lux", () => 900 * Math.Pow(Heating / Rated, 3.4), 1, 0, 0.21);
            trace = Scene.Shape("4ADE80", 1, true); trace.Parent = scope; trace.At = scope.Model.Anchors["Screen"];
            first = new Lead { Shape = Scene.Shape(Red) }; second = new Lead { Shape = Scene.Shape(Black) };
            Wire(Front(scope, "Plus"), lamp.Prop.Anchor("A"), Blue, new V3(2.5, 0, -0.05), new V3(-1.1, 0, -0.05));
            Wire(Front(scope, "Minus"), lamp.Prop.Anchor("B"), Blue, new V3(2.8, 0, -0.3), new V3(0, 0, -0.3));

            source = Choice("source", "Lamp runs on", new[] { "AC", "DC" }, () => { settled = 0; Connect(); Message = IsAc ? "Choose an AC setting. Read the peak and the light." : "Change the DC voltage until the light is the same as on AC."; });
            ac = Slider("ac", "AC setting", 1, 6, 1, 3, "", () => { acLight = -1; settled = 0; ReadNow(); });
            dc = Slider("dc", "DC voltage", 0, 12, 0.1, 3, "V", ReadNow);
            ac.Visible = () => IsAc; dc.Visible = () => !IsAc;
            Read("Peak on the screen", () => Fix(ScreenPeak, 1) + " V");
            Read("Light now", () => Num(light.Shown, 0) + " lux");
            Read("Light on AC", () => acLight < 0 ? "–" : Num(acLight, 0) + " lux");
            Table.Columns = new[] { new Column("Maximum AC voltage", "V", 1), new Column("DC voltage", "V", 1), new Column("Light on AC", "lux", 0), new Column("Light on DC", "lux", 0) };
            Table.Needed = 4; Table.MaxRows = 8;
            Message = "The lamp is on AC. Read the peak on the oscilloscope: each square is 5 V.";
            Connect(); Ask();
        }

        double ScreenPeak => IsAc ? Peak : dc.Value;

        void Connect()
        {
            Lay(first, Front(pack, IsAc ? "Ac1" : "Plus"), lamp.Prop.Anchor("A"));
            Lay(second, Front(pack, IsAc ? "Ac2" : "Minus"), lamp.Prop.Anchor("B"), new V3(IsAc ? -2.8 : -1.9, 0, -1.4), new V3(-1.7, 0, -1.9), new V3(-0.5, 0, -1.9));
            loop.Set(first.Path, ThroughLamp(lamp.Prop)); home.Set(Back(second.Path)); ReadNow();
        }

        protected override void Tick(double dt)
        {
            clock += dt; settled += dt; light.Noise = 1 + 0.008 * light.Value(); ReadMeters(dt);
            // The light meter's AC reading is kept, so that the learner can compare.
            if (IsAc && settled > 0.7 && acLight < 0) acLight = light.Shown;
            screen.Text = IsAc ? "AC " + Num(ac.Value) : Fix(dc.Value, 1) + " V"; pack["Knob"].Turn = new V3(0, 0, IsAc ? 150 - 50 * (ac.Value - 1) : 150 - 25 * dc.Value);
            bright = Ease(bright, Math.Pow(Heating / Rated, 1.8), 10, dt); Shine(lamp, bright);
            shownPeak = Ease(shownPeak, ScreenPeak, 14, dt == 0 ? 1 : dt);
            double key = Math.Round(shownPeak, 2) * (IsAc ? 1 : -1) + (IsAc ? 0 : -0.001);
            if (key != drawn)
            {
                drawn = key; int n = IsAc ? 80 : 1; double high = shownPeak / PerDivision * Division;
                trace.Tube(Enumerable.Range(0, n + 1).Select(i => new V3(-0.59 + 1.18 * i / n, IsAc ? high * Math.Sin(4 * Math.PI * i / n) : high, -0.004)).ToList(), 0.011, 5);
            }
            Scene.Dots.Clear();
            double run = Heating / Rated * (IsAc ? 2.6 * Math.Cos(clock * 5) : 1.8);
            Move(loop, run, dt); Move(home, run, dt);
        }

        protected override Cell[] Measure()
        {
            if (IsAc) { Message = "First run the lamp on DC and match the light. Then record."; return null; }
            if (acLight < 0) { Message = "Run the lamp on AC first, and wait for the light meter."; return null; }
            double now = light.Shown;
            if (Table.Rows.Any(q => Math.Abs(q[0].Number - Peak) < 0.6)) { Message = "You already have this AC setting. Go back to AC and choose another one."; return null; }
            Message = Math.Abs(now - acLight) > 0.06 * acLight + 3 ? "Recorded, but the two light readings are not the same. Delete this row and match them better." : Table.Rows.Count < 3 ? "Good match. Go back to AC and choose another setting." : "Good match. You have enough rows for the questions.";
            return new Cell[] { Math.Round(Peak + Wobble(0.1), 1), dc.Value, acLight, now };
        }

        double Slope
        {
            get
            {
                // The line must pass through the origin, so use the mean of the ratios weighted by the size of the voltage.
                var p = Table.Rows; return p.Count == 0 ? 1 / Math.Sqrt(2) : p.Sum(q => q[0].Number * q[1].Number) / p.Sum(q => q[0].Number * q[0].Number);
            }
        }

        public override Graph Graph() => Table.Rows.Count == 0 ? null : new Graph { Title = "DC voltage for the same light", X = "Maximum AC voltage (V)", Y = "DC voltage (V)", MinX = 0, MinY = 0, Series = { new Series { Points = Table.Rows.Select(q => (q[0].Number, q[1].Number)).ToList(), Fit = true } } };

        void Ask()
        {
            double max = Random.Next(5, 15) * 4, root = Math.Sqrt(2); int volts = Random.Next(5, 13) * 4, amps = Random.Next(2, 6);
            Questions.Add(new Question
            {
                Concept = "Ratio from your results", Marks = 2, Within = 0.03, Ask = "Use your graph. Calculate DC voltage ÷ maximum AC voltage for equal light.", Answer = () => Slope,
                Slips = { new Slip { Code = "upside-down", Value = () => 1 / Slope, Help = "Divide the DC voltage by the maximum AC voltage. The answer is less than 1." } },
                Working = () => new[] { "gradient = ΔV<sub>DC</sub> ÷ ΔV<sub>max</sub>", $"= {Num(Slope, 3)}", $"The theory gives 1/√2 = {Num(1 / root, 3)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Meaning of rms", Marks = 2, Ask = "What does the rms value of an AC voltage tell us?",
                Options = new[] { "The largest value that the voltage reaches", "The average of the voltage over one cycle", "The DC voltage that gives the same average power in the same resistor" }, Right = 2,
                Why = "The rms value is the DC value that delivers energy at the same average rate.",
                Slips = { new Slip { Option = 0, Code = "rms-is-peak", Help = "That is the maximum value. Was your DC voltage as large as that?" }, new Slip { Option = 1, Code = "rms-is-mean", Help = "The voltage is positive for as long as it is negative. What is its average?" } }
            });
            Questions.Add(new Question
            {
                Concept = "rms from maximum", Marks = 2, Unit = "V", Within = 0.01, Ask = $"An AC supply has a maximum voltage of {Num(max)} V. Calculate its rms voltage.", Answer = () => max / root,
                Slips = { new Slip { Code = "halved", Value = () => max / 2, Help = "Divide by √2, not by 2." }, new Slip { Code = "multiplied-root2", Value = () => max * root, Help = "The rms value is smaller than the maximum." } },
                Working = () => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", $"= {Num(max)} / √2 = {Num(max / root)} V" }
            });
            Questions.Add(new Question
            {
                Concept = "Mains voltage", Marks = 3, Unit = "V", Within = 0.01, Ask = "South African homes get 230 V rms. Calculate the maximum voltage in a wall socket.", Answer = () => 230 * root,
                Slips = { new Slip { Code = "divided-root2", Value = () => 230 / root, Help = "230 V is the rms value. The maximum is larger." }, new Slip { Code = "doubled", Value = () => 460, Help = "Multiply by √2, not by 2." } },
                Working = () => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", "230 = V<sub>max</sub> / √2", $"V<sub>max</sub> = {Num(230 * root)} V" }
            });
            Questions.Add(new Question
            {
                Concept = "Average power", Marks = 3, Unit = "W", Within = 0.02, Ask = $"A heater on an AC supply has a maximum voltage of {volts} V and a maximum current of {amps} A. Calculate the average power.", Answer = () => volts * amps / 2.0,
                Slips = { new Slip { Code = "peak-power", Value = () => volts * amps, Help = "That is the greatest power at one moment. Use rms values for the average." }, new Slip { Code = "one-rms", Value = () => volts * amps / root, Help = "Change both the voltage and the current to rms values." } },
                Working = () => new[] { "P<sub>ave</sub> = V<sub>rms</sub> I<sub>rms</sub> = ½ V<sub>max</sub> I<sub>max</sub>", $"= ½({volts})({amps}) = {Num(volts * amps / 2.0)} W" }
            });
            Questions.Add(new Question
            {
                Concept = "Lamp on AC", Marks = 1, Ask = "The current in the lamp changes direction 100 times each second. Why does the lamp still give light?",
                Options = new[] { "The filament is heated in both directions of the current", "Only the positive half of the current heats it", "The oscilloscope keeps it on" }, Right = 0, Why = "P = I²R is positive for both directions, so the filament gets energy in every half cycle."
            });
        }
    }
}
