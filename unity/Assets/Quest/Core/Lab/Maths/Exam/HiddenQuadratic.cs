using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Dish A has b^x thousand bacteria after x hours, and dish B has b^(n - x) thousand. With k = b^x the total is k + b^n/k, so the times with a given total come from
    /// a quadratic equation. A bar in front of the dishes shows the two numbers one after the other. One dot is 1 thousand.
    /// </summary>
    public class HiddenQuadratic : MathsProblem
    {
        const string InkA = "1D4ED8", InkB = "B91C1C", LightA = "7DB4FF", LightB = "F87171"; const double Apart = 1.65, Size = 1.24, Long = 6.2, BarZ = -2.25;
        /// <summary>The base, the exponent n, and the first of the two times. The second one is n less the first.</summary>
        static readonly (int b, int n, int p)[] Sets = { (2, 5, 2), (2, 6, 2), (2, 7, 2), (2, 7, 3), (2, 8, 2), (2, 8, 3), (3, 5, 2) };
        int b, n, p; double shown, clock; bool swing, unknown; string drawn = "";
        LabSlider x; Shape dotsA, dotsB, barA, barB, mark; Sign tagA, tagB, tagMark, tagBar; int[] places; Question solve, times, least;

        static int Pow(int b, int e) { int v = 1; for (int i = 0; i < e; i++) v *= b; return v; }
        int N => Pow(b, n); int Small => Pow(b, p); int Large => Pow(b, n - p); int S => Small + Large; double A => Math.Pow(b, shown); double B => Math.Pow(b, n - shown);

        public override string Id => "exam-algebra-hidden-quadratic";
        public override string Title => "Bacteria in two dishes";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Find the quadratic equation that hides in an equation with exponents or with a root. Use a new letter, solve, and go back to `x`.";
        public override string[] Problem => new[]
        {
            "Nomsa works in a laboratory in Durban. She has bacteria in two dishes.",
            b == 2 ? "Dish A starts with 1 thousand bacteria. Their number doubles every hour." : "Dish A starts with 1 thousand bacteria. Every hour there are 3 times as many.",
            $"Dish B starts with {N} thousand bacteria. She puts a medicine into it. Every hour only {(b == 2 ? "half" : "one third")} of the bacteria are left.",
            $"After `x` hours there are `{b}^x` thousand bacteria in dish A, and `{b}^({n}-x)` thousand in dish B."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 1", "NSC November 2024 P1, question 1", "NSC November 2022 P1, question 1", "NSC May/June 2022 P1, question 1" };
        public override string Model => "Real bacteria don't grow in such an exact way, and they stop when there is no food left. One dot stands for 1 thousand bacteria, which are much too small to see.";
        public override string[] DataSheet => new[] { "`a^(m+n) = a^m * a^n`", "`a^(m-n) = a^m/a^n`", "`(a^m)^n = a^(mn)`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`" };

        protected override void Build()
        {
            (b, n, p) = Sets[Random.Next(Sets.Length)]; Scene.Look(0, 0.1, -0.45, 11.4, 0, 52);
            Scene.Add("AlgebraExamDish", -Apart); Scene.Add("AlgebraExamDish", Apart); dotsA = Scene.Shape("2563EB"); dotsB = Scene.Shape("DC2626"); barA = Scene.Shape("3B82F6"); barB = Scene.Shape("EF4444"); mark = Scene.Shape("0F172A");
            // The places of the dots: a spiral that fills the dish evenly, in a mixed order.
            places = Enumerable.Range(0, N).ToArray(); for (int i = N - 1; i > 0; i--) { int j = Random.Next(i + 1); (places[i], places[j]) = (places[j], places[i]); }
            Sign Tag(string text, double px, double py, double pz, string c) { var s = Scene.Label(text, px, py, pz, 0.2, c); s.Pixels = 16; return s; }
            tagA = Tag("dish A", -Apart, 0.3, 1.75, InkA); tagB = Tag("dish B", Apart, 0.3, 1.75, InkB); tagBar = Tag("A and B together", 0, 0.1, BarZ - 0.6, "334155"); tagMark = Tag($"{S} thousand", 0, 0.3, BarZ + 0.5, "0F172A");
            x = Slider("x", "Time, `x`", 0, 1, 0.25, 0, "h", () => swing = unknown = false); Ask();
            Read("Time", () => unknown && !least.Closed ? "?" : $"{Num(shown, 1)} h"); ReadAfter(least, "A + B, in thousands", () => { double u = Math.Round(A, 1), v = Math.Round(B, 1); return $"{Num(u, 1)} + {Num(v, 1)} = {Num(u + v, 1)}"; });
            Formula = () => $"`\"together\" = col({LightA} ; {b}^x) + col({LightB} ; {b}^({n}-x))`"; Message = "Move the time to 1 hour. What happens in each dish?";
        }

        protected override void Pose(double dt)
        {
            clock += dt; Open(); double want = swing ? n / 2.0 * (1 - Math.Cos(clock * 0.7)) : x.Value; shown = dt == 0 || swing || Math.Abs(want - shown) < 0.004 ? want : shown + (want - shown) * (1 - Math.Exp(-6 * dt));
            if (swing) x.Value = Math.Min(x.Max, Math.Max(0, Math.Round(shown * 4) / 4));
            string key = $"{shown:0.###}"; if (key != drawn) { drawn = key; Dots(dotsA, A, -Apart); Dots(dotsB, B, Apart); Bar(); }
            mark.Visible = tagMark.Visible = !swing;
        }
        /// <summary>One low dome for every thousand. The last one is smaller while it grows or goes away.</summary>
        void Dots(Shape s, double count, double middle)
        {
            const int sides = 7; var at = new List<V3>(); var tri = new List<int>(); double full = Math.Min(0.105, Size * 0.72 / Math.Sqrt(N));
            for (int i = 0; i < N && i < count - 1e-6; i++)
            {
                double r = full * Math.Sqrt(Math.Min(1, count - i)), d = (Size - full) * Math.Sqrt((places[i] + 0.5) / N), turn = places[i] * 2.39996; var c = new V3(middle + d * Math.Cos(turn), 0.165, d * Math.Sin(turn)); int m = at.Count;
                for (int k = 0; k < sides; k++) { double a = 2 * Math.PI * k / sides; at.Add(c + new V3(r * Math.Cos(a), 0, r * Math.Sin(a))); } at.Add(c + new V3(0, r * 0.75, 0)); for (int k = 0; k < sides; k++) tri.AddRange(new[] { m + k, m + sides, m + (k + 1) % sides });
            }
            s.Set(at, tri);
        }
        void Bar()
        {
            double one = Long / (N + 1), left = -Long / 2, a = left + A * one, c = a + B * one; barA.Boxes(new[] { (new V3(left, 0, BarZ - 0.16), new V3(a, 0.2, BarZ + 0.16)) }); barB.Boxes(new[] { (new V3(a, 0, BarZ - 0.16), new V3(c, 0.2, BarZ + 0.16)) });
            double at = left + S * one; mark.Boxes(new[] { (new V3(at - 0.02, 0, BarZ - 0.3), new V3(at + 0.02, 0.24, BarZ + 0.3)) }); tagMark.At = new V3(at, 0.3, BarZ + 0.55);
        }
        /// <summary>The learner can only look at the first hour, until the two times are found.</summary>
        void Open() { if (times.Closed) x.Max = n; }
        Action Look(string say, double at, bool swings = false) => () => { swing = swings; unknown = swings; clock = 0; Open(); if (!swings) x.Value = Math.Min(x.Max, at); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "A power in terms of k", Marks = 1, Level = 1, Ask = $"Let `k = {b}^x`. Write `{b}^({n}-x)`, the number of thousands in dish B, in terms of `k`.", Reply = Reply.Expression($"{N}/k"),
                Slips = { new Slip { Code = "minus-in-exponent", Typed = () => $"{N} - k", Help = "A minus sign in the exponent comes from a division, and not from a subtraction. Look at the laws of exponents." }, new Slip { Code = "number-not-worked-out", Typed = () => $"{n}/k", Help = $"The top of the fraction is `{b}^{n}`. How much is that?" } },
                Working = () => new[] { $"`{b}^({n}-x) = {b}^{n}/{b}^x = {N}/k`" }, Show = Look($"After 1 hour, dish B has {N} thousand divided by {b}. What do you divide by after `x` hours?", 1)
            });
            Questions.Add(solve = new Question
            {
                Number = "1.2", Concept = "Multiply by k to get a quadratic", Marks = 3, Level = 2, Ask = $"Solve for `k`: `k + {N}/k = {S}`.", Reply = Reply.Values($"k = {Small} or k = {Large}"),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => $"k = -{Large} or k = -{Small}", Help = "Which `k` makes each bracket 0?" }, new Slip { Code = "found-x", Typed = () => $"k = {p} or k = {n - p}", Help = $"Test your numbers in the equation. Is `{p} + {N}/{p}` equal to {S}?" } },
                Working = () => new[] { $"`k^2 + {N} = {S}k`", $"`(k - {Small})(k - {Large}) = 0`", $"`k = {Small}` or `k = {Large}`" },
                Show = Look($"The blue part of the bar is `k`, and the red part is `{N}/k`. The black line is at {S} thousand. With the right `k`, the bar ends there.", 0)
            });
            Questions.Add(times = new Question
            {
                Number = "1.3", Concept = "Go back from k to x", Marks = 3, Level = 3, Ask = $"Hence, solve for `x`: `{b}^x + {b}^({n}-x) = {S}`. These are the times when the two dishes together have {S} thousand bacteria.", Reply = Reply.Values($"x = {p} or x = {n - p}"),
                Follow = () => After(solve, w =>
                {   // Only numbers that are powers of the base give an x without a calculator. A negative one has no x.
                    var es = Values(w).Where(v => v > 0).Select(v => Math.Log(v) / Math.Log(b)).ToArray(); return es.Length == 0 || es.Any(e => Math.Abs(e - Math.Round(e)) > 1e-9) ? null : Reply.Values(string.Join(" or ", es.Select(e => $"x = {Math.Round(e)}").Distinct()));
                }),
                Slips = { new Slip { Code = "stopped-at-k", Typed = () => $"x = {Small} or x = {Large}", Help = $"Those are the values of `k`. Now write `{b}^x = {Small}`, and find the exponent." }, new Slip { Code = "divided-by-base", Typed = () => $"x = {new Fraction(Small, b)} or x = {new Fraction(Large, b)}", Help = $"`{b}^x` is not `{b}x`. How often do you multiply {b} by itself to get {Small}?" } },
                Working = () => new[] { $"`k = {b}^x`, so `{b}^x = {Small}` or `{b}^x = {Large}`", $"`{b}^x = {b}^{p}` or `{b}^x = {b}^{n - p}`", $"`x = {p}` or `x = {n - p}`" },
                Show = Look($"Dish A has `k` thousand bacteria, and `k = {b}^x`. After 1 hour that is {b}. For which `x` do you get your values of `k`?", 1), Prove = Look($"After {n - p} hours the bar ends at the black line for the second time. After {p} hours the numbers in the two dishes were the other way round.", n - p)
            });
            var (c, r) = new[] { (2, 3), (2, 4), (3, 1), (3, 2), (5, 1) }[Random.Next(5)]; int top = Pow(c, r), mid = c * top + 1; string first = $"{c}^(2x+1) - {mid} * {c}^x + {top} = 0";
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "An exponent with 2x: the k-method", Marks = 4, Level = 3, Ask = $"This is another equation. Solve for `x`: `{first}`.", Reply = Reply.Values($"x = -1 or x = {r}"),
                Slips = { new Slip { Code = "stopped-at-k", Typed = () => $"x = 1/{c} or x = {top}", Help = $"Those are the values of `{c}^x`. Which exponents give them?" }, new Slip { Code = "sign-of-exponent", Typed = () => $"x = 1 or x = {r}", Help = $"Which exponent gives the fraction `1/{c}`?" }, new Slip { Code = "fraction-rejected", Typed = () => $"x = {r}", Help = $"That value is right. But `{c}^x` can also be a fraction between 0 and 1." } },
                Working = () => new[] { $"`{c} * {c}^(2x) - {mid} * {c}^x + {top} = 0`. Let `k = {c}^x`.", $"`{c}k^2 - {mid}k + {top} = 0`", $"`({c}k - 1)(k - {top}) = 0`", $"`{c}^x = 1/{c} = {c}^(-1)` or `{c}^x = {top}{(r == 1 ? "" : $" = {c}^{r}")}`", $"`x = -1` or `x = {r}`" }
            });
            int u = Random.Next(3, 8), v = Random.Next(1, u);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "A quadratic in the root of x", Marks = 4, Level = 3, Ask = $"Solve for `x`: `x - {(u - v == 1 ? "" : u - v + "")}sqrt(x) = {u * v}`.", Reply = Reply.Values($"x = {u * u}"),
                Slips = { new Slip { Code = "negative-root-kept", Typed = () => $"x = {v * v} or x = {u * u}", Help = $"Test `x = {v * v}` in the equation. Can `sqrt(x)` be equal to `-{v}`?" }, new Slip { Code = "stopped-at-k", Typed = () => $"x = -{v} or x = {u}", Help = "Those are the values of `sqrt(x)`. What is `x` then?" }, new Slip { Code = "stopped-at-k", Typed = () => $"x = {u}", Help = "That is the value of `sqrt(x)`. What is `x` then?" } },
                Working = () => new[] { "Let `k = sqrt(x)`. Then `x = k^2`.", $"`{Poly("k", 1, v - u, -u * v)} = 0`", $"`{Factor("k", u)}{Factor("k", -v)} = 0`", $"`sqrt(x) = {u}` or `sqrt(x) = -{v}`, but a root is never negative.", $"`x = {u * u}`" }
            });
            string low = Root(4L * N); var (outside, inside) = Surd(N);
            Questions.Add(least = new Question
            {
                Number = "1.6", Concept = "The smallest total, with the discriminant", Marks = 4, Level = 4, Ask = $"At a certain time there are `T` thousand bacteria in the two dishes together. Then `k + {N}/k = T`, where `k` is a real number. Calculate the smallest possible value of `T`.{(inside == 1 ? "" : " Leave your answer in simplest surd form, or round it to TWO decimal places.")}",
                Reply = Reply.Exact(low, rounded: inside == 1 ? -1 : 2),
                Slips = { new Slip { Code = "found-k", Typed = () => Root(N), Help = "That is the number in one dish at that time. How many are there in both?" }, new Slip { Code = "forgot-the-root", Typed = () => $"{4 * N}", Help = "That is the smallest value of `T^2`." }, new Slip { Code = "used-a-given-total", Typed = () => $"{S}", Help = $"The total is {S} thousand at two times. What happens between these two times?" } },
                Working = () => new[] { $"`k^2 - Tk + {N} = 0`", $"`k` is real, so `Delta = T^2 - 4({N}) >= 0`", $"`T^2 >= {4 * N}`, and `T > 0`", $"`T >= {low}`, so the smallest value is `{low}`{(inside == 1 ? "" : $", which is about {Fixed(2 * Math.Sqrt(N), 2)}")}." },
                Show = Look("The time runs forwards and backwards. The bar first gets shorter, and then longer again. When is it at its shortest?", 0, true), Prove = Look($"After {Num(n / 2.0)} hours the two dishes have the same number of bacteria, and the bar is at its shortest.", n / 2.0)
            });
        }
    }
}
