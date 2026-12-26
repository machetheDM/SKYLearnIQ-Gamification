using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A wind turbine whose blade has a length of 1 unit. The tip of blade A gives sin and cos of its angle, and one of them is called p.
    /// Other angles are other places of the blades. The circle of radius 1 is drawn 3 units large.
    /// </summary>
    public class TurbineReduction : MathsProblem
    {
        const double Big = 3; const string Violet = "7C3AED"; static readonly V3 Hub = new V3(0, 5.2, 0); const string Other = "sqrt(1 - p^2)";
        int a; bool bySin; string f, g;                      // sin a = p or cos a = p; g is the other ratio
        string S => bySin ? "p" : Other; string C => bySin ? Other : "p";

        Plane plane; Prop turbine; Outline arm, legX, legY, arc, arm2, legX2, legY2, arc2; Spot tipA, tipB, tipC, q; Name nameArc, nameX, nameY, nameOne, name2; LabSlider turn; double shown, ahead; string label = ""; bool general;
        Question missing;

        public override string Id => "exam-trig-reduction";
        public override string Title => "The blades of the wind turbine";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "You know one ratio of the angle of a blade. Write the ratios of many other angles with it, and then simplify an expression, all without a calculator.";
        public override string[] Problem => new[]
        {
            "A wind turbine near Jeffreys Bay has three blades of the same length, with angles of 120° between them. We use the length of a blade as 1 unit, and put the origin O at the hub, in the middle of the blades.",
            $"Blade OA stands at an angle of {a}° to the positive `x`-axis, measured anticlockwise. So its tip is the point `A(cos {a}° ; sin {a}°)`.",
            $"It is given that `{f} {a}° = p`. In question 1.1, write each answer in terms of `p`, in its simplest form.",
            "Answer ALL the questions WITHOUT using a calculator."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 5.3", "NSC November 2025 P2, question 5.1", "NSC May/June 2024 P2, question 5.1", "NSC May/June 2023 P2, question 5.2", "NSC November 2022 P2, question 5.2" };
        public override string Model => "You see the turbine from behind, so its blades turn anticlockwise. From the front they turn clockwise. The blades of a real turbine can be longer than 50 m.";
        public override string[] DataSheet => new[] { "`sin^2 A + cos^2 A = 1`", "`sin(A + B) = sin A * cos B + cos A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`", "`sin 2A = 2sin A * cos A`", "`cos 2A = cos^2 A - sin^2 A`", "`cos 2A = 1 - 2sin^2 A`", "`cos 2A = 2cos^2 A - 1`" };

        protected override void Build()
        {
            do { a = 14 + 2 * Random.Next(32); bySin = Random.Next(2) == 0; } while (a == 30 || a == 60 || a == 44 || a == 46 || bySin && a == 40 || !bySin && a == 20);          // no special angles, and no values of a paper
            f = bySin ? "sin" : "cos"; g = bySin ? "cos" : "sin"; Scene.Room = "TrigonometryWindFarm"; turbine = Scene.Add("TrigonometryTurbine", Hub.X, Hub.Y, 0.15);
            plane = new Plane(Scene, -1.3, 1.3, -1.2, 1.24, Big, Big, Hub) { Board = null, Grid = false, StepX = 1, StepY = 1 }; var circle = plane.Circle(Grey, 0, 0, 1); circle.Pixels = 1.5; circle.Dashed = true;
            double u = Cos(a), v = Sin(a); arc = plane.Line(Red); arc.Points = Plane.Round(0, 0, 0.26, 0, a); arc.Pixels = 2.5; arm = plane.Line(R, (0, 0), (u, v)); arm.Pixels = 4; legX = plane.Line(X, (0, 0), (u, 0)); legY = plane.Line(Y, (u, 0), (u, v)); legX.Pixels = legY.Pixels = 5;
            arm2 = plane.Line(Violet); arm2.Pixels = 4; legX2 = plane.Line(X); legY2 = plane.Line(Y); legX2.Pixels = legY2.Pixels = 4; legX2.Dashed = legY2.Dashed = true; arc2 = plane.Line(Violet); arc2.Pixels = 2.5;
            tipA = plane.Spot(R, u, v, "A", a); tipB = plane.Spot(Grey, Cos(a + 120), Sin(a + 120), "B", a + 120); tipC = plane.Spot(Grey, Cos(a + 240), Sin(a + 240), "C", a + 240); q = plane.Spot(Violet, 0, 0, "Q", 0);
            nameArc = plane.Name($"`{a}°`", 0.26 * Cos(a / 2.0), 0.26 * Sin(a / 2.0), a / 2.0, Red); nameX = plane.Name("", u / 2, 0, 270, X); nameY = plane.Name("", u, v / 2, 0, Y); nameOne = plane.Name("`1`", u / 2, v / 2, a + 90, R); name2 = plane.Name("", 0, 0, 0, Violet);
            turn = Slider("turn", "Turn the blades by", -180, 360, 2, 0, "°", () => { ahead = 0; label = ""; general = false; }); shown = a;
            Read("The first blade is at", () => general ? $"`{label}`" : $"`{Num(a + turn.Value, 0)}°`"); Read("It is in the", () => Quadrant(a + turn.Value));
            Formula = () => $"`{f} {a}° = p`"; AskInP(); AskValue(); Plain(); Message = "Read the problem. You can turn the blades with the slider.";
        }

        void Plain() { turn.Value = 0; ahead = 0; label = ""; general = false; }
        /// <summary>The blades turn until the first one stands at an angle, or, with ahead, stay where they are while another blade matters.</summary>
        Action Look(string say, double angle = double.NaN, double ahead = 0, string x = "") => () => { Plain(); if (!double.IsNaN(angle)) turn.Value = angle - a; this.ahead = ahead; if (x != "") { label = x; general = true; } Message = say; };

        protected override void Pose(double dt)
        {
            plane.Fill(74, 60, 14); double to = a + turn.Value; shown += (to - shown) * Math.Min(1, dt * 5); if (Math.Abs(to - shown) < 0.2) shown = to; turbine["Rotor"].Turn = new V3(0, 0, shown);
            double t = to + ahead, u = Cos(t), v = Sin(t); bool away = turn.Value != 0 || ahead != 0, moved = turn.Value != 0;
            arm2.Visible = legX2.Visible = legY2.Visible = arc2.Visible = name2.Visible = away; arm2.To((0, 0), (u, v)); legX2.To((0, 0), (u, 0)); legY2.To((u, 0), (u, v));
            q.Visible = q.Name.Visible = moved; q.To(u, v); q.Name.Side = t; tipB.Visible = tipB.Name.Visible = tipC.Visible = tipC.Name.Visible = !moved;
            double from = ahead != 0 ? a : 0, until = ahead != 0 ? a + ahead : t, size = Math.Abs(t) > a && ahead == 0 || ahead != 0 ? 0.42 : 0.6, mid = ahead != 0 ? a + ahead / 2 : t < 0 ? t / 2 : t < a ? t / 2 : Math.Max(t / 2, a + Math.Min(70, (t - a) / 2));
            arc2.Points = Plane.Round(0, 0, size, from, until); name2.To(size * Cos(mid), size * Sin(mid)); name2.Side = mid; name2.Text = general ? $"`{label}`" : ahead != 0 ? $"`{ahead:0}°`" : $"`{Num(t, 0)}°`";
            string hidden = missing.Closed ? $"`{Other}`" : "`?`"; nameX.Text = general ? "`cos x`" : bySin ? hidden : "`p`"; nameY.Text = general ? "`sin x`" : bySin ? "`p`" : hidden; nameArc.Text = general ? "`x`" : $"`{a}°`";
        }

        static Reply InP(string right) => Reply.Expression(right).With("p", "/", "√", "^", "(", ")", "−");
        static string Minus(string v) => v.StartsWith("-") ? v.Substring(1) : "-" + v;
        static string Angle(string ratio, int angle) => angle < 0 ? $"{ratio}({angle}°)" : $"{ratio} {angle}°";

        void AskInP()
        {
            // 1. The same ratio on the other side of an axis.
            var (one, formula) = bySin ? Random.Next(2) == 0 ? (180 + a, $"sin(180° + {a}°)") : (360 - a, $"sin(360° - {a}°)") : Random.Next(2) == 0 ? (180 - a, $"cos(180° - {a}°)") : (180 + a, $"cos(180° + {a}°)");
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Reduction in terms of a letter", Marks = 2, Level = 1, Ask = $"Write `{f} {one}°` in terms of `p`.", Reply = InP("-p"),
                Slips = { new Slip { Code = "sign-of-reduction", Typed = () => "p", Help = $"The size is right. Is `{f}` positive or negative in the {Quadrant(one)}?" }, new Slip { Code = "angle-as-factor", Typed = () => $"{one}p/{a}", Help = "The ratio doesn't grow with the angle. Use a reduction formula." } },
                Working = () => new[] { $"`{f} {one}° = {formula} = -{f} {a}°`", "`= -p`" },
                Show = Look("Q shows the new place of the blade. Compare its triangle with the triangle of A.", one), Prove = Look($"The triangles have the same sides. The {(bySin ? "green" : "blue")} side now points {(bySin ? "down" : "to the left")}, so the ratio is negative.", one)
            });
            // 2. The other side of the triangle, by way of a co-function.
            var (two, step, minus) = bySin ? Random.Next(2) == 0 ? (90 + a, $"sin(90° + {a}°)", false) : (a - 90, $"-sin(90° - {a}°)", true) : Random.Next(2) == 0 ? (90 - a, $"cos(90° - {a}°)", false) : (90 + a, $"cos(90° + {a}°)", true);
            string answer = (minus ? "-" : "") + Other;
            Questions.Add(missing = new Question
            {
                Number = "1.1.2", Concept = "Co-function and the missing side", Marks = 3, Level = 2, Ask = $"Write `{Angle(f, two)}` in terms of `p`.", Reply = InP(answer),
                Slips = { new Slip { Code = "sign-of-reduction", Typed = () => Minus(answer), Help = $"The size is right. In which quadrant is {two}°, and which sign does `{f}` have there?".Replace("is -", "is −") }, new Slip { Code = "co-function-missed", Typed = () => minus ? "-p" : "p", Help = "With 90° the ratio changes to its co-function." }, new Slip { Code = "side-without-root", Typed = () => (minus ? "-" : "") + "(1 - p)", Help = "Use Pythagoras: the squares of the two sides add up to 1." } },
                Working = () => new[] { $"`{Angle(f, two)} = {step} = {(minus ? "-" : "")}{g} {a}°`", $"`{g}^2 {a}° = 1 - {f}^2 {a}° = 1 - p^2`", $"`{Angle(f, two)} = {answer}`" },
                Show = Look("Compare the dashed triangle with the triangle of A. Which side of the triangle of A do you need now? The blade is 1 long.", two), Prove = Look("Compare the dashed triangle with the triangle of A: the blue and the green side changed places.", two)
            });
            // 3. Twice the angle.
            int kind = Random.Next(3), twice = 2 * a; string cosTwice = bySin ? "1 - 2p^2" : "2p^2 - 1", rule = bySin ? $"1 - 2sin^2 {a}°" : $"2cos^2 {a}° - 1"; int three = kind == 0 ? -twice : kind == 1 ? 360 - twice : twice; string d = kind == 2 ? "sin" : "cos", right = kind == 2 ? $"2p*{Other}" : cosTwice;
            Questions.Add(new Question
            {
                Number = "1.1.3", Concept = "Double angle in terms of a letter", Marks = 3, Level = 2, Ask = $"Write `{Angle(d, three)}` in terms of `p`.", Reply = InP(right),
                Slips = { new Slip { Code = "ratio-doubled", Typed = () => kind == 2 == bySin ? "2p" : $"2{Other}", Help = $"`{d} {twice}°` is not `2{d} {a}°`. Use a double angle formula." }, new Slip { Code = kind == 2 ? "two-forgotten" : "sign-of-reduction", Typed = () => kind == 2 ? $"p*{Other}" : bySin ? "2p^2 - 1" : "1 - 2p^2", Help = kind == 2 ? "There is a 2 in front of the product." : "Check the form of `cos 2A` that you chose. And does `cos` change its sign when the blade is below the `x`-axis?" } },
                Working = () => kind == 2 ? new[] { $"`sin {twice}° = 2sin {a}° * cos {a}°`", $"`= 2({S})({C})`", $"`= {right}`" } : new[] { $"`{Angle("cos", three)} = cos {twice}°`", $"`= {rule}`", $"`= {right}`" },
                Show = Look($"How many times does the angle of A fit into {twice}°?" + (kind == 2 ? "" : " First find a positive angle with the same cos."), three), Prove = Look($"The blade is in the {Quadrant(three)}, so {d} is {(Value(d, three) > 0 ? "positive" : "negative")}. Your expression must be {(Value(d, three) > 0 ? "positive" : "negative")} too, for this p.", three)
            });
            // 4. Another blade: a compound angle with 120° or 240°.
            bool third = Random.Next(2) == 0, height = Random.Next(2) == 0; int on = third ? 240 : 120, four = a + on; string blade = third ? "OC" : "OB", h = height ? "sin" : "cos";
            string first = height ? S : C, second = height ? C : S; bool plus = height != third;                 // the first term is always minus a half
            string compound = $"(-{first} {(plus ? "+" : "-")} sqrt(3)*{second})/2", wrong = $"(-{first} {(plus ? "-" : "+")} sqrt(3)*{second})/2", c = Exact("cos", on), s = Exact("sin", on);
            Questions.Add(new Question
            {
                Number = "1.1.4", Concept = "Compound angle with a special angle", Marks = 4, Level = 3, Ask = $"Blade {blade} is {on}° further than OA, so it stands at {four}°. Write `{h} {four}°`, the `{(height ? "y" : "x")}`-coordinate of its tip, in terms of `p`.", Reply = InP(compound),
                Slips = { new Slip { Code = "compound-sign", Typed = () => wrong, Help = "The two parts are right. Check the sign in the formula, and the signs of the special angle." }, new Slip { Code = "ratios-added", Typed = () => $"{first} {(height ? third ? "- sqrt(3)/2" : "+ sqrt(3)/2" : "- 1/2")}", Help = "You can't work out the ratio of each angle on its own and add. Use the compound angle formula." } },
                Working = () => new[] { $"`{h} {four}° = {h}({a}° + {on}°)`", height ? $"`= sin {a}° * cos {on}° + cos {a}° * sin {on}°`" : $"`= cos {a}° * cos {on}° - sin {a}° * sin {on}°`", $"`= {first} * ({c}) {(height ? "+" : "-")} {second} * {(s.StartsWith("-") ? $"({s})" : s)}`", $"`= {compound}`" },
                Show = Look($"Look at blade {blade}. Its angle is the angle of OA and {on}° more. You can find the ratios of {on}° from a special angle.", double.NaN, on), Prove = Look($"The tip of {blade} is {(height ? Sin(four) > 0 ? "above" : "below" : Cos(four) > 0 ? "on the right of" : "on the left of")} the hub, so {h} {four}° is {(Value(h, four) > 0 ? "positive" : "negative")}.", double.NaN, on)
            });
            // 5. Half of an angle whose cosine is p.
            int whole = bySin ? 90 - a : a, half = whole / 2; bool cosine = Random.Next(2) == 0; string w = cosine ? "cos" : "sin", root = cosine ? "sqrt((1 + p)/2)" : "sqrt((1 - p)/2)";
            Questions.Add(new Question
            {
                Number = "1.1.5", Concept = "Half of the angle", Marks = 3, Level = 4, Ask = $"Write `{w} {half}°` in terms of `p`.", Reply = InP(root),
                Slips = { new Slip { Code = "ratio-halved", Typed = () => "p/2", Help = $"Half of the angle doesn't give half of the ratio. Write `cos {whole}°` as the cosine of a double angle." }, new Slip { Code = "sign-in-root", Typed = () => cosine ? "sqrt((1 - p)/2)" : "sqrt((1 + p)/2)", Help = $"That is `{(cosine ? "sin" : "cos")} {half}°`. Which form of `cos 2A` has only `{w}` in it?" }, new Slip { Code = "root-forgotten", Typed = () => cosine ? "(1 + p)/2" : "(1 - p)/2", Help = $"That is `{w}^2 {half}°`. One more step." } },
                Working = () => new[] { bySin ? $"`cos {whole}° = sin {a}° = p`" : $"`{whole}° = 2 * {half}°`", cosine ? $"`cos {whole}° = 2cos^2 {half}° - 1 = p`" : $"`cos {whole}° = 1 - 2sin^2 {half}° = p`", $"`{w} {half}° = {root}`, positive because {half}° is in the first quadrant" },
                Show = Look($"The blade stands at {half}°. What is twice this angle? How does that angle belong to the angle of A?", half), Prove = Look($"Twice {half}° is {whole}°, and cos {whole}° is p. In the first quadrant all the ratios are positive.", half)
            });
        }

        /// <summary>The size of a ratio of a special angle, squared.</summary>
        static Fraction Square(string f, int angle) { double v = Value(f, angle); return new[] { new Fraction(1, 4), new Fraction(1, 2), new Fraction(3, 4), new Fraction(1), new Fraction(1, 3), new Fraction(3) }.First(k => Math.Abs(k.Value - v * v) < 1e-9); }

        void AskValue()
        {
            bool sines = Random.Next(2) == 0; string x = sines ? "sin x" : "cos x";
            // Each ratio with its sign, and its angle as a number of degrees plus or minus x.
            var same = sines ? new[] { ("sin(180° - x)", 1, 180, -1), ("sin(180° + x)", -1, 180, 1), ("sin(360° - x)", -1, 360, -1), ("sin(-x)", -1, 0, -1) } : new[] { ("cos(180° - x)", -1, 180, -1), ("cos(180° + x)", -1, 180, 1), ("cos(360° - x)", 1, 360, -1), ("cos(-x)", 1, 0, -1) };
            var co = sines ? new[] { ("cos(90° - x)", 1, 90, -1), ("cos(90° + x)", -1, 90, 1) } : new[] { ("sin(90° - x)", 1, 90, -1), ("sin(90° + x)", 1, 90, 1) };
            var one = same[Random.Next(same.Length)]; var two = co[Random.Next(co.Length)]; bool turned = Random.Next(2) == 0; var top = turned ? two : one; var under = turned ? one : two;
            int[] angles = { 120, 135, 150, 210, 225, 240, 300, 315, 330 }; string[] names = { "sin", "cos", "tan" }; string r1, r2; int a1, a2; Fraction square;
            do { r1 = names[Random.Next(3)]; r2 = names[Random.Next(3)]; a1 = angles[Random.Next(9)]; a2 = angles[Random.Next(9)]; square = Square(r1, a1) / Square(r2, a2); } while (r1 == r2 || a1 == a2 || square == 1);
            string v1 = Exact(r1, a1), v2 = Exact(r2, a2); int sign = top.Item2 * under.Item2 * (v1.StartsWith("-") ? -1 : 1) * (v2.StartsWith("-") ? -1 : 1);
            var (outside, inside) = Surd(square.Top * square.Low); var k = new Fraction(outside, square.Low); string size = inside == 1 ? k.ToString() : $"{(k.Top == 1 ? "" : $"{k.Top}")}sqrt({inside}){(k.IsWhole ? "" : $"/{k.Low}")}", answer = (sign < 0 ? "-" : "") + size;
            string Part(int by, string of) => by < 0 ? $"(-{of})" : of; string In(string v) => v.StartsWith("-") || v.Contains("/") ? $"({v})" : v;
            string Small(string f, int angle) { int m = angle > 270 ? 360 - angle : angle > 180 ? angle - 180 : 180 - angle; return $"`{f} {angle}° = {(Value(f, angle) < 0 ? "-" : "")}{f} {m}° = {Exact(f, angle)}`"; }
            string sentence = $"({top.Item1} * {r1} {a1}°)/({under.Item1} * {r2} {a2}°)"; double place = one.Item3 + one.Item4 * a;
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Reductions and special angles in one expression", Marks = 5, Level = 3, Ask = $"Here `x` is any angle for which the expression is defined. Determine the value of `{sentence}`.", Reply = Reply.Exact(answer).With("/", "√", "−", "(", ")"),
                Slips = { new Slip { Code = "sign-lost", Typed = () => Minus(answer), Help = "The size is right. Count your minus signs: two from the reductions with `x`, and two from the special angles." }, new Slip { Code = "divided-wrong-way", Typed = () => $"{(sign < 0 ? "-" : "")}1/({size})", Help = "You divided the wrong way round. Which special angle is below the line?" } },
                Working = () => new[] { $"`{top.Item1} = {(top.Item2 < 0 ? "-" : "")}{x}`", $"`{under.Item1} = {(under.Item2 < 0 ? "-" : "")}{x}`", Small(r1, a1), Small(r2, a2), $"`({Part(top.Item2, x)} * {In(v1)})/({Part(under.Item2, x)} * {In(v2)}) = {answer}`" },
                Show = Look("Reduce one ratio at a time. In the scene, x is the angle of blade A, and Q shows one of the angles in the question.", place, 0, one.Item1.Substring(4, one.Item1.Length - 5)),
                Prove = Look($"Both ratios with x become {(sines ? "sin x" : "cos x")}, with a plus or a minus. So x cancels, and the value is the same for every x.", place, 0, one.Item1.Substring(4, one.Item1.Length - 5))
            });
        }
    }
}
