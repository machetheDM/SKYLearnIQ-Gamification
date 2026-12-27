using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished position–time or velocity–time graph of a ball launched from a tower. The learner sets the launch so that it
    /// makes the same graph: the positive direction, the zero point, how the ball starts, the height and the bounce. The
    /// learner's graph is drawn over the given one. When they match, the learner says what the graph's features mean.
    /// In this scene 1 unit is 1 m. Heights are in metres above the ground with up as positive, and get the learner's own
    /// signs only when they are shown.
    /// </summary>
    public class RecreateProjectileGraph : Experiment
    {
        public enum Kinds { Position, Velocity }
        const double G = 9.8, X = 0, Radius = 0.342, Dt = 0.02;
        // The settings, in this order. Each round fixes some of them and lets the learner choose the others.
        public const int Positive = 0, Zero = 1, Launch = 2, Height = 3, Bounce = 4, Count = 5;
        static readonly double[] Starts = { 10, 5, 0, -5, -10 }, Heights = { 10, 15, 20 }, Keeps = { 0, 0.5, 0.75 };
        static readonly string[] Positives = { "Up", "Down" }, Zeros = { "The launcher", "The ground" };
        static readonly string[] StartWords = { "Thrown up at 10 m·s⁻¹", "Thrown up at 5 m·s⁻¹", "Dropped from rest", "Thrown down at 5 m·s⁻¹", "Thrown down at 10 m·s⁻¹" };
        static readonly string[] HeightWords = { "10 m", "15 m", "20 m" }, BounceWords = { "It stops", "It bounces up with 50 % of its speed", "It bounces up with 75 % of its speed" };
        static readonly string[] Gradients = { "Velocity", "Acceleration", "Displacement", "Position" };
        static readonly string[] Features = { "Is at its highest point", "Is on the ground", "Moves at its greatest speed", "Has no acceleration" };
        static readonly string[] Events = { "The ball leaves the launcher", "The ball is at its highest point", "The ball reaches the ground" }, Letters = { "P", "Q", "R" };

        /// <summary>The motion that a setting gives: the time of the landing, the speed after it, and the end.</summary>
        public class Motion
        {
            public int[] Set; public double V0, H, Land, Hit, Up, End;
            public double S => Set[Positive] == 0 ? 1 : -1; public double Z => Set[Zero] == 0 ? H : 0;
            public Motion(int[] set)
            {
                Set = (int[])set.Clone(); V0 = Starts[set[Launch]]; H = Heights[set[Height]];
                Land = (V0 + Math.Sqrt(V0 * V0 + 2 * G * H)) / G; Hit = V0 - G * Land; Up = -Hit * Keeps[set[Bounce]]; End = Land + Up / G;
            }
            /// <summary>Height above the ground, and velocity with up as positive.</summary>
            public double Y(double t) => t <= Land ? Math.Max(0, H + V0 * t - G * t * t / 2) : Math.Max(0, Up * (t - Land) - G * (t - Land) * (t - Land) / 2);
            public double V(double t) => t <= Land ? V0 - G * t : Up - G * (t - Land);
            public double Value(Kinds kind, double t) => kind == Kinds.Position ? Tidy(S * (Y(t) - Z)) : Tidy(S * V(t));
            /// <summary>The time of the highest point, or −1 when the ball only goes down.</summary>
            public double Top => V0 > 0 ? V0 / G : Up > 0 ? End : -1;
            public IEnumerable<(double x, double y)> Curve(Kinds kind)
            {
                for (double t = 0; t < Land - 1e-9; t += Dt) yield return (t, Value(kind, t));
                yield return (Land, kind == Kinds.Position ? Value(kind, Land) : Tidy(S * Hit));
                if (Up <= 0) yield break;
                yield return (Land, Value(kind, Land + 1e-9));
                for (double t = Land + Dt; t < End - 1e-9; t += Dt) yield return (t, Value(kind, t));
                yield return (End, Value(kind, End));
            }
        }
        static double Tidy(double v) => Math.Abs(v) < 1e-9 ? 0 : v;
        /// <summary>The settings that a graph of this kind can show. A velocity graph doesn't show the zero point.</summary>
        public static bool Shows(Kinds kind, int setting) => setting != Zero || kind == Kinds.Position;

        class Round
        {
            public Kinds Kind; public int[] Target; public bool[] Free; public bool Letters, Test, Matched, Finished; public string Title = ""; public int Point = -1;
            public int[] Mine; public int Tries;
        }

        readonly List<Round> rounds = new List<Round>(); Round now, test, last; Motion mine; double clock, deck = 15, arm; bool running, showing;
        GraphBoard board; Prop tower, ball; VectorArrow velocity, plus; Sign velocityName, plusName, heightName, zeroName; Shape heightLine, zeroLine;
        LabChoice positive, zero, start, height, bounce, look, gradient, feature; LabButton draw, next, back, example; LabChoice[] settings;

        public override string Id => "projectile-recreate-graph";
        public override string Title => "Recreate the graph: a ball in free fall";
        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished position–time or velocity–time graph of a ball. Set up the launch so that it makes the same graph, and say what the features of the graph mean.";
        public override string[] Method => new[]
        {
            "Read the axes. Is it a position–time or a velocity–time graph?",
            "Read the graph: the value at t = 0, the gradient, where the ball reaches the ground, and what happens after that.",
            "Set up the launch. You can change only some of the settings. The others are given, and you can't change them.",
            "Launch the ball. Your graph is the dark line. It must run inside the pale line of the given graph.",
            "If it leaves the pale line, read the hint, change one setting, and launch again.",
            "When the graphs match, say what the features of the graph mean, and record it. The questions open after three records."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "How the ball starts, the height, the bounce, the positive direction and the zero point"), ("Dependent", "The position–time or velocity–time graph"), ("Controlled", "Only the gravitational force acts on the ball") };
        public override string[] Safety => new[] { "Never drop or throw things from a real tower or balcony. Keep the landing area clear.", "In class, use a soft ball and a low height." };
        public override string Model => "There is no air resistance. The ball is drawn larger than life, and its time on the ground is too short to show. A ball that bounces keeps part of its speed.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "g = 9,8 m·s⁻², downwards" };

        // ---- the rounds
        Round Make(Kinds kind, bool[] free, Func<int[], bool> want = null, bool letters = false)
        {
            for (int guard = 0; guard < 2000; guard++)
            {
                var t = new[] { Random.Next(2), Random.Next(2), Random.Next(Starts.Length), Random.Next(Heights.Length), Random.Next(Keeps.Length) };
                var m = new Motion(t); if (m.Top < 0 || want != null && !want(t)) continue;
                return new Round { Kind = kind, Target = t, Free = free.Select((f, i) => f && Shows(kind, i)).ToArray(), Letters = letters };
            }
            throw new InvalidOperationException("No graph was found.");
        }
        static bool[] Only(params int[] which) => Enumerable.Range(0, Count).Select(i => which.Contains(i)).ToArray();
        static readonly bool[] Every = Only(Positive, Zero, Launch, Height, Bounce);

        protected override void Build()
        {
            Scene.Room = "ProjectileField";
            tower = Scene.Add("AtpMotionTower", X); tower.Tap = "draw"; Scene.Add("AtpMotionPad", X + 2.6);
            ball = Scene.Add("Ball"); ball.Scale = 1.9; ball.Tap = "draw"; ball["Ball"].Colour = "F59E0B";
            velocity = new VectorArrow(Scene, "059669", 0.1); velocityName = Name("v", "047857");
            plus = new VectorArrow(Scene, "0F172A", 0.09); plusName = Name("", "0F172A");
            heightLine = Scene.Shape("475569", 1, true).Tube(new[] { V3.Zero, V3.Up }, 0.06, 6); heightName = Name("", "334155");
            zeroLine = Scene.Shape("F59E0B", 1, true).Tube(new[] { new V3(-1.4, 0, 0), new V3(1.4, 0, 0) }, 0.06, 6); zeroName = Name("Zero", "92400E");
            board = new GraphBoard(Scene, 7.2, 0.3, 5.4) { Beside = (-4.6, 4.4, -0.6, 27.2), Standing = true };

            positive = Choice("positive", "Positive direction", Positives, Chosen); zero = Choice("zero", "Zero position", Zeros, Chosen); start = Choice("start", "How the ball starts", StartWords, Chosen);
            height = Choice("height", "Height of the launcher", HeightWords, Chosen); bounce = Choice("bounce", "At the ground", BounceWords, Chosen); settings = new[] { positive, zero, start, height, bounce };
            draw = Button("draw", "Launch and draw my graph", Draw, true); draw.Text = () => running ? "Drawing…" : "Launch and draw my graph";
            gradient = Choice("gradient", "The gradient of this graph is the …", Gradients); feature = Choice("feature", "", Features);
            example = Button("example", "Show me how", Example, true); next = Button("next", "Next graph", Next, true); back = Button("back", "Back to my graphs", () => Open(last), false);
            look = Choice("look", "Look at", new[] { "The graph", "The tower" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            bool Set() => !running && !now.Matched && !showing;
            // Every setting that the graph shows is on the screen. Those that are given can't be changed.
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => Set() && now.Title != "" && Shows(now.Kind, k); settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched && !showing && now.Title != "" && !(now.Test && !Closed("Build a graph")); draw.Enabled = () => !running;
            gradient.Visible = feature.Visible = () => now.Matched && !now.Finished && !running && !now.Test && now != rounds[0];
            example.Visible = () => now == rounds[0] && !now.Matched && !running; next.Visible = () => now.Title != "" && !now.Test && !running && (now.Finished || now == rounds[0] && now.Matched); back.Visible = () => now.Test || now.Title == "";
            Read("Time", () => MechanicsShapes.Fix(clock, 2) + " s");

            Table.Columns = new[] { new Column("Graph"), new Column("Positive"), new Column("How the ball starts"), new Column("The gradient is the") }; Table.Needed = 3; Table.MaxRows = 24;

            var demo = Make(Kinds.Velocity, Only(Launch), t => t[Positive] == 0 && t[Launch] == 0 && t[Bounce] == 0); demo.Title = "Example"; rounds.Add(demo);
            rounds.Add(Make(Kinds.Position, Only(Positive)));
            rounds.Add(Make(Kinds.Velocity, Only(Positive, Launch), t => t[Bounce] == 0));
            rounds.Add(Make(Kinds.Position, Only(Positive, Zero, Launch, Height), t => t[Bounce] == 0));
            rounds.Add(Make(Kinds.Velocity, Every, t => t[Bounce] > 0));
            rounds.Add(Make(Kinds.Position, Every, t => t[Bounce] > 0, true));
            for (int i = 1; i < rounds.Count; i++) rounds[i].Title = "Graph " + i;
            test = Make(Kinds.Position, Every, t => t[Bounce] > 0 && t[Launch] != 2); test.Test = true; test.Title = "The graph of the question";
            Open(rounds[0]); Message = "This is an example. Press Show me how, and watch the ball and the two graphs."; Ask();
        }

        bool Closed(string concept) => Questions.Any(q => q.Concept == concept && q.Closed);

        static string Describe(int setting, int value) => setting == Positive ? Positives[value] + " is positive" : setting == Zero ? "Zero is at " + Lower(Zeros[value]) : setting == Launch ? StartWords[value]
            : setting == Height ? "The launcher is " + HeightWords[value] + " above the ground" : value == 0 ? "The ball stops on the ground" : Lower(BounceWords[value]).Replace("it bounces", "The ball bounces");
        static string Lower(string s) => s.Substring(0, 1).ToLowerInvariant() + s.Substring(1);

        void Open(Round q)
        {
            now = q; if (!q.Test && q.Title != "") last = q; running = showing = false; mine = null; clock = 0; gradient.Index = feature.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            var target = new Motion(q.Target); var curve = target.Curve(q.Kind).ToArray();
            double low = Math.Min(0, curve.Min(p => p.y)), high = Math.Max(0, curve.Max(p => p.y)), span = Math.Max(4, high - low), sy = span > 34 ? 10 : 5, end = target.End;
            board.Axes("Time (s)", q.Kind == Kinds.Position ? "Position (m)" : "Velocity (m·s⁻¹)", 0, end + Math.Max(0.45, 0.1 * end), low - 0.08 * span, high + 0.2 * span, end > 4 ? 1 : 0.5, sy);
            board.Given(0, q.Kind == Kinds.Position ? "2563EB" : "047857", "", curve);
            for (int i = 0; i < 3; i++) board.Over(i, 0, 0, "", "0F172A");
            if (q.Letters)
            {
                double[] at = { 0, target.Top, target.Land }; double lift = 0.07 * span;
                for (int i = 0; i < 3; i++) { double y = i == 2 && q.Kind == Kinds.Velocity ? target.S * target.Hit : target.Value(q.Kind, at[i]); board.Over(i, at[i] + (i == 0 ? 0.12 * end / 4 : 0), y + (y >= 0 ? lift : -lift), Letters[i], "7C3AED"); }
                if (q.Point < 0) q.Point = Random.Next(3);
            }
            feature.Label = q.Letters ? $"What happens at point {Letters[q.Point]}?" : q.Kind == Kinds.Position ? "Where the curve is flat for a moment, the ball …" : "Where the line crosses the time axis, the ball …";
            feature.Options = q.Letters ? Events : Features; feature.Index = -1;
            if (q.Matched) { mine = new Motion(q.Mine); Lines(); clock = mine.End; board.Seen = clock; } else board.NoMine();
            Message = Invite();
        }

        string Invite()
        {
            if (now.Test) return "Set up the launch so that it makes this graph. Then check your answer at the question. Your graph is drawn after that.";
            if (now.Finished) return "This graph is finished. Go on to the next one."; if (now.Matched) return "Your graph matches. Now say what the graph shows, and record it.";
            int free = now.Free.Count(f => f);
            return $"{now.Title} is a {(now.Kind == Kinds.Position ? "position–time" : "velocity–time")} graph." + (now.Letters ? " Three points have letters." : "") + (free == 1 ? $" Choose the {Lower(settings[Array.IndexOf(now.Free, true)].Label)}, and launch the ball." : " Choose the settings that you can change, and launch the ball. The others are given.");
        }

        void Chosen()
        {
            if (now == null || running || now.Matched || showing) return;
            for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index;
            if (now.Test) Message = now.Mine.Any(m => m < 0) ? "Choose every setting first." : "Every setting is chosen. Check your answer at the question.";
        }

        void Lines() => board.Mine(0, mine.Curve(now.Kind));

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {Lower(settings[missing].Label)}."; return; }
            mine = new Motion(now.Mine); Lines(); clock = 0; board.Seen = 0; running = true;
            Message = "Watch the ball and your dark line. Does it stay inside the pale line?";
        }

        void Example() { now.Mine[Launch] = now.Target[Launch]; start.Index = now.Target[Launch]; Draw(); Message = "The ball is thrown up at 10 m·s⁻¹. Up is positive, so the line starts at +10 m·s⁻¹. It reaches zero at the highest point."; }

        /// <summary>Shows a graph that belongs to a question. With drawn, the learner's line runs over it as well.</summary>
        void Demo(Round q, bool drawn, string say)
        {
            q.Mine = null; q.Matched = false; Open(q); if (drawn) { now.Mine = (int[])now.Target.Clone(); mine = new Motion(now.Mine); Lines(); clock = 0; running = true; } showing = true; Message = say;
        }

        /// <summary>The first setting that is different, among those that this graph shows. −1 when the graphs are the same.</summary>
        static int Different(Kinds kind, int[] a, int[] b)
        {
            if (a[Positive] != b[Positive]) return Positive; if (kind == Kinds.Position && a[Zero] != b[Zero]) return Zero;
            if (a[Launch] != b[Launch]) return Launch; if (a[Height] != b[Height]) return Height; if (a[Bounce] != b[Bounce]) return Bounce; return -1;
        }

        void Finish()
        {
            running = false; if (showing) return;
            int wrong = Different(now.Kind, now.Target, now.Mine);
            if (wrong >= 0) { now.Tries++; Message = Hint(now, wrong); return; }
            now.Matched = true;
            if (now == rounds[0]) { Message = "The dark line ran inside the pale line, so the launch was right. The gradient of the line is −9,8 m·s⁻²: that is the acceleration. Now try it yourself."; return; }
            if (now.Test) { now.Finished = true; Message = "This is the right graph. The dark line runs inside the pale one."; return; }
            Message = "Your graph matches the given one. Now say what the graph shows, and record it.";
        }

        /// <summary>What to read on the graph, without the answer.</summary>
        static string Hint(Round q, int setting)
        {
            var want = new Motion(q.Target); var got = new Motion(q.Mine); bool position = q.Kind == Kinds.Position;
            string Way(double v) => v > 1e-9 ? "rises" : v < -1e-9 ? "falls" : "is flat";
            switch (setting)
            {
                case Positive:
                    return position ? $"Look at how the given curve bends: it bends {(want.S > 0 ? "down" : "up")}, so its gradient, the velocity, becomes more {(want.S > 0 ? "negative" : "positive")} all the time. The acceleration is g, downwards. Which direction is positive, then?"
                        : $"The gradient of a velocity–time graph is the acceleration. The given line slopes {(want.S > 0 ? "down" : "up")}, so a is {(want.S > 0 ? "negative" : "positive")}. g is downwards. Which direction is positive, then?";
                case Zero: return "At t = 0 the ball hasn't moved yet. Read its position on the given graph at t = 0. Which point is zero, then?";
                case Launch:
                    double a = want.S * want.V0, b = got.S * got.V0;
                    if (position) return Math.Sign(a) != Math.Sign(b) ? $"At t = 0 the given curve {Way(a)}, but yours {Way(b)}. The gradient at t = 0 is the starting velocity." : $"At t = 0 your curve is {(Math.Abs(b) > Math.Abs(a) ? "steeper" : "less steep")} than the given one. The gradient there is the starting velocity. Which speed gives that?";
                    return "Read the velocity at t = 0 on the given line, with its sign. Your line starts at another value.";
                case Height:
                    string where = want.Up > 0 ? position ? "the sharp corner of the curve" : "the jump" : "the end of the " + (position ? "curve" : "line");
                    return $"The ball reaches the ground at {where}. In the given graph that is {(want.Land > got.Land ? "later" : "earlier")} than in yours. What decides how long the ball falls?";
                default:
                    if (want.Up <= 0) return "The given graph ends when the ball reaches the ground. Does the ball bounce?";
                    if (got.Up <= 0) return "The given graph goes on after the ball reaches the ground. What does the ball do there?";
                    return position ? $"After the ground, the given curve rises {(want.Up > got.Up ? "higher" : "less high")} than yours. How fast does the ball leave the ground?"
                        : $"Look at the jump at the ground. Just after it, the given velocity is {(want.Up > got.Up ? "larger" : "smaller")} than yours. What part of its speed does the ball keep?";
            }
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var kind = Random.Next(2) == 0 ? Kinds.Position : Kinds.Velocity; var q = Make(kind, Every, null, Random.Next(2) == 0); q.Title = "Graph " + rounds.Count; rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (showing || now.Test) { Message = "Go back to your graphs first."; return null; } if (now == rounds[0]) { Message = "This is only the example. Record the graphs that you make yourself."; return null; }
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || feature.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            bool position = now.Kind == Kinds.Position;
            if (gradient.Index != (position ? 0 : 1)) { Message = position ? "The gradient is the change in position divided by the change in time. What is that?" : "The gradient is the change in velocity divided by the change in time. What is that?"; return null; }
            int right = now.Letters ? now.Point : 0;
            if (feature.Index != right)
            {
                Message = now.Letters ? $"Find point {Letters[now.Point]} on the graph. Is the ball still at the launcher there, on the ground, or is the {(position ? "curve flat" : "velocity zero")}?"
                    : position ? "The gradient of the curve is the velocity. Where is the velocity zero for a moment?" : "On the time axis the velocity is zero. Where does that happen?"; return null;
            }
            now.Finished = true; gradient.Index = feature.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { $"{now.Title}, {(position ? "position" : "velocity")}", Positives[now.Target[Positive]], StartWords[now.Target[Launch]], Lower(Gradients[position ? 0 : 1]) };
        }

        protected override void Tick(double dt)
        {
            // Before a launch the tower shows the learner's own choices. A height that isn't chosen yet stays in the middle, so that it gives nothing away.
            var m = mine ?? new Motion(now.Target.Select((v, i) => now.Mine[i] >= 0 ? now.Mine[i] : i == Height ? 1 : v).ToArray());
            if (running) { clock += dt; if (clock >= m.End) { clock = m.End; Finish(); } board.Seen = clock; }
            bool moving = mine != null && (running || now.Matched || showing);
            // The carriage goes to the chosen height, and the arm moves out of the way after a launch.
            deck = Ease(deck, m.H, dt == 0 ? 1e9 : 5, dt); if (Math.Abs(deck - m.H) < 0.004) deck = m.H;
            arm = Ease(arm, moving && clock > 0.07 ? 1.5 : 0, dt == 0 ? 1e9 : 14, dt);
            tower["Carriage"].Move = new V3(0, deck, 0); tower["Arm"].Move = new V3(-arm, deck, 0);
            double x = X + 2.6, h = moving ? m.Y(clock) : deck, v = moving ? m.V(clock) : 0;
            ball.At = new V3(x, h + Radius, 0); ball.Turn = new V3(0, 0, moving ? -70 * clock : 0);
            double from = Math.Max(h + Radius, 0.15 - v * 0.28);
            velocity.Show(new V3(x + 0.62, from, 0), new V3(0, v * 0.28, 0), moving && Math.Abs(v) > 0.2); velocityName.Visible = velocity.Shape.Visible; velocityName.At = new V3(x + 1.3, from + v * 0.14, 0);
            Scene.Dots.Clear(); for (double t = 0; moving && t < clock && Scene.Dots.Count < 60; t += 0.1) Scene.Dots.Add(new Dot { At = new V3(t < m.Land ? x : x + 0.4, m.Y(t) + Radius, 0.4), Size = 0.11, Alpha = 0.8, Colour = t < m.Land ? "F59E0B" : "EA580C" });

            // The learner's signs: the positive direction and the zero point, once they are chosen.
            bool sure = now.Mine[Positive] >= 0, zeroSure = now.Mine[Zero] >= 0 && Shows(now.Kind, Zero);
            double way = now.Mine[Positive] == 1 ? -1 : 1; plus.Show(new V3(X - 3.4, way > 0 ? 13.6 : 16.6, 0), new V3(0, way * 3, 0), sure); plusName.Visible = sure; plusName.Text = way > 0 ? "Up is positive" : "Down is positive"; plusName.At = new V3(X - 3.4, way > 0 ? 17.8 : 12.4, 0);
            heightLine.At = new V3(X - 2.0, 0, -0.4); heightLine.Scale = new V3(1, Math.Max(0.01, deck), 1); heightName.Text = Num(deck, 0) + " m"; heightName.At = new V3(X - 2.0, deck / 2, -0.5);
            double z = now.Mine[Zero] == 0 ? deck : 0; zeroLine.Visible = zeroName.Visible = zeroSure; zeroLine.At = new V3(x, z, 0.6); zeroName.At = new V3(x + 2.4, z, 0.6);
            bool beside = board.ShowsBeside; if (!beside) Scene.Dots.Clear();
            foreach (var s in new[] { velocityName, plusName, heightName, zeroName }) s.Visible &= beside; plus.Shape.Visible &= beside; velocity.Shape.Visible &= beside; heightLine.Visible = beside; zeroLine.Visible &= beside;
            tower.Visible = ball.Visible = beside;
            board.Step(dt, running);
        }

        Sign Name(string text, string colour) { var s = Scene.Label(text, 0, 0, 0, 0.9, colour); s.Pixels = 14; return s; }

        public override Graph Graph() => null;

        // ---- the questions
        void Ask()
        {
            var read = Make(Kinds.Velocity, Only(), t => t[Positive] == 1 && t[Launch] <= 1 && t[Bounce] == 0); read.Title = ""; string speed = Num(Starts[read.Target[Launch]], 0);
            Questions.Add(new Question
            {
                Concept = "Read a velocity–time graph", Marks = 2, Ask = "Press Show me. The graph shows the velocity of a ball from the moment it is launched until it reaches the ground. Which statement is true?",
                Options = new[] { "Down is positive, and the ball was thrown UPWARDS", "Up is positive, and the ball was thrown UPWARDS", "Down is positive, and the ball was DROPPED", "Up is positive, and the ball was thrown DOWNWARDS" },
                Why = $"The gradient is +9,8 m·s⁻², so the acceleration, which is downwards, is positive: down is positive. The velocity starts at −{speed} m·s⁻¹, so the ball starts upwards.",
                Slips = { new Slip { Option = 1, Code = "gradient-sign", Help = "The gradient is the acceleration. Its sign tells you which direction is positive." }, new Slip { Option = 2, Code = "start-value", Help = "Read the velocity at t = 0. Is it zero?" }, new Slip { Option = 3, Code = "gradient-sign", Help = "The line starts below the time axis, but look at the gradient. Which direction is g?" } },
                Show = () => Demo(read, false, "Read the value at t = 0, and the gradient of the line."), Prove = () => Demo(read, true, $"The line starts at −{speed} m·s⁻¹ and slopes up. Down is positive, so the ball was thrown up.")
            });
            Questions.Add(new Question
            {
                Concept = "Build a graph", Marks = 6, Uses = new[] { "positive", "zero", "start", "height", "bounce" },
                Ask = "Press Show me. Set up the launch that makes this position–time graph: the positive direction, the zero point, how the ball starts, the height of the launcher and what happens at the ground. Then check your answer.",
                Check = Judge, Solve = () => { if (now != test) Open(test); for (int i = 0; i < Count; i++) { test.Mine[i] = test.Target[i]; settings[i].Index = test.Target[i]; } },
                Why = string.Join(" ", Enumerable.Range(0, Count).Select(i => Describe(i, test.Target[i]) + ".")),
                Show = () => { if (now != test) Open(test); else Message = Invite(); },
                Prove = () => { test.Mine = (int[])test.Target.Clone(); test.Matched = test.Finished = false; Open(test); Draw(); Message = "Watch the launch. The dark line is drawn with the right settings."; }
            });
            Questions.Add(new Question
            {
                Concept = "The gradient after a bounce", Marks = 2, Ask = "A ball falls, bounces and goes up again. How does the gradient of its velocity–time graph after the bounce compare with the gradient before it?",
                Options = new[] { "It is the same: 9,8 m·s⁻² in size, with the same sign", "It is smaller, because the ball moves more slowly after the bounce", "It has the opposite sign, because the ball now moves upwards", "It is zero, because the ball stops at the ground" },
                Why = "In the air only the gravitational force acts on the ball, before and after the bounce. So the acceleration, and the gradient, stay 9,8 m·s⁻² downwards. The two lines are parallel.",
                Slips = { new Slip { Option = 1, Code = "gradient-with-speed", Help = "The gradient is the acceleration. Does a slower ball have a smaller acceleration?" }, new Slip { Option = 2, Code = "acceleration-with-motion", Help = "The acceleration has the direction of the net force, not of the motion." }, new Slip { Option = 3, Code = "stops-at-ground", Help = "The time on the ground is very short. Look at the lines before and after it." } }
            });
            double u = new[] { 5.0, 10.0 }[Random.Next(2)], hh = Heights[Random.Next(Heights.Length)], fall = Math.Round((u + Math.Sqrt(u * u + 2 * G * hh)) / G, 2), deep = 4.9 * fall * fall - u * fall;
            Questions.Add(new Question
            {
                Concept = "Height from a velocity–time graph", Marks = 3, Unit = "m", Within = 0.02,
                Ask = $"Up is positive. A velocity–time graph starts at +{Num(u, 0)} m·s⁻¹ when a ball is thrown up from a tower, and ends {Num(fall)} s later when the ball reaches the ground. Calculate the height of the tower.",
                Answer = () => deep,
                Slips =
                {
                    new Slip { Code = "sign-of-g", Value = () => u * fall + 4.9 * fall * fall, Help = "g is downwards, and up is positive. What sign does a get?" },
                    new Slip { Code = "forgot-start", Value = () => 4.9 * fall * fall, Help = "The ball doesn't start from rest. Put in v<sub>i</sub> too." },
                    new Slip { Code = "forgot-half", Value = () => 9.8 * fall * fall - u * fall, Help = "The equation is Δy = v<sub>i</sub>Δt + ½aΔt²." }
                },
                Working = () => new[] { "Up is positive: v<sub>i</sub> = +" + Num(u, 0) + " m·s⁻¹, a = −9,8 m·s⁻²", "Δy = v<sub>i</sub>Δt + ½aΔt²", $"Δy = ({Num(u, 0)})({Num(fall)}) + ½(−9,8)({Num(fall)})² = −{Num(deep)} m", $"The tower is {Num(deep)} m high." }
            });
            Questions.Add(new Question
            {
                Concept = "Acceleration–time graph", Marks = 2, Ask = "Down is positive. Which describes the acceleration–time graph of a ball that is thrown up and then falls to the ground?",
                Options = new[] { "A horizontal line at +9,8 m·s⁻²", "A horizontal line at −9,8 m·s⁻²", "A straight line that falls from +9,8 m·s⁻² through zero", "Zero at the highest point, and 9,8 m·s⁻² everywhere else" },
                Why = "Only the gravitational force acts, so the acceleration is 9,8 m·s⁻² downwards all the time, also at the highest point. Down is positive, so it is +9,8 m·s⁻².",
                Slips = { new Slip { Option = 1, Code = "sign-mixed", Help = "That is the graph with up as positive." }, new Slip { Option = 2, Code = "velocity-graph", Help = "That describes a velocity–time graph." }, new Slip { Option = 3, Code = "zero-acceleration-at-top", Help = "The velocity is zero at the top. If the acceleration were zero too, the ball would stay there." } }
            });
        }

        Verdict Judge()
        {
            if (now != test) return Verdict.Unread("Press Show me to see the graph first."); Chosen(); if (test.Mine.Any(c => c < 0)) return Verdict.Unread("Choose every setting first.");
            int wrong = Different(test.Kind, test.Target, test.Mine); if (wrong < 0) return Verdict.Right();
            int good = Enumerable.Range(0, Count).Count(i => test.Mine[i] == test.Target[i]);
            string[] codes = { "positive-direction", "zero-point", "starting-velocity", "height", "bounce" };
            return Verdict.Wrong(codes[wrong], $"{good} of the {Count} settings are right. {Hint(test, wrong)}", good / (double)Count);
        }

        // ---- for the tests
        public int[] Target() => (int[])now.Target.Clone();
        public bool[] Free() => (bool[])now.Free.Clone();
        public string GraphKind => now.Kind.ToString();
        public bool HasLetters => now.Letters;
        public GraphBoard Board => board;
        public static IEnumerable<(double x, double y)> CurveOf(string kind, int[] set) => new Motion(set).Curve(kind == "Position" ? Kinds.Position : Kinds.Velocity);
        public static string[] OptionsOf(int setting) => setting == Positive ? Positives : setting == Zero ? Zeros : setting == Launch ? StartWords : setting == Height ? HeightWords : BounceWords;
    }
}
