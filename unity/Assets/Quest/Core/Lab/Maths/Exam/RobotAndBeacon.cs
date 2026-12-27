using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// A robot drives on a flat floor from B to C and on to D, and a beacon at A measures its distance. Triangles ABC and ACD share the side AC, and the robot
    /// passes two places on CD that are equally far from A: the first one makes an obtuse angle at E. C is the origin and D lies on the x-axis, in metres.
    /// </summary>
    public class RobotAndBeacon : MathsProblem
    {
        const string RedOn = "F87171", BlueOn = "7DB4FF", GreenOn = "4ADE9C", AmberOn = "FBBF24"; const string Diagonal = EuclidBoard.Purple;
        double ab, bc, ae, ac, atBca, ad, ce, area, cd; int atB, atC, atD;                                 // atBca is the size of BCA; ae is what the beacon shows at E
        LabSlider drive; EuclidBoard board; EuclidPin A, B, C, D, E, F; EuclidBand route, da, diagonal, beam; EuclidPiece one, two; EuclidAngle bigC, smallC, otherC, atE; Outline ring; Prop robot; Question side, angle, second, whole, place;
        double? exact, goal; bool circle, shade, parked;

        public override string Id => "exam-trig-two-dimensions";
        public override string Title => "The robot and the beacon";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Calculate lengths, an angle and an area in a figure with several triangles. Choose the sine rule, the cosine rule or the area rule each time.";
        public override string[] Problem => new[]
        {
            "Lindiwe's team tests a robot on the flat floor of a school hall in Soweto. A beacon stands at A. It measures how far away the robot is, but the team did not write down all the distances.",
            $"The robot drives in a straight line from B to C, and then in a straight line from C to D. `AB = {Fixed(ab, 1)}` m and `BC = {Fixed(bc, 1)}` m.",
            $"`A hat(B) C = {atB}°`, `B hat(C) D = {atC}°` and `A hat(D) C = {atD}°`.",
            $"On its way from C to D, the robot is exactly {Fixed(ae, 1)} m from the beacon at two places. E is the first of these two places."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2022 P2, question 8", "NSC November 2025 P2, question 8", "NSC November 2024 P2, question 8" };
        public override string Model => "The beacon and the robot are drawn as if they were points on the floor. A real robot turns a little and doesn't drive exactly straight.";
        public override string[] DataSheet => new[] { "All the points lie in one horizontal plane.", "Keep all the digits in your calculator, and round only the answer.", "`sin(180° - theta) = sin theta`" };

        static double Arc(double v) => Math.Asin(Math.Max(-1, Math.Min(1, v))) * 180 / Math.PI;
        static double Round2(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
        // The answers from the answers before them. Exact values, rounded values and a learner's own values all go through these.
        double AngleFrom(double c) => Arc(ab * Sin(atB) / c);
        double SideFrom(double c, double b) => c * Sin(atC - b) / Sin(atD);
        double AreaFrom(double c, double b, double d) => 0.5 * ab * bc * Sin(atB) + 0.5 * c * d * Sin(180 - atD - (atC - b));
        double PlaceFrom(double c, double b, bool late = false) { double g = atC - b, e = Arc(c * Sin(g) / ae); if (!late) e = 180 - e; return ae * Sin(180 - g - e) / Sin(g); }
        double Shared => atC - atBca;

        void Choose()
        {
            while (true)
            {
                ab = Random.Next(40, 63) / 10.0; bc = Random.Next(36, 58) / 10.0; atB = Random.Next(103, 129); atC = Random.Next(88, 109); atD = Random.Next(48, 67); if (atB % 5 == 0 || atC % 5 == 0 || atD % 5 == 0 || ab == bc) continue;
                ac = Math.Sqrt(ab * ab + bc * bc - 2 * ab * bc * Cos(atB)); atBca = AngleFrom(ac); double g = Shared; if (g < 48 || g > 63 || Math.Abs(g - atD) < 3) continue;
                ad = SideFrom(ac, atBca); cd = ac * Sin(180 - g - atD) / Sin(atD); double high = ac * Sin(g), foot = ac * Cos(g), most = Math.Min(ac, ad); if (cd > 9.4 || high > 7.4 || most - high < 0.7) continue;
                ae = Math.Round(high + (most - high) * (0.35 + 0.3 * Random.NextDouble()), 1); ce = PlaceFrom(ac, atBca); if (ce < 1 || foot - ce < 0.9 || 2 * foot - ce > cd - 0.4) continue;
                area = AreaFrom(ac, atBca, ad); return;
            }
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySchoolHall"; double left = Math.Min(0, bc * Cos(atC)) - 0.9, right = Math.Max(cd, ac * Cos(Shared)) + 0.9; board = new EuclidBoard(Scene, left, right, -1.1, ac * Sin(Shared) + 0.9, 1, new V3(-(left + right) / 2, 0.02, -3.2), true) { Bottom = 58, Side = 8 };
            A = board.Pin("A", ac * Cos(Shared), ac * Sin(Shared)); B = board.Pin("B", bc * Cos(atC), bc * Sin(atC)); C = board.Pin("C", 0, 0); D = board.Pin("D", cd, 0); F = board.Pin("", 0, 0); F.Visible = false; F.Spot.Pixels = 0.01; E = board.Pin("E", ce, 0, EuclidBoard.Red);
            one = board.Piece("93C5FD", A, B, C); two = board.Piece("FCD34D", A, C, D); foreach (var s in new[] { one, two }) { s.Alpha = 0.45; s.Thick = 0.002; }
            ring = board.Plane.Line(EuclidBoard.Red); ring.Dashed = true; ring.Pixels = 2.5; route = board.Band(EuclidBoard.Ink, B, C, D); var arm = board.Band(EuclidBoard.Ink, A, B); da = board.Band(EuclidBoard.Ink, A, D); arm.Line.Pixels = da.Line.Pixels = 2.5; diagonal = board.Dashed(Diagonal, A, C); beam = board.Band(EuclidBoard.Red, A, F); beam.Line.Pixels = 2.5;
            board.Angle(A, B, C, EuclidBoard.Blue, () => $"`{atB}°`"); bigC = board.Angle(B, C, D, EuclidBoard.Grey, () => angle.Closed ? "" : $"`{atC}°`"); bigC.Reach = 30; smallC = board.Angle(B, C, A, EuclidBoard.Green, () => circle ? "" : $"`{Fixed(atBca, 2)}°`"); otherC = board.Angle(A, C, D, EuclidBoard.Amber, () => second.Closed && !circle ? $"`{Fixed(Shared, 2)}°`" : ""); board.Angle(A, D, C, EuclidBoard.Amber, () => $"`{atD}°`");
            atE = board.Angle(A, E, C, EuclidBoard.Red, () => place.Closed ? $"`{Fixed(EuclidBoard.Angle(A.At, E.At, C.At), 1)}°`" : ""); atE.Reach = 16;
            board.Length(B, A, () => $"`{Fixed(ab, 1)}` m"); board.Length(C, B, () => $"`{Fixed(bc, 1)}` m"); board.Length(A, C, () => side.Closed ? $"`{Fixed(ac, 2)}` m" : "", Diagonal); board.Length(D, A, () => second.Closed ? $"`{Fixed(ad, 2)}` m" : "");
            var beacon = Scene.Add("TrigonometryBeacon"); beacon.At = board.Plane.At(A.X, A.Y); robot = Scene.Add("TrigonometryRobot");
            drive = Slider("drive", "Drive the robot", 0, 100, 1, 0, "%", () => { exact = goal = null; parked = false; Message = Free; }); drive.Format = v => { double s = v / 100 * (bc + cd) - bc; return v < 0.5 ? "at B" : v > 99.5 ? "at D" : s < 0 ? "from B to C" : "from C to D"; };

            Ask();
            // the beacon doesn't give the lengths AC, AD and CE away
            Read("Robot to beacon", () => { double d = EuclidBoard.Length(A.At, F.At); return place.Closed ? $"{Fixed(d, 2)} m" : Math.Abs(d - ae) < 0.03 ? $"{Fixed(ae, 1)} m" : d > ae ? $"more than {Fixed(ae, 1)} m" : $"less than {Fixed(ae, 1)} m"; });
            Formula = () => place.Closed ? $"`CE = col({RedOn} ; {Fixed(ce, 2)})` m, `AE = col({RedOn} ; {Fixed(ae, 1)})` m" : $"`A hat(B) C = col({BlueOn} ; {atB}°)`, `B hat(C) D = {atC}°`, `A hat(D) C = col({AmberOn} ; {atD}°)`"; Message = Free;
        }
        double Travelled => exact ?? drive.Value / 100 * (bc + cd);
        const string Free = "Drive the robot from B past C to D. The red line runs from the beacon to the robot. When does it become shorter, and when longer?";
        /// <summary>Halfway from B to C the robot covers no angle, and its red line is hidden, so that the triangles are easy to see.</summary>
        Action Look(string say, double at = 0, double? to = null, bool round = false, bool colours = false) => () => { circle = round; shade = colours; goal = to; exact = at; parked = at < bc; drive.Value = Math.Round(at / (bc + cd) * 100); Message = say; };

        protected override void Pose(double dt)
        {
            if (goal is double g) { double s = Math.Min(g, Travelled + 2.2 * dt); exact = s; drive.Value = Math.Round(s / (bc + cd) * 100); if (s >= g) goal = null; }
            double t = Travelled; if (t <= bc) F.To(B.X * (1 - t / bc), B.Y * (1 - t / bc)); else F.To(t - bc, 0);
            beam.Visible = !parked; robot.At = board.Plane.At(F.X, F.Y); robot.Turn = new V3(0, t < bc ? atC + 180 : 0, 0);
            smallC.Visible = angle.Closed; otherC.Visible = angle.Closed; bigC.Visible = !angle.Closed; one.Visible = two.Visible = shade; ring.Visible = circle;
            E.Visible = place.Closed; atE.Visible = place.Closed; if (circle) { double low = Turn(D.X - A.X, D.Y - A.Y) - 4, high = Turn(C.X - A.X, C.Y - A.Y) - 360; ring.Points = Plane.Round(A.X, A.Y, ae, high, low - (low > 180 ? 360 : 0)).ToArray(); }
            C.Side = 225; D.Side = 315; E.Side = 270; board.Update();
        }

        // What a learner may write down with two decimals and use again: each value from exact or from rounded values before it.
        static IEnumerable<double> Both(IEnumerable<double> of) => of.SelectMany(v => new[] { v, Round2(v) }).Distinct().ToArray();
        IEnumerable<double> Cs => Both(new[] { ac }); IEnumerable<double> Bs => Both(Cs.Select(AngleFrom).Append(Angle3(Round2(ac)))); IEnumerable<double> Ds => Both(from c in Cs from b in Bs select SideFrom(c, b)); IEnumerable<double> Es => Both(from c in Cs from b in Bs select 180 - Arc(c * Sin(atC - b) / ae));
        double Own(Question q, double right) => q.Missed ? q.TypedValue : right;
        static Reply Sensible(double v, double most) => v > 0 && v < most ? Reply.Rounded(v, 2) : null;

        void Ask()
        {
            double plus = Math.Sqrt(Math.Max(0, ab * ab + bc * bc + 2 * ab * bc * Cos(atB)));
            Questions.Add(side = new Question
            {
                Number = "1.1", Concept = "The shared side with the cosine rule", Marks = 3, Level = 2, Unit = "m", Ask = "Calculate the length of AC. Round your answer to TWO decimal places.", Reply = Reply.Rounded(ac, 2),
                Slips =
                {
                    new Slip { Code = "sign-of-cosine", Typed = () => Fixed(plus, 2), Help = $"`cos {atB}°` is negative. What happens when you subtract a negative number?" }, new Slip { Code = "no-root", Typed = () => Fixed(ac * ac, 2), Help = "That is `AC^2`. One step is missing." },
                    new Slip { Code = "pythagoras", Typed = () => Fixed(Math.Sqrt(ab * ab + bc * bc), 2), Help = $"The theorem of Pythagoras needs an angle of 90°. Here `hat(B) = {atB}°`." }
                },
                Working = () => new[] { "`AC^2 = AB^2 + BC^2 - 2 * AB * BC * cos B`", $"`AC^2 = {Fixed(ab, 1)}^2 + {Fixed(bc, 1)}^2 - 2 * {Fixed(ab, 1)} * {Fixed(bc, 1)} * cos {atB}° = {Fixed(ac * ac, 2)}`", $"`AC = {Fixed(ac, 2)}` m" },
                Show = Look("Look at `tri ABC` only. You know two sides and the angle between them. Which rule gives the third side?", bc / 2), Prove = Look("The dashed line AC belongs to two triangles, ABC and ACD. That is why you need it first.", bc / 2)
            });

            Questions.Add(angle = new Question
            {
                Number = "1.2", Concept = "An angle in the first triangle", Marks = 3, Level = 2, Unit = "°", Ask = "Calculate the size of `B hat(C) A`. Round your answer to TWO decimal places.", Reply = Chained(atBca, 2, Bs),
                Follow = () => { if (!side.Missed) return null; double v = ab * Sin(atB) / side.TypedValue; return v > 0 && v < 1 ? Reply.Rounded(Arc(v), 2) : null; },
                Slips =
                {
                    new Slip { Code = "other-angle", Typed = () => Fixed(180 - atB - atBca, 2), Help = "That is the size of `B hat(A) C`, opposite BC. Which side lies opposite `B hat(C) A`?" }, new Slip { Code = "obtuse", Typed = () => Fixed(180 - atBca, 2), Help = "A triangle can't have two obtuse angles, and `hat(B)` is obtuse already." },
                    new Slip { Code = "rest-of-angle", Typed = () => Fixed(Shared, 2), Help = "That is the size of `A hat(C) D`, on the other side of AC." }
                },
                Working = () => new[] { "`(sin B hat(C) A)/(AB) = (sin B)/(AC)`", $"`sin B hat(C) A = ({Fixed(ab, 1)} * sin {atB}°)/{Fixed(ac, 2)} = {Fixed(Sin(atBca), 4)}`", $"`B hat(C) A = {Fixed(atBca, 2)}°`" },
                Show = Look("Stay in `tri ABC`. Which side lies opposite the angle that you look for? And for which angle do you know the side opposite it?", bc / 2), Prove = Look("The green angle and the amber angle together make `B hat(C) D`.", bc / 2)
            });

            double inverse = ac * Sin(atD) / Sin(Shared);
            Questions.Add(second = new Question
            {
                Number = "1.3", Concept = "A side of the second triangle", Marks = 4, Level = 3, Unit = "m", Ask = "Calculate the distance from the beacon to D. Round your answer to TWO decimal places.", Reply = Chained(ad, 2, from c in Cs from b in Bs select SideFrom(c, b)),
                Follow = () => !side.Missed && !angle.Missed ? null : Sensible(SideFrom(Own(side, ac), Own(angle, atBca)), 99),
                Slips =
                {
                    new Slip { Code = "whole-angle", Typed = () => Fixed(ac * Sin(atC) / Sin(atD), 2), Help = $"The angle of {atC}° is `B hat(C) D`. Only a part of it lies in `tri ACD`." }, new Slip { Code = "angle-of-other-triangle", Typed = () => Fixed(ac * Sin(atBca) / Sin(atD), 2), Help = "You used `B hat(C) A`. That angle lies in `tri ABC`. Which angle at C lies in `tri ACD`?" },
                    new Slip { Code = "rule-upside-down", Typed = () => Fixed(inverse, 2), Help = "Put each side above the sine of the angle opposite it. Which side lies opposite `hat(D)`?" }, new Slip { Code = "other-side", Typed = () => Fixed(cd, 2), Help = "That is the length of CD, the way of the robot. The beacon stands at A." }
                },
                Working = () => new[] { $"`A hat(C) D = {atC}° - {Fixed(atBca, 2)}° = {Fixed(Shared, 2)}°`", "`(AD)/(sin A hat(C) D) = (AC)/(sin D)`", $"`AD = ({Fixed(ac, 2)} * sin {Fixed(Shared, 2)}°)/(sin {atD}°)`", $"`AD = {Fixed(ad, 2)}` m" },
                Show = Look("Now look at `tri ACD`. You know AC, and the angle at D. Which part of the angle at C belongs to this triangle?", bc / 2), Prove = Look("The robot drives to D. The red line is now AD.", bc, bc + cd)
            });

            double first = 0.5 * ab * bc * Sin(atB);
            Questions.Add(whole = new Question
            {
                Number = "1.4", Concept = "The area of a quadrilateral", Marks = 4, Level = 3, Unit = "m²", Ask = "Calculate the area of quadrilateral ABCD. Round your answer to ONE decimal place.", Reply = Chained(area, 1, from c in Cs from b in Bs from d in Ds select AreaFrom(c, b, d)),
                Follow = () => { if (!side.Missed && !angle.Missed && !second.Missed) return null; double v = AreaFrom(Own(side, ac), Own(angle, atBca), second.Missed ? second.TypedValue : ad); return v > 0 && v < 999 ? Reply.Rounded(v, 1) : null; },
                Slips =
                {
                    new Slip { Code = "first-triangle-only", Typed = () => Fixed(first, 1), Help = "That is the area of `tri ABC`. The quadrilateral has a second triangle." }, new Slip { Code = "second-triangle-only", Typed = () => Fixed(area - first, 1), Help = "That is the area of `tri ACD`. The quadrilateral has a second triangle." },
                    new Slip { Code = "forgot-half", Typed = () => Fixed(2 * area, 1), Help = "The area rule starts with a half." }, new Slip { Code = "angle-not-between", Typed = () => Fixed(first + 0.5 * ac * ad * Sin(atD), 1), Help = "The area rule needs the angle between the two sides. Which angle lies between AC and AD?" }
                },
                Working = () => new[] { $"Area of `tri ABC = 1/2 * {Fixed(ab, 1)} * {Fixed(bc, 1)} * sin {atB}° = {Fixed(first, 2)}` m²", $"`C hat(A) D = 180° - {atD}° - {Fixed(Shared, 2)}° = {Fixed(180 - atD - Shared, 2)}°`", $"Area of `tri ACD = 1/2 * {Fixed(ac, 2)} * {Fixed(ad, 2)} * sin {Fixed(180 - atD - Shared, 2)}° = {Fixed(area - first, 2)}` m²", $"Area of ABCD `= {Fixed(area, 1)}` m²" },
                Show = Look("AC divides ABCD into a blue triangle and a yellow triangle. In each one, which two sides do you know, and which angle lies between them?", bc / 2, colours: true), Prove = Look($"The blue triangle has an area of `{Fixed(first, 2)}` m², and the yellow one has an area of `{Fixed(area - first, 2)}` m².", bc / 2, colours: true)
            });

            double AtE() => 180 - Arc(ac * Sin(Shared) / ae);
            Questions.Add(place = new Question
            {
                Number = "1.5", Concept = "The first of two places", Marks = 4, Level = 4, Unit = "m", Ask = $"E is the first place on CD where the beacon shows {Fixed(ae, 1)} m. Calculate how far the robot is from C when it reaches E. Round your answer to TWO decimal places.", Reply = Chained(ce, 2, from c in Cs from b in Bs from e in Es select PlaceWith(c, b, e)),
                Follow = () => !side.Missed && !angle.Missed ? null : Sensible(PlaceFrom(Own(side, ac), Own(angle, atBca)), 99),
                Slips =
                {
                    new Slip { Code = "second-place", Typed = () => Fixed(PlaceFrom(ac, atBca, true), 2), Help = "That is the second place where the beacon shows this distance. The sine rule gives an acute angle at E. Which other angle has the same sine?" }, new Slip { Code = "difference", Typed = () => Fixed(ac - ae, 2), Help = "The robot doesn't drive straight towards the beacon. Work in `tri ACE`." },
                    new Slip { Code = "nearest-place", Typed = () => Fixed(ac * Cos(Shared), 2), Help = $"That is the place where the robot is nearest to the beacon, with an angle of 90°. There the distance is less than {Fixed(ae, 1)} m." }
                },
                Working = () => new[] { $"In `tri ACE`: `sin A hat(E) C = ({Fixed(ac, 2)} * sin {Fixed(Shared, 2)}°)/{Fixed(ae, 1)} = {Fixed(Sin(AtE()), 4)}`", $"E is the first place, so `A hat(E) C` is obtuse: `A hat(E) C = 180° - {Fixed(180 - AtE(), 2)}° = {Fixed(AtE(), 2)}°`", $"`C hat(A) E = 180° - {Fixed(Shared, 2)}° - {Fixed(AtE(), 2)}° = {Fixed(180 - Shared - AtE(), 2)}°`", $"`CE = ({Fixed(ae, 1)} * sin {Fixed(180 - Shared - AtE(), 2)}°)/(sin {Fixed(Shared, 2)}°) = {Fixed(ce, 2)}` m" },
                Show = Look($"Every point on the red circle is {Fixed(ae, 1)} m from A. The circle cuts CD at two places. Drive the robot along CD. Is the angle at the first place acute or obtuse?", bc, round: true), Prove = Look("The robot stops at E. The angle at E, between EA and EC, is obtuse. At the second place it is acute, and the two angles add up to 180°.", bc, bc + ce, true)
            });
        }
        /// <summary>For a learner who works with the angles of triangle ABC: the third angle follows from the other two.</summary>
        double Angle3(double c) => 180 - atB - Round2(Arc(bc * Sin(atB) / c));
        double PlaceWith(double c, double b, double e) => ae * Sin(180 - (atC - b) - e) / Sin(atC - b);
    }
}
