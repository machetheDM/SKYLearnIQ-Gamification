using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A parallelogram that becomes a rectangle, and a triangle that is half a parallelogram. The height counts, and not the sloping side.</summary>
    public class CutAndSlide : Grade8Activity
    {
        (bool tri, int b, int h, int lean, int slope)[] tasks; int at; bool open, demo; (bool tri, int b, int h, int lean, int slope) sample; double t; LabSlider mine; readonly HashSet<int> kept = new HashSet<int>(); Plane p; Outline still, piece, height; Name low, side, up;
        public override string Id => "g8-cut-and-slide";
        public override string Title => "Cut it and slide it";
        public override string Topic => Grade8Topic.Area;
        public override string Aim => "See why a parallelogram has the area of a rectangle, and why a triangle has half of it.";
        public override string[] Method => new[] { "Read the lengths of the figure. Each square of the grid is 1 cm².", "Predict the area.", "Cut the figure, and see which rectangle or parallelogram it makes. Record the area.", "Do all three figures, and then answer the questions." };
        public override string Model => "No paper is lost when you cut, so the area stays the same.";
        public override string[] DataSheet => new[] { "Rectangle: area `= l * b`", "Parallelogram: area `= b * h`, with the height at 90° to the base", "Triangle: area `= 1/2 b * h`" };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; var triples = new[] { (4, 3, 5), (3, 4, 5) }; (bool, int, int, int, int) Make(bool tri) { var (h, l, s) = Of(Random, triples); return (tri, From(Random, l + 1, 8), h, l, s); } do tasks = new[] { Make(false), Make(true), Make(false) }; while (tasks[0].b * tasks[0].h == tasks[2].b * tasks[2].h || tasks[1].b * tasks[1].h % 2 != 0);
            p = new Plane(Scene, -1, 13, -1.4, 6, 0.6, 0.6, new V3(-3.6, -1, 0)) { Axes = false, Numbers = false, StepX = 1, StepY = 1 }; still = p.Polygon(Dark, Blue); still.Alpha = 0.45; piece = p.Polygon(Dark, Amber); piece.Alpha = 0.6; still.Pixels = piece.Pixels = 2; height = p.Line(Red, (0, 0), (0, 1)); height.Dashed = true; low = p.Name("", 0, 0, 270); side = p.Name("", 0, 0, 160); up = p.Name("", 0, 0, 0, Red);
            mine = Slider("mine", "My prediction of the area", 0, 48, 1, 0, "cm²"); mine.Visible = () => !open && !demo; Button("cut", "Cut it", () => { open = true; t = 0; Message = mine.Value == Size ? $"Your prediction was right: {Size} cm². Record it." : $"The area is {Size} cm². " + (mine.Value == Now.b * Now.slope && !Now.tri ? $"You used the sloping side of {Now.slope} cm. Use the height of {Now.h} cm." : mine.Value == Now.b * Now.h && Now.tri ? "The triangle is only half of the parallelogram." : Now.tri ? $"Two triangles make a parallelogram of {Now.b} · {Now.h} = {Now.b * Now.h} cm²." : $"The rectangle is {Now.b} cm long and {Now.h} cm high.") + " Record it."; }, true).Visible = () => !open && !demo; Button("back", "Back to my figure", () => { demo = false; t = open ? 1 : 0; Say(); }, true).Visible = () => demo;
            Button("next", "Next figure", () => { at++; open = false; t = 0; mine.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2 && !demo; Read("Figure", () => Now.tri ? "triangle" : "parallelogram"); Read("Area", () => open && !demo ? $"{Size} cm²" : "?"); Table.Columns = new[] { new Column("Figure"), new Column("Base", "cm", 0), new Column("Height", "cm", 0), new Column("Area", "cm²", 0) }; Table.Needed = 3; Say(); Ask();
        }
        (bool tri, int b, int h, int lean, int slope) Now => demo ? sample : tasks[at]; bool Cut => open || demo; int Size => Now.b * Now.h / (Now.tri ? 2 : 1); void Say() => Message = $"Figure {at + 1}: a {(Now.tri ? "triangle" : "parallelogram")} with a base of {Now.b} cm, a height of {Now.h} cm and a sloping side of {Now.slope} cm. How large is its area?";
        protected override Cell[] Measure() { if (demo) { Message = "First go back to your own figure."; return null; } if (!open) { Message = "Predict the area first, and then cut the figure."; return null; } if (!kept.Add(at)) { Message = "You recorded this already."; return null; } Message = at < 2 ? "Recorded. Go to the next figure." : "Three figures are recorded. Answer the questions."; return new Cell[] { Now.tri ? "triangle" : "parallelogram", Now.b, Now.h, Size }; }
        protected override void Tick(double dt)
        {
            if (Cut) t = Math.Min(1, t + dt / 1.5); double s = PatternsParts.Smooth(t), b = Now.b, h = Now.h, l = Now.lean; double o = 1; (double, double)[] Move((double x, double y)[] q, double dx, double dy = 0) => q.Select(z => (z.x + dx, z.y + dy)).ToArray();
            if (!Now.tri) { still.Points = new[] { (o + l, 0.0), (o + b, 0.0), (o + l + b, h), (o + l, h) }; piece.Points = Move(new[] { (o, 0.0), (o + l, 0.0), (o + l, h) }, b * s); piece.Visible = true; height.Points = new[] { (o + l, 0.0), (o + l, h) }; up.To(o + l, h / 2.0); }
            else
            {   // the copy turns half a circle around the middle of the right side
                (double x, double y) A = (o, 0), B = (o + b, 0), C = (o + l, h); still.Points = new[] { A, B, C }; double mx = (B.x + C.x) / 2, my = (B.y + C.y) / 2, g = Math.PI * s; (double, double) T((double x, double y) q) => (mx + (q.x - mx) * Math.Cos(g) - (q.y - my) * Math.Sin(g), my + (q.x - mx) * Math.Sin(g) + (q.y - my) * Math.Cos(g)); piece.Visible = Cut; piece.Points = new[] { T(A), T(B), T(C) }; height.Points = new[] { (o + l, 0.0), (o + l, h) }; up.To(o + l, h / 2.0);
            }
            low.Text = $"{b} cm"; low.To(o + (Now.tri ? 0 : l * s) + b / 2.0, 0); up.Text = $"{h} cm"; side.Text = $"{Now.slope} cm"; side.Visible = !Cut; side.To(o + l / 2.0, h / 2.0); p.Fill(64, 40, 14);
        }
        void Ask()
        {
            Action hint(string h, bool tri = false) => () => { demo = true; sample = tri ? (true, 7, 4, 3, 5) : (false, 7, 4, 3, 5); t = 0; Message = h; }; int b = From(Random, 6, 15), h2 = From(Random, 4, 9), s = h2 + From(Random, 1, 3); Questions.Add(Typed("Area of a parallelogram", 2, 1, $"A parallelogram has a base of {b} cm, a height of {h2} cm and sloping sides of {s} cm. Calculate its area.", Num(b * h2, "cm²"), new[] { $"Area `= b * h = {b} * {h2}`", $"`= {b * h2}` cm²" }, hint("Which rectangle do you get when you cut and slide?"), S("used-the-sloping-side", (b * s).ToString(), "Use the height, and not the sloping side."), S("perimeter", (2 * (b + s)).ToString(), "That is the perimeter."), S("half", Exact.Num(b * h2 / 2.0), "Only a triangle needs the half.")));
            int c = 2 * From(Random, 3, 9), g = From(Random, 5, 13); Questions.Add(Typed("Area of a triangle", 2, 1, $"A triangle has a base of {c} cm and a height of {g} cm. Calculate its area.", Num(c * g / 2, "cm²"), new[] { $"Area `= 1/2 b * h = 1/2 * {c} * {g}`", $"`= {c * g / 2}` cm²" }, hint("Two of these triangles make a parallelogram.", true), S("forgot-the-half", (c * g).ToString(), "That is the area of the parallelogram. The triangle is half of it.")));
            int k = From(Random, 4, 9), m = 2 * From(Random, 3, 8); Questions.Add(Typed("Height from the area", 3, 3, $"The area of a triangle is {k * m / 2} cm², and its base is {m} cm. Calculate its height.", Num(k, "cm"), new[] { $"`1/2 * {m} * h = {k * m / 2}`", $"`{m / 2}h = {k * m / 2}`", $"`h = {k}` cm" }, hint("Write the rule for the area, and put in what you know.", true), S("forgot-the-half", Exact.Num(k / 2.0), "The area is *half* of base times height.".Replace("*", ""))));
            int w = From(Random, 2, 9); Questions.Add(Typed("Units of area", 2, 2, $"How many square centimetres are {w} m²?", Num(w * 10000, "cm²"), new[] { "1 m² is 100 cm by 100 cm, and that is 10 000 cm²", $"`{w} * 10000 = {w * 10000}` cm²" }, () => Message = "How many centimetres long and wide is a square metre?", S("times-100", (w * 100).ToString(), "A square metre is 100 cm long and also 100 cm wide.")));
            int q = From(Random, 2, 4), r = From(Random, 3, 6); Questions.Add(Pick("Longer sides, larger area", 2, 3, $"The length and the breadth of a rectangle both become {q} times as long. What happens to its area?", $"`({q}l)({q}b) = {q * q}lb`", () => Message = ($"Draw a rectangle of {r} cm by 2 cm, and then the larger one."), $"It becomes {q * q} times as large", ($"It becomes {q} times as large", $"That happens to the perimeter. The area grows in two directions."), ($"It becomes {2 * q + (q == 2 ? 4 : 0)} times as large", "Try it with a rectangle of 1 cm by 1 cm.")));
        }
    }
}
