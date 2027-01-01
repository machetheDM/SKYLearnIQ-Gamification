using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The plan of a playground: a rectangle with a right-angled triangle of lawn at one end and a half circle of sand at the other. The learner walks around it, and
    /// calculates lengths, areas and a volume. 1 unit is 1 m.
    /// </summary>
    public class Playground : MathsProblem
    {
        const string Fence = "B91C1C", Mark = "0F172A"; const double P = 3.14; int w, k, c, l, deep, cover; LabSlider walk; Plane plane; Outline yard, lawn, sand, path, corner; Spot walker, start; readonly Name[] names = new Name[5]; Question slope, sandArea, around;

        public override string Id => "exam-measurement-playground";
        public override string Title => "A new playground";
        public override string Topic => Grade9Maths.Measurement;
        public override int SchoolGrade => 9;
        public override string Aim => "Calculate lengths, areas and a volume of a shape that is made of a rectangle, a triangle and a half circle.";
        public override string[] Problem => new[]
        {
            "A primary school in Mahikeng gets a new playground. The scene shows its plan, seen from above.", $"The middle part is a rectangle, {l} m long and {w} m wide.", $"On the left is a lawn. It is a right-angled triangle, and its side at the bottom is {k} m long.",
            $"On the right is a sand pit. It is a half circle, and its diameter is the side of the rectangle.", "Use `pi = 3,14`."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 47", "GEC 2025 P2, question 51", "Gauteng November 2023 P2, question 5.2" };
        public override string Model => "The ground is flat, and the fence has no thickness.";
        public override string[] DataSheet => new[] { "Pythagoras: `a^2 + b^2 = c^2`", "Circle: `C = pi * d` and `A = pi * r^2`", "Triangle: `A = 1/2 * \"base\" * \"height\"`", "Volume: `\"area of the base\" * \"height\"`" };
        static string N(double v) => Num(Math.Round(v, 4)); double Half => P * w / 2; double Round => 2 * l + k + c + Half; string Free => "Walk once around the whole playground. Which lines do you follow?";

        protected override void Build()
        {
            var (kk, ww, cc) = new[] { (6, 8, 10), (5, 12, 13), (9, 12, 15) }[Random.Next(3)]; (k, w, c) = (kk, ww, cc); do l = Random.Next(w + 2, w + 11); while (l == c || l == w + k); deep = new[] { 2, 3, 4, 5 }[Random.Next(4)]; do cover = Random.Next(4, 9); while (k * w / 2 % cover == 0); Scene.Room = "AlgebraExamGarden"; double unit = 15.5 / (k + l + w / 2.0); plane = new Plane(Scene, -k - 1, l + w / 2.0 + 1, -1.4, w + 1, unit, unit, new V3((k - l - w / 2.0) / 2 * unit, 0.08, -w * unit / 2), true) { Axes = false, Grid = false, Numbers = false };
            yard = plane.Polygon(Mark, "D6D3D1", (0, 0), (l, 0), (l, w), (0, w)); lawn = plane.Polygon(Mark, "4ADE80", (0, 0), (0, w), (-k, 0)); sand = plane.Polygon(Mark, "FDE68A", Arc(0, 1)); corner = plane.Line(Mark, (-0.08 * w, 0), (-0.08 * w, 0.08 * w), (0, 0.08 * w)); path = plane.Line(Fence); path.Pixels = 6; yard.Pixels = lawn.Pixels = sand.Pixels = 3; start = plane.Spot(Mark, -k, 0); walker = plane.Spot(Fence, -k, 0); walker.Pixels = 7;
            names[0] = plane.Name($"{l} m", l / 2.0, 0, -90); names[1] = plane.Name($"{w} m", l, w / 2.0, 180); names[2] = plane.Name($"{k} m", -k / 2.0, 0, -90); names[3] = plane.Name("?", -k / 2.0, w / 2.0, 135, Fence); names[4] = plane.Name("sand", l + w * 0.22, w / 2.0, 0, "A16207"); walk = Slider("walk", "Walk around", 0, 100, 5, 0, "%", () => Message = Free);
            Ask(); ReadAfter(around, "You walked", () => $"{Num(Round * walk.Value / 100, 1)} m"); ReadAfter(slope, "Sloping side", () => $"{c} m"); Formula = () => "`a^2 + b^2 = c^2`"; Message = Free;
        }
        (double x, double y)[] Arc(double from, double to) => Enumerable.Range(0, 25).Select(i => { double a = -Math.PI / 2 + Math.PI * (from + (to - from) * i / 24); return (l + w / 2.0 * Math.Cos(a), w / 2.0 + w / 2.0 * Math.Sin(a)); }).ToArray();
        /// <summary>The way around, from the left corner of the lawn: along the bottom, around the sand, back along the top and down the sloping side.</summary>
        (double x, double y)[] Way => new (double, double)[] { (-k, 0), (l, 0) }.Concat(Arc(0, 1).Skip(1)).Concat(new (double, double)[] { (0, w), (-k, 0) }).ToArray();
        protected override void Pose(double dt)
        {
            plane.Fill(64, 60, 12); var all = Way; double Far((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y)); double total = all.Zip(all.Skip(1), Far).Sum(), left = total * walk.Value / 100; var done = new List<(double x, double y)> { all[0] };
            for (int i = 1; i < all.Length && left > 1e-9; i++) { double d = Far(all[i - 1], all[i]), t = Math.Min(1, left / d); done.Add((all[i - 1].x + (all[i].x - all[i - 1].x) * t, all[i - 1].y + (all[i].y - all[i - 1].y) * t)); left -= d; } path.To(done.ToArray()); path.Visible = done.Count > 1; walker.To(done[done.Count - 1].x, done[done.Count - 1].y); names[3].Text = slope.Closed ? $"{c} m" : "?";
        }
        Action See(string say, double at = 0) => () => { walk.Value = at; Message = say; };

        void Ask()
        {
            double lawnA = k * w / 2.0, sandA = P * w * w / 8; Questions.Add(slope = new Question
            {
                Number = "1.1", Concept = "Find the hypotenuse", Marks = 2, Level = 2, Unit = "m", Ask = "Calculate the length of the sloping side of the lawn.", Reply = Reply.Exact($"{c}"), Slips = { new Slip { Code = "sides-added", Typed = () => $"{k + w}", Help = "Add the SQUARES of the sides, and not the sides." }, new Slip { Code = "root-left-out", Typed = () => $"{c * c}", Help = "That is the square of the length. Take the root." } }, Working = () => new[] { $"`c^2 = {k}^2 + {w}^2 = {c * c}`", $"`c = {c}` m" }, Show = See("The lawn has a right angle. Which two sides meet there?"), Prove = See("The sloping side is the hypotenuse.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Area of a composite shape", Marks = 3, Level = 2, Unit = "m²", Ask = "Calculate the area of the rectangle and the lawn together.", Reply = Reply.Exact(N(l * w + lawnA)), Slips = { new Slip { Code = "half-left-out", Typed = () => $"{l * w + k * w}", Help = "The lawn is a triangle: HALF of base times height." }, new Slip { Code = "sloping-side-for-height", Typed = () => N(l * w + k * c / 2.0), Help = "The height of the triangle stands at a right angle to its base. That is not the sloping side." }, new Slip { Code = "one-part-only", Typed = () => $"{l * w}", Help = "That is only the rectangle." } }, Working = () => new[] { $"Rectangle: `{l} * {w} = {l * w}`", $"Lawn: `1/2 * {k} * {w} = {N(lawnA)}`", $"`{l * w} + {N(lawnA)} = {N(l * w + lawnA)}` m²" }, Show = See("Cut the shape into a rectangle and a triangle.")
            });
            Questions.Add(sandArea = new Question
            {
                Number = "1.3", Concept = "Area of a half circle", Marks = 2, Level = 2, Unit = "m²", Ask = "Calculate the area of the sand pit.", Reply = Reply.Exact(N(sandA)), Slips = { new Slip { Code = "whole-circle", Typed = () => N(2 * sandA), Help = "That is a whole circle. The sand pit is half of it." }, new Slip { Code = "diameter-as-radius", Typed = () => N(4 * sandA), Help = $"{w} m is the diameter. How long is the radius?" }, new Slip { Code = "circumference-for-area", Typed = () => N(Half), Help = "That is the length of the curved side." } }, Working = () => new[] { $"`r = {w}/2 = {N(w / 2.0)}`", $"`1/2 * 3,14 * {N(w / 2.0)}^2 = {N(sandA)}` m²" }, Show = See("The diameter of the half circle is the side of the rectangle.")
            });
            Questions.Add(around = new Question
            {
                Number = "1.4", Concept = "Perimeter of a composite shape", Marks = 4, Level = 3, Unit = "m", Ask = "A fence goes all the way around the outside of the playground. Calculate the length of the fence.", Reply = Reply.Exact(N(Round)), Follow = () => { double v = slope.TypedValue; return !slope.Missed || double.IsNaN(v) || v <= 0 || v == c ? null : Reply.Exact(N(Round - c + v)); },
                Slips = { new Slip { Code = "inside-lines-counted", Typed = () => N(Round + 2 * w), Help = "The two sides of the rectangle where the lawn and the sand begin are INSIDE the playground." }, new Slip { Code = "whole-circle", Typed = () => N(Round + Half), Help = "The curved part is only half of a circumference." }, new Slip { Code = "sloping-side-left-out", Typed = () => N(Round - c), Help = "You forgot the sloping side of the lawn." } }, Working = () => new[] { $"Curved part: `1/2 * 3,14 * {w} = {N(Half)}`", $"`{l} + {l} + {k} + {c} + {N(Half)}`", $"`= {N(Round)}` m" }, Show = See("Walk around, and write down every line that you follow.", 40), Prove = See("This is the whole way around. It never goes through the playground.", 100)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Volume from an area", Marks = 2, Level = 2, Unit = "m³", Ask = $"The sand in the pit must be 0,{deep} m deep. How many cubic metres of sand does the school need?", Reply = Reply.Exact(N(sandA * deep / 10)), Follow = () => { double v = sandArea.TypedValue; return !sandArea.Missed || double.IsNaN(v) || v <= 0 || Math.Abs(v - sandA) < 1e-9 ? null : Reply.Exact(N(v * deep / 10)); }, Slips = { new Slip { Code = "comma-moved", Typed = () => N(sandA * deep), Help = $"The depth is 0,{deep} m, and not {deep} m." } }, Working = () => new[] { "Volume = area of the base times the height", $"`{N(sandA)} * 0,{deep} = {N(sandA * deep / 10)}` m³" }, Show = See("The sand is a prism that is not high. Its base is the half circle.")
            });
            int bags = (int)Math.Ceiling(lawnA / cover); Questions.Add(new Question
            {
                Number = "1.6", Concept = "Round up in a story", Marks = 2, Level = 2, Ask = $"One bag of grass seed is enough for {cover} m². How many bags must the school buy for the lawn?", Reply = Reply.Exact($"{bags}"), Slips = { new Slip { Code = "rounded-down", Typed = () => $"{bags - 1}", Help = "Then a part of the lawn gets no seed." }, new Slip { Code = "not-a-whole-number", Typed = () => new Fraction((int)(2 * lawnA), 2 * cover).ToString(), Help = "The shop sells whole bags only." }, new Slip { Code = "half-left-out", Typed = () => $"{(int)Math.Ceiling(2 * lawnA / cover)}", Help = "The lawn is a triangle: half of base times height." } }, Working = () => new[] { $"`{N(lawnA)}/{cover} {(Math.Abs(Math.Round(lawnA / cover, 2) * cover - lawnA) < 1e-9 ? "=" : "~=")} {Num(Math.Round(lawnA / cover, 2))}`", $"They must buy {bags} bags." }, Show = See("How many times does one bag fit into the area of the lawn?")
            });
        }
    }
}
