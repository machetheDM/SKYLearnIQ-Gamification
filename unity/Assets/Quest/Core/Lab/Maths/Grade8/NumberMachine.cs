using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A machine that multiplies and then adds. Its inputs and outputs are points on a plane, and the learner finds the rule that hits the orange points.</summary>
    public class NumberMachine : Grade8Activity
    {
        (int a, int b)[] rules; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider a, b, input; Plane plane; readonly Spot[] goal = new Spot[4], mine = new Spot[7]; Outline drop; Curve line; static readonly int[] Xs = { -2, -1, 1, 3 };
        public override string Id => "g8-number-machine";
        public override string Title => "The number machine";
        public override string Topic => Grade8Topic.Graphs;
        public override string Aim => "Find the rule of a machine from its points, and see what the two numbers in `y = ax + b` do.";
        public override string[] Method => new[] { "A machine multiplies each input by a number, and then adds a number. The orange points show what comes out.", "Change your machine until your blue points lie on the orange ones.", "Find three rules, and record them.", "Answer the questions." };
        public override string Model => "The points lie on a straight line. We draw the line only to guide your eye, as a dashed line.";
        public override string[] DataSheet => new[] { "`y = ax + b`: multiply the input by `a`, and then add `b`.", "To find the input from the output, go backwards and do the opposite." };
        protected override void Build()
        {
            Scene.Room = "FunctionsStudio"; (int, int) Rule(int lo, int hi) { int p, q; do { p = From(Random, lo, hi); q = From(Random, -4, 4); } while (p == 0 || q == 0 || Xs.Any(x => Math.Abs(p * x + q) > 9)); return (p, q); } rules = new[] { Rule(1, 2), Rule(2, 3), Rule(-3, -1) };
            plane = new Plane(Scene, -4, 5, -10, 10, 0.72, 0.24, new V3(0, 2.6, 0)) { StepX = 1, StepY = 2 }; line = plane.Curve("93C5FD", x => a.Value * x + b.Value); line.Dashed = true; line.Pixels = 2; for (int i = 0; i < 4; i++) { goal[i] = plane.Spot(Amber, 0, 0); goal[i].Pixels = 9; } for (int i = 0; i < 7; i++) { mine[i] = plane.Spot(Blue, i - 3, 0); mine[i].Pixels = 5; } drop = plane.Line(Green, (0, 0), (0, 1)); drop.Dashed = true;
            a = Slider("a", "Multiply by", -4, 4, 1, 1); b = Slider("b", "Then add", -5, 5, 1, 0); input = Slider("x", "Input to look at", -3, 3, 1, 2); Button("next", "Next machine", () => { at++; a.Set(1); b.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Input", () => $"`{input.Value}`"); Read("Times", () => $"`{input.Value * a.Value}`"); Read("Output", () => $"`{input.Value * a.Value + b.Value}`"); Formula = () => $"`y = {Ink(InkAmber, a.Value)} * ({input.Value}) + {Ink(InkBlue, b.Value < 0 ? $"({b.Value})" : b.Value.ToString())} = {input.Value * a.Value + b.Value}`";
            Table.Columns = new[] { new Column("Input 1 gives", "", 0), new Column("Input 3 gives", "", 0), new Column("Rule") }; Table.Needed = 3; Say(); Ask();
        }
        bool Right => a.Value == rules[at].a && b.Value == rules[at].b; int Out(int x) => rules[at].a * x + rules[at].b; void Say() => Message = $"Machine {at + 1}. " + string.Join(", ", Xs.Select(x => $"`{x}` gives `{Out(x)}`")) + ". Which two numbers does it use?";
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (!Right) { int hit = Xs.Count(x => a.Value * x + b.Value == Out(x)); Message = a.Value == rules[at].a ? "Your points are as steep as the orange ones. Now move them up or down." : hit == 1 ? "One point is right. What happens to the output when the input becomes 1 more?" : "How much more does the output become when the input becomes 1 more? That is the number you multiply by."; return null; } kept.Add(at); Message = at < 2 ? "Recorded. Go to the next machine." : "Three rules are found. Answer the questions."; return new Cell[] { Out(1), Out(3), $"`y = {Exact.Poly("x", rules[at].a, rules[at].b)}`" }; }
        protected override void Tick(double dt) { plane.Fill(); for (int i = 0; i < 4; i++) goal[i].To(Xs[i], Out(Xs[i])); for (int i = 0; i < 7; i++) mine[i].To(i - 3, a.Value * (i - 3) + b.Value); double x = input.Value, y = a.Value * x + b.Value; drop.To((x, 0), (x, Math.Max(-10, Math.Min(10, y)))); drop.Visible = y != 0; }
        void Ask()
        {
            Action hint(string h) => () => Message = h; int p = Of(Random, -4, -3, -2, 2, 3, 4, 5), q = Of(Random, -1, 1) * From(Random, 2, 9), x0 = -From(Random, 2, 6); int G(int x) => p * x + q;
            Questions.Add(Typed("Output from a rule", 2, 1, $"The rule of a machine is `y = {Exact.Poly("x", p, q)}`. Calculate the output for the input `{x0}`.", Num(G(x0)), new[] { $"`y = {p} * ({x0}) {(q < 0 ? "-" : "+")} {Math.Abs(q)}`", $"`= {G(x0)}`" }, hint("First multiply, and then add."), S("sign", (-p * x0 + q).ToString(), "Check the sign of the product."), S("added-first", (p * (x0 + q)).ToString(), "First multiply, and then add.")));
            int y1 = G(From(Random, 3, 9)), x1 = (y1 - q) / p; Questions.Add(Typed("Input from an output", 2, 2, $"The same machine gives the output `{y1}`. What was the input?", Num(x1), new[] { $"`{Exact.Poly("x", p, q)} = {y1}`", $"`{p}x = {y1 - q}`, so `x = {x1}`" }, hint("Go backwards: undo the last step first."), S("used-as-input", G(y1).ToString(), $"`{y1}` is the output, and not the input.")));
            int m = Of(Random, -3, -2, 2, 3, 4), c = Of(Random, -1, 1) * From(Random, 1, 6); string rule = $"y = {Exact.Poly("x", m, c)}"; var r = Reply.Equation(rule, "y"); r.Keys = new[] { "y", "=", "x", "+", "−" };
            Questions.Add(Typed("The rule of a table", 3, 3, $"In a table the inputs 0, 1, 2 and 3 give the outputs `{Row(c, m + c, 2 * m + c, 3 * m + c)}`. Write the rule in the form `y = ...`", r, new[] { $"From one output to the next: `{m}`, so `y = {m}x + ...`".Replace("`y = " + m + "x + ...`", $"multiply by `{m}`"), $"Input 0 gives `{c}`, so add `{c}`", $"`{rule}`" }, hint("How much does the output change each time? What does input 0 give?"), S("swapped", $"y = {Exact.Poly("x", c, m)}", "The number that changes each time belongs with `x`."), S("only-the-step", $"y = {Exact.Poly("x", 1, m)}", "The difference is multiplied by `x`, and not added once.")));
            int x2 = From(Random, 2, 5); Questions.Add(Typed("A point of the graph", 2, 2, $"The graph of `{rule}` goes through a point with `x = {x2}`. Write down the coordinates of this point.", Reply.Point(x2, m * x2 + c), new[] { $"`y = {m} * {x2} {(c < 0 ? "-" : "+")} {Math.Abs(c)} = {m * x2 + c}`", $"`({x2} ; {m * x2 + c})`" }, hint("Calculate `y` first. Write `x` first."), S("only-the-product", Exact.Point(x2, m * x2), "You still have to add the second number.")));
            Questions.Add(Pick("What the two numbers do", 1, 2, $"How does the graph of `{rule}` go from left to right?", $"Each time that `x` becomes 1 more, `y` changes by `{m}`.", hint("Look at how the output changes when the input becomes 1 more."), m > 0 ? "It goes up in a straight line" : "It goes down in a straight line", (m > 0 ? "It goes down in a straight line" : "It goes up in a straight line", "Does the output become more or less when the input becomes more?"), ("It is a curve", "The output changes by the same number each time.")));
        }
    }
}
