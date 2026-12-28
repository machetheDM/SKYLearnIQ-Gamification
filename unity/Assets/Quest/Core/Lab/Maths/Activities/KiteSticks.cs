using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Two bamboo sticks are the diagonals of a paper kite. The learner chooses where they cross, how long BD is and the angle between them, until
    /// the string around their ends has the shape that a customer orders: a parallelogram, a rhombus, a rectangle and a kite. Lengths are in
    /// centimetres. The drawing has another scale for every length of AC, so that it fills the screen. Then come the tests and the properties of quadrilaterals, with their accepted reasons.
    /// </summary>
    public class KiteSticks : MathsActivity
    {
        /// <summary>The length of the stick AC on the board.</summary>
        const double High = 7.6;
        enum View { Sticks, Square, Proof, Rhombus, Broken, Cross }
        enum Form { None, Trapezium, Parallelogram, Rhombus, Rectangle, Square, Kite }
        static readonly string[] Words = { "a shape without a name", "a trapezium", "a parallelogram", "a rhombus", "a rectangle", "a square", "a kite" };
        static readonly Dictionary<Form, (string one, string two)> Paper = new Dictionary<Form, (string, string)> { [Form.Parallelogram] = ("F2B134", "FDE68A"), [Form.Rhombus] = ("7FC8E8", "BFE6F7"), [Form.Rectangle] = ("86D3AE", "C9F0DC"), [Form.Kite] = ("F59E8B", "FBD0C6") };

        Form[] orders; int now; View view; bool glued, shown; readonly List<Form> made = new List<Form>();
        LabSlider ao, bo, od, turn; EuclidBoard board; EuclidPin A, B, C, D, O, E, F, toB, toD; readonly Prop[] sticks = new Prop[3]; Prop knot; readonly EuclidPiece[] paper = new EuclidPiece[4];
        EuclidBand frame, ae, cf, af, ce; EuclidAngle atA, atC, atO, o1, o2, a1, c1, e1, f1, b2, d2; EuclidLength[] sides, halves; EuclidMark[] equal;
        int p, m, n, side, first, second;

        public override string Id => "kite-sticks";
        public override string Title => "Two sticks and a string";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the two diagonals decide which quadrilateral you get, and which facts prove that it is a parallelogram.";
        public override string[] Method => new[]
        {
            "Lerato makes paper kites in Makhanda. Two sticks cross at O, and a string goes around their ends A, B, C and D.",
            "The sticks are the diagonals of the quadrilateral ABCD. Drag O, B and D, and turn the sticks.",
            "Customers order four shapes. Look at the sides and the angles until the shape is right. Then press Record.",
            "Compare the parts of the sticks in your table. What makes a parallelogram? What makes a rhombus or a rectangle?",
            "In the questions you give the reasons that earn marks in an exam."
        };
        public override string Model => "The sticks and the string are lines in the measurements, without a thickness. Real sticks bend in the wind. A real kite also needs a tail and a long string to fly.";
        public override string[] DataSheet => new[]
        {
            "Parallelogram: both pairs of opposite sides are parallel.", "Rhombus: a parallelogram with four equal sides.", "Rectangle: a parallelogram with four angles of 90°.", "Square: a rhombus with four angles of 90°.",
            "Kite: two sides next to each other are equal, and the other two sides are equal too.", "To bisect a line is to divide it into two equal parts."
        };

        protected override void Build()
        {
            Scene.Room = "EuclidKiteShop"; for (int i = 0; i < 3; i++) sticks[i] = Scene.Add("EuclidStick"); knot = Scene.Add("EuclidKnot"); Choose(); board = new EuclidBoard(Scene, -5.3, 5.3, -4.4, 4.5) { Top = 64, Bottom = 62 };
            LabSlider Part(string id, string label, double from, double to) { var s = Slider(id, label, from, to, 2, 20, "cm", Moved); s.Value = from; s.Visible = () => Free; return s; }
            ao = Part("ao", "The sticks cross at O: AO", p / 2 - 12, p / 2 + 12); bo = Part("bo", "Length of BO", p / 2 - 12, p / 2 + 6); od = Part("od", "Length of OD", p / 2 - 12, p / 2 + 6); turn = Slider("turn", "Turn the sticks: angle AOB", 60, 120, 5, 70, "°", Moved); turn.Visible = () => Free;
            Button("back", "Back to my kites", () => { view = View.Sticks; Untie(); Message = Task; }, true).Visible = () => view != View.Sticks;

            A = board.Pin("A", 0, 4); C = board.Pin("C", 0, -4); O = board.OnLine(A, C, "O", 3); toB = board.Pin("", 0, 0); toD = board.Pin("", 0, 0); B = board.OnLine(O, toB, "B", 3); D = board.OnLine(O, toD, "D", 3); foreach (var (pin, s) in new[] { (O, ao), (B, bo), (D, od) }) { board.Slide(pin, s); pin.Unit = High / p; } E = board.Pin("E", 0, 0); F = board.Pin("F", 0, 0); toB.Visible = toD.Visible = false;
            var round = new[] { A, B, C, D }; for (int i = 0; i < 4; i++) { paper[i] = board.Piece("FFFFFF", O, round[i], round[(i + 1) % 4]); paper[i].Lift = -0.45; paper[i].Thick = 0.03; }
            frame = board.Band(EuclidBoard.Ink, A, B, C, D, A); frame.Line.Pixels = 3; ae = board.Band(EuclidBoard.Red, A, E); cf = board.Band(EuclidBoard.Red, C, F); af = board.Dashed(EuclidBoard.Purple, A, F); ce = board.Dashed(EuclidBoard.Purple, C, E); foreach (var x in new[] { ae, cf }) x.Line.Pixels = 3;
            atA = board.Angle(D, A, B, EuclidBoard.Blue); atC = board.Angle(B, C, D, EuclidBoard.Blue); atO = board.Angle(A, O, B, EuclidBoard.Red); atO.Reach = 26;
            Func<string> none = () => ""; o1 = board.Angle(A, O, B, EuclidBoard.Red, none); o2 = board.Angle(C, O, D, EuclidBoard.Red, none); a1 = board.Angle(O, A, B, EuclidBoard.Green, none); c1 = board.Angle(O, C, D, EuclidBoard.Green, none); a1.Arcs = c1.Arcs = 2; e1 = board.Angle(A, E, B, EuclidBoard.Red, none); f1 = board.Angle(C, F, D, EuclidBoard.Red, none); b2 = board.Angle(A, B, E, EuclidBoard.Green, none); d2 = board.Angle(C, D, F, EuclidBoard.Green, none); b2.Reach = d2.Reach = 30;
            sides = Enumerable.Range(0, 4).Select(i => { var l = board.Length(round[i], round[(i + 1) % 4], null, EuclidBoard.Green); l.Text = () => Num(l.Size * p / High, 1); l.Other = true; return l; }).ToArray();
            halves = new[] { board.Length(A, O, () => $"{m} cm", EuclidBoard.Blue), board.Length(B, O, () => $"{n} cm", EuclidBoard.Blue), board.Length(A, B, () => shown ? $"{side} cm" : "?", EuclidBoard.Red) }; halves[2].Other = true;
            equal = new[] { board.Equal(A, O), board.Equal(O, C), board.Equal(B, O, 2), board.Equal(O, D, 2) };

            Read("AO and OC", () => Free ? $"{Num(ao.Value, 0)} and {Num(p - ao.Value, 0)} cm" : view == View.Proof || view == View.Rhombus && shown ? "equal" : "?"); Read("BO and OD", () => Free ? $"{Num(bo.Value, 0)} and {Num(od.Value, 0)} cm" : view == View.Proof || view == View.Rhombus && shown ? "equal" : "?");
            Formula = () => Free ? $"`AO {(HalfA ? "=" : "!=")} OC`, `BO {(HalfB ? "=" : "!=")} OD`, `AC {(Long ? "=" : "!=")} BD`" : view == View.Proof ? "Given: `AO = OC` and `BO = OD`" : view == View.Rhombus ? $"`AC = {2 * m}` cm and `BD = {2 * n}` cm" : view == View.Broken ? $"`A hat(O) B = {first}°`, `B hat(O) C = {second}°`" : "`AB || DC`, `AE perp BD`, `CF perp BD`";
            Table.Columns = new[] { new Column("Shape"), new Column("`AO`", "cm", 0), new Column("`OC`", "cm", 0), new Column("`BO`", "cm", 0), new Column("`OD`", "cm", 0), new Column("`A hat(O) B`", "°", 0) }; Table.Needed = 4;
            Untie(); Message = Task; Ask();
        }

        void Choose()
        {
            p = 56 + 4 * Random.Next(6); orders = new[] { Form.Parallelogram }.Concat(new[] { Form.Rhombus, Form.Rectangle }.OrderBy(_ => Random.Next())).Concat(new[] { Form.Kite }).ToArray();
            (m, n, side) = new[] { (15, 20, 25), (20, 15, 25), (18, 24, 30), (24, 18, 30), (21, 28, 35), (28, 21, 35), (24, 32, 40), (20, 21, 29), (21, 20, 29), (16, 30, 34), (30, 16, 34), (24, 10, 26) }[Random.Next(12)];
            do first = 52 + Random.Next(77); while (Math.Abs(first - 90) < 6); second = 180 - first + (Random.Next(2) == 0 ? 0 : (Random.Next(2) == 0 ? 1 : -1) * (2 + Random.Next(3)));
        }

        // ---- the sticks
        bool Free => view == View.Sticks || view == View.Square;
        bool HalfA => 2 * ao.Value == p;
        bool HalfB => bo.Value == od.Value;
        bool Long => bo.Value + od.Value == p;
        /// <summary>The shape, from the sticks alone. It gives the most special name.</summary>
        Form Now
        {
            get
            {
                bool right = turn.Value == 90; if (HalfA && HalfB) return right && Long ? Form.Square : right ? Form.Rhombus : Long ? Form.Rectangle : Form.Parallelogram;
                if (right && (HalfA || HalfB)) return Form.Kite; double oc = p - ao.Value; return ao.Value * od.Value == oc * bo.Value || ao.Value * bo.Value == oc * od.Value ? Form.Trapezium : Form.None;
            }
        }
        string Task => now > 3 ? "All four kites are ready. Compare the parts of the sticks in your table. Then go to the questions." : $"Order {now + 1}: {Words[(int)orders[now]]}. " + (now == 0 ? "Drag O, B and D, or turn the sticks. Press Record when the shape is right." : "Change as little as you can. Then press Record.");
        /// <summary>Sticks that make no special shape: they don't bisect each other, and they don't cross at 90°.</summary>
        void Untie() { ao.Value = p / 2 - 8; bo.Value = p / 2 - 6; od.Value = p / 2 + 4; turn.Value = 70; glued = shown = false; }
        void Moved() { if (glued) Message = Task; glued = shown = false; }

        protected override Cell[] Measure()
        {
            if (view != View.Sticks) { Message = "Go back to your kites first."; return null; }
            if (now > 3 || glued) { Message = now > 3 ? Task : "This kite is ready. Change the sticks for the next order. " + Task; return null; }
            var want = orders[now]; var got = Now; if (got != want) { Message = Hint(want, got); return null; }
            made.Add(want); now++; glued = true; string word = Words[(int)want]; Message = $"Yes, this is {word}. " + (now > 3 ? Task : "Look at the parts of the sticks. " + Task);
            return new Cell[] { char.ToUpperInvariant(word[2]) + word.Substring(3), ao.Value, p - ao.Value, bo.Value, od.Value, turn.Value };
        }

        /// <summary>Says what is wrong with the sides or the angles that the learner sees, and never how to move the sticks.</summary>
        string Hint(Form want, Form got)
        {
            string S(int i) => Num(sides[i].Size * p / High, 1); bool parm = got == Form.Parallelogram || got == Form.Rhombus || got == Form.Rectangle || got == Form.Square;
            if (want == Form.Kite) return parm ? $"This is {Words[(int)got]}. The customer wants a kite with two long sides and two short sides." : "A kite has two equal sides next to each other, and the other two sides are equal too. Compare the four green lengths.";
            if (!parm) return S(0) != S(2) ? $"`AB = {S(0)}` cm but `DC = {S(2)}` cm. What do you know about the opposite sides of {Words[(int)want]}?" : $"`BC = {S(1)}` cm but `AD = {S(3)}` cm. What do you know about the opposite sides of {Words[(int)want]}?";
            if (want == Form.Parallelogram) return $"This is a special parallelogram: {Words[(int)got]}. The customer wants different sides, and no angles of 90°.";
            if (got == Form.Square) return $"A square is a special kind of {(want == Form.Rhombus ? "rhombus. The customer wants no angles of 90°." : "rectangle. The customer wants a long one, with two different sides.")}";
            return want == Form.Rhombus ? $"The opposite sides are equal, but a rhombus has four equal sides. Here `AB = {S(0)}` cm and `BC = {S(1)}` cm." : $"The opposite sides are equal, but a rectangle has angles of 90°. Here `hat(A) = {Num(atA.Size, 0)}°`.";
        }

        protected override void Tick(double dt)
        {
            bool sticksView = view == View.Sticks, proof = view == View.Proof, rhombus = view == View.Rhombus, broken = view == View.Broken, cross = view == View.Cross, open = sticksView || shown && view == View.Square;
            O.Slider = Free ? ao : null; B.Slider = Free ? bo : null; D.Slider = Free ? od : null; double grow = Math.Min(3.8 / m, 4.6 / n), angle = Free ? turn.Value : proof ? 62 : broken ? first : 90;
            double up = Free ? High / 2 : proof ? 3.7 : rhombus ? m * grow : 3.8, left = proof ? 4.3 : rhombus ? n * grow : 3.6;
            O.From = broken ? null : A;      // the broken stick needn't be straight, so O is not on the line AC then
            if (cross) { A.To(-3.4, 2.6); C.To(3.4, -2.6); O.Along = EuclidBoard.Length(A.At, C.At) / 2; O.Place(); toB.To(-4.9, -2.6); toD.To(4.9, 2.6); B.Along = D.Along = EuclidBoard.Length((0, 0), toD.At); }
            else
            {
                A.To(0, up); C.To(0, -up); if (broken) O.To(0, 0); if (!Free) { O.Along = up; B.Along = D.Along = left; } O.Place(); double w = (90 + angle) * Math.PI / 180; toB.To(O.X + Math.Cos(w), O.Y + Math.Sin(w)); toD.To(O.X - Math.Cos(w), O.Y - Math.Sin(w));
                if (broken) { double c = (90 + first + second) * Math.PI / 180; C.To(3.8 * Math.Cos(c), 3.8 * Math.Sin(c)); }
            }
            B.Place(); D.Place(); E.To(EuclidBoard.Foot(A.At, B.At, D.At)); F.To(EuclidBoard.Foot(C.At, B.At, D.At));
            O.Visible = !cross; D.Visible = !broken; E.Visible = F.Visible = ae.Visible = cf.Visible = e1.Visible = f1.Visible = b2.Visible = d2.Visible = cross; af.Visible = ce.Visible = cross; frame.Visible = !broken; O.Side = broken ? (270 + first / 2.0 + second / 2.0 + 90) % 360 : proof ? 15 : (double?)null;
            sticks[0].Visible = !cross; board.Lay(sticks[0], "Stick", A, broken ? O : C, -0.04); sticks[1].Visible = true; board.Lay(sticks[1], "Stick", B, broken ? O : D, 0.02); sticks[2].Visible = broken; board.Lay(sticks[2], "Stick", O, C, -0.05); knot.Visible = !cross; knot.At = board.Plane.At(O.X, O.Y, 0.06);
            var (one, two) = glued && made.Count > 0 ? Paper[made[made.Count - 1]] : view == View.Square ? ("C4B5FD", "E4DCFE") : ("93C5FD", "DBEAFE"); for (int i = 0; i < 4; i++) { paper[i].Visible = glued || view == View.Square && shown || proof && i % 2 == 0; paper[i].Colour = i % 2 == 0 ? one : two; }
            foreach (var s in sides) s.Visible = open; atA.Visible = atC.Visible = open; atO.Visible = Free || broken || rhombus; atO.Square = !(rhombus && !shown); atO.Text = rhombus && !shown ? () => "?" : (Func<string>)null;
            o1.Visible = o2.Visible = a1.Visible = c1.Visible = proof; foreach (var x in halves) x.Visible = rhombus; halves[0].Visible = halves[1].Visible = rhombus && shown; foreach (var x in equal) x.Visible = proof || rhombus && shown;
            board.Update();
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; Untie(); also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The diagonals of a parallelogram", Marks = 1, Level = 1, Ask = "Look at the parallelogram, the rhombus and the rectangle in your table. What is true for all three, but not for the kite?",
                Options = new[] { "`AO = OC` and `BO = OD`", "`AC perp BD`", "`AC = BD`", "`AO = OC = BO = OD`" }, Why = $"The diagonals of every parallelogram bisect each other. The reason in an exam is \"{R.ParmDiags}\"."
            });
            Questions.Add(new Question
            {
                Concept = "Proof: diagonals that bisect each other", Marks = 3, Level = 2, Ask = "The diagonals of ABCD meet at O, with `AO = OC` and `BO = OD`. Prove that ABCD is a parallelogram. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"In `tri AOB` and `tri COD`: `AO = OC` and `BO = OD` | {R.Given}", "`A hat(O) B = C hat(O) D` | [0]", $"`:. tri AOB == tri COD` | {R.SAS}", $"`:. O hat(A) B = O hat(C) D` | {R.Congruent}", "`:. AB || DC` | [1]",
                        "In the same way `tri AOD == tri COB`, so `AD || BC` | same reasons", "`:.` ABCD is a parallelogram | [2]"
                    },
                    All = new[]
                    {
                        new Gap(R.VertOpp, R.AdjSupp, R.Alt("AB ∥ DC")) { Help = "Two straight sticks cross at O. The two angles lie opposite each other." },
                        new Gap(R.AltEqual, R.Alt("AB ∥ DC"), R.CorrespEqual) { Help = "You don't know yet that AB ∥ DC. You have equal angles, and you prove that the lines are parallel." },
                        new Gap(R.ConverseParmParallel, R.ParmSides, R.ParmPair) { Help = "Which two facts did you prove about the sides? You may not start with a parallelogram, because that is what you must prove." }
                    }
                },
                Why = $"From now on you may use this fact in a proof. The reason is \"{R.ConverseParmDiags}\".",
                Show = Look(View.Proof, "Compare the two blue triangles. The marks show the parts of the sticks that are equal.")
            });
            Questions.Add(new Question
            {
                Concept = "Tests for a parallelogram", Marks = 2, Level = 1, Ask = "Each line, on its own, proves that ABCD is a parallelogram. Choose the reason for each line.",
                Gaps = new Gaps
                {
                    Heads = new[] { "What you know", "Reason" }, Rows = new[] { "`AB = DC` and `BC = AD` | [0]", "`hat(A) = hat(C)` and `hat(B) = hat(D)` | [1]", "`AO = OC` and `BO = OD` | [2]", "`AB = DC` and `AB || DC` | [3]" },
                    All = new[]
                    {
                        new Gap(R.ConverseParmSides, R.ParmSides, R.ParmPair) { Help = "A reason with ∥m starts with a parallelogram. Here you must prove that there is one." }, new Gap(R.ConverseParmAngles, R.ParmAngles, R.ConverseOppCyclic) { Help = "The opposite angles are equal. They don't add up to 180°. And you don't know yet that it is a parallelogram." },
                        new Gap(R.ConverseParmDiags, R.ParmDiags, R.RectDiags) { Help = "AO, OC, BO and OD are parts of the diagonals. You don't know yet what kind of quadrilateral it is." }, new Gap(R.ParmPair, R.ConverseParmParallel, R.ParmSides) { Help = "This line says two things about the same pair of sides." }
                    }
                },
                Why = "\"Quad\" in the reason means: I prove that it is a parallelogram. \"∥m\" in the reason means: I know already that it is one.", Show = Look(View.Proof, "You see a quadrilateral, but you don't know yet that it is a parallelogram. Which reasons may you use before you know it?")
            });
            Questions.Add(new Question
            {
                Concept = "Make a square with its diagonals", Marks = 2, Level = 2, Uses = new[] { "ao", "bo", "od", "turn" }, Ask = $"Press Show me first. The stick AC is {p} cm long. You can't see the sides now. Set the two sticks so that ABCD is a square. Then check your drawing.",
                Check = MarkSquare, Solve = () => { view = View.Square; glued = shown = false; ao.Value = bo.Value = od.Value = p / 2; turn.Value = 90; }, Why = "The diagonals of a square bisect each other, they are equal, and they cross at 90°.",
                Show = Look(View.Square, "A square is a parallelogram, a rhombus and a rectangle. Your table shows what each of them needs."), Prove = Look(View.Square, "Four equal sides and four angles of 90°: this is a square.", () => { ao.Value = bo.Value = od.Value = p / 2; turn.Value = 90; shown = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Properties of special quadrilaterals", Marks = 2, Level = 1, Ask = "Now you know what kind of quadrilateral PQRS is. Its diagonals PR and QS meet at O. Choose the reason for each line.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        "PQRS is a rhombus: `PQ = QR` | [0]", "PQRS is a rectangle: `PR = QS` | [1]", "PQRS is a square: `QR = RS` | [2]", "PQRS is a parallelogram: area of `tri PQR` = area of `tri PRS` | [3]",
                        "PQRS is a parallelogram: `PO = OR` | [4]", "PQRS is a rhombus: `P hat(O) Q = 90°` | [5]", "PQRS is a kite with `PQ = PS` and `RQ = RS`: `QO = OS` | [6]"
                    },
                    All = new[]
                    {
                        new Gap(R.RhombusSides, R.ParmSides, R.RhombusDiags) { Help = "PQ and QR are two sides next to each other. In which shape are they always equal?" }, new Gap(R.RectDiags, R.ParmDiags, R.ParmSides) { Help = "PR and QS go from corner to corner. In most parallelograms they are not equal." },
                        new Gap(R.SquareSides, R.RectDiags, R.ParmSides) { Help = "QR and RS are two sides next to each other." }, new Gap(R.ParmArea, R.ParmDiags, R.ParmAngles) { Help = "PR cuts the parallelogram into two triangles. This line is about their areas." },
                        new Gap(R.ParmDiags, R.ParmSides, R.RectDiags) { Help = "PO and OR are the two parts of the diagonal PR. What do the diagonals of every parallelogram do?" },
                        new Gap(R.RhombusDiags, R.RhombusSides, R.ParmDiags) { Help = "The diagonals of most parallelograms are not perpendicular. In which shape are they?" },
                        new Gap(R.KiteDiag, R.KiteDiags, R.ParmDiags) { Help = $"A kite is not a parallelogram, so only PR cuts the other diagonal in half. \"{R.KiteDiags}\" is the reason for the angle of 90° at O." }
                    }
                },
                Why = $"\"{R.ParmDiags}\": the diagonals bisect each other. \"{R.RhombusDiags}\": they also cross at 90°. \"{R.KiteDiags}\": the diagonals of a kite are perpendicular, and \"{R.KiteDiag}\": the diagonal PR bisects QS."
            });
            Questions.Add(new Question
            {
                Concept = "Side of a rhombus from its diagonals", Marks = 2, Level = 2, Unit = "cm", Ask = $"ABCD is a rhombus. Its diagonals AC and BD are {2 * m} cm and {2 * n} cm long. Calculate the length of AB.", Reply = Reply.Exact($"{side}"),
                Slips = { new Slip { Code = "whole-diagonals", Typed = () => $"{2 * side}", Help = "You used the whole diagonals. The sides of the triangle AOB are only half of each." }, new Slip { Code = "added-the-halves", Typed = () => $"{m + n}", Help = "AO + OB is the way along the sticks. AB is shorter. What kind of triangle is AOB?" } },
                Working = () => new[] { $"`AO = {m}`, `BO = {n}` and `A hat(O) B = 90°` ({R.RhombusDiags})", $"`AB^2 = {m}^2 + {n}^2 = {side * side}` ({R.Pythagoras}), so `AB = {side}` cm" },
                Show = Look(View.Rhombus, "The sticks of a rhombus make four triangles. What do you know about the angle at O, and about AO and BO?"), Prove = Look(View.Rhombus, "The sticks bisect each other at 90°. So AB is the longest side of a triangle with a right angle.", () => shown = true)
            });
            bool straight = first + second == 180; string sum = $"`{first}° + {second}° = {first + second}°`";
            Questions.Add(new Question
            {
                Concept = "When is AOC a straight line?", Marks = 1, Level = 2, Ask = $"A long stick broke at O, and Themba glued the parts AO and OC together again. He measures `A hat(O) B = {first}°` and `B hat(O) C = {second}°`. Is AOC a straight line?",
                Options = new[] { straight ? $"Yes: {sum} ({R.AdjSupp})" : $"No: {sum}, and not 180°", straight ? $"No: {sum}, and not 360°" : $"Yes: {sum} ({R.AdjSupp})", $"Yes, because the two angles are next to each other ({R.StraightLine})", "No, because the two angles are not equal" },
                Why = straight ? $"The two angles next to each other add up to 180°, so AOC is a straight line. The reason \"{R.StraightLine}\" is for a line that you know is straight." : $"The two angles must add up to exactly 180°. Then the reason is \"{R.AdjSupp}\".",
                Slips = { new Slip { Option = 2, Code = "assumed-straight", Help = "That reason starts with a straight line. Here you must find out if it is one." }, new Slip { Option = 3, Code = "equal-angles", Help = "The angles on a straight line needn't be equal. What is their sum?" } },
                Show = Look(View.Broken, "Your eyes can't be sure. Use the two angles.")
            });
            Questions.Add(new Question
            {
                Concept = "Proof: another parallelogram inside", Marks = 3, Level = 3, Ask = "ABCD is a parallelogram with the stick BD. Two more sticks make it strong: `AE perp BD` and `CF perp BD`, with E and F on BD. Prove that AECF is a parallelogram. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"In `tri ABE` and `tri CDF`: `A hat(E) B = C hat(F) D = 90°` | {R.Given}", $"`A hat(B) E = C hat(D) F` | {R.Alt("AB ∥ DC")}", "`AB = DC` | [0]", "`:. tri ABE == tri CDF` | [1]", $"`:. AE = CF` | {R.Congruent}", $"`A hat(E) F = C hat(F) E = 90°`, so `AE || CF` | {R.AltEqual}", "`:.` AECF is a parallelogram | [2]"
                    },
                    All = new[]
                    {
                        new Gap(R.ParmSides, R.ConverseParmSides, R.RhombusSides) { Help = "ABCD is given as a parallelogram. You may use its properties." }, new Gap(R.AAS, R.SAS, R.RHS) { Help = "Count what you have: two angles and one side. AB and DC lie opposite the angles of 90°." },
                        new Gap(R.ParmPair, R.ConverseParmDiags, R.ConverseParmSides) { Help = "You proved two things about AE and CF." }
                    }
                },
                Why = "You used a property of the first parallelogram, and then a test for the second one.", Show = Look(View.Cross, "The red sticks both make 90° with BD. Compare the triangles ABE and CDF first.")
            });
        }

        Verdict MarkSquare()
        {
            if (view != View.Square) return Verdict.Wrong("old-frame", "Press Show me first, and then set the sticks.");
            switch (Now)
            {
                case Form.Square: return Verdict.Right();
                case Form.Rhombus: return Verdict.Wrong("only-a-rhombus", "This is a rhombus, but its angles are not 90°. Look at the rectangle in your table. How long are its two diagonals?");
                case Form.Rectangle: return Verdict.Wrong("only-a-rectangle", "This is a rectangle, but its four sides are not equal. Look at the rhombus in your table. What is the angle between its diagonals?");
                case Form.Parallelogram: return Verdict.Wrong("only-a-parallelogram", "The sticks bisect each other, so this is a parallelogram. What do a rhombus and a rectangle need too?");
                default: return Verdict.Wrong("not-bisected", HalfA ? $"`BO = {Num(bo.Value, 0)}` cm but `OD = {Num(od.Value, 0)}` cm. What do the diagonals of every parallelogram do?" : $"`AO = {Num(ao.Value, 0)}` cm but `OC = {Num(p - ao.Value, 0)}` cm. What do the diagonals of every parallelogram do?");
            }
        }
    }
}
