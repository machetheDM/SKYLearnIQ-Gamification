using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>A round tank and a long trough on a farm. The learner calculates volumes, litres and the area to paint. 1 unit is 1 m.</summary>
    public class FarmTank : MathsProblem
    {
        const double P = 3.14; int r, h, l; double b, d; LabSlider water; Shape tank, inside, trough, drink; readonly Sign[] tags = new Sign[5]; Question small, large, paint; string drawn = "";

        public override string Id => "exam-objects-tank";
        public override string Title => "Water for the cattle";
        public override string Topic => Grade9Maths.Objects;
        public override int SchoolGrade => 9;
        public override string Aim => "Calculate the volume, the capacity and the surface area of a cylinder and a rectangular prism.";
        public override string[] Problem => new[]
        {
            "A farmer near Vryburg has a closed water tank and an open trough for the cattle.", $"The tank is a cylinder. Its radius is {r} m, and its height is {h} m.", $"The trough is a rectangular prism. Inside it is {l} m long, {N(b)} m wide and {N(d)} m deep.", "Use `pi = 3,14`."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 51", "GEC 2025 P2, question 52", "GEC 2024 P2, question 52", "Gauteng November 2023 P2, question 6" };
        public override string Model => "The walls have no thickness.";
        public override string[] DataSheet => new[] { "Prism and cylinder: `V = \"area of the base\" * \"height\"`", "Cylinder: `V = pi * r^2 * h`, and the curved side has an area of `2pi * r * h`", "`1 \" m\"^3 = 1000 \" litres\"`" };
        static string N(double v) => Num(Math.Round(v, 4)); double Tank => P * r * r * h; double Box => Math.Round(l * b * d, 6); const string Free = "Change the water in the tank. What do you need to calculate its volume?";

        protected override void Build()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); do { r = R(3, 4); h = R(2, 5); l = R(3, 5); b = new[] { 0.5, 0.6, 0.8 }[R(0, 2)]; d = new[] { 0.4, 0.5 }[R(0, 1)]; } while (r == h || b == d || Math.Abs(Tank / Box - Math.Round(Tank / Box)) < 0.05 || Math.Abs(2 * P * r * h + P * r * r - Tank) < 0.01);
            Scene.Room = "CalculusFarm"; tank = Scene.Shape("94A3B8", 0.35); inside = Scene.Shape("38BDF8"); trough = Scene.Shape("78716C"); drink = Scene.Shape("38BDF8"); string[] say = { $"{r} m", $"{h} m", $"{l} m", $"{N(b)} m", $"{N(d)} m" }; for (int i = 0; i < 5; i++) { tags[i] = Scene.Label(say[i], 0, 0, 0, 0.3, i < 2 ? "1D4ED8" : "44403C"); tags[i].Pixels = 15; }
            water = Slider("water", "Water in the tank", 0, 100, 10, 60, "%", () => Message = Free); Ask(); ReadAfter(large, "Tank", () => $"{N(Tank)} m³"); ReadAfter(small, "Trough", () => $"{N(Box)} m³"); Formula = () => "`V = \"base\" * \"height\"`"; Message = Free;
        }
        protected override void Pose(double dt)
        {
            double x = -r - 0.9, t0 = 0.7; ProbabilityStage.Fit(Scene, ProbabilityStage.Box(x - r - 0.6, t0 + l + 0.9, -0.2, h + 0.7, -r, r), 14, 20); string key = $"{water.Value}"; if (key == drawn) return; drawn = key; double wall = 0.08, f = water.Value / 100;
            tank.Spin(new[] { (0.0, 0.0), (r, 0.0), (r, (double)h), (0.0, (double)h) }, 48); tank.At = new V3(x, 0, 0); inside.Visible = f > 0; if (f > 0) inside.Spin(new[] { (0.0, 0.02), (r - 0.05, 0.02), (r - 0.05, h * f * 0.99), (0.0, h * f * 0.99) }, 48); inside.At = tank.At; double z = -0.4; V3 A(double u, double v, double w) => new V3(t0 + u, v, z + w);
            trough.Boxes(new[] { (A(-wall, 0, -wall), A(l + wall, 0.05, b + wall)), (A(-wall, 0, -wall), A(l + wall, d, 0)), (A(-wall, 0, b), A(l + wall, d, b + wall)), (A(-wall, 0, 0), A(0, d, b)), (A(l, 0, 0), A(l + wall, d, b)) }); drink.Boxes(new[] { (A(0, 0.05, 0), A(l, d * 0.8, b)) });
            tags[0].At = new V3(x + r / 2.0, h + 0.3, 0); tags[1].At = new V3(x - r - 0.25, h / 2.0, 0); tags[2].At = A(l / 2.0, -0.05, -0.75); tags[3].At = A(l + 0.55, d + 0.25, b); tags[4].At = A(l + 0.6, 0.1, -0.4);
        }
        Action See(string say, double at = 60) => () => { water.Value = at; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Faces, edges and vertices", Marks = 1, Level = 1, Ask = "A closed box has the same shape as the trough. How many faces, edges and vertices does it have?", Options = new[] { "6 faces, 12 edges, 8 vertices", "6 faces, 8 edges, 12 vertices", "5 faces, 12 edges, 8 vertices", "4 faces, 8 edges, 8 vertices" }, Why = "A vertex is a corner. An edge is the line where two faces meet.", Slips = { new Slip { Option = 1, Code = "edges-and-vertices-swapped", Help = "Count the corners: four at the top, and four at the bottom." }, new Slip { Option = 2, Code = "open-for-closed", Help = "A closed box has a lid too." } }, Show = See("Count at the trough. Don't forget the lid.")
            });
            Questions.Add(small = new Question
            {
                Number = "1.2", Concept = "Volume of a rectangular prism", Marks = 2, Level = 2, Unit = "m³", Ask = "Calculate the volume of the trough.", Reply = Reply.Exact(N(Box)), Slips = { new Slip { Code = "sides-added", Typed = () => N(l + b + d), Help = "Multiply the three lengths." } }, Working = () => new[] { $"`V = {l} * {N(b)} * {N(d)} = {N(Box)}` m³" }, Show = See("Area of the base first: length times width.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Cubic metres to litres", Marks = 1, Level = 2, Unit = "litres", Ask = "How many litres of water does the trough hold?", Reply = Reply.Exact(N(Box * 1000)), Follow = () => { double v = small.TypedValue; return !small.Missed || double.IsNaN(v) || v <= 0 || Math.Abs(v - Box) < 1e-9 ? null : Reply.Exact(N(v * 1000)); }, Slips = { new Slip { Code = "factor-100", Typed = () => N(Box * 100), Help = "1 m³ is 1 000 litres, and not 100." } }, Working = () => new[] { $"`{N(Box)} * 1000 = {N(Box * 1000)}` litres" }
            });
            Questions.Add(large = new Question
            {
                Number = "1.4", Concept = "Volume of a cylinder", Marks = 3, Level = 2, Unit = "m³", Ask = "Calculate the volume of the tank.", Reply = Reply.Exact(N(Tank)), Slips = { new Slip { Code = "radius-not-squared", Typed = () => N(P * r * h), Help = $"The area of the base is `pi * r^2`, with `{r}^2 = {r * r}`." }, new Slip { Code = "circumference-for-area", Typed = () => N(2 * P * r * h), Help = "That is the area of the curved side. The base is a circle with the area `pi * r^2`." }, new Slip { Code = "diameter-as-radius", Typed = () => N(4 * Tank), Help = $"{r} m is the radius already." } }, Working = () => new[] { "`V = pi * r^2 * h`", $"`= 3,14 * {r}^2 * {h}`", $"`= {N(Tank)}` m³" }, Show = See("The base is a circle. Fill the tank layer by layer.", 30), Prove = See("The tank is full now.", 100)
            });
            int times = (int)Math.Floor(Tank / Box); Questions.Add(new Question
            {
                Number = "1.5", Concept = "How often does it fit?", Marks = 2, Level = 3, Ask = "The tank is full. How many times can the farmer FILL the empty trough from it?", Reply = Reply.Exact($"{times}"), Follow = () => { double v = large.Missed ? large.TypedValue : Tank, w = small.Missed ? small.TypedValue : Box; int n = v > 0 && w > 0 && v / w < 1e6 ? (int)Math.Floor(v / w + 1e-9) : 0; return !large.Missed && !small.Missed || n < 1 || n == times ? null : Reply.Exact($"{n}"); }, Slips = { new Slip { Code = "rounded-up", Typed = () => $"{times + 1}", Help = "The last time there is not enough water to FILL it." } }, Working = () => new[] { $"`{N(Tank)}/{N(Box)} ~= {N(Math.Round(Tank / Box, 2))}`", $"The farmer can fill it {times} times." }, Show = See("How many times does the small volume fit into the large one?", 100)
            });
            double area = 2 * P * r * h + P * r * r; Questions.Add(paint = new Question
            {
                Number = "1.6", Concept = "Surface area of a cylinder without its base", Marks = 3, Level = 3, Unit = "m²", Ask = "The tank stands on the ground. The farmer paints the curved side and the top. Calculate the area to paint.", Reply = Reply.Exact(N(area)), Slips = { new Slip { Code = "both-circles", Typed = () => N(area + P * r * r), Help = "The bottom stands on the ground. Nobody paints it." }, new Slip { Code = "curved-side-only", Typed = () => N(2 * P * r * h), Help = "Add the circle at the top." }, new Slip { Code = "volume-for-area", Typed = () => N(Tank), Help = "That is the volume. Paint covers an area." } }, Working = () => new[] { $"Curved side: `2 * 3,14 * {r} * {h} = {N(2 * P * r * h)}`", $"Top: `3,14 * {r}^2 = {N(P * r * r)}`", $"`{N(2 * P * r * h)} + {N(P * r * r)} = {N(area)}` m²" }, Show = See("Roll the curved side out: it is a rectangle, as long as the rim.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Double one length", Marks = 1, Level = 3, Ask = "Another tank has the same height, but its radius is twice as long. How much water does it hold?", Options = new[] { "4 times as much", "2 times as much", "8 times as much", "The same" }, Why = "The radius is squared, and `2^2 = 4`. The height stays the same.", Slips = { new Slip { Option = 1, Code = "factor-not-squared", Help = "Look at the formula. What happens to `r^2`?" }, new Slip { Option = 2, Code = "factor-cubed", Help = "The height is not doubled." } }
            });
        }
    }
}
