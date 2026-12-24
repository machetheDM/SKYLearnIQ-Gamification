using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>From a power station to the home: a high line voltage means a small current, and little energy lost as heat. Not to scale.</summary>
    public class PowerLines : ElectricityBase
    {
        const double LineResistance = 4, PowerPerHome = 2000;           // Ω and W
        static readonly double[] Kilovolts = { 11, 33, 132, 400 };
        const double Slope = 36;                                        // degrees the line is turned towards the viewer

        LabChoice volts; LabSlider homes; readonly Prop[] houses = new Prop[5];
        double heat, glow, flow; Shape line; Sign up, down;
        List<V3> way; double[] along; readonly Emitter[] losses = new Emitter[6];

        public override string Id => "power-to-the-home";
        public override string Title => "From the power station to your home";
        public override string Topic => "Electrodynamics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See why Eskom sends electrical energy over long distances at a very high voltage.";
        public override string[] Method => new[] { "Start with 11 kV on the long lines. Look at the lines and the homes.", "Raise the line voltage. Watch the current and the heat lost.", "Connect more homes at a low line voltage and at a high one.", "Find the setting that wastes the least energy." };
        public override string[] Safety => new[] { "Never climb a pylon or enter a substation. Electricity can jump through the air from a high-voltage line.", "Never fly a kite or a drone near power lines.", "Stay far away from cables that have fallen or been stolen." };
        public override string Model => "Distances and sizes are not to scale. One house stands for 1 000 homes, and each home is sent 2 kW. The lines together have a resistance of 4 Ω, and the transformers lose nothing. Eskom uses several steps between the high-voltage line and your home.";
        public override string[] DataSheet => new[] { "P = VI", "P = I²R", "Transformers work only with AC" };

        double Sent => homes.Value * PowerPerHome;
        double Current => Sent / (Kilovolts[volts.Index] * 1000);
        double Lost => Current * Current * LineResistance;
        double Share => Lost / Sent;

        protected override void Build()
        {
            Scene.Room = "GridLand";
            Scene.Look(0.1, 0.8, 1.4, 16.8, 0, 19);
            var station = Scene.Add("GridStation", -3.7, 0, 6.6);
            var step1 = Scene.Add("GridTransformer", -2.6, 0, 3.6, Slope); var step2 = Scene.Add("GridTransformer", 2.55, 0, -0.1, Slope + 180);
            var pylons = new[] { Scene.Add("GridPylon", -0.95, 0, 2.42, Slope), Scene.Add("GridPylon", 1.05, 0, 0.97, Slope) };
            V3[] at = { new V3(4.3, 0, 1.9), new V3(4.5, 0, 0.1), new V3(3.6, 0, -1.7), new V3(1.5, 0, -1.7), new V3(-0.6, 0, -1.7) };
            for (int i = 0; i < 5; i++) { houses[i] = Scene.Add("GridHouse", at[i].X, 0, at[i].Z, i < 2 ? 12 : 0); houses[i].Scale = 0.85; houses[i].Tap = "homes"; }
            foreach (var p in pylons) p.Tap = "volts"; step1.Tap = step2.Tap = "volts";

            // Three lines from pylon to pylon, sagging between them.
            line = Scene.Shape("334155"); var spans = new List<Shape>(); way = new List<V3>();
            List<V3> Span(V3 a, V3 b, double sag) => Enumerable.Range(0, 13).Select(i => { double t = i / 12.0; return V3.Lerp(a, b, t) - V3.Up * (sag * 4 * t * (1 - t)); }).ToList();
            for (int k = 1; k <= 3; k++)
            {
                // The transformer at the far end is turned round, so its outside terminals are the other way about.
                V3[] points = { step1.Anchor("High" + new[] { 0, 1, 3, 2 }[k]), pylons[0].Anchor("Line" + k), pylons[1].Anchor("Line" + k), step2.Anchor("High" + new[] { 0, 3, 1, 2 }[k]) };
                for (int i = 0; i < 3; i++) { var s = Span(points[i], points[i + 1], i == 1 ? 0.28 : 0.12); spans.Add(new Shape().Tube(s, 0.022, 5)); if (k == 1) way.AddRange(s); }
            }
            Join(line, spans.ToArray());
            var thin = Scene.Shape("1F2937"); var small = new List<Shape> { new Shape().Tube(Span(station.Anchor("Out"), step1.Anchor("Low"), 0.1), 0.02, 5) };
            foreach (var h in houses) small.Add(new Shape().Tube(Span(step2.Anchor("Low"), h.Anchor("Supply"), 0.15), 0.013, 4));
            Join(thin, small.ToArray());
            way = Span(station.Anchor("Out"), step1.Anchor("Low"), 0.1).Concat(way).ToList();
            along = new double[way.Count]; for (int i = 1; i < way.Count; i++) along[i] = along[i - 1] + (way[i] - way[i - 1]).Length;

            foreach (string a in new[] { "Steam1", "Steam2" }) Scene.Emit(new Emitter { At = station.Anchor(a), Speed = new V3(0.12, 0.5, 0), Rate = 5, Life = 3.2, Size = 0.16, Grow = 0.12, Spread = 0.22, Wander = 0.06, Colour = "FFFFFF", Alpha = 0.5 });
            foreach (string a in new[] { "Stack1", "Stack2" }) Scene.Emit(new Emitter { At = station.Anchor(a), Speed = new V3(0.22, 0.35, 0), Rate = 4, Life = 2.4, Size = 0.05, Grow = 0.08, Wander = 0.04, Colour = "94A3B8", Alpha = 0.5 });
            for (int i = 0; i < losses.Length; i++) losses[i] = Scene.Emit(new Emitter { At = way[13 + 3 + i * 6], Speed = new V3(0, 0.55, 0), Life = 1.1, Size = 0.05, Spread = 0.3, Wander = 0.08, Colour = "EF4444", Alpha = 0.9, Bright = true });

            Scene.Label("Power station, 11 kV", -4.5, 0.05, 4.7, 0.25);
            up = Scene.Label("", -2.8, 2.15, 3.6, 0.25); down = Scene.Label("", 2.9, 2.0, 0.3, 0.25);
            Scene.Label("Homes", -2.0, 0.4, -1.7, 0.24);

            volts = Choice("volts", "Voltage of the long lines", Kilovolts.Select(v => Num(v) + " kV").ToArray(), Tell);
            homes = Slider("homes", "Homes connected", 1000, 5000, 1000, 3000, "", Tell);
            Read("Current in the lines", () => Num(Current, Current < 100 ? 1 : 0) + " A");
            Read("Lost as heat", () => (Lost >= 1e6 ? Num(Lost / 1e6) + " MW" : Num(Lost / 1000, Lost < 1e4 ? 1 : 0) + " kW") + $" ({Num(Share * 100, Share < 0.001 ? 3 : Share < 0.01 ? 2 : 1)}%)");
            Read("Voltage in the homes", () => Num(230 * (1 - Share), 0) + " V");
            Message = "The red specks are energy lost as heat. Raise the line voltage and compare.";
            Label(); Ask();
        }

        void Label()
        {
            string v = Num(Kilovolts[volts.Index]);
            up.Text = volts.Index == 0 ? "Transformer not used" : $"Step up: 11 kV to {v} kV"; down.Text = $"Step down: {v} kV to 230 V";
        }
        void Tell()
        {
            Label();
            Message = Share > 0.15 ? "The lines are very hot, and the homes get too low a voltage. The lights are dim." : Share > 0.02 ? "Some energy is still lost as heat in the lines. Look at the current." : "Almost all the energy now reaches the homes.";
        }

        protected override void Tick(double dt)
        {
            double k = dt == 0 ? 1 : dt;
            heat = Ease(heat, Math.Min(1, Math.Sqrt(Share / 0.33)), 4, k); line.Colour = Mix("334155", "FF4A1C", heat);
            glow = Ease(glow, Math.Pow(1 - Share, 3), 5, k);
            int on = (int)(homes.Value / 1000);
            for (int i = 0; i < 5; i++) { var w = houses[i]["Windows"]; w.Colour = i < on ? Mix("6B5A3A", "FFE27A", glow) : "47525E"; w.Glow = i < on ? Math.Round(0.9 * glow, 2) : 0.01; }
            foreach (var e in losses) e.Rate = Math.Min(9, Lost / 1e6 * 4);

            // Yellow dots stand for parcels of energy. The parcels that are lost leave the line on the way.
            Scene.Dots.Clear(); flow += dt * 1.4;
            double gap = 1.3 / on, total = along[along.Length - 1], begin = along[13];
            for (int n = (int)Math.Floor((flow - total) / gap); n <= flow / gap; n++)
            {
                double s = flow - n * gap; if (s < 0 || s > total) continue;
                double luck = Math.Abs(Math.Sin(n * 12.9898) * 43758.5453) % 1, gone = Share * Math.Max(0, (s - begin) / (total - begin));
                if (luck < gone) continue;
                int i = Array.BinarySearch(along, s); if (i < 0) i = ~i; i = Math.Min(Math.Max(1, i), way.Count - 1);
                Scene.Dots.Add(new Dot { At = V3.Lerp(way[i - 1], way[i], (s - along[i - 1]) / Math.Max(1e-9, along[i] - along[i - 1])), Size = 0.065, Alpha = 1, Colour = ChargeColour, Bright = true });
            }
        }

        void Ask()
        {
            int megawatts = Random.Next(2, 9) * 10; double kv = 132, r = Random.Next(2, 7), i = megawatts * 1e6 / (kv * 1000), loss = i * i * r / 1000;
            Questions.Add(new Question
            {
                Concept = "Transformers", Marks = 1, Ask = "A step-up transformer raises the voltage. How do its coils compare?",
                Options = new[] { "It has more turns on the secondary coil", "It has more turns on the primary coil", "It has the same number of turns on both coils" }, Right = 0, Why = "V<sub>s</sub> : V<sub>p</sub> is the same as N<sub>s</sub> : N<sub>p</sub>."
            });
            Questions.Add(new Question
            {
                Concept = "Why high voltage", Marks = 2, Ask = "Why does a high line voltage reduce the energy lost in the lines?",
                Options = new[] { "It makes the resistance of the lines smaller", "The same power needs a smaller current, and the heating depends on I²", "The current moves so fast that it has no time to lose energy", "It makes the current larger, so more energy arrives" }, Right = 1,
                Why = "P = VI, so a larger V means a smaller I for the same power. The power lost in the lines is I²R.",
                Slips =
                {
                    new Slip { Option = 0, Code = "voltage-changes-r", Help = "The lines are the same metal and length at every voltage." },
                    new Slip { Option = 2, Code = "fast-current", Help = "Think about P = VI and P = I²R." },
                    new Slip { Option = 3, Code = "current-increases", Help = "Look at the current while you raise the line voltage." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Power lost in a line", Marks = 4, Unit = "kW", Within = 0.02, Ask = $"A power station sends {megawatts} MW along a line at 132 kV. The resistance of the line is {Num(r)} Ω. Calculate the power lost in the line, in kW.", Answer = () => loss,
                Slips =
                {
                    new Slip { Code = "v-squared-over-r", Value = () => kv * kv * 1000 / r, Help = "132 kV is not the potential difference between the two ends of the line. Find the current first." },
                    new Slip { Code = "not-squared", Value = () => i * r / 1000, Help = "Use P = I²R. Square the current." },
                    new Slip { Code = "watts-not-kilowatts", Value = () => loss * 1000, Help = "Change your answer from W to kW." }
                },
                Working = () => new[] { "P = VI", $"{megawatts} × 10⁶ = (132 × 10³)I, so I = {Num(i)} A", "P<sub>lost</sub> = I²R", $"= ({Num(i)})²({Num(r)}) = {Num(loss, 1)} kW" }
            });
            Questions.Add(new Question
            {
                Concept = "Ratio of losses", Marks = 2, Ask = "The line voltage becomes 10 times as large and the power sent stays the same. What happens to the power lost in the lines?",
                Options = new[] { "It becomes 10 times smaller", "It becomes 100 times smaller", "It becomes 10 times larger" }, Right = 1,
                Why = "The current becomes 10 times smaller, and the power lost depends on the square of the current.",
                Slips = { new Slip { Option = 0, Code = "forgot-square", Help = "The current is 10 times smaller. What does P = I²R do with that?" }, new Slip { Option = 2, Code = "loss-with-voltage", Help = "Try 11 kV and then 132 kV on the lines." } }
            });
        }
    }
}
