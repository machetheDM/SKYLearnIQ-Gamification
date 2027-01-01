using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// A small triangle ABC and a second triangle PQR that must get the same shape. Its base is given, and the learner sets the other two sides. Only when all three
    /// sides are multiplied by the same number do the angles agree. Adding the same length to each side changes the shape. 1 cm is the same length in both drawings.
    /// </summary>
    public class ScaledTriangles : MathsActivity
    {
        readonly (int c, int b, int a)[] small = new (int, int, int)[4]; readonly (int up, int down)[] times = { (2, 1), (3, 2), (1, 2), (2, 1) }; int round; bool guest, inside, solved; readonly HashSet<int> done = new HashSet<int>(); LabSlider pr, qr; EuclidBoard board; EuclidPin A, B, C, P, Q, S; EuclidBand one, two, cut; EuclidLength[] lengths; EuclidAngle[] angles; EuclidMark m1, m2;
        int k2, s1, s2, s3, side, g1, g2, g3, dx, ad, db, de;

        public override string Id => "scaled-triangles";
        public override string Title => "The same shape, another size";
        public override string Topic => Grade9Maths.Shapes;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the sides of two triangles of the same shape belong together, and use it to calculate a side.";
        public override string[] Method => new[]
        {
            "A shop prints a badge, triangle ABC, in other sizes. The new badge PQR must have exactly the same shape.", "The side PQ is fixed. Set the sides PR and QR. The angles at the top tell you if the shape is right.",
            "When the angles agree, record the triangle. Do all three rounds: twice a larger badge, and once a smaller one.", "Look at the table. What did you do with each side of ABC to get the side of PQR?"
        };
        public override string Model => "The angles are rounded to whole degrees.";
        public override string[] DataSheet => new[] { "Similar triangles have the same shape. We write `tri ABC ||| tri PQR`.", "Then `hat(A) = hat(P)`, `hat(B) = hat(Q)` and `hat(C) = hat(R)`, and `AB/PQ = BC/QR = AC/PR`.", "Triangles are similar when all their angles are equal, or when their sides are in proportion." };

        (int c, int b, int a) Small => small[round]; (int up, int down) K => times[round]; int Base => Small.c * K.up / K.down; int WantPR => Small.b * K.up / K.down; int WantQR => Small.a * K.up / K.down; bool Done => done.Contains(round); bool Fits => pr.Value == WantPR && qr.Value == WantQR;
        protected override void Build()
        {
            Choose(); Scene.Room = "EuclidClassroom"; board = new EuclidBoard(Scene, -5.6, 5.6, -3.6, 3.4) { Top = 64, Bottom = 62 }; A = board.Pin("A", 0, 0); B = board.Pin("B", 1, 0); C = board.Pin("C", 0, 1); P = board.Pin("P", 2, 0); Q = board.Pin("Q", 3, 0); S = board.Pin("R", 2, 1); A.Side = P.Side = 220; B.Side = Q.Side = 320; C.Side = S.Side = 90; one = board.Band(EuclidBoard.Ink, A, B, C, A); two = board.Band(EuclidBoard.Purple, P, Q, S, P); cut = board.Band(EuclidBoard.Purple, P, Q);
            string Cm(double v) => $"{Num(v, 1)} cm"; lengths = new[] { board.Length(A, B, () => Cm(Small.c)), board.Length(A, C, () => Cm(Small.b)), board.Length(B, C, () => Cm(Small.a)), board.Length(P, Q, () => inside ? $"{de} cm" : Cm(Base), EuclidBoard.Purple), board.Length(P, S, () => Cm(pr.Value), EuclidBoard.Purple), board.Length(Q, S, () => Cm(qr.Value), EuclidBoard.Purple) }; foreach (int i in new[] { 0, 2, 3, 5 }) lengths[i].Other = true;
            EuclidAngle W(EuclidPin x, EuclidPin v, EuclidPin y, string ink) { var g = board.Angle(x, v, y, ink, () => ""); g.Square = false; return g; } angles = new[] { W(B, A, C, EuclidBoard.Red), W(A, B, C, EuclidBoard.Blue), W(A, C, B, EuclidBoard.Green), W(Q, P, S, EuclidBoard.Red), W(P, Q, S, EuclidBoard.Blue), W(P, S, Q, EuclidBoard.Green) }; m1 = board.Parallel(P, Q); m2 = board.Parallel(A, B);
            pr = Slider("pr", "Length of PR", 1, 20, 1, 5, "cm", Changed); qr = Slider("qr", "Length of QR", 1, 20, 1, 5, "cm", Changed); pr.Visible = qr.Visible = () => !guest && !Done; Button("next", "Next badge", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && Done && round < 2; Button("back", "Back to my badge", Lay, true).Visible = () => guest;
            string Three(int from) => guest ? "?" : Whole(angles[from].Size, angles[from + 1].Size, angles[from + 2].Size); Read("`hat(A)`, `hat(B)`, `hat(C)`", () => Three(0)); Read("`hat(P)`, `hat(Q)`, `hat(R)`", () => Three(3)); Formula = () => inside ? solved ? "`tri CPQ ||| tri CAB`" : "`PQ || AB`" : guest ? "`AB/PQ = BC/QR = AC/PR`" : Done ? $"`tri ABC ||| tri PQR`" : "Same angles, same shape";
            Table.Columns = new[] { new Column("ABC"), new Column("PQR"), new Column("`PQ/AB`"), new Column("`PR/AC`"), new Column("`QR/BC`") }; Table.Needed = 3; Lay(); Ask();
        }
        void Choose()
        {
            var sets = new[] { (8, 6, 4), (10, 8, 6), (10, 6, 8), (8, 4, 6), (8, 6, 6), (10, 8, 4), (10, 6, 6) }.OrderBy(_ => Random.Next()).ToArray(); for (int i = 0; i < 3; i++) small[i] = sets[i]; small[3] = (8, 6, 4); if (Random.Next(2) == 0) (times[0], times[1]) = (times[1], times[0]);
            var odd = new[] { (4, 5, 6), (4, 6, 7), (5, 6, 7), (5, 7, 9), (4, 5, 7) }[Random.Next(5)]; (s1, s2, s3) = odd; k2 = Random.Next(2, 4); do { (g1, g2, g3) = new[] { (4, 6, 10), (6, 9, 8), (6, 8, 9), (4, 6, 8), (6, 15, 8), (8, 12, 10), (10, 15, 8) }[Random.Next(7)]; side = g3 * g2 / g1; } while (g3 * g2 % g1 != 0 || g3 + g2 - g1 == side);
            do { ad = Random.Next(2, 6); db = Random.Next(2, 8); de = Random.Next(3, 9); } while (de * (ad + db) % ad != 0 || ad == db || de * db % ad == 0 && de * db / ad == de * (ad + db) / ad || de == ad || de + db == de * (ad + db) / ad); dx = de * (ad + db) / ad;
        }

        /// <summary>The three angles in whole degrees. The largest takes what is left, so that the sum is 180°.</summary>
        static string Whole(params double[] size) { int most = Array.IndexOf(size, size.Max()); var v = size.Select(x => (int)Math.Round(x)).ToArray(); v[most] = 180 - v.Where((_, i) => i != most).Sum(); return string.Join(", ", v.Select(x => $"{x}°")); }

        // ---- the rounds
        void Lay() { guest = inside = solved = false; if (Done) { pr.Value = WantPR; qr.Value = WantQR; } else { pr.Value = qr.Value = Math.Ceiling(Base * 0.75); if (Fits) pr.Value--; } Tell(); }
        void Changed()
        {
            if (guest) return; if (pr.Value + qr.Value <= Base) { Message = "These two sides are too short. They don't reach each other."; return; } if (Fits) { Message = "All three angles agree. The badge has the same shape. Record it."; return; }
            int add = Base - Small.c; Message = pr.Value == Small.b + add && qr.Value == Small.a + add ? add > 0 ? $"You made every side {add} cm longer. But look at the angles: the shape is not the same." : $"You made every side {-add} cm shorter. But look at the angles: the shape is not the same." : "The angles don't agree yet.";
        }
        void Tell() { if (!guest) Message = Done ? round < 2 ? "This badge is recorded. Go to the next one." : "All three badges are done. Compare the last three columns of your table. Then go to the questions." : $"Badge {round + 1}. `AB = {Small.c}` cm becomes `PQ = {Base}` cm. Set the other two sides."; }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your badge first."; return null; } if (Done) { Tell(); return null; } if (!Fits) { Message = "The three angles don't agree yet. How did AB change? What must happen to the other sides?"; return null; } var s = Small; string k = Num((double)K.up / K.down, 1); done.Add(round); Tell(); return new Cell[] { $"{s.c}, {s.b}, {s.a} cm", $"{Base}, {WantPR}, {WantQR} cm", k, k, k };
        }

        protected override void Tick(double dt)
        {
            foreach (var l in lengths) l.Visible = !guest; foreach (var g in angles) g.Visible = true; cut.Visible = m1.Visible = m2.Visible = inside; two.Visible = S.Visible = !inside; C.Visible = true; A.Name = "A"; P.Side = 220; Q.Side = 320;
            if (inside)
            {   // triangle CAB with PQ parallel to AB; C is at the top
                double t = (double)ad / (ad + db); A.To(-3.6, -2.9); B.To(3.8, -2.9); C.To(-0.8, 2.9); P.To(C.X + (A.X - C.X) * t, C.Y + (A.Y - C.Y) * t); Q.To(C.X + (B.X - C.X) * t, C.Y + (B.Y - C.Y) * t); S.To(C.X, C.Y); P.Side = 160; Q.Side = 20; foreach (var l in lengths) l.Visible = false; lengths[3].Visible = true; for (int i = 0; i < 6; i++) angles[i].Visible = i < 2 || i == 3 || i == 4; angles[2].Visible = true; angles[3].A = Q; board.Update(); return;
            }
            var s = Small; double big = guest ? Base : Math.Max(Base, 1), height = Math.Max(Up(s.c, s.b, s.a).y, Done || guest ? Up(Base, WantPR, WantQR).y : Math.Max(Up(Base, WantPR, WantQR).y, Up(Base, pr.Value, qr.Value).y)), gap = 0.28 * (s.c + big), wide = s.c + big + gap, k = Math.Min(10.2 / wide, 5.6 / height), x = -wide * k / 2, y = -2.8; var up = Up(s.c, s.b, s.a); A.To(x, y); B.To(x + s.c * k, y); C.To(x + up.x * k, y + up.y * k);
            double x2 = x + (s.c + gap) * k; var top = guest ? Up(Base, WantPR, WantQR) : Up(Base, pr.Value, qr.Value); P.To(x2, y); Q.To(x2 + Base * k, y); S.To(x2 + top.x * k, y + top.y * k); if (top.y < 0.05 * Base) { angles[3].Visible = angles[4].Visible = angles[5].Visible = false; } two.Colour = guest || Fits ? EuclidBoard.Green : EuclidBoard.Purple; board.Update();
        }
        /// <summary>The top corner above a base c, with b on the left and a on the right. Sides that are too short lie on the base.</summary>
        static (double x, double y) Up(double c, double b, double a) { double x = Math.Max(-b, Math.Min(c + a, (b * b + c * c - a * a) / (2 * c))); double h = b * b - x * x; return (x, h > 0 ? Math.Sqrt(h) : 0); }

        // ---- the questions
        Action Look(string say, int at = -1) => () => { guest = true; inside = false; Message = say; }; Action In(string say, bool end = false) => () => { guest = inside = true; solved = end; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What similar triangles share", Marks = 1, Level = 1, Ask = "Look at your table and at the angles. What is true for two triangles of the same shape?", Options = new[] { "Their angles are equal, and each side is multiplied by the same number.", "Their sides and their angles are equal.", "The same length is added to each side.", "Their angles are multiplied by the same number." }, Why = "An enlargement keeps the angles. It multiplies all the lengths by the same factor.", Slips = { new Slip { Option = 2, Code = "same-difference", Help = "Try it with a badge: add 2 cm to each side and look at the angles." }, new Slip { Option = 3, Code = "angles-multiplied", Help = "Then the angles would not add up to 180° any more." } }
            });
            string Sides(int a, int b, int c) => $"{a} cm, {b} cm and {c} cm"; int add = k2 * s1 - s1; Questions.Add(new Question
            {
                Concept = "Are the sides in proportion?", Marks = 1, Level = 2, Ask = $"A triangle has sides of {Sides(s1, s2, s3)}. Which triangle is similar to it?", Options = new[] { Sides(k2 * s1, k2 * s2, k2 * s3), Sides(k2 * s1, s2 + add, s3 + add), Sides(k2 * s1, k2 * s2, k2 * s3 - 1), Sides(k2 * s1, k2 * s2 - 1, k2 * s3 + 1) }, Why = $"`{k2 * s1}/{s1} = {k2 * s2}/{s2} = {k2 * s3}/{s3} = {k2}`. The sides are in proportion.", Slips = { new Slip { Option = 1, Code = "same-difference", Help = $"Here {add} cm is added to each side. Divide the sides instead." } }
            });
            Questions.Add(new Question
            {
                Concept = "Which sides belong together", Marks = 1, Level = 2, Ask = "`tri KLM ||| tri TUV`. Which line is right?", Options = new[] { "`KL/TU = LM/UV`", "`KL/TU = LM/TV`", "`KL/UV = LM/TU`", "`KL/LM = UV/TU`" }, Why = "K belongs to T, L to U and M to V. So KL belongs to TU, and LM belongs to UV.", Slips = { new Slip { Option = 1, Code = "wrong-partner", Help = "L and M are the second and the third letter. Which letters stand there in TUV?" }, new Slip { Option = 3, Code = "ratio-upside-down", Help = "On the left the first side is KL. Which side belongs to it?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Calculate a side with a ratio", Marks = 3, Level = 2, Unit = "cm", Ask = $"`tri ABC ||| tri PQR`, `AB = {g1}` cm, `PQ = {g2}` cm and `BC = {g3}` cm. Calculate QR.", Reply = Reply.Exact($"{side}"), Slips = { new Slip { Code = "same-difference", Typed = () => $"{g3 + g2 - g1}", Help = $"You added {g2 - g1} cm. The sides have the same RATIO, and not the same difference." }, new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(g3 * g1, g2).ToString(), Help = "PQR is the larger triangle. QR must be longer than BC." } }, Working = () => new[] { $"`QR/BC = PQ/AB` ({R.Similar})", $"`QR/{g3} = {g2}/{g1}`", $"`QR = {g2}/{g1} * {g3} = {side}` cm" }, Show = Look("BC belongs to QR, and AB belongs to PQ.")
            });
            Questions.Add(new Question
            {
                Concept = "Proof with similar triangles", Marks = 3, Level = 3, Ask = "P lies on CA and Q lies on CB, with `PQ || AB`. Prove that `tri CPQ ||| tri CAB`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "In `tri CPQ` and `tri CAB`: `hat(C) = hat(C)` | [0]", "`C hat(P) Q = C hat(A) B` | [1]", $"`C hat(Q) P =` [2] | {R.Corresp("PQ ∥ AB")}", "`:. tri CPQ ||| tri CAB` | [3]" },
                    All = new[] { new Gap(R.CommonAngle, R.VertOpp, R.Given) { Help = "Both triangles have the same corner at C." }, new Gap(R.Corresp("PQ ∥ AB"), R.Alt("PQ ∥ AB"), R.CoInt("PQ ∥ AB")) { Help = "Both angles lie below C, on the same side of the line CA." }, new Gap("`C hat(B) A`", "`C hat(A) B`", "`A hat(C) B`") { Help = "Q lies on the side CB. Which angle of the large triangle lies on that side too?" }, new Gap(R.Equiangular, R.SSS, R.AAS) { Help = "Which facts did you write down: sides or angles?" } }
                },
                Why = "Two equal angles are enough. Then the third angles are equal too, because the sum is 180°.", Show = In("PQ is parallel to AB. Compare the angles with the same colour."), Prove = In("All three angles are equal. So the triangles are similar.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Use the whole side", Marks = 2, Level = 3, Unit = "cm", Ask = $"In the same picture, `CP = {ad}` cm, `PA = {db}` cm and `PQ = {de}` cm. Calculate AB.", Reply = Reply.Exact($"{dx}"), Slips = { new Slip { Code = "part-for-whole", Typed = () => new Fraction(de * db, ad).ToString(), Help = "PA is not a side of a triangle. Use the whole side CA." }, new Slip { Code = "same-difference", Typed = () => $"{de + db}", Help = "You added. The sides have the same ratio." } }, Working = () => new[] { $"`CA = {ad} + {db} = {ad + db}` cm", $"`AB/PQ = CA/CP = {ad + db}/{ad}` ({R.Similar})", $"`AB = {ad + db}/{ad} * {de} = {dx}` cm" }, Show = In("The side of the large triangle is the whole side CA.")
            });
            Questions.Add(new Question
            {
                Concept = "Congruent or similar", Marks = 1, Level = 2, Ask = "Which sentence is always true?", Options = new[] { "Congruent triangles are also similar.", "Similar triangles are also congruent.", "Triangles with the same area are similar.", "All isosceles triangles are similar." }, Why = "Congruent triangles have equal angles, and the scale factor is 1.", Slips = { new Slip { Option = 1, Code = "similar-for-congruent", Help = "Look at your badges. They are similar, but do they have the same size?" } }
            });
        }
    }
}
