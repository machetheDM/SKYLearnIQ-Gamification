using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// The floor of a round hall with a diameter PL, a builder's square whose corner lies on the edge, a drain that cuts the edge at P and V, and two garden
    /// walls that touch it there. The learner can push the square along the edge: its arms always go through P and L.
    /// The plane lies on the ground, and 1 unit is 1 m.
    /// </summary>
    public class BuildersSquare : MathsProblem
    {
        const string Ink = "1D4ED8", Arms = "B45309", Drain = "047857", Wall = "BE185D", Mark = "DC2626";
        static readonly int[] Squares = { 20, 25, 25, 40, 45, 50, 50, 50 };
        int a, b, p, q, u, w, s, size;                                  // M(a ; b), P = M + (p ; q), R = M + (u ; w), and V = M + s(-q ; p), a quarter turn from P
        int r2 => p * p + q * q; double r => Math.Sqrt(r2);
        int Px => a + p; int Py => b + q; int Lx => a - p; int Ly => b - q; int Rx => a + u; int Ry => b + w; int Vx => a - s * q; int Vy => b + s * p; int Tx => Px + Vx - a; int Ty => Py + Vy - b;
        Fraction Md => new Fraction(Vy - Py, Vx - Px); Fraction Cd => Py - Md * Px; string DrainLine => Line(Md, Cd);
        Fraction Mmv => new Fraction(Vy - b, Vx - a); Fraction Mvt => -1 / Mmv; string Tangent => Line(Mvt, Vy - Mvt * Vx);
        Fraction Mlp => new Fraction(q, p); Fraction Mpt => new Fraction(-p, q); Fraction Mlr => new Fraction(Ry - Ly, Rx - Lx);
        double In1 => Inclination(p, q); double In2 => Inclination(Rx - Lx, Ry - Ly); double Angle => Math.Abs(In1 - In2);
        string Circle => Centred(a, b, r2);

        Plane plane; double midX, midY, startAt; int around;
        Outline drain, wallP, wallV, diameter, toP, toL, corner, flat, arc1, arc2, radiusP, radiusV, sq1, sq2; Spot m, sp, sl, sr, sv, st; Name n1, n2; Prop ring, square; readonly List<Prop> stones = new List<Prop>(); LabChoice view; LabSlider push; Question end, onEdge, again;

        public override string Id => "exam-analytical-semicircle";
        public override string Title => "The builder's square";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "A builder lays out the floor of a round hall with a large builder's square. Find points on its edge, an angle, and the lines of two walls that touch it.";
        public override string[] Problem => new[]
        {
            $"Palesa builds a round hall on a guest farm near Clarens. On a plan of the building site 1 unit is 1 m. The edge of the floor is a circle with centre M and equation `{Circle}`. PL is a diameter of the circle, with `P{Point(Px, Py)}`.",
            $"`R(d ; {Ry})` is a point on the edge, and `d {(Rx > 0 ? ">" : "<")} 0`. Palesa puts the corner of a large builder's square at R. Its two arms then point exactly to P and to L.",
            $"A straight drain under the floor has the equation `{DrainLine}`. It passes under the edge at P and again at V. One straight garden wall touches the circle at P, and another one touches it at V. The two walls meet at T."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 4", "NSC May/June 2026 P2, question 4" };
        public override string Model => "The walls and the drain are lines without a thickness on the plan. In the scene the bricks and stones stand outside these lines.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`m = tan theta`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Choose();
            Scene.Room = "AnalyticalExamSite"; double x0 = Math.Floor(Math.Min(a - r, Tx) - 0.9), x1 = Math.Ceiling(Math.Max(a + r, Tx) + 0.9), y0 = Math.Floor(Math.Min(b - r, Ty) - 0.9), y1 = Math.Ceiling(Math.Max(b + r, Ty) + 0.9), wide = Math.Max(x1 - x0, 1.4 * (y1 - y0));
            midX = (x0 + x1) / 2; midY = (y0 + y1) / 2; plane = new Plane(Scene, Math.Floor(midX - wide / 2), Math.Ceiling(midX + wide / 2), y0, y1, 1, 1, new V3(-midX, 0, -midY), true);
            double Out(double x, double y) => Math.Atan2(y, x) * 180 / Math.PI;
            plane.Circle(Ink, a, b, r, "CBD5E1").Alpha = 0.75;
            diameter = plane.Line(Ink, (Px, Py), (Lx, Ly)); toP = plane.Line(Arms, (Rx, Ry), (Px, Py)); toL = plane.Line(Arms, (Rx, Ry), (Lx, Ly)); corner = plane.Line(Arms); corner.Pixels = 2.5;
            double e = 1.1 / r; drain = plane.Line(Drain, (Px + (Px - Vx) * e * 0.7, Py + (Py - Vy) * e * 0.7), (Vx + (Vx - Px) * e * 0.7, Vy + (Vy - Py) * e * 0.7)); drain.Dashed = true; drain.Pixels = 4;
            wallP = plane.Line(Wall, (Px, Py), (Tx, Ty)); wallV = plane.Line(Wall, (Vx, Vy), (Tx, Ty)); wallP.Pixels = wallV.Pixels = 5;
            flat = plane.Line("64748B", (Lx - 1.5, Ly), (Lx + 0.8 * r, Ly)); flat.Dashed = true; flat.Pixels = 2; arc1 = plane.Line(Mark); arc2 = plane.Line("7C3AED"); arc1.Pixels = arc2.Pixels = 3;
            radiusP = plane.Line(Ink, (a, b), (Px, Py)); radiusV = plane.Line(Ink, (a, b), (Vx, Vy)); radiusP.Dashed = radiusV.Dashed = true;
            sq1 = plane.Line(Ink, Corner(Px, Py, -p, -q, Tx - Px, Ty - Py, 0.07 * r)); sq2 = plane.Line(Ink, Corner(Vx, Vy, a - Vx, b - Vy, Tx - Vx, Ty - Vy, 0.07 * r)); sq1.Pixels = sq2.Pixels = 2.5;
            m = plane.Spot(Ink, a, b, "M", Out(p + s * q, q - s * p)); sp = plane.Spot(Ink, Px, Py, $"`P{Point(Px, Py)}`", Out(p + s * q, q - s * p)); sl = plane.Spot(Ink, Lx, Ly, "L", Out(-p, -q)); sr = plane.Spot(Arms, Rx, Ry, $"`R(d ; {Ry})`", Out(u, w)); sv = plane.Spot(Drain, Vx, Vy, "V", Out(-p - s * q, -q + s * p)); st = plane.Spot(Wall, Tx, Ty, "T", Out(Tx - a, Ty - b));
            n1 = plane.Name("", Lx, Ly, 0, Mark); n2 = plane.Name("", Lx, Ly, 0, "7C3AED");

            ring = Scene.Add("AnalyticalExamRing", a - midX, 0, b - midY); ring["Ring"].Scale = new V3(r, 0.62, r); square = Scene.Add("AnalyticalExamBuildersSquare", 0, 0, 0); Stones(Px, Py); Stones(Vx, Vy);
            view = Choice("view", "Look from", new[] { "The building site", "Straight above" });
            // From P to L along the edge on the side of R is half a turn. R stays in its place; the learner pushes the square.
            startAt = Out(u, w); double fromP = ((startAt - Out(p, q)) % 360 + 360) % 360; around = fromP < 180 ? 1 : -1; if (around < 0) fromP = 360 - fromP;
            push = Slider("push", "Push the square along the edge", -Math.Floor(fromP - 10), Math.Floor(170 - fromP), 1, 0, "°"); push.Visible = () => square.Visible;
            Ask();
            Formula = () => $"`{Circle}`{Apart}`{DrainLine}`";
            Hide(); Message = "Push the square along the edge with the slider. Where do its arms go?";
        }

        /// <summary>P and R are points with whole coordinates on a circle of this size. About 1 try in 200 fits.</summary>
        void Choose()
        {
            size = Squares[Random.Next(Squares.Length)]; var on = (from x in Enumerable.Range(-7, 15) from y in Enumerable.Range(-7, 15) where x * x + y * y == size select (x, y)).ToArray();
            for (int tries = 0; tries < 100000; tries++)
            {
                (p, q) = on[Random.Next(on.Length)]; (u, w) = on[Random.Next(on.Length)]; a = Random.Next(-6, 7); b = Random.Next(-7, 8); s = Random.Next(2) * 2 - 1; if (Fits()) return;
            }
            throw new InvalidOperationException($"No numbers for a circle with r^2 = {size}");
        }

        /// <summary>Points with whole coordinates on the circle, a drain with a simple equation, and R on the other side of the diameter from V.</summary>
        bool Fits()
        {
            if (p == 0 || q == 0 || a == 0 || b == 0) return false;
            if (Vx == Px || Vy == Py || Md.Low > 4 || !Cd.IsWhole || Cd == 0 || Math.Abs(Cd.Value) > 25 || Mvt.Low > 4) return false;
            if (p * u + q * w == 0) return false;                                       // then the angle at L is always 45°
            if (s * (p * w - q * u) >= 0 || Rx == Lx || Ry == Ly || Rx == 0 || Math.Sign(Rx) == Math.Sign(a - u) || a - u == 0 || Mlr.Low > 6) return false;
            if (Math.Sign(q) != Math.Sign(Ry - Ly) || Angle < 14 || Angle > 76) return false;                          // both arms of the angle at L go up, or both go down
            return Vy != Ry && Py != 0 && Vy != 0 && Vx != 0 && Px != 0 && Lx != 0;
        }

        /// <summary>A garden wall from a point where it touches the circle up to T. Its stones stand on the side away from the floor.</summary>
        void Stones(int x, int y)
        {
            double dx = Tx - x, dy = Ty - y, fx = x, fy = y; if (-dy * (x - a) + dx * (y - b) < 0) { fx = Tx; fy = Ty; dx = -dx; dy = -dy; } int n = (int)Math.Ceiling(r);
            for (int i = 0; i < n; i++) { var o = Scene.Add("AnalyticalExamStoneWall", fx + dx * i / n - midX, 0, fy + dy * i / n - midY, -Math.Atan2(dy, dx) * 180 / Math.PI); o["Wall"].Scale = new V3(r / n, 1, 1); stones.Add(o); }
        }

        void Hide()
        {
            push.Value = 0; plane.StepX = plane.StepY = 5; foreach (var o in new Drawn[] { flat, arc1, arc2, radiusP, radiusV, sq1, sq2 }) o.Visible = false; n1.Visible = n2.Visible = false;
            foreach (var o in new Drawn[] { drain, wallP, wallV, diameter, toP, toL, corner }) o.Visible = true; foreach (var o in new[] { sr, sv, st, sl }) o.Visible = o.Name.Visible = true; square.Visible = true;
        }
        Action Look(string say, Action also = null) => () => { Hide(); view.Index = 1; also?.Invoke(); Message = say; };
        void Fine() { plane.StepX = plane.StepY = 1; }
        void NoSquare() { corner.Visible = toP.Visible = toL.Visible = square.Visible = sr.Visible = sr.Name.Visible = false; }
        void NoWalls() { wallP.Visible = wallV.Visible = st.Visible = st.Name.Visible = false; }
        void NoDrain() { drain.Visible = false; }

        protected override void Pose(double dt)
        {
            bool above = view.Index == 1; double t = (startAt + around * push.Value) * Math.PI / 180, x = a + r * Math.Cos(t), y = b + r * Math.Sin(t);
            toP.Points = new[] { (x, y), ((double)Px, (double)Py) }; toL.Points = new[] { (x, y), ((double)Lx, (double)Ly) }; corner.Points = Corner(x, y, Px - x, Py - y, Lx - x, Ly - y, 0.07 * r);
            double dx = Px - x, dy = Py - y; if ((Lx - x) * -dy + (Ly - y) * dx < 0) { dx = Lx - x; dy = Ly - y; }             // the second arm is a quarter turn to the left of the first
            square.At = new V3(x - midX, 0, y - midY); square.Turn = new V3(0, -Math.Atan2(dy, dx) * 180 / Math.PI, 0);
            ring.Visible = !above; foreach (var o in stones) o.Visible = !above && wallP.Visible;
            plane.Fill(56, 60);
            if (!above) { Scene.Pitch = 34; Scene.Yaw = -12; Scene.Distance *= 1.1; Scene.Target += new V3(0, 1.4, 0); }
        }

        /// <summary>The two inclinations at L, measured from a line parallel to the x-axis.</summary>
        void Angles(bool sizes)
        {
            NoDrain(); NoWalls(); sv.Visible = sv.Name.Visible = false; flat.Visible = arc1.Visible = arc2.Visible = true; double one = 0.27 * r, two = 0.4 * r;
            void Arc(Outline o, Name n, double angle, double size) { double sign = q > 0 ? 1 : -1; o.Points = Plane.Round(Lx, Ly, size, sign > 0 ? 0 : 180, (sign > 0 ? 0 : 180) + angle); double at = ((sign > 0 ? 0 : 180) + angle / 2) * Math.PI / 180; n.To(Lx + size * Math.Cos(at), Ly + size * Math.Sin(at)); n.Side = at * 180 / Math.PI; n.Text = $"{Fixed(angle, 1)}°"; n.Visible = sizes; }
            flat.Points = q > 0 ? new (double, double)[] { (Lx - 0.5 * r, Ly), (Lx + 0.8 * r, Ly) } : new (double, double)[] { (Lx + 0.5 * r, Ly), (Lx - 0.8 * r, Ly) };
            Arc(arc1, n1, In1, In1 < In2 ? two : one); Arc(arc2, n2, In2, In1 < In2 ? one : two);
        }

        void Ask()
        {
            string plusMinus(Fraction c) => Sum((Md, "x"), (c, ""));
            Questions.Add(end = new Question
            {
                Number = "1.1", Concept = "The other end of a diameter", Marks = 2, Level = 1, Ask = "Write down the coordinates of L.",
                Reply = Reply.Point(Lx, Ly),
                Working = () => new[] { $"The centre `M{Point(a, b)}` is the midpoint of PL.", $"`({Px} + x_L)/2 = {a}` and `({Py} + y_L)/2 = {b}`", $"`L{Point(Lx, Ly)}`" },
                Show = Look("Where is M on the line PL?", () => { NoSquare(); NoWalls(); NoDrain(); }), Prove = Look("From M to L is the same step as from P to M.", () => { Fine(); NoSquare(); NoWalls(); NoDrain(); })
            }.Known("wrong-way", Point(2 * Px - a, 2 * Py - b), "That point is on the other side of P. M must lie between P and L.").Known("midpoint-of-mp", Point(new Fraction(Px + a, 2), new Fraction(Py + b, 2)), "That is the midpoint of MP. M is already the midpoint, and L is one of the ends.")
             .Known("only-the-step", Point(-p, -q), "That is the step from P to M. Now take the same step from M.").Known("signs-of-centre", Point(-2 * a - Px, -2 * b - Py), "Look at the signs of the centre again. In `(x - a)^2` the centre has the opposite sign of the number in the bracket.")
             .Known("opposite-of-p", Point(-Px, -Py), "That is only right for a circle with its centre at the origin."));

            int left = r2 - w * w;
            Questions.Add(onEdge = new Question
            {
                Number = "1.2", Concept = "An unknown coordinate on a circle", Marks = 2, Level = 2, Ask = "Calculate the value of `d`.",
                Reply = Reply.Exact(Rx),
                Working = () => new[] { $"R lies on the circle: `{(a == 0 ? "d^2" : $"({Shift("d", a)})^2")} + ({Ry} - {Sub(b)})^2 = {r2}`", $"`({Shift("d", a)})^2 = {left}`", $"`d = {a + Math.Abs(u)}` or `d = {a - Math.Abs(u)}`, and `d {(Rx > 0 ? ">" : "<")} 0`, so `d = {Rx}`" },
                Show = Look("The coordinates of R make the equation of the circle true.", () => { NoWalls(); NoDrain(); corner.Visible = toP.Visible = toL.Visible = square.Visible = false; }), Prove = Look($"The grey line cuts the circle at two points. R is the one to the {(Rx > 0 ? "right" : "left")} of the y-axis.", () => { Fine(); NoWalls(); NoDrain(); flat.Visible = true; flat.Points = new (double, double)[] { (plane.X0, Ry), (plane.X1, Ry) }; })
            }.Known("other-point", $"{a - u}", $"That point is on the circle too, but `d {(Rx > 0 ? ">" : "<")} 0`.").Known("root-only", $"{u}", "That is `d` minus the `x`-coordinate of M. One step is left.").Known("root-only-other", $"{-u}", "That is not yet `d`. Look at the bracket with `d` again.")
             .Known("sign-in-bracket", $"{-a + u}", "Look at the sign in the bracket again when you take the number to the other side.").Known("sign-in-bracket-other", $"{-a - u}", "Look at the sign in the bracket again when you take the number to the other side."));

            string Way(string name, Fraction g, double angle) => g.Value > 0 ? $"`tan {name} = {g}`, so `{name} = {Fixed(angle, 2)}°`" : $"`tan {name} = {g}`, so `{name} = 180° - {Fixed(180 - angle, 2)}° = {Fixed(angle, 2)}°`";
            double big = Math.Max(In1, In2), small = Math.Min(In1, In2);
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Angle between two chords", Marks = 5, Level = 3, Unit = "°", Ask = "Calculate the size of `P hat(L) R`. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(Angle, 1), Follow = OwnAngle,
                Working = () => new[] { $"`m_LP = ({Py} - {Sub(Ly)})/({Px} - {Sub(Lx)}) = {Mlp}`", Way("alpha", Mlp, In1), $"`m_LR = ({Ry} - {Sub(Ly)})/({Rx} - {Sub(Lx)}) = {Mlr}`", Way("beta", Mlr, In2), $"`P hat(L) R = {Fixed(big, 2)}° - {Fixed(small, 2)}° = {Fixed(Angle, 1)}°`", "Or: `P hat(R) L = 90°` (∠s in semi-circle), and then `tan P hat(L) R = (PR)/(LR)`." },
                Show = Look("The grey line is parallel to the x-axis. Which angles can you calculate with gradients? Or use the angle at R.", () => Angles(false)), Prove = Look("The angle at L is the difference between the two inclinations.", () => { Fine(); Angles(true); })
            }.Known("angle-at-p", Fixed(90 - Angle, 1), "That is the angle at P. Which angle has its corner at L?").Known("added", Fixed(big + small, 1), "Look at the picture: must you add the two inclinations, or subtract them?")
             .Known("only-lp", Fixed(In1, 1), "That is the inclination of LP. You need the angle between LP and LR.").Known("only-lr", Fixed(In2, 1), "That is the inclination of LR. You need the angle between LP and LR.")
             .Known("reference-angles", Fixed(Math.Abs(Math.Atan(Mlp.Value) - Math.Atan(Mlr.Value)) * 180 / Math.PI, 1), "A line with a negative gradient has an inclination between 90° and 180°.").Known("angle-at-r", "90", "That is the angle at R."));

            Questions.Add(again = new Question
            {
                Number = "1.4", Concept = "Where a line cuts a circle again", Marks = 4, Level = 3, Ask = "Calculate the coordinates of V.",
                Reply = Reply.Point(Vx, Vy),
                Working = () => new[] { $"Substitute the drain into the circle: `{Square("x", a)} + ({plusMinus(Cd - b)})^2 = {r2}`", $"`{Poly("x", 1, -(Px + Vx), Px * Vx)} = 0`", $"`{Factors()} = 0`, so `x = {Px}` (at P) or `x = {Vx}`", $"`y = {Term(Md, Vx)}{(Cd.Top < 0 ? $" - {-Cd}" : $" + {Cd}")} = {Vy}`, so `V{Point(Vx, Vy)}`" },
                Show = Look("P and V are the points that lie on the circle and on the drain. For which values of x are both equations true?", () => { NoSquare(); NoWalls(); }), Prove = Look("One root belongs to P, and the other one to V.", () => { Fine(); NoSquare(); NoWalls(); })
            }.Known("found-p", Point(Px, Py), "That is P. The quadratic equation has another root.").Known("wrong-sign-of-x", Point(-Vx, Md * -Vx + Cd), "Look at the sign of `x` when you read the roots from the factors.").Known("wrong-sign-of-x-only", Point(-Vx, Vy), "The value of `y` is right. Look at the sign of `x`.")
             .Known("swapped", Point(Vy, Vx), "Write the `x`-coordinate first.").Known("sign-of-y", Point(Vx, -Vy), "The value of `x` is right. Substitute it into the equation of the drain again."));

            Fraction back = Mmv; string lineMv = Line(back, Vy - back * Vx);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Tangent at the second point", Marks = 4, Level = 2, Ask = "Determine the equation of the garden wall VT in the form `y = mx + c`.",
                Reply = Reply.Equation(Tangent, "y"), Follow = OwnTangent,
                Working = () => new[] { $"`m_MV = ({Vy} - {Sub(b)})/({Vx} - {Sub(a)}) = {Mmv}`", $"`m_VT = {Mvt}` (tan `perp` radius)", $"`y - {Sub(Vy)} = {(Mvt == 1 ? "" : Mvt == -1 ? "-" : Mvt.IsWhole ? Mvt.ToString() : Mvt + " ")}(x - {Sub(Vx)})`", $"`{Tangent}`" },
                Show = Look("The wall touches the circle at V. What do you know about the wall and the radius MV?", () => { NoSquare(); NoDrain(); diameter.Visible = false; radiusV.Visible = true; }), Prove = Look("The wall is perpendicular to the radius MV, and touches the circle only at V.", () => { Fine(); NoSquare(); NoDrain(); diameter.Visible = false; radiusV.Visible = sq2.Visible = true; })
            }.Known("used-radius-gradient", lineMv, "That is the line MV. The wall is perpendicular to it.").Known("sign-of-gradient", Line(-Mvt, Vy + Mvt * Vx), "Check the sign: the product of the two gradients must be `-1`.").Known("only-the-sign", Line(-Mmv, Vy + Mmv * Vx), "Turn the gradient upside down AND change its sign.")
             .Known("wall-at-p", Line(Mpt, Py - Mpt * Px), "That is the wall that touches the circle at P.").Known("used-centre", Line(Mvt, b - Mvt * a), "That line goes through M. Substitute the coordinates of V.").Known("used-p", Line(Mvt, Py - Mvt * Px), "That line goes through P. Substitute the coordinates of V.")
             .Known("sign-of-c", Line(Mvt, -(Vy - Mvt * Vx)), "The gradient is right. Substitute V again to find `c`."));

            Gap Slope(Fraction right, string help) => new Gap(new[] { right, -right, 1 / right, -1 / right }.Distinct().Select(f => $"`{f}`").ToArray()) { Help = help };
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Two tangents that are perpendicular", Marks = 3, Level = 3, Ask = "Prove that the two garden walls are perpendicular to each other. Complete the proof.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`m_MP =` [0] | gradient of a line through two points", "`m_PT =` [1] | tan `perp` radius", "`m_PT * m_VT =` [2] | `m_VT` from question 1.5", "`PT perp VT` | product of gradients = −1" },
                    All = new[] { Slope(Mlp, "Subtract the coordinates of M from those of P, and put the difference in `y` on top."), Slope(Mpt, "PT is perpendicular to MP. Turn the gradient upside down, and change its sign."), new Gap("`-1`", "`1`", "`0`", $"`{(Mpt * Mpt == 1 ? new Fraction(2) : Mpt * Mpt)}`") { Help = "Multiply the two gradients. What must the product be when lines are perpendicular?" } }
                },
                Why = $"`m_MP = {Mlp}`, so `m_PT = {Mpt}`. The wall VT has the gradient `{Mvt}`, and `{Mpt} * {Sub(Mvt)} = -1`.",
                Show = Look("You have the gradient of VT. Which gradient do you need for PT?", () => { NoSquare(); NoDrain(); diameter.Visible = false; radiusP.Visible = true; }), Prove = Look("The walls are perpendicular. PT = VT too (tans from same pt), so MPTV is a square.", () => { Fine(); NoSquare(); NoDrain(); diameter.Visible = false; radiusP.Visible = radiusV.Visible = sq1.Visible = sq2.Visible = true; })
            });
        }

        string Factors() => Factor("x", Px) + Factor("x", Vx);
        static string Term(Fraction m, int x) => m == 1 ? $"{x}" : m == -1 ? $"-{Sub(x)}" : $"{m} * {Sub(x)}";

        /// <summary>The angle at L with the learner's own L and d.</summary>
        Reply OwnAngle()
        {
            if (!end.Missed && !onEdge.Missed) return null; double lx = Lx, ly = Ly, d = Rx; if (WrongPoint(end) is (int, int) at) { lx = at.x; ly = at.y; }
            if (onEdge.Missed) d = onEdge.TypedValue; if (double.IsNaN(d) || Math.Abs(d) > 100) return null;
            double ux = Px - lx, uy = Py - ly, vx = d - lx, vy = Ry - ly, size = Math.Sqrt((ux * ux + uy * uy) * (vx * vx + vy * vy)); if (size < 1e-9) return null;
            double angle = Math.Acos(Math.Max(-1, Math.Min(1, (ux * vx + uy * vy) / size))) * 180 / Math.PI; return angle > 0.5 && angle < 179.5 ? Reply.Rounded(angle, 1) : null;
        }

        /// <summary>The tangent at the learner's own V: perpendicular to the line from M to it.</summary>
        Reply OwnTangent()
        {
            if (!(WrongPlace(again) is (Fraction, Fraction) at) || at.Item1 == a || at.Item2 == b) return null; var g = -(at.Item1 - a) / (at.Item2 - b); return Reply.Equation(Line(g, at.Item2 - g * at.Item1), "y");
        }
    }
}
