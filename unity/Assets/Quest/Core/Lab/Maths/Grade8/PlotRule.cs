using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>From a rule to a table, from the table to points on the plane, and back.</summary>
    public class PlotRule : Grade8Problem
    {
        int a, b; readonly LabSlider[] y = new LabSlider[5]; readonly Handle[] grips = new Handle[5]; Plane plane; Outline line;
        public override string Id => "exam-g8-plot-rule"; public override string Title => "From rule to graph"; public override string Topic => Grade8Topic.Graphs;
        public override string Aim => "Complete a table for a rule, plot its points, and use the graph.";
        public override string Model => "The rule works for every number between the five points too, so the points lie on one straight line.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 9.1 and 11.3", "Gauteng, Grade 8 November 2018, question 5.1", "Gauteng, Grade 8 November 2017, question 3.3", "Gauteng, Grade 8 November 2020, question 8" };
        string E => Exact.Poly("x", a, b); int F(int x) => a * x + b;
        public override string[] Problem => new[] { $"A rule is given: `y = {E}`. The inputs are `{Row(-2, -1, 0, 1, 2)}`.", "In the scene you can move the five points up and down." };
        protected override void Build()
        {
            Scene.Room = "FunctionsStudio"; do { a = Of(Random, -3, -2, 2, 3); b = Of(Random, -3, -2, -1, 1, 2, 3); } while (Math.Abs(2 * a) + Math.Abs(b) > 9); plane = new Plane(Scene, -3.5, 3.5, -10, 10, 0.9, 0.24, new V3(0, 2.6, 0)) { StepX = 1, StepY = 1 }; line = plane.Line("93C5FD", (0, 0), (1, 0)); line.Dashed = true;
            for (int i = 0; i < 5; i++) { int k = i; y[i] = Slider("y" + i, $"`y` for `x = {i - 2}`", -10, 10, 1, 0); grips[i] = plane.Grip("p" + i, $"point for x = {i - 2}", i - 2, 0, (_, v) => y[k].Set(v), 1); } Message = "Drag each point to its place."; Ask();
        }
        protected override void Pose(double dt) { plane.Fill(); line.To(y.Select((s, i) => (i - 2.0, s.Value)).ToArray()); for (int i = 0; i < 5; i++) plane.Put(grips[i], i - 2, y[i].Value); }
        Verdict Drawn() { int good = Enumerable.Range(0, 5).Count(i => y[i].Value == F(i - 2)); if (good == 5) return Verdict.Right(); int bad = Enumerable.Range(0, 5).First(i => y[i].Value != F(i - 2)); return Verdict.Wrong("plot", $"{good} of 5 points are right. Check the point for `x = {bad - 2}`.", good / 5.0); }
        void Ask()
        {
            string[] Near(int v) => new[] { $"`{v}`", $"`{v + 2}`", $"`{v - 1}`" }.Append($"`{(v == 0 ? 5 : -v)}`").Distinct().ToArray();
            Add("1.1", new Question { Concept = "Complete a table", Marks = 3, Level = 1, Ask = "Complete the table.", Gaps = new Gaps { Heads = new[] { "`x`", "`y`" }, Rows = new[] { "`-2` | [0]", $"`-1` | `{F(-1)}`", "`0` | [1]", $"`1` | `{F(1)}`", "`2` | [2]" }, All = new[] { new Gap(Near(F(-2))) { Help = $"`{a} * (-2) {(b < 0 ? "-" : "+")} {Math.Abs(b)}`" }, new Gap(Near(F(0))) { Help = "0 times any number is 0." }, new Gap(Near(F(2))) { Help = $"`{a} * 2 {(b < 0 ? "-" : "+")} {Math.Abs(b)}`" } } }, Why = $"The outputs are `{Row(F(-2), F(-1), F(0), F(1), F(2))}`.", Show = () => Message = "First multiply the input, and then add." });
            Add("1.2", new Question { Concept = "Plot points", Marks = 3, Level = 2, Ask = "Plot the five points of the table in the scene.", Uses = y.Select(s => s.Id).ToArray(), Check = Drawn, Solve = () => { for (int i = 0; i < 5; i++) y[i].Value = F(i - 2); }, Why = $"The points are {string.Join(", ", Enumerable.Range(-2, 5).Select(i => $"`({i} ; {F(i)})`"))}.", Show = () => Message = "For each point, go along the `x`-axis first. Then go up or down." }, () => Message = "The five points lie on one straight line.");
            Add("1.3", Pick("Linear or not", 1, 1, "Is this graph linear or non-linear?", $"`y` changes by `{a}` each time that `x` becomes 1 more, so the points lie on a straight line.", () => Message = "How much does `y` change from point to point?", "Linear", ("Non-linear", "Is the step from each point to the next one the same?")));
            int x0 = From(Random, 6, 15); Add("1.4", Typed("Input from an output", 2, 2, $"For which value of `x` is `y = {F(x0)}`?", BalanceSteps.X(x0), new[] { $"`{E} = {F(x0)}`", $"`{a}x = {F(x0) - b}`, so `x = {x0}`" }, () => Message = "The output is known here, and the input is not.", S("used-as-input", F(F(x0)).ToString(), $"`{F(x0)}` is `y`, and not `x`.")));
            int p = From(Random, 4, 8), off = Of(Random, 0, 0, a, -1); bool on = off == 0; Add("1.5", Pick("Is the point on the graph", 2, 2, $"Does the point `({p} ; {F(p) + off})` lie on the graph of `y = {E}`?", $"For `x = {p}` the rule gives `y = {F(p)}`.", () => Message = "Put the first number in the rule. Do you get the second one?", on ? "Yes" : "No", (on ? "No" : "Yes", $"Calculate `{a} * {p} {(b < 0 ? "-" : "+")} {Math.Abs(b)}`.")));
            int m2 = Of(Random, -4, 4, 5, -5), c2 = Of(Random, -6, -5, 5, 6, 7), step = From(Random, 2, 4);
            Add("1.6", Typed("A rule from two points", 3, 4, $"Another straight line goes through the points `(0 ; {c2})` and `({step} ; {m2 * step + c2})`. Determine its rule in the form `y = ax + b`.", In("x", Exact.Poly("x", m2, c2)), new[] { $"For `x = 0`, `y = {c2}`, so the rule ends with `{(c2 < 0 ? "-" : "+")} {Math.Abs(c2)}`", $"`y` changes by `{m2 * step}` when `x` becomes {step} more, so by `{m2 * step}/{step} = {m2}` for each 1", $"`y = {Exact.Poly("x", m2, c2)}`" }, () => Message = "What does the rule give for `x = 0`? And how much does `y` change for each step of 1?", S("whole-change", Exact.Poly("x", m2 * step, c2), $"`y` changes by `{m2 * step}` over {step} steps. How much is that for 1 step?"), S("second-point", Exact.Poly("x", m2, m2 * step + c2), "For `x = 0` your rule must give the first point.")));
        }
    }
}
