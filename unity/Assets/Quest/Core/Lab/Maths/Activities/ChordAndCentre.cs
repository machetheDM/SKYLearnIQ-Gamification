using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A clay plate in a museum. The learner stretches a chord over it and moves M until OM is perpendicular to AB, or until AM = MB,
    /// proves both theorems, and then finds the centre of a broken plate with two chords. 1 unit of the board is 1 cm.
    /// </summary>
    public class ChordAndCentre : MathsActivity
    {
        enum View { Whole, Broken, Proof, Piece }
        View view; int goal; bool open;                       // goal 0: make the angle 90°. goal 1: make AM = MB. open: the hidden readings are shown
        double r, lean;                                       // the radius of the plate, and how far the broken piece is turned
        (int half, int far, int r) arc;                       // half a chord, its distance from the centre, and the radius, for the last question
        LabSlider a, b, m, s, t; EuclidBoard board; EuclidCircle rim; Prop plate, shard;
        EuclidPin O, A, B, M, P, Q, S1, T1, S2, T2, K, C, D, S, T, Top; EuclidBand chord, string1, oa, ob, pq, qr, ruler1, ruler2, high; EuclidAngle angle, angle2, corner1, corner2;
        EuclidLength am, mb, ps, sq, qt, tr, highs; EuclidMark e1, e2, r1, r2;

        public override string Id => "chord-and-centre";
        public override string Title => "Mend the clay plate";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what the centre of a circle has to do with the middle of a chord. Then find the centre of a broken plate.";
        public override string[] Method => new[]
        {
            "AB is a chord: a line between two points on the rim. O is the centre. Drag A and B to choose a chord.",
            "Slide the red pin M along the chord until you reach the goal. Guess what the hidden readings are.",
            "Press Record to see them. Do this for at least three chords.",
            "Mend the broken plate: find its centre with two chords.",
            "Answer the questions. You prove both theorems there."
        };
        public override string Model => "The lengths are rounded to one decimal. The rim of a real clay plate is not a perfect circle, so people measure more than two chords.";
        public override string[] DataSheet => new[] { "`O hat(M) A` is the angle at M between MO and MA.", "A chord joins two points on the circle.", "Pythagoras: `OA^2 = OM^2 + AM^2` when `O hat(M) A = 90°`." };

        protected override void Build()
        {
            Scene.Room = "EuclidMuseum"; r = new[] { 13, 15, 16, 18 }[Random.Next(4)]; lean = 5 * (Random.Next(9) - 4);
            arc = new[] { (8, 6, 10), (12, 5, 13), (12, 9, 15), (15, 8, 17), (12, 16, 20), (16, 12, 20), (20, 15, 25), (24, 18, 30), (24, 10, 26) }[Random.Next(9)];
            double k = 5 / r; board = new EuclidBoard(Scene, -6.1 / k, 6.1 / k, -5.4 / k, 5.7 / k, k) { Bottom = 58 };
            plate = Scene.Add("EuclidPlate"); shard = Scene.Add("EuclidShard"); shard.Turn = new V3(0, 0, lean);
            a = Slider("a", "A on the rim", 100, 260, 2, 200, "°", () => open = false); b = Slider("b", "B on the rim", -80, 80, 2, 0, "°", () => open = false);
            m = Slider("m", "M along the chord", 5, 95, 1, 30, "", () => open = false); m.Format = v => Shows(1) ? "AM = " + Num(am.Size, 1) + " cm" : "AM = ?";
            s = Slider("s", "S along the chord PQ", 5, 95, 1, 25, "", null); t = Slider("t", "T along the chord QR", 5, 95, 1, 70, "", null);
            s.Format = v => "PS = " + Num(ps.Size, 1) + " cm"; t.Format = v => "QT = " + Num(qt.Size, 1) + " cm";
            a.Visible = b.Visible = m.Visible = () => view == View.Whole; s.Visible = t.Visible = () => view == View.Broken;
            Button("next", "New chord", New, true).Visible = () => view == View.Whole && open;
            Button("broken", "Mend the broken plate", () => { view = View.Broken; s.Set(25); t.Set(70); Message = Mend; }).Visible = () => view == View.Whole && Table.Rows.Count >= 3;
            Button("whole", "Back to the whole plate", () => { view = View.Whole; Say(); }, true).Visible = () => view != View.Whole;

            rim = board.Circle("5E3A28", 0, 0, r); O = board.Pin("O", 0, 0);
            A = board.Slide(board.OnRim(rim, "A", 200), a, EuclidBoard.Blue); B = board.Slide(board.OnRim(rim, "B", 0), b, EuclidBoard.Blue); M = board.OnLine(A, B, "M", 30, EuclidBoard.Red); M.Share = true; board.Slide(M, m);
            chord = board.Band(EuclidBoard.Blue, A, B); string1 = board.Band(EuclidBoard.Purple, O, M); oa = board.Dashed(EuclidBoard.Ink, O, A); ob = board.Dashed(EuclidBoard.Ink, O, B);
            angle = board.Angle(O, M, A, EuclidBoard.Red); angle2 = board.Angle(O, M, B, EuclidBoard.Green, () => "`hat(M)_2`"); am = board.Length(A, M, () => Shows(1) ? $"{Num(am.Size, 1)} cm" : "?", EuclidBoard.Blue); mb = board.Length(M, B, () => Shows(1) ? $"{Num(mb.Size, 1)} cm" : "?", EuclidBoard.Blue);
            e1 = board.Equal(A, M); e2 = board.Equal(M, B); r1 = board.Equal(O, A, 2); r2 = board.Equal(O, B, 2);
            // the broken piece: two chords with a ruler that stands at right angles on each
            P = board.OnRim(rim, "P", 148 + lean); Q = board.OnRim(rim, "Q", 86 + lean); K = board.OnRim(rim, "R", 32 + lean);
            S = board.OnLine(P, Q, "S", 25, EuclidBoard.Red); S.Share = true; board.Slide(S, s); T = board.OnLine(Q, K, "T", 70, EuclidBoard.Green); T.Share = true; board.Slide(T, t, EuclidBoard.Green);
            S1 = board.Pin("", 0, 0); S2 = board.Pin("", 0, 0); T1 = board.Pin("", 0, 0); T2 = board.Pin("", 0, 0); C = board.Pin("C", 0, 0, EuclidBoard.Purple); D = board.Pin("", 0, 0); foreach (var p in new[] { S1, S2, T1, T2, D }) p.Spot.Pixels = 0.01;
            pq = board.Band(EuclidBoard.Blue, P, Q); qr = board.Band(EuclidBoard.Blue, Q, K); ruler1 = board.Band(EuclidBoard.Red, S1, S2); ruler2 = board.Band(EuclidBoard.Green, T1, T2);
            corner1 = board.Angle(S2, S, P, EuclidBoard.Red, () => ""); corner2 = board.Angle(T2, T, Q, EuclidBoard.Green, () => "");
            ps = board.Length(P, S, () => Num(ps.Size, 1)); sq = board.Length(S, Q, () => Num(sq.Size, 1)); qt = board.Length(Q, T, () => Num(qt.Size, 1)); tr = board.Length(T, K, () => Num(tr.Size, 1));
            // the piece in the last question: a chord, and how high the rim is above it
            Top = board.Pin("T", 0, 0, EuclidBoard.Red); high = board.Band(EuclidBoard.Red, M, Top); highs = board.Length(M, Top, () => $"{arc.r - arc.far} cm", EuclidBoard.Red); highs.Other = true;

            Read("Angle `O hat(M) A`", () => view == View.Whole ? (Shows(0) ? Num(angle.Size, 0) + "°" : "?") : view == View.Proof && goal == 1 ? "?" : "90°");
            Read("Parts of the chord", () => view == View.Whole ? (Shows(1) ? $"{Num(am.Size, 1)} and {Num(mb.Size, 1)} cm" : "AM = ?, MB = ?") : view == View.Proof ? (goal == 1 ? "AM = MB" : "AM = ?, MB = ?") : view == View.Piece ? "PM = MQ" : $"PS = {Num(ps.Size, 1)}, QT = {Num(qt.Size, 1)}");
            Formula = () => view == View.Broken ? "Where do the two rulers cross?" : view == View.Proof ? (goal == 0 ? "Given: `OM perp AB`" : "Given: `AM = MB`") : view == View.Piece ? $"`PQ = {2 * arc.half}` cm and `MT = {arc.r - arc.far}` cm" : goal == 0 ? $"Goal: `O hat(M) A = 90°`. Now it is `col({EuclidBoard.OnDarkRed} ; {Num(angle.Size, 0)}°)`" : $"Goal: `AM = MB`. Now: `col({EuclidBoard.OnDarkBlue} ; {Num(am.Size, 1)})` and `col({EuclidBoard.OnDarkBlue} ; {Num(mb.Size, 1)})`";
            Table.Columns = new[] { new Column("Chord AB", "cm", 1), new Column("Angle `O hat(M) A`", "°", 0), new Column("AM", "cm", 1), new Column("MB", "cm", 1), new Column("Goal") };
            New(); goal = 0; Say(); Ask();
        }

        const string Mend = "Only this piece is left. Two rulers stand at right angles on the chords PQ and QR. Slide S and T until the rulers cross at the centre.";
        /// <summary>Is this reading open? 0 is the angle, and 1 is the two lengths.</summary>
        bool Shows(int what) => open || goal == what;
        void Say() => Message = open ? "Compare the readings. Then press New chord." : goal == 0 ? "Goal: make the angle at M 90°. What will AM and MB be then? Guess first, and press Record." : "Goal: make AM and MB equal. How large will the angle at M be then? Guess first, and press Record.";

        /// <summary>A chord that is not a diameter, and M away from its middle.</summary>
        void New()
        {
            do { a.Set(100 + 2 * Random.Next(81)); b.Set(-80 + 2 * Random.Next(81)); } while (Apart < 60 || Apart > 156 || Table.Rows.Any(w => Math.Abs(w[0].Number - Chord) < 1.5));
            m.Set(Random.Next(2) == 0 ? 15 + Random.Next(20) : 66 + Random.Next(20)); goal = Table.Rows.Count % 2; open = false; Say();
        }
        double Apart { get { double d = a.Value - b.Value; return d > 180 ? 360 - d : d; } }
        double Chord => 2 * r * Math.Sin(Apart * Math.PI / 360);

        protected override void Tick(double dt)
        {
            bool whole = view == View.Whole, broken = view == View.Broken, proof = view == View.Proof, piece = view == View.Piece, ends = broken && s.Value == 50 && t.Value == 50 && solved; double k = r / arc.r;
            plate.Visible = !broken || ends; shard.Visible = broken; shard.At = new V3(0, 0, ends ? -0.06 : 0); O.Visible = !broken; rim.Visible = !broken || ends;
            A.Visible = B.Visible = M.Visible = chord.Visible = !broken; string1.Visible = whole || proof; oa.Visible = ob.Visible = proof; angle.Visible = whole || proof; angle2.Visible = proof;
            A.Rim = B.Rim = whole ? rim : null; M.From = whole ? A : null;
            if (proof) { A.To(rim.Rim(208)); B.To(rim.Rim(-28)); M.To(0, A.Y); }
            if (piece) { A.To(-arc.half * k, arc.far * k); B.To(arc.half * k, arc.far * k); M.To(0, arc.far * k); Top.To(0, r); }
            M.Side = piece ? 225 : (double?)null; Top.Side = 90; Top.Spot.Name.Fixed = M.Spot.Name.Fixed = piece; A.Name = piece ? "P" : "A"; B.Name = piece ? "Q" : "B"; Top.Visible = high.Visible = highs.Visible = piece;
            angle.Text = proof ? () => "`hat(M)_1`" : Shows(0) ? (Func<string>)null : () => "?"; angle.Square = proof ? goal == 0 : Shows(0); angle2.Square = angle.Square; angle.Colour = EuclidBoard.Red;
            am.Visible = mb.Visible = whole; e1.Visible = e2.Visible = whole && m.Value == 50 && Shows(1) || proof && goal == 1; r1.Visible = r2.Visible = proof;
            foreach (var p in new[] { P, Q, K, S, T }) p.Visible = broken; foreach (var x in new[] { pq, qr, ruler1, ruler2 }) x.Visible = broken; corner1.Visible = corner2.Visible = broken; foreach (var l in new[] { ps, sq, qt, tr }) l.Visible = broken;
            foreach (var p in board.Pins) if (p.From != null || p.Rim != null) p.Place();
            Stand(S, P, Q, S1, S2); Stand(T, Q, K, T1, T2); var c = EuclidBoard.Meet(S1.At, S2.At, T1.At, T2.At); C.Visible = broken && !double.IsNaN(c.x) && board.Plane.Inside(c.x, c.y); if (C.Visible) C.To(c);
            foreach (var p in new[] { S1, S2, T1, T2, D }) p.Visible = false;
            board.Update();
        }

        /// <summary>The ruler stands at right angles on the chord and points to the inside of the plate.</summary>
        void Stand(EuclidPin at, EuclidPin from, EuclidPin to, EuclidPin near, EuclidPin far)
        {
            double d = EuclidBoard.Length(from.At, to.At), ux = (to.Y - from.Y) / d, uy = -(to.X - from.X) / d; if (ux * at.X + uy * at.Y > 0) { ux = -ux; uy = -uy; }
            double reach = 1.3 * r; while (!board.Plane.Inside(at.X + ux * reach, at.Y + uy * reach) && reach > 0) reach -= 0.05 * r;
            near.To(at.X - ux * r * 0.12, at.Y - uy * r * 0.12); far.To(at.X + ux * reach, at.Y + uy * reach);
        }

        protected override Cell[] Measure()
        {
            if (view != View.Whole) { Message = "Go back to the whole plate first."; return null; }
            if (open) { Message = "This chord is recorded. Press New chord."; return null; }
            if (m.Value != 50) { Message = goal == 0 ? "The angle at M is not 90° yet. Slide M along the chord." : "AM and MB are not equal yet. Slide M along the chord."; return null; }
            if (Table.Rows.Any(w => Math.Abs(w[0].Number - Chord) < 0.35)) { Message = "You have a chord of this length already. Move A or B."; return null; }
            open = true; Message = goal == 0 ? $"You made the angle 90°. Now look at AM and MB: {Num(Chord / 2, 1)} cm and {Num(Chord / 2, 1)} cm." : "You made AM and MB equal. Now look at the angle at M: 90°.";
            return new Cell[] { Chord, 90, Chord / 2, Chord / 2, goal == 0 ? "angle 90°" : "`AM = MB`" };
        }

        // ---- the questions
        bool solved;
        Action Look(View to, string say, Action also = null) => () => { view = to; solved = false; also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture about the chord", Marks = 1, Level = 1, Ask = "Look at your table. O is the centre and M is on the chord AB. Which conjecture fits all your chords?",
                Options = new[] { "If `OM perp AB`, then `AM = MB`. If `AM = MB`, then `OM perp AB`.", "`AM = MB` only when AB is the longest chord.", "If `OM perp AB`, then `OM = AM`.", "`O hat(M) A = 90°` for every place of M on AB." },
                Why = "It works in both directions. The first is a theorem, and the second is its converse. Now you will prove them.",
                Show = Look(View.Whole, "Move A, B and M. When are the two parts of the chord equal?", () => { open = true; m.Set(30); open = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Proof: line from the centre perpendicular to a chord", Marks = 5, Level = 1, Ask = "Given: circle with centre O, and `OM perp AB`. Prove that `AM = MB`. Choose the reasons.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Join OA and OB. Look at `tri OAM` and `tri OBM`. | {R.Construction}", "1. `OA = OB` | [0]", "2. `OM = OM` | [1]", "3. `hat(M)_1 = hat(M)_2 = 90°` | [2]", "`:. tri OAM == tri OBM` | [3]", "`:. AM = MB` | [4]" },
                    All = new[]
                    {
                        new Gap(R.Radii, R.Given, R.Common) { Help = "OA and OB both go from the centre to the circle." }, new Gap(R.Common, R.Radii, R.Given) { Help = "Is OM a side of both triangles?" },
                        new Gap(R.Given, R.StraightLine, R.Congruent) { Help = "Read what is given about OM and AB." }, new Gap(R.RHS, R.SSS, R.SAS, R.AAS) { Help = "You have a right angle, the longest side and one more side." },
                        new Gap(R.Congruent, R.PerpToChord, R.Given) { Help = "You may not use the theorem that you are proving. What do you know about the triangles now?" }
                    }
                },
                Why = $"In an exam you may now use the theorem with the reason \"{R.PerpToChord}\".",
                Show = Look(View.Proof, "OA and OB are drawn. Which sides and angles of the two triangles are equal?", () => goal = 0)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the converse: line from the centre to the midpoint", Marks = 4, Level = 1, Ask = "Given: circle with centre O, and `AM = MB`. Prove that `OM perp AB`. Put the lines in order. Two lines do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"In `tri OAM` and `tri OBM`: `OA = OB` ({R.Radii})", $"`OM = OM` ({R.Common})", $"`AM = MB` ({R.Given})", $"`:. tri OAM == tri OBM` ({R.SSS})", $"`:. hat(M)_1 = hat(M)_2` ({R.Congruent})", $"But `hat(M)_1 + hat(M)_2 = 180°` ({R.StraightLine})", "`:. hat(M)_1 = 90°`, so `OM perp AB`" },
                    Extra = new[] { $"`hat(M)_1 = hat(M)_2 = 90°` ({R.Given})", $"`:. tri OAM == tri OBM` ({R.RHS})" }, Rank = new[] { 0, 1, 1, 2, 3, 4, 5 }
                },
                Why = $"Three pairs of equal sides make the triangles congruent. The reason in an exam is \"{R.ToMidpt}\".",
                Show = Look(View.Proof, "Now AM = MB is given, but not the right angle. You must prove the right angle.", () => goal = 1)
            });
            Questions.Add(new Question
            {
                Concept = "The centre of the broken plate", Marks = 2, Level = 3, Uses = new[] { "s", "t" }, Ask = "Press Show me first. Then slide S and T until C, where the rulers cross, is the centre of the plate. Check your drawing.",
                Check = () => s.Value == 50 && t.Value == 50 ? Verdict.Right() : s.Value == 50 || t.Value == 50 ? Verdict.Wrong("one-midpoint", "One ruler passes through the centre already. Compare the two lengths on the other chord.", 0.5) : Verdict.Wrong("not-midpoints", "Where must a line at right angles to a chord stand, so that it passes through the centre?"),
                Solve = () => { s.Set(50); t.Set(50); }, Why = "Each ruler is at right angles to a chord and passes through its midpoint, so the centre is on both rulers.",
                Show = Look(View.Broken, Mend, () => { s.Set(25); t.Set(70); }), Prove = Look(View.Broken, "The missing pieces are back. C is the centre of the whole plate.", () => { s.Set(50); t.Set(50); solved = true; })
            });
            Questions.Add(new Question
            {
                Concept = "The reason for the ruler", Marks = 1, Level = 1, Ask = "The red ruler is at right angles to PQ and passes through its midpoint. Which reason says that the centre is on this ruler?",
                Options = new[] { R.PerpBisector, R.PerpToChord, R.TanRadius, R.EqualChords }, Why = "Here you don't know the centre yet. The perpendicular bisector of a chord passes through the centre of the circle.",
                Slips = { new Slip { Option = 1, Code = "centre-known", Help = "That reason starts with a line from the centre. Here you still look for the centre." } }
            });
            int h = arc.r - arc.far, c2 = arc.half;
            Questions.Add(new Question
            {
                Concept = "Radius from a small piece", Marks = 3, Level = 3, Unit = "cm", Ask = $"On another broken plate, the chord PQ is {2 * c2} cm long. M is its midpoint, and `MT perp PQ` with `MT = {h}` cm. T is on the rim. Calculate the radius of the plate.",
                Reply = Reply.Exact($"{arc.r}"),
                Slips = { new Slip { Code = "used-whole-chord", Typed = () => new Fraction(4 * c2 * c2 + h * h, 2 * h).ToString(), Help = "M is the midpoint, so use half of the chord in Pythagoras." }, new Slip { Code = "distance-not-radius", Typed = () => $"{arc.far}", Help = "That is OM. The radius is OT, or OP." } },
                Working = () => new[] { $"Let `OP = OT = r`. The centre O is on the line TM ({R.PerpBisector}).", $"`PM = {c2}` and `OM = r - {h}`", $"`r^2 = {c2}^2 + (r - {h})^2` ({R.Pythagoras})", $"`{2 * h}r = {c2 * c2 + h * h}`", $"`r = {arc.r}` cm" },
                Show = Look(View.Piece, "The rim is highest at T. Join O and P on paper, and look for a right-angled triangle."), Prove = Look(View.Piece, $"OM is {arc.far} cm, PM is {c2} cm and OP is {arc.r} cm.")
            });
        }
    }
}
