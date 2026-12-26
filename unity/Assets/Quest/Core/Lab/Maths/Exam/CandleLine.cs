using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Eight candles that burned for different times. Each candle stands at its time on the horizontal axis and is drawn on the scale of the
    /// vertical axis, so the tops of the candles are the scatter plot. The table top is the line y = 0, and 100 mm is 5,7 units.
    /// </summary>
    public class CandleLine : MathsProblem
    {
        const string LineInk = "DC2626", PointInk = "0F172A"; const double UX = 1.7, UY = 0.057, End1 = 9, Far = 12, Top = 260;
        (double x, double y)[] data = new (double, double)[0]; double a, b, r, t, p; int worn;                   // the line, its r, the two times that are asked, and the missing millimetres of the ruler
        double A => Shown(a); double B => Shown(b); static double Shown(double v) => (double)Math.Round((decimal)v, 2, MidpointRounding.AwayFromZero);        // as the learner writes them
        double At(double x) => A + B * x; double MX => data.Average(q => q.x); double MY => data.Average(q => q.y);
        Plane plane; readonly Prop[] candles = new Prop[8]; readonly Spot[] dots = new Spot[8]; Prop guess; Outline line, gone; Spot middle; Handle gripL, gripR; LabSlider left, right, hours; bool deep, ghost;
        Question own, draw, predict, strength;

        public override string Id => "exam-statistics-regression";
        public override string Title => "Eight candles";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Find the least squares line for eight candles, draw it, and decide when a prediction can be trusted.";
        public override string[] Problem => new[]
        {
            "During load-shedding, learners in Makhanda light eight new candles of the same kind. They blow each candle out after a different time, and measure how high it still is.",
            "`x` is the time in hours that a candle burned, and `y` is its height in millimetres afterwards.",
            $"The pairs `(x ; y)` are: {string.Join(", ", data.Select(q => $"({Num(q.x)}\u00a0;\u00a0{Num(q.y)})"))}."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 1", "NSC May/June 2024 P2, question 1", "NSC November 2023 P2, question 1" };
        public override string Model => "The candles are as high as the vertical axis says, but they are drawn thinner than they are. Real candles also burn faster in a draught, and so the points don't lie exactly on a line.";
        public override string[] DataSheet => new[] { "`hat(y) = a + bx`", "`b = (sum (x - bar(x))(y - bar(y)))/(sum (x - bar(x))^2)`" };

        protected override void Build()
        {
            for (; ; )
            {
                double high = 215 + Random.Next(26), down = 19 + Random.Next(9) * 0.5; var xs = Enumerable.Range(2, 17).OrderBy(_ => Random.Next()).Take(8).OrderBy(v => v).Select(v => v / 2.0).ToArray();
                data = xs.Select(x => (x, Math.Round(high - down * x + Wobble(17)))).ToArray(); (a, b, r) = StatisticsTool.Line(data); double zero = -a / b;
                if (xs[0] > 2 || xs[7] < 8 || data.Any(q => q.y < 12 || q.y > a - 6) || a > 248 || Math.Abs(r) < 0.95 || Math.Abs(r) > 0.991 || zero < 10 || zero > 11.4) continue;
                var open = Enumerable.Range(4, 12).Select(v => v / 2.0).Where(v => v < xs[7] - 0.6 && v > xs[0] + 0.6 && !xs.Contains(v)).OrderBy(_ => Random.Next()).ToArray(); if (open.Length < 2) continue;
                t = open[0]; p = open[1]; if (Math.Abs(At(p) / A - 0.5) < 0.03 || Math.Abs(t - p) < 1) continue; break;
            }
            worn = 3 + Random.Next(6);
            Scene.Room = "StatisticsExamHall"; plane = new Plane(Scene, 0, 12.5, 0, Top, UX, UY, new V3(-10.6, 9, 0)) { StepX = 1, StepY = 50, BoardAlpha = 0, NameX = "`x` (h)", NameY = "`y` (mm)" };
            Prop Candle() { var c = Scene.Add("StatisticsExamCandle"); c["Flame"].Visible = false; return c; }
            for (int i = 0; i < 8; i++) { candles[i] = Candle(); dots[i] = plane.Spot(PointInk, data[i].x, data[i].y); }
            guess = Candle(); guess["Wax"].Colour = "F87171"; gone = plane.Polygon(LineInk, "F87171"); gone.Dashed = true; gone.Visible = false; line = plane.Line(LineInk); line.Pixels = 4; middle = plane.Spot("1D4ED8", MX, MY, "`(bar(x) ; bar(y))`", 45); middle.Pixels = 6; middle.Name.Colour = "1D4ED8";
            left = Slider("left", "Height of the line at 0 h", 0, Top, 2, 120, "mm"); right = Slider("right", $"Height of the line at {End1} h", 0, Top, 2, 120, "mm");
            hours = Slider("hours", "The red candle burns for", 0, Far, 0.5, 0, "h", () => { ghost = true; deep = At(hours.Value) < 0; });
            gripL = plane.Grip("gripL", "left end of the line", 0, 120, (_, y) => left.Set(Math.Round(y / 2) * 2), 0, LineInk); gripR = plane.Grip("gripR", "right end of the line", End1, 120, (_, y) => right.Set(Math.Round(y / 2) * 2), 0, LineInk);
            Ask(); left.Visible = right.Visible = () => !draw.Closed; gripL.Enabled = gripR.Enabled = () => !draw.Closed; hours.Visible = () => predict.Closed && draw.Closed;
            ReadAfter(strength, "`r`", () => Fixed(r, 2)); ReadAfter(predict, "Height on the line", () => $"{Num(At(hours.Value), 1)} mm at {Num(hours.Value)} h");
            Formula = () => own.Closed ? $"`hat(y) = {StatisticsTool.Straight(a, b)}`" : "`hat(y) = a + bx`"; Message = "Each candle stands at its time. Its top is a point of the scatter plot: go down to read `x`, and to the left to read `y`.";
        }
        double Wobble(int most) => Random.NextDouble() * 2 * most - most;

        protected override void Pose(double dt)
        {
            double low = deep ? -70 : 0; plane.Window(0, 12.5, low, Top); StatisticsTool.Frame(Scene, -13, 11.7, 9 + low * UY - 1.2, 9 + Top * UY + 0.9, 0, 66, 62, 4, 4);
            for (int i = 0; i < 8; i++) Stand(candles[i], data[i].x, data[i].y);
            // A Spot gets its shape only when it is seen in the first step.
            middle.Visible = dt == 0 || draw.Closed; line.Visible = true; if (draw.Closed) line.To((0, At(0)), Under(deep ? -70 : 0)); else line.To((0, left.Value), (End1, right.Value));
            gripL.Visible = gripR.Visible = !draw.Closed; plane.Put(gripL, 0, left.Value); plane.Put(gripR, End1, right.Value);
            double y = At(hours.Value); guess.Visible = ghost && predict.Closed && y > 0; Stand(guess, hours.Value, Math.Max(1, y)); guess["Flame"].Visible = true; guess["Flame"].Move = guess["Wick"].Move;
            gone.Visible = ghost && predict.Closed && y < 0; if (gone.Visible) gone.To((hours.Value - 0.18, 0), (hours.Value + 0.18, 0), (hours.Value + 0.18, y), (hours.Value - 0.18, y));
        }
        /// <summary>The part of the line that is on the plane: it stops where it reaches the lowest height.</summary>
        (double, double) Under(double low) { double x = Math.Min(12.5, (low - A) / B); return (x, At(x)); }
        void Stand(Prop c, double x, double y) { var o = plane.At(x, 0); c.At = new V3(o.X, o.Y, 0.5); c["Wax"].Scale = new V3(1, y * UY, 1); c["Wick"].Move = new V3(0, y * UY, 0); }

        Action Look(string say, double at = -1, bool under = false) => () => { ghost = at >= 0; if (ghost) hours.Value = at; deep = under; Message = say; };

        /// <summary>The line that the learner typed, if it was wrong: later answers may follow from it.</summary>
        (double a, double b)? Mine() { if (own.Closed && own.Got == 0) try { return StatisticsLineReply.Read(own.Typed); } catch (MathError) { } return null; }
        Verdict Drawn()
        {
            bool Near(double l, double g, double h) => Math.Abs(h - l) <= g; bool Fits(double u, double v) => Near(u, 8, left.Value) && Near(u + v * End1, 8, right.Value);
            if (Fits(a, b)) return Verdict.Right(); if (Mine() is (double, double) m && Fits(m.a, m.b)) return Verdict.Right("This is the line of your own equation.");
            bool l = Near(a, 8, left.Value), g = Near(a + b * End1, 8, right.Value), mean = Math.Abs(left.Value + (right.Value - left.Value) * MX / End1 - MY) < 5;
            return l || g ? Verdict.Wrong("one-end-wrong", l ? $"The left end is right. Put `x = {End1}` into your equation for the other end." : "The right end is right. What is the height at `x = 0`?", 0.5)
                : mean ? Verdict.Wrong("only-the-mean-point", "Your line passes through the mean point, and that is good. But its gradient is not right.", 0.5) : Verdict.Wrong("line-by-eye", $"Don't draw the line by eye. Calculate its height at `x = 0` and at `x = {End1}` from the equation.");
        }

        void Ask()
        {
            var turned = StatisticsTool.Line(data.Select(q => (q.y, q.x)).ToArray()); string T = Num(t), P = Num(p); double left100 = 100 * At(p) / A; double over = At(Far);
            Reply Guess(double u, double v) => StatisticsTool.About(u + v * t, 0.6, 2, "You are close. Use the line with two decimals, and round only at the end.", "a number"); Reply Part(double u, double v) => StatisticsTool.About(100 * (u + v * p) / u, 0.6, 1, "You are close. Round only at the end.", "a number");
            Questions.Add(own = new Question
            {
                Number = "1.1", Concept = "Equation of the least squares line", Marks = 3, Level = 2, Ask = "Determine the equation of the least squares regression line for the data. Give `a` and `b` to TWO decimal places.", Reply = StatisticsTool.LineReply(() => (a, b)),
                Slips = { new Slip { Code = "x-and-y-exchanged", Typed = () => "y = " + StatisticsTool.Straight(turned.a, turned.b), Help = "You typed `x` and `y` in the wrong columns. The time is `x`." } },
                Working = () => new[] { "Statistics mode for a line: type the eight pairs, `x` first.", $"`a = {Fixed(a, 2)}`", $"`b = {Fixed(b, 2)}`", $"`hat(y) = {StatisticsTool.Straight(a, b)}`" },
                Show = Look("Look along the tops of the candles. Do they go up or down? So what sign must `b` have?")
            });
            Questions.Add(draw = new Question
            {
                Number = "1.2", Concept = "Draw the least squares line", Marks = 2, Level = 2, Uses = new[] { "left", "right" }, Ask = "Draw the least squares line on the scatter plot. Drag its two ends in the scene, or use the sliders.",
                Check = Drawn, Solve = () => { left.Value = Math.Round(a / 2) * 2; right.Value = Math.Round((a + b * End1) / 2) * 2; },
Why = $"At `x = 0` the height is {Fixed(A, 2)} mm. At `x = {End1}` it is `{Fixed(A, 2)} - {Fixed(-B, 2)}({End1}) = {Fixed(At(End1), 2)}` mm. The straight line through these two points also passes through the mean point.",
                Show = Look("A line needs only two points. Which two heights can you calculate from your equation?"), Prove = Look("The line passes through the mean point, and close to the tops of all the candles.")
            });
            Questions.Add(predict = new Question
            {
                Number = "1.3", Concept = "Predict with the line", Marks = 2, Level = 2, Unit = "mm", Ask = $"Predict the height of a candle of this kind that burned for {T} hours. Do not round to a whole number.", Reply = Guess(A, B),
                Slips = { new Slip { Code = "sign-of-b", Typed = () => Fixed(A - B * t, 2), Help = "Look at the sign of `b`. Can the candle become higher than a new one?" }, new Slip { Code = "only-the-loss", Typed = () => Fixed(-B * t, 2), Help = "That is how much the candle lost. How high is it now?" } },
                Follow = () => Mine() is (double, double) m ? Guess(m.a, m.b) : null, Working = () => new[] { $"`hat(y) = {Fixed(A, 2)} - {Fixed(-B, 2)}({T})`", $"`hat(y) = {Fixed(At(t), 2)}` mm" },
                Show = Look($"Find {T} h on the horizontal axis. Between which two candles does it lie? That tells you about how large the answer is."), Prove = Look($"The red candle burned for {T} h. Its top lies on the line.", t)
            });
            Questions.Add(strength = new Question
            {
                Number = "1.4", Concept = "Correlation coefficient", Marks = 1, Level = 1, Ask = "Write down the correlation coefficient `r` of the data, to TWO decimal places.", Reply = Reply.Rounded(r, 2),
                Slips = { new Slip { Code = "r-squared", Typed = () => Fixed(r * r, 2), Help = "That is `r^2`. Read `r` itself." }, new Slip { Code = "sign-of-r", Typed = () => Fixed(-r, 2), Help = "The size is right. Now look at the direction of the line." } }, Working = () => new[] { "Recall `r` in the same mode as `a` and `b`.", $"`r = {Fixed(r, 2)}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Is the prediction reliable?", Marks = 2, Level = 2, Ask = "Can you trust your prediction in question 1.3?",
                Options = new[] { $"Yes: `r` is close to −1, and {T} h lies inside the data", "Yes: a least squares line always gives the exact value", "No: `r` is negative, so the correlation is weak", $"No: none of the eight candles burned for exactly {T} hours" },
                Slips = { new Slip { Option = 1, Code = "line-is-exact", Help = "Look at the tops of the candles. Do they all lie on one line?" }, new Slip { Option = 2, Code = "negative-means-weak", Help = "The sign of `r` gives the direction. How far is `r` from 0?" }, new Slip { Option = 3, Code = "needs-same-value", Help = "If that candle was in the data, you would not need a prediction. Where does the time lie: inside the data or outside?" } },
                Why = $"The correlation is very strong, so the points lie close to the line. The times go from {Num(data[0].x)} h to {Num(data[7].x)} h, and {T} h lies between them. This is interpolation.",
                Show = Look("How close do the tops lie to one straight line? And between which times did the learners measure?")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Percentage of the height that is left", Marks = 3, Level = 3, Unit = "%", Ask = $"Use the least squares line. What percentage of the height of a new candle is left after {P} hours? Give ONE decimal place.", Reply = Part(A, B),
                Slips = { new Slip { Code = "percentage-lost", Typed = () => Fixed(100 - left100, 1), Help = "That is the percentage that has burned away." }, new Slip { Code = "part-of-first-candle", Typed = () => Fixed(100 * At(p) / data[0].y, 1), Help = $"The first candle in the list had already burned for {Num(data[0].x)} h. For how long has a new candle burned?" }, new Slip { Code = "height-for-percentage", Typed = () => Fixed(At(p), 1), Help = "That is a height in millimetres. Compare it with the height of a new candle." } },
                Follow = () => Mine() is (double, double) m && Math.Abs(m.a) > 1 ? Part(m.a, m.b) : null,
                Working = () => new[] { $"A new candle has `x = 0`, so its height is `a = {Fixed(A, 2)}` mm.", $"After {P} h: `hat(y) = {Fixed(A, 2)} - {Fixed(-B, 2)}({P}) = {Fixed(At(p), 2)}` mm", $"`{Fixed(At(p), 2)}/{Fixed(A, 2)} * 100 = {Fixed(left100, 1)}`%" },
                Show = Look("For how many hours has a new candle burned? Where does the line meet that time?"), Prove = Look($"Compare the red candle with the place where the line meets the vertical axis. That is the height of a new candle.", p)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Outside the data", Marks = 1, Level = 2, Ask = $"For a candle that burns for {Far} hours, the line gives a height of about {Num(Math.Round(over))} mm. What is the reason for this strange answer?".Replace("about -", "about −"),
                Options = new[] { $"{Far} h lies outside the data. The candle is finished by then, and the pattern does not go on", "The equation must be wrong, because the height of a candle is never negative", "The correlation is too weak to use the line for any prediction", "The candles were not all measured with the same ruler" },
                Slips = { new Slip { Option = 1, Code = "blames-equation", Help = "The equation is right for the times that were measured." }, new Slip { Option = 2, Code = "correlation-strength", Help = "Look at `r` again. It is close to −1." }, new Slip { Option = 3, Code = "blames-measuring", Help = "Nothing in the problem says this." } },
                Why = $"The learners measured from {Num(data[0].x)} h to {Num(data[7].x)} h. Using the line far outside these times is extrapolation. It is not reliable.",
                Show = Look($"Where are the eight candles, and where is {Far} h?"), Prove = Look($"The line goes on under the table. A real candle can't.", Far, true)
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Every value changes by the same amount", Marks = 2, Level = 3, Ask = $"The first {worn} mm of the learners' ruler had broken off. So every height that they wrote down is {worn} mm too large. Write down the equation of the least squares line for the correct heights.",
                Reply = StatisticsTool.LineReply(() => (A - worn, B)), Follow = () => Mine() is (double, double) m ? StatisticsTool.LineReply(() => (m.a - worn, m.b)) : null,
                Slips = { new Slip { Code = "shift-wrong-way", Typed = () => "y = " + StatisticsTool.Straight(A + worn, B), Help = "The heights in the list are too large. Must the correct line lie higher or lower?" }, new Slip { Code = "shifted-gradient", Typed = () => "y = " + StatisticsTool.Straight(A, B - worn), Help = "Every point moves down by the same distance. Does the line become steeper?" }, new Slip { Code = "nothing-changes", Typed = () => "y = " + StatisticsTool.Straight(A, B), Help = $"The gradient stays the same. But every point moves down by {worn} mm." } },
                Working = () => new[] { $"Every point moves down by {worn} mm, and so does the line. The gradient and `r` stay the same.", $"`a = {Fixed(A, 2)} - {worn} = {Fixed(A - worn, 2)}`", $"`hat(y) = {StatisticsTool.Straight(A - worn, B)}`" },
                Show = Look("Think of all eight points moving down by the same distance. What happens to the line through them?")
            });
        }
    }
}
