using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A mast with two cables: two right-angled triangles that share a side, a root, and a test for a right angle.</summary>
    public class MastCables : Grade8Problem
    {
        int h, d1, c1, d2, c2, e; LabChoice show; G8Figure f; bool Right90 => c1 * c1 + c2 * c2 == (d1 + d2) * (d1 + d2);
        public override string Id => "exam-g8-mast-cables"; public override string Title => "Two cables for a mast"; public override string Topic => Grade8Topic.Pythagoras;
        public override string Aim => "Use the theorem of Pythagoras in two triangles, and test for a right angle.";
        public override string Model => "The cables are straight, and the ground is level. Real cables hang down a little.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2023 P2, question 4", "Free State, Grade 8 November 2024 P2, question 4.2 and 4.3", "Free State, Grade 8 November 2025 P2, question 4", "Gauteng, Grade 8 November 2017, question 4.2" };
        public override string[] Problem => new[] { "Two cables, AB and AC, hold up the mast AD of a radio station. B, D and C lie in a straight line on level ground. AD is perpendicular to BC.", $"`AB = {c1}` m, `BD = {d1}` m and `AC = {c2}` m." };
        protected override void Build()
        {
            (h, d1, c1, d2, c2, e) = Of(Random, (12, 5, 13, 9, 15, 7), (12, 9, 15, 16, 20, 8), (8, 6, 10, 15, 17, 5), (15, 8, 17, 20, 25, 9), (24, 7, 25, 10, 26, 10), (12, 5, 13, 16, 20, 6), (24, 18, 30, 32, 40, 11)); Scene.Room = "EuclidClassroom"; double u = Math.Min(4.4 / h, 9.0 / (d1 + d2)), x = (d1 - d2) * u / 2, y = -h * u / 2; f = new G8Figure(Scene, -6, 6, -3.1, 3.1);
            f.Pin("A", x, y + h * u, 90).Pin("B", x - d1 * u, y, 210).Pin("D", x, y, 270).Pin("C", x + d2 * u, y, 330).Pin("E", x, y + e * u, 0); f.Line("BC", 0.5); f.Line("AD", 0, EuclidBoard.Amber).Line.Pixels = 5; f.Line("AB", 0, EuclidBoard.Blue); f.Line("AC", 0, EuclidBoard.Red); f.Line("EB", 0, EuclidBoard.Green).Line.Dashed = true; f.Angle("ADC", EuclidBoard.Ink, () => "").Square = true; f.Angle("BAC", EuclidBoard.Purple, () => "?");
            void L(string s, Func<string> t, string ink, bool other) { f.Board.Length(f[s[0]], f[s[1]], t, ink).Other = other; } L("BD", () => $"{d1} m", EuclidBoard.Ink, true); L("AB", () => $"{c1} m", EuclidBoard.Blue, true); L("AC", () => $"{c2} m", EuclidBoard.Red, false); show = Choice("show", "Show", new[] { "the two cables", "the angle at A", "the third cable" }); Message = "Which triangles have a right angle?"; Ask();
        }
        protected override void Pose(double dt) { bool third = show.Index == 2; f['E'].Visible = third; f['E'].Spot.Name.Visible = third; f.Board.Bands[4].Visible = third; f.Of("BAC").Visible = show.Index == 1; f.Update(); } Action See(int i, string t) => () => { show.Set(i); Message = t; };
        void Ask()
        {
            Add("1.1", Pick("Hypotenuse", 1, 1, "Which side of triangle ABD is the hypotenuse?", "AB lies opposite the right angle at D.", See(0, "Where is the right angle? Look at the side opposite it."), "AB", ("AD", "AD is a side of the right angle."), ("BD", "BD is a side of the right angle.")));
            Add("1.2", Typed("A short side", 3, 2, "Calculate the height AD of the mast.", Num(h, "m"), new[] { $"`AD^2 = AB^2 - BD^2` ({Why.Pythagoras})", $"`= {c1}^2 - {d1}^2 = {c1 * c1} - {d1 * d1} = {h * h}`", $"`AD = {h}` m" }, See(0, "Which two sides of triangle ABD do you know?"), S("added-the-squares", Exact.Root(c1 * c1 + d1 * d1), "AB is the hypotenuse, so subtract the squares."), S("subtracted-the-sides", (c1 - d1).ToString(), "Subtract the squares of the sides, and not the sides."), S("no-root", (h * h).ToString(), "That is `AD^2`. Take the square root.")));
            Add("1.3", Typed("Two triangles with one side", 3, 3, "Calculate the distance BC on the ground.", Num(d1 + d2, "m"), new[] { $"`DC^2 = {c2}^2 - {h}^2 = {c2 * c2 - h * h}` ({Why.Pythagoras})", $"`DC = {d2}` m", $"`BC = {d1} + {d2} = {d1 + d2}` m" }, See(0, "First calculate DC in triangle ADC."), S("only-one-part", d2.ToString(), "That is DC. Add BD too."), S("with-the-cables", Exact.Root(c1 * c1 + c2 * c2), "You may do that only if the angle at A is 90°. Nobody said so.")));
            int s = c1 * c1 + c2 * c2, g = (d1 + d2) * (d1 + d2); Add("1.4", new Question { Concept = "Is it a right angle", Marks = 4, Level = 4, Ask = Right90 ? "Prove that the angle between the two cables at A is 90°." : "Prove that the angle between the two cables at A is not 90°.", Steps = new Steps { Lines = new[] { $"`AB^2 + AC^2 = {c1 * c1} + {c2 * c2} = {s}`", $"`BC^2 = {d1 + d2}^2 = {g}`", Right90 ? "`:. AB^2 + AC^2 = BC^2`" : "`:. AB^2 + AC^2 != BC^2`", Right90 ? $"`:. B hat(A) C = 90°` ({Why.ConversePythagoras})" : "`:. B hat(A) C` is not 90°" }, Rank = new[] { 1, 1, 2, 3 }, Extra = new[] { $"`AB + AC = {c1 + c2}`, and `BC = {d1 + d2}`" } }, Why = "The theorem works only with a right angle, so the three squares decide.", Show = See(1, "Compare the squares of the three sides of triangle ABC.") }, See(1, Right90 ? "The cables are perpendicular." : "Look at the corner at A: it is close to 90°, but not equal to it."));
            int r = e * e + d1 * d1; var root = Reply.Exact($"sqrt({r})"); root.Hint = "√…"; root.Keys = new[] { "√", "(", ")" }; Add("1.5", Typed("Leave the answer as a root", 2, 3, $"A third cable goes from B to a point E on the mast, {e} m above the ground. Calculate its length. Leave your answer as a square root if it is not a whole number.", root, new[] { $"`BE^2 = {d1}^2 + {e}^2 = {r}`", $"`BE = {Exact.Root(r)}` m" }, See(2, "Look at triangle BDE."), S("no-root", r.ToString(), "That is `BE^2`. Take the square root."), S("added-the-sides", (d1 + e).ToString(), "Add the squares of the sides, and not the sides.")));
        }
    }
}
