using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the investigation: question, variables, fair test, graph and conclusion. The papers of 2022 to 2025 ask the same frame each time, whatever the
    /// topic (see docs/natural-sciences-grade-8-plan.md). The investigations and their numbers are our own.
    /// </summary>
    public class InvestigationTrainer : Experiment, IGrade8
    {
        public class Plan
        {
            public string Ask, Change, Measure, Same, Spoil, X, Y, Found, Wrong; public string[] Groups; public double[] At, Value;
            public bool Bars => Groups != null;
        }
        /// <summary>Spoil is what makes the test unfair. Groups has names for a bar graph, and At has numbers for a line graph.</summary>
        public static readonly Plan[] All =
        {
            new Plan { Ask = "Does the temperature of water change how fast sugar dissolves?", Change = "The temperature of the water", Measure = "The time for the sugar to dissolve", Same = "The amount of water and of sugar", Spoil = "using more sugar in the hot water", X = "Temperature (°C)", Y = "Time (s)", At = new[] { 20.0, 40, 60, 80 }, Value = new[] { 95.0, 62, 38, 21 }, Found = "The hotter the water, the faster the sugar dissolves", Wrong = "The hotter the water, the slower the sugar dissolves" },
            new Plan { Ask = "Does the height of the drop change how high a ball bounces?", Change = "The height of the drop", Measure = "The height of the bounce", Same = "The ball and the floor", Spoil = "using another ball for the highest drop", X = "Drop (cm)", Y = "Bounce (cm)", At = new[] { 50.0, 100, 150, 200 }, Value = new[] { 32.0, 61, 93, 118 }, Found = "The higher the drop, the higher the bounce", Wrong = "The height of the drop makes no difference" },
            new Plan { Ask = "Which material keeps tea warm for longest?", Change = "The material around the cup", Measure = "The temperature after 20 minutes", Same = "The amount of tea and its first temperature", Spoil = "starting with hotter tea in the wool", X = "Material", Y = "After 20 min (°C)", Groups = new[] { "Wool", "Foil", "Paper" }, Value = new[] { 68.0, 52, 57 }, Found = "Wool keeps the tea warm for longest", Wrong = "Foil keeps the tea warm for longest" },
            new Plan { Ask = "Does the distance from a lamp change the size of a shadow?", Change = "The distance from the lamp to the object", Measure = "The height of the shadow", Same = "The object and the place of the screen", Spoil = "moving the screen as well", X = "Distance (cm)", Y = "Shadow (cm)", At = new[] { 20.0, 40, 60, 80 }, Value = new[] { 50.0, 25, 17, 12 }, Found = "The further the object is from the lamp, the smaller the shadow", Wrong = "The further the object is from the lamp, the larger the shadow" },
            new Plan { Ask = "Does the number of bulbs in series change the current?", Change = "The number of bulbs", Measure = "The current", Same = "The number of cells and the kind of bulb", Spoil = "adding a cell with each bulb", X = "Bulbs", Y = "Current (mA)", At = new[] { 1.0, 2, 3, 4 }, Value = new[] { 300.0, 150, 100, 75 }, Found = "The more bulbs in series, the smaller the current", Wrong = "The more bulbs in series, the larger the current" },
            new Plan { Ask = "Which metal conducts heat best?", Change = "The kind of metal", Measure = "The time until the wax on the end melts", Same = "The length and the thickness of the rods", Spoil = "using a shorter copper rod", X = "Metal", Y = "Time (s)", Groups = new[] { "Copper", "Iron", "Brass" }, Value = new[] { 35.0, 120, 80 }, Found = "Copper conducts heat best, because its wax melts first", Wrong = "Iron conducts heat best, because its time is the longest" },
            new Plan { Ask = "Does the number of turns change the strength of an electromagnet?", Change = "The number of turns of wire", Measure = "The number of paper clips that it holds", Same = "The current and the nail", Spoil = "using more cells for the coil with the most turns", X = "Turns", Y = "Clips", At = new[] { 10.0, 20, 30, 40 }, Value = new[] { 3.0, 5, 8, 11 }, Found = "The more turns of wire, the stronger the electromagnet", Wrong = "The more paper clips, the more turns of wire" },
            new Plan { Ask = "Does the amount of salt change the temperature at which water boils?", Change = "The amount of salt", Measure = "The temperature at which the water boils", Same = "The amount of water and the thermometer", Spoil = "using less water each time", X = "Salt (spoons)", Y = "Boils at (°C)", At = new[] { 0.0, 4, 8, 12 }, Value = new[] { 100.0, 101, 102, 103 }, Found = "The more salt in the water, the higher the temperature at which it boils", Wrong = "Salt water never boils" },
            new Plan { Ask = "Does the amount of light change how fast pondweed makes oxygen?", Change = "The distance of the lamp", Measure = "The number of bubbles in one minute", Same = "The pondweed and the temperature of the water", Spoil = "adding baking soda to the closest one only", X = "Distance (cm)", Y = "Bubbles", At = new[] { 10.0, 20, 30, 40 }, Value = new[] { 35.0, 27, 21, 14 }, Found = "The closer the lamp, the more bubbles each minute", Wrong = "The closer the lamp, the fewer bubbles each minute" },
            new Plan { Ask = "On which food does mould grow fastest?", Change = "The kind of food", Measure = "The area of mould after five days", Same = "The size of the piece, the water and the temperature", Spoil = "keeping the bread warm and the cheese in the fridge", X = "Food", Y = "Mould (cm²)", Groups = new[] { "Bread", "Cheese", "Biscuit" }, Value = new[] { 14.0, 9, 1 }, Found = "Mould grows fastest on the bread", Wrong = "Mould grows fastest on the biscuit" }
        };
        AtpForcesBoard board; Grade8Trail trail; Shape axes, line, dots; Sign title, lineTwo, xName, yName; readonly Sign[] xs = new Sign[4], vs = new Sign[4], put = new Sign[3]; int now = -1, last = -1;
        public Grade8Trail Trail => trail; public Plan Now => All[now];

        public override string Id => "investigation-trainer";
        public override string Title => "Investigation trainer: from the question to the conclusion";
        public override string Topic => "Investigations and revision";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find the variables of an investigation, keep the test fair, choose the graph and write a conclusion.";
        public override string[] Method => new[] { "Read the question of the investigation. It holds two of the variables.", "Say what you change, what you measure and what you keep the same.", "Look at the results, and choose the right graph.", "Write a conclusion that answers the question.", "Do another one. The steps are always the same." };
        public override string Model => "The results are examples, made for practice. Your own results will differ. Measure each one three times and use the average.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board); title = board.Words("", 0, 3.25, 0.38); lineTwo = board.Words("", 0, 2.75, 0.38); string[] heads = { "I change (independent)", "I measure (dependent)", "I keep the same (controlled)" };
            for (int i = 0; i < 3; i++) { board.Words(heads[i], -3.5, 1.9 - 1.65 * i, 0.26, "1D4ED8"); put[i] = board.Words("", -3.5, 1.4 - 1.65 * i, 0.29); }
            axes = pen.New("334155", 0.03); line = pen.New("1D4ED8", 0.035); dots = pen.New("DC2626", 0.05); xName = board.Words("", 3.7, -3.4, 0.27, "475569"); yName = board.Words("", 1.9, 2.1, 0.27, "475569"); for (int i = 0; i < 4; i++) { xs[i] = board.Words("", 0, 0, 0.27); vs[i] = board.Words("", 0, 0, 0.27, "B91C1C"); }
            trail = new Grade8Trail(this, Random, () => true, "Next investigation", New) { Ending = () => "Use the same steps for every investigation." }; Read("Investigation", () => $"{trail.Solved + (trail.Finished ? 0 : 1)}"); New(); Ask();
        }

        public void New() { do now = Random.Next(All.Length); while (now == last); Make(now); }
        public void Make(int k)
        {
            last = now = k; var p = Now; trail.Clear(); string Low(string s) => char.ToLowerInvariant(s[0]) + s.Substring(1);
            trail.Add("What is the independent variable: the one that you change?", $"you change {Low(p.Change)}.", p.Change, (p.Measure, "That is what you measure at the end."), (p.Same, "That must stay the same each time."));
            trail.Add("What is the dependent variable: the one that you measure?", $"you measure {Low(p.Measure)}.", p.Measure, (p.Change, "That is what you change."), (p.Same, "That must stay the same each time."));
            trail.Add("What must you keep the same?", $"you keep the same: {Low(p.Same)}.", p.Same, (p.Measure, "That is the result: it must be free to change."), (p.Change, "That is the one thing that you do change."));
            trail.Add("What would make the test unfair?", $"{p.Spoil} changes two things at once.", char.ToUpperInvariant(p.Spoil[0]) + p.Spoil.Substring(1), ("Measuring three times and using the average", "That makes the results more reliable."), ("Writing the results in a table", "That does not change the test at all."));
            trail.Add("Which graph fits these results?", p.Bars ? "names stand on the x-axis, so it is a bar graph." : "numbers stand on both axes, so it is a line graph.", p.Bars ? "A bar graph" : "A line graph", p.Bars ? ("A line graph", "There is nothing between two names. A line needs numbers on both axes.") : ("A bar graph", "There are numbers on both axes, with values in between."), ("A pie chart", "A pie chart shows the parts of one whole."));
            trail.Add("Look at the graph. What is the conclusion?", $"{Low(p.Found)}.", p.Found, (p.Wrong, "Read the graph from left to right, and compare it with this sentence."), ("The investigation worked well", "A conclusion answers the question and names both variables."));
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); var p = Now; var w = p.Ask.Split(' '); int cut = 1; while (string.Join(" ", w.Take(cut + 1)).Length < 42 && cut < w.Length - 1) cut++; title.Text = string.Join(" ", w.Take(cut)); lineTwo.Text = string.Join(" ", w.Skip(cut));
            for (int i = 0; i < 3; i++) { put[i].Text = trail.Done > i ? new[] { p.Change, p.Measure, p.Same }[i] : "?"; put[i].Colour = trail.Done > i ? "0F172A" : "94A3B8"; }
            // first a table of the results, and a graph once it is chosen
            bool table = trail.Done >= 3, graph = trail.Done >= 5; int n = p.Value.Length; axes.Visible = table; line.Visible = dots.Visible = graph; xName.Visible = yName.Visible = table; for (int i = 0; i < 4; i++) xs[i].Visible = vs[i].Visible = table && i < n; if (!table) return;
            string X(int i) => p.Bars ? p.Groups[i] : Num(p.At[i], 0); xName.Text = p.X; yName.Text = p.Y;
            if (!graph)
            {
                xName.At = board.At(2.3, 1.7, 0.05); yName.At = board.At(5.0, 1.7, 0.05); for (int i = 0; i < n; i++) { xs[i].Text = X(i); xs[i].At = board.At(2.3, 0.9 - 0.75 * i, 0.05); vs[i].Text = Num(p.Value[i], 0); vs[i].At = board.At(5.0, 0.9 - 0.75 * i, 0.05); }
                var g = new List<(V3, V3)>(Box(0.9, 1.3 - 0.75 * n, 6.5, 2.1)) { Seg(3.75, 2.1, 3.75, 1.3 - 0.75 * n) }; for (int i = 0; i < n; i++) g.Add(Seg(0.9, 1.3 - 0.75 * i, 6.5, 1.3 - 0.75 * i)); Draw(axes, g, 0.05); return;
            }
            double x0 = 1.3, x1 = 6.1, y0 = -2.6, y1 = 1.5, low = p.Value.Min() > 0.9 * p.Value.Max() ? p.Value.Min() - (p.Value.Max() - p.Value.Min()) : 0, top = p.Value.Max(); double Y(double v) => y0 + (y1 - y0) * 0.9 * (v - low) / (top - low); double Px(int i) => p.Bars ? x0 + (x1 - x0) * (i + 0.5) / n : x0 + 0.35 + (x1 - x0 - 0.7) * (p.At[i] - p.At[0]) / (p.At[n - 1] - p.At[0]);
            Draw(axes, new[] { Seg(x0, y0, x1 + 0.2, y0), Seg(x0, y0, x0, y1 + 0.15) }, 0.06); xName.At = board.At(3.7, -3.42, 0.05); yName.At = board.At(2.0, 1.98, 0.05); for (int i = 0; i < n; i++) { xs[i].Text = X(i); xs[i].At = board.At(Px(i), y0 - 0.35, 0.05); vs[i].Text = Num(p.Value[i], 0); vs[i].At = board.At(Px(i), Y(p.Value[i]) + 0.32, 0.05); }
            if (p.Bars) { dots.Visible = false; Draw(line, Enumerable.Range(0, n).Select(i => Seg(Px(i), y0 + 0.03, Px(i), Y(p.Value[i]))), 0.85); } else { Draw(line, Enumerable.Range(0, n - 1).Select(i => Seg(Px(i), Y(p.Value[i]), Px(i + 1), Y(p.Value[i + 1]))), 0.07); Draw(dots, Enumerable.Range(0, n).SelectMany(i => new[] { Seg(Px(i) - 0.11, Y(p.Value[i]) - 0.11, Px(i) + 0.11, Y(p.Value[i]) + 0.11), Seg(Px(i) - 0.11, Y(p.Value[i]) + 0.11, Px(i) + 0.11, Y(p.Value[i]) - 0.11) }), 0.06); }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Variables", Marks = 3, Ask = "Learners ask: does the length of a string change how long a swing takes? Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Variable", "In this test" }, Rows = new[] { "Independent | [0]", "Dependent | [1]", "Controlled | [2]" }, All = new[] { new Gap("The length of the string", "The time of one swing", "The mass at the end") { Help = "Which one do the learners change?" }, new Gap("The time of one swing", "The length of the string", "The mass at the end") { Help = "Which one do they read from the stopwatch?" }, new Gap("The mass at the end", "The length of the string", "The time of one swing") { Help = "Which one must not change?" } } }, Why = "Change one, measure one, and keep the others the same."
            });
            Questions.Add(new Question
            {
                Concept = "Fair test", Marks = 2, Ask = "Why must you change only one variable at a time?", Options = new[] { "So that you know which variable caused the result", "So that the test is finished sooner", "So that the graph is a straight line", "So that the results are all the same" }, Why = "If two variables change, either of them could be the cause.",
                Slips = { new Slip { Option = 3, Code = "same-results", Help = "The results should be free to differ: that is what you measure." } }
            });
            Questions.Add(new Question
            {
                Concept = "Reliable results", Marks = 2, Ask = "How can you make your results more reliable?", Options = new[] { "Repeat each measurement and use the average", "Change two variables at once", "Leave out the results that you don't like", "Measure only once, very carefully" }, Why = "One measurement can be wrong by chance. An average of three is safer.",
                Slips = { new Slip { Option = 2, Code = "drop-results", Help = "That hides what really happened." } }
            });
            Questions.Add(new Question
            {
                Concept = "Conclusion", Marks = 2, Ask = "Which one is a good conclusion?", Options = new[] { "The longer the string, the longer one swing takes", "The string was long", "I learned a lot from the test", "Does the length change the time?" }, Why = "It names both variables and says how one changes with the other.",
                Slips = { new Slip { Option = 3, Code = "question", Help = "That is the question, not the answer." }, new Slip { Option = 1, Code = "one-variable", Help = "It names only one of the variables." } }
            });
        }
    }
}
