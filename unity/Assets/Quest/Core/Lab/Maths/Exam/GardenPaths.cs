using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A garden seen on its plan: two straight paths are the asymptotes of g(x) = a/(x − p) + q, and a flower bed grows along the graph.
    /// The x-axis is a water pipe. A visitor walks along the flowers, and the red line shows how far M is.
    /// </summary>
    public class GardenPaths : MathsProblem
    {
        const string Bed = "1D4ED8", Paths = "B45309", Fold = "7C3AED", Reach = "DC2626", Other = "BE185D", InkG = "7DB4FF"; const int Most = 84; const double SideX = 9, SideY = 6.5;
        int a, p, q, k, u, w, c; bool under;                     // a = k² or −k²; h(x) = g(x + u) + w; under: the question asks g(x) ≤ 0
        int S => Math.Sign(a); Fraction Zero => p - new Fraction(a, q);
        double G(double x) => a / (x - p) + q;
        static string Hyp(int a, int p, int q) => $"{(a < 0 ? "-" : "")}{Math.Abs(a)}/({Shift("x", p)}) {Term(q)}"; static string Term(int v) => $"{(v < 0 ? "-" : "+")} {Math.Abs(v)}";
        string Fold1 => $"y = {Sum((S, "x"), (q - S * p, ""))}";

        Plane plane; Curve curve, copy; Outline pathX, pathY, fold, reach, newX, newY; readonly Outline[] pairs = new Outline[6], bars = new Outline[2]; Spot sM, sC, sA, sN; Name nameG, nameCopy; Prop person, tap; readonly Prop[] flowers = new Prop[Most]; LabChoice view; LabSlider x; double last;
        Question middle, zero, sign, axis, nearest, moved, mirror; int show;       // what the dashed graph is: 0 nothing, 1 h of question 1.7, 2 k of question 1.8

        public override string Id => "exam-functions-hyperbola";
        public override string Title => "The garden with two paths";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A flower bed grows along a hyperbola between two straight paths. Find its asymptotes, domain and intercept, its axis of symmetry, and what happens when the graph is moved or reflected.";
        public override string[] Problem => new[]
        {
            $"A botanical garden near Mbombela has a flower bed in two parts. On the plan of the garden it is the graph of `g(x) = {Hyp(a, p, q)}`. 1 unit is 5 m.",
            "Two straight paths are the asymptotes of `g`. They cross at M. The flowers come closer and closer to the paths, but they never reach them.",
            "A water pipe lies along the `x`-axis. There is a tap at C, where the graph of `g` cuts the `x`-axis."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 5", "NSC May/June 2025 P1, question 4", "NSC November 2024 P1, question 5", "NSC May/June 2024 P1, question 4", "NSC May/June 2023 P1, question 4.2", "NSC November 2022 P1, question 4.1" };
        public override string Model => "A line in Mathematics has no width, but a real path and a real flower bed do. A real bed also ends somewhere, and the graph goes on without end. The flowers, the tap and the visitor are drawn larger than they are.";
        public override string[] DataSheet => new[] { "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`" };

        void Choose()
        {
            do
            {
                k = Random.Next(2, 4); a = k * k * (Random.Next(2) * 2 - 1); p = Random.Next(-4, 5); q = Random.Next(-4, 5); under = Random.Next(2) == 0;
                u = Random.Next(1, 4) * (Random.Next(2) * 2 - 1); w = Random.Next(1, 4) * (Random.Next(2) * 2 - 1);
            } while (p == 0 || q == 0 || p == q || p == -q || (Zero * 2).IsWhole == false || Zero.Top == 0 || Math.Abs(Zero.Value - p) > 8 || p + u == 0 || p - u == 0 || q + w == 0
                || a == 4 && (p == 1 && q == 2 || p == 3 && q == 4) || p + k == 0 || q + S * k == 0);                      // two papers have these numbers, and A is not on an axis
            // A third bed has the same asymptotes and cuts the y-axis at (0 ; q + c): its number on top is −pc.
            do c = Random.Next(1, 4) * (Random.Next(2) * 2 - 1); while (-p * c == a || -p * c == -a || q + c == 0 || q + c == -p * c);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamGarden"; var o = new V3(-p, 0, -q);
            plane = new Plane(Scene, p - SideX, p + SideX, q - SideY, q + SideY, 1, 1, o, true) { StepX = 1, StepY = 1 };
            V3 P(double v, double z, double y) => new V3(v - p, y, z - q); Scene.Shape("E6D3A8").Boxes(new[] { (P(p - SideX, q - 0.3, -0.03), P(p + SideX, q + 0.3, 0.012)), (P(p - 0.3, q - SideY, -0.03), P(p + 0.3, q + SideY, 0.01)) });
            curve = plane.Curve(Bed, G); curve.Pixels = 4.5; pathX = plane.Line(Paths, (p, q - SideY), (p, q + SideY)); pathY = plane.Line(Paths, (p - SideX, q), (p + SideX, q)); pathX.Dashed = pathY.Dashed = true;
            copy = plane.Curve(Other, v => show == 1 ? G(v + u) + w : 2 * q - G(v)); copy.Dashed = true; copy.Pixels = 4; newX = plane.Line(Other, (p - u, q - SideY), (p - u, q + SideY)); newY = plane.Line(Other, (p - SideX, q + w), (p + SideX, q + w)); newX.Dashed = newY.Dashed = true; newX.Pixels = newY.Pixels = 2;
            fold = plane.Line(Fold, (p - 6.2, q - S * 6.2), (p + 6.2, q + S * 6.2)); fold.Pixels = 4; reach = plane.Line(Reach); reach.Pixels = 4;
            for (int i = 0; i < 6; i++) { pairs[i] = plane.Line("475569"); pairs[i].Pixels = 2; pairs[i].Dashed = true; } for (int i = 0; i < 2; i++) { bars[i] = plane.Line("10B981"); bars[i].Pixels = 9; }
            sM = plane.Spot("0F172A", p, q, "M", S > 0 ? 135 : 45); sC = plane.Spot("0F172A", Zero.Value, 0, "C", q > 0 ? -60 : 60); sA = plane.Spot(Reach, p + k, q + S * k, "A", S > 0 ? 45 : -45); sN = plane.Spot(Other, p - u, q + w, "N", 45);
            double far = p + 5.5 * S * Math.Sign(q); nameG = plane.Name("`g`", far, G(far), G(far) > q ? 90 : -90, Bed); nameCopy = plane.Name("`h`", 0, 0, 90, Other);
            Plant(); tap = Scene.Add("AnalyticalTap", Zero.Value - p, 0, -q); tap.Scale = 1.5; person = Scene.Add("FunctionsPerson"); person["Shirt"].Colour = "FACC15";

            view = Choice("view", "Look from", new[] { "The hill", "Straight above" });
            x = Slider("x", "The visitor, at `x`", p - 8, p + 8, 0.25, p + 5, "", Walk); last = x.Value; Ask(); x.Format = v => zero.Closed ? Text.Num(v) : "?";
            Formula = () => axis.Closed && fold.Visible ? $"`g(x) = col({InkG} ; {Hyp(a, p, q)})` and `col(C4A5FD ; {Fold1})`" : $"`g(x) = col({InkG} ; {Hyp(a, p, q)})`";
            Read("The visitor", () => zero.Closed ? $"`{Point(x.Value, G(x.Value))}`" : "`(? ; ?)`"); ReadAfter(nearest, "From M to the visitor", () => Text.Num(Far(x.Value), 2));
            Clear(); Message = "Move the visitor along the flowers. What happens near the paths?";
        }
        double Far(double v) => Math.Sqrt((v - p) * (v - p) + (G(v) - q) * (G(v) - q));
        /// <summary>Near the path x = p the flowers are outside the plan. There the visitor goes over to the other part of the bed.</summary>
        void Walk()
        {
            double least = Math.Ceiling(k * k / 6.0 * 4) / 4, d = x.Value - p; if (Math.Abs(d) < least - 1e-9) x.Value = p + (last > p ? (x.Value < last ? -least : least) : x.Value > last ? least : -least);
            last = x.Value;
        }
        /// <summary>Flowers on both sides of the graph, with the same space between them along the graph.</summary>
        void Plant()
        {
            int n = 0; foreach (int side in new[] { -1, 1 })
            {
                double least = k * k / (SideY - 0.3), t = 0; double px = p + side * least, py = G(px); int i = 0;
                for (double v = least; v < SideX - 0.2 && n < Most; v += 0.005)
                {
                    double cx = p + side * v, cy = G(cx); t += Math.Sqrt((cx - px) * (cx - px) + (cy - py) * (cy - py)); px = cx; py = cy; if (t < 0.33) continue; t = 0;
                    double m = -a / ((cx - p) * (cx - p)), l = Math.Sqrt(1 + m * m), off = (i++ % 2 == 0 ? 1 : -1) * 0.34; double fx = cx - m / l * off, fy = cy + off / l;
                    if (Math.Abs(fx - Zero.Value) < 0.8 && Math.Abs(fy) < 0.9) continue;                      // room for the tap
                    var s = flowers[n] = Scene.Add("FunctionsExamAgapanthus", fx - p, 0, fy - q); s.Scale = 0.85; s.Turn = new V3(0, n * 47 % 360, 0); s["Flower"].Colour = n % 3 == 0 ? "F8FAFC" : "6D6FE0"; n++;
                }
            }
        }

        protected override void Pose(double dt)
        {
            plane.Fill(62, 60); if (view.Index == 0) { Scene.Pitch = 40; Scene.Yaw = 8; Scene.Distance *= 0.98; Scene.Target += new V3(0, 0, -0.3); }
            plane.Numbers = plane.Grid = zero.Closed; double v = x.Value, y = G(v); person.At = plane.At(v, y); person.Scale = 1.1; reach.To((p, q), (v, y));
            copy.Visible = nameCopy.Visible = show > 0; newX.Visible = newY.Visible = sN.Visible = sN.Name.Visible = show == 1; nameCopy.Text = show == 1 ? "`h`" : "`k`"; double c = show == 1 ? p - u + 4.5 : p + 4.5; if (show > 0) { nameCopy.To(c, copy.F(c)); nameCopy.Side = copy.F(c) > (show == 1 ? q + w : q) ? 90 : -90; } sA.Visible = sA.Name.Visible = nearest.Closed;
        }

        void Clear() { show = 0; fold.Visible = reach.Visible = bars[0].Visible = bars[1].Visible = false; foreach (var o in pairs) o.Visible = false; }
        Action Look(string say, bool above = false, Action also = null, double at = double.NaN) => () => { Clear(); view.Index = above ? 1 : 0; if (!double.IsNaN(at)) { x.Value = Math.Round(at * 4) / 4; last = x.Value; } also?.Invoke(); Message = say; };

        /// <summary>The values of x between the x-intercept and the path, where g has the other sign than q, or all the others.</summary>
        string Part(string zero, double at, bool between, bool closed = true)
        { string e = closed ? "=" : ""; bool left = at < p; return between ? left ? $"{zero} <{e} x < {p}" : $"{p} < x <{e} {zero}" : left ? $"x <{e} {zero} or x > {p}" : $"x < {p} or x >{e} {zero}"; }

        void Ask()
        {
            string g = Hyp(a, p, q), z = $"{Zero}"; bool between = under == q > 0; string less = under ? "<=" : ">=";
            Questions.Add(middle = new Question
            {
                Number = "1.1", Concept = "Asymptotes of a hyperbola", Marks = 2, Level = 1, Ask = "Write down the coordinates of M, the point where the asymptotes of `g` cross.", Reply = Reply.Point(p, q),
                Slips = { new Slip { Code = "sign-of-p", Typed = () => Point(-p, q), Help = "Which value of `x` makes the bottom of the fraction 0?" } },
                Working = () => new[] { $"The asymptotes are `x = {p}` and `y = {q}`.", $"`M{Point(p, q)}`" },
                Show = Look("The two paths are the asymptotes. For one value of x you would divide by 0. This is the path that runs up and down on the plan.", true), Prove = Look($"One path is the line x = {Say(p)} and the other one is the line y = {Say(q)}.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Domain of a hyperbola", Marks = 1, Level = 1, Ask = "Write down the domain of `g`.", Reply = Hinted(Reply.Interval($"x != {p}"), "such as x ≠ 7"), Follow = () => After(middle, s => Reply.Interval($"x != {Num(Pair(s).x)}")),
                Slips = { new Slip { Code = "sign-of-p", Typed = () => $"x != {-p}", Help = "Which value of `x` makes the bottom of the fraction 0?" }, new Slip { Code = "used-q", Typed = () => $"x != {q}", Help = "That number belongs to the range. The domain is about `x`." } },
                Working = () => new[] { $"`x elem RR`, `x != {p}`" },
                Show = Look("Move the visitor along the whole flower bed. The visitor can stand at every x, except at one.", true)
            });
            Questions.Add(zero = new Question
            {
                Number = "1.3", Concept = "x-intercept of a hyperbola", Marks = 2, Level = 2, Ask = "Calculate the coordinates of C.", Reply = Reply.Point(Zero, 0),
                Slips = { new Slip { Code = "sign-of-q", Typed = () => Point(p + new Fraction(a, q), 0), Help = $"First take `{q}` to the other side of the equation. What happens to its sign?" }, new Slip { Code = "found-y-intercept", Typed = () => Point(0, q - new Fraction(a, p)), Help = "That is where the graph cuts the `y`-axis. At C, `y = 0`." } },
                Working = () => new[] { $"`{g} = 0`", $"`{a} = {-q}({Shift("x", p)})`".Replace("= 1(", "= (").Replace("= -1(", "= -("), $"`x = {z}`, so `C({z} ; 0)`" },
                Show = Look("The tap at C is on the graph and on the x-axis. How large is y on the x-axis?"), Prove = Look($"Put x = {Say(Zero.Value)} into g(x): you get 0.", at: Zero.Value)
            });
            Questions.Add(sign = new Question
            {
                Number = "1.4", Concept = "Where a hyperbola is above or below the x-axis", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = $"For which values of `x` is `g(x) {less} 0`?", Reply = Reply.Interval(Part(z, Zero.Value, between)),
                Follow = () => After(zero, s => { double v = Pair(s).x; return Math.Abs(v - p) < 1e-9 ? null : Reply.Interval(Part(Num(v, 6), v, between)); }),
                Slips =
                {
                    new Slip { Code = "forgot-the-asymptote", Typed = () => (Zero.Value < p) == between ? $"x >= {z}" : $"x <= {z}", Help = "You have the right end at C. But the graph has two parts, and it jumps at the path." },
                    new Slip { Code = "asymptote-included", Typed = () => Part(z, Zero.Value, between).Replace($"x < {p}", $"x <= {p}").Replace($"{p} < x", $"{p} <= x").Replace($"x > {p}", $"x >= {p}"), Help = "Is there a point of the graph on the path?" },
                    new Slip { Code = "wrong-side", Typed = () => Part(z, Zero.Value, !between), Help = $"There `g(x)` is {(under ? "positive" : "negative")}. Look at the flowers {(under ? "below" : "above")} the pipe." },
                    new Slip { Code = "equal-left-out", Typed = () => Part(z, Zero.Value, between, false), Help = "What is `g(x)` at C? Does the sign in the question allow this?" }
                },
                Working = () => new[] { $"The graph must be {(under ? "below" : "above")} the `x`-axis, or on it.", $"It crosses the `x`-axis at `x = {z}`, and it changes from one part to the other at the asymptote `x = {p}`.", $"{(between ? "Between them" : "Outside them")}: {string.Join(" or ", Part(z, Zero.Value, between).Split(new[] { " or " }, StringSplitOptions.None).Select(t => $"`{t}`"))}" },
                Show = Look($"The pipe is the x-axis. Find all the flowers {(under ? "below" : "above")} the pipe. Look at both parts of the bed.", true), Prove = Look($"The green parts of the x-axis lie {(under ? "above" : "below")} or on the flowers that you need.", true, Bars)
            });
            Questions.Add(axis = new Question
            {
                Number = "1.5", Concept = "Axis of symmetry of a hyperbola", Marks = 2, Level = 2, Ask = $"Determine the equation of the axis of symmetry of `g` that has a {(S > 0 ? "positive" : "negative")} gradient. Write it in the form `y = mx + c`.", Reply = Reply.Equation(Fold1, "y"),
                Follow = () => After(middle, s => { var m = Pair(s); return Reply.Equation($"y = {(S > 0 ? "" : "-")}(x - ({Num(m.x)})) + ({Num(m.y)})", "y"); }),
                Slips = { new Slip { Code = "other-axis", Typed = () => $"y = {Sum((-S, "x"), (q + S * p, ""))}", Help = "That is the other axis of symmetry. Which gradient does the question ask for?" }, new Slip { Code = "forgot-the-shift", Typed = () => S > 0 ? "y = x" : "y = -x", Help = "The axis of symmetry goes through M, and not through the origin." }, new Slip { Code = "sign-of-c", Typed = () => $"y = {Sum((S, "x"), (S * p - q, ""))}", Help = "The gradient is right. Substitute M again to find `c`." } },
                Working = () => new[] { $"The gradient is `{S}`, and the axis goes through `M{Point(p, q)}`.", $"`{q} = {(S > 0 ? "" : "-")}({p}) + c`, so `c = {q - S * p}`", $"`{Fold1}`" },
                Show = Look("Think of folding the plan, so that one path falls exactly on the other one. Through which point does the fold go?", true), Prove = Look("The purple line is the fold. Each flower on one side has a partner on the other side, at the same distance.", true, () => { fold.Visible = true; Mirror((s, t) => { double d = S * (t - q) - (s - p); return (s + d, t - S * d); }, 1.3 * k, 1.65 * k, 2 * k); })
            });
            Questions.Add(nearest = new Question
            {
                Number = "1.6", Concept = "The point nearest to M", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = $"A is the point on the graph of `g`, with `x > {p}`, that is closest to M. Calculate the coordinates of A.", Reply = Reply.Point(p + k, q + S * k),
                Slips = { new Slip { Code = "other-branch", Typed = () => Point(p - k, q - S * k), Help = $"That point is just as close to M, but it is on the other part of the graph. A has `x > {p}`." }, new Slip { Code = "forgot-the-shift", Typed = () => Point(k, S * k), Help = "You measured from the origin. Start at M." }, new Slip { Code = "forgot-the-root", Typed = () => Point(p + k * k, q + S * k * k), Help = $"Solve `(x - {Sub(p)})^2 = {k * k}`. You still have to take the square root." } },
                Working = () => new[] { "A lies on the axis of symmetry of question 1.5.", $"`{g} = {Sum((S, "x"), (q - S * p, ""))}`, so `({Shift("x", p)})^2 = {k * k}`", $"`x = {p} + {k} = {p + k}`, because `x > {p}`", $"`y = {(S > 0 ? "" : "-")}({p + k}) {(q - S * p == 0 ? "" : Term(q - S * p))} = {q + S * k}`, so `A{Point(p + k, q + S * k)}`" },
                Show = Look($"The red line goes from M to the visitor. Walk along the right-hand part of the bed. Where is the red line shortest?", true, () => reach.Visible = true, p + 6), Prove = Look($"The visitor stands at A, {Fixed(k * Math.Sqrt(2), 2)} units from M. The red line lies exactly on the axis of symmetry.", true, () => reach.Visible = fold.Visible = true, p + k)
            });
            string h = $"g(x {Term(u)}) {Term(w)}";
            Questions.Add(moved = new Question
            {
                Number = "1.7", Concept = "Asymptotes after a translation", Marks = 2, Level = 2, Ask = $"The gardener moves the whole plan, and `h(x) = {h}`. Write down the coordinates of N, the point where the asymptotes of `h` cross.", Reply = Reply.Point(p - u, q + w),
                Follow = () => After(middle, s => { var m = Pair(s); return Reply.Point($"({Num(m.x - u)} ; {Num(m.y + w)})"); }),
                Slips = { new Slip { Code = "shift-direction", Typed = () => Point(p + u, q + w), Help = $"In `h`, the bottom of the fraction is `x {Term(u)} {Term(-p)}`. Which `x` makes it 0?" }, new Slip { Code = "shift-up-or-down", Typed = () => Point(p - u, q - w), Help = $"`{Term(w)}` is outside the brackets, so it changes the height directly." } },
                Working = () => new[] { $"`x {Term(u)}` moves the graph {Math.Abs(u)} {Units(u)} to the {(u > 0 ? "left" : "right")}: `x = {p} {Term(-u)} = {p - u}`", $"`{Term(w)}` moves it {Math.Abs(w)} {Units(w)} {(w > 0 ? "up" : "down")}: `y = {q} {Term(w)} = {q + w}`", $"`N{Point(p - u, q + w)}`" },
                Show = Look("Every point of the plan moves by the same step. So M moves in the same way as the flowers. Which number moves it left or right, and which one moves it up or down?", true), Prove = Look("The dashed pink graph is h. It is the same hyperbola in another place, with its own asymptotes.", true, () => show = 1)
            });
            var wrong = new[] { "Reflection in the `x`-axis", "Reflection in the `y`-axis", $"Reflection in the line `{Fold1}`" };
            Questions.Add(mirror = new Question
            {
                Number = "1.8", Concept = "Which reflection keeps the asymptotes", Marks = 2, Level = 4, Ask = $"A new flower bed is planted in the two empty corners. It is the graph of `k(x) = {Hyp(-a, p, q)}`. Which transformations change the graph of `g` into the graph of `k`? Choose ALL the right answers.",
                Options = new[] { $"Reflection in the line `y = {q}`", $"Reflection in the line `x = {p}`" }.Concat(wrong).ToArray(), Rights = new[] { 0, 1 },
                Why = $"`k` has the same asymptotes as `g`, so the mirror must be one of the asymptotes. A reflection in the line `y = {q}` changes the sign of `{Math.Abs(a)}/({Shift("x", p)})` and nothing else. A reflection in the line `x = {p}` gives the same graph.",
                Slips = { new Slip { Option = 2, Code = "reflected-in-x-axis", Help = $"This also moves the asymptote `y = {q}` to `y = {-q}`." }, new Slip { Option = 3, Code = "reflected-in-y-axis", Help = $"This also moves the asymptote `x = {p}` to `x = {-p}`." }, new Slip { Option = 4, Code = "reflected-in-own-axis", Help = "This is an axis of symmetry of `g`. The graph falls on itself." } },
                Show = Look("The dashed pink graph is k. It has the same two asymptotes as g. Where can you put a mirror, so that g falls on k and the paths stay where they are?", true, () => show = 2), Prove = Look($"Each flower of g has a partner on k, straight across the path y = {Say(q)}. The other path is a mirror too.", true, () => { show = 2; Mirror((s, t) => (s, 2 * q - t), k * 0.8, k * 1.5, k * 2.4); })
            });
            int m = -p * c, y0 = q + c;
            Questions.Add(new Question
            {
                Number = "1.9", Concept = "Equation of a hyperbola from its asymptotes and a point", Marks = 4, Level = 3,
                Ask = $"A third flower bed lies between the same two paths, so its graph has the same asymptotes as `g`. It cuts the `y`-axis at `(0 ; {y0})`. Its graph is `r(x) = m/(x + s) + t`. Determine the values of `m`, `s` and `t`, and write down the equation of `r`.",
                Reply = Reply.Expression($"r(x) = {Hyp(m, p, q)}"),
                Slips =
                {
                    new Slip { Code = "sign-of-p", Typed = () => $"r(x) = {Hyp(m, -p, q)}", Help = $"The vertical asymptote is `x = {p}`. It comes from `x + s = 0`, so what is `s`?" },
                    new Slip { Code = "intercept-on-top", Typed = () => $"r(x) = {Hyp(y0, p, q)}", Help = $"`{y0}` is the height where `x = 0`. Substitute the point `(0 ; {y0})` to find `m`." },
                    new Slip { Code = "forgot-q", Typed = () => $"r(x) = {Hyp(-p * y0, p, q)}", Help = $"Take `{q}` into account before you solve for `m`: `{y0} = m/({-p}) {Term(q)}`." }
                },
                Working = () => new[] { $"Same asymptotes: `x = {p}` and `y = {q}`, so `s = {-p}` and `t = {q}`.", $"`(0 ; {y0})` is on the graph: `{y0} = m/(0 {Term(-p)}) {Term(q)}`", $"`m/({-p}) = {c}`, so `m = {m}`", $"`r(x) = {Hyp(m, p, q)}`" },
                Show = Look("The third bed lies between the same two paths. So you already know the asymptotes. Which point of the new bed is given?", true)
            });
        }
        static string Units(int n) => Math.Abs(n) == 1 ? "unit" : "units";
        void Bars()
        {
            bool between = under == q > 0; double z = Zero.Value, lo = Math.Min(z, p), hi = Math.Max(z, p); bars[0].Visible = true; bars[1].Visible = !between;
            if (between) bars[0].To((lo, 0), (hi, 0)); else { bars[0].To((p - SideX, 0), (lo, 0)); bars[1].To((hi, 0), (p + SideX, 0)); }
        }
        /// <summary>Lines from three places on each part of the graph to their images.</summary>
        void Mirror(Func<double, double, (double, double)> image, params double[] at)
        { for (int i = 0; i < 6; i++) { double v = p + (i < 3 ? 1 : -1) * at[i % 3]; var to = image(v, G(v)); pairs[i].To((v, G(v)), to); pairs[i].Visible = true; } }
    }
}
