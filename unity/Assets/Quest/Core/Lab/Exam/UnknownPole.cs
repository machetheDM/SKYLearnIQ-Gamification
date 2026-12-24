using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An AC generator with a lamp. The current and the rotation are known, and the learner finds the poles with the right hand.</summary>
    public class UnknownPole : ElectrodynamicsProblem
    {
        double turn, peak;                  // s for one rotation, V
        int clockwise, away;                // 1 or −1. away is 1 when the current in XY flows from X at the front to Y at the back
        ElectrodynamicsMachine machine; ElectrodynamicsHand hand; ElectrodynamicsBoard board; Prop lamp; Shape glow;
        LabChoice thumb, first; Sign x, y, p, q, k, l, rings, brushes, nameA, nameB; double bright; bool graph, near;
        Question brushesAsked, pole, half, outer, sketch, faster;

        public override string Id => "exam-unknown-pole";
        public override string Title => "Which pole is it?";
        public override string Aim => "A coil turns and a lamp glows. Use the right-hand rule to find the poles, and then draw the emf–time graph.";
        string Way => clockwise > 0 ? "clockwise" : "anticlockwise";
        string From => away > 0 ? "X to Y" : "Y to X";
        string Back => away > 0 ? "Y to X" : "X to Y";
        public override string[] Problem => new[]
        {
            "Sipho builds a model generator and connects it to a lamp. The paint on the two magnets is gone, so he can't see which pole is which. He calls them K and L.",
            $"The coil starts flat (horizontal), with side XY next to pole K. X is at the front and Y is at the back. Sipho turns the coil {Way}. At the start, the induced current in side XY flows from {From}.",
            $"The coil turns at a constant speed. One full rotation takes {Num(turn)} s, and the maximum emf is {Num(peak)} V. P and Q are two points in the wires to the lamp.",
            FrontView
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 9", "NSC May/June 2025 P1, question 9.1", "NSC May/June 2024 P1, question 9", "NSC May/June 2023 P1, question 9.1", "NSC November 2021 P1, question 9", "NSC May/June 2021 P1, question 9" };
        public override string Model => "The coil has one thick turn, so that you can follow it. The picture runs much more slowly than the real generator. The yellow dots show conventional current, which the scene leaves out until you have worked out its direction.";
        public override string[] DataSheet => new[] { "Right-hand rule for a generator: first finger = field (from N to S), thumb = motion of the wire, second finger = induced current" };

        protected override void Build()
        {
            turn = new[] { 0.04, 0.05, 0.08, 0.1 }[Random.Next(4)]; peak = 12 + 2 * Random.Next(0, 7);
            clockwise = Random.Next(2) * 2 - 1; away = Random.Next(2) * 2 - 1;
            machine = new ElectrodynamicsMachine(Scene, 1, true) { North = clockwise * away, Poles = false };
            lamp = Scene.Add("Lamp", 0, 0.16, -1.75); lamp.Scale = 1.3; lamp.Tap = "play"; machine.Coil.Tap = "play";
            glow = Scene.Shape("FFDF80", 0, true).Ball(0.42); glow.At = lamp.Place(new V3(0, 0.62, 0));
            machine.Wire(Scene.Shape("1F2937"), Scene.Shape("B91C1C"), lamp, new V3(0.1, 0.12, 0), new V3(0.05, 0.62, 0), new V3(-0.05, 0.62, 0), new V3(-0.1, 0.12, 0));
            machine.Turning(clockwise);
            hand = new ElectrodynamicsHand(Scene, true, new V3(-0.3, 4.4, 0.5));
            board = new ElectrodynamicsBoard(Scene, new V3(0.2, 5.1, 3.9), 1.08) { Visible = false }; board.Prop.Turn = new V3(0, -20, 0);
            Sign Tag(string text, string colour = "0F172A", double size = 0.3) => Scene.Label(text, 0, 0, 0, size, colour);
            x = Tag("X"); y = Tag("Y"); p = Tag("P"); q = Tag("Q"); k = Tag("Pole K"); l = Tag("Pole L"); rings = Tag("E", "9A3412"); brushes = Tag("G", "9A3412");
            p.At = new V3(-1.5, 0.95, -1.6); q.At = new V3(1.42, 0.95, -1.8); k.At = new V3(-2.2, 2.85, 0.6); l.At = new V3(2.2, 2.85, 0.6); rings.At = new V3(0, 2.32, -1.2); brushes.At = new V3(1.0, 1.95, -1.4);
            nameA = board.Name("A", "2563EB", 0.26); nameB = board.Name("B", "C2410C", 0.26);
            thumb = Choice("thumb", "Right hand: point the thumb (motion)", new[] { "Up", "Down" }, () => { graph = false; Tell(); });
            first = Choice("first", "Right hand: point the first finger (field)", new[] { "To the right", "To the left" }, () => { graph = false; Tell(); });
            Ask();
            Timeline(2 * turn, turn / 6, places: 3);
            var hide = Button("graph", "Show the graph", () => graph = !graph); hide.Text = () => graph ? "Show the right hand" : "Show the graph"; hide.Visible = () => sketch.Closed;
            Far(); Message = "Use the right hand above the generator. Point its thumb and first finger, and look at the second finger.";
        }

        void Far() { near = false; Scene.Look(0.1, 2.9, 0.3, 13.7, 24, 22); }
        void Near() { near = true; Scene.Look(0.15, 1.7, -0.7, 7.8, 24, 26); }
        /// <summary>Sets the hand as side XY is at the start.</summary>
        void Fit() { Far(); graph = false; thumb.Index = clockwise > 0 ? 0 : 1; first.Index = clockwise * away > 0 ? 0 : 1; }
        void Tell() => Message = $"The second finger now points {(hand.Second.Z > 0 ? "to the back" : "to the front")}. Compare the thumb with the motion of side XY, and the second finger with its current.";

        double Emf(double t) => Math.Cos(2 * Math.PI * t / turn);

        protected override void Pose(double dt)
        {
            machine.Angle = -clockwise * 360 * Now / turn; machine.Poles = pole.Closed;
            double i = away * Emf(Now), side = machine.Induced(clockwise) * (pole.Closed ? 1 : 0);
            // Until the learner has worked it out, the current shows only at the start, as the problem gives it.
            bool start = Now < 1e-9, know = outer.Closed;
            machine.Pose(dt, pole.Closed ? side : i, machine.Motion(clockwise) * 0.8, "Motion", know, start || half.Closed, Playing ? 2 : 0.8);
            bright = Ease(bright, i * i, 6, dt == 0 ? 1 : dt);
            lamp["Filament"].Colour = Mix("4A4038", "FFF1B8", bright * 1.6); lamp["Filament"].Glow = bright; glow.Alpha = Math.Round(0.45 * bright, 2); glow.Visible = bright > 0.03;
            rings.Visible = brushes.Visible = near || !brushesAsked.Closed; machine.Names[0].Visible = !near;
            V3 lift = new V3(0, 0.3, 0); x.At = machine.Coil.Place(new V3(-ElectrodynamicsMachine.Half, 0, -0.95)) + lift; y.At = machine.Coil.Place(new V3(-ElectrodynamicsMachine.Half, 0, 0.95)) + lift;
            k.Text = pole.Closed ? machine.North > 0 ? "K: north" : "K: south" : "Pole K"; l.Text = pole.Closed ? machine.North > 0 ? "L: south" : "L: north" : "Pole L";
            hand.Thumb = V3.Up * (thumb.Index == 0 ? 1 : -1); hand.First = new V3(first.Index == 0 ? 1 : -1, 0, 0); hand.Visible = !graph; hand.Pose(dt);
            board.Visible = graph; if (graph) Draw(); else nameA.Visible = nameB.Visible = false;
        }

        void Draw()
        {
            bool two = faster.Closed; double high = two ? 2.15 : 1.15;
            board.Axes("emf against time", "Time (s)", 2 * turn, -high, high, new[] { (turn, Num(turn, 3)), (2 * turn, Num(2 * turn, 3)) }, two ? new[] { (2.0, Num(2 * peak)), (1.0, Num(peak)), (-1.0, "−" + Num(peak)), (-2.0, "−" + Num(2 * peak)) } : new[] { (1.0, Num(peak)), (-1.0, "−" + Num(peak)) });
            board.Curve(0, two ? "two" : "one", "2563EB", Emf, 0, two ? 2 * turn : Now);
            if (two) board.Curve(1, "b", "EA580C", t => 2 * Math.Cos(4 * Math.PI * t / turn), 0, turn / 2); else board.Hide(1);
            board.Mark(Now, Emf(Now));
            board.Put(nameA, turn * 1.98, 1, two); board.Put(nameB, 0.03 * turn, 2, two, 0.02); nameB.At += new V3(0.22, 0, 0);
        }

        public override Graph Graph()
        {
            if (!sketch.Closed) return null;
            var g = new Graph { Title = "emf against time", X = "Time (s)", Y = "emf (V)", MinX = 0, MaxX = 2 * turn };
            var a = new Series { Line = true, Name = faster.Closed ? "A: at first" : "", Colour = "2563EB" }; for (int i = 0; i <= 120; i++) a.Points.Add((2 * turn * i / 120, peak * Emf(2 * turn * i / 120)));
            var zero = new Series { Line = true, Colour = "94A3B8", Points = { (0, 0), (2 * turn, 0) } };
            var b = new Series { Line = true, Name = "B: one rotation at twice the speed", Colour = "EA580C" }; for (int i = 0; i <= 60; i++) b.Points.Add((turn / 2 * i / 60, 2 * peak * Math.Cos(2 * Math.PI * i / 60)));
            g.Series.Add(zero); g.Series.Add(a); if (faster.Closed) g.Series.Add(b);
            g.Series.Add(new Series { Colour = "DC2626", Points = { (Now, peak * Emf(Now)) } });
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Name the rings", Marks = 1, Ask = "Write down the name of part E, the two whole rings on the axle.",
                Options = new[] { "Slip rings", "Split-ring commutator", "Brushes", "Armature" },
                Why = "An AC generator has two slip rings. Each end of the coil stays joined to its own ring.",
                Slips = { new Slip { Option = 1, Code = "split-for-slip", Help = "A split ring is one ring that is cut into two halves." } },
                Show = Freeze(() => 0, "Look closely at part E. Is each ring whole, or is it cut?", () => { Near(); graph = false; })
            });
            Questions.Add(brushesAsked = new Question
            {
                Number = "1.2", Concept = "Function of the brushes", Marks = 1, Ask = "What is the function of part G, the carbon brushes?",
                Options = new[] { "They keep contact with the turning rings, so that current can flow between the coil and the external circuit", "They change the direction of the current in the external circuit every half turn", "They turn the coil at a constant speed", "They make the magnetic field stronger" },
                Why = "The rings turn and the brushes stand still. The brushes press on the rings and conduct the current to the external circuit.",
                Show = Run(() => 0, () => turn, "The rings turn. What do the brushes do?", () => { Near(); graph = false; })
            });
            Questions.Add(pole = new Question
            {
                Number = "1.3", Concept = "Polarity of the magnet", Marks = 2, KeepOrder = true, Ask = "What is the polarity of pole K?",
                Options = new[] { "North", "South" }, Right = clockwise * away > 0 ? 0 : 1,
                Why = $"Side XY moves {(clockwise > 0 ? "up" : "down")} and its current flows to the {(away > 0 ? "back" : "front")}. The first finger of the right hand then points {(clockwise * away > 0 ? "away from K, so K is a north pole" : "towards K, so K is a south pole")}. The field runs from north to south.",
                Show = Freeze(() => 0, "Green shows how side XY moves. Yellow shows its current. On the Scene tab, point the thumb with the motion. Then find the field that makes the second finger point with the current.", () => { Far(); graph = false; }),
                Prove = Freeze(() => 0, "Thumb with the motion, second finger with the current. The first finger shows the field, from north to south.", Fit)
            });
            Questions.Add(half = new Question
            {
                Number = "1.4", Concept = "Current after half a turn", Marks = 1, KeepOrder = true, Ask = "The coil turns through 180° from its starting position. Is the induced current in side XY now from X to Y, or from Y to X?",
                Options = new[] { "X to Y", "Y to X" }, Right = away > 0 ? 1 : 0,
                Why = "Side XY is now next to the other pole and moves the opposite way through the same field. Its current has reversed.",
                Show = Run(() => 0, () => turn / 2, "Side XY is now next to pole L. Compare its motion with its motion at the start.", () => { Far(); graph = false; }),
                Prove = Freeze(() => turn / 2, $"The yellow arrow on XY now points from {Back}. The field is the same, but the motion is opposite.", () => { Far(); graph = false; })
            });
            Questions.Add(outer = new Question
            {
                Number = "1.5", Concept = "Current in the external circuit", Marks = 2, KeepOrder = true, Ask = "At the start, is the current through the lamp from P to Q, or from Q to P?",
                Options = new[] { "P to Q", "Q to P" }, Right = away > 0 ? 1 : 0,
                Why = away > 0 ? "The current flows from X to Y, across the back and down the silver side. It leaves the coil at the brush on the right, so it goes through the lamp from Q to P." : "The current flows from Y to X and leaves the coil at the brush on the left, so it goes through the lamp from P to Q.",
                Show = Freeze(() => 0, "Put your finger on the yellow arrow in side XY. Follow the current around the coil, through a ring and a brush, and along the wire. Which point does it reach first?", () => { Far(); graph = false; }),
                Prove = Freeze(() => 0, "Follow the yellow dots from side XY to the lamp and back.", Fit)
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.6", Concept = "emf–time graph from a flat start", Marks = 3, Ask = "Sketch the graph of induced emf against time on paper for TWO complete rotations, from the starting position. Then choose every statement that is true of your graph.",
                Options = new[] { "It starts at a maximum", "It shows two complete waves", "It crosses the time axis four times", "It starts at zero", "It stays on one side of the time axis" }, Rights = new[] { 0, 1, 2 },
                Why = "The coil starts flat. Its sides cut straight across the field, so the emf starts at its maximum. Each rotation gives one complete wave, and the emf is zero each time that the coil is upright. A graph that starts at the negative maximum is also right.",
                Slips = { new Slip { Option = 3, Code = "always-starts-at-zero", Help = "Look at the coil at the start. In which direction do its sides move compared with the field?" }, new Slip { Option = 4, Code = "ac-drawn-as-dc", Help = "This generator has slip rings. Does the current in the lamp keep one direction?" } },
                Show = Run(() => 0, () => 2 * turn, "Look at the motion arrows and at the lamp. When do the sides move straight across, from the one pole's face to the other's, and when do they move along the field?", () => { Far(); graph = false; }),
                Prove = Run(() => 0, () => 2 * turn, "The red dot draws the graph while the coil turns. It starts at the top, because the coil starts flat.", () => { Far(); graph = true; })
            });
            Questions.Add(faster = new Question
            {
                Number = "1.7", Concept = "Twice the speed", Marks = 3, Ask = "Call your graph A. The coil now turns TWICE as fast. Graph B shows ONE rotation at the new speed, on the same axes. How does graph B compare with one rotation of graph A?",
                Options = new[] { "Its maximum is twice as high, and it takes half the time", "Its maximum is twice as high, and it takes the same time", "Its maximum is the same, and it takes half the time", "Its maximum is half as high, and it takes twice the time" },
                Why = $"One rotation now takes {Num(turn / 2, 3)} s. The flux also changes twice as fast, so the maximum emf becomes {Num(2 * peak)} V.",
                Slips = { new Slip { Option = 1, Code = "time-missed", Help = "How long does one rotation take when the coil turns twice as fast?" }, new Slip { Option = 2, Code = "peak-missed", Help = "The emf depends on how fast the flux changes. Does that change?" } },
                Prove = Freeze(() => 0, "Graph B is twice as high as graph A, and its rotation ends in half the time.", () => { Far(); graph = true; })
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Increase the emf", Marks = 2, Ask = "Which changes to this generator will also increase the maximum induced emf? Choose every right change.",
                Options = new[] { "Use stronger magnets", "Use a coil with more turns", "Use a lamp with a larger resistance", "Turn the coil in the opposite direction", "Replace the slip rings with a split ring" }, Rights = new[] { 0, 1 },
                Why = "The emf depends on how fast the flux linkage changes. More speed, more turns, a stronger field or a larger coil all increase it.",
                Slips = { new Slip { Option = 2, Code = "resistance-changes-emf", Help = "The resistance changes the current. The generator still induces the same emf." }, new Slip { Option = 3, Code = "direction-changes-size", Help = "That changes the direction of the current, not the size of the emf." }, new Slip { Option = 4, Code = "ring-changes-size", Help = "The rings only connect the coil to the external circuit." } }
            });
        }
    }
}
