using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A glass box that is filled with cubes of 1 cm³, layer by layer. Then one length is doubled, and at last all three.</summary>
    public class FillTheBox : Grade8Activity
    {
        (int l, int b, int h)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider l, b, h, layers; G8Shape one, two; Shape glass; readonly Sign[] names = new Sign[3];
        public override string Id => "g8-fill-the-box";
        public override string Title => "Layer by layer";
        public override string Topic => Grade8Topic.Solids;
        public override string Aim => "See why the volume of a box is length times breadth times height, and what doubling does.";
        public override string[] Method => new[] { "Make the box of the task. Each cube is 1 cm³.", "How many cubes lie in one layer? How many layers fit?", "Fill the box layer by layer, and record it.", "Do the three tasks. Compare the volumes, and then answer the questions." };
        public override string Model => "The cubes fit exactly, with no space between them.";
        public override string[] DataSheet => new[] { "Volume of a prism `= \"area of the base\" * \"height\"`", "1 cm³ holds 1 mℓ", "1 000 cm³ holds 1 ℓ", "1 m³ holds 1 000 ℓ = 1 kℓ" };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; int x = From(Random, 2, 3), y = From(Random, 2, 3), z = From(Random, 1, 2); while (x == y && y == z) z = 1; tasks = new[] { (x, y, z), (x, y, 2 * z), (2 * x, 2 * y, 2 * z) }; one = new G8Shape(Scene, Amber); two = new G8Shape(Scene, "FCD34D"); glass = Scene.Shape(Dark, 1, true); for (int i = 0; i < 3; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 14; }
            l = Slider("l", "Length", 1, 6, 1, 4, "cm"); b = Slider("b", "Breadth", 1, 6, 1, 1, "cm"); h = Slider("h", "Height", 1, 6, 1, 3, "cm"); layers = Slider("layers", "Layers of cubes", 0, 6, 1, 0); h.Changed = layers.Changed = () => layers.Value = Math.Min(layers.Value, h.Value); Button("next", "Next task", () => { at++; layers.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("In one layer", () => $"{l.Value * b.Value}"); Read("Cubes", () => $"{Cubes}"); Read("They hold", () => $"{Cubes} mℓ"); Table.Columns = new[] { new Column("Length", "cm", 0), new Column("Breadth", "cm", 0), new Column("Height", "cm", 0), new Column("Volume", "cm³", 0) }; Table.Needed = 3; Say(); Ask();
        }
        double Cubes => l.Value * b.Value * layers.Value; void Say() { var t = tasks[at]; Message = at == 0 ? $"Task 1: make a box that is {t.l} cm long, {t.b} cm wide and {t.h} cm high, and fill it." : at == 1 ? "Task 2: make only the height twice as large, and fill the box. What happens to the volume?" : "Task 3: take the box of task 1 again, and make all three lengths twice as large. How many times as many cubes do you expect?"; }
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } var t = tasks[at]; if (l.Value != t.l || b.Value != t.b || h.Value != t.h) { Message = $"The box must be {t.l} cm long, {t.b} cm wide and {t.h} cm high."; return null; } if (layers.Value < h.Value) { Message = "The box is not full yet. Put in more layers."; return null; } kept.Add(at); Message = at == 0 ? "Recorded. Go to the next task." : at == 1 ? "The volume is twice as large too. Go to the next task." : $"`2 * 2 * 2 = 8`, so the volume is 8 times as large as in task 1. Answer the questions."; return new Cell[] { t.l, t.b, t.h, Cubes }; }
        protected override void Tick(double dt)
        {
            double L = l.Value, B = b.Value, H = h.Value, u = Math.Min(4.6 / Math.Max(L, B), 3.4 / H); u = Math.Min(u, 0.95); string key = $"{L} {B} {H} {layers.Value}"; V3 P(double x, double y, double z) => new V3((x - L / 2) * u, y * u + 0.02, (z - B / 2) * u);
            void Cubes8(G8Shape s, int odd) => s.Draw(key, m => { for (int y = 0; y < layers.Value; y++) for (int x = 0; x < L; x++) for (int z = 0; z < B; z++) if ((x + y + z) % 2 == odd && (x == 0 || y == (int)layers.Value - 1 || z == 0 || x == (int)L - 1)) m.Box(P(x + 0.02, y + 0.02, z + 0.02), P(x + 0.98, y + 0.98, z + 0.98)); return m; }); Cubes8(one, 0); Cubes8(two, 1);
            var e = new List<IList<V3>>(); foreach (double y in new[] { 0, H }) e.Add(new List<V3> { P(0, y, 0), P(L, y, 0), P(L, y, B), P(0, y, B), P(0, y, 0) }); foreach (var (x, z) in new[] { (0.0, 0.0), (L, 0.0), (L, B), (0.0, B) }) e.Add(new List<V3> { P(x, 0, z), P(x, H, z) }); glass.Tubes(e, 1.5 * Scene.Pixel, 5); double px = Scene.Pixel; names[0].Text = $"{L} cm"; names[0].At = P(L / 2, 0, 0) + new V3(0, -14 * px, -0.1); names[1].Text = $"{B} cm"; names[1].At = P(L, 0, B / 2) + new V3(26 * px, -6 * px, 0); names[2].Text = $"{H} cm"; names[2].At = P(0, H / 2, 0) + new V3(-26 * px, 0, 0); PatternsParts.Frame(Scene, new V3(0, H * u / 2, 0), 7.6, 5.2, 28, 24); Scene.LowPitch = 5;
        }
        void Ask()
        {
            Action See(int x, int y, int z, int f, string t) => () => { l.Value = x; b.Value = y; h.Value = z; layers.Value = f; Message = t; }; int a = From(Random, 4, 12), c = From(Random, 3, 9), d = From(Random, 2, 9); Questions.Add(Typed("Volume of a box", 2, 1, $"A box is {a} cm long, {c} cm wide and {d} cm high. Calculate its volume.", Num(a * c * d, "cm³"), new[] { $"`{a} * {c} * {d}`", $"`= {a * c * d}` cm³" }, See(5, 3, 4, 1, "How many cubes lie in one layer? How many layers fit?"), S("added", (a + c + d).ToString(), "Multiply the three lengths."), S("surface-area", (2 * (a * c + a * d + c * d)).ToString(), "That is the surface area.")));
            int w = From(Random, 2, 9) * 2, t2 = From(Random, 3, 10), len = From(Random, 5, 20); Questions.Add(Typed("Volume of a triangular prism", 3, 2, $"The base of a prism is a triangle with a base of {w} cm and a height of {t2} cm. The prism is {len} cm long. Calculate its volume.", Num(w * t2 / 2 * len, "cm³"), new[] { $"Triangle: `1/2 * {w} * {t2} = {w * t2 / 2}` cm²", $"`{w * t2 / 2} * {len} = {w * t2 / 2 * len}` cm³" }, See(4, 3, 5, 2, "First the area of the base, and then times the length of the prism."), S("forgot-the-half", (w * t2 * len).ToString(), "The area of a triangle is half of base times height.")));
            int e1 = 10 * From(Random, 3, 8), e2 = 10 * From(Random, 2, 5), lit = From(Random, 2, 4) * 10; Questions.Add(Typed("Capacity in litres", 3, 3, $"A fish tank is {e1} cm long, {e2} cm wide and {lit} cm high. How many litres of water does it hold?", Num(e1 * e2 * lit / 1000, "litres"), new[] { $"`{e1} * {e2} * {lit} = {e1 * e2 * lit}` cm³", $"`{e1 * e2 * lit}/1000 = {e1 * e2 * lit / 1000}` litres" }, See(6, 4, 3, 3, "1 litre is 1 000 cm³."), S("not-changed", (e1 * e2 * lit).ToString(), "That is the volume in cm³. 1 litre is 1 000 cm³."), S("divided-by-100", (e1 * e2 * lit / 100).ToString(), "1 litre is 1 000 cm³, and not 100.")));
            int k = From(Random, 3, 9), base2 = From(Random, 12, 40); Questions.Add(Typed("Height from the volume", 2, 3, $"The volume of a prism is {k * base2} cm³, and the area of its base is {base2} cm². How high is it?", Num(k, "cm"), new[] { $"`{base2} * h = {k * base2}`", $"`h = {k}` cm" }, See(4, 4, 5, 3, "Every layer of 1 cm has the same number of cubes."), S("multiplied", (k * base2 * base2).ToString(), "Divide the volume by the area of the base.")));
            int q = From(Random, 2, 3); Questions.Add(Pick("All lengths larger", 2, 3, $"All the edges of a cube become {q} times as long. What happens to its volume?", $"`{q} * {q} * {q} = {q * q * q}`", See(2 * (q == 2 ? 2 : 1), 2 * (q == 2 ? 2 : 1), 2 * (q == 2 ? 2 : 1), 2, "Look at tasks 1 and 3 in your table."), $"It becomes {q * q * q} times as large", ($"It becomes {q} times as large", "That happens if only one length grows."), ($"It becomes {q * q} times as large", "That happens to the surface area.")));
        }
    }
}
