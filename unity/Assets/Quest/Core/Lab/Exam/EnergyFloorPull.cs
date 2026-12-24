using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>A learner pulls a crate over a rough floor with a rope at an angle. 1 unit is 1 m. x of the crate is the middle of its base.</summary>
    public class EnergyFloorPull : ExamProblem
    {
        const double G = 9.8, A = -3.1, Extra = 2;          // m·s⁻², m, kg of the bag
        double mass, angle, distance, speed, friction;      // kg, degrees, m, m·s⁻¹, N
        bool loaded;                                        // with the bag in the crate
        double Pull => (mass * speed * speed / 2 / distance + friction) / Math.Cos(Rad(angle));
        double Across => Pull * Math.Cos(Rad(angle));
        double Press(double kg) => kg * G - Pull * Math.Sin(Rad(angle));
        double Kg => loaded ? mass + Extra : mass;
        double Rub => loaded ? friction * Press(mass + Extra) / Press(mass) : friction;
        double Acceleration => (Across - Rub) / Kg;
        double Whole => Math.Sqrt(2 * distance / Acceleration);

        Prop crate, bag; EnergyWalker walker; Shape rope, dash; EnergyArrow pull, across, velocity; EnergyForces forces; EnergyChart work;
        Question free, none, force;

        public override string Id => "exam-energy-floor-pull";
        public override string Title => "A crate pulled with a rope at an angle";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A rope pulls a crate over a rough floor at an angle. Find the work done by each force, and the force in the rope.";
        public override string[] Problem => new[]
        {
            $"Sipho uses a rope to pull a crate of mass {Num(mass)} kg over a rough horizontal floor. He exerts a constant force F on the crate, at an angle of {Num(angle)}° to the horizontal.",
            $"The crate starts from rest at point A. A constant frictional force of {Num(friction)} N acts on it. When it has moved {Num(distance)} m and reaches point B, its speed is {Num(speed)} m·s⁻¹.",
            "Ignore the mass of the rope and the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 5", "NSC February/March 2016 P1, question 5" };
        public override string Model => "The force F and its angle stay exactly constant. A real person pulls a little harder with each step.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = new[] { 14, 16, 18 }[Random.Next(3)]; angle = new[] { 25, 30, 35 }[Random.Next(3)]; distance = new[] { 3, 3.5, 4 }[Random.Next(3)]; speed = new[] { 2.2, 2.4, 2.6 }[Random.Next(3)];
            friction = Math.Round(mass * G * (0.15 + 0.04 * Random.NextDouble()));
            Scene.Room = "EnergyDepot"; Aim0(false);
            var mat = Scene.Add("EnergyMat", A - 0.9); mat["Mat"].Scale = new V3(distance + 1.8, 1, 1);
            crate = Scene.Add("EnergyCrate"); crate.Tap = "play"; Scene.Display(crate, "Label", 0.2).Text = Num(mass) + " kg";
            bag = Scene.Add("EnergyBag");
            walker = new EnergyWalker(Scene.Add("Learner", 0, 0, 0), 14, -36, 4); walker.Prop.Tap = "play";
            rope = Scene.Rope(0.018); dash = Scene.Rope(0.01, "334155");
            pull = new EnergyArrow(Scene, "F", "C2410C", 0.04, 0.32); across = new EnergyArrow(Scene, "F cos θ", "8A5A2B", 0.03, 0.24); velocity = new EnergyArrow(Scene, "v", "047857", 0.035, 0.28);
            Scene.Point("A", A, -0.32, -0.8, 0.32); Scene.Point("B", A + distance, -0.32, -0.8, 0.32);
            Scene.Measure(new V3(A, 0.03, -0.72), new V3(A + distance, 0.03, -0.72), Num(distance) + " m", new V3(0, -0.35, -0.08), 0.28);
            angleName = Scene.Label(Num(angle) + "°", 0, 0, 0, 0.17);
            forces = new EnergyForces(Scene, 0.95 / (mass * G), 0.022, 0.26, ("w", "6D28D9"), ("N", "1D4ED8"), ("f", "B91C1C"), ("F", "C2410C")).OnBoard("Forces on the crate", new V3(-2.9, 3.3, 0.4), 2.7, 3.15);
            work = new EnergyChart(Scene, "Work done on the crate", -1.1, 3.0, 0.4, 4.1, 0.95, Across * distance, 0.72, 0.21, ("by F", "C2410C"), ("by f", "B91C1C"), ("by w", "6D28D9"), ("by N", "1D4ED8"), ("net", "334155"));
            Ask();
            Timeline(1, 1); SetLoad(false);
            Read("Distance from A", () => Num(X(Now) - A) + " m");
            ReadAfter(force, "Work done by F", () => Num(Across * (X(Now) - A), 1) + " J");
            Message = "Press Play. The rope pulls upwards and forwards. Only one part of F points along the floor.";
        }
        Sign angleName;

        /// <summary>The camera is close at first, and makes room for the diagrams later.</summary>
        void Aim0(bool wide) { if (wide) Scene.Look(-0.45, 2.05, 0, 12.8, 6, 7); else Scene.Look(-0.55, 1.1, 0, 10.2, 8, 8); }
        void SetLoad(bool on) { loaded = on; SetEnd(Whole); }
        Action With(bool bagOn, Action then) => () => { if (loaded != bagOn) SetLoad(bagOn); then(); };
        double X(double t) => A + Acceleration * t * t / 2;

        protected override void Pose(double dt)
        {
            double x = X(Now), v = Acceleration * Now, moved = x - A; bool moving = v > 0.02;
            crate.At = new V3(x, 0.012, 0); bag.Visible = loaded; bag.At = crate.Anchor("Top");
            // The rope is as long as it must be for its angle, so F points along it.
            var hook = crate.Anchor("Hook"); var hand = walker.Hand; double run = (hand.Y - hook.Y) / Math.Tan(Rad(angle));
            walker.Prop.At = new V3(hook.X + run - hand.X, 0, 0); walker.Walk(moved);
            rope.Stretch(hook, new V3(hook.X + run, hand.Y, 0));
            var front = hook + new V3(0, 0, -0.16); var slope = new V3(Math.Cos(Rad(angle)), Math.Sin(Rad(angle)), 0); double length = 1.05;
            pull.Show(front, slope * length, true, new V3(-0.2, 0.2, 0)); across.Show(front, new V3(slope.X * length, 0, 0), true, new V3(-1.0, -0.2, 0));
            dash.Stretch(front + slope * length, front + new V3(slope.X * length, 0, 0)); angleName.At = front + new V3(0.58, 0.13, 0); Aim0(free.Closed);
            velocity.Show(new V3(x - 0.35, 0.95, 0), new V3(v * 0.4, 0, 0), moving);
            double down = Kg * G; forces.Show(free.Closed, new V3(0, -down, 0), new V3(0, Press(Kg), 0), new V3(-Rub, 0, 0), slope * Pull);
            work.Show(none.Closed, force.Closed, Across * moved, -Rub * moved, 0, 0, (Across - Rub) * moved);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define work done by a force", Marks = 2, Ask = "What is the work done on an object by a constant force F?",
                Options = new[]
                {
                    "FΔx cos θ, where θ is the angle between the force F and the displacement Δx", "FΔx cos θ, where θ is the angle between the force F and the vertical",
                    "FΔx, for any direction of the force F", "FΔt, where Δt is the time for which the force F acts"
                },
                Why = "Work done is the product of the force and the displacement in the direction of the force: W = FΔx cos θ.",
                Slips =
                {
                    new Slip { Option = 1, Code = "wrong-angle", Help = "If the force points along the displacement, all of it does work, and cos 0° = 1. Which angle is 0° then?" }, new Slip { Option = 2, Code = "direction-left-out", Help = "Would a force straight upwards do work on a crate that moves along the floor?" },
                    new Slip { Option = 3, Code = "impulse-for-work", Help = "The force multiplied by the time is the impulse." }
                }
            });
            Questions.Add(free = new Question
            {
                Number = "1.2", Concept = "Free-body diagram on the floor", Marks = 4, Ask = "On paper, draw a labelled free-body diagram that shows all the forces on the crate while it moves. Then choose every force that is on your diagram.",
                Options = new[]
                {
                    "The gravitational force (weight), downwards", "The normal force, upwards", "The frictional force, to the left", $"The applied force F, to the right at {Num(angle)}° above the horizontal",
                    "The force of the moving crate, to the right", "The force of the crate on the floor, downwards"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "Four forces act on the crate: w, N, f and F. Draw F as one arrow. Don't add its components as extra forces.",
                Slips = { new Slip { Option = 4, Code = "force-of-motion", Help = "Every force needs an object that exerts it. What exerts this one?" }, new Slip { Option = 5, Code = "force-on-other", Help = "Show only the forces that act ON the crate. On which object does this one act?" } },
                Show = With(false, Run(() => 0, () => Whole * 0.8, "What touches the crate? Each thing that touches it can exert a force. The Earth also pulls it.")),
                Prove = With(false, Freeze(() => Whole * 0.8, "Compare your diagram with the one on the scene. The arrows are drawn to scale. Why is N shorter than w?"))
            });
            Questions.Add(none = new Question
            {
                Number = "1.3", Concept = "Forces that do no work", Marks = 2, Ask = "Which forces do NO work on the crate while it moves from A to B? Choose the answer with the right reason.",
                Options = new[] { "The weight and the normal force: they are perpendicular to the displacement", "The weight and the normal force: they are equal and cancel", "Friction: it only slows the crate down", "The normal force only: the weight always does work" },
                Why = "For w and N the angle to the displacement is 90°, and cos 90° = 0. They don't cancel here: F also lifts a little, so N is smaller than w.",
                Slips =
                {
                    new Slip { Option = 1, Code = "forces-cancel", Help = "Each force does its own work. Look at its angle to the displacement. F also has an upward part." }, new Slip { Option = 2, Code = "negative-is-none", Help = "Friction acts against the displacement. Is that zero work, or negative work?" },
                    new Slip { Option = 3, Code = "weight-works", Help = "Does the height of the crate change?" }
                },
                Show = With(false, Run(() => 0, () => End, "The displacement points along the floor. What is the angle between it and each force?")),
                Prove = With(false, Run(() => 0, () => End, "Watch the bars. The work by w and by N stays zero, and the work by friction is negative."))
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Work done by friction", Marks = 3, Unit = "J", Ask = "Calculate the work done by friction on the crate from A to B.",
                Answer = () => -friction * distance,
                Slips =
                {
                    new Slip { Code = "sign-of-work", Value = () => friction * distance, Help = "Friction points to the left and the displacement to the right. What is cos 180°?" },
                    new Slip { Code = "used-rope-angle", Value = () => friction * distance * Math.Cos(Rad(angle)), Help = "The angle of the rope belongs to F. What is the angle between friction and the displacement?" }
                },
                Working = () => new[] { "W<sub>f</sub> = fΔx cos θ", $"= ({Num(friction)})({Num(distance)}) cos 180°", $"= {Num(-friction * distance)} J" }
            });
            Questions.Add(force = new Question
            {
                Number = "1.5", Concept = "Magnitude of the pull", Marks = 4, Unit = "N", Ask = "Use ENERGY PRINCIPLES only. Calculate the magnitude of the force F.",
                Answer = () => Pull,
                Slips =
                {
                    new Slip { Code = "forgot-angle", Value = () => Across, Help = "That is the part of F along the floor. Include cos θ for F." },
                    new Slip { Code = "forgot-friction", Value = () => (Across - friction) / Math.Cos(Rad(angle)), Help = "Friction also does work on the crate. Include it in the net work." },
                    new Slip { Code = "friction-helps", Value = () => (Across - 2 * friction) / Math.Cos(Rad(angle)), Help = "The work done by friction is negative. Check your signs." },
                    new Slip { Code = "sin-for-cos", Value = () => Across / Math.Sin(Rad(angle)), Help = "You need the part of F along the floor. Is that F sin θ or F cos θ?" }
                },
                Working = () => new[]
                {
                    "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>F</sub> + W<sub>f</sub> = ½mv<sub>f</sub>² − ½mv<sub>i</sub>²", $"F({Num(distance)}) cos {Num(angle)}° + ({Num(friction)})({Num(distance)}) cos 180° = ½({Num(mass)})({Num(speed)})² − 0", $"F = {Num(Pull)} N"
                },
                Show = With(false, Freeze(() => End, $"The crate is at B. It started from rest and now moves at {Num(speed)} m·s⁻¹. Which two forces did the net work?")),
                Prove = With(false, Freeze(() => End, $"The net work is equal to the kinetic energy at B: ½({Num(mass)})({Num(speed)})² = {Num(mass * speed * speed / 2)} J."))
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A heavier crate, the same force", Marks = 2, Ask = $"A bag of {Num(Extra)} kg is put on the crate. The same force F, at the same angle, again moves the crate from A to B. What happens to the WORK DONE BY THE FORCE F? Choose the answer with the right reason.",
                Options = new[] { "Remains the same: F, Δx and θ do not change", "Increases: a heavier crate needs more work", "Decreases: the crate moves more slowly", "Increases: the frictional force is larger" },
                Why = "W = FΔx cos θ does not depend on the mass. The crate takes longer and is slower at B, because friction does more negative work and the mass is larger.",
                Slips =
                {
                    new Slip { Option = 1, Code = "mass-in-work", Help = "Which quantities are in the formula for the work done by F? Is the mass one of them?" }, new Slip { Option = 2, Code = "speed-in-work", Help = "The speed is not in the formula W = FΔx cos θ." },
                    new Slip { Option = 3, Code = "net-for-one", Help = "Friction changes the net work. The question is about the work done by F only." }
                },
                Show = With(false, Freeze(() => 0, "Write down the formula for the work done by F. Which quantities change when the bag is put on the crate?")),
                Prove = With(true, Run(() => 0, () => End, "The crate is heavier and slower now. Read the work done by F at B. Then compare it with the first run."))
            });
        }
    }
}
