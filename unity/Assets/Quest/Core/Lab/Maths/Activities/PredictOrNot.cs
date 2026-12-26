using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// When to trust a prediction from a least squares line. Beside the plane stands a maize plant next to a measuring pole, on the same
    /// scale as the vertical axis: 100 cm is 5,5 units. Maize stops growing, but the line goes on.
    /// </summary>
    public class PredictOrNot : MathsActivity
    {
        const string LineInk = "DC2626", SaysInk = "7C3AED", RealInk = "15803D", PointInk = "0F172A", OldInk = "64748B"; const double UX = 1.5, UY = 0.055, Left = -21, Minutes = 8;
        enum Part { Guess, Odd, Soil, Asked }
        Part part; (double x, double y)[] data = new (double, double)[0]; double[] ages, away; double a, b, most, stop, grown; readonly double[] luck = new double[21]; bool shown, trusted, withOdd = true; double la, lb, lr, oldA, oldB, guide = double.NaN; bool line = true, old;
        Plane plane; readonly Spot[] dots = new Spot[10]; Spot real, odd; Outline drawn, without, path; Curve growth; Region band; Handle ageGrip, oddGrip; Prop pole, farmer; readonly Prop[] young = new Prop[2], ripe = new Prop[2]; Sign says, truth; readonly Sign[] metres = new Sign[5]; Name lineName, oldName;
        LabSlider age, oddAge, oddHigh, soil;

        public override string Id => "predict-or-not";
        public override string Title => "Can you trust the line?";
        public override string Topic => MathsTopic.Statistics;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out when a prediction from a least squares line can be trusted, and when it can't. You predict the height of maize plants on a farm near Bothaville.";
        public override string[] Method => new[]
        {
            "Each point is one maize plant: its age `x` in weeks and its height `y` in cm. The red line is the least squares line.",
            "Choose an age. The line says how high the plant should be. Decide first: do you trust the line? Then the real plant is shown.",
            "Record two ages between the youngest and the oldest plant of the data, and two ages outside them. Try 20 weeks too.",
            "Then study one odd plant that the goats have eaten. What does it do to the line and to `r`?",
            "Last, make the soil uneven. The line stays the same, but `r` changes. What happens to your trust?"
        };
        public override (string name, string value)[] Variables => new[] { ("You change", "the age, one odd plant, and the soil"), ("You compare", "what the line says and the real height"), ("You watch", "the correlation coefficient `r`") };
        public override string Model => "The heights are made up, but real maize also grows fast for about three months, and stops when it flowers. Real plants also need rain, sun and good soil.";
        public override string[] DataSheet => new[] { "`hat(y) = a + bx`", "Interpolation: a prediction between the smallest and the largest `x` of the data.", "Extrapolation: a prediction outside the data." };

        double At(double x) => la + lb * x; double Line(double x) => a + b * x; static bool In(double x) => x >= 4 && x <= 11;
        /// <summary>The height of the real plant: close to the line inside the data, slower before it, and no longer growing after it.</summary>
        double Grows(double x) => x < 4 ? Line(4) * Math.Pow(x / 4, 1.7) : x <= 11 ? Line(x) : Line(11) + stop * (1 - Math.Exp(-(x - 11) * b / stop));
        double Real(double x) => Math.Round(Grows(x) * (1 + luck[(int)x]));
        /// <summary>What the line says, rounded as the readings show it.</summary>
        double Says => Math.Round(Line(age.Value), MidpointRounding.AwayFromZero);
        int Rows(bool inside) => Table.Rows.Count(r => In(r[0].Number) == inside); bool Ready => Table.Rows.Count >= Table.Needed;
        static string Weeks(double v) => v == 1 ? "1 week" : $"{(int)v} weeks";
        static string Cm(double v) => $"{Quest.Text.Num(v, 0)} cm";
        double Here => part == Part.Odd ? oddAge.Value : age.Value;

        protected override void Build()
        {
            Scene.Room = "StatisticsMaizeField"; plane = new Plane(Scene, -1.6, 21, -60, 500, UX, UY, new V3(Left, 0, 0)) { StepX = 2, StepY = 100, NameX = "`x` (weeks)", NameY = "`y` (cm)" }; Make();
            band = plane.Region("F59E0B", x => Line(x) + most * soil.Value, 4, 11, 0.22); band.Under = x => Math.Max(0, Line(x) - most * soil.Value);
            growth = plane.Curve(RealInk, Grows); growth.From = 0; growth.To = 20; growth.Dashed = true; growth.Pixels = 2.5; without = plane.Line(OldInk); without.Dashed = true; drawn = plane.Line(LineInk); drawn.Pixels = 4; path = plane.Line(SaysInk); path.Dashed = true;
            for (int i = 0; i < 10; i++) dots[i] = plane.Spot(PointInk, 5, 50); real = plane.Spot(RealInk, 5, 50); real.Pixels = 7; odd = plane.Spot("EA580C", 5, 50, "odd plant", 270); odd.Pixels = 7; odd.Name.Colour = "C2410C"; odd.Name.Pixels = 13;
            lineName = plane.Name("all 11 plants", 5, 50, 180, LineInk); oldName = plane.Name("without it", 5, 50, 0, OldInk); lineName.Pixels = oldName.Pixels = 13;

            pole = Scene.Add("StatisticsPole", 12.6, 0, 2); farmer = Scene.Add("StatisticsFarmer", 22, 0, 4); for (int i = 0; i < 2; i++) { young[i] = Scene.Add("StatisticsMaize", 16.6 + 4 * i, 0, 2.4); ripe[i] = Scene.Add("StatisticsMaizeRipe", 16.6 + 4 * i, 0, 2.4); }
            for (int i = 0; i < 5; i++) { metres[i] = Scene.Label($"{i + 1} m", 11.4, 100 * (i + 1) * UY, 1); metres[i].Card = false; metres[i].Pixels = 11.5; }
            says = Scene.Label("", 16, 0, -0.5); truth = Scene.Label("", 16, 0, -0.5); says.Colour = SaysInk; truth.Colour = RealInk; says.Pixels = truth.Pixels = 12.5;

            age = Slider("age", "Age of the plant", 0, 20, 1, 7, "weeks", () => { if (part == Part.Guess) Hide(); }); age.Visible = () => part == Part.Guess || part == Part.Soil;
            oddAge = Slider("oddage", "Age of the odd plant", 1, 20, 1, 9, "weeks", Fit); oddHigh = Slider("oddhigh", "Height of the odd plant", 0, 480, 5, 40, "cm", Fit); oddAge.Visible = oddHigh.Visible = () => part == Part.Odd && withOdd;
            age.Format = oddAge.Format = Weeks;
            soil = Slider("soil", "How uneven the soil is", 1, 5, 1, 1, "", Fit); soil.Visible = () => part == Part.Soil;
            Button("trust", "I trust the line here", () => Reveal(true), true).Visible = () => part == Part.Guess && !shown; Button("doubt", "I don't trust the line here", () => Reveal(false), true).Visible = () => part == Part.Guess && !shown;
            Button("out", "", () => { withOdd = !withOdd; Fit(); }).Visible = () => part == Part.Odd; ((LabButton)Controls.Last()).Text = () => withOdd ? "Take the odd plant out" : "Put the odd plant back"; ((LabButton)Controls.Last()).Label = "Take the odd plant out";
            Button("odd", "One odd plant", Goats).Visible = () => Ready && part != Part.Odd; Button("uneven", "Uneven soil", Soil).Visible = () => Ready && part != Part.Soil; Button("back", "Back to the predictions", Guess).Visible = () => part != Part.Guess;
            ageGrip = plane.Grip("age", "age of the plant", 7, 0, (x, y) => age.Set(x), 1, SaysInk); ageGrip.Enabled = () => part == Part.Guess || part == Part.Soil; oddGrip = plane.Grip("oddplant", "odd plant", 9, 40, (x, y) => { oddAge.Set(x); oddHigh.Set(y); }, 1, "EA580C"); oddGrip.Enabled = () => part == Part.Odd && withOdd;

            Formula = () => part == Part.Asked ? (line ? $"`hat(y) = {StatisticsTool.Straight(la, lb)}`" : "`hat(y) = a + bx`") : part == Part.Odd ? $"`hat(y) = {StatisticsTool.Straight(la, lb)}`" : $"`hat(y) = {Num(a)} + {Num(b)}(col(FBBF24 ; {Num(age.Value)})) = {Num(Line(age.Value), 1)}`";
            Read("Line says", () => part == Part.Asked ? "?" : Cm(At(Here)));
            Read("Real plant", () => part == Part.Asked || part == Part.Guess && !shown || part == Part.Soil && !In(age.Value) ? "?" : part == Part.Odd ? (withOdd ? Cm(oddHigh.Value) : "–") : part == Part.Soil ? $"{Quest.Text.Num(Low, 0)} to {Cm(High)}" : Cm(Real(age.Value)));
            Read("`r`", () => part == Part.Asked ? "?" : Fixed(lr, 2).Replace("-", "−"));
            Table.Columns = new[] { new Column("Age", "weeks", 0), new Column("Line says", "cm", 0), new Column("Real plant", "cm", 0), new Column("Line is off by", "cm", 0), new Column("In the data?") }; Table.Needed = 4; Table.MaxRows = 8;
            Guess(); Ask();
        }

        /// <summary>Ten plants from 4 to 11 weeks. Their distances from the line add up to 0 in both ways, so that a and b are exact and stay the same when the distances grow.</summary>
        void Make()
        {
            for (; ; )
            {
                b = 22 + Random.Next(9) * 0.5; a = -(28 + Random.Next(25)); var x = Enumerable.Range(4, 8).Select(v => (double)v).Concat(Enumerable.Range(5, 6).OrderBy(_ => Random.Next()).Take(2).Select(v => (double)v)).OrderBy(v => v).ToArray();
                var e = x.Select(v => Wobble(v)).ToArray(); double mx = x.Average(), me = e.Average(), xx = x.Sum(v => (v - mx) * (v - mx)), k = x.Zip(e, (v, w) => (v - mx) * w).Sum() / xx; e = x.Zip(e, (v, w) => w - me - k * (v - mx)).ToArray();
                double size = 0.175 * b * Math.Sqrt(xx / e.Sum(v => v * v)); away = e.Select(v => v * size).ToArray(); most = away.Max(v => Math.Abs(v)); ages = x; stop = 14 + Random.Next(12);
                for (int i = 0; i <= 20; i++) luck[i] = i <= 11 ? Wobble(0.06) : Wobble(0.03);
                if (Line(4) >= 35 && Line(20) <= 480 && Enumerable.Range(0, 10).All(i => Line(x[i]) + 5 * away[i] >= 8 && Line(x[i]) + 5 * away[i] <= 345)) return;
            }
        }
        IEnumerable<(double x, double y)> Plants(double k) => ages.Select((x, i) => (x, Line(x) + k * away[i]));
        double Low => Math.Max(0, Line(age.Value) - most * soil.Value); double High => Line(age.Value) + most * soil.Value;

        void Fit()
        {
            if (part == Part.Asked) return; var p = Plants(part == Part.Soil ? soil.Value : 1).ToList(); old = false; double before = StatisticsTool.Line(p).r;
            if (part == Part.Odd && withOdd) { p.Add((oddAge.Value, oddHigh.Value)); old = true; oldA = a; oldB = b; }
            (la, lb, lr) = StatisticsTool.Line(p); line = true;
            if (part == Part.Odd) Message = withOdd ? $"The goats ate this plant. With it `r = {Fixed(lr, 2)}`, and without it `r = {Fixed(before, 2)}`. Drag the odd plant. Where does it turn the line the most?" : $"Without the odd plant, `r = {Fixed(lr, 2)}` and the line fits the other ten plants again. Leave a point out only if you know the reason, as here: the goats.";
            if (part == Part.Soil) Message = soil.Value == 1 ? "On even soil, all plants of the same age are almost the same height. Now make the soil more uneven." : $"The line is still the same, but now `r = {Fixed(lr, 2)}`. A plant can be up to {Cm(most * soil.Value)} above or below the line. When `r` is farther from 1, a prediction is less certain.";
        }
        void Hide() { shown = false; grown = 0; Message = $"The line says {Cm(Line(age.Value))} at {Weeks(age.Value)}." + (Line(age.Value) < 0 ? " Can a height be less than 0?" : "") + " Do you trust it? Look at the ages of the points first."; }
        void Guess() { part = Part.Guess; Units(false); Fit(); Hide(); if (Ready) Message = "The green curve shows how maize really grows. Where does the line follow it? Go to the questions, or try the odd plant and the uneven soil."; }
        void Goats() { part = Part.Odd; Units(false); withOdd = true; Fit(); }
        void Soil() { part = Part.Soil; Units(false); if (!In(age.Value)) age.Value = 9; Fit(); }
        void Units(bool asked)
        {
            plane.Window(-1.6, 21, asked ? -40 : -60, 500); plane.StepY = asked ? 10 * Minutes : 100; plane.TextY = v => Quest.Text.Num(asked ? v / Minutes : v, 4); plane.NameX = asked ? "`x` (km)" : "`x` (weeks)"; plane.NameY = asked ? "`y` (minutes)" : "`y` (cm)";
        }
        void Reveal(bool trust)
        {
            shown = true; trusted = trust; grown = 0; double off = Math.Abs(Real(age.Value) - Says); bool near = off <= 20;
            Message = $"The real plant is {Cm(Real(age.Value))} high, so the line is {Cm(off)} off. " + (In(age.Value) ? (trust ? "You were right to trust it: there are plants of about this age in the data." : "You could trust it here: there are plants of about this age in the data.")
                : Line(age.Value) < 0 ? "A height can't be less than 0 cm, so here the line makes no sense."
                : near ? "That is close, but it is luck: there is no plant of this age in the data." : trust ? "Look at the ages in the data: is there any plant of this age?" : "You were right not to trust it: no plant of this age is in the data.") + " Record it.";
        }

        protected override Cell[] Measure()
        {
            if (part != Part.Guess) { Message = "Go back to the predictions first."; return null; }
            if (!shown) { Message = "First decide: do you trust the line here?"; return null; }
            if (Table.Rows.Any(r => r[0].Number == age.Value)) { Message = "This age is recorded already. Choose another one."; return null; }
            bool inside = In(age.Value); if (!Ready && Rows(inside) >= 2) { Message = inside ? "You have two ages inside the data. Now choose an age outside: younger than 4 weeks, or older than 11 weeks." : "You have two ages outside the data. Now choose an age from 4 to 11 weeks."; return null; }
            double said = Says; int rows = Table.Rows.Count + 1;
            Message = rows < 4 ? $"Recorded. {(Rows(true) + (inside ? 1 : 0) < 2 ? "Try another age inside the data." : "Now try an age outside the data, such as 20 weeks.")}" : rows == 4 ? "Recorded. Compare the rows: where is the line far off? The green curve shows how maize really grows. Now try the odd plant and the uneven soil." : "Recorded.";
            return new Cell[] { age.Value, said, Real(age.Value), Math.Abs(Real(age.Value) - said), inside ? "yes" : "no" };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            StatisticsTool.Frame(Scene, -23.4, 23.6, part == Part.Asked ? -2.5 : -3.6, 27.8, 0, Scene.ScreenWide < 500 ? 68 : 60, 50, 4, 5); bool asked = part == Part.Asked, small = Scene.ScreenWide < 500; double px = Scene.Pixel; grown = Ease(grown, 1, 3, dt); if (part != Part.Guess) grown = 1;
            var points = asked ? data : Plants(part == Part.Soil ? soil.Value : 1).ToArray(); for (int i = 0; i < 10; i++) { dots[i].Visible = i < points.Length; if (dots[i].Visible) dots[i].To(points[i].x, points[i].y * (asked ? Minutes : 1)); dots[i].Pixels = small ? 4 : 5; }
            double k = asked ? Minutes : 1; drawn.Visible = line; if (line) drawn.To(Clip(la * k, lb * k, 0), Clip(la * k, lb * k, 21)); without.Visible = old; if (old) without.To(Clip(oldA * k, oldB * k, 0), Clip(oldA * k, oldB * k, 21));
            lineName.Visible = old && line; lineName.Text = asked ? "8 deliveries" : "all 11 plants"; oldName.Text = asked ? "all 9" : "without it"; oldName.Visible = old; if (old) { lineName.To(asked ? 13 : 17, (la + lb * (asked ? 13 : 17)) * k); oldName.To(19, (oldA + oldB * 19) * k); lineName.Side = la + lb * 17 > oldA + oldB * 17 ? 120 : 300; oldName.Side = lineName.Side == 120 ? 300 : 120; }
            growth.Visible = part == Part.Guess && Ready; band.Visible = part == Part.Soil; double x = asked && double.IsNaN(guide) ? 0 : asked ? guide : Here, y = At(x);
            bool plants = !asked, ask = part == Part.Guess && !shown; path.Visible = asked ? line && !double.IsNaN(guide) : part != Part.Odd || withOdd;
            if (path.Visible) { if (asked) path.To((x, 0), (x, y * k), (0, y * k)); else path.To((x, 0), (x, y), (21 + (part == Part.Soil ? 13.5 : 7) / UX, y)); }
            ageGrip.Visible = part == Part.Guess || part == Part.Soil; plane.Put(ageGrip, age.Value, 0); odd.Visible = oddGrip.Visible = part == Part.Odd && withOdd; odd.To(oddAge.Value, oddHigh.Value); plane.Put(oddGrip, oddAge.Value, oddHigh.Value);
            real.Visible = part == Part.Guess && shown; real.To(age.Value, Real(age.Value) * grown);

            pole.Visible = plants; foreach (var m in metres) m.Visible = plants; farmer.Visible = plants && part != Part.Soil;
            void Plant(int i, bool on, double high, bool old) { young[i].Visible = on && !old && high > 0; ripe[i].Visible = on && old && high > 0; young[i].Scale = ripe[i].Scale = Math.Max(0.01, high * UY / 10); }
            bool two = part == Part.Soil && In(age.Value); double tall = part == Part.Odd ? oddHigh.Value : part == Part.Soil ? Low : Real(age.Value) * grown;
            Plant(0, plants && !ask && (part != Part.Odd || withOdd) && (part != Part.Soil || two), tall, Here >= 11 && tall > 120); Plant(1, two, High, age.Value >= 11);
            says.Visible = plants && path.Visible; truth.Visible = plants && (part == Part.Guess || part == Part.Odd && withOdd && !small || two);
            // The two labels stand beside the pole, on different sides of the violet line when the heights are close to each other.
            double level = Math.Max(-1.2, y * UY), other = tall * UY, up = y * UY >= other || ask ? 1 : -1, gap = 15 * px, mid = part == Part.Soil ? 18.4 : 17; says.Text = small ? $"line {Cm(y)}" : $"line says {Cm(y)}"; says.At = new V3(mid, level + up * gap, -0.6);
            truth.Text = two ? $"real {Quest.Text.Num(Low, 0)} to {Cm(High)}" : ask ? "real plant: ?" : part == Part.Odd ? $"odd plant {Cm(tall)}" : small ? $"real {Cm(tall)}" : $"real plant {Cm(tall)}";
            double at = two ? -1.7 : ask ? 1.6 : other + (up > 0 ? -gap : gap); if (!two && up > 0 && at < 1.2) at = -1.7; if (!ask && !two && Math.Abs(at - says.At.Y) < 2 * gap) at = says.At.Y - up * 2.1 * gap; truth.At = new V3(mid, at, -0.6);
        }
        (double, double) Clip(double p, double q, double x) { double y = p + q * x, low = plane.Y0, high = plane.Y1; if (y >= low && y <= high || Math.Abs(q) < 1e-9) return (x, Math.Max(low, Math.Min(high, y))); double edge = y < low ? low : high; return (Math.Max(0, Math.Min(21, (edge - p) / q)), edge); }

        // ---- the questions
        void Ask()
        {
            (double x, double y)[] eight, nine; (double x, double y) flat; (double a, double b, double r) good, all;
            for (; ; )
            {
                double start = 5 + Random.Next(6), each = 2 + Random.Next(6) * 0.25; var xs = Enumerable.Range(2, 13).OrderBy(_ => Random.Next()).Take(8).ToArray(); eight = xs.Select(v => ((double)v, Math.Round(start + each * v + Wobble(5)))).ToArray();
                int near = 3 + Random.Next(4); flat = (near, Math.Round(start + each * near + 24 + Random.Next(10))); good = StatisticsTool.Line(eight); nine = eight.Take(3 + Random.Next(4)).ToArray(); nine = nine.Concat(new[] { flat }).Concat(eight.Skip(nine.Length)).ToArray(); all = StatisticsTool.Line(nine);
                if (!xs.Contains(near) && xs.Min() < near && xs.Max() - xs.Min() >= 9 && good.r > 0.955 && good.r < 0.992 && good.a > 3 && all.b < good.b - 0.6 && all.r < 0.75 && all.r > 0.2 && eight.All(p => p.Item2 < 58) && flat.y < 58) break;
            }
            var turned = StatisticsTool.Line(eight.Select(p => (p.y, p.x)).ToArray()); string pairs = string.Join(", ", nine.Select(p => $"({Num(p.x)}\u00a0;\u00a0{Num(p.y)})")); double lowX = eight.Min(p => p.x), highX = eight.Max(p => p.x); int more = 3 + Random.Next(4), far = 45 + 5 * Random.Next(5); double longer = good.b * more; Question own;
            Action Look(string say, (double x, double y)[] with, bool drawLine, bool both = false, double at = double.NaN) => () => { part = Part.Asked; Units(true); data = with; guide = at; line = drawLine; old = both; (la, lb, lr) = StatisticsTool.Line(with.Length == 9 && both ? eight : with); (oldA, oldB, _) = all; Message = say; };
            void Maize(Action open, string say) { open(); Message = say; }

            Questions.Add(own = new Question
            {
                Concept = "The line without the outlier", Marks = 4, Level = 2, Ask = $"A motorbike delivers medicine from a pharmacy in Polokwane. For nine deliveries, the pairs (distance in km ; time in minutes) are {pairs}. On one trip the motorbike had a flat tyre, so that point is an outlier. Leave it out, and determine the equation of the least squares line for the other eight deliveries. Give `a` and `b` to TWO decimal places.",
                Reply = StatisticsTool.LineReply(() => (good.a, good.b)),
                Slips = { new Slip { Code = "outlier-kept", Typed = () => "y = " + StatisticsTool.Straight(all.a, all.b), Help = "This is the line for all nine points. Which delivery took much too long for its distance? Take it out of the list in your calculator." }, new Slip { Code = "x-and-y-exchanged", Typed = () => "y = " + StatisticsTool.Straight(turned.a, turned.b), Help = "You typed `x` and `y` in the wrong columns. The distance is `x`." } },
                Working = () => new[] { $"The outlier is `{Point(flat.x, flat.y)}`: it took far too long for {Num(flat.x)} km.", "Statistics mode for a line: type the other eight pairs, `x` first.", $"`a = {Fixed(good.a, 2)}`", $"`b = {Fixed(good.b, 2)}`", $"`hat(y) = {StatisticsTool.Straight(good.a, good.b)}`" },
                Show = Look("These are the nine deliveries. Which point lies far away from the pattern of the others?", nine, false), Prove = Look("Without the outlier, the line fits the other eight points well.", eight, true)
            });
            Questions.Add(new Question
            {
                Concept = "What an outlier does", Marks = 2, Level = 3, Ask = "Compare the line for all nine deliveries with your line for eight. What happens when the outlier is taken out?",
                Options = new[] { "The line becomes steeper, and `r` moves closer to 1", "The line becomes steeper, and `r` moves closer to 0", "The line becomes less steep, and `r` moves closer to 1", "The line and `r` stay the same, because it is only one point of nine" },
                Slips = { new Slip { Option = 1, Code = "outlier-weakens-r", Help = "The points that are left lie closer to one line. What does that do to `r`?" }, new Slip { Option = 2, Code = "outlier-gradient", Help = "The outlier lies high up on the left side. It lifts the left end of the line. What happens when it is gone?" }, new Slip { Option = 3, Code = "outlier-no-effect", Help = "One point that is far away has a large square, so it pulls the line strongly. Calculate `b` and `r` for all nine points, too." } },
                Why = $"With all nine points, `b = {Fixed(all.b, 2)}` and `r = {Fixed(all.r, 2)}`. Without the outlier, `b = {Fixed(good.b, 2)}` and `r = {Fixed(good.r, 2)}`. The outlier lifted the left end of the line.",
                Show = Look("The outlier is one of these points. To which side does it pull the line?", nine, false), Prove = Look("The dashed line belongs to all nine points. The red line belongs to the eight.", nine, true, true)
            });
            Questions.Add(new Question
            {
                Concept = "Using the gradient", Marks = 2, Level = 3, Unit = "minutes", Ask = $"Customer B lives {more} km farther from the pharmacy than customer A. Use your line: how many minutes longer does the delivery to B take? One or two decimals are fine.",
                Reply = StatisticsTool.About(longer, 0.1, 2, "You are close. Use `b` with two decimals, and round only at the end.", "a number"),
                Slips = { new Slip { Code = "value-for-difference", Typed = () => Num(good.a + longer, 2), Help = $"That is the time for a customer at {more} km. The question asks for the difference between two times, so `a` falls away." }, new Slip { Code = "gradient-only", Typed = () => Num(good.b, 2), Help = $"That is for 1 km more. Here it is {more} km more." } },
                Follow = () => { if (!own.Closed || own.Got > 0) return null; try { return StatisticsTool.About(StatisticsLineReply.Read(own.Typed).b * more, 0.1, 2); } catch (MathError) { return null; } },
                Working = () => new[] { $"The gradient says: each kilometre takes about {Num(good.b, 2)} minutes more.", $"`{more} * {Fixed(good.b, 2)} = {Fixed((double)((decimal)more * Math.Round((decimal)good.b, 2, MidpointRounding.AwayFromZero)), 2)}` minutes", $"With all the digits of `b`, the calculator gives {Fixed(longer, 2)}. Both answers are right." },
                Show = Look("The gradient is the change in `y` when `x` becomes 1 larger. Here `x` is the distance in km.", eight, false)
            });
            Questions.Add(new Question
            {
                Concept = "What the y-intercept means", Marks = 1, Level = 2, Ask = "What does the number `a` in your equation say about the deliveries?",
                Options = new[] { "About how many minutes pass before the motorbike drives off", "About how many minutes each kilometre takes", "How far the motorbike rides in one minute", "The time of the shortest delivery in the list" },
                Slips = { new Slip { Option = 1, Code = "gradient-for-intercept", Help = "That is the gradient `b`." }, new Slip { Option = 2, Code = "intercept-as-speed", Help = "`a` is a value of `y`, so it is a time." }, new Slip { Option = 3, Code = "intercept-as-minimum", Help = "`a` belongs to `x = 0`. No delivery in the list has a distance of 0 km." } },
                Why = "At `x = 0` the motorbike has not moved yet, and the line gives `hat(y) = a`. This is the time to pack the medicine. It is only an estimate, because 0 km lies just outside the data. For the maize, `a` was negative and had no meaning.",
                Show = Look("Where does a line meet the `y`-axis? What is the distance there?", eight, false), Prove = Look("The line meets the `y`-axis at `a`, where the distance is 0 km.", eight, true)
            });
            Questions.Add(new Question
            {
                Concept = "Interpolation", Marks = 2, Level = 2, Ask = "For which distances `x` is a prediction with your line an interpolation? Type an interval with `x`.",
                Reply = Reply.Interval($"{Num(lowX)} <= x <= {Num(highX)}"), Slips = { new Slip { Code = "interpolation-from-zero", Typed = () => $"0 <= x <= {Num(highX)}", Help = "Is there a delivery of 0 km in the list? Look for the smallest distance." }, new Slip { Code = "y-for-x", Typed = () => $"{Num(eight.Min(p => p.y))} <= x <= {Num(eight.Max(p => p.y))}", Help = "Those are the times. The question asks for distances." } },
                Working = () => new[] { $"The smallest distance is {Num(lowX)} km and the largest is {Num(highX)} km.", $"`{Num(lowX)} <= x <= {Num(highX)}`" },
                Show = Look("Interpolation means: between the smallest and the largest `x` of the data.", eight, false)
            });
            Questions.Add(new Question
            {
                Concept = "Extrapolation", Marks = 2, Level = 3, Ask = $"The pharmacy wants to use your line for a customer in another town, {far} km away. What is the best advice?",
                Options = new[] { $"Don't trust it: {far} km lies far outside the data, and the pattern may change there", "Trust it: `r` is close to 1, so the line is right for every distance", "Don't trust it: the correlation is too weak for any prediction", "Trust it: a least squares line has the smallest possible errors" },
                Slips = { new Slip { Option = 1, Code = "strong-r-extrapolation", Help = "`r` describes only the points in the data. The line for the maize also had an `r` close to 1. What happened at 20 weeks?" }, new Slip { Option = 2, Code = "weak-correlation", Help = "Calculate `r` for the eight deliveries. Is it close to 0 or close to 1?" }, new Slip { Option = 3, Code = "least-squares-everywhere", Help = "The squares are the smallest for the points in the data. They say nothing about other places." } },
                Why = $"This is extrapolation. On a long road between towns the motorbike rides faster than in the streets of Polokwane, so the time will probably be shorter than the line says. A value of `r` close to 1 can't help outside the data.",
                Show = Look($"The axis ends at about 20 km. Where would {far} km be?", eight, false), Prove = () => { Maize(Guess, "Think of the maize: the line fits the data, but at 20 weeks it is far too high."); age.Value = 20; shown = true; grown = 0; }
            });
            double Near(double v) => v + Random.Next(4) * 0.01; string strong = Fixed(-Near(0.93), 2), second = Fixed(Near(0.78), 2), weak = Fixed(Near(0.44), 2), none = Fixed(-Near(0.11), 2);
            Questions.Add(new Question
            {
                Concept = "Strength of the correlation", Marks = 1, Level = 2, Ask = "Lines were fitted to four different sets of data. Each line is used for an interpolation. Which value of `r` belongs to the most reliable predictions?",
                Options = new[] { $"`{strong}`", $"`{second}`", $"`{weak}`", $"`{none}`" },
                Slips = { new Slip { Option = 1, Code = "negative-r-weak", Help = "The minus sign only says that the line goes down. Which value is closest to 1 or to −1?" }, new Slip { Option = 2, Code = "r-middle", Help = "The points lie close to the line when `r` is close to 1 or to −1." }, new Slip { Option = 3, Code = "r-near-zero", Help = "When `r` is close to 0, a line says almost nothing about the points." } },
                Why = $"`{strong}` lies closest to −1 or 1, so those points lie closest to their line. The sign gives only the direction.",
                Show = () => Maize(Soil, "Change the soil. When is a prediction more certain: with `r` close to 1, or farther from it?")
            });
            Questions.Add(new Question
            {
                Concept = "Correlation and cause", Marks = 1, Level = 1, Ask = $"In a town in the Western Cape, more cool drinks are sold in the months with more veld fires. The correlation coefficient is `r = {Fixed(Near(0.9), 2)}`. What may you conclude?",
                Options = new[] { "They rise together, but something else, such as hot and dry weather, may cause both", "The veld fires make people buy more cool drinks, because `r` is close to 1", "Selling cool drinks causes veld fires, because `r` is close to 1", "The value of `r` must be wrong, because the two have nothing to do with each other" },
                Slips = { new Slip { Option = 1, Code = "correlation-is-cause", Help = "`r` says only that the two rise together. It can't say why." }, new Slip { Option = 2, Code = "correlation-is-cause", Help = "`r` says only that the two rise together. It can't say why." }, new Slip { Option = 3, Code = "no-cause-no-correlation", Help = "Two things can rise together without causing each other." } },
                Why = "A strong correlation does not prove a cause. In summer the weather is hot and dry: people are thirsty, and the veld burns easily."
            });
        }
    }
}
