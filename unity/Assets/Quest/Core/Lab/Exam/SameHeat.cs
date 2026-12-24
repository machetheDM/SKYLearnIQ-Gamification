using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two identical resistors get equal energy, one from a battery and one from an AC source.</summary>
    public class SameHeat : ElectrodynamicsProblem
    {
        double ohms, volts, seconds, turn;
        Prop cell, pack; readonly Prop[] parts = new Prop[2]; readonly Shape[] fill = new Shape[2]; Sign screenText, dcSign, levelSign;
        ElectrodynamicsBoard board; readonly ElectrodynamicsFlow[] flows = { new ElectrodynamicsFlow(), new ElectrodynamicsFlow() }; LabChoice source, screen;
        Question rms, quarter;

        public override string Id => "exam-same-heat-ac-dc";
        public override string Title => "Battery or AC: the same heat";
        public override string Aim => "Compare the energy that a resistor gets from a battery and from an AC source. Then use rms and maximum values.";
        public override string[] Problem => new[]
        {
            $"Resistors P and Q are identical. Each one has a resistance of {Num(ohms)} Ω. P is connected to a battery, and Q is connected to an AC source.",
            $"The battery transfers {Num(Joules)} J of energy to P in {Num(seconds)} s. The AC source transfers the same amount of energy to Q in the same time.",
            $"The voltage of the AC source completes one full cycle in {Num(turn, 3)} s. Ignore the internal resistance of the battery and of the source. The resistance of P and Q does not change."
        };
        public override string[] PastPapers => new[] { "NSC November 2021 P1, question 9.3", "NSC May/June 2021 P1, question 9.5", "NSC November 2020 P1, question 9.2", "NSC November 2019 P1, question 9.2" };
        public override string Model => "The picture runs much more slowly than the real circuit. The two columns show the energy of the first two cycles only.";
        public override string[] DataSheet => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", "P<sub>ave</sub> = V<sup>2</sup><sub>rms</sub> / R", "P<sub>ave</sub> = V<sub>rms</sub> I<sub>rms</sub>", "W = P Δt", "f = 1 / T" };

        double Watts => volts * volts / ohms;
        double Joules => Watts * seconds;
        double Peak => volts * Math.Sqrt(2);
        /// <summary>1 with the source of the problem, and ½ when its maximum voltage is halved.</summary>
        double Size => source.Index == 1 ? 0.5 : 1;
        double Wave(double t) => Math.Sin(2 * Math.PI * t / turn);
        /// <summary>The energy so far as a part of the energy of the battery in the whole run.</summary>
        double FromDc => Now / End;
        double FromAc => Size * Size * (Now - turn / (4 * Math.PI) * Math.Sin(4 * Math.PI * Now / turn)) / End;

        protected override void Build()
        {
            ohms = new[] { 4, 5, 8, 10 }[Random.Next(4)]; volts = 2 * Random.Next(4, 9); seconds = new[] { 30, 40, 50, 60 }[Random.Next(4)]; turn = new[] { 0.02, 0.025, 0.04, 0.05 }[Random.Next(4)];
            cell = Scene.Add("ElectrodynamicsBattery", -2.5, 0, 0.9); pack = Scene.Add("PowerPack", 2.3, 0, 0.9); pack.Tap = "source"; screenText = Scene.Display(pack, "Display", 0.22, "7CFC9A");
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -2.3 : 2.3; parts[i] = Scene.Add("Resistor", x, 0, -1.2); parts[i].Scale = 1.5;
                V3 a = parts[i].Anchor("A"), b = parts[i].Anchor("B"), plus = i == 0 ? cell.Anchor("Plus") : pack.Anchor("Ac1"), minus = i == 0 ? cell.Anchor("Minus") : pack.Anchor("Ac2");
                bool turned = plus.X > minus.X; V3 left = turned ? minus : plus, right = turned ? plus : minus;
                var l = Lead(left, a, -1, i == 0 && !turned || i == 1 ? "DC2626" : "1F2937"); var r = Lead(right, b, 1, i == 0 && turned ? "DC2626" : "1F2937");
                var over = new[] { a, a + new V3(0.3, 0.12, -0.06), b + new V3(-0.3, 0.12, -0.06), b };
                IEnumerable<V3> loop = l.Concat(over).Concat(Enumerable.Reverse(r)); flows[i].Set(turned ? loop.Reverse() : loop);
                Scene.Label(i == 0 ? "P" : "Q", x, 0.72, -1.25, 0.26); Scene.Label(i == 0 ? "Battery" : "AC source", x + (i == 0 ? -0.2 : 0), i == 0 ? 1.75 : 2.15, 0.9, 0.26, i == 0 ? "B45309" : "1D4ED8");
                // A glass column that fills up with energy.
                double c = i == 0 ? -0.42 : 0.42; Scene.Shape("94A3B8", 0.25).Tube(new[] { new V3(c, 0, 0), new V3(c, 2, 0) }, 0.3, 24);
                fill[i] = Scene.Shape(i == 0 ? "F59E0B" : "2563EB"); fill[i].At = new V3(c, 0, 0); Scene.Label(i == 0 ? "P" : "Q", c, 2.25, -0.3, 0.26, i == 0 ? "B45309" : "1D4ED8");
            }
            Scene.Label("Energy", 0, 2.75, 0, 0.28);
            board = new ElectrodynamicsBoard(Scene, new V3(0, 5.0, 2.8), 1.2) { Left = -1.7 };
            dcSign = board.Name("P: battery", "B45309", 0.2); levelSign = board.Name("Q: AC", "1D4ED8", 0.2);
            screen = Choice("screen", "The screen shows", new[] { "Power", "Voltage" });
            Ask();
            Timeline(2 * turn, turn / 5, places: 3);
            source = Choice("source", "Maximum voltage of the AC source", new[] { "As in the problem", "Halved" }); source.Visible = () => quarter.Closed;
            Far(); Message = "Press Play. Watch the two energy columns and the graph. Are the columns equal all the time, or only at some moments?";
        }

        void Far() => Scene.Look(0, 3.15, 0.4, 12.9, 0, 14);

        List<V3> Lead(V3 from, V3 to, int side, string colour)
        {
            var p = ElectrodynamicsDraw.Bend(new[] { from, from + new V3(0, 0.18, -0.1), new V3(to.X + side * 0.62, 0.05, from.Z - 0.75), new V3(to.X + side * 0.62, 0.05, to.Z), to }, 0.25);
            Scene.Shape(colour).Tube(p, 0.045, 8); return p.Select(v => v + new V3(0, 0.05, -0.02)).ToList();
        }

        protected override void Pose(double dt)
        {
            screenText.Text = source.Index == 1 ? "AC ½" : "AC"; bool power = screen.Index == 0;
            double[] energy = { FromDc, FromAc }, current = { 1, Size * Math.Sqrt(2) * Wave(Now) };
            Scene.Dots.Clear();
            for (int i = 0; i < 2; i++)
            {
                fill[i].Tube(new[] { V3.Zero, new V3(0, Math.Max(0.004, 1.96 * energy[i]), 0) }, 0.26, 24);
                flows[i].Move(Scene, Playing ? current[i] * 0.75 : 0, dt, 0.085);
            }
            // The power of P is 1 on the graph, and the voltage of P is 1.
            string key = screen.Index + "" + source.Index; double top = power ? 2.2 : 1.55, s = Size;
            Func<double, double> ac = power ? t => 2 * s * s * Wave(t) * Wave(t) : (Func<double, double>)(t => s * Math.Sqrt(2) * Wave(t));
            var ys = power ? new[] { (1.0, rms.Closed ? Num(Watts) : "") } : rms.Closed ? new[] { (1.0, Num(volts)) } : new (double, string)[0];
            board.Axes(power ? "Power in each resistor (W)" : "Voltage across each resistor (V)", "Time (s)", 2 * turn, power ? -0.35 : -1.6, top, Enumerable.Range(1, 4).Select(i => (i * turn / 2, i % 2 == 0 ? Num(i * turn / 2, 3) : "")), ys);
            board.Curve(0, key, "BFDBFE", ac, 0, 2 * turn, 200); board.Curve(1, key, "2563EB", ac, 0, Now, 200); board.Curve(2, key, "F59E0B", t => 1, 0, 2 * turn, 4, 0.035); board.Mark(Now, ac(Now));
            board.Put(dcSign, 0, 0, true); dcSign.At = new V3(-1.1, -1.14, -0.06); board.Put(levelSign, 0, 0, true); levelSign.At = new V3(0.2, -1.14, -0.06);
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Energy given to each resistor", X = "Time (s)", Y = "Energy (J)", MinX = 0, MinY = 0, MaxX = 2 * turn };
            Series Line(string name, string colour, Func<double, double> f) { var s = new Series { Line = true, Name = name, Colour = colour }; for (int i = 0; i <= 80; i++) s.Points.Add((2 * turn * i / 80, f(2 * turn * i / 80))); return s; }
            g.Series.Add(Line("P: battery", "F59E0B", t => Watts * t)); g.Series.Add(Line("Q: AC", "2563EB", t => Watts * Size * Size * (t - turn / (4 * Math.PI) * Math.Sin(4 * Math.PI * t / turn)))); return g;
        }

        void Ask()
        {
            double root = Math.Sqrt(2);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define rms voltage", Marks = 2, Ask = "Define the term root mean square (rms) voltage of an AC source.",
                Options = new[] { "The AC voltage that dissipates the same amount of energy as an equivalent DC voltage", "The greatest voltage of the AC source during one cycle", "The average voltage of the AC source during one cycle", "The AC voltage that gives the same current at every moment as a DC voltage" },
                Why = "P and Q show this: they get equal energy in equal time, so the rms voltage of the source is equal to the voltage of the battery.",
                Slips = { new Slip { Option = 1, Code = "rms-is-peak", Help = "That is the maximum voltage." }, new Slip { Option = 2, Code = "rms-is-mean", Help = "The voltage is positive for half of the cycle and negative for the other half. What is the average?" }, new Slip { Option = 3, Code = "same-every-moment", Help = "The alternating current changes all the time, but the direct current is constant. What is the same for both?" } },
                Show = Run(() => 0, () => End, "The power of Q goes up and down, and the power of P is constant. What do P and Q have in common at the end of each cycle?", () => { source.Index = 0; screen.Index = 0; Far(); }),
                Prove = Run(() => 0, () => End, "At the end of each cycle the two columns are equal. The rms voltage of the AC source is the voltage of the battery.", () => { source.Index = 0; screen.Index = 0; Far(); })
            });
            Questions.Add(rms = new Question
            {
                Number = "1.2", Concept = "rms voltage from energy", Marks = 4, Unit = "V", Ask = "Calculate the rms voltage of the AC source.", Answer = () => volts,
                Slips = { new Slip { Code = "forgot-root", Value = () => Watts * ohms, Help = "That is V². Take the square root." }, new Slip { Code = "divided-by-root-two", Value = () => volts / root, Help = "The average power already gives the rms voltage. Don't divide by √2." }, new Slip { Code = "forgot-time", Value = () => Math.Sqrt(Joules * ohms), Help = "That uses the energy in place of the power. First calculate P = W ÷ Δt." } },
                Working = () => new[] { "P<sub>ave</sub> = W / Δt", $"= {Num(Joules)} / {Num(seconds)} = {Num(Watts)} W", "P<sub>ave</sub> = V<sup>2</sup><sub>rms</sub> / R", $"{Num(Watts)} = V<sup>2</sup><sub>rms</sub> / {Num(ohms)}", $"V<sub>rms</sub> = {Num(volts)} V" },
                Show = Run(() => 0, () => End, "Q gets its energy in pulses, and P gets it steadily. Compare the columns at the end. What does that tell you about the average power of each?", () => { source.Index = 0; screen.Index = 0; Far(); })
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Maximum voltage", Marks = 3, Unit = "V", Ask = "Calculate the maximum (peak) voltage of the AC source.", Answer = () => Peak,
                Slips = { new Slip { Code = "divided", Value = () => volts / root, Help = "The maximum voltage must be larger than the rms voltage." }, new Slip { Code = "doubled", Value = () => 2 * volts, Help = "Multiply by √2, not by 2." } },
                Working = () => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", $"{Num(volts)} = V<sub>max</sub> / √2", $"V<sub>max</sub> = {Num(Peak)} V" },
                Show = Freeze(() => 0, "The screen shows the two voltages. Is the peak of the blue curve above or below the voltage of the battery?", () => { source.Index = 0; screen.Index = 1; Far(); }),
                Prove = Freeze(() => turn / 4, "The peak of the blue curve is above the line of the battery. It is √2 times as high.", () => { source.Index = 0; screen.Index = 1; Far(); })
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Frequency of the source", Marks = 2, Unit = "Hz", Ask = "Calculate the frequency of the AC source.", Answer = () => 1 / turn,
                Slips = { new Slip { Code = "counted-power-peaks", Value = () => 2 / turn, Help = "The power has two peaks in each cycle, but the voltage has only one positive peak." }, new Slip { Code = "period-for-frequency", Value = () => turn, Help = "That is the time for one cycle." } },
                Working = () => new[] { "f = 1 / T", $"= 1 / {Num(turn, 3)}", $"= {Num(1 / turn)} Hz" },
                Show = Run(() => 0, () => turn, "Follow the voltage from zero, through one positive and one negative peak, back to zero. That is one full cycle.", () => { source.Index = 0; screen.Index = 1; Far(); })
            });
            Questions.Add(quarter = new Question
            {
                Number = "1.5", Concept = "Half the maximum voltage", Marks = 2, Ask = $"The maximum voltage of the AC source is now halved. How much energy does Q get in {Num(seconds)} s?",
                Options = new[] { "One quarter of the energy that P gets", "Half of the energy that P gets", "The same energy as P", "1/√2 of the energy that P gets" },
                Why = "The rms voltage is also halved. P = V²/R, so the average power is (½)² = ¼ of what it was.",
                Slips = { new Slip { Option = 1, Code = "power-is-linear", Help = "When the voltage is halved, the current in Q is also halved. What happens to P = VI?" }, new Slip { Option = 3, Code = "root-two-again", Help = "√2 connects the rms and maximum values. Here both are halved. Use P = V²/R." } },
                Prove = Run(() => 0, () => End, "The maximum voltage is halved. At the end, the column of Q is only one quarter as high as the column of P.", () => { source.Index = 1; screen.Index = 0; Far(); })
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Why mains electricity is AC", Marks = 2, Ask = "A battery and an AC source can heat a resistor equally well. Why do power stations supply AC to towns that are far away?",
                Options = new[] { "Transformers can step up AC to a high voltage, so the current in the power lines is small and little energy is lost", "AC delivers more energy than DC with the same rms value", "AC has no energy losses in the power lines", "AC is safer than DC at the same voltage" },
                Why = "For the same power, a higher voltage means a smaller current. The energy lost in the lines depends on I²R.",
                Slips = { new Slip { Option = 1, Code = "ac-gives-more", Help = "Look at the two columns again at the end of a full cycle." }, new Slip { Option = 2, Code = "no-losses", Help = "The lines have resistance, so there is always some loss. How can it be made small?" } }
            });
        }
    }
}
