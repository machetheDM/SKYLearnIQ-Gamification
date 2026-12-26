using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// A sheep farm in the form of a triangle: a length, a gate on a fence, inclinations, a pipe through a midpoint, a share of the
    /// area, and a windpump that is equally far from the corners. The map lies on the ground, 1 unit is 1 km.
    /// </summary>
    public class TriangleFarm : MathsProblem
    {
        const string Ink = "0F172A", Wire = "7C4A21", Side = "BE123C", Pipe = "1D4ED8", Gate = "7C3AED", Water = "047857", Arc = "B91C1C";
        int ax, ay, bx, by, cx, cy, parts, part;             // BC is cut into equal parts, and the gate G stands after some of them
        int Gx => bx + (cx - bx) / parts * part; int Gy => by + (cy - by) / parts * part;
        Fraction Mbc => new Fraction(cy - by, cx - bx); Fraction Mab => new Fraction(by - ay, bx - ax);
        Fraction Mx => new Fraction(ax + cx, 2); Fraction My => new Fraction(ay + cy, 2); Fraction Cp => My - Mbc * Mx;                   // M is the midpoint of AC
        long AB2 => (long)(ax - bx) * (ax - bx) + (ay - by) * (ay - by);
        double Theta => Inclination(cx - bx, cy - by); double Alpha => Inclination(ax - bx, ay - by); double Angle => AngleAt(bx, by, ax, ay, cx, cy);
        Fraction Wx, Wy;                                                                                                                 // the point that is equally far from A, B and C

        Plane plane; Outline land, share, ab, bc, pipe, legs, longer, arc, arc2, height, square, equal1, equal2, ring; readonly Outline[] rays = new Outline[4]; Spot a, b, c, g, m, w, n; Name theta, alpha, dx, dy; LabChoice view; readonly Prop[] sheep = new Prop[3]; Prop pump; Question gate;

        public override string Id => "exam-analytical-triangle-farm";
        public override string Title => "The three-cornered farm";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "A sheep farm is a triangle on a map. Work with its fences: a length, a gradient, two angles, a pipe through a midpoint, a share of the land, and the best place for a windpump.";
        public override string[] Problem => new[]
        {
            $"A sheep farm near Graaff-Reinet has three straight fences. On a map, where 1 unit is 1 km, its corners are `A{Point(ax, ay)}`, `B{Point(bx, by)}` and `C{Point(cx, cy)}`.",
            $"There is a gate at `G(k ; {Gy})` in the fence BC. The angle of inclination of BC is `theta`.",
            "M is the midpoint of the fence AC. A straight water pipe starts at M, runs parallel to BC, and ends at N on the fence AB."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 3", "NSC May/June 2024 P2, question 3", "NSC November 2023 P2, question 3", "NSC November 2022 P2, question 3" };
        public override string Model => "The veld is flat. The fences, the gate, the sheep and the windpump are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`", "`m = tan theta`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalKaroo";
            plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            land = plane.Polygon(Wire, "86A84E", (ax, ay), (bx, by), (cx, cy)); land.Pixels = 0; land.Alpha = 0.32; share = plane.Polygon(Gate, "8B5CF6", (ax, ay), (bx, by), (Gx, Gy)); share.Pixels = 2; share.Alpha = 0.4;
            ab = plane.Line(Side, (ax, ay), (bx, by)); bc = plane.Line(Side, (bx, by), (cx, cy)); ab.Pixels = bc.Pixels = 5; longer = plane.Line(Side, Across(plane, bx, by, cx - bx, cy - by)); longer.Dashed = true; longer.Pixels = 2.5;
            pipe = plane.Line(Pipe, (Mx.Value, My.Value), ((ax + bx) / 2.0, (ay + by) / 2.0)); pipe.Pixels = 5; legs = plane.Line("334155", (ax, ay), (bx, ay), (bx, by)); legs.Dashed = true; height = plane.Line(Gate); height.Dashed = true; square = plane.Line(Gate); square.Pixels = 2;
            arc = plane.Line(Arc); arc2 = plane.Line(Gate); arc.Pixels = arc2.Pixels = 2.5; equal1 = plane.Line(Water, Halfway(ax, ay, bx, by)); equal2 = plane.Line(Water, Halfway(bx, by, cx, cy)); equal1.Dashed = equal2.Dashed = true; ring = plane.Circle(Water, Wx.Value, Wy.Value, Far(Wx.Value, Wy.Value, ax, ay)); ring.Pixels = 2.5;
            for (int i = 0; i < rays.Length; i++) { rays[i] = plane.Line(Gate); rays[i].Pixels = 2; if (i + 1 < parts) rays[i].To((ax, ay), (bx + (cx - bx) / parts * (i + 1), by + (cy - by) / parts * (i + 1))); }
            double mx = (ax + bx + cx) / 3.0, my = (ay + by + cy) / 3.0; double Out(double x, double y) => Math.Atan2(y - my, x - mx) * 180 / Math.PI;
            Spot Corner(string name, int x, int y) => plane.Spot(Ink, x, y, $"`{name}{Point(x, y)}`", Out(x, y));
            a = Corner("A", ax, ay); b = Corner("B", bx, by); c = Corner("C", cx, cy); g = plane.Spot(Gate, Gx, Gy, "G", Out(Gx, Gy)); m = plane.Spot(Pipe, Mx.Value, My.Value, "M", Out(Mx.Value, My.Value)); n = plane.Spot(Pipe, (ax + bx) / 2.0, (ay + by) / 2.0, "N", Out((ax + bx) / 2.0, (ay + by) / 2.0)); w = plane.Spot(Water, Wx.Value, Wy.Value, "W", 0);
            theta = plane.Name("`theta`", 0, 0, 40, Arc); alpha = plane.Name("", 0, 0, 0, Gate); theta.Pixels = alpha.Pixels = 17; theta.Fixed = alpha.Fixed = true; dx = plane.Name("", (ax + bx) / 2.0, ay, ay > by ? 90 : 270, "334155"); dy = plane.Name("", bx, (ay + by) / 2.0, bx < ax ? 180 : 0, "334155"); dx.Text = $"{Math.Abs(ax - bx)}"; dy.Text = $"{Math.Abs(ay - by)}";

            Fence(ax, ay, bx, by, 0, 0); Fence(ax, ay, cx, cy, 0, 0); Fence(bx, by, Gx, Gy, 0, 0.3); Fence(Gx, Gy, cx, cy, 0.3, 0);
            foreach (var (x, y) in new[] { (ax, ay), (bx, by), (cx, cy) }) Scene.Add("AnalyticalPost", x, 0, y);
            Scene.Add("AnalyticalGate", Gx, 0, Gy).Turn = new V3(0, -Math.Atan2(cy - by, cx - bx) * 180 / Math.PI, 0);
            for (int i = 0; i < 3; i++) { double p = i == 0 ? 0.62 : 0.2, q = i == 1 ? 0.6 : 0.19, r = 1 - p - q; sheep[i] = Scene.Add("AnalyticalSheep", p * ax + q * bx + r * cx, 0, p * ay + q * by + r * cy); sheep[i].Turn = new V3(0, 40 + 130 * i, 0); sheep[i].Scale = 1.1; }
            pump = Scene.Add("AnalyticalWindpump", Wx.Value, 0, Wy.Value);

            view = Choice("view", "Look from", new[] { "The hill", "Straight above" });
            Ask();
            Formula = () => $"`M` is the midpoint of `AC`,{Apart}`MN || BC`";
            Hide(); Message = "Drag to look around. The gate is at G, and the blue line is the water pipe.";
        }

        void Fence(double x0, double y0, double x1, double y1, double skip0, double skip1)
        {
            double l = Far(x0, y0, x1, y1), u = (x1 - x0) / l, v = (y1 - y0) / l; var f = Scene.Add("AnalyticalFence", x0 + u * skip0, 0, y0 + v * skip0);
            f.Turn = new V3(0, -Math.Atan2(v, u) * 180 / Math.PI, 0); f["Rails"].Scale = new V3(l - skip0 - skip1, 1, 1);
        }

        static double AngleAt(double x, double y, double x1, double y1, double x2, double y2) => Math.Atan2(Math.Abs((x1 - x) * (y2 - y) - (x2 - x) * (y1 - y)), (x1 - x) * (x2 - x) + (y1 - y) * (y2 - y)) * 180 / Math.PI;
        /// <summary>The line of all the points that are equally far from two corners.</summary>
        (double x, double y)[] Halfway(double x0, double y0, double x1, double y1) => Across(plane, (x0 + x1) / 2, (y0 + y1) / 2, y1 - y0, x0 - x1);

        void Choose()
        {
            do
            {
                ax = Random.Next(-7, 8); ay = Random.Next(-4, 6); bx = Random.Next(-7, 8); by = Random.Next(-4, 6); parts = Random.Next(3, 6); part = Random.Next(1, parts);
                int u = Random.Next(-3, 4), v = Random.Next(-3, 4); cx = bx + parts * u; cy = by + parts * v;
            } while (!Fits());
        }

        /// <summary>No angle is 90° or more, W has whole or half coordinates, and the answers stay short.</summary>
        bool Fits()
        {
            if (cx < -7 || cx > 7 || cy < -4 || cy > 5 || cx == bx || cy == by || ax == bx || ay == by || ax == cx || 2 * part == parts || Gx == 0) return false;
            double at = Angle, two = AngleAt(ax, ay, bx, by, cx, cy); if (at < 38 || at > 82 || two < 38 || two > 82 || at + two < 98 || at + two > 142) return false;
            var (outside, inside) = Surd(AB2); if (outside == 1 || inside == 1 || Mbc.Low > 3 || Mbc == Mab || Cp.Low > 2) return false;
            // 2(bx - ax)x + 2(by - ay)y = b² - a², and the same for B and C
            long p = 2 * (bx - ax), q = 2 * (by - ay), r = bx * bx + by * by - ax * ax - ay * ay, s = 2 * (cx - bx), t = 2 * (cy - by), z = cx * cx + cy * cy - bx * bx - by * by, d = p * t - q * s;
            Wx = new Fraction(r * t - q * z, d); Wy = new Fraction(p * z - r * s, d); double far = Far(Wx.Value, Wy.Value, ax, ay);
            if (Wx.Low > 2 || Wy.Low > 2 || Wx.Value - far < -9 || Wx.Value + far > 9 || Wy.Value - far < -6 || Wy.Value + far > 7.5) return false;
            // The angle at B is the same when the two inclinations are rounded first, as the marking guidelines do.
            double diff = Math.Abs(Theta - Alpha), rounded = Math.Abs(Math.Round(Theta, 1) - Math.Round(Alpha, 1)); if (Math.Abs(Math.Round(diff, 1) - rounded) > 1e-6) return false;
            double foot = ((ax - bx) * (cx - bx) + (ay - by) * (cy - by)) / Math.Pow(Far(bx, by, cx, cy), 2); if (Far(Gx, Gy, bx + foot * (cx - bx), by + foot * (cy - by)) < 0.8) return false;      // the height from A does not fall on AG
            return Far(Gx, Gy, bx, by) > 1.4 && Far(Gx, Gy, cx, cy) > 1.4 && Far(ax, ay, bx, by) > 3 && Far(ax, ay, cx, cy) > 3;
        }

        void Hide()
        {
            foreach (var o in new Drawn[] { share, ab, bc, longer, legs, height, square, arc, arc2, equal1, equal2, ring, w }.Concat(rays)) o.Visible = false; foreach (var o in new[] { theta, alpha, dx, dy, w.Name }) o.Visible = false;
            pump.Visible = false; g.Name.Visible = true; foreach (var s in sheep) s.Visible = true; plane.Grid = false; pipe.Visible = m.Visible = n.Visible = m.Name.Visible = n.Name.Visible = true; m.Name.Text = "M"; g.Name.Text = gate.Closed ? $"`G({Gx} ; {Gy})`" : $"`G(k ; {Gy})`";
        }
        Action Look(string say, Action also = null, bool grid = false) => () => { Hide(); view.Index = 1; plane.Grid = grid; also?.Invoke(); Message = say; };
        void NoPipe() { pipe.Visible = m.Visible = n.Visible = m.Name.Visible = n.Name.Visible = false; }
        void NoSheep() { foreach (var s in sheep) s.Visible = false; }

        protected override void Pose(double dt)
        {
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 50; Scene.Yaw = 8; Scene.Distance *= 1.05; Scene.Target += new V3(0, 0, -0.5); }
            pump["Wheel"].Turn = new V3(0, 0, (Clock += dt) * 60 % 360);
        }
        double Clock;

        /// <summary>The angle of inclination of BC, at the place where the line crosses the x-axis, or at B.</summary>
        void ShowTheta()
        {
            double x = (bx - by / Mbc.Value), y = 0; if (!plane.Inside(x, 0) || x > 6.4) { x = by < cy ? bx : cx; y = Math.Min(by, cy); }
            arc.Points = Plane.Round(x, y, 1, 0, Theta).Concat(new[] { (x, y), (x + 1.5, y) }).ToArray(); double half = Theta * Math.PI / 360; theta.To(x + Math.Cos(half), y + Math.Sin(half)); theta.Side = Theta / 2; arc.Visible = theta.Visible = longer.Visible = bc.Visible = true; g.Name.Visible = false; NoPipe(); NoSheep();
        }
        void ShowAngle(bool both)
        {
            double one = Math.Atan2(ay - by, ax - bx) * 180 / Math.PI, two = Math.Atan2(cy - by, cx - bx) * 180 / Math.PI; if (two - one > 180) two -= 360; if (one - two > 180) one -= 360; double low = Math.Min(one, two), high = Math.Max(one, two);
            arc2.Points = Plane.Round(bx, by, 1.1, low, high); alpha.Text = both ? $"{Fixed(Angle, 1)}°" : "?"; double half = (low + high) * Math.PI / 360; alpha.To(bx + 1.1 * Math.Cos(half), by + 1.1 * Math.Sin(half)); alpha.Side = (low + high) / 2; arc2.Visible = alpha.Visible = ab.Visible = bc.Visible = true; g.Name.Visible = false; NoPipe(); NoSheep();
        }
        void Height()
        {
            double l = (cx - bx) * (cx - bx) + (cy - by) * (cy - by), t = ((ax - bx) * (cx - bx) + (ay - by) * (cy - by)) / l, x = bx + t * (cx - bx), y = by + t * (cy - by); height.To((ax, ay), (x, y)); square.To(AnalyticalTools.Corner(x, y, ax - x, ay - y, cx - bx, cy - by, 0.35)); height.Visible = square.Visible = share.Visible = true; NoPipe(); NoSheep();
        }

        void Ask()
        {
            string line = Line(Mbc, Cp); var area = new Fraction(part, parts); string Diff(int p, int q) => $"({p} - {Sub(q)})";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Length of a side", Marks = 2, Level = 1, Unit = "km", Ask = "Calculate the length of the fence AB. Leave your answer in simplest surd form.", Reply = Reply.Exact(Root(AB2), simplest: true),
                Working = () => new[] { $"`AB = sqrt({Diff(bx, ax)}^2 + {Diff(by, ay)}^2)`", $"`AB = sqrt({AB2}) = {Root(AB2)}`" },
                Show = Look("How far do you go left or right from A to B, and how far up or down?", () => ab.Visible = true), Prove = Look($"AB is the longest side of a triangle with a right angle. Its other sides are {Math.Abs(ax - bx)} and {Math.Abs(ay - by)}.", () => { ab.Visible = legs.Visible = dx.Visible = dy.Visible = true; NoPipe(); }, true)
            }.Known("added-the-sides", $"{Math.Abs(ax - bx) + Math.Abs(ay - by)}", "Square the two differences before you add them. Then take the root.").Known("no-root", $"{AB2}", "That is `AB^2`. Now take the root.")
             .Known("signs-in-distance", $"sqrt({(ax + bx) * (ax + bx) + (ay + by) * (ay + by)})", "Subtract the coordinates. When you subtract a negative number, use brackets."));

            Questions.Add(gate = new Question
            {
                Number = "1.2", Concept = "Point on a line", Marks = 3, Level = 2, Ask = $"The gate `G(k ; {Gy})` lies on BC. Calculate the value of `k`.", Reply = Reply.Exact($"{Gx}"),
                Working = () => new[] { $"`m_BC = ({cy} - {Sub(by)})/({cx} - {Sub(bx)}) = {Mbc}`", $"`m_BG = ({Gy} - {Sub(by)})/(k - {Sub(bx)}) = {Mbc}` (B, G and C lie on one line)", $"`k = {Gx}`" },
                Show = Look("B, G and C lie on one straight line. What is the same for BG and BC?", () => bc.Visible = true), Prove = Look("The gradient from B to G is the same as the gradient from B to C.", () => bc.Visible = true, true)
            }.Known("gradient-upside-down", $"{bx + (Gy - by) * Mbc}", "The gradient is the change in `y` divided by the change in `x`.").Known("midpoint-for-k", $"{new Fraction(bx + cx, 2)}", "Nobody said that G is the midpoint of BC. Use the gradient.")
             .Known("sign-of-k", $"{2 * bx - Gx}", "Check the signs when you solve for `k`.").Known("sign-of-k-2", $"{-Gx}", "Check the signs when you solve for `k`."));

            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Inclination of a side", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `theta`, the angle of inclination of BC. Round your answer to ONE decimal place.", Reply = Reply.Rounded(Theta, 1),
                Working = () => Mbc.Top < 0 ? new[] { $"`tan theta = m_BC = {Mbc}`", $"`theta = 180° - {Fixed(180 - Theta, 1)}° = {Fixed(Theta, 1)}°`" } : new[] { $"`tan theta = m_BC = {Mbc}`", $"`theta = {Fixed(Theta, 1)}°`" },
                Show = Look("`theta` starts at the positive x-axis and turns to the left until it reaches the line BC.", ShowTheta), Prove = Look("The red arc is the angle of inclination of BC.", ShowTheta)
            }.Known("inclination-quadrant", Fixed(Mbc.Top < 0 ? Theta - 180 : 180 - Theta, 1), "The angle is measured from the positive `x`-axis, turning to the left, from 0° to 180°.").Known("reference-angle", Fixed(180 - Theta, 1), "Does the line go up or down from left to right? If it goes down, `theta` is larger than 90°.")
             .Known("gradient-upside-down", Fixed(Mbc.Top < 0 ? 270 - Theta : 90 - Theta, 1), "The gradient is the change in `y` divided by the change in `x`."));
            var theta0 = Questions[Questions.Count - 1];

            bool turn = Math.Abs(Angle - Math.Abs(Theta - Alpha)) > 0.01; double top = Math.Max(Theta, Alpha), low = Math.Min(Theta, Alpha); Question at = null;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Parallel line through a midpoint", Marks = 4, Level = 2, Ask = "Determine the equation of the pipe MN in the form `y = mx + c`.", Reply = Reply.Equation(line, "y"),
                Working = () => new[] { $"`M(({ax} + {Sub(cx)})/2 ; ({ay} + {Sub(cy)})/2) = M{Point(Mx, My)}`", $"`m_MN = m_BC = {Mbc}` (`MN || BC`)", $"`{My} = {Sub(Mbc)} * {Sub(Mx)} + c`, so `c = {Cp}`", $"`{line}`" },
                Show = Look("Which two facts give you the line: a point on it, and its gradient?", () => bc.Visible = true), Prove = Look($"The pipe starts at `M{Point(Mx, My)}` and has the same gradient as BC.", () => { bc.Visible = true; m.Name.Text = $"`M{Point(Mx, My)}`"; }, true)
            }.Known("perpendicular-gradient", Line(-1 / Mbc, My + 1 / Mbc * Mx), "That line is perpendicular to BC. Parallel lines have the same gradient.").Known("sign-of-c", Line(Mbc, -Cp), "The gradient is right. Substitute M again to find `c`.")
             .Known("through-corner", Line(Mbc, ay - Mbc * ax), "That line is parallel to BC, but it goes through A. The pipe goes through M.").Known("line-bc", Line(Mbc, by - Mbc * bx), "That is the line BC. The pipe goes through M."));

            Questions.Add(at = new Question
            {
                Number = "1.5", Concept = "Angle of a triangle", Marks = 4, Level = 3, Unit = "°", Ask = "Calculate the size of `A hat(B) C`. Round your answer to ONE decimal place.", Reply = Reply.Rounded(Angle, 1),
                Working = () => new[] { $"`m_AB = ({ay} - {Sub(by)})/({ax} - {Sub(bx)}) = {Mab}`", $"The angle of inclination of AB is {Fixed(Alpha, 1)}°.", $"The angle between the lines is `{Fixed(top, 1)}° - {Fixed(low, 1)}° = {Fixed(top - low, 1)}°`", turn ? $"`A hat(B) C = 180° - {Fixed(top - low, 1)}° = {Fixed(Angle, 1)}°` (`∠`s on a str line)" : $"`A hat(B) C = {Fixed(Angle, 1)}°`" },
                Show = Look("Find the inclination of AB too. Then make a sketch of the two lines at B.", () => ShowAngle(false)), Prove = Look("This is the angle inside the farm, at the corner B.", () => ShowAngle(true)),
                Follow = () => { if (!theta0.Closed || theta0.Got == theta0.Marks) return null; double t = theta0.TypedValue, x = at.TypedValue, want = Math.Abs(t - Alpha); if (!(t > 0 && t < 180 && x > 0 && x < 180)) return null; return Math.Abs(x - (turn ? 180 - want : want)) < 0.11 ? Reply.Rounded(x, 1) : null; }
            }.Known("other-angle", Fixed(180 - Angle, 1), "The two lines make two different angles. Look at the sketch: which one lies inside the triangle?").Known("inclination-of-ab", Fixed(Alpha, 1), "That is the angle of inclination of AB. You need the angle between AB and BC.")
             .Known("added-inclinations", Fixed(Alpha + Theta, 1), "Both angles start at the positive `x`-axis. Must you add or subtract them?"));

            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Ratio of areas", Marks = 3, Level = 3, Ask = "The farmer puts up a new fence from A to G. Calculate `(\"Area of \" tri ABG)/(\"Area of \" tri ABC)`. Give a fraction in its simplest form.", Reply = Reply.Exact(area, simplest: true),
                Working = () => new[] { "The two triangles have the same height from A, so the ratio of their areas is `BG/BC`.", $"`BG/BC = ({Gx} - {Sub(bx)})/({cx} - {Sub(bx)})`", $"The ratio is `{area}`." },
                Follow = () => { if (!gate.Closed || gate.Got == gate.Marks || double.IsNaN(gate.TypedValue)) return null; double k = gate.TypedValue; if (Math.Abs(k - Math.Round(k)) > 1e-9) return null; var f = new Fraction((long)Math.Round(k) - bx, cx - bx); return f.Value > 0 && f.Value < 1 ? Reply.Exact(f, simplest: true) : null; },
                Show = Look("The purple triangle and the whole farm have the same height from A. Compare their bases.", Height), Prove = Look($"The lines from A cut the farm into {parts} triangles with equal areas. The purple part has {part} of them.", () => { Height(); height.Visible = square.Visible = false; foreach (var r in rays) r.Visible = r.Points.Length > 0; })
            }.Known("part-to-part", $"{new Fraction(part, parts - part)}", "That is `BG/GC`. Compare the triangle with the whole farm.").Known("other-part", $"{new Fraction(parts - part, parts)}", "That is the share of triangle AGC.").Known("squared-the-ratio", $"{area * area}", "You square the ratio only for similar triangles. These two have the same height, but different shapes."));

            var (e1, f1) = Even(ax, ay, bx, by); var (e2, f2) = Even(bx, by, cx, cy);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Equally far from three points", Marks = 5, Level = 4, Ask = "A windpump will stand at W, which is equally far from A, B and C. Calculate the coordinates of W.", Reply = Reply.Point(Wx, Wy),
                Working = () => new[] { "Let W be `(x ; y)`. Then `WA^2 = WB^2` and `WB^2 = WC^2`.", $"`{Shifted("x", ax)} + {Shifted("y", ay)} = {Shifted("x", bx)} + {Shifted("y", by)}`", $"This becomes `{e1} = {f1}`.", $"In the same way `WB^2 = WC^2` becomes `{e2} = {f2}`.", $"Solve the two equations together: `W{Point(Wx, Wy)}`" },
                Show = Look("Every point on the green line is equally far from A and B. Where must W be to be equally far from C too?", () => { equal1.Visible = true; NoPipe(); NoSheep(); }), Prove = Look("W is where the two green lines cross. A circle around W goes through all three corners.", () => { equal1.Visible = equal2.Visible = ring.Visible = w.Visible = w.Name.Visible = pump.Visible = true; w.Name.Text = $"`W{Point(Wx, Wy)}`"; g.Name.Visible = false; NoPipe(); NoSheep(); }, true)
            }.Known("centroid", Point(new Fraction(ax + bx + cx, 3), new Fraction(ay + by + cy, 3)), "That is the average of the corners. It is not equally far from them. Use `WA^2 = WB^2`.").Known("midpoint-only", Point(new Fraction(ax + bx, 2), new Fraction(ay + by, 2)), "That point is equally far from A and B, but not from C.")
             .Known("midpoint-only", Point(new Fraction(bx + cx, 2), new Fraction(by + cy, 2)), "That point is equally far from B and C, but not from A.").Known("midpoint-only", Point(Mx, My), "That point is equally far from A and C, but not from B.").Known("swapped", Point(Wy, Wx), "Write the `x`-coordinate first."));
        }

        static string Shifted(string x, int by) => by == 0 ? $"{x}^2" : $"({Shift(x, by)})^2";
        /// <summary>The points that are equally far from two corners: 2x - 3y = 4, as short as possible.</summary>
        static (string left, string right) Even(int x0, int y0, int x1, int y1)
        {
            long p = 2 * (x1 - x0), q = 2 * (y1 - y0), r = x1 * x1 + y1 * y1 - x0 * x0 - y0 * y0, d = Gcd(Gcd(p, q), r == 0 ? p : r); if (p < 0) d = -d;
            return (Sum((p / d, "x"), (q / d, "y")), $"{r / d}");
        }
    }
}
