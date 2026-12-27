using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// Pipes that make music stand in one row. The blue pipes are an arithmetic sequence and the orange ones a geometric sequence, and they take
    /// turns. The learner can sort the row by colour: the pipes walk to their own group and keep their numbers. Question 1.4 is about two other rows,
    /// and 1.5 about a light show, where only the even powers of a number make a square.
    /// </summary>
    public class SoundGarden : MathsProblem
    {
        const string Blue = "1D4ED8", Orange = "C2410C", White = "F8FAFC", Yellow = "FBBF24"; const int Most = 17, Side = 12; const double Wide = 12; double High => Scene.ScreenWide < 480 ? 5 : 7;
        static readonly (int g, int top, int low, int count)[] Plans = { (320, 1, 2, 7), (256, 1, 2, 8), (192, 1, 2, 7), (384, 1, 2, 8), (160, 1, 2, 6), (243, 1, 3, 6), (5, 2, 1, 7), (3, 2, 1, 8), (4, 2, 1, 7) };
        static readonly (int top, int low)[] Ratios = { (1, 2), (1, 3), (2, 3), (3, 4), (1, 4), (3, 5), (2, 5) };
        int x, d, g, blues, oranges, asked, a, step, first, more, two, shift, steps; Fraction r, ratio;     // the row; in 1.4 the first pipe a, the difference step, the first pipes of row A, and how much more; in 1.5 T_n = two^(n + shift)
        LabSlider n, guess; Shape blue, orange, boards, white, yellow, bar; readonly Sign[] lengths = new Sign[Most], numbers = new Sign[Most]; Question next, term, sum, start, lights;
        int mode; bool sorted; double part; string line, built = "";           // mode: 0 the row, 1 the two rows of 1.4, 2 the light show

        public override string Id => "exam-patterns-two-in-one";
        public override string Title => "The sound garden";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "Two kinds of pipes take turns in one row, so two sequences are mixed in one pattern. Take them apart, and work with each one on its own.";
        public override string[] Problem => new[]
        {
            "A school in Mbombela has a sound garden. Metal pipes stand in a row, and every pipe makes its own sound when you hit it. Blue pipes and orange pipes take turns. The first pipe is blue.",
            $"The lengths of the blue pipes, in centimetres, form an arithmetic sequence. The lengths of the orange pipes form a geometric sequence. Together, the lengths form this pattern: `P_n = {Row(Enumerable.Range(1, 6).Select(Text))}`",
            "`x` is the length of the first blue pipe."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 2.2", "NSC November 2023 P1, question 3.2", "NSC May/June 2023 P1, question 2.2" };
        public override string Model => "The sound of a real pipe also depends on how wide it is and how it hangs. The scene shows only the first steps of the light show.";
        public override string[] DataSheet => new[] { "`T_n = a + (n - 1)d`", "`S_n = n/2 [2a + (n - 1)d]`", "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`", "`S_oo = a/(1 - r)`, `-1 < r < 1`" };

        static Fraction Pow(Fraction b, int e) { Fraction v = 1; while (e-- > 0) v *= b; return v; }
        int All => blues + oranges; static bool IsBlue(int i) => i % 2 == 1; Fraction Tone(int j) => g * Pow(r, j - 1);
        string Text(int i) => IsBlue(i) ? Sum((1, "x"), (d * (i / 2), "")) : Tone(i / 2).ToString();
        double Length(int i) => IsBlue(i) ? guess.Value + d * (i / 2) : Tone(i / 2).Value; Fraction OrangeSum => g * (1 - Pow(r, oranges)) / (1 - r); int Extra => d * blues * (blues - 1) / 2; int Whole => blues * x + Extra + (int)OrangeSum.Value;
        int StepSum => step * first * (first - 1) / 2; Fraction Times => 1 / (1 - ratio); long Lights(int i) => (long)Math.Round(Math.Pow(two, i + shift)); bool Square(int i) => (i + shift) % 2 == 0;
        bool Known(int i) => i <= 6 || i <= 8 && next.Closed || term.Closed;

        protected override void Build()
        {
            int top, low; (g, top, low, oranges) = Plans[Random.Next(Plans.Length)]; r = new Fraction(top, low); blues = oranges + Random.Next(3) % 2; asked = 2 * (5 + Random.Next(oranges - 4));
            do { x = 20 + Random.Next(101); d = (4 + Random.Next(12)) * (Random.Next(3) == 0 ? -1 : 1); } while (x + d * (blues - 1) < 12 || x + d * (blues - 1) > 240 || x == 60);
            (top, low) = Ratios[Random.Next(Ratios.Length)]; ratio = new Fraction(top, low); do a = 12 + Random.Next(70); while (a % (low - top) != 0 || a == 60); step = 2 + Random.Next(5); do first = 12 + Random.Next(14); while (first == 22); more = (int)(first * a + StepSum - a * Times).Value;
            two = 2 + Random.Next(2); shift = two == 2 ? new[] { 0, 1, 3 }[Random.Next(3)] : Random.Next(3); steps = two == 2 ? 11 + Random.Next(4) : 8 + Random.Next(3);

            Scene.Room = "AlgebraExamGarden"; blue = Scene.Shape("2563EB"); orange = Scene.Shape("F97316"); bar = Scene.Shape("8A5A33"); boards = Scene.Shape("1E293B"); white = Scene.Shape(White, 1, true); yellow = Scene.Shape(Yellow, 1, true);
            for (int i = 0; i < Most; i++) { lengths[i] = Scene.Label("", 0, 0, 0); lengths[i].Pixels = 13; numbers[i] = Scene.Label("", 0, 0, 0, 0.2, "334155"); numbers[i].Pixels = 12; }
            n = Slider("n", "Pipes that you see", 6, All, 1, 6, "", Rest); guess = Slider("x", "Try a value of `x`", 12, 120, 1, 60, "cm", Rest); guess.Visible = () => !sum.Closed;
            var sort = Button("sort", "", () => { Rest(); sorted = !sorted; Message = sorted ? "Now you see two sequences. The numbers under the pipes are their places in the row." : "The pipes take turns again, as in the garden."; }, true); sort.Text = () => sorted ? "Put the pipes back in one row" : "Sort the pipes by colour";
            Button("back", "Back to the row of question 1.1", Rest).Visible = () => mode > 0; Ask();
            Read("Pipes", () => mode == 0 ? $"{n.Value}" : "–"); Read("`x`", () => mode > 0 ? "–" : sum.Closed ? $"{x} cm" : $"? (now {guess.Value} cm)");
            Formula = () => line ?? $"`P_n = {string.Join(" ; ", Enumerable.Range(1, 4).Select(i => Ink(IsBlue(i) ? InkChange : InkSum, Text(i))))} ; ...`";
            Message = "Every second pipe is orange. Sort the pipes by colour to see the two sequences. You don't know `x` yet, so the blue pipes only have an example length.";
        }
        void Rest() { mode = 0; line = null; }

        protected override void Pose(double dt)
        {
            if (sum.Closed) guess.Value = x; double goal = sorted ? 1 : 0; part = dt <= 0 ? goal : part + Math.Max(-dt / 1.2, Math.Min(dt / 1.2, goal - part)); int many = (int)n.Value;
            Frame(Scene, new V3(0, High / 2 - 0.05, 0), 12.6, High + 0.9, 0, 6, 74, 62); Scene.LowPitch = 0; double px = Scene.Pixel; bool phone = Scene.ScreenWide < 480;
            foreach (var s in lengths) s.Visible = false; foreach (var s in numbers) s.Visible = false; blue.Visible = orange.Visible = bar.Visible = mode < 2; boards.Visible = white.Visible = yellow.Visible = mode == 2;
            void Put(Sign s, string text, double at, double y, double room, string colour) { s.Text = text; s.Colour = colour; s.Visible = s.Wide < room; s.At = new V3(at, y, -0.45); }
            if (mode == 0)
            {
                double slot = Wide / (many + 1), tall = High / Math.Max(150, Enumerable.Range(1, many).Max(Length)); int left = (many + 1) / 2;
                double X(int i) { double mixed = i - 0.5, own = IsBlue(i) ? i / 2 + 0.5 : left + i / 2 - 0.5; return -Wide / 2 + slot * (mixed + (own - mixed) * Smooth(part) + (0.5 + (IsBlue(i) ? -0.5 : 0.5) * Smooth(part))); }
                Stand(Enumerable.Range(1, many).Select(i => (X(i), Length(i) * tall, IsBlue(i))), Math.Min(0.3, slot * 0.3), $"{many} {part:0.000} {guess.Value} {High}");
                for (int i = 1; i <= many; i++) { Put(lengths[i - 1], !Known(i) ? "?" : IsBlue(i) && sum.Closed ? $"{Length(i)}" : $"`{Text(i)}`", X(i), Length(i) * tall + 13 * px, slot - 2 * px, IsBlue(i) ? Blue : Orange); Put(numbers[i - 1], slot > 34 * px ? $"`P_{i}`" : $"{i}", X(i), -13 * px, slot, "334155"); }
            }
            else if (mode == 1)
            {
                // Eight pipes of each row, with an example length for the first one while the learner doesn't know it.
                bool done = start.Closed; double one = done ? a : 60, slot = Wide / 17, tall = High / Math.Max(1.5 * one, one + 7 * step) * 0.86; double X(int i) => -Wide / 2 + slot * (i + (i > 8 ? 0.5 : -0.5)); double Tall(int i) => i <= 8 ? one + step * (i - 1) : one * Math.Pow(ratio.Value, i - 9);
                Stand(Enumerable.Range(1, 16).Select(i => (X(i), Tall(i) * tall, i <= 8)), slot * 0.3, $"two {done} {High}");
                for (int i = 1; i <= 16; i++) { int j = i <= 8 ? i : i - 8; string text = done ? Num(Tall(i), 1) : j == 1 ? "`a`" : j > 2 ? "" : i <= 8 ? $"`a + {step}`" : $"`{ratio} a`"; bool on = done ? !phone || j % 2 == 1 : j <= 2; Put(lengths[i - 1], text, X(i), Tall(i) * tall + (i == 2 && !done ? 30 : i == 10 ? 16 : 13) * px, on ? (phone ? 1.9 : done ? 1 : 1.9) * slot : 0, i <= 8 ? Blue : Orange); }
                Put(numbers[0], phone ? $"row A: {first} pipes" : $"row A: {first} pipes, 8 of them here", X(4) + slot / 2, -15 * px, 9, Blue); Put(numbers[1], phone ? "row B: no last pipe" : "row B: no last pipe, 8 of them here", X(12) + slot / 2, -15 * px, 9, Orange);
            }
            else Show(px);
        }

        /// <summary>The pipes, each with a flat top, and the wooden beam on which they stand.</summary>
        void Stand(IEnumerable<(double x, double high, bool blue)> pipes, double thick, string key)
        {
            if (key == built) return; built = key; var all = pipes.ToArray();
            foreach (bool one in new[] { true, false })
            {
                var points = new List<V3>(); var triangles = new List<int>();
                foreach (var p in all.Where(p => p.blue == one))
                {
                    int b = points.Count; double high = Math.Max(p.high, 0.02); foreach (var (q, y) in new[] { (thick, 0.0), (thick, high), (thick, high), (0.0, high) }) for (int i = 0; i < Side; i++) { double w = 2 * Math.PI * i / Side; points.Add(new V3(p.x + q * Math.Sin(w), y, q * Math.Cos(w))); }
                    foreach (int k in new[] { 0, 2 }) for (int i = 0; i < Side; i++) { int u = b + k * Side + i, v = b + k * Side + (i + 1) % Side; triangles.AddRange(new[] { u, v, v + Side, u, v + Side, u + Side }); }
                }
                (one ? blue : orange).Set(points, triangles);
            }
            bar.Boxes(new[] { (new V3(-Wide / 2 - 0.1, -0.12, -0.36), new V3(Wide / 2 + 0.1, 0.03, 0.36)) });
        }

        /// <summary>The first steps of the light show: a board for each step, a square where that is possible. All the lights have the same distance.</summary>
        void Show(double px)
        {
            bool phone = Scene.ScreenWide < 480; int most = phone ? two == 2 ? 70 : 100 : two == 2 ? 130 : 250, many = Math.Max(two == 2 ? 4 : 3, Enumerable.Range(1, steps).TakeWhile(i => Lights(i) <= most).Count()); int Across(int i) => (int)Math.Round(Math.Pow(two, (i + shift) / 2)); int Up(int i) => (int)(Lights(i) / Across(i));
            double cell = (High - 0.5) / Up(many), gap = phone ? 0.15 : 0.35, least = 34 * px; double Slot(int i) => Math.Max(least, (Across(i) + 0.6) * cell); while (Enumerable.Range(1, many).Sum(i => Slot(i) + gap) > Wide && cell > 0.02) cell *= 0.96;
            double at = -Enumerable.Range(1, many).Sum(i => Slot(i) + gap) / 2; var back = new List<(V3, V3)>(); var even = new List<(V3, V3)>(); var odd = new List<(V3, V3)>(); string key = FormattableString.Invariant($"lights {cell:0.0000} {lights.Closed}"); bool fresh = key != built; built = key;
            for (int i = 1; i <= many; i++)
            {
                double w = (Across(i) + 0.6) * cell, h = (Up(i) + 0.6) * cell, middle = at + (Slot(i) + gap) / 2, left = middle - w / 2; at += Slot(i) + gap; back.Add((new V3(left, 0.02, 0), new V3(left + w, 0.02 + h, 0.12)));
                for (int c = 0; c < Across(i); c++) for (int k = 0; k < Up(i); k++) { var p = new V3(left + (c + 0.8) * cell, 0.02 + (k + 0.8) * cell, 0); (Square(i) || !lights.Closed ? even : odd).Add((p + new V3(-0.32 * cell, -0.32 * cell, -0.05), p + new V3(0.32 * cell, 0.32 * cell, 0))); }
                var tag = lengths[i - 1]; tag.Text = $"{Num(Lights(i))}"; tag.Colour = "0F172A"; tag.Visible = true; tag.At = new V3(middle, h + 15 * px, -0.1); var foot = numbers[i - 1]; foot.Text = $"`T_{i}`"; foot.Colour = "334155"; foot.Visible = true; foot.At = new V3(middle, -13 * px, -0.1);
            }
            if (fresh) { boards.Boxes(back); white.Boxes(even); yellow.Boxes(odd); }
        }

        Action Look(string say, int view, int pipes, bool apart, string formula = null) => () => { mode = view; if (view == 0) { n.Value = Math.Min(pipes, All); sorted = apart; } line = formula; built = ""; Message = say; };

        void Ask()
        {
            int place = asked / 2; Fraction tone = Tone(place), last = Tone(4); string seven = Text(7), G = OrangeSum.ToString();
            Questions.Add(next = new Question
            {
                Number = "1.1", Concept = "The next two terms of a mixed pattern", Marks = 2, Level = 1, Ask = "Write down the next TWO terms of the pattern. Type `;` between them.", Reply = new PatternsPair(seven, last.ToString()),
                Slips = { new Slip { Code = "wrong-order", Typed = () => $"{last} ; {seven}", Help = "The two terms are right, but look at their order. Which colour is pipe 7?" } },
                Working = () => new[] { $"Pipe 7 is blue. The blue pipes have `d = {d}`: `{Text(5)} {(d < 0 ? "-" : "+")} {Math.Abs(d)} = {seven}`", $"Pipe 8 is orange. The orange pipes have `r = {r}`: `{Tone(3)} * {r} = {last}`" },
                Show = Look("Look only at the blue pipes: 1, 3 and 5. What is the rule? Then look only at the orange pipes: 2, 4 and 6.", 0, 6, true), Prove = Look("Pipe 7 is the next blue pipe, and pipe 8 is the next orange pipe.", 0, 8, false)
            });
            Questions.Add(term = new Question
            {
                Number = "1.2", Concept = "A term with a large position", Marks = 3, Level = 2, Unit = "cm", Ask = $"Calculate the value of `P_{asked}`.", Reply = PatternsParts.Whole(() => tone.ToString(), "a length"),
                Slips = { new Slip { Code = "position-in-the-row", Typed = () => (g * Pow(r, asked - 1)).ToString(), Help = $"You used `n = {asked}`. But only half of these pipes are orange. Which orange pipe is it?" }, new Slip { Code = "n-not-n-minus-1", Typed = () => (tone * r).ToString(), Help = "Use the power `n - 1`, and not `n`." } },
                Working = () => new[] { $"`P_{asked}` is orange, because {asked} is even. It is orange pipe number `{asked}/2 = {place}`, so `n = {place}`.", $"`a = {g}` and `r = {r}`", $"`T_{place} = {g}{(r.IsWhole ? $" * {r}" : $"({r})")}^{place - 1} = {tone}`" },
                Show = Look($"Now the orange pipes stand together. `P_2` is orange pipe 1, and `P_4` is orange pipe 2. Which orange pipe is `P_{asked}`?", 0, All, true), Prove = Look($"`P_{asked}` is orange pipe number {place}. Its length is {tone} cm.", 0, asked, true, $"`P_{asked} = {Ink(InkSum, tone)}`")
            });
            Fraction Find(Fraction blueCount, Fraction added) => (Whole - added) / blueCount; Fraction every = All;
            Questions.Add(sum = new Question
            {
                Number = "1.3", Concept = "An unknown from the sum of a mixed pattern", Marks = 6, Level = 3, Ask = $"There are {All} pipes in the garden. All their lengths together are {Num(Whole)} cm, so `sum_(n=1)^({All}) P_n = {Num(Whole)}`. Calculate the value of `x`.", Reply = PatternsParts.Whole(x, "x = …"),
                Slips = { new Slip { Code = "every-pipe-in-both", Typed = () => Find(every, d * All * (All - 1) / 2 + g * (1 - Pow(r, All)) / (1 - r)).ToString(), Help = $"You used {All} terms in both sums. How many of the {All} pipes are blue, and how many are orange?" }, new Slip { Code = "orange-left-out", Typed = () => Find(blues, Extra).ToString(), Help = "The orange pipes are in the total too." }, new Slip { Code = "difference-left-out", Typed = () => Find(blues, OrangeSum).ToString(), Help = "The blue pipes don't all have the length `x`. What about `d`?" } },
                Working = () => new[] { $"{blues} blue pipes and {oranges} orange pipes", $"Blue: `S_{blues} = {blues}/2 [2x + ({blues} - 1)({d})] = {Exact.Sum((blues, "x"), (Extra, ""))}`", $"Orange: `S_{oranges} = ({g}({(r.IsWhole ? $"{r}" : $"({r})")}^{oranges} - 1))/({r} - 1) = {G}`", $"`{Exact.Sum((blues, "x"), (Extra, ""))} + {G} = {Num(Whole)}`", $"`{blues}x = {Num(Whole - Extra - (int)OrangeSum.Value)}`, so `x = {x}`" },
                Show = Look("Here are all the pipes, sorted by colour. Count each group. Then write a sum for the blue pipes and a sum for the orange pipes.", 0, All, true, $"blue pipes + orange pipes = `{Num(Whole)}`"), Prove = Look($"With `x = {x}`, the blue pipes together are {Num(blues * x + Extra)} cm, and the orange pipes are {G} cm.", 0, All, true, $"`{Ink(InkChange, Num(blues * x + Extra))} + {Ink(InkSum, G)} = {Num(Whole)}`")
            });
            if (blues != oranges) sum.Slips.Add(new Slip { Code = "counts-swapped", Typed = () => ((Whole - g * (1 - Pow(r, blues)) / (1 - r) - d * oranges * (oranges - 1) / 2) / oranges).ToString(), Help = "The first pipe and the last pipe are blue. So which colour has one more pipe?" });
            Fraction From(Fraction added) => (more - added) / (first - Times); string left = $"{first}a + {Num(StepSum)}", right = $"{(Times.IsWhole ? $"{Times}a" : $"{Times} a")}";
            Questions.Add(start = new Question
            {
                Number = "1.4", Concept = "Two sequences with the same first term", Marks = 5, Level = 3, Ask = $"The school plans two new rows. The first pipe of row A and the first pipe of row B have the same length, `a` cm. The lengths in row A form an arithmetic sequence with `d = {step}`. The lengths in row B form a geometric sequence with `r = {ratio}`, and row B has no last pipe. The sum of the first {first} lengths in row A is {Num(more)} cm more than the sum to infinity of row B. Calculate the value of `a`.", Reply = PatternsParts.Whole(a, "a = …"),
                Slips = { new Slip { Code = "half-left-out", Typed = () => From(2 * StepSum).ToString(), Help = $"Look at your sum for row A again. Did you multiply by `{first}/2`, and not by {first}?" }, new Slip { Code = "n-not-n-minus-1", Typed = () => From(new Fraction(step * first * first, 2)).ToString(), Help = "Use `(n - 1)d` in the sum for row A, and not `nd`." }, new Slip { Code = "difference-left-out", Typed = () => ((StepSum) / (Times - first)).ToString(), Help = $"The two sums are not equal. Row A has {Num(more)} cm more." } },
                Working = () => new[] { $"Row A: `S_{first} = {first}/2 [2a + ({first} - 1)({step})] = {left}`", $"Row B: `S_oo = a/(1 - {ratio}) = {right}`", $"`{left} = {right} + {Num(more)}`", $"`{first - Times} a = {Num(more - StepSum)}`".Replace($"{first - Times} a", (first - Times).IsWhole ? $"{first - Times}a" : $"{first - Times} a"), $"`a = {a}`" },
                Show = Look("These are the first pipes of the two rows. The first pipe has only an example length here. Write each sum with `a` in it. Which sum is larger, and by how much?", 1, 0, false, $"`{Ink(InkChange, $"S_{first}")} - {Ink(InkSum, "S_oo")} = {Num(more)}`"), Prove = Look($"With `a = {a}`, row A has a sum of {Num(first * a + StepSum)} cm, and row B comes as close to {Num((a * Times).Value)} cm as you like.", 1, 0, false, $"`{Ink(InkChange, Num(first * a + StepSum))} - {Ink(InkSum, Num((a * Times).Value))} = {Num(more)}`")
            });
            int four = two * two, begin = Square(1) ? 2 : 1, times = (steps - begin) / 2 + 1; long From2(int from, int count, int q) { long v = 0, t = Lights(from); for (int i = 0; i < count; i++) { v += t; t *= q; } return v; } long some = From2(begin, times, four), all = From2(1, steps, two);
            Questions.Add(lights = new Question
            {
                Number = "1.5", Concept = "The terms that are not powers of another number", Marks = 4, Level = 4, Ask = $"In the evening, the garden has a light show. In step `n`, `T_n = {two}^({Poly("n", 1, shift)})` lights go on. When this number is a power of {four}, the lights form a square, and they are white. In all the other steps, the lights are yellow. The show has {steps} steps. Calculate the sum of the terms that are NOT powers of {four}.", Reply = PatternsParts.Whole(some, "the number of yellow lights"),
                Slips = { new Slip { Code = "the-powers", Typed = () => (all - some).ToString(), Help = $"That is the sum of the terms that are powers of {four}: the white lights." }, new Slip { Code = "all-the-terms", Typed = () => all.ToString(), Help = "That is the sum of all the terms. Which of them are white?" }, new Slip { Code = "ratio-not-squared", Typed = () => From2(begin, times, two).ToString(), Help = $"The yellow terms are {Lights(begin)}, {Num(Lights(begin + 2))}, ... By what do you multiply each time?" } },
                Working = () => new[] { $"The terms are `{string.Join(" ; ", Enumerable.Range(1, 5).Select(i => Num(Lights(i))))} ; ...` Every second term is a power of {four}.", $"The other terms are `{string.Join(" + ", Enumerable.Range(0, 3).Select(i => Num(Lights(begin + 2 * i))))} + ... + {Num(Lights(begin + 2 * (times - 1)))}`, so `a = {Lights(begin)}` and `r = {four}`.", $"There are {times} of these terms.", $"`S_{times} = ({Lights(begin)}({four}^{times} - 1))/({four} - 1) = {Num(some)}`" },
                Show = Look($"These are the first steps of the show. Which boards are squares? What do you see when you go from one step to the next?", 2, 0, false, $"`T_n = {two}^({Poly("n", 1, shift)})`"), Prove = Look($"The white boards are squares: their numbers are powers of {four}. From one yellow board to the next, you multiply by {four}.", 2, 0, false, $"`S_{times} = ({Lights(begin)}({four}^{times} - 1))/({four} - 1) = {Ink(InkSum, Num(some))}`")
            });
        }
    }

    /// <summary>Two terms with ; between them. The first one may have a letter. One right term earns half.</summary>
    class PatternsPair : Reply
    {
        readonly Reply one, two;
        public PatternsPair(string first, string second) { right = () => $"{first} ; {second}"; one = Expression(first); two = Exact(second); Hint = "… ; …"; Keys = new[] { "x", ";", "/", "(", ")", "−" }; }
        protected override Verdict Compare(string typed, string right)
        {
            var part = Parts(typed, @";|\band\b"); if (part.Length != 2) return Verdict.Unread("Type two terms with ; between them.");
            if (right != Model) { var other = Parts(right, ";"); return one.Same(part[0], other[0]) && one.Same(part[1], other[1]); }
            var a = one.Judge(part[0]); if (a.Is == Judged.Unread) return a; var b = two.Judge(part[1]); if (b.Is == Judged.Unread) return part[1].IndexOf('x') >= 0 ? Verdict.Wrong() : b;
            bool p = a.Is == Judged.Right, q = b.Is == Judged.Right; if (p && q) return Verdict.Right();
            return p ? Verdict.Wrong("orange-term", "The first term is right. Look again at the orange pipes: by what do you multiply each time?", 0.5) : q ? Verdict.Wrong("blue-term", "The second term is right. Look again at the blue pipes: what do you add each time?", 0.5) : Verdict.Wrong();
        }
    }
}
