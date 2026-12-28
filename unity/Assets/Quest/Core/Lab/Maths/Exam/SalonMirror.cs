using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Round mirrors in a hair salon, in three figures. First the proof of the theorem of the tangent and the chord, with a shelf as the tangent.
    /// Then a strap from a hook makes two tangents: angles, and the proof that DB is parallel to OS. Last the radius, from two lengths.
    /// </summary>
    public class SalonMirror : MathsProblem
    {
        const string Dim = "94A3B8", Leather = "8A5A33", Glass = "EAF4FA"; const double Hook = 5.6, Edge = -5.5, Small = 3.9;
        int t, atS, r, p, h;                                   // the angle LKQ; the angle ASB at the start; the third mirror: its radius, SA and TS
        int about; bool join, left; int Figure => figure.Index;
        LabChoice figure; LabSlider moveR, strap; EuclidBoard board; EuclidCircle rim; Shape glass, belt; string worn = ""; Question proof, atA, atD, rest, parallel, radius;
        EuclidPin O, P, K, Q, L, Point, N, S, A, B, D, M, T; EuclidBand pkq, kl, lr, rk, kn, nl, sa, sb, ab, ad, db, os, ob; EuclidLength saL, tsL, oaL; EuclidMark s1, s2, r1, r2;
        EuclidAngle lkq, kRl, kNl, kLn, asb, sab, adb, bad, abd, amo, oas;

        public override string Id => "exam-euclid-tangent-chord";
        public override string Title => "Mirrors in the hair salon";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove the theorem about a tangent and a chord. Then find angles and a length for a round mirror that hangs from a strap.";
        public override string[] Problem => new[]
        {
            "Naledi has a hair salon in Mahikeng with round mirrors on the wall. The scene shows three figures. O is the centre of the circle in each one.",
            "Figure 1: The mirror stands on a straight shelf. The edge PKQ of the shelf is a tangent to the circle at K. L and R are points on the circle.",
            $"Figure 2: A leather strap goes from the hook S around the mirror. Its straight parts SA and SB are tangents to the circle at A and B. AD is a diameter. OS cuts AB at M. `A hat(S) B = {atS}°`.",
            $"Figure 3: Another mirror hangs in the same way. T is the highest point of this mirror, and OTS is a straight line. `SA = {p}` cm and `TS = {h}` cm."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P2, question 8", "NSC May/June 2023 P2, question 8", "NSC November 2025 P2, question 9" };
        public override string Model => "The strap is thin, and it lies exactly on the edge of the mirror. The hook is one point. A real strap is about 3 cm wide and 3 mm thick.";
        public override string[] DataSheet => new[] { "A tangent touches the circle at one point only.", "A kite has two pairs of equal sides that lie next to each other.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            t = Random.Next(46, 67); atS = 2 * Random.Next(34, 44); left = Random.Next(2) == 0;
            // r^2 + p^2 = (r + h)^2 in whole centimetres
            var fits = new List<(int, int, int)>(); for (int a = 15; a <= 50; a++) for (int b = 18; b <= 60; b++) for (int c = 6; c < a; c++) if (a * a + b * b == (a + c) * (a + c) && 4 * c > a) fits.Add((a, b, c));
            (r, p, h) = fits[Random.Next(fits.Count)];
            Scene.Room = "EuclidExamSalonWall"; board = new EuclidBoard(Scene, -5.7, 5.7, -6.2, 6.4) { Bottom = 58, Side = 6 }; glass = Scene.Shape(Glass); belt = Scene.Shape(Leather); rim = board.Circle(EuclidBoard.Ink, 0, 0, 4.7);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2", "Figure 3" }, () => { about = 0; join = false; Message = Free; });
            moveR = Slider("r", "Move R along the circle", 475, 605, 5, 5 * Random.Next(100, 117), "", () => Message = Free); moveR.Format = v => Math.Abs(v - 540) < 20 ? "on the left" : v < 540 ? "nearer to the top" : "nearer to K"; moveR.Visible = () => Figure == 0;
            strap = Slider("s", "Change the length of the strap", 68, 86, 2, atS, "°", () => { if (about == 0) Message = Free; }); strap.Format = v => $"AŜB = {Num(v)}°"; strap.Visible = () => Figure == 1;

            O = board.Pin("O", 0, 0); P = board.Pin("P", -5.2, Edge); Q = board.Pin("Q", 5.2, Edge); K = board.OnRim(rim, "K", 270); L = board.OnRim(rim, "L", 270 + 2 * t); Point = board.OnRim(rim, "R", 540); N = board.OnRim(rim, "N", 90, EuclidBoard.Purple); board.Slide(Point, moveR);
            S = board.Pin("S", 0, Hook); A = board.OnRim(rim, "A", 0); B = board.OnRim(rim, "B", 0); D = board.OnRim(rim, "D", 0); M = board.Pin("M", 0, 0); T = board.OnRim(rim, "T", 90);
            O.Slider = strap; O.Grip = board.Plane.Grip(strap.Id, strap.Label, 0, 0, (x, y) => { double d = Hook - y; if (d > Small) strap.Set(2 * Math.Asin(Small / d) * 180 / Math.PI); }, 0, EuclidBoard.Red); O.Grip.Enabled = () => strap.Enabled() && strap.Visible();

            EuclidBand Line(EuclidPin u, EuclidPin v) => board.Band(EuclidBoard.Ink, u, v);
            pkq = board.Band(EuclidBoard.Ink, P, K, Q); kl = Line(K, L); lr = Line(L, Point); rk = Line(Point, K); kn = board.Dashed(EuclidBoard.Purple, K, N); nl = board.Dashed(EuclidBoard.Purple, N, L); sa = Line(S, A); sb = Line(S, B); ab = Line(A, B); ad = Line(A, D); db = Line(D, B); os = Line(O, S); ob = board.Dashed(EuclidBoard.Ink, O, B);
            string Size(EuclidAngle g) => $"{Num(g.Size, 0)}°"; EuclidAngle Hidden(EuclidPin u, EuclidPin v, EuclidPin w, string colour, Func<Question> of) { EuclidAngle g = null; g = board.Angle(u, v, w, colour, () => of().Closed ? Size(g) : "?"); return g; }
            string Mark() => proof.Closed ? "`s`" : ""; lkq = board.Angle(L, K, Q, EuclidBoard.Red, Mark); kRl = board.Angle(K, Point, L, EuclidBoard.Blue, Mark); kNl = board.Angle(K, N, L, EuclidBoard.Green, Mark); kLn = board.Angle(K, L, N, EuclidBoard.Purple, () => proof.Closed ? "" : "?");
            asb = board.Angle(A, S, B, EuclidBoard.Green, () => Size(asb)); sab = Hidden(S, A, B, EuclidBoard.Red, () => atA); adb = Hidden(A, D, B, EuclidBoard.Blue, () => atD); bad = Hidden(B, A, D, EuclidBoard.Purple, () => rest); abd = board.Angle(A, B, D, EuclidBoard.Amber, () => parallel.Closed ? "" : "?"); amo = board.Angle(A, M, O, EuclidBoard.Amber, () => parallel.Closed ? "" : "?"); oas = board.Angle(O, A, S, EuclidBoard.Red, () => radius.Closed ? "" : "?");
            saL = board.Length(S, A, () => $"{p} cm"); tsL = board.Length(T, S, () => $"{h} cm"); oaL = board.Length(O, A, () => radius.Closed ? $"{r} cm" : "?", EuclidBoard.Red); s1 = board.Equal(S, A, 2); s2 = board.Equal(S, B, 2); r1 = board.Equal(O, A); r2 = board.Equal(O, B);

            Ask(); ReadAfter(atA, "`S hat(A) B`", () => Figure == 1 ? Size(sab) : "–"); ReadAfter(atD, "`A hat(D) B`", () => Figure == 1 ? Size(adb) : "–"); ReadAfter(radius, "Radius in figure 3", () => $"{r} cm");
            Formula = () => Figure == 0 ? $"Prove: `col({EuclidBoard.OnDarkRed} ; L hat(K) Q) = col({EuclidBoard.OnDarkBlue} ; hat(R))`" : Figure == 1 ? $"`A hat(S) B = col({EuclidBoard.OnDarkGreen} ; {Num(strap.Value)}°)`, and AD is a diameter" : $"`SA = {p}` cm and `TS = {h}` cm"; Message = Free;
        }
        string Free => Figure == 0 ? "Drag R along the circle. The shelf PKQ and the chord KL stay where they are." : Figure == 1 ? "Drag O up or down. With a longer strap the mirror hangs lower. Which angles change?" : "The strap touches the circle at A and at B. Which angle do you know at A?";
        Action Look(int to, int question, string say, bool lines = false) => () => { figure.Index = to; about = question; join = lines; if (to == 1) strap.Value = atS; Message = say; };

        protected override void Pose(double dt)
        {
            bool one = Figure == 0, two = Figure == 1, three = Figure == 2, hangs = !one; double half = two ? strap.Value / 2 : Math.Asin((double)r / (r + h)) * 180 / Math.PI, far = 1 / Math.Sin(half * Math.PI / 180);   // OS : r
            bool phone = board.Plane.UnitX / board.Plane.Pixel < 22;                     // TS is too short for its label on a phone. The formula shows it
            rim.R = one ? 4.7 : two ? Small : 10.8 / (1 + far); rim.Y = one ? Edge + rim.R : Hook - rim.R * far; O.To(0, rim.Y); A.Turn = left ? 180 - half : half; B.Turn = 180 - A.Turn; D.Turn = A.Turn + 180;
            foreach (var q in board.Pins) q.Place(); M.To(0, A.Y);
            foreach (var q in new[] { P, K, Q, L, Point }) q.Visible = one; N.Visible = kn.Visible = nl.Visible = one && join; foreach (var q in new[] { S, A, B }) q.Visible = hangs; D.Visible = two; M.Visible = two && (about == 0 || about == 5); T.Visible = three;
            foreach (var w in new[] { pkq, kl, lr, rk }) w.Visible = one; foreach (var w in new[] { sa, sb, ab, ad, db, os }) w.Visible = two || three && (w == sa || w == sb || w == os); ob.Visible = two && about == 5; if (three) { ad.Visible = true; ad.Pins = new[] { A, O }; } else ad.Pins = new[] { A, D };
            // the lines that each question needs. The others are thin and grey
            var needed = two ? about switch { 2 => new[] { sa, sb, ab }, 3 => new[] { sa, ab, ad, db }, 4 => new[] { sa, ab, ad }, 5 => new[] { sa, sb, ab, ad, db, os }, _ => null } : null;
            foreach (var w in new[] { sa, sb, ab, ad, db, os }) { bool on = needed == null || needed.Contains(w); w.Line.Pixels = needed == null ? 3.5 : on ? 4.5 : 2; w.Colour = on ? EuclidBoard.Ink : Dim; }
            lkq.Visible = kRl.Visible = one; kNl.Visible = kLn.Visible = one && join; kLn.Square = proof.Closed; asb.Visible = two && (about == 0 || about == 2); asb.Reach = phone ? 22 : 34; sab.Visible = two && about != 5; adb.Visible = two && (about == 0 || about == 3); bad.Visible = two && (about == 0 || about == 4); abd.Visible = amo.Visible = two && about == 5; abd.Square = amo.Square = parallel.Closed; oas.Visible = three; oas.Square = radius.Closed;
            // equal colours show equal angles only after the proof
            kRl.Colour = proof.Closed ? EuclidBoard.Red : EuclidBoard.Blue; kNl.Colour = proof.Closed ? EuclidBoard.Red : EuclidBoard.Green; adb.Colour = atD.Closed ? EuclidBoard.Red : EuclidBoard.Blue;
            saL.Visible = oaL.Visible = three; tsL.Visible = three && !phone; saL.Other = left; tsL.Other = !left; oaL.Other = !left; s1.Visible = s2.Visible = two && about == 2 && atA.Closed || two && about == 5; r1.Visible = r2.Visible = two && about == 5;
            K.Side = 270; O.Side = one ? join ? 180 : 60 : three ? 270 : left ? 200 : -20; S.Side = 90; T.Side = left ? 45 : 135; M.Side = left ? 45 : 135; N.Side = 90; P.Side = Q.Side = 90;
            board.Update(); Hang(hangs, half);
        }

        /// <summary>The glass, and the strap from the hook around the edge of the mirror. The strap lies just outside the circle.</summary>
        void Hang(bool hangs, double half)
        {
            belt.Visible = hangs; string key = $"{rim.R:R} {rim.Y:R} {hangs}"; if (key == worn) return; worn = key; const double wide = 0.3; double k = rim.R + wide / 2, a = half * Math.PI / 180; var face = board.Plane.Face;
            glass.Fill(Enumerable.Range(0, 72).Select(i => new V3(rim.R * Math.Cos(i * Math.PI / 36), rim.Y + rim.R * Math.Sin(i * Math.PI / 36), 0.3)).ToArray(), face); if (!hangs) return;
            V3 On(double turn) => new V3(k * Math.Cos(turn), rim.Y + k * Math.Sin(turn), 0.2); var parts = new List<(V3, V3)>(); double from = Math.PI - a, all = Math.PI + 2 * a; int n = 60;
            for (int i = 0; i < n; i++) parts.Add((On(from + all * i / n - 0.01), On(from + all * (i + 1) / n + 0.01)));
            double ox = Math.Cos(a) * wide / 2, oy = Math.Sin(a) * wide / 2; parts.Add((On(from), new V3(-ox, Hook + oy, 0.2))); parts.Add((On(a), new V3(ox, Hook + oy, 0.2)));
            belt.Strips(parts, wide, face);
        }

        void Ask()
        {
            int half = atS / 2, base_ = 90 - half;
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: the tangent-chord theorem", Marks = 5, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `L hat(K) Q = hat(R)`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw the diameter KN, and draw NL. | {R.Construction}", "`K hat(L) N = 90°` | [0]", $"`:. hat(N) + N hat(K) L = 90°` | {R.AngleSum}", "`N hat(K) L + L hat(K) Q =` [1] | [2]", "`:. L hat(K) Q =` [3] |", "But `hat(N) = hat(R)` | [4]", "`:. L hat(K) Q = hat(R)` |" },
                    All = new[]
                    {
                        new Gap(R.SemiCircle, R.TanRadius, R.SameSeg) { Help = "KN is a diameter, and L is on the circle." }, new Gap("`90°`", "`180°`", "`hat(R)`") { Help = "These two angles together are `N hat(K) Q`. What do you know about a tangent and a radius?" },
                        new Gap(R.TanDiameter, R.SemiCircle, R.StraightLine) { Help = "KQ touches the circle at K, and KN is a diameter." }, new Gap("`hat(N)`", "`N hat(K) L`", "`K hat(L) N`") { Help = "Compare the two lines that end in 90°. Which angle is in both of them?" },
                        new Gap(R.SameSeg, R.AtCentre, R.TanChord) { Help = "N and R are both on the circle, on the same side of KL. You may not use the theorem that you are proving." }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.TanChord}\".",
                Show = Look(0, 1, "The dashed line KN is a diameter. It makes a right angle with the shelf. Where else is there a right angle?", true), Prove = Look(0, 1, "The three red angles are equal. Drag R: its angle stays `s`.", true)
            });

            Questions.Add(atA = new Question
            {
                Number = "1.2", Concept = "Two tangents from the same point", Marks = 3, Level = 2, Unit = "°", Ask = $"In figure 2, `A hat(S) B = {atS}°`. Calculate the size of `S hat(A) B`.", Reply = Reply.Exact($"{base_}"),
                Slips =
                {
                    new Slip { Code = "not-halved", Typed = () => $"{180 - atS}", Help = "That is the sum of `S hat(A) B` and `S hat(B) A`. What do you know about these two angles?" }, new Slip { Code = "halved-the-angle-at-s", Typed = () => $"{half}", Help = "You halved the angle at S. First find out what is left for the angles at A and B." },
                    new Slip { Code = "wrong-equal-angles", Typed = () => $"{atS}", Help = "Equal angles lie opposite equal sides. Which two sides of triangle SAB are equal?" }, new Slip { Code = "tangent-and-chord", Typed = () => "90", Help = "The tangent SA is perpendicular to the radius OA, not to the chord AB." }
                },
                Working = () => new[] { $"`SA = SB` ({R.Tangents})", $"`S hat(A) B = S hat(B) A` ({R.OppEqualSides})", $"`S hat(A) B = (180° - {atS}°)/2 = {base_}°` ({R.AngleSum})" },
                Show = Look(1, 2, "SA and SB are tangents from the same point S. What does this tell you about triangle SAB?"), Prove = Look(1, 2, "SA and SB are equally long, so the angles at A and B are equal. Drag O: this is true for every strap.")
            });

            Questions.Add(atD = new Question
            {
                Number = "1.3", Concept = "Angle between a tangent and a chord", Marks = 2, Level = 1, Unit = "°", Ask = "Write down the size of `A hat(D) B`.", Reply = Reply.Exact($"{base_}"), Follow = () => atA.Missed && atA.TypedValue > 0 && atA.TypedValue < 90 ? Reply.Exact(Num(atA.TypedValue)) : null,
                Slips = { new Slip { Code = "angle-at-centre", Typed = () => $"{2 * base_}", Help = "That is the angle `A hat(O) B` at the centre. D is on the circle." }, new Slip { Code = "angle-at-s", Typed = () => $"{atS}", Help = "S is not on the circle, so `A hat(S) B` and `A hat(D) B` are not in the same segment. Use the tangent SA." }, new Slip { Code = "supplementary", Typed = () => $"{180 - base_}", Help = "The angle between a tangent and a chord is EQUAL to the angle in the opposite segment." } },
                Working = () => new[] { $"`A hat(D) B = S hat(A) B = {base_}°` ({R.TanChord})" },
                Show = Look(1, 3, "Look at the tangent SA and the chord AB. D lies on the other side of this chord."), Prove = Look(1, 3, "The two red angles are equal. Drag O: they stay equal.")
            });

            Questions.Add(rest = new Question
            {
                Number = "1.4", Concept = "Tangent and diameter", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `B hat(A) D`.", Reply = Reply.Exact($"{half}"), Follow = () => atA.Missed && atA.TypedValue > 0 && atA.TypedValue < 90 ? Reply.Exact(Num(90 - atA.TypedValue)) : null,
                Slips = { new Slip { Code = "same-as-sab", Typed = () => $"{base_}", Help = "AB doesn't halve the angle at A. How large is the whole angle `S hat(A) D`?" }, new Slip { Code = "whole-angle", Typed = () => "90", Help = "That is the whole angle `S hat(A) D`. The chord AB cuts it into two parts." }, new Slip { Code = "used-180", Typed = () => $"{180 - base_}", Help = "`S hat(A) D` is not a straight angle. SA is a tangent, and AD is a diameter." } },
                Working = () => new[] { $"`S hat(A) D = 90°` ({R.TanDiameter})", $"`B hat(A) D = 90° - {base_}° = {half}°`" },
                Show = Look(1, 4, "AB cuts the angle `S hat(A) D` into two parts. AD goes through O. How large is the whole angle?"), Prove = Look(1, 4, "Together the two angles at A are 90°. Drag O: one grows as much as the other shrinks.")
            });

            Questions.Add(parallel = new Question
            {
                Number = "1.5", Concept = "Proof: parallel lines in a circle with two tangents", Marks = 4, Level = 3, Ask = "Prove that `DB || OS`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`A hat(B) D = 90°` | [0]", $"`OA = OB` | {R.Radii}", "`SA = SB` | [1]", "`:.` AOBS is a [2]. |", "`:. A hat(M) O = 90°` | [3]", "`:. A hat(M) O = A hat(B) D` | both 90°", "`:. DB || OS` | [4]" },
                    All = new[]
                    {
                        new Gap(R.SemiCircle, R.TanDiameter, R.TanChord) { Help = "The arms of this angle end at A and D. What is AD?" },
                        new Gap(R.Tangents, R.TanRadius, R.TanChord) { Help = "SA and SB are both tangents, and both start at S." }, new Gap("kite", "rhombus", "parallelogram") { Help = "OA is as long as OB, and SA is as long as SB. Is OA as long as SA?" },
                        new Gap(R.KiteDiags, R.ToMidpt, R.TanRadius) { Help = "Use the row above. AB and OS are the diagonals of AOBS." }, new Gap(R.CorrespEqual, R.AltEqual, R.Corresp("DB ∥ OS")) { Help = "Both angles lie on the same side of AB, and on the same side of the lines OS and DB. And here you PROVE that the lines are parallel." }
                    }
                },
                Why = $"\"{R.CorrespEqual}\" proves that lines are parallel. \"{R.Corresp("DB ∥ OS")}\" uses lines that are parallel already.",
                Show = Look(1, 5, "The strokes show equal lines. Look at the quadrilateral AOBS and its diagonals AB and OS."), Prove = Look(1, 5, "Both amber angles are 90°. Drag O: DB stays parallel to OS.")
            });

            var slips = new List<Slip> { new Slip { Code = "diameter", Typed = () => $"{2 * r}", Help = "That is the diameter of the mirror. The question asks for the radius." }, new Slip { Code = "stopped-at-os", Typed = () => $"{r + h}", Help = "That is the whole length OS. Which part of it is the radius?" }, new Slip { Code = "ts-is-not-os", Typed = () => Root(p * p + h * h), Help = "TS is only the part of OS outside the circle. Write OS in terms of `r`." } };
            if (p > h) slips.Add(new Slip { Code = "ts-is-not-os", Typed = () => Root(p * p - h * h), Help = "TS is only the part of OS outside the circle. Write OS in terms of `r`." });
            Questions.Add(radius = new Question
            {
                Number = "1.6", Concept = "Radius from a tangent", Marks = 4, Level = 3, Unit = "cm", Ask = $"In figure 3, `SA = {p}` cm and `TS = {h}` cm. Calculate the radius of this mirror. Let `OA = r`.", Reply = Reply.Exact($"{r}"), Slips = slips,
                Working = () => new[] { $"`O hat(A) S = 90°` ({R.TanRadius})", $"`OS = OT + TS = r + {h}`", $"`(r + {h})^2 = r^2 + {p}^2` ({R.Pythagoras})", $"`r^2 + {2 * h}r + {h * h} = r^2 + {p * p}`, so `{2 * h}r = {p * p - h * h}` and `r = {r}` cm" },
                Show = Look(2, 6, "OT and OA are radii. Write the three sides of triangle OAS with `r`."), Prove = Look(2, 6, $"Triangle OAS has the sides {r} cm, {p} cm and {r + h} cm. It has a right angle at A.")
            });
        }
    }
}
