using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, Newton's laws: the free-body diagram builder. A free-body diagram earns about one mark in six of the Newton's laws
    /// questions in the November papers of 2022 to 2025 (see docs/physical-sciences-grade-11-plan.md). The learner sees a body in one
    /// of ten situations and draws its free-body diagram on the board: a name and a direction for each arrow, all from one dot. The
    /// lab marks it as a memo does: one mark for each force with the right name and direction, less one for each force that isn't
    /// there. Each kind of mistake from the marking guidelines has its own hint. When the diagram is right, the arrows are drawn to
    /// scale with their sizes, and the board shows the equations of Newton's second law that the diagram gives.
    /// </summary>
    public class FreeBodyDiagrams : Experiment, IGrade11
    {
        const double G = 9.8, Mu = 0.3;
        public static readonly string[] Names = { "Weight w", "Normal force N", "Friction f", "Applied force F", "Tension T", "Force of motion", "Net force" };
        static readonly string[] Short = { "w", "N", "f", "F", "T", "F(motion)", "F(net)" };
        static readonly string[] Inks = { "6D28D9", "1D4ED8", "B91C1C", "047857", "C2410C", "475569", "0F172A" }, Colours = { "7C3AED", "2563EB", "DC2626", "059669", "EA580C", "64748B", "1F2937" };
        public const int W = 0, N = 1, F = 2, A = 3, T = 4, Motion = 5, Net = 6;
        public static readonly string[] Ways = { "Up", "Down", "Left", "Right", "Up the slope", "Down the slope", "Perpendicular to the slope, away from it", "Perpendicular to the slope, into it", "At θ above the horizontal, to the right", "At θ below the horizontal, to the right" };
        public const int Up = 0, Down = 1, Left = 2, Right = 3, UpSlope = 4, DownSlope = 5, Away = 6, Into = 7, Above = 8, Below = 9;
        public enum Layout { Floor, Slope, Table }

        /// <summary>One situation: the body, the forces that act on it, and what Newton's second law gives.</summary>
        public class Situation
        {
            public string Name, Story, Body; public Layout Layout; public bool Angle, Rough = true;
            public (int name, int way)[] Forces; public string[] Equations;
            /// <summary>The size of each force in newtons, in the order of Forces.</summary>
            public double[] Sizes;
        }

        public static readonly string[] Order = { "rest", "pulled", "hanging", "smooth", "slope-rest", "angle-pull", "slope-down", "table", "angle-push", "slope-up" };
        readonly Dictionary<string, Situation> all = new Dictionary<string, Situation>();
        double m, mb, theta, alpha, pullF;
        int at, tries; bool done, toScale;
        readonly List<(int name, int way)> drawn = new List<(int, int)>();
        int score, rounds, right;

        Prop floor, crate, slopeCrate, tableCrate, block, table, pulley; NewtonSlope ramp; NewtonString rope, pole, cord;
        AtpForcesBoard board; Sign story, verdict, title; readonly Sign[] equation = new Sign[2];
        readonly List<AtpForcesVector> arrows = new List<AtpForcesVector>(); readonly List<Sign> names = new List<Sign>();
        Sign tag, angleTag; LabChoice situation, force, way, view;

        public override string Id => "free-body-diagrams";
        public override string Title => "Draw the free-body diagram";
        public override string Topic => "Newton's laws and friction";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Draw labelled free-body diagrams in ten situations, from a crate at rest to two bodies joined over a pulley, and see what each diagram says about Newton's second law.";
        public override string[] Method => new[]
        {
            "Read the situation. Find everything that touches the body: a surface, a rope or a string. Then add the force that acts without touching: the weight.",
            "For each force, choose its name and its direction, and add the arrow. Every arrow starts at the dot.",
            "Check your diagram. It is marked as in the exam: one mark for each right arrow, less a mark for each force that isn't there.",
            "When it is right, see the arrows to scale, and the equations that the diagram gives. Then go on to the next situation."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The situation: the surface, the slope, the rope or string, and the motion"), ("Dependent", "The forces on the body and their directions"), ("Controlled", "The body is drawn as a dot, and every force starts at it") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is drawing only." };
        public override string Model => "On paper the arrows of a free-body diagram need not be to scale, and here they are not until the diagram is right. Air resistance is left out.";
        public override string[] DataSheet => new[] { "w = mg", "g = 9,8 m·s⁻²", "f<sub>k</sub> = μ<sub>k</sub>N", "F<sub>net</sub> = ma", "μ<sub>k</sub> = 0,3 on every rough surface here" };

        public Situation Now => all[Order[at]];
        public IReadOnlyList<(int name, int way)> Drawn => drawn;
        public bool Done => done;
        public int Score => score;

        protected override void Build()
        {
            m = new[] { 4, 5, 6, 8 }[Random.Next(4)]; mb = new[] { 2, 3 }[Random.Next(2)]; theta = new[] { 25, 30, 35 }[Random.Next(3)]; alpha = new[] { 20, 25, 30 }[Random.Next(3)]; pullF = 10 * Random.Next(3, 6);
            Situations();

            Scene.Room = "NewtonHall"; Scene.Look(-1.9, 3.4, 0, 31, 0, 5);
            floor = Scene.Add("NewtonFloor", -5, 0.12); crate = Scene.Add("NewtonCrateBig", -6.2, 0.12);
            rope = new NewtonString(Scene); pole = new NewtonString(Scene, "1F2937", 0.06);
            ramp = new NewtonSlope(Scene, new V3(-12.2, 0.4, 0)); slopeCrate = Scene.Add("NewtonCrate");
            table = Scene.Add("NewtonTable", -4.6, 4.6); pulley = Scene.Add("NewtonPulley", -3.65, 4.7); tableCrate = Scene.Add("NewtonCrate", -6.2, 4.6); block = Scene.Add("NewtonBlock", -3.15, 1.8); cord = new NewtonString(Scene);
            tag = Scene.Label("", 0, 0, 0, 0.42, "B45309"); angleTag = Scene.Label("", 0, 0, 0, 0.42, "334155");
            story = Scene.Label("", -5.2, 7.6, 0, 0.5, "0F172A");

            board = new AtpForcesBoard(Scene, new V3(5.2, 3.6, -0.5), 6.6, 6.8, 0.06);
            title = board.Words("Your free-body diagram", 0, 3.0, 0.34); board.Mark("0F172A", 0.13, 0, 0.2);
            verdict = board.Words("", 0, -2.2, 0.3, "B91C1C"); equation[0] = board.Words("", 0, -2.65, 0.26, "0F172A"); equation[1] = board.Words("", 0, -3.0, 0.26, "0F172A");
            for (int i = 0; i < 6; i++) { arrows.Add(new AtpForcesVector(Scene, "1F2937", 0.06)); names.Add(board.Words("", 0, 0, 0.32)); }

            // A phone is too narrow for the situation and the board side by side: it shows one of them.
            view = Choice("view", "Look at", new[] { "The situation", "Your diagram" }); view.Visible = () => Narrow;
            situation = Choice("situation", "Situation", Order.Select(k => all[k].Name).ToArray(), () => Go(situation.Index));
            force = Choice("force", "Force", Names); force.Visible = () => !done;
            way = Choice("way", "Direction", Ways); way.Visible = () => !done;
            Button("add", "Add the arrow", Add, true).Visible = () => !done;
            Button("undo", "Take the last arrow away", () => { if (drawn.Count > 0) drawn.RemoveAt(drawn.Count - 1); Message = drawn.Count == 0 ? "The board is empty again." : "The last arrow is gone."; }).Visible = () => !done && drawn.Count > 0;
            Button("check", "Check my diagram", Check).Visible = () => !done && drawn.Count > 0;
            Button("show", "Show me", ShowMe).Visible = () => !done && tries >= 2;
            Button("scale", "To scale", () => toScale = !toScale).Text = () => toScale ? "As on paper" : "To scale";
            Controls.Last().Visible = () => done;
            Button("next", "Next situation", () => Go((at + 1) % Order.Length), true).Visible = () => done;
            Read("Arrows", () => drawn.Count.ToString()); Read("Diagrams right", () => $"{right} of {rounds}");

            Table.Columns = new[] { new Column("Situation"), new Column("Forces"), new Column("Marks") };
            Table.Needed = 0;                                 // each checked diagram is a row by itself; the questions are open from the start
            Go(0);
            Ask();
        }

        void Situations()
        {
            double wa = m * G, wb = mb * G, s = Math.Sin(alpha * Math.PI / 180), c = Math.Cos(alpha * Math.PI / 180), st = Math.Sin(theta * Math.PI / 180), ct = Math.Cos(theta * Math.PI / 180);
            double up = Math.Round(wa * s + Mu * wa * c + m * 1.0), a = (wb - Mu * wa) / (m + mb), tension = mb * (G - a);
            void Add(string id, Situation x) => all[id] = x;
            Add("rest", new Situation { Name = "1. At rest on the floor", Story = "A crate stands at rest on a level floor.", Body = "crate", Layout = Layout.Floor, Forces = new[] { (W, Down), (N, Up) }, Sizes = new[] { wa, wa }, Equations = new[] { "Vertical: N = w, so the net force is zero" } });
            Add("pulled", new Situation { Name = "2. Pulled along a rough floor", Story = "A rope pulls the crate to the right along a rough floor.", Body = "crate", Layout = Layout.Floor, Forces = new[] { (W, Down), (N, Up), (A, Right), (F, Left) }, Sizes = new[] { wa, wa, pullF, Mu * wa }, Equations = new[] { "Horizontal: F − f = ma", "Vertical: N = w" } });
            Add("hanging", new Situation { Name = "3. Hanging from a string", Story = "Block B hangs from the string and moves down.", Body = "block B", Layout = Layout.Table, Forces = new[] { (W, Down), (T, Up) }, Sizes = new[] { wb, tension }, Equations = new[] { "Vertical (down is positive): w − T = ma" } });
            Add("smooth", new Situation { Name = "4. Pulled along a smooth floor", Story = "A rope pulls the crate to the right along a smooth floor, with no friction.", Body = "crate", Layout = Layout.Floor, Rough = false, Forces = new[] { (W, Down), (N, Up), (A, Right) }, Sizes = new[] { wa, wa, pullF }, Equations = new[] { "Horizontal: F = ma", "Vertical: N = w" } });
            Add("slope-rest", new Situation { Name = "5. At rest on a rough slope", Story = "The crate stays at rest on a rough slope.", Body = "crate", Layout = Layout.Slope, Forces = new[] { (W, Down), (N, Away), (F, UpSlope) }, Sizes = new[] { wa, wa * c, wa * s }, Equations = new[] { "Along the slope: f = mg sin α", "Perpendicular: N = mg cos α" } });
            Add("angle-pull", new Situation { Name = "6. Pulled at an angle", Story = "A rope at θ above the horizontal pulls the crate to the right along a rough floor.", Body = "crate", Layout = Layout.Floor, Angle = true, Forces = new[] { (W, Down), (N, Up), (A, Above), (F, Left) }, Sizes = new[] { wa, wa - pullF * st, pullF, Mu * (wa - pullF * st) }, Equations = new[] { "Horizontal: F cos θ − f = ma", "Vertical: N + F sin θ = w, so N is less than w" } });
            Add("slope-down", new Situation { Name = "7. Sliding down a rough slope", Story = "The crate slides down a rough slope.", Body = "crate", Layout = Layout.Slope, Forces = new[] { (W, Down), (N, Away), (F, UpSlope) }, Sizes = new[] { wa, wa * c, Mu * wa * c }, Equations = new[] { "Along the slope: mg sin α − f = ma", "Perpendicular: N = mg cos α" } });
            Add("table", new Situation { Name = "8. On a table, pulled over a pulley", Story = "Block B pulls crate A to the right along a rough table with a string over a pulley.", Body = "crate A", Layout = Layout.Table, Forces = new[] { (W, Down), (N, Up), (T, Right), (F, Left) }, Sizes = new[] { wa, wa, tension, Mu * wa }, Equations = new[] { "Horizontal: T − f = m(A)·a", "Vertical: N = w" } });
            Add("angle-push", new Situation { Name = "9. Pushed at an angle", Story = "A pole at θ below the horizontal pushes the crate to the right along a rough floor.", Body = "crate", Layout = Layout.Floor, Angle = true, Forces = new[] { (W, Down), (N, Up), (A, Below), (F, Left) }, Sizes = new[] { wa, wa + pullF * st, pullF, Mu * (wa + pullF * st) }, Equations = new[] { "Horizontal: F cos θ − f = ma", "Vertical: N = w + F sin θ, so N is more than w" } });
            Add("slope-up", new Situation { Name = "10. Pulled up a rough slope", Story = "A rope parallel to the rough slope pulls the crate up the slope.", Body = "crate", Layout = Layout.Slope, Forces = new[] { (W, Down), (N, Away), (A, UpSlope), (F, DownSlope) }, Sizes = new[] { wa, wa * c, up, Mu * wa * c }, Equations = new[] { "Along the slope: F − f − mg sin α = ma", "Perpendicular: N = mg cos α" } });
        }

        void Go(int i)
        {
            at = i; situation.Index = i; drawn.Clear(); done = false; tries = 0; toScale = false; if (view != null) view.Index = 0;
            var s = Now;
            Message = $"{s.Story} Draw the free-body diagram of the {s.Body}.";
        }

        /// <summary>The direction of a way in this situation, as an angle in degrees from the right, turning up.</summary>
        double Angle(int w)
        {
            switch (w)
            {
                case Up: return 90; case Down: return 270; case Left: return 180; case Right: return 0;
                case UpSlope: return alpha; case DownSlope: return 180 + alpha; case Away: return 90 + alpha; case Into: return 270 + alpha;
                case Above: return theta; default: return -theta;
            }
        }

        void Add()
        {
            if (drawn.Count >= 6) { Message = "Six arrows is more than any of these bodies needs. Take one away first."; return; }
            var s = Now;
            if (way.Index >= UpSlope && way.Index <= Into && s.Layout != Layout.Slope) { Message = "There is no slope here. Choose up, down, left or right."; return; }
            if (way.Index >= Above && !s.Angle) { Message = "Nothing here acts at an angle θ. Choose up, down, left or right."; return; }
            drawn.Add((force.Index, way.Index)); view.Index = 1;
            Message = $"Added: {Names[force.Index].ToLowerInvariant()}, {Ways[way.Index].ToLowerInvariant()}. Add the next force, or check your diagram.";
        }

        /// <summary>Marks a diagram as a memo would. Gives the marks, and the help for the first mistake, or "" when all is right.</summary>
        public (int marks, int of, string code, string help) Mark(IReadOnlyList<(int name, int way)> d)
        {
            var s = Now; int of = s.Forces.Length;
            bool Same(int a, int b) => a == b || (a == A || a == T) && (b == A || b == T) && s.Body == "crate" && s.Layout != Layout.Table;   // a rope's pull may be called F or T
            var used = new bool[d.Count]; int good = 0;
            foreach (var want in s.Forces)
            {
                for (int i = 0; i < d.Count; i++) if (!used[i] && Same(d[i].name, want.name) && d[i].way == want.way) { used[i] = true; good++; break; }
            }
            // a force that isn't there, or a second arrow for one that is, costs a mark; a wrong direction only loses its own mark
            int Key(int n) => Same(n, A) && Same(n, T) ? A : n;
            int extra = d.GroupBy(x => Key(x.name)).Sum(g => Math.Max(0, g.Count() - s.Forces.Count(f => Key(f.name) == g.Key)));
            int marks = Math.Max(0, good - extra);
            if (good == of && d.Count == of) return (marks, of, "", "");

            // the first mistake, in the order a teacher would say it
            if (d.Any(x => x.name == Motion)) return (marks, of, "force-of-motion", "There is no force of motion. A body needs no force to keep moving: only the things that touch it, and the Earth, exert forces on it.");
            if (d.Any(x => x.name == Net)) return (marks, of, "net-as-force", "The net force is the sum of all the forces. It is not one more force, so it doesn't go on the free-body diagram.");
            if (!s.Rough && d.Any(x => x.name == F)) return (marks, of, "friction-on-smooth", "The floor is smooth: there is no friction.");
            if (s.Body == "block B" && d.Any(x => x.name == N)) return (marks, of, "normal-without-surface", "No surface touches block B, so there is no normal force. A string pulls it, and the Earth pulls it down.");
            if (s.Body == "block B" && d.Any(x => x.name == A)) return (marks, of, "string-is-tension", "The force of a string is called tension, T.");
            if (s.Layout == Layout.Table && s.Body == "crate A" && d.Any(x => x.name == A)) return (marks, of, "string-is-tension", "The crate is pulled by a string, so the force is the tension, T. Nothing else pushes or pulls it.");
            if (s.Forces.All(f => f.name != A && f.name != T) && d.Any(x => x.name == A || x.name == T)) return (marks, of, "pull-without-rope", "Nothing pulls or pushes this crate. Which things touch it?");
            var twice = d.GroupBy(x => Same(x.name, A) && s.Forces.Any(f => f.name == A) ? A : x.name).FirstOrDefault(g => g.Count() > 1);
            if (twice != null) return (marks, of, "same-force-twice", $"Your diagram has two arrows for {Names[twice.Key].ToLowerInvariant()}. Each force gets one arrow.");
            foreach (var want in s.Forces)
            {
                var mine = d.Where(x => Same(x.name, want.name)).ToList();
                if (mine.Count == 0) continue;
                int w = mine[0].way; if (w == want.way) continue;
                if (want.name == W) return (marks, of, "weight-not-down", "The weight always points straight down, to the centre of the Earth, even on a slope.");
                if (want.name == N && want.way == Away && w == Up) return (marks, of, "normal-straight-up", "The normal force is perpendicular to the surface. On a slope that is not straight up.");
                if (want.name == N) return (marks, of, "normal-direction", "The normal force is perpendicular to the surface, and pushes the body away from it.");
                if (want.name == F) return (marks, of, "friction-direction", s.Name.Contains("rest on a rough slope") ? "At rest on the slope, the crate tends to slide down. Friction opposes that tendency, along the surface." : "Friction acts along the surface, against the motion of the body.");
                if (want.name == T) return (marks, of, "tension-direction", "A string can only pull, along the string and away from the body.");
                return (marks, of, "applied-direction", s.Angle ? "Look at the angle of the rope or pole: is it above or below the horizontal?" : "The applied force acts along the rope, away from the body.");
            }
            var missing = s.Forces.FirstOrDefault(f => !d.Any(x => Same(x.name, f.name)));
            if (missing.name == W && !d.Any(x => x.name == W)) return (marks, of, "missing-weight", "One force acts without touching. Which one?");
            if (missing.name == N && !d.Any(x => x.name == N)) return (marks, of, "missing-normal", "A surface touches the body. What force does a surface exert?");
            if (missing.name == F && !d.Any(x => x.name == F)) return (marks, of, "missing-friction", "The surface is rough, and the crate moves or tends to move along it. Which force does a rough surface add?");
            return (marks, of, "missing-force", "A force is missing. Find every place where something touches the body.");
        }

        void Check()
        {
            var (marks, of, code, help) = Mark(drawn); tries++;
            if (code == "")
            {
                done = true; rounds++; right++; score += marks;
                Message = $"Right: {marks}/{of}. Press To scale to see the sizes of the forces.";
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Now.Name, string.Join(", ", Now.Forces.Select(f => Short[f.name])), $"{marks}/{of}" });
                return;
            }
            Message = $"{marks}/{of}. {help}";
        }

        void ShowMe()
        {
            drawn.Clear(); foreach (var f in Now.Forces) drawn.Add(f);
            done = true; rounds++; Message = "This is the free-body diagram. Read each arrow, then try the next situation.";
            if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Now.Name, string.Join(", ", Now.Forces.Select(f => Short[f.name])), "shown" });
        }

        protected override void Tick(double dt)
        {
            if (!Narrow) Scene.Look(-1.9, 3.4, 0, 31, 0, 5);
            else if (view.Index == 0) Scene.Look(-6.3, 3.4, 0, 27, 0, 5);
            else Scene.Look(5.2, 4.3, 0, 16.5, 0, 0);
            var s = Now; bool onFloor = s.Layout == Layout.Floor, onSlope = s.Layout == Layout.Slope, onTable = s.Layout == Layout.Table;
            story.Text = s.Rough ? $"Rough surface: μ = {Num(Mu)}" : "Smooth surface: no friction"; story.Visible = true;
            floor.Visible = crate.Visible = onFloor; ramp.Ramp.Visible = ramp.Strut.Visible = slopeCrate.Visible = onSlope;
            table.Visible = pulley.Visible = tableCrate.Visible = block.Visible = cord.Shape.Visible = onTable;
            ramp.Tilt(onSlope ? alpha : 0, onSlope ? "α" : "");
            if (onSlope) { slopeCrate.At = ramp.On(3.4); slopeCrate.Turn = new V3(0, 0, alpha); }
            if (onTable) cord.Through(new[] { tableCrate.Anchor("Right") }.Concat(NewtonString.Round(new V3(-3.65, 4.7, 0), 0.5, 90, 0)).Append(block.Anchor("Top")).ToList());

            // a rope or pole, where the situation has one
            bool pulls = onFloor && s.Forces.Any(f => f.name == A) && s.Name.Contains("Pulled") || onSlope && s.Forces.Any(f => f.name == A);
            rope.Shape.Visible = pulls; pole.Shape.Visible = onFloor && s.Name.Contains("Pushed");
            if (onFloor && pulls) { var ring = crate.Anchor("Right"); rope.Through(ring, ring + NewtonProblem.Way(s.Angle ? theta : 0) * 3.2); }
            if (pole.Shape.Visible) { var back = crate.Place(new V3(-0.97, 1.35, 0)); pole.Through(back, back + NewtonProblem.Way(180 - theta) * 3.0); }
            if (onSlope && pulls) { var ring = slopeCrate.Anchor("Right"); rope.Through(ring, ring + NewtonProblem.Way(alpha) * 3.4); }
            angleTag.Visible = s.Angle; if (s.Angle) { angleTag.Text = $"θ = {Num(theta)}°"; angleTag.At = crate.At + new V3(s.Name.Contains("Pushed") ? -3.4 : 3.6, s.Name.Contains("Pushed") ? 2.6 : 0.6, -0.8); }

            var body = onFloor ? crate : onSlope ? slopeCrate : s.Body == "block B" ? block : tableCrate;
            tag.Text = s.Body; tag.At = body.At + (onSlope ? NewtonProblem.Way(alpha + 90) * 2.0 : new V3(0, s.Body == "block B" ? 1.9 : 2.0, -0.8));
            if (onSlope) angleTag.Visible = false;

            // the board: as on paper, every arrow the same length from the dot; to scale once it is right
            var dot = board.At(0, 0.2, 0.08); double most = s.Sizes.Max();
            for (int i = 0; i < arrows.Count; i++)
            {
                bool on = i < drawn.Count; arrows[i].Shape.Visible = on; names[i].Visible = on; if (!on) continue;
                var (n, w) = drawn[i]; double len = 1.5;
                if (done && toScale) { int k = Array.FindIndex(s.Forces, f => f.name == n || (n == A || n == T) && (f.name == A || f.name == T)); len = k >= 0 ? 1.5 * s.Sizes[k] / most : len; }
                var along = NewtonProblem.Way(Angle(w)) * len;
                arrows[i].Shape.Colour = Colours[n]; arrows[i].Show(dot, along);
                names[i].Text = done && toScale ? $"{Short[n]} = {Num(SizeOf(n), 1)} N" : Short[n]; names[i].Colour = Inks[n];
                names[i].At = dot + along + NewtonProblem.Way(Angle(w)) * (done && toScale ? Math.Abs(Math.Cos(Angle(w) * Math.PI / 180)) * 0.75 + 0.35 : 0.38) + new V3(0, 0, -0.02);
            }
            verdict.Text = done ? (toScale ? "" : "Right") : drawn.Count == 0 ? "Add the forces" : ""; verdict.Colour = done ? "047857" : "475569";
            equation[0].Text = done ? s.Equations[0] : ""; equation[1].Text = done && s.Equations.Length > 1 ? s.Equations[1] : "";
        }

        bool Narrow => Scene.ScreenWide > 0 && Scene.ScreenWide < 560;

        double SizeOf(int n) { var s = Now; int k = Array.FindIndex(s.Forces, f => f.name == n || (n == A || n == T) && (f.name == A || f.name == T)); return k >= 0 ? s.Sizes[k] : 0; }

        protected override Cell[] Measure() { Message = "Each diagram that you check is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Forces on a body on a slope", Marks = 3, Ask = "A crate slides down a rough slope. Choose every force that acts ON the crate.",
                Options = new[] { "Its weight, straight down", "A normal force, perpendicular to the slope", "Friction, up the slope", "A force of motion, down the slope", "A normal force, straight up", "Friction, down the slope" },
                Rights = new[] { 0, 1, 2 }, Why = "The Earth pulls the crate down, the slope pushes it perpendicular to the surface, and friction acts against the motion, up the slope.",
                Slips =
                {
                    new Slip { Option = 3, Code = "force-of-motion", Help = "A moving body needs no force to keep moving. What exerts this force?" },
                    new Slip { Option = 4, Code = "normal-straight-up", Help = "The normal force is perpendicular to the surface." },
                    new Slip { Option = 5, Code = "friction-direction", Help = "Friction acts against the motion." }
                }
            });
            double st = Math.Sin(theta * Math.PI / 180);
            Questions.Add(new Question
            {
                Concept = "Normal force with a force at an angle", Marks = 3, Unit = "N",
                Ask = $"A rope at {Num(theta)}° above the horizontal pulls a {Num(m)} kg crate along a rough floor with a force of {Num(pullF)} N. Calculate the normal force on the crate.",
                Answer = () => m * G - pullF * st,
                Working = () => new[] { "Vertical: N + F sin θ = w, because the crate doesn't move up or down", $"N = mg − F sin θ = ({Num(m)})(9,8) − ({Num(pullF)})sin {Num(theta)}°", $"N = {Num(m * G - pullF * st, 2)} N" },
                Why = "The rope pulls the crate up a little, so the floor pushes less: N is less than the weight.",
                Slips =
                {
                    new Slip { Value = () => m * G, Code = "normal-is-weight", Help = "The rope also pulls the crate up a little. Write the vertical forces first." },
                    new Slip { Value = () => m * G + pullF * st, Code = "sign-of-component", Help = "The rope pulls up, so its vertical part helps the floor, not the weight." },
                    new Slip { Value = () => m * G - pullF * Math.Cos(theta * Math.PI / 180), Code = "cos-for-sin", Help = "The vertical part of F is opposite the angle with the horizontal: F sin θ." }
                }
            });
            double s = Math.Sin(alpha * Math.PI / 180);
            Questions.Add(new Question
            {
                Concept = "Friction on a body at rest on a slope", Marks = 3, Unit = "N",
                Ask = $"A {Num(m)} kg crate stays at rest on a rough slope at {Num(alpha)}° to the horizontal. Calculate the friction on the crate.",
                Answer = () => m * G * s,
                Working = () => new[] { "At rest, so the net force along the slope is zero: f = w∥", $"f = mg sin α = ({Num(m)})(9,8) sin {Num(alpha)}°", $"f = {Num(m * G * s, 2)} N, up the slope" },
                Why = "The crate is at rest, so static friction is exactly as large as the part of the weight down the slope.",
                Slips =
                {
                    new Slip { Value = () => m * G * Math.Cos(alpha * Math.PI / 180), Code = "cos-for-sin", Help = "That is the part of the weight perpendicular to the slope. Which part tends to make the crate slide?" },
                    new Slip { Value = () => Mu * m * G * Math.Cos(alpha * Math.PI / 180), Code = "static-is-mu-n", Help = "μN gives kinetic friction, or the largest static friction. This crate is at rest: use the net force." },
                    new Slip { Value = () => m * G, Code = "friction-is-weight", Help = "Only part of the weight acts down the slope." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Newton's third law pairs", Marks = 2, Ask = "A crate stands at rest on a floor. Which pair of forces is a Newton's third law pair?",
                Options = new[] { "The floor pushes up on the crate, and the crate pushes down on the floor", "The Earth pulls the crate down, and the floor pushes the crate up", "The weight of the crate, and the normal force on the crate", "The crate pushes down on the floor, and the Earth pulls the crate down" },
                Why = "A third law pair acts on two different bodies, and the forces are of the same kind. The weight and the normal force both act on the crate, so they are not a pair, even though they are equal here.",
                Slips =
                {
                    new Slip { Option = 1, Code = "normal-weight-pair", Help = "Both of these forces act on the crate. The two forces of a pair act on different bodies." },
                    new Slip { Option = 2, Code = "normal-weight-pair", Help = "Both of these forces act on the crate. The two forces of a pair act on different bodies." },
                    new Slip { Option = 3, Code = "different-kinds", Help = "The two forces of a pair are of the same kind: a contact force pairs with a contact force." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Newton's second law from the diagram", Marks = 2, Ask = "Block B hangs from a string over a pulley and moves down with an acceleration a. Which equation follows from its free-body diagram, with down as positive?",
                Options = new[] { "w − T = ma", "T − w = ma", "w + T = ma", "w = ma" },
                Why = "Down is positive, so the weight is + and the tension, which pulls up, is −. Their sum is the net force, ma.",
                Slips =
                {
                    new Slip { Option = 1, Code = "sign-of-force", Help = "Down is positive, and the block moves down. Which force is positive?" },
                    new Slip { Option = 2, Code = "sign-of-force", Help = "The tension pulls up, against the positive direction." },
                    new Slip { Option = 3, Code = "missing-tension", Help = "The string pulls on the block too." }
                }
            });
        }
    }
}
