using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, linear number patterns. Matches are laid in rows: squares in a fence, triangles, houses, or squares apart. The learner
    /// looks at the stages, finds the constant difference, and sets the rule T_n = an + b until it gives the matches of every stage.
    /// Then come the questions: the next terms, the general term, a term far away, and the stage that uses a number of matches.
    /// </summary>
    public class MatchPatterns : MathsActivity, IGrade10
    {
        const string Wood = "B45309", Head = "DC2626";
        static readonly string[] Kinds = { "a fence of squares", "a row of triangles", "a row of houses", "squares apart" };
        static readonly (int a, int b)[] Rules = { (3, 1), (2, 1), (5, 1), (4, 0) };
        int[] order; int round; bool asked; int askKind = -1;
        Plane plane; readonly List<Outline> sticks = new List<Outline>(); readonly List<Spot> heads = new List<Spot>(); Name stageName;
        LabSlider stage, a, b;

        public override string Id => "match-patterns";
        public override string Title => "Rows of matches";
        public override string Topic => "Number patterns";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Count the matches in each stage of a pattern, find the constant difference, and write the rule `T_n = an + b` that gives any stage.";
        public override string[] Method => new[]
        {
            "The scene shows one stage of a pattern of matches. Change the stage with the slider, and count the matches.",
            "The number of new matches from one stage to the next is the constant difference.",
            "Set `a` and `b` in `T_n = an + b` until the rule gives the matches of every stage. Then record it.",
            "Three patterns make the round. Then answer the questions."
        };
        public override string Model => "Every match is as long as a side of a square or a triangle. Real matches are not all the same length.";
        public override string[] DataSheet => new[] { "A linear pattern has a constant difference `d` between terms.", "General term: `T_n = dn + (T_1 - d)`, or `T_n = an + b` with `a = d`." };

        /// <summary>The matches of stage n of a pattern, as line segments.</summary>
        static List<((double x, double y) from, (double x, double y) to)> Lay(int kind, int n)
        {
            var s = new List<((double, double), (double, double))>();
            if (kind == 0 || kind == 2)
            {
                for (int i = 0; i < n; i++) { s.Add(((i, 0), (i + 1, 0))); s.Add(((i, 1), (i + 1, 1))); }
                for (int i = 0; i <= n; i++) s.Add(((i, 0), (i, 1)));
                if (kind == 2) for (int i = 0; i < n; i++) { s.Add(((i, 1), (i + 0.5, 1.8))); s.Add(((i + 0.5, 1.8), (i + 1, 1))); }
            }
            else if (kind == 1)
            {
                (double, double) P(int k) => (k / 2.0, k % 2 * 0.87);
                for (int k = 0; k <= n; k++) s.Add((P(k), P(k + 1)));
                for (int k = 0; k < n; k++) s.Add((P(k), P(k + 2)));
            }
            else
            {
                for (int i = 0; i < n; i++) { double x = 1.5 * i; s.Add(((x, 0), (x + 1, 0))); s.Add(((x + 1, 0), (x + 1, 1))); s.Add(((x + 1, 1), (x, 1))); s.Add(((x, 1), (x, 0))); }
            }
            return s;
        }
        static int Count(int kind, int n) => Rules[kind].a * n + Rules[kind].b;

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard";
            plane = new Plane(Scene, -0.6, 9.6, -0.8, 2.6, 1.2, 1.2) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.95 };
            for (int i = 0; i < 40; i++) { var o = plane.Line(Wood); o.Pixels = 8; sticks.Add(o); var h = plane.Spot(Head, 0, 0); h.Pixels = 7; heads.Add(h); }
            stageName = plane.Name("", 4.5, 2.35, 90); stageName.Fixed = true; stageName.Pixels = 16;
            stage = Slider("stage", "Stage `n`", 1, 6, 1, 1); a = Slider("a", "`a`", -3, 6, 1, 1); b = Slider("b", "`b`", -3, 3, 1, 0);
            Button("back", "Back to the patterns", () => { asked = false; askKind = -1; Clue(); }, true).Visible = () => asked;
            order = new[] { 0, 1, 2, 3 }.OrderBy(_ => Random.Next()).Take(3).ToArray();
            Formula = () => asked ? $"Stage {stage.Value}: {Count(Kind_, (int)stage.Value)} matches" : $"`T_n = {Sum((new Fraction((int)a.Value), "n"), (new Fraction((int)b.Value), ""))}` gives `T_{stage.Value} = {a.Value * stage.Value + b.Value}`";
            Read("Matches in this stage", () => $"{Count(Kind_, (int)stage.Value)}");
            Table.Columns = new[] { new Column("Pattern"), new Column("`T_1`", "", 0), new Column("`T_2`", "", 0), new Column("`T_3`", "", 0), new Column("Rule"), new Column("`T_20`", "", 0) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        int Kind_ => askKind >= 0 ? askKind : order[Math.Min(round, 2)];
        void Clue() => Message = round > 2 ? "All three patterns are recorded. Then answer the questions." : $"Pattern {round + 1} of 3: {Kinds[order[round]]}. Look at the stages. Set `a` and `b` so that `T_n = an + b` gives the matches of every stage. Then record it.";

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the patterns first."; return null; }
            if (round > 2) { Clue(); return null; }
            int k = order[round], ra = (int)a.Value, rb = (int)b.Value;
            for (int n = 1; n <= 4; n++) if (ra * n + rb != Count(k, n)) { Message = ra != Rules[k].a ? $"Stage {n} has {Count(k, n)} matches, but your rule gives {ra * n + rb}. How many new matches does each stage add?" : $"Stage {n} has {Count(k, n)} matches, but your rule gives {ra * n + rb}. The difference is right. Change `b`."; return null; }
            var row = new Cell[] { Kinds[k], Count(k, 1), Count(k, 2), Count(k, 3), $"T_n = {Sum((new Fraction(ra), "n"), (new Fraction(rb), ""))}", Count(k, 20) };
            round++; a.Value = 1; b.Value = 0; stage.Value = 1; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            var s = Lay(Kind_, (int)stage.Value); double wide = s.Max(m => Math.Max(m.from.x, m.to.x)), right = Math.Max(5.2, wide + 0.7), shift = (right - 0.7 - wide) / 2;
            plane.Window(-0.7, right, -0.7, 2.5); plane.Fill(64, 62); stageName.To((right - 0.7) / 2, 2.25);
            for (int i = 0; i < sticks.Count; i++)
            {
                bool on = i < s.Count; sticks[i].Visible = heads[i].Visible = on; if (!on) { heads[i].To(1000, 1000); continue; }
                var (f, t) = s[i]; double x0 = f.x + shift, x1 = t.x + shift, y0 = f.y, y1 = t.y, c = 0.12;
                // a match is a little shorter than its side, so that the ends stay apart
                double dx = x1 - x0, dy = y1 - y0, len = Math.Sqrt(dx * dx + dy * dy); sticks[i].To((x0 + dx * c / len, y0 + dy * c / len), (x1 - dx * c / len, y1 - dy * c / len)); heads[i].To(x1 - dx * c / len, y1 - dy * c / len);
            }
            stageName.Text = $"Stage {stage.Value}";
        }

        // ---- the questions
        Action Look(string say, int kind, int n) => () => { asked = true; askKind = kind; stage.Value = n; Message = say; };

        void Ask()
        {
            // 1. the next term
            int d1 = (Random.Next(2) == 0 ? 1 : -1) * (2 + Random.Next(6)), t1 = Random.Next(21) - 5;
            Questions.Add(new Question
            {
                Concept = "The next term", Marks = 1, Level = 1, Ask = $"Write down the next term of the pattern `{Row(Enumerable.Range(0, 4).Select(i => (t1 + i * d1).ToString()))}`.", Reply = Whole(t1 + 4 * d1),
                Slips = { new Slip { Code = "difference-wrong-way", Typed = () => (t1 + 2 * d1).ToString(), Help = $"Go on from the LAST term, {t1 + 3 * d1}." } },
                Working = () => new[] { $"`d = {d1}`", $"`T_5 = {t1 + 3 * d1} + {(d1 < 0 ? $"({d1})" : d1.ToString())} = {t1 + 4 * d1}`" }
            });

            // 2. the general term
            int d2 = (Random.Next(3) == 0 ? -1 : 1) * (2 + Random.Next(6)), t2 = Random.Next(21) - 6; while (t2 - d2 == 0) t2++; string rule2 = Sum((new Fraction(d2), "n"), (new Fraction(t2 - d2), ""));
            Questions.Add(new Question
            {
                Concept = "The general term", Marks = 2, Level = 2, Ask = $"Determine the general term `T_n` of the pattern `{Row(Enumerable.Range(0, 4).Select(i => (t2 + i * d2).ToString()))}`.", Reply = InN($"T_n = {rule2}"),
                Slips = { new Slip { Code = "first-term-as-b", Typed = () => Sum((new Fraction(d2), "n"), (new Fraction(t2), "")), Help = $"Test your rule for `n = 1`: it must give {t2}." } },
                Working = () => new[] { $"`d = {d2}`, so `T_n = {d2}n + b`", $"`T_1 = {d2} + b = {t2}`, so `b = {t2 - d2}`", $"`T_n = {rule2}`" }
            });

            // 3. a term far away, from the matches
            int k3 = Random.Next(3), n3 = 15 + Random.Next(86);
            Questions.Add(new Question
            {
                Concept = "A stage far away", Marks = 2, Level = 2, Ask = $"Use the pattern of {Kinds[k3]}: stage 1 has {Count(k3, 1)} matches, stage 2 has {Count(k3, 2)} and stage 3 has {Count(k3, 3)}. How many matches does stage {n3} need?", Reply = Whole(Count(k3, n3)),
                Slips = { new Slip { Code = "times-first-stage", Typed = () => (n3 * Count(k3, 1)).ToString(), Help = "The stages share matches, so stage `n` is not `n` times stage 1. Find the rule first." } },
                Working = () => new[] { $"`T_n = {Sum((new Fraction(Rules[k3].a), "n"), (new Fraction(Rules[k3].b), ""))}`", $"`T_{n3} = {Rules[k3].a}({n3}) {(Rules[k3].b == 0 ? "" : $"+ {Rules[k3].b} ")}= {Count(k3, n3)}`" },
                Show = Look("This is stage 3. How many new matches does each stage add?", k3, 3), Prove = Look("Count these stages: the rule gives each of them.", k3, 6)
            });

            // 4. which stage uses a number of matches
            int k4 = Random.Next(3), n4 = 20 + Random.Next(60); int m4 = Count(k4, n4);
            Questions.Add(new Question
            {
                Concept = "Which stage", Marks = 2, Level = 2, Ask = $"In the pattern of {Kinds[k4]}, stage 1 has {Count(k4, 1)} matches and each new stage adds {Rules[k4].a}. Which stage uses exactly {m4} matches?", Reply = Whole(n4),
                Slips = { new Slip { Code = "forgot-b", Typed = () => Num((double)m4 / Rules[k4].a), Help = "Solve `T_n = " + m4 + "` with the whole rule, also with `b`." } },
                Working = () => new[] { $"`{Sum((new Fraction(Rules[k4].a), "n"), (new Fraction(Rules[k4].b), ""))} = {m4}`", $"`n = {n4}`" },
                Show = Look("Find the rule first.", k4, 2)
            });

            // 5. the first term that passes a value
            int d5 = 3 + Random.Next(5), t5 = 2 + Random.Next(8), lim = 100 + Random.Next(200); if ((lim - t5 + d5) % d5 == 0) lim++;
            int first = 1; while (d5 * first + t5 - d5 <= lim) first++;
            Questions.Add(new Question
            {
                Concept = "The first term larger than a number", Marks = 3, Level = 3, Ask = $"Which term of `{Row(Enumerable.Range(0, 3).Select(i => (t5 + i * d5).ToString()))}` is the first one that is larger than {lim}? Give `n`.", Reply = Whole(first),
                Slips = { new Slip { Code = "rounded-down", Typed = () => (first - 1).ToString(), Help = $"Test that term: it is {d5 * (first - 1) + t5 - d5}, which is not larger than {lim}." } },
                Working = () => new[] { $"`T_n = {Sum((new Fraction(d5), "n"), (new Fraction(t5 - d5), ""))} > {lim}`", $"`n > {Num((double)(lim - t5 + d5) / d5, 2)}`", $"So `n = {first}`" }
            });

            // 6. set the rule for a pattern in the scene
            int k6 = Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "Set the rule", Marks = 2, Level = 2, Uses = new[] { "stage" }, Ask = $"Press Show me. Count the matches in the stages of {Kinds[k6]}. Then set `a` and `b` so that `T_n = an + b` gives them, and check your rule.",
                Check = () => (int)a.Value == Rules[k6].a && (int)b.Value == Rules[k6].b ? Verdict.Right() : (int)a.Value == Rules[k6].a ? Verdict.Wrong("b-wrong", "The difference is right. Test your rule for stage 1.", 0.5) : Verdict.Wrong("a-wrong", "How many new matches does each stage add?", 0),
                Solve = () => { asked = true; askKind = k6; a.Value = Rules[k6].a; b.Value = Rules[k6].b; }, Why = $"Each stage adds {Rules[k6].a} matches, and stage 1 has {Count(k6, 1)}.",
                Show = () => { asked = true; askKind = k6; stage.Value = 1; Message = "Change the stage, and count the new matches each time."; }
            });
        }
    }
}
