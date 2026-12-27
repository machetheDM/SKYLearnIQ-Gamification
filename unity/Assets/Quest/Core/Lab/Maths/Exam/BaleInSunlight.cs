using System;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A round bale of hay on level ground in the evening sun. The ground and the last ray of sunlight are two tangents from the end of the shadow, so
    /// they make a kite with two radii. The plane stands upright. The bale always has the same size in the scene, and the unit changes.
    /// </summary>
    public class BaleInSunlight : MathsProblem
    {
        const string Ink = "1D4ED8", Radius = "B45309", Ray = "BE123C", Ground = "047857", Bird = "7C3AED"; const double Size = 3;
        int a, b, r, u, v, side, ns, roll;                   // M(a ; b); S = M + (side·u ; v); P lies on the side `side` of the bale; the bird is ns units from S; the bale rolls by roll
        Fraction Long => new Fraction(r * (r + v), u);       // PS = PR, because tan(half the angle at P) = u/(r + v)
        int G => b - r; int Sx => a + side * u; int Sy => b + v; Fraction Px => a + side * Long; Fraction M1 => new Fraction(side * v, u); Fraction M2 => new Fraction(-side * u, v); Fraction C => Sy - M2 * Sx;
        double Angle => Math.Atan2(u, v) * 180 / Math.PI; string Edge => Centred(a, b, r * r); string RayLine => Line(M2, C); int Gap => Math.Abs(a + roll) - r;
        int Cm => r == 5 ? 15 : r == 10 ? 8 : r == 13 ? 6 : 5; double Unit => Size / r;

        Plane plane; (double x0, double x1, double y0, double y1) near, wide; double mid, time; bool rolling;
        Outline edge, ground, ray, toS, toR, kite, bird, wing, sq1, sq2, angle, room, start; Spot m, s, rr, p, n; Prop bale, shade, sun, swallow; LabChoice view; Question centre, floor, line, around;

        public override string Id => "exam-analytical-tangent-length";
        public override string Title => "A bale in the evening sun";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "The evening sun shines on a round bale of hay. The ground and the last ray of sunlight touch the same circle. Use these two tangents to find lengths, areas and the angle of the sun.";
        public override string[] Problem => new[]
        {
            $"A round bale of hay lies on level ground on a farm near Bethlehem. We look at its round end. Axes are drawn on a photo of the bale, and 1 unit is {Cm} cm. The edge of the bale is the circle with centre M and equation `{Edge}`.",
            $"The bale touches the ground at R. The ground is parallel to the `x`-axis. The sun is low, and the bale makes a shadow. The last ray of sunlight that passes the bale touches it at `S{Point(Sx, Sy)}` and meets the ground at P, the end of the shadow.",
            $"MS is produced to N, where a swallow flies. `NS = {ns}` units."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P2, question 4", "NSC November 2025 P2, question 4" };
        public override string Model => "The end of the bale is a perfect circle, and the ground is level. The sun is drawn much too near and too small. It is so far away that its rays are almost parallel.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`m = tan theta`", "`y - y_1 = m(x - x_1)`", "`\"area\" tri ABC = 1/2 ab * sin C`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalExamField"; double px = Px.Value, nx = Sx + side * u * (double)ns / r, ny = Sy + v * (double)ns / r, dx = -side * v / (double)r, dy = u / (double)r;      // the ray goes up from P in the direction (dx ; dy)
            near = Frame(Math.Min(Math.Min(Math.Min(px, nx), a - r), 0), Math.Max(Math.Max(Math.Max(px, nx), a + r), 0), G - 0.28 * r, Math.Max(ny + 0.35 * r, 0.6)); wide = Frame(Math.Min(near.x0, a + roll - 1.1 * r), Math.Max(near.x1, a + roll + 1.1 * r), near.y0, near.y1); mid = (near.x0 + near.x1) / 2;
            plane = new Plane(Scene, near.x0, near.x1, near.y0, near.y1, Unit, Unit, new V3(-mid * Unit, -G * Unit, 0)) { BoardAlpha = 0.4 };
            shade = Scene.Add("AnalyticalExamShade"); bale = Scene.Add("AnalyticalExamBale"); bale.Scale = Size; swallow = Scene.Add("AnalyticalExamSwallow"); swallow.At = At(nx, ny, 0.3); sun = Scene.Add("AnalyticalExamSun");
            shade.At = At(Math.Min(a, px), G, 0); shade["Shade"].Scale = new V3(Math.Abs(px - a) * Unit, 1, 1);
            // The ray comes from the edge of the picture, and the sun is there.
            var ends = Across(plane, px, G, dx, dy); var far = Far(ends[0].x, ends[0].y, px, G) > Far(ends[1].x, ends[1].y, px, G) ? ends[0] : ends[1]; sun.At = At(far.x + dx * 0.25 * r, far.y + dy * 0.25 * r, 0.5); sun.Scale = 0.65;

            kite = plane.Polygon(Ink, "93C5FD", (px, G), (Sx, Sy), (a, b), (a, G)); kite.Alpha = 0.5; kite.Pixels = 2; wing = plane.Polygon(Bird, "C4B5FD", (nx, ny), (px, G), (Sx, Sy)); wing.Alpha = 0.5; wing.Pixels = 2;
            ground = plane.Line(Ground); ray = plane.Line(Ray, (px, G), far); ground.Pixels = ray.Pixels = 4; edge = plane.Circle(Ink, a, b, r); edge.Pixels = 4; start = plane.Circle(Ink, a, b, r); start.Dashed = true; start.Pixels = 2;
            toS = plane.Line(Radius, (a, b), (Sx, Sy)); toR = plane.Line(Radius, (a, b), (a, G)); bird = plane.Line(Bird, (Sx, Sy), (nx, ny)); toS.Dashed = toR.Dashed = bird.Dashed = true;
            sq1 = plane.Line(Radius, Corner(Sx, Sy, a - Sx, b - Sy, px - Sx, G - Sy, 0.13 * r)); sq2 = plane.Line(Radius, Corner(a, G, 0, 1, px - a, 0, 0.13 * r)); sq1.Pixels = sq2.Pixels = 2.5; room = plane.Line(Ground); room.Pixels = 5;
            double turn = side < 0 ? 0 : 180 - Angle; angle = plane.Line(Ray, Plane.Round(px, G, 0.5 * r, turn, turn + Angle)); double Out(double x, double y) => Math.Atan2(y, x) * 180 / Math.PI;
            m = plane.Spot(Ink, a, b, "M", side < 0 ? 0 : 180); s = plane.Spot(Ray, Sx, Sy, $"`S{Point(Sx, Sy)}`", side < 0 ? 165 : 15); rr = plane.Spot(Ground, a, G, "R", 270); p = plane.Spot(Ray, px, G, "P", 270); n = plane.Spot(Bird, nx, ny, "N", Out(side * u, v));
            view = Choice("view", "Look from", new[] { "The field", "The front" });
            Ask();
            Formula = () => line.Closed ? $"`{Edge}`{Apart}`{RayLine}`" : $"`{Edge}`";
            Hide(); Message = "Drag to look around. The shadow of the bale lies between R and P.";
        }

        V3 At(double x, double y, double back) => new V3((x - mid) * Unit, (y - G) * Unit, back);

        (double, double, double, double) Frame(double x0, double x1, double y0, double y1)
        {
            x0 -= 0.35 * r; x1 += 0.35 * r; double more = Math.Max(0, 1.4 * (y1 - y0) - (x1 - x0)) / 2; return (x0 - more, x1 + more, y0, y1);
        }

        void Choose()
        {
            // The radius with a right-angled triangle of whole numbers, so that S has whole coordinates.
            var shapes = new[] { (5, 4, 3), (5, 3, 4), (10, 8, 6), (10, 6, 8), (13, 12, 5), (15, 12, 9) };
            do { (r, u, v) = shapes[Random.Next(shapes.Length)]; a = Random.Next(-22, 23); b = Random.Next(-9, 20); side = Random.Next(2) * 2 - 1; ns = Random.Next(2, 20); roll = (Random.Next(2) * 2 - 1) * Random.Next(2, 34); } while (!Fits());
        }

        /// <summary>Both axes in or near the picture, a simple line, and a bale that lies clear of the y-axis after it has rolled.</summary>
        bool Fits()
        {
            double px = Px.Value, left = Math.Min(px, a - r), right = Math.Max(px, a + r); if (a == 0 || b == 0 || G == 0 || Sx == 0 || Sy == 0 || Px == 0 || C == 0 || C.Low > 4) return false;
            if (left > 0.5 * r || right < -0.5 * r || G > 0.12 * r || b + r < 0.2 * r || Math.Abs(px) < 0.3 * r || Math.Abs(a) < 0.25 * r) return false;
            if (ns < 0.5 * r || ns > 1.3 * r || ns == r || new Fraction(ns, 2 * r).Low > 10 && r != 13) return false;
            return roll != 0 && Math.Abs(roll) >= 0.3 * r && Math.Abs(roll) <= 2.4 * r && Gap >= 1 && Gap <= 1.3 * r;
        }

        void Hide()
        {
            rolling = false; time = 0; plane.Window(near.x0, near.x1, near.y0, near.y1); foreach (var o in new Drawn[] { kite, wing, toS, toR, bird, sq1, sq2, angle, room, start }) Show(o, false); foreach (var o in new Drawn[] { s, rr, p, n, ray }) Show(o, true); swallow.Visible = sun.Visible = shade.Visible = true;
        }
        static void Show(Drawn o, bool on) { o.Visible = on; if (o is Spot q && q.Name != null) q.Name.Visible = on; }
        Action Look(string say, params Drawn[] also) => () => { Hide(); view.Index = 1; foreach (var o in also) Show(o, true); Message = say; };
        /// <summary>Only the bale, the ground and the y-axis, in a picture that has room for the bale to roll.</summary>
        void Rolls(bool go) { foreach (var o in new Drawn[] { s, rr, p, n, ray }) Show(o, false); swallow.Visible = sun.Visible = shade.Visible = false; plane.Window(wide.x0, wide.x1, wide.y0, wide.y1); rolling = go; Show(start, go); }

        protected override void Pose(double dt)
        {
            time += dt; double x = rolling ? Math.Max(0, Math.Min(1, (time - 0.3) / 2.2)) : 0, at = a + roll * x * x * (3 - 2 * x); bale.At = At(at, b, 0.02); bale.Turn = new V3(0, 0, -(at - a) / r * 180 / Math.PI); edge.Points = Plane.Round(at, b, r); m.To(at, b);
            ground.To((plane.X0, G), (plane.X1, G)); double way = Math.Sign(a + roll) * Gap; room.To((0, b), (way, b)); if (rolling) room.Visible = x >= 1;
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 11; Scene.Yaw = side < 0 ? 22 : -22; Scene.Distance *= 1.06; }
        }

        void Ask()
        {
            string per = (2 * Long + 2 * r).ToString(); bool leftOf = side < 0; string px = Px.ToString();
            Questions.Add(centre = new Question
            {
                Number = "1.1", Concept = "Centre from the equation", Marks = 2, Level = 1, Ask = "Write down the coordinates of M.",
                Reply = Reply.Point(a, b), Working = () => new[] { $"`M{Point(a, b)}`" },
                Show = Look("Compare the equation with `(x - a)^2 + (y - b)^2 = r^2`."), Prove = Look("Read the coordinates of the middle of the bale on the axes.")
            }.Known("centre-signs", Point(-a, -b), "In `(x - a)^2` the centre has the opposite sign of the number in the bracket.").Known("swapped", Point(b, a), "Write the `x`-coordinate first."));

            Questions.Add(floor = new Question
            {
                Number = "1.2", Concept = "Equation of a horizontal tangent", Marks = 2, Level = 2, Ask = "Determine the equation of PR, the line of the ground.",
                Reply = Reply.Equation($"y = {G}"), Follow = () => WrongPoint(centre) is (int, int) w ? Reply.Equation($"y = {w.y - r}") : null,
                Working = () => new[] { $"R is straight below M: `y_R = {b} - {r} = {G}`", $"PR is parallel to the `x`-axis: `y = {G}`" },
                Show = Look("R is straight below M, on the circle. How far is it from M to R?", toR), Prove = Look("Every point of the ground has the same `y`-coordinate.", toR, sq2)
            }.Known("vertical", $"x = {G}", "`x = ` a number is a vertical line. The ground is parallel to the `x`-axis.").Known("through-centre", $"y = {b}", "That line goes through M. The ground is one radius lower.").Known("top", $"y = {b + r}", "That is the tangent at the top of the bale. The ground is below it.")
             .Known("radius-squared", $"y = {b - r * r}", $"The radius is `sqrt({r * r}) = {r}`.").Known("through-r", $"x = {a}", "That is the line MR. The ground is perpendicular to it."));

            Questions.Add(line = new Question
            {
                Number = "1.3", Concept = "Equation of a sloping tangent", Marks = 4, Level = 2, Ask = "Determine the equation of the ray PS in the form `y = mx + c`.",
                Reply = Reply.Equation(RayLine, "y"), Follow = OwnRay,
                Working = () => new[] { $"`m_MS = ({Sy} - {Sub(b)})/({Sx} - {Sub(a)}) = {M1}`", $"`m_PS = {M2}` (tan `perp` radius)", $"`{Sy} = {M2}{(Sx < 0 ? Sub(Sx) : $"({Sx})")} + c`, so `c = {C}`", $"`{RayLine}`" },
                Show = Look("The ray is a tangent at S. How do you get its gradient from the radius MS?", toS), Prove = Look("The radius to the point of contact is perpendicular to the ray.", toS, sq1)
            }.Known("used-radius-gradient", Line(M1, Sy - M1 * Sx), "That is the line MS. The ray is perpendicular to it.").Known("sign-of-gradient", Line(-M2, Sy + M2 * Sx), "Check the sign of the gradient. Does the ray go up or down from left to right?")
             .Known("only-the-sign", Line(-M1, Sy + M1 * Sx), "Turn the gradient upside down AND change its sign.").Known("used-centre", Line(M2, b - M2 * a), "That line goes through M. Substitute the coordinates of S.").Known("sign-of-c", Line(M2, -C), "The gradient is right. Substitute S again to find `c`."));

            Questions.Add(around = new Question
            {
                Number = "1.4", Concept = "Perimeter of a kite with two tangents", Marks = 5, Level = 3, Unit = "units", Ask = "Calculate the perimeter of the quadrilateral PSMR.",
                Reply = Reply.Exact(per), Follow = OwnPerimeter,
                Working = () => new[] { $"At P: `{G} = {Sum((M2, "x"), (C, ""))}`, so `x_P = {px}`", $"`PR = {(leftOf ? $"{a} - {Sub(Px)}" : $"{px} - {Sub(a)}")} = {Long}`", $"`PS = PR = {Long}` (tans from same pt)", $"`MS = MR = {r}` (radii)", $"Perimeter `= 2({Long}) + 2({r}) = {per}` units" },
                Show = Look("P lies on the ground and on the ray, so it is on both lines. Which sides of PSMR are equal?", kite), Prove = Look("PSMR is a kite: the two tangents from P are equal, and so are the two radii.", kite, sq1, sq2)
            }.Known("half", (Long + r).ToString(), "That is half of the way around. PSMR has four sides.").Known("only-tangents", (2 * Long).ToString(), "Add the two radii MS and MR too.").Known("area", (Long * r).ToString(), "That is the area. The perimeter is the sum of the four sides.").Known("triangle", (Long + 2 * r).ToString(), "Both tangents, PS and PR, are sides of PSMR."));

            var ratio = new Fraction(ns, 2 * r);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Ratio of two areas", Marks = 2, Level = 3, Ask = "NP is drawn. Calculate the ratio `(\"area of triangle NPS\")/(\"area of quadrilateral PSMR\")`. Give your answer as a fraction.",
                Reply = Reply.Exact(ratio),
                Working = () => new[] { $"`(1/2 * NS * PS)/(1/2 * MS * PS + 1/2 * MR * PR) = (1/2 * {ns} * {Long})/(2 * 1/2 * {r} * {Long})`", $"`= {ns}/{2 * r}{(ratio.Low < 2 * r ? $" = {ratio}" : "")}`" },
                Show = Look("The triangle and the kite both have right angles at S. Which side do they share?", kite, wing, bird), Prove = Look("PM cuts the kite into two congruent triangles. Each has the height PS, like the triangle NPS.", kite, wing, bird, sq1, sq2)
            }.Known("half-the-kite", new Fraction(ns, r).ToString(), "That compares the triangle NPS with the triangle PSM. The kite is twice as large.").Known("upside-down", new Fraction(2 * r, ns).ToString(), "Your ratio is upside down. The area of the triangle comes first.").Known("no-half", new Fraction(ns, 4 * r).ToString(), "Each of the three triangles has `1/2` in its area. Did you use it for all of them?"));

            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Angle between two tangents", Marks = 4, Level = 3, Unit = "°", Ask = "Calculate the size of `S hat(P) R`, the angle of the sun above the horizon. Round your answer to two decimals.",
                Reply = Reply.Rounded(Angle, 2), Follow = () => Typed(line) is (double, double) t && line.Missed && Math.Abs(t.Item1) > 1e-6 ? Reply.Rounded(Math.Atan(Math.Abs(t.Item1)) * 180 / Math.PI, 2) : null,
                Working = () => leftOf ? new[] { $"`tan theta = m_PS = {M2}`", $"`theta = {Fixed(Angle, 2)}°`", "PR is parallel to the `x`-axis, so `S hat(P) R = theta`", $"`S hat(P) R = {Fixed(Angle, 2)}°`" }
                    : new[] { $"`tan theta = m_PS = {M2}`", $"`theta = 180° - {Fixed(Angle, 2)}° = {Fixed(180 - Angle, 2)}°`", "PR is parallel to the `x`-axis, so `S hat(P) R = 180° - theta`", $"`S hat(P) R = {Fixed(Angle, 2)}°`" },
                Show = Look("One of the two tangents is horizontal. What does the gradient of the other one tell you?", angle), Prove = Look("The angle of inclination of the ray gives the angle at P. You can also use `tan` in the triangle PMS, and double the angle.", angle, toS, toR, sq1, sq2)
            }.Known("inclination", Fixed(180 - Angle, 2), "That is the angle on the other side of the ray. Is the angle at P acute or obtuse?").Known("half-angle", Fixed(Angle / 2, 2), "That is the angle between PM and one of the tangents. PM bisects the angle at P.")
             .Known("other-angle", Fixed(90 - Angle, 2), "That is the angle between the ray and a vertical line. The ground is horizontal.").Known("radians", Fixed(Angle * Math.PI / 180, 2), "Your calculator works in radians. Change it to degrees."));

            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Distance from a circle to an axis", Marks = 1, Level = 2, Unit = "units", Ask = $"Children roll the bale {Math.Abs(roll)} units along the ground, to the {(roll > 0 ? "right" : "left")}. Write down the shortest distance between its circle and the `y`-axis now.",
                Reply = Reply.Exact(Gap), Follow = () => WrongPoint(centre) is (int, int) w && Math.Abs(w.x + roll) > r ? Reply.Exact(Math.Abs(w.x + roll) - r) : null,
                Working = () => new[] { $"New centre: `({a + roll} ; {b})`. Shortest distance `= {Math.Abs(a + roll)} - {r} = {Gap}`" },
                Show = () => { Look("Where is the centre after the bale has rolled? How much of the way to the y-axis is inside the circle?")(); Rolls(false); }, Prove = () => { Look("The green line is the shortest way from the y-axis to the circle. It points to the centre.")(); Rolls(true); }
            }.Known("to-the-centre", $"{Math.Abs(a + roll)}", "That is the distance from the `y`-axis to the centre. Take away the radius.").Known("not-rolled", $"{Math.Abs(Math.Abs(a) - r)}", "That is where the bale was before. Move the centre first.").Known("other-way", $"{Math.Abs(Math.Abs(a - roll) - r)}", $"The bale rolls to the {(roll > 0 ? "right, so `x` gets larger" : "left, so `x` gets smaller")}."));
        }

        Reply OwnRay()
        {
            if (!(WrongPoint(centre) is (int, int) w) || w.x == Sx || w.y == Sy) return null; var g = new Fraction(w.x - Sx, Sy - w.y); return Reply.Equation(Line(g, Sy - g * Sx), "y");
        }

        /// <summary>The perimeter that follows from the learner's own centre, ground and ray.</summary>
        Reply OwnPerimeter()
        {
            if (!centre.Missed && !floor.Missed && !line.Missed) return null; double x = a, y = G, g = M2.Value, c = C.Value; if (WrongPoint(centre) is (int, int) w) x = w.x;
            if (floor.Missed) { if (!(Typed(floor) is (double, double) f) || Math.Abs(f.Item1) > 1e-9) return null; y = f.Item2; }
            if (line.Missed) { if (!(Typed(line) is (double, double) t) || Math.Abs(t.Item1) < 1e-6) return null; (g, c) = t; }
            double l = Math.Abs((y - c) / g - x); return l < 1e-6 || l > 1000 ? null : Reply.Exact(Num(2 * l + 2 * r, 6), rounded: 2);
        }
    }
}
