using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A cubic as a set of wooden blocks: one x³, some x², x and 1. The learner packs them in a box with height x + k. The blocks that are
    /// left over are the remainder f(−k). When nothing is left, the floor shows the other two factors. One block unit is Unit in the scene.
    /// </summary>
    public class FactorTheoremBox : MathsActivity
    {
        const double Unit = 0.5, Seam = 0.035; const string Cube = "2563EB", Slab = "10B981", Rod = "F59E0B", One = "DC2626", InkK = "7DB4FF", InkR = "F87171";
        static readonly int[][] Sets = { new[] { 1, 2, 3 }, new[] { 1, 2, 4 }, new[] { 1, 1, 2 }, new[] { 1, 3, 4 }, new[] { 2, 2, 3 }, new[] { 1, 2, 2 }, new[] { 2, 3, 3 } };
        int[][] crates; int[] now; int round; bool free, blind; readonly HashSet<int> done = new HashSet<int>();
        LabSlider k, right, size; readonly Shape[] blocks = new Shape[4]; Shape ghost, tray; Sign high, wide, deep, spare; string key = ""; double drop;

        public override string Id => "factor-theorem-box";
        public override string Title => "Pack the cubic box";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Pack all the blocks of a cubic into a box without a gap. The box shows the remainder theorem and the factor theorem.";
        public override string[] Method => new[]
        {
            "One block is `x^3` (blue). The others are `x^2` (green), `x` (amber) and 1 (red). Together they are `f(x)`.",
            "Choose the height `x + k` of the box. Count the small red blocks that are left over, or that are missing.",
            "Compare that number with `f(-k)`. Record it for at least two heights.",
            "When nothing is left over, share the green strips between the right side and the front until the floor is a full rectangle."
        };
        public override string Model => "Blocks can only show numbers that are added. The theorems also work for negative numbers, such as `x - 2`. You use that in the questions.";
        public override string[] DataSheet => new[] { "Remainder theorem: if `f(x)` is divided by `x - c`, the remainder is `f(c)`.", "Factor theorem: `x - c` is a factor of `f(x)` if `f(c) = 0`." };

        int B => now.Sum(); int C => now[0] * now[1] + now[0] * now[2] + now[1] * now[2]; int D => now[0] * now[1] * now[2];
        int K => (int)k.Value; int M => B - K; int N => C - K * M; int Left => D - K * N; int A => Left == 0 ? (int)right.Value : 0;
        bool Full => Left == 0 && A > 0 && A < M && A * (M - A) == N;
        static string Cubic(int[] r) => Poly("x", 1, r.Sum(), r[0] * r[1] + r[0] * r[2] + r[1] * r[2], r[0] * r[1] * r[2]);

        protected override void Build()
        {
            Scene.Room = "CalculusWorkshop"; for (int i = 0; i < 4; i++) blocks[i] = Scene.Shape(new[] { Cube, Slab, Rod, One }[i]); ghost = Scene.Shape(One, 0.28); tray = Scene.Shape("8B6B45");
            high = Scene.Label("", 0, 0, 0); wide = Scene.Label("", 0, 0, 0); deep = Scene.Label("", 0, 0, 0); spare = Scene.Label("", 0, 0, 0); foreach (var s in new[] { high, wide, deep, spare }) s.Pixels = 15; high.Colour = "1D4ED8"; spare.Colour = "B91C1C";
            crates = Sets.OrderBy(_ => Random.Next()).Take(3).ToArray(); now = crates[0];
            k = Slider("k", "Height of the box, `x + k`", 1, 5, 1, 1, "", () => { right.Set(0); right.Max = Math.Max(1, M); drop = 1; Say(); }); k.Format = _ => $"`x + {K}`";
            right = Slider("a", "Green strips on the right", 0, 8, 1, 0, "", () => { drop = 0.5; Say(); }); right.Visible = () => Left == 0 && !blind; right.Format = v => $"{(int)v} of {M}";
            size = Slider("x", "Size of `x`", 2, 4, 0.5, 3); size.Format = v => Text.Num(v);
            Button("next", "Next crate", () => { round++; Ready(); }, true).Visible = () => !free && round < 2 && done.Contains(round);
            Button("back", "Back to my crate", Ready, true).Visible = () => free;

            Formula = () => blind ? $"`f(x) = {Cubic(now)}`" : Full ? $"`f(x) = col({InkK} ; (x + {K}))(x + {A})(x + {M - A})`" : $"`f(x) = col({InkK} ; (x + {K}))({Poly("x", 1, M, N)}){(Left == 0 ? "" : $" {(Left < 0 ? "-" : "+")} col({InkR} ; {Math.Abs(Left)})")}`";
            Read("The blocks", () => $"`f(x) = {Cubic(now)}`"); Read("Remainder", () => blind ? "?" : $"`f({-K}) = {Left}`"); Read("Small blocks", () => blind ? "?" : Left == 0 ? "none left over" : Left > 0 ? $"{Left} left over" : $"{-Left} missing");
            Table.Columns = new[] { new Column("Crate", "", 0), new Column("Divide by"), new Column("`f(-k)`", "", 0), new Column("Small blocks left over", "", 0) }; Table.Needed = 4; Table.MaxRows = 14;
            Ready(); Ask();
        }

        void Ready() { free = blind = false; now = crates[round]; k.Max = Math.Min(5, B - 1); k.Value = k.Max; right.Value = 0; right.Max = Math.Max(1, M); if (!done.Contains(round)) Message = $"Crate {round + 1} of 3. Change the height of the box until no small red blocks are left over or missing."; }

        void Say()
        {
            if (free) return;
            if (Full && done.Add(round)) { Message = $"The box is full! f(x) = (x + {K})(x + {A})(x + {M - A}). {(round < 2 ? "Record it, and press Next crate." : "All three crates are packed.")}"; return; }
            if (Full) { Message = "The box is full. Change x: it stays full for every value of x."; return; }
            Message = Left > 0 ? $"{Left} small blocks don't fit in this box. So x + {K} is not a factor." : Left < 0 ? $"{-Left} small blocks are missing: the pale ones. So x + {K} is not a factor."
                : A == 0 ? $"Nothing is left over, so x + {K} is a factor. Now move green strips to the right until the floor is a full rectangle." : A * (M - A) < N ? "The corner is too small for all the amber blocks. Share the strips in another way." : A * (M - A) > N ? "There is still a gap in the corner. Share the strips in another way." : "";
        }

        protected override void Tick(double dt)
        {
            drop = dt == 0 ? 0 : Ease(drop, 0, 7, dt); double x = size.Value; int b = M - A, fit = A > 0 ? Math.Min(N, A * b) : 0; string id = $"{B} {C} {D} {K} {A} {x} {blind}"; double loose = x + A + 0.7;
            double w = x + A, d = x + b, h = x + K;
            // The corner of the box at the back on the left is here. The whole pile stays in the middle of the bench.
            int across = N - fit > 0 ? 4 : 0; double all = w + (across > 0 ? 0.7 + across : 0); var o = new V3(-all / 2 * Unit, 0.02, d / 2 * Unit);
            if (id != key)
            {
                key = id; var make = new[] { new List<(V3, V3)>(), new List<(V3, V3)>(), new List<(V3, V3)>(), new List<(V3, V3)>() }; var pale = new List<(V3, V3)>(); int ones = D;
                void Put(int kind, double px, double py, double pz, double sx, double sy, double sz)
                { var box = (o + new V3(px + Seam, py + Seam, -pz - sz + Seam) * Unit, o + new V3(px + sx - Seam, py + sy - Seam, -pz - Seam) * Unit); if (kind == 3 && ones-- <= 0) pale.Add(box); else make[kind].Add(box); }
                void Column(double px, double pz, double sx, double sz, int kind) { Put(kind, px, 0, pz, sx, x, sz); for (int i = 0; i < K; i++) Put(kind + 1, px, x + i, pz, sx, 1, sz); }
                Column(0, 0, x, x, 0); for (int i = 0; i < A; i++) Column(x + i, 0, 1, x, 1); for (int i = 0; i < b; i++) Column(0, x + i, x, 1, 1);
                for (int i = 0; i < N; i++) if (i < fit) Column(x + i % A, x + i / A, 1, 1, 2); else Column(loose + (i - fit) % 4, (i - fit) / 4, 1, 1, 2);
                for (int i = 0; ones > 0; i++) Put(3, -2.2 - i % 2 * 1.15, i / 8, (i / 2) % 4 * 1.15, 1, 1, 1);
                for (int i = 0; i < 4; i++) blocks[i].Boxes(make[i]); ghost.Boxes(pale); ghost.Visible = pale.Count > 0;
                double t = 0.12; tray.Boxes(new[] { (o + new V3(-t, -0.05, t), o + new V3(w * Unit + t, 0, -d * Unit - t)) }.Select(p => (new V3(p.Item1.X, p.Item1.Y, p.Item2.Z), new V3(p.Item2.X, p.Item2.Y, p.Item1.Z))));
            }
            for (int i = 0; i < 4; i++) blocks[i].At = new V3(0, drop * 0.25 * (i + 1), 0);
            high.At = o + new V3(-0.15, h / 2 * Unit, -d * Unit); high.Text = $"`x + {K}`"; wide.At = o + new V3(w / 2 * Unit, 0.05, -d * Unit - 0.3); wide.Text = $"`x + {A}`"; deep.At = o + new V3(w * Unit + 0.25, 0.05, -d * 0.6 * Unit); deep.Text = $"`x + {b}`";
            wide.Visible = deep.Visible = Left == 0 && A > 0 && !blind; high.Visible = !blind || Left == 0; spare.Visible = Left > 0 && !blind; spare.Text = $"{Left} left over"; spare.At = o + new V3(-2.2 * Unit, 1.6 * Unit + (Left - 1) / 8 * Unit, -1.8 * Unit);
            double far = Math.Max(h * 1.15, (all + (Left > 0 ? 3.5 : 0)) * 0.8 + d * 0.35) * Unit; Scene.Look(Left > 0 ? -0.8 : 0, h * Unit * 0.42, 0, (4.2 + far * 2.05) * Scene.Back(), 24, 28);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your crate first."; return null; }
            if (Table.Rows.Any(r => (int)r[0].Number == round + 1 && r[1].Text == $"`x + {K}`")) { Message = "This height is in the table already. Choose another one."; return null; }
            Message = Left == 0 ? "Recorded. The remainder is 0, so this is a factor." : "Recorded. Compare the last two numbers of the row.";
            return new Cell[] { round + 1, $"`x + {K}`", -K * K * K + B * K * K - C * K + D, Left };
        }

        Action Look(Func<int[]> r, int height, int strips, string say, bool hide = false) => () => { free = true; blind = hide; now = r(); k.Max = Math.Max(height, Math.Min(5, B - 1)); k.Value = height; right.Max = Math.Max(1, M); right.Value = strips; Message = say; };

        void Ask()
        {
            int F(int[] p, int x) => p.Aggregate(0, (s, c) => s * x + c);
            int[] f1; int c1; do { f1 = new[] { 1, Random.Next(-4, 5), Random.Next(-6, 7), Random.Next(-9, 10) }; c1 = new[] { 2, 3, -2, -1 }[Random.Next(4)]; } while (f1[1] == 0 || f1[2] == 0 || f1[3] == 0 || F(f1, c1) == 0 || F(f1, c1) == F(f1, -c1));
            string Text3(int[] p) => Poly("x", p.Select(v => (Fraction)v).ToArray()); string Terms(int[] p, int x) => string.Join(" ", p.Select((v, i) => { int e = p.Length - 1 - i; string of = e == 0 ? "" : e == 1 ? $"({x})" : $"({x})^{e}"; string n = Math.Abs(v) == 1 && e > 0 ? "" : $"{Math.Abs(v)}"; return (i == 0 ? (v < 0 ? "-" : "") : v < 0 ? "- " : "+ ") + n + of; }));
            Questions.Add(new Question
            {
                Concept = "Remainder theorem", Marks = 2, Level = 1, Ask = $"Calculate the remainder when `f(x) = {Text3(f1)}` is divided by `{Shift("x", c1)}`.",
                Reply = Reply.Exact(F(f1, c1)), Slips = { new Slip { Code = "sign-of-divisor", Typed = () => $"{F(f1, -c1)}", Help = $"For which value of `x` is `{Shift("x", c1)}` equal to 0? Use that value." } },
                Working = () => new[] { $"`{Shift("x", c1)} = 0` if `x = {c1}`", $"`f({c1}) = {Terms(f1, c1)} = {F(f1, c1)}`" },
                Show = Look(() => crates[0], crates[0].Contains(3) ? 4 : 3, 0, "In this scene the divisor is another one. The remainder is what is left over or missing, and you find it without building the box.", false)
            });
            int m2 = new[] { -2, -1, 1, 2 }[Random.Next(4)], b2 = 4 * m2 - 1, c2 = 2 * new[] { -2, -1, 1, 2, 3 }[Random.Next(5)], d2 = 1 + Random.Next(8); if (m2 + c2 / 2 + d2 == 0) d2++; int[] f2 = { 2, b2, c2, d2 }; int half = m2 + c2 / 2 + d2;
            Questions.Add(new Question
            {
                Concept = "Remainder for a divisor such as 2x − 1", Marks = 2, Level = 3, Ask = $"Calculate the remainder when `g(x) = {Text3(f2)}` is divided by `2x - 1`.",
                Reply = Reply.Exact(half), Slips = { new Slip { Code = "used-one", Typed = () => $"{(F(f2, 1) == half ? half + 100 : F(f2, 1))}", Help = "`2x - 1` is not 0 when `x = 1`. Solve `2x - 1 = 0` first." }, new Slip { Code = "used-minus-half", Typed = () => (new Fraction(-2 + 2 * b2, 8) - new Fraction(c2, 2) + d2 is Fraction v && v == half ? v + 50 : new Fraction(-2 + 2 * b2, 8) - new Fraction(c2, 2) + d2).ToString(), Help = "Check the sign: `2x - 1 = 0` gives a positive `x`." } },
                Working = () => new[] { "`2x - 1 = 0` if `x = 1/2`", $"`g(1/2) = 2(1/2)^3 {(b2 < 0 ? "-" : "+")} {Math.Abs(b2)}(1/2)^2 {(c2 < 0 ? "-" : "+")} {Math.Abs(c2)}(1/2) + {d2} = {half}`" }
            });
            int c3 = 2 + Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "Factor theorem", Marks = 1, Level = 1, Ask = $"For a certain cubic, `p(-{c3}) = 0`. What do you know for sure?",
                Options = new[] { $"`x + {c3}` is a factor of `p(x)`", $"`x - {c3}` is a factor of `p(x)`", $"`-{c3}x` is a factor of `p(x)`", $"The remainder is `-{c3}` when `p(x)` is divided by `x`" },
                Why = $"The remainder is 0 when `p(x)` is divided by `x - (-{c3}) = x + {c3}`.", Slips = { new Slip { Option = 1, Code = "sign-of-factor", Help = $"Which of the brackets becomes 0 when `x = -{c3}`?" } }
            });
            int r, s, t; do { r = new[] { 1, 2, -1, -2 }[Random.Next(4)]; s = Random.Next(-5, 6); t = Random.Next(-5, 6); } while (s == 0 || t == 0 || s >= t || s == r || t == r || s + t == 0 || r + s + t == 0 || r * s + r * t + s * t == 0);
            int[] f4 = { 1, -(r + s + t), r * s + r * t + s * t, -r * s * t }; string rest = Poly("x", 1, -(s + t), s * t); Question solve;
            Questions.Add(new Question
            {
                Concept = "The quadratic factor", Marks = 2, Level = 2, Ask = $"`{Shift("x", r)}` is a factor of `h(x) = {Text3(f4)}`. Write down the quadratic factor: `h(x) = ({Shift("x", r)})(...)`.",
                Reply = Reply.Expression(rest), Slips = { new Slip { Code = "sign-of-constant", Typed = () => Poly("x", 1, -(s + t), -s * t), Help = $"The product of the last terms must be `{f4[3]}`." }, new Slip { Code = "middle-term", Typed = () => Poly("x", 1, f4[1], s * t), Help = $"The first and the last term are right. Multiply out and compare the terms with `x^2`: they must add up to `{Sum((f4[1], "x^2"))}`." } },
                Working = () => new[] { "The first term is `x^2`, because `x * x^2 = x^3`.", $"The last term is `{s * t}`, because `{Sub(-r)}({s * t}) = {f4[3]}`.", $"The middle term is `mx`. Terms with `x^2`: `m {(r > 0 ? "-" : "+")} {Math.Abs(r)} = {f4[1]}`, so `m = {-(s + t)}`.", $"`h(x) = ({Shift("x", r)})({rest})`" }
            });
            Questions.Add(solve = new Question
            {
                Concept = "Solve a cubic equation", Marks = 3, Level = 2, Ask = "Now solve `h(x) = 0`.",
                Reply = Reply.Values($"x = {r} or x = {s} or x = {t}"), Slips = { new Slip { Code = "signs-of-roots", Typed = () => $"x = {-r} or x = {-s} or x = {-t}", Help = "Each factor must be 0. What is `x` then?" } },
                Working = () => new[] { $"`{Factor("x", r)}{Factor("x", s)}{Factor("x", t)} = 0`", $"`x = {r}` or `x = {s}` or `x = {t}`" }
            });
            int r6 = new[] { 2, -1, -2, 3 }[Random.Next(4)], k6 = new[] { -5, -4, -3, 3, 4, 5, 6 }[Random.Next(7)], c6 = new[] { -4, -3, 2, 3, 5 }[Random.Next(5)], d6 = -(r6 * r6 * r6 + k6 * r6 * r6 + c6 * r6); if (d6 == 0) { c6++; if (c6 == 0) c6++; d6 = -(r6 * r6 * r6 + k6 * r6 * r6 + c6 * r6); }
            Questions.Add(new Question
            {
                Concept = "Find a coefficient", Marks = 3, Level = 3, Ask = $"`{Shift("x", r6)}` is a factor of `q(x) = x^3 + kx^2 {(c6 < 0 ? "-" : "+")} {(Math.Abs(c6) == 1 ? "" : $"{Math.Abs(c6)}")}x {(d6 < 0 ? "-" : "+")} {Math.Abs(d6)}`. Calculate the value of `k`.",
                Reply = Reply.Exact(k6), Slips = { new Slip { Code = "sign-of-divisor", Typed = () => { var v = new Fraction(r6 * r6 * r6 + c6 * r6 - d6, r6 * r6); return (v == k6 ? v + 1 : v).ToString(); }, Help = $"`{Shift("x", r6)} = 0` gives `x = {r6}`. Substitute that value." } },
                Working = () => new[] { $"`q({r6}) = 0`", $"`({r6})^3 + k({r6})^2 {(c6 < 0 ? "-" : "+")} {(Math.Abs(c6) == 1 ? "" : $"{Math.Abs(c6)}")}({r6}) {(d6 < 0 ? "-" : "+")} {Math.Abs(d6)} = 0`", $"`{r6 * r6}k = {-(r6 * r6 * r6 + c6 * r6 + d6)}`".Replace("`1k", "`k"), $"`k = {k6}`" }
            });
            var box = Sets.Where(p => !crates.Contains(p) && p.Distinct().Count() == 3).DefaultIfEmpty(new[] { 1, 2, 5 }).First(); int longest = box[2];
            Questions.Add(new Question
            {
                Concept = "The sides of a box", Marks = 3, Level = 3, Ask = $"A crate has a volume of `V = {Cubic(box)}` cm³ and a height of `x + {box[0]}` cm. Its floor is a rectangle. Write the LONGEST side of the floor in terms of `x`.",
                Reply = Reply.Expression($"x + {longest}"), Slips = { new Slip { Code = "shorter-side", Typed = () => $"x + {box[1]}", Help = "That is a side of the floor, but the other side is longer." }, new Slip { Code = "area-of-floor", Typed = () => Poly("x", 1, box[1] + box[2], box[1] * box[2]), Help = "That is the area of the floor. Factorise it to find the two sides." } },
                Working = () => new[] { $"`V = (x + {box[0]})({Poly("x", 1, box[1] + box[2], box[1] * box[2])})`", $"`V = (x + {box[0]})(x + {box[1]})(x + {box[2]})`", $"The longest side of the floor is `x + {longest}` cm." },
                Show = Look(() => box, box[0], 0, "The height is given. How must the floor be packed to become a rectangle?", true), Prove = Look(() => box, box[0], longest, "The floor is a full rectangle.")
            });
        }
    }
}
