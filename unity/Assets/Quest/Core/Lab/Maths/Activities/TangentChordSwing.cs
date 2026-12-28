using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A brass ruler turns about the pin A on a round wooden board. It cuts the circle at A and P. When P reaches A, the ruler is a
    /// tangent. The angle at P between the ruler and PC stays equal to the angle at B all the way, also in the last moment: that is
    /// the tan chord theorem. The circle has a radius of 5 units, and A is at the bottom.
    /// </summary>
    public class TangentChordSwing : MathsActivity
    {
        enum View { Swing, Hidden, Proof, Two, Rider }
        View view; bool open, found; LabSlider s, c; EuclidBoard board; EuclidCircle rim; Prop disc, ruler;
        EuclidPin O, A, B, C, P, D, T, U, S, E; EuclidBand line, ac, ab, bc, pc, oa, ad, cd, sa, sb, so, ob; EuclidAngle atB, atP, atA, radius, a1, a2, atD, atC, atS, sab; EuclidMark e1, e2;
        int far; (int r, int t, int d) two; int corner;             // the angle at B for the hidden circle, the lengths of question 4, and the angle at S

        public override string Id => "tangent-chord-swing";
        public override string Title => "Swing the ruler to a tangent";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Swing a ruler until it only touches a circle, and compare the angles that it makes with the radius and with a chord.";
        public override string[] Method => new[]
        {
            "The ruler turns about the pin A. It cuts the circle at A and at P. Drag P towards A.",
            "Watch the red angle at P. It is always as large as the angle at B. Why?",
            "Go on until P reaches A. Then the ruler touches the circle at one point only: it is a tangent.",
            "Guess the angle between the tangent and the chord AC, and press Record. Then move C and do it again, three times.",
            "Prove the theorem in the questions."
        };
        public override string Model => "A pin, a circle and a ruler's edge have no thickness in geometry. On a real board they do, so it is hard to see exactly where a tangent touches.";
        public override string[] DataSheet => new[] { "A tangent touches a circle at one point only.", "A chord cuts a circle into two parts, called segments.", "The alternate segment is the one on the other side of the chord." };

        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; disc = Scene.Add("EuclidPinBoard"); ruler = Scene.Add("EuclidRuler"); Choose();
            board = new EuclidBoard(Scene, -6.1, 6.1, -5.9, 5.7) { Top = 62, Bottom = 56 }; rim = board.Circle(EuclidBoard.Ink, 0, 0, 5);
            s = Slider("s", "Swing the ruler: arc from A to P", -40, 100, 4, 80, "°", () => { open = false; Say(); }); c = Slider("c", "Move C on the rim", 116, 190, 2, 150, "°", () => { open = false; Say(); });
            s.Visible = () => view == View.Swing || view == View.Hidden; c.Visible = () => view == View.Swing;
            s.Format = v => view == View.Hidden ? (v > 0 ? "turned right" : "turned left") : Num(Math.Abs(v)) + "°" + (v < 0 ? " to the left" : v > 0 ? " to the right" : ""); s.Label = "Swing the ruler";
            Button("back", "Back to the ruler", () => { view = View.Swing; s.Value = 80; open = false; Say(); }, true).Visible = () => view != View.Swing;

            O = board.Pin("O", 0, 0); C = board.Slide(board.OnRim(rim, "C", 150), c, EuclidBoard.Blue); B = board.OnRim(rim, "B", 48); A = board.OnRim(rim, "A", 270); P = board.OnRim(rim, "P", 350);
            // The grip of P works the slider, which counts from A.
            P.Grip = board.Plane.Grip("s", "P on the rim", 0, 0, (x, y) => { double v = Math.Atan2(y, x) * 180 / Math.PI + 90; if (v > 180) v -= 360; s.Set(v); }, 0, EuclidBoard.Red); P.Grip.Enabled = () => view == View.Swing;
            D = board.OnRim(rim, "D", 90); T = board.Pin("T", 0, 0); U = board.Pin("", 0, 0); S = board.Pin("S", 0, 0); E = board.OnRim(rim, "B", 0);
            line = board.Band(EuclidBoard.Red, T, U); ac = board.Band(EuclidBoard.Blue, A, C); ab = board.Band(EuclidBoard.Green, A, B); bc = board.Band(EuclidBoard.Green, B, C); pc = board.Dashed(EuclidBoard.Red, P, C); oa = board.Dashed(EuclidBoard.Purple, O, A); ob = board.Dashed(EuclidBoard.Purple, O, E);
            ad = board.Band(EuclidBoard.Purple, A, D); cd = board.Band(EuclidBoard.Purple, C, D); sa = board.Band(EuclidBoard.Red, S, A); sb = board.Band(EuclidBoard.Red, S, E); so = board.Dashed(EuclidBoard.Ink, S, O);
            atB = board.Angle(A, B, C, EuclidBoard.Green); atP = board.Angle(T, P, C, EuclidBoard.Red); atA = board.Angle(T, A, C, EuclidBoard.Red); radius = board.Angle(O, A, U, EuclidBoard.Purple); a1 = board.Angle(T, A, C, EuclidBoard.Red, () => "`hat(A)_1`"); a2 = board.Angle(C, A, D, EuclidBoard.Purple, () => "`hat(A)_2`");
            atD = board.Angle(A, D, C, EuclidBoard.Purple, () => "`hat(D)`"); atC = board.Angle(A, C, D, EuclidBoard.Amber, () => ""); atS = board.Angle(A, S, E, EuclidBoard.Red); sab = board.Angle(A, C, E, EuclidBoard.Green, () => "?"); e1 = board.Equal(S, A); e2 = board.Equal(S, E); foreach (var g in new[] { atB, atP, atA }) g.Reach = 30; a2.Reach = 40;

            Read("Angle at B", () => view == View.Swing || view == View.Hidden ? Num(Theta, 0) + "°" : "–"); Read("Ruler and chord", () => view == View.Swing ? (Touch ? (open ? Num(Theta, 0) + "°" : "?") : $"{Num(atP.Size, 0)}° at P") : view == View.Hidden ? Num(Theta + s.Value / 2, 0) + "°" : "–"); Read("Ruler and radius", () => view == View.Swing ? (Touch && !open ? "?" : Num(radius.Size, 0) + "°") : view == View.Hidden ? "?" : "–");
            Formula = () => view == View.Swing ? (Touch ? "The ruler is a tangent at A" : "The ruler cuts the circle at A and P") : view == View.Hidden ? "Is the ruler a tangent at A?" : view == View.Proof ? "Prove: `hat(A)_1 = hat(B)`" : view == View.Two ? $"`OA = {two.r}` cm and `OS = {two.d}` cm" : $"`A hat(S) B = {corner}°`";
            Table.Columns = new[] { new Column("`hat(B)`", "°", 0), new Column("Tangent and chord AC", "°", 0), new Column("Tangent and radius OA", "°", 0) };
            c.Value = 120 + 2 * Random.Next(33); Say(); Ask();
        }
        void Choose()
        {
            far = 35 + Random.Next(41); two = new[] { (5, 12, 13), (8, 15, 17), (9, 12, 15), (6, 8, 10), (20, 21, 29), (12, 16, 20), (10, 24, 26), (15, 20, 25) }[Random.Next(8)]; do corner = 44 + 2 * Random.Next(20); while (corner == 60);
        }

        /// <summary>The angle at B: half of the arc from A to C.</summary>
        double Theta => view == View.Hidden ? far : (270 - c.Value) / 2;
        bool Touch => s.Value == 0;
        void Say()
        {
            if (view != View.Swing) return;
            Message = !Touch ? $"P is {Num(Math.Abs(s.Value), 0)}° away from A. The angle at P is as large as the angle at B. What will happen when P reaches A?" : open ? "Compare the angles. Then move C, and measure again." : "The ruler only touches the circle now. How large is the angle between the ruler and the chord AC? Guess, and press Record.";
        }

        protected override Cell[] Measure()
        {
            if (view != View.Swing) { Message = "Go back to the ruler first."; return null; }
            if (!Touch) { Message = "The ruler still cuts the circle in two points. Drag P until it reaches A."; return null; }
            if (Table.Rows.Any(r => r[0].Number == Theta)) { Message = "You measured this chord already. Move C."; return null; }
            open = true; Message = $"The angle between the tangent and the chord is {Num(Theta, 0)}°, and the angle at B is {Num(Theta, 0)}°. The radius makes 90° with the tangent." + (Table.Rows.Count < 2 ? " Now move C." : "");
            return new Cell[] { Theta, atA.Size, radius.Size };
        }

        protected override void Tick(double dt)
        {
            bool swing = view == View.Swing, hidden = view == View.Hidden, proof = view == View.Proof, two2 = view == View.Two, rider = view == View.Rider, main = swing || hidden || proof; double turn = proof ? 0 : s.Value;
            foreach (var p in new[] { C, B, A, P, D, E }) p.Rim = rim;
            if (main)
            {
                rim.X = rim.Y = 0; rim.R = 5; A.Turn = 270; B.Turn = proof ? 25 : 48; D.Turn = 90; C.Slider = swing ? c : null; C.Turn = swing ? c.Value : hidden ? 270 - 2 * far : 150; P.Turn = 270 + turn;
                A.Place(); double way = (270 + turn / 2 - 90) * Math.PI / 180; double L = 5.6; T.To(A.X + L * Math.Cos(way), A.Y + L * Math.Sin(way)); U.To(A.X - L * Math.Cos(way), A.Y - L * Math.Sin(way));
                ruler.At = new V3(A.X, A.Y, 0); ruler.Turn = new V3(0, 0, turn / 2);
            }
            else
            {   // S lies to the right. The circle is as large as the board allows.
                double q = two2 ? (double)two.d / two.r : 1 / Math.Sin(corner * Math.PI / 360), r = Math.Min(3.6, 10.6 / (1 + q)); rim.R = r; rim.X = -(q * r - r) / 2; rim.Y = 0; double at = Math.Acos(1 / q) * 180 / Math.PI; A.Turn = at; E.Turn = -at; C.Slider = null; C.Turn = 160; S.To(rim.X + q * r, 0);
            }
            disc.At = new V3(rim.X, rim.Y, 0); disc.Scale = rim.R / 5; disc.Visible = !hidden || found; rim.Visible = !hidden || found; ruler.Visible = main; O.To(rim.X, rim.Y); O.Visible = !hidden || found;
            A.Visible = true; B.Visible = main; E.Visible = !main; C.Visible = !two2; P.Visible = swing && !Touch || false; P.Grip.Visible = swing; D.Visible = proof; T.Visible = proof || hidden; U.Visible = false; S.Visible = !main;
            line.Visible = main; ac.Visible = main || rider; ac.Line.Colour = rider ? EuclidBoard.Green : EuclidBoard.Blue; ab.Visible = bc.Visible = main; pc.Visible = swing && !Touch; oa.Visible = swing || two2; ob.Visible = two2; ad.Visible = cd.Visible = proof; sa.Visible = sb.Visible = !main; so.Visible = two2;
            if (rider) { bc.Visible = true; bc.Pins = new[] { E, C }; } else bc.Pins = new[] { B, C };
            atB.Visible = main; atB.Text = proof ? () => "`hat(B)`" : (Func<string>)null; atP.Visible = swing && !Touch; atA.Visible = swing && Touch || hidden; atA.Text = swing && !open ? () => "?" : (Func<string>)null; atA.Square = false;
            radius.Visible = swing; radius.Text = Touch && !open ? () => "?" : (Func<string>)null; radius.Square = open; a1.Visible = a2.Visible = atD.Visible = atC.Visible = proof; atS.Visible = rider; sab.Visible = rider; e1.Visible = e2.Visible = rider;
            foreach (var p in board.Pins) p.Place(); A.Side = main ? 270 : (double?)null; T.Side = 90; O.Side = two2 ? 190 : swing ? 60 : (double?)null;
            board.Update(); if (swing) { P.Grip.Visible = true; board.Plane.Put(P.Grip, P.X, P.Y); } else P.Grip.Visible = false;
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; found = false; also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Tangent and radius", Marks = 1, Level = 1, Ask = "The ruler goes through A. Why is it a tangent only when it is perpendicular to the radius OA?",
                Options = new[] { "At any other angle, the ruler cuts the circle at a second point P.", "At any other angle, the ruler doesn't touch the circle at all.", "OA is longer than every other radius.", "The ruler is then parallel to the chord AC." },
                Why = $"At 90° the point A is the nearest point to O on the ruler, so all its other points are outside the circle. The reason in an exam is \"{R.TanRadius}\".",
                Show = Look(View.Swing, "Drag P to both sides of A, and watch the purple angle.", () => { s.Value = 60; open = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Conjecture: tangent and chord", Marks = 1, Level = 1, Ask = "Look at your table. The angle between the tangent at A and the chord AC is equal to …",
                Options = new[] { "`A hat(B) C`, the angle in the alternate segment", "`A hat(O) C`, the angle at the centre", "`A hat(C) B`, the angle at the other end of the chord", "90°, for every chord" },
                Why = "While P moves to A, the angle at P stays equal to the angle at B, because both stand on the arc AC. In the end it is the angle at A."
            });
            Questions.Add(new Question
            {
                Concept = "Proof: tan chord theorem", Marks = 5, Level = 1, Ask = "TA is a tangent to the circle with centre O. Prove that `hat(A)_1 = hat(B)`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw the diameter AD, and join CD. | {R.Construction}", "`hat(A)_1 + hat(A)_2 = 90°` | [0]", "`A hat(C) D = 90°` | [1]", "`:. hat(A)_2 + hat(D) = 90°` | [2]", "`:. hat(A)_1 =` [3] |", "But `hat(D) = hat(B)` | [4]", "`:. hat(A)_1 = hat(B)` |" },
                    All = new[]
                    {
                        new Gap(R.TanRadius, R.SemiCircle, R.TanChord) { Help = "What do you know about the tangent and the line from A through the centre?" }, new Gap(R.SemiCircle, R.TanRadius, R.AngleSum) { Help = "AD is a diameter, and C is on the circle." },
                        new Gap(R.AngleSum, R.ExtAngle, R.StraightLine) { Help = "Look at the triangle ACD. One of its angles is 90°." }, new Gap("`hat(D)`", "`hat(A)_2`", "`90°`") { Help = "Both sums are 90°, and both have A₂ in them." },
                        new Gap(R.SameSeg, R.TanChord, R.OppCyclic) { Help = "D and B are on the same side of the chord AC. You may not use the theorem that you are proving." }
                    }
                },
                Why = $"The reason in an exam is \"{R.TanChord}\".",
                Show = Look(View.Proof, "AD is a diameter. Find the two right angles that it makes.")
            });
            Questions.Add(new Question
            {
                Concept = "Two tangents from one point", Marks = 3, Level = 2, Unit = "cm", Ask = $"SA and SB are tangents to the circle with centre O. `OA = {two.r}` cm and `OS = {two.d}` cm. Calculate the length of SB.",
                Reply = Reply.Exact($"{two.t}"), Slips = { new Slip { Code = "added-squares", Typed = () => Root(two.r * two.r + two.d * two.d), Help = "Which side lies opposite the right angle at A? That one is the hypotenuse." }, new Slip { Code = "subtracted-lengths", Typed = () => $"{two.d - two.r}", Help = "Use the squares of the sides (Pythagoras)." } },
                Working = () => new[] { $"`O hat(A) S = 90°` ({R.TanRadius})", $"`SA^2 = {two.d}^2 - {two.r}^2 = {two.t * two.t}` ({R.Pythagoras})", $"`SB = SA = {two.t}` cm ({R.Tangents})" },
                Show = Look(View.Two, "Two tangents from S touch the circle at A and B. Where are the right angles?")
            });
            Questions.Add(new Question
            {
                Concept = "Reasons with two tangents", Marks = 1, Level = 1, Ask = "Choose the reason for each line. The last two lines go the other way round: you know only the three lengths, and you prove that SA is a tangent.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`O hat(A) S = 90°` | [0]", "`SA^2 = OS^2 - OA^2` | [1]", "`SB = SA` | [2]", "You know only OA, SA and OS: `OA^2 + SA^2 = OS^2` |", "`:. O hat(A) S = 90°` | [3]", "`:.` SA is a tangent at A | [4]" },
                    All = new[]
                    {
                        new Gap(R.TanRadius, R.TanChord, R.SemiCircle) { Help = "SA is a tangent, and OA is a radius." }, new Gap(R.Pythagoras, R.ConversePythagoras, R.TanRadius) { Help = "You know that the angle at A is 90°, and you use it to find a side." },
                        new Gap(R.Tangents, R.TanRadius, R.OppEqualSides) { Help = "SA and SB are both tangents, and both start at S." }, new Gap(R.ConversePythagoras, R.Pythagoras, R.TanRadius) { Help = "Here the sides come first, and the right angle follows from them." },
                        new Gap(R.ConverseTanRadius, R.TanRadius, R.ConverseTanChord) { Help = "You proved the right angle between OA and SA. Now you prove that the line is a tangent." }
                    }
                },
                Why = $"\"{R.Pythagoras}\" finds a side from a right angle. \"{R.ConversePythagoras}\" finds a right angle from the sides.",
                Show = Look(View.Two, "OA and OB are radii, and SA and SB are tangents. Which sides of the triangle OAS do you know?")
            });
            int other = (180 - corner) / 2;
            Questions.Add(new Question
            {
                Concept = "Angles with two tangents", Marks = 3, Level = 3, Unit = "°", Ask = $"SA and SB are tangents to a circle, and C is on the long arc AB. `A hat(S) B = {corner}°`. Join AB, and calculate `A hat(C) B`.",
                Reply = Reply.Exact($"{other}"), Slips = { new Slip { Code = "half-of-s", Typed = () => $"{corner / 2}", Help = "S is not the centre of the circle. Start with the triangle SAB: which sides are equal?" }, new Slip { Code = "supplement", Typed = () => $"{180 - corner}", Help = "SACB is not a cyclic quadrilateral, because S is outside the circle." } },
                Working = () => new[] { $"`SA = SB` ({R.Tangents}), so `S hat(A) B = S hat(B) A` ({R.OppEqualSides})", $"`S hat(A) B = (180° - {corner}°)/2 = {other}°` ({R.AngleSum})", $"`A hat(C) B = S hat(A) B = {other}°` ({R.TanChord})" },
                Show = Look(View.Rider, "SA and SB have equal marks. Draw AB on paper.")
            });
            Questions.Add(new Question
            {
                Concept = "Converse of the tan chord theorem", Marks = 2, Level = 3, Uses = new[] { "s" }, Ask = "Press Show me first. The circle through A, B and C is hidden. Swing the ruler until it is a tangent to that circle. Use the angles only, and check your drawing.",
                Check = () => view == View.Hidden && s.Value == 0 ? Verdict.Right() : Verdict.Wrong(view != View.Hidden ? "not-shown" : "angles-differ", view != View.Hidden ? "Press Show me first." : "Which angle in the triangle ABC must the angle between the ruler and AC be equal to?"),
                Solve = () => { view = View.Hidden; found = false; s.Value = 0; }, Why = $"The angle between the line and the chord is equal to the angle at B, so the line is a tangent. The reason is \"{R.ConverseTanChord}\".",
                Show = Look(View.Hidden, "Compare the red angle at A with the green angle at B.", () => s.Value = Random.Next(2) == 0 ? 60 : -32), Prove = Look(View.Hidden, "Here is the circle. The ruler touches it at A only.", () => { s.Value = 0; found = true; })
            });
        }
    }
}
