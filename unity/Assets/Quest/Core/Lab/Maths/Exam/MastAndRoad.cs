using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A radio mast and the circle that it covers, with a road that is a tangent. The map lies on the ground, 1 unit is 1 km.
    /// This is the pattern for an exam problem in Mathematics.
    /// </summary>
    public class MastAndRoad : MathsProblem
    {
        const string Ink = "1D4ED8", Road = "334155", Radius = "B45309", Other = "7C3AED", Line = "BE123C";
        int a, b, sx, sy, qx, qy, nx, ny, nr;                // M(a ; b); P = M + (3sx ; 4sy); the farm Q; the second mast N with radius nr
        const int R = 5;
        int Px => a + 3 * sx; int Py => b + 4 * sy;
        Fraction M1 => new Fraction(4 * sy, 3 * sx); Fraction M2 => new Fraction(-3 * sx, 4 * sy);       // gradients of MP and of the road
        Fraction C => Py - M2 * Px; Fraction C2 => (b - 4 * sy) - M2 * (a - 3 * sx);                     // y-intercepts of the road and of the other tangent parallel to it
        long Q2 => (long)(qx - a) * (qx - a) + (long)(qy - b) * (qy - b);
        double Inclination { get { double t = Math.Atan(M2.Value) * 180 / Math.PI; return t < 0 ? t + 180 : t; } }
        string RoadLine => $"y = {Sum((M2, "x"), (C, ""))}";

        Plane plane; Outline cover, radius, road, second, square, tangent, reach, wire, angle; Spot m, p, q, n; Name inclination; LabChoice view; LabSlider k; Prop mast, mast2, farm;
        Question centre, equation, wires;

        public override string Id => "exam-mast-and-road";
        public override string Title => "The radio mast and the road";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "A road just touches the circle that a radio mast covers. Find the centre, the equation of the road, and which lines cut the circle.";
        public override string[] Problem => new[]
        {
            $"A radio mast stands at M on flat farm land near Kroonstad. On a map, where 1 unit is 1 km, the edge of the area that it covers is the circle `{Expanded}`.",
            $"A straight road touches the circle at `P({Px} ; {Py})`. The road does not enter the area.",
            $"A farmhouse stands at `Q({qx} ; {qy})`, outside the circle. A second mast stands at `N({nx} ; {ny})`. It covers a circle with a radius of {nr} km."
        };
        string Expanded => $"x^2 + y^2 {Term(-2 * a, "x")} {Term(-2 * b, "y")} {Term(a * a + b * b - R * R, "")} = 0".Replace("  ", " ");
        static string Term(int v, string of) => v == 0 ? "" : $"{(v < 0 ? "-" : "+")} {Math.Abs(v)}{of}";
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 4", "NSC November 2024 P2, question 4", "NSC November 2022 P2, question 4" };
        public override string Model => "The land is flat, and the mast covers a perfect circle. Hills and buildings change the shape of a real one. The mast, the house and the road are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`", "`m = tan theta`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalLand";
            plane = new Plane(Scene, Math.Min(-8, a - 9), Math.Max(8, a + 9), Math.Min(-6, b - 7), Math.Max(6, b + 7), ground: true) { StepX = 1, StepY = 1 };
            cover = plane.Circle(Ink, a, b, R, "3B82F6"); cover.Alpha = 0.22; second = plane.Circle(Other, nx, ny, nr, "8B5CF6"); second.Alpha = 0.2;
            road = plane.Line(Road, Ends(M2, C)); road.Pixels = 7; radius = plane.Line(Radius, (a, b), (Px, Py)); radius.Dashed = true;
            square = plane.Line(Radius); square.Pixels = 2; tangent = plane.Line(Line); reach = plane.Line("047857"); reach.Dashed = true; wire = plane.Line(Line); wire.Pixels = 4; angle = plane.Line("B91C1C"); angle.Pixels = 2.5;
            m = plane.Spot(Ink, a, b, "M", 200); p = plane.Spot(Radius, Px, Py, $"`P({Px} ; {Py})`", sy > 0 ? 60 : -60); q = plane.Spot("047857", qx, qy, $"`Q({qx} ; {qy})`", 270); n = plane.Spot(Other, nx, ny, $"`N({nx} ; {ny})`", 90);
            inclination = plane.Name("`theta`", 0, 0, 40, "B91C1C"); inclination.Pixels = 18;
            mast = Scene.Add("AnalyticalMast", a, 0, b); mast.Scale = 1.7; mast2 = Scene.Add("AnalyticalMast", nx, 0, ny); farm = Scene.Add("AnalyticalFarm", qx, 0, qy + 0.5); farm.Scale = 1.3; mast2.Scale = 1.1;

            view = Choice("view", "Look from", new[] { "The hill", "Straight above" });
            k = Slider("k", "`k` of the power line", Math.Floor(Math.Min(C.Value, C2.Value)) - 2, Math.Ceiling(Math.Max(C.Value, C2.Value)) + 2, 0.25, Math.Round((C.Value + C2.Value) / 2)); k.Visible = () => wire.Visible;
            Ask();
            Formula = () => centre.Closed ? $"`{Standard}`" : $"`{Expanded}`";
            ReadAfter(equation, "The road", () => $"`{RoadLine}`");
            Hide(); Message = "Drag to look around. Read the numbers on the axes.";
        }

        string Standard => $"{Square("x", a)} + {Square("y", b)} = {R * R}";
        static string Square(string x, int c) => c == 0 ? $"{x}^2" : $"({Shift(x, c)})^2";

        void Choose()
        {
            do
            {
                a = Random.Next(-3, 5); b = Random.Next(-2, 5); sx = Random.Next(2) * 2 - 1; sy = Random.Next(2) * 2 - 1;
                qx = a + Random.Next(-8, 9); qy = b + Random.Next(-6, 7); nr = 2 + Random.Next(2); nx = a + Random.Next(-7, 8); ny = b + Random.Next(-6, 7);
            } while (!Fits());
        }

        /// <summary>No fractions in the equation of the road, a tangent from Q that is a real surd, and nothing on top of something else.</summary>
        bool Fits()
        {
            double Far(double x, double y, double u, double v) => Math.Sqrt((x - u) * (x - u) + (y - v) * (y - v)); double FromRoad(double x, double y) => Math.Abs(M2.Value * x - y + C.Value) / Math.Sqrt(1 + M2.Value * M2.Value);
            long t = Q2 - R * R; double apart = Far(a, b, nx, ny);
            return a != 0 && b != 0 && a * a + b * b != R * R && C.IsWhole && t >= 12 && !IsSquare(t) && Surd(t).outside > 1 && FromRoad(qx, qy) > 1.4 && Far(qx, qy, nx, ny) > 2.2 && Far(qx, qy, Px, Py) > 2
                && apart > 4 && !(Math.Abs(apart - R - nr) < 0.15) && apart < R + nr + 1.2 && apart > R - nr + 0.6 && FromRoad(nx, ny) > 0.8 && Far(nx, ny, Px, Py) > 1.6 && (nx - a) * sx + (ny - b) * sy < 6;
        }

        (double x, double y)[] Ends(Fraction m, Fraction c)
        {
            var at = new[] { (plane.X0, m.Value * plane.X0 + c.Value), (plane.X1, m.Value * plane.X1 + c.Value), ((plane.Y0 - c.Value) / m.Value, plane.Y0), ((plane.Y1 - c.Value) / m.Value, plane.Y1) }.Where(e => plane.Inside(e.Item1, e.Item2)).OrderBy(e => e.Item1).ToArray();
            return at.Length < 2 ? new (double, double)[0] : new[] { at[0], at[at.Length - 1] };
        }

        void Hide() { radius.Visible = square.Visible = tangent.Visible = reach.Visible = wire.Visible = angle.Visible = inclination.Visible = false; second.Visible = n.Visible = mast2.Visible = q.Visible = farm.Visible = true; road.Colour = Road; }
        Action Look(string say, bool above = true, Action also = null) => () => { Hide(); view.Index = above ? 1 : 0; also?.Invoke(); Message = say; };

        protected override void Pose(double dt)
        {
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 48; Scene.Yaw = 10; Scene.Distance *= 1.06; Scene.Target += new V3(0, 0, -0.6); }
            if (wire.Visible) { var c = new Fraction((long)Math.Round(k.Value * 4), 4); wire.Points = Ends(M2, c); double far = Math.Abs(c.Value - (C.Value + C2.Value) / 2) / Math.Sqrt(1 + M2.Value * M2.Value); wire.Colour = far < R - 1e-9 ? "059669" : far > R + 1e-9 ? Line : "D97706"; }
        }

        /// <summary>The small square of a right angle at P, between the radius and the road.</summary>
        void RightAngle() { double u = -0.6 * sx * 0.55, v = -0.8 * sy * 0.55; square.Points = new[] { (Px + u, Py + v), (Px + u - v, Py + v + u), (Px - v, Py + u) }; square.Visible = radius.Visible = true; }

        void ShowAngle()
        {
            double x = -(C / M2).Value, y = 0; if (!plane.Inside(x, 0)) { x = 0; y = C.Value; if (!plane.Inside(0, y)) { x = Px; y = Py; } }
            angle.Points = Plane.Round(x, y, 1.1, 0, Inclination).Concat(new[] { (x, y), (x + 1.1, y) }).ToArray(); inclination.To(x + 1.1 * Math.Cos(Inclination * Math.PI / 360), y + 1.1 * Math.Sin(Inclination * Math.PI / 360)); inclination.Side = Inclination / 2; angle.Visible = inclination.Visible = true;
        }

        void Ask()
        {
            string X = Term(-2 * a, "x"), Y = Term(-2 * b, "y"); int free = a * a + b * b - R * R;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "From the expanded form to the centre form", Marks = 3, Level = 2, Ask = $"Show that the equation of the circle is `{Standard}`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`x^2 {X} + y^2 {Y} = {-free}`", $"`x^2 {X} + {a * a} + y^2 {Y} + {b * b} = {-free} + {a * a} + {b * b}`", $"`{Square("x", a)} + {Square("y", b)} = {-free + a * a + b * b}`" },
                    Extra = new[] { $"`x^2 {X} + {a * a} + y^2 {Y} + {b * b} = {-free}`" }
                },
                Why = $"Half of the number in front of `x` is `{-a}`, and its square is `{a * a}`. What you add on the left you must add on the right too.",
                Show = Look("This is the circle. Which two squares must you complete?")
            });
            Questions.Add(centre = new Question
            {
                Number = "1.2", Concept = "Centre of a circle", Marks = 2, Level = 1, Ask = "Write down the coordinates of M.",
                Reply = Reply.Point(a, b), Slips = { new Slip { Code = "centre-signs", Typed = () => Point(-a, -b), Help = "In `(x - a)^2`, the centre has the opposite sign of the number in the bracket." } },
                Working = () => new[] { $"`{Standard}`", $"`M{Point(a, b)}`" },
                Show = Look("The mast stands at the centre of the circle."), Prove = Look("Read the coordinates of the foot of the mast on the axes.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Radius and tangent", Marks = 3, Level = 1, Ask = "Complete the statements that lead to the gradient of the road.",
                Gaps = new Gaps
                {
                    Rows = new[] { "MP `perp` road | [0]", $"`m_MP = ({Py} - {Sub(b)})/({Px} - {Sub(a)}) = {M1}` | gradient of a line through two points", "`m_MP * m_(\"road\") =` [1] | `perp` lines", "`m_(\"road\") =` [2] |" },
                    All = new[]
                    {
                        new Gap("tan `perp` radius", "line from centre to midpt of chord", "tan chord theorem") { Help = "Which reason is about a tangent and the radius to the point where it touches?" },
                        new Gap("`-1`", "`1`", "`0`") { Help = "What is the product of the gradients of two lines that are perpendicular?" },
                        new Gap($"`{M2}`", $"`{-M2}`", $"`{M1}`", $"`{-M1}`") { Help = "Turn the gradient of MP upside down, and change its sign." }
                    }
                },
                Why = "The radius to the point of contact is perpendicular to the tangent.",
                Show = Look("Look at the corner at P. How large is the angle between the radius and the road?", true, () => radius.Visible = true), Prove = Look("The angle at P is 90°, so the product of the gradients is −1.", true, RightAngle)
            });
            Questions.Add(equation = new Question
            {
                Number = "1.4", Concept = "Equation of a tangent", Marks = 3, Level = 2, Ask = "Determine the equation of the road in the form `y = mx + c`.",
                Reply = Reply.Equation(RoadLine, "y"),
                Slips =
                {
                    new Slip { Code = "used-radius-gradient", Typed = () => $"y = {Sum((M1, "x"), (Py - M1 * Px, ""))}", Help = "That is the line MP. The road is perpendicular to it." },
                    new Slip { Code = "sign-of-gradient", Typed = () => $"y = {Sum((-M2, "x"), (Py + M2 * Px, ""))}", Help = "Check the sign of the gradient. Does the road go up or down from left to right?" },
                    new Slip { Code = "sign-of-c", Typed = () => $"y = {Sum((M2, "x"), (C == 0 ? 1 : -C, ""))}", Help = "The gradient is right. Substitute P again to find `c`." }
                },
                Working = () => new[] { $"`y - {Sub(Py)} = {M2}(x - {Sub(Px)})`".Replace("- (-", "- (-"), $"`{Py} = {M2} * {Sub(Px)} + c`", $"`c = {C}`", $"`{RoadLine}`" },
                Show = Look("You know the gradient of the road and one point on it: P.", true, () => road.Colour = "BE123C"), Prove = Look($"The road crosses the y-axis at {Num(C.Value).Replace("-", "−")}. Compare it with your equation.", true, () => road.Colour = "BE123C")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Inclination of a line", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate `theta`, the angle of inclination of the road. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(Inclination, 1), Follow = FollowGradient,
                Slips = { new Slip { Code = "inclination-quadrant", Typed = () => Fixed(M2.Value < 0 ? Inclination - 180 : 180 - Inclination, 1), Help = "The angle is measured from the positive `x`-axis, turning to the left, from 0° to 180°." }, new Slip { Code = "used-radius-gradient", Typed = () => Fixed(M1.Value < 0 ? Math.Atan(M1.Value) * 180 / Math.PI + 180 : Math.Atan(M1.Value) * 180 / Math.PI, 1), Help = "That is the inclination of MP." } },
                Working = () => M2.Value < 0 ? new[] { $"`tan theta = {M2}`", $"The reference angle is {Fixed(180 - Inclination, 1)}°.", $"`theta = 180° - {Fixed(180 - Inclination, 1)}° = {Fixed(Inclination, 1)}°`" } : new[] { $"`tan theta = {M2}`", $"`theta = {Fixed(Inclination, 1)}°`" },
                Show = Look("θ starts on the side of the positive x-axis and turns until it reaches the road.", true, ShowAngle), Prove = Look("The red arc is the angle of inclination.", true, ShowAngle)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Length of a tangent", Marks = 4, Level = 3, Unit = "km", Ask = "A straight path from Q touches the circle at T. Calculate the length of QT. Leave your answer in simplest surd form.",
                Reply = Reply.Exact(Root(Q2 - R * R), simplest: true),
                Slips = { new Slip { Code = "distance-to-centre", Typed = () => Root(Q2), Help = "That is the length of QM. The angle at T is 90°, so use Pythagoras with the radius." }, new Slip { Code = "added-the-squares", Typed = () => Root(Q2 + R * R), Help = "Which side of the triangle QTM lies opposite the right angle?" } },
                Working = () => new[] { $"`QM^2 = ({qx} - {Sub(a)})^2 + ({qy} - {Sub(b)})^2 = {Q2}`", "`MT perp QT` (tan `perp` radius)", $"`QT^2 = QM^2 - MT^2 = {Q2} - {R * R} = {Q2 - R * R}` (Pythagoras)", $"`QT = {Root(Q2 - R * R)}`" },
                Show = Look("Look at the triangle QTM. Where is its right angle?", true, FromQ), Prove = Look("QM is the longest side of the triangle, because it lies opposite the right angle at T.", true, FromQ)
            });
            double far = Math.Sqrt((nx - a) * (nx - a) + (ny - b) * (ny - b)); bool cut = far < R + nr; long f2 = (nx - a) * (nx - a) + (ny - b) * (ny - b);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Position of two circles", Marks = 3, Level = 3, Ask = "Is there a place where a cellphone can use both masts? Choose the answer with the right reason.",
                Options = new[]
                {
                    cut ? $"Yes: `MN = sqrt({f2})`, and that is less than {R} + {nr}" : $"No: `MN = sqrt({f2})`, and that is more than {R} + {nr}", cut ? $"No: `MN = sqrt({f2})`, and that is less than {R} + {nr}" : $"Yes: `MN = sqrt({f2})`, and that is more than {R} + {nr}",
                    cut ? $"Yes: `MN = sqrt({f2})`, and that is more than the radius {R}" : $"No: `MN = sqrt({f2})`, and that is more than the radius {R}", cut ? $"Yes: `MN = {R} + {nr}`, so the circles touch" : $"No: `MN = {R} + {nr}`, so the circles touch"
                },
                Why = $"`sqrt({f2}) = {Fixed(far, 2)}` and the sum of the radii is {R + nr}, so the circles {(cut ? "cut each other in two points" : "do not meet")}.",
                Slips = { new Slip { Option = 1, Code = "sum-of-radii-wrong-way", Help = "The comparison is right. If the centres are that far apart, do the circles meet?" }, new Slip { Option = 2, Code = "one-radius", Help = "Both circles have a radius. Compare MN with the two together." } },
                Show = Look("Compare the distance between the masts with the two radii.", true, () => { reach.Points = new[] { ((double)a, (double)b), (nx, ny) }; reach.Visible = true; }), Prove = Look(cut ? "The two areas overlap." : "There is a gap between the two areas.", true, () => { reach.Points = new[] { ((double)a, (double)b), (nx, ny) }; reach.Visible = true; })
            });
            Fraction low = C.Value < C2.Value ? C : C2, high = C.Value < C2.Value ? C2 : C;
            Questions.Add(wires = new Question
            {
                Number = "1.8", Concept = "Lines that cut a circle", Marks = 4, Level = 4, Ask = "A straight power line will be parallel to the road, with equation `y = mx + k`. For which values of `k` will it cut the circle in two points?", Uses = new[] { "k" },
                Reply = Reply.Interval($"{low} < k < {high}"),
                Slips = { new Slip { Code = "touching-included", Typed = () => $"{low} <= k <= {high}", Help = "Your numbers are right. What happens at the two end values: does the line cut the circle, or only touch it?" }, new Slip { Code = "outside", Typed = () => $"k < {low} or k > {high}", Help = "Your numbers are right. Is the line inside the circle between them, or outside them?" } },
                Working = () => new[] { "The road and the line through the other end of the diameter from P are the two tangents with this gradient.", $"The other end is `{Point(a - 3 * sx, b - 4 * sy)}`.", $"`{Sub(b - 4 * sy)} = {M2} * {Sub(a - 3 * sx)} + k`, so `k = {C2}`", $"The road has `k = {C}`.", $"`{low} < k < {high}`" },
                Show = Look("Move the slider k. When does the power line only touch the circle?", true, () => { wire.Visible = true; }),
                Prove = Look("Between the two tangents the line is green: it cuts the circle twice.", true, () => { wire.Visible = tangent.Visible = true; tangent.Points = Ends(M2, C2); })
            });
        }

        void FromQ()
        {
            // T is where a tangent from Q touches: turn the direction MQ by the angle at M.
            double d = Math.Sqrt(Q2), turn = Math.Acos(R / d), to = Math.Atan2(qy - b, qx - a); double T(int s, bool x) => x ? a + R * Math.Cos(to + s * turn) : b + R * Math.Sin(to + s * turn);
            int side = plane.Inside(T(1, true), T(1, false)) && Math.Abs(T(1, false) - ny) + Math.Abs(T(1, true) - nx) > 1.5 ? 1 : -1; double tx = T(side, true), ty = T(side, false);
            tangent.Points = new[] { ((double)qx, (double)qy), (tx, ty), (a, b) }; reach.Points = new[] { ((double)qx, (double)qy), (a, b) }; tangent.Visible = reach.Visible = true; second.Visible = n.Visible = mast2.Visible = false;
        }

        /// <summary>The marks for 1.5 when the learner's own equation in 1.4 was wrong, but this angle follows from it.</summary>
        Reply FollowGradient()
        {
            if (!equation.Closed || equation.Got > 0 || equation.Typed.IndexOf('=') < 0) return null;
            try { var e = Expr.Read(equation.Typed.Split('=')[1]); double g = e.At(_ => 1) - e.At(_ => 0), t = Math.Atan(g) * 180 / Math.PI; return Expr.Real(g) ? Reply.Rounded(t < 0 ? t + 180 : t, 1) : null; } catch (MathError) { return null; }
        }
    }
}
