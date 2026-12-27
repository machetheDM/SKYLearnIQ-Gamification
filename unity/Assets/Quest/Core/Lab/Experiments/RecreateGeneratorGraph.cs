using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the emf of a generator against time. The learner sets the generator so that it makes the same graph:
    /// slip rings or a split ring, the speed, the number of turns, the field and the position of the coil at the start. The speed
    /// changes the period and the peak; the turns and the field change only the peak. Different settings can give the same peak,
    /// so every setting that makes the same graph is right.
    /// </summary>
    public class RecreateGeneratorGraph : Experiment
    {
        public const int Contacts = 0, Speed = 1, Turns = 2, Field = 3, Position = 4, Count = 5;
        static readonly string[] ContactWords = { "Slip rings", "A split ring" }, SpeedWords = { "1 turn per second", "2 turns per second" }, TurnWords = { "100 turns", "200 turns" },
            FieldWords = { "0,1 T", "0,2 T" }, StartWords = { "At right angles to the field", "Along the field" };
        static readonly double[] Speeds = { 1, 2 }, Many = { 1, 2 }, Fields = { 1, 2 };
        const double E0 = 2, End = 2;     // the peak emf in V at 1 turn per second with 100 turns in 0,1 T; the graph shows 2 s
        static readonly string[] Peaks = { "Along the field", "At right angles to the field", "At 45° to the field" };
        static readonly string[] Faster = { "The peak emf doubles and the period halves", "Only the peak emf doubles", "Only the period halves", "Nothing changes" };

        /// <summary>The emf that a setting gives at time t.</summary>
        public class Output
        {
            public readonly int[] Set; public readonly double Peak, F, Phase; public readonly bool Dc;
            public Output(int[] set) { Set = (int[])set.Clone(); F = Speeds[set[Speed]]; Peak = E0 * F * Many[set[Turns]] * Fields[set[Field]]; Phase = set[Position] == 1 ? Math.PI / 2 : 0; Dc = set[Contacts] == 1; }
            public double Emf(double t) { double e = Peak * Math.Sin(2 * Math.PI * F * t + Phase); return Dc ? Math.Abs(e) : e; }
            public bool Same(Output o) => Math.Abs(Peak - o.Peak) < 1e-9 && F == o.F && Phase == o.Phase && Dc == o.Dc;
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 400; i++) { double t = End * i / 400; yield return (t, Emf(t)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop frame, coil, split, slip; Sign card, fieldName; LabChoice contacts, speed, turns, field, start, peak, faster, look; LabChoice[] settings;
        const double Small = 0.55, Axle = 1.85;

        public override string Id => "generator-recreate-graph";
        public override string Title => "Recreate the graph: a generator";
        public override string Topic => "Electrodynamics";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the emf of a generator against time. Set up the generator so that it makes the same graph, and say what the peaks and the period mean.";
        public override string[] Method => new[]
        {
            "Read the graph: does it go below zero? How many waves are there in 2 s? How high are the peaks? Where does it start?",
            "Set the free settings of the generator. The others are given.",
            "Turn the coil and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and turn again.",
            "When the graphs match, say what the graph shows, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The contacts, the speed, the number of turns, the field and the start position"), ("Dependent", "The emf against time"), ("Controlled", "The area of the coil") };
        public override string[] Safety => new[] { "Keep fingers, hair and sleeves away from a turning coil." };
        public override string Model => "The coil turns at a steady speed in a uniform field, so the emf is a sine curve. The split ring turns every negative half into a positive one.";
        public override string[] DataSheet => new[] { "emf = −N ΔΦ ÷ Δt", "Φ = BA cos θ", "The emf is greatest when the plane of the coil lies along the field" };

        Round Make(params int[] free) => new Round { Target = Enumerable.Range(0, Count).Select(_ => Random.Next(2)).ToArray(), Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };

        protected override void Build()
        {
            double x = -2.45;
            frame = Scene.Add("MotorFrame", x, 0, 0); frame.Scale = Small; coil = Scene.Add("Armature", x, Axle * Small, 0); coil.Scale = Small;
            split = Scene.Add("SplitRing", x, Axle * Small, 0); split.Scale = Small; slip = Scene.Add("SlipRings", x, Axle * Small, 0); slip.Scale = Small;
            card = Scene.Label("", x, 2.55, 0.3, 0.15); card.Pixels = 12; fieldName = Scene.Label("Field B →", x, 0.35, 0.6, 0.15, "0369A1"); fieldName.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2), Standing = true };
            contacts = Choice("contacts", "Contacts on the axle", ContactWords, Chosen); speed = Choice("speed", "Speed of the coil", SpeedWords, Chosen); turns = Choice("turns", "Turns on the coil", TurnWords, Chosen);
            field = Choice("field", "Magnetic field", FieldWords, Chosen); start = Choice("start", "Plane of the coil at the start", StartWords, Chosen); settings = new[] { contacts, speed, turns, field, start };
            var draw = Button("draw", "Turn the coil and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Turn the coil and draw";
            peak = Choice("peak", "At each peak of the graph, the plane of the coil is …", Peaks); faster = Choice("faster", "If the coil turns twice as fast …", Faster);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The generator" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            peak.Visible = faster.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Read("emf", () => Num(Mine == null ? 0 : Mine.Emf(Math.Min(clock, End)), 1) + " V");
            Table.Columns = new[] { new Column("Graph"), new Column("Peak emf", "V", 0), new Column("Period", "s", 1), new Column("AC or DC") }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Contacts)); rounds.Add(Make(Speed)); rounds.Add(Make(Position)); rounds.Add(Make(Turns)); rounds.Add(Make(Speed, Field, Position)); rounds.Add(Make(Contacts, Speed, Turns, Field, Position));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        Output Mine => now.Mine.Any(m => m < 0) || !running && !now.Matched && clock == 0 ? null : new Output(now.Mine);

        void Open(Round q)
        {
            now = q; running = false; clock = 0; peak.Index = faster.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            var target = new Output(q.Target); double top = target.Peak > 9 ? 18 : target.Peak > 4 ? 9 : 4.5;
            board.Axes("Time (s)", "emf (V)", 0, End * 1.05, target.Dc ? -top * 0.15 : -top, top, 0.5, top > 9 ? 4 : top > 4.5 ? 2 : 1);
            board.Given(0, "DC2626", "", target.Curve());
            if (q.Matched) { board.Mine(0, new Output(q.Mine).Curve()); clock = End; board.Seen = End; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what the graph shows, and record it."
                : $"{q.Title}: the emf of a generator against time. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, and turn the coil." : free.Length == Count ? "Choose every setting. More than one setting can make the same graph." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Output(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch the coil and your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Output(now.Target); var got = new Output(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what the graph shows, and record it.";
        }

        /// <summary>What to read on the graph, without the answer.</summary>
        public static string Hint(Output want, Output got)
        {
            if (want.Dc != got.Dc) return $"The given graph {(want.Dc ? "never goes below zero" : "goes below zero every half turn")}, but yours {(got.Dc ? "never does" : "does")}. Which contacts let the current change direction?";
            if (want.F != got.F) return $"Count the waves: in 2 s the given graph has {Num(want.F * 2 * (want.Dc ? 2 : 1), 0)} {(want.Dc ? "humps" : "waves")}, and yours {Num(got.F * 2 * (got.Dc ? 2 : 1), 0)}. What decides how often the emf repeats?";
            if (want.Phase != got.Phase) return $"At t = 0 the given emf is {(want.Phase > 0 ? "at a peak" : "zero")}, but yours is {(got.Phase > 0 ? "at a peak" : "zero")}. The emf is greatest when the sides of the coil cut straight across the field lines. Where must the coil start?";
            return $"The given peaks are {(want.Peak > got.Peak ? "higher" : "lower")} than yours, at the same speed. Which settings make the emf larger without changing the period?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Contacts, Speed, Turns, Field, Position); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (peak.Index < 0 || faster.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (peak.Index != 0) { Message = "The emf is greatest when the flux changes fastest: when the sides of the coil cut straight across the field. Where is the plane of the coil then?"; return null; }
            if (faster.Index != 0) { Message = "Faster turning makes each turn take half the time, and the flux changes twice as fast. What does each of those do to the graph?"; return null; }
            now.Finished = true; peak.Index = faster.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            var o = new Output(now.Target);
            return new Cell[] { now.Title, o.Peak, (o.Dc ? 0.5 : 1) / o.F, o.Dc ? "DC" : "AC" };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * End / 5; if (clock >= End) { clock = End; Finish(); } board.Seen = clock; }
            // The coil turns with the drawing: upright is at right angles to the field.
            int s = now.Mine[Position], sp = now.Mine[Speed]; double turned = (s == 1 ? 90 : 0) + 360 * (sp >= 0 ? Speeds[sp] : 1) * (running || now.Matched ? clock : 0);
            var turn = new V3(0, 0, 90 - turned); coil.Turn = split.Turn = slip.Turn = turn;
            bool dc = now.Mine[Contacts] == 1; slip.Visible = !dc && board.ShowsBeside; split.Visible = dc && board.ShowsBeside;
            card.Text = $"{(now.Mine[Turns] >= 0 ? TurnWords[now.Mine[Turns]] : "? turns")}, {(now.Mine[Field] >= 0 ? FieldWords[now.Mine[Field]] : "? T")}\n{(sp >= 0 ? SpeedWords[sp] : "? turns per second")}";
            bool beside = board.ShowsBeside; frame.Visible = coil.Visible = card.Visible = fieldName.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "AC or DC from the graph", Marks = 2, Ask = "The emf of a generator never goes below zero, and it falls to zero twice in every turn. Which contacts does the generator have?",
                Options = new[] { "A split ring (commutator)", "Slip rings", "No contacts" }, Right = 0,
                Why = "A split ring swaps the connections every half turn, so the current leaves the generator in one direction only: DC.",
                Slips = { new Slip { Option = 1, Code = "slip-for-split", Help = "With slip rings each end of the coil keeps its own brush, so the current changes direction. Does this graph change sign?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The period from the graph", Marks = 2, Unit = "turns per second", Within = 0.01,
                Ask = "An AC generator makes 5 complete waves in 2 s. How many turns per second does the coil make?",
                Answer = () => 2.5, Slips = { new Slip { Code = "waves-for-turns", Value = () => 5, Help = "Those are the waves in 2 s. One wave is one turn: how many in one second?" } },
                Working = () => new[] { "One wave is one turn of the coil", "f = 5 ÷ 2", "= 2,5 turns per second" }
            });
            Questions.Add(new Question
            {
                Concept = "More turns on the coil", Marks = 2, Ask = "A coil gets twice as many turns, and it turns at the same speed. How does the graph change?",
                Options = new[] { "The peaks are twice as high; the period stays the same", "The peaks are twice as high and the period halves", "The period halves; the peaks stay the same" }, Right = 0,
                Why = "emf = −NΔΦ/Δt: twice the turns give twice the emf at every moment. The time for one turn doesn't change.",
                Slips = { new Slip { Option = 1, Code = "turns-change-period", Help = "The coil turns at the same speed. Does one turn take less time?" } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int i = 0; i < 32; i++) yield return Enumerable.Range(0, Count).Select(k => (i >> k) & 1).ToArray(); }
    }
}
