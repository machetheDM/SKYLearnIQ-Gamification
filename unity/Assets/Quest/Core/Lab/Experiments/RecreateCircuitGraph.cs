using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the potential difference across a battery against the current, as in the practical for internal
    /// resistance. The learner sets the battery so that it makes the same graph: the emf is where the line meets the V axis,
    /// the internal resistance is the size of its gradient, and the smallest resistance of the rheostat sets where the line ends.
    /// Each graph has one setting.
    /// </summary>
    public class RecreateCircuitGraph : Experiment
    {
        public const int Emf = 0, Internal = 1, Smallest = 2, Count = 3;
        static readonly double[] Emfs = { 6, 9, 12 }, Rs = { 0.5, 1, 2 }, Mins = { 1, 2, 4 };       // V, Ω, Ω
        static readonly string[] EmfWords = { "emf 6 V", "emf 9 V", "emf 12 V" }, RWords = { "r = 0,5 Ω", "r = 1 Ω", "r = 2 Ω" }, MinWords = { "Down to 1 Ω", "Down to 2 Ω", "Down to 4 Ω" };
        static readonly string[] Intercepts = { "The emf of the battery", "The internal resistance", "The current when the circuit is open", "The lost volts" };
        static readonly string[] Gradients = { "The internal resistance", "The emf of the battery", "The external resistance", "The power of the battery" };

        public class Line
        {
            public readonly int[] Set; public readonly double E, R, Min;
            public Line(int[] set) { Set = (int[])set.Clone(); E = Emfs[set[Emf]]; R = Rs[set[Internal]]; Min = Mins[set[Smallest]]; }
            public double Most => E / (Min + R);
            public double V(double i) => E - i * R;
            public bool Same(Line o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> Points() { for (int k = 0; k <= 100; k++) { double i = Most * k / 100; yield return (i, V(i)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop battery, rheostat; Sign card; LabChoice emf, internalR, smallest, intercept, gradient, look; LabChoice[] settings;
        const double Wide = 10;

        public override string Id => "circuit-recreate-graph";
        public override string Title => "Recreate the graph: emf and internal resistance";
        public override string Topic => "Electric circuits";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the potential difference across a battery against the current. Set the emf, the internal resistance and the rheostat so that the circuit makes the same graph, and say what the intercept and the gradient mean.";
        public override string[] Method => new[]
        {
            "Read the graph: where does the line meet the V axis, how steep is it, and where does it end?",
            "Set the free settings. The others are given.",
            "Slide the rheostat and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and draw again.",
            "When the graphs match, say what the intercept and the gradient mean, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The current, set with the rheostat"), ("Dependent", "The potential difference across the battery"), ("Controlled", "The battery: its emf and internal resistance") };
        public override string[] Safety => new[] { "Open the switch between readings, so that the battery doesn't warm up." };
        public override string Model => "The emf and the internal resistance stay the same while the readings are taken. The meters are ideal.";
        public override string[] DataSheet => new[] { "emf = I(R + r)", "V = emf − Ir" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            battery = Scene.Add("Cell", -2.6, 0, 0); battery.Scale = 1.4; rheostat = Scene.Add("Rheostat", -2.4, 0, 1.0); rheostat.Scale = 0.7;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            emf = Choice("emf", "Battery", EmfWords, Chosen); internalR = Choice("r", "Internal resistance", RWords, Chosen); smallest = Choice("smallest", "The rheostat goes", MinWords, Chosen);
            settings = new[] { emf, internalR, smallest };
            var draw = Button("draw", "Slide the rheostat and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Slide the rheostat and draw";
            intercept = Choice("intercept", "Where the line meets the V axis, it shows …", Intercepts); gradient = Choice("gradient", "The size of the gradient is …", Gradients);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The circuit" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            intercept.Visible = gradient.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("emf", "V", 1), new Column("r", "Ω", 1), new Column("Largest current", "A", 2) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Emf)); rounds.Add(Make(Internal)); rounds.Add(Make(Smallest)); rounds.Add(Make(Emf, Internal)); rounds.Add(Make(Emf, Internal, Smallest));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; intercept.Index = gradient.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Current (A)", "Potential difference (V)", 0, Wide * 1.03, 0, 13, 2, 2);
            board.Given(0, "2563EB", "", new Line(q.Target).Points());
            if (q.Matched) { board.Mine(0, new Line(q.Mine).Points()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: V across the battery against I. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, and draw." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Line(now.Mine).Points()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Line(now.Target); var got = new Line(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        public static string Hint(Line want, Line got)
        {
            if (Math.Abs(want.E - got.E) > 1e-9) return $"Your line meets the V axis {(got.E > want.E ? "higher" : "lower")} than the given one. At I = 0 no volts are lost. What does the voltmeter read then?";
            if (Math.Abs(want.R - got.R) > 1e-9) return $"Your line starts right but falls {(got.R > want.R ? "more steeply" : "less steeply")}. Each ampere loses r volts inside the battery. Which setting changes the gradient?";
            return $"Your line is right but ends {(got.Most > want.Most ? "further to the right" : "too soon")}. The largest current flows when the rheostat has its smallest resistance. How far does the given one go?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Emf, Internal, Smallest); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (intercept.Index < 0 || gradient.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (intercept.Index != 0) { Message = "At I = 0 no current flows inside the battery, so no volts are lost. The voltmeter then reads the whole … ?"; return null; }
            if (gradient.Index != 0) { Message = "V = emf − Ir: each ampere lowers V by r volts. What is r?"; return null; }
            var l = new Line(now.Target); now.Finished = true; intercept.Index = gradient.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, l.E, l.R, Math.Round(l.Most, 2) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Emf] >= 0 ? EmfWords[now.Mine[Emf]] : "emf: ?")}\n{(now.Mine[Internal] >= 0 ? RWords[now.Mine[Internal]] : "r: ?")}\nRheostat: {(now.Mine[Smallest] >= 0 ? MinWords[now.Mine[Smallest]].Replace("Down", "down") : "?")}";
            bool beside = board.ShowsBeside; battery.Visible = rheostat.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double e = new[] { 6.0, 9, 12 }[Random.Next(3)], r = new[] { 0.5, 1.0, 1.5 }[Random.Next(3)], i1 = 1, i2 = 3, v1 = e - i1 * r, v2 = e - i2 * r;
            Questions.Add(new Question
            {
                Concept = "Internal resistance from two points", Marks = 3, Unit = "Ω", Within = 0.02,
                Ask = $"A V–I graph of a battery passes through ({Num(i1, 0)} A ; {Num(v1, 2)} V) and ({Num(i2, 0)} A ; {Num(v2, 2)} V). Calculate the internal resistance.",
                Answer = () => r,
                Slips = { new Slip { Code = "v-over-i", Value = () => v2 / i2, Help = "V ÷ I gives the external resistance at one point. r is the size of the gradient between two points." } },
                Working = () => new[] { "r = − gradient = −ΔV ÷ ΔI", $"= −({Num(v2, 2)} − {Num(v1, 2)}) ÷ ({Num(i2, 0)} − {Num(i1, 0)})", $"= {Num(r, 2)} Ω" }
            });
            Questions.Add(new Question
            {
                Concept = "The emf from the same graph", Marks = 2, Unit = "V", Within = 0.02,
                Ask = $"Use the same two points, ({Num(i1, 0)} A ; {Num(v1, 2)} V) and ({Num(i2, 0)} A ; {Num(v2, 2)} V). What is the emf of the battery?",
                Answer = () => e,
                Slips = { new Slip { Code = "first-reading", Value = () => v1, Help = "That is the terminal potential difference at 1 A. The emf is where the line meets the V axis, at I = 0." } },
                Working = () => new[] { "V = emf − Ir, so emf = V + Ir", $"emf = {Num(v1, 2)} + ({Num(i1, 0)})({Num(r, 2)}) = {Num(e, 2)} V" }
            });
            Questions.Add(new Question
            {
                Concept = "A battery with more internal resistance", Marks = 2,
                Ask = "An old battery has the same emf as a new one, but more internal resistance. How do their V–I graphs compare?",
                Options = new[] { "They start at the same point on the V axis, but the old one falls more steeply", "The old one starts lower and is parallel to the new one", "The old one starts higher" }, Right = 0,
                Why = "The emf, the intercept, is the same. More internal resistance loses more volts for each ampere, so the gradient is steeper.",
                Slips = { new Slip { Option = 1, Code = "emf-for-r", Help = "The emf is the same, so the lines meet the V axis at the same point." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lost volts on the graph", Marks = 1,
                Ask = "On a V–I graph of a battery, what are the lost volts at a current I?",
                Options = new[] { "The drop from the emf down to the line at that current: Ir", "The reading on the line at that current", "The area under the line" }, Right = 0,
                Why = "The terminal potential difference is the reading on the line, V. The lost volts are emf − V = Ir."
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
