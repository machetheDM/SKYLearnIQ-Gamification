using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The long jumps of two classes in two sand pits. Each jump of 12A has a flag at its distance, and the box and whisker diagrams lie in the sand on
    /// the same scale. Along the plane, x is the distance in cm (100 cm is 6 units), and y goes away from the learner, in units.
    /// </summary>
    public class LongJumpBoxes : MathsProblem
    {
        const int N = 14, NB = 32; const double UX = 0.06, Mid = 299, Left = 150, Right = 470, RowA = 2, RowB = 8.2, Half = 0.75; const string InkA = "C2410C", InkB = "6D28D9", InkC = "0F766E", Limit = "DC2626", Dark = "1E293B";
        double[] jumps = new double[0], mixed = new double[0], a = new double[5], b = new double[5], c = new double[5]; double limit, team; int x, minus1, minus2, minus3, plus0, minus4; bool tailRight;
        double Iqr => a[3] - a[1]; int Far => jumps.Count(v => v > team); int FarB => team == b[1] ? NB * 3 / 4 : NB / 4; double MedianC => c[2];
        enum See { Plain, Limit, Team, Letters, Numbers }
        See see; Plane plane; readonly Prop[] flags = new Prop[N]; readonly LabSlider[] five = new LabSlider[5]; readonly Handle[] grips = new Handle[5]; LabSlider flag; Outline cut; Name cutName; Shape ruler; string rulerKey = ""; readonly Sign[] marks = new Sign[7]; Box boxA, boxB; Name laneB;
        Question median, range, draw;

        /// <summary>One box and whisker diagram in the sand, with a name at each of its five numbers.</summary>
        class Box
        {
            public readonly Outline[] Parts; public readonly Name[] Names; readonly double row, ends; readonly Plane plane;          // the names of the two ends stand this far above the whiskers, or below
            public Box(Plane plane, string ink, string inside, double row, double ends)
            {
                this.plane = plane; this.row = row; this.ends = ends; Parts = new[] { plane.Polygon(ink, inside), plane.Line(ink), plane.Line(ink), plane.Line(ink), plane.Line(ink), plane.Line(ink) }; Parts[0].Alpha = 0.6; Parts[1].Pixels = 4;
                Names = Enumerable.Range(0, 5).Select(i => plane.Name("", 0, row, i == 2 || i % 4 == 0 && ends < 0 ? 270 : 90, ink)).ToArray(); foreach (var n in Names) { n.Pixels = 13.5; n.Fixed = true; }
            }
            public void To(double[] f, string[] words, string ink)
            {
                double u = row - Half, v = row + Half; Parts[0].To((f[1], u), (f[3], u), (f[3], v), (f[1], v)); Parts[1].To((f[2], u), (f[2], v)); Parts[2].To((f[0], row), (f[1], row)); Parts[3].To((f[3], row), (f[4], row)); Parts[4].To((f[0], row - 0.35), (f[0], row + 0.35)); Parts[5].To((f[4], row - 0.35), (f[4], row + 0.35));
                foreach (var p in Parts) p.Colour = ink; for (int i = 0; i < 5; i++) { Names[i].Text = words[i]; Names[i].Colour = ink; Names[i].To(f[i], i % 4 == 0 ? row + ends : i == 2 ? u : v); }
            }
        }

        public override string Id => "exam-statistics-box-plots";
        public override string Title => "Two sand pits";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Draw a box and whisker diagram for one class, read the diagram of another class, and compare the two.";
        public override string[] Problem => new[]
        {
            "The Grade 12 learners of a school near Mthatha try the long jump. Each jump is measured to the nearest 5 cm.",
            $"These are the jumps of the {N} learners of class 12A, in cm: {StatisticsTool.List(mixed)}.",
            $"In the front sand pit, a flag stands at each of these jumps. The orange diagram next to the flags is not right yet: you will draw it in question 1.3.",
            $"In class 12B, {NB} learners jumped. Their flags are gone. The purple box and whisker diagram in the back sand pit shows their jumps, in cm."
        };
        public override string[] PastPapers => new[] { "NSC November 2021 P2, question 1", "NSC November 2024 P2, question 2", "NSC May/June 2026 P2, question 2" };
        public override string Model => "The pits, the flags and the diagrams have the same scale along the ruler. The board where the learners take off is to the left of the picture. Officials measure a real long jump to the nearest centimetre.";
        public override string[] DataSheet => new[] { "Interquartile range: `IQR = Q_3 - Q_1`" };

        int Pick(int low, int high) => low + 5 * Random.Next((high - low) / 5 + 1);
        protected override void Build()
        {
            tailRight = Random.Next(2) == 0;
            for (; ; )
            {
                // 12A: one learner slipped, so the shortest jump is an outlier.
                jumps = Enumerable.Range(0, 200).Select(_ => (double)Pick(255, 430)).Distinct().Take(N - 1).Append(Pick(165, 205)).OrderBy(v => v).ToArray(); a = StatisticsTool.Five(jumps); limit = a[1] - 1.5 * Iqr;
                if (a[2] % 5 != 0 || a[2] - a[1] < 20 || a[3] - a[2] < 20 || a[4] - a[3] < 25 || Iqr > 75 || a[0] > limit - 10 || jumps[1] < limit || a[4] > a[3] + 1.5 * Iqr) continue;
                // 12B: the longer part of the box and the longer whisker are on the same side.
                int near = 30 + 10 * Random.Next(2), far = 60 + 10 * Random.Next(2); var gaps = new double[] { near, near, far, far + 10 * Random.Next(2) }; if (!tailRight) Array.Reverse(gaps); b[0] = 200 + 10 * Random.Next(8); for (int i = 1; i < 5; i++) b[i] = b[i - 1] + gaps[i - 1];
                if (b[4] > 450 || b[3] - b[1] < Iqr + 20 || a[4] - a[0] < b[4] - b[0] + 15 || Math.Abs(a[2] - b[2]) < 15) continue;
                team = Random.Next(2) == 0 ? b[1] : b[3]; if (jumps.Contains(team) || Far < 3 || Far > 11) continue; break;
            }
            do mixed = jumps.OrderBy(_ => Random.Next()).ToArray(); while ((mixed[6] + mixed[7]) / 2 == a[2] || Math.Abs(Array.IndexOf(mixed, a[0]) - 6.5) > 6);
            for (; ; )
            {
                x = 112 + Random.Next(28); c = new double[] { 175 + Random.Next(30), 0, 0, 0, 0 }; c[1] = c[0] + 25 + Random.Next(30); c[2] = c[1] + 25 + Random.Next(30); c[3] = c[2] + 25 + Random.Next(30); c[4] = c[3] + 30 + Random.Next(40);
                plus0 = (int)c[0] - x; minus1 = 2 * x - (int)c[1]; minus2 = 5 * x - 2 * (int)c[2]; minus3 = 3 * x - (int)c[3]; minus4 = 4 * x - (int)c[4]; if (plus0 < 5 || minus1 < 3 || minus2 < 3 || minus3 < 3 || minus4 < 5 || c[4] > 455 || Math.Abs(minus1 - minus3) < 3 || c[3] - c[1] == x || Math.Abs(c[2] - x) < 30) continue; break;
            }

            Scene.Room = "StatisticsExamField"; plane = new Plane(Scene, 118, 482, -1.4, 10.6, UX, 1, new V3(-Mid * UX, 0.05, 0), true) { Axes = false, Grid = false }; ruler = Scene.Shape("A9854F", 1, true);
            for (int i = 0; i < 7; i++) { marks[i] = Scene.Label(i == 6 ? "450 cm" : $"{150 + 50 * i}", 0, 0, 0, 0.2, Dark); marks[i].Pixels = 13; }
            int[] rows = { 0, 2, 1, 3 }; for (int i = 0; i < N; i++) { flags[i] = Scene.Add("StatisticsExamFlag"); flags[i].At = plane.At(jumps[i], 4 + 0.45 * rows[i % 4]); }
            boxA = new Box(plane, InkA, "FDBA74", RowA, -0.35); boxB = new Box(plane, InkB, "C4B5FD", RowB, 0.35); var laneA = plane.Name("12A", 134, 4.3, 0, InkA); laneB = plane.Name("12B", 134, RowB, 0, InkB); laneA.Middle = laneB.Middle = true;
            cut = plane.Line(Limit); cut.Dashed = true; cut.Pixels = 4; cutName = plane.Name("", 0, 0, 0, Limit); cutName.Middle = true;
            string[] ids = { "min", "q1", "m", "q3", "max" }, words = { "shortest jump", "lower quartile", "median", "upper quartile", "longest jump" };
            for (int i = 0; i < 5; i++)
            {
                int k = i; five[i] = Slider(ids[i], $"Your diagram: {words[i]}", Left + 5, Right - 5, 5, 200 + 45 * i, "cm", () => Order(k)); five[i].Visible = () => !draw.Closed;
                grips[i] = plane.Grip("grip" + i, words[i], five[i].Value, RowA, (v, _) => five[k].Set(Math.Max(Left + 5, Math.Min(Right - 5, v))), 5, InkA); grips[i].Enabled = () => !draw.Closed;
            }
            flag = Slider("flag", "Flag, counted from the left", 0, N, 1, 0); flag.Format = v => v == 0 ? "none" : $"{Num(v)}";
            Ask(); Read("This flag", () => flag.Value < 1 ? "–" : $"{Num(jumps[(int)flag.Value - 1])} cm"); ReadAfter(median, "Median of 12A", () => $"{Num(a[2])} cm"); ReadAfter(range, "IQR of 12A", () => $"{Num(Iqr)} cm");
            Formula = () => range.Closed ? $"`IQR = Q_3 - Q_1 = {Num(a[3])} - {Num(a[1])} = {Num(Iqr)}`" : "`IQR = Q_3 - Q_1`"; Message = "The ruler in front shows the distance in cm. Each flag of 12A stands where a jump ended.";
        }
        /// <summary>The five numbers of the learner's diagram stay in order: the one that moves pushes the others.</summary>
        void Order(int k) { for (int i = k + 1; i < 5; i++) five[i].Value = Math.Max(five[i].Value, five[i - 1].Value); for (int i = k - 1; i >= 0; i--) five[i].Value = Math.Min(five[i].Value, five[i + 1].Value); }

        protected override void Pose(double dt)
        {
            // The camera looks down at the pits at an angle, and steps back until the plane fits.
            const double pitch = 52; double sin = Math.Sin(pitch * Math.PI / 180), w = Scene.ScreenWide, h = Scene.ScreenHigh, unit = Math.Max((plane.X1 - plane.X0) * UX * 1.09 / Math.Max(60, w - 12), (plane.Y1 - plane.Y0) * sin * 1.03 / Math.Max(60, h - 122));
            Scene.Look(0, 0, (plane.Y0 + plane.Y1) / 2 + unit / sin, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, pitch); double px = Scene.Pixel;
            string key = $"{px:0.####}"; if (key != rulerKey) { rulerKey = key; ruler.Strips(Enumerable.Range(0, 33).Select(i => (plane.At(150 + 10 * i, 0, 2), plane.At(150 + 10 * i, i % 5 == 0 ? 0.7 : 0.35, 2))).Concat(Enumerable.Range(0, 7).SelectMany(i => new[] { (plane.At(150 + 50 * i, 0.7, 0.2), plane.At(150 + 50 * i, 5.55, 0.2)), (plane.At(150 + 50 * i, 6.25, 0.2), plane.At(150 + 50 * i, 10.15, 0.2)) })), 1.8 * px, plane.Face); }
            for (int i = 0; i < 7; i++) marks[i].At = plane.At(150 + 50 * i, -0.8, 6);

            for (int i = 0; i < N; i++) flags[i]["Cloth"].Colour = i == (int)flag.Value - 1 ? Limit : see == See.Team && jumps[i] > team && teamKnown ? "16A34A" : see == See.Limit && jumps[i] < limit ? Limit : null;
            var mine = draw.Closed ? a : five.Select(s => s.Value).ToArray(); boxA.To(mine, mine.Select(v => Num(v)).ToArray(), InkA); for (int i = 0; i < 5; i++) { grips[i].Visible = !draw.Closed; plane.Put(grips[i], five[i].Value, RowA); }
            bool letters = see == See.Letters, numbers = see == See.Numbers; laneB.Text = letters || numbers ? "12C" : "12B"; laneB.Colour = letters || numbers ? InkC : InkB; boxB.Parts[0].Inside = letters || numbers ? "99F6E4" : "C4B5FD";
            if (letters) boxB.To(new double[] { 180, 250, 312, 374, 440 }, Expressions, InkC); else if (numbers) boxB.To(c, c.Select(v => Num(v)).ToArray(), InkC); else boxB.To(b, b.Select(v => Num(v)).ToArray(), InkB);
            // A line across the sand needs a first shape too, so it is there in the first step.
            bool line = see == See.Limit || see == See.Team; cut.Visible = dt == 0 || line; double to = see == See.Team ? team : limit; cut.To((to, 0.75), (to, see == See.Team ? 10.15 : 5.55)); cutName.Visible = see == See.Limit; cutName.Text = $"limit {Num(limit)}"; cutName.To(to - 40, 5.9);
        }
        bool teamKnown;
        string[] Expressions => new[] { $"`{Poly("x", 1, plus0)}`", $"`{Poly("x", 2, -minus1)}`", $"`({Poly("x", 5, -minus2)})/2`", $"`{Poly("x", 3, -minus3)}`", $"`{Poly("x", 4, -minus4)}`" };

        Action Look(string say, See what = See.Plain, int at = 0, bool known = false) => () => { see = what; flag.Value = at; teamKnown = known; Message = say; };

        Verdict Drawn()
        {
            bool Is(int i, double v) => Math.Abs(five[i].Value - v) < 2.6; bool mid = Is(2, a[2]) || median.Missed && Is(2, median.TypedValue), box = Is(1, a[1]) && mid && Is(3, a[3]), ends = Is(0, a[0]) && Is(4, a[4]);
            if (box && ends) return Verdict.Right();
            if (box) return Verdict.Wrong("whiskers-wrong", "The box is right. Where do the whiskers end? They reach to the shortest and the longest jump.", 0.5);
            return ends ? Verdict.Wrong("box-wrong", $"The whiskers are right. {(mid ? "The line for the median is right too. Check the two quartiles." : "Now check the median and the two quartiles.")}", 0.5) : Verdict.Wrong("diagram-wrong", "Set the five numbers one by one: the shortest jump, `Q_1`, the median, `Q_3` and the longest jump.");
        }

        void Ask()
        {
            string Seven(int from) => StatisticsTool.List(jumps.Skip(from).Take(N / 2)); string T = Num(team), sideLong = tailRight ? "right" : "left"; double middle = a[2]; double wrongQ1 = mixed[3], wrongQ3 = mixed[10];
            Questions.Add(median = new Question
            {
                Number = "1.1", Concept = "Median of an even number of values", Marks = 2, Level = 1, Unit = "cm", Ask = "Determine the median of the jumps of class 12A.", Reply = Reply.Exact(Num(middle)),
                Slips = { new Slip { Code = "not-in-order", Typed = () => Num((mixed[6] + mixed[7]) / 2), Help = "That is the middle of the list as it was written down. Put the jumps in order first." }, new Slip { Code = "one-middle-value", Typed = () => Num(jumps[6]), Help = $"With {N} values, TWO values stand in the middle. What do you do with them?" }, new Slip { Code = "other-middle-value", Typed = () => Num(jumps[7]), Help = $"With {N} values, TWO values stand in the middle. What do you do with them?" } },
                Working = () => new[] { $"In order: {StatisticsTool.List(jumps)}", $"The middle values are number 7 and number 8: `({Num(jumps[6])} + {Num(jumps[7])})/2 = {Num(middle)}` cm" },
                Show = Look($"The flags stand in order, from the shortest jump to the longest. How many of the {N} flags must be on each side of the median?"), Prove = Look("This is flag 7. The median lies halfway between flag 7 and flag 8, with 7 flags on each side.", at: 7)
            });
            Questions.Add(range = new Question
            {
                Number = "1.2", Concept = "Interquartile range", Marks = 3, Level = 2, Unit = "cm", Ask = "Calculate the interquartile range of the jumps of class 12A.", Reply = Reply.Exact(Num(Iqr)),
                Slips = new List<Slip> { new Slip { Code = "range-for-iqr", Typed = () => Num(a[4] - a[0]), Help = "That is the range, from the shortest to the longest jump. The interquartile range uses the two quartiles." }, new Slip { Code = "not-in-order", Typed = () => Num(Math.Abs(wrongQ3 - wrongQ1)), Help = "Put the jumps in order first. Then find the middle of each half." }, new Slip { Code = "gave-q1", Typed = () => Num(a[1]), Help = "That is `Q_1`. You need `Q_3` too." }, new Slip { Code = "gave-q3", Typed = () => Num(a[3]), Help = "That is `Q_3`. You need `Q_1` too." } }.Where(s => s.Code != "not-in-order" || Math.Abs(wrongQ3 - wrongQ1) != Iqr).ToList(),
                Working = () => new[] { $"The first half is {Seven(0)}. Its middle value is `Q_1 = {Num(a[1])}`.", $"The second half is {Seven(N / 2)}. Its middle value is `Q_3 = {Num(a[3])}`.", $"`IQR = {Num(a[3])} - {Num(a[1])} = {Num(Iqr)}` cm" },
                Show = Look("The median cuts the flags into two halves with 7 flags in each. A quartile is the middle of a half."), Prove = Look("This is flag 4, the lower quartile: 3 flags of the first half stand on each side. Flag 11 is the upper quartile.", at: 4)
            });
            Questions.Add(draw = new Question
            {
                Number = "1.3", Concept = "Draw a box and whisker diagram", Marks = 2, Level = 2, Uses = new[] { "min", "q1", "m", "q3", "max" }, Ask = "Draw the box and whisker diagram of class 12A. Drag the five grips of the orange diagram in the scene, or use the sliders.",
                Check = Drawn, Solve = () => { for (int i = 0; i < 5; i++) five[i].Value = a[i]; }, Why = $"The five-number summary of 12A is ({StatisticsTool.List(a)}). The box goes from {Num(a[1])} to {Num(a[3])}, with a line at the median, {Num(a[2])}. The whiskers reach to {Num(a[0])} and {Num(a[4])}.",
                Show = Look("Five numbers make the diagram. Two of them are the ends of the whiskers, and three belong to the box."), Prove = Look("Compare the diagram with the flags next to it. A quarter of the jumps belongs to each whisker, and half of the jumps to the box.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Limit for a small outlier", Marks = 2, Level = 1, Unit = "cm", Ask = $"One learner of 12A slipped and jumped only {Num(a[0])} cm. A small value is an outlier if it is less than `Q_1 - 1.5 * IQR`. Calculate this limit, to test if {Num(a[0])} cm is an outlier.", Reply = Reply.Exact(Num(limit)),
                Slips = { new Slip { Code = "limit-from-the-median", Typed = () => Num(a[2] - 1.5 * Iqr), Help = "You started from the median. Start from the lower quartile." }, new Slip { Code = "limit-on-the-other-side", Typed = () => Num(a[3] + 1.5 * Iqr), Help = "That is the limit for the long jumps. The test is about a very SHORT jump." }, new Slip { Code = "limit-without-quartile", Typed = () => Num(1.5 * Iqr), Help = "That is `1.5 * IQR`. Now subtract it from the lower quartile." }, new Slip { Code = "subtracted-first", Typed = () => Num((a[1] - 1.5) * Iqr), Help = "Multiply first, and then subtract: `Q_1 - (1.5 * IQR)`." } },
                Follow = () => range.Missed && !double.IsNaN(range.TypedValue) ? Reply.Exact(Num(a[1] - 1.5 * range.TypedValue)) : null,
                Working = () => new[] { $"`Q_1 - 1.5 * IQR = {Num(a[1])} - 1.5({Num(Iqr)})`", $"`= {Num(limit)}` cm", $"`{Num(a[0])} < {Num(limit)}`, so the jump of {Num(a[0])} cm is an outlier." },
                Show = Look("The first flag stands far away from the others. Start at the lower quartile and go one and a half box lengths to the left.", at: 1), Prove = Look($"The red line is the limit. Only the jump of {Num(a[0])} cm lies to the left of it.", See.Limit)
            });
            string[] skews = { "Skewed to the right: the box and the whisker are longer on the right side of the median", "Skewed to the left: the box and the whisker are longer on the left side of the median" };
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Skewness from a box and whisker diagram", Marks = 1, Level = 1, Ask = "Describe the skewness of the jumps of class 12B.",
                Options = new[] { skews[tailRight ? 0 : 1], $"Skewed to the {(tailRight ? "left" : "right")}: the median lies closer to the {(tailRight ? "left" : "right")} end", "Symmetrical: there are equally many jumps on both sides of the median" },
                Slips = { new Slip { Option = 1, Code = "skew-direction", Help = "Data is skewed to the side of the longer tail." }, new Slip { Option = 2, Code = "equal-numbers", Help = "There are equally many jumps on both sides of EVERY median. Compare how far they are spread out." } },
                Why = $"From the median to `Q_3` is {Num(b[3] - b[2])} cm, and from `Q_1` to the median is {Num(b[2] - b[1])} cm. The longer tail is on the {sideLong}: the data is {(tailRight ? "positively" : "negatively")} skewed.",
                Show = Look("Look at the purple diagram. On which side of the median are the box and the whisker longer?")
            });
            bool more = b[2] > a[2]; int longPart = tailRight ? 2 : 1, shortPart = 3 - longPart;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Compare two box and whisker diagrams", Marks = 3, Level = 3, Ask = "Compare the diagrams of the two classes. Choose EVERY statement that is true.",
                Options = new[] { $"The median jump of {(more ? "12B" : "12A")} is {Num(Math.Abs(b[2] - a[2]))} cm longer than the median jump of {(more ? "12A" : "12B")}", "The middle half of the jumps lies closer together in 12A than in 12B", "The range of the jumps is larger in 12A than in 12B", $"In 12B, more learners jumped between {Num(b[longPart])} cm and {Num(b[longPart + 1])} cm than between {Num(b[shortPart])} cm and {Num(b[shortPart + 1])} cm", $"The mean jump of 12B is {Num(b[2])} cm" },
                Rights = new[] { 0, 1, 2 }, Slips = { new Slip { Option = 3, Code = "length-is-number", Help = "Each of the four parts of a diagram holds a quarter of the learners. A longer part means that their jumps are more spread out." }, new Slip { Option = 4, Code = "median-is-mean", Help = "The line inside the box is the median. The diagram doesn't show the mean." } },
                Why = $"The medians are {Num(a[2])} cm and {Num(b[2])} cm. The interquartile ranges are {Num(Iqr)} cm in 12A and {Num(b[3] - b[1])} cm in 12B. The ranges are {Num(a[4] - a[0])} cm in 12A and {Num(b[4] - b[0])} cm in 12B. The one outlier makes the range of 12A large, but it doesn't change the box.",
                Show = Look("Compare the lines inside the boxes, the lengths of the boxes, and the distances from end to end.")
            });
            double both = Far + FarB; string part = team == b[1] ? "lower" : "upper", percent = team == b[1] ? "75" : "25";
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Numbers of values from a quartile", Marks = 3, Level = 3, Unit = "learners", Ask = $"All the learners of both classes who jumped farther than {T} cm may train for the athletics team. Nobody in 12B jumped exactly {T} cm. How many learners may train?", Reply = Reply.Exact(Num(both)),
                Slips = new List<Slip> { new Slip { Code = "only-12b", Typed = () => $"{FarB}", Help = "That is the number for 12B. Now count the learners of 12A too." }, new Slip { Code = "wrong-side-of-quartile", Typed = () => $"{Far + NB - FarB}", Help = $"Which part of the learners of 12B lies ABOVE the {part} quartile?" }, new Slip { Code = "percent-as-number", Typed = () => $"{Far + int.Parse(percent)}", Help = $"{percent} is a percentage. Take it of {NB} learners." }, new Slip { Code = "only-12a", Typed = () => $"{Far}", Help = "That is the number for 12A. What does the purple diagram tell you about 12B?" } }.Where(s => s.Typed() != Num(both)).ToList(),
                Working = () => new[] { $"{T} cm is the {part} quartile of 12B, so {percent}% of the learners jumped farther.", $"12B: `{percent}/100 * {NB} = {FarB}` learners", $"12A: {StatisticsTool.List(jumps.Where(v => v > team))} are farther: {Far} learners", $"`{FarB} + {Far} = {Num(both)}` learners" },
                Show = Look($"The red line is at {T} cm. Where does it cross the purple diagram? And which flags stand to the right of it?", See.Team), Prove = Look($"The {Far} green flags are the learners of 12A. In 12B, {(team == b[1] ? "three quarters" : "a quarter")} of the {NB} learners jumped farther than the line.", See.Team, known: true)
            });
            double iqrC = c[3] - c[1], wrongX = iqrC + minus1 + minus3; var e = Expressions;
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "A diagram with an unknown", Marks = 3, Level = 3, Unit = "cm", Ask = $"In the box and whisker diagram of class 12C, the five numbers (in cm) are {string.Join("\u00a0; ", e)}. The interquartile range is {Num(iqrC)} cm. Calculate the median jump of 12C.", Reply = Reply.Exact(Num(MedianC)),
                Slips = { new Slip { Code = "answered-x", Typed = () => $"{x}", Help = "That is `x`. Now use it to find the median." }, new Slip { Code = "lost-brackets", Typed = () => Num((5 * wrongX - minus2) / 2), Help = $"Check the signs. You subtract the whole of `Q_1`: `-({Poly("x", 2, -minus1)}) = {Poly("x", -2, minus1)}`." }, new Slip { Code = "forgot-to-halve", Typed = () => $"{5 * x - minus2}", Help = "The expression for the median is divided by 2." } },
                Working = () => new[] { $"`({Poly("x", 3, -minus3)}) - ({Poly("x", 2, -minus1)}) = {Num(iqrC)}`", $"`{Poly("x", 1, minus1 - minus3)} = {Num(iqrC)}`, so `x = {x}`", $"Median: `(5({x}) - {minus2})/2 = {Num(MedianC)}` cm" },
                Show = Look("The back pit now shows the diagram of 12C, but not to scale. Which two expressions are the ends of the box?", See.Letters), Prove = Look($"With `x = {x}` the diagram is to scale. The box is {Num(iqrC)} cm long.", See.Numbers)
            });
        }
    }
}
