using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A mountain road is the graph of a function, and the cable of a gondola between A and B on the road has the average gradient of
    /// that function. The three roads open upwards, so the cable is above the road. 1 unit is 100 m on both axes.
    /// </summary>
    public class AverageGradientRoad : FunctionsActivity
    {
        // The change in height is red, the change in x is blue and the average gradient is green, in the scene and in the formula.
        const string Cable = "7C3AED", Rise = "DC2626", Run = "1D4ED8", Mark = "0F172A"; const int Tasks = 6;
        static readonly double[] Gaps = { 1.5, 1, 0.5, 0.1, 0.01 };

        class Road
        {
            public Func<double, double> F; public string Text = ""; public double X0, Y1 = 8.6, From = double.NegativeInfinity; public bool Tunnel;
            /// <summary>The part of the road where a station can be.</summary>
            public double Low, High;
            public double X1 => X0 + 1.3 * (Y1 + 1);
            public double Mean(double a, double b) => (F(b) - F(a)) / (b - a);
        }

        Road valley, slope, climb, now; int task; static readonly string[] Names = { "Level cable", "Going down", "The same gradient", "Find B", "Cable 1 unit wide", "B close to A" }; double xa, xb, goal2, goal4, fixed4, goal5; readonly double[] tookA = new double[Tasks], tookB = new double[Tasks]; bool rising; double middle, start6;
        bool secret, longLine, playing, letters; string said; double trip = -1;
        Plane plane; Shape front, top; Curve road; Outline cable, whole, run, rise; Spot spotA, spotB; Name nameRun, nameRise; Prop gondola, taxi; Handle gripA, gripB; LabSlider a, b, gap, guess;

        public override string Id => "average-gradient-road";
        public override string Title => "A cable over the mountain road";
        public override string Aim => "Compare a curved road with a straight cable between two of its points. The gradient of the cable is the average gradient of the road: `(f(b) - f(a))/(b - a)`.";
        public override string[] Method => new[]
        {
            "The road is the graph of `f`. The cable goes straight from station A, at `x = a`, to station B, at `x = b`. One unit is 100 m. Drag the stations along the road.",
            "Watch the red change in height `f(b) - f(a)`, the blue change `b - a` and the average gradient. Let the taxi and the gondola travel together, and compare them.",
            "Tasks 1 to 3: find cables that are level, that go down, and that have the same average gradient as another cable.",
            "Task 4: calculate where station B must be. Task 5: find the place where the road is steep enough.",
            "Task 6: bring B closer and closer to A. To which number does the average gradient come close?",
            "Record every task. Then answer the questions."
        };
        public override string Model => "Real mountain roads are much less steep than these, and they turn to the left and to the right. The heavy cable of a real gondola also hangs down a little between its stations. Here it is a straight line.";
        public override string[] DataSheet => new[] { "Average gradient of `f` between `x = a` and `x = b`: `m = (f(b) - f(a))/(b - a)`", "It is the gradient of the straight line through the two points." };

        protected override void Build()
        {
            Scene.Room = "FunctionsPass"; top = Scene.Shape("59636E"); front = Scene.Shape("CDB48C", 1, true);
            plane = new Plane(Scene, -6, 6, -1, 8.6) { StepX = 1, StepY = 1, BoardAlpha = 0.42, NameX = "`x` (100 m)", NameY = "`y` (100 m)" };
            road = plane.Curve("334155", v => now.F(v)); road.Pixels = 5; whole = plane.Line(Cable); whole.Pixels = 2; whole.Dashed = true; run = plane.Line(Run); rise = plane.Line(Rise); run.Pixels = rise.Pixels = 3.5; run.Dashed = rise.Dashed = true;
            cable = plane.Line(Cable); cable.Pixels = 4.5; spotA = plane.Spot(Mark, 0, 0, "A", 150); spotB = plane.Spot(Mark, 0, 0, "B", 30); nameRun = plane.Name("", 0, 0, -90, Run); nameRise = plane.Name("", 0, 0, 0, Rise);
            gondola = Scene.Add("FunctionsGondola"); gondola.Scale = 0.8; taxi = Scene.Add("FinanceTaxi"); taxi.Scale = 0.24; taxi["Paint"].Colour = "FACC15"; for (int i = 1; i <= 3; i++) taxi["Rust" + i].Visible = false;

            a = Slider("a", "Station A: `x = a`", -6, 6, 0.5, 0, "", () => Move(a.Value, true)); b = Slider("b", "Station B: `x = b`", -6, 12, 0.5, 1, "", () => Move(b.Value, false)); a.Visible = () => FreeA; b.Visible = () => FreeB && task != 5;
            gap = Slider("gap", "From A to B: `b - a`", 0, Gaps.Length - 1, 1, 0, "", () => Close()); gap.Format = _ => Quest.Text.Num(Gaps[(int)gap.Value]); gap.Visible = () => FreeB && task == 5;
            guess = Slider("guess", "It comes close to", -3, 3, 0.5, 0); guess.Visible = () => FreeB && task == 5;
            Button("play", "", () => { playing = !playing; trip = playing ? 0 : -1; }).Text = () => playing ? "Stop" : "Let them travel"; Controls[Controls.Count - 1].Visible = () => xb - xa > 0.9 && !now.Tunnel;
            Button("next", "Next task", () => { task = Open; Resume(); }, true).Visible = () => !Looking && Done(task) && Open >= 0;
            BackButton("Back to my tasks");
            gripA = plane.Grip("gripA", "station A", 0, 0, (x, y) => Move(x, true), 0.5, Cable); gripB = plane.Grip("gripB", "station B", 0, 0, (x, y) => { if (task == 5) gap.Set(Enumerable.Range(0, Gaps.Length).OrderBy(i => Math.Abs(Gaps[i] - (x - xa))).First()); else Move(x, false); }, 0, Cable);

            Formula = Strip; Read("A", () => Station(xa)); Read("B", () => Station(xb)); Read("Average gradient", () => Hidden ? "?" : Quest.Text.Num(now.Mean(xa, xb), 3));
            Table.Columns = new[] { new Column("Task"), new Column("From A to B"), new Column("Average gradient"), new Column("What you see") }; Table.Needed = Table.MaxRows = Tasks;
            Deal(); now = valley; Ask(); Resume();
        }

        // ---- the three roads
        void Deal()
        {
            int p = One(-2, -1, 1, 2), q = One(1, 2); middle = p;
            valley = new Road { F = x => (x - p) * (x - p) / 2 + q, Text = Poly("x", new Fraction(1, 2), -p, new Fraction(p * p, 2) + q), X0 = p - 6.24, Low = p - 3.5, High = p + 3.5 };
            goal2 = One(-0.5, -1, -1.5); start6 = p + One(-2, -1, 1, 2);
            var (k, first, last) = One((4, 1, 2), (4, 1, 4), (4, 1, 8), (4, 2, 4), (6, 1, 2), (6, 1, 3), (6, 1, 6), (6, 2, 3), (6, 2, 6), (8, 2, 4), (8, 2, 8)); int up = k == 6 ? 1 : One(1, 2);
            slope = new Road { F = x => (double)k / x + up, Text = Hyperbola(k, 0, up), X0 = -1.2, Y1 = 9.4, From = 0.02, Low = first, High = 10 }; fixed4 = first; goal4 = -(double)k / (first * last);
            rising = Side() > 0; int h = One(-1, 0, 1, 2), low = One(0, 1), way = rising ? 1 : -1; goal5 = way * (low == 0 ? One(2, 4) : 2);
            climb = new Road { F = x => Math.Pow(2, way * (x - h)) + low, Text = Exponential(1, rising ? 2 : new Fraction(1, 2), h, low), X0 = h - (rising ? 7.4 : 6.1), Y1 = 9.4, Low = rising ? h - 3 : h - (low == 0 ? 3 : 2), High = rising ? h + (low == 0 ? 3 : 2) : h + 3 };
        }
        Road RoadOf(int t) => t == 3 ? slope : t == 4 ? climb : valley;

        // ---- the stations
        /// <summary>A task is done as long as its row is in the table. The learner can delete a row and do that task again.</summary>
        bool Done(int t) => Table.Rows.Any(row => row[0].Text == Names[t]);
        int Open { get { for (int t = 0; t < Tasks; t++) if (!Done(t)) return t; return -1; } }
        bool Working => !Looking && !Done(task);
        bool FreeA => Working && task != 3 && task != 5;
        bool FreeB => Working;
        /// <summary>In task 4 the learner calculates the average gradient, so the scene does not say it.</summary>
        bool Hidden => Looking ? secret : task == 3 && !Done(3);
        void Move(double x, bool first)
        {
            if (!Working || task == 5 || first && task == 3) { Follow(); return; }
            x = Math.Round(x * 2, MidpointRounding.AwayFromZero) / 2; double low = now.Low, high = now.High;
            if (task == 4) { x = Math.Round(first ? x : x - 1, MidpointRounding.AwayFromZero); xa = Math.Min(high - 1, Math.Max(low, x)); xb = xa + 1; }       // the whole cable moves
            else if (first) xa = Math.Min(xb - 0.5, Math.Max(low, x)); else xb = Math.Max(xa + 0.5, Math.Min(high, x));
            playing = false; trip = -1; Follow();
        }
        void Close() { if (Working && task == 5) xb = xa + Gaps[(int)gap.Value]; }
        void Follow() { a.Value = xa; b.Value = xb; }
        void Stand(double first, double last) { xa = first; xb = last; Follow(); }

        protected override void Clear() { secret = longLine = playing = letters = false; said = null; trip = -1; }
        protected override void Resume()
        {
            Clear(); now = RoadOf(task); double p = middle; a.Min = b.Min = now.Low; a.Max = b.Max = now.High; longLine = task == 5;
            if (Done(task)) Stand(tookA[task], tookB[task]);
            else if (task == 0) Stand(p - 3, p + 1.5); else if (task == 3) Stand(fixed4, 10); else if (task == 4) Stand(rising ? climb.Low + 1 : climb.High - 2, rising ? climb.Low + 2 : climb.High - 1); else if (task == 5) { Stand(start6, start6 + Gaps[0]); gap.Value = 0; guess.Value = 0; } else Stand(tookA[task - 1], tookB[task - 1]);
            string m2 = $"`{Num(goal2)}`"; Message = Done(task) ? Open < 0 ? "All six tasks are recorded. Answer the questions." : "This task is recorded. Go to the next task." : $"Task {task + 1} of 6. " + new[]
            {
                "Hang a level cable, so that the average gradient is `0`. Drag the stations A and B along the road.",
                $"Now hang a cable that goes down from A to B, with the average gradient {m2}.",
                $"Hang another cable with the same average gradient, {m2}. A and B must both be at new places.",
                $"A new road, and station A stays at `a = {Num(fixed4)}`. Where must B be for the average gradient `{Num(goal4)}`? Calculate the gradient from the heights of A and B.",
                $"On this road the cable is always 1 unit wide, and both stations move together. Where is the average gradient `{Num(goal5)}`? Watch how it changes with each step.",
                "Back on the first road. A stays, and B comes closer to A. To which number does the average gradient come close? Set that number too."
            }[task];
        }

        string Station(double x) => Looking && secret ? $"`({Num(x)} ; ?)`" : $"`{Point(x, now.F(x), 3)}`";
        string Strip()
        {
            if (said != null) return said;
            double fa = now.F(xa), fb = now.F(xb); string In(double v) => v < 0 ? $"(-{Num(-v, 3)})" : Num(v, 3);
            return $"`m = (f(b) - f(a))/(b - a) = (col({InkA} ; {Num(fb, 4)} - {Num(fa, 4)}))/(col({InkP} ; {Num(xb, 3)} - {In(xa)})) = {(Hidden ? "?" : $"col({InkQ} ; {Num(now.Mean(xa, xb), 3)})")}`";
        }

        Road built;
        protected override void Tick(double dt)
        {
            plane.Window(now.X0, now.X1, -1, now.Y1); plane.Fill(74, 78); bool roomy = Scene.ScreenHigh > 450; road.From = now.From; plane.NameX = roomy ? "`x` (100 m)" : "`x`"; plane.NameY = roomy ? "`y` (100 m)" : "`y`";
            if (built != now) { built = now; double from = now.X0 - 14, to = now.X1 + 14; double H(double v) => v <= now.From ? 99 : now.F(v); const double low = -0.4; front.Front(H, from, to, low, now.Y1, 0, 240); top.Top(H, from, to, low, now.Y1, 0, 2.2, 240); }
            double fa = now.F(xa), fb = now.F(xb), m = now.Mean(xa, xb), pixel = plane.Pixel;
            cable.To((xa, fa), (xb, fb)); whole.Visible = longLine; whole.To(Ends(xa, fa, m)); spotA.To(xa, fa); spotB.To(xb, fb); bool apart = (xb - xa) / pixel > 24; spotB.Name.Visible = apart; spotA.Name.Side = m > 1.2 ? 180 : 150; spotB.Name.Side = m < -1.2 ? 0 : 30; if (now.Tunnel) { spotA.Name.Side = 130; spotB.Name.Side = 50; }
            // the change in x is under the lower station's side of the cable, and the change in height stands at B
            run.Visible = rise.Visible = (xb - xa) / pixel > 12; run.To((xa, fa), (xb, fa)); rise.To((xb, fa), (xb, fb)); if (Math.Abs(fb - fa) < 1e-9) rise.Visible = false;
            nameRun.Visible = run.Visible && (xb - xa) / pixel > (roomy ? 60 : 44); nameRise.Visible = rise.Visible && Math.Abs(fb - fa) / pixel > 26; nameRun.To((xa + xb) / 2, fa); nameRun.Side = fb < fa + 1e-9 ? 90 : -90; nameRise.To(xb, (fa + fb) / 2); nameRise.Side = 0;
            nameRun.Text = Hidden && Looking ? letters ? "`t - s`" : "`b - a`" : $"`{Num(xb - xa, 3)}`"; nameRise.Text = Hidden && Looking ? letters ? "`f(t) - f(s)`" : "`f(b) - f(a)`" : $"`{Num(fb - fa, 3)}`";
            gripA.Visible = FreeA; gripB.Visible = FreeB; plane.Put(gripA, xa, fa); plane.Put(gripB, xb, fb);

            if (playing) { trip += dt / 4; if (trip >= 1) { playing = false; trip = 1; if (!Looking) Message = Arrived(); } }
            double car = trip < 0 ? 0.5 : trip, x = xa + (xb - xa) * car, y = fa + (fb - fa) * car; bool wide = xb - xa > 0.9;
            taxi.Visible = wide && !now.Tunnel; gondola.Visible = taxi.Visible; double d = 1e-4, steep = Math.Atan((now.F(x + d) - now.F(x - d)) / 2 / d) * 180 / Math.PI;
            taxi.Turn = new V3(0, 0, steep); taxi.At = Before(x, now.F(x), 0.25); gondola.At = Before(x, y, 0.6); gondola["Wheels"].Turn = new V3(0, 0, Math.Atan(m) * 180 / Math.PI);
        }
        /// <summary>A place in front of the plane, a little nearer to the middle of the picture, so that the thing there covers its own point of the graph.</summary>
        V3 Before(double x, double y, double z) { double near = 1 - z / Math.Max(4, Scene.Distance); var c = Scene.Target; return new V3(c.X + (x - c.X) * near, c.Y + (y - c.Y) * near, -z); }
        string Arrived()
        {
            double fa = now.F(xa), fb = now.F(xb); bool turns = now == valley && xa < middle && xb > middle; string height = Math.Abs(fb - fa) < 1e-9 ? "and end at the height where they began" : $"and go {(fb > fa ? "up" : "down")} {Quest.Text.Num(Math.Abs(fb - fa), 3)} units";
            return $"Both go {Quest.Text.Num(xb - xa)} units to the right, {height}. The cable has the same gradient all the way. " + (turns ? "The road goes down first, and then up." : "The road is steeper than the cable in one part, and less steep in another part.");
        }
        /// <summary>Where a line through a point leaves the window.</summary>
        (double, double)[] Ends(double x, double y, double m)
        {
            double from = plane.X0, to = plane.X1; if (Math.Abs(m) > 1e-9) { double u = x + (plane.Y0 - y) / m, v = x + (plane.Y1 - y) / m; from = Math.Max(from, Math.Min(u, v)); to = Math.Min(to, Math.Max(u, v)); }
            return new[] { (from, y + m * (from - x)), (to, y + m * (to - x)) };
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your tasks first."; return null; }
            if (Done(task)) { Message = "This task is recorded already."; return null; }
            playing = false; trip = -1; double m = now.Mean(xa, xb); string M = $"`{Num(m, 3)}`", see = "", next = Enumerable.Range(0, Tasks).All(t => t == task || Done(t)) ? " All six tasks are recorded. Now answer the questions." : " Go to the next task.";
            bool Off(double goal) => Math.Abs(m - goal) > 1e-9;
            if (task < 3 && xb - xa < 1) { Message = "This cable is too short for a gondola. Keep A and B at least 1 unit apart."; return null; }
            if (task == 0)
            {
                if (Off(0)) { Message = $"This cable is not level: {(m > 0 ? "B is higher than A" : "B is lower than A")}. The average gradient is {M}."; return null; }
                see = "`f(a) = f(b)`, but the road between A and B is not level"; Message = "Recorded. The two heights are the same, so `f(b) - f(a) = 0`. The road still goes down and up." + next;
            }
            else if (task == 1)
            {
                if (Off(goal2)) { Message = $"The average gradient is {M}, not `{Num(goal2)}`. " + (m >= 0 ? "For a negative gradient B must be lower than A." : m < goal2 ? "This cable goes down too steeply." : "This cable must go down more steeply."); return null; }
                see = "`f(b) < f(a)`, so the average gradient is negative"; Message = "Recorded. B is lower than A, so the average gradient is negative." + next;
            }
            else if (task == 2)
            {
                if (Math.Abs(xa - tookA[1]) < 1e-9 || Math.Abs(xb - tookB[1]) < 1e-9) { Message = "Move both stations away from their old places. Then find the same average gradient again."; return null; }
                if (Off(goal2)) { Message = $"The average gradient is {M}, not `{Num(goal2)}`. Move one station, half a unit at a time, and watch it."; return null; }
                string mid = Num((xa + xb) / 2); see = $"The two cables are parallel. `x = {mid}` is in the middle of both"; Message = $"Recorded. Two different cables can have the same average gradient: they are parallel. On a parabola they also have the same middle, here `x = {mid}`." + next;
            }
            else if (task == 3)
            {
                if (Off(goal4)) { Message = $"With B at `x = {Num(xb)}` the average gradient is {M}, not `{Num(goal4)}`. " + (m > goal4 ? "The cable must be steeper. This road is steepest on the left." : "The cable must be less steep. This road becomes less steep to the right."); return null; }
                see = "The road becomes less steep, so B further away gives a gradient nearer to 0"; Message = $"Recorded. `({Num(now.F(xb), 3)} - {Num(now.F(xa), 3)})/({Num(xb)} - {Num(xa)}) = {Num(m)}`." + next;
            }
            else if (task == 4)
            {
                if (Off(goal5)) { Message = $"Here the average gradient is {M}. Move the cable 1 unit to the {(rising ? "right" : "left")}, and compare."; return null; }
                see = $"One unit further to the {(rising ? "right" : "left")} makes the cable 2 times as steep"; Message = $"Recorded. Each step to the {(rising ? "right" : "left")} makes the average gradient 2 times as large, because the base is {(rising ? "2" : "`1/2`")}." + next;
            }
            else
            {
                if (Gaps[(int)gap.Value] > 0.11) { Message = "B is still far from A. Make `b - a` as small as you can."; return null; }
                double at = xa - middle; if (Math.Abs(guess.Value - at) > 1e-9) { Message = $"The average gradient is now {M}. Make `b - a` smaller, and larger again, and watch it. Which number does it come close to?"; return null; }
                see = $"The average gradient comes close to `{Num(at)}`, the gradient of the road at A"; Message = $"Recorded. `{Num(at)}` is the gradient at the point A. In Differential calculus the skate ramp shows more about this idea." + next;
            }
            tookA[task] = xa; tookB[task] = xb; return new Cell[] { Names[task], $"`x = {Num(xa)}` to `x = {Num(xb)}`", M, see };
        }

        // ---- the questions
        Action Pose(Road r, double first, double last, bool answer, string say, string strip, bool line = false, bool st = false) => Look(say, () => { now = r; letters = st; secret = !answer; longLine = line; said = strip; Stand(first, last); });

        /// <summary>The usual mistakes, without those that give the right answer by chance.</summary>
        static List<Slip> Mistakes(Fraction right, params (string code, Fraction value, string help)[] all)
        {
            var seen = new List<Fraction> { right }; var some = new List<Slip>();
            foreach (var s in all) if (!seen.Contains(s.value)) { seen.Add(s.value); some.Add(new Slip { Code = s.code, Typed = () => s.value.ToString(), Help = s.help }); }
            return some;
        }
        static List<Slip> Usual(Fraction fa, Fraction fb, Fraction from, Fraction to, params (string, Fraction, string)[] more)
        {
            var all = new List<(string, Fraction, string)>(more) { ("no-division", fb - fa, "That is only the change in height. Divide it by the change in `x`.") }; if (fb != fa) all.Add(("upside-down", (to - from) / (fb - fa), "The change in `y` stands above the line, and the change in `x` under it.")); all.Add(("wrong-order", (fa - fb) / (to - from), "Use the same order above and under the line: B minus A, and B minus A."));
            if (from.Top < 0 && (to + from).Top != 0) all.Add(("lost-minus", (fb - fa) / (to + from), $"Under the line you subtract a negative number: `{to} - ({from})`.")); return Mistakes((fb - fa) / (to - from), all.ToArray());
        }
        static string Quotient(Fraction fa, Fraction fb, Fraction from, Fraction to) => $"({fb} - {Sub(fa)})/({to} - {Sub(from)})";
        static string Asked(string f, Fraction from, Fraction to) => $"Calculate the average gradient of `f(x) = {f}` between `x = {from}` and `x = {to}`.";
        const string General = "`m = (f(b) - f(a))/(b - a)`";

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "An average gradient of 0", Marks = 1, Level = 1, Ask = "The average gradient of a function `f` between `x = a` and `x = b` is 0. Which statement must be true?",
                Options = new[] { "`f(a) = f(b)`", "The graph of `f` is a horizontal line between `x = a` and `x = b`.", "`f(a) = 0` and `f(b) = 0`", "The graph of `f` does not have a turning point between `x = a` and `x = b`." }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "flat-graph", Help = "The graph can go down and up again between the two points. Only the straight line between them is horizontal." }, new Slip { Option = 2, Code = "zero-heights", Help = "The two heights must be equal, but they do not have to be 0." }, new Slip { Option = 3, Code = "no-turning-point", Help = "Think of the level cable over the valley. There the road had a turning point." } },
                Why = "The average gradient is 0 when `f(b) - f(a) = 0`. That says something about the two heights, and nothing about the road between them.",
                Show = Pose(valley, middle - 3, middle + 1.5, false, "This cable is not level. What must change, so that its gradient becomes 0?", General), Prove = Pose(valley, middle - 2, middle + 2, true, "The cable is level, because A and B have the same height. The road between them is not level.", null)
            });

            // over the pass: a parabola that opens downwards. The straight line from A to B is a tunnel.
            int p = One(-2, -1, 1, 2), q = One(7, 8); var (d0, d1) = One((0, 2), (-2, 0), (-1, 2), (-2, 1)); int from = p + d0, to = p + d1; Fraction F2(Fraction x) => -(x * x) + 2 * p * x + (q - p * p); string t2 = Poly("x", -1, 2 * p, q - p * p); Fraction fa = F2(from), fb = F2(to), m2 = (fb - fa) / (to - from);
            var pass = new Road { F = x => q - (x - p) * (x - p), Text = t2, X0 = p - 6.5, Y1 = 9, Tunnel = true }; int f0 = from, t0 = to;
            Questions.Add(new Question
            {
                Concept = "Average gradient of a parabola", Marks = 3, Level = 2, Ask = Asked(t2, from, to), Reply = Reply.Exact(m2),
                Slips = Usual(fa, fb, from, to, ("square-of-minus", ((to < 0 ? fb + 2 * to * to : fb) - (from < 0 ? fa + 2 * from * from : fa)) / (to - from), "Square `x` first. The minus in front of `x^2` comes after that.")),
                Working = () => new[] { $"`f({f0}) = {fa}` and `f({t0}) = {fb}`", $"`m = (f({t0}) - f({f0}))/({t0} - {Sub(f0)}) = {Quotient(fa, fb, f0, t0)}`", $"`m = {m2}`" },
                Show = Pose(pass, from, to, false, "This road goes over a mountain. The purple line is a straight tunnel from A to B. Its gradient is the average gradient.", General), Prove = Pose(pass, from, to, true, "Compare the two changes in the picture with your working.", null)
            });

            // a hyperbola with a vertical asymptote that is not the y-axis
            int s = One(-2, -1, 1, 2), up = One(1, 2); var (k, u, v) = One((6, 1, 3), (6, 2, 6), (6, 3, 6), (12, 2, 4), (12, 3, 6), (12, 4, 6), (8, 2, 8), (8, 4, 8), (4, 1, 4), (4, 2, 4)); if (k / u + up > 8) up = 1; int g0 = s + u, g1 = s + v; Fraction ga = new Fraction(k, u) + up, gb = new Fraction(k, v) + up, m3 = (gb - ga) / (v - u); string t3 = Hyperbola(k, s, up);
            var far = new Road { F = x => (double)k / (x - s) + up, Text = t3, X0 = s - 1.6, Y1 = 9.4, From = s + 0.02 };
            Questions.Add(new Question
            {
                Concept = "Average gradient of a hyperbola", Marks = 2, Level = 2, Ask = Asked(t3, g0, g1), Reply = Reply.Exact(m3, rounded: 2), Slips = Usual(ga, gb, g0, g1),
                Working = () => new[] { $"`f({g0}) = {ga}` and `f({g1}) = {gb}`, so `m = {Quotient(ga, gb, g0, g1)}`", $"`m = {m3}`" },
                Show = Pose(far, g0, g1, false, "The cable goes down from A to B. So which sign must your answer have?", General), Prove = Pose(far, g0, g1, true, "Compare the two changes in the picture with your working.", null)
            });

            var (n, lo, hi) = One((2, -1, 1), (2, -1, 2), (2, 0, 3), (2, -2, 1), (3, -1, 1)); int over = n == 3 ? 1 : One(0, 1), sign = Side(); if (n == 3) sign = 1; Fraction Power(int e) { Fraction r = 1; for (int i = 0; i < Math.Abs(e); i++) r = e > 0 ? r * n : r / n; return r + over; }
            if (sign < 0) (lo, hi) = (-hi, -lo); Fraction ha = Power(sign * lo), hb = Power(sign * hi), m4 = (hb - ha) / (hi - lo); string t4 = Exponential(1, sign > 0 ? n : new Fraction(1, n), 0, over); int e0 = lo, e1 = hi;
            var hill = new Road { F = x => Math.Pow(n, sign * x) + over, Text = t4, X0 = sign > 0 ? -7 : -6.2, Y1 = 9.2 };
            var power = sign > 0 && lo < 0 ? new[] { ("negative-power", (hb - (n * lo + over)) / (hi - lo), $"A negative exponent does not make the number negative: `{n}^({lo}) = {Power(lo) - over}`.") } : new (string, Fraction, string)[0];
            Questions.Add(new Question
            {
                Concept = "Average gradient of an exponential graph", Marks = 2, Level = 2, Ask = Asked(t4, e0, e1), Reply = Reply.Exact(m4, rounded: 2), Slips = Usual(ha, hb, e0, e1, power),
                Working = () => new[] { $"`f({e0}) = {ha}` and `f({e1}) = {hb}`, so `m = {Quotient(ha, hb, e0, e1)}`", $"`m = {m4}`" },
                Show = Pose(hill, e0, e1, false, $"Find the heights of A and B first. Remember that {(lo * hi == 0 ? "`b^0 = 1`" : "`b^(-n) = 1/(b^n)`")}.", General), Prove = Pose(hill, e0, e1, true, "Compare the two changes in the picture with your working.", null)
            });

            // an unknown end. The two solutions of the quadratic equation are the given end and the answer.
            int c, w, z, r5; do { c = One(-2, -1, 1, 2); w = One(-2, -1, 0, 1); z = One(1, 2, 3); r5 = One(0, 1); } while (z - w < 2 || z + w == 0 || c + z == 0); int B = -2 * c, C = c * c + r5, S = c + w, K = c + z, M5 = w + z, fS = w * w + r5; string t5 = Poly("x", 1, B, C);
            var find = new Road { F = x => (x - c) * (x - c) + r5, Text = t5, X0 = c - 7.4, Y1 = 10.4 };
            Questions.Add(new Question
            {
                Concept = "Find an end of the interval", Marks = 4, Level = 3, Ask = $"The average gradient of `f(x) = {t5}` between `x = {S}` and `x = k` is `{M5}`, with `k > {S}`. Calculate the value of `k`.", Reply = Reply.Exact(K),
                Slips = Mistakes(K, ("the-given-end", S, $"`k = {S}` is a solution of the equation, but then A and B are the same point. The question says `k > {S}`."), ("height-not-gradient", K * K + B * K + C, "That is `f(k)`. The question asks for the `x`-value of B.")),
                Working = () => new[] { $"`(f(k) - f({S}))/(k - {Sub(S)}) = {M5}`, with `f({S}) = {fS}`", $"`{Poly("k", 1, B, C)}{Plus(-fS)} = {(M5 == 1 ? Shift("k", S) : (M5 == -1 ? "-" : M5.ToString()) + $"({Shift("k", S)})")}`", $"`{Poly("k", 1, B - M5, C - fS + M5 * S)} = 0`, so `{Factor("k", S)}{Factor("k", K)} = 0`", $"`k != {S}`, so `k = {K}`" },
                Show = Pose(find, S, S + 1, false, "A stays where it is. With B here the average gradient is not right yet. Write the gradient from A to B with `k`, and make it equal to the given number.", $"`(f(k) - f({S}))/(k - {Sub(S)}) = {M5}`"), Prove = Pose(find, S, K, true, "With B here, the average gradient is right.", null)
            });

            // every interval of one parabola at the same time, and then the two ends together
            int j, i6, at; do { j = One(-2, -1, 1, 2); i6 = One(1, 2); at = j + One(-2, -1, 1, 2); } while (at == 0); int B6 = -2 * j, C6 = j * j + i6, m7 = 2 * at + B6; string t6 = Poly("x", 1, B6, C6), sum = Sum((1, "s"), (1, "t"), (B6, ""));
            var both = new Road { F = x => (x - j) * (x - j) + i6, Text = t6, X0 = j - 6.5, Y1 = 9 }; double other = j + (at < j ? 1 : -1) * (Math.Abs(at - j) == 2 ? 1 : 2), left = Math.Min(at, other), right = Math.Max(at, other);
            var all = new Question
            {
                Concept = "Average gradient with letters", Marks = 3, Level = 3, Ask = $"Given `f(x) = {t6}`. Determine the average gradient of `f` between `x = s` and `x = t`, with `s != t`, in terms of `s` and `t`. Give the simplest form.", Reply = Reply.Expression(sum, Form.NoBrackets),
                Slips = { new Slip { Code = "lost-x-term", Typed = () => "s + t", Help = $"Subtract the terms with `x` too: `{Sum((B6, "t"))} - ({Sum((B6, "s"))})`. Then divide every term." }, new Slip { Code = "kept-constant", Typed = () => Sum((1, "s"), (1, "t"), (B6 + C6, "")), Help = $"The number {C6} is in `f(t)` and in `f(s)`. What happens to it when you subtract?" } },
                Working = () => new[] { $"`m = (f(t) - f(s))/(t - s) = (t^2 - s^2 {(B6 < 0 ? "-" : "+")} {Math.Abs(B6)}(t - s))/(t - s)`", $"`m = ((t - s)(t + s {(B6 < 0 ? "-" : "+")} {Math.Abs(B6)}))/(t - s)`", $"`m = {sum}`" },
                Show = Pose(both, left, right, false, "Now A is at `x = s` and B is at `x = t`. Use letters in place of numbers. Remember that `t^2 - s^2 = (t - s)(t + s)`.", "`m = (f(t) - f(s))/(t - s)`", st: true), Prove = Pose(both, left, right, true, $"Put `s = {Num(left)}` and `t = {Num(right)}` in your answer. It gives the average gradient of this cable.", $"`m = {sum}`")
            };
            Questions.Add(all);
            Questions.Add(new Question
            {
                Concept = "The two ends come together", Marks = 1, Level = 3, Ask = $"Use your last answer. A stays at `s = {at}`, and B comes closer and closer to A. To which number does the average gradient of `f(x) = {t6}` come close?", Reply = Reply.Exact(m7), Follow = () => Together(all, at),
                Slips = Mistakes(m7, ("always-zero", 0, "The change in height and the change in `x` both come close to 0, but their quotient does not have to."), ("height-at-a", at * at + B6 * at + C6, "That is the height of A. The question asks for the gradient of the cable."), ("only-s", at + B6, $"`t` also comes close to `{at}`. Put it in your formula too.")),
                Working = () => new[] { $"`t` comes close to `{at}`, so `{sum}` comes close to `{at} + {Sub(at)} {(B6 < 0 ? "-" : "+")} {Math.Abs(B6)} = {m7}`" },
                Show = Pose(both, at, at + 1.5, false, "B moves along the road towards A. The dashed line turns. Where does it stop?", "`m = (f(t) - f(s))/(t - s)`", true, true), Prove = Pose(both, at, at + 0.01, true, $"B is almost at A, and the dashed line touches the road there. This number is the gradient of `f` at `x = {at}`.", null, true)
            });
        }
        /// <summary>The number that follows from the learner's own formula with s and t.</summary>
        static Reply Together(Question q, int at)
        {
            if (!q.Closed || q.Got > 0) return null;
            try { double v = Expr.Read(q.Typed.Substring(q.Typed.IndexOf('=') + 1)).At(_ => at); return Expr.Real(v) ? Reply.Exact(Num(v, 6), rounded: 2) : null; } catch (MathError) { return null; }
        }
    }
}
