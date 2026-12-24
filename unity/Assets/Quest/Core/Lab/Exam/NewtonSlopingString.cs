using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two crates on a rough floor, joined by a string that slopes up from the low crate to the tall one. 1 unit is 20 cm.</summary>
    public class NewtonSlopingString : NewtonProblem
    {
        const double Metre = 5, Travel = 0.5, Gap = 2.8, StartA = -4.5, After = 0.24, RingA = 0.97, RingB = 1.02;
        double ma, mb, force, a, fa, mu;
        double pullX, pullY, fb, muB, theta, tension;       // N, N, N, –, degrees, N
        double Break => Math.Sqrt(2 * Travel / a);
        double VBreak => a * Break;
        bool cut;                                           // the string breaks at the time Break
        bool Loose => cut && Now >= Break - 1e-9;
        double SlowA => mu * G;
        double FastB => (force - muB * mb * G) / mb;
        double StopA => VBreak / SlowA;
        bool Slides => !Loose || Now - Break < StopA;

        double NormalA => ma * G - (Loose ? 0 : pullY);
        double NormalB => mb * G + (Loose ? 0 : pullY);
        double FrictionA => Loose ? (Slides ? mu * ma * G : 0) : fa;
        double FrictionB => Loose ? muB * mb * G : fb;

        Prop low, tall; NewtonString cord; NewtonArc arc; Sign broke; VectorArrow v; Sign vName;
        Question diagram, friction, slope, broken;

        public override string Id => "exam-newton-sloping-string";
        public override string Title => "Two crates and a sloping string";
        public override string Aim => "A tall crate pulls a low one by a string that slopes. Find the friction and the angle, and see what happens when the string breaks.";
        public override string[] Problem => new[]
        {
            $"A low crate A, of mass {Num(ma)} kg, and a tall crate B, of mass {Num(mb)} kg, stand on a rough horizontal floor. A light inextensible string joins them. The string slopes up from A to B and makes an angle θ with the horizontal.",
            $"A horizontal force of {Num(force)} N pulls crate B to the right. Both crates accelerate to the right at {Num(a)} m·s⁻². Crate A experiences a constant kinetic frictional force of {Num(fa)} N.",
            $"The coefficient of kinetic friction between crate A and the floor is {Num(mu)}. Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 2", "NSC November 2022 P1, question 2", "NSC February/March 2018 P1, question 2", "NSC November 2016 P1, question 2" };
        public override string Model => "The string has no mass and does not stretch, and the crates do not tip over. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "f<sub>k</sub> = μ<sub>k</sub>N", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            Until(() => muB > 0.3 && muB < 0.45 && theta > 19 && theta < 30, () =>
            {
                ma = 3.5 + 0.5 * Random.Next(0, 4); mb = 6 + Random.Next(0, 3); mu = new[] { 0.35, 0.4, 0.45 }[Random.Next(3)]; a = 0.8 + 0.05 * Random.Next(0, 7);
                double about = 21 + 7 * Random.NextDouble(), t = ma * (a + mu * G) / (Cos(about) + mu * Sin(about));
                a = Given(a); fa = Given(mu * (ma * G - t * Sin(about))); pullX = ma * a + fa; pullY = ma * G - fa / mu; theta = Deg(Math.Atan2(pullY, pullX)); tension = Math.Sqrt(pullX * pullX + pullY * pullY);
                force = Math.Round(pullX + mb * a + (0.33 + 0.09 * Random.NextDouble()) * (mb * G + pullY)); fb = force - pullX - mb * a; muB = fb / (mb * G + pullY);
            });
            Scene.Room = "NewtonHall"; Camera(0.9, 2.3, 20, 8, 7); ArrowScale = 0.036;
            Scene.Add("NewtonFloor", 0, 0.12); low = Scene.Add("NewtonCrate"); tall = Scene.Add("NewtonCrateTall"); cord = new NewtonString(Scene); arc = new NewtonArc(Scene, 0.42);
            Scene.Display(low, "Face", 0.38, "3B2508").Text = $"A: {Num(ma)} kg"; Scene.Display(tall, "Face", 0.42, "0F2A3F").Text = $"B: {Num(mb)} kg";
            broke = Note("The string breaks", 0, 3.9, 0, 0.5, "B91C1C"); v = new VectorArrow(Scene, "334155", 0.05); vName = Note("v", 0, 0, 0, 0.45, "334155");
            tall["Left"].Move = new V3(0, 0.6 + Rise - 1.2, 0);

            Pull(new NewtonBody
            {
                Name = "Crate A", Prop = low, Middle = new V3(0, 0.6, 0), Closed = () => diagram.Closed && (!Loose || broken.Closed), NetKnown = () => friction.Closed && !Loose, Quiet = () => true,
                Touches =
                {
                    new NewtonTouch { Name = "floor", From = new V3(-0.8, -0.04, 0), To = new V3(0.8, -0.04, 0), Label = new V3(0, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(RingA, 0.6, 0), To = new V3(RingA, 0.6, 0), Label = new V3(0.8, -0.4, 0), Leaves = () => Way(theta) }
                },
                Forces =
                {
                    NewtonTablePulley.Known(NewtonForce.Weight(() => ma * G), 0, 0, () => slope.Closed), NewtonTablePulley.Known(NewtonForce.Normal(() => new V3(0, NormalA, 0)), 0, 1.2, () => slope.Closed),
                    NewtonTablePulley.Known(NewtonForce.Friction("f", () => new V3(-FrictionA, 0, 0)), -0.8, 0.08, () => !Loose || broken.Closed),
                    String(() => Way(theta) * tension, RingA, 0.6, () => !Loose)
                }
            });
            var above = NewtonTablePulley.Known(NewtonForce.Friction("f", () => new V3(-FrictionB, 0, 0)), -0.85, 0.08, () => friction.Closed); above.Below = false;     // the string leaves below it on paper
            Pull(new NewtonBody
            {
                Name = "Crate B", Prop = tall, Middle = new V3(0, 1.3, 0), Depth = 1.4, Closed = () => diagram.Closed, NetKnown = () => friction.Closed && !Loose, Quiet = () => true, NetAt = new V3(2.6, -1.9, 0),
                Touches =
                {
                    new NewtonTouch { Name = "floor", From = new V3(-0.85, -0.04, 0), To = new V3(0.85, -0.04, 0), Label = new V3(0, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(-RingB, 0.6 + Rise, 0), To = new V3(-RingB, 0.6 + Rise, 0), Label = new V3(-0.7, 0.4, 0), Leaves = () => Way(180 + theta) },
                    new NewtonTouch { Name = "pull F", From = new V3(RingB, 1.2, 0), To = new V3(RingB, 1.2, 0), Label = new V3(0.7, -0.42, 0), Leaves = () => new V3(1, 0, 0), Given = true }
                },
                Forces =
                {
                    NewtonTablePulley.Known(NewtonForce.Weight(() => mb * G), 0, 0, () => slope.Closed), NewtonTablePulley.Known(NewtonForce.Normal(() => new V3(0, NormalB, 0)), 0, 2.6, () => slope.Closed),
                    above,
                    String(() => Way(180 + theta) * tension, -RingB, 0.6 + Rise, () => !Loose), At(NewtonForce.Applied(() => new V3(force, 0, 0)), RingB, 1.2)
                }
            });
            Ask();
            Timeline(Break, 0.45);
            Message = "Press Play. Then choose a crate alone, or tap it.";
        }

        double Rise => Gap * Math.Tan(theta * Math.PI / 180);
        static NewtonForce At(NewtonForce f, double x, double y) { f.At = new V3(x, y, 0); return f; }
        NewtonForce String(Func<V3> now, double x, double y, Func<bool> acts) => new NewtonForce
        {
            Name = "T", Colour = "EA580C", Ink = "C2410C", Now = now, At = new V3(x, y, 0), Acts = acts, Known = () => slope.Closed, Along = "T cos θ", Across = "T sin θ", PartsKnown = () => slope.Closed,
            Angle = () => theta, AngleText = () => slope.Closed ? Num(theta) + "°" : "θ"
        };
        void Cut(bool on) { cut = on; SetEnd(on ? Break + After : Break); }

        protected override void Place(double dt)
        {
            double t = Math.Min(Now, Break), later = Math.Max(0, Now - Break), after = Loose ? later : 0, sliding = Math.Min(after, StopA);
            double sa = a * t * t / 2 + VBreak * sliding - SlowA * sliding * sliding / 2, sb = a * t * t / 2 + VBreak * after + FastB * after * after / 2;
            low.At = new V3(StartA + sa * Metre, 0.12, 0); tall.At = new V3(StartA + RingA + Gap + RingB + sb * Metre, 0.12, 0);
            V3 from = low.Anchor("Right"), to = tall.Place(new V3(-RingB, 0.6 + Rise, 0));
            if (Loose) cord.Through(from, from + new V3(0.35, -0.12, 0), from + new V3(0.55, -0.54, 0), from + new V3(1.3, -0.56, -0.1)); else cord.Through(from, to);
            broke.Visible = Loose; broke.At = new V3(from.X + 1.6, 3.9, 0);
            if (Loose || !SeesWhole) arc.Hide(); else arc.Show(from + new V3(0, 0, -0.2), 0, theta, 1.5, slope.Closed ? Num(theta) + "°" : "θ", 0.42);
            double speed = a * t; v.Show(tall.At + new V3(-0.4, 3.35, 0), new V3(speed * 1.6, 0, 0), SeesWhole && !Loose && !diagram.Closed); vName.Visible = v.Shape.Visible; vName.At = tall.At + new V3(-0.4 + speed * 0.8, 3.8, 0);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define kinetic friction", Marks = 2, Ask = "What does the term kinetic frictional force mean?",
                Options = new[]
                {
                    "The force that opposes the motion of a moving object relative to a surface", "The force that opposes the tendency of motion of a stationary object relative to a surface",
                    "The force that a surface exerts perpendicular to a moving object", "The force that makes every moving object slow down"
                },
                Why = "The key words are: opposes, motion, moving object, and relative to (or parallel to) a surface.",
                Slips =
                {
                    new Slip { Option = 1, Code = "static-for-kinetic", Help = "That is static friction. Kinetic means that the object moves over the surface." },
                    new Slip { Option = 2, Code = "normal-for-friction", Help = "That is the normal force. Friction acts parallel to the surface." },
                    new Slip { Option = 3, Code = "always-slows", Help = "Friction acts on these crates, and they get faster. What does friction oppose?" }
                },
                Show = Run(() => 0, () => Break, "Both crates slide over the rough floor.", () => { Cut(false); See(0); })
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.2", Concept = "Free-body diagram of the tall crate", Marks = 5, Ask = "Draw a labelled free-body diagram for crate B on paper. Then choose every force that acts ON crate B.",
                Options = new[]
                {
                    "Weight, vertically down", "Normal force, vertically up", "Kinetic friction, to the left", "Applied force, to the right", "Tension, along the string: down and to the left",
                    "Tension, along the string: up and to the right", "Kinetic friction, to the right", "The weight of crate A, vertically down"
                },
                Rights = new[] { 0, 1, 2, 3, 4 },
                Why = "A string can only pull, so it pulls B towards A: down and to the left. The other forces are the weight, the normal force, friction against the motion, and the applied force.",
                Slips =
                {
                    new Slip { Option = 5, Code = "tension-direction", Help = "That is how the string pulls on A. A string pulls each body towards itself. Which way does it lead from B?" },
                    new Slip { Option = 6, Code = "friction-with-motion", Help = "Kinetic friction opposes the motion. Which way does B slide?" },
                    new Slip { Option = 7, Code = "weight-of-other-body", Help = "The weight of A acts on A. Only the string joins A to B." }
                },
                Show = Freeze(() => Break * 0.5, "Crate B is pulled apart. A force acts at each yellow mark, and the floor exerts two. Look at the way in which the string leaves the crate.", () => { Cut(false); See(2); }),
                Prove = Freeze(() => Break * 0.5, "Five forces act on B. Now look at crate A alone: there the same string pulls up and to the right.", () => { Cut(false); See(2); })
            });
            Questions.Add(friction = new Question
            {
                Number = "1.3.1", Concept = "Friction from the second law", Marks = 5, Unit = "N", Ask = "Apply Newton's second law to each crate separately, and calculate the magnitude of the frictional force on crate B.",
                Answer = () => fb,
                Slips =
                {
                    new Slip { Code = "left-out-tension", Value = () => force - mb * a, Help = "The string pulls B backwards. Find the horizontal component of the tension from crate A first." },
                    new Slip { Code = "constant-velocity", Value = () => force - fa, Help = "The crates accelerate, so the net force on each one is not zero." },
                    new Slip { Code = "tension-sign", Value = () => force + pullX - mb * a, Help = "On B, the string pulls to the left. Check the sign of the tension." }
                },
                Working = () => new[]
                {
                    "Right is positive. For A: T<sub>x</sub> − f = ma", $"T<sub>x</sub> − {Num(fa)} = ({Num(ma)})({Num(a)}), so T<sub>x</sub> = {Num(pullX)} N", "For B: F − T<sub>x</sub> − f = ma",
                    $"{Num(force)} − {Num(pullX)} − f = ({Num(mb)})({Num(a)})", $"f = {Num(fb)} N"
                },
                Show = Freeze(() => Break * 0.5, "Start with crate A. Only two of the forces on A have a horizontal part. You know the mass, the acceleration and one of these forces.", () => { Cut(false); See(1, 1); }),
                Prove = Freeze(() => Break * 0.5, "The net force on B points to the right. It is the mass of B times the acceleration.", () => { Cut(false); See(2, 1); })
            });
            Questions.Add(slope = new Question
            {
                Number = "1.3.2", Concept = "Angle of the string", Marks = 5, Unit = "°", WithinAmount = 0.7, Ask = "Calculate the angle θ between the string and the horizontal.",
                Answer = () => theta,
                Slips =
                {
                    new Slip { Code = "upside-down", Value = () => 90 - theta, Help = "tan θ is the vertical component divided by the horizontal component." },
                    new Slip { Code = "normal-for-component", Value = () => Deg(Math.Atan2(fa / mu, pullX)), Help = "You used the normal force. The vertical part of the tension is the weight less the normal force." }
                },
                Working = () => new[]
                {
                    $"For A: f<sub>k</sub> = μ<sub>k</sub>N, so {Num(fa)} = {Num(mu)}N and N = {Num(fa / mu)} N", "Vertical forces on A: N + T<sub>y</sub> = mg", $"T<sub>y</sub> = ({Num(ma)})(9,8) − {Num(fa / mu)} = {Num(pullY)} N",
                    $"tan θ = T<sub>y</sub>/T<sub>x</sub> = {Num(pullY)}/{Num(pullX)}", $"θ = {Num(theta)}°"
                },
                Show = Freeze(() => Break * 0.5, "Look at the vertical forces on crate A. The string also pulls it up a little. How large is the normal force on A?", () => { Cut(false); See(1, 1); }),
                Prove = Freeze(() => Break * 0.5, "N and T sin θ together balance the weight of A. The two parts of T give the angle.", () => { Cut(false); See(1, 1); })
            });
            Questions.Add(broken = new Question
            {
                Number = "1.4", Concept = "Friction when the string breaks", Marks = 3, Ask = "The string breaks while the crates move. How does the kinetic frictional force on crate A now compare with its value before? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Greater: the normal force on A increases, and friction is directly proportional to the normal force", "Smaller: nothing pulls crate A forward any more",
                    "Equal: the mass of A and the surfaces stay the same", "Greater: crate A slows down, and friction is larger at lower speeds"
                },
                Why = "The string pulled A upwards a little. Without it the floor must carry the whole weight of A, so N increases, and f<sub>k</sub> = μ<sub>k</sub>N also increases.",
                Slips =
                {
                    new Slip { Option = 1, Code = "friction-needs-pull", Help = "Kinetic friction depends on the coefficient and the normal force, not on the pull." },
                    new Slip { Option = 2, Code = "normal-is-weight", Help = "Look at the direction of the string. Did it carry a part of the weight of A?" },
                    new Slip { Option = 3, Code = "friction-and-speed", Help = "Kinetic friction does not depend on the speed. Which other force on A changes?" }
                },
                Show = () => { Cut(true); See(0); Run(() => Break * 0.6, () => End, "The string breaks. It pulled A forward, and also a little in another direction. Which one?")(); },
                Prove = () => { Cut(true); See(1); Freeze(() => Break + StopA * 0.4, "Crate A after the string broke: N is now as long as w, and f is larger than before.")(); }
            });
        }
    }
}
