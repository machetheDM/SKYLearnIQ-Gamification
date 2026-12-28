using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the change in mass of one copper electrode against time while copper is refined in CuSO₄(aq). The
    /// learner sets the cell so that it makes the same graph: which electrode is weighed (the cathode gains copper, the anode loses
    /// it), the current (the gradient: m = MIt ÷ 2F), and how long the current runs (after that the line is flat). Each graph has
    /// one setting.
    /// </summary>
    public class RecreatePlatingGraph : Experiment
    {
        public const int Electrode = 0, Current = 1, Runs = 2, Count = 3;
        public const double CopperM = 63.5, Faraday = 96500, Wide = 30, Begin = 5;               // g·mol⁻¹, C·mol⁻¹, minutes
        static readonly double[] Currents = { 0.5, 1, 2 }, Minutes = { 10, 20, 30 };
        static readonly string[] ElectrodeWords = { "The cathode (pure copper)", "The anode (impure copper)" }, CurrentWords = { "0,5 A", "1 A", "2 A" }, RunWords = { "Switched off after 10 min", "Switched off after 20 min", "Runs for 30 min" };
        static readonly string[] Gradients = { "The current", "The voltage of the supply only", "The concentration of the CuSO₄" };
        static readonly string[] Losses = { "Cu atoms at the anode are oxidised to Cu²⁺ ions, which go into the solution", "Cu²⁺ ions are reduced at the anode", "The anode dissolves because the solution is acidic" };

        public class Plating
        {
            public readonly int[] Set; public readonly double I, T; public readonly bool Cathode;
            public Plating(int[] set) { Set = (int[])set.Clone(); Cathode = set[Electrode] == 0; I = Currents[set[Current]]; T = Minutes[set[Runs]]; }
            /// <summary>Grams gained (positive) or lost (negative) after t minutes: m = MIt ÷ (nF), with n = 2 for Cu²⁺.</summary>
            public double Change(double t) => (Cathode ? 1 : -1) * CopperM * I * Math.Min(t, T) * 60 / (2 * Faraday);
            public bool Same(Plating o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> Line() { for (int i = 0; i <= 120; i++) { double t = Wide * i / 120; yield return (t, Begin + Change(t)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop beaker, supply; Sign card; LabChoice electrode, current, runs, gradient, loss, look; LabChoice[] settings;

        public override string Id => "plating-recreate-graph";
        public override string Title => "Recreate the graph: mass of an electrode in copper refining";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the change in mass of one electrode while copper is refined. Choose the electrode, the current and how long it runs so that the cell makes the same graph, and explain it.";
        public override string[] Method => new[]
        {
            "Each electrode starts at 5,00 g. Read the graph: does the mass go up or down, how steeply, and when does it stop changing?",
            "Set the free settings. The others are given.",
            "Switch on and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and run it again.",
            "When the graphs match, explain the graph, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The time the current runs"), ("Dependent", "The change in mass of the electrode"), ("Controlled", "The electrolyte, CuSO₄(aq), and the current during one run") };
        public override string[] Safety => new[] { "Copper sulphate is harmful. Wear gloves and goggles, and switch off before you lift the electrodes." };
        public override string Model => "Every electron that flows deposits or dissolves copper: two electrons for each Cu atom. F = 96 500 C·mol⁻¹. The impurities in the anode are left out.";
        public override string[] DataSheet => new[] { "Q = It", "n(e⁻) = Q ÷ F, F = 96 500 C·mol⁻¹", "Cathode: Cu²⁺ + 2e⁻ → Cu; anode: Cu → Cu²⁺ + 2e⁻" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(2), Random.Next(3), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            beaker = Scene.Add("Beaker", -2.6, 0, 0); beaker.Liquid.Volume = 200; beaker.Liquid.Colour = "3B82F6"; beaker.Liquid.Alpha = 0.55; supply = Scene.Add("PowerSupply", -1.75, 0, 0); supply.Scale = 0.55;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2), Standing = true };
            electrode = Choice("electrode", "Weigh", ElectrodeWords, Chosen); current = Choice("current", "Current", CurrentWords, Chosen); runs = Choice("runs", "Time", RunWords, Chosen);
            settings = new[] { electrode, current, runs };
            var draw = Button("draw", "Switch on and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Switch on and draw";
            gradient = Choice("gradient", "The steepness of the line depends on …", Gradients); loss = Choice("loss", "The anode loses mass because …", Losses);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The cell" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            gradient.Visible = loss.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Electrode"), new Column("Current", "A", 1), new Column("Mass after 30 min", "g", 2) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Electrode)); rounds.Add(Make(Current)); rounds.Add(Make(Runs)); rounds.Add(Make(Electrode, Current)); rounds.Add(Make(Electrode, Current, Runs));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; gradient.Index = loss.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Time (min)", "Mass of the electrode (g)", 0, Wide * 1.03, 3.7, 6.3, 5, 0.4);
            board.Given(0, "B45309", "", new Plating(q.Target).Line());
            if (q.Matched) { board.Mine(0, new Plating(q.Mine).Line()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now explain it, and record it."
                : $"{q.Title}: the change in mass of one copper electrode. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and switch on." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Plating(now.Mine).Line()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Plating(now.Target); var got = new Plating(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now explain it, and record it.";
        }

        public static string Hint(Plating want, Plating got)
        {
            if (want.Cathode != got.Cathode) return $"Your electrode {(got.Cathode ? "gains" : "loses")} mass, but the given one {(want.Cathode ? "gains" : "loses")} it. At which electrode does copper come out of the solution?";
            if (Math.Abs(want.I - got.I) > 1e-9) return $"Your line is {(got.I > want.I ? "steeper" : "less steep")} than the given one. Each second, the current decides how many electrons, and so how many Cu atoms, move. What current fits?";
            return $"Your line has the right slope but stops changing {(got.T > want.T ? "later" : "sooner")} than the given one. When was the current switched off?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Electrode, Current, Runs); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || loss.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (gradient.Index != 0) { Message = "Each second, the current decides how much charge flows, and each Cu atom needs two electrons. What sets the steepness?"; return null; }
            if (loss.Index != 0) { Message = "The anode is where oxidation happens. What happens to its Cu atoms?"; return null; }
            var c = new Plating(now.Target); now.Finished = true; gradient.Index = loss.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, c.Cathode ? "Cathode" : "Anode", c.I, Math.Round(Begin + c.Change(Wide), 2) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Electrode] >= 0 ? (now.Mine[Electrode] == 0 ? "Weigh: cathode" : "Weigh: anode") : "Weigh: ?")}\n{(now.Mine[Current] >= 0 ? CurrentWords[now.Mine[Current]] : "Current: ?")}\n{(now.Mine[Runs] >= 0 ? $"Off at {Minutes[now.Mine[Runs]]} min" : "Time: ?")}";
            bool beside = board.ShowsBeside; beaker.Visible = supply.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Mass from charge", Marks = 4, Unit = "g", Within = 0.02,
                Ask = "A current of 2 A runs through a copper refining cell for 20 minutes. What mass of copper is deposited on the cathode? (M(Cu) = 63,5 g·mol⁻¹, F = 96 500 C·mol⁻¹)",
                Answer = () => 63.5 * 2 * 1200 / (2 * 96500),
                Slips =
                {
                    new Slip { Code = "one-electron", Value = () => 63.5 * 2 * 1200 / 96500, Help = "Each Cu²⁺ ion needs two electrons, so the moles of copper are half the moles of electrons." },
                    new Slip { Code = "minutes-not-seconds", Value = () => 63.5 * 2 * 20 / (2 * 96500), Help = "Q = It needs the time in seconds: 20 min = 1 200 s." }
                },
                Working = () => new[] { "Q = It = 2 × 1 200 = 2 400 C", "n(e⁻) = Q ÷ F = 2 400 ÷ 96 500 = 0,0249 mol", "n(Cu) = ½ n(e⁻) = 0,0124 mol", $"m = nM = 0,0124 × 63,5 = {Redox.Fixed(63.5 * 2 * 1200 / (2 * 96500), 2)} g" }
            });
            Questions.Add(new Question
            {
                Concept = "Twice the current", Marks = 2,
                Ask = "On a graph of the mass of the cathode against time, what happens to the line if the current is doubled?",
                Options = new[] { "It is twice as steep", "It starts twice as high", "It is half as steep" }, Right = 0,
                Why = "The mass deposited is proportional to the charge, Q = It. Twice the current moves twice the charge each second, so the gradient doubles.",
                Slips = { new Slip { Option = 1, Code = "current-start", Help = "At t = 0 no charge has flowed yet. What changes is how fast the mass grows." } }
            });
            Questions.Add(new Question
            {
                Concept = "Anode and cathode", Marks = 2,
                Ask = "In copper refining, the impure copper anode loses 0,8 g. About how much does the pure copper cathode gain, if the impurities are ignored?",
                Options = new[] { "About 0,8 g: every Cu²⁺ ion that leaves the anode is deposited on the cathode", "About 1,6 g: the cathode gains two atoms for each electron", "Nothing: the copper stays in the solution" }, Right = 0,
                Why = "The same charge flows through both electrodes. Each Cu atom that is oxidised at the anode gives two electrons, and two electrons reduce one Cu²⁺ ion at the cathode, so the masses match.",
                Slips = { new Slip { Option = 2, Code = "copper-stays", Help = "The Cu²⁺ ions move to the cathode, where they are reduced." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 2; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
