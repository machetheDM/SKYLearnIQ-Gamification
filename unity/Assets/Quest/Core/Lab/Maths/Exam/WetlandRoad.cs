using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Two wetlands on a map: their banks are the two parts of f(x) = a/(x − p) + q. The old road g goes through the water, and the learner slides
    /// the new road y = mx + k between the wetlands. The ranger on the bank shows heights: f(x), g(x), and a/(x − p).
    /// </summary>
    public class WetlandRoad : MathsProblem
    {
        const string Bank = "1D4ED8", Old = "7C3AED", New = "B45309", Fold = "BE185D", Rise = "DC2626", Good = "10B981", InkF = "7DB4FF", InkG = "C4A5FD", InkNew = "FBBF24"; const double SideX = 9, SideY = 6.5;
        int a, p, q, z, n, s, t, c0; bool up; Fraction m;                  // K(z ; 0) and N(0 ; n) are the intercepts; a·m = −s²; y = ±x + c0 is moved t units
        int S => Math.Sign(a); int C => q - S * p; Fraction Mg => new Fraction(n, z); Fraction Mid => q - m * p; Fraction K1 => Mid - 2 * s; Fraction K2 => Mid + 2 * s;
        double F(double x) => a / (x - p) + q; double G(double x) => Mg.Value * (x - z); double R(double x) => m.Value * x + k.Value;
        string TextF => Hyp(a, p, q); string TextG => Sum((Mg, "x"), (-n, "")); string Axis => Line(C); string Line(int c) => $"y = {Sum((S, "x"), (c, ""))}";
        static string Hyp(int a, int p, int q) => $"{(a < 0 ? "-" : "")}{Math.Abs(a)}/({Shift("x", p)}) {(q < 0 ? "-" : "+")} {Math.Abs(q)}";

        Plane plane; Shape oldRoad, newRoad; Curve bank, minus; Outline edgeX, edgeY, old, road, start, fold, link, one, two; readonly Outline[] bars = new Outline[2], limits = new Outline[2]; Spot sK, sN, sImage; Name nameF, nameG, nameR; Prop person, car; LabChoice mode, view; LabSlider x, k; double last; string built = "";
        Question show, range, shift, image, half, miss, sum; int arrows;    // what the arrows at the ranger are: 0 nothing, 1 a/(x − p), 2 f(x) and g(x)

        public override string Id => "exam-functions-hyperbola-line";
        public override string Title => "The road between two wetlands";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "The banks of two wetlands are the two parts of a hyperbola. Find its equation, reflect a point in its axis of symmetry, and find where a straight road can pass without touching the water.";
        public override string[] Problem => new[]
        {
            "Two wetlands near Wakkerstroom have dry grassland between them, where blue cranes feed. On a map, the banks of the wetlands are the two parts of the graph of `f(x) = a/(x - p) + q`. 1 unit is 50 m.",
            $"The domain of `f` is `x elem RR`, `x != {p}`. The graph of `f` cuts the `x`-axis at `K({z} ; 0)` and the `y`-axis at `N(0 ; {n})`.",
            $"The old road is the straight line `g(x) = {TextG}`. It goes through K, so a part of it is under water. A new straight road must stay on the dry ground between the two wetlands."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 5", "NSC November 2024 P1, question 5", "NSC November 2023 P1, question 5", "NSC May/June 2023 P1, question 4.2", "NSC November 2022 P1, question 4.1", "NSC May/June 2022 P1, question 5" };
        public override string Model => "The bank of a real wetland is not a perfect curve, and it moves when it rains. A line in Mathematics has no width, but a road does, so a real road must stay further away from the water. The person, the car and the cranes are drawn larger than they are.";
        public override string[] DataSheet => new[] { "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`Delta = b^2 - 4ac`" };

        void Choose()
        {
            var all = new List<(int, int, int, int, int, int, Fraction)>(); var papers = new[] { (-3, -2, 1), (-6, -2, -1), (-3, 1, -2), (4, 1, 2), (1, 1, 2), (4, 3, 4), (-4, 3, 8) };
            for (int p = -4; p <= 4; p++) for (int q = -4; q <= 4; q++) for (int z = p - 6; z <= p + 6; z++)
            {
                int a = -q * (z - p); if (p == 0 || q == 0 || z == 0 || z == p || z == 2 * p || p == q || q == Math.Sign(a) * p || a > 0 && z + 2 * (q - p) == 0 || a % p != 0 || Math.Abs(a) > 12 || Math.Abs(z - p) == Math.Abs(q) || papers.Contains((a, p, q))) continue;
                int n = q - a / p; if (n == 0 || Math.Abs(n - q) > 5 || Math.Abs(n + q) > 6 || new Fraction(n, z).Low > 3) continue;
                foreach (var size in new[] { new Fraction(1, 4), new Fraction(1, 2), new Fraction(2, 3), new Fraction(3, 2), 2, 3, 4 })
                {
                    var square = size * Math.Abs(a); if (!square.IsWhole || !IsSquare(square.Top)) continue; int s = (int)Math.Round(Math.Sqrt(square.Top)); var m = a > 0 ? -size : size;
                    if (s / size.Value <= 7 && s <= 5 && (q - m * p).Low <= 2) all.Add((a, p, q, z, n, s, m));
                }
            }
            (a, p, q, z, n, s, m) = all[Random.Next(all.Count)]; up = Random.Next(2) == 0; do t = Random.Next(1, 5) * (Random.Next(2) * 2 - 1); while (C == t || C == Math.Abs(t) || q + S * p == C - t || Math.Abs(q + S * p - C + t) == Math.Abs(t)); c0 = C - t;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamWetland"; plane = new Plane(Scene, p - SideX, p + SideX, q - SideY, q + SideY, 1, 1, new V3(-p, 0, -q), true) { StepX = 1, StepY = 1 };
            oldRoad = Scene.Shape("A8A29E"); foreach (int side in new[] { -1, 1 }) Water(side); newRoad = Scene.Shape("E7D3A8");
            bank = plane.Curve(Bank, F); bank.Pixels = 4.5; edgeX = plane.Line("475569", (p, q - SideY), (p, q + SideY)); edgeY = plane.Line("475569", (p - SideX, q), (p + SideX, q)); edgeX.Dashed = edgeY.Dashed = true; edgeX.Pixels = edgeY.Pixels = 2.5;
            old = plane.Line(Old, Ends(Mg.Value, -n)); road = plane.Line(New); road.Pixels = 4;
            start = plane.Line("0F766E", Ends(S, c0)); start.Dashed = true; fold = plane.Line(Fold, Ends(S, C)); fold.Pixels = 4; link = plane.Line(Rise, (z, 0), (-S * C, S * z + C)); link.Dashed = true; one = plane.Line(Bank); two = plane.Line(Old); one.Arrow = two.Arrow = true; one.Pixels = two.Pixels = 4.5;
            minus = plane.Curve(Old, v => -G(v)); minus.Dashed = true; minus.Pixels = 4; for (int i = 0; i < 2; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; limits[i] = plane.Line(Good, Ends(m.Value, (i == 0 ? K1 : K2).Value)); limits[i].Pixels = 3; limits[i].Dashed = true; }
            sK = plane.Spot("0F172A", z, 0, "K", q > 0 ? -90 : 90); sN = plane.Spot("0F172A", 0, n, "N", p > 0 ? 180 : 0); sImage = plane.Spot(Fold, -S * C, S * z + C, "`K'`", 45);
            double far = p + 6 * S * Math.Sign(z - p) * Math.Sign(q); nameF = plane.Name("`f`", far, F(far), F(far) > q ? -90 : 90, Bank); var e = old.Points.OrderByDescending(w => Math.Abs(w.x - z)).First(); nameG = plane.Name("`g`", e.x + (z - e.x) * 0.12, G(e.x + (z - e.x) * 0.12), 45, Old); nameR = plane.Name("", 0, 0, 45, New);
            Plant(); person = Scene.Add("FunctionsPerson"); person["Shirt"].Colour = "FACC15"; car = Scene.Add("FinanceBakkie"); car.Scale = 0.3;

            mode = Choice("mode", "What do you want to move?", new[] { "The ranger, along the bank", "The new road" }); view = Choice("view", "Look from", new[] { "The hill", "Straight above" });
            x = Slider("x", "The ranger, at `x`", p - 8, p + 8, 0.25, p + 5, "", Walk); x.Visible = () => mode.Index == 0; last = x.Value;
            k = Slider("k", "`k`, where the new road cuts the `y`-axis", K1.Value - 4, K2.Value + 4, 0.5, K1.Value - 2); k.Visible = () => mode.Index == 1; Ask(); k.Format = v => miss.Closed ? Text.Num(v) : "?";
            Formula = () => mode.Index == 1 ? $"`y = col({InkNew} ; {Sum((m, "x"))} + k)`" : $"`f(x) = col({InkF} ; {(show.Closed ? TextF : "a/(x - p) + q")})` and `g(x) = col({InkG} ; {TextG})`";
            Read("The ranger", () => mode.Index == 0 && show.Closed ? $"`{Point(x.Value, F(x.Value))}`" : "–"); ReadAfter(sum, "`f(x) + g(x)`", () => mode.Index == 0 ? Text.Num(F(x.Value) + G(x.Value), 2) : "–");
            Read("Road meets `f`", () => mode.Index == 1 ? Meets(k.Value).ToString() : "–"); Clear(); Message = "Move the ranger along the bank. Then choose the new road, and slide it over the map.";
        }

        /// <summary>How often the new road meets the two banks.</summary>
        int Meets(double at) { double d = Math.Abs(at - Mid.Value) - 2 * s; return Math.Abs(d) < 1e-9 ? 1 : d > 0 ? 2 : 0; }
        /// <summary>The water of one wetland, from the bank to far outside the map.</summary>
        void Water(int side)
        {
            double least = Math.Abs(a) / 16.0; double U(double c) => side * least * Math.Pow(21 / least, c);
            Scene.Shape("6FB3D3", 0.88).Sheet(90, 1, (c, r) => { double u = U(c), v = a / u, end = side * S * 16.01; return new V3(u, 0.03, r < 0.5 == side * S > 0 ? end : v); });
        }
        /// <summary>Reeds along the banks, and cranes that stand in the shallow water.</summary>
        void Plant()
        {
            int i = 0; foreach (int side in new[] { -1, 1 })
            {
                double way = 0, bu = side * Math.Abs(a) / 6.4, bv = a / bu; int birds = 0;
                for (double w = Math.Abs(a) / 6.4; w < 8.8; w += 0.01)
                {
                    double u = side * w, v = a / u, slope = Math.Sqrt(a * a + u * u * u * u), nu = side * Math.Abs(a) / slope, nv = side * S * u * u / slope; way += Math.Sqrt((u - bu) * (u - bu) + (v - bv) * (v - bv)); bu = u; bv = v; if (way < 0.8) continue; way = 0;
                    bool Clash(double cu, double cv) => new[] { (z, 0), (0, n), (-S * C, S * z + C) }.Any(o => Math.Abs(o.Item1 - p - cu) < 0.8 && Math.Abs(o.Item2 - q - cv) < 0.8);
                    if (i++ % 5 == 2 && birds < 2) { double cu = u + nu * 1.3, cv = v + nv * 1.3; if (!Clash(cu, cv)) { Scene.Add("FunctionsExamCrane", cu, 0.02, cv, i * 65 % 360).Scale = 1.1; birds++; } }
                    if (!Clash(u + nu * 0.35, v + nv * 0.35)) Scene.Add("AlgebraExamReeds", u + nu * 0.35, 0, v + nv * 0.35, i * 77 % 360).Scale = 0.55 + i % 3 * 0.1;
                }
            }
        }
        /// <summary>Near the asymptote the bank is outside the map. There the ranger goes over to the other wetland.</summary>
        void Walk()
        {
            double least = Math.Ceiling(Math.Abs(a) / 6.0 * 4) / 4, d = x.Value - p; if (Math.Abs(d) < least - 1e-9) x.Value = p + (last > p ? (x.Value < last ? -least : least) : x.Value > last ? least : -least);
            last = x.Value;
        }
        /// <summary>The part of y = mx + c inside the map.</summary>
        (double, double)[] Ends(double m, double c)
        {
            double u = (q - SideY - c) / m, v = (q + SideY - c) / m, low = Math.Max(p - SideX, Math.Min(u, v)), high = Math.Min(p + SideX, Math.Max(u, v));
            return high > low ? new[] { (low, m * low + c), (high, m * high + c) } : new[] { (p + 0.0, q + 0.0), (p + 0.0, q + 0.0) };
        }
        void Strip(Shape shape, double m, double c, double y)
        { double l = Math.Sqrt(1 + m * m); V3 P(double d) => new V3(d / l, y, m * p + c - q + d * m / l); shape.Strips(new[] { (P(-22), P(22)) }, 0.55, V3.Up); }

        protected override void Pose(double dt)
        {
            plane.Fill(62, 60); if (view.Index == 0) { Scene.Pitch = 42; Scene.Yaw = 6; Scene.Distance *= 1.04; Scene.Target += new V3(0, 0, -0.3); }
            bool drive = mode.Index == 1; double v = x.Value, y = F(v); person.Visible = !drive; person.At = plane.At(v, y); person.Scale = 1.1; newRoad.Visible = road.Visible = car.Visible = drive; string key = $"{k.Value}"; if (built != key) { if (built == "") Strip(oldRoad, Mg.Value, -n, 0.012); Strip(newRoad, m.Value, k.Value, 0.05); road.To(Ends(m.Value, k.Value)); built = key; }
            var ends = road.Points; double cx = Math.Max(ends[0].x, Math.Min(ends[1].x, p)), fx = ends[1].x - (ends[1].x - ends[0].x) * 0.16; car.At = plane.At(cx, R(cx)) + new V3(0, 0.06, 0); car.Turn = new V3(0, -Math.Atan(m.Value) * 180 / Math.PI, 0);
            nameR.Visible = drive; nameR.Text = $"`y = {Sum((m, "x"))} + k`"; nameR.To(fx, R(fx)); nameG.Visible = old.Visible = !drive;
            one.Visible = !drive && arrows > 0; two.Visible = !drive && arrows == 2; one.Colour = arrows == 1 ? Rise : Bank; double off = arrows == 2 ? 0.13 : 0, foot = arrows == 1 ? q : 0; one.To((v - off, foot), (v - off, y)); two.To((v + off, 0), (v + off, G(v))); one.Visible &= Math.Abs(y - foot) > 0.05; two.Visible &= Math.Abs(G(v)) > 0.05 && plane.Inside(v, G(v));
            sImage.Visible = sImage.Name.Visible = image.Closed && fold.Visible;
        }

        void Clear() { arrows = 0; foreach (var o in new Drawn[] { start, fold, link, minus, bars[0], bars[1], limits[0], limits[1] }) o.Visible = false; }
        Action Look(string say, bool above = false, Action also = null, double at = double.NaN) => () => { Clear(); mode.Index = 0; view.Index = above ? 1 : 0; if (!double.IsNaN(at)) x.Value = last = Math.Round(at * 4) / 4; also?.Invoke(); Message = say; };
        Action Road(string say, Fraction at, Action also = null) => () => { Clear(); mode.Index = 1; view.Index = 1; k.Value = Math.Round(at.Value * 2) / 2; also?.Invoke(); Message = say; };
        void Bars(string set)
        {
            var parts = set.Split(new[] { " or " }, StringSplitOptions.None).Select(NumberLine.Read).ToArray();
            for (int i = 0; i < parts.Length; i++) { var on = Enumerable.Range(0, 721).Select(j => p - SideX + j * SideX / 360).Where(parts[i].Has).ToArray(); bars[i].Visible = on.Length > 1; if (on.Length > 1) bars[i].To((on[0], 0), (on[on.Length - 1], 0)); }
        }

        void Ask()
        {
            int d = z - p; string word = t > 0 ? "up" : "down"; int far = Math.Abs(t);
            Questions.Add(show = new Question
            {
                Number = "1.1", Concept = "Equation of a hyperbola from its intercepts", Marks = 5, Level = 2, Ask = $"Show that the equation of `f` is `f(x) = {TextF}`. Tap the lines of the solution in the right order. Two lines do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`x != {p}`, so `p = {p}` and `f(x) = a/({Shift("x", p)}) + q`", $"`K({z} ; 0)`: `0 = a/({z} - {Sub(p)}) + q`, so `a = {Sum((-d, "q"))}`", $"`N(0 ; {n})`: `{n} = a/(0 - {Sub(p)}) + q`, so `a = {Sum((p, "q"), (-p * n, ""))}`", $"`{Sum((-d, "q"))} = {Sum((p, "q"), (-p * n, ""))}`, so `q = {q}`", $"`a = {Num(-d)}({q}) = {a}`, so `f(x) = {TextF}`" },
                    Extra = new[] { $"`x != {p}`, so `p = {-p}` and `f(x) = a/({Shift("x", -p)}) + q`", $"`K({z} ; 0)`: `{z} = a/(0 - {Sub(p)}) + q`, so `a = {Sum((p, "q"), (-p * z, ""))}`" }, Rank = new[] { 0, 1, 1, 2, 3 }
                },
                Why = $"The domain gives `p`. Each intercept gives one equation in `a` and `q`, and two equations are enough to find two unknown numbers.",
                Show = Look("You know three facts: the dashed line where x is not allowed, the point K and the point N. Each fact gives one step.", true), Prove = Look($"Put `x = {z}` into the equation, and you get 0. Put `x = 0` into it, and you get `{n}`.", true, null, z)
            });
            Questions.Add(range = new Question
            {
                Number = "1.2", Concept = "Range of a hyperbola", Marks = 1, Level = 1, Ask = "Write down the range of `f`.", Reply = Hinted(Reply.Interval($"y != {q}"), "such as y ≠ 7"),
                Slips = { new Slip { Code = "gave-the-domain", Typed = () => $"y != {p}", Help = "That number belongs to the domain. Which height `y` is never reached?" }, new Slip { Code = "sign-of-q", Typed = () => $"y != {-q}", Help = "Look at the sign in front of the last number in the equation." }, new Slip { Code = "used-x", Typed = () => $"x != {p}", Help = "That is the domain. The range is about `y`." } },
                Working = () => new[] { $"`y elem RR`, `y != {q}`" },
                Show = Look("The banks come closer and closer to the dashed line that runs from left to right. Do they ever reach it?"), Prove = Look($"No point of the banks is at the height y = {Say(q)}. Every other height is there once.")
            });
            Questions.Add(shift = new Question
            {
                Number = "1.3", Concept = "A line shifted to an axis of symmetry", Marks = 2, Level = 2, Ask = $"When the line `{Line(c0)}` is shifted `t` units {word}, it becomes an axis of symmetry of `f`. Calculate the value of `t`.", Reply = Reply.Exact(far),
                Slips = { new Slip { Code = "sign-of-t", Typed = () => $"{-far}", Help = $"The question already says {word}. How many units is it?" }, new Slip { Code = "gave-new-c", Typed = () => $"{C}", Help = "That is the `y`-intercept of the axis of symmetry. How far did the line move?" }, new Slip { Code = "sign-of-p", Typed = () => $"{Math.Abs(q + S * p - c0)}", Help = "Substitute the point where the asymptotes meet. Look at the sign of its `x`-coordinate." } },
                Working = () => new[] { $"An axis of symmetry goes through `{Point(p, q)}`, the point where the asymptotes meet.", $"`{q} = {(S > 0 ? $"{p}" : "-" + Sub(p))} + c`, so `c = {C}`", $"From `{c0}` to `{C}` is `t = {far}` units {word}." },
                Show = Look("The green dashed line is the line of the question. Think of folding the map, so that each bank falls exactly on itself. Through which point must the fold go?", true, () => start.Visible = true), Prove = Look($"The pink line has moved {far} {(far == 1 ? "unit" : "units")} {word}. It goes through the point where the asymptotes meet, and each half of the map is the mirror image of the other half.", true, () => start.Visible = fold.Visible = true)
            });
            Questions.Add(image = new Question
            {
                Number = "1.4", Concept = "Reflection in an axis of symmetry", Marks = 2, Level = 3, Ask = "`K'` is the image of K when K is reflected in the axis of symmetry of question 1.3. Write down the coordinates of `K'`.", Reply = Reply.Point(-S * C, S * z + C),
                Follow = () => { if (!shift.Missed) return null; double c = c0 + Math.Sign(t) * shift.TypedValue; return double.IsNaN(c) ? null : Reply.Point($"({Num(-S * c)} ; {Num(S * z + c)})"); },
                Slips = { new Slip { Code = "reflected-in-y-equals-x", Typed = () => Point(0, S * z), Help = $"That is the image in the line `y = {(S > 0 ? "" : "-")}x`. The axis of symmetry is `{Axis}`." }, new Slip { Code = "reflected-in-asymptote", Typed = () => Point(2 * p - z, 0), Help = "That is the image in the line that runs up and down. The axis of symmetry is a slanting line." }, new Slip { Code = "coordinates-swapped", Typed = () => Point(S * z + C, -S * C), Help = "The numbers are right. Which one is `x` and which one is `y`?" } },
                Working = () => new[] { $"The axis is `{Axis}`. K is {Math.Abs(d)} {Units(d)} {(d > 0 ? "right" : "left")} of the point `{Point(p, q)}` and {Math.Abs(q)} {Units(q)} {(q > 0 ? "below" : "above")} it.", $"The reflection swaps these distances: `K'` is {Math.Abs(q)} {Units(q)} {(-S * q > 0 ? "right" : "left")} of it and {Math.Abs(d)} {Units(d)} {(S * d > 0 ? "above" : "below")} it.", $"`K'{Point(-S * C, S * z + C)}`" },
                Show = Look("Use the axis of symmetry of question 1.3 as a mirror. K' is just as far from it as K, straight across. What happens to the distances from K to the two asymptotes?", true, () => fold.Visible = shift.Closed), Prove = Look("The red line from K to K' crosses the axis of symmetry at 90°, in its middle. K' is also on the bank.", true, () => fold.Visible = link.Visible = true)
            });
            string sign = up ? ">=" : "<=", own = Where(up ? Math.Sign(q) : -Math.Sign(q), (z, false), (p, true)), other = Where(up ? -Math.Sign(q) : Math.Sign(q), (z, false), (p, true));
            Questions.Add(half = new Question
            {
                Number = "1.5", Concept = "An inequality read from a hyperbola", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"Use the graph to determine the values of `x` for which `{a}/({Shift("x", p)}) {sign} {-q}`.", Reply = Reply.Interval(own),
                Slips = { new Slip { Code = "asymptote-included", Typed = () => own.Replace($"< {p}", $"<= {p}").Replace($"> {p}", $">= {p}").Replace($"{p} < x", $"{p} <= x"), Help = $"Can `x` be `{p}`?" }, new Slip { Code = "wrong-side", Typed = () => other, Help = $"Take `{-q}` to the left side. Is the question about `f(x) {sign} 0`, or about the other sign?" }, new Slip { Code = "forgot-the-asymptote", Typed = () => own.Contains($"x <= {z}") ? $"x <= {z}" : $"x >= {z}", Help = "The graph has two parts. Look at both of them." } },
                Working = () => new[] { $"`{a}/({Shift("x", p)}) {sign} {-q}` means `{TextF} {sign} 0`, so `f(x) {sign} 0`.", $"The graph is {(up ? "above" : "below")} the `x`-axis, or on it, for {Each(own)}." },
                Show = Look($"The red arrow is `{a}/({Shift("x", p)})`: the height of the bank above the dashed line, or below it. Where would the arrow end if this number were `{-q}`?", true, () => arrows = 1, p - Math.Sign(d) * Math.Max(1, Math.Abs(a) / 3.0)), Prove = Look($"The height `{-q}` from the dashed line is the `x`-axis. On the green parts of the x-axis the bank is {(up ? "above it" : "below it")}, or on it.", true, () => Bars(own))
            });
            Fraction b0 = -(m * p + q), k0 = (Fraction)(q * p) - a; string mx = Sum((m, "x")), lim = $"{K1} < k < {K2}";
            Questions.Add(miss = new Question
            {
                Number = "1.6", Concept = "A line that misses a hyperbola", Marks = 5, Level = 3, Uses = new[] { "k" }, Ask = $"The new road is the line `y = {mx} + k`. Calculate the values of `k` for which the new road does NOT touch or cut the graph of `f`.", Reply = Hinted(Reply.Interval(lim), "such as −1 < k < 4"),
                Slips = { new Slip { Code = "ends-included", Typed = () => $"{K1} <= k <= {K2}", Help = "At the ends the road touches a bank at one point. Is this allowed?" }, new Slip { Code = "wrong-sign-of-discriminant", Typed = () => $"k < {K1} or k > {K2}", Help = "There the road cuts a bank at two points. Which sign must `Delta` have if there are no real roots?" }, new Slip { Code = "equal-roots", Typed = () => $"k = {K1} or k = {K2}", Help = "For these values the road touches a bank. For which values does it miss both banks?" } },
                Working = () => new[] { $"`{TextF} = {mx} + k`", $"`{Sum((m, "x^2"))} + ({Sum((1, "k"), (b0, ""))})x + ({Sum((-p, "k"), (k0, ""))}) = 0`", $"There are no real roots, so `Delta < 0`: `({Sum((1, "k"), (b0, ""))})^2 - 4({m})({Sum((-p, "k"), (k0, ""))}) < 0`", $"`{Poly("k", 1, -(K1 + K2), K1 * K2)} < 0`", $"The roots of the left side are `{K1}` and `{K2}`, so `{lim}`." },
                Show = Road($"Slide the new road over the map with k. Count the places where it meets a bank. What does this say about the roots of `f(x) = {mx} + k`?", K1 - 2), Prove = Road($"For `k = {K1}` and `k = {K2}` the road touches a bank: these are the green dashed lines. Between them the road stays dry.", Mid, () => limits[0].Visible = limits[1].Visible = true)
            });
            string all = Where(Math.Sign(n * z), (0, false), (z, false), (p, true)), above = Where(-Math.Sign(n * z), (z, false), (2 * p, false), (p, true));
            Questions.Add(sum = new Question
            {
                Number = "1.7", Concept = "f(x) + g(x) ≥ 0 from the graphs", Marks = 3, Level = 4, Uses = new[] { "x" }, Ask = "Use the graphs of `f` and `g` to determine the values of `x` for which `f(x) + g(x) >= 0`.", Reply = Reply.Interval(all),
                Slips = { new Slip { Code = "compared-f-and-g", Typed = () => above, Help = "That is where `f(x) >= g(x)`. Here you need `f(x) >= -g(x)`. How do you get the graph of `-g`?" }, new Slip { Code = "asymptote-included", Typed = () => all.Replace($"< {p}", $"<= {p}").Replace($"> {p}", $">= {p}").Replace($"{p} < x", $"{p} <= x"), Help = $"Does `f({p})` exist?" }, new Slip { Code = "wrong-side", Typed = () => Where(-Math.Sign(n * z), (0, false), (z, false), (p, true)), Help = "You have the right ends. Test one number, such as an `x` far to the right." }, new Slip { Code = "used-only-the-signs", Typed = () => Where(Math.Sign(q), (z, false), (p, true)), Help = "That is where `f(x) >= 0`. The sum can be positive when one of the two is negative." } },
                Working = () => new[] { "`f(x) + g(x) >= 0` means `f(x) >= -g(x)`. The graph of `-g` is the reflection of `g` in the `x`-axis.", $"K is on the `x`-axis, so `-g` goes through K too. `-g(0) = {n} = f(0)`, so `-g` also goes through N.", $"The graph of `f` is above `-g`, or on it, for {Each(all)}. The asymptote is at `x = {p}`." },
                Show = Look("The blue arrow is f(x) and the purple arrow is g(x). Up is positive and down is negative. Where do the two arrows together make 0?", true, () => arrows = 2, Tall()), Prove = Look("The dashed purple line is −g, the mirror image of g in the x-axis. It cuts f at K and at N. On the green parts of the x-axis, f is above this line.", true, () => { minus.Visible = true; Bars(all); }, 0)
            });
        }
        /// <summary>A place for the ranger where both arrows are long enough to compare.</summary>
        double Tall() => Enumerable.Range(-32, 65).Select(i => p + i * 0.25).Where(v => v != p && plane.Inside(v, F(v)) && plane.Inside(v, G(v)) && Math.Abs(F(v) + G(v)) > 0.4).OrderByDescending(v => Math.Min(Math.Abs(F(v)), Math.Abs(G(v)))).First();
        static string Units(int n) => Math.Abs(n) == 1 ? "unit" : "units";
        static string Each(string set) => string.Join(" or ", set.Split(new[] { " or " }, StringSplitOptions.None).Select(t => $"`{t}`"));
        /// <summary>
        /// Where a product or quotient of factors (x − at) is not negative. Right is its sign to the right of all of them, and it changes at each one. An open
        /// place is an asymptote.
        /// </summary>
        static string Where(int right, params (int at, bool open)[] places)
        {
            var all = places.OrderBy(o => o.at).ToArray(); var parts = new List<string>(); int sign = right; string E(bool open) => open ? "" : "=";
            for (int i = all.Length; i >= 0; i--, sign = -sign)
                if (sign > 0) parts.Insert(0, i == all.Length ? $"x >{E(all[i - 1].open)} {all[i - 1].at}" : i == 0 ? $"x <{E(all[0].open)} {all[0].at}" : $"{all[i - 1].at} <{E(all[i - 1].open)} x <{E(all[i].open)} {all[i].at}");
            return string.Join(" or ", parts);
        }
    }
}
