using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Ten mealie plants that stand on a scatter plot: each plant stands at its litres of water, and its top is its point. A sheep ate from one of them, so its
    /// point is an outlier. The learner draws the point of the last plant.
    /// </summary>
    public class MealieRow : MathsProblem
    {
        const int N = 10; const double UX = 1.62, UY = 0.062; const string Ink = "0F172A", Own = "BE123C", LineInk = "DC2626", Lit = "7C3AED";
        int[] x = new int[N], y = new int[N]; int odd, last, ask; double a, b, without; Plane plane; readonly Prop[] plants = new Prop[N]; readonly Spot[] dots = new Spot[N]; Spot mine; Outline line, toX, toY; Prop sheep; Handle grip; LabSlider look, px, py; Name here; bool trend; Question draw, outlier, guess;

        public override string Id => "exam-data-mealies";
        public override string Title => "Water for the mealies";
        public override string Topic => Grade9Maths.Data;
        public override int SchoolGrade => 9;
        public override string Aim => "Draw and read a scatter plot, find the outlier, and decide what the data can tell you.";
        public override string[] Problem => new[]
        {
            "The learners of a school near Bothaville grow ten mealie plants. Every plant gets a different amount of water each week. After eight weeks, they measure how high the plants are.",
            $"From the plant with the least water to the plant with the most water, the heights in cm are: {string.Join("\u00a0; ", y)}.",
            "In the scene, every plant stands on the scatter plot at its number of litres. The top of the plant is its point.",
            $"The point of one plant is not there yet. This plant gets {x[last]} litres a week and is {y[last]} cm high.", "One night, a sheep came into the garden and ate from one of the plants."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 48 and 49", "Eastern Cape November 2017, question 9.2 and 9.3" };
        public override string Model => "Real plants also need light, warmth and good soil. Ten plants are too few to be sure of a rule.";
        public override string[] DataSheet => new[] { "Positive correlation: when one quantity is larger, the other one is usually larger too.", "Negative correlation: when one quantity is larger, the other one is usually smaller.", "Outlier: a point that lies far away from the pattern of the others.", "Sample: the part of the whole population that you measure." };

        protected override void Build()
        {
            for (; ; )
            {
                x = Enumerable.Range(1, 12).OrderBy(_ => Random.Next()).Take(N).OrderBy(v => v).ToArray(); y = x.Select(v => (int)Math.Round((24 + 12 * v + Random.Next(-9, 10)) / 10.0) * 10).ToArray(); odd = Random.Next(6, 9); y[odd] = 10 * Random.Next(3, 6); do last = Random.Next(2, 9); while (last == odd); int sum = y.Sum();
                if ((sum - y[odd]) % 9 != 0 || y.Where((_, i) => i != odd).Min() > y[odd] - 0 || y.GroupBy(v => v).Any(g => g.Count() > 2)) continue; var rest = Enumerable.Range(0, N).Where(i => i != odd).ToArray(); var l = StatisticsTool.Line(rest.Select(i => ((double)x[i], (double)y[i])).ToArray()); (a, b) = (l.a, l.b); if (l.r < 0.95) continue;
                ask = Enumerable.Range(4, 6).Where(v => !x.Contains(v)).DefaultIfEmpty(0).First(); if (ask == 0) continue; without = (sum - y[odd]) / 9.0; var s = y.OrderBy(v => v).ToArray(); if ((s[4] + s[5]) / 2 == (y[4] + y[5]) / 2 || s[4] == s[5] || Math.Abs(y[odd] - a - b * ask) < 30) continue; break;
            }
            Scene.Room = "StatisticsMaizeField"; plane = new Plane(Scene, 0, 13, 0, 200, UX, UY, new V3(-10.2, 0.9, 0)) { StepX = 1, StepY = 20, BoardAlpha = 0.82, NameX = "`x` (litres a week)", NameY = "`y` (cm)" };
            for (int i = 0; i < N; i++) { plants[i] = Scene.Add("StatisticsMaize", plane.At(x[i], 0).X, 0.9, -1.5); plants[i].Scale = y[i] * UY / 10; dots[i] = plane.Spot(Ink, x[i], y[i]); dots[i].Pixels = 6; }
            mine = plane.Spot(Own, 4, 180); mine.Pixels = 6; line = plane.Line(LineInk); line.Pixels = 4; toX = plane.Line(Lit); toY = plane.Line(Lit); toX.Dashed = toY.Dashed = true; toX.Pixels = toY.Pixels = 2.5; here = plane.Name("", 0, 0, 90, Lit); sheep = Scene.Add("AnalyticalSheep"); sheep.Scale = 5;
            look = Slider("look", "Look at plant", 0, N, 1, 0); look.Format = v => v == 0 ? "none" : Num(v); px = Slider("px", "Move the red point to the left or right", 0, 12, 1, 4, "L"); py = Slider("py", "Move the red point up or down", 0, 200, 10, 180, "cm");
            grip = plane.Grip("point", "the point of the last plant", 4, 180, (u, v) => { px.Set(Math.Round(u)); py.Set(Math.Round(v / 10) * 10); }, 0, Own); Ask(); px.Visible = py.Visible = () => !draw.Closed; look.Visible = () => true;
            Read("This plant", () => look.Value < 1 ? "–" : Seen == last && !draw.Closed ? "no point yet" : $"{x[Seen]} litres, {y[Seen]} cm"); Formula = () => look.Value < 1 || Seen == last && !draw.Closed ? "`(x ; y) = (\"litres\" ; \"cm\")`" : $"`(x ; y) = ({x[Seen]} ; {y[Seen]})`"; Message = "Every plant stands at its number of litres. Choose a plant with the slider, and read its point.";
        }
        int Seen => (int)look.Value - 1; double At(double v) => a + b * v;
        protected override void Pose(double dt)
        {
            bool small = Scene.ScreenHigh < 400; plane.StepY = small ? 40 : 20; StatisticsTool.Frame(Scene, -12.9, 11.6, -1.1, 0.9 + 200 * UY + 0.9, 0, 62, 56, 4, 4); for (int i = 0; i < N; i++) plants[i].Visible = dots[i].Visible = i != last || draw.Closed;
            mine.Visible = grip.Visible = !draw.Closed; mine.To(px.Value, py.Value); plane.Put(grip, px.Value, py.Value); line.Visible = trend; line.To((0, At(0)), (13, At(13))); bool on = look.Value >= 1 && (Seen != last || draw.Closed); toX.Visible = toY.Visible = here.Visible = on;
            if (on) { double u = x[Seen], v = y[Seen]; toX.To((u, 0), (u, v)); toY.To((0, v), (u, v)); here.Text = $"`({u} ; {v})`"; here.To(u, v); } sheep.Visible = outlier.Closed; var o = plane.At(x[odd], 0); sheep.At = new V3(o.X + 1.6, 0.1, -3.4); sheep.Turn = new V3(0, 0, 0);
        }
        Verdict Drawn()
        {
            if (px.Value == x[last] && py.Value == y[last]) return Verdict.Right(); return Verdict.Wrong("points-of-scatter-plot", px.Value == x[last] ? "The litres are right. Now check the height, on the vertical axis." : py.Value == y[last] ? "The height is right. Now check the litres, on the horizontal axis." : "First go to the right, to the litres. Then go up, to the height.");
        }
        Action See(string say, int plant = 0, bool withLine = false) => () => { look.Value = plant; trend = withLine; Message = say; };

        void Ask()
        {
            var order = y.OrderBy(v => v).ToArray(); int sum = y.Sum(); string Mean10 = Num(sum / 10.0), M9 = Num(without); double right = At(ask);
            Questions.Add(draw = new Question
            {
                Number = "1.1", Concept = "Draw a point of a scatter plot", Marks = 1, Level = 1, Uses = new[] { "px", "py" }, Ask = $"Draw the point of the plant that gets {x[last]} litres a week and is {y[last]} cm high. Drag the red point in the scene, or use the sliders.", Check = Drawn, Solve = () => { px.Value = x[last]; py.Value = y[last]; }, Why = $"Go {x[last]} to the right and {y[last]} up: the point is `({x[last]} ; {y[last]})`.",
                Show = See("The litres are on the horizontal axis, and the height is on the vertical axis.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Kind of correlation", Marks = 1, Level = 1, Ask = "What does the scatter plot show about the water and the height of the plants?", Options = new[] { "A positive correlation", "A negative correlation", "No correlation", "Every plant grows 12 cm for each litre" }, Why = "Most plants with more water are higher. So the points go up from left to right.",
                Slips = { new Slip { Option = 1, Code = "direction-of-correlation", Help = "Then the points would go down from left to right." }, new Slip { Option = 2, Code = "outlier-hides-pattern", Help = "One point is far away. Look at the pattern of the other nine." }, new Slip { Option = 3, Code = "line-is-exact", Help = "Do all the points lie exactly on one straight line?" } }, Show = See("Look along the tops of the plants from left to right.")
            });
            Questions.Add(outlier = new Question
            {
                Number = "1.3", Concept = "Find the outlier", Marks = 1, Level = 2, Unit = "litres", Ask = "The plant that the sheep ate from is an outlier. How many litres of water does this plant get each week?", Reply = Reply.Exact($"{x[odd]}"),
                Slips = { new Slip { Code = "height-for-water", Typed = () => $"{y[odd]}", Help = "That is how high the plant is. Read the litres on the horizontal axis." }, new Slip { Code = "shortest-for-outlier", Typed = () => $"{x[0]}", Help = "That plant is short, but it also gets the least water. It fits the pattern." } }, Working = () => new[] { $"The point `({x[odd]} ; {y[odd]})` lies far below the pattern of the others." }, Show = See("Which plant is much lower than its neighbours?"), Prove = See("This plant gets much water, but it is low.", odd + 1)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Median", Marks = 2, Level = 2, Unit = "cm", Ask = "Determine the median height of the ten plants.", Reply = Reply.Exact(Num((order[4] + order[5]) / 2.0)),
                Slips = { new Slip { Code = "not-in-order", Typed = () => Num((y[4] + y[5]) / 2.0), Help = "The list is in the order of the water. Write the HEIGHTS in order first." }, new Slip { Code = "mean-for-median", Typed = () => Mean10, Help = "That is the mean. The median is in the middle of the ordered list." } }, Working = () => new[] { $"In order: {string.Join("\u00a0; ", order)}", $"`({order[4]} + {order[5]})/2 = {Num((order[4] + order[5]) / 2.0)}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Mean without the outlier", Marks = 3, Level = 3, Unit = "cm", Ask = $"The mean height of the ten plants is {Mean10} cm. Calculate the mean height of the nine plants that the sheep did not eat from.", Reply = Reply.Exact(M9),
                Slips = { new Slip { Code = "still-ten", Typed = () => Num((sum - y[odd]) / 10.0), Help = "How many plants are left? Divide by that number." }, new Slip { Code = "value-not-taken-out", Typed = () => new Fraction(sum, 9).ToString(), Help = $"Take the {y[odd]} cm of the outlier away from the sum first." }, new Slip { Code = "subtracted-from-mean", Typed = () => Num(Math.Abs(sum / 10.0 - y[odd])), Help = "You can't take the value away from the mean. Take it away from the sum." } },
                Working = () => new[] { $"The sum of the ten heights is `10 * {Mean10} = {sum}`.", $"Without the outlier it is `{sum} - {y[odd]} = {sum - y[odd]}`.", $"`{sum - y[odd]}/9 = {M9}`" }, Show = See("Which value leaves the list? How many values are left?", odd + 1), Prove = See("The one low plant pulled the mean down.", odd + 1)
            });
            Questions.Add(guess = new Question
            {
                Number = "1.6", Concept = "Estimate from a scatter plot", Marks = 2, Level = 2, Unit = "cm", Ask = $"Another plant gets {ask} litres a week. Use the pattern of the points to estimate how high it is after eight weeks.", Reply = StatisticsTool.About(Math.Round(right / 5) * 5, 20, 0, "You are close. Imagine a straight line through the middle of the pattern.", "a number from the graph"),
                Slips = { new Slip { Code = "used-the-outlier", Typed = () => $"{y[odd]}", Help = "That is the height of the outlier. Use the pattern of the other plants." } }, Working = () => new[] { "Draw a straight line through the middle of the pattern, without the outlier.", $"At `x = {ask}` the line is at about {Num(Math.Round(right / 5) * 5)} cm. Every answer that is within 20 cm is right." }, Show = See($"Find {ask} on the horizontal axis. Between which plants does it lie?"), Prove = See("The red line follows the pattern of nine plants.", 0, true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A fair sample", Marks = 1, Level = 2, Ask = "A farmer has 6 000 mealie plants, and wants to know their mean height. The farmer can measure only 60 of them. Which sample is the best one?", Options = new[] { "60 plants from all parts of the field, drawn by lot", "The 60 highest plants", "60 plants next to the tap", "The first 60 plants at the gate" }, Why = "With a random sample, every plant in the whole field has the same chance to be measured.",
                Slips = { new Slip { Option = 1, Code = "sample-of-extremes", Help = "Then the mean comes out too large." }, new Slip { Option = 2, Code = "sample-of-one-place", Help = "Plants next to the tap may get more water than the others." }, new Slip { Option = 3, Code = "sample-of-one-place", Help = "Plants at the gate may have other soil or light than the rest of the field." } }
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "A prediction outside the data", Marks = 1, Level = 3, Ask = "Sipho follows the pattern further and says: a plant that gets 60 litres a week will be more than 7 metres high. Can Sipho be sure of that?", Options = new[] { "No: 60 litres lies far outside the data", "No: the correlation is negative", "Yes: the correlation is positive", "Yes: the points lie close to a line" }, Why = "The learners tested at most 12 litres. Nobody knows if the pattern goes on. Too much water can even kill a plant.",
                Slips = { new Slip { Option = 1, Code = "direction-of-correlation", Help = "More water goes with higher plants here. So what is the problem?" }, new Slip { Option = 2, Code = "predict-outside-data", Help = "The pattern is true for 1 to 12 litres. Does it go on for ever?" }, new Slip { Option = 3, Code = "predict-outside-data", Help = "How far do the points reach on the horizontal axis?" } }
            });
        }
    }
}
