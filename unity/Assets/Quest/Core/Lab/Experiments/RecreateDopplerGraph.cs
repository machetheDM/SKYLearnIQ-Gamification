using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the frequency that a listener beside a road hears while an ambulance drives past. The learner sets the
    /// siren and the drive so that they make the same graph: the frequency of the siren sets the middle of the drop, the speed of
    /// the ambulance sets how far the frequency is above and below it, and the distance of the listener from the road sets how
    /// sharp the drop is. Each graph has one setting.
    /// </summary>
    public class RecreateDopplerGraph : Experiment
    {
        public const int Siren = 0, Speed = 1, Distance = 2, Count = 3;
        public const double Sound = 340, Wide = 6, Passes = 3;                                   // m·s⁻¹; s; the moment it passes
        static readonly double[] Sirens = { 400, 600, 800 }, Speeds = { 10, 20, 30 }, Distances = { 2, 10, 30 };    // Hz, m·s⁻¹, m
        static readonly string[] SirenWords = { "Siren 400 Hz", "Siren 600 Hz", "Siren 800 Hz" }, SpeedWords = { "10 m·s⁻¹", "20 m·s⁻¹", "30 m·s⁻¹" }, DistanceWords = { "2 m from the road", "10 m from the road", "30 m from the road" };
        static readonly string[] Middles = { "Close to the frequency of the siren", "The frequency the driver hears is lower", "The speed of sound" };
        static readonly string[] Sides = { "The source moves towards the listener, so the waves in front are squashed: a shorter wavelength and a higher frequency", "The siren plays a higher note while it approaches", "The sound travels faster towards the listener" };

        public class Drive
        {
            public readonly int[] Set; public readonly double F, V, D;
            public Drive(int[] set) { Set = (int[])set.Clone(); F = Sirens[set[Siren]]; V = Speeds[set[Speed]]; D = Distances[set[Distance]]; }
            /// <summary>The frequency heard at time t, from the part of the ambulance's velocity along the line to the listener.</summary>
            public double Heard(double t) { double x = V * (t - Passes), towards = -x / Math.Sqrt(x * x + D * D); return F * Sound / (Sound - V * towards); }
            public double High => F * Sound / (Sound - V);
            public double Low => F * Sound / (Sound + V);
            public bool Same(Drive o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 240; i++) { double t = Wide * i / 240; yield return (t, Heard(t)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop ambulance, listener; Sign card; LabChoice siren, speed, distance, middle, side, look; LabChoice[] settings;

        public override string Id => "doppler-recreate-graph";
        public override string Title => "Recreate the graph: an ambulance drives past";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the frequency that a listener hears while an ambulance drives past. Set the siren, the speed and where the listener stands so that the drive makes the same graph, and explain its shape.";
        public override string[] Method => new[]
        {
            "Read the graph: where is the middle of the drop, how far are the high and low parts from it, and how sharp is the drop?",
            "Set the free settings. The others are given.",
            "Drive past and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and drive again.",
            "When the graphs match, explain the shape, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The frequency of the siren, the speed and the distance from the road"), ("Dependent", "The frequency that the listener hears"), ("Controlled", "The speed of sound, 340 m·s⁻¹; still air") };
        public override string[] Safety => new[] { "Stand well back from the road." };
        public override string Model => "The air is still, and the ambulance drives at a steady speed in a straight line. The frequency heard depends on the part of the ambulance's velocity towards the listener.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) ÷ (v ± v<sub>s</sub>) × f<sub>s</sub>", "Speed of sound in air: 340 m·s⁻¹" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3), Random.Next(3) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            ambulance = Scene.Add("Ambulance", -3.2, 0, 0.6); ambulance.Scale = 0.35; listener = Scene.Add("Listener", -2.4, 0, -0.6); listener.Scale = 0.6;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2), Standing = true };
            siren = Choice("siren", "Siren", SirenWords, Chosen); speed = Choice("speed", "Speed of the ambulance", SpeedWords, Chosen); distance = Choice("distance", "The listener stands", DistanceWords, Chosen);
            settings = new[] { siren, speed, distance };
            var draw = Button("draw", "Drive past and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Drive past and draw";
            middle = Choice("middle", "Halfway down the drop, the listener hears a frequency …", Middles); side = Choice("side", "Before the ambulance passes, the frequency is higher because …", Sides);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The road" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            middle.Visible = side.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Siren", "Hz", 0), new Column("Highest heard", "Hz", 0), new Column("Lowest heard", "Hz", 0) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Speed)); rounds.Add(Make(Siren)); rounds.Add(Make(Distance)); rounds.Add(Make(Siren, Speed)); rounds.Add(Make(Siren, Speed, Distance));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; middle.Index = side.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Time (s)", "Frequency heard (Hz)", 0, Wide * 1.03, 300, 900, 1, 100);
            board.Given(0, "7C3AED", "", new Drive(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Drive(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now explain it, and record it."
                : $"{q.Title}: the frequency heard beside the road. The ambulance passes at {Num(Passes, 0)} s. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and drive." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Drive(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Drive(now.Target); var got = new Drive(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now explain it, and record it.";
        }

        public static string Hint(Drive want, Drive got)
        {
            if (Math.Abs(want.F - got.F) > 1e-9) return $"Your whole graph lies {(got.F > want.F ? "higher" : "lower")} than the given one. When the ambulance is right beside the listener, the frequency is close to that of the siren. Where is the middle of the given drop?";
            if (Math.Abs(want.V - got.V) > 1e-9) return $"Your drop is {(got.V > want.V ? "bigger" : "smaller")} than the given one. The faster the ambulance, the further the frequency moves up and down. How fast was it?";
            return $"Your drop is {(got.D > want.D ? "gentler" : "sharper")} than the given one. Close to the road, the ambulance turns from coming to going in a moment. How far away did the listener stand?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Siren, Speed, Distance); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (middle.Index < 0 || side.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (middle.Index != 0) { Message = "Right beside the listener, the ambulance moves neither towards nor away from them. Is there a Doppler shift then?"; return null; }
            if (side.Index != 0) { Message = "The siren plays the same note all the time, and sound travels at 340 m·s⁻¹ in still air. What happens to the waves in front of a moving source?"; return null; }
            var d = new Drive(now.Target); now.Finished = true; middle.Index = side.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, d.F, Math.Round(d.Heard(0.2)), Math.Round(d.Heard(Wide - 0.2)) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Siren] >= 0 ? SirenWords[now.Mine[Siren]] : "Siren: ?")}\n{(now.Mine[Speed] >= 0 ? "Drives at " + SpeedWords[now.Mine[Speed]] : "Speed: ?")}\n{(now.Mine[Distance] >= 0 ? "Listener " + DistanceWords[now.Mine[Distance]] : "Listener: ?")}";
            bool beside = board.ShowsBeside; ambulance.Visible = listener.Visible = card.Visible = beside;
            ambulance.At = new V3(-3.4 + 2.0 * Math.Min(1, (running ? clock : 0) / Wide), 0, 0.6);
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double fs = new[] { 500.0, 700, 900 }[Random.Next(3)], vs = new[] { 15.0, 25, 34 }[Random.Next(3)], up = fs * Sound / (Sound - vs), down = fs * Sound / (Sound + vs);
            Questions.Add(new Question
            {
                Concept = "The frequency as it approaches", Marks = 4, Unit = "Hz", Within = 0.005,
                Ask = $"An ambulance's siren has a frequency of {Num(fs, 0)} Hz. It drives straight towards a listener at {Num(vs, 0)} m·s⁻¹. Calculate the frequency that the listener hears. Take the speed of sound as 340 m·s⁻¹.",
                Answer = () => up,
                Slips = { new Slip { Code = "sign-swapped", Value = () => down, Help = "Towards the listener the frequency goes UP: subtract the speed of the source in the denominator." }, new Slip { Code = "listener-formula", Value = () => fs * (Sound + vs) / Sound, Help = "Here the SOURCE moves, so its speed goes in the denominator, not the numerator." } },
                Working = () => new[] { "f<sub>L</sub> = v ÷ (v − v<sub>s</sub>) × f<sub>s</sub>", $"= 340 ÷ (340 − {Num(vs, 0)}) × {Num(fs, 0)}", $"= {Num(up, 1)} Hz" }
            });
            double hi = new[] { 680.0, 720, 760 }[Random.Next(3)], lo = Math.Round(hi * (Sound - 20) / (Sound + 20)), v2 = Sound * (hi - lo) / (hi + lo);
            Questions.Add(new Question
            {
                Concept = "The speed from the graph", Marks = 5, Unit = "m·s⁻¹", Within = 0.02,
                Ask = $"From a graph like the one on the board, a listener hears {Num(hi, 0)} Hz while an ambulance approaches and {Num(lo, 0)} Hz after it has passed. Calculate the speed of the ambulance. Take the speed of sound as 340 m·s⁻¹.",
                Answer = () => v2,
                Slips = { new Slip { Code = "difference-only", Value = () => hi - lo, Help = "The difference in frequency is not a speed. Write the Doppler equation for both parts, and solve them together." } },
                Working = () => new[] { $"Approaching: {Num(hi, 0)} = 340f<sub>s</sub> ÷ (340 − v<sub>s</sub>)", $"Moving away: {Num(lo, 0)} = 340f<sub>s</sub> ÷ (340 + v<sub>s</sub>)", $"Divide: {Num(hi, 0)} ÷ {Num(lo, 0)} = (340 + v<sub>s</sub>) ÷ (340 − v<sub>s</sub>)", $"v<sub>s</sub> = 340({Num(hi, 0)} − {Num(lo, 0)}) ÷ ({Num(hi, 0)} + {Num(lo, 0)}) = {Num(v2, 1)} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "A faster ambulance on the graph", Marks = 2,
                Ask = "The same ambulance drives past again, faster. How does the graph of the frequency heard change?",
                Options = new[] { "The high part is higher and the low part is lower", "The whole graph moves up", "The graph stays the same, but the drop comes sooner" }, Right = 0,
                Why = "A faster source squashes the waves in front more and stretches the waves behind more, so the frequency moves further from that of the siren both ways.",
                Slips = { new Slip { Option = 1, Code = "only-up", Help = "After it passes, the ambulance moves away faster too. What happens to the frequency then?" } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 3; c++) yield return new[] { a, b, c }; }
    }
}
