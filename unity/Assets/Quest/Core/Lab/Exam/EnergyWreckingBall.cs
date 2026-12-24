using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A wrecking ball swings down from R and breaks into a wall at its lowest point. 1 unit is 1 m. The cable hangs from
    /// (0, 11). The clock starts when the ball is let go. The crane's slow lift has no clock: it is a short picture.
    /// </summary>
    public class EnergyWreckingBall : ExamProblem
    {
        const double G = 9.8, Pivot = 11, Low = 1.75, Long = Pivot - Low, Radius = 0.5, After = 1.1;    // m·s⁻², m, m: lowest height of the ball's middle, cable to the middle, s
        double mass, height, lift, dent;                    // kg, m, s, m
        double Speed => Math.Sqrt(2 * G * height);
        double Energy => mass * G * height;
        double Force => Energy / dent;
        double AtLow, Stopped;
        double raised = 1;                                  // how far the crane has lifted the ball, from 0 to 1, in the picture of the lift

        Prop ball, wall; Shape cable; EnergyRide swing; EnergyArrow velocity, push; EnergyChart chart; Emitter dust; Sign note;
        Question speed, power, force;

        public override string Id => "exam-energy-wrecking-ball";
        public override string Title => "A wrecking ball breaks a wall";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A crane lifts a heavy ball, which swings down and breaks into a wall. Find the power of the crane and the force of the wall.";
        public override string[] Problem => new[]
        {
            $"A crane is used to break down an old wall. The crane lifts a steel ball of mass {Num(mass)} kg, on a light inextensible cable, from its lowest position to point R in {Num(lift)} s. Point R is {Num(height)} m higher than the lowest position. The ball is at rest at R.",
            "The ball is then released. It swings down and strikes the wall at the lowest point of its swing.",
            $"The ball moves {Num(dent)} m HORIZONTALLY into the wall before it comes to rest. Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2021 P1, question 5", "NSC November 2016 P1, question 5" };
        public override string Model => "The force of the wall is really not constant: you calculate its average. The cable does not stretch, and its mass is ignored. The way that the bricks fall is only a picture.";
        public override string[] DataSheet => new[] { "E<sub>p</sub> = mgh", "E<sub>k</sub> = ½mv²", "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "P = W/Δt", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = 800 + 100 * Random.Next(0, 6); height = 2.6 + 0.2 * Random.Next(0, 5); lift = 20 + 5 * Random.Next(0, 5); dent = 0.3 + 0.05 * Random.Next(0, 4);
            Scene.Room = "EnergySite"; Scene.Look(0.45, 5.15, 0, 25.5, 6, 5);
            Scene.Add("EnergyCrane"); wall = Scene.Add("EnergyWall", Radius); ball = Scene.Add("EnergyWrecker"); ball.Tap = "play"; cable = Scene.Rope(0.045, "1F2937");
            velocity = new EnergyArrow(Scene, "v", "047857", 0.08, 0.55); push = new EnergyArrow(Scene, "F of the wall", "B91C1C", 0.09, 0.42);
            double start = Math.Acos(1 - height / Long), side = -Long * Math.Sin(start);
            Scene.Shape("334155", 1, true).Tube(new[] { new V3(side - 1.6, Low + height, -0.6), new V3(side, Low + height, -0.6) }, 0.02, 5);
            Scene.Shape("334155", 1, true).Tube(new[] { new V3(side - 1.6, Low, -0.6), new V3(0, Low, -0.6) }, 0.02, 5);
            Scene.Measure(new V3(side - 1.2, Low, -0.6), new V3(side - 1.2, Low + height, -0.6), Num(height) + " m", new V3(0.15, 0, -0.1), 0.5);
            Scene.Point("R", side - 0.15, Low + height + 1.0, -0.6, 0.55); Scene.Label("lowest position", -2.6, Low - 0.45, -0.6, 0.38, "475569");
            note = Scene.Label("The crane lifts the ball", -3.6, 9.8, 0, 0.45, "B45309");
            dust = Scene.Emit(new Emitter { At = new V3(Radius + 0.4, Low, -0.3), Speed = new V3(0.7, 0.4, 0), Colour = "CDB9A5", Size = 0.09, Grow = 0.5, Life = 1.3, Spread = 0.6, Wander = 0.9, Alpha = 0.45 });
            chart = new EnergyChart(Scene, "Energy of the ball", 3.85, 7.55, -0.9, 4.7, 1.9, Energy, 0, 0.42, ("kinetic", "047857"), ("potential", "1D4ED8"), ("total", "334155"));
            swing = new EnergyRide(On(start)); for (int i = 1; i <= 48; i++) { double a = start * (1 - i / 48.0); swing.To(On(a), 2 * G * (height - Long * (1 - Math.Cos(a)))); }
            AtLow = swing.End; swing.To(new V3(dent, Low, 0), 0); Stopped = swing.End;
            Ask();
            Timeline(Stopped + After, 0.55);
            ReadAfter(power, "Power of the crane", () => Num(Energy / lift) + " W");
            ReadAfter(speed, "Speed", () => Num(Now >= Stopped ? 0 : swing.At(Now).v) + " m·s⁻¹");
            Message = "Press Play. The picture runs at about half speed. Choose Very slow to see the ball stop in the wall.";
        }

        /// <summary>The ball's middle when the cable makes an angle with the vertical.</summary>
        static V3 On(double a) => new V3(-Long * Math.Sin(a), Pivot - Long * Math.Cos(a), 0);
        /// <summary>Shows the scene from the clock, not the picture of the lift.</summary>
        Action Real(Action then) => () => { raised = 1; then(); };

        protected override void Pose(double dt)
        {
            if (Now > 0 || Playing) raised = 1; else raised = Math.Min(1, raised + dt / 4);
            var (at, s, v) = swing.At(Math.Min(Now, Stopped)); if (Now >= Stopped) v = 0;
            if (raised < 1) at = On(Math.Acos(1 - height * raised / Long));
            bool inside = Now > AtLow; double lean = inside ? 0 : Math.Atan2(-at.X, Pivot - at.Y) * 180 / Math.PI;
            ball.At = at; ball.Turn = new V3(0, 0, -lean); cable.Stretch(ball.Anchor("Eye"), new V3(0, Pivot, 0)); note.Visible = raised < 1;
            var along = inside ? new V3(1, 0, 0) : new V3(Math.Cos(Rad(lean)), -Math.Sin(Rad(lean)), 0);
            velocity.Show(at + new V3(0, 0, -0.7) + along * 0.3, along * (v * 0.28), v > 0.1 && raised >= 1);
            push.Show(at + new V3(Radius, 0.1, -0.75), new V3(-2.6, 0, 0), inside && Now < Stopped + 0.05, new V3(1.2, 0.65, 0));
            double ek = mass * v * v / 2, ep = mass * G * (at.Y - Low); chart.Show(true, speed.Closed, ek, ep, ek + ep);
            // The nine loose pieces go with the ball, and then fall.
            double deep = inside ? at.X : 0, later = Math.Max(0, Now - Stopped);
            for (int i = 0; i < 9; i++)
            {
                int row = i / 3, column = i % 3; double near = column == 1 ? 1 : 0.72, y0 = 1.25 + row * 0.5, out0 = deep * near, vx = 1.1 + 0.35 * row + 0.2 * column, drop = 0;
                bool falls = row > 0 || column == 1; double floor = 0.26 + (row == 2 && column != 1 ? 0.5 : 0);
                if (falls && later > 0) { double wait = 0.05 * column + 0.04 * (2 - row), t = Math.Max(0, later - wait), tf = Math.Sqrt(2 * (y0 - floor) / G), u = Math.Min(t, tf); drop = Math.Min(y0 - floor, G * u * u / 2); out0 += vx * u; }
                var part = wall["B" + i]; part.Move = new V3(out0, -drop, 0); part.Turn = new V3(0, 0, -(falls ? drop * (50 + 13 * i) : 0));
            }
            dust.Rate = inside && Now < Stopped + 0.5 && Playing ? 45 : 0;
        }

        void Ask()
        {
            Questions.Add(power = new Question
            {
                Number = "7.1", Concept = "Average power of the crane", Marks = 3, Unit = "W", Ask = "Calculate the average power of the crane while it lifts the ball from its lowest position to point R.",
                Answer = () => Energy / lift,
                Slips =
                {
                    new Slip { Code = "work-for-power", Value = () => Energy, Help = "That is the work done. Power is the work done per second." }, new Slip { Code = "forgot-g", Value = () => mass * height / lift, Help = "The crane lifts the WEIGHT of the ball, mg." },
                    new Slip { Code = "force-over-time", Value = () => mass * G / lift, Help = "First find the work done: force multiplied by the height." }
                },
                Working = () => new[] { "P = W/Δt = mgh/Δt", $"= ({Num(mass)})(9,8)({Num(height)})/{Num(lift)}", $"= {Num(Energy / lift)} W" },
                Show = () => { Freeze(() => 0, $"The crane lifts the ball. This picture is faster than the real lift, which takes {Num(lift)} s. Only the height matters for the work against gravity.")(); raised = 0; }
            });
            Questions.Add(new Question
            {
                Number = "7.2", Concept = "Energy conversion in the swing", Marks = 1, Ask = "Which energy conversion takes place while the ball swings down from R?",
                Options = new[] { "Gravitational potential energy to kinetic energy", "Kinetic energy to gravitational potential energy", "Gravitational potential energy to heat" },
                Why = "The ball loses height and gains speed. The sum of the two energies stays constant during the swing.",
                Slips = { new Slip { Option = 1, Code = "conversion-reversed", Help = "Does the ball get higher or lower? Does it get faster or slower?" }, new Slip { Option = 2, Code = "heat-in-swing", Help = "Air friction is ignored." } },
                Show = Real(Run(() => 0, () => AtLow, "Watch the ball's height and its speed at the same time."))
            });
            Questions.Add(new Question
            {
                Number = "7.3", Concept = "Tension in the cable", Marks = 2, Ask = "The tension in the cable is a non-conservative force. Why is the mechanical energy of the ball still conserved during the swing?",
                Options = new[]
                {
                    "The tension is always perpendicular to the motion of the ball, so it does no work", "The tension is equal to the weight of the ball, so the net work is zero",
                    "The tension is constant, so its work does not depend on the path", "The cable is light, so there is no tension in it"
                },
                Why = "The cable points to the middle of the circle, and the ball moves along the circle. The angle is 90° and cos 90° = 0. Only the gravitational force does work.",
                Slips =
                {
                    new Slip { Option = 1, Code = "tension-equals-weight", Help = "If the net work was zero, the ball would not speed up." }, new Slip { Option = 2, Code = "constant-force", Help = "The tension changes during the swing. Look at its direction compared with the velocity." },
                    new Slip { Option = 3, Code = "light-no-tension", Help = "A light cable has no mass, but it still holds up the ball." }
                },
                Show = Real(Run(() => 0, () => AtLow, "Look at the angle between the cable and the velocity arrow, all the way down."))
            });
            Questions.Add(speed = new Question
            {
                Number = "7.4", Concept = "Speed at the lowest point", Marks = 3, Unit = "m·s⁻¹", Ask = "Use ENERGY PRINCIPLES. Calculate the speed of the ball just before it strikes the wall.",
                Answer = () => Speed,
                Slips = { new Slip { Code = "no-square-root", Value = () => Speed * Speed, Help = "That is v². Take the square root." }, new Slip { Code = "forgot-half", Value = () => Math.Sqrt(G * height), Help = "Check the formula for kinetic energy. It has a ½." } },
                Working = () => new[] { "(E<sub>p</sub> + E<sub>k</sub>)<sub>R</sub> = (E<sub>p</sub> + E<sub>k</sub>)<sub>lowest</sub>", $"({Num(mass)})(9,8)({Num(height)}) + 0 = 0 + ½({Num(mass)})v²", $"v = {Num(Speed)} m·s⁻¹" },
                Show = Real(Freeze(() => AtLow - 0.02, "The ball is just about to touch the wall. Compare the bars with the bars at R.")),
                Prove = Real(Freeze(() => AtLow, "Read the speed on the scene. The kinetic energy here is equal to the potential energy at R."))
            });
            Questions.Add(force = new Question
            {
                Number = "7.5", Concept = "Average force of the wall", Marks = 5, Unit = "N", Ask = "Use ENERGY PRINCIPLES. Calculate the magnitude of the average force that the wall exerts on the ball while the ball moves into the wall.",
                Answer = () => Force,
                Slips =
                {
                    new Slip { Code = "energy-for-force", Value = () => Energy, Help = "That is the kinetic energy that the wall must remove. Use W = FΔx cos θ to find the force." }, new Slip { Code = "used-height", Value = () => Energy / height, Help = "The wall pushes over the distance that the ball moves INTO the wall." },
                    new Slip { Code = "multiplied-distance", Value = () => Energy * dent, Help = "Work is force multiplied by distance. To find the force, divide." }
                },
                Working = () => new[] { "In the wall: W<sub>net</sub> = ΔE<sub>k</sub>", "FΔx cos θ = ½mv<sub>f</sub>² − ½mv<sub>i</sub>²", $"F({Num(dent)}) cos 180° = 0 − ½({Num(mass)})({Num(Speed)})²", $"F = {Num(Force)} N" },
                Show = Real(Run(() => AtLow - 0.12, () => Stopped, "The ball stops inside the wall. Over which distance does the wall push on it? Which way does the push act?")),
                Prove = Real(Freeze(() => Stopped, "The ball is at rest. The wall removed all the kinetic energy in this short distance, so its force is many times the ball's weight."))
            });
            Questions.Add(new Question
            {
                Number = "7.6", Concept = "Conservative or non-conservative", Marks = 2, Ask = "Is the force that the wall exerts on the ball conservative or non-conservative? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Non-conservative: its work changes mechanical energy into heat, sound and broken bricks, which can't be returned to the ball", "Conservative: the force acts opposite to the motion of the ball",
                    "Conservative: the total energy of the ball and the wall is conserved", "Non-conservative: every horizontal force is non-conservative"
                },
                Why = "The ball had mechanical energy just before the wall and has none after it stops. A force that removes mechanical energy like this is non-conservative.",
                Slips =
                {
                    new Slip { Option = 1, Code = "direction-only", Help = "Friction also acts opposite to the motion. Is friction conservative?" }, new Slip { Option = 2, Code = "total-energy", Help = "Total energy is always conserved. What happens to the mechanical energy of the ball?" },
                    new Slip { Option = 3, Code = "direction-only", Help = "The type of force does not depend on its direction." }
                },
                Show = Real(Run(() => AtLow - 0.12, () => End, "Watch the bar for the total energy of the ball when it hits the wall."))
            });
            Questions.Add(new Question
            {
                Number = "7.7", Concept = "A softer wall", Marks = 2, Ask = "The same ball swings from R into a softer wall. It moves TWICE the distance into this wall before it stops. How does the average force of this wall compare with your answer in 7.5?",
                Options = new[] { "It is half as large: the same change in kinetic energy happens over twice the distance", "It is the same: the kinetic energy of the ball is the same", "It is twice as large: the wall does more work on the ball", "It is a quarter as large: the distance must be squared" },
                Why = "FΔx is equal to the kinetic energy at the wall, which does not change. Twice the distance means half the force. Helmets and airbags use the same idea.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-energy-same-force", Help = "The work is the same. The distance is not. What does that mean for the force?" }, new Slip { Option = 2, Code = "more-distance-more-work", Help = "Both walls remove the same kinetic energy, so they do the same work." },
                    new Slip { Option = 3, Code = "square-distance", Help = "Look at W = FΔx cos θ. Is the distance squared?" }
                },
                Show = Real(Freeze(() => AtLow, "The kinetic energy here is the same for both walls. The wall must remove all of it."))
            });
        }
    }
}
