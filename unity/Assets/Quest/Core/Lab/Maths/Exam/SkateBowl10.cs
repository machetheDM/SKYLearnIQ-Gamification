using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, functions. The cut through a skate bowl is the parabola f(x) = ax² + q, and a straight rail runs from the
    /// rim A(−p ; 0) down to the bottom B(0 ; q). The learner finds a and q, the range, the equation of the rail, where the rail is
    /// above the bowl, a vertical distance, a reflection and when f(x) = k has no roots. q = −ap², so the rail meets f only at A and B.
    /// </summary>
    public class SkateBowl10 : MathsProblem, IGrade10
    {
        int a, p, q, t0; Plane plane; Curve bowl, mirror; Outline rail, drop, level; Spot sA, sB, sC, sE, sM, sN; Name nameF, nameG, nameH;
        LabSlider t, k; Question findA, railEq, reflect, none; bool showMirror, showLevel, showDrop;

        public override string Id => "exam-g10-functions-skate-bowl";
        public override string Title => "The skate bowl";
        public override string Topic => "Functions";
        public override string Aim => "Read a parabola and a straight line off the cut through a skate bowl: their equations, where one is above the other, and a reflection.";
        double F(double x) => a * x * x + q; double G(double x) => -a * p * x + q; int E => p + 1;
        public override string[] Problem => new[]
        {
            "A skate park in Durban has a bowl. The board shows a cut through it: the ground is the `x`-axis, and one unit is half a metre.",
            $"The bowl is the graph of `f(x) = ax^2 + q`. It cuts the `x`-axis at A(−{p} ; 0) and C({p} ; 0), its lowest point is B on the `y`-axis, and the top of its wall is E({E} ; {F(E)}).",
            "A straight rail `g` runs from A at the rim down to B at the bottom of the bowl."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P1, question 5", "EC November 2018 Grade 10 P1 (a parabola and a straight line)", "NW November 2024 Grade 10 P1 (a parabola and a straight line)" };
        public override string Model => "A real bowl has a flat bottom and a lip at the top. Here it is one parabola.";
        public override string[] DataSheet => new[] { "`y = ax^2 + q`: the turning point is `(0 ; q)`.", "Gradient: `m = (y_2 - y_1)/(x_2 - x_1)`" };

        protected override void Build()
        {
            var pairs = new[] { (1, 2), (1, 3), (1, 4), (2, 2), (2, 3) }; (a, p) = pairs[Random.Next(pairs.Length)]; q = -a * p * p; t0 = -(1 + Random.Next(p - 1));
            Scene.Room = "FunctionsPark";
            double top = F(E) + 2, low = q - 2, tall = top - low, uy = (2 * p + 5) * 0.62 / tall;
            plane = new Plane(Scene, -p - 2.5, p + 2.5, low, top, 1, uy, new V3(0, -low * uy + 0.4, 0)) { StepX = 1, StepY = tall > 24 ? 4 : 2 };
            bowl = plane.Curve("2563EB", F); bowl.Pixels = 5; mirror = plane.Curve("9333EA", x => -F(x)); mirror.Dashed = true; mirror.Pixels = 4;
            rail = plane.Line("DC2626", (-p, 0), (0, q)); rail.Pixels = 5; drop = plane.Line("16A34A"); drop.Pixels = 6; level = plane.Line("EA580C"); level.Pixels = 3; level.Dashed = true;
            sA = plane.Spot("0F172A", -p, 0, "A", 135); sC = plane.Spot("0F172A", p, 0, "C", 45); sB = plane.Spot("0F172A", 0, q, "B", -45); sE = plane.Spot("0F172A", E, F(E), "E", 0);
            sM = plane.Spot("16A34A", 0, 0, "M", 180); sN = plane.Spot("16A34A", 0, 0, "N", -135);
            nameF = plane.Name("`f`", p + 1.6, F(p + 1.6), 180, "1D4ED8"); nameG = plane.Name("`g`", -p / 2.0, G(-p / 2.0), 30, "B91C1C"); nameH = plane.Name("`h`", p + 1.6, -F(p + 1.6), 180, "7E22CE");
            t = Slider("t", "The line `x = t`", -p, 0, 0.5, t0); k = Slider("k", "The line `y = k`", low + 0.5, top - 0.5, 0.5, q + 2); k.Visible = () => showLevel;
            Ask();
            Formula = () => findA.Closed ? $"`f(x) = {Sum((a, "x^2"), (q, ""))}`" + (railEq.Closed ? $" and `g(x) = {Sum((-a * p, "x"), (q, ""))}`" : "") : "`f(x) = ax^2 + q`";
            Read("MN", () => findA.Closed && railEq.Closed ? Num(G(t.Value) - F(t.Value)) : "?");
            Message = "Move the line `x = t` between A and B. Where is the rail above the bowl?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); double v = t.Value; drop.Visible = sM.Visible = sN.Visible = sM.Name.Visible = sN.Name.Visible = showDrop; drop.To((v, F(v)), (v, G(v)));
            sM.X = v; sM.Y = G(v); sN.X = v; sN.Y = F(v); sM.Name.To(v, G(v)); sN.Name.To(v, F(v));
            mirror.Visible = nameH.Visible = showMirror && reflect.Closed; level.Visible = showLevel; level.To((-p - 2.5, k.Value), (p + 2.5, k.Value));
        }

        void Clear() { showMirror = showLevel = false; showDrop = true; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            string f = Sum((a, "x^2"), (q, "")), g = Sum((-a * p, "x"), (q, "")); int mn = a * -t0 * (t0 + p);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The turning point gives q", Marks = 1, Level = 1, Ask = $"B is the point (0 ; {q}). Write down the value of `q`.", Reply = Reply.Exact(q.ToString()),
                Slips = { new Slip { Code = "depth-not-sign", Typed = () => (-q).ToString(), Help = "B is below the ground, so `q` is negative." } },
                Working = () => new[] { $"`q = {q}`" }, Show = Look("B is the turning point, on the `y`-axis.")
            });
            Questions.Add(findA = new Question
            {
                Number = "1.2", Concept = "A point on the graph gives a", Marks = 2, Level = 2, Ask = "Use the point C to calculate the value of `a`.", Reply = Reply.Exact(a.ToString()),
                Slips = { new Slip { Code = "forgot-square", Typed = () => Num(-q / (double)p), Help = $"Square the `x`-value: `0 = a({p})^2 + q`." } },
                Working = () => new[] { $"`0 = a({p})^2 - {-q}`", $"`{p * p}a = {-q}`", $"`a = {a}`" }, Show = Look("C is on the graph, so its coordinates make the equation true.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The range of a parabola", Marks = 2, Level = 1, Ask = "Write down the range of `f`.", Reply = Reply.Interval($"y >= {q}"),
                Slips = { new Slip { Code = "upside-down", Typed = () => $"y <= {q}", Help = "The bowl opens upwards, so B is the lowest point." } },
                Working = () => new[] { $"`y >= {q}`, or `y in [{q} ; oo)`" }
            });
            Questions.Add(railEq = new Question
            {
                Number = "1.4", Concept = "The equation of a straight line", Marks = 3, Level = 2, Ask = "Determine the equation of the rail `g`.", Reply = Reply.Equation($"y = {g}", "y"),
                Slips = { new Slip { Code = "gradient-upside-down", Typed = () => $"y = -x/{a * p} - {-q}", Help = "Gradient is the change in `y` over the change in `x`." }, new Slip { Code = "gradient-sign", Typed = () => $"y = {a * p}x - {-q}", Help = "The rail goes down from A to B, so its gradient is negative." } },
                Working = () => new[] { $"`m = ({q} - 0)/(0 - (-{p})) = {-a * p}`", $"`c = {q}`", $"`g(x) = {g}`" },
                Show = Look("The rail goes from A down to B. How far down, for how far across?")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Where one graph is above the other", Marks = 2, Level = 2, Ask = "For which values of `x` is `g(x) >= f(x)`?", Reply = Reply.Interval($"-{p} <= x <= 0"),
                Slips = { new Slip { Code = "outside", Typed = () => $"x <= -{p} or x >= 0", Help = "Look where the red rail is above the blue bowl." }, new Slip { Code = "open-ends", Typed = () => $"-{p} < x < 0", Help = "At A and B the graphs are equal, and `>=` lets them in." } },
                Working = () => new[] { "The rail is on or above the bowl from A to B", $"`-{p} <= x <= 0`" },
                Show = Look("Move the line `x = t`. Where is the red rail above the blue bowl?"), Prove = Look("At A and B the two graphs meet.", () => t.Value = -p)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A vertical distance between graphs", Marks = 2, Level = 2, Ask = $"The line `x = {t0}` cuts the rail at M and the bowl at N. Calculate the length of MN.", Reply = Reply.Exact(mn.ToString()),
                Slips = { new Slip { Code = "bowl-only", Typed = () => Num(-F(t0)), Help = "MN goes from the bowl up to the rail, not up to the ground." } },
                Working = () => new[] { $"`MN = g({t0}) - f({t0})`", $"`= {Num(G(t0))} - ({Num(F(t0))}) = {mn}`" },
                Show = Look("Read M on the rail and N on the bowl. Which one is higher?", () => t.Value = t0)
            });
            Questions.Add(reflect = new Question
            {
                Number = "1.7", Concept = "A reflection in the x-axis", Marks = 2, Level = 2, Ask = "The graph of `h` is the reflection of `f` in the `x`-axis. Write down the equation of `h`.", Reply = Reply.Equation($"y = {Sum((-a, "x^2"), (-q, ""))}", "y"),
                Slips = { new Slip { Code = "only-a-turned", Typed = () => $"y = {Sum((-a, "x^2"), (q, ""))}", Help = "A reflection in the `x`-axis turns every `y`-value around, also `q`." } },
                Working = () => new[] { "`h(x) = -f(x)`", $"`h(x) = {Sum((-a, "x^2"), (-q, ""))}`" },
                Prove = Look("The purple graph is `h`. Each of its points is a point of `f` turned over the `x`-axis.", () => showMirror = true)
            });
            Questions.Add(none = new Question
            {
                Number = "1.8", Concept = "When an equation has no roots", Marks = 2, Level = 3, Ask = "For which values of `k` does the equation `f(x) = k` have no real roots?", Reply = Reply.Interval($"k < {q}"),
                Slips = { new Slip { Code = "bottom-included", Typed = () => $"k <= {q}", Help = $"When `k = {q}`, the line touches the bowl at B, so there is one root." }, new Slip { Code = "above", Typed = () => $"k > {q}", Help = "Move the line `y = k`. Where does it miss the bowl?" } },
                Working = () => new[] { "The line `y = k` must miss the graph", $"`k < {q}`" },
                Show = Look("Move the line `y = k`. When does it miss the bowl?", () => showLevel = true)
            });
            Clear();
        }
    }
}
