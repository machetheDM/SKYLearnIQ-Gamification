using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A ring of wire with a chord AB that is parallel to the tangent KL at C. In figure 1 a wire from C cuts the ring at Q and meets AB produced at P, and CA is a tangent
    /// to the circle AQP. In figure 2 a wire from C cuts AB at E and the ring at D, and similar triangles give products of lengths.
    /// </summary>
    public class WireRing : MathsProblem
    {
        const string Dim = "94A3B8", Wire = EuclidBoard.Blue; const double Big = 3.7, Shift = 2.5;      // the radius of the ring on the board, and how far it stands to the left in figure 1
        // CA, CD, CE, DA and DB in cm. All the other lengths are whole numbers too: CA² = CE · CD and DA · DB = DC · DE.
        static readonly int[][] sets = { new[] { 12, 18, 8, 12, 15 }, new[] { 24, 36, 16, 24, 30 }, new[] { 24, 32, 18, 16, 28 }, new[] { 35, 49, 25, 28, 42 }, new[] { 36, 48, 27, 28, 36 }, new[] { 36, 54, 24, 27, 60 }, new[] { 40, 50, 32, 20, 45 }, new[] { 45, 75, 27, 45, 80 }, new[] { 45, 81, 25, 63, 72 }, new[] { 48, 64, 36, 32, 56 } };
        int ca, cd, ce, da, db, sx, sy, about; double tilt, half, deep, home; bool First => figure.Index == 0; int De => cd - ce; int Ae => ca * De / db; int Eb => ca * De / da; double One => EuclidBoard.Length(C.At, A.At) / ca;       // One is how long 1 cm is on the board
        LabChoice figure; LabSlider moveP, moveD; EuclidBoard board; EuclidCircle rim; Outline arc; Prop ring; Question corner, touch, product, dc, last, eb;
        EuclidPin A, B, C, D, E, K, L, P, Q; EuclidBand kl, ab, bp, a1, b1, cp, aq, cd1, da1, db1; EuclidAngle kca, acb, cba, cab, cqa, caq, qap, apq, adc, cdb, acd, abd; EuclidMark p1, p2; readonly List<(EuclidLength at, Func<bool> known)> lengths = new List<(EuclidLength, Func<bool>)>();

        public override string Id => "exam-euclid-prove-tangent";
        public override string Title => "The wire ring";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove that a line is a tangent to a circle that nobody has drawn. Then prove that two products of lengths are equal, and use similar triangles to find lengths.";
        public override string[] Problem => new[]
        {
            "Sipho makes ornaments from wire and beads, and sells them at a market in Hazyview. For this one, straight wires are fixed to a ring.",
            "The straight wire KL is a tangent to the ring at C. The chord AB is parallel to KL. The wires CA and CB are also chords. `K hat(C) A = x`.",
            "Figure 1: AB is produced to P. The wire CP cuts the ring at Q, and A and Q are joined.",
            $"Figure 2: this is the same ring, without P and Q. The wire CD cuts AB at E, and D lies on the ring. DA and DB are joined. `DA = {da}` cm, `DB = {db}` cm and `DE = {De}` cm."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P2, question 10", "NSC November 2024 P2, question 11", "NSC May/June 2026 P2, question 11", "NSC November 2022 P2, question 10" };
        public override string Model => "Each wire is a straight line or a circle without thickness. When you move P or D, the lengths in the figure change. The lengths of the problem belong to the place where D stands at the start.";
        public override string[] DataSheet => new[] { "Equiangular triangles are similar, and their sides are in proportion.", "Write the letters of similar triangles in the order of the equal angles.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            var set = sets[Random.Next(sets.Length)]; ca = set[0]; cd = set[1]; ce = set[2]; bool swap = Random.Next(2) == 0; da = set[swap ? 4 : 3]; db = set[swap ? 3 : 4]; if (da == ca) (da, db) = (db, da);       // with DA = CA, EB would just be DE
            sx = Random.Next(2) * 2 - 1; sy = Random.Next(2) * 2 - 1; tilt = Random.Next(-4, 5);
            // The ring in cm: AB = AE + EB, h is the height of C above AB, and CA² = 2rh.
            double width = Ae + Eb, h = Math.Sqrt(ca * ca - width * width / 4), k = Big * 2 * h / (ca * ca); half = width / 2 * k; deep = h * k; double ex = -half + Ae * k; home = Math.Atan2(ex, deep) * 2 * 180 / Math.PI;       // the line CE turns by an angle, and D moves twice as far around the centre
            Scene.Room = "EuclidExamWireStall"; board = new EuclidBoard(Scene, -6.7, 6.7, -4.5, 4.5) { Top = 72, Bottom = 58, Side = 6 }; rim = board.Circle("64748B", 0, 0, Big); rim.Line.Pixels = 3; ring = Scene.Add("EuclidExamWireRing"); ring.Scale = Big; arc = board.Plane.Line(EuclidBoard.Red); arc.Pixels = 4;
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2" }, () => { about = 0; Message = Free; });
            moveP = Slider("p", "Move P along the line AB", 45, 120, 5, 65 + 5 * Random.Next(6), "", () => { if (about == 0) Message = Free; }); moveP.Format = _ => $"BP is {(moveP.Value < 70 ? "short" : moveP.Value < 95 ? "longer" : "long")}"; moveP.Visible = () => First;
            moveD = Slider("d", "Move D along the ring", -14, 14, 2, 0, "", () => { if (about == 0) Message = Free; }); moveD.Format = v => v == 0 ? "as in the problem" : v < 0 ? "nearer to A" : "nearer to B"; moveD.Visible = () => !First;

            EuclidPin Point(string name) => board.Pin(name, 0, 0); A = Point("A"); B = Point("B"); C = Point("C"); D = Point("D"); E = Point("E"); K = Point("K"); L = Point("L"); P = Point("P"); Q = Point("Q");
            Pull(P, moveP, (px, py) => (Back(px, py).x - half) / Big * 100); Pull(D, moveD, (px, py) => { var (bx, by) = Back(px, py); return Math.Atan2(bx, -by) * 180 / Math.PI - home; });
            EuclidBand Run(params EuclidPin[] pins) => board.Band(Wire, pins); kl = Run(K, L); ab = Run(A, B); bp = Run(B, P); a1 = Run(C, A); b1 = Run(C, B); cp = Run(C, P); aq = Run(A, Q); cd1 = Run(C, D); da1 = Run(D, A); db1 = Run(D, B);
            kca = board.Angle(K, C, A, EuclidBoard.Green, () => "`x`"); acb = board.Angle(A, C, B, EuclidBoard.Purple, () => corner.Closed ? "" : "?"); string X() => corner.Closed ? "`x`" : ""; cba = board.Angle(C, B, A, EuclidBoard.Green, X); cab = board.Angle(C, A, B, EuclidBoard.Green, X);
            cqa = board.Angle(C, Q, A, EuclidBoard.Green, () => touch.Closed ? "`x`" : ""); caq = board.Angle(C, A, Q, EuclidBoard.Red, () => touch.Closed ? "" : "1"); qap = board.Angle(Q, A, P, EuclidBoard.Amber, () => touch.Closed ? "" : "2"); apq = board.Angle(A, P, Q, EuclidBoard.Red, () => touch.Closed ? "" : "3");
            adc = board.Angle(A, D, C, EuclidBoard.Green, () => product.Closed ? "`x`" : "1"); cdb = board.Angle(C, D, B, EuclidBoard.Green, () => product.Closed ? "`x`" : "2"); acd = board.Angle(A, C, D, EuclidBoard.Red, () => product.Closed ? "" : "3"); abd = board.Angle(A, B, D, EuclidBoard.Red, () => product.Closed ? "" : "4"); foreach (var g in new[] { caq, qap, apq }) g.Reach = 34;
            p1 = board.Parallel(K, C); p2 = board.Parallel(A, E); Ask();
            void Long(EuclidPin a, EuclidPin b, Func<bool> known, bool other = false) { EuclidLength l = null; l = board.Length(a, b, () => Num(l.Size / One, 1)); l.Other = other; lengths.Add((l, known)); }
            Long(D, A, () => true); Long(D, B, () => true); Long(D, E, () => true); Long(C, E, () => dc.Closed); Long(C, A, () => last.Closed); Long(E, B, () => eb.Closed);
            ReadAfter(touch, "`C hat(A) Q`", () => First ? $"{Num(caq.Size, 1)}°" : "–"); ReadAfter(touch, "`A hat(P) Q`", () => First ? $"{Num(apq.Size, 1)}°" : "–"); ReadAfter(product, "`DA * DB`", () => First ? "–" : Num(Cm(D, A) * Cm(D, B), 0)); ReadAfter(product, "`DC * DE`", () => First ? "–" : Num(Cm(D, C) * Cm(D, E), 0));
            Formula = () => First ? $"`AB || KL`, `K hat(C) A = col({EuclidBoard.OnDarkGreen} ; x)`" : moveD.Value == 0 ? $"`DA = {da}`, `DB = {db}` and `DE = {De}` cm" : "D stands in another place now."; Message = Free;
        }
        double Cm(EuclidPin a, EuclidPin b) => EuclidBoard.Length(a.At, b.At) / One;

        /// <summary>A grip that works a slider: the value belongs to the place on the board that the learner drags to.</summary>
        void Pull(EuclidPin pin, LabSlider slider, Func<double, double, double> value) { pin.Slider = slider; pin.Grip = board.Plane.Grip(slider.Id, slider.Label, 0, 0, (px, py) => slider.Set(value(px, py)), 0, EuclidBoard.Red); pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); }

        // ---- the figures are worked out with the middle of the ring at the origin, C at the top and A on the left. Then they are moved and turned.
        double Aside => First ? Shift : 0;
        (double x, double y) Out(double px, double py) { double a = tilt * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a), qx = px - Aside; return (sx * (qx * c - py * s), sy * (qx * s + py * c)); }
        (double x, double y) Back(double px, double py) { double a = tilt * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a); px *= sx; py *= sy; return (px * c + py * s + Aside, py * c - px * s); }

        void Place()
        {
            double low = Big - deep, px = half + moveP.Value / 100 * Big, t = 2 * Big * deep / (px * px + deep * deep), a = (home + moveD.Value) * Math.PI / 180, dx = Big * Math.Sin(a), dy = -Big * Math.Cos(a), far = deep / (Big - dy);
            C.To(Out(0, Big)); K.To(Out(-Big * 0.92, Big)); L.To(Out(Big * 0.92, Big)); A.To(Out(-half, low)); B.To(Out(half, low)); P.To(Out(px, low)); Q.To(Out(px * t, Big - deep * t)); D.To(Out(dx, dy)); E.To(Out(dx * far, low)); (rim.X, rim.Y) = Out(0, 0); ring.At = board.Plane.At(rim.X, rim.Y, -2);
        }

        string Free => First ? "Drag P along the line AB. Q moves on the ring. Which angles change, and which two stay equal?" : "Drag D along the ring. The lengths in the figure change with it. Which angles stay the same?";
        Action Look(int question, string say) => () => { figure.Index = question < 3 ? 0 : 1; about = question; if (question > 2) moveD.Value = 0; Message = say; };

        protected override void Pose(double dt)
        {
            bool f1 = First, f2 = !First; Place(); D.Visible = E.Visible = f2; P.Visible = Q.Visible = f1;
            // the wires that each question needs. The others are thin and grey
            var needed = about switch { 1 => new[] { kl, ab, a1, b1 }, 2 => new[] { ab, bp, a1, b1, cp, aq }, 3 => new[] { ab, a1, cd1, da1, db1, b1 }, 4 => new[] { cd1, da1, db1 }, 5 => new[] { ab, a1, cd1, da1 }, 6 => new[] { ab, a1, cd1, da1, db1 }, _ => null };
            foreach (var w in new[] { kl, ab, bp, a1, b1, cp, aq, cd1, da1, db1 }) { bool on = needed == null || needed.Contains(w); w.Visible = w == bp || w == cp || w == aq ? f1 : w == cd1 || w == da1 || w == db1 ? f2 : true; w.Line.Pixels = needed == null ? 3.5 : on ? 4.5 : 2; w.Colour = on ? Wire : Dim; }
            kca.Visible = about < 2; acb.Visible = about == 1; cba.Visible = about is 1 or 2 or 3; cab.Visible = about == 1 || about == 3 || about == 5 && last.Closed; p1.Visible = p2.Visible = about < 2;
            cqa.Visible = f1 && about == 2; caq.Visible = qap.Visible = f1 && about == 2; apq.Visible = f1 && about == 2; adc.Visible = f2 && (about == 3 || about == 5 && last.Closed); cdb.Visible = f2 && about == 3; acd.Visible = abd.Visible = f2 && about == 3;
            cba.Colour = corner.Closed ? EuclidBoard.Green : EuclidBoard.Amber; cab.Colour = corner.Closed ? EuclidBoard.Green : EuclidBoard.Pink; caq.Colour = touch.Closed ? EuclidBoard.Red : EuclidBoard.Purple; cqa.Colour = touch.Closed ? EuclidBoard.Green : EuclidBoard.Ink; adc.Colour = product.Closed ? EuclidBoard.Green : EuclidBoard.Purple; cdb.Colour = product.Closed ? EuclidBoard.Green : EuclidBoard.Pink; acd.Colour = product.Closed ? EuclidBoard.Red : EuclidBoard.Amber; abd.Colour = product.Closed ? EuclidBoard.Red : EuclidBoard.Blue;
            foreach (var (l, known) in lengths) l.Visible = f2 && about != 3 && known();
            // the circle that the learner proved. Nobody sees it before
            arc.Visible = f1 && about == 2 && touch.Closed; if (arc.Visible) Round();
            board.Update();
        }
        /// <summary>The part of the circle through A, Q and P that fits on the board, with A, Q and P on it.</summary>
        void Round()
        {
            var (x, y, r) = EuclidBoard.Through(A.At, Q.At, P.At); double At((double x, double y) p) => Math.Atan2(p.y - y, p.x - x); double from = At(A.At), turn = At(P.At) - from, via = At(Q.At) - from; while (via < 0) via += 2 * Math.PI; while (turn < 0) turn += 2 * Math.PI; if (via > turn) turn -= 2 * Math.PI;
            var all = new List<(double x, double y)>(); (double x, double y) Of(double a) => (x + r * Math.Cos(a), y + r * Math.Sin(a)); double step = turn / 60; bool In((double x, double y) p) => Math.Abs(p.x) < 6.6 && Math.Abs(p.y) < 4.4;
            for (int i = 1; i < 200 && In(Of(from - i * step)); i++) all.Insert(0, Of(from - i * step)); for (int i = 0; i <= 60; i++) all.Add(Of(from + i * step)); for (int i = 61; i < 260 && all.Count < 60 * 2 * Math.PI / Math.Abs(turn) && In(Of(from + i * step)); i++) all.Add(Of(from + i * step)); arc.Points = all.ToArray();
        }

        /// <summary>The answer that follows from the learner's own wrong length, or null.</summary>
        static Reply After(Question earlier, Func<double, double> next) { if (!earlier.Missed || !(earlier.TypedValue > 0)) return null; double v = next(earlier.TypedValue); return v > 0 && v < 1e6 ? Reply.Exact(Num(v, 6), rounded: 2) : null; }

        void Ask()
        {
            Questions.Add(corner = new Question
            {
                Number = "1.1", Concept = "Angle in a triangle with a parallel tangent", Marks = 3, Level = 2, Ask = "`K hat(C) A = x`. Determine the size of `A hat(C) B` in terms of `x`.", Reply = Reply.Expression("180° - 2x"),
                Slips =
                {
                    new Slip { Code = "one-angle-only", Typed = () => "180° - x", Help = "The two other angles of triangle ABC are both equal to `x`. Subtract both." }, new Slip { Code = "copied-x", Typed = () => "x", Help = "That is the size of `C hat(B) A`. Now find `C hat(A) B`, and then the third angle of triangle ABC." },
                    new Slip { Code = "sum-of-the-two", Typed = () => "2x", Help = "That is the sum of the angles at A and at B. What is left for the angle at C?" }, new Slip { Code = "right-angle", Typed = () => "90° - x", Help = "Nothing says that AB is a diameter. Use the sum of the angles of triangle ABC." }
                },
                Working = () => new[] { $"`C hat(B) A = K hat(C) A = x` ({R.TanChord})", $"`C hat(A) B = K hat(C) A = x` ({R.Alt("AB ∥ KL")})", $"`A hat(C) B = 180° - 2x` ({R.AngleSum})" },
                Show = Look(1, "KL touches the ring at C, and AB is parallel to KL. Each of these two facts gives you an angle that is equal to `x`."), Prove = Look(1, "The three green angles are equal to `x`. So the angles at A and at B are equal, and `CA = CB`.")
            });

            Questions.Add(touch = new Question
            {
                Number = "1.2", Concept = "Proof: a tangent to another circle", Marks = 5, Level = 3, Ask = "Look at figure 1. Prove that CA is a tangent to the circle that goes through A, Q and P. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`C hat(Q) A = C hat(B) A = x` | [0]", "`C hat(Q) A = Q hat(A) P +` [1] | [2]", $"`C hat(A) Q + Q hat(A) P = x` | {R.Proved} in 1.1", "`:. C hat(A) Q =` [3] |", "`:.` CA is a tangent to circle AQP. | [4]" },
                    All = new[]
                    {
                        new Gap(R.SameSeg, R.TanChord, R.OppCyclic) { Help = "Q and B both lie on the ring, on the same side of CA." }, new Gap("`A hat(P) Q`", "`A hat(C) Q`", "`C hat(B) P`") { Help = "CQP is a straight line, so `C hat(Q) A` lies outside triangle AQP. Which angles of this triangle are not at Q?" }, new Gap(R.ExtAngle, R.AngleSum, R.ExtCyclic) { Help = "`C hat(Q) A` is an angle outside triangle AQP." },
                        new Gap("`A hat(P) Q`", "`Q hat(A) P`", "`A hat(Q) P`") { Help = "Compare lines 2 and 3. Both sums are equal to `x`, and `Q hat(A) P` is in both of them." }, new Gap(R.ConverseTanChord, R.TanChord, R.ConverseTanRadius) { Help = "You PROVE that a line is a tangent. You found an angle between this line and the chord AQ." }
                    }
                },
                Why = $"\"{R.TanChord}\" is for a line that you know to be a tangent. Its converse proves that a line is a tangent.",
                Show = Look(2, "Look at triangle AQP. CQP is a straight line. Look for angles that are equal to `x`, and then for two parts that must be equal: 1, 2 or 3?"), Prove = Look(2, "The red line is a part of the circle through A, Q and P. The wire CA only touches it, at A. Drag P: the two red angles change, but they stay equal.")
            });

            Questions.Add(product = new Question
            {
                Number = "1.3", Concept = "Proof: products of sides from similar triangles", Marks = 4, Level = 3, Ask = "Look at figure 2. Prove that `DA * DB = DC * DE`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "In `tri DAC` and `tri DEB`: |", "`A hat(D) C = C hat(B) A = x` | [0]", $"`E hat(D) B =` [1] `= x` | {R.SameSeg}", $"`A hat(C) D =` [2] | {R.SameSeg}", $"`:. tri DAC ||| tri DEB` | {R.Equiangular}", $"`:. DA/DE =` [3] | {R.Similar}", "`:. DA * DB = DC * DE` |" },
                    All = new[]
                    {
                        new Gap(R.SameSeg, R.Alt("AB ∥ KL"), R.OppCyclic) { Help = "D and B both lie on the ring, and both angles stand on the chord CA." }, new Gap("`C hat(A) B`", "`A hat(C) B`", "`A hat(B) D`") { Help = "`E hat(D) B` stands on the chord CB. Which angle at A stands on CB too?" },
                        new Gap("`A hat(B) D`", "`B hat(A) D`", "`C hat(B) D`") { Help = "`A hat(C) D` stands on the chord AD. Which angle at B stands on AD too?" }, new Gap("`DC/DB`", "`DB/DC`", "`AC/DB`") { Help = "Write the triangles as DAC and DEB. The first and the third letters give DC and DB." }
                    }
                },
                Why = "To prove that two products are equal, look for two similar triangles with these four sides. The proportion then gives the products.",
                Show = Look(3, "DA and DC are sides of triangle DAC. DE and DB are sides of triangle DEB. Which of the angles 1, 2, 3 and 4 are equal?"), Prove = Look(3, "The equal angles have the same colour. Drag D: all the lengths change, but the two products at the top stay equal.")
            });

            Questions.Add(dc = new Question
            {
                Number = "1.4", Concept = "Length from two equal products", Marks = 2, Level = 2, Unit = "cm", Ask = $"`DA = {da}` cm, `DB = {db}` cm and `DE = {De}` cm. Calculate the length of DC.", Reply = Reply.Exact($"{cd}"),
                Slips = { new Slip { Code = "wrong-pair", Typed = () => $"{new Fraction(da * De, db)}", Help = "Use the statement of 1.3: `DA * DB = DC * DE`. Which two lengths are multiplied?" }, new Slip { Code = "gave-ce", Typed = () => $"{ce}", Help = "That is the length of CE. The question asks for the whole wire DC." }, new Slip { Code = "only-the-product", Typed = () => $"{da * db}", Help = "That is `DC * DE`. Now divide by DE." } },
                Working = () => new[] { $"`{da} * {db} = DC * {De}` ({R.Proved} in 1.3)", $"`DC = {da * db}/{De} = {cd}` cm" },
                Show = Look(4, "You know DA, DB and DE. Which product did you prove to be equal to `DA * DB`?"), Prove = Look(4, $"The wire from C to D has two parts: {ce} cm and {De} cm. Together they are {cd} cm.")
            });

            Questions.Add(last = new Question
            {
                Number = "1.5", Concept = "The square of a side from similar triangles", Marks = 4, Level = 4, Unit = "cm", Ask = "Calculate the length of CA. Find two similar triangles first. CA is a side of both of them.", Reply = Reply.Exact($"{ca}"), Follow = () => After(dc, v => Math.Sqrt((v - De) * v)),
                Slips = { new Slip { Code = "used-de-and-dc", Typed = () => $"sqrt({De * cd})", Help = "The sides of the smaller triangle are CA, AE and CE. DE is not one of them." }, new Slip { Code = "crossing-parts", Typed = () => $"sqrt({De * ce})", Help = "CD is a side of the larger triangle, the whole wire. Don't use only its part DE." }, new Slip { Code = "gave-the-square", Typed = () => $"{ca * ca}", Help = "That is `CA^2`. What is CA?" } },
                Working = () => new[] { $"`CE = {cd} - {De} = {ce}` cm", $"In `tri CAE` and `tri CDA`: `hat(C)` is common, and `C hat(A) E = x = C hat(D) A` ({R.SameSeg}; {R.Proved} in 1.1)", $"`tri CAE ||| tri CDA` ({R.Equiangular}), so `CA/CD = CE/CA`", $"`CA^2 = CD * CE = {cd} * {ce} = {ca * ca}`, so `CA = {ca}` cm" },
                Show = Look(5, "Look at the triangles CAE and CDA. The small one lies inside the large one. Which angles are equal? Which side belongs to both?"), Prove = Look(5, $"The two green angles are equal, and the angle at C belongs to both triangles. `{ca} * {ca} = {ce} * {cd} = {ca * ca}`.")
            });

            Questions.Add(eb = new Question
            {
                Number = "1.6", Concept = "Another side of the similar triangles", Marks = 2, Level = 3, Unit = "cm", Ask = "Calculate the length of EB.", Reply = Reply.Exact($"{Eb}"), Follow = () => After(last, v => v * De / da),
                Slips = { new Slip { Code = "gave-ae", Typed = () => $"{Ae}", Help = "That is the length of AE. In the triangles of 1.3, EB belongs to AC, and DE belongs to DA." }, new Slip { Code = "upside-down", Typed = () => $"{new Fraction(ca * da, De)}", Help = "Triangle DEB is the smaller one, so EB must be shorter than AC. Write the ratio the other way." } },
                Working = () => new[] { $"`EB/AC = DE/DA` (`tri DAC ||| tri DEB`)", $"`EB = ({ca} * {De})/{da} = {Eb}` cm" },
                Show = Look(6, "Go back to the similar triangles DAC and DEB of question 1.3. Which side of triangle DAC belongs to EB?"), Prove = Look(6, $"EB is {Eb} cm. You can test it with the two parts of each wire: `AE * EB = {Ae} * {Eb} = {Ae * Eb}`, and `CE * ED = {ce} * {De} = {ce * De}`.")
            });
        }
    }
}
