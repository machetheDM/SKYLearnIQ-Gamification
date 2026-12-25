using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// The learner plans four things on the map of a small town: a taxi rank halfway, a straight water pipe, a parallel street
    /// and a perpendicular street. The map lies on the ground, and 1 unit is 100 m.
    /// </summary>
    public class TownMap : MathsActivity
    {
        const string Red = "DC2626", Blue = "1D4ED8", Tar = "334155", Green = "047857", InkRed = "F87171", InkBlue = "7DB4FF", InkGreen = "4ADE9C";
        /// <summary>A building on the map, and the point that belongs to it.</summary>
        class Site { public Prop Prop; public Spot Spot; }
        class Place { public Fraction X, Y; public Place(Fraction x, Fraction y) { X = x; Y = y; } public string Text => Point(X, Y); }

        Plane plane; LabSlider gx, gy; Handle grip; Site school, clinic, market, tank, tap, rank; Site[] sites; Outline road, street, one, two, rail, corner; readonly List<Prop> homes = new List<Prop>(); Name roadName;
        int job; bool atJobs = true; readonly HashSet<int> kept = new HashSet<int>(); Site held; double? lockX; Func<string> formula = () => "";
        Place s1, c1, p2, s2, m3, c4, a, b; Fraction k2, mRoad;                        // the values of the four jobs
        Question path;

        public override string Id => "town-map";
        public override string Title => "Plan the town";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Put a taxi rank, a water pipe and two new streets in exactly the right places on the map of a small town. Use distance, midpoint and gradient.";
        public override string[] Method => new[]
        {
            "There are four jobs. Read the job, and drag the red grip on the map. The sliders do the same.",
            "Watch the numbers under the map. They tell you when the place is right.",
            "Work out the place on paper before you drag. Then check it on the map.",
            "Record each job. After four jobs the questions open."
        };
        public override string Model => "The map is flat and 1 unit is 100 m. The buildings are drawn much larger than they are. In a real town a planner must also go around houses and hills.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Scene.Room = "AnalyticalTown";
            foreach (var (x, y) in new[] { (-7, 4.6), (-5, 2.6), (-3, 4.4), (3, 4.7), (5.2, 2.7), (7, 4.4), (-7, 2.2), (2.9, 2.3), (-7, -2.4), (-5, -4.2), (-3, -2.6), (3, -2.4), (5, -4.1), (7, -2.6), (-2.9, 2.2), (7, 2.1), (-7.1, -4.3), (3, -4.3) }) { var h = Scene.Add("AnalyticalHomes", x, 0, y); h.Turn = new V3(0, homes.Count * 90 % 360, 0); homes.Add(h); }
            plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            road = plane.Line(Tar); road.Pixels = 9; street = plane.Line(Red); street.Pixels = 6; rail = plane.Line("64748B"); rail.Dashed = true; rail.Pixels = 2.5;
            one = plane.Line(Blue); two = plane.Line(Red); one.Pixels = two.Pixels = 4; corner = plane.Line("B45309"); corner.Pixels = 2.5; roadName = plane.Name("Main Road", 0, 0, 60, Tar); roadName.Pixels = 14;
            Site Make(string model, string colour) => new Site { Prop = Scene.Add(model), Spot = plane.Spot(colour, 0, 0, "A", 270) };
            sites = new[] { school = Make("AnalyticalSchool", Blue), clinic = Make("AnalyticalClinic", Green), market = Make("AnalyticalMarket", "B45309"), tank = Make("AnalyticalTank", "0E7490"), tap = Make("AnalyticalTap", Red), rank = Make("AnalyticalRank", Red) };

            gx = Slider("gx", "Red grip, left or right (`x`)", -7.5, 7.5, 0.5, 0); gy = Slider("gy", "Red grip, down or up (`y`)", -4.5, 5.5, 0.5, 0);
            gx.Visible = () => grip.Visible && lockX == null; gy.Visible = () => grip.Visible;
            Button("next", "Next job", () => { job = Math.Min(3, job + 1); Work(); }, true).Visible = () => atJobs && job < 3 && kept.Contains(job);
            Button("back", "Back to the jobs", Work, true).Visible = () => !atJobs;
            grip = plane.Grip("place", "red grip", 0, 0, (x, y) => { if (lockX == null) gx.Set(x); gy.Set(y); });
            Formula = () => formula();
            Table.Columns = new[] { new Column("Job", "", 0), new Column("Answer"), new Column("Why it is right") }; Table.Needed = 4;
            Choose(); Ask(); Work();
        }

        Place Here => new Place(Fr(lockX ?? gx.Value), Fr(gy.Value));
        int Pick(int low, int high) => Random.Next(low, high + 1);
        static bool In(Fraction x, Fraction y) => Math.Abs(x.Value) <= 7 && y.Value >= -4 && y.Value <= 5;

        void Choose()
        {
            do { s1 = new Place(Pick(-7, -2), Pick(-4, 5)); c1 = new Place(Pick(2, 7), Pick(-4, 5)); } while (Math.Abs((s1.Y - c1.Y).Value) < 2 || Math.Abs((s1.X + c1.X).Value) < 1);
            Fraction g; do { p2 = new Place(Pick(-7, -4), Pick(-4, 5)); s2 = new Place(Pick(-3, 0), Pick(-4, 5)); k2 = Pick(3, 6); g = (s2.Y - p2.Y) / (s2.X - p2.X); }
            while (g.Top == 0 || (g * 2 * (k2 - s2.X)).Low != 1 || !In(k2, s2.Y + g * (k2 - s2.X)) || Math.Abs((s2.Y + g * (k2 - s2.X)).Value) < 1);
            int p, q;
            do
            {
                p = Pick(2, 4); q = Pick(1, 3) * (Random.Next(2) * 2 - 1); a = new Place(Pick(-7, 2), Pick(-4, 5)); b = new Place(a.X + p, a.Y + q); mRoad = new Fraction(q, p);
                m3 = new Place(Pick(-6, 6), Pick(-4, 5)); c4 = new Place(Pick(-6, 6), Pick(-4, 5));
            }
            while (Gcd(p, q) != 1 || !In(b.X, b.Y) || Off(m3) < 2.2 || Off(m3) > 5 || Off(c4) < 2.6 || !In(m3.X + p, m3.Y + q) && !In(m3.X - p, m3.Y - q) || !In(c4.X - q, c4.Y + p) && !In(c4.X + q, c4.Y - p) || !In(Foot(c4).X, Foot(c4).Y));
        }
        double Off(Place t) => Math.Abs(mRoad.Value * (t.X - a.X).Value - (t.Y - a.Y).Value) / Math.Sqrt(1 + mRoad.Value * mRoad.Value);
        /// <summary>The place on Main Road that is nearest to t.</summary>
        Place Foot(Place t) { var c = a.Y - mRoad * a.X; var x = (t.X + mRoad * (t.Y - c)) / (1 + mRoad * mRoad); return new Place(x, mRoad * x + c); }

        // ---- the scene
        void Clear()
        {
            foreach (var s in sites) { s.Prop.Visible = s.Spot.Visible = false; } foreach (var l in new[] { road, street, rail, one, two, corner }) { l.Visible = false; l.Dashed = l == rail; }
            grip.Visible = roadName.Visible = false; held = null; lockX = null; formula = () => ""; Readings.Clear(); live = () => { };
        }
        Action live = () => { };
        void Put(Site s, string name, Place at, bool label = true) { s.Prop.Visible = s.Spot.Visible = true; s.Prop.At = new V3(at.X.Value, 0, at.Y.Value); s.Spot.To(at.X.Value, at.Y.Value); s.Spot.Name.Text = label ? $"`{name}{at.Text}`" : $"`{name}`"; }
        void Hold(Site s, double x, double y, double? only = null) { held = s; lockX = only; grip.Visible = true; gx.Value = x; gy.Value = y; }
        void Join(Outline l, Place p, Place q) { l.To((p.X.Value, p.Y.Value), (q.X.Value, q.Y.Value)); l.Visible = true; }
        void Whole(Outline l, Place at, double dx, double dy) { l.Points = Across(plane, at.X.Value, at.Y.Value, dx, dy); l.Visible = l.Points.Length == 2; }
        void Road(Fraction m, Fraction c, string name)
        {
            Whole(road, new Place(0, c), 1, m.Value); var e = road.Points; roadName.Visible = true; roadName.Text = name;
            var end = Math.Abs(e[1].y) > 3.5 && Math.Abs(e[0].y) < 3.5 ? e[0] : e[1]; double t = end == e[0] ? 0.12 : 0.88; roadName.To(e[0].x + (e[1].x - e[0].x) * t, e[0].y + (e[1].y - e[0].y) * t);
        }
        static string Ink(string c, string t) => $"col({c} ; {t})";
        static string Slope(Place p, Place q) => p.X == q.X ? "?" : ((q.Y - p.Y) / (q.X - p.X)).ToString();

        /// <summary>Is the red grip in the right place for this job?</summary>
        bool Solved()
        {
            var h = Here;
            switch (job)
            {
                case 0: return h.X * 2 == s1.X + c1.X && h.Y * 2 == s1.Y + c1.Y;
                case 1: return (h.Y - s2.Y) * (s2.X - p2.X) == (s2.Y - p2.Y) * (h.X - s2.X);
                case 2: return h.X != m3.X && (h.Y - m3.Y) / (h.X - m3.X) == mRoad;
                default: return !(h.X == c4.X && h.Y == c4.Y) && (h.X - c4.X) + mRoad * (h.Y - c4.Y) == 0;
            }
        }

        void Work()
        {
            Clear(); atJobs = true; bool done = kept.Contains(job);
            if (job == 0)
            {
                Put(school, "S", s1); Put(clinic, "C", c1); Hold(rank, 0, s1.Y.Value + c1.Y.Value > 1 ? -3 : 4); formula = () => $"`{Ink(InkBlue, "SR")} = {Root(Far2(s1.X, s1.Y, Here.X, Here.Y))}`{Apart}`{Ink(InkRed, "RC")} = {Root(Far2(c1.X, c1.Y, Here.X, Here.Y))}`";
                Read("Taxi rank", () => $"`R{Here.Text}`"); live = () => { Put(rank, "R", Here); Join(one, s1, Here); Join(two, Here, c1); };
                Message = "Job 1. The taxi rank R must be exactly halfway on the straight line from the school S to the clinic C.";
            }
            else if (job == 1)
            {
                Put(tank, "P", p2); Put(school, "S", s2); Hold(tap, k2.Value, 0, k2.Value); rail.To((k2.Value, -5), (k2.Value, 6)); rail.Visible = true;
                formula = () => $"`{Ink(InkBlue, "m_PS")} = {Slope(p2, s2)}`{Apart}`{Ink(InkRed, "m_ST")} = {Slope(s2, Here)}`"; Read("Tap", () => $"`T{Here.Text}`");
                live = () => { Put(tap, "T", Here); Join(one, p2, s2); Join(two, s2, Here); };
                Message = $"Job 2. A straight water pipe runs from the pump P past the school S to a tap T. T lies on the dashed line `x = {k2}`. Where must it be?";
            }
            else
            {
                var from = job == 2 ? m3 : c4; Put(job == 2 ? market : clinic, job == 2 ? "M" : "C", from); Road(mRoad, a.Y - mRoad * a.X, "Main Road"); var start = new Place(from.X + (from.X.Value > 0 ? -3 : 3), from.Y); Hold(null, start.X.Value, start.Y.Value);
                formula = () => Here.X == from.X && Here.Y == from.Y ? "`y = ?`" : $"`{Line(from.X, from.Y, Here.X, Here.Y)}`"; Read("Main Road", () => $"`m_1 = {mRoad}`"); Read("New street", () => $"`m_2 = {Slope(from, Here)}`");
                if (job == 3) Read("Product", () => Here.X == from.X ? "?" : $"`m_1 * m_2 = {mRoad * ((Here.Y - from.Y) / (Here.X - from.X))}`");
                live = () => Whole(street, from, (Here.X - from.X).Value, (Here.Y - from.Y).Value);
                Message = job == 2 ? "Job 3. Lay a new street through the market M that is parallel to Main Road. Turn it with the red grip." : "Job 4. Lay a new street from the clinic C that meets Main Road at a right angle. Turn it with the red grip.";
            }
            if (done) Message = job == 3 ? "All four jobs are done. Answer the questions." : "This job is done. Press Next job.";
        }

        bool was;
        protected override void Tick(double dt)
        {
            plane.Fill(66, 58); Lean(Scene); live(); if (grip.Visible) plane.Put(grip, Here.X.Value, Here.Y.Value);
            bool ok = atJobs && Solved();
            if (atJobs)
            {
                two.Colour = ok ? Green : Red; street.Colour = ok ? Green : Red; tap.Prop["Water"].Visible = ok; rank.Prop["Taxi"].Visible = ok; corner.Visible = ok && job == 3;
                if (corner.Visible) { var f = Foot(c4); corner.Points = Corner(f.X.Value, f.Y.Value, (c4.X - f.X).Value, (c4.Y - f.Y).Value, 1, mRoad.Value, 0.5); }
                if (ok && !was && !kept.Contains(job)) Message = new[] { "The two distances are equal and the line is straight. Record it.", "The two gradients are equal, so P, S and T are collinear. Record it.", "The gradients are equal, so the streets are parallel. Record it.", "The product of the gradients is −1, so the angle is 90°. Record it." }[job];
            }
            was = ok;
            foreach (var h in homes) h.Visible = Free(h.At.X, h.At.Z);
        }

        /// <summary>Houses stand only where no point or line needs the place.</summary>
        bool Free(double x, double y) => !sites.Any(s => s.Prop.Visible && Far(x, y, s.Spot.X, s.Spot.Y + 0.2) < 1.55) && !(grip.Visible && Far(x, y, Here.X.Value, Here.Y.Value) < 1.2)
            && !new[] { road, street, rail, one, two }.Any(l => l.Visible && l.Points.Length > 1 && FromSegment(x, y, l.Points[0], l.Points[l.Points.Length - 1]) < 0.95) && !(roadName.Visible && Far(x, y, roadName.X, roadName.Y) < 1.6);

        protected override Cell[] Measure()
        {
            if (!atJobs) { Message = "Press Back to the jobs first."; return null; }
            if (kept.Contains(job)) { Message = "This job is recorded already."; return null; }
            var h = Here; string p = Point(h.X, h.Y);
            if (!Solved())
            {
                bool same = job == 0 && Far2(s1.X, s1.Y, h.X, h.Y) == Far2(c1.X, c1.Y, h.X, h.Y), straight = job == 0 && (h.Y - s1.Y) * (c1.X - s1.X) == (c1.Y - s1.Y) * (h.X - s1.X);
                Message = job == 0 ? (same ? "The two distances are equal, but R is not on the straight line from S to C." : straight ? "R is on the straight line, but it is not halfway yet. Compare SR and RC." : "Not halfway yet. Find the middle of the two x-values, and the middle of the two y-values.")
                    : job == 1 ? "The pipe has a bend at S. When is the gradient of ST the same as the gradient of PS?" : job == 2 ? "The two streets are not parallel yet. Compare their gradients." : "The angle is not 90° yet. What must the product of the two gradients be?";
                return null;
            }
            kept.Add(job); Message = job < 3 ? "Recorded. Press Next job." : "All four jobs are done. Go to the questions.";
            return job == 0 ? new Cell[] { 1, $"`R{p}`", $"`SR = RC = {Root(Far2(s1.X, s1.Y, h.X, h.Y))}`" } : job == 1 ? new Cell[] { 2, $"`T{p}`", $"`m_PS = m_ST = {Slope(p2, s2)}`" }
                : job == 2 ? new Cell[] { 3, $"`{Line(m3.X, m3.Y, h.X, h.Y)}`", $"`m_1 = m_2 = {mRoad}`" } : new Cell[] { 4, $"`{Line(c4.X, c4.Y, h.X, h.Y)}`", $"`{mRoad} * {Sub(-1 / mRoad)} = -1`" };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atJobs = false; set(); Message = say; };

        void Ask()
        {
            Place A, B; do { A = new Place(Pick(-7, 7), Pick(-4, 5)); B = new Place(Pick(-7, 7), Pick(-4, 5)); } while (Math.Abs((A.X - B.X).Value) < 2 || Math.Abs((A.Y - B.Y).Value) < 2 || Surd(Far2(A.X, A.Y, B.X, B.Y).Top) is var r && (r.outside == 1 || r.inside == 1) || A.X.Top >= 0 && B.X.Top >= 0 || A.Y == 0 || B.X == 0);
            var d2 = Far2(A.X, A.Y, B.X, B.Y);
            Questions.Add(new Question
            {
                Concept = "Distance between two points", Marks = 2, Level = 1, Unit = "units", Ask = $"The school stands at `S{A.Text}` and the clinic at `C{B.Text}`. Calculate the length of SC. Leave your answer in simplest surd form.",
                Reply = Reply.Exact(Root(d2), simplest: true),
                Working = () => new[] { $"`SC = sqrt(({B.X} - {Sub(A.X)})^2 + ({B.Y} - {Sub(A.Y)})^2)`", $"`= sqrt({Sq(B.X - A.X)} + {Sq(B.Y - A.Y)}) = sqrt({d2}) = {Root(d2)}`" },
                Show = Look("How far is it to the right or left, and how far up or down? Think of a right-angled triangle.", () => { Put(school, "S", A); Put(clinic, "C", B); Join(one, A, B); }),
                Prove = Look("The two short sides of the triangle are the differences of the coordinates.", () => { Put(school, "S", A); Put(clinic, "C", B); Join(one, A, B); rail.Points = new[] { (A.X.Value, A.Y.Value), (B.X.Value, A.Y.Value), (B.X.Value, B.Y.Value) }; rail.Visible = true; })
            }.Known("no-root", d2.ToString(), "That is `d^2`. Take the square root at the end.").Known("added-lengths", (Abs(A.X - B.X) + Abs(A.Y - B.Y)).ToString(), "That is the way around two sides. Use Pythagoras for the straight line.").Known("signs-in-distance", Root(Sq(A.X + B.X) + Sq(A.Y + B.Y)), "Subtract the coordinates. Watch out for minus a negative number."));

            Place S, R, C; do { S = new Place(Pick(-7, 7), Pick(-4, 5)); R = new Place(Pick(-4, 4), Pick(-3, 4)); C = new Place(R.X * 2 - S.X, R.Y * 2 - S.Y); } while (!In(C.X, C.Y) || Far(S.X.Value, S.Y.Value, R.X.Value, R.Y.Value) < 2.8 || S.X == R.X || S.Y == R.Y || C.X == C.Y);
            Questions.Add(new Question
            {
                Concept = "Midpoint", Marks = 2, Level = 2, Ask = $"The taxi rank `R{R.Text}` is the midpoint of SC. The school is at `S{S.Text}`. Calculate the coordinates of the clinic C.",
                Reply = Reply.Point(C.X, C.Y),
                Working = () => new[] { $"`({S.X} + x)/2 = {R.X}` and `({S.Y} + y)/2 = {R.Y}`", $"`x = {R.X * 2} - {Sub(S.X)} = {C.X}` and `y = {R.Y * 2} - {Sub(S.Y)} = {C.Y}`", $"`C{C.Text}`" },
                Show = Look("R is in the middle. The clinic is as far from R as the school is, on the other side.", () => { Put(school, "S", S); Put(rank, "R", R); Whole(rail, S, (R.X - S.X).Value, (R.Y - S.Y).Value); }),
                Prove = Look("SR and RC are equally long, and S, R and C lie on one line.", () => { Put(school, "S", S); Put(rank, "R", R); Put(clinic, "C", C); Join(one, S, R); Join(two, R, C); two.Colour = Red; })
            }.Known("middle-of-given", Point((S.X + R.X) / 2, (S.Y + R.Y) / 2), "That is the middle of S and R. But R is the middle of S and C.").Known("wrong-side", Point(S.X * 2 - R.X, S.Y * 2 - R.Y), "You went to the wrong side. R must be between S and C."));

            Place P, T, U; int e, f; do { e = Pick(1, 4); f = Pick(1, 3) * (Random.Next(2) * 2 - 1); P = new Place(Pick(-7, -1), Pick(-4, 5)); U = new Place(P.X + e, P.Y + f); T = new Place(U.X + e * Pick(1, 3), 0); T = new Place(T.X, U.Y + new Fraction(f, e) * (T.X - U.X)); } while (Gcd(e, f) != 1 || e == Math.Abs(f) || !In(T.X, T.Y) || !In(U.X, U.Y) || T.X == 0 || Far(P.X.Value, P.Y.Value, U.X.Value, U.Y.Value) < 2.8 || Far(T.X.Value, T.Y.Value, U.X.Value, U.Y.Value) < 2.2);
            Fraction mp = new Fraction(f, e);
            Questions.Add(new Question
            {
                Concept = "Collinear points", Marks = 2, Level = 3, Ask = $"The pump `P{P.Text}`, the school `S{U.Text}` and the tap `T(k ; {T.Y})` are collinear. Calculate the value of `k`.",
                Reply = Reply.Exact(T.X),
                Working = () => new[] { $"`m_PS = ({U.Y} - {Sub(P.Y)})/({U.X} - {Sub(P.X)}) = {mp}`", $"`m_ST = ({T.Y} - {Sub(U.Y)})/(k - {Sub(U.X)}) = {mp}`", $"`{mp.Low}({T.Y - U.Y}) = {mp.Top}({Shift("k", U.X)})`", $"`k = {T.X}`" },
                Show = Look("Collinear means: on one straight line. T lies somewhere on the dashed line.", () => { Put(tank, "P", P); Put(school, "S", U); Join(one, P, U); rail.To((-8, T.Y.Value), (8, T.Y.Value)); rail.Visible = true; }),
                Prove = Look("PS and ST have the same gradient, and they share the point S.", () => { Put(tank, "P", P); Put(school, "S", U); Put(tap, "T", T); tap.Prop["Water"].Visible = true; Join(one, P, U); Join(two, U, T); two.Colour = Green; })
            }.Known("gradient-upside-down", (U.X + (T.Y - U.Y) * mp).ToString(), "Gradient is the change in `y` divided by the change in `x`, not the other way round.").Known("forgot-to-move", (T.X - U.X).ToString(), "That is the distance from S to T along the `x`-axis. Where does it start?").Known("sign", (U.X - (T.X - U.X)).ToString(), "Check the sign of the gradient."));

            // A road and a street through M, with whole numbers for c.
            Fraction m, c, n; Place M; do { m = new Fraction(Pick(1, 4) * (Random.Next(2) * 2 - 1), Pick(2, 4)); c = Pick(-4, 5); M = new Place(Pick(-6, 6), Pick(-4, 5)); n = M.Y - m * M.X; } while (m.IsWhole || c == 0 || !n.IsWhole || n == 0 || M.X == 0 || Math.Abs((n - c).Value) / Math.Sqrt(1 + m.Value * m.Value) < 2 || Math.Abs(m.Value) > 1.6);
            string roadLine = General(m, c); long big = Math.Abs(m.Top) * (c.Low), low = m.Low;
            void Parallel() { Road(m, c, "Main Road"); Put(market, "M", M); }
            Questions.Add(new Question
            {
                Concept = "Equation of a parallel line", Marks = 3, Level = 2, Ask = $"Main Road has the equation `{roadLine}`. A new street is parallel to it and passes through the market `M{M.Text}`. Determine the equation of the new street in the form `y = mx + c`.",
                Reply = Reply.Equation(Line(m, n), "y"),
                Working = () => new[] { $"Main Road: `{Line(m, c)}`, so `m = {m}`", $"The streets are parallel, so the new street also has `m = {m}`.", $"`{M.Y} = {m} * {Sub(M.X)} + c`, so `c = {n}`", $"`{Line(m, n)}`" },
                Show = Look("Parallel streets have the same gradient. First write the equation of Main Road as y = mx + c.", Parallel), Prove = Look($"The streets never meet. The new one crosses the y-axis at {Num(n.Value).Replace("-", "−")}.", () => { Parallel(); Whole(street, M, 1, m.Value); street.Colour = Green; })
            }.Known("coefficient-as-gradient", Line(m * m.Low, M.Y - m * m.Low * M.X), "Get `y` alone first. Divide every term by the number in front of `y`.").Known("sign-of-gradient", Line(-m, M.Y + m * M.X), "Check the sign of the gradient when you move the `x`-term to the other side.").Known("same-c", Line(m, c), "That is Main Road again. Substitute M to find the new `c`.").Known("perpendicular", Line(-1 / m, M.Y + M.X / m), "That street is perpendicular to Main Road. Parallel lines have equal gradients."));

            // A path from C that meets a road at a right angle, in a point F with whole coordinates.
            Place F, K; int u, v, w; Fraction g1, c5, c6;
            do { var (i, j) = new[] { (2, 1), (1, 2), (3, 1), (1, 3), (3, 2) }[Random.Next(5)]; u = i; v = j * (Random.Next(2) * 2 - 1); w = (Random.Next(2) * 2 - 1) * Pick(1, 3); F = new Place(Pick(-6, 6), Pick(-4, 5)); K = new Place(F.X - w * v, F.Y + w * u); g1 = new Fraction(v, u); c5 = F.Y - g1 * F.X; c6 = K.Y + K.X / g1; }
            while (F.X == 0 || K.X == 0 || c5 == 0 || c6 == 0 || !c5.IsWhole || !c6.IsWhole || Math.Abs(c5.Value) > 9 || !In(K.X, K.Y) || Far(F.X.Value, F.Y.Value, K.X.Value, K.Y.Value) < 2.8 || F.X == F.Y);
            var g2 = -1 / g1;
            void Cross() { Road(g1, c5, "Main Road"); Put(clinic, "C", K); }
            Questions.Add(path = new Question
            {
                Concept = "Equation of a perpendicular line", Marks = 3, Level = 2, Ask = $"Main Road is now `{Line(g1, c5)}`. A footpath from the clinic `C{K.Text}` meets it at a right angle, at F. Determine the equation of the footpath in the form `y = mx + c`.",
                Reply = Reply.Equation(Line(g2, c6), "y"),
                Working = () => new[] { $"`m_1 = {g1}` and `m_1 * m_2 = -1`, so `m_2 = {g2}`", $"`{K.Y} = {g2} * {Sub(K.X)} + c`", $"`c = {c6}`", $"`{Line(g2, c6)}`" },
                Show = Look("The product of the gradients of two perpendicular lines is −1.", Cross), Prove = Look("The footpath and the road make an angle of 90°.", () => { Cross(); Whole(street, K, 1, g2.Value); street.Colour = Green; corner.Points = Corner(F.X.Value, F.Y.Value, (K.X - F.X).Value, (K.Y - F.Y).Value, 1, g1.Value, 0.5); corner.Visible = true; })
            }.Known("parallel", Line(g1, K.Y - g1 * K.X), "That path is parallel to the road. It would never meet it.").Known("only-turned-over", Line(1 / g1, K.Y - K.X / g1), "You turned the fraction over. The sign must change too.").Known("only-sign", Line(-g1, K.Y + g1 * K.X), "You changed the sign. The fraction must be turned over too."));
            Questions.Add(new Question
            {
                Concept = "Where two lines meet", Marks = 2, Level = 3, Ask = "Calculate the coordinates of F, the point where the footpath meets Main Road.",
                Reply = Reply.Point(F.X, F.Y),
                Follow = () => path.Closed && path.Got == 0 && Typed(path) is (double m, double c) t && Math.Abs(t.m - g1.Value) > 1e-6 ? Reply.Point(Point((t.c - c5.Value) / (g1.Value - t.m), g1.Value * (t.c - c5.Value) / (g1.Value - t.m) + c5.Value, 4), 2) : null,
                Working = () => new[] { $"`{Sum((g1, "x"), (c5, ""))} = {Sum((g2, "x"), (c6, ""))}`", $"`{Sum((g1 - g2, "x"))} = {c6 - c5}`, so `x = {F.X}`", $"`y = {g1} * {Sub(F.X)} {(c5.Top < 0 ? "-" : "+")} {Abs(c5)} = {F.Y}`", $"`F{F.Text}`" },
                Show = Look("At F both equations are true for the same x and y. So the two y-values are equal.", Cross), Prove = Look("Read the coordinates of the corner on the axes.", () => { Cross(); Join(two, K, F); two.Colour = Green; corner.Points = Corner(F.X.Value, F.Y.Value, (K.X - F.X).Value, (K.Y - F.Y).Value, 1, g1.Value, 0.5); corner.Visible = true; })
            }.Known("y-intercept", Point(0, c5), "That is where the road crosses the `y`-axis."));

            // The street of equal distances: the perpendicular bisector of SC, through its middle R.
            Place V, W, Z; int h, l; do { h = Pick(1, 3); l = Pick(1, 3) * (Random.Next(2) * 2 - 1); int z = Pick(1, 3); Z = new Place(Pick(-3, 3), Pick(-2, 3)); V = new Place(Z.X - h * z, Z.Y - l * z); W = new Place(Z.X + h * z, Z.Y + l * z); } while (Gcd(h, l) != 1 || !In(V.X, V.Y) || !In(W.X, W.Y) || Far(V.X.Value, V.Y.Value, Z.X.Value, Z.Y.Value) < 2.4 || !In(Z.X - l, Z.Y + h) && !In(Z.X + l, Z.Y - h));
            var mv = new Fraction(l, h);
            void Equal(double x, double y) { Put(school, "S", V); Put(clinic, "C", W); Put(rank, "R", Z); rank.Prop["Taxi"].Visible = true; Join(one, V, W); Hold(null, x, y); live = () => Whole(street, Z, (Here.X - Z.X).Value, (Here.Y - Z.Y).Value); street.Colour = Red; }
            bool here = false; double sx = Z.X.Value + (Z.X.Value > 0 ? -3 : 3), sy = Z.Y.Value + (new[] { 1.5, -1.5, 0.5 }.First(t => { double t0 = Z.X.Value > 0 ? -3 : 3; return Math.Abs(t0 * h + t * l) > 1e-6 && Math.Abs(t0 * l - t * h) > 1e-6; })), rx = In(Z.X - l, Z.Y + h) ? (Z.X - l).Value : (Z.X + l).Value, ry = In(Z.X - l, Z.Y + h) ? (Z.Y + h).Value : (Z.Y - h).Value;
            Verdict Turned()
            {
                if (!here || atJobs || !grip.Visible) return Verdict.Unread("Press Show me in the scene first, and turn the street with the red grip."); Fraction x = Here.X - Z.X, y = Here.Y - Z.Y;
                return x == 0 && y == 0 ? Verdict.Unread("Pull the red grip away from R, so that there is a street.") : x * h + y * l == 0 ? Verdict.Right() : x * l == y * h ? Verdict.Wrong("same-line", "Your street runs through S and C. Walk along it: you come closer to one of them.") : x * h - y * l == 0 || x * l + y * h == 0 ? Verdict.Wrong("one-change", "You changed only the sign, or only turned the fraction over. Do both.") : Verdict.Wrong("not-perpendicular", "Test a place on your street: is it equally far from S and C? Think of the angle at R.");
            }
            Questions.Add(new Question
            {
                Concept = "The street of equal distances", Marks = 2, Level = 3, Uses = new[] { "gx", "gy" }, Ask = $"R is the midpoint of `S{V.Text}` and `C{W.Text}`. Turn the red street through R so that EVERY place on it is equally far from S and C. Press Show me first.",
                Check = Turned, Solve = () => { Clear(); atJobs = false; here = true; Equal(rx, ry); }, Why = $"Such a street is perpendicular to SC. `m_SC = {mv}`, so the street has `m = {-1 / mv}`.",
                Show = () => { Look("Drag the red grip. The street turns about R.", () => Equal(sx, sy))(); here = true; }, Prove = Look("The street is perpendicular to SC and goes through its midpoint.", () => { Equal(rx, ry); street.Colour = Green; corner.Points = Corner(Z.X.Value, Z.Y.Value, h, l, -l, h, 0.5); corner.Visible = true; })
            });
        }
        static Fraction Abs(Fraction f) => f.Top < 0 ? -f : f;
    }
}
