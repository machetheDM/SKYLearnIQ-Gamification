using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// A paper triangle ABC with the side BC drawn on to D. The learner chooses the angles at B and C, and then slides the corners A and B next to the corner C.
    /// The three corners fill the straight line BCD, and the corners A and B fill the exterior angle ACD. Four orders lead from any triangle to an equilateral one.
    /// The corner B only slides and the corner A makes half a turn: this is the proof with a line through C parallel to BA.
    /// </summary>
    public class TriangleCorners : MathsActivity
    {
        enum View { Paper, Third, Outside, Equal, Sum, Proof }
        static readonly string[] Orders = { "any triangle", "a triangle with an obtuse angle at B: more than 90°", "an isosceles triangle with `AB = AC`", "an equilateral triangle: all three sides are equal" };
        static readonly string[] Kinds = { "any triangle", "obtuse angle at B", "`AB = AC`", "equilateral" };
        View view; int now; bool solved; double slide, goal; LabSlider b, c; EuclidBoard board; EuclidPin A, B, C, D, E; readonly EuclidPin[] movers = new EuclidPin[9]; readonly EuclidAngle[] still = new EuclidAngle[3], moving = new EuclidAngle[3]; EuclidAngle outside; EuclidPiece paper; EuclidBand frame, longer, ce; EuclidLength[] sides; EuclidMark e1, e2, p1, p2;
        int third1, third2, out1, out2, top, x, m1, k1, m2, k2, k3;

        public override string Id => "triangle-corners";
        public override string Title => "Three corners on one line";
        public override string Topic => Grade9Maths.Shapes;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what the three angles of a triangle add up to, how large the angle outside the triangle is, and what equal sides do to the angles.";
        public override string[] Method => new[]
        {
            "ABC is a paper triangle. BC is produced to D, so there is an angle outside the triangle too: `A hat(C) D`, the exterior angle.",
            "Change the angles at B and C with the sliders. The angle at A follows.",
            "Press Slide the corners to C. Watch the corners A and B go to the corner C. What do they fill?",
            "You get four orders. Make each triangle, slide the corners, and record it.",
            "Then look for what is the same in every row of your table."
        };
        public override string Model => "The paper is flat, and the lengths on it are rounded to one decimal place. The sliders move in steps of 5°.";
        public override string[] DataSheet => new[] { "Isosceles triangle: two sides are equal.", "Equilateral triangle: all three sides are equal.", "Obtuse angle: more than 90° and less than 180°.", "\"BC is produced to D\" means that the side BC is drawn longer, past C, up to D.", "`A hat(C) D` is the exterior angle at C. The two interior angles that are not at C are `hat(A)` and `hat(B)`." };

        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; Choose(); board = new EuclidBoard(Scene, -5.4, 5.4, -3.9, 4.1) { Top = 64, Bottom = 62 };
            b = Slider("b", "Angle at B", 30, 120, 5, 55, "°", Moved); c = Slider("c", "Angle at C", 30, 120, 5, 65, "°", Moved); foreach (var s in new[] { b, c }) s.Visible = () => view == View.Paper;
            Button("slide", "Slide the corners to C", () => { goal = 1; Message = Right ? "Together the three corners fill the straight line BCD. Record this triangle." : "The three corners fill the straight line BCD. " + Task; }, true).Visible = () => view == View.Paper && goal == 0;
            Button("apart", "Put the corners back", () => { goal = 0; Message = Task; }).Visible = () => view == View.Paper && goal == 1;
            Button("back", "Back to my triangles", () => { view = View.Paper; slide = goal = 0; solved = false; Message = Task; }, true).Visible = () => view != View.Paper;

            A = board.Pin("A", 0, 3); B = board.Pin("B", -4, -2.6); C = board.Pin("C", 1, -2.6); D = board.Pin("D", 4.6, -2.6); E = board.Pin("E", 3, 1); D.Side = B.Side = C.Side = 270; A.Side = 90; for (int i = 0; i < 9; i++) { movers[i] = board.Pin("", 0, 0); movers[i].Visible = false; }
            paper = board.Piece("FDE68A", A, B, C); paper.Lift = -0.1; paper.Thick = 0.04; paper.Alpha = 0.99;      // no shadow
            frame = board.Band(EuclidBoard.Ink, A, B, C, A); longer = board.Band(EuclidBoard.Ink, C, D); frame.Line.Pixels = longer.Line.Pixels = 3; ce = board.Dashed(EuclidBoard.Purple, C, E);
            string[] ink = { EuclidBoard.Red, EuclidBoard.Blue, EuclidBoard.Green }; var at = new[] { (B, A, C), (A, B, C), (A, C, B) };
            for (int i = 0; i < 3; i++) { int k = i; var (p, v, q) = at[i]; still[i] = board.Angle(p, v, q, ink[i], () => Words(k)); moving[i] = board.Angle(movers[3 * i], movers[3 * i + 1], movers[3 * i + 2], ink[i], () => slide == 1 || slide == 0 ? Words(k) : ""); still[i].Reach = moving[i].Reach = 30; still[i].Square = moving[i].Square = false; }
            outside = board.Angle(A, C, D, EuclidBoard.Amber, () => view == View.Outside ? $"{out1}°" : view == View.Equal ? solved ? $"{180 - (180 - top) / 2}°" : "?" : "?"); outside.Square = false; outside.Reach = 20;
            string Cm((double x, double y) p, (double x, double y) q) => Num(EuclidBoard.Length(p, q) * 1.6, 1) + " cm";
            sides = new[] { board.Length(A, B, () => Cm(A.At, B.At)), board.Length(B, C, () => Cm(B.At, C.At)), board.Length(A, C, () => Cm(A.At, C.At)) }; sides[1].Other = true; e1 = board.Equal(A, B); e2 = board.Equal(A, C); p1 = board.Parallel(B, A); p2 = board.Parallel(C, E); p1.At = p2.At = 0.6;

            string Told(int i) => view == View.Proof ? "any" : Words(i) == "" ? "?" : Words(i);
            Read("`hat(A)`", () => view == View.Paper ? $"{Num(Top, 0)}°" : Told(0)); Read("`hat(B)`", () => view == View.Paper ? $"{Num(b.Value, 0)}°" : Told(1)); Read("`hat(C)`", () => view == View.Paper ? $"{Num(c.Value, 0)}°" : Told(2)); Read("`A hat(C) D`", () => view == View.Outside ? $"{out1}°" : view == View.Equal && solved ? $"{180 - (180 - top) / 2}°" : view == View.Paper && goal == 1 ? $"{Num(180 - c.Value, 0)}°" : "?");
            Formula = () => view == View.Equal ? "`AB = AC`" : view == View.Proof ? "`CE || BA`" : view == View.Paper && goal == 1 ? $"`col({EuclidBoard.OnDarkRed} ; {Num(Top, 0)}°) + col({EuclidBoard.OnDarkBlue} ; {Num(b.Value, 0)}°) + col({EuclidBoard.OnDarkGreen} ; {Num(c.Value, 0)}°) = 180°`" : $"`col({EuclidBoard.OnDarkRed} ; hat(A)) + col({EuclidBoard.OnDarkBlue} ; hat(B)) + col({EuclidBoard.OnDarkGreen} ; hat(C)) = ?`";
            Table.Columns = new[] { new Column("Triangle"), new Column("`hat(A)`", "°", 0), new Column("`hat(B)`", "°", 0), new Column("`hat(C)`", "°", 0), new Column("`hat(A) + hat(B) + hat(C)`", "°", 0), new Column("`A hat(C) D`", "°", 0) }; Table.Needed = 4;
            Message = Task; Ask();
        }

        void Choose()
        {
            do { third1 = 30 + Random.Next(80); third2 = 25 + Random.Next(70); } while (third1 == third2 || 180 - third1 - third2 < 25 || third1 == 90 || third2 == 90 || third1 + third2 == 90);
            do { out1 = 95 + Random.Next(50); out2 = 35 + Random.Next(50); } while (out1 - out2 < 30 || out1 - out2 == out2 || out1 - out2 == 180 - out1 || out2 == 180 - out1);
            do top = 2 * (16 + Random.Next(37)); while (top == 60 || top == 90 || 180 - top == 2 * top);
            // the angles x + k1, m1·x and m2·x + k2 add up to 180°
            do { m1 = 2; m2 = 1 + Random.Next(3); k1 = 5 * (1 + Random.Next(8)); k2 = -5 * (Random.Next(7)); k3 = k1 + k2; x = (180 - k3) / (1 + m1 + m2); } while ((180 - k3) % (1 + m1 + m2) != 0 || k3 == 0 || x + k1 < 30 || m1 * x < 30 || m2 * x + k2 < 30 || m1 * x > 100 || x + k1 == m1 * x || m2 * x + k2 == m1 * x || x + k1 == m2 * x + k2 || k2 == 0 && m2 == 1);
        }

        // ---- the triangle
        double Top => 180 - b.Value - c.Value;
        bool Right => now switch { 0 => true, 1 => b.Value > 90, 2 => b.Value == c.Value && b.Value != 60, 3 => b.Value == 60 && c.Value == 60, _ => false };
        string Task => now > 3 ? "You have all four triangles. Add up the three angles in every row. Compare `A hat(C) D` with `hat(A)` and `hat(B)`. Then go to the questions." : $"Order {now + 1}: {Orders[now]}. " + (now == 0 ? "Choose the angles at B and C. What do you think the three angles add up to?" : "Change the angles at B and C until the triangle is right.");
        void Moved()
        {   // the two angles must leave at least 30° for the corner A: the other one gives way
            if (b.Value + c.Value > 150) { if (b.Value != last.b) c.Value = 150 - b.Value; else b.Value = 150 - c.Value; }
            last = (b.Value, c.Value); slide = goal = 0; Message = Task;
        }
        (double b, double c) last = (55, 65);

        protected override Cell[] Measure()
        {
            if (view != View.Paper) { Message = "Go back to your triangles first."; return null; } if (now > 3) { Message = Task; return null; }
            if (!Right) { Message = now == 1 ? $"The angle at B is {Num(b.Value, 0)}°. An obtuse angle is more than 90°." : now == 2 ? b.Value == 60 && c.Value == 60 ? "This triangle has three equal sides. That is the next order. Now only AB and AC may be equal." : "Look at the lengths of AB and AC. They are not equal yet." : "Look at the three lengths. They are not all equal yet."; return null; }
            if (goal == 0) { Message = "First slide the corners to C, and see what they fill."; return null; }
            string kind = Kinds[now]; now++; Message = now > 3 ? Task : "Recorded. " + Task; return new Cell[] { kind, Top, b.Value, c.Value, Top + b.Value + c.Value, 180 - c.Value };
        }

        /// <summary>The angles at A, B and C that the picture has now.</summary>
        (double a, double b, double c) Now => view switch
        {
            View.Third => (third1, third2, 180 - third1 - third2), View.Outside => (out2, out1 - out2, 180 - out1), View.Equal => (top, (180 - top) / 2, (180 - top) / 2), View.Sum => (x + k1, m1 * x, m2 * x + k2), View.Proof => (62, 50, 68), _ => (Top, b.Value, c.Value)
        };
        string Words(int i)
        {
            var (p, q, r) = Now; double size = i == 0 ? p : i == 1 ? q : r; string s = $"{Num(size, 0)}°";
            switch (view)
            {
                case View.Third: return i < 2 || solved ? s : "?"; case View.Outside: return i == 0 || solved ? s : i == 1 ? "?" : ""; case View.Equal: return i == 0 || solved ? s : "?";
                case View.Sum: return solved ? s : i == 0 ? $"`{One}°`" : i == 1 ? $"`{Two}°`" : $"`{Three}°`"; case View.Proof: return ""; default: return s;
            }
        }
        string One => Sum((1, "x"), (k1, "")); string Two => $"{m1}x"; string Three => Sum((m2, "x"), (k2, ""));

        protected override void Tick(double dt)
        {
            slide = goal > slide ? Math.Min(goal, slide + dt / 1.6) : goal; var (a, p, q) = Now; double Cot(double t) => Math.Cos(t * Math.PI / 180) / Math.Sin(t * Math.PI / 180);
            // the triangle fills the paper: the base and the height are as large as they can be
            double wide = Cot(p) + Cot(q), high = Math.Min(5.3, 5.6 / Math.Max(wide, 0.2)), low = -2.6, left = Math.Min(0, high * Cot(p)), right = Math.Max(high * wide, high * Cot(p)), from = -4.6 - left + Math.Max(0, 6.4 - (right - left)) / 2; if (from + high * wide + 2.4 > 5.1) from = 2.7 - high * wide;
            B.To(from, low); C.To(from + high * wide, low); A.To(from + high * Cot(p), low + high); D.To(Math.Min(5, C.X + 3.4), low); double r = p * Math.PI / 180; E.To(C.X + Math.Cos(r) * 3.2, low + Math.Sin(r) * 3.2);
            bool page = view == View.Paper, proof = view == View.Proof, sliding = slide > 0 && (page || proof);
            E.Visible = ce.Visible = p1.Visible = p2.Visible = proof; e1.Visible = e2.Visible = view == View.Equal; foreach (var l in sides) l.Visible = page && !sliding; longer.Visible = D.Visible = page || proof || view == View.Outside || view == View.Equal;
            // the corner i moves to C: B slides, A makes half a turn on the way, and C stays
            double t = slide * slide * (3 - 2 * slide); var (from1, size) = (new[] { 180 + p, 0, 180 - q }, new[] { a, p, q });
            for (int i = 0; i < 3; i++)
            {
                var v = i == 0 ? A : i == 1 ? B : C; double turn = (from1[i] - (i == 0 ? 180 * t : 0)) * Math.PI / 180, end = turn + size[i] * Math.PI / 180, lift = i == 2 ? 0 : Math.Sin(Math.PI * t) * 0.5;
                double vx = v.X + (C.X - v.X) * t, vy = v.Y + (C.Y - v.Y) * t + lift; movers[3 * i + 1].To(vx, vy); movers[3 * i].To(vx + 3 * Math.Cos(turn), vy + 3 * Math.Sin(turn)); movers[3 * i + 2].To(vx + 3 * Math.Cos(end), vy + 3 * Math.Sin(end));
                moving[i].Visible = sliding; still[i].Visible = !sliding && !proof; moving[i].Alpha = 0.5; still[i].Alpha = 0.35;
            }
            if (proof) { slide = goal = 1; foreach (var g in still) g.Visible = false; still[0].Visible = still[1].Visible = true; still[0].Alpha = still[1].Alpha = 0.35; }
            outside.Visible = !sliding && (page || view == View.Outside || view == View.Equal); board.Update();
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; solved = false; slide = goal = 0; also?.Invoke(); Message = say; };

        void Ask()
        {
            int c3 = 180 - third1 - third2, b2 = out1 - out2, half = (180 - top) / 2;
            Questions.Add(new Question
            {
                Concept = "Exterior angle of a triangle", Marks = 1, Level = 1, Ask = "Look at the last column of your table. What is always equal to the exterior angle `A hat(C) D`?",
                Options = new[] { "`hat(A) + hat(B)`", "`hat(A) + hat(C)`", "`hat(B) + hat(C)`", "`180° - hat(A)`" }, Why = "The corners A and B together fill the angle outside the triangle at C."
            });
            Questions.Add(new Question
            {
                Concept = "Sum of the angles of a triangle", Marks = 2, Level = 1, Unit = "°", Ask = $"In `tri ABC`, `hat(A) = {third1}°` and `hat(B) = {third2}°`. Calculate the size of `hat(C)`.", Reply = Reply.Exact($"{c3}"),
                Slips = { new Slip { Code = "two-angles-only", Typed = () => $"{third1 + third2}", Help = "That is the sum of two angles. How much is left for the third one?" }, new Slip { Code = "used-360", Typed = () => $"{360 - third1 - third2}", Help = "360° is for a quadrilateral. What do the three corners of a triangle fill?" } },
                Working = () => new[] { $"`hat(C) = 180° - {third1}° - {third2}°` ({R.Sum})", $"`hat(C) = {c3}°`" }, Show = Look(View.Third, "Two corners are known. All three together fill a straight line."), Prove = Look(View.Third, $"`{third1}° + {third2}° + {c3}° = 180°`.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Use the exterior angle", Marks = 2, Level = 2, Unit = "°", Ask = $"In `tri ABC`, BC is produced to D. `A hat(C) D = {out1}°` and `hat(A) = {out2}°`. Calculate the size of `hat(B)`.", Reply = Reply.Exact($"{b2}"),
                Slips = { new Slip { Code = "angle-at-c", Typed = () => $"{180 - out1}", Help = "That is the angle of the triangle at C. The question asks for the angle at B." }, new Slip { Code = "added-to-exterior", Typed = () => $"{180 - out2}", Help = "You left out the exterior angle. Which two angles make it?" } },
                Working = () => new[] { $"`hat(A) + hat(B) = A hat(C) D` ({R.Exterior})", $"`hat(B) = {out1}° - {out2}° = {b2}°`" }, Show = Look(View.Outside, "The brown angle is the exterior angle. Which two corners fill it?"), Prove = Look(View.Outside, $"`{out2}° + {b2}° = {out1}°`.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Isosceles triangle, with reasons", Marks = 3, Level = 2, Ask = $"In `tri ABC`, `AB = AC` and `hat(A) = {top}°`. BC is produced to D. Find `A hat(C) D`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`hat(B) = A hat(C) B` | [0]", $"`hat(B) + A hat(C) B = 180° - {top}°` | [1]", "`:. A hat(C) B =` [2] |", "`A hat(C) D =` [3] | [4]" },
                    All = new[]
                    {
                        new Gap(R.Isosceles, R.Equilateral, R.VertOpp) { Help = "You know that two sides are equal. Which angles lie opposite them?" }, new Gap(R.Sum, R.Exterior, R.Line) { Help = "This line uses all three angles of the triangle." },
                        new Gap($"{half}°", $"{180 - top}°", $"{top}°") { Help = "The two equal angles share what is left of 180°." }, new Gap($"{180 - half}°", $"{half}°", $"{180 - top}°") { Help = "This angle lies next to the angle of the triangle at C, and BCD is a straight line." }, new Gap(R.Line, R.Isosceles, R.Point) { Help = "B, C and D lie on one line." }
                    }
                },
                Why = "The marks on two sides tell you that the angles opposite them are equal.", Show = Look(View.Equal, "The small strokes show the equal sides. Which two angles are equal?"), Prove = Look(View.Equal, $"`{top}° + {half}° + {half}° = 180°`.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Find x from the angles of a triangle", Marks = 3, Level = 3, Unit = "°", Ask = $"The angles of `tri ABC` are `hat(A) = {One}°`, `hat(B) = {Two}°` and `hat(C) = {Three}°`. Calculate `x`.", Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "sign-across", Typed = () => new Fraction(180 + k3, 1 + m1 + m2).ToString(), Help = "Check the sign of the number that you moved to the other side." }, new Slip { Code = "forgot-one-x", Typed = () => new Fraction(180 - k3, m1 + m2).ToString(), Help = "How many times does x stand in the three angles together? A single x counts as 1." } },
                Working = () => new[] { $"`{One} + {Two} {(m2 * 1 >= 0 ? "+" : "")} {Three} = 180` ({R.Sum})", $"`{Sum((1 + m1 + m2, "x"), (k3, ""))} = 180`", $"`x = {x}°`" },
                Show = Look(View.Sum, "Write down the sum of the three angles first. What is it equal to?"), Prove = Look(View.Sum, "With your `x`, the three angles add up to 180°.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Why the angles of a triangle add up to 180°", Marks = 3, Level = 3, Ask = "Show that `hat(A) + hat(B) + A hat(C) B = 180°` in EVERY triangle. CE is a new line through C, and `CE || BA`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`A hat(C) E = hat(A)` | [0]", "`E hat(C) D = hat(B)` | [1]", "`A hat(C) E + E hat(C) D + A hat(C) B = 180°` | [2]", $"`:. hat(A) + hat(B) + A hat(C) B = 180°` |" },
                    All = new[]
                    {
                        new Gap(R.Alt("CE ∥ BA"), R.Corresp("CE ∥ BA"), R.CoInt("CE ∥ BA")) { Help = "Follow BA, AC and CE. Which letter do they make?" }, new Gap(R.Corresp("CE ∥ BA"), R.Alt("CE ∥ BA"), R.VertOpp) { Help = "Look along the line BCD. Both angles lie in the same place, at B and at C." },
                        new Gap(R.Line, R.Sum, R.Point) { Help = "The three angles lie next to each other at C. You may not use the sum of the triangle, because that is what you must show." }
                    }
                },
                Why = "This is what the corners did in the scene. Measuring some triangles is not enough: this works for every triangle.", Show = Look(View.Proof, "The red and the blue corner stand next to the green one. The dashed line CE is parallel to BA.", () => slide = goal = 1)
            });
        }
    }
}
