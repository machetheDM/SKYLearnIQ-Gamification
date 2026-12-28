using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the potential energy and the kinetic energy of a trolley against the distance it has run down a slope of
    /// 30°, from rest at the top. The learner sets the height of the top (the slope is twice as long), the mass, and the friction.
    /// Ep starts at mgh and falls to zero at the bottom; Ek rises with the net force along the slope, (mg sin 30° − f) × distance.
    /// Without friction the two lines add up to mgh everywhere. Each graph has one setting.
    /// </summary>
    public class RecreateSlopeGraph : Experiment
    {
        public const int Height = 0, Mass = 1, Friction = 2, Count = 3;
        public const double G = 9.8, Wide = 6;
        static readonly double[] Heights = { 1, 2, 3 }, Masses = { 0.5, 1, 2 }, Frictions = { 0, 1, 2 };
        static readonly string[] HeightWords = { "Top 1 m high", "Top 2 m high", "Top 3 m high" }, MassWords = { "0,5 kg", "1 kg", "2 kg" }, FrictionWords = { "No friction", "Friction 1 N", "Friction 2 N" };
        static readonly string[] Sums = { "No friction acts, so mechanical energy is conserved", "The trolley moves at a constant speed", "Gravity does no work on the trolley" };
        static readonly string[] Losses = { "The work done against friction, which becomes heat", "Energy destroyed by friction", "The work done by gravity" };

        public class Run
        {
            public readonly int[] Set; public readonly double H, M, F, L;
            public Run(int[] set) { Set = (int[])set.Clone(); H = Heights[set[Height]]; M = Masses[set[Mass]]; F = Frictions[set[Friction]]; L = 2 * H; }
            public double Ep(double d) => M * G * (H - Math.Min(d, L) / 2);
            public double Ek(double d) => (M * G / 2 - F) * Math.Min(d, L);
            public bool Same(Run o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> EpLine() { for (int i = 0; i <= 60; i++) { double d = L * i / 60; yield return (d, Ep(d)); } }
            public IEnumerable<(double x, double y)> EkLine() { for (int i = 0; i <= 60; i++) { double d = L * i / 60; yield return (d, Ek(d)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop block; Sign card; LabChoice height, mass, friction, sum, loss, look; LabChoice[] settings;

        public override string Id => "slope-recreate-graph";
        public override string Title => "Recreate the graph: energy of a trolley down a slope";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the potential and kinetic energy of a trolley running down a slope. Choose the height, the mass and the friction so that the trolley makes the same graph, and explain it.";
        public override string[] Method => new[]
        {
            "Read the graph: where does Ep start, where does it reach zero, and where does Ek end?",
            "Set the free settings. The others are given.",
            "Let the trolley go and draw. Your lines are dark: they must run inside the pale lines.",
            "If they leave the pale lines, read the hint, change one setting, and let it go again.",
            "When the graphs match, explain the graph, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance down the slope"), ("Dependent", "The potential and kinetic energy"), ("Controlled", "The angle of the slope, 30°, and the start from rest") };
        public override string[] Safety => new[] { "Catch the trolley at the bottom of the slope, and keep your feet clear." };
        public override string Model => "g = 9,8 m·s⁻². The slope is at 30°, so it is twice as long as it is high. Friction is constant; air resistance is left out.";
        public override string[] DataSheet => new[] { "Ep = mgh, Ek = ½mv²", "Wnet = ΔEk", "Without friction: Ep + Ek stays the same" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            block = Scene.Add("Trolley", -2.6, 0, 0); foreach (var p in new[] { "Card", "Magnet", "Mass1", "Mass2", "Spring", "Velcro" }) block[p].Visible = false;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            height = Choice("height", "Height of the top", HeightWords, Chosen); mass = Choice("mass", "Mass of the trolley", MassWords, Chosen); friction = Choice("friction", "Friction", FrictionWords, Chosen);
            settings = new[] { height, mass, friction };
            var draw = Button("draw", "Let go and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Let go and draw";
            sum = Choice("sum", "On one of these graphs, Ep + Ek is the same everywhere. That is because …", Sums); loss = Choice("loss", "With friction, Ek at the bottom is less than Ep at the top. The difference is …", Losses);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The trolley" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            sum.Visible = loss.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Mass", "kg", 1), new Column("Height", "m", 0), new Column("Friction", "N", 0), new Column("Ek at the bottom", "J", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Height)); rounds.Add(Make(Mass)); rounds.Add(Make(Friction)); rounds.Add(Make(Height, Mass)); rounds.Add(Make(Height, Mass, Friction));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; sum.Index = loss.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Distance down the slope (m)", "Energy (J)", 0, Wide * 1.03, 0, 62, 1, 10);
            var t = new Run(q.Target); board.Given(0, "2563EB", "Ep", t.EpLine()); board.Given(1, "DC2626", "Ek", t.EkLine());
            if (q.Matched) { var m = new Run(q.Mine); board.Mine(0, m.EpLine()); board.Mine(1, m.EkLine()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now explain it, and record it."
                : $"{q.Title}: a trolley runs down a 30° slope from rest. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and let go." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            var r = new Run(now.Mine); board.Mine(0, r.EpLine()); board.Mine(1, r.EkLine()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark lines. Do they stay inside the pale lines?";
        }

        void Finish()
        {
            running = false; var want = new Run(now.Target); var got = new Run(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now explain it, and record it.";
        }

        public static string Hint(Run want, Run got)
        {
            if (Math.Abs(want.L - got.L) > 1e-9) return $"Your Ep line reaches zero {(got.L > want.L ? "further" : "sooner")} than the given one. Ep is zero at the bottom, and the slope is twice as long as it is high. How high is the top?";
            if (Math.Abs(want.M - got.M) > 1e-9) return $"Your Ep line starts {(got.M > want.M ? "higher" : "lower")} than the given one, at the same height. Ep = mgh at the top. What mass fits?";
            return $"Your Ek line ends {(got.Ek(got.L) > want.Ek(want.L) ? "higher" : "lower")} than the given one. Work done against friction takes energy from the trolley. How much friction fits?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Height, Mass, Friction); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (sum.Index < 0 || loss.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (sum.Index != 0) { Message = "Ep + Ek stays the same only when no other force does work on the trolley. Which force is missing then?"; return null; }
            if (loss.Index != 0) { Message = "Energy is never destroyed. Where does the energy go when a force acts against the motion?"; return null; }
            var r = new Run(now.Target); now.Finished = true; sum.Index = loss.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, r.M, r.H, r.F, Math.Round(r.Ek(r.L), 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Height] >= 0 ? HeightWords[now.Mine[Height]] : "Height: ?")}\n{(now.Mine[Mass] >= 0 ? MassWords[now.Mine[Mass]] : "Mass: ?")}\n{(now.Mine[Friction] >= 0 ? FrictionWords[now.Mine[Friction]] : "Friction: ?")}";
            bool beside = board.ShowsBeside; block.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Speed at the bottom", Marks = 4, Unit = "m·s⁻¹", Within = 0.02,
                Ask = "A 2 kg trolley runs from rest down a slope from a height of 1,5 m. No friction acts. Calculate its speed at the bottom.",
                Answer = () => Math.Sqrt(2 * 9.8 * 1.5),
                Slips =
                {
                    new Slip { Code = "no-root", Value = () => 2 * 9.8 * 1.5, Help = "v² = 2gh gives the square of the speed. Take the square root." },
                    new Slip { Code = "no-half", Value = () => Math.Sqrt(9.8 * 1.5), Help = "Ek = ½mv². With mgh = ½mv², v² = 2gh." }
                },
                Working = () => new[] { "Mechanical energy is conserved: mgh = ½mv²", "v² = 2gh = 2 × 9,8 × 1,5 = 29,4", $"v = {Redox.Fixed(Math.Sqrt(29.4), 2)} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Friction on the graph", Marks = 2,
                Ask = "On a graph of Ep and Ek against distance down a slope, how does friction change the Ek line?",
                Options = new[] { "It is less steep, so it ends below the starting Ep", "It is steeper, so it ends above the starting Ep", "It does not change: friction only changes Ep" }, Right = 0,
                Why = "The net force along the slope is mg sin θ − f, and Ek gained = net work = (mg sin θ − f) × distance. Friction lowers the gradient of the Ek line. Ep depends only on the height.",
                Slips = { new Slip { Option = 2, Code = "friction-on-ep", Help = "Ep = mgh depends only on the height. Friction changes how much Ek the trolley gains." } }
            });
            Questions.Add(new Question
            {
                Concept = "Work against friction", Marks = 3, Unit = "J", Within = 0.02,
                Ask = "A 1 kg trolley runs from rest down a slope 4 m long from a height of 2 m. A friction force of 1 N acts. Calculate Ek at the bottom.",
                Answer = () => 9.8 * 2 - 4,
                Slips = { new Slip { Code = "friction-ignored", Value = () => 19.6, Help = "Friction does work against the motion: f × distance = 1 × 4 = 4 J. Take that from mgh." } },
                Working = () => new[] { "Ep at the top = mgh = 1 × 9,8 × 2 = 19,6 J", "Work done against friction = fΔx = 1 × 4 = 4 J", "Ek at the bottom = 19,6 − 4 = 15,6 J" }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
