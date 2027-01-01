using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A cardboard net that folds into a box, a triangular prism or a cylinder. Painting its faces one by one gives the surface area, and filling the closed solid
    /// with layers 1 cm thick gives the volume. 1 unit is 1 cm.
    /// </summary>
    public class NetsAndSolids : MathsActivity
    {
        /// <summary>Kind 0 is a box a by b by h, 1 is a prism whose ends are right-angled triangles with the sides a, b and c, and 2 is a cylinder with the radius a. H is the length or the height.</summary>
        class Solid { public int Kind, A, B, C, H; public string Name => Kind == 0 ? "rectangular prism" : Kind == 1 ? "triangular prism" : "cylinder"; public double Base => Kind == 0 ? A * B : Kind == 1 ? A * B / 2.0 : Math.PI * A * A; public double Volume => Base * H; }
        class Face { public string Say; public double Area; public List<V3> Points = new List<V3>(); }
        static readonly string[] Inks = { "60A5FA", "FB923C", "4ADE80", "F472B6", "FACC15", "A78BFA" }; const string Plain = "D6B98C";
        readonly Solid[] rounds = new Solid[3]; int round, painted; bool guest; Solid shown; readonly HashSet<int> kept = new HashSet<int>(); LabSlider fold, layers; readonly Shape[] faces = new Shape[6]; Shape lines, fill; readonly Sign[] tags = new Sign[3]; string drawn = ""; (int l, int b, int h) q1, q4; (int r, int h) q2; (int a, int b, int c, int h) q3;

        public override string Id => "nets-and-solids";
        public override string Title => "Fold it, paint it, fill it";
        public override string Topic => Grade9Maths.Objects;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fold nets into solids, and see the difference between surface area and volume.";
        public override string[] Method => new[]
        {
            "Fold the net with the slider. Which solid is it?", "Open it again and paint the faces one by one. The sum of their areas is the surface area.", "Close the solid and fill it with layers that are 1 cm thick. Count: area of the base times the number of layers is the volume.", "Record both numbers. Do a rectangular prism, a triangular prism and a cylinder."
        };
        public override string Model => "Real cardboard has a thickness, and a real net needs small flaps for the glue.";
        public override string[] DataSheet => new[] { "Surface area: the sum of the areas of all the faces, in cm².", "Volume of a prism or a cylinder: `V = \"area of the base\" * \"height\"`, in cm³.", "Cylinder: surface area `2pi * r^2 + 2pi * r * h`, volume `pi * r^2 * h`", "1 litre = 1 000 cm³, and 1 m³ = 1 000 litres." };

        Solid Now => guest ? shown : rounds[round]; bool Done => kept.Contains(round); List<Face> Parts => Net(Now, 0);
        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusWorkshop"; for (int i = 0; i < 6; i++) faces[i] = Scene.Shape(Plain); lines = Scene.Shape("475569", 1, true); fill = Scene.Shape("38BDF8"); for (int i = 0; i < 3; i++) { tags[i] = Scene.Label("", 0, 0, 0); tags[i].Pixels = 15; }
            fold = Slider("fold", "Fold the net", 0, 100, 10, 0, "%", Tell); layers = Slider("layers", "Layers of 1 cm", 0, 8, 1, 0, "", () => { if (layers.Value > Now.H) layers.Value = Now.H; Tell(); }); fold.Visible = () => !guest; layers.Visible = () => !guest && fold.Value >= 100; var paint = Button("paint", "Paint one more face", () => { painted++; var f = Parts[painted - 1]; Tell(); Message = $"{f.Say}. " + (painted < Parts.Count ? "" : Message); }, true); paint.Visible = () => !guest && !Done && painted < Parts.Count;
            Button("next", "Next solid", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && round < 2 && Done; Button("back", "Back to my solid", Lay, true).Visible = () => guest;
            Read("Painted", () => guest ? "?" : $"{Num(Parts.Take(painted).Sum(f => f.Area), 2)} cm²"); Read("Filled", () => guest ? "?" : $"{Num(Now.Base * Filled, 2)} cm³"); Formula = () => guest || Filled == 0 ? "`V = \"base\" * \"height\"`" : $"`V = {Num(Now.Base, 2)} * {Filled} = {Num(Now.Base * Filled, 2)}`"; Table.Columns = new[] { new Column("Solid"), new Column("Surface area", "cm²", 1), new Column("Volume", "cm³", 1) }; Lay(); Ask();
        }
        int Filled => !guest && fold.Value >= 100 ? (int)Math.Min(layers.Value, Now.H) : 0;
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); int a = R(4, 6), b = R(2, 3), h; do h = R(2, 5); while (h == a || h == b); rounds[0] = new Solid { Kind = 0, A = a, B = b, H = h }; rounds[1] = new Solid { Kind = 1, A = 4, B = 3, C = 5, H = R(5, 8) }; rounds[2] = new Solid { Kind = 2, A = R(1, 2), H = R(3, 5) };
            do q1 = (R(5, 12), R(3, 9), R(2, 8)); while (q1.l == q1.b || q1.b == q1.h || q1.l == q1.h || q1.l * q1.b * q1.h == 2 * (q1.l * q1.b + q1.l * q1.h + q1.b * q1.h)); q2 = (R(3, 9), 5 * R(2, 5)); var t = new[] { (6, 8, 10), (5, 12, 13), (9, 12, 15) }[Random.Next(3)]; do q3 = (t.Item1, t.Item2, t.Item3, R(11, 20)); while (q3.h == q3.b || q3.h == q3.c); q4 = (10 * R(6, 12), 10 * R(3, 5), 10 * R(3, 5));
        }

        // ---- the rounds
        void Lay() { guest = false; fold.Value = Done ? 100 : 0; painted = Done ? Parts.Count : 0; layers.Value = Done ? Now.H : 0; Tell(); }
        void Tell()
        {
            if (guest) return; if (Done) { Message = round < 2 ? $"This {Now.Name} is recorded. Press Next solid." : "All three solids are done. Go to the questions."; return; } int n = Parts.Count;
            Message = painted == n && Filled == Now.H ? "All the faces are painted, and the solid is full. Record it." : painted < n ? $"Solid {round + 1}. Fold it and open it again. Then paint the faces: {painted} of {n} are painted." : fold.Value < 100 ? "All the faces are painted. Now close the solid, so that you can fill it." : Filled == 0 ? $"Now fill it with layers of 1 cm. The base has an area of {Num(Now.Base, 2)} cm²." : $"{Filled} {(Filled == 1 ? "layer" : "layers")}. Go on until the solid is full.";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your solid first."; return null; } if (Done) { Tell(); return null; } if (painted < Parts.Count) { Message = "Paint all the faces first."; return null; } if (Filled < Now.H) { Tell(); return null; }
            var s = Now; kept.Add(round); Tell(); return new Cell[] { s.Name, Parts.Sum(f => f.Area), s.Volume };
        }

        // ---- the net. T is how far it is folded: 0 is flat and 1 is closed.
        static List<Face> Net(Solid s, double t)
        {
            double f = t * Math.PI / 2, cos = Math.Cos(f), sin = Math.Sin(f); double a = s.A, b = s.B, h = s.H; Face Make(string say, double area, params V3[] p) => new Face { Say = say, Area = area, Points = p.ToList() }; string Cm(double v) => Num(v, 2);
            if (s.Kind == 0)
            {   // the base lies on the table; four walls turn up, and the lid hangs on the back wall
                V3 P(double x, double y, double z) => new V3(x - a / 2, y, z - b / 2); string Two(string n, double u, double v) => $"{n}: {u} × {v} = {u * v} cm²"; double lz = b + h * cos, ly = h * sin, g = 2 * f;
                return new List<Face> { Make(Two("Base", a, b), a * b, P(0, 0, 0), P(a, 0, 0), P(a, 0, b), P(0, 0, b)), Make(Two("Front", a, h), a * h, P(0, 0, 0), P(a, 0, 0), P(a, h * sin, -h * cos), P(0, h * sin, -h * cos)), Make(Two("Back", a, h), a * h, P(0, 0, b), P(a, 0, b), P(a, ly, lz), P(0, ly, lz)), Make(Two("Left side", b, h), b * h, P(0, 0, 0), P(0, 0, b), P(-h * cos, h * sin, b), P(-h * cos, h * sin, 0)), Make(Two("Right side", b, h), b * h, P(a, 0, 0), P(a, 0, b), P(a + h * cos, h * sin, b), P(a + h * cos, h * sin, 0)), Make(Two("Lid", a, b), a * b, P(0, ly, lz), P(a, ly, lz), P(a, ly + b * Math.Sin(g), lz + b * Math.Cos(g)), P(0, ly + b * Math.Sin(g), lz + b * Math.Cos(g))) };
            }
            if (s.Kind == 1)
            {   // the rectangle under side a lies on the table; the wall of side b turns up by 90°, and the sloping one further
                V3 P(double x, double y, double z) => new V3(x - a / 2, y, z - h / 2); double top = Math.PI - Math.Atan2(b, a), g = top * t, c = s.C; string Two(string n, double u, double v) => $"{n}: {u} × {v} = {u * v} cm²"; string Tri(string n) => $"{n}: half of {a} × {b} = {a * b / 2} cm²";
                return new List<Face> { Make(Two("Bottom", a, h), a * h, P(0, 0, 0), P(a, 0, 0), P(a, 0, h), P(0, 0, h)), Make(Two("Upright side", b, h), b * h, P(0, 0, 0), P(0, 0, h), P(-b * cos, b * sin, h), P(-b * cos, b * sin, 0)), Make(Two("Sloping side", c, h), c * h, P(a, 0, 0), P(a, 0, h), P(a + c * Math.Cos(g), c * Math.Sin(g), h), P(a + c * Math.Cos(g), c * Math.Sin(g), 0)), Make(Tri("Front triangle"), a * b / 2, P(0, 0, 0), P(a, 0, 0), P(0, b * sin, -b * cos)), Make(Tri("Back triangle"), a * b / 2, P(0, 0, h), P(a, 0, h), P(0, b * sin, h + b * cos)) };
            }
            // the curved side is rolled out in front of the bottom circle, and the lid hangs on it
            double r = a; const int N = 48; V3 w = new V3(0, sin, -cos), n1 = new V3(0, cos, sin), u1 = new V3(1, 0, 0), at = new V3(0, 0, -r), lid = w * cos + n1 * sin, top1 = at + w * h; var bottom = Enumerable.Range(0, N).Select(i => new V3(r * Math.Cos(2 * Math.PI * i / N), 0, r * Math.Sin(2 * Math.PI * i / N))).ToArray();
            var cover = Enumerable.Range(0, N).Select(i => top1 + lid * r + u1 * (r * Math.Cos(2 * Math.PI * i / N)) + lid * (r * Math.Sin(2 * Math.PI * i / N))).ToArray(); var strip = new List<V3>(); for (int i = 0; i <= N; i++) { double q = Math.PI * r * (2.0 * i / N - 1), big = t < 1e-6 ? 0 : r / t; V3 p = at + (t < 1e-6 ? u1 * q : u1 * (big * Math.Sin(q / big)) + n1 * (big * (1 - Math.Cos(q / big)))); strip.Add(p); strip.Add(p + w * h); }
            return new List<Face> { Make($"Bottom circle: π × {r}² = {Cm(Math.PI * r * r)} cm²", Math.PI * r * r, bottom), Make($"Curved side: 2 × π × {r} × {h} = {Cm(2 * Math.PI * r * h)} cm². It is a rectangle, as long as the rim", 2 * Math.PI * r * h, strip.ToArray()), Make($"Lid: π × {r}² = {Cm(Math.PI * r * r)} cm²", Math.PI * r * r, cover) };
        }

        protected override void Tick(double dt)
        {
            var s = Now; double t = guest ? guestFold : fold.Value / 100; var net = Net(s, t); string key = $"{s.Kind} {s.A} {s.B} {s.H} {t} {painted} {Filled} {guest}"; var flat = Net(s, 0).SelectMany(x => x.Points).ToArray(); double x0 = flat.Min(p => p.X), x1 = flat.Max(p => p.X), z0 = flat.Min(p => p.Z), z1 = flat.Max(p => p.Z); double tall = s.Kind == 1 ? s.B : s.H;
            if (t > 0.95) { x0 = Math.Max(x0, -s.A / 2.0 - 2.2); x1 = Math.Min(x1, s.A / 2.0 + 2.2); if (s.Kind == 2) { x0 = -s.A - 2; x1 = s.A + 2; z0 = -s.A - 1; z1 = s.A; } else if (s.Kind == 0) { z0 = -s.B / 2.0 - 1; z1 = s.B / 2.0; } else { z0 = -s.H / 2.0 - 1; z1 = s.H / 2.0; } } ProbabilityStage.Fit(Scene, ProbabilityStage.Box(x0, x1, 0, t > 0.02 ? tall : 0.3, z0 - 0.6, z1), 18, t > 0.95 ? 28 : 48);
            if (key == drawn) return; drawn = key; var edge = new List<IList<V3>>();
            for (int i = 0; i < faces.Length; i++)
            {
                faces[i].Visible = i < net.Count; if (i >= net.Count) continue; var p = net[i].Points; faces[i].Colour = guest || i < painted ? Inks[i] : Plain; faces[i].Alpha = Filled > 0 ? 0.3 : 1; var tri = new List<int>(); bool strip = s.Kind == 2 && i == 1; int n = p.Count; V3 up = new V3(0, 0.02, 0);
                if (strip) for (int k = 0; k + 3 < n; k += 2) tri.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); else for (int k = 1; k + 1 < n; k++) tri.AddRange(new[] { 0, k, k + 1 });
                // the same surface from the other side, with points of its own, so that the light is right on both sides
                faces[i].Set(p.Select(v => v + up).Concat(p.Select(v => v + up)), tri.Concat(Enumerable.Range(0, tri.Count / 3).SelectMany(k => new[] { n + tri[3 * k], n + tri[3 * k + 2], n + tri[3 * k + 1] })));
                if (strip) { edge.Add(Enumerable.Range(0, n / 2).Select(k => p[2 * k] + up).ToArray()); edge.Add(Enumerable.Range(0, n / 2).Select(k => p[2 * k + 1] + up).ToArray()); edge.Add(new[] { p[0] + up, p[1] + up }); edge.Add(new[] { p[n - 2] + up, p[n - 1] + up }); } else edge.Add(p.Append(p[0]).Select(v => v + up).ToArray());
            }
            lines.Tubes(edge, 0.03, 5); int f = Filled; fill.Visible = f > 0; double gap = 0.05;
            if (f > 0)
            {
                if (s.Kind == 0) fill.Boxes(Enumerable.Range(0, f).Select(i => (new V3(-s.A / 2.0 + gap, i + 0.04, -s.B / 2.0 + gap), new V3(s.A / 2.0 - gap, i + 0.97, s.B / 2.0 - gap))));
                else if (s.Kind == 2) fill.Spin(Enumerable.Range(0, f).SelectMany(i => new[] { (0.0, i + 0.04), (s.A - gap, i + 0.04), (s.A - gap, i + 0.97), (0.0, i + 0.97) }).ToArray(), 40);
                else
                {
                    var pts = new List<V3>(); var tr = new List<int>(); void Quad(V3 q0, V3 q1a, V3 q2a, V3 q3a) { int k = pts.Count; pts.AddRange(new[] { q0, q1a, q2a, q3a, q0, q1a, q2a, q3a }); tr.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3, k + 4, k + 6, k + 5, k + 4, k + 7, k + 6 }); }
                    for (int i = 0; i < f; i++) { double za = -s.H / 2.0 + i + 0.03, zb = za + 0.94, l = -s.A / 2.0 + gap, rr = s.A / 2.0 - 0.14, tp = s.B - 0.12; V3 A0 = new V3(l, 0.04, za), B0 = new V3(rr, 0.04, za), C0 = new V3(l, tp, za), A1 = new V3(l, 0.04, zb), B1 = new V3(rr, 0.04, zb), C1 = new V3(l, tp, zb); Quad(A0, C0, B0, B0); Quad(A1, B1, C1, C1); Quad(B0, C0, C1, B1); Quad(A0, A1, C1, C0); }
                    fill.Set(pts, tr);
                }
            }
            var closed = t > 0.95; string[] say = s.Kind == 0 ? new[] { $"{s.A} cm", $"{s.B} cm", $"{s.H} cm" } : s.Kind == 1 ? new[] { $"{s.A} cm", $"{s.H} cm", $"{s.B} cm" } : new[] { $"`r = {s.A}` cm", "", $"{s.H} cm" }; double ax = s.Kind == 2 ? s.A : s.A / 2.0, az = s.Kind == 0 ? s.B / 2.0 : s.Kind == 1 ? s.H / 2.0 : s.A;
            var place = closed ? new[] { new V3(0, 0.1, -az - 0.7), new V3(ax + 0.9, 0.1, 0), new V3(-ax - 0.6, (s.Kind == 1 ? s.B : s.H) / 2.0, -az) } : s.Kind == 0 ? new[] { new V3(0, 0.1, 0), new V3(ax + s.H * 0.5, 0.1, 0), new V3(0, 0.1, -az - s.H * 0.5) } : s.Kind == 1 ? new[] { new V3(0, 0.1, 0), new V3(-ax - s.B * 0.5, 0.1, 0), new V3(0.2 - ax * 0.4, 0.1, -az - s.B * 0.4) } : new[] { new V3(0, 0.1, 0), new V3(), new V3(0, 0.1, -az - s.H * 0.5) };
            if (!closed) say = s.Kind == 0 ? new[] { $"{s.A} × {s.B}", $"{s.B} × {s.H}", $"{s.A} × {s.H}" } : s.Kind == 1 ? new[] { $"{s.A} × {s.H}", $"{s.B} × {s.H}", $"{s.A}, {s.B}, {s.C}" } : new[] { $"`r = {s.A}`", "", $"height {s.H}" }; for (int i = 0; i < 3; i++) { tags[i].Text = say[i]; tags[i].At = place[i]; tags[i].Visible = say[i] != "" && (closed || t < 0.05); }
        }
        double guestFold;

        // ---- the questions
        Action See(string say, Solid s, double t) => () => { guest = true; shown = s; guestFold = t; Message = say; };
        void Ask()
        {
            const double P = 3.14; string N(double v) => Num(Math.Round(v, 4)); var (l, b, h) = q1; Questions.Add(new Question
            {
                Concept = "Surface area of a rectangular prism", Marks = 3, Level = 2, Unit = "cm²", Ask = $"A closed box is {l} cm long, {b} cm wide and {h} cm high. Calculate its surface area.", Reply = Reply.Exact($"{2 * (l * b + l * h + b * h)}"), Slips = { new Slip { Code = "volume-for-surface", Typed = () => $"{l * b * h}", Help = "That is the volume. For the surface area, add the areas of the faces." }, new Slip { Code = "three-faces-only", Typed = () => $"{l * b + l * h + b * h}", Help = "You counted three faces. Every face has an equal face opposite it." } }, Working = () => new[] { $"`2({l} * {b}) + 2({l} * {h}) + 2({b} * {h})`", $"`= {2 * l * b} + {2 * l * h} + {2 * b * h} = {2 * (l * b + l * h + b * h)}` cm²" }, Show = See("There are three pairs of equal faces.", new Solid { Kind = 0, A = 5, B = 3, H = 2 }, 0)
            });
            Questions.Add(new Question
            {
                Concept = "Volume of a cylinder", Marks = 2, Level = 2, Unit = "cm³", Ask = $"A tin has the shape of a cylinder. Its radius is {q2.r} cm and its height is {q2.h} cm. Calculate its volume. Use `pi = 3,14`.", Reply = Reply.Exact(N(P * q2.r * q2.r * q2.h)), Slips = { new Slip { Code = "surface-for-volume", Typed = () => N(2 * P * q2.r * q2.h), Help = "That is the area of the curved side. For the volume, start with the area of the circle." }, new Slip { Code = "square-left-out", Typed = () => N(P * q2.r * q2.h), Help = "The area of the circle is `pi * r^2`, and not `pi * r`." }, new Slip { Code = "whole-surface-for-volume", Typed = () => N(2 * P * q2.r * q2.r + 2 * P * q2.r * q2.h), Help = "That is the surface area." } }, Working = () => new[] { "`V = pi * r^2 * h`", $"`V = 3,14 * {q2.r * q2.r} * {q2.h} = {N(P * q2.r * q2.r * q2.h)}` cm³" }, Show = See("The layers are circles. What is the area of one layer, and how many layers are there?", new Solid { Kind = 2, A = 2, H = 4 }, 1)
            });
            var (ta, tb, tc, th) = q3; int ends = ta * tb, sides = (ta + tb + tc) * th; Questions.Add(new Question
            {
                Concept = "Surface area of a triangular prism", Marks = 4, Level = 3, Unit = "cm²", Ask = $"The ends of a prism are right-angled triangles with sides of {ta} cm, {tb} cm and {tc} cm. The prism is {th} cm long. Calculate its surface area.", Reply = Reply.Exact($"{ends + sides}"), Slips = { new Slip { Code = "volume-for-surface", Typed = () => $"{ends / 2 * th}", Help = "That is the volume. How many faces does the prism have?" }, new Slip { Code = "half-left-out", Typed = () => $"{2 * ends + sides}", Help = "The ends are triangles. Each has HALF of the area of a rectangle." }, new Slip { Code = "one-end-only", Typed = () => $"{ends / 2 + sides}", Help = "There is a triangle at both ends." }, new Slip { Code = "ends-left-out", Typed = () => $"{sides}", Help = "Those are the three rectangles. What about the two triangles?" } }, Working = () => new[] { $"Two triangles: `2 * 1/2 * {ta} * {tb} = {ends}`", $"Three rectangles: `{ta} * {th} + {tb} * {th} + {tc} * {th} = {sides}`", $"`{ends} + {sides} = {ends + sides}` cm²" }, Show = See("Open the prism: two triangles and three different rectangles.", new Solid { Kind = 1, A = 4, B = 3, C = 5, H = 6 }, 0)
            });
            int cm3 = q4.l * q4.b * q4.h; Questions.Add(new Question
            {
                Concept = "Capacity in litres", Marks = 2, Level = 2, Unit = "litres", Ask = $"A fish tank is {q4.l} cm long, {q4.b} cm wide and {q4.h} cm high. How many litres of water does the full tank hold?", Reply = Reply.Exact($"{cm3 / 1000}"), Slips = { new Slip { Code = "units-not-changed", Typed = () => $"{cm3}", Help = "That is the volume in cm³. How many cm³ are in one litre?" }, new Slip { Code = "wrong-unit-factor", Typed = () => $"{cm3 / 100}", Help = "1 litre is 1 000 cm³, and not 100 cm³." } }, Working = () => new[] { $"`V = {q4.l} * {q4.b} * {q4.h} = {Num(cm3)}` cm³", $"`{Num(cm3)}/1000 = {cm3 / 1000}` litres" }, Show = See("First the volume, layer by layer. Then change the unit.", new Solid { Kind = 0, A = 5, B = 3, H = 3 }, 1)
            });
            Questions.Add(new Question
            {
                Concept = "Name the solid of a net", Marks = 1, Level = 1, Ask = "A net has two equal triangles and three rectangles. Which solid can you fold from it?", Options = new[] { "A triangular prism", "A square pyramid", "A rectangular prism", "A triangular pyramid (tetrahedron)" }, Why = "The two triangles are the ends, and the three rectangles join their sides.", Slips = { new Slip { Option = 1, Code = "prism-and-pyramid", Help = "A pyramid has one base, and all its other faces are triangles." }, new Slip { Option = 2, Code = "faces-of-prism", Help = "A rectangular prism has six faces, and none of them is a triangle." }, new Slip { Option = 3, Code = "prism-and-pyramid", Help = "All four faces of that solid are triangles." } }, Show = See("Look at the net. What happens when it is folded?", new Solid { Kind = 1, A = 4, B = 3, C = 5, H = 6 }, 0.5)
            });
            Questions.Add(new Question
            {
                Concept = "Double all the sides", Marks = 1, Level = 3, Ask = "All the sides of a cube are doubled. What happens to its volume?", Options = new[] { "It becomes 8 times as large", "It becomes twice as large", "It becomes 4 times as large", "It becomes 6 times as large" }, Why = "`2s * 2s * 2s = 8s^3`. The surface area becomes 4 times as large.", Slips = { new Slip { Option = 1, Code = "double-length-double-volume", Help = "Try it: a cube with side 1 has a volume of 1. What is the volume of a cube with side 2?" }, new Slip { Option = 2, Code = "surface-for-volume", Help = "That is what happens to the surface area. The volume has three directions." }, new Slip { Option = 3, Code = "faces-for-volume", Help = "A cube has 6 faces. But how many small cubes fit into the large one?" } }
            });
        }
    }
}
