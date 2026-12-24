using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// Finding g with a ticker-timer. The tape is drawn at its real size, 1 unit = 10 cm, so its dots can be read against a
    /// metre rule. Downwards is positive.
    /// </summary>
    public class FreeFall : Experiment
    {
        const double T = 0.02, G = 9.8, Slow = 0.2;          // s between dots, m·s⁻², and how fast the fall is shown
        const double TapeDrag = 0.06;                       // N, the tape rubbing in the timer
        const double HookTop = 9.2, Strike = 9.7, TapeLeft = -3.9, TapeZ = -1.0;
        static readonly double[] Masses = { 0.2, 0.5, 1.0 };
        static readonly string[] Names = { "0,2 kg", "0,5 kg", "1,0 kg" }, Colours = { "DB2777", "059669", "2563EB" };
        enum Stage { Ready, Falling, Tape }

        Stage stage;
        double clock, fallen, rest, a;                      // time since release; distance in m; time stopped on the foam
        bool timerOn;
        double phase;                                       // time from release to the next tick, s
        int ticks;                                          // dots made since release
        int tapeMass = -1;                                  // the mass on the tape that lies on the bench
        readonly List<V3> dots = new List<V3>();
        double[] marks = new double[0];                     // readings on the metre rule, m
        readonly Dictionary<Cell[], int> rows = new Dictionary<Cell[], int>();     // which dot each row is

        Prop stand, mass, reader, rule;
        LabChoice load, chart;
        LabSlider dot;
        LabButton timerButton, releaseButton;
        Shape front, behind, loose, specks, flat, flatSpecks;
        Sign note, name;
        Question velocity, gradient, percent;
        double other;                                       // another group's value of g

        public override string Id => "free-fall-g";
        public override string Title => "Acceleration due to gravity with a ticker-timer";
        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the acceleration due to gravity from the gradient of a velocity–time graph.";
        public override string[] Method => new[]
        {
            "Choose a mass. Switch on the ticker-timer, then let the mass fall.",
            "The tape is laid next to a metre rule. Move the reader to a dot and record it.",
            "Record at least five dots, spread along the tape.",
            "For each dot, velocity = distance between the dots on each side ÷ time for two gaps.",
            "Use the gradient of the velocity–time graph as g."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Time"), ("Dependent", "Position, and so velocity"), ("Controlled", "Same mass on one tape, same timer frequency (50 Hz), same place")
        };
        public override string[] Safety => new[] { "Keep feet and hands away from where the mass lands. Use a soft tray.", "Clamp the stand to the bench so that it can't fall over." };
        public override string Model => "The fall is shown five times slower than real life. The tape rubs with a steady small force of 0,06 N, and each reading on the rule is good to about 1 mm.";
        public override string[] DataSheet => new[] { "v = Δx ÷ Δt", "a = Δv ÷ Δt", "Timer: 50 Hz, so one gap is 0,02 s", "Percentage error = |experimental − accepted| ÷ accepted × 100", "Accepted value: 9,8 m·s⁻²" };

        protected override void Build()
        {
            other = new[] { 9.2, 9.3, 9.4, 9.5 }[Random.Next(4)];
            stand = Scene.Add("TickerStand", 0, 0, 0.9); stand.Tap = "timer";
            Scene.Add("FoamTray", 0, 0, 0.9);
            mass = Scene.Add("DropMass", 0, 0, 0.84); mass.Tap = "release";
            rule = Scene.Add("MetreRule", TapeLeft, 0, TapeZ - 0.42);
            reader = Scene.Add("TapeReader", TapeLeft, 0.05, TapeZ); reader.Tap = "dot";
            front = Scene.Shape("FBF7EC").Panel(0.17, 1); behind = Scene.Shape("EFE8D6").Panel(0.17, 1); loose = Scene.Shape("F4EEDD");
            specks = Scene.Shape("1F2937", 1, true); flat = Scene.Shape("FBF7EC").Panel(8.6, 0.42); flatSpecks = Scene.Shape("1F2937", 1, true);
            flat.Turn = flatSpecks.Turn = new V3(90, 0, 0);
            note = Scene.Label("", 2.6, 6, 0.9, 0.42); name = Scene.Label("", 0, 0, 0, 0.36);

            timerButton = Button("timer", "Ticker-timer", () => { timerOn = !timerOn; Message = timerOn ? "The timer makes 50 dots each second. Let the mass fall." : "The timer is off."; });
            timerButton.Text = () => timerOn ? "Switch the timer off" : "Switch the timer on"; timerButton.Visible = () => stage == Stage.Ready;
            releaseButton = Button("release", "Let the mass fall", Release, true); releaseButton.Visible = () => stage == Stage.Ready; releaseButton.Enabled = () => CanDelete;
            load = Choice("load", "Falling mass", Names, () => Message = "Switch on the timer before you let go."); load.Index = 2;
            load.Visible = () => stage == Stage.Ready;
            dot = Slider("dot", "Reader at dot", 1, 18, 1, 4); dot.Visible = () => stage == Stage.Tape && marks.Length > 2;
            chart = Choice("chart", "Graph", new[] { "Position–time", "Velocity–time" }); chart.Visible = () => stage == Stage.Tape;
            Button("again", "Set up another fall", Again).Visible = () => stage == Stage.Tape;
            Read("Ticker-timer", () => timerOn ? "On, 50 Hz" : "Off");
            Read("Time from dot 0", () => stage == Stage.Tape && marks.Length > 2 ? Fix(dot.Value * T, 2) + " s" : stage == Stage.Falling ? Fix(Math.Min(clock, 9), 2) + " s" : "–");
            Read("Position on the rule", () => stage == Stage.Tape && marks.Length > 2 ? Fix(100 * marks[(int)dot.Value], 1) + " cm" : "–");

            Table.Columns = new[] { new Column("Mass", "kg", 1), new Column("Time", "s", 2), new Column("Position", "m", 3), new Column("Distance over two gaps", "m", 3) };
            Table.Needed = 5; Table.MaxRows = 14;
            a = Fall(load.Index); Lay();
            Message = "The mass hangs from a paper tape. Switch on the ticker-timer first.";
            Ask();
        }

        double Size => 0.78 + 0.3 * load.Index;
        static double Fall(int m) => G - TapeDrag / Masses[m];

        void Release()
        {
            stage = Stage.Falling; clock = fallen = rest = 0; dots.Clear(); a = Fall(load.Index);
            phase = timerOn ? 0.004 + 0.016 * Random.NextDouble() : 99; ticks = 0;
            if (timerOn) dots.Add(new V3(0, (Strike - HookTop) / 10, 0));
            Message = "The mass falls and pulls the tape through the timer.";
        }

        void Again() { stage = Stage.Ready; fallen = 0; timerOn = false; dots.Clear(); Message = "A new tape is in the timer. Choose a mass and switch on the timer."; }

        /// <summary>Lays the finished tape next to the metre rule.</summary>
        void Lay()
        {
            stage = dots.Count > 0 || clock > 0 ? Stage.Tape : Stage.Ready;
            flat.Visible = flatSpecks.Visible = false; marks = new double[0];
            if (stage != Stage.Tape) return;
            tapeMass = load.Index;
            if (dots.Count > 2)
            {
                double first = dots[0].Y;
                marks = dots.Select((d, i) => i == 0 ? 0 : Math.Round(d.Y - first + Wobble(0.0005), 3)).ToArray();
                dot.Max = marks.Length - 2; dot.Value = Math.Min(dot.Value, dot.Max);
                flatSpecks.Specks(dots.Select(d => new V3((d.Y - first) * 10, 0, 0)).ToList(), 0.034); flatSpecks.Visible = true;
                // This tape replaces an older one for the same mass.
                foreach (var old in Table.Rows.Where(r => r[0].Number == Masses[tapeMass]).ToList()) Table.Rows.Remove(old);
                Message = "Move the reader to a dot. Record at least five dots, spread along the tape.";
            }
            else Message = "The tape is blank, because the timer was off. Set up another fall.";
            flat.Visible = true;
        }

        protected override void Tick(double dt)
        {
            if (stage == Stage.Falling)
            {
                double step = dt * Slow, end = (HookTop - 0.58 - 0.94 * Size) / 10;      // the foam gives way a little
                clock += step;
                while (phase + ticks * T <= clock)
                {
                    double t = phase + ticks * T, x = 0.5 * a * t * t; ticks++;
                    if (x < end) dots.Add(new V3(0, (Strike - HookTop) / 10 + x, 0));
                }
                fallen = Math.Min(end, 0.5 * a * clock * clock);
                if (fallen >= end && (rest += dt) > 0.7) Lay();
            }
            bool tape = stage == Stage.Tape;
            double hook = HookTop - fallen * 10, size = Size;
            mass.Scale = size; mass.At = new V3(0, hook - 0.94 * size, 0.84);
            stand["Clip"].Visible = stage == Stage.Ready;
            beat += dt * 40; stand["Arm"].Turn = new V3(0, 0, timerOn && !tape ? 3 * Math.Sin(beat) : 0);
            stand["Arm"].Glow = 0;

            // The tape: down the front, over the roller and loose behind it.
            const double roller = 10.5, z = 0.84;
            front.Visible = behind.Visible = loose.Visible = specks.Visible = !tape;
            front.At = new V3(0, (hook + roller) / 2, z); front.Scale = new V3(1, roller - hook, 1);
            double low = Math.Max(1.4, 1.9 + (9.2 - hook) * 1.0);
            behind.At = new V3(0, (low + roller) / 2, z + 0.31); behind.Scale = new V3(1, roller - low, 1);
            if (loose.Points.Length == 0) loose.Sheet(2, 10, (u, v) => new V3((u - 0.5) * 0.17, roller + Math.Sin(v * Math.PI) * 0.155, z + 0.155 - Math.Cos(v * Math.PI) * 0.155));
            if (!tape) { if (made != dots.Count) { made = dots.Count; specks.Specks(dots.Select(d => new V3(d.X, d.Y * 10, 0)).ToList(), 0.034); } specks.At = new V3(0, hook, z - 0.012); }
            else made = -1;

            rule.Visible = tape; reader.Visible = tape && marks.Length > 2;
            if (!tape) flat.Visible = flatSpecks.Visible = false;
            flat.At = new V3(TapeLeft + 4.2, 0.045, TapeZ); flatSpecks.At = new V3(TapeLeft, 0.055, TapeZ);
            if (reader.Visible) { shown = Ease(shown, marks[(int)dot.Value] * 10, 12, dt); reader.At = new V3(TapeLeft + shown, 0, TapeZ); }
            name.Visible = reader.Visible; name.Text = "Dot " + Num(dot.Value); name.At = new V3(TapeLeft + shown, 0.75, TapeZ + 0.5);
            note.Visible = stage == Stage.Falling; note.Text = "5 times slower\n" + Fix(clock, 2) + " s";
            if (tape) Scene.Look(0, 0, -0.45, 12.6, 0, 50); else Scene.Look(0.5, 6.8, 0.5, 24, 14, 6);
            timerButton.Main = !timerOn; releaseButton.Main = timerOn;
            Reask();
        }
        double beat, shown;
        int made = -1;

        protected override Cell[] Measure()
        {
            if (stage != Stage.Tape) { Message = "First let the mass fall, so that you have a tape to read."; return null; }
            if (marks.Length < 3) { Message = "There are no dots on this tape. The timer was off."; return null; }
            int n = (int)dot.Value; double m = Masses[tapeMass];
            if (Table.Rows.Any(r => r[0].Number == m && rows[r] == n)) { Message = "This dot is already in the table. Move the reader."; return null; }
            var row = new Cell[] { m, n * T, marks[n], marks[n + 1] - marks[n - 1] };
            rows[row] = n;
            int left = Table.Needed - Table.Rows.Count - 1;
            Message = left > 0 ? $"Recorded. Move the reader and record {left} more." : "Recorded. Look at the graph, then answer the questions.";
            return row;
        }

        // ---- results
        static double Speed(Cell[] r) => r[3].Number / (2 * T);
        /// <summary>The mass with the most rows, because the questions use one line only.</summary>
        double Best => Table.Rows.Count == 0 ? 1.0 : Table.Rows.GroupBy(r => r[0].Number).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).First().Key;
        double Gradient
        {
            get
            {
                var p = Table.Rows.Where(r => r[0].Number == Best).Select(r => (r[1].Number, Speed(r))).ToList();
                return p.Count < 2 ? 9.7 : Quest.Lab.Graph.BestFit(p).gradient;
            }
        }
        // The later dots have larger gaps, so the last row is the kindest one to ask about.
        Cell[] Asked => Table.Rows.Count > 0 ? Table.Rows.OrderByDescending(r => r[3].Number).First() : new Cell[] { 1.0, 0.24, 0.26, 0.092 };

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            bool v = chart.Index == 1;
            var g = new Graph { Title = v ? "Velocity against time" : "Position against time", X = "Time (s)", Y = v ? "Velocity (m·s⁻¹)" : "Position (m)", MinX = 0, MaxX = 0.4 };
            for (int i = 0; i < 3; i++)
            {
                var p = Table.Rows.Where(r => r[0].Number == Masses[i]).OrderBy(r => r[1].Number).Select(r => (r[1].Number, v ? Speed(r) : r[2].Number)).ToList();
                if (p.Count > 0) g.Series.Add(new Series { Name = Names[i], Colour = Colours[i], Points = p, Fit = v });
            }
            return g;
        }

        void Reask()
        {
            var r = Asked;
            velocity.Ask = $"At {Fix(r[1].Number, 2)} s, the distance over two gaps is {Fix(r[3].Number, 3)} m. Calculate the velocity of the mass at this time. Downwards is positive.";
            gradient.Ask = $"Use the velocity–time graph for your {Num(Best, 1)} kg mass, or your table. Calculate the gradient, and so the acceleration due to gravity.";
            percent.Ask = $"Another group finds {Num(other)} m·s⁻² for g. Calculate their percentage error.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Free fall", Marks = 1, Ask = "When is an object in free fall?",
                Options = new[] { "When it moves downwards at a constant velocity", "When the only force on it is the gravitational force", "When no forces act on it" }, Right = 1,
                Why = "In free fall the gravitational force is the only force acting on the object.",
                Slips = { new Slip { Option = 0, Code = "constant-velocity", Help = "Look at the gaps between the dots." }, new Slip { Option = 2, Code = "no-force", Help = "With no force there would be no acceleration." } }
            });
            Questions.Add(velocity = new Question
            {
                Concept = "Velocity from a ticker tape", Marks = 2, Unit = "m·s⁻¹", Within = 0.02, Answer = () => Speed(Asked),
                Slips =
                {
                    new Slip { Code = "one-gap", Value = () => Speed(Asked) * 2, Help = "The distance is over two gaps, so the time is two gaps as well." },
                    new Slip { Code = "average-from-start", Value = () => Asked[3].Number / Asked[1].Number, Help = "Divide by the time for two gaps, not by the time from dot 0." }
                },
                Working = () => new[] { "Δt = 2 × 0,02 = 0,04 s", $"v = Δx ÷ Δt = {Num(Asked[3].Number, 3)} ÷ 0,04", $"= {Num(Speed(Asked))} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Position–time graph", Marks = 2, Ask = "Why does the position–time graph curve upwards?",
                Options = new[] { "The velocity increases, so the gradient increases", "The acceleration increases", "The mass moves back up at the end" }, Right = 0,
                Why = "The gradient of a position–time graph is the velocity. The velocity increases steadily, so the graph gets steeper.",
                Slips = { new Slip { Option = 1, Code = "acceleration-changes", Help = "Look at the velocity–time graph. If the acceleration changed, would that line be straight?" }, new Slip { Option = 2, Code = "graph-as-picture", Help = "The graph is not a picture of the path. What does its gradient stand for?" } }
            });
            Questions.Add(gradient = new Question
            {
                Concept = "g from the gradient", Marks = 4, Unit = "m·s⁻²", Within = 0.05, Answer = () => Gradient,
                Slips =
                {
                    new Slip { Code = "gradient-upside-down", Value = () => 1 / Gradient, Help = "Gradient is change in velocity divided by change in time." },
                    new Slip { Code = "half-g", Value = () => Gradient / 2, Help = "Did you use the position–time graph, or x = ½gt²? Use the velocity–time graph." }
                },
                Working = () =>
                {
                    var p = Table.Rows.Where(r => r[0].Number == Best).OrderBy(r => r[1].Number).Select(r => (r[1].Number, Speed(r))).ToList();
                    if (p.Count < 2) return new[] { "gradient = Δv ÷ Δt", $"= {Num(Gradient)} m·s⁻²" };
                    var (m, c) = Quest.Lab.Graph.BestFit(p); double t1 = p[0].Item1, t2 = p[p.Count - 1].Item1;
                    return new[] { "g = gradient = Δv ÷ Δt, from two points on the line of best fit", $"= ({Num(m * t2 + c)} − {Num(m * t1 + c)}) ÷ ({Num(t2)} − {Num(t1)})", $"= {Num(m)} m·s⁻²" };
                }
            });
            Questions.Add(percent = new Question
            {
                Concept = "Percentage error", Marks = 2, Unit = "%", Within = 0.03, Answer = () => (G - other) / G * 100,
                Slips = { new Slip { Code = "percent-of", Value = () => other / G * 100, Help = "That is their value as a percentage of 9,8. Use the difference between the two values." }, new Slip { Code = "forgot-percent", Value = () => (G - other) / G, Help = "Multiply by 100 to make it a percentage." } },
                Working = () => new[] { $"|{Num(other)} − 9,8| ÷ 9,8 × 100", $"= {Num((G - other) / G * 100, 1)}%" }
            });
            Questions.Add(new Question
            {
                Concept = "Mass and free fall", Marks = 2, Ask = "Without friction or air resistance, how would the acceleration of the 1,0 kg mass compare with that of the 0,2 kg mass?",
                Options = new[] { "5 times as large, because its weight is 5 times as large", "The same, because weight and mass are both 5 times as large", "Smaller, because a larger mass is harder to move" }, Right = 1,
                Why = "a = F<sub>net</sub> ÷ m = mg ÷ m = g. The mass cancels. In the experiment the tape holds the light mass back more, so use a heavy one.",
                Slips = { new Slip { Option = 0, Code = "heavy-falls-faster", Help = "Its weight is 5 times as large, but so is the mass that must be accelerated." }, new Slip { Option = 2, Code = "heavy-falls-slower", Help = "It is harder to accelerate, but it is also pulled harder." } }
            });
        }
    }
}
