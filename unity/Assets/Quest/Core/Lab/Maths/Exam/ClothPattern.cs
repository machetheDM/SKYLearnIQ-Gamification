using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AnalyticalExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A pattern for printed cloth on a sheet of paper. A circle with centre P is reflected in the line y = k, and then moved to the side. A copy of the
    /// circle turns over the line, so that the learner sees why the distances stay the same. A trapezium ABCD stands on a chord of the circle.
    /// </summary>
    public class ClothPattern : MathsProblem
    {
        const string InkP = "1E3A8A", InkQ = "BE185D", InkR = "6D28D9", InkT = "0F766E", InkS = "B45309", Copy = "DC2626", Dark = "0F172A", Good = "047857", LightP = "7DB4FF", LightQ = "F9A8D4", LightR = "C4A5FD";
        int a, b, r2, k, h, way, by, near; (int x, int y) A, B, S, C, D; double unit;                // h = b − k; the image moves by units; near: it touches the first circle after so many units; way: 1 right, −1 left
        double R => Math.Sqrt(r2); int Qy => 2 * k - b; int Rx => a + way * by; double Gap => Math.Sqrt(by * by + 4 * h * h) - 2 * R; string Side => way > 0 ? "right" : "left"; string Root2 => $"sqrt({r2})";
        static Fraction Slope((int x, int y) p, (int x, int y) q) => new Fraction(q.y - p.y, q.x - p.x); static double Lean(Fraction m) { double t = Math.Atan(m.Value) * 180 / Math.PI; return t < 0 ? t + 180 : t; }
        static string At((int x, int y) p) => Point((Fraction)p.x, (Fraction)p.y);
        double AngleS => Math.Abs(Lean(Slope(S, A)) - Lean(Slope(S, B))); int Area => Math.Abs(C.x * (C.y - D.y));

        enum See { All, Turn, Quad, TurnC, Angle, Shift }
        See see; bool full; Plane plane; Outline circleP, circleQ, circleR, lineK, quad, triangle, sa, sb, pa, pb, link, gap; Spot sP, sQ, sR, sA, sB, sC, sD, sS, sC2; Name nameK; Shape sheet, copy, path, ball, mirror; LabChoice what; LabSlider turn, slide; Question radius, centre, image, shape, area, angle, apart, touch;

        public override string Id => "exam-analytical-moved-circle";
        public override string Title => "A pattern for shweshwe";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "Shapes in a cloth pattern are reflected and moved. Find the centre and the equation of a reflected circle, work with a trapezium and with an angle at the centre, and calculate how far two circles are from each other.";
        public override string[] Problem => new[]
        {
            "Nosipho designs patterns for shweshwe, the printed cotton cloth that is made in Zwelitsha in the Eastern Cape. She draws on paper with axes, and 1 unit is 1 cm.",
            $"She draws the circle with centre P and equation `{Centred(a, b, r2)}`. The points `A{At(A)}`, `B{At(B)}` and `S{At(S)}` lie on this circle.",
            $"Then she draws the quadrilateral ABCD, with `C{At(C)}` and `D{At(D)}`.",
            "A cloth pattern repeats its shapes. So she reflects some shapes in a line, and moves others to the side."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 4", "NSC May/June 2025 P2, question 3", "NSC November 2023 P2, question 3", "NSC May/June 2022 P2, question 3", "NSC November 2021 P2, question 4", "NSC May/June 2021 P2, question 4" };
        public override string Model => "The red copy turns over the line through the air, to show that each point ends at the same distance on the other side. A reflection itself has no turning: it only gives the image.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`m = tan theta`", "Area of a triangle `= 1/2 * \"base\" * \"height\"`" };

        void Choose()
        {
            var kinds = new[] { (10, 1, 6), (10, 3, 2), (13, 2, 6), (13, 3, 4) };                    // r² − h² is a square, so the last answer is whole
            var kind = kinds[0];
            for (int go = 0; ; go++)
            {
                // Some kinds fit on the paper only seldom, so each kind gets many tries.
                if (go % 4000 == 0) kind = kinds[Random.Next(kinds.Length)]; (r2, h, near) = kind; h *= Random.Next(2) * 2 - 1; way = Random.Next(2) * 2 - 1; by = near + 2 + Random.Next(3); a = Random.Next(-6, 7); b = Random.Next(-5, 6); k = b - h; if (a == 0 || b == 0 || k == 0 || Math.Abs(a) == Math.Abs(b) || a == k || Qy == 0 || Qy == -b || Rx == 0 || Gap < 0.5 || a == -3 && b == 4 || a == -1 && b == 3) continue;
                var on = Enumerable.Range(-4, 9).SelectMany(x => Enumerable.Range(-4, 9).Select(y => (x, y))).Where(o => o.x * o.x + o.y * o.y == r2).Select(o => (x: a + o.x, y: b + o.y)).ToArray(); A = on[Random.Next(on.Length)]; B = on[Random.Next(on.Length)]; S = on[Random.Next(on.Length)];
                if (A.x == B.x || A.y == B.y || A.x == S.x || A.y == S.y || B.x == S.x || B.y == S.y || (S.y - A.y) * (S.y - B.y) < 0 || A.x + B.x == 2 * a && A.y + B.y == 2 * b) continue;
                long Turned((int x, int y) p, (int x, int y) q, (int x, int y) o) => (long)(q.x - p.x) * (o.y - p.y) - (long)(q.y - p.y) * (o.x - p.x); if (AngleS >= 85 || AngleS < 20 || r2 == 10 && Math.Abs(AngleS - 45) < 1 || Math.Sign(Turned(A, B, S)) != Math.Sign(Turned(A, B, (a, b)))) continue;
                // DC is parallel to AB, and is twice, half as long again, or half as long. It lies on the other side of AB than P.
                int t = new[] { 1, 3, 4 }[Random.Next(3)]; if ((B.x - A.x) * t % 2 != 0 || (B.y - A.y) * t % 2 != 0) continue; D = (0, Random.Next(-8, 9)); C = ((B.x - A.x) * t / 2, D.y + (B.y - A.y) * t / 2);
                if (Math.Sign(Turned(A, B, D)) != -Math.Sign(Turned(A, B, (a, b))) || Math.Abs(Turned(A, B, D)) < 1.9 * Math.Sqrt(Math.Pow(A.x - B.x, 2) + Math.Pow(A.y - B.y, 2)) || Math.Abs(C.x) < 2 || D.y == 0 || C.y == 0 || A.x == D.x || B.x == C.x || C.y == D.y) continue;
                double Off((int x, int y) p, double x, double y) => Math.Sqrt((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)); if (Off(C, a, b) < R + 0.9 || Off(D, a, b) < R + 0.9 || new[] { A, B, S, D, (a, b) }.Any(o => Off(o, -C.x, C.y) < 1.2)) continue;
                double[] xs = { a - R, a + R, a, Rx - R, Rx + R, C.x, -C.x, 0 }, ys = { b - R, b + R, Qy - R, Qy + R, C.y, D.y, 0 }; if (xs.Max() - xs.Min() > 18 || ys.Max() - ys.Min() > 14.5) continue; double x0 = xs.Min() - 1.1, x1 = xs.Max() + 1.1, y0 = ys.Min() - 1.1, y1 = ys.Max() + 1.1;
                unit = Math.Min(10.4 / (y1 - y0), 13 / (x1 - x0)); plane = new Plane(Scene, x0, x1, y0, y1, unit, unit, new V3(-(x0 + x1) / 2 * unit, 0, -(y0 + y1) / 2 * unit), true) { StepX = 1, StepY = 1, TextX = v => Text.Num(Math.Round(v)) }; break;
            }
        }

        protected override void Build()
        {
            Scene.Room = "AnalyticalExamPatternTable"; Choose(); sheet = Scene.Shape("A9BEDC"); double m = 0.3; var low = plane.At(plane.X0, plane.Y0); var high = plane.At(plane.X1, plane.Y1); sheet.Boxes(new[] { (new V3(low.X - m, -0.1, low.Z - m), new V3(high.X + m, -0.02, high.Z + m)) });
            quad = plane.Polygon(InkT, "5EEAD4", A, B, C, D); triangle = plane.Polygon(InkS, "FDBA74", D, C, (-C.x, C.y)); quad.Alpha = triangle.Alpha = 0.35;
            lineK = plane.Line(Dark, (plane.X0, k), (plane.X1, k)); lineK.Dashed = true; circleP = plane.Circle(InkP, a, b, R); circleQ = plane.Circle(InkQ, a, Qy, R); circleR = plane.Circle(InkR, Rx, Qy, R); foreach (var o in new[] { circleP, circleQ, circleR }) o.Pixels = 4;
            sa = plane.Line(InkS, S, A); sb = plane.Line(InkS, S, B); pa = plane.Line(InkP, (a, b), A); pb = plane.Line(InkP, (a, b), B); link = plane.Line(Dark); link.Dashed = true; gap = plane.Line(Good); gap.Pixels = 8;
            Spot At(string ink, double x, double y, string name) { double t = Math.Atan2(y - b, x - a) * 180 / Math.PI; return plane.Spot(ink, x, y, name, t); }
            sP = plane.Spot(InkP, a, b, "P", 90); sQ = plane.Spot(InkQ, a, Qy, "Q", -90); sR = plane.Spot(InkR, Rx, Qy, "R", -90); sA = At(InkP, A.x, A.y, "A"); sB = At(InkP, B.x, B.y, "B"); sS = At(InkS, S.x, S.y, "S"); sC = At(InkT, C.x, C.y, "C"); sD = At(InkT, D.x, D.y, "D"); sC2 = plane.Spot(InkS, -C.x, C.y, "`C'`", C.x > 0 ? 180 : 0);
            nameK = plane.Name($"`y = {k}`", 0, 0, h > 0 ? -90 : 90, Dark); copy = Scene.Shape(Copy, 1, true); path = Scene.Shape("475569", 1, true); ball = Scene.Shape(Copy, 1, true).Ball(1, 14); mirror = Scene.Shape("E0F2FE", 0.4, true);

            what = Choice("what", "What do you turn over a line?", new[] { $"The circle, over `y = {k}`", "The point C, over the `y`-axis" }, () => { turn.Value = 0; see = what.Index == 0 ? See.Turn : See.TurnC; });
            turn = Slider("turn", "Turn the red copy over the line", 0, 180, 5, 0, "°", () => { if (turn.Value > Limit) turn.Value = Limit; see = what.Index == 0 ? See.Turn : See.TurnC; });
            slide = Slider("slide", $"Move the pink circle to the {Side}", 0, by + 2, 0.5, by, "units", () => see = See.Shift);
            Ask(); slide.Visible = () => touch.Closed; Read("The copy", () => $"turned {Num(turn.Value)}°"); ReadAfter(touch, "Between the circles", () => Between < 2 * R - 1e-9 ? "they cut" : Between < 2 * R + 1e-9 ? "they touch" : $"{Text.Num(Between - 2 * R, 2)} units");
            Formula = () => see == See.Shift && apart.Closed ? $"`PR = sqrt({Num(slide.Value)}^2 + {2 * Math.Abs(h)}^2)`" : see == See.Turn && image.Closed ? $"`col({LightQ} ; {Centred(a, Qy, r2)})`" : $"`col({LightP} ; {Centred(a, b, r2)})`";
            Message = "This is the pattern. Turn the red copy of the circle over the dashed line, and watch where it goes.";
        }
        double Between => Math.Sqrt(slide.Value * slide.Value + 4.0 * h * h); double Limit => (what.Index == 0 ? centre.Closed : area.Closed) ? 180 : 90;

        /// <summary>Only the part of the paper that a question needs, so that it is large enough on a phone. The origin is always in it.</summary>
        void Zoom()
        {
            var x = new List<double> { 0, a - R, a + R }; var y = new List<double> { 0, b - R, b + R };
            if (see == See.Turn || see == See.Shift) { y.Add(Qy - R); y.Add(Qy + R); } if (see == See.Shift) { x.Add(Rx - R); x.Add(Rx + R); }
            if (see == See.All || see == See.Quad || see == See.TurnC) { x.Add(C.x); y.Add(C.y); y.Add(D.y); if (see != See.All) x.Add(-C.x); } if (see == See.All) y.Add(k);
            plane.Window(x.Min() - 1.1, x.Max() + 1.1, y.Min() - 1.1, y.Max() + 1.1);
        }

        protected override void Pose(double dt)
        {
            Zoom(); plane.Fill(66, 62); bool lift = (see == See.Turn || see == See.TurnC) && turn.Value > 0 && turn.Value < 180; if (lift) { Scene.Pitch = 48; Scene.Distance *= 1.02; }
            bool moving = see == See.Turn || see == See.Shift, inside = see == See.Angle; quad.Visible = !moving && !inside && see != See.TurnC || see == See.TurnC && !full; quad.Alpha = see == See.Quad ? 0.55 : 0.3; triangle.Visible = see == See.TurnC && full; sC.Visible = sD.Visible = !moving && !inside; sA.Visible = sB.Visible = !moving; sS.Visible = see == See.All || inside; sa.Visible = sb.Visible = sS.Visible; pa.Visible = pb.Visible = inside;
            circleQ.Visible = sQ.Visible = centre.Closed && (see == See.All || see == See.Turn && turn.Value >= 180 || see == See.Shift); circleR.Visible = sR.Visible = link.Visible = see == See.Shift; double x = a + way * slide.Value; circleR.To(Plane.Round(x, Qy, R)); sR.To(x, Qy); link.To((a, b), (x, Qy)); circleQ.Pixels = see == See.Shift ? 1.5 : 4; if (see == See.Shift && slide.Value < 0.4) circleQ.Visible = sQ.Visible = false;
            double far = Between; gap.Visible = see == See.Shift && apart.Closed && far > 2 * R + 1e-6; if (gap.Visible) { double u = (x - a) / far, v = (Qy - b) / far; gap.To((a + u * R, b + v * R), (x - u * R, Qy - v * R)); }
            lineK.Visible = nameK.Visible = see != See.Quad && see != See.TurnC && !inside; lineK.To((plane.X0, k), (plane.X1, k)); nameK.To(a > (plane.X0 + plane.X1) / 2 ? plane.X0 + 1.4 : plane.X1 - 1.4, k); sC2.Visible = see == See.TurnC && area.Closed && turn.Value >= 180;
            Turned();
        }
        /// <summary>The copy on its way over the line. Every point keeps its distance from the line.</summary>
        void Turned()
        {
            bool one = see == See.Turn, two = see == See.TurnC; copy.Visible = one || two; copy.Colour = ball.Colour = turn.Value < 180 ? Copy : one ? InkQ : InkS; path.Visible = ball.Visible = mirror.Visible = one || two; if (!one && !two) return; double px = plane.Pixel;
            V3 Over(double x, double y, double degrees) { double t = degrees * Math.PI / 180, d = one ? y - k : x; var flat = one ? plane.At(x, k + d * Math.Cos(t), 5) : plane.At(d * Math.Cos(t), y, 5); return flat + V3.Up * (Math.Abs(d) * Math.Sin(t) * unit); }
            var points = one ? Plane.Round(a, b, R) : new (double x, double y)[] { D, C }; var line = points.Select(o => Over(o.x, o.y, turn.Value)).ToList(); if (one) line.Add(line[0]); copy.Tubes(new[] { (IList<V3>)line }, 1.8 * px, 6);
            double mx = one ? a : C.x, my = one ? b : C.y; ball.At = Over(mx, my, turn.Value); ball.Scale = V3.One * (6 * px); path.Visible = turn.Value > 0; if (path.Visible) path.Tubes(new[] { (IList<V3>)Enumerable.Range(0, 25).Select(i => Over(mx, my, turn.Value * i / 24)).ToList() }, 0.8 * px, 5);
            double high = 1.1, thin = 0.02; V3 from = one ? plane.At(plane.X0, k) : plane.At(0, plane.Y0), to = one ? plane.At(plane.X1, k) : plane.At(0, plane.Y1); mirror.Boxes(new[] { (new V3(from.X - (one ? 0 : thin), 0, from.Z - (one ? thin : 0)), new V3(to.X + (one ? 0 : thin), high, to.Z + (one ? thin : 0))) });
        }

        Action Look(string say, See what = See.All, double degrees = 0, double slid = -1, bool all = false) => () => { this.what.Index = what == See.TurnC ? 1 : 0; turn.Value = degrees; slide.Value = slid < 0 ? by : slid; see = what; full = all; Message = say; };

        void Ask()
        {
            Fraction mAB = Slope(A, B), mSA = Slope(S, A), mSB = Slope(S, B); double tA = Lean(mSA), tB = Lean(mSB); string One(double v) => Fixed(v, 1); string Two(double v) => Fixed(v, 2);
            Questions.Add(radius = new Question
            {
                Number = "1.1", Concept = "Radius from the centre form", Marks = 1, Level = 1, Ask = "Write down the length of the radius of the circle with centre P.", Reply = Reply.Exact(Root(r2), rounded: 2),
                Slips = { new Slip { Code = "gave-r-squared", Typed = () => $"{r2}", Help = "That is `r^2`. You still need the square root." }, new Slip { Code = "halved", Typed = () => $"{new Fraction(r2, 2)}", Help = "The right side of the equation is `r^2`, and not `2r`." } },
                Working = () => new[] { $"`r^2 = {r2}`, so `r = {Root(r2)}` units" }, Show = Look("Compare the equation with `(x - a)^2 + (y - b)^2 = r^2`."), Prove = Look($"The distance from P to A is `sqrt({Math.Abs(A.x - a)}^2 + {Math.Abs(A.y - b)}^2) = {Root(r2)}`.", See.Angle)
            });
            Questions.Add(centre = new Question
            {
                Number = "1.2", Concept = "The centre of a reflected circle", Marks = 2, Level = 1, Uses = new[] { "turn" }, Ask = $"Nosipho reflects the circle in the line `y = {k}`. Write down the coordinates of Q, the centre of the new circle.", Reply = Reply.Point(a, Qy),
                Slips = { new Slip { Code = "reflected-in-the-axis", Typed = () => Point(a, -b), Help = $"That is the reflection in the `x`-axis. The mirror here is the line `y = {k}`." }, new Slip { Code = "stopped-at-the-line", Typed = () => Point(a, k), Help = "This point is on the line itself. Go just as far on the other side of the line." }, new Slip { Code = "used-the-line-x", Typed = () => Point(2 * k - a, b), Help = $"`y = {k}` is a horizontal line. Which coordinate stays the same?" }, new Slip { Code = "both-changed", Typed = () => Point(-a, Qy), Help = "The `y`-coordinate is right. The mirror is a horizontal line, so P moves straight up or down." } },
                Working = () => new[] { $"P is {Math.Abs(h)} {(Math.Abs(h) == 1 ? "unit" : "units")} {(h > 0 ? "above" : "below")} the line `y = {k}`, so Q is {Math.Abs(h)} {(Math.Abs(h) == 1 ? "unit" : "units")} {(h > 0 ? "below" : "above")} it: `y = {k} {(h > 0 ? "-" : "+")} {Math.Abs(h)} = {Qy}`", $"`x` stays the same: `Q{Point(a, Qy)}`" },
                Show = Look($"The dashed line `y = {k}` is the mirror. How far is P from it? The copy goes over the line and keeps this distance.", See.Turn, 60), Prove = Look($"The copy lies flat on the other side now. P and Q are both {Math.Abs(h)} {(Math.Abs(h) == 1 ? "unit" : "units")} away from the mirror.", See.Turn, 180)
            });
            Questions.Add(image = new Question
            {
                Number = "1.3", Concept = "The equation of a reflected circle", Marks = 2, Level = 1, Ask = "Write down the equation of the new circle in the form `(x - a)^2 + (y - b)^2 = r^2`.", Reply = Reply.Equation(Centred(a, Qy, r2)), Follow = () => WrongPoint(centre) is (int, int) w ? Reply.Equation(Centred(w.x, w.y, r2)) : null,
                Slips = { new Slip { Code = "signs-of-the-centre", Typed = () => Centred(-a, -Qy, r2), Help = "Check the signs. For the centre `(a ; b)` you write `x - a` and `y - b`." }, new Slip { Code = "old-circle", Typed = () => Centred(a, b, r2), Help = "That is the first circle. Use the new centre." }, new Slip { Code = "turned-the-radius", Typed = () => Centred(a, Qy, -r2), Help = "`r^2` can't be negative. A reflection doesn't change the radius." } },
                Working = () => new[] { $"The radius stays the same, so `r^2 = {r2}`.", $"`{Centred(a, Qy, r2)}`" },
                Show = Look("The copy has the same size all the time. Which numbers in the equation change, and which one stays?", See.Turn, 60), Prove = Look("The pink circle is the image. It has another centre and the same radius.", See.Turn, 180)
            });
            string[] Three(Fraction right) => new[] { right, -right, 1 / right, right + 1, right - 1 }.Distinct().Take(3).Select(m => $"`{m}`").ToArray(); Fraction mAD = Slope(A, D), mBC = Slope(B, C);
            Questions.Add(shape = new Question
            {
                Number = "1.4", Concept = "Prove that a quadrilateral is a trapezium", Marks = 3, Level = 2, Ask = "Prove that ABCD is a trapezium. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`m_(AB) =` [0] | `A{At(A)}` and `B{At(B)}`", $"`m_(DC) =` [1] | `D{At(D)}` and `C{At(C)}`", "`AB || DC` | [2]", $"`m_(AD) = {mAD}` and `m_(BC) = {mBC}`, so AD is not parallel to BC | gradients not equal", "ABCD is a trapezium | one pair of opposite sides is parallel" },
                    All = new[] { new Gap(Three(mAB)) { Help = "`m_(AB)` is the change in `y`, divided by the change in `x`. Subtract in the same order." }, new Gap(Three(mAB)) { Help = "`m_(DC)` is the change in `y`, divided by the change in `x`. Subtract in the same order." }, new Gap("equal gradients", "equal lengths", "product of the gradients is `-1`") { Help = "What do you know about the gradients of parallel lines?" } }
                },
                Why = "A trapezium is a quadrilateral with one pair of opposite sides parallel.",
                Show = Look("Look at the four sides of the green shape. Which two sides seem to be parallel?", See.Quad), Prove = Look($"From A to B and from D to C the paper goes {(mAB.Value > 0 ? "up" : "down")} by the same amount for each unit to the right.", See.Quad)
            });
            Questions.Add(area = new Question
            {
                Number = "1.5", Concept = "Area of a triangle with a reflected point", Marks = 3, Level = 2, Unit = "square units", Uses = new[] { "turn" }, Ask = "`C'` is the reflection of C in the `y`-axis. Calculate the area of `tri DCC'`, in square units.", Reply = Reply.Exact($"{Area}"),
                Slips = new List<Slip> { new Slip { Code = "forgot-the-half", Typed = () => $"{2 * Area}", Help = "The area of a triangle is HALF of the base times the height." }, new Slip { Code = "half-of-the-base", Typed = () => $"{new Fraction(Area, 2)}", Help = $"The base is `CC'`. It goes from C to `C'`, on both sides of the `y`-axis." }, new Slip { Code = "height-from-the-x-axis", Typed = () => $"{Math.Abs(C.x * C.y)}", Help = "The height is the distance from D to the line `CC'`, and not to the `x`-axis." } }.Where(o => o.Typed() != $"{Area}").ToList(),
                Working = () => new[] { $"`C'{Point(-C.x, C.y)}`, so `CC' = {2 * Math.Abs(C.x)}` units", $"D is on the `y`-axis, so the height is `{Math.Max(C.y, D.y)} - {Sub(Math.Min(C.y, D.y))} = {Math.Abs(C.y - D.y)}` units", $"Area `= 1/2 * {2 * Math.Abs(C.x)} * {Math.Abs(C.y - D.y)} = {Area}` square units" },
                Show = Look("The copy of C goes over the `y`-axis. Which side of the triangle is horizontal? D lies on the mirror.", See.TurnC, 60), Prove = Look("`CC'` is horizontal, and the height lies on the `y`-axis.", See.TurnC, 180, all: true)
            });
            string Tan(string name, Fraction m, double t) => m.Top > 0 ? $"`tan {name} = {m}`, so `{name} = {Two(t)}°`" : $"`tan {name} = {m}`, so `{name} = 180° - {Two(180 - t)}° = {Two(t)}°`"; double most = Math.Max(tA, tB), least = Math.Min(tA, tB); double acute(double t) => t > 90 ? 180 - t : t;
            Questions.Add(angle = new Question
            {
                Number = "1.6", Concept = "Angle at the centre from an angle at the circle", Marks = 4, Level = 3, Unit = "°", Ask = "Use the angles of inclination of SA and SB to calculate the size of `A hat(P) B`, the angle at the centre. Give your answer in degrees, correct to ONE decimal place.", Reply = Reply.Rounded(2 * AngleS, 1),
                Slips = new List<Slip> { new Slip { Code = "angle-at-the-circle", Typed = () => One(AngleS), Help = "That is `A hat(S) B`, the angle at the circle. The angle at the centre stands on the same chord AB. How large is it?" }, new Slip { Code = "half-of-the-angle", Typed = () => One(AngleS / 2), Help = "The angle at the centre is twice the angle at the circle, and not half of it." }, new Slip { Code = "negative-gradient", Typed = () => One(2 * Math.Abs(acute(tA) - acute(tB))), Help = "A line with a negative gradient has an angle of inclination between 90° and 180°." }, new Slip { Code = "added-inclinations", Typed = () => One(2 * (acute(tA) + acute(tB))), Help = "The angle between two lines is the DIFFERENCE between their angles of inclination." } }.Where(o => Math.Abs(double.Parse(o.Typed().Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture) - 2 * AngleS) > 0.5).ToList(),
                Working = () => new[] { $"SA: {Tan("alpha", mSA, tA)}", $"SB: {Tan("beta", mSB, tB)}", $"`A hat(S) B = {Two(most)}° - {Two(least)}° = {Two(AngleS)}°`", $"`A hat(P) B = 2 * {Two(AngleS)}° = {One(2 * AngleS)}°` (∠ at centre = 2 × ∠ at circumference)" },
                Show = Look("The angles at S and at P stand on the same chord AB. Begin with the gradients of the two orange lines.", See.Angle), Prove = Look($"`A hat(S) B = {One(AngleS)}°` and `A hat(P) B = {One(2 * AngleS)}°`. The angle at the centre is twice as large.", See.Angle)
            });
            double sum = 4.0 * h * h + by * by; int long2 = 4 * h * h + by * by;
            Questions.Add(apart = new Question
            {
                Number = "1.7", Concept = "Distance between two circles after a shift", Marks = 3, Level = 3, Unit = "units", Ask = $"Nosipho moves the new circle, with centre Q, {by} units to the {Side}. Its centre is now R. Calculate the shortest distance between this circle and the circle with centre P. Give your answer correct to TWO decimal places.", Reply = Reply.Rounded(Gap, 2), Follow = OwnGap,
                Slips = new List<Slip> { new Slip { Code = "distance-between-the-centres", Typed = () => Two(Math.Sqrt(sum)), Help = "That is the distance between the two centres. Which parts of this line lie inside the circles?" }, new Slip { Code = "one-radius", Typed = () => Two(Math.Sqrt(sum) - R), Help = "Both circles cover a part of the line PR. Subtract two radii." }, new Slip { Code = "moved-the-first-circle", Typed = () => Two(by - 2 * R), Help = $"The move is {by} units, but PR is longer: Q was not at P." } }.Where(o => !o.Typed().StartsWith("-")).ToList(),
                Working = () => new[] { $"`R{Point(Rx, Qy)}`", $"`PR = sqrt({by}^2 + {2 * Math.Abs(h)}^2) = {Root(long2)}`", $"Shortest distance `= {Root(long2)} - 2{Root(r2)} = {Two(Gap)}` units" },
                Show = Look("The purple circle has the centre R. The shortest way between the circles lies on the line PR.", See.Shift), Prove = Look("The green piece is the part of PR that lies outside both circles.", See.Shift)
            });
            Questions.Add(touch = new Question
            {
                Number = "1.8", Concept = "Shift a circle until it touches", Marks = 2, Level = 4, Unit = "units", Ask = $"Nosipho wants the two circles to touch each other. How many units to the {Side} must she move the circle with centre Q, in place of {by} units?", Reply = Reply.Exact($"{near}"), Follow = OwnTouch,
                Slips = new List<Slip> { new Slip { Code = "two-radii", Typed = () => $"2 {Root2}", Help = "`PR` must be 2 radii long. But PR is not horizontal: Q is not at the same height as P." }, new Slip { Code = "half-the-way", Typed = () => $"{near / 2}", Help = "You found half of the move. The hypotenuse PR is 2 radii long." }, new Slip { Code = "lost-the-gap", Typed = () => $"{by} - {Two(Gap)}", Help = "The circle moves horizontally, but the shortest distance lies on PR, which is not horizontal." } }.Where(o => o.Code != "half-the-way" || near / 2 * 2 == near).ToList(),
                Working = () => new[] { $"The circles touch when `PR = 2r = 2{Root(r2)}`: `d^2 + {2 * Math.Abs(h)}^2 = (2{Root(r2)})^2 = {4 * r2}`", $"`d^2 = {near * near}`, so `d = {near}` units" },
                Show = Look("Think of the triangle PQR. Its angle at Q is 90°. How long is PR when the circles touch?", See.Shift), Prove = Look($"After {near} units the circles touch in one point, in the middle of PR. Move the circle, and look at the distance.", See.Shift, slid: near)
            });
        }

        /// <summary>What follows from the learner's own radius and centre Q. The move starts at Q, which can then be to the side of P.</summary>
        Reply OwnGap()
        {
            var w = WrongPoint(centre); bool own = radius.Missed && !double.IsNaN(radius.TypedValue); if (w == null && !own) return null; double r = own ? radius.TypedValue : R, x = (w?.x ?? a) + way * by - a, y = (w?.y ?? Qy) - b, far = Math.Sqrt(x * x + y * y) - 2 * r; return far > 0 ? Reply.Rounded(far, 2) : null;
        }
        Reply OwnTouch()
        {
            var w = WrongPoint(centre); bool own = radius.Missed && !double.IsNaN(radius.TypedValue); if (w == null && !own || w != null && w.Value.x != a) return null; double r = own ? radius.TypedValue : R, y = (w?.y ?? Qy) - b, left = 4 * r * r - y * y; return left > 0 ? Reply.Exact(Num(Math.Sqrt(left), 9), rounded: 2) : null;
        }
    }
}
