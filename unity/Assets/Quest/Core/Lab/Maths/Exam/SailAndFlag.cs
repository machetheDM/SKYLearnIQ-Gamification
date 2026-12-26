using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A sailing boat in three figures. Figure 1 is a sail with a seam DE parallel to BC, for the proof that DE divides the sides in proportion.
    /// Figure 2 is another sail, drawn to scale, with lengths in terms of x. Figure 3 is a flag: a circle, a diameter, and a chord that is produced.
    /// </summary>
    public class SailAndFlag : MathsProblem
    {
        const string Dim = "94A3B8", Cloth = "FFFDF5"; const double Low = -3.1, High = 4.1;     // the lowest and the highest point of a sail
        int side, p, q, k, i, x, a1, b1, a2, b2, m, n, j;      // PS : SQ = p : q, PR = (p + q)k, QR = (p + q)i/2, PT = a1 x + b1, PR = a2 x + b2; OV : VW = m : n, and GH = 2mj cm
        double top1, top2, unit, half, most;                   // where the tops of the sails are; 1 part of GW on the flag; half of GH; the largest OM
        int about; int Figure => figure.Index; int All => p + q;
        LabChoice figure; LabSlider moveD, moveO; EuclidBoard board; EuclidCircle rim; Shape flag; Prop boat, pole; Question proof, equation, seam, midpt, whole;
        EuclidPin A, B, C, D, E, X, Y, P, Q, S, T, Last, O, F, G, H, M, V, W; EuclidBand[] abc, pqr; EuclidBand de, be, cd, h1, h2, st, fg, fh, gw, om, ow; EuclidPiece top, left, right, sail2, sail3, half1, half2, tail;
        EuclidMark p1, p2, p3, p4, p5, p6, e1, e2, e3, e4; EuclidLength hh, kk, pt, stL, qrL, ghL; EuclidAngle r1, r2, atM;

        public override string Id => "exam-euclid-proportion-proof";
        public override string Title => "A sail and a flag";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove the theorem about a line parallel to one side of a triangle. Then use it, and the midpoint theorem, to find lengths.";
        public override string[] Problem => new[]
        {
            "Ayanda makes sails and flags for boats in Saldanha Bay. A seam is a line where two pieces of cloth are sewn together.",
            "Figure 1: ABC is a sail. The seam DE is parallel to BC, with D on AB and E on AC.",
            $"Figure 2: PQR is another sail. S is on PQ and T is on PR, so that `ST || QR`. PS : SQ = {p} : {q}, `PT = ({Sum((a1, "x"), (b1, ""))})` m, `PR = ({Sum((a2, "x"), (b2, ""))})` m and `QR = {Num(All * i / 2.0)}` m.",
            $"Figure 3: On a flag, O is the centre of a circle with diameter FG. GH is a chord, and `OM perp GH` with M on GH. GH is produced to W. OW cuts FH at V. OV : VW = {m} : {n} and `GH = {2 * m * j}` cm."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 9", "NSC November 2024 P2, question 10", "NSC November 2020 P2, question 8" };
        public override string Model => "The sails are flat triangles, and a seam has no width. The wind bends a real sail, and a real seam is about 2 cm wide.";
        public override string[] DataSheet => new[] { "Area of a triangle: `1/2 * \"base\" * \"height\"`", "\"Produced\" means that a line is made longer.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            side = Random.Next(2) * 2 - 1; Choose();
            Scene.Room = "EuclidExamBay"; boat = Scene.Add("EuclidExamBoat"); pole = Scene.Add("EuclidExamFlagpole"); flag = Scene.Shape("DCE9FB", 1, true); board = new EuclidBoard(Scene, -6.7, 6.7, -4.7, 4.7) { Top = 82, Bottom = 58, Side = 6 }; rim = board.Circle(EuclidBoard.Ink, 0, 0, 3);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2", "Figure 3" }, () => { about = 0; Message = Free; });
            moveD = Slider("d", "Move the seam DE", 30, 70, 1, Random.Next(2) == 0 ? 54 : 60, "", () => Message = Free); moveD.Format = v => v < 45 ? "near the top" : v > 55 ? "near the bottom" : "near the middle"; moveD.Visible = () => Figure == 0;
            moveO = Slider("o", "Make the circle larger", 1.3, most, 0.05, Math.Round(most * 20 - 6) / 20, "", () => { if (about == 0) Message = Free; }); moveO.Format = v => v < 1.6 ? "small" : v > most - 0.3 ? "large" : "medium"; moveO.Visible = () => Figure == 2;

            EuclidPin Pin(string name, string colour = EuclidBoard.Ink) => board.Pin(name, 0, 0, colour); A = Pin("A"); B = Pin("B"); C = Pin("C"); D = board.OnLine(A, B, "D", 50); D.Share = true; E = board.OnLine(A, C, "E", 50); E.Share = true; X = Pin(""); Y = Pin(""); board.Slide(D, moveD);
            P = Pin("P"); Q = Pin("Q"); Last = Pin("R"); S = Pin("S"); T = Pin("T"); O = Pin("O"); F = Pin("F"); G = Pin("G"); H = Pin("H"); M = Pin("M"); V = Pin("V"); W = Pin("W");
            O.Slider = moveO; O.Grip = board.Plane.Grip(moveO.Id, moveO.Label, 0, 0, (px, py) => moveO.Set(py - M.Y), 0, EuclidBoard.Red); O.Grip.Enabled = () => moveO.Enabled() && moveO.Visible();
            EuclidPiece Cut(string colour, double alpha, params EuclidPin[] pins) { var c = board.Piece(colour, pins); c.Alpha = alpha; c.Thick = 0.004; return c; }
            top = Cut("FDE68A", 1, A, D, E); left = Cut("FCA5A5", 0.8, D, B, E); right = Cut("93C5FD", 0.6, D, E, C); sail2 = Cut("FDE68A", 1, P, S, T); sail3 = Cut(Cloth, 1, S, Q, Last, T); half1 = Cut("FDE68A", 1, G, M, O); half2 = Cut("FBCFE8", 1, O, M, H, F); tail = Cut("BBF7D0", 1, H, W, V);
            EuclidBand Line(params EuclidPin[] pins) => board.Band(EuclidBoard.Ink, pins); abc = Sides(A, B, C); de = Line(D, E); be = board.Band(EuclidBoard.Purple, B, E); cd = board.Band(EuclidBoard.Purple, C, D); h1 = board.Dashed(EuclidBoard.Green, E, X); h2 = board.Dashed(EuclidBoard.Amber, D, Y);
            pqr = Sides(P, Q, Last); st = Line(S, T); fg = Line(F, G); fh = Line(F, H); gw = Line(G, W); om = Line(O, M); ow = Line(O, W); r1 = board.Angle(E, X, A, EuclidBoard.Green, () => ""); r2 = board.Angle(D, Y, A, EuclidBoard.Amber, () => ""); atM = board.Angle(O, M, G, EuclidBoard.Red, () => "");
            hh = board.Length(E, X, () => "`h`", EuclidBoard.Green); kk = board.Length(D, Y, () => "`k`", EuclidBoard.Amber); pt = board.Length(P, T, () => equation.Closed ? $"{p * k} m" : $"`{Sum((a1, "x"), (b1, ""))}`", EuclidBoard.Blue); stL = board.Length(S, T, () => seam.Closed ? $"{Num(p * i / 2.0)} m" : "?", EuclidBoard.Red); qrL = board.Length(Q, Last, () => $"{Num(All * i / 2.0)} m"); ghL = board.Length(G, M, () => $"{m * j} cm", EuclidBoard.Red);
            p1 = board.Parallel(D, E); p2 = board.Parallel(B, C); p3 = board.Parallel(S, T); p4 = board.Parallel(Q, Last); p3.At = 0.3; p4.At = 0.3; p5 = board.Parallel(M, O); p6 = board.Parallel(H, F); p6.At = 0.75; e1 = board.Equal(G, M); e2 = board.Equal(M, H); e3 = board.Equal(G, O, 2); e4 = board.Equal(O, F, 2);

            Ask(); string Ratio(EuclidPin u, EuclidPin v, EuclidPin w) => Num(EuclidBoard.Length(u.At, v.At) / EuclidBoard.Length(v.At, w.At), 2);
            ReadAfter(proof, "`AD/DB`", () => Figure == 0 ? Ratio(A, D, B) : "–"); ReadAfter(proof, "`AE/EC`", () => Figure == 0 ? Ratio(A, E, C) : "–"); ReadAfter(whole, "GW", () => Figure == 2 ? $"{(2 * m + n) * j} cm" : "–");
            Formula = () => Figure == 0 ? "`DE || BC`. Prove: `AD/DB = AE/EC`" : Figure == 1 ? $"PS : SQ = {p} : {q}, `PR = {Sum((a2, "x"), (b2, ""))}`" : $"OV : VW = {m} : {n}, `GH = {2 * m * j}` cm"; Message = Free;
        }

        /// <summary>The three sides of a triangle. One band around the corners would become thin at a sharp corner.</summary>
        EuclidBand[] Sides(EuclidPin u, EuclidPin v, EuclidPin w) => new[] { board.Band(EuclidBoard.Ink, u, v), board.Band(EuclidBoard.Ink, v, w), board.Band(EuclidBoard.Ink, w, u) };

        void Choose()
        {
            top1 = (Random.Next(2) * 2 - 1) * Random.Next(6, 15) / 10.0;
            var pairs = new[] { (2, 3), (3, 2), (3, 4), (4, 3), (2, 5), (5, 2), (3, 5), (5, 3), (4, 5), (5, 4) };
            // a sail that is a little wider than high, in which PT and PR are whole metres
            while (true)
            {
                (p, q) = pairs[Random.Next(pairs.Length)]; k = Random.Next(1, 4); i = Random.Next(2, 7); if (2 * k == i || All * k > 16 || All * i < 10 || All * i > 28) continue;
                double b = All * i / 2.0, c = All * k, a = All * Random.Next(4, 14) / 4.0; if (a == c) continue; top2 = (a * a - c * c + b * b) / (2 * b * b); double high = Math.Sqrt(Math.Max(0, a * a - top2 * top2 * b * b)) / b;
                if (top2 < 0.2 || top2 > 0.8 || high < 0.6 || high > 0.95) continue;
                x = Random.Next(3, 10); a1 = Random.Next(1, 4); a2 = Random.Next(1, 5); b1 = p * k - a1 * x; b2 = All * k - a2 * x; if (a1 == a2 || b1 == 0 || b2 == 0 || Math.Abs(b1) > 9 || Math.Abs(b2) > 9 || a1 * All == a2 * p || a1 * q == a2 * p || b1 == b2 || p * k == x) continue;
                break;
            }
            var parts = new[] { (1, 2), (2, 3), (2, 5), (3, 4), (3, 5), (1, 3), (4, 5), (3, 2) }; (m, n) = parts[Random.Next(parts.Length)]; do j = Random.Next(2, 13); while (m * j < 7 || m * j > 24 || (2 * m + n) * j > 90);
            unit = Math.Min(3.2 / m, 11.2 / (2 * m + n)); half = m * unit; most = Math.Floor(Math.Min(2.7, Math.Sqrt(4.05 * 4.05 - half * half)) * 20) / 20;
        }

        string Free => Figure == 0 ? "Drag D. The seam stays parallel to BC, and E moves too. Which lengths change?" : Figure == 1 ? "The seam ST is parallel to QR. Compare the small triangle PST with the whole sail PQR." : "Drag O up or down. The circle grows or shrinks, and OM stays perpendicular to GH.";
        Action Look(int question, string say) => () => { figure.Index = question == 1 ? 0 : question < 4 ? 1 : 2; about = question; Message = say; };

        protected override void Pose(double dt)
        {
            bool f1 = Figure == 0, f2 = Figure == 1, f3 = Figure == 2; Place();
            foreach (var u in new[] { A, B, C, D, E }) u.Visible = f1; X.Visible = Y.Visible = false; foreach (var u in new[] { P, Q, Last, S, T }) u.Visible = f2; foreach (var u in new[] { O, F, G, H, M, V, W }) u.Visible = f3;
            bool lines = f1 && about == 1, heights = lines && proof.Closed;     // the heights are part of the answer
            foreach (var w in abc.Append(de)) w.Visible = f1; foreach (var w in pqr) w.Visible = f2; be.Visible = cd.Visible = left.Visible = right.Visible = lines; top.Visible = f1; h1.Visible = h2.Visible = hh.Visible = kk.Visible = r1.Visible = r2.Visible = heights; st.Visible = sail2.Visible = sail3.Visible = f2; if (f1 && !lines) { left.Visible = right.Visible = true; }
            left.Colour = lines ? "FCA5A5" : Cloth; right.Colour = lines ? "93C5FD" : Cloth; left.Pins = lines ? new[] { D, B, E } : new[] { D, B, C, E }; right.Visible = lines;
            // the lines that each question needs. The others are thin and grey
            var strips = new[] { fg, fh, gw, om, ow }; var needed = about switch { 4 => new[] { fg, fh, om, gw }, 5 => new[] { ow, gw, om, fh }, _ => strips };
            foreach (var w in strips) { bool on = needed.Contains(w); w.Visible = f3; w.Line.Pixels = about == 0 ? 3.5 : on ? 4.5 : 2; w.Colour = on ? EuclidBoard.Ink : Dim; }
            rim.Visible = half1.Visible = half2.Visible = tail.Visible = flag.Visible = pole.Visible = f3; boat.Visible = !f3; V.Visible = f3 && about != 4; W.Visible = f3; atM.Visible = f3;
            bool equal = f3 && midpt.Closed; e1.Visible = e2.Visible = p5.Visible = p6.Visible = equal; e3.Visible = e4.Visible = equal && about == 4; ghL.Visible = f3 && about == 5 && whole.Closed;
            p1.Visible = p2.Visible = f1; p3.Visible = p4.Visible = pt.Visible = stL.Visible = qrL.Visible = f2; pt.Other = side < 0; stL.Other = true; qrL.Other = true; ghL.Other = true; p1.At = lines ? 0.5 : 0.35;
            foreach (var u in new[] { A, P, F }) u.Side = 90; foreach (var u in new[] { G, M, H, W }) u.Side = 270; B.Side = Q.Side = side > 0 ? 200 : -20; C.Side = Last.Side = side > 0 ? -20 : 200; O.Side = side > 0 ? 165 : 15; V.Side = side > 0 ? 40 : 140;
            board.Update(); flag.Fill(new[] { new V3(-6.65, -4.6, 0.02), new V3(6.65, -4.6, 0.02), new V3(6.65, 4.6, 0.02), new V3(-6.65, 4.6, 0.02) }, board.Plane.Face);
        }

        void Place()
        {
            A.To(side * top1, High); B.To(-side * 5.3, Low); C.To(side * 5.3, Low); D.Along = E.Along = moveD.Value; foreach (var u in new[] { D, E }) u.Place(); X.To(EuclidBoard.Foot(E.At, A.At, B.At)); Y.To(EuclidBoard.Foot(D.At, A.At, C.At));
            // figure 2 is a scale drawing. top2 is where P stands above QR, as a part of QR
            double b = All * i / 2.0, high = Math.Sqrt(Math.Pow(All * k, 2) - Math.Pow((1 - top2) * b, 2)), one = Math.Min(10.6 / b, (High - Low) / high); Q.To(-side * b * one / 2, Low); Last.To(side * b * one / 2, Low); P.To(side * (top2 - 0.5) * b * one, Low + high * one); double share = (double)p / All;
            S.To(P.X + (Q.X - P.X) * share, P.Y + (Q.Y - P.Y) * share); T.To(P.X + (Last.X - P.X) * share, P.Y + (Last.Y - P.Y) * share);
            // figure 3: GW is level, and the middle of the circle moves up and down above M
            double om1 = moveO.Value, r = Math.Sqrt(half * half + om1 * om1), wide = Math.Sqrt(half * half + most * most) - half, span = (2 * m + n) * unit, g = -(span - wide) / 2, low = 0.2 - most; double At(double along) => side * (g + along);
            G.To(At(0), low); M.To(At(half), low); H.To(At(2 * half), low); W.To(At(span), low); O.To(At(half), low + om1); F.To(At(2 * half), low + 2 * om1); V.To(EuclidBoard.Meet(O.At, W.At, F.At, H.At)); rim.X = O.X; rim.Y = O.Y; rim.R = r;
            double mast = Figure == 0 ? A.X : P.X; boat["Mast"].Move = new V3(mast, -3.5, 0); boat["Mast"].Scale = new V3(1, (Figure == 0 ? A.Y : P.Y) + 3.8, 1);
        }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: a line parallel to one side of a triangle", Marks = 6, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `AD/DB = AE/EC`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Join BE and CD. Draw the height `h` from E perpendicular to [0], and the height `k` from D perpendicular to AC. | {R.Construction}", "`(\"area \" tri ADE)/(\"area \" tri DBE) = (1/2 AD * h)/(1/2 DB * h) =` [1] | same height `h`", "`(\"area \" tri ADE)/(\"area \" tri DEC) =` [2] `= AE/EC` | same height `k`",
                        "But area `tri DBE =` [3] | [4]", "`:. (\"area \" tri ADE)/(\"area \" tri DBE) =` [5] |", "`:. AD/DB = AE/EC` |"
                    },
                    All = new[]
                    {
                        new Gap("AB", "BC", "DE") { Help = "Row 2 has the bases AD and DB. A height is perpendicular to its base." }, new Gap("`AD/DB`", "`DB/AD`", "`AD/AB`") { Help = "Cancel `1/2` and `h`." },
                        new Gap("`(1/2 AE * k)/(1/2 EC * k)`", "`(1/2 AE * k)/(1/2 AC * k)`", "`(1/2 AD * k)/(1/2 DB * k)`") { Help = "Which sides of these two triangles lie on AC? The height `k` stands on AC." }, new Gap("area `tri DEC`", "area `tri ADE`", "area `tri ABC`") { Help = "Which other triangle has the side DE and a corner on BC?" },
                        new Gap(R.SameBase, R.EqualBases, R.Congruent) { Help = "Both triangles have the side DE. B and C lie on a line parallel to DE." }, new Gap("`(\"area \" tri ADE)/(\"area \" tri DEC)`", "`(\"area \" tri DEC)/(\"area \" tri ADE)`", "`(\"area \" tri ADE)/(\"area \" tri ABC)`") { Help = "Use the row above: put an equal area in the place of area `tri DBE`." }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.PropLine}\", or \"{R.Prop("DE ∥ BC")}\".",
                Show = Look(1, "BE and CD are drawn. Compare the yellow triangle with the red one: their bases AD and DB lie on one line."), Prove = Look(1, "Drag D. The red and the blue triangle change, but their areas stay equal, and so do the two ratios.")
            });

            string one = Sum((a1, "x"), (b1, "")), two = Sum((a2, "x"), (b2, "")); Fraction Solve(int u, int v) => new Fraction(v * -b1 + u * b2, v * a1 - u * a2);   // PT / PR = u / v
            string Times(int by, string sum) => $"{by}({sum})"; var slips = new List<Slip> { new Slip { Code = "part-over-part", Typed = () => Solve(p, q).ToString(), Help = $"{p} : {q} compares PS with SQ. PR is the whole side, so compare PS with the whole side PQ." } };
            if (All * a1 != q * a2) slips.Add(new Slip { Code = "wrong-part", Typed = () => Solve(q, All).ToString(), Help = "PT lies next to PS, not next to SQ." }); slips.Add(new Slip { Code = "stopped-early", Typed = () => $"{p * k}", Help = "That is the length of PT. The question asks for `x`." });
            Questions.Add(equation = new Question
            {
                Number = "1.2", Concept = "An equation from a ratio", Marks = 4, Level = 2, Ask = "Use figure 2 to calculate the value of `x`.", Reply = Reply.Exact($"{x}"), Slips = slips,
                Working = () => new[] { $"`PT/PR = PS/PQ` ({R.Prop("ST ∥ QR")})", $"`({one})/({two}) = {p}/{All}`", $"`{Times(All, one)} = {Times(p, two)}`, so `{Sum((All * a1, "x"), (All * b1, ""))} = {Sum((p * a2, "x"), (p * b2, ""))}`", $"`x = {x}`" },
                Show = Look(2, "PR is the whole side, from the top to the bottom of the sail. Which part of PQ belongs to PT?"), Prove = Look(2, $"With `x = {x}`, `PT = {p * k}` m and `PR = {All * k}` m. The ratio is `{p}/{All}`, the same as PS : PQ.")
            });

            Questions.Add(seam = new Question
            {
                Number = "1.3", Concept = "Similar triangles from parallel lines", Marks = 2, Level = 2, Unit = "m", Ask = "Calculate the length of the seam ST.", Reply = Reply.Exact(new Fraction(p * i, 2)),
                Slips = { new Slip { Code = "part-over-part", Typed = () => new Fraction(All * i * p, 2 * q).ToString(), Help = $"The sides of triangle PST belong to the sides of triangle PQR. PS : SQ = {p} : {q}, so what is PS : PQ?" }, new Slip { Code = "wrong-part", Typed = () => $"{Num(q * i / 2.0)}", Help = "You used SQ. The sides of triangle PST are PS, PT and ST." } },
                Working = () => new[] { $"`tri PST ||| tri PQR`, so `ST/QR = PS/PQ` ({R.Similar})", $"`ST = {p}/{All} * {Num(All * i / 2.0)} = {Num(p * i / 2.0)}` m" },
                Show = Look(3, "ST is a side of the small triangle PST. Its angles are equal to the angles of the whole sail PQR."), Prove = Look(3, $"Every side of the yellow triangle is `{p}/{All}` of a side of the whole sail.")
            });

            Questions.Add(midpt = new Question
            {
                Number = "1.4", Concept = "Proof with the midpoint theorem", Marks = 4, Level = 3, Ask = "Look at figure 3. Prove that `OM || FH` and `FH = 2OM`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`GM = MH` | [0]", $"`GO =` [1] | {R.Radii}", "M and O are the midpoints of two sides of `tri GHF`. |", "`:. OM || FH` | [2]", "and FH = [3] | same reason" },
                    All = new[]
                    {
                        new Gap(R.PerpToChord, R.ToMidpt, R.Midpt) { Help = "What is given about OM? And what do you find out about M?" }, new Gap("OF", "OM", "OW") { Help = "FG is a diameter, and O is the centre." },
                        new Gap(R.Midpt, R.ConverseProp, R.CorrespEqual) { Help = "OM joins the midpoints of two sides. The theorem must give the length of FH too." }, new Gap("2OM", "OM", "2OG") { Help = "Which side of the triangle is parallel to the line between the midpoints? How long is it?" }
                    }
                },
                Why = $"\"{R.ThroughMidpt}\" is another theorem: there the lines are parallel already, and you find a midpoint.",
                Show = Look(4, "Look at triangle GHF. O lies on the side GF, and M lies on the side GH. What do you know about OM and the chord GH?"), Prove = Look(4, "Drag O. OM grows, and FH stays parallel to OM and twice as long. The strokes show equal lines.")
            });

            Questions.Add(whole = new Question
            {
                Number = "1.5", Concept = "Length on a produced chord", Marks = 4, Level = 3, Unit = "cm", Ask = "Calculate the length of GW. Use what you proved in 1.4.", Reply = Reply.Exact($"{(2 * m + n) * j}"),
                Slips =
                {
                    new Slip { Code = "chord-not-halved", Typed = () => new Fraction(2 * m * j * (m + n), m).ToString(), Help = "In triangle OMW, OV : VW belongs to MH : HW. MH is only half of the chord GH." }, new Slip { Code = "stopped-at-hw", Typed = () => $"{n * j}", Help = "That is HW. The question asks for the whole length GW." },
                    new Slip { Code = "forgot-gm", Typed = () => $"{(m + n) * j}", Help = "That is MW. The question asks for the whole length GW." }, new Slip { Code = "ratio-upside-down", Typed = () => (new Fraction(m * j * m, n) + 2 * m * j).ToString(), Help = "Keep the order: OV belongs to MH, and VW belongs to HW." }
                },
                Working = () => new[] { $"`GM = MH = {m * j}` cm ({R.PerpToChord})", $"`MH/HW = OV/VW = {m}/{n}` ({R.Prop("OM ∥ FH")})", $"`HW = {n}/{m} * {m * j} = {n * j}` cm", $"`GW = {2 * m * j} + {n * j} = {(2 * m + n) * j}` cm" },
                Show = Look(5, "Look at triangle OMW. VH is a part of FH. What do you know about the lines OM and FH?"), Prove = Look(5, $"MH = {m * j} cm and HW = {n * j} cm. Drag O: V moves, but it still divides OW in the ratio {m} : {n}.")
            });
        }
    }
}
