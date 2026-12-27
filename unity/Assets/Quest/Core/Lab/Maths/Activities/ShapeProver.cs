using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// The learner fences four sheep camps in the Karoo: a parallelogram, a rectangle, a rhombus and a square. A camp counts only
    /// when the measurement that is switched on proves the shape. 1 unit is 10 m, and the map lies on the ground.
    /// </summary>
    public class ShapeProver : MathsActivity
    {
        const string One = "1D4ED8", Two = "B45309", Three = "7C3AED", Plain = "475569", Green = "047857", Red = "DC2626";
        static readonly string[] Goals = { "parallelogram", "rectangle", "rhombus", "square" };
        struct Pt { public int X, Y; public Pt(int x, int y) { X = x; Y = y; } public static Pt operator +(Pt a, Pt b) => new Pt(a.X + b.X, a.Y + b.Y); public static Pt operator -(Pt a, Pt b) => new Pt(a.X - b.X, a.Y - b.Y); public long Sq => (long)X * X + Y * Y; public string Text => Point((Fraction)X, (Fraction)Y); }
        static long Dot(Pt a, Pt b) => (long)a.X * b.X + a.Y * b.Y; static long Cross(Pt a, Pt b) => (long)a.X * b.Y - a.Y * b.X;

        Plane plane; LabChoice tool; readonly LabSlider[] sx = new LabSlider[2], sy = new LabSlider[2]; readonly Handle[] grips = new Handle[2];
        readonly Pt[] p = new Pt[4]; readonly bool[] seen = new bool[4], drags = new bool[2]; string letters = "ABCD"; bool measured = true;
        readonly Spot[] spots = new Spot[4]; readonly Prop[] posts = new Prop[4], fences = new Prop[4], sheep = new Prop[4]; readonly Name[] sides = new Name[4]; readonly Name[] halves = new Name[2]; readonly Outline[] rims = new Outline[4], diagonals = new Outline[2], squares = new Outline[4]; readonly Spot[] middles = new Spot[2];
        Outline camp, guide; Prop pump; int round; bool atRounds = true; readonly HashSet<int> kept = new HashSet<int>(); readonly Pt[][] start = new Pt[4][]; double time;

        public override string Id => "shape-prover";
        public override string Title => "Fence the sheep camps";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Drag the corner posts of a sheep camp until it is a parallelogram, a rectangle, a rhombus and a square. Then prove each shape with lengths, gradients or midpoints. A shape that only looks right does not count.";
        public override string[] Method => new[]
        {
            "Read which shape the farmer wants. Drag the red and the blue grip, or use the sliders.",
            "Choose what to measure: the sides, the gradients or the diagonals. The chips at the top show what is true now.",
            "Record the camp while a measurement is switched on that proves the shape. Not every measurement is enough.",
            "Fence four camps. Then the questions open."
        };
        public override string Model => "The veld is flat and 1 unit is 10 m. The posts, the fence and the sheep are drawn much larger than they are. The posts can stand only on whole numbers.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`" };

        protected override void Build()
        {
            Scene.Room = "AnalyticalKaroo"; pump = Scene.Add("AnalyticalWindpump", 6.6, 0, 7.6);
            plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            camp = plane.Polygon(Plain, "86A84E"); camp.Pixels = 0; camp.Alpha = 0.4; guide = plane.Line("64748B"); guide.Dashed = true; guide.Pixels = 2.5;
            for (int i = 0; i < 4; i++)
            {
                posts[i] = Scene.Add("AnalyticalPost"); fences[i] = Scene.Add("AnalyticalFence"); sheep[i] = Scene.Add("AnalyticalSheep"); sheep[i].Scale = 1.15;
                rims[i] = plane.Line(Plain); rims[i].Pixels = 5; squares[i] = plane.Line(Red); squares[i].Pixels = 2.5; spots[i] = plane.Spot("0F172A", 0, 0, "A", 0); sides[i] = plane.Name("a", 0, 0, 0, Plain); sides[i].Pixels = 14;
            }
            for (int i = 0; i < 2; i++) { diagonals[i] = plane.Line(i == 0 ? One : Two); diagonals[i].Pixels = 3.5; middles[i] = plane.Spot(i == 0 ? One : Two, 0, 0, "M", 0); halves[i] = plane.Name("d", 0, 0, 0, i == 0 ? One : Two); halves[i].Pixels = 14; }

            tool = Choice("tool", "Measure", new[] { "Sides", "Gradients", "Diagonals" }, Chips);
            foreach (int i in new[] { 0, 1 })
            {
                int c = i == 0 ? 3 : 2; string name = i == 0 ? "D" : "C";                    // the red grip is D and the blue one is C
                sx[i] = Slider(name.ToLower() + "x", $"Post {name}, left or right (`x`)", -7, 7, 1, 0, "", () => { p[c] = new Pt((int)sx[i].Value, p[c].Y); }); sy[i] = Slider(name.ToLower() + "y", $"Post {name}, down or up (`y`)", -4, 5, 1, 0, "", () => { p[c] = new Pt(p[c].X, (int)sy[i].Value); });
                sx[i].Visible = sy[i].Visible = () => drags[i];
                grips[i] = plane.Grip(name, $"post {name}", 0, 0, (x, y) => { sx[i].Set(x); sy[i].Set(y); }, 1, i == 0 ? Red : "2563EB");
            }
            Button("next", "Next camp", () => { round = Math.Min(3, round + 1); Work(); }, true).Visible = () => atRounds && round < 3 && kept.Contains(round);
            Button("back", "Back to the camps", Work, true).Visible = () => !atRounds;
            Formula = Strip; Table.Columns = new[] { new Column("Shape"), new Column("Corners A, B, C, D"), new Column("What proves it") }; Table.Needed = 4;
            Choose(); Ask(); Work();
        }

        // ---- what is true about the four corners now
        Pt V(int i) => p[(i + 1) % 4] - p[i];
        bool Proper => Enumerable.Range(0, 4).All(i => Cross(V(i), V((i + 1) % 4)) > 0);              // the corners go round without a dent
        bool Level(int i) => Cross(V(i), V(i + 2 & 3)) == 0;
        bool Same(int i, int j) => V(i).Sq == V(j).Sq;
        bool Para => Level(0) && Level(1); bool Square4 => Dot(V(0), V(1)) == 0; bool Halved => p[0].X + p[2].X == p[1].X + p[3].X && p[0].Y + p[2].Y == p[1].Y + p[3].Y;
        bool Is(int goal) => Proper && Para && (goal == 0 || (goal == 1 || goal == 3) == Square4 && (goal < 2 || Same(0, 1)));
        /// <summary>Is this measurement enough to prove the shape?</summary>
        static bool Proves(int goal, int by) => goal == 0 || goal == 1 && by > 0 || goal == 2 && by != 1 || goal == 3 && by == 2;
        static readonly string[,] Proofs =
        {
            { "Both pairs of opposite sides are equal", "Both pairs of opposite sides are parallel", "The diagonals bisect each other" }, { "", "Opposite sides are parallel, and one angle is 90°", "The diagonals bisect each other and are equal" },
            { "All four sides are equal", "", "The diagonals bisect each other at 90°" }, { "", "", "The diagonals bisect each other at 90° and are equal" }
        };
        static readonly string[,] NotEnough =
        {
            { "", "", "" }, { "Equal opposite sides prove only a parallelogram. Which other measurement shows the right angles?", "", "" }, { "", "Parallel sides prove only a parallelogram. Which other measurement shows that the sides are equal?", "" },
            { "Four equal sides prove only a rhombus. It could lean over. Which measurement shows more?", "This proves a rectangle, but not that all the sides are equal. Which measurement shows more?", "" }
        };

        void Chips()
        {
            Readings.Clear(); if (!measured) return; string a = letters.Substring(0, 1), b = letters.Substring(1, 1), c = letters.Substring(2, 1), d = letters.Substring(3, 1); void Chip(string name, Func<bool> yes) => Read(name, () => yes() ? "yes" : "no");
            if (tool.Index == 0) { Chip($"`{a}{b} = {d}{c}`", () => Same(0, 2)); Chip($"`{a}{d} = {b}{c}`", () => Same(1, 3)); Chip($"`{a}{b} = {b}{c}`", () => Same(0, 1)); }
            else if (tool.Index == 1) { Chip($"`{a}{b} || {d}{c}`", () => Level(0)); Chip($"`{a}{d} || {b}{c}`", () => Level(1)); Chip($"`{a}{b} perp {b}{c}`", () => Square4); }
            else { Chip("Same midpoint", () => Halved); Chip($"`{a}{c} = {b}{d}`", () => (p[2] - p[0]).Sq == (p[3] - p[1]).Sq); Chip($"`{a}{c} perp {b}{d}`", () => Dot(p[2] - p[0], p[3] - p[1]) == 0); }
        }

        static string Slope(Pt v) => v.X == 0 ? "" : new Fraction(v.Y, v.X).ToString();
        /// <summary>The calculation for the side or diagonal that ends in the red post.</summary>
        string Strip()
        {
            if (!measured) return ""; string a = letters.Substring(0, 1), c = letters.Substring(2, 1), d = letters.Substring(3, 1), b = letters.Substring(1, 1); var v = p[3] - p[0]; string Mid(Pt x, Pt y) => Point(new Fraction(x.X + y.X, 2), new Fraction(x.Y + y.Y, 2));
            return tool.Index == 0 ? $"`{a}{d} = sqrt({Sub(v.X)}^2 + {Sub(v.Y)}^2) = {Exact.Root(v.Sq)}`" : tool.Index == 1 ? (v.X == 0 ? $"`m_{a}{d}` is not defined" : $"`m_{a}{d} = {Sub(v.Y)}/{Sub(v.X)}" + (Slope(v) == $"{v.Y}/{v.X}" ? "`" : $" = {Slope(v)}`")) : $"`M_{a}{c}{Mid(p[0], p[2])}`{Apart}`M_{b}{d}{Mid(p[1], p[3])}`";
        }

        // ---- the scene
        void Clear() { for (int i = 0; i < 4; i++) seen[i] = false; drags[0] = drags[1] = false; guide.Visible = false; letters = "ABCD"; measured = false; Readings.Clear(); flock = false; mark = null; }
        bool flock; (Pt at, Pt u, Pt v)? mark;
        void Corners(string names, params Pt[] at) { letters = names.PadRight(4, '?'); for (int i = 0; i < 4; i++) { seen[i] = i < at.Length; p[i] = at[Math.Min(i, at.Length - 1)]; } }
        void Hold(int i) { drags[i] = true; int c = i == 0 ? 3 : 2; sx[i].Value = p[c].X; sy[i].Value = p[c].Y; }
        void Measuring(int by) { measured = true; tool.Index = by; Chips(); }

        void Work()
        {
            Clear(); atRounds = true; Corners("ABCD", start[round]); if (kept.Contains(round)) { p[2] = done[round][2]; p[3] = done[round][3]; } Hold(0); if (round > 0) Hold(1); Measuring(tool.Index); flock = true;
            Message = kept.Contains(round) ? (round < 3 ? "This camp is done. Press Next camp." : "All four camps are done. Go to the questions.")
                : new[] { "Camp 1. The posts A, B and C stand already. Move D so that ABCD is a parallelogram.", "Camp 2. The farmer wants a rectangle on the side AB. Move C and D.", "Camp 3. Now a rhombus that is not a square: four equal sides, but no right angles.", "Camp 4. The last camp must be a square on the side AB." }[round];
        }
        readonly Pt[][] done = new Pt[4][];

        void Draw()
        {
            bool all = seen.All(x => x), simple = all && Proper; camp.Visible = simple; if (simple) camp.Points = p.Select(q => ((double)q.X, (double)q.Y)).ToArray();
            double mx = p.Where((_, i) => seen[i]).Average(q => q.X), my = p.Where((_, i) => seen[i]).Average(q => q.Y); int by = tool.Index;
            string Tone(int i) => !measured || by == 2 ? Plain : by == 0 ? (Enumerable.Range(0, 4).First(j => Same(i, j)) is int k && Enumerable.Range(0, 4).Count(j => Same(i, j)) > 1 ? new[] { One, Two, Three, Three }[k] : Plain) : Level(i & 1) ? new[] { One, Two }[i & 1] : Plain;
            for (int i = 0; i < 4; i++)
            {
                var q = p[i]; posts[i].Visible = spots[i].Visible = seen[i]; posts[i].At = new V3(q.X, 0, q.Y); spots[i].To(q.X, q.Y); spots[i].Name.Text = $"`{letters[i]}{q.Text}`"; spots[i].Name.Side = Math.Atan2(q.Y - my, q.X - mx) * 180 / Math.PI;
                var v = V(i); bool side = seen[i] && seen[(i + 1) % 4] && v.Sq > 0; double long1 = Math.Sqrt(v.Sq), turn = Math.Atan2(v.Y, v.X) * 180 / Math.PI;
                fences[i].Visible = rims[i].Visible = side; fences[i].At = new V3(q.X, 0, q.Y); fences[i].Turn = new V3(0, -turn, 0); fences[i]["Rails"].Scale = new V3(Math.Max(0.01, long1), 1, 1); rims[i].To((q.X, q.Y), (q.X + v.X, q.Y + v.Y)); rims[i].Colour = Tone(i);
                sides[i].Visible = side && measured && by < 2; sides[i].Colour = Tone(i); sides[i].To(q.X + v.X / 2.0, q.Y + v.Y / 2.0); sides[i].Side = turn - 90; sides[i].Text = by == 0 ? $"`{Exact.Root(v.Sq)}`" : v.X == 0 ? "upright" : $"`{Slope(v)}`";
                squares[i].Visible = all && measured && by == 1 && simple && Dot(V(i), V((i + 3) % 4)) == 0; if (squares[i].Visible) squares[i].Points = Corner(q.X, q.Y, v.X, v.Y, -V((i + 3) % 4).X, -V((i + 3) % 4).Y, 0.45);
                double t = time * 0.23 + i * 1.7, pull = 0.33 + 0.06 * Math.Sin(t); sheep[i].Visible = flock && simple && !(measured && by == 2); sheep[i].At = new V3(mx + (q.X - mx) * pull + 0.25 * Math.Cos(t * 1.3), 0, my + (q.Y - my) * pull + 0.2 * Math.Sin(t)); sheep[i].Turn = new V3(0, i * 97 + 40 * Math.Sin(t), 0);
            }
            for (int i = 0; i < 2; i++)
            {
                bool on = all && measured && by == 2; Pt a = p[i], b = p[i + 2]; diagonals[i].Visible = halves[i].Visible = on; middles[i].Visible = on && !(i == 1 && Halved); diagonals[i].To((a.X, a.Y), (b.X, b.Y)); double cx = (a.X + b.X) / 2.0, cy = (a.Y + b.Y) / 2.0;
                middles[i].To(cx, cy); middles[i].Name.Text = Halved ? "`M`" : $"`M_{letters[i]}{letters[i + 2]}`"; middles[i].Name.Side = i == 0 ? 0 : 180; middles[i].Name.Pixels = 14;
                halves[i].Text = $"`{letters[i]}{letters[i + 2]} = {Exact.Root((b - a).Sq)}`"; halves[i].To(cx + (b.X - a.X) * 0.27, cy + (b.Y - a.Y) * 0.27); halves[i].Side = Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI - 90;
            }
            if (mark != null) { var m = mark.Value; squares[0].Visible = true; squares[0].Points = Corner(m.at.X, m.at.Y, m.u.X, m.u.Y, m.v.X, m.v.Y, 0.45); }
            for (int i = 0; i < 2; i++) { var q = p[i == 0 ? 3 : 2]; grips[i].Visible = drags[i]; plane.Put(grips[i], q.X, q.Y); }
        }

        protected override void Tick(double dt) { time += dt; plane.Fill(70, 58); Lean(Scene); pump["Wheel"].Turn = new V3(0, 0, time * 60 % 360); Draw(); }

        protected override Cell[] Measure()
        {
            if (!atRounds) { Message = "Press Back to the camps first."; return null; }
            if (kept.Contains(round)) { Message = "This camp is recorded already."; return null; }
            string goal = Goals[round];
            if (!Proper) { Message = "The fence must go round from A to B to C to D without crossing itself or bending inwards."; return null; }
            if (!Is(round))
            {
                Message = round == 2 && Para && Same(0, 1) ? "This is a square, and the farmer wants a rhombus without right angles." : round == 3 && Is(2) ? "All four sides are equal, but the angles are not 90°." : round == 3 && Is(1) ? "This is a rectangle, but the sides are not all equal yet."
                    : Para ? $"This is a parallelogram, but not a {goal} yet." : $"It may look right, but this is not a {goal} yet. Look at the chips that say no."; return null;
            }
            if (!Proves(round, tool.Index)) { Message = NotEnough[round, tool.Index]; return null; }
            kept.Add(round); done[round] = p.ToArray(); Message = $"Proved: {Proofs[round, tool.Index].Substring(0, 1).ToLower()}{Proofs[round, tool.Index].Substring(1)}. " + (round < 3 ? "Press Next camp." : "Go to the questions.");
            return new Cell[] { goal, "`" + string.Join("` `", p.Select(q => q.Text)) + "`", Proofs[round, tool.Index] };
        }

        // ---- values
        int Pick(int low, int high) => Random.Next(low, high + 1);
        static bool In(Pt q) => Math.Abs(q.X) <= 7 && q.Y >= -4 && q.Y <= 5;
        static Pt Left(Pt v) => new Pt(-v.Y, v.X);

        void Choose()
        {
            for (int goal = 0; goal < 4; goal++)
            {
                Pt a, b, d, c; int guard = 0;
                do
                {
                    var bases = goal == 0 ? new[] { (4, 1), (5, 1), (4, -1), (5, -1), (6, 1), (5, 2) } : goal == 1 ? new[] { (4, 2), (6, 2), (6, 3), (4, -2), (6, -2), (6, -3) } : goal == 2 ? new[] { (5, 1), (4, 1), (5, -1), (4, -1), (5, 0) } : new[] { (4, 1), (4, -1), (3, 2), (5, 1), (4, 2), (5, -1) };
                    var (x, y) = bases[Random.Next(bases.Length)]; var v = new Pt(x, y); a = new Pt(Pick(-6, 2), Pick(-4, 0)); b = a + v; var w = goal == 0 ? new Pt(Pick(-2, 3), Pick(3, 5)) : new Pt(0, 4);
                    p[0] = a; p[1] = b; c = b + (goal == 0 ? w : new Pt(1, 4)); d = a + (goal == 0 ? w + new Pt(Random.Next(2) == 0 ? -2 : 2, Random.Next(2) * -1) : new Pt(-1, 3)); p[2] = c; p[3] = d;
                }
                while (guard++ < 5000 && (!In(b) || !In(c) || !In(d) || !Proper || Para || (goal == 0 ? !In(a + (c - b)) || Cross(b - a, c - b) < 12 : !Possible(goal, a, b))));
                start[goal] = new[] { a, b, c, d };
            }
        }
        /// <summary>Is there a camp of this shape on AB that is large enough and fits on the map?</summary>
        static bool Possible(int goal, Pt a, Pt b)
        {
            var v = b - a; for (int x = -7; x <= 7; x++) for (int y = -9; y <= 9; y++)
                { var w = new Pt(x, y); if (Cross(v, w) < 11 || !In(a + w) || !In(b + w)) continue; bool right = Dot(v, w) == 0, same = v.Sq == w.Sq; if (goal == 1 ? right && !same : goal == 2 ? same && !right : right && same) return true; }
            return false;
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atRounds = false; set(); Message = say; };

        void Ask()
        {
            Pt P, Q, R, S; do { P = new Pt(Pick(-7, 4), Pick(-4, 3)); Q = P + new Pt(Pick(3, 7), Pick(-2, 2)); R = Q + new Pt(Pick(-3, 3), Pick(3, 6)); S = P + (R - Q); } while (!In(Q) || !In(R) || !In(S) || Cross(Q - P, R - Q) < 12 || Dot(Q - P, R - Q) == 0 || S.X == S.Y || Q.Y == P.Y || R.X == Q.X);
            Questions.Add(new Question
            {
                Concept = "Fourth corner of a parallelogram", Marks = 2, Level = 2, Ask = $"PQRS, in that order, is a parallelogram with `P{P.Text}`, `Q{Q.Text}` and `R{R.Text}`. Determine the coordinates of S.",
                Reply = Reply.Point(S.X, S.Y), Working = () => new[] { $"The diagonals bisect each other. Midpoint of PR: `{Point(new Fraction(P.X + R.X, 2), new Fraction(P.Y + R.Y, 2))}`", $"`x_S = {P.X} + {Sub(R.X)} - {Sub(Q.X)} = {S.X}` and `y_S = {P.Y} + {Sub(R.Y)} - {Sub(Q.Y)} = {S.Y}`", $"`S{S.Text}`" },
                Show = Look("How do you walk from Q to R? Walk the same way from P. That side is parallel to QR and just as long.", () => Corners("PQR", P, Q, R)), Prove = Look("The diagonals have the same midpoint.", () => { Corners("PQRS", P, Q, R, S); Measuring(2); })
            }.Known("wrong-order", (P + Q - R).Text, "The order of the letters matters. S is a neighbour of P and of R, not of Q.").Known("order-prq", (Q + R - P).Text, "The order of the letters matters. S lies opposite Q.").Known("middle", Point(new Fraction(P.X + R.X, 2), new Fraction(P.Y + R.Y, 2)), "That is the midpoint of the diagonal PR. S lies on the other side of it, opposite Q."));

            Pt K, L, M, N; do { int h = Pick(1, 3), v = Pick(1, 3) * (Random.Next(2) * 2 - 1), a = Pick(1, 3), b = Pick(1, 3); var u = new Pt(h * a, v * a); var w = new Pt(-v * b, h * b); K = new Pt(Pick(-7, 5), Pick(-4, 3)); L = K + u; M = L + w; N = K + w; if (Gcd(h, v) != 1 || a == b || h == Math.Abs(v) || u.Sq < 9 || w.Sq < 9) M = new Pt(99, 0); } while (!In(L) || !In(M) || !In(N));
            Fraction g1 = new Fraction(L.Y - K.Y, L.X - K.X), g2 = new Fraction(M.Y - L.Y, M.X - L.X);
            Questions.Add(new Question
            {
                Concept = "Prove that a camp is a rectangle", Marks = 4, Level = 2, Ask = $"KLMN is a parallelogram with `K{K.Text}`, `L{L.Text}` and `M{M.Text}`. Complete the proof that KLMN is a rectangle.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`m_KL =` [0] | gradient formula", $"`m_LM = ({M.Y} - {Sub(L.Y)})/({M.X} - {Sub(L.X)}) = {g2}` | gradient formula", "`m_KL * m_LM =` [1] |", "`K hat(L) M = 90°` | [2]", "KLMN is a rectangle | [3]" },
                    All = new[]
                    {
                        new Gap(new[] { $"`{g1}`", $"`{-g1}`", $"`{1 / g1}`", $"`{-1 / g1}`" }.Distinct().ToArray()) { Help = "Subtract the `y`-values, and divide by the difference of the `x`-values in the same order." },
                        new Gap("`-1`", "`1`", "`0`") { Help = "Multiply the two gradients." },
                        new Gap("product of gradients is `-1`", "opposite sides of a parallelogram", "the gradients are equal") { Help = "How do gradients show an angle of 90°?" },
                        new Gap("parallelogram with one angle of 90°", "four equal sides", "diagonals bisect each other") { Help = "KLMN is a parallelogram already. What more do you know now?" }
                    }
                },
                Why = "A parallelogram with one right angle has four right angles, so it is a rectangle.",
                Show = Look("Look at the corner at L. It looks like 90°, but you must prove it.", () => Corners("KLMN", K, L, M, N)), Prove = Look("The gradients show that every corner is a right angle.", () => { Corners("KLMN", K, L, M, N); Measuring(1); })
            });

            var (lx, ly, mx, my) = new[] { (5, 0, 3, 4), (5, 0, -3, 4), (4, 3, 0, 5), (5, 0, 4, 3) }[Random.Next(3)]; Pt E = new Pt(-2, -2), F = E + new Pt(lx, ly), G = F + new Pt(mx, my), H = E + new Pt(mx, my);
            Questions.Add(new Question
            {
                Concept = "Which proof is enough", Marks = 1, Level = 2, Ask = "A learner measures the four sides of a camp EFGH. Each side is 5 units long, so it is a rhombus. Which ONE extra fact proves that the camp is a square?",
                Options = new[] { "The diagonals are equally long", "The diagonals bisect each other", "The diagonals are perpendicular", "The opposite sides are parallel" },
                Why = "The other three facts are true for every rhombus, also for one that leans over. Only in a square are the diagonals of a rhombus equal.",
                Slips = { new Slip { Option = 1, Code = "true-for-parallelogram", Help = "That is true in every parallelogram." }, new Slip { Option = 2, Code = "true-for-rhombus", Help = "That is true in every rhombus." }, new Slip { Option = 3, Code = "true-for-parallelogram", Help = "That is true in every parallelogram." } },
                Show = Look("This camp has four sides of 5 units, but it is not a square. What is different from a square?", () => { Corners("EFGH", E, F, G, H); Measuring(0); }), Prove = Look("In this rhombus the diagonals bisect each other at 90°, but they are not equal. So it is not a square.", () => { Corners("EFGH", E, F, G, H); Measuring(2); })
            });

            Pt A, B, C; do { int h = Pick(1, 3), v = Pick(1, 3) * (Random.Next(2) * 2 - 1), a = Pick(1, 3), b = Pick(1, 3); A = new Pt(Pick(-7, 7), Pick(-4, 5)); var u = new Pt(h * a, v * a); B = A + u; C = B + new Pt(-v * b, h * b); if (Gcd(h, v) != 1 || h == Math.Abs(v) || u.Sq < 8 || h * h * b * b + v * v * b * b < 8) C = new Pt(99, 0); } while (!In(B) || !In(C) || C.X == 0 || C.X == C.Y);
            Fraction s1 = new Fraction(B.Y - A.Y, B.X - A.X);
            Questions.Add(new Question
            {
                Concept = "A right angle gives an unknown", Marks = 3, Level = 3, Ask = $"Three posts stand at `A{A.Text}`, `B{B.Text}` and `C(k ; {C.Y})`. The angle `A hat(B) C` is 90°. Calculate the value of `k`.",
                Reply = Reply.Exact(C.X), Working = () => new[] { $"`m_AB = ({B.Y} - {Sub(A.Y)})/({B.X} - {Sub(A.X)}) = {s1}`, so `m_BC = {-1 / s1}`", $"`({C.Y} - {Sub(B.Y)})/(k - {Sub(B.X)}) = {-1 / s1}`", $"`k - {Sub(B.X)} = {C.X - B.X}`, so `k = {C.X}`" },
                Show = Look("C stands somewhere on the dashed line. The corner at B must be 90°.", () => { Corners("AB", A, B); guide.To((-8, C.Y), (8, C.Y)); guide.Visible = true; }), Prove = Look("The product of the gradients of AB and BC is −1.", () => { Corners("ABC", A, B, C); guide.To((-8, C.Y), (8, C.Y)); guide.Visible = true; mark = (B, A - B, C - B); })
            }.Known("collinear", (B.X + (C.Y - B.Y) / s1).ToString(), "Then A, B and C would lie on one straight line. Use the gradient of a perpendicular line.").Known("only-turned-over", (B.X + (C.Y - B.Y) * s1).ToString(), "You turned the gradient over, but its sign must change too.").Known("forgot-b", (C.X - B.X).ToString(), "That is `k` less the `x`-value of B. One more step."));

            Pt W, X, Y, Z; int m1, m2, unit; do { int h = Pick(1, 3), v = Pick(1, 3) * (Random.Next(2) * 2 - 1); m1 = Pick(1, 4); m2 = Pick(1, 4); unit = h * h + v * v; W = new Pt(Pick(-7, 5), Pick(-4, 3)); X = W + new Pt(h * m1, v * m1); Y = X + new Pt(-v * m2, h * m2); Z = W + new Pt(-v * m2, h * m2); if (Gcd(h, v) != 1 || m1 == m2 || IsSquare(unit) || h == Math.Abs(v) || Math.Min(m1, m2) * Math.Sqrt(unit) < 2.9) Y = new Pt(99, 0); } while (!In(X) || !In(Y) || !In(Z));
            long r1 = (X - W).Sq, r2 = (Y - X).Sq; int area = m1 * m2 * unit;
            Questions.Add(new Question
            {
                Concept = "Area of a rectangle", Marks = 3, Level = 2, Unit = "units²", Ask = $"The rectangle WXYZ has corners `W{W.Text}`, `X{X.Text}` and `Y{Y.Text}`. Calculate its area.",
                Reply = Reply.Exact($"{area}"), Working = () => new[] { $"`WX = sqrt({Sub(X.X - W.X)}^2 + {Sub(X.Y - W.Y)}^2) = sqrt({r1})`", $"`XY = sqrt({Sub(Y.X - X.X)}^2 + {Sub(Y.Y - X.Y)}^2) = sqrt({r2})`", $"Area `= sqrt({r1}) * sqrt({r2}) = {area}` units²" },
                Show = Look("Area is length times breadth. Find the length of two sides that meet.", () => Corners("WXYZ", W, X, Y, Z)), Prove = Look("Multiply the two different lengths.", () => { Corners("WXYZ", W, X, Y, Z); Measuring(0); })
            }.Known("triangle", new Fraction(area, 2).ToString(), "That is the area of triangle WXY, half of the rectangle.").Known("no-roots", (r1 * r2).ToString(), "You multiplied the squares of the lengths. Take the roots first.").Known("added", (r1 + r2).ToString(), "That is the square of the diagonal. Area is length times breadth."));

            // A kite with the line AC as its axis of symmetry: D is the reflection of B.
            Pt a1, b1, c1, d1; do { var (h, v) = new[] { (1, 1), (1, 2), (-1, 2), (-1, 1), (0, 1) }[Random.Next(5)]; var u = new Pt(h, v); var w = new Pt(v, -h); int k = Pick(3, 8), j = Pick(1, 5), n = Pick(1, 4); a1 = new Pt(Pick(-5, 5), Pick(-4, 0)); c1 = a1 + new Pt(u.X * k, u.Y * k); var foot = a1 + new Pt(u.X * j, u.Y * j); b1 = foot + new Pt(w.X * n, w.Y * n); d1 = foot - new Pt(w.X * n, w.Y * n); if (j >= k || 2 * j == k || (b1 - d1).Sq < 14 || (c1 - a1).Sq < 20 || Dot(b1 - a1, c1 - b1) == 0 || Math.Abs(k - 2 * j) < 2) c1 = new Pt(99, 0); } while (!In(b1) || !In(c1) || !In(d1));
            bool ready = false; Pt begin = d1 + new Pt(d1.X > -5 ? -2 : 1, d1.Y > 0 ? -2 : 2);
            Questions.Add(new Question
            {
                Concept = "Build a kite", Marks = 2, Level = 3, Uses = new[] { "dx", "dy" }, Ask = $"The posts `A{a1.Text}`, `B{b1.Text}` and `C{c1.Text}` stand already. Move D so that ABCD is a kite with `AB = AD` and `CB = CD`. Press Show me first.",
                Check = () => !ready || atRounds || !drags[0] ? Verdict.Unread("Press Show me in the scene first, and then move D.") : (p[3] - p[0]).Sq == (p[1] - p[0]).Sq && (p[3] - p[2]).Sq == (p[1] - p[2]).Sq ? (p[3] - p[1]).Sq > 0 ? Verdict.Right() : Verdict.Wrong("on-b", "D stands on B. It must stand on the other side of AC.") : Para ? Verdict.Wrong("parallelogram", "That is a parallelogram. In a kite two sides that meet are equal.") : (p[3] - p[0]).Sq == (p[1] - p[0]).Sq || (p[3] - p[2]).Sq == (p[1] - p[2]).Sq ? Verdict.Wrong("one-pair", "One pair of sides is equal. The other pair must be equal too.", 0.5) : Verdict.Wrong("not-kite", "The line AC is the mirror. Where is the reflection of B?"),
                Solve = () => { Look("", () => { Corners("ABCD", a1, b1, c1, d1); Hold(0); })(); ready = true; }, Why = $"D is the reflection of B in the line AC: `D{d1.Text}`. `AB = AD = {Exact.Root((b1 - a1).Sq)}` and `CB = CD = {Exact.Root((b1 - c1).Sq)}`.",
                Show = () => { Look("Drag the red post D. Which line is the mirror of a kite?", () => { Corners("ABCD", a1, b1, c1, begin); Hold(0); })(); ready = true; }, Prove = Look("In a kite the diagonals are perpendicular, but only one of them is bisected.", () => { Corners("ABCD", a1, b1, c1, d1); Measuring(2); })
            });
        }
    }
}
