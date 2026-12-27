using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// String art: threads between nails on a wooden board, in two figures. Figure 1 has a tangent and the midpoint of a chord, which make the
    /// cyclic quadrilateral OMWT. Figure 2 is a triangle with two altitudes, which make AFHE and BFEC cyclic. The circles show after the proofs.
    /// </summary>
    public class StringArt : MathsProblem
    {
        const string Dim = "94A3B8", Thread = EuclidBoard.Blue; const double Big = 3.7;      // the radius of the circle in figure 1, and half of BC in figure 2
        int x, m0, u, v, low, high, sx, sy; double tilt;       // the angle OWT; the angle OWM at the start; ABE and FCB; the ends of the slider for ABE; how the figures are turned
        int about; bool First => figure.Index == 0;
        LabChoice figure; LabSlider moveM, moveA; EuclidBoard board; EuclidCircle rim, ring, ring2; Question proof, turn, two, same, outside, centre;
        EuclidPin O, W, T, U, V, M, N, K, A, B, C, D, E, F, H; readonly List<EuclidBand> one = new List<EuclidBand>(), other = new List<EuclidBand>(); EuclidBand wt, wv, ot, om, ow, tn, nk, ab, bc, ca, be, cf, ef, de, df;
        EuclidAngle atW, tow, atM, atM2, atT, atN, abe, fcb, acf, aef, fbc, fde, atF, hec, bfc; EuclidMark m1, m2, p1, p2, d1, d2;

        public override string Id => "exam-euclid-prove-cyclic";
        public override string Title => "Threads and nails";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Prove that four points lie on one circle, also when nobody has drawn the circle. Then use this circle to find angles.";
        public override string[] Problem => new[]
        {
            "Learners in Makhado make string art. They hammer nails into a wooden board, and pull threads between the nails. They have two designs.",
            "Figure 1: O is the centre of the circle. WT is a tangent to the circle at T. The thread WV cuts the circle at U and V, and M is the midpoint of UV. TM is produced to N on the circle. K is a point on the circle so that `NK || VW`. `O hat(W) T = x`.",
            $"Figure 2: ABC is a triangle with `BE perp AC` and `CF perp AB`. BE and CF cut at H. E and F are joined. `A hat(B) E = {u}°` and `F hat(C) B = {v}°`."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P2, question 9", "NSC May/June 2026 P2, question 10", "NSC May/June 2024 P2, question 10" };
        public override string Model => "Each thread is a straight line, and each nail is a point. Real nails are about 2 mm thick, so real threads pass beside the middle of a nail.";
        public override string[] DataSheet => new[] { "The corners of a cyclic quadrilateral lie on one circle.", "\"Produced\" means that a line is made longer.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            x = Random.Next(28, 37); m0 = Random.Next(11, 15); sx = Random.Next(2) * 2 - 1; sy = Random.Next(2) * 2 - 1; tilt = Random.Next(-6, 7);
            do { u = Random.Next(20, 37); v = Random.Next(22, 37); } while (Math.Abs(u - v) < 4 || u == 30 || v == 30 || u + v == 60 || u + 2 * v == 90 || !Fits(u)); low = high = u; while (low > u - 8 && Fits(low - 1)) low--; while (high < u + 8 && Fits(high + 1)) high++;
            Scene.Room = "EuclidExamStringBoard"; board = new EuclidBoard(Scene, -6.7, 6.7, -4.5, 4.5) { Top = 72, Bottom = 58, Side = 6 }; rim = board.Circle(EuclidBoard.Ink, 0, 0, Big); ring = board.Circle(EuclidBoard.Red, 0, 0, 1); ring2 = board.Circle(EuclidBoard.Green, 0, 0, 1);
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2" }, () => { about = 0; Message = Free; });
            moveM = Slider("m", "Turn the thread WV", 10, 16, 1, m0, "", () => { if (about == 0) Message = Free; }); moveM.Format = _ => $"OM is {(moveM.Value < 12 ? "short" : moveM.Value < 14 ? "longer" : "long")}"; moveM.Visible = () => First;
            moveA = Slider("a", "Move A along the line BA", low, high, 1, u, "°", () => { if (about == 0) Message = Free; }); moveA.Format = n => $"AB̂E = {Num(n)}°"; moveA.Visible = () => !First;

            EuclidPin Nail(string name, string colour = EuclidBoard.Ink) => board.Pin(name, 0, 0, colour); O = Nail("O"); W = Nail("W"); T = Nail("T"); U = Nail("U"); V = Nail("V"); M = Nail("M"); N = Nail("N"); K = Nail("K"); A = Nail("A"); B = Nail("B"); C = Nail("C"); D = Nail("D"); E = Nail("E"); F = Nail("F"); H = Nail("H");
            Pull(M, moveM, (px, py) => { var (lx, ly) = Back(px, py); return Math.Atan2(ly - W0.y, lx - W0.x) * 180 / Math.PI; }); Pull(A, moveA, (px, py) => 90 - EuclidBoard.Angle(B.At, (px, py), C.At));
            EuclidBand Run(List<EuclidBand> into, params EuclidPin[] pins) { var w = board.Band(Thread, pins); into.Add(w); return w; }
            wt = Run(one, W, T); wv = Run(one, W, V); ot = Run(one, O, T); om = Run(one, O, M); ow = Run(one, O, W); tn = Run(one, T, N); nk = Run(one, N, K); ab = Run(other, A, B); bc = Run(other, B, C); ca = Run(other, C, A); be = Run(other, B, E); cf = Run(other, C, F); ef = Run(other, E, F); de = Run(other, D, E); df = Run(other, D, F);
            string Size(EuclidAngle g) => $"{Num(g.Size, 0)}°"; EuclidAngle Hidden(EuclidPin a, EuclidPin b, EuclidPin c, string colour, Func<Question> of) { EuclidAngle g = null; g = board.Angle(a, b, c, colour, () => of().Closed ? Size(g) : "?"); return g; }
            atW = board.Angle(O, W, T, EuclidBoard.Green, () => "`x`"); atW.Reach = 40; tow = board.Angle(T, O, W, EuclidBoard.Red, () => turn.Closed ? "" : "1"); atM2 = board.Angle(T, M, W, EuclidBoard.Red, () => turn.Closed ? "" : "2"); atN = board.Angle(T, N, K, EuclidBoard.Red, () => turn.Closed ? "" : "?"); atM = board.Angle(O, M, W, EuclidBoard.Amber, () => proof.Closed ? "" : "?"); atT = board.Angle(O, T, W, EuclidBoard.Amber, () => proof.Closed ? "" : "?");
            abe = board.Angle(A, B, E, EuclidBoard.Green, () => Size(abe)); fcb = board.Angle(F, C, B, EuclidBoard.Purple, () => Size(fcb)); acf = Hidden(A, C, F, EuclidBoard.Red, () => same); aef = Hidden(A, E, F, EuclidBoard.Red, () => outside); fbc = board.Angle(F, B, C, EuclidBoard.Amber, () => outside.Closed ? Size(fbc) : ""); fde = Hidden(F, D, E, EuclidBoard.Red, () => centre); foreach (var g in new[] { abe, fcb, acf }) g.Reach = 34;
            atF = board.Angle(C, F, B, EuclidBoard.Ink, () => ""); hec = board.Angle(B, E, C, EuclidBoard.Ink, () => ""); bfc = board.Angle(C, F, A, EuclidBoard.Ink, () => "");
            m1 = board.Equal(U, M); m2 = board.Equal(M, V); p1 = board.Parallel(W, U); p2 = board.Parallel(K, N); d1 = board.Equal(B, D); d2 = board.Equal(D, C);

            Ask(); ReadAfter(turn, "`T hat(N) K`", () => First ? Size(atN) : "–"); ReadAfter(same, "`A hat(C) F`", () => First ? "–" : Size(acf)); ReadAfter(outside, "`A hat(E) F`", () => First ? "–" : Size(aef)); ReadAfter(centre, "`F hat(D) E`", () => First ? "–" : Size(fde));
            Formula = () => First ? $"`O hat(W) T = col({EuclidBoard.OnDarkGreen} ; x)`, `NK || VW`" : $"`A hat(B) E = col({EuclidBoard.OnDarkGreen} ; {Num(moveA.Value)}°)`, `F hat(C) B = {v}°`"; Message = Free;
        }

        /// <summary>A grip that works a slider: the value belongs to the place on the board that the learner drags to.</summary>
        void Pull(EuclidPin pin, LabSlider slider, Func<double, double, double> value) { pin.Slider = slider; pin.Grip = board.Plane.Grip(slider.Id, slider.Label, 0, 0, (px, py) => slider.Set(value(px, py)), 0, EuclidBoard.Red); pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); }

        // ---- figure 1 is worked out with O at the origin and W on the left, and figure 2 with B at the origin and C on the right. Then they are turned.
        double Away => Big / Math.Sin(x * Math.PI / 180);
        (double x, double y) W0 => (-Away, 0);
        (double x, double y) Out(double px, double py) { double a = tilt * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a), qx = px + (Away - Big) / 2; return (sx * (qx * c - py * s), sy * (qx * s + py * c)); }
        (double x, double y) Back(double px, double py) { double a = tilt * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a); px *= sx; py *= sy; return (px * c + py * s - (Away - Big) / 2, py * c - px * s); }
        /// <summary>BC stands upright, and A lies beside it.</summary>
        (double x, double y) Side(double along, double up) { double a = tilt / 2 * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a), qx = -up, qy = Big - along; return (sx * (2.7 + qx * c - qy * s), sy * (qx * s + qy * c)); }
        /// <summary>The place of A when BC is on the x-axis, for an angle ABE of n degrees.</summary>
        (double x, double y) Top(double n) { double b = Math.Tan((90 - v) * Math.PI / 180), c = Math.Tan((n + v) * Math.PI / 180), at = 2 * Big * c / (b + c); return (at, at * b); }
        bool Fits(int n) => n >= 18 && n + v >= 46 && n + v <= 74 && Top(n).y < 2.25 * Big;

        string Free => First ? "Drag M. The thread WV turns around W, and M stays the midpoint of UV. Which angles change?" : "Drag A along the line BA. BE and CF stay perpendicular to the sides. Which angles change?";
        Action Look(int question, string say) => () => { figure.Index = question < 3 ? 0 : 1; about = question; moveM.Value = m0; moveA.Value = u; Message = say; };

        protected override void Pose(double dt)
        {
            bool f1 = First, f2 = !First; Place();
            foreach (var q in new[] { O, W, T, U, V, M, N, K }) q.Visible = f1; foreach (var q in new[] { A, B, C, E, F, H }) q.Visible = f2; D.Visible = f2 && about == 6; H.Visible = f2 && about != 6; rim.Visible = f1;
            // the threads that each question needs. The others are thin and grey
            var needed = about switch { 1 => new[] { wt, wv, ot, om }, 2 => new[] { wt, wv, ot, ow, tn, nk }, 3 => new[] { ab, bc, ca, be, cf }, 4 => new[] { ab, ca, be, cf, ef }, 5 => new[] { ab, bc, ca, cf, ef }, 6 => new[] { bc, ca, be, cf, ef, de, df }, _ => null };
            foreach (var w in one.Concat(other)) { bool on = needed == null || needed.Contains(w); w.Visible = one.Contains(w) ? f1 : f2 && (about == 6 || w != de && w != df); w.Line.Pixels = needed == null ? 3.5 : on ? 4.5 : 2; w.Colour = on ? Thread : Dim; }
            atW.Visible = f1 && about != 1; atM.Visible = atT.Visible = f1 && about == 1; atM.Square = atT.Square = proof.Closed; tow.Visible = atM2.Visible = f1 && about == 2; atN.Visible = f1 && about != 1; m1.Visible = m2.Visible = f1 && about != 2; p1.Visible = p2.Visible = f1 && about != 1;
            // equal colours show equal angles only after the question is closed
            tow.Colour = turn.Closed ? EuclidBoard.Red : EuclidBoard.Purple; atM2.Colour = turn.Closed ? EuclidBoard.Red : EuclidBoard.Amber;
            abe.Visible = f2 && (about == 0 || about == 4); fcb.Visible = f2 && (about == 0 || about == 5); acf.Visible = f2 && (about == 0 || about == 4 || about == 6); aef.Visible = f2 && (about == 0 || about == 5); fbc.Visible = f2 && about == 5; fde.Visible = f2 && about == 6; fbc.Colour = outside.Closed ? EuclidBoard.Red : EuclidBoard.Amber; abe.Colour = same.Closed && about == 4 ? EuclidBoard.Red : EuclidBoard.Green;
            atF.Visible = f2; hec.Visible = f2 && about != 5; bfc.Visible = f2 && about == 3; d1.Visible = d2.Visible = f2 && about == 6;
            // the circles that the learner proved. Nobody sees them before
            ring.Visible = f1 ? proof.Closed && about != 0 : two.Closed && about >= 3; ring2.Visible = f2 && two.Closed && about == 3; if (ring.Visible) (ring.X, ring.Y, ring.R) = f1 ? EuclidBoard.Through(O.At, T.At, W.At) : EuclidBoard.Through(B.At, E.At, C.At); if (ring2.Visible) (ring2.X, ring2.Y, ring2.R) = EuclidBoard.Through(A.At, F.At, E.At);
            board.Update();
        }

        void Place()
        {
            double w = moveM.Value * Math.PI / 180, t = (90 + x) * Math.PI / 180, far = Away * Math.Sin(w), half = Math.Sqrt(Big * Big - far * far); double dx = Math.Cos(w), dy = Math.Sin(w);   // from W towards V
            (double x, double y) mid = (-far * dy, far * dx), touch = (Big * Math.Cos(t), -Big * Math.Sin(t)); (double x, double y) go = (mid.x - touch.x, mid.y - touch.y); double k = -2 * (go.x * touch.x + go.y * touch.y) / (go.x * go.x + go.y * go.y); (double x, double y) end = (touch.x + k * go.x, touch.y + k * go.y); double back = 2 * (end.x * dx + end.y * dy);
            O.To(Out(0, 0)); W.To(Out(-Away, 0)); T.To(Out(touch.x, touch.y)); M.To(Out(mid.x, mid.y)); U.To(Out(mid.x - half * dx, mid.y - half * dy)); V.To(Out(mid.x + half * dx, mid.y + half * dy)); N.To(Out(end.x, end.y)); K.To(Out(end.x - back * dx, end.y - back * dy)); rim.X = O.X; rim.Y = O.Y;
            var top = Top(moveA.Value); A.To(Side(top.x, top.y)); B.To(Side(0, 0)); C.To(Side(2 * Big, 0)); D.To(Side(Big, 0)); E.To(EuclidBoard.Foot(B.At, A.At, C.At)); F.To(EuclidBoard.Foot(C.At, A.At, B.At)); H.To(EuclidBoard.Meet(B.At, E.At, C.At, F.At));
        }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: a tangent and the midpoint of a chord", Marks = 5, Level = 3, Ask = "Look at figure 1. Prove that OMWT is a cyclic quadrilateral. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`UM = MV` | {R.Given}", "`:. O hat(M) W = 90°` | [0]", "[1] `= 90°` | [2]", "`:. O hat(M) W + O hat(T) W =` [3] |", "`:.` OMWT is a cyclic quadrilateral. | [4]" },
                    All = new[]
                    {
                        new Gap(R.ToMidpt, R.PerpToChord, R.TanRadius) { Help = "What do you know about M? And what do you find out about the angle at M?" }, new Gap("`O hat(T) W`", "`O hat(W) T`", "`T hat(O) W`") { Help = "WT touches the circle at T, and OT is a radius." }, new Gap(R.TanRadius, R.SemiCircle, R.ToMidpt) { Help = "What kind of line is WT? What is OT?" },
                        new Gap("`180°`", "`90°`", "`360°`") { Help = "Add the two angles." }, new Gap(R.ConverseOppCyclic, R.OppCyclic, R.ConverseSameSeg) { Help = "M and T are opposite corners of OMWT. And you PROVE that the four corners lie on a circle." }
                    }
                },
                Why = $"\"{R.OppCyclic}\" is for a quadrilateral that you know to be cyclic. Its converse proves that it is cyclic.",
                Show = Look(1, "Look at the corners M and T of OMWT. M is the midpoint of a chord, and T is the point where the tangent touches the circle."), Prove = Look(1, "The red circle goes through O, M, W and T. Drag M: it moves along the red circle.")
            });

            Questions.Add(turn = new Question
            {
                Number = "1.2", Concept = "Angles in terms of x with a cyclic quadrilateral", Marks = 4, Level = 3, Ask = "`O hat(W) T = x` and `NK || VW`. Determine the size of `T hat(N) K` in terms of `x`.", Reply = Reply.Expression("90° - x"),
                Slips =
                {
                    new Slip { Code = "angle-at-w", Typed = () => "x", Help = "Find `T hat(O) W` first. Triangle OTW has a right angle at T." }, new Slip { Code = "co-interior", Typed = () => "90° + x", Help = "The angles TNK and TMW are corresponding angles. They are equal, not supplementary." },
                    new Slip { Code = "no-right-angle", Typed = () => "180° - x", Help = "Use the right angle at T in triangle OTW too." }, new Slip { Code = "angle-at-centre", Typed = () => "2x", Help = "O is the centre of the first circle. For M and O, use the circle through O, M, W and T." }, new Slip { Code = "halved", Typed = () => "(90° - x)/2", Help = "O and M both lie on the circle of question 1.1, so you don't halve." }
                },
                Working = () => new[] { $"`T hat(O) W = 90° - x` ({R.AngleSum})", $"`T hat(M) W = T hat(O) W = 90° - x` ({R.SameSeg}: OMWT is cyclic)", $"`T hat(N) K = T hat(M) W` ({R.Corresp("NK ∥ VW")})", "`T hat(N) K = 90° - x`" },
                Show = Look(2, "Begin with triangle OTW: write angle 1 in terms of `x`. Then go to angle 2 with your cyclic quadrilateral, and then to N."), Prove = Look(2, "The three red angles are equal. Drag M: they don't change, because `x` doesn't change.")
            });

            Questions.Add(two = new Question
            {
                Number = "1.3", Concept = "Proof: two altitudes make cyclic quadrilaterals", Marks = 3, Level = 2, Ask = "Look at figure 2. Prove that AFHE and BFEC are cyclic quadrilaterals. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`H hat(E) C = 90°` and `A hat(F) H = 90°` | {R.Given}", "`:.` AFHE is a cyclic quadrilateral. | [0]", $"`B hat(F) C =` [1] `= 90°` | {R.Given}", "`:.` BFEC is a cyclic quadrilateral. | [2]" },
                    All = new[]
                    {
                        new Gap(R.ConverseExtCyclic, R.ExtCyclic, R.ConverseSameSeg) { Help = "Angle HEC lies outside AFHE, because AE is produced to C. F is the opposite corner. And here you PROVE that AFHE is cyclic." },
                        new Gap("`B hat(E) C`", "`B hat(C) E`", "`F hat(B) C`") { Help = "The arms of angle BFC end at B and C. Which other right angle has arms that end there?" }, new Gap(R.ConverseSameSeg, R.SameSeg, R.ConverseOppCyclic) { Help = "The two angles are equal, and F and E lie on the same side of BC." }
                    }
                },
                Why = "If the arms of two right angles end at the same two points, and the angles lie on the same side, all four points lie on one circle.",
                Show = Look(3, "There are right angles at E and at F, on both sides of BE and of CF. Look where their arms end."), Prove = Look(3, "The green circle goes through A, F, H and E. The red circle goes through B, F, E and C. Drag A: this is true for every triangle here.")
            });

            Questions.Add(same = new Question
            {
                Number = "1.4", Concept = "Angles in the same segment", Marks = 2, Level = 2, Unit = "°", Ask = $"`A hat(B) E = {u}°`. Write down the size of `A hat(C) F`.", Reply = Reply.Exact($"{u}"),
                Slips = { new Slip { Code = "supplementary", Typed = () => $"{180 - u}", Help = "B and C are not opposite corners here: both angles stand on the chord FE." }, new Slip { Code = "complement", Typed = () => $"{90 - u}", Help = "That is the size of `hat(A)`. Which angle of triangle ACF do you need?" }, new Slip { Code = "other-angle-at-c", Typed = () => $"{v}", Help = "That is `F hat(C) B`, the other part of the angle at C." } },
                Working = () => new[] { $"`A hat(C) F = A hat(B) E = {u}°` ({R.SameSeg}: BFEC is cyclic)", $"Or: `hat(A) = 90° - {u}° = {90 - u}°`, and `A hat(C) F = 90° - {90 - u}° = {u}°` ({R.AngleSum})" },
                Show = Look(4, "B, F, E and C lie on one circle. Look at the chord FE. Which angles at B and at C stand on it?"), Prove = Look(4, "The two red angles stand on the chord FE. Drag A: they change, but they stay equal.")
            });

            Questions.Add(outside = new Question
            {
                Number = "1.5", Concept = "Exterior angle of the new cyclic quadrilateral", Marks = 3, Level = 3, Unit = "°", Ask = $"`F hat(C) B = {v}°`. Calculate the size of `A hat(E) F`.", Reply = Reply.Exact($"{90 - v}"),
                Slips = { new Slip { Code = "used-given-angle", Typed = () => $"{v}", Help = "`A hat(E) F` is an exterior angle of BFEC at E. Which corner lies opposite E?" }, new Slip { Code = "inside-angle", Typed = () => $"{90 + v}", Help = "That is `F hat(E) C`, inside BFEC. AEC is a straight line." }, new Slip { Code = "wrong-corner", Typed = () => $"{u + v}", Help = "That is `A hat(C) B`. The corner opposite E in BFEC is B." }, new Slip { Code = "used-u", Typed = () => $"{90 - u}", Help = $"That is the size of `hat(A)`. Use triangle FBC with the angle of {v}°." } },
                Working = () => new[] { $"In `tri FBC`: `F hat(B) C = 90° - {v}° = {90 - v}°` ({R.AngleSum})", $"`A hat(E) F = F hat(B) C` ({R.ExtCyclic}: BFEC is cyclic)", $"`A hat(E) F = {90 - v}°`" },
                Show = Look(5, "CE is produced to A, so `A hat(E) F` lies outside BFEC. Which corner of BFEC lies opposite E?"), Prove = Look(5, "The two red angles are equal. Drag A along BA: the angle at B stays the same, and so does the angle at E.")
            });

            Questions.Add(centre = new Question
            {
                Number = "1.6", Concept = "The centre of the circle through four points", Marks = 3, Level = 4, Unit = "°", Ask = "D is the midpoint of BC. Calculate the size of `F hat(D) E`.", Reply = Reply.Exact($"{2 * u}"), Follow = () => same.Missed && same.TypedValue > 0 && same.TypedValue < 90 ? Reply.Exact(Num(2 * same.TypedValue)) : null,
                Slips = { new Slip { Code = "same-segment", Typed = () => $"{u}", Help = "D is not on the circle through B, F, E and C. Where is it in this circle?" }, new Slip { Code = "supplementary", Typed = () => $"{180 - 2 * u}", Help = "That is the sum of the angles at E and F in triangle FDE. What do you know about an angle at the centre?" }, new Slip { Code = "wrong-angle-at-c", Typed = () => $"{2 * v}", Help = "`F hat(C) B` stands on the chord FB. Which angle at C stands on the chord FE?" } },
                Working = () => new[] { $"`B hat(E) C = 90°`, so BC is a diameter of the circle BFEC ({R.ConverseSemiCircle})", "D is the midpoint of the diameter, so D is the centre of this circle.", $"`F hat(D) E = 2 F hat(C) E = 2 * {u}° = {2 * u}°` ({R.AtCentre})" },
                Show = Look(6, "`B hat(E) C` is a right angle. What does this tell you about BC in the circle through B, F, E and C? And about D?"), Prove = Look(6, "DB, DF, DE and DC are radii of the red circle. Drag A: the angle at D stays twice the angle at C.")
            });
        }
    }
}
