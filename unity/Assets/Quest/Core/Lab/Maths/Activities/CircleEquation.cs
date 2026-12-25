using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// A pivot waters a round field near Douglas. The learner moves its centre and changes its reach, and sees the equation of the
    /// circle in centre form and in expanded form. 1 unit is 100 m, and the map lies on the ground.
    /// </summary>
    public class CircleEquation : MathsActivity
    {
        const string InkA = "F87171", InkB = "7DB4FF", InkR = "4ADE9C", Red = "DC2626", Blue = "1D4ED8", Green = "15803D"; const int Parts = 4;
        Plane plane; LabSlider a, b, r2; LabChoice form; Handle middle, edge; Outline field, wet, radius, box; Name r; Spot centre, p, q; Prop pivot, tap, farm; readonly Prop[] spans = new Prop[Parts], posts = new Prop[2];
        int round; bool atRounds = true, shown = true, free = true; double turn = 35, time; readonly HashSet<int> kept = new HashSet<int>(); readonly (int a, int b, int r2)[] want = new (int, int, int)[4]; (int x, int y) reach; (int h, int v) end;

        public override string Id => "circle-equation";
        public override string Title => "Water a round field";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Move a pivot and change its reach, so that it waters exactly the field that the farmer wants. See how the equation of the circle changes with its centre and its radius.";
        public override string[] Method => new[]
        {
            "Drag the red grip to move the centre. Drag the blue grip on the edge to change the radius. The sliders do the same.",
            "Read the equation under the field. Compare its numbers with the centre and the radius.",
            "Do the four tasks. For the last one the equation is hidden, so complete the squares on paper.",
            "Record each field, and answer the questions."
        };
        public override string Model => "The land is flat and 1 unit is 100 m. A real arm turns very slowly: one round takes about a day. The pivot and its wheels are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`" };

        static string Expanded(int a, int b, int r2) => $"{Sum((1, "x^2"), (1, "y^2"), (-2 * a, "x"), (-2 * b, "y"), (a * a + b * b - r2, ""))} = 0";
        static string Part(string x, int c, string ink = null) => c == 0 ? $"{x}^2" : $"({x} {(c > 0 ? "-" : "+")} {(ink == null ? $"{Math.Abs(c)}" : $"col({ink} ; {Math.Abs(c)})")})^2";
        static string Centred(int a, int b, int r2, bool ink = false) => $"{Part("x", a, ink ? InkA : null)} + {Part("y", b, ink ? InkB : null)} = {(ink ? $"col({InkR} ; {r2})" : $"{r2}")}";
        static string P(int x, int y) => Point((Fraction)x, (Fraction)y);

        protected override void Build()
        {
            Scene.Room = "AnalyticalFields"; plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            field = plane.Circle(Green, 0, 0, 3, "6BAA3F"); field.Alpha = 0.6; field.Pixels = 4; wet = plane.Polygon(Green, "2F7A35"); wet.Pixels = 0; wet.Alpha = 0.4; radius = plane.Line(Blue); radius.Dashed = true; radius.Pixels = 3; box = plane.Line("B45309"); box.Dashed = true; box.Pixels = 2.5;
            corner = plane.Line(Red); corner.Pixels = 2.5; edge3 = plane.Spot("0F172A", 0, 0, "`R`", 90);
            r = plane.Name("`r`", 0, 0, 90, Blue); r.Pixels = 18; centre = plane.Spot(Red, 0, 0, "C", 250); p = plane.Spot("0F172A", 0, 0, "P", 200); q = plane.Spot("0F172A", 0, 0, "Q", 20);
            pivot = Scene.Add("AnalyticalPivot"); for (int i = 0; i < Parts; i++) spans[i] = Scene.Add("AnalyticalSpan"); tap = Scene.Add("AnalyticalTap"); farm = Scene.Add("AnalyticalFarm"); for (int i = 0; i < 2; i++) posts[i] = Scene.Add("AnalyticalPost");

            a = Slider("a", "Centre, left or right (`a`)", -6, 6, 1, 0); b = Slider("b", "Centre, down or up (`b`)", -4, 5, 1, 0); r2 = Slider("r2", "Radius squared (`r^2`)", 1, 36, 1, 9); a.Visible = b.Visible = r2.Visible = () => free;
            form = Choice("form", "Write the equation in", new[] { "Centre form", "Expanded form" }); form.Visible = () => free && (!atRounds || round < 3);
            Button("next", "Next field", () => { round = Math.Min(3, round + 1); Work(); }, true).Visible = () => atRounds && round < 3 && kept.Contains(round);
            Button("back", "Back to the fields", Work, true).Visible = () => !atRounds;
            middle = plane.Grip("centre", "centre of the field", 0, 0, (x, y) => { a.Set(x); b.Set(y); }, 1, Red);
            edge = plane.Grip("edge", "edge of the field", 3, 0, (x, y) => { double dx = x - a.Value, dy = y - b.Value; if (dx * dx + dy * dy < 0.3) return; r2.Set(dx * dx + dy * dy); turn = Math.Atan2(dy, dx) * 180 / Math.PI; }, 0, Blue);
            Read("Centre", () => free || example ? $"`{P(A, B)}`" : "?"); Read("Radius `r`", () => free || example ? $"`{Exact.Root(R2)}`" : "?");
            Formula = () => !free && !example ? "`(x - a)^2 + (y - b)^2 = r^2`" : atRounds && round == 3 && !kept.Contains(3) ? "The equation of your field: `?`" : form.Index == 0 ? $"`{Centred(A, B, R2, true)}`" : $"`{Expanded(A, B, R2)}`";
            Table.Columns = new[] { new Column("Field", "", 0), new Column("Centre"), new Column("Radius"), new Column("Equation") }; Table.Needed = 4;
            Choose(); Ask(); Work();
        }

        int A => (int)a.Value; int B => (int)b.Value; int R2 => (int)r2.Value;
        int Pick(int low, int high) => Random.Next(low, high + 1);
        /// <summary>A circle that lies inside the window.</summary>
        static bool Fits(int a, int b, int r2) { double r = Math.Sqrt(r2); return Math.Abs(a) + r <= 7.7 && b - r >= -4.8 && b + r <= 5.8 && Math.Abs(a) <= 6 && b >= -4 && b <= 5; }

        void Choose()
        {
            int x, y, k; do { x = Pick(-5, 5); y = Pick(-3, 4); k = Pick(2, 4); } while (x == 0 || y == 0 || x == y || !Fits(x, y, k * k) || k == 3 && x == 0); want[0] = (x, y, k * k);
            do { x = Pick(-5, 5); y = Pick(-3, 4); reach = (Pick(-7, 7), Pick(-4, 5)); k = (reach.x - x) * (reach.x - x) + (reach.y - y) * (reach.y - y); } while (reach.x == x || reach.y == y || k < 5 || k > 30 || !Fits(x, y, k)); want[1] = (x, y, k);
            int h, v; do { x = Pick(-4, 4); y = Pick(-2, 3); h = Pick(1, 5); v = Pick(1, 4) * (Random.Next(2) * 2 - 1); k = h * h + v * v; } while (k < 5 || k > 26 || !Fits(x, y, k) || x == 0 && y == 0); want[2] = (x, y, k); end = (h, v);
            do { x = Pick(-5, 5); y = Pick(-3, 4); k = Pick(2, 5); } while (x == 0 || y == 0 || Math.Abs(x) == Math.Abs(y) || !Fits(x, y, k * k) || x * x + y * y == k * k || (x, y) == (want[0].a, want[0].b)); want[3] = (x, y, k * k);
        }

        // ---- the scene
        bool example;
        /// <summary>Another circle, with its equation and its numbers, for the learner to compare.</summary>
        void Example(int x, int y, int other) { Field(x == 2 ? 3 : 2, -1, 9, false, "C"); form.Index = other; example = true; }
        (double x, double y)? third; bool square; Outline corner; Spot edge3;
        void Clear() { shown = free = example = square = false; third = null; tap.Visible = farm.Visible = posts[0].Visible = posts[1].Visible = p.Visible = q.Visible = box.Visible = false; centre.Name.Text = ""; }
        void Field(int x, int y, int k, bool canMove, string name = "") { shown = true; free = canMove; a.Value = x; b.Value = y; r2.Value = k; centre.Name.Text = name; }
        void Mark(Spot s, string name, int x, int y) { s.Visible = true; s.To(x, y); s.Name.Text = $"`{name}{P(x, y)}`"; s.Name.Side = Math.Atan2(y - b.Value, x - a.Value) * 180 / Math.PI; }
        void Stand(Prop o, double x, double y) { o.Visible = true; o.At = new V3(x, 0, y); }

        void Work()
        {
            Clear(); atRounds = true; form.Index = round == 3 ? 0 : form.Index; var w = want[round]; bool done = kept.Contains(round); if (done) Field(w.a, w.b, w.r2, true); else if (round == 1) Field(w.a, w.b, w.r2 > 9 ? 4 : 16, true); else Field(0, round == 0 ? 1 : 0, 9 + round, true);
            if (round == 1) { Stand(tap, reach.x, reach.y); Mark(p, "T", reach.x, reach.y); p.Name.Side = 270; }
            if (round == 2) { Mark(p, "P", w.a - end.h, w.b - end.v); Mark(q, "Q", w.a + end.h, w.b + end.v); Stand(posts[0], p.X, p.Y); Stand(posts[1], q.X, q.Y); p.Name.Side = Math.Atan2(-end.v, -end.h) * 180 / Math.PI; q.Name.Side = Math.Atan2(end.v, end.h) * 180 / Math.PI; }
            Message = done ? round < 3 ? "This field is done. Press Next field." : "All four fields are done. Answer the questions, or play with the circle."
                : round == 0 ? $"Field 1. The farmer wants the circle `{Centred(w.a, w.b, w.r2)}`. Where must the centre be, and how long is the radius?" : round == 1 ? $"Field 2. The pivot must stand at `C{P(w.a, w.b)}`, and the water must just reach the tap `T{P(reach.x, reach.y)}`. What is `r^2`?"
                : round == 2 ? "Field 3. PQ is a diameter of the field. Find the centre and the radius." : $"Field 4. The farmer wants the circle `{Expanded(w.a, w.b, w.r2)}`. Complete the squares on paper, and then set the pivot.";
        }

        protected override void Tick(double dt)
        {
            time += dt; plane.Fill(68, 60); Lean(Scene); double x = a.Value, y = b.Value, R = Math.Sqrt(r2.Value), arm = time * 16 % 360;
            field.Visible = wet.Visible = pivot.Visible = centre.Visible = shown; radius.Visible = r.Visible = shown; middle.Visible = edge.Visible = free;
            for (int k = 0; k < 16 && !plane.Inside(x + R * Math.Cos(turn * Math.PI / 180), y + R * Math.Sin(turn * Math.PI / 180)); k++) turn += 22.5;
            double ex = x + R * Math.Cos(turn * Math.PI / 180), ey = y + R * Math.Sin(turn * Math.PI / 180); field.Points = Plane.Round(x, y, R); wet.Points = new[] { (x, y) }.Concat(Plane.Round(x, y, R, arm - 75, arm)).ToArray();
            radius.To((x, y), (ex, ey)); r.To((x + ex) / 2, (y + ey) / 2); r.Side = turn + 90; centre.To(x, y); plane.Put(middle, x, y); plane.Put(edge, ex, ey); pivot.At = new V3(x, 0, y);
            edge3.Visible = third != null; corner.Visible = third != null && square; if (third != null) { var h = third.Value; edge3.To(h.x, h.y); edge3.Name.Side = Math.Atan2(h.y - y, h.x - x) * 180 / Math.PI; corner.Points = Corner(h.x, h.y, p.X - h.x, p.Y - h.y, q.X - h.x, q.Y - h.y, 0.4); radius.Visible = r.Visible = centre.Visible = false; }
            // The arm has as many spans as it needs. Drops fall from it on the crops.
            int n = Math.Max(1, Math.Min(Parts, (int)Math.Ceiling(R / 1.6))); double one = R / n, c = Math.Cos(arm * Math.PI / 180), s = Math.Sin(arm * Math.PI / 180);
            for (int i = 0; i < Parts; i++) { spans[i].Visible = shown && i < n; spans[i].At = new V3(x + c * one * i, 0, y + s * one * i); spans[i].Turn = new V3(0, -arm, 0); spans[i]["Truss"].Scale = new V3(one, 1, 1); spans[i]["Wheels"].Move = new V3(one, 0, 0); }
            Scene.Dots.Clear(); if (shown) for (int i = 0; i < 56; i++) { double fall = (time * 1.9 + i * 0.377) % 1, d = R * ((i * 0.618) % 1), side = 0.16 * Math.Sin(i * 2.1) * fall; Scene.Dots.Add(new Dot { At = new V3(x + c * d - s * side, 0.42 * (1 - fall * fall), y + s * d + c * side), Size = 0.035, Alpha = 0.9, Colour = "BFE3F7" }); }
            tap["Water"].Visible = atRounds && round == 1 && kept.Contains(1);
        }

        protected override Cell[] Measure()
        {
            if (!atRounds) { Message = "Press Back to the fields first."; return null; } if (kept.Contains(round)) { Message = "This field is recorded already."; return null; }
            var w = want[round]; bool place = A == w.a && B == w.b, size = R2 == w.r2;
            if (!place || !size)
            {
                Message = !place && A == -w.a && B == -w.b && round != 2 ? "Check the signs of the centre. In `(x - a)^2` the centre has the opposite sign of the number in the bracket." : !place ? (size ? "The radius is right, but the centre is not." : round == 2 ? "The centre must be the midpoint of PQ." : "The centre is not right yet.")
                    : round == 0 || round == 3 ? "The centre is right, but the radius is not. The number on the right side is `r^2`." : $"The centre is right, but the circle does not go through {(round == 1 ? "T" : "P and Q")} yet."; return null;
            }
            kept.Add(round); Message = round < 3 ? "Recorded. Press Next field." : $"Recorded. The circle is `{Centred(A, B, R2)}`. Go to the questions."; return new Cell[] { round + 1, $"`{P(A, B)}`", $"`{Exact.Root(R2)}`", $"`{Centred(A, B, R2)}`" };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atRounds = false; form.Index = 0; set(); Message = say; };

        void Ask()
        {
            int x, y, k; do { x = Pick(-4, 4); y = Pick(-2, 3); k = new[] { 8, 12, 18, 20 }[Random.Next(4)]; } while (x == 0 || y == 0 || x == y || !Fits(x, y, k)); int ca = x, cb = y, ck = k; string circle = Centred(x, y, k);
            Questions.Add(new Question
            {
                Concept = "Centre from the equation", Marks = 1, Level = 1, Ask = $"Write down the coordinates of the centre of the circle `{circle}`.", Reply = Reply.Point(x, y), Working = () => new[] { "Compare with `(x - a)^2 + (y - b)^2 = r^2`.", $"The centre is `{P(ca, cb)}`." },
                Show = Look("This is another circle. Compare the signs in its equation with its centre.", () => Example(ca, cb, 0)), Prove = Look("Compare the red and the blue number with the centre.", () => Field(ca, cb, ck, true))
            }.Known("centre-signs", P(-x, -y), "In `(x - a)^2` the centre has the opposite sign of the number in the bracket."));
            Questions.Add(new Question
            {
                Concept = "Radius from the equation", Marks = 1, Level = 1, Unit = "units", Ask = $"Write down the radius of the circle `{circle}`, in simplest surd form.", Reply = Reply.Exact(Exact.Root(k), simplest: true), Working = () => new[] { $"`r^2 = {ck}`", $"`r = sqrt({ck}) = {Exact.Root(ck)}`" },
                Show = Look("This is another circle, with a radius of 3. Which number stands on the right side of its equation?", () => Example(ca, cb, 0)), Prove = Look("The green number is the square of the radius.", () => Field(ca, cb, ck, true))
            }.Known("r-squared", $"{k}", "That is `r^2`. Take the root.").Known("halved", new Fraction(k, 2).ToString(), "To undo a square, take the root. Don't divide by 2."));

            int cx, cy, tx, ty, d; do { cx = Pick(-5, 5); cy = Pick(-3, 4); tx = Pick(-7, 7); ty = Pick(-4, 5); d = (tx - cx) * (tx - cx) + (ty - cy) * (ty - cy); } while (cx == 0 || cy == 0 || tx == cx || ty == cy || tx == 0 || ty == 0 || d < 5 || d > 32 || !Fits(cx, cy, d));
            Questions.Add(new Question
            {
                Concept = "Equation from the centre and a point", Marks = 3, Level = 2, Ask = $"A pivot stands at `C{P(cx, cy)}`. The end of its arm passes over the tap `T{P(tx, ty)}`. Determine the equation of the circle in the form `(x - a)^2 + (y - b)^2 = r^2`.",
                Reply = Reply.Equation(Centred(cx, cy, d)), Working = () => new[] { $"`r^2 = ({tx} - {Sub(cx)})^2 + ({ty} - {Sub(cy)})^2`", $"`r^2 = {(tx - cx) * (tx - cx)} + {(ty - cy) * (ty - cy)} = {d}`", $"`{Centred(cx, cy, d)}`" },
                Show = Look("CT is a radius. The tap lies on the circle, so its coordinates make the equation true.", () => { Pose(cx, cy); Stand(tap, tx, ty); Mark(p, "T", tx, ty); p.Name.Side = 270; }), Prove = Look("The circle goes through T.", () => { Field(cx, cy, d, true, $"`C{P(cx, cy)}`"); Stand(tap, tx, ty); Mark(p, "T", tx, ty); turn = Math.Atan2(ty - cy, tx - cx) * 180 / Math.PI; })
            }.Known("centre-signs", Centred(-cx, -cy, d), "`r^2` is right. Check the signs in the brackets: the brackets must be 0 at the centre.").Known("not-squared", $"{Part("x", cx)} + {Part("y", cy)} = {Exact.Root(d)}", "The right side of the equation is `r^2`, not `r`.").Known("t-as-centre", Centred(tx, ty, d), "You used T as the centre. The pivot stands at C."));

            int ma, mb, mk, f; do { ma = Pick(-5, 5); mb = Pick(-5, 5); mk = Pick(2, 6); f = mk * mk - ma * ma - mb * mb; } while (ma == 0 || mb == 0 || Math.Abs(ma) == Math.Abs(mb) || f <= 0 || Math.Abs(ma) == 1 || Math.Abs(mb) == 1); int slip = Random.Next(3);
            string Row(int plusX, int plusY, string right) => $"`{Sum((1, "x^2"), (-2 * ma, "x"), (plusX, ""), (1, "y^2"), (-2 * mb, "y"), (plusY, ""))} = {right}`"; int s1 = ma * ma, s2 = mb * mb;
            string[] Lines() => slip == 0 ? new[] { Row(0, 0, $"{f}"), Row(s1, s2, $"{f}"), $"`{Centred(ma, mb, f)}`", $"The centre is `{P(ma, mb)}` and the radius is `{Exact.Root(f)}`." } : slip == 1 ? new[] { Row(0, 0, $"{f}"), Row(s1, s2, $"{f} + {s1} + {s2}"), $"`{Centred(-ma, -mb, mk * mk)}`", $"The centre is `{P(-ma, -mb)}` and the radius is {mk}." }
                : new[] { Row(0, 0, $"{f}"), Row(s1, s2, $"{f} + {s1} + {s2}"), $"`{Centred(ma, mb, mk * mk)}`", $"The centre is `{P(-ma, -mb)}` and the radius is {mk}." };
            Questions.Add(new Question
            {
                Concept = "Find the mistake", Marks = 2, Level = 3, IsSolution = true, Ask = $"Lerato wants the centre and the radius of the circle `{Expanded(ma, mb, mk * mk)}`. Tap the FIRST line that has a mistake.", Options = Lines(), Right = slip == 0 ? 1 : slip == 1 ? 2 : 3,
                Why = (slip == 0 ? $"Lerato added {s1} and {s2} on the left side only. They must be added on the right too." : slip == 1 ? $"The signs in the brackets are wrong. Multiply out to test them: `{Part("x", ma)} = {Sum((1, "x^2"), (-2 * ma, "x"), (s1, ""))}`." : "The squares are right, but the centre has the opposite signs of the numbers in the brackets.") + $" The circle is `{Centred(ma, mb, mk * mk)}`.",
                Slips = { new Slip { Option = 0, Code = "first-line", Help = "Here the number only moved to the other side. That is right." }, new Slip { Option = slip == 0 ? 3 : 1, Code = slip == 0 ? "later-line" : "right-line", Help = slip == 0 ? "This line follows from the one above it. Look for an earlier mistake." : "Half of each number was squared and added on both sides. That is right." } }
            });

            int ea, eb, ek; do { ea = Pick(-5, 5); eb = Pick(-3, 4); ek = Pick(5, 30); } while (ea == 0 || eb == 0 || Math.Abs(ea) == Math.Abs(eb) || !Fits(ea, eb, ek) || IsSquare(ek) || ea * ea + eb * eb == ek || (ea, eb, ek) == want[3]); int free0 = ea * ea + eb * eb - ek;
            Questions.Add(new Question
            {
                Concept = "Radius from the expanded form", Marks = 3, Level = 2, Unit = "units", Ask = $"The edge of a field is the circle `{Expanded(ea, eb, ek)}`. Calculate its radius. Leave your answer in simplest surd form.",
                Reply = Reply.Exact(Exact.Root(ek), simplest: true), Working = () => new[] { $"`{Sum((1, "x^2"), (-2 * ea, "x"), (ea * ea, ""), (1, "y^2"), (-2 * eb, "y"), (eb * eb, ""))} = {-free0} + {ea * ea} + {eb * eb}`", $"`{Centred(ea, eb, ek)}`", $"`r = {Exact.Root(ek)}`" },
                Show = Look("This is another circle, in expanded form. Half of the number in front of x, squared, completes the first square. Try it here first, and test it with the centre.", () => Example(ea, eb, 1)), Prove = Look("This is the field. Change to the expanded form to compare.", () => Field(ea, eb, ek, true))
            }.Known("free-number", free0 == 0 ? "0" : Exact.Root(Math.Abs(free0)), "That is the root of the number at the end. First complete the two squares.").Known("r-squared", $"{ek}", "That is `r^2`. Take the root.").Known("wrong-sign", Exact.Root(Math.Abs(ea * ea + eb * eb + free0)), "Take the number to the other side first. Its sign changes."));

            int ga, gb, gr, fx, fy, g2; bool inside; do { ga = Pick(-4, 4); gb = Pick(-2, 3); gr = Pick(3, 4); fx = Pick(-7, 7); fy = Pick(-4, 4); g2 = (fx - ga) * (fx - ga) + (fy - gb) * (fy - gb); inside = g2 < gr * gr; } while (ga == 0 || gb == 0 || !Fits(ga, gb, gr * gr) || g2 == gr * gr || IsSquare(g2) || Math.Abs(Math.Sqrt(g2) - gr) > 1.7 || Math.Abs(Math.Sqrt(g2) - gr) < 0.12 || g2 <= gr);
            int gk = gr * gr; string Cf(string rest) => $"`CF^2 = {g2}`, and that is {rest}"; void Farm(bool can) { Field(ga, gb, gk, can); shown = can; Stand(farm, fx, fy + 0.45); Mark(p, "F", fx, fy); p.Name.Side = 270; }
            Questions.Add(new Question
            {
                Concept = "Inside or outside a circle", Marks = 2, Level = 3, Ask = $"A pivot waters the inside of the circle `{Centred(ga, gb, gk)}`. A farmhouse stands at `F{P(fx, fy)}`. Does the water reach it?",
                Options = inside ? new[] { $"Yes: {Cf($"less than {gk}")}", $"No: {Cf($"more than {gr}")}", $"No: {Cf($"less than {gk}")}", $"It stands exactly on the edge: `CF = {gr}`" } : new[] { $"No: {Cf($"more than {gk}")}", $"Yes: `CF = sqrt({g2})`, and that is less than {gk}", $"Yes: {Cf($"more than {gk}")}", $"It stands exactly on the edge: `CF = {gr}`" },
                Why = $"C is `{P(ga, gb)}`, so `CF^2 = {(fx - ga) * (fx - ga)} + {(fy - gb) * (fy - gb)} = {g2}`. Compare it with `r^2 = {gk}`. F lies {(inside ? "inside" : "outside")} the circle.",
                Slips = { new Slip { Option = 1, Code = "square-with-root", Help = "Compare the same kind of number: `CF^2` with `r^2`, or CF with `r`." }, new Slip { Option = 2, Code = "wrong-way", Help = "The comparison is right. If F is that far from the centre, on which side of the edge does it stand?" } },
                Show = Look("How far is the farmhouse from the centre of the circle? Compare it with the radius.", () => Farm(false)), Prove = Look(inside ? "The arm passes over the house." : "The water stops before the house.", () => Farm(true))
            });

            // The angle in a semicircle: PQ is a diameter, and R is another point on the circle.
            int oa, ob, u1, u2, v1, v2; do { oa = Pick(-4, 4); ob = Pick(-2, 3); (u1, u2, v1, v2) = new[] { (1, 3, 3, 1), (1, 3, 3, -1), (3, 1, -1, 3), (4, 2, 2, 4), (4, 2, 2, -4), (2, 4, 4, -2), (3, 2, 2, 3), (3, 2, -2, 3), (1, 4, 4, 1), (4, 1, 1, -4) }[Random.Next(10)]; if (Random.Next(2) == 0) { u1 = -u1; v1 = -v1; } if (Random.Next(2) == 0) { v1 = -v1; v2 = -v2; } } while (u1 == v1 || u1 == -v1 || u2 == v2 || u2 == -v2 || !Fits(oa, ob, u1 * u1 + u2 * u2) || oa == 0 || ob == 0);
            var mp = new Fraction(v2 + u2, v1 + u1); int o2 = u1 * u1 + u2 * u2;                        // P = O - u, Q = O + u, R = O + v
            void Half(bool all) { Field(oa, ob, o2, false); free = false; Mark(p, "P", oa - u1, ob - u2); Mark(q, "Q", oa + u1, ob + u2); Stand(posts[0], p.X, p.Y); Stand(posts[1], q.X, q.Y); Stand(tap, oa + v1, ob + v2); centre.Visible = false; box.To((p.X, p.Y), (oa + v1, ob + v2), (q.X, q.Y), (p.X, p.Y)); box.Visible = true; third = (oa + v1, ob + v2); square = all; }
            Questions.Add(new Question
            {
                Concept = "Angle in a semicircle", Marks = 2, Level = 3, Ask = $"PQ is a diameter of a round field. A tap R stands on the edge of the field. The gradient of PR is `{mp}`. Use Euclidean geometry to write down the gradient of QR.",
                Reply = Reply.Exact(-1 / mp), Working = () => new[] { "`P hat(R) Q = 90°` (∠ in semi circle)", $"`m_PR * m_QR = -1`, so `m_QR = {-1 / mp}`" },
                Show = Look("PQ goes through the centre. What do you know about the angle at R?", () => Half(false)), Prove = Look("The angle at R is 90°, wherever R stands on the circle.", () => Half(true))
            }.Known("parallel", mp.ToString(), "Then PR and QR would be parallel, but they meet at R.").Known("only-turned-over", (1 / mp).ToString(), "You turned the gradient over, but its sign must change too.").Known("only-sign", (-mp).ToString(), "You changed the sign, but the fraction must be turned over too."));

            int side = Random.Next(2) * 2 - 1, up = Random.Next(2) * 2 - 1, size = up > 0 ? Pick(2, 3) : 2; bool ready = false; string where = side > 0 ? (up > 0 ? "first" : "fourth") : up > 0 ? "second" : "third"; string signs = $"`x {(side > 0 ? ">" : "<")} 0` and `y {(up > 0 ? ">" : "<")} 0`";
            Questions.Add(new Question
            {
                Concept = "A circle that touches both axes", Marks = 2, Level = 3, Uses = new[] { "a", "b", "r2" }, Ask = $"Two roads run along the axes. Set the field so that its radius is {size} and its edge touches both axes in the {where} quadrant ({signs}). Press Show me first.",
                Check = () => !ready || atRounds || !free ? Verdict.Unread("Press Show me in the scene first, and then set the field.") : A == side * size && B == up * size && R2 == size * size ? Verdict.Right() : R2 == size ? Verdict.Wrong("r-for-r-squared", $"The slider sets `r^2`. What is `r^2` when `r = {size}`?") : Math.Abs(A) == size && Math.Abs(B) == size && R2 == size * size ? Verdict.Wrong("quadrant", $"Your circle touches both axes, but in the wrong quadrant. You need {signs}.", 0.5)
                    : R2 == size * size ? Verdict.Wrong("not-touching", "The radius is right. How far must the centre be from each axis, so that the circle only touches it?", 0.5) : Verdict.Wrong("radius", $"First set `r^2` for a radius of {size}."),
                Solve = () => { Look("", () => Field(side * size, up * size, size * size, true))(); ready = true; }, Why = $"The centre is {size} units from each axis: `C{P(side * size, up * size)}`. The equation is `{Centred(side * size, up * size, size * size)}`.",
                Show = () => { Look("Move the centre and change the radius. When does the edge only touch an axis?", () => Field(-side, up, 1 + size * 3, true))(); ready = true; },
                Prove = Look("The radius to each axis meets it at 90°, so a = ±r and b = ±r.", () => { Field(side * size, up * size, size * size, true); box.To((side * size, 0), (side * size, up * size), (0, up * size)); box.Visible = true; })
            });
        }
        /// <summary>Only the pivot itself, before the circle is known.</summary>
        void Pose(int x, int y) { Field(x, y, 9, false, $"`C{P(x, y)}`"); shown = false; q.Visible = true; q.To(x, y); q.Name.Text = $"`C{P(x, y)}`"; q.Name.Side = 200; Stand(posts[0], x, y); }
    }
}
