using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A girl on a moving skateboard throws a heavy ball forwards and slows down. 1 unit is 1 m. Right is positive.</summary>
    public class MomentumSkateThrow : ExamProblem
    {
        const double Begin = 0.9, Push = 0.2, Fly = 0.48, Stop = Begin + Push + Fly, Radius = 0.14, G = 9.8;
        const double Hold = 0.27, High = 1.42;              // where she holds the ball, in front of her hip and above the path
        double big, v, slow, fast;                          // kg, m·s⁻¹: together, girl after, ball after
        double Ball => big * (v - slow) / (fast - v);       // kg
        double Impulse => big * (v - slow);
        double F => Impulse / Push;

        Prop board, ball; Figure girl; MomentumBoard graph;
        MomentumArrow vGirl, vBall, fGirl, fBall; Shape dot; Shape[] mirror; Sign mirrorName, ballName, girlName;
        Question mass, push, area, sketch;

        public override string Id => "exam-skate-throw";
        public override string Title => "Throwing a ball from a moving skateboard";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A girl throws a heavy ball forwards and slows down. Explain why, and find the mass of the ball and the impulse on it.";
        public override string[] Problem => new[]
        {
            $"Naledi stands on a skateboard and holds a heavy exercise ball. They all move to the right together at a constant velocity of {Num(v)} m·s⁻¹ on a level path. The total mass of Naledi and the skateboard is {Num(big)} kg. The mass of the ball is not known.",
            $"She throws the ball horizontally forwards. The ball leaves her hands at {Num(fast)} m·s⁻¹ relative to the ground. Naledi and the skateboard now move to the right at {Num(slow)} m·s⁻¹.",
            "The board shows the average force that Naledi exerts on the ball during the throw, against time.",
            "Ignore all effects of friction. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2022 P1, question 4", "NSC May/June 2021 P1, question 4", "NSC November 2018 P1, question 4", "NSC February/March 2018 P1, question 4" };
        public override string Model => "The force of the throw is constant and horizontal, and the wheels have no friction. In the picture the ball also falls after the throw, as a real ball does. This does not change its horizontal velocity.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>" };

        protected override void Build()
        {
            big = 46 + 2 * Random.Next(0, 5); v = 1.8 + 0.2 * Random.Next(0, 3); fast = 5.6 + 0.2 * Random.Next(0, 5);
            slow = Math.Round(v - (3.6 + 0.4 * Random.Next(0, 4)) * (fast - v) / big, 2);
            Scene.Room = "MomentumPark"; Scene.Look(0.55, 2.35, 0, 11.6, 7, 6);
            board = Scene.Add("MomentumSkateboard"); girl = new Figure(Scene.Add("Learner")); girl.Prop.Tap = board.Tap = "play";
            ball = Scene.Add("MomentumMedicineBall"); ball.Scale = 0.1;

            graph = new MomentumBoard(Scene, 1.55, 3.75, 3.4, 0.76);
            graph.Axes("Force that Naledi exerts on the ball", "Time (s)", "Average force (N)", 0, Stop, -1.7, 1.7);
            graph.TickY(0, "0");
            graph.Line("2563EB", 0.06, graph.At(Begin, 0), graph.At(Begin, 1), graph.At(Begin + Push, 1), graph.At(Begin + Push, 0));
            mirror = new[] { graph.Line("DC2626", 0.06, graph.At(Begin, 0), graph.At(Begin, -1), graph.At(Begin + Push, -1), graph.At(Begin + Push, 0)) };
            mirrorName = graph.Words("force of ball on Naledi", 1.05, -1.05, 0.26, "B91C1C"); dot = graph.Mark("0F172A", 0.1);

            girlName = Scene.Label($"{Num(big)} kg", 0, 0, 0, 0.25, "1D4ED8"); ballName = Scene.Label("? kg", 0, 0, 0, 0.25, "92400E");
            vGirl = new MomentumArrow(Scene, "v", "059669", "047857", 0.035, 0.22); vBall = new MomentumArrow(Scene, "v", "059669", "047857", 0.035, 0.22);
            fGirl = new MomentumArrow(Scene, "F on Naledi", "EA580C", "C2410C", 0.04, 0.22); fBall = new MomentumArrow(Scene, "F on ball", "EA580C", "C2410C", 0.04, 0.22);
            Ask();
            Timeline(Stop, 0.35);
            ReadAfter(mass, "Ball", () => Num(Ball) + " kg"); ReadAfter(push, "Impulse", () => Num(Impulse * Part) + " N·s");
            Message = "Press Play. Watch the speed of Naledi before and after the throw.";
        }

        double Part => Math.Min(1, Math.Max(0, (Now - Begin) / Push));
        bool Throwing => Now > Begin && Now < Begin + Push;
        /// <summary>How far something has moved from the start of the throw, if its velocity changes evenly during it.</summary>
        double Moved(double after)
        { double t = Now - Begin, c = Math.Min(Push, Math.Max(0, t)); return v * Math.Min(0, t) + v * c + (after - v) * c * c / (2 * Push) + after * Math.Max(0, t - Push); }

        protected override void Pose(double dt)
        {
            const double at = -0.55;
            double x = at + Moved(slow), bx = at + Hold + Moved(fast), t = Now - Begin - Push, drop = t > 0 ? G * t * t / 2 : 0;
            board.At = new V3(x, 0, 0); foreach (var w in new[] { "WheelsFront", "WheelsBack" }) board[w].Turn = new V3(0, 0, -(x - at) / 0.045 * 180 / Math.PI % 360);
            ball.At = new V3(bx, Math.Max(Radius, High - drop), 0); ball.Turn = new V3(0, 0, t > 0 ? -140 * t : 0);
            double lean = 4 + 9 * Part, low = 0.03 * Math.Sin(Math.PI * Part);
            girl.Prop.At = new V3(x, 0, 0);
            var hip = new V3(-0.03, 0.93 - low, 0); girl.Pose(hip, new V3(-0.2, 0.222, 0), new V3(0.2, 0.222, 0), lean);
            double rest = Math.Min(1, Math.Max(0, t / 0.35));       // the arms come down after the throw
            var hands = V3.Lerp(new V3(Math.Min(bx - x, 0.62) - 0.1, High - 0.05, 0), new V3(0.32, 1.0, 0), rest);
            Reach("L", hip, lean, hands); Reach("R", hip, lean, hands);

            vGirl.Show(new V3(x - 0.35, 2.0, 0), new V3((v + (slow - v) * Part) * 0.4, 0, 0), !Throwing); vBall.Show(new V3(bx + 0.2, ball.At.Y, 0), new V3((v + (fast - v) * Part) * 0.2, 0, 0), t > 0);
            fGirl.Show(new V3(x - 0.15, 1.98, 0), new V3(-0.8, 0, 0), Throwing); fBall.Show(new V3(x + 0.45, 1.98, 0), new V3(0.8, 0, 0), Throwing);
            girlName.At = new V3(x - 0.62, 1.0, 0); ballName.At = t > 0 ? new V3(bx, ball.At.Y + 0.33, 0) : new V3(bx + 0.42, High - 0.06, 0);
            ballName.Text = mass.Closed ? Num(Ball) + " kg" : "? kg";

            MomentumBoard.Put(dot, graph.At(Now, Throwing ? 1 : 0));
            mirror[0].Visible = mirrorName.Visible = sketch.Closed;
        }

        /// <summary>Bends an arm so that the hand gets to a point, measured from the middle of the skateboard.</summary>
        void Reach(string side, V3 hip, double lean, V3 to)
        {
            const double link = 0.255;
            var d = to - (hip + new V3(0, 0.47, 0).Turned(new V3(0, 0, -lean))); double far = Math.Min(d.Length, 2 * link - 0.003);
            double line = Math.Atan2(d.X, -d.Y) * 180 / Math.PI, half = Math.Acos(far / (2 * link)) * 180 / Math.PI;
            girl.Arm(side, line - half, 2 * half);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Isolated system", Marks = 2, Ask = "What is meant by an isolated system in physics?",
                Options = new[] { "A system on which the net external force is zero", "A system in which the objects exert no forces on each other", "A system in which the total kinetic energy is conserved", "A system in which all the objects are at rest" },
                Why = "External forces come from outside the system. Here the weight and the normal force cancel each other, and there is no friction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "internal-forces", Help = "Naledi and the ball push each other. Those forces are inside the system. Which forces matter for an isolated system?" },
                    new Slip { Option = 2, Code = "energy-for-isolation", Help = "Kinetic energy can change in an isolated system. Give the condition in terms of forces." },
                    new Slip { Option = 3, Code = "at-rest", Help = "The objects in an isolated system may move." }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Why she slows down", Marks = 2, Ask = "Use physics principles to explain why Naledi slows down when she throws the ball forwards.",
                Options = new[]
                {
                    "She exerts a force to the right on the ball, so the ball exerts a force to the left on her",
                    "She loses mass, and an object with less mass always moves more slowly",
                    "The force that she uses on the ball is larger than the force of the ball on her",
                    "The total momentum of Naledi and the ball becomes smaller during the throw"
                },
                Why = "By Newton's third law the ball pushes back on her. This force is opposite to her motion, so her momentum becomes smaller. The ball gains the same amount of momentum.",
                Slips =
                {
                    new Slip { Option = 1, Code = "mass-only", Help = "If she only let go of the ball, would she slow down? Look for a force on her." },
                    new Slip { Option = 2, Code = "unequal-pair", Help = "Forces in a pair are always equal in size. Which one acts on Naledi?" },
                    new Slip { Option = 3, Code = "momentum-lost", Help = "There is no net external force, so the total momentum cannot change." }
                },
                Show = Freeze(() => Begin + Push / 2, "She pushes the ball now. Look at the two forces. Which one acts on Naledi, and in which direction does she move?")
            });
            Questions.Add(mass = new Question
            {
                Number = "1.3", Concept = "Mass of the ball", Marks = 5, Unit = "kg", Ask = "Calculate the mass of the ball.", Within = 0.03,
                Answer = () => Ball,
                Slips =
                {
                    new Slip { Code = "ball-started-at-rest", Value = () => big * (v - slow) / fast, Help = "The ball already moves with her before the throw. It has momentum then too." },
                    new Slip { Code = "sign-of-velocity", Value = () => big * (v + slow) / (fast - v), Help = "Naledi moves to the right before and after the throw. Both of her velocities are positive." },
                    new Slip { Code = "grams", Value = () => Ball * 1000, Help = "Give the mass in kilograms." }
                },
                Working = () => new[] { "Right is positive. Σp<sub>i</sub> = Σp<sub>f</sub>", "(m<sub>N</sub> + m<sub>b</sub>)v<sub>i</sub> = m<sub>N</sub>v<sub>Nf</sub> + m<sub>b</sub>v<sub>bf</sub>", $"({Num(big)} + m<sub>b</sub>)({Num(v)}) = ({Num(big)})({Num(slow)}) + m<sub>b</sub>({Num(fast)})", $"{Num(big * v)} − {Num(big * slow)} = m<sub>b</sub>({Num(fast)} − {Num(v)})", $"m<sub>b</sub> = {Num(Ball)} kg" },
                Show = Run(() => 0, () => Stop, "Before the throw everything has the same velocity. After it, there are two objects with different velocities."),
                Prove = Freeze(() => Stop, "Read the mass of the ball at the top of the scene. The total momentum is the same as before the throw.")
            });
            Questions.Add(push = new Question
            {
                Number = "1.4", Concept = "Impulse on the ball", Marks = 3, Unit = "N·s", Ask = "Calculate the magnitude of the impulse on the ball during the throw.", Within = 0.03,
                Answer = () => Impulse,
                Slips =
                {
                    new Slip { Code = "final-momentum", Value = () => Ball * fast, Help = "That is the final momentum of the ball. The impulse is the change in momentum." },
                    new Slip { Code = "wrong-mass", Value = () => big * (fast - v), Help = "Use the mass of the ball with the velocities of the ball." }
                },
                Working = () => new[] { "Impulse = F<sub>net</sub>Δt = Δp. For the ball, right is positive:", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"= ({Num(Ball)})({Num(fast)}) − ({Num(Ball)})({Num(v)})", $"= {Num(Impulse)} N·s", $"Naledi gives the same size: ({Num(big)})({Num(slow)}) − ({Num(big)})({Num(v)}) = −{Num(Impulse)} N·s" },
                Show = Run(() => Begin, () => Begin + Push, "The impulse acts only during the throw. Compare the velocity of the ball before and after it."),
                Prove = Freeze(() => Begin + Push, "The throw is complete. Read the impulse at the top of the scene.")
            });
            Questions.Add(area = new Question
            {
                Number = "1.5", Concept = "Area under a force–time graph", Marks = 1, Ask = "Name the physical quantity that is represented by the area under the graph on the board.",
                Options = new[] { "Impulse", "Net force", "Work", "Acceleration" },
                Why = "The area is F × Δt, which is the impulse. It is equal to the change in momentum.",
                Slips =
                {
                    new Slip { Option = 1, Code = "axis-not-area", Help = "The force is the height of the graph. The area is height × width." }, new Slip { Option = 2, Code = "distance-not-time", Help = "Work is force × displacement. Look at the horizontal axis." },
                    new Slip { Option = 3, Code = "gradient-idea", Help = "Multiply the units of the two axes: N × s." }
                },
                Show = Run(() => Begin - 0.1, () => Begin + Push + 0.05, "Watch the dot on the board. The area is the height of the block times its width. What are the units?")
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.6", Concept = "Force of the ball on Naledi", Marks = 2, Ask = "Copy the graph on paper. On the same axes, draw the graph of the average force that the ball exerts on Naledi. Then choose every statement that is true of your graph.",
                Options = new[] { "It lies below the time axis", "It has the same height as the first graph", "It starts and ends at the same times as the first graph", "It is lower, because Naledi has more mass than the ball", "It starts just after the first graph ends" },
                Rights = new[] { 0, 1, 2 },
                Why = "By Newton's third law the two forces are equal in size, opposite in direction, and act at the same time. The second graph is a mirror image of the first.",
                Slips =
                {
                    new Slip { Option = 3, Code = "unequal-pair", Help = "Mass does not matter in Newton's third law. Compare the two orange arrows." },
                    new Slip { Option = 4, Code = "one-after-the-other", Help = "The two forces are a pair. Can one exist without the other?" }
                },
                Show = Run(() => Begin - 0.1, () => Begin + Push / 2, "Compare the two orange arrows: their lengths, their directions and when they appear."),
                Prove = Run(() => Begin - 0.2, () => Stop, "The red graph is the force of the ball on Naledi. It is a mirror image of the blue graph.")
            });
        }
    }
}
