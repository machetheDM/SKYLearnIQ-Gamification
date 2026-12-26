using System;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A tower crane seen from above. Its jib is the arm OP of theta, so every reduction and double angle is a turn of the jib. A pile of
    /// bricks lies on the arm of a second angle, which is given by a ratio. The plane is drawn so that OP is always as long as the jib.
    /// </summary>
    public class CraneTerminalArm : MathsProblem
    {
        const double Reach = 4.6; const string Violet = "7C3AED", Brick = "9F2D12";
        static readonly (int a, int b)[] Sides = { (2, 3), (2, 5), (2, 7), (3, 5), (3, 7), (4, 5), (5, 6), (5, 7), (6, 7) };       // the sum of the squares has no square factor
        int x, y, n;                                           // P(x ; y), and OP is the root of n
        bool bySin; int given, other, h;                       // the given ratio of beta is given/h, and the other one is other/h
        (string text, int turn, string plain, bool flips) reduced; bool sin2, sinGap, askX; int phi;

        double A => Turn(x, y); int Sb => bySin ? given : other; int Cb => bySin ? other : given; double B => Turn(Cb, Sb); double OP => Math.Sqrt(n);
        /// <summary>A fraction over the root of n, as mathematics: -3/(5sqrt(34)).</summary>
        string Over(Fraction f) => f.Low == 1 ? $"{f.Top}/sqrt({n})" : $"{f.Top}/({f.Low}sqrt({n}))";
        string SinA => $"{y}/sqrt({n})"; string CosA => $"{x}/sqrt({n})";
        string Given => $"{h} {(bySin ? "sin" : "cos")} beta {(given < 0 ? "+" : "-")} {Math.Abs(given)} = 0";
        string Where => bySin ? given > 0 ? "`90° < beta < 360°`" : "`90° < beta < 270°`" : given > 0 ? "`180° < beta < 360°`" : other > 0 ? "`0° < beta < 180°`" : "`180° < beta < 360°`";

        Plane plane; Prop crane, bricks; Outline arm, legX, legY, arc, second, legX2, legY2, arc2, wall, arcB, gap; Spot p, q, s; Name nameA, nameR, nameX, nameY, nameB, nameGap, name2; LabChoice view; LabSlider turn; double shown; bool sides, between, twice;
        Question op;

        public override string Id => "exam-trig-terminal-arm";
        public override string Title => "The arm of the crane";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "The arm of a tower crane turns over a building site. Use the coordinates of its end, without a calculator, to find the ratios of the angles that it makes.";
        public override string[] Problem => new[]
        {
            "A tower crane stands at O on a building site in Polokwane. The plan of the site has its origin at O, and all the lengths are in units of the plan.",
            $"The long arm of the crane is OP, and its end is above the point `P({x} ; {y})`. The arm has turned through the angle `theta` from the positive `x`-axis to OP, anticlockwise. `theta` is less than 360°.",
            $"A pile of bricks lies at S. The angle from the positive `x`-axis to OS is `beta`, with `{Given}` and {Where}, as the plan shows.",
            "Answer ALL the questions WITHOUT using a calculator. You may leave a root in the bottom of a fraction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 5.1", "NSC November 2024 P2, question 5.1", "NSC November 2023 P2, question 5.1", "NSC November 2022 P2, question 5.1", "NSC May/June 2022 P2, question 5.1" };
        public override string Model => "The crane is drawn much lower than a real one, so that it doesn't cover the plan. A real tower crane is often more than 30 m high.";
        public override string[] DataSheet => new[] { "`sin theta = y/r`, `cos theta = x/r` and `tan theta = y/x`", "`cos(A - B) = cos A * cos B + sin A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`", "`sin(A - B) = sin A * cos B - cos A * sin B`", "`sin(A + B) = sin A * cos B + cos A * sin B`", "`sin 2A = 2sin A * cos A`", "`cos 2A = cos^2 A - sin^2 A`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySite"; double wide = 1.42 * OP, high = 1.17 * OP, unit = Reach / OP;
            plane = new Plane(Scene, -wide, wide, -high, high, unit, unit, ground: true); crane = Scene.Add("TrigonometryCrane"); bricks = Scene.Add("TrigonometryBricks", Reach * 0.9 * Cos(B), 0, Reach * 0.9 * Sin(B));
            wall = plane.Line(Brick, (0, 0), (0.9 * OP * Cos(B), 0.9 * OP * Sin(B))); wall.Dashed = true; arcB = plane.Line(Brick); arcB.Pixels = 2.5; arcB.Points = Plane.Round(0, 0, 0.34 * OP, 0, B);
            arm = plane.Line(R, (0, 0), (x, y)); arm.Pixels = 5; legX = plane.Line(X, (0, 0), (x, 0)); legY = plane.Line(Y, (x, 0), (x, y)); legX.Pixels = legY.Pixels = 5; arc = plane.Line(Red); arc.Points = Plane.Round(0, 0, 0.22 * OP, 0, A); arc.Pixels = 2.5;
            second = plane.Line(Violet); second.Dashed = true; second.Pixels = 4; legX2 = plane.Line(X); legY2 = plane.Line(Y); legX2.Dashed = legY2.Dashed = true; legX2.Pixels = legY2.Pixels = 4; arc2 = plane.Line(Violet); arc2.Pixels = 2.5; gap = plane.Line(Violet); gap.Pixels = 5;
            p = plane.Spot(R, x, y, $"`P({x} ; {y})`", A); q = plane.Spot(Violet, 0, 0, "Q", 45); s = plane.Spot(Brick, 0.9 * OP * Cos(B), 0.9 * OP * Sin(B), "S", B);
            nameA = plane.Name("`theta`", 0.22 * OP * Cos(A / 2), 0.22 * OP * Sin(A / 2), A / 2, Red); nameB = plane.Name("`beta`", 0.34 * OP * Cos(B * 0.7), 0.34 * OP * Sin(B * 0.7), B * 0.7, Brick);
            nameR = plane.Name("`r`", x / 2.0, y / 2.0, A + (x * y > 0 ? 90 : -90), R); nameX = plane.Name("`x`", x / 2.0, 0, y > 0 ? 270 : 90, X); nameY = plane.Name("`y`", x, y / 2.0, x > 0 ? 0 : 180, Y);
            nameGap = plane.Name("", 0, 0, 0, Violet); name2 = plane.Name("", 0, 0, 0, Violet);

            view = Choice("view", "Look from", new[] { "The hill", "Straight above" }); view.Index = 1;
            turn = Slider("turn", "Turn the arm on from OP by", -180, 360, 5, 0, "°"); shown = A;
            Read("Angle of the arm", () => !twice ? turn.Value == 0 ? "`theta`" : $"`theta {(turn.Value < 0 ? "-" : "+")} {Num(Math.Abs(turn.Value), 0)}°`" : "`2theta`"); Read("The arm is in the", () => Quadrant(A + turn.Value));
            Ask(); Formula = () => op.Closed ? $"`r = sqrt({n})`" : "`x^2 + y^2 = r^2`"; Plain(); Message = "Read the problem. You can turn the arm of the crane with the slider.";
        }

        void Choose()
        {
            var ratios = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) };
            do
            {
                var (a, b) = Sides[Random.Next(Sides.Length)]; if (Random.Next(2) == 0) (a, b) = (b, a); int corner = Random.Next(3); x = corner < 2 ? -a : a; y = corner > 0 ? -b : b; n = a * a + b * b;
                var (g, o, k) = ratios[Random.Next(ratios.Length)]; h = k; bySin = Random.Next(2) == 0; bool up = Random.Next(2) == 0; given = up ? g : -g; other = bySin ? -o : up ? -o : Random.Next(2) == 0 ? o : -o;
            } while (Apart(A, B) < 28 || Math.Min(Apart(B, 180), Apart(B, 270)) < 14 || !bySin && given == -5 && h == 13 || bySin && given == 4 && h == 5);        // two arms that are easy to tell apart, and no values of a paper
            var all = new[] { ("cos(180° + theta)", 180, "-cos theta", false), ("sin(180° + theta)", 180, "-sin theta", false), ("sin(theta - 180°)", -180, "-sin theta", false), ("cos(90° + theta)", 90, "-sin theta", true), ("sin(theta - 90°)", -90, "-cos theta", true) };
            reduced = all[Random.Next(all.Length)]; sin2 = Random.Next(2) == 0; sinGap = Random.Next(2) == 0; askX = Random.Next(2) == 0; phi = new[] { 30, 45, 60, 120, 135, 150 }[Random.Next(6)];
        }
        static double Apart(double a, double b) { double d = Math.Abs(a - b) % 360; return Math.Min(d, 360 - d); }

        void Plain() { turn.Value = 0; sides = between = twice = false; nameGap.Text = name2.Text = ""; }
        Action Look(string say, double by = 0, Action also = null) => () => { Plain(); view.Index = 1; turn.Value = by; also?.Invoke(); Message = say; };

        protected override void Pose(double dt)
        {
            plane.Fill(76, 60); if (view.Index == 0) { Scene.Pitch = 46; Scene.Yaw = 8; Scene.Distance *= 1.05; }
            double to = A + turn.Value; shown += (to - shown) * Math.Min(1, dt * 5); if (Math.Abs(to - shown) < 0.2) shown = to; crane["Jib"].Turn = new V3(0, -shown, 0);
            bool away = turn.Value != 0; double u = OP * Cos(to), v = OP * Sin(to);
            second.Visible = q.Visible = legX2.Visible = legY2.Visible = arc2.Visible = away; second.To((0, 0), (u, v)); q.To(u, v); q.Name.Side = to; q.Name.Visible = away; legX2.To((0, 0), (u, 0)); legY2.To((u, 0), (u, v));
            arc2.Points = Plane.Round(0, 0, 0.5 * OP, A, to); name2.To(0.5 * OP * Cos(A + turn.Value / 2), 0.5 * OP * Sin(A + turn.Value / 2)); name2.Side = A + turn.Value / 2; name2.Visible = away; name2.Text = !away ? "" : twice ? "`theta`" : $"`{Num(Math.Abs(turn.Value), 0)}°`";
            // The triangle of P stays, unless the triangle of S or the angle between the two arms is what matters.
            bool own = !sides && !between; legX.Visible = legY.Visible = nameX.Visible = nameY.Visible = own; nameR.Visible = own && !away; nameR.Text = op.Closed ? $"`sqrt({n})`" : "`r`";
            gap.Visible = nameGap.Visible = between; nameB.Visible = arcB.Visible = wall.Visible = s.Visible = s.Name.Visible = bricks.Visible = !away; nameA.Visible = arc.Visible = !between;
            if (between) { double low = Math.Min(A, B), high = Math.Max(A, B), mid = (low + high) / 2; gap.Points = Plane.Round(0, 0, 0.62 * OP, low, high); nameGap.Text = A > B ? "`theta - beta`" : "`beta - theta`"; nameGap.To(0.62 * OP * Cos(mid), 0.62 * OP * Sin(mid)); nameGap.Side = mid; }
            if (sides) { double a = 0.9 * OP * Cos(B), b = 0.9 * OP * Sin(B); legX2.Visible = legY2.Visible = true; legX2.To((0, 0), (a, 0)); legY2.To((a, 0), (a, b)); }
        }

        /// <summary>The answer with the learner's own OP, when that was wrong. A side can't be longer than the arm.</summary>
        Reply With(Func<string, string> answer)
        {
            if (!op.Closed || op.Got > 0 || double.IsNaN(op.TypedValue) || op.TypedValue <= Math.Max(Math.Abs(x), Math.Abs(y))) return null;
            return Reply.Exact(answer("(" + Regex.Replace(op.Typed, @"^[^=]*=|\s*(units?|m)\s*$", "") + ")"));
        }

        void Ask()
        {
            string f = bySin ? "sin" : "cos", g = bySin ? "cos" : "sin"; bool sq = reduced.plain.EndsWith("sin theta"); int side = sq ? y : x; var tanB = new Fraction(Sb, Cb);
            Reply Typed(string right) => Reply.Exact(right).With("/", "√", "−", "(", ")");
            Questions.Add(op = new Question
            {
                Number = "1.1", Concept = "Length of the arm", Marks = 2, Level = 1, Unit = "units", Ask = "Calculate the length of OP. Leave your answer in surd form.", Reply = Typed($"sqrt({n})"),
                Slips = { new Slip { Code = "root-forgotten", Typed = () => $"{n}", Help = "That is `r^2`. What is `r`?" }, new Slip { Code = "sides-added", Typed = () => $"{Math.Abs(x) + Math.Abs(y)}", Help = "The arm is the longest side of a right-angled triangle. Use Pythagoras." }, new Slip { Code = "squares-subtracted", Typed = () => $"sqrt({Math.Abs(x * x - y * y)})", Help = "The square of a negative number is positive." } },
                Working = () => new[] { $"`OP^2 = {Sub(x)}^2 + {Sub(y)}^2`", $"`OP = sqrt({n})`" },
                Show = Look("The blue and the green side make a right-angled triangle with the arm. How long are they?"), Prove = Look("The arm is the longest side of the triangle, so it is longer than each of the other two.")
            });
            var tanA = new Fraction(y, x);
            Questions.Add(new Question
            {
                Number = "1.2.1", Concept = "tan from a point", Marks = 1, Level = 1, Ask = "Write down the value of `tan theta`.", Reply = Typed(tanA.ToString()),
                Slips = { new Slip { Code = "tan-upside-down", Typed = () => (1 / tanA).ToString(), Help = "`tan theta` is `y` divided by `x`." } },
                Working = () => new[] { $"`tan theta = y/x = {(x < 0 && y < 0 ? $"(-{-y})/(-{-x}) = {tanA}" : $"{tanA}")}`" },
                Show = Look("Which two sides of the triangle does tan use? Look at their signs too."), Prove = Look($"The arm is in the {Quadrant(A)}. There, x and y have {(x * y > 0 ? "the same sign, so tan is positive" : "different signs, so tan is negative")}.")
            });
            string ratio = $"{-side}/sqrt({n})", place = reduced.turn == 90 ? "`(-y ; x)`" : reduced.turn == -90 ? "`(y ; -x)`" : "`(-x ; -y)`";
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "Reduce, and then use the point", Marks = 2, Level = 2, Ask = $"Determine the value of `{reduced.text}`.", Reply = Typed(ratio), Follow = () => With(r => $"({-side})/{r}"),
                Slips = { new Slip { Code = "sign-of-reduction", Typed = () => $"{side}/sqrt({n})", Help = $"The size is right. Check the sign of the reduction formula: in which direction does the arm point after this turn?" }, new Slip { Code = "co-function-missed", Typed = () => $"{-(sq ? x : y)}/sqrt({n})", Help = reduced.flips ? "With 90° the ratio changes to its co-function." : "With 180° the ratio stays the same: `sin` stays `sin` and `cos` stays `cos`." }, new Slip { Code = "co-function-missed", Typed = () => $"{(sq ? x : y)}/sqrt({n})", Help = reduced.flips ? "With 90° the ratio changes to its co-function." : "With 180° the ratio stays the same: `sin` stays `sin` and `cos` stays `cos`." } },
                Working = () => new[] { $"`{reduced.text} = {reduced.plain}`", $"`= -({side}/sqrt({n})) = {ratio}`" },
                Show = Look("The arm has turned. Compare the sides of its new triangle with the triangle of P.", reduced.turn), Prove = Look($"The end of the arm is now at {place}. Divide the side that you need by r.", reduced.turn)
            });
            var twiceValue = sin2 ? new Fraction(2 * x * y, n) : new Fraction(x * x - y * y, n); string d = sin2 ? "sin" : "cos";
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Double angle from a point", Marks = 3, Level = 2, Ask = $"Determine the value of `{d} 2theta`.", Reply = Typed(twiceValue.ToString()), Follow = () => With(r => sin2 ? $"({2 * x * y})/{r}^2" : $"1 - {2 * y * y}/{r}^2"),
                Slips = { new Slip { Code = "ratio-doubled", Typed = () => $"{2 * (sin2 ? y : x)}/sqrt({n})", Help = $"`{d} 2theta` is not `2{d} theta`. Use the double angle formula." }, new Slip { Code = sin2 ? "two-forgotten" : "order-of-squares", Typed = () => (sin2 ? twiceValue / 2 : -twiceValue).ToString(), Help = sin2 ? "`sin 2theta` has a 2 in front of the product." : "It is the square of `cos` less the square of `sin`." } },
                Working = () => sin2 ? new[] { "`sin 2theta = 2sin theta * cos theta`", $"`= 2({SinA})({CosA})`", $"`= {twiceValue}`" } : new[] { "`cos 2theta = cos^2 theta - sin^2 theta`", $"`= ({CosA})^2 - ({SinA})^2`", $"`= {twiceValue}`" },
                Show = Look("The arm turned through θ once more. Is the new triangle twice as large? Which formula do you need?", A, () => twice = true),
                Prove = Look($"The arm at 2θ is in the {Quadrant(2 * A)}, where {d} is {(twiceValue.Top > 0 ? "positive" : "negative")}.", A, () => twice = true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "One ratio from another", Marks = 3, Level = 2, Ask = "Determine the value of `tan beta`.", Reply = Typed(tanB.ToString()),
                Slips = { new Slip { Code = "sign-of-side", Typed = () => (-tanB).ToString(), Help = $"The size is right. In which quadrant is OS, and which signs do `x` and `y` have there?" }, new Slip { Code = "tan-upside-down", Typed = () => (1 / tanB).ToString(), Help = "`tan beta` is `y` divided by `x`." }, new Slip { Code = "other-ratio", Typed = () => new Fraction(other, h).ToString(), Help = $"That is `{g} beta`. Which two sides does `tan beta` use?" } },
                Working = () => new[] { $"`{f} beta = {new Fraction(given, h)}`, so `{(bySin ? "y" : "x")} = {given}` and `r = {h}`", $"`{(bySin ? "x" : "y")}^2 = {h}^2 - {Sub(given)}^2 = {other * other}`, so `{(bySin ? "x" : "y")} = {other}` in the {Quadrant(B)}", $"`tan beta = y/x = {tanB}`" },
                Show = Look("First write the equation as one ratio. Then draw this triangle on paper. Which side don't you know yet?", 0, () => sides = true),
                Prove = Look($"S is in the {Quadrant(B)}: x is {(Cb > 0 ? "positive" : "negative")} and y is {(Sb > 0 ? "positive" : "negative")}.", 0, () => sides = true)
            });
            int first = sinGap ? y * Cb : x * Cb, next = sinGap ? -x * Sb : y * Sb; var top = new Fraction(first + next, h); string name = sinGap ? "sin(theta - beta)" : "cos(theta - beta)";
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Compound angle with two arms", Marks = 4, Level = 3, Ask = $"Determine the value of `{name}`.", Reply = Typed(Over(top)), Follow = () => With(r => $"({first + next})/({h}*{r})"),
                Slips = { new Slip { Code = "compound-sign", Typed = () => Over(new Fraction(first - next, h)), Help = "Look at the sign in the middle of the compound angle formula." }, new Slip { Code = "ratios-subtracted", Typed = () => sinGap ? $"{SinA} - {Sub(Sb)}/{h}" : $"{CosA} - {Sub(Cb)}/{h}", Help = "You can't work out the two ratios on their own and subtract. Use the compound angle formula." } },
                Working = () => new[] { sinGap ? "`sin(theta - beta) = sin theta * cos beta - cos theta * sin beta`" : "`cos(theta - beta) = cos theta * cos beta + sin theta * sin beta`", sinGap ? $"`= ({SinA})({Cb}/{h}) - ({CosA})({Sb}/{h})`" : $"`= ({CosA})({Cb}/{h}) + ({SinA})({Sb}/{h})`", $"`= ({first} {(next < 0 ? "-" : "+")} {Math.Abs(next)})/({h}sqrt({n}))`", $"`= {Over(top)}`" },
                Show = Look($"Look at the angle between the arm of the crane and OS. You need sin and cos of both angles.{(A < B ? " Here β is larger than θ, so θ − β is a negative angle." : "")}", 0, () => between = true),
                Prove = Look(sinGap ? $"θ − β is an angle in the {Quadrant(A - B)}, so its sine is {(top.Top > 0 ? "positive" : "negative")}." : $"θ − β is an angle in the {Quadrant(A - B)}, so its cosine is {(top.Top > 0 ? "positive" : "negative")}.", 0, () => between = true)
            });
            // Twice the coordinate of Q is whole numbers of 1, root 2 or root 3.
            string cos = Exact("cos", phi), sin = Exact("sin", phi), axis = askX ? "x" : "y"; int c = phi > 90 ? -1 : 1, w = phi == 45 || phi == 135 ? 2 : 3, whole, roots;
            int fromX = askX ? 1 : 0; int k1 = askX ? x : y, k2 = askX ? -y : x;                              // k1 cos(phi) + k2 sin(phi)
            if (w == 2) { whole = 0; roots = c * k1 + k2; } else if (phi == 30 || phi == 150) { roots = c * k1; whole = k2; } else { whole = c * k1; roots = k2; }
            string coordinate = whole % 2 == 0 && roots % 2 == 0 ? Sum((whole / 2, ""), (roots / 2, $"sqrt({w})")) : $"({Sum((whole, ""), (roots, $"sqrt({w})"))})/2";
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Where the arm stops", Marks = 4, Level = 4, Ask = $"From OP, the arm turns {phi}° anticlockwise and stops with its end above Q. Determine the `{axis}`-coordinate of Q in surd form.", Reply = Typed(coordinate),
                Slips =
                {
                    new Slip { Code = "ratio-not-coordinate", Typed = () => $"({coordinate})/sqrt({n})", Help = $"That is `{(askX ? "cos" : "sin")}` of the new angle. The coordinate also depends on the length of the arm." },
                    new Slip { Code = "ratios-added", Typed = () => $"{k1} + sqrt({n})*({(askX ? cos : sin)})", Help = "You can't work out the ratio of each angle on its own and add. Use the compound angle formula." },
                    new Slip { Code = "compound-sign", Typed = () => $"{k1}*({cos}) - ({k2})*({sin})", Help = "Look at the sign in the middle of the compound angle formula." }
                },
                Working = () => new[]
                {
                    askX ? $"`x_Q = OQ * cos(theta + {phi}°)` and `OQ = OP = sqrt({n})`" : $"`y_Q = OQ * sin(theta + {phi}°)` and `OQ = OP = sqrt({n})`",
                    askX ? $"`= sqrt({n})(cos theta * cos {phi}° - sin theta * sin {phi}°)`" : $"`= sqrt({n})(sin theta * cos {phi}° + cos theta * sin {phi}°)`",
                    askX ? $"`= sqrt({n})({CosA} * {Bracket(cos)} - {Bracket(SinA)} * {sin})`" : $"`= sqrt({n})({SinA} * {Bracket(cos)} + {Bracket(CosA)} * {sin})`", $"`= {coordinate}`"
                },
                Show = Look($"The arm has the same length as before. What is the angle from the positive x-axis to OQ?", phi), Prove = Look($"Q is on the {((askX ? Cos(A + phi) > 0 : Sin(A + phi) > 0) ? "positive" : "negative")} side, and the coordinate is shorter than the arm.", phi)
            });
        }
        static string Bracket(string v) => v.StartsWith("-") ? $"({v})" : v;
    }
}
