using System;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A round window with lead strips between the points A, B, C, D and E on its rim. AC is a diameter, and BC = DE. The learner calculates
    /// six angles with the circle theorems, and proves with accepted reasons that BE is parallel to CD and that two angles are equal.
    /// </summary>
    public class LibraryWindow : MathsProblem
    {
        const double AtA = 150; const string Dim = "94A3B8";
        int a, c, about;                                       // the angles BAC and CAD, and the question that the scene shows (0 is the whole window)
        LabSlider move; EuclidBoard board; EuclidPin O, A, B, C, D, E, F; Question first, same, opposite, centre, outside, equal, proof;
        EuclidBand ab, bc, cd, de, ea, ac, ad, bd, ob, ef, be, ce; EuclidAngle bac, cad, acb, abc, bdc, bcd, aob, aef, dae, ade, ceb, dce, bdc2; EuclidMark e1, e2, p1, p2;

        public override string Id => "exam-euclid-circle-angles";
        public override string Title => "The round window";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Find the angles between the lead strips of a round window. Every step needs a theorem about circles and an accepted reason.";
        public override string[] Problem => new[]
        {
            "The library in Makhanda has a round window with centre O. Strips of lead join the points A, B, C, D and E on the circle, and hold the coloured glass.",
            "AC is a diameter. The strips AD and BD and the radius OB are drawn. DE is produced to F.",
            $"`B hat(A) C = {a}°` and `C hat(A) D = {c}°`. The strips BC and DE are equally long: `BC = DE`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 9", "NSC November 2022 P2, question 8", "NSC May/June 2022 P2, question 9" };
        public override string Model => "The strips are lines, and their ends lie exactly on the circle. Real strips of lead are about 1 cm wide.";
        public override string[] DataSheet => new[] { "`B hat(A) C` is the angle at A between AB and AC.", "\"Produced\" means that a line is made longer.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            do { a = Random.Next(22, 40); c = Random.Next(20, 41); } while (a + c > 68 || a + c < 46 || Math.Abs(a - c) < 4 || a == 30 || 2 * a + c == 90 || a + 2 * c == 90);
            Scene.Room = "EuclidExamLibraryWall"; board = new EuclidBoard(Scene, -6.6, 6.0, -5.8, 5.7) { Bottom = 58 }; var rim = board.Circle(EuclidBoard.Ink, 0, 0, 5);
            double low = Turn(66 - a > 40 ? 40 : 66 - a), high = Turn(16);
            move = Slider("d", "Move D along the circle", low, high, 2, Turn(c), "°", () => { if (about == 0) Message = Free; }); move.Format = v => $"CÂD = {Num((AtA + 180 - v) / 2)}°";
            Button("back", "Show the whole window", () => { about = 0; move.Value = Turn(c); Message = Free; }, true).Visible = () => about != 0;

            O = board.Pin("O", 0, 0); A = board.OnRim(rim, "A", AtA); B = board.OnRim(rim, "B", AtA - 180 + 2 * a); C = board.OnRim(rim, "C", AtA - 180); D = board.OnRim(rim, "D", Turn(c)); E = board.OnRim(rim, "E", Turn(c) - 2 * a); F = board.Pin("F", 0, 0); board.Slide(D, move);
            foreach (var (colour, pins) in new[] { ("FDE9A9", new[] { A, B, C }), ("BFDDF5", new[] { A, C, D }), ("C9EBCB", new[] { A, D, E }) }) { var glass = board.Piece(colour, pins); glass.Thick = 0.004; glass.Alpha = 0.85; }
            ab = board.Band(EuclidBoard.Ink, A, B); bc = board.Band(EuclidBoard.Ink, B, C); cd = board.Band(EuclidBoard.Ink, C, D); de = board.Band(EuclidBoard.Ink, D, E); ea = board.Band(EuclidBoard.Ink, E, A); ac = board.Band(EuclidBoard.Ink, A, C); ad = board.Band(EuclidBoard.Ink, A, D); bd = board.Band(EuclidBoard.Ink, B, D); ob = board.Band(EuclidBoard.Ink, O, B); ef = board.Band(EuclidBoard.Ink, E, F); be = board.Band(EuclidBoard.Blue, B, E); ce = board.Band(EuclidBoard.Purple, C, E);
            EuclidAngle Asked(EuclidPin p, EuclidPin v, EuclidPin q, string colour, Func<Question> of) { EuclidAngle g = null; g = board.Angle(p, v, q, colour, () => of().Closed ? $"{Num(g.Size, 0)}°" : "?"); return g; }
            bac = board.Angle(B, A, C, EuclidBoard.Red); cad = board.Angle(C, A, D, EuclidBoard.Blue); bac.Reach = cad.Reach = 40; cad.Reach = 46;
            acb = Asked(A, C, B, EuclidBoard.Green, () => first); abc = board.Angle(A, B, C, EuclidBoard.Purple, () => ""); bdc = Asked(B, D, C, EuclidBoard.Red, () => same); bcd = Asked(B, C, D, EuclidBoard.Purple, () => opposite); aob = Asked(A, O, B, EuclidBoard.Green, () => centre); aef = Asked(A, E, F, EuclidBoard.Purple, () => outside); dae = Asked(D, A, E, EuclidBoard.Red, () => equal); ade = Asked(A, D, E, EuclidBoard.Green, () => equal);
            aef.Reach = 30; aef.Label.Sign.Card = true;                              // it stands on the dark frame
            ceb = board.Angle(C, E, B, EuclidBoard.Red, () => ""); dce = board.Angle(D, C, E, EuclidBoard.Red, () => ""); bdc2 = board.Angle(B, D, C, EuclidBoard.Red, () => ""); foreach (var g in new[] { ceb, dce, bdc2 }) g.Reach = 34;
            e1 = board.Equal(B, C, 2); e2 = board.Equal(D, E, 2); p1 = board.Parallel(B, E); p1.At = 0.3; p2 = board.Parallel(C, D);
            Ask(); Read("`C hat(A) D`", () => $"{Num(cad.Size, 0)}°"); ReadAfter(same, "`B hat(D) C`", () => $"{Num(bdc.Size, 0)}°"); ReadAfter(opposite, "`B hat(C) D`", () => $"{Num(bcd.Size, 0)}°");
            Formula = () => about == 7 ? "Prove: `C hat(B) E = B hat(E) D`" : $"`B hat(A) C = col({EuclidBoard.OnDarkRed} ; {a}°)`, `C hat(A) D = col({EuclidBoard.OnDarkBlue} ; {Num(cad.Size, 0)}°)`"; Message = Free;
        }
        /// <summary>Where D is on the circle when the angle CAD has this size.</summary>
        static double Turn(double size) => AtA + 180 - 2 * size;
        const string Free = "Drag D along the circle. E moves too, so that `DE = BC`. Which angles change, and which stay the same?";
        Action Look(int question, string say) => () => { about = question; move.Value = Turn(c); Message = say; };

        protected override void Pose(double dt)
        {
            E.Turn = move.Value - 2 * a; D.Place(); E.Place(); double l = EuclidBoard.Length(D.At, E.At); F.To(E.X + (E.X - D.X) / l * 1.7, E.Y + (E.Y - D.Y) / l * 1.7);
            var strips = new[] { ab, bc, cd, de, ea, ac, ad, bd, ob, ef, be, ce };
            // the strips that each question needs. The others are thin and grey
            var needed = about switch { 1 => new[] { ab, bc, ac }, 2 => new[] { ab, ac, bd, cd }, 3 => new[] { ab, ad, bc, cd }, 4 => new[] { ob, ac, bc }, 5 => new[] { ac, cd, de, ea, ef, ad }, 6 => new[] { bc, ab, ac, de, ea, ad, ef }, 7 => new[] { bc, cd, de, be, ce, bd }, _ => strips };
            foreach (var s in strips) { bool on = needed.Contains(s); s.Line.Pixels = about == 0 ? 3.5 : on ? 4.5 : 2; s.Colour = !on ? Dim : s == be ? EuclidBoard.Blue : s == ce ? EuclidBoard.Purple : EuclidBoard.Ink; }
            be.Visible = ce.Visible = about == 7; ad.Visible = ob.Visible = ef.Visible = F.Visible = true;
            bac.Visible = about < 7 && about != 4 && about != 5; cad.Visible = about < 6 && about != 1 && about != 2 && about != 4; acb.Visible = about == 1 || about == 4; abc.Visible = about == 1 && first.Closed; bdc.Visible = about == 2; bcd.Visible = about == 3; aob.Visible = about == 4; aef.Visible = about == 5 || about == 6; dae.Visible = ade.Visible = about == 6;
            ceb.Visible = dce.Visible = bdc2.Visible = about == 7; e1.Visible = e2.Visible = about == 0 || about >= 6; p1.Visible = p2.Visible = about == 7 && proof.Closed; O.Side = 240;
            board.Update();
        }

        /// <summary>The angle that the learner typed for an earlier question, if it was wrong and could be an angle here.</summary>
        static double? Wrong(Question q, double least, double most) { double v = q.TypedValue; return q.Closed && q.Got < q.Marks && v > least && v < most ? v : (double?)null; }

        void Ask()
        {
            Questions.Add(first = new Question
            {
                Number = "1.1", Concept = "Angle in a semicircle", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `A hat(C) B`.", Reply = Reply.Exact($"{90 - a}"),
                Slips = { new Slip { Code = "isosceles", Typed = () => $"{a}", Help = "AB and BC are not equal, so these angles are not equal. What does the diameter AC tell you about the angle at B?" }, new Slip { Code = "stopped-at-sum", Typed = () => $"{180 - a}", Help = "The three angles of triangle ABC add up to 180°. You know two of them." } },
                Working = () => new[] { $"`A hat(B) C = 90°` ({R.SemiCircle})", $"`A hat(C) B = 180° - 90° - {a}° = {90 - a}°` ({R.AngleSum})" },
                Show = Look(1, "Look at triangle ABC only. AC is a diameter. What do you know about the angle at B?"), Prove = Look(1, "The angle at B is 90°, because AC is a diameter.")
            });

            Questions.Add(same = new Question
            {
                Number = "1.2", Concept = "Angles in the same segment", Marks = 1, Level = 1, Unit = "°", Ask = "Write down the size of `B hat(D) C`.", Reply = Reply.Exact($"{a}"),
                Slips = { new Slip { Code = "doubled", Typed = () => $"{2 * a}", Help = "The angle at the centre is twice as large. But D is on the circle." }, new Slip { Code = "wrong-chord", Typed = () => $"{c}", Help = "Which chord joins the arms of the angle at D? Find another angle on the same chord." } },
                Working = () => new[] { $"`B hat(D) C = B hat(A) C = {a}°` ({R.SameSeg})" },
                Show = Look(2, "The arms of the angle at D end at B and C. Which other angle has arms that end at B and C?"), Prove = Look(2, "Both red angles stand on the chord BC. Drag D: its angle stays the same.")
            });

            Questions.Add(opposite = new Question
            {
                Number = "1.3", Concept = "Opposite angles of a cyclic quadrilateral", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `B hat(C) D`.", Reply = Reply.Exact($"{180 - a - c}"),
                Slips = { new Slip { Code = "opposite-equal", Typed = () => $"{a + c}", Help = "That is `B hat(A) D`. Opposite angles of a cyclic quadrilateral are not equal. What is their sum?" }, new Slip { Code = "part-of-the-angle", Typed = () => $"{180 - a}", Help = "The angle opposite C is the whole angle BAD, not only a part of it." }, new Slip { Code = "part-of-the-angle", Typed = () => $"{180 - c}", Help = "The angle opposite C is the whole angle BAD, not only a part of it." } },
                Working = () => new[] { $"`B hat(A) D = {a}° + {c}° = {a + c}°`", $"`B hat(C) D = 180° - {a + c}° = {180 - a - c}°` ({R.OppCyclic})" },
                Show = Look(3, "A, B, C and D are the corners of a quadrilateral. Which angle lies opposite C?"), Prove = Look(3, "The angles at A and C add up to 180°. Drag D: one grows as much as the other shrinks.")
            });

            Questions.Add(centre = new Question
            {
                Number = "1.4", Concept = "Angle at the centre", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `A hat(O) B`.", Reply = Reply.Exact($"{180 - 2 * a}"),
                Follow = () => Wrong(first, 0, 90) is double w ? Reply.Exact(Num(2 * w)) : null,
                Slips = { new Slip { Code = "not-doubled", Typed = () => $"{90 - a}", Help = "That is the angle at C, on the circle. O is the centre." }, new Slip { Code = "other-angle-at-centre", Typed = () => $"{2 * a}", Help = "That is `B hat(O) C`. The arms of `A hat(O) B` end at A and B." } },
                Working = () => new[] { $"`A hat(O) B = 2 * A hat(C) B` ({R.AtCentre})", $"`A hat(O) B = 2 * {90 - a}° = {180 - 2 * a}°`" },
                Show = Look(4, "The arms of the angle at O end at A and B. Which angle on the circle has arms that end there too?"), Prove = Look(4, "The angle at the centre is twice the angle at C.")
            });

            Questions.Add(outside = new Question
            {
                Number = "1.5", Concept = "Exterior angle of a cyclic quadrilateral", Marks = 3, Level = 2, Unit = "°", Ask = "Calculate the size of `A hat(E) F`.", Reply = Reply.Exact($"{90 - c}"),
                Slips = { new Slip { Code = "angle-inside", Typed = () => $"{90 + c}", Help = "That is `A hat(E) D`, inside the quadrilateral ACDE. F lies outside." }, new Slip { Code = "wrong-inside-angle", Typed = () => $"{c}", Help = "In the quadrilateral ACDE, which corner lies opposite E? Use the whole angle there." } },
                Working = () => new[] { $"`A hat(D) C = 90°` ({R.SemiCircle})", $"`A hat(C) D = 180° - 90° - {c}° = {90 - c}°` ({R.AngleSum})", $"`A hat(E) F = A hat(C) D = {90 - c}°` ({R.ExtCyclic})" },
                Show = Look(5, "ACDE is a cyclic quadrilateral, and DE is produced to F. Which corner of ACDE lies opposite E?"), Prove = Look(5, "The angle outside at E is equal to the angle inside at C.")
            });

            Questions.Add(equal = new Question
            {
                Number = "1.6", Concept = "Equal chords", Marks = 3, Level = 3, Unit = "°", Ask = "Remember that `BC = DE`. Calculate the size of `A hat(D) E`.", Reply = Reply.Exact($"{90 - a - c}"),
                Follow = () => Wrong(outside, a, 180) is double w ? Reply.Exact(Num(w - a)) : null,
                Slips = { new Slip { Code = "equal-to-equal-chord", Typed = () => $"{a}", Help = "The angle at D stands on the chord AE. Which angle stands on DE, the chord that is equal to BC?" }, new Slip { Code = "right-angle-at-e", Typed = () => $"{90 - a}", Help = "The angle at E inside triangle ADE is not 90°. AD is not a diameter." }, new Slip { Code = "added", Typed = () => $"{90 - c + a}", Help = "The exterior angle at E is equal to the sum of the two angles inside, at A and D." } },
                Working = () => new[] { $"`D hat(A) E = B hat(A) C = {a}°` ({R.EqualChords})", $"`A hat(E) F = D hat(A) E + A hat(D) E` ({R.ExtAngle})", $"`A hat(D) E = {90 - c}° - {a}° = {90 - a - c}°`" },
                Show = Look(6, "The strips with two marks are equal chords. Which angles at A stand on them? Then look at triangle ADE."), Prove = Look(6, "The two red angles at A stand on equal chords. Drag D: they stay equal.")
            });

            Questions.Add(proof = new Question
            {
                Number = "1.7", Concept = "Proof with accepted reasons", Marks = 5, Level = 3, Ask = "Two more strips, BE and CE, are put in. Prove that `C hat(B) E = B hat(E) D`. Choose the reasons.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`C hat(E) B = B hat(D) C` | [0]", "`B hat(D) C = D hat(C) E` | [1]", "`:. C hat(E) B = D hat(C) E`, so `BE || CD` | [2]", "`:. B hat(C) D + C hat(B) E = 180°` | [3]", "`B hat(C) D + B hat(E) D = 180°` | [4]", "`:. C hat(B) E = B hat(E) D` |" },
                    All = new[]
                    {
                        new Gap(R.SameSeg, R.EqualChords, R.AtCentre) { Help = "Both angles stand on the same chord BC. Where are E and D?" }, new Gap(R.EqualChords, R.SameSeg, R.OppEqualSides) { Help = "One angle stands on BC, and the other one stands on DE. What do you know about BC and DE?" },
                        new Gap(R.AltEqual, R.Alt("BE ∥ CD"), R.CorrespEqual) { Help = "The angles lie on different sides of CE. And in this row you PROVE that the lines are parallel." }, new Gap(R.CoInt("BE ∥ CD"), R.OppCyclic, R.CoIntSupp) { Help = "Now you KNOW that the lines are parallel. The two angles lie between them, on the same side of BC." },
                        new Gap(R.OppCyclic, R.CoInt("BE ∥ CD"), R.ExtCyclic) { Help = "C and E are corners of BCDE. How do they lie in this quadrilateral?" }
                    }
                },
                Why = $"\"{R.AltEqual}\" proves that lines are parallel. \"{R.CoInt("BE ∥ CD")}\" uses lines that are parallel already, so it names them.",
                Show = Look(7, "The three red angles stand on BC or on DE. Then look at BE and CD."), Prove = Look(7, "BE and CD are parallel. Drag D: they stay parallel, because BC and DE stay equal.")
            });
        }
    }
}
