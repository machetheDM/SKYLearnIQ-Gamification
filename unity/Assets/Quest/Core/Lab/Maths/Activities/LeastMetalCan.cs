using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A can must hold a fixed volume. The learner changes its radius, unrolls the metal, and looks for the can with the smallest surface
    /// area. The second view shows the area against the radius. 1 cm is Cm in the scene.
    /// </summary>
    public class LeastMetalCan : MathsActivity
    {
        const double Cm = 0.36, UX = 1.1, UY = 0.62; static readonly int[] Volumes = { 200, 340, 500 }; const string Side = "9DB4C8", Lid = "F59E0B", InkL = "FBBF24", InkW = "7DB4FF";
        LabChoice can, view; LabSlider radius; bool unrolled, free, hide, box; double flat, tank = 4, x = 2; string key = "";
        Shape wall, lids, seam; Sign nameR, nameH, nameW; Plane plane; Curve curve; Outline tangent; Spot dot;

        public override string Id => "least-metal-can";
        public override string Title => "The can with the least metal";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "A factory in Durban makes closed cans. Each can must hold the same volume. Find the radius that needs the smallest area of metal.";
        public override string[] Method => new[]
        {
            "Choose the volume of the can. Change the radius `r`. The height changes too, because the volume must stay the same.",
            "Unroll the metal. The side becomes a rectangle. How long is it?",
            "Record the area for different values of `r`, until you know which can needs the least metal. Do this for two volumes.",
            "Look at the graph. How steep is it at the lowest point?"
        };
        public override string Model => "Real cans have thicker lids and edges that fold over, so a factory makes them a little higher than this answer.";
        public override string[] DataSheet => new[] { "Know these formulae for the exam. They are not given for prisms and cylinders:", "Cylinder: `V = pi r^2 h`, and closed, `S = 2pi r^2 + 2pi r h`", "Rectangular box: `V = lbh`. Add the areas of the sides for `S`" };

        int V => Volumes[can.Index]; double R => radius.Value; double H(double r) => V / (Math.PI * r * r); double S(double r) => 2 * Math.PI * r * r + 2 * V / r;

        protected override void Build()
        {
            Scene.Room = "CalculusWorkshop"; wall = Scene.Shape(Side); lids = Scene.Shape(Lid); seam = Scene.Shape("334155", 1, true); nameR = Scene.Label("", 0, 0, 0, 0.2, "B45309"); nameH = Scene.Label("", 0, 0, 0, 0.2, "1D4ED8"); nameW = Scene.Label("", 0, 0, 0); foreach (var s in new[] { nameR, nameH, nameW }) s.Pixels = 15;
            plane = new Plane(Scene, -0.8, 8, 0, 8, UX, UY, new V3(-4, 0.8, 0)) { StepX = 1, StepY = 1, NameX = "`r` (cm)", NameY = "`S` (cm²)", BoardAlpha = 0.95, TextY = v => Text.Num(v * 100) };
            curve = plane.Curve("2563EB", r => r < 0.2 ? double.NaN : S(r) / 100); curve.Pixels = 4; tangent = plane.Line("E11D48"); dot = plane.Spot("E11D48", 0, 0);
            can = Choice("can", "Volume of the can", Volumes.Select(v => $"{v} cm³").ToArray(), () => Message = $"The can must hold {V} cm³. Which radius needs the least metal?"); can.Index = 1; can.Visible = () => !free;
            radius = Slider("r", "Radius of the can, `r`", 1.5, 7, 0.1, 2, "cm", () => Message = "The volume stays the same, so the height changes too. Record the area of the metal."); radius.Visible = () => !free;
            view = Choice("view", "Look at", new[] { "The can", "The graph" }); view.Visible = () => !free;
            Button("roll", "", () => unrolled = !unrolled, true).Text = () => unrolled ? "Roll it up again" : "Unroll the metal"; Controls[Controls.Count - 1].Visible = () => view.Index == 0 && !box; Button("back", "Back to my cans", Ready).Visible = () => free;

            Formula = () => box ? "`V = x^2 h`" : hide ? "`S = 2pi r^2 + 2pi r h`" : $"`S = col({InkL} ; 2pi({Num(R)})^2) + col({InkW} ; 2pi({Num(R)})({Num(H(R), 1)})) = {Num(S(R), 1)}` cm²";
            Read("Volume", () => box ? $"{Text.Num(tank)} m³" : $"{V} cm³"); Read("Height", () => hide ? "?" : box ? $"{Text.Num(tank / (x * x))} m" : $"{Text.Num(H(R), 1)} cm"); Read("Area of metal", () => hide ? "?" : box ? $"{Text.Num(x * x + 4 * tank / x)} m²" : $"{Text.Num(S(R), 1)} cm²");
            Table.Columns = new[] { new Column("Volume", "cm³", 0), new Column("`r`", "cm", 1), new Column("Height `h`", "cm", 1), new Column("Area `S`", "cm²", 1) }; Table.Needed = 5; Table.MaxRows = 20;
            Ready(); Ask();
        }

        void Ready() { free = hide = box = unrolled = false; view.Index = 0; Message = "This can is high and thin. Is that a good way to save metal? Change the radius."; }

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null; var g = new Graph { Title = "Area against the radius", X = "radius r (cm)", Y = "area S (cm²)" }; string[] inks = { "059669", "2563EB", "DC2626" };
            for (int i = 0; i < 3; i++) { var p = Table.Rows.Where(r => (int)r[0].Number == Volumes[i]).Select(r => (r[1].Number, r[3].Number)).ToList(); if (p.Count > 0) g.Series.Add(new Series { Name = $"can of {Volumes[i]} cm³", Colour = inks[i], Points = p }); }
            return g;
        }

        protected override void Tick(double dt)
        {
            bool graph = view.Index == 1 && !box; flat = dt == 0 ? (unrolled ? 1 : 0) : Ease(flat, unrolled ? 1 : 0, 4, dt); if (flat > 0.997) flat = 1; if (flat < 0.003) flat = 0;
            plane.Frame(graph); curve.Visible = tangent.Visible = dot.Visible = graph; wall.Visible = lids.Visible = seam.Visible = !graph; nameR.Visible = nameH.Visible = nameW.Visible = !graph;
            if (graph)
            {
                double s = S(R), m = (4 * Math.PI * R - 2 * V / (R * R)) / 100, w = 1.1 / Math.Sqrt(1 + Math.Pow(m * UY / UX, 2)); dot.To(R, s / 100); tangent.To((R - w, s / 100 - w * m), (R + w, s / 100 + w * m)); plane.Scaled(1, V); plane.Fill(74, 66); return;
            }
            if (box) { Box(); return; }
            double r = R * Cm, h = H(R) * Cm, base0 = 2 * r * flat + 0.05; string id = $"{V} {R} {flat:0.000}"; double long_ = 2 * Math.PI * r;
            if (id != key)
            {
                // The side bends from a circle to a flat sheet, and the two lids turn up to stand above and below it.
                key = id; double bend = (1 - flat) / r; V3 P(double u, double y) { double a = (u - 0.5) * long_; return bend < 1e-6 ? new V3(a, y, 0) : new V3(Math.Sin(a * bend) / bend, y, (1 - Math.Cos(a * bend)) / bend); }
                wall.Sheet(72, 1, (u, v) => P(u, base0 + v * h)); seam.Tubes(new[] { 0.0, h }.Select(y => (IList<V3>)Enumerable.Range(0, 73).Select(i => P(i / 72.0, base0 + y)).ToList()).Concat(new[] { 0.0, 1.0 }.Select(u => (IList<V3>)new[] { P(u, base0), P(u, base0 + h) })), 0.025, 6);
                var at = new List<V3>(); var tri = new List<int>(); double lean = flat * Math.PI / 2;
                foreach (int k in new[] { -1, 1 })
                {   // Each lid is hinged at the front of the can.
                    double y = k < 0 ? base0 : base0 + h; int n = at.Count; at.Add(new V3(0, y + k * r * Math.Sin(lean), r * Math.Cos(lean))); for (int i = 0; i <= 48; i++) { double a = i * Math.PI / 24, d = r + r * Math.Sin(a); at.Add(new V3(r * Math.Cos(a), y + k * d * Math.Sin(lean), d * Math.Cos(lean))); if (i > 0) tri.AddRange(new[] { n, n + i, n + i + 1 }); }
                }
                lids.Set(at, tri);
            }
            nameR.Text = hide ? "`r`" : $"`r` = {Text.Num(R)} cm"; nameR.At = flat > 0.5 ? new V3(0, base0 + h + r, -0.1) : new V3(0, base0 + h + 0.12, r); nameH.Text = hide ? "`h`" : $"`h` = {Text.Num(H(R), 1)} cm"; nameH.At = new V3(-(flat > 0.5 ? long_ / 2 : r) - 0.45, base0 + h / 2, flat > 0.5 ? 0 : r);
            nameW.Visible = flat > 0.5; nameW.Text = hide ? "?" : $"`2pi r` = {Text.Num(2 * Math.PI * R, 1)} cm"; nameW.At = new V3(long_ * 0.33, base0 - 0.3, -0.1);
            double tall = h + 4 * r * flat, wide = 2 * r + (long_ - 2 * r) * flat; Scene.Look(0, tall / 2, flat > 0.5 ? 0 : r, (2.4 + Math.Max(tall * 1.3, wide * 1.05) * 1.85) * Scene.Back(), 14 * (1 - flat), 16 * (1 - flat) + 3);
        }

        /// <summary>An open water tank with a square floor, in metres.</summary>
        void Box()
        {
            double scale = 3.4 / Math.Max(x, tank / (x * x)), w = x * scale / 2, h = tank / (x * x) * scale, t = 0.05; string id = $"box {x} {tank}"; nameW.Visible = false;
            if (id != key)
            {
                key = id; wall.Boxes(new[] { (new V3(-w, 0, -w), new V3(w, t, w)), (new V3(-w, 0, -w), new V3(-w + t, h, w)), (new V3(w - t, 0, -w), new V3(w, h, w)), (new V3(-w, 0, w - t), new V3(w, h, w)), (new V3(-w, 0, -w), new V3(w, h, -w + t)) });
                seam.Edges(new[] { (new V3(-w, 0, -w), new V3(w, h, w)) }, 0.02);
            }
            lids.Visible = false; nameR.Text = hide ? "`x`" : $"`x` = {Text.Num(x)} m"; nameR.At = new V3(0, 0.02, -w - 0.3); nameH.Text = hide ? "`h`" : $"`h` = {Text.Num(tank / (x * x))} m"; nameH.At = new V3(-w - 0.4, h / 2, -w); Scene.Look(0, h / 2, 0, (3.4 + Math.Max(h, 2 * w) * 2.6) * Scene.Back(), 26, 26);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your cans first."; return null; }
            if (Table.Rows.Any(q => (int)q[0].Number == V && Math.Abs(q[1].Number - R) < 1e-6)) { Message = "This can is in the table already. Change the radius."; return null; }
            var before = Table.Rows.Where(q => (int)q[0].Number == V).ToArray(); double least = before.Length == 0 ? 0 : before.Min(q => q[3].Number);
            Message = before.Length == 0 ? "Recorded. Now try another radius for the same volume." : S(R) < least ? "Recorded. This can needs the least metal so far. Can you do better?" : "Recorded. You had a can with less metal."; return new Cell[] { V, R, H(R), S(R) };
        }

        Action Look(int which, double r, bool open, string say, bool blind = true, bool graph = false) => () => { free = true; box = false; hide = blind; can.Index = which; radius.Value = r; unrolled = open; view.Index = graph ? 1 : 0; Message = say; };
        Action Tank(double volume, double side, string say, bool blind = true) => () => { free = box = true; hide = blind; view.Index = 0; unrolled = false; tank = volume; x = side; Message = say; };

        void Ask()
        {
            int v = new[] { 250, 400, 440, 750, 800 }[Random.Next(5)]; double best = Math.Pow(v / (2 * Math.PI), 1 / 3.0);
            Questions.Add(new Question
            {
                Concept = "Height in terms of r", Marks = 2, Level = 2, Ask = $"A closed can must hold {v} cm³. Write its height `h` in terms of `r`.",
                Reply = Reply.Expression($"{v}/(pi r^2)"), Slips = { new Slip { Code = "radius-not-squared", Typed = () => $"{v}/(pi r)", Help = "The floor of the can is a circle. What is its area?" }, new Slip { Code = "used-side-area", Typed = () => $"{v}/(2pi r)", Help = "`2 pi r` is the length around the can. The volume is the area of the floor times the height." } },
                Working = () => new[] { $"`V = pi r^2 h = {v}`", $"`h = {v}/(pi r^2)`" }, Show = Look(1, 4, false, "This can holds 340 cm³, but the idea is the same. If r becomes larger, what must h do?")
            });
            Questions.Add(new Question
            {
                Concept = "Surface area in terms of r", Marks = 2, Level = 2, Ask = "Write the total surface area `S` of this closed can in terms of `r` only.",
                Reply = Reply.Expression($"2pi r^2 + {2 * v}/r"), Slips = { new Slip { Code = "one-lid", Typed = () => $"pi r^2 + {2 * v}/r", Help = "A closed can has a lid AND a floor." }, new Slip { Code = "no-lids", Typed = () => $"{2 * v}/r", Help = "That is only the side. Add the two circles." } },
                Working = () => new[] { "`S = 2pi r^2 + 2pi r h`", $"`S = 2pi r^2 + 2pi r * {v}/(pi r^2)`", $"`S = 2pi r^2 + {2 * v}/r`" }, Show = Look(1, 3, true, "The metal of a can: two circles and a rectangle. How long is the rectangle?")
            });
            Questions.Add(new Question
            {
                Concept = "The radius with the least metal", Marks = 4, Level = 3, Unit = "cm", Ask = "Calculate the value of `r` for which this can needs the least metal. Round your answer to TWO decimal places.",
                Reply = Reply.Rounded(best, 2), Slips = { new Slip { Code = "sign-of-power", Typed = () => Fixed(Math.Sqrt(2.0 * v / (4 * Math.PI)), 2), Help = $"After you multiply by `r^2` you get `r^3`, and not `r^2`. Use a cube root." }, new Slip { Code = "circles-derivative", Typed = () => Fixed(Math.Pow(2.0 * v / (2 * Math.PI), 1 / 3.0), 2), Help = "The derivative of `2 pi r^2` is `4 pi r`." } },
                Working = () => new[] { $"`S = 2pi r^2 + {2 * v}r^(-1)`", $"`(dS)/(dr) = 4pi r - {2 * v}/r^2 = 0`", $"`4pi r^3 = {2 * v}`", $"`r = root(3 ; {2 * v}/(4pi)) = {Fixed(best, 2)}` cm" },
                Show = Look(1, 2.5, false, "This is the graph of another can. How steep is it where the area is least?", true, true), Prove = Look(1, 3.8, false, "At the lowest point the tangent is level. For the can of 340 cm³ this is near r = 3,8 cm.", false, true)
            });
            Questions.Add(new Question
            {
                Concept = "The form of the best can", Marks = 1, Level = 3, Ask = "Look at the best cans in your table. What is true for the closed can with the least metal?",
                Options = new[] { "Its height is equal to its diameter", "Its height is equal to its radius", "It is as high and thin as possible", "It is as low and wide as possible" }, Why = "`4pi r = (2V)/r^2` gives `V = 2pi r^3`. But `V = pi r^2 h`, so `h = 2r`.",
                Slips = { new Slip { Option = 1, Code = "radius-for-diameter", Help = "Compare `h` with `r` in the best rows: how many times larger is it?" } }, Prove = Look(1, 3.8, false, "From the front, this can looks nearly like a square.", false)
            });
            var (cube, side) = new[] { (4, 2), (32, 4), (108, 6) }[Random.Next(3)]; int rand = 100 + 20 * Random.Next(8); int area = 3 * side * side; Question size;
            Questions.Add(size = new Question
            {
                Concept = "An open tank with a square floor", Marks = 4, Level = 3, Unit = "m", Ask = $"A water tank WITHOUT a lid has a square floor with sides of `x` metres. It must hold {cube} m³. Calculate the value of `x` for which the tank needs the least metal.",
                Reply = Reply.Exact(side), Slips = { new Slip { Code = "with-a-lid", Typed = () => Fixed(Math.Pow(cube, 1 / 3.0), 2), Help = "This tank has no lid. Count the floor only once." }, new Slip { Code = "area-for-side", Typed = () => $"{area}", Help = "That is the area of the metal. The question asks for `x`." } },
                Working = () => new[] { $"`h = {cube}/x^2`", $"`S = x^2 + 4xh = x^2 + {4 * cube}/x`", $"`(dS)/(dx) = 2x - {4 * cube}/x^2 = 0`", $"`x^3 = {2 * cube}`, so `x = {side}` m" },
                Show = Tank(cube, side * 0.7, "One floor and four sides. The volume gives you h in terms of x."), Prove = Tank(cube, side, "The best open tank is half as high as it is wide.", false)
            });
            Questions.Add(new Question
            {
                Concept = "The cost of the metal", Marks = 2, Level = 2, Ask = $"The metal costs {Rand(rand)} per square metre. Calculate the lowest cost of the metal for this open tank.",
                Reply = Reply.Money(area * rand), Follow = () => size.Closed && size.Got == 0 && size.TypedValue > 0 ? Reply.Money((size.TypedValue * size.TypedValue + 4.0 * cube / size.TypedValue) * rand) : null,
                Slips = { new Slip { Code = "floor-only", Typed = () => $"R{side * side * rand}", Help = "That pays only for the floor. Add the four sides." }, new Slip { Code = "with-a-lid", Typed = () => $"R{(area + side * side) * rand}", Help = "The tank has no lid." } },
                Working = () => new[] { $"`S = ({side})^2 + {4 * cube}/{side} = {area}` m²", $"Cost: `{area} * {rand} = {Num(area * rand)}`, so {Rand(area * rand)}" }
            });
        }
    }
}
