using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the vapour pressure of an organic liquid against temperature. The liquid boils where the curve reaches
    /// the pressure of the air, 101,3 kPa. The learner sets the compound: the series (the kind of intermolecular force), the length
    /// of the chain (the strength of the London forces) and whether the chain is branched (less contact between molecules). A
    /// stronger force means a lower vapour pressure at each temperature and a higher boiling point. Each graph has one setting.
    /// </summary>
    public class RecreateVapourGraph : Experiment
    {
        public const int Series = 0, Chain = 1, Branch = 2, Count = 3;
        public const double Air = 101.3, Coldest = -20, Wide = 160;
        static readonly string[] SeriesWords = { "Alkane", "Aldehyde", "Alcohol" }, ChainWords = { "4 C atoms", "5 C atoms", "6 C atoms" }, BranchWords = { "Straight chain", "One methyl branch" };
        /// <summary>Boiling points in °C, rounded: [series, chain, branch].</summary>
        static readonly double[,,] Boils =
        {
            { { -1, -12 }, { 36, 28 }, { 69, 60 } },
            { { 75, 64 }, { 103, 93 }, { 130, 119 } },
            { { 118, 108 }, { 138, 131 }, { 157, 148 } }
        };
        static readonly string[,,] Names =
        {
            { { "butane", "2-methylpropane" }, { "pentane", "2-methylbutane" }, { "hexane", "2-methylpentane" } },
            { { "butanal", "2-methylpropanal" }, { "pentanal", "3-methylbutanal" }, { "hexanal", "2-methylpentanal" } },
            { { "butan-1-ol", "2-methylpropan-1-ol" }, { "pentan-1-ol", "3-methylbutan-1-ol" }, { "hexan-1-ol", "2-methylpentan-1-ol" } }
        };
        static readonly string[] Crossings = { "The boiling point of the liquid", "The melting point of the liquid", "The temperature of the room" };
        static readonly string[] Highers = { "Weaker intermolecular forces", "Stronger intermolecular forces", "Stronger covalent bonds in the molecule" };

        public class Liquid
        {
            public readonly int[] Set; public readonly double Boil; public readonly string Name; readonly double heat;
            public Liquid(int[] set) { Set = (int[])set.Clone(); Boil = Boils[set[Series], set[Chain], set[Branch]]; Name = Names[set[Series], set[Chain], set[Branch]]; heat = (set[Series] == 2 ? 109 : 88) * (Boil + 273); }
            /// <summary>kPa, from the Clausius–Clapeyron equation with Trouton's rule for the heat of vaporisation.</summary>
            public double P(double t) => Air * Math.Exp(-heat / 8.314 * (1 / (t + 273) - 1 / (Boil + 273)));
            public bool Same(Liquid o) => Math.Abs(Boil - o.Boil) < 1e-9 && Set[Series] == o.Set[Series];
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 200; i++) { double t = Coldest + (Wide - Coldest) * i / 200, p = P(t); if (p > 150) yield break; yield return (t, p); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop flask, burner; Sign card; LabChoice series, chain, branch, crossing, higher, look; LabChoice[] settings;

        public override string Id => "vapour-recreate-graph";
        public override string Title => "Recreate the graph: vapour pressure and boiling point";
        public override string Topic => "Organic molecules";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the vapour pressure of an organic liquid against temperature. Choose the series, the chain length and the branching so that the liquid makes the same graph, and explain it with intermolecular forces.";
        public override string[] Method => new[]
        {
            "Read the graph: at what temperature does the curve reach 101,3 kPa?",
            "Set the free settings. The others are given.",
            "Heat the liquid and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and heat again.",
            "When the graphs match, explain the graph, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature"), ("Dependent", "The vapour pressure"), ("Controlled", "The pressure of the air, 101,3 kPa") };
        public override string[] Safety => new[] { "Organic liquids catch fire easily. Heat them in a water bath, never over a flame." };
        public override string Model => "The boiling points are rounded values at 101,3 kPa. The curve uses the Clausius–Clapeyron equation, with a heat of vaporisation from the boiling point.";
        public override string[] DataSheet => new[] { "A liquid boils when its vapour pressure equals the pressure of the air", "Alkanes: London forces; aldehydes: also dipole–dipole forces; alcohols: also hydrogen bonds" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(2) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            flask = Scene.Add("Flask", -2.6, 0.2, 0); flask.Liquid.Volume = 40; flask.Liquid.Colour = "F1F5F9"; flask.Liquid.Alpha = 0.6; burner = Scene.Add("HotPlate", -2.6, 0, 0);
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            series = Choice("series", "Series", SeriesWords, Chosen); chain = Choice("chain", "Longest chain", ChainWords, Chosen); branch = Choice("branch", "Branches", BranchWords, Chosen);
            settings = new[] { series, chain, branch };
            var draw = Button("draw", "Heat and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Heat and draw";
            crossing = Choice("crossing", "Where the curve reaches 101,3 kPa is …", Crossings); higher = Choice("higher", "A higher vapour pressure at the same temperature means …", Highers);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The liquid" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            crossing.Visible = higher.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Compound"), new Column("Boiling point", "°C", 0), new Column("Vapour pressure at 50 °C", "kPa", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Series)); rounds.Add(Make(Chain)); rounds.Add(Make(Branch)); rounds.Add(Make(Series, Chain)); rounds.Add(Make(Series, Chain, Branch));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = Coldest; crossing.Index = higher.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Temperature (°C)", "Vapour pressure (kPa)", Coldest, Wide * 1.03, 0, 150, 20, 25);
            board.Given(0, "9333EA", "", new Liquid(q.Target).Curve()); board.Given(1, "64748B", "101,3 kPa", new[] { (Coldest, Air), (Wide, Air) });
            if (q.Matched) { board.Mine(0, new Liquid(q.Mine).Curve()); board.Mine(1, new[] { (Coldest, Air), (Wide, Air) }); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now explain it, and record it."
                : $"{q.Title}: the vapour pressure of an organic liquid. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and heat." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Liquid(now.Mine).Curve()); board.Mine(1, new[] { (Coldest, Air), (Wide, Air) }); clock = Coldest; board.Seen = Coldest; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Liquid(now.Target); var got = new Liquid(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now explain it, and record it.";
        }

        public static string Hint(Liquid want, Liquid got)
        {
            string way = got.Boil > want.Boil ? "boils at a higher temperature" : "boils at a lower temperature";
            if (want.Set[Series] != got.Set[Series]) return $"Your liquid {way} than the given one, by a lot. The biggest change comes from the kind of force: London, dipole–dipole or hydrogen bonds. Which series fits?";
            if (want.Set[Chain] != got.Set[Chain]) return $"Your liquid {way} than the given one. A longer chain has a larger surface for London forces. How long is the given chain?";
            return $"Your liquid {way} than the given one, but only a little. A branch makes a molecule more compact, so it touches its neighbours less. Is the given chain branched?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Series, Chain, Branch); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (crossing.Index < 0 || higher.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (crossing.Index != 0) { Message = "A liquid boils when its vapour pressure equals the pressure of the air above it. What is that temperature called?"; return null; }
            if (higher.Index != 0) { Message = "More molecules escape into the vapour when they are held less strongly. Are the forces between them stronger or weaker?"; return null; }
            var l = new Liquid(now.Target); now.Finished = true; crossing.Index = higher.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, l.Name, l.Boil, Math.Round(l.P(50), 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * (Wide - Coldest) / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            string name = now.Mine.All(v => v >= 0) ? new Liquid(now.Mine).Name : "";
            card.Text = $"{(now.Mine[Series] >= 0 ? SeriesWords[now.Mine[Series]] : "Series: ?")}\n{(now.Mine[Chain] >= 0 ? ChainWords[now.Mine[Chain]] : "Chain: ?")}\n{(now.Mine[Branch] >= 0 ? BranchWords[now.Mine[Branch]] : "Branches: ?")}" + (name != "" ? $"\n{name}" : "");
            bool beside = board.ShowsBeside; flask.Visible = burner.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Which boils first", Marks = 3,
                Ask = "Pentane, pentanal and pentan-1-ol have the same number of C atoms. Which has the highest vapour pressure at 25 °C, and why?",
                Options = new[] { "Pentane: it has only London forces, the weakest of the three", "Pentan-1-ol: its hydrogen bonds push molecules into the vapour", "Pentanal: its C=O group makes it the lightest" }, Right = 0,
                Why = "Pentane has only London forces. Pentanal adds dipole–dipole forces and pentan-1-ol adds hydrogen bonds, which hold the molecules more strongly. Weaker forces: more molecules escape, a higher vapour pressure.",
                Slips = { new Slip { Option = 1, Code = "forces-push", Help = "Intermolecular forces hold molecules together. Stronger forces keep more of them in the liquid." } }
            });
            Questions.Add(new Question
            {
                Concept = "Branching and boiling", Marks = 3,
                Ask = "Pentane boils at 36 °C and 2-methylbutane at 28 °C. Explain the difference.",
                Options = new[] { "2-methylbutane is more compact: a smaller surface area, weaker London forces, so less energy is needed", "2-methylbutane has fewer C atoms", "2-methylbutane has hydrogen bonds" }, Right = 0,
                Why = "They are chain isomers with the same molar mass. The branched molecule is more compact, so the contact area between molecules is smaller and the London forces are weaker.",
                Slips = { new Slip { Option = 1, Code = "isomer-atoms", Help = "They are isomers: count the C atoms of both. What differs is the shape." } }
            });
            Questions.Add(new Question
            {
                Concept = "Reading the boiling point", Marks = 1, Unit = "°C", WithinAmount = 3,
                Ask = "On a graph of vapour pressure against temperature, a liquid's curve reaches 101,3 kPa at 118 °C. At what temperature does it boil at sea level?",
                Answer = () => 118,
                Slips = { new Slip { Code = "pressure-for-temperature", Value = () => 101.3, Help = "101,3 kPa is the pressure. Read the temperature where the curve reaches it." } },
                Working = () => new[] { "A liquid boils when its vapour pressure equals the pressure of the air: 101,3 kPa at sea level", "Read the temperature where the curve reaches 101,3 kPa: 118 °C" }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
