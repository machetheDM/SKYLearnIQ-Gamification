using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A circle cut into equal slices, which are laid next to each other. With more slices they look more and more like a rectangle of πr by r.</summary>
    public class CircleSlices : Grade8Activity
    {
        LabSlider slices, radius; bool laid; double t; Plane p; readonly Outline[] cut = new Outline[40]; Outline across, upright; Name wide, high; readonly HashSet<int> kept = new HashSet<int>();
        public override string Id => "g8-circle-slices";
        public override string Title => "Slices of a circle";
        public override string Topic => Grade8Topic.Area;
        public override string Aim => "See why the area of a circle is `π r^2`.";
        public override string[] Method => new[] { "Cut the circle into slices, and lay them next to each other.", "Measure the figure that they make: its length and its height. Record it.", "Do this for 8 slices or fewer, for 12 to 24 slices, and for 32 slices or more.", "Which length does the figure come close to? Answer the questions." };
        public override string Model => "With a real number of slices the long sides are never quite straight. With more slices they come closer and closer to straight lines.";
        public override string[] DataSheet => new[] { "Diameter: `d = 2r`", "Circumference `= 2 π r = π d`", "Area `= π r^2`", "`π` is about 3,14. It is an irrational number: its decimals never end and never repeat." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; p = new Plane(Scene, -8.4, 8.4, -4.4, 4.4, 0.62, 0.62) { Axes = false, Grid = false, Numbers = false, Board = null }; for (int i = 0; i < 40; i++) { cut[i] = p.Polygon(Dark, i % 2 == 0 ? Amber : Blue); cut[i].Alpha = 0.7; cut[i].Pixels = 1.2; } across = p.Line(Red, (0, 0), (1, 0)); upright = p.Line(Green, (0, 0), (0, 1)); wide = p.Name("", 0, 0, 270, Red); high = p.Name("", 0, 0, 0, Green);
            radius = Slider("radius", "Radius of the circle", 2, 4, 1, 4, "cm", Whole); radius.Visible = () => !laid; slices = Slider("slices", "Number of slices", 4, 40, 4, 8, "", Whole); slices.Visible = () => !laid; Button("lay", "Lay the slices next to each other", () => { laid = true; t = 0; Message = $"The figure is {Exact.Num(Long)} cm long. Half of the circumference is {Exact.Num(Half)} cm."; }, true).Visible = () => !laid; Button("back", "Make the circle again", Whole).Visible = () => laid;
            Read("Radius", () => $"{radius.Value} cm"); Read("Half the circumference", () => $"{Exact.Num(Half)} cm"); Read("Length of the figure", () => laid ? $"{Exact.Num(Long)} cm" : "?"); Table.Columns = new[] { new Column("Slices", "", 0), new Column("Radius", "cm", 0), new Column("Length", "cm", 2), new Column("Half the circumference", "cm", 2), new Column("Area", "cm²", 2) }; Table.Needed = 3; Message = "Cut the circle into 8 slices, and lay them next to each other."; Ask();
        }
        double Half => Math.Round(Math.PI * radius.Value, 2); double Long => Math.Round(slices.Value * radius.Value * Math.Sin(Math.PI / slices.Value), 2); double Size => slices.Value / 2 * radius.Value * radius.Value * Math.Sin(2 * Math.PI / slices.Value); void Whole() { laid = false; t = 0; }
        protected override Cell[] Measure() { if (!laid) { Message = "First lay the slices next to each other."; return null; } int k = slices.Value <= 8 ? 0 : slices.Value >= 32 ? 2 : slices.Value >= 12 && slices.Value <= 24 ? 1 : -1; if (k < 0) { Message = "Choose 24 slices or fewer, or 32 or more."; return null; } if (!kept.Add(k)) { Message = "You have a row like this. " + (!kept.Contains(0) ? "Now use 8 slices or fewer." : !kept.Contains(1) ? "Now use 12 to 24 slices." : !kept.Contains(2) ? "Now use 32 slices or more." : "All three are recorded. Answer the questions."); return null; } Message = kept.Count < 3 ? "Recorded. Make the circle again, and use another number of slices." : $"With many slices the length comes close to half the circumference, so the area comes close to `π r * r`."; return new Cell[] { slices.Value, radius.Value, Long, Half, Math.Round(Size, 2) }; }
        protected override void Tick(double dt)
        {
            if (laid) t = Math.Min(1, t + dt / 1.8); double s = PatternsParts.Smooth(t), r = radius.Value; int n = (int)slices.Value; double one = 2 * Math.PI / n, step = r * Math.Sin(one / 2), tall = r * Math.Cos(one / 2);
            for (int i = 0; i < 40; i++)
            {
                cut[i].Visible = i < n; if (i >= n) continue; double face = Math.PI / 2 - i * one, goal = i % 2 == 0 ? Math.PI / 2 : -Math.PI / 2; while (face - goal > Math.PI) face -= 2 * Math.PI; while (face - goal < -Math.PI) face += 2 * Math.PI; double a = face + (goal - face) * s, x = (i - (n - 1) / 2.0) * step * s, y = (i % 2 == 0 ? -tall / 2 : tall / 2) * s; var q = new List<(double, double)> { (x, y) }; int m = n <= 8 ? 8 : 3; for (int j = 0; j <= m; j++) { double g = a - one / 2 + one * j / m; q.Add((x + r * Math.Cos(g), y + r * Math.Sin(g))); } cut[i].Points = q.ToArray();
            }
            bool on = laid && t > 0.98; across.Visible = upright.Visible = wide.Visible = high.Visible = on; double len = n * step; across.Points = new[] { (-len / 2, -tall / 2 - 0.5), (len / 2, -tall / 2 - 0.5) }; wide.Text = $"{Exact.Num(Long)} cm"; wide.To(0, -tall / 2 - 0.5); double e = (n + 1) * step / 2 + 0.35; upright.Points = new[] { (e, -tall / 2), (e, tall / 2) }; high.Text = ""; p.Fill(64, 40, 10);
        }
        void Ask()
        {
            Action See(int k, string h) => () => { Whole(); slices.Value = k; laid = true; Message = h; }; const string Pi = "Use `π = 3,14`."; int r = From(Random, 3, 12); Questions.Add(Typed("Circumference of a circle", 2, 1, $"A circle has a radius of {r} cm. Calculate its circumference. {Pi}", new PiReply(2 * r, "cm"), new[] { $"`2 π r = 2 * 3,14 * {r}`", $"`= {Exact.Num(Math.Round(6.28 * r, 2))}` cm" }, See(40, "The long side of this figure is half of the circumference."), S("area", Exact.Num(Math.Round(3.14 * r * r, 2)), "That is the area."), S("only-the-radius", Exact.Num(Math.Round(3.14 * r, 2)), "Use the diameter, or 2 times the radius.")));
            int d = 2 * From(Random, 3, 10); Questions.Add(Typed("Area of a circle", 3, 2, $"A round table has a diameter of {d * 10} cm. Calculate the area of its top in square centimetres. {Pi}", new PiReply(25 * d * d, "cm²"), new[] { $"`r = {d * 10}/2 = {d * 5}` cm", $"`π r^2 = 3,14 * {d * 5}^2`", $"`= {Exact.Num(Math.Round(3.14 * 25 * d * d, 2))}` cm²" }, See(40, "First find the radius. Then use `π r * r`."), S("used-the-diameter", Exact.Num(Math.Round(3.14 * 100 * d * d, 2)), "Use the radius, and not the diameter."), S("circumference", Exact.Num(Math.Round(3.14 * 10 * d, 2)), "That is the circumference."), S("doubled-the-radius", Exact.Num(Math.Round(3.14 * 10 * d, 2)), "`r^2` is `r * r`, and not `2 * r`.")));
            int h = From(Random, 2, 9) * 2; Questions.Add(Typed("Area of half a circle", 3, 2, $"A window has the shape of half a circle with a radius of {h} dm. Calculate its area. {Pi}", new PiReply(h * h / 2.0, "dm²"), new[] { $"Whole circle: `3,14 * {h}^2 = {Exact.Num(Math.Round(3.14 * h * h, 2))}`", $"Half: `{Exact.Num(Math.Round(3.14 * h * h / 2, 2))}` dm²" }, See(16, "Half of the slices make half of the area."), S("whole-circle", Exact.Num(Math.Round(3.14 * h * h, 2)), "That is the whole circle."), S("half-the-radius", Exact.Num(Math.Round(3.14 * h * h / 4.0, 2)), "Halve the area, and not the radius.")));
            int q = From(Random, 2, 15); Questions.Add(Typed("Radius from the circumference", 3, 3, $"The circumference of a wheel is {Exact.Num(Math.Round(6.28 * q, 2))} cm. Calculate its radius. {Pi}", Num(q, "cm"), new[] { $"`2 * 3,14 * r = {Exact.Num(Math.Round(6.28 * q, 2))}`", $"`r = {Exact.Num(Math.Round(6.28 * q, 2))}/(6,28) = {q}` cm" }, See(40, "Write the rule for the circumference, and solve for `r`."), S("the-diameter", (2 * q).ToString(), "That is the diameter.")));
            Questions.Add(Pick("What is pi", 1, 1, "What does `π` tell you?", "However large the circle is, its circumference is about 3,14 times its diameter.", See(24, "Compare the circumference with the diameter."), "How many times the diameter fits into the circumference", ("How many slices make a circle", "You can cut a circle into any number of slices."), ("The area of every circle", "Circles of different sizes have different areas.")));
        }
    }
}
