using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>One move of the plane: a translation, a reflection in an axis or in y = x, a half turn, or an enlargement from the origin.</summary>
    readonly struct Shift9
    {
        public readonly int Kind, A, B;                       // 0 translation by (A ; B), 1 reflection in the x-axis, 2 in the y-axis, 3 in y = x, 4 enlargement by A/B, 5 half turn about the origin
        public Shift9(int kind, int a = 0, int b = 1) { Kind = kind; A = a; B = b; }
        public (double x, double y) Of((double x, double y) p) => Kind == 0 ? (p.x + A, p.y + B) : Kind == 1 ? (p.x, -p.y) : Kind == 2 ? (-p.x, p.y) : Kind == 3 ? (p.y, p.x) : Kind == 5 ? (-p.x, -p.y) : (p.x * A / B, p.y * A / B);
        static string Add(string s, int n) => n == 0 ? s : $"{s} {(n < 0 ? "-" : "+")} {Math.Abs(n)}"; static string Times(string s, int a, int b) => b == 1 ? $"{a}{s}" : $"{a}/{b} {s}";
        public string Rule => "(x ; y) -> " + (Kind == 0 ? $"({Add("x", A)} ; {Add("y", B)})" : Kind == 1 ? "(x ; -y)" : Kind == 2 ? "(-x ; y)" : Kind == 3 ? "(y ; x)" : Kind == 5 ? "(-x ; -y)" : $"({Times("x", A, B)} ; {Times("y", A, B)})");
        public static string Point((double x, double y) p) => $"({Num(p.x)} ; {Num(p.y)})";
    }

    /// <summary>
    /// A flag on a coordinate plane, and a dashed flag that shows where it must go. The learner chooses the move, reads its rule, and sees the flag travel. In the last
    /// round the flag is enlarged, and the learner counts what happens to its area.
    /// </summary>
    public class MoveTheShape : MathsActivity
    {
        const string Ink = "1D4ED8", Goal = "B45309"; static readonly string[] Kinds = { "Translation", "Reflection in the `x`-axis", "Reflection in the `y`-axis", "Reflection in `y = x`", "Enlargement from the origin", "Half turn about the origin" };
        readonly (double x, double y)[][] flags = new (double, double)[5][]; readonly Shift9[] goals = new Shift9[5]; int round; bool guest, moved; double part; (double x, double y)[] gFrom, gTo; readonly HashSet<int> kept = new HashSet<int>(); LabChoice kind; LabSlider right, up, factor; Plane plane; Outline flag, goal, image, mirror; readonly Name[] names = new Name[2]; readonly Spot[] corners = new Spot[2];
        int px, py, hx, hy, ax, ay, tx, ty, bx, by, rx, ry, cx, cy, down, area, k6, qx, qy, k7;

        public override string Id => "move-the-shape";
        public override string Title => "Move the flag";
        public override string Topic => Grade9Maths.Transformations;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Slide, flip, turn and enlarge a flag, and write each move as a rule for the coordinates.";
        public override string[] Method => new[]
        {
            "The blue flag must land exactly on the dashed flag. Look at one corner first: where does A go?", "Choose the kind of move, and the numbers if it needs any. The rule at the bottom shows what happens to `x` and to `y`.", "Press Move the flag. If it lands in the right place, record it.", "Do five rounds. In the last one, compare the areas of the two flags: count the squares."
        };
        public override string Model => "A real flag would turn over in the air when you flip it. On paper, only its picture changes.";
        public override string[] DataSheet => new[] { "Translation by `a` to the right and `b` up: `(x ; y) -> (x + a ; y + b)`", "Reflection in the `x`-axis: `(x ; y) -> (x ; -y)`. In the `y`-axis: `(x ; y) -> (-x ; y)`. In `y = x`: `(x ; y) -> (y ; x)`", "Half turn (rotation by 180°) about the origin: `(x ; y) -> (-x ; -y)`", "Enlargement by the factor `k` from the origin: `(x ; y) -> (kx ; ky)`. Lengths are multiplied by `k`, and areas by `k^2`." };

        Shift9 Mine => kind.Index == 0 ? new Shift9(0, (int)right.Value, (int)up.Value) : kind.Index != 4 ? new Shift9(kind.Index) : new Shift9(4, (int)factor.Value, 1); bool Done => kept.Contains(round); (double x, double y)[] Flag => flags[round]; (double x, double y)[] Target => Flag.Select(goals[round].Of).ToArray();
        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -9, 9, -8, 8, 0.74, 0.74) { StepX = 1, StepY = 1, BoardAlpha = 0.94 }; goal = plane.Polygon(Goal, null); goal.Dashed = true; goal.Pixels = 3; flag = plane.Polygon("94A3B8", "CBD5E1"); image = plane.Polygon(Ink, "60A5FA"); flag.Pixels = 2; image.Pixels = 4; mirror = plane.Line("DC2626"); mirror.Dashed = true; mirror.Pixels = 3; for (int i = 0; i < 2; i++) { corners[i] = plane.Spot(i == 0 ? Mark : Goal, 0, 0); names[i] = plane.Name("", 0, 0, 45, i == 0 ? Mark : Goal); }
            kind = Choice("kind", "Kind of move", Kinds, Changed); right = Slider("right", "To the right (negative: to the left)", -10, 10, 1, 0, "", Changed); up = Slider("up", "Up (negative: down)", -10, 10, 1, 0, "", Changed); factor = Slider("factor", "Scale factor `k`", 1, 4, 1, 1, "", Changed); kind.Visible = () => !guest && !Done; right.Visible = up.Visible = () => !guest && !Done && kind.Index == 0; factor.Visible = () => !guest && !Done && kind.Index == 4;
            Button("move", "Move the flag", () => { moved = true; part = 0; Message = On ? "The flag lies exactly on the dashed flag. Record it." : "Not there yet. Compare the corner A of the dashed flag with yours."; }, true).Visible = () => !guest && !Done; Button("next", "Next round", () => { round = Math.Min(4, round + 1); Lay(); }, true).Visible = () => !guest && round < 4 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("A", () => guest ? "?" : $"`{Shift9.Point(Flag[0])}`"); Read("A′", () => guest ? "?" : moved ? $"`{Shift9.Point(Mine.Of(Flag[0]))}`" : "–"); Formula = () => guest ? "`(x ; y) -> (? ; ?)`" : $"`{Mine.Rule}`"; Table.Columns = new[] { new Column("Move"), new Column("Rule") }; Lay(); Ask();
        }
        const string Mark = "0F172A"; bool On => Flag.Select(Mine.Of).Zip(Target, (a, b) => Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y)).All(v => v < 1e-9);
        static (double, double)[] Make(double x, double y, double s = 1) => new (double, double)[] { (x, y), (x + 3 * s, y + s), (x, y + 2 * s), (x, y + 4 * s) };
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); int N(int lo, int hi) { int v; do v = R(lo, hi); while (v == 0); return v; } bool Fits((double x, double y)[] f) => f.All(p => Math.Abs(p.x) <= 8 && Math.Abs(p.y) <= 7);
            int order = R(0, 1); for (int i = 0; i < 5; i++) do { flags[i] = Make(R(-8, 5), R(-7, 3)); goals[i] = i == 0 ? new Shift9(0, N(-9, 9), N(-7, 7)) : i == 1 ? new Shift9(1 + order) : i == 2 ? new Shift9(5) : i == 3 ? new Shift9(3) : new Shift9(4, 2, 1); if (i == 4) flags[i] = Make(R(-3, 0), R(-3, 0), 1); } while (!Fits(flags[i]) || !Fits(Target0(i)) || Close(flags[i], Target0(i)) || i == 4 && flags[i][0].x == 0 && flags[i][0].y == 0);
            do { hx = N(-9, 9); hy = N(-9, 9); } while (Math.Abs(hx) == Math.Abs(hy)); do { px = N(-9, 9); py = N(-9, 9); } while (Math.Abs(px) == Math.Abs(py)); do { ax = N(-6, 6); ay = N(-6, 6); tx = N(-7, 7); ty = N(-7, 7); bx = N(-6, 6); by = N(-6, 6); } while (ax + tx == 0 || ay + ty == 0 || tx == ty || ax == bx || ay == by); do { rx = N(-9, 9); ry = N(-9, 9); } while (Math.Abs(rx) == Math.Abs(ry)); do { cx = N(-7, 7); cy = N(-7, 7); down = R(2, 6); } while (Math.Abs(cx) == Math.Abs(cy) || cy == down || -cy == down); area = R(4, 12); k6 = R(3, 5); do { qx = N(-4, 4); qy = N(-4, 4); k7 = R(2, 5); } while (qx * (k7 - 1) == k7 || Math.Abs(qx) < 2 || Math.Abs(qy) < 2 || Math.Abs(qx) == Math.Abs(qy));
        }
        (double x, double y)[] Target0(int i) { var g = goals[i]; return flags[i].Select(p => g.Of(p)).ToArray(); } static bool Close((double x, double y)[] a, (double x, double y)[] b) { double near = a.SelectMany(p => b.Select(q => Math.Abs(p.x - q.x) + Math.Abs(p.y - q.y))).Min(); return near < 1.5; }

        // ---- the rounds
        void Lay() { guest = false; var g = goals[round]; moved = Done; part = 1; kind.Index = Done ? g.Kind : 0; right.Value = Done && g.Kind == 0 ? g.A : 0; up.Value = Done && g.Kind == 0 ? g.B : 0; factor.Value = Done && g.Kind == 4 ? g.A : 1; Tell(); }
        void Changed() { if (guest) return; moved = false; Tell(); }
        void Tell() { if (!guest) Message = Done ? round < 4 ? "This round is recorded. Press Next round." : "All five rounds are done. The sides became 2 times as long. How many times as large is the area? Go to the questions." : $"Round {round + 1}. Which move takes the grey flag to the dashed flag?"; }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } if (!moved) { Message = "Move the flag first."; return null; } if (!On) { Message = "The flag does not lie on the dashed flag yet. Does it only slide, is it turned over, or is it larger?"; return null; }
            string name = Kinds[kind.Index]; string rule = Mine.Rule; kept.Add(round); Tell(); return new Cell[] { name, $"`{rule}`" };
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 60, 12); plane.StepX = plane.StepY = Scene.ScreenHigh < 400 ? 2 : 1; part = Math.Min(1, part + (dt == 0 ? 1 : dt * 1.4)); var f = guest ? gFrom : Flag; var t = guest ? gTo : Target; flag.To(f); goal.Visible = t != null; if (t != null) goal.To(t); image.Visible = !guest && moved;
            if (image.Visible) { var m = Mine; double turn = Math.PI * part, co = Math.Cos(turn), si = Math.Sin(turn); image.To(f.Select(p => { var q = m.Of(p); if (m.Kind == 5) return (p.x * co - p.y * si, p.x * si + p.y * co); return (p.x + (q.x - p.x) * part, p.y + (q.y - p.y) * part); }).ToArray()); } int k = guest ? 0 : kind.Index; mirror.Visible = k > 0 && k < 4; mirror.To(k == 1 ? new (double, double)[] { (-9, 0), (9, 0) } : k == 2 ? new (double, double)[] { (0, -8), (0, 8) } : new (double, double)[] { (-8, -8), (8, 8) });
            corners[0].To(f[0].x, f[0].y); names[0].Text = "A"; names[0].To(f[0].x, f[0].y); corners[1].Visible = names[1].Visible = t != null; if (t != null) { corners[1].To(t[0].x, t[0].y); names[1].Text = "A′"; names[1].To(t[0].x, t[0].y); }
        }

        // ---- the questions
        Action See(string say, (double x, double y)[] from, Shift9? by = null) => () => { guest = true; gFrom = from; gTo = by == null ? null : from.Select(p => by.Value.Of(p)).ToArray(); Message = say; };
        void Ask()
        {
            string Pt(int x, int y) => $"({x} ; {y})"; Questions.Add(new Question
            {
                Concept = "Reflection in the x-axis", Marks = 1, Level = 1, Ask = $"The point `P{Pt(px, py)}` is reflected in the `x`-axis. Write down the coordinates of its image.", Reply = Reply.Point(Pt(px, -py)), Slips = { new Slip { Code = "other-axis", Typed = () => Pt(-px, py), Help = "You reflected in the `y`-axis. The `x`-axis is the mirror, so the point moves straight up or down." }, new Slip { Code = "both-signs-changed", Typed = () => Pt(-px, -py), Help = "Only one of the two numbers changes its sign." } }, Working = () => new[] { "`(x ; y) -> (x ; -y)`", $"`{Pt(px, py)} -> {Pt(px, -py)}`" }, Show = See("The `x`-axis is the mirror. Which number of A stays the same?", Make(-6, 1), new Shift9(1))
            });
            Questions.Add(new Question
            {
                Concept = "The same translation", Marks = 2, Level = 2, Ask = $"A translation moves `A{Pt(ax, ay)}` to `A'{Pt(ax + tx, ay + ty)}`. To which point does the same translation move `B{Pt(bx, by)}`?", Reply = Reply.Point(Pt(bx + tx, by + ty)), Slips = { new Slip { Code = "translation-backwards", Typed = () => Pt(bx - tx, by - ty), Help = "You went the wrong way: back from the image to A." }, new Slip { Code = "image-added", Typed = () => Pt(bx + ax + tx, by + ay + ty), Help = "You added the coordinates of the image. First find how far A moves." } }, Working = () => new[] { $"A moves {Way(tx, ty)}.", $"`({bx} {(tx < 0 ? "-" : "+")} {Math.Abs(tx)} ; {by} {(ty < 0 ? "-" : "+")} {Math.Abs(ty)}) = {Pt(bx + tx, by + ty)}`" }, Show = See("Every corner moves equally far, and in the same direction.", Make(-6, -4), new Shift9(0, 7, 3))
            });
            Questions.Add(new Question
            {
                Concept = "Reflection in y = x", Marks = 1, Level = 2, Ask = $"The point `R{Pt(rx, ry)}` is reflected in the line `y = x`. Write down the coordinates of its image.", Reply = Reply.Point(Pt(ry, rx)), Slips = { new Slip { Code = "other-axis", Typed = () => Pt(-rx, ry), Help = "That is a reflection in the `y`-axis." }, new Slip { Code = "signs-changed-too", Typed = () => Pt(-ry, -rx), Help = "The two numbers change places. But they keep their signs." } }, Working = () => new[] { "`(x ; y) -> (y ; x)`", $"`{Pt(rx, ry)} -> {Pt(ry, rx)}`" }, Show = See("Compare the two numbers of A with the two numbers of its image.", Make(2, -5), new Shift9(3))
            });
            Questions.Add(new Question
            {
                Concept = "Half turn about the origin", Marks = 1, Level = 2, Ask = $"The point `H{Pt(hx, hy)}` is rotated by 180° about the origin. Write down the coordinates of its image.", Reply = Reply.Point(Pt(-hx, -hy)), Slips = { new Slip { Code = "other-axis", Typed = () => Pt(-hx, hy), Help = "That is a reflection in the `y`-axis. A half turn goes through the origin to the other side." }, new Slip { Code = "coordinates-swapped", Typed = () => Pt(hy, hx), Help = "That is a reflection in `y = x`." } }, Working = () => new[] { "`(x ; y) -> (-x ; -y)`", $"`{Pt(hx, hy)} -> {Pt(-hx, -hy)}`" }, Show = See("The image lies on the other side of the origin, and equally far from it.", Make(2, 1), new Shift9(5))
            });
            Questions.Add(new Question
            {
                Concept = "Recognise a rule", Marks = 1, Level = 2, Ask = "Which move has the rule `(x ; y) -> (-x ; y)`?", Options = new[] { "Reflection in the `y`-axis", "Reflection in the `x`-axis", "Translation to the left", "Reflection in the line `y = x`" }, Why = "Every point goes to the other side of the `y`-axis, and stays equally high.",
                Slips = { new Slip { Option = 1, Code = "other-axis", Help = "With the `x`-axis as the mirror, the height changes: `y` changes its sign." }, new Slip { Option = 2, Code = "reflection-for-translation", Help = "In a translation, the same number is added to every `x`." }, new Slip { Option = 3, Code = "other-axis", Help = "There, `x` and `y` change places." } }, Show = See("Follow A: does it change its height?", Make(2, 1), new Shift9(2))
            });
            Questions.Add(new Question
            {
                Concept = "Two moves, one after the other", Marks = 2, Level = 3, Ask = $"The point `C{Pt(cx, cy)}` is reflected in the `x`-axis. Then its image is translated {down} units down. Write down the coordinates of the last point.", Reply = Reply.Point(Pt(cx, -cy - down)), Slips = { new Slip { Code = "moves-in-wrong-order", Typed = () => Pt(cx, -(cy - down)), Help = "You did the translation first. The order matters: reflect first." }, new Slip { Code = "down-as-left", Typed = () => Pt(cx - down, -cy), Help = "Down changes `y`, and not `x`." }, new Slip { Code = "other-axis", Typed = () => Pt(-cx, cy - down), Help = "You reflected in the `y`-axis." } }, Working = () => new[] { $"Reflect: `{Pt(cx, cy)} -> {Pt(cx, -cy)}`", $"{down} down: `({cx} ; {-cy} - {down}) = {Pt(cx, -cy - down)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Area of an enlargement", Marks = 2, Level = 3, Unit = "cm²", Ask = $"A triangle has an area of {area} cm². It is enlarged by a scale factor of {k6}. Calculate the area of its image.", Reply = Reply.Exact($"{area * k6 * k6}"), Slips = { new Slip { Code = "factor-not-squared", Typed = () => $"{area * k6}", Help = $"Every length becomes {k6} times as long: the base AND the height." }, new Slip { Code = "factor-added", Typed = () => $"{area + k6}", Help = "An enlargement multiplies." } }, Working = () => new[] { $"`k^2 = {k6}^2 = {k6 * k6}`", $"`{area} * {k6 * k6} = {area * k6 * k6}` cm²" }, Show = See("Here the sides are 2 times as long. Count the squares inside both flags.", Make(1, -1), new Shift9(4, 2, 1))
            });
            Questions.Add(new Question
            {
                Concept = "Find the scale factor", Marks = 1, Level = 2, Ask = $"An enlargement from the origin moves `Q{Pt(qx, qy)}` to `Q'{Pt(k7 * qx, k7 * qy)}`. What is the scale factor?", Reply = Reply.Exact($"{k7}"), Slips = { new Slip { Code = "difference-for-factor", Typed = () => $"{k7 * qx - qx}", Help = "You subtracted. An enlargement multiplies both numbers by the same factor." } }, Working = () => new[] { $"`{qx} * {k7} = {k7 * qx}` and `{qy} * {k7} = {k7 * qy}`" }, Show = See("Every number of A is multiplied by the same factor.", Make(-4, -1), new Shift9(4, 2, 1))
            });
        }
        static string Way(int x, int y) => $"{Math.Abs(x)} to the {(x < 0 ? "left" : "right")} and {Math.Abs(y)} {(y < 0 ? "down" : "up")}";
    }
}
