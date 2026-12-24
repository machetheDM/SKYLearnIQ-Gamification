using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A ball dropped from a sinking hot-air balloon, which bounces. 1 unit is 1 m. Up is positive, from the ground. The balloon is drawn smaller than it is.</summary>
    public class ProjectileBalloonDrop : ProjectileProblem
    {
        const double Contact = 0.2, X = -9.4, BallX = -8.1;                         // s, m
        double height, sink, leave;                                                 // m, m·s⁻¹ downwards, m·s⁻¹ upwards after the bounce
        double T1 => (-sink + Math.Sqrt(sink * sink + 2 * G * height)) / G;
        double T2 => T1 + Contact;
        double T3 => T2 + leave / G;
        double BalloonLow => height - Rounded(sink * Rounded(T1));
        double Third => Rounded(T1) + Contact + Rounded(leave / G);

        Prop balloon, pump; ProjectileBall ball; VectorArrow balloonV, weight, push; Sign balloonVName, weightName, pushName;
        ProjectileChart up, down; ProjectileLevel level; LabChoice positive;
        Question start, contact, land, low, top, sign;
        double wheel;

        public override string Id => "exam-balloon-drop-bounce";
        public override string Title => "A ball dropped from a sinking balloon";
        public override string Aim => "A hot-air balloon sinks at a constant velocity. A ball is dropped from it and bounces. Read the position–time graph.";
        public override string[] Problem => new[]
        {
            $"A hot-air balloon moves vertically downwards at a constant velocity of {Num(sink)} m·s⁻¹. When it is {Num(height)} m above the ground, a passenger drops a small ball over the side of the basket.",
            $"The ball hits the ground and stays in contact with it for {Num(Contact)} s. It then leaves the ground vertically upwards with a speed of {Num(leave)} m·s⁻¹. The balloon keeps moving downwards at the same constant velocity.",
            "The graph next to the balloon shows the position of the ball, from the moment it is dropped until it reaches its highest point after the bounce. Up is positive and the ground is the zero position.",
            "Ignore the effects of air friction on the ball."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 3", "NSC November 2020 P1, question 3", "NSC February/March 2017 P1, question 3" };
        public override string Model => "There is no air friction on the ball. The balloon is drawn smaller and the ball larger than they are, and heights are measured to the floor of the basket.";

        protected override void Build()
        {
            height = 14 + Random.Next(0, 6); sink = 2 + 0.4 * Random.Next(1, 6); leave = 6 + 0.5 * Random.Next(0, 6);
            Scene.Room = "ProjectileVeld"; Home(0.2, 10.8, 44);
            pump = Scene.Add("ProjectileWindpump", 10, 0, 19); Scene.Add("ProjectileThorn", -14, 0, 13); Scene.Add("ProjectileThorn", 3, 0, 24, 60).Scale = 1.3;
            balloon = Scene.Add("ProjectileBalloon", X, height, 0); balloon.Tap = "play";
            ball = new ProjectileBall(Scene, BallX, Letter, 0.32, "");
            balloonV = new VectorArrow(Scene, Green, Letter * 0.11); balloonVName = Scene.Label("v", 0, 0, 0, Letter, "047857");
            weight = new VectorArrow(Scene, "7C3AED", Letter * 0.11); weightName = Scene.Label("weight", 0, 0, 0, Letter, "6D28D9");
            push = new VectorArrow(Scene, "DC2626", Letter * 0.11); pushName = Scene.Label("force of the ground", 0, 0, 0, Letter, "B91C1C");
            Ask();

            const double left = -3.6, right = 11.8;
            up = new ProjectileChart(Scene, Letter, left, right, 0, height, T3, 0, height, "Position (m)", false);
            down = new ProjectileChart(Scene, Letter, left, right, 3, 3 + height * 0.82, T3, -height, 0, "Position (m)", timeBelow: true);
            foreach (var (c, s) in new[] { (up, 1), (down, -1) })
            {
                c.Value(s * height, () => Num(s * height));
                c.Time(T1, () => land.Closed ? Num(T1) : "t₁", side: -s); c.Time(T2 + 0.03, () => "t₂", when: () => !land.Closed, side: -s); c.Time(T3, () => top.Closed ? Num(Third) : "t₃", s * Ball(T3), side: -s);
                c.Value(s * BalloonLow, () => Num(s * BalloonLow), T1, () => low.Closed);
                c.Curve(Green, t => s * (height - sink * t), 0, T3, true, () => low.Closed, "balloon", 0.8, 1.1 * s);
                c.Curve(Blue, t => s * Ball(t), 0, T1, dot: false, name: "ball", nameAt: 0.7, nameUp: 0, nameSide: -1.4); c.Curve(Blue, t => 0, T1, T2, true, dot: false); c.Curve(Blue, t => s * Ball(t), T2, T3, dot: false);
                c.Dot(t => s * Ball(t), 0, T3);
            }
            level = new ProjectileLevel(Scene, Letter, Blue);
            Span(-12.6, 0, height, Num(height) + " m");

            Timeline(T3, known: () => top.Closed);
            positive = Choice("positive", "Positive direction of the graph", new[] { "Up", "Down" }); positive.Visible = () => sign.Closed;
            Message = "Press Play. The dot on the graph moves with the ball.";
        }

        double Ball(double t) => t < T1 ? height - sink * t - G * t * t / 2 : t < T2 ? 0 : leave * (t - T2) - G * (t - T2) * (t - T2) / 2;
        double Velocity(double t) => t < T1 ? -sink - G * t : t < T2 ? 0 : leave - G * (t - T2);

        protected override void Pose(double dt)
        {
            wheel = (wheel + dt * 50) % 360; pump["Wheel"].Turn = new V3(0, 0, wheel);
            double y = height - sink * Now, h = Ball(Now); bool touch = Now > T1 + 1e-6 && Now < T2 - 1e-6;
            balloon.At = new V3(X, y, 0); balloon["Flame"].Visible = Math.Sin(wheel * Math.PI / 90) > 0.2;
            ball.Show(h, Velocity(Now), start.Closed || Now > 0.05, -120 * Now, touch ? 1 - 0.3 * Math.Sin(Math.PI * (Now - T1) / Contact) : 1);
            balloonV.Show(new V3(X - 1.1, y, 0), new V3(0, -Math.Max(1.4, sink * 0.6), 0)); balloonVName.At = new V3(X - 1.1, y - Math.Max(1.4, sink * 0.6) - 0.8, 0);
            bool forces = contact.Closed && touch;
            weight.Show(new V3(BallX - 0.9, 3.2, 0), new V3(0, -1.6, 0), forces); push.Show(new V3(BallX + 1.0, 0.1, 0), new V3(0, 3.6, 0), forces);
            weightName.Visible = pushName.Visible = forces; weightName.At = new V3(BallX - 2.9, 2.6, 0); pushName.At = new V3(BallX + 1.0, 4.5, 0);

            Scene.Dots.Clear();
            Trail(Ball, BallX, 0, Math.Min(Now, T1), 0.1, Blue); Trail(Ball, BallX + 0.45, T2, Now, 0.1, "7C3AED");
            up.On = positive.Index == 0; down.On = !up.On; up.Show(Now); down.Show(Now);
            level.Show(up.On, BallX, up.At(Now, h));
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Is the balloon in free fall", Marks = 2, Ask = "Is the hot-air balloon in free fall? Choose the answer with the right reason.",
                Options = new[] { "No: the gravitational force is not the only force that acts on it", "Yes: it moves vertically downwards", "Yes: it moves at a constant velocity", "No: it did not start from rest" },
                Why = "The balloon moves at a constant velocity, so the net force on it is zero. The hot air gives an upward force that balances the weight. In free fall the only force is the gravitational force.",
                Slips =
                {
                    new Slip { Option = 1, Code = "down-means-free-fall", Help = "A lift also moves down. Free fall is about the forces that act." },
                    new Slip { Option = 2, Code = "constant-velocity-free-fall", Help = "What happens to the velocity of an object in free fall?" },
                    new Slip { Option = 3, Code = "free-fall-from-rest", Help = "The start does not matter. A ball that is thrown can be in free fall." }
                },
                Show = Watch(() => 0, () => T1, "Compare the balloon with the ball. Whose velocity arrow keeps the same length?")
            });
            Questions.Add(start = new Question
            {
                Number = "1.2", Concept = "Velocity at the moment of release", Marks = 2, Ask = "What is the velocity of the ball, relative to the ground, at the moment that the passenger lets it go?",
                Options = new[] { $"{Num(sink)} m·s⁻¹ downwards", "0 m·s⁻¹", $"{Num(sink)} m·s⁻¹ upwards", "9,8 m·s⁻¹ downwards" },
                Why = "Before it is dropped, the ball moves with the balloon. At the moment of release it still has the velocity of the balloon. “Dropped” does not always mean that v<sub>i</sub> = 0.",
                Slips =
                {
                    new Slip { Option = 1, Code = "dropped-means-rest", Help = "Dropped means it is not thrown. But was the ball at rest just before?" },
                    new Slip { Option = 2, Code = "wrong-way", Help = "In which direction does the balloon move?" },
                    new Slip { Option = 3, Code = "g-as-velocity", Help = "9,8 is the acceleration in m·s⁻². It is not a velocity." }
                },
                Show = Stop(() => 0, "The ball is about to be dropped. Until now it was in the basket. How was it moving?"),
                Prove = Stop(() => 0, "The ball and the balloon have the same velocity at this moment.")
            });
            Questions.Add(contact = new Question
            {
                Number = "1.3", Concept = "Free fall while touching the ground", Marks = 1, Ask = "Is the ball in free fall between t₁ and t₂?", KeepOrder = true,
                Options = new[] { "Yes", "No" }, Right = 1,
                Why = "Between t₁ and t₂ the ground pushes the ball upwards, so the gravitational force is not the only force on it.",
                Slips = { new Slip { Option = 0, Code = "contact-free-fall", Help = "The ball touches something during this time." } },
                Show = Stop(() => (T1 + T2) / 2, "This moment is between t₁ and t₂. What does the ball touch?"),
                Prove = Stop(() => (T1 + T2) / 2, "Two forces act on the ball now. The force of the ground is larger than the weight, so the ball is pushed up again.")
            });
            Questions.Add(land = new Question
            {
                Number = "1.4.1", Concept = "Time to reach the ground", Marks = 3, Unit = "s", Ask = "Use equations of motion only. Calculate the value of t₁ on the graph.",
                Answer = () => T1,
                Slips =
                {
                    new Slip { Code = "from-rest", Value = () => Math.Sqrt(2 * height / G), Help = "That is for a ball that starts from rest. This ball moves with the balloon before it is dropped." },
                    new Slip { Code = "thrown-up", Value = () => (sink + Math.Sqrt(sink * sink + 2 * G * height)) / G, Help = "That is for a ball that starts with an upward velocity. Check the signs of v<sub>i</sub>, a and Δy." },
                    new Slip { Code = "balloon-time", Value = () => height / sink, Help = "That is the time that the balloon needs. The ball accelerates." }
                },
                Working = () => new[] { "Down is positive.", "Δy = v<sub>i</sub>Δt + ½aΔt²", $"{Num(height)} = {Num(sink)}Δt + ½(9,8)Δt²", $"Δt = {Num(T1)} s, so t₁ = {Num(T1)} s" },
                Show = Watch(() => 0, () => T1, "At t₁ the curve reaches the time axis. Where is the ball at that moment?"),
                Prove = Stop(() => T1, "The ball touches the ground. The graph now shows the value of t₁.")
            });
            Questions.Add(low = new Question
            {
                Number = "1.4.2", Concept = "Height of the balloon", Marks = 4, Unit = "m", Ask = "Calculate the height of the hot-air balloon above the ground at the moment that the ball hits the ground.",
                Answer = () => BalloonLow,
                Slips = { new Slip { Code = "distance-not-height", Value = () => sink * T1, Help = "That is how far the balloon moved. How high is it now?" } },
                Working = () => new[] { "The balloon moves at a constant velocity, so a = 0. Down is positive.", "Δy = v<sub>i</sub>Δt + ½aΔt²", $"Δy = {Num(sink)}({Num(T1)}) + 0 = {Num(sink * Rounded(T1))} m", $"Height = {Num(height)} − {Num(sink * Rounded(T1))} = {Num(BalloonLow)} m" },
                Show = Watch(() => 0, () => T1, "Now watch the balloon, not the ball. It also moves until t₁."),
                Prove = Stop(() => T1, "The green line is the balloon. It is straight, because the velocity is constant. Read the height of the balloon at t₁.")
            });
            Questions.Add(top = new Question
            {
                Number = "1.5", Concept = "Time after the bounce", Marks = 4, Unit = "s", Ask = "Calculate the value of t₃ on the graph.",
                Answer = () => Third, Within = 0.015,
                Slips =
                {
                    new Slip { Code = "only-last-part", Value = () => leave / G, Help = "That is the time from the ground to the highest point. The clock started when the ball was dropped." },
                    new Slip { Code = "forgot-contact", Value = () => T1 + leave / G, Help = "The ball was also in contact with the ground for some time." },
                    new Slip { Code = "up-and-down", Value = () => T2 + 2 * leave / G, Help = "The graph stops at the highest point, not when the ball is back on the ground." }
                },
                Working = () => new[] { "From the ground to the highest point, up is positive:", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"0 = {Num(leave)} + (−9,8)Δt, so Δt = {Num(leave / G)} s", $"t₃ = {Num(T1)} + {Num(Contact)} + {Num(leave / G)} = {Num(Third)} s" },
                Show = Watch(() => 0, () => T3, "Three things happen one after the other: the ball falls, touches the ground, and rises."),
                Prove = Watch(() => T1, () => T3, "The graph now shows the value of t₃. Compare it with your answer.")
            });
            Questions.Add(sign = new Question
            {
                Number = "1.6", Concept = "The other direction as positive", Marks = 2, Ask = "Another learner draws the graph of the ball again, with down as the positive direction. The ground stays the zero position. Which statement is true of the first part of that graph, from 0 to t₁?",
                Options = new[] { $"It starts at −{Num(height)} m and curves up to 0", $"It starts at {Num(height)} m and curves down to 0", $"It starts at 0 and curves up to {Num(height)} m", "It is a straight line, because the acceleration is constant" },
                Why = "The balloon is above the ground, and above is now negative. The position changes from negative to zero as the ball falls.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-graph", Help = "That is the graph for up as positive." },
                    new Slip { Option = 2, Code = "zero-at-start", Help = "That is right if the starting point is zero. Here the ground is zero." },
                    new Slip { Option = 3, Code = "straight-position-graph", Help = "The velocity–time graph is a straight line. The gradient of this graph changes." }
                },
                Show = Stop(() => 0, "The ball is above the zero position. If down is positive, what is the sign of its position?"),
                Prove = Watch(() => 0, () => T3, "This is the graph with down as positive. It is the first graph upside down.", () => positive.Set(1))
            });
        }
    }
}
