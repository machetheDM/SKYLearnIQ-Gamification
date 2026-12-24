using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two bumper cars collide and move apart. A velocity–time graph of one car is given. 1 unit is 1 m. Right is positive.</summary>
    public class MomentumBumperCars : ExamProblem
    {
        const double Hit = 0.6, Contact = 0.2, Stop = 1.75, Half = 0.9;
        double mx, my, u, w;                                // kg, m·s⁻¹: X before and after
        double Y => mx * (u - w) / my;                      // m·s⁻¹: Y after
        double F => mx * (u - w) / Contact;
        double Before => 0.5 * mx * u * u;
        double EndEnergy => 0.5 * mx * w * w + 0.5 * my * Y * Y;

        Prop x, y; Figure dx, dy; MomentumBoard graph, energy; Shape dot; Shape[] bars;
        MomentumArrow vx, vy, fx, fy; Sign nx, ny; LabChoice board;
        Question other, force, after, kind;

        public override string Id => "exam-bumper-cars";
        public override string Title => "Bumper cars and a velocity–time graph";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "One bumper car hits another. Read its graph, find the velocity of the other car and the force, and test if the collision is elastic.";
        public override string[] Problem => new[]
        {
            $"At a fair, bumper car X moves to the right and hits car Y, which is at rest. The mass of car X with its driver is {Num(mx)} kg. The mass of car Y with its driver is {Num(my)} kg.",
            $"The velocity–time graph on the board is for car X, before, during and after the collision. Car X moves at {Num(u)} m·s⁻¹ before the collision and at {Num(w)} m·s⁻¹ after it. The cars touch from 0,6 s to 0,8 s.",
            "After the collision both cars move to the right, separately. Ignore all effects of friction. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P1, question 4", "NSC November 2021 P1, question 4", "NSC November 2016 P1, question 4" };
        public override string Model => "The force between the cars is constant while they touch, so the graph is straight there. Real rubber pushes hardest in the middle of the contact. The motors are off and there is no friction.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", "E<sub>k</sub> = ½mv²" };

        protected override void Build()
        {
            mx = 240 + 20 * Random.Next(0, 3); my = 160 + 10 * Random.Next(0, 4); u = 2.6 + 0.2 * Random.Next(0, 4);
            w = Math.Round(u * (mx - 0.45 * my) / (mx + my), 1);
            Scene.Room = "MomentumFair"; Scene.Look(0.35, 3.0, 0, 13.6, 7, 8);
            x = Scene.Add("MomentumBumperCar", 0, 0, 0, 0, "x"); y = Scene.Add("MomentumBumperCar", 0, 0, 0, 180, "y"); y["Body"].Colour = "DC2626"; x.Tap = y.Tap = "play";
            dx = new Figure(Scene.Add("Learner")); dy = new Figure(Scene.Add("Learner", 0, 0, 0, 180));

            graph = new MomentumBoard(Scene, 0.9, 4.45, 3.6, 0.92);
            graph.Axes("Velocity–time graph of car X", "Time (s)", "Velocity (m·s⁻¹)", 0, 1.8, 0, 3.6);
            graph.TickX(Hit, "0,6"); graph.TickX(Hit + Contact, "0,8"); graph.TickY(0, "0"); graph.TickY(u, Num(u)); graph.TickY(w, Num(w));
            graph.Dashes("94A3B8", 0.025, graph.At(Hit, 0), graph.At(Hit, u)); graph.Dashes("94A3B8", 0.025, graph.At(Hit + Contact, 0), graph.At(Hit + Contact, w)); graph.Dashes("94A3B8", 0.025, graph.At(0, w), graph.At(Hit + Contact, w));
            graph.Line("2563EB", 0.07, graph.At(0, u), graph.At(Hit, u), graph.At(Hit + Contact, w), graph.At(Stop, w));
            dot = graph.Mark("0F172A", 0.11);

            energy = new MomentumBoard(Scene, 0.9, 4.45, 3.6, 0.92);
            energy.Words("Kinetic energy", 0, 1.8, 0.36); energy.Line("334155", 0.035, new V3(-2.7, -1.3, 0), new V3(2.7, -1.3, 0));
            energy.Dashes("7C3AED", 0.03, new V3(-2.7, 1.2, 0), new V3(2.7, 1.2, 0)); energy.Words("total before", -1.75, 1.42, 0.26, "6D28D9");
            string[] colours = { "2563EB", "DC2626", "7C3AED" }, names = { "Car X", "Car Y", "Total" };
            bars = colours.Select(c => energy.Bar(c)).ToArray();
            for (int i = 0; i < 3; i++) energy.Words(names[i], -1.7 + 1.7 * i, -1.65, 0.36, colours[i]);

            nx = Scene.Label($"X: {Num(mx)} kg", 0, 0, 0, 0.32, "1D4ED8"); ny = Scene.Label($"Y: {Num(my)} kg", 0, 0, 0, 0.32, "B91C1C");
            vx = new MomentumArrow(Scene, "v", "059669", "047857", 0.05, 0.28); vy = new MomentumArrow(Scene, "v", "059669", "047857", 0.05, 0.28);
            fx = new MomentumArrow(Scene, "F on X", "EA580C", "C2410C", 0.055, 0.28); fy = new MomentumArrow(Scene, "F on Y", "EA580C", "C2410C", 0.055, 0.28);
            Ask();
            Timeline(Stop, 0.4);
            board = Choice("board", "Board", new[] { "Velocity graph", "Kinetic energy" }); board.Visible = () => kind.Closed;
            ReadAfter(other, "Car Y", () => Num(SpeedY(Now)) + " m·s⁻¹"); ReadAfter(force, "Force", () => Num(Touching ? F : 0) + " N");
            Message = "Press Play. Watch the cars and the dot on the graph together.";
        }

        bool Touching => Now > Hit && Now < Hit + Contact;
        double Share(double t) => Math.Min(1, Math.Max(0, (t - Hit) / Contact));
        double SpeedX(double t) => u + (w - u) * Share(t);
        double SpeedY(double t) => Y * Share(t);
        /// <summary>How far each car has moved since the cars touched.</summary>
        static double Moved(double t, double before, double after)
        { double c = Math.Min(Contact, Math.Max(0, t - Hit)); return before * Math.Min(0, t - Hit) + before * c + (after - before) * c * c / (2 * Contact) + after * Math.Max(0, t - Hit - Contact); }

        protected override void Pose(double dt)
        {
            double ax = -Half + Moved(Now, u, w), ay = Half + Moved(Now, 0, Y), overlap = Math.Max(0, 2 * Half - (ay - ax));
            x.At = new V3(ax, 0, 0); y.At = new V3(ay, 0, 0);
            foreach (var car in new[] { x, y }) car["Bumper"].Scale = new V3(1 - overlap / 2 / Half, 1, 1);
            double jolt = Touching ? Math.Sin(Math.PI * Share(Now)) : 0;
            Sit(dx, x.At, 7 + 12 * jolt); Sit(dy, y.At, 7 - 9 * jolt);

            nx.At = new V3(ax - (overlap > 0 || ay - ax < 2.3 ? 0.2 : 0), 0.12, -1.1); ny.At = new V3(ay + (ay - ax < 2.3 ? 0.2 : 0), 0.12, -1.1);
            vx.Show(new V3(ax - 0.3, 1.62, 0), new V3(SpeedX(Now) * 0.42, 0, 0), !Touching); vy.Show(new V3(ay - 0.3, 1.62, 0), new V3(SpeedY(Now) * 0.42, 0, 0), !Touching);
            fx.Show(new V3(-0.25 + (ax + ay) / 2, 1.62, 0), new V3(-1.1, 0, 0), Touching); fy.Show(new V3(0.25 + (ax + ay) / 2, 1.62, 0), new V3(1.1, 0, 0), Touching);
            MomentumBoard.Put(dot, graph.At(Now, SpeedX(Now)));

            graph.Prop.Visible = board.Index == 0; energy.Prop.Visible = board.Index == 1;
            double ex = 0.5 * mx * SpeedX(Now) * SpeedX(Now), ey = 0.5 * my * SpeedY(Now) * SpeedY(Now), k = 2.5 / Before; double[] e = { ex, ey, ex + ey };
            for (int i = 0; i < 3; i++) { double c = -1.7 + 1.7 * i; MomentumBoard.Stretch(bars[i], new V3(c - 0.4, -1.3, 0), new V3(c + 0.4, -1.3 + e[i] * k, 0)); }
        }

        static void Sit(Figure f, V3 at, double lean)
        { f.Prop.At = at; f.Pose(new V3(-0.18, 0.53, 0), new V3(0.4, 0.28, 0), new V3(0.44, 0.28, 0), lean); f.Arm("L", 34, 42); f.Arm("R", 38, 38); }

        Action On(int i, Action then) => () => { board.Index = i; then(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Elastic collision", Marks = 2, Ask = "What is meant by an elastic collision?",
                Options = new[] { "A collision in which both the total momentum and the total kinetic energy are conserved", "A collision in which the total momentum is conserved", "A collision after which the objects move apart", "A collision in which each object keeps its own kinetic energy" },
                Why = "Total momentum is conserved in every collision of an isolated system. In an elastic collision the total kinetic energy is conserved too.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-reason", Help = "That is true for inelastic collisions as well. What else is conserved in an elastic collision?" },
                    new Slip { Option = 2, Code = "bounce-means-elastic", Help = "Objects can move apart and still lose kinetic energy." },
                    new Slip { Option = 3, Code = "each-not-total", Help = "One object can give kinetic energy to the other. Think of the total." }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Contact time from the graph", Marks = 1, Unit = "s", Ask = "Use the graph. For how long are the cars in contact with each other?",
                Answer = () => Contact,
                Slips = { new Slip { Code = "end-time", Value = () => Hit + Contact, Help = "That is when the contact ends. When does it start?" }, new Slip { Code = "start-time", Value = () => Hit, Help = "That is when the contact starts. When does it end?" } },
                Working = () => new[] { "The velocity of car X changes only while car Y pushes on it.", "Δt = 0,8 − 0,6 = 0,2 s" },
                Show = On(0, Run(() => Hit - 0.4, () => Hit + Contact + 0.4, "Watch the dot when the cars touch. Which part of the graph is the collision?"))
            });
            Questions.Add(other = new Question
            {
                Number = "1.3", Concept = "Velocity of car Y", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the velocity of car Y immediately after the collision.",
                Answer = () => Y,
                Slips =
                {
                    new Slip { Code = "forgot-x-after", Value = () => mx * u / my, Help = "Car X still moves after the collision, so it still has momentum." },
                    new Slip { Code = "locked-together", Value = () => mx * u / (mx + my), Help = "The cars do not lock together. They have different velocities after the collision." },
                    new Slip { Code = "sign-of-x", Value = () => mx * (u + w) / my, Help = "Car X moves to the right before and after. Both of its velocities are positive." }
                },
                Working = () => new[] { "Right is positive. Σp<sub>i</sub> = Σp<sub>f</sub>", "m<sub>X</sub>v<sub>Xi</sub> + m<sub>Y</sub>v<sub>Yi</sub> = m<sub>X</sub>v<sub>Xf</sub> + m<sub>Y</sub>v<sub>Yf</sub>", $"({Num(mx)})({Num(u)}) + ({Num(my)})(0) = ({Num(mx)})({Num(w)}) + ({Num(my)})v<sub>Yf</sub>", $"v<sub>Yf</sub> = {Num(Y)} m·s⁻¹" },
                Show = On(0, Run(() => Hit - 0.5, () => Hit + 0.8, "Car X becomes slower and car Y starts to move. Which car loses momentum, and which car gets it?")),
                Prove = On(0, Freeze(() => Hit + 0.6, "Read the velocity of car Y at the top of the scene."))
            });
            Questions.Add(force = new Question
            {
                Number = "1.4", Concept = "Average net force", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the average net force that car X exerts on car Y during the collision.",
                Answer = () => F,
                Slips =
                {
                    new Slip { Code = "no-time", Value = () => F * Contact, Help = "That is the change in momentum. Divide it by the contact time." },
                    new Slip { Code = "wrong-time", Value = () => F * Contact / 0.8, Help = "Use only the time during which the cars touch." },
                    new Slip { Code = "final-momentum", Value = () => mx * u / Contact, Help = "Use the change in momentum of one car, final minus initial." },
                    new Slip { Code = "times-time", Value = () => F * Contact * Contact, Help = "F<sub>net</sub> = Δp ÷ Δt. You multiplied by the time." },
                    new Slip { Code = "sign-for-magnitude", Value = () => -F, Help = "The magnitude has no sign." }
                },
                Working = () => new[] { "For car X, right is positive:", "F<sub>net</sub>Δt = mv<sub>f</sub> − mv<sub>i</sub>", $"F<sub>net</sub>(0,2) = ({Num(mx)})({Num(w)}) − ({Num(mx)})({Num(u)})", $"F<sub>net</sub> = −{Num(F)} N on car X", $"By Newton's third law, car X exerts {Num(F)} N on car Y." },
                Show = On(0, Freeze(() => Hit + Contact / 2, "The cars push each other now. The forces are equal in size. You can use the change in momentum of X or of Y.")),
                Prove = On(0, Freeze(() => Hit + Contact / 2, "The cars touch. Read the force at the top of the scene."))
            });
            Questions.Add(after = new Question
            {
                Number = "1.5", Concept = "Total kinetic energy after", Marks = 3, Unit = "J", Ask = "Calculate the total kinetic energy of the two cars after the collision.",
                Answer = () => EndEnergy,
                Slips =
                {
                    new Slip { Code = "one-car", Value = () => 0.5 * mx * w * w, Help = "That is the kinetic energy of car X only. Add that of car Y." },
                    new Slip { Code = "one-car", Value = () => 0.5 * my * Y * Y, Help = "That is the kinetic energy of car Y only. Add that of car X." },
                    new Slip { Code = "half-left-out", Value = () => 2 * EndEnergy, Help = "E<sub>k</sub> = ½mv². You left out the ½." },
                    new Slip { Code = "added-speeds", Value = () => 0.5 * (mx + my) * (w + Y) * (w + Y), Help = "Calculate the kinetic energy of each car with its own mass and velocity. Then add." }
                },
                Working = () => new[] { "ΣE<sub>k</sub> = ½m<sub>X</sub>v<sub>Xf</sub>² + ½m<sub>Y</sub>v<sub>Yf</sub>²", $"= ½({Num(mx)})({Num(w)})² + ½({Num(my)})({Num(Y)})²", $"= {Num(0.5 * mx * w * w, 1)} + {Num(0.5 * my * Y * Y, 1)}", $"= {Num(EndEnergy, 0)} J" },
                Show = On(0, Freeze(() => Hit + 0.7, "Both cars move now. Which masses and velocities do you need?"))
            });
            Questions.Add(kind = new Question
            {
                Number = "1.6", Concept = "Elastic or inelastic", Marks = 2, Ask = "Calculate the total kinetic energy before the collision too. Is the collision elastic or inelastic?",
                Options = new[] { "Inelastic: the total kinetic energy after the collision is less than before it", "Elastic: the total momentum before and after the collision is the same", "Elastic: the cars do not lock together", "Inelastic: car X loses momentum" },
                Why = "The total kinetic energy is not conserved. Some of it changes to heat and sound when the rubber is squeezed.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-reason", Help = "The total momentum is the same in inelastic collisions too. Compare the kinetic energies." },
                    new Slip { Option = 2, Code = "bounce-means-elastic", Help = "Moving apart does not prove that kinetic energy is conserved. Calculate it." },
                    new Slip { Option = 3, Code = "momentum-reason", Help = "In every collision one object loses momentum and the other gains it. Give a reason about energy." }
                },
                Show = On(0, Freeze(() => Hit - 0.5, "Before the collision only car X has kinetic energy. Calculate it with the velocity on the graph.")),
                Prove = On(1, Run(() => Hit - 0.3, () => Stop, "The purple bar is the total kinetic energy. After the collision it does not reach the dashed line again."))
            });
        }
    }
}
