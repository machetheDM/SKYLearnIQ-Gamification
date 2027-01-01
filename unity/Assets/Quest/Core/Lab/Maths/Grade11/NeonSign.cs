using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11. A neon tube on the wall of a school hall is the hyperbola f(x) = (qx + c)/(x − p), given as one fraction as Grade 11 papers often do. The learner
    /// writes it as a/(x − p) + q, reads the range and the x-intercept, describes the translation from y = a/x, finds the domain and range after a reflection,
    /// where x·f(x) is not negative (or not positive), and the image of the x-intercept in an axis of symmetry. A technician walks along the stage below the wall.
    /// </summary>
    public class NeonSign : MathsProblem, IMathsGrade
    {
        public int Grade => 11;
        const string Tube = "1D4ED8", Edge = "475569", Copy = "BE185D", Fold = "7C3AED", Good = "10B981", InkF = "7DB4FF"; const double Wide = 14.5, High = 10.2;
        int a, p, q, t; bool up, more;                  // f(x) = a/(x − p) + q; h(x) = −f(x) + t; up: the axis of symmetry with gradient 1; more: the question asks x·f(x) ≥ 0
        int C => a - q * p; Fraction Zero => p - new Fraction(a, q);
        (Fraction x, Fraction y) Image => up ? (new Fraction(p - q), Zero - p + q) : (new Fraction(p + q), p + q - Zero);
        double F(double x) => a / (x - p) + q;
        string Fraction1 => $"({Poly("x", q, C)})/({Shift("x", p)})";
        static string Hyp(int a, int p, int q) => $"{(a < 0 ? "-" : "")}{Math.Abs(a)}/({Shift("x", p)}) {Term(q)}"; static string Term(int v) => $"{(v < 0 ? "-" : "+")} {Math.Abs(v)}";
        string Axis => up ? $"y = {Sum((1, "x"), (q - p, ""))}" : $"y = {Sum((-1, "x"), (q + p, ""))}";
        string Set(bool right) => Where(right ? Math.Sign(q) : -Math.Sign(q), (0, false), (Zero, false), (p, true));

        Plane plane; Curve f, copy; Outline edgeX, edgeY, newX, fold, upF; readonly Outline[] bars = new Outline[3]; Spot sA, sImage; Name nameF, nameCopy; Prop person; LabSlider x;
        double x0, x1, y0, y1; int show; bool landed;            // the dashed graph: 0 none, 1 g(x) = f(−x), 2 h(x) = −f(x) + t
        Question form, range, zero, product;

        public override string Id => "exam-functions-g11-neon-sign";
        public override string Title => "The neon sign in the school hall";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A neon tube on a wall is a hyperbola written as one fraction. Write it as `a/(x - p) + q`, describe how it comes from `y = a/x`, reflect it, and read an inequality and an image from the graph.";
        public override string[] Problem => new[]
        {
            $"A school hall in Mthatha has a neon tube on the wall behind the stage. The tube is the graph of `f(x) = {Fraction1}`. On both axes 1 unit is 50 cm.",
            "The graph of `f` cuts the `x`-axis at A. The `x`-axis is the floor of the stage.",
            "A technician walks along the stage and checks the light above him or her."
        };
        public override string[] PastPapers => new[] { "DBE Grade 11 November 2019 P1, question 5", "Eastern Cape Grade 11 November 2025 P1, question 5", "Eastern Cape Grade 11 November 2023 P1, question 5", "Gauteng Grade 11 November 2023 P1, question 7", "Gauteng Grade 11 November 2022 P1, question 6" };
        public override string Model => "A real tube has a thickness and must end somewhere, but the graph goes on without end and comes closer and closer to its asymptotes. The technician is drawn larger than a person would be.";
        public override string[] DataSheet => new[] { "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`", "The axes of symmetry of `y = a/(x - p) + q` are `y = (x - p) + q` and `y = -(x - p) + q`" };

        void Choose()
        {
            do
            {
                a = Random.Next(1, 7) * (Random.Next(2) * 2 - 1); p = Random.Next(-4, 5); q = Random.Next(-4, 5); t = Random.Next(1, 5) * (Random.Next(2) * 2 - 1); up = Random.Next(2) == 0; more = Random.Next(2) == 0;
            } while (p == 0 || q == 0 || Math.Abs(p) == Math.Abs(q) || C == 0 || C == q || Zero.Top == 0 || Zero.Low > 2 || Math.Abs(Zero.Value - p) > 6 || t == q || t == 2 * q || t == -2 * q
                || Image.x.Top == 0 || Image.y.Top == 0 || Math.Abs(Image.y.Value - q) > 6.5 || Math.Abs(a) == 1 && Math.Abs(q) == 1);
            double lo = new[] { 0, Zero.Value, Image.x.Value, p - 5.5 }.Min(), hi = new[] { 0, Zero.Value, Image.x.Value, p + 5.5 }.Max(); x0 = Math.Floor(lo - 1.2); x1 = Math.Ceiling(hi + 1.2);
            // h of question 1.6 must show its asymptote too.
            double bottom = new[] { 0, Image.y.Value, q - 4.5, t - q - 2.5 }.Min(), top = new[] { 0, Image.y.Value, q + 4.5, t - q + 2.5 }.Max(); y0 = Math.Floor(bottom - 1); y1 = Math.Ceiling(top + 1);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamTheatre"; double ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, -(y0 + y1) / 2 * uy, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.6 };
            edgeX = plane.Line(Edge, (p, y0), (p, y1)); edgeY = plane.Line(Edge, (x0, q), (x1, q)); edgeX.Dashed = edgeY.Dashed = true; edgeX.Pixels = edgeY.Pixels = 2.5;
            for (int i = 0; i < 3; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; }
            f = plane.Curve(Tube, F); f.Pixels = 5; copy = plane.Curve(Copy, v => show == 1 ? F(-v) : -F(v) + t); copy.Dashed = true; copy.Pixels = 4;
            newX = plane.Line(Copy, (-p, y0), (-p, y1)); newX.Dashed = true; newX.Pixels = 2; fold = plane.Line(Fold); fold.Pixels = 4;
            upF = plane.Line(Tube); upF.Arrow = true; upF.Pixels = 4.5;
            sA = plane.Spot("0F172A", Zero.Value, 0, "A", q > 0 ? -60 : 60); sImage = plane.Spot(Fold, Image.x.Value, Image.y.Value, "A′", 45);
            double far = a * q > 0 ? x1 - 0.8 : x0 + 0.8; nameF = plane.Name("`f`", far, F(far), F(far) > q ? 90 : -90, Tube); nameCopy = plane.Name("", 0, 0, 90, Copy);
            Glow(); person = Scene.Add("FunctionsPerson"); person["Shirt"].Colour = "FACC15";
            x = Slider("x", "The technician, at `x`", Math.Ceiling(x0 * 4 + 1) / 4, Math.Floor(x1 * 4 - 1) / 4, 0.25, p + 2.5); Ask(); x.Format = v => zero.Closed ? Text.Num(v) : "?";
            Formula = () => form.Closed ? $"`f(x) = col({InkF} ; {Fraction1}) = col({InkF} ; {Hyp(a, p, q)})`" : $"`f(x) = col({InkF} ; {Fraction1})`";
            Read("Above the technician", () => zero.Closed ? (x.Value == p ? "no light" : $"`f(x) = {Text.Num(F(x.Value), 2)}`") : "`f(x) = ?`");
            ReadAfter(product, "`x * f(x)`", () => x.Value == p ? "–" : Text.Num(x.Value * F(x.Value), 2));
            Clear(); Message = "Let the technician walk along the stage. The blue arrow goes from the floor up or down to the tube: it is f(x). Where does it point up, and where down?";
        }
        /// <summary>The glass tube, a little in front of the plane, and the floor of the stage.</summary>
        void Glow()
        {
            var tubes = new System.Collections.Generic.List<System.Collections.Generic.IList<V3>>(); System.Collections.Generic.List<V3> path = null;
            for (int i = 0; i <= 480; i++)
            {
                double u = x0 + (x1 - x0) * i / 480, y = F(u); if (!Expr.Real(y) || y <= y0 || y >= y1) { path = null; continue; } if (path == null) tubes.Add(path = new System.Collections.Generic.List<V3>());
                var at = plane.At(u, y) + new V3(0, 0, 0.5); if (path.Count == 0 || (at - path[path.Count - 1]).Length > 0.3) path.Add(at);
            }
            Scene.Shape("93C5FD", 1, true).Tubes(tubes.Where(s => s.Count > 1), 0.13);
            double left = plane.At(x0, 0).X - 6, right = plane.At(x1, 0).X + 6, deck = plane.At(0, 0).Y; Scene.Shape("8B5E34").Boxes(new[] { (new V3(left, deck - 0.16, 0.35), new V3(right, deck - 0.02, 2.2)) });
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); plane.Numbers = plane.Grid = zero.Closed; edgeX.Visible = edgeY.Visible = form.Closed;
            double v = x.Value, off = 3.5 * plane.Pixel / plane.UnitX; double In(double z) => Math.Max(y0, Math.Min(y1, z));
            person.At = plane.At(v, 0) + new V3(0, 0, 0.75); person.Scale = 1.05; upF.To((v - off, 0), (v - off, v == p ? 0 : In(F(v)))); upF.Visible = v != p && Math.Abs(F(v)) > (y1 - y0) * 0.012;
            copy.Visible = nameCopy.Visible = show > 0; newX.Visible = show == 1; nameCopy.Text = show == 1 ? "`g`" : "`h`";
            if (show > 0) { double c = show == 1 ? -p + (a * q > 0 ? -4 : 4) : p + 4; c = Math.Max(x0 + 0.8, Math.Min(x1 - 0.8, c)); nameCopy.To(c, copy.F(c)); nameCopy.Side = copy.F(c) > 0 ? 90 : -90; }
            sImage.Visible = sImage.Name.Visible = fold.Visible && landed;
        }
        void Clear() { show = 0; fold.Visible = landed = false; foreach (var b in bars) b.Visible = false; }
        Action Walk(string say, double at, Action also = null) => () => { Clear(); x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(at * 4) / 4)); also?.Invoke(); Message = say; };
        /// <summary>Green bars on the x-axis for an answer.</summary>
        void Bars(string set)
        {
            var parts = set.Split(new[] { " or " }, StringSplitOptions.None).Select(NumberLine.Read).ToArray();
            for (int i = 0; i < parts.Length && i < bars.Length; i++) { var piece = parts[i].Pieces[0]; bars[i].To((Math.Max(x0, piece.Low), 0), (Math.Min(x1, piece.High), 0)); bars[i].Visible = true; }
        }
        void ShowFold() { fold.Visible = true; double r = Math.Min(x1 - x0, y1 - y0); double s = up ? 1 : -1; fold.To((p - r, q - s * r), (p + r, q + s * r)); }

        void Ask()
        {
            string coef = q == 1 ? "" : q == -1 ? "-" : $"{q}", bracket = $"({Shift("x", p)})", z = $"{Zero}", sign = more ? ">=" : "<=";
            Questions.Add(form = new Question
            {
                Number = "1.1", Concept = "A hyperbola as one fraction and in the form a/(x − p) + q", Marks = 2, Level = 2,
                Ask = $"Show that `f(x)` can be written as `f(x) = {Hyp(a, p, q)}`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`f(x) = ({coef}{bracket} {Term(a)})/{bracket}`", $"`= ({coef}{bracket})/{bracket} {Term(a)}/{bracket}`", $"`= {Hyp(a, p, q)}`" },
                    Extra = new[] { $"`f(x) = ({coef}x)/x {Term(C)}/{Sub(-p)}`" }
                },
                Why = $"Write the top as a multiple of the bottom and a number left over: `{Poly("x", q, C)} = {coef}{bracket} {Term(a)}`. Then split the fraction. You may never cancel `x` in a sum.",
                Show = Walk("Look at the top of the fraction. Which multiple of the bottom is close to it? What is left over?", p + 3)
            });
            Questions.Add(range = new Question
            {
                Number = "1.2", Concept = "Range of a hyperbola", Marks = 1, Level = 1, Ask = "Write down the range of `f`.", Reply = Hinted(Reply.Interval($"y != {q}"), "such as y ≠ 3"),
                Slips = { new Slip { Code = "gave-the-domain", Typed = () => $"x != {p}", Help = "That is the domain. The range is about the values of `y`." }, new Slip { Code = "used-p", Typed = () => $"y != {p}", Help = $"`{p}` belongs to the vertical asymptote. Which line does the tube never reach, far to the left and right?" }, new Slip { Code = "range-from-fraction", Typed = () => $"y != {C}", Help = "Write `f` in the form of question 1.1 first. Then read the horizontal asymptote." } },
                Working = () => new[] { $"The horizontal asymptote is `y = {q}`.", $"`y elem RR`, `y != {q}`" },
                Show = Walk("Walk far to the left and far to the right. How high is the tube there? Which height does it never reach?", x0 + 1.2), Prove = Walk($"The dashed horizontal line is y = {q}. The tube comes closer and closer to it, but never touches it.", x1 - 1.2)
            });
            Questions.Add(zero = new Question
            {
                Number = "1.3", Concept = "x-intercept of a hyperbola", Marks = 2, Level = 2, Ask = "Calculate the coordinates of A.", Reply = Reply.Point(Zero, 0),
                Slips = { new Slip { Code = "sign-of-q", Typed = () => Point(p + new Fraction(a, q), 0), Help = $"First take `{q}` to the other side. What happens to its sign?" }, new Slip { Code = "found-y-intercept", Typed = () => Point(0, q - new Fraction(a, p)), Help = "That is where the graph cuts the `y`-axis. At A, `y = 0`." }, new Slip { Code = "top-only-wrong-sign", Typed = () => Point(new Fraction(C, q), 0), Help = $"The top of the fraction is 0 when `{Poly("x", q, C)} = 0`. Check the sign when you solve." } },
                Working = () => new[] { $"`{Fraction1} = 0`, so `{Poly("x", q, C)} = 0`", $"`x = {z}`, so `A({z} ; 0)`" },
                Show = Walk("At A the tube touches the floor of the stage. How long is the blue arrow there?", Zero.Value + (Zero.Value < p ? -1.5 : 1.5)), Prove = Walk($"The technician stands at A. There f(x) = 0.", Zero.Value)
            });
            string H(int n, string right, string left) => n > 0 ? $"{Math.Abs(n)} {(Math.Abs(n) == 1 ? "unit" : "units")} to the {right}" : $"{Math.Abs(n)} {(Math.Abs(n) == 1 ? "unit" : "units")} to the {left}";
            string V(int n) => $"{Math.Abs(n)} {(Math.Abs(n) == 1 ? "unit" : "units")} {(n > 0 ? "up" : "down")}";
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Describe a translation of a hyperbola", Marks = 2, Level = 2, Ask = $"Describe how the graph of `y = {a}/x` must be moved to give the graph of `f`.",
                Options = new[] { $"{H(p, "right", "left")} and {V(q)}", $"{H(-p, "right", "left")} and {V(q)}", $"{H(p, "right", "left")} and {V(-q)}", $"{H(q, "right", "left")} and {V(p)}" }, Right = 0,
                Why = $"`y = {a}/x` has the asymptotes `x = 0` and `y = 0`. The graph of `f` has them at `x = {p}` and `y = {q}`. So every point moves as M(0 ; 0) moves to `{Point(p, q)}`.",
                Slips = { new Slip { Option = 1, Code = "shift-direction", Help = $"In `{bracket}` the bottom is 0 when `x = {p}`. Is that to the left or to the right of 0?" }, new Slip { Option = 2, Code = "shift-up-or-down", Help = $"`{Term(q)}` is outside the fraction. It changes every height by the same amount." }, new Slip { Option = 3, Code = "swapped-shifts", Help = "The number in the bracket moves the graph left or right. The number outside moves it up or down." } },
                Show = Walk("The two dashed lines are the asymptotes of f. Where are the asymptotes of y = a/x? How far, and which way, did they move?", p + 2)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Domain after a reflection in the y-axis", Marks = 2, Level = 3, Ask = "The graph of `f` is reflected in the `y`-axis to give the graph of `g`. Write down the domain of `g`.", Reply = Hinted(Reply.Interval($"x != {-p}"), "such as x ≠ 7"),
                Slips = { new Slip { Code = "forgot-the-reflection", Typed = () => $"x != {p}", Help = "That is the domain of `f`. In a mirror on the `y`-axis, the vertical asymptote moves to the other side." }, new Slip { Code = "gave-the-range", Typed = () => $"y != {q}", Help = "That is the range. The domain is about `x`." } },
                Working = () => new[] { $"`g(x) = f(-x) = {a}/(-x {Term(-p)}) {Term(q)}`", $"`-x {Term(-p)} = 0` when `x = {-p}`", $"`x elem RR`, `x != {-p}`" },
                Show = Walk("Think of a mirror on the y-axis. Where does the vertical asymptote of f go in the mirror?", 0), Prove = Walk($"The pink dashed graph is g. Its vertical asymptote is x = {-p}, just as far from the y-axis on the other side.", -p + 1.5, () => show = 1)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Range after a reflection and a shift", Marks = 2, Level = 3, Ask = $"`h(x) = -f(x) {Term(t)}`. Write down the range of `h`.", Reply = Hinted(Reply.Interval($"y != {t - q}"), "such as y ≠ 3"),
                Slips = { new Slip { Code = "forgot-the-shift", Typed = () => $"y != {-q}", Help = $"That is the range of `-f(x)`. Then every height changes by `{Term(t)}`." }, new Slip { Code = "forgot-the-reflection", Typed = () => $"y != {q + t}", Help = "`-f(x)` turns the graph upside down in the `x`-axis first. What happens to its horizontal asymptote?" }, new Slip { Code = "order-of-steps", Typed = () => $"y != {q - t}", Help = $"First reflect: `y = {q}` becomes `y = {-q}`. Then shift by `{Term(t)}`." } },
                Working = () => new[] { $"`-f(x)` reflects the graph in the `x`-axis: the asymptote `y = {q}` becomes `y = {-q}`.", $"`{Term(t)}` moves it to `y = {-q} {Term(t)} = {t - q}`", $"`y elem RR`, `y != {t - q}`" },
                Show = Walk("First turn the tube upside down in the floor of the stage. Then lift or lower every point by the same amount. Follow the horizontal asymptote.", p + 3), Prove = Walk($"The pink dashed graph is h. It never reaches the height y = {t - q}.", p + 3, () => show = 2)
            });
            string own = Set(more), other = Set(!more);
            Questions.Add(product = new Question
            {
                Number = "1.7", Concept = "Where x times a hyperbola is not negative or not positive", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = $"For which values of `x` is `x * f(x) {sign} 0`?", Reply = Reply.Interval(own),
                Follow = () => After(zero, s => { double v = Pair(s).x; if (Math.Abs(v - p) < 1e-9 || Math.Abs(v) < 1e-9) return null; return Reply.Interval(Where(more ? Math.Sign(q) : -Math.Sign(q), (new Fraction((long)Math.Round(v * 1000), 1000), false), (0, false), (p, true))); }),
                Slips =
                {
                    new Slip { Code = "wrong-side", Typed = () => other, Help = $"There `x * f(x)` is {(more ? "negative" : "positive")}, or 0. Look at the sign of `x` and the sign of `f(x)` together." },
                    new Slip { Code = "forgot-the-asymptote", Typed = () => Where(more ? Math.Sign(q) : -Math.Sign(q), (0, false), (Zero, false)), Help = "You have the right places where `x * f(x) = 0`. But `f` changes sign at its vertical asymptote too." },
                    new Slip { Code = "asymptote-included", Typed = () => Where(more ? Math.Sign(q) : -Math.Sign(q), (0, false), (Zero, false), (p, false)), Help = $"Does `f({p})` exist?" },
                    new Slip { Code = "only-f", Typed = () => Where(more ? Math.Sign(q) : -Math.Sign(q), (Zero, false), (p, true)), Help = "That is where `f(x)` has this sign. To the left of the `y`-axis, `x` is negative, and it changes the sign of the product." }
                },
                Working = () => new[] { $"`x * f(x) = 0` at `x = 0` and at A, where `x = {z}`. It has no value at the asymptote `x = {p}`.", $"`x * f(x)` is {(more ? "positive" : "negative")} where `x` and `f(x)` have {(more ? "the same sign" : "different signs")}.", $"{Each(own)}" },
                Show = Walk("Walk along the whole stage. Left of the y-axis x is negative. Is the blue arrow up or down there? Then the same right of the y-axis.", x0 + 1), Prove = Walk($"On the green parts of the floor, x·f(x) is {(more ? "positive" : "negative")} or 0. Watch the reading as you walk.", Zero.Value, () => Bars(own))
            });
            var image = Image; int c1 = up ? q - p : q + p;
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Image of a point in an axis of symmetry of a hyperbola", Marks = 3, Level = 4,
                Ask = $"A is reflected in the axis of symmetry of `f` that has a {(up ? "positive" : "negative")} gradient. Calculate the coordinates of A′, the image of A.", Reply = Reply.Point(image.x, image.y),
                Follow = () => After(zero, s => { var own1 = Pair(s); return Reply.Point(up ? $"({Num(p - q)} ; {Num(own1.x - p + q, 6)})" : $"({Num(p + q)} ; {Num(p + q - own1.x, 6)})"); }),
                Slips =
                {
                    new Slip { Code = "forgot-the-shift", Typed = () => up ? Point(0, Zero) : Point(0, -Zero), Help = $"The axis of symmetry goes through `{Point(p, q)}`, the point where the asymptotes cross, and not through the origin." },
                    new Slip { Code = "other-axis", Typed = () => up ? Point(p + q, p + q - Zero) : Point(p - q, Zero - p + q), Help = "That is the image in the other axis of symmetry. Which gradient does the question ask for?" }
                },
                Working = () => new[] { $"The axis of symmetry is `{Axis}`, through `{Point(p, q)}`.", up ? $"A reflection in `{Axis}` sends `(x ; y)` to `({Sum((1, "y"), (-c1, ""))} ; {Sum((1, "x"), (c1, ""))})`" : $"A reflection in `{Axis}` sends `(x ; y)` to `({Sum((-1, "y"), (c1, ""))} ; {Sum((-1, "x"), (c1, ""))})`", $"`A′{Point(image.x, image.y)}`, and A′ lies on the graph of `f`." },
                Show = Walk("The purple line is the axis of symmetry. Think of folding the wall along it. Where does A land?", Zero.Value, ShowFold),
                Prove = Walk("A′ lies on the tube again, because the fold puts the graph of f on itself.", image.x.Value, () => { ShowFold(); landed = true; })
            });
        }
    }
}
