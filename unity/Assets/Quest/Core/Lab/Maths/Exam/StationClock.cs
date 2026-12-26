using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Strings of lights between the minute marks of a round clock, in three figures. First the proof that the angle at the centre is twice
    /// the angle at the circumference, and its use with marks of 6°. Then an equation with the reflex angle at the centre. Last a rhombus
    /// with three corners on the circle. A place on the clock is a number of minutes, and minute m stands at 90° - 6m on the board.
    /// </summary>
    public class StationClock : MathsProblem
    {
        const string Bulb = "F59E0B"; const int True = 60;     // OKLM is a rhombus when K and M are 60° from L
        int a, b, p, d, e, x, ka, kb, ca, cb, l, n;            // minutes of A, B, P, D, E, L and N; the angles ka x + kb at O and ca x + cb at C
        int Figure => figure.Index; bool join, sweep; double hand;
        LabChoice figure; LabSlider moveP, moveC, open; EuclidBoard board; Shape minutes, hours, bulbs; string lit = ""; Question proof, onMarks, equation, wait, opposite, rhombus;
        EuclidPin O, A, B, P, Q, C, D, E, K, L, M, N, tip; EuclidBand oa, ob, pa, pb, pq, od, oe, cd, ce, ok, kl, lm, mo, nk, nm, ol, pointer; readonly List<EuclidMark> equal = new List<EuclidMark>();
        EuclidAngle atO, atP, atA, atB, p1, p2, o1, o2, doe, turn, dce, kom, klm, knm;

        public override string Id => "exam-euclid-centre-proof";
        public override string Title => "Lights on the station clock";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove that the angle at the centre is twice the angle at the circumference. Then use this theorem on a big clock.";
        public override string[] Problem => new[]
        {
            "The old station in Kimberley has a big round clock with centre O. Its 60 minute marks divide the circle into 60 equal parts. Ayanda hangs straight strings of lights between O and some of the marks. The scene shows three figures.",
            $"Figure 1: A is at the mark of {a} minutes, and B is at the mark of {b} minutes. P is a point on the longer arc AB.",
            $"Figure 2: C lies on the shorter arc DE. The obtuse angle `D hat(O) E = {Centre}`, and `D hat(C) E = {Rim}`.",
            "Figure 3: OKLM is a rhombus, with K, L and M on the circle. N lies on the longer arc KM, and `K hat(N) M = y`."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 9", "NSC November 2023 P2, question 8" };
        public override string Model => "The strings are straight lines, and their ends lie exactly on the circle. Real strings of lights hang down a little. Figures 2 and 3 are on the same clock, but at other marks.";
        public override string[] DataSheet => new[] { "The obtuse angle at O is between 90° and 180°. The reflex angle at O is more than 180°.", "\"Produce\" means: make a line longer.", "Give a reason for every statement about the diagram." };
        string Centre => Poly("x", ka, kb) + "°";
        string Rim => Poly("x", ca, cb) + "°";
        /// <summary>From minutes to the direction on the board, in degrees.</summary>
        static double At(double minute) => 90 - 6 * minute;
        int Arc => b - a;
        int Wait => e - d;

        void Choose()
        {
            int k; do { k = Random.Next(14, 28); a = Random.Next(1, 60); b = a + k; } while (k == 20 || b > 59);
            p = a + 30 + k / 2 + (Random.Next(2) == 0 ? -1 : 1) * Random.Next(2, 4);
            // D and E are not at the hour marks: only the hour marks are drawn in figure 2, so that nobody can count the answer
            do
            {
                k = Random.Next(17, 28); d = Random.Next(1, 60); e = d + k; x = Random.Next(8, 36); ka = Random.Next(3, 7); ca = Random.Next(1, 4); kb = 6 * k - ka * x; cb = 180 - 3 * k - ca * x;
            } while (d % 5 == 0 || e % 5 == 0 || k == 20 || ka == 2 * ca || Math.Abs(kb) < 5 || kb < -60 || kb > 110 || cb < 5 || cb > 100 || x == k);
            do l = Random.Next(0, 60); while (l % 5 == 0); n = l + 30 + (Random.Next(2) == 0 ? -1 : 1) * Random.Next(2, 6);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "EuclidExamStationClock"; board = new EuclidBoard(Scene, -6.9, 6.9, -6.8, 6.8) { Bottom = 58, Side = 6 }; var rim = board.Circle(EuclidBoard.Ink, 0, 0, 5); minutes = Scene.Shape("64748B"); hours = Scene.Shape(EuclidBoard.Ink);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2", "Figure 3" }, () => { join = sweep = false; hand = 0; Message = Free; });
            // the sliders count in degrees of the board, and show minutes. P stays where O is inside the angle APB
            moveP = Slider("p", "Move P along the circle", At(b + 28), At(a + 32), 6, At(p), "", () => Message = Free); moveP.Format = v => $"minute {Num(((90 - v) / 6 % 60 + 60) % 60, 0)}"; moveP.Visible = () => Figure == 0;
            moveC = Slider("c", "Move C along the shorter arc", At(e - 4), At(d + 4), 6, At(d + (e - d) / 2 + 2), "", () => { if (!sweep) Message = Free; }); moveC.Format = v => Math.Abs(v - At((d + e) / 2.0)) < 1 ? "in the middle" : v > At((d + e) / 2.0) ? "nearer to D" : "nearer to E"; moveC.Visible = () => Figure == 1;
            open = Slider("k", "Move K and M", At(l) + 36, At(l) + 78, 6, At(l) + True, "", () => Message = Free); open.Format = v => IsRhombus ? "a rhombus" : "not a rhombus"; open.Visible = () => Figure == 2;

            O = board.Pin("O", 0, 0); A = board.OnRim(rim, "A", At(a)); B = board.OnRim(rim, "B", At(b)); P = board.OnRim(rim, "P", At(p)); Q = board.OnRim(rim, "Q", At(p + 30)); D = board.OnRim(rim, "D", At(d)); E = board.OnRim(rim, "E", At(e)); C = board.OnRim(rim, "C", 0);
            L = board.OnRim(rim, "L", At(l)); K = board.OnRim(rim, "K", 0); M = board.OnRim(rim, "M", 0); N = board.OnRim(rim, "N", At(n)); tip = board.Pin("", 0, 0); tip.Visible = false; tip.Spot.Pixels = 0.01; board.Slide(P, moveP); board.Slide(C, moveC); board.Slide(K, open);
            EuclidBand Wire(EuclidPin u, EuclidPin v) { var w = board.Band(EuclidBoard.Ink, u, v); w.Line.Pixels = 3; return w; }
            oa = Wire(O, A); ob = Wire(O, B); pa = Wire(P, A); pb = Wire(P, B); od = Wire(O, D); oe = Wire(O, E); cd = Wire(C, D); ce = Wire(C, E); ok = Wire(O, K); kl = Wire(K, L); lm = Wire(L, M); mo = Wire(M, O); nk = Wire(N, K); nm = Wire(N, M);
            pq = board.Dashed(EuclidBoard.Purple, P, Q); ol = board.Dashed(EuclidBoard.Purple, O, L); pointer = board.Band(EuclidBoard.Amber, O, tip); pointer.Line.Pixels = 7; bulbs = Scene.Shape(Bulb);
            string Size(EuclidAngle g) => $"{Num(g.Size, 0)}°"; EuclidAngle Hidden(EuclidPin u, EuclidPin v, EuclidPin w, string colour, Func<Question> of, string before) { EuclidAngle g = null; g = board.Angle(u, v, w, colour, () => of().Closed ? Size(g) : before); return g; }
            atO = Hidden(A, O, B, EuclidBoard.Green, () => onMarks, "?"); atP = Hidden(A, P, B, EuclidBoard.Red, () => onMarks, "?");
            p1 = board.Angle(A, P, O, EuclidBoard.Red, () => proof.Closed ? "`s`" : "1"); p2 = board.Angle(O, P, B, EuclidBoard.Blue, () => proof.Closed ? "`t`" : "2"); atA = board.Angle(O, A, P, EuclidBoard.Red, () => proof.Closed ? "`s`" : ""); atB = board.Angle(O, B, P, EuclidBoard.Blue, () => proof.Closed ? "`t`" : ""); o1 = board.Angle(A, O, Q, EuclidBoard.Red, () => proof.Closed ? "`2s`" : "1"); o2 = board.Angle(Q, O, B, EuclidBoard.Blue, () => proof.Closed ? "`2t`" : "2"); p1.Reach = p2.Reach = 34;
            doe = Hidden(D, O, E, EuclidBoard.Green, () => equation, $"`{Centre}`"); turn = Hidden(D, O, E, EuclidBoard.Purple, () => equation, "?"); turn.Reflex = true; turn.Reach = 34; dce = Hidden(D, C, E, EuclidBoard.Red, () => equation, $"`{Rim}`");
            // on a phone there is no room for both expressions between O and C. The formula shows them in the same colours
            doe.Text = () => equation.Closed ? Size(doe) : board.Plane.UnitX / board.Plane.Pixel < 30 ? "" : $"`{Centre}`"; dce.Reach = 14;
            kom = Hidden(K, O, M, EuclidBoard.Green, () => rhombus, "?"); klm = Hidden(K, L, M, EuclidBoard.Purple, () => rhombus, "?"); knm = Hidden(K, N, M, EuclidBoard.Red, () => rhombus, "`y`"); knm.Reach = 34;
            foreach (var (u, v) in new[] { (O, K), (K, L), (L, M), (M, O) }) equal.Add(board.Equal(u, v));

            Ask(); ReadAfter(onMarks, "`A hat(P) B`", () => Size(atP)); ReadAfter(equation, "`D hat(C) E`", () => Size(dce)); ReadAfter(rhombus, "`K hat(N) M`", () => Size(knm));
            Formula = () => Figure == 1 ? $"`D hat(O) E = col({EuclidBoard.OnDarkGreen} ; {Centre})`, `D hat(C) E = col({EuclidBoard.OnDarkRed} ; {Rim})`" : Figure == 2 ? IsRhombus ? "`OK = KL = LM = MO`" : "`OK = OM`, but `OK != KL`" : join ? "Prove: `A hat(O) B = 2 A hat(P) B`" : $"A: {a} minutes, B: {b} minutes"; Message = Free;
        }
        bool IsRhombus => Math.Abs(open.Value - At(l) - True) < 0.01;
        string Free => Figure == 0 ? "Drag P along the circle. A and B stay at their marks." : Figure == 1 ? "Drag C along the shorter arc. D and E stay where they are. This figure shows only the hour marks." : IsRhombus ? "Drag K. M moves too. When is OKLM a rhombus?" : "Now the four sides are not equal, so OKLM is not a rhombus. Move K back.";
        Action Look(int to, string say, bool lines = false, bool runs = false) => () =>
        {
            figure.Index = to; join = lines; sweep = runs; hand = 0; if (to == 0) moveP.Value = At(p); if (to == 1) moveC.Value = At(d + (e - d) / 2 + 2); if (to == 2) open.Value = At(l) + True; Message = say;
        };

        protected override void Pose(double dt)
        {
            bool one = Figure == 0, two = Figure == 1, three = Figure == 2; M.Turn = 2 * At(l) - open.Value; if (sweep) hand = Math.Min(1, hand + dt / 2.5);
            foreach (var q in new[] { A, B, P }) q.Visible = one; Q.Visible = pq.Visible = one && join; foreach (var q in new[] { C, D, E }) q.Visible = two; foreach (var q in new[] { K, L, M, N }) q.Visible = three;
            foreach (var w in new[] { oa, ob, pa, pb }) w.Visible = one; foreach (var w in new[] { od, oe, cd, ce }) w.Visible = two; foreach (var w in new[] { ok, kl, lm, mo, nk, nm }) w.Visible = three; ol.Visible = three && rhombus.Closed; pointer.Visible = two && pointing;
            atO.Visible = atP.Visible = one && !join; foreach (var g in new[] { p1, p2, atA, atB, o1, o2 }) g.Visible = one && join; doe.Visible = turn.Visible = dce.Visible = two; kom.Visible = klm.Visible = knm.Visible = three; foreach (var m in equal) m.Visible = three && IsRhombus;
            // equal colours show equal angles only after the proof
            atA.Colour = proof.Closed ? EuclidBoard.Red : EuclidBoard.Grey; atB.Colour = proof.Closed ? EuclidBoard.Blue : EuclidBoard.Grey; o1.Colour = proof.Closed ? EuclidBoard.Red : EuclidBoard.Green; o2.Colour = proof.Closed ? EuclidBoard.Blue : EuclidBoard.Amber;
            double at = At(d + (e - d) * hand) * Math.PI / 180; tip.To(4.4 * Math.Cos(at), 4.4 * Math.Sin(at)); board.Update(); Marks(one || two && wait.Closed || three && rhombus.Closed); Light();
        }
        bool pointing => sweep || Message == Hand;
        const string Hand = "The amber line is the minute hand. It stands at D and moves past C to E. Through which angle does it turn?";
        /// <summary>The marks of the clock, just outside the circle.</summary>
        void Marks(bool all)
        {
            V3 P(double r, int m) => board.Plane.At(r * Math.Cos(At(m) * Math.PI / 180), r * Math.Sin(At(m) * Math.PI / 180), 1); double px = board.Plane.Pixel; minutes.Visible = all;
            minutes.Strips(Enumerable.Range(0, 60).Where(m => m % 5 != 0).Select(m => (P(5, m), P(5.14, m))), 1.4 * px, board.Plane.Face); hours.Strips(Enumerable.Range(0, 12).Select(h => (P(5, 5 * h), P(5.26, 5 * h))), 3.5 * px, board.Plane.Face);
        }
        /// <summary>Small lamps on every string.</summary>
        void Light()
        {
            var wires = board.Bands.Where(w => w.Visible && !w.Line.Dashed && w != pointer).ToArray(); double r = 3.6 * board.Plane.Pixel; string key = $"{r:R}" + string.Join("", wires.Select(w => $"{w.Pins[0].X:0.###},{w.Pins[0].Y:0.###},{w.Pins[1].X:0.###},{w.Pins[1].Y:0.###} ")); if (key == lit) return; lit = key; var points = new List<V3>(); var tri = new List<int>();
            foreach (var w in wires)
            {
                var (u, v) = (w.Pins[0].At, w.Pins[1].At); int count = Math.Max(2, (int)(EuclidBoard.Length(u, v) / 0.62));
                for (int i = 1; i < count; i++) { int k = points.Count; var c = board.Plane.At(u.x + (v.x - u.x) * i / count, u.y + (v.y - u.y) * i / count, 4); for (int j = 0; j < 8; j++) points.Add(c + new V3(Math.Cos(j * Math.PI / 4), Math.Sin(j * Math.PI / 4), 0) * r); for (int j = 1; j < 7; j++) tri.AddRange(new[] { k, k + j + 1, k + j }); }
            }
            bulbs.Set(points, tri);
        }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: angle at the centre", Marks = 5, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `A hat(O) B = 2 A hat(P) B`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw PO and produce it to Q. | {R.Construction}", $"`OA = OP` | {R.Radii}", "`:. hat(A) =` [0] | [1]", "`hat(O)_1 =` [2] | [3]", "`:. hat(O)_1 = 2 hat(P)_1` |", "In the same way, in `tri BOP`: `hat(O)_2 = 2 hat(P)_2` |", "`A hat(O) B = hat(O)_1 + hat(O)_2 =` [4] |", "`:. A hat(O) B = 2(hat(P)_1 + hat(P)_2) = 2 A hat(P) B` |" },
                    All = new[]
                    {
                        new Gap("`hat(P)_1`", "`hat(O)_1`", "`hat(P)_2`") { Help = "Look at triangle AOP. Which angle lies opposite OA, and which one lies opposite OP?" }, new Gap(R.OppEqualSides, R.OppEqualAngles, R.SameSeg) { Help = "You know that two sides are equal. You say that two angles are equal." },
                        new Gap("`hat(A) + hat(P)_1`", "`hat(A) + hat(B)`", "`180° - hat(P)_1`") { Help = "Angle O₁ lies outside triangle AOP, next to O. Which two angles inside lie opposite it?" }, new Gap(R.ExtAngle, R.AngleSum, R.AtCentre) { Help = "PO is produced to Q. What do we call angle O₁ of triangle AOP? You may not use the theorem that you are proving." },
                        new Gap("`2 hat(P)_1 + 2 hat(P)_2`", "`hat(P)_1 + hat(P)_2`", "`2 hat(P)_1 - 2 hat(P)_2`") { Help = "Put the results for angle O₁ and angle O₂ in the sum." }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.AtCentre}\".",
                Show = Look(0, "The dashed line PQ goes through O. It makes the triangles AOP and BOP. Which sides are radii?", true), Prove = Look(0, "Angles `s` are equal, and angles `t` are equal. Drag P: at O you always find `2s` and `2t`.", true)
            });

            Questions.Add(onMarks = new Question
            {
                Number = "1.2", Concept = "Angle at the centre on the minute marks", Marks = 3, Level = 2, Unit = "°", Ask = "Calculate the size of `A hat(P) B` in figure 1.", Reply = Reply.Exact(new Fraction(3 * Arc)),
                Slips =
                {
                    new Slip { Code = "angle-at-centre", Typed = () => $"{6 * Arc}", Help = "That is `A hat(O) B`, the angle at the centre. P is on the circle." }, new Slip { Code = "minutes-as-degrees", Typed = () => $"{Arc}", Help = "That is the number of minutes from A to B. How many degrees at O belong to one minute?" },
                    new Slip { Code = "doubled", Typed = () => $"{12 * Arc}", Help = "Which angle is the larger one: the angle at the centre, or the angle on the circle?" }, new Slip { Code = "wrong-arc", Typed = () => $"{180 - 3 * Arc}", Help = "You used the reflex angle at O. P lies on the longer arc, so its angle stands on the shorter arc AB." }
                },
                Working = () => new[] { $"One minute mark is `(360°)/60 = 6°` at O ({R.RoundPoint}).", $"`A hat(O) B = ({b} - {a}) * 6° = {6 * Arc}°`", $"`A hat(P) B = 1/2 A hat(O) B = {3 * Arc}°` ({R.AtCentre})" },
                Show = Look(0, "Go once around O: that is 360° for 60 minute marks. How many steps of one minute are there from A to B?"), Prove = Look(0, "Drag P. The angle at P is half of the angle at O in every position.")
            });

            var slips = new List<Slip>(); void Known(string code, int top, int under, string help) { if (under == 0) return; var v = new Fraction(top, under); if (v.Value > 0 && v != new Fraction(x)) slips.Add(new Slip { Code = code, Typed = () => v.ToString(), Help = help }); }
            Known("obtuse-angle", 2 * cb - kb, ka - 2 * ca, "C lies on the shorter arc. Which angle at O stands on the longer arc DE: the obtuse angle, or the reflex angle?"); Known("added-to-180", 180 - kb - cb, ka + ca, "O is not on the circle, so ODCE is not a cyclic quadrilateral. Use the angle at the centre."); Known("not-doubled", 360 - kb - cb, ka + ca, "The reflex angle at O is not equal to the angle at C. How are they related?"); Known("half-doubled", 360 - kb - cb, ka + 2 * ca, $"Multiply every term in the bracket by 2: `2({Poly("x", ca, cb)})`.");
            Questions.Add(equation = new Question
            {
                Number = "1.3", Concept = "Reflex angle at the centre", Marks = 5, Level = 3, Unit = "°", Ask = $"In figure 2, the obtuse angle `D hat(O) E = {Centre}`, and `D hat(C) E = {Rim}`. Calculate the value of `x`.", Reply = Reply.Exact(new Fraction(x)), Slips = slips,
                Working = () => new[] { $"Reflex `D hat(O) E = 2 D hat(C) E = 2({Rim})` ({R.AtCentre})", $"`({Centre}) + 2({Rim}) = 360°` ({R.RoundPoint})", $"`{Poly("x", ka + 2 * ca, kb + 2 * cb)}° = 360°`", $"`{ka + 2 * ca}x = {360 - kb - 2 * cb}°`", $"`x = {x}°`" },
                Show = Look(1, "The arms of the angle at C end on the longer arc DE. Which angle at O stands on the same arc? It has the purple arc."), Prove = Look(1, $"With `x = {x}°` the angle at C is {180 - 3 * Wait}°. The reflex angle at O is {360 - 6 * Wait}°, twice as large.")
            });

            Questions.Add(wait = new Question
            {
                Number = "1.4", Concept = "From an angle to minutes", Marks = 2, Level = 2, Unit = "minutes", Ask = "The minute hand of the clock points to D. It moves past C. How many minutes later does it point to E?", Reply = Reply.Exact(new Fraction(Wait)),
                Follow = () => { if (!equation.Missed) return null; double t = (ka * equation.TypedValue + kb) / 6; return t > 0 && t < 60 ? Reply.Exact(Num(t), rounded: 2) : null; },
                Slips = { new Slip { Code = "degrees", Typed = () => $"{6 * Wait}", Help = "That is the size of the angle in degrees. How many degrees does the hand turn in one minute?" }, new Slip { Code = "longer-way", Typed = () => $"{60 - Wait}", Help = "That is the longer way from E to D. The hand moves past C." } },
                Working = () => new[] { $"`D hat(O) E = {Poly("x", ka, kb).Replace("x", $"({x}°)")}° = {6 * Wait}°`", $"The hand turns 6° in one minute, and `{6 * Wait}/6 = {Wait}` minutes." },
                Show = Look(1, Hand), Prove = Look(1, $"The hand turns through {6 * Wait}° in {Wait} minutes. Now all the minute marks are drawn: count them.", runs: true)
            });

            Questions.Add(opposite = new Question
            {
                Number = "1.5.1", Concept = "Opposite angles in terms of y", Marks = 2, Level = 2, Ask = "In figure 3, `K hat(N) M = y`. Write down the size of `K hat(L) M` in terms of `y`.", Reply = Reply.Expression("180° - y"),
                Slips = { new Slip { Code = "opposite-equal", Typed = () => "y", Help = "N and L are opposite corners of the cyclic quadrilateral KLMN. What is the sum of their angles?" }, new Slip { Code = "angle-at-centre", Typed = () => "2y", Help = "That is the obtuse angle `K hat(O) M`. L is on the circle." }, new Slip { Code = "used-360", Typed = () => "360° - y", Help = "All four angles of KLMN add up to 360°. What is the sum of two opposite angles?" } },
                Working = () => new[] { "KLMN is a cyclic quadrilateral: K, L, M and N are on the circle.", $"`K hat(L) M = 180° - y` ({R.OppCyclic})" },
                Show = Look(2, "K, L, M and N are all on the circle. Which corner of KLMN lies opposite N?"), Prove = Look(2, "N and L are opposite corners of the cyclic quadrilateral KLMN. So their angles add up to 180°.")
            });

            Questions.Add(rhombus = new Question
            {
                Number = "1.5.2", Concept = "A rhombus with a corner at the centre", Marks = 3, Level = 4, Unit = "°", Ask = "OKLM is a rhombus. Calculate the value of `y`.", Reply = Reply.Exact("60"),
                Slips = { new Slip { Code = "other-angle", Typed = () => "120", Help = "That is the size of `K hat(L) M`. What is `y`?" }, new Slip { Code = "angle-n-in-rhombus", Typed = () => "90", Help = "N is not a corner of the rhombus. Write `K hat(O) M` in terms of `y` first." }, new Slip { Code = "divided-by-four", Typed = () => "45", Help = "`K hat(O) M` and `K hat(L) M` don't add up to 180°. What do you know about opposite angles of a rhombus?" } },
                Working = () => new[] { $"`K hat(O) M = 2y` ({R.AtCentre})", $"`K hat(O) M = K hat(L) M` ({R.ParmAngles})", "`2y = 180° - y`, so `3y = 180°` and `y = 60°`" },
                Show = Look(2, "The rhombus has the corners O, K, L and M. Write its angles at O and at L in terms of `y`. What do you know about them?"), Prove = Look(2, "The dashed radius cuts the rhombus into two triangles with three equal sides. Drag K: only here are the angles at O and L equal.")
            });
        }
    }
}
