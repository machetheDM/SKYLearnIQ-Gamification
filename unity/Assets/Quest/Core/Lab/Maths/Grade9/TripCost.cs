using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>Two ways to pay for a trip, one as a flow diagram and one as a table. Both are rules y = mx + c. Service A costs less for a short trip, and B for a long one.</summary>
    public class TripCost : MathsProblem
    {
        const string InkA = "1D4ED8", InkB = "B45309"; int mA, cA, mB, cB, meet, short1, far, budget; int[] table; LabSlider km; Plane plane; Curve lineA, lineB; Spot a, b; readonly Spot[] row = new Spot[4]; Outline at; Question rule, same;

        public override string Id => "exam-functions-trip";
        public override string Title => "What does the trip cost?";
        public override string Topic => Grade9Maths.Functions;
        public override int SchoolGrade => 9;
        public override string Aim => "Work with one rule as a flow diagram, a table, a formula and a graph.";
        public override string[] Problem => new[]
        {
            "Two car services drive people in East London. The cost depends on the distance. `x` is the distance in km, and `y` is the cost in rands.", $"SERVICE A has a flow diagram: `x` → times {mA} → plus {cA} → `y`",
            $"SERVICE B has a table: " + string.Join(", ", table.Select(x => $"{x} km cost R{mB * x + cB}")) + "."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 44", "GEC 2024 P1, question 47", "Gauteng November 2022 P1, question 5", "Eastern Cape November 2018, question 3.3" };
        public override string Model => "Real services also count the time in the traffic.";
        public override string[] DataSheet => new[] { "`y = mx + c`: `m` is the cost for each km, and `c` is the cost before the car drives." };
        const string Free = "Move the distance. The blue point shows the cost of service A. The brown points come from the table of service B.";

        protected override void Build()
        {
            int N(int lo, int hi) => Random.Next(lo, hi + 1); do { mA = N(9, 14); mB = N(5, 9); cA = 5 * N(2, 6); meet = N(6, 12); cB = cA + (mA - mB) * meet; } while (mA - mB < 2 || mB * 20 + cB > 270 || mA * 20 + cA > 320 || cA == mA || cB % 5 == 0 && cB == mB); int t = N(2, 3); table = new[] { t, t + N(2, 3), 0, 0 }; table[2] = table[1] + N(2, 3); table[3] = table[2] + N(3, 4); do short1 = N(3, 9); while (table.Contains(short1) || short1 == meet); do far = N(11, 18); while (far == meet); budget = mA * far + cA;
            Scene.Room = "FinanceStreet"; plane = new Plane(Scene, 0, 20, 0, 320, 0.66, 0.025, new V3(-6.6, 0.2, 0)) { StepX = 2, StepY = 40, NameX = "`x` (km)", NameY = "`y` (R)", BoardAlpha = 0.93 }; lineA = plane.Curve(InkA, x => x < 0 || x > 20 ? double.NaN : mA * x + cA); lineB = plane.Curve(InkB, x => x < 0 || x > 20 ? double.NaN : mB * x + cB); for (int i = 0; i < 4; i++) { row[i] = plane.Spot(InkB, table[i], mB * table[i] + cB); row[i].Pixels = 6; } at = plane.Line("64748B"); at.Dashed = true; at.Pixels = 2; a = plane.Spot(InkA, 0, 0, "A", 120); b = plane.Spot(InkB, 0, 0, "B", 300); a.Pixels = b.Pixels = 7;
            km = Slider("km", "Distance", 0, 20, 1, 0, "km", () => Message = Free); Ask(); Read("Distance", () => $"{Num(km.Value)} km"); ReadAfter(rule, "A and B", () => $"R{mA * km.Value + cA:0}, R{mB * km.Value + cB:0}"); Formula = () => rule.Closed ? $"`y = {mB}x + {cB}`" : "`y = mx + c`"; Message = Free;
        }
        protected override void Pose(double dt) { plane.Fill(66, 60, 46); bool small = Scene.ScreenHigh < 400; plane.StepX = small ? 4 : 2; plane.StepY = small ? 80 : 40; double x = km.Value; a.To(x, mA * x + cA); b.To(x, mB * x + cB); b.Visible = lineB.Visible = rule.Closed; lineA.Visible = same.Closed; at.To((x, 0), (x, Math.Max(mA * x + cA, rule.Closed ? mB * x + cB : 0))); }
        Action See(string say, double x = 0) => () => { km.Value = x; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Input to output", Marks = 1, Level = 1, Ask = $"What does a trip of {short1} km cost with service A?", Reply = Reply.Money(mA * short1 + cA), Slips = { new Slip { Code = "added-before-multiplied", Typed = () => $"{mA * (short1 + cA)}", Help = "Go through the flow diagram from left to right: multiply first, and then add." }, new Slip { Code = "constant-left-out", Typed = () => $"{mA * short1}", Help = "There is one more step in the flow diagram." } }, Working = () => new[] { $"`{short1} * {mA} + {cA} = {mA * short1 + cA}`" }, Show = See("Put the distance into the flow diagram of A. Go from left to right.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Output back to input", Marks = 2, Level = 2, Unit = "km", Ask = $"Service A costs R{budget} for another trip. How long is this trip?", Reply = Reply.Exact($"{far}"), Slips = { new Slip { Code = "inverse-in-wrong-order", Typed = () => new Fraction(budget - cA * mA, mA).ToString(), Help = "Go back from right to left: first undo the LAST step." }, new Slip { Code = "constant-left-out", Typed = () => new Fraction(budget, mA).ToString(), Help = $"First take away the R{cA}." } }, Working = () => new[] { $"`{mA}x + {cA} = {budget}`", $"`{mA}x = {budget - cA}`", $"`x = {far}`" }, Show = See("You know the output. Go backwards through the flow diagram."), Prove = See("The blue point has reached this cost.", far)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Dependent and independent variable", Marks = 1, Level = 1, Ask = "Which one is the independent variable here?", Options = new[] { "The distance, because the cost depends on it.", "The cost, because the distance depends on it.", "The cost, because it is the larger number.", "Both, because they change together." }, Why = "You choose the distance, and the cost follows from it. The independent variable stands on the `x`-axis.", Slips = { new Slip { Option = 1, Code = "variables-swapped", Help = "Which one do you choose first, when you make a trip?" } }
            });
            int dx = table[1] - table[0]; string from = $"{table[0]} km and {table[1]} km"; Questions.Add(rule = new Question
            {
                Number = "1.4", Concept = "A rule from a table", Marks = 3, Level = 2, Ask = "Determine the rule of service B, in the form `y = mx + c`.", Reply = Reply.Equation($"y = {mB}x + {cB}", "y"), Slips = { new Slip { Code = "step-not-divided", Typed = () => $"y = {mB * dx}x + {mB * table[0] + cB - mB * dx * table[0]}".Replace("+ -", "- "), Help = $"Between {from}, the distance does not grow by 1. What does ONE km cost?" }, new Slip { Code = "first-value-as-constant", Typed = () => $"y = {mB}x + {mB * table[0] + cB}", Help = $"R{mB * table[0] + cB} is the cost of {table[0]} km, and not of 0 km." } }, Working = () => new[] { $"From {from}: `m = ({mB * table[1] + cB} - {mB * table[0] + cB})/({table[1]} - {table[0]}) = {mB}`", $"`{mB * table[0] + cB} = {mB} * {table[0]} + c`, so `c = {cB}`", $"`y = {mB}x + {cB}`" }, Show = See("The brown points come from the table. How much does the cost grow for each km?"), Prove = See("All four points of the table lie on this line.", table[3])
            });
            Questions.Add(same = new Question
            {
                Number = "1.5", Concept = "Where two rules give the same value", Marks = 3, Level = 3, Unit = "km", Ask = "For which distance do both services cost the same?", Reply = Reply.Exact($"{meet}"), Slips = { new Slip { Code = "terms-added-across", Typed = () => new Fraction(cB - cA, mA + mB).ToString(), Help = $"Take `{mB}x` away from both sides. What is `{mA}x - {mB}x`?" } }, Working = () => new[] { $"`{mA}x + {cA} = {mB}x + {cB}`", $"`{mA - mB}x = {cB - cA}`", $"`x = {meet}`" }, Show = See("Both costs must be equal. Write an equation with the two rules."), Prove = See("Here both points lie at the same height.", meet)
            });
            int go = far > meet ? far + 1 : far - 1; bool b = go > meet; Questions.Add(new Question
            {
                Number = "1.6", Concept = "Use your answer to decide", Marks = 1, Level = 2, Ask = $"Nandi goes on a trip of {go} km. Which service costs less?", Options = new[] { b ? "Service B" : "Service A", b ? "Service A" : "Service B", "Both cost the same" }, Why = $"A costs R{mA * go + cA}, and B costs R{mB * go + cB}.", Show = See("Compare the costs for this distance.", go)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "From a rule to its graph", Marks = 1, Level = 2, Ask = "What does the graph of service A look like?", Options = new[] { $"A straight line that starts at `(0 ; {cA})` and goes up", $"A straight line that starts at `({cA} ; 0)` and goes up", $"A straight line that starts at `(0 ; {mA})` and goes up", $"A straight line that starts at `(0 ; {cA})` and goes down" }, Why = $"For 0 km the cost is R{cA}, and it grows by R{mA} for each km.", Slips = { new Slip { Option = 1, Code = "x-intercept-for-y-intercept", Help = "For 0 km, `x` is 0." }, new Slip { Option = 2, Code = "gradient-for-intercept", Help = $"{mA} is the cost for each km. It says how steep the line is." } }
            });
        }
    }
}
