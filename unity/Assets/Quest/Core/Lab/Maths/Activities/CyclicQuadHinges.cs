using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Four steel rods with hinges at A, B, C and D. The learner pushes the frame until all four corners lie on one circle, for three
    /// frames, and sees what the angles do. The rods keep their lengths. In every frame the circle that fits has a radius of 4,6 units.
    /// </summary>
    public class CyclicQuadHinges : MathsActivity
    {
        enum View { Frame, Hidden, Proof, Exterior, Rider }
        const double Radius = 4.6;
        /// <summary>A frame: the arcs AB, BC, CD and DA when it fits on its circle. All are even, so that the angles are whole.</summary>
        class Frame { public int[] Arcs; public int Fits => (Arcs[1] + Arcs[2]) / 2; public double Low, High, Start; public double Rod(int i) => 2 * Radius * Math.Sin(Arcs[i] * Math.PI / 360); }
        Frame[] frames; int now; View view; readonly HashSet<int> done = new HashSet<int>();
        LabSlider t; EuclidBoard board; EuclidCircle hoop, turn; EuclidPin A, B, C, D, O, E; readonly Prop[] rods = new Prop[4], bolts = new Prop[4]; EuclidBand frame, ob, od, be, diagonal, diameter; EuclidAngle atA, atB, atC, atD, o1, o2, ext, cab, acb;
        int y, plusExt, plusD, p;

        public override string Id => "cyclic-quad-hinges";
        public override string Title => "Four rods on one circle";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out when the four corners of a quadrilateral lie on one circle.";
        public override string[] Method => new[]
        {
            "Naledi bolts four steel rods together. The frame must fit on a round lid, with all four corners exactly on the rim.",
            "There is always a circle through A, B and D. Drag D, and watch the fourth corner C.",
            "When C lies on the circle, press Record. Then take the next frame.",
            "Look at the four angles in your table. What is the same for every frame that fits?",
            "A quadrilateral with its corners on one circle is a cyclic quadrilateral. Prove its rule in the questions."
        };
        public override string Model => "The hinges are points, and the rods have no width in the measurements. The circle through A, B and D changes when the frame moves; a real lid keeps its size.";
        public override string[] DataSheet => new[] { "Opposite angles: `hat(A)` and `hat(C)`, or `hat(B)` and `hat(D)`.", "An exterior angle lies between one side and the next side produced.", "Supplementary angles add up to 180°." };

        protected override void Build()
        {
            Scene.Room = "EuclidWorkshop"; for (int i = 0; i < 4; i++) rods[i] = Scene.Add("EuclidRod"); for (int i = 0; i < 4; i++) bolts[i] = Scene.Add("EuclidBolt");
            Choose(); board = new EuclidBoard(Scene, -6.1, 6.1, -5.1, 5.4) { Top = 66, Bottom = 58 };
            hoop = board.Circle(EuclidBoard.Purple, 0, 0, Radius); hoop.Line.Pixels = 5; turn = board.Circle("FFFFFF", 0, 0, 1); turn.Visible = false;
            t = Slider("t", "Push the frame: angle A", 40, 140, 1, 90, "°"); t.Visible = () => view == View.Frame || view == View.Hidden;
            Button("next", "Next frame", () => { now++; Take(); }, true).Visible = () => view == View.Frame && now < 2 && done.Contains(now);
            Button("back", "Back to my frames", () => { now = Math.Min(now, 2); view = View.Frame; Take(); }, true).Visible = () => view != View.Frame;

            A = board.Pin("A", 0, 0); B = board.Pin("B", 0, 0); C = board.Pin("C", 0, 0); D = board.OnRim(turn, "D", 90); board.Slide(D, t); O = board.Pin("O", 0, 0); E = board.Pin("E", 0, 0);
            frame = board.Band(EuclidBoard.Ink, A, B, C, D, A); frame.Line.Pixels = 2.5; ob = board.Band(EuclidBoard.Purple, O, B); od = board.Band(EuclidBoard.Purple, O, D); be = board.Band(EuclidBoard.Ink, B, E); diagonal = board.Band(EuclidBoard.Green, A, C); diameter = board.Band(EuclidBoard.Purple, A, O, B);
            atA = board.Angle(D, A, B, EuclidBoard.Red); atC = board.Angle(B, C, D, EuclidBoard.Red); atB = board.Angle(A, B, C, EuclidBoard.Blue); atD = board.Angle(C, D, A, EuclidBoard.Blue); foreach (var g in new[] { atA, atB, atC, atD }) g.Reach = 28;
            o1 = board.Angle(B, O, D, EuclidBoard.Red, () => "`hat(O)_1`"); o2 = board.Angle(B, O, D, EuclidBoard.Green, () => "`hat(O)_2`"); ext = board.Angle(E, B, C, EuclidBoard.Green, () => $"`{Sum((3, "y"), (plusExt, "°"))}`"); cab = board.Angle(C, A, B, EuclidBoard.Red); acb = board.Angle(A, C, B, EuclidBoard.Green, () => "?"); acb.Square = false; ext.Reach = 34;

            Read("`hat(A)` and `hat(C)`", () => Pair(atA, atC)); Read("`hat(B)` and `hat(D)`", () => Pair(atB, atD));
            Formula = () => view == View.Frame ? (Fits ? "C is on the circle" : Gap > 0 ? "C is outside the circle" : "C is inside the circle") : view == View.Hidden ? "Is C on the circle through A, B and D?" : view == View.Exterior ? $"`hat(D) = {Sum((2, "y"), (plusD, "°"))}`" : view == View.Rider ? $"`C hat(A) B = {p}°`, `A hat(D) C = ?`" : "Prove: `hat(A) + hat(C) = 180°`";
            Table.Columns = new[] { new Column("Frame", "", 0), new Column("`hat(A)`", "°", 0), new Column("`hat(B)`", "°", 0), new Column("`hat(C)`", "°", 0), new Column("`hat(D)`", "°", 0), new Column("C") };
            Take(); Ask();
        }
        string Pair(EuclidAngle a, EuclidAngle b) => view == View.Frame || view == View.Hidden ? $"{Num(a.Size, 0)}° and {Num(b.Size, 0)}°" : "?";

        void Choose()
        {
            frames = new Frame[4];
            for (int i = 0; i < 4; i++) do
            {
                int a = 2 * Random.Next(28, 62), b = 2 * Random.Next(25, 56), c = 2 * Random.Next(25, 56); frames[i] = new Frame { Arcs = new[] { a, b, c, 360 - a - b - c } };
            } while (!Good(frames[i]) || Enumerable.Range(0, i).Any(k => Math.Abs(frames[k].Fits - frames[i].Fits) < 4));
            do { y = 5 * Random.Next(5, 13); int d = 60 + 5 * Random.Next(13); plusD = d - 2 * y; plusExt = d - 3 * y; } while (plusD == 0 || plusExt == 0 || Math.Abs(plusD) > 45 || Math.Abs(plusExt) > 60 || 2 * y + plusD == 90);
            p = 20 + Random.Next(1, 31); if (p == 45) p = 47;
        }

        /// <summary>Four different sides, no angle close to 90°, and enough room to push the frame both ways.</summary>
        bool Good(Frame f)
        {
            var s = f.Arcs; if (s[3] < 50 || s[3] > 120) return false; for (int i = 0; i < 4; i++) for (int k = 0; k < i; k++) if (Math.Abs(s[i] - s[k]) < 12) return false;
            int atB = (s[2] + s[3]) / 2; if (Math.Abs(f.Fits - 90) < 6 || Math.Abs(atB - 90) < 6 || f.Fits < 58 || f.Fits > 122 || atB < 58 || atB > 122) return false;
            bool Ok(double v) { var (_, b, c, d) = Corners(f, v); if (double.IsNaN(c.x) || Math.Abs(c.x) > 5.4 || c.y > 4.9 || c.y < -4.6 || Math.Abs(d.x) > 5.5 || d.y > 4.9) return false; var a = Corners(f, v).a; return EuclidBoard.Angle(a, b, c) < 150 && EuclidBoard.Angle(b, c, d) < 150 && EuclidBoard.Angle(c, d, a) < 150 && EuclidBoard.Angle(c, d, a) > 35; }
            f.Low = f.High = f.Fits; while (f.Low > f.Fits - 26 && Ok(f.Low - 1)) f.Low--; while (f.High < f.Fits + 26 && Ok(f.High + 1)) f.High++; if (f.Fits - f.Low < 8 || f.High - f.Fits < 8) return false;
            f.Start = Random.Next(2) == 0 ? f.Low + 1 : f.High - 1; return true;
        }

        /// <summary>The corners when the angle at A is v degrees. AB lies at the bottom and never moves.</summary>
        static ((double x, double y) a, (double x, double y) b, (double x, double y) c, (double x, double y) d) Corners(Frame f, double v)
        {
            double h = f.Arcs[0] * Math.PI / 360, low = -Radius * Math.Cos(h), half = Radius * Math.Sin(h), q = f.Rod(1), r = f.Rod(2), s = f.Rod(3); var a = (x: -half, y: low); var b = (x: half, y: low); var d = (x: a.x + s * Math.Cos(v * Math.PI / 180), y: a.y + s * Math.Sin(v * Math.PI / 180));
            double w = EuclidBoard.Length(b, d), along = (w * w + q * q - r * r) / (2 * w), up = Math.Sqrt(q * q - along * along), ux = (d.x - b.x) / w, uy = (d.y - b.y) / w;       // C lies on the other side of BD
            return (a, b, (b.x + ux * along + uy * up, b.y + uy * along - ux * up), d);
        }

        void Take()
        {
            var f = frames[now]; t.Min = f.Low; t.Max = f.High; t.Value = done.Contains(now) ? f.Fits : f.Start;
            Message = done.Count == 3 ? "All three frames fit. What is the same for the angles of every frame? Go to the questions." : done.Contains(now) ? "This frame fits. Take the next one." : $"Frame {now + 1}. Push the frame until C lies on the circle. Then press Record.";
        }
        bool Free => view == View.Frame || view == View.Hidden;
        bool Fits => t.Value == frames[now].Fits;
        /// <summary>How far C is outside the circle.</summary>
        double Gap { get { var c = EuclidBoard.Through(A.At, B.At, D.At); return EuclidBoard.Length(C.At, (c.x, c.y)) - c.r; } }

        protected override Cell[] Measure()
        {
            if (view != View.Frame) { Message = "Go back to your frames first."; return null; }
            if (!Fits) { Message = Gap > 0 ? "C is still outside the circle. Look at the angles while you push." : "C is still inside the circle. Look at the angles while you push."; return null; }
            if (!done.Add(now)) { Message = "This frame is recorded already."; return null; }
            Message = now < 2 ? "It fits. Compare the angles at A and C, and the angles at B and D. Then press Next frame." : "All three frames fit. What is the same for the angles of every frame?";
            return new Cell[] { now + 1, atA.Size, atB.Size, atC.Size, atD.Size, "on the circle" };
        }

        protected override void Tick(double dt)
        {
            bool proof = view == View.Proof, exterior = view == View.Exterior, rider = view == View.Rider;
            if (Free) { var (a, b, c, d) = Corners(frames[now], t.Value); A.To(a); B.To(b); C.To(c); D.Rim = turn; turn.X = a.x; turn.Y = a.y; turn.R = frames[now].Rod(3); D.Place(); var o = EuclidBoard.Through(A.At, B.At, D.At); hoop.X = o.x; hoop.Y = o.y; hoop.R = o.r; }
            else
            {
                D.Rim = null; hoop.X = hoop.Y = 0; hoop.R = Radius;
                // In the exterior view the angle at D is 2y + the number, as in the question. In the last view AB is a diameter.
                double size = 2 * y + plusD; double[] at = proof ? new[] { 215.0, 325, 40, 118 } : exterior ? new[] { 212, 212 + 98.0, 212 + 98 + (2 * size - 98), 150 } : new[] { 180.0, 360, 2 * p, 2 * p + (180 - 2 * p) * 0.45 };
                if (exterior) at[3] = at[2] + (212 + 360 - at[2]) * 0.52;
                A.To(hoop.Rim(at[0])); B.To(hoop.Rim(at[1])); C.To(hoop.Rim(at[2])); D.To(hoop.Rim(at[3]));
            }
            bool on = Free && Fits; hoop.Visible = view != View.Hidden || shown; hoop.Line.Colour = Free && view == View.Frame || shown ? (on ? "059669" : EuclidBoard.Purple) : EuclidBoard.Purple; C.Spot.Colour = Free ? (view == View.Hidden && !shown ? EuclidBoard.Ink : on ? "059669" : "D97706") : EuclidBoard.Ink; C.Spot.Pixels = Free ? 7 : 5;
            O.Visible = proof || rider; ob.Visible = od.Visible = o1.Visible = o2.Visible = proof; E.Visible = be.Visible = ext.Visible = exterior; E.To(B.X + (B.X - A.X) * 0.42, B.Y + (B.Y - A.Y) * 0.42); diagonal.Visible = cab.Visible = acb.Visible = rider; diameter.Visible = rider; O.Side = proof ? 100 : rider ? 270 : (double?)null;
            // O₁ is the angle on the arc BCD, which is twice A, and O₂ is the other one.
            double bod = EuclidBoard.Angle(B.At, O.At, D.At), twiceA = 2 * EuclidBoard.Angle(D.At, A.At, B.At); o1.Reflex = proof && Math.Abs(bod - twiceA) > 1; o2.Reflex = proof && !o1.Reflex;
            atA.Visible = Free || proof; atC.Visible = Free || proof; atB.Visible = Free; atD.Visible = Free || exterior || rider; atA.Text = proof ? () => "`hat(A)`" : (Func<string>)null; atC.Text = proof ? () => "`hat(C)`" : (Func<string>)null; atD.Text = exterior ? () => $"`{Sum((2, "y"), (plusD, "°"))}`" : rider ? () => "?" : (Func<string>)null;
            var pins = new[] { A, B, C, D }; for (int i = 0; i < 4; i++) { board.Lay(rods[i], "Rod", pins[i], pins[(i + 1) % 4]); bolts[i].At = new V3(pins[i].X, pins[i].Y, i % 2 * 0.002); }
            board.Update();
        }

        // ---- the questions
        bool shown;
        Action Look(View to, string say, Action also = null) => () => { view = to; shown = false; if (now > 2 && to == View.Frame) now = 2; also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture about the angles", Marks = 1, Level = 1, Ask = "Look at the frames that fit on the circle. What is true for all of them?",
                Options = new[] { "`hat(A) + hat(C) = 180°` and `hat(B) + hat(D) = 180°`", "`hat(A) = hat(C)` and `hat(B) = hat(D)`", "`hat(A) + hat(B) = 180°` and `hat(C) + hat(D) = 180°`", "All four angles are 90°." },
                Why = "The opposite angles of a cyclic quadrilateral are supplementary. Next you prove it."
            });
            Questions.Add(new Question
            {
                Concept = "Proof: opposite angles of a cyclic quadrilateral", Marks = 5, Level = 1, Ask = "ABCD is a cyclic quadrilateral in a circle with centre O. Prove that `hat(A) + hat(C) = 180°`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"Draw OB and OD. | {R.Construction}", "`hat(O)_1 = 2 hat(A)` | [0]", "`hat(O)_2 =` [1] | same reason", "`hat(O)_1 + hat(O)_2 = 360°` | [2]", "`:. 2 hat(A) + 2 hat(C) =` [3] |", "`:. hat(A) + hat(C) = 180°` |", "`:. hat(B) + hat(D) = 360° - 180° = 180°` | [4]" },
                    All = new[]
                    {
                        new Gap(R.AtCentre, R.SameSeg, R.ExtAngle) { Help = "O₁ is at the centre and A is at the circumference, on the same arc." }, new Gap("`2 hat(C)`", "`hat(C)`", "`180° - hat(C)`") { Help = "O₂ and C stand on the same arc. How are they related?" },
                        new Gap(R.RoundPoint, R.StraightLine, R.QuadSum) { Help = "Go around the point O once." }, new Gap("`360°`", "`180°`", "`90°`") { Help = "Put 2A and 2C in the place of O₁ and O₂." },
                        new Gap(R.QuadSum, R.AngleSum, R.RoundPoint) { Help = "Think of all four angles of ABCD together." }
                    }
                },
                Why = $"The reason in an exam is \"{R.OppCyclic}\".",
                Show = Look(View.Proof, "O₁ and the angle at A stand on the same arc BCD. What about O₂ and the angle at C?")
            });
            Questions.Add(new Question
            {
                Concept = "Exterior angle of a cyclic quadrilateral", Marks = 2, Level = 2, Unit = "°", Ask = $"ABCD is a cyclic quadrilateral. AB is produced to E. `C hat(B) E = {Sum((3, "y"), (plusExt, "°"))}` and `hat(D) = {Sum((2, "y"), (plusD, "°"))}`. Calculate `y`.",
                Reply = Reply.Exact($"{y}"), Slips = { new Slip { Code = "added-to-180", Typed = () => new Fraction(180 - plusExt - plusD, 5).ToString(), Help = "The angle inside at B and the angle at D add up to 180°. But CBE is outside the quadrilateral." } },
                Working = () => new[] { $"`{Sum((3, "y"), (plusExt, "°"))} = {Sum((2, "y"), (plusD, "°"))}` ({R.ExtCyclic})", $"`y = {y}°`" },
                Show = Look(View.Exterior, "The green angle is outside at B. Which angle of the quadrilateral lies opposite B?")
            });
            Questions.Add(new Question
            {
                Concept = "When is a quadrilateral cyclic?", Marks = 3, Level = 3, Ask = "You don't know if ABCD is cyclic. Which facts, each on its own, prove that it is? Choose all of them.", Rights = new[] { 0, 1, 2 },
                Options = new[] { "`hat(A) + hat(C) = 180°`", "The exterior angle at B is equal to `hat(D)`.", "C and D are on the same side of AB, and `A hat(C) B = A hat(D) B`.", "`hat(A) = hat(C)`", "`hat(A) + hat(B) = 180°`" },
                Why = $"The reasons are \"{R.ConverseOppCyclic}\", \"{R.ConverseExtCyclic}\" and \"{R.ConverseSameSeg}\".",
                Slips = { new Slip { Option = 3, Code = "opposite-equal", Help = "Equal opposite angles belong to a parallelogram. Which sum did you see in your table?" }, new Slip { Option = 4, Code = "co-interior", Help = "A and B are next to each other. Their sum says that two sides are parallel." } }
            });
            Questions.Add(new Question
            {
                Concept = "Make a frame cyclic", Marks = 2, Level = 3, Uses = new[] { "t" }, Ask = "Press Show me first. The circle is hidden. Push the new frame until it is cyclic. Use only the angles. Then check your drawing.",
                Check = () => now == 3 && Fits ? Verdict.Right() : Verdict.Wrong(now != 3 ? "old-frame" : Math.Abs(t.Value - frames[3].Fits) <= 2 ? "nearly" : "not-supplementary", now != 3 ? "Press Show me first, and then move the new frame." : $"Now `hat(A) + hat(C) = {Num(Turned(3), 0)}°`. What must it be?"),
                Solve = () => { view = View.Hidden; now = 3; Take(); t.Value = frames[3].Fits; }, Why = $"`hat(A) + hat(C) = 180°`, so ABCD is cyclic ({R.ConverseOppCyclic}).",
                Show = Look(View.Hidden, "You can't see the circle. Which sum tells you that C is on it?", () => { now = 3; Take(); }), Prove = Look(View.Hidden, "Here is the circle again. All four corners lie on it.", () => { now = 3; Take(); t.Value = frames[3].Fits; shown = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Cyclic quadrilateral with a diameter", Marks = 3, Level = 3, Unit = "°", Ask = $"ABCD is a cyclic quadrilateral, and AB is a diameter of the circle. `C hat(A) B = {p}°`. Calculate `A hat(D) C`.",
                Reply = Reply.Exact($"{90 + p}"), Slips = { new Slip { Code = "stopped-at-b", Typed = () => $"{90 - p}", Help = "That is the angle at B. What do you know about B and D?" }, new Slip { Code = "supplement-of-a", Typed = () => $"{180 - p}", Help = "The angle CAB is only a part of the angle at A. And A is not opposite D." } },
                Working = () => new[] { $"`A hat(C) B = 90°` ({R.SemiCircle})", $"`hat(B) = 180° - 90° - {p}° = {90 - p}°` ({R.AngleSum})", $"`A hat(D) C = 180° - {90 - p}° = {90 + p}°` ({R.OppCyclic})" },
                Show = Look(View.Rider, "AB is a diameter. What does it tell you about the angle ACB?")
            });
        }
        double Turned(int k) { var (a, b, c, d) = Corners(frames[k], t.Value); return EuclidBoard.Angle(d, a, b) + EuclidBoard.Angle(b, c, d); }
    }
}
