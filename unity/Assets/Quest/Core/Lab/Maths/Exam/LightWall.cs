using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two strips of light on the wall of a school hall: a cubic f and its own derivative. The turning points of f are at m − d and m + d, so the point of inflection is at x = m.
    /// With R = d² + 1 and t = x − m − 1, f(x) − f′(x) = a(t³ − 3Rt − 2) + f(m), so the longest string between the strips hangs at t = √R or at t = −√R. At one end of the interval the strips meet.
    /// There are no numbers on the axes until the learner has calculated the turning points and the point of inflection.
    /// </summary>
    public class LightWall : MathsProblem
    {
        const string Blue = "1D4ED8", Red = "DC2626", String = "7C3AED", Ruler = "0F172A", Up = "047857", Down = "BE123C", InkF = "7DB4FF", InkD = "F87171"; const double Wide = 14.5, High = 10.2;
        int a, d, m, h, e, u, v, sign, left; bool rise;                                                    // h = f(m). e: the place of question 1.2. The strings hang from x = u to x = v. sign: 1 when f lies above f′ there
        int R => d * d + 1; int B => -3 * a * m; int C => 3 * a * (m * m - d * d); int D => h - a * (m * m * m - 3 * d * d * m); int Slope => -3 * a * d * d; int Cut => h - Slope * m;
        double F(double x) { double t = x - m; return a * (t * t * t - 3 * d * d * t) + h; } double D1(double x) => 3 * a * ((x - m) * (x - m) - d * d); int F(int x) => (int)Math.Round(F((double)x)); int D1(int x) => (int)Math.Round(D1((double)x)); int D2(int x) => 6 * a * (x - m);
        double Longest => m + 1 + left * Math.Sqrt(R); double OtherPlace => m + 1 - left * Math.Sqrt(R); double Gap(double x) => sign * (F(x) - D1(x)); double Most => Gap(Longest);
        /// <summary>The longest string as p + q√R.</summary>
        string Surd => Sum((sign * (h - 2 * a), ""), (-2 * a * R * left * sign, $"sqrt({R})"));
        string TextF => Poly("x", a, B, C, D); string TextD => Poly("x", 3 * a, 2 * B, C); string TextDD => Poly("x", 6 * a, 2 * B); string TextGap => Poly("x", sign * a, sign * (B - 3 * a), sign * (C - 2 * B), sign * (D - C)); string TextSlope => Poly("x", sign * 3 * a, sign * 2 * (B - 3 * a), sign * (C - 2 * B)); string TextLine => Poly("x", Slope, Cut);

        Plane plane; Curve f, slope, bowl, dome; Outline ruler, joint, rail, main; readonly Outline[] bars = new Outline[2], drops = new Outline[2]; readonly List<(Outline line, double x)> strings = new List<(Outline, double)>(); Region between; Spot walker, top, foot, bend, place; Name nameF, nameD, nameUp, nameDown, nameLong; Handle grip;
        LabChoice mode; LabSlider x, w; Question increasing, hollow, inflection, tangent, longest; double x0, x1, y0, y1; bool bent, shown, straight;

        public override string Id => "exam-calculus-cubic-concave";
        public override string Title => "Two strips of light";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Use the first and the second derivative to describe the shape of a cubic graph and to find its point of inflection. Then find the largest vertical distance between the graph and its own derivative.";
        public override string[] Problem => new[]
        {
            "Naledi's class decorates the outside wall of their school hall in Upington for the matric farewell. They draw axes on the wall, and bend two strips of lights into the shape of graphs.",
            $"The blue strip is the graph of `f(x) = {TextF}`. The red strip is the graph of its derivative, `f'(x)`.",
            "The blue strip is made of two pieces. A stiff connector joins them at the point of inflection of `f`, because the strip does not bend there.",
            $"Vertical strings of small lights hang between the two strips, for `{u} < x < {v}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 8.3", "NSC May/June 2025 P1, question 9.3", "NSC May/June 2025 P1, question 9.5", "NSC November 2023 P1, question 8.4", "NSC May/June 2022 P1, question 9.3", "NSC May/June 2022 P1, question 9.4" };
        public override string Model => "A unit on the `x`-axis is drawn longer than a unit on the `y`-axis, so slopes on the wall look less steep than they are. A real string of lights hangs straight down only when its lower end is fixed or heavy.";
        public override string[] DataSheet => new[] { "Concave up: `f''(x) > 0`. Concave down: `f''(x) < 0`", "`y - y_1 = m(x - x_1)`" };

        void Choose()
        {
            while (true)
            {
                d = Random.Next(3) == 0 ? 2 : 1; a = (Random.Next(2) * 2 - 1) * (d == 1 ? 1 + Random.Next(2) : 1); m = Random.Next(7) - 3; if (m == 0 || d == 1 && Math.Abs(a) == 1 && m > 1) continue;       // papers have the last ones, with other heights
                left = Random.Next(2) * 2 - 1; int meet = Random.Next(7) - 3; bool first = Random.Next(2) == 0; int wide = 2 + Random.Next(3), from = first ? meet : meet - wide;
                double Shape(double t) => a * (t * t * t - 3 * R * t - 2); h = -(int)Shape(meet); u = m + 1 + from; v = u + wide; double here = left * Math.Sqrt(R), at = Shape(here) + h; sign = Math.Sign(at);
                if (h == 0 || Math.Abs(h) > 24 || here < from + 0.35 || here > from + wide - 0.35 || -here > from - 0.2 && -here < from + wide + 0.2 || Math.Abs(at) < 4) continue;
                if (Enumerable.Range(1, wide * 20 - 1).Any(i => sign * (Shape(from + i / 20.0) + h) < 0.02) || D == 0 || Cut == 0 || D == C || h == Slope) continue;
                e = d == 2 && Random.Next(2) == 0 ? m + 1 : m - d - 1; if (F(e) == 0) continue; rise = Random.Next(2) == 0;
                x0 = Math.Min(Math.Min(m - d - 1.3, u - 0.5), -0.8); x1 = Math.Max(Math.Max(m + d + 1.3, v + 0.5), 0.8);
                var all = Enumerable.Range(0, 41).SelectMany(i => new[] { F(m - d - 1 + (2 * d + 2) * i / 40.0), F(u + (v - u) * i / 40.0), D1(u + (v - u) * i / 40.0) }).Append(0).Append(Slope).ToArray(); double low = all.Min(), high = all.Max(), pad = 0.1 * (high - low) + 0.5; y0 = low - pad; y1 = high + pad; if (y1 - y0 < 64) break;                                          // a taller wall makes the bends of the strip too small
            }
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusExamHallWall"; double ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, -(y0 + y1) / 2 * uy, 0)) { StepX = 1, BoardAlpha = 0.72, Board = "FFFDF6" };
            between = plane.Region("C4B5FD", F, u, v, 0.35); between.Under = D1; slope = plane.Curve(Red, D1); f = plane.Curve(Blue, F); slope.Pixels = f.Pixels = 6;
            bowl = plane.Curve(Up, F); dome = plane.Curve(Down, F); bowl.Pixels = dome.Pixels = 7; (a > 0 ? bowl : dome).From = (a > 0 ? dome : bowl).To = m;
            for (int i = 0; i < 2; i++) { bars[i] = plane.Line("F59E0B"); bars[i].Pixels = 9; double at = i == 0 ? m - d : m + d; drops[i] = plane.Line("64748B", (at, F(at)), (at, 0)); drops[i].Dashed = true; drops[i].Pixels = 2.5; }
            double lo = m - d, hi = m + d; if (a > 0 == rise) { bars[0].To((x0, 0), (lo, 0)); bars[1].To((hi, 0), (x1, 0)); } else bars[0].To((lo, 0), (hi, 0));
            for (double at = u + 0.25; at < v - 0.1; at += 0.25) { var line = plane.Line("A78BFA", (at, F(at)), (at, D1(at))); line.Dashed = true; line.Pixels = 2.5; strings.Add((line, at)); }
            rail = plane.Line("92400E", plane.Ends(m, h, Slope)); rail.Pixels = 4; ruler = plane.Line(Ruler); ruler.Pixels = 4; joint = plane.Line("475569"); joint.Pixels = 14; double reach = 0.42 / Math.Sqrt(ux * ux + Slope * Slope * uy * uy); joint.To((m - reach, h - Slope * reach), (m + reach, h + Slope * reach)); main = plane.Line(String); main.Pixels = 6;
            walker = plane.Spot(Ruler, 0, 0); top = plane.Spot(String, 0, 0); foot = plane.Spot(String, 0, 0); bend = plane.Spot("0F172A", m, h, $"`({m} ; {h})`", 20); place = plane.Spot(Ruler, e, F(e), $"`x = {e}`", F(e) > (y0 + y1) / 2 ? -90 : 90);
            nameF = plane.Name("`f`", 0, 0, 0, Blue); nameD = plane.Name("`f'`", 0, 0, 0, Red); nameUp = plane.Name("concave up", 0, 0, 0, Up); nameDown = plane.Name("concave down", 0, 0, 0, Down); nameLong = plane.Name("", 0, 0, 0, String);

            mode = Choice("mode", "What do you want to move?", new[] { "A ruler on the blue strip", "A string between the strips" }, Clear);
            x = Slider("x", "The ruler, at `x`", m - d - 1, m + d + 1, 0.25, m + d + 0.5, "", Clear); w = Slider("w", "The string, at `x`", u, v, 0.05, u + (v - u) / 4.0, "", Clear); x.Visible = () => mode.Index == 0; w.Visible = () => mode.Index == 1; x.Format = n => Known ? Text.Num(n) : "?"; w.Format = n => longest.Closed ? Text.Num(n) : "?";
            grip = plane.Grip("point", "the point on the blue strip", 0, 0, (at, _) => (mode.Index == 0 ? x : w).Set(at), 0.05, Blue); Ask(); Clear();
            Formula = () => $"`f(x) = col({InkF} ; {TextF})`" + (increasing.Closed && Scene.ScreenWide > 700 ? $" and `f'(x) = col({InkD} ; {TextD})`" : "");
            Read("Place", () => mode.Index != 0 ? "–" : Known ? $"`({Num(x.Value)} ; {Num(F(x.Value), 2)})`" : "?"); Read("Gradient", () => mode.Index != 0 ? "–" : tangent.Closed ? Text.Num(D1(x.Value), 2) : "?"); Read("String", () => mode.Index != 1 ? "–" : longest.Closed ? Text.Num(Gap(w.Value), 2) : "?");
            Message = "The black ruler is the tangent to the blue strip. Move it along the strip, and watch how it turns.";
        }

        /// <summary>Numbers on the axes would give the turning points and the point of inflection.</summary>
        bool Known => increasing.Closed && inflection.Closed;
        void Clear() { bent = shown = straight = false; if (place != null) place.Visible = false; foreach (var l in bars.Concat(drops)) l.Visible = false; }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 66); bool one = mode.Index == 0, two = !one; plane.Numbers = plane.Grid = Known; plane.StepX = Known ? 1 : 1000; plane.StepY = Known ? 0 : 10000;
            bowl.Visible = dome.Visible = nameUp.Visible = nameDown.Visible = one && bent; f.Visible = !bowl.Visible; slope.Visible = nameD.Visible = two || increasing.Closed && !bent && !straight; joint.Visible = bend.Visible = inflection.Closed; bend.Name.Visible = one && (bent || straight); rail.Visible = one && straight;
            foreach (var (line, _) in strings) line.Visible = two; between.Visible = two && shown; main.Visible = top.Visible = foot.Visible = two; nameLong.Visible = two && shown; ruler.Visible = walker.Visible = one && !bent && !straight && !bars[0].Visible; grip.Visible = ruler.Visible || two && !shown;
            double end = a > 0 ? x1 : x0; double End(Func<double, double> g, double from, double by) { double at = from; for (int i = 0; i < 600 && !(g(at) < y1 - 0.08 * (y1 - y0) && g(at) > y0 + 0.08 * (y1 - y0)); i++) at += by; return at; }
            double nf = End(F, x1, -0.02), nd = End(D1, x0, 0.02); nameF.To(nf, F(nf)); nameF.Side = 0; nameD.To(nd, D1(nd)); nameD.Side = 180;
            double right = m + d * 0.8, before = m - d * 0.8; nameUp.To(a > 0 ? right : before, F(a > 0 ? right : before)); nameDown.To(a > 0 ? before : right, F(a > 0 ? before : right)); nameUp.Side = a > 0 ? -60 : -120; nameDown.Side = a > 0 ? 120 : 60;
            if (one)
            {
                double at = x.Value, y = F(at), g = D1(at), reach = 1.7 / Math.Sqrt(Math.Pow(plane.UnitX, 2) + Math.Pow(g * plane.UnitY, 2)); walker.To(at, y); ruler.To((at - reach, y - g * reach), (at + reach, y + g * reach)); plane.Put(grip, at, y); return;
            }
            double n = w.Value, p = F(n), q = D1(n); main.To((n, p), (n, q)); top.To(n, p); foot.To(n, q); plane.Put(grip, n, p); nameLong.To(n, (p + q) / 2); nameLong.Side = left < 0 ? 180 : 0; nameLong.Text = $"`{Num(Gap(n), 2)}`";
        }

        Action Look(int which, double at, string say, Action also = null) => () => { mode.Index = which; (which == 0 ? x : w).Value = at; Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            bool outside = a > 0 == rise; string word = rise ? "increasing" : "decreasing", lo = $"{m - d}", hi = $"{m + d}", outer = $"x < {lo} or x > {hi}", inner = $"{lo} < x < {hi}"; string Factors(int k) => $"{(k == 1 ? "" : k == -1 ? "-" : $"{k}")}{(m + d == 0 ? Factor("x", 0) + Factor("x", m - d) : Factor("x", m - d) + Factor("x", m + d))}";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Derivative of a cubic", Marks = 2, Level = 1, Ask = "Determine `f'(x)`.", Reply = Reply.Expression($"f'(x) = {TextD}"),
                Slips = { new Slip { Code = "constant-stays", Typed = () => Poly("x", 3 * a, 2 * B, C + D), Help = $"The derivative of a constant such as `{D}` is 0." }, new Slip { Code = "power-not-lower", Typed = () => Poly("x", 3 * a, 2 * B, C, 0), Help = "Multiply by the power, and then make the power 1 less." } },
                Working = () => new[] { $"`f'(x) = {TextD}`. Multiply each term by its power, and make the power 1 less. The constant falls away." },
                Show = Look(0, m, "Move the ruler along the blue strip. The derivative gives the gradient of the ruler at every `x`."), Prove = Look(0, m, "The derivative is a quadratic. Where it is 0, the ruler is level.")
            });
            Questions.Add(increasing = new Question
            {
                Number = "1.2", Concept = "Where a cubic increases or decreases", Marks = 4, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` is `f` {word}?", Reply = Reply.Increasing(outside ? outer : inner),
                Slips =
                {
                    new Slip { Code = "other-direction", Typed = () => outside ? inner : outer, Help = $"The two numbers are right. But `f` is {word} where `f'(x)` is {(rise ? "positive" : "negative")}. Test a value of `x` in each part." },
                    new Slip { Code = "signs-of-roots", Typed = () => outside ? $"x < {-(m + d)} or x > {-(m - d)}" : $"{-(m + d)} < x < {-(m - d)}", Help = "Look at the signs. Which `x` makes each factor of `f'(x)` equal to 0?" },
                    new Slip { Code = "concavity-for-slope", Typed = () => $"x {(outside == a > 0 ? ">" : "<")} {m}", Help = "The sign of `f''(x)` tells you about the concavity. For increasing or decreasing you need the sign of `f'(x)`." }
                },
                Working = () => new[] { $"`f'(x) = {TextD}`", $"`f'(x) = 0`: `{Factors(3 * a)} = 0`", $"`x = {lo}` or `x = {hi}`", $"`f` is {word} where `f'(x) {(rise ? ">" : "<")} 0`: `{(outside ? outer : inner)}`" },
                Show = Look(0, m + d + 0.5, $"Move the ruler along the blue strip. Where does it go {(rise ? "up" : "down")} from left to right? At the ends of that part the ruler is level."), Prove = Look(0, m + d, $"On the orange part of the `x`-axis `f` is {word}. There the red strip, `f'`, lies {(rise ? "above" : "below")} the `x`-axis.", () => { foreach (var l in drops) l.Visible = true; bars[0].Visible = true; bars[1].Visible = bars[1].Points.Length > 0; })
            });
            bool up = D2(e) > 0; string Way(bool b) => b ? "Concave up" : "Concave down"; string Is(int n) => $"{n} {(n > 0 ? ">" : "<")} 0";
            Questions.Add(hollow = new Question
            {
                Number = "1.3", Concept = "The concavity at a point, with a reason", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"Is `f` concave up or concave down at `x = {e}`? Choose the answer with the correct reason.",
                Options = new[] { $"{Way(up)}, because `f''({e}) = {Is(D2(e))}`", $"{Way(!up)}, because `f''({e}) = {Is(D2(e))}`", $"{Way(D1(e) > 0)}, because `f'({e}) = {Is(D1(e))}`", $"{Way(F(e) > 0)}, because `f({e}) = {Is(F(e))}`" }, Right = 0,
                Slips =
                {
                    new Slip { Option = 1, Code = "sign-of-second-derivative", Help = "The second derivative is right. Where `f''(x)` is positive, the gradient grows, so the graph bends upwards." }, new Slip { Option = 2, Code = "slope-for-concavity", Help = "`f'(x)` tells you whether the graph goes up or down, and not how it bends. Use `f''(x)`." },
                    new Slip { Option = 3, Code = "height-for-concavity", Help = "`f(x)` tells you only whether the point lies above or below the `x`-axis. Use `f''(x)`." }
                },
                Why = $"`f''(x) = {TextDD}`, so `f''({e}) = {D2(e)}`. This is {(up ? "positive, so `f` is concave up" : "negative, so `f` is concave down")} there.",
                Show = Look(0, e, $"Now the ruler touches the strip where `x = {e}`. Does the strip lie above the ruler near this point, or below it?", () => place.Visible = true), Prove = Look(0, e, $"Near `x = {e}` the strip lies {(up ? "above" : "below")} its tangent. So `f` is concave {(up ? "up" : "down")} there.", () => place.Visible = true)
            });
            Questions.Add(inflection = new Question
            {
                Number = "1.4", Concept = "The coordinates of the point of inflection", Marks = 4, Level = 2, Uses = new[] { "x" }, Ask = "Calculate the coordinates of the point where the connector must be: the point of inflection of `f`.", Reply = Reply.Point(m, h),
                Slips =
                {
                    new Slip { Code = "y-from-derivative", Typed = () => Point(m, Slope), Help = "The `x`-coordinate is right. For the `y`-coordinate, substitute it into `f(x)`, and not into `f'(x)`." }, new Slip { Code = "y-from-second-derivative", Typed = () => Point(m, 0), Help = "The `x`-coordinate is right. `f''(x)` is 0 there, but the `y`-coordinate is `f(x)`." },
                    new Slip { Code = "signs-of-roots", Typed = () => Point(-m, F(-m)), Help = $"Look at the sign of `x`. Solve `{TextDD} = 0` again." }, new Slip { Code = "turning-point", Typed = () => Point(m - d, F(m - d)), Help = "That is a turning point, where `f'(x) = 0`. At the point of inflection `f''(x) = 0`." }, new Slip { Code = "turning-point", Typed = () => Point(m + d, F(m + d)), Help = "That is a turning point, where `f'(x) = 0`. At the point of inflection `f''(x) = 0`." }
                },
                Working = () => new[] { $"`f''(x) = {TextDD}`", $"`{TextDD} = 0`", $"`x = {m}`", $"`f({m}) = {h}`, so the point of inflection is `{Point(m, h)}`" },
                Show = Look(0, m - d, "Move the ruler slowly from one end to the other. In one part the strip lies above the ruler, and in the other part below it. The connector must be where this changes."), Prove = Look(0, m, "The grey connector is at the point of inflection. There the concavity changes: green is concave up, and dark red is concave down.", () => bent = true)
            });
            Questions.Add(tangent = new Question
            {
                Number = "1.5", Concept = "The tangent at the point of inflection", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = "A straight wooden rail holds the connector. The rail lies along the tangent to `f` at the point of inflection. Determine the equation of the rail in the form `y = mx + c`.", Reply = Reply.Equation($"y = {TextLine}", "y"), Follow = FollowRail,
                Slips =
                {
                    new Slip { Code = "level-tangent", Typed = () => $"y = {h}", Help = "At the point of inflection `f''(x) = 0`. The gradient of the tangent is `f'(x)`, and that is not 0 here." }, new Slip { Code = "gradient-only", Typed = () => $"y = {Poly("x", Slope, h)}", Help = $"The gradient is right. But {h} is the `y`-coordinate where `x = {m}`, and `c` is the value where `x = 0`.".Replace("But -", "But −") },
                    new Slip { Code = "sign-of-x", Typed = () => $"y = {Poly("x", Slope, h + Slope * m)}", Help = "The gradient is right. Look at the signs when you substitute the point into the equation." }
                },
                Working = () => new[] { $"Gradient: `f'({m}) = {TextD.Replace("x^2", $"({m})^2").Replace("x", $"({m})")} = {Slope}`", $"`y - {Sub(h)} = {Slope}{Factor("x", m)}`", $"`y = {TextLine}`" },
                Show = Look(0, m, "Now the ruler lies where the rail must be. Its gradient is the value of `f'(x)` at this point, and the point lies on the rail too."), Prove = Look(0, m, "The brown rail is the tangent at the connector. It crosses the strip there, because the strip bends to the other side.", () => straight = true)
            });
            string upper = sign > 0 ? "f(x) - f'(x)" : "f'(x) - f(x)", first = sign > 0 ? TextF : TextD, second = sign > 0 ? TextD : TextF; int k2 = 2 * (B - 3 * a) / (3 * a), k0 = (C - 2 * B) / (3 * a); double x1st = m + 1 - Math.Sqrt(R), x2nd = m + 1 + Math.Sqrt(R);
            Questions.Add(longest = new Question
            {
                Number = "1.6", Concept = "The largest vertical distance between f and its derivative", Marks = 6, Level = 3, Uses = new[] { "w" }, Ask = $"Calculate the length of the LONGEST string of lights: the maximum vertical distance between the graphs of `f` and `f'` for `{u} < x < {v}`. Round your answer to TWO decimal places.", Reply = Reply.Exact(Surd, rounded: 2),
                Slips =
                {
                    new Slip { Code = "x-for-distance", Typed = () => Fixed(Longest, 2), Help = "That is the value of `x` where the longest string hangs. Substitute it into the distance." }, new Slip { Code = "negative-distance", Typed = () => Fixed(-Most, 2), Help = "A distance can't be negative. Which graph lies above the other one here?" },
                    new Slip { Code = "outside-the-interval", Typed = () => Fixed(Math.Abs(Gap(OtherPlace)), 2), Help = $"The derivative is 0 at two values of `x`. Use the one between {u} and {v}.".Replace("between -", "between −").Replace("and -", "and −") }, new Slip { Code = "height-for-distance", Typed = () => Fixed(F(Longest), 2), Help = "That is the height of `f` at the right place. You must still take the height of `f'` into account." }
                },
                Working = () => new[]
                {
                    $"Distance `= {upper} = {first} - ({second})`", $"`= {TextGap}`", $"The derivative is 0 at the maximum: `{TextSlope} = 0`", $"`{Poly("x", 1, k2, k0)} = 0`, so `x = {Neat2(x1st)}` or `x = {Neat2(x2nd)}`", $"Only `x = {Neat2(Longest)}` lies between `{u}` and `{v}`.", $"Maximum distance `= {Fixed(Most, 2)}`"
                },
                Show = Look(1, u + (v - u) / 4.0, "Move the string. Its length is the height of the upper strip minus the height of the lower strip. Write this length as one expression in `x`."), Prove = Look(1, Math.Round(Longest * 20) / 20, "The longest string hangs here. To the left and to the right of it the strings are shorter.", () => shown = true)
            });
        }
        static string Neat2(double x) => Fixed(x, 2);

        // ---- marks for answers that follow from the learner's own wrong answers
        /// <summary>The tangent at the learner's own point of inflection.</summary>
        Reply FollowRail()
        {
            if (!inflection.Missed) return null; var own = inflection.Typed.Trim().TrimStart('(').TrimEnd(')').Split(';').Select(t => Learners(t)).ToArray(); if (own.Length != 2 || own.Any(o => o == null || !Expr.Real(o.Value))) return null;
            double px = own[0].Value, py = own[1].Value, g = D1(px), c = py - g * px; string rest = Neat(Math.Abs(c)); return Reply.Equation($"y = ({Neat(g)})x {(c < 0 ? "-" : "+")} {rest}", "y");
        }
    }
}
