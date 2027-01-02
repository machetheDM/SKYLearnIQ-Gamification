using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, number patterns. A path of white tiles with a border of grey tiles grows one column at a time. The learner
    /// counts the tiles in the stages on the board, finds the general term of the grey tiles, and uses it for a stage far away and for
    /// the stage that a number of tiles makes. The white part has r rows, so the grey border has 2n + 2r + 4 tiles.
    /// </summary>
    public class TilePath10 : MathsProblem, IGrade10
    {
        int r, far, goal, stock;
        Plane plane; readonly List<Outline> tiles = new List<Outline>(); Name label;
        LabSlider stage; Question rule;

        public override string Id => "exam-g10-patterns-tile-path";
        public override string Title => "A path of tiles";
        public override string Topic => "Number patterns";
        public override string Aim => "A tiled path grows stage by stage. Count its tiles, find the general term, and use it for stages far away.";
        int Grey(int n) => 2 * n + 2 * r + 4; int All(int n) => (n + 2) * (r + 2);
        public override string[] Problem => new[]
        {
            $"A paving company in Rustenburg lays paths of square tiles. Stage 1 has 1 column of {r} white {(r == 1 ? "tile" : "tiles")}, and every new stage adds one more column of white tiles.",
            "A border of grey tiles goes all the way round the white tiles, one tile wide. The board shows the stages.",
            $"Stage 1 uses {Grey(1)} grey tiles, stage 2 uses {Grey(2)} and stage 3 uses {Grey(3)}."
        };
        public override string[] PastPapers => new[] { "NW November 2024 Grade 10 P1 (a pattern of shaded squares)", "Johan Jurgens HS November 2025 Grade 10 P1 (a linear pattern of cubes)", "EC November 2018 Grade 10 P1 (a pattern of dots)" };
        public override string Model => "Real paths have gaps of grout between the tiles. Here the tiles touch.";
        public override string[] DataSheet => new[] { "Linear pattern: `T_n = dn + c`, where `d` is the constant difference." };

        protected override void Build()
        {
            r = 1 + Random.Next(3); far = 20 + Random.Next(80); goal = Grey(30 + Random.Next(90)); stock = 150 + Random.Next(350); if ((stock - 2 * r - 4) % 2 == 0) stock++;
            Scene.Room = "PatternsCourtyard";
            plane = new Plane(Scene, -0.5, 9, -0.5, 5.6, 1, 1) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            for (int i = 0; i < 80; i++) { var t = plane.Polygon("334155", "94A3B8", (0, 0)); t.Pixels = 1.5; t.Alpha = 1; tiles.Add(t); }
            label = plane.Name("", 0, 0, 90); label.Fixed = true; label.Pixels = 16;
            stage = Slider("stage", "Stage `n` on the board", 1, 5, 1, 1);
            Ask();
            Formula = () => $"Stage {stage.Value}: " + (rule.Closed ? $"{Grey((int)stage.Value)} grey tiles" : "count the grey tiles");
            Message = "Change the stage, and count the grey tiles each time.";
        }

        protected override void Pose(double dt)
        {
            int n = (int)stage.Value, w = n + 2, h = r + 2, k = 0; double s = Math.Min(8.0 / 7, 4.6 / 5);
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
            {
                var t = tiles[k++]; bool white = i > 0 && i < w - 1 && j > 0 && j < h - 1; t.Visible = true; t.Inside = white ? "FFFFFF" : "94A3B8"; t.Alpha = 1;
                t.To((i * s, j * s), ((i + 1) * s - 0.04, j * s), ((i + 1) * s - 0.04, (j + 1) * s - 0.04), (i * s, (j + 1) * s - 0.04)); t.Closed = true;
            }
            for (; k < tiles.Count; k++) tiles[k].Visible = false;
            label.To(w * s / 2, h * s + 0.5); label.Text = $"Stage {n}"; plane.Window(-0.5, Math.Max(w * s, 5) + 0.5, -0.5, h * s + 1.1); plane.Fill(60, 60);
        }

        Action Look(string say, int n) => () => { stage.Value = n; Message = say; };

        void Ask()
        {
            string Tn = Sum((2, "n"), (2 * r + 4, ""));
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The next stage", Marks = 1, Level = 1, Ask = "How many grey tiles does stage 4 use?", Reply = PatternsParts.Whole(Grey(4)),
                Slips = { new Slip { Code = "counted-white", Typed = () => (4 * r).ToString(), Help = "Those are the white tiles. Count the grey border." } },
                Working = () => new[] { $"`{Grey(3)} + 2 = {Grey(4)}`" },
                Show = Look("This is stage 3. What does stage 4 add?", 3), Prove = Look($"Stage 4 has {Grey(4)} grey tiles.", 4)
            });
            Questions.Add(rule = new Question
            {
                Number = "1.2", Concept = "The general term", Marks = 3, Level = 2, Ask = "Determine a formula for `T_n`, the number of grey tiles in stage `n`.", Reply = InN($"T_n = {Tn}"),
                Slips = { new Slip { Code = "first-term-as-c", Typed = () => Sum((2, "n"), (Grey(1), "")), Help = $"Test your rule for `n = 1`: it must give {Grey(1)}." }, new Slip { Code = "difference-wrong", Typed = () => Sum((4, "n"), (Grey(1) - 4, "")), Help = "Each new stage adds one grey tile at the top and one at the bottom." } },
                Working = () => new[] { "`d = 2`", $"`T_1 = 2 + c = {Grey(1)}`, so `c = {2 * r + 4}`", $"`T_n = {Tn}`" },
                Show = Look("Each new column adds grey tiles only at the top and the bottom. How many?", 2), Prove = Look($"Stage 5: 2(5) + {2 * r + 4} = {Grey(5)}. Count them.", 5)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "A stage far away", Marks = 2, Level = 2, Ask = $"How many grey tiles does stage {far} use?", Reply = PatternsParts.Whole(Grey(far)),
                Slips = { new Slip { Code = "times-first-stage", Typed = () => (far * Grey(1)).ToString(), Help = "The stages share their border. Use the formula for `T_n`." } },
                Working = () => new[] { $"`T_{far} = 2({far}) + {2 * r + 4} = {Grey(far)}`" }
            });
            int gStage = (goal - 2 * r - 4) / 2;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Which stage", Marks = 2, Level = 2, Ask = $"Which stage uses exactly {goal} grey tiles?", Reply = PatternsParts.Whole(gStage),
                Slips = { new Slip { Code = "divided-by-d", Typed = () => Num(goal / 2.0), Help = $"Solve `{Tn} = {goal}`: take away {2 * r + 4} first." } },
                Working = () => new[] { $"`{Tn} = {goal}`", $"`2n = {goal - 2 * r - 4}`, so `n = {gStage}`" }
            });
            int most = (stock - 2 * r - 4) / 2;
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The largest stage from a stock", Marks = 3, Level = 4, Ask = $"The company has {stock} grey tiles. What is the largest stage whose border it can lay?", Reply = PatternsParts.Whole(most),
                Slips = { new Slip { Code = "rounded-up", Typed = () => (most + 1).ToString(), Help = $"Stage {most + 1} needs {Grey(most + 1)} grey tiles. That is more than {stock}." } },
                Working = () => new[] { $"`{Tn} <= {stock}`", $"`n <= {Num((stock - 2 * r - 4) / 2.0)}`", $"The largest stage is {most}" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "All the tiles of a stage", Marks = 2, Level = 3, Ask = "Write down a formula for the number of tiles, white and grey together, in stage `n`.", Reply = InN($"{r + 2}(n + 2)"),
                Slips = { new Slip { Code = "white-left-out", Typed = () => Tn, Help = "That counts only the grey tiles. Add the white ones." } },
                Working = () => new[] { $"The path is `n + 2` tiles long and {r + 2} tiles wide", $"All tiles `= {r + 2}(n + 2) = {Sum((r + 2, "n"), (2 * (r + 2), ""))}`" },
                Show = Look("The whole path is a rectangle of tiles. How long and how wide is it?", 3)
            });
        }
    }
}
