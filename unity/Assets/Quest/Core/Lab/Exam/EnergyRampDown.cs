using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A crate is pushed over smooth rollers and then slides down a rough ramp. Does it pass point C? 1 unit is 1 m. s is the
    /// distance of the crate's middle from A, along the rollers and then down the ramp.
    /// </summary>
    public class EnergyRampDown : ExamProblem
    {
        const double G = 9.8, BX = 0.15, Stand = 0.3, Slack = 1.2;  // m·s⁻², x of B, height of the rollers above the platform, ramp after C
        double mass, push, level, angle, slope, friction;       // kg, N, m from A to B, degrees, m from B to C, N
        bool passes;                                            // whether the crate goes past C
        double Rise => (slope + Slack) * Math.Sin(Rad(angle));  // height of B
        double Kinetic => push * level;                         // J at B
        double Along => mass * G * Math.Sin(Rad(angle));
        double Stop => Kinetic / (friction - Along);            // m down the ramp
        double AtB, Whole;

        Prop crate; EnergyWalker walker; EnergyRide ride; EnergyArrow force, velocity; EnergyForces forces; EnergyChart chart;
        LabChoice look; Sign unknown; Question energy, free, stop, verdict;

        public override string Id => "exam-energy-ramp-down";
        public override string Title => "Off smooth rollers and down a rough ramp";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A crate is pushed to the top of a rough ramp and let go. Use energy to decide whether it slides past a point on the ramp.";
        public override string[] Problem => new[]
        {
            $"A crate of mass {Num(mass)} kg is at rest at point A on a frictionless horizontal roller table. Naledi pushes it with a constant horizontal force of {Num(push)} N from A to point B, a distance of {Num(level)} m.",
            $"At B she lets go, and the crate slides down a rough ramp at an angle of {Num(angle)}° to the horizontal. A constant frictional force of {Num(friction)} N acts on the crate on the ramp.",
            $"Point C is {Num(slope)} m down the ramp from B. Will the crate pass point C?"
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 5", "NSC May/June 2026 P1, question 5" };
        public override string Model => "The crate keeps its speed when it goes from the rollers onto the ramp. Real crates lose a little energy at the corner. The scene stops soon after B until you have answered question 4.5.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = 4 + Random.Next(0, 3); push = 14 + 2 * Random.Next(0, 4); level = 3 + 0.5 * Random.Next(0, 3); angle = new[] { 18, 20, 22 }[Random.Next(3)]; slope = 3 + 0.2 * Random.Next(0, 4); passes = Random.Next(2) == 0;
            friction = Math.Round(Along + Kinetic / (slope * (passes ? 1.13 + 0.09 * Random.NextDouble() : 0.72 + 0.14 * Random.NextDouble())));
            double cos = Math.Cos(Rad(angle)), sin = Math.Sin(Rad(angle)), h = Rise, end = BX + (slope + Slack) * cos;
            Scene.Room = "EnergyDepot"; Scene.Look(-0.1, 2.25, 0, 14.6, 7, 8);
            var wedge = Scene.Add("EnergyWedge", end); wedge.Turn = new V3(0, 180, 0); wedge["Wedge"].Scale = new V3((slope + Slack) * cos, h, 1);
            var platform = Scene.Add("EnergyPlatform", BX - 5.4); platform["Platform"].Scale = new V3(5.4, h - Stand, 1);
            Scene.Add("EnergyRollers", BX, h);
            for (int i = 0; i < 4; i++) { var leg = EnergyChart.Box(Scene.Shape("2F6FB0")); leg.At = new V3(BX - 0.2 - i * 1.5, h - Stand, -0.42); leg.Scale = new V3(0.07, Stand - 0.05, 0.05); }
            crate = Scene.Add("EnergyCrate"); crate.Tap = "play"; Scene.Display(crate, "Label", 0.22).Text = Num(mass) + " kg";
            walker = new EnergyWalker(Scene.Add("Learner"), 26, 30, 12);
            force = new EnergyArrow(Scene, $"F = {Num(push)} N", "C2410C", 0.045, 0.28); velocity = new EnergyArrow(Scene, "v", "047857", 0.045, 0.32);
            var front = new V3(0, 0, -0.85); var up = new V3(sin, cos, 0);
            Scene.Measure(new V3(BX - level, h - Stand - 0.35, -0.85), new V3(BX, h - Stand - 0.35, -0.85), Num(level) + " m", new V3(0, 0, -0.03), 0.28);
            foreach (var x in new[] { BX - level, BX }) Scene.Shape("334155", 1, true).Tube(new[] { new V3(x, h - Stand - 0.2, -0.85), new V3(x, h - 0.02, -0.85) }, 0.012, 5);
            Scene.Measure(On(level) + front - up * 0.35, On(level + slope) + front - up * 0.35, Num(slope) + " m", new V3(0, 0, -0.03), 0.28);
            Scene.Point("A", BX - level, h - Stand - 0.72, -0.9, 0.34); Scene.Point("B", BX - 0.05, h - Stand - 0.72, -0.9, 0.34);
            var c = On(level + slope) + front; Scene.Shape("B45309", 1, true).Tube(new[] { c + up * 0.02, c - up * 0.5 }, 0.03, 5); Scene.Point("C", c.X - 0.02, c.Y - 0.72, -0.9, 0.34);
            Scene.Label(Num(angle) + "°", end + 0.12, 0.2, -0.95, 0.24);
            unknown = Scene.Label("?", 0, 0, 0, 0.6, "B45309"); var u = On(level + slope * 0.8); unknown.At = u + new V3(0.3, 0.75, 0);
            chart = new EnergyChart(Scene, "Energy of the crate", 1.0, 3.35, 0.6, 3.2, 1.35, Kinetic + mass * G * h, 0, 0.25, ("kinetic", "047857"), ("potential", "1D4ED8"), ("total", "334155"));
            forces = new EnergyForces(Scene, 1.0 / (mass * G), 0.03, 0.28, ("w", "6D28D9"), ("N", "1D4ED8"), ("f", "B91C1C"), ("F", "C2410C")).OnBoard("Forces on the crate", new V3(2.6, 3.95, 0), 3.4, 3.2);
            ride = new EnergyRide(On(0)).To(On(level), 2 * Kinetic / mass); AtB = ride.End;
            double last = Math.Min(Stop, slope + Slack - 0.45); ride.To(On(level + last), 2 * (Kinetic - (friction - Along) * last) / mass); Whole = ride.End;
            Ask();
            Timeline(AtB + 0.12, 0.7);
            look = Choice("look", "Show", new[] { "Energy", "Forces" }); look.Visible = () => free.Closed;
            ReadAfter(energy, "Kinetic energy", () => Num(mass * Math.Pow(ride.At(Now).v, 2) / 2, 1) + " J");
            ReadAfter(stop, "Distance from B, down the ramp", () => Num(Math.Max(0, ride.At(Now).s - level)) + " m");
            Message = "Press Play. The rest of the ramp stays a question until you have worked out the answer.";
        }

        V3 On(double s) => s <= level ? new V3(BX - level + s, Rise, 0) : new V3(BX + (s - level) * Math.Cos(Rad(angle)), Rise - (s - level) * Math.Sin(Rad(angle)), 0);

        protected override void Pose(double dt)
        {
            if (verdict.Closed && End < Whole) SetEnd(Whole);
            var (_, s, v) = ride.At(Now); double beyond = s - level, tilt = -angle * Math.Min(1, Math.Max(0, (beyond + 0.02) / 0.3));
            // At the corner the crate tips over the edge, and its middle stays just above it.
            var turn = new V3(0, 0, tilt); V3 along = new V3(1, 0, 0).Turned(turn), up = V3.Up.Turned(turn);
            crate.At = On(s) + V3.Up * 0.012; crate.Turn = turn;
            bool pushing = Now <= AtB + 1e-9, free0 = look.Index == 1 && free.Closed, slides = v > 0.02 || Now < Whole - 1e-9;
            var hand = walker.Hand; double back = Math.Min(s, level) - 0.36 - hand.X;
            walker.Prop.At = new V3(BX - level + back, Rise - Stand, 0.12); walker.Walk(Math.Min(s, level));
            force.Show(crate.Place(new V3(-1.35, 0.3, -0.3)), new V3(0.95, 0, 0), pushing, new V3(-0.9, 0.32, 0));
            velocity.Show(crate.Place(new V3(0, 0.75, 0)), along * (v * 0.28), v > 0.05);
            double ek = mass * v * v / 2, ep = mass * G * On(s).Y; chart.Show(!free0, energy.Closed, ek, ep, ek + ep);
            if (pushing) forces.Show(free0, new V3(0, -mass * G, 0), new V3(0, mass * G, 0), V3.Zero, new V3(push, 0, 0));
            else { var a = new V3(0, 0, -angle); forces.Show(free0, new V3(0, -mass * G, 0), V3.Up.Turned(a) * (mass * G * Math.Cos(Rad(angle))), new V3(-1, 0, 0).Turned(a) * (slides ? friction : Along), V3.Zero); }
            unknown.Visible = !verdict.Closed;
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.Theorem("4.1"));
            Questions.Add(energy = new Question
            {
                Number = "4.2", Concept = "Kinetic energy at B", Marks = 3, Unit = "J", Ask = "Use ENERGY PRINCIPLES only. Calculate the kinetic energy of the crate at point B.",
                Answer = () => Kinetic,
                Slips =
                {
                    new Slip { Code = "friction-on-smooth", Value = () => (push - friction) * level, Help = "The roller table is frictionless. The friction in the problem acts on the ramp only." }, new Slip { Code = "force-for-energy", Value = () => push, Help = "That is the force. Find the work that it does over the distance." },
                    new Slip { Code = "extra-half", Value = () => push * level / 2, Help = "The formula W = FΔx cos θ has no ½ in it." }
                },
                Working = () => new[] { "W<sub>net</sub> = ΔE<sub>k</sub>", "FΔx cos θ = E<sub>k(f)</sub> − E<sub>k(i)</sub>", $"({Num(push)})({Num(level)}) cos 0° = E<sub>k(f)</sub> − 0", $"E<sub>k</sub> = {Num(Kinetic)} J" },
                Show = Run(() => 0, () => AtB, "Naledi pushes from A to B. Which forces act on the crate here, and which of them do work?", () => look.Set(0)),
                Prove = Freeze(() => AtB, "Read the kinetic energy at B on the scene. All of it came from the work done by F.", () => look.Set(0))
            });
            Questions.Add(free = new Question
            {
                Number = "4.3", Concept = "Free-body diagram down the ramp", Marks = 3, Ask = "On paper, draw a free-body diagram that shows all the forces on the crate as it moves down the ramp. Then choose every force that is on your diagram.",
                Options = new[] { "The gravitational force (weight), vertically downwards", "The normal force, perpendicular to the ramp", "The frictional force, up the ramp", "The force F, down the ramp", "The frictional force, down the ramp" },
                Rights = new[] { 0, 1, 2 },
                Why = "Three forces act on the ramp: w, N and f. Naledi let go at B, so F is gone. The crate moves down, so friction acts up the ramp.",
                Slips = { new Slip { Option = 3, Code = "force-of-motion", Help = "Who pushes the crate after point B? It keeps moving because it already has a velocity." }, new Slip { Option = 4, Code = "direction-of-friction", Help = "Friction acts opposite to the motion. Which way does the crate move?" } },
                Show = Freeze(() => AtB + 0.12, "The crate has just passed B. What still touches it?", () => look.Set(0)),
                Prove = Freeze(() => AtB + 0.12, "Compare your diagram with this one. The arrows are drawn to scale.", () => look.Set(1))
            });
            Questions.Add(stop = new Question
            {
                Number = "4.4", Concept = "Distance down the ramp", Marks = 4, Unit = "m", Ask = "Use ENERGY PRINCIPLES only. The ramp is long. How far down the ramp from B does the crate move before it stops?",
                Answer = () => Stop,
                Slips =
                {
                    new Slip { Code = "forgot-weight", Value = () => Kinetic / friction, Help = "The crate also moves down. The gravitational force does positive work on it." },
                    new Slip { Code = "sign-of-weight", Value = () => Kinetic / (friction + Along), Help = "The component of the weight along the ramp points down the ramp, the same way as the displacement. Is its work positive or negative?" }
                },
                Working = () => new[]
                {
                    "W<sub>net</sub> = ΔE<sub>k</sub>", "mg sin θ Δx cos 0° + fΔx cos 180° = E<sub>k(f)</sub> − E<sub>k(i)</sub>",
                    $"({Num(mass)})(9,8)(sin {Num(angle)}°)Δx − ({Num(friction)})Δx = 0 − {Num(Kinetic)}", $"Δx = {Num(Stop)} m"
                },
                Show = Freeze(() => AtB, "The crate is at B with the kinetic energy of question 4.2. On the ramp, two forces do work. Which one adds energy of motion, and which one removes it?")
            });
            Questions.Add(verdict = new Question
            {
                Number = "4.5", Concept = "Does it pass point C?", Marks = 1, Ask = "Will the crate pass point C?", KeepOrder = true,
                Options = new[] { "Yes", "No" }, Right = passes ? 0 : 1,
                Why = passes ? $"The crate needs {Num(Stop)} m to stop, which is more than the {Num(slope)} m from B to C. It still has kinetic energy at C." : $"The crate stops after {Num(Stop)} m, which is less than the {Num(slope)} m from B to C. Its kinetic energy is zero before it gets there.",
                Slips = { new Slip { Option = passes ? 1 : 0, Code = "compare-distances", Help = "Compare your answer in 4.4 with the distance from B to C." } },
                Show = Freeze(() => AtB, "Compare two distances: from B to C, and the distance that the crate needs to stop."),
                Prove = Run(() => 0, () => Whole, "Now the whole motion plays. Watch where the crate goes.", () => { look.Set(0); SetEnd(Whole); })
            });
            Questions.Add(new Question
            {
                Number = "4.6", Concept = "Slowing down on a downhill", Marks = 2, Ask = "Why does the kinetic energy of the crate decrease on the ramp, although the crate moves downwards?",
                Options = new[]
                {
                    "Friction does more negative work than the positive work done by the gravitational force, so the net work is negative", "The gravitational force does negative work on an object that moves down a ramp",
                    "The force F is gone, and an object slows down when no force pushes it", "The potential energy of the crate decreases, and the kinetic energy always changes in the same way"
                },
                Why = $"The friction of {Num(friction)} N is larger than the component of the weight along the ramp, {Num(Along)} N. The net force is up the ramp, opposite to the displacement.",
                Slips =
                {
                    new Slip { Option = 1, Code = "sign-of-weight", Help = "The weight has a component down the ramp, in the direction of the motion. What is the sign of its work?" }, new Slip { Option = 2, Code = "motion-needs-force", Help = "On a smooth level surface the crate would keep its speed without F. What is different on the ramp?" },
                    new Slip { Option = 3, Code = "energies-together", Help = "When a ball falls, its potential energy decreases. What happens to its kinetic energy?" }
                },
                Show = Freeze(() => AtB + 0.12, "Think of the two forces along the ramp. Which one must be larger if the crate slows down?")
            });
        }
    }
}
