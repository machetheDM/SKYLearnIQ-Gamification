using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Water stands in a round pipe under a road. The surface is a chord, and M is its midpoint: the proof, OM, the depth, and how far the
    /// water rises when it passes the centre. Then a second pipe, with a smaller one inside it on the diameter OB. 1 unit of the board is 1 cm.
    /// </summary>
    public class PipeUnderRoad : MathsProblem
    {
        enum View { Low, Rise, Second }
        const string Water = "9CCBEE", Top = "C7E3F7";
        int r, half, far, half2, far2;                         // the inside radius; half of AB and OM; half of CD and ON
        int big, ok, kb2;                                      // the second pipe: its radius OB, OK, and the square of KB
        View view; bool join; double k;                        // join: OA and OB are drawn for the proof. k: 1 cm on the board in the scene
        LabSlider depth; EuclidBoard board; EuclidCircle small; Shape water, surface, hollow; Question proof, om, deep, rise, corner, radius;
        EuclidPin O, A, B, M, C, D, N, K, T, high; EuclidBand ab, ab2, cd, toM, toN, toK, oa, ob, down; EuclidAngle atM, atM2, atK; EuclidLength omL, onL, obL, okL, deepL; readonly EuclidMark[] marks = new EuclidMark[4];

        public override string Id => "exam-euclid-chord-lengths";
        public override string Title => "Water in a round pipe";
        public override string Topic => MathsTopic.Euclid;
        public override string Aim => "Find out how deep the water in a round pipe is, and how far it rises, when you can measure only the width of its surface.";
        public override string[] Problem => new[]
        {
            $"A round pipe carries rainwater under a road in Umlazi. The scene shows a cut straight through it. O is the centre of the circle, and the inside radius is {r} cm.",
            $"Some water stands in the pipe. Its surface is the chord AB, with `AB = {2 * half}` cm. M is the midpoint of AB. T is the lowest point of the circle, and OMT is a straight line.",
            "Another pipe has a smaller pipe inside it. The radius OB of the large circle is a diameter of the small circle. The water surface AB in the large pipe cuts the small circle at K. You need this pipe for questions 1.5 and 1.6."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P2, question 8", "NSC November 2022 P2, question 9" };
        public override string Model => "The water stands still, so its surface is a straight line in the cut. The water in a real pipe flows, and the wall of the smaller pipe has a thickness.";
        public override string[] DataSheet => new[] { "A chord joins two points on the circle.", "`O hat(M) B` is the angle at M between MO and MB.", "Give a reason for every statement about the diagram." };

        protected override void Build()
        {
            Choose(); Scene.Room = "EuclidExamRoadCut"; k = 5.0 / r; board = new EuclidBoard(Scene, -5.9 / k, 5.9 / k, -5.8 / k, 5.6 / k, k) { Bottom = 58 };
            water = Scene.Shape(Water); surface = Scene.Shape(Top); hollow = Scene.Shape("E8ECEF", 1, true); board.Circle(EuclidBoard.Ink, 0, 0, r); small = board.Circle(EuclidBoard.Purple, 0, 0, r / 2.0);
            depth = Slider("depth", "Let the water rise or fall", Math.Ceiling(0.1 * r), Math.Floor(1.9 * r), 1, r - far, "cm", () => { if (view != View.Second) Message = Task; }); depth.Format = v => $"{(view == View.Rise ? "CD" : "AB")} = {Num(2 * Half(v), 1).Replace("-", "−")} cm wide"; depth.Visible = () => view != View.Second;
            Button("back", "Back to the first pipe", () => { To(View.Low); depth.Value = r - far; Message = Task; }, true).Visible = () => view != View.Low;

            O = board.Pin("O", 0, 0); T = board.Pin("T", 0, -r); high = board.Pin("", 0, r); high.Visible = false; high.Spot.Pixels = 0.01; A = board.Pin("A", 0, 0); B = board.Pin("B", 0, 0); C = board.Pin("C", 0, 0); D = board.Pin("D", 0, 0); K = board.Pin("K", 0, 0, EuclidBoard.Purple);
            M = board.OnLine(T, high, "M", r - far, EuclidBoard.Red); N = board.OnLine(T, high, "N", r + far2, EuclidBoard.Green); board.Slide(M, depth); board.Slide(N, depth, EuclidBoard.Green);
            ab = board.Band(EuclidBoard.Blue, A, B); ab2 = board.Dashed(EuclidBoard.Blue, A, B); cd = board.Band(EuclidBoard.Blue, C, D); down = board.Dashed(EuclidBoard.Grey, M, T); toM = board.Band(EuclidBoard.Red, O, M); toN = board.Band(EuclidBoard.Green, O, N); toK = board.Band(EuclidBoard.Red, O, K); oa = board.Dashed(EuclidBoard.Ink, O, A); ob = board.Band(EuclidBoard.Ink, O, B); ob.Line.Pixels = 3;
            atM = board.Angle(O, M, B, EuclidBoard.Red, () => proof.Closed ? "" : "?"); atM2 = board.Angle(O, M, A, EuclidBoard.Green, () => "?"); atK = board.Angle(O, K, B, EuclidBoard.Purple, () => corner.Closed ? "" : "?");
            omL = board.Length(O, M, () => Known(om) ? $"{Num(omL.Size, 1)} cm" : "?", EuclidBoard.Red); onL = board.Length(O, N, () => rise.Closed ? $"{Num(onL.Size, 1)} cm" : "?", EuclidBoard.Green); obL = board.Length(O, B, () => view == View.Second ? (radius.Closed ? $"{big} cm" : "?") : $"{r} cm"); okL = board.Length(O, K, () => $"{ok} cm", EuclidBoard.Red); deepL = board.Length(M, T, () => Known(deep) ? $"{Num(depth.Value)} cm" : "?", EuclidBoard.Grey); omL.Other = okL.Other = deepL.Other = true;
            marks[0] = board.Equal(A, M); marks[1] = board.Equal(M, B); marks[2] = board.Equal(O, A, 2); marks[3] = board.Equal(O, B, 2);

            Read("Width of the surface", () => view == View.Second ? "`" + Root(4L * kb2) + "` cm" : $"{Num(2 * Half(depth.Value), 1)} cm"); Read("Depth of the water", () => view != View.Second && Known(deep) ? $"{Num(depth.Value)} cm" : "?");
            Formula = () => view == View.Second ? $"`AB = {Root(4L * kb2)}` cm and `OK = {ok}` cm" : view == View.Rise ? $"Now `CD = col({EuclidBoard.OnDarkBlue} ; {Num(2 * Half(depth.Value), 1)})` cm. Before: `AB = {2 * half}` cm" : $"`OB = {r}` cm and `AB = col({EuclidBoard.OnDarkBlue} ; {Num(2 * Half(depth.Value), 1)})` cm";
            Message = Task; Ask();
        }

        void Choose()
        {
            // two chords of the same circle with whole halves and whole distances
            var sides = new Dictionary<int, int[]> { [25] = new[] { 7, 15, 20, 24 }, [50] = new[] { 14, 30, 40, 48 }, [65] = new[] { 16, 25, 33, 39, 52, 56, 60, 63 }, [75] = new[] { 21, 45, 60, 72 }, [85] = new[] { 13, 36, 40, 51, 68, 75, 77, 84 } };
            do { r = sides.Keys.ElementAt(Random.Next(sides.Count)); var of = sides[r]; far = of[Random.Next(of.Length)]; far2 = of[Random.Next(of.Length)]; half = Leg(far); half2 = Leg(far2); }
            while (far < 0.27 * r || far > 0.82 * r || far2 < 0.27 * r || far2 > 0.82 * r || far == far2 || Math.Abs(half - half2) < 0.08 * r);
            int m; do { big = 2 * Random.Next(10, 31); ok = Random.Next(5, big); kb2 = big * big - ok * ok; m = (int)Surd(kb2).inside; } while (ok < 0.33 * big || ok > 0.72 * big || 2 * ok == big || m == 1 || m > 7 || Surd(kb2).outside < 2);
        }
        int Leg(int other) => (int)Math.Round(Math.Sqrt(r * r - other * other));
        /// <summary>Half of the surface when the water is so many cm deep.</summary>
        double Half(double deepNow) => Math.Sqrt(Math.Max(0, r * r - (deepNow - r) * (deepNow - r)));
        /// <summary>A size may show after its question, but not at another level while question 1.4 is open: it would answer that one.</summary>
        bool Known(Question q) => q.Closed && (view == View.Rise ? rise.Closed : depth.Value == r - far || rise.Closed);
        string Task => view == View.Rise ? "The dashed line AB is the old surface. CD is the new one, and N is its midpoint." : "The surface AB is a chord, and M is its midpoint. Drag M, and watch how the chord changes.";

        void To(View to) { view = to; join = false; }
        Action Look(View to, string say, double at, bool lines = false) => () => { To(to); join = lines; depth.Value = at; Message = say; };

        protected override void Pose(double dt)
        {
            bool low = view == View.Low, up = view == View.Rise, second = view == View.Second; double level = second ? -ok * (double)r / big : depth.Value - r;
            M.Slider = low ? depth : null; N.Slider = up ? depth : null; M.Along = up ? r - far : r + level; N.Along = r + level; M.Place(); N.Place();
            double y = second ? level : M.Y, x = Math.Sqrt(r * r - y * y), x2 = Half(r + level); A.To(-x, y); B.To(x, y); K.To(0, y); C.To(-x2, level); D.To(x2, level); small.X = B.X / 2; small.Y = B.Y / 2;
            M.Visible = T.Visible = !second; C.Visible = D.Visible = N.Visible = cd.Visible = toN.Visible = onL.Visible = up; K.Visible = small.Visible = hollow.Visible = toK.Visible = okL.Visible = atK.Visible = second;
            ab.Visible = !up; ab2.Visible = up; toM.Visible = omL.Visible = !second && Math.Abs(M.Y) > 0.02 * r; down.Visible = !second; deepL.Visible = low; oa.Visible = marks[2].Visible = marks[3].Visible = low && join; ob.Visible = obL.Visible = low || second;
            atM.Visible = low && Math.Abs(M.Y) > 0.02 * r; atM2.Visible = atM.Visible && join && !proof.Closed; atM.Square = proof.Closed; atM2.Square = false; atK.Square = corner.Closed; marks[0].Visible = marks[1].Visible = low;
            bool over = low && M.Y > 0; omL.Other = !over; obL.Other = over; O.Side = up ? 0 : over ? 270 : 90; M.Side = up ? 200 : over ? 45 : 225; N.Side = 45; T.Side = 270; K.Side = 225; A.Side = 180; B.Side = 0; C.Side = 180; D.Side = 0;
            Pour(level); board.Update();
        }

        /// <summary>The water below a level in the pipe: the cut in front, and the surface that goes back into the pipe.</summary>
        void Pour(double level)
        {
            const double front = 0.12, back = 5.9, wide = 4.99; double y = level * k, a = Math.Asin(Math.Max(-1, Math.Min(1, y / 5))), x = wide * Math.Cos(a); var cut = new List<V3>(); int n = 48;
            for (int i = 0; i <= n; i++) { double t = -Math.PI - a + (Math.PI + 2 * a) * i / n; cut.Add(new V3(wide * Math.Cos(t), wide * Math.Sin(t), front)); }
            water.Fill(cut, board.Plane.Face); surface.Fill(new[] { new V3(-x, y, front), new V3(x, y, front), new V3(x, y, back), new V3(-x, y, back) }, V3.Up);
            if (hollow.Visible) hollow.Fill(Enumerable.Range(0, 48).Select(i => new V3(small.X * k + 2.5 * Math.Cos(i * Math.PI / 24), small.Y * k + 2.5 * Math.Sin(i * Math.PI / 24), 0.09)).ToArray(), board.Plane.Face);
        }

        /// <summary>A length that the learner typed for an earlier question, if it was wrong and could be a length in this pipe.</summary>
        double? Wrong(Question q, double most) { double v = q.TypedValue; return q.Closed && q.Got < q.Marks && v > 0 && v < most ? v : (double?)null; }

        void Ask()
        {
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof: line from the centre to the midpoint of a chord", Marks = 5, Level = 1, Ask = "M is the midpoint of the chord AB. Prove the theorem that says that `OM perp AB`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Join OA and OB. Look at `tri OAM` and `tri OBM`. | {R.Construction}", "1. `OA = OB` | [0]", $"2. `OM = OM` | {R.Common}", "3. [1] | " + R.Given, "`:. tri OAM == tri OBM` | [2]", $"`:. O hat(M) A = O hat(M) B` | {R.Congruent}", "But `O hat(M) A + O hat(M) B =` [3] | [4]", "`:. O hat(M) A = O hat(M) B = 90°`, so `OM perp AB` |" },
                    All = new[]
                    {
                        new Gap(R.Radii, R.Given, R.Common) { Help = "OA and OB both go from the centre to the circle." }, new Gap("`AM = MB`", "`OM = MB`", "`O hat(M) A = 90°`") { Help = "What does the question tell you about M?" },
                        new Gap(R.SSS, R.SAS, R.RHS) { Help = "Count the pairs of sides and the pairs of angles that you have. Is there a right angle among them?" }, new Gap("`180°`", "`360°`", "`90°`") { Help = "A, M and B lie on one line." },
                        new Gap(R.StraightLine, R.AngleSum, R.ToMidpt) { Help = "You may not use the theorem that you are proving. Where do the two angles lie?" }
                    }
                },
                Why = $"From now on you may use this theorem with the reason \"{R.ToMidpt}\".",
                Show = Look(View.Low, "OA and OB are drawn now. Which three pairs of sides do you know?", r - far, true), Prove = Look(View.Low, "Drag M up and down. OM is perpendicular to AB at every level.", r - far)
            });

            Questions.Add(om = new Question
            {
                Number = "1.2", Concept = "Distance from the centre to a chord", Marks = 3, Level = 2, Unit = "cm", Ask = "Calculate the length of OM.", Reply = Reply.Exact($"{far}"),
                Slips = { new Slip { Code = "added-squares", Typed = () => Root((long)r * r + half * half), Help = "The radius OB is the longest side of the triangle. Which squares do you subtract?" }, new Slip { Code = "no-square-root", Typed = () => $"{far * far}", Help = "That is the square of OM. One step is missing." }, new Slip { Code = "radius-minus-half", Typed = () => $"{r - half}", Help = "You can't subtract the sides. Pythagoras works with the squares of the sides." } },
                Working = () => new[] { $"`O hat(M) B = 90°` ({R.ToMidpt}), and `MB = 1/2 AB = {half}` cm", $"`OM^2 = {r}^2 - {half}^2 = {far * far}` ({R.Pythagoras})", $"`OM = {far}` cm" },
                Show = Look(View.Low, "Look for a right-angled triangle with the radius OB as one side. How long is MB?", r - far), Prove = Look(View.Low, $"The triangle OMB has the sides {far} cm, {half} cm and {r} cm.", r - far)
            });
            if (r > 2 * half) om.Slips.Add(new Slip { Code = "used-whole-chord", Typed = () => Root((long)r * r - 4 * half * half), Help = "Use MB in the triangle OMB. That is only half of the chord." });

            Questions.Add(deep = new Question
            {
                Number = "1.3", Concept = "Depth from the radius", Marks = 1, Level = 2, Unit = "cm", Ask = "Write down how deep the water is at its deepest place.", Reply = Reply.Exact($"{r - far}"),
                Follow = () => Wrong(om, r) is double w ? Reply.Exact(Num(r - w)) : null,
                Slips = { new Slip { Code = "distance-not-depth", Typed = () => $"{far}", Help = "OM is above the water. The water is below M." }, new Slip { Code = "added-to-radius", Typed = () => $"{r + far}", Help = "The surface is below O. Is the water deeper than the radius, or not as deep?" } },
                Working = () => new[] { $"`MT = OT - OM = {r} - {far} = {r - far}` cm" }, Show = Look(View.Low, "The dashed line MT is the depth. How long is the whole line OT?", r - far), Prove = Look(View.Low, $"OM and MT are together {r} cm, the radius.", r - far)
            });

            Questions.Add(rise = new Question
            {
                Number = "1.4", Concept = "Two parallel chords on both sides of the centre", Marks = 4, Level = 3, Unit = "cm", Ask = $"After heavy rain, O is under the water. The new surface is the chord CD, with `CD = {2 * half2}` cm and `CD || AB`. N is the midpoint of CD. Calculate how far the water rose.",
                Reply = Reply.Exact($"{far + far2}"), Follow = () => Wrong(om, r) is double w ? Reply.Exact(Num(w + far2)) : null,
                Slips =
                {
                    new Slip { Code = "same-side", Typed = () => $"{Math.Abs(far - far2)}", Help = "Are AB and CD on the same side of O? Make a sketch." }, new Slip { Code = "only-above-centre", Typed = () => $"{far2}", Help = "That is ON, from the centre up to the new surface. The water started below O." },
                    new Slip { Code = "new-depth", Typed = () => $"{r + far2}", Help = "That is how deep the water is now. How far did it rise from AB?" }
                },
                Working = () => new[] { $"`ON perp CD` ({R.ToMidpt}), and `ND = {half2}` cm", $"`ON^2 = {r}^2 - {half2}^2 = {far2 * far2}` ({R.Pythagoras}), so `ON = {far2}` cm", "O lies between AB and CD, so the water rose by `MN = OM + ON`.", $"`MN = {far} + {far2} = {far + far2}` cm" },
                Show = Look(View.Rise, "The water has passed the centre. Which two lengths together show how far it rose?", r + far2), Prove = Look(View.Rise, $"MN is {far} cm and {far2} cm. Now let the water fall. CD has the same width again when O is above the water.", r + far2)
            });

            Questions.Add(corner = new Question
            {
                Number = "1.5", Concept = "Angle in a semicircle", Marks = 2, Level = 1, Ask = "Now look at the pipe with the smaller pipe inside it. OB is a diameter of the small circle, and K lies on the small circle and on AB. Give the size of `O hat(K) B`, with a reason.",
                Gaps = new Gaps { Rows = new[] { "`O hat(K) B =` [0] | [1]" }, All = new[] { new Gap("`90°`", "`45°`", "`180°`") { Help = "K lies on the small circle. What does OB do to that circle?" }, new Gap(R.SemiCircle, R.TanRadius, R.ToMidpt, R.AtCentre) { Help = "Nobody told you that K is the midpoint of AB. Use only what is given: OB is a diameter." } } },
                Why = "The diameter OB cuts the small circle into two semicircles, and K lies on one of them.",
                Show = Look(View.Second, "The purple circle is the small pipe. Look at OB and K on this circle only.", r - far), Prove = Look(View.Second, "The angle at K is a right angle, because OB is a diameter of the purple circle.", r - far)
            });

            long m2 = Surd(kb2).outside, n2 = Surd(kb2).inside;
            Questions.Add(radius = new Question
            {
                Number = "1.6", Concept = "Radius from a chord and its distance", Marks = 4, Level = 3, Unit = "cm", Ask = $"In this pipe, `AB = {Root(4L * kb2)}` cm and `OK = {ok}` cm. Calculate the radius of the SMALL circle.", Reply = Reply.Exact(new Fraction(big, 2)),
                Slips =
                {
                    new Slip { Code = "stopped-at-diameter", Typed = () => $"{big}", Help = "That is OB. What is OB in the small circle?" }, new Slip { Code = "used-whole-chord", Typed = () => $"{Root(ok * ok + 4L * kb2)}/2", Help = "Your triangle is OKB. KB is only a part of AB. Which part, and why?" },
                    new Slip { Code = "surd-not-squared", Typed = () => $"{Root(ok * ok + m2 * n2)}/2", Help = $"Square the whole term: `({m2}sqrt({n2}))^2 = {m2}^2 * {n2}`." }
                },
                Working = () => new[] { $"`OK perp AB`, so `KB = 1/2 AB = {Root(kb2)}` cm ({R.PerpToChord})", $"`OB^2 = {ok}^2 + ({Root(kb2)})^2 = {ok * ok} + {kb2} = {big * big}` ({R.Pythagoras})", $"`OB = {big}` cm", $"OB is a diameter of the small circle, so its radius is `{big}/2 = {new Fraction(big, 2)}` cm." },
                Show = Look(View.Second, "AB is a chord of the LARGE circle. What does your answer to 1.5 tell you about OK and this chord?", r - far), Prove = Look(View.Second, $"OB is {big} cm. It is the radius of the large circle and a diameter of the small one.", r - far)
            });
        }
    }
}
