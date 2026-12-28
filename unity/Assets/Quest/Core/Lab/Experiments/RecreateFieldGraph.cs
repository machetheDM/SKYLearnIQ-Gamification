using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the electric field of a charged sphere against 1/r²: a straight line through the origin whose gradient
    /// is kQ. The learner sets the charge on the sphere, whether a neutral sphere of the same size touched it first (which halves
    /// the charge), and how close the probe goes (where the line ends). A 4 nC sphere that was touched and a 2 nC sphere that wasn't
    /// make the same graph, so every setting that makes the graph is right.
    /// </summary>
    public class RecreateFieldGraph : Experiment
    {
        public const int Charge = 0, Touched = 1, Closest = 2, Count = 3;
        public const double K = 9e9;
        static readonly double[] Charges = { 2e-9, 4e-9, 6e-9 }, Shares = { 1, 0.5 }, Nearest = { 0.1, 0.15, 0.2 };
        static readonly string[] ChargeWords = { "2 nC", "4 nC", "6 nC" }, TouchWords = { "Not touched", "Touched by a neutral sphere of the same size" }, NearWords = { "Down to 0,10 m", "Down to 0,15 m", "Down to 0,20 m" };
        static readonly string[] Gradients = { "kQ: the constant times the charge", "Q: the charge alone", "The distance r", "The field at 1 m" };
        static readonly string[] Doubles = { "It becomes a quarter as strong", "It becomes half as strong", "It stays the same" };

        public class Field
        {
            public readonly int[] Set; public readonly double Q, Near;
            public Field(int[] set) { Set = (int[])set.Clone(); Q = Charges[set[Charge]] * Shares[set[Touched]]; Near = Nearest[set[Closest]]; }
            public double Gradient => K * Q;
            public double Most => 1 / (Near * Near);
            public bool Same(Field o) => Math.Abs(Q - o.Q) < 1e-15 && Math.Abs(Near - o.Near) < 1e-12;
            /// <summary>E against 1/r², from the farthest point, 1 m, to the nearest.</summary>
            public IEnumerable<(double x, double y)> Line() { for (int i = 0; i <= 100; i++) { double x = 1 + (Most - 1) * i / 100; yield return (x, K * Q * x); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop sphere, probe; Sign card; LabChoice charge, touched, closest, gradient, doubles, look; LabChoice[] settings;
        const double Wide = 100;

        public override string Id => "field-recreate-graph";
        public override string Title => "Recreate the graph: field against 1/r²";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the electric field of a charged sphere against 1/r². Set the charge, whether it was shared, and how close the probe goes so that they make the same graph, and say what the gradient means.";
        public override string[] Method => new[]
        {
            "Read the graph: how steep is the line, and where does it end?",
            "Set the free settings. The others are given.",
            "Move the probe in and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and draw again.",
            "When the graphs match, say what the gradient means, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance from the centre of the sphere, r"), ("Dependent", "The electric field, E"), ("Controlled", "The charge on the sphere, during one run") };
        public override string[] Safety => new[] { "Van de Graaff spheres can give a shock. Discharge them before you touch them." };
        public override string Model => "The sphere acts as a point charge at its centre. Two spheres of the same size that touch share the charge equally. k = 9 × 10⁹ N·m²·C⁻².";
        public override string[] DataSheet => new[] { "E = kQ ÷ r²", "k = 9 × 10⁹ N·m²·C⁻²", "Identical spheres that touch share the total charge equally" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(2), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            sphere = Scene.Add("ElectrostaticsSphere", -3.0, 0, 0); probe = Scene.Add("ElectrostaticsProbe", -2.2, 0, 0);
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            charge = Choice("charge", "Charge on the sphere", ChargeWords, Chosen); touched = Choice("touched", "Before the readings", TouchWords, Chosen); closest = Choice("closest", "The probe goes", NearWords, Chosen);
            settings = new[] { charge, touched, closest };
            var draw = Button("draw", "Move the probe in and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Move the probe in and draw";
            gradient = Choice("gradient", "The gradient of E against 1/r² is …", Gradients); doubles = Choice("doubles", "When r doubles, the field …", Doubles);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The sphere" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            gradient.Visible = doubles.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Charge", "nC", 1), new Column("Gradient", "N·m²·C⁻¹", 0), new Column("Strongest field", "N·C⁻¹", 0) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Charge)); rounds.Add(Make(Closest)); rounds.Add(Make(Touched)); rounds.Add(Make(Charge, Closest)); rounds.Add(Make(Charge, Touched, Closest));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; gradient.Index = doubles.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("1/r² (m⁻²)", "Electric field (N·C⁻¹)", 0, Wide * 1.03, 0, 6000, 20, 1000);
            board.Given(0, "DB2777", "", new Field(q.Target).Line());
            if (q.Matched) { board.Mine(0, new Field(q.Mine).Line()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: the field of a charged sphere against 1/r². " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and draw." : free.Length == Count ? "Choose every setting. More than one setting can make the same graph." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Field(now.Mine).Line()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Field(now.Target); var got = new Field(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        public static string Hint(Field want, Field got)
        {
            if (Math.Abs(want.Q - got.Q) > 1e-15) return $"Your line is {(got.Q > want.Q ? "steeper" : "less steep")} than the given one. The gradient is kQ. How much charge is on the sphere when the readings are taken?";
            return $"Your line is right but ends {(got.Most > want.Most ? "further to the right" : "too soon")}. The largest 1/r² is where the probe is closest. How close did it go?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Charge, Touched, Closest); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || doubles.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (gradient.Index != 0) { Message = "E = kQ × (1/r²). On a graph of E against 1/r², what multiplies the quantity on the x-axis?"; return null; }
            if (doubles.Index != 0) { Message = "E depends on 1/r². If r is twice as large, how large is r²?"; return null; }
            var f = new Field(now.Target); now.Finished = true; gradient.Index = doubles.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, Math.Round(f.Q * 1e9, 1), Math.Round(f.Gradient), Math.Round(f.Gradient * f.Most) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Charge] >= 0 ? ChargeWords[now.Mine[Charge]] : "Charge: ?")}\n{(now.Mine[Touched] >= 0 ? TouchWords[now.Mine[Touched]].Replace(" of the same size", "") : "Touched: ?")}\n{(now.Mine[Closest] >= 0 ? "Probe " + NearWords[now.Mine[Closest]].ToLowerInvariant() : "Probe: ?")}";
            bool beside = board.ShowsBeside; sphere.Visible = probe.Visible = card.Visible = beside;
            double r = running ? 1 - 0.8 * Math.Min(1, clock / Wide) : 1; probe.At = new V3(-3.0 + 0.4 + 0.8 * r, 0, 0);
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double q = new[] { 3.0, 5, 8 }[Random.Next(3)] * 1e-9, r = new[] { 0.2, 0.3, 0.5 }[Random.Next(3)], e = K * q / (r * r);
            Questions.Add(new Question
            {
                Concept = "The field at a distance", Marks = 3, Unit = "N·C⁻¹", Within = 0.02,
                Ask = $"Calculate the electric field {Num(r, 1)} m from the centre of a small sphere with a charge of +{Num(q * 1e9, 0)} nC.",
                Answer = () => e,
                Slips = { new Slip { Code = "r-not-squared", Value = () => K * q / r, Help = "The field falls with the SQUARE of the distance: E = kQ ÷ r²." }, new Slip { Code = "nano", Value = () => K * q * 1e9 / (r * r), Help = "1 nC = 1 × 10⁻⁹ C. Change to coulombs first." } },
                Working = () => new[] { "E = kQ ÷ r²", $"= (9 × 10⁹)({Num(q * 1e9, 0)} × 10⁻⁹) ÷ ({Num(r, 1)})²", $"= {Num(e, 0)} N·C⁻¹" }
            });
            double g = new[] { 18.0, 36, 54 }[Random.Next(3)], qg = g / K;
            Questions.Add(new Question
            {
                Concept = "The charge from the gradient", Marks = 3, Unit = "nC", Within = 0.02,
                Ask = $"A graph of E against 1/r² for a charged sphere is a straight line through the origin with a gradient of {Num(g, 0)} N·m²·C⁻¹. Calculate the charge on the sphere in nC.",
                Answer = () => qg * 1e9,
                Slips = { new Slip { Code = "gradient-is-q", Value = () => g, Help = "The gradient is kQ, not Q. Divide by k." } },
                Working = () => new[] { "E = kQ × (1/r²), so the gradient is kQ", $"Q = {Num(g, 0)} ÷ (9 × 10⁹) = {Num(qg * 1e9, 0)} × 10⁻⁹ C", $"= {Num(qg * 1e9, 0)} nC" }
            });
            Questions.Add(new Question
            {
                Concept = "Twice as far", Marks = 2,
                Ask = "The field 0,1 m from a small charged sphere is 4 000 N·C⁻¹. What is the field 0,2 m from it?",
                Options = new[] { "1 000 N·C⁻¹", "2 000 N·C⁻¹", "8 000 N·C⁻¹" }, Right = 0,
                Why = "E is inversely proportional to r². Twice the distance gives a quarter of the field: 4 000 ÷ 4 = 1 000 N·C⁻¹.",
                Slips = { new Slip { Option = 1, Code = "inverse-not-square", Help = "E depends on 1/r², not 1/r. Doubling r makes r² four times larger." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 2; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
