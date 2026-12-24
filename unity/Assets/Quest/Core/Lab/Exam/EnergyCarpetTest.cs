using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// An experiment: a spring launcher gives a block different kinetic energies at A, and learners measure how far it slides
    /// on a carpet. It stands on the bench, where 1 unit is 10 cm. The learner's own runs make the graph.
    /// </summary>
    public class EnergyCarpetTest : ExamProblem
    {
        const double G = 9.8, Units = 10, Pushed = 0.06, Rougher = 1.5;    // m·s⁻², units in 1 m, m that the spring pushes, times the friction
        double mu, rub, mass;                               // friction coefficient, N, kg
        bool rough;                                         // the rougher carpet of the last question
        readonly SortedDictionary<double, double> runs = new SortedDictionary<double, double>();    // J at A, m
        double At => dial.Value;                            // kinetic energy at A, in J
        double Rub => rub * (rough ? Rougher : 1);
        double Speed => Math.Sqrt(2 * At / mass);
        double Leaves => Math.PI / 2 * Pushed / Speed;
        double Slides => mass * Speed / Rub;

        LabSlider dial; Prop launcher, block; EnergyArrow velocity; EnergyForces board; Sign other; Question forces, friction, slope;
        readonly List<(double energy, Shape pin, Sign sign)> pins = new List<(double, Shape, Sign)>();

        public override string Id => "exam-energy-carpet-test";
        public override string Title => "How far does the block slide? A graph";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "Give a block different kinetic energies, measure how far it slides, and find the frictional force from a graph.";
        public override string[] Problem => new[]
        {
            "Learners investigate how the kinetic energy of a block affects the distance that it slides. A spring launcher pushes the block onto a rough horizontal carpet. The block leaves the launcher at point A and comes to rest on the carpet.",
            "The dial of the launcher sets the kinetic energy of the block at A. The learners use the same block and the same carpet each time. They draw a graph of the distance from A against the kinetic energy at A.",
            $"The coefficient of kinetic friction between the block and the carpet is {Num(mu)}. Do your own runs on the Scene tab: the graph grows with each run. Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 5" };
        public override string Model => "Every run here is perfect, so the points lie exactly on a line. In a real experiment they lie close to it. The block has a metal core, so it is heavier than wood.";
        public override string[] DataSheet => new[] { "W<sub>net</sub> = ΔE<sub>k</sub>", "W = FΔx cos θ", "E<sub>k</sub> = ½mv²", "f<sub>k</sub> = μ<sub>k</sub>N", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mu = new[] { 0.4, 0.45, 0.5 }[Random.Next(3)]; rub = new[] { 4, 4.8, 5 }[Random.Next(3)]; mass = rub / (mu * G);
            Scene.Look(3.15, 1.9, 0, 17.6, 5, 7);
            Scene.Add("EnergyCarpet"); launcher = Scene.Add("EnergyLauncher"); block = Scene.Add("EnergyBlock"); block.Tap = "play";
            for (int i = 0; i <= 4; i++) Scene.Label(Num(i * 0.2) + (i == 4 ? " m" : ""), i * 2, 0.02, -1.55, 0.34, "475569");
            Scene.Point("A", 0, 1.2, -0.45, 0.42); Scene.Shape("B45309", 1, true).Tube(new[] { new V3(0, 0.05, -0.75), new V3(0, 0.9, -0.45) }, 0.025, 5);
            velocity = new EnergyArrow(Scene, "v", "047857", 0.06, 0.4);
            for (int i = 1; i <= 6; i++)
            {
                double x = i * 0.5 / rub * Units; var pin = Scene.Shape("1D4ED8", 1, true); pin.Tube(new[] { new V3(x, 0.05, 0.62), new V3(x, 1.15, 0.62) }, 0.03, 6);
                pins.Add((i * 0.5, pin, Scene.Label(Num(i * 0.5) + " J", x, 1.35, 0.62, 0.32, "1D4ED8")));
            }
            board = new EnergyForces(Scene, 1.25 / (mass * G), 0.05, 0.36, ("N", "1D4ED8"), ("w", "6D28D9"), ("f", "B91C1C")); board.OnBoard("Forces on the block", new V3(6.3, 4.1, 0.9), 4.4, 3.9);
            other = Scene.Label("A rougher carpet", 1.6, 3.4, 0.6, 0.45, "B45309");
            dial = Slider("dial", "Kinetic energy at A", 0.5, 3, 0.5, 1, "J", () => { rough = false; Ready(); });
            Ask();
            Timeline(1, 0.3); SetEnd(Leaves + Slides);
            Read("Distance from A", () => Num(Math.Max(0, Where(Now).x), 3) + " m");
            ReadAfter(friction, "Frictional force", () => Num(Rub) + " N");
            Message = "Choose a kinetic energy and press Play. Do at least three runs, then look at the graph. The picture is slower than the real run.";
        }

        void Ready() { SetEnd(Leaves + Slides); Freeze(() => 0, "Press Play to launch the block with this kinetic energy.")(); }
        void Set(double energy, bool other) { rough = other; dial.Value = energy; SetEnd(Leaves + Slides); }
        void Fill() { for (int i = 1; i <= 6; i++) runs[i * 0.5] = i * 0.5 / rub; }
        Action With(double energy, bool other, Action then, bool fill = false) => () => { Set(energy, other); if (fill) Fill(); then(); };

        /// <summary>The block's distance from A in m, and its speed. The spring pushes it first.</summary>
        (double x, double v) Where(double t)
        {
            if (t < Leaves) { double w = Speed / Pushed; return (-Pushed * Math.Cos(w * t), Speed * Math.Sin(w * t)); }
            double u = Math.Min(Slides, t - Leaves); return (Speed * u - Rub / mass * u * u / 2, Speed - Rub / mass * u);
        }

        protected override void Pose(double dt)
        {
            var (x, v) = Where(Now); if (Now >= End - 1e-9 && !rough) runs[At] = At / rub;
            block.At = new V3(x * Units, 0.032, 0); launcher["Plunger"].Move = new V3(Math.Min(0, x) * Units, 0, 0);
            velocity.Show(new V3(x * Units + 0.45, 1.0, 0), new V3(v * 0.75, 0, 0), v > 0.05 && Now < End);
            foreach (var p in pins) p.pin.Visible = p.sign.Visible = runs.ContainsKey(p.energy);
            board.Show(forces.Closed, new V3(0, mass * G, 0), new V3(0, -mass * G, 0), new V3(-rub, 0, 0));
            other.Visible = rough;
        }

        public override Graph Graph()
        {
            if (runs.Count == 0) return null;
            var g = new Graph { Title = "Distance against kinetic energy at A", X = "Kinetic energy at A (J)", Y = "Distance from A (m)", MinX = 0, MaxX = 3, MinY = 0, MaxY = 0.8 };
            g.Series.Add(new Series { Name = rough ? "First carpet" : "", Colour = "1D4ED8", Fit = runs.Count > 1, Points = runs.Select(r => (r.Key, r.Value)).ToList() });
            if (rough && slope.Closed) g.Series.Add(new Series { Name = "Rougher carpet", Colour = "B45309", Line = true, Points = { (0, 0), (3, 3 / (rub * Rougher)) } });
            return g;
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.Theorem("1.1", With(2, false, Run(() => Leaves, () => End, "One force has a component along the motion here. What does its work do to the kinetic energy?"))));
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Independent variable", Marks = 1, Ask = "What is the independent variable in this investigation?",
                Options = new[] { "The kinetic energy of the block at A", "The distance that the block slides", "The mass of the block", "The type of carpet" },
                Why = "The learners choose the kinetic energy for each run. The distance depends on it. The block and the carpet are controlled variables.",
                Slips = { new Slip { Option = 1, Code = "dependent-variable", Help = "The distance is what they measure: the dependent variable." }, new Slip { Option = 2, Code = "controlled-variable", Help = "They keep the mass the same: a controlled variable." }, new Slip { Option = 3, Code = "controlled-variable", Help = "They keep the carpet the same: a controlled variable." } }
            });
            Questions.Add(forces = new Question
            {
                Number = "1.3", Concept = "Forces while it slides", Marks = 3, Ask = "On paper, draw a labelled free-body diagram for the block while it slides on the carpet, after it has left the launcher. Then choose every force that is on your diagram.",
                Options = new[] { "The gravitational force (weight), downwards", "The normal force, upwards", "The kinetic frictional force, opposite to the motion", "The force of the spring, in the direction of motion", "The force of its motion, forwards" },
                Rights = new[] { 0, 1, 2 },
                Why = "The spring stops pushing at A. After that, only the Earth and the carpet exert forces on the block. Friction is the net force, and it slows the block down.",
                Slips = { new Slip { Option = 3, Code = "force-after-contact", Help = "The spring doesn't touch the block after A." }, new Slip { Option = 4, Code = "force-of-motion", Help = "Motion is not a force. The block moves on because of its inertia." } },
                Show = With(2, false, Run(() => 0, () => End, "Watch the spring. Does it still touch the block after point A?")),
                Prove = With(2, false, Freeze(() => Leaves + Slides * 0.4, "The free-body diagram is in the scene now."))
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Shape of the graph", Marks = 2, Ask = "The graph is a straight line through the origin. What does this tell you?",
                Options = new[]
                {
                    "The distance is directly proportional to the kinetic energy, because the frictional force is constant", "The distance is directly proportional to the speed at A",
                    "The distance is inversely proportional to the kinetic energy", "The frictional force gets larger when the kinetic energy is larger"
                },
                Why = "The work done by friction removes all the kinetic energy: fΔx = E<sub>k</sub>. With a constant f, Δx is directly proportional to E<sub>k</sub>.",
                Slips =
                {
                    new Slip { Option = 1, Code = "energy-for-speed", Help = "Look at the label of the horizontal axis. Is it speed?" }, new Slip { Option = 2, Code = "inverse-graph", Help = "If one quantity gets larger, what happens to the other one on this graph?" },
                    new Slip { Option = 3, Code = "friction-changes", Help = "Friction depends on μ and the normal force. Do these change from run to run?" }
                },
                Show = With(3, false, Freeze(() => End, "All six runs are on the graph now. Compare the distances for 1 J, 2 J and 3 J."), true)
            });
            Questions.Add(friction = new Question
            {
                Number = "1.5", Concept = "Friction from the graph", Marks = 4, Unit = "N", Ask = "Use the graph and the work–energy theorem to calculate the magnitude of the frictional force on the block.",
                Answer = () => rub, Within = 0.04,
                Slips = { new Slip { Code = "gradient-for-force", Value = () => 1 / rub, Help = "That is the gradient of this graph, Δx/E<sub>k</sub>. Start with fΔx = E<sub>k</sub>. How do you get f from the gradient?" }, new Slip { Code = "multiplied-axes", Value = () => 4 / rub, Help = "It looks as if you multiplied the energy by the distance. Start with fΔx = E<sub>k</sub>." } },
                Working = () => new[] { $"Read one point from the line: E<sub>k</sub> = 2 J and Δx = {Num(2 / rub, 3)} m", "W<sub>net</sub> = ΔE<sub>k</sub>", $"f({Num(2 / rub, 3)}) cos 180° = 0 − 2", $"f = {Num(rub)} N", "It is also 1 ÷ gradient." },
                Show = With(2, false, Freeze(() => End, "Read one point on the line, for example this run of 2 J. Its exact distance is at the top of the scene."), true),
                Prove = With(3, false, Run(() => 0, () => End, "This run has 3 J. Multiply the frictional force by the distance: you get 3 J again."), true)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Mass from the friction", Marks = 3, Unit = "kg", Ask = "Calculate the mass of the block.",
                Answer = () => mass, Within = 0.04,
                Slips =
                {
                    new Slip { Code = "forgot-g", Value = () => rub / mu, Help = "That is the normal force in newtons. It is equal to the weight, mg." }, new Slip { Code = "forgot-mu", Value = () => rub / G, Help = "The frictional force is not equal to the weight. Use f<sub>k</sub> = μ<sub>k</sub>N." },
                    new Slip { Code = "multiplied-mu", Value = () => rub * mu / G, Help = "From f<sub>k</sub> = μ<sub>k</sub>N, do you multiply or divide by μ<sub>k</sub> to find N?" }
                },
                Working = () => new[] { "f<sub>k</sub> = μ<sub>k</sub>N = μ<sub>k</sub>mg", $"{Num(rub)} = ({Num(mu)})m(9,8)", $"m = {Num(mass)} kg" }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Twice the speed", Marks = 2, Ask = "The block leaves A in one run at speed v and in another run at speed 2v. How do the distances compare?",
                Options = new[] { "The second distance is four times the first", "The second distance is twice the first", "The two distances are the same", "The second distance is eight times the first" },
                Why = "E<sub>k</sub> = ½mv², so twice the speed gives four times the kinetic energy. The distance is directly proportional to the kinetic energy.",
                Slips = { new Slip { Option = 1, Code = "energy-for-speed", Help = "The graph has kinetic energy on its axis, not speed. What happens to ½mv² when v doubles?" }, new Slip { Option = 2, Code = "same-friction-same-distance", Help = "The force is the same, but the kinetic energy that it must remove is not." }, new Slip { Option = 3, Code = "cube-speed", Help = "In ½mv² the speed is squared, not cubed." } },
                Show = With(0.5, false, Freeze(() => 0, "Call the speed for 0,5 J v. What kinetic energy does the block have when its speed is 2v?")),
                Prove = With(2, false, Run(() => 0, () => End, "This run has 2 J, so its speed at A is twice the speed for 0,5 J. Compare the two blue marks."), true)
            });
            Questions.Add(slope = new Question
            {
                Number = "1.8", Concept = "A rougher carpet", Marks = 2, Ask = "The learners repeat the investigation with the same block on a ROUGHER carpet. How does the gradient of the new graph compare with the gradient of the first graph?",
                Options = new[] { "It is smaller: friction is larger, so each joule gives a shorter distance", "It is larger: friction is larger, so the line is steeper", "It is the same: the block has the same mass", "It is negative: friction does negative work" },
                Why = "From fΔx = E<sub>k</sub>, the gradient Δx/E<sub>k</sub> is equal to 1/f. A larger frictional force gives a smaller gradient.",
                Slips = { new Slip { Option = 1, Code = "gradient-for-force", Help = "The gradient here is Δx/E<sub>k</sub>. Does a rougher carpet make Δx longer or shorter?" }, new Slip { Option = 2, Code = "mass-only", Help = "The gradient depends on the frictional force. Does μ stay the same?" }, new Slip { Option = 3, Code = "negative-gradient", Help = "Does the block slide further or less far when its kinetic energy increases?" } },
                Show = With(2, false, Freeze(() => End, "This is a run of 2 J on the first carpet. Where would the block stop on a rougher carpet?"), true),
                Prove = With(2, true, Run(() => 0, () => End, "This run also has 2 J, but it stops before the blue mark for 2 J. The new line on the graph is less steep."), true)
            });
        }
    }
}
