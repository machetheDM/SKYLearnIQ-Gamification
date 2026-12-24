using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A ball thrown down from a building, which bounces, worked out from its velocity–time graph. 1 unit is 1 m. Down is positive on the graph.</summary>
    public class ProjectileGraphBounce : ProjectileProblem
    {
        double start, t1, touch, rise, mass, Edge, X;       // m·s⁻¹ downwards, s, s, s from the ground to the highest point, kg
        double Hit => start + G * t1;
        double Leave => G * rise;
        double T2 => t1 + touch;
        double Last => T2 + rise;
        double Height => start * t1 + G * t1 * t1 / 2;
        double Lost => Rounded(mass * Hit * Hit / 2) - Rounded(mass * Leave * Leave / 2);

        ProjectileBall ball; Figure thrower; ProjectileChart chart; Sign heightName; ProjectileGap back;
        Question high, x, area;

        public override string Id => "exam-velocity-graph-bounce";
        public override string Title => "Read a velocity–time graph of a bounce";
        public override string Aim => "A ball is thrown down from a building and bounces. All that you know is in the velocity–time graph, with down as positive.";
        public override string[] Problem => new[]
        {
            $"Naledi throws a ball of mass {Num(mass)} kg vertically downwards from the top of a building. The ball hits the ground and bounces vertically upwards.",
            "The velocity–time graph next to the building shows the motion of the ball, from the moment it is thrown until it reaches its highest point after the bounce. Look at the numbers on the axes.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 3", "NSC May/June 2021 P1, question 3", "NSC February/March 2018 P1, question 3" };
        public override string Model => "There is no air friction. The ball is drawn larger than it is. The force of the ground is taken as constant while the ball touches it, so that part of the graph is a straight line.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "Δy = ((v<sub>i</sub> + v<sub>f</sub>) / 2)Δt", "E<sub>k</sub> = ½mv²", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            start = 2 + Random.Next(0, 4); t1 = 1.4 + 0.1 * Random.Next(0, 5); touch = 0.2 + 0.05 * Random.Next(0, 3); rise = 1 + 0.1 * Random.Next(0, 4); mass = 0.2 + 0.1 * Random.Next(0, 4);
            double k = Math.Max(0.8, (Height + 6.5) / 28.8), l = 48 * k * 0.0215;
            Scene.Room = "ProjectileTown"; Home(0, 11.6 * k, 48 * k); Edge = -8.4 * k; X = Edge + 1.8 * k;
            Scene.Add("ProjectileTower", Edge, Height, -1.2);
            thrower = new Figure(Scene.Add("Learner", Edge - 0.62, Height - 1.1, 0)); thrower.Prop.Tap = "play";
            ball = new ProjectileBall(Scene, X, Letter, 0.2, "");
            heightName = Span(Edge - 2.72, 0, Height, "h", -2, Ink);
            back = new ProjectileGap(Scene, Letter, "7C3AED");
            Ask();

            double low = 2.2 * k + 1.5 * l, top = Math.Max(Height * 0.95, 17 * k);
            chart = new ProjectileChart(Scene, Letter, -0.6 * k, 14 * k, low, top, Last, -Leave, Hit, "Velocity (m·s⁻¹)", timeBelow: true);
            chart.Area("93C5FD", V, 0, t1, () => high.Closed); chart.Area("C4B5FD", V, T2, Last, () => area.Closed);
            chart.Value(Hit, () => Num(Hit), t1); chart.Value(start, () => Num(start)); chart.Value(-Leave, () => x.Closed ? Num(-Leave) : "X", T2);
            chart.Time(t1, () => Num(t1), Hit, slide: -0.6); chart.Time(T2, () => Num(T2), -Leave, side: 1, slide: 0.6); chart.Time(Last, () => Num(Last), side: 1);
            chart.Curve(Blue, V, 0, t1, true, dot: false); chart.Curve("94A3B8", V, t1, T2, true, dot: false); chart.Curve(Blue, V, T2, Last, true, dot: false);
            chart.Dot(V, 0, Last);

            Timeline(Last);
            Message = "Press Play. The dot on the graph moves with the ball. Match each part of the graph with the motion.";
        }

        /// <summary>Velocity with down as positive, as on the graph.</summary>
        double V(double t) => t <= t1 ? start + G * t : t < T2 ? Hit + (-Leave - Hit) * (t - t1) / touch : -Leave + G * (t - T2);
        double Y(double t) => t <= t1 ? Height - start * t - G * t * t / 2 : t < T2 ? 0 : Math.Max(0, Leave * (t - T2) - G * (t - T2) * (t - T2) / 2);

        protected override void Pose(double dt)
        {
            thrower.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 6);
            double swing = Math.Min(1, Now * 5); thrower.Arm("R", 110 - 60 * swing, 30 - 20 * swing); thrower.Arm("L", 35, 40);
            bool on = Now > t1 && Now < T2;
            ball.Show(Y(Now), on ? 0 : -V(Now), true, 160 * Now, on ? 1 - 0.3 * Math.Sin(Math.PI * (Now - t1) / touch) : 1);
            Scene.Dots.Clear(); Trail(Y, X, 0, Math.Min(Now, t1), 0.1, "2563EB"); Trail(Y, X + Letter * 0.5, T2, Now, 0.1, "7C3AED");
            heightName.Text = high.Closed ? "h = " + Num(Height) + " m" : "h";
            back.Show(area.Closed && Now >= Last - 1e-9, X + Letter * 1.3, 0, Y(Last), Num(G * rise * rise / 2) + " m");
            chart.Show(Now);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Which direction is positive", Marks = 2, Ask = "Which direction was chosen as positive for this graph? Choose the answer with the right reason.",
                Options = new[] { "Down: the ball starts by moving down, and its first velocity on the graph is positive", "Up: the first line slopes upwards", "Up: the graph starts above the time axis", "Down: the graph ends on the time axis" },
                Why = "The ball is thrown downwards and the graph starts with a positive velocity. So down is positive. After the bounce the ball moves up, and there the velocity is negative.",
                Slips =
                {
                    new Slip { Option = 1, Code = "slope-for-direction", Help = "The slope is the acceleration. Which sign does the velocity have when the ball moves down?" },
                    new Slip { Option = 2, Code = "above-means-up", Help = "Above the axis means that the velocity is positive. In which direction does the ball move then?" },
                    new Slip { Option = 3, Code = "end-for-direction", Help = "The end of the graph says that the ball stops for a moment. It says nothing about the direction." }
                },
                Show = Stop(() => 0.15, "The ball has just left the hand. Compare its velocity arrow with the dot on the graph.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Equal gradients", Marks = 2, Ask = "The two blue lines of the graph have the same gradient. What is the reason?",
                Options = new[] { "The gradient is the acceleration, and it is 9,8 m·s⁻² downwards whenever the ball is in free fall", "The ball has the same speed just before and just after the bounce", "The gradient is the velocity, and it is constant in free fall", "The ball moves through the same distance before and after the bounce" },
                Why = "The gradient of a velocity–time graph is the acceleration. The gravitational force is the only force on the ball before and after the bounce, so the acceleration is the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-speed", Help = "Compare the two numbers on the velocity axis." },
                    new Slip { Option = 2, Code = "gradient-is-velocity", Help = "The gradient is change in velocity ÷ change in time. Which quantity is that?" },
                    new Slip { Option = 3, Code = "same-distance", Help = "Compare the blue dots and the purple dots in the scene." }
                },
                Show = Watch(() => 0, () => Last, "On each blue line, by how much does the velocity change in one second?")
            });
            Questions.Add(high = new Question
            {
                Number = "1.3", Concept = "Height from the graph", Marks = 3, Unit = "m", Ask = "Calculate the height, h, from which the ball is thrown.",
                Answer = () => Height,
                Slips =
                {
                    new Slip { Code = "rectangle", Value = () => Hit * t1, Help = "The velocity is not constant. The area under the line is not a rectangle." },
                    new Slip { Code = "triangle-only", Value = () => (Hit - start) * t1 / 2, Help = "The graph does not start at zero. The ball has a starting velocity." }
                },
                Working = () => new[] { "Down is positive. h is the area between the graph and the time axis from 0 to " + Num(t1) + " s.", $"Δy = ((v<sub>i</sub> + v<sub>f</sub>) / 2)Δt = (({Num(start)} + {Num(Hit)}) / 2)({Num(t1)})", $"Δy = {Num(Height)} m, so h = {Num(Height)} m", $"Or: Δy = v<sub>i</sub>Δt + ½aΔt² = {Num(start)}({Num(t1)}) + ½(9,8)({Num(t1)})²" },
                Show = Watch(() => 0, () => t1, "This is the part of the graph from the throw to the ground. Which numbers belong to it?"),
                Prove = Stop(() => t1, "The blue area on the graph is the displacement of the ball, and it is equal to h.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Contact time", Marks = 1, Unit = "s", Ask = "For how long is the ball in contact with the ground?",
                Answer = () => touch, WithinAmount = 0.001,
                Slips = { new Slip { Code = "time-of-landing", Value = () => t1, Help = "That is the time at which the ball reaches the ground." }, new Slip { Code = "time-of-leaving", Value = () => T2, Help = "That is the time at which the ball leaves the ground." } },
                Working = () => new[] { $"Δt = {Num(T2)} − {Num(t1)} = {Num(touch)} s" },
                Show = Stop(() => (t1 + T2) / 2, "The ball touches the ground now. Find the dot on the graph.")
            });
            Questions.Add(x = new Question
            {
                Number = "1.5", Concept = "Velocity after the bounce", Marks = 3, Unit = "m·s⁻¹", Ask = "Calculate the value of X on the graph. Give the sign too.",
                Answer = () => -Leave,
                Slips =
                {
                    new Slip { Code = "no-sign", Value = () => Leave, Help = "The size is right. Look at the side of the time axis on which X lies." },
                    new Slip { Code = "same-as-before", Value = () => -Hit, Help = "The ball does not leave the ground as fast as it hit it. Use the last blue line." },
                    new Slip { Code = "whole-time", Value = () => -G * Last, Help = "Use only the time from the ground to the highest point." }
                },
                Working = () => new[] { $"From {Num(T2)} s to {Num(Last)} s the ball is in free fall, and v<sub>f</sub> = 0 at the highest point. Down is positive.", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"0 = X + (9,8)({Num(Last)} − {Num(T2)})", $"X = {Num(-Leave)} m·s⁻¹" },
                Show = Watch(() => T2, () => Last, "The ball leaves the ground at X and rises until its velocity is zero."),
                Prove = Stop(() => T2, "The graph now shows X. The ball moves up, so its velocity is negative.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Kinetic energy lost in the bounce", Marks = 4, Unit = "J", Ask = "Calculate the kinetic energy that the ball loses during the collision with the ground.",
                Answer = () => Lost,
                Slips =
                {
                    new Slip { Code = "difference-of-speeds", Value = () => mass * (Hit - Leave) * (Hit - Leave) / 2, Help = "Work out the kinetic energy before and after the collision first. Then subtract." },
                    new Slip { Code = "added", Value = () => mass * (Hit * Hit + Leave * Leave) / 2, Help = "Kinetic energy has no direction. Subtract the energy after from the energy before." },
                    new Slip { Code = "starting-speed", Value = () => mass * (start * start - Leave * Leave) / 2, Help = "Use the speed just before the ball hits the ground." }
                },
                Working = () => new[] { "E<sub>k</sub> = ½mv²", $"Before: ½({Num(mass)})({Num(Hit)})² = {Num(mass * Hit * Hit / 2)} J", $"After: ½({Num(mass)})({Num(Leave)})² = {Num(mass * Leave * Leave / 2)} J", $"Kinetic energy lost = {Num(mass * Hit * Hit / 2)} − {Num(mass * Leave * Leave / 2)} = {Num(Lost)} J. The collision is inelastic." },
                Show = Watch(() => t1 - 0.25, () => T2 + 0.15, "Look at the graph just before and just after the ball touches the ground.")
            });
            Questions.Add(area = new Question
            {
                Number = "1.7", Concept = "Meaning of an area", Marks = 2, Ask = $"What does the size of the area between the graph and the time axis, from {Num(T2)} s to {Num(Last)} s, represent?",
                Options = new[] { "The greatest height that the ball reaches after the bounce", "The height from which the ball was thrown", "The change in the velocity of the ball after the bounce", "The acceleration of the ball after the bounce" },
                Why = "The area under a velocity–time graph is the displacement. In this time the ball rises from the ground to its highest point after the bounce.",
                Slips =
                {
                    new Slip { Option = 1, Code = "wrong-part", Help = "Where is the ball at the start and at the end of this part?" },
                    new Slip { Option = 2, Code = "area-for-change", Help = "You can read the change in velocity on the velocity axis. The area is velocity × time." },
                    new Slip { Option = 3, Code = "area-for-gradient", Help = "The acceleration is the gradient. The area is velocity × time." }
                },
                Show = Watch(() => T2, () => Last, "Watch what the ball does during this part of the graph."),
                Prove = Stop(() => Last, "The purple area on the graph is equal to the purple height in the scene.")
            });
        }
    }
}
