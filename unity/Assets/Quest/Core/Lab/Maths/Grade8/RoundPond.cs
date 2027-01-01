using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A square lawn with a round pond that touches all four sides: circle, shaded area, fence and cost.</summary>
    public class RoundPond : Grade8Problem
    {
        int r, price; LabSlider size; LabChoice show; Shape lawn, water, edge, line; readonly Sign[] names = new Sign[2];
        public override string Id => "exam-g8-round-pond"; public override string Title => "A pond in a square lawn"; public override string Topic => Grade8Topic.Area;
        public override string Aim => "Calculate the area of a circle, and the area that is left around it.";
        public override string Model => "The edge of the pond has no width.";
        public override string[] DataSheet => new[] { "Circumference `= 2 π r`", "Area of a circle `= π r^2`", "Use `π = 3,14`." };
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2020, question 12", "Gauteng, Grade 8 November 2017, question 5.1", "Free State, Grade 8 November 2025 P2, question 5.1", "Western Cape, Grade 8 November 2014 P2, question 2.2" };
        public override string[] Problem => new[] { $"A school has a square lawn with sides of {2 * r} m. In the middle is a round pond that touches all four sides of the square.", "Around the pond only grass grows. Use `π = 3,14`, and round off to two decimals where you need to." };
        protected override void Build()
        {
            r = From(Random, 3, 12); price = 5 * From(Random, 7, 16); Scene.Room = "AlgebraExamGarden"; lawn = Scene.Shape("4D9A3A"); water = Scene.Shape("38BDF8"); edge = Scene.Shape("E2E8F0"); line = Scene.Shape(Red, 1, true); for (int i = 0; i < 2; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 16; } names[1].Colour = Red;
            show = Choice("show", "Show", new[] { "the lawn", "the radius" }); size = Slider("size", "Size of the whole figure", 50, 100, 5, 90, "%"); Message = "The pond touches all four sides of the lawn."; Ask();
        }
        protected override void Pose(double dt)
        {
            double a = 3.1 * size.Value / 100; lawn.Boxes(new[] { (new V3(-a, 0, -a), new V3(a, 0.05, a)) }); G8Mesh disc(double q, double h) => new G8Mesh().Round(new V3(0, 0.05, 0), 64, (q, 0), (q, h), (0, h)); disc(a, 0.03).Into(edge); disc(a * 0.975, 0.045).Into(water); bool on = show.Index == 1; line.Strips(on ? new[] { (new V3(0, 0.12, 0), new V3(a, 0.12, 0)) } : new (V3, V3)[0], 3 * Scene.Pixel, V3.Up); double u = Scene.Pixel; names[0].Text = $"{2 * r} m"; names[0].At = new V3(0, 0, -a - 18 * u); names[1].Visible = on; names[1].Text = "`r`"; names[1].At = new V3(a / 2, 0.12, 14 * u); PatternsParts.Frame(Scene, V3.Zero, 7.2, 6.9, 0, 74); Scene.LowPitch = 15; Scene.HighPitch = 90;
        }
        Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            string N(double v) => Exact.Num(Math.Round(v, 2)); double circle = 3.14 * r * r; Add("1.1", Typed("Radius of the circle", 1, 1, "What is the radius of the pond?", Num(r, "m"), new[] { $"The diameter is as long as a side: `{2 * r}/2 = {r}` m" }, See(1, "How wide is the pond from side to side?"), S("the-diameter", (2 * r).ToString(), "That is the diameter.")));
            Add("1.2", Typed("Area of a circle", 2, 2, "Calculate the area of the pond.", new PiReply(r * r, "m²"), new[] { $"`π r^2 = 3,14 * {r}^2`", $"`= {N(circle)}` m²" }, See(1, "Use the radius."), S("used-the-diameter", N(4 * circle), "Use the radius, and not the diameter."), S("circumference", N(6.28 * r), "That is the circumference.")));
            Add("1.3", Typed("The area that is left", 3, 2, "Calculate the area of the lawn where grass grows.", new PiReply(-r * r, "m²", 4 * r * r), new[] { $"Square: `{2 * r}^2 = {4 * r * r}` m²", $"`{4 * r * r} - {N(circle)}`", $"`= {N(4 * r * r - circle)}` m²" }, See(0, "The green part is the square without the circle."), S("the-square", (4 * r * r).ToString(), "Take the pond away."), S("perimeter-minus", N(Math.Abs(8 * r - circle)), "Use the area of the square, and not its perimeter.")));
            Add("1.4", Typed("Cost of a fence", 3, 3, $"A fence is built around the pond. One metre costs R{price}. Calculate the cost.", new PiReply(2 * r * price, "rand"), new[] { $"Circumference: `2 * 3,14 * {r} = {N(6.28 * r)}` m", $"`{N(6.28 * r)} * {price}`", $"= R{Quest.Text.Num(Math.Round(6.28 * r * price, 2), 2)}" }, See(0, "Does a fence need the area or the circumference?"), S("used-the-area", N(circle * price), "A fence goes around the pond, so use the circumference."), S("half-the-length", N(3.14 * r * price), "The circumference is `2 π r`.")));
            Add("1.5", new Question { Concept = "The same part of every square", Marks = 4, Level = 4, Ask = "Show that a circle that touches all four sides covers the same part of every square, whatever the radius `r` is.", Steps = new Steps { Lines = new[] { "The side of the square is `2r`, so its area is `(2r)^2 = 4r^2`.", "The area of the circle is `π r^2`.", "`(π r^2)/(4r^2) = π/4`", "There is no `r` in the answer, so the part is always the same: about 78,5%." }, Rank = new[] { 1, 1, 2, 3 }, Extra = new[] { "The area of the square is `2r^2`." } }, Why = "The `r^2` cancels.", Show = See(1, "Write both areas with `r`.") }, () => { size.Set(size.Value > 60 ? 50 : 100); Message = "A smaller or larger figure: the circle covers the same part."; });
        }
    }
}
