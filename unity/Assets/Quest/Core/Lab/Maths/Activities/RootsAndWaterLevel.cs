using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A valley with the shape y = ax² + bx + c, and water that stands at the height k. The water has two shores, one or none, and they are the
    /// roots of ax² + bx + c = k. On the plane 1 unit is 1 m, and heights are drawn half as large.
    /// </summary>
    public class RootsAndWaterLevel : MathsActivity
    {
        class Valley { public int A = 1, B, C; public double At(double x) => A * x * x + B * x + C; public double Low => C - B * B / (4.0 * A); public double Middle => -B / (2.0 * A); public string Text => Poly("x", A, B, C); }
        const string InkD = "FBBF24", Water = "1668B0"; const double Tall = 0.5, Rim = 10;
        static readonly string[] Kinds = { "Real, unequal and rational", "Real, unequal and irrational", "Real and equal", "Not real" }, Short = { "real, unequal, rational", "real, unequal, irrational", "real, equal", "not real" };
        Valley own, now; LabSlider k; LabChoice say; Plane plane; Curve ground; Outline level, width; Region wet; Spot left, right; Name between; Handle pull; Shape soil, grass, lake; Prop hippo; Prop[] reeds; double time; bool guest, secret; readonly bool[] kept = new bool[4];

        public override string Id => "roots-and-water-level";
        public override string Title => "The valley and the water level";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Raise and lower the water in a valley. Find out how `Delta = b^2 - 4ac` tells you what kind of roots an equation has.";
        public override string[] Method => new[]
        {
            "The shape of the valley is a parabola. The water level is a line at the height `k`. The two shores are the roots of the equation.",
            "Drag the blue grip to change `k`. Watch the shores, `Delta`, and the formula under the scene.",
            "Say what kind of roots the equation has, and record it.",
            "Find a water level for each of the four kinds of roots. Then answer the questions."
        };
        public override string Model => "Heights are drawn half as large as distances. In a real valley the sides are rough, and the water under the ground is not perfectly level.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`Delta = b^2 - 4ac`" };

        protected override void Build()
        {
            var some = new[] { (-4, 1), (-3, -1), (-2, -2), (-1, -3), (1, -3), (2, -1), (3, -1), (-2, -1), (-3, 0), (2, -2) }[Random.Next(10)]; own = now = new Valley { B = some.Item1, C = some.Item2 };
            Scene.Room = "AlgebraKloof"; soil = Scene.Shape("9C7447"); grass = Scene.Shape("93A04A"); lake = Scene.Shape(Water, 0.85, true);
            reeds = Enumerable.Range(0, 6).Select(_ => Scene.Add("AlgebraReeds")).ToArray(); hippo = Scene.Add("AlgebraHippo");
            plane = new Plane(Scene, -6, 6, -6.5, 10.5, 1, Tall) { StepX = 1, StepY = 2, BoardAlpha = 0.42, NameX = "`x` (m)", NameY = "`y` (m)" };
            wet = plane.Region(Water, x => Math.Min(k.Value, now.At(x)), -6, 6, 0.3); wet.Under = _ => -6.5;
            ground = plane.Curve("5B3A1A", x => now.At(x)); ground.Pixels = 5; level = plane.Line("1D4ED8"); level.Dashed = true; width = plane.Line("B45309"); width.Pixels = 5;
            left = plane.Spot("0F172A", 0, 0, " ", 160); right = plane.Spot("0F172A", 0, 0, " ", 20); between = plane.Name("", 0, 0, 90, "B45309");

            k = Slider("k", "Water level `k`", -6, 9, 0.25, 0, "m", Moved);
            say = Choice("say", "The roots are", Kinds); say.Visible = () => !guest;
            Button("back", "Back to the valley", () => { guest = secret = false; now = own; k.Set(Start()); Moved(); }, true).Visible = () => guest;
            pull = plane.Grip("pull", "water level", -5.4, 0, (x, y) => k.Set(y), 0.25, "2563EB");

            Formula = () => secret ? $"`x = (-b +- sqrt(col({InkD} ; Delta)))/(2a)`" : D < 0 ? $"`x = ({Num(-now.B)} +- sqrt(col({InkD} ; {Num(D)})))/{2 * now.A}`" : $"`x = ({Num(-now.B)} +- sqrt(col({InkD} ; {Num(D)})))/{2 * now.A}{(D == 0 ? $" = {Num(now.Middle)}" : IsSquare((long)D) && !secret ? $" = {Num(X1, 2)}` or `{Num(X2, 2)}" : "")}`";
            Read("Equation", () => $"`{Quadratic(now.A, now.B, now.C - k.Value)} = 0`");
            Read("`Delta = b^2 - 4ac`", () => secret ? "?" : $"`{Num(D)}`");
            Table.Columns = new[] { new Column("`k`"), new Column("`Delta`", "", 0), new Column("Shores", "", 0), new Column("Roots") }; Table.Needed = 4; Table.MaxRows = 4;
            k.Value = Start(); Message = "Two shores mean two roots. Move the water level and watch `Delta`."; Ask();
        }

        /// <summary>A level with two irrational roots, so that the first choice on the list is not right by luck.</summary>
        double Start() { double v = 1; while (IsSquare((long)Disc(own, v))) v += 0.25; return v; }
        static double Disc(Valley v, double k) => v.B * v.B - 4 * v.A * (v.C - k);
        double D => Disc(now, k.Value);
        double X1 => (-now.B - Math.Sqrt(D)) / (2 * now.A); double X2 => (-now.B + Math.Sqrt(D)) / (2 * now.A);
        int KindNow => D < 0 ? 3 : D == 0 ? 2 : IsSquare((long)D) ? 0 : 1;

        void Moved()
        {
            Message = D < 0 ? "The water level is under the ground. The line `y = k` meets the valley nowhere." : D == 0 ? "The water only touches the lowest point. The two shores have become one point." : "The water has two shores." + (guest ? "" : IsSquare((long)D) ? " Look at `Delta`. Can you take its root without a calculator?" : " Look at `Delta`. Is it a square number?");
        }

        protected override void Tick(double dt)
        {
            time += dt; plane.Fill(62, 66); Scene.Pitch = 9; double lv = k.Value * Tall;
            string shape = now.Text; if (shape != drawn)
            {
                drawn = shape; double reach = Math.Sqrt((Rim - now.Low) / now.A); var at = new[] { -30.0 }.Concat(Places(now.Middle - reach, now.Middle + reach, 56)).Concat(new[] { 30.0 }).ToArray(); Func<double, double> top = x => Math.Min(Rim, now.At(x)) * Tall;
                soil.Between(_ => -26, top, -30, 30, 0.04, 16, at); grass.Skin(x => top(x) + 0.015, 0.03, 16, at);
            }
            bool two = D > 0, one = D == 0; lake.Visible = two;
            if (two && Math.Abs(filled - (k.Value * 100 + now.A * 7919 + now.B * 31 + now.C)) > 1e-9) { filled = k.Value * 100 + now.A * 7919 + now.B * 31 + now.C; lake.Between(x => Math.Min(lv, now.At(x) * Tall), _ => lv, 0, 0, 0.02, 16, Places(X1, X2, 40)); }
            level.Points = new[] { (-6.0, k.Value), (6.0, k.Value) }; plane.Put(pull, -5.4, k.Value);
            left.Visible = two || one; right.Visible = two; width.Visible = between.Visible = two && now.A == 1 && !secret; width.Points = two ? new[] { (X1, k.Value), (X2, k.Value) } : new (double, double)[0];
            if (two || one)
            {
                left.To(two ? X1 : now.Middle, k.Value); left.Name.Side = two ? 165 : 270; left.Name.Text = secret ? "`x = ?`" : $"`x = {Num(left.X, 2)}`"; if (two) { right.To(X2, k.Value); right.Name.Text = secret ? "`x = ?`" : $"`x = {Num(X2, 2)}`"; }
                between.To((left.X + (two ? X2 : left.X)) / 2, k.Value); between.Text = IsSquare((long)D) ? $"`sqrt({Num(D)}) = {Num(Math.Sqrt(D))}` m wide" : $"`sqrt({Num(D)})` m wide";
            }
            hippo.Visible = two && X2 - X1 > 3 && (k.Value - now.Low) > 1.5; hippo.At = new V3(now.Middle + 0.4 * Math.Sin(time * 0.3), lv + 0.02 * Math.Sin(time * 1.7), 3.2); hippo.Scale = 0.75;
            for (int i = 0; i < 6; i++) { var r = reeds[i]; r.Visible = two; double z = 1.1 + i / 2 * 2.6 + (i % 2) * 1.2; r.At = new V3(i % 2 == 0 ? (two ? X1 : 0) + 0.08 : (two ? X2 : 0) - 0.08, lv, z); r.Scale = 0.9; r.Turn = new V3(0, i * 70, 0); }
        }
        string drawn = ""; double filled = -1e9;

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your own valley first."; return null; }
            int kind = KindNow;
            if (say.Index != kind)
            {
                Message = kind == 3 ? "Look at the scene. Does the water have a shore? Then choose again." : kind == 2 ? "How many different shores do you see? Then choose again." : say.Index == 3 ? "You can see two shores, so the roots are real. Choose again." : say.Index == 2 ? "The two shores are different places. Choose again." : "You are right that there are two real roots. Now look at `Delta`. Rational roots need a square number, such as 1, 4 or 9.";
                return null;
            }
            if (kept[kind]) { Message = "You have this kind already. Move the water level and find another kind."; return null; }
            kept[kind] = true; int n = kept.Count(x => x); Message = n == 4 ? "You have all four kinds. Compare the values of `Delta` in the table, and go to the questions." : $"Recorded. Find {(4 - n == 1 ? "the last kind" : $"{4 - n} more kinds")} of roots.";
            return new Cell[] { k.Value, D, D < 0 ? 0 : D == 0 ? 1 : 2, Short[kind] };
        }

        // ---- the questions
        Action See(string words, Valley v, double level, bool hide = false) => () => { guest = true; now = v; k.Value = level; secret = hide; Message = words; };

        void Ask()
        {
            var (a, b, c) = Pick(v => { double d = v.b * v.b - 4 * v.a * v.c; return d > 0 && !IsSquare((long)d); }); int d1 = b * b - 4 * a * c;
            Questions.Add(new Question
            {
                Concept = "Calculate the discriminant", Marks = 2, Level = 2, Ask = $"Calculate `Delta = b^2 - 4ac` for the equation `{Poly("x", a, b, c)} = 0`.",
                Reply = Reply.Exact(d1), Slips = d1 == b * b + 4 * a * c ? new List<Slip>() : new List<Slip> { new Slip { Code = "sign-of-c", Typed = () => Num(b * b + 4 * a * c), Help = "Use brackets when you substitute. What sign does `c` have?" } },
                Working = () => new[] { $"`Delta = {Sub(b)}^2 - 4({a})({c})`", $"`Delta = {d1}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Nature from the discriminant", Marks = 1, Level = 1, Ask = $"What does `Delta = {d1}` tell you about the roots of that equation?",
                Options = Kinds.OrderBy(t => t != Kinds[1]).ToArray(), Why = $"`{d1} > 0`, so there are two real roots. {d1} is not a square number, so `sqrt({d1})` is irrational.",
                Slips = { new Slip { Option = 1, Code = "not-a-square", Help = $"Is {d1} a square number?" } },
                Show = See("The water stands at 0, so the shores are the roots. How many are there?", new Valley { A = a, B = b, C = c }, 0, true), Prove = See("Two shores, at places that are not neat fractions.", new Valley { A = a, B = b, C = c }, 0)
            });

            // 2 decimals. The equation is not in standard form yet, as in many papers.
            int e, f, g; do { (e, f, g) = Pick(v => { double d = v.b * v.b - 4 * v.a * v.c; return d > 0 && !IsSquare((long)d); }); } while (e == a && f == b && g == c || f == 0 || Math.Abs(f) == 1 && e == a);
            double q = Math.Sqrt(f * f - 4 * e * g), r1 = (-f - q) / (2 * e), r2 = (-f + q) / (2 * e); string Two(double x, double y) => $"x = {Fixed(Math.Min(x, y), 2)} or x = {Fixed(Math.Max(x, y), 2)}"; var steep = new Valley { A = e, B = f, C = g };
            Questions.Add(new Question
            {
                Concept = "The quadratic formula", Marks = 4, Level = 2, Ask = $"Solve for `x`, correct to TWO decimal places: `{Sum((e, "x^2"), (g, ""))} = {Sum((-f, "x"))}`.",
                Reply = Reply.Values(Two(r1, r2), 2), Slips = { new Slip { Code = "sign-of-b", Typed = () => Two(-r1, -r2), Help = "First make one side 0. Then the formula starts with `-b`. What is `b` here?" }, new Slip { Code = "divided-root-only", Typed = () => Two(-f - q / (2 * e), -f + q / (2 * e)), Help = "`2a` divides everything: `-b` too, and not only the root." } },
                Working = () => new[] { $"`{steep.Text} = 0`", $"`x = (-{Sub(f)} +- sqrt({Sub(f)}^2 - 4({e})({g})))/(2({e}))`", $"`x = ({-f} +- sqrt({f * f - 4 * e * g}))/{2 * e}`", $"`x = {Fixed(r1, 2)}` or `x = {Fixed(r2, 2)}`" },
                Show = See("The water stands at 0. Read about where the two shores are. Your answers must agree with that.", steep, 0, true), Prove = See("The shores are at your two answers.", steep, 0)
            });

            int m = 2 + Random.Next(4), top = m * (1 + Random.Next(4)) + Random.Next(m), start = 1 + Random.Next(5); var edge = new Fraction(top, m);
            Questions.Add(new Question
            {
                Concept = "Roots that are not real", Marks = 2, Level = 3, Ask = $"The roots of an equation are `x = ({start} +- sqrt({top} - {m}k))/2`. For which values of `k` are the roots not real?",
                Reply = Reply.Interval($"k > {edge}"), Slips = { new Slip { Code = "real-instead", Typed = () => $"k <= {edge}", Help = "For those values the roots are real. The question asks for the others." }, new Slip { Code = "sign-turned", Typed = () => $"k < {edge}", Help = "What happens to the sign `<` when you divide by a negative number?" }, new Slip { Code = "equal-included", Typed = () => $"k >= {edge}", Help = "`sqrt(0) = 0`. Is that real?" } },
                Working = () => new[] { "The roots are not real if the number under the root is negative.", $"`{top} - {m}k < 0`", $"`-{m}k < -{top}`", $"`k > {edge}`" }
            });

            Valley lake2; do lake2 = new Valley { B = 2 * (Random.Next(2) == 0 ? -1 : 1) * (1 + Random.Next(2)), C = Random.Next(-1, 4) }; while (lake2.B == own.B && lake2.C == own.C || lake2.Low < -5 || lake2.Low == 0); int low = (int)lake2.Low;
            Questions.Add(new Question
            {
                Concept = "Values of k for two real roots", Marks = 3, Level = 3, Uses = new[] { "k" }, Ask = $"For which values of `k` will `{lake2.Text} = k` have two unequal real roots?",
                Reply = Reply.Interval($"k > {low}"), Slips = { new Slip { Code = "equal-included", Typed = () => $"k >= {low}", Help = "What happens to the two roots when `Delta = 0`?" }, new Slip { Code = "wrong-side", Typed = () => $"k < {low}", Help = "Is the water then above or under the lowest point of the valley?" }, new Slip { Code = "sign-of-k", Typed = () => $"k > {-low}", Help = "Take `k` to the left side first. Then `c` is a number minus `k`." } },
                Working = () => new[] { $"`{Quadratic(1, lake2.B, lake2.C)} - k = 0`", $"`Delta = {Sub(lake2.B)}^2 - 4(1)({lake2.C} - k) = {Sum((lake2.B * lake2.B - 4 * lake2.C, ""), (4, "k"))}`", $"Two unequal real roots: `{Sum((lake2.B * lake2.B - 4 * lake2.C, ""), (4, "k"))} > 0`", $"`k > {low}`" },
                Show = See("This is the valley of the question. When does the water have two shores?", lake2, low + 3.5, true), Prove = See("Here the shores have just become one point. Above this level there are two.", lake2, low)
            });
            int n = 2 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "Values of k for equal roots", Marks = 2, Level = 3, Ask = $"For which values of `k` does `x^2 + kx + {n * n} = 0` have equal roots?",
                Reply = Reply.Values($"k = -{2 * n} or k = {2 * n}"), Slips = { new Slip { Code = "only-positive", Typed = () => $"k = {2 * n}", Help = $"That value is right. But `k^2 = {4 * n * n}` has two answers." }, new Slip { Code = "forgot-root", Typed = () => $"k = {4 * n * n}", Help = "That is `k^2`. Now find `k`." } },
                Working = () => new[] { "Equal roots: `Delta = 0`", $"`k^2 - 4(1)({n * n}) = 0`", $"`k^2 = {4 * n * n}`", $"`k = -{2 * n}` or `k = {2 * n}`" }
            });
            int tp = (Random.Next(2) == 0 ? -1 : 1) * (1 + Random.Next(2)), tq = 2 + Random.Next(3); var high = new Valley { B = -2 * tp, C = tp * tp + tq }; string[] none = { "not real", "real and equal", "real and unequal" }; string[] First(int i) => none.OrderBy(t => t != none[i]).ToArray();
            Questions.Add(new Question
            {
                Concept = "Nature of roots from a graph", Marks = 2, Level = 2, Uses = new[] { "k" }, Ask = $"The graph of `f` is a parabola that opens upwards. Its turning point is `({tp} ; {tq})`. Use the graph, not a calculation, to describe the roots of each equation.",
                Gaps = new Gaps { Heads = new[] { "Equation", "Roots" }, Rows = new[] { "`f(x) = 0` | [0]", $"`f(x) = {tq}` | [1]", $"`f(x) = {tq + 2}` | [2]" }, All = new[] { new Gap(First(0)) { Help = "The line `y = 0` is the `x`-axis. Does this graph reach it?" }, new Gap(First(1)) { Help = $"How many points of the graph have the height {tq}?" }, new Gap(First(2)) { Help = $"The line `y = {tq + 2}` is above the turning point. How often does it meet the graph?" } } },
                Why = $"The line `y = k` meets the graph nowhere below {tq}, once at {tq}, and twice above {tq}. Every meeting point is a real root.",
                Show = See("This is the graph of the question. The water level is the line on the right side of the equation. Move it to each height.", high, 0, true), Prove = See($"At the height {tq} there is one point. Above it there are two, and below it none.", high, tq)
            });
        }

        /// <summary>A steeper valley, a = 2 or 3, whose roots and lowest point fit in the scene.</summary>
        (int a, int b, int c) Pick(Func<(int a, int b, int c), bool> fits)
        {
            while (true) { var v = (a: 2 + Random.Next(2), b: Random.Next(-7, 8), c: Random.Next(-6, 5)); double low = v.c - v.b * v.b / (4.0 * v.a); if (v.b != 0 && v.c != 0 && Gcd(Gcd(v.a, v.b), v.c) == 1 && low > -6 && fits(v)) return v; }
        }
    }
}
