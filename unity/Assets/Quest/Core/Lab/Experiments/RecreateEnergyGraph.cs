using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished potential energy diagram of a reaction. The learner sets the reaction so that it makes the same graph: the energy
    /// of the products, the activation energy and whether a catalyst is used. The products' level gives ΔH; the peak gives the
    /// activation energy; a catalyst lowers the peak and leaves ΔH as it is. Different settings can make the same peak, so every
    /// setting that makes the same graph is right.
    /// </summary>
    public class RecreateEnergyGraph : Experiment
    {
        public const int Change = 0, Barrier = 1, Catalyst = 2, Count = 3;
        static readonly double[] Changes = { -100, -50, 50, 100 }, Barriers = { 60, 100, 140 };      // kJ·mol⁻¹
        const double Lower = 40, Reactants = 150, Wide = 10;                                         // a catalyst lowers Ea by this much; the reactants' level
        static readonly string[] ChangeWords = { "ΔH = −100 kJ·mol⁻¹", "ΔH = −50 kJ·mol⁻¹", "ΔH = +50 kJ·mol⁻¹", "ΔH = +100 kJ·mol⁻¹" }, BarrierWords = { "60 kJ·mol⁻¹", "100 kJ·mol⁻¹", "140 kJ·mol⁻¹" }, CatalystWords = { "No catalyst", "With a catalyst" };
        static readonly string[] Heights = { "The activation energy", "The heat of reaction, ΔH", "The energy of the products", "The energy of the activated complex" };
        static readonly string[] Kinds = { "Exothermic: the products have less energy", "Endothermic: the products have more energy" };

        /// <summary>The diagram that a setting gives.</summary>
        public class Profile
        {
            public readonly int[] Set; public readonly double H, Ea, Products, Peak;
            public Profile(int[] set) { Set = (int[])set.Clone(); H = Changes[set[Change]]; Ea = Barriers[set[Barrier]] - (set[Catalyst] == 1 ? Lower : 0); Products = Reactants + H; Peak = Reactants + Ea; }
            /// <summary>The peak must stand above both the reactants and the products.</summary>
            public bool Valid => Ea > Math.Max(0, H) + 10;
            public bool Same(Profile o) => Math.Abs(H - o.H) < 1e-9 && Math.Abs(Ea - o.Ea) < 1e-9;
            /// <summary>Energy along the reaction coordinate: flat, up to the peak, down to the products, flat.</summary>
            public double E(double x)
            {
                if (x <= 2) return Reactants; if (x >= 8) return Products;
                if (x <= 5) { double s = (x - 2) / 3; return Reactants + (Peak - Reactants) * (1 - Math.Cos(Math.PI * s)) / 2; }
                double u = (x - 5) / 3; return Peak + (Products - Peak) * (1 - Math.Cos(Math.PI * u)) / 2;
            }
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 200; i++) { double x = Wide * i / 200; yield return (x, E(x)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop flask, dropper; Sign card; LabChoice change, barrier, catalyst, height, kind, look; LabChoice[] settings;

        public override string Id => "energy-recreate-graph";
        public override string Title => "Recreate the graph: energy of a reaction";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished potential energy diagram. Set the heat of reaction, the activation energy and the catalyst so that the reaction makes the same diagram, and say what its heights mean.";
        public override string[] Method => new[]
        {
            "Read the diagram: are the products above or below the reactants? How high is the peak above the reactants?",
            "Set the free settings. The others are given.",
            "Run the reaction and draw. Your diagram is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and run it again.",
            "When the diagrams match, say what the heights mean, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The heat of reaction, the activation energy and the catalyst"), ("Dependent", "The potential energy diagram"), ("Controlled", "The energy of the reactants") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is drawing only." };
        public override string Model => "The diagram is drawn for one mole of reaction. The reactants start at the same level every time. A catalyst gives another path with a lower activation energy.";
        public override string[] DataSheet => new[] { "ΔH = E(products) − E(reactants)", "Activation energy = E(activated complex) − E(reactants)", "A catalyst lowers the activation energy; ΔH stays the same" };

        Round Make(params int[] free)
        {
            // Every choice of the free settings must be possible to draw, except where the learner's own choice is impossible.
            int[] t; do t = new[] { Random.Next(4), Random.Next(3), Random.Next(2) }; while (!new Profile(t).Valid);
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            flask = Scene.Add("Flask", -2.6, 0, 0); flask.Liquid.Volume = 120; flask.Liquid.Colour = "C7D2FE"; flask.Liquid.Alpha = 0.5; flask.Tap = "draw";
            dropper = Scene.Add("Dropper", -1.6, 0, 0.3);
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            change = Choice("change", "Heat of reaction", ChangeWords, Chosen); barrier = Choice("barrier", "Activation energy without a catalyst", BarrierWords, Chosen); catalyst = Choice("catalyst", "Catalyst", CatalystWords, Chosen);
            settings = new[] { change, barrier, catalyst };
            var draw = Button("draw", "Run the reaction and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Run the reaction and draw";
            height = Choice("height", "The height from the reactants up to the peak is …", Heights); kind = Choice("kind", "This reaction is …", Kinds);
            var next = Button("next", "Next diagram", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The flask" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            height.Visible = kind.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Diagram"), new Column("ΔH", "kJ·mol⁻¹", 0), new Column("Activation energy", "kJ·mol⁻¹", 0), new Column("Exo or endo") }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Change)); rounds.Add(Make(Barrier)); rounds.Add(Make(Catalyst)); rounds.Add(Make(Change, Catalyst)); rounds.Add(Make(Change, Barrier, Catalyst));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Diagram " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; height.Index = kind.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Course of the reaction", "Potential energy (kJ·mol⁻¹)", 0, Wide * 1.05, 0, 320, 100, 50);   // the course of the reaction has no numbers: its step is longer than the axis
            board.Given(0, "D97706", "", new Profile(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Profile(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This diagram is finished. Go on to the next one." : q.Matched ? "Your diagram matches. Now say what it shows, and record it."
                : $"{q.Title}: the potential energy of a reaction. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, and run the reaction." : free.Length == Count ? "Choose every setting. More than one setting can make the same diagram." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            if (!new Profile(now.Mine).Valid) { Message = "This reaction can't happen: the peak must be above the products as well as the reactants. For an endothermic reaction, the activation energy is larger than ΔH."; return; }
            board.Mine(0, new Profile(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Profile(now.Target); var got = new Profile(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your diagram matches the given one. Now say what it shows, and record it.";
        }

        /// <summary>What to read on the diagram, without the answer.</summary>
        public static string Hint(Profile want, Profile got)
        {
            if (Math.Abs(want.H - got.H) > 1e-9) return $"Your products end {(got.Products > want.Products ? "higher" : "lower")} than the given ones. The difference between the products and the reactants is ΔH. Do the products have more or less energy than the reactants, and by how much?";
            return $"Your peak is {(got.Peak > want.Peak ? "higher" : "lower")} than the given one, but the products are right. The height from the reactants to the peak is the activation energy. Which settings change it, and which way?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Change, Barrier, Catalyst); q.Title = "Diagram " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your diagram match the given one."; return null; } if (now.Finished) { Message = "This diagram is recorded already. Go on to the next one."; return null; }
            if (height.Index < 0 || kind.Index < 0) { Message = "Answer both questions about the diagram first."; return null; }
            var p = new Profile(now.Target);
            if (height.Index != 0) { Message = "This height is the energy that the reactants need to reach the activated complex. What is that called?"; return null; }
            if (kind.Index != (p.H < 0 ? 0 : 1)) { Message = "Compare the level of the products with the level of the reactants. Is energy given out or taken in?"; return null; }
            now.Finished = true; height.Index = kind.Index = -1; Message = "Recorded. This diagram is finished. Go on to the next one.";
            return new Cell[] { now.Title, p.H, p.Ea, p.H < 0 ? "Exothermic" : "Endothermic" };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            dropper.Visible = now.Mine[Catalyst] == 1 && board.ShowsBeside;
            card.Text = $"{(now.Mine[Change] >= 0 ? ChangeWords[now.Mine[Change]] : "ΔH = ?")}\nEₐ without a catalyst: {(now.Mine[Barrier] >= 0 ? BarrierWords[now.Mine[Barrier]] : "?")}\n{(now.Mine[Catalyst] >= 0 ? CatalystWords[now.Mine[Catalyst]] : "Catalyst: ?")}";
            bool beside = board.ShowsBeside; flask.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "ΔH from a diagram", Marks = 2, Unit = "kJ·mol⁻¹", Within = 0, WithinAmount = 0.5,
                Ask = "On a potential energy diagram the reactants are at 200 kJ·mol⁻¹, the peak at 290 kJ·mol⁻¹ and the products at 120 kJ·mol⁻¹. Calculate ΔH.",
                Answer = () => -80, Slips = { new Slip { Code = "sign-of-h", Value = () => 80, Help = "ΔH = E(products) − E(reactants). The products have less energy: what is the sign?" }, new Slip { Code = "peak-for-h", Value = () => 90, Help = "That is the activation energy, from the reactants to the peak." } },
                Working = () => new[] { "ΔH = E(products) − E(reactants)", "= 120 − 200", "= −80 kJ·mol⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "What a catalyst changes", Marks = 2, Ask = "A catalyst is added to a reaction. What happens on its potential energy diagram?",
                Options = new[] { "The peak is lower; the reactants and products stay where they are", "The products are lower, so ΔH is larger", "The peak is higher", "The whole curve moves down" }, Right = 0,
                Why = "A catalyst gives another path with a lower activation energy. The energies of the reactants and the products, and so ΔH, don't change.",
                Slips = { new Slip { Option = 1, Code = "catalyst-changes-h", Help = "A catalyst is not used up, and the products are the same. Does their energy change?" }, new Slip { Option = 3, Code = "curve-moves", Help = "The reactants and products are the same substances. Does their energy change?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Activation energy of the reverse reaction", Marks = 2, Unit = "kJ·mol⁻¹", Within = 0, WithinAmount = 0.5,
                Ask = "For the same diagram (reactants 200, peak 290, products 120 kJ·mol⁻¹), what is the activation energy of the REVERSE reaction?",
                Answer = () => 170, Slips = { new Slip { Code = "forward-ea", Value = () => 90, Help = "That is the forward reaction. The reverse reaction starts at the products." } },
                Working = () => new[] { "Eₐ(reverse) = E(peak) − E(products)", "= 290 − 120", "= 170 kJ·mol⁻¹" }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 4; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
