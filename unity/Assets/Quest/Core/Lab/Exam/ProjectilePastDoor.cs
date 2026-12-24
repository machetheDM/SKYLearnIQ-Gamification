using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A ball thrown up from a building, which passes a door before it lands. 1 unit is 1 m. Up is positive, from the ground.</summary>
    public class ProjectilePastDoor : ProjectileProblem
    {
        const double Wall = 0.8;                            // the front of the building; the ball moves in front of it, at z = 0
        double up, height, door, Edge, X;                   // m·s⁻¹, m, m
        double Top => up / G;
        double Hit => Math.Sqrt(up * up + 2 * G * height);
        double AtDoor => Math.Sqrt(up * up + 2 * G * (height - door));
        double Land => (up + Hit) / G;
        double Past => (Rounded(Hit) - Rounded(AtDoor)) / G;

        ProjectileBall ball; Figure thrower; ProjectileChart acceleration, velocity; LabChoice view, kind; VectorArrow force; Sign forceName, doorName, bigDoorName; bool slowed;
        Question net, land, past, constant, area, sketch;

        public override string Id => "exam-thrown-past-door";
        public override string Title => "Thrown up, then down past a door";
        public override string Aim => "A ball is thrown up from the top of a building and passes a door just before it lands. Work with small times and with graphs.";
        public override string[] Problem => new[]
        {
            $"Themba stands on top of a building that is {Num(height)} m high. He throws a ball vertically upwards from the top edge of the building with a speed of {Num(up)} m·s⁻¹.",
            $"On its way down the ball moves past the front of the building, passes a door that is {Num(door)} m high, and hits the ground.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P1, question 3", "NSC May/June 2019 P1, question 3", "NSC November 2018 P1, question 3", "NSC November 2024 P1, question 1.2" };
        public override string Model => "There is no air friction. The ball is drawn larger than it is.";

        protected override void Build()
        {
            up = 8 + Random.Next(0, 5); height = 19 + Random.Next(0, 5); door = 1.9 + 0.1 * Random.Next(0, 4);
            double top = height + up * up / (2 * G), k = (top + 6.5) / 28.8;
            Scene.Room = "ProjectileTown"; Home(0, 11.6 * k, 48 * k); Edge = -5.6 * k; X = Edge - 2.72;
            Scene.Add("ProjectileTower", Edge, height, Wall);
            Scene.Add("ProjectileDoor", X, 0, Wall - 0.06).Scale = door / 2;
            thrower = new Figure(Scene.Add("Learner", X, height - 1.1, Wall + 0.62, 90)); thrower.Prop.Tap = "play";
            ball = new ProjectileBall(Scene, X, Letter, 0.2, "");
            force = new VectorArrow(Scene, "7C3AED", Letter * 0.11); forceName = Scene.Label("net force", 0, 0, 0, Letter, "6D28D9");
            Span(Edge - 8.6, 0, height, Num(height) + " m", 0.5, Ink);
            Scene.Shape("B45309", 1, true).Lines(new[] { (new V3(X - 1.6, door, 0.5), new V3(X + 1.6, door, 0.5)) }, 0.03);
            doorName = Scene.Label(Num(door) + " m", X - 0.7 - Letter * 1.5, door / 2 + 0.2, 0.3, Letter, "92400E"); bigDoorName = Scene.Label(Num(door) + " m", X + 1.35, door / 2, 0.3, 0.28, "92400E");
            Ask();

            const double left = -0.4; double right = 14 * k, low = 3.6 * k, high = 20.5 * k;
            acceleration = new ProjectileChart(Scene, Letter, left, right, low + 4 * k, high - 4 * k, Land, -9.8, 4, "Acceleration (m·s⁻²)");
            acceleration.Area("93C5FD", t => -9.8, 0, Land, () => area.Closed);
            acceleration.Value(-9.8, () => "−9,8"); acceleration.Curve(Blue, t => -9.8, 0, Land, true);
            velocity = new ProjectileChart(Scene, Letter, left, right, low, high, Land, -up, Hit, "Velocity (m·s⁻¹)");
            velocity.Blank(() => sketch.Closed); Func<bool> drawn = () => sketch.Closed;
            velocity.Value(-up, () => Num(-up), when: drawn); velocity.Value(Hit, () => Num(Hit), Land, drawn); velocity.Time(Top, () => Num(Top), when: drawn, side: 1, slide: -0.9);
            velocity.Curve(Blue, t => -up + G * t, 0, Land, true, drawn);

            Timeline(Land, known: () => land.Closed && past.Closed);
            view = Choice("view", "View", new[] { "Everything", "Close to the door" }, Look);
            kind = Choice("kind", "Graph", new[] { "Acceleration", "Velocity, down is positive" }); kind.Visible = () => constant.Closed; kind.Index = 1;
            Message = "Press Play. The ball goes up, comes down in front of the building and passes the door.";
        }

        LabChoice Pace => (LabChoice)Controls.First(c => c.Id == "pace");
        void Look() { if (view.Index == 0) Whole(); else Scene.Look(X + 0.4, 1.9, 0, 11, 8, 6); }
        void Slowly(bool on) { if (on) Pace.Set(2); else if (slowed) Pace.Set(0); slowed = on; }
        Action All(Action show) => () => { show(); view.Set(0); Whole(); Slowly(false); };
        Action Door(Action show) => () => { show(); view.Set(1); Look(); Slowly(true); };

        double Y(double t) => height + up * t - G * t * t / 2;

        protected override void Pose(double dt)
        {
            thrower.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 4);
            double swing = Math.Min(1, Now * 5); thrower.Arm("R", 62 + 70 * swing, 34 - 25 * swing); thrower.Arm("L", 35, 40);
            bool close = view.Index == 1;
            ball.Show(Y(Now), up - G * Now, !close, -160 * Now);
            force.Show(new V3(X - Letter * 1.3, Y(Now) + Letter * 0.4, 0), new V3(0, -Letter * 1.8, 0), net.Closed && !close && Y(Now) > 2.5); forceName.Visible = force.Shape.Visible; forceName.At = new V3(X - Letter * 4.4, Y(Now) - Letter * 0.6, 0);
            doorName.Visible = !close; bigDoorName.Visible = close;
            Scene.Dots.Clear(); Trail(Y, X + Letter * 0.3, 0, Math.Min(Now, Top), 0.1, "65A30D"); Trail(Y, X, Math.Ceiling(Top * 10) / 10, Now, 0.1, "EA580C");
            acceleration.On = constant.Closed && kind.Index == 0 && !close; velocity.On = !acceleration.On && !close; acceleration.Show(Now); velocity.Show(Now);
        }

        void Ask()
        {
            Questions.Add(net = new Question
            {
                Number = "1.1", Concept = "Net force on the way up", Marks = 2, Ask = "In which direction does the net force on the ball act while it moves upwards? Choose the answer with the right reason.",
                Options = new[] { "Downwards: the only force on the ball is the gravitational force", "Upwards: the ball moves upwards", "Upwards: the force of the throw is larger than the weight", "There is no net force: the ball is in free fall" },
                Why = "After the ball leaves the hand, only the gravitational force acts on it, and that force is always downwards. That is why the ball slows down on its way up.",
                Slips =
                {
                    new Slip { Option = 1, Code = "force-with-motion", Help = "A net force changes the velocity. Does the ball get faster or slower on its way up?" },
                    new Slip { Option = 2, Code = "force-of-throw", Help = "The hand does not touch the ball any more, so it can't push it." },
                    new Slip { Option = 3, Code = "no-force", Help = "With no net force the velocity would stay the same. Look at the velocity arrow." }
                },
                Show = All(Watch(() => 0, () => Top, "Watch the green velocity arrow. What happens to its length?")),
                Prove = All(Watch(() => 0, () => Land, "The purple arrow is the net force. It has the same size and direction all the time."))
            });
            Questions.Add(new Question
            {
                Number = "1.2.1", Concept = "Time to the highest point", Marks = 3, Unit = "s", Ask = "Calculate the time that the ball takes to reach its highest point.",
                Answer = () => Top,
                Slips = { new Slip { Code = "time-up-and-back", Value = () => 2 * Top, Help = "That is the time to go up and come back to the top of the building." } },
                Working = () => new[] { "Up is positive. At the highest point v<sub>f</sub> = 0.", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"0 = {Num(up)} + (−9,8)Δt", $"Δt = {Num(Top)} s" },
                Show = All(Watch(() => 0, () => Top, "The picture stops at the highest point."))
            });
            Questions.Add(land = new Question
            {
                Number = "1.2.2", Concept = "Velocity at the ground", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the velocity with which the ball hits the ground.",
                Answer = () => Hit,
                Slips =
                {
                    new Slip { Code = "dropped", Value = () => Math.Sqrt(2 * G * height), Help = "That is for a ball that is dropped from the top of the building. This ball has a starting velocity." },
                    new Slip { Code = "sign-of-displacement", Value = () => Math.Sqrt(Math.Abs(up * up - 2 * G * height)), Help = "The displacement and g have the same direction. Give them the same sign." }
                },
                Working = () => new[] { $"Up is positive. From the top of the building to the ground Δy = −{Num(height)} m.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"v<sub>f</sub>² = ({Num(up)})² + 2(−9,8)(−{Num(height)})", $"v<sub>f</sub> = −{Num(Hit)} m·s⁻¹. The magnitude is {Num(Hit)} m·s⁻¹, and the direction is downwards." },
                Show = All(Stop(() => Land, "The ball is about to touch the ground. Where did it start, and how far below that is the ground?"))
            });
            Questions.Add(past = new Question
            {
                Number = "1.2.3", Concept = "Time to pass the door", Marks = 4, Unit = "s", Ask = "For how long does the ball move past the door? Calculate the time from the moment it is level with the top of the door until it hits the ground.",
                Answer = () => Past, WithinAmount = 0.0051,
                Slips =
                {
                    new Slip { Code = "from-rest-at-door", Value = () => Math.Sqrt(2 * door / G), Help = "The ball is not at rest at the top of the door. It already moves fast." },
                    new Slip { Code = "whole-time", Value = () => Land, Help = "That is the time from the throw to the ground." },
                    new Slip { Code = "time-to-door", Value = () => (up + AtDoor) / G, Help = "That is the time from the throw to the top of the door." }
                },
                Working = () => new[]
                {
                    "Down is positive. First find the velocity at the top of the door:", $"v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy = (−{Num(up)})² + 2(9,8)({Num(height)} − {Num(door)}), so v<sub>f</sub> = {Num(AtDoor)} m·s⁻¹",
                    $"From the top of the door to the ground: v<sub>f</sub> = v<sub>i</sub> + aΔt", $"{Num(Hit)} = {Num(AtDoor)} + (9,8)Δt", $"Δt = {Num(Past)} s"
                },
                Show = Door(Watch(() => (up + AtDoor) / G - 0.06, () => Land, "The picture is very slow here. The ball is already moving fast at the top of the door.")),
                Prove = Door(Stop(() => Land, "It took the ball only a very short time to pass the door. That is right, because the ball moves fast."))
            });
            Questions.Add(constant = new Question
            {
                Number = "1.3", Concept = "Acceleration–time graph", Marks = 2, Ask = "Which description fits the acceleration–time graph of the ball, from the throw until just before it hits the ground? Up is positive.",
                Options = new[] { "A straight line parallel to the time axis, at −9,8 m·s⁻²", "A line at −9,8 m·s⁻² on the way up and at +9,8 m·s⁻² on the way down", "A straight line that slopes down and crosses the time axis at the highest point", "A line at −9,8 m·s⁻² that touches zero at the highest point" },
                Why = "The only force on the ball is its weight. It never changes, so the acceleration is the same all the time: 9,8 m·s⁻² downwards.",
                Slips =
                {
                    new Slip { Option = 1, Code = "sign-changes", Help = "The velocity changes direction at the highest point. Does the gravitational force change direction?" },
                    new Slip { Option = 2, Code = "velocity-graph", Help = "That is the velocity–time graph." },
                    new Slip { Option = 3, Code = "zero-at-top", Help = "Is there a gravitational force at the highest point?" }
                },
                Show = All(Watch(() => 0, () => Land, "Think about the force on the ball on the way up, at the highest point and on the way down.")),
                Prove = All(() => { Watch(() => 0, () => Land, "This is the acceleration–time graph. The dot stays at the same level all the time.")(); kind.Set(0); })
            });
            Questions.Add(area = new Question
            {
                Number = "1.4", Concept = "Area of an acceleration–time graph", Marks = 2, Ask = "What does the area between the acceleration–time graph and the time axis represent?",
                Options = new[] { "The change in the velocity of the ball", "The displacement of the ball", "The net force on the ball", "The velocity with which the ball hits the ground" },
                Why = $"The area is acceleration × time, and aΔt = v<sub>f</sub> − v<sub>i</sub>. Here it is (−9,8)({Num((up + Rounded(Hit)) / G)}) = {Num(-Rounded(Hit) - up)} m·s⁻¹: the velocity changes from {Num(up)} to −{Num(Hit)} m·s⁻¹.",
                Slips =
                {
                    new Slip { Option = 1, Code = "velocity-graph-area", Help = "That is the area under a velocity–time graph. Here you multiply acceleration by time." },
                    new Slip { Option = 2, Code = "area-for-force", Help = "The net force is mass × acceleration. The graph does not show the mass." },
                    new Slip { Option = 3, Code = "forgets-start", Help = "That is right only if the ball starts from rest. This ball has a starting velocity." }
                },
                Show = All(() => { Watch(() => 0, () => Land, "The area is acceleration × time. In which equation of motion do you see aΔt?")(); kind.Set(0); }),
                Prove = All(() => { Watch(() => 0, () => Land, "The blue area is the change in velocity. It is negative, because the acceleration is downwards and up is positive.")(); kind.Set(0); })
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.5", Concept = "Velocity–time graph with down as positive", Marks = 4, Ask = "Take DOWN as positive. Sketch the velocity–time graph of the ball on paper, from the throw until just before it hits the ground. Then choose every statement that is true of your graph.",
                Options = new[] { $"It starts at −{Num(up)} m·s⁻¹", $"It crosses the time axis at {Num(Top)} s", "It is one straight line with a positive gradient", $"It starts at +{Num(up)} m·s⁻¹", "It ends at 0, because the ball stops on the ground" },
                Rights = new[] { 0, 1, 2 },
                Why = "The ball is thrown up, and up is now negative. The acceleration is downwards, so it is +9,8 m·s⁻² and the gradient is positive. The line ends above the axis, because the ball moves down when it hits the ground.",
                Slips =
                {
                    new Slip { Option = 3, Code = "up-as-positive", Help = "That is right if up is positive. Read which direction is positive here." },
                    new Slip { Option = 4, Code = "zero-at-ground", Help = "Look at the velocity arrow just before the ball touches the ground." }
                },
                Show = All(() => { Watch(() => 0, () => Land, "Down is positive. What is the sign of the velocity on the way up, and on the way down?")(); kind.Set(1); }),
                Prove = All(() => { Watch(() => 0, () => Land, "The dot on the graph moves with the ball. It crosses the time axis at the highest point.")(); kind.Set(1); })
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A lower building", Marks = 2, Ask = "The ball is thrown again with the same velocity, but from the top of a lower building. How do the time to the highest point and the speed at the ground compare with those of the first throw?",
                Options = new[] { "The time is the same and the speed is smaller", "The time is shorter and the speed is smaller", "The time is the same and the speed is the same", "The time is longer and the speed is larger" },
                Why = "The time to the highest point depends only on the starting velocity and g. From a lower building the ball falls through a smaller distance, so it gains less speed.",
                Slips =
                {
                    new Slip { Option = 1, Code = "time-depends-on-height", Help = "Look at your calculation of the time. Did you use the height of the building?" },
                    new Slip { Option = 2, Code = "speed-does-not-change", Help = "Look at your calculation of the speed at the ground. Did you use the height of the building?" },
                    new Slip { Option = 3, Code = "opposite", Help = "Which of your two calculations used the height of the building?" }
                }
            });
        }
    }
}
