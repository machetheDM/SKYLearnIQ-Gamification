using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A round dam from above, with a path PT that is a tangent and two paths PAB and PCD that cross the water. Similar triangles give
    /// PT² = PA·PB and PA·PB = PC·PD, and the radius of the dam. The learner turns the boardwalk AB around P, and the products stay the same.
    /// </summary>
    public class BirdDam : MathsProblem
    {
        struct Dam { public int M, N, A, B, T, C, D, E; public double R; }        // PA = A, PB = B, PT = T, PC = C, PD = D and PE = E in metres; PA : PT = PT : PB = M : N; R is the radius
        static readonly List<Dam> dams = Find();
        Dam dam; int sx, sy, least, most; double unit, shift, a0, c0, t0;         // how the picture is turned; 1 m on the board; the angles from PO to PB, PD and PT, in degrees: T and D lie on the same side of PO
        int about; int Part => part.Index;
        LabChoice part; LabSlider turn; EuclidBoard board; EuclidCircle rim; Shape water, sand, wood; Question first, tangent, times, second, walk, radius;
        EuclidPin P, T, A, B, C, D, E, O; EuclidBand pt, pb, pd, po, ta, tb, ac, bd, ot; EuclidPiece small, large; EuclidAngle atP, atT, atB, atA, atD, square; EuclidLength ptL, paL, abL, pcL, cdL, peL;

        public override string Id => "exam-euclid-similar-circle";
        public override string Title => "Paths to a round dam";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Find similar triangles where lines from one point meet a circle. Use the products of their sides to calculate lengths that nobody can measure in the water.";
        public override string[] Problem => new[]
        {
            "Water birds live on a round dam in a park in Mbombela. P is the ticket office. The scene shows the park from above.",
            "The straight path PT is a tangent to the dam at T.",
            "Two straight paths from P go on over the water, on boardwalks. The first path meets the dam at A, and its boardwalk ends at B on the other side. The second path meets the dam at C, and its boardwalk ends at D.",
            "At night, strings of lights hang in straight lines from T to A, from T to B, from A to C and from B to D.",
            $"`PA = {dam.A}` m, `AB = {dam.B - dam.A}` m and `PC = {dam.C}` m."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 11", "NSC May/June 2023 P2, question 10", "NSC May/June 2022 P2, question 10" };
        public override string Model => "The dam is a perfect circle, and the paths and the boardwalks are lines without a width. The edge of a real dam moves when the water rises.";
        public override string[] DataSheet => new[] { "PAB and PCD are straight lines.", "A, B, D and C lie on the circle.", "Give a reason for every statement about the diagram." };

        /// <summary>All the dams with whole lengths that make a clear picture. PE * (PE + 2R) = PC * PD = PA * PB = PT * PT.</summary>
        static List<Dam> Find()
        {
            var found = new List<Dam>();
            foreach (var (m, n) in new[] { (2, 3), (1, 2), (3, 4), (3, 5), (4, 5), (4, 7), (5, 7), (5, 8) }) for (int k = 1; k * m * n <= 160; k++)
            {
                int a = k * m * m, b = k * n * n, t = k * m * n; if (t < 24) continue;
                for (int e = 4; e < a; e++) if (t * t % e == 0) for (int c = e + 1; c < t; c++) if (c != a && t * t % c == 0)
                {
                    double r = (t * t / e - e) / 2.0, away = r + e, one = Math.Min(12 / (e + 2 * r), 8.2 / (2 * r)); int d = t * t / c; if (r < 10 || r > 80 || b - a < 0.6 * r || d - c < 0.6 * r || b - a == d - c || Math.Min(a, c) * one < 1.7) continue;
                    double Turned(int near, int far) => Math.Acos((near + far) / 2.0 / away) * 180 / Math.PI; double top = Math.Asin(r / away) * 180 / Math.PI, up = Turned(a, b), down = Turned(c, d); if (top - up < 9 || up + down < 20 || top - down < 5) continue;
                    found.Add(new Dam { M = m, N = n, A = a, B = b, T = t, C = c, D = d, E = e, R = r });
                }
            }
            return found;
        }

        protected override void Build()
        {
            sx = Random.Next(2) * 2 - 1; sy = Random.Next(2) * 2 - 1; dam = dams[Random.Next(dams.Count)];
            double away = dam.R + dam.E; unit = Math.Min(12 / (dam.E + 2 * dam.R), 8.2 / (2 * dam.R)); shift = (dam.E + 2 * dam.R) / 2; t0 = Math.Asin(dam.R / away) * 180 / Math.PI; a0 = -Math.Acos((dam.A + dam.B) / 2.0 / away) * 180 / Math.PI; c0 = Math.Acos((dam.C + dam.D) / 2.0 / away) * 180 / Math.PI;
            most = (int)Math.Min(24, Math.Floor(c0 - a0 - 16)); least = -(int)Math.Min(12, Math.Floor(t0 + a0 - 7));
            Scene.Room = "EuclidExamPark"; water = Scene.Shape("9CCFE3", 1, true); sand = Scene.Shape("EBD9A8", 1, true); wood = Scene.Shape("C99A62", 1, true); board = new EuclidBoard(Scene, -6.7, 6.7, -4.45, 4.45, 1, new V3(0, 0.02, 0), true) { Top = 78, Bottom = 76, Side = 6 }; rim = board.Circle(EuclidBoard.Ink, 0, 0, dam.R * unit);
            part = Choice("part", "Look at", new[] { "PT and AB", "AB and CD", "the centre O" }, () => { about = 0; Message = Free; });
            turn = Slider("turn", "Turn the boardwalk AB around P", least, most, 1, 0, "°", () => { if (about == 0) Message = Free; }); turn.Visible = () => Part < 2;

            EuclidPin Pin(string name) => board.Pin(name, 0, 0); P = Pin("P"); T = Pin("T"); A = Pin("A"); B = Pin("B"); C = Pin("C"); D = Pin("D"); E = Pin("E"); O = Pin("O");
            B.Slider = turn; B.Grip = board.Plane.Grip(turn.Id, turn.Label, 0, 0, (x, y) => turn.Set(Math.Atan2(sy * (y - P.Y), sx * (x - P.X)) * 180 / Math.PI - a0), 0, EuclidBoard.Red); B.Grip.Enabled = () => turn.Enabled() && turn.Visible();
            EuclidPiece Patch(string colour, double alpha) { var c = board.Piece(colour, P, T, A); c.Thick = 0.002; c.Alpha = alpha; return c; }
            large = Patch("2563EB", 0.22); large.Lift = 0.02; small = Patch("FDE047", 0.6); small.Lift = 0.024;
            EuclidBand Line(string colour, params EuclidPin[] pins) => board.Band(colour, pins); pt = Line(EuclidBoard.Ink, P, T); pt.After = 1.2; pb = Line(EuclidBoard.Ink, P, B); pd = Line(EuclidBoard.Ink, P, D); po = Line(EuclidBoard.Ink, P, O); ot = Line(EuclidBoard.Green, O, T); ta = Line(EuclidBoard.Amber, T, A); tb = Line(EuclidBoard.Amber, T, B); ac = Line(EuclidBoard.Amber, A, C); bd = Line(EuclidBoard.Amber, B, D);
            EuclidAngle Corner(EuclidPin a, EuclidPin v, EuclidPin c, string colour, int arcs) { var g = board.Angle(a, v, c, colour, () => ""); g.Arcs = arcs; g.Square = false; return g; }
            atP = Corner(T, P, A, EuclidBoard.Green, 1); atT = Corner(P, T, A, EuclidBoard.Red, 2); atB = Corner(P, B, T, EuclidBoard.Red, 2); atA = Corner(P, A, C, EuclidBoard.Red, 2); atD = Corner(P, D, B, EuclidBoard.Red, 2); square = Corner(O, T, P, EuclidBoard.Red, 1); square.Square = true;
            string Metres(EuclidPin u, EuclidPin v) => $"{Num(Real(u, v), 1)} m"; ptL = board.Length(P, T, () => tangent.Closed ? Metres(P, T) : "?"); paL = board.Length(P, A, () => Metres(P, A), EuclidBoard.Blue); abL = board.Length(A, B, () => Metres(A, B), EuclidBoard.Blue); pcL = board.Length(P, C, () => Metres(P, C), EuclidBoard.Purple); cdL = board.Length(C, D, () => walk.Closed ? Metres(C, D) : "?", EuclidBoard.Purple); peL = board.Length(P, E, () => Metres(P, E));

            Ask(); ReadAfter(tangent, "PT", () => Metres(P, T)); ReadAfter(tangent, "`PA * PB`", () => Num(Real(P, A) * Real(P, B), 0)); ReadAfter(walk, "CD", () => Metres(C, D)); ReadAfter(radius, "OE", () => Metres(O, E));
            Formula = () => Part == 2 ? "PT is a tangent, and O is the centre" : Part == 0 ? (tangent.Closed ? "`PT^2 = PA * PB`" : $"`PA = {dam.A}` m, `AB = {dam.B - dam.A}` m") : second.Closed ? "`PA * PB = PC * PD`" : $"`PA = {dam.A}` m, `AB = {dam.B - dam.A}` m, `PC = {dam.C}` m"; Message = Free;
        }
        /// <summary>The length between two points of the park, in metres.</summary>
        double Real(EuclidPin u, EuclidPin v) => EuclidBoard.Length(u.At, v.At) / unit;

        string Free => Part == 0 ? "Drag B. The boardwalk AB turns around P, and the lengths PA and AB change. PT stays the same." : Part == 1 ? "Drag B. The first boardwalk turns around P. Compare the triangles PAC and PDB." : "The line PO meets the edge of the dam at E. No other point of the dam is as near to P.";
        Action Look(int question, string say) => () => { part.Index = question < 4 ? 0 : question < 6 ? 1 : 2; about = question; turn.Value = 0; Message = say; };

        protected override void Pose(double dt)
        {
            Place(); bool one = Part == 0, two = Part == 1, three = Part == 2;
            T.Visible = !two; A.Visible = B.Visible = one || two; C.Visible = D.Visible = two; E.Visible = O.Visible = three; pt.Visible = !two; pb.Visible = one || two; pd.Visible = ac.Visible = bd.Visible = two; ta.Visible = tb.Visible = one; po.Visible = three; ot.Visible = three && about == 6;
            foreach (var x in new[] { ta, tb, ac, bd }) x.Line.Pixels = 3.5;
            small.Visible = large.Visible = !three && about > 0; small.Pins = one ? new[] { P, A, T } : new[] { P, A, C }; large.Pins = one ? new[] { P, B, T } : new[] { P, B, D };
            atP.Visible = !three && about > 0; atP.A = one ? T : A; atP.C = one ? A : C; atT.Visible = one && about > 0; atB.Visible = one && about > 0 && first.Closed; atA.Visible = two && about > 0; atD.Visible = two && about > 0 && second.Closed; square.Visible = three && about == 6 && radius.Closed;
            ptL.Visible = one && about != 1 || three; paL.Visible = abL.Visible = one || two; pcL.Visible = cdL.Visible = two; peL.Visible = three; ptL.Other = sx * sy < 0; abL.Other = paL.Other = sx * sy > 0; pcL.Other = cdL.Other = sx * sy < 0; peL.Other = sx * sy > 0;
            double Out(EuclidPin x, double by = 0) => Math.Atan2(sy * Math.Sin(Around(x) + by), sx * Math.Cos(Around(x) + by)) * 180 / Math.PI;
            P.Side = sx > 0 ? 180 : 0; T.Side = Out(T); B.Side = Out(B); D.Side = Out(D); C.Side = Out(C, -0.9); A.Side = Out(A, 0.9); E.Side = Out(E, 0.9); O.Side = sy * -60;
            board.Update(); Paint();
        }
        /// <summary>The direction from the centre to a point on the edge, when P lies on the left and T is above.</summary>
        double Around(EuclidPin x) => Math.Atan2(sy * (x.Y - O.Y), sx * (x.X - O.X));

        void Place()
        {
            (double, double) At(double degrees, double far) => (sx * (far * Math.Cos(degrees * Math.PI / 180) - shift) * unit, sy * far * Math.Sin(degrees * Math.PI / 180) * unit); double away = dam.R + dam.E;
            P.To(At(0, 0)); E.To(At(0, dam.E)); O.To(At(0, away)); T.To(At(t0, dam.T)); C.To(At(c0, dam.C)); D.To(At(c0, dam.D));
            double at = a0 + turn.Value, middle = away * Math.Cos(at * Math.PI / 180), half = Math.Sqrt(dam.R * dam.R - Math.Pow(away * Math.Sin(at * Math.PI / 180), 2)); A.To(At(at, middle - half)); B.To(At(at, middle + half)); rim.X = O.X; rim.Y = O.Y;
        }

        /// <summary>The water, the paths on land and the boardwalks on the water, under the lines.</summary>
        void Paint()
        {
            var plane = board.Plane; water.Fill(Enumerable.Range(0, 72).Select(i => { var (x, y) = rim.Rim(i * 5); return plane.At(x, y, 0.1); }).ToList(), plane.Face); var land = new List<(V3, V3)>(); var over = new List<(V3, V3)>();
            void Way(List<(V3, V3)> into, EuclidPin u, EuclidPin v, double lift) => into.Add((plane.At(u.X, u.Y, lift), plane.At(v.X, v.Y, lift)));
            if (Part != 1) Way(land, P, T, 0.3); if (Part == 2) Way(land, P, E, 0.3); else { Way(land, P, A, 0.3); Way(over, A, B, 0.4); } if (Part == 1) { Way(land, P, C, 0.3); Way(over, C, D, 0.4); } sand.Strips(land, 0.34, plane.Face); if (over.Count > 0) wood.Strips(over, 0.3, plane.Face); wood.Visible = over.Count > 0;
        }

        void Ask()
        {
            int a = dam.A, b = dam.B, t = dam.T, c = dam.C, d = dam.D, e = dam.E, ab = dam.B - dam.A; string r = Num(dam.R);
            Questions.Add(first = new Question
            {
                Number = "1.1", Concept = "Proof: a tangent and similar triangles", Marks = 3, Level = 2, Ask = "Prove that triangle PAT is similar to another triangle with a corner at P. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`hat(P)` is an angle of both triangles. | {R.Common}", "`P hat(T) A =` [0] | [1]", $"`:. tri PAT |||` [2] | {R.Equiangular}" },
                    All = new[]
                    {
                        new Gap("`P hat(B) T`", "`A hat(T) B`", "`T hat(A) B`") { Help = "The chord TA makes this angle with the tangent. Which corner on the circle stands on the same chord TA?" }, new Gap(R.TanChord, R.Tangents, R.SameSeg) { Help = "One arm of this angle is a tangent, and the other one is a chord." },
                        new Gap("`tri PTB`", "`tri PBT`", "`tri TPB`") { Help = "Write equal angles in the same place. In triangle PAT, T comes last. Which corner has the same angle as T?" }
                    }
                },
                Why = "The third angles are equal too, because the angles of each triangle add up to 180°.",
                Show = Look(1, "The yellow triangle is PAT, and the red angle is between the tangent and the chord TA. The other triangle has the corners P, T and B."), Prove = Look(1, "The two red angles stay equal when you drag B. Triangle PAT is a small copy of triangle PTB, but it is turned over.")
            });

            Questions.Add(tangent = new Question
            {
                Number = "1.2", Concept = "Length of a tangent from a product", Marks = 3, Level = 2, Unit = "m", Ask = "Calculate the length of the path PT.", Reply = Reply.Exact($"{t}"),
                Slips = { new Slip { Code = "used-the-chord", Typed = () => $"sqrt({a * ab})", Help = "PA belongs to PT, and PT belongs to the whole side PB. AB is only a part of PB." }, new Slip { Code = "no-root", Typed = () => $"{a * b}", Help = "That is `PT^2`. You still need the square root." }, new Slip { Code = "average", Typed = () => new Fraction(a + b, 2).ToString(), Help = "PT isn't halfway between PA and PB. Write down the ratio of the sides of the similar triangles." } },
                Working = () => new[] { $"`PA/PT = PT/PB` ({R.Similar})", $"`PT^2 = PA * PB = {a} * ({a} + {ab}) = {a * b}`", $"`PT = {t}` m" },
                Show = Look(2, "Use question 1.1. PT is a side of both triangles. Which side belongs to PT in the small triangle, and which one in the large triangle?"), Prove = Look(2, $"Drag B. PA and PB change, but `PA * PB` stays {a * b}, and that is `PT^2`.")
            });

            Questions.Add(times = new Question
            {
                Number = "1.3", Concept = "The ratio of the third sides", Marks = 2, Level = 2, Ask = "The string of lights TB is longer than TA. Calculate the value of `TB/TA`.", Reply = Reply.Exact(new Fraction(dam.N, dam.M), rounded: 2), Follow = () => tangent.Missed && tangent.TypedValue > 0 ? Reply.Exact(Num(tangent.TypedValue / a, 4), rounded: 2) : null,
                Slips = { new Slip { Code = "upside-down", Typed = () => new Fraction(dam.M, dam.N).ToString(), Help = "That is TA divided by TB. TB is longer, so the answer must be more than 1." }, new Slip { Code = "not-partners", Typed = () => new Fraction(b, a).ToString(), Help = "PB and PA don't belong together. PA belongs to PT, and PT belongs to PB." }, new Slip { Code = "two-parts", Typed = () => new Fraction(ab, a).ToString(), Help = "PA and AB are parts of one line. Use the sides of the two similar triangles." } },
                Working = () => new[] { $"`TB/TA = PT/PA` ({R.Similar})", $"`TB/TA = {t}/{a} = {new Fraction(dam.N, dam.M)}`" },
                Show = Look(3, "TA and TB lie opposite P in the two triangles, so they belong together."), Prove = Look(3, $"Every side of the large triangle PTB is `{new Fraction(dam.N, dam.M)}` times as long as a side of the small triangle PAT.")
            });

            Questions.Add(second = new Question
            {
                Number = "1.4", Concept = "Proof: two boardwalks and equal products", Marks = 4, Level = 3, Ask = "Look at the two boardwalks AB and CD. Prove that `PA * PB` is equal to a product of two lengths on the path PD. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"In `tri PAC` and another triangle, `hat(P)` is the same angle. | {R.Common}", "`P hat(A) C =` [0] | [1]", $"`:. tri PAC |||` [2] | {R.Equiangular}", $"`:. PA * PB =` [3] | {R.Similar}" },
                    All = new[]
                    {
                        new Gap("`P hat(D) B`", "`P hat(B) D`", "`A hat(C) D`") { Help = "ACDB is a quadrilateral with its corners on the circle. Which corner lies opposite A?" }, new Gap(R.ExtCyclic, R.OppCyclic, R.SameSeg) { Help = "Angle PAC lies outside ACDB, because BA is produced to P." },
                        new Gap("`tri PDB`", "`tri PBD`", "`tri DPB`") { Help = "Write equal angles in the same place. In triangle PAC, A comes second. Which corner has the same angle as A?" }, new Gap("`PC * PD`", "`PC * CD`", "`PC * PC`") { Help = "`PA/PD = PC/PB`. Now multiply both sides by PD and by PB." }
                    }
                },
                Why = "This is true for every line from P that crosses the circle.",
                Show = Look(4, "The four ends of the boardwalks make the quadrilateral ACDB. The red angle at A lies outside it."), Prove = Look(4, "The two red angles are equal. Drag B: the triangles change, but they stay similar.")
            });

            Questions.Add(walk = new Question
            {
                Number = "1.5", Concept = "Length of the second boardwalk", Marks = 3, Level = 3, Unit = "m", Ask = "Calculate the length of the boardwalk CD.", Reply = Reply.Exact($"{d - c}"), Follow = () => tangent.Missed && tangent.TypedValue > c ? Reply.Exact(Num(tangent.TypedValue * tangent.TypedValue / c - c, 4), rounded: 2) : null,
                Slips = { new Slip { Code = "stopped-at-pd", Typed = () => $"{d}", Help = "That is the length of PD, from the ticket office to the other side. The boardwalk begins at C." }, new Slip { Code = "outside-times-chord", Typed = () => new Fraction(a * ab, c).ToString(), Help = "The products are `PA * PB` and `PC * PD`. Each one begins at P, also the second length." }, new Slip { Code = "same-length", Typed = () => $"{ab}", Help = "The two boardwalks don't have the same length. Use the products of question 1.4." } },
                Working = () => new[] { $"`PC * PD = PA * PB` (proved in 1.4)", $"`{c} * PD = {a} * {b}`, so `PD = {d}` m", $"`CD = {d} - {c} = {d - c}` m" },
                Show = Look(5, "You know PA, AB and PC. Use the products that you proved in question 1.4."), Prove = Look(5, $"`PC * PD = {c} * {d} = {a * b}`. It is the same as `PA * PB`.")
            });

            Questions.Add(radius = new Question
            {
                Number = "1.6", Concept = "The radius from the shortest distance", Marks = 4, Level = 4, Unit = "m", Ask = $"O is the centre of the dam. PO crosses the edge of the dam at E, and `PE = {e}` m. Calculate the radius of the dam.", Reply = Reply.Exact(r), Follow = () => tangent.Missed && tangent.TypedValue > e ? Reply.Exact(Num((tangent.TypedValue * tangent.TypedValue - e * e) / (2 * e), 4), rounded: 2) : null,
                Slips = { new Slip { Code = "diameter", Typed = () => Num(2 * dam.R), Help = "That is the diameter of the dam." }, new Slip { Code = "stopped-at-po", Typed = () => Num(dam.R + e), Help = "That is the length of PO. The radius is only the part from E to O." }, new Slip { Code = "whole-line", Typed = () => Num(2 * dam.R + e), Help = "That is the distance from P to the far side of the dam, through O." } },
                Working = () => new[] { $"Let the radius be `r`. `O hat(T) P = 90°` ({R.TanRadius})", $"`(r + {e})^2 = r^2 + {t}^2` ({R.Pythagoras})", $"`{2 * e}r + {e * e} = {t * t}`", $"`r = {r}` m", $"Or, as in 1.2: `PT^2 = {e}({e} + 2r)`, because PO goes on to the other side of the dam" },
                Show = Look(6, "Draw the radius OT. What do you know about a radius and a tangent? Call the radius `r`, and write PO in terms of `r`."), Prove = Look(6, $"`OE = OT = {r}` m, `PO = {Num(dam.R + e)}` m and `PT = {t}` m. They fit in the theorem of Pythagoras.")
            });
        }
    }
}
