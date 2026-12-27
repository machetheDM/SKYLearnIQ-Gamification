using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// Shoe boxes on shelves in a storeroom. Shelf p holds dp + q boxes, and shelf 1 is at the top, so the rows from one shelf to another are a
    /// sum in sigma notation: its lower and upper value are the first and the last row. For the last question the wall shows a bar for each day.
    /// </summary>
    public class SigmaShelves : MathsProblem
    {
        const string Card = "D9A86C", Chosen = "2563EB", Extra = "F59E0B", Plank = "6B5440", Bars = "7C3AED"; const double Left = -7.1, Low = 0.45, High = 8.1, Wide = 12.1;
        int d, q, shelves, wet, one, two, more;                 // shelf p holds dp + q; the first wet shelf; the shelves of 1.1; the shelves in 1.4
        int c, r, shift, days;                                  // on day p, c * r^(p + shift) people see the advert
        LabSlider from, to; Shape plain, blue, gold, planks, bars; readonly Sign[] tags = new Sign[2], day = new Sign[5]; Question broken, grown; string built = "", line; int mode, shown;       // mode: 0 a sum, 1 two shelves, 2 two shelves with their difference, 3 the new shelves, 4 the days

        public override string Id => "exam-patterns-sigma-shelves";
        public override string Title => "Shoe boxes in the storeroom";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "Every shelf in a storeroom holds more boxes than the shelf above it. Use sigma notation for the boxes on some of the shelves, and find an unknown lower or upper value.";
        public override string[] Problem => new[]
        {
            $"Ayanda has a shoe shop in Gqeberha. In the storeroom, the shoe boxes stand on {shelves} shelves. Shelf 1 is at the top, and shelf {shelves} is at the bottom.",
            $"Shelf `p` holds `{Term}` boxes. So all the shelves together hold `{Sigma("1", $"{shelves}")}` boxes."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 2.2", "NSC November 2024 P1, question 2.1", "NSC May/June 2024 P1, question 2.2", "NSC November 2023 P1, question 3.1" };
        public override string Model => "Real shelves are all equally long, and a shop keeps boxes of different sizes. An advert can't grow in the same way for many days, because in the end everyone has seen it.";
        public override string[] DataSheet => new[] { "`T_n = a + (n - 1)d`", "`S_n = n/2 [2a + (n - 1)d]`", "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`" };

        int T(int p) => d * p + q; int S(int p) => p * (T(1) + T(p)) / 2; string Term => Poly("p", d, q); int Wet => S(shelves) - S(wet - 1); int All => S(more);
        string Sigma(string low, string high) => $"sum_(p={low})^({high}) ({Term})"; int Rows => mode == 3 || grown.Closed ? more : shelves;
        long People(int p) { long v = c; for (int i = 0; i < p + shift; i++) v *= r; return v; } long Seen(int p) => Enumerable.Range(1, p).Sum(i => People(i)); string Advert => $"{c} * {r}^{(shift == 0 ? "p" : $"(p+{shift})")}";

        protected override void Build()
        {
            do { d = 2 + Random.Next(2); q = Random.Next(-1, 6); shelves = 14 + Random.Next(5); more = shelves + 4 + Random.Next(4); } while (q == 0 || d + q < 2 || T(shelves) > 56 || T(more) > 70);
            wet = 6 + Random.Next(shelves - 10); one = 4 + Random.Next(4); two = one + 5 + Random.Next(Math.Min(4, shelves - one - 4));
            (c, r, shift) = new[] { (3, 2, 1), (5, 2, 1), (7, 2, 1), (2, 3, 0), (4, 3, 0), (2, 3, 1) }[Random.Next(6)]; days = r == 2 ? 8 + Random.Next(4) : 6 + Random.Next(3);

            Scene.Room = "PatternsExamStoreroom"; plain = Scene.Shape(Card); blue = Scene.Shape(Chosen); gold = Scene.Shape(Extra); planks = Scene.Shape(Plank); bars = Scene.Shape(Bars);
            for (int i = 0; i < 2; i++) { tags[i] = Scene.Label("", 0, 0, 0); tags[i].Pixels = 14; } for (int i = 0; i < 5; i++) { day[i] = Scene.Label("", 0, 0, 0); day[i].Pixels = 13; }
            from = Slider("from", "First blue shelf", 1, shelves, 1, 3, "", () => { Rest(); if (to.Value < from.Value) to.Value = from.Value; }); to = Slider("to", "Last blue shelf", 1, shelves, 1, 7, "", () => { Rest(); if (from.Value > to.Value) from.Value = to.Value; }); Ask();
            Read("Blue shelves", () => mode == 0 ? $"{to.Value - from.Value + 1}" : "–"); Read("Boxes on shelf `p`", () => $"`{Term}`"); ReadAfter(broken, "Blue boxes", () => mode == 0 ? $"{S((int)to.Value) - S((int)from.Value - 1)}" : "–");
            Formula = () => line ?? $"`{Sigma(Ink(InkChange, from.Value), Ink(InkCount, to.Value))}{(broken.Closed ? $" = {Ink(InkSum, S((int)to.Value) - S((int)from.Value - 1))}" : "")}`";
            Message = "Choose the first and the last blue shelf. The sum below the shelves adds the boxes on all the blue shelves.";
        }
        void Rest() { mode = 0; line = null; }

        protected override void Pose(double dt)
        {
            int rows = Rows; from.Max = to.Max = grown.Closed ? more : shelves; double high = (High - Low) / rows, box = Wide / T(rows), px = Scene.Pixel; bool wall = mode < 4;
            Frame(Scene, new V3(-0.15, 4.35, 0), 15.3, 8.7, 0, 3, 70, 62); Scene.LowPitch = 1; Scene.HighPitch = 60; planks.Visible = plain.Visible = blue.Visible = gold.Visible = wall; bars.Visible = !wall;
            string key = $"{rows} {mode} {from.Value} {to.Value} {shown}"; if (key != built) { built = key; if (wall) Lay(rows, high, box); else Days(); }
            double Y(int p) => High - (p - 0.5) * high; void Tag(int i, int p, string text) { var t = tags[i]; t.Text = text; t.At = new V3(Left + T(p) * box + 8 * px + t.Wide / 2, Y(p), -0.75); }
            int lo = mode == 0 ? (int)from.Value : mode == 3 ? shelves : one, hi = mode == 0 ? (int)to.Value : two; tags[0].Visible = wall; tags[1].Visible = wall && mode != 3 && hi != lo; string say = mode == 2 ? "boxes" : "shelf";
            Tag(0, lo, mode == 2 ? $"`T_{one} = {T(one)}`" : $"shelf {lo}"); Tag(1, hi, mode == 2 ? $"`T_{two} = {T(two)}`" : $"shelf {hi}");
            // Two names that are close together move apart.
            if (tags[1].Visible) { double gap = Y(lo) - Y(hi), need = 23 * px; if (gap < need) { tags[0].At += V3.Up * ((need - gap) / 2); tags[1].At -= V3.Up * ((need - gap) / 2); } }
            for (int i = 0; i < 5; i++) { int p = shown <= 5 ? i + 1 : i == 0 ? 1 : i == 1 ? shown : 0; day[i].Visible = !wall && p >= 1 && p <= shown; if (!day[i].Visible) continue; day[i].Text = shown <= 5 && Scene.ScreenWide < 480 ? $"{p}" : $"day {p}"; day[i].At = new V3(BarAt(p), Low + 7.4 * People(p) / People(shown) + 13 * px, -0.6); }
        }
        double BarAt(int p) => -6.4 + 12.8 * (p - 0.5) / shown;
        void Days() { double w = 12.8 / shown * 0.36; bars.Boxes(Enumerable.Range(1, shown).Select(p => (new V3(BarAt(p) - w, Low, -0.5), new V3(BarAt(p) + w, Low + 7.4 * People(p) / People(shown), 0)))); }
        /// <summary>The shelves with their boxes. Rows go down from the top, and every row starts on the left.</summary>
        void Lay(int rows, double high, double box)
        {
            var groups = new[] { new List<(V3, V3)>(), new List<(V3, V3)>(), new List<(V3, V3)>() }; var wood = new List<(V3, V3)>(); double e = 0.06 * box;
            for (int p = 1; p <= rows; p++)
            {
                double y = High - p * high; wood.Add((new V3(Left - 0.12, y - 0.03, -0.66), new V3(Left + T(p) * box + 0.08, y + 0.03, 0.3)));
                bool on = mode == 0 ? p >= from.Value && p <= to.Value : mode == 3 ? p > shelves : p == one || p == two;
                for (int i = 0; i < T(p); i++) groups[mode == 2 && p == two && i >= T(one) ? 2 : on ? 1 : 0].Add((new V3(Left + i * box + e, y + 0.03, -0.6), new V3(Left + (i + 1) * box - e, y + high * 0.84, 0.1)));
            }
            wood.Add((new V3(Left - 0.24, 0, -0.66), new V3(Left - 0.12, High + 0.1, 0.3))); planks.Boxes(wood); plain.Boxes(groups[0]); blue.Boxes(groups[1]); gold.Boxes(groups[2]);
        }

        Action Look(string say, int first, int last, string formula = null) => () => { Rest(); from.Max = to.Max = grown.Closed ? more : shelves; from.Value = first; to.Value = last; line = formula; Message = say; };
        Action View(string say, int view, string formula, int bars = 0) => () => { mode = view; line = formula; shown = bars; Message = say; };

        void Ask()
        {
            int a = T(1), all = S(shelves), above = S(wet - 1), example = wet > 9 ? wet - 4 : wet + 3;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The difference between two terms", Marks = 2, Level = 1, Ask = $"Calculate how many more boxes there are on shelf {two} than on shelf {one}.", Reply = Whole(T(two) - T(one)),
                Slips = { new Slip { Code = "difference-of-positions", Typed = () => (two - one).ToString(), Help = $"That is the number of steps from shelf {one} to shelf {two}. How many boxes are added at each step?" }, new Slip { Code = "one-term-only", Typed = () => T(two).ToString(), Help = $"That is the number of boxes on shelf {two}. Compare it with shelf {one}." } },
                Working = () => new[] { $"`T_{two} = {Poly($"({two})", d, q)} = {T(two)}` and `T_{one} = {Poly($"({one})", d, q)} = {T(one)}`", $"`T_{two} - T_{one} = {T(two) - T(one)}`", $"Or: {two - one} steps of `d = {d}`, so `{two - one} * {d} = {T(two) - T(one)}`" },
                Show = View($"Shelf {one} and shelf {two} are blue. How many boxes does each of them hold? Use `{Term}`.", 1, $"`T_p = {Term}`"), Prove = View($"The orange boxes are the difference: {T(two) - T(one)} boxes.", 2, $"`{T(two)} - {T(one)} = {Ink(InkSum, T(two) - T(one))}`")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The value of a sum in sigma notation", Marks = 3, Level = 2, Ask = $"Calculate `{Sigma("1", $"{shelves}")}`, the number of boxes on all {shelves} shelves.", Reply = Whole(all),
                Slips = { new Slip { Code = "constant-added-once", Typed = () => (all - (shelves - 1) * q).ToString(), Help = $"You added the `{q}` only once. It belongs to every shelf." }, new Slip { Code = "last-term-only", Typed = () => T(shelves).ToString(), Help = $"That is the number of boxes on shelf {shelves} only. The sign `sum` adds the boxes on all the shelves." }, new Slip { Code = "forgot-half", Typed = () => (2 * all).ToString(), Help = "The formula starts with `n/2`. What did you do with the 2?" } },
                Working = () => new[] { $"`a = {a}`, `d = {d}` and `n = {shelves}`", $"`S_{shelves} = {shelves}/2 [2({a}) + ({shelves} - 1)({d})]`", $"`S_{shelves} = {all}`" },
                Show = Look("All the rows are blue now, from shelf 1 to the last shelf. Is this an arithmetic or a geometric series? What are its first term and its number of terms?", 1, shelves), Prove = Look($"All the blue rows together are {all} boxes.", 1, shelves, $"`{Sigma("1", $"{shelves}")} = {Ink(InkSum, all)}`")
            });
            int kb = 2 * a - 3 * d, kc = -(2 * a - 2 * d) - 2 * above; var other = new Fraction(kc, d * wet);
            Questions.Add(broken = new Question
            {
                Number = "1.3", Concept = "An unknown lower value", Marks = 5, Level = 3, Ask = $"A water pipe breaks. All the boxes from shelf `k` down to shelf {shelves} get wet. This is a total of {Wet} boxes, so `{Sigma("k", $"{shelves}")} = {Wet}`. Calculate the value of `k`.", Reply = Whole(wet, "k = …"),
                Slips = { new Slip { Code = "last-dry-shelf", Typed = () => (wet - 1).ToString(), Help = "That is the number of dry shelves. Which shelf is the first wet one?" }, new Slip { Code = "number-of-wet-shelves", Typed = () => (shelves - wet + 1).ToString(), Help = "That is how many shelves are wet. The question asks for the number of the first wet shelf." }, new Slip { Code = "negative-root", Typed = () => other.ToString(), Help = "That is a root of the equation. But can it be the number of a shelf?" } },
                Working = () => new[] { $"The dry boxes are on shelves 1 to `k - 1`: `{Sigma("1", "k-1")} = {all} - {Wet} = {above}`", $"`(k-1)/2 [2({a}) + (k - 1 - 1)({d})] = {above}`", $"`(k - 1)({Poly("k", d, 2 * a - 2 * d)}) = {2 * above}`", $"`{Poly("k", d, kb, kc)} = 0`", $"`k = {wet}` or `k = {other}`", $"`k` is the number of a shelf, so `k = {wet}`." },
                Show = Look($"This is only an example, with `k = {example}`. The wet boxes are blue, and the dry boxes are brown. You know all the boxes and the wet boxes. So what do you know about the dry shelves, from shelf 1 to shelf `k - 1`?", example, shelves, $"`{Sigma("k", $"{shelves}")} = {Wet}`"), Prove = Look($"With `k = {wet}`, there are {Wet} blue boxes. The other {above} boxes are on the {wet - 1} dry shelves.", wet, shelves)
            });
            int added = All - all;
            Questions.Add(grown = new Question
            {
                Number = "1.4", Concept = "Added terms in sigma notation", Marks = 4, Level = 3, Ask = $"Ayanda buys new boxes in the place of the wet ones. She also builds more shelves below shelf {shelves}, and the pattern goes on. Now there are {more} shelves with {All} boxes in all. Write an equation in sigma notation for the sum of the boxes on the new shelves only. Choose each part of the equation.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part of the equation", "Write" }, Rows = new[] { "below the `sum` sign | [0]", "above the `sum` sign | [1]", "behind the `sum` sign | [2]", "value of the sum | [3]" },
                    All = new[]
                    {
                        new Gap($"`p = {shelves + 1}`", $"`p = {shelves}`", "`p = 1`") { Help = $"The sum starts with the first new shelf. Shelf {shelves} is an old one." }, new Gap($"`{more}`", $"`{more - shelves}`", $"`{shelves}`") { Help = "Above the sign is the number of the last shelf, and not how many shelves are new." },
                        new Gap($"`({Term})`", $"`({Poly("p", d, T(shelves))})`", $"`({Poly("p", T(shelves + 1), d)})`") { Help = $"Put `p = {shelves + 1}` into your term. Do you get the {T(shelves + 1)} boxes of shelf {shelves + 1}?" }, new Gap($"`= {added}`", $"`= {All}`", $"`= {All - S(shelves - 1)}`", $"`= {All - S(shelves + 1)}`") { Help = $"{All} is the number of boxes on all the shelves. Subtract the boxes on the {shelves} old shelves." }
                    }
                },
                Why = $"The equation is `{Sigma($"{shelves + 1}", $"{more}")} = {All} - {all} = {added}`. The shelves keep their numbers, so the general term stays the same, and only the lower and upper values change.",
                Show = View($"The new shelves are blue. The last old shelf is shelf {shelves}. Which numbers do the first and the last new shelf have?", 3, $"`{Sigma("1", $"{more}")} = {All}`"), Prove = Look($"The new shelves have numbers {shelves + 1} to {more}, and they hold {added} boxes.", shelves + 1, more)
            });
            long total = Seen(days), first = People(1);
            Question last; Questions.Add(last = new Question
            {
                Number = "1.5", Concept = "An unknown upper value", Marks = 4, Level = 3, Ask = $"Ayanda puts an advert for the shop on the internet. On day `p`, `{Advert}` new people see it. After `k` days, {total} people have seen it, so `sum_(p=1)^(k) {Advert} = {total}`. Calculate the value of `k`.", Reply = Whole(days, "k = …"),
                Slips = { new Slip { Code = "one-too-few", Typed = () => (days - 1).ToString(), Help = $"Test your answer: calculate the sum for {days - 1} days. Is it {total}?" } },
                Working = () => new[] { $"The series is geometric, with `a = {c} * {r}^{1 + shift} = {first}` and `r = {r}`.", $"`({first}({r}^k - 1))/({r} - 1) = {total}`", $"`{r}^k - 1 = {total * (r - 1) / first}`, so `{r}^k = {total * (r - 1) / first + 1}`", $"`{r}^k = {r}^{days}`, so `k = {days}`. You may use a logarithm: `k = log_{r} {total * (r - 1) / first + 1}`" },
                Show = View("Each bar shows the new people of one day. These are only the first days. By which number do you multiply to get from one bar to the next? What kind of series is this?", 4, $"`T_p = {Advert}`", 4), Prove = View($"All the bars from day 1 to day {days} together are {total} people.", 4, $"`sum_(p=1)^({days}) {Advert} = {Ink(InkSum, total)}`", days)
            });
            if (shift == 1) last.Slips.Add(new Slip { Code = "gave-the-power", Typed = () => (days + 1).ToString(), Help = $"That is the power of {r} on the last day. Which day has this power?" });
        }
    }
}
