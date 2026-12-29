using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11 formal practical, Newton's second law: acceleration against net force, as "recreate the graph". A trolley on a runway is
    /// pulled by masses on a hanger over a pulley. The learner gets a finished a–F graph and sets three things to match it: the mass of
    /// the system, whether the runway is tilted to make up for friction, and where the masses on the hanger come from. The gradient is
    /// 1/m, a line that cuts the F axis shows friction that wasn't made up for, and adding masses from outside the system bends the line,
    /// because then the mass changes with F.
    /// </summary>
    public class RecreateNewtonGraph : Experiment, IGrade11
    {
        public const int Mass = 0, Runway = 1, Pieces = 2, Count = 3;
        public const double G = 9.8, Wide = 0.6, Friction = 0.15;
        public static readonly double[] Masses = { 0.5, 1.0, 1.5 };
        static readonly string[] MassWords = { "0,5 kg in all", "1,0 kg in all", "1,5 kg in all" };
        static readonly string[] RunwayWords = { "Level: friction acts", "Tilted to make up for friction" };
        static readonly string[] PieceWords = { "Moved from the trolley to the hanger", "Added from a box on the bench" };
        static readonly string[] Gradients = { "1/m: one over the mass of the system", "The mass of the system", "The friction on the trolley", "g, the gravitational acceleration" };
        static readonly string[] Crossings = { "Friction that the runway doesn't make up for", "The mass of the trolley", "The weight of the hanger", "Nothing: every a–F graph cuts the F axis" };

        /// <summary>One setting of the apparatus, and the graph it makes.</summary>
        public class Setup
        {
            public readonly int[] Set;
            public Setup(int[] set) { Set = (int[])set.Clone(); }
            public double M => Masses[Set[Mass]];
            public double F0 => Set[Runway] == 0 ? Friction : 0;
            /// <summary>a for a net pull F: none until the pull beats friction; with masses from outside, the mass grows with F.</summary>
            public double A(double f) { double m = M + (Set[Pieces] == 1 ? f / G : 0); return Math.Max(0, (f - F0) / m); }
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 120; i++) { double f = Wide * i / 120; yield return (f, A(f)); } }
            public bool Same(Setup o) => Enumerable.Range(0, 13).All(i => Math.Abs(A(Wide * i / 12) - o.A(Wide * i / 12)) < 1e-6);
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop trolley, hanger; NewtonString cord; Sign card; LabChoice mass, runway, pieces, gradient, crossing, look; LabChoice[] settings;

        public override string Id => "newton-recreate-graph";
        public override string Title => "Recreate the graph: acceleration against net force";
        public override string Topic => "Newton's laws and friction";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "You get a finished graph of the acceleration of a trolley against the net force on it. Set the mass, the runway and the masses on the hanger so that they make the same graph, and say what its gradient and where it crosses the axis mean.";
        public override string[] Method => new[]
        {
            "Read the graph: is it straight? How steep is it? Does it start at the origin, or cut the F axis?",
            "Set the free settings. The others are given.",
            "Run it: the hanger gets heavier and heavier, and your graph is the dark line. It must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and run it again.",
            "When the graphs match, say what the gradient and the crossing mean, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The net force on the system: the weight of the hanger and its pieces"), ("Dependent", "The acceleration of the trolley"), ("Controlled", "The total mass of the system, when the pieces are moved from the trolley to the hanger") };
        public override string[] Safety => new[] { "Put a box with soft padding where the hanger lands.", "Stop the trolley at the end of the runway, so that it doesn't fall off the bench." };
        public override string Model => "The pulley has no friction and the string doesn't stretch. A real trolley's acceleration is measured with a ticker timer or a motion sensor, and its points scatter a little around the line.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma, so a = F<sub>net</sub>/m", "w = mg, g = 9,8 m·s⁻²", "Gradient of a against F = 1/m" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(2), Random.Next(2) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            trolley = Scene.Add("NewtonBlock", -3.0, 0, 0); hanger = Scene.Add("NewtonBlock", -1.15, 0, 0); hanger.Scale = 0.35; cord = new NewtonString(Scene, "3F2A14", 0.02);
            card = Scene.Label("", -2.6, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -0.9, -0.6, 3.2) };
            mass = Choice("mass", "Mass of trolley and pieces", MassWords, Chosen); runway = Choice("runway", "Runway", RunwayWords, Chosen); pieces = Choice("pieces", "Pieces for the hanger", PieceWords, Chosen);
            settings = new[] { mass, runway, pieces };
            var draw = Button("draw", "Run and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Run and draw";
            gradient = Choice("gradient", "The gradient of this graph is …", Gradients); crossing = Choice("crossing", "Where the line cuts the F axis, it shows …", Crossings);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The trolley" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            gradient.Visible = crossing.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Mass", "kg", 1), new Column("Gradient", "kg⁻¹", 2), new Column("F where a = 0", "N", 2) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Mass)); rounds.Add(Make(Runway)); rounds.Add(Make(Pieces)); rounds.Add(Make(Mass, Runway)); rounds.Add(Make(Mass, Runway, Pieces));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; gradient.Index = crossing.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Net force (N)", "Acceleration (m·s⁻²)", 0, Wide * 1.03, 0, 1.3, 0.1, 0.2);
            board.Given(0, "0F766E", "", new Setup(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Setup(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: the acceleration of the trolley as the hanger gets heavier. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and run it." : "Choose the free settings, and run it.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Setup(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Pieces go onto the hanger one by one. Does your dark line stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Setup(now.Target); var got = new Setup(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        /// <summary>A hint about what to read on the graph, for the first thing that differs. It never names the setting to choose.</summary>
        public static string Hint(Setup want, Setup got)
        {
            if (want.Set[Pieces] != got.Set[Pieces]) return want.Set[Pieces] == 0 ? "The given line is straight, and yours bends. A straight line needs the total mass of the system to stay the same while F changes." : "The given line bends: the acceleration grows less and less. What happens to the mass of the system if every new piece comes from outside it?";
            if (want.F0 != got.F0) return want.F0 > got.F0 ? "The given line cuts the F axis: for a small pull the trolley doesn't move at all. What holds it back?" : "The given line starts at the origin: even the smallest pull moves the trolley. What makes that possible?";
            return $"Your line is {(got.M < want.M ? "steeper" : "less steep")} than the given one. The gradient of a against F is 1/m.";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Mass, Runway, Pieces); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || crossing.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (gradient.Index != 0) { Message = "a = F/m. Which number multiplies F?"; return null; }
            var p = new Setup(now.Target);
            if (crossing.Index != 0) { Message = p.F0 > 0 ? "Below that force the trolley doesn't move. What force on the trolley must the pull first beat?" : "This line starts at the origin. What would make a line cut the F axis further along?"; return null; }
            now.Finished = true; gradient.Index = crossing.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, p.M, Math.Round(1 / p.M, 2), p.F0 };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            string Word(int i, string[] words, string name) => now.Mine[i] >= 0 ? words[now.Mine[i]] : name + ": ?";
            card.Text = $"{Word(Mass, MassWords, "Mass")}\n{Word(Runway, RunwayWords, "Runway")}\n{Word(Pieces, PieceWords, "Pieces")}";
            bool beside = board.ShowsBeside; trolley.Visible = hanger.Visible = cord.Shape.Visible = card.Visible = beside;
            double roll = running ? (clock / Wide) * 0.9 : 0;
            trolley.At = new V3(-3.0 + roll, 0, 0); hanger.At = new V3(-1.15, 0.9 - roll * 0.8, 0); hanger.Scale = 0.3 + 0.15 * (running ? clock / Wide : 0);
            var hook = trolley.Anchor("Top") + new V3(0.45, -0.25, 0); cord.Through(hook, new V3(-1.15, hook.Y, 0), hanger.Anchor("Top"));
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double m = new[] { 0.4, 0.5, 0.8, 1.25 }[Random.Next(4)], f0 = new[] { 0.1, 0.15, 0.2 }[Random.Next(3)];
            double f1 = f0 + 0.1, f2 = f0 + 0.1 + 0.1 * Random.Next(2, 5), a1 = (f1 - f0) / m, a2 = (f2 - f0) / m;
            Questions.Add(new Question
            {
                Concept = "Newton's second law in words", Marks = 2, Ask = "Which statement is Newton's second law of motion?",
                Options = new[]
                {
                    "When a net force acts on an object, the object accelerates in the direction of the net force, with an acceleration directly proportional to the net force and inversely proportional to the mass of the object",
                    "An object stays at rest or moves at constant velocity unless a net force acts on it",
                    "When a net force acts on an object, the object accelerates with an acceleration directly proportional to its mass",
                    "When object A exerts a force on object B, B exerts a force of the same size on A in the opposite direction"
                },
                Why = "The key words: a net (resultant) force, an acceleration in the direction of the force, directly proportional to the net force and inversely proportional to the mass.",
                Slips =
                {
                    new Slip { Option = 1, Code = "first-law", Help = "That is Newton's first law." },
                    new Slip { Option = 2, Code = "proportional-to-mass", Help = "A larger mass gets a smaller acceleration from the same force." },
                    new Slip { Option = 3, Code = "third-law", Help = "That is Newton's third law." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Mass from the gradient", Marks = 4, Unit = "kg",
                Ask = $"A learner's a–F graph is a straight line through ({Num(f1, 2)} N; {Num(a1, 2)} m·s⁻²) and ({Num(f2, 2)} N; {Num(a2, 2)} m·s⁻²). Calculate the mass of the system.",
                Answer = () => m,
                Working = () => new[] { $"gradient = Δa/ΔF = ({Num(a2, 2)} − {Num(a1, 2)})/({Num(f2, 2)} − {Num(f1, 2)}) = {Num(1 / m, 2)} kg⁻¹", "gradient = 1/m", $"m = 1/{Num(1 / m, 2)} = {Num(m, 2)} kg" },
                Why = "a = F/m, so the gradient of a against F is 1/m.",
                Slips =
                {
                    new Slip { Value = () => 1 / m, Code = "gradient-is-mass", Help = "The gradient is a divided by F. Which is it: m or 1/m?" },
                    new Slip { Value = () => f2 / a2, Code = "one-point", Help = "This line doesn't pass through the origin, so F/a at one point isn't the mass. Use the gradient." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Where the line cuts the F axis", Marks = 2, Unit = "N",
                Ask = "Use the same two points. At what net force does the line cut the F axis?",
                Answer = () => f0, Within = 0.04,
                Working = () => new[] { $"a = 0 where F = F₁ − a₁/gradient = {Num(f1, 2)} − {Num(a1, 2)}/{Num(1 / m, 2)}", $"F = {Num(f0, 2)} N" },
                Why = "Below this pull the trolley doesn't move: friction on the runway takes it all."
            });
            Questions.Add(new Question
            {
                Concept = "Why that line cuts the axis", Marks = 2, Ask = "Why does the learner's line cut the F axis and not pass through the origin?",
                Options = new[] { "Friction acts on the trolley, and the runway wasn't tilted to make up for it", "The trolley's mass is too large", "The pieces were moved from the trolley to the hanger", "The hanger has no mass" },
                Why = "Part of the weight of the hanger only balances friction. Tilting the runway until the trolley rolls at constant velocity makes up for it.",
                Slips = { new Slip { Option = 1, Code = "mass-for-friction", Help = "The mass changes the gradient. What stops the trolley from moving for a small pull?" }, new Slip { Option = 2, Code = "moved-pieces", Help = "Moving the pieces keeps the line straight. It doesn't move the line." } }
            });
            Questions.Add(new Question
            {
                Concept = "The controlled variable", Marks = 2, Ask = "Why are the pieces for the hanger taken from the trolley, and not from a box on the bench?",
                Options = new[] { "So that the total mass of the system stays the same: it is the controlled variable", "So that the trolley gets lighter and goes faster", "So that friction on the trolley gets smaller", "So that the net force stays the same" },
                Why = "The investigation tests a against F, so everything else must stay the same. Taking the pieces from the trolley keeps the mass of the system constant.",
                Slips = { new Slip { Option = 3, Code = "force-controlled", Help = "The net force is the independent variable here: it must change." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 2; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
