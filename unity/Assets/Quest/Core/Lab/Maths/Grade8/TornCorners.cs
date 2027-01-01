using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A paper triangle or quadrilateral. Its corners are torn off and laid next to each other: they fill a straight line, or a full turn.</summary>
    public class TornCorners : Grade8Activity
    {
        LabChoice shape; LabSlider a, b, d; bool torn; double t; Plane p; Outline paper; readonly Outline[] corner = new Outline[4]; Outline floor; readonly Name[] names = new Name[4], sizes = new Name[4]; readonly HashSet<string> done = new HashSet<string>(); static readonly string[] Ink = { Red, Blue, Green, Amber };
        public override string Id => "g8-torn-corners";
        public override string Title => "Tear off the corners";
        public override string Topic => Grade8Topic.Shapes;
        public override string Aim => "Find out what the angles of a triangle, and the angles of a quadrilateral, make together.";
        public override string[] Method => new[] { "Choose the angles of a paper triangle. Then tear off its three corners.", "The corners lie down next to each other. What angle do they make together? Record it.", "Do this for a triangle with an obtuse angle too, and for a quadrilateral.", "Answer the questions." };
        public override string Model => "Real paper tears unevenly. Here the corners fit exactly.";
        public override string[] DataSheet => new[] { "Acute: less than 90°. Right: 90°. Obtuse: more than 90°.", "Isosceles: two equal sides, and two equal angles opposite them.", "Equilateral: three equal sides. Scalene: no equal sides." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; p = new Plane(Scene, -6.2, 6.2, -3.4, 3.8, 1, 1) { Axes = false, Grid = false, Numbers = false, Board = null }; paper = p.Polygon(Dark, "FFFFFF"); paper.Alpha = 0.95; paper.Pixels = 2; floor = p.Line(Grey, (0, 0), (1, 0)); floor.Dashed = true; for (int i = 0; i < 4; i++) { corner[i] = p.Polygon(Ink[i], Ink[i]); corner[i].Alpha = 0.75; corner[i].Pixels = 1.5; sizes[i] = p.Name("", 0, 0); sizes[i].Middle = true; sizes[i].Pixels = 14; names[i] = p.Name("ABCD"[i].ToString(), 0, 0); names[i].Fixed = true; }
            shape = Choice("shape", "Paper", new[] { "Triangle", "Quadrilateral" }, () => { Whole(); Say(); }); a = Slider("a", "Angle A", 20, 130, 5, 55, "°", Changed); b = Slider("b", "Angle B", 20, 130, 5, 70, "°", Changed); d = Slider("d", "Angle D", 70, 120, 5, 100, "°", Changed); d.Visible = () => Four; foreach (var s in new[] { a, b, d }) s.Enabled = () => !torn;
            Button("tear", "Tear off the corners", () => { torn = true; t = 0; Message = Four ? "The four corners fill a full turn around one point." : "The three corners lie together on one straight line."; }, true).Visible = () => !torn; Button("whole", "Take a new piece of paper", () => { Whole(); Say(); }).Visible = () => torn;
            Read("Angles", () => string.Join(", ", Sizes.Select(v => v + "°"))); Read("Together", () => torn ? $"{Sizes.Sum()}°" : "?"); Table.Columns = new[] { new Column("Paper"), new Column("Angles"), new Column("Together", "°", 0) }; Table.Needed = 3; Say(); Ask();
        }
        bool Four => shape.Index == 1; int A => (int)a.Value; int B => (int)b.Value; int[] Sizes => Four ? new[] { A, B, 360 - A - B - (int)d.Value, (int)d.Value } : new[] { A, B, 180 - A - B }; void Whole() { torn = false; t = 0; Changed(); }
        void Changed() { if (Four) { a.Value = Math.Max(60, Math.Min(110, a.Value)); b.Value = Math.Max(60, Math.Min(110, b.Value)); while (360 - a.Value - b.Value - d.Value > 140) d.Value += 5; while (360 - a.Value - b.Value - d.Value < 50) d.Value -= 5; } else if (a.Value + b.Value > 160) b.Value = 160 - a.Value; }
        void Say() => Message = !done.Contains("acute") ? "Choose any triangle, and tear off its corners." : !done.Contains("obtuse") ? "Now make a triangle with an angle of more than 90°." : !done.Contains("four") ? "Now choose the quadrilateral." : "Three papers are recorded. Answer the questions.";
        protected override Cell[] Measure()
        {
            if (!torn) { Message = "First tear off the corners."; return null; } string key = Four ? "four" : Sizes.Max() > 90 && (done.Contains("acute") || !done.Contains("obtuse")) ? "obtuse" : "acute"; if (!done.Add(key)) { Message = !done.Contains("obtuse") ? "You have a triangle like this one. Now make one with an angle of more than 90°." : !done.Contains("acute") ? "You have a triangle with an obtuse angle. Now make one without." : "You have this one already. Choose the quadrilateral."; return null; }
            Message = Four ? "The angles of a quadrilateral make 360° together: two triangles." : "Again 180°. Does it work for every triangle?"; return new Cell[] { shape.Picked, string.Join(", ", Sizes.Select(v => v + "°")), Sizes.Sum() };
        }
        (double x, double y)[] Corners()
        {
            double R(double g) => g * Math.PI / 180; if (!Four) { double c = 180 - A - B, w = Math.Min(6, 4 * Math.Sin(R(c)) / (Math.Sin(R(A)) * Math.Sin(R(B)))), l = w * Math.Sin(R(B)) / Math.Sin(R(c)); var top = (x: l * Math.Cos(R(A)), y: l * Math.Sin(R(A))); double lo = Math.Min(0, top.x), hi = Math.Max(w, top.x), m = (lo + hi) / 2; return new[] { (-m, -1.2), (w - m, -1.2), (top.x - m, top.y - 1.2) }; }
            double s = 2.7; var pd = (x: s * Math.Cos(R(A)), y: s * Math.Sin(R(A))); double dir = R(A + 180 + d.Value), bx = 4.2, e = Math.PI - R(B); // from D along DC, and from B along BC
            double k = ((bx - pd.x) * Math.Sin(e) - (0 - pd.y) * Math.Cos(e)) / (Math.Cos(dir) * Math.Sin(e) - Math.Sin(dir) * Math.Cos(e)); var pc = (x: pd.x + k * Math.Cos(dir), y: pd.y + k * Math.Sin(dir)); double h = Math.Max(pd.y, pc.y), z = Math.Min(1, 4.2 / h), mid = (Math.Min(0, pd.x) + Math.Max(bx, pc.x)) / 2; return new[] { (0.0, 0.0), (bx, 0.0), pc, pd }.Select(q => ((q.Item1 - mid) * z, q.Item2 * z - 1.2)).ToArray();
        }
        protected override void Tick(double dt)
        {
            if (torn) t = Math.Min(1, t + dt / 1.6); double s = PatternsParts.Smooth(t); var v = Corners(); int n = v.Length; var z = Sizes; paper.Points = v; paper.Alpha = torn ? 0.35 : 0.95; double gather = Four ? 0 : 0, r0 = 0.85, turnTo = Four ? 90 : 0; var goal = (x: 0.0, y: Four ? 0.9 : -2.7); double sum = 0;
            for (int i = 0; i < 4; i++)
            {
                bool on = i < n; corner[i].Visible = names[i].Visible = sizes[i].Visible = on; if (!on) continue; var q = v[i]; var next = v[(i + 1) % n]; double from = Math.Atan2(next.y - q.y, next.x - q.x) * 180 / Math.PI, to = turnTo + sum; sum += z[i]; while (to - from > 180) to -= 360; while (to - from < -180) to += 360; double r = r0 * (1 + 0.45 * s), face = from + (to - from) * s; var at = (x: q.x + (goal.x - q.x) * s, y: q.y + (goal.y - q.y) * s + (Four ? 0 : Math.Sin(s * Math.PI) * 0.5));
                var pts = new List<(double, double)> { at }; int m = Math.Max(3, z[i] / 8); for (int j = 0; j <= m; j++) { double g = (face + z[i] * (double)j / m) * Math.PI / 180; pts.Add((at.x + r * Math.Cos(g), at.y + r * Math.Sin(g))); } corner[i].Points = pts.ToArray(); double h = (face + z[i] / 2.0) * Math.PI / 180, reach = r * (z[i] < 45 ? 1.35 : 0.66); sizes[i].Text = z[i] + "°"; sizes[i].To(at.x + reach * Math.Cos(h), at.y + reach * Math.Sin(h));
                double cx = v.Average(w => w.x), cy = v.Average(w => w.y); names[i].To(q.x, q.y); names[i].Side = Math.Atan2(q.y - cy, q.x - cx) * 180 / Math.PI;
            }
            floor.Visible = torn && !Four; floor.Points = new[] { (-2.2, -2.7), (2.2, -2.7) }; _ = gather; p.Fill(64, 40, 14);
        }
        void Ask()
        {
            Action hint(string h, int q = 55, int r = 70, bool four = false) => () => { shape.Set(four ? 1 : 0); Whole(); a.Value = q; b.Value = r; Changed(); Message = h; };
            int top = 2 * From(Random, 15, 60); Questions.Add(Typed("Isosceles triangle", 3, 2, $"In triangle PQR, `PQ = PR` and `hat(P) = {top}°`. Calculate `hat(Q)`.", Num((180 - top) / 2, "degrees"), new[] { $"`hat(Q) = hat(R)` ({Why.OppEqualSides})", $"`2 hat(Q) = 180° - {top}° = {180 - top}°` ({Why.AngleSum})", $"`hat(Q) = {(180 - top) / 2}°`" }, hint("Which two angles are equal? They lie opposite the equal sides.", 65, 65), S("did-not-halve", (180 - top).ToString(), "That is the sum of the two equal angles."), S("wrong-equal-angle", top.ToString(), "The angles opposite the equal sides are `hat(Q)` and `hat(R)`, and not `hat(P)`.")));
            int w = From(Random, 24, 66); Questions.Add(Typed("Right-angled triangle", 2, 1, $"A triangle has a right angle and an angle of {w}°. Calculate the third angle.", Num(90 - w, "degrees"), new[] { $"`180° - 90° - {w}° = {90 - w}°` ({Why.AngleSum})" }, hint("How large is a right angle?", 90, 50), S("forgot-the-right-angle", (180 - w).ToString(), "A right angle is 90°. Take it away too.")));
            int x, k, m, n; do { x = From(Random, 25, 55); k = From(Random, 2, 3); m = 5 * From(Random, 14, 24); n = 360 - (k + 1) * x - m; } while (n < 45 || n > 130 || k * x > 150); Questions.Add(Typed("Equation from a quadrilateral", 3, 3, $"The angles of a quadrilateral are `x`, `{k}x`, `{m}°` and `{n}°`. Calculate `x`.", Num(x, "degrees"), new[] { $"`x + {k}x + {m}° + {n}° = 360°` ({Why.QuadSum})", $"`{k + 1}x = {360 - m - n}°`", $"`x = {x}°`" }, hint("What do the four angles make together?", 75, 85, true), S("used-180", new Fraction(Math.Abs(180 - m - n), k + 1).ToString(), "The angles of a quadrilateral make 360°. Only a triangle has 180°.")));
            var (kind, sizes3, right, help) = Of(Random, ("sides 5 cm, 5 cm and 8 cm", "", "Isosceles", "Exactly two sides are equal."), ("sides 6 cm, 6 cm and 6 cm", "", "Equilateral", "All three sides are equal."), ("sides 4 cm, 7 cm and 9 cm", "", "Scalene", "No two sides are equal.")); _ = sizes3; Questions.Add(Pick("Name the triangle", 1, 1, $"A triangle has {kind}. What kind of triangle is it?", help, hint("How many sides are equal?", 50, 50), right, new[] { "Isosceles", "Equilateral", "Scalene" }.Where(q => q != right).Select(q => (q, help)).ToArray()));
            Questions.Add(Pick("Two obtuse angles", 1, 3, "Can a triangle have two obtuse angles?", "Two angles of more than 90° would already make more than 180° together.", hint("Try to make both A and B larger than 90°.", 95, 50), "No, they would make more than 180° together", ("Yes, if the third angle is very small", "Add two angles of more than 90°. What do you get?"), ("Yes, in every isosceles triangle", "The two equal angles of an isosceles triangle are smaller than 90°.")));
        }
    }
}
