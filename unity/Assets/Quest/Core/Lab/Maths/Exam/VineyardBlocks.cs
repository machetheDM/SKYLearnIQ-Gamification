using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Two vineyards from above, with straight paths. In the first one DE || BC and EF || AB, so that DEFB is a parallelogram: lengths, a proof
    /// and a ratio of areas. In the second one two paths cross at V, and a third path SW || PT gives the ratio RV : VS with two triangles.
    /// </summary>
    public class VineyardBlocks : MathsProblem
    {
        const string Dim = "94A3B8"; const int Fine = 20; const double Low = -3.5, High = 3.9, Wide = 11;
        int side, p, q, u, t, w, a, b, c, d, move;              // AD : DB = p : q, AB = (p + q)u, BC = (p + q)t, AC = (p + q)w metres; QT : TR = a : b, PS : SQ = c : d; where P stands
        int about; bool First => figure.Index == 0; int All => p + q;
        LabChoice figure; LabSlider moveD, moveP; EuclidBoard board; Question length, proof, ratio, area, part, cross;
        EuclidPin A, B, C, D, E, F, P, Q, Last, S, T, V, W; EuclidBand[] abc, pqr; EuclidBand de, ef, pt, rs, sw; EuclidPiece top, block, corner, land, bright; EuclidLength bf, fc; EuclidMark p1, p2, p3, p4, p5, p6; Shape vines; string grown = "";

        public override string Id => "exam-euclid-proportion";
        public override string Title => "Paths in a vineyard";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Use parallel lines in a triangle to find lengths and ratios, prove that two lines are parallel, and compare areas.";
        public override string[] Problem => new[]
        {
            "The Jacobs family has two vineyards near Robertson. Each one is a triangle, and straight paths divide it into blocks. The scene shows them from above.",
            $"Vineyard 1: D is on AB, E is on AC and F is on BC. `DE || BC`. AD : DB = {p} : {q}, `AC = {All * w}` m, `BF = {p * t}` m and `FC = {q * t}` m.",
            $"Vineyard 2: S is on PQ and T is on QR. The paths PT and RS cross at V. W is on QR so that `SW || PT`. PS : SQ = {c} : {d} and QT : TR = {a} : {b}."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 11", "NSC May/June 2023 P2, question 8", "NSC November 2022 P2, question 8" };
        public override string Model => "The land is flat, and the paths are lines without a width. A real path between vines is about 3 m wide.";
        public override string[] DataSheet => new[] { "Area of a triangle: `1/2 ab sin C`", "Both pairs of opposite sides of a parallelogram are parallel.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            side = Random.Next(2) * 2 - 1; Choose();
            Scene.Room = "EuclidExamVineyard"; vines = Scene.Shape("3F6B2A", 0.4, true); board = new EuclidBoard(Scene, -6.7, 6.7, -4.4, 4.5, 1, new V3(0, 0.02, 0), true) { Top = 78, Bottom = 58, Side = 6 };
            figure = Choice("figure", "Vineyard", new[] { "Vineyard 1", "Vineyard 2" }, () => { about = 0; Message = Free; });
            moveD = Slider("d", "AD : DB", 4 * All, 16 * All, 1, Fine * p, "", () => { if (about == 0) Message = Free; }); moveD.Format = Parts; moveD.Visible = () => First;
            moveP = Slider("p", "Move P", -7, 7, 1, move, "", () => { if (about == 0) Message = Free; }); moveP.Format = v => v == 0 ? "in the middle" : v * side < 0 ? "to the left" : "to the right"; moveP.Visible = () => !First;

            EuclidPin Pin(string name) => board.Pin(name, 0, 0); A = Pin("A"); B = Pin("B"); C = Pin("C"); D = Pin("D"); E = Pin("E"); F = Pin("F"); P = Pin("P"); Q = Pin("Q"); Last = Pin("R"); S = Pin("S"); T = Pin("T"); V = Pin("V"); W = Pin("W");
            Pull(D, moveD, (x, y) => Fine * All * (A.Y - y) / (A.Y - Low)); Pull(P, moveP, (x, y) => side * x * 2);
            EuclidPiece Land(string colour, params EuclidPin[] pins) { var g = board.Piece(colour, pins); g.Thick = 0.004; return g; }
            top = Land("DDE7A6", A, D, E); block = Land("F2C6BC", D, B, F, E); corner = Land("BFE0C6", E, F, C); land = Land("DDE7A6", P, Q, Last); bright = Land("FDD96B", P, Q, T); bright.Lift = 0.004;
            EuclidBand Path(params EuclidPin[] pins) => board.Band(EuclidBoard.Ink, pins); abc = Sides(A, B, C); de = Path(D, E); ef = Path(E, F); pqr = Sides(P, Q, Last); pt = Path(P, T); rs = Path(Last, S); sw = Path(S, W);
            bf = board.Length(B, F, () => $"{Num(BF, 1)} m", EuclidBoard.Blue); fc = board.Length(F, C, () => $"{Num(All * t - BF, 1)} m", EuclidBoard.Green); bf.Other = side > 0; fc.Other = side > 0;
            p1 = board.Parallel(D, E); p2 = board.Parallel(B, F); p3 = board.Parallel(E, F, 2); p4 = board.Parallel(D, B, 2); p5 = board.Parallel(S, W); p6 = board.Parallel(V, T);

            Ask(); ReadAfter(length, "EC", () => First ? $"{Num(All * w * (1 - Share), 1)} m" : "–"); ReadAfter(area, "`(\"area \" DEFB)/(\"area \" tri ABC)`", () => First ? Num(2 * Share * (1 - Share), 2) : "–"); ReadAfter(cross, "`RV/VS`", () => First ? "–" : Num(EuclidBoard.Length(Last.At, V.At) / EuclidBoard.Length(V.At, S.At), 2));
            Formula = () => !First ? $"PS : SQ = {c} : {d}, QT : TR = {a} : {b}" : $"AD : DB = {Parts(moveD.Value)}, " + (about >= 3 ? $"`AB = {All * u}` m" : $"`AC = {All * w}` m"); Message = Free;
        }
        double Share => moveD.Value / (Fine * All);
        double BF => All * t * Share;
        string Parts(double v) => v == Fine * p ? $"{p} : {q}" : v * 2 == Fine * All ? "1 : 1" : v * 2 < Fine * All ? $"1 : {Num((Fine * All - v) / v, 1)}" : $"{Num(v / (Fine * All - v), 1)} : 1";
        void Pull(EuclidPin pin, LabSlider slider, Func<double, double, double> value) { pin.Slider = slider; pin.Grip = board.Plane.Grip(slider.Id, slider.Label, 0, 0, (x, y) => slider.Set(value(x, y)), 0, EuclidBoard.Red); pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); }

        /// <summary>The three sides of a triangle. One band around the corners would become thin at a sharp corner.</summary>
        EuclidBand[] Sides(EuclidPin u, EuclidPin v, EuclidPin w) => new[] { board.Band(EuclidBoard.Ink, u, v), board.Band(EuclidBoard.Ink, v, w), board.Band(EuclidBoard.Ink, w, u) };

        void Choose()
        {
            var pairs = new[] { (2, 3), (3, 2), (3, 4), (4, 3), (2, 5), (5, 2), (3, 5), (5, 3) }; (p, q) = pairs[Random.Next(pairs.Length)];
            double top, high; do { u = 2 * Random.Next(5, 16); t = 2 * Random.Next(5, 16); w = 2 * Random.Next(5, 16); top = (double)(u * u - w * w + t * t) / (2 * t * t); high = Math.Sqrt(Math.Max(0, (double)u * u / t / t - top * top)); }
            while (u == t || w == t || u == w || All * t > 200 || All * t < 90 || top < 0.18 || top > 0.82 || high < 0.5 || high > 0.67 || new Fraction(q * u, p * t).Low == 1);
            // the letters on QR need room, and the ratio must not be 1
            do { a = Random.Next(1, 6); b = Random.Next(1, 6); c = Random.Next(1, 6); d = Random.Next(1, 6); }
            while (Gcd(a, b) > 1 || Gcd(c, d) > 1 || c == d || a == b || b * (c + d) == a * c || a * c == b * d || b * (c + d) * d == a * c * c || Wide * a * c < 1.3 * (a + b) * (c + d) || Wide * a * d < 1.3 * (a + b) * (c + d) || Wide * b < 2 * (a + b) || c > 3 * d || d > 3 * c);
            move = Random.Next(-5, 6);
        }

        string Free => First ? "Drag D up or down. DE stays parallel to BC. E and F move too." : "Drag P to the left or to the right. S moves too, so that PS : SQ stays the same.";
        Action Look(int question, string say) => () => { figure.Index = question < 5 ? 0 : 1; about = question; moveD.Value = Fine * p; moveP.Value = move; Message = say; };

        protected override void Pose(double dt)
        {
            bool f2 = !First; Place(); foreach (var x in new[] { A, B, C, D, E, F }) x.Visible = First; foreach (var x in new[] { P, Q, Last, S, T, V, W }) x.Visible = f2;
            foreach (var x in new[] { top, block, corner }) x.Visible = First; foreach (var x in abc.Concat(new[] { de, ef })) x.Visible = First; foreach (var x in pqr.Concat(new[] { pt, rs, sw })) x.Visible = f2; land.Visible = f2;
            // the triangle that a question of vineyard 2 needs
            bright.Visible = f2 && about >= 5; bright.Pins = about == 6 ? new[] { Last, S, W } : new[] { P, Q, T }; rs.Colour = f2 && about == 5 ? Dim : EuclidBoard.Ink; rs.Line.Pixels = f2 && about == 5 ? 2 : 4.5; V.Visible = f2 && about != 5;
            bf.Visible = fc.Visible = First; p1.Visible = p2.Visible = First; p3.Visible = p4.Visible = First && proof.Closed; p5.Visible = p6.Visible = f2;
            foreach (var x in new[] { A, P }) x.Side = 90; foreach (var x in new[] { F, T, W }) x.Side = 270; B.Side = Q.Side = side > 0 ? 215 : -35; C.Side = Last.Side = side > 0 ? -35 : 215; D.Side = S.Side = side > 0 ? 160 : 20; E.Side = side > 0 ? 20 : 160; V.Side = side > 0 ? 60 : 120;
            board.Update(); Plant();
        }

        void Place()
        {
            double x = (double)(u * u - w * w + t * t) / (2 * t * t), high = Math.Sqrt((double)u * u / t / t - x * x), s = Share; (double x, double y) On(EuclidPin from, EuclidPin to, double k) => (from.X + (to.X - from.X) * k, from.Y + (to.Y - from.Y) * k);
            B.To(-side * Wide / 2, Low); C.To(side * Wide / 2, Low); A.To(side * (x - 0.5) * Wide, Low + high * Wide); D.To(On(A, B, s)); E.To(On(A, C, s)); F.To(On(B, C, s));
            Q.To(-side * Wide / 2, Low); Last.To(side * Wide / 2, Low); P.To(side * moveP.Value / 2, High); S.To(On(P, Q, (double)c / (c + d))); T.To(On(Q, Last, (double)a / (a + b))); W.To(On(Q, T, (double)d / (c + d))); V.To(EuclidBoard.Meet(P.At, T.At, Last.At, S.At));
        }

        /// <summary>Rows of vines in each block, level and a little away from the paths.</summary>
        void Plant()
        {
            string key = $"{First} {Share:0.####} {moveP.Value}"; if (key == grown) return; grown = key; var rows = new List<(V3, V3)>();
            foreach (var pins in First ? new[] { new[] { A, D, E }, new[] { D, B, F, E }, new[] { E, F, C } } : new[] { new[] { P, S, V }, new[] { S, Q, W }, new[] { S, W, T, V }, new[] { V, T, Last }, new[] { P, V, Last } })
                for (double y = Low + 0.3; y < pins.Max(v => v.Y) - 0.1; y += 0.42)
                {
                    var cuts = new List<double>(); for (int i = 0; i < pins.Length; i++) { var g = pins[i]; var h = pins[(i + 1) % pins.Length]; if (g.Y <= y != h.Y <= y) cuts.Add(g.X + (h.X - g.X) * (y - g.Y) / (h.Y - g.Y)); }
                    if (cuts.Count == 2 && Math.Abs(cuts[0] - cuts[1]) > 0.7) rows.Add((board.Plane.At(cuts.Min() + 0.26, y, 1), board.Plane.At(cuts.Max() - 0.26, y, 1)));
                }
            vines.Strips(rows, 0.13, board.Plane.Face);
        }

        void Ask()
        {
            int s2 = All * All; var share = new Fraction(2 * p * q, s2); var one = new Fraction(q * u, p * t);
            Questions.Add(length = new Question
            {
                Number = "1.1", Concept = "Length from a ratio of the whole side", Marks = 3, Level = 2, Unit = "m", Ask = "In vineyard 1, calculate the length of EC.", Reply = Reply.Exact($"{q * w}"),
                Slips = { new Slip { Code = "wrong-part", Typed = () => $"{p * w}", Help = "That is AE. EC belongs to DB." }, new Slip { Code = "part-over-part", Typed = () => new Fraction(All * w * q, p).ToString(), Help = "AC is the whole side. Compare DB with the whole side AB." }, new Slip { Code = "part-over-part", Typed = () => new Fraction(All * w * p, q).ToString(), Help = "AC is the whole side, not AE or EC. How many equal parts does the whole side have?" } },
                Working = () => new[] { $"`EC/AC = DB/AB` ({R.Prop("DE ∥ BC")})", $"`EC/{All * w} = {q}/{All}`", $"`EC = {q * w}` m" },
                Show = Look(1, $"DE is parallel to BC. AD has {p} equal parts and DB has {q}. How many parts does AC have?"), Prove = Look(1, $"AE = {p * w} m and EC = {q * w} m. Drag D: E divides AC in the same ratio as D divides AB.")
            });

            Questions.Add(proof = new Question
            {
                Number = "1.2", Concept = "Proof: two sides divided in proportion", Marks = 3, Level = 3, Ask = "Prove that `EF || AB`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`CE/EA =` [0] | {R.Prop("DE ∥ BC")}", $"`CF/FB = {q * t}/{p * t} =` [1] | {R.Given}", "`:. CE/EA = CF/FB` |", "`:. EF || AB` | [2]" },
                    All = new[]
                    {
                        new Gap($"`{q}/{p}`", $"`{p}/{q}`", $"`{q}/{All}`") { Help = $"AD : DB = {p} : {q}. CE belongs to BD, and EA belongs to DA." }, new Gap($"`{q}/{p}`", $"`{p}/{q}`", $"`{q}/{All}`") { Help = "Write the fraction in its simplest form." },
                        new Gap(R.ConverseProp, R.PropLine, R.Midpt) { Help = "The ratios are equal, and you PROVE that the lines are parallel." }
                    }
                },
                Why = $"\"{R.PropLine}\" is for lines that you know to be parallel. \"{R.ConverseProp}\" proves that they are parallel.",
                Show = Look(2, "Look at triangle CAB. E is on CA and F is on CB. Compare CE : EA with CF : FB."), Prove = Look(2, "The double arrows show the new parallel lines. Drag D: F divides BC in the same ratio, so EF stays parallel to AB.")
            });

            Questions.Add(ratio = new Question
            {
                Number = "1.3", Concept = "Ratio of two sides of a parallelogram", Marks = 3, Level = 3, Ask = $"It is also given that `AB = {All * u}` m. Calculate the value of `DB/DE`.", Reply = Reply.Exact(one, rounded: 2),
                Slips = { new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(p * t, q * u).ToString(), Help = "That is `DE/DB`. DB must stand on top." }, new Slip { Code = "whole-side", Typed = () => new Fraction(All * u, p * t).ToString(), Help = "You used the whole side AB. DB is only a part of it." }, new Slip { Code = "wrong-part", Typed = () => new Fraction(u, t).ToString(), Help = "DE is as long as BF, and DB is the part of AB next to B. Did you use AD or FC?" }, new Slip { Code = "part-over-part", Typed = () => new Fraction(q, p).ToString(), Help = "That is `DB/AD`. The question asks for `DB/DE`. Which side of DEFB is as long as DE?" } },
                Working = () => new[] { $"`DB = {q}/{All} * {All * u} = {q * u}` m", $"DEFB is a parallelogram (both pairs of opp sides ∥), so `DE = BF = {p * t}` m ({R.ParmSides})", $"`DB/DE = {q * u}/{p * t}" + (one.Low == p * t ? "`" : $" = {one}`") },
                Show = Look(3, "Look at the red block DEFB. What do you know about its opposite sides?"), Prove = Look(3, $"DB = {q * u} m, and DE is as long as BF: {p * t} m.")
            });

            Questions.Add(area = new Question
            {
                Number = "1.4", Concept = "Area of a block as a part of the whole", Marks = 4, Level = 4, Ask = "Calculate the value of `(\"area \" DEFB)/(\"area \" tri ABC)`.", Reply = Reply.Exact(share, rounded: 2),
                Slips =
                {
                    new Slip { Code = "other-triangles", Typed = () => new Fraction(p * p + q * q, s2).ToString(), Help = "That is the part of the two triangles ADE and EFC together. What is left for the red block?" }, new Slip { Code = "one-triangle", Typed = () => new Fraction(p * p, s2).ToString(), Help = "That is the part of triangle ADE. The red block is what is left when you take away two triangles." }, new Slip { Code = "one-triangle", Typed = () => new Fraction(q * q, s2).ToString(), Help = "That is the part of triangle EFC. The red block is what is left when you take away two triangles." },
                    new Slip { Code = "one-triangle-taken-away", Typed = () => new Fraction(s2 - p * p, s2).ToString(), Help = "You took away triangle ADE only. Triangle EFC isn't a part of the red block." }, new Slip { Code = "half-the-block", Typed = () => new Fraction(p * q, s2).ToString(), Help = "That is half of the red block. A diagonal divides a parallelogram into two equal triangles." }
                },
                Working = () => new[] { $"`(\"area \" tri ADE)/(\"area \" tri ABC) = (1/2 AD * AE * sin A)/(1/2 AB * AC * sin A) = {p}/{All} * {p}/{All} = {p * p}/{s2}`", $"`(\"area \" tri EFC)/(\"area \" tri ABC) = {q}/{All} * {q}/{All} = {q * q}/{s2}`, in the same way", "area DEFB = area `tri ABC` − area `tri ADE` − area `tri EFC`", $"`(\"area \" DEFB)/(\"area \" tri ABC) = 1 - {p * p}/{s2} - {q * q}/{s2} = {2 * p * q}/{s2}`" },
                Show = Look(4, "The red block is what is left of the vineyard when you take away the two triangles ADE and EFC."), Prove = Look(4, "Drag D and read the ratio of the areas. The red block is largest when D is the midpoint of AB. Then it is half of the vineyard.")
            });

            var first = new Fraction(d, c);
            Questions.Add(part = new Question
            {
                Number = "1.5", Concept = "Ratio on another side of the triangle", Marks = 2, Level = 1, Ask = "In vineyard 2, write down the value of `QW/WT`.", Reply = Reply.Exact(first, rounded: 2),
                Slips = { new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(c, d).ToString(), Help = "QW belongs to QS, and WT belongs to SP." }, new Slip { Code = "whole-side", Typed = () => new Fraction(d, c + d).ToString(), Help = "That is `QW/QT`. The question asks for `QW/WT`." }, new Slip { Code = "wrong-ratio", Typed = () => new Fraction(a, b).ToString(), Help = "That is `QT/TR`. Look at triangle PQT, and at the path SW in it." } },
                Working = () => new[] { $"`QW/WT = QS/SP` ({R.Prop("SW ∥ PT")})", $"`QW/WT = {first}`" },
                Show = Look(5, "Look at the yellow triangle PQT. The path SW is parallel to its side PT."), Prove = Look(5, "Drag P. S and W still divide the two sides QP and QT in the same ratio.")
            });

            var last = new Fraction(b * (c + d), a * c);
            Questions.Add(cross = new Question
            {
                Number = "1.6", Concept = "Ratio from two triangles with parallel lines", Marks = 4, Level = 4, Ask = "Calculate the value of `RV/VS`.", Reply = Reply.Exact(last, rounded: 2), Follow = () => part.Missed ? After(part.TypedValue) : null,
                Slips = { new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(a * c, b * (c + d)).ToString(), Help = "That is `VS/RV`. RV belongs to RT, and VS belongs to TW." }, new Slip { Code = "used-the-whole-of-qt", Typed = () => new Fraction(b, a).ToString(), Help = "You used the whole of QT. In triangle RSW, only the part TW belongs to VS." }, new Slip { Code = "used-qw", Typed = () => new Fraction(b * (c + d), a * d).ToString(), Help = "You used QW. In triangle RSW, the part TW belongs to VS." }, new Slip { Code = "first-ratio-again", Typed = () => new Fraction(c, d).ToString(), Help = "That is `PS/SQ`. RV and VS are parts of RS, so look at triangle RSW." } },
                Working = () => new[] { $"Let `QT = {Sum((a * (c + d), "k"))}` and `TR = {Sum((b * (c + d), "k"))}`.", $"`WT = {c}/{c + d} * {Sum((a * (c + d), "k"))} = {Sum((a * c, "k"))}`", $"`RV/VS = RT/TW` ({R.Prop("VT ∥ SW")})", $"`RV/VS = {b * (c + d)}/{a * c}" + (last.Low == a * c ? "`" : $" = {last}`") },
                Show = Look(6, "Look at the yellow triangle RSW. V is on RS, T is on RW, and VT is parallel to SW."), Prove = Look(6, "Drag P. V moves along the paths, but RV : VS stays the same.")
            });
        }

        /// <summary>The answer to 1.6 for a learner who found another value r for QW/WT: WT is QT/(r + 1).</summary>
        Reply After(double r)
        {
            if (!(r > 0)) return null;
            for (int under = 1; under <= 60; under++) { double top = r * under; if (Math.Abs(top - Math.Round(top)) < 1e-6 * under) return Reply.Exact(new Fraction(b * ((int)Math.Round(top) + under), a * under), rounded: 2); }
            return Reply.Exact(Num((r + 1) * b / a, 6), rounded: 2);
        }
    }
}
