using System;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// The side of a steel footbridge: two level beams AB || CD, and sloping bars. P and R are on CD, Q and S are on AB, and QP = QR. Parallel lines, an isosceles
    /// triangle, the exterior angle, an equation in x and the slope that makes the triangle equilateral. The learner can change the slope of QP and QR.
    /// </summary>
    public class BridgeBars : MathsProblem
    {
        const double High = 1.9; const string Lines = "AB ∥ CD", Dim = "94A3B8";
        int slope, x, a, b, about; LabSlider lean; EuclidBoard board; EuclidPin A, B, C, D, P, Q, T, S; readonly Prop[] beams = new Prop[5]; EuclidBand[] bars; EuclidAngle given, low, left, top, beyond, atS, atR, between; EuclidMark e1, e2, p1, p2; EuclidPiece fill; Question kind, sizes, outside, equation, third, equal;
        int Other => x + a;      // the size of QSR and of SRD

        public override string Id => "exam-angles-footbridge";
        public override string Title => "The bars of a footbridge";
        public override string Topic => Grade9Maths.Lines;
        public override int SchoolGrade => 9;
        public override string Aim => "Find angles on parallel lines and in triangles, with a reason for each step, and solve an equation from two angles.";
        public override string[] Problem => new[]
        {
            "The side of a steel footbridge has two level beams, AB and CD, and sloping bars between them. The scene shows it from the front.",
            "`AB || CD`. Q and S are on AB, and P and R are on CD. The bars QP and QR have the same length.",
            $"`B hat(Q) R = {slope}°`, `Q hat(S) R = {One}` and `S hat(R) D = {Two}`."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 45", "GEC 2025 P2, question 46 and 47", "GEC 2024 P2, question 47" };
        public override string Model => "The beams and bars are straight lines in the measurements, without a thickness. A real bridge has more bars than this.";
        public override string[] DataSheet => new[] { "Give a reason for every statement about the diagram.", "Name the parallel lines in the reason.", "`B hat(Q) R` is the angle at Q, between QB and QR." };
        string One => $"{Sum((1, "x"), (a, ""))}°"; string Two => $"{Sum((2, "x"), (-b, ""))}°";

        protected override void Build()
        {
            do slope = 50 + Random.Next(19); while (slope == 60); do { a = 8 + Random.Next(30); b = 5 + Random.Next(30); x = a + b; } while (Other < 52 || Other > 74 || a == b || Math.Abs(Other - slope) < 3 || Math.Abs(180 - slope - Other - Other) < 2);
            Scene.Room = "EuclidBuildingSite"; for (int i = 0; i < 5; i++) beams[i] = Scene.Add("EuclidBeam"); board = new EuclidBoard(Scene, -6.3, 6.3, -3.1, 3.3) { Top = 78, Bottom = 62, Side = 8 };
            lean = Slider("lean", "Slope of QP and QR: angle BQR", 45, 75, 1, slope, "°", () => { if (about < 6) about = 0; Message = lean.Value == slope ? Free : $"Now `B hat(Q) R = {Num(lean.Value, 0)}°`. In the problem it is {slope}°."; });
            A = board.Pin("A", -5.9, High); B = board.Pin("B", 5.9, High); C = board.Pin("C", -5.9, -High); D = board.Pin("D", 5.9, -High); P = board.Pin("P", 0, -High); Q = board.Pin("Q", 0, High); T = board.Pin("R", 0, -High); S = board.Pin("S", 0, High);
            foreach (var p in new[] { A, B, Q, S }) p.Side = 90; foreach (var p in new[] { C, D, P, T }) p.Side = 270;
            fill = board.Piece("FDE68A", P, Q, T); fill.Alpha = 0.8; fill.Thick = 0.004; fill.Lift = -0.2; bars = new[] { board.Band(EuclidBoard.Ink, A, B), board.Band(EuclidBoard.Ink, C, D), board.Band(EuclidBoard.Ink, Q, P), board.Band(EuclidBoard.Ink, Q, T), board.Band(EuclidBoard.Ink, T, S) }; foreach (var l in bars) l.Line.Pixels = 2.5;
            p1 = board.Parallel(A, B); p2 = board.Parallel(C, D); p1.At = p2.At = 0.07; e1 = board.Equal(Q, P); e2 = board.Equal(Q, T);
            string Size(Question q, double v) => q.Closed ? $"{Num(v, 0)}°" : "?";
            given = board.Angle(B, Q, T, EuclidBoard.Blue, () => $"{Num(lean.Value, 0)}°"); low = board.Angle(Q, T, P, EuclidBoard.Red, () => Size(about == 6 ? equal : sizes, lean.Value)); left = board.Angle(Q, P, T, EuclidBoard.Green, () => Size(about == 6 ? equal : sizes, lean.Value)); top = board.Angle(P, Q, T, EuclidBoard.Purple, () => Size(about == 6 ? equal : sizes, 180 - 2 * lean.Value));
            beyond = board.Angle(Q, T, D, EuclidBoard.Amber, () => Size(outside, 180 - lean.Value)); atS = board.Angle(Q, S, T, EuclidBoard.Blue, () => equation.Closed ? $"{Other}°" : $"`{One}`"); atR = board.Angle(S, T, D, EuclidBoard.Red, () => equation.Closed ? $"{Other}°" : $"`{Two}`"); between = board.Angle(Q, T, S, EuclidBoard.Purple, () => Size(third, 180 - lean.Value - Other));
            foreach (var g in board.Angles) { g.Reach = 26; g.Square = false; }
            Ask(); Read("`B hat(Q) R`", () => $"{Num(lean.Value, 0)}°"); ReadAfter(sizes, "`P hat(Q) R`", () => $"{Num(180 - 2 * lean.Value, 0)}°"); ReadAfter(equation, "`x`", () => $"{x}°");
            Formula = () => about == 4 ? $"`Q hat(S) R = {One}`, `S hat(R) D = {Two}`" : "`AB || CD`, `QP = QR`"; Message = Free;
        }
        string Free => "Look for the letters Z and F between the two beams. The small strokes show the bars that are equally long.";
        Action Look(int question, string say) => () => { about = question; lean.Value = slope; Message = say; };

        protected override void Pose(double dt)
        {
            double half = 2 * High / Math.Tan(lean.Value * Math.PI / 180), far = 2 * High / Math.Tan(Other * Math.PI / 180), from = -(2 * half + far) / 2; P.To(from, -High); Q.To(from + half, High); T.To(from + 2 * half, -High); S.To(from + 2 * half + far, High);
            var ends = new[] { (A, B), (C, D), (Q, P), (Q, T), (T, S) }; for (int i = 0; i < 5; i++) board.Lay(beams[i], "Beam", ends[i].Item1, ends[i].Item2, -0.02 * i);
            bool free = about == 0, same = lean.Value == slope; given.Visible = free || about == 2 || about == 3 || about == 5 || about == 6; low.Visible = about == 2 || about == 6 || about == 5 || free && sizes.Closed; left.Visible = top.Visible = about == 2 || about == 6 || free && sizes.Closed; beyond.Visible = about == 3;
            atS.Visible = atR.Visible = about == 4 || about == 5 || free && same; between.Visible = about == 5; fill.Visible = about == 1 || about == 2 || about == 6; board.Update();
        }

        void Ask()
        {
            int peak = 180 - 2 * slope, angle = 180 - slope - Other; string alt = R.Alt(Lines);
            Questions.Add(kind = new Question
            {
                Number = "1.1", Concept = "Names of triangles", Marks = 1, Level = 1, Ask = "What kind of triangle is `tri PQR`, according to its sides?", Options = new[] { "Isosceles", "Equilateral", "Scalene", "Right-angled" },
                Why = "Two sides are equal: `QP = QR`. In a scalene triangle all the sides are different, and \"right-angled\" is about an angle.", Slips = { new Slip { Option = 1, Code = "all-sides", Help = "You know that two sides are equal. Do you know that about the third side too?" } }, Show = Look(1, "The small strokes show which sides are equal.")
            });
            Questions.Add(sizes = new Question
            {
                Number = "1.2", Concept = "Angles of an isosceles triangle between parallel lines", Marks = 6, Level = 2, Ask = "Find the three angles of `tri PQR`, with a reason for each one. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`Q hat(R) P =` [0] | [1]", "`Q hat(P) R =` [2] | [3]", "`P hat(Q) R =` [4] | [5]" },
                    All = new[]
                    {
                        new Gap($"{slope}°", $"{180 - slope}°", $"{90 - slope}°") { Help = "Follow BQ, QR and RP. Which letter do they make?" }, new Gap(alt, R.Corresp(Lines), R.CoInt(Lines)) { Help = "The two angles lie between the beams, on different sides of the bar QR." },
                        new Gap($"{slope}°", $"{peak}°", $"{180 - slope}°") { Help = "QP and QR are equally long. Which two angles lie opposite them?" }, new Gap(R.Isosceles, R.Equilateral, alt) { Help = "Use the small strokes on QP and QR." },
                        new Gap($"{peak}°", $"{slope}°", $"{180 - slope}°") { Help = "Take both equal angles away from 180°." }, new Gap(R.Sum, R.Line, R.Exterior) { Help = "You used all three angles of the triangle." }
                    }
                },
                Why = "One mark is for each size and one for each reason. In an exam, a size without its reason often loses a mark.", Show = Look(2, $"Start at the blue angle of {slope}°. Go along the bar QR to the beam CD.")
            });
            Questions.Add(outside = new Question
            {
                Number = "1.3", Concept = "Angles on a straight line", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `Q hat(R) D`.", Reply = Reply.Exact($"{180 - slope}"),
                Slips = { new Slip { Code = "same-as-given", Typed = () => $"{slope}", Help = "That angle is equal to QRP. QRD lies next to it on the beam CD." }, new Slip { Code = "used-90", Typed = () => $"{90 - slope}", Help = "P, R and D lie on a straight line. How many degrees is that?" } },
                Working = () => new[] { $"`Q hat(R) D + Q hat(R) P = 180°` ({R.Line})", $"`Q hat(R) D = 180° - {slope}° = {180 - slope}°`", $"Or: `Q hat(R) D + B hat(Q) R = 180°` ({R.CoInt(Lines)})" }, Show = Look(3, "The brown angle lies next to the angle of the triangle at R."), Prove = Look(3, $"`{slope}° + {180 - slope}° = 180°`.")
            });
            Questions.Add(equation = new Question
            {
                Number = "1.4", Concept = "Find x from alternate angles", Marks = 4, Level = 3, Unit = "°", Ask = $"`Q hat(S) R = {One}` and `S hat(R) D = {Two}`. Calculate `x`.", Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "equal-not-180", Typed = () => new Fraction(180 - a + b, 3).ToString(), Help = "You added the two angles to get 180°. Follow QS, SR and RD: is that a Z or a U?" }, new Slip { Code = "angle-not-x", Typed = () => $"{Other}", Help = "That is the size of the angles. The question asks for x." }, new Slip { Code = "sign-across", Typed = () => $"{Math.Abs(a - b)}", Help = "Check the sign of the number that you moved to the other side." } },
                Working = () => new[] { $"`Q hat(S) R = S hat(R) D` ({alt})", $"`{Sum((1, "x"), (a, ""))} = {Sum((2, "x"), (-b, ""))}`", $"`{a} + {b} = 2x - x`", $"`x = {x}°`" }, Show = Look(4, "Follow QS, SR and RD. Which letter do they make?"), Prove = Look(4, $"Both angles are {Other}°.")
            });
            Questions.Add(third = new Question
            {
                Number = "1.5", Concept = "Angle between two bars", Marks = 2, Level = 3, Unit = "°", Ask = "Use your answer for `x` to calculate the size of `Q hat(R) S`.", Reply = Reply.Exact($"{angle}"),
                Follow = () => { if (!equation.Missed) return null; double v = equation.TypedValue; if (double.IsNaN(v) || v != Math.Round(v)) return null; int s = 2 * (int)v - b, left1 = 180 - slope - s; return s > 0 && left1 > 0 && left1 != angle ? Reply.Exact($"{left1}") : null; },
                Slips = { new Slip { Code = "one-angle-left-out", Typed = () => $"{180 - slope}", Help = "That is QRD. The bar RS cuts it into two parts." }, new Slip { Code = "used-x", Typed = () => $"{180 - slope - x}", Help = "You took x away. The angle SRD is not x itself." } },
                Working = () => new[] { $"`S hat(R) D = 2({x}) - {b} = {Other}°`", $"`Q hat(R) S = 180° - {slope}° - {Other}° = {angle}°` ({R.Line})" }, Show = Look(5, "Three angles lie next to each other at R, on the beam CD."), Prove = Look(5, $"`{slope}° + {angle}° + {Other}° = 180°`.")
            });
            Questions.Add(equal = new Question
            {
                Number = "1.6", Concept = "Make a triangle equilateral", Marks = 2, Level = 4, Unit = "°", Uses = new[] { "lean" }, Ask = "The engineer wants `PR` to be as long as `QP` and `QR`. P and R move along CD. How large must `B hat(Q) R` be then?", Reply = Reply.Exact("60"),
                Slips = { new Slip { Code = "kept-the-slope", Typed = () => $"{slope}", Help = "Then PR is longer or shorter than the bars. What do you know about the angles of a triangle with three equal sides?" }, new Slip { Code = "angle-beside", Typed = () => "120", Help = "That is QRD. Use the angle of the triangle at R." } },
                Working = () => new[] { $"`Q hat(R) P = 180°/3 = 60°` ({R.Equilateral})", $"`B hat(Q) R = Q hat(R) P = 60°` ({alt})" }, Show = Look(6, "Change the slope, and look at the triangle. When are its three sides equal?"), Prove = () => { about = 6; lean.Value = 60; Message = "With 60° at Q, all three angles of the triangle are 60°, and its sides are equal."; }
            });
        }
    }
}
