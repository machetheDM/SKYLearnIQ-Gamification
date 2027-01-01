using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A tent that is a triangular prism, and a water tank next to it: naming, Pythagoras, volume, canvas and litres.</summary>
    public class SchoolTent : Grade8Problem
    {
        int half, h, s, len, a, b, c; LabChoice show; readonly G8Shape[] faces = new G8Shape[3]; G8Shape tank; Shape edges, up; readonly Sign[] names = new Sign[5]; int Wide => 2 * half;
        public override string Id => "exam-g8-school-tent"; public override string Title => "The tent and the water tank"; public override string Topic => Grade8Topic.Solids;
        public override string Aim => "Calculate the volume and the surface area of a triangular prism, and the litres in a tank.";
        public override string Model => "The cloth hangs straight, and the seams need no extra cloth.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2017, question 5.2 and 5.3", "Gauteng, Grade 8 November 2018, question 9.2", "Gauteng, Grade 8 November 2019, question 8.2 and 8.3", "Western Cape, Grade 8 November 2014 P2, question 2.3" };
        public override string[] Problem => new[] { $"A school puts up a tent in the shape of a triangular prism. It is {len} m long. The triangle at each end is isosceles, with a base of {Wide} m and a height of {h} m.", $"Next to it stands a closed water tank: a rectangular prism of {a} m by {b} m by {c} m." };
        protected override void Build()
        {
            (half, h, s) = Of(Random, (3, 4, 5), (4, 3, 5), (6, 8, 10), (8, 6, 10), (5, 12, 13)); if (h > 8) (half, h, s) = (8, 6, 10); len = From(Random, 8, 20); a = From(Random, 2, 4); b = From(Random, 1, 3); c = From(Random, 1, 2); Scene.Room = "AlgebraExamGarden"; string[] ink = { "FDBA74", "FB923C", "9CA3AF" }; for (int i = 0; i < 3; i++) faces[i] = new G8Shape(Scene, ink[i]); tank = new G8Shape(Scene, "0EA5E9"); edges = Scene.Shape(Dark, 1, true); up = Scene.Shape(Red, 1, true); for (int i = 0; i < 5; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 14; }
            names[2].Colour = Red; show = Choice("show", "Show", new[] { "the tent", "the front triangle", "the tank" }); Message = "Which faces does the tent have?"; Ask();
        }
        protected override void Pose(double dt)
        {
            double u = Math.Min(0.34, Math.Min(5.2 / len, 3.0 / h)), w = half * u, H = h * u, z = len * u / 2, x0 = -0.9; V3 A = new V3(x0 - w, 0.02, -z), B = new V3(x0 + w, 0.02, -z), C = new V3(x0, H, -z); V3 d = new V3(0, 0, 2 * z); faces[0].Draw("t", m => m.Flat(A, B, C).Flat(A + d, B + d, C + d)); faces[1].Draw("t", m => m.Flat(A, C, C + d, A + d).Flat(B, C, C + d, B + d)); faces[2].Draw("t", m => m.Flat(A, B, B + d, A + d)); double v = Math.Min(u, 0.34); V3 t0 = new V3(x0 + w + 0.9, 0.02, -z); V3 t1 = t0 + new V3(a * v, c * v, b * v); tank.Draw("t", m => m.Box(t0, t1)); edges.Tubes(new IList<V3>[] { new List<V3> { A, B, C, A }, new List<V3> { A, A + d }, new List<V3> { B, B + d }, new List<V3> { C, C + d }, new List<V3> { A + d, C + d, B + d, A + d } }.ToList(), 1.5 * Scene.Pixel, 5);
            bool front = show.Index == 1; up.Strips(front ? new[] { (new V3(x0, 0.02, -z - 0.03), new V3(x0, H, -z - 0.03)) } : new (V3, V3)[0], 3 * Scene.Pixel, new V3(0, 0, -1)); double px = Scene.Pixel; names[0].Text = $"{Wide} m"; names[0].At = new V3(x0, -12 * px, -z - 0.1); names[1].Text = $"{len} m"; names[1].At = (A + A + d) * 0.5 + new V3(-26 * px, 0, 0); names[2].Visible = front; names[2].Text = $"{h} m"; names[2].At = new V3(x0 + 20 * px, H * 0.4, -z - 0.1); names[3].Visible = front; names[3].Text = "?"; names[3].At = (B + C) * 0.5 + new V3(16 * px, 10 * px, -0.05); names[4].Visible = show.Index == 2; names[4].Text = $"{a} m × {b} m × {c} m"; names[4].At = (t0 + t1) * 0.5 + new V3(0, c * v / 2 + 16 * px, 0); PatternsParts.Frame(Scene, new V3(0, H * 0.45, 0), Math.Max(7.8, 2 * w + a * v + 3.4), Math.Max(4.6, H + 2.4), front ? 0 : 26, front ? 8 : 24); Scene.LowPitch = 4;
        }
        Action See(int i, string t) => () => { show.Set(i); Message = t; };
        void Ask()
        {
            Add("1.1", new Question { Concept = "Faces, edges and vertices", Marks = 3, Level = 1, Ask = "Complete the table for a triangular prism.", Gaps = new Gaps { Heads = new[] { "Part", "How many" }, Rows = new[] { "faces | [0]", "edges | [1]", "vertices | [2]" }, All = new[] { Fill("Two triangles, and three rectangles between them.", "5", "3", "6", "4"), Fill("Three at each end, and three along the length.", "9", "6", "12", "8"), Fill("Count the corners at each end.", "6", "5", "8", "9") } }, Why = "`5 + 6 - 9 = 2`: faces plus vertices minus edges is always 2 for a prism.", Show = See(0, "Count the floor too.") });
            Add("1.2", Typed("Sloping side with Pythagoras", 2, 2, "Calculate the length of the sloping side of the front triangle.", Num(s, "m"), new[] { $"Half of the base is {half} m", $"`sqrt({half}^2 + {h}^2) = sqrt({half * half + h * h}) = {s}` m ({Why.Pythagoras})" }, See(1, "The height cuts the base in half."), S("whole-base", Exact.Root(Wide * Wide + h * h), "Use half of the base."), S("added", (half + h).ToString(), "Add the squares, and then take the root.")));
            int vol = half * h * len; Add("1.3", Typed("Volume of a triangular prism", 3, 2, "Calculate the volume of air in the tent.", Num(vol, "m³"), new[] { $"Triangle: `1/2 * {Wide} * {h} = {half * h}` m²", $"`{half * h} * {len} = {vol}` m³" }, See(1, "The base of this prism is the triangle."), S("forgot-the-half", (2 * vol).ToString(), "The area of a triangle is half of base times height."), S("used-the-sloping-side", (half * s * len).ToString(), "Use the height of the triangle, and not the sloping side.")));
            int cloth = Wide * h + 2 * s * len; Add("1.4", Typed("Cloth for a tent", 4, 3, "The tent has no cloth on the ground. How many square metres of cloth does it need?", Num(cloth, "m²"), new[] { $"Two ends: `2 * {half * h} = {Wide * h}` m²", $"Two sloping sides: `2 * {s} * {len} = {2 * s * len}` m²", $"`{Wide * h} + {2 * s * len} = {cloth}` m²" }, See(0, "Which faces are made of cloth?"), S("with-the-floor", (cloth + Wide * len).ToString(), "There is no cloth on the ground."), S("one-side", (Wide * h + s * len).ToString(), "There are two sloping sides."), S("volume", vol.ToString(), "That is the volume.")), See(0, "Two orange ends and two sloping sides."));
            Add("1.5", Typed("Capacity in litres", 3, 2, "How many litres of water does the tank hold? 1 m³ is 1 000 litres.", Num(a * b * c * 1000, "litres"), new[] { $"`{a} * {b} * {c} = {a * b * c}` m³", $"`{a * b * c} * 1000 = {a * b * c * 1000}` litres" }, See(2, "First the volume in m³."), S("not-changed", (a * b * c).ToString(), "That is the volume in m³. Change it to litres."), S("times-100", (a * b * c * 100).ToString(), "1 m³ is 1 000 litres.")));
        }
    }
}
