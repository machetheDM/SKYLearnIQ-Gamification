using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>One rotation of an AC generator's coil, stopped at five positions, and the emf–time graph that goes with it.</summary>
    public class FivePositions : ElectrodynamicsProblem
    {
        double turn, peak, r; bool flat;        // s for one rotation, V, Ω. flat: position 1 has the coil flat
        ElectrodynamicsMachine machine; ElectrodynamicsBoard board; ElectrodynamicsEndView end; Prop load; Sign where, count, volts;
        LabChoice position, ring; Sign[] marks; bool near;
        Question greatest, sketch, amps, convert;

        public override string Id => "exam-coil-positions";
        public override string Title => "Five positions of a generator's coil";
        public override string Aim => "Stop the coil of an AC generator at five positions. Decide where the emf is a maximum or zero, and match the coil with its graph.";
        public override string[] Problem => new[]
        {
            $"The coil of an AC generator turns clockwise, as seen from the front, at a constant speed in a uniform magnetic field. One full rotation takes {Num(turn)} s.",
            $"In position 1 the coil is {(flat ? "flat: its plane is parallel to the field" : "upright: its plane is perpendicular to the field")}. The coil reaches position 2 after it has turned through 45°, position 3 after 90°, position 4 after 135° and position 5 after 180°.",
            $"The maximum (peak) voltage of the generator is {Num(peak)} V. The generator is connected to a resistor of {Num(r)} Ω. The resistance of the coil is so small that you can ignore it."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 9", "NSC November 2022 P1, question 9.1", "NSC May/June 2019 P1, question 9", "NSC November 2017 P1, question 10.1" };
        public override string Model => "The coil has one thick turn, and the picture runs much more slowly than the real generator. The field lines show the direction of the field. A real field fills the whole space between the poles.";
        public override string[] DataSheet => new[] { "emf = −N ΔΦ / Δt", "Φ = BA cos θ", AcSheet[0], AcSheet[1], "R = V / I" };

        double First => flat ? 0 : 90;
        double At(int i) => turn * i / 8;       // the time at position i + 1
        double Emf(double t) => peak * (flat ? Math.Cos(2 * Math.PI * t / turn) : Math.Sin(2 * Math.PI * t / turn));
        double Output(double t) => Dc ? Math.Abs(Emf(t)) : Emf(t);
        bool Dc => ring != null && ring.Index == 1;
        double Upright => flat ? turn / 4 : 0;

        protected override void Build()
        {
            turn = new[] { 0.04, 0.05, 0.08, 0.1 }[Random.Next(4)]; peak = 120 + 10 * Random.Next(0, 9); r = 40 + 10 * Random.Next(0, 7); flat = Random.Next(2) == 0;
            machine = new ElectrodynamicsMachine(Scene, 1, true); machine.Coil.Tap = "play";
            load = Scene.Add("Resistor", 0, 0.16, -1.75); load.Scale = 1.3; Scene.Display(load, "Label", 0.17, "1E293B"); Scene.Label(Num(r) + " Ω", 0, 0.98, -1.75, 0.22);
            machine.Wire(Scene.Shape("1F2937"), Scene.Shape("B91C1C"), load, new V3(0.3, 0.22, 0), new V3(-0.3, 0.22, 0)); machine.Turning(1);
            board = new ElectrodynamicsBoard(Scene, new V3(0.2, 5.0, 3.9), 1.16) { Left = 0.05 }; board.Prop.Turn = new V3(0, -18, 0);
            end = new ElectrodynamicsEndView(Scene, board, -1.4, -0.06); end.Positions(Enumerable.Range(0, 5).Select(i => First - 45.0 * i).ToList());
            marks = Enumerable.Range(1, 5).Select(i => board.Name(i.ToString(), "9A3412", 0.24)).ToArray();
            count = board.Name("", "0369A1", 0.18); volts = board.Name("", "B91C1C", 0.24); count.At = new V3(-1.4, -1.16, -0.03); where = Scene.Label("", -0.35, 3.62, 1, 0.3, "9A3412");
            position = Choice("position", "Go to position", new[] { "1", "2", "3", "4", "5" }, () => Go(position.Index));
            Ask();
            Timeline(turn, turn / 8, places: 4);
            ring = Choice("ring", "Rings on the axle", new[] { "Slip rings", "Split ring" }, () => machine.Rings(ring.Index == 0)); ring.Visible = () => convert.Closed;
            Far(); Message = "Press Play, or go to a position. Look at how the sides of the coil move and at the field lines.";
        }

        /// <summary>Lines at seven heights, with three at each height.</summary>
        int Lines => 3 * new[] { 0, 0.33, 0.33, 0.66, 0.66, 0.99, 0.99 }.Count(h => h < ElectrodynamicsMachine.Half * machine.Flux - 1e-6);
        void Go(int i) => Freeze(() => At(i), $"Position {i + 1}: the coil has turned through {45 * i}°.", Far)();
        void Far() { near = false; Scene.Look(0.1, 3.0, 0.3, 13.6, 20, 20); }
        void Near() { near = true; Scene.Look(0.1, 1.7, -0.7, 7.8, 24, 26); }

        protected override void Pose(double dt)
        {
            machine.Angle = First - 360 * Now / turn;
            bool show = greatest.Closed; double i = machine.Induced(1);
            // The split ring's gaps are under the brushes when the coil is upright.
            machine.Pose(dt, machine.Slips ? i : Math.Abs(i), machine.Motion(1) * 0.75, "Motion", show, show, Playing ? 1.8 : 0.7); machine.Names[0].Visible = !near;
            position.Index = Math.Min(4, (int)Math.Floor(Now / At(1) + 1e-6));
            int here = (int)Math.Round(Now / At(1)); bool at = here <= 4 && Math.Abs(Now - At(here)) < turn / 300; where.Text = at && !near ? $"Position {here + 1}" : "";
            count.Text = $"Turned: {Num(360 * Now / turn, 0)}°   Lines through: {Lines}"; count.Visible = true;
            volts.Text = show ? "emf = " + Num(Math.Round(Output(Now)) + 0.0, 0) + " V" : "emf = ?"; volts.Visible = true; volts.At = new V3(0.85, -1.14, -0.03);
            end.Pose(machine.Angle, true, true); Draw();
        }

        void Draw()
        {
            bool done = sketch.Closed;
            board.Axes(done ? "emf against time" : "Draw the graph on paper", "Time", turn, -1.15, 1.15, Enumerable.Range(1, 4).Select(i => (turn * i / 4, "")), done ? Dc ? new[] { (1.0, Num(peak)) } : new[] { (1.0, Num(peak)), (-1.0, "−" + Num(peak)) } : new (double, string)[0]);
            if (done) { board.Curve(0, "light" + Dc, "CBD5E1", t => Output(t) / peak, 0, turn); board.Curve(1, "now" + Dc, "2563EB", t => Output(t) / peak, 0, Now); } else { board.Hide(0); board.Hide(1); }
            board.Mark(Now, done ? Output(Now) / peak : 0, done);
            for (int i = 0; i < 5; i++) { double v = Emf(At(i)) / peak; board.Put(marks[i], At(i) + turn * (Math.Abs(v) < 0.01 ? 0.045 : Math.Abs(v) > 0.99 ? i == 0 ? 0.03 : 0 : Emf(At(i) + turn / 100) * Math.Sign(v) > Emf(At(i)) * Math.Sign(v) ? -0.035 : 0.04), Output(At(i)) / peak, done, v > 0.99 ? 0.12 : v < -0.01 && !Dc ? -0.13 : Math.Abs(v) > 0.01 ? 0.06 : 0.15); }
        }

        public override Graph Graph()
        {
            if (!sketch.Closed) return null;
            var line = new Series { Line = true }; for (int i = 0; i <= 120; i++) line.Points.Add((turn * i / 120, Output(turn * i / 120)));
            var five = new Series { Colour = "9A3412", Name = "Positions 1 to 5" }; for (int i = 0; i < 5; i++) five.Points.Add((At(i), Output(At(i))));
            return new Graph { Title = Dc ? "emf against time, with a split ring" : "emf against time", X = "Time (s)", Y = "emf (V)", MinX = 0, MaxX = turn, Series = { new Series { Line = true, Colour = "94A3B8", Points = { (0, 0), (turn, 0) } }, line, five, new Series { Colour = "DC2626", Name = "Now", Points = { (Now, Output(Now)) } } } };
        }

        double Vrms => peak / Math.Sqrt(2);

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Why an emf is induced", Marks = 2, Ask = "Use the principle of electromagnetic induction to explain why an emf is induced in the coil while it turns.",
                Options = new[] { "The magnetic flux linked with the coil changes, and this change induces an emf in the coil", "The coil is in a strong magnetic field, and a magnetic field always induces an emf", "The magnetic field gets stronger and weaker, and this induces an emf in the magnets", "The magnets attract the charges in the coil and pull them from the north pole to the south pole" },
                Why = "The two ideas that earn the marks are the CHANGE in the magnetic FLUX LINKAGE of the coil, and the emf that this change induces.",
                Slips = { new Slip { Option = 1, Code = "field-is-enough", Help = "What is the emf when the coil stands still in the same field?" }, new Slip { Option = 2, Code = "field-changes", Help = "The field between the poles stays the same. What changes when the coil turns?" } },
                Show = Run(() => 0, () => turn, "Watch the number of field lines that go through the coil. What happens to it while the coil turns?", Far)
            });
            Questions.Add(greatest = new Question
            {
                Number = "1.2", Concept = "Position of maximum emf", Marks = 2, KeepOrder = true, Ask = "At which of the positions 1 to 5 is a maximum emf induced? Choose every right position.",
                Options = new[] { "Position 1", "Position 2", "Position 3", "Position 4", "Position 5" }, Rights = flat ? new[] { 0, 4 } : new[] { 2 },
                Why = "The coil is flat there: its plane is parallel to the field. Its sides cut straight across the field lines, so the flux linkage changes at the greatest rate.",
                Slips = (flat ? new[] { 2 } : new[] { 0, 4 }).Select(i => new Slip { Option = i, Code = "most-flux", Help = "The most flux goes through the coil there. But how fast does the flux change at that moment? Look at the motion of the sides." }).ToList(),
                Show = Run(() => 0, () => turn / 2, "Compare the green motion arrows with the blue field lines. Where do the sides cut straight across the lines?", Far),
                Prove = Freeze(() => flat ? 0 : turn / 4, "The coil is flat. Read the induced emf. Then go to the other positions and compare.", Far)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Why the emf is zero", Marks = 2, Ask = "Why is the induced emf zero at the moment when the coil is upright?",
                Options = new[] { "The sides of the coil move parallel to the field, so at that moment the flux linkage does not change", "No field lines go through the coil at that moment", "The coil stops for a moment before it turns the other way", "The two poles are equally strong, so their fields cancel at that moment" },
                Why = "The flux through the upright coil is a maximum. A maximum is a turning point: at that moment the flux is not increasing or decreasing, so no emf is induced.",
                Slips = { new Slip { Option = 1, Code = "zero-flux", Help = "Count the dark blue lines that go through the upright coil." }, new Slip { Option = 2, Code = "coil-stops", Help = "The coil turns at a constant speed and in one direction." } },
                Show = Freeze(() => Upright, "The coil is upright. Look at the green arrows and at the field lines through the coil.", Far),
                Prove = Freeze(() => Upright, "All 21 lines go through the coil, but the emf reads 0 V. The sides slide along the lines and do not cut them.", Far)
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.4", Concept = "emf–time graph with positions", Marks = 3, Ask = "Draw a graph of induced emf against time on paper for ONE complete rotation that starts at position 1. Write the numbers 1 to 5 on it. Then choose every statement that is true of your graph.",
                Options = new[]
                {
                    flat ? "Position 1 is at a peak of the graph" : "Position 1 is on the time axis", flat ? "Position 3 is on the time axis" : "Position 3 is at a peak of the graph", "The rotation gives one complete wave, with one part above the time axis and one part below it",
                    flat ? "Position 1 is on the time axis" : "Position 1 is at a peak of the graph", flat ? "Position 3 is at a peak of the graph" : "Position 3 is on the time axis", "The rotation gives two complete waves"
                },
                Rights = new[] { 0, 1, 2 },
                Why = (flat ? "Position 1 is flat, so the graph starts at a maximum. Positions 2 and 4 are halfway in time to and from position 3, which is upright: there the emf is zero." : "Position 1 is upright, so the graph starts at zero. It reaches its peak at position 3, where the coil is flat, and it is zero again at position 5.") + " Your graph is also right if it starts with the negative half.",
                Slips = { new Slip { Option = 3, Code = "wrong-start", Help = "Look at the coil in position 1. Do its sides cut across the field lines there?" }, new Slip { Option = 4, Code = "wrong-start", Help = "Look at the coil in position 3. Do its sides cut across the field lines there?" }, new Slip { Option = 5, Code = "two-waves", Help = "How many times does the coil turn?" } },
                Show = Run(() => 0, () => turn, "Follow the copper side for one rotation. Say for each position: is the emf zero, a maximum, or between?", Far),
                Prove = Run(() => 0, () => turn, "The red dot moves along the graph in step with the coil. Stop it at each position.", Far)
            });
            Questions.Add(amps = new Question
            {
                Number = "1.5", Concept = "rms current in the resistor", Marks = 4, Unit = "A", Ask = "Calculate the rms current that passes through the resistor.",
                Answer = () => Vrms / r,
                Slips =
                {
                    new Slip { Code = "peak-current", Value = () => peak / r, Help = "That is the maximum current. The question asks for the rms current." },
                    new Slip { Code = "times-root-two", Value = () => peak * Math.Sqrt(2) / r, Help = "The rms value is smaller than the maximum value. Divide by √2." },
                    new Slip { Code = "voltage-for-current", Value = () => Vrms, Help = "That is the rms voltage in volts. Now use R = V / I." }
                },
                Working = () => new[] { "V<sub>rms</sub> = V<sub>max</sub> / √2", $"= {Num(peak)} / √2 = {Num(Vrms)} V", "R = V<sub>rms</sub> / I<sub>rms</sub>", $"{Num(r)} = {Num(Vrms)} / I<sub>rms</sub>", $"I<sub>rms</sub> = {Num(Vrms / r)} A" }
            });
            Questions.Add(convert = new Question
            {
                Number = "1.6", Concept = "Change AC to DC", Marks = 1, Ask = "The generator is now changed to a DC generator, and the coil turns at the same speed as before. What was changed?",
                Options = new[] { "The slip rings were replaced with a split-ring commutator", "The poles of the magnets were swapped", "The resistor was replaced with a battery", "The brushes were removed" },
                Why = "The split ring swaps the connections to the brushes every half turn. The current in the resistor then keeps one direction.",
                Show = Run(() => 0, () => turn, "These are the parts that connect the coil to the resistor. Each end of the coil always touches the same brush.", Near),
                Prove = Run(() => 0, () => turn, "The axle now has a split ring. The graph stays on one side of the time axis.", () => { Far(); ring.Index = 1; machine.Rings(false); })
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Peak voltage of the DC generator", Marks = 1, KeepOrder = true, Ask = $"Is the peak voltage of this DC generator still {Num(peak)} V?",
                Options = new[] { "Yes", "No" }, Right = 0,
                Why = "The coil, the field and the speed are the same, so the flux changes just as fast as before. The rings only change the connections.",
                Prove = Freeze(() => flat ? 0 : turn / 4, "The split ring is on the axle, and the coil is flat. Read the emf.", () => { Far(); ring.Index = 1; machine.Rings(false); })
            });
        }
    }
}
