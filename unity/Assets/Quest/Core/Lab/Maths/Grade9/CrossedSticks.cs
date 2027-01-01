using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// Two sticks cross at O, and a string goes around their ends: the sticks are the diagonals of a quadrilateral. The learner decides three things only: how the sticks
    /// cut each other, whether they are equally long, and whether they cross at 90°. These three facts give the parallelogram, rhombus, rectangle, square and kite.
    /// </summary>
    public class CrossedSticks : MathsActivity
    {
        enum Form { None, Parallelogram, Rhombus, Rectangle, Square, Kite }
        static readonly string[] Names = { "no special name", "parallelogram", "rhombus", "rectangle", "square", "kite" };
        static readonly string[] Asked = { "", "The opposite sides are equal. Not all four sides are equal, and no corner is 90°.", "All four sides are equal, but no corner is 90°.", "All four corners are 90°, but not all four sides are equal.", "All four sides are equal, and all four corners are 90°.", "AB and AD are equal. CB and CD are equal too, but longer." };
        static readonly string[] Cuts = { "at any place", "only BD into two equal parts", "both sticks into two equal parts" }, Sizes = { "different lengths", "equally long" }, Turns = { "not at 90°", "at 90°" };
        static readonly string[] Paper = { "93C5FD", "F2B134", "7FC8E8", "86D3AE", "C4B5FD", "F59E8B" };
        Form[] orders; int round; bool guest; readonly bool[] done = new bool[5]; (int cut, int size, int turn) shown; LabChoice cut, size, turn; double ao, oc, bo, od, angle; EuclidBoard board; EuclidPin A, B, C, D, O; EuclidPin[] corner; readonly Prop[] sticks = new Prop[2]; Prop knot; readonly EuclidPiece[] paper = new EuclidPiece[4]; EuclidMark[] sides, halves; EuclidAngle[] at; EuclidAngle atO; int x, p1, q1, p2, q2, m, n, c, a1, a2, a3;

        public override string Id => "crossed-sticks";
        public override string Title => "Two sticks make a shape";
        public override string Topic => Grade9Maths.Shapes;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the diagonals of a quadrilateral decide whether it is a parallelogram, a rhombus, a rectangle, a square or a kite.";
        public override string[] Method => new[]
        {
            "Lerato builds kites. Two sticks AC and BD cross at O, and a string goes around their ends. The sticks are the diagonals of ABCD.", "You decide three things: how the sticks cut each other, if they are equally long, and if they cross at 90°.",
            "Customers describe the shape that they want. Sides with the same marks are equal, and a small square shows a corner of 90°.", "When the shape is right, record it. Do all five orders, and compare the diagonals in your table."
        };
        public override string Model => "The sticks are lines without a thickness. The pictures are examples: other lengths give the same kind of shape.";
        public override string[] DataSheet => new[] { "Diagonal: a line from one corner to the opposite corner.", "To bisect means to cut into two equal parts.", "Parallelogram: the opposite sides are parallel and equal, and the opposite angles are equal.", "The angles of every quadrilateral add up to 360°." };

        bool Done => done[round]; (int cut, int size, int turn) Now => guest ? shown : (cut.Index, size.Index, turn.Index);
        static Form Of((int cut, int size, int turn) s) => s.cut == 2 ? s.size == 1 ? s.turn == 1 ? Form.Square : Form.Rectangle : s.turn == 1 ? Form.Rhombus : Form.Parallelogram : s.cut == 1 && s.turn == 1 ? Form.Kite : Form.None;
        protected override void Build()
        {
            orders = new[] { Form.Parallelogram }.Concat(new[] { Form.Rhombus, Form.Rectangle }.OrderBy(_ => Random.Next())).Concat(new[] { Form.Kite, Form.Square }).ToArray(); Choose(); Scene.Room = "EuclidKiteShop"; for (int i = 0; i < 2; i++) sticks[i] = Scene.Add("EuclidStick"); knot = Scene.Add("EuclidKnot"); board = new EuclidBoard(Scene, -4.6, 4.6, -4.4, 4.4) { Top = 64, Bottom = 62 };
            A = board.Pin("A", 0, 3); B = board.Pin("B", -3, 0); C = board.Pin("C", 0, -3); D = board.Pin("D", 3, 0); O = board.Pin("O", 0, 0); corner = new[] { A, B, C, D }; for (int i = 0; i < 4; i++) { paper[i] = board.Piece("FFFFFF", O, corner[i], corner[(i + 1) % 4]); paper[i].Lift = -0.45; paper[i].Thick = 0.03; } var frame = board.Band(EuclidBoard.Ink, A, B, C, D, A); frame.Line.Pixels = 3;
            sides = Enumerable.Range(0, 4).Select(i => board.Equal(corner[i], corner[(i + 1) % 4])).ToArray(); halves = new[] { board.Equal(A, O, 3, EuclidBoard.Red), board.Equal(O, C, 3, EuclidBoard.Red), board.Equal(B, O, 3, EuclidBoard.Blue), board.Equal(O, D, 3, EuclidBoard.Blue) }; at = Enumerable.Range(0, 4).Select(i => board.Angle(corner[(i + 3) % 4], corner[i], corner[(i + 1) % 4], EuclidBoard.Green, () => "")).ToArray(); atO = board.Angle(A, O, B, EuclidBoard.Red, () => $"{Num(angle, 0)}°");
            cut = Choice("cut", "The sticks cut each other", Cuts, Changed); size = Choice("size", "The sticks have", Sizes, Changed); turn = Choice("turn", "The sticks cross", Turns, Changed); foreach (var q in new[] { cut, size, turn }) q.Visible = () => !guest && !Done; Button("next", "Next order", () => { round = Math.Min(4, round + 1); Tell(); }, true).Visible = () => !guest && Done && round < 4; Button("back", "Back to my order", () => { guest = false; Put(); Tell(); }, true).Visible = () => guest;
            Read("Shape", () => guest ? "?" : Done ? Names[(int)orders[round]] : "?"); Read("Angle at O", () => guest ? "?" : $"{Num(Turn(Now), 0)}°"); Formula = () => { var s = Now; return $"`AO {(s.cut == 2 ? "=" : "!=")} OC`, `BO {(s.cut > 0 ? "=" : "!=")} OD`, `AC {(s.size == 1 ? "=" : "!=")} BD`"; };
            Table.Columns = new[] { new Column("Shape"), new Column("Bisect each other?"), new Column("Equally long?"), new Column("At 90°?") }; Table.Needed = 5; var w = Want(Now); (ao, oc, bo, od, angle) = w; Tell(); Ask();
        }
        void Choose()
        {
            do { p1 = Random.Next(2, 5); p2 = Random.Next(1, 5); x = Random.Next(10, 31); q1 = Random.Next(1, 7) * 5; q2 = 180 - (p1 + p2) * x - q1; } while (p1 == p2 || q2 < 5 || q2 > 60 || p1 * x + q1 == 90 || p1 * x + q1 < 35 || p2 * x + q2 < 35 || ((p1 - p2) * x + q1 - q2) == 0 || (q2 - q1) % (p1 - p2) == 0 && (q2 - q1) / (p1 - p2) == x);
            (m, n, c) = new[] { (3, 4, 5), (4, 3, 5), (6, 8, 10), (8, 6, 10), (5, 12, 13), (12, 5, 13), (9, 12, 15), (12, 9, 15) }[Random.Next(8)]; do { a1 = Random.Next(60, 121); a2 = Random.Next(60, 121); a3 = Random.Next(60, 121); } while (a1 == a2 || a2 == a3 || a1 == a3 || 360 - a1 - a2 - a3 < 50 || 360 - a1 - a2 - a3 > 140);
        }
        static double Turn((int cut, int size, int turn) s) => s.turn == 1 ? 90 : 62;
        static (double, double, double, double, double) Want((int cut, int size, int turn) s) { double a = 3.6, b = s.size == 1 ? 3.6 : 2.3; return s.cut == 2 ? (a, a, b, b, Turn(s)) : s.cut == 1 ? (a * 0.62, a * 1.38, b, b, Turn(s)) : (a * 0.75, a * 1.25, b * 1.2, b * 0.8, Turn(s)); }

        // ---- the orders
        void Put() { if (!Done) return; var f = orders[round]; cut.Index = f == Form.Kite ? 1 : 2; size.Index = f == Form.Rectangle || f == Form.Square ? 1 : 0; turn.Index = f == Form.Parallelogram || f == Form.Rectangle ? 0 : 1; }
        void Changed() { if (!guest) Message = Of(Now) == orders[round] ? "This is what the customer wants. Record it." : "Order " + (round + 1) + ". " + Asked[(int)orders[round]]; }
        void Tell() { Message = Done ? $"This shape is a {Names[(int)orders[round]]}. " + (round < 4 ? "Go to the next order." : "All five orders are ready. Compare the columns of your table. Then go to the questions.") : "Order " + (round + 1) + ". " + Asked[(int)orders[round]]; }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your order first."; return null; } if (Done) { Tell(); return null; } var want = orders[round]; var got = Of(Now); if (got != want) { Message = Hint(want, got); return null; }
            string name = Names[(int)want], all = cut.Index == 2 ? "yes" : "no, only BD is bisected", same = want == Form.Kite ? "it doesn't matter" : size.Index == 1 ? "yes" : "no", right = turn.Index == 1 ? "yes" : "no"; done[round] = true; Tell(); return new Cell[] { char.ToUpperInvariant(name[0]) + name.Substring(1), all, same, right };
        }
        static string Hint(Form want, Form got) => want == Form.Kite ? "Compare AB with AD, and CB with CD. The marks show which sides are equal." : got == Form.None || got == Form.Kite ? "The opposite sides are not equal yet. Look at the two parts of each stick." : got == Form.Square ? "This shape has four equal sides AND four corners of 90°. The customer doesn't want both." : want == Form.Rhombus || want == Form.Square && got == Form.Rectangle ? "Not all four sides are equal yet. What is the angle between the sticks?" : want == Form.Rectangle || want == Form.Square ? "The corners are not 90° yet. Compare the lengths of the two sticks." : got == Form.Rhombus ? "Here all four sides are equal. The customer wants two lengths." : "Here the corners are 90°. The customer doesn't want that.";

        protected override void Tick(double dt)
        {
            var (wa, wc, wb, wd, wt) = Want(Now); double f = dt == 0 ? 1 : Math.Min(1, dt * 7); double Go(double v, double w) => Math.Abs(w - v) < 0.004 * Math.Max(1, Math.Abs(w)) ? w : v + (w - v) * f; ao = Go(ao, wa); oc = Go(oc, wc); bo = Go(bo, wb); od = Go(od, wd); angle = Go(angle, wt); bool still = ao == wa && oc == wc && bo == wb && od == wd && angle == wt;
            double up = (oc - ao) / 2, w = (90 + angle) * Math.PI / 180; O.To(0, up); A.To(0, up + ao); C.To(0, up - oc); B.To(bo * Math.Cos(w), up + bo * Math.Sin(w)); D.To(-od * Math.Cos(w), up - od * Math.Sin(w)); A.Side = 90; C.Side = 270; B.Side = 180; D.Side = 0; O.Side = 20; atO.Square = true;
            var s = Now; var long4 = Enumerable.Range(0, 4).Select(i => EuclidBoard.Length(corner[i].At, corner[(i + 1) % 4].At)).ToArray(); int group = 0; var seen = new int[4]; for (int i = 0; i < 4; i++) { if (seen[i] > 0) continue; var same = Enumerable.Range(0, 4).Where(j => Math.Abs(long4[j] - long4[i]) < 1e-6).ToArray(); if (same.Length < 2) continue; group++; foreach (int j in same) seen[j] = group; } for (int i = 0; i < 4; i++) { sides[i].Visible = still && seen[i] > 0; sides[i].Count = Math.Max(1, seen[i]); at[i].Visible = still && Math.Abs(at[i].Size - 90) < 1e-6; }
            halves[0].Visible = halves[1].Visible = still && s.cut == 2; halves[2].Visible = halves[3].Visible = still && s.cut > 0; board.Lay(sticks[0], "Stick", A, C, -0.04); board.Lay(sticks[1], "Stick", B, D, 0.02); knot.At = board.Plane.At(O.X, O.Y, 0.06); var form = Of(s); foreach (var q in paper) { q.Visible = guest || Done || form == orders[round]; q.Colour = Paper[(int)form]; } board.Update();
        }

        // ---- the questions
        Action Look(string say, int c, int s, int t) => () => { guest = true; shown = (c, s, t); Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Diagonals that are equal and bisect each other", Marks = 1, Level = 1, Ask = "The diagonals of a quadrilateral bisect each other. They are equally long, but they do not cross at 90°. Which shape is it?", Options = new[] { "A rectangle", "A rhombus", "A square", "A kite" }, Why = "Look at the row of the rectangle in your table.", Slips = { new Slip { Option = 1, Code = "properties-mixed-up", Help = "The diagonals of a rhombus cross at 90°." }, new Slip { Option = 2, Code = "properties-mixed-up", Help = "The diagonals of a square also cross at 90°." } }
            });
            Questions.Add(new Question
            {
                Concept = "Properties of quadrilaterals", Marks = 2, Level = 1, Ask = "Choose the name that fits each description best.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Description", "Shape" }, Rows = new[] { "The diagonals bisect each other at 90°, but they are not equally long. | [0]", "Only one diagonal is bisected, and they cross at 90°. | [1]", "The diagonals bisect each other at 90°, and they are equally long. | [2]", "Only one pair of opposite sides is parallel. | [3]" },
                    All = new[] { new Gap("rhombus", "square", "kite", "rectangle") { Help = "Which shape has four equal sides, but no corners of 90°?" }, new Gap("kite", "rhombus", "trapezium", "parallelogram") { Help = "In every parallelogram BOTH diagonals are bisected." }, new Gap("square", "rhombus", "rectangle", "kite") { Help = "This shape has all three properties of your table." }, new Gap("trapezium", "parallelogram", "kite", "rhombus") { Help = "A parallelogram has two pairs of parallel sides." } }
                },
                Why = "Ask three questions: do the diagonals bisect each other, are they equally long, and do they cross at 90°?", Show = Look("Here both sticks are bisected, and they cross at 90°. Compare their lengths.", 2, 0, 1)
            });
            string E(int p, int q) => $"{(p == 1 ? "" : p.ToString())}x + {q}"; Questions.Add(new Question
            {
                Concept = "Angles of a parallelogram", Marks = 3, Level = 2, Ask = $"ABCD is a parallelogram with `hat(A) = ({E(p1, q1)})°` and `hat(B) = ({E(p2, q2)})°`. Calculate `x`.", Reply = Reply.Exact($"{x}"), Slips = { new Slip { Code = "adjacent-angles-equal", Typed = () => new Fraction(q2 - q1, p1 - p2).ToString(), Help = "A and B are not opposite angles. They lie between parallel sides." }, new Slip { Code = "sum-360", Typed = () => new Fraction(360 - q1 - q2, p1 + p2).ToString(), Help = "All FOUR angles add up to 360°. What do two angles next to each other add up to?" } }, Working = () => new[] { $"`({E(p1, q1)}) + ({E(p2, q2)}) = 180` ({R.CoInt("AD ∥ BC")})", $"`{p1 + p2}x + {q1 + q2} = 180`", $"`{p1 + p2}x = {180 - q1 - q2}`", $"`x = {x}`" }, Show = Look("AD is parallel to BC. What kind of angles are A and B?", 2, 0, 0)
            });
            Questions.Add(new Question
            {
                Concept = "Side of a rhombus from its diagonals", Marks = 2, Level = 3, Unit = "cm", Ask = $"The diagonals of a rhombus ABCD are {2 * m} cm and {2 * n} cm long. Calculate the length of AB.", Reply = Reply.Exact($"{c}"), Slips = { new Slip { Code = "whole-diagonals", Typed = () => $"{2 * c}", Help = "Triangle AOB has only HALF of each diagonal." }, new Slip { Code = "sides-added", Typed = () => $"{m + n}", Help = "Add the SQUARES of the two sides." } }, Working = () => new[] { $"`AO = {m}` and `BO = {n}`, and `A hat(O) B = 90°` ({R.RhombusDiags})", $"`AB^2 = {m}^2 + {n}^2 = {c * c}`", $"`AB = {c}` cm" }, Show = Look("The sticks make four triangles with a right angle at O.", 2, 0, 1)
            });
            Questions.Add(new Question
            {
                Concept = "Sum of the angles of a quadrilateral", Marks = 2, Level = 2, Unit = "°", Ask = $"Three angles of a quadrilateral are {a1}°, {a2}° and {a3}°. Calculate the fourth angle.", Reply = Reply.Exact($"{360 - a1 - a2 - a3}"), Slips = { new Slip { Code = "sum-only", Typed = () => $"{a1 + a2 + a3}", Help = "That is the sum of the three angles. All four add up to 360°." } }, Working = () => new[] { $"`360° - {a1}° - {a2}° - {a3}° = {360 - a1 - a2 - a3}°` ({R.QuadSum})" }, Show = Look("One diagonal cuts a quadrilateral into two triangles. So the sum is two times 180°.", 0, 0, 0)
            });
            Questions.Add(new Question
            {
                Concept = "One shape is a special kind of another", Marks = 1, Level = 2, Ask = "Which sentence is true?", Options = new[] { "Every square is a rhombus.", "Every rhombus is a square.", "Every parallelogram is a rectangle.", "Every kite is a rhombus." }, Why = "A rhombus needs four equal sides. A square has them, and it has corners of 90° too.", Slips = { new Slip { Option = 1, Code = "converse-assumed", Help = "Must the corners of a rhombus be 90°?" } }, Show = Look("This is a square. Does it have everything that a rhombus needs?", 2, 1, 1)
            });
            Questions.Add(new Question
            {
                Concept = "One property is not enough", Marks = 1, Level = 3, Ask = "Sipho says: \"The diagonals of my quadrilateral cross at 90°, so it is a rhombus.\" Is this right?", Options = new[] { "No. It can also be a kite, or have no special name.", "Yes. Only a rhombus has diagonals that cross at 90°.", "No. The diagonals of a rhombus are never perpendicular.", "Yes, if the diagonals are equally long." }, Why = "In a rhombus the diagonals must also bisect each other.", Slips = { new Slip { Option = 1, Code = "one-property-enough", Help = "Look at the last column of your table. Which shapes have a yes?" }, new Slip { Option = 3, Code = "one-property-enough", Help = "Equal diagonals are a property of a rectangle." } }, Show = Look("These sticks cross at 90°. Is this a rhombus?", 0, 0, 1)
            });
        }
    }
}
