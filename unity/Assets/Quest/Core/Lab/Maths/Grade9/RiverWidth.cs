using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// How wide is a river that you can't cross? Two places, seen from above. At the first one there is room for a triangle that is congruent to the one over the water, and
    /// at the second one only for a smaller, similar one. D always lies where the learner sees B and the tree T in one line. 1 unit of the values is 1 m.
    /// </summary>
    public class RiverWidth : MathsProblem
    {
        (int ab, int wide, int tb) one, two; int parts, angle; LabChoice place; LabSlider walk; EuclidBoard board; EuclidPin T, A, B, C, D, W1, W2, W3, W4; EuclidBand sight, bank, down; EuclidLength[] lengths; EuclidAngle[] angles; EuclidPiece river; Question width, second;

        public override string Id => "exam-triangles-river";
        public override string Title => "How wide is the river?";
        public override string Topic => Grade9Maths.Shapes;
        public override int SchoolGrade => 9;
        public override string Aim => "Prove that triangles are congruent or similar, and use it to calculate a length that you can't measure.";
        public override string[] Problem => new[]
        {
            "Thandeka wants to know how wide a river is, but there is no bridge. A tree T stands on the other bank. Thandeka uses poles and a tape. The scene shows the place from above.", "Pole A stands opposite the tree, so `T hat(A) B = 90°`. Poles B and C stand on the same straight line as A. At C, Thandeka turns 90° and walks away from the river up to D. From D, the pole B and the tree T are in one straight line.",
            $"PLACE 1: `AB = BC = {one.ab}` m and `CD = {one.wide}` m.", $"PLACE 2: There is less room here. `AB = {two.ab}` m, `BC = {two.ab / parts}` m and `CD = {two.wide / parts}` m."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 46", "GEC 2024 P2, question 49", "GEC 2023 P2, question 52", "Gauteng November 2023 P2, question 3.5" };
        public override string Model => "The ground is flat, and the poles and the tree are points.";
        public override string[] DataSheet => new[] { "Congruent: SSS, SAS, AAS or RHS.", "Similar: all three angles are equal, or the sides are in proportion.", "Pythagoras: `a^2 + b^2 = c^2`" };
        bool Second => place.Index == 1; (int ab, int wide, int tb) Here => Second ? two : one; const string Free = "Choose a place. Move C, and see where D must be.";

        protected override void Build()
        {
            var all = new[] { (15, 20, 25), (20, 15, 25), (16, 12, 20), (12, 16, 20), (24, 18, 30), (18, 24, 30), (12, 9, 15), (24, 10, 26) }; do { one = all[Random.Next(all.Length)]; two = all[Random.Next(all.Length)]; parts = Random.Next(2, 6); } while (one.wide == two.wide || one.ab == two.ab || two.ab % parts != 0 || two.wide % parts != 0 || two.ab / parts == two.wide / parts || two.wide / parts < 3 || two.ab / parts < 3 || two.wide == parts * parts || two.wide / parts + two.ab - two.ab / parts == two.wide); angle = (int)Math.Round(Math.Atan2(one.wide, one.ab) * 180 / Math.PI);
            Scene.Room = "AlgebraExamGarden"; board = new EuclidBoard(Scene, -5.2, 5.2, -4.2, 4.2, 1, new V3(0, 0.1, 0), true) { Top = 64, Bottom = 62 }; W1 = board.Pin("", 0, 0); W2 = board.Pin("", 0, 0); W3 = board.Pin("", 0, 0); W4 = board.Pin("", 0, 0); foreach (var w in new[] { W1, W2, W3, W4 }) w.Visible = false; river = board.Piece("7DD3FC", W1, W2, W3, W4); river.Lift = -0.05; river.Thick = 0.02;
            T = board.Pin("T", 0, 0, "15803D"); A = board.Pin("A", 0, 0); B = board.Pin("B", 0, 0); C = board.Pin("C", 0, 0); D = board.Pin("D", 0, 0); T.Side = 90; A.Side = 225; B.Side = 250; C.Side = 45; D.Side = 270; down = board.Band(EuclidBoard.Ink, T, A); bank = board.Band(EuclidBoard.Ink, A, C, D); sight = board.Dashed(EuclidBoard.Red, T, D);
            string M(double v) => $"{Num(v, 1)} m"; lengths = new[] { board.Length(T, A, () => width.Closed && !Second || second.Closed && Second ? M(Here.wide) : "?", EuclidBoard.Red), board.Length(A, B, () => M(Here.ab)), board.Length(B, C, () => M(BC)), board.Length(C, D, () => M(CD)) }; lengths[3].Other = false;
            EuclidAngle G(EuclidPin x, EuclidPin v, EuclidPin y, string ink) => board.Angle(x, v, y, ink, () => ""); angles = new[] { G(T, A, B, EuclidBoard.Green), G(B, C, D, EuclidBoard.Green), G(A, B, T, EuclidBoard.Blue), G(C, B, D, EuclidBoard.Blue) };
            place = Choice("place", "Place", new[] { "Place 1", "Place 2" }, () => { walk.Value = Second ? 1.0 / parts * 100 : 100; Message = Free; }); walk = Slider("walk", "BC compared with AB", 20, 100, 5, 100, "%", () => Message = Free); Ask(); ReadAfter(width, "River, place 1", () => $"{one.wide} m"); ReadAfter(second, "River, place 2", () => $"{two.wide} m"); Formula = () => Second ? "`tri TAB` and `tri DCB`, place 2" : "`tri TAB` and `tri DCB`, place 1"; Message = Free;
        }
        double Part => walk.Value / 100; double BC => Here.ab * Part; double CD => Here.wide * Part;
        protected override void Pose(double dt)
        {
            var n = Here; double k = Math.Min(9 / (2.0 * n.ab), 7.4 / (2.0 * n.wide)), left = -n.ab * k, y = 0.1; A.To(left, y); T.To(left, y + n.wide * k); B.To(0, y); C.To(BC * k, y); D.To(BC * k, y - CD * k); W1.To(-16, y + 0.06); W2.To(16, y + 0.06); W3.To(16, y + n.wide * k - 0.06); W4.To(-16, y + n.wide * k - 0.06); board.Update();
        }
        Action See(string say, int at, double part) => () => { place.Index = at; walk.Value = part * 100; Message = say; };

        void Ask()
        {
            string rule = R.VertOpp; Questions.Add(new Question
            {
                Number = "1.1", Concept = "Prove that triangles are congruent", Marks = 4, Level = 3, Ask = "Place 1: Prove that `tri TAB == tri DCB`. Fill the gaps.",
                Gaps = new Gaps { Rows = new[] { $"In `tri TAB` and `tri DCB`: `hat(A) = hat(C) = 90°` | {R.Given}", "`AB = CB` | [0]", "`T hat(B) A =` [1] | [2]", "`:. tri TAB == tri DCB` | [3]" }, All = new[] { new Gap(R.Given, R.Common, R.Congruent) { Help = "Read the sentence about place 1." }, new Gap("`D hat(B) C`", "`B hat(D) C`", "`B hat(C) D`") { Help = "The lines TD and AC cross at B." }, new Gap(rule, R.Line, R.Isosceles) { Help = "These two angles lie opposite each other at B." }, new Gap(R.AAS, R.SAS, R.RHS) { Help = "Count: how many angles and how many sides did you use?" } } },
                Why = "Two angles and a side: the side AB lies between the two angles, and so does CB.", Show = See("The lines TD and AC cross at B. Compare the two triangles.", 0, 1)
            });
            Questions.Add(width = new Question
            {
                Number = "1.2", Concept = "Use congruent triangles", Marks = 1, Level = 1, Unit = "m", Ask = "Place 1: How wide is the river there?", Reply = Reply.Exact($"{one.wide}"), Slips = { new Slip { Code = "wrong-partner", Typed = () => $"{one.ab}", Help = "TA belongs to DC, and not to BC." } }, Working = () => new[] { $"`TA = DC = {one.wide}` m ({R.Congruent})" }, Show = See("Which side of triangle DCB belongs to TA?", 0, 1), Prove = See("Thandeka can measure DC on land. It is as long as the river is wide.", 0, 1)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "An angle in a right-angled triangle", Marks = 2, Level = 2, Unit = "°", Ask = $"Place 1: `T hat(B) A = {angle}°`, to the nearest degree. Calculate the size of `hat(D)`.", Reply = Reply.Exact($"{90 - angle}"), Slips = { new Slip { Code = "wrong-partner", Typed = () => $"{angle}", Help = "That is the size of `D hat(B) C`, and not of D." }, new Slip { Code = "right-angle-left-out", Typed = () => $"{180 - angle}", Help = "Triangle DCB also has an angle of 90° at C." } }, Working = () => new[] { $"`D hat(B) C = {angle}°` ({R.VertOpp})", $"`hat(D) = 180° - 90° - {angle}° = {90 - angle}°` ({R.Sum})" }, Show = See("Look at triangle DCB. Which two angles do you know?", 0, 1)
            });
            double part = 1.0 / parts; Questions.Add(new Question
            {
                Number = "1.4", Concept = "Prove that triangles are similar", Marks = 3, Level = 3, Ask = "Place 2: Prove that `tri TAB ||| tri DCB`. Fill the gaps.",
                Gaps = new Gaps { Rows = new[] { $"In `tri TAB` and `tri DCB`: `hat(A) = hat(C) = 90°` | {R.Given}", $"`T hat(B) A = D hat(B) C` | {R.VertOpp}", "`hat(T) = hat(D)` | [0]", "`:. tri TAB ||| tri DCB` | [1]" }, All = new[] { new Gap(R.Sum, R.Congruent, R.Given) { Help = "You know two equal angles already. Why must the third ones be equal?" }, new Gap(R.Equiangular, R.AAS, R.Proportion) { Help = "You proved something about the angles, and AB is not equal to CB here." } } },
                Why = "AB and CB have different lengths here, so the triangles are not congruent.", Show = See("The angles are the same as before. But what about the sides?", 1, part)
            });
            Questions.Add(second = new Question
            {
                Number = "1.5", Concept = "Calculate a side with a ratio", Marks = 3, Level = 2, Unit = "m", Ask = "Place 2: Calculate the width of the river, TA.", Reply = Reply.Exact($"{two.wide}"), Slips = { new Slip { Code = "same-difference", Typed = () => $"{two.wide / parts + two.ab - two.ab / parts}", Help = "You added. The sides have the same ratio, and not the same difference." }, new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(two.wide, parts * parts).ToString(), Help = "AB is longer than CB. So TA must be longer than DC." }, new Slip { Code = "congruent-for-similar", Typed = () => $"{two.wide / parts}", Help = "That would be right if the triangles were congruent." } },
                Working = () => new[] { $"`TA/DC = AB/CB` ({R.Similar})", $"`TA/{two.wide / parts} = {two.ab}/{two.ab / parts} = {parts}`", $"`TA = {parts} * {two.wide / parts} = {two.wide}` m" }, Show = See("How many times does BC fit into AB?", 1, part)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Pythagoras in a story", Marks = 2, Level = 3, Unit = "m", Ask = "Place 2: Thandeka wants to tie a rope from pole B to the tree T. How long must the rope be, without the knots?", Reply = Reply.Exact($"{two.tb}"), Follow = () => { double v = second.TypedValue, r = Math.Sqrt(v * v + two.ab * two.ab); return !second.Missed || double.IsNaN(v) || v <= 0 || v == two.wide ? null : Reply.Rounded(r, 2); }, Slips = { new Slip { Code = "sides-added", Typed = () => $"{two.ab + two.wide}", Help = "Add the SQUARES of the two sides, and then take the root." } }, Working = () => new[] { $"`TB^2 = {two.ab}^2 + {two.wide}^2 = {two.tb * two.tb}`", $"`TB = {two.tb}` m" }, Show = See("TB is the hypotenuse of triangle TAB.", 1, part)
            });
        }
    }
}
