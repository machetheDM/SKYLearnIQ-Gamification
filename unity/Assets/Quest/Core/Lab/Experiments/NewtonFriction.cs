using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// A winch pulls a block along a rough board with a spring balance. Positions are in units of 10 cm. The balance shows the
    /// pull. While the block is at rest, and while it moves at constant velocity, the pull is equal to the friction.
    /// </summary>
    public class NewtonFriction : Experiment
    {
        const double G = 9.8, Wood = 1, Piece = 0.5;                  // kg
        const double Size = 0.8, PerNewton = 0.1 * Size;                 // how far the balance stretches, in units per newton
        const double StartX = -4.2, Top = 0.3, Slide = 2.4, WinchX = 4.75, Force = 0.052, Drag = 0.13, Wider = 3;
        static readonly double[] Speeds = { 2, 8 };                      // cm·s⁻¹
        enum Stage { Ready, Holding, Sliding, Done }

        readonly double[] still = new double[2], moving = new double[2];     // the coefficients: wood, sandpaper
        double limit, kinetic, wound, pull, peak, clock, slideTime, shake, shown;
        bool paused, results;
        Stage stage;
        List<(double, double)> trace = new List<(double, double)>();
        double qPull, qLimit, qMass, qMu;

        Prop runway, block, balance, winch;
        readonly Prop[] pieces = new Prop[4];
        LabSlider load; LabChoice side, speed, surface;
        Shape cord; V3 cordFrom, cordTo;
        AtpForcesBoard board; AtpForcesVector nArrow, wArrow, fArrow, rArrow; Sign nName, wName, fName, rName, kind;
        AtpForcesArrow drag;

        public override string Id => "newton-friction";
        public override string Title => "Static and kinetic friction";
        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Measure the friction on a block just before it moves and while it slides, and find what the friction depends on.";
        public override string[] Method => new[]
        {
            "Start the winch. Watch the spring balance while the block is still at rest.",
            "The yellow rider stays at the largest pull. The red pointer shows the pull now, while the block slides at constant velocity.",
            "Record. Change the mass on the block and do it again, until you have four different loads.",
            "Turn the block on its narrow side and pull it again. Then change the speed, or the surface.",
            "Look at the graph of friction against normal force."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Normal force, changed with mass pieces. Later: the area of contact, the speed, the surface"), ("Dependent", "Maximum static friction and kinetic friction"), ("Controlled", "For the first four runs: same surface, same side of the block, same speed")
        };
        public override string[] Safety => new[] { "Keep fingers and hair away from the winch and its cord.", "Keep feet away from the edge of the bench: the mass pieces can fall." };
        public override string Model => "The board is equally rough everywhere. On a real board the balance shakes more, and the friction changes a little from run to run by more than here. The coefficients are typical, not those of a certain kind of wood.";
        public override string[] DataSheet => new[] { "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N", "f<sub>k</sub> = μ<sub>k</sub>N", "w = mg", "g = 9,8 m·s⁻²", "Mass of the block: 1 kg", "Mass of each mass piece: 0,5 kg" };

        protected override void Build()
        {
            moving[0] = 0.22 + 0.01 * Random.Next(0, 7); still[0] = moving[0] + 0.11 + 0.01 * Random.Next(0, 4);
            moving[1] = 0.44 + 0.01 * Random.Next(0, 5); still[1] = moving[1] + 0.11 + 0.01 * Random.Next(0, 3);
            qLimit = 40 + 5 * Random.Next(0, 5); qPull = qLimit - 12 - Random.Next(0, 8); qMass = 20 + 5 * Random.Next(0, 5); qMu = new[] { 0.2, 0.25, 0.3, 0.35 }[Random.Next(4)];

            Scene.Look(-0.3, 3.85, 0, 16.4, 4, 8);
            runway = Scene.Add("AtpForcesRunway"); block = Scene.Add("AtpForcesBlock"); balance = Scene.Add("AtpForcesBalance"); winch = Scene.Add("AtpForcesWinch", WinchX);
            balance.Scale = Size; balance.Tap = winch.Tap = "go"; block.Tap = "load";
            for (int i = 0; i < 4; i++) { pieces[i] = Scene.Add("AtpForcesMass"); pieces[i].Tap = "load"; }
            cord = Scene.Shape("1F2937");

            board = new AtpForcesBoard(Scene, new V3(0.2, 4.8, 2.4), 7.2, 4.6, 0.07);
            board.Words("F and f are drawn 3 times longer than N and w", 0, -2.05, 0.23, "475569"); board.Words("Forces on the block", 0, 1.96, 0.36); board.Mark("0F172A", 0.13, 0, 0.12); kind = board.Words("", 0, -1.68, 0.32, "B91C1C");
            nArrow = new AtpForcesVector(Scene, "2563EB", 0.06); wArrow = new AtpForcesVector(Scene, "7C3AED", 0.06); fArrow = new AtpForcesVector(Scene, "059669", 0.06); rArrow = new AtpForcesVector(Scene, "DC2626", 0.06);
            nName = board.Words("", 0, 0, 0.3, "1D4ED8"); wName = board.Words("", 0, 0, 0.3, "6D28D9"); fName = board.Words("", 0, 0, 0.3, "047857"); rName = board.Words("", 0, 0, 0.3, "B91C1C");
            drag = new AtpForcesArrow(Scene, "friction", "DC2626", "B91C1C", 0.06, 0.3);

            var go = Button("go", "Start the winch", Go, true);
            go.Text = () => stage == Stage.Ready ? "Start the winch" : stage == Stage.Done ? "Put the block back" : paused ? "Go on" : "Stop the winch";
            load = Slider("load", "Mass pieces on the block", 0, 4, 1, 0, "", Changed); load.Format = x => $"{Num(x)} ({Num(Mass)} kg in all)";
            side = Choice("side", "Side of the block", new[] { "Flat", "Narrow side" }, Changed); speed = Choice("speed", "Speed of the winch", new[] { "2 cm·s⁻¹", "8 cm·s⁻¹" }, Changed); surface = Choice("surface", "Surface", new[] { "Wood", "Sandpaper" }, Changed);
            load.Enabled = () => stage == Stage.Ready || stage == Stage.Done;
            foreach (var c in new[] { side, speed, surface }) { c.Visible = () => Table.Rows.Count >= 4; c.Enabled = load.Enabled; }
            Read("Pull now", () => Fix(shown, 1) + " N"); Read("Largest pull", () => Fix(peak, 1) + " N");

            Table.Columns = new[] { new Column("Surface"), new Column("Side"), new Column("Speed", "cm·s⁻¹", 0), new Column("N", "N", 1), new Column("Max f<sub>s</sub>", "N", 1), new Column("f<sub>k</sub>", "N", 1) };
            Table.Needed = 6; Table.MaxRows = 12;
            Reset(); Message = "The block is at rest. Start the winch and watch the balance: does the block move at once?";
            Ask();
        }

        double Mass => Wood + Piece * load.Value;
        double Normal => Mass * G;
        double Travelled => stage == Stage.Ready || stage == Stage.Holding ? 0 : Math.Max(0, wound - pull * PerNewton);

        void Reset()
        {
            stage = Stage.Ready; paused = false; wound = pull = peak = shown = clock = slideTime = 0; trace = new List<(double, double)>();
            limit = still[surface.Index] * Normal * (1 + Wobble(0.018)); kinetic = moving[surface.Index] * Normal * (1 + Wobble(0.014));
        }
        void Changed() { Reset(); Message = $"The normal force is now {Num(Normal, 1)} N. Start the winch."; }

        void Go()
        {
            if (stage == Stage.Done) { Reset(); Message = "The block is back at its place. Change something, or pull it again."; return; }
            if (stage == Stage.Ready) { stage = Stage.Holding; results = false; Message = "The spring stretches and the pull grows, but the block stays at rest. So friction must grow too."; return; }
            paused = !paused;
            Message = !paused ? "The winch turns again." : stage == Stage.Holding ? "The block is at rest, so the net force is zero. Compare F and the friction on the board." : "The winch has stopped.";
        }

        protected override void Tick(double dt)
        {
            if (!paused && (stage == Stage.Holding || stage == Stage.Sliding))
            {
                double wind = Speeds[speed.Index] / 10;
                // The winch starts gently: the spring takes at least about 2,5 s to stretch, so that a learner can see static friction grow.
                clock += dt; wound += wind * (stage == Stage.Holding ? Math.Min(1, limit * PerNewton / wind / 2.5) : 1) * dt;
                if (stage == Stage.Holding)
                {
                    pull = wound / PerNewton;
                    if (pull >= limit) { pull = limit; stage = Stage.Sliding; Message = "It slips! The pull that keeps it sliding is smaller than the pull that started it."; }
                }
                else
                {
                    // The spring shortens when the block slips. After that the block keeps up with the winch, at constant velocity.
                    pull = Ease(pull, kinetic, 9, dt); slideTime += dt; shake = Ease(shake, Wobble(0.05), 14, dt);
                    if (Travelled >= Slide || slideTime >= 4.5) { stage = Stage.Done; pull = kinetic; shake = 0; Message = "The block slid at constant velocity, so the net force was zero. Record both forces."; }
                }
                shown = Math.Max(0, pull * (1 + (stage == Stage.Sliding ? shake : 0))); peak = Math.Max(peak, pull);
                if (trace.Count == 0 || clock - trace[trace.Count - 1].Item1 >= 0.05 || stage == Stage.Done) trace.Add((clock, shown));
            }

            bool narrow = side.Index == 1; double half = narrow ? 0.6 : 0.25, x = StartX + Travelled;
            block.At = new V3(x, Top + half, 0); block.Turn = new V3(narrow ? 90 : 0, 0, 0); runway["Sand"].Visible = surface.Index == 1;
            for (int i = 0; i < 4; i++) { pieces[i].Visible = i < load.Value; pieces[i].At = new V3(x + (i % 2 == 0 ? -0.42 : 0.42), Top + 2 * half + 0.3 * (i / 2), 0); }
            var hook = block.Anchor("Hook"); double stretch = shown * PerNewton;
            balance.At = hook + new V3(stretch, 0, 0); balance["Rod"].Move = new V3(-shown * 0.1, 0, 0); balance["Rider"].Move = new V3(-peak * 0.1, 0, 0);
            balance["Spring"].Move = new V3(2.75 - shown * 0.1, 0, 0); balance["Spring"].Scale = new V3(0.39 + shown * 0.1, 1, 1);
            winch["Head"].Move = winch["Drum"].Move = new V3(0, hook.Y - 0.16, 0); winch["Drum"].Turn = new V3(0, 0, -wound / 0.16 * 180 / Math.PI % 360);
            var from = balance.Anchor("Ring"); var to = new V3(WinchX, hook.Y, 0);
            if ((from - cordFrom).Length + (to - cordTo).Length > 0.003) { cordFrom = from; cordTo = to; cord.Tube(new[] { from, to }, 0.02, 6); }

            // ---- the forces: f is equal to F while the block is at rest, and while it slides at constant velocity
            var dot = board.At(0, 0.12, 0.1); bool sliding = stage == Stage.Sliding || stage == Stage.Done; double f = sliding ? kinetic : pull;
            double right = shown * Force * Wider, left = f * Force * Wider;
            nArrow.Show(dot, new V3(0, Normal * Force, 0)); wArrow.Show(dot, new V3(0, -Normal * Force, 0)); fArrow.Show(dot, new V3(shown * Force * Wider, 0, 0)); rArrow.Show(dot, new V3(-f * Force * Wider, 0, 0));
            Put(nName, $"N = {Num(Normal, 1)} N", dot + new V3(0.98, 0.4 + Normal * Force * 0.45, 0), true); Put(wName, $"w = {Num(Normal, 1)} N", dot + new V3(1.0, -0.5 - Normal * Force * 0.35, 0), true);
            Put(fName, $"F = {Fix(shown, 1)} N", right < 1.5 ? dot + new V3(right + 0.9, 0, 0) : dot + new V3(2.4, 0.32, 0), fArrow.Shape.Visible); Put(rName, $"{(sliding ? "Kinetic f" : "Static f")} = {Fix(f, 1)} N", left < 0.8 ? dot + new V3(-left - 1.25, 0, 0) : dot + new V3(-Math.Max(1.4, left - 0.6), 0.32, 0), rArrow.Shape.Visible);
            kind.Text = stage == Stage.Ready ? "At rest, no pull: no friction" : sliding ? "Constant velocity: kinetic friction" : "At rest: static friction"; kind.Colour = stage == Stage.Ready ? "475569" : "B91C1C";
            var low = new V3(x + 0.9, Top + 0.1, -0.75); drag.Show(low, new V3(-f * Drag, 0, 0), new V3(0, -0.34, 0), true, true);
        }
        static void Put(Sign s, string text, V3 at, bool on) { s.Text = text; s.At = at; s.Visible = on; }

        protected override Cell[] Measure()
        {
            if (stage != Stage.Done) { Message = stage == Stage.Ready ? "Start the winch first." : "Wait until the block has slid and the clock stops."; return null; }
            int n = Table.Rows.Count; double cm = Speeds[speed.Index];
            if (Table.Rows.Any(r => r[0].Text == surface.Picked && r[1].Text == Side && r[2].Number == cm && Math.Abs(r[3].Number - Math.Round(Normal, 1)) < 0.05)) { Message = "This run is already in the table. Change something first."; return null; }
            bool turned = side.Index == 1 || Table.Rows.Any(r => r[1].Text != "Flat"), quick = speed.Index == 1 || Table.Rows.Any(r => r[2].Number != Speeds[0]);
            if (n >= 4 && !turned) { Message = "You have enough loads. Now turn the block on its narrow side."; return null; }
            if (n >= 5 && !quick) { Message = "Now change the speed of the winch, and record that run."; return null; }
            results = true;
            Message = n + 1 < 4 ? "Recorded. Now change the mass on the block." : !turned ? "Recorded. Now keep this mass, and turn the block on its narrow side." : !quick ? "Recorded. Now change only the speed." : "Recorded. Compare the rows with the same normal force.";
            return new Cell[] { surface.Picked, Side, cm, Math.Round(Normal, 1), Math.Round(peak, 1), Math.Round(kinetic, 1) };
        }
        string Side => side.Index == 0 ? "Flat" : "Narrow";

        List<(double x, double y)> Points(string on, int column) => Table.Rows.Where(r => r[0].Text == on).Select(r => (r[3].Number, r[column].Number)).ToList();

        public override Graph Graph()
        {
            if (results || trace.Count == 0)
            {
                if (Table.Rows.Count == 0) return null;
                var g = new Graph { Title = "Friction against normal force", X = "Normal force (N)", Y = "Friction (N)", MinX = 0, MinY = 0 };
                foreach (var (on, column, name, colour) in new[] { ("Wood", 4, "wood, maximum static", "DC2626"), ("Wood", 5, "wood, kinetic", "2563EB"), ("Sandpaper", 4, "sandpaper, maximum static", "C2410C"), ("Sandpaper", 5, "sandpaper, kinetic", "0E7490") })
                { var p = Points(on, column); if (p.Count > 0) g.Series.Add(new Series { Name = name, Colour = colour, Points = p, Fit = p.Select(q => q.x).Distinct().Count() > 1 }); }
                return g;
            }
            return new Graph { Title = "Pull on the balance against time", X = "Time (s)", Y = "Pull (N)", MinX = 0, Series = { new Series { Colour = "059669", Line = true, Points = trace } } };
        }

        double Gradient(int column, double without) { var p = Points("Wood", column); return p.Select(q => q.x).Distinct().Count() > 1 ? Quest.Lab.Graph.BestFit(p).gradient : without; }
        double Static => Gradient(4, still[0]);

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Definitions of the forces", Marks = 3, Ask = "Choose every definition that is right.",
                Options = new[]
                {
                    "Normal force: the force which a surface exerts on an object with which it is in contact, and which is perpendicular to the surface",
                    "Static frictional force: the force that opposes the tendency of motion of a stationary object relative to a surface",
                    "Kinetic frictional force: the force that opposes the motion of a moving object relative to a surface",
                    "Static frictional force: the force that keeps an object moving at constant velocity",
                    "Normal force: the force with which the Earth pulls an object towards its centre"
                },
                Rights = new[] { 0, 1, 2 }, Why = "Static means at rest, and kinetic means moving. The pull of the Earth is the weight, not the normal force.",
                Slips = { new Slip { Option = 3, Code = "static-is-moving", Help = "Static means at rest. Friction also never keeps the block moving here: which way does it act?" }, new Slip { Option = 4, Code = "normal-is-weight", Help = "What exerts the normal force: the Earth, or the surface?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Static friction before it moves", Marks = 2, Unit = "N", WithinAmount = 0.05, Ask = $"The maximum static frictional force on a box is {Num(qLimit)} N. A learner pushes the box with a horizontal force of {Num(qPull)} N. How large is the frictional force on the box?",
                Answer = () => qPull,
                Slips = { new Slip { Code = "always-maximum", Value = () => qLimit, Help = "That is the largest value that static friction can have. Does the box move with this push? What is the net force on it?" }, new Slip { Code = "difference", Value = () => qLimit - qPull, Help = "The box does not move. What must the net force on it be?" }, new Slip { Code = "at-rest-no-friction", Value = () => 0, Help = "Without friction, the push would accelerate the box." } },
                Working = () => new[] { $"{Num(qPull)} N is smaller than {Num(qLimit)} N, so the box stays at rest.", "F<sub>net</sub> = 0", $"f<sub>s</sub> = {Num(qPull)} N, opposite to the push" }
            });
            Questions.Add(new Question
            {
                Concept = "Coefficient of static friction from the graph", Marks = 3, Within = 0.07, WithinAmount = 0.02, Ask = "Use the gradient of your graph for wood to find the coefficient of STATIC friction between the block and the wooden board. It has no unit.",
                Answer = () => Static,
                Slips = { new Slip { Code = "kinetic-for-static", Value = () => Gradient(5, moving[0]), Help = "This is the gradient of the other line. Which line shows the friction just before the block moves?" }, new Slip { Code = "upside-down", Value = () => 1 / Static, Help = "Gradient = Δy ÷ Δx. Divide the change in friction by the change in normal force." } },
                Working = () => new[] { "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N", "f<sub>s</sub><sup>max</sup> is on the y-axis and N on the x-axis, so the gradient is μ<sub>s</sub>.", $"μ<sub>s</sub> = Δf<sub>s</sub><sup>max</sup> ÷ ΔN = {Num(Static)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Pull at constant velocity", Marks = 3, Unit = "N", Within = 0.015, Ask = $"A crate of mass {Num(qMass)} kg slides over a level floor. The coefficient of kinetic friction is {Num(qMu)}. Calculate the horizontal force that keeps the crate moving at constant velocity.",
                Answer = () => qMu * qMass * G,
                Slips = { new Slip { Code = "mass-for-normal", Value = () => qMu * qMass, Help = "N is the normal force in newtons, not the mass." }, new Slip { Code = "mu-left-out", Value = () => qMass * G, Help = "This is the normal force. Friction is only a part of it." } },
                Working = () => new[] { $"N = mg = ({Num(qMass)})(9,8) = {Num(qMass * G, 1)} N", $"f<sub>k</sub> = μ<sub>k</sub>N = ({Num(qMu)})({Num(qMass * G, 1)}) = {Num(qMu * qMass * G, 1)} N", "At constant velocity F<sub>net</sub> = 0, so F = f<sub>k</sub>", $"F = {Num(qMu * qMass * G, 1)} N" }
            });
            Questions.Add(new Question
            {
                Concept = "What friction depends on", Marks = 2, Ask = "Use the rows of your table. Which of these change the kinetic frictional force on a block that slides on a level board? Choose every one.",
                Options = new[] { "More mass on the block", "Another kind of surface on the board", "Turning the block, so that a smaller area touches the board", "Pulling the block at a higher constant speed" }, Rights = new[] { 0, 1 },
                Why = "f<sub>k</sub> = μ<sub>k</sub>N. The mass changes N, and the kind of surface changes μ<sub>k</sub>. The area of contact and the speed are not in the equation.",
                Slips = { new Slip { Option = 2, Code = "area-matters", Help = "Compare the flat and the narrow side with the same normal force in your table." }, new Slip { Option = 3, Code = "speed-matters", Help = "Compare two rows with the same normal force and different speeds." } }
            });
        }
    }
}
