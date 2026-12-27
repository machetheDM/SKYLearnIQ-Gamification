using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A round wall hanging with strings of beads: a triangle in a circle, the bisector AD of its angle at A, and a wooden bar that is the tangent at D.
    /// It leads to AB·AC = AD·AE, DB² = DE·DA and AB·AC = AE² + BE·EC, each with another pair of similar triangles. The learner moves A along the circle.
    /// </summary>
    public class BeadHanging : MathsProblem
    {
        struct Hanging { public int B, C, D, E, G; public double A; }        // AC = B, AB = C, AD = D, AE = E and DB = DC = G in cm; BC = A
        static readonly List<Hanging> all = Find();
        const double Big = 3.5, Up = 0.75; const string Dim = "94A3B8";      // the radius and the middle of the cloth on the board
        Hanging h; double x, a0, unit;                                       // half of the angle at A and the place of A, in degrees; 1 cm on the board
        int about; LabSlider move; EuclidBoard board; EuclidCircle rim; Question angles, bar, product, whole, side, last;
        EuclidPin A, B, C, D, E, P, Q; EuclidBand ab, ac, ad, bc, bd, dc, pq; EuclidPiece one, two; EuclidAngle a1, a2, atB, atC, d1, d2; EuclidLength abL, acL, aeL, edL, dbL, beL, ecL; EuclidMark p1, p2;

        public override string Id => "exam-euclid-last-rider";
        public override string Title => "A round bead hanging";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Find equal angles, use them to prove that triangles are similar, and turn similar triangles into products of sides.";
        public override string[] Problem => new[]
        {
            "Lindiwe sells round wall hangings in Siyabuswa. She sews strings of glass beads onto a round cloth.",
            "A, B, D and C lie on the edge of the cloth. The string AD bisects `B hat(A) C` and crosses the string BC at E. BD and DC are strings too.",
            "A straight wooden bar PQ is a tangent to the circle at D. Short strings with beads hang from the bar.",
            "`B hat(A) D = D hat(A) C = x`."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 11", "NSC May/June 2026 P2, question 11", "NSC November 2022 P2, question 10" };
        public override string Model => "Each string is a straight line without a width. Real beads are about 3 mm thick, so real lengths are never exactly whole centimetres.";
        public override string[] DataSheet => new[] { "To bisect an angle is to divide it into two equal angles.", "A tangent touches a circle at one point.", "Give a reason for every statement about the diagram." };

        /// <summary>All the hangings with whole lengths. AD : DB = p : q, so ED : DB = q : p, and Ptolemy's theorem gives BC = (AB + AC)q/p. The cosine of x is BC/(2DB).</summary>
        static List<Hanging> Find()
        {
            var found = new List<Hanging>();
            for (int q = 2; q < 8; q++) for (int p = q + 1; p < 2 * q; p++) if (Gcd(p, q) == 1) for (int t = 1; p * p * t <= 80; t++)
            {
                int d = p * p * t, f = q * q * t, g = p * q * t, times = d * (d - f);
                for (int c = 8; c <= 80; c++) if (times % c == 0)
                {
                    int b = times / c; double a = (b + c) * (double)q / p, half = Math.Acos(a / (2 * g)) * 180 / Math.PI, r = g / (2 * Math.Sin(half * Math.PI / 180)); int gap = Math.Abs(b - c);
                    if (a >= 2 * g || b < 8 || b > 80 || gap < 2 || half < 24 || half > 43 || d - f == b || d - f == c || r < 12 || r > 40 || f / r * Big < 0.95 || Math.Min(b, c) / r * Big < 1.9) continue;
                    found.Add(new Hanging { A = a, B = b, C = c, D = d, E = d - f, G = g });
                }
            }
            return found;
        }

        protected override void Build()
        {
            h = all[Random.Next(all.Count)]; x = Math.Acos(h.A / (2 * h.G)) * 180 / Math.PI; double r = h.G / (2 * Math.Sin(x * Math.PI / 180)); unit = Big / r;
            a0 = 270 - 2 * x - 2 * Math.Asin(h.C / (2 * r)) * 180 / Math.PI; if (Math.Abs(Side(a0, 2 * x - 90) - h.B) > 1e-6) a0 = 270 - 2 * x - 2 * (180 - Math.Asin(h.C / (2 * r)) * 180 / Math.PI);
            Scene.Room = "EuclidExamBeadWall"; board = new EuclidBoard(Scene, -6.1, 6.1, -4.3, 4.8) { Top = 74, Bottom = 56, Side = 6 }; rim = board.Circle(EuclidBoard.Ink, 0, Up, Big);
            int least = -(int)Math.Min(25, Math.Floor(a0 - (2 * x - 90) - 44)), most = (int)Math.Min(25, Math.Floor(270 - 2 * x - a0 - 44));
            move = Slider("a", "Move A along the circle", Math.Min(0, least), Math.Max(0, most), 1, 0, "°", () => { if (about == 0) Message = Free; }); move.Format = v => v == 0 ? "at its place" : v > 0 ? $"{Num(v)}° to the left" : $"{Num(-v)}° to the right";

            EuclidPin Rim(string name, double at) => board.OnRim(rim, name, at); A = Rim("A", a0); B = Rim("B", 270 - 2 * x); C = Rim("C", 2 * x - 90); D = Rim("D", 270); E = board.Pin("E", 0, 0); P = board.Pin("P", -5.1, Up - Big); Q = board.Pin("Q", 5.1, Up - Big);
            A.Grip = board.Plane.Grip(move.Id, move.Label, 0, 0, (px, py) => { double at = Math.Atan2(py - Up, px) * 180 / Math.PI; if (at < -90) at += 360; move.Set(at - a0); }, 0, EuclidBoard.Red); A.Grip.Enabled = () => move.Enabled() && move.Visible();
            EuclidPiece Cut(string colour, double lift) { var c = board.Piece(colour, A, B, D); c.Thick = 0.004; c.Alpha = 0.55; c.Lift = lift; return c; }
            one = Cut("FDE047", 0.02); two = Cut("93C5FD", 0.03);
            EuclidBand Line(params EuclidPin[] pins) => board.Band(EuclidBoard.Blue, pins); ab = Line(A, B); ac = Line(A, C); ad = Line(A, D); bc = Line(B, C); bd = Line(B, D); dc = Line(D, C); pq = board.Band(EuclidBoard.Ink, P, Q);
            EuclidAngle Corner(EuclidPin a, EuclidPin v, EuclidPin c) => board.Angle(a, v, c, EuclidBoard.Red, () => "`x`"); a1 = Corner(B, A, D); a2 = Corner(D, A, C); atB = Corner(C, B, D); atC = Corner(B, C, D); d1 = Corner(B, D, P); d2 = Corner(C, D, Q); foreach (var g in new[] { a1, a2 }) g.Reach = 34;
            string Cm(EuclidPin u, EuclidPin v) => $"{Num(Real(u, v), 1)} cm"; EuclidLength Long(EuclidPin u, EuclidPin v, Func<string> text) => board.Length(u, v, text);
            abL = Long(A, B, () => Cm(A, B)); acL = Long(A, C, () => Cm(A, C)); aeL = Long(A, E, () => about == 6 ? "`p`" : Cm(A, E)); edL = Long(E, D, () => Cm(E, D)); dbL = Long(D, B, () => side.Closed ? Cm(D, B) : "?"); beL = Long(B, E, () => "`m`"); ecL = Long(E, C, () => "`n`");
            p1 = board.Parallel(B, C); p2 = board.Parallel(P, Q); p1.At = 0.3; p2.At = 0.75;

            Ask(); ReadAfter(product, "`AB * AC`", () => Num(Real(A, B) * Real(A, C), 0)); ReadAfter(product, "`AD * AE`", () => Num(Real(A, D) * Real(A, E), 0)); ReadAfter(side, "`DB^2`", () => Num(Math.Pow(Real(D, B), 2), 0)); ReadAfter(side, "`DE * DA`", () => Num(Real(D, E) * Real(D, A), 0));
            Formula = () => last.Closed ? "`AB * AC = AE^2 + BE * EC`" : product.Closed ? "`AB * AC = AD * AE`" : "`B hat(A) D = D hat(A) C = x`"; Message = Free;
        }

        /// <summary>The length between two points, in centimetres.</summary>
        double Real(EuclidPin u, EuclidPin v) => EuclidBoard.Length(u.At, v.At) / unit;
        /// <summary>The chord between two places on the edge of the cloth, in centimetres.</summary>
        double Side(double from, double to) => 2 * Big / unit * Math.Abs(Math.Sin((from - to) * Math.PI / 360));
        string Free => "Drag A along the circle. The string AD always ends at the same point D. Why?";
        Action Look(int question, string say) => () => { about = question; move.Value = 0; Message = say; };

        protected override void Pose(double dt)
        {
            A.Turn = a0 + move.Value; foreach (var u in new[] { A, B, C, D }) u.To(rim.Rim(u.Turn)); E.To(EuclidBoard.Meet(A.At, D.At, B.At, C.At));
            // the triangles of a question. The second one is a part of the answer
            EuclidPin[][] pair = about switch { 3 => new[] { new[] { A, B, D }, new[] { A, E, C } }, 5 => new[] { new[] { D, A, B }, new[] { D, B, E } }, 6 => new[] { new[] { A, B, E }, new[] { C, D, E } }, _ => null };
            bool closed = about == 3 ? product.Closed : about == 5 ? side.Closed : about == 6 && last.Closed; one.Visible = pair != null && (closed || about == 3); two.Visible = pair != null && closed; if (pair != null) { one.Pins = pair[0]; two.Pins = pair[1]; }
            var needed = about switch { 1 => new[] { ab, ac, ad, bc, bd, dc, pq }, 2 => new[] { bc, bd, dc, pq }, 3 => new[] { ab, ac, ad, bc, bd }, 4 => new[] { ab, ac, ad, bc }, 5 => new[] { ad, bc, bd, ab }, 6 => new[] { ab, ac, ad, bc, dc }, _ => null };
            foreach (var w in new[] { ab, ac, ad, bc, bd, dc, pq }) { bool on = needed == null || needed.Contains(w); w.Line.Pixels = on ? 4.5 : 2.5; w.Colour = !on ? Dim : w == pq ? EuclidBoard.Ink : EuclidBoard.Blue; }
            bool known = angles.Closed; atB.Visible = known && about != 4 && about != 6; atC.Visible = known && (about < 3 || about == 6); d1.Visible = d2.Visible = known && about < 3; a1.Visible = a2.Visible = about != 4;
            abL.Visible = acL.Visible = about == 0 || about == 4; aeL.Visible = about == 0 || about >= 4; edL.Visible = whole.Closed && about == 5; dbL.Visible = about == 5; beL.Visible = ecL.Visible = about == 6; p1.Visible = p2.Visible = bar.Closed && about < 3;
            acL.Other = false; dbL.Other = false; abL.Other = true; aeL.Other = A.X > D.X; edL.Other = aeL.Other; beL.Other = ecL.Other = false;
            P.Side = Q.Side = 90; D.Side = 270; B.Side = 180; C.Side = 0; E.Side = A.X < 0 ? 40 : 140; board.Update();
        }

        void Ask()
        {
            int ab = h.C, ac = h.B, ad = h.D, ae = h.E, de = h.D - h.E, g = h.G;
            Questions.Add(angles = new Question
            {
                Number = "1.1", Concept = "Three other angles equal to x", Marks = 5, Level = 1, Ask = "The two angles at A are equal to `x`. Three more angles are equal to `x`: one at B, one at C and one at D. Name them and give the reasons.",
                Gaps = new Gaps
                {
                    Rows = new[] { "At B: [0] `= D hat(A) C = x` | [1]", "At C: [2] `= B hat(A) D = x` | same reason", "At D: [3] `= B hat(A) D = x` | [4]" },
                    All = new[]
                    {
                        new Gap("`C hat(B) D`", "`A hat(B) C`", "`A hat(B) D`") { Help = "`D hat(A) C` stands on the chord DC. Which angle at B stands on this chord too?" }, new Gap(R.SameSeg, R.OppCyclic, R.AltEqual) { Help = "The two angles stand on one chord, and their corners lie on the same side of it." },
                        new Gap("`B hat(C) D`", "`A hat(C) B`", "`A hat(C) D`") { Help = "`B hat(A) D` stands on the chord BD. Which angle at C stands on this chord too?" }, new Gap("`B hat(D) P`", "`A hat(D) B`", "`A hat(D) P`") { Help = "PQ is a tangent, and BD is a chord. Which angle lies between them?" },
                        new Gap(R.TanChord, R.TanRadius, R.SameSeg) { Help = "One arm of this angle is a tangent, and the other one is a chord." }
                    }
                },
                Why = $"There is one more: `C hat(D) Q = D hat(A) C = x` ({R.TanChord}).",
                Show = Look(1, "The two red angles at A are equal to `x`. Look at the chords BD and DC, and at the tangent PQ."), Prove = Look(1, "All the red angles are equal to `x`. Drag A: they don't change, because the chords BD and DC don't change.")
            });

            Questions.Add(bar = new Question
            {
                Number = "1.2", Concept = "A tangent parallel to a side", Marks = 1, Level = 1, Ask = "Compare your angle at B with your angle at D. Give the reason why PQ is parallel to BC.",
                Options = new[] { R.AltEqual, R.CorrespEqual, R.CoIntSupp, R.TanRadius }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "corresponding", Help = "The two angles lie on opposite sides of BD, so they are not corresponding angles." }, new Slip { Option = 2, Code = "co-interior", Help = "Co-interior angles add up to 180°. These two angles are equal." }, new Slip { Option = 3, Code = "tangent", Help = "Nothing is said about a radius. Look at the line BD, which crosses PQ and BC." } },
                Why = "`B hat(D) P = C hat(B) D = x`. They are alternate angles, with BD as the line that crosses PQ and BC.",
                Show = Look(2, "The string BD crosses both PQ and BC. Where do your two angles lie?"), Prove = Look(2, "The bar PQ is parallel to the string BC, so BC hangs level when the bar hangs level.")
            });

            Questions.Add(product = new Question
            {
                Number = "1.3", Concept = "Proof: similar triangles and a product", Marks = 4, Level = 3, Ask = "Prove that `AB * AC = AD * AE`. Begin with triangle ABD. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`B hat(A) D = D hat(A) C = x` | {R.Given}", "`A hat(D) B =` [0] | [1]", $"`:. tri ABD |||` [2] | {R.Equiangular}", $"`:. AB/AE =` [3] | {R.Similar}", "`:. AB * AC = AD * AE` |" },
                    All = new[]
                    {
                        new Gap("`A hat(C) B`", "`A hat(B) C`", "`B hat(C) D`") { Help = "`A hat(D) B` stands on the chord AB. Which other angle stands on this chord?" }, new Gap(R.SameSeg, R.TanChord, R.ExtCyclic) { Help = "D and C lie on the circle, on the same side of AB." },
                        new Gap("`tri AEC`", "`tri ACE`", "`tri CEA`") { Help = "Write equal angles in the same place. The corner A comes first, and C has the same angle as D, so C comes last." }, new Gap("`AD/AC`", "`AC/AD`", "`BD/AC`") { Help = "AB and AD are sides of triangle ABD, so both stand on top. AE and AC are the sides that belong to them." }
                    }
                },
                Why = "Look at the product that you must prove. It tells you which four sides you need, and so which two triangles.",
                Show = Look(3, "The yellow triangle is ABD. The other triangle must have the sides AC and AE."), Prove = Look(3, "The blue triangle AEC has the same angles as the yellow one. Drag A: the two products change, but they stay equal.")
            });

            Questions.Add(whole = new Question
            {
                Number = "1.4", Concept = "A length from the product", Marks = 2, Level = 2, Unit = "cm", Ask = $"It is given that `AB = {ab}` cm, `AC = {ac}` cm and `AE = {ae}` cm. Calculate the length of AD.", Reply = Reply.Exact($"{ad}"),
                Slips = { new Slip { Code = "stopped-at-ed", Typed = () => $"{de}", Help = "That is the length of ED. The question asks for the whole string AD." }, new Slip { Code = "wrong-partners", Typed = () => new Fraction(ab * ae, ac).ToString(), Help = "AB and AC stand in the same product. So you multiply them, and divide by AE." }, new Slip { Code = "wrong-partners", Typed = () => new Fraction(ac * ae, ab).ToString(), Help = "AB and AC stand in the same product. So you multiply them, and divide by AE." } },
                Working = () => new[] { $"`AD * {ae} = {ab} * {ac}` (proved in 1.3)", $"`AD = {ab * ac}/{ae} = {ad}` cm" },
                Show = Look(4, "Put the three given lengths into the product of question 1.3."), Prove = Look(4, $"`AB * AC = {ab} * {ac} = {ab * ac}` and `AD * AE = {ad} * {ae} = {ad * ae}`.")
            });

            Questions.Add(side = new Question
            {
                Number = "1.5", Concept = "A length from a second pair of triangles", Marks = 4, Level = 3, Unit = "cm", Ask = "Use another pair of similar triangles, with the corner D in both, to calculate the length of the string DB.", Reply = Reply.Exact($"{g}"),
                Follow = () => whole.Missed && whole.TypedValue > ae ? Reply.Exact(Num(Math.Sqrt(whole.TypedValue * (whole.TypedValue - ae)), 4), rounded: 2) : null,
                Slips = { new Slip { Code = "two-parts", Typed = () => $"sqrt({de * ae})", Help = "DE belongs to DB in the small triangle. DB belongs to the whole string DA, and not to the part AE." }, new Slip { Code = "no-root", Typed = () => $"{de * ad}", Help = "That is `DB^2`. You still need the square root." }, new Slip { Code = "used-ae", Typed = () => $"sqrt({ad * ae})", Help = "AE is not a side of a triangle with the corner D. Use DE." } },
                Working = () => new[] { $"`hat(D)` is common, and `D hat(B) E = D hat(A) B = x`, so `tri DBE ||| tri DAB` ({R.Equiangular})", $"`DB/DA = DE/DB` ({R.Similar})", $"`DB^2 = DE * DA = ({ad} - {ae}) * {ad} = {de * ad}`", $"`DB = {g}` cm" },
                Show = Look(5, "Find `x` at B and `x` at A. Two triangles have one of these angles and also the angle at D between DA and DB."), Prove = Look(5, $"The blue triangle DBE is a small copy of triangle DAB. Drag A: `DE * DA` stays {g * g}, because DB doesn't change.")
            });

            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "A product as a sum, from a third pair of triangles", Marks = 4, Level = 4, Ask = "On another hanging of the same kind, `AE = p`, `BE = m` and `EC = n`. Use question 1.3 and one more pair of similar triangles to write `AB * AC` in terms of `p`, `m` and `n`.", Reply = Reply.Expression("p^2 + mn"),
                Slips =
                {
                    new Slip { Code = "stopped-early", Typed = () => "mn", Help = "`mn` is `AE * ED`. But question 1.3 has `AE * AD`, and AD is longer than ED." }, new Slip { Code = "sum-of-parts", Typed = () => "p(m + n)", Help = "`m + n` is BC. Question 1.3 has AD: write it as AE + ED." },
                    new Slip { Code = "added", Typed = () => "p^2 + m + n", Help = "Similar triangles with a corner at E give a product of BE and EC, not a sum." }, new Slip { Code = "forgot-to-multiply", Typed = () => "p + mn", Help = "`AD * AE = (AE + ED) * AE`. Multiply AE by AE too." }, new Slip { Code = "ed-only", Typed = () => "(mn)/p", Help = "That is ED. Now find AD, and then `AD * AE`." }, new Slip { Code = "ad-only", Typed = () => "p + (mn)/p", Help = "That is AD. Now multiply it by AE." }
                },
                Working = () => new[] { $"`A hat(E) B = C hat(E) D` ({R.VertOpp}) and `B hat(A) E = D hat(C) E = x`, so `tri ABE ||| tri CDE` ({R.Equiangular})", $"`AE/CE = BE/DE`, so `AE * DE = BE * EC = mn` ({R.Similar})", "`AB * AC = AD * AE = (AE + ED) * AE = AE^2 + AE * ED` (1.3)", "`AB * AC = p^2 + mn`" },
                Why = "So `AB * AC = AE^2 + BE * EC` for every triangle ABC with the bisector AE.",
                Show = Look(6, "Write AD as AE + ED. Then you need `AE * ED`. Which two triangles have a corner at E, and AE and ED as sides?"), Prove = Look(6, "The yellow triangle ABE and the blue triangle CDE have equal angles, so `AE * ED = BE * EC`.")
            });
        }
    }
}
