using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, factorising and algebraic fractions. A builder cuts a small cube with side b out of the corner of a concrete cube with side
    /// a. What is left falls apart into three slabs, each a − b thick: so a³ − b³ = (a − b)(a² + ab + b²). The questions practise every kind
    /// of factorising in the Grade 10 papers, and simplifying algebraic fractions. 1 unit is 10 cm.
    /// </summary>
    public class ConcreteCubeFactors : MathsActivity, IGrade10
    {
        const string One = "2563EB", Two = "16A34A", Three = "F59E0B", Gone = "DC2626";
        Shape slab1, slab2, slab3, cut, ground; readonly Sign[] signs = new Sign[5];
        LabSlider a, b; double apart, goal; bool secret; readonly HashSet<string> kept = new HashSet<string>();

        public override string Id => "concrete-cube-factors";
        public override string Title => "Cut the concrete cube";
        public override string Topic => "Algebraic expressions";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Cut a small cube out of a large one, and see why `a^3 - b^3 = (a - b)(a^2 + ab + b^2)`. Then factorise and simplify as the Grade 10 papers ask.";
        public override string[] Method => new[]
        {
            "The large cube has sides `a`, and the red cube that is cut out has sides `b`.",
            "Press Take it apart. What is left falls into three slabs. Look at their sizes: each is `a - b` thick.",
            "Add the volumes of the three slabs, and compare the total with `a^3 - b^3`.",
            "Record three different cubes. Then answer the questions."
        };
        public override string Model => "Concrete is cut with a saw, and the cuts take some material away. Here the cuts are perfect, and 1 unit is 10 cm.";
        public override string[] DataSheet => new[] { "`a^3 - b^3 = (a - b)(a^2 + ab + b^2)` and `a^3 + b^3 = (a + b)(a^2 - ab + b^2)`", "`a^2 - b^2 = (a - b)(a + b)`" };

        int A => (int)a.Value; int B => (int)b.Value;
        static int Cube(int n) => n * n * n;

        protected override void Build()
        {
            Scene.Room = "AlgebraYard";
            ground = Scene.Shape("C9B79C"); slab1 = Scene.Shape(One); slab2 = Scene.Shape(Two); slab3 = Scene.Shape(Three); cut = Scene.Shape(Gone, 0.35);
            for (int i = 0; i < signs.Length; i++) { signs[i] = Scene.Label("", 0, 0, 0); signs[i].Pixels = 15; }
            a = Slider("a", "Side `a` of the large cube", 3, 8, 1, 5, "units", () => { if (b.Value >= a.Value) b.Value = a.Value - 1; });
            b = Slider("b", "Side `b` of the cube that is cut out", 1, 7, 1, 2, "units", () => { if (b.Value >= a.Value) b.Value = a.Value - 1; });
            Button("apart", "Take it apart", () => goal = goal > 0.5 ? 0 : 1).Text = () => goal > 0.5 ? "Put it together" : "Take it apart";
            Button("back", "Back to the cubes", () => { secret = false; Clue(); }, true).Visible = () => secret;
            Formula = () => secret ? "`a^3 - b^3 = ?`" : $"`a^3 - b^3 = (a - b)(a^2 + ab + b^2) = {A - B}({A * A} + {A * B} + {B * B}) = {Cube(A) - Cube(B)}`";
            Read("Large cube `a^3`", () => Cube(A).ToString()); Read("Small cube `b^3`", () => Cube(B).ToString()); Read("What is left", () => secret ? "?" : (Cube(A) - Cube(B)).ToString());
            Table.Columns = new[] { new Column("`a`", "", 0), new Column("`b`", "", 0), new Column("`a^3 - b^3`", "", 0), new Column("Slab 1", "", 0), new Column("Slab 2", "", 0), new Column("Slab 3", "", 0) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        void Clue() => Message = kept.Count >= 3 ? "Three cubes are recorded. Do the three slabs always make `a^3 - b^3`? Then answer the questions." : $"Cube {kept.Count + 1} of 3: choose `a` and `b`, take the cube apart, and record it.";

        protected override void Tick(double dt)
        {
            if (b.Value >= a.Value) b.Value = a.Value - 1;
            apart += (goal - apart) * (dt == 0 ? 1 : 1 - Math.Exp(-5 * dt)); if (Math.Abs(goal - apart) < 0.01) apart = goal;
            double u = 0.5, x = A * u, c = (A - B) * u, bz = B * u, s = 1.4 * apart;      // c: where the cut starts; the cut is at the front (small z)
            slab1.Boxes(new[] { (new V3(-s, 0, 0), new V3(c - s, x, x)) });
            slab2.Boxes(new[] { (new V3(c, 0, 0), new V3(x, c, x)) });
            slab3.Boxes(new[] { (new V3(c, c, bz + s), new V3(x, x, x + s)) });
            cut.Boxes(new[] { (new V3(c, c + 0.02 + 1.6 * apart, 0), new V3(x, x + 0.02 + 1.6 * apart, bz)) }); cut.Visible = apart < 0.98 || secret;
            ground.Boxes(new[] { (new V3(-30, -0.06, -20), new V3(30, -0.01, 20)) });
            Scene.Look(x / 2 - 0.4 * apart, x * 0.45, x / 2 + 0.5 * apart, 7 + 3.4 * x, -34, 28); Scene.LowPitch = 8;
            bool open = apart > 0.5 && !secret;
            Put(0, open ? $"`(a - b)a^2 = {(A - B) * A * A}`" : "", new V3((c - s) / 2 - s * 0.5, x + 0.35, x / 2), One);
            Put(1, open ? $"`(a - b)ab = {(A - B) * A * B}`" : "", new V3(x + 0.4, c / 2, x / 2), Two);
            Put(2, open ? $"`(a - b)b^2 = {(A - B) * B * B}`" : "", new V3((c + x) / 2, x + 0.35, (bz + x) / 2 + s), Three);
            Put(3, $"`a = {A}`", new V3(x / 2, -0.25, -0.2), "0F172A");
            Put(4, apart < 0.5 ? $"`b = {B}`" : $"`b^3 = {Cube(B)}`", new V3((c + x) / 2, x + 0.3 + 1.6 * apart, bz / 2), Gone);
        }

        void Put(int i, string text, V3 at, string colour) { signs[i].Text = text; signs[i].At = at; signs[i].Colour = colour; }

        protected override Cell[] Measure()
        {
            if (secret) { Message = "Go back to the cubes first."; return null; }
            if (kept.Count >= 3) { Message = "Three cubes are recorded."; return null; }
            if (goal < 0.5) { Message = "Take the cube apart first, so that you can see the three slabs."; return null; }
            if (!kept.Add($"{A} {B}")) { Message = "You have this cube already. Choose other sides."; return null; }
            var row = new Cell[] { A, B, Cube(A) - Cube(B), (A - B) * A * A, (A - B) * A * B, (A - B) * B * B }; Clue(); Message = "Recorded. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, int toA, int toB, bool open, bool hide = false) => () => { secret = hide; a.Value = toA; b.Value = toB; goal = apart = open ? 1 : 0; Message = say; };

        static string Terms(params (long c, string x)[] terms) => Sum(terms.Select(t => (new Fraction(t.c), t.x)).ToArray());

        void Ask()
        {
            // 1. common factor and the difference of two squares
            int k1 = 2 + Random.Next(4), m1 = 2 + Random.Next(5); string v1 = new[] { "x", "a", "p" }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Common factor, then the difference of two squares", Marks = 2, Level = 1, Ask = $"Factorise fully: `{Terms((k1, v1 + "^3"), (-k1 * m1 * m1, v1 + "y^2"))}`",
                Reply = Reply.Expression($"{k1}{v1}({v1} - {m1}y)({v1} + {m1}y)", Form.Fully),
                Slips = { new Slip { Code = "plus-in-both", Typed = () => $"{k1}{v1}({v1} + {m1}y)({v1} + {m1}y)", Help = "The two factors of a difference of two squares have different signs." } },
                Working = () => new[] { $"`= {k1}{v1}({v1}^2 - {m1 * m1}y^2)`", $"`= {k1}{v1}({v1} - {m1}y)({v1} + {m1}y)`" },
                Show = Look("Take out the common factor first. Then look at what is left: a square minus a square?", 5, 2, false), Prove = Look("Two squares: one is taken away from the other.", 5, 3, false)
            });

            // 2. a trinomial with a first coefficient
            var tri = new[] { (2, 3, 1, -2), (3, -2, 1, 4), (2, -5, 1, 3), (3, 1, 1, -5), (2, 1, 1, -6), (5, -2, 1, 3), (4, 3, 1, -1) }[Random.Next(7)];
            var (p, q, r, s) = tri;             // (px + q)(rx + s)
            Questions.Add(new Question
            {
                Concept = "A trinomial with a first coefficient", Marks = 2, Level = 2, Ask = $"Factorise: `{Terms((p * r, "x^2"), (p * s + q * r, "x"), (q * s, ""))}`",
                Reply = Reply.Expression($"({Terms((p, "x"), (q, ""))})({Terms((r, "x"), (s, ""))})", Form.Fully),
                Slips = { new Slip { Code = "signs-swapped", Typed = () => $"({Terms((p, "x"), (-q, ""))})({Terms((r, "x"), (-s, ""))})", Help = "Multiply your factors out again. The middle term has the wrong sign." } },
                Working = () => new[] { $"Factors of {p * r}`x^2` and of {q * s} whose cross products add up to {Terms((p * s + q * r, "x"))}", $"`({Terms((p, "x"), (q, ""))})({Terms((r, "x"), (s, ""))})`" },
                Show = Look("Try two brackets, and multiply them out to test them.", 5, 2, false), Prove = Look("The product of the brackets must give all three terms.", 5, 2, false)
            });

            // 3. grouping in pairs, then the difference of two squares
            int p3 = 1 + Random.Next(5), q3 = 1 + Random.Next(5); while (q3 == p3) q3 = 1 + Random.Next(5); bool plus = Random.Next(2) == 0; int sp = plus ? p3 : -p3;
            Questions.Add(new Question
            {
                Concept = "Grouping in pairs", Marks = 3, Level = 2, Ask = $"Factorise fully: `{Terms((1, "x^3"), (sp, "x^2"), (-q3 * q3, "x"), (-sp * q3 * q3, ""))}`",
                Reply = Reply.Expression($"({Terms((1, "x"), (sp, ""))})(x - {q3})(x + {q3})", Form.Fully),
                Slips = { new Slip { Code = "sign-in-the-group", Typed = () => $"({Terms((1, "x"), (sp, ""))})(x^2 + {q3 * q3})", Help = $"Take out `-{q3 * q3}` from the last two terms: both signs inside the bracket change." } },
                Working = () => new[] { $"`= x^2({Terms((1, "x"), (sp, ""))}) - {q3 * q3}({Terms((1, "x"), (sp, ""))})`", $"`= ({Terms((1, "x"), (sp, ""))})(x^2 - {q3 * q3})`", $"`= ({Terms((1, "x"), (sp, ""))})(x - {q3})(x + {q3})`" },
                Show = Look("Put the four terms into two pairs with a common factor each.", 6, 2, false), Prove = Look("After grouping there is still a difference of two squares.", 6, 2, false)
            });

            // 4. the sum or the difference of two cubes
            int m4 = new[] { 1, 2, 3, 4 }[Random.Next(4)], n4 = 1 + Random.Next(5); while (n4 == m4) n4 = 1 + Random.Next(5); bool minus = Random.Next(3) > 0; string sg = minus ? "-" : "+", og = minus ? "+" : "-";
            string first = m4 == 1 ? "x" : $"{m4}x";
            Questions.Add(new Question
            {
                Concept = "A sum or a difference of two cubes", Marks = 3, Level = 2, Ask = $"Factorise: `{Terms((Cube(m4), "x^3"), (minus ? -Cube(n4) : Cube(n4), ""))}`",
                Reply = Reply.Expression($"({first} {sg} {n4})({Terms((m4 * m4, "x^2"), (minus ? m4 * n4 : -m4 * n4, "x"), (n4 * n4, ""))})", Form.Fully),
                Slips =
                {
                    new Slip { Code = "middle-sign", Typed = () => $"({first} {sg} {n4})({Terms((m4 * m4, "x^2"), (minus ? -m4 * n4 : m4 * n4, "x"), (n4 * n4, ""))})", Help = $"In `a^3 {sg} b^3` the middle term of the second bracket has the sign {og}." },
                    new Slip { Code = "cube-of-the-bracket", Typed = () => $"({first} {sg} {n4})^3", Help = $"`({first} {sg} {n4})^3` has more terms when you multiply it out. Use the formula on the data sheet." }
                },
                Working = () => new[] { $"`= ({first})^3 {sg} {n4}^3`", $"`= ({first} {sg} {n4})(({first})^2 {og} ({first})({n4}) + {n4}^2)`", $"`= ({first} {sg} {n4})({Terms((m4 * m4, "x^2"), (minus ? m4 * n4 : -m4 * n4, "x"), (n4 * n4, ""))})`" },
                Show = Look("This cube shows the difference of two cubes. Which side is a, and which is b, in the question?", Math.Max(3, m4 + 2), Math.Max(1, m4), true),
                Prove = Look("The three slabs all have the factor a − b.", 5, 2, true)
            });

            // 5. multiply and divide algebraic fractions
            int a5 = 1 + Random.Next(5), sb, c5; do { sb = Random.Next(13) - 6; c5 = 1 + Random.Next(6); } while (sb == 0 || Math.Abs(sb) == a5 || c5 == -sb || c5 == a5 || c5 == sb);
            string num5 = Terms((1, "x^2"), (-a5 * a5, "")), den5 = Terms((1, "x^2"), (sb - a5, "x"), (-a5 * sb, "")), right5 = Terms((1, "x"), (a5, "")), over5 = Terms((1, "x"), (c5, ""));
            Questions.Add(new Question
            {
                Concept = "Multiply and divide fractions", Marks = 4, Level = 3, Ask = $"Simplify: `({num5})/({den5})` ÷ `({right5})/({over5})`",
                Reply = Reply.Expression($"({over5})/({Terms((1, "x"), (sb, ""))})"),
                Slips = { new Slip { Code = "divided-as-times", Typed = () => $"({right5})^2/(({Terms((1, "x"), (sb, ""))})({over5}))", Help = "Dividing by a fraction is the same as multiplying by it upside down." } },
                Working = () => new[] { $"`= ((x - {a5})(x + {a5}))/((x - {a5})({Terms((1, "x"), (sb, ""))})) * ({over5})/(x + {a5})`", $"`= ({over5})/({Terms((1, "x"), (sb, ""))})`" },
                Show = Look("Factorise every numerator and denominator first. Then change ÷ into × by turning the last fraction over.", 5, 2, false), Prove = Look("Cancel the factors that are in a numerator and in a denominator.", 5, 2, false)
            });

            // 6. add fractions with a difference of two squares in the denominator
            int a6 = 1 + Random.Next(6);
            Questions.Add(new Question
            {
                Concept = "Add and subtract fractions", Marks = 4, Level = 3, Ask = $"Simplify: `x/(x^2 - {a6 * a6}) - 1/(x - {a6})`",
                Reply = Reply.Expression($"-{a6}/((x - {a6})(x + {a6}))"),
                Slips = { new Slip { Code = "minus-into-bracket", Typed = () => $"{a6}/((x - {a6})(x + {a6}))", Help = $"The minus sign stands in front of the whole numerator `x + {a6}`: `x - (x + {a6})`." } },
                Working = () => new[] { $"`= x/((x - {a6})(x + {a6})) - (x + {a6})/((x - {a6})(x + {a6}))`", $"`= (x - x - {a6})/((x - {a6})(x + {a6}))`", $"`= -{a6}/((x - {a6})(x + {a6}))`" },
                Show = Look("Factorise the first denominator. Which factor does the second fraction still need?", 5, 2, false), Prove = Look("Both fractions now have the same denominator.", 5, 2, false)
            });

            // 7. the three slabs
            Questions.Add(new Question
            {
                Concept = "The three slabs", Marks = 1, Level = 1, Uses = new[] { "a", "b" }, Ask = "Take the cube apart in the scene. Which three volumes add up to `a^3 - b^3`?",
                Options = new[] { "`(a - b)a^2`, `(a - b)ab` and `(a - b)b^2`", "`a^2b`, `ab^2` and `b^3`", "`(a - b)^3`, `a^2b` and `ab^2`", "`a^2`, `ab` and `b^2`" }, Right = 0,
                Why = "Each slab is `a - b` thick. Its other two sides are `a` and `a`, `a` and `b`, or `b` and `b`. So `a^3 - b^3 = (a - b)(a^2 + ab + b^2)`.",
                Slips = { new Slip { Option = 3, Code = "areas-not-volumes", Help = "Those are the faces of the slabs. Each slab is also `a - b` thick." } },
                Show = Look("Take the cube apart, and look how thick each slab is.", 5, 2, false), Prove = Look("Blue, green and yellow: each is a − b thick.", 5, 2, true)
            });
        }
    }
}
