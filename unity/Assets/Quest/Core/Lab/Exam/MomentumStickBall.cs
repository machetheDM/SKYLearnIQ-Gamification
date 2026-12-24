using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A hockey stick hits a ball back. The contact time changes from shot to shot, and a graph of final momentum against contact
    /// time is given. 1 unit is 10 cm. Right is positive: the ball comes from the right.
    /// </summary>
    public class MomentumStickBall : ExamProblem
    {
        const double M = 0.16, Radius = 0.36, Before = 0.022, After = 0.03;    // kg, units, s
        static readonly double[] Shots = { 0.008, 0.012, 0.016, 0.02 };         // s
        const double Zero = 0.008, Read2 = 0.02;                                // the two points of the graph
        double v, heavy;                                    // m·s⁻¹, kg
        double Pi => M * v;                                 // its size, to the left
        double F => Pi / Zero;
        double Pf(double t, double mass = M) => F * t - mass * v;
        double Shot => Shots[contact.Index];
        double A => F / M;

        Prop ball, rig; MomentumBoard board;
        LabChoice contact; Shape second, secondDash, dot; Sign secondName, clock;
        MomentumArrow start, impulse, final;
        Question force, speed, bigger;

        public override string Id => "exam-stick-ball";
        public override string Title => "Hockey ball: contact time and final momentum";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A stick hits a ball back with the same force each time, but for longer and longer. Read force and velocity from the graph.";
        public override string[] Problem => new[]
        {
            $"A machine tests hockey sticks. A ball of mass {Num(M * 1000)} g moves horizontally to the left towards the stick. The stick hits it, and the ball moves back to the right.",
            "The test is repeated. The average net force on the ball and the initial velocity of the ball stay the same. Only the contact time between the stick and the ball changes.",
            $"The board shows the final momentum of the ball against the contact time. The graph is a straight line. It passes through the points (0,008 s; 0 kg·m·s⁻¹) and (0,02 s; {Num(Pf(Read2))} kg·m·s⁻¹).",
            "Take right as positive. Ignore the vertical forces."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 4", "NSC November 2020 P1, question 4" };
        public override string Model => "The force is constant while the stick touches the ball. A real stick pushes hardest in the middle of the contact. The ball slides without friction and keeps its shape.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>" };

        protected override void Build()
        {
            v = 10 + 2 * Random.Next(0, 4); if (v == 14) v = 12.5; heavy = 0.22;
            Scene.Room = "MomentumPitch"; Scene.Look(0.6, 5.8, 0, 23.5, 7, 8);
            rig = Scene.Add("MomentumStickRig"); ball = Scene.Add("MomentumHockeyBall"); rig.Tap = ball.Tap = "play";
            board = new MomentumBoard(Scene, 1.3, 7.5, 3.4, 1.45);
            board.Axes("Final momentum against contact time", "Contact time (s)", "Final momentum (kg·m·s⁻¹)", 0, 0.024, -4, 4);
            foreach (double t in new[] { Zero, Read2 }) board.TickX(t, Num(t, 3), t != Zero);
            board.TickY(0, "0"); board.TickY(Pf(Read2), Num(Pf(Read2)));
            board.Dashes("94A3B8", 0.025, board.At(0, Pf(Read2)), board.At(Read2, Pf(Read2))); board.Dashes("94A3B8", 0.025, board.At(Read2, 0), board.At(Read2, Pf(Read2)));
            board.Line("2563EB", 0.06, board.At(Zero, 0), board.At(0.0225, Pf(0.0225))); board.Dashes("2563EB", 0.045, board.At(0, -Pi), board.At(Zero, 0));
            second = board.Line("DC2626", 0.06, board.At(heavy * v / F, 0), board.At(0.0235, Pf(0.0235, heavy))); secondDash = board.Dashes("DC2626", 0.045, board.At(0, -heavy * v), board.At(heavy * v / F, 0)); secondName = board.Words($"{Num(heavy * 1000)} g", 2.45, 0.3, 0.26, "B91C1C");
            dot = board.Mark("0F172A", 0.11);
            start = new MomentumArrow(Scene, "p before", "2563EB", "1D4ED8", 0.09, 0.5); impulse = new MomentumArrow(Scene, "impulse FΔt", "EA580C", "C2410C", 0.09, 0.5); final = new MomentumArrow(Scene, "p after", "059669", "047857", 0.09, 0.5); clock = Scene.Label("", 0, 0, 0, 0.5);
            Ask();
            Timeline(Before + Shots[3] + After, 0.0075, places: 3);
            contact = Choice("contact", "Contact time", Shots.Select(t => Num(t, 3) + " s").ToArray(), () => { SetEnd(Before + Shot + After); }); contact.Set(3);
            Controls.OfType<LabSlider>().First(c => c.Id == "time").Label = "Time in the picture";
            ReadAfter(force, "Net force", () => Num(Touching ? F : 0) + " N"); ReadAfter(speed, "Velocity", () => Num(V) + " m·s⁻¹");
            Message = "Press Play. Choose another contact time and play again. Compare the arrows.";
        }

        bool Touching => Now > Before && Now < Before + Shot;
        double Touch => Math.Min(Shot, Math.Max(0, Now - Before));
        double V => -v + A * Touch;
        /// <summary>Where the ball is, in units from the point at which the stick first touches it.</summary>
        double Place(double now)
        {
            double t = Math.Min(Shot, Math.Max(0, now - Before)), x = now < Before ? v * (Before - now) : -v * t + A * t * t / 2 + (-v + A * t) * Math.Max(0, now - Before - Shot);
            return x * 10;
        }

        protected override void Pose(double dt)
        {
            double x = Place(Now), left = Place(Before + Shot);
            ball.At = new V3(x + Radius, Radius, 0); ball.Turn = new V3(0, 0, -(x / Radius) * 180 / Math.PI % 360);
            // The stick waits, gives way while it stops the ball, pushes it back, and then stops.
            rig["Stick"].Move = new V3(Now < Before ? 0 : Now < Before + Shot ? x : left, 0, 0);
            // Momentum before + impulse = momentum after, head to tail.
            const double size = 1.15; double fromX = 2.6, y = 2.1, pi = -Pi * size, j = F * Touch * size;
            bool met = Now >= Before;
            start.Show(new V3(fromX, y + 1.15, -0.8), new V3(pi, 0, 0));
            impulse.Show(new V3(fromX + pi, y, -0.8), new V3(j, 0, 0), met);
            final.Show(new V3(fromX, y - 1.05, -0.8), new V3(pi + j, 0, 0), met);
            final.Name.Text = Touching ? "p now" : "p after"; impulse.Name.Visible &= j > 0.5; final.Name.Visible &= Math.Abs(pi + j) > 0.4;
            clock.Text = "Contact time " + MechanicsShapes.Fix(Touch, 3) + " s"; clock.At = new V3(-4.4, 1.5, -0.8);
            dot.Visible = met; MomentumBoard.Put(dot, board.At(Touch, Pf(Touch)));
            second.Visible = secondDash.Visible = secondName.Visible = bigger.Closed && showSecond;
        }
        bool showSecond;

        Action Shoot(int i, Action then) => () => { showSecond = false; contact.Index = i; SetEnd(Before + Shot + After); then(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define impulse", Marks = 2, Ask = "Define the term impulse.",
                Options = new[]
                {
                    "The product of the net force acting on an object and the time that the net force acts on the object", "The product of the mass and the velocity of an object",
                    "The net force acting on an object divided by the time that it acts", "The rate of change of momentum of an object"
                },
                Why = "Impulse = F<sub>net</sub>Δt. Its unit is N·s, which is the same as kg·m·s⁻¹.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-for-impulse", Help = "That is momentum." }, new Slip { Option = 2, Code = "force-over-time", Help = "A force that acts for longer gives a larger impulse. Does dividing by time do that?" },
                    new Slip { Option = 3, Code = "net-force-for-impulse", Help = "The rate of change of momentum is the net force." }
                },
                Show = Shoot(3, Run(() => Before - 0.003, () => Before + Shot, "The orange arrow is the impulse. It grows for as long as the stick pushes the ball."))
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Read the graph", Marks = 2, Ask = "What happens to the ball in the test with a contact time of 0,008 s?",
                Options = new[] { "The ball is at rest at the end of the contact", "The ball does not touch the stick", "The ball moves on to the left at the same speed", "The net force on the ball is zero" },
                Why = "The final momentum is zero, so the final velocity is zero. The impulse to the right was just large enough to stop the ball.",
                Slips =
                {
                    new Slip { Option = 1, Code = "zero-means-no-contact", Help = "The contact time is 0,008 s, so they do touch." }, new Slip { Option = 2, Code = "no-change", Help = "Then its final momentum would still be negative. Read the graph at 0,008 s." },
                    new Slip { Option = 3, Code = "force-zero", Help = "The average net force is the same in every test. Which quantity is on the vertical axis?" }
                },
                Show = Shoot(1, Run(() => 0, () => Before, "The ball comes in from the right. Now find 0,008 s on the graph. What is the final momentum there?")),
                Prove = Shoot(0, Run(() => Before - 0.004, () => Before + Zero, "The impulse is as large as the momentum before, but opposite. The ball stops."))
            });
            Questions.Add(force = new Question
            {
                Number = "1.3", Concept = "Net force from the graph", Marks = 3, Unit = "N", Ask = "Calculate the average net force on the ball. Take right as positive.",
                Answer = () => F,
                Slips =
                {
                    new Slip { Code = "one-point-only", Value = () => Pf(Read2) / Read2, Help = "You divided the final momentum by the time. Use the change in momentum, or the gradient between two points." },
                    new Slip { Code = "upside-down", Value = () => (Read2 - Zero) / Pf(Read2), Help = "Gradient = change in momentum ÷ change in time. Yours is upside down." },
                    new Slip { Code = "milliseconds", Value = () => F / 1000, Help = "Check the time. It is in seconds on the graph." }
                },
                Working = () => new[] { "F<sub>net</sub>Δt = p<sub>f</sub> − p<sub>i</sub>, so p<sub>f</sub> = F<sub>net</sub>Δt + p<sub>i</sub>. The gradient of the graph is F<sub>net</sub>.", $"F<sub>net</sub> = ({Num(Pf(Read2))} − 0) ÷ (0,02 − 0,008)", $"= {Num(F)} N, to the right" },
                Show = Shoot(3, Run(() => Before, () => Before + Shot, "The dot moves up the graph while the stick pushes. How fast does the momentum change?")),
                Prove = Shoot(3, Freeze(() => Before + 0.0145, "The stick is pushing the ball now. Read the net force on the scene."))
            });
            Questions.Add(speed = new Question
            {
                Number = "1.4", Concept = "Initial velocity", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the initial velocity of the ball.",
                Answer = () => v,
                Slips =
                {
                    new Slip { Code = "final-velocity", Value = () => Pf(Read2) / M, Help = "That is the final velocity after 0,02 s. Use F<sub>net</sub>Δt = mv<sub>f</sub> − mv<sub>i</sub>." },
                    new Slip { Code = "grams", Value = () => v / 1000, Help = "Change the mass to kilograms." },
                    new Slip { Code = "impulse-is-final", Value = () => F * Read2 / M, Help = "The impulse is the change in momentum, not the final momentum." },
                    new Slip { Code = "sign-for-magnitude", Value = () => -v, Help = "The velocity is negative, but the magnitude has no sign." }
                },
                Working = () => new[] { "Use the point (0,008 s; 0). Right is positive.", "F<sub>net</sub>Δt = mv<sub>f</sub> − mv<sub>i</sub>", $"({Num(F)})(0,008) = 0 − (0,16)v<sub>i</sub>", $"v<sub>i</sub> = −{Num(v)} m·s⁻¹", $"The magnitude is {Num(v)} m·s⁻¹." },
                Show = Shoot(0, Freeze(() => Before - 0.004, "The ball has not reached the stick yet. The blue arrow is its momentum. Which impulse would bring it to rest?")),
                Prove = Shoot(0, Freeze(() => Before - 0.004, "Read the velocity on the scene. It is negative, because the ball moves to the left."))
            });
            Questions.Add(bigger = new Question
            {
                Number = "1.5", Concept = "A ball with a bigger mass", Marks = 3,
                Ask = "The tests are repeated with a ball of bigger mass. The initial velocity and the average net force do not change. Draw the new line on the same axes on paper. Then choose every statement that is true of the new line.",
                Options = new[] { "It is parallel to the first line", "It crosses the time axis at a longer contact time", "It lies below the first line", "It is steeper than the first line", "It crosses the time axis at the same point" },
                Rights = new[] { 0, 1, 2 },
                Why = "The gradient is the net force, which is the same. The initial momentum mv<sub>i</sub> is larger to the left, so the line starts lower. It takes longer to stop the ball.",
                Slips =
                {
                    new Slip { Option = 3, Code = "mass-changes-gradient", Help = "Which quantity is the gradient of this graph? Did it change?" },
                    new Slip { Option = 4, Code = "same-stopping-time", Help = "The heavier ball has more momentum at the start. Does the same impulse stop it?" }
                },
                Show = Shoot(3, Freeze(() => Before, "The stick is about to touch the ball. If the mass is bigger, what happens to the blue arrow? What happens to the orange arrow for each contact time?")),
                Prove = () => { Shoot(3, Run(() => Before, () => Before + Shot, "The red line is for the bigger mass. It has the same gradient, but it lies lower."))(); showSecond = true; }
            });
        }
    }
}
