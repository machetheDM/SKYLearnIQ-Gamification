using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A ball thrown up from a balcony, which then bounces. 1 unit is 1 m. Up is positive, from the ground.</summary>
    public class BalconyBounce : ExamProblem
    {
        const double G = 9.8, Hand = 6, Radius = 0.18, Look = 0.28;     // m·s⁻², m, the ball as drawn, units of arrow for each m·s⁻¹
        double vi, bounce;                                  // m·s⁻¹, m
        double TopTime => vi / G;
        double Impact => Math.Sqrt(vi * vi + 2 * G * Hand); // speed at the ground
        double Down => (vi + Impact) / G;
        double Up2 => Math.Sqrt(2 * G * bounce);            // speed leaving the ground
        double Last => Down + Up2 / G;

        Prop ball; Figure thrower;
        VectorArrow velocity; Sign velocityName;
        Question time, speed, sketch;

        public override string Id => "exam-balcony-bounce";
        public override string Title => "Thrown up from a balcony, then a bounce";
        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override string Aim => "A ball goes up, comes down past the balcony and bounces. Find times and speeds, and choose its graph.";
        public override string[] Problem => new[]
        {
            $"Lerato stands on a balcony. She throws a ball vertically upwards with a speed of {Num(vi)} m·s⁻¹ from a point {Num(Hand)} m above the ground.",
            $"The ball misses the balcony on its way down and hits the ground. It then bounces to a maximum height of {Num(bounce)} m above the ground.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 3", "NSC November 2023 P1, question 3", "NSC May/June 2017 P1, question 3" };
        public override string Model => "There is no air friction. The ball is drawn larger than it is, and its time on the ground is too short to show.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            vi = 8 + Random.Next(0, 5); bounce = 2 + 0.5 * Random.Next(0, 4);
            Scene.Room = "BalconyStreet"; Scene.Look(0.9, 7.2, 0, 31, 9, 3);
            thrower = new Figure(Scene.Add("Learner", -0.72, 4.9, 0)); thrower.Prop.Tap = "play";
            ball = Scene.Add("Ball"); ball.Tap = "play";
            velocity = new VectorArrow(Scene, "059669", 0.07); velocityName = Scene.Label("v", 0, 0, 0, 0.45, "047857");
            Scene.Shape("475569").Tube(new[] { new V3(2, 0, -0.4), new V3(2, Hand, -0.4) }, 0.035, 6);
            foreach (double y in new[] { 0, Hand }) Scene.Shape("475569").Tube(new[] { new V3(1.7, y, -0.4), new V3(2.3, y, -0.4) }, 0.035, 6);
            Scene.Label(Num(Hand) + " m", 3.1, Hand / 2, -0.4, 0.5);
            Ask();
            Timeline(Last, known: () => time.Closed);
            ReadAfter(speed, "Speed", () => Num(Math.Abs(V(Now))) + " m·s⁻¹");
            Message = "Press Play. Watch the green velocity arrow.";
        }

        double Y(double t) => Math.Max(0, t < Down ? Hand + vi * t - G * t * t / 2 : Up2 * (t - Down) - G * (t - Down) * (t - Down) / 2);
        double V(double t) => t < Down ? vi - G * t : Up2 - G * (t - Down);

        protected override void Pose(double dt)
        {
            double y = Y(Now) + Radius, v = V(Now);
            ball.At = new V3(0, y, 0); ball.Turn = new V3(0, 0, -160 * Now);
            thrower.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 6);
            double swing = Math.Min(1, Now * 5); thrower.Arm("R", 62 + 60 * swing, 34 - 25 * swing); thrower.Arm("L", 35, 40);
            double from = Math.Max(y, 0.1 - v * Look);      // near the ground the arrow moves up, so that it stays above the pavement
            velocity.Show(new V3(0.45, from, 0), new V3(0, v * Look, 0)); velocityName.Visible = velocity.Shape.Visible; velocityName.At = new V3(0.95, from + v * Look / 2, 0);
            Scene.Dots.Clear();
            for (double t = 0; t < Now; t += 0.1) Scene.Dots.Add(new Dot { At = new V3(t < Down ? 0 : 0.35, Y(t) + Radius, 0.25), Size = 0.07, Alpha = 0.7, Colour = t < Down ? "65A30D" : "EA580C" });
        }

        public override Graph Graph()
        {
            if (!sketch.Closed) return null;
            var line = new Series { Line = true, Name = "Before the bounce" }; line.Points.Add((0, vi)); line.Points.Add((Down, -Impact));
            var after = new Series { Line = true, Name = "After the bounce", Colour = "EA580C" }; after.Points.Add((Down, Up2)); after.Points.Add((Last, 0));
            var zero = new Series { Line = true, Colour = "94A3B8" }; zero.Points.Add((0, 0)); zero.Points.Add((Math.Ceiling(Last * 2) / 2, 0));
            var now = new Series { Colour = "0F172A" }; now.Points.Add((Now, V(Now)));
            return new Graph { Title = "Velocity against time, up is positive", X = "Time (s)", Y = "Velocity (m·s⁻¹)", MinX = 0, MaxX = Math.Ceiling(Last * 2) / 2, Series = { zero, line, after, now } };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define free fall", Marks = 2, Ask = "What does the term free fall mean?",
                Options = new[] { "Motion in which the gravitational force is the only force on an object", "Motion in which an object falls from rest", "Motion at a constant velocity towards the ground", "Motion in which no forces act on an object" },
                Why = "The ball is in free fall on the way up as well as on the way down, because only the gravitational force acts on it.",
                Slips = { new Slip { Option = 1, Code = "free-fall-only-down", Help = "A ball that is thrown up is in free fall too." }, new Slip { Option = 3, Code = "no-forces", Help = "Then why does the ball slow down on its way up?" } },
                Show = Run(() => 0, () => Down, "The ball is in free fall from the moment it leaves the hand until it reaches the ground.")
            });
            Questions.Add(time = new Question
            {
                Number = "1.2", Concept = "Time to the highest point", Marks = 3, Unit = "s", Ask = "Use equations of motion only. Calculate the time that the ball takes to reach its highest point.",
                Answer = () => TopTime,
                Slips = { new Slip { Code = "time-up-and-back", Value = () => 2 * TopTime, Help = "That is the time to go up and come back to the hand." }, new Slip { Code = "used-height", Value = () => vi * vi / (2 * G), Help = "That is the height above the hand. The question asks for a time." } },
                Working = () => new[] { "Up is positive. At the highest point v<sub>f</sub> = 0.", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"0 = {Num(vi)} + (−9,8)Δt", $"Δt = {Num(TopTime)} s" },
                Show = Run(() => 0, () => TopTime, "This is the highest point. What happened to the velocity arrow?"),
                Prove = Freeze(() => TopTime, "The velocity arrow is gone: v = 0. Read the time on the Scene tab.")
            });
            Questions.Add(speed = new Question
            {
                Number = "1.3", Concept = "Speed at the ground", Marks = 3, Unit = "m·s⁻¹", Ask = "Calculate the speed with which the ball hits the ground.",
                Answer = () => Impact,
                Slips =
                {
                    new Slip { Code = "starting-speed", Value = () => vi, Help = "That is its speed when it passes the hand again. It still falls to the ground." },
                    new Slip { Code = "dropped-from-balcony", Value = () => Math.Sqrt(2 * G * Hand), Help = "That is for a ball that starts from rest at the balcony. This ball has a starting velocity." },
                    new Slip { Code = "sign-of-displacement", Value = () => Math.Sqrt(Math.Abs(vi * vi - 2 * G * Hand)), Help = "The displacement and g have the same direction. Give them the same sign." }
                },
                Working = () => new[] { $"Up is positive. From the hand to the ground Δy = −{Num(Hand)} m.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"v<sub>f</sub>² = ({Num(vi)})² + 2(−9,8)(−{Num(Hand)})", $"v<sub>f</sub> = {Num(Impact)} m·s⁻¹" },
                Show = Freeze(() => Down - 0.03, "This is just before the ball hits the ground. Its velocity is downwards. Where did it start?"),
                Prove = Freeze(() => Down - 1e-6, "Read the speed on the scene: the ball is just about to touch the ground.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Elastic or inelastic", Marks = 3, Ask = "Is the collision of the ball with the ground elastic or inelastic? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Inelastic: the ball leaves the ground with less kinetic energy than it had just before the collision",
                    "Elastic: the ball bounces off the ground and does not stick to it",
                    "Inelastic: the momentum of the ball changes",
                    "Elastic: the total energy is always conserved"
                },
                Why = "The ball started above the balcony and moving, but it bounces to a lower point. It lost kinetic energy in the collision, so the collision is inelastic.",
                Slips =
                {
                    new Slip { Option = 1, Code = "bounce-means-elastic", Help = "Compare the highest points before and after the bounce." },
                    new Slip { Option = 2, Code = "momentum-reason", Help = "The momentum of the ball changes in every bounce. Which quantity decides if a collision is elastic?" },
                    new Slip { Option = 3, Code = "total-energy", Help = "Elastic means that the total kinetic energy is conserved." }
                },
                Show = Run(() => Math.Max(0, Down - 0.4), () => Last, "Compare the green dots before the bounce with the orange dots after it.")
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.5", Concept = "Velocity–time graph", Marks = 4, Ask = "Sketch the velocity–time graph on paper, from the throw to the highest point after the bounce. Take up as positive. Then choose every statement that is true of your graph.",
                Options = new[]
                {
                    "It starts above the time axis", "It crosses the time axis when the ball is at its highest point", "The two sloping lines are parallel",
                    "It is zero at the moment that the ball hits the ground", "The line slopes upwards while the ball falls"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "The acceleration is −9,8 m·s⁻² before and after the bounce, so both lines have the same gradient. The velocity jumps from negative to positive at the ground.",
                Slips = { new Slip { Option = 3, Code = "zero-at-ground", Help = "Look at the velocity arrow just before the ball hits the ground." }, new Slip { Option = 4, Code = "speed-for-velocity", Help = "On the way down the ball gets faster, but in which direction? What is the sign?" } },
                Show = Run(() => 0, () => Last, "Watch the size and the direction of the velocity arrow."),
                Prove = Run(() => 0, () => Last, "Open the Scene tab. The dot moves along the graph with the ball.")
            });
        }
    }
}
