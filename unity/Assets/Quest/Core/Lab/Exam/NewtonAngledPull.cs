using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A crate on a rough floor that a rope pulls at an angle, until it is on the point of moving. 1 unit is 20 cm.</summary>
    public class NewtonAngledPull : NewtonProblem
    {
        const double Metre = 5, Travel = 0.5, Drop = 0.8;   // kinetic friction is 0,8 of the maximum static friction
        double mass, force, friction, theta, mu;            // kg, N, N, degrees, –
        bool push;
        bool Set => Math.Abs(tilt.Value - Math.Round(theta)) < 0.01;    // the rope is at the angle of the problem
        double Angle => Set ? theta : tilt.Value;
        double Level => force * Cos(Angle);
        double Normal => mass * G + (push ? 1 : -1) * force * Sin(Angle);
        double Most => mu * Normal;
        bool Slips => Level > Most + 1e-6;
        double Friction => Slips ? Drop * Most : Level;
        double Acceleration => Slips ? (Level - Friction) / mass : 0;

        Prop box; NewtonString rope; NewtonForce pull; LabSlider tilt; LabChoice way; double shown;
        Question diagram, angle, coefficient, less, pushed;

        public override string Id => "exam-newton-angled-pull";
        public override string Title => "On the point of moving";
        public override string Aim => "A rope pulls a crate at an angle, and the crate only just stays at rest. Find the coefficient of static friction, and see how the angle changes it all.";
        public override string[] Problem => new[]
        {
            $"A crate of mass {Num(mass)} kg is at rest on a rough horizontal floor. A rope pulls it to the right with a constant force F of {Num(force)} N, at an angle θ above the horizontal.",
            $"The crate is ON THE POINT OF MOVING. The static frictional force on it is now {Num(friction)} N, which is the maximum static friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 2", "NSC May/June 2022 P1, question 2", "NSC May/June 2019 P1, question 2.1", "NSC May/June 2017 P1, question 2.1" };
        public override string Model => "The crate does not tip over. When it slides, kinetic friction is taken as 0,8 of the maximum static friction. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            // Below the angle with tan θ = μ, a lower rope never makes the crate slip, so the later questions have one answer.
            Until(() => mu > 0.5 && mu < 0.78 && theta > 17 && theta < Deg(Math.Atan(mu)) - 3 && Math.Abs(theta - Math.Round(theta)) < 0.3, () =>
            {
                mass = 6 + Random.Next(0, 7); double about = 18 + 9 * Random.NextDouble(), m = 0.52 + 0.24 * Random.NextDouble(); force = Math.Round(m * mass * G / (Cos(about) + m * Sin(about)));
                friction = Given(force * Cos(about), 1); theta = Deg(Math.Acos(Math.Min(1, friction / force))); mu = friction / (mass * G - force * Sin(theta));
            });
            Scene.Room = "NewtonHall"; Camera(0.3, 1.75, 17.5, 8, 7); ArrowScale = 2.1 / (mass * G);
            Scene.Add("NewtonFloor", 0, 0.12); box = Scene.Add("NewtonCrateBig"); rope = new NewtonString(Scene); Scene.Display(box, "Face", 0.5, "0F2A3F").Text = Num(mass) + " kg";
            pull = NewtonForce.Applied(() => Way(push ? -Angle : Angle) * force); pull.At = new V3(1.12, 0.6, 0); pull.Along = "F cos θ"; pull.Across = "F sin θ"; pull.PartsKnown = () => angle.Closed; pull.Angle = () => shown; pull.AngleText = Label;

            Pull(new NewtonBody
            {
                Name = "Crate", Prop = box, Middle = new V3(0, 0.75, 0), Depth = 1.4, Closed = () => diagram.Closed && (push ? pushed.Closed : Set || less.Closed), NetKnown = () => coefficient.Closed, Quiet = () => true,
                Touches =
                {
                    new NewtonTouch { Name = "floor", From = new V3(-0.95, -0.04, 0), To = new V3(0.95, -0.04, 0), Label = new V3(0, -0.45, 0) },
                    new NewtonTouch { Name = "rope", From = new V3(1.12, 0.6, 0), To = new V3(1.12, 0.6, 0), Label = new V3(0.5, -0.42, 0), Leaves = () => Way(Angle), Given = true }
                },
                Forces =
                {
                    NewtonTablePulley.Known(NewtonForce.Weight(() => mass * G), 0, 0, () => coefficient.Closed), NewtonTablePulley.Known(NewtonForce.Normal(() => new V3(0, Normal, 0)), 0, 1.6, () => coefficient.Closed),
                    NewtonTablePulley.Known(NewtonForce.Friction("f", () => new V3(-Friction, 0, 0)), -0.95, 0.08, () => true), pull
                }
            });
            Ask();
            tilt = Slider("tilt", "Angle of the force", 0, 45, 1, Math.Round(theta), "", Restart); tilt.Format = x => Set ? Num(theta, 1) + "°" : Num(x) + "°"; tilt.Visible = () => angle.Closed && coefficient.Closed;
            way = Choice("way", "Force F", new[] { "Pulls", "Pushes" }, () => { push = way.Index == 1; Restart(); }); way.Visible = () => pushed.Closed;
            ReadAfter(less, "Max. static friction", () => push && !pushed.Closed ? "?" : Num(Most, 1) + " N");
            Timeline(1, 0.45);
            Message = "The rope pulls, but the crate does not move. Choose Crate alone, and find what touches it.";
        }

        string Label() => angle.Closed && Set ? Num(theta, 1) + "°" : Set ? "θ" : angle.Closed ? Num(tilt.Value) + "°" : "smaller";
        void Restart()
        {
            SetEnd(Slips ? Math.Sqrt(2 * Travel / Acceleration) : 1);
            Freeze(() => 0, Slips ? "F cos θ is now larger than the maximum static friction, so the crate slips. Press Play." : "F cos θ is not larger than the maximum static friction. The crate stays at rest.")();
        }
        void Put(double degrees, bool pushes, int body, int how = 0) { push = pushes; way.Index = pushes ? 1 : 0; tilt.Value = Math.Round(degrees); SetEnd(Slips ? Math.Sqrt(2 * Travel / Acceleration) : 1); See(body, how); }

        protected override void Place(double dt)
        {
            shown = dt == 0 || Math.Abs(shown - Angle) < 0.05 ? Angle : Ease(shown, Angle, 7, dt);
            box.At = new V3(-0.9 + Acceleration * Now * Now / 2 * Metre, 0.12, 0);
            pull.At = push ? new V3(-0.97, 1.35, 0) : new V3(1.12, 0.6, 0); pull.Push = push;
            var ring = push ? box.Place(new V3(-0.97, 1.35, 0)) : box.Anchor("Right"); var far = ring + (push ? Way(180 - shown) : Way(shown)) * 5; rope.Shape.Visible = SeesWhole; rope.Through(ring, far);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define normal force", Marks = 2, Ask = "What does the term normal force mean?",
                Options = new[]
                {
                    "The perpendicular force exerted by a surface on an object in contact with it", "The upward force that is always equal to the weight of an object",
                    "The force that opposes the motion of an object along a surface", "The gravitational force that the Earth exerts on an object"
                },
                Why = "The key words are: perpendicular, exerted by a surface, on an object in contact with it.",
                Slips =
                {
                    new Slip { Option = 1, Code = "normal-is-weight", Help = "The normal force is not always equal to the weight. This crate is an example." },
                    new Slip { Option = 2, Code = "friction-for-normal", Help = "That is friction. The normal force does not act along the surface." },
                    new Slip { Option = 3, Code = "weight-for-normal", Help = "That is the weight. The normal force needs contact with a surface." }
                }
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.2", Concept = "Free-body diagram with a force at an angle", Marks = 4, Ask = "Draw a labelled free-body diagram for the crate on paper. Then choose every force that acts ON the crate.",
                Options = new[]
                {
                    "Weight, vertically down", "Normal force, vertically up", "Static friction, to the left", "Force F, to the right and up, at the angle θ",
                    "F cos θ, to the right, as an extra force", "Kinetic friction, to the left", "Static friction, to the right"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "Draw F itself, or its two components, but never both. The crate is at rest, so its friction is static, and it acts against the tendency to move to the right.",
                Slips =
                {
                    new Slip { Option = 4, Code = "force-and-component", Help = "F cos θ is a part of F. If you draw both, you count it twice." },
                    new Slip { Option = 5, Code = "kinetic-for-static", Help = "Kinetic friction acts on a moving object. Does this crate move?" },
                    new Slip { Option = 6, Code = "friction-with-motion", Help = "Which way would the crate move without friction? Friction opposes this." }
                },
                Show = Freeze(() => 0, "The crate is pulled apart. A force acts at each yellow mark, and the floor exerts two. One more force acts without touching.", () => Put(theta, false, 1)),
                Prove = Freeze(() => 0, "Four forces act on the crate. Now choose Components: F is replaced by its two parts.", () => Put(theta, false, 1))
            });
            Questions.Add(angle = new Question
            {
                Number = "1.3", Concept = "Angle from the horizontal component", Marks = 2, Unit = "°", WithinAmount = 0.3, Ask = "Calculate the angle θ.",
                Answer = () => theta,
                Slips =
                {
                    new Slip { Code = "sin-cos-swapped", Value = () => 90 - theta, Help = "Friction balances the horizontal component of F. Is this F cos θ or F sin θ?" },
                    new Slip { Code = "tan-for-cos", Value = () => Deg(Math.Atan(friction / force)), Help = "F is the longest side (the hypotenuse) of the triangle of components." }
                },
                Working = () => new[] { "The crate is at rest: F<sub>net</sub> = 0", "F cos θ = f<sub>s</sub>", $"{Num(force)} cos θ = {Num(friction)}", $"θ = {Num(theta)}°" },
                Show = Freeze(() => 0, "The crate is at rest. Look at the arrows to the left and to the right. What do you know about them?", () => Put(theta, false, 1, 1)),
                Prove = Freeze(() => 0, "F cos θ and f are equally long.", () => Put(theta, false, 1, 1))
            });
            Questions.Add(coefficient = new Question
            {
                Number = "1.4", Concept = "Coefficient of static friction", Marks = 5, Unit = "", WithinAmount = 0.011, Ask = "Calculate the coefficient of static friction between the crate and the floor.",
                Answer = () => mu,
                Slips =
                {
                    new Slip { Code = "normal-is-weight", Value = () => friction / (mass * G), Help = "The rope also pulls the crate up a little, so N is not equal to the weight." },
                    new Slip { Code = "component-sign", Value = () => friction / (mass * G + force * Sin(theta)), Help = "Does the vertical part of the pull press the crate onto the floor, or lift it?" },
                    new Slip { Code = "sin-cos-swapped", Value = () => friction / (mass * G - force * Cos(theta)), Help = "The vertical component of F is F sin θ." }
                },
                Working = () => new[]
                {
                    "Vertical forces: N + F sin θ − mg = 0", $"N = ({Num(mass)})(9,8) − {Num(force)} sin {Num(theta)}° = {Num(mass * G - force * Sin(theta))} N", "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N",
                    $"{Num(friction)} = μ<sub>s</sub>({Num(mass * G - force * Sin(theta))})", $"μ<sub>s</sub> = {Num(mu)}"
                },
                Show = Freeze(() => 0, "Compare N with w. Which other force has a vertical part?", () => Put(theta, false, 1, 1)),
                Prove = Freeze(() => 0, "N and F sin θ together balance the weight.", () => Put(theta, false, 1, 1))
            });
            Questions.Add(less = new Question
            {
                Number = "1.5", Concept = "Maximum static friction and the angle of a pull", Marks = 3, Ask = "The angle θ is now DECREASED, but the size of F stays the same. How does the MAXIMUM static frictional force change? Choose the answer with the right reason.",
                Options = new[]
                {
                    "It increases: F sin θ decreases, so the normal force increases", "It decreases: F sin θ decreases, so the normal force decreases",
                    "It remains the same: the coefficient, the mass and the size of F stay the same", "It decreases: F cos θ increases and overcomes the friction"
                },
                Why = "A lower rope lifts the crate less. N = mg − F sin θ increases, and f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N increases with it.",
                Slips =
                {
                    new Slip { Option = 1, Code = "component-sign", Help = "The vertical part of F lifts the crate. If it lifts less, must the floor push more, or less?" },
                    new Slip { Option = 2, Code = "normal-constant", Help = "The mass stays the same, but does the rope still lift the crate as much?" },
                    new Slip { Option = 3, Code = "pull-for-limit", Help = "The maximum static friction depends on μ<sub>s</sub> and N, not on the horizontal pull." }
                },
                Show = Freeze(() => 0, "The rope is lower now. Think about its vertical part. Does it still lift the crate as much?", () => Put(6, false, 0)),
                Prove = Freeze(() => 0, "N is longer than before, and the crate stays at rest. The number at the top shows the maximum static friction. Move the slider to change it.", () => Put(6, false, 1, 1))
            });
            Questions.Add(pushed = new Question
            {
                Number = "1.6", Concept = "Push instead of pull", Marks = 3, Ask = "The rope is replaced by a rod. The rod PUSHES the crate to the right and DOWN, with the same force F at the same angle θ. Does the crate move? Choose the answer with the right reason.",
                Options = new[]
                {
                    "No: the normal force is now larger than the weight, so the maximum static friction is larger than F cos θ", "Yes: F cos θ is still equal to the static friction, so the crate starts to move",
                    "Yes: a push moves an object more easily than a pull", "No: F cos θ becomes smaller when the rod pushes"
                },
                Why = "F sin θ now acts down: N = mg + F sin θ. The floor can exert more static friction, while F cos θ stays the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "limit-constant", Help = "F cos θ is the same as before. But is the maximum static friction the same?" },
                    new Slip { Option = 2, Code = "push-easier", Help = "Which way does the vertical part of the push act? What does this do to the normal force?" },
                    new Slip { Option = 3, Code = "component-changed", Help = "The size and the angle of F stay the same, so F cos θ stays the same." }
                },
                Show = Freeze(() => 0, "The rod pushes the crate down as well as to the right. What must the floor do now?", () => Put(theta, true, 0)),
                Prove = Freeze(() => 0, "N is longer than w. Compare F cos θ with the maximum static friction at the top.", () => Put(theta, true, 1, 1))
            });
        }
    }
}
