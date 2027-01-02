using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, algebraic expressions and exponents. A school garden is cut into plots whose sides are expressions in x metres.
    /// The plan on the board shows each area as a rectangle made of parts, so that a factorised area is a length times a breadth.
    /// The questions ask what question 1 of a Grade 10 paper asks: factorise, simplify fractions, and simplify with exponents.
    /// </summary>
    public class GardenPlots10 : MathsProblem, IGrade10
    {
        const string InkA = "2563EB", InkB = "16A34A", InkCut = "DC2626", Ink = "0F172A";
        int p, q, m, k, c, g1, g2, h, t;       // plot A is (x + p)(x + q); plot B is x² − m²; 1.3 is kx³ − kc²x; grouping; cubes with h; exponents with t
        Plane plane; Outline[] partsA = new Outline[4]; Outline squareB, cutB; Name[] namesA = new Name[4]; Name sideA1, sideA2, sideB, sideCut, titleA, titleB;
        LabSlider x; Question q1, q2; int focus;

        public override string Id => "exam-g10-algebra-garden-plots";
        public override string Title => "Plots in the school garden";
        public override string Topic => "Algebraic expressions";
        public override string Aim => "The areas of garden plots are expressions in `x`. Factorise them, simplify fractions, and simplify expressions with exponents.";
        public override string[] Problem => new[]
        {
            "The learners of a school in Kimberley plan new plots in their garden. All lengths are in metres, and `x` is a length that they will choose later.",
            $"Plot A is a rectangle with an area of `{A} m^2`. Plot B is a square with sides of `x` m, with a square of {m} m by {m} m taken out of one corner for a water tank.",
            "The plan on the board shows plot A as a large square, two strips and a small square, and plot B with the tank cut out."
        };
        string A => Sum((1, "x^2"), (p + q, "x"), (p * q, ""));
        public override string[] PastPapers => new[] { "NW November 2024 Grade 10 P1 (factorising and fractions)", "Hudson Park HS November 2024 Grade 10 P1 (factorising, exponents)", "GP November 2022 Grade 10 P1, question 1" };
        public override string Model => "Real plots have paths between them. Here the plots are rectangles that touch, drawn for one value of `x`.";
        public override string[] DataSheet => new[] { "`a^2 - b^2 = (a - b)(a + b)`", "`a^3 + b^3 = (a + b)(a^2 - ab + b^2)` and `a^3 - b^3 = (a - b)(a^2 + ab + b^2)`", "`a^m * a^n = a^(m + n)`, `(a^m)^n = a^(mn)`, `a^(-n) = 1/a^n`" };

        protected override void Build()
        {
            do { p = 2 + Random.Next(5); q = p + 1 + Random.Next(5); m = 2 + Random.Next(4); } while (m == p || m == q);
            k = 2 + Random.Next(4); c = 2 + Random.Next(5); g1 = 2 + Random.Next(5); g2 = 2 + Random.Next(5); while (g2 == g1) g2++; h = 2 + Random.Next(4); t = 2 + Random.Next(3);
            Scene.Room = "AlgebraYard";
            plane = new Plane(Scene, -0.5, 24, -1.5, 14, 0.5, 0.5, new V3(0, 0.2, 0)) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            string[] fill = { "BFDBFE", "DBEAFE", "DBEAFE", "93C5FD" };
            for (int i = 0; i < 4; i++) { partsA[i] = plane.Polygon(InkA, fill[i], (0, 0)); partsA[i].Alpha = 0.8; partsA[i].Pixels = 2; namesA[i] = plane.Name("", 0, 0, 0, Ink); namesA[i].Middle = true; namesA[i].Fixed = true; namesA[i].Pixels = 14; }
            squareB = plane.Polygon(InkB, "BBF7D0", (0, 0)); squareB.Alpha = 0.8; squareB.Pixels = 2; cutB = plane.Polygon(InkCut, "FECACA", (0, 0)); cutB.Alpha = 0.9; cutB.Pixels = 2;
            Name N(string colour) { var n = plane.Name("", 0, 0, 0, colour); n.Fixed = true; n.Pixels = 15; return n; }
            sideA1 = N(InkA); sideA2 = N(InkA); sideB = N(InkB); sideCut = N(InkCut); titleA = N(InkA); titleB = N(InkB); titleA.Text = "Plot A"; titleB.Text = "Plot B";
            x = Slider("x", "Length `x` on the plan", m + 1, 10, 0.5, m + 3, "m");
            Ask();
            Formula = () => $"Plot A: `{A}`, plot B: `x^2 - {m * m}`";
            Message = "Move `x`. Each plot keeps its shape. Which parts make up each area?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(60, 60); double X = x.Value, s = 0.9;
            double w = (X + q) * s, hgt = (X + p) * s, xs = X * s, ps = p * s, qs = q * s;
            (double, double)[] Box(double x0, double y0, double x1, double y1) => new[] { (x0, y0), (x1, y0), (x1, y1), (x0, y1) };
            partsA[0].To(Box(0, 0, xs, xs)); partsA[1].To(Box(xs, 0, w, xs)); partsA[2].To(Box(0, xs, xs, hgt)); partsA[3].To(Box(xs, xs, w, hgt)); foreach (var o in partsA) o.Closed = true;
            var mids = new[] { (xs / 2, xs / 2), (xs + qs / 2, xs / 2), (xs / 2, xs + ps / 2), (xs + qs / 2, xs + ps / 2) }; string[] words = { "`x^2`", $"`{q}x`", $"`{p}x`", $"{p * q}" };
            for (int i = 0; i < 4; i++) { namesA[i].To(mids[i].Item1, mids[i].Item2); namesA[i].Text = words[i]; }
            sideA1.To(w / 2, -0.9); sideA1.Text = q1.Closed ? $"`x + {q}`" : "?"; sideA2.To(-0.6, hgt / 2); sideA2.Text = q1.Closed ? $"`x + {p}`" : "?"; titleA.To(w / 2, hgt + 0.8);
            double bx = Math.Max(w, 8) + 2, bs = xs, cs = m * s; squareB.To(Box(bx, 0, bx + bs, bs)); squareB.Closed = true; cutB.To(Box(bx + bs - cs, bs - cs, bx + bs, bs)); cutB.Closed = true;
            sideB.To(bx + bs / 2, -0.9); sideB.Text = "`x`"; sideCut.To(bx + bs - cs / 2, bs - cs / 2); sideCut.Text = $"{m}"; titleB.To(bx + bs / 2, bs + 0.8);
            plane.Window(-1.5, bx + bs + 1, -1.8, Math.Max(hgt, bs) + 1.6);
            foreach (var o in partsA) o.Alpha = focus == 2 ? 0.25 : 0.8; squareB.Alpha = cutB.Alpha = focus == 1 ? 0.25 : 0.85;
        }

        Action Look(string say, int on = 0, Action also = null) => () => { focus = on; also?.Invoke(); Message = say; };

        void Ask()
        {
            string fA = $"(x + {p})(x + {q})";
            Questions.Add(q1 = new Question
            {
                Number = "1.1", Concept = "Factorise a trinomial", Marks = 2, Level = 1, Ask = "Factorise the area of plot A to find the length and the breadth of plot A.", Reply = Reply.Expression(fA, Form.Factors),
                Slips = { new Slip { Code = "factors-of-wrong-sign", Typed = () => $"(x - {p})(x - {q})", Help = $"Multiply out your brackets: the middle term must be `+{p + q}x`." }, new Slip { Code = "factors-add-to-product", Typed = () => $"(x + 1)(x + {p * q})", Help = $"The two numbers must multiply to {p * q} AND add up to {p + q}." } },
                Working = () => new[] { $"Two numbers with a product of {p * q} and a sum of {p + q}: {p} and {q}", $"`{A} = {fA}`" },
                Show = Look("The four parts of plot A fit together into one rectangle. What are its two sides?", 1), Prove = Look("The sides of plot A are the two factors.", 1)
            });
            Questions.Add(q2 = new Question
            {
                Number = "1.2", Concept = "Difference of two squares", Marks = 2, Level = 1, Ask = "Write the area of plot B as an expression, and factorise it.", Reply = Reply.Expression($"(x - {m})(x + {m})", Form.Factors),
                Slips = { new Slip { Code = "square-of-difference", Typed = () => $"(x - {m})^2", Help = $"`(x - {m})^2 = x^2 - {2 * m}x + {m * m}`. The area is only `x^2 - {m * m}`." } },
                Working = () => new[] { $"Area `= x^2 - {m * m}`", $"`= (x - {m})(x + {m})`" },
                Show = Look("Plot B is the green square without the red corner.", 2)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Common factor, then the difference of two squares", Marks = 3, Level = 2, Ask = $"Factorise fully: `{k}x^3 - {k * c * c}x`", Reply = Reply.Expression($"{k}x(x - {c})(x + {c})", Form.Fully),
                Slips = { new Slip { Code = "square-of-difference", Typed = () => $"{k}x(x - {c})^2", Help = $"`(x - {c})^2` has a middle term. `x^2 - {c * c}` is a difference of two squares." } },
                Working = () => new[] { $"`= {k}x(x^2 - {c * c})`", $"`= {k}x(x - {c})(x + {c})`" },
                Show = Look($"Take out the common factor first. What is left is a square without a square, like plot B.", 2)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Grouping in pairs", Marks = 3, Level = 2, Ask = $"Factorise: `{g1}ax - {g1}ay - {g2}bx + {g2}by`", Reply = Reply.Expression($"(x - y)({g1}a - {g2}b)", Form.Factors),
                Slips = { new Slip { Code = "sign-in-second-pair", Typed = () => $"(x - y)({g1}a + {g2}b)", Help = $"Take out `-{g2}b` from the second pair: `-{g2}b(x - y)`." } },
                Working = () => new[] { $"`= {g1}a(x - y) - {g2}b(x - y)`", $"`= (x - y)({g1}a - {g2}b)`" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "A sum of two cubes", Marks = 2, Level = 2, Ask = $"Factorise: `x^3 + {h * h * h}`", Reply = Reply.Expression($"(x + {h})(x^2 - {h}x + {h * h})", Form.Factors),
                Slips = { new Slip { Code = "cube-middle-sign", Typed = () => $"(x + {h})(x^2 + {h}x + {h * h})", Help = "In a sum of cubes, the middle term of the second bracket has a minus sign." } },
                Working = () => new[] { $"`= (x + {h})(x^2 - {h}x + {h * h})`" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Simplify an algebraic fraction", Marks = 4, Level = 3, Ask = $"The learners divide the area of plot A by the area of plot B. Simplify: `({A})/(x^2 - {m * m}) * (x - {m})/(x + {p})`", Reply = Reply.Expression($"(x + {q})/(x + {m})"),
                Slips = { new Slip { Code = "cancelled-terms", Typed = () => $"(x + {q})/(x - {m})", Help = $"`x^2 - {m * m}` is `(x - {m})(x + {m})`. Which factor cancels with the `x - {m}` on top?" } },
                Working = () => new[] { $"`= ({fA})/((x - {m})(x + {m})) * (x - {m})/(x + {p})`", $"`= (x + {q})/(x + {m})`" },
                Show = Look("Write both areas as a length times a breadth first. Then cancel the factors that are the same.")
            });
            int u = t + 2;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Simplify with a common factor of powers", Marks = 3, Level = 4, Ask = $"Simplify: `(2^(x + {u}) - 2^x)/(2^x * {(1 << u) - 1})`", Reply = Reply.Exact("1"),
                Slips = { new Slip { Code = "added-exponents", Typed = () => Num(Math.Pow(2, u) / ((1 << u) - 1), 4), Help = $"Take out the common factor `2^x` on top: `2^x(2^{u} - 1)`." } },
                Working = () => new[] { $"`= (2^x(2^{u} - 1))/(2^x * {(1 << u) - 1})`", $"`= (2^x * {(1 << u) - 1})/(2^x * {(1 << u) - 1}) = 1`" }
            });
            int b8 = new[] { 8, 27, 64 }[Random.Next(3)], r8 = (int)Math.Round(Math.Pow(b8, 1.0 / 3));
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "A rational exponent", Marks = 2, Level = 1, Ask = $"Simplify without a calculator: `{b8}^(2/3)`", Reply = Reply.Exact((r8 * r8).ToString()),
                Slips = { new Slip { Code = "multiplied-by-exponent", Typed = () => Num(b8 * 2 / 3.0, 2), Help = "A power of 2/3 is a cube root, and then a square." } },
                Working = () => new[] { $"`= (root(3 ; {b8}))^2 = {r8}^2 = {r8 * r8}`" }
            });
        }
    }
}
