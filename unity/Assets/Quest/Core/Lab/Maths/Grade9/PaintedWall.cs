using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A painter plans a pattern on a grid: triangle ABC, its image in the x-axis, a second image across the y-axis, and a large copy. The learner reads points, writes
    /// images and rules, and compares areas. 1 unit is 1 dm.
    /// </summary>
    public class PaintedWall : MathsProblem
    {
        const string Blue = "1D4ED8", Green = "15803D", Gold = "B45309", Mark = "0F172A"; int bx, by, wide, high, tx, ty, k, paint; LabSlider steps; Plane plane; readonly Outline[] shapes = new Outline[4]; Name[] names; Question image, area;

        public override string Id => "exam-transformations-wall";
        public override string Title => "Paint a pattern on a wall";
        public override string Topic => Grade9Maths.Transformations;
        public override int SchoolGrade => 9;
        public override string Aim => "Reflect, translate and enlarge a triangle on a grid, write the rules, and compare the areas.";
        public override string[] Problem => new[]
        {
            "Nomsa paints patterns on the walls of houses in Mpumalanga. She plans a new pattern on a grid. 1 unit on the grid is 1 dm on the wall.", "She draws triangle ABC first. The scene shows it. Angle B is a right angle.",
            "Triangle 2 is the reflection of triangle ABC in the `x`-axis.", $"Triangle 3 is a translation of triangle ABC by {-tx} units to the left and {ty} unit{(ty == 1 ? "" : "s")} up.", $"On another wall she paints an enlargement of triangle ABC. The scale factor is {k}."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 52", "GEC 2025 P2, question 49", "GEC 2023 P2, question 46", "Gauteng November 2023 P2, question 4" };
        public override string Model => "The paint lines have no thickness.";
        public override string[] DataSheet => new[] { "Reflection in the `x`-axis: `(x ; y) -> (x ; -y)`", "Reflection in the `y`-axis: `(x ; y) -> (-x ; y)`", "Area of a triangle: `1/2 * \"base\" * \"height\"`" };
        (int x, int y) A => (bx, by + high); (int x, int y) B => (bx, by); (int x, int y) C => (bx + wide, by); static string P((int x, int y) p) => $"({p.x} ; {p.y})"; static string P(int x, int y) => $"({x} ; {y})"; const string Free = "Count from the origin: first along the `x`-axis, then up or down.";

        protected override void Build()
        {
            do { bx = Random.Next(1, 5); by = Random.Next(1, 4); wide = Random.Next(2, 6); high = Random.Next(2, 6); tx = -Random.Next(7, 11); ty = Random.Next(1, 4); k = Random.Next(3, 6); } while (bx + wide > 7 || by + high + ty > 7 || bx + wide + tx > -1 || bx + tx < -8 || bx == by || wide == high || wide * high % 2 != 0 || by + high == bx || wide * high == 2 * k); paint = new[] { 2, 3, 4 }[Random.Next(3)];
            Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -9, 8, -8, 8, 0.74, 0.74) { StepX = 1, StepY = 1, BoardAlpha = 0.94 }; string[] ink = { Blue, Green, Gold }, fill = { "93C5FD", "86EFAC", "FCD34D" }; for (int i = 0; i < 3; i++) { shapes[i] = plane.Polygon(ink[i], fill[i]); shapes[i].Pixels = 3; } shapes[3] = plane.Line(Mark, (bx + 0.5, by), (bx + 0.5, by + 0.5), (bx, by + 0.5));
            names = new[] { plane.Name("A", A.x, A.y, 90, Blue), plane.Name("B", B.x, B.y, 225, Blue), plane.Name("C", C.x, C.y, 0, Blue), plane.Name("triangle 2", bx + wide * 0.6, -by - high * 0.6, -45, Green), plane.Name("triangle 3", bx + tx + wide * 0.6, by + ty + high * 0.6, 45, Gold) }; steps = Slider("steps", "Triangles to show", 1, 3, 1, 1, "", () => Message = Free); steps.Visible = () => image.Closed;
            Ask(); ReadAfter(image, "Triangles", () => $"{Num(steps.Value)}"); ReadAfter(area, "Area of ABC", () => $"{Num(wide * high / 2)} dm²"); Formula = () => steps.Value < 2 ? "`(x ; y)`" : steps.Value < 3 ? "`(x ; y) -> (x ; -y)`" : area.Closed ? $"`(x ; y) -> (x - {-tx} ; y + {ty})`" : "`(x ; y) -> (? ; ?)`"; Message = Free;
        }
        protected override void Pose(double dt)
        {
            plane.Fill(64, 60, 12); plane.StepX = plane.StepY = Scene.ScreenHigh < 400 ? 2 : 1; var t = new (double x, double y)[] { A, B, C }; shapes[0].To(t); shapes[1].To(t.Select(p => (p.x, -p.y)).ToArray()); shapes[2].To(t.Select(p => (p.x + tx, p.y + ty)).ToArray()); shapes[1].Visible = names[3].Visible = image.Closed && steps.Value >= 2; shapes[2].Visible = names[4].Visible = image.Closed && steps.Value >= 3;
        }
        Action See(string say, int show = 1) => () => { steps.Value = show; Message = say; };

        void Ask()
        {
            int size = wide * high / 2; Questions.Add(new Question
            {
                Number = "1.1", Concept = "Read a point", Marks = 1, Level = 1, Ask = "Write down the coordinates of C.", Reply = Reply.Point(P(C)), Slips = { new Slip { Code = "coordinates-swapped", Typed = () => P(C.y, C.x), Help = "First along the `x`-axis, then up." } }, Working = () => new[] { $"C is {C.x} to the right and {C.y} up: `{P(C)}`" }, Show = See(Free)
            });
            Questions.Add(image = new Question
            {
                Number = "1.2", Concept = "Reflection in the x-axis", Marks = 2, Level = 2, Ask = "Write down the coordinates of the image of A in triangle 2.", Reply = Reply.Point(P(A.x, -A.y)), Slips = { new Slip { Code = "other-axis", Typed = () => P(-A.x, A.y), Help = "You used the `y`-axis as the mirror." }, new Slip { Code = "both-signs-changed", Typed = () => P(-A.x, -A.y), Help = "Only the height changes its sign." } }, Working = () => new[] { "`(x ; y) -> (x ; -y)`", $"`{P(A)} -> {P(A.x, -A.y)}`" }, Show = See("The `x`-axis is the mirror. How far is A above it?"), Prove = See("Triangle 2 is as far below the `x`-axis as triangle ABC is above it.", 2)
            });
            string rule = $"`(x ; y) -> (x - {-tx} ; y + {ty})`"; Questions.Add(new Question
            {
                Number = "1.3", Concept = "Write a rule for a translation", Marks = 1, Level = 2, Ask = "Which rule moves triangle ABC to triangle 3?", Options = new[] { rule, $"`(x ; y) -> (x + {-tx} ; y - {ty})`", $"`(x ; y) -> (x + {ty} ; y - {-tx})`", $"`(x ; y) -> (-{-tx}x ; {(ty == 1 ? "" : ty.ToString())}y)`" }, Why = "To the left makes `x` smaller, and up makes `y` larger.", Slips = { new Slip { Option = 1, Code = "translation-backwards", Help = "That moves to the right and down." }, new Slip { Option = 2, Code = "coordinates-swapped", Help = "Left and right change `x`. Up and down change `y`." }, new Slip { Option = 3, Code = "translation-multiplies", Help = "A translation adds or subtracts. It does not multiply." } }, Show = See("To the left: does `x` become larger or smaller?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Translate a point", Marks = 2, Level = 2, Ask = "Calculate the coordinates of the image of B in triangle 3.", Reply = Reply.Point(P(B.x + tx, B.y + ty)), Slips = { new Slip { Code = "translation-backwards", Typed = () => P(B.x - tx, B.y - ty), Help = "You moved to the right and down." }, new Slip { Code = "coordinates-swapped", Typed = () => P(B.x + ty, B.y + tx), Help = "Left and right change `x`. Up and down change `y`." } }, Working = () => new[] { $"`({B.x} - {-tx} ; {B.y} + {ty}) = {P(B.x + tx, B.y + ty)}`" }, Show = See("Start at B. Move to the left first, and then up."), Prove = See("Triangle 3 has the same size and the same shape as triangle ABC.", 3)
            });
            Questions.Add(area = new Question
            {
                Number = "1.5", Concept = "Area on a grid", Marks = 2, Level = 2, Unit = "dm²", Ask = "Calculate the area of triangle ABC.", Reply = Reply.Exact($"{size}"), Slips = { new Slip { Code = "half-left-out", Typed = () => $"{2 * size}", Help = "That is the whole rectangle around the triangle." } }, Working = () => new[] { $"BC `= {wide}` and AB `= {high}`", $"`1/2 * {wide} * {high} = {size}` dm²" }, Show = See("Angle B is a right angle. Count the units along BC and along AB.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Area of an enlargement", Marks = 2, Level = 3, Unit = "dm²", Ask = "Calculate the area of the enlarged triangle on the other wall.", Reply = Reply.Exact($"{size * k * k}"), Follow = () => { double v = area.TypedValue; return !area.Missed || double.IsNaN(v) || v <= 0 || v == size ? null : Reply.Exact(Num(v * k * k)); }, Slips = { new Slip { Code = "factor-not-squared", Typed = () => $"{size * k}", Help = $"The base AND the height become {k} times as long." }, new Slip { Code = "factor-added", Typed = () => $"{size + k}", Help = "An enlargement multiplies." } }, Working = () => new[] { $"`k^2 = {k}^2 = {k * k}`", $"`{size} * {k * k} = {size * k * k}` dm²" }, Show = See($"Every side becomes {k} times as long. What happens to base times height?")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Congruent or similar", Marks = 2, Level = 3, Ask = "Complete the sentences.", Gaps = new Gaps
                {
                    Heads = new[] { "Triangles", "They are" }, Rows = new[] { "Triangle ABC and triangle 2 | [0]", "Triangle ABC and the enlarged triangle | [1]" },
                    All = new[] { new Gap("congruent", "similar, but not congruent", "neither congruent nor similar") { Help = "Does a reflection change the lengths of the sides?" }, new Gap("similar, but not congruent", "congruent", "neither congruent nor similar") { Help = "The angles stay the same. What happens to the lengths of the sides?" } }
                }, Why = "A reflection keeps the lengths of the sides and the angles. An enlargement keeps the angles, but it changes the lengths.", Show = See("Congruent means: the same shape AND the same size.", 2)
            });
        }
    }
}
