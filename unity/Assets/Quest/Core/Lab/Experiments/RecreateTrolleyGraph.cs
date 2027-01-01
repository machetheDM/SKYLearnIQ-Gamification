using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10 formal practical: the motion of a trolley, with its position–time, velocity–time and acceleration–time graphs, as
    /// "recreate the graph". The learner gets one finished graph and sets the trolley's starting velocity and the runway (tilted down,
    /// made up for friction, or sloping up) so that the trolley makes the same graph. Then they say what the gradient or the area of
    /// that graph gives, and describe the motion in words. The three graphs of one motion are linked: x = v₀t + ½at², v = v₀ + at, a.
    /// </summary>
    public class RecreateTrolleyGraph : Experiment, IGrade10
    {
        public const int Begin = 0, Runway = 1, Count = 2;
        public const int XT = 0, VT = 1, AT = 2;
        public const double Time = 5;
        public static readonly double[] Starts = { 0, 0.2, 0.4 };
        public static readonly double[] Accelerations = { 0.2, 0, -0.1 };
        static readonly string[] StartWords = { "Let go from rest", "Pushed off at 0,2 m·s⁻¹", "Pushed off at 0,4 m·s⁻¹" };
        static readonly string[] RunwayWords = { "Tilted down", "Tilted just enough to make up for friction", "Sloping up" };
        public static readonly string[] GraphNames = { "position–time", "velocity–time", "acceleration–time" };
        public static readonly string[] GraphReadings =
        {
            "The gradient gives the velocity of the trolley",
            "The gradient gives the acceleration of the trolley",
            "The area between the graph and the time axis gives the change in velocity",
            "The gradient gives the displacement of the trolley",
            "The area between the graph and the time axis gives the acceleration"
        };
        public static readonly string[] Motions =
        {
            "It stays at rest",
            "It moves at a constant velocity",
            "It speeds up at a constant rate",
            "It slows down at a constant rate, stops, and rolls back",
            "It starts from rest and rolls back, speeding up"
        };

        /// <summary>One setting of the apparatus, and the three graphs it makes.</summary>
        public class Setup
        {
            public readonly int[] Set;
            public Setup(int[] set) { Set = (int[])set.Clone(); }
            public double V0 => Starts[Set[Begin]];
            public double A => Accelerations[Set[Runway]];
            public double X(double t) => V0 * t + 0.5 * A * t * t;
            public double V(double t) => V0 + A * t;
            public double Y(int kind, double t) => kind == XT ? X(t) : kind == VT ? V(t) : A;
            public IEnumerable<(double x, double y)> Curve(int kind) { for (int i = 0; i <= 100; i++) { double t = Time * i / 100; yield return (t, Y(kind, t)); } }
            public bool Same(Setup o, int kind) => Enumerable.Range(0, 11).All(i => Math.Abs(Y(kind, Time * i / 10) - o.Y(kind, Time * i / 10)) < 1e-6);
            /// <summary>The words of Motions that describe this motion.</summary>
            public int Motion => A > 0 ? 2 : A == 0 ? (V0 == 0 ? 0 : 1) : V0 > 0 ? 3 : 4;
        }

        /// <summary>The right answer of the reading question for each kind of graph.</summary>
        public static int ReadingOf(int kind) => kind == XT ? 0 : kind == VT ? 1 : 2;

        class Round { public int Kind; public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop trolley; Sign card; LabChoice start, runway, reading, motion, look; LabChoice[] settings;

        public override string Id => "trolley-recreate-graph";
        public override string Title => "Recreate the graph: the motion of a trolley";
        public override string Topic => "Motion in one dimension";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "You get a finished position–time, velocity–time or acceleration–time graph of a trolley. Set how the trolley starts and how the runway slopes so that it makes the same graph. Then say what the graph's gradient or area gives, and describe the motion.";
        public override string[] Method => new[]
        {
            "Read the graph: which kind is it? Is it a straight line or a curve? Does it go up, stay level or go down? Where does it start?",
            "Set the free settings. The others are given.",
            "Let the trolley go. Your graph is the dark line. It must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and run it again.",
            "When the graphs match, say what the gradient or the area gives, describe the motion, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Time"), ("Dependent", "The position, velocity or acceleration of the trolley"), ("Controlled", "The slope of the runway and the trolley's starting velocity, during one run") };
        public override string[] Safety => new[] { "Stop the trolley at the end of the runway, so that it doesn't fall off the bench.", "Keep fingers away from the wheels of a moving trolley." };
        public override string Model => "The virtual trolley's acceleration is exactly constant. A real trolley is measured with a ticker timer, a motion sensor or a phone video, and its points scatter a little around the line.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δx = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔx", "Δx = ½(v<sub>i</sub> + v<sub>f</sub>)Δt" };

        Round Make(int kind, params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(3) };
            if (kind == AT) free = free.Where(f => f != Begin).ToArray();     // every start gives the same a–t graph
            return new Round { Kind = kind, Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            Scene.Add("TrolleyTrack", -2.4, 0, 0).Scale = 0.35;
            trolley = Scene.Add("Trolley", -3.4, 0.12, 0); trolley.Scale = 0.6; foreach (var p in new[] { "Magnet", "Mass1", "Mass2", "Spring", "Velcro" }) trolley[p].Visible = false;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -0.95, -0.4, 3.2), Standing = true };
            start = Choice("start", "How the trolley starts", StartWords, Chosen); runway = Choice("runway", "The runway", RunwayWords, Chosen);
            settings = new[] { start, runway };
            var draw = Button("draw", "Let go and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Let go and draw";
            reading = Choice("reading", "On this graph …", GraphReadings); motion = Choice("motion", "Describe the motion of the trolley", Motions);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The trolley" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            reading.Visible = motion.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Kind"), new Column("v at 0 s", "m·s⁻¹", 1), new Column("a", "m·s⁻²", 2), new Column("v at 5 s", "m·s⁻¹", 2) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(VT, Begin)); rounds.Add(Make(VT, Runway)); rounds.Add(Make(XT, Begin)); rounds.Add(Make(AT, Runway)); rounds.Add(Make(XT, Begin, Runway)); rounds.Add(Make(VT, Begin, Runway));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; reading.Index = motion.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            if (q.Kind == XT) board.Axes("Time (s)", "Position (m)", 0, Time * 1.03, -1.5, 4.6, 1, 1);
            else if (q.Kind == VT) board.Axes("Time (s)", "Velocity (m·s⁻¹)", 0, Time * 1.03, -0.6, 1.5, 1, 0.2);
            else board.Axes("Time (s)", "Acceleration (m·s⁻²)", 0, Time * 1.03, -0.15, 0.25, 1, 0.05);
            board.Given(0, "0F766E", "", new Setup(q.Target).Curve(q.Kind));
            if (q.Matched) { board.Mine(0, new Setup(q.Mine).Curve(q.Kind)); clock = Time; board.Seen = Time; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: a {GraphNames[q.Kind]} graph of the trolley. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and let it go." : "Choose the free settings, and let it go.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Setup(now.Mine).Curve(now.Kind)); clock = 0; board.Seen = 0; running = true; Message = "The trolley runs for 5 s. Does your dark line stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Setup(now.Target); var got = new Setup(now.Mine);
            if (!got.Same(want, now.Kind)) { Message = Hint(want, got, now.Kind); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        /// <summary>A hint about what to read on the graph, for the first thing that differs. It never names the setting to choose.</summary>
        public static string Hint(Setup want, Setup got, int kind)
        {
            if (kind == AT) return want.A > got.A ? "The given line is higher than yours. On an a–t graph the height is the acceleration. Which runway gives a larger acceleration?" : "The given line is lower than yours. Below the time axis means the acceleration points backwards. Which runway does that?";
            if (kind == VT)
            {
                if (want.V0 != got.V0) return $"The given line starts {(want.V0 > got.V0 ? "higher" : "lower")} than yours. Where a v–t graph starts is the velocity at 0 s.";
                return want.A > got.A ? "The given line is steeper upwards than yours. The gradient of a v–t graph is the acceleration." : "The given line slopes down more than yours. A gradient below zero means the trolley is slowing down, or speeding up backwards.";
            }
            if (want.V0 != got.V0) return want.V0 > got.V0 ? "At the start, the given line is steeper than yours. The gradient of an x–t graph is the velocity. Did the trolley start faster?" : "At the start, the given line is less steep than yours. The gradient of an x–t graph is the velocity. Did the trolley start slower?";
            return want.A > got.A ? "The given line curves upwards more than yours: its gradient grows faster. What makes the velocity grow?" : "The given line curves downwards more than yours: its gradient gets smaller and may turn below zero. What makes the trolley slow down?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { int kind = Random.Next(3); var q = Make(kind, Begin, Runway); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (reading.Index < 0 || motion.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            var p = new Setup(now.Target);
            if (reading.Index != ReadingOf(now.Kind)) { Message = now.Kind == XT ? "The gradient of an x–t graph is Δx/Δt. What is the rate of change of position?" : now.Kind == VT ? "The gradient of a v–t graph is Δv/Δt. What is the rate of change of velocity?" : "On an a–t graph, the height × the time = a × Δt. What does that give?"; return null; }
            if (motion.Index != p.Motion) { Message = "Look at the velocity: does it start at zero? Does it grow, stay the same, or shrink and turn below zero?"; return null; }
            now.Finished = true; reading.Index = motion.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, GraphNames[now.Kind], p.V0, p.A, Math.Round(p.V(Time), 2) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Time / 4; if (clock >= Time) { clock = Time; Finish(); } board.Seen = clock; }
            string Word(int i, string[] words, string name) => now.Mine[i] >= 0 ? words[now.Mine[i]] : name + ": ?";
            card.Text = $"{Word(Begin, StartWords, "Start")}\n{Word(Runway, RunwayWords, "Runway")}";
            bool beside = board.ShowsBeside; trolley.Visible = card.Visible = beside;
            double x = now.Mine.All(m => m >= 0) && (running || now.Matched) ? new Setup(now.Mine).X(running ? clock : Time) : 0;
            trolley.At = new V3(-3.0 + Math.Max(-0.6, Math.Min(1.6, x * 0.35)), 0.12, 0);
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double vi = new[] { 2, 4, 5 }[Random.Next(3)], a = new[] { 1.5, 2, 2.5 }[Random.Next(3)], t = new[] { 4, 6, 8 }[Random.Next(3)];
            double vf = vi + a * t, dx = 0.5 * (vi + vf) * t;
            Questions.Add(new Question
            {
                Concept = "Acceleration in words", Marks = 2, Ask = "Which statement defines acceleration?",
                Options = new[] { "The rate of change of velocity", "The rate of change of position", "The change in velocity", "The rate of change of speed in any direction" },
                Why = "Acceleration is the rate of change of velocity: Δv/Δt. It is a vector.",
                Slips =
                {
                    new Slip { Option = 1, Code = "rate-of-position", Help = "The rate of change of position is the velocity." },
                    new Slip { Option = 2, Code = "no-rate", Help = "A change on its own isn't a rate. How quickly does it change?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Acceleration from a v–t graph", Marks = 3, Unit = "m·s⁻²",
                Ask = $"A v–t graph of a trolley is a straight line from {Num(vi, 1)} m·s⁻¹ at 0 s to {Num(vf, 1)} m·s⁻¹ at {Num(t, 0)} s. Calculate the acceleration of the trolley.",
                Answer = () => a,
                Working = () => new[] { "a = gradient = Δv/Δt", $"a = ({Num(vf, 1)} − {Num(vi, 1)})/({Num(t, 0)} − 0)", $"a = {Num(a, 2)} m·s⁻²" },
                Why = "The gradient of a velocity–time graph is the acceleration.",
                Slips =
                {
                    new Slip { Value = () => vf / t, Code = "final-over-time", Help = "The trolley didn't start from rest. Use the change in velocity." },
                    new Slip { Value = () => t / (vf - vi), Code = "upside-down", Help = "The gradient is the rise over the run: Δv divided by Δt." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Displacement from the area", Marks = 4, Unit = "m", Within = 0.02,
                Ask = "Use the same graph. Calculate the displacement of the trolley in that time.",
                Answer = () => dx,
                Working = () => new[] { "Δx = area under the v–t graph", $"Δx = ½({Num(vi, 1)} + {Num(vf, 1)})({Num(t, 0)})", $"Δx = {Num(dx, 1)} m" },
                Why = "The area between a v–t graph and the time axis is the displacement. Here it is a trapezium: a rectangle and a triangle.",
                Slips =
                {
                    new Slip { Value = () => vf * t, Code = "rectangle-only", Help = "The velocity didn't stay at its final value all the time. Use the whole shape under the line." },
                    new Slip { Value = () => 0.5 * vf * t, Code = "triangle-only", Help = "The line doesn't start at zero velocity. There is a rectangle under the triangle." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Reading an x–t graph", Marks = 2, Ask = "A trolley's position–time graph is a straight line that slopes upwards. What does that tell you?",
                Options = new[] { "The trolley moves at a constant velocity", "The trolley speeds up at a constant rate", "The trolley is at rest", "The trolley slows down" },
                Why = "A straight x–t line has the same gradient everywhere, so the velocity doesn't change. A curve would show acceleration.",
                Slips = { new Slip { Option = 1, Code = "xt-as-vt", Help = "That would be true of a v–t graph. On an x–t graph, the gradient is the velocity." } }
            });
            Questions.Add(new Question
            {
                Concept = "Why the runway is tilted", Marks = 2, Ask = "Why is the runway tilted a little to get a constant velocity?",
                Options = new[] { "So that a part of the trolley's weight down the slope balances friction, and the net force is zero", "So that the trolley speeds up", "So that friction disappears", "So that the trolley's mass stays the same" },
                Why = "With no net force, a moving trolley keeps a constant velocity (Newton's first law). The slope makes up for the friction that would slow it down.",
                Slips = { new Slip { Option = 2, Code = "friction-gone", Help = "Friction still acts. Something else balances it." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public int KindNow => now.Kind; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) yield return new[] { a, b }; }
    }
}
