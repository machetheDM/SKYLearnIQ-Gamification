using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A beach seen from the side is the graph of f(x) = log_a x, and y = 0 is the level of the sea. A steel wave above it is the image g of f in y = x. The
    /// learner drives a robot over the sand, whose image moves on the wave, and changes the tide: the water ends where x = a^y.
    /// </summary>
    public class SteelWave : MathsProblem
    {
        const string InkF = "9A3412", InkG = "1D4ED8", Mirror = "475569", Red = "DC2626", Good = "10B981", LightF = "FDBA74", LightG = "7DB4FF"; const double High = 10.6;
        Fraction a, h, e, low, high; bool closed, under;            // P(a^h ; h) and B(a^e ; e) are on f; the tide goes from low to high; closed: the ends belong to it; under: the question asks where x·f(x) < 0
        Fraction Far => Raise(h); Fraction Size => (Far - h) * (Far - h) * new Fraction(1, 2); double A => a.Value; double F(double x) => x > 0 ? Math.Log(x) / Math.Log(A) : double.NaN; double G(double x) => Math.Pow(A, x);
        string Log => a.IsWhole ? $"log_{a}" : $"log_({a})"; string Power(string x) => (a.IsWhole ? $"{a}" : $"({a})") + "^" + x; static string Up(Fraction n) => n.Top < 0 || !n.IsWhole ? $"({n})" : $"{n}";
        /// <summary>a to the power n. For halves, a is 4.</summary>
        Fraction Raise(Fraction n)
        { var by = n.IsWhole ? a : new Fraction(2, 1); long times = n.IsWhole ? n.Top : n.Top * 2 / n.Low; Fraction all = 1; for (long i = 0; i < Math.Abs(times); i++) all *= by; return times < 0 ? 1 / all : all; }

        Plane plane; Outline link, bar, mast, foot, levelLow, levelHigh; Outline sail; Spot robot, image; Shape sea; Prop rover; LabSlider y, tide; Handle grip; double x0, x1, y0, y1, filled = double.NaN;
        Question cut, domain, number, far, mirrored, wave, zone, product, area;

        public override string Id => "exam-functions-log-graph";
        public override string Title => "The steel wave at the beach";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A beach is the graph of a logarithm, and a steel wave is its mirror image. Find the base of the logarithm, the equation of the wave, the part of the beach between two tides, and the area of a sail.";
        public override string[] Problem => new[]
        {
            "An artist in Margate builds a large steel wave over the beach. Seen from the side, the sand is the graph of `f(x) = log_a x`. The steel wave is the graph of `g`. It is the reflection of `f` in the line `y = x`.",
            $"On both axes 1 unit is 1 m. The `x`-axis is the normal level of the sea. The graph of `f` cuts it at A. `B({Raise(e)} ; {e})` is a point on the sand under the water, and `P(k ; {h})` is a point on the dry sand.",
            "`P'` is the image of P on `g`. K is directly below `P'`, at the same height as P. A sail gives shade on the beach. Its corners are P, K and `P'`.",
            "A robot drives over the sand and measures how high it is."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 5", "NSC November 2021 P1, question 6" };
        public override string Model => "Real sand is not exactly the graph of a logarithm. At the `y`-axis the graph goes down without end, but a real sea has a bottom. The steel and the sail also have a thickness.";
        public override string[] DataSheet => new[] { "`y = log_a x` means `a^y = x`, for `a > 0`, `a != 1` and `x > 0`", "Reflection in the line `y = x`: `(x ; y) -> (y ; x)`", "`\"Area of a triangle\" = 1/2 * \"base\" * \"height\"`" };

        void Choose()
        {
            Fraction half = new Fraction(1, 2), more = new Fraction(3, 2); var all = new List<(Fraction a, Fraction h, Fraction e, Fraction low, Fraction high)>();
            void Add(Fraction a, Fraction h, Fraction[] points, Fraction[] lows, Fraction[] highs) { foreach (var p in points) foreach (var l in lows) foreach (var t in highs) if (p != l && !(l == -1 && t == 2)) all.Add((a, h, p, l, t)); }       // a paper has the tide from −1 to 2
            Add(2, 3, new Fraction[] { -1, -2, -3 }, new Fraction[] { -1, -2 }, new Fraction[] { 1, 2 }); Add(3, 2, new Fraction[] { -1, -2 }, new Fraction[] { -1, -2 }, new Fraction[] { 1 });
            Add(4, more, new[] { -half, -1, -more }, new[] { -half, -1, -more }, new[] { half, 1 }); Add(new Fraction(5, 2), 2, new Fraction[] { -1, -2 }, new Fraction[] { -1, -2 }, new Fraction[] { 1 });
            var bases = all.Select(o => o.a).Distinct().ToArray(); var b = bases[Random.Next(bases.Length)]; var fit = all.Where(o => o.a == b).ToArray(); (a, h, e, low, high) = fit[Random.Next(fit.Length)]; closed = Random.Next(2) == 0; under = Random.Next(2) == 0;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsSea"; double k = Far.Value; y0 = Math.Min(e.Value, low.Value) - 0.9; y1 = k + 1.5; double middle = (k + 0.4) / 2 - 0.2, half = (y1 - y0) * 0.72; x0 = middle - half; x1 = middle + half; double unit = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, unit, unit, new V3(-middle * unit, 0, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.55 };
            // The sand under f, in strips from the graph to the right, and its surface, which goes back to the room.
            double top = F(x1); double Y(double t) => y0 + (top - y0) * t; double X(double t) => Math.Pow(A, Y(t)); var back = new V3(0, 0, 1.15);
            Scene.Shape("E6CD96").Sheet(1, 90, (u, v) => plane.At(X(v) + (x1 - X(v)) * (1 - u), Y(v), 0.3)); Scene.Shape("F0DDB0").Sheet(1, 90, (u, v) => plane.At(X(v), Y(v), 0.3) + back * u);
            var front = new List<V3>(); double end = F(y1); for (int i = 0; i <= 70; i++) { double v = x0 + (end - x0) * i / 70; front.Add(plane.At(v, G(v)) + new V3(0, 0, 0.12)); }
            Scene.Shape("8FA3B8").Tube(front, 0.12); Scene.Shape("B8C6D4", 0.75).Sheet(70, 1, (u, v) => front[(int)Math.Round(u * 70)] + new V3(0, 0, 0.9 * v)); sea = Scene.Shape("2F9BC1", 0.42);
            var line = plane.Line(Mirror, (Math.Max(x0, y0), Math.Max(x0, y0)), (Math.Min(x1, y1), Math.Min(x1, y1))); line.Dashed = true; line.Pixels = 2.5; plane.Curve(InkF, F).Pixels = 4; plane.Curve(InkG, G).Pixels = 4;
            sail = plane.Polygon("B45309", "FBBF24", (h.Value, k), (h.Value, h.Value), (k, h.Value)); sail.Alpha = 0.7; sail.Pixels = 3; mast = plane.Line(Red, (h.Value, h.Value), (h.Value, k)); foot = plane.Line(Red, (h.Value, h.Value), (k, h.Value)); mast.Pixels = foot.Pixels = 6;
            link = plane.Line(Red); link.Dashed = true; link.Pixels = 2.5; bar = plane.Line(Good); bar.Pixels = 9; levelLow = plane.Line("0E7490", (x0, low.Value), (x1, low.Value)); levelHigh = plane.Line("0E7490", (x0, high.Value), (x1, high.Value)); levelLow.Dashed = levelHigh.Dashed = true; levelLow.Pixels = levelHigh.Pixels = 3;
            plane.Spot("0F172A", 1, 0, "A", -50); plane.Spot("0F172A", Raise(e).Value, e.Value, $"`B({Raise(e)} ; {e})`", 0); plane.Spot("0F172A", k, h.Value, $"`P(k ; {h})`", 40); plane.Spot("0F172A", h.Value, k, "`P'`", 160); plane.Spot("0F172A", h.Value, h.Value, "K", -45);
            robot = plane.Spot(InkF, 0, 0); image = plane.Spot(InkG, 0, 0); double g = x0 * 0.62, s = x1 - 0.7; plane.Name("`g`", g, G(g), 90, InkG); plane.Name("`f`", s, F(s), 90, InkF); double m = y1 - 0.6; plane.Name("`y = x`", m, m, 0, Mirror);
            rover = Scene.Add("FunctionsExamRover"); var artist = Scene.Add("FunctionsPerson"); artist["Shirt"].Colour = "0D9488"; double at = k + (x1 - k) * 0.55; artist.At = plane.At(at, F(at)) + new V3(0, 0, -0.3); artist.Scale = 1.1 * unit;

            y = Slider("y", "The height of the robot", Math.Ceiling((y0 + 0.2) * 4) / 4, Math.Floor(F(x1 - 0.4) * 4) / 4, 0.25, 0.5, "m"); tide = Slider("tide", "The level of the sea", Math.Ceiling((y0 + 0.2) * 4) / 4, h.Value, 0.25, 0, "m");
            grip = plane.Grip("robot", "the robot", 0, 0, (u, v) => y.Set(u > 1.5 ? F(u) : v), 0.01, InkF); grip.Pixels = 6; Ask();
            Formula = () => $"`f(x) = col({LightF} ; {(number.Closed ? $"{Log} x" : "log_a x")})`" + (wave.Closed ? $" and `g(x) = col({LightG} ; {Power("x")})`" : "");
            string Near(double v) => Num(v, 3); ReadAfter(product, "The robot, on `f`", () => $"`({Near(G(y.Value))} ; {Near(y.Value)})`"); ReadAfter(product, "Its image, on `g`", () => $"`({Near(y.Value)} ; {Near(G(y.Value))})`"); ReadAfter(product, "The sea ends at", () => $"`x = {Near(G(tide.Value))}`");
            Clear(); Message = "Drive the robot over the sand. The blue point is its image on the steel wave. Then change the level of the sea, and see how far the water comes.";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); plane.Numbers = plane.Grid = product.Closed; double v = y.Value, u = G(v), t = tide.Value;
            robot.To(u, v); image.To(v, u); link.To((u, v), (v, u)); plane.Put(grip, u, v); rover.Scale = Math.Max(0.95, 30 * plane.Pixel); rover.At = plane.At(u, v) + new V3(0, 0, -0.35); rover.Turn = new V3(0, 0, Math.Atan(1 / (u * Math.Log(A))) * 180 / Math.PI);
            if (filled != t) { filled = t; sea.Sheet(1, 60, (c, r) => { double z = y0 + (t - y0) * r; return plane.At(x0 + (G(z) - x0) * (1 - c), z, 0.4); }); }
        }
        void Clear() { foreach (var o in new[] { bar, mast, foot, levelLow, levelHigh }) o.Visible = false; }
        Action Drive(string say, double at, double level = 0, Action also = null) => () => { Clear(); y.Set(at); tide.Set(level); also?.Invoke(); Message = say; };
        void Green(double from, double to) { bar.To((Math.Max(x0, from), 0), (Math.Min(x1, to), 0)); bar.Visible = true; }
        static double Base(string typed) { double a = Expr.Read(typed.Substring(typed.IndexOf('=') + 1)).Value; if (!(a > 0) || Math.Abs(a - 1) < 1e-9 || a > 1e4) throw new MathError("This is not the base of a logarithm."); return a; }

        void Ask()
        {
            string p = $"{Far}", b = $"{Raise(e)}", smaller = closed ? "<=" : "<"; Fraction from = Raise(low), to = Raise(high);
            Questions.Add(cut = new Question
            {
                Number = "1.1", Concept = "The x-intercept of a logarithm", Marks = 1, Level = 1, Uses = new[] { "y" }, Ask = "Write down the coordinates of A.", Reply = Reply.Point(1, 0),
                Slips = { new Slip { Code = "swapped-coordinates", Typed = () => "(0 ; 1)", Help = "That point is on the `y`-axis. It is on the graph of `g`. A is on the `x`-axis." }, new Slip { Code = "through-the-origin", Typed = () => "(0 ; 0)", Help = "`log_a 0` does not exist. For which `x` is `log_a x = 0`?" } },
                Working = () => new[] { "`log_a 1 = 0`, because `a^0 = 1`. So `A(1 ; 0)`." },
                Show = Drive("Drive the robot to the edge of the water. Its height is then 0. Which number has the logarithm 0, whatever the base is?", 0.5), Prove = Drive("The robot is at A. Its height is 0, and `a^0 = 1` for every base `a`.", 0)
            });
            Questions.Add(domain = new Question
            {
                Number = "1.2", Concept = "Domain of a logarithm", Marks = 1, Level = 1, Uses = new[] { "y" }, Ask = "Write down the domain of `f`.", Reply = Hinted(Reply.Interval("x > 0"), "such as x < 5"),
                Slips = { new Slip { Code = "asymptote-included", Typed = () => "x >= 0", Help = "Does `log_a 0` exist? The graph never reaches the `y`-axis." }, new Slip { Code = "only-dry-sand", Typed = () => "x > 1", Help = "That is where `f(x) > 0`. The sand under the water is also a part of the graph." }, new Slip { Code = "all-numbers", Typed = () => "x elem RR", Help = "That is the domain of `g`. Look at the graph of `f` to the left of the `y`-axis." } },
                Working = () => new[] { "`x > 0`. The `y`-axis is the asymptote of `f`." },
                Show = Drive("Drive the robot down into the deep water. Does it ever reach the `y`-axis?", 0), Prove = Drive("The robot is very deep, but it is still to the right of the `y`-axis. The green part of the `x`-axis is the domain.", y.Min, 0, () => Green(0, x1))
            });
            var root = -e; string turned = $"{1 / Raise(e)}";
            Questions.Add(number = new Question
            {
                Number = "1.3", Concept = "The base of a logarithm from a point", Marks = 2, Level = 2, Ask = $"Use the point `B({b} ; {e})` to calculate the value of `a`.", Reply = Hinted(Reply.Exact(a, rounded: 2), "a = …"),
                Slips = { new Slip { Code = "base-upside-down", Typed = () => $"{1 / a}", Help = $"The exponent `{e}` is negative. What does a negative exponent do to `a`?" }, new Slip { Code = "negative-base", Typed = () => $"{-a}", Help = "The base of a logarithm is always positive." } },
                Working = () => new[] { $"`{e} = log_a ({b})`, so `a^{Up(e)} = {b}`", (root == 1 ? $"`1/a = {b}`" : $"`a^{Up(root)} = {turned}`") + $", so `a = {a}`" },
                Show = Drive($"The robot is at B. Its height is the logarithm: `log_a ({b}) = {e}`. Write this as a power of `a`.", e.Value, e.Value), Prove = Drive($"`{Power(Up(e))} = {b}`, so the graph of `y = {Log} x` goes through B.", e.Value, e.Value)
            });
            if (root != 1) number.Slips.Add(new Slip { Code = "forgot-the-root", Typed = () => turned, Help = $"That is `a^{Up(root)}`. Now find `a`." });
            Questions.Add(far = new Question
            {
                Number = "1.4", Concept = "A point on a logarithm", Marks = 2, Level = 2, Ask = $"`P(k ; {h})` is on the graph of `f`. Calculate the value of `k`.", Reply = Hinted(Reply.Exact(Far, rounded: 2), "k = …"), Follow = () => After(number, t => Reply.Exact(Num(Math.Pow(Base(t), h.Value), 6), rounded: 2)),
                Slips = { new Slip { Code = "multiplied", Typed = () => $"{a * h}", Help = $"`log_a k = {h}` does not mean `a * {h} = k`. Write it as a power." }, new Slip { Code = "base-and-exponent-exchanged", Typed = () => $"{Up(h)}^({a})", Help = $"The logarithm is the exponent. Which number is the base: `a` or `{h}`?" } },
                Working = () => new[] { $"`{h} = {Log} k`", $"`k = {Power(Up(h))} = {p}`" },
                Show = Drive($"The robot is at P, and the sea is as high as P. The water ends at `x = k`. The height `{h}` is the logarithm of `k`.", h.Value, h.Value), Prove = Drive($"`{Log} ({p}) = {h}`, because `{Power(Up(h))} = {p}`.", h.Value, h.Value)
            });
            Questions.Add(mirrored = new Question
            {
                Number = "1.5", Concept = "The image of a point in y = x", Marks = 2, Level = 1, Uses = new[] { "y" }, Ask = "Write down the coordinates of `P'`, the image of P on `g`.", Reply = Reply.Point(h, Far), Follow = () => After(far, t => Reply.Point($"({h} ; {Num(Expr.Read(t.Substring(t.IndexOf('=') + 1)).Value, 6)})", 2)),
                Slips = { new Slip { Code = "reflected-in-the-x-axis", Typed = () => Point(Far, -h), Help = "That is a reflection in the `x`-axis. The mirror here is the line `y = x`." }, new Slip { Code = "reflected-in-the-y-axis", Typed = () => Point(-Far, h), Help = "That is a reflection in the `y`-axis. The mirror here is the line `y = x`." }, new Slip { Code = "same-point", Typed = () => Point(Far, h), Help = "That is P itself. What does a reflection in `y = x` do to the two coordinates?" } },
                Working = () => new[] { "Reflection in `y = x`: `(x ; y) -> (y ; x)`", $"`P({p} ; {h}) -> P'({h} ; {p})`" },
                Show = Drive("The red dashed line joins the robot to its image. The mirror `y = x` cuts it in the middle. Drive the robot to the edge of the water: where is the image of A?", h.Value * 0.5), Prove = Drive($"The robot is at P, and its image is at `P'`. P is {Say(h.Value)} m high, so `P'` is {Say(h.Value)} m to the right of the `y`-axis.", h.Value)
            });
            Questions.Add(wave = new Question
            {
                Number = "1.6", Concept = "The inverse of a logarithm", Marks = 1, Level = 2, Ask = "Write down the equation of `g` in the form `y = ...`", Reply = Reply.Equation($"y = {Power("x")}", "y"), Follow = () => After(number, t => Reply.Equation($"y = ({Num(Base(t), 8)})^x", "y")),
                Slips = { new Slip { Code = "power-of-x", Typed = () => $"y = x^({a})", Help = "The base is a number, and `x` is the exponent." }, new Slip { Code = "base-upside-down", Typed = () => $"y = ({1 / a})^x", Help = "The graph of this function decreases. Does the steel wave go up or down from left to right?" }, new Slip { Code = "one-over-f", Typed = () => $"y = 1/({Log} x)", Help = "The inverse is not `1/(f(x))`. Change the places of `x` and `y`, and then make `y` the subject." } },
                Working = () => new[] { $"`x = {Log} y`, so `y = {Power("x")}`" },
                Show = Drive("On the sand, `y = log_a x`. For the image, `x` and `y` change places. Write `x = log_a y` as a power.", 1), Prove = Drive($"The robot is at `({a} ; 1)`, and its image is at `(1 ; {a})`: `{Power("1")} = {a}`.", 1)
            });
            Questions.Add(zone = new Question
            {
                Number = "1.7", Concept = "Where a logarithm lies between two values", Marks = 2, Level = 2, Uses = new[] { "tide" }, Ask = $"Mussels live on the part of the beach between low tide, `y = {low}`, and high tide, `y = {high}`. For which values of `x` is `{low} {smaller} f(x) {smaller} {high}`?", Reply = Reply.Interval($"{from} {smaller} x {smaller} {to}"),
                Follow = () => After(number, t => { double u = Math.Pow(Base(t), low.Value), v = Math.Pow(Base(t), high.Value); return Reply.Interval($"{Num(Math.Min(u, v), 6)} {smaller} x {smaller} {Num(Math.Max(u, v), 6)}", 2); }),
                Slips =
                {
                    new Slip { Code = "gave-heights", Typed = () => $"{low} {smaller} x {smaller} {high}", Help = "Those are the heights, so they are values of `y`. The question asks for values of `x`." }, new Slip { Code = "started-at-zero", Typed = () => $"0 < x {smaller} {to}", Help = $"The sand near the `y`-axis is lower than `y = {low}`. Where is `f(x) = {low}`?" },
                    new Slip { Code = closed ? "equal-left-out" : "ends-included", Typed = () => closed ? $"{from} < x < {to}" : $"{from} <= x <= {to}", Help = closed ? "Look at the signs in the question. Do the ends belong to the answer?" : "The signs in the question are `<`, so the ends don't belong to the answer." }
                },
                Working = () => new[] { $"`f(x) = {low}`: `x = {Power(Up(low))} = {from}`. `f(x) = {high}`: `x = {Power(Up(high))} = {to}`", $"`f` increases, so `{from} {smaller} x {smaller} {to}`" },
                Show = Drive("The two dashed lines are low tide and high tide. Move the level of the sea from one to the other. Which part of the sand becomes wet?", 0, low.Value, () => levelLow.Visible = levelHigh.Visible = true), Prove = Drive($"At low tide the water ends at `x = {from}`, and at high tide it ends at `x = {to}`. The green part of the `x`-axis is between them.", low.Value, high.Value, () => { levelLow.Visible = levelHigh.Visible = true; Green(from.Value, to.Value); })
            });
            string sign = under ? "<" : ">", with = closed ? sign + "=" : sign, set = under ? $"0 < x {(closed ? "<=" : "<")} 1" : $"x {with} 1";
            Questions.Add(product = new Question
            {
                Number = "1.8", Concept = "The sign of x·f(x)", Marks = 2, Level = 3, Uses = new[] { "y" }, Ask = $"For which values of `x` is `x * f(x) {with} 0`?", Reply = Reply.Interval(set),
                Slips =
                {
                    new Slip { Code = under ? "forgot-the-domain" : "used-only-x", Typed = () => under ? $"x {(closed ? "<=" : "<")} 1" : "x > 0", Help = under ? "Does `f(x)` exist for negative values of `x`?" : "The sign of `f(x)` counts too. Is the sand always above the sea?" },
                    new Slip { Code = "wrong-side", Typed = () => under ? $"x {(closed ? ">=" : ">")} 1" : $"0 < x {(closed ? "<=" : "<")} 1", Help = $"There `f(x)` is {(under ? "positive" : "negative")}, and `x` is positive. What is the sign of the product?" }, new Slip { Code = "sign-of-x", Typed = () => "x < 0", Help = "`f(x)` does not exist for negative values of `x`." },
                    new Slip { Code = closed ? "equal-left-out" : "end-included", Typed = () => closed ? set.Replace("=", "") : under ? "0 < x <= 1" : "x >= 1", Help = $"What is the product for `x = 1`? Look at the sign in the question." }
                },
                Working = () => new[] { "`f(x)` exists only for `x > 0`. So the product has the same sign as `f(x)`.", $"`f(x) {with} 0` for `{set}`" },
                Show = Drive("Where the robot can drive, `x` is always positive. Drive it over the whole beach. Where is `f(x)` negative, and where is it positive?", -0.5), Prove = Drive($"On the green part of the `x`-axis the sand is {(under ? "under" : "above")} the level of the sea, so `f(x)` is {(under ? "negative" : "positive")}, and `x` is positive.", under ? -1 : 1, 0, () => Green(under ? 0 : 1, under ? 1 : x1))
            });
            var side = Far - h; double Half(double u, double v) => Math.Abs(u * v) / 2; Reply Own(double size) => size < 1e-6 ? null : Reply.Exact(Num(size, 6), rounded: 2);
            Questions.Add(area = new Question
            {
                Number = "1.9", Concept = "The area of a triangle between a graph and its inverse", Marks = 4, Level = 3, Ask = "Calculate the area of the sail, `tri PKP'`.", Reply = Reply.Exact(Size, rounded: 2),
                Follow = () => After(mirrored, t => { var q = Pair(t); return Own(Half(q.y - h.Value, Far.Value - q.x)); }) ?? After(far, t => { double k = Expr.Read(t.Substring(t.IndexOf('=') + 1)).Value; return Own(Half(k - h.Value, k - h.Value)); }),
                Slips = { new Slip { Code = "forgot-the-half", Typed = () => $"{Size * 2}", Help = "The area of a triangle is half of base times height." }, new Slip { Code = "measured-from-the-axes", Typed = () => $"{Far * Far * new Fraction(1, 2)}", Help = $"The sides of the sail start at K, not at the axes. K is {Say(h.Value)} m above the `x`-axis." } },
                Working = () => new[] { $"`K({h} ; {h})`: the `x` of `P'` and the `y` of P", $"`KP = {p} - {Sub(h)} = {side}` m", $"`KP' = {p} - {Sub(h)} = {side}` m", $"`\"Area\" = 1/2 * {Sub(side)} * {Sub(side)} = {Size}` m²" + (Size.IsWhole ? "" : Size.Low == 2 ? $", which is {Say(Size.Value)} m²" : $", which is about {Exact.Fixed(Size.Value, 2)} m²") },
                Show = Drive("The two red sides meet at K at 90°. K has the same `x` as `P'`, and the same `y` as P. How long is each side?", h.Value, 0, () => mast.Visible = foot.Visible = true), Prove = Drive($"Each red side is {Say(side.Value)} m long. The area is {Quest.Text.Num(Size.Value, 2)} m². The sail is its own mirror image, because K is on the line `y = x`.", h.Value, 0, () => mast.Visible = foot.Visible = true)
            });
        }
    }
}
