using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Ten watermelons on a table, drawn on one scale, and a board behind them with the scatter plot of their widths and masses. The learner draws the last
    /// four points. One mass was read wrongly, so its point lies far below the others, while its melon looks as large as they do.
    /// </summary>
    public class MelonScatter : MathsProblem
    {
        const int N = 10, Given = 6; const double UX = 1.3, UY = 0.46, Left = 17, Far = 35.5, Top = 5, Base = 8.75; const string PointInk = "0F172A", Own = "BE123C", LineInk = "DC2626", MeanInk = "1D4ED8", LimitInk = "B45309", Pick1 = "0F766E";
        (double x, double y)[] data = new (double, double)[0]; double a, b, r, true0, rTrue, mean, sd, limit; int bad, more, count; bool above;
        double A => Shown(a); double B => Shown(b); static double Shown(double v) => (double)Math.Round((decimal)v, 2, MidpointRounding.AwayFromZero);        // as the learner writes them
        double X0 => data[bad].x; double Y0 => data[bad].y; double Below(double u, double v) => u + v * X0 - Y0; bool Past(double y) => above ? y > limit : y < limit;
        enum See { Plain, Step, Mean, Limit, Gap, Fixed }
        See see; readonly double[] gx = new double[4], gy = new double[4]; Plane plane; readonly Prop[] melons = new Prop[N]; readonly Sign[] tags = new Sign[N]; readonly Spot[] dots = new Spot[N]; readonly Handle[] grips = new Handle[4]; readonly Name[] names = new Name[4];
        Outline line, step, gap, toX, toY, meanLine, limitLine; Name meanName, limitName, stepName, gapName; LabChoice point; LabSlider px, py, melon, repaired; bool moving; Question draw, own, unit, spread, far, stronger;

        public override string Id => "exam-statistics-outlier-line";
        public override string Title => "A stall with watermelons";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Draw a scatter plot, find the least squares line, say what its numbers mean, and decide what one strange point does to the correlation.";
        public override string[] Problem => new[]
        {
            "Kabelo sells watermelons at a stall near Bela-Bela. One morning, Kabelo measures the width of ten watermelons and weighs them to the nearest half kilogram.",
            "`x` is the width of a watermelon in centimetres, and `y` is its mass in kilograms.",
            $"The pairs `(x ; y)` of watermelons 1 to 10 are: {string.Join(", ", data.Select(Pair))}.",
            $"In the scene, the ten watermelons lie on the table in this order. The scatter plot behind them has only the points of watermelons 1 to {Given}. You will draw the last four."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 1", "NSC May/June 2025 P2, question 2", "NSC May/June 2022 P2, question 2", "NSC November 2021 P2, question 2" };
        public override string Model => "All the watermelons are drawn on the same scale. The mass of real watermelons follows a curve, not a straight line: one that is twice as wide is about eight times as heavy. The line is good only for widths like those at the stall.";
        public override string[] DataSheet => new[] { "`hat(y) = a + bx`", "`b = (sum (x - bar(x))(y - bar(y)))/(sum (x - bar(x))^2)`", "`sigma^2 = (sum (x_i - bar(x))^2)/n`" };

        static string Pair((double x, double y) q) => $"({Num(q.x)}\u00a0;\u00a0{Num(q.y)})"; static double Half(double v) => Math.Round(v * 2) / 2;

        protected override void Build()
        {
            for (; ; )
            {
                double slope = 0.9 + 0.05 * Random.Next(5), start = 3 + Random.NextDouble(); var xs = Enumerable.Range(19, 15).OrderBy(_ => Random.Next()).Take(N).ToArray(); data = xs.Select(x => ((double)x, Half(start + slope * (x - 19) + Random.NextDouble() * 1.8 - 0.9))).ToArray(); bad = Given + Random.Next(4);
                true0 = data[bad].y; var rest = data.Where((_, i) => i != bad).ToArray(); var good = StatisticsTool.Line(rest); if (Math.Abs(good.a + good.b * X0 - true0) > 0.4 || xs.Min() > 20 || xs.Max() < 32 || X0 < 25 || X0 > 30) continue; rTrue = StatisticsTool.Line(data).r;
                data[bad].y = true0 - 4.5 - 0.5 * Random.Next(3); (a, b, r) = StatisticsTool.Line(data); if (data.Any(q => q.y < 2.5 || q.y > 19) || r > 0.89 || r < 0.6 || rTrue < 0.95 || rest.Count(q => Math.Abs(q.x - X0) <= 2 && q.y > Y0 + 2.5) < 2) continue;
                if (rest.Count(q => q.y < Y0) < 1 || Below(A, B) < 2.5 || rest.Any(q => A + B * q.x - q.y > Below(A, B) - 1) || Enumerable.Range(0, N).Any(i => i != bad && Math.Abs(data[i].x - X0) <= 1 && i >= Given)) continue;
                var ys = data.Select(q => q.y).ToArray(); mean = ys.Average(); sd = StatisticsTool.Sd(ys); above = Random.Next(2) == 0; limit = above ? mean + sd : mean - sd; count = ys.Count(Past); int other = ys.Count(y => above ? y < mean - sd : y > mean + sd);
                if (count < 1 || count > 3 || other < 1 || ys.Any(y => Math.Abs(y - limit) < 0.12 || Math.Abs(y - 2 * mean + limit) < 0.12) || count == other) continue; break;
            }
            more = 3 + Random.Next(3); for (int i = 0; i < 4; i++) { gx[i] = 19 + 2 * i; gy[i] = 17; }

            Scene.Room = "StatisticsExamStall"; plane = new Plane(Scene, Left, Far, 0, 21, UX, UY, new V3(-26.2 * UX, Base, 0)) { StepX = 1, StepY = 5, BoardAlpha = 0, NameX = "`x`", NameY = "`y`" };
            for (int i = 0; i < N; i++) { melons[i] = Scene.Add("StatisticsExamMelon"); melons[i].Scale = Wide * data[i].x; tags[i] = Scene.Label($"{i + 1}", Place(i), Top - 0.55, -2.8, 0.3, PointInk); tags[i].Pixels = 13; dots[i] = plane.Spot(i < Given ? PointInk : Own, data[i].x, data[i].y); dots[i].Pixels = 5.5; }
            line = plane.Line(LineInk); line.Pixels = 4; step = plane.Line(Pick1); step.Pixels = 4; gap = plane.Line(LimitInk); gap.Pixels = 4; toX = plane.Line(Pick1); toY = plane.Line(Pick1); toX.Dashed = toY.Dashed = true; toX.Pixels = toY.Pixels = 2; meanLine = plane.Line(MeanInk); limitLine = plane.Line(LimitInk); limitLine.Dashed = true;
            meanName = plane.Name("mean", Far - 1.4, 0, 90, MeanInk); limitName = plane.Name("", Far - 1.4, 0, 270, LimitInk); stepName = plane.Name("", 0, 0, 0, Pick1); gapName = plane.Name("", 0, 0, 0, LimitInk);

            melon = Slider("melon", "Look at watermelon", 0, N, 1, 0); melon.Format = v => v == 0 ? "none" : $"{Num(v)}";
            point = Choice("point", "Which point do you move?", new[] { "7", "8", "9", "10" }, Pick); px = Slider("px", "Move it to the left or right", 18, 35, 1, 19, "cm", () => Put(point.Index, px.Value, gy[point.Index])); py = Slider("py", "Move it up or down", 0, 20, 0.5, 17, "kg", () => Put(point.Index, gx[point.Index], py.Value));
            repaired = Slider("repaired", $"Mass of watermelon {bad + 1}", Y0, true0, 0.5, Y0, "kg", () => see = See.Fixed);
            for (int i = 0; i < 4; i++) { int k = i; grips[i] = plane.Grip("p" + i, $"point of watermelon {Given + 1 + i}", gx[i], gy[i], (x, y) => { point.Index = k; Put(k, Math.Round(x), Half(y)); }, 0, Own); names[i] = plane.Name($"{Given + 1 + i}", gx[i], gy[i], 90, Own); }
            Ask(); point.Visible = px.Visible = py.Visible = () => !draw.Closed; repaired.Visible = () => stronger.Closed;
            Read("This watermelon", () => melon.Value < 1 ? "–" : $"{Num(data[Seen].x)} cm, {Num(Pairs[Seen].y)} kg"); ReadAfter(stronger, "Correlation, `r`", () => Fixed(StatisticsTool.Line(Pairs).r, 2));
            Formula = () => { var l = StatisticsTool.Line(Pairs); return own.Closed ? $"`hat(y) = {StatisticsTool.Straight(l.a, l.b)}`" : "`hat(y) = a + bx`"; };
            Message = "Choose a watermelon with the slider. You see its width and its mass, and its point on the scatter plot.";
        }
        const double Wide = 0.066; static double Place(int i) => (i - 4.5) * 2.55; int Seen => (int)melon.Value - 1;
        /// <summary>The ten pairs, with the mass that the last slider gives to the strange watermelon.</summary>
        (double x, double y)[] Pairs => data.Select((q, i) => i == bad && see == See.Fixed && stronger.Closed ? (q.x, repaired.Value) : q).ToArray();

        void Pick() { moving = true; px.Value = gx[point.Index]; py.Value = gy[point.Index]; moving = false; }
        void Put(int i, double x, double y) { if (moving) return; gx[i] = Math.Max(px.Min, Math.Min(px.Max, x)); gy[i] = Math.Max(0, Math.Min(20, y)); Pick(); }

        Verdict Drawn()
        {
            // The points of a scatter plot have no names, so any grip may stand at any of the four pairs.
            int good = Enumerable.Range(Given, 4).Count(i => Enumerable.Range(0, 4).Any(k => gx[k] == data[i].x && Math.Abs(gy[k] - data[i].y) <= 0.5)); if (good == 4) return Verdict.Right();
            int flat = Enumerable.Range(0, 4).Count(k => Enumerable.Range(Given, 4).Any(i => gx[k] == data[i].x));
            return Verdict.Wrong("points-of-scatter-plot", $"{(good == 0 ? "None" : $"{good}")} of your four points {(good == 1 ? "is" : "are")} right. {(flat == 4 ? "All four widths are right. Check the masses, on the vertical axis." : "The first number of a pair is the width: go to the right. The second number is the mass: go up.")}", good >= 2 ? 0.67 : good == 1 ? 0.34 : 0);
        }
        /// <summary>The line that the learner typed, if it was wrong: later answers may follow from it.</summary>
        (double a, double b)? Mine() { if (own.Missed) try { return StatisticsLineReply.Read(own.Typed); } catch (MathError) { } return null; }

        protected override void Pose(double dt)
        {
            bool small = Scene.ScreenHigh < 400, first = dt == 0, plotted = draw.Closed; StatisticsTool.Frame(Scene, -13.7, 13.1, Top - 1, Base + 21 * UY + 0.5, 0, 66, 60, 6, 5); plane.StepX = small ? 2 : 1;
            var now = Pairs; var l = StatisticsTool.Line(now); bool over = see == See.Limit && spread.Closed;
            for (int i = 0; i < N; i++)
            {
                double up = i == Seen ? 0.35 : 0; melons[i].At = new V3(Place(i), Top + up, -1.4); tags[i].Colour = i == Seen ? Pick1 : over && Past(data[i].y) ? LimitInk : PointInk;
                dots[i].Visible = first || i < Given || plotted; dots[i].To(now[i].x, now[i].y); dots[i].Colour = i == Seen ? Pick1 : over && Past(data[i].y) ? LimitInk : i < Given ? PointInk : Own; dots[i].Pixels = i == Seen ? 7.5 : 5.5;
            }
            for (int i = 0; i < 4; i++) { grips[i].Visible = names[i].Visible = !plotted; plane.Put(grips[i], gx[i], gy[i]); names[i].To(gx[i], gy[i]); }
            bool shown = Seen >= 0 && (Seen < Given || plotted); toX.Visible = toY.Visible = first || shown; if (shown) { var q = now[Seen]; toX.To((q.x, 0), q); toY.To((Left, q.y), q); }

            double from = Math.Max(Left + 0.5, -l.a / l.b), to = Far - 0.7; line.Visible = first || own.Closed; line.To((from, l.a + l.b * from), (to, l.a + l.b * to));
            double x1 = data.Min(q => q.x) + 1, x2 = x1 + more, y1 = l.a + l.b * x1, y2 = l.a + l.b * x2; bool stair = own.Closed && see == See.Step; step.Visible = first || stair; step.To((x1, y1), (x2, y1), (x2, y2)); stepName.Visible = stair; stepName.Text = unit.Closed ? $"{more} cm wider, {Num(more * B)} kg heavier" : $"{more} cm wider"; stepName.To((x1 + x2) / 2, y1); stepName.Side = 270;
            double on = l.a + l.b * X0; bool deep = own.Closed && far.Closed && see == See.Gap; gap.Visible = first || deep; gap.To((X0, Y0), (X0, on)); gapName.Visible = deep; gapName.Text = $"{Num(Below(A, B), 1)} kg"; gapName.To(X0, (Y0 + on) / 2);
            bool middle = see == See.Mean || see == See.Limit; meanLine.Visible = first || middle; meanLine.To((Left, mean), (Far - 0.3, mean)); meanName.Visible = middle; meanName.To(Far - 1.4, mean); meanName.Text = spread.Closed ? $"mean {Num(mean)}" : "mean"; meanName.Side = above ? 270 : 90;
            limitLine.Visible = first || over; limitLine.To((Left, limit), (Far - 0.3, limit)); limitName.Visible = over; limitName.To(Far - 1.4, limit); limitName.Text = Fixed(limit, 2); limitName.Side = above ? 90 : 270;
        }

        Action Look(string say, See what = See.Plain, int which = 0) => () => { see = what; melon.Value = which; repaired.Value = what == See.Fixed ? true0 : Y0; Message = say; };

        void Ask()
        {
            string Y = above ? "above" : "below", S = Fixed(sd, 2), L = Fixed(limit, 2), P = Pair(data[bad]); var ys = data.Select(q => q.y).ToArray(); var turned = StatisticsTool.Line(data.Select(q => (q.y, q.x)).ToArray()); int inside = ys.Count(y => Math.Abs(y - mean) < sd), other = ys.Count(y => above ? y < mean - sd : y > mean + sd);
            Questions.Add(draw = new Question
            {
                Number = "1.1", Concept = "Draw a scatter plot", Marks = 3, Level = 2, Uses = new[] { "point", "px", "py" }, Ask = $"Complete the scatter plot. The last four pairs are {string.Join(", ", data.Skip(Given).Select(Pair))}. Drag the points 7 to 10 to the right places in the scene, or use the sliders.",
                Check = Drawn, Solve = () => { for (int i = 0; i < 4; i++) (gx[i], gy[i]) = data[Given + i]; Pick(); },
                Why = $"The width is on the horizontal axis, and the mass is on the vertical axis. For {Pair(data[Given])}, go to {Num(data[Given].x)} cm, and then up to {Num(data[Given].y)} kg. Don't join the points of a scatter plot.",
                Show = Look("This is watermelon 1. The dashed lines go from its point to its width and its mass on the axes.", which: 1), Prove = Look("This is watermelon 7. Move the slider to compare the other points with your drawing.", which: 7)
            });
            Questions.Add(own = new Question
            {
                Number = "1.2", Concept = "Equation of the least squares line", Marks = 3, Level = 2, Ask = "Determine the equation of the least squares regression line for the ten pairs. Give `a` and `b` to TWO decimal places.", Reply = StatisticsTool.LineReply(() => (a, b)),
                Slips = { new Slip { Code = "x-and-y-exchanged", Typed = () => "y = " + StatisticsTool.Straight(turned.a, turned.b), Help = "You typed `x` and `y` in the wrong columns. The width is `x`." } },
                Working = () => new[] { "Statistics mode for a line: type the ten pairs, `x` first.", $"`a = {Fixed(a, 2)}`", $"`b = {Fixed(b, 2)}`", $"`hat(y) = {StatisticsTool.Straight(a, b)}`" },
                Show = Look("Do wider watermelons have a larger or a smaller mass? So what sign must `b` have?"), Prove = Look("The red line is the least squares line. One point lies far below it.")
            });
            Reply More(double v) => StatisticsTool.About(more * v, 0.006 * more, 2, "You are close. Use `b` with two decimals, and round only at the end.", "a number");
            Questions.Add(unit = new Question
            {
                Number = "1.3", Concept = "Meaning of the gradient", Marks = 2, Level = 3, Unit = "kg", Ask = $"One watermelon is {more} cm wider than another one. According to the least squares line, how many kilograms heavier is it?", Reply = More(B),
                Slips = { new Slip { Code = "put-into-equation", Typed = () => Fixed(A + B * more, 2), Help = $"You calculated the mass of a watermelon with a width of {more} cm. The question asks how much the mass GROWS." }, new Slip { Code = "only-one-unit", Typed = () => Fixed(B, 2), Help = $"That is for 1 cm. How much is it for {more} cm?" }, new Slip { Code = "divided-gradient", Typed = () => Fixed(B / more, 2), Help = "The gradient is for 1 cm. Must the answer be smaller or larger than the gradient?" } },
                Follow = () => Mine() is (double, double) m ? More(m.b) : null, Working = () => new[] { $"The gradient says: for each 1 cm in width, the mass grows by {Fixed(B, 2)} kg.", $"`{more} * {Fixed(B, 2)} = {Fixed(more * B, 2)}` kg" },
                Show = () => Look(own.Closed ? $"The green line goes {more} cm to the right, and then up to the red line. Which number of the equation says how steep the red line is?" : "Which number of the equation says how steep the line is?", See.Step)(), Prove = Look($"{more} cm to the right on the red line is {Num(more * B)} kg up. It is the same at each place on the line.", See.Step)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "A y-intercept that makes no sense", Marks = 1, Level = 2, Ask = "Look at the `y`-intercept of the least squares line in question 1.2. Why does it make no sense for watermelons?",
                Options = new[] { "It is the mass of a watermelon with a width of 0 cm. There is no such watermelon, and a mass can't be negative", $"It is the mass of the smallest watermelon at the stall, and that is {Num(ys.Min())} kg", "The least squares line of real data can never have a negative `y`-intercept", "The correlation is too weak to calculate a `y`-intercept" },
                Slips = { new Slip { Option = 1, Code = "intercept-is-smallest", Help = "What is `x` at the `y`-intercept?" }, new Slip { Option = 2, Code = "intercept-not-allowed", Help = "The number is right for the line. But what does it mean for a watermelon?" }, new Slip { Option = 3, Code = "blames-correlation", Help = "Every least squares line has a `y`-intercept. What does it mean for a watermelon?" } },
                Why = $"At the `y`-intercept, `x = 0` and `hat(y) = {Num(A)}` kg. The widths at the stall go from {Num(data.Min(q => q.x))} cm to {Num(data.Max(q => q.x))} cm, and 0 cm lies far outside them.",
                Show = Look("Look at the numbers on the horizontal axis. They don't start at 0. What would a width of 0 cm mean?")
            });
            Questions.Add(spread = new Question
            {
                Number = "1.5", Concept = "More than one standard deviation from the mean", Marks = 4, Level = 3, Ask = $"How many of the ten watermelons have a mass that is MORE than one standard deviation {Y} the mean mass?", Reply = Reply.Exact($"{count}"),
                Slips = new List<Slip> { new Slip { Code = "within-one-sd", Typed = () => $"{inside}", Help = $"You counted the watermelons WITHIN one standard deviation of the mean. Count those that are further {Y}." }, new Slip { Code = "other-side", Typed = () => $"{other}", Help = $"You counted on the wrong side. The question asks for the watermelons {Y} the mean." }, new Slip { Code = "both-sides", Typed = () => $"{N - inside}", Help = $"You counted on both sides. The question asks only for the watermelons {Y} the mean." }, new Slip { Code = "only-from-mean", Typed = () => $"{ys.Count(y => above ? y > mean : y < mean)}", Help = $"You counted all the watermelons {Y} the mean. Go one standard deviation further." } }.GroupBy(s => s.Typed()).Where(g => g.Key != $"{count}").Select(g => g.First()).ToList(),
                Working = () => new[] { $"`bar(y) = {Num(ys.Sum())}/{N} = {Num(mean)}` kg", $"`sigma = {S}` kg", $"One standard deviation {Y} the mean: `{Num(mean)} {(above ? "+" : "-")} {S} = {L}` kg", $"{(above ? "Heavier" : "Lighter")} than {L} kg: {string.Join(" ; ", ys.Where(Past).OrderBy(y => y).Select(y => Num(y)))}. So the answer is {count}." },
                Show = Look($"Use only the masses. The blue line is their mean. How far {Y} it must a point lie before you count it?", See.Mean), Prove = Look($"The orange dashed line is one standard deviation {Y} the mean. The points past this line are orange, and so are the numbers of their watermelons.", See.Limit)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Why a point does not fit the trend", Marks = 1, Level = 2, Ask = $"The point {P} is an outlier. Why does it not fit the trend of the data?",
                Options = new[] { "This watermelon is much lighter than the others with about the same width", "This watermelon has the smallest mass of all", "This watermelon is much wider than all the others", "Its point does not lie exactly on the least squares line" },
                Slips = { new Slip { Option = 1, Code = "outlier-is-smallest", Help = "Is there a watermelon with a smaller mass? And does the point of that one fit the trend?" }, new Slip { Option = 2, Code = "outlier-is-widest", Help = "Compare its width with the other widths." }, new Slip { Option = 3, Code = "must-lie-on-line", Help = "The other points don't lie exactly on the line either." } },
                Why = $"Watermelons with a width near {Num(X0)} cm have a mass of {string.Join(" kg or ", data.Where((q, i) => i != bad && Math.Abs(q.x - X0) <= 2).OrderBy(q => q.x).Select(q => Num(q.y)))} kg. This one has only {Num(Y0)} kg.",
                Show = Look("Compare this watermelon with the others on the table. Then compare its point with the points near the same width.", which: bad + 1)
            });
            Reply Deep(double u, double v) => StatisticsTool.About(Below(u, v), 0.17, 2, "You are close. Use the line with two decimals, and round only at the end.", "a number");
            Questions.Add(far = new Question
            {
                Number = "1.7", Concept = "Distance of a point below the line", Marks = 2, Level = 3, Unit = "kg", Ask = $"How many kilograms less than the least squares line predicts is the mass of the watermelon {P}? Give your answer to TWO decimal places.", Reply = Deep(A, B),
                Slips = { new Slip { Code = "gave-the-prediction", Typed = () => Fixed(A + B * X0, 2), Help = "That is the mass that the line predicts. How far below it is the real point?" }, new Slip { Code = "sign-of-distance", Typed = () => Fixed(-Below(A, B), 2), Help = "The size is right. \"How many kilograms less\" asks for a positive number." } },
                Follow = () => Mine() is (double, double) m && Below(m.a, m.b) > 0.4 ? Deep(m.a, m.b) : null, Working = () => new[] { $"`hat(y) = {Fixed(A, 2)} + {Fixed(B, 2)}({Num(X0)}) = {Fixed(A + B * X0, 2)}` kg", $"`{Fixed(A + B * X0, 2)} - {Num(Y0)} = {Fixed(Below(A, B), 2)}` kg" },
                Show = Look("First use the line to predict the mass for this width. Then compare it with the mass that Kabelo wrote down.", which: bad + 1), Prove = Look("The orange line goes from the point up to the red line. No other point lies so far below the line.", See.Gap)
            });
            Questions.Add(stronger = new Question
            {
                Number = "1.8", Concept = "Correlation after a correction", Marks = 1, Level = 3, Ask = $"Kabelo weighs watermelon {bad + 1} again. Its mass is {Num(true0)} kg, not {Num(Y0)} kg. With the right mass, the correlation between width and mass becomes stronger. What is the reason?",
                Options = new[] { "The point is now close to the line through the other points, so all the points lie closer to one straight line", "The sum of the masses is larger now, and so `r` is larger too", "The line is steeper now, and a steeper line always has a stronger correlation", "There are more points on the scatter plot now" },
                Slips = { new Slip { Option = 1, Code = "larger-numbers-larger-r", Help = "If every mass was 10 kg larger, `r` would stay the same. What does `r` measure?" }, new Slip { Option = 2, Code = "steep-means-strong", Help = "Points can lie close to a line that is not steep. What does `r` measure?" }, new Slip { Option = 3, Code = "more-points", Help = "There are still ten watermelons. Only one point moves." } },
                Why = $"The correlation coefficient `r` tells how close the points lie to a straight line. It goes from {Fixed(r, 2)} to {Fixed(rTrue, 2)}.",
                Show = Look($"Think of the point of watermelon {bad + 1} at {Num(true0)} kg. Is it closer to the other points then, or further away?", which: bad + 1), Prove = Look("The point is at its right mass now, and the line has moved too. Use the slider for this mass, and watch `r`.", See.Fixed, bad + 1)
            });
        }
    }
}
