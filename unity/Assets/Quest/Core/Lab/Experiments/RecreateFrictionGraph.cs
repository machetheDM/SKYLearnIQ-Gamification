using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the friction on a block against the force that pulls it. The friction grows with the pull while the
    /// block stays still, up to the maximum static friction, μ<sub>s</sub>N; then the block slips and the friction drops to the
    /// kinetic friction, μ<sub>k</sub>N. The learner sets the block, the surface and a mass on top. The mass of the block and the
    /// mass on top both change N, so a 2 kg block alone and a 1 kg block with 1 kg on top make the same graph.
    /// </summary>
    public class RecreateFrictionGraph : Experiment
    {
        public const int Block = 0, Surface = 1, Load = 2, Count = 3;
        public const double G = 9.8, Wide = 40;
        static readonly double[] Masses = { 1, 2, 3 }, Loads = { 0, 1 };
        static readonly (double s, double k)[] Mus = { (0.2, 0.1), (0.5, 0.3), (0.8, 0.6) };
        static readonly string[] BlockWords = { "1 kg block", "2 kg block", "3 kg block" }, SurfaceWords = { "Smooth plastic: μs 0,2, μk 0,1", "Wood: μs 0,5, μk 0,3", "Rubber: μs 0,8, μk 0,6" }, LoadWords = { "Nothing on top", "1 kg on top" };
        static readonly string[] Peaks = { "The maximum static friction, μsN", "The kinetic friction, μkN", "The weight of the block", "The normal force" };
        static readonly string[] Drops = { "Kinetic friction is smaller than the maximum static friction", "The block gets lighter when it moves", "The pull gets smaller" };

        public class Pull
        {
            public readonly int[] Set; public readonly double N, Static, Kinetic;
            public Pull(int[] set) { Set = (int[])set.Clone(); N = (Masses[set[Block]] + Loads[set[Load]]) * G; Static = Mus[set[Surface]].s * N; Kinetic = Mus[set[Surface]].k * N; }
            public bool Same(Pull o) => Math.Abs(Static - o.Static) < 1e-9 && Math.Abs(Kinetic - o.Kinetic) < 1e-9;
            /// <summary>Friction against the pull: up the line f = F, a sudden drop where the block slips, then flat.</summary>
            public IEnumerable<(double x, double y)> Curve()
            {
                for (int i = 0; i <= 200; i++) { double f = Wide * i / 200; if (f < Static) yield return (f, f); else break; }
                yield return (Static, Static); yield return (Static + 1e-6, Kinetic);
                for (int i = 0; i <= 200; i++) { double f = Wide * i / 200; if (f > Static) yield return (f, Kinetic); }
            }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop block, top; Sign card; LabChoice blockPick, surface, load, peak, drop, look; LabChoice[] settings;

        public override string Id => "friction-recreate-graph";
        public override string Title => "Recreate the graph: friction against the pull";
        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the friction on a block against the force that pulls it. Set the block, the surface and the mass on top so that they make the same graph, and say what the peak and the drop mean.";
        public override string[] Method => new[]
        {
            "Read the graph: where does the friction stop growing, and where does it settle after the drop?",
            "Set the free settings. The others are given.",
            "Pull harder and harder, and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and pull again.",
            "When the graphs match, say what the peak and the drop mean, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The pulling force"), ("Dependent", "The friction on the block"), ("Controlled", "The block, the surface and the mass on top, during one pull") };
        public override string[] Safety => new[] { "Keep your feet away from the end of the bench, in case the block slides off." };
        public override string Model => "The block is pulled horizontally on a level surface. The coefficients are the same everywhere on the surface. g = 9,8 m·s⁻².";
        public override string[] DataSheet => new[] { "f<sub>s</sub>(max) = μ<sub>s</sub>N", "f<sub>k</sub> = μ<sub>k</sub>N", "On a level surface N = mg" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(2) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            block = Scene.Add("NewtonBlock", -2.5, 0, 0); top = Scene.Add("NewtonCrate", -2.5, 0.5, 0); top.Scale = 0.4;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            blockPick = Choice("block", "Block", BlockWords, Chosen); surface = Choice("surface", "Surface", SurfaceWords, Chosen); load = Choice("load", "On top", LoadWords, Chosen);
            settings = new[] { blockPick, surface, load };
            var draw = Button("draw", "Pull and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Pull and draw";
            peak = Choice("peak", "The highest point of the graph is …", Peaks); drop = Choice("drop", "The friction drops when the block slips because …", Drops);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The block" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            peak.Visible = drop.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("N", "N", 1), new Column("Maximum static friction", "N", 1), new Column("Kinetic friction", "N", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Surface)); rounds.Add(Make(Block)); rounds.Add(Make(Load)); rounds.Add(Make(Block, Surface)); rounds.Add(Make(Block, Surface, Load));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; peak.Index = drop.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Pulling force (N)", "Friction (N)", 0, Wide * 1.03, 0, 40, 5, 5);
            board.Given(0, "0F766E", "", new Pull(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Pull(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: the friction on a block as it is pulled harder. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and pull." : free.Length == Count ? "Choose every setting. More than one setting can make the same graph." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Pull(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Pull(now.Target); var got = new Pull(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        public static string Hint(Pull want, Pull got)
        {
            if (Math.Abs(want.Static / want.Kinetic - got.Static / got.Kinetic) > 1e-6) return $"Your drop is {(got.Static / got.Kinetic > want.Static / want.Kinetic ? "deeper" : "shallower")} for its height than the given one. The ratio of the peak to the flat part is μs ÷ μk. Which surface gives the given ratio?";
            return $"Your graph has the right shape but is {(got.Static > want.Static ? "higher" : "lower")} all along. Both kinds of friction are μN. What sets the normal force?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Block, Surface, Load); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (peak.Index < 0 || drop.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (peak.Index != 0) { Message = "Up to the peak the block doesn't move, and the friction matches the pull. Which kind of friction is largest just before it slips?"; return null; }
            if (drop.Index != 0) { Message = "The mass and the pull don't change at the moment it slips. Compare μk with μs."; return null; }
            var p = new Pull(now.Target); now.Finished = true; peak.Index = drop.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, Math.Round(p.N, 1), Math.Round(p.Static, 1), Math.Round(p.Kinetic, 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Block] >= 0 ? BlockWords[now.Mine[Block]] : "Block: ?")}\n{(now.Mine[Surface] >= 0 ? SurfaceWords[now.Mine[Surface]].Split(':')[0] : "Surface: ?")}\n{(now.Mine[Load] >= 0 ? LoadWords[now.Mine[Load]] : "On top: ?")}";
            bool beside = board.ShowsBeside; block.Visible = card.Visible = beside; top.Visible = beside && now.Mine[Load] == 1;
            double slide = 0; if (running && now.Mine.All(v => v >= 0)) { var p = new Pull(now.Mine); slide = clock > p.Static ? Math.Min(1.2, (clock - p.Static) * 0.08) : 0; }
            block.At = new V3(-2.8 + slide, 0, 0); top.At = new V3(-2.8 + slide, 0.5, 0);
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double m = new[] { 2.0, 4, 5 }[Random.Next(3)], ms = new[] { 0.4, 0.6 }[Random.Next(2)], mk = ms - 0.15, fs = ms * m * G, fk = mk * m * G;
            Questions.Add(new Question
            {
                Concept = "The maximum static friction", Marks = 3, Unit = "N", Within = 0.02,
                Ask = $"A {Num(m, 0)} kg box rests on a level floor. μs = {Num(ms, 2)} and μk = {Num(mk, 2)}. Calculate the largest horizontal force that won't move the box.",
                Answer = () => fs,
                Slips = { new Slip { Code = "kinetic-for-static", Value = () => fk, Help = "The box isn't moving yet, so use the coefficient of STATIC friction." }, new Slip { Code = "mass-for-normal", Value = () => ms * m, Help = "N is a force: N = mg, not m." } },
                Working = () => new[] { $"N = mg = {Num(m, 0)} × 9,8 = {Num(m * G, 1)} N", $"fs(max) = μsN = {Num(ms, 2)} × {Num(m * G, 1)}", $"= {Num(fs, 1)} N" }
            });
            Questions.Add(new Question
            {
                Concept = "Friction while it slides", Marks = 2, Unit = "N", Within = 0.02,
                Ask = $"The same {Num(m, 0)} kg box now slides across the floor. μk = {Num(mk, 2)}. Calculate the kinetic friction.",
                Answer = () => fk,
                Slips = { new Slip { Code = "static-for-kinetic", Value = () => fs, Help = "It slides now, so use the coefficient of KINETIC friction." } },
                Working = () => new[] { $"fk = μkN = {Num(mk, 2)} × {Num(m * G, 1)}", $"= {Num(fk, 1)} N" }
            });
            Questions.Add(new Question
            {
                Concept = "A gentle pull", Marks = 2,
                Ask = "A block that needs 20 N to start moving is pulled with 8 N. It doesn't move. What is the friction on it?",
                Options = new[] { "8 N: static friction matches the pull until it reaches its maximum", "20 N: the maximum static friction", "0 N: there is no friction when nothing moves", "12 N: the difference" }, Right = 0,
                Why = "Static friction is only as large as it needs to be. The block is in equilibrium, so the friction equals the pull: 8 N.",
                Slips = { new Slip { Option = 1, Code = "always-max", Help = "20 N is the most that static friction CAN be. With a pull of 8 N, is the block in equilibrium?" } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
