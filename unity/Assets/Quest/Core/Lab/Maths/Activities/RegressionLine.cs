using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// An investigation of the least squares line. The learner moves a line between the points, sees the squares of the distances, and
    /// compares lines. On the board 1 °C is 1,95 units wide, and the board stands above the sand.
    /// </summary>
    public class RegressionLine : MathsActivity
    {
        const string LineInk = "DC2626", MeanInk = "1D4ED8", SquareInk = "D97706", PointInk = "0F172A"; const double UX = 1.95, UY = 0.196, Left = 19, Right = 35;
        enum Part { Lines, Points, Asked }
        (double x, double y)[] mine, data = new (double, double)[0]; Part part; double a, b, best = double.PositiveInfinity, guide = double.NaN; bool line = true, squares = true, mean = true; int held = -1;
        Plane plane; readonly Spot[] dots = new Spot[10]; readonly Outline[] boxes = new Outline[10]; Outline drawn, mark, path; Spot middle; Handle left, right; readonly Handle[] grips = new Handle[10]; Shape gauge, low; Sign gaugeName;
        LabSlider atLeft, atRight, day, sold; bool fitted;

        public override string Id => "regression-line";
        public override string Title => "The best line for ice creams";
        public override string Topic => MathsTopic.Statistics;
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Investigate: which straight line fits the points best, and which point does it always pass through? You use the sales of an ice-cream cart on the Durban beach front.";
        public override string[] Method => new[]
        {
            "Each point is one day: the temperature `x`, and the number of ice creams `y`.",
            "Drag the two red grips to move the line. The side of each square is the distance from a point to the line, measured straight up or down.",
            "Make the sum of the squares as small as you can. Record at least three different lines.",
            "Compare them with the least squares line. How far above or below the mean point M does each line pass? Make a conjecture.",
            "On a calculator: choose the statistics mode for a straight line `y = a + bx`, type all the pairs `x` and `y`, and then recall `a`, `b` and `r`."
        };
        public override (string name, string value)[] Variables => new[] { ("You change", "the line"), ("You measure", "the sum of the squares, and how far above M the line passes"), ("Stays the same", "the eight points") };
        public override string Model => "Real sales also depend on the day of the week, the holidays and the wind. The numbers here are made up, but they behave like real ones.";
        public override string[] DataSheet => new[] { "`hat(y) = a + bx`", "`b = (sum (x - bar(x))(y - bar(y)))/(sum (x - bar(x))^2)`", "The mean point is `M(bar(x) ; bar(y))`." };

        /// <summary>The least squares line stands in the table.</summary>
        bool best4 => Table.Rows.Any(r => r[0].Text == "least squares");
        double At(double x) => a + b * x; double Squares => data.Sum(p => (p.y - At(p.x)) * (p.y - At(p.x))); double MX => data.Average(p => p.x); double MY => data.Average(p => p.y);
        static string Text(double v, int places = 2) => Quest.Text.Num(v, places);

        protected override void Build()
        {
            Scene.Room = "StatisticsBeach"; plane = new Plane(Scene, 18, 36, 0, 120, UX, UY, new V3(-27 * UX, 10, 0)) { StepX = 2, StepY = 20, BoardAlpha = 0, NameX = "`x` (°C)", NameY = "`y` (sold)" };
            for (int i = 0; i < 10; i++) { boxes[i] = plane.Polygon(SquareInk, "FBBF24"); boxes[i].Alpha = 0.28; boxes[i].Pixels = 1.6; }
            drawn = plane.Line(LineInk); drawn.Pixels = 4; mark = plane.Line(MeanInk); mark.Dashed = true; path = plane.Line("047857"); path.Dashed = true; path.Visible = false; middle = plane.Spot(MeanInk, 27, 50, "M", 300); middle.Pixels = 6; middle.Name.Colour = MeanInk;
            for (int i = 0; i < 10; i++) { int k = i; dots[i] = plane.Spot(PointInk, 27, 50); dots[i].Pixels = 5; grips[i] = Scene.Handle("day" + (i + 1), $"point of day {i + 1}", V3.Zero, p => { if (part != Part.Points || k >= data.Length) return; var (x, y) = plane.Of(p); Hold(k); data[k] = (Math.Max(18, Math.Min(36, Math.Round(x))), Math.Max(0, Math.Min(120, Math.Round(y)))); sold.Value = data[k].y; Fit(); }); grips[i].Pixels = 0.01; grips[i].Enabled = () => part == Part.Points && k < data.Length; }
            gauge = Scene.Shape("DC2626", 0.9, true); low = Scene.Shape("047857", 1, true); gaugeName = Scene.Label("sum of\nsquares", 0, 0, -0.3); gaugeName.Card = false;

            atLeft = Slider("left", "Height of the line at 19 °C", 0, 120, 1, 60, "", Ends); atRight = Slider("right", "Height of the line at 35 °C", 0, 120, 1, 60, "", Ends); atLeft.Visible = atRight.Visible = () => part == Part.Lines && !fitted;
            day = Slider("day", "Choose a day", 1, 8, 1, 1, "", () => Hold((int)day.Value - 1)); sold = Slider("sold", "Ice creams sold on that day", 0, 120, 1, 50, "", () => { if (part == Part.Points && held >= 0) { data[held].y = sold.Value; Fit(); } }); day.Visible = sold.Visible = () => part == Part.Points;
            Button("least", "Show the least squares line", Least, true).Visible = () => part == Part.Lines && !fitted && Table.Rows.Count >= 3;
            Button("again", "Move the line myself", () => { fitted = false; Ends(); }).Visible = () => part == Part.Lines && fitted;
            Button("points", "Now move the points", Points).Visible = () => part == Part.Lines && best4;
            Button("back", "Back to my lines", Lines, true).Visible = () => part != Part.Lines;
            left = plane.Grip("left", "left end of the line", Left, 60, (x, y) => atLeft.Set(y), 1, LineInk); right = plane.Grip("right", "right end of the line", Right, 60, (x, y) => atRight.Set(y), 1, LineInk); left.Enabled = right.Enabled = () => part == Part.Lines && !fitted;

            Formula = () => line ? $"`hat(y) = {StatisticsTool.Straight(a, b)}`" : "`hat(y) = a + bx`";
            Read("Sum of the squares", () => part == Part.Asked ? "?" : Text(Squares, 0)); Read("Line above M", () => part == Part.Asked ? "?" : Text(At(MX) - MY, 1)); Read("`r`", () => part == Part.Points ? Text(StatisticsTool.Line(data).r) : "?");
            Table.Columns = new[] { new Column("Line"), new Column("`a`"), new Column("`b`"), new Column("Sum of squares", "", 0), new Column("Above M", "", 1) }; Table.Needed = 4; Table.MaxRows = 8;
            mine = Make(8, true); Lines(); Ask();
        }

        /// <summary>Points around a straight line, whole numbers, on different days.</summary>
        (double x, double y)[] Make(int n, bool up)
        {
            for (; ; )
            {
                double slope = (up ? 1 : -1) * (2.5 + Random.Next(6) * 0.5), centre = 55 + Random.Next(15); var xs = Enumerable.Range(19, 17).OrderBy(_ => Random.Next()).Take(n).ToArray();
                var p = xs.Select(x => ((double)x, Math.Round(centre + slope * (x - 27) + Wobble(22)))).ToArray(); var (a, b, r) = StatisticsTool.Line(p);
                bool fits = p.All(q => q.Item2 >= 8 && q.Item2 <= 108) && xs.Max() - xs.Min() >= 12 && Math.Abs(r) > 0.86 && Math.Abs(r) < 0.965 && a + 19 * b > 3 && a + 19 * b < 115 && a + 35 * b > 3 && a + 35 * b < 115 && p.Select(q => q.Item2).Distinct().Count() == n;
                if (fits) return p;
            }
        }

        void Hold(int k) { held = Math.Max(0, Math.Min(data.Length - 1, k)); day.Value = held + 1; sold.Value = data[held].y; }
        void Ends() { if (part != Part.Lines || fitted) return; b = (atRight.Value - atLeft.Value) / (Right - Left); a = atLeft.Value - b * Left; }
        void Fit() { (a, b, _) = StatisticsTool.Line(data); }

        void Lines()
        {
            part = Part.Lines; line = squares = mean = true; data = mine.ToArray(); if (best4) { fitted = true; Fit(); } else { fitted = false; Ends(); }
            Message = best4 ? "This is the least squares line. Compare the rows of your table, and go to the questions. You can also move the points." : "Drag the red grips. Make the sum of the squares as small as you can, and record the line. The best line has the smallest sum.";
        }
        void Least() { fitted = true; Fit(); Message = $"This line has the smallest possible sum: {Text(Squares, 0)}. Your best line had {Text(best, 0)}. Look where the line passes M, and record it."; }
        void Points() { part = Part.Points; data = mine.ToArray(); Hold(0); Fit(); Message = "Drag the points. The least squares line follows them. Can you make `r` larger than 0,99? And can you make it negative? Watch M all the time."; }

        protected override Cell[] Measure()
        {
            if (part != Part.Lines) { Message = "Go back to your lines first."; return null; }
            double s = Squares, off = At(MX) - MY; string name = fitted ? "least squares" : $"mine {Table.Rows.Count + (best4 ? 0 : 1)}"; if (Math.Abs(off) < 0.05) off = 0;
            if (Table.Rows.Any(r => Math.Abs(r[1].Number - a) < 1e-9 && Math.Abs(r[2].Number - b) < 1e-9)) { Message = "This line is recorded already."; return null; }
            if (!fitted && !best4 && Table.Rows.Count >= 3) { Message = "First show the least squares line, and record it. After that you can record more lines of your own."; return null; }
            if (fitted) { Message = "Recorded. Compare the rows: what do you notice about the last column when the sum is small? Then go to the questions, or move the points."; }
            else
            {
                bool better = s < best; best = Math.Min(best, s); int rows = Table.Rows.Count + 1;
                Message = (rows == 1 ? $"Recorded, with a sum of {Text(s, 0)}. " : better ? $"Better: {Text(s, 0)} is the smallest sum so far. " : $"Recorded, but {Text(s, 0)} is more than your best sum, {Text(best, 0)}. ") + (rows < 3 ? "Try another line." : best4 ? "" : "Now you can also see the least squares line.");
            }
            return new Cell[] { name, a, b, s, off };
        }
        public override Graph Graph() => Table.Rows.Count < 2 ? null : new Graph { Title = "Sum of the squares", X = "how far the line passes above M", Y = "sum of the squares", MinY = 0, Series = { new Series { Points = Table.Rows.Select(r => (r[4].Number, r[3].Number)).ToList() } } };

        // ---- the scene
        protected override void Tick(double dt)
        {
            StatisticsTool.Frame(Scene, -21.4, 21.6, Scene.ScreenHigh < 400 ? 6 : 1.6, 34.4, 0, 72, 46, 6, 4); double px = Scene.Pixel; int n = data.Length;
            for (int i = 0; i < 10; i++)
            {
                bool on = i < n; dots[i].Visible = on || dt == 0; grips[i].Visible = on; boxes[i].Visible = on && line && squares; if (!on) continue; var (x, y) = data[i]; dots[i].To(x, y); dots[i].Colour = part == Part.Points && i == held ? "9333EA" : PointInk; dots[i].Pixels = part == Part.Points ? 7 : 5; grips[i].At = plane.At(x, y, 9);
                if (!boxes[i].Visible) continue; double to = At(x), side = Math.Abs(y - to) * UY / UX, way = (y > to) == (b > 0) ? -1 : 1; if (x + way * side < 18) way = 1; if (x + way * side > 36) way = -1; boxes[i].To((x, y), (x, to), (x + way * side, to), (x + way * side, y));
            }
            drawn.Visible = line; if (line) drawn.To(Clip(18), Clip(36)); left.Visible = right.Visible = part == Part.Lines && !fitted; plane.Put(left, Left, Math.Max(0, Math.Min(120, At(Left)))); plane.Put(right, Right, Math.Max(0, Math.Min(120, At(Right))));
            middle.Visible = mean || dt == 0; if (n > 0) middle.To(MX, MY); double gap = n == 0 ? 0 : At(MX) - MY; mark.Visible = mean && line && Math.Abs(gap) > 0.6; if (mark.Visible) mark.To((MX, MY), (MX, At(MX)));
            path.Visible = part == Part.Asked && line && !double.IsNaN(guide); if (path.Visible) path.To((guide, 0), (guide, At(guide)), (18, At(guide)));
            // The bar beside the plane is the sum of all the squares. It is full at 12 times the smallest possible sum.
            bool bar = part != Part.Asked && n > 0; gauge.Visible = low.Visible = gaugeName.Visible = bar;
            if (bar)
            {
                var (u, v, _) = StatisticsTool.Line(mine); double least = Math.Max(1, mine.Sum(p => Math.Pow(p.y - u - v * p.x, 2))), k = 21 / 12.0, h = Math.Max(0.15, Math.Min(12, Squares / least) * k), most = Math.Min(12, best / least) * k; gauge.Colour = Mix("10B981", "DC2626", (Squares / least - 1.02) / 2);
                void Block(Shape s, double from, double to, double x0, double x1) => s.Set(new[] { new V3(x0, from, -0.1), new V3(x0, to, -0.1), new V3(x1, to, -0.1), new V3(x1, from, -0.1) }, new[] { 0, 1, 2, 0, 2, 3 });
                Block(gauge, 10, 10 + h, 18.9, 20.9); low.Visible = part == Part.Lines && best < 1e9; if (low.Visible) Block(low, 10 + most - 1.2 * px, 10 + most + 1.2 * px, 18.5, 21.3); gaugeName.Pixels = 11.5; gaugeName.Text = Scene.ScreenHigh < 400 ? "sum" : "sum of\nsquares"; gaugeName.At = new V3(21.6 - 26 * px, 10 - 17 * px, -0.3);
            }
        }
        (double, double) Clip(double x) { double y = At(x); if (y >= 0 && y <= 120 || Math.Abs(b) < 1e-9) return (x, Math.Max(0, Math.Min(120, y))); double edge = y < 0 ? 0 : 120; return (Math.Max(18, Math.Min(36, (edge - a) / b)), edge); }

        // ---- the questions
        Action Look(string say, (double x, double y)[] with, bool drawLine, bool drawMean) => () => { part = Part.Asked; guide = double.NaN; data = with.ToArray(); line = drawLine; squares = false; mean = drawMean; if (data.Length > 0) Fit(); Message = say; };

        void Ask()
        {
            (double x, double y)[] c; double u, v, r; do { c = Make(10, false); (u, v, r) = StatisticsTool.Line(c); } while (Math.Abs(v) < 2.2 || Math.Abs(r) > 0.955 || Math.Abs(Math.Abs(r) - 0.9) < 0.01); double mx = c.Average(p => p.x), my = c.Average(p => p.y);
            string pairs = string.Join(", ", c.Select(p => $"({Num(p.x)}\u00a0;\u00a0{Num(p.y)})")); int at = Enumerable.Range((int)c.Min(p => p.x) + 1, (int)(c.Max(p => p.x) - c.Min(p => p.x)) - 1).Where(x => c.All(p => p.x != x)).OrderBy(_ => Random.Next()).First(); double value = u + v * at; Question own; double Shown(double t) => (double)Math.Round((decimal)t, 2, MidpointRounding.AwayFromZero);        // the rounding that the learner sees
            var turned = StatisticsTool.Line(c.Select(p => (p.y, p.x)).ToArray());
            Questions.Add(new Question
            {
                Concept = "What the least squares line does", Marks = 2, Level = 2, Ask = "Use your table. Which conjecture is true for the least squares line?",
                Options = new[] { "It passes through the mean point `(bar(x) ; bar(y))`", "It passes through the first and the last point", "It passes through as many points as possible", "It must have the same number of points above it and below it" },
                Slips = { new Slip { Option = 1, Code = "line-first-last", Help = "Look at the least squares line in the scene. Does it touch those two points?" }, new Slip { Option = 2, Code = "line-most-points", Help = "The least squares line may miss every point. What was made as small as possible?" }, new Slip { Option = 3, Code = "line-halves", Help = "The number of points on each side doesn't count, but the squares of their distances do." } },
                Why = "The sum of the squares is as small as possible, and then the line passes exactly through M. In your table the last column is 0 for this line.",
                Show = () => { Lines(); Message = "Compare your lines. What does the line with the smallest sum do at M?"; }
            });
            Questions.Add(new Question
            {
                Concept = "The mean point", Marks = 2, Level = 1, Ask = $"A coffee seller works on the same beach front. For ten days, the pairs (temperature in °C ; cups sold) are {pairs}. Calculate the coordinates of the mean point.",
                Reply = Reply.Point(Point(mx, my)), Slips = { new Slip { Code = "medians-for-means", Typed = () => Point(StatisticsTool.Median(c.Select(p => p.x)) + (StatisticsTool.Median(c.Select(p => p.x)) == mx ? 1 : 0), StatisticsTool.Median(c.Select(p => p.y)) + (StatisticsTool.Median(c.Select(p => p.y)) == my ? 1 : 0)), Help = "Use the means, not the medians. Add all the `x`-values and divide by 10. Do the same for `y`." } },
                Working = () => new[] { $"`bar(x) = {Num(c.Sum(p => p.x))}/10 = {Num(mx)}`", $"`bar(y) = {Num(c.Sum(p => p.y))}/10 = {Num(my)}`", $"`M{Point(mx, my)}`" },
                Show = Look("These are the ten days of the coffee seller. Where is the middle of the points?", c, false, false), Prove = Look("M is the mean point.", c, false, true)
            });
            Questions.Add(own = new Question
            {
                Concept = "Equation of the least squares line", Marks = 3, Level = 2, Ask = "Determine the equation of the least squares regression line for the coffee seller. Give `a` and `b` to TWO decimal places.",
                Reply = StatisticsTool.LineReply(() => (u, v)), Slips = { new Slip { Code = "x-and-y-exchanged", Typed = () => "y = " + StatisticsTool.Straight(turned.a, turned.b), Help = "You typed `x` and `y` in the wrong columns. The temperature is `x`." } },
                Working = () => new[] { "Statistics mode for a line: type the ten pairs, `x` first.", $"`a = {Fixed(u, 2)}`", $"`b = {Fixed(v, 2)}`", $"`hat(y) = {StatisticsTool.Straight(u, v)}`" },
                Show = Look("Will the gradient `b` be positive or negative?", c, false, false), Prove = Look("The line passes through M, and it goes down from left to right.", c, true, true)
            });
            Questions.Add(new Question
            {
                Concept = "Correlation coefficient", Marks = 1, Level = 1, Ask = "Write down the correlation coefficient `r` for the coffee seller, to TWO decimal places.",
                Reply = Reply.Rounded(r, 2), Slips = { new Slip { Code = "r-squared", Typed = () => Fixed(r * r, 2), Help = "That is `r^2`. Read `r` itself." } }, Working = () => new[] { "Recall `r` in the same mode as `a` and `b`.", $"`r = {Fixed(r, 2)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Strength and direction", Marks = 2, Level = 2, Ask = "Describe the correlation between the temperature and the number of cups of coffee.",
                Options = new[] { "Strong and negative: on warmer days, fewer cups are sold", "Strong and positive: on warmer days, more cups are sold", "Weak and negative: the points lie far from any line", "There is no correlation, because `r` is less than 0" },
                Slips = { new Slip { Option = 1, Code = "correlation-direction", Help = "Look at the sign of `r`. Does the line go up or down?" }, new Slip { Option = 2, Code = "correlation-strength", Help = "The sign gives the direction. For the strength, see how close `r` is to 1 or to -1.".Replace("-1", "−1") }, new Slip { Option = 3, Code = "negative-means-none", Help = "There is no correlation when `r` is about 0. How far is this `r` from 0?" } },
                Why = $"`r = {Fixed(r, 2)}` lies close to −1, so the correlation is strong. It is negative, so `y` becomes smaller when `x` becomes larger.",
                Show = Look("How close do the points lie to one straight line? Does it go up or down?", c, false, false), Prove = Look("The points lie close to a line that goes down.", c, true, false)
            });
            Questions.Add(new Question
            {
                Concept = "Predicting with the line", Marks = 2, Level = 2, Unit = "cups", Ask = $"Use the least squares line to predict how many cups are sold on a day with a temperature of {at} °C. One or two decimals are fine.",
                Reply = StatisticsTool.About(value, 0.6, 2, "You are close. Use the line with two decimals, and round only at the end.", "a number"),
                Slips = { new Slip { Code = "sign-of-b", Typed = () => Num(u - v * at, 2), Help = "Look at the sign of `b`. It is negative here." } },
                Follow = () => { if (!own.Closed || own.Got > 0) return null; try { var (p, q) = StatisticsLineReply.Read(own.Typed); return StatisticsTool.About(p + q * at, 0.6, 2); } catch (MathError) { return null; } },
                Working = () => new[] { $"`hat(y) = {Fixed(u, 2)} - {Fixed(-v, 2)}({at})`", $"`hat(y) = {Fixed(Shown(u) + Shown(v) * at, 2)}`", $"With all the digits of `a` and `b`, the calculator gives {Fixed(value, 2)}. Both answers are right." },
                Show = Look($"Find {at} °C on the horizontal axis. About how many cups do the points near it have?", c, false, false), Prove = () => { Look("Follow the green line: up from the temperature to the red line, and then across to the number of cups.", c, true, false)(); guide = at; }
            });
            Questions.Add(new Question
            {
                Concept = "What the gradient means", Marks = 1, Level = 2, Ask = $"In the equation of the coffee seller, `b` is about `{Num(v, 1)}`. What does this number say?",
                Options = new[] { $"For every 1 °C that it is warmer, about {Text(-v, 1)} fewer cups are sold", $"At 0 °C, about {Text(-v, 1)} cups are sold", $"For every cup that is sold, it is {Text(-v, 1)} °C colder" },
                Slips = { new Slip { Option = 1, Code = "intercept-for-gradient", Help = "At 0 °C you get `a`." }, new Slip { Option = 2, Code = "gradient-turned", Help = "The gradient is the change in `y` when `x` becomes 1 larger." } }, Why = "The gradient is the change in `y` for each step of 1 in `x`."
            });
            Questions.Add(new Question
            {
                Concept = "Why the line passes through M", Marks = 3, Level = 3, Ask = "For every least squares line, `a = bar(y) - b*bar(x)`. Use this to prove your conjecture: the line passes through `(bar(x) ; bar(y))`. Put the lines in order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { "`hat(y) = a + bx`", "At `x = bar(x)`: `hat(y) = a + b*bar(x)`", "`hat(y) = (bar(y) - b*bar(x)) + b*bar(x)`", "`hat(y) = bar(y)`, so `(bar(x) ; bar(y))` lies on the line" }, Extra = new[] { "`hat(y) = bar(y) - 2b*bar(x)`" } },
                Why = "A point lies on a line when its coordinates make the equation true. The two terms with `b` cancel."
            });
        }
    }
}
