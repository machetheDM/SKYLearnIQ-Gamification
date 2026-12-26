using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A river that is (x + P)(Q - x)/20 metres deep at x metres from a pole. A boat needs water that is deep enough, and reeds need water that is not too deep.
    /// The water is muddy while the learner moves the boat, so that the scene does not answer the questions.
    /// </summary>
    public class SafeDepth : MathsProblem
    {
        const string Bed = "7C2D12", InkBoat = "B91C1C", InkReed = "047857", LightX = "FBBF24", LightD = "7DB4FF"; const double Tall = 1.35, Front = -0.8, Far = 42, Bank = 0.45; const int Rows = 3;
        int p, q, t, reed, wide, a, b; bool numbers, muddy, sketch, painted, reeds, hideBoat; double need = double.NaN, clock;
        LabSlider x; Plane plane; Curve bed, graph; Outline line; Name lineName, left, right; Region one, two; Prop boat, pole; readonly List<Prop> trees = new List<Prop>(), clumps = new List<Prop>(); Shape soil, grass, front, top; Spot low, high; Question banks, deep, fits;

        int Wide => p + q; double Depth(double v) => (v + p) * (q - v) / 20.0; double Most => Wide * Wide / 80.0; double Needs => t * (Wide - t) / 20.0; double Shallow => reed * (Wide - reed) / 20.0;
        int Low => t - p; int High => q - t; string Rule => $"((x+{p})({q}-x))/20";

        public override string Id => "exam-algebra-safe-depth";
        public override string Title => "Is the river deep enough?";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "A boat needs deep water, and reeds need shallow water. Solve quadratic inequalities to find where each of them can be.";
        public override string[] Problem => new[]
        {
            "A boat with a flat bottom takes visitors along a river near Port St Johns. You look along the river. A striped pole stands in the water.",
            $"At a place `x` metres to the right of the pole, the water is `d` metres deep, with `d = {Rule}`. Places on the left of the pole have a negative `x`.",
            $"The boat is {wide} m wide. Everywhere under its bottom, the water must be at least {Num(Needs)} m deep."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 1", "NSC November 2025 P1, question 1", "NSC May/June 2025 P1, question 1", "NSC November 2024 P1, question 1" };
        public override string Model => "The bottom of a real river is not an exact parabola, and the depth changes with the tide. The depths are drawn a little larger than the distances.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`Delta = b^2 - 4ac`" };

        protected override void Build()
        {
            do { int half = Random.Next(7, 10); p = Random.Next(3, 2 * half - 2); q = 2 * half - p; t = Random.Next(2, 5); reed = Random.Next(1, 3); wide = Random.Next(2, 5); }
            while (p == q || Low == 0 || High == 0 || reed >= t || reed == p || Needs > 2.3 || Shallow > 1.3 || High - wide <= Low + 1 || High - wide == 0);
            do { a = Random.Next(2, 7); b = Random.Next(1, 10); } while (Gcd(a, b) > 1);
            Scene.Room = "AlgebraExamRiver"; soil = Scene.Shape("9A7B55"); grass = Scene.Shape("7BA651"); top = Scene.Shape("5FA8C9", 0.75); front = Scene.Shape("60A5C8", 0.3, true); boat = Scene.Add("AlgebraExamFerry"); pole = Scene.Add("AlgebraExamPole", 0, 0, 0.1);
            for (int i = 0; i < 8; i++) { var s = Scene.Add("AlgebraExamRiverTree", i % 2 == 0 ? -p - 1.8 - i * 0.9 : q + 1.0 + i * 0.95, Bank * Tall, 3 + i * 4.5, i * 77); s.Scale = 1.05 + i % 3 * 0.2; trees.Add(s); }
            for (int i = 0; i < 4 * Rows; i++) { var s = Scene.Add("AlgebraExamReeds"); s.Visible = false; clumps.Add(s); }
            plane = new Plane(Scene, -p - 3, q + 3, -5, 2.6, 1, Tall, new V3(0, 0, Front)) { StepX = 1, StepY = 1, NameY = "" };
            bed = plane.Curve(Bed, Depths); bed.From = -p; bed.To = q; bed.Pixels = 4; graph = plane.Curve("1D4ED8", v => v * (v - 6) * 0.28); graph.Pixels = 4; line = plane.Line(InkBoat); line.Dashed = true; line.Pixels = 2.5; lineName = plane.Name("", 0, 0, 270, InkBoat);
            one = plane.Region("10B981", v => v * (v - 6) * 0.28, -9, 0, 0.45); two = plane.Region("10B981", v => v * (v - 6) * 0.28, 6, 14, 0.45); low = plane.Spot(Bed, 0, 0, "`0`", 225); high = plane.Spot(Bed, 6, 0, $"`{new Fraction(b, a)}`", 315); left = plane.Name("left", 0, 0, 90, "334155"); right = plane.Name("right", 0, 0, 90, "334155");
            Shores(); x = Slider("x", "Left side of the boat, `x`", -Wide, Wide, 0.5, Math.Round((q - p - wide) / 2.0), "m", () => { if (!fits.Closed) muddy = true; hideBoat = sketch = reeds = false; need = double.NaN; }); Ask(); x.Visible = () => banks.Closed && !sketch; Rest();
            Read("Boat", () => $"{wide} m wide, needs {Num(Needs)} m"); ReadAfter(fits, "Least water under it", () => Under < 0 ? "on land" : $"{Num(Under)} m");
            Formula = () => sketch ? $"`{a}x^2 - {(b == 1 ? "" : b + "")}x`" : $"`col({LightD} ; d) = ((col({LightX} ; x)+{p})({q}-col({LightX} ; x)))/20`"; Message = "The water is muddy. You can't see the bottom, but the formula tells you how deep it is.";
        }
        double Depths(double v) => -Depth(v);
        /// <summary>The bottom is a parabola, so the least depth under the boat is at one of its two sides.</summary>
        double Under => Math.Min(Depth(x.Value), Depth(x.Value + wide));
        double Ground(double v) => v <= -p ? Math.Min(Bank, (-p - v) * 0.6) * Tall : v >= q ? Math.Min(Bank, (v - q) * 0.6) * Tall : -Depth(v) * Tall;

        void Shores()
        {
            double edge = Bank / 0.6; var xs = new[] { -40, -p - edge }.Concat(Places(-p, q, 48)).Concat(new[] { q + edge, 40.0 }).ToArray(); soil.Between(_ => -12, Ground, 0, 0, Front + 0.03, Far, xs); var skins = new[] { new[] { -40.0, -p - edge, -p - 0.02 }, new[] { q + 0.02, q + edge, 40.0 } };
            var at = new List<V3>(); var tri = new List<int>(); foreach (var s in skins) { var g = new Shape().Skin(v => Ground(v) + 0.015, Front + 0.02, Far, s); int n = at.Count; for (int i = 0; i < g.Points.Length; i += 3) at.Add(new V3(g.Points[i], g.Points[i + 1], g.Points[i + 2])); tri.AddRange(g.Triangles.Select(k => k + n)); }
            grass.Set(at, tri); top.Set(new[] { new V3(-p, 0, Front + 0.02), new V3(-p, 0, Far), new V3(q, 0, Far), new V3(q, 0, Front + 0.02) }, new[] { 0, 1, 2, 0, 2, 3 });
            var f = new List<V3>(); var ft = new List<int>(); foreach (double v in Places(-p, q, 48)) { int n = f.Count; f.Add(new V3(v, 0, Front + 0.01)); f.Add(new V3(v, Ground(v), Front + 0.01)); if (n > 0) ft.AddRange(new[] { n - 2, n, n - 1, n - 1, n, n + 1 }); } front.Set(f, ft);
        }

        protected override void Pose(double dt)
        {
            clock += dt; bool river = !sketch; double deepest = -Most - 0.9;
            plane.Window(-p - 3, q + 3, deepest, 2.7); if (sketch) plane.Window(-4, 10, -3.6, 5.4); plane.Numbers = river && (numbers || fits.Closed); plane.BoardAlpha = sketch ? 0.94 : 0; plane.Grid = plane.Numbers; plane.TextY = v => v < 0 ? Num(-v) + " m" : ""; plane.StepX = plane.StepY = plane.Numbers ? 1 : 100; plane.Fill(62, 60); Scene.Pitch = sketch ? 0 : 5;
            graph.Visible = sketch; low.Visible = high.Visible = one.Visible = two.Visible = sketch && painted; bed.Visible = river && !muddy; soil.Visible = grass.Visible = top.Visible = front.Visible = pole.Visible = river; foreach (var s in trees) s.Visible = river;
            // Muddy water hides the bottom: then the ground and the water have the same colour under the surface.
            front.Alpha = muddy ? 1 : 0.6; front.Colour = muddy ? "8C7A55" : "7CC4E4"; top.Colour = muddy ? "93865F" : "5FA8C9"; top.Alpha = 0.92; soil.Colour = muddy ? "8C7A55" : "9A7B55";
            boat.Visible = river && !hideBoat; double sway = 0.03 * Math.Sin(clock * 1.7), depth = Needs * Tall; bool aground = fits.Closed && Under < Needs - 1e-9; boat.At = new V3(x.Value, aground ? 0 : sway * 0.5, Front + 0.25);
            boat["Keel"].Scale = new V3(wide, depth, 1); boat["Keel"].Visible = !muddy; boat["Keel"].Colour = aground ? "DC2626" : "0F766E"; boat["Deck"].Scale = new V3(wide, 1, 1); boat["Cabin"].Move = new V3(wide / 2.0, 0, 0);
            left.Visible = right.Visible = river && !muddy && !boat.Visible && !plane.Numbers; left.To(-p - 1.6, 0.7); right.To(q + 1.6, 0.7);
            line.Visible = lineName.Visible = river && !double.IsNaN(need); double y = double.IsInfinity(need) ? Most * (0.92 + 0.22 * Math.Sin(clock * 0.8)) : need; if (line.Visible) { line.Points = new[] { (-p - 2.5, -y), (q + 2.5, -y) }; line.Colour = lineName.Colour = double.IsInfinity(need) || need == Needs ? InkBoat : InkReed; lineName.Text = double.IsInfinity(need) ? "`k` m deep" : Num(need) + " m deep"; lineName.To(q + 1, -y); lineName.Side = 270; }
            for (int i = 0; i < clumps.Count; i++)
            {
                var s = clumps[i]; s.Visible = river && reeds; int side = i / Rows; if (!s.Visible) continue;
                double along = reed * (side % 2 == 0 ? 0.25 : 0.75), at = side < 2 ? -p + along : q - along, d = Depth(at) * Tall; s.At = new V3(at, -d, Front + 0.5 + i % Rows * 1.3); s["Reeds"].Scale = new V3(1, d + 1.5, 1); s.Turn = new V3(0, 0, 1.5 * Math.Sin(clock * 1.1 + i));
            }
        }
        void Rest() { numbers = sketch = painted = reeds = hideBoat = false; need = double.NaN; muddy = !fits.Closed; }
        Action Look(string say, Action set) => () => { Rest(); set(); Message = say; };

        void Ask()
        {
            int s = q - p, c = p * q - (int)Math.Round(20 * Needs), cr = p * q - (int)Math.Round(20 * Shallow); string A = $"(x + {p})", B = $"({q} - x)", N = Num(Needs), H = Num(Shallow);
            Questions.Add(banks = new Question
            {
                Number = "1.1", Concept = "Where the product is zero", Marks = 2, Level = 1, Ask = "At the two banks the water is 0 m deep. Calculate the values of `x` at the banks.", Reply = Reply.Values(Roots(-p, q)),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(p, -q), Help = "Put your values into the two brackets. Which `x` makes each bracket 0?" } },
                Working = () => new[] { $"`{A}{B} = 0`", $"`x + {p} = 0` or `{q} - x = 0`", $"`{Roots(-p, q)}`" },
                Show = Look("Look at the two places where the water ends. There `d = 0`. When is a product equal to 0?", () => { muddy = false; hideBoat = true; }), Prove = Look($"The river goes from `x = {-p}` to `x = {q}`. The pole stands at `x = 0`.", () => { numbers = true; })
            });
            Questions.Add(deep = new Question
            {
                Number = "1.2", Concept = "Deep enough: a negative x²", Marks = 4, Level = 2, Ask = $"For which values of `x` is the water at least {N} m deep?", Reply = Reply.Interval($"{Low} <= x <= {High}"),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"x <= {Low} or x >= {High}", Help = "Your two numbers are right. When you multiply an inequality by `-1`, its sign turns around. Is the water deep in the middle or near the banks?" }, new Slip { Code = "signs-of-roots", Typed = () => $"{-High} <= x <= {-Low}", Help = "Check your factors. Which `x` makes each bracket 0?" }, new Slip { Code = "used-zero", Typed = () => $"{-p} <= x <= {q}", Help = $"That is where there is water. Now the depth must be at least {N} m, and not 0." } },
                Working = () => new[] { $"`{A}{B} >= {Num(20 * Needs)}`", $"`{Poly("x", 1, -s, -c)} <= 0`: we multiplied by `-1`, so the sign turned around.", $"`{Factor("x", Low)}{Factor("x", High)} <= 0`, with the critical values {Num(Low).Replace("-", "−")} and {Num(High).Replace("-", "−")}", $"`{Low} <= x <= {High}`" },
                Show = Look($"The dashed line is {N} m under the surface. Where is the bottom of the river on or below this line?", () => { muddy = false; hideBoat = true; need = Needs; }), Prove = Look($"Between `x = {Low}` and `x = {High}` the bottom is on or below the dashed line.", () => { muddy = false; hideBoat = numbers = true; need = Needs; })
            });
            Questions.Add(fits = new Question
            {
                Number = "1.3", Concept = "The whole boat must fit", Marks = 2, Level = 3, Ask = $"The boat is {wide} m wide. Let `x` be the position of the left side of its bottom. For which values of `x` is the water deep enough under the whole boat?", Reply = Reply.Interval($"{Low} <= x <= {High - wide}"),
                Follow = () => After(deep, w => { var r = NumberLine.Read(w).Pieces; return r.Count == 1 && !double.IsInfinity(r[0].Low) && !double.IsInfinity(r[0].High) && r[0].High - wide > r[0].Low ? Reply.Interval($"{Num(r[0].Low)} {(r[0].WithLow ? "<=" : "<")} x {(r[0].WithHigh ? "<=" : "<")} {Num(r[0].High - wide)}") : null; }),
                Slips = { new Slip { Code = "left-side-only", Typed = () => $"{Low} <= x <= {High}", Help = $"Put the left side at `x = {High}`. Where is the right side of the boat then?" }, new Slip { Code = "both-ends-moved", Typed = () => $"{Low + wide} <= x <= {High - wide}", Help = "Put the left side at the first place that is deep enough. Is the right side in deep water too?" } },
                Working = () => new[] { $"The left side is at `x` and the right side is at `x + {wide}`.", $"`x >= {Low}` and `x + {wide} <= {High}`", $"`{Low} <= x <= {High - wide}`" },
                Show = Look("The left side of the boat is at `x`. Where is its right side? Both sides must be in water that is deep enough.", () => { muddy = false; x.Value = Math.Round((q - p - wide) / 2.0); need = Needs; }), Prove = Look($"With its left side at `x = {High - wide}`, the right side is at {High}. There the bottom of the boat just touches the ground.", () => { x.Value = High - wide; need = Needs; })
            });
            int rl = reed - p, rh = q - reed;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Outside the critical values, but in the river", Marks = 4, Level = 3, Ask = $"Reeds grow at every place in the river where the water is at most {H} m deep. For which values of `x` do reeds grow? The two banks, where `d = 0`, belong to the river.", Reply = Reply.Interval($"{-p} <= x <= {rl} or {rh} <= x <= {q}"),
                Slips = { new Slip { Code = "forgot-the-context", Typed = () => $"x <= {rl} or x >= {rh}", Help = "That solves the inequality. But how far does the river go to the left and to the right?" }, new Slip { Code = "between-the-roots", Typed = () => $"{rl} <= x <= {rh}", Help = "Your two numbers are right. Is the shallow water in the middle of the river?" }, new Slip { Code = "bank-left-out", Typed = () => $"{-p} < x <= {rl} or {rh} <= x < {q}", Help = "The two banks belong to the river. Which sign do you need there?" } },
                Working = () => new[] { $"`{A}{B} <= {Num(20 * Shallow)}`", $"`{Poly("x", 1, -s, -cr)} >= 0`", $"`{Factor("x", rl)}{Factor("x", rh)} >= 0`, so `x <= {rl}` or `x >= {rh}`", $"The river goes from `x = {-p}` to `x = {q}`.", $"`{-p} <= x <= {rl}` or `{rh} <= x <= {q}`" },
                Show = Look($"The dashed line is now {H} m under the surface. In which parts of the river is the bottom on or above this line?", () => { muddy = false; hideBoat = true; need = Shallow; }), Prove = Look("The reeds grow in the shallow water near the two banks.", () => { muddy = false; hideBoat = numbers = reeds = true; need = Shallow; })
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Don't divide an inequality by x", Marks = 4, Level = 2, Ask = $"This is another inequality. Solve for `x`: `{a}x^2 > {(b == 1 ? "" : b + "")}x`.", Reply = Reply.Interval($"x < 0 or x > {new Fraction(b, a)}"),
                Slips = { new Slip { Code = "divided-by-x", Typed = () => $"x > {new Fraction(b, a)}", Help = $"You divided by `x`, but `x` can be negative or 0. Test `x = -1`: is `{a} > -{b}`?" }, new Slip { Code = "between-the-roots", Typed = () => $"0 < x < {new Fraction(b, a)}", Help = "Your two numbers are right. Test `x = -1` in the inequality." }, new Slip { Code = "fraction-upside-down", Typed = () => $"x < 0 or x > {new Fraction(a, b)}", Help = $"Solve `{Bracket(a, -b)} = 0` again. By which number do you divide?" } },
                Working = () => new[] { $"`{Sum((a, "x^2"), (-b, "x"))} > 0`", $"`x{Bracket(a, -b)} > 0`", $"The critical values are 0 and `{new Fraction(b, a)}`.", $"`x < 0` or `x > {new Fraction(b, a)}`" },
                Show = Look($"This is a sketch of `y = {Sum((a, "x^2"), (-b, "x"))}`, without numbers. First make one side of the inequality 0. Where is the graph above the x-axis?", () => sketch = true), Prove = Look("The graph is above the x-axis at the green places, on both sides.", () => sketch = painted = true)
            });
            string K = Num(Most); int m = (q - p) / 2;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "An inequality without a solution", Marks = 3, Level = 4, Ask = $"A larger boat needs water that is at least `k` metres deep. It finds no place in this river where `{Rule} >= k`. Calculate the values of `k`.", Reply = Reply.Interval($"k > {K}"),
                Slips = { new Slip { Code = "equal-counts", Typed = () => $"k >= {K}", Help = $"The river is exactly {K} m deep at one place. Is that deep enough if `k = {K}`?" }, new Slip { Code = "still-possible", Typed = () => $"k < {K}", Help = "For those values there is a place that is deep enough. Read the question again." }, new Slip { Code = "forgot-the-20", Typed = () => $"k > {Wide * Wide / 4}", Help = "That is the largest value of the top of the fraction. Divide by 20 too." } },
                Working = () => new[] { $"The deepest place is in the middle of the river: `x = ({-p} + {q})/2 = {m}`.", $"`d = (({m}+{p})({q}{(m < 0 ? $"+{-m}" : $"-{m}")}))/20 = {K}`", $"No place is `k` metres deep if `k > {K}`.", $"Or: `{Poly("x", 1, -s, -p * q)} + 20k <= 0` has no solution if `Delta = {4 * p * q + s * s} - 80k < 0`." },
                Show = Look("The dashed line goes up and down. When does the river have no place that is deep enough?", () => { muddy = false; hideBoat = true; need = double.PositiveInfinity; }), Prove = Look($"The deepest place is {K} m deep, at `x = {m}`.", () => { muddy = false; hideBoat = numbers = true; need = Most; })
            });
        }
    }
}
