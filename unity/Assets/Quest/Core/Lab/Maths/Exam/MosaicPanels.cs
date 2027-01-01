using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// Mosaic panels on a wall. Panel n has a blue middle of n rows with pn + k tiles, and a white border of w tiles all round, so
    /// T_n = (n + 2w)(pn + k + 2w): a quadratic pattern. Each panel holds the one before it, and the tiles that were added are orange.
    /// </summary>
    public class MosaicPanels : MathsProblem
    {
        const string Blue = "2563EB", White = "F8FAFC", Added = "F97316", Grout = "475569", InkAdded = "FBBF24"; const int Show = 4; const double Ledge = 1.6;
        static readonly (int p, int k, int w)[] Plans = { (1, 1, 1), (1, 2, 1), (1, 3, 1), (1, 4, 1), (2, 1, 1), (2, 2, 1), (2, 3, 1), (3, 1, 1), (1, 1, 2), (1, 2, 2), (1, 3, 2) };
        int p, k, w, qb, qc, big, steps, more, blue, extra;     // the plan, b and c of T_n, and the numbers behind questions 1.4, 1.5 and 1.6
        LabSlider n; LabChoice view; Shape middle, border, added, board; readonly Sign[] names = new Sign[Show], totals = new Sign[Show]; int[] only; double apart; string built = "";
        Question fifth, rule;

        public override string Id => "exam-patterns-tile-border";
        public override string Title => "Mosaic panels for a clinic";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "Each mosaic panel on a wall is larger than the one before it. Work with a quadratic number pattern and with its first differences.";
        public override string[] Problem => new[]
        {
            $"Zanele makes a row of mosaic panels for the wall of a clinic in Polokwane. Every panel has a blue middle and a white border. The border is {(w == 1 ? "1 tile" : $"{w} tiles")} wide on all four sides.",
            $"The blue middle of panel 1 is 1 tile high and {p + k} tiles wide. In each next panel, the blue middle is 1 tile higher and {(p == 1 ? "1 tile" : $"{p} tiles")} wider.",
            $"The total numbers of tiles in the panels are `{Row(Tiles(1), Tiles(2), Tiles(3), Tiles(4))}` These numbers form a quadratic number pattern. `T_n` is the number of tiles in panel `n`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 2.2", "NSC May/June 2025 P1, question 3", "NSC November 2023 P1, question 2.2", "NSC May/June 2022 P1, question 2.2" };
        public override string Model => "Real mosaic tiles are not perfectly equal. The panels are always drawn as large as the wall allows, so the tiles look smaller when the panels have more of them.";
        public override string[] DataSheet => new[] { "`T_n = an^2 + bn + c`", "second difference `= 2a`", "`S_n = n/2 [2a + (n - 1)d]`" };

        int Rows(int i) => i + 2 * w; int Wide(int i) => p * i + k + 2 * w; int Tiles(int i) => Rows(i) * Wide(i); int Middle(int i) => i * (p * i + k); int D(int i) => Tiles(i + 1) - Tiles(i);
        string Rule => Poly("n", p, qb, qc);

        protected override void Build()
        {
            (p, k, w) = Plans[Random.Next(Plans.Length)]; qb = k + 2 * w + 2 * w * p; qc = 2 * w * (k + 2 * w);
            big = 7 + Random.Next(4); do steps = 7 + Random.Next(5); while (steps == big); do blue = 8 + Random.Next(5); while (blue == steps || blue == big || 2 * Middle(blue) - Tiles(blue) < 5);
            // Between the sums of steps - 1 and of steps differences, and not equal to either.
            more = Tiles(steps) - Tiles(1) + 1 + Random.Next(D(steps) - 1); extra = 2 * Middle(blue) - Tiles(blue);

            Scene.Room = "PatternsExamClinic"; board = Scene.Shape(Grout); middle = Scene.Shape(Blue); border = Scene.Shape(White); added = Scene.Shape(Added);
            for (int i = 0; i < Show; i++) { names[i] = Scene.Label("", 0, 0, 0, 0.2, "334155"); names[i].Pixels = 13; totals[i] = Scene.Label("", 0, 0, 0); totals[i].Pixels = 15; }
            n = Slider("n", "The last panel on the wall, `n`", 1, 4, 1, 4, "", () => only = null);
            view = Choice("view", "Orange tiles", new[] { "None", "Added to the panel before", "Added since panel 1" }); Ask();
            Read("Last panel", () => $"`n = {Last}`"); Read("Its size", () => $"{Rows(Last)} × {Wide(Last)} tiles");
            Read("Tiles in it", () => Tiles(Last).ToString());
            Formula = () => { int i = Last, from = view.Index == 1 ? i - 1 : 1; return view.Index == 0 || i == 1 ? $"`T_{i} = {Rows(i)} * {Wide(i)} = {Tiles(i)}`" : $"`T_{i} - T_{from} = {Tiles(i)} - {Tiles(from)} = {Ink(InkAdded, Tiles(i) - Tiles(from))}`"; };
            Message = "These are the first four panels. Colour the tiles that were added, and see how the numbers grow.";
        }
        int[] Panels => only ?? Enumerable.Range(1, (int)n.Value).Reverse().Take(Show).Reverse().ToArray();
        int Last => Panels[Panels.Length - 1];
        /// <summary>The panel that lies inside panel i in the picture: the one before it, panel 1, or the whole panel.</summary>
        int Inside(int i) => view.Index == 0 ? i : view.Index == 1 ? Math.Max(1, i - 1) : 1;

        protected override void Pose(double dt)
        {
            n.Max = fifth.Closed ? 6 : 4; var here = Panels; bool cut = view.Index > 0; apart = dt <= 0 ? (cut ? 1 : 0) : Math.Min(1, Math.Max(0, apart + (cut ? dt : -dt) / 0.9)); if (!cut) apart = 0;
            double gap = here.Length > 2 ? 1.6 : 0.06 * Wide(Last) + 1.2, all = here.Sum(i => Wide(i)) + gap * (here.Length - 1), unit = Math.Min(13.4 / (all + 0.6), 5.2 / (Rows(Last) + 0.6)), left = -all * unit / 2;
            string key = string.Join(",", here) + " " + view.Index; if (key != built) { built = key; Lay(here, unit, gap, left); }
            double t = Smooth(apart); added.At = new V3(0.5, 0.5, 0) * (unit * t);
            double high = Rows(Last) * unit; Frame(Scene, new V3(0, Ledge + high / 2 + 0.05, 0), 14.2, high + 1.6, 0, 3, 72, 70); Scene.LowPitch = 1; Scene.HighPitch = 60;
            for (int i = 0; i < Show; i++)
            {
                bool on = i < here.Length; names[i].Visible = totals[i].Visible = on; if (!on) continue; int j = here[i], more = Tiles(j) - Tiles(Inside(j)); double x = left + Wide(j) * unit / 2; left += (Wide(j) + gap) * unit;
                names[i].Text = here.Length > 2 && Scene.ScreenWide < 480 ? $"{j}" : $"panel {j}"; names[i].At = new V3(x, Ledge - 0.3, -0.5); totals[i].Text = cut && more > 0 ? $"+{more}" : Tiles(j).ToString(); totals[i].Colour = cut && more > 0 ? "C2410C" : "0F172A";
                totals[i].At = new V3(x, Ledge + (Rows(j) + (cut ? 0.5 : 0)) * unit + 14 * Scene.Pixel, -0.2);
            }
        }
        /// <summary>The tiles of the panels, from the left. The panel that is inside another one stands at its lower left corner.</summary>
        void Lay(int[] here, double unit, double gap, double left)
        {
            List<(V3, V3)> a = new List<(V3, V3)>(), b = new List<(V3, V3)>(), c = new List<(V3, V3)>(), d = new List<(V3, V3)>(); double e = 0.05 * unit;
            foreach (int j in here)
            {
                int old = Inside(j); d.Add((new V3(left - e, Ledge - e, -0.1), new V3(left + Wide(old) * unit + e, Ledge + Rows(old) * unit + e, 0)));
                for (int x = 0; x < Wide(j); x++) for (int y = 0; y < Rows(j); y++)
                {
                    bool isOld = x < Wide(old) && y < Rows(old), isBlue = x >= w && y >= w && x < Wide(old) - w && y < Rows(old) - w;
                    (isOld ? isBlue ? a : b : c).Add((new V3(left + x * unit + e, Ledge + y * unit + e, -0.2), new V3(left + (x + 1) * unit - e, Ledge + (y + 1) * unit - e, isOld ? -0.05 : 0)));
                }
                left += (Wide(j) + gap) * unit;
            }
            middle.Boxes(a); border.Boxes(b); added.Boxes(c); board.Boxes(d);
        }

        Action Look(string say, int orange, params int[] panels) => () => { only = panels.Length == 0 ? null : panels; if (only == null) n.Value = 4; view.Index = orange; Message = say; };

        void Ask()
        {
            int d1 = D(1), step = D(big);
            Questions.Add(fifth = new Question
            {
                Number = "1.1", Concept = "The next term", Marks = 1, Level = 1, Ask = "Write down the number of tiles in panel 5.", Reply = Whole(Tiles(5)),
                Slips = { new Slip { Code = "same-difference", Typed = () => (Tiles(4) + D(3)).ToString(), Help = "The first differences are not equal. How do they grow?" }, new Slip { Code = "gave-difference", Typed = () => D(4).ToString(), Help = "That is the number of tiles that must be added to panel 4." } },
                Working = () => new[] { $"First differences: `{Row(D(1), D(2), D(3), D(4))}`", $"`T_5 = {Tiles(4)} + {D(4)} = {Tiles(5)}`" },
                Show = Look("The orange tiles were added to the panel before. By how much does this number grow each time?", 1), Prove = Look($"Panel 5 needs {D(4)} more tiles than panel 4.", 1, 2, 3, 4, 5)
            });
            int wrongA = 2 * p, wrongB = d1 - 3 * wrongA, wrongC = Tiles(1) - wrongA - wrongB;
            Questions.Add(rule = new Question
            {
                Number = "1.2", Concept = "General term of a quadratic pattern", Marks = 4, Level = 2, Ask = "Determine the general term of the pattern in the form `T_n = an^2 + bn + c`.", Reply = InN($"T_n = {Rule}"),
                Slips = { new Slip { Code = "a-not-halved", Typed = () => Poly("n", wrongA, wrongB, wrongC), Help = "The second difference is `2a`. What is `a`?" }, new Slip { Code = "c-is-first-term", Typed = () => Poly("n", p, qb, Tiles(1)), Help = "Test your formula with `n = 1`. `T_1` is `a + b + c`, not only `c`." } },
                Working = () => new[] { $"`2a = {2 * p}`, so `a = {p}`", $"`3a + b = {d1}`, so `b = {qb}`", $"`a + b + c = {Tiles(1)}`, so `c = {qc}`", $"`T_n = {Rule}`", $"Or from the picture: `\"rows\" * \"columns\" = (n + {2 * w})({Poly("n", p, k + 2 * w)})`" },
                Show = Look("The orange numbers are the first differences. Find the second difference first.", 1)
            });
            string gen = Poly("n", 2 * p, d1 - 2 * p); int least = d1;
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "General term of the first differences", Marks = 2, Level = 2, Ask = "The first differences of the pattern form a new pattern. Determine its general term, `T_(n+1) - T_n`, in the form `pn + q`.", Reply = InN(gen),
                Slips =
                {
                    new Slip { Code = "second-difference-as-p", Typed = () => Poly("n", p, d1 - p), Help = $"The first differences grow by {2 * p} each time. That number is `p`." },
                    new Slip { Code = "first-difference-as-q", Typed = () => Poly("n", 2 * p, d1), Help = $"Check your formula with `n = 1`. It must give the first difference, {d1}." },
                    new Slip { Code = "derivative-of-rule", Typed = () => Poly("n", 2 * p, qb), Help = "That is the gradient of the parabola, not the difference between two terms. Work out `T_(n+1) - T_n`, or use the first differences." }
                },
                Working = () => new[] { $"The first differences are `{Row(D(1), D(2), D(3))}`: an arithmetic sequence with `a = {d1}` and `d = {2 * p}`.", $"`T_(n+1) - T_n = {d1} + (n - 1)({2 * p})`", $"`T_(n+1) - T_n = {gen}`" },
                Show = Look("The orange numbers are the first differences. How much does each one grow?", 1)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Show that a pattern is increasing", Marks = 3, Level = 3, Ask = "Show that the pattern is increasing for all natural numbers `n`. Put the lines in the right order, and leave out the line that doesn't prove it.",
                Steps = new Steps
                {
                    Lines = new[] { $"The first differences `{Row(D(1), D(2), D(3))}` grow by {2 * p} each time.", $"`T_(n+1) - T_n = {d1} + (n - 1)({2 * p}) = {gen}`", $"`n >= 1`, so `{gen} >= {least} > 0`.", "`T_(n+1) > T_n` for every `n`, so the pattern is increasing." },
                    Extra = new[] { $"`{Tiles(1)} < {Tiles(2)} < {Tiles(3)} < {Tiles(4)}`, so all the next terms are larger too." }
                },
                Why = $"Four terms can't prove something about all the terms: a quadratic pattern can grow and then fall. Every first difference is at least {least}, so every term is larger than the one before it. You may also use the turning point: it is at `n = -b/(2a) = {new Fraction(-qb, 2 * p)}`, which is before `n = 1`, and `a > 0`.",
                Show = Look("Each orange number is one term minus the term before it. What would you see if a panel were smaller than the one before?", 1)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Two terms that follow each other", Marks = 3, Level = 3, Ask = $"Two panels that hang next to each other differ by {step} tiles. Calculate the number of tiles in the larger panel.", Reply = Whole(Tiles(big + 1)),
                Follow = Mine(t => { for (int i = 1; i < 300; i++) if (Math.Abs(t(i + 1) - t(i) - step) < 1e-9) return t(i + 1); return double.NaN; }),
                Slips = { new Slip { Code = "smaller-term", Typed = () => Tiles(big).ToString(), Help = "That is the smaller of the two panels." }, new Slip { Code = "gave-n", Typed = () => big.ToString(), Help = "That is the number of a panel. How many tiles does the larger panel have?" }, new Slip { Code = "gave-n", Typed = () => (big + 1).ToString(), Help = "That is the number of the larger panel. How many tiles does it have?" } },
                Working = () => new[] { $"`T_(n+1) - T_n = {gen} = {step}`", $"`n = {big}`", $"The larger panel is panel {big + 1}: `T_{big + 1} = {Tiles(big + 1)}`" },
                Show = Look($"In the picture, panels 3 and 4 differ by {D(3)} tiles. You need the two panels that differ by {step}. Which formula gives the orange number?", 1, 3, 4), Prove = Look($"Panels {big} and {big + 1}. The orange tiles are the difference of {step}.", 1, big, big + 1)
            });
            int Sum(int i) => Tiles(i + 1) - Tiles(1);
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The sum of the first differences", Marks = 4, Level = 3, Ask = $"Zanele makes one more panel in her garden. She starts with panel 1. She adds tiles to change it into panel 2, then into panel 3, and so on. So she adds `{Row(D(1), D(2), D(3))}` tiles: the first differences of the pattern. Calculate the smallest number of first differences that have a sum of more than {more}.",
                Reply = Whole(steps, "how many first differences"), Follow = Mine(t => { for (int i = 1; i < 300; i++) if (t(i + 1) - t(1) > more) return i; return double.NaN; }),
                Slips = { new Slip { Code = "panel-not-step", Typed = () => (steps + 1).ToString(), Help = "Is that the number of the panel? One first difference takes her from panel 1 to panel 2." }, new Slip { Code = "one-too-few", Typed = () => (steps - 1).ToString(), Help = $"Test your answer. Is the sum of these first differences more than {more}?" } },
                Working = () => { double r = (-(d1 - p) + Math.Sqrt((d1 - p) * (d1 - p) + 4.0 * p * more)) / (2 * p); return new[] { $"The first differences are arithmetic: `S_n = n/2 [2({d1}) + (n - 1)({2 * p})] > {more}`", $"`{Poly("n", p, d1 - p, -more)} > 0`", $"`n > {Fixed(r, 2)}`, because `n` is positive", $"So the smallest number is {steps}.", $"Test: `S_{steps - 1} = {Sum(steps - 1)}` and `S_{steps} = {Sum(steps)}`" }; },
                Show = Look($"The orange part of panel 4 was added in 3 steps: `{D(1)} + {D(2)} + {D(3)}`. Which kind of series is this?", 2), Prove = Look($"After {steps} steps she has panel {steps + 1}. She added {Sum(steps)} tiles, and that is more than {more}.", 2, 1, steps + 1)
            });
            int lb = 2 * w * (1 + p), lc = 2 * w * (k + 2 * w); var other = new Fraction(lb - k, p) - blue;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Compare the middle and the border", Marks = 4, Level = 4, Ask = $"One panel has {extra} more blue tiles than white tiles. Calculate the number of this panel.", Reply = Whole(blue, "the number of the panel"),
                Follow = Mine(t => { for (int i = 1; i < 300; i++) if (Math.Abs(2 * Middle(i) - t(i) - extra) < 1e-9) return i; return double.NaN; }),
                Slips = { new Slip { Code = "negative-panel", Typed = () => other.ToString(), Help = "That is a root of the right equation. But can it be the number of a panel?" } },
                Working = () => new[] { $"Blue: `n` rows of `{Poly("n", p, k)}` tiles, so `{Poly("n", p, k, 0)}`", $"White: `{Rule} - ({Poly("n", p, k, 0)}) = {Poly("n", lb, lc)}`", $"`{Poly("n", p, k, 0)} - ({Poly("n", lb, lc)}) = {extra}`", $"`{Poly("n", p, k - lb, -lc - extra)} = 0`", $"`n = {blue}` or `n = {other}`", $"`n` is a natural number, so it is panel {blue}." },
                Show = Look("Look at the blue middle only. How many rows does it have in panel `n`, and how long is a row? The other tiles are white.", 0), Prove = Look($"Panel {blue} has {Middle(blue)} blue tiles and {Tiles(blue) - Middle(blue)} white tiles.", 0, blue)
            });
        }

        /// <summary>What follows from the learner's own formula in 1.2, when that was wrong: find gets it as a function of n, and returns a whole number or NaN.</summary>
        Func<Reply> Mine(Func<Func<int, double>, double> find) => () => AlgebraExamParts.After(rule, typed => { var e = Expr.Read(typed.Split('=').Last()); double v = find(i => e.At(_ => i)); return Expr.Real(v) && v > 0 && v < 1e6 && v == Math.Round(v) ? Whole((long)v) : null; });
    }
}
