using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A race in a stadium. Blocks lie in a line, g metres from a box and then s metres apart, and a runner fetches them one by one.
    /// For block n she runs T_n = 2g + 2s(n - 1) metres. The path of each run stays on the grass behind the line, one row for each
    /// block, so that the rows together are the series. Only the first blocks are shown until question 1.2 gives their number.
    /// </summary>
    public class BlockRace : MathsProblem
    {
        const string Out = "1D4ED8", Back = "93C5FD", OutTwo = "B91C1C", BackTwo = "FCA5A5", Wood = "E9B872"; const int Few = 8; const double Left = -6.6, Long = 13.4;
        int g, s, count, some, change, fair;                    // the line, the number of blocks, and the answers or numbers of 1.5, 1.6 and 1.7
        LabSlider n; Shape blocks, held, inBox; readonly Shape[] ways = new Shape[4]; Prop box; readonly Prop[] runners = new Prop[2]; readonly Sign[] runs = new Sign[Few], who = new Sign[2]; Sign near, step;
        double going; bool running, sums; int split; string line, built = ""; Question general, last;

        public override string Id => "exam-patterns-stadium-block";
        public override string Title => "The block race in the stadium";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "A runner fetches blocks one by one, and each block is further away than the one before it. Work with an arithmetic sequence and with the sum of its terms.";
        public override string[] Problem => new[]
        {
            $"It is sports day in a stadium in Bloemfontein. Wooden blocks lie on the grass in a straight line that starts at a box. The first block is {g} m from the box. Each next block is {s} m further away.",
            "Lerato fetches the blocks one by one. She runs from the box to a block, picks it up, runs back and puts it into the box. Then she runs to the next block. She stops when all the blocks are in the box.",
            $"The distances that she runs, in metres, are `{Row(T(1), T(2), T(3))}` They form an arithmetic sequence. `T_n` is the distance that she runs for block `n`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 2.1", "NSC May/June 2025 P1, question 2.1", "NSC November 2023 P1, question 2.1", "NSC May/June 2022 P1, question 2.1" };
        public override string Model => "The runners, the blocks and the box are drawn much larger than they are. A real runner needs a little more distance to turn around.";
        public override string[] DataSheet => new[] { "`T_n = a + (n - 1)d`", "`S_n = n/2 [2a + (n - 1)d]`", "`S_n = n/2 (a + l)`, where `l` is the last term" };

        int Far(int i) => g + s * (i - 1); int T(int i) => 2 * Far(i); int S(int i) => i * (T(1) + T(i)) / 2;
        string Rule => Poly("n", 2 * s, 2 * g - 2 * s); string SumRule => Poly("n", s, 2 * g - s, 0);
        int Seen => last.Closed ? count : Few;
        /// <summary>The smallest number of blocks for the first runner, so that she runs at least as far as the second one.</summary>
        int Fair(int all) { int m = 1; while (2 * S(m) < S(all)) m++; return m; }

        protected override void Build()
        {
            g = 3 + Random.Next(6); do s = 2 + Random.Next(2); while (s == g); count = 14 + Random.Next(7); fair = Fair(count); change = 5 + Random.Next(3); do some = 8 + Random.Next(count - 10); while (some == fair);
            Scene.Room = "PatternsExamField"; for (int i = 0; i < 4; i++) ways[i] = Scene.Shape(new[] { Out, Back, OutTwo, BackTwo }[i]);
            blocks = Scene.Shape(Wood); held = Scene.Shape(Wood).Boxes(new[] { (new V3(-0.17, 0, -0.17), new V3(0.17, 0.34, 0.17)) }); inBox = Scene.Shape(Wood); box = Scene.Add("PatternsCrate", Left, 0, 0); box.Scale = 1.05;
            for (int i = 0; i < 2; i++) { runners[i] = Scene.Add("StatisticsRunner"); runners[i].Scale = 0.52; runners[i]["Shirt"].Colour = i == 0 ? Out : OutTwo; who[i] = Scene.Label("", 0, 0, 0, 0.2, i == 0 ? Out : OutTwo); who[i].Pixels = 14; }
            for (int i = 0; i < Few; i++) { runs[i] = Scene.Label("", 0, 0, 0); runs[i].Pixels = 12; }
            near = Scene.Label($"{g} m", 0, 0, 0); step = Scene.Label($"+{s} m", 0, 0, 0); near.Pixels = step.Pixels = 13;
            n = Slider("n", "Blocks in the box, `n`", 0, Few, 1, 0, "", Reset);
            Button("fetch", "Fetch the next block", () => { Reset(); running = true; going = 0; }, true).Enabled = () => !running && n.Value < Seen; Ask();
            Read("Blocks in the box", () => $"{n.Value}"); Read("Last run", () => n.Value < 1 ? "–" : $"`T_{n.Value} = {T((int)n.Value)}` m");
            ReadAfter(Questions[Questions.Count - 1], "All the runs", () => n.Value < 1 ? "–" : $"`S_{n.Value} = {S((int)n.Value)}` m");
            Formula = () => { int i = Math.Max(1, (int)n.Value); return line ?? $"`T_{i} = 2 * {Far(i)} = {Ink(InkSum, T(i))}`"; };
            Message = "Let Lerato fetch a few blocks. The dark line is her way to the block, and the light line is her way back.";
        }
        void Reset() { running = false; split = 0; line = null; sums = false; }

        protected override void Pose(double dt)
        {
            int seen = Seen; n.Max = seen; int done = (int)n.Value; double m = Long / Far(seen), row = 8.0 / seen; double X(int i) => Left + Far(i) * m;
            if (running) { going += dt / (1.6 + 1.2 * Far(done + 1) / Far(seen)); if (going >= 1) { running = false; going = 0; n.Value = ++done; Message = done == seen && !last.Closed ? $"These are only the first {Few} blocks. The line goes on." : $"Block {done} is in the box. For this block she ran {T(done)} m."; } }
            string key = $"{seen} {done} {split} {running && going > 0.5}"; if (key != built) { built = key; Lay(seen, done, X, row); }

            // The runner goes to the block and comes back with it.
            double there = going < 0.5 ? 2 * going : 2 - 2 * going, x = running ? Left + 0.75 + there * (Far(done + 1) * m - 1.05) : Left + 0.95, swing = running ? Math.Sin(x * 2.6) * 42 : 12;
            runners[0].At = new V3(x, 0, running ? -0.1 : -1.1); runners[0].Turn = new V3(0, running && going > 0.5 ? 180 : 0, 0); held.Visible = running && going > 0.5; held.At = new V3(x - 0.42, 0.95, -0.1);
            runners[1].Visible = split > 0; runners[1].At = new V3(Left + 2.1, 0, -1.1); for (int i = 0; i < 2; i++) { runners[i]["LegA"].Turn = new V3(0, 0, swing); runners[i]["LegB"].Turn = new V3(0, 0, -swing); }

            double px = Scene.Pixel; near.At = new V3(X(1), 0.05, -0.75); near.Visible = seen == Few && split == 0 && !(done == 0 && !running && X(1) < Left + 1.9); step.At = new V3((X(2) + X(3)) / 2, 0.05, -0.75); step.Visible = seen == Few && split == 0;
            for (int i = 1; i <= Few; i++) { int r = seen == Few ? i : i == 1 ? 1 : i == 2 ? done : 0; var l = runs[i - 1]; l.Visible = split == 0 && r >= 1 && r <= done && !(i == 2 && done < 3 && seen > Few); if (!l.Visible) continue; l.Text = $"{T(r)} m"; l.At = new V3(X(r) + 6 * px + l.Wide / 2, 0.05, 1.2 + row * (r - 1)); }
            for (int i = 0; i < 2; i++)
            {
                who[i].Visible = split > 0; if (split == 0) continue; int from = i == 0 ? 1 : split + 1, to = i == 0 ? split : done; string name = i == 0 ? "Lerato" : "Thabo"; who[i].Text = sums ? $"{name}: {(i == 0 ? S(split) : S(done) - S(split))} m" : name;
                who[i].At = new V3(X(from) * 0.35 + X(to) * 0.65 > 0 ? Left + 5 : Left + 3.2, 0.1, 1.2 + row * ((from + to) / 2.0 - 1));
            }
            Frame(Scene, new V3(-0.15, 0.4, 3.9), 16.4, 8.2, 0, 42, 72, 66); Scene.LowPitch = 8; Scene.HighPitch = 88;
        }
        /// <summary>The blocks that are left, the blocks in the box, and two strips for each run that is done.</summary>
        void Lay(int seen, int done, Func<int, double> x, double row)
        {
            (V3, V3) Block(double px, double py, double pz) => (new V3(px - 0.17, py, pz - 0.17), new V3(px + 0.17, py + 0.34, pz + 0.17)); int taken = running && going > 0.5 ? done + 1 : done;
            blocks.Boxes(Enumerable.Range(1, seen).Where(i => i > taken).Select(i => Block(x(i), 0, 0))); inBox.Boxes(Enumerable.Range(0, done).Select(i => Block(Left + (i % 3 - 1) * 0.37, 0.1 + i / 9 * 0.36, (i / 3 % 3 - 1) * 0.37)));
            for (int w = 0; w < 4; w++) ways[w].Boxes(Enumerable.Range(1, done).Where(i => (split > 0 && i > split) == w >= 2).Select(i => { double z = 1.2 + row * (i - 1) + (w % 2 == 0 ? -0.21 : 0.21) * row; return (new V3(Left, 0, z - 0.17 * row), new V3(x(i), 0.05, z + 0.17 * row)); }));
        }

        /// <summary>Puts this many blocks into the box, or all that are shown. With two, the first runner has fetched the first blocks and the second one the others.</summary>
        Action Look(string say, int blocksIn = 99, Func<int> two = null, string formula = null, bool totals = false) => () => { Reset(); n.Max = Seen; n.Value = Math.Min(Seen, blocksIn); split = two == null ? 0 : two(); line = formula; sums = totals; Message = say; };

        void Ask()
        {
            int a = T(1), d = 2 * s, all = S(count), half = (count + 1) / 2;
            Questions.Add(general = new Question
            {
                Number = "1.1", Concept = "General term of an arithmetic sequence", Marks = 2, Level = 1, Ask = "Determine the general term of the sequence in the form `T_n = pn + q`.", Reply = InN($"T_n = {Rule}"),
                Slips = { new Slip { Code = "n-not-n-minus-1", Typed = () => Poly("n", d, a), Help = "Test your formula with `n = 1`. Does it give the first distance?" }, new Slip { Code = "a-and-d-swapped", Typed = () => Poly("n", a, d - a), Help = "`a` is the first term, and `d` is what you add each time." }, new Slip { Code = "one-way", Typed = () => Poly("n", s, g - s), Help = "That is how far block `n` is from the box. Lerato also runs back." } },
                Working = () => new[] { $"`a = {a}` and `d = {d}`", $"`T_n = {a} + (n - 1)({d})`", $"`T_n = {Rule}`" },
                Show = Look("These are the runs for the first three blocks. How much longer is each run than the one before it?", 3)
            });
            Questions.Add(last = new Question
            {
                Number = "1.2", Concept = "The number of terms", Marks = 2, Level = 2, Ask = $"For the last block, Lerato runs {T(count)} m. How many blocks are there in the line?", Reply = Whole(count, "the number of blocks"),
                Follow = () => AlgebraExamParts.After(general, typed => { var e = Expr.Read(typed.Split('=').Last()); double c = e.At(_ => 0), m = e.At(_ => 1) - c, v = (T(count) - c) / m; return Expr.Real(v) && v > 1 && v < 500 && Math.Abs(v - Math.Round(v)) < 1e-9 && Math.Abs(e.At(_ => 5) - 5 * m - c) < 1e-9 ? Whole((long)Math.Round(v)) : null; }),
                Slips = { new Slip { Code = "steps-not-blocks", Typed = () => (count - 1).ToString(), Help = "You counted the steps between the blocks. How many steps are there from block 1 to block 2?" } },
                Working = () => new[] { $"`{Rule} = {T(count)}`", $"`{d}n = {T(count) - a + d}`", $"`n = {count}`" },
                Show = Look($"Here are only the first {Few} blocks. The line goes on until a run is {T(count)} m long. Which formula gives the length of a run?"), Prove = Look($"There are {count} blocks. The last run is {T(count)} m long.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Show the formula for the sum", Marks = 2, Level = 2, Ask = $"`S_n` is the distance that Lerato has run when `n` blocks are in the box. Show that `S_n = {SumRule}`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"`S_n = n/2 [2({a}) + (n - 1)({d})]`", $"`S_n = n/2 [{Poly("n", d, 2 * a - d)}]`", $"`S_n = {SumRule}`" }, Extra = new[] { $"`S_n = n/2 [{a} + (n - 1)({d})]`" } },
                Why = $"The formula has `2a`, because it comes from `a + l` with `l = a + (n - 1)d`. Test the result: `S_1 = {S(1)}` and `S_2 = {S(2)} = {T(1)} + {T(2)}`.",
                Show = Look("Each row on the grass is one run, there and back. `S_n` is the length of all the rows together. Which formula adds the terms of an arithmetic sequence?", 6)
            });
            Func<Func<int, double>, Func<Reply>> mine = find => () => AlgebraExamParts.After(last, typed => { double v = Expr.Read(typed.Split('=').Last()).Value; if (!Expr.Real(v) || v != Math.Round(v) || v < 2 || v > 500) return null; double r = find((int)v); return r > 0 ? Whole((long)r) : null; });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The sum of all the terms", Marks = 2, Level = 1, Unit = "m", Ask = "Calculate the distance that Lerato runs in the whole race.", Reply = Whole(all, "a distance"), Follow = mine(v => S(v)),
                Slips = { new Slip { Code = "forgot-half", Typed = () => (2 * all).ToString(), Help = "The formula starts with `n/2`. What did you do with the 2?" }, new Slip { Code = "last-times-n", Typed = () => (count * T(count)).ToString(), Help = "Not every run is as long as the last one." }, new Slip { Code = "ways-there-only", Typed = () => (all / 2).ToString(), Help = "That is the distance to the blocks only. She also runs back." } },
                Working = () => new[] { $"`S_{count} = {count}/2 ({a} + {T(count)}) = {all}`", $"Or: `S_{count} = {Poly("(" + count + ")", s, 2 * g - s, 0)} = {all}`", $"She runs {all} m." },
                Show = Look("You need all the rows together: every run from the first to the last one. You know how many there are from 1.2."), Prove = Look($"All {count} runs together are {all} m.", 99, null, $"`S_{count} = {count}/2 ({a} + {T(count)}) = {Ink(InkSum, all)}`")
            });
            var other = new Fraction(s - 2 * g, s) - some;
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The number of terms from the sum", Marks = 3, Level = 3, Ask = $"Lerato drinks some water when she has run {S(some)} m in all. She is at the box then. How many blocks are in the box?", Reply = Whole(some, "the number of blocks"),
                Slips = { new Slip { Code = "negative-number", Typed = () => other.ToString(), Help = "That is a root of the equation. But can it be a number of blocks?" }, new Slip { Code = "used-tn", Typed = () => new Fraction(S(some) - a + d, d).ToString(), Help = $"{S(some)} m is the length of all her runs together, so it is `S_n` and not `T_n`." } },
                Working = () => new[] { $"`{SumRule} = {S(some)}`", $"`{Poly("n", s, 2 * g - s, -S(some))} = 0`", $"`n = {some}` or `n = {other}`", $"`n` is a number of blocks, so `n = {some}`." },
                Show = Look("With every block, one more run is added. Is the number in the question one run, or all the runs together?", 5), Prove = Look($"With {some} blocks in the box, she has run {S(some)} m in all.", some, null, $"`S_{some} = {Ink(InkSum, S(some))}`")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The sum of the last terms", Marks = 3, Level = 3, Unit = "m", Ask = $"Next, two learners share the same race. Lerato fetches the first {change} blocks, and Thabo fetches all the others. Calculate the distance that Thabo runs.", Reply = Whole(all - S(change), "a distance"), Follow = mine(v => S(v) - S(change)),
                Slips = { new Slip { Code = "one-term-too-many", Typed = () => (all - S(change - 1)).ToString(), Help = $"You left only {change - 1} blocks for Lerato." }, new Slip { Code = "one-term-too-few", Typed = () => (all - S(change + 1)).ToString(), Help = $"Thabo starts with block {change + 1}. Did you leave out that run?" }, new Slip { Code = "starts-at-first-term", Typed = () => S(count - change).ToString(), Help = $"You added {count - change} runs, and that number is right. But Thabo's first run is `T_{change + 1}`, not `T_1`." } },
                Working = () => new[] { $"`S_{count} - S_{change} = {all} - {S(change)}`", $"`= {all - S(change)}`, so Thabo runs {all - S(change)} m.", $"Or: {count - change} terms from `T_{change + 1} = {T(change + 1)}` to `T_{count} = {T(count)}`: `{count - change}/2 ({T(change + 1)} + {T(count)}) = {all - S(change)}`" },
                Show = Look("Blue rows are Lerato's runs, and red rows are Thabo's. Which two sums can you subtract to get the red rows only?", 99, () => change), Prove = Look($"Thabo fetches blocks {change + 1} to {count}. All of them are further away than Lerato's blocks.", 99, () => change, $"`S_{count} - S_{change} = {all} - {S(change)} = {Ink(InkSum, all - S(change))}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Share the distance fairly", Marks = 4, Level = 4, Ask = "Thabo says that this is not fair. Lerato still starts with the first block, and Thabo fetches the blocks that she leaves. Calculate the smallest number of blocks that Lerato must fetch, so that she runs at least as far as Thabo.", Reply = Whole(fair, "the number of blocks"), Follow = mine(v => Fair(v)),
                Slips = { new Slip { Code = "half-the-blocks", Typed = () => half.ToString(), Help = "That is half of the blocks. But the blocks at the end are much further away." }, new Slip { Code = "rounded-down", Typed = () => (fair - 1).ToString(), Help = "Test your answer. Does Lerato really run at least half of the whole distance?" } },
                Working = () => { double b = 2 * g - s, r = (-b + Math.Sqrt(b * b + 2.0 * s * all)) / (2 * s); return new[] { $"Lerato must run at least half of {all} m: `S_n >= {Num(all / 2.0)}`", $"`{Poly("n", s, 2 * g - s, new Fraction(-all, 2))} >= 0`", $"`n >= {Fixed(r, 2)}`, because `n` is positive", $"So she must fetch {fair} blocks.", $"Test: `S_{fair - 1} = {S(fair - 1)}` and `S_{fair} = {S(fair)}`" }; },
                Show = Look("Here each of them fetches half of the blocks. Are the blue rows together as long as the red rows together? What part of the whole distance must Lerato run?", 99, () => (Seen + 1) / 2), Prove = Look($"With {fair} blocks, Lerato runs {S(fair)} m and Thabo {all - S(fair)} m. With one block less, she runs less than Thabo.", 99, () => fair, $"`S_{fair} = {S(fair)} >= {Num(all / 2.0)}`", true)
            });
        }
    }
}
