using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Boxes in numbers that are powers of 2. First a stack whose length, depth and height double: the exponents add. Then two piles made of the same
    /// layers of 2^x boxes: a common factor. Last a square of k by k boxes with k = 2^x: the k-method. One box is 1 unit.
    /// </summary>
    public class PowerBlocks : MathsActivity
    {
        /// <summary>What 0: a stack with 2^A in a row, 2^C layers and 2^N boxes. What 1: 2^(x+A) ± 2^x = N. What 2: k² − Ak = N. X is the right exponent.</summary>
        class Job { public int What, A, C, N, X; public bool Minus; public int Layers => (1 << A) + (Minus ? -1 : 1); }
        const string InkA = "F87171", InkB = "4ADE9C", InkC = "7DB4FF", InkK = "FBBF24", Red = "DC2626", Green = "047857", Blue = "1D4ED8", Amber = "B45309"; const double Gap = 0.05;
        Job[] jobs; Job now; int round; bool guest, secret; readonly HashSet<int> kept = new HashSet<int>(); LabSlider a, b, c, x; Shape even, odd, gone; Prop pallet, second; readonly Sign[] signs = new Sign[4]; string drawn = ""; double size = 6, wantSize = 6, midX, midY, midZ;

        public override string Id => "power-blocks";
        public override string Title => "Boxes in powers of 2";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Stack boxes in numbers such as `2^3` and `2^5`. See why exponents add, how to take out a common factor, and how the `k`-method works.";
        public override string[] Method => new[]
        {
            "Order 1: change the row, the depth and the height. Each step makes the stack twice as large. Which law of exponents do you see?",
            "Order 2: two piles are made of the same layers. Count the layers, and find `x`.",
            "Order 3: the boxes lie in a square of `k` by `k`, where `k = 2^x`. Find the `k` that leaves the right number of boxes.",
            "Record each order. Then answer the questions."
        };
        public override string Model => "Real boxes come in whole numbers, so here `x` is 0, 1, 2 and so on. In an equation, `x` can also be negative or a fraction.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m+n)`", "`a^m/a^n = a^(m-n)`", "`(a^m)^n = a^(mn)`", "`a^0 = 1` and `a^(-n) = 1/a^n`" };

        static readonly (int b, int c, int x)[] Squares = { (6, 16, 3), (7, 8, 3), (4, 32, 3), (3, 4, 2), (2, 8, 2) };

        protected override void Build()
        {
            int rowUp = 1 + Random.Next(2), up = 2 + Random.Next(2), deep = 1 + Random.Next(3); if (rowUp == up && up == deep) deep = 3 - Random.Next(2) * 2; int m = 1 + Random.Next(3), xs = 2 + Random.Next(2); bool minus = m > 1 && Random.Next(2) == 0; var sq = Squares[Random.Next(5)];
            jobs = new[] { new Job { A = rowUp, C = up, N = rowUp + up + deep, X = deep }, new Job { What = 1, A = m, Minus = minus, X = xs }, new Job { What = 2, A = sq.b, N = sq.c, X = sq.x } }; jobs[1].N = jobs[1].Layers << xs; now = jobs[0];
            Scene.Room = "AlgebraHall"; pallet = Scene.Add("AlgebraPallet"); second = Scene.Add("AlgebraPallet"); even = Scene.Shape("E9963A"); odd = Scene.Shape("F4C04E"); gone = Scene.Shape("DC2626", 0.5);
            for (int i = 0; i < 4; i++) { signs[i] = Scene.Label("", 0, 0, 0); signs[i].Pixels = 16; }
            a = Slider("a", "Boxes in a row", 0, 3, 1, 0, "", Changed); b = Slider("b", "Rows from front to back", 0, 3, 1, 0, "", Changed); c = Slider("c", "Layers", 0, 3, 1, 0, "", Changed); x = Slider("x", "Exponent `x`", 0, 4, 1, 0, "", Changed);
            foreach (var s in new[] { a, b, c }) { s.Visible = () => now.What == 0; s.Format = v => "`2^" + Num(v) + "`"; } x.Visible = () => now.What > 0; even.Tap = odd.Tap = "more";
            Button("more", "Twice as many", () => { if (now.What > 0) x.Set(x.Value + 1); else { var s = a.Value <= b.Value && a.Value <= c.Value ? a : b.Value <= c.Value ? b : c; s.Set(s.Value + 1); } }).InScene = true;
            Button("next", "Next order", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the orders", () => Go(), true).Visible = () => guest;
            Formula = Line; Read("Order", () => now.What == 0 ? guest ? "–" : $"`2^{now.N}` boxes, `2^{now.A}` in a row, `2^{now.C}` layers" : secret ? "?" : now.What == 1 ? $"`{Pile} = {now.N}`" : $"`k^2 - {now.A}k = {now.N}`, `k = 2^x`"); Read("Boxes", () => secret ? "?" : Num(Boxes));
            Table.Columns = new[] { new Column("Order"), new Column("How it works"), new Column("Exponent") }; Go(); Ask();
        }

        int Av => (int)a.Value; int Bv => (int)b.Value; int Cv => (int)c.Value; int K => 1 << (int)x.Value;
        string Pile => $"2^(x+{now.A}) {(now.Minus ? "-" : "+")} 2^x";
        int Boxes => now.What == 0 ? 1 << Av + Bv + Cv : now.What == 1 ? now.Layers * K : K * K - now.A * K;
        bool Solved => now.What == 0 ? Av == now.A && Cv == now.C && Av + Bv + Cv == now.N : Boxes == now.N;

        string Line()
        {
            if (now.What == 0) return $"`col({InkA} ; 2^{Av}) * col({InkB} ; 2^{Bv}) * col({InkC} ; 2^{Cv}) = 2^(col({InkA} ; {Av}) + col({InkB} ; {Bv}) + col({InkC} ; {Cv})) = {Num(1 << Av + Bv + Cv)}`";
            if (now.What == 1) return secret ? $"`{Pile}`" : $"`{Pile} = 2^x (2^{now.A} {(now.Minus ? "-" : "+")} 1) = col({InkK} ; {K}) * {now.Layers} = {Num(Boxes)}`";
            return secret ? $"`k^2 - {now.A}k`" : $"`k^2 - {now.A}k = col({InkK} ; {K})^2 - {now.A} * col({InkK} ; {K}) = {Num(Boxes)}`";
        }

        void Go()
        {
            guest = secret = false; now = jobs[round]; bool done = kept.Contains(round); a.Value = done ? now.A : 0; b.Value = done ? now.X : 0; c.Value = done ? now.C : 0; x.Value = done ? now.X : 0;
            Message = done ? round == 2 ? "All three orders are done. Go to the questions." : "This order is done. Press Next order." : now.What == 0 ? $"Order 1: `2^{now.N}` boxes in one stack, with `2^{now.A}` boxes in a row and `2^{now.C}` layers. Build it." : now.What == 1 ? $"Order 2: {(now.Minus ? $"a pile of `2^(x+{now.A})` boxes, but `2^x` of them are taken away. That leaves {now.N}" : $"two piles, `2^(x+{now.A})` and `2^x` boxes. Together they have {now.N}")}. Find `x`." : $"Order 3: a square of `k` by `k` boxes. {now.A} rows are sold, and {now.N} boxes are left. Find `k = 2^x`.";
        }

        void Changed()
        {
            if (guest) return; string n = Num(Boxes);
            if (now.What == 0) Message = Solved ? $"That is the order: {n} boxes. Look at the exponents in the formula, and record it." : Av + Bv + Cv == now.N ? $"The number of boxes is right, but look at the row and the layers in the order." : $"Now there are {n} boxes. Each step made the stack twice as large.";
            else if (now.What == 1) Message = Solved ? $"Right: {now.Layers} layers of {K} boxes are {n}. Record it." : $"{now.Layers} layers of {K} {(K == 1 ? "box" : "boxes")} are {n}. The order is {now.N}.";
            else Message = Solved ? $"Right: {K * K} boxes less {now.A} rows of {K} leaves {n}. Record it." : Boxes < 0 ? $"The square has only {K} {(K == 1 ? "row" : "rows")}. You can't sell {now.A}." : $"{K * K} boxes less {now.A} rows of {K} leaves {n}. The order says {now.N}.";
        }

        protected override void Tick(double dt)
        {
            string key = $"{now.What} {now.A} {now.Minus} {Av} {Bv} {Cv} {K} {secret}"; if (key != drawn) { drawn = key; Make(); }
            size += (wantSize - size) * (dt == 0 ? 1 : 1 - Math.Exp(-5 * dt)); Scene.Look(midX, midY, midZ, size, now.What == 2 ? 0 : -24, now.What == 2 ? 52 : 22);
        }

        static (V3, V3) Cube(double x, double y, double z) => (new V3(x + Gap / 2, y, z + Gap / 2), new V3(x + 1 - Gap / 2, y + 1 - Gap, z + 1 - Gap / 2));
        void Put(int i, string text, V3 at, string colour) { signs[i].Text = text; signs[i].At = at; signs[i].Colour = colour; signs[i].Visible = text != ""; }
        /// <summary>Boxes from a corner, with only those that can be seen from outside.</summary>
        static IEnumerable<(V3, V3)> Block(double x, double y, double z, int w, int h, int d)
        { for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) for (int k = 0; k < d; k++) if (i == 0 || i == w - 1 || j == h - 1 || k == 0) yield return Cube(x + i, y + j, z + k); }

        void Make()
        {
            const double floor = 0.24; for (int i = 0; i < 4; i++) signs[i].Visible = false; second.Visible = false; gone.Visible = false; double wide, high, deep; pallet.Visible = true;
            void Under(Prop p, double x0, double w, double d) { p.At = new V3(x0 + w / 2, 0, d / 2); p["Wood"].Scale = new V3(w + 0.2, 1, d + 0.2); p.Visible = true; }
            if (now.What == 0)
            {
                int w = 1 << Av, d = 1 << Bv, h = 1 << Cv; var all = Block(-w / 2.0, floor, 0, w, h, d).ToList(); Under(pallet, -w / 2.0, w, d);
                even.Boxes(all.Where((_, i) => Colour(all[i]))); odd.Boxes(all.Where((_, i) => !Colour(all[i]))); bool Colour((V3 low, V3 high) q) => ((int)Math.Round(q.low.X - Gap / 2 + 40) + (int)Math.Round(q.low.Y - floor) + (int)Math.Round(q.low.Z - Gap / 2)) % 2 == 0;
                Put(0, $"`2^{Av} = {w}`", new V3(0, 0, -0.75), Red); Put(1, $"`2^{Bv} = {d}`", new V3(w / 2.0 + 1.0 + 0.1 * w, 0.1, d / 2.0), Green); Put(2, $"`2^{Cv} = {h}`", new V3(-w / 2.0 - 0.9 - 0.1 * w, floor + h / 2.0, 0), Blue);
                wide = w + 0.5 * d; high = h + 0.4 * d; deep = d; midX = 0; midY = h / 2.0; midZ = d / 2.0;
            }
            else if (now.What == 1)
            {
                // A layer of 2^x boxes, as square as possible. The large pile has 2^A such layers.
                int e = (int)x.Value, w = 1 << (e + 1) / 2, d = 1 << e / 2, n = 1 << now.A; var one = new List<(V3, V3)>(); var two = new List<(V3, V3)>(); double left = now.Minus ? -w / 2.0 : -w - 0.8, right = 0.8;
                IEnumerable<(V3, V3)> Layer(double x0, int j) { double y = floor + j * 1.18; for (int i = 0; i < w; i++) for (int k = 0; k < d; k++) yield return Cube(x0 + i, y, k); }
                for (int j = 0; j < n; j++) if (!now.Minus || j < n - 1) (j % 2 == 0 ? one : two).AddRange(Layer(left, j)); Under(pallet, left, w, d);
                if (now.Minus) { gone.Boxes(Layer(left, n - 1).Select(q => (q.Item1 + new V3(0, 0.45, 0), q.Item2 + new V3(0, 0.45, 0)))); gone.Visible = true; } else { one.AddRange(Layer(right, 0)); Under(second, right, w, d); }
                even.Boxes(one); odd.Boxes(two); double top = floor + n * 1.18; string k1 = secret ? "`2^x`" : $"`2^x = {K}`";
                Put(0, $"`2^(x+{now.A})`: {n} layers", new V3(left + w / 2.0, 0, -0.9), Amber); if (!now.Minus) { Put(1, "`2^x`: 1 layer", new V3(right + w / 2.0, floor + 1.7, 0), Amber); Put(2, k1 + " in a layer", new V3(right + w / 2.0, 0, -0.9), Blue); } else { Put(1, "`2^x` taken away", new V3(left + w / 2.0, top + 1.0, 0), Red); Put(2, k1 + " in a layer", new V3(left + w + 1.2, floor + 0.6, 0), Blue); }
                wide = now.Minus ? w + 5 : 2 * w + 1.6 + 0.5 * d; high = top + 1.6; deep = d; midX = now.Minus ? 0.6 : 0; midY = top / 2; midZ = d / 2.0;
            }
            else
            {
                int k = K, s = Math.Min(now.A, k); var left = new List<(V3, V3)>(); var other = new List<(V3, V3)>(); var red = new List<(V3, V3)>();
                for (int i = 0; i < k; i++) for (int j = 0; j < k; j++) if (j >= k - s) { var q = Cube(i - k / 2.0, floor + 0.9, j); red.Add(q); } else (i % 2 == j % 2 ? left : other).Add(Cube(i - k / 2.0, floor, j));
                even.Boxes(left); odd.Boxes(other); gone.Boxes(red); gone.Visible = true; Under(pallet, -k / 2.0, k, k); string kk = secret ? "`k`" : $"`k = {k}`";
                Put(0, kk, new V3(0, 0, -0.5 - 0.05 * k), Blue); Put(1, kk, new V3(-k / 2.0 - 0.6 - 0.12 * k, 0, k / 2.0), Blue); Put(2, now.A > k ? $"only {k} of {now.A} rows" : $"{now.A} rows sold", new V3(k * 0.12, floor + 1.7, k - s / 2.0), Red); Put(3, secret || now.A >= k ? "" : $"{Num(Boxes)} left", new V3(0, floor + 1, (k - s) / 2.0), Green);
                wide = k + 2.5; high = k + 1.5; deep = 0; midX = 0; midY = 0; midZ = k / 2.0;
            }
            wantSize = Math.Max(6.5, Math.Max(wide * 2.0, high * 2.45) + deep * 0.6 + 2.2);
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the orders first."; return null; }
            if (kept.Contains(round)) { Message = "This order is recorded already."; return null; }
            if (!Solved) { Message = now.What == 0 ? $"The order is `2^{now.N}` boxes, with `2^{now.A}` in a row and `2^{now.C}` layers." : $"The order must have exactly {now.N} boxes. Now there are {Num(Boxes)}."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next order." : "All three orders are done. Go to the questions.";
            return now.What == 0 ? new Cell[] { $"`2^{now.N}` boxes", $"`2^{Av} * 2^{Bv} * 2^{Cv} = 2^{now.N}`", $"`{Av} + {Bv} + {Cv} = {now.N}`" } : now.What == 1 ? new Cell[] { $"`{Pile} = {now.N}`", $"`{now.Layers} * 2^x = {now.N}`", $"`x = {now.X}`" } : new Cell[] { $"`2^(2x) - {now.A} * 2^x = {now.N}`", $"`k = {K}`, not `k = -{now.N / K}`", $"`x = {now.X}`" };
        }

        // ---- the questions
        Action See(string say, Job j, int exponent, bool hide) => () => { guest = true; secret = hide; now = j; a.Value = j.A; c.Value = j.C; b.Value = exponent; x.Value = exponent; Message = say; };

        void Ask()
        {
            int p = 2 + Random.Next(4), q = 1 + Random.Next(p - 1); var up = new Fraction(1 << p - q);
            Questions.Add(new Question
            {
                Concept = "Laws of exponents", Marks = 2, Level = 2, Ask = $"Simplify `(2^(n+{p}) * 2^(n-{q}))/4^n` without a calculator.", Reply = Reply.Exact(up),
                Slips = { new Slip { Code = "multiplied-exponents", Typed = () => $"2^(-{p * q})", Help = "When you multiply powers with the same base, do you add or multiply the exponents?" }, new Slip { Code = "sign-of-exponent", Typed = () => $"{1 << p + q}", Help = $"Add the exponents again: `n + {p} + n - {q}`." } },
                Working = () => new[] { $"`= 2^(n + {p} + n - {q})/(2^2)^n = 2^(2n + {p - q})/2^(2n)`", $"`= 2^{p - q} = {up}`" },
                Show = See("The three exponents are added to get all the boxes. The same law works for letters.", new Job { A = 1, C = 2, N = 5 }, 2, false)
            });
            var (m, minus, under) = new[] { (3, false, 3), (4, true, 5), (4, true, 3), (5, false, 11) }[Random.Next(4)]; int layers = (1 << m) + (minus ? -1 : 1), value = layers / under; string sign = minus ? "-" : "+", top = $"2^(x+{m}) {sign} 2^x";
            Questions.Add(new Question
            {
                Concept = "Take out a common factor", Marks = 3, Level = 3, Ask = $"Simplify `({top})/({under} * 2^x)`.", Reply = Reply.Exact(value.ToString()),
                Slips = { new Slip { Code = "lost-the-one", Typed = () => $"{1 << m}/{under}", Help = "Take `2^x` out of both terms. What is left of the second term? It is not 0." }, new Slip { Code = "sign-of-one", Typed = () => new Fraction((1 << m) + (minus ? 1 : -1), under).ToString(), Help = "Look at the sign between the two powers." } },
                Working = () => new[] { $"`= (2^x * 2^{m} {sign} 2^x)/({under} * 2^x)`", $"`= (2^x (2^{m} {sign} 1))/({under} * 2^x)`", $"`= {layers}/{under} = {value}`" },
                Show = See("This is a smaller example. Every layer has `2^x` boxes. How many layers are there in all? Now do the same with your numbers.", new Job { What = 1, A = 2, Minus = minus }, 1, true)
            });
            int bs = 3 + 2 * Random.Next(2), e = 2 + Random.Next(2); if (bs == 5) e = 2; long total = (long)Math.Pow(bs, e) * (1 + bs);
            Questions.Add(new Question
            {
                Concept = "Equation with a common factor", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{bs}^(x+1) + {bs}^x = {total}`.", Reply = Reply.Values($"x = {e}"),
                Slips = { new Slip { Code = "answer-is-power", Typed = () => $"x = {(long)Math.Pow(bs, e)}", Help = $"That is the value of `{bs}^x`. What is `x`?" } },
                Working = () => new[] { $"`{bs}^x ({bs} + 1) = {total}`", $"`{bs}^x = {total / (bs + 1)} = {bs}^{e}`", $"`x = {e}`" },
                Show = See("The same idea with powers of 2: count the layers, and then find how many boxes a layer has.", new Job { What = 1, A = 1 }, 2, true)
            });
            var left = Squares.Where(t => t.b != jobs[2].A).ToArray(); var (kb, kc, kx) = left[Random.Next(left.Length)]; int k1 = 1 << kx, k2 = kc / k1; var j4 = new Job { What = 2, A = kb, N = kc, X = kx };
            Questions.Add(new Question
            {
                Concept = "The k-method", Marks = 4, Level = 3, Ask = $"Solve for `x`: `2^(2x) - {kb} * 2^x - {kc} = 0`.", Reply = Reply.Values($"x = {kx}"),
                Slips = { new Slip { Code = "stopped-at-k", Typed = () => $"x = {k1} or x = -{k2}", Help = "Those are the values of `k`. Now write `2^x = k`, and find `x`." }, new Slip { Code = "stopped-at-k", Typed = () => $"x = {k1}", Help = $"That is the value of `2^x`. Which `x` gives `2^x = {k1}`?" } },
                Working = () => new[] { "Let `k = 2^x`. Then `2^(2x) = k^2`.", $"`k^2 - {kb}k - {kc} = 0`", $"`(k - {k1})(k + {k2}) = 0`", $"`2^x = {k1}` or `2^x = -{k2}`, but `2^x > 0`", $"`x = {kx}`" },
                Show = See($"The square has `k` by `k` boxes, and {kb} rows of `k` are taken away. Which equation in `k` do you get?", j4, kx == 3 ? 4 : 3, true), Prove = See($"Here `k = 2^{kx} = {k1}`, and {kc} boxes are left.", j4, kx, false)
            });
            Questions.Add(new Question
            {
                Concept = "The value of k that must go", Marks = 1, Level = 1, Ask = $"Why does `2^x = -{k2}` have no solution?", Options = new[] { "`2^x` is positive for every real `x`", "`x` would be negative", $"{k2} is not a power of 2", "`k` must be a whole number" },
                Why = "A negative exponent gives a small positive number, such as `2^(-2) = 1/4`. It never gives a negative one.",
                Slips = { new Slip { Option = 1, Code = "negative-exponent", Help = "What is `2^(-1)`? Is it negative?" } }
            });
            // n^inner < bs^outer in small numbers. In the question both exponents are m times as large, so that no calculator shows the powers.
            var (inner, root, outer) = new[] { (2, 2, 5), (2, 2, 7), (2, 3, 3), (2, 3, 5), (2, 6, 3), (2, 7, 3), (3, 2, 7), (3, 2, 8), (3, 3, 4), (3, 3, 5) }[Random.Next(10)]; int m6 = new[] { 25, 30, 40, 50, 60 }[Random.Next(5)], limit = (int)Math.Pow(root, outer), most = 1; while (Math.Pow(most + 1, inner) < limit) most++;
            Questions.Add(new Question
            {
                Concept = "Compare powers with large exponents", Marks = 3, Level = 4, Ask = $"Without a calculator: determine the largest whole number `n` for which `n^{inner * m6} < {root}^{outer * m6}`.", Reply = Reply.Exact(most.ToString()),
                Slips =
                {
                    new Slip { Code = "one-too-large", Typed = () => $"{most + 1}", Help = "This number is just too large. Test it in the inequality with the small exponents." }, new Slip { Code = "same-base-only", Typed = () => $"{root}", Help = $"`n = {root}` makes the inequality true, but it is not the largest. Can you write both sides as a power with the same exponent?" },
                    new Slip { Code = "stopped-at-power", Typed = () => $"{limit}", Help = $"That is the value of `{root}^{outer}`. It is the limit for `n^{inner}`, not for `n`." }
                },
                Working = () => new[] { $"`(n^{inner})^{m6} < ({root}^{outer})^{m6}`", $"`n^{inner} < {root}^{outer} = {limit}`, because both sides are positive", $"`{most}^{inner} = {Math.Pow(most, inner)}` and `{most + 1}^{inner} = {Math.Pow(most + 1, inner)}`, so `n = {most}`" },
                Show = See("This stack has `2^2` boxes in each of three directions, so `2^6 = (2^2)^3`. You can split an exponent into two factors. Which large number divides both exponents in your question?", new Job { A = 2, C = 2, N = 6 }, 2, false)
            });
        }
    }
}
