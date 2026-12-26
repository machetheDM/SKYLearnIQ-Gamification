using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// Two rubber wheels in a workshop. The second wheel turns only when the two circles touch. The learner compares the distance
    /// between the centres with the sum and the difference of the radii. 1 unit is 10 cm, and the plane stands upright.
    /// </summary>
    public class TwoCircles : MathsActivity
    {
        const string One = "DC2626", Two = "1D4ED8", InkOne = "F87171", InkTwo = "7DB4FF", Green = "047857", Grey = "475569"; const double Deep = 0.35;
        Plane plane; LabSlider radius, place; Handle grip; Prop big, hoop, small, motor, axle; Outline edge1, edge2, way1, way2, gap, rail; Spot m, n, touch; readonly Spot[] cuts = new Spot[2];
        int round; bool atRounds = true, known = true, ring, on, jam; double turned, turnedToo, time; Func<string> formula = () => ""; readonly HashSet<int> kept = new HashSet<int>(), ran = new HashSet<int>();
        Fraction mx, my, R, nx, ny; readonly (Fraction mx, Fraction my, Fraction R, Fraction nx, Fraction ny, Fraction r)[] set = new (Fraction, Fraction, Fraction, Fraction, Fraction, Fraction)[3];

        public override string Id => "two-circles";
        public override string Title => "Make the wheels turn";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "A motor turns the red wheel. The blue wheel turns only if it touches the red one. Compare the distance between the centres, MN, with the two radii: when do two circles touch, cut or miss each other?";
        public override string[] Method => new[]
        {
            "Read the task. Change the radius of the blue wheel, or move its centre with the blue grip.",
            "Compare MN with the two radii at the bottom of the scene. Calculate first, and then set the wheel.",
            "Press Start the motor. Does the blue wheel turn, does it stand still, or do the wheels jam?",
            "Do the three tasks and record them. In the second task the red wheel is a ring, and the blue wheel is inside it."
        };
        public override string Model => "Real rubber wheels are pressed against each other a little, so that they don't slip. 1 unit is 10 cm. Real gears have teeth, but their pitch circles touch in the same way.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`(x - a)^2 + (y - b)^2 = r^2`" };

        protected override void Build()
        {
            Scene.Room = "AnalyticalWorkshop"; plane = new Plane(Scene, -8, 8, -5.4, 6) { StepX = 1, StepY = 1, Board = null };
            motor = Scene.Add("AnalyticalMotor"); axle = Scene.Add("AnalyticalAxle"); big = Scene.Add("AnalyticalWheel"); hoop = Scene.Add("AnalyticalHoop"); small = Scene.Add("AnalyticalWheel"); big["Body"].Colour = hoop["Hoop"].Colour = "EF9A9A"; small["Body"].Colour = "93B4F0";
            rail = plane.Line(Grey); rail.Dashed = true; rail.Pixels = 2.5; edge1 = plane.Circle(One, 0, 0, 1); edge2 = plane.Circle(Two, 0, 0, 1); way1 = plane.Line(One); way2 = plane.Line(Two); way1.Pixels = way2.Pixels = 4.5; gap = plane.Line(Grey); gap.Dashed = true; gap.Pixels = 3;
            m = plane.Spot(One, 0, 0, "M", 120); n = plane.Spot(Two, 0, 0, "N", 60); touch = plane.Spot(Green, 0, 0); touch.Pixels = 6; for (int i = 0; i < 2; i++) cuts[i] = plane.Spot("0F172A", 0, 0, "AB".Substring(i, 1), 60);

            radius = Slider("radius", "Radius of the blue wheel `r`", 0.5, 7, 0.5, 1, "", Off); place = Slider("place", "Blue wheel, left or right (`x`)", -7, 7, 0.5, 0, "", () => { nx = Fr(place.Value); Off(); });
            radius.Visible = () => free == 1; place.Visible = () => free == 2; grip = plane.Grip("place", "centre of the blue wheel", 0, 0, (x, y) => place.Set(x), 0.5, "2563EB");
            var start = Button("start", "Start the motor", Start, true); start.Visible = () => atRounds && !kept.Contains(round); start.Text = () => on || jam ? "Stop the motor" : "Start the motor";
            Button("next", "Next task", () => { round = Math.Min(2, round + 1); Work(); }, true).Visible = () => atRounds && round < 2 && kept.Contains(round);
            Button("back", "Back to the wheels", Work, true).Visible = () => !atRounds;
            Read("MN", () => known && (both || showN) ? $"`{AnalyticalTools.Root(MN2)}`" : "?"); Read("The circles", () => known && both ? Says : "?"); Formula = () => formula();
            Table.Columns = new[] { new Column("Task", "", 0), new Column("Red `R`"), new Column("Blue `r`"), new Column("MN"), new Column("The circles touch from") }; Choose(); Ask(); Work();
        }
        int free;                                                               // 1: the learner sets the radius, 2: the place, 0: nothing

        Fraction Small => Fr(radius.Value); Fraction MN2 => Far2(mx, my, nx, ny); double MN => Math.Sqrt(MN2.Value);
        double surdBig, surdSmall;                                              // radii that are roots, in some questions; 0 if not used
        double Big => surdBig > 0 ? surdBig : R.Value; double Little => surdSmall > 0 ? surdSmall : radius.Value;
        static bool Near(double a, double b) => Math.Abs(a - b) < 1e-7;
        bool Outside => Near(MN, Big + Little); bool Inside => Near(MN, Math.Abs(Big - Little)) && MN > 0; bool Touching => ring ? Inside && Little < Big : Outside;
        bool Cutting => MN < Big + Little - 1e-7 && MN > Math.Abs(Big - Little) + 1e-7;
        string Says => Outside ? "touch from outside" : Inside ? "touch from inside" : Cutting ? "cut in two points" : MN > Big + Little ? "lie apart" : "one inside the other";
        static string Ink(string c, object t) => $"col({c} ; {t})";
        static string D(Fraction f) => Num(f.Value);
        static string Sign(double a, double b) => Math.Abs(a - b) < 1e-9 ? "=" : a < b ? "<" : ">";
        /// <summary>MN compared with the sum of the radii, or with their difference for a wheel in a ring.</summary>
        string Compare(bool less) { double to = less ? (R - Small).Value : (R + Small).Value; return $"`MN {Sign(MN, to)} {Ink(InkOne, "R")} {(less ? "-" : "+")} {Ink(InkTwo, "r")}`{Apart}`{(IsSquare(MN2.Top * MN2.Low) ? Num(MN) : Fixed(MN, 2))} {Sign(MN, to)} {Ink(InkOne, D(R))} {(less ? "-" : "+")} {Ink(InkTwo, D(Small))}`"; }

        int Pick(int low, int high) => Random.Next(low, high + 1); int Flip => Random.Next(2) * 2 - 1;
        void Choose()
        {
            int a, b, h, v; bool In(double x, double y, double r) => Math.Abs(x) + r <= 7.8 && y - r >= -5.2 && y + r <= 5.8;
            do { a = Pick(-5, 3); b = Pick(-3, 4); (h, v) = Random.Next(2) == 0 ? (3, 4) : (4, 3); h *= Flip; v *= Flip; R = new Fraction(Pick(3, 7), 2); } while (!In(a, b, R.Value) || !In(a + h, b + v, 5 - R.Value) || a == 0 && b == 0); set[0] = (a, b, R, a + h, b + v, 5 - R);
            do { a = Pick(-2, 2); b = Pick(0, 1); R = new Fraction(Pick(8, 9), 2); } while (!In(a, b, R.Value)); var (p, q) = Random.Next(2) == 0 ? (new Fraction(3, 2), (Fraction)2) : ((Fraction)2, new Fraction(3, 2)); set[1] = (a, b, R, a + p * Flip, b + q * Flip, R - new Fraction(5, 2));
            do { a = Pick(-4, 4); b = Pick(-2, 3); v = Random.Next(2) == 0 ? 3 : 4; h = 7 - v; v *= Flip; h *= Flip; R = new Fraction(Pick(4, 7), 2); } while (!In(a, b, R.Value) || !In(a + h, b + v, 5 - R.Value) || R == set[0].R); set[2] = (a, b, R, a + h, b + v, 5 - R);
        }

        // ---- the scene
        void Wheels(Fraction a, Fraction b, Fraction big1, Fraction c, Fraction d, Fraction little, bool isRing) { mx = a; my = b; R = big1; nx = c; ny = d; radius.Value = little.Value; ring = isRing; place.Value = c.Value; }
        void Clear() { on = jam = showN = false; surdBig = surdSmall = 0; free = 0; known = true; line = null; rail.Visible = false; rail.Dashed = true; rail.Pixels = 2.5; both = true; formula = () => ""; m.Name.Text = "`M`"; n.Name.Text = "`N`"; }
        (Fraction g, Fraction c)? line; bool both, showN;
        void Off() { on = jam = false; }

        void Work()
        {
            Clear(); atRounds = true; var s = set[round]; bool done = kept.Contains(round); Wheels(s.mx, s.my, s.R, s.nx, s.ny, s.r, round == 1); free = round == 2 ? 2 : 1; formula = () => Compare(ring);
            if (!done) { if (round < 2) radius.Value = round == 1 ? 0.5 : s.r.Value > 2 ? 1 : 3; else { place.Value = s.nx.Value > s.mx.Value ? Math.Min(7, s.mx.Value + 6) : Math.Max(-7, s.mx.Value - 6); nx = Fr(place.Value); } }
            if (round == 2) { rail.To((-8, s.ny.Value), (8, s.ny.Value)); rail.Visible = true; }
            m.Name.Text = $"`M({D(mx)} ; {D(my)})`";
            Message = done ? round < 2 ? "This task is done. Press Next task." : "All the wheels turn. Answer the questions." : round == 0 ? $"Task 1. The red wheel has a radius of {Quest.Text.Num(R.Value)}. Both centres are fixed. How large must the blue wheel be, so that the two only touch?"
                : round == 1 ? $"Task 2. The red wheel is now a ring with a radius of {Quest.Text.Num(R.Value)}. How large must the blue wheel be to touch the ring from inside?" : $"Task 3. The radii are {Quest.Text.Num(s.R.Value)} and {Quest.Text.Num(s.r.Value)}. Move the blue wheel along the dashed rail until the wheels touch.";
        }

        void Start()
        {
            if (on || jam) { Off(); return; } double sum = (R + Small).Value, less = (R - Small).Value;
            if (Touching) { on = true; ran.Add(round); Message = ring ? "The wheel touches the ring from inside, and both turn the same way. Record it." : "The wheels touch, and they turn in opposite directions. Record it."; }
            else if (ring ? MN < less : MN > sum) { on = true; Message = $"There is a gap of {Num((ring ? less - MN : MN - sum), 2)} between the {(ring ? "wheel and the ring" : "wheels")}. The blue wheel stands still."; }
            else { jam = true; Message = "The wheels jam: the circles overlap. Real wheels can't cut each other."; }
        }

        protected override void Tick(double dt)
        {
            time += dt; plane.Fill(66, 58); double r = Little, X = mx.Value, Y = my.Value, x = nx.Value, y = ny.Value, rr = Big, d = MN, ux = d > 1e-9 ? (x - X) / d : 1, uy = d > 1e-9 ? (y - Y) / d : 0;
            if (on) { turned += dt * 100 / Math.Max(1, rr) * 1.6; if (Touching) turnedToo += dt * 100 / Math.Max(1, rr) * 1.6 * rr / r * (ring ? 1 : -1); } double shake = jam ? 1.2 * Math.Sin(time * 40) : 0;
            big.Visible = !ring; hoop.Visible = ring; big.At = hoop.At = new V3(X, Y, Deep); big.Scale = hoop.Scale = rr; motor.At = new V3(X, Y, Deep); motor.Visible = !ring; big.Turn = hoop.Turn = new V3(0, 0, turned % 360 + shake);
            small.Visible = axle.Visible = both; small.At = axle.At = new V3(x, y, Deep); small.Scale = r; small.Turn = new V3(0, 0, turnedToo % 360 - shake);
            // Wheels of different sizes stay equally thick.
            foreach (var w in new[] { big, small }) foreach (var part in new[] { "Tyre", "Body", "Mark" }) w[part].Scale = new V3(1, 1, 1 / Math.Max(0.5, w.Scale)); hoop["Hoop"].Scale = new V3(1, 1, 1 / Math.Max(0.5, rr));
            edge1.Points = Plane.Round(X, Y, rr); edge2.Points = Plane.Round(x, y, r); edge2.Visible = both; n.Visible = both || showN; edge1.Colour = jam && time % 0.4 < 0.2 ? "0F172A" : One; m.To(X, Y); n.To(x, y); n.Name.Text = known ? $"`N({D(nx)} ; {D(ny)})`" : "`N`"; m.Name.Side = Math.Atan2(-uy, -ux) * 180 / Math.PI; n.Name.Side = m.Name.Side + 180;
            bool ways = both && known; way1.Visible = way2.Visible = ways; way1.To((X, Y), (X + ux * rr, Y + uy * rr)); double side = ring ? 1 : -1, nudge = Cutting || ring ? 0.09 : 0; way2.To((x - uy * nudge, y + ux * nudge), (x + side * ux * r - uy * nudge, y + side * uy * r + ux * nudge));
            gap.Visible = ways && (ring ? d + r < rr - 1e-9 : d > rr + r + 1e-9) || showN; if (showN) gap.To((X, Y), (x, y)); else gap.To((X + ux * rr, Y + uy * rr), (x + side * ux * r, y + side * uy * r)); touch.Visible = ways && Touching; touch.To(X + ux * rr, Y + uy * rr);
            for (int i = 0; i < 2; i++)
            {
                cuts[i].Visible = false; if (line != null || !ways || !Cutting) continue; double along = (d * d + rr * rr - r * r) / (2 * d), off = Math.Sqrt(Math.Max(0, rr * rr - along * along)) * (i == 0 ? 1 : -1); cuts[i].Visible = true; cuts[i].To(X + ux * along - uy * off, Y + uy * along + ux * off); cuts[i].Name.Side = Math.Atan2(ux * off, -uy * off) * 180 / Math.PI;
            }
            if (line != null) { var (g, c) = line.Value; rail.Points = Across(plane, 0, c.Value, 1, g.Value); rail.Visible = true; rail.Dashed = false; rail.Pixels = 4; if (known) { double k = Y - c.Value - g.Value * X, w = 1 + g.Value * g.Value, foot = X + g.Value * k / w, half = Math.Sqrt(Math.Max(0, rr * rr / w - k * k / (w * w))); for (int i = 0; i < 2; i++) { double at = foot + (i == 0 ? -half : half); cuts[i].Visible = true; cuts[i].To(at, g.Value * at + c.Value); cuts[i].Name.Side = i == 0 ? 160 : -20; } } }
            grip.Visible = free == 2; plane.Put(grip, x, y);
        }

        protected override Cell[] Measure()
        {
            if (!atRounds) { Message = "Press Back to the wheels first."; return null; } if (kept.Contains(round)) { Message = "This task is recorded already."; return null; }
            if (!Touching) { Message = ring ? "The wheel does not touch the ring from inside yet. Compare MN with R − r." : "The wheels do not only touch yet. Compare MN with R + r."; return null; }
            if (!on) { Message = "The circles touch. Start the motor to test it."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next task." : "All the wheels turn. Go to the questions."; return new Cell[] { round + 1, D(R), D(Small), Num(MN), ring ? "inside: `MN = R - r`" : "outside: `MN = R + r`" };
        }

        // ---- the questions
        Action Look(string say, Action todo) => () => { Clear(); atRounds = false; todo(); Message = say; };
        static string Circle(int a, int b, Fraction r2) => $"{(a == 0 ? "x^2" : $"({Shift("x", a)})^2")} + {(b == 0 ? "y^2" : $"({Shift("y", b)})^2")} = {r2}";
        static string P(int x, int y) => Point((Fraction)x, (Fraction)y);

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "When two circles cut", Marks = 1, Level = 1, Uses = new[] { "radius" }, Ask = "Two circles with centres M and N have radii `R` and `r`, with `R > r`. When do they cut each other in two points?",
                Options = new[] { "When `R - r < MN < R + r`", "When `MN > R + r`", "When `MN = R + r`", "When `MN < R - r`" }, Why = "At `MN = R + r` they touch from outside, and at `MN = R - r` from inside. Between these two distances they cut.",
                Slips = { new Slip { Option = 1, Code = "apart", Help = "Then the centres are too far apart for the circles to meet." }, new Slip { Option = 2, Code = "touching", Help = "Then they touch in one point only." }, new Slip { Option = 3, Code = "inside", Help = "Then the small circle lies inside the large one." } },
                Show = Look("Change the radius of the blue wheel. For which sizes do you see two common points, A and B?", () => { Wheels(-2, 0, 3, 2, 0, new Fraction(1, 2), false); free = 1; formula = () => $"`{Ink(InkOne, "R")} - {Ink(InkTwo, "r")} = {D(R - Small)}`{Apart}`MN = 4`{Apart}`{Ink(InkOne, "R")} + {Ink(InkTwo, "r")} = {D(R + Small)}`"; }),
                Prove = Look("Here MN is more than R − r and less than R + r.", () => { Wheels(-2, 0, 3, 2, 0, 2, false); formula = () => $"`3 - 2 < 4 < 3 + 2`"; })
            });

            // Two circles from their equations: the distance first, and then the conclusion.
            int a, b, c, d, r1, r2, d2, kind = Random.Next(4); bool Good() { double mn = Math.Sqrt(d2); return kind == 0 ? d2 == (r1 + r2) * (r1 + r2) : kind == 1 ? d2 == (r1 - r2) * (r1 - r2) : kind == 2 ? mn < r1 + r2 - 0.25 && mn > r1 - r2 + 0.25 : mn > r1 + r2 + 0.25 && mn < r1 + r2 + 2; }
            do { a = Pick(-5, 5); b = Pick(-3, 4); c = Pick(-6, 6); d = Pick(-4, 5); r1 = Pick(2, 6); r2 = Pick(1, 3); d2 = (a - c) * (a - c) + (b - d) * (b - d); } while (r1 <= r2 || a == c && kind != 1 || b == d && kind != 1 || a == 0 || c == 0 || d2 == 0 || !Good() || Math.Abs(a) + r1 > 7.8 || b - r1 < -5.3 || b + r1 > 5.9 || Math.Abs(c) + r2 > 7.8 || d - r2 < -5.3 || d + r2 > 5.9 || kind > 1 && (IsSquare(d2) || Surd(d2).outside > 1));
            string what = $"`{Circle(a, b, r1 * r1)}` and `{Circle(c, d, r2 * r2)}`"; void Centres(bool named) { Wheels(a, b, r1, c, d, r2, kind == 1); known = named; both = false; showN = true; if (named) m.Name.Text = $"`M{P(a, b)}`"; } void Pair(bool all) { Wheels(a, b, r1, c, d, r2, kind == 1); known = both = all; showN = !all; if (all) formula = kind == 2 ? () => $"`{Ink(InkOne, r1)} - {Ink(InkTwo, r2)} < {Num(Math.Sqrt(d2), 2)} < {Ink(InkOne, r1)} + {Ink(InkTwo, r2)}`" : (Func<string>)(() => Compare(kind == 1)); }
            Questions.Add(new Question
            {
                Concept = "Distance between the centres", Marks = 2, Level = 2, Unit = "units", Ask = $"Two circles have the equations {what}. Calculate the distance between their centres. Leave your answer in simplest surd form if necessary.",
                Reply = Reply.Exact(Exact.Root(d2), simplest: true), Working = () => new[] { $"The centres are `M{P(a, b)}` and `N{P(c, d)}`.", $"`MN = sqrt(({c} - {Sub(a)})^2 + ({d} - {Sub(b)})^2) = sqrt({d2})`" + (Exact.Root(d2) == $"sqrt({d2})" ? "" : $" `= {Exact.Root(d2)}`") },
                Show = Look("First read the two centres from the equations. Watch the signs.", () => Centres(false)), Prove = Look("MN joins the two centres.", () => Centres(true))
            }.Known("signs", Exact.Root((a + c) * (a + c) + (b + d) * (b + d)), "Subtract the coordinates of the centres. Watch out for minus a negative number.").Known("no-root", $"{d2}", "That is `MN^2`. Take the root."));
            string mnText = $"MN = {Exact.Root(d2)}"; int sum = r1 + r2, less = r1 - r2; string[] says =
            {
                $"They touch from outside: `{(kind == 0 ? mnText : "MN")} = {r1} + {r2}`", $"They touch from inside: `{(kind == 1 ? mnText : "MN")} = {r1} - {r2}`", $"They cut in two points: MN lies between {less} and {sum}", $"They have no common point: MN is more than {r1} + {r2}"
            };
            Questions.Add(new Question
            {
                Concept = "Position of two circles", Marks = 2, Level = 3, KeepOrder = true, Ask = "How do these two circles lie? Choose the answer with the right reason.", Options = says, Right = kind,
                Why = $"`{mnText}`" + (IsSquare(d2) ? "" : $" is about {Num(Math.Sqrt(d2), 2)}") + $", the sum of the radii is {sum} and their difference is {less}.", Slips = Enumerable.Range(0, 4).Where(i => i != kind).Select(i => new Slip { Option = i, Code = "wrong-position", Help = $"Compare MN with two numbers: {r1} + {r2} and {r1} − {r2}." }).ToList(),
                Prove = Look(new[] { "The wheels touch in one point, and they can turn.", "The small wheel touches the ring from inside.", "The circles have two common points.", "There is a gap between the circles." }[kind], () => Pair(true))
            });

            // Radii and distance with the same root, and the first circle in expanded form.
            int s, p, q, t, i1, i2, j1, j2, R2; bool within; do { within = Random.Next(2) == 0; (p, q) = new[] { (1, 1), (1, 2), (2, 1) }[Random.Next(3)]; s = p * p + q * q; p *= Flip; q *= Flip; int far = Pick(1, 4); t = Pick(1, 3); i1 = Pick(-4, 4); i2 = Pick(-2, 3); j1 = i1 + p * far; j2 = i2 + q * far; R2 = within ? t - far : far - t; }
            while (i1 == 0 || i2 == 0 || R2 < 1 || within && t < 2 || !Fits(i1, i2, t * Math.Sqrt(s)) || !Fits(j1, j2, R2 * Math.Sqrt(s)) || i1 * i1 + i2 * i2 == t * t * s || R2 == t); string answer = Exact.Root(R2 * R2 * s); int mn = within ? t - R2 : R2 + t;
            static bool Fits(double x, double y, double r) => Math.Abs(x) + r <= 7.9 && y - r >= -5.4 && y + r <= 6;
            string first = $"{Sum((1, "x^2"), (1, "y^2"), (-2 * i1, "x"), (-2 * i2, "y"), (i1 * i1 + i2 * i2 - t * t * s, ""))} = 0";
            Questions.Add(new Question
            {
                Concept = "Radius of a circle that touches", Marks = 3, Level = 3, Unit = "units", Ask = $"The circle with centre M is `{first}`. A smaller or larger circle with centre `N{P(j1, j2)}` touches it from {(within ? "INSIDE" : "OUTSIDE")}. Calculate the radius of the circle with centre N. Leave your answer in simplest surd form.".Replace("A smaller or larger circle", within ? "A smaller circle" : "Another circle"),
                Reply = Reply.Exact(answer, simplest: true), Working = () => new[] { $"`{Circle(i1, i2, t * t * s)}`, so M is `{P(i1, i2)}` and `R = {Exact.Root(t * t * s)}`", $"`MN = {Exact.Root(mn * mn * s)}`", within ? $"`r = R - MN = {Exact.Root(t * t * s)} - {Exact.Root(mn * mn * s)} = {answer}`" : $"`r = MN - R = {Exact.Root(mn * mn * s)} - {Exact.Root(t * t * s)} = {answer}`" },
                Show = Look(within ? "The small wheel rolls inside the ring. Which two lengths on the line MN make up R?" : "On the line MN, the two radii lie end to end. What is their sum?", () => { Roots(i1, i2, t * Math.Sqrt(s), j1, j2, 1, within); known = both = false; showN = true; }),
                Prove = Look("The circles touch in one point on the line through M and N.", () => Roots(i1, i2, t * Math.Sqrt(s), j1, j2, R2 * Math.Sqrt(s), within))
            }.Known("sum-for-difference", Exact.Root((mn + t) * (mn + t) * s), "Draw the line MN with both radii on it. Must you add or subtract?").Known("distance-only", Exact.Root(mn * mn * s), "That is MN. Now use the radius of the first circle."));

            int f, g, h, l, big1; do { f = Pick(-4, 4); g = Pick(-2, 3); var (u, v) = Random.Next(2) == 0 ? (3, 4) : (4, 3); h = f + u * Flip; l = g + v * Flip; big1 = Pick(1, 3); } while (f == 0 || g == 0 || !Fits(f, g, big1) || !Fits(h, l, 1) || h == 0);
            Questions.Add(new Question
            {
                Concept = "Values of r for which circles cut", Marks = 3, Level = 4, Uses = new[] { "radius" }, Ask = $"The circle with centre `M{P(f, g)}` has a radius of {big1}. Another circle has its centre at `N{P(h, l)}` and the radius `r`. For which values of `r` do the two circles cut in two points?",
                Reply = Reply.Interval($"{5 - big1} < r < {5 + big1}"), Working = () => new[] { $"`MN = sqrt({(h - f) * (h - f)} + {(l - g) * (l - g)}) = 5`", $"They touch from outside if `r = 5 - {big1} = {5 - big1}`.", $"They touch from inside if `r = 5 + {big1} = {5 + big1}`.", $"`{5 - big1} < r < {5 + big1}`" },
                Show = Look("Let the blue wheel grow slowly. When does it touch the red circle for the first time, and when for the last time?", () => { Wheels(f, g, big1, h, l, new Fraction(1, 2), false); free = 1; }), Prove = Look("Between the two values the circles have two common points.", () => { Wheels(f, g, big1, h, l, 5 - big1 + new Fraction(1, 2), false); free = 1; })
            }.Known("touching-included", $"{5 - big1} <= r <= {5 + big1}", "Your numbers are right. How many common points are there at the end values?").Known("only-outside", $"r > {5 - big1}", "If `r` becomes very large, the red circle lies inside the other one. So there is a largest value too."));

            // A belt along y = x + k that cuts a wheel in two points with whole coordinates.
            int w1, w2, e1, e2, k2; do { w1 = Pick(-4, 4); w2 = Pick(-2, 3); (e1, e2) = new[] { (2, 1), (1, 2), (3, 1), (1, 3), (3, 2), (2, 3), (-1, 3), (3, -1), (-1, 2), (2, -1) }[Random.Next(10)]; k2 = w2 + e2 - w1 - e1; } while (w1 == 0 || w2 == 0 || k2 == 0 || !Fits(w1, w2, Math.Sqrt(e1 * e1 + e2 * e2)) || w1 + e1 == -(w1 - e2)); int x1 = w1 + e1, x2 = w1 - e2, wr = e1 * e1 + e2 * e2; string belt = AnalyticalTools.Line(1, k2);
            int qb = -(x1 + x2), qc = x1 * x2;
            Questions.Add(new Question
            {
                Concept = "Where a line cuts a circle", Marks = 3, Level = 2, Ask = $"A straight belt runs along the line `{belt}`. It cuts the edge of the wheel `{Circle(w1, w2, wr)}` in A and B. Calculate the `x`-coordinates of A and B.",
                Reply = Reply.Values($"x = {x1} or x = {x2}"), Working = () => new[] { $"Substitute `{belt}`: `({Shift("x", w1)})^2 + ({Shift("x", w2 - k2)})^2 = {wr}`", $"`{Sum((2, "x^2"), (2 * qb, "x"), (2 * qc, ""))} = 0`, so `{Sum((1, "x^2"), (qb, "x"), (qc, ""))} = 0`", $"`{(x1 == 0 ? "x" : Factor("x", x1))}{(x2 == 0 ? "x" : Factor("x", x2))} = 0`", $"`x = {x1}` or `x = {x2}`" },
                Show = Look("At A and B both equations are true. So substitute the line into the circle.", () => { Roots(w1, w2, Math.Sqrt(wr), w1, w2, 1, false); both = false; line = (1, k2); known = false; }), Prove = Look("Read the x-coordinates of A and B on the axis.", () => { Roots(w1, w2, Math.Sqrt(wr), w1, w2, 1, false); both = false; line = (1, k2); })
            }.Known("signs", $"x = {-x1} or x = {-x2}", "The factors are right. Each factor must be 0 at its own `x`-value."));
        }
        /// <summary>Two wheels with radii that are roots.</summary>
        void Roots(int a, int b, double big1, int c, int d, double little, bool isRing) { Wheels(a, b, 1, c, d, 1, isRing); surdBig = big1; surdSmall = little; }
    }
}
