using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// The plan of a round lodge, in two figures. Figure 1 is a chord with a perpendicular from the centre, for the prescribed proof. Figure 2 is a
    /// parallelogram ABCD with a circle through A, B and C, and a line BT: short proofs that two sides are equal, that a chord is a diameter, that a line is
    /// a tangent, and that a point is a midpoint. The learner moves C along the wall.
    /// </summary>
    public class RoundLodge : MathsProblem
    {
        const double Big = 3.3, Low = -0.45; const string Dim = "94A3B8";     // the radius of the wall on the board, and how low its centre lies
        /// <summary>NB, BG and NG in tenths of a metre, for the triangle NBG with a right angle at B. The angle ATB is x, and tan x = NB/BG.</summary>
        static readonly int[][] walls = { new[] { 75, 40, 85 }, new[] { 60, 32, 68 }, new[] { 90, 48, 102 }, new[] { 45, 24, 51 }, new[] { 45, 28, 53 }, new[] { 90, 56, 106 }, new[] { 56, 33, 65 }, new[] { 77, 36, 85 } };
        int nb, bg, ng, sx; double x0, tilt; int about; bool First => figure.Index == 0; double X => x0 + moveC.Value;
        LabChoice figure; LabSlider moveM, moveC; EuclidBoard board; EuclidCircle rim; Prop lodge; Question proof, equal, apex, middle, four, wall;
        EuclidPin O, K, L, M, A, B, C, D, E, T, N, G; EuclidBand kl, om, ok, ol, ab, bc, cd, da, ae, ac, ct, bt, gn; EuclidPiece deck, one, two; EuclidAngle atM, atB, atD, atE, dae, eac, bac, atT, ang, acb, abt; EuclidMark k1, k2, r1, r2, s1, s2, g1, g2, p1, p2; EuclidLength ngL, bgL, aeL;

        public override string Id => "exam-euclid-equal-sides";
        public override string Title => "The plan of a round lodge";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Write short proofs: two sides are equal, a chord is a diameter, a line is a tangent, a point is a midpoint. Then use them to find a length.";
        public override string[] Problem => new[]
        {
            "Karabo draws the plan of a round lodge near Clarens. The scene shows the plan from above.",
            "Figure 1: The dining room is a circle with centre O. The counter KL is a chord, and `OM perp KL` with M on KL.",
            "Figure 2: The wall of the lodge is a circle through A, B and C. ABCD is a wooden floor in the form of a parallelogram, and its corner D lies outside the wall. CD cuts the circle at E. `A hat(B) C = x`.",
            "In figure 2, AC is produced to T, and BT is a straight fence. N is the midpoint of AB, and G is a point on BT."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 10", "NSC November 2022 P2, question 9", "NSC May/June 2021 P2, question 10" };
        public override string Model => "The walls and the fence are lines without a width. A real wall is about 20 cm thick, so a builder measures from the middle of each wall.";
        public override string[] DataSheet => new[] { "The opposite sides of a parallelogram are parallel.", "\"Produced\" means that a line is made longer.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            var w = walls[Random.Next(walls.Length)]; nb = w[0]; bg = w[1]; ng = w[2]; sx = Random.Next(2) * 2 - 1; x0 = Math.Atan2(nb, bg) * 180 / Math.PI; tilt = 270 + (Random.Next(2) * 2 - 1) * Random.Next(8, 26);
            Scene.Room = "EuclidExamMeadow"; lodge = Scene.Add("EuclidExamLodge"); board = new EuclidBoard(Scene, -5.6, 5.6, -4.2, 4.3, 1, new V3(0, 0.02, 0), true) { Top = 68, Bottom = 54, Side = 6 }; rim = board.Circle(EuclidBoard.Ink, 0, Low, Big);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2" }, () => { about = 0; Message = Free; });
            moveM = Slider("m", "Move the counter KL", 0.9, 2.4, 0.05, 1.7, "", () => { if (about == 0) Message = Free; }); moveM.Format = v => v < 1.4 ? "near O" : v > 1.95 ? "near the wall" : "in between"; moveM.Visible = () => First;
            moveC = Slider("c", "Move C along the wall", (int)Math.Ceiling(56 - x0), (int)Math.Floor(67 - x0), 1, 0, "°", () => { if (about == 0) Message = Free; }); moveC.Format = v => v == 0 ? "at its place" : v > 0 ? "nearer to B" : "further from B"; moveC.Visible = () => !First;

            EuclidPin Pin(string name) => board.Pin(name, 0, 0); O = Pin("O"); K = Pin("K"); L = Pin("L"); M = Pin("M"); A = Pin("A"); B = Pin("B"); C = Pin("C"); D = Pin("D"); E = Pin("E"); T = Pin("T"); N = Pin("N"); G = Pin("G");
            void Pull(EuclidPin pin, LabSlider slider, Func<double, double, double> value) { pin.Slider = slider; pin.Grip = board.Plane.Grip(slider.Id, slider.Label, 0, 0, (px, py) => slider.Set(value(px, py)), 0, EuclidBoard.Red); pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); }
            Pull(M, moveM, (px, py) => (px - O.X) * Math.Cos(tilt * Math.PI / 180) + (py - O.Y) * Math.Sin(tilt * Math.PI / 180)); Pull(C, moveC, (px, py) => 90 - Math.Atan2(py - rim.Y, sx * (px - rim.X)) * 90 / Math.PI - x0);
            EuclidPiece Cut(string colour, double alpha, double lift, params EuclidPin[] pins) { var c = board.Piece(colour, pins); c.Thick = 0.002; c.Alpha = alpha; c.Lift = lift; return c; }
            deck = Cut("E2B877", 0.55, 0.01, A, B, C, D); one = Cut("FDE047", 0.6, 0.02, A, D, E); two = Cut("93C5FD", 0.6, 0.024, A, B, C);
            EuclidBand Line(string colour, params EuclidPin[] pins) => board.Band(colour, pins); kl = Line(EuclidBoard.Blue, K, L); om = Line(EuclidBoard.Blue, O, M); ok = board.Dashed(EuclidBoard.Purple, O, K); ol = board.Dashed(EuclidBoard.Purple, O, L);
            ab = Line(EuclidBoard.Blue, A, B); bc = Line(EuclidBoard.Blue, B, C); cd = Line(EuclidBoard.Blue, C, D); da = Line(EuclidBoard.Blue, D, A); ae = Line(EuclidBoard.Blue, A, E); ac = Line(EuclidBoard.Blue, A, C); ct = Line(EuclidBoard.Blue, C, T); bt = Line(EuclidBoard.Blue, B, T); gn = Line(EuclidBoard.Blue, N, G);
            EuclidAngle Corner(EuclidPin a, EuclidPin v, EuclidPin c, string colour, Func<string> text) => board.Angle(a, v, c, colour, text); const string red = EuclidBoard.Red, green = EuclidBoard.Green, amber = EuclidBoard.Amber;
            atM = Corner(O, M, K, red, () => ""); atB = Corner(A, B, C, red, () => "`x`"); atD = Corner(A, D, E, red, () => "`x`"); atE = Corner(A, E, D, red, () => "`x`"); dae = Corner(D, A, E, green, () => apex.Closed ? "" : "?"); eac = Corner(E, A, C, amber, () => middle.Closed ? "" : "?"); bac = Corner(B, A, C, EuclidBoard.Purple, () => about == 5 && Narrow ? "" : "`90° - x`"); atT = Corner(A, T, B, red, () => "`x`"); ang = Corner(A, N, G, amber, () => "`90° + x`");
            acb = Corner(A, C, B, EuclidBoard.Ink, () => ""); abt = Corner(A, B, T, EuclidBoard.Ink, () => ""); bac.Reach = 40; dae.Reach = 30; eac.Reach = 52;
            k1 = board.Equal(K, M); k2 = board.Equal(M, L); r1 = board.Equal(O, K, 2, EuclidBoard.Purple); r2 = board.Equal(O, L, 2, EuclidBoard.Purple); s1 = board.Equal(A, D); s2 = board.Equal(A, E); g1 = board.Equal(B, G); g2 = board.Equal(G, T); p1 = board.Parallel(N, G); p2 = board.Parallel(A, C);
            ngL = board.Length(N, G, () => $"{Num(ng / 10.0)} m"); bgL = board.Length(B, G, () => $"{Num(bg / 10.0)} m"); aeL = board.Length(A, E, () => wall.Closed ? $"{Num(Long, 2)} m" : "?", red);

            Ask(); string Size(EuclidAngle g) => $"{Num(g.Size, 1)}°"; Read("`x`", () => First ? "–" : Size(atB)); ReadAfter(apex, "`D hat(A) E`", () => First ? "–" : Size(dae)); ReadAfter(middle, "`E hat(A) C`", () => First ? "–" : Size(eac));
            Formula = () => First ? "`OM perp KL`" : "ABCD is a parallelogram, `A hat(B) C = x`"; Message = Free;
        }
        /// <summary>AE = BC in metres: the height on the longest side of triangle ABT, which has a right angle at B.</summary>
        double Long => 2.0 * nb * bg / ng / 10;
        /// <summary>On a phone there is no room for the names of both angles between NG and AT. The learner knows the one at A from question 1.4.</summary>
        bool Narrow => Big * board.Plane.UnitX / board.Plane.Pixel < 105;
        string Free => First ? "Drag M. The counter KL moves, and OM stays perpendicular to it. Compare KM and ML." : "Drag C. ABCD stays a parallelogram, and E moves along the wall. Which lengths stay equal?";
        Action Look(int question, string say) => () => { figure.Index = question == 1 ? 0 : 1; about = question; moveC.Value = 0; Message = say; };

        protected override void Pose(double dt)
        {
            Place(); bool f1 = First, f2 = !First, join = f1 && about == 1, line = f2 && (about == 0 || about >= 5);
            foreach (var u in new[] { O, K, L, M }) u.Visible = f1; foreach (var u in new[] { A, B, C, D, E }) u.Visible = f2; D.Visible = E.Visible = f2 && about != 5; foreach (var u in new[] { T, N, G }) u.Visible = line;
            kl.Visible = om.Visible = f1; ok.Visible = ol.Visible = join; atM.Visible = f1; k1.Visible = k2.Visible = r1.Visible = r2.Visible = join && proof.Closed;
            // the lines that each question needs. The others are thin and grey
            var needed = about switch { 2 => new[] { ab, bc, cd, da, ae }, 3 => new[] { cd, da, ae }, 4 => new[] { ab, bc, cd, da, ae, ac }, 5 => new[] { ab, bc, ac, ct, bt, gn }, 6 => new[] { ab, bc, da, ae, ac, ct, bt, gn }, _ => null };
            foreach (var w in new[] { ab, bc, cd, da, ae, ac, ct, bt, gn }) { bool on = needed == null || needed.Contains(w); w.Visible = f2 && (about == 5 ? on : w == ct || w == bt || w == gn ? line : w != ac || about == 0 || about >= 4); w.Line.Pixels = on ? 4.5 : 2.5; w.Colour = on ? EuclidBoard.Blue : Dim; }
            bool known = f2 && equal.Closed, right = f2 && about >= 5 && four.Closed; deck.Visible = f2 && about != 5; one.Visible = f2 && (about == 2 || about == 3 || about == 6 && wall.Closed); two.Visible = f2 && about == 6 && wall.Closed;
            atB.Visible = f2 && about != 3; atD.Visible = atE.Visible = known && (about == 2 || about == 3); s1.Visible = s2.Visible = known && about > 0 && about != 5; dae.Visible = f2 && (about == 3 || about == 4 && apex.Closed); eac.Visible = f2 && about == 4; bac.Visible = f2 && (about == 4 || about == 5); atT.Visible = ang.Visible = f2 && about == 5;
            acb.Visible = abt.Visible = right; g1.Visible = g2.Visible = p1.Visible = p2.Visible = right && about == 5; ngL.Visible = bgL.Visible = aeL.Visible = f2 && about == 6;
            ngL.Other = sx < 0; bac.Reach = about == 5 ? 26 : 40; bgL.Other = sx > 0; aeL.Other = sx > 0;
            O.Side = 90; M.Side = tilt; K.Side = 200; L.Side = -20; A.Side = sx > 0 ? 225 : -45; B.Side = sx > 0 ? -45 : 225; C.Side = sx > 0 ? 70 : 110; E.Side = D.Side = T.Side = 90; N.Side = 270; G.Side = sx > 0 ? 0 : 180; lodge.At = board.Plane.At(rim.X, rim.Y);
            board.Update();
        }

        void Place()
        {
            double t = tilt * Math.PI / 180, d = moveM.Value, half = Math.Sqrt(Big * Big - d * d), x = X * Math.PI / 180; rim.X = First ? 0 : sx * 0.4 * Big; O.To(0, Low); M.To(d * Math.Cos(t), Low + d * Math.Sin(t)); K.To(M.X + half * Math.Sin(t), M.Y - half * Math.Cos(t)); L.To(M.X - half * Math.Sin(t), M.Y + half * Math.Cos(t));
            // figure 2 with the centre at the origin, A on the left and B on the right
            (double, double) At(double px, double py) => (sx * (px + 0.4) * Big, Low + py * Big); double cx = -Math.Cos(2 * x), cy = Math.Sin(2 * x), up = 2 / Math.Tan(x);
            A.To(At(-1, 0)); B.To(At(1, 0)); N.To(At(0, 0)); C.To(At(cx, cy)); D.To(At(cx - 2, cy)); E.To(At(-cx, cy)); T.To(At(1, up)); G.To(At(1, up / 2));
        }

        void Ask()
        {
            string m(double tenths) => Num(tenths / 10); int ab = 2 * nb, bt = 2 * bg, at = 2 * ng;
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: a perpendicular from the centre bisects the chord", Marks = 5, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `KM = ML`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Join OK and OL. | {R.Construction}", "In `tri OKM` and `tri OLM`: `OK = OL` | [0]", "OM = OM | [1]", "`O hat(M) K =` [2] `= 90°` | `OM perp KL`", "`:. tri OKM == tri OLM` | [3]", "`:. KM = ML` | [4]" },
                    All = new[]
                    {
                        new Gap(R.Radii, R.Given, R.EqualChords) { Help = "Both lines go from the centre to the circle." }, new Gap(R.Common, R.Radii, R.Construction) { Help = "OM is a side of both triangles." }, new Gap("`O hat(M) L`", "`O hat(L) M`", "`M hat(O) L`") { Help = "OM is perpendicular to KL, on both sides of M." },
                        new Gap(R.RHS, R.SAS, R.SSS) { Help = "OK and OL lie opposite the right angles. What do you call such a side?" }, new Gap(R.Congruent, R.Similar, R.ToMidpt) { Help = "Use the row above. You can't use the theorem as a reason in its own proof." }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.PerpToChord}\".",
                Show = Look(1, "The dashed lines OK and OL are drawn. They make two triangles, with OM as a side of both."), Prove = Look(1, "Drag M. The two triangles stay congruent, so KM and ML stay equal.")
            });

            Questions.Add(equal = new Question
            {
                Number = "1.2", Concept = "Proof: two sides are equal", Marks = 2, Level = 2, Ask = "Look at figure 2. Prove that `AD = AE`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`A hat(D) E = A hat(B) C = x` | [0]", $"`A hat(E) D = A hat(B) C = x` | {R.ExtCyclic}", "`:. A hat(D) E = A hat(E) D` |", "`:. AD = AE` | [1]" },
                    All = new[]
                    {
                        new Gap(R.ParmAngles, R.OppCyclic, R.CoInt("AB ∥ DC")) { Help = "D and B are opposite corners of ABCD. What kind of quadrilateral is ABCD?" },
                        new Gap(R.OppEqualAngles, R.OppEqualSides, R.EqualChords) { Help = "What did you know first: the equal angles or the equal sides? The reason ends with what you knew first." }
                    }
                },
                Why = $"\"{R.OppEqualSides}\" goes the other way: there you know the sides, and you find the angles.",
                Show = Look(2, "AD and AE are sides of the yellow triangle. Compare its angles at D and at E with the angle `x` at B."), Prove = Look(2, "Drag C. The size of `x` changes, but AD and AE stay equal.")
            });

            Questions.Add(apex = new Question
            {
                Number = "1.3", Concept = "The third angle of an isosceles triangle in terms of x", Marks = 2, Level = 2, Ask = "Determine the size of `D hat(A) E` in terms of `x`.", Reply = Reply.Expression("180° - 2x"),
                Slips = { new Slip { Code = "one-angle", Typed = () => "180° - x", Help = "Triangle ADE has two angles of size `x`: at D and at E." }, new Slip { Code = "base-angle", Typed = () => "x", Help = "The angles at D and at E are equal to `x`. The question asks for the third angle." }, new Slip { Code = "sum-of-base-angles", Typed = () => "2x", Help = "That is the sum of the angles at D and E. Now use the sum of all three angles." }, new Slip { Code = "right-angle", Typed = () => "90° - 2x", Help = "The angles of a triangle add up to 180°." } },
                Working = () => new[] { "`A hat(D) E = A hat(E) D = x` (proved in 1.2)", $"`D hat(A) E = 180° - 2x` ({R.AngleSum})" },
                Show = Look(3, "Look at the yellow triangle ADE. You know two of its angles from question 1.2."), Prove = Look(3, "Drag C. When `x` becomes 1° larger, `D hat(A) E` becomes 2° smaller.")
            });

            Questions.Add(middle = new Question
            {
                Number = "1.4", Concept = "An angle between parallel lines in terms of x", Marks = 3, Level = 3, Ask = "It is also given that `B hat(A) C = 90° - x`. Determine the size of `E hat(A) C` in terms of `x`.", Reply = Reply.Expression("2x - 90°"),
                Follow = () => apex.Missed ? Reply.Expression($"90° - ({apex.Typed.Substring(apex.Typed.LastIndexOf('=') + 1)})") : null,
                Slips = { new Slip { Code = "stopped-early", Typed = () => "x", Help = "That is the whole angle EAB. AC divides it into two parts." }, new Slip { Code = "used-apex", Typed = () => "90° + x", Help = "The angle at A between AD and AB has three parts. Subtract two of them: `D hat(A) E` and `B hat(A) C`." }, new Slip { Code = "sign", Typed = () => "90° - 2x", Help = "Check the signs: `x - (90° - x)`." }, new Slip { Code = "bracket", Typed = () => "-90°", Help = "Use brackets when you subtract `90° - x`." } },
                Working = () => new[] { $"`E hat(A) B = A hat(E) D = x` ({R.Alt("AB ∥ DC")})", "`E hat(A) C = E hat(A) B - B hat(A) C = x - (90° - x)`", "`E hat(A) C = 2x - 90°`", $"Or: `D hat(A) B = 180° - x` ({R.CoInt("AB ∥ DC")}), and `(180° - x) - (180° - 2x) - (90° - x) = 2x - 90°`" },
                Show = Look(4, "DC is parallel to AB, and AE crosses both lines. Which angle at A is equal to the angle at E?"), Prove = Look(4, "Drag C. The angles `E hat(A) C` and `B hat(A) C` always add up to `x`.")
            });

            Questions.Add(four = new Question
            {
                Number = "1.5", Concept = "Proof: a diameter, a tangent and a midpoint", Marks = 3, Level = 3, Ask = "It is also given that `A hat(T) B = x` and `A hat(N) G = 90° + x`. Prove that AB is a diameter, that BT is a tangent, and that G is the midpoint of BT. Choose the reasons.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`A hat(C) B = 180° - x - (90° - x) = 90°` | {R.AngleSum}", "`:.` AB is a diameter, and NB is a radius. | [0]", $"`A hat(B) T = 180° - x - (90° - x) = 90°` | {R.AngleSum}", "`:.` BT is a tangent to the circle at B. | [1]", "`T hat(A) N + A hat(N) G = 90° - x + 90° + x = 180°` |", "`:. NG || AT` | [2]", $"`AN = NB` | {R.Given}", "`:. BG = GT` | [3]" },
                    All = new[]
                    {
                        new Gap(R.ConverseSemiCircle, R.SemiCircle, R.AtCentre) { Help = "You know the angle of 90°, and you PROVE that the chord AB is a diameter." }, new Gap(R.ConverseTanRadius, R.TanRadius, R.ConverseTanChord) { Help = "You know that BT is perpendicular to the radius NB, and you PROVE that BT is a tangent." },
                        new Gap(R.CoIntSupp, R.AltEqual, R.CorrespEqual) { Help = "The two angles lie between NG and AT, on the same side of AN. They add up to 180°." }, new Gap(R.ThroughMidpt, R.Midpt, R.PerpToChord) { Help = "In triangle ABT you know only one midpoint, N, and a line that is parallel to AT." }
                    }
                },
                Why = $"\"{R.Midpt}\" is for a line between two midpoints that you know. Here you knew one midpoint and a parallel line.",
                Show = Look(5, "Find the third angle of triangle ABC, and then of triangle ABT. Then compare the angles at A and at N."), Prove = Look(5, "Drag C. The right angles at C and B stay, and G stays the midpoint of BT.")
            });

            Questions.Add(wall = new Question
            {
                Number = "1.6", Concept = "A length from all the proofs", Marks = 5, Level = 4, Unit = "m", Ask = $"The path NG is {m(ng)} m long, and `BG = {m(bg)}` m. Calculate the length of the wall AE. Round to two decimals if you need to.", Reply = Reply.Exact(new Fraction(2 * nb * bg, 10 * ng), rounded: 2),
                Slips =
                {
                    new Slip { Code = "half-lengths", Typed = () => new Fraction(nb * bg, 10 * ng).ToString(), Help = "You used triangle NBG. In triangle ABT every side is twice as long." }, new Slip { Code = "other-side", Typed = () => new Fraction(2 * nb * nb, 10 * ng).ToString(), Help = "That is the length of AC. AE is equal to AD, and so to BC." }, new Slip { Code = "diameter", Typed = () => m(ab), Help = "That is the length of the diameter AB. AE is another chord." },
                    new Slip { Code = "used-bt", Typed = () => m(bt), Help = "That is the length of BT. AE is equal to BC, which is perpendicular to AT." }, new Slip { Code = "radius", Typed = () => m(nb), Help = "That is the radius NB. Now find the sides of triangle ABT." }
                },
                Working = () => new[] { $"`AT = 2NG = {m(at)}` m ({R.Midpt}) and `BT = 2BG = {m(bt)}` m", $"`AB = sqrt({m(at)}^2 - {m(bt)}^2) = {m(ab)}` m ({R.Pythagoras})", $"`tri ABC ||| tri ATB` ({R.Equiangular}), so `BC/TB = AB/AT` ({R.Similar})", $"`BC = ({m(ab)} * {m(bt)})/{m(at)} = {Num(Long, 2)}` m", $"`AE = AD = BC = {Num(Long, 2)}` m (1.2; {R.ParmSides})" },
                Show = Look(6, "Begin with triangle ABT: it has a right angle at B. Which side of the parallelogram is as long as AE?"), Prove = Look(6, $"AE, AD and BC are all {Num(Long, 2)} m long. BC is the height of triangle ABT on the side AT.")
            });
        }
    }
}
