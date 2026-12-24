using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The current–time graph of a DC generator, in step with its coil, and a second graph after one change.</summary>
    public class OneChange : ElectrodynamicsProblem
    {
        double turn, peak; int change;          // s for one rotation, A, and 0 half speed, 1 double speed, 2 half the field
        ElectrodynamicsMachine machine; ElectrodynamicsBoard board; ElectrodynamicsEndView end; Prop load; LabChoice graph; bool near;
        Question often, changed;

        public override string Id => "exam-dc-generator-graph";
        public override string Title => "A generator's graph, and one change";
        public override string Aim => "Read a current–time graph: the type of generator, the frequency and the rms current. Then find out what was changed.";
        public override string[] Problem => new[]
        {
            "A small generator on a farm sends a current through a resistor. Graph 1 shows how the induced current changes with time. The coil turns at a constant speed.",
            $"The maximum current is {Num(peak)} A. The coil starts upright, and it completes its first full rotation at {Num(turn, 3)} s.",
            $"The farmer then makes ONE change to the generator. Graph 2 shows the current after the change. The maximum current is now {Num(NewPeak)} A, and the first full rotation ends at {Num(NewTurn, 3)} s."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 9", "NSC November 2022 P1, question 9.1", "NSC November 2019 P1, question 9.1", "NSC November 2016 P1, question 9.1" };
        public override string Model => "The coil has one thick turn, and the picture runs much more slowly than the real generator. The resistance of the circuit stays the same.";
        public override string[] DataSheet => new[] { "f = 1 / T", AcSheet[1] };

        double NewTurn => change == 0 ? 2 * turn : change == 1 ? turn / 2 : turn;
        double NewPeak => change == 1 ? 2 * peak : peak / 2;
        bool Second => graph.Index == 1;
        double TurnNow => Second ? NewTurn : turn;
        double PeakNow => Second ? NewPeak : peak;
        static double Wave(double t, double turn) => Math.Abs(Math.Sin(2 * Math.PI * t / turn));

        protected override void Build()
        {
            turn = new[] { 0.02, 0.04, 0.05, 0.08 }[Random.Next(4)]; peak = 0.8 + 0.2 * Random.Next(0, 7); change = Random.Next(3);
            machine = new ElectrodynamicsMachine(Scene, 1, false); machine.Coil.Tap = "play";
            load = Scene.Add("Resistor", 0, 0.16, -1.75); load.Scale = 1.3;
            machine.Wire(Scene.Shape("1F2937"), Scene.Shape("B91C1C"), load, new V3(0.3, 0.22, 0), new V3(-0.3, 0.22, 0));
            board = new ElectrodynamicsBoard(Scene, new V3(0.2, 5.0, 3.9), 1.16) { Left = 0.3 }; board.Prop.Turn = new V3(0, -18, 0);
            end = new ElectrodynamicsEndView(Scene, board, -1.42, -0.06);
            graph = Choice("graph", "Graph on the screen", new[] { "Graph 1: at first", "Graph 2: after the change" }, Tell);
            Ask();
            Timeline(2 * turn, turn / 7, places: 3);
            Far(); Message = "Press Play. Follow the red dot on the graph and the coil at the same time.";
        }

        void Far() { near = false; Scene.Look(0.1, 3.0, 0.3, 13.6, 20, 20); }
        void Near() { near = true; Scene.Look(0.1, 1.7, -0.7, 7.8, 24, 26); }
        void Tell() => Message = !Second ? "Graph 1 is on the screen." : changed.Closed ? "Graph 2 is on the screen, and the generator runs as it does after the change." : "Compare graph 2 with graph 1: the height, and the time for one full rotation. The coil doesn't move, because you must find out what was changed.";
        /// <summary>The coil would answer the last question, so it stands still for graph 2 until then.</summary>
        bool Still => Second && !changed.Closed;

        protected override void Pose(double dt)
        {
            double t = Still ? 0 : Now, i = Wave(t, TurnNow);
            machine.Angle = 90 - 360 * t / TurnNow;
            machine.Pose(dt, i, machine.Motion(1) * (Still ? 0 : 0.75), "Motion", !Still, !Still, Playing ? 1.8 * PeakNow / peak : 0.7); machine.Names[0].Visible = !near; machine.Turning(Still ? 0 : 1);
            end.Pose(machine.Angle, true, !Still);
            double high = change == 1 ? 2 : 1, step = turn / 2;
            board.Axes(Second ? "Graph 2: current (A)" : "Graph 1: current (A)", "Time (s)", 2 * turn, change == 1 ? -0.5 : -0.25, high * 1.08, Enumerable.Range(1, 4).Select(k => (k * step, k % 2 == 0 || turn >= 0.04 ? Num(k * step, 3) : "")), new[] { (PeakNow / peak, Num(PeakNow)) });
            double end2 = Still ? 2 * turn : Now;
            board.Curve(0, "light" + graph.Index, "CBD5E1", x => PeakNow / peak * Wave(x, TurnNow), 0, 2 * turn, 320);
            board.Curve(1, "now" + graph.Index, Second ? "EA580C" : "2563EB", x => PeakNow / peak * Wave(x, TurnNow), 0, end2, 320);
            board.Mark(Now, PeakNow / peak * i, !Still);
        }

        public override Graph Graph()
        {
            Series Line(double top, double t, string colour, string name) { var s = new Series { Line = true, Colour = colour, Name = name }; for (int i = 0; i <= 160; i++) s.Points.Add((2 * turn * i / 160, top * Wave(2 * turn * i / 160, t))); return s; }
            var g = new Graph { Title = "Induced current against time", X = "Time (s)", Y = "Current (A)", MinX = 0, MaxX = 2 * turn };
            g.Series.Add(Line(peak, turn, "2563EB", "Graph 1")); if (Second) g.Series.Add(Line(NewPeak, NewTurn, "EA580C", "Graph 2"));
            return g;
        }

        void Ask()
        {
            string[] changes = { "The speed of rotation of the coil was halved", "The speed of rotation of the coil was doubled", "The magnets were replaced with magnets of half the strength" };
            string[] reasons = { "One rotation takes twice as long, so the speed was halved. The flux then changes half as fast, so the maximum current is also halved.", "One rotation takes half the time, so the speed was doubled. The flux then changes twice as fast, so the maximum current is also doubled.", "The time for one rotation is the same, so the speed did not change. A field of half the strength gives half the emf and half the current." };
            Questions.Add(new Question
            {
                Number = "4.1", Concept = "Type of generator", Marks = 2, Ask = "Is this an AC generator or a DC generator? Choose the answer with the right reason.",
                Options = new[] { "DC: the current always has the same direction", "AC: the size of the current changes", "AC: the current is zero twice in each rotation", "DC: the current has a constant size" },
                Why = "The graph never goes below the time axis. The current changes in size but not in direction.",
                Slips = { new Slip { Option = 1, Code = "size-for-direction", Help = "AC means that the DIRECTION of the current changes." }, new Slip { Option = 2, Code = "zero-means-ac", Help = "Is the current on the other side of the time axis after it was zero?" }, new Slip { Option = 3, Code = "dc-is-constant", Help = "The type is right, but look at the shape of the graph." } },
                Show = Run(() => 0, () => turn, "Follow the yellow dots through the resistor for one rotation. Do they ever turn back?", () => { graph.Index = 0; Far(); })
            });
            Questions.Add(new Question
            {
                Number = "4.2", Concept = "The component that makes it DC", Marks = 1, Ask = "Which component of the generator gives the graph this shape?",
                Options = new[] { "The split-ring commutator", "The slip rings", "The resistor", "The bearing of the axle" },
                Why = "Every half turn, the split ring swaps the ends of the coil between the two brushes. This happens just when the current in the coil reverses.",
                Show = Run(() => 0, () => turn, "Watch the ring and the brushes at the moments when the coil is upright.", () => { graph.Index = 0; Near(); })
            });
            Questions.Add(new Question
            {
                Number = "4.3", Concept = "Energy in a generator", Marks = 2, Ask = "State the energy conversion that takes place in this generator while it is in operation.",
                Options = new[] { "Mechanical (kinetic) energy to electrical energy", "Electrical energy to mechanical (kinetic) energy", "Magnetic energy to mechanical energy" },
                Why = "Something must do work to turn the coil. The coil then supplies electrical energy to the resistor.",
                Slips = { new Slip { Option = 1, Code = "motor-for-generator", Help = "That is what a motor does." } }
            });
            Questions.Add(new Question
            {
                Number = "4.4", Concept = "Frequency of rotation", Marks = 2, Unit = "Hz", Ask = "Use graph 1. Calculate the frequency at which the coil rotates.",
                Answer = () => 1 / turn,
                Slips = { new Slip { Code = "one-hump-one-turn", Value = () => 2 / turn, Help = "One hump is only half a rotation. How many humps does the graph have in one full rotation?" }, new Slip { Code = "period-for-frequency", Value = () => turn, Help = "That is the time for one rotation. The frequency is the number of rotations in one second." }, new Slip { Code = "whole-graph", Value = () => 1 / (2 * turn), Help = "The whole graph shows two rotations." } },
                Working = () => new[] { "One full rotation gives two humps.", "f = 1 / T", $"= 1 / {Num(turn, 3)}", $"= {Num(1 / turn)} Hz" },
                Show = Run(() => 0, () => turn, "Follow the copper side from the bottom until it is back at the bottom. That is one full rotation. How far has the red dot moved?", () => { graph.Index = 0; Far(); })
            });
            Questions.Add(often = new Question
            {
                Number = "4.5", Concept = "Peaks in one second", Marks = 2, Ask = "Use graph 1. How many times is the current a maximum in ONE second?", Answer = () => 2 / turn, Within = 0.001,
                Slips = { new Slip { Code = "one-peak-per-turn", Value = () => 1 / turn, Help = "That is the number of rotations. The current reaches its peak more than once in each rotation." } },
                Working = () => new[] { $"The coil makes {Num(1 / turn)} rotations in one second.", "In each rotation the coil is flat twice, so there are 2 peaks.", $"2 × {Num(1 / turn)} = {Num(2 / turn)} peaks" },
                Show = Run(() => 0, () => turn, "Count the peaks while the coil makes one full rotation.", () => { graph.Index = 0; Far(); })
            });
            Questions.Add(new Question
            {
                Number = "4.6", Concept = "rms current", Marks = 3, Unit = "A", Ask = "Use graph 1. Calculate the root mean square (rms) current that the generator delivers.",
                Answer = () => peak / Math.Sqrt(2),
                Slips = { new Slip { Code = "divide-by-two", Value = () => peak / 2, Help = "Divide the maximum by √2, not by 2." }, new Slip { Code = "times-root-two", Value = () => peak * Math.Sqrt(2), Help = "The rms value must be smaller than the maximum value." } },
                Working = () => new[] { "I<sub>rms</sub> = I<sub>max</sub> / √2", $"= {Num(peak)} / √2", $"= {Num(peak / Math.Sqrt(2))} A" }
            });
            Questions.Add(new Question
            {
                Number = "4.7", Concept = "DC over long distances", Marks = 1, Ask = "Why is this generator NOT suitable for the transmission of electricity over long distances?",
                Options = new[] { "A transformer can't step up its voltage, so the current in the lines is large and too much power is lost", "Direct current can't flow through long wires", "The current is zero twice in each rotation, so it can't leave the power station", "Direct current moves more slowly than alternating current" },
                Why = "Transformers work with alternating current only. A high voltage gives a small current, and then the power lost in the lines, I²R, is small.",
                Slips = { new Slip { Option = 1, Code = "dc-needs-short-wires", Help = "A battery can send a current through a long wire." } }
            });
            Questions.Add(changed = new Question
            {
                Number = "4.8", Concept = "Describe the change", Marks = 2, Ask = "Compare graph 2 with graph 1. Fully describe the change that the farmer made to the generator.",
                Options = new[] { changes[change], changes[(change + 1) % 3], changes[(change + 2) % 3], "The split ring was replaced with slip rings" },
                Why = reasons[change],
                Slips = { new Slip { Option = 1, Code = "wrong-change", Help = "Compare the time for one full rotation in the two graphs." }, new Slip { Option = 2, Code = "wrong-change", Help = "Compare the time for one full rotation in the two graphs." }, new Slip { Option = 3, Code = "ring-change", Help = "Is a part of graph 2 below the time axis?" } },
                Show = Freeze(() => 0, "This is graph 2. Compare its height and the time for one full rotation with graph 1. You can change between the graphs on the Scene tab.", () => { graph.Index = 1; Far(); }),
                Prove = Run(() => 0, () => 2 * turn, "This is the generator after the change. Look at its speed and at the graph. Then look at graph 1 again.", () => { graph.Index = 1; Far(); })
            });
        }
    }
}
