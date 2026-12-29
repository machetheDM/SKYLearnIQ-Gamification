using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A floor of triangles with right angles. Tile n has short sides √n and 1, so its longest side √(n + 1) is a short side of the next tile. On a ruler the spokes grow by
    /// √(n + 1) - √n, which is 1/(√n + √(n + 1)). Two other tiles are drawn alone: a corner tile with sides x and √(a - x), and a glass panel with sides √(√a + x) and √(√a - x).
    /// </summary>
    public class SpiralTiles : MathsProblem
    {
        const string InkN = "1D4ED8", InkH = "B91C1C", InkX = "047857", LightN = "7DB4FF", LightH = "F87171", LightX = "4ADE9C"; const int Most = 16;
        const double Unit = 2, High = 0.24, Ox = -1.1, Oz = 0.9;
        /// <summary>The base g, the powers of the numerator's second factor, that factor, and half the difference of the exponents.</summary>
        static readonly (int g, int up, bool plus, int half)[] Powers = { (2, 3, false, 2), (2, 4, false, 2), (2, 5, true, 2), (2, 3, false, 3), (2, 5, true, 3), (3, 2, false, 1), (3, 2, true, 2), (3, 3, false, 1), (5, 2, false, 1), (5, 2, true, 1) };
        int s, i, j, p, q, keep, a, half, b; bool ruler;
        LabChoice look; LabSlider n, x; Shape clay, cream, now, corner, glass, frame, right, pieceA, pieceB, start, arcs; Sign inner, outer, longest, angle; readonly Sign[] marks = new Sign[3]; Prop man; Question area, grow, tile, panel;

        public override string Id => "exam-algebra-surd-tiles";
        public override string Title => "The spiral floor";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Work with surds and powers without a calculator. See why a sum of many difficult fractions can become a very short answer.";
        public override string[] Problem => new[]
        {
            "Do this problem without a calculator. Ayanda makes a spiral of clay tiles in the courtyard of a school in Makhanda. Every tile is a triangle with a right angle.",
            "The short sides of tile 1 are both 1 m long. The longest side of each tile is a short side of the next tile. The other short side is always 1 m.",
            "So tile `n` has short sides of `sqrt(n)` and 1 metre, and its longest side is `sqrt(n+1)` metres.",
            $"She also makes a corner tile and a glass panel. The corner tile is a triangle with a right angle, and its short sides are `x` and `sqrt({a} - x)` decimetres. The panel is a rectangle with sides of `sqrt(sqrt({b}) + x)` and `sqrt(sqrt({b}) - x)` decimetres. (The value of `x` is not the same in the two.)"
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 1", "NSC May/June 2023 P1, question 1", "NSC May/June 2022 P1, question 1", "NSC November 2019 P1, question 1" };
        public override string Model => "The corner tile and the glass panel are drawn much larger than they are. The tiles of a real floor have thin lines of cement between them.";
        public override string[] DataSheet => new[] { "Area of a triangle = `1/2` × base × height", "`sqrt(ab) = sqrt(a) * sqrt(b)`", "`(a + b)(a - b) = a^2 - b^2`" };

        static string Power(int g, int e) => $"{g}^{e}";
        double X => x.Value; Question Own => look.Index == 1 ? tile : panel; int Keep => look.Index == 1 ? keep : half;
        double One => look.Index == 1 ? Math.Sqrt(Math.Max(0, a - X)) : Math.Sqrt(Math.Sqrt(b) + X); double Two => look.Index == 1 ? X : Math.Sqrt(Math.Max(0, Math.Sqrt(b) - X));

        protected override void Build()
        {
            s = new[] { 2, 3, 5 }[Random.Next(3)]; do { i = Random.Next(2, 5); j = Random.Next(3, 7); } while (j <= i || s * j * j <= Most || s * j * j > 125);
            p = Random.Next(2, 6); q = Random.Next(9, 14); keep = new[] { 3, 5, 6, 7 }[Random.Next(4)]; a = keep * keep + keep; do half = new[] { 3, 5, 6, 7 }[Random.Next(4)]; while (half == keep); b = 2 * half * half;
            Scene.Room = "PatternsCourtyard"; Shape Make(string c) => Scene.Shape(c); clay = Make("C97B5C"); cream = Make("E9D3B0"); now = Make("5B9BD5"); corner = Make("C97B5C"); glass = Scene.Shape("6FB7D9", 0.85); frame = Make("334155"); right = Make("0F172A"); start = Make("475569"); pieceA = Make("DC2626"); pieceB = Make("FBBF24"); arcs = Make("7C3AED");
            Sign Tag(string c) { var g = Scene.Label("", 0, 0, 0, 0.2, c); g.Pixels = 15; return g; } inner = Tag(InkN); outer = Tag("0F172A"); longest = Tag(InkH); angle = Tag("0F172A"); for (int k = 0; k < 3; k++) marks[k] = Tag("6D28D9");
            man = Scene.Add("FunctionsPerson"); man["Shirt"].Colour = "0F766E"; man.Scale = 2.1;
            look = Choice("look", "What do you want to see?", new[] { "Spiral", "Corner tile", "Glass panel" }, () => { ruler = false; Fit(); Message = Say(); });
            n = Slider("n", "Number of tiles, `n`", 1, Most, 1, 5); n.Visible = () => look.Index == 0; x = Slider("x", "The value of `x`", 1, 9, 0.5, 1.5); x.Visible = () => look.Index > 0; Ask(); Fit();
            Read("Sides", () => look.Index == 0 ? $"`1` and `sqrt({n.Value})`" : Own.Closed ? $"{Num(One, 2)} and {Num(Two, 2)} dm" : "?");
            Read("Longest side", () => look.Index == 0 ? $"`sqrt({n.Value + 1})`" : look.Index == 1 && tile.Closed ? $"{Num(Math.Sqrt(One * One + Two * Two), 2)} dm" : look.Index == 2 ? "–" : "?");
            Read("Area", () => look.Index == 0 ? area.Closed ? $"{Num(Math.Sqrt(n.Value) / 2, 2)} m²" : "?" : Own.Closed ? $"{Num(look.Index == 1 ? One * Two / 2 : One * Two, 2)} dm²" : "?");
            Formula = () => look.Index == 0 ? $"`col({LightN} ; (sqrt({n.Value})))^2 + 1^2 = col({LightH} ; (sqrt({n.Value + 1})))^2`" : !Own.Closed ? look.Index == 1 ? $"`tan(45°) = 1`" : "`\"area\" = \"length\" xx \"breadth\"`"
                : look.Index == 1 ? $"`x/sqrt({a} - x) = {Num(One < 1e-9 ? 0 : Two / One, 2)}`" : $"`\"area\" = {Num(One * Two, 2)}` and `x = {Num(X)}`";
            Message = "Add tiles with the slider. The longest side of one tile is a side of the next one.";
        }
        string Say() => look.Index == 0 ? "Add tiles with the slider. The longest side of one tile is a side of the next one." : look.Index == 1 ? "Change `x`. When `x` gets longer, what happens to the other short side?" : "Change `x`. One side gets longer and the other one gets shorter.";
        /// <summary>Until the question about a tile is closed, the slider stops before the answer.</summary>
        void Fit() { if (look.Index == 0) return; x.Min = 0.5; x.Max = !Own.Closed ? Keep - 1.5 : look.Index == 1 ? keep + 3 : Math.Floor(2 * Math.Sqrt(b)) / 2; x.Value = Math.Max(x.Min, Math.Min(x.Max, x.Value)); }

        /// <summary>The direction of the spoke of √k, in radians against the clock. Tile n lies between the spokes of √n and √(n + 1).</summary>
        static double Way(int k) { double sum = 0; for (int m = 1; m < k; m++) sum += Math.Atan(1 / Math.Sqrt(m)); return sum; }
        static V3 At(double r, double way, double y = 0) => new V3(Ox + Unit * r * Math.Cos(way), y, Oz + Unit * r * Math.Sin(way));
        static V3[] Tile(int k) { var t = new[] { At(0, 0), At(Math.Sqrt(k), Way(k)), At(Math.Sqrt(k + 1), Way(k + 1)) }; var mid = (t[0] + t[1] + t[2]) * (1 / 3.0); return t.Select(c => mid + (c - mid) * 0.985).ToArray(); }
        /// <summary>A small square in the right angle at a corner, between the directions of two sides.</summary>
        static V3[][] Square(V3 at, V3 u, V3 v, double size) { V3 U = u * (size / u.Length), V = v * (size / v.Length); double t = 0.13; V3 P(double k, double m) => at + U * k + V * m; return new[] { new[] { P(1 - t, 0), P(1, 0), P(1, 1), P(1 - t, 1) }, new[] { P(0, 1 - t), P(1, 1 - t), P(1, 1), P(0, 1) } }; }

        protected override void Pose(double dt)
        {
            Fit(); bool floor = look.Index == 0; int last = (int)n.Value; clay.Visible = cream.Visible = now.Visible = floor; corner.Visible = look.Index == 1; glass.Visible = frame.Visible = look.Index == 2; bool line = floor && ruler; start.Visible = line; pieceA.Visible = line; pieceB.Visible = line && last > 1; arcs.Visible = line;
            for (int k = 0; k < 3; k++) { int root = k + 2; marks[k].Visible = line && last + 1 >= root * root; marks[k].Text = $"`sqrt({root * root})`"; marks[k].At = new V3(Ox + Unit * root, 0.4, Oz - 0.62); }
            angle.Visible = look.Index == 1; right.Visible = look.Index != 2; longest.Visible = floor && !(line && IsSquare(last + 1));
            if (floor)
            {
                clay.Slabs(Enumerable.Range(1, last - 1).Where(k => k % 2 == 1).Select(Tile), High); cream.Slabs(Enumerable.Range(1, last - 1).Where(k => k % 2 == 0).Select(Tile), High); now.Slabs(new[] { Tile(last) }, High);
                double r = Math.Sqrt(last), w = Way(last), h = Math.Sqrt(last + 1), v = Way(last + 1); V3 c = At(r, w, High), e = At(h, v, High), o = At(0, 0, High); right.Slabs(Square(c, o - c, e - c, 0.42), 0.02);
                inner.Text = $"`sqrt({last})`"; inner.At = At(r * 0.62, w - 0.32 / Math.Max(1, r * 0.62), 0.45); longest.Text = $"`sqrt({last + 1})`"; longest.At = At(h * 0.66, v + 0.32 / Math.Max(1, h * 0.66), 0.45); outer.Text = "`1`"; var mid = (c + e) * 0.5; var out_ = c - o; outer.At = mid + out_ * (0.42 / out_.Length) + new V3(0, 0.2, 0);
                if (line)
                {
                    V3 L(double at, double side) => new V3(Ox + Unit * at, side < 0 ? 0.3 : 0.42, Oz + side * 0.13); (V3, V3) Piece(int k) => (L(Math.Sqrt(k), -1), L(Math.Sqrt(k + 1), 1));
                    start.Boxes(new[] { (L(0, -1), L(1, 1)) }); pieceA.Boxes(Enumerable.Range(1, last).Where(k => k % 2 == 1).Select(Piece)); pieceB.Boxes(Enumerable.Range(1, last).Where(k => k % 2 == 0).Select(Piece));
                    arcs.Tubes(new[] { 4, 9, 16 }.Where(k => k <= last + 1).Append(last + 1).Distinct().Select(k => (IList<V3>)Enumerable.Range(0, 41).Select(m => At(Math.Sqrt(k), k < 12 ? Way(k) * m / 40 : Way(k) + (2 * Math.PI - Way(k)) * m / 40, 0.36)).ToList()), 0.05, 5);
                }
            }
            else
            {
                bool open = Own.Closed; double size = look.Index == 1 ? 12.0 / (keep + 3) : 2.6, w = One * size, h = Two * size; var o = new V3(-w / 2, 0, -h / 2 + 0.2); V3 P(double u, double v) => o + new V3(u, 0, v); var up = new V3(0, High, 0);
                if (look.Index == 1) { corner.Slabs(new[] { new[] { P(0, 0), P(w, 0), P(0, h) } }, High); right.Slabs(Square(P(0, 0) + up, new V3(1, 0, 0), new V3(0, 0, 1), 0.5), 0.02); angle.At = P(w + 0.85, 0.25) + up; angle.Text = open ? $"{Num(Math.Atan2(h, w) * 180 / Math.PI, 1)}°" : "must be 45°"; }
                else { glass.Slabs(new[] { new[] { P(0, 0), P(w, 0), P(w, h), P(0, h) } }, 0.14); const double t = 0.12; frame.Boxes(new[] { (P(-t, -t), P(w + t, 0) + up), (P(-t, h), P(w + t, h + t) + up), (P(-t, 0), P(0, h) + up), (P(w, 0), P(w + t, h) + up) }); }
                string first = look.Index == 1 ? $"sqrt({a} - x)" : $"sqrt(sqrt({b}) + x)", second = look.Index == 1 ? "x" : $"sqrt(sqrt({b}) - x)"; inner.Text = open ? $"`{first} = {Num(One, 2)}`" : $"`{first}`"; outer.Text = open ? $"`{second} = {Num(Two, 2)}`" : $"`{second}`"; inner.At = P(w / 2, -0.75) + up; outer.At = P(look.Index == 1 ? -1.35 : 1.9, h / 2) + up;
            }
            man.At = new V3(7.6, 0, 2.9); man.Turn = new V3(0, -120, 0); Scene.Look(0.6, 0, -0.4, 24, 0, 62); Scene.LowPitch = 15;
        }
        Action See(string say, int what, Func<double> value, bool measured = false) => () => { look.Index = what; ruler = measured; Fit(); if (what == 0) n.Value = value(); else x.Value = Math.Max(x.Min, Math.Min(x.Max, value())); Message = say; };

        void Ask()
        {
            int n1 = s * i * i, n2 = s * j * j, sum = i + j; string Half(int k) => k % 2 == 0 ? Many(k / 2) : $"({k}sqrt({s}))/2"; string Many(int k) => k == 1 ? $"sqrt({s})" : $"{k}sqrt({s})"; string T(int k) => $"1/(sqrt({k}) + sqrt({k + 1}))";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The area of a right-angled triangle", Marks = 1, Level = 1, Unit = "m²", Ask = "Write down the area of tile 1, in square metres.", Reply = Reply.Exact("1/2"),
                Slips = { new Slip { Code = "forgot-the-half", Typed = () => "1", Help = "A tile is a triangle, not a square. Its area is half of base times height." } },
                Working = () => new[] { "Area `= 1/2 * 1 * 1 = 1/2` m²" },
                Show = See("Tile 1 is the first triangle of the spiral. Both of its short sides are 1 m long.", 0, () => 1)
            });
            Questions.Add(area = new Question
            {
                Number = "1.2", Concept = "Add surds from the areas of tiles", Marks = 3, Level = 2, Ask = $"The spiral can be made larger. Calculate the total area of tile {n1} and tile {n2}, in square metres. Give your answer in simplest surd form.", Reply = Reply.Exact(Half(sum), true),
                Slips = { new Slip { Code = "forgot-the-half", Typed = () => Many(sum), Help = "The surds are right. But a tile is a triangle and not a rectangle." }, new Slip { Code = "added-under-the-root", Typed = () => $"sqrt({n1 + n2})/2", Help = "`sqrt(4) + sqrt(9)` is `2 + 3`. Is it equal to `sqrt(13)`? Simplify each surd first." } },
                Working = () => new[] { $"Total area `= 1/2 * 1 * sqrt({n1}) + 1/2 * 1 * sqrt({n2})`", $"`= ({i}sqrt({s}))/2 + ({j}sqrt({s}))/2`", $"`= {Half(sum)}` m²" },
                Show = See("The blue tile is the last one. The right angle is between its two short sides. Use them as the base and the height.", 0, () => 8)
            });
            Questions.Add(grow = new Question
            {
                Number = "1.3", Concept = "Make the denominator rational", Marks = 2, Level = 2, Ask = "In each tile the longest side is a little longer than `sqrt(n)`. The difference is `sqrt(n+1) - sqrt(n)`. Show that `1/(sqrt(n) + sqrt(n+1)) = sqrt(n+1) - sqrt(n)`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { "`1/(sqrt(n) + sqrt(n+1)) = 1/(sqrt(n+1) + sqrt(n)) xx (sqrt(n+1) - sqrt(n))/(sqrt(n+1) - sqrt(n))`", "`= (sqrt(n+1) - sqrt(n))/((n+1) - n)`", "`= sqrt(n+1) - sqrt(n)`" }, Extra = new[] { "`= (sqrt(n+1) - sqrt(n))/((n+1) + n)`" } },
                Why = "The product of a sum and a difference is a difference of two squares: `(sqrt(n+1) + sqrt(n))(sqrt(n+1) - sqrt(n)) = (n+1) - n = 1`. So the roots under the line go away.",
                Show = See("The ruler shows every spoke of the spiral, one on top of the other. Each red or yellow piece is the difference `sqrt(n+1) - sqrt(n)` of one tile.", 0, () => 5, true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "A long sum in which terms cancel", Marks = 2, Level = 4, Ask = $"Hence, calculate the value of `{T(p * p)} + {T(p * p + 1)} + ... + {T(q * q - 1)}`.", Reply = Reply.Exact($"{q - p}"),
                Slips = { new Slip { Code = "forgot-the-first-root", Typed = () => $"{q}", Help = $"Which root stays at the start of the sum? The sum starts at `n = {p * p}`." }, new Slip { Code = "sign-turned", Typed = () => $"-{q - p}", Help = "Every fraction in the sum is positive. Can the total be negative?" }, new Slip { Code = "kept-both-with-plus", Typed = () => $"{q + p}", Help = "Write the first three differences under each other. What is the sign of the root that stays at the start?" }, new Slip { Code = "forgot-the-roots", Typed = () => $"{q * q - p * p}", Help = "What stays at the end are two square roots. Did you work them out?" } },
                Working = () => new[] { $"`= (sqrt({p * p + 1}) - sqrt({p * p})) + (sqrt({p * p + 2}) - sqrt({p * p + 1})) + ... + (sqrt({q * q}) - sqrt({q * q - 1}))`", $"`= sqrt({q * q}) - sqrt({p * p}) = {q} - {p} = {q - p}`" },
                Show = See("Each fraction is one red or yellow piece on the ruler. The pieces lie next to each other. How long are they together?", 0, () => 6, true), Prove = See("The purple curves bring the spokes to the ruler. The pieces from `sqrt(4)` to `sqrt(16)` are together `4 - 2 = 2` m. All the spokes between them cancel.", 0, () => Most - 1, true)
            });
            Questions.Add(tile = new Question
            {
                Number = "1.5", Concept = "A fraction with a root under the line", Marks = 5, Level = 3, Ask = $"In the corner tile, the angle opposite the side `x` must be 45°. So `x/sqrt({a} - x) = 1`. Solve for `x`.", Reply = Reply.Values($"x = {keep}"),
                Slips = { new Slip { Code = "kept-both", Typed = () => $"x = {keep} or x = -{keep + 1}", Help = $"Your algebra is right. Now put both values into `x/sqrt({a} - x)`. Which one gives 1?" }, new Slip { Code = "kept-the-wrong-one", Typed = () => $"x = -{keep + 1}", Help = "Can a side of a tile have a negative length?" }, new Slip { Code = "sign-of-factors", Typed = () => $"x = {keep + 1}", Help = $"Put your value into `x = sqrt({a} - x)`. Are both sides equal?" } },
                Working = () => new[] { $"`x = sqrt({a} - x)`", $"`x^2 = {a} - x`", $"`x^2 + x - {a} = 0`", $"`(x - {keep})(x + {keep + 1}) = 0`, so `x = {keep}` or `x = -{keep + 1}`", $"Only `x = {keep}`, because at `x = -{keep + 1}` the fraction is `-1`, and a side is not negative." },
                Show = See("With an angle of 45°, how long must the two short sides be? The slider stops before that place, so use algebra.", 1, () => keep), Prove = See($"At `x = {keep}` both short sides are {keep} dm, and the angle is 45°.", 1, () => keep)
            });
            Questions.Add(panel = new Question
            {
                Number = "1.6", Concept = "The product of two roots", Marks = 4, Level = 3, Ask = $"The area of the glass panel, in square decimetres, is also `x`. So `sqrt(sqrt({b}) + x) * sqrt(sqrt({b}) - x) = x`. Solve for `x`.", Reply = Reply.Values($"x = {half}"),
                Slips = { new Slip { Code = "kept-both", Typed = () => $"x = {half} or x = -{half}", Help = "Your algebra is right. But `x` is an area here, and the left side is never negative." }, new Slip { Code = "forgot-the-2", Typed = () => $"x = sqrt({b})", Help = "There is an `x` on the right side too. What do you get when you square it?" }, new Slip { Code = "forgot-the-last-root", Typed = () => $"x = {half * half}", Help = "That is `x^2`. What is `x`?" } },
                Working = () => new[] { $"`sqrt((sqrt({b}) + x)(sqrt({b}) - x)) = x`, so `sqrt({b} - x^2) = x`", $"`{b} - x^2 = x^2`", $"`2x^2 = {b}`, so `x^2 = {half * half}`", $"`x = {half}`, because an area is not negative: `x != -{half}`" },
                Show = See("Two roots that are multiplied can go under one root. Then look for a difference of two squares.", 2, () => half), Prove = See($"At `x = {half}` the area of the panel is {half} dm², so it is equal to `x`.", 2, () => half)
            });
            var (g, up, plus, h2) = Powers[Random.Next(Powers.Length)]; int f = (int)Math.Pow(g, up) + (plus ? 1 : -1), under = Random.Next(101, 900), low = under + 2 * h2, ans = (int)Math.Pow(g, h2); string sign = plus ? "+" : "-";
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Powers that are too large for a calculator", Marks = 4, Level = 3, Ask = $"This is another calculation without a calculator. Calculate the value of `sqrt(({Power(g, low + up)} {sign} {Power(g, low)})/({f} * {Power(g, under)}))`.", Reply = Reply.Exact($"{ans}"),
                Slips = { new Slip { Code = "forgot-the-root", Typed = () => $"{Power(g, 2 * h2)}", Help = "Your fraction is right. What must you still do with it?" }, new Slip { Code = "took-out-the-wrong-power", Typed = () => $"{Power(g, up + 2 * h2)}", Help = $"Take out `{Power(g, low)}` as a common factor. What stays in the bracket?" }, new Slip { Code = "exponents-under-a-root", Typed = () => $"{Power(g, 2 * h2)}/2", Help = "The square root halves the exponent, not the number." } },
                Working = () => new[] { $"`= sqrt(({Power(g, low)}({Power(g, up)} {sign} 1))/({f} * {Power(g, under)}))`", $"`= sqrt(({Power(g, low)} * {f})/({f} * {Power(g, under)}))`", $"`= sqrt({Power(g, 2 * h2)})`", $"`= {ans}`" }
            });
        }
    }
}
