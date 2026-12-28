using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the force on a ball against time while it hits a wall. The learner sets the collision so that it makes
    /// the same graph: the speed before and the bounce change the area, which is the impulse, and the wall's padding changes the
    /// contact time. A longer contact time spreads the same impulse, so the peak force is lower. A ball that stops from a high
    /// speed and one that bounces from a low speed can have the same impulse, so every setting that makes the same graph is right.
    /// </summary>
    public class RecreateMomentumGraph : Experiment
    {
        public const int Speed = 0, Bounce = 1, Padding = 2, Count = 3;
        public const double Mass = 0.5;                                                     // kg
        static readonly double[] Speeds = { 2, 4, 6 }, Back = { 0, 0.5, 1 }, Times = { 0.05, 0.1, 0.2 };     // m·s⁻¹, part of the speed back, s
        static readonly string[] SpeedWords = { "2 m·s⁻¹", "4 m·s⁻¹", "6 m·s⁻¹" }, BounceWords = { "It stops", "It bounces back at half the speed", "It bounces back at the same speed" }, PaddingWords = { "Hard wall: 0,05 s", "Foam: 0,1 s", "Thick mat: 0,2 s" };
        static readonly string[] Areas = { "The impulse: the change in momentum of the ball", "The kinetic energy that is lost", "The average force", "The contact time" };
        static readonly string[] Longer = { "The peak force is lower, and the impulse stays the same", "The impulse is larger", "The peak force is higher", "The ball loses less momentum" };
        const double Wide = 0.25;

        public class Pulse
        {
            public readonly int[] Set; public readonly double V, After, T;
            public Pulse(int[] set) { Set = (int[])set.Clone(); V = Speeds[set[Speed]]; After = Back[set[Bounce]] * V; T = Times[set[Padding]]; }
            /// <summary>N·s: the change in momentum, with towards the wall positive, so the wall pushes in the negative direction. We plot its size.</summary>
            public double Impulse => Mass * (V + After);
            public double Peak => Impulse * Math.PI / (2 * T);
            public double Average => Impulse / T;
            public double F(double t) => t <= 0.02 || t >= 0.02 + T ? 0 : Peak * Math.Sin(Math.PI * (t - 0.02) / T);
            public bool Same(Pulse o) => Math.Abs(Impulse - o.Impulse) < 1e-9 && Math.Abs(T - o.T) < 1e-9;
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 250; i++) { double t = Wide * i / 250; yield return (t, F(t)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop ball; Shape wall; Sign card; LabChoice speed, bounce, padding, area, longer, look; LabChoice[] settings;

        public override string Id => "momentum-recreate-graph";
        public override string Title => "Recreate the graph: force against time in a collision";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the force on a ball against time while it hits a wall. Set the speed, the bounce and the padding so that the collision makes the same graph, and say what the area under it means.";
        public override string[] Method => new[]
        {
            "Read the graph: how long is the force there, how high is the peak, and how large is the area under it?",
            "Set the free settings. The others are given.",
            "Throw the ball and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and throw again.",
            "When the graphs match, say what the area means and what a longer contact time does, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The speed before, the bounce and the padding"), ("Dependent", "The force on the ball against time"), ("Controlled", "The mass of the ball, 0,5 kg") };
        public override string[] Safety => new[] { "Throw only soft balls, and only at the wall." };
        public override string Model => "The force rises and falls smoothly during the contact. We plot its size; the wall pushes the ball away from the wall. Air resistance is ignored.";
        public override string[] DataSheet => new[] { "Impulse = FΔt = Δp", "p = mv", "Δp = m(v<sub>f</sub> − v<sub>i</sub>)" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            wall = Scene.Shape("94A3B8", 1, true).Panel(0.18, 1.8); wall.At = new V3(-3.55, 0.9, 0);
            ball = Scene.Add("Ball", -2.5, 0.6, 0); ball.Scale = 1.6;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            speed = Choice("speed", "Speed before", SpeedWords, Chosen); bounce = Choice("bounce", "After the collision", BounceWords, Chosen); padding = Choice("padding", "The wall", PaddingWords, Chosen);
            settings = new[] { speed, bounce, padding };
            var draw = Button("draw", "Throw the ball and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Throw the ball and draw";
            area = Choice("area", "The area under the force–time graph is …", Areas); longer = Choice("longer", "With a longer contact time and the same change in velocity …", Longer);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The ball" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            area.Visible = longer.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Impulse", "N·s", 2), new Column("Contact time", "s", 2), new Column("Average force", "N", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Padding)); rounds.Add(Make(Speed)); rounds.Add(Make(Bounce)); rounds.Add(Make(Speed, Padding)); rounds.Add(Make(Speed, Bounce, Padding));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; area.Index = longer.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Time (s)", "Force on the ball (N)", 0, Wide * 1.03, 0, 200, 0.05, 40);
            board.Given(0, "B45309", "", new Pulse(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Pulse(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: the force of the wall on a 0,5 kg ball. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and throw." : free.Length == Count ? "Choose every setting. More than one setting can make the same graph." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Pulse(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Pulse(now.Target); var got = new Pulse(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        public static string Hint(Pulse want, Pulse got)
        {
            if (Math.Abs(want.T - got.T) > 1e-9) return $"Your force lasts {(got.T > want.T ? "longer" : "a shorter time")} than the given one. Which setting changes how long the ball touches the wall?";
            return $"Your force lasts the right time, but the area under your graph is {(got.Impulse > want.Impulse ? "larger" : "smaller")}. The area is the change in momentum. How fast does the ball come in, and does it bounce back?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Speed, Bounce, Padding); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (area.Index < 0 || longer.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (area.Index != 0) { Message = "Force × time is impulse, FΔt. What does the impulse on the ball equal?"; return null; }
            if (longer.Index != 0) { Message = "The change in velocity is the same, so the change in momentum is the same. Spread over a longer time, what happens to the force?"; return null; }
            var p = new Pulse(now.Target); now.Finished = true; area.Index = longer.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, p.Impulse, p.T, Math.Round(p.Average, 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Speed] >= 0 ? "In at " + SpeedWords[now.Mine[Speed]] : "Speed: ?")}\n{(now.Mine[Bounce] >= 0 ? BounceWords[now.Mine[Bounce]] : "Bounce: ?")}\n{(now.Mine[Padding] >= 0 ? PaddingWords[now.Mine[Padding]] : "Wall: ?")}";
            bool beside = board.ShowsBeside; ball.Visible = wall.Visible = card.Visible = beside;
            if (beside)
            {
                double x = -2.0;
                if (running && now.Mine.All(v => v >= 0))
                {
                    var p = new Pulse(now.Mine); double t = clock;
                    x = t < 0.02 ? -2.0 - 1.3 * t / 0.02 : t < 0.02 + p.T ? -3.3 : -3.3 + (t - 0.02 - p.T) * p.After * 3;
                }
                ball.At = new V3(Math.Max(-3.3, Math.Min(-2.0, x)), 0.6, 0);
            }
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double peak = new[] { 40.0, 60, 80 }[Random.Next(3)], width = new[] { 0.1, 0.2 }[Random.Next(2)], imp = 0.5 * peak * width;
            Questions.Add(new Question
            {
                Concept = "Impulse from the area", Marks = 3, Unit = "N·s", Within = 0.02,
                Ask = $"The force on a ball during a collision rises steadily from 0 to {Num(peak, 0)} N and falls steadily back to 0, in {Num(width, 1)} s in all: a triangle on the F–t graph. Calculate the impulse.",
                Answer = () => imp,
                Slips = { new Slip { Code = "rectangle", Value = () => peak * width, Help = "The area of a triangle is ½ × base × height." } },
                Working = () => new[] { "Impulse = area under the F–t graph", $"= ½ × {Num(width, 1)} × {Num(peak, 0)}", $"= {Num(imp, 2)} N·s" }
            });
            double m = 0.4, vi = new[] { 5.0, 8, 10 }[Random.Next(3)], vf = new[] { 3.0, 4 }[Random.Next(2)], t = 0.05, f = m * (vi + vf) / t;
            Questions.Add(new Question
            {
                Concept = "Average force from the change in momentum", Marks = 4, Unit = "N", Within = 0.02,
                Ask = $"A 0,4 kg ball hits a wall at {Num(vi, 0)} m·s⁻¹ and bounces straight back at {Num(vf, 0)} m·s⁻¹. It touches the wall for 0,05 s. Calculate the size of the average force of the wall on the ball.",
                Answer = () => f,
                Slips = { new Slip { Code = "direction-ignored", Value = () => m * (vi - vf) / t, Help = "The ball turns around: take one direction as positive. Then vf and vi have opposite signs." } },
                Working = () => new[] { "Take towards the wall as positive", $"Δp = m(vf − vi) = 0,4(−{Num(vf, 0)} − {Num(vi, 0)}) = −{Num(m * (vi + vf), 2)} kg·m·s⁻¹", $"F = Δp ÷ Δt = −{Num(m * (vi + vf), 2)} ÷ 0,05 = −{Num(f, 0)} N", $"Size: {Num(f, 0)} N, away from the wall" }
            });
            Questions.Add(new Question
            {
                Concept = "Why an airbag helps", Marks = 3,
                Ask = "Use the impulse–momentum theorem to explain how an airbag protects a driver in a crash.",
                Options = new[] { "It makes the contact time longer. The change in momentum is the same, so the force on the driver is smaller", "It makes the change in momentum smaller, so the force is smaller", "It makes the contact time shorter, so the force acts for less time" }, Right = 0,
                Why = "FΔt = Δp. The driver stops either way, so Δp is the same. A larger Δt gives a smaller F.",
                Slips = { new Slip { Option = 1, Code = "less-momentum", Help = "The driver still stops, so the change in momentum is the same. What does the airbag change?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Bouncing against stopping", Marks = 2,
                Ask = "Two identical balls hit a wall at the same speed. One stops; the other bounces back. On which one does the wall exert the larger impulse?",
                Options = new[] { "The one that bounces back: its change in momentum is larger", "The one that stops: it loses all its momentum", "The same: they hit at the same speed" }, Right = 0,
                Why = "The ball that bounces must first stop and then move back, so its velocity changes more: Δp = m(v + v back).",
                Slips = { new Slip { Option = 1, Code = "stop-largest", Help = "To bounce back, the ball must first stop and then gain velocity the other way. Which changes more?" } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
