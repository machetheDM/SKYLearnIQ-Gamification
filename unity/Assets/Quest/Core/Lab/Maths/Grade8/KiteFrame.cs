using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A learner builds a kite: isosceles triangles, the angles of a quadrilateral, and equal sides.</summary>
    public class KiteFrame : Grade8Problem
    {
        int top, low, sideA, sideC; G8Figure f; LabChoice show; public G8Figure Figure => f; int Base => (180 - top) / 2; int Lower => (180 - low) / 2;
        public override string Id => "exam-g8-kite-frame"; public override string Title => "The frame of a kite"; public override string Topic => Grade8Topic.Shapes;
        public override string Aim => "Use the properties of isosceles triangles and quadrilaterals to find angles and sides.";
        public override string Model => "The string is straight, and the sticks have no thickness.";
        public override string[] PastPapers => new[] { "Free State, Grade 8 November 2024 P2, question 3.2.2 and 3.2.4", "Gauteng, Grade 8 November 2020, question 11.3", "Free State, Grade 8 November 2025 P2, question 3.3", "KwaZulu-Natal, Grade 8 November 2023 P2, question 3.2" };
        public override string[] Problem => new[] { "Nandi builds a kite ABCD. `AB = AD` and `CB = CD`. The stick BD divides it into two triangles.", $"`B hat(A) D = {top}°` and `B hat(C) D = {low}°`. The perimeter of the kite is {2 * (sideA + sideC)} cm." };
        protected override void Build()
        {
            do { top = 2 * From(Random, 42, 62); low = 2 * From(Random, 20, 34); double ratio = Math.Sin(top * Math.PI / 360) / Math.Sin(low * Math.PI / 360); sideA = From(Random, 30, 45); sideC = (int)Math.Round(sideA * ratio); } while (sideC < sideA + 8 || sideC > 90);
            Scene.Room = "EuclidKiteShop"; double w = 2.3, up = w * G8Figure.Cot(top / 2.0), down = w * G8Figure.Cot(low / 2.0), m = (up - down) / 2; f = new G8Figure(Scene, -4, 4, -(up + down) / 2 - 0.5, (up + down) / 2 + 0.5); f.Pin("A", 0, up - m, 90).Pin("B", -w, -m).Pin("C", 0, -down - m, 270).Pin("D", w, -m); f.Line("ABCDA", 0, EuclidBoard.Blue); f.Line("BD", 0, EuclidBoard.Amber); f.Strokes("AB"); f.Strokes("AD"); f.Strokes("CB", 2); f.Strokes("CD", 2);
            f.Angle("BAD", EuclidBoard.Red, () => $"{top}°"); f.Angle("BCD", EuclidBoard.Green, () => $"{low}°"); f.Angle("ABD", EuclidBoard.Purple, () => show.Index == 1 ? "?" : ""); f.Angle("DBC", EuclidBoard.Pink, () => ""); f.Angle("ADC", EuclidBoard.Purple, () => show.Index == 2 ? "?" : "").Reach = 34; show = Choice("show", "Show", new[] { "what is given", "triangle ABD", "the whole angle at D" }); Message = "Small strokes show which sides are equal."; Ask();
        }
        protected override void Pose(double dt) { f.Of("ABD").Visible = show.Index == 1; f.Of("DBC").Visible = false; f.Of("ADC").Visible = show.Index == 2; f.Update(); } Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            Reply deg(double v) => Num(v, "degrees"); Add("1.1", Pick("Name the triangle", 1, 1, "What kind of triangle is ABD?", "`AB = AD`, so two sides are equal.", See(0, "Which sides have the same strokes?"), "Isosceles", ("Equilateral", $"For three equal sides, every angle must be 60°. Here one is {top}°."), ("Scalene", "`AB = AD`, so two sides are equal.")));
            Add("1.2", Pick("Diagonals of a kite", 1, 1, "Nandi also puts in the stick AC. What is true in every kite?", "A and C each lie equally far from B and D, so AC is perpendicular to BD and cuts it in half.", See(0, "Fold the kite along AC. Where does B go?"), "`AC perp BD`", ("`AC = BD`", "That is true in a rectangle. The sticks of a kite may have different lengths."), ("`AC || BD`", "The two sticks cross each other.")));
            Add("1.3", Typed("Isosceles triangle", 3, 2, "Calculate the size of `A hat(B) D`.", deg(Base), new[] { $"`A hat(B) D = A hat(D) B` ({Why.OppEqualSides})", $"`2 A hat(B) D = 180° - {top}° = {180 - top}°` ({Why.AngleSum})", $"`A hat(B) D = {Base}°`" }, See(1, "Which two angles of triangle ABD are equal?"), S("did-not-halve", (180 - top).ToString(), "That is the sum of the two equal angles."), S("used-360", ((360 - top) / 2).ToString(), "ABD is a triangle, so its angles make 180°.")));
            int whole = (360 - top - low) / 2; Add("1.4", Typed("Angles of a kite", 3, 3, "Calculate the size of `A hat(D) C`.", deg(whole), new[] { "`A hat(D) C = A hat(B) C` in a kite", $"`2 A hat(D) C = 360° - {top}° - {low}° = {360 - top - low}°` ({Why.QuadSum})", $"`A hat(D) C = {whole}°`" }, See(2, "Use the angles of the quadrilateral, or both triangles."), S("only-one-triangle", Base.ToString(), "That is only the part of the angle in triangle ABD."), S("did-not-halve", (360 - top - low).ToString(), "That is the sum of the angles at B and D."), S("lower-part", Lower.ToString(), "That is only the part of the angle in triangle CBD.")));
            Add("1.5", Typed("Equation from a perimeter", 3, 3, $"CD is {sideC - sideA} cm longer than AD. How long is AD?", Num(sideA, "cm"), new[] { $"`AD = x` and `CD = x + {sideC - sideA}`", $"`2x + 2(x + {sideC - sideA}) = {2 * (sideA + sideC)}`", $"`4x = {2 * (sideA + sideC) - 2 * (sideC - sideA)}`, so `x = {sideA}` cm" }, See(0, "Call AD `x`. How long are the other three sides?"), S("the-long-side", sideC.ToString(), "That is the length of CD."), S("quarter", Exact.Num((sideA + sideC) / 2.0), "The four sides are not equal.")));
            Add("1.6", new Question { Concept = "Prove that two angles are equal", Marks = 4, Level = 4, Ask = "Without any sizes, prove that `A hat(B) C = A hat(D) C`.", Steps = new Steps { Lines = new[] { $"In triangle ABD: `A hat(B) D = A hat(D) B` ({Why.OppEqualSides})", $"In triangle CBD: `C hat(B) D = C hat(D) B` ({Why.OppEqualSides})", "`:. A hat(B) D + C hat(B) D = A hat(D) B + C hat(D) B`", "`:. A hat(B) C = A hat(D) C`" }, Rank = new[] { 1, 1, 2, 3 }, Extra = new[] { $"`A hat(B) D = C hat(B) D` ({Why.AltEqual})" } }, Why = "Each part of the angle at B is equal to the same part of the angle at D.", Show = See(1, "Divide the angle at B into two parts, and do the same at D.") }, See(2, "Both triangles are isosceles, so the two halves match."));
        }
    }
}
