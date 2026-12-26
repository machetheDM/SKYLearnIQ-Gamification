using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// An investigation: twelve matches make shapes with the same perimeter. The cosine rule says which three sides close and what
    /// kind of triangle they make, and the area rule compares the areas. 1 unit is the length of one match.
    /// </summary>
    public class TwelveMatches : MathsActivity
    {
        const string Inside = "FBBF24", Chalk = "FFFFFF", Gap = "F87171", Amber = "B45309"; const int All = 12, Most = 24;
        /// <summary>What lies on the table. Sides is the number of matches of each side, or null for a plain drawing.</summary>
        class Figure { public (double x, double y)[] Corners = new (double, double)[0]; public int[] Sides; public bool Closed = true; public int Left; public double X0, X1, Y0, Y1; }
        class Match { public Prop Prop; public double X, Y, Way, ToX, ToY, ToWay; public bool Placed; }

        int task, side1 = 7, side2 = 3, push = 40, count = 5; string shown = "", key = ""; bool answer; int[] own = { 3, 4, 5 }; int polygon = 8; bool area; double wide1 = 5, wide2 = 8, bend = 50;
        Plane table; Outline shape, second, triangle, cut, circle, arc, arc2, gap, square; readonly Match[] matches = new Match[Most]; Prop box; readonly Name[] corner = new Name[4]; readonly Name[] side = new Name[4]; Name angle, angle2, middle, foot, apart; Handle grip;
        LabChoice guess; LabSlider one, two, lean, number; Figure now = new Figure(); double[] window; string sum = "";

        public override string Id => "twelve-matches";
        public override string Title => "Investigation: twelve matches";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Every shape here uses twelve matches, so every shape has the same perimeter. Investigate which shape has the largest area. Use the cosine rule and the area rule.";
        public override string[] Method => new[]
        {
            "Guess first: which shape will have the largest area?",
            "Task 1. Make triangles. Choose two sides; the third side gets the other matches. Some sides don't close. What does the cosine rule say then? Record the three different triangles.",
            "Task 2. Make a shape with four equal sides and push it over. Record it when its area is as large as possible.",
            "Task 3. Use more than four equal sides. Record the two shapes that use all twelve matches.",
            "Compare the areas in your table. Make a conjecture: a rule that you think is always true. Then prove a formula in the last question."
        };
        public override string Model => "Real matches are thick, so the ends of two matches can't be at the same point. Here the length of a side is its number of matches. One square unit is a square with sides of one match.";
        public override string[] DataSheet => new[] { "In any `tri ABC`: `a/(sin A) = b/(sin B) = c/(sin C)`", "`a^2 = b^2 + c^2 - 2bc cos A`", "Area of `tri ABC = 1/2 ab sin C`" };

        // ---- triangles. c is the longest side, and C lies opposite it.
        /// <summary>The sides a, b and c. The first two keep the order of the sliders.</summary>
        static int[] Sorted(int p, int q, int r) { var s = new List<int> { p, q, r }; int most = s.Max(); s.RemoveAt(s.LastIndexOf(most)); s.Add(most); return s.ToArray(); }
        static double CosC(int[] s) => (s[0] * s[0] + s[1] * s[1] - s[2] * s[2]) / (2.0 * s[0] * s[1]);
        static double Degrees(double cos) => Math.Acos(Math.Max(-1, Math.Min(1, cos))) * 180 / Math.PI;
        static double AreaOf(int[] s) => 0.5 * s[0] * s[1] * Math.Sqrt(Math.Max(0, 1 - CosC(s) * CosC(s)));
        static string KindOf(double cos) => Math.Abs(cos) < 1e-9 ? "right-angled" : cos > 0 ? "acute-angled" : "obtuse-angled";
        int[] Three => Sorted(side1, side2, All - side1 - side2);
        static bool Closes(int[] s) => s[0] + s[1] > s[2];

        // ---- shapes with equal sides
        int Each => All / count; int Over => All % count;
        static double Radius(int n, double s) => s / (2 * Sin(180.0 / n));
        static double AreaOf(int n, double s) => n * 0.5 * Radius(n, s) * Radius(n, s) * Sin(360.0 / n);
        static readonly string[] Names = { "", "", "", "triangle", "square", "pentagon", "hexagon", "heptagon", "octagon", "nonagon", "decagon", "shape with 11 sides", "shape with 12 sides" };
        bool Asking => shown != "";

        protected override void Build()
        {
            Scene.Room = "TrigonometryTable"; table = new Plane(Scene, -4, 4, -1, 4, ground: true); table.Show(false, null);
            shape = table.Polygon(Chalk, Inside); shape.Pixels = 0; shape.Alpha = 0.4; second = table.Polygon(Gap, null); second.Dashed = true; triangle = table.Polygon(Chalk, "F59E0B"); triangle.Pixels = 2; triangle.Alpha = 0.6; circle = table.Circle("7DB4FF", 0, 0, 1);
            cut = table.Line(Chalk); cut.Dashed = true; cut.Pixels = 2; square = table.Line(Chalk); square.Pixels = 1.5; arc = table.Line(Chalk); arc2 = table.Line(Gap); arc.Pixels = arc2.Pixels = 2.5; gap = table.Line(Gap); gap.Dashed = true; gap.Pixels = 4;
            for (int i = 0; i < Most; i++) matches[i] = new Match { Prop = Scene.Add("TrigonometryMatch") }; box = Scene.Add("TrigonometryMatchbox"); box.Turn = new V3(0, -14, 0);
            for (int i = 0; i < 4; i++) { corner[i] = table.Name("", 0, 0); side[i] = table.Name("", 0, 0, 0, Amber); } angle = table.Name("", 0, 0, 0, "047857"); angle2 = table.Name("", 0, 0, 0, Red); middle = table.Name("", 0, 0, 90); foot = table.Name("", 0, 0, 270); apart = table.Name("", 0, 0, 90, Red);
            grip = table.Grip("push", "The corner that you push", 0, 0, (x, y) => { if (task == 1 && !Asking) lean.Set(Turn(x, y) > 270 ? 10 : Turn(x, y)); }, 0); grip.Visible = false;

            var start = new[] { (7, 3), (3, 8), (2, 7), (4, 1), (8, 2), (1, 9) }[Random.Next(6)]; (side1, side2) = start; push = 5 * Random.Next(5, 11);
            guess = Choice("guess", "My guess: the largest area", new[] { "a triangle", "a square", "a hexagon (6 sides)", "a shape with 12 sides" }, () => Message = "You guessed " + guess.Picked + ". " + Say(0)); guess.Index = -1; guess.Visible = () => !Asking && task == 0 && Table.Rows.Count == 0;
            one = Slider("one", "First side", 1, 10, 1, side1, "", () => { side1 = (int)one.Value; if (side1 + side2 > 11) two.Set(11 - side1); }); two = Slider("two", "Second side", 1, 10, 1, side2, "", () => { side2 = (int)two.Value; if (side1 + side2 > 11) one.Set(11 - side2); });
            foreach (var s in new[] { one, two }) { s.Format = v => v == 1 ? "1 match" : $"{Num(v)} matches"; s.Visible = () => !Asking && task == 0; }
            lean = Slider("lean", "Push the shape: `theta`", 10, 170, 5, push, "", () => push = (int)lean.Value); lean.Format = v => Num(v) + "°"; lean.Visible = () => !Asking && task == 1;
            number = Slider("number", "Number of equal sides", 3, 12, 1, count, "", () => { count = (int)number.Value; if (!Asking && Table.Rows.Count < 6) Message = Over > 0 ? $"{Each} for each side, and {(Over == 1 ? "1 match is" : Over + " matches are")} left over. This shape doesn't use all twelve." : count < 5 ? "This shape is in your table already. Try more sides." : "All twelve matches are used. Look at one of the equal triangles, and record this shape."; }); number.Visible = () => !Asking && task == 2;
            Button("next", "Next task", () => { task++; Message = Say(task); }, true).Visible = () => !Asking && (task == 0 && Table.Rows.Count > 2 || task == 1 && Table.Rows.Count > 3);
            Button("back", "Back to the matches", () => { shown = ""; Message = Table.Rows.Count < 6 ? Say(task) : "Your six shapes are in the table."; }, true).Visible = () => Asking;

            Formula = () => sum; Read("Shape", () => Asking ? "?" : Kindly); Read("Area", () => Asking ? "?" : task == 0 ? Closes(Three) ? Squares(AreaOf(Three)) : "none" : task == 1 ? Squares(9 * Sin(push)) : Squares(AreaOf(count, Each)));
            Table.Columns = new[] { new Column("Shape"), new Column("Sides"), new Column("Angle"), new Column("Area (square units)", "", 2) }; Table.Needed = 6; Table.MaxRows = 6;
            Message = "Guess first: which shape with a perimeter of twelve matches has the largest area?"; Ask();
        }
        string Kindly => task == 0 ? Closes(Three) ? KindOf(CosC(Three)) + " triangle" : "not closed" : task == 1 ? push == 90 ? "square" : "rhombus" : (count < 11 ? "regular " : "") + Names[count];
        static string Squares(double v) => $"{Num(v, 2)} square units";
        static string Say(int task) => task == 0 ? "Task 1. Find the three different triangles. Change the sides until they close." : task == 1 ? "Task 2. All four sides have three matches. Drag the red grip or use the slider. How large can the area be?" : "Task 3. Which numbers of equal sides use all twelve matches? Use more than four sides.";

        // ---- the scene
        static (double x, double y) P(double x, double y) => (x, y);
        static double WayOf((double x, double y) a, (double x, double y) b) => Turn(b.x - a.x, b.y - a.y);
        /// <summary>A triangle with AB = c on the x-axis and C above it. Three sides that don't close lie along AB.</summary>
        static Figure Triangle(int[] s)
        {
            double a = s[0], b = s[1], c = s[2]; if (!Closes(s)) return new Figure { Sides = new[] { s[2], s[1], s[0] }, Closed = false, Corners = new[] { P(0, 0), P(c, 0), P(0, 0.3), P(b, 0.3), P(c - a, 0.3), P(c, 0.3) } };
            double cos = (b * b + c * c - a * a) / (2 * b * c); return new Figure { Sides = new[] { s[2], s[0], s[1] }, Corners = new[] { P(0, 0), P(c, 0), P(b * cos, b * Math.Sqrt(1 - cos * cos)) } };
        }
        static Figure Leaning(double p, double q, double t) => new Figure { Corners = new[] { P(0, 0), P(p, 0), P(p + q * Cos(t), q * Sin(t)), P(q * Cos(t), q * Sin(t)) } };
        /// <summary>A regular shape around (0 ; 0). The first side is at the bottom.</summary>
        static Figure Regular(int n, double s) { double r = Radius(n, s); return new Figure { Corners = Enumerable.Range(0, n).Select(i => { double t = 270 - 180.0 / n + i * 360.0 / n; return P(r * Cos(t), r * Sin(t)); }).ToArray() }; }

        void Compose()
        {
            foreach (var n in corner.Concat(side).Concat(new[] { angle, angle2, middle, foot, apart })) n.Text = ""; foreach (var o in new Drawn[] { second, triangle, cut, circle, arc, arc2, gap, square }) o.Visible = false; grip.Visible = false;
            void Put(Name n, string text, (double x, double y) at, double to) { n.Text = text; n.To(at.x, at.y); n.Side = to; } void Draw(Outline o, params (double, double)[] points) { o.Points = points; o.Visible = true; }
            (double x, double y) Half((double x, double y) a, (double x, double y) b) => ((a.x + b.x) / 2, (a.y + b.y) / 2);
            // The arc of the angle at v, from the arm to a and anticlockwise to the arm to b. A right angle gets a square corner.
            void Bend(Outline o, Name n, string text, (double x, double y) v, (double x, double y) a, (double x, double y) b, double size)
            {
                double from = WayOf(v, a), open = (WayOf(v, b) - from + 360) % 360, mid = from + open / 2; if (Math.Abs(open - 90) < 1e-6) Draw(o, (v.x + size * 0.8 * Cos(from), v.y + size * 0.8 * Sin(from)), (v.x + size * 1.13 * Cos(mid), v.y + size * 1.13 * Sin(mid)), (v.x + size * 0.8 * Cos(from + 90), v.y + size * 0.8 * Sin(from + 90))); else Draw(o, Plane.Round(v.x, v.y, size, from, from + open));
                if (text != "") Put(n, text, (v.x + size * Cos(mid), v.y + size * Sin(mid)), mid);
            }
            var f = now = new Figure(); shape.Closed = true; shape.Pixels = 0; shape.Alpha = 0.4;
            if (shown == "" && task == 0 || shown == "three" || shown == "letters")
            {
                var s = shown == "" ? Three : own; double cos = CosC(s); f = now = Triangle(s); var c = f.Corners; bool letters = shown == "letters"; string With(string name, int v) => letters ? $"`{name}`" : $"`{name} = {v}`";
                if (f.Closed)
                {
                    Put(corner[0], "A", c[0], 200); Put(corner[1], "B", c[1], 340); Put(corner[2], "C", c[2], 90); Put(side[0], With("c", s[2]), Half(c[0], c[1]), 270); Put(side[1], With("a", s[0]), Half(c[1], c[2]), 20); Put(side[2], With("b", s[1]), Half(c[2], c[0]), 160);
                    bool tell = shown == "" || shown == "three" && answer; Bend(arc, angle, tell ? $"`{Num(Degrees(cos), 1)}°`" : "`C`", c[2], c[0], c[1], Math.Min(0.6, 0.3 * s[0])); if (!tell) angle.Text = "";
                }
                else
                {
                    Put(side[0], $"`c = {s[2]}`", Half(c[0], c[1]), 270); Put(side[2], $"`b = {s[1]}`", Half(c[2], c[3]), 90); Put(side[1], $"`a = {s[0]}`", Half(c[4], c[5]), 90);
                    if (s[2] > s[0] + s[1]) { Draw(gap, (c[3].x + 0.08, 0.3), (c[4].x - 0.08, 0.3)); Put(apart, "gap", Half(c[3], c[4]), 90); }
                }
                sum = area ? "Area of `tri ABC = 1/2 ab sin C`" : letters || shown != "" && !answer ? "`cos C = (a^2 + b^2 - c^2)/(2ab)`" : $"`cos C = ({s[0]}^2 + {s[1]}^2 - {s[2]}^2)/(2 * {s[0]} * {s[1]}) = {Num(cos, 3)}`";
            }
            else if (shown == "" && task == 1 || shown == "lean")
            {
                bool mine = shown == ""; double p = mine ? 3 : wide1, q = mine ? 3 : wide2, t = mine ? push : bend; f = now = Leaning(p, q, t); var c = f.Corners; if (mine) f.Sides = new[] { 3, 3, 3, 3 }; else { shape.Pixels = 4; shape.Alpha = 0.25; }
                Draw(cut, c[1], c[3]); if (mine) { Bend(arc, angle, $"`theta = {push}°`", c[0], c[1], c[3], 0.6); Put(side[0], "`3`", Half(c[0], c[1]), 270); Put(side[1], "`3`", Half(c[0], c[3]), t + 90); grip.Visible = true; f.X0 = -3.4; f.X1 = 6.4; f.Y0 = -0.5; f.Y1 = 3.4; }
                else
                {
                    for (int i = 0; i < 4; i++) Put(corner[i], "PQRS"[i].ToString(), c[i], new[] { 225, 315, 45, 135 }[i]); Put(side[0], "", c[0], 0); Bend(arc, angle, answer ? $"`{Fixed(t, 1)}°`" : "", c[0], c[1], c[3], 0.12 * p);
                    if (answer) { var d = Leaning(p, q, 180 - t).Corners; Draw(second, d); Bend(arc2, angle2, $"`{Fixed(180 - t, 1)}°`", d[0], d[1], d[3], 0.2 * p); f.X0 = d[3].x; }
                }
                sum = mine ? $"Area `= 2 * 1/2 * 3 * 3 * sin {push}° = {Num(9 * Sin(push), 2)}`" : "Area of `tri PQS = 1/2 * PQ * PS * sin P`";
            }
            else
            {
                bool mine = shown == "", plain = shown == "polygon", proof = shown == "proof"; int n = mine ? count : plain ? polygon : proof ? 6 : 12; double s = mine ? Each : proof ? 2 : 1, r = Radius(n, s); f = now = Regular(n, s); if (!plain) f.Sides = Enumerable.Repeat((int)s, n).ToArray(); else shape.Pixels = 4; if (mine) f.Left = Over;
                var c = f.Corners; var o = P(0, 0); if (shown != "circle") { Draw(triangle, o, c[0], c[1]); Put(corner[0], "A", c[0], 225); Put(corner[1], "B", c[1], 315); Put(middle, "O", o, 90); Bend(arc, angle, mine ? $"`{Num(360.0 / n, 1)}°`" : "", o, c[0], c[1], 0.32 * r); }
                if (mine) Put(side[1], $"`r = {Num(r, 3)}`", Half(o, c[1]), 20);
                if (proof) { var m = Half(c[0], c[1]); Draw(cut, o, m); Put(foot, "M", m, 270); Draw(square, (m.x - 0.16, m.y), (m.x - 0.16, m.y + 0.16), (m.x, m.y + 0.16)); }
                if (shown == "circle" && answer) { circle.Points = Plane.Round(0, 0, 6 / Math.PI); circle.Visible = true; }
                sum = mine ? Over > 0 ? $"`12 = {n} * {Each} + {Over}`" : $"Area `= {n} * 1/2 r^2 sin {Num(360.0 / n, 1)}° = {Num(AreaOf(n, s), 2)}`" : proof ? "Area `= 36/(n tan ((180°)/n))`" : plain ? "Area of `tri OAB = 1/2 * OA * OB * sin A hat(O) B`" : answer ? "Circle: `pi r^2 = 36/pi`, about 11,46" : "12 matches, 12 sides";
            }
            shape.Points = f.Closed ? f.Corners : new (double, double)[0]; shape.Visible = f.Closed; Lay(f);
            // What the window must show, with room for the names. Matches that are left over lie at the left.
            double x0 = Math.Min(f.X0, f.Corners.Min(p => p.x)) - (f.Left > 0 ? 0.9 + 0.35 * f.Left : 0), x1 = Math.Max(f.X1, f.Corners.Max(p => p.x)), y0 = Math.Min(f.Y0, f.Corners.Min(p => p.y)), y1 = Math.Max(f.Y1, f.Corners.Max(p => p.y)), room = 0.6 + 0.05 * Math.Max(x1 - x0, y1 - y0); x0 -= room; x1 += room; y0 -= room; y1 += room;
            double growX = Math.Max(0, 7.6 - (x1 - x0)) / 2, growY = Math.Max(0, 5 - (y1 - y0)) / 2; to = new[] { x0 - growX, x1 + growX, y0 - growY, y1 + growY }; double bx = to[1] - 0.95, by = to[2] + 0.7; box.Visible = !(shown == "" && task == 1) && shown != "lean" && f.Left == 0 && now.Corners.All(p => p.x < bx - 0.9 || p.y > by + 1.1); box.At = new V3(bx, 0, by);
        }
        double[] to;

        /// <summary>Gives every match its new place. The first matches make the sides, and the last ones are left over.</summary>
        void Lay(Figure f)
        {
            int k = 0; void Next(double x, double y, double way) { var m = matches[k++]; m.ToX = x; m.ToY = y; m.ToWay = way; }
            if (f.Sides != null) for (int i = 0; i < f.Sides.Length; i++)
            {
                var (a, b) = f.Closed ? (f.Corners[i], f.Corners[(i + 1) % f.Sides.Length]) : (f.Corners[2 * i], f.Corners[2 * i + 1]); double way = WayOf(a, b);
                for (int j = 0; j < f.Sides[i]; j++) Next(a.x + (b.x - a.x) * j / f.Sides[i], a.y + (b.y - a.y) * j / f.Sides[i], way);
            }
            double low = f.Corners.Min(p => p.x); for (int i = 0; i < f.Left; i++) Next(low - 0.9 - 0.35 * i, -0.5, 90);
            for (int i = 0; i < Most; i++) { matches[i].Prop.Visible = i < k; if (i >= k) matches[i].Placed = false; else if (!matches[i].Placed) { matches[i].Placed = true; matches[i].X = matches[i].ToX; matches[i].Y = matches[i].ToY; matches[i].Way = matches[i].ToWay; } }
        }

        protected override void Tick(double dt)
        {
            string k = $"{shown} {answer} {task} {side1} {side2} {push} {count}"; if (k != key) { key = k; Compose(); }
            circle.Pixels = Scene.ScreenWide < 500 ? 2 : 6;       // on a small screen the matches are thin
            double go = 1 - Math.Exp(-9 * Math.Max(0, dt)); double Ease(double a, double b) => Math.Abs(a - b) < 0.002 ? b : a + (b - a) * go;
            foreach (var m in matches) if (m.Prop.Visible) { m.X = Ease(m.X, m.ToX); m.Y = Ease(m.Y, m.ToY); double turn = ((m.ToWay - m.Way) % 360 + 540) % 360 - 180; m.Way = Math.Abs(turn) < 0.05 ? m.ToWay : m.Way + turn * go; m.Prop.At = table.At(m.X, m.Y); m.Prop.Turn = new V3(0, -m.Way, 0); }
            window = window == null ? (double[])to.Clone() : window.Select((v, i) => Ease(v, to[i])).ToArray(); table.Window(window[0], window[1], window[2], window[3]); table.Fill(); if (grip.Visible) table.Put(grip, now.Corners[3].x, now.Corners[3].y);
        }

        // ---- the table
        protected override Cell[] Measure()
        {
            if (Asking) { Message = "Go back to the matches first."; return null; } int rows = Table.Rows.Count; if (rows > 5) { Message = "All six shapes are in the table. Answer the questions."; return null; }
            if (task == 0)
            {
                var s = Three; double cos = CosC(s); if (rows > 2) { Message = "You have all three triangles. Press Next task."; return null; }
                if (!Closes(s)) { Message = s[0] + s[1] == s[2] ? "`cos C = -1`, so `C = 180°`: the sides lie flat on each other. That is a line, and not a triangle." : $"These sides don't close. `cos C = {Num(cos, 3)}` is less than `-1`, and no angle has such a cosine."; return null; }
                string sides = string.Join(" ; ", s.OrderBy(v => v)); if (Table.Rows.Any(r => r[1].Text == sides)) { Message = $"You already have the triangle with sides {sides}. Find another one."; return null; }
                string c = Num(Degrees(cos), 1), area = Num(AreaOf(s), 2); Message = $"The area rule gives `1/2 * {s[0]} * {s[1]} * sin {c}° = {area}`. " + (rows == 2 ? "You have all three triangles. Press Next task." : rows == 1 ? "One more triangle." : "Find two more triangles."); return new Cell[] { KindOf(cos) + " triangle", sides, $"`C = {c}°`", Math.Round(AreaOf(s), 2) };
            }
            if (task == 1)
            {
                if (rows > 3) { Message = "The square is in the table. Press Next task."; return null; } if (push != 90) { Message = $"Area `= 9 sin {push}°`. It can be larger. For which angle is `sin theta` as large as it can be?"; return null; }
                Message = "`sin theta` is never more than 1, and `sin 90° = 1`. So the square has the largest area of all shapes with four sides of 3. Press Next task."; return new Cell[] { "square", "3 ; 3 ; 3 ; 3", "`theta = 90°`", 9.0 };
            }
            if (Over > 0) { Message = $"{(Over == 1 ? "1 match is" : Over + " matches are")} left over. Use all twelve matches."; return null; } if (count < 5) { Message = "This shape is in your table already. Use more than four sides."; return null; }
            string name = (count < 11 ? "regular " : "") + Names[count]; if (Table.Rows.Any(r => r[0].Text == name)) { Message = "This shape is in your table already. Which other number of sides uses all twelve matches?"; return null; }
            double most = Math.Round(AreaOf(12, 1), 2); Message = rows < 5 ? "Recorded. One more number of sides uses all twelve matches." : $"The shape with 12 sides has the largest area: {Num(most, 2)} square units. " + (guess.Index < 0 ? "" : guess.Index == 3 ? "Your guess was right. " : $"You guessed {guess.Picked}. ") + "Answer the questions.";
            return new Cell[] { name, $"{count} sides of {Each}", $"`A hat(O) B = {Num(360.0 / count, 1)}°`", Math.Round(AreaOf(count, Each), 2) };
        }

        // ---- the questions
        Action Look(string what, string say, bool after = false, Action set = null, bool rule = false) => () => { set?.Invoke(); area = rule; shown = what; answer = after; Message = say; key = ""; };

        void Ask()
        {
            string who = Pick("Zanele", "Sipho", "Lerato", "Johan", "Aisha"), other = Pick("Karabo", "Thandi", "Pieter", "Naledi", "Bongani");
            int p, q, r; do { p = Random.Next(2, 6); q = Random.Next(3, 8); r = Random.Next(7, 13); } while (p >= q || r <= p + q || r > p + q + 3 || p + q + r == All); var flat = new[] { p, q, r }; var no = new Fraction(p * p + q * q - r * r, 2 * p * q);
            Questions.Add(new Question
            {
                Concept = "Sides that don't close", Marks = 1, Level = 1, Ask = $"{who} uses sides of {p}, {q} and {r} matches. For the angle opposite the longest side, the cosine rule gives `cos C = {no}`. The calculator shows an error for `C`. Why?",
                Options = new[] { "No triangle has these sides, because `cos C` is never less than `-1`", "The angle is obtuse, and a calculator can't give an obtuse angle", "With three sides you must use the sine rule", "The calculator doesn't work with fractions" }, Right = 0,
                Why = $"The two short sides together are {p + q}, which is less than {r}. They can't meet, and the cosine rule shows it: `cos C < -1`.", Show = Look("letters", "Here is a triangle that closes. Between which two values does the cosine of an angle always lie?", false, () => own = new[] { 3, 4, 5 }), Prove = Look("three", "The short sides don't reach each other. `cos C` is less than `-1`.", true, () => own = flat)
            });

            // Sides a < b < c with a simple cosine, and an area that is a surd.
            var good = new List<int[]>(); for (int i = 3; i < 9; i++) for (int j = i + 1; j < 11; j++) for (int m = j + 1; m < i + j && i + j + m <= Most; m++) { var v = new Fraction(i * i + j * j - m * m, 2 * i * j); long sixteen = (long)(i + j + m) * (i + j - m) * (i - j + m) * (j + m - i); if (v.Top != 0 && v.Low <= 12 && i + j + m != All && sixteen % 16 == 0 && !IsSquare(sixteen / 16) && Surd(sixteen / 16).inside < 40) good.Add(new[] { i, j, m }); }
            var t = good[Random.Next(good.Count)]; int a = t[0], b = t[1], c = t[2]; var cosC = new Fraction(a * a + b * b - c * c, 2 * a * b); long under = (long)(a + b + c) * (a + b - c) * (a - b + c) * (b + c - a) / 16; string surd = Root(under); var squareSin = (Fraction)1 - cosC * cosC; Action ours = () => own = t;
            string sinC = $"{Root(squareSin.Top)}/{Root(squareSin.Low)}";       // the square of a fraction in its simplest form has a square under the line
            var cosine = new Question
            {
                Concept = "The largest angle", Marks = 2, Level = 2, Ask = $"{other} lays a triangle with sides of {a}, {b} and {c} matches. Calculate the cosine of its largest angle. Give your answer as a fraction.", Reply = Reply.Exact(cosC),
                Slips = { new Slip { Code = "smallest-angle", Typed = () => new Fraction(b * b + c * c - a * a, 2 * b * c).ToString(), Help = "That is the smallest angle. The largest angle lies opposite the longest side." }, new Slip { Code = "sign-swapped", Typed = () => (-cosC).ToString(), Help = "Start with `c^2 = a^2 + b^2 - 2ab cos C`. Watch the signs when you make `cos C` the subject." }, new Slip { Code = "no-two", Typed = () => new Fraction(a * a + b * b - c * c, a * b).ToString(), Help = "The cosine rule has `2ab` under the line." } },
                Working = () => new[] { $"`{c}^2 = {a}^2 + {b}^2 - 2 * {a} * {b} * cos C`", $"`cos C = ({a * a} + {b * b} - {c * c})/{2 * a * b} = {cosC}`" },
                Show = Look("three", "The largest angle lies opposite the longest side. Which side stands alone in the cosine rule?", false, ours), Prove = Look("three", $"The angle is {(cosC.Top < 0 ? "obtuse, because its cosine is negative" : "acute, because its cosine is positive")}.", true, ours)
            };
            Questions.Add(cosine);
            Questions.Add(new Question
            {
                Concept = "Area from three sides", Marks = 3, Level = 3, Ask = $"Now calculate the area of {other}'s triangle WITHOUT a calculator. Leave your answer in simplest surd form.", Reply = Reply.Exact(surd, simplest: true),
                Follow = () => cosine.Closed && cosine.Got == 0 && Expr.Real(cosine.TypedValue) && Math.Abs(cosine.TypedValue) < 1 ? Reply.Exact(Num(0.5 * a * b * Math.Sqrt(1 - cosine.TypedValue * cosine.TypedValue), 6), rounded: 2) : null,
                Slips = { new Slip { Code = "no-half", Typed = () => Root(4 * under), Help = "The area rule starts with `1/2`." }, new Slip { Code = "cos-for-sin", Typed = () => (new Fraction(a * b, 2) * (cosC.Top < 0 ? -cosC : cosC)).ToString(), Help = "The area rule uses `sin C`. Find it from `cos C` with `sin^2 C + cos^2 C = 1`." } },
                Working = () => new[] { $"`sin^2 C = 1 - cos^2 C = 1 - {new Fraction(cosC.Top * cosC.Top, cosC.Low * cosC.Low)} = {squareSin}`", $"`sin C = {sinC}`, because `0° < C < 180°`", $"Area `= 1/2 * {a} * {b} * {sinC} = {surd}` square units" },
                Show = Look("three", "The area rule needs `sin C`, and you have `cos C`. Which identity joins them?", false, ours, true), Prove = Look("three", "`sin C` is positive for every angle of a triangle, also when `cos C` is negative.", true, ours, true)
            });

            int k, l, space; double sin; do { k = Random.Next(4, 10); l = Random.Next(5, 13); space = Random.Next(10, 90); sin = (double)space / (k * l); } while (k >= l || sin < 0.35 || sin > 0.92 || Math.Abs(sin - 0.5) < 0.01); double small = Math.Asin(sin) * 180 / Math.PI, large = 180 - small;
            var both = Reply.Values($"{Fixed(small, 1)}° or {Fixed(large, 1)}°", 1).With("°", "or", ","); both.Hint = "one angle or the other";
            var slanted = new Question
            {
                Concept = "Two angles with the same area", Marks = 3, Level = 2, Ask = $"PQRS is a parallelogram with `PQ = {l}` cm and `PS = {k}` cm. Its area is {space} cm². Calculate both possible sizes of `hat(P)`. Round to ONE decimal place.", Reply = both,
                Slips = { new Slip { Code = "other-angle-missing", Typed = () => $"{Fixed(small, 1)}°", Help = "That is one of them. Which obtuse angle has the same sine?" } },
                Working = () => new[] { $"Area `= 2 * 1/2 * PQ * PS * sin P`, so `{space} = {l} * {k} * sin P`", $"`sin P = {space}/{l * k}`, so `P = {Fixed(small, 1)}°`", $"or `P = 180° - {Fixed(small, 1)}° = {Fixed(large, 1)}°`" },
                Show = Look("lean", "The diagonal QS cuts the parallelogram into two equal triangles. Use the area rule in one of them.", false, () => { wide1 = l; wide2 = k; bend = 62; }), Prove = Look("lean", "Both parallelograms have the same base and the same height, so they have the same area.", true, () => { wide1 = l; wide2 = k; bend = small; })
            };
            if (sin < 0.49) { double twice = Math.Asin(2 * sin) * 180 / Math.PI; slanted.Slips.Add(new Slip { Code = "one-triangle", Typed = () => $"{Fixed(twice, 1)}° or {Fixed(180 - twice, 1)}°", Help = "You used the area of one triangle. A parallelogram has two of them." }); }
            Questions.Add(slanted);

            var (sides, what) = new[] { (5, "badge"), (8, "floor tile"), (10, "tray"), (9, "mirror") }[Random.Next(4)]; polygon = sides; int each = Random.Next(4, 13); double base1 = 90 - 180.0 / sides, turn = 360.0 / sides, reach = Radius(sides, each), whole = AreaOf(sides, each);
            Questions.Add(new Question
            {
                Concept = "Area of a regular shape", Marks = 3, Level = 3, Unit = "cm²", Ask = $"A {what} is a regular {Names[sides]}: it has {sides} equal sides and {sides} equal angles. Each side, such as AB, is {each} cm, and O is its centre. Calculate its area. Round to ONE decimal place, and only at the end.", Reply = Reply.Rounded(whole, 1),
                Slips = { new Slip { Code = "one-triangle", Typed = () => Fixed(whole / sides, 1), Help = $"That is the area of `tri OAB`. How many of these triangles are there?" }, new Slip { Code = "side-for-radius", Typed = () => Fixed(sides * 0.5 * each * each * Sin(turn), 1), Help = $"{each} cm is the length of AB. The arms of the angle at O are OA and OB. Find them first." } },
                Working = () => new[] { $"`A hat(O) B = (360°)/{sides} = {Num(turn)}°`, and `O hat(A) B = (180° - {Num(turn)}°)/2 = {Num(base1)}°`", $"`OB/(sin {Num(base1)}°) = {each}/(sin {Num(turn)}°)`, so `OA = OB = {Fixed(reach, 4)}` cm", $"Area `= {sides} * 1/2 * OA * OB * sin {Num(turn)}° = {Fixed(whole, 1)}` cm²" },
                Show = Look("polygon", "Lines from O to the corners make equal triangles. What are the angles of `tri OAB`? Then find OA.", false, () => polygon = sides), Prove = Look("polygon", $"There are {sides} triangles like `tri OAB`.", true, () => polygon = sides)
            });
            Questions.Add(new Question
            {
                Concept = "Conjecture", Marks = 1, Level = 2, Ask = "Compare the areas of the six shapes in your table. Which conjecture agrees with every row?",
                Options = new[] { "With the same perimeter, a regular shape with more sides has a larger area", "Shapes with the same perimeter have the same area", "With the same perimeter, a shape with a right angle has the largest area", "With the same perimeter, the shape with the longest side has the largest area" }, Right = 0,
                Why = "The regular shapes have 3, 4, 6 and 12 sides, and their areas grow. With still more sides the shape comes closer to a circle, and its area comes closer to `36/pi`, about 11,46. Six rows are not a proof: for that you need a formula.",
                Show = Look("circle", "Read the areas in your table from the smallest to the largest. What changes in the shapes?"), Prove = Look("circle", "The blue circle has the same perimeter, 12. No shape with this perimeter has a larger area.", true)
            });
            Questions.Add(new Question
            {
                Concept = "A formula for every regular shape", Marks = 3, Level = 4, Ask = "A regular shape with `n` sides has a perimeter of 12. AB is one side, O is the centre and `OM perp AB`. Prove that its area is `36/(n tan ((180°)/n))`. Put the lines in order, and leave out the wrong line.",
                Steps = new Steps
                {
                    Lines = new[] { "`AB = 12/n` and `A hat(O) B = (360°)/n`", "`MB = 6/n` and `M hat(O) B = (180°)/n`, because OM halves AB and `A hat(O) B`", "`tan ((180°)/n) = MB/OM`, so `OM = 6/(n tan ((180°)/n))`", "Area of `tri OAB = 1/2 * AB * OM = 36/(n^2 tan ((180°)/n))`", "Area of the shape `= n * 36/(n^2 tan ((180°)/n)) = 36/(n tan ((180°)/n))`" },
                    Extra = new[] { "`tan ((180°)/n) = OM/MB`, so `OM = (6 tan ((180°)/n))/n`" }
                },
                Why = "Test it with the square: `36/(4 tan 45°) = 9`. Use your calculator for a very large `n`: the area comes closer to `36/pi`, the area of the circle, but it never gets there.",
                Show = Look("proof", "Here is the shape with 6 sides. Work in the right-angled `tri OMB`. Which angle does it have at O?"), Prove = Look("proof", "For 6 sides: `36/(6 tan 30°) = 10,39`. That is the area in your table.", true)
            });
        }
        string Pick(params string[] all) => all[Random.Next(all.Length)];
    }
}
