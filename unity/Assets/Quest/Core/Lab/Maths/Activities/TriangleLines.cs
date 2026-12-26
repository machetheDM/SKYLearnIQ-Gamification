using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// Three lines in a triangular garden: the median shares it fairly, the altitude is the shortest pipe, and the perpendicular
    /// bisector is equally far from two taps. One point D slides along BC. 1 unit is 10 m, and the map lies on the ground.
    /// </summary>
    public class TriangleLines : MathsActivity
    {
        const string Red = "DC2626", Blue = "1D4ED8", Amber = "B45309", Green = "047857", Dark = "334155";
        static readonly string[] Names = { "median", "altitude", "perpendicular bisector" };
        class Pt { public Fraction X, Y; public Pt(Fraction x, Fraction y) { X = x; Y = y; } public string Text => $"({X} ; {Y})"; public (double, double) At => (X.Value, Y.Value); }

        Plane plane; LabSlider slide; Handle grip; Spot a, b, c, d, e; Outline side1, side2, side3, line, eb, ec, corner, half1, half2; readonly Prop[] posts = new Prop[3], fences = new Prop[3]; Prop house, tap1, tap2;
        Pt A, B, C; int steps = 8, task; bool atTasks = true, free = true; int mode; readonly HashSet<int> kept = new HashSet<int>(); readonly (Pt a, Pt b, Pt c, int n, int foot)[] land = new (Pt, Pt, Pt, int, int)[4];

        public override string Id => "triangle-lines";
        public override string Title => "Three lines in a garden";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Share a triangular garden fairly, lay the shortest water pipe, and find the line between two taps. You will meet the median, the altitude and the perpendicular bisector, and find their equations.";
        public override string[] Method => new[]
        {
            "Slide the point D along the side BC with the red grip or the slider.",
            "Watch the numbers at the top. When does the line do what the task asks?",
            "Look at the place of D and at the angle. What is special about them?",
            "Record the three lines, and answer the questions."
        };
        public override string Model => "The land is flat and 1 unit is 10 m. The house, the taps and the fence are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "Perpendicular lines: `m_1 * m_2 = -1`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Scene.Room = "AnalyticalTown"; plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            half1 = plane.Polygon(Blue, "60A5FA"); half2 = plane.Polygon(Amber, "FBBF24"); half1.Pixels = half2.Pixels = 0; half1.Alpha = half2.Alpha = 0.38;
            side1 = plane.Line(Dark); side2 = plane.Line(Dark); side3 = plane.Line(Dark); line = plane.Line(Red); line.Pixels = 5; eb = plane.Line(Blue); ec = plane.Line(Amber); eb.Dashed = ec.Dashed = true; corner = plane.Line(Red); corner.Pixels = 2.5;
            a = plane.Spot("0F172A", 0, 0, "A", 90); b = plane.Spot("0F172A", 0, 0, "B", 220); c = plane.Spot("0F172A", 0, 0, "C", 320); d = plane.Spot(Red, 0, 0, "D", 270); e = plane.Spot(Green, 0, 0, "`E`", 90);
            for (int i = 0; i < 3; i++) { posts[i] = Scene.Add("AnalyticalPost"); fences[i] = Scene.Add("AnalyticalFence"); } house = Scene.Add("AnalyticalFarm"); tap1 = Scene.Add("AnalyticalTap"); tap2 = Scene.Add("AnalyticalTap");
            slide = Slider("slide", "Slide D from B to C", 0, 16, 1, 1); slide.Format = v => $"D({Num(D.X.Value)} ; {Num(D.Y.Value)})".Replace("-", "−"); slide.Visible = () => free;
            Button("next", "Next task", () => { task = Math.Min(2, task + 1); Work(); }, true).Visible = () => atTasks && task < 2 && kept.Contains(task);
            Button("back", "Back to the garden", Work, true).Visible = () => !atTasks;
            grip = plane.Grip("d", "point D", 0, 0, (x, y) => { double ux = (C.X - B.X).Value, uy = (C.Y - B.Y).Value; slide.Set(Math.Max(0, Math.Min(steps, ((x - B.X.Value) * ux + (y - B.Y.Value) * uy) / (ux * ux + uy * uy) * steps))); }, 0, Red);
            Formula = () => mode < 0 || !free ? "" : $"`{(mode == 2 ? "" : "AD: ")}{Equation()}`"; Table.Columns = new[] { new Column("Line"), new Column("D"), new Column("Equation"), new Column("What is special") }; Choose(); Ask(); Work();
        }

        Pt D => new Pt(B.X + (C.X - B.X) * Fr((int)slide.Value) / steps, B.Y + (C.Y - B.Y) * Fr((int)slide.Value) / steps);
        static string Through(Pt p, Pt q) => AnalyticalTools.Line(p.X, p.Y, q.X, q.Y);
        /// <summary>The line through p that is perpendicular to BC.</summary>
        static string Square(Pt p, Pt b, Pt c) => AnalyticalTools.Line(p.X, p.Y, p.X - (c.Y - b.Y), p.Y + (c.X - b.X));
        string Equation() => mode == 2 ? Square(D, B, C) : Through(A, D);
        bool Middle => slide.Value * 2 == steps; bool Right => (A.X - D.X) * (C.X - B.X) + (A.Y - D.Y) * (C.Y - B.Y) == 0;
        bool Solved => task == 1 ? Right : Middle;
        int Pick(int low, int high) => Random.Next(low, high + 1);
        static bool In(Pt p) => Math.Abs(p.X.Value) <= 7 && p.Y.Value >= -4 && p.Y.Value <= 5;

        /// <summary>A triangle on a sloping side BC, in which the foot of the altitude has whole coordinates and is not the midpoint.</summary>
        (Pt a, Pt b, Pt c, int n, int foot) Triangle(Func<Pt, Pt, Pt, bool> fine)
        {
            while (true)
            {
                var (p, q) = new[] { (2, 1), (2, -1), (3, 1), (3, -1), (3, 2), (3, -2), (1, 1), (1, -1) }[Random.Next(8)]; int n = Pick(3, 9), i = Pick(1, n - 1), h = Pick(1, 6); var b0 = new Pt(Pick(-7, 0), Pick(-4, 3)); var c0 = new Pt(b0.X + p * n, b0.Y + q * n); var a0 = new Pt(b0.X + p * i - q * h, b0.Y + q * i + p * h);
                if (2 * i == n || !In(b0) || !In(c0) || !In(a0) || n * Math.Sqrt(p * p + q * q) < 6 || h * Math.Sqrt(p * p + q * q) < 3.8 || a0.X * 2 == b0.X + c0.X || a0.X == b0.X || a0.X == c0.X || a0.Y == b0.Y || a0.Y == c0.Y || !fine(a0, b0, c0)) continue; return (a0, b0, c0, n, i);
            }
        }
        void Choose() { land[0] = land[1] = land[2] = Triangle((x, y, z) => true); land[1] = Triangle((x, y, z) => true); }

        // ---- the scene
        void Clear() { free = false; mode = -1; Readings.Clear(); corner.Visible = line.Visible = eb.Visible = ec.Visible = half1.Visible = half2.Visible = e.Visible = d.Visible = house.Visible = tap1.Visible = tap2.Visible = false; line.Colour = Red; }
        void Land((Pt a, Pt b, Pt c, int n, int foot) t, string names = "ABC") { (A, B, C) = (t.a, t.b, t.c); steps = 2 * t.n; slide.Max = steps; a.Name.Text = $"`{names[0]}{A.Text}`"; b.Name.Text = $"`{names[1]}{B.Text}`"; c.Name.Text = $"`{names[2]}{C.Text}`"; }

        void Work()
        {
            Clear(); atTasks = free = true; mode = task; Land(land[task]); bool done = kept.Contains(task); slide.Value = done ? task == 1 ? 2 * land[1].foot : steps / 2 : land[task].foot * 2 > steps / 2 ? 1 : steps - 1; d.Visible = true;
            Fraction area = (B.X - A.X) * (C.Y - A.Y) - (C.X - A.X) * (B.Y - A.Y); if (area.Top < 0) area = -area; area = area / 2;
            if (task == 0) { Read("Area ABD", () => $"`{Num((area * Fr(slide.Value) / steps).Value, 2)}`"); Read("Area ACD", () => $"`{Num((area * Fr(steps - slide.Value) / steps).Value, 2)}`"); }
            else if (task == 1) { Read("Length of AD", () => Fixed(Far(A.X.Value, A.Y.Value, D.X.Value, D.Y.Value), 2)); Read("Angle at D", () => $"{Num(Angle, 1)}°"); }
            else { Read("From E to B", () => Fixed(Far(E.x, E.y, B.X.Value, B.Y.Value), 2)); Read("From E to C", () => Fixed(Far(E.x, E.y, C.X.Value, C.Y.Value), 2)); }
            Message = done ? task < 2 ? "This task is done. Press Next task." : "All three lines are done. Answer the questions." : new[] { "Task 1. Two families share the garden ABC. Put a straight path from A to BC, so that both parts have the same area.", "Task 2. A water pipe runs along BC. Lay the SHORTEST pipe from it to the house at A.", "Task 3. There are taps at B and C. The red line is perpendicular to BC. Move it until every place on it is equally far from both taps." }[task];
        }
        double Angle { get { double ux = (A.X - D.X).Value, uy = (A.Y - D.Y).Value, vx = (C.X - B.X).Value, vy = (C.Y - B.Y).Value; return Math.Acos(Math.Max(-1, Math.Min(1, (ux * vx + uy * vy) / Math.Sqrt((ux * ux + uy * uy) * (vx * vx + vy * vy))))) * 180 / Math.PI; } }
        /// <summary>A place on the red line of task 3, away from BC.</summary>
        (double x, double y) E { get { double vx = (C.X - B.X).Value, vy = (C.Y - B.Y).Value, l = Math.Sqrt(vx * vx + vy * vy); foreach (double k in new[] { 2.6, 1.8, -2.6, -1.8 }) { double x = D.X.Value - vy / l * k, y = D.Y.Value + vx / l * k; if (plane.Inside(x, y)) return (x, y); } return D.At; } }

        protected override void Tick(double dt)
        {
            plane.Fill(66, 58); Lean(Scene); Outline[] sides = { side1, side2, side3 }; Pt[] p = { A, B, C };
            for (int i = 0; i < 3; i++) { var q = p[(i + 1) % 3]; var (x, y) = p[i].At; var (u, v) = q.At; sides[i].To((x, y), (u, v)); posts[i].At = new V3(x, 0, y); fences[i].At = new V3(x, 0, y); fences[i].Turn = new V3(0, -Math.Atan2(v - y, u - x) * 180 / Math.PI, 0); fences[i]["Rails"].Scale = new V3(Far(x, y, u, v), 1, 1); }
            a.To(A.X.Value, A.Y.Value); b.To(B.X.Value, B.Y.Value); c.To(C.X.Value, C.Y.Value); double mx = (A.X + B.X + C.X).Value / 3, my = (A.Y + B.Y + C.Y).Value / 3; foreach (var s in new[] { a, b, c }) s.Name.Side = Math.Atan2(s.Y - my, s.X - mx) * 180 / Math.PI;
            house.Visible = mode == 1; house.At = new V3(A.X.Value, 0, A.Y.Value + 0.45); tap1.Visible = tap2.Visible = mode == 2; tap1.At = new V3(B.X.Value, 0, B.Y.Value); tap2.At = new V3(C.X.Value, 0, C.Y.Value);
            grip.Visible = free; if (mode < 0) return; bool ok = atTasks ? Solved : mode == 1 ? Right : Middle; d.Visible = line.Visible = true; d.To(D.X.Value, D.Y.Value); d.Name.Text = "`D`"; d.Name.Side = Math.Atan2(D.Y.Value - my, D.X.Value - mx) * 180 / Math.PI; plane.Put(grip, d.X, d.Y); line.Colour = ok ? Green : Red;
            if (mode == 2) line.Points = Across(plane, d.X, d.Y, -(C.Y - B.Y).Value, (C.X - B.X).Value); else line.To(A.At, D.At);
            half1.Visible = half2.Visible = mode == 0; half1.Points = new[] { A.At, B.At, D.At }; half2.Points = new[] { A.At, D.At, C.At }; if (slide.Value == 0) half1.Visible = false; if (slide.Value == steps) half2.Visible = false;
            e.Visible = eb.Visible = ec.Visible = mode == 2; e.To(E.x, E.y); eb.To(E, B.At); ec.To(E, C.At);
            corner.Visible = mode == 2 || mode == 1 && Right; double w = slide.Value == steps ? -1 : 1; corner.Points = Corner(d.X, d.Y, w * (C.X - B.X).Value, w * (C.Y - B.Y).Value, mode == 2 ? E.x - d.X : (A.X - D.X).Value, mode == 2 ? E.y - d.Y : (A.Y - D.Y).Value, 0.45);
        }

        protected override Cell[] Measure()
        {
            if (!atTasks) { Message = "Press Back to the garden first."; return null; } if (kept.Contains(task)) { Message = "This line is recorded already."; return null; }
            if (!Solved) { Message = task == 0 ? "The two areas are not equal yet." : task == 1 ? "There is a shorter pipe. Slide D, and watch the length and the angle." : "E is closer to one of the taps. Slide the line."; return null; }
            kept.Add(task); string next = task < 2 ? " Press Next task." : " Go to the questions.";
            Message = (task == 0 ? "D is the midpoint of BC. A line from a corner to the midpoint of the opposite side is a median." : task == 1 ? "The shortest way meets BC at 90°. A line from a corner, perpendicular to the opposite side, is an altitude." : "D is the midpoint of BC and the angle is 90°. This line is the perpendicular bisector of BC.") + next;
            return new Cell[] { Names[task], $"`{D.Text}`", $"`{Equation()}`", new[] { "D is the midpoint of BC", "AD `perp` BC", "midpoint of BC, and `perp` BC" }[task] };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atTasks = false; set(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Name the line", Marks = 1, Level = 1, Ask = "Which line in triangle ABC goes through a corner AND through the midpoint of the opposite side?", Options = new[] { "a median", "an altitude", "a perpendicular bisector", "a tangent" }, Why = "A median joins a corner to the midpoint of the opposite side. It cuts the area in half.",
                Slips = { new Slip { Option = 1, Code = "altitude", Help = "An altitude goes through a corner too, but what is special about its angle?" }, new Slip { Option = 2, Code = "bisector", Help = "That line goes through the midpoint, but usually not through a corner." } }
            });
            Fraction g = default, cm = default, ca = default, cb = default, gm = default; Pt M = null;
            var t = Triangle((x, y, z) => { g = (z.Y - y.Y) / (z.X - y.X); M = new Pt((y.X + z.X) / 2, (y.Y + z.Y) / 2); if (M.X == x.X) return false; gm = (x.Y - M.Y) / (x.X - M.X); cm = x.Y - gm * x.X; ca = x.Y + x.X / g; cb = M.Y + M.X / g; return gm.Low <= 4 && cm.IsWhole && ca.IsWhole && cb.Low <= 2 && cm != 0 && ca != 0 && cb != 0 && gm.Top != 0 && gm != -1 / g && !(x.X == 0 || y.X == 0 && z.X == 0); });
            var n = -1 / g; string med = AnalyticalTools.Line(gm, cm), alt = AnalyticalTools.Line(n, ca), bis = AnalyticalTools.Line(n, cb); string given = $"`P{t.a.Text}`, `Q{t.b.Text}` and `R{t.c.Text}`"; string slope = $"`m_QR = ({t.c.Y} - {Sub(t.b.Y)})/({t.c.X} - {Sub(t.b.X)}) = {g}`";
            void Set(int which, bool on) { Land(t, "PQR"); if (on) { mode = which; slide.Value = which == 1 ? 2 * t.foot : t.n; } }
            Questions.Add(new Question
            {
                Concept = "Equation of a median", Marks = 3, Level = 2, Ask = $"Triangle PQR has corners {given}. Determine the equation of the median from P, in the form `y = mx + c`.", Reply = Reply.Equation(med, "y"),
                Working = () => new[] { $"Midpoint of QR: `{M.Text}`", $"`m = ({t.a.Y} - {Sub(M.Y)})/({t.a.X} - {Sub(M.X)})".Replace("/2 -", "/2 -") + $" = {gm}`", $"`{t.a.Y} = {Sub(gm)} * {Sub(t.a.X)} + c`, so `c = {cm}`", $"`{med}`" },
                Show = Look("A median from P ends in the middle of QR. Which two points do you need?", () => Set(0, false)), Prove = Look("The line goes through P and the midpoint of QR, and the two parts have equal areas.", () => Set(0, true))
            }.Known("altitude-for-median", alt, "That is the altitude from P. A median goes to the midpoint of QR.").Known("sign-of-c", AnalyticalTools.Line(gm, -cm), "The gradient is right. Substitute P again to find `c`."));
            Questions.Add(new Question
            {
                Concept = "Equation of an altitude", Marks = 3, Level = 2, Ask = "Determine the equation of the altitude from P to QR, in the form `y = mx + c`.", Reply = Reply.Equation(alt, "y"),
                Working = () => new[] { $"{slope}, so the altitude has `m = {n}` (`perp` lines)", $"`{t.a.Y} = {Sub(n)} * {Sub(t.a.X)} + c`, so `c = {ca}`", $"`{alt}`" },
                Show = Look("An altitude from P meets QR at 90°. You know one point on it: P. What is its gradient?", () => Set(1, false)), Prove = Look("The altitude is the shortest way from P to QR.", () => Set(1, true))
            }.Known("parallel", AnalyticalTools.Line(g, t.a.Y - g * t.a.X), "That line is parallel to QR. An altitude is perpendicular to QR.").Known("median-for-altitude", med, "That is the median. An altitude is perpendicular to QR, and need not go to its midpoint.").Known("only-turned-over", AnalyticalTools.Line(-n, t.a.Y + n * t.a.X), "You turned the gradient over, but its sign must change too."));
            Questions.Add(new Question
            {
                Concept = "Equation of a perpendicular bisector", Marks = 4, Level = 3, Ask = "Determine the equation of the perpendicular bisector of QR, in the form `y = mx + c`.", Reply = Reply.Equation(bis, "y"),
                Working = () => new[] { $"Midpoint of QR: `{M.Text}`", $"{slope}, so `m = {n}` (`perp` lines)", $"`{M.Y} = {Sub(n)} * {Sub(M.X)} + c`, so `c = {cb}`", $"`{bis}`" },
                Show = Look("The words tell you two things: perpendicular gives the gradient, and bisector gives a point.", () => Set(2, false)), Prove = Look("Every place E on this line is equally far from Q and R.", () => Set(2, true))
            }.Known("altitude-for-bisector", alt, "That line goes through P. A perpendicular bisector goes through the midpoint of QR.").Known("median-for-bisector", med, "That line goes through P and the midpoint, but it is not perpendicular to QR.").Known("only-turned-over", AnalyticalTools.Line(-n, M.Y + n * M.X), "You turned the gradient over, but its sign must change too."));

            // A horizontal side, so that the altitude is vertical.
            int y0, l0, r0, x1, y1; do { y0 = Pick(-4, -1); l0 = Pick(-6, -3); r0 = Pick(3, 6); x1 = Pick(-2, 2); y1 = Pick(3, 5); } while (x1 * 2 == l0 + r0 || x1 == 0 || x1 == y0 || (r0 - l0) % 2 != 0); int len = r0 - l0; var level = (new Pt(x1, y1), new Pt(l0, y0), new Pt(r0, y0), len, x1 - l0);
            Questions.Add(new Question
            {
                Concept = "Horizontal and vertical lines", Marks = 4, Level = 2, Ask = $"In another garden, `Q({l0} ; {y0})` and `R({r0} ; {y0})` have the same `y`-value, and P is `({x1} ; {y1})`. Complete the table.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Line", "Gradient", "Inclination", "Equation" }, Rows = new[] { "QR | [0] | `0°` | [1]", $"altitude from P | [2] | [3] | `x = {x1}`" },
                    All = new[] { new Gap("`0`", "`1`", "not defined") { Help = "How much does a horizontal line rise?" }, new Gap($"`y = {y0}`", $"`x = {y0}`", $"`y = {y0}x`") { Help = "Every point on QR has the same `y`-value." }, new Gap("not defined", "`0`", "`-1`") { Help = "On a vertical line the change in `x` is 0. Can you divide by 0?" }, new Gap("`90°`", "`0°`", "`180°`") { Help = "The altitude is perpendicular to a horizontal line." } }
                },
                Why = $"A horizontal line has `m = 0` and the equation `y = k`. The gradient of a vertical line is not defined, and its equation is `x = k`. Here `m_1 * m_2 = -1` can't be used.",
                Show = Look("QR is horizontal. In which direction does the altitude from P run?", () => Land(level, "PQR")), Prove = Look("The altitude is vertical. Its inclination is 90°, and tan 90° is not defined.", () => { Land(level, "PQR"); mode = 1; slide.Value = 2 * (x1 - l0); })
            });
        }
    }
}
