using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Three bent pipes in a park, each one the graph of a cubic function whose equation is asked. The snake f = a(x − p)²(x − q) is given by its intercepts, the arch
    /// g = mx³ + nx² (or mx³ + nx) by a turning point, and the slide h = lx³ + rx² + sx + z by its point of inflection. A red dashed line shows any other choice of the unknown numbers.
    /// </summary>
    public class SteelSnake : MathsProblem
    {
        const string Trial = "DC2626", Snake = "15803D", Arch = "1D4ED8", Slide = "7C3AED", Point0 = "0F172A"; const double Wide = 13.2, High = 7.2, Low = 0.3;
        int a, p, q, m, n, t, l, i, j, e, r, s, z; bool square;                                             // square: g has a term in x², otherwise a term in x. e: the slide runs from i − e to i + e
        int D => -a * p * p * q; int X2 => p + 2 * (q - p) / 3; int Y2 => a * (X2 - p) * (X2 - p) * (X2 - q); int Top => m * t * t * t + n * (square ? t * t : t);
        double F(double x) => a * (x - p) * (x - p) * (x - q); double G(double x) => m * x * x * x + n * (square ? x * x : x); double H(double x) => ((l * x + r) * x + s) * x + z;
        string TextF => Poly("x", a, -a * (2 * p + q), a * (p * p + 2 * p * q), D); string TextG => square ? Poly("x", m, n, 0, 0) : Poly("x", m, 0, n, 0); string TextH => Poly("x", l, r, s, z);
        string OpenG => square ? "mx^3 + nx^2" : "mx^3 + nx"; string OpenH => $"{(l == 1 ? "" : l == -1 ? "-" : $"{l}")}x^3 + rx^2 + sx {(z < 0 ? "-" : "+")} {Math.Abs(z)}"; string FactorsF => $"{(a == 1 ? "" : a == -1 ? "-" : $"{a}")}{Factor("x", p)}^2 {Factor("x", q)}";

        Plane plane; Shape snake, arch, slide, rail, ladder, head, eyes; Curve trial; Spot sA, sB, sC, sD, sO, sT, sI; Name name; LabChoice mode; readonly LabSlider[] own = new LabSlider[5]; Question twice, snakes, other, arches, slides; double ux, uy, y0, y1; readonly double[] from = new double[3], to = new double[3]; bool trying; int built = -1;

        public override string Id => "exam-calculus-find-cubic";
        public override string Title => "The steel snake in the park";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Find the unknown numbers in the equation of a cubic graph from its intercepts, from a turning point, or from its point of inflection.";
        public override string[] Problem => new[]
        {
            "Refilwe designs three steel pipes for a children's park in Kimberley. A machine bends each pipe along the graph of a cubic function, so Refilwe needs the equations. The `x`-axis is the ground. On the `x`-axis 1 unit is 1 m, and on the `y`-axis 1 unit is 10 cm.",
            $"The SNAKE, `f(x) = ax^3 + bx^2 + cx + d`, touches the ground at `A({p} ; 0)` and goes into the ground at `C({q} ; 0)`. It cuts the `y`-axis at `D(0 ; {D})`. B is its other turning point.",
            $"The ARCH, `g(x) = {OpenG}`, passes through the origin O. The highest point of the arch is the turning point `T({t} ; {Top})`.",
            $"The SLIDE is a part of the graph of `h(x) = {OpenH}`. The slide is the orange part. It is steepest at `I({i} ; {j})`, which is the point of inflection of `h`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 8", "NSC May/June 2024 P1, question 9.1", "NSC May/June 2022 P1, question 9.1 and 9.2", "NSC November 2021 P1, question 10.1" };
        public override string Model => "A real pipe can't bend as sharply as some of these graphs. The heights are drawn larger than the distances along the ground, and the pipes are thicker than they are.";
        public override string[] DataSheet => new[] { "Turning point: `f'(x) = 0`", "Point of inflection: `f''(x) = 0`" };

        void Choose()
        {
            int Pick(params int[] of) => of[Random.Next(of.Length)]; int Sign() => Random.Next(2) * 2 - 1; bool large = Random.Next(2) == 0;
            // The snake always has its bow above the ground. A paper has a = −1 with p = 1 and q = 4, and one with p = 2 and q = 5: they are not in the list.
            if (large) { a = -1; p = Pick(-5, -3, -2, -1, 1, 2); q = p + 6; } else { p = Pick(-1, 1); a = -Pick(p == 1 ? 2 : 1, 2, 3); q = p + 3; } if (Sign() < 0) { a = -a; p = -p; q = -q; }
            square = Random.Next(2) == 0; t = Sign() * (square ? large ? 3 : 2 : large ? 2 : 1); m = -Math.Sign(t) * (square ? large ? 2 : Pick(1, 2, 3) : large ? Pick(1, 2) : Pick(2, 3, 4)); n = square ? -3 * m * t / 2 : -3 * m * t * t;
            do { e = large ? 2 : 1; l = Sign() * (large ? 1 : Pick(1, 2)); i = Sign() * Pick(1, 2, 3); r = -3 * l * i; s = 3 * l * (i * i - e * e); j = Pick(1, 2, 3) + (large ? 2 : 0) + 2 * Math.Abs(l) * e * e * e; z = j + 2 * l * i * i * i - s * i; } while (s == 0 || z == 0 || i == t || i == X2);
            double top = new double[] { D, Y2, Top, j + 2 * Math.Abs(l) * e * e * e }.Max(); y1 = 1.24 * top; y0 = -0.26 * top;
            double end = square ? 1.5 * t : Math.Sqrt(3) * t; var x = new[] { new double[] { p, q, 0 }, new[] { 0, end }, new double[] { 0, i - e, i + e } }; double wide = x.Max(v => v.Max() - v.Min()) + 2.8; for (int k = 0; k < 3; k++) { double mid = (x[k].Max() + x[k].Min()) / 2; from[k] = mid - wide / 2; to[k] = mid + wide / 2; }
            ux = Wide / wide; uy = High / (y1 - y0);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusExamCoast"; double ground = Low - y0 * uy; var soil = Scene.Shape("A9845C"); var grass = Scene.Shape("86B060"); soil.Boxes(new[] { (new V3(-90, -40, 0.5), new V3(90, ground - 0.12, 60)) }); grass.Boxes(new[] { (new V3(-90, ground - 0.12, 0.45), new V3(90, ground, 60)) });
            plane = new Plane(Scene, from[0], to[0], y0, y1, ux, uy, new V3(0, ground, 0)) { StepX = 1, BoardAlpha = 0.5 }; Trees(ground);
            snake = Scene.Shape(Snake); arch = Scene.Shape(Arch); rail = Scene.Shape(Slide); slide = Scene.Shape("F59E0B"); ladder = Scene.Shape("64748B"); head = Scene.Shape("166534"); eyes = Scene.Shape("FFFFFF", 1, true); trial = plane.Curve(Trial, Own); trial.Dashed = true; trial.Pixels = 4;
            sA = plane.Spot(Point0, p, 0, $"`A({p} ; 0)`", -90); sC = plane.Spot(Point0, q, 0, $"`C({q} ; 0)`", q > p ? 45 : 135); sD = plane.Spot(Point0, 0, D, $"`D(0 ; {D})`", q > p ? 160 : 20); sB = plane.Spot(Point0, X2, Y2, "B", 90);
            sO = plane.Spot(Point0, 0, 0, "O", t > 0 ? -135 : -45); sT = plane.Spot(Point0, t, Top, $"`T({t} ; {Top})`", 90); sI = plane.Spot(Point0, i, j, $"`I({i} ; {j})`", l > 0 ? 20 : 160); name = plane.Name("", 0, 0, 0);

            mode = Choice("mode", "Which pipe?", new[] { "The snake, `f`", "The arch, `g`", "The slide, `h`" }, () => trying = false);
            LabSlider Try(int k, string id, double size, double step, double start, int page, Func<Question> done) { var c = Slider(id, $"`{id}`", -size, size, step, start, "", () => trying = true); c.Visible = () => mode.Index == page; c.Format = v => done().Closed ? Text.Num(v) : "?"; return own[k] = c; }
            Try(0, "a", 5, 0.5, a == 1 ? 2 : 1, 0, () => snakes); Try(1, "m", 6, 0.5, 1, 1, () => arches); Try(2, "n", 30, 1, 1, 1, () => arches); Try(3, "r", 24, 1, 0, 2, () => slides); Try(4, "s", 60, 1, 0, 2, () => slides); Ask();
            Formula = () => mode.Index == 0 ? $"`f(x) = {(snakes.Closed ? TextF : "ax^3 + bx^2 + cx + d")}`" : mode.Index == 1 ? $"`g(x) = {(arches.Closed ? TextG : OpenG)}`" : $"`h(x) = {(slides.Closed ? TextH : OpenH)}`";
            Read("Red line, height", () => !trying ? "–" : mode.Index == 0 ? $"`f(0) = {Num(Own(0))}`" : mode.Index == 1 ? $"`g({t}) = {Num(Own(t))}`" : $"`h({i}) = {Num(Own(i))}`");
            Read("Red line, derivative", () => !trying || mode.Index == 0 ? "–" : mode.Index == 1 ? $"`g'({t}) = {Num(3 * own[1].Value * t * t + own[2].Value * (square ? 2 * t : 1))}`" : $"`h''({i}) = {Num(6 * l * i + 2 * own[3].Value)}`");
            Message = "Choose a pipe and move its slider. The red dashed line is the graph for YOUR numbers. When it lies on the pipe, the numbers are right.";
        }
        void Trees(double ground) { foreach (var (x, back, size) in new[] { (-17.0, 17.0, 6.5), (-11, 24, 7), (-5.5, 19, 5.5), (4, 26, 7), (9.5, 18, 6), (15.5, 22, 7), (22, 20, 6) }) { var tree = Scene.Add("CalculusExamTree", x, ground, back); tree.Scale = size; } }

        bool Done => mode.Index == 0 ? snakes.Closed && other.Closed : mode.Index == 1 ? arches.Closed : slides.Closed;
        /// <summary>The graph for the numbers of the sliders. Every snake touches the ground at A and goes into it at C.</summary>
        double Own(double x) => mode.Index == 0 ? own[0].Value * (x - p) * (x - p) * (x - q) : mode.Index == 1 ? own[1].Value * x * x * x + own[2].Value * (square ? x * x : x) : ((l * x + own[3].Value) * x + own[4].Value) * x + z;
        void Right() { if (mode.Index == 0) own[0].Value = a; else if (mode.Index == 1) { own[1].Value = m; own[2].Value = n; } else { own[3].Value = r; own[4].Value = s; } }

        protected override void Pose(double dt)
        {
            int now = mode.Index; plane.Window(from[now], to[now], y0, y1); plane.Fill(66, 60, 14); plane.Numbers = plane.Grid = Done; if (built != now) Bend(now);
            snake.Visible = head.Visible = eyes.Visible = now == 0; arch.Visible = now == 1; slide.Visible = rail.Visible = ladder.Visible = now == 2; sA.Visible = sB.Visible = sC.Visible = sD.Visible = now == 0; sO.Visible = sT.Visible = now == 1; sI.Visible = now == 2; trial.Visible = trying;
            sB.Name.Text = other.Closed ? $"`B({X2} ; {Y2})`" : "B"; name.Visible = now > 0; name.Text = now == 1 ? "`g`" : "`h`"; name.Colour = now == 1 ? Arch : Slide; double at = now == 1 ? t * 0.45 : i - Math.Sign(l) * e * 0.75; name.To(at, now == 1 ? G(at) : H(at)); name.Side = now == 1 ? t > 0 ? 160 : 20 : l > 0 ? 40 : 140;
        }

        /// <summary>Builds the pipe along its graph, as far as the window goes.</summary>
        void Bend(int now)
        {
            built = now; Func<double, double> f = now == 0 ? F : now == 1 ? G : (Func<double, double>)H; var paths = plane.Trace(f, from[now], to[now]).Select(part => (IList<V3>)part.Select(o => plane.At(o.x, o.y) + new V3(0, 0, 0.08)).ToList()).ToList();
            (now == 0 ? snake : now == 1 ? arch : rail).Tubes(paths, now == 2 ? 0.05 : 0.13, 10);
            if (now == 0) { var all = paths.SelectMany(o => o).ToList(); var end = q > p ? all[0] : all[all.Count - 1]; head.Ball(1); head.Scale = new V3(0.3, 0.36, 0.3); head.At = end; double side = q > p ? -0.1 : 0.1; eyes.Boxes(new[] { -0.1, 0.12 }.Select(k => (end + new V3(side + k - 0.045, 0.06, -0.34), end + new V3(side + k + 0.045, 0.17, -0.3)))); }
            if (now == 2)
            {
                slide.Tubes(new[] { (IList<V3>)Enumerable.Range(0, 61).Select(k => { double x = i - e + 2 * e * k / 60.0; return plane.At(x, H(x)) + new V3(0, 0, 0.08); }).ToList() }, 0.15, 10);
                var high = plane.At(i - Math.Sign(l) * e, H(i - Math.Sign(l) * e)); double foot = plane.At(0, 0).Y; ladder.Boxes(new[] { -0.28, 0.28 }.Select(k => (new V3(high.X + k - 0.05, foot, 0.4), new V3(high.X + k + 0.05, high.Y + 0.1, 0.5))).Concat(Enumerable.Range(1, 40).Select(k => foot + 0.4 * k).Where(y => y < high.Y).Select(y => (new V3(high.X - 0.28, y - 0.04, 0.42), new V3(high.X + 0.28, y + 0.04, 0.48)))));
            }
        }

        Action Look(int which, string say, bool show = false, bool right = false) => () => { mode.Index = which; trying = show; if (right) Right(); Message = say; };

        void Ask()
        {
            Questions.Add(twice = new Question
            {
                Number = "1.1", Concept = "A turning point on the x-axis is a double root", Marks = 1, Level = 1, Ask = $"How often is `{Factor("x", p)}` a factor of `f(x)`, and why?",
                Options = new[] { "Twice, because the graph touches the `x`-axis at A and does not cross it.", "Twice, because every cubic function has a factor that is a square.", "Once, because A is one single point on the `x`-axis.", "Three times, because `f` is a cubic function." }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "always-square", Help = "Many cubic graphs cut the `x`-axis at three different points. What is special at A?" }, new Slip { Option = 2, Code = "touching-is-single", Help = "At a single root the graph crosses the `x`-axis. Look at A again." }, new Slip { Option = 3, Code = "forgets-other-root", Help = "Then C would not be an `x`-intercept." } },
                Why = $"The graph touches the `x`-axis at A, so A is a turning point and `x = {p}` is a double root. At C the graph crosses the axis: `{Factor("x", q)}` is a factor once.",
                Show = Look(0, "Compare what the snake does at A and at C."), Prove = Look(0, "Move `a`. Every red line touches the ground at A and crosses it at C, because `f(x) = a" + $"{Factor("x", p)}^2 {Factor("x", q)}`.", true)
            });
            Questions.Add(snakes = new Question
            {
                Number = "1.2", Concept = "The equation of a cubic from its intercepts", Marks = 5, Level = 3, Uses = new[] { "a" }, Ask = "Determine the values of `a`, `b`, `c` and `d`. Write your answer as `f(x) = ax^3 + bx^2 + cx + d`.", Reply = Reply.Expression($"f(x) = {TextF}", Form.NoBrackets), Slips = SnakeSlips(),
                Working = () => new[] { $"`f(x) = a{Factor("x", p)}^2 {Factor("x", q)}`", $"At D: `{D} = a({-p})^2 ({-q})`", $"`{D} = {-p * p * q}a`, so `a = {a}`", $"`f(x) = {(a == 1 ? "" : a == -1 ? "-" : $"{a}")}({Poly("x", 1, -2 * p, p * p)}){Factor("x", q)}`", $"`f(x) = {TextF}`" },
                Show = Look(0, "Every red line touches the ground at A and crosses it at C. Move `a`: only one of them also passes through D.", true), Prove = Look(0, $"With `a = {a}` the red line lies on the snake.", true, true)
            });
            Questions.Add(other = new Question
            {
                Number = "1.3", Concept = "The other turning point of a cubic", Marks = 4, Level = 2, Ask = "Calculate the coordinates of B.", Reply = Reply.Point(X2, Y2), Follow = FollowOther,
                Slips =
                {
                    new Slip { Code = "wrong-turning-point", Typed = () => Point(p, 0), Help = "That is A. The equation `f'(x) = 0` has a second solution." }, new Slip { Code = "y-from-derivative", Typed = () => Point(X2, 0), Help = "The `x`-coordinate is right. Substitute it into `f(x)`, and not into `f'(x)`." },
                    new Slip { Code = "halfway", Typed = () => { var h = new Fraction(p + q, 2); return Point(h, a * (h - p) * (h - p) * (h - q)); }, Help = "Only a parabola has its turning point halfway between the `x`-intercepts. Use `f'(x) = 0`." }
                },
                Working = () => new[] { $"`f'(x) = {Poly("x", 3 * a, -2 * a * (2 * p + q), a * (p * p + 2 * p * q))}`", $"`f'(x) = 0`: `{(a < 0 ? "-" : "")}{3 * Math.Abs(a)}{Factor("x", p)}{Factor("x", X2)} = 0`", $"`x = {p}` at A, so `x = {X2}` at B", $"`f({X2}) = {Y2}`, so B is the point `{Point(X2, Y2)}`" },
                Show = Look(0, "At B the pipe is level, and at A too. So you know one solution of `f'(x) = 0` already."), Prove = Look(0, "Read the coordinates of B on the axes.")
            });
            Fraction x1 = square ? new Fraction(Top, t * t) : new Fraction(Top, 2 * t * t), x2 = square ? new Fraction(-Top, t) : new Fraction(-Top, 2);
            Questions.Add(arches = new Question
            {
                Number = "1.4", Concept = "The equation of a cubic from a turning point", Marks = 5, Level = 3, Uses = new[] { "m", "n" }, Ask = $"Determine the values of `m` and `n`. Write your answer as `g(x) = {OpenG}`.", Reply = Reply.Expression($"g(x) = {TextG}", Form.NoBrackets),
                Slips =
                {
                    new Slip { Code = "height-and-gradient-exchanged", Typed = () => $"g(x) = {Two(x1, x2)}", Help = $"Look at your two equations again. At T the HEIGHT is {Top} and the GRADIENT is 0: `g({t}) = {Top}` and `g'({t}) = 0`." },
                    new Slip { Code = "sign-of-both", Typed = () => $"g(x) = {Two(-m, -n)}", Help = $"Test your answer: is `g({t})` equal to `{Top}`, or to `{-Top}`?" }
                },
                Working = () => square
                    ? new[] { "`g'(x) = 3mx^2 + 2nx`", $"`g'({t}) = 0`: `{Sum((3 * t * t, "m"), (2 * t, "n"))} = 0`, so `n = {Sum((new Fraction(-3 * t, 2), "m"))}`", $"`g({t}) = {Top}`: `{Sum((t * t * t, "m"), (t * t, "n"))} = {Top}`", $"`{t * t * t}m {(t > 0 ? "-" : "+")} {new Fraction(3 * Math.Abs(t * t * t), 2)}m = {Top}`, so `m = {m}`", $"`n = {n}`, so `g(x) = {TextG}`" }
                    : new[] { "`g'(x) = 3mx^2 + n`", $"`g'({t}) = 0`: `{Sum((3 * t * t, "m"), (1, "n"))} = 0`, so `n = {-3 * t * t}m`", $"`g({t}) = {Top}`: `{Sum((t * t * t, "m"), (t, "n"))} = {Top}`", $"`{Sum((t * t * t, "m"))} {(t > 0 ? "-" : "+")} {Math.Abs(3 * t * t * t)}m = {Top}`, so `m = {m}`", $"`n = {n}`, so `g(x) = {TextG}`" },
                Show = Look(1, "You need TWO equations for two unknown numbers. The red line must pass through T, and it must also be level there. Try to get both right.", true), Prove = Look(1, $"With `m = {m}` and `n = {n}` the red line passes through T, and its gradient there is 0.", true, true)
            });
            int flat = i * i;
            Questions.Add(slides = new Question
            {
                Number = "1.5", Concept = "The equation of a cubic from its point of inflection", Marks = 4, Level = 4, Uses = new[] { "r", "s" }, Ask = $"Determine the values of `r` and `s`. Write your answer as `h(x) = {OpenH}`.", Reply = Reply.Expression($"h(x) = {TextH}", Form.NoBrackets),
                Slips =
                {
                    new Slip { Code = "turning-point-for-inflection", Typed = () => $"h(x) = {Poly("x", l, new Fraction(-s, i), 2 * s - 3 * l * flat, z)}", Help = "You used `h'(x) = 0`, but the slide is not level at I. At a point of inflection `h''(x) = 0`." },
                    new Slip { Code = "sign-of-r", Typed = () => $"h(x) = {Poly("x", l, -r, new Fraction(j - z - 4 * l * i * i * i, i), z)}", Help = $"Solve `h''({i}) = 0` again. Look at the signs." }
                },
                Working = () => new[] { $"`h''(x) = {Sum((6 * l, "x"), (2, "r"))}`", $"`h''({i}) = 0`: `{6 * l * i} + 2r = 0`, so `r = {r}`", $"`h({i}) = {j}`: `{(l == 1 ? "" : l == -1 ? "-" : $"{l}")}({i})^3 {(r < 0 ? "-" : "+")} {Math.Abs(r)}({i})^2 + s({i}) {(z < 0 ? "-" : "+")} {Math.Abs(z)} = {j}`", $"`s = {s}`, so `h(x) = {TextH}`" },
                Show = Look(2, "Two numbers are unknown, so you need two equations. I is a point on the graph: that is one. What do you know about the second derivative where the slide is steepest?", true), Prove = Look(2, "The red line passes through I and has its point of inflection there. So it lies on the slide.", true, true)
            });
        }
        string Two(Fraction u, Fraction v) => square ? Poly("x", u, v, 0, 0) : Poly("x", u, 0, v, 0);
        List<Slip> SnakeSlips()
        {
            var once = new Fraction(-D, p * q * q); string Of(Fraction k) => k == 1 ? "" : k == -1 ? "-" : $"({k})";
            var all = new List<Slip>
            {
                new Slip { Code = "wrong-factor-squared", Typed = () => $"f(x) = {Of(once)}{Factor("x", p)}{Factor("x", q)}^2", Help = "Your graph touches the `x`-axis at C and crosses it at A. Which factor must be squared?" },
                new Slip { Code = "signs-of-roots", Typed = () => $"f(x) = {Of(-a)}{Factor("x", -p)}^2 {Factor("x", -q)}", Help = $"Look at the signs in your factors. For which `x` is `{Factor("x", -p)}` equal to 0?" }
            };
            if (a != 1) all.Add(new Slip { Code = "a-is-one", Typed = () => $"f(x) = {Factor("x", p)}^2 {Factor("x", q)}", Help = $"The factors are right, but you took `a = 1`. Does your graph pass through `D(0 ; {D})`?" }); return all;
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowOther()
        {
            if (!snakes.Missed || Learners(snakes.Typed, "x") is not Expr mine) return null; double Y(double x) => mine.At(_ => x); double f0 = Y(0), f1 = Y(1), f2 = Y(2), u = (Y(3) - 3 * f2 + 3 * f1 - f0) / 6, v = (f2 - 2 * f1 + f0) / 2 - 3 * u, w = f1 - f0 - u - v;
            if (!Expr.Real(u + v + w) || Math.Abs(u) < 1e-9 || Math.Abs(Y(5) - (((u * 5 + v) * 5 + w) * 5 + f0)) > 1e-6) return null;
            return Zeros(x => (3 * u * x + 2 * v) * x + w).Where(x => Math.Abs(x - p) > 1e-6).Select(x => Reply.Point($"({Neat(x)} ; {Neat(Y(x))})", rounded: 2)).FirstOrDefault(o => o.Judge(other.Typed).Is == Judged.Right);
        }
    }
}
