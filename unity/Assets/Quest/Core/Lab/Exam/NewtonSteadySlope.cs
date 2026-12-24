using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A crate that slides down a ramp at constant velocity: first held back by a force, then on a flatter ramp without it. 1 unit is 20 cm.</summary>
    public class NewtonSteadySlope : NewtonProblem
    {
        const double Metre = 5, StartAt = 11.6, EndAt = 2.2, Speed = 0.6, Every = 0.4; const int Marks = 12;
        double mass, steep, flat, friction, mu;             // kg, degrees, degrees, N, –
        bool pulled = true;                                 // force F acts, and the ramp is at the first angle
        double Slope => pulled ? steep : tilt.Value;
        double Force => mass * G * Sin(steep) - friction;
        double Friction(double degrees) => mu * mass * G * Cos(degrees);
        double Acceleration => pulled || Math.Abs(tilt.Value - flat) < 0.01 ? 0 : G * (Sin(tilt.Value) - mu * Cos(tilt.Value));
        double Rest => Acceleration < 0 ? Speed / -Acceleration : double.MaxValue;
        double Gone(double t) { t = Math.Min(t, Rest); return (Speed * t + Acceleration * t * t / 2) * Metre; }
        double Fast(double t) => t >= Rest ? 0 : Speed + Acceleration * t;
        double Last { get { double far = (StartAt - EndAt) / Metre, a = Acceleration; return Math.Abs(a) < 1e-9 ? far / Speed : a > 0 ? (Math.Sqrt(Speed * Speed + 2 * a * far) - Speed) / a : Math.Min(Rest + 0.3, 3.4); } }

        LabChoice stage; LabSlider tilt; NewtonSlope ramp; Prop box; VectorArrow v; Sign vName; Shape[] marks; double shown;
        Question diagram, force, coefficient, angle;

        public override string Id => "exam-newton-steady-slope";
        public override string Title => "Down the ramp at constant velocity";
        public override string Aim => "A crate slides down a rough ramp without getting faster. Use this to find a force, a coefficient of friction and an angle.";
        public override string[] Problem => new[]
        {
            $"A crate of mass {Num(mass)} kg slides DOWN a rough ramp. The ramp makes an angle of {Num(steep)}° with the horizontal. A rope, parallel to the ramp, holds the crate back with a constant force F, so that it moves at CONSTANT VELOCITY.",
            $"The kinetic frictional force on the crate is {Num(friction)} N.",
            "The rope is then removed. The ramp is lowered to a smaller angle θ. At this angle the crate, once it is moving, again slides down the ramp at constant velocity.",
            "Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 2", "NSC November 2021 P1, question 2", "NSC November 2017 P1, question 2.1", "NSC February/March 2017 P1, question 2" };
        public override string Model => "The coefficient of kinetic friction is the same everywhere on the ramp and at every speed. A small push starts the crate.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "w<sub>∥</sub> = mg sin θ, w<sub>⊥</sub> = mg cos θ", "f<sub>k</sub> = μ<sub>k</sub>N", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            mass = 6 + 2 * Random.Next(0, 6); steep = new[] { 30, 35, 40 }[Random.Next(3)]; flat = 15 + Random.Next(0, 8); mu = Math.Tan(flat * Math.PI / 180); friction = Given(Friction(steep));
            Scene.Room = "NewtonHall"; Camera(6.1, 4.3, 23.5, -6, 7); ArrowScale = 2.6 / (mass * G);
            ramp = new NewtonSlope(Scene, new V3(0, 0.4, 0)); ramp.Ramp.Tap = "stage"; box = Scene.Add("NewtonCrateBig");
            Scene.Display(box, "Face", 0.5, "0F2A3F").Text = Num(mass) + " kg"; v = new VectorArrow(Scene, "334155", 0.055); vName = Note("v", 0, 0, 0, 0.5, "334155");
            marks = Enumerable.Range(0, Marks).Select(i => { var m = Scene.Shape("FACC15", 1, true); m.Tube(new[] { new V3(0, -0.16, 0), new V3(0, 0.16, 0) }, 0.06, 6); return m; }).ToArray();

            Pull(new NewtonBody
            {
                Name = "Crate", Prop = box, Middle = new V3(0, 0.8, 0), Depth = 1.4, Closed = () => diagram.Closed, NetKnown = () => force.Closed, Slope = () => ramp.Angle, SlopeText = () => pulled || angle.Closed ? Num(Slope) + "°" : "θ", Quiet = () => !pulled, NetAt = new V3(2.4, -2.9, 0),
                Touches =
                {
                    new NewtonTouch { Name = "ramp", From = new V3(-0.95, -0.04, 0), To = new V3(0.95, -0.04, 0), Label = new V3(0.25, -0.45, 0) },
                    new NewtonTouch { Name = "rope", From = new V3(1.12, 0.6, 0), To = new V3(1.12, 0.6, 0), Label = new V3(0.6, -0.4, 0), Leaves = () => ramp.Up, Given = true }
                },
                Forces =
                {
                    new NewtonForce { Name = "w", Now = () => new V3(0, -mass * G, 0), At = new V3(0, 0.8, 0), Known = () => force.Closed, Along = "w∥", Across = "w⊥", PartsKnown = () => pulled ? force.Closed : angle.Closed },
                    NewtonTablePulley.Known(NewtonForce.Normal(() => ramp.Out * (mass * G * Cos(ramp.Angle))), 0, 1.6, () => pulled ? coefficient.Closed : angle.Closed),
                    NewtonTablePulley.Known(NewtonForce.Friction("f", () => ramp.Up * (Now >= Rest ? mass * G * Sin(ramp.Angle) : Friction(ramp.Angle))), 0.95, 0.08, () => pulled || angle.Closed),
                    new NewtonForce { Name = "F", Colour = "059669", Ink = "047857", Now = () => ramp.Up * Force, At = new V3(1.12, 0.6, 0), Given = true, Unknown = () => !force.Closed, Acts = () => pulled }
                }
            });
            Ask();
            stage = Choice("stage", "The ramp", new[] { "Steep, with the rope", "Flatter, without the rope" }, () => { pulled = stage.Index == 0; tilt.Value = flat; Restart(pulled ? "The rope holds the crate back. Press Play and watch the yellow marks." : "The rope is gone and the ramp is flatter. Press Play and watch the yellow marks."); });
            tilt = Slider("tilt", "Angle of the ramp", 5, 40, 1, flat, "", () => Restart(Math.Abs(tilt.Value - flat) < 0.01 ? "This is the angle for constant velocity. Press Play." : "Press Play. Does the crate get faster, or slower?"));
            tilt.Format = x => Num(x) + "°"; tilt.Visible = () => !pulled && angle.Closed; stage.Visible = () => SeesWhole;
            Read("Speed", () => Num(Fast(Now)) + " m·s⁻¹");
            Timeline(Last, 0.7);
            Message = "Press Play. A yellow mark is left on the ramp after every 0,4 s. What do the spaces between them tell you?";
        }

        void Restart(string say) { SetEnd(Last); Freeze(() => 0, say)(); }
        /// <summary>Puts the ramp at an angle, with or without the rope.</summary>
        void Put(bool rope, double degrees) { pulled = rope; stage.Index = rope ? 0 : 1; tilt.Value = degrees; SetEnd(Last); }

        protected override void Place(double dt)
        {
            shown = dt == 0 || Math.Abs(shown - Slope) < 0.05 ? Slope : Ease(shown, Slope, 6, dt);
            ramp.Tilt(shown, !SeesWhole ? "" : pulled || angle.Closed ? Num(Slope) + "°" : "θ");
            double s = StartAt - Gone(Now), speed = Fast(Now); box.At = ramp.On(s); box.Turn = new V3(0, 0, ramp.Angle);
            for (int i = 0; i < Marks; i++) { double at = StartAt - Gone(i * Every); marks[i].Visible = SeesWhole && i * Every <= Now + 1e-6 && i * Every < Rest && at > 0.3; marks[i].At = ramp.Ramp.Place(new V3(at, -0.02, -1.28)); marks[i].Turn = box.Turn; }
            v.Show(ramp.On(s) + ramp.Out * 2.6, ramp.Up * (-speed * 1.6), SeesWhole); vName.Visible = v.Shape.Visible; vName.At = ramp.On(s - speed * 0.8) + ramp.Out * 3.1;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Newton's first law", Marks = 2, Ask = "Which statement is Newton's first law of motion?",
                Options = new[]
                {
                    "An object continues in a state of rest or uniform velocity, unless it is acted upon by a non-zero net force", "An object continues to move only while a net force acts on it",
                    "An object continues in a state of rest or uniform velocity, unless any force acts on it", "The net force on an object is zero only when the object is at rest"
                },
                Why = "The key words are: rest or motion at constant velocity, unless a NON-ZERO NET (or resultant) force acts on it.",
                Slips =
                {
                    new Slip { Option = 1, Code = "motion-needs-force", Help = "The crate moves at constant velocity. Is there a net force on it?" },
                    new Slip { Option = 2, Code = "force-for-net-force", Help = "Four forces act on this crate, and its velocity stays constant. What must their sum be?" },
                    new Slip { Option = 3, Code = "zero-net-only-at-rest", Help = "The law also describes an object that moves at constant velocity." }
                },
                Show = Run(() => 0, () => End, "Forces act on the crate, but the yellow marks are equally far apart.", () => { Put(true, flat); See(0); })
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.2", Concept = "Free-body diagram of a crate moving down a slope", Marks = 4, Ask = "The rope still holds the crate back. Draw a labelled free-body diagram for the crate on paper. Then choose every force that acts ON the crate.",
                Options = new[]
                {
                    "Weight, vertically down", "Normal force, perpendicular to the ramp and away from it", "Kinetic friction, parallel to the ramp and UP it", "Force F, parallel to the ramp and UP it",
                    "Kinetic friction, parallel to the ramp and DOWN it", "A force of motion, parallel to the ramp and DOWN it", "Normal force, vertically up"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "The crate moves down the ramp, so friction acts up the ramp. Nothing pushes the crate down the ramp: the weight does this with its parallel component.",
                Slips =
                {
                    new Slip { Option = 4, Code = "friction-with-motion", Help = "Kinetic friction opposes the motion. Which way does this crate move?" },
                    new Slip { Option = 5, Code = "force-of-motion", Help = "Which object would exert this force? Motion is not a force." },
                    new Slip { Option = 6, Code = "normal-vertical", Help = "Normal means perpendicular to the surface. This surface slopes." }
                },
                Show = Freeze(() => Last * 0.4, "The crate is pulled apart. A force acts at each yellow mark, and the ramp exerts two. One more force acts without touching.", () => { Put(true, flat); See(1); }),
                Prove = Freeze(() => Last * 0.4, "Four forces act on the crate. Both F and f point up the ramp.", () => { Put(true, flat); See(1); })
            });
            Questions.Add(force = new Question
            {
                Number = "1.3", Concept = "Force at constant velocity on a slope", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of force F.",
                Answer = () => Force,
                Slips =
                {
                    new Slip { Code = "friction-sign", Value = () => mass * G * Sin(steep) + friction, Help = "The crate moves down, so friction acts up the ramp and helps F." },
                    new Slip { Code = "sin-cos-swapped", Value = () => mass * G * Cos(steep) - friction, Help = "You need the component of the weight parallel to the ramp. Check sin and cos." },
                    new Slip { Code = "left-out-friction", Value = () => mass * G * Sin(steep), Help = "Friction also acts parallel to the ramp." }
                },
                Working = () => new[] { "Constant velocity: F<sub>net</sub> = 0", "mg sin θ − f<sub>k</sub> − F = 0", $"({Num(mass)})(9,8) sin {Num(steep)}° − {Num(friction)} − F = 0", $"F = {Num(Force)} N" },
                Show = Freeze(() => Last * 0.4, "The velocity is constant. What does this tell you about the forces up the ramp and down the ramp?", () => { Put(true, flat); See(1, 1); }),
                Prove = Freeze(() => Last * 0.4, "F and f together are as long as w∥. The net force is zero.", () => { Put(true, flat); See(1, 1); })
            });
            Questions.Add(coefficient = new Question
            {
                Number = "1.4", Concept = "Coefficient of kinetic friction", Marks = 3, Unit = "", WithinAmount = 0.006, Ask = "Calculate the coefficient of kinetic friction between the crate and the ramp.",
                Answer = () => friction / (mass * G * Cos(steep)),
                Slips =
                {
                    new Slip { Code = "normal-is-weight", Value = () => friction / (mass * G), Help = "On a slope, the normal force is smaller than the weight." },
                    new Slip { Code = "sin-cos-swapped", Value = () => friction / (mass * G * Sin(steep)), Help = "The normal force balances the component of the weight perpendicular to the ramp." }
                },
                Working = () => new[] { "N = mg cos θ, and f<sub>k</sub> = μ<sub>k</sub>N", $"{Num(friction)} = μ<sub>k</sub>({Num(mass)})(9,8) cos {Num(steep)}°", $"μ<sub>k</sub> = {Num(friction / (mass * G * Cos(steep)))}" },
                Show = Freeze(() => Last * 0.4, "Look at the forces perpendicular to the ramp. Which arrow is as long as N?", () => { Put(true, flat); See(1, 1); }),
                Prove = Freeze(() => Last * 0.4, "N is as long as w⊥. Divide f by N to find the coefficient.", () => { Put(true, flat); See(1, 1); })
            });
            Questions.Add(new Question
            {
                Number = "1.5.1", Concept = "Why the coefficient equals tan θ", Marks = 3, Ask = "The rope is gone and the ramp is at the angle θ. Prove on paper that μ<sub>k</sub> = sin θ/cos θ. Then choose the step that your proof needs.",
                Options = new[]
                {
                    "mg sin θ = μ<sub>k</sub>mg cos θ, because the net force along the ramp is zero", "mg cos θ = μ<sub>k</sub>mg sin θ, because the net force along the ramp is zero",
                    "mg sin θ = μ<sub>k</sub>mg, because the normal force equals the weight", "mg sin θ > μ<sub>k</sub>mg cos θ, because the crate moves down the ramp"
                },
                Why = "At constant velocity F<sub>net</sub> = 0, so mg sin θ − f<sub>k</sub> = 0. With f<sub>k</sub> = μ<sub>k</sub>mg cos θ, the mass and g cancel: μ<sub>k</sub> = sin θ/cos θ.",
                Slips =
                {
                    new Slip { Option = 1, Code = "sin-cos-swapped", Help = "Which component of the weight is parallel to the ramp?" },
                    new Slip { Option = 2, Code = "normal-is-weight", Help = "On a slope, the normal force is smaller than the weight." },
                    new Slip { Option = 3, Code = "motion-needs-force", Help = "The crate moves, but its velocity is constant. What is the net force?" }
                },
                Show = Run(() => 0, () => End, "No rope pulls the crate now. The yellow marks are again equally far apart. What must the net force be?", () => { Put(false, flat); See(0); }),
                Prove = Freeze(() => Last * 0.4, "Only two forces act along the ramp now: w∥ and f. They are equally long.", () => { Put(false, flat); See(1, 1); })
            });
            Questions.Add(angle = new Question
            {
                Number = "1.5.2", Concept = "Angle for constant velocity", Marks = 2, Unit = "°", WithinAmount = 0.6, Ask = "Calculate the angle θ.",
                Answer = () => flat,
                Slips = { new Slip { Code = "upside-down", Value = () => 90 - flat, Help = "tan θ is sin θ divided by cos θ." } },
                Working = () => new[] { "tan θ = sin θ/cos θ = μ<sub>k</sub>", $"tan θ = {Num(mu)}", $"θ = {Num(flat)}°" },
                Show = Freeze(() => 0, "Use the coefficient from question 1.4. The crate and the ramp are the same.", () => { Put(false, flat); See(0); }),
                Prove = Run(() => 0, () => End, "At this angle the velocity stays constant. Move the slider to try other angles.", () => { Put(false, flat); See(0); })
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Motion on a steeper slope", Marks = 2, Ask = "The ramp is now made a little steeper than θ, without the rope. The crate is again pushed to start it. Which statement describes its motion?",
                Options = new[]
                {
                    "Its velocity increases: the parallel component of the weight increases and friction decreases", "Its velocity stays constant: the coefficient of friction does not change",
                    "Its velocity stays constant: friction increases as much as the parallel component of the weight", "Its velocity decreases: friction increases on a steeper ramp"
                },
                Why = "On a steeper ramp mg sin θ is larger, and f<sub>k</sub> = μ<sub>k</sub>mg cos θ is smaller. The net force is down the ramp, so the crate accelerates.",
                Slips =
                {
                    new Slip { Option = 1, Code = "coefficient-for-friction", Help = "The coefficient stays the same. Do the normal force and the parallel component also stay the same?" },
                    new Slip { Option = 2, Code = "friction-balances", Help = "Kinetic friction depends on the normal force. What happens to the normal force on a steeper ramp?" },
                    new Slip { Option = 3, Code = "sin-for-cos", Help = "Friction is μ<sub>k</sub>mg cos θ. What happens to cos θ when the angle increases?" }
                },
                Show = Freeze(() => 0, "The ramp is steeper than before. Think about the two components of the weight. Which one grows?", () => { Put(false, flat + 6); See(0); }),
                Prove = Run(() => 0, () => End, "The spaces between the marks grow: the crate gets faster. Choose Crate alone to see the net force.", () => { Put(false, flat + 6); See(0); })
            });
        }
    }
}
