using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two exhibits of a science centre. A lens on a bench makes a sharp picture where x + y = L and 1/x + 1/y = 1/f, which is true at two places. A counting machine
    /// multiplies blocks: each pair of a 2 and a 5 makes one zero at the end of the answer.
    /// </summary>
    public class NumberRoom : MathsProblem
    {
        const string Two = "1D4ED8", Five = "C2410C", Zero = "047857", LightX = "7DB4FF", LightY = "FBBF24"; const int Wheels = 13; const double Wide = 11.4, High = 4.2, Lens = 0.92, Tall = 0.52;
        /// <summary>Whole numbers x and y with a simple 1/x + 1/y. The papers have none of these pairs.</summary>
        static readonly (int x, int y)[] Places = { (2, 6), (3, 6), (3, 9), (3, 7), (4, 6), (4, 8), (4, 12), (4, 10), (5, 10), (5, 15), (5, 9), (6, 9), (6, 10), (6, 12), (6, 14), (7, 14), (8, 12) };
        /// <summary>b^(n+e) ± b^(n+f) = 10c * b^n</summary>
        static readonly (int b, int e, int f, int sign)[] Tens = { (3, 2, 0, 1), (2, 3, 1, 1), (2, 4, 2, 1), (7, 2, 0, 1), (3, 3, 1, 1), (4, 2, 1, 1), (9, 1, 0, 1), (6, 2, 1, -1), (3, 4, 0, -1), (11, 1, 0, -1), (2, 5, 1, -1) };
        /// <summary>p^(m+i) ± p^m = q^s * p^m and q^(n+j) ± q^n = p^t * q^n</summary>
        static readonly (int p, int i, int a, int q, int j, int b, int s, int t)[] Pairs = { (2, 2, -1, 3, 1, 1, 1, 2), (2, 2, -1, 3, 2, -1, 1, 3), (2, 1, 1, 3, 1, 1, 1, 2), (2, 3, 1, 3, 1, 1, 2, 2), (2, 3, 1, 3, 2, -1, 2, 3), (2, 2, 1, 5, 1, -1, 1, 2), (2, 3, -1, 7, 1, 1, 1, 3) };
        int x1, y1, big, more, last, mu, nv; bool twos; (int b, int e, int f, int sign) ten; (int p, int i, int a, int q, int j, int b, int s, int t) pair;
        int L => x1 + y1; Fraction Sum1 => new Fraction(L, x1 * y1); int Digits => big + Lead.ToString().Length; long Lead => Pow(twos ? 2 : 5, more); int Fives => Count(last); int M => pair.t - mu; int N => pair.s - nv;
        static long Pow(long b, int n) { long v = 1; for (int i = 0; i < n; i++) v *= b; return v; }
        /// <summary>How many factors 5 the product 1 * 2 * ... * n has.</summary>
        static int Count(int n) { int c = 0; for (int k = 5; k <= n; k *= 5) c += n / k; return c; }
        string Big => twos ? $"2^{big + more} * 5^{big}" : $"2^{big} * 5^{big + more}";
        static string Raise(int b, string n, int add) => add == 0 ? $"{b}^{n}" : $"{b}^({n}{(add < 0 ? "-" : "+")}{Math.Abs(add)})"; static string Op(int sign) => sign < 0 ? "-" : "+";
        string TenText => $"{Raise(ten.b, "n", ten.e)} {Op(ten.sign)} {Raise(ten.b, "n", ten.f)}"; long TenOne => Pow(ten.b, ten.e) + ten.sign * Pow(ten.b, ten.f); long TenAt(int n) => TenOne * Pow(ten.b, n);
        string Left => $"{Raise(pair.p, "m", mu + pair.i)} {Op(pair.a)} {Raise(pair.p, "m", mu)}"; string RightSide => $"{Raise(pair.q, "n", nv + pair.j)} {Op(pair.b)} {Raise(pair.q, "n", nv)}";

        /// <summary>What the machine shows: the blocks of the sliders, the product up to n, the sum of powers, both sides of the last equation, or nothing.</summary>
        enum Job { Blocks, Long, Powers, Sides, Empty }
        Job job; double time; int turn; LabChoice look; LabSlider x, a, b, n; Shape digit, picture, rays, paper, blocksA, blocksB, links; readonly Prop[] wheels = new Prop[Wheels]; readonly Sign[] digits = new Sign[Wheels], topRow = new Sign[Wheels], lowRow = new Sign[Wheels], midRow = new Sign[Wheels]; Prop bench, lamp, lens, screen, counter; Sign nameX, nameY, zeros;
        Question places, larger, length, zeroes, power, both;

        public override string Id => "exam-algebra-digits-and-powers";
        public override string Title => "The number room";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Solve two equations with fractions simultaneously, and use the laws of exponents to find facts about numbers that are too large for a calculator.";
        public override string[] Problem => new[]
        {
            "Zama visits the number room of a science centre in Polokwane. She works at two exhibits.",
            $"At the first exhibit a lens makes a picture of a bright number on a paper screen. The lens is `x` decimetres from the number and `y` decimetres from the screen. The number and the screen don't move. They are {L} decimetres apart, so `x + y = {L}`.",
            $"The picture is sharp only when `1/x + 1/y = {Sum1}`.",
            "The second exhibit is a counting machine. It multiplies the numbers on its blocks, and its wheels show the answer. The machine has only 13 wheels, so Zama does the larger calculations on paper, without a calculator."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 1", "NSC November 2022 P1, question 1", "NSC May/June 2022 P1, question 1", "NSC May/June 2021 P1, question 1", "NSC November 2019 P1, question 1" };
        public override string Model => "The lens is thin, and only three rays of light are drawn. The number and its picture are drawn larger than they would be on a bench of this size.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m+n)`", "`(ab)^n = a^n * b^n`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`" };

        protected override void Build()
        {
            (x1, y1) = Places[Random.Next(Places.Length)]; twos = Random.Next(2) == 0; big = Random.Next(24, 99); more = twos ? Random.Next(4, 10) : Random.Next(2, 7); do last = Random.Next(26, 65); while (last == 30 || last == 25 || last == 50); ten = Tens[Random.Next(Tens.Length)];
            // Both answers are at least 1, and the exponents don't look like the answers.
            pair = Pairs[Random.Next(Pairs.Length)]; do { mu = Random.Next(-4, 2); nv = Random.Next(-4, 2); } while (M < 1 || N < 1 || M == N || mu == 0 && nv == 0);
            Scene.Room = "AlgebraExamNumberRoom"; bench = Scene.Add("AlgebraExamLensBench"); lamp = Scene.Add("AlgebraExamLamp", -Wide / 2, 1.6, 0); lens = Scene.Add("AlgebraExamLens", 0, 1.6, 0); screen = Scene.Add("AlgebraExamScreen", Wide / 2, 1.6, 0); counter = Scene.Add("AlgebraExamCounter");
            digit = Scene.Shape("DC2626").Tubes(Four(-Wide / 2 + 0.03, Tall, 1), 0.075); digit.Bright = true; picture = Scene.Shape("DC2626", 1); picture.Bright = true; rays = Scene.Shape("F59E0B", 0.9); rays.Bright = true; paper = Scene.Shape("FFFFFF", 0.72, true).Boxes(new[] { (new V3(Wide / 2 - 0.01, High - 2.1, -2.1), new V3(Wide / 2 + 0.01, High + 2.1, 2.1)) });
            blocksA = Scene.Shape("60A5FA"); blocksB = Scene.Shape("FDBA74"); links = Scene.Shape("FACC15");
            Sign Tag(string c, double size) { var g = Scene.Label("", 0, 0, 0, 0.2, c); g.Pixels = size; g.Card = false; return g; }
            for (int i = 0; i < Wheels; i++) { wheels[i] = Scene.Add("AlgebraExamWheel", Column(i), 5.6, 0.6); digits[i] = Tag("0F172A", 20); topRow[i] = Tag("0F172A", 14); midRow[i] = Tag("0F172A", 14); lowRow[i] = Tag("0F172A", 14); }
            nameX = Tag(Two, 17); nameY = Tag("92400E", 17); nameX.Card = nameY.Card = true; nameX.Text = "`x`"; nameY.Text = "`y`"; zeros = Tag(Zero, 15); zeros.Card = true;

            look = Choice("look", "What do you want to see?", new[] { "The lens", "The machine", "`1 * 2 * 3 * ... * n`" }, () => { job = look.Index == 2 ? Job.Long : Job.Blocks; Message = Say(); });
            x = Slider("x", "Move the lens: `x`", Math.Ceiling(1.5 * x1) / 2, L - Math.Ceiling(1.5 * x1) / 2, 0.25, L / 2.0); x.Visible = () => look.Index == 0; a = Slider("a", "Blocks with a 2", 0, 12, 1, 5); b = Slider("b", "Blocks with a 5", 0, 12, 1, 3); a.Visible = b.Visible = () => look.Index == 1; n = Slider("n", "The last number, `n`", 1, 24, 1, 12); n.Visible = () => look.Index == 2;
            a.Changed = b.Changed = () => job = Job.Blocks; Ask(); x.Format = v => places.Closed ? $"{Text.Num(v)} dm" : "?";
            Formula = () => look.Index == 0 ? $"`x + y = {L}` and `1/x + 1/y = {Sum1}`" : job == Job.Long ? $"`{LongText((int)n.Value)}`" : job == Job.Powers ? $"`{TenText}` with `n = {turn}`" : job == Job.Sides ? both.Closed ? $"`{pair.p}^{pair.t} * {pair.q}^{pair.s} = {Shown}`" : $"`{Left} = {RightSide}`" : $"`2^{a.Value} * 5^{b.Value}`";
            job = Job.Blocks; Message = Say();
        }

        static string LongText(int n) => n <= 5 ? string.Join(" * ", Enumerable.Range(1, n)) : $"1 * 2 * 3 * ... * {n}";
        string Say() => look.Index == 0 ? "Move the lens with the slider. At how many places is the picture sharp?" : look.Index == 1 ? "Add blocks with the sliders. When does the answer get a zero at the end?" : "Here are only the multiples of 5, with a block for each factor 5. The other numbers have no factor 5.";
        /// <summary>The place of a wheel, counted from the right.</summary>
        static double Column(int i) => 5.4 - 0.9 * i;
        /// <summary>The strokes of a 4 at this place on the bench. Size −1 is the same number upside down and back to front, as a lens makes it.</summary>
        static IList<V3>[] Four(double at, double tall, double size)
        {
            V3 P(double u, double v) => new V3(at, High + v * tall * size, u * tall * size); return new IList<V3>[] { new[] { P(0.75, -0.35), P(-0.75, -0.35), P(0.3, 1), P(0.3, -1) } };
        }

        long Shown => job == Job.Powers ? TenAt(turn) : job == Job.Sides ? Pow(pair.p, pair.t) * Pow(pair.q, pair.s) : Pow(2, (int)a.Value) * Pow(5, (int)b.Value);
        /// <summary>How far the light of one point is spread on the screen. It is 0 where the picture is sharp.</summary>
        double Spread { get { double v = x.Value, w = L - v, u = Wide / L; return Lens * w * Math.Abs(1 / v + 1 / w - Sum1.Value); } }

        protected override void Pose(double dt)
        {
            time += dt; bool one = look.Index == 0; n.Max = zeroes.Closed ? 64 : 24; if (n.Value > n.Max) n.Value = n.Max; if (job == Job.Powers) { int top = 1; while (TenAt(top + 1) < 100000000 && top < 9) top++; turn = 1 + (int)(time / 1.1) % top; }
            foreach (var p in new[] { bench, lamp, lens, screen }) p.Visible = one; foreach (var s in new[] { digit, picture, rays, paper }) s.Visible = one; nameX.Visible = nameY.Visible = one; counter.Visible = !one; blocksA.Visible = blocksB.Visible = links.Visible = zeros.Visible = !one; for (int i = 0; i < Wheels; i++) wheels[i].Visible = digits[i].Visible = topRow[i].Visible = midRow[i].Visible = lowRow[i].Visible = !one;
            if (one) Light(); else Machine();
        }

        void Fit(double x, double y, double wide, double high, double yaw, double pitch)
        {
            double w = Scene.ScreenWide, h = Scene.ScreenHigh, unit = Math.Max(wide / Math.Max(60, w - 40), high / Math.Max(60, h - 124)); Scene.Look(x, y, 0, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), yaw, pitch);
        }

        void Light()
        {
            double v = x.Value, w = L - v, u = Wide / L, at = -Wide / 2 + v * u, size = w / v, spread = Spread; lens.At = new V3(at, 1.6, 0);
            picture.At = new V3(Wide / 2 + 0.03, 0, 0); picture.Scale = new V3(0.12, 1, 1); picture.Tubes(Four(0, Tall, -size), 0.075 * Math.Sqrt(size) + spread * 0.55); picture.Alpha = Math.Max(0.16, Math.Min(1, 0.07 / (spread + 0.07)));
            // Three rays from the top of the number, through the edges and the middle of the lens.
            double tip = High + Tall, sharp = 1 / (Sum1.Value - 1 / v), end = High - Tall * size; rays.Tubes(new[] { -1, 0, 1 }.Select(k => (IList<V3>)new[] { new V3(-Wide / 2 + 0.05, tip, 0.3 * Tall), new V3(at, High + k * Lens * 0.9, 0), new V3(Wide / 2 - 0.06, Math.Max(High - 2.05, Math.Min(High + 2.05, end + k * Lens * 0.9 * (1 - w / sharp))), -0.3 * Tall * size) }).ToArray(), 0.022);
            nameX.At = new V3((-Wide / 2 + at) / 2, 1.95, -1.3); nameY.At = new V3((at + Wide / 2) / 2, 1.95, -1.3); nameX.Text = places.Closed ? $"`x = {Num(v)}`" : "`x`"; nameY.Text = places.Closed ? $"`y = {Num(w)}`" : "`y`"; Fit(0.3, 3.4, 13.6, 7.4, 46, 9);
        }

        void Machine()
        {
            Fit(0, 3.7, 13.2, 7.6, 0, 2); var boxA = new List<(V3, V3)>(); var boxB = new List<(V3, V3)>(); var link = new List<(V3, V3)>(); for (int i = 0; i < Wheels; i++) topRow[i].Text = midRow[i].Text = lowRow[i].Text = "";
            void Block(List<(V3, V3)> list, Sign sign, int i, double y, string text, double high = 0.8) { double c = Column(i); list.Add((new V3(c - 0.39, y, 0.05), new V3(c + 0.39, y + high, 0.85))); sign.Text = text; sign.At = new V3(c, y + high / 2, -0.05); }
            string number = job == Job.Long || job == Job.Empty || job == Job.Sides && !both.Closed ? "" : Shown.ToString(); int zero = number.Length - number.TrimEnd('0').Length;
            for (int i = 0; i < Wheels; i++) { digits[i].At = new V3(Column(i), 5.6, -0.12); digits[i].Text = i < number.Length ? number[number.Length - 1 - i].ToString() : ""; digits[i].Colour = i < zero ? Zero : "0F172A"; }
            zeros.Text = "";
            if (job == Job.Long)
            {
                int top = (int)n.Value, columns = top / 5; for (int k = 1; k <= columns; k++) { int i = Wheels - 1 - k; Block(boxA, lowRow[i], i, 1.6, $"{5 * k}", 0.7); Block(boxB, midRow[i], i, 2.33, "5", 0.62); if (k % 5 == 0) Block(boxB, topRow[i], i, 3.1, "5", 0.62); }
                zeros.Text = zeroes.Closed ? $"{Count(top)} blocks with a 5: {Count(top)} zeros at the end" : top < 5 ? "No factor 5 yet" : "One block for each factor 5"; zeros.At = new V3(0, 5.6, -0.2);
            }
            else if (job == Job.Blocks || job == Job.Sides && both.Closed)
            {
                int p = job == Job.Blocks ? 2 : pair.p, q = job == Job.Blocks ? 5 : pair.q, up = job == Job.Blocks ? (int)a.Value : pair.t, low = job == Job.Blocks ? (int)b.Value : pair.s; for (int i = 0; i < up; i++) Block(boxA, topRow[i], i, 3.1, $"{p}"); for (int i = 0; i < low; i++) Block(boxB, lowRow[i], i, 1.6, $"{q}");
                if (job == Job.Blocks) for (int i = 0; i < Math.Min(up, low); i++) { double c = Column(i); link.Add((new V3(c - 0.09, 2.4, 0.3), new V3(c + 0.09, 3.1, 0.5))); link.Add((new V3(c - 0.09, 3.9, 0.3), new V3(c + 0.09, 4.95, 0.5))); }
            }
            blocksA.Boxes(boxA); blocksB.Boxes(boxB); links.Boxes(link);
        }

        Action See(Job what, string say, Action also = null) => () => { job = what; look.Index = what == Job.Long ? 2 : 1; time = 0; also?.Invoke(); Message = say; };
        Action Bench(double at, string say) => () => { look.Index = 0; job = Job.Blocks; x.Value = at; Message = say; };

        void Ask()
        {
            string Roots(string p, string q) => $"x = {p} or x = {q}"; int s = (int)Sum1.Top, u = (int)Sum1.Low; string Times(int k) => k == 1 ? "" : $"{k}";
            Questions.Add(places = new Question
            {
                Number = "1.1", Concept = "Simultaneous equations with 1/x and 1/y", Marks = 4, Level = 3, Ask = $"Solve simultaneously: `x + y = {L}` and `1/x + 1/y = {Sum1}`. Calculate both values of `x`.",
                Reply = Reply.Values(Roots($"{x1}", $"{y1}")),
                Working = () => new[] { $"`y = {L} - x`", $"Substitute: `1/x + 1/({L} - x) = {Sum1}`", $"Multiply by the LCD, `{Times(u)}x({L} - x)`: `{Times(u)}({L} - x) + {Times(u)}x = {Times(s)}x({L} - x)`", $"`x^2 - {L}x + {x1 * y1} = 0`", $"`(x - {x1})(x - {y1}) = 0`, so `x = {x1}` or `x = {y1}`" },
                Show = Bench(L / 2.0, "Move the lens with the slider. The picture is sharp at two places. So how many values of `x` do you expect?"), Prove = Bench(y1, $"With `x = {y1}` and `y = {x1}` the three rays meet on the screen. Now move the lens to `x = {x1}`.")
            }.Known("signs-of-roots", Roots($"{-x1}", $"{-y1}"), "Look at the signs when you read the roots from the factors.").Known("added-fractions", Roots($"{-x1}", $"{y1}"), "Check the signs in your quadratic equation. The product of the roots must be positive.")
             .Known("one-value", $"x = {x1}", "One value is right. A quadratic equation can have another root.").Known("one-value", $"x = {y1}", "One value is right. A quadratic equation can have another root."));

            Questions.Add(larger = new Question
            {
                Number = "1.2", Concept = "Which solution fits the picture", Marks = 2, Level = 2, Ask = "The picture on the screen is `y/x` times as high as the bright number. At one of the two places of the lens, the picture is larger than the number. Write down this solution as a point `(x ; y)`.",
                Reply = Reply.Point($"({x1} ; {y1})"), Follow = OwnPlace,
                Working = () => new[] { $"If `x = {x1}`, then `y = {L} - {x1} = {y1}`. If `x = {y1}`, then `y = {x1}`.", $"The picture is larger when `y > x`, so the point is `({x1} ; {y1})`." },
                Show = Bench(L / 2.0, "When `y/x` is more than 1, the picture is larger. Which distance must be the longer one?"), Prove = Bench(x1, $"Now `y/x = {new Fraction(y1, x1)}`. The picture is sharp, and it is larger than the number.")
            }.Known("the-small-picture", $"({y1} ; {x1})", "At that place `y/x` is less than 1, so the picture is smaller."));

            string first = twos ? "2" : "5"; int small = 3, extra = more;
            Questions.Add(length = new Question
            {
                Number = "1.3", Concept = "The number of digits of a large product", Marks = 3, Level = 3, Ask = $"How many digits does the number `{Big}` have? Don't use a calculator.",
                Reply = Reply.Exact(Digits),
                Working = () => new[] { $"`{Big} = {first}^{more} * 2^{big} * 5^{big}`", $"`= {first}^{more} * 10^{big} = {Lead} * 10^{big}`", $"This is {Lead} with {big} zeros after it: `{Lead.ToString().Length} + {big} = {Digits}` digits" },
                Show = See(Job.Blocks, "Here is the same kind of number, but much smaller. Count the zeros and the other digits. What does each pair of a 2 and a 5 do?", () => { a.Value = twos ? small + extra : small; b.Value = twos ? small : small + extra; }),
                Prove = See(Job.Blocks, $"The {more} blocks without a partner make {Lead}. Each pair of a 2 and a 5 makes one zero. In 1.3 there are {big} pairs.", () => { a.Value = twos ? small + extra : small; b.Value = twos ? small : small + extra; })
            }.Known("only-the-zeros", $"{big}", $"That is the number of zeros. Which digits stand in front of them?").Known("forgot-the-first-digits", $"{big + 1}", $"That is right for `10^{big}`. But your number is larger than `10^{big}`.").Known("added-the-exponents", $"{2 * big + more}", "You added the exponents, but the bases are different. Make pairs of a 2 and a 5.")
             .Known("larger-exponent", $"{big + more}", "Each zero needs a 2 AND a 5. How many pairs are there?").Known("larger-exponent", $"{big + more + 1}", "Each zero needs a 2 AND a 5. How many pairs are there?"));

            int five = last / 5; string multiples = string.Join(" ; ", Enumerable.Range(1, five).Select(k => 5 * k)); string twice = last >= 50 ? $"`25 = 5^2` and `50 = 2 * 5^2` have two factors 5 each" : "`25 = 5^2` has two factors 5";
            Questions.Add(zeroes = new Question
            {
                Number = "1.4", Concept = "Zeros at the end of a long product", Marks = 4, Level = 4, Ask = $"Consider the product `1 * 2 * 3 * 4 * ... * {last}`. How many zeros stand at the END of the answer?",
                Reply = Reply.Exact(Fives),
                Working = () => new[] { "Each zero at the end needs a factor `10 = 2 * 5`. There are more factors 2 than factors 5, so count the factors 5.", $"The multiples of 5 are {multiples}. There are {five} of them.", $"{twice}.", $"`{five} + {Fives - five} = {Fives}`, so there are {Fives} zeros at the end." },
                Show = See(Job.Long, "Each zero needs a 2 and a 5. There are more than enough 2s. Move the slider: which numbers bring a 5?", () => n.Value = 12),
                Prove = See(Job.Long, last >= 50 ? "Look at 25 and 50: each of them brings two blocks." : "Look at 25: it brings two blocks.", () => { n.Max = 64; n.Value = last; })
            }.Known("one-five-each", $"{five}", "That is the number of multiples of 5. Do some of them have more than one factor 5?").Known("only-tens", $"{last / 10}", "Those are only the multiples of 10. A 5 and an even number also make a 10, such as `5 * 2`.").Known("only-tens", $"{last / 10 + 1}", "A 5 and an even number also make a 10, such as `5 * 2`. Count all the factors 5."));

            string bN(int e) => e == 0 ? "" : e == 1 ? $" * {ten.b}" : $" * {ten.b}^{e}"; string bare(int e) => e == 0 ? "1" : e == 1 ? $"{ten.b}" : $"{ten.b}^{e}"; string op = Op(ten.sign), wrongSum = $"{ten.b}^(2n{(ten.e + ten.f == 0 ? "" : $"+{ten.e + ten.f}")})"; long half = TenOne / 10;
            Questions.Add(power = new Question
            {
                Number = "1.5", Concept = "Prove that a number ends in 0", Marks = 3, Level = 3, Ask = $"Show that `{TenText}` always ends in the digit 0, if `n` is a positive integer. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`{TenText} = {ten.b}^n{bN(ten.e)} {op} {ten.b}^n{bN(ten.f)}`", $"`= {ten.b}^n({bare(ten.e)} {op} {bare(ten.f)})`", $"`= {TenOne} * {ten.b}^n{(half == 1 ? "" : $" = 10({half} * {ten.b}^n)")}`", $"{(half == 1 ? $"`{ten.b}^n`" : $"`{half} * {ten.b}^n`")} is an integer, so the number is a multiple of 10 and ends in 0." },
                    Extra = new[] { ten.sign > 0 ? $"`= {wrongSum}`" : $"`= {ten.b}^{(ten.e - ten.f == 1 ? "1" : (ten.e - ten.f).ToString())}`" }
                },
                Why = $"The common factor is `{ten.b}^n`, and `{bare(ten.e)} {op} {bare(ten.f)} = {TenOne}`.",
                Show = See(Job.Powers, "The machine works out the number for `n = 1`, `n = 2` and so on. Some examples are not a proof. Which factor do both powers have?"), Prove = See(Job.Powers, $"Every one of these numbers is `{TenOne} * {ten.b}^n`, a multiple of 10.")
            });

            string Inside(int k, int i, int sign) => $"({k}{(i == 1 ? "" : $"^{i}")} {Op(sign)} 1)"; string lp = Raise(pair.p, "m", mu), rq = Raise(pair.q, "n", nv); long A = Pow(pair.p, pair.i) + pair.a, B = Pow(pair.q, pair.j) + pair.b; string As(int k, int e) => e == 1 ? $"{k}" : $"{k}^{e}"; string solve(string name, int add, int to) => add == 0 ? $"`{name} = {to}`" : $"`{name} {(add < 0 ? "-" : "+")} {Math.Abs(add)} = {to}`, so `{name} = {to - add}`";
            Questions.Add(both = new Question
            {
                Number = "1.6", Concept = "One equation with two different bases", Marks = 4, Level = 4, Ask = $"It is given that `{Left} = {RightSide}`, where `m` and `n` are integers. Calculate the value of `m + n`.",
                Reply = Reply.Exact(M + N),
                Working = () => new[] { $"`{lp}{Inside(pair.p, pair.i, pair.a)} = {rq}{Inside(pair.q, pair.j, pair.b)}`", $"`{lp} * {A} = {rq} * {B}`, so `{lp} * {As(pair.q, pair.s)} = {rq} * {As(pair.p, pair.t)}`", $"The same bases must have the same exponents: {solve("m", mu, pair.t)}, and {solve("n", nv, pair.s)}.", $"`m + n = {M} + {N} = {M + N}`" },
                Show = See(Job.Sides, $"Take out a common factor on each side. Then write both sides with only {pair.p}s and {pair.q}s."), Prove = See(Job.Sides, $"With `m = {M}` and `n = {N}`, both sides have the same blocks, and both are {Pow(pair.p, pair.t) * Pow(pair.q, pair.s)}.")
            }.Known("exponents-of-the-factors", $"{pair.t + pair.s}", $"You have the exponents of the powers. But the exponents were `{(mu == 0 ? "m" : Regex.Match(lp, @"\((.*)\)").Groups[1].Value)}` and `{(nv == 0 ? "n" : Regex.Match(rq, @"\((.*)\)").Groups[1].Value)}`.").Known("only-m", $"{M}", "That is `m`. The question asks for `m + n`.").Known("only-n", $"{N}", "That is `n`. The question asks for `m + n`.").Known("wrong-way", $"{pair.t + mu + pair.s + nv}", "Check the signs when you solve for `m` and `n`.").Known("product", $"{M * N}", "That is `m * n`. Add the two values."));

            // A code from two sentences: the first number is k more than twice the second, and the squares add up to S. The other root of 5y² + 4ky + k² − S = 0 is negative.
            int second = 2 + Random.Next(8), k = 1 + Random.Next(4), firstNo = 2 * second + k, squares = firstNo * firstNo + second * second; var otherY = new Fraction(-4 * k, 5) - second; var otherX = 2 * otherY + k;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Two numbers from two sentences", Marks = 4, Level = 3,
                Ask = $"The door out of the number room opens with a code of two whole numbers. A card says: \"The first number is {k} more than twice the second number. The squares of the two numbers add up to {squares}.\" Determine the code. Write it as (first number ; second number).",
                Reply = Reply.Point(firstNo, second),
                Slips =
                {
                    new Slip { Code = "order-swapped", Typed = () => $"({second} ; {firstNo})", Help = "Those are the right numbers, but the first number comes first." },
                    new Slip { Code = "kept-the-other-root", Typed = () => $"({otherX} ; {otherY})", Help = "These numbers make both sentences true, but the code has two WHOLE numbers." },
                    new Slip { Code = "twice-the-sum", Typed = () => $"({2 * second + 2 * k} ; {second})", Help = $"\"{k} more than twice the second\" is `2y + {k}`, not `2(y + {k})`." }
                },
                Working = () => new[] { $"Let the numbers be `x` and `y`: `x = 2y + {k}` and `x^2 + y^2 = {squares}`", $"`(2y + {k})^2 + y^2 = {squares}`, so `5y^2 + {4 * k}y {(k * k - squares < 0 ? "-" : "+")} {Math.Abs(k * k - squares)} = 0`", $"`y = {second}` or `y = {otherY}`, which is not a whole number", $"`x = 2({second}) + {k} = {firstNo}`: the code is `({firstNo} ; {second})`" },
                Show = () => Message = "Write one equation for each sentence, with x for the first number and y for the second. Then substitute the linear equation into the other one, as in 1.1.",
                Prove = () => Message = $"Check both sentences: `{firstNo} = 2({second}) + {k}`, and `{firstNo}^2 + {second}^2 = {squares}`."
            });
        }

        /// <summary>The solution with y larger than x, from the learner's own two values of x.</summary>
        Reply OwnPlace() => After(places, typed => { var v = Values(typed); double low = v.Min(); return v.Length < 1 || !(low > 0) || !(low < L / 2.0) ? null : Reply.Point($"({Num(low, 6)} ; {Num(L - low, 6)})"); });
    }
}
