using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// A cloth in the shape of a right-angled triangle is cut from the right angle A to D on the longest side. The learner looks for
    /// the cut that makes two pieces with the same shape as the whole cloth, and turns the pieces over to test it. From the three
    /// similar triangles follows the theorem of Pythagoras. On the board BC is 10 units, and the cloth is 100 cm long.
    /// </summary>
    public class PythagorasSimilar : MathsActivity
    {
        enum View { Cut, Proof, Squares, Frame }
        View view; int foot; bool seen;                      // BD in cm, when AD is perpendicular to BC
        int p, q, ka, kb;                                    // the numbers of the questions
        int[] sides; string[] names; double given; int known; bool shown;   // the converse: the two short sides and the longest side; the names at the left, at the right and at the 90°; the angle that is given
        LabSlider d, one, two, m; EuclidBoard board; EuclidPin B, C, A, D; EuclidBand whole, cut; EuclidPiece cloth; EuclidAngle atA, atB, c1, c2, d1, d2; Shape left, rest, leftEdge, restEdge; readonly EuclidPin[] corner = new EuclidPin[3]; EuclidPiece frame; EuclidBand edge; EuclidAngle atGiven, atOther, atRight; readonly EuclidLength[] lengths = new EuclidLength[3]; readonly EuclidPin[] far = new EuclidPin[8]; readonly EuclidPiece[] squares = new EuclidPiece[4]; readonly Name[] areas = new Name[4];

        public override string Id => "pythagoras-similar";
        public override string Title => "One cut, three triangles";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Cut a right-angled triangle into two triangles with the same shape, and prove the theorem of Pythagoras with them.";
        public override string[] Method => new[]
        {
            "Zinhle has a cloth ABC with a right angle at A. One straight cut from A to D makes two triangles.",
            "Zinhle wants both pieces to have the same shape as the whole cloth. Move D to find the cut.",
            "Test it: turn the blue piece over, and lay it in the corner B. Do the same with the red piece in the corner C.",
            "The edge of each piece must be parallel to a side of the whole cloth.",
            "Then look at the squares on the three sides. The rectangles below have the same colours."
        };
        public override string Model => "The cloth is flat and does not stretch, and the cut has no width. The angles are rounded to one decimal place.";
        public override string[] DataSheet => new[] { "`tri ABC ||| tri DEF` means that `hat(A) = hat(D)`, `hat(B) = hat(E)`, `hat(C) = hat(F)` and `AB/DE = BC/EF = AC/DF`.", "Pythagoras: in a right-angled triangle, the square on the longest side is equal to the sum of the squares on the other two sides." };

        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; Choose(); board = new EuclidBoard(Scene, -6.1, 6.1, -5.3, 5.3) { Top = 62, Bottom = 58 };
            left = Scene.Shape("60A5FA"); rest = Scene.Shape("F87171"); leftEdge = Scene.Shape("1D4ED8"); restEdge = Scene.Shape("B91C1C");
            d = Slider("d", "D on the side BC", 10, 90, 1, 50, "cm", () => { one.Value = two.Value = 0; seen = false; Message = Task; }); d.Format = v => "BD = " + Num(v, 0) + " cm"; d.Visible = () => view == View.Cut;
            one = Slider("one", "Turn the blue piece over", 0, 180, 5, 0, "°", () => Message = Task); two = Slider("two", "Turn the red piece over", 0, 180, 5, 0, "°", () => Message = Task); one.Visible = two.Visible = () => view == View.Cut;
            m = Slider("m", "Another right-angled triangle", 20, 80, 1, foot, "cm"); m.Format = v => "BD = " + Num(v / 10, 1) + " cm"; m.Visible = () => view == View.Squares;
            Button("squares", "Look at the squares", () => { view = View.Squares; m.Value = foot; Message = "The square on AB and the blue rectangle have the same area. Move the slider: is it always so?"; }, true).Visible = () => view == View.Cut && seen;
            Button("back", "Back to the cloth", () => { view = View.Cut; Message = Task; }, true).Visible = () => view != View.Cut;

            B = board.Pin("B", -5, -2.6); C = board.Pin("C", 5, -2.6); A = board.Pin("A", 0, 2); D = board.OnLine(B, C, "D", 3, EuclidBoard.Red); board.Slide(D, d); D.Unit = 0.1;
            for (int i = 0; i < 8; i++) { far[i] = board.Pin("", 0, 0); far[i].Visible = false; }
            cloth = board.Piece("FDF1D6", B, C, A); cloth.Thick = 0.015; whole = board.Band(EuclidBoard.Ink, B, C, A, B); cut = board.Band(EuclidBoard.Ink, A, D); whole.Line.Pixels = 3; cut.Line.Pixels = 3;
            atA = board.Angle(A, B, C, EuclidBoard.Blue); atB = board.Angle(B, C, A, EuclidBoard.Red); c1 = board.Angle(B, A, D, EuclidBoard.Red); c2 = board.Angle(D, A, C, EuclidBoard.Blue); d1 = board.Angle(B, D, A, EuclidBoard.Green); d2 = board.Angle(A, D, C, EuclidBoard.Green); d1.Text = d2.Text = () => ""; atA.Reach = atB.Reach = c1.Reach = c2.Reach = 28; atB.Arcs = c1.Arcs = 2;
            squares[0] = board.Piece("93C5FD", B, A, far[0], far[1]); squares[1] = board.Piece("FCA5A5", A, C, far[2], far[3]); squares[2] = board.Piece("93C5FD", B, D, far[4], far[5]); squares[3] = board.Piece("FCA5A5", D, C, far[6], far[4]); foreach (var s in squares) s.Thick = 0.015;
            Func<string>[] of = { () => $"`{Num(m.Value, 0)}`", () => $"`{Num(100 - m.Value, 0)}`", () => $"`{Num(m.Value, 0)}`", () => $"`{Num(100 - m.Value, 0)}`" }; for (int i = 0; i < 4; i++) { areas[i] = board.Plane.Name(of[i](), 0, 0, 90); areas[i].Middle = true; areas[i].Sign.Card = false; } texts = of;

            for (int i = 0; i < 3; i++) corner[i] = board.Pin(names[i], 0, 0); var ends = new[] { (0, 2), (1, 2), (0, 1) }; frame = board.Piece("FDE68A", corner); frame.Thick = 0.015; edge = board.Band(EuclidBoard.Ink, corner[0], corner[1], corner[2], corner[0]);
            for (int i = 0; i < 3; i++) { int v = sides[i]; lengths[i] = board.Length(corner[ends[i].Item1], corner[ends[i].Item2], () => $"{v} cm"); } lengths[1].Other = lengths[2].Other = true;
            atGiven = board.Angle(corner[1 - known], corner[known], corner[2], EuclidBoard.Blue); atGiven.Places = 1; atOther = board.Angle(corner[known], corner[1 - known], corner[2], EuclidBoard.Purple, () => "?"); atRight = board.Angle(corner[0], corner[2], corner[1], EuclidBoard.Green, () => "");

            Chips();
            Formula = () => view == View.Cut ? (Same ? "`tri BDA ||| tri BAC ||| tri ADC`" : "Same shape as the cloth?") : view == View.Proof ? "`AD perp BC` and `B hat(A) C = 90°`" : view == View.Frame ? "Is there an angle of 90°?" : $"`AB^2 + AC^2 = {Num(m.Value, 0)} + {Num(100 - m.Value, 0)} = BC^2`";
            Message = Task; Ask();
        }
        Func<string>[] texts;
        static double Size(EuclidAngle g) => g.Size;
        View chips = View.Frame;
        /// <summary>The readings for this view.</summary>
        void Chips()
        {
            if (chips == view) return; chips = view; Readings.Clear();
            if (view == View.Cut) { Read("Angles of the cloth", () => $"{Num(Size(atA), 1)}°, {Num(Size(atB), 1)}°, 90°"); Read("Angles at D", () => $"{Num(Size(d1), 1)}° and {Num(Size(d2), 1)}°"); }
            if (view == View.Squares) { Read("BD", () => $"{Num(m.Value / 10, 1)} cm"); Read("DC", () => $"{Num(10 - m.Value / 10, 1)} cm"); Read("BC", () => "10 cm"); }
        }

        void Choose()
        {
            do foot = Random.Next(26, 75); while (Math.Abs(foot - 50) < 6);
            (p, q) = new[] { (4, 9), (4, 16), (9, 16), (2, 8), (3, 12), (1, 9), (5, 20), (8, 18), (9, 4), (16, 4), (8, 2), (12, 3), (20, 5), (18, 8), (3, 27), (1, 4) }[Random.Next(16)];
            sides = new[] { new[] { 6, 8, 10 }, new[] { 5, 12, 13 }, new[] { 9, 12, 15 }, new[] { 8, 15, 17 }, new[] { 7, 24, 25 }, new[] { 12, 16, 20 }, new[] { 10, 24, 26 }, new[] { 20, 21, 29 } }[Random.Next(8)]; if (Random.Next(2) == 0) sides = new[] { sides[1], sides[0], sides[2] };
            names = new[] { "P", "Q", "R" }.OrderBy(_ => Random.Next()).ToArray(); known = Random.Next(2); given = Math.Round(Math.Atan2(sides[1 - known], sides[known]) * 180 / Math.PI, 1);
            do { ka = Random.Next(1, 6); kb = Random.Next(1, 6); } while (ka == kb || Gcd(ka, kb) != 1);
        }
        bool Same => d.Value == foot;
        string Task => seen ? "Both pieces fit. This cut makes triangles with the same shape as the cloth. Now look at the squares." : Same && one.Value == 180 && two.Value == 180 ? Fit() : one.Value > 0 || two.Value > 0 ? (one.Value < 180 && one.Value > 0 || two.Value < 180 && two.Value > 0 ? "The piece turns over. Turn it all the way, to 180°." : Same ? "This edge is parallel to a side of the cloth. Test the other piece too." : "The edge of the piece is not parallel to the side of the cloth. Try another cut.") : "Compare the angles of the pieces with the angles of the cloth. Move D, and then turn the pieces over.";
        string Fit() { seen = true; return "Both pieces fit. This cut makes triangles with the same shape as the cloth. Now look at the squares."; }

        // ---- the pieces of cloth, which turn over in space
        /// <summary>Turns a point about the line through a corner that divides its angle into equal parts. The piece comes towards the viewer.</summary>
        static V3 Turned(V3 at, V3 corner, V3 axis, double degrees)
        { V3 v = at - corner, along = axis * V3.Dot(axis, v), up = v - along, side = V3.Cross(axis, up); double a = degrees * Math.PI / 180; if (side.Z > 0) side = side * -1; return corner + along + up * Math.Cos(a) + side * Math.Sin(a); }
        static void Slab(Shape s, Shape edge, V3[] at, double lift)
        {
            var n = V3.Cross(at[1] - at[0], at[2] - at[0]).Unit * 0.006; var move = new V3(0, 0, -lift); var all = at.Select(v => v + n + move).Concat(at.Select(v => v - n + move)).ToArray(); s.Set(all, new[] { 0, 1, 2, 3, 5, 4 });
            move = new V3(0, 0, -lift - 0.03); edge.Tubes(new[] { (IList<V3>)new[] { at[0] + move, at[1] + move, at[2] + move, at[0] + move } }, 0.045, 6);
        }

        string drawn = "";
        protected override void Tick(double dt)
        {
            Chips(); bool cutting = view == View.Cut, proof = view == View.Proof, sq = view == View.Squares, framed = view == View.Frame; double share = (sq ? m.Value : foot) / 100, wide = sq ? 4.4 : 10, low = sq ? -0.75 : -2.6; B.To(-wide / 2, low); C.To(wide / 2, low); A.To(-wide / 2 + share * wide, low + Math.Sqrt(share * (1 - share)) * wide);
            D.Slider = cutting ? d : null; D.Unit = 0.1; if (!cutting) D.Along = share * wide; D.Place(); D.Side = 270; A.Side = 90; B.Side = sq ? 200 : 215; C.Side = sq ? -20 : -35;
            atA.Visible = atB.Visible = c1.Visible = c2.Visible = d1.Visible = cutting || proof; d2.Visible = d1.Visible && Math.Abs(d1.Size - 90) > 1e-6; d1.Reach = d2.Reach = 20; bool flat = one.Value == 0 && two.Value == 0; c1.Visible &= !cutting || one.Value == 0; c2.Visible &= !cutting || two.Value == 0; if (cutting && !flat) { d1.Visible = d2.Visible = false; }
            Func<string> none = () => ""; atA.Text = atB.Text = c1.Text = c2.Text = proof ? none : null; if (proof) { c1.Text = () => "`hat(A)_1`"; c2.Text = () => "`hat(A)_2`"; }
            left.Visible = rest.Visible = leftEdge.Visible = restEdge.Visible = cutting || proof; cloth.Visible = sq || cutting && !flat; whole.Visible = A.Visible = B.Visible = C.Visible = D.Visible = !framed;
            frame.Visible = edge.Visible = atGiven.Visible = atOther.Visible = framed; atRight.Visible = framed && shown; foreach (var l in lengths) l.Visible = framed;
            if (framed)
            {
                double k = 9.6 / sides[2], along = (double)sides[0] * sides[0] / sides[2], high = (double)sides[0] * sides[1] / sides[2]; corner[0].To(-4.8, -2.2); corner[1].To(4.8, -2.2); corner[2].To(-4.8 + along * k, -2.2 + high * k); corner[0].Side = 215; corner[1].Side = -35; corner[2].Side = 90;
            }
            foreach (var c in corner) c.Visible = framed;
            if (cutting || proof)
            {
                double t1 = cutting ? one.Value : 0, t2 = cutting ? two.Value : 0; string key = $"{A.X} {D.X} {t1} {t2}"; V3 P(EuclidPin x) => new V3(x.X, x.Y, 0);
                if (key != drawn)
                {
                    drawn = key; V3 a = P(B), b = P(C), c = P(A), e = P(D); V3 u = ((c - a).Unit + (b - a).Unit).Unit, w = ((c - b).Unit + (a - b).Unit).Unit;
                    Slab(left, leftEdge, new[] { a, Turned(e, a, u, t1), Turned(c, a, u, t1) }, t1 > 0 ? 0.03 : 0.012); Slab(rest, restEdge, new[] { b, Turned(e, b, w, t2), Turned(c, b, w, t2) }, t2 > 0 ? t1 > 0 ? 0.05 : 0.03 : 0.012);
                }
            }
            foreach (var s in squares) s.Visible = sq; foreach (var a in areas) a.Visible = sq; cut.Visible = proof || sq || cutting && flat;
            if (sq)
            {   // the squares stand on the outside of the triangle
                double ux = A.X - B.X, uy = A.Y - B.Y, vx = C.X - A.X, vy = C.Y - A.Y; far[0].To(A.X - uy, A.Y + ux); far[1].To(B.X - uy, B.Y + ux); far[2].To(C.X - vy, C.Y + vx); far[3].To(A.X - vy, A.Y + vx); far[4].To(D.X, low - wide); far[5].To(B.X, low - wide); far[6].To(C.X, low - wide);
                for (int i = 0; i < 4; i++) { areas[i].To(squares[i].Pins.Average(x => x.X), squares[i].Pins.Average(x => x.Y)); areas[i].Text = texts[i](); }
            }
            board.Update();
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; also?.Invoke(); Message = say; };
        string Between(int i, int j) => string.CompareOrdinal(names[i], names[j]) < 0 ? names[i] + names[j] : names[j] + names[i];

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The cut that keeps the shape", Marks = 1, Level = 1, Ask = "Which cut from A gives two triangles that are both similar to `tri ABC`?",
                Options = new[] { "The cut with `AD perp BC`", "The cut to the midpoint of BC", "The cut that divides the angle at A into two equal parts", "Every cut from A" }, Why = "Each piece needs a right angle, because the whole cloth has one. Then the third angles are equal too.",
                Slips = { new Slip { Option = 3, Code = "every-cut", Help = "Turn a piece over after another cut. Is its edge parallel to the side of the cloth?" } },
                Show = Look(View.Cut, "Move D and look at the angles. Which angles must a piece have to be similar to the cloth?"), Prove = Look(View.Cut, "Both pieces fit into the corners of the cloth. Their edges are parallel to the sides AC and AB, so all the angles are equal.", () => { d.Value = foot; one.Value = two.Value = 180; seen = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Prove that the three triangles are similar", Marks = 3, Level = 2, Ask = "In `tri ABC`, `B hat(A) C = 90°` and `AD perp BC`. Prove that `tri BDA ||| tri BAC ||| tri ADC`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`hat(B) = hat(B)` | [0]", "`B hat(D) A = B hat(A) C = 90°` | given", "`:. hat(A)_1 = hat(C)` | [1]", "`:. tri BDA |||` [2] | [3]", $"In the same way, `tri ADC ||| tri BAC` | {R.Equiangular}", "`:. tri BDA ||| tri ADC` | both are similar to `tri BAC`" },
                    All = new[]
                    {
                        new Gap(R.Common, R.VertOpp, R.OppEqualSides) { Help = "It is the same angle in both triangles." }, new Gap(R.AngleSum, R.ExtAngle, R.StraightLine) { Help = "Two angles are equal. Why must the third angles be equal?" },
                        new Gap("`tri BAC`", "`tri ABC`", "`tri CAB`") { Help = "Write the letters in the order of the equal angles: B first, then the corner with 90°." },
                        new Gap(R.Equiangular, R.SidesInProp, R.AAS) { Help = "You proved that the three angles are equal. You know nothing yet about the sides." }
                    }
                },
                Why = "The order of the letters shows which angles are equal: B with B, D with A, and A with C.",
                Show = Look(View.Proof, "Look at the blue piece and at the whole cloth. Which angle do they share?")
            });
            Questions.Add(new Question
            {
                Concept = "Prove Pythagoras with similar triangles", Marks = 3, Level = 3, Ask = "`tri BDA ||| tri BAC` and `tri ADC ||| tri BAC`. Use this to prove that `AB^2 + AC^2 = BC^2`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`BD/AB =` [0] | [1]", "`:. AB^2 =` [2] |", $"In the same way, `DC/AC = AC/BC` | {R.Similar}", "`:. AC^2 =` [3] |", "`:. AB^2 + AC^2 = BC(BD + DC)` |", "`= BC * BC = BC^2` | `BD + DC = BC`" },
                    All = new[]
                    {
                        new Gap("`AB/BC`", "`BC/AB`", "`AD/AC`") { Help = "Take both sides of a ratio from the triangles in the same order: small triangle above, whole triangle below." }, new Gap(R.Similar, R.Equiangular, R.SidesInProp) { Help = "You know already that the triangles are similar. Now you use that fact to write a ratio of their sides." }, new Gap("`BD * BC`", "`BD * DC`", "`AD * BC`") { Help = "Multiply both sides by AB and by BC." },
                        new Gap("`DC * BC`", "`BD * DC`", "`AD * BC`") { Help = "Multiply both sides by AC and by BC." }
                    }
                },
                Why = "Similar triangles give equal ratios, and equal ratios give equal products. The two products together make BC².",
                Show = Look(View.Proof, "The blue triangle and the whole triangle share the angle at B. Which sides belong together?"), Prove = Look(View.Squares, "The square on AB is as large as the blue rectangle, `BD * BC`. The square on AC is as large as the red one, `DC * BC`. The two rectangles make the square on BC.", () => m.Value = foot)
            });
            Questions.Add(new Question
            {
                Concept = "The height on the longest side", Marks = 2, Level = 2, Unit = "cm", Ask = $"In `tri ABC`, `B hat(A) C = 90°` and `AD perp BC`. `BD = {p}` cm and `DC = {q}` cm. Calculate AD.",
                Reply = Reply.Exact(Root(p * q)), Slips = { new Slip { Code = "not-the-root", Typed = () => $"{p * q}", Help = "That is AD². Take the square root." }, new Slip { Code = "average", Typed = () => new Fraction(p + q, 2).ToString(), Help = "AD is not halfway between BD and DC. Use the ratio of the sides." } },
                Working = () => new[] { $"`tri BDA ||| tri ADC`, so `BD/AD = AD/DC` ({R.Similar})", $"`AD^2 = BD * DC = {p} * {q} = {p * q}`", $"`AD = {Root(p * q)}` cm" }, Why = "For every right-angled triangle with this height, `AD^2 = BD * DC`.",
                Show = Look(View.Proof, "Compare the blue triangle with the red one. AD is a side of both.")
            });
            Questions.Add(new Question
            {
                Concept = "A side from similar triangles", Marks = 2, Level = 3, Unit = "cm", Ask = $"In the same triangle, with `BD = {p}` cm and `DC = {q}` cm, calculate AC. If the answer is not a whole number, leave it in simplest surd form.",
                Reply = Reply.Exact(Root(q * (p + q)), simplest: true), Slips = { new Slip { Code = "wrong-part", Typed = () => Root(p * (p + q)), Help = "That is AB. Which part of BC touches C?" }, new Slip { Code = "used-height", Typed = () => Root(p * q), Help = "That is AD, the height. AC is the longest side of the triangle ADC." }, new Slip { Code = "not-the-root", Typed = () => $"{q * (p + q)}", Help = "That is AC². Take the square root." } },
                Working = () => new[] { $"`AC^2 = DC * BC` ({R.Similar})", $"`= {q} * {p + q} = {q * (p + q)}`", $"`AC = {Root(q * (p + q))}` cm" },
                Show = Look(View.Proof, "AC is the longest side of the red triangle. It is also a side of the whole triangle.")
            });
            int a = sides[0], b = sides[1], c = sides[2]; string right = names[2], have = names[known], want = names[1 - known]; var side = new Dictionary<string, int> { [Between(0, 2)] = a, [Between(1, 2)] = b, [Between(0, 1)] = c };
            Questions.Add(new Question
            {
                Concept = "Converse of Pythagoras", Marks = 3, Level = 3, Unit = "°", Ask = $"In `tri PQR`, `PQ = {side["PQ"]}` cm, `QR = {side["QR"]}` cm and `PR = {side["PR"]}` cm. `hat({have}) = {Fixed(given, 1)}°`, correct to one decimal place. First show that the triangle has a right angle. Then calculate `hat({want})` without trigonometry.",
                Reply = Reply.Exact(Num(90 - given, 1)), Slips = { new Slip { Code = "right-angle", Typed = () => "90", Help = "The angle of 90° is opposite the longest side. Which corner is that?" }, new Slip { Code = "only-one-angle", Typed = () => Num(180 - given, 1), Help = "The three angles together are 180°. You also need the angle of 90°." } },
                Working = () => new[] { $"`{Between(0, 2)}^2 + {Between(1, 2)}^2 = {a}^2 + {b}^2 = {c * c}` and `{Between(0, 1)}^2 = {c}^2 = {c * c}`", $"`:. hat({right}) = 90°` ({R.ConversePythagoras})", $"`hat({want}) = 180° - 90° - {Fixed(given, 1)}° = {Num(90 - given, 1)}°` ({R.AngleSum})" },
                Why = "The theorem starts with an angle of 90° and tells you about the squares. The converse starts with the squares and tells you that the angle opposite the longest side is 90°.",
                Show = Look(View.Frame, "Calculate the squares of the three sides. Do two of them add up to the third?", () => shown = false), Prove = Look(View.Frame, $"The squares of the two short sides add up to the square of the longest side. So the angle at {right} is 90°.", () => shown = true)
            });
            Questions.Add(new Question
            {
                Concept = "Ratio of the parts of the longest side", Marks = 2, Level = 4, Ask = $"In another cloth, `B hat(A) C = 90°`, `AD perp BC` and `AB/AC = {ka}/{kb}`. Determine `BD/DC`. Give a fraction or a whole number.",
                Reply = Reply.Exact(new Fraction(ka * ka, kb * kb)), Slips = { new Slip { Code = "ratio-of-sides", Typed = () => new Fraction(ka, kb).ToString(), Help = "That is the ratio of the sides. Divide AB² by AC², and write both with BC." }, new Slip { Code = "upside-down", Typed = () => new Fraction(kb * kb, ka * ka).ToString(), Help = "That is DC divided by BD." } },
                Working = () => new[] { "`AB^2 = BD * BC` and `AC^2 = DC * BC`, so `(AB^2)/(AC^2) = (BD * BC)/(DC * BC) = BD/DC`", $"`BD/DC = {ka}^2/{kb}^2 = {new Fraction(ka * ka, kb * kb)}`" },
                Show = Look(View.Squares, "The blue and the red rectangle have the same height. How do their areas compare with the squares above?", () => m.Value = 60)
            });
        }
    }
}
