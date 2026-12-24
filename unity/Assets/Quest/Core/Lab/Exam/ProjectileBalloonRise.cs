using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two stones dropped from a rising hot-air balloon. 1 unit is 5 m, and the balloon has its real size. Up is positive, from the ground.</summary>
    public class ProjectileBalloonRise : ProjectileProblem
    {
        const double Metre = 0.2, X = -9.6, AX = -8.0, BX = -6.4;                   // units for 1 m, places of the balloon and the stones
        double height, hit, later;                                                  // m, m·s⁻¹, s
        double Rise => Math.Sqrt(hit * hit - 2 * G * height);
        double Land => (Rise + hit) / G;
        double Falling => Rounded(Land) - later;                                    // how long B falls, as a learner works it out
        double Climb => Rounded(Rounded(Rise) * Falling);
        double StoneB => Rounded(Rounded(Rise) * Falling - G / 2 * Falling * Falling);
        double Apart => Climb - StoneB;

        Prop balloon, pump; ProjectileBall a, b; VectorArrow balloonV; Sign balloonVName; ProjectileChart chart; ProjectileLevel level; ProjectileGap gap;
        Question time, apart, sketch; double wheel;

        public override string Id => "exam-balloon-rising-stones";
        public override string Title => "Stones dropped from a rising balloon";
        public override string Aim => "A hot-air balloon rises at a constant velocity and two stones are dropped from it. See why a dropped stone can first move up.";
        public override string[] Problem => new[]
        {
            "A hot-air balloon rises vertically at a constant velocity that is not known.",
            $"When the balloon is {Num(height)} m above the ground, stone A is dropped from it. Stone B is dropped from the balloon {Num(later)} s later, while the balloon still rises at the same velocity.",
            $"Stone A hits the ground with a speed of {Num(hit)} m·s⁻¹.",
            "Ignore the effects of air friction on the stones."
        };
        public override string[] PastPapers => new[] { "NSC November 2021 P1, question 3", "NSC November 2025 P1, question 1.2" };
        public override string Model => "There is no air friction on the stones. The stones are drawn much larger than they are, and next to the balloon so that you can see both.";

        protected override void Build()
        {
            var sets = new List<(double h, double v)>();
            for (int h = 45; h <= 65; h += 5) for (double v = 28; v < 40; v += 0.5) { double u = v * v - 2 * G * h; if (u >= 27 && u <= 64) sets.Add((h, v)); }
            (height, hit) = sets[Random.Next(sets.Count)]; later = 1.5 + 0.5 * Random.Next(0, 2);
            Scene.Room = "ProjectileVeld"; Home(0.2, 12.4, 47);
            pump = Scene.Add("ProjectileWindpump", 14.5, 0, 6); pump.Scale = 0.3;
            foreach (var (x, z, s) in new[] { (-13.5, 7.0, 0.42), (-11.5, 13, 0.4), (-3, 16, 0.45), (15.5, 12, 0.42), (-15, 3, 0.36) }) Scene.Add("ProjectileThorn", x, 0, z, x * 40).Scale = s;
            balloon = Scene.Add("ProjectileBalloon", X, 0, 0); balloon.Tap = "play";
            balloonV = new VectorArrow(Scene, Green, Letter * 0.11); balloonVName = Scene.Label("v", 0, 0, 0, Letter, "047857");
            a = new ProjectileBall(Scene, AX, Letter, 0.13, Blue, "A"); b = new ProjectileBall(Scene, BX, Letter, 0.13, Orange, "B");
            gap = new ProjectileGap(Scene, Letter, "B45309");
            Ask();

            double top = height + Rise * Land;
            chart = new ProjectileChart(Scene, Letter, -1.6, 13.4, 0, top * Metre, Land, 0, top, "Position (m)", false);
            chart.Blank(() => sketch.Closed); Func<bool> drawn = () => sketch.Closed;
            chart.Value(height, () => Num(height)); chart.Time(Land, () => Num(Land), when: () => sketch.Closed || time.Closed); chart.Time(Land, () => "", top, drawn);
            chart.Curve(Green, t => height + Rise * t, 0, Land, true, drawn, "balloon", 0.55, 1.2, nameSide: -1.2);
            chart.Curve(Blue, A, 0, Land, false, drawn, "A", 0.75, 0, nameSide: -1.2);
            level = new ProjectileLevel(Scene, Letter, Blue);
            Span(-13.2, 0, height * Metre, Num(height) + " m");

            Timeline(Land, known: () => time.Closed);
            Message = "Press Play. Watch what stone A does just after it is dropped.";
        }

        double A(double t) => height + Rise * t - G * t * t / 2;
        double B(double t) => t < later ? height + Rise * t : height + Rise * later + Rise * (t - later) - G * (t - later) * (t - later) / 2;

        protected override void Pose(double dt)
        {
            wheel = (wheel + dt * 50) % 360; pump["Wheel"].Turn = new V3(0, 0, wheel); balloon["Flame"].Visible = Math.Sin(wheel * Math.PI / 45) > -0.3;
            double y = (height + Rise * Now) * Metre; balloon.At = new V3(X, y, 0);
            balloonV.Show(new V3(X - 1.4, y, 0), new V3(0, 1.5, 0)); balloonVName.At = new V3(X - 1.4, y - 0.8, 0);
            b.Prop.Visible = Now >= later;
            a.Show(A(Now) * Metre, Rise - G * Now); b.Show(B(Now) * Metre, Rise - G * (Now - later));
            Scene.Dots.Clear();
            Trail(t => A(t) * Metre, AX, 0, Now, 0.1, Blue); Trail(t => B(t) * Metre, BX, later, Now, 0.1, Orange);
            gap.Show(Now > Land - 0.02, BX + 0.1, B(Now) * Metre + Letter, y, apart.Closed ? Num(Apart) + " m" : "?");
            chart.Show(Now); level.Show(sketch.Closed, AX, chart.At(Now, A(Now)));
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Why a dropped stone moves up", Marks = 2, Ask = "Just after stone A is dropped, it moves upwards for a short time. What is the reason?",
                Options = new[] { "It has the same upward velocity as the balloon at the moment that it is dropped", "The hot air of the balloon still pushes it upwards", "The net force on it is upwards until it reaches its highest point", "The gravitational force starts to act only at its highest point" },
                Why = "The stone moves with the balloon before it is dropped, so it starts with the upward velocity of the balloon. The gravitational force acts downwards all the time and slows it down.",
                Slips =
                {
                    new Slip { Option = 1, Code = "balloon-pushes", Help = "The stone does not touch the balloon any more." },
                    new Slip { Option = 2, Code = "force-with-motion", Help = "Look at the velocity arrow on the way up. If the net force were upwards, would it get shorter?" },
                    new Slip { Option = 3, Code = "gravity-starts-late", Help = "Then why does the stone slow down on its way up?" }
                },
                Show = Watch(() => 0, () => Rise / G * 1.5, "Compare the first velocity arrow of the stone with the arrow of the balloon.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Acceleration after release", Marks = 2, Ask = "Give the magnitude and direction of the acceleration of stone A while it still moves upwards.",
                Options = new[] { "9,8 m·s⁻² downwards", "9,8 m·s⁻² upwards", "0 m·s⁻²", "It changes from 9,8 m·s⁻² upwards to 0 m·s⁻²" },
                Why = "The only force on the stone is the gravitational force. So its acceleration is 9,8 m·s⁻² downwards, on the way up, at the highest point and on the way down.",
                Slips =
                {
                    new Slip { Option = 1, Code = "acceleration-with-velocity", Help = "The velocity is upwards, but it gets smaller. What does that say about the direction of the acceleration?" },
                    new Slip { Option = 2, Code = "constant-like-balloon", Help = "The balloon has zero acceleration. Is the velocity of the stone constant?" },
                    new Slip { Option = 3, Code = "changing-acceleration", Help = "The force on the stone does not change, so its acceleration does not change." }
                },
                Show = Watch(() => 0, () => Rise / G, "Watch how the velocity arrow of the stone changes on its way up.")
            });
            Questions.Add(new Question
            {
                Number = "1.3.1", Concept = "Speed of the balloon", Marks = 3, Unit = "m·s⁻¹", Ask = "Calculate the speed of the hot-air balloon.",
                Answer = () => Rise,
                Slips = { new Slip { Code = "forgot-square-root", Value = () => Rise * Rise, Help = "That is v<sub>i</sub>². Take the square root." }, new Slip { Code = "sign-of-displacement", Value = () => Math.Sqrt(hit * hit + 2 * G * height), Help = "The displacement is downwards, and g is downwards too. Give them the same sign." } },
                Working = () => new[] { "Stone A starts with the velocity of the balloon. Up is positive.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"(−{Num(hit)})² = v<sub>i</sub>² + 2(−9,8)(−{Num(height)})", $"v<sub>i</sub> = {Num(Rise)} m·s⁻¹. This is also the speed of the balloon." },
                Show = Stop(() => 0, "At this moment stone A and the balloon have the same velocity. What else do you know about stone A?")
            });
            Questions.Add(time = new Question
            {
                Number = "1.3.2", Concept = "Time for stone A to land", Marks = 3, Unit = "s", Ask = "Calculate the time that stone A takes to reach the ground after it is dropped.",
                Answer = () => Land,
                Slips =
                {
                    new Slip { Code = "from-rest", Value = () => Math.Sqrt(2 * height / G), Help = "That is for a stone that starts from rest. This stone starts with an upward velocity." },
                    new Slip { Code = "same-signs", Value = () => (hit - Rise) / G, Help = "The first velocity is upwards and the last velocity is downwards. They have opposite signs." }
                },
                Working = () => new[] { "Up is positive.", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"−{Num(hit)} = {Num(Rise)} + (−9,8)Δt", $"Δt = {Num(Land)} s" },
                Show = Watch(() => 0, () => Land, "The clock starts when stone A is dropped. The stone goes up first and then down to the ground."),
                Prove = Stop(() => Land, "Stone A reaches the ground. Open the Scene tab to read the clock.")
            });
            Questions.Add(apart = new Question
            {
                Number = "1.3.3", Concept = "Distance between balloon and stone B", Marks = 6, Unit = "m", Ask = "Calculate the distance between the hot-air balloon and stone B at the moment that stone A hits the ground.",
                Answer = () => Apart,
                Slips =
                {
                    new Slip { Code = "b-from-rest", Value = () => Climb + G / 2 * Falling * Falling, Help = "Stone B also starts with the upward velocity of the balloon." },
                    new Slip { Code = "forgot-later", Value = () => G / 2 * Land * Land, Help = $"Stone B was dropped {Num(later)} s after stone A, so it falls for a shorter time." },
                    new Slip { Code = "only-balloon", Value = () => Climb, Help = "That is how far the balloon moved after stone B was dropped. Stone B moved too." }
                },
                Working = () => new[]
                {
                    $"Stone B falls for {Num(Land)} − {Num(later)} = {Num(Falling)} s. Up is positive, from the place where B is dropped.",
                    $"Balloon: Δy = v<sub>i</sub>Δt = {Num(Rise)}({Num(Falling)}) = {Num(Climb)} m",
                    $"Stone B: Δy = v<sub>i</sub>Δt + ½aΔt² = {Num(Rise)}({Num(Falling)}) + ½(−9,8)({Num(Falling)})² = {Num(StoneB)} m",
                    $"Distance = {Num(Climb)} − ({Num(StoneB)}) = {Num(Apart)} m"
                },
                Show = Stop(() => Land, "Stone A has just reached the ground. The bar shows the distance that you must find. For how long did stone B fall?"),
                Prove = Stop(() => Land, "The bar now shows the distance. Without gravity stone B would still be next to the balloon.")
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.4", Concept = "Position–time graphs", Marks = 4, Ask = "On the same set of axes, sketch position–time graphs of the balloon and of stone A on paper, from the moment that stone A is dropped until it hits the ground. The ground is the zero position and up is positive. Then choose every statement that is true of your graphs.",
                Options = new[] { "The graph of the balloon is a straight line", $"Both graphs start at {Num(height)} m", "The graph of stone A goes up first and then curves down to 0", "The graph of stone A is a straight line that goes down", "The graph of the balloon curves upwards" },
                Rights = new[] { 0, 1, 2 },
                Why = "The balloon has a constant velocity, so its position–time graph has a constant gradient. The gradient of the graph of stone A starts the same, becomes zero at the highest point, and then becomes negative.",
                Slips =
                {
                    new Slip { Option = 3, Code = "stone-straight-line", Help = "The gradient of a position–time graph is the velocity. Is the velocity of the stone constant?" },
                    new Slip { Option = 4, Code = "balloon-curve", Help = "A curve means that the velocity changes. Does the velocity of the balloon change?" }
                },
                Show = Watch(() => 0, () => Land, "Follow the height of the balloon, and then follow the height of stone A."),
                Prove = Watch(() => 0, () => Land, "The dots on the graphs move with the balloon and with stone A.")
            });
        }
    }
}
