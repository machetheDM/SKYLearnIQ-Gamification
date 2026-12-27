using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>A vegetable garden of L by W metres with a path of x metres on the inside, all round. The bed in the middle has an area of (L - 2x)(W - 2x).</summary>
    public class GardenPath : MathsProblem
    {
        const string Path = "B45309", Bed = "047857", InkX = "FBBF24", InkBed = "4ADE9C"; const int Most = 96;
        int l, w, x1, low; double unit;                        // the garden, the width of the path, and the width in the inequality
        int S => (l + w) / 2; int P => Area(x1); int Area(int x) => (l - 2 * x) * (w - 2 * x); int Other => S - x1;
        LabSlider x; Shape slabs, joints, soil, across; Sign signL, signW, signX, signBed; readonly Prop[] plants = new Prop[Most]; Question length, solve, most, half;

        public override string Id => "exam-algebra-garden-path";
        public override string Title => "The path in the garden";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "A path of the same width runs all round inside a garden. Solve quadratic equations and an inequality to find how wide it may be.";
        public override string[] Problem => new[]
        {
            $"The learners of a school in Mthatha have a rectangular vegetable garden. It is {l} m long and {w} m wide.",
            "They lay a path along the inside of all four sides. The path is `x` metres wide everywhere. They plant spinach on the rectangle that is left in the middle.",
            $"The area of the planted rectangle is {P} m²."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 1", "NSC November 2023 P1, question 1", "NSC May/June 2023 P1, question 1" };
        public override string Model => "The corners of a real path are not perfectly square, and plants near the edge need some space. The plants are drawn larger than they are. The lines on the path are 1 m apart.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "Area of a rectangle = length × breadth" };

        protected override void Build()
        {
            do { l = Random.Next(9, 19); w = Random.Next(6, 13); x1 = Random.Next(1, 4); low = Random.Next(1, 4); }
            while ((l + w) % 2 == 1 || l - w < 2 || l > 2 * w || w - 2 * x1 < 2 || w - 2 * low < 2 || low == x1 || Area(x1) < 14 || S - x1 <= w / 2.0 || IsSquare(64L * S * S - 32L * l * w) || EqualRoot(true) > w / 2.0 - 0.4);
            unit = Math.Min(12.4 / l, 9.6 / w); Scene.Room = "AlgebraExamGarden"; Scene.Look(0, 0, 0.3, 21, 0, 52);
            slabs = Scene.Shape("E2D3B5"); joints = Scene.Shape("B9A888"); soil = Scene.Shape("7A5236"); across = Scene.Shape(Path, 1, true); for (int i = 0; i < Most; i++) plants[i] = Scene.Add("AlgebraExamSpinach");
            signL = Sign($"{l} m", "0F172A"); signW = Sign($"{w} m", "0F172A"); signX = Sign("`x`", Path); signBed = Sign("", Bed);
            x = Slider("x", "Width of the path, `x`", 0.25, (2 * w - 1) / 4.0, 0.25, 0.5, "m"); Ask();
            Read("Path", () => $"{Num(x.Value)} m wide"); ReadAfter(most, "Planted area", () => $"{Num((l - 2 * x.Value) * (w - 2 * x.Value))} m²"); ReadAfter(half, "Area of the path", () => $"{Num(l * w - (l - 2 * x.Value) * (w - 2 * x.Value))} m²");
            Formula = () => length.Closed ? $"`({l} - 2col({InkX} ; x))({w} - 2col({InkX} ; x)) = col({InkBed} ; {P})`" : $"`\"length\" * \"breadth\" = col({InkBed} ; {P})`"; Message = "Make the path wider and narrower. What happens to the planted rectangle?";
        }
        Sign Sign(string text, string colour) { var s = Scene.Label(text, 0, 0, 0, 0.2, colour); s.Pixels = 16; return s; }
        /// <summary>The root of 8x² - 4(l + w)x + lw = 0, for a path that is as large as the bed.</summary>
        double EqualRoot(bool small) { var (a, b) = Solve(8, -4 * (l + w), l * w); return small ? a : b; }

        protected override void Pose(double dt)
        {
            double v = x.Value * unit, a = l * unit / 2, b = w * unit / 2, m = 0.6, c = a - v, d = b - v;
            slabs.Boxes(new[] { (new V3(-a, 0, m - b), new V3(a, 0.12, m - d)), (new V3(-a, 0, m + d), new V3(a, 0.12, m + b)), (new V3(-a, 0, m - d), new V3(-c, 0.12, m + d)), (new V3(c, 0, m - d), new V3(a, 0.12, m + d)) });
            joints.Boxes(Joints(v, a, b, c, d, m)); soil.Boxes(new[] { (new V3(-c, 0, m - d), new V3(c, 0.08, m + d)) }); across.Boxes(new[] { (new V3(-a, 0.14, m - 0.05 - d * 0.35), new V3(-c, 0.17, m + 0.05 - d * 0.35)) });
            int nx = Math.Max(0, (int)Math.Floor(2 * c / 0.95 + 0.2)), nz = Math.Max(0, (int)Math.Floor(2 * d / 1.05 + 0.2)), i = 0;
            for (int p = 0; p < nx; p++) for (int q = 0; q < nz && i < Most; q++) { var s = plants[i++]; s.Visible = true; s.At = new V3(-c + 2 * c * (p + 0.5) / nx, 0.07, m - d + 2 * d * (q + 0.5) / nz); s.Turn = new V3(0, (p * 67 + q * 41) % 360, 0); s.Scale = 0.85; }
            for (; i < Most; i++) plants[i].Visible = false;
            signL.At = new V3(0, 0.2, m - b - 0.75); signW.At = new V3(a - 0.05, 0.3, m + b * 0.45); signX.At = new V3(-a - 0.5, 0.3, m - d * 0.35); signBed.At = new V3(0, 0.9, m); signBed.Text = most.Closed || solve.Closed && Math.Abs(x.Value - x1) < 1e-9 ? $"{Num((l - 2 * x.Value) * (w - 2 * x.Value))} m²" : "planted";
        }
        /// <summary>The lines between the slabs, 1 m apart: along the path from the outside, and across it.</summary>
        IEnumerable<(V3 low, V3 high)> Joints(double v, double a, double b, double c, double d, double m)
        {
            (V3, V3) Line(double x0, double z0, double x1, double z1) => (new V3(x0 - 0.02, 0.1, m + z0 - 0.02), new V3(x1 + 0.02, 0.13, m + z1 + 0.02));
            for (int i = 1; i < l; i++) { double p = -a + i * unit; if (p <= -c || p >= c) yield return Line(p, -b, p, b); else { yield return Line(p, -b, p, -d); yield return Line(p, d, p, b); } }
            for (int i = 1; i < w; i++) { double q = -b + i * unit; if (q <= -d || q >= d) yield return Line(-a, q, a, q); else { yield return Line(-a, q, -c, q); yield return Line(c, q, a, q); } }
        }
        Action Look(string say, double at) => () => { x.Value = Math.Min(x.Max, at); Message = say; };

        void Ask()
        {
            string A = $"({l} - 2x)", B = $"({w} - 2x)"; int k = S * x1 - x1 * x1, top = Area(low);
            Questions.Add(length = new Question
            {
                Number = "1.1", Concept = "Write a length with x", Marks = 1, Level = 1, Ask = "Write down the length of the planted rectangle in terms of `x`.", Reply = Reply.Expression($"{l} - 2x"),
                Slips = { new Slip { Code = "one-side-only", Typed = () => $"{l} - x", Help = "Is there a path on one side of the plants, or on both sides?" } }, Working = () => new[] { $"`{l} - x - x = {l} - 2x`" },
                Show = Look("Follow the garden from its left side to its right side. How often do you cross the path?", 1)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Show that the quadratic equation is true", Marks = 3, Level = 2, Ask = $"Show that `{Poly("x", 1, -S, k)} = 0`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"`{A}{B} = {P}`", $"`{l * w} - {2 * l}x - {2 * w}x + 4x^2 = {P}`", $"`4x^2 - {2 * (l + w)}x + {l * w - P} = 0`", $"`{Poly("x", 1, -S, k)} = 0`" }, Extra = new[] { $"`{l * w} + 4x^2 = {P}`" } },
                Why = $"Each term of the first bracket is multiplied by each term of the second one. Dividing both sides by 4 makes the numbers smaller, and the roots stay the same."
            });
            Questions.Add(solve = new Question
            {
                Number = "1.3", Concept = "Solve by factors", Marks = 3, Level = 1, Ask = $"Solve for `x`: `{Poly("x", 1, -S, k)} = 0`.", Reply = Reply.Values(Roots(x1, Other)),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(-x1, -Other), Help = "Which `x` makes each bracket 0?" } }, Working = () => new[] { $"`{Factor("x", x1)}{Factor("x", Other)} = 0`", $"`{Roots(x1, Other)}`" },
                Show = Look($"Find two numbers with a product of {k} and a sum of {Num(-S).Replace("-", "−")}. They go into the two brackets.", 0.5), Prove = Look($"With a path of {x1} m, the planted area is {P} m².", x1)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Reject a root that doesn't fit", Marks = 2, Level = 2, Ask = "Only one of the two roots can be the width of the path. Why must the other root be rejected?",
                Options = new[] { "With the larger root, both sides of the planted rectangle would be negative.", "The larger root does not make the equation true.", "We always take the smaller root of a quadratic equation.", "With the larger root, the planted area would be negative." },
                Why = $"`{l} - 2({Other}) = {l - 2 * Other}` and `{w} - 2({Other}) = {w - 2 * Other}`. The product of two negative numbers is `{P}`, so the equation is true, but no side can have such a length.",
                Slips = { new Slip { Option = 1, Code = "root-not-true", Help = "Test it. Both roots make the equation true." }, new Slip { Option = 2, Code = "smaller-root-rule", Help = "There is no such rule. Put the root into the lengths of the sides." }, new Slip { Option = 3, Code = "product-of-negatives", Help = "What sign does the product of two negative numbers have?" } },
                Show = Look("This is nearly the widest path that fits. Compare its width with your two roots.", 99)
            });
            int m = 2 + Random.Next(4), n = 1 + Random.Next(3), right = (m + n) * 2; string first = $"`(x - {n})(x + {m}) = {right}`";
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "One side must be zero before you use factors", Marks = 2, Level = 1, IsSolution = true, Right = 1, Ask = $"Lwazi solves another equation. Which line has the first mistake?",
                Options = new[] { first, $"`x - {n} = {right}` or `x + {m} = {right}`", $"`x = {right + n}` or `x = {right - m}`" },
                Why = $"Only a product that is 0 needs a factor that is 0. First multiply out and make one side 0: `{Poly("x", 1, m - n, -m * n - right)} = 0`.",
                Slips = { new Slip { Option = 2, Code = "mistake-later", Help = "This line follows from the one above it. Look earlier." }, new Slip { Option = 0, Code = "mistake-earlier", Help = "This is the equation itself. Look at the next line." } }
            });
            int big = S - low;
            Questions.Add(most = new Question
            {
                Number = "1.6", Concept = "A quadratic inequality in a real place", Marks = 4, Level = 3, Uses = new[] { "x" }, Ask = $"Next year the planted area must be at least {top} m². For which widths `x` of the path is this true? Work with an inequality.",
                Reply = Reply.Interval($"0 < x <= {low}"), Slips = { new Slip { Code = "forgot-the-context", Typed = () => $"x <= {low} or x >= {big}", Help = "That solves the inequality. But which of these numbers can be the width of a path in this garden?" }, new Slip { Code = "negative-width", Typed = () => $"x <= {low}", Help = "Can the width of a path be negative or 0?" }, new Slip { Code = "between-the-roots", Typed = () => $"{low} <= x <= {big}", Help = "Does a wider path leave more or less space for plants?" }, new Slip { Code = "equal-left-out", Typed = () => $"0 < x < {low}", Help = $"\"At least {top}\" means {top} or more. Which sign do you need?" } },
                Working = () => new[] { $"`{A}{B} >= {top}`", $"`{Poly("x", 1, -S, S * low - low * low)} >= 0`", $"`{Factor("x", low)}{Factor("x", big)} >= 0`, with the critical values {low} and {big}", $"`x <= {low}` or `x >= {big}`", $"The path has a positive width and must fit into {w} m, so `0 < x <= {low}`." },
                Show = Look("Move the slider. Does the planted area grow or shrink when the path gets wider?", 0.5), Prove = Look($"At `x = {low}` the planted area is exactly {top} m². With a narrower path it is larger.", low)
            });
            double r = EqualRoot(true), far = EqualRoot(false); int g = (int)Gcd(Gcd(8, 4 * (l + w)), l * w), qa = 8 / g, qb = -4 * (l + w) / g, qc = l * w / g;
            Questions.Add(half = new Question
            {
                Number = "1.7", Concept = "Quadratic formula in a problem", Marks = 4, Level = 3, Unit = "m", Uses = new[] { "x" }, Ask = "How wide must the path be if the path and the planted rectangle have the same area? Give your answer correct to TWO decimal places.",
                Reply = Reply.Rounded(r, 2), Slips = { new Slip { Code = "one-side-only", Typed = () => Fixed(2 * r, 2), Help = "The path takes space on both sides of the plants. Did you subtract `x` twice from each side of the garden?" }, new Slip { Code = "forgot-the-context", Typed = () => Fixed(far, 2), Help = "That is a root of the right equation. But does a path of this width fit into the garden?" } },
                Working = () => new[] { $"The planted area is half of the garden: `{A}{B} = {Num(l * w / 2.0)}`", $"`{Poly("x", qa, qb, qc)} = 0`" }.Concat(ByFormula(qa, qb, qc).Skip(1)).Append($"`x = {Fixed(far, 2)}` does not fit into the garden, so `x = {Fixed(r, 2)}` m.").ToArray(),
                Show = Look("The path and the green part must be equally large. What part of the whole garden is each of them then?", 0.5), Prove = Look("The path and the planted part are now nearly equal. The slider moves in steps of 0,25 m.", Math.Round(r * 4) / 4)
            });
        }
    }
}
