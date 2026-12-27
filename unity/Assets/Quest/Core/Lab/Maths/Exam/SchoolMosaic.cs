using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A round mosaic in two figures. Figure 1 is any cyclic quadrilateral KLMN, for the proof that opposite angles are supplementary. Figure 2
    /// is a trapezium ABCD in a circle, with angles in terms of x = ACD. Its diagonals cut at F, and AFOD is cyclic. At last AC = DC, and x is found.
    /// </summary>
    public class SchoolMosaic : MathsProblem
    {
        const string Dim = "94A3B8";
        int z, x, start, axis, k0, wide;                        // z = ACB, x = ACD when AC = DC, and x at the start; where the line of symmetry stands; K, and the angle KOM
        int about; bool First => figure.Index == 0;             // the question that figure 2 shows, or 0
        LabChoice figure; LabSlider moveN, moveD; EuclidBoard board; EuclidCircle extra; Question proof, corner, cross, centre, cyclic, last;
        EuclidPin O, K, L, M, N, A, B, C, D, F; EuclidBand kl, lm, mn, nk, ok, om, ab, bc, cd, da, ac, bd, oa, od; EuclidPiece quad; readonly List<EuclidPiece> glass = new List<EuclidPiece>();
        EuclidAngle atL, atN, o1, o2, acd, acb, dab, bac, bdc, afd, aod, dac, adc; EuclidMark p1, p2, e1, e2;

        public override string Id => "exam-euclid-cyclic-proof";
        public override string Title => "The round mosaic";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove that opposite angles of a cyclic quadrilateral are supplementary. Then find angles in a trapezium with its corners on a circle.";
        public override string[] Problem => new[]
        {
            "Learners in Thohoyandou make a round mosaic on the wall of their school hall. They glue black strips between points on a circle with centre O. They have two designs.",
            "Figure 1: KLMN is a cyclic quadrilateral.",
            "Figure 2: ABCD is a cyclic quadrilateral with `AB || DC`. The diagonals AC and BD cut at F. The radii OA and OD are drawn.",
            $"In figure 2, `A hat(C) D = x` and `A hat(C) B = {z}°`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 9", "NSC May/June 2023 P2, question 9" };
        public override string Model => "The strips are lines, and their ends lie exactly on the circle. Real strips of tiles are about 2 cm wide.";
        public override string[] DataSheet => new[] { "A trapezium has one pair of parallel sides.", "Supplementary angles add up to 180°.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            do z = 3 * Random.Next(7, 16); while (z == 36); x = 60 - 2 * z / 3; do start = x + Random.Next(-5, 6); while (Math.Abs(start - x) < 3 || start < Low || start > High); axis = 90 + 5 * Random.Next(-5, 6);
            wide = 2 * Random.Next(58, 79); k0 = 5 * Random.Next(0, 72);
            Scene.Room = "EuclidExamMosaicWall"; board = new EuclidBoard(Scene, -6.7, 6.7, -6.6, 6.6) { Bottom = 58, Side = 6 }; var rim = board.Circle(EuclidBoard.Ink, 0, 0, 5); extra = board.Circle(EuclidBoard.Purple, 0, 0, 1);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2" }, () => { about = 0; Message = Free; });
            moveN = Slider("n", "Move N along the longer arc", k0 + wide + 30, k0 + 330, 5, k0 + wide + 5 * ((360 - wide) / 10) + 15, "", () => Message = Free); moveN.Format = v => Math.Abs(v - k0 - 180 - wide / 2) < 6 ? "in the middle" : v > k0 + 180 + wide / 2 ? "nearer to K" : "nearer to M"; moveN.Visible = () => First;
            moveD = Slider("d", "Move D and C", axis + z + 2 * Low, axis + z + 2 * High, 2, axis + z + 2 * start, "", () => { if (about == 0) Message = Free; }); moveD.Format = v => X == x ? "AC = DC" : X < x ? "AC is shorter than DC" : "AC is longer than DC"; moveD.Visible = () => !First;

            O = board.Pin("O", 0, 0); K = board.OnRim(rim, "K", k0); L = board.OnRim(rim, "L", k0 + wide * 0.45); M = board.OnRim(rim, "M", k0 + wide); N = board.OnRim(rim, "N", 0); A = board.OnRim(rim, "A", axis + z); B = board.OnRim(rim, "B", axis - z); C = board.OnRim(rim, "C", 0); D = board.OnRim(rim, "D", 0); F = board.Pin("F", 0, 0); board.Slide(N, moveN); board.Slide(D, moveD);
            quad = board.Piece("FCE7B2", K, L, M, N); foreach (var (colour, pins) in new[] { ("FBD5C5", new[] { A, B, F }), ("CFE3F3", new[] { B, C, F }), ("FCE7B2", new[] { C, D, F }), ("CDE9D6", new[] { D, A, F }) }) glass.Add(board.Piece(colour, pins)); foreach (var g in glass.Append(quad)) { g.Thick = 0.004; g.Alpha = 0.9; }
            EuclidBand Strip(EuclidPin u, EuclidPin v) => board.Band(EuclidBoard.Ink, u, v);
            kl = Strip(K, L); lm = Strip(L, M); mn = Strip(M, N); nk = Strip(N, K); ok = board.Dashed(EuclidBoard.Ink, O, K); om = board.Dashed(EuclidBoard.Ink, O, M); ab = Strip(A, B); bc = Strip(B, C); cd = Strip(C, D); da = Strip(D, A); ac = Strip(A, C); bd = Strip(B, D); oa = Strip(O, A); od = Strip(O, D);
            string Size(EuclidAngle g) => $"{Num(g.Size, 0)}°";
            // before the last question an angle is named in terms of x, and after it the angle shows its size
            EuclidAngle Named(EuclidPin u, EuclidPin v, EuclidPin w, string colour, Func<Question> of, string name) { EuclidAngle g = null; g = board.Angle(u, v, w, colour, () => last.Closed ? Size(g) : of == null || of().Closed ? $"`{name}`" : "?"); return g; }
            atN = board.Angle(K, N, M, EuclidBoard.Red, () => proof.Closed ? "`s`" : ""); atL = board.Angle(K, L, M, EuclidBoard.Blue, () => proof.Closed ? "`t`" : ""); o1 = board.Angle(K, O, M, EuclidBoard.Red, () => proof.Closed ? "`2s`" : "1"); o2 = board.Angle(K, O, M, EuclidBoard.Blue, () => proof.Closed ? "`2t`" : "2"); o2.Reflex = true; o1.Reach = 28;
            acd = Named(A, C, D, EuclidBoard.Red, null, "x"); acb = board.Angle(A, C, B, EuclidBoard.Blue, () => $"{z}°"); acb.Reach = 40; acd.Reach = 34; dab = Named(D, A, B, EuclidBoard.Green, () => corner, $"{180 - z}° - x"); bac = Named(B, A, C, EuclidBoard.Red, () => cross, "x"); bdc = Named(B, D, C, EuclidBoard.Red, () => cross, "x"); bac.Reach = bdc.Reach = 34;
            afd = Named(A, F, D, EuclidBoard.Green, () => cross, "2x"); aod = Named(A, O, D, EuclidBoard.Purple, () => centre, "2x"); dac = Named(D, A, C, EuclidBoard.Green, () => last, "x"); adc = Named(A, D, C, EuclidBoard.Green, () => last, "x");
            p1 = board.Parallel(A, B); p2 = board.Parallel(D, C); p2.At = 0.42; e1 = board.Equal(A, C, 2); e1.At = 0.75; e2 = board.Equal(D, C, 2); e2.At = 0.62;

            Ask(); Read("`A hat(C) B`", () => $"{z}°"); ReadAfter(last, "`x`", () => Size(acd)); ReadAfter(last, "`A hat(F) D`", () => Size(afd)); ReadAfter(last, "`A hat(O) D`", () => Size(aod));
            Formula = () => First ? "Prove: `hat(L) + hat(N) = 180°`" : $"`A hat(C) D = col({EuclidBoard.OnDarkRed} ; x)`, `A hat(C) B = col({EuclidBoard.OnDarkBlue} ; {z}°)`"; Message = Free;
        }
        /// <summary>The smallest and the largest x of the slider: O stays inside ABCD, and F stays above O.</summary>
        int Low => Math.Max(24, 47 - z / 2);
        int High => Math.Min(50, 82 - z);
        /// <summary>The angle ACD now, in whole degrees.</summary>
        int X => (int)Math.Round((moveD.Value - axis - z) / 2);
        string Free => First ? "Drag N along the circle. K, L and M stay where they are." : "Drag D. C moves too, so that DC stays parallel to AB. Which angles change?";
        Action One(string say) => () => { figure.Index = 0; about = 0; Message = say; };
        Action Two(int question, string say) => () => { figure.Index = 1; about = question; moveD.Value = axis + z + 2 * (question == 6 ? x : start); Message = say; };

        protected override void Pose(double dt)
        {
            bool two = !First; D.Turn = moveD.Value; C.Turn = 2 * axis - moveD.Value; D.Place(); C.Place(); A.Place(); B.Place(); F.To(EuclidBoard.Meet(A.At, C.At, B.At, D.At));
            foreach (var q in new[] { K, L, M, N }) q.Visible = First; foreach (var q in new[] { A, B, C, D, F }) q.Visible = two; foreach (var w in new[] { kl, lm, mn, nk, ok, om }) w.Visible = First; foreach (var g in glass) g.Visible = two; quad.Visible = First;
            // the strips that each question needs. The others are thin and grey
            var strips = new[] { ab, bc, cd, da, ac, bd, oa, od }; var needed = about switch { 2 => new[] { ab, bc, cd, da, ac }, 3 => new[] { ab, cd, ac, bd, da }, 4 => new[] { oa, od, ac, cd }, 5 => new[] { da, ac, bd, oa, od }, 6 => new[] { ac, cd, da, bd, bc, ab }, _ => strips };
            foreach (var w in strips) { bool on = needed.Contains(w); w.Visible = two; w.Line.Pixels = about == 0 ? 3.5 : on ? 4.5 : 2; w.Colour = on ? EuclidBoard.Ink : Dim; }
            atL.Visible = atN.Visible = o1.Visible = o2.Visible = First; acd.Visible = two && about != 5; acb.Visible = two && (about == 0 || about == 2 || about == 6); dab.Visible = two && about == 2; bac.Visible = bdc.Visible = two && about == 3 && cross.Closed; afd.Visible = two && (about == 3 || about == 5); aod.Visible = two && (about == 4 || about == 5);
            dac.Visible = adc.Visible = two && about == 6; p1.Visible = p2.Visible = two; e1.Visible = e2.Visible = two && about == 6 && X == x;
            // equal colours show which angles belong together only after the proof. The radii OA and OD are drawn where they are needed
            o1.Colour = proof.Closed ? EuclidBoard.Red : EuclidBoard.Green; o2.Colour = proof.Closed ? EuclidBoard.Blue : EuclidBoard.Purple; oa.Visible = od.Visible = two && (about == 0 || about == 4 || about == 5);
            extra.Visible = two && about == 5 && cyclic.Closed; if (extra.Visible) (extra.X, extra.Y, extra.R) = EuclidBoard.Through(A.At, F.At, D.At);
            board.Update();
        }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: opposite angles of a cyclic quadrilateral", Marks = 5, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `hat(L) + hat(N) = 180°`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw OK and OM. | {R.Construction}", "`2 hat(N) =` [0] | [1]", "`2 hat(L) =` [2] | same reason", "`hat(O)_1 + hat(O)_2 = 360°` | [3]", "`:. 2 hat(L) + 2 hat(N) =` [4] |", "`:. hat(L) + hat(N) = 180°` |" },
                    All = new[]
                    {
                        new Gap("`hat(O)_1`", "`hat(O)_2`", "`hat(L)`") { Help = "The arms of angle N end on the arc KLM. Which angle at O stands on this arc?" }, new Gap(R.AtCentre, R.SameSeg, R.OppCyclic) { Help = "One angle is at O, and the other one is on the circle. You may not use the theorem that you are proving." },
                        new Gap("`hat(O)_2`", "`hat(O)_1`", "`hat(O)_1 + hat(O)_2`") { Help = "The arms of angle L end on the longer arc KNM. Which angle at O stands on this arc?" }, new Gap(R.RoundPoint, R.StraightLine, R.QuadSum) { Help = "Go around the point O once." },
                        new Gap("`360°`", "`180°`", "`720°`") { Help = "Put `2 hat(N)` and `2 hat(L)` in the place of the two angles at O." }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.OppCyclic}\".",
                Show = One("The dashed radii make two angles at O: angle 1, and the reflex angle 2. Follow the arms of angle N to the circle. Which angle at O stands on the same arc?"), Prove = One("Angle O₁ is `2s`, and angle O₂ is `2t`. Together they go once around O. Drag N: angle N stays `s`.")
            });

            Questions.Add(corner = new Question
            {
                Number = "1.2", Concept = "Opposite angles in terms of x", Marks = 3, Level = 2, Ask = "In figure 2, write down the size of `D hat(A) B` in terms of `x`.", Reply = Reply.Expression($"{180 - z}° - x"),
                Slips = { new Slip { Code = "opposite-equal", Typed = () => $"x + {z}°", Help = "That is `B hat(C) D`. Opposite angles of a cyclic quadrilateral are not equal. What is their sum?" }, new Slip { Code = "part-of-the-angle", Typed = () => "180° - x", Help = "The angle opposite A is the whole angle `B hat(C) D`, not only a part of it." }, new Slip { Code = "part-of-the-angle", Typed = () => $"{180 - z}°", Help = "The angle opposite A is the whole angle `B hat(C) D`, not only a part of it." }, new Slip { Code = "bracket", Typed = () => $"{180 + z}° - x", Help = $"Subtract the whole sum: `180° - (x + {z}°)`. What happens to the sign of {z}°?" }, new Slip { Code = "bracket", Typed = () => $"{180 - z}° + x", Help = $"Subtract the whole sum: `180° - (x + {z}°)`. What happens to the sign of `x`?" } },
                Working = () => new[] { $"`B hat(C) D = x + {z}°`", $"`D hat(A) B = 180° - (x + {z}°)` ({R.OppCyclic})", $"`D hat(A) B = {180 - z}° - x`" },
                Show = Two(2, "Which corner of ABCD lies opposite A? Look at the two parts of the angle there."), Prove = Two(2, "The angles at A and C add up to 180°. Drag D: one grows as much as the other shrinks.")
            });

            Questions.Add(cross = new Question
            {
                Number = "1.3", Concept = "Angle between the diagonals", Marks = 4, Level = 3, Ask = "Determine the size of `A hat(F) D` in terms of `x`.", Reply = Reply.Expression("2x"),
                Slips = { new Slip { Code = "one-angle-only", Typed = () => "x", Help = "The exterior angle of a triangle is the sum of two angles inside. You have only one of them." }, new Slip { Code = "angle-next-to-it", Typed = () => "180° - 2x", Help = "That is `D hat(F) C`, inside triangle FDC. AFC is a straight line." }, new Slip { Code = "wrong-angle-at-d", Typed = () => $"x + {z}°", Help = "Look at triangle FDC. Its angle at D is `B hat(D) C`. Which angle at A is equal to it?" } },
                Working = () => new[] { $"`B hat(A) C = A hat(C) D = x` ({R.Alt("AB ∥ DC")})", $"`B hat(D) C = B hat(A) C = x` ({R.SameSeg})", $"`A hat(F) D = A hat(C) D + B hat(D) C` ({R.ExtAngle})", "`A hat(F) D = x + x = 2x`" },
                Show = Two(3, "`A hat(F) D` lies outside triangle FDC. Find the angles at C and at D of this triangle. AB and DC are parallel."), Prove = Two(3, "All the red angles are `x`. Drag D: the green angle is always twice as large.")
            });

            Questions.Add(centre = new Question
            {
                Number = "1.4", Concept = "Angle at the centre in terms of x", Marks = 1, Level = 1, Ask = "Write down the size of `A hat(O) D` in terms of `x`.", Reply = Reply.Expression("2x"),
                Slips = { new Slip { Code = "same-segment", Typed = () => "x", Help = "O is the centre. It is not on the circle." }, new Slip { Code = "halved", Typed = () => "x/2", Help = "Which angle is the larger one: the angle at the centre, or the angle on the circle?" } },
                Working = () => new[] { $"`A hat(O) D = 2 A hat(C) D = 2x` ({R.AtCentre})" },
                Show = Two(4, "The arms of the angle at O end at A and D. Which angle on the circle has arms that end there too?"), Prove = Two(4, "The angle at the centre is twice the angle at C.")
            });

            Questions.Add(cyclic = new Question
            {
                Number = "1.5", Concept = "Proof: a cyclic quadrilateral through the centre", Marks = 3, Level = 3, Ask = "Prove that AFOD is a cyclic quadrilateral. Use your answers to 1.3 and 1.4.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`A hat(F) D =` [0] | {R.Proved}", "F and O lie on the same side of the line [1]. |", "`:.` AFOD is a cyclic quadrilateral. | [2]" },
                    All = new[]
                    {
                        new Gap("`A hat(O) D`", "`A hat(C) D`", "`D hat(A) F`") { Help = "Compare your answers to 1.3 and 1.4." }, new Gap("AD", "AO", "DF") { Help = "The arms of both angles end at the same two points. Which points?" },
                        new Gap(R.ConverseSameSeg, R.SameSeg, R.ConverseOppCyclic) { Help = "The two angles are equal, and you PROVE that four points lie on one circle." }
                    }
                },
                Why = $"\"{R.SameSeg}\" needs a circle that you know already. Its converse gives you the circle.",
                Show = Two(5, "Which two angles are equal? Look where their arms end."), Prove = Two(5, "The purple circle goes through A, F, O and D. Drag D: the four points stay on one circle.")
            });

            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "Equal lines give the value of x", Marks = 4, Level = 4, Unit = "°", Ask = $"It is also given that `AC = DC`. Remember that `A hat(C) B = {z}°`. Calculate the value of `x`.", Reply = Reply.Exact(new Fraction(x)),
                Slips = { new Slip { Code = "wrong-equal-angles", Typed = () => $"{(180 - z) / 3}", Help = "Equal angles lie opposite the equal sides. Which angles of triangle ADC lie opposite AC and DC?" }, new Slip { Code = "part-of-angle-d", Typed = () => $"{180 - 2 * z}", Help = "`A hat(D) C` has two parts: `A hat(D) B` and `B hat(D) C`. You used only the first one." }, new Slip { Code = "angle-at-d", Typed = () => $"{x + z}", Help = "That is the size of `A hat(D) C`. What is `x`?" } },
                Working = () => new[] { $"`A hat(D) B = A hat(C) B = {z}°` ({R.SameSeg}), so `A hat(D) C = x + {z}°`", $"`D hat(A) C = A hat(D) C = x + {z}°` ({R.OppEqualSides})", $"`x + 2(x + {z}°) = 180°` ({R.AngleSum})", $"`3x = {180 - 2 * z}°`, so `x = {x}°`" },
                Show = Two(6, "Now D and C stand so that AC = DC. Look at triangle ADC. Write its three angles in terms of `x`."), Prove = Two(6, $"In triangle ADC the angles are {x}°, {x + z}° and {x + z}°. Drag D: AC and DC are equal only here.")
            });
        }
    }
}
