using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The end wall of a hall: a rectangle with a triangle on top, and a door that is not painted.</summary>
    public class WallToPaint : Grade8Problem
    {
        int half, rise, slope, high, doorW, doorH, tin; LabChoice show; Plane p; Outline wall, gable, door, mark, upright; readonly Name[] n = new Name[6]; int Wide => 2 * half; int Box => Wide * high; int Top => half * rise; int Door => doorW * doorH;
        public override string Id => "exam-g8-wall-to-paint"; public override string Title => "A wall to paint"; public override string Topic => Grade8Topic.Area;
        public override string Aim => "Divide a figure into a rectangle and a triangle, and calculate its area and perimeter.";
        public override string Model => "The wall is flat and has no windows.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2018, question 9.1", "Gauteng, Grade 8 November 2019, question 8.1", "Free State, Grade 8 November 2025 P2, question 5.2", "KwaZulu-Natal, Grade 8 November 2023 P2, question 5" };
        public override string[] Problem => new[] { $"The end wall of a school hall is a rectangle with an isosceles triangle on top. The rectangle is {Wide} m wide and {high} m high. Each sloping edge of the roof is {slope} m long.", $"The door is {doorW} m wide and {doorH} m high. The wall is painted, but the door is not." };
        protected override void Build()
        {
            (half, rise, slope) = Of(Random, (4, 3, 5), (8, 6, 10), (12, 5, 13), (6, 8, 10), (12, 9, 15)); high = From(Random, 4, 7); doorW = From(Random, 2, 3); doorH = From(Random, 2, 3); tin = From(Random, 6, 9); Scene.Room = "EuclidClassroom"; double w = half + 3, t = high + rise; double u = Math.Min(7.4 / (2 * w), 4.4 / (t + 2)); p = new Plane(Scene, -w, w, -1.3, t + 0.8, u, u, new V3(0, -t * u / 2, 0)) { Axes = false, Grid = false, Numbers = false, Board = null };
            wall = p.Polygon(Dark, "FCA5A5", (-half, 0), (half, 0), (half, high), (-half, high)); wall.Alpha = 0.75; gable = p.Polygon(Dark, "FDE68A", (-half, high), (half, high), (0, t)); gable.Alpha = 0.8; door = p.Polygon(Dark, "7C4A1E", (-doorW / 2.0, 0), (doorW / 2.0, 0), (doorW / 2.0, doorH), (-doorW / 2.0, doorH)); door.Alpha = 0.95; upright = p.Line(Red, (0, high), (0, t)); upright.Dashed = true; mark = p.Line(Green, (-half, 0), (half, 0), (half, high), (0, t), (-half, high), (-half, 0)); mark.Pixels = 6;
            n[0] = p.Name($"{Wide} m", 0, 0, 270); n[1] = p.Name($"{high} m", half, high / 2.0, 0); n[2] = p.Name($"{slope} m", half / 2.0, high + rise / 2.0, 40); n[3] = p.Name("?", 0, high + rise * 0.45, 0, Red); n[4] = p.Name($"{doorH} m", -doorW / 2.0, doorH / 2.0, 180); n[5] = p.Name($"{doorW} m", 0, doorH, 90); show = Choice("show", "Show", new[] { "the wall", "the height of the triangle", "the outline" }); Message = "Which two figures make up this wall?"; Ask();
        }
        protected override void Pose(double dt) { upright.Visible = n[3].Visible = show.Index == 1; mark.Visible = show.Index == 2; p.Fill(40, 30, 10); } Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            Add("1.1", Pick("Formula for a triangle", 1, 1, "Which formula gives the area of a triangle with base `b` and height `h`?", "A triangle is half of the rectangle with the same base and height.", See(1, "How many of these triangles fill a rectangle of the same width and height?"), "`1/2 b * h`", ("`b * h`", "That is the area of the whole rectangle."), ("`2(b + h)`", "That is the perimeter of a rectangle.")));
            Add("1.2", Typed("Height with Pythagoras", 3, 2, "Calculate the height of the triangle on top.", Num(rise, "m"), new[] { $"Half of the base: `{Wide}/2 = {half}` m", $"`h^2 = {slope}^2 - {half}^2 = {slope * slope - half * half}`", $"`h = {rise}` m" }, See(1, "The height cuts the base in half."), S("used-the-whole-base", Exact.Root(Math.Abs(Wide * Wide - slope * slope)), "The height cuts the triangle in two. Use half of the base."), S("subtracted-the-sides", (slope - half).ToString(), "Subtract the squares of the sides.")));
            int all = Box + Top - Door; Add("1.3", Typed("Area of a figure in parts", 4, 3, "Calculate the area that is painted.", Num(all, "m²"), new[] { $"Rectangle: `{Wide} * {high} = {Box}` m²", $"Triangle: `1/2 * {Wide} * {rise} = {Top}` m²", $"Door: `{doorW} * {doorH} = {Door}` m²", $"`{Box} + {Top} - {Door} = {all}` m²" }, See(0, "Add the two parts of the wall. What must you take away?"), S("forgot-the-door", (Box + Top).ToString(), "The door is not painted."), S("forgot-the-half", (Box + 2 * Top - Door).ToString(), "The area of a triangle is half of base times height."), S("used-the-sloping-edge", (Box + half * slope - Door).ToString(), "Use the height of the triangle, and not the sloping edge.")));
            int tins = (all + tin - 1) / tin; Add("1.4", Typed("Round up in a story", 2, 2, $"One tin of paint covers {tin} m². How many tins must the school buy?", Num(tins, "tins"), new[] { $"`{all}/{tin} = {Exact.Num(Math.Round(all / (double)tin, 2))}`" + (all % tin == 0 ? "" : ", so a part of another tin is needed"), $"{tins} tins" }, See(0, "Can you buy a part of a tin?"), S("rounded-down", (tins - 1).ToString(), "With so many tins a part of the wall is not painted yet.")));
            int round = Wide + 2 * high + 2 * slope; Add("1.5", Typed("Perimeter of a figure in parts", 3, 2, "A green line is painted all around the outside of the wall, along the ground and the roof too. How long is it?", Num(round, "m"), new[] { $"`{Wide} + 2 * {high} + 2 * {slope}`", $"`= {round}` m" }, See(2, "Walk around the outside. The line between the rectangle and the triangle doesn't count."), S("inside-line", (round + Wide).ToString(), "The top of the rectangle lies inside the figure. Don't count it."), S("one-side", (Wide + high + slope).ToString(), "There are two walls and two sloping edges.")));
            Add("1.6", Typed("Units of area", 2, 2, "Write the area of the door in square centimetres.", Num(Door * 10000, "cm²"), new[] { "1 m² = 10 000 cm²", $"`{Door} * 10000 = {Door * 10000}` cm²" }, See(0, "How many centimetres wide and high is the door?"), S("times-100", (Door * 100).ToString(), "A square metre is 100 cm by 100 cm.")), () => { show.Set(0); Message = $"The door is {doorW * 100} cm wide and {doorH * 100} cm high."; });
        }
    }
}
