using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A small model of a ramp and the real ramp: similar right-angled triangles, and a third triangle that is congruent to the model.</summary>
    public class LoadingRamps : Grade8Problem
    {
        int a, b, c, k, w; G8Figure f; LabChoice show; public G8Figure Figure => f;
        public override string Id => "exam-g8-loading-ramps"; public override string Title => "The model of a ramp"; public override string Topic => Grade8Topic.Shapes;
        public override string Aim => "Use similar and congruent triangles to find sides and angles.";
        public override string Model => "The figure is not drawn to scale: the real ramp is much larger than it looks here.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2017, question 4.3", "Gauteng, Grade 8 November 2018, question 8.3 and 8.4", "Gauteng, Grade 8 November 2020, question 11.1 and 11.2", "Free State, Grade 8 November 2025 P2, question 3.2" };
        public override string[] Problem => new[] { $"Sam cuts a model of a loading ramp from cardboard: triangle ABC with `hat(B) = 90°`, `AB = {a}` cm, `BC = {b}` cm and `hat(C) = {w}°`.", $"The real ramp is triangle DEF, and `tri ABC ||| tri DEF`. Its height is `DE = {a * k}` cm.", "Sam also cuts triangle PQR, and `tri PQR == tri ABC`." };
        protected override void Build()
        {
            (a, b, c) = Of(Random, (5, 12, 13), (6, 8, 10), (8, 15, 17), (9, 12, 15)); k = Of(Random, 4, 5, 6, 8, 10); w = (int)Math.Round(Math.Atan2(a, b) * 180 / Math.PI); Scene.Room = "EuclidExamRoadCut"; f = new G8Figure(Scene, -6.8, 6.8, -4, 4.2); double u = 3.2 / b, v = 6.4 / b; double ha = a * u, hd = a * v;
            f.Pin("B", -6, 0.9).Pin("C", -6 + 3.2, 0.9).Pin("A", -6, 0.9 + ha).Pin("E", -0.4, -3).Pin("F", 6, -3).Pin("D", -0.4, -3 + hd); double g = 200 * Math.PI / 180; (double, double) T(double x, double y) => (x * Math.Cos(g) - y * Math.Sin(g) - 2.9, x * Math.Sin(g) + y * Math.Cos(g) - 1.2); var (qx, qy) = T(0, 0); var (rx, ry) = T(3.2, 0); var (px, py) = T(0, ha); f.Pin("Q", qx, qy).Pin("R", rx, ry).Pin("P", px, py);
            foreach (string s in new[] { "AB", "BC", "CA" }) f.Line(s, 0, EuclidBoard.Blue); foreach (string s in new[] { "DE", "EF", "FD" }) f.Line(s, 0, EuclidBoard.Red); foreach (string s in new[] { "PQ", "QR", "RP" }) f.Line(s, 0, EuclidBoard.Green); void L(string s, Func<string> t, string ink, bool other) { f.Board.Length(f[s[0]], f[s[1]], t, ink).Other = other; }
            L("AB", () => $"{a}", EuclidBoard.Blue, true); L("BC", () => $"{b}", EuclidBoard.Blue, true); L("DE", () => $"{a * k}", EuclidBoard.Red, true); L("EF", () => "?", EuclidBoard.Red, true); foreach (string s in new[] { "ABC", "DEF", "PQR" }) f.Angle(s, EuclidBoard.Grey, () => "").Square = true; f.Angle("ACB", EuclidBoard.Purple, () => $"{w}°"); f.Angle("EFD", EuclidBoard.Purple, () => show.Index == 1 ? "?" : ""); f.Angle("QPR", EuclidBoard.Green, () => show.Index == 2 ? "?" : ""); show = Choice("show", "Show", new[] { "the sides", "the real ramp", "triangle PQR" }); Message = "The order of the letters shows which corners belong together."; Ask();
        }
        protected override void Pose(double dt) => f.Update(); Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            Add("1.1", Pick("Angles of similar triangles", 1, 1, "How large is `hat(F)`, and why?", "`hat(C)` and `hat(F)` belong together, and similar triangles have equal angles.", See(1, "Which corner of ABC belongs to F?"), $"{w}°, because similar triangles have equal angles", ($"{w * k}°, because the ramp is {k} times as large", "The sides grow, but the angles stay the same."), ($"{90 - w}°, because of the right angle", "That is the size of `hat(A)` and `hat(D)`.")));
            Add("1.2", Typed("How many times as large", 2, 1, "How many times as long are the sides of DEF as the sides of ABC?", Num(k), new[] { $"`DE/AB = {a * k}/{a}`", $"`= {k}`" }, See(0, "Compare DE and AB."), S("subtracted", (a * k - a).ToString(), "That is how much longer it is. How many *times* as long is it?".Replace("*", ""))));
            Add("1.3", Typed("Missing side of similar triangles", 3, 2, "Calculate the length of EF.", Num(b * k, "cm"), new[] { "EF belongs to BC", $"`EF = {k} * {b}`", $"`= {b * k}` cm" }, See(0, "Which side of ABC belongs to EF?"), S("added", (b + a * k - a).ToString(), "Similar figures grow by multiplying, and not by adding."), S("the-other-side", (a * k).ToString(), "That is DE. EF belongs to BC.")));
            Add("1.4", new Question { Concept = "Congruent triangles", Marks = 3, Level = 2, Ask = "Complete the table for triangle PQR.", Gaps = new Gaps { Heads = new[] { "Part of PQR", "Size" }, Rows = new[] { "QR | [0]", "`hat(Q)` | [1]", "`hat(P)` | [2]" }, All = new[] { Fill("QR belongs to BC.", $"{b} cm", $"{a} cm", $"{b * k} cm"), Fill("Q belongs to B.", "90°", $"{w}°", $"{90 - w}°"), Fill("P belongs to A. Use the sum of the angles.", $"{90 - w}°", $"{w}°", "90°") } }, Why = $"PQR has the same sides and angles as ABC: `hat(P) = hat(A) = 180° - 90° - {w}° = {90 - w}°`.", Show = See(2, "P belongs to A, Q to B, and R to C.") });
            int n = k - 1; Add("1.5", new Question { Concept = "Prove that triangles are not congruent", Marks = 2, Level = 3, Ask = "Sam says that ABC and DEF are congruent, because all their angles are equal. Show why Sam is wrong.", Steps = new Steps { Lines = new[] { "Congruent triangles have equal angles, and equal sides too.", $"AB belongs to DE. `AB = {a}` cm, but `DE = {a * k}` cm.", "So ABC and DEF are similar, but not congruent." }, Extra = new[] { "All triangles with a right angle are congruent." } }, Why = $"The sides are not equal: DE is {n * a} cm longer than AB.", Show = See(0, "What do congruent triangles need, apart from equal angles?") }, See(0, "Compare the sides that belong together."));
            Add("1.6", Typed("Side of the small triangle", 2, 2, $"The sloping side of the real ramp is `DF = {c * k}` cm. How long is AC?", Num(c, "cm"), new[] { $"`AC = {c * k}/{k}`", $"`= {c}` cm" }, See(0, "AC belongs to DF, and ABC is the smaller triangle."), S("multiplied", (c * k * k).ToString(), "ABC is the smaller triangle, so divide.")));
        }
    }
}
