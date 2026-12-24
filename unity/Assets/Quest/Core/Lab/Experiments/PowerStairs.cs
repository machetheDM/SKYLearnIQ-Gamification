using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// The power of a learner who climbs a flight of stairs. The person using the lab works the stopwatch, so the times carry
    /// their own reaction time. In this scene 1 unit is 1 m.
    /// </summary>
    public class PowerStairs : Experiment
    {
        const int Steps = 18, Extra = 3;                    // steps to climb, and strides on the landing afterwards
        const double Rise = 0.17, Tread = 0.28, FirstRiser = -2.6, Foot0 = -2.95, G = 9.8;
        static readonly string[] Paces = { "Walk", "Jog", "Run" };
        static readonly double[] Rates = { 1.7, 2.8, 4.2 };     // steps each second
        enum Stage { Ready, Countdown, Climbing, Top }

        Stage stage;
        double wait, waited, steps, rate, trueTime, clock;  // steps climbed as a smooth number; stopwatch in s
        bool ticking, used, recorded;
        int pace;                                           // the pace of this climb

        Figure runner;
        LabSlider mass;
        LabChoice how;
        Sign display, shout, size;
        readonly List<V3> feet = new List<V3>();            // where each footfall lands
        Question height, work, power;
        readonly double sampleMass = 60, sampleTime = 5.2;

        public override string Id => "power-stairs";
        public override string Title => "Your power when you climb stairs";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the average power of a learner who walks, jogs and runs up the same stairs.";
        public override string[] Method => new[]
        {
            "Set the learner's mass. Choose walk, jog or run.",
            "Say go. Start the stopwatch at “GO!” and stop it when a foot lands on the top yellow step.",
            "Record the time. If your timing was late, time the same pace again.",
            "Repeat for the other paces with the same learner.",
            "There are 18 steps. Each step is 17 cm high and 28 cm deep."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Pace: walk, jog or run"), ("Dependent", "Time taken, and so the average power"), ("Controlled", "Same learner and mass, same stairs, starts from rest")
        };
        public override string[] Safety => new[] { "Use dry stairs with a handrail, and tie shoelaces. Only one learner climbs at a time.", "A learner who is ill, hurt or has asthma should do the timing instead." };
        public override string Model => "Only the work done against gravity is counted. A real body also turns a lot of energy into heat. The pace differs by up to 6% between climbs.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "E<sub>p</sub> = mgh", "P = W ÷ Δt", "g = 9,8 m·s⁻²", "1 kW = 1 000 W" };

        protected override void Build()
        {
            Scene.Room = "Stairs";
            Scene.Look(0.15, 2.15, 0, 12.2, 6, 6);
            runner = new Figure(Scene.Add("Learner", 0, 0, -0.1)); runner.Prop.Tap = "mass";
            var board = Scene.Add("RaceClock", -1.95, 3.0, 1.38); board.Tap = "watch";
            display = Scene.Display(board, "Display", 0.5, "FF5A36");
            shout = Scene.Label("", -2.9, 2.15, -0.1, 0.34, "B91C1C");
            size = Scene.Label("18 steps, each 17 cm high and 28 cm deep", 0.6, -0.32, -1.2, 0.2);

            feet.Add(new V3(Foot0 - 0.1, 0, 0)); feet.Add(new V3(Foot0 + 0.05, 0, 0));      // both feet at the start
            for (int i = 0; i < Steps; i++) feet.Add(new V3(FirstRiser + Tread * (i + 0.45), Rise * (i + 1), 0));
            double x = feet[feet.Count - 1].X;
            for (int i = 1; i <= Extra; i++) feet.Add(new V3(x + 0.42 * i, Rise * Steps, 0));
            feet.Add(new V3(x + 0.42 * Extra + 0.12, Rise * Steps, 0));

            how = Choice("pace", "Pace", Paces); how.Visible = () => stage == Stage.Ready;
            mass = Slider("mass", "Mass of the learner", 40, 80, 1, 50 + Random.Next(0, 20), "kg"); mass.Visible = () => stage == Stage.Ready; mass.Enabled = () => Table.Rows.Count == 0;
            var go = Button("go", "Say: ready, steady, go", Go, true); go.Text = () => stage == Stage.Top ? "Back down for another climb" : "Say: ready, steady, go";
            go.Enabled = () => stage == Stage.Ready || stage == Stage.Top && !ticking;
            var watch = Button("watch", "Stopwatch", Watch, true); watch.Text = () => ticking ? "STOP the stopwatch" : "START the stopwatch";
            watch.Visible = () => ticking || stage == Stage.Countdown || stage == Stage.Climbing && !used;
            Read("Stopwatch", () => Fix(Math.Floor(clock * 100) / 100, 2) + " s"); Read("Mass", () => Num(mass.Value) + " kg");

            Table.Columns = new[] { new Column("Pace"), new Column("Mass", "kg", 0), new Column("Steps climbed", "", 0), new Column("Time", "s", 2) };
            Table.Needed = 3; Table.MaxRows = 9;
            Message = "You are the timekeeper. Say go, and have the stopwatch button ready.";
            Ask();
        }

        void Go()
        {
            if (stage == Stage.Top)
            {
                stage = Stage.Ready; steps = trueTime = clock = 0; used = recorded = false; Message = "The learner is back at the bottom. Choose a pace."; return;
            }
            stage = Stage.Countdown; wait = 1.7 + 0.5 * Random.NextDouble(); waited = 0; clock = 0; used = recorded = false; steps = trueTime = 0;
            pace = how.Index; rate = Rates[pace] * (1 + Wobble(0.06));
            Message = "Get ready. Start the stopwatch when you see GO!";
        }

        void Watch()
        {
            if (ticking) { ticking = false; Message = stage == Stage.Top ? "Stopped. Record the time, or time the climb again." : "You stopped the stopwatch before the learner reached the top."; return; }
            ticking = used = true; clock = 0;
            if (stage == Stage.Countdown) Message = "You started too early. Time this climb again.";
            else Message = "Stop the stopwatch when a foot lands on the top yellow step.";
        }

        protected override void Tick(double dt)
        {
            if (ticking) { clock = Math.Min(clock + dt, 99.99); }
            if (stage == Stage.Countdown && (waited += dt) >= wait) { stage = Stage.Climbing; if (!ticking) Message = "GO! Start the stopwatch."; }
            double last = Steps + Extra + 0.5;
            if (stage == Stage.Climbing || stage == Stage.Top)
            {
                double before = steps;
                // Speeds up from rest in the first half second, and slows down on the landing.
                double going = stage == Stage.Climbing ? Math.Min(1, 0.35 + trueTime * 1.6) : Math.Max(0.12, Math.Min(1, (last - steps) / 4));
                steps = Math.Min(last, steps + rate * going * dt);
                if (stage == Stage.Climbing)
                {
                    trueTime += dt;
                    if (steps >= Steps && before < Steps)
                    {
                        trueTime -= dt * (steps - Steps) / Math.Max(1e-9, steps - before);
                        stage = Stage.Top;
                        if (!used) Message = "The learner is at the top, but you didn't start the stopwatch. Try again.";
                    }
                }
            }
            Move(dt);
            display.Text = Fix(Math.Floor(clock * 100) / 100, 2) + " s";
            shout.Visible = stage == Stage.Countdown || stage == Stage.Climbing && trueTime < 1.1;
            shout.Text = stage == Stage.Climbing ? "GO!" : waited < wait * 0.5 ? "Ready…" : "Steady…";
            Reask();
        }

        // ---- the walk: each foot stays where it lands while the other swings over it
        void Move(double dt)
        {
            bool still = stage == Stage.Ready || stage == Stage.Countdown;
            int n = (int)Math.Floor(steps); double u = steps - n;                 // foot n+1 stands, foot n swings to n+2
            V3 Foot(int i) => feet[Math.Min(feet.Count - 1, Math.Max(0, i))];
            V3 from = Foot(n), stand = Foot(n + 1), to = Foot(n + 2);
            double lift = steps > 0 && steps < Steps + Extra + 0.4 ? 0.1 + 0.05 * pace : 0, s = u * u * (3 - 2 * u);
            var swing = from + (to - from) * s + V3.Up * (lift * Math.Sin(Math.PI * u) + Math.Max(0, to.Y - from.Y) * (Math.Sin(Math.PI * Math.Min(1, u * 1.15)) * 0.25));
            V3 a = (from + stand) * 0.5, b = (stand + to) * 0.5, mid = a + (b - a) * u;
            var hip = new V3(mid.X + 0.05 * (still ? 0 : 1), mid.Y + 0.8 + (still ? 0.04 : 0.02 * Math.Sin(2 * Math.PI * u)), 0);
            // Move the model so that its origin follows the learner, and pose the feet around it.
            var root = new V3(hip.X, mid.Y, 0); runner.Prop.At = root + new V3(0, 0, -0.1);
            bool odd = n % 2 != 0; var ankle = new V3(0, 0.08, 0);
            var standing = stand - root + ankle; var moving = swing - root + ankle;
            runner.Pose(hip - root, odd ? standing : moving, odd ? moving : standing, still ? 4 : 8 + 5 * pace);
            double way = (odd ? -1 : 1) * Math.Cos(Math.PI * u), wide = still || steps >= Steps + Extra + 0.4 ? 0 : 22 + 12 * pace;
            armSwing = Ease(armSwing, way * wide, 14, dt); double bend = still ? 12 : 30 + 28 * pace;
            armBend = Ease(armBend, bend, 6, dt);
            runner.Arm("L", armSwing, armBend); runner.Arm("R", -armSwing, armBend);
        }
        double armSwing, armBend = 12;

        protected override Cell[] Measure()
        {
            if (stage != Stage.Top || ticking) { Message = ticking ? "Stop the stopwatch first." : "Time a climb first."; return null; }
            if (!used || clock < 0.5) { Message = "There is no time on the stopwatch. Time the climb again."; return null; }
            if (recorded) { Message = "This climb is already in the table."; return null; }
            double off = clock - trueTime;
            if (Math.Abs(off) > 1.5) { Message = $"Your time is {Num(Math.Abs(off), 1)} s too {(off > 0 ? "long" : "short")}. Time this pace again."; return null; }
            recorded = true;
            Message = Math.Abs(off) <= 0.35 ? "Recorded. Good timing." : $"Recorded, but your time is {Num(Math.Abs(off), 1)} s too {(off > 0 ? "long" : "short")}. Time this pace again to improve it.";
            return new Cell[] { Paces[pace], mass.Value, Steps, Math.Round(clock, 2) };
        }

        // ---- results
        int Fast { get { int best = -1; for (int i = 0; i < Table.Rows.Count; i++) if (best < 0 || Table.Rows[i][3].Number < Table.Rows[best][3].Number) best = i; return best; } }
        double M => Table.Rows.Count > 0 ? Table.Rows[Fast][1].Number : sampleMass;
        double Time => Table.Rows.Count > 0 ? Table.Rows[Fast][3].Number : sampleTime;
        const double H = Steps * Rise;
        double Work => M * G * H;

        void Reask()
        {
            string who = Table.Rows.Count > 0 ? $"In your row {Fast + 1}" : "In one climb";
            work.Ask = $"The learner has a mass of {Num(M)} kg. Calculate the work the learner does against gravity to climb all the stairs.";
            power.Ask = $"{who}, the learner took {Fix(Time, 2)} s. Calculate the average power.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Definition of power", Marks = 1, Ask = "What is power?",
                Options = new[] { "The rate at which work is done", "The total work done", "The force needed to do work" }, Right = 0,
                Why = "Power is the rate at which work is done or energy is transferred: P = W ÷ Δt.", Slips = { new Slip { Option = 1, Code = "work-for-power", Help = "Power also depends on time." } }
            });
            Questions.Add(height = new Question
            {
                Concept = "Vertical height", Marks = 2, Unit = "m", Within = 0.01, Ask = "Calculate the vertical height of the stairs. There are 18 steps, each 17 cm high and 28 cm deep.",
                Answer = () => H,
                Slips =
                {
                    new Slip { Code = "used-depth", Value = () => Steps * Tread, Help = "The depth of a step does not raise the learner. Use its height." },
                    new Slip { Code = "cm-not-m", Value = () => H * 100, Help = "Give the answer in metres." },
                    new Slip { Code = "along-the-slope", Value = () => Steps * Math.Sqrt(Rise * Rise + Tread * Tread), Help = "Gravity acts vertically, so use only the vertical height." }
                },
                Working = () => new[] { "h = 18 × 0,17", "= 3,06 m" }
            });
            Questions.Add(work = new Question
            {
                Concept = "Work against gravity", Marks = 3, Unit = "J", Within = 0.02, Answer = () => Work,
                Slips =
                {
                    new Slip { Code = "forgot-g", Value = () => M * H, Help = "Mass is not a force. Find the weight first." },
                    new Slip { Code = "used-depth", Value = () => M * G * Steps * Tread, Help = "Use the vertical height, not the horizontal distance." }
                },
                Working = () => new[] { "W = mgh", $"= ({Num(M)})(9,8)(3,06)", $"= {Num(Work)} J" }
            });
            Questions.Add(power = new Question
            {
                Concept = "Average power", Marks = 3, Unit = "W", Within = 0.02, Answer = () => Work / Time,
                Slips =
                {
                    new Slip { Code = "times-time", Value = () => Work * Time, Help = "Power is work divided by time." },
                    new Slip { Code = "forgot-g", Value = () => M * H / Time, Help = "Use the weight, mg, and not only the mass." },
                    new Slip { Code = "time-over-work", Value = () => Time / Work, Help = "Power is work divided by time, not the other way round." }
                },
                Working = () => new[] { "P = W ÷ Δt", $"= {Num(Work)} ÷ {Num(Time)}", $"= {Num(Work / Time)} W" }
            });
            Questions.Add(new Question
            {
                Concept = "Work and power compared", Marks = 2, Ask = "The same learner walks and then runs up the stairs. How do the work against gravity and the average power compare?",
                Options = new[] { "More work and more power when running", "The same work, but more power when running", "The same work and the same power" }, Right = 1,
                Why = "The weight and the height are the same, so the work is the same. Running takes less time, so the power is greater.",
                Slips = { new Slip { Option = 0, Code = "work-depends-on-time", Help = "W = mgh. Which of these changes when the learner runs?" }, new Slip { Option = 2, Code = "power-without-time", Help = "The work is the same, but look at your times." } }
            });
            Questions.Add(new Question
            {
                Concept = "Timing error", Marks = 2, Ask = "A timekeeper starts the stopwatch late but stops it at the right moment. How does this change the calculated power?",
                Options = new[] { "It is too low", "It is too high", "It does not change" }, Right = 1,
                Why = "The measured time is too short. Dividing the same work by a shorter time gives a power that is too high.",
                Slips = { new Slip { Option = 0, Code = "error-direction", Help = "Is the measured time too long or too short? What does that do to W ÷ Δt?" }, new Slip { Option = 2, Code = "error-ignored", Help = "The time is wrong. Where does time appear in the formula?" } }
            });
        }
    }
}
