using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>Paths in a park. Four paths meet at O, and a second straight path may be parallel to the first one.</summary>
    public class ParkPaths : Grade8Problem
    {
        int x, k, mid, c, up, right; G8Figure f; LabChoice show; public G8Figure Figure => f;
        public override string Id => "exam-g8-park-paths"; public override string Title => "Paths in a park"; public override string Topic => Grade8Topic.Lines;
        public override string Aim => "Write an equation from a straight line, and prove that two lines are parallel.";
        public override string Model => "The paths are lines without a width, and the park is flat.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2018, question 8.1 and 8.2", "KwaZulu-Natal, Grade 8 November 2023 P2, question 3.1 and 3.3", "Free State, Grade 8 November 2025 P2, question 2.2", "Gauteng, Grade 8 November 2020, question 10.1" };
        public override string[] Problem => new[] { "The map shows paths in a park. AOB, COE and FHG are straight paths, and H lies on COE. The path OD starts at O.", $"`A hat(O) C = {k}x`, `C hat(O) D = {mid}°` and `D hat(O) B = x + {c}°`. Nothing says that AB and FG are parallel." };
        protected override void Build()
        {
            do { x = From(Random, 20, 34); k = From(Random, 2, 3); c = From(Random, 5, 30); up = k * x; right = x + c; mid = 180 - up - right; } while (up < 48 || up > 76 || right < 34 || right > 64 || mid < 46 || mid > 84 || up == mid || up == right);
            Scene.Room = "EuclidExamPark"; double t = Math.PI - up * Math.PI / 180, e = right * Math.PI / 180; const double oy = 0.9, hy = -2.0; double Cx(double y) => (y - oy) / Math.Tan(t); double hx = Cx(hy); f = new G8Figure(Scene, -6.2, 6.2, -4.2, 4.5, new V3(0, 0.03, 0), true); double s = -hx / 2;
            f.Pin("O", s, oy, 265).Pin("A", -5.3, oy).Pin("B", 5.3, oy).Pin("C", s + 3.2 * Math.Cos(t), oy + 3.2 * Math.Sin(t)).Pin("D", s + 3.2 * Math.Cos(e), oy + 3.2 * Math.Sin(e)).Pin("H", s + hx, hy, 250).Pin("E", s + Cx(-3.7), -3.7).Pin("F", -5.3, hy).Pin("G", 5.3, hy);
            f.Line("AB", 0.3); f.Line("CE", 0.1); f.Line("OD"); f.Line("FG", 0.3); f.Angle("AOC", EuclidBoard.Red, () => $"`{k}x`"); f.Angle("COD", EuclidBoard.Amber, () => $"{mid}°"); f.Angle("DOB", EuclidBoard.Blue, () => $"`x + {c}°`"); f.Angle("EOB", EuclidBoard.Purple, () => show.Index == 1 ? "?" : ""); f.Angle("FHO", EuclidBoard.Green, () => show.Index == 2 ? $"{up}°" : "");
            show = Choice("show", "Show", new[] { "the three angles at O", "the angle opposite", "the angle at H" }); Message = "Which angles lie together on a straight line?"; Ask();
        }
        protected override void Pose(double dt) => f.Update(); Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            Reply deg(double v) => Num(v, "degrees"); Add("1.1", Typed("Equation from a straight line", 3, 2, "Calculate `x`.", deg(x), new[] { $"`{k}x + {mid}° + x + {c}° = 180°` ({Why.StraightLine})", $"`{k + 1}x = {180 - mid - c}°`", $"`x = {x}°`" }, See(0, "What do the three angles above AB make together?"), S("used-360", new Fraction(360 - mid - c, k + 1).ToString(), "Above the line AB there are 180°, and not 360°."), S("forgot-a-number", new Fraction(180 - mid, k + 1).ToString(), $"The {c}° is a part of the 180° too.")));
            Add("1.2", Typed("Use x to find an angle", 1, 1, "What is the size of `A hat(O) C`?", deg(up), new[] { $"`{k} * {x}° = {up}°`" }, See(0, "Put your answer in the place of `x`."), S("x-itself", x.ToString(), $"The angle is `{k}x`, and not `x`.")));
            Add("1.3", new Question { Concept = "Statement and reason", Marks = 2, Level = 1, Ask = "Write down the size of `B hat(O) E`, with a reason.", Gaps = new Gaps { Rows = new[] { "`B hat(O) E =` [0] | [1]" }, All = new[] { Fill("AB and CE are straight lines that cross at O.", $"{up}°", $"{180 - up}°", $"{right}°", $"{mid}°"), Fill("The angles lie opposite each other at O.", Why.VertOpp, Why.StraightLine, Why.RoundPoint) } }, Why = $"`B hat(O) E = A hat(O) C = {up}°` ({Why.VertOpp}).", Show = See(1, "Which angle lies opposite it at O?") });
            Add("1.4", new Question { Concept = "Prove that lines are parallel", Marks = 3, Level = 3, Ask = $"A ranger measures `F hat(H) O = {up}°`. Prove that `AB || FG`.", Steps = new Steps { Lines = new[] { $"`A hat(O) C = {k}x = {up}°`", $"`F hat(H) O = {up}°` (given)", "`:. A hat(O) C = F hat(H) O`", $"`:. AB || FG` ({Why.CorrespEqual})" }, Rank = new[] { 1, 1, 2, 3 }, Extra = new[] { $"`A hat(O) C + F hat(H) O = 180°` ({Why.CoIntSupp})" } }, Why = "Equal corresponding angles show that two lines are parallel.", Show = See(2, "The angles at O and H lie in the same place at both paths.") }, See(2, "The two equal angles lie in the same place at O and at H."));
            Add("1.5", Typed("Angle on parallel lines", 2, 2, "Calculate the size of `O hat(H) G`.", deg(180 - up), new[] { $"`O hat(H) G = 180° - {up}°` ({Why.StraightLine})", $"`= {180 - up}°`" }, See(2, "FHG is a straight path."), S("equal", up.ToString(), "`F hat(H) O` and `O hat(H) G` lie next to each other. Are they equal?")));
        }
    }
}
