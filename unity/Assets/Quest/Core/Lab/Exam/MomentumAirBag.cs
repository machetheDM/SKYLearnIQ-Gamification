using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A crash test with and without an air bag. 1 unit is 1 m. The barrier is at x = 0. Right is positive.</summary>
    public class MomentumAirBag : ExamProblem
    {
        const double Wall = 0.06, Crush = 0.6, Hard = 0.02, Soft = 0.1, Stop = 0.26;     // s, m, s, s, s
        const double SeatX = -2.2, SeatY = 0.7, Depth = 0.115, Chest = 0.36, WheelX = -1.55, BagDepth = 0.4;
        double m, v;                                        // kg, m·s⁻¹
        double Change => m * v;
        double Force => Change / (Bag ? Soft : Hard);

        Prop car, dummy, bag; LabChoice choice; MomentumBoard graph; Shape high, low; MomentumArrow push, speed; Sign name;
        Question force, sketch;
        bool Bag => choice.Index == 1;

        public override string Id => "exam-air-bag";
        public override string Title => "Crash test: why an air bag helps";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A test dummy stops with and without an air bag. Calculate the change in momentum and the force, and explain how the air bag protects people.";
        public override string[] Problem => new[]
        {
            $"In a crash test a car and a dummy move at {Num(v)} m·s⁻¹ to the right. The car hits a concrete wall. The mass of the dummy is {Num(m)} kg. In this test the dummy does not wear a seat belt.",
            $"Test 1: there is no air bag. The dummy hits the steering wheel and stops in {Num(Hard)} s.",
            $"Test 2: the air bag opens. The dummy hits the air bag and stops in {Num(Soft)} s.",
            "In both tests the dummy comes to rest. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 4", "NSC May/June 2021 P1, question 1", "NSC February/March 2016 P1, question 1", "NSC November 2014 P1, question 4" };
        public override string Model => "The net force on the dummy is constant while it stops. A real force rises and falls. An air bag works together with a seat belt, so in a real car always wear the seat belt.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>" };

        protected override void Build()
        {
            m = 70 + 2 * Random.Next(0, 5); v = 8 + 0.5 * Random.Next(0, 5);
            Scene.Room = "MomentumCrashLab"; Scene.Look(-1.35, 1.56, 0, 8.2, 8, 7);
            car = Scene.Add("MomentumCrashCar"); dummy = Scene.Add("MomentumDummy"); bag = Scene.Add("MomentumAirBag"); car.Tap = dummy.Tap = "play";
            graph = new MomentumBoard(Scene, -0.75, 2.82, 1.7, 0.58); graph.Axes("Net force on the dummy", "Time", "Force (size)", 0, 1.2, 0, 1.1);
            high = graph.Bar("DC2626", 0.85); low = graph.Bar("2563EB", 0.85);
            MomentumBoard.Stretch(high, graph.At(0.06, 0), graph.At(0.06 + Hard / Soft * 0.75, 1)); MomentumBoard.Stretch(low, graph.At(0.36, 0), graph.At(1.11, Hard / Soft));
            graph.Words("no air bag", -0.35, 0.75, 0.3, "B91C1C"); graph.Words("air bag", 1.15, -0.42, 0.3, "1D4ED8");
            name = Scene.Label($"{Num(m)} kg", 0, 0, 0, 0.17, "92400E");
            push = new MomentumArrow(Scene, "F on dummy", "EA580C", "C2410C", 0.035, 0.15); speed = new MomentumArrow(Scene, "v", "059669", "047857", 0.03, 0.17);
            Ask();
            Timeline(Stop, 0.035);
            choice = Choice("bag", "Test", new[] { "1: no air bag", "2: air bag" }, Freeze(() => 0, "Press Play. Watch how quickly the dummy stops."));
            ReadAfter(force, "Force", () => Num(Stopping ? Force : 0, 0) + " N");
            Message = "Choose a test and press Play. Watch how quickly the dummy stops.";
        }

        double Slowing => v * v / (2 * Crush);              // m·s⁻²: the car, while its nose folds up
        /// <summary>When the dummy touches the air bag or the steering wheel. Until then it keeps the velocity that it had.</summary>
        double Touch => Wall + Math.Sqrt(2 * (Bag ? -Depth + WheelX - BagDepth - SeatX : WheelX - Depth - SeatX) / Slowing);
        double Time => Bag ? Soft : Hard;
        bool Stopping => Now > Touch && Now < Touch + Time;
        double Velocity => v * (1 - Math.Min(1, Math.Max(0, (Now - Touch) / Time)));

        protected override void Pose(double dt)
        {
            double t = Now - Wall, c = Math.Min(Math.Max(0, t), v / Slowing), x = v * Math.Min(0, t) + v * c - Slowing * c * c / 2, crush = Math.Max(0, x);
            double s = Math.Min(Time, Math.Max(0, Now - Touch)), d = v * (Math.Min(Now, Touch) - Wall) + v * s - v * s * s / (2 * Time);
            car.At = new V3(x, 0, 0); car["Nose"].Scale = new V3(1 - crush / 1.05, 1, 1); car["WheelFront"].Move = new V3(-0.11 * crush / Crush, 0, 0);
            car["WheelFront"].Turn = new V3(0, 0, -x / 0.29 * 180 / Math.PI); car["WheelBack"].Turn = new V3(0, 0, -x / 0.14 * 180 / Math.PI % 360);

            // The hips slide on the seat and the body leans a little. Together they move the chest by the right distance.
            double slip = d - x, lean = 0.15 * slip; dummy.At = new V3(x + SeatX + slip - lean, SeatY, -0.2); dummy["Upper"].Turn = new V3(0, 0, -Math.Asin(lean / Chest) * 180 / Math.PI);
            double front = SeatX + slip + Depth; car["Wheel"].Move = new V3(Bag ? 0 : Math.Max(0, front - WheelX), 0, 0);

            double open = Bag ? Math.Min(1, Math.Max(0, (t - 0.01) / 0.035)) : 0, space = Math.Min(BagDepth * open, WheelX - front); open = open * open * (3 - 2 * open);
            bag.Visible = open > 0.02; bag.At = new V3(x + WheelX, 0.98, -0.2); double wide = Math.Max(0.05, open) * (1 + 0.25 * (1 - Math.Max(0.2, space / BagDepth)) * (open > 0.99 ? 1 : 0));
            bag["Bag"].Scale = new V3(Math.Max(0.05, open > 0.99 ? space / BagDepth : open * space / BagDepth), wide, wide);

            double chest = x + SeatX + slip;
            name.At = new V3(dummy.At.X + 0.12, 0.62, -0.75);
            speed.Show(new V3(chest - 0.3, 1.86, -0.2), new V3(Velocity * 0.075, 0, 0), !Stopping); push.Show(new V3(chest - (Bag ? 0.3 : 0.2), 1.08, -0.6), new V3(Bag ? -0.26 : -1.3, 0, 0), Stopping);
            graph.Prop.Visible = sketch.Closed;
        }

        Action In(int test, Action then) => () => { choice.Index = test; then(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Newton's second law and momentum", Marks = 2, Ask = "State Newton's second law of motion in terms of momentum.",
                Options = new[]
                {
                    "The net force acting on an object is equal to the rate of change of momentum of the object, in the direction of the net force",
                    "The net force acting on an object is equal to the change in momentum of the object",
                    "The net force acting on an object is equal to the product of its momentum and the time",
                    "The total linear momentum of an isolated system remains constant"
                },
                Why = "Rate of change means change ÷ time: F<sub>net</sub> = Δp ÷ Δt.",
                Slips =
                {
                    new Slip { Option = 1, Code = "no-time", Help = "The change in momentum is the impulse, not the force. Where is the time?" }, new Slip { Option = 2, Code = "times-time", Help = "Look at F<sub>net</sub> = Δp ÷ Δt. What do you do with the time?" },
                    new Slip { Option = 3, Code = "conservation-instead", Help = "That is the principle of conservation of linear momentum." }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Change in momentum of the dummy", Marks = 3, Unit = "kg·m·s⁻¹", Ask = "Calculate the change in momentum of the dummy in Test 1. Take right as positive and give the sign.",
                Answer = () => -Change,
                Slips = { new Slip { Code = "sign-left-out", Value = () => Change, Help = "The size is right. Calculate final minus initial. Which sign do you get?" }, new Slip { Code = "no-mass", Value = () => -v, Help = "That is the change in velocity. Multiply by the mass." } },
                Working = () => new[] { "Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"= ({Num(m)})(0) − ({Num(m)})({Num(v)})", $"= −{Num(Change)} kg·m·s⁻¹", $"This is {Num(Change)} kg·m·s⁻¹ to the left." },
                Show = In(0, Run(() => 0, () => Touch + Hard + 0.03, "Watch the green arrow, the velocity of the dummy. What is it before the crash, and what is it at the end?"))
            });
            Questions.Add(force = new Question
            {
                Number = "1.3", Concept = "Average net force", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the average net force on the dummy in Test 1, while it stops.",
                Answer = () => Change / Hard,
                Slips =
                {
                    new Slip { Code = "other-test", Value = () => Change / Soft, Help = "That is for Test 2, with the air bag. Use the time of Test 1." },
                    new Slip { Code = "times-time", Value = () => Change * Hard, Help = "F<sub>net</sub> = Δp ÷ Δt. You multiplied by the time." }, new Slip { Code = "sign-for-magnitude", Value = () => -Change / Hard, Help = "The magnitude has no sign." }
                },
                Working = () => new[] { "F<sub>net</sub>Δt = Δp", $"F<sub>net</sub>({Num(Hard)}) = −{Num(Change)}", $"F<sub>net</sub> = −{Num(Change / Hard, 0)} N", $"The magnitude is {Num(Change / Hard, 0)} N, to the left." },
                Show = In(0, Freeze(() => Touch + Hard / 2, "The dummy stops now. How long does this take in Test 1?")),
                Prove = In(0, Freeze(() => Touch + Hard / 2, "The steering wheel stops the dummy. Read the force at the top of the scene."))
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Change in momentum with the air bag", Marks = 2, Ask = "How does the change in momentum of the dummy in Test 2 compare with that in Test 1?",
                Options = new[] { "It is the same, because the mass, the initial velocity and the final velocity are the same", "It is smaller, because the air bag makes the force smaller", "It is greater, because the dummy takes longer to stop", "It is smaller, because the air bag is soft" },
                Why = "Δp = mv<sub>f</sub> − mv<sub>i</sub>. None of these quantities depends on the air bag.",
                Slips =
                {
                    new Slip { Option = 1, Code = "force-is-momentum", Help = "The force is smaller, but it acts for longer. Use Δp = mv<sub>f</sub> − mv<sub>i</sub>." }, new Slip { Option = 2, Code = "time-only", Help = "The time is longer, but the force is not the same. Use Δp = mv<sub>f</sub> − mv<sub>i</sub>." },
                    new Slip { Option = 3, Code = "force-is-momentum", Help = "Is the mass or one of the velocities different in Test 2?" }
                },
                Show = In(1, Run(() => 0, () => Touch + Soft + 0.02, "This is Test 2. Compare the velocity before the crash and at the end with those of Test 1."))
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Why an air bag helps", Marks = 3, Ask = "Use physics principles to explain why an air bag reduces injuries.",
                Options = new[]
                {
                    "The contact time is longer and the change in momentum is the same, so the net force on the person is smaller",
                    "The change in momentum is smaller, so the net force on the person is smaller",
                    "The contact time is shorter, so the net force acts on the person for a shorter time",
                    "The air bag gives a smaller impulse to the person"
                },
                Why = "F<sub>net</sub> = Δp ÷ Δt. When Δp is constant, F<sub>net</sub> is inversely proportional to Δt.",
                Slips =
                {
                    new Slip { Option = 1, Code = "force-is-momentum", Help = "The person has the same velocities with and without the air bag. Can the change in momentum differ?" },
                    new Slip { Option = 2, Code = "shorter-is-safer", Help = "Compare the two times in the problem. Which one is longer?" }, new Slip { Option = 3, Code = "force-is-momentum", Help = "Impulse is equal to the change in momentum. This is the same in both tests." }
                },
                Show = In(1, Freeze(() => Touch + Soft / 2, "The dummy is in the air bag now. Go back to Test 1 and compare the time that the dummy needs to stop.")),
                Prove = In(1, Run(() => Touch - 0.03, () => Touch + Soft + 0.02, "The air bag gives way slowly. The orange arrow is five times shorter than in Test 1, but it acts five times longer."))
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.6", Concept = "Force–time graphs", Marks = 2, Ask = "On paper, sketch graphs of the size of the net force on the dummy against time, for both tests. Then choose every statement that is true of the graph for Test 2, with the air bag.",
                Options = new[] { "It is lower than the graph for Test 1", "It is wider than the graph for Test 1", "The area under it is the same as for Test 1", "The area under it is smaller than for Test 1" },
                Rights = new[] { 0, 1, 2 },
                Why = "The area under a force–time graph is the impulse, which is the change in momentum. It is the same in both tests.",
                Slips = { new Slip { Option = 3, Code = "area-is-force", Help = "The area is F<sub>net</sub> × Δt. Which quantity is that, and is it different in the two tests?" } },
                Show = In(1, Freeze(() => Touch + Soft / 2, "The height of the graph is the force. The width is the time. What is the area?")),
                Prove = In(1, Freeze(() => Touch + Soft / 2, "The blue block is lower and wider than the red block. The two areas are the same."))
            });
        }
    }
}
