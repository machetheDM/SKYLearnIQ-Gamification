using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A ramp in the loading yard, hinged at its lower end, with a strut that holds it at any angle. 1 unit is 20 cm.</summary>
    class NewtonSlope
    {
        public readonly Prop Ramp, Strut; readonly NewtonArc arc; readonly V3 hinge;
        public double Angle { get; private set; }
        public NewtonSlope(Scene scene, V3 hinge) { this.hinge = hinge; Ramp = scene.Add("NewtonRamp", hinge.X, hinge.Y); Strut = scene.Add("NewtonStrut"); arc = new NewtonArc(scene, 0.5); }
        /// <summary>Tilts the ramp, and shows its angle when text is not empty.</summary>
        public void Tilt(double degrees, string text)
        {
            Angle = degrees; Ramp.Turn = new V3(0, 0, degrees); var head = Ramp.Anchor("Prop");
            Strut.At = new V3(head.X, 0, 0); Strut["Head"].Move = new V3(0, head.Y, 0); Strut["Post"].Move = new V3(0, 0.14, 0); Strut["Post"].Scale = new V3(1, Math.Max(0.05, head.Y - 0.14), 1);
            if (text == "") arc.Hide(); else arc.Show(hinge + new V3(0, 0, -1.4), 0, degrees, 2.6, text, 0.5);
        }
        /// <summary>A point on the surface, by its distance up the ramp in units.</summary>
        public V3 On(double along) => Ramp.Place(new V3(along, 0, 0));
        public V3 Up => NewtonProblem.Way(Angle);
        public V3 Out => NewtonProblem.Way(Angle + 90);
    }

    /// <summary>Two joined crates that are pulled up a rough ramp.</summary>
    public class NewtonRampPair : NewtonProblem
    {
        const double Metre = 5, Travel = 0.6, Gap = 1.5, StartA = 1.6;
        double ma, mb, angle, a, mu, fa, fb;
        double Tension => ma * a + fa + ma * G * Sin(angle);
        double Force => mb * a + Tension + fb + mb * G * Sin(angle);
        double Last => Math.Sqrt(2 * Travel / a);
        bool Set => Math.Abs(tilt.Value - angle) < 0.01;    // the ramp is at the angle of the problem
        double FrictionA => Set ? fa : mu * ma * G * Cos(tilt.Value);

        LabSlider tilt; NewtonSlope ramp; Prop low, high; NewtonString cord; VectorArrow v; Sign vName;
        Question diagram, tension, force, less;

        public override string Id => "exam-newton-ramp-pair";
        public override string Title => "Two crates pulled up a loading ramp";
        public override string Aim => "A force pulls two joined crates up a rough ramp. Find the tension and the force, and lower the ramp to see what friction does.";
        public override string[] Problem => new[]
        {
            $"Crates A and B, of masses {Num(ma)} kg and {Num(mb)} kg, are on a rough ramp at the yard of a warehouse. The ramp makes an angle of {Num(angle)}° with the horizontal. A light inextensible string joins the crates.",
            $"A constant force F, parallel to the ramp, pulls crate B. Both crates accelerate UP the ramp at {Num(a)} m·s⁻².",
            $"The kinetic frictional forces on crates A and B are {Num(fa)} N and {Num(fb)} N respectively. Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 2", "NSC November 2019 P1, question 2", "NSC February/March 2015 P1, question 2" };
        public override string Model => "The string has no mass and does not stretch. Both crates have the same coefficient of kinetic friction. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "w<sub>∥</sub> = mg sin θ, w<sub>⊥</sub> = mg cos θ", "f<sub>k</sub> = μ<sub>k</sub>N", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            ma = 3 + Random.Next(0, 3); mb = ma + 2 + Random.Next(0, 4); angle = new[] { 25, 30, 35 }[Random.Next(3)]; a = 1 + 0.25 * Random.Next(0, 5); mu = new[] { 0.2, 0.25, 0.3 }[Random.Next(3)];
            fa = Given(mu * ma * G * Cos(angle)); fb = Given(mu * mb * G * Cos(angle));
            Scene.Room = "NewtonYard"; Camera(6.3, 4.4, 23.5, 6, 6); ArrowScale = 0.024;
            ramp = new NewtonSlope(Scene, new V3(0, 0.4, 0)); ramp.Ramp.Tap = "tilt"; low = Scene.Add("NewtonCrate"); high = Scene.Add("NewtonCrateBig"); cord = new NewtonString(Scene);
            Scene.Display(low, "Face", 0.4, "3B2508").Text = $"A: {Num(ma)} kg"; Scene.Display(high, "Face", 0.42, "0F2A3F").Text = $"B: {Num(mb)} kg";
            v = new VectorArrow(Scene, "334155", 0.055); vName = Note("v", 0, 0, 0, 0.5, "334155");
            Func<V3> down = () => ramp.Up * -1;

            Pull(new NewtonBody
            {
                Name = "Crate A", Prop = low, Middle = new V3(0, 0.6, 0), Closed = () => diagram.Closed && (Set || less.Closed), NetKnown = () => tension.Closed && Set, Quiet = () => true, Slope = () => ramp.Angle, NetAt = new V3(2.4, -2.9, 0),
                Touches =
                {
                    new NewtonTouch { Name = "ramp", From = new V3(-0.8, -0.04, 0), To = new V3(0.8, -0.04, 0), Label = new V3(0.25, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(0.97, 0.6, 0), To = new V3(0.97, 0.6, 0), Label = new V3(-0.2, 0.6, 0), Leaves = () => ramp.Up }
                },
                Forces =
                {
                    new NewtonForce { Name = "w", Now = () => new V3(0, -ma * G, 0), At = new V3(0, 0.6, 0), Known = () => tension.Closed, Along = "w∥", Across = "w⊥", PartsKnown = () => tension.Closed },
                    NewtonTablePulley.Known(NewtonForce.Normal(() => ramp.Out * (ma * G * Cos(ramp.Angle))), 0, 1.2, () => tension.Closed),
                    NewtonTablePulley.Known(NewtonForce.Friction("f", () => down() * FrictionA), -0.8, 0.08, () => true),
                    new NewtonForce { Name = "T", Colour = "EA580C", Ink = "C2410C", Now = () => ramp.Up * Tension, At = new V3(0.97, 0.6, 0), Known = () => tension.Closed, Acts = () => Set }
                }
            });
            Pull(new NewtonBody
            {
                Name = "Crate B", Prop = high, Middle = new V3(0, 0.8, 0), Depth = 1.4, Closed = () => tension.Closed && Set, NetKnown = () => force.Closed && Set, Quiet = () => true, Slope = () => ramp.Angle, NetAt = new V3(2.4, -2.9, 0),
                Touches =
                {
                    new NewtonTouch { Name = "ramp", From = new V3(-0.95, -0.04, 0), To = new V3(0.95, -0.04, 0), Label = new V3(0.25, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(-1.12, 0.6, 0), To = new V3(-1.12, 0.6, 0), Label = new V3(-0.8, 0.35, 0), Leaves = down },
                    new NewtonTouch { Name = "pull F", From = new V3(1.12, 0.6, 0), To = new V3(1.12, 0.6, 0), Label = new V3(0.6, -0.4, 0), Leaves = () => ramp.Up, Given = true }
                },
                Forces =
                {
                    new NewtonForce { Name = "w", Now = () => new V3(0, -mb * G, 0), At = new V3(0, 0.8, 0), Known = () => force.Closed, Along = "w∥", Across = "w⊥", PartsKnown = () => force.Closed },
                    NewtonTablePulley.Known(NewtonForce.Normal(() => ramp.Out * (mb * G * Cos(ramp.Angle))), 0, 1.6, () => force.Closed),
                    NewtonTablePulley.Known(NewtonForce.Friction("f", () => down() * fb), -0.95, 0.08, () => true),
                    new NewtonForce { Name = "T", Colour = "EA580C", Ink = "C2410C", Now = () => down() * Tension, At = new V3(-1.12, 0.6, 0), Known = () => tension.Closed },
                    new NewtonForce { Name = "F", Colour = "059669", Ink = "047857", Now = () => ramp.Up * Force, At = new V3(1.12, 0.6, 0), Given = true, Unknown = () => !force.Closed, Acts = () => Set }
                }
            });
            Ask();
            Timeline(Last, 0.45);
            tilt = Slider("tilt", "Angle of the ramp", 5, 40, 5, angle, "", () => { Freeze(() => 0, Set ? "The ramp is at the angle of the problem again. Press Play." : $"The ramp is at {Num(tilt.Value)}°. The crates are held at rest here. Set {Num(angle)}° to see them move.")(); });
            tilt.Format = x => Num(x) + "°"; tilt.Visible = () => Now <= 0 || !Set || !SeesWhole;
            foreach (var c in Controls) if (c.Id == "play" || c.Id == "pace" || c.Id == "time") c.Visible = () => Set;
            Message = "Press Play. Then choose crate A alone, and find what touches it.";
        }

        void At(double degrees) => tilt.Value = degrees;

        protected override void Place(double dt)
        {
            ramp.Tilt(Math.Abs(shown - tilt.Value) < 0.05 || dt == 0 ? shown = tilt.Value : shown = Ease(shown, tilt.Value, 6, dt), SeesWhole ? Num(tilt.Value) + "°" : "");
            double s = StartA + (Set ? a * Now * Now / 2 * Metre : 0); var turn = new V3(0, 0, ramp.Angle);
            low.At = ramp.On(s); low.Turn = turn; high.At = ramp.On(s + 0.97 + Gap + 1.12); high.Turn = turn;
            cord.Through(low.Anchor("Right"), high.Anchor("Left"));
            double speed = a * Now; v.Show(ramp.On(s + 2.2) + ramp.Out * 2.9, ramp.Up * (speed * 1.4), SeesWhole && !diagram.Closed); vName.Visible = v.Shape.Visible; vName.At = ramp.On(s + 2.2 + speed * 0.7) + ramp.Out * 3.4;
        }
        double shown;

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Newton's third law", Marks = 2, Ask = "Which statement is Newton's third law of motion?",
                Options = new[]
                {
                    "When object A exerts a force on object B, object B simultaneously exerts a force of equal magnitude on object A, but in the opposite direction", "When two forces act on an object, they are equal in magnitude and opposite in direction",
                    "When object A exerts a force on object B, object B exerts a smaller force on object A, in the opposite direction", "Every force is followed a moment later by an equal force in the same direction"
                },
                Why = "The two forces act at the same time and on two DIFFERENT objects. They are equal in magnitude and opposite in direction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "pair-on-one-body", Help = "The two forces of a pair never act on the same object." },
                    new Slip { Option = 2, Code = "unequal-pair", Help = "The two forces of a pair always have the same magnitude, even if the masses differ." },
                    new Slip { Option = 3, Code = "pair-in-time", Help = "The two forces act at the same time. What about their directions?" }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Action–reaction pair", Marks = 2, Ask = "The string pulls crate A up the ramp. Which force is the reaction to this force?",
                Options = new[] { "The force of crate A on the string, down the ramp", "The kinetic friction on crate A, down the ramp", "The force of the string on crate B, down the ramp", "The component of the weight of crate A, down the ramp" },
                Why = "Swap the two objects: string on crate A becomes crate A on string. The direction turns around.",
                Slips =
                {
                    new Slip { Option = 1, Code = "pair-on-one-body", Help = "Friction also acts on crate A. The reaction must act on the other object." },
                    new Slip { Option = 2, Code = "pair-third-body", Help = "Only two objects belong to a pair: the string and crate A." },
                    new Slip { Option = 3, Code = "pair-on-one-body", Help = "The weight also acts on crate A. The reaction must act on the other object." }
                },
                Show = Freeze(() => 0, "Look at the place where the string is tied to crate A. Name the two objects that touch there.", () => { At(angle); See(1); })
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.3", Concept = "Free-body diagram on a slope", Marks = 4, Ask = "Draw a labelled free-body diagram for crate A on paper. Then choose every force that acts ON crate A.",
                Options = new[]
                {
                    "Weight, vertically down", "Normal force, perpendicular to the ramp and away from it", "Kinetic friction, parallel to the ramp and down it", "Tension, parallel to the ramp and up it",
                    "Force F, parallel to the ramp and up it", "Normal force, vertically up", "Kinetic friction, parallel to the ramp and up it", "Weight, perpendicular to the ramp and into it"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "The weight always points to the centre of the Earth: vertically down. The normal force is perpendicular to the surface. Friction opposes the motion up the ramp, and the string pulls up the ramp.",
                Slips =
                {
                    new Slip { Option = 4, Code = "force-on-other-body", Help = "F acts on crate B. Only the string pulls crate A." },
                    new Slip { Option = 5, Code = "normal-vertical", Help = "Normal means perpendicular to the surface. This surface slopes." },
                    new Slip { Option = 6, Code = "friction-with-motion", Help = "Friction opposes the motion of the crate. Which way does crate A move?" },
                    new Slip { Option = 7, Code = "weight-tilted", Help = "The ramp does not change the direction of the Earth's pull." }
                },
                Show = Freeze(() => Last * 0.5, "Crate A is pulled apart. A force acts at each yellow mark, and the ramp exerts two. One more force acts without touching.", () => { At(angle); See(1); }),
                Prove = Freeze(() => Last * 0.5, "Four forces act on crate A. Choose As on paper to see the drawing that earns the marks.", () => { At(angle); See(1); })
            });
            Questions.Add(tension = new Question
            {
                Number = "1.4.1", Concept = "Tension on a slope", Marks = 4, Unit = "N", Ask = "Calculate the magnitude of the tension in the string.",
                Answer = () => Tension,
                Slips =
                {
                    new Slip { Code = "left-out-weight", Value = () => ma * a + fa, Help = "A component of the weight also pulls the crate down the ramp." },
                    new Slip { Code = "sin-cos-swapped", Value = () => ma * a + fa + ma * G * Cos(angle), Help = "You need the component of the weight parallel to the ramp. Check sin and cos." },
                    new Slip { Code = "constant-velocity", Value = () => fa + ma * G * Sin(angle), Help = "The crate accelerates, so the net force on it is not zero." }
                },
                Working = () => new[] { "Up the ramp is positive. For A: T − f<sub>k</sub> − mg sin θ = ma", $"T − {Num(fa)} − ({Num(ma)})(9,8) sin {Num(angle)}° = ({Num(ma)})({Num(a)})", $"T = {Num(Tension)} N" },
                Show = Freeze(() => Last * 0.5, "Compare the forces along the ramp. Which of them pull crate A back? Components splits the weight into two parts.", () => { At(angle); See(1, 1); }),
                Prove = Freeze(() => Last * 0.5, "T is longer than f and w∥ together. The difference is the net force.", () => { At(angle); See(1, 1); })
            });
            Questions.Add(force = new Question
            {
                Number = "1.4.2", Concept = "Force on the front crate", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of force F.",
                Answer = () => Force,
                Slips =
                {
                    new Slip { Code = "left-out-tension", Value = () => Force - Tension, Help = "The string pulls crate B down the ramp. Add the tension to the forces on B." },
                    new Slip { Code = "left-out-friction", Value = () => Force - fb, Help = "Friction acts on crate B too." },
                    new Slip { Code = "constant-velocity", Value = () => Force - mb * a, Help = "Crate B accelerates, so the net force on it is not zero." }
                },
                Working = () => new[] { "For B: F − T − f<sub>k</sub> − mg sin θ = ma", $"F − {Num(Tension)} − {Num(fb)} − ({Num(mb)})(9,8) sin {Num(angle)}° = ({Num(mb)})({Num(a)})", $"F = {Num(Force)} N" },
                Show = Freeze(() => Last * 0.5, "Now pull crate B apart. How many forces pull it down the ramp?", () => { At(angle); See(2); }),
                Prove = Freeze(() => Last * 0.5, "Along the ramp, F is larger than T, f and w∥ together. The difference gives B its acceleration.", () => { At(angle); See(2, 1); })
            });
            Questions.Add(less = new Question
            {
                Number = "1.5", Concept = "Friction and the angle of a slope", Marks = 3, Ask = "The angle between the ramp and the horizontal is now decreased. How does the kinetic frictional force on crate A change? Choose the answer with the right reason.",
                Options = new[]
                {
                    "It increases: mg cos θ and the normal force increase, and friction is directly proportional to the normal force", "It decreases: the crate slides down less easily, so there is less friction",
                    "It remains the same: the mass of the crate and the surfaces do not change", "It increases: mg sin θ increases, and friction balances it"
                },
                Why = "N = mg cos θ. For a smaller angle cos θ is larger. The crate presses harder on the ramp, and f<sub>k</sub> = μ<sub>k</sub>N increases.",
                Slips =
                {
                    new Slip { Option = 1, Code = "friction-and-ease", Help = "Kinetic friction depends on the coefficient and the normal force. What happens to the normal force?" },
                    new Slip { Option = 2, Code = "normal-constant", Help = "The coefficient stays the same. But does the ramp still push with the same normal force?" },
                    new Slip { Option = 3, Code = "sin-for-cos", Help = "On a flatter ramp, does the component of the weight along the ramp become larger or smaller?" }
                },
                Show = () => { See(0); At(10); Freeze(() => 0, "The ramp is lower now. The weight stays the same. Which part of it does the ramp carry: the part along the ramp, or the part into the ramp?")(); },
                Prove = () => { See(1, 1); At(10); Freeze(() => 0, "Move the slider. When the ramp gets flatter, w⊥, N and f all grow.")(); }
            });
        }
    }
}
