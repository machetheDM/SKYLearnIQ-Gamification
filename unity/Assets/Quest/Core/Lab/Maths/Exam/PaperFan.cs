using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A paper fan whose middle rib stands at the angle A. It opens by B to both sides, so its edges stand at A + B and A - B. The middle M of the
    /// line between their tips has OM = cos B and PM = sin B: that gives the sums and differences of two sines or cosines. A rib is 1 unit, drawn 3.4 large.
    /// </summary>
    public class PaperFan : MathsProblem
    {
        const double Big = 3.4; const string Violet = "7C3AED", Teal = "0E7490";
        // The four sums, each with its product: 2 sin A cos B, 2 cos A sin B, 2 cos A cos B and 2 sin A sin B.
        static readonly (string of, string first, string second)[] Sums = { ("sin", "sin", "cos"), ("sin", "cos", "sin"), ("cos", "cos", "cos"), ("cos", "sin", "sin") };
        int sum, m, n, j, end; bool minus; double[] zero, other; double a1, a2; string right;           // the equation: 2 first(mx) second(nx) = ± sqrt(j) second(nx), from 0° to end
        int sum2, theta, times; string k; int x1, y1, form; string identity, asked, exact;

        Plane plane; TrigonometryGraph graph; Prop grip; Outline paper, op, oq, om, pq, arcA, arcB, arcB2, sideP, sideQ; Outline[] ribs; Spot o, p, q, mid; Name nameA, nameB, nameB2, nameOM, namePM; LabSlider middle, open;
        double shownA, shownB; bool sides, halves, drawn; string textA = "A", textB = "B", foot = "", edgeP = "", edgeQ = ""; Question product, two;

        public override string Id => "exam-trig-compound";
        public override string Title => "The dancer's paper fan";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "A fan opens by the same angle to both sides of its middle rib. Derive a compound angle formula, add or subtract the ratios of the two edges, and use the result to solve an equation.";
        public override string[] Problem => new[]
        {
            "A dancer in Oudtshoorn holds a paper fan. All its ribs have the same length, and we use this length as 1 unit. The origin O is at the pin that holds the ribs together.",
            "The middle rib stands at the angle `A` to the positive `x`-axis. The fan opens by the angle `B` to both sides of the middle rib. So the edge OP stands at the angle `A + B`, and the edge OQ at the angle `A - B`.",
            "The tips of the edges are `P(cos(A + B) ; sin(A + B))` and `Q(cos(A - B) ; sin(A - B))`.",
            "Answer ALL the questions WITHOUT using a calculator, except question 1.2.3."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 5.1", "NSC May/June 2025 P2, question 6.2", "NSC November 2024 P2, question 6.1", "NSC November 2023 P2, question 5.3", "NSC November 2022 P2, question 5.4", "NSC May/June 2022 P2, question 6.2" };
        public override string Model => "The paper of a real fan is folded, so it isn't flat. Here the fan is drawn as a flat part of a circle.";
        public override string[] DataSheet => new[] { "`sin(A + B) = sin A * cos B + cos A * sin B`", "`sin(A - B) = sin A * cos B - cos A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`", "`cos(A - B) = cos A * cos B + sin A * sin B`" };

        /// <summary>One of the four sums, for two angles that are written like (A + B) and (A - B), or like 9x and 5x.</summary>
        static string Sum(int i, string large, string small) => i == 3 ? $"cos{small} - cos{large}" : $"{Sums[i].of}{large} {(i == 1 ? "-" : "+")} {Sums[i].of}{small}";
        static string Product(int i, string a, string b, string front = "2") => $"{front}{Sums[i].first} {a} * {Sums[i].second} {b}";
        static double Size(int i, double a, double b) => 2 * Value(Sums[i].first, a) * Value(Sums[i].second, b);
        static string X(int c) => c == 1 ? "x" : $"{c}x";

        void Choose()
        {
            while (true)
            {
                sum = Random.Next(4); m = 3 + Random.Next(6); n = 1 + Random.Next(4); j = 1 + Random.Next(3); minus = Random.Next(2) == 0; end = new[] { 30, 45, 60, 90 }[Random.Next(4)]; if (n >= m || sum == 1 && m == 7 && n == 3) continue;
                double v = (minus ? -1 : 1) * Math.Sqrt(j) / 2; string f = Sums[sum].first, g = Sums[sum].second; var angles = Enumerable.Range(0, 360).Where(t => Math.Abs(Value(f, t) - v) < 1e-9).ToArray(); a1 = angles[0]; a2 = angles[1];
                other = angles.SelectMany(t => new[] { t, t + 360 }).Select(t => (double)t / m).Where(t => t <= end).OrderBy(t => t).ToArray(); zero = Enumerable.Range(0, 5).Select(i => ((g == "cos" ? 90.0 : 0) + 180 * i) / n).Where(t => t <= end).ToArray();
                var all = zero.Concat(other).OrderBy(t => t).ToArray(); if (zero.Length < 1 || other.Length < 2 || all.Length > 4 || end - all[all.Length - 1] < 0.6 || Enumerable.Range(1, all.Length - 1).Any(i => all[i] - all[i - 1] < 0.6)) continue;
                right = $"{(minus ? "-" : "")}{(j == 1 ? "" : $"sqrt({j}) ")}{g} {X(n)}"; break;
            }
            do { sum2 = Random.Next(4); theta = new[] { 30, 45, 60, 120, 135, 150 }[Random.Next(6)]; times = 1 + Random.Next(4); } while (sum2 == sum || sum2 == 0 && theta == 60 && times == 2);
            string half = Exact(Sums[sum2].first, theta); k = half.EndsWith("1/2") ? half.Replace("1/2", "1") : half.Replace("/2", "");
            var pairs = new[] { (75, 45), (105, 45), (135, 15), (75, 15), (105, 15) }; int pick; do { pick = Random.Next(5); form = Random.Next(4); } while (pick > 2 && form < 2); (x1, y1) = pairs[pick];
            string at = x1 > 99 ? $"({x1}°)" : $" {x1}°";          // sin^2 135 without brackets would be read as sin^2135
            string sx = "sin^2" + at, sy = $"sin^2 {y1}°", cx = "cos^2" + at, cy = $"cos^2 {y1}°"; asked = new[] { $"1 - {sx} - {sy}", $"{cx} - {sy}", $"{sx} - {sy}", $"{cy} - {cx}" }[form];
            identity = new[] { "cos(x + y) * cos(x - y) = 1 - sin^2 x - sin^2 y", "cos(x + y) * cos(x - y) = cos^2 x - sin^2 y", "sin(x + y) * sin(x - y) = sin^2 x - sin^2 y", "sin(x + y) * sin(x - y) = cos^2 y - cos^2 x" }[form];
            exact = Times2(Exact(form < 2 ? "cos" : "sin", x1 + y1), Exact(form < 2 ? "cos" : "sin", x1 - y1));
        }

        /// <summary>The product of two exact values of special angles, as one number.</summary>
        static string Times2(string a, string b)
        {
            (int sign, int root, int low) Parts(string t) { int s = t.StartsWith("-") ? -1 : 1; t = t.TrimStart('-'); return t == "1" ? (s, 1, 1) : t == "1/2" ? (s, 1, 2) : (s, t.Contains("3") ? 3 : 2, 2); }
            var (s1, r1, l1) = Parts(a); var (s2, r2, l2) = Parts(b); var (outside, inside) = Surd(r1 * r2); var c = new Fraction(s1 * s2 * outside, l1 * l2); long top = Math.Abs(c.Top);
            return inside == 1 ? c.ToString() : $"{(c.Top < 0 ? "-" : "")}{(top == 1 ? "" : $"{top}")}sqrt({inside}){(c.Low == 1 ? "" : $"/{c.Low}")}";
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryDanceStage"; grip = Scene.Add("TrigonometryFanGrip"); plane = new Plane(Scene, -1.2, 1.3, -0.2, 1.18, Big, Big) { Board = null, Grid = false, Numbers = false, StepX = 1, StepY = 1 };
            paper = plane.Polygon("BE185D", "F9A8D4"); paper.Alpha = 0.6; paper.Pixels = 2; ribs = Enumerable.Range(0, 7).Select(_ => plane.Line("9D5C3C")).ToArray(); foreach (var r in ribs) r.Pixels = 1.5;
            sideP = plane.Line(R); sideQ = plane.Line(Violet); sideP.Pixels = sideQ.Pixels = 4; op = plane.Line(R); oq = plane.Line(Violet); om = plane.Line(Red); op.Pixels = oq.Pixels = om.Pixels = 4; pq = plane.Line(Teal); pq.Pixels = 4;
            arcA = plane.Line(Red); arcB = plane.Line(Teal); arcB2 = plane.Line(Teal); arcA.Pixels = arcB.Pixels = arcB2.Pixels = 2.5;
            o = plane.Spot(Ink, 0, 0, "O", 250); p = plane.Spot(R, 0, 0, "P", 90); q = plane.Spot(Violet, 0, 0, "Q", 0); mid = plane.Spot(Teal, 0, 0, "M", 60);
            nameA = plane.Name("", 0, 0, 0, Red); nameB = plane.Name("", 0, 0, 0, Teal); nameB2 = plane.Name("", 0, 0, 0, Teal); nameOM = plane.Name("", 0, 0, 0, Red); namePM = plane.Name("", 0, 0, 0, Teal);
            middle = Slider("middle", "Middle rib: `A`", 45, 135, 1, 52, "°", Free); open = Slider("open", "Open the fan by `B`", 5, 45, 1, 25, "°", Free); shownA = 52; shownB = 25;
            string f = Sums[sum].of; Read("`A`", () => foot == "" ? $"`{Num(middle.Value, 0)}°`" : $"`{textA}`"); Read("`B`", () => foot == "" ? $"`{Num(open.Value, 0)}°`" : $"`{textB}`");
            Read($"`{f}(A + B)`", () => foot == "" ? Num(Value(f, middle.Value + open.Value), 2) : $"`{f}({edgeP})`"); Read($"`{f}(A - B)`", () => foot == "" ? Num(Value(f, middle.Value - open.Value), 2) : $"`{f}({edgeQ})`");
            Derive(); Products(); Numbers();
            Func<double, double> left = v => Size(sum, m * v, n * v), next = v => (minus ? -1 : 1) * Math.Sqrt(j) * Value(Sums[sum].second, n * v); graph = new TrigonometryGraph(Scene, new V3(0, 2, -1.2), "left", left, -2, 2, end == 90 ? 15 : end == 30 ? 5 : end / 6.0, end);
            double Peak(Func<double, double> h, double from, double to) => Enumerable.Range(0, 101).Select(i => from + (to - from) * i / 100).OrderByDescending(v => Math.Abs(h(v))).First();
            double at = Peak(v => left(v) - next(v), end * 0.1, end * 0.95); graph.Named(at, left(at) > 0 ? 90 : 270); double at2 = Peak(v => left(v) - next(v), at > end / 2.0 ? end * 0.08 : end * 0.55, at > end / 2.0 ? end * 0.45 : end * 0.95); graph.Also(TrigonometryBoard.X, "right", next, at2, next(at2) > left(at2) ? 90 : 270);
            foreach (double v in zero.Concat(other)) graph.Spot(v, "", 90);
            Formula = () => foot == "" ? "`OP: A + B` and `OQ: A - B`" : $"`{foot}`"; Plain(); Message = "Read the problem. Turn the fan and open it with the sliders.";
        }

        void Free() { foot = ""; textA = "A"; textB = "B"; drawn = false; sides = halves = true; Message = "P moves forward by `B` and Q moves back by `B`, always the same angle from the middle rib."; }
        void Plain() { middle.Value = 52; open.Value = 25; foot = ""; textA = "A"; textB = "B"; sides = halves = drawn = false; }
        Action Look(string say, double a = 52, double b = 25, string nameA = "A", string nameB = "B", string foot = "", string edges = "", bool sides = false, bool halves = false, bool drawn = false) => () => { Plain(); middle.Value = a; open.Value = b; textA = nameA; textB = nameB; this.foot = foot; if (foot != "") { edgeP = edges.Split(';')[0]; edgeQ = edges.Split(';')[1]; } this.sides = sides; this.halves = halves; this.drawn = drawn; Message = say; };

        protected override void Pose(double dt)
        {
            bool fan = !drawn; graph.See(drawn); plane.Axes = fan; if (fan) plane.Fill(66, 62, 10); grip.Visible = fan;
            double Ease(double v, double to) => Math.Abs(to - v) < 0.1 ? to : v + (to - v) * Math.Min(1, dt * 5); shownA = Ease(shownA, middle.Value); shownB = Ease(shownB, open.Value);
            double a = shownA, b = shownB, u = a + b, w = a - b; grip["Grip"].Turn = new V3(0, 0, a); var edge = Plane.Round(0, 0, 1, w, u);
            foreach (var d in new Drawn[] { paper, op, oq, arcA, arcB, arcB2, o, p, q }) d.Visible = fan; foreach (var r in ribs) r.Visible = fan; foreach (var s in new[] { o, p, q }) s.Name.Visible = fan; nameA.Visible = nameB.Visible = nameB2.Visible = fan;
            paper.Points = Plane.Round(0, 0, 0.62, w, u).Concat(edge.Reverse()).ToArray(); for (int i = 0; i < 7; i++) { double t = w + (u - w) * i / 6; ribs[i].To((0, 0), (Cos(t), Sin(t))); }
            op.To((0, 0), (Cos(u), Sin(u))); oq.To((0, 0), (Cos(w), Sin(w))); p.To(Cos(u), Sin(u)); q.To(Cos(w), Sin(w)); p.Name.Side = u; q.Name.Side = w; arcA.Points = Plane.Round(0, 0, 0.2, 0, a); arcB.Points = Plane.Round(0, 0, 0.42, a, u); arcB2.Points = Plane.Round(0, 0, 0.46, w, a);
            nameA.Text = $"`{textA}`"; nameB.Text = nameB2.Text = $"`{textB}`"; nameA.To(0.2 * Cos(w / 2), 0.2 * Sin(w / 2)); nameA.Side = w / 2; nameB.To(0.42 * Cos(a + b / 2), 0.42 * Sin(a + b / 2)); nameB.Side = a + b / 2; nameB2.To(0.46 * Cos(a - b / 2), 0.46 * Sin(a - b / 2)); nameB2.Side = a - b / 2;
            bool show = fan && halves, done = show && product.Closed; double c = Cos(b); om.Visible = fan; om.To((0, 0), show ? (c * Cos(a), c * Sin(a)) : (Cos(a), Sin(a))); mid.Visible = mid.Name.Visible = pq.Visible = show; mid.To(c * Cos(a), c * Sin(a)); mid.Name.Side = a; pq.To((Cos(u), Sin(u)), (Cos(w), Sin(w)));
            nameOM.Visible = namePM.Visible = done; nameOM.Text = $"`cos {textB}`"; namePM.Text = $"`sin {textB}`"; nameOM.To(c * 0.72 * Cos(a), c * 0.72 * Sin(a)); nameOM.Side = a + 90; namePM.To((Cos(u) + c * Cos(a)) / 2, (Sin(u) + c * Sin(a)) / 2); namePM.Side = a;
            sideP.Visible = sideQ.Visible = fan && sides; bool sine = Sums[sum].of == "sin"; if (sine) { sideP.To((Cos(u), 0), (Cos(u), Sin(u))); sideQ.To((Cos(w), 0), (Cos(w), Sin(w))); } else { sideP.To((0, Sin(u)), (Cos(u), Sin(u))); sideQ.To((0, Sin(w)), (Cos(w), Sin(w))); } sideP.Dashed = sideQ.Dashed = true;
        }

        void Derive()
        {
            // The formula that is given is of g, and the one to derive is of f. The activity and a paper begin with cos(A - B), so this problem doesn't.
            int from = Random.Next(3); bool toPlus = Random.Next(2) == 0, givenPlus = from != 1; string g = from == 2 ? "cos" : "sin", f = from == 2 ? "sin" : "cos", s = toPlus ? "+" : "-", r = givenPlus ? "+" : "-";
            string[] formula = { "sin(A + B) = sin A * cos B + cos A * sin B", "sin(A - B) = sin A * cos B - cos A * sin B", "cos(A + B) = cos A * cos B - sin A * sin B", "cos(A - B) = cos A * cos B + sin A * sin B" }; string given = formula[from], target = formula[(f == "sin" ? 0 : 2) + (toPlus ? 0 : 1)], name = $"{f}(A {s} B)", end = target.Split('=')[1].Trim();
            bool same = toPlus != givenPlus; string d = same ? "B" : "(-B)", inside = same ? "B" : "(-B)", cosD = same ? "cos B" : "cos(-B)", sinD = same ? "sin B" : "sin(-B)";                // 90° - (A ± B) = (90° - A) ∓ B, written with the sign of the given formula
            string expand = g == "sin" ? $"sin(90° - A) * {cosD} {r} cos(90° - A) * {sinD}" : $"cos(90° - A) * {cosD} - sin(90° - A) * {sinD}", flipped = end.Contains(" + ") ? end.Replace(" + ", " - ") : end.Replace(" - ", " + ");
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Derive a compound angle formula", Marks = 3, Level = 2, Ask = $"It is given that `{given}`. Use this formula to derive that `{target}`. Put the lines in order. Two lines have mistakes: leave them out.",
                Steps = new Steps { Lines = new[] { $"`{name} = {g}(90° - (A {s} B))`", $"`= {g}((90° - A) {r} {d})`", $"`= {expand}`", $"`= {end}`" }, Extra = new[] { $"`{name} = {g} 90° - {g}(A {s} B)`", $"`= {flipped}`" } },
                Why = $"`{f} C = {g}(90° - C)` changes the ratio. Then `90° - A` takes the place of `A` in the formula that is given" + (same ? "." : ", and `-B` takes the place of `B`."),
                Show = Look($"An angle and its complement: `{f} C = {g}(90° - C)`. Which angle must you put in the place of `C`? Then make two angles of it."), Prove = Look($"Test it with the numbers above the scene: put `A = 52°` and `B = 25°` into both sides of the formula, and use a calculator.")
            });
        }

        string Shown(double v) => $"{Num(v, 2)}°";
        string List(IEnumerable<double> all) => string.Join(" or ", all.OrderBy(v => v).Select(v => $"x = {Shown(v)}"));
        string Seen(IEnumerable<double> all) => string.Join(" or ", all.OrderBy(v => v).Select(v => $"`x = {Shown(v)}`"));

        void Products()
        {
            var (f, g, h) = Sums[sum]; string left = Sum(sum, "(A + B)", "(A - B)"), model = Product(sum, "A", "B"), swapped = $"2{(g == "sin" ? "cos" : "sin")} A * {(h == "sin" ? "cos" : "sin")} B"; bool plus = sum == 0 || sum == 2;
            string big = f == "sin" ? "sin A * cos B + cos A * sin B" : "cos A * cos B - sin A * sin B", small = f == "sin" ? "sin A * cos B - cos A * sin B" : "cos A * cos B + sin A * sin B"; double x = Math.Floor(112.0 / (m + n)); while (m * x < 45) x++;
            Questions.Add(product = new Question
            {
                Number = "1.2.1", Concept = "Sum or difference of two compound angles", Marks = 2, Level = 2, Ask = $"Write `{left}` as a single term with ratios of `A` and `B`.", Reply = Reply.Expression(model, Form.Factors).With("sin", "cos", "A", "B", "(", ")", "−"),
                Slips =
                {
                    new Slip { Code = "wrong-terms-cancel", Typed = () => swapped, Help = $"Write the two expansions below each other. Which terms cancel when you {(plus ? "add" : "subtract")}?" }, new Slip { Code = "two-forgotten", Typed = () => Product(sum, "A", "B", ""), Help = "Two equal terms are left, not one." },
                    new Slip { Code = "angles-added", Typed = () => plus ? $"{f} 2A" : sum == 1 ? "sin 2B" : "cos 2B", Help = $"`{f}(A + B)` and `{f}(A - B)` are numbers. You can't work with only the angles inside them. Expand both." }, new Slip { Code = "sign-lost", Typed = () => "-" + model, Help = "The size is right. Check the signs when you take away the brackets." }
                },
                Working = () => new[] { sum == 3 ? $"`{left} = ({small}) - ({big})`" : $"`{left} = ({big}) {(plus ? "+" : "-")} ({small})`", $"`= {model}`" },
                Show = Look($"The dashed lines show `{f}(A + B)` for P and `{f}(A - B)` for Q. Expand both ratios. What happens when you {(plus ? "add" : "subtract")} them?", sides: true),
                Prove = Look(plus ? $"M is in the middle between P and Q, and OM is `cos B` long. So its {(f == "sin" ? "height" : "`x`-coordinate")} is `{g} A * cos B`, and the two dashed lines together are twice as long." : $"PQ is `2sin B` long. {(f == "sin" ? "P is higher than Q by" : "Q is further to the right than P by")} `{model}`.", sides: true, halves: true)
            });
            string both = $"{m + n}x;{X(m - n)}", pair = Sum(sum, $" {m + n}x", $" {X(m - n)}"), answer = Product(sum, X(m), X(n));
            Questions.Add(two = new Question
            {
                Number = "1.2.2", Concept = "Two angles as a sum and a difference", Marks = 2, Level = 3, Ask = $"Hence, write `{pair}` as a single term.", Reply = Reply.Expression(answer, Form.Factors).With("sin", "cos", "x", "(", ")", "−"),
                Follow = () => product.Missed ? Reply.Expression(Regex.Replace(Regex.Replace(product.Typed.Substring(product.Typed.LastIndexOf('=') + 1), "A", $"({m}x)"), "B", $"({n}x)"), Form.Factors) : null,
                Slips = new List<Slip>
                {
                    new Slip { Code = "angles-not-split", Typed = () => Product(sum, $"{m + n}x", X(m - n)), Help = $"`{m + n}x` is `A + B`, and `{X(m - n)}` is `A - B`. So what are `A` and `B`?" }, new Slip { Code = "angles-added", Typed = () => plus ? $"{f} {2 * m}x" : $"{f} {2 * n}x", Help = "You can't add or subtract the angles of two ratios. Use question 1.2.1." },
                    new Slip { Code = "angles-swapped", Typed = () => Product(sum, X(n), X(m)), Help = $"You have the right two angles. Is `A + B = {m + n}x` and `A - B = {X(m - n)}` for your `A` and `B`?" }, new Slip { Code = "sum-not-halved", Typed = () => Product(sum, $"{2 * m}x", $"{2 * n}x"), Help = $"`(A + B) + (A - B)` is `2A`, not `A`." }
                }.Where(v => v.Code != "angles-swapped" || g != h).ToList(),
                Working = () => new[] { $"`{m + n}x = {m}x + {X(n)}` and `{X(m - n)} = {m}x - {X(n)}`", $"`{pair} = {answer}`" },
                Show = Look($"Now the edges stand at `{m + n}x` and `{X(m - n)}`. At which angle does the middle rib stand, and by how much is the fan open?", m * x, n * x, "?", "?", pair, both, sides: true), Prove = Look($"The middle rib is halfway between the two edges, at `{m}x`. The fan is open by `{X(n)}` to both sides.", m * x, n * x, $"{m}x", X(n), $"{pair} = {answer}", both, sides: true)
            });
            string factor = $"{h} {X(n)}", root = Exact(g, (int)a1), start = $"{pair} = {right}", less = minus ? "+" : "-", rest = j == 1 ? "1" : $"sqrt({j})";
            Questions.Add(new Question
            {
                Number = "1.2.3", Concept = "Equation from a sum of two ratios", Marks = 5, Level = 3, Ask = $"Hence, solve the equation `{start}` for `x elem [0° ; {end}°]`. Round to TWO decimals where necessary.", Reply = Reply.Values(List(zero.Concat(other)), 2).With("x", "=", "°", "or", ","),
                Follow = Own,
                Slips =
                {
                    new Slip { Code = "divided-by-ratio", Typed = () => List(other), Help = $"Did you divide by `{factor}`? It can be 0, and then you lose solutions. Take out a common factor instead." }, new Slip { Code = "only-zero-factor", Typed = () => List(zero), Help = $"That is where `{factor} = 0`. The other factor can be 0 too." },
                    new Slip { Code = "second-angle-lost", Typed = () => List(zero.Concat(other.Take(1))), Help = $"`{g} {m}x = {root}` has more solutions. `{m}x` can be as large as {m * end}°." }
                },
                Working = () => new[] { $"`{answer} = {right}`", $"`{factor}(2{g} {m}x {less} {rest}) = 0`", $"`{factor} = 0` or `{g} {m}x = {root}`", n == 1 ? Seen(zero) : $"`{X(n)} = {string.Join("° \"or\" ", zero.Select(v => Num(v * n, 0)))}°`: {Seen(zero)}", $"`{m}x = {string.Join("° \"or\" ", other.Select(v => Num(v * m, 0)))}°`: {Seen(other)}" },
                Show = Look($"Write the left side as one term first. Then bring everything to one side: which ratio is a common factor?", m * x, n * x, "?", "?", start, both, sides: true), Prove = Look("The red graph is the left side of the equation and the blue graph is the right side. They meet at all the solutions in the interval.", nameA: $"{m}x", nameB: X(n), foot: start, edges: both, drawn: true)
            });
        }

        /// <summary>The solutions that follow from the learner's own single term.</summary>
        Reply Own()
        {
            if (!two.Missed) return null; Expr e; try { e = Expr.Read(two.Typed.Substring(two.Typed.LastIndexOf('=') + 1)); } catch (MathError) { return null; }
            var r = Expr.Read(right); double F(double v) => e.At(_ => v) - r.At(_ => v); var all = new List<double>(); const int steps = 1800; double Step(int i) => (double)end * i / steps;
            for (int i = 0; i <= steps; i++)
            {   // Where the difference changes its sign, or comes down to 0 and turns back.
                double u = Step(i), y = Math.Abs(F(u)), low = Step(Math.Max(0, i - 1)), high = Step(Math.Min(steps, i + 1)); if (y > Math.Abs(F(low)) || y > Math.Abs(F(high))) continue;
                for (int c = 0; c < 80; c++) { double t1 = low + (high - low) / 3, t2 = high - (high - low) / 3; if (Math.Abs(F(t1)) <= Math.Abs(F(t2))) high = t2; else low = t1; }
                if (Math.Abs(F(low)) < 1e-7 && !all.Any(v => Math.Abs(v - low) < 0.004)) all.Add(low);
            }
            return all.Count == 0 || all.Count > 8 ? null : Reply.Values(List(all), 2);
        }

        void Numbers()
        {
            var (f, g, h) = Sums[sum2]; string angle = X(times), turned = $"{theta}° + {X(times)};{theta}° - {X(times)}", left = Sum(sum2, $"({theta}° + {angle})", $"({theta}° - {angle})"), half = Exact(g, theta), wrong = Exact(g == "sin" ? "cos" : "sin", theta); string Twice(string v) => v.EndsWith("1/2") ? v.Replace("1/2", "1") : v.Replace("/2", "");
            string B(string v) => v.StartsWith("-") || v.Contains("/") ? $"({v})" : v;
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "An unknown number in an identity", Marks = 3, Level = 3, Ask = $"Determine the value of `k` if `{left} = k {h} {angle}` for all values of `x`.", Reply = Reply.Exact(k).With("k", "=", "√", "/", "−"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "two-forgotten", Typed = () => half, Help = "Two equal terms are left when you simplify, not one." }, new Slip { Code = "wrong-special-angle", Typed = () => Twice(wrong), Help = $"Look again at the terms that are left. Do they have `sin {theta}°` or `cos {theta}°`?" },
                    new Slip { Code = "ratio-not-replaced", Typed = () => "2", Help = $"You have the 2. Now put in the value of `{g} {theta}°`." }
                }.Where(v => v.Code != "wrong-special-angle" || theta != 45).ToList(),
                Working = () => new[] { $"`{left} = {Product(sum2, $"{theta}°", angle)}`, after both expansions", $"`= 2 * {B(half)} * {h} {angle}`", $"`k = {k}`" },
                Show = Look($"The middle rib now stays at {theta}°, and the fan opens by `{angle}`. Expand both ratios, as in question 1.2.1.", theta, 25, $"{theta}°", angle, left, turned), Prove = Look($"`{g} {theta}°` doesn't change when the fan opens. So `k` is the same number for every `x`.", theta, 25, $"{theta}°", angle, $"{left} = {(k == "1" ? "" : k == "-1" ? "-" : k + " ")}{h} {angle}", turned, halves: true)
            });
            string w = form < 2 ? "cos" : "sin", v1 = Exact(w, x1 + y1), v2 = Exact(w, x1 - y1), o = form < 2 ? "sin" : "cos";
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "A value from a product of compound angles", Marks = 3, Level = 4, Ask = $"With the compound angle formulae you can prove that `{identity}`. Use this identity to determine the value of `{asked}`.", Reply = Reply.Exact(exact).With("√", "/", "−", "(", ")"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "sign-lost", Typed = () => exact.StartsWith("-") ? exact.Substring(1) : "-" + exact, Help = $"The size is right. Check the sign of `{w} {x1 + y1}°`." }, new Slip { Code = "ratios-added", Typed = () => $"{v1} + {v2}".Replace("+ -", "- "), Help = $"The identity has a product: multiply `{w}(x + y)` by `{w}(x - y)`." },
                    new Slip { Code = "other-ratio", Typed = () => Times2Safe(Exact(o, x1 + y1), Exact(o, x1 - y1)), Help = $"Look at the left side of the identity again. Is it a product of `sin` or of `cos`?" }
                }.Where(v => v.Code != "other-ratio" || v.Typed() != exact).ToList(),
                Working = () => new[] { $"`x = {x1}°` and `y = {y1}°`", $"`{asked} = {w}({x1}° + {y1}°) * {w}({x1}° - {y1}°) = {w} {x1 + y1}° * {w} {x1 - y1}°`", $"`= {B(v1)} * {B(v2)} = {exact}`" },
                Show = Look($"Compare the question with the right side of the identity. Which angle is `x` and which angle is `y`? The fan shows them: `x` is the middle rib.", x1, y1, "x", "y", asked, "x + y;x - y"), Prove = Look($"The edges stand at {x1 + y1}° and {x1 - y1}°, and you know the exact ratios of these two special angles.", x1, y1, $"{x1}°", $"{y1}°", $"{asked} = {exact}", $"{x1 + y1}°;{x1 - y1}°")
            });
        }
        static string Times2Safe(string a, string b) => a == "0" || b == "0" ? "0" : Times2(a, b);
    }
}
