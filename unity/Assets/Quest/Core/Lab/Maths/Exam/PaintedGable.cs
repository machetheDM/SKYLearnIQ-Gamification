using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Three painted gables, seen straight from the front, in metres. On the first one a plumb line is the height CD of an acute-angled triangle: the area
    /// rule and the sine rule are proved with it. The second one needs the sine rule, and the third one the cosine rule with two sides in terms of x.
    /// A side has the same colour as the angle opposite it.
    /// </summary>
    public class PaintedGable : MathsProblem
    {
        const string RedOn = "F87171", BlueOn = "7DB4FF", GreenOn = "4ADE9C"; const double Base = 8, Top = 5;
        int p, k, n, d; double pr, qr, sizeQ, baseQ, x;                                   // the angles at P and K; PR, QR and PQ; KL = n, KM = x and LM = x + d
        int Figure => figure.Index; bool second; LabChoice figure; LabSlider ridge, side; EuclidBoard board; Prop front, bob; Question height, area, proof, sine, cosine, letters;
        EuclidPin A, B, C, D, E, P, Q, R, S, K, L, M; readonly EuclidPin[] wall = new EuclidPin[11]; EuclidBand ab, bc, ca, cd, ae, pq, qr2, rp, rs, kl, lm, mk; readonly List<EuclidAngle> one = new List<EuclidAngle>(), two = new List<EuclidAngle>(), three = new List<EuclidAngle>(); readonly List<EuclidLength> lengths = new List<EuclidLength>();
        string LM => $"x + {d}";

        public override string Id => "exam-trig-rule-proof";
        public override string Title => "The gable and the plumb line";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Prove the area rule and the sine rule with the height of a triangle. Then use the rules to find an angle, a length and an area.";
        public override string[] Problem => new[]
        {
            "Nomsa paints houses in a village near Pretoria. A gable is the triangular part at the top of a wall. The scene shows three gables. The bottom of each gable is horizontal.",
            "Figure 1: The gable is `tri ABC`, and all its angles are acute. A plumb line hangs from the highest point C and meets AB at D, so `CD perp AB`. `BC = a`, `AC = b` and `AB = c`.",
            $"Figure 2: The gable is `tri PQR`, with `hat(P) = {p}°`, `PR = {Fixed(pr, 1)}` m and `QR = {Fixed(qr, 1)}` m.",
            $"Figure 3: The gable is `tri KLM`, with `hat(K) = {k}°` and `KL = {n}` m. `KM = x` metres, and `LM = ({LM})` metres."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 8.1", "NSC May/June 2024 P2, question 7.1", "NSC May/June 2023 P2, question 7.2" };
        public override string Model => "The gables are flat triangles with straight sides. A real plumb line is a string with a weight, and it always hangs vertically.";
        public override string[] DataSheet => new[] { "The side `a` lies opposite `hat(A)`, `b` lies opposite `hat(B)`, and `c` lies opposite `hat(C)`.", "The height of a triangle is perpendicular to its base." };

        void Choose()
        {
            do { p = Random.Next(40, 59); pr = Random.Next(40, 56) / 10.0; qr = pr + Random.Next(4, 20) / 10.0; sizeQ = Math.Asin(pr * Sin(p) / qr) * 180 / Math.PI; baseQ = pr * Cos(p) + qr * Cos(sizeQ); } while (baseQ < 7 || baseQ > 9.4 || p % 5 == 0);
            // the third side is given as x + d, so that x^2 falls away
            do { k = Random.Next(44, 63); n = Random.Next(7, 10); d = Random.Next(1, 3); x = (n * n - d * d) / (2.0 * (d + n * Cos(k))); } while (k % 5 == 0 || x < 3.7 || x * Sin(k) > 4.8 || Math.Abs(2 * x - Math.Round(2 * x)) < 0.1);
        }
        double Third(double km) => Math.Sqrt(km * km + n * n - 2 * km * n * Cos(k));

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryPaintedVillage"; board = new EuclidBoard(Scene, -5.3, 5.3, -1.35, 5.7) { Bottom = 58, Side = 6 }; front = Scene.Add("TrigonometryGableFront"); front.At = new V3(0, -2.4, 0); bob = Scene.Add("TrigonometryPlumbBob");
            figure = Choice("figure", "Figure", new[] { "Figure 1", "Figure 2", "Figure 3" }, () => { second = false; Message = Free; });
            ridge = Slider("c", "Move C to the left or right", 2.5, 5.5, 0.25, 3.25, "m", () => { if (!second) Message = Free; }); ridge.Visible = () => Figure == 0; ridge.Format = v => v < Base / 2 ? "nearer to A" : v > Base / 2 ? "nearer to B" : "in the middle";
            side = Slider("km", "Length of KM", 3, 6, 0.5, 3, "m", () => Message = Free); side.Visible = () => Figure == 2;

            for (int i = 0; i < wall.Length; i++) { wall[i] = board.Pin("", 0, 0); wall[i].Visible = false; wall[i].Spot.Pixels = 0.01; }
            EuclidPiece Slab(string colour, double lift, double thick, params int[] at) { var s = board.Piece(colour, at.Select(i => wall[i]).ToArray()); s.Lift = lift; s.Thick = thick; return s; }
            Slab("FBF1DA", -0.3, 0.3, 0, 1, 2); Slab("EAD2A6", -0.31, 0.3, 3, 4, 1, 0); Slab("9B7446", -2.6, 2.75, 5, 2, 6, 7); Slab("9B7446", -2.6, 2.75, 2, 8, 9, 6);
            A = board.Pin("A", 0, 0); B = board.Pin("B", 0, 0); C = board.Pin("C", 0, 0); D = board.Pin("D", 0, 0); E = board.Pin("E", 0, 0, EuclidBoard.Purple); P = board.Pin("P", 0, 0); Q = board.Pin("Q", 0, 0); R = board.Pin("R", 0, 0); S = board.Pin("S", 0, 0); K = board.Pin("K", 0, 0); L = board.Pin("L", 0, 0); M = board.Pin("M", 0, 0);
            foreach (var f in new[] { A, P, K }) f.Side = 200; foreach (var f in new[] { B, Q, L }) f.Side = 340; foreach (var f in new[] { C, R, M }) f.Side = 90; D.Side = S.Side = 300;
            ab = board.Band(EuclidBoard.Green, A, B); bc = board.Band(Red, B, C); ca = board.Band(X, C, A); cd = board.Band(Ink, C, D); cd.Line.Pixels = 2.5; ae = board.Dashed(EuclidBoard.Purple, A, E); pq = board.Band(EuclidBoard.Green, P, Q); qr2 = board.Band(Red, Q, R); rp = board.Band(X, R, P); rs = board.Dashed(EuclidBoard.Purple, R, S); kl = board.Band(EuclidBoard.Green, K, L); lm = board.Band(Red, L, M); mk = board.Band(X, M, K);
            EuclidAngle Corner(List<EuclidAngle> list, EuclidPin u, EuclidPin v, EuclidPin w, string colour, Func<string> text) { var g = board.Angle(u, v, w, colour, text); list.Add(g); return g; }
            Corner(one, B, A, C, Red, () => $"`{Fixed(AngleA, 1)}°`"); Corner(one, C, B, A, X, () => $"`{Fixed(AngleB, 1)}°`"); Corner(one, A, C, B, EuclidBoard.Green, () => second ? $"`{Fixed(180 - AngleA - AngleB, 1)}°`" : ""); Corner(one, B, D, C, Ink, () => "").Alpha = 0; Corner(one, A, E, C, EuclidBoard.Purple, () => "").Alpha = 0;
            Corner(two, Q, P, R, Red, () => $"`{p}°`"); Corner(two, R, Q, P, X, () => sine.Closed ? $"`{Fixed(sizeQ, 2)}°`" : "?"); Corner(two, Q, S, R, EuclidBoard.Purple, () => "").Alpha = 0; Corner(three, L, K, M, Red, () => $"`{k}°`");
            void Along(EuclidPin u, EuclidPin v, string colour, Func<string> text) => lengths.Add(board.Length(u, v, text, colour));
            Along(C, B, Red, () => "`a`"); Along(A, C, X, () => "`b`"); Along(B, A, EuclidBoard.Green, () => "`c`"); Along(P, R, X, () => $"`{Fixed(pr, 1)}` m"); Along(R, Q, Red, () => $"`{Fixed(qr, 1)}` m"); Along(L, K, EuclidBoard.Green, () => $"`{n}` m"); Along(K, M, X, () => cosine.Closed ? $"`x = {Fixed(KM, 2)}` m" : $"`{Num(KM, 1)}` m"); Along(M, L, Red, () => $"`{Fixed(Third(KM), 2)}` m");

            Ask(); ReadAfter(height, "CD in figure 1", () => $"{Fixed(Top, 2)} m");
            string Of(string colour, string text) => $"col({colour} ; {text})"; double a() => EuclidBoard.Length(B.At, C.At); double b() => EuclidBoard.Length(A.At, C.At);
            Formula = () => Figure == 1 ? sine.Closed ? $"`{Of(BlueOn, Fixed(pr, 1))} * sin {Of(RedOn, $"{p}°")} = {Of(RedOn, Fixed(qr, 1))} * sin {Of(BlueOn, Fixed(sizeQ, 2) + "°")} = {Fixed(pr * Sin(p), 2)}`" : $"`{Of(RedOn, $"hat(P) = {p}°")}`, `{Of(BlueOn, $"PR = {Fixed(pr, 1)}")}` m, `{Of(RedOn, $"QR = {Fixed(qr, 1)}")}` m"
                : Figure == 2 ? $"`{Of(RedOn, "LM")} - {Of(BlueOn, "KM")} = {Fixed(Third(KM) - KM, 2)}` m"
                : second && proof.Closed ? $"`(sin {Of(BlueOn, "B")})/{Of(BlueOn, "b")} = (sin {Of(GreenOn, "C")})/{Of(GreenOn, "c")} = {Fixed(Sin(180 - AngleA - AngleB) / Base, 4)}`" : height.Closed ? $"`{Of(BlueOn, "b")} sin {Of(RedOn, "A")} = {Of(BlueOn, Fixed(b(), 2))} * sin {Of(RedOn, Fixed(AngleA, 1) + "°")} = {Fixed(Top, 2)}` m"
                : $"`{Of(RedOn, $"a = {Fixed(a(), 2)}")}` m, `{Of(BlueOn, $"b = {Fixed(b(), 2)}")}` m, `{Of(GreenOn, $"c = {Fixed(Base, 2)}")}` m"; Message = Free;
        }
        double KM => cosine.Closed && solved ? x : side.Value; bool solved;
        double AngleA => Math.Atan2(Top, ridge.Value) * 180 / Math.PI; double AngleB => Math.Atan2(Top, Base - ridge.Value) * 180 / Math.PI;
        string Free => Figure == 0 ? "Move C. The angles A and B change, but the plumb line always makes an angle of 90° with AB. Each side has the colour of the angle opposite it." : Figure == 1 ? "Nomsa measured one angle and two sides. Which side lies opposite the angle that you know?" : $"Move the slider. Try to make LM {d} m longer than KM. The slider moves in steps of half a metre, so you can come close, but not exact.";
        Action Look(int to, string say, bool other = false, bool exact = false) => () => { figure.Index = to; second = other; solved = exact; if (to == 0) ridge.Value = 3.25; if (to == 2) side.Value = exact ? Math.Round(2 * x) / 2 : 3; Message = say; };

        protected override void Pose(double dt)
        {
            bool f1 = Figure == 0, f2 = Figure == 1, f3 = Figure == 2; if (Math.Abs(side.Value - Math.Round(2 * x) / 2) > 0.01) solved = false;
            A.To(-Base / 2, 0); B.To(Base / 2, 0); C.To(ridge.Value - Base / 2, Top); D.To(C.X, 0); E.To(EuclidBoard.Foot(A.At, B.At, C.At)); P.To(-baseQ / 2, 0); Q.To(baseQ / 2, 0); R.To(P.X + pr * Cos(p), pr * Sin(p)); S.To(R.X, 0); K.To(-n / 2.0, 0); L.To(n / 2.0, 0); M.To(K.X + KM * Cos(k), KM * Sin(k));
            bool plumb = f1 && !(second && proof.Closed), across = f1 && second && proof.Closed, foot = f2 && sine.Closed;
            foreach (var q in new[] { A, B, C }) q.Visible = f1; D.Visible = plumb; E.Visible = across; foreach (var q in new[] { P, Q, R }) q.Visible = f2; S.Visible = foot; foreach (var q in new[] { K, L, M }) q.Visible = f3;
            foreach (var w in new[] { ab, bc, ca }) w.Visible = f1; cd.Visible = bob.Visible = plumb; ae.Visible = across; foreach (var w in new[] { pq, qr2, rp }) w.Visible = f2; rs.Visible = foot; foreach (var w in new[] { kl, lm, mk }) w.Visible = f3;
            for (int i = 0; i < one.Count; i++) one[i].Visible = i == 3 ? plumb : i == 4 ? across : f1; for (int i = 0; i < two.Count; i++) two[i].Visible = i == 2 ? foot : f2; three[0].Visible = f3; for (int i = 0; i < lengths.Count; i++) lengths[i].Visible = i < 3 ? f1 : i < 5 ? f2 : f3;
            bob.At = board.Plane.At(D.X, 0.34) + new V3(0, 0, -0.12); Build(f1 ? A : f2 ? P : K, f1 ? B : f2 ? Q : L, f1 ? C : f2 ? R : M); board.Update();
        }
        /// <summary>The wall and the roof take the shape of the triangle.</summary>
        void Build(EuclidPin l, EuclidPin r, EuclidPin t)
        {
            const double thick = 0.3, past = 0.55; (double, double) At(EuclidPin q, double ux, double uy, double u, double v) => (q.X + ux * u - uy * v, q.Y + uy * u + ux * v);
            double a = EuclidBoard.Length(l.At, t.At), b = EuclidBoard.Length(r.At, t.At), ax = (t.X - l.X) / a, ay = (t.Y - l.Y) / a, bx = (t.X - r.X) / b, by = (t.Y - r.Y) / b;
            wall[0].To(l.At); wall[1].To(r.At); wall[2].To(t.At); wall[3].To(l.X, -2.4); wall[4].To(r.X, -2.4); wall[5].To(At(l, ax, ay, -past, 0)); wall[7].To(At(l, ax, ay, -past, thick)); wall[8].To(At(r, bx, by, -past, 0)); wall[9].To(At(r, bx, by, -past, -thick));
            wall[6].To(EuclidBoard.Meet(wall[7].At, At(t, ax, ay, 0, thick), wall[9].At, At(t, bx, by, 0, -thick)));
        }

        void Ask()
        {
            string[] keys = { "a", "b", "c", "sin", "cos", "tan", "A", "B", "/", "^", "(", ")", "+" };
            Questions.Add(height = new Question
            {
                Number = "1.1.1", Concept = "The height with sin A", Marks = 2, Level = 1, Ask = "Look at figure 1. Write the length of CD in terms of `b` and `A`.", Reply = Reply.Expression("b sin A").With(keys),
                Slips =
                {
                    new Slip { Code = "wrong-ratio", Typed = () => "b cos A", Help = "`b cos A` is the length of AD, the side next to `hat(A)`. CD lies opposite `hat(A)`." }, new Slip { Code = "divided", Typed = () => "b/(sin A)", Help = "Start with `sin A = (CD)/b`. What must you do on both sides to get CD?" },
                    new Slip { Code = "used-tan", Typed = () => "b tan A", Help = "`b` is the hypotenuse of `tri ACD`. Which ratio uses the opposite side and the hypotenuse?" }, new Slip { Code = "ratio-only", Typed = () => "sin A", Help = "`sin A` is the ratio of CD to AC. Make CD the subject." }
                },
                Working = () => new[] { "In `tri ACD`: `sin A = (CD)/(AC) = (CD)/b`", "`CD = b sin A`" },
                Show = Look(0, "Look at the triangle ACD on the left of the plumb line. It has a right angle at D. Which side is the hypotenuse?"), Prove = Look(0, "Move C. The gable stays 5 m high, and `b sin A` stays 5 too.")
            });

            Questions.Add(area = new Question
            {
                Number = "1.1.2", Concept = "Proof of the area rule", Marks = 1, Level = 1, Ask = "Hence, write the area of `tri ABC` in terms of `b`, `c` and `A`.", Reply = Reply.Expression("1/2 b c sin A").With(keys),
                Slips = { new Slip { Code = "forgot-half", Typed = () => "b c sin A", Help = "That is the area of a rectangle with the same base and height. A triangle has half of it." }, new Slip { Code = "used-cos", Typed = () => "1/2 b c cos A", Help = "The height is CD. Use the ratio in which CD is the opposite side." }, new Slip { Code = "height-only", Typed = () => "1/2 b sin A", Help = "Multiply half of the height by the base. Which side is the base?" } },
                Working = () => new[] { "Area of `tri ABC = 1/2 * AB * CD`, so area of `tri ABC = 1/2 bc sin A`" },
                Why = "This is the area rule: half of the product of two sides and the sine of the angle between them.",
                Show = Look(0, "The base is AB, and the plumb line CD is the height. How do you calculate the area of a triangle from its base and its height?"), Prove = Look(0, "`hat(A)` lies between the sides `b` and `c`. So you don't need to measure the height of a gable.")
            });

            Questions.Add(proof = new Question
            {
                Number = "1.2", Concept = "Proof of the sine rule", Marks = 4, Level = 1, Ask = "Prove that `(sin B)/b = (sin C)/c` in figure 1. You need another height, because CD divides `hat(C)` into two parts. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "Draw [0]. E lies on that side. | construction", "`AE =` [1] | in `tri ABE`", "`AE =` [2] | in `tri ACE`", "The two answers are equal. | both are equal to AE", "Divide both sides by [3]. | `b != 0` and `c != 0`", "`:. (sin B)/b = (sin C)/c` |" },
                    All = new[]
                    {
                        new Gap("`AE perp BC`", "`BE perp AC`", "`AE perp AB`") { Help = "You need right-angled triangles with the whole of `hat(B)` and the whole of `hat(C)`. From which corner must the height start?" }, new Gap("`c sin B`", "`b sin B`", "`c cos B`") { Help = "In `tri ABE`, the hypotenuse is AB. How long is AB?" },
                        new Gap("`b sin C`", "`c sin C`", "`b cos C`") { Help = "In `tri ACE`, the hypotenuse is AC. How long is AC?" }, new Gap("`bc`", "`sin B sin C`", "`b`") { Help = "At the end, `b` stands below `sin B` and `c` stands below `sin C`." }
                    }
                },
                Working = () => new[] { "Draw `AE perp BC`, with E on BC.", "`sin B = (AE)/c` and `sin C = (AE)/b`", "`AE = c sin B` and `AE = b sin C`, so `c sin B = b sin C`", "Divide by `bc`: `(sin B)/b = (sin C)/c`" },
                Why = "With the height CD you prove in the same way that `(sin A)/a = (sin B)/b`.",
                Show = Look(0, "The plumb line goes through `hat(C)`, so no right-angled triangle here has the whole of `hat(C)`. Think of a height from another corner."), Prove = Look(0, "The dashed line is AE. Move C. The two ratios are equal for every position of C.", true)
            });

            double swapped = qr * Sin(p) / pr, ratio = pr * Sin(p) / qr;
            Questions.Add(sine = new Question
            {
                Number = "1.3", Concept = "An angle with the sine rule", Marks = 3, Level = 2, Unit = "°", Ask = "In figure 2, calculate the size of `hat(Q)`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(sizeQ, 2),
                Slips =
                {
                    new Slip { Code = "sides-swapped", Typed = () => swapped < 1 ? Fixed(Math.Asin(swapped) * 180 / Math.PI, 2) : "", Help = "Each side belongs to the angle opposite it. Which side lies opposite `hat(P)`?" }, new Slip { Code = "obtuse", Typed = () => Fixed(180 - sizeQ, 2), Help = $"QR is longer than PR, so `hat(P)` is larger than `hat(Q)`. Can `hat(Q)` be obtuse?" },
                    new Slip { Code = "sine-only", Typed = () => Fixed(ratio, 2), Help = "That is `sin Q`. Now find the angle." }, new Slip { Code = "third-angle", Typed = () => Fixed(180 - p - sizeQ, 2), Help = "That is the size of `hat(R)`, at the top. Which angle does the question ask for?" }, new Slip { Code = "no-sines", Typed = () => Fixed(p * pr / qr, 2), Help = "The sides are in proportion to the sines of the angles, and not to the angles." }
                },
                Working = () => new[] { $"`(sin Q)/(PR) = (sin P)/(QR)`, so `(sin Q)/{Fixed(pr, 1)} = (sin {p}°)/{Fixed(qr, 1)}`", $"`sin Q = ({Fixed(pr, 1)} * sin {p}°)/{Fixed(qr, 1)} = {Fixed(ratio, 4)}`", $"`hat(Q) = {Fixed(sizeQ, 2)}°`" },
                Show = Look(1, "Each side has the colour of the angle opposite it. For which angle do you know the angle and also the side opposite it?"), Prove = Look(1, $"The dashed line is the height RS. You find `{Fixed(pr * Sin(p), 2)}` m for it from the left side, and also from the right side.")
            });

            double low = n * n - d * d, cos = n * Cos(k), wrongAngle = (d * d + n * n - 2 * d * cos) / (2 * cos - 2 * d);
            Questions.Add(cosine = new Question
            {
                Number = "1.4", Concept = "An equation from the cosine rule", Marks = 4, Level = 3, Unit = "m", Ask = $"In figure 3, `KM = x` and `LM = {LM}`. Calculate the value of `x`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(x, 2),
                Slips =
                {
                    new Slip { Code = "square-of-sum", Typed = () => Fixed(low / (2 * cos), 2), Help = $"`({LM})^2` is not `x^2 + {d * d}`. Multiply `({LM})({LM})` out." }, new Slip { Code = "wrong-side-opposite", Typed = () => wrongAngle > 0 ? Fixed(wrongAngle, 2) : "", Help = "The side opposite the angle that you know stands alone in the cosine rule. Which side lies opposite `hat(K)`?" },
                    new Slip { Code = "other-side", Typed = () => Fixed(x + d, 2), Help = "That is the length of LM. The question asks for `x`, the length of KM." }, new Slip { Code = "sign-of-term", Typed = () => cos > d ? Fixed(low / (2 * cos - 2 * d), 2) : "", Help = "Look at the signs when you move the terms with `x` to one side." }
                },
                Working = () => new[] { $"`LM^2 = KM^2 + KL^2 - 2 * KM * KL * cos K`, so `({LM})^2 = x^2 + {n}^2 - 2 * x * {n} * cos {k}°`", $"`x^2 + {2 * d}x + {d * d} = x^2 + {n * n} - {2 * n}x cos {k}°`", $"`{2 * d}x + {2 * n}x cos {k}° = {n * n - d * d}`", $"`x = {n * n - d * d}/({2 * d} + {2 * n} cos {k}°) = {Fixed(x, 2)}` m" },
                Show = Look(2, "You know two sides and the angle between them, some of them in terms of `x`. The third side lies opposite `hat(K)`. Which rule connects these four?"), Prove = Look(2, $"Now KM is `{Fixed(x, 2)}` m long, and LM is `{Fixed(x + d, 2)}` m long. The difference is {d} m.", exact: true)
            });

            Questions.Add(letters = new Question
            {
                Number = "1.5", Concept = "The area from one side and two angles", Marks = 4, Level = 3, Ask = "Go back to figure 1. Nomsa can't reach C, so she measures only `c`, `hat(A)` and `hat(B)`. Write the area of `tri ABC` in terms of `c`, `A` and `B`.", Reply = Reply.Expression("(c^2 sin A sin B)/(2 sin(A + B))").With(keys),
                Slips =
                {
                    new Slip { Code = "forgot-half", Typed = () => "(c^2 sin A sin B)/(sin(A + B))", Help = "The area rule starts with a half. Look at 1.1.2 again." }, new Slip { Code = "split-sine", Typed = () => "(c^2 sin A sin B)/(2(sin A + sin B))", Help = "`sin(A + B)` is not equal to `sin A + sin B`. Leave it as `sin(A + B)`." },
                    new Slip { Code = "sine-rule-upside-down", Typed = () => "(c^2 sin A sin(A + B))/(2 sin B)", Help = "Check the sine rule: `b/(sin B) = c/(sin C)`. Make `b` the subject." }, new Slip { Code = "side-not-angle", Typed = () => "1/2 c^2 sin A", Help = "`b` is not equal to `c`. Write `b` in terms of `c`, `B` and `C` with the sine rule." }
                },
                Working = () => new[] { "`hat(C) = 180° - (A + B)`, so `sin C = sin(A + B)`", "`b/(sin B) = c/(sin C)`", "`b = (c sin B)/(sin(A + B))`", "Area `= 1/2 bc sin A = (c^2 sin A sin B)/(2 sin(A + B))`" },
                Show = Look(0, "In 1.1.2 you used `b`, but nobody measured `b` now. Which rule gives `b` from `c`? And how big is `hat(C)` if you know A and B?"), Prove = Look(0, "In the scene, `c` is 8 m and the gable is 5 m high, so the area is `1/2 * 8 * 5 = 20` m². Put `c`, A and B from the scene in your answer: you find 20 m² too.")
            });
        }
    }
}
