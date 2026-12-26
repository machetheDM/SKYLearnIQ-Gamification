using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A big wheel at a harbour. A lamp in cabin P shines on the cabins A and B, and the spokes from O go to the same two cabins.
    /// The learner compares the two angles with O inside the beam, outside it, and with P on the short arc. The cabins stand 10° apart.
    /// </summary>
    public class AngleAtCentre : MathsActivity
    {
        enum View { Free, Proof, Outside, Short, Chords }
        enum Place { Inside, Outside, Short, Edge }
        static readonly string[] PlaceNames = { "O is inside the beam", "O is outside the beam", "P is on the short arc", "O is on the edge of the beam" };
        View view; readonly HashSet<string> open = new HashSet<string>();
        LabSlider a, b, p; EuclidBoard board; EuclidPin O, A, B, P, Q, C, D; EuclidBand pa, pb, oa, ob, line, ab, cd, oc, od; EuclidAngle atP, atO, p1, p2, o1, o2, a1, atCOD; EuclidMark r1, r2, r3, e1, e2; EuclidPiece beam;
        int small, wide, u, half; Fraction x; int plusP, plusO;               // the values of the questions

        public override string Id => "angle-at-centre";
        public override string Title => "Light beams on the big wheel";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Investigate how the angle at the centre of a circle and the angle at the circumference are related, when both stand on the same arc AB.";
        public override string[] Method => new[]
        {
            "A lamp in cabin P shines on the cabins A and B. The red angle is the width of its beam. The blue angle is at the centre O.",
            "Drag P. Make each of the three kinds of pictures: O inside the beam, O outside the beam, and P on the short arc AB.",
            "Guess the blue angle each time. Then press Record to measure it.",
            "Compare the two angles in every row of your table. Write down a conjecture.",
            "Prove it in the questions."
        };
        public override string Model => "The wheel stands still while you measure. The pins are on the rim, and the cabins hang just outside it. Real cabins are not always 10° apart.";
        public override string[] DataSheet => new[] { "The circumference is the rim of the circle.", "A reflex angle is larger than 180°.", "An angle stands on the arc that lies between its two arms." };

        protected override void Build()
        {
            Scene.Room = "EuclidHarbour"; Scene.Add("EuclidWheel"); Choose();
            board = new EuclidBoard(Scene, -6.1, 6.1, -5.75, 6.15) { Top = 60, Bottom = 56 }; var rim = board.Circle("475569", 0, 0, 5); rim.Line.Pixels = 2;
            a = Slider("a", "Cabin A", 0, 350, 10, 210, "°"); b = Slider("b", "Cabin B", 0, 350, 10, 320, "°"); p = Slider("p", "Cabin P, with the lamp", 0, 350, 10, 60 + 10 * Random.Next(6), "°");
            a.Changed = () => Free(a, b, p); b.Changed = () => Free(b, a, p); p.Changed = () => Free(p, a, b); a.Visible = b.Visible = p.Visible = () => view == View.Free;
            Button("back", "Back to the wheel", () => { view = View.Free; Say(); }, true).Visible = () => view != View.Free;

            beam = board.Piece("FDE047"); beam.Alpha = 0.4; beam.Thick = 0.01;
            O = board.Pin("O", 0, 0); A = board.Slide(board.OnRim(rim, "A", 210), a, EuclidBoard.Blue); B = board.Slide(board.OnRim(rim, "B", 320), b, EuclidBoard.Blue); P = board.Slide(board.OnRim(rim, "P", 90), p, EuclidBoard.Red);
            Q = board.Pin("Q", 0, 0); C = board.OnRim(rim, "C", 0); D = board.OnRim(rim, "D", 0);
            oa = board.Band(EuclidBoard.Blue, O, A); ob = board.Band(EuclidBoard.Blue, O, B); pa = board.Band(EuclidBoard.Red, P, A); pb = board.Band(EuclidBoard.Red, P, B); line = board.Dashed(EuclidBoard.Ink, P, Q);
            ab = board.Band(EuclidBoard.Green, A, B); cd = board.Band(EuclidBoard.Green, C, D); oc = board.Band(EuclidBoard.Blue, O, C); od = board.Band(EuclidBoard.Blue, O, D);
            atP = board.Angle(A, P, B, EuclidBoard.Red); atP.Reach = 30; atO = board.Angle(A, O, B, EuclidBoard.Blue); atO.Reach = 26;
            p1 = board.Angle(A, P, Q, EuclidBoard.Red, () => "`hat(P)_1`"); p2 = board.Angle(B, P, Q, EuclidBoard.Green, () => "`hat(P)_2`"); o1 = board.Angle(A, O, Q, EuclidBoard.Red, () => "`hat(O)_1`"); o2 = board.Angle(B, O, Q, EuclidBoard.Green, () => "`hat(O)_2`"); p1.Reach = p2.Reach = 34;
            a1 = board.Angle(O, A, P, EuclidBoard.Red, () => "`hat(A)`"); a1.Reach = 34; atCOD = board.Angle(C, O, D, EuclidBoard.Blue, () => "?");
            r1 = board.Equal(O, A); r2 = board.Equal(O, P); r3 = board.Equal(O, B); e1 = board.Equal(A, B, 2); e2 = board.Equal(C, D, 2);

            Read("Angle `A hat(P) B`", () => view == View.Free ? Num(atP.Size, 0) + "°" : view == View.Chords ? $"{u}°" : view == View.Short ? "?" : "any size");
            Read("Angle `A hat(O) B`", () => view == View.Free ? (Known ? Num(atO.Size, 0) + "°" : "?") : view == View.Short ? $"{wide}°" : view == View.Chords ? "?" : "any size");
            Formula = () => view == View.Free ? $"`A hat(P) B = col({EuclidBoard.OnDarkRed} ; {Num(atP.Size, 0)}°)`, `A hat(O) B = col({EuclidBoard.OnDarkBlue} ; {(Known ? Num(atO.Size, 0) + "°" : "?")})`" : view == View.Short ? $"`A hat(O) B = col({EuclidBoard.OnDarkBlue} ; {wide}°)`" : view == View.Chords ? "`AB = CD`" : "Prove: `A hat(O) B = 2 A hat(P) B`";
            Table.Columns = new[] { new Column("Picture"), new Column("`A hat(P) B`", "°", 0), new Column("`A hat(O) B`", "°", 0) }; Table.MaxRows = 8;
            Say(); Ask();
        }

        /// <summary>No two pins stand on the same cabin. The one that moves goes on to the next cabin.</summary>
        void Free(LabSlider moved, params LabSlider[] others)
        {
            for (int i = 0; i < 4 && others.Any(o => o.Value == moved.Value); i++) moved.Value = (moved.Value + 10) % 360;
            if (Table.Rows.Count < 3 && view == View.Free) Say();
        }

        // ---- what kind of picture it is
        double ArcAB { get { double d = (b.Value - a.Value + 360) % 360, at = (p.Value - a.Value + 360) % 360; return at < d ? 360 - d : d; } }      // the arc that P is not on
        Place Kindly
        {
            get
            {
                double arc = ArcAB; if (arc > 180) return Place.Short; double d = (b.Value - a.Value + 360) % 360, far = (p.Value + 180 - a.Value + 720) % 360;       // far is the other end of the diameter from P
                if (far == 0 || far == d || arc == 180) return Place.Edge; return far < d == (d == arc) ? Place.Inside : Place.Outside;
            }
        }
        string Setting => $"{a.Value} {b.Value} {p.Value}";
        bool Known => open.Contains(Setting);
        IEnumerable<Place> Left => new[] { Place.Inside, Place.Outside, Place.Short }.Where(k => Table.Rows.All(r => r[0].Text != PlaceNames[(int)k]));
        void Say()
        {
            var left = Left.ToArray(); string now = PlaceNames[(int)Kindly];
            Message = left.Length == 0 ? "You have all three kinds. What do you see in your table? Go to the questions, or try more places." : left.Contains(Kindly) ? $"Now {now}. Guess the blue angle, and press Record." : $"Now {now}. You still need: {string.Join(", and ", left.Select(k => PlaceNames[(int)k]))}. Move P, A or B.";
        }

        protected override Cell[] Measure()
        {
            if (view != View.Free) { Message = "Go back to the wheel first."; return null; }
            if (Kindly == Place.Edge) { Message = ArcAB == 180 ? "AB is a diameter now. That is a special case for the questions. Move A or B." : "O is on the edge of the beam. Move P to another cabin."; return null; }
            if (Known) { Message = "You have this picture already. Move P, A or B."; return null; }
            if (Table.Rows.Count < 3 && !Left.Contains(Kindly)) { Say(); return null; }
            open.Add(Setting); Tick(0); Message = $"The angle at the centre is {Num(atO.Size, 0)}°. Compare it with {Num(atP.Size, 0)}°. " + (Table.Rows.Count < 2 ? "Now make another kind of picture." : "What do you see in your table?");
            return new Cell[] { PlaceNames[(int)Kindly], atP.Size, atO.Size };
        }

        protected override void Tick(double dt)
        {
            bool free = view == View.Free, proof = view == View.Proof || view == View.Outside, chords = view == View.Chords, shorty = view == View.Short; var rim = P.Rim;
            foreach (var (pin, slider) in new[] { (A, a), (B, b), (P, p) }) pin.Turn = slider.Value;
            // The pins follow the sliders. A fixed picture for a question sets the sliders too, and hides them.
            if (chords) { C.Turn = A.Turn - 40 - 2 * u; D.Turn = A.Turn - 40; }
            foreach (var q in new[] { A, B, P }) q.Place(); var away = rim.Rim(P.Turn + 180); Q.To(away.x * 0.72, away.y * 0.72); Q.Visible = line.Visible = proof;
            C.Visible = D.Visible = ab.Visible = cd.Visible = oc.Visible = od.Visible = atCOD.Visible = e1.Visible = e2.Visible = chords; r1.Visible = r2.Visible = r3.Visible = proof;
            oa.Visible = ob.Visible = !chords; atO.Visible = !proof && !chords; atO.Reflex = Reflex; atO.Square = Known; atO.Text = free && !Known ? () => "?" : shorty ? () => $"{wide}°" : (Func<string>)null; if (shorty) atO.Reflex = false;
            atP.Visible = !proof; atP.Text = shorty ? () => "?" : (Func<string>)null; p1.Visible = p2.Visible = o1.Visible = o2.Visible = proof; a1.Visible = view == View.Proof;
            beam.Visible = !proof; beam.Pins = new[] { P, A, B };
            board.Update();
        }
        bool Reflex => ArcAB > 180;

        // ---- the questions
        void Choose()
        {
            wide = new[] { 100, 140, 160 }[Random.Next(3)]; u = 25 + 5 * Random.Next(5); if (2 * u == wide) u += 5;
            do { half = 25 + 5 * Random.Next(10); plusP = 5 * (Random.Next(9) - 4); x = half - plusP; plusO = 2 * half - 3 * (int)x.Top; } while (plusP == 0 || plusO == 0 || x.Top < 15 || Math.Abs(plusO) > 60 || x.Top == half);
            small = 180 - wide / 2;
        }
        Action Look(View to, string say, double toA, double toB, double toP) => () => { view = to; a.Value = toA; b.Value = toB; p.Value = toP; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture about the two angles", Marks = 1, Level = 1, Ask = "Look at your table. If `A hat(P) B = x`, what is `A hat(O) B` in terms of `x`?",
                Reply = Reply.Expression("2x"), Slips = { new Slip { Code = "half-for-double", Typed = () => "x/2", Help = "Which of the two angles is the larger one?" }, new Slip { Code = "supplementary", Typed = () => "180 - x", Help = "Test your formula on every row of the table." } },
                Working = () => new[] { "In every row, the angle at the centre is twice the angle at P.", "`A hat(O) B = 2x`" }
            });
            Questions.Add(new Question
            {
                Concept = "Proof: angle at the centre", Marks = 5, Level = 2, Ask = "O is the centre, and A, B and P are on the circle. Prove that `A hat(O) B = 2 A hat(P) B`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw PO and produce it to Q. | {R.Construction}", "In `tri AOP`: `OA = OP` | [0]", "`:. hat(A) = hat(P)_1` | [1]", "`hat(O)_1 = hat(A) + hat(P)_1` | [2]", "`:. hat(O)_1 =` [3] |", "In `tri BOP`, in the same way: [4] |", "`hat(O)_1 + hat(O)_2 = 2(hat(P)_1 + hat(P)_2)` |", "`:. A hat(O) B = 2 A hat(P) B` |" },
                    All = new[]
                    {
                        new Gap(R.Radii, R.Given, R.Common) { Help = "Both lines go from the centre to the circle." }, new Gap(R.OppEqualSides, R.OppEqualAngles, R.SameSeg) { Help = "Two sides of the triangle are equal. What do you know about its angles?" },
                        new Gap(R.ExtAngle, R.AngleSum, R.AtCentre) { Help = "PO is produced to Q, so angle O₁ is outside the triangle AOP." }, new Gap("`2 hat(P)_1`", "`hat(P)_1`", "`180° - 2 hat(P)_1`") { Help = "Put angle P₁ in the place of angle A, and add." },
                        new Gap("`hat(O)_2 = 2 hat(P)_2`", "`hat(O)_2 = hat(P)_2`", "`hat(O)_2 = 2 hat(O)_1`") { Help = "Do the same steps on the other side of the line PQ." }
                    }
                },
                Why = $"The reason in an exam is \"{R.AtCentre}\".",
                Show = Look(View.Proof, "The dashed line makes two triangles with two equal sides each. Look at one of them first.", 200, 310, 80)
            });
            Questions.Add(new Question
            {
                Concept = "When the centre is outside the angle", Marks = 1, Level = 3, Ask = "Now O lies outside `A hat(P) B`. The steps for `hat(O)_1 = 2 hat(P)_1` and `hat(O)_2 = 2 hat(P)_2` stay the same. How does the proof end?",
                Options = new[] { "Subtract: `A hat(O) B = hat(O)_2 - hat(O)_1 = 2(hat(P)_2 - hat(P)_1)`", "Add: `A hat(O) B = hat(O)_2 + hat(O)_1 = 2(hat(P)_2 + hat(P)_1)`", "The theorem is not true in this picture.", "`A hat(O) B = 360° - 2 A hat(P) B`" },
                Why = "Both arms lie on the same side of PQ, so the angle between them is the difference.",
                Show = Look(View.Outside, "Both A and B are on the same side of the dashed line PQ now.", 230, 340, 130)
            });
            Questions.Add(new Question
            {
                Concept = "P on the short arc", Marks = 2, Level = 2, Unit = "°", Ask = $"A, B and P are on the circle with centre O. P is on the short arc AB, and the obtuse angle `A hat(O) B = {wide}°`. Calculate `A hat(P) B`.",
                Reply = Reply.Exact($"{small}"), Slips = { new Slip { Code = "wrong-arc", Typed = () => $"{wide / 2}", Help = "The angle at P stands on the long arc AB. Which angle at O stands on the long arc?" }, new Slip { Code = "reflex-not-halved", Typed = () => $"{360 - wide}", Help = "That is the reflex angle at the centre. What is the angle at the circumference?" } },
                Working = () => new[] { $"Reflex `A hat(O) B = 360° - {wide}° = {360 - wide}°` ({R.RoundPoint})", $"`A hat(P) B = {small}°` ({R.AtCentre})" },
                Show = () => Look(View.Short, "The beam from P opens to the long arc. Which angle at O belongs to that arc?", 270 - wide / 2, 270 + wide / 2, 290)(),
                Prove = () => { Look(View.Free, $"The reflex angle at O is {360 - wide}°, twice the angle at P.", 270 - wide / 2, 270 + wide / 2, 290)(); open.Add(Setting); }
            });
            double fixedA = 180 + 10 * Random.Next(8), lamp = fixedA + 180 + 50 + 10 * Random.Next(7);
            Questions.Add(new Question
            {
                Concept = "A beam of 90°", Marks = 2, Level = 2, Uses = new[] { "b", "p" }, Ask = "Press Show me first. Leave A where it is. Move B so that the beam from P is exactly 90° wide. Then check your drawing.",
                Check = () => ArcAB == 180 ? Verdict.Right() : Verdict.Wrong(Math.Abs(ArcAB - 180) <= 20 ? "nearly-diameter" : "not-diameter", $"The beam is {Num(ArcAB / 2, 0)}° wide. The angle at the centre must be twice 90°. What kind of angle is that?"),
                Solve = () => { b.Value = (a.Value + 180) % 360; Free(p, a, b); }, Why = $"The angle at the centre is 180°, so AB is a diameter. The reason is \"{R.SemiCircle}\". It works for every place of P.",
                Show = () => { Look(View.Free, "Move cabin B. How large must the angle at the centre be?", fixedA % 360, (fixedA + 90) % 360, lamp % 360)(); string say = Message; Free(p, a, b); Message = say; },
                Prove = () => { view = View.Free; b.Value = (a.Value + 180) % 360; Free(p, a, b); open.Add(Setting); Message = "AB is a diameter. Move P: the beam stays 90° wide."; }
            });
            Questions.Add(new Question
            {
                Concept = "Find x with the theorem", Marks = 2, Level = 2, Ask = $"O is the centre and P is on the long arc AB. `A hat(P) B = {Sum((1, "x"), (plusP, "°"))}` and `A hat(O) B = {Sum((3, "x"), (plusO, "°"))}`. Calculate `x`.", Unit = "°",
                Reply = Reply.Exact(x), Slips = { new Slip { Code = "angles-equal", Typed = () => new Fraction(plusP - plusO, 2).ToString(), Help = "The two angles are not equal. Which one is twice the other?" }, new Slip { Code = "doubled-the-wrong-one", Typed = () => new Fraction(plusP - 2 * plusO, 5).ToString(), Help = "You took the angle at P as the larger one. The angle at the centre is twice the angle at P." } },
                Working = () => new[] { $"`{Sum((3, "x"), (plusO, "°"))} = 2({Sum((1, "x"), (plusP, "°"))})` ({R.AtCentre})", $"`{Sum((3, "x"), (plusO, "°"))} = {Sum((2, "x"), (2 * plusP, "°"))}`", $"`x = {x}°`" }
            });
            Questions.Add(new Question
            {
                Concept = "Equal chords", Marks = 2, Level = 3, Unit = "°", Ask = $"The chords AB and CD are equal. P is on the circle, and `A hat(P) B = {u}°`. Calculate `C hat(O) D`.",
                Reply = Reply.Exact($"{2 * u}"), Slips = { new Slip { Code = "forgot-centre", Typed = () => $"{u}", Help = "That would be the angle on CD at the circumference. O is the centre." }, new Slip { Code = "halved", Typed = () => new Fraction(u, 2).ToString(), Help = "Is the angle at the centre larger or smaller than the one at the circumference?" } },
                Working = () => new[] { $"`A hat(O) B = 2 * {u}° = {2 * u}°` ({R.AtCentre})", $"`C hat(O) D = A hat(O) B = {2 * u}°` ({R.EqualChords})" },
                Show = () => Look(View.Chords, "The green chords have equal marks. Draw OA and OB on paper.", 340 - 2 * u, 340, 80)()
            });
            Questions.Add(new Question
            {
                Concept = "Equal chords in equal circles", Marks = 1, Level = 2, Ask = $"A second wheel has the same radius. Its chord EF is as long as AB, and G is on its long arc EF. On the first wheel, `A hat(P) B = {u}°`. What is true?",
                Options = new[] { $"`E hat(G) F = {u}°` ({R.EqualCircles})", $"`E hat(G) F = {2 * u}°` ({R.AtCentre})", $"`E hat(G) F = {u}°` ({R.SameSeg})", "`E hat(G) F` can have any size, because it is another circle." },
                Why = "Equal chords in circles with the same radius have equal angles at the centre, and so also at the circumference.",
                Slips = { new Slip { Option = 2, Code = "other-circle", Help = "The size is right. But P and G are not on the same circle." } }
            });
        }
    }
}
