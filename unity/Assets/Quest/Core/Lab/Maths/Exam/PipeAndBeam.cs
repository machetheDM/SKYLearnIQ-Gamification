using System;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A steel beam leans on a concrete pipe, so it is a tangent to a circle. With the centre and the foot of the beam it makes a
    /// right-angled triangle, with another circle around it. The plane stands upright, and 1 unit is 10 cm.
    /// </summary>
    public class PipeAndBeam : MathsProblem
    {
        const string Ink = "1D4ED8", Radius = "B45309", Beam = "BE123C", Join = "7C3AED", Round = "047857"; const double Size = 0.5, Low = -0.9;
        int a, b, p, q, s;                                   // M(a ; b); P = M + (s·p ; q); the beam goes down to D on the side s
        int R2 => p * p + q * q; double R => Math.Sqrt(R2); int Px => a + s * p; int Py => b + q;
        Fraction K => new Fraction(Py, p);                   // PD = K·r, so tan PMD = K
        Fraction D => Px + s * q * K; Fraction M1 => new Fraction(q, s * p); Fraction M2 => new Fraction(-s * p, q); Fraction C => -M2 * D;
        Fraction PD2 => R2 * K * K; Fraction MD2 => R2 * (1 + K * K); Fraction Area => R2 * K / 2;
        static double Deg(double tan) => Math.Atan(tan) * 180 / Math.PI; static double AtT(double tan) => (180 - Deg(tan)) / 2;
        string Pipe => Centred(a, b, R2); string BeamLine => Line(M2, C);

        Plane plane; Outline edge, beam, toP, toD, square, triangle, chord, round; Spot m, pp, d, t, mid; LabChoice view; (double x0, double x1, double high) window; Question line, foot, length;

        public override string Id => "exam-analytical-circle-triangle";
        public override string Title => "The beam on the pipe";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "A steel beam leans on a round pipe and just touches it. Find the equation of the beam, and work with the triangle that it makes with the centre of the pipe.";
        public override string[] Problem => new[]
        {
            $"A concrete pipe lies on two blocks on a building site in Polokwane. We look at its round end. The `x`-axis is the level ground, and 1 unit is 10 cm. The outer edge of the pipe is the circle with centre M and equation `{Pipe}`.",
            $"A straight steel beam leans on the pipe. Its lower side touches the circle at `P{Point(Px, Py)}`, and it meets the ground at D.",
            "The line MD cuts the circle at T."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 4", "NSC May/June 2026 P2, question 4", "NSC November 2025 P2, question 4" };
        public override string Model => "The ground is level and the beam is perfectly straight. A real beam bends a little, and must be tied so that it can't slip.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`", "`\"area\" tri ABC = 1/2 ab * sin C`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "EnergySite"; double r = R, dx = D.Value, far = R * K.Value, over = Math.Min(0.4 * far, 4), topX = Px - s * q / r * over, topY = Py + p / r * over;
            double left = Math.Min(Math.Min(a - r, dx), 0) - 1.4, right = Math.Max(Math.Max(a + r, dx), 0) + 1.4, high = Math.Max(b + r, topY) + 1.2, wide = Math.Max(right - left, 1.45 * (high - Low)); double mean = (left + right) / 2;
            double x0 = Math.Floor(mean - wide / 2), x1 = Math.Ceiling(mean + wide / 2); window = (x0, x1, high); plane = new Plane(Scene, x0, x1, Low, high, Size, Size, new V3(-mean * Size, 0, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.45 };
            V3 At(double x, double y) => new V3((x - mean) * Size, y * Size, 0.02);
            Scene.Add("AnalyticalExamPipe").At = At(a, b); Scene.Props[Scene.Props.Count - 1].Scale = r * Size;
            // Each block reaches from the ground to the underside of the pipe.
            foreach (int side in new[] { -1, 1 }) { double off = 0.5 * r, tall = b - Math.Sqrt(r * r - off * off); var block = Scene.Add("AnalyticalExamBlock"); block.At = At(a + side * off, 0); block["Block"].Scale = new V3(r * Size * 0.42, tall * Size, r * Size); }
            var steel = Scene.Add("AnalyticalExamBeam"); double fromX = s > 0 ? topX : dx, fromY = s > 0 ? topY : 0; steel.At = At(fromX, fromY); steel.Turn = new V3(0, 0, Math.Atan(M2.Value) * 180 / Math.PI); steel["Beam"].Scale = new V3((far + over) * Size, 1, 1);

            triangle = plane.Polygon(Join, "C4B5FD", (a, b), (Px, Py), (dx, 0)); triangle.Alpha = 0.45; edge = plane.Circle(Ink, a, b, r); edge.Pixels = 4; beam = plane.Line(Beam, (dx, 0), (topX, topY)); beam.Pixels = 4;
            toP = plane.Line(Radius, (a, b), (Px, Py)); toD = plane.Line(Join, (a, b), (dx, 0)); toP.Dashed = toD.Dashed = true; square = plane.Line(Radius, Corner(Px, Py, a - Px, b - Py, dx - Px, -Py, 0.11 * r + 0.15)); square.Pixels = 2.5;
            double md = Math.Sqrt(MD2.Value), tx = a + r * (dx - a) / md, ty = b - r * b / md; chord = plane.Line(Round, (Px, Py), (tx, ty)); round = plane.Circle(Round, (a + dx) / 2, b / 2.0, md / 2); round.Dashed = true;
            m = plane.Spot(Ink, a, b, "M", s > 0 ? 190 : -10); pp = plane.Spot(Radius, Px, Py, $"`P{Point(Px, Py)}`", s > 0 ? 45 : 135); d = plane.Spot(Beam, dx, 0, "D", s > 0 ? 40 : 140); t = plane.Spot(Join, tx, ty, "T", s > 0 ? 250 : 290); mid = plane.Spot(Round, (a + dx) / 2, b / 2.0, "", 270);
            view = Choice("view", "Look from", new[] { "The side", "The front" });
            Ask();
            Formula = () => line.Closed ? $"`{Pipe}`{Apart}`{BeamLine}`" : $"`{Pipe}`";
            Hide(); Message = "Drag to look around. The x-axis lies on the ground.";
        }

        void Choose()
        {
            do { a = Random.Next(-14, 15); p = Random.Next(1, 8); q = Random.Next(1, 7); s = Random.Next(2) * 2 - 1; b = Random.Next(3, 11); } while (!Fits());
        }

        /// <summary>A pipe that lies on low blocks, a beam that is not too long, and simple numbers at its foot.</summary>
        bool Fits()
        {
            double r = R, lift = b - r; if (r < 3.1 || r > 7.3 || lift < 0.15 || lift > 0.45 * r || Gcd(p, q) == 1 && Math.Min(p, q) == 1 && Math.Max(p, q) > 5) return false;
            double k = K.Value; if (k < 1.3 || k > 3.3 || K.Low > 3 || !D.IsWhole || M2.Low > 4 || C.Low > 3 || a == 0 || D == 0 || Px == 0) return false;
            double left = Math.Min(Math.Min(a - r, D.Value), 0), right = Math.Max(Math.Max(a + r, D.Value), 0); return right - left < 23 && Math.Abs(D.Value) > 1.4 && Math.Abs(Px) > 0.5;
        }

        void Hide() { foreach (var o in new Drawn[] { triangle, toP, toD, square, chord, round, t, mid }) o.Visible = false; t.Name.Visible = false; toD.Visible = t.Visible = t.Name.Visible = true; plane.Window(window.x0, window.x1, Low, window.high); d.Name.Text = foot.Closed ? $"`D{Point(D, 0)}`" : "D"; }
        Action Look(string say, Action also = null) => () => { Hide(); view.Index = 1; also?.Invoke(); Message = say; };
        void Triangle() { triangle.Visible = toP.Visible = square.Visible = true; }

        /// <summary>Makes the window large enough for the circle through M, P and D. The part below the ground stays hidden.</summary>
        void All()
        {
            double md = Math.Sqrt(MD2.Value) / 2, x = (a + D.Value) / 2, y = b / 2.0; plane.Window(Math.Min(window.x0, Math.Floor(x - md)), Math.Max(window.x1, Math.Ceiling(x + md)), Low, Math.Max(window.high, y + md + 0.4));
        }

        protected override void Pose(double dt)
        {
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 12; Scene.Yaw = s > 0 ? 24 : -24; Scene.Distance *= 1.08; }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Tangent and radius", Marks = 1, Level = 1, Ask = "What is the size of `M hat(P) D`? Choose the size with the right reason.",
                Options = new[] { "90°, because tan `perp` radius", "90°, because it is one of the ∠s in semi-circle", "60°, because the triangle MPD is equilateral", "It cannot be known without the coordinates of D" },
                Why = "The beam is a tangent, and MP is the radius to the point of contact.",
                Slips = { new Slip { Option = 1, Code = "wrong-reason", Help = "The size is right. For that reason you need a diameter that you already know. What is the beam to the circle, and what is MP?" } },
                Show = Look("Look at the corner at P, between the radius and the beam.", () => toP.Visible = true), Prove = Look("The radius to the point of contact is perpendicular to the tangent.", () => toP.Visible = square.Visible = true)
            });
            Questions.Add(line = new Question
            {
                Number = "1.2", Concept = "Equation of a tangent", Marks = 4, Level = 2, Ask = "Determine the equation of the beam PD in the form `y = mx + c`.",
                Reply = Reply.Equation(BeamLine, "y"),
                Working = () => new[] { $"`M{Point(a, b)}`, so `m_MP = ({Py} - {b})/({Px} - {Sub(a)}) = {M1}`", $"`m_PD = {M2}` (tan `perp` radius)", $"`{Py} = {M2}{(Px < 0 ? Sub(Px) : $"({Px})")} + c`, so `c = {C}`", $"`{BeamLine}`" },
                Show = Look("You know one point on the beam. How do you get its gradient from the radius MP?", () => toP.Visible = true), Prove = Look("Your line lies along the lower side of the beam.", () => toP.Visible = square.Visible = true)
            }.Known("used-radius-gradient", Line(M1, Py - M1 * Px), "That is the line MP. The beam is perpendicular to it.").Known("sign-of-gradient", Line(-M2, Py + M2 * Px), "Check the sign of the gradient. Does the beam go up or down from left to right?")
             .Known("only-the-sign", Line(-M1, Py + M1 * Px), "Turn the gradient upside down AND change its sign.").Known("used-centre", Line(M2, b - M2 * a), "That line goes through M. Substitute the coordinates of P.").Known("sign-of-c", Line(M2, -C), "The gradient is right. Substitute P again to find `c`."));

            Questions.Add(foot = new Question
            {
                Number = "1.3", Concept = "Where a line cuts the x-axis", Marks = 2, Level = 2, Ask = "Calculate the coordinates of D.",
                Reply = Reply.Point(D, 0),
                Follow = () => line.Missed && Typed(line) is (double, double) own && Math.Abs(own.m) > 1e-9 && Near(-own.c / own.m) is Fraction x ? Reply.Point(x, 0) : null,
                Working = () => new[] { $"At D `y = 0`: `0 = {Sum((M2, "x"), (C, ""))}`", $"`x = {D}`, so `D{Point(D, 0)}`" },
                Show = Look("D lies on the ground. What is its `y`-coordinate?"), Prove = Look("Read the foot of the beam on the x-axis.")
            }.Known("y-intercept", Point(0, C), "That is where the beam's line cuts the `y`-axis. On the ground, `y = 0`.").Known("swapped", Point(0, D), "Write the `x`-coordinate first.").Known("sign", Point(-D, 0), "Check your signs when you solve for `x`."));

            Questions.Add(length = new Question
            {
                Number = "1.4", Concept = "Length of a side", Marks = 2, Level = 2, Unit = "units", Ask = "Calculate the length of PD. Leave your answer in simplest surd form if necessary.",
                Reply = Reply.Exact(AnalyticalTools.Root(PD2), simplest: true),
                Follow = () => WrongPlace(foot) is (Fraction, Fraction) w ? Reply.Exact(AnalyticalTools.Root(Far2(Px, Py, w.x, w.y)), simplest: true) : null,
                Working = () => new[] { $"`PD = sqrt(({D} - {Sub(Px)})^2 + (0 - {Py})^2)`", $"`PD = {(AnalyticalTools.Root(PD2) == $"sqrt({PD2})" ? "" : $"sqrt({PD2}) = ")}{AnalyticalTools.Root(PD2)}`" },
                Show = Look("Use the coordinates of P and D.", Triangle), Prove = Look("Count the units across and down from P to D, and use Pythagoras.", Triangle)
            }.Known("length-of-md", AnalyticalTools.Root(MD2), "That is the length of MD. Use the coordinates of P.").Known("no-root", $"{PD2}", "That is `PD^2`. Take the square root."));

            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Area of a right-angled triangle", Marks = 2, Level = 2, Unit = "square units", Ask = "Calculate the area of triangle MPD.",
                Reply = Reply.Exact(Area, rounded: 2), Follow = () => length.Missed && !double.IsNaN(length.TypedValue) && length.TypedValue > 0 ? Reply.Exact($"({length.Typed.Replace("−", "-")}) * sqrt({R2})/2", rounded: 2) : null,
                Working = () => new[] { $"Area `= 1/2 * MP * PD = 1/2 * {Exact.Root((long)R2)} * {(PD2.IsWhole ? AnalyticalTools.Root(PD2) : $"({AnalyticalTools.Root(PD2)})")}`", $"Area `= {Area}`" },
                Show = Look("The angle at P is 90°. Which two sides can be the base and the height?", Triangle), Prove = Look("MP is a radius, and it is the perpendicular height on the base PD.", Triangle)
            }.Known("forgot-half", $"{Area * 2}", "That is the area of a rectangle with the sides MP and PD. Take half of it.").Known("used-md", $"sqrt({R2 * R2 * (1 + K * K)})/2", "MD is not perpendicular to MP. The right angle is at P."));

            double half = AtT(K.Value), full = Deg(K.Value);
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Angle in a triangle with two radii", Marks = 5, Level = 3, Unit = "°", Ask = "PT is drawn. Calculate the size of `P hat(T) M`. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(half, 1), Follow = () => length.Missed && length.TypedValue > 0 ? Reply.Rounded(AtT(length.TypedValue / R), 1) : null,
                Working = () => new[] { $"In triangle MPD: `tan P hat(M) D = PD/MP = {K}`", $"`P hat(M) D = {Fixed(full, 2)}°`", "`MP = MT` (radii)", "`P hat(T) M = M hat(P) T` (∠s opp equal sides)", $"`P hat(T) M = (180° - {Fixed(full, 2)}°)/2 = {Fixed(half, 1)}°` (sum of ∠s in `tri`)" },
                Show = Look("Look at triangle MPT. What do you know about MP and MT? You can find the angle at M in the large triangle MPD.", () => { Triangle(); chord.Visible = true; }), Prove = Look("MP and MT are radii, so triangle MPT has two equal angles, at P and at T.", () => { toP.Visible = chord.Visible = true; })
            }.Known("angle-at-centre", Fixed(full, 1), "That is the angle at M. Go on: triangle MPT has two equal sides.").Known("angle-at-foot", Fixed(90 - full, 1), "That is the angle at D, between the beam and MD. You need the angle at T in triangle MPT.")
             .Known("not-halved", Fixed(180 - full, 1), "That is the sum of the angles at P and T. The two angles are equal.").Known("tan-upside-down", Fixed(AtT(1 / K.Value), 1), "In triangle MPD, which side is opposite the angle at M?"));

            Fraction cx = (a + D) / 2, cy = new Fraction(b, 2), quarter = MD2 / 4;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Circle through the corners of a triangle", Marks = 4, Level = 4, Ask = "Determine the equation of the circle that passes through M, P and D. Write it in the form `(x - a)^2 + (y - b)^2 = r^2`.",
                Reply = Reply.Equation(Centred(cx, cy, quarter)),
                Follow = () => WrongPlace(foot) is (Fraction, Fraction) w ? Reply.Equation(Centred((a + w.x) / 2, (b + w.y) / 2, Far2(a, b, w.x, w.y) / 4)) : null,
                Working = () => new[] { "`M hat(P) D = 90°`, so MD is a diameter (converse ∠s in semi-circle)", $"The centre is the midpoint of MD: `(({a} + {Sub(D)})/2 ; ({b} + 0)/2) = {Point(cx, cy)}`", $"`MD^2 = ({D} - {Sub(a)})^2 + (0 - {b})^2 = {MD2}`, so `r^2 = {MD2}/4 = {quarter}`".Replace($"{MD2}/4", MD2.IsWhole ? $"{MD2}/4" : $"1/4 * {MD2}"), $"`{Centred(cx, cy, quarter)}`" },
                Show = Look("The angle at P is 90°. What must MD be in the circle through M, P and D?", Triangle), Prove = Look("MD is a diameter of the green circle, and its centre is the midpoint of MD. The ground hides the lower part of the circle.", () => { Triangle(); round.Visible = mid.Visible = true; All(); })
            }.Known("diameter-as-radius", Centred(cx, cy, MD2), "The centre is right. You used the diameter MD as the radius.").Known("half-of-the-square", Centred(cx, cy, MD2 / 2), "The centre is right. The radius is half of MD, so `r^2` is `MD^2` divided by 4.")
             .Known("signs-of-centre", Centred(-cx, -cy, quarter), "The radius is right. Check the signs in the brackets.").Known("pd-as-diameter", Centred((Px + D) / 2, new Fraction(Py, 2), PD2 / 4), "That circle has PD as a diameter. Which side lies opposite the right angle?"));
        }
    }
}
