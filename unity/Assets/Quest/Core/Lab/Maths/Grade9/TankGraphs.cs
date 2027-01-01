using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two water tanks beside a graph with the same scale for the height: the water in a tank always stands as high as its point on the graph. Tank A runs empty and
    /// gives a falling line, and the learner finds the rising line of tank B. 1 unit up is 100 litres.
    /// </summary>
    public class TankGraphs : MathsProblem
    {
        const string InkA = "1D4ED8", InkB = "047857", Mark = "0F172A"; const double UX = 0.62, UY = 0.01, Wide = 2.6; int s, p, t, r, meet, full, stop; LabSlider time; Plane plane; Outline lineA, lineB, toA, toB; Spot spotA, spotB; readonly Shape[] water = new Shape[2], glass = new Shape[2]; readonly Sign[] tags = new Sign[2]; bool running; Question equation, same;

        public override string Id => "exam-graphs-two-tanks";
        public override string Title => "Two water tanks";
        public override string Topic => Grade9Maths.Graphs;
        public override int SchoolGrade => 9;
        public override string Aim => "Read a graph that tells a story, say what its gradient means, and find the equation of a second line.";
        public override string[] Problem => new[]
        {
            "At a school farm near Giyani, a learner opens the tap of tank A to water the vegetables. At the same moment, a pump starts to fill tank B.",
            "The blue graph shows how much water is in tank A. On the graph, `x` is the time in minutes and `y` is the amount of water in litres.",
            $"Tank B has {t} litres of water at the start. The pump adds {r} litres every minute.", "In the scene, the water in each tank stands as high as its point on the graph."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 51", "GEC 2025 P1, question 64", "GEC 2024 P1, question 63", "Gauteng November 2021 P1, question 4.2" };
        public override string Model => "From a real tap, the water runs more slowly when less water is left in the tank. Here it runs equally fast all the time.";
        public override string[] DataSheet => new[] { "`y = mx + c`: `m` is the gradient, and `c` is the `y`-intercept.", "`m = (\"change in \" y)/(\"change in \" x)`" };

        double A(double x) => Math.Max(0, s - p * x); double B(double x) => t + r * x; string EqB => $"y = {Sum((r, "x"), (t, ""))}"; string Free => "Move the time. Watch the water in the tank and the point on the graph.";
        protected override void Build()
        {
            for (; ; ) { p = 10 * Random.Next(4, 9); stop = Random.Next(10, 19); s = p * stop; r = 10 * Random.Next(1, 5); meet = Random.Next(5, 11); t = s - (p + r) * meet; full = Random.Next(13, 18); if (s >= 600 && s <= 1000 && s % 100 == 0 && t >= 60 && t <= 400 && t != r && p != r && t + 20 * r <= 1000 && meet < stop && s / (p + r) != meet) break; }
            Scene.Room = "CalculusFarm"; plane = new Plane(Scene, 0, 20, 0, 1050, UX, UY, new V3(-10.2, 1, 0)) { StepX = 2, StepY = 100, NameX = "`x` (min)", NameY = "`y` (litres)" }; lineA = plane.Line(InkA, (0, s), (stop, 0)); lineB = plane.Line(InkB, (0, t), (20, B(20))); lineA.Pixels = lineB.Pixels = 4.5; toA = plane.Line(InkA); toB = plane.Line(InkB); toA.Dashed = toB.Dashed = true; toA.Pixels = toB.Pixels = 2.5; spotA = plane.Spot(InkA, 0, s, "A", 45); spotB = plane.Spot(InkB, 0, t, "B", 90); spotA.Pixels = spotB.Pixels = 6.5;
            for (int i = 0; i < 2; i++) { water[i] = Scene.Shape("38BDF8"); glass[i] = Scene.Shape("94A3B8", 0.28, true); tags[i] = Scene.Label(i == 0 ? "Tank A" : "Tank B", Left(i) + Wide / 2, 0.45, -1.6, 0.3, i == 0 ? InkA : InkB); tags[i].Pixels = 15; glass[i].Boxes(new[] { (new V3(Left(i), 1, -1.1), new V3(Left(i) + Wide, 11, 1.1)) }); }
            time = Slider("time", "Time", 0, 20, 1, 0, "min", () => { if (!running) Message = Free; }); var run = Button("run", "", () => { running = !running; if (running && time.Value >= 20) time.Value = 0; }, true); run.Text = () => running ? "Stop" : "Let the time run";
            Ask(); Read("Time", () => $"{Num(time.Value, 0)} min"); ReadAfter(same, "A and B", () => $"{Num(A(Math.Round(time.Value)), 0)} L, {Num(B(Math.Round(time.Value)), 0)} L"); Formula = () => equation.Closed ? $"`\"tank B: \" {EqB}`" : "`\"tank B: \" y = mx + c`"; Message = Free;
        }
        static double Left(int i) => 3.6 + i * 3.5;
        protected override void Pose(double dt)
        {
            if (running) { time.Value = Math.Min(20, time.Value + dt * 1.6); if (time.Value >= 20) running = false; } double x = running ? time.Value : Math.Round(time.Value); bool b = equation.Closed; bool small = Scene.ScreenHigh < 400; plane.StepY = small ? 200 : 100; plane.StepX = small ? 4 : 2; StatisticsTool.Frame(Scene, -12.4, 10.6, -0.3, 11.9, 0, 62, 56, 4, 4);
            lineB.Visible = spotB.Visible = toB.Visible = b; double a = A(x), c = B(x); spotA.To(x, a); spotB.To(x, c); double end = (Left(0) + 10.2) / UX, end2 = (Left(1) + 10.2) / UX; toA.To((x, a), (end, a)); toB.To((x, c), (end2, c));
            Fill(water[0], 0, a); Fill(water[1], 1, c); glass[1].Visible = tags[1].Visible = true;
        }
        void Fill(Shape w, int i, double litres) => w.Boxes(litres < 1 ? new (V3, V3)[0] : new[] { (new V3(Left(i) + 0.08, 1.02, -1.02), new V3(Left(i) + Wide - 0.08, 1 + litres * UY, 1.02)) });
        Action See(string say, double at = 0) => () => { running = false; time.Value = at; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Read the y-intercept", Marks = 1, Level = 1, Unit = "litres", Ask = "How much water is in tank A when the tap is opened?", Reply = Reply.Exact($"{s}"),
                Slips = { new Slip { Code = "x-intercept-for-y-intercept", Typed = () => $"{stop}", Help = "That is a time in minutes. The litres are on the vertical axis." } }, Working = () => new[] { $"At `x = 0`, the graph starts at `y = {s}`." }, Show = See("The tap is opened at 0 minutes. Where does the blue graph start?")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Read the x-intercept", Marks = 1, Level = 1, Unit = "minutes", Ask = "After how many minutes is tank A empty?", Reply = Reply.Exact($"{stop}"),
                Slips = { new Slip { Code = "y-intercept-for-x-intercept", Typed = () => $"{s}", Help = "That is how much water there is at the start. The minutes are on the horizontal axis." } }, Working = () => new[] { $"The tank is empty when `y = 0`. The graph cuts the `x`-axis at `x = {stop}`." }, Show = See("An empty tank has 0 litres. Where is the graph at the height 0?"), Prove = See("Now tank A is empty.", stop)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Gradient from a graph", Marks = 2, Level = 2, Ask = "Calculate the gradient of the graph of tank A.", Reply = Reply.Exact($"{-p}"),
                Slips = { new Slip { Code = "sign-of-gradient", Typed = () => $"{p}", Help = "The size is right. But the graph falls. Which sign does its gradient have?" }, new Slip { Code = "gradient-upside-down", Typed = () => $"-1/{p}", Help = "You divided the minutes by the litres. It must be the other way round." } }, Working = () => new[] { $"`m = (0 - {s})/({stop} - 0)`", $"`m = {-p}`" }, Show = See("Use the two points where the graph meets the axes.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "What a gradient means", Marks = 1, Level = 2, Ask = "What does the gradient of this graph tell you?", Options = new[] { $"Tank A loses {p} litres every minute", $"Tank A loses {p} litres altogether", $"Tank A is empty after {p} minutes", $"Tank A gets {p} litres every minute" }, Why = "A gradient says how much `y` changes when `x` gets 1 larger. Here that is litres for each minute, and the minus sign means that the water becomes less.",
                Slips = { new Slip { Option = 1, Code = "rate-for-total", Help = "How much water leaves the tank in 2 minutes?" }, new Slip { Option = 2, Code = "gradient-for-intercept", Help = "You read that time from the graph in question 1.2." }, new Slip { Option = 3, Code = "sign-of-gradient", Help = "Does the blue graph go up or down?" } }, Show = See("Look how much lower the water stands after one minute.", 1)
            });
            Questions.Add(equation = new Question
            {
                Number = "1.5", Concept = "Equation of a line from a story", Marks = 2, Level = 2, Ask = "Write down the equation of the graph of tank B, in the form `y = mx + c`.", Reply = Reply.Equation(EqB),
                Slips = { new Slip { Code = "m-and-c-exchanged", Typed = () => $"y = {Sum((t, "x"), (r, ""))}", Help = "You have the right two numbers, but in the wrong places. Which number belongs to EVERY minute?" }, new Slip { Code = "sign-of-gradient", Typed = () => $"y = -{r}x + {t}", Help = "The pump fills tank B. Does the graph go up or down?" }, new Slip { Code = "start-left-out", Typed = () => $"y = {r}x", Help = "Was tank B empty at the start?" } }, Working = () => new[] { $"At the start: `c = {t}`.", $"Every minute: `m = {r}`.", $"`{EqB}`" }, Show = See("How much water is there at the start, and how much comes in every minute?"), Prove = See("The green line starts at the same height as the water in tank B.")
            });
            Questions.Add(same = new Question
            {
                Number = "1.6", Concept = "Where two graphs meet", Marks = 3, Level = 3, Unit = "minutes", Ask = "After how many minutes do the two tanks have the same amount of water? Solve an equation.", Reply = Reply.Exact($"{meet}"),
                Slips = { new Slip { Code = "x-terms-subtracted", Typed = () => new Fraction(s - t, Math.Abs(p - r)).ToString(), Help = $"Add {p}x on both sides. What do you get together with {r}x?" }, new Slip { Code = "start-left-out", Typed = () => new Fraction(s, p + r).ToString(), Help = $"Tank B already has {t} litres at the start." } }, Working = () => new[] { $"`{r}x + {t} = {Sum((-p, "x"), (s, ""))}`", $"`{r + p}x = {s - t}`", $"`x = {meet}`" }, Show = See("When the amounts are the same, the two graphs are at the same point."), Prove = See($"After {meet} minutes, the water stands equally high in both tanks.", meet)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Use the equation", Marks = 1, Level = 2, Unit = "litres", Ask = "How many litres are in each tank at that moment?", Reply = Reply.Exact($"{t + r * meet}"), Follow = () => { double v = same.TypedValue; return !same.Missed || double.IsNaN(v) || v < 0 || v > 20 || v == meet ? null : Reply.Exact(Num(t + r * v)); },
                Slips = { new Slip { Code = "start-left-out", Typed = () => $"{r * meet}", Help = "That is only the water that the pump added." } }, Working = () => new[] { $"`y = {r}({meet}) + {t} = {t + r * meet}`" }, Show = See("Put the time of question 1.6 into the equation of tank B.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "A story as a graph", Marks = 1, Level = 2, Ask = $"After {full} minutes, the pump stops. Nobody uses water from tank B. What does the graph of tank B look like from then on?", Options = new[] { "It is a horizontal line", "It is a vertical line", "It falls to the `x`-axis", "It goes on with the same gradient" }, Why = "The time goes on, but the amount of water stays the same. So the height of the graph stays the same: its gradient is 0.",
                Slips = { new Slip { Option = 1, Code = "horizontal-vertical", Help = "On a vertical line, the time would stand still." }, new Slip { Option = 2, Code = "stop-means-zero", Help = "The pump stops, but the water stays in the tank." }, new Slip { Option = 3, Code = "stop-means-zero", Help = "Then the tank would still get more water every minute." } }, Show = See("What happens to the water in the tank, and what happens to the time?", full)
            });
        }
    }
}
