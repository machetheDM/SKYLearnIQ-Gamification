using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>Steel beams of a bridge: two parallel beams with a triangle between them. Names of pairs, sizes with reasons, an equation, and why a triangle has 180°.</summary>
    public class BridgeAngles : Grade8Problem
    {
        int a, b, x, k, c, d; G8Figure f; LabChoice show; public G8Figure Figure => f;
        public override string Id => "exam-g8-bridge-angles"; public override string Title => "Beams of a bridge"; public override string Topic => Grade8Topic.Lines;
        public override string Aim => "Use parallel lines and a triangle to find angles, with reasons.";
        public override string Model => "The beams are drawn as lines. The figure shows the angles at their true size, but a figure in a paper usually doesn't.";
        public override string[] PastPapers => new[] { "Free State, Grade 8 November 2024 P2, question 3.1", "Free State, Grade 8 November 2025 P2, question 2.1", "Gauteng, Grade 8 November 2017, question 4.1", "Gauteng, Grade 8 November 2020, question 10.3" };
        public override string[] Problem => new[] { "An engineer draws the steel beams of a small bridge. The beams APB and CQRD are parallel: `AB || CD`. The beams PQ and PR make a triangle with CD.", $"`A hat(P) Q = {a}°`. Later the engineer writes `B hat(P) R = x + {c}°` and `P hat(R) D = {k}x + {d}°`." };
        protected override void Build()
        {
            do { a = From(Random, 44, 72); x = From(Random, 24, 48); c = From(Random, 5, 30); k = From(Random, 2, 3); b = x + c; d = 180 - b - k * x; } while (b < 42 || b > 72 || a == b || a + b > 134 || d < 3 || d > 40);
            Scene.Room = "EuclidExamStringBoard"; const double H = 2.1; double q = -2 * H * G8Figure.Cot(a), r = 2 * H * G8Figure.Cot(b), m = (q + r) / 2; f = new G8Figure(Scene, -6.2, 6.2, -3.4, 3.4); f.Pin("P", -m, H, 90).Pin("Q", q - m, -H, 260).Pin("R", r - m, -H, 280).Pin("A", -5.2, H).Pin("B", 5.2, H).Pin("C", -5.2, -H).Pin("D", 5.2, -H); f.Line("AB", 0.4); f.Line("CD", 0.4); f.Line("PQ"); f.Line("PR"); f.Arrows("AB", 1, 0.08); f.Arrows("CD", 1, 0.08);
            f.Angle("APQ", EuclidBoard.Amber, () => $"{a}°"); f.Angle("PQR", EuclidBoard.Blue, () => show.Index == 1 ? "?" : ""); f.Angle("BPR", EuclidBoard.Red, () => show.Index == 2 ? $"`x + {c}°`" : ""); f.Angle("PRD", EuclidBoard.Green, () => show.Index == 2 ? $"`{k}x + {d}°`" : ""); f.Angle("QPR", EuclidBoard.Purple, () => show.Index == 0 ? "" : show.Index == 1 ? "?" : ""); f.Angle("PRQ", EuclidBoard.Pink, () => "");
            show = Choice("show", "Show", new[] { "the given angle", "the triangle", "the equation" }); Message = "Look which lines are parallel. Small arrows show them."; Ask();
        }
        protected override void Pose(double dt) => f.Update(); Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            string lines = "`AB || CD`"; Add("1.1", Pick("Name the pair of angles", 1, 1, "What kind of pair are `A hat(P) Q` and `P hat(Q) R`?", "They lie between the parallel lines, on different sides of PQ.", See(1, "On which sides of PQ do the two angles lie?"), "Alternate angles", ("Corresponding angles", "Corresponding angles lie in the same place at both lines."), ("Co-interior angles", "Co-interior angles lie on the same side of PQ."), ("Vertically opposite angles", "Vertically opposite angles have the same corner.")));
            Add("1.2", new Question { Concept = "Statement and reason", Marks = 2, Level = 1, Ask = "Write down the size of `P hat(Q) R`, with a reason.", Gaps = new Gaps { Rows = new[] { "`P hat(Q) R =` [0] | [1]" }, All = new[] { Fill("Alternate angles on parallel lines are equal.", $"{a}°", $"{180 - a}°", $"{90 - a}°"), Fill("The two angles lie on different sides of PQ.", Why.Alt(lines), Why.Corresp(lines), Why.CoInt(lines), Why.VertOpp) } }, Why = $"`P hat(Q) R = {a}°` ({Why.Alt(lines)}).", Show = See(1, "Use the parallel lines.") });
            Reply deg(double v) => Num(v, "degrees"); Add("1.3", Typed("Equation from co-interior angles", 3, 3, "Calculate `x`.", deg(x), new[] { $"`x + {c}° + {k}x + {d}° = 180°` ({Why.CoInt(lines)})", $"`{k + 1}x = {180 - c - d}°`", $"`x = {x}°`" }, See(2, "How do `B hat(P) R` and `P hat(R) D` lie?"), S("made-equal", new Fraction(Math.Abs(d - c), k - 1).ToString(), "These angles are co-interior. They are not equal, but make 180° together."), S("forgot-the-numbers", new Fraction(180, k + 1).ToString(), $"The {c}° and the {d}° are a part of the 180° too.")));
            Add("1.4", Typed("Angle on a straight line", 3, 2, "Calculate the size of `Q hat(P) R`.", deg(180 - a - b), new[] { $"`B hat(P) R = {x}° + {c}° = {b}°`", $"`Q hat(P) R = 180° - {a}° - {b}°` ({Why.StraightLine})", $"`= {180 - a - b}°`" }, See(1, "Three angles lie at P on the line AB."), S("only-the-first-angle", (180 - a).ToString(), $"There are three angles at P. Take {b}° away too."), S("x-instead-of-the-angle", (180 - a - x).ToString(), $"`B hat(P) R` is `x + {c}°`, and not `x`.")));
            Add("1.5", new Question { Concept = "Why a triangle has 180°", Marks = 4, Level = 4, Ask = "Show that the three angles of triangle PQR make 180° together. Use the parallel lines, and no sizes.", Steps = new Steps { Lines = new[] { $"`P hat(Q) R = A hat(P) Q` ({Why.Alt(lines)})", $"`P hat(R) Q = B hat(P) R` ({Why.Alt(lines)})", $"`A hat(P) Q + Q hat(P) R + B hat(P) R = 180°` ({Why.StraightLine})", "`:. P hat(Q) R + Q hat(P) R + P hat(R) Q = 180°`" }, Rank = new[] { 1, 1, 1, 2 }, Extra = new[] { $"`P hat(Q) R + P hat(R) Q = 180°` ({Why.CoInt(lines)})" } }, Why = "The parallel lines bring all three angles together at P, on a straight line.", Show = See(1, "Which angles at P are as large as the angles at Q and R?") }, See(1, "The angles at Q and R have equal ones at P, on both sides of `Q hat(P) R`."));
        }
    }
}
