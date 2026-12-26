using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// A ship must pass an island without entering the danger circle around it. The shortest safe course is a tangent. The learner
    /// turns the course about the ship. 1 unit is 1 km, and the map lies on the sea.
    /// </summary>
    public class TangentCourse : MathsActivity
    {
        const string Danger = "DC2626", Course = "1D4ED8", Radius = "B45309", Green = "047857";
        /// <summary>MT for one tangent, and how many times MT fits into PT.</summary>
        static readonly (int u, int v, int k)[] Kinds = { (1, 2, 3), (2, 1, 3), (3, 1, 2), (1, 3, 2), (2, 1, 2), (1, 2, 2) };

        Plane plane; LabSlider turn, up, across; Handle aim; Outline circle, line, radius, corner, other, second; Spot m, p, t, s; readonly Spot[] cuts = new Spot[2]; Prop island, ship; readonly Prop[] buoys = new Prop[8];
        int round; bool atRounds = true, atSea; double sailed, time, farthest; bool sailing, crashed; readonly HashSet<int> passed = new HashSet<int>(), kept = new HashSet<int>();
        int mx, my, tx, ty, px, py, r2; Fraction sx, sy;                       // M, the first point of contact T, the ship P, and the other point of contact S
        int qx, qy, qu, qv; Question tangentLength;                              // round 3: another circle, with the ship on its edge
        double cx, cy, ax, ay, rr; bool turning, stepping;                       // what the scene shows now: the centre, the point where the course starts, and r

        public override string Id => "tangent-course";
        public override string Title => "Pass the island safely";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Rocks lie around an island, inside a danger circle. Set the shortest safe course for a ship: a line that only touches the circle. Find out how a tangent and the radius belong together.";
        public override string[] Method => new[]
        {
            "Turn the course with the blue grip or the slider. Does the line cut the circle, touch it or miss it?",
            "Press Sail. A course that cuts the circle is dangerous. A course that misses it is longer than it needs to be.",
            "Find the tangent on both sides of the island, and record both. Compare the lengths and the gradients.",
            "In the third task you set the gradient with numbers. Calculate it first."
        };
        public override string Model => "The sea is flat, without wind or currents, and 1 unit is 1 km. The ship and the island are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`", "Perpendicular lines: `m_1 * m_2 = -1`" };

        protected override void Build()
        {
            Scene.Room = "AnalyticalSea"; plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            circle = plane.Circle(Danger, 0, 0, 2, "EF4444"); circle.Alpha = 0.25; circle.Pixels = 3.5; line = plane.Line(Course); line.Pixels = 4; radius = plane.Line(Radius); radius.Dashed = true; corner = plane.Line(Radius); corner.Pixels = 2.5; other = plane.Line(Course); second = plane.Line(Radius); second.Dashed = true;
            m = plane.Spot("0F172A", 0, 0, "M", 90); p = plane.Spot(Course, 0, 0, "P", 0); t = plane.Spot(Radius, 0, 0, "T", 60); s = plane.Spot(Radius, 0, 0, "S", 60); for (int i = 0; i < 2; i++) { cuts[i] = plane.Spot(Danger, 0, 0, "AB".Substring(i, 1), 60); cuts[i].Pixels = 4.5; }
            island = Scene.Add("AnalyticalIsland"); ship = Scene.Add("AnalyticalShip"); for (int i = 0; i < 8; i++) buoys[i] = Scene.Add("AnalyticalBuoy");

            turn = Slider("turn", "Turn the course", -80, 80, 0.5, 0, "", Fresh); turn.Format = v => v == 0 ? "to M" : $"{Num(Math.Abs(v), 1)}° to the {(v > 0 ? "left" : "right")} of M"; turn.Visible = () => turning;
            up = Slider("up", "Up or down (top of the gradient)", -9, 9, 1, 0, "", Fresh); across = Slider("across", "To the right (bottom of the gradient)", 1, 9, 1, 4, "", Fresh); up.Visible = across.Visible = () => stepping;
            Button("sail", "Sail", () => { sailing = true; crashed = false; sailed = 0; }, true).Visible = () => atRounds && !passed.Contains(round);
            Button("next", "Next task", () => { round = Math.Min(2, round + 1); Work(); }, true).Visible = () => atRounds && round < 2 && kept.Contains(round);
            Button("back", "Back to the ship", Work, true).Visible = () => !atRounds;
            aim = plane.Grip("aim", "course of the ship", 0, 0, (x, y) => { double way = Math.Atan2(y - ay, x - ax) * 180 / Math.PI - To; while (way > 180) way -= 360; while (way < -180) way += 360; if (Far(x, y, ax, ay) > 0.4) { double near = Touching(way, 1.5); turn.Set(near != 0 ? near * Best : way); } }, 0, Course);
            Formula = () => !atSea ? "`m_(\"radius\") * m_(\"tangent\") = -1`" : stepping ? $"`m_(\"course\") = {(int)up.Value}/{(int)across.Value}`" + (Gcd((int)up.Value, (int)across.Value) > 1 && up.Value != 0 ? $" `= {new Fraction((int)up.Value, (int)across.Value)}`" : "") : Just ? $"`m_MT = {Mr}`{Apart}`m_PT = {-1 / Mr}`" : "`m_PT = ?`";
            Table.Columns = new[] { new Column("Task", "", 0), new Column("Touches at"), new Column("`m` of the radius"), new Column("`m` of the course"), new Column("Product"), new Column("PT") };
            Choose(); Ask(); Work();
        }

        // ---- the course as a line
        double To => Math.Atan2(cy - ay, cx - ax) * 180 / Math.PI;
        double Best => Math.Asin(Math.Min(1, rr / Math.Max(1e-9, Far(ax, ay, cx, cy)))) * 180 / Math.PI;
        /// <summary>On a small screen the ship is drawn larger, so that the learner still sees it.</summary>
        double Size => Math.Max(1, 38 * plane.Pixel);
        /// <summary>1 or −1 if this turn is within so many degrees of a tangent on the left or right, and 0 if not.</summary>
        double Touching(double way, double within) => Math.Abs(way - Best) <= within ? 1 : Math.Abs(way + Best) <= within ? -1 : 0;
        double Way { get { if (stepping) return Math.Atan2(up.Value, across.Value) * 180 / Math.PI; double near = Touching(turn.Value, 0.2501); return To + (near != 0 ? near * Best : turn.Value); } }
        double Dx => Math.Cos(Way * Math.PI / 180); double Dy => Math.Sin(Way * Math.PI / 180);
        double Gap => Math.Abs((cx - ax) * Dy - (cy - ay) * Dx); bool Just => Math.Abs(Gap - rr) < 1e-7;
        /// <summary>The gradient of the radius to the point that the course touches.</summary>
        Fraction Mr => stepping ? new Fraction(qv, qu) : turn.Value > 0 == Upper ? new Fraction(ty - my, tx - mx) : (sy - my) / (sx - mx);
        bool Upper => (tx - px) * (my - py) - (ty - py) * (mx - px) < 0;        // T lies to the left of PM
        (Fraction x, Fraction y) Contact => stepping ? ((Fraction)(qx + qu), (Fraction)(qy + qv)) : turn.Value > 0 == Upper ? ((Fraction)tx, (Fraction)ty) : (sx, sy);

        int Pick(int low, int high) => Random.Next(low, high + 1);
        static bool In(double x, double y) => Math.Abs(x) <= 7.2 && y >= -4.3 && y <= 5.3;
        static string P(Fraction x, Fraction y) => $"({Num(x.Value)} ; {Num(y.Value)})";

        void Choose()
        {
            do
            {
                var (u, v, k) = Kinds[Random.Next(Kinds.Length)]; int fx = Random.Next(2) * 2 - 1, fy = Random.Next(2) * 2 - 1, w = Random.Next(2) * 2 - 1; u *= fx; v *= fy; mx = Pick(-4, 4); my = Pick(-2, 3); r2 = u * u + v * v;
                tx = mx + u; ty = my + v; px = tx - w * k * v; py = ty + w * k * u; long d2 = (px - mx) * (px - mx) + (py - my) * (py - my); var c = new Fraction(2 * r2, d2); sx = mx + c * (px - mx) - u; sy = my + c * (py - my) - v;
            } while (!In(px, py) || !In(mx + 2.4, my + 2.4) || !In(mx - 2.4, my - 2.4) || sx == mx || sy == my || py == my || mx == 0 && my == 0 || Math.Abs(px - mx) < 3);
            do { (qu, qv) = new[] { (1, 2), (2, 1), (1, 3), (3, 1), (2, 3), (3, 2) }[Random.Next(6)]; qu *= Random.Next(2) * 2 - 1; qv *= Random.Next(2) * 2 - 1; qx = Pick(-4, 4); qy = Pick(-1, 2); } while (!In(qx + 3.7, qy + 3.2) || !In(qx - 3.7, qy - 3.2) || qx == 0 || qx + qu == qy + qv || new Fraction(qv, qu) == new Fraction(ty - my, tx - mx));
        }

        // ---- the scene
        void Clear() { Readings.Clear(); turning = stepping = atSea = false; foreach (var l in new[] { line, radius, corner, other, second }) l.Visible = false; foreach (var q in new[] { m, p, t, s, cuts[0], cuts[1] }) q.Visible = false; t.Name.Text = "`T`"; s.Name.Text = "`S`"; ship.Visible = aim.Visible = false; line.Colour = Course; sailing = crashed = false; sailed = 0; }
        void Island(double x, double y, double r) { cx = x; cy = y; rr = r; circle.Points = Plane.Round(x, y, r); m.Visible = true; m.To(x, y); }
        void Mark(Spot q, string name, double x, double y, string text = null) { q.Visible = true; q.To(x, y); q.Name.Text = $"`{name}{text}`"; q.Name.Side = Math.Atan2(y - cy, x - cx) * 180 / Math.PI; }
        void Fresh() { if (atRounds && !passed.Contains(round)) { sailing = crashed = false; sailed = 0; } }

        void Work()
        {
            Clear(); atRounds = atSea = true; Read("From M to the course", () => $"{Fixed(Gap, 2)} km"); Read("Radius `r`", () => $"{Fixed(rr, 2)} km"); Read("The course", () => Just ? "touches the circle" : Gap < rr ? "cuts the circle" : "misses the circle"); bool done = passed.Contains(round);
            if (round < 2)
            {
                Island(mx, my, Math.Sqrt(r2)); ax = px; ay = py; turning = aim.Visible = true; Mark(p, "P", px, py, P(px, py)); m.Name.Text = $"`M{P(mx, my)}`"; turn.Value = done ? Math.Round(sides[round] * Best * 2) / 2 : round == 0 ? 0 : sides[0] * Math.Round(Best);
                Message = done ? "" : round == 0 ? "Task 1. The ship P must pass the island M. Set the shortest safe course. Turn it to the side that you like." : "Task 2. Now find the shortest safe course on the other side of the island.";
            }
            else
            {
                Island(qx, qy, Math.Sqrt(qu * qu + qv * qv)); ax = qx + qu; ay = qy + qv; stepping = true; Mark(t, "T", ax, ay, P(qx + qu, qy + qv)); m.Name.Text = $"`M{P(qx, qy)}`"; up.Value = done ? -qu * Math.Sign(qv) : 0; across.Value = done ? Math.Abs(qv) : 4;
                Message = done ? "" : "Task 3. The ship lies exactly on the edge, at T. Set the gradient of a course that never enters the circle. Work it out from the gradient of MT.";
            }
            if (done) { sailed = 99; Message = round < 2 ? "This course is safe. Press Next task." : "All three courses are safe. Answer the questions, or turn the course and look again."; }
        }
        readonly int[] sides = { 0, 0 };

        protected override void Tick(double dt)
        {
            time += dt; plane.Fill(68, 58); Lean(Scene); island.At = new V3(cx, 0, cy); for (int i = 0; i < 8; i++) { double w = (i * 45 + 12) * Math.PI / 180; buoys[i].At = new V3(cx + rr * Math.Cos(w), 0.03 * Math.Sin(time * 2 + i), cy + rr * Math.Sin(w)); }
            if (!atSea) { if (ship.Visible) { ship.At = new V3(ax, 0.02 * Math.Sin(time * 1.8), ay); ship.Scale = Size; } return; }
            var ends = Across(plane, ax, ay, Dx, Dy); double Along((double x, double y) e) => (e.x - ax) * Dx + (e.y - ay) * Dy; farthest = ends.Length == 2 ? Math.Max(Along(ends[0]), Along(ends[1])) : 1; bool just = Just, cut = !just && Gap < rr;
            line.Points = stepping ? ends : new[] { (ax, ay), (ax + Dx * farthest, ay + Dy * farthest) }; line.Visible = true; line.Colour = just ? Green : cut ? Danger : Course;
            // From M straight to the course: the shortest way, at 90°.
            double foot = (cx - ax) * Dx + (cy - ay) * Dy, fx = ax + Dx * foot, fy = ay + Dy * foot, half = cut ? Math.Sqrt(rr * rr - Gap * Gap) : 0; radius.Visible = !stepping && Gap > 0.05; radius.To((cx, cy), (fx, fy)); corner.Visible = radius.Visible; corner.Points = Corner(fx, fy, cx - fx, cy - fy, -Dx, -Dy, 0.35);
            if (stepping) { radius.Visible = true; radius.To((cx, cy), (ax, ay)); corner.Visible = just; corner.Points = Corner(ax, ay, cx - ax, cy - ay, -Dx, -Dy, 0.35); }
            else { t.Visible = just; if (just) Mark(t, "T", fx, fy, kept.Contains(round) ? P(Contact.x, Contact.y) : null); }
            for (int i = 0; i < 2; i++) { double at = foot + (i == 0 ? -half : half); cuts[i].Visible = cut && Far(ax + Dx * at, ay + Dy * at, ax, ay) > 0.2; cuts[i].To(ax + Dx * at, ay + Dy * at); cuts[i].Name.Side = i == 0 ? 150 : 30; }
            double grip = Math.Min(farthest * 0.92, foot + rr + 0.9); plane.Put(aim, ax + Dx * grip, ay + Dy * grip);
            // The ship sails until it reaches the circle or the edge of the map.
            double stop = cut ? (stepping ? 0.6 : foot - half) : farthest - 0.5;
            if (sailing)
            {
                sailed = Math.Min(stop, sailed + dt * 2.6);
                if (sailed >= stop - 1e-9)
                {
                    sailing = false; if (cut) { crashed = true; Message = stepping ? "Stop! The ship is inside the danger circle. The angle between the course and the radius MT is not 90° yet." : "Stop! The ship enters the danger circle. This line cuts the circle in two points."; }
                    else if (!just) Message = $"Safe, but not the shortest course. The ship stays {Fixed(Gap - rr, 2)} km away from the circle. Turn closer.";
                    else if (round == 1 && Math.Sign(turn.Value) == sides[0]) Message = "This is the course from task 1. Turn to the other side of the island.";
                    else { passed.Add(round); if (round < 2) sides[round] = Math.Sign(turn.Value); Message = "The course touches the circle in one point only. It is a tangent. Record it."; }
                }
            }
            double shown = Math.Min(sailed, Math.Max(0, farthest - 0.5)); ship.Visible = true; ship.At = new V3(ax + Dx * shown, 0.02 * Math.Sin(time * 1.8), ay + Dy * shown); ship.Turn = new V3(crashed ? 6 : 0, -Way, crashed ? 7 : 0); ship.Scale = Size; circle.Alpha = crashed ? 0.4 + 0.15 * Math.Sin(time * 8) : 0.25;
        }

        protected override Cell[] Measure()
        {
            if (!atRounds) { Message = "Press Back to the ship first."; return null; }
            if (!passed.Contains(round)) { Message = "Set a safe course that is as short as possible, and press Sail first."; return null; }
            if (!Just || round < 2 && Math.Sign(turn.Value) != sides[round]) { Message = "Turn the course back to the tangent first."; return null; }
            if (!kept.Add(round)) { Message = "This course is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next task." : "All three are recorded. Look at the products, and compare the two lengths of PT."; var c = Contact;
            return new Cell[] { round + 1, $"`{P(c.x, c.y)}`", $"`{Mr}`", $"`{-1 / Mr}`", $"`{Mr * (-1 / Mr)}`", round < 2 ? $"`{AnalyticalTools.Root(Far2(px, py, c.x, c.y))}`" : "–" };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atRounds = false; set(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Tangent and radius", Marks = 1, Level = 1, Ask = "The course PT is a tangent to the circle at T, and M is the centre. Which reason shows that `M hat(T) P = 90°`?",
                Options = new[] { "tan `perp` radius", "line from centre to midpt of chord", "tans from same pt", "∠ in semi circle" }, Why = "A tangent is perpendicular to the radius at the point of contact.",
                Slips = { new Slip { Option = 1, Code = "chord-theorem", Help = "PT touches the circle in one point only, so it is not a chord." }, new Slip { Option = 2, Code = "equal-tangents", Help = "That reason shows that two tangents from P are equally long." } },
                Show = Look("Look at the corner between the radius MT and the course.", () => { Tangent(true); corner.Visible = false; }), Prove = Look("The corner at T is a right angle.", () => Tangent(true))
            });

            int a, b, u, v; Fraction g, c; do { (u, v) = new[] { (1, 2), (2, 1), (1, 3), (3, 1), (2, 3), (3, 2), (1, 4) }[Random.Next(7)]; u *= Random.Next(2) * 2 - 1; v *= Random.Next(2) * 2 - 1; a = Pick(-4, 4); b = Pick(-2, 3); g = new Fraction(-u, v); c = b + v - g * (a + u); }
            while (a == 0 || b == 0 || a == b || !c.IsWhole || c == 0 || !In(a + u, b + v) || !In(a - 3.6, b) || !In(a + 3.6, b) || b - Math.Sqrt(u * u + v * v) < -4.9 || b + Math.Sqrt(u * u + v * v) > 5.9 || a + u == 0 || b + v == 0); int e = a + u, f = b + v, k = u * u + v * v; var gr = new Fraction(v, u); string edge = $"{Side("x", a)} + {Side("y", b)} = {k}";
            void Touch(bool on) { Island(a, b, Math.Sqrt(k)); Mark(t, "T", e, f, P(e, f)); m.Name.Text = "`M`"; radius.To((a, b), (e, f)); radius.Visible = true; if (on) { line.Points = Across(plane, e, f, 1, g.Value); line.Colour = Green; line.Visible = true; corner.Points = Corner(e, f, a - e, b - f, 1, g.Value, 0.35); corner.Visible = true; } }
            Questions.Add(new Question
            {
                Concept = "Equation of a tangent", Marks = 4, Level = 2, Ask = $"The danger circle of another island is `{edge}`. A ship's course touches it at `T{P(e, f)}`. Determine the equation of the course in the form `y = mx + c`.",
                Reply = Reply.Equation(AnalyticalTools.Line(g, c), "y"), Working = () => new[] { $"The centre is `M{P(a, b)}`, so `m_MT = ({f} - {Sub(b)})/({e} - {Sub(a)}) = {gr}`", $"`m_(\"tangent\") = {g}` (tan `perp` radius)", $"`{f} = {Sub(g)} * {Sub(e)} + c`, so `c = {c}`", $"`{AnalyticalTools.Line(g, c)}`" },
                Show = Look("First find the gradient of the radius MT. The course is perpendicular to it.", () => Touch(false)), Prove = Look("The course touches the circle at T and is perpendicular to MT.", () => Touch(true))
            }.Known("used-radius-gradient", AnalyticalTools.Line(gr, f - gr * e), "That is the line MT. The course is perpendicular to it.").Known("only-turned-over", AnalyticalTools.Line(-g, f + g * e), "You turned the gradient over, but its sign must change too.").Known("only-sign", AnalyticalTools.Line(-gr, f + gr * e), "You changed the sign, but the gradient must be turned over too.").Known("sign-of-c", AnalyticalTools.Line(g, -c), "The gradient is right. Substitute T again to find `c`."));

            int R, M1, M2, P1, P2, q2; do { R = Pick(2, 3); M1 = Pick(-4, 4); M2 = Pick(-1, 2); P1 = Pick(-7, 7); P2 = Pick(-4, 5); q2 = (P1 - M1) * (P1 - M1) + (P2 - M2) * (P2 - M2); } while (M1 == 0 || M2 == 0 || q2 - R * R < 12 || q2 > 90 || IsSquare(q2 - R * R) || Surd(q2 - R * R).outside == 1 || IsSquare(q2) || !In(M1 + R, M2 + R) || !In(M1 - R, M2 - R) || P1 == P2); int l2 = q2 - R * R; string rim = $"{Side("x", M1)} + {Side("y", M2)} = {R * R}";
            void Both(bool all, bool names)
            {
                Island(M1, M2, R); ax = P1; ay = P2; m.Name.Text = "`M`"; Mark(p, "P", P1, P2, P(P1, P2)); ship.Visible = true; ship.Turn = new V3(0, -To, 0); double d = Math.Sqrt(q2), half = Math.Acos(R / d), way = Math.Atan2(P2 - M2, P1 - M1); (double x, double y) At(int w) => (M1 + R * Math.Cos(way + w * half), M2 + R * Math.Sin(way + w * half));
                var one = At(In(At(1).x, At(1).y) ? 1 : -1); var two = At(In(At(1).x, At(1).y) ? -1 : 1); line.To((P1, P2), one); line.Visible = radius.Visible = true; line.Colour = Green; radius.To((M1, M2), one); Mark(t, "T", one.x, one.y); other.Colour = Radius; other.To((M1, M2), (P1, P2)); other.Dashed = true; other.Visible = !all || names;
                if (all) { second.To((M1, M2), two); second.Visible = true; Mark(s, "S", two.x, two.y); other.Dashed = false; other.Colour = Green; other.To((P1, P2), two); other.Visible = true; }
                if (names) { corner.Points = Corner(one.x, one.y, M1 - one.x, M2 - one.y, P1 - one.x, P2 - one.y, 0.35); corner.Visible = true; }
            }
            Questions.Add(tangentLength = new Question
            {
                Concept = "Length of a tangent", Marks = 3, Level = 3, Unit = "km", Ask = $"A ship at `P{P(P1, P2)}` sails along a tangent to the circle `{rim}`. It touches the circle at T. Calculate the length of PT. Leave your answer in simplest surd form.",
                Reply = Reply.Exact(Exact.Root(l2), simplest: true), Working = () => new[] { $"`PM^2 = ({P1} - {Sub(M1)})^2 + ({P2} - {Sub(M2)})^2 = {q2}`", $"`PT^2 = PM^2 - MT^2 = {q2} - {R * R} = {l2}` (Pythagoras, tan `perp` radius)", $"`PT = {Exact.Root(l2)}`" },
                Show = Look("Look at the triangle PTM. Where is its right angle, and which side is the longest?", () => Both(false, false)), Prove = Look("PM is the longest side, because it lies opposite the right angle at T.", () => Both(false, true))
            }.Known("distance-to-centre", Exact.Root(q2), "That is the length of PM. Use Pythagoras in the triangle PTM.").Known("added-the-squares", Exact.Root(q2 + R * R), "PM is the longest side, so you must subtract.").Known("less-the-radius", $"{Exact.Root(q2)} - {R}", "That is the shortest way from P to the circle. The tangent goes past it."));
            // A learner's own wrong length still earns the marks that follow from it.
            Reply Mine(double times) => tangentLength.Closed && tangentLength.Got == 0 && !double.IsNaN(tangentLength.TypedValue) ? Reply.Rounded(tangentLength.TypedValue * times, 2) : null;
            Questions.Add(new Question
            {
                Concept = "Two tangents from one point", Marks = 1, Level = 1, Unit = "km", Ask = "The other tangent from P touches the circle at S. Write down the length of PS.", Reply = Reply.Exact(Exact.Root(l2), rounded: 2), Follow = () => Mine(1),
                Working = () => new[] { $"`PS = PT = {Exact.Root(l2)}` (tans from same pt)" }, Show = Look("Compare the two sides of the picture. What did your table say about the two courses?", () => Both(true, false)), Prove = Look("Tangents from the same point are equally long.", () => Both(true, false))
            }.Known("half", new Fraction(l2, 1) == 16 ? "2" : $"({Exact.Root(l2)})/2", "PS is a whole tangent, not a half of one."));
            var (o, i) = Surd(l2);
            Questions.Add(new Question
            {
                Concept = "Area of a kite", Marks = 3, Level = 3, Unit = "km²", Ask = "Calculate the area of the quadrilateral MTPS. Leave your answer in surd form.", Reply = Reply.Exact($"{R * o}sqrt({i})", rounded: 2), Follow = () => Mine(R),
                Working = () => new[] { "Triangles PTM and PSM are congruent, with right angles at T and S.", $"Area of triangle PTM `= 1/2 * MT * PT = 1/2 * {R} * {Exact.Root(l2)}`", $"Area of MTPS `= {R} * {Exact.Root(l2)} = {R * o}sqrt({i})` km²" },
                Show = Look("PM cuts the quadrilateral into two triangles. What do you know about them?", () => { Both(true, false); aim.Visible = false; }), Prove = Look("Each triangle has a right angle, with the radius and the tangent as its short sides.", () => Both(true, true))
            }.Known("one-triangle", $"({R * o}sqrt({i}))/2", "That is the area of one triangle. The quadrilateral has two of them."));
            Questions.Add(new Question
            {
                Concept = "One solution", Marks = 1, Level = 2, Ask = "A learner substitutes the equation of a straight course into the equation of the danger circle. The quadratic equation has two EQUAL roots. What does this say about the course?",
                Options = new[] { "It touches the circle in one point", "It cuts the circle in two points", "It misses the circle", "It goes through the centre" }, Why = "Each different root is the `x`-value of a common point. Equal roots mean one common point, so the line is a tangent.",
                Slips = { new Slip { Option = 1, Code = "two-roots", Help = "Two equal roots are one value of `x`. How many points is that?" }, new Slip { Option = 2, Code = "no-roots", Help = "Then there would be no real roots." } },
                Show = Look("This course has two common points with the circle, so its equation has two different roots. What happens to A and B if the roots become equal?", () => Common(false)), Prove = Look("A and B have come together in one point: the course touches the circle.", () => Common(true))
            });
        }
        static string Side(string x, int c) => c == 0 ? $"{x}^2" : $"({Shift(x, c)})^2";
        /// <summary>A course that cuts the circle in A and B, or the tangent parallel to it.</summary>
        void Common(bool touch)
        {
            double r = Math.Sqrt(r2), k = new Fraction(ty - my, tx - mx).Value, l = Math.Sqrt(1 + k * k), dx = 1 / l, dy = k / l, off = touch ? r : r * 0.45, half = Math.Sqrt(r * r - off * off), w = my > 1 ? 1 : -1, x = mx + w * dy * off, y = my - w * dx * off;
            Island(mx, my, r); m.Name.Text = "`M`"; line.Points = Across(plane, x, y, dx, dy); line.Colour = touch ? Green : Danger; line.Visible = true;
            if (touch) { Mark(t, "T", x, y); return; } for (int i = 0; i < 2; i++) { double s = i == 0 ? -half : half; cuts[i].Visible = true; cuts[i].To(x + dx * s, y + dy * s); cuts[i].Name.Side = i == 0 ? 160 : 20; }
        }
        /// <summary>The ship of task 1 on its tangent.</summary>
        void Tangent(bool on) { Island(mx, my, Math.Sqrt(r2)); ax = px; ay = py; Mark(p, "P", px, py); m.Name.Text = "`M`"; Mark(t, "T", tx, ty); line.To((px, py), (tx, ty)); line.Colour = Green; radius.To((mx, my), (tx, ty)); line.Visible = radius.Visible = ship.Visible = on; ship.Turn = new V3(0, -Math.Atan2(ty - py, tx - px) * 180 / Math.PI, 0); corner.Points = Corner(tx, ty, mx - tx, my - ty, px - tx, py - ty, 0.35); corner.Visible = on; }
    }
}
