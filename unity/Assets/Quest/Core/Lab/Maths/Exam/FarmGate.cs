using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A welder makes farm gates. Figure 1 is two steel plates with the same angles, for the proof that equiangular triangles are similar.
    /// Figure 2 is a gate, a parallelogram on a sloping road, with a brace and a cable: they make three pairs of similar triangles.
    /// </summary>
    public class FarmGate : MathsProblem
    {
        const double Wide = 10.4, Low = -3.4, High = 3.7, Size = 0.52;      // BC on the board; the lowest and the highest point of the large plate; the small plate as a part of the large one
        int side, p, q, bc, bd, slope, least, most; double middle, top, low;      // BA : AT = p : q; BC and BD in cm; the slope of the road in degrees, and its ends; where P stands above QR; where B stands
        int about; bool First => figure.Index == 0; int All => p + q; int Post => 2 * p + q;
        LabChoice figure; LabSlider moveP, lay, road; EuclidBoard board; Prop bench, post; Prop[] pipes; Shape ground; Question proof, similar, rail, brace, area;
        EuclidPin P, Q, Last, K, L, M, V, W, A, B, C, D, T, F, G; EuclidBand[] pqr, klm, gate; EuclidBand vw, bt, tc, db; EuclidPiece plate, small, one, two;
        EuclidAngle[] at1, at2; EuclidAngle atV, atW, atT, atA, atB, atG1, atG2; EuclidMark e1, e2, e3, e4, v1, v2, g1, g2, g3, g4; EuclidLength bcL;

        public override string Id => "exam-euclid-similar-proof";
        public override string Title => "Steel plates and a farm gate";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove that the sides of two equiangular triangles are in proportion. Then find the similar triangles in a farm gate, and use them.";
        public override string[] Problem => new[]
        {
            "Tshepo is a welder near Vryburg. He makes steel gates for farms.",
            "Figure 1: PQR and KLM are two steel plates on his workbench. `hat(P) = hat(K)`, `hat(Q) = hat(L)` and `hat(R) = hat(M)`.",
            "Figure 2: ABCD is a gate on a sloping road. It is a parallelogram. It hangs on the side AB from a steel post, and BA is produced to T, the top of the post. A cable from T to C holds the gate up, and crosses AD at F. The brace BD crosses the cable at G.",
            $"BA : AT = {p} : {q}, `BC = {bc}` cm and `BD = {bd}` cm."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 10", "NSC May/June 2022 P2, question 10", "NSC November 2023 P2, question 9" };
        public override string Model => "The pipes and the cable are lines without a width. A real cable hangs a little below a straight line, because it has a weight.";
        public override string[] DataSheet => new[] { "Area of a triangle: `1/2 ab sin C`", "\"Equiangular\" means that the angles of one triangle are equal to the angles of the other one.", "A brace is a pipe that keeps the shape of a gate.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            side = Random.Next(2) * 2 - 1; Choose();
            Scene.Room = "EuclidExamFarm"; bench = Scene.Add("EuclidExamBench"); ground = Scene.Shape("C8A26C", 1, true); post = Scene.Add("EuclidExamGatePost"); pipes = Enumerable.Range(0, 6).Select(i => Scene.Add(i < 5 ? "EuclidExamPipe" : "EuclidExamCable")).ToArray(); board = new EuclidBoard(Scene, -6.7, 6.7, -4.5, 4.5) { Top = 82, Bottom = 58, Side = 6 };
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2" }, () => { about = 0; Message = Free; });
            moveP = Slider("p", "Change the angles of both plates", 20, 80, 1, middle, "", () => { if (about == 0) Message = Free; }); moveP.Format = v => v < 40 ? "P to the left" : v > 60 ? "P to the right" : "P near the middle"; moveP.Visible = () => First;
            lay = Slider("lay", "Lay the small plate on the large one", 0, 100, 5, 0, "%", () => { if (about == 0) Message = Free; }); lay.Visible = () => First;
            road = Slider("road", "Another road: change its slope", least, most, 1, slope, "°", () => { if (about == 0) Message = Free; }); road.Visible = () => !First;

            EuclidPin Pin(string name) => board.Pin(name, 0, 0); P = Pin("P"); Q = Pin("Q"); Last = Pin("R"); K = Pin("K"); L = Pin("L"); M = Pin("M"); V = Pin("V"); W = Pin("W"); A = Pin("A"); B = Pin("B"); C = Pin("C"); D = Pin("D"); T = Pin("T"); F = Pin("F"); G = Pin("G");
            Pull(P, moveP, (x, y) => (x - Q.X) / (Last.X - Q.X) * 100); Pull(C, road, (x, y) => Math.Atan2(y - B.Y, side * (x - B.X)) * 180 / Math.PI);
            EuclidPiece Steel(string colour, double thick, double lift, params EuclidPin[] pins) { var c = board.Piece(colour, pins); c.Thick = thick; c.Lift = lift; return c; }
            plate = Steel("BFD0E0", 0.004, 0, P, Q, Last); small = Steel("FBD38D", 0.03, 0.02, K, L, M); small.Alpha = 0.85; one = Steel("FDE047", 0.004, 0, T, A, F); two = Steel("93C5FD", 0.004, 0, A, B, C, F); one.Alpha = two.Alpha = 0.55;
            EuclidBand Line(string colour, params EuclidPin[] pins) => board.Band(colour, pins); EuclidBand[] Around(string colour, params EuclidPin[] pins) => pins.Select((x, i) => Line(colour, x, pins[(i + 1) % pins.Length])).ToArray();
            pqr = Around(EuclidBoard.Ink, P, Q, Last); klm = Around(EuclidBoard.Amber, K, L, M); vw = board.Dashed(EuclidBoard.Purple, V, W); gate = Around(EuclidBoard.Ink, A, B, C, D); bt = Line(EuclidBoard.Ink, B, T); tc = Line(EuclidBoard.Red, T, C); db = Line(EuclidBoard.Blue, B, D);
            EuclidAngle Corner(EuclidPin a, EuclidPin v, EuclidPin c, string colour, int arcs) { var g = board.Angle(a, v, c, colour, () => ""); g.Arcs = arcs; g.Square = false; return g; }
            at1 = new[] { Corner(Q, P, Last, EuclidBoard.Red, 1), Corner(P, Q, Last, EuclidBoard.Green, 2), Corner(Q, Last, P, EuclidBoard.Pink, 3) }; at2 = new[] { Corner(L, K, M, EuclidBoard.Red, 1), Corner(K, L, M, EuclidBoard.Green, 2), Corner(L, M, K, EuclidBoard.Pink, 3) }; atV = Corner(P, V, W, EuclidBoard.Green, 2); atW = Corner(P, W, V, EuclidBoard.Pink, 3);
            atT = Corner(B, T, C, EuclidBoard.Red, 1); atA = Corner(T, A, F, EuclidBoard.Green, 2); atB = Corner(T, B, C, EuclidBoard.Green, 2); atG1 = Corner(B, G, T, EuclidBoard.Red, 1); atG2 = Corner(D, G, C, EuclidBoard.Red, 1);
            e1 = board.Equal(P, V); e2 = board.Equal(K, L); e3 = board.Equal(P, W, 2); e4 = board.Equal(K, M, 2); v1 = board.Parallel(V, W); v2 = board.Parallel(Q, Last); g1 = board.Parallel(A, D); g2 = board.Parallel(B, C); g3 = board.Parallel(B, A, 2); g4 = board.Parallel(C, D, 2); g1.At = 0.8; g2.At = 0.35; bcL = board.Length(B, C, () => $"{bc} cm");

            Ask(); ReadAfter(proof, "`PQ/KL`", () => First ? Num(EuclidBoard.Length(P.At, Q.At) / EuclidBoard.Length(K.At, L.At), 2) : "–"); ReadAfter(proof, "`PR/KM`", () => First ? Num(EuclidBoard.Length(P.At, Last.At) / EuclidBoard.Length(K.At, M.At), 2) : "–"); ReadAfter(rail, "FD", () => First ? "–" : $"{Num(Real(F, D), 1)} cm"); ReadAfter(brace, "GD", () => First ? "–" : $"{Num(Real(G, D), 1)} cm");
            Formula = () => First ? "`hat(P) = hat(K)`, `hat(Q) = hat(L)`, `hat(R) = hat(M)`" : $"BA : AT = {p} : {q}, `BC = {bc}` cm, `BD = {bd}` cm"; Message = Free;
        }
        /// <summary>The length between two points of the gate, in cm.</summary>
        double Real(EuclidPin u, EuclidPin v) => EuclidBoard.Length(u.At, v.At) * bc / Wide;
        void Pull(EuclidPin pin, LabSlider slider, Func<double, double, double> value) { pin.Slider = slider; pin.Grip = board.Plane.Grip(slider.Id, slider.Label, 0, 0, (x, y) => slider.Set(value(x, y)), 0, EuclidBoard.Red); pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); }

        void Choose()
        {
            middle = Random.Next(2) == 0 ? Random.Next(28, 45) : Random.Next(56, 73); var pairs = new[] { (3, 2), (2, 1), (4, 3), (5, 3), (5, 2), (5, 4) }; int tries = 0;
            do
            {
                (p, q) = pairs[tries++ > 400 ? 0 : Random.Next(pairs.Length)]; bc = All * Random.Next(300 / All + 1, 440 / All + 1); bd = Post * Random.Next(310 / Post, 480 / Post + 1); slope = Random.Next(4, 9);
                least = most = slope; while (least > slope - 4 && Fits(least - 1)) least--; while (most < slope + 4 && Fits(most + 1)) most++;
            } while (bd <= bc || !Fits(slope) || most - least < 4 || bc % 100 == 0 || bc * p / All == bd * p / Post);
            top = Enumerable.Range(least, most - least + 1).Max(s => Tall(s)) * Wide; low = -top / 2 + 0.1;
        }
        /// <summary>The height AB of a gate on a road with this slope, when BC and BD keep their lengths. BC is 1.</summary>
        double Side(double degrees) { double a = degrees * Math.PI / 180, d = (double)bd / bc, under = d * d - Math.Cos(a) * Math.Cos(a); return under <= 0 ? 0 : Math.Sqrt(under) - Math.Sin(a); }
        double Tall(double degrees) => Math.Max(Side(degrees) * All / p, Side(degrees) + Math.Sin(degrees * Math.PI / 180));
        bool Fits(int degrees) => degrees >= 1 && Side(degrees) > 0.24 && Tall(degrees) * Wide < 7.5;

        string Free => First ? "Drag P. The angles of both plates change together, and stay equal. Then lay the small plate on the large one." : "Drag C. On another road the gate has another height, but it is still a parallelogram, and BA : AT stays the same.";
        Action Look(int question, string say) => () => { figure.Index = question == 1 ? 0 : 1; about = question; moveP.Value = middle; lay.Value = 0; road.Value = slope; Message = say; };

        protected override void Pose(double dt)
        {
            bool f1 = First, f2 = !First, made = f1 && about == 1, done = made && proof.Closed; Place(); double t = lay.Value / 100; bool lies = t > 0.86;
            foreach (var x in new[] { P, Q, Last }) x.Visible = f1; foreach (var x in new[] { K, L, M }) x.Visible = f1 && !lies; V.Visible = W.Visible = made; foreach (var x in new[] { A, B, C, D, T, F, G }) x.Visible = f2; G.Visible = f2 && (about == 0 || about == 4);
            bench.Visible = plate.Visible = small.Visible = f1; foreach (var x in pqr.Concat(klm)) x.Visible = f1; vw.Visible = made; foreach (var x in gate) x.Visible = f2; bt.Visible = tc.Visible = f2; db.Visible = f2; post.Visible = ground.Visible = f2; foreach (var x in pipes) x.Visible = f2;
            foreach (var x in at1) x.Visible = f1; foreach (var x in at2) x.Visible = f1 && !lies; atV.Visible = atW.Visible = done; e1.Visible = e2.Visible = made; e3.Visible = e4.Visible = done; e2.Visible &= !lies; e4.Visible &= !lies; v1.Visible = v2.Visible = done;
            // the two triangles that a question compares
            one.Visible = two.Visible = f2 && about >= 2; one.Pins = about == 4 ? new[] { G, B, T } : new[] { T, A, F }; two.Pins = about == 4 ? new[] { G, D, C } : new[] { A, B, C, F }; db.Line.Pixels = about == 0 || about == 4 ? 4.5 : 2; foreach (var x in gate) x.Line.Pixels = 4;
            atT.Visible = f2 && (about == 2 || about == 3 || about == 5); atA.Visible = atB.Visible = f2 && (about == 2 || about == 3); atG1.Visible = atG2.Visible = f2 && about == 4 && brace.Closed; foreach (var x in new[] { g1, g2, g3, g4 }) x.Visible = f2; bcL.Visible = f2; bcL.Other = side > 0;
            P.Side = K.Side = T.Side = 90; Q.Side = L.Side = 215; Last.Side = M.Side = -35; V.Side = 160; W.Side = 20; A.Side = side > 0 ? 180 : 0; B.Side = side > 0 ? 205 : -25; C.Side = side > 0 ? -20 : 200; D.Side = side > 0 ? 30 : 150; F.Side = side > 0 ? 55 : 125; G.Side = 90;
            board.Update();
            if (f2)
            {
                var line = new[] { (A, B), (B, C), (C, D), (D, A), (B, D), (T, C) }; for (int i = 0; i < 6; i++) board.Lay(pipes[i], i < 5 ? "Pipe" : "Cable", line[i].Item1, line[i].Item2, i < 4 ? -0.25 : -0.4);
                double dy = (C.Y - B.Y) / (C.X - B.X); double Road(double x) => B.Y - 0.42 + (x - B.X) * dy; post.At = new V3(B.X, 0, 0); post["Post"].Move = new V3(0, B.Y - 0.6, 0); post["Post"].Scale = new V3(1, T.Y - B.Y + 0.75, 1); post["Cap"].Move = new V3(0, T.Y + 0.15, 0);
                ground.Fill(new[] { new V3(-40, -30, -0.55), new V3(40, -30, -0.55), new V3(40, Road(40), -0.55), new V3(-40, Road(-40), -0.55) }, board.Plane.Face);
            }
        }

        void Place()
        {
            Q.To(-6.1, Low); Last.To(0.9, Low); P.To(-6.1 + 7 * moveP.Value / 100, High); double t = lay.Value / 100, x = (1 - t) * (6 - 7 * Size - P.X + 7 * Size * moveP.Value / 100), y = (1 - t) * -2.2;
            V.To(P.X + (Q.X - P.X) * Size, P.Y + (Q.Y - P.Y) * Size); W.To(P.X + (Last.X - P.X) * Size, P.Y + (Last.Y - P.Y) * Size); K.To(P.X + x, P.Y + y); L.To(V.X + x, V.Y + y); M.To(W.X + x, W.Y + y);
            double a = road.Value * Math.PI / 180, h = Side(road.Value) * Wide, dx = side * Wide * Math.Cos(a), dy = Wide * Math.Sin(a);
            B.To(-side * Wide / 2, low); C.To(B.X + dx, low + dy); A.To(B.X, low + h); D.To(C.X, C.Y + h); T.To(B.X, low + h * All / p); F.To(EuclidBoard.Meet(T.At, C.At, A.At, D.At)); G.To(EuclidBoard.Meet(T.At, C.At, B.At, D.At));
        }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: equiangular triangles are similar", Marks = 6, Level = 1, Ask = "Look at figure 1. Prove the theorem that says that `PQ/KL = PR/KM`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Mark V on PQ so that `PV = KL`, and W on PR so that PW = [0]. Join VW. | {R.Construction}", "`tri PVW == tri KLM` | [1]", $"`:. P hat(V) W = hat(L)` | {R.Congruent}", "But `hat(L) =` [2], so angle PVW is equal to it too. | given",
                        "`:. VW || QR` | [3]", "`:. PQ/PV =` [4] | [5]", "`:. PQ/KL = PR/KM` | construction"
                    },
                    All = new[]
                    {
                        new Gap("KM", "LM", "VW") { Help = "W lies on PR. Which side of the small plate belongs to PR?" }, new Gap(R.SAS, R.SSS, R.AAS) { Help = "You made two sides equal. What is given about the angle between them?" },
                        new Gap("`hat(Q)`", "`hat(R)`", "`hat(P)`") { Help = "Read what is given about the two plates in figure 1." }, new Gap(R.CorrespEqual, R.AltEqual, R.CoIntSupp) { Help = "The angles at V and at Q are on the same side of PQ. VW and QR are the two lines." },
                        new Gap("`PR/PW`", "`PW/PR`", "`PR/WR`") { Help = "Keep the order: the whole side is on top, and the part from P is below." }, new Gap(R.PropLine, R.ConverseProp, R.Midpt) { Help = "You know now that VW and QR are parallel. Which theorem gives a ratio?" }
                    }
                },
                Why = $"In the same way, `PQ/KL = QR/LM`. From now on you may use this theorem with the reason \"{R.Similar}\".",
                Show = Look(1, "VW is drawn on the large plate. Compare triangle PVW with the small plate KLM. Which sides did you make equal?"), Prove = () => { Look(1, "The small plate fits on triangle PVW, and VW is parallel to QR. Drag P: the two ratios stay equal.")(); lay.Value = 100; }
            });

            Questions.Add(similar = new Question
            {
                Number = "1.2", Concept = "Proof: two similar triangles in a gate", Marks = 3, Level = 2, Ask = "Look at figure 2. Prove that triangle TAF is similar to another triangle. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`AD || BC` | {R.ParmSides}", "`hat(T)` is an angle of both triangles. | [0]", "`T hat(A) F = T hat(B) C` | [1]", $"`:. tri TAF |||` [2] | {R.Equiangular}" },
                    All = new[]
                    {
                        new Gap(R.Common, R.VertOpp, R.OppEqualSides) { Help = "Both triangles have this same corner." }, new Gap(R.Corresp("AD ∥ BC"), R.Alt("AD ∥ BC"), R.CoInt("AD ∥ BC")) { Help = "Both angles are above a parallel line, on the same side of the post BT." },
                        new Gap("`tri TBC`", "`tri TCB`", "`tri BTC`") { Help = "Write equal angles in the same place. `hat(T) = hat(T)` and `hat(A) = hat(B)`, so which letters come first and second?" }
                    }
                },
                Why = "The third angles are equal too, because the angles of each triangle add up to 180°. Two pairs of equal angles are enough.",
                Show = Look(2, "The yellow triangle is TAF. Now look for the large triangle with the same corner T."), Prove = Look(2, "Drag C. The angles change, but the angles at A and at B stay equal.")
            });

            Fraction af = new Fraction(bc * q, All), fd = new Fraction(bc * p, All);
            Questions.Add(rail = new Question
            {
                Number = "1.3", Concept = "A length from similar triangles", Marks = 3, Level = 2, Unit = "cm", Ask = "Calculate the length of FD.", Reply = Reply.Exact(fd),
                Slips =
                {
                    new Slip { Code = "stopped-at-af", Typed = () => af.ToString(), Help = "That is the length of AF. The question asks for the other part of AD." },
                    new Slip { Code = "part-over-part", Typed = () => new Fraction(bc * (p - q), p).ToString(), Help = "The sides of triangle TAF belong to the sides of triangle TBC. TA belongs to the whole side TB, not to AB." }
                },
                Working = () => new[] { $"`AF/BC = TA/TB = {q}/{All}` ({R.Similar})", $"`AF = {q}/{All} * {bc} = {af}` cm", $"`FD = {bc} - {af} = {fd}` cm (`AD = BC`: {R.ParmSides})" },
                Show = Look(3, "Use question 1.2. Which side of triangle TBC belongs to AF? And which one belongs to TA?"), Prove = Look(3, $"AF is `{q}/{All}` of BC. Drag C: F stays at the same place on AD.")
            });

            Fraction gd = new Fraction(bd * p, Post);
            Questions.Add(brace = new Question
            {
                Number = "1.4", Concept = "Another pair of similar triangles", Marks = 4, Level = 3, Unit = "cm", Ask = "The brace BD crosses the cable TC at G. Calculate the length of GD.", Reply = Reply.Exact(gd),
                Slips =
                {
                    new Slip { Code = "stopped-at-bg", Typed = () => new Fraction(bd * All, Post).ToString(), Help = "That is the length of BG, the longer part of the brace." }, new Slip { Code = "wrong-ratio", Typed = () => new Fraction(bd * q, All).ToString(), Help = $"BG : GD isn't {p} : {q}. Which two sides of the coloured triangles are parallel?" },
                    new Slip { Code = "part-of-part", Typed = () => new Fraction(bd * p, All).ToString(), Help = $"GD : BG = {p} : {All}. How many equal parts does the whole brace BD have?" }, new Slip { Code = "halved", Typed = () => new Fraction(bd, 2).ToString(), Help = "The diagonals of a parallelogram bisect each other, but the cable TC isn't a diagonal of ABCD." }
                },
                Working = () => new[] { $"`tri GDC ||| tri GBT` ({R.Alt("BT ∥ CD")}; {R.VertOpp})", $"`GD/GB = DC/BT` ({R.Similar})", $"`DC = AB` ({R.ParmSides}), so `GD/GB = AB/BT = {p}/{All}`", $"`GD = {p}/({p} + {All}) * {bd} = {gd}` cm" },
                Show = Look(4, "Look at the two coloured triangles. BT is parallel to CD. Which angles are equal?"), Prove = Look(4, $"BG and GD have {All} and {p} equal parts, because BT and CD do. Drag C: this ratio doesn't change.")
            });

            Fraction ratio = new Fraction(q * q, All * All - q * q);
            Questions.Add(area = new Question
            {
                Number = "1.5", Concept = "Ratio of areas with similar triangles", Marks = 4, Level = 4, Ask = "Calculate the value of `(\"area \" tri TAF)/(\"area \" ABCF)`.", Reply = Reply.Exact(ratio, rounded: 2),
                Slips =
                {
                    new Slip { Code = "whole-triangle", Typed = () => new Fraction(q * q, All * All).ToString(), Help = "That compares triangle TAF with the whole triangle TBC. ABCF is only the blue part." }, new Slip { Code = "not-squared", Typed = () => new Fraction(q, All).ToString(), Help = "That is the ratio of two sides. The area needs two sides of each triangle, and the angle between them." },
                    new Slip { Code = "ratio-of-sides", Typed = () => new Fraction(q, p).ToString(), Help = "That is TA : AB. The two parts don't have the same shape, so their areas have another ratio." }, new Slip { Code = "upside-down", Typed = () => new Fraction(All * All - q * q, q * q).ToString(), Help = "Triangle TAF is on top of the ratio." }
                },
                Working = () => new[] { $"`(\"area \" tri TAF)/(\"area \" tri TBC) = (1/2 TA * TF * sin hat(T))/(1/2 TB * TC * sin hat(T))`", $"`TA/TB = TF/TC = {q}/{All}` ({R.Similar}), so this ratio is `{q}/{All} * {q}/{All} = {q * q}/{All * All}`", $"area ABCF = area `tri TBC` − area `tri TAF`, which is {All * All} − {q * q} = {All * All - q * q} equal parts", $"`(\"area \" tri TAF)/(\"area \" ABCF) = {ratio}`" },
                Show = Look(5, "The yellow part and the blue part make the triangle TBC. First compare the yellow part with the whole triangle TBC."), Prove = Look(5, $"If the area of the yellow part is {q * q} equal parts, the whole triangle TBC has {All * All}, and the blue part has {All * All - q * q}.")
            });
        }
    }
}
