using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The electricity of 50 flats in two months. Each window of the building is one flat, and the building is as high as the vertical axis: a floor has
    /// 5 flats. When the windows light up from the bottom, class by class, the height of the light is the cumulative frequency. The learner draws the
    /// ogive of July and the histogram of December.
    /// </summary>
    public class FlatsHistogram : MathsProblem
    {
        const int K = 5, First = 100, Width = 100, N = 50, Far = 680; const double UX = 0.0185, UY = 0.2, Base = 2.6; const string CurveInk = "BE123C", BarInk = "1D4ED8", Pale = "93C5FD", LineInk = "475569", LimitInk = "B45309", NewInk = "0F766E";
        static readonly string[] Bands = { "5AA9FF", "3CCB8B", "FFD23F", "FF9640", "F27BB5" }, Letters = { "A", "B", "C", "D", "E", "F" };
        int[] f = new int[K], c = new int[K], g = new int[K], h = new int[K]; double mean, limit, newMean; int percent, supply, from, moved, less, shift; bool right, turned;
        readonly double[] gx = new double[K + 1], gy = new double[K + 1]; Plane plane; Curve graph, later; readonly Spot[] dots = new Spot[K + 1]; readonly Name[] names = new Name[K + 1]; readonly Handle[] grips = new Handle[K + 1], tops = new Handle[K]; readonly Outline[] bars = new Outline[K], links = new Outline[K];
        readonly Shape[] light = new Shape[K]; Outline up, meanLine, limitLine, before; Name meanName, limitName; LabChoice month, point; LabSlider px, py, use, wide; readonly LabSlider[] high = new LabSlider[K]; bool moving;
        enum See { Plain, Two, All, Mean, Limit, Leave, After, Shift }
        See see; Question table, ogive, average, rule, histogram, change, grow;

        public override string Id => "exam-statistics-histogram";
        public override string Title => "Fifty flats";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Complete a cumulative frequency table, draw an ogive and a histogram, and work with the estimated mean when some of the values change.";
        public override string[] Problem => new[]
        {
            $"A building in Sunnyside, Pretoria, has {N} flats with prepaid electricity. The caretaker writes down how many units, `x`, each flat uses in a month.",
            $"JULY: {string.Join(", ", Enumerable.Range(0, K).Select(i => $"{f[i]} flats in the class `{Class(i)}`"))}.",
            $"DECEMBER, counted in another way: {string.Join(", ", Enumerable.Range(0, K).Select(i => $"{h[i]} flats use less than {Edge(i + 1)} units"))}. No flat uses less than {First} units.",
            "In the scene, each window is one flat. The flats that use the least are at the bottom. There are 5 flats on each floor, so the building is as high as the vertical axis next to it."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 2", "NSC May/June 2024 P2, question 2", "NSC May/June 2022 P2, question 1" };
        public override string Model => "In a real building, the flats that use the least are not all at the bottom. We put them in order, so that you can count them. The table does not tell us the exact use of each flat, and so the mean is an estimate.";
        public override string[] DataSheet => new[] { "Estimated mean: `bar(x) = (sum (f * x))/n`, where `x` is the middle of a class" };

        static int Edge(int i) => First + Width * i; static int Middle(int i) => Edge(i) + Width / 2; static string Class(int i) => $"{Edge(i)} <= x < {Edge(i + 1)}";
        static int[] Sums(int[] v) => Enumerable.Range(1, K).Select(i => v.Take(i).Sum()).ToArray(); static double Mean(int[] v) => Enumerable.Range(0, K).Sum(i => v[i] * Middle(i)) / (double)v.Sum();
        int To => from - less / Width; int[] Changed => g.Select((v, i) => i == from ? v - moved : i == To ? v + moved : v).ToArray();

        /// <summary>Frequencies with one hill that add up to 50.</summary>
        int[] Hill(int low, int high)
        {
            for (; ; ) { var v = Enumerable.Range(0, K).Select(_ => Random.Next(low, high + 1)).ToArray(); int t = Array.IndexOf(v, v.Max()); if (v.Sum() == N && v.Count(u => u == v[t]) == 1 && Enumerable.Range(1, K - 1).All(i => i <= t ? v[i] > v[i - 1] : v[i] < v[i - 1])) return v; }
        }

        protected override void Build()
        {
            for (; ; )
            {
                f = Hill(3, 19); int t = Array.IndexOf(f, f.Max()); if (t == 0 || t == K - 1) continue; mean = Mean(f); if (Math.Abs(mean - 350) < 4 || Math.Abs(mean - 350) == Width / 2) continue;
                supply = 900 + 100 * Random.Next(4); percent = 25 + 5 * Random.Next(5); limit = supply * percent / 100.0; double off = Math.Abs(mean - limit); if (off < 14 || off > 45) continue; break;
            }
            for (; ; )
            {
                g = Hill(2, 21); int t = Array.IndexOf(g, g.Max()); right = t <= 1; double m = Mean(g), third = Enumerable.Range(0, K).Sum(i => g[i] * Math.Pow((Middle(i) - m) / Width, 3)); if (t == 2 || (third > 0) != right || Math.Abs(third) < 0.35 * N) continue;
                int k = 0, under = 0; while (under + g[k] < N / 2) under += g[k++]; double median = Edge(k) + Width * (N / 2.0 - under) / g[k]; if ((m > median) != right || Math.Abs(m - median) < 4) continue;       // skewed by every sign that learners use
                less = 100 * (1 + Random.Next(2)); from = 2 + Random.Next(3); moved = 4 + Random.Next(5); if (g[from] < moved + 2 || g.SequenceEqual(f)) continue; newMean = Mean(Changed); break;
            }
            c = Sums(f); h = Sums(g); shift = 60 + 20 * Random.Next(2); for (int i = 0; i <= K; i++) { gx[i] = 50 + 100 * i; gy[i] = 25; }

            Scene.Room = "StatisticsExamFlats"; plane = new Plane(Scene, 0, Far, 0, 54, UX, UY, new V3(-3.4, Base, 0)) { StepX = 100, StepY = 10, BoardAlpha = 0, NameX = "`x`", NameY = "number of flats" };
            for (int i = 0; i < K; i++) { light[i] = Scene.Shape(Bands[i], 1, true); links[i] = plane.Line(LineInk); links[i].Dashed = true; links[i].Pixels = 1.5; }
            before = plane.Polygon(LineInk, null); before.Dashed = true; before.Pixels = 2; for (int i = 0; i < K; i++) bars[i] = plane.Polygon(BarInk, Pale); foreach (var b in bars) { b.Alpha = 0.75; b.Pixels = 2.5; }
            later = plane.Curve(NewInk, u => Smooth(Right, u - shift)); later.From = First + shift; later.To = Edge(K) + shift; later.Dashed = true; graph = plane.Curve(CurveInk, u => Smooth(Mine, u)); graph.Pixels = later.Pixels = 4;
            for (int i = 0; i <= K; i++) { dots[i] = plane.Spot(CurveInk, gx[i], gy[i]); names[i] = plane.Name($"`{Letters[i]}`", 0, 0, 120, CurveInk); }
            up = plane.Line(LimitInk); up.Dashed = true; meanLine = plane.Line(BarInk); limitLine = plane.Line(LimitInk); limitLine.Dashed = true; meanName = plane.Name("", 0, 0, 0, BarInk); limitName = plane.Name("", 0, 0, 0, LimitInk);

            month = Choice("month", "Which drawing do you see?", new[] { "July: ogive", "December: histogram" }, () => see = See.Plain);
            point = Choice("point", "Which point do you move?", Letters, Pick); px = Slider("px", "Move it to the left or right", 0, 650, 50, 50, "units", () => Put(point.Index, px.Value, gy[point.Index])); py = Slider("py", "Move it up or down", 0, N, 1, 25, "flats", () => Put(point.Index, gx[point.Index], py.Value));
            for (int i = 0; i < K; i++) { int k = i; high[i] = Slider("high" + i, $"Height of bar {i + 1}", 0, N, 1, 10, "flats", () => month.Index = 1); high[i].Visible = () => !histogram.Closed && month.Index == 1; }
            wide = Slider("wide", "Width of every bar", 40, 100, 20, 60, "units", () => month.Index = 1); wide.Visible = high[0].Visible;
            use = Slider("use", "July: light the flats that use less than", First, Edge(K), 10, 300, "units", () => { month.Index = 0; see = See.Plain; }); use.Visible = () => ogive.Closed && month.Index == 0; point.Visible = px.Visible = py.Visible = () => !ogive.Closed && month.Index == 0;
            for (int i = 0; i <= K; i++) { int k = i; grips[i] = plane.Grip("p" + i, "point " + Letters[i], gx[i], gy[i], (x, y) => { point.Index = k; Put(k, Math.Round(x / 50) * 50, Math.Round(y)); }, 0, CurveInk); }
            for (int i = 0; i < K; i++) { int k = i; tops[i] = plane.Grip("bar" + i, $"top of bar {i + 1}", Middle(i), 10, (_, y) => high[k].Set(Math.Max(0, Math.Min(N, Math.Round(y)))), 0, BarInk); }
            Ask(); ReadAfter(average, "Mean of July", () => $"about {Num(mean)} units"); Read("Flats with light", () => month.Index == 0 && ogive.Closed && see == See.Plain ? $"{Lit}" : "–");
            Formula = () => change.Closed && month.Index == 1 ? $"`bar(x) = {Num(N * newMean)}/{N} = {Num(newMean)}`" : average.Closed && month.Index == 0 ? $"`bar(x) = {Num(N * mean)}/{N} = {Num(mean)}`" : "`bar(x) = (sum (f * x))/n`";
            Message = "Each window is one flat. The number of units is on the horizontal axis. First complete the table in question 1.1. Then draw the ogive next to the building.";
        }

        // ---- the drawings of the learner
        void Pick() { moving = true; px.Value = gx[point.Index]; py.Value = gy[point.Index]; moving = false; }
        void Put(int i, double x, double y) { if (moving) return; month.Index = 0; gx[i] = Math.Max(px.Min, Math.Min(px.Max, x)); gy[i] = Math.Max(0, Math.Min(N, y)); Pick(); }
        (double x, double y)[] Right => Enumerable.Range(0, K + 1).Select(i => ((double)Edge(i), i == 0 ? 0.0 : c[i - 1])).ToArray();
        (double x, double y)[] Mine => ogive.Closed ? Right : gx.Select((x, i) => (x, y: gy[i])).OrderBy(p => p.x).ThenBy(p => p.y).ToArray();
        /// <summary>A smooth curve through points from left to right. Between two points it never goes higher or lower than they are.</summary>
        static double Smooth((double x, double y)[] all, double u)
        {
            var p = all.GroupBy(q => q.x).Select(q => q.Last()).ToArray(); int n = p.Length - 1; if (n < 1 || u <= p[0].x) return p[0].y; if (u >= p[n].x) return p[n].y;
            double Slope(int i) => (p[i + 1].y - p[i].y) / (p[i + 1].x - p[i].x); double Knot(int i) { if (i == 0) return Slope(0) * 0.5; if (i == n) return Slope(n - 1) * 0.3; double a = Slope(i - 1), b = Slope(i); return a * b <= 0 ? 0 : 2 * a * b / (a + b); }
            int k = 0; while (u > p[k + 1].x) k++; double w = p[k + 1].x - p[k].x, s = (u - p[k].x) / w, v = 1 - s; return p[k].y * (1 + 2 * s) * v * v + p[k + 1].y * s * s * (3 - 2 * s) + Knot(k) * w * s * v * v - Knot(k + 1) * w * s * s * v;
        }
        int Lit => (int)Math.Round(Smooth(Right, use.Value));

        Verdict DrawnOgive()
        {
            var p = Enumerable.Range(0, K + 1).Select(i => (x: gx[i], y: gy[i])).ToArray(); int At(Func<int, int> x, Func<int, int> y) => Enumerable.Range(0, K).Count(i => p.Any(q => q.x == x(i) && Math.Abs(q.y - y(i)) <= 1));
            bool ground = p.Any(q => q.x == First && q.y == 0); int good = At(i => Edge(i + 1), i => c[i]); double part = (ground ? 1 : 0) + (good >= 3 ? 1 : 0); part /= 3; if (ground && good == K) return Verdict.Right();
            if (good == K) return Verdict.Wrong("not-grounded", $"Five points are right. An ogive starts at a cumulative frequency of 0. From which number of units does the first class begin?", 0.67);
            if (At(Middle, i => c[i]) >= 3) return Verdict.Wrong("ogive-at-midpoints", "Your heights are right, but your points stand above the middle of a class. By which number of units have ALL the flats of a class been counted?", part);
            if (At(Edge, i => c[i]) >= 3) return Verdict.Wrong("ogive-at-lower-limits", "Your heights are right, but your points stand above the lower limits. By which number of units have ALL the flats of a class been counted?", part);
            if (At(i => Edge(i + 1), i => f[i]) >= 3 || At(Middle, i => f[i]) >= 3) return Verdict.Wrong("frequency-for-cumulative", "You used the frequencies. An ogive shows the cumulative frequencies of question 1.1.", part);
            return Verdict.Wrong("points-of-ogive", $"{(good == 0 ? "None" : $"{good}")} of the points at the ends of the classes {(good == 1 ? "is" : "are")} right. {(ground ? "The start is right." : "Check where the ogive starts, too.")} Each class needs one point: go to its upper limit, and up to its cumulative frequency.", part);
        }

        Verdict DrawnHistogram()
        {
            int good = Enumerable.Range(0, K).Count(i => Math.Abs(high[i].Value - g[i]) <= 1), sums = Enumerable.Range(0, K).Count(i => Math.Abs(high[i].Value - h[i]) <= 1); bool closed = wide.Value >= Width;
            if (good == K) return closed ? Verdict.Right() : Verdict.Wrong("gaps-in-histogram", "All the heights are right. But there are gaps between your bars. A class ends where the next one begins, so what must the bars of a histogram do?", 0.67);
            double part = good < 2 ? 0 : closed ? 0.67 : 0.34;
            return sums >= 3 ? Verdict.Wrong("cumulative-bars", "These are the cumulative frequencies. A bar shows only the flats of its OWN class. How do you find their number?", part)
                : Verdict.Wrong("heights-of-bars", $"{good} of the 5 bars {(good == 1 ? "has" : "have")} the right height. To find the number of flats in a class, subtract the cumulative frequency before it.", part);
        }

        protected override void Pose(double dt)
        {
            bool small = Scene.ScreenHigh < 400; StatisticsTool.Frame(Scene, -10.7, 10, 1.5, Base + 54 * UY + 0.7, 0, 66, 60, 6, 3);
            if (!turned && ogive.Closed && rule.Closed && !histogram.Closed) { turned = true; month.Index = 1; see = See.Plain; }
            bool july = month.Index == 0, drawn = dt == 0, shifted = see == See.Shift && grow.Closed; plane.StepX = small ? 200 : 100;

            // The windows: some classes in their colours, or the flats up to the line.
            bool line = july && ogive.Closed && see == See.Plain; var now = july ? f : see == See.After && change.Closed ? Changed : g; int classes = see == See.Two ? 2 : see == See.All || see == See.After ? K : 0, start = 0;
            for (int i = 0; i < K; i++) { int many = line ? (i == 2 ? Lit : 0) : i < classes ? now[i] : 0; light[i].Visible = many > 0; if (many > 0) light[i].Boxes(Enumerable.Range(line ? 0 : start, many).Select(Window)); start += now[i]; }
            V3 end = plane.At(use.Value, Smooth(Right, use.Value)); up.Visible = drawn || line; double y = Smooth(Right, use.Value); up.To((use.Value, 0), (use.Value, y), (-0.1 / UX, y), (-1.75 / UX, y));

            bool curve = july || drawn; graph.Visible = curve; var mine = Mine; graph.From = mine[0].x; graph.To = Math.Max(mine[0].x + 1, mine[K].x); later.Visible = drawn || july && shifted;
            for (int i = 0; i <= K; i++) { dots[i].Visible = curve; dots[i].To(ogive.Closed ? mine[i].x : gx[i], ogive.Closed ? mine[i].y : gy[i]); grips[i].Visible = july && !ogive.Closed; plane.Put(grips[i], gx[i], gy[i]); names[i].Visible = grips[i].Visible; names[i].To(gx[i], gy[i]); }
            for (int i = 0; i < K; i++) { links[i].Visible = drawn || july && ogive.Closed && see == See.All; links[i].To((-1.75 / UX, c[i]), (Edge(i + 1), c[i])); }

            double half = histogram.Closed ? Width / 2.0 : wide.Value / 2; for (int i = 0; i < K; i++)
            {
                double top = !histogram.Closed ? high[i].Value : now[i], m = Middle(i); bars[i].Visible = drawn || !july; bars[i].To((m - half, 0), (m - half, top), (m + half, top), (m + half, 0)); bars[i].Inside = classes == K && histogram.Closed ? Bands[i] : see == See.Leave && i == from ? "FFD23F" : Pale;
                tops[i].Visible = !july && !histogram.Closed; plane.Put(tops[i], m, high[i].Value);
            }
            before.Visible = drawn || !july && see == See.After && change.Closed; before.To((Edge(from), 0), (Edge(from), g[from]), (Edge(from + 1), g[from]), (Edge(from + 1), 0));
            bool one = july && average.Closed && (see == See.Mean || see == See.Limit), two = one && rule.Closed && see == See.Limit; meanLine.Visible = drawn || one; meanLine.To((mean, 0), (mean, 53)); meanName.Visible = one; meanName.Text = $"mean {Num(mean)}"; meanName.Side = mean > limit ? 0 : 180; meanName.To(mean, 51);
            limitLine.Visible = drawn || two; limitLine.To((limit, 0), (limit, 53)); limitName.Visible = two; limitName.Text = $"limit {Num(limit)}"; limitName.Side = mean > limit ? 180 : 0; limitName.To(limit, 51);
        }
        static (V3, V3) Window(int n) { double x = -9.7 + n % 5, y = Base + 0.52 + n / 5; return (new V3(x - 0.31, y - 0.3, 0.44), new V3(x + 0.31, y + 0.3, 0.52)); }

        Action Look(string say, int which = 0, See what = See.Plain) => () => { month.Index = which; see = what; turned |= which == 1; Message = say; };

        void Ask()
        {
            Gap Total(int i) { var wrong = new[] { f[i], c[i] + f[i], c[i - 1], c[i] - 2, c[i] + 2, c[i] + 5 }.Where(v => v > 0 && v != c[i]).Distinct().Take(3).Select(v => $"{v}"); return new Gap(new[] { $"{c[i]}" }.Concat(wrong).ToArray()) { Help = $"How many flats use less than {Edge(i + 1)} units? Count this class and ALL the classes before it." }; }
            Questions.Add(table = new Question
            {
                Number = "1.1", Concept = "Cumulative frequency table", Marks = 2, Level = 1, Ask = "Complete the cumulative frequency column for July.",
                Gaps = new Gaps { Heads = new[] { "Units used", "Flats", "Cumulative frequency" }, Rows = Enumerable.Range(0, K).Select(i => $"`{Class(i)}` | {f[i]} | {(i == 0 ? $"{c[0]}" : $"[{i - 1}]")}").ToArray(), All = Enumerable.Range(1, K - 1).Select(Total).ToArray() },
                Why = $"Add the flats of each class to the total before it: {string.Join(" ; ", Enumerable.Range(1, K - 1).Select(i => $"`{c[i - 1]} + {f[i]} = {c[i]}`"))}. The last number is {N}, all the flats.",
                Show = Look($"The blue windows are the flats of the first class. The green windows are the flats of the second class. Which windows use less than {Edge(2)} units?", 0, See.Two), Prove = Look("Each class has its own colour. The height of each colour is the cumulative frequency. The top is the last flat.", 0, See.All)
            });
            Questions.Add(ogive = new Question
            {
                Number = "1.2", Concept = "Draw an ogive", Marks = 3, Level = 2, Uses = new[] { "month", "point", "px", "py" }, Ask = "Draw the ogive (cumulative frequency graph) for July. Drag the points A to F to the right places. You can move them up and down, and also to the left and right. The curve follows them.",
                Check = DrawnOgive, Solve = () => { month.Index = 0; for (int i = 0; i <= K; i++) (gx[i], gy[i]) = Right[i]; Pick(); },
                Why = $"No flat uses less than {First} units, so the ogive starts at `({First} ; 0)`. Then plot each cumulative frequency at the UPPER limit of its class: {string.Join(", ", Enumerable.Range(0, K).Select(i => $"`{Point(Edge(i + 1), c[i])}`"))}. Join the points with a smooth curve.",
                Show = Look($"Think of the class from {Edge(1)} to {Edge(2)} units. At which end of the class have we counted all its flats? And how many flats use less than {First} units?"), Prove = Look("A dashed line goes from the top of each colour to its point on the curve. The point is above the end of the class.", 0, See.All)
            });
            string Products(int[] v) => string.Join(" + ", Enumerable.Range(0, K).Select(i => $"{v[i]}({Middle(i)})")); double plain = Enumerable.Range(0, K).Average(i => Middle(i));
            Questions.Add(average = new Question
            {
                Number = "1.3", Concept = "Estimated mean", Marks = 2, Level = 2, Unit = "units", Ask = "Calculate the estimated mean number of units that a flat used in July.", Reply = Reply.Exact(Num(mean)),
                Slips = { new Slip { Code = "ends-for-midpoints", Typed = () => Num(mean + Width / 2.0), Help = "You used the end of each class. Use the MIDDLE of each class." }, new Slip { Code = "starts-for-midpoints", Typed = () => Num(mean - Width / 2.0), Help = "You used the beginning of each class. Use the MIDDLE of each class." }, new Slip { Code = "divided-by-classes", Typed = () => Num(mean * N / K), Help = "Divide by the number of flats, not by the number of classes." }, new Slip { Code = "forgot-frequencies", Typed = () => Num(plain), Help = "This is the mean of the five midpoints. But there are not equally many flats in the classes." } },
                Working = () => new[] { $"`bar(x) = ({Products(f)})/{N}`", $"`bar(x) = {Num(mean * N)}/{N} = {Num(mean)}` units" },
                Show = Look("We don't know the exact use of a flat. So we say that each flat uses the number of units in the MIDDLE of its class."), Prove = Look("The blue line is the estimated mean.", 0, See.Mean)
            });
            bool safe = mean < limit; string M = Num(mean), L = Num(limit), over = safe ? "less" : "more";
            Questions.Add(rule = new Question
            {
                Number = "1.4", Concept = "Compare the mean with a rule", Marks = 2, Level = 3, Ask = $"The main cable can bring {supply} units a month to each flat. An electrician says that the cable stays cool if the flats use, on average, not more than {percent}% of this. Does the cable stay cool in July? Give the reason.",
                Options = new[] { $"{(safe ? "Yes" : "No")}: the limit is {L} units, and the estimated mean is {over} than this", $"{(safe ? "No" : "Yes")}: the limit is {L} units, and the estimated mean is {over} than this", $"Yes: the estimated mean is less than {supply} units", "You can't say anything, because we don't know the exact use of each flat" },
                Slips = { new Slip { Option = 1, Code = "rule-turned-round", Help = "The limit is right. May the mean be more than the limit, or must it be less?" }, new Slip { Option = 2, Code = "percentage-ignored", Help = $"The flats may use only {percent}% of the {supply} units. How many units is that?" }, new Slip { Option = 3, Code = "estimate-is-useless", Help = "The estimated mean is good enough to compare with the limit." } },
                Why = $"`{percent}/100 * {supply} = {L}` units. The estimated mean is {M} units, and `{M} {(safe ? "<" : ">")} {L}`. So the cable {(safe ? "stays cool" : "does not stay cool")}.",
                Show = Look($"First calculate {percent}% of {supply} units. Then compare it with your answer to question 1.3."), Prove = Look($"The estimated mean is on the {(safe ? "left" : "right")} of the limit.", 0, See.Limit)
            });
            Questions.Add(histogram = new Question
            {
                Number = "1.5", Concept = "Draw a histogram", Marks = 3, Level = 2, Uses = new[] { "month", "high0", "high1", "high2", "high3", "high4", "wide" }, Ask = $"Draw a histogram for December. Read the problem again: it gives the numbers of flats that use less than {Edge(1)}, {Edge(2)}, {Edge(3)}, {Edge(4)} and {Edge(5)} units. Drag the tops of the bars. Set the width of the bars too.",
                Check = DrawnHistogram, Solve = () => { month.Index = 1; wide.Value = Width; for (int i = 0; i < K; i++) high[i].Value = g[i]; },
                Why = $"Subtract to find the frequencies: {g[0]} ; {string.Join(" ; ", Enumerable.Range(1, K - 1).Select(i => $"`{h[i]} - {h[i - 1]} = {g[i]}`"))}. The bars touch, because each class begins where the one before it ends.",
                Show = Look($"The blue windows use less than {Edge(1)} units. The blue and the green windows together use less than {Edge(2)} units. How many flats belong to the second class only?", 1, See.Two), Prove = Look("Each colour in the building is one class. The bar of the same colour shows how many flats have this colour.", 1, See.All)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Skewness from a histogram", Marks = 1, Level = 1, Ask = "Describe the skewness of the data for December.", Options = right ? new[] { Skew(true), Skew(false), Both } : new[] { Skew(false), Skew(true), Both },
                Slips = { new Slip { Option = 1, Code = "skew-direction", Help = "Data is skewed to the side of the longer tail, not to the side of the highest bar." }, new Slip { Option = 2, Code = "skew-symmetrical", Help = "Compare the bars on the two sides of the highest one." } },
                Why = $"The highest bar is on the {(right ? "left" : "right")}, and the bars become lower slowly towards the {(right ? "right" : "left")}. This long tail gives the name.",
                Show = () => Look(histogram.Closed ? "Find the highest bar. On which side of it is the longer tail?" : "Draw the histogram in question 1.5 first. Then look for the longer tail.", 1)()
            });
            double S = Mean(g) * N; int[] n = Changed;
            Questions.Add(change = new Question
            {
                Number = "1.7", Concept = "Values that move to another class", Marks = 4, Level = 3, Unit = "units", Ask = $"In December, {moved} of the flats in the class `{Class(from)}` get solar geysers. Each of these flats then uses {less} units less in a month. The other flats stay the same. Calculate the new estimated mean for December.", Reply = Reply.Exact(Num(newMean)),
                Slips = { new Slip { Code = "old-mean", Typed = () => Num(S / N), Help = $"This is the mean before the solar geysers. Into which class do the {moved} flats move?" }, new Slip { Code = "moved-wrong-way", Typed = () => Num((S + moved * less) / N), Help = "Your flats moved to a higher class. But they use LESS now." }, new Slip { Code = "all-flats-less", Typed = () => Num(S / N - less), Help = $"You took {less} units off for every flat. Only {moved} flats use less." }, new Slip { Code = "counted-twice", Typed = () => Num((S + moved * Middle(To)) / N), Help = $"The {moved} flats come into a new class. They must also leave their old class." }, new Slip { Code = "only-taken-out", Typed = () => Num((S - moved * Middle(from)) / N), Help = $"You took the {moved} flats out of their old class. Now add them to their new class." } },
                Working = () => new[] { $"The {moved} flats move to the class `{Class(To)}`.", $"New frequencies: {string.Join(" ; ", n)}", $"`bar(x) = ({Products(n)})/{N}`", $"`bar(x) = {Num(newMean * N)}/{N} = {Num(newMean)}` units" },
                Show = Look($"{(moved == 1 ? "One flat leaves" : $"{moved} flats leave")} the yellow bar. Each one uses {less} units less. In which bar must you count them now?", 1, See.Leave), Prove = Look($"The dashed line shows the old height of the bar. The {moved} flats are in the class from {Edge(To)} to {Edge(To + 1)} units now. The total is still {N}.", 1, See.After)
            });
            Questions.Add(grow = new Question
            {
                Number = "1.8", Concept = "How an ogive changes when all values grow", Marks = 2, Level = 3, Ask = $"In August it is colder, and every flat uses {shift} units more than in July. How does the ogive of August differ from the ogive of July?",
                Options = new[] { $"The whole curve moves {shift} units to the right", $"The whole curve moves up by {shift}", "The curve starts at the same point, but it goes up to a higher number", $"The curve does not change, because there are still {N} flats" },
                Slips = { new Slip { Option = 1, Code = "shift-up", Help = "The vertical axis shows the number of flats. Are there more flats now?" }, new Slip { Option = 2, Code = "higher-total", Help = $"The last point shows the number of ALL the flats. That is still {N}." }, new Slip { Option = 3, Code = "nothing-changes", Help = "The numbers of flats stay the same. But do the flats still use less than the same number of units?" } },
                Why = $"The number of units is on the horizontal axis. Each point keeps its height, but its number of units is {shift} larger. For example, `({First} ; 0)` moves to `({First + shift} ; 0)`.",
                Show = Look($"Take one point of the ogive. If every flat uses {shift} units more, which of its two coordinates changes?"), Prove = Look("The green dashed curve is the ogive of August. It has the same shape.", 0, See.Shift)
            });
        }
        const string Both = "Symmetrical: both sides look the same"; static string Skew(bool toRight) => toRight ? "Skewed to the right (positively skewed)" : "Skewed to the left (negatively skewed)";
    }
}
