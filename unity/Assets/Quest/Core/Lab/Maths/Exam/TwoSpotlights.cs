using System;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Two spotlights make two circles on a stage, and a line of tape touches both. From the midpoint of the tape follow the unknown centre, the gap
    /// between the circles, and how far one light must slide to touch the other circle from inside. A third light cuts the first circle.
    /// The plane lies on the floor, and 1 unit is 50 cm.
    /// </summary>
    public class TwoSpotlights : MathsProblem
    {
        const string Ink = "B45309", Large = "1D4ED8", Tape = "047857", Third = "BE185D", Cut = "0F172A";
        int a, b, p, q, side; Fraction times;                // M(a ; b) and P = M + (p ; q). The large radius is `times` the small one. side = -1: the tape passes between the centres, 1: it doesn't
        int ax, ay, bx, by;                                  // AB is the diameter of the third circle
        int r2 => p * p + q * q; double r => Math.Sqrt(r2); double R => times.Value * r;
        Fraction N => a + (1 - side * times) * r2 / p; Fraction Far1 => N.Value > a ? N - a : a - N; Fraction R2 => times * times * r2;
        Fraction Qx => N + side * times * p; Fraction Qy => b + side * times * q; Fraction Ex => (a + p + Qx) / 2; Fraction Ey => (b + q + Qy) / 2;
        Fraction Mpq => new Fraction(-p, q); Fraction Mnq => new Fraction(q, p);
        Fraction Cx => new Fraction(ax + bx, 2); Fraction Cy => new Fraction(ay + by, 2); int AB2 => (bx - ax) * (bx - ax) + (by - ay) * (by - ay); double R3 => Math.Sqrt(AB2) / 2;
        string Small => Centred(a, b, r2);

        Plane plane; double midX, midY, slid, shrunk, time; int play;                                                       // play: 0 nothing, 1 the light slides, 2 the circle shrinks
        Outline edge, big, third, tape, toP, toQ, sq1, sq2, centres, gap, diameter, cut; Spot m, n, pp, qq, e, sa, sb, sc, cut1, cut2; Prop lamp, lampN, lampC, rail, dancer; LabChoice view; LabSlider k; Question point, centre, space;

        public override string Id => "exam-analytical-two-circles";
        public override string Title => "Two spotlights";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "Two spotlights make two circles on a stage. Work out where the second light hangs, how much of the floor between the circles is dark, and how far a light must slide.";
        public override string[] Problem => new[]
        {
            $"Two spotlights shine straight down on the stage of a school hall in Makhanda, and make two circles on the floor. On a plan of the floor 1 unit is 50 cm. The small circle has centre M and equation `{Small}`. The large circle has centre `N(t ; {b})`.",
            $"A straight line of tape on the floor touches the small circle at `P{Point(a + p, b + q)}` and the large circle at Q. A dancer stands at `E{Point(Ex, Ey)}`, the midpoint of PQ.",
            "Both lights hang on one rail, straight above the line MN. They can slide along the rail."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P2, question 4", "NSC May/June 2023 P2, question 4", "NSC May/June 2026 P2, question 4" };
        public override string Model => "Each light shines straight down, so its light makes a circle. A light that shines at an angle makes a longer shape. The edge of a real circle of light is less sharp.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalExamStage"; double t = N.Value; var w = Window(); double wide = Math.Max(w.x1 - w.x0, 1.45 * (w.y1 - w.y0)); midX = (w.x0 + w.x1) / 2; midY = (w.y0 + w.y1) / 2;
            plane = new Plane(Scene, Math.Floor(midX - wide / 2), Math.Ceiling(midX + wide / 2), w.y0, w.y1, 1, 1, new V3(-midX, 0, -midY), true);
            big = plane.Circle(Large, t, b, R, "93C5FD"); edge = plane.Circle(Ink, a, b, r, "FBBF24"); third = plane.Circle(Third, Cx.Value, Cy.Value, R3, "F472B6"); big.Alpha = 0.5; edge.Alpha = 0.45; third.Alpha = 0.32;
            tape = plane.Line(Tape, Across(plane, Ex.Value, Ey.Value, q, -p)); tape.Pixels = 5; toP = plane.Line(Ink, (a, b), (a + p, b + q)); toQ = plane.Line(Large, (t, b), (Qx.Value, Qy.Value)); toP.Dashed = toQ.Dashed = true;
            sq1 = plane.Line(Ink, Corner(a + p, b + q, -p, -q, Ex.Value - a - p, Ey.Value - b - q, 0.5)); sq2 = plane.Line(Large, Corner(Qx.Value, Qy.Value, t - Qx.Value, b - Qy.Value, Ex.Value - Qx.Value, Ey.Value - Qy.Value, 0.5)); sq1.Pixels = sq2.Pixels = 2.5;
            int way = t > a ? 1 : -1; centres = plane.Line(Cut, (a, b), (t, b)); centres.Dashed = true; centres.Pixels = 2; gap = plane.Line("DC2626", (a + way * r, b), (t - way * R, b)); gap.Pixels = 6;
            diameter = plane.Line(Third, (ax, ay), (bx, by)); diameter.Dashed = true; double cx = Cx.Value, cy = Cy.Value, d = Far(a, b, cx, cy), along = (d * d + r2 - R3 * R3) / (2 * d), up = Math.Sqrt(r2 - along * along), ux = (cx - a) / d, uy = (cy - b) / d;
            var one = (x: a + along * ux - up * uy, y: b + along * uy + up * ux); var two = (x: a + along * ux + up * uy, y: b + along * uy - up * ux); cut = plane.Line(Cut, Across(plane, one.x, one.y, -uy, ux)); cut.Pixels = 4;
            double Out(double x, double y) => Math.Atan2(y, x) * 180 / Math.PI;
            m = plane.Spot(Ink, a, b, "M", Out(-p, -q)); n = plane.Spot(Large, t, b, "N", Out(t - Qx.Value, b - Qy.Value)); pp = plane.Spot(Ink, a + p, b + q, $"`P{Point(a + p, b + q)}`", Out(p, q)); qq = plane.Spot(Large, Qx.Value, Qy.Value, "Q", Out(Qx.Value - t, Qy.Value - b)); e = plane.Spot(Tape, Ex.Value, Ey.Value, $"`E{Point(Ex, Ey)}`", Out(p, q));
            sa = plane.Spot(Third, ax, ay, $"`A{Point(ax, ay)}`", Out(ax - bx, ay - by)); sb = plane.Spot(Third, bx, by, $"`B{Point(bx, by)}`", Out(bx - ax, by - ay)); sc = plane.Spot(Third, cx, cy, "C", Out(cx - a, cy - b)); cut1 = plane.Spot(Cut, one.x, one.y); cut2 = plane.Spot(Cut, two.x, two.y);

            rail = Scene.Add("AnalyticalExamRail", 0, 0, b - midY); lamp = Light(a, b, r); lampN = Light(t, b, R); lampC = Light(cx, cy, R3); dancer = Scene.Add("AnalyticalExamDancer", Ex.Value - midX, 0, Ey.Value - midY);
            view = Choice("view", "Look from", new[] { "The hall", "Straight above" });
            double reach = Math.Ceiling(Far1.Value + R - r + 1); k = Slider("k", "`k` of the small light", way > 0 ? -1 : -reach, way > 0 ? reach : 1, 0.25, 0, "units"); k.Visible = () => play == 3;
            Ask();
            Formula = () => third.Visible || !space.Closed ? $"`{Small}`" : $"`{Small}`{Apart}`{Centred(N, b, R2)}`";
            Hide(); Message = "Drag to look around. The plan lies on the floor of the stage.";
        }

        Prop Light(double x, double y, double radius) { var o = Scene.Add("AnalyticalExamSpotlight", x - midX, 0, y - midY); o["Light"].Scale = new V3(radius, 1, radius); return o; }

        /// <summary>The part of the floor with all three circles, and both places where the small light touches from inside.</summary>
        (double x0, double x1, double y0, double y1) Window()
        {
            double t = N.Value, cx = Cx.Value, cy = Cy.Value; return (Math.Floor(Math.Min(Math.Min(a - r, t - R), cx - R3) - 0.8), Math.Ceiling(Math.Max(Math.Max(a + r, t + R), cx + R3) + 0.8), Math.Floor(Math.Min(b - R, cy - R3) - 0.8), Math.Ceiling(Math.Max(b + R, cy + R3) + 0.8));
        }

        void Choose()
        {
            Fraction Many() => new[] { new Fraction(3, 2), 2, new Fraction(5, 2), 3, 4 }[Random.Next(5)];
            do { a = Random.Next(-9, 10); b = Random.Next(-6, 7); p = Random.Next(-4, 5); q = Random.Next(-4, 5); times = Many(); side = Random.Next(5) < 3 ? -1 : 1; } while (!Fits());
            do { ax = a + Random.Next(-9, 10); ay = b + Random.Next(-9, 10); bx = a + Random.Next(-9, 10); by = b + Random.Next(-9, 10); } while (!Crosses());
        }

        /// <summary>Whole coordinates, a radius that is a surd, and a part of the floor between the circles that is dark but not too wide.</summary>
        bool Fits()
        {
            if (a == 0 || b == 0 || p == 0 || q == 0 || IsSquare(r2) || r2 < 5 || !N.IsWhole || N == 0 || !Qx.IsWhole || !Qy.IsWhole || !Ex.IsWhole || !Ey.IsWhole) return false;
            double dark = Far1.Value - r - R; return dark > 0.7 && dark < 7 && R < 7.4 && Far1.Value + r + R < 25 && Math.Abs(N.Value) < 24 && Far(Ex.Value, Ey.Value, a + p, b + q) > 1.4 && Qx != 0 && a + p != 0 && b + q != 0;
        }

        /// <summary>A third circle that cuts the small one in two points that are easy to see, with small whole numbers in the line through them.</summary>
        bool Crosses()
        {
            if (ax >= bx || ay == by || (ax - a) * (ax - a) + (ay - b) * (ay - b) == r2 || (bx - a) * (bx - a) + (by - b) * (by - b) == r2) return false;
            double d = Far(a, b, Cx.Value, Cy.Value); if (R3 < 0.9 * r || R3 > 6 || d < Math.Abs(R3 - r) + 0.25 * r || d > R3 + r - 0.4 * r || d < 1.5) return false;
            var (u, v, w) = Whole(Radical(AB2 / 4.0)); if (u == 0 || v == 0 || w == 0 || Math.Abs(u) > 9 || Math.Abs(v) > 9 || Math.Abs(w) > 40) return false;
            var all = Window(); return all.y1 - all.y0 < 18.5 && all.x1 - all.x0 < 29 && Far(ax, ay, a, b) > 1.2 && Far(bx, by, a, b) > 1.2;
        }

        /// <summary>The line through the points where the small circle and a circle with centre C meet: the difference of the two equations.</summary>
        (Fraction u, Fraction v, Fraction w) Radical(double radius2) { var f3 = Cx * Cx + Cy * Cy - Near(radius2).Value; return (2 * a - 2 * Cx, 2 * b - 2 * Cy, f3 - (a * a + b * b - r2)); }
        static (long u, long v, long w) Whole((Fraction u, Fraction v, Fraction w) l)
        {
            long low = l.w.Low * 2; long u = (l.u * low).Top, v = (l.v * low).Top, w = (l.w * low).Top, g = Gcd(Gcd(u, v), w); if (u < 0 || u == 0 && v < 0) g = -g; return (u / g, v / g, w / g);
        }
        static string Written((Fraction, Fraction, Fraction) l) { var (u, v, w) = Whole(l); return $"{Sum((u, "x"), (v, "y"), (w, ""))} = 0"; }

        void Hide()
        {
            play = 0; time = slid = 0; shrunk = 1; plane.StepX = plane.StepY = 5; n.Name.Text = "N";
            foreach (var o in new Drawn[] { toP, toQ, sq1, sq2, centres, gap, cut, cut1, cut2, sc }) Off(o); ThirdOn(false); foreach (var o in new Drawn[] { big, tape, n, pp, qq, e }) On(o); lampN.Visible = true;
        }
        static void On(Drawn o) { o.Visible = true; if (o is Spot s && s.Name != null) s.Name.Visible = true; }
        static void Off(Drawn o) { o.Visible = false; if (o is Spot s && s.Name != null) s.Name.Visible = false; }
        void ThirdOn(bool on) { foreach (var o in new Drawn[] { third, diameter, sa, sb }) if (on) On(o); else Off(o); lampC.Visible = on; }
        void NoTape() { Off(tape); Off(pp); Off(qq); Off(e); }
        Action Look(string say, Action also = null) => () => { Hide(); view.Index = 1; also?.Invoke(); Message = say; };
        void Fine() { plane.StepX = plane.StepY = 1; }
        void Last() { NoTape(); Off(big); Off(n); lampN.Visible = false; ThirdOn(true); }

        protected override void Pose(double dt)
        {
            time += dt; double inside = R - r, t = N.Value; int way = t > a ? 1 : -1;
            if (play == 1) { double first = t - a - way * inside, then = t - a + way * inside, s = time < 2 ? Ease(time / 1.6) * first : first + Ease((time - 2) / 1.4) * (then - first); slid = s; }
            if (play == 2) shrunk = 1 - 0.45 * Ease(time / 2);
            if (play == 3) slid = k.Value;
            edge.Points = Plane.Round(a + slid, b, r * shrunk); m.To(a + slid, b); lamp.At = new V3(a + slid - midX, 0, b - midY); lamp["Light"].Scale = new V3(r * shrunk, 1, r * shrunk);
            bool above = view.Index == 1; rail.Visible = !above; dancer.Visible = !above && e.Visible; foreach (var o in new[] { lamp, lampN, lampC }) o["Lamp"].Visible = o["Light"].Visible = !above;
            plane.Fill(56, 60);
            if (!above) { Scene.Pitch = 34; Scene.Yaw = -14; Scene.Distance *= 1.12; Scene.Target += new V3(0, 3, 0); }
        }
        static double Ease(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        /// <summary>k surd(m), for example 8sqrt(5).</summary>
        string Surds(Fraction count) { var (o, i) = Surd(r2); var k = count * o; return k.Top == 0 ? "0" : k == 1 ? $"sqrt({i})" : $"{k}sqrt({i})"; }
        string Less(Fraction whole, Fraction count) { var (o, i) = Surd(r2); return Sum((whole, ""), (count * o, $"sqrt({i})")); }

        void Ask()
        {
            Fraction t = N, px = a + p, py = b + q; int way = t.Value > a ? 1 : -1; string rs = Surds(1), Rs = Surds(times); double wideT = Far1.Value;
            Questions.Add(point = new Question
            {
                Number = "1.1", Concept = "The other end from the midpoint", Marks = 3, Level = 2, Ask = "Determine the coordinates of Q.",
                Reply = Reply.Point(Qx, Qy),
                Working = () => new[] { $"`({px} + x_Q)/2 = {Ex}` and `({py} + y_Q)/2 = {Ey}`", $"`x_Q = {Qx}` and `y_Q = {Qy}`", $"`Q{Point(Qx, Qy)}`" },
                Show = Look("E is halfway between P and Q. How far is it from P to E, across and up or down?"), Prove = Look("From E to Q is the same step as from P to E.", Fine)
            }.Known("midpoint-of-pe", Point((px + Ex) / 2, (py + Ey) / 2), "That is the midpoint of PE. E is already the midpoint, and Q is one of the ends.").Known("only-the-step", Point(Ex - px, Ey - py), "That is the step from P to E. Now take the same step from E.")
             .Known("wrong-way", Point(2 * px - Ex, 2 * py - Ey), "That point is on the other side of P. E must lie between P and Q."));

            Questions.Add(centre = new Question
            {
                Number = "1.2", Concept = "The centre from a common tangent", Marks = 4, Level = 3, Ask = "Calculate the value of `t`, the `x`-coordinate of N. Show all your working on paper.",
                Reply = Reply.Exact(t), Follow = () => WrongPoint(point) is (int, int) w ? Reply.Exact(w.x + (b - w.y) / Mnq) : null,
                Working = () => new[] { $"`m_PE = ({Ey} - {Sub(py)})/({Ex} - {Sub(px)}) = {Mpq}`", $"`m_NQ = {Mnq}` (tan `perp` radius)", $"`({b} - {Sub(Qy)})/(t - {Sub(Qx)}) = {Mnq}`", $"`t = {t}`" },
                Show = Look("The tape is a tangent to the large circle too. What do you know about the tape and the radius NQ?", () => On(toQ)), Prove = Look($"NQ is perpendicular to the tape, and MP too. The light hangs above `N{Point(t, b)}`.", () => { Fine(); On(toQ); On(sq2); On(toP); On(sq1); n.Name.Text = $"`N{Point(t, b)}`"; })
            }.Known("used-tape-gradient", (Qx + (b - Qy) / Mpq).ToString(), "You used the gradient of the tape for NQ. The radius NQ is perpendicular to the tape.").Known("only-the-sign", (Qx - (b - Qy) / Mpq).ToString(), "Turn the gradient upside down AND change its sign.")
             .Known("sign-of-gradient", (Qx - (b - Qy) / Mnq).ToString(), "Check the sign: the product of the two gradients must be `-1`.").Known("on-the-tape", (Ex + (b - Ey) / Mpq).ToString(), "That is where the tape crosses the line MN. N is the centre of the large circle."));

            Questions.Add(space = new Question
            {
                Number = "1.3", Concept = "The gap between two circles", Marks = 3, Level = 2, Unit = "units", Ask = "The floor between the two circles is dark. Calculate the shortest distance between the circles. Leave your answer in surd form, or round it to two decimals.",
                Reply = Reply.Exact(Less(Far1, -(1 + times)), rounded: 2), Follow = OwnGap,
                Working = () => new[] { $"`NQ = sqrt(({t} - {Sub(Qx)})^2 + ({b} - {Sub(Qy)})^2) = {Rs}`, and `MP = {rs}`", $"`MN = {Far1}`", $"Shortest distance: `{Far1} - {rs} - {Rs} = {Less(Far1, -(1 + times))} ~= {Fixed(wideT - r - R, 2)}`" },
                Show = Look("Walk along the line from M to N. Which parts of the way are in the light?", () => { Off(e); On(centres); }), Prove = Look("The red part is the shortest way between the circles. It lies on the line of centres.", () => { Fine(); Off(e); On(centres); On(gap); })
            }.Known("centres", Far1.ToString(), "That is the distance between the centres. Take away the parts that are inside the circles.").Known("only-large", Less(Far1, -times), "Take away the radius of the small circle too.").Known("only-small", Less(Far1, -1), "Take away the radius of the large circle too.")
             .Known("both-radii", Less(0, 1 + times), "That is the sum of the two radii. How far apart are the centres?").Known("radius-squared", (Far1 - r2 - R2).ToString(), "The number in the equation of a circle is `r^2`. Take its square root."));

            Fraction step = t - a; string low = Less(step, -(times - 1)), high = Less(step, times - 1); var both = Reply.Values($"k = {low} or k = {high}", 2); both.Hint = "k = … or k = …";
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "One circle touches another from inside", Marks = 3, Level = 3, Uses = new[] { "k" },
                Ask = "The small light slides `k` units along the rail, until its circle touches the large circle from inside. `k` is positive to the right, and negative to the left. Calculate the possible values of `k`. Leave your answers in surd form, or round them to two decimals.",
                Reply = both, Follow = OwnSlide,
                Working = () => new[] { $"The circles touch from inside when the distance between the centres is `{Rs} - {rs} = {Surds(times - 1)}`.", $"`k = {step} - {Surds(times - 1)}` or `k = {step} + {Surds(times - 1)}`", $"`k ~= {Fixed(step.Value - R + r, 2)}` or `k ~= {Fixed(step.Value + R - r, 2)}`" },
                Show = Look("Move the slider `k`. How far apart are the centres when the small circle touches the large one from inside? Give the exact values.", () => { NoTape(); play = 3; k.Set(0); }),
                Prove = Look("The distance between the centres is the difference of the radii. That happens on both sides of N.", () => { NoTape(); play = 1; })
            }.Known("from-outside", $"k = {Less(step, -(1 + times))} or k = {Less(step, 1 + times)}", "Then the circles touch from outside. When the small circle is inside, how far is its centre from N?")
             .Known("place-not-slide", $"k = {Less(t, -(times - 1))} or k = {Less(t, times - 1)}", "Those are the `x`-coordinates of the new centre. How far did the light slide from M?").Known("to-the-centre", $"k = {step}", "Then the two centres are at the same place, and the circles don't touch.")
             .Known("radius-of-large", $"k = {Less(step, -times)} or k = {Less(step, times)}", "Then the centre of the small circle lies on the large circle. Think of its radius too."));

            var line = Radical(AB2 / 4.0); Fraction f = a * a + b * b - r2, f3 = Cx * Cx + Cy * Cy - new Fraction(AB2, 4);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Line through the points where two circles cut", Marks = 6, Level = 4,
                Ask = $"The small light is in its first place again, with the equation `{Small}`. The large light is switched off, and a third light is switched on. AB is a diameter of the third circle, with `A{Point(ax, ay)}` and `B{Point(bx, by)}`. The third circle cuts the small circle at two points. Determine the equation of the straight line through these two points.",
                Reply = Reply.Equation(Written(line)),
                Working = () => new[]
                {
                    $"The centre of the third circle is the midpoint of AB: `C{Point(Cx, Cy)}`", $"`AB = sqrt(({bx} - {Sub(ax)})^2 + ({by} - {Sub(ay)})^2) = {Exact.Root((long)AB2)}`, so `r^2 = {AB2}/4{(AB2 % 4 == 0 ? $" = {AB2 / 4}" : AB2 % 2 == 0 ? $" = {new Fraction(AB2, 4)}" : "")}`", $"Third circle: `{Centred(Cx, Cy, new Fraction(AB2, 4))}`, so `{Expanded(Cx, Cy, new Fraction(AB2, 4))}`",
                    $"Small circle: `{Expanded(a, b, r2)}`", $"At both points the two left sides are equal: `{Expanded(a, b, r2).Replace(" = 0", "")} = {Expanded(Cx, Cy, new Fraction(AB2, 4)).Replace(" = 0", "")}`", $"`{Written(line)}`"
                },
                Show = Look("The coordinates of both points make both equations true. First find the equation of the third circle.", () => { Last(); }), Prove = Look("Your line goes through both points where the circles cut.", () => { Last(); Fine(); On(cut); On(cut1); On(cut2); })
            }.Known("diameter-as-radius", Written(Radical(AB2)), "You used AB as the radius of the third circle. AB is its diameter.").Known("half-of-square", Written(Radical(AB2 / 2.0)), "Half of the diameter is the radius. So `r^2` is a quarter of `AB^2`.")
             .Known("line-of-centres", Line(a, b, Cx, Cy), "That line goes through the two centres. You need the line through the points where the circles cut.").Known("diameter-ab", Line(ax, ay, bx, by), "That is the line AB. You need the line through the points where the circles cut."));

            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A constant added to the equation of a circle", Marks = 1, Level = 2, Ask = $"The operator changes the small light. The equation of its circle is now `{Small.Split('=')[0].Trim()} + w = {r2}`, with `0 < w < {r2}`. What has happened to the circle?",
                Options = new[] { "It is smaller, and its centre is still M", "It is larger, and its centre is still M", "It has the same size, and has moved up", "It has the same size, and has moved to the right" },
                Why = $"Now `{Small.Split('=')[0].Trim()} = {r2} - w`. The number on the right is `r^2`, and it is smaller than {r2}.",
                Slips = { new Slip { Option = 1, Code = "larger", Help = "Take `w` to the right side first. What is `r^2` now?" }, new Slip { Option = 2, Code = "moved-up", Help = "The brackets give the centre, and they are the same." }, new Slip { Option = 3, Code = "moved-right", Help = "The brackets give the centre, and they are the same." } },
                Show = Look("Write the equation so that only the two squares are on the left.", NoTape), Prove = Look($"The radius is now `sqrt({r2} - w)`, so the circle is smaller.", () => { NoTape(); play = 2; })
            });
        }

        /// <summary>The gap and the slide that follow from the learner's own Q and t.</summary>
        (double far, double radius)? Own()
        {
            if (!point.Missed && !centre.Missed) return null; double x = Qx.Value, y = Qy.Value, t = N.Value; if (WrongPoint(point) is (int, int) w) { x = w.x; y = w.y; } if (centre.Missed) t = centre.TypedValue;
            return double.IsNaN(t) || Math.Abs(t) > 1000 ? ((double, double)?)null : (t - a, Far(t, b, x, y));
        }
        Reply OwnGap() => Own() is (double, double) o && Math.Abs(o.far) - o.radius - r > 0 ? Reply.Rounded(Math.Abs(o.far) - o.radius - r) : null;
        Reply OwnSlide() => Own() is (double, double) o && o.radius > r ? Reply.Values($"k = {Num(o.far - o.radius + r, 6)} or k = {Num(o.far + o.radius - r, 6)}", 2) : null;
    }
}
