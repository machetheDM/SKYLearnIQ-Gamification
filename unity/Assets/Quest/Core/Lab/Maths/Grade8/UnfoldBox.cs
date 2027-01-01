using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A box and a triangular prism that open into their nets. The learner chooses the sum that gives the surface area, and sees every face.</summary>
    public class UnfoldBox : Grade8Activity
    {
        class Box { public bool Tri; public int L, B, H, S; public int Area => Tri ? B * H + L * B + 2 * L * S : 2 * (L * B + L * H + B * H); } Box[] tasks; string[][] sums; string[] rights; int at, look = -1; bool right; readonly HashSet<int> kept = new HashSet<int>(); LabSlider fold; LabChoice sum; readonly G8Shape[] faces = new G8Shape[3]; Shape edges; readonly Sign[] tags = new Sign[6]; static readonly string[] Ink = { Blue, Green, Amber };
        public override string Id => "g8-unfold-box";
        public override string Title => "Open the box";
        public override string Topic => Grade8Topic.Solids;
        public override string Aim => "Find the surface area of a prism from its net.";
        public override string[] Method => new[] { "Open the box with the slider until it lies flat. That is its net.", "Which faces are equally large? They have the same colour.", "Choose the sum that gives the area of all the faces, and check it.", "Do this for three solids, and then answer the questions." };
        public override string Model => "Real cardboard boxes have extra strips for the glue.";
        public override string[] DataSheet => new[] { "Surface area: the areas of all the faces together", "Rectangular prism: 6 faces in 3 equal pairs", "Triangular prism: 2 triangles and 3 rectangles" };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; Box Rect() { int l, b, h; do { l = From(Random, 4, 8); b = From(Random, 2, 5); h = From(Random, 2, 5); } while (l == b || b == h || l == h); return new Box { L = l, B = b, H = h }; } var (w, t, s) = Of(Random, (6, 4, 5), (8, 3, 5)); tasks = new[] { Rect(), Rect(), new Box { Tri = true, L = From(Random, 4, 8), B = w, H = t, S = s } }; while (tasks[1].Area == tasks[0].Area) tasks[1] = Rect(); rights = new string[3]; sums = new string[3][];
            for (int i = 0; i < 3; i++) { var x = tasks[i]; var o = x.Tri ? new[] { $"`{x.B} * {x.H} + {x.L} * {x.B} + 2 * {x.L} * {x.S}`", $"`{x.B} * {x.H} + 3 * {x.L} * {x.B}`", $"`1/2 * {x.B} * {x.H} * {x.L}`" } : new[] { $"`2 * {x.L} * {x.B} + 2 * {x.L} * {x.H} + 2 * {x.B} * {x.H}`", $"`{x.L} * {x.B} + {x.L} * {x.H} + {x.B} * {x.H}`", $"`{x.L} * {x.B} * {x.H}`" }; rights[i] = o[0]; sums[i] = o.OrderBy(_ => Random.Next()).ToArray(); }
            for (int i = 0; i < 3; i++) faces[i] = new G8Shape(Scene, Ink[i], 0.92); edges = Scene.Shape(Dark, 1, true); for (int i = 0; i < 6; i++) { tags[i] = Scene.Label("", 0, 0, 0); tags[i].Pixels = 13; }
            fold = Slider("open", "Open the solid", 0, 100, 5, 0, "%"); sum = Choice("sum", "Which sum gives the surface area?", sums[0]); sum.Visible = () => !right && Mine; Button("check", "Check my sum", Check, true).Visible = () => !right && Mine; Button("back", "Back to my solid", () => { look = -1; fold.Set(0); Say(); }, true).Visible = () => !Mine; Button("next", "Next solid", () => { at++; right = false; sum.Options = sums[at]; sum.Index = 0; fold.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2 && Mine;
            Read("Solid", () => Now.Tri ? "triangular prism" : "rectangular prism"); Read("Surface area", () => right && Mine ? $"{Now.Area} cm²" : "?"); Table.Columns = new[] { new Column("Solid"), new Column("Sum"), new Column("Surface area", "cm²", 0) }; Table.Needed = 3; Say(); Ask();
        }
        Box Now => tasks[look >= 0 ? look : at]; bool Mine => look < 0; void Say() => Message = Now.Tri ? $"Solid {at + 1}: a triangular prism, {Now.L} cm long. The triangle has a base of {Now.B} cm, a height of {Now.H} cm and two sides of {Now.S} cm. Open it." : $"Solid {at + 1}: a box of {Now.L} cm by {Now.B} cm by {Now.H} cm. Open it, and look at its six faces.";
        void Check() { if (sum.Picked == rights[at]) { right = true; fold.Set(100); Message = $"Right: the faces make {Now.Area} cm² together. Record it."; } else Message = Now.Tri ? sum.Picked.Contains("1/2") ? "That is the volume. Add the areas of the five faces." : "Open the net. Are the three rectangles equally large?" : sum.Picked.Contains("+") ? "Those are only three faces. How many faces are there?" : "That is the volume. Add the areas of the six faces."; }
        protected override Cell[] Measure() { if (!Mine) { Message = "First go back to your own solid."; return null; } if (!right) { Message = "Choose the right sum first, and check it."; return null; } if (!kept.Add(at)) { Message = "You recorded this already."; return null; } Message = at < 2 ? "Recorded. Go to the next solid." : "Three solids are recorded. Answer the questions."; return new Cell[] { Now.Tri ? "triangular prism" : "rectangular prism", rights[at], Now.Area }; }
        protected override void Tick(double dt)
        {
            double L = Now.L, B = Now.B, H = Now.H, S = Now.S, wide = Now.Tri ? B + 2 * S : L + 2 * H, deep = Now.Tri ? L + 2 * H : 2 * B + 2 * H, u = Math.Min(7.6 / wide, 6.4 / deep), o = fold.Value / 100, g = (1 - o) * Math.PI / 2; var parts = new List<(int ink, V3[] c, double area)>(); V3 P(double x, double y, double z) => new V3(x * u, 0.03 + y * u, z * u);
            if (!Now.Tri)
            {
                double x = L / 2, z = B / 2, c = Math.Cos(g) * H, s = Math.Sin(g) * H; parts.Add((0, new[] { P(-x, 0, -z), P(x, 0, -z), P(x, 0, z), P(-x, 0, z) }, L * B)); foreach (int k in new[] { -1, 1 }) { parts.Add((1, new[] { P(k * x, 0, -z), P(k * x, 0, z), P(k * (x + c), s, z), P(k * (x + c), s, -z) }, B * H)); parts.Add((2, new[] { P(-x, 0, k * z), P(x, 0, k * z), P(x, s, k * (z + c)), P(-x, s, k * (z + c)) }, L * H)); }
                double zb = z + c, cz = zb + Math.Cos(2 * g) * B, cy = s + Math.Sin(2 * g) * B; parts.Add((0, new[] { P(-x, s, zb), P(x, s, zb), P(x, cy, cz), P(-x, cy, cz) }, L * B));
            }
            else
            {
                double x = B / 2, z = L / 2, a = (1 - o) * (Math.PI - Math.Atan2(H, x)), c = Math.Cos(a) * S, s = Math.Sin(a) * S, tc = Math.Cos(g) * H, ts = Math.Sin(g) * H; parts.Add((0, new[] { P(-x, 0, -z), P(x, 0, -z), P(x, 0, z), P(-x, 0, z) }, L * B)); foreach (int k in new[] { -1, 1 }) { parts.Add((1, new[] { P(k * x, 0, -z), P(k * x, 0, z), P(k * (x + c), s, z), P(k * (x + c), s, -z) }, L * S)); parts.Add((2, new[] { P(-x, 0, k * z), P(x, 0, k * z), P(0, ts, k * (z + tc)) }, B * H / 2)); }
            }
            string key = $"{at} {look} {o}"; for (int i = 0; i < 3; i++) { int ink = i; faces[i].Draw(key, m => { foreach (var q in parts) if (q.ink == ink) m.Flat(q.c); return m; }); } edges.Tubes(parts.Select(q => (IList<V3>)q.c.Append(q.c[0]).ToList()).ToList(), 1.3 * Scene.Pixel, 5);
            for (int i = 0; i < 6; i++) { tags[i].Visible = o > 0.95 && i < parts.Count; if (i >= parts.Count) continue; var c = parts[i].c; V3 m = V3.Zero; foreach (var v in c) m += v; tags[i].At = m * (1.0 / c.Length) + V3.Up * 0.05; tags[i].Text = right && Mine ? $"{parts[i].area} cm²" : ""; if (!right || !Mine) tags[i].Visible = false; } double lift = (1 - o) * H * u / 2; PatternsParts.Frame(Scene, new V3(0, lift, o * (Now.Tri ? 0 : B / 2) * u), 9, 6.8, 24 * (1 - o), 40 + 25 * o); Scene.LowPitch = 8; Scene.HighPitch = 90;
        }
        void Ask()
        {
            Action See(double k, string h, int solid = 0) => () => { look = solid; fold.Set(k); Message = h; }; int l = From(Random, 5, 12), b = From(Random, 3, 8), q = From(Random, 2, 9); Questions.Add(Typed("Surface area of a box", 3, 2, $"A closed box is {l} cm long, {b} cm wide and {q} cm high. Calculate its surface area.", Num(2 * (l * b + l * q + b * q), "cm²"), new[] { $"`2 * {l} * {b} + 2 * {l} * {q} + 2 * {b} * {q}`", $"`= {2 * l * b} + {2 * l * q} + {2 * b * q}`", $"`= {2 * (l * b + l * q + b * q)}` cm²" }, See(100, "There are three pairs of equal faces."), S("only-three-faces", (l * b + l * q + b * q).ToString(), "Each face has an equal one on the other side."), S("volume", (l * b * q).ToString(), "That is the volume, in cubic centimetres.")));
            int a = From(Random, 3, 12); Questions.Add(Typed("Surface area of a cube", 2, 1, $"The edges of a cube are {a} cm long. Calculate its surface area.", Num(6 * a * a, "cm²"), new[] { $"`6 * {a}^2 = 6 * {a * a}`", $"`= {6 * a * a}` cm²" }, See(100, "How many equal faces does a cube have?"), S("four-faces", (4 * a * a).ToString(), "Count the floor and the lid too."), S("volume", (a * a * a).ToString(), "That is the volume.")));
            var (w, t, s) = Of(Random, (6, 4, 5), (8, 3, 5), (12, 8, 10), (10, 12, 13)); int d = From(Random, 5, 15); int area = w * t + d * w + 2 * d * s; Questions.Add(Typed("Surface area of a triangular prism", 4, 3, $"The ends of a prism are triangles with a base of {w} cm, a height of {t} cm and two equal sides of {s} cm. The prism is {d} cm long. Calculate its surface area.", Num(area, "cm²"), new[] { $"Two triangles: `2 * 1/2 * {w} * {t} = {w * t}`", $"Three rectangles: `{d} * {w} + 2 * {d} * {s} = {d * w + 2 * d * s}`", $"`{w * t} + {d * w + 2 * d * s} = {area}` cm²" }, See(100, "Look at this net: two triangles and three rectangles.", 2), S("three-equal-rectangles", (w * t + 3 * d * w).ToString(), "The rectangles are not equal. Two of them are as wide as the sloping sides."), S("forgot-the-half", (2 * w * t + d * w + 2 * d * s).ToString(), "The area of each triangle is half of base times height."), S("without-the-floor", (w * t + 2 * d * s).ToString(), "The prism has three rectangles. One of them is the floor.")));
            Questions.Add(Pick("Name the solid of a net", 1, 1, "A net has two equal triangles and three rectangles. Which solid does it make?", "The two triangles are the ends, and the three rectangles join their sides.", See(50, "Fold the net in your head. Which faces lie opposite each other?", 2), "A triangular prism", ("A triangular pyramid", "All the faces of a triangular pyramid are triangles."), ("A rectangular prism", "All the faces of a rectangular prism are rectangles.")));
        }
    }
}
