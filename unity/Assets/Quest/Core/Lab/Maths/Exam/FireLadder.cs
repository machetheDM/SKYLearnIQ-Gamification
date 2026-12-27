using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// The ladder of a fire engine turns about O, the origin of an upright plane. Its height is sin and its reach is cos of its angle. A ladder at the angle 90° - x
    /// has the height and the reach of a ladder at x the other way round, and most of the questions use that. The ladder of 1 unit is drawn 4.4 units long.
    /// </summary>
    public class FireLadder : MathsProblem
    {
        const double Big = 4.4; const string Violet = "7C3AED"; static readonly V3 Pivot = new V3(0, 2, 0);
        int g, half, c1; bool sine;                                      // sin g = k; question 1.2.2 asks c1 sin^2 or c1 cos^2 of half, which is (90 - g)/2
        int a, b, n, form; bool under;                                   // question 1.3, with 2a + 2b = 90
        int c2; bool product, plus, ofSin;                               // question 1.4
        int step, first, last; bool from30;                              // question 1.5

        Plane plane; Prop engine; Outline arm, legX, legY, arc, arm2, legX2, legY2, arc2, middle; Outline[] fan; Spot o, t, f; Name nameR, nameX, nameY, nameA, nameA2; LabSlider raise; double shown;
        double other = double.NaN; string angle = "", angle2 = "", height = "", reach = "", length = ""; bool line45; int show5; Question co;

        public override string Id => "exam-trig-exact-values";
        public override string Title => "The ladder of the fire engine";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Show where two important identities come from. Then use them, and pairs of angles that add up to 90°, to find values without a calculator.";
        public override string[] Problem => new[]
        {
            "The fire station in Polokwane tests the ladder of a new fire engine. The ladder OT turns about the point O. F is the point straight below the top T, on the level line through O.",
            "So OF is the reach of the ladder, and FT is its height above O. The angle between the ladder and the level line is `theta`, with `0° < theta < 90°`.",
            "If a question says that the ladder has any length `r`, then `OT = r`, `OF = x` and `FT = y`.",
            "In all the other questions the ladder is 1 unit long. So its reach is `cos theta`, and its height is `sin theta`.",
            "Answer ALL the questions WITHOUT using a calculator."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 5.1", "NSC May/June 2025 P2, question 5.3", "NSC November 2024 P2, question 5.2", "NSC May/June 2021 P2, question 5.2", "NSC November 2019 P2, question 5.2", "NSC November 2019 P2, question 5.3" };
        public override string Model => "A real ladder of this kind can be 30 m long or more. It bends a little, and it may not stand at every angle, because the fire engine could fall over.";
        public override string[] DataSheet => new[] { "`sin 2A = 2sin A * cos A`", "`cos 2A = cos^2 A - sin^2 A`", "`cos 2A = 1 - 2sin^2 A`", "`cos 2A = 2cos^2 A - 1`", "`sin(A + B) = sin A * cos B + cos A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`" };

        void Choose()
        {
            do g = 12 + 2 * Random.Next(33); while (new[] { 20, 30, 40, 54, 60, 64, 68, 70 }.Contains(g)); half = (90 - g) / 2; c1 = 2 * (1 + Random.Next(4)); sine = Random.Next(2) == 0;
            do { a = 4 + Random.Next(17); n = 6 + 2 * Random.Next(4); } while (a == 10 || a == 15 || a == half || a == 45 - half); b = 45 - a; form = Random.Next(6); under = Random.Next(3) == 0;
            product = Random.Next(2) == 0; plus = Random.Next(2) == 0; ofSin = Random.Next(2) == 0; do c2 = 4 + 2 * Random.Next(4); while (c2 == c1);
            step = new[] { 1, 2, 3, 5, 6 }[Random.Next(5)]; from30 = Random.Next(2) == 0; first = from30 ? 30 : 30 + step; last = from30 ? 60 - step : 60;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryFireYard"; engine = Scene.Add("TrigonometryFireEngine", 0, 0, 0);
            plane = new Plane(Scene, -0.5, 1.2, -0.44, 1.12, Big, Big, Pivot) { Board = null, Grid = false, Numbers = false, StepX = 1, StepY = 1, NameX = "", NameY = "" };
            middle = plane.Line(Grey, (0, 0), (Cos(45), Sin(45))); middle.Dashed = true; middle.Pixels = 2; fan = Enumerable.Range(0, 30).Select(_ => plane.Line(R)).ToArray();
            arc = plane.Line(Red); arc.Pixels = 3; legX = plane.Line(X); legY = plane.Line(Y); legX.Pixels = legY.Pixels = 5; arm = plane.Line(R); arm.Pixels = 5;
            arc2 = plane.Line(Violet); arc2.Pixels = 3; legX2 = plane.Line(X); legY2 = plane.Line(Y); legX2.Pixels = legY2.Pixels = 4; legX2.Dashed = legY2.Dashed = true; arm2 = plane.Line(Violet); arm2.Pixels = 4;
            o = plane.Spot(Ink, 0, 0, "O", 200); f = plane.Spot(X, 1, 0, "F", 300); t = plane.Spot(R, 0, 1, "T", 45);
            nameR = plane.Name("", 0, 0, 0, R); nameX = plane.Name("", 0, 0, 270, X); nameY = plane.Name("", 0, 0, 0, Y); nameA = plane.Name("", 0, 0, 0, Red); nameA2 = plane.Name("", 0, 0, 0, Violet);
            raise = Slider("raise", "Raise the ladder to", 1, 89, 1, 34, "°", () => { double v = raise.Value; Plain(); raise.Value = v; Message = "The higher the ladder stands, the shorter is its reach."; }); shown = 34;
            Read("The ladder stands at", () => show5 > 0 ? "many angles" : $"`{(angle == "" ? $"{Num(raise.Value, 0)}°" : angle)}`"); Read("Its height is", () => Number(Sin(raise.Value))); Read("Its reach is", () => Number(Cos(raise.Value)));
            Formula = () => length == "r" ? "`T(x ; y)`" : show5 > 0 ? "slope of the ladder: `tan theta = (sin theta)/(cos theta)`" : $"`T(cos {In(angle)} ; sin {In(angle)})`";
            Origins(); InLetters(); Value2(); HalfAngles(); LongProduct(); Plain(); Message = "Read the problem. Raise the ladder with the slider, and watch its height and its reach.";
        }

        string In(string text) => text == "" ? $"{Num(raise.Value, 0)}°" : text.Contains(" ") ? $"({text})" : text;
        string Number(double v) => length == "r" || angle != "" && !angle.EndsWith("°") || show5 > 0 ? "?" : Num(v, 2);
        void Plain() { raise.Value = 34; other = double.NaN; angle = angle2 = height = reach = ""; length = "1"; line45 = false; show5 = 0; }
        /// <summary>The first ladder, in brown, stands at one angle, and a second one, in violet, at another.</summary>
        Action Look(string say, double at, double other = double.NaN, string angle = "", string angle2 = "", string height = "", string reach = "", string length = "1", bool line = false, int fan = 0) => () =>
        { Plain(); raise.Value = at; this.other = other; this.angle = angle; this.angle2 = angle2; this.height = height; this.reach = reach; this.length = length; line45 = line; show5 = fan; Message = say; };

        protected override void Pose(double dt)
        {
            plane.Fill(66, 60, 10); double to = show5 > 0 ? first : raise.Value; shown += (to - shown) * Math.Min(1, dt * 5); if (Math.Abs(to - shown) < 0.1) shown = to; engine["Ladder"].Turn = new V3(0, 0, shown);
            bool one = show5 == 0, two = one && !double.IsNaN(other); double u = Cos(shown), v = Sin(shown);
            foreach (var d in new Drawn[] { arc, legX, legY, arm, t, f }) d.Visible = one; foreach (var d in new Drawn[] { arc2, legX2, legY2, arm2 }) d.Visible = two; foreach (var m in new[] { t.Name, f.Name, nameR, nameX, nameY, nameA }) m.Visible = one; nameA2.Visible = two; middle.Visible = line45;
            arm.To((0, 0), (u, v)); legX.To((0, 0), (u, 0)); legY.To((u, 0), (u, v)); t.To(u, v); t.Name.Side = shown; f.To(u, 0); arc.Points = Plane.Round(0, 0, 0.2, 0, shown);
            nameR.Text = $"`{length}`"; nameR.To(u / 2, v / 2); nameR.Side = shown + 90; nameX.To(u / 2, 0); nameY.To(u, v / 2); string at = angle == "" ? $"{Num(raise.Value, 0)}°" : angle; nameA.Text = $"`{at}`"; nameA.To(0.2 * Cos(shown / 2), 0.2 * Sin(shown / 2)); nameA.Side = shown / 2;
            nameX.Text = reach != "" ? reach : $"`cos {In(angle)}`"; nameY.Text = height != "" ? height : $"`sin {In(angle)}`";
            if (two) { double w = Cos(other), z = Sin(other); arm2.To((0, 0), (w, z)); legX2.To((0, 0), (w, 0)); legY2.To((w, 0), (w, z)); arc2.Points = Plane.Round(0, 0, 0.36, 0, other); nameA2.Text = $"`{(angle2 == "" ? $"{Num(other, 0)}°" : angle2)}`"; double mid = other > shown ? (shown + other) / 2 : other / 2; nameA2.To(0.36 * Cos(mid), 0.36 * Sin(mid)); nameA2.Side = mid; }
            for (int i = 0; i < fan.Length; i++)
            {
                int x = first + i * step; fan[i].Visible = show5 > 0 && x <= last; if (!fan[i].Visible) continue; bool alone = show5 == 2 && x == Alone, same = show5 == 2 && x == 45;
                fan[i].To((0, 0), (Cos(x), Sin(x))); fan[i].Colour = alone ? Red : same ? Ink : show5 == 2 ? x < 45 ? TrigonometryBoard.X : Violet : R; fan[i].Pixels = alone ? 5 : 2;
            }
            nameA2.Colour = show5 == 2 ? Red : Violet; if (show5 == 2) { nameA2.Visible = true; nameA2.Text = $"`{Alone}°`"; nameA2.To(Cos(Alone), Sin(Alone)); nameA2.Side = Alone; }
        }

        int Alone => from30 ? 30 : 60;
        static Reply InLetter(string right, string letter) => Reply.Expression(right).With(letter, "/", "^", "(", ")", "+", "−");

        void Origins()
        {
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Where tan = sin/cos comes from", Marks = 2, Level = 1, Ask = "The ladder has any length `r`. Show that `(sin theta)/(cos theta) = tan theta`. Complete the proof.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Proof", "Reason" }, Rows = new[] { "`sin theta =` [0] and `cos theta =` [1] | triangle OFT", "`(sin theta)/(cos theta) =` [2] | divide, and `r` cancels", "`= tan theta` | definition of `tan`" },
                    All = new[]
                    {
                        new Gap("`y/r`", "`x/r`", "`y/x`") { Help = "`sin` is the side opposite the angle, divided by the hypotenuse. The ladder is the hypotenuse." },
                        new Gap("`x/r`", "`y/r`", "`x/y`") { Help = "`cos` is the side next to the angle, divided by the hypotenuse." },
                        new Gap("`y/x`", "`x/y`", "`(xy)/r^2`") { Help = "To divide by a fraction, multiply by the fraction upside down: `y/r * r/x`." }
                    }
                },
                Why = "`(sin theta)/(cos theta) = (y/r)/(x/r) = y/r * r/x = y/x = tan theta`.",
                Show = Look("Look at the right-angled triangle OFT. Which side is opposite `theta`, and which side is next to it?", 40, angle: "theta", height: "`y`", reach: "`x`", length: "r"),
                Prove = Look("`tan theta` is the slope of the ladder: its height divided by its reach. The length of the ladder doesn't matter.", 58, angle: "theta", height: "`y`", reach: "`x`", length: "r")
            });
            Questions.Add(new Question
            {
                Number = "1.1.2", Concept = "Where sin² + cos² = 1 comes from", Marks = 2, Level = 1, Ask = "The ladder has any length `r`. Use the triangle OFT to show that `sin^2 theta + cos^2 theta = 1`. Complete the proof.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Proof", "Reason" }, Rows = new[] { "`sin^2 theta + cos^2 theta =` [0] | square both ratios, and add", "`x^2 + y^2 = r^2` | [1]", "`sin^2 theta + cos^2 theta = r^2/r^2 = 1` | substitute" },
                    All = new[]
                    {
                        new Gap("`(y^2 + x^2)/r^2`", "`(y + x)^2/r^2`", "`(y^2 + x^2)/(2r^2)`") { Help = "Square each fraction first. Then add two fractions that have the same denominator." },
                        new Gap("Pythagoras", "sine rule", "area of a triangle") { Help = "The triangle has a right angle at F. What do you know about the squares of its sides?" }
                    }
                },
                Why = "`(y/r)^2 + (x/r)^2 = (y^2 + x^2)/r^2`, and `x^2 + y^2 = r^2` in the right-angled triangle OFT.",
                Show = Look("The triangle OFT has a right angle at F. The ladder is its longest side.", 40, angle: "theta", height: "`y`", reach: "`x`", length: "r"),
                Prove = Look("With a ladder of 1 unit, the height is `sin theta` and the reach is `cos theta`. Their squares always add up to `1^2`.", 58, angle: "theta")
            });
        }

        void InLetters()
        {
            int h = c1 / 2; string f = sine ? "sin" : "cos", s = sine ? "-" : "+", o = sine ? "+" : "-", lead = h == 1 ? "" : $"{h}", right = h == 1 ? $"1 {s} k" : $"{h}(1 {s} k)", rule = sine ? "1 - 2sin^2" : "2cos^2"; int whole = 90 - g;
            Questions.Add(co = new Question
            {
                Number = "1.2.1", Concept = "Co-function in terms of a letter", Marks = 1, Level = 1, Ask = $"It is given that `sin {g}° = k`. Write down `cos {whole}°` in terms of `k`.", Reply = InLetter("k", "k"),
                Slips = { new Slip { Code = "co-function-missed", Typed = () => "1 - k", Help = $"The angles add up to 90°, but the ratios don't add up to 1. Compare the ladders at {g}° and at {whole}°." }, new Slip { Code = "sign-of-reduction", Typed = () => "-k", Help = $"{whole}° is in the first quadrant. Which sign does `cos` have there?" } },
                Working = () => new[] { $"`cos {whole}° = cos(90° - {g}°) = sin {g}° = k`" },
                Show = Look($"The brown ladder stands at {g}°, and its height is `k`. The violet ladder stands at {whole}°. Compare the two triangles.", g, whole, height: "`k`"), Prove = Look($"The violet ladder at {whole}° reaches just as far as the brown ladder is high. The two triangles have the same sides.", g, whole, height: "`k`")
            });
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "Square of a ratio from a double angle", Marks = 3, Level = 2, Ask = $"Hence, determine `{c1}{f}^2 {half}°` in terms of `k`.", Reply = InLetter(right, "k"),
                Follow = () =>
                {
                    if (!co.Missed) return null; string own = co.Typed.Substring(co.Typed.LastIndexOf('=') + 1);
                    try { return Expr.Read(own).Vars().All(v => v == "k") ? InLetter($"{h}*(1 {s} ({own}))", "k") : null; } catch (MathError) { return null; }
                },
                Slips =
                {
                    new Slip { Code = "other-double-angle", Typed = () => $"{h}(1 {o} k)", Help = $"That is `{c1}{(sine ? "cos" : "sin")}^2 {half}°`. Which form of `cos 2A` has only `{f}` in it?" },
                    new Slip { Code = "ratio-squared", Typed = () => $"{c1}k^2", Help = $"`k` belongs to an angle of {whole}°, and not to {half}°. How are these two angles connected?" },
                    new Slip { Code = "factor-forgotten", Typed = () => h == 1 ? $"(1 {s} k)/2" : $"1 {s} k", Help = h == 1 ? $"That is `{f}^2 {half}°`. There is still a 2 in front of it." : $"That is `2{f}^2 {half}°`. The question asks for `{c1}{f}^2 {half}°`." }
                },
                Working = () => new[] { sine ? $"`cos {whole}° = 1 - 2sin^2 {half}°`" : $"`cos {whole}° = 2cos^2 {half}° - 1`", $"`2{f}^2 {half}° = 1 {s} cos {whole}° = 1 {s} k`", $"`{c1}{f}^2 {half}° = {right}`" }.Take(h == 1 ? 2 : 3).ToArray(),
                Show = Look($"The brown ladder stands at {half}°. The violet ladder stands at twice that angle. Which double angle formula connects them?", half, whole), Prove = Look($"`{f} {half}°` is about {Num(Value(f, half), 2)}, and `k` is about {Num(Sin(g), 2)}. So both sides are about {Num(c1 * Math.Pow(Value(f, half), 2), 1)}.", half, whole)
            });
        }

        void Value2()
        {
            string B(string ratio) => $"{ratio}^2 {b}°"; bool minus = form > 2;
            string twice = new[] { $"{B("cos")} - {B("sin")}", $"1 - 2{B("sin")}", $"2{B("cos")} - 1", $"{B("sin")} - {B("cos")}", $"2{B("sin")} - 1", $"1 - 2{B("cos")}" }[form], once = $"{n}sin {a}° * cos {a}°", sign = minus ? "-" : "";
            var size = under ? new Fraction(n, 2) : new Fraction(2, n); string right = sign + size, top = under ? once : twice, low = under ? twice : once, d = $"{sign}cos {2 * b}°", s = $"{n / 2}sin {2 * a}°";
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "A value from two double angles", Marks = 4, Level = 3, Ask = $"Determine the value of `({top})/({low})`.", Reply = Reply.Exact(right).With("/", "−", "√"),
                Slips =
                {
                    new Slip { Code = "sign-lost", Typed = () => (minus ? "" : "-") + size, Help = $"The size is right. Is `{twice}` equal to `cos {2 * b}°` or to `-cos {2 * b}°`?" },
                    new Slip { Code = "two-forgotten", Typed = () => sign + (under ? $"{n}" : $"1/{n}"), Help = $"`sin {a}° * cos {a}°` is only half of `sin {2 * a}°`." },
                    new Slip { Code = "divided-wrong-way", Typed = () => sign + 1 / size, Help = "You divided the wrong way round. Which part is below the line?" },
                    new Slip { Code = "two-doubled", Typed = () => sign + (under ? $"{2 * n}" : $"1/{2 * n}"), Help = $"`2sin {a}° * cos {a}° = sin {2 * a}°`. How many times does this fit into `{once}`?" }
                },
                Working = () => new[] { $"`{twice} = {d}`", $"`{once} = {n / 2} * 2sin {a}° * cos {a}° = {s}`", $"`cos {2 * b}° = cos(90° - {2 * a}°) = sin {2 * a}°`", under ? $"`({s})/({sign}sin {2 * a}°) = {right}`" : $"`({sign}sin {2 * a}°)/({s}) = {right}`" },
                Show = Look($"The ladders stand at the two angles of the question: {b}° and {a}°. Write the part with {b}° as one ratio, and the part with {a}° as one ratio.", b, a),
                Prove = Look($"Now the ladders stand at {2 * a}° and {2 * b}°. The height of the one is the reach of the other, so `sin {2 * a}° = cos {2 * b}°`, and they cancel.", 2 * a, 2 * b)
            });
        }

        void HalfAngles()
        {
            string A = plus ? "45° + beta/2" : "45° - beta/2", twice = plus ? "90° + beta" : "90° - beta", given = product ? "cos beta" : "sin beta", q = ofSin ? "sin" : "cos"; int h = c2 / 2;
            bool adds = ofSin == plus; string s = adds ? "+" : "-", asked = product ? $"{c2}sin({A}) * cos({A})" : $"{c2}{q}^2 ({A})", right = product ? $"{h}p" : $"{h}(1 {s} p)", way = ofSin ? "-" : "+"; int beta = 36; double p = product ? Cos(beta) : Sin(beta), stand = plus ? 45 + beta / 2 : 45 - beta / 2;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Half angles with 45°", Marks = 4, Level = 3, Ask = $"It is given that `{given} = p`, with `0° < beta < 90°`. Determine `{asked}` in terms of `p`.", Reply = InLetter(right, "p"),
                Slips =
                {
                    new Slip { Code = product ? "two-forgotten" : "sign-of-co-function", Typed = () => product ? $"{c2}p" : $"{h}(1 {(adds ? "-" : "+")} p)", Help = product ? "`sin A * cos A` is only half of `sin 2A`." : $"The size of each part is right. Check the sign: what is `cos({twice})`, and which form of `cos 2A` did you use?" },
                    new Slip { Code = product ? "sign-of-co-function" : "factor-forgotten", Typed = () => product ? $"-{h}p" : h == 1 ? $"(1 {s} p)/2" : $"1 {s} p", Help = product ? $"Is `sin({twice})` positive or negative? {(plus ? "It is in the second quadrant." : "It is in the first quadrant.")}" : $"That is `2{q}^2 ({A})`. The question has {c2} in front." }
                },
                Working = () => product ? new[] { $"`{asked} = {h}sin(2({A}))`", $"`= {h}sin({twice})`", $"`= {h}cos beta`", $"`= {right}`" }
                    : new[] { ofSin ? $"`cos 2A = 1 - 2sin^2 A`, so `{c2}sin^2 A = {h}(1 - cos 2A)`" : $"`cos 2A = 2cos^2 A - 1`, so `{c2}cos^2 A = {h}(1 + cos 2A)`", $"`A = {A}`, so `2A = {twice}`", $"`cos({twice}) = {(plus ? "-" : "")}sin beta = {(plus ? "-" : "")}p`", $"`{asked} = {right}`" },
                Show = Look($"The ladder stands `beta/2` {(plus ? "above" : "below")} the dashed line of 45°. What is twice the angle of the ladder? Which double angle formula fits the question?", stand, angle: A, height: "height", reach: "reach", line: true),
                Prove = Look($"Here `beta = {beta}°`, so the ladder stands at {stand}° and `p` is about {Num(p, 2)}. The question and the answer both give about {Num(product ? h * p : h * (adds ? 1 + p : 1 - p), 1)}.", stand, line: true)
            });
        }

        void LongProduct()
        {
            string right = from30 ? "sqrt(3)/3" : "sqrt(3)", sum = $"`tan {first}° * tan {first + step}° * tan {first + 2 * step}° * ... * tan {last}°`"; int one = 30 + step, two = one + step; bool alone45 = 15 % step == 0;
            string pairs = $"`tan {one}° * tan {90 - one}° = 1`{(step < 5 ? "," : " and")} `tan {two}° * tan {90 - two}° = 1`{(step < 5 ? ", and so on" : "")}";
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "A long product of tan", Marks = 4, Level = 4, Ask = $"Determine the value of the product {sum}. The angles go up in steps of {step}°.", Reply = Reply.Exact(right).With("√", "/", "−", "(", ")"),
                Slips =
                {
                    new Slip { Code = "all-cancel", Typed = () => "1", Help = "Most of the factors cancel in pairs. But does every angle in the product have a partner? Look at both ends." },
                    new Slip { Code = "other-end", Typed = () => from30 ? "sqrt(3)" : "sqrt(3)/3", Help = "Which angle has no partner in this product? Read the first and the last angle again." }
                },
                Working = () => new[] { "`tan(90° - x) = (sin(90° - x))/(cos(90° - x)) = (cos x)/(sin x)`", $"So `tan x * tan(90° - x) = 1`", pairs + (alone45 ? ". Also `tan 45° = 1`" : ""), $"Only `tan {Alone}°` has no partner. The product is `tan {Alone}° = {right}`" },
                Show = Look("Each line is one place of the ladder. `tan` is the height divided by the reach. Which two places have the same height and reach, but the other way round?", first, fan: 1),
                Prove = Look($"Each blue line has a violet partner, and their product is 1.{(alone45 ? " The black line is 45°, and `tan 45° = 1`." : "")} The red line, at {Alone}°, has no partner.", first, fan: 2)
            });
        }
    }
}
