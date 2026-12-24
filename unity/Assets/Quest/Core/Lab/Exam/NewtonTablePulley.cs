using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A crate on a rough table, pulled at an angle, that lifts a block by a string over a pulley. 1 unit is 20 cm.</summary>
    public class NewtonTablePulley : NewtonProblem
    {
        const double Metre = 5, Top = 4.6, Travel = 0.5, StartA = 1.15, StartB = 0.45, Wheel = 0.5;   // units, units, m, and units
        static readonly V3 Axle = new V3(3.95, Top + 0.1, 0);
        double ma, mb, force, angle, mu;

        double Normal => ma * G - force * Sin(angle);
        double Friction => mu * Normal;
        double Level => force * Cos(angle);
        double Acceleration => (Level - Friction - mb * G) / (ma + mb);
        double Tension => mb * (G + Acceleration);
        double Last => Math.Sqrt(2 * Travel / Acceleration);

        Prop a, b, pulley; NewtonString cord; VectorArrow speedA; Sign speedName; NewtonBody bodyA, bodyB;
        Question diagram, friction, acceleration, tension;

        public override string Id => "exam-newton-table-pulley";
        public override string Title => "Pulled across a table while lifting a block";
        public override string Aim => "A crate on a rough table is pulled at an angle and lifts a block over a pulley. Find the friction and the acceleration.";
        public override string[] Problem => new[]
        {
            $"Crate A, of mass {Num(ma)} kg, lies on a rough horizontal table. A light inextensible string joins it to block B, of mass {Num(mb)} kg. The string runs over a frictionless pulley, and block B hangs at the side of the table.",
            $"A constant force F of {Num(force)} N now pulls crate A at an angle of {Num(angle)}° above the horizontal. Crate A starts from rest and accelerates TO THE LEFT.",
            $"The coefficient of kinetic friction between crate A and the table is {Num(mu)}. Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 2", "NSC May/June 2021 P1, question 2", "NSC November 2020 P1, question 2" };
        public override string Model => "The string has no mass and does not stretch, and the pulley turns without friction. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "f<sub>k</sub> = μ<sub>k</sub>N", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            Until(() => Friction > 0.14 * Math.Max(ma * G, force) && Acceleration > 0.9 && Acceleration < 2.2, () =>
            {
                ma = 4 + Random.Next(0, 5) * 0.5; mb = new[] { 1.5, 2, 2.5 }[Random.Next(3)]; angle = new[] { 25, 30, 35, 40 }[Random.Next(4)]; mu = new[] { 0.2, 0.25, 0.3 }[Random.Next(3)];
                double aim = 1.1 + 0.8 * Random.NextDouble(); force = Math.Round((mb * G + mu * ma * G + (ma + mb) * aim) / (Cos(angle) + mu * Sin(angle)));
            });

            Scene.Room = "NewtonHall"; Camera(-0.35, 4.2, 20, 10, 7); ArrowScale = 0.055;
            Scene.Add("NewtonTable", 3, Top); pulley = Scene.Add("NewtonPulley", Axle.X, Axle.Y);
            a = Scene.Add("NewtonCrate"); b = Scene.Add("NewtonBlock"); cord = new NewtonString(Scene);
            Scene.Display(a, "Face", 0.36, "3B2508").Text = $"A: {Num(ma)} kg"; Scene.Display(b, "Face", 0.29, "FFFFFF").Text = $"B: {Num(mb)} kg";
            Note($"μ (kinetic) = {Num(mu)}", -5.2, Top + 0.35, -1.6, 0.42, "475569");
            speedA = new VectorArrow(Scene, "334155", 0.05); speedName = Note("v", 0, 0, 0, 0.45, "334155");

            bodyA = Pull(new NewtonBody
            {
                Name = "Crate A", Prop = a, Middle = new V3(0, 0.6, 0), Closed = () => diagram.Closed, NetKnown = () => acceleration.Closed,
                Touches =
                {
                    new NewtonTouch { Name = "table", From = new V3(-0.8, -0.04, 0), To = new V3(0.8, -0.04, 0), Label = new V3(0, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(0.97, 0.6, 0), To = new V3(0.97, 0.6, 0), Label = new V3(0.7, -0.45, 0), Leaves = () => new V3(1, 0, 0) },
                    new NewtonTouch { Name = "pull F", From = new V3(-0.97, 0.6, 0), To = new V3(-0.97, 0.6, 0), Label = new V3(-0.3, -0.45, 0), Leaves = () => Way(180 - angle), Given = true }
                },
                Forces =
                {
                    new NewtonForce { Name = "F", Colour = "059669", Ink = "047857", Given = true, Now = () => Way(180 - angle) * force, At = new V3(-0.97, 0.6, 0), Along = "F cos θ", Across = "F sin θ", PartsKnown = () => friction.Closed, Angle = () => angle },
                    Known(NewtonForce.Weight(() => ma * G), 0, 0, () => friction.Closed), Known(NewtonForce.Normal(() => new V3(0, Normal, 0)), 0, 1.2, () => friction.Closed),
                    Known(NewtonForce.Friction("f", () => new V3(Friction, 0, 0)), 0.8, 0.08, () => friction.Closed), Known(NewtonForce.Tension(() => new V3(Tension, 0, 0)), 0.97, 0.6, () => acceleration.Closed)
                }
            });
            bodyB = Pull(new NewtonBody
            {
                Name = "Block B", Prop = b, Middle = new V3(0, 0.6, 0), Depth = 0.9, Closed = () => tension.Closed, NetKnown = () => tension.Closed, NetAt = new V3(1.0, 0, 0),
                Touches = { new NewtonTouch { Name = "string", From = new V3(0, 1.25, 0), To = new V3(0, 1.25, 0), Label = new V3(0.9, 0.2, 0), Leaves = () => new V3(0, 1, 0) } },
                Forces = { Known(NewtonForce.Weight(() => mb * G), 0, 0, () => true), Known(NewtonForce.Tension(() => new V3(0, Tension, 0)), 0, 1.29, () => true) }
            });
            Ask();
            Timeline(Last, 0.4);
            ReadAfter(acceleration, "Acceleration", () => Num(Acceleration) + " m·s⁻²");
            Message = "Press Play. Then choose Crate A alone, or tap the crate.";
        }

        internal static NewtonForce Known(NewtonForce f, double x, double y, Func<bool> known) { f.At = new V3(x, y, 0); f.Known = known; return f; }

        protected override void Place(double dt)
        {
            double moved = Acceleration * Now * Now / 2 * Metre, v = Acceleration * Now;
            a.At = new V3(StartA - moved, Top, 0); b.At = new V3(Axle.X + Wheel, StartB + moved, 0);
            var from = a.Anchor("Right"); var to = b.Anchor("Top");
            cord.Through(new[] { from }.Concat(NewtonString.Round(Axle, Wheel, 90, 0)).Append(to).ToList());
            pulley["Wheel"].Turn = new V3(0, 0, moved / Wheel * 180 / Math.PI % 360);
            speedA.Show(a.At + new V3(0.5, 2.7, 0), new V3(-v * 1.1, 0, 0), SeesWhole && !diagram.Closed); speedName.Visible = speedA.Shape.Visible; speedName.At = a.At + new V3(0.5 - v * 0.55, 3.15, 0);
        }

        void Ask()
        {
            Questions.Add(NewtonLaws.Second("1.1", Run(() => 0, () => End, "The crate starts from rest and gets faster to the left. So there is a net force on it. Which way does it act?", () => See(0))));
            Questions.Add(diagram = new Question
            {
                Number = "1.2", Concept = "Free-body diagram of the crate", Marks = 5, Ask = "Draw a labelled free-body diagram for crate A on paper, while it accelerates to the left. Then choose every force that acts ON crate A.",
                Options = new[]
                {
                    "Weight, vertically down", "Normal force, vertically up", "Kinetic friction, to the right", $"Applied force F, to the left at {Num(angle)}° above the horizontal", "Tension, to the right",
                    "Kinetic friction, to the left", "The weight of block B, vertically down", "A force of motion, to the left"
                },
                Rights = new[] { 0, 1, 2, 3, 4 },
                Why = "The Earth pulls the crate down (w). The table pushes it up (N) and drags against its motion (f). The rope pulls it to the left (F), and the string pulls it to the right (T).",
                Slips =
                {
                    new Slip { Option = 5, Code = "friction-with-motion", Help = "Friction acts against the motion of the crate over the table. Which way does the crate move?" },
                    new Slip { Option = 6, Code = "weight-of-other-body", Help = "The weight of B acts on B. How does B pull on A? Only the string touches A." },
                    new Slip { Option = 7, Code = "force-of-motion", Help = "Each force needs something that exerts it. Nothing exerts a force of motion." }
                },
                Show = Freeze(() => Last * 0.5, "Crate A is pulled apart. A force acts at each yellow mark, and the table exerts two. Which force acts without touching?", () => See(1)),
                Prove = Freeze(() => Last * 0.5, "Five arrows, all starting on the crate. Choose As on paper to see the drawing that earns the marks.", () => See(1))
            });
            Questions.Add(friction = new Question
            {
                Number = "1.3.1", Concept = "Kinetic friction with a pull at an angle", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the kinetic frictional force on crate A.",
                Answer = () => Friction,
                Slips =
                {
                    new Slip { Code = "normal-is-weight", Value = () => mu * ma * G, Help = "F also pulls the crate up a little. So the normal force is not equal to the weight." },
                    new Slip { Code = "normal-wrong-sign", Value = () => mu * (ma * G + force * Sin(angle)), Help = "F pulls upwards, so the table needs to push up less, not more." },
                    new Slip { Code = "sin-cos-swapped", Value = () => mu * (ma * G - force * Cos(angle)), Help = "You need the vertical component of F. Check sin and cos." }
                },
                Working = () => new[] { "N + F sin θ = mg, so N = mg − F sin θ", $"f<sub>k</sub> = μ<sub>k</sub>N = μ<sub>k</sub>(mg − F sin θ)", $"= ({Num(mu)})[({Num(ma)})(9,8) − {Num(force)} sin {Num(angle)}°]", $"= {Num(Friction)} N" },
                Show = Freeze(() => Last * 0.5, "Crate A does not move up or down, so the vertical forces balance. How many forces have a vertical part?", () => See(1, 1)),
                Prove = Freeze(() => Last * 0.5, "Look at the vertical arrows: N and F sin θ together are as long as w.", () => See(1, 1))
            });
            Questions.Add(acceleration = new Question
            {
                Number = "1.3.2", Concept = "Acceleration of joined bodies", Marks = 5, Unit = "m·s⁻²", WithinAmount = 0.03, Ask = "Apply Newton's second law to each body separately, and calculate the magnitude of the acceleration of crate A.",
                Answer = () => Acceleration,
                Slips =
                {
                    new Slip { Code = "tension-is-weight", Value = () => (Level - Friction - mb * G) / ma, Help = "Block B also accelerates, so T is not equal to its weight. Write F<sub>net</sub> = ma for B as well." },
                    new Slip { Code = "left-out-friction", Value = () => (Level - mb * G) / (ma + mb), Help = "Friction acts on crate A too." },
                    new Slip { Code = "force-without-component", Value = () => (force - Friction - mb * G) / (ma + mb), Help = "Only the horizontal component of F pulls crate A along the table." }
                },
                Working = () => new[]
                {
                    "For A, left is positive: F cos θ − T − f<sub>k</sub> = m<sub>A</sub>a", $"{Num(force)} cos {Num(angle)}° − T − {Num(Friction)} = {Num(ma)}a … (1)", "For B, up is positive: T − m<sub>B</sub>g = m<sub>B</sub>a", $"T − ({Num(mb)})(9,8) = {Num(mb)}a … (2)",
                    $"Add (1) and (2): {Num(Level)} − {Num(Friction)} − {Num(mb * G)} = {Num(ma + mb)}a", $"a = {Num(Acceleration)} m·s⁻²"
                },
                Show = Run(() => 0, () => End, "One string joins the two bodies. Compare how far and how fast A and B move. What does that say about their accelerations?", () => See(0)),
                Prove = Freeze(() => Last * 0.5, "The net force on A points to the left. Divide it by the mass of A: you get the acceleration.", () => See(1))
            });
            Questions.Add(tension = new Question
            {
                Number = "1.4", Concept = "Tension while a body accelerates", Marks = 2, Ask = "While block B accelerates, how does the tension in the string compare with the weight of block B? Choose the answer with the right reason.",
                Options = new[] { "Greater than the weight: the net force on B is upwards", "Equal to the weight: the string holds block B up", "Smaller than the weight: the pulley carries part of the weight", "Greater than the weight: crate A is heavier than block B" },
                Why = "B accelerates upwards, so the net force on it is upwards. T is larger than its weight.",
                Slips =
                {
                    new Slip { Option = 1, Code = "tension-is-weight", Help = "That is true only if B is at rest or moves at a constant velocity." },
                    new Slip { Option = 2, Code = "pulley-carries", Help = "The pulley only changes the direction of the string. Which way does B accelerate?" },
                    new Slip { Option = 3, Code = "tension-from-mass", Help = "Look only at the forces on B, and at its acceleration." }
                },
                Show = Run(() => 0, () => End, "Watch block B only. In which direction does it get faster?", () => See(0)),
                Prove = Freeze(() => Last * 0.5, "The arrow for T is longer than the arrow for w. The difference is the net force on B.", () => See(2))
            });
        }
    }

    /// <summary>The laws as the marking guidelines want them, next to wordings that lose marks.</summary>
    static class NewtonLaws
    {
        public static Question Second(string number, Action show) => new Question
        {
            Number = number, Concept = "Newton's second law", Marks = 2, Ask = "Which statement is Newton's second law of motion?",
            Options = new[]
            {
                "When a net force acts on an object, the object accelerates in the direction of the force. The acceleration is directly proportional to the net force and inversely proportional to the mass of the object",
                "When a force acts on an object, the object moves in the direction of the force. The velocity is directly proportional to the force and inversely proportional to the mass of the object",
                "When a net force acts on an object, the object accelerates in the direction of the force. The acceleration is directly proportional to the net force and to the mass of the object",
                "An object remains at rest or moves at a constant velocity unless a net force acts on it"
            },
            Why = "The words net force, directly proportional and inversely proportional earn the marks.",
            Slips =
            {
                new Slip { Option = 1, Code = "force-gives-velocity", Help = "A net force changes the velocity. What do we call the rate of that change?" },
                new Slip { Option = 2, Code = "mass-direct", Help = "Use the same force on a larger mass. Is the acceleration larger or smaller?" },
                new Slip { Option = 3, Code = "first-law", Help = "That is Newton's first law. It says what happens without a net force." }
            },
            Show = show
        };
    }
}
