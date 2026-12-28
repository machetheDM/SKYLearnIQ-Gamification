using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// How high is a baobab? The learner moves a pole of 2 m until its shadow ends where the shadow of the tree ends, at three times
    /// of the day. The triangles of the tree and of the pole are equiangular. 1 unit is 1 m. The other views show cards for the
    /// proof, two triangles for the converse, cards for similar polygons, and a mirror on the ground.
    /// </summary>
    public class SimilarShadows : MathsActivity
    {
        enum View { Field, Proof, Sides, Shapes, Mirror }
        const double Pole = 2, Eye = 1.5; View view; readonly List<double> done = new List<double>();
        double times, tree2, back;                     // the tree is `times` as high as the pole; the second tree, and how far the learner stands from the mirror
        int[] big, small; int partner;                 // the converse: PQ, QR, PR and KL, LM, KM, and which of K, L and M is equal to P
        int[] degrees; bool paired;                    // the angles at K, L and M in whole degrees; true when the picture shows which sides belong together
        EuclidPin R1, K, L; readonly EuclidBand[] sides = new EuclidBand[6]; readonly EuclidLength[] lengths = new EuclidLength[6]; EuclidAngle atK, atL, atP, same;
        bool bySides, fitted;                          // the second proof starts with the sides; true when its picture shows what follows
        readonly EuclidMark[] strokes = new EuclidMark[6]; LabSlider sun, pole, lay; EuclidBoard board; Prop baobab, rod, learner; Shape shade, shade2, glass, paper; EuclidPin A, B, T, D, E, far, C, F, X, Y, M, P, Q; EuclidBand rayA, rayD, treeLine, poleLine, ground, xy, one, two; EuclidPiece card, card2;
        EuclidAngle atT, atB, atE, a1, a2, b1, b2, c1, c2, m1, m2, foot; EuclidLength high, high2, eye, from, to; readonly EuclidPin[][] corners = new EuclidPin[4][]; readonly EuclidBand[] frames = new EuclidBand[4]; readonly EuclidPiece[] cards = new EuclidPiece[4]; readonly Name[] names = new Name[4];

        public override string Id => "similar-shadows";
        public override string Title => "The shadow of the baobab";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the height of a tree that you can't climb, with a pole, two shadows and similar triangles.";
        public override string[] Method => new[]
        {
            "A baobab AB stands in the veld in Limpopo. You have a pole DE that is 2 m long, and the sun shines.",
            "Move the pole until its shadow ends at T, where the shadow of the tree ends.",
            "Record the two shadows. Then wait: move the sun, and do it again. You need three times of the day.",
            "Compare the tree's shadow with the pole's shadow in every row. What stays the same?",
            "Use it to calculate the height of the tree. Then prove why it works."
        };
        public override string Model => "The ground is flat, and the tree and the pole stand straight up. The rays of the sun are parallel, because the sun is so far away. Real shadows have a soft edge.";
        public override string[] DataSheet => new[] { "`tri ABC ||| tri DEF` means that `hat(A) = hat(D)`, `hat(B) = hat(E)`, `hat(C) = hat(F)` and `AB/DE = BC/EF = AC/DF`.", "The order of the letters shows which sides belong together.", "The pole is 2 m long." };

        protected override void Build()
        {
            Scene.Room = "EuclidVeld"; baobab = Scene.Add("EuclidBaobab"); rod = Scene.Add("EuclidPole"); learner = Scene.Add("EuclidLearner"); baobab["Trunk"].Scale = baobab["Leaves"].Scale = new V3(1, 1, 0.2); shade = Scene.Shape("4B3B1E", 0.5, true); shade2 = Scene.Shape("4B3B1E", 0.6, true); glass = Scene.Shape("7DD3FC", 1, true); paper = Scene.Shape("FBF7EC", 1, true);
            Choose(); board = new EuclidBoard(Scene, -2.9, 12.6, -1.5, 8.9) { Top = 62, Bottom = 58 };
            sun = Slider("sun", "Wait: move the sun", 1.2, 3.2, 0.2, 2, "", () => { if (view == View.Field) Message = Task; }); sun.Format = v => Num(Math.Atan2(Pole, v) * 180 / Math.PI, 0) + "° high"; sun.Visible = () => view == View.Field;
            pole = Slider("pole", "Move the pole", 0.4, 9.2, 0.1, 0.8, "m", () => { if (view == View.Field) Message = Task; }); pole.Format = v => Num(v, 1) + " m from the tree"; pole.Visible = () => view == View.Field;
            lay = Slider("lay", "Slide the small card", 0, 100, 5, 0, "%"); lay.Visible = () => view == View.Proof;
            Button("back", "Back to the baobab", () => { view = View.Field; Message = Task; }, true).Visible = () => view != View.Field;

            A = board.Pin("A", 0, 7); B = board.Pin("B", 0, 0); T = board.Pin("T", 5, 0); far = board.Pin("", 12, 0); E = board.OnLine(B, far, "E", 1); D = board.Pin("D", 1, 2); board.Slide(E, pole); C = board.Pin("C", 0, 0); F = board.Pin("F", 0, 0); X = board.Pin("X", 0, 0); Y = board.Pin("Y", 0, 0); M = board.Pin("M", 0, 0); P = board.Pin("P", 0, 0); Q = board.Pin("Q", 0, 0); far.Visible = false;
            card = board.Piece("BFDBFE", A, B, C); card.Thick = 0.004; card2 = board.Piece("FDBA74", D, E, F); card2.Thick = 0.05; card2.Alpha = 0.85; card2.Lift = 0.02;
            ground = board.Band("5B4A2A", B, far); ground.Line.Pixels = 2; treeLine = board.Band(EuclidBoard.Blue, A, B); poleLine = board.Band(EuclidBoard.Red, D, E); rayA = board.Band("D97706", A, T); rayD = board.Band("D97706", D, F); rayA.Line.Pixels = rayD.Line.Pixels = 3;
            one = board.Band(EuclidBoard.Blue, A, B, C, A); two = board.Band(EuclidBoard.Red, D, E, F, D); xy = board.Dashed(EuclidBoard.Purple, X, Y);
            atT = board.Angle(A, T, B, EuclidBoard.Amber, () => ""); atB = board.Angle(A, B, T, EuclidBoard.Blue, () => ""); atE = board.Angle(D, E, F, EuclidBoard.Red, () => ""); atT.Reach = 30;
            a1 = board.Angle(B, A, C, EuclidBoard.Amber, () => ""); a2 = board.Angle(E, D, F, EuclidBoard.Amber, () => ""); b1 = board.Angle(A, B, C, EuclidBoard.Green, () => ""); b2 = board.Angle(D, E, F, EuclidBoard.Green, () => ""); c1 = board.Angle(A, C, B, EuclidBoard.Pink, () => ""); c2 = board.Angle(D, F, E, EuclidBoard.Pink, () => ""); b1.Arcs = b2.Arcs = 2; c1.Arcs = c2.Arcs = 3;
            m1 = board.Angle(A, M, B, EuclidBoard.Amber, () => ""); m2 = board.Angle(P, M, Q, EuclidBoard.Amber, () => ""); foot = board.Angle(P, Q, M, EuclidBoard.Red, () => "");
            high = board.Length(A, B, () => "? m", EuclidBoard.Blue); high.Other = true; high2 = board.Length(D, E, () => "2 m", EuclidBoard.Red); high2.Other = true; eye = board.Length(P, Q, () => "1,5 m", EuclidBoard.Red); from = board.Length(B, M, () => Num(Away, 1) + " m", EuclidBoard.Ink); to = board.Length(M, Q, () => Num(back, 1) + " m", EuclidBoard.Ink); from.Other = to.Other = true;
            R1 = board.Pin("R", 0, 0); K = board.Pin($"`hat(K) = {degrees[0]}°`", 0, 0); L = board.Pin($"`hat(L) = {degrees[1]}°`", 0, 0); var ends = new[] { (P, Q), (Q, R1), (P, R1), (K, L), (L, M), (K, M) };
            for (int i = 0; i < 6; i++) { int v = i < 3 ? big[i] : small[i - 3]; sides[i] = board.Band(EuclidBoard.Ink, ends[i].Item1, ends[i].Item2); lengths[i] = board.Length(ends[i].Item1, ends[i].Item2, () => $"{v}"); }
            atK = board.Angle(L, K, M, EuclidBoard.Grey, () => ""); atL = board.Angle(K, L, M, EuclidBoard.Grey, () => ""); atP = board.Angle(Q, P, R1, EuclidBoard.Purple, () => ""); same = board.Angle(L, K, M, EuclidBoard.Purple, () => ""); if (partner == 1) (same.V, same.A) = (L, K); if (partner == 2) (same.V, same.C) = (M, K);
            var pairs = new[] { (A, X), (D, E), (A, Y), (D, F), (X, Y), (E, F) }; for (int i = 0; i < 6; i++) strokes[i] = board.Equal(pairs[i].Item1, pairs[i].Item2, i / 2 + 1);
            Shapes();

            Read("Shadow of the pole", () => view == View.Field ? Num(sun.Value, 1) + " m" : "?"); Read("Shadow of the tree", () => view == View.Field ? Num(Long, 1) + " m" : "?");
            Formula = () => view == View.Field ? (Fits ? $"`tri ABT ||| tri DET`, `BT/ET = {Num(times, 1)}`" : "Bring the two ends together") : view == View.Mirror ? "`tri ABM ||| tri PQM`" : view == View.Sides ? "Compare the sides, from short to long" : view == View.Shapes ? "Compare each card with the square" : bySides ? "Prove: `tri ABC ||| tri DEF`" : "Prove: `AB/DE = AC/DF = BC/EF`";
            Table.Columns = new[] { new Column("`hat(T)`", "°", 0), new Column("ET", "m", 1), new Column("BT", "m", 1), new Column("`BT/ET`") };
            Message = Task; Ask();
        }

        void Choose()
        {
            times = new[] { 2.5, 3, 3.5 }[Random.Next(3)]; do { tree2 = 0.5 * Random.Next(9, 16); back = 0.1 * Random.Next(8, 21); } while (tree2 == times * Pole || Math.Abs(Away * 10 - Math.Round(Away * 10)) > 1e-9 || Away < 2.5 || Away + back > 11.4 || Away == back);
            // in each of these triangles the three rounded angles add up to 180°, and they differ by at least 9°
            var sets = new[] { new[] { 4, 5, 6 }, new[] { 4, 6, 8 }, new[] { 3, 5, 6 }, new[] { 4, 6, 7 }, new[] { 4, 7, 8 }, new[] { 5, 7, 8 }, new[] { 5, 8, 9 }, new[] { 6, 7, 9 }, new[] { 6, 9, 10 }, new[] { 7, 9, 10 } }; var set = sets[Random.Next(sets.Length)].OrderBy(_ => Random.Next()).ToArray();
            int up = Random.Next(2) == 0 ? 3 : 2; big = set.Select(s => up * s).ToArray(); do small = set.OrderBy(_ => Random.Next()).ToArray(); while (small.SequenceEqual(set));
            // big is PQ, QR, PR. The angle at P lies opposite QR. small is KL, LM, KM, and its angles at M, K and L lie opposite them.
            partner = new[] { 2, 0, 1 }[Array.IndexOf(small, set[1])];
            int Degrees(double opposite, double u, double v) => (int)Math.Round(Math.Acos((u * u + v * v - opposite * opposite) / (2 * u * v)) * 180 / Math.PI);
            degrees = new[] { Degrees(small[1], small[0], small[2]), Degrees(small[2], small[0], small[1]), Degrees(small[0], small[1], small[2]) };
        }
        /// <summary>The shadow of the tree.</summary>
        double Long => times * sun.Value;
        /// <summary>From the second tree to the mirror.</summary>
        double Away => tree2 / Eye * back;
        bool Fits => Math.Abs(pole.Value + sun.Value - Long) < 1e-6;
        string Task => done.Contains(sun.Value) ? (done.Count < 3 ? "This time of the day is in your table. Move the sun." : "Look at the last column. What stays the same? Go to the questions.") : Fits ? "The two shadows end at the same place T. Record them." : pole.Value + sun.Value < Long ? "The pole stands too close to the tree. Its shadow ends before T." : "The pole stands too far from the tree. Its shadow ends after T.";

        protected override Cell[] Measure()
        {
            if (view != View.Field) { Message = "Go back to the baobab first."; return null; }
            if (done.Contains(sun.Value) || !Fits) { Message = done.Contains(sun.Value) ? Task : "Record when both shadows end at T. " + Task; return null; }
            done.Add(sun.Value); Message = done.Count < 3 ? "Recorded. Now move the sun, and bring the ends together again." : Task; return new Cell[] { Math.Atan2(Pole, sun.Value) * 180 / Math.PI, sun.Value, Long, Long / sun.Value };
        }

        // ---- the pictures
        /// <summary>A square and three other cards: 0 is the square, 1 a rectangle, 2 a rhombus, 3 a larger square.</summary>
        void Shapes()
        {
            double c = Math.Cos(Math.PI / 3), s = Math.Sin(Math.PI / 3); (double, double)[] Box(double x, double y, double w, double h) => new[] { (x, y), (x + w, y), (x + w, y + h), (x, y + h) };
            var at = new[] { Box(3.6, 5.4, 2.4, 2.4), Box(-2.3, 0.7, 4.2, 2.4), new[] { (2.9, 0.7), (5.3, 0.7), (5.3 + 2.4 * c, 0.7 + 2.4 * s), (2.9 + 2.4 * c, 0.7 + 2.4 * s) }, Box(7.8, 0.7, 3.7, 3.7) }; string[] of = { "BFDBFE", "FDE68A", "FECACA", "BBF7D0" }, called = { "square", "rectangle", "rhombus", "larger square" };
            for (int i = 0; i < 4; i++) { corners[i] = at[i].Select(p => { var q = board.Pin("", p.Item1, p.Item2); q.Visible = false; return q; }).ToArray(); cards[i] = board.Piece(of[i], corners[i]); cards[i].Thick = 0.06; frames[i] = board.Band(EuclidBoard.Ink, corners[i].Append(corners[i][0]).ToArray()); frames[i].Line.Pixels = 2; names[i] = board.Plane.Name(called[i], (at[i][0].Item1 + at[i][1].Item1) / 2, at[i][0].Item2 - 0.5, 90); names[i].Middle = true; names[i].Sign.Card = false; }
        }

        /// <summary>The two triangles of the converse. Each stands on its longest side, or hangs from it, and has its own scale.</summary>
        void Triangles()
        {
            void Place(EuclidPin[] pins, int[] s, double x, double y, double wide, bool up)
            {   // s holds the sides 01, 12 and 02. Turn the names until the longest side lies between u and v.
                int most = Array.IndexOf(s, s.Max()); var (u, v, w, uw, vw) = most == 0 ? (pins[0], pins[1], pins[2], s[2], s[1]) : most == 1 ? (pins[1], pins[2], pins[0], s[0], s[2]) : (pins[0], pins[2], pins[1], s[0], s[1]);
                double uv = s[most], k = wide / uv, along = (uw * uw + uv * uv - vw * vw) / (2 * uv), high3 = Math.Sqrt(uw * uw - along * along); u.To(x, y); v.To(x + wide, y); w.To(x + along * k, y + (up ? 1 : -1) * high3 * k); u.Side = up ? 220 : 110; v.Side = up ? 320 : 70; w.Side = up ? 90 : 270;
                foreach (var p in pins) p.Visible = true;
            }
            Place(new[] { P, Q, R1 }, big, -2.1, 1.4, 7.4, true); Place(new[] { K, L, M }, small, 6.5, 6.5, 5.1, false); string[] pair = { EuclidBoard.Green, EuclidBoard.Blue, EuclidBoard.Red };
            for (int i = 0; i < 6; i++)
            {
                var of = i < 3 ? big : small; string colour = paired ? pair[of.Count(v => v < of[i % 3])] : EuclidBoard.Ink; sides[i].Colour = colour; var (a, b, c) = i < 3 ? (P, Q, R1) : (K, L, M); var third = i % 3 == 0 ? c : i % 3 == 1 ? a : b; var l = lengths[i];
                l.Other = (l.B.X - l.A.X) * (third.Y - l.A.Y) - (l.B.Y - l.A.Y) * (third.X - l.A.X) > 0;
            }
        }

        /// <summary>A shadow on the ground, from the foot to the tip. The crown of the tree makes it wider at the end.</summary>
        static void Shade(Shape s, double from, double to, double trunk, double crown)
        {
            var at = new List<V3>(); int n = 24; double Half(double t) => t < 0.5 ? trunk : trunk + (crown - trunk) * Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - 0.78) / 0.28, 2)));
            for (int i = 0; i <= n; i++) at.Add(new V3(from + (to - from) * i / n, 0.015, 0.3 - Half((double)i / n) * (i == n ? 0.15 : 1))); for (int i = n; i >= 0; i--) at.Add(new V3(from + (to - from) * i / n, 0.015, 0.3 + Half((double)i / n) * (i == n ? 0.15 : 1))); s.Fill(at, V3.Up);
        }

        string drawn = "";
        protected override void Tick(double dt)
        {
            bool field = view == View.Field, proof = view == View.Proof, shapes = view == View.Shapes, mirror = view == View.Mirror, two3 = view == View.Sides; double tall = mirror ? tree2 : times * Pole;
            foreach (var p in new[] { T, D, E, C, F, X, Y, M, P, Q, R1, K, L }) p.Visible = false; A.Visible = B.Visible = field || proof || mirror; far.To(12.4, 0);
            baobab.Visible = rod.Visible = shade.Visible = shade2.Visible = learner.Visible = glass.Visible = false; paper.Visible = proof || shapes || two3; card.Visible = card2.Visible = one.Visible = two.Visible = xy.Visible = proof; ground.Visible = field || mirror; treeLine.Visible = field || mirror; poleLine.Visible = rayD.Visible = field; rayA.Visible = field;
            atT.Visible = atB.Visible = atE.Visible = field; a1.Visible = a2.Visible = b1.Visible = b2.Visible = c1.Visible = c2.Visible = proof && (!bySides || fitted); m1.Visible = m2.Visible = foot.Visible = mirror; high.Visible = field || mirror; high2.Visible = field; eye.Visible = from.Visible = to.Visible = mirror; for (int i = 0; i < 4; i++) { cards[i].Visible = frames[i].Visible = names[i].Visible = shapes; }
            for (int i = 0; i < 6; i++) sides[i].Visible = lengths[i].Visible = two3; atK.Visible = atL.Visible = two3; atP.Visible = same.Visible = two3 && paired; if (two3) Triangles();
            E.Slider = field ? pole : null; E.From = field ? B : null;
            if (field)
            {
                T.Visible = D.Visible = E.Visible = true; B.To(0, 0); A.To(0, tall); T.To(Long, 0); E.Place(); D.To(E.X, Pole); F.To(E.X + sun.Value, 0); rayA.Before = 1.3; rayD.Before = Fits ? 0 : 0.8; rayD.Visible = !Fits; atE.C = F; string now = Fits ? "059669" : "D97706"; rayA.Colour = now; T.Side = 270; B.Side = 250; E.Side = 250; D.Side = 60; A.Side = 40;
                if (drawn != $"{Long} {E.X}") { drawn = $"{Long} {E.X}"; Shade(shade, 0, Long, 0.2 * tall / 7, 0.75 * tall / 7); Shade(shade2, E.X, F.X, 0.07, 0.07); }
                shade.Visible = shade2.Visible = rod.Visible = true; rod.At = new V3(E.X, 0, 0.12);
            }
            if (mirror) { M.Visible = P.Visible = Q.Visible = true; B.To(0, 0); A.To(0, tall); M.To(Away, 0); Q.To(Away + back, 0); P.To(Q.X, Eye); A.Side = 40; B.Side = 250; M.Side = 270; Q.Side = 290; P.Side = 60; rayA.Visible = true; rayA.Before = 0; rayA.Colour = "D97706"; learner.Visible = glass.Visible = true; learner.At = new V3(Q.X + 0.14, 0, 0.3); if (drawn != "mirror") { drawn = "mirror"; glass.Boxes(new[] { (new V3(M.X - 0.35, 0, -0.1), new V3(M.X + 0.35, 0.05, 0.7)) }); } }
            rayA.Pins = mirror ? new[] { A, M, P } : new[] { A, T };
            if (proof)
            {
                C.Visible = F.Visible = D.Visible = E.Visible = X.Visible = Y.Visible = true; const double k = 0.52; double t = lay.Value / 100; A.To(2.2, 7.3); B.To(-2.1, 0.5); C.To(6.9, 0.5); double dx = (1 - t) * 6.6, dy = (1 - t) * -0.9; D.To(A.X + dx, A.Y + dy); E.To(A.X + (B.X - A.X) * k + dx, A.Y + (B.Y - A.Y) * k + dy); F.To(A.X + (C.X - A.X) * k + dx, A.Y + (C.Y - A.Y) * k + dy);
                X.To(A.X + (B.X - A.X) * k, A.Y + (B.Y - A.Y) * k); Y.To(A.X + (C.X - A.X) * k, A.Y + (C.Y - A.Y) * k); D.Visible = E.Visible = F.Visible = t < 0.95; A.Side = 90; B.Side = 230; C.Side = 310; D.Side = 90; E.Side = 230; F.Side = 310; X.Side = 160; Y.Side = 20; a1.Visible &= t < 0.95;
            }
            for (int i = 0; i < 6; i++) strokes[i].Visible = proof && bySides && (i < 4 || fitted) && (i % 2 == 0 || lay.Value < 95);
            if (baobab.Visible = field || mirror)
            {   // the crown has a depth, so the tree stands a little behind the plane. It is enlarged so that it still looks as high as AB
                double z = 0.55, by = 1 + z / (Scene.SeenHigh / Math.Tan(16 * Math.PI / 180)); baobab.Scale = tall / 10 * by; baobab.At = new V3(Scene.Target.X * (1 - by), Scene.Target.Y * (1 - by), z);
            }
            board.Update(); paper.Fill(new[] { new V3(-2.8, -0.75, 0.05), new V3(12.4, -0.75, 0.05), new V3(12.4, 8.7, 0.05), new V3(-2.8, 8.7, 0.05) }, board.Plane.Face);
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; also?.Invoke(); Message = say; };
        /// <summary>A row of the table for the working. With a shadow of 2 m, as long as the pole, a mistake would give the right height.</summary>
        double Row => done.Concat(new[] { 1.6 }).First(v => v != Pole);
        static string Side(string name, int v) => $"`{name} = {v}`";

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture about the shadows", Marks = 1, Level = 1, Ask = "Look at your table. The shadows became longer or shorter. What stayed the same all day?",
                Options = new[] { "The ratio `BT/ET`", "The difference `BT - ET`", "The angle at T", "The length ET" }, Why = "The two triangles have the same angles at every moment. Their sides stay in the same ratio, and that is also the ratio of the heights."
            });
            double height = times * Pole;
            Questions.Add(new Question
            {
                Concept = "Height from similar triangles", Marks = 2, Level = 1, Unit = "m", Ask = "`tri ABT ||| tri DET`, and the pole DE is 2 m long. Use a row of your table to calculate AB, the height of the baobab.",
                Reply = Reply.Exact(Num(height)), Slips = { new Slip { Code = "same-difference", Typed = () => Num(2 + Row * (times - 1), 4), Help = "The sides are in the same ratio. They don't have the same difference." }, new Slip { Code = "ratio-only", Typed = () => Num(times), Help = "That is the ratio. The tree is so many times as high as the pole." } },
                Working = () => { double p = Row; return new[] { $"`AB/DE = BT/ET` ({R.Similar})", $"`AB/2 = {Num(p * times, 1)}/{Num(p, 1)} = {Num(times, 1)}`", $"`AB = {Num(height)}` m" }; },
                Show = Look(View.Field, "AB and DE belong together. BT and ET belong together.", () => pole.Set(Long - sun.Value))
            });
            Questions.Add(new Question
            {
                Concept = "Proof: equiangular triangles are similar", Marks = 3, Level = 1, Uses = new[] { "lay" }, Ask = "In `tri ABC` and `tri DEF`, `hat(A) = hat(D)`, `hat(B) = hat(E)` and `hat(C) = hat(F)`. Prove that `AB/DE = AC/DF = BC/EF`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Mark X on AB with `AX = DE`, and Y on AC with `AY = DF`. Join XY. | {R.Construction}", "`tri AXY == tri DEF` | [0]", $"`:. A hat(X) Y = hat(E)` | {R.Congruent}", "`:. A hat(X) Y = hat(B)` | `hat(E) = hat(B)` (given)", "`:. XY || BC` | [1]",
                        "`:. AB/AX = AC/AY` | [2]", "`:. AB/DE = AC/DF` | `AX = DE`, `AY = DF`", "In the same way, from the corner B: `AB/DE = BC/EF` |"
                    },
                    All = new[]
                    {
                        new Gap(R.SAS, R.SSS, R.AAS) { Help = "You know two sides, AX and AY. What do you know about the angle between them?" },
                        new Gap(R.CorrespEqual, R.AltEqual, R.CoIntSupp) { Help = "The angles at X and B are both below A on the line AB, on the same side of XY and BC." },
                        new Gap(R.PropLine, R.ConverseProp, R.Midpt) { Help = "Now you know that XY and BC are parallel. What do parallel lines do to the two sides?" }
                    }
                },
                Why = $"The reason in an exam is \"{R.Similar}\", or \"{R.Equiangular}\".",
                Show = Look(View.Proof, "Slide the small card onto the large one. Where do E and F land?", () => { bySides = false; lay.Value = 0; }), Prove = Look(View.Proof, "DEF fits on AXY, and XY is parallel to BC.", () => { bySides = false; lay.Value = 100; })
            });
            Questions.Add(new Question
            {
                Concept = "Proof: triangles with sides in proportion are similar", Marks = 3, Level = 3, Uses = new[] { "lay" }, Ask = "Now the other way round: you know the sides, and not the angles. In `tri ABC` and `tri DEF`, `AB/DE = AC/DF = BC/EF`. Prove that `tri ABC ||| tri DEF`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Mark X on AB with `AX = DE`, and Y on AC with `AY = DF`. Join XY. | {R.Construction}", "`:. AB/AX = AC/AY` | given; `AX = DE`, `AY = DF`", "`:. XY || BC` | [0]", $"`:. A hat(X) Y = hat(B)` and `A hat(Y) X = hat(C)` | {R.CorrespEqual}",
                        $"`:. tri ABC ||| tri AXY` | {R.Equiangular}", $"`:. AB/AX = BC/XY` | {R.Similar}", "But `AB/DE = BC/EF` and `AX = DE`, `:. XY =` [1] |", "`:. tri AXY == tri DEF` | [2]",
                        $"`:.` the angles of DEF are equal to those of AXY | {R.Congruent}", $"`:. tri ABC ||| tri DEF` | {R.Equiangular}", "In an exam, you know the sides: `AB/DE = AC/DF = BC/EF`, `:. tri ABC ||| tri DEF` | [3]"
                    },
                    All = new[]
                    {
                        new Gap(R.ConverseProp, R.PropLine, R.Midpt) { Help = "Here the ratios come first, and the parallel lines follow from them." }, new Gap("`EF`", "`DE`", "`BC`") { Help = "`BC/XY` and `BC/EF` are both equal to `AB/DE`. What does this say about XY?" },
                        new Gap(R.SSS, R.SAS, R.AAS) { Help = "What do you know about these two triangles by now: sides, or angles?" },
                        new Gap(R.SidesInProp, R.Equiangular, R.SSS) { Help = "You proved this theorem above. It starts with the ratios of the sides, not with the angles. And the triangles are not congruent." }
                    }
                },
                Why = $"This is the converse of the first proof. You don't have to know this proof for the exam, but you may use the fact with the reason \"{R.SidesInProp}\".",
                Show = Look(View.Proof, "Sides with the same marks are equal. Nobody told you anything about the angles. Slide the small card, and look at EF and XY.", () => { bySides = true; fitted = false; lay.Value = 0; }), Prove = Look(View.Proof, "All three sides of DEF are equal to those of AXY. So the angles are equal too, and AXY has the angles of ABC.", () => { bySides = fitted = true; lay.Value = 0; })
            });
            string[] angles = { "`hat(K)`", "`hat(L)`", "`hat(M)`" }; int times3 = big.Max() / small.Max(); var bigIn = big.OrderBy(v => v).ToArray(); var smallIn = small.OrderBy(v => v).ToArray(); string proportion = $"`{bigIn[0]}/{smallIn[0]} = {bigIn[1]}/{smallIn[1]} = {bigIn[2]}/{smallIn[2]} = {times3}`";
            Slip Wrong(int i) => new Slip { Code = "wrong-partner", Typed = () => $"{degrees[(partner + i) % 3]}", Help = "The equal angles lie opposite the sides that belong together. Which side lies opposite P? Which side of KLM belongs to it?" };
            Questions.Add(new Question
            {
                Concept = "Converse: sides in proportion", Marks = 2, Level = 3, Unit = "°", Ask = $"In `tri PQR`, {Side("PQ", big[0])}, {Side("QR", big[1])} and {Side("PR", big[2])}. In `tri KLM`, {Side("KL", small[0])}, {Side("LM", small[1])} and {Side("KM", small[2])}. `hat(K) = {degrees[0]}°` and `hat(L) = {degrees[1]}°`, to the nearest degree. Compare the sides, and determine the size of `hat(P)` without the cosine rule.",
                Reply = Reply.Exact($"{degrees[partner]}"), Slips = { Wrong(1), Wrong(2) },
                Working = () => new[] { $"{proportion}, `:. ` the triangles are similar ({R.SidesInProp})", $"P is opposite QR, and `{big[1]}/{big[1] / times3} = {times3}`. The angle opposite the side of {big[1] / times3} is {angles[partner]}, so `hat(P) =` {angles[partner]}", partner == 2 ? $"`hat(P) = 180° - {degrees[0]}° - {degrees[1]}° = {degrees[2]}°` ({R.AngleSum})" : $"`hat(P) = {degrees[partner]}°`" },
                Why = "This is the converse: when the sides of two triangles are in proportion, their angles are equal, and the triangles are similar.",
                Show = Look(View.Sides, "Write the sides of each triangle from short to long. Then divide. The two drawings have different scales.", () => paired = false), Prove = Look(View.Sides, "Sides with the same colour belong together. The purple angles are opposite the sides that belong together.", () => paired = true)
            });
            Gap YesNo(bool yes, string help) => new Gap(yes ? "yes" : "no", yes ? "no" : "yes") { Help = help };
            Questions.Add(new Question
            {
                Concept = "Similar polygons", Marks = 2, Level = 2, Ask = "Polygons are similar when BOTH are true: their angles are equal, and their sides are in proportion. Compare each card with the square.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Card", "Angles equal?", "Sides in proportion?", "Similar?" }, Rows = new[] { "Rectangle | [0] | [1] | no", "Rhombus | [2] | [3] | no", "Larger square | yes | yes | yes" },
                    All = new[] { YesNo(true, "How large are the angles of a rectangle and of a square?"), YesNo(false, "Divide the long side of the rectangle by the side of the square. Then do it with the short side."), YesNo(false, "Look at the corners of the rhombus. Are they 90°?"), YesNo(true, "All four sides of a rhombus are equal, and so are the sides of a square.") }
                },
                Why = "For triangles one condition is enough, because it forces the other one. For other polygons you must check both.",
                Show = Look(View.Shapes, "Compare the corners first, and then the sides.")
            });
            Questions.Add(new Question
            {
                Concept = "A mirror and similar triangles", Marks = 3, Level = 3, Unit = "m", Ask = $"Lerato measures another tree AB without using shadows. A mirror M lies on the ground, {Num(Away, 1)} m from the tree. Lerato walks back {Num(back, 1)} m from the mirror to Q, and sees the top of the tree in it. `PQ = 1,5` m is the height of Lerato's eyes, and `A hat(M) B = P hat(M) Q`. Calculate AB.",
                Reply = Reply.Exact(Num(tree2)), Slips = { new Slip { Code = "ratio-upside-down", Typed = () => Fixed(Eye * back / Away, 2), Help = "AB belongs to BM, and PQ belongs to QM. The tree is higher than the learner." }, new Slip { Code = "whole-distance", Typed = () => new Fraction((long)Math.Round(15 * (Away + back)), (long)Math.Round(10 * back)).ToString(), Help = "The triangle of the tree ends at the mirror. Use BM, not BQ." } },
                Working = () => new[] { "`hat(B) = hat(Q) = 90°` and `A hat(M) B = P hat(M) Q`, so `tri ABM ||| tri PQM`.", $"`AB/PQ = BM/QM` ({R.Similar})", $"`AB/(1,5) = {Num(Away, 1)}/{Num(back, 1)}`", $"`AB = {Num(tree2)}` m" },
                Show = Look(View.Mirror, "Which two triangles have the same angles? Look at the mirror and at the ground.")
            });
        }
    }
}
