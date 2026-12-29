using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A diver whose depth at reading n is T_n = best - a(n - top)^2 metres: a quadratic pattern with a largest value. Readings 2 and 4 are
    /// not known at first, only that reading 4 is some metres deeper than reading 2. They move together in the scene until question 1.2 is closed.
    /// The way down shows after 1.4 and the way up after 1.5, so that the scene does not answer the questions.
    /// </summary>
    public class DiverDepth : MathsProblem
    {
        const string Down = "FBBF24", Up = "F9A8D4", InkDown = "92400E", InkUp = "9D174D", Dot = "FFFFFF", Path = "DBF1FA"; const double Wide = 14, Deep = 45, UnitY = 0.2; const int Most = 13;
        static readonly (int a, int top, int low, int high)[] Plans = { (1, 5, 6, 14), (1, 6, 5, 12), (1, 7, 4, 4), (2, 5, 5, 8) };       // T_1 is from low to high
        int a, top, first, count, again, some, d1, dd, far, cm;            // the pattern, how many readings, and the numbers of 1.5, 1.6 and 1.7
        LabSlider n; Plane plane; Curve path; Outline line, second; Region band; Name lineName, secondName; readonly Spot[] spots = new Spot[Most]; readonly Name[] steps = new Name[Most]; readonly Outline[] sides = new Outline[Most], ups = new Outline[Most];
        Prop diver, turtle, robot; Question wet, rule, deepest, back; double at = 1, clock, edge = double.NaN; bool showSteps, showTurtle, answer; int machine;       // machine: 0 the diver, 1 the first readings of the robot, 2 its last two

        public override string Id => "exam-patterns-diver-depth";
        public override string Title => "A diver at Sodwana Bay";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "A diver goes down to a coral reef and comes up again, and her depths form a quadratic pattern. Find missing terms, the largest term, and terms that are equal.";
        public override string[] Problem => new[]
        {
            "Naledi dives to a coral reef at Sodwana Bay. The dive computer on her arm saves her depth every 2 minutes, until she is back at the boat.",
            $"Her depths, in metres, form a quadratic number pattern. `T_n` is her depth at reading `n`. The first four readings are `{First4}`",
            $"She writes the readings in a book, but water runs over readings 2 and 4. She remembers only that reading 4 was {D(4) - D(2)} m deeper than reading 2."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 2.2", "NSC November 2025 P1, question 3", "NSC May/June 2025 P1, question 3", "NSC November 2024 P1, question 2.2" };
        public override string Model => "A real diver doesn't follow a formula exactly. She also stops for some minutes near the surface before she gets out of the water. The diver, the fish and the boat are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`T_n = an^2 + bn + c`", "second difference `= 2a`", "`n = -b/(2a)` at the turning point", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`" };

        int Best => first + a * (top - 1) * (top - 1); int D(int i) => Best - a * (i - top) * (i - top);
        int B => 2 * a * top; int C => Best - a * top * top; string Rule => Poly("n", -a, B, C);
        string First4 => Row(new[] { $"{D(1)}", "x", $"{D(3)}", $"x + {D(4) - D(2)}" });
        int Seen => back.Closed ? count : deepest.Closed ? top : 4;
        int RobotStep(int i) => d1 + (i - 1) * dd;                       // the first difference between readings i and i + 1 of the robot

        protected override void Build()
        {
            var plan = Plans[Random.Next(Plans.Length)]; (a, top) = (plan.a, plan.top); first = Random.Next(plan.low, plan.high + 1); count = 1; while (D(count + 1) > 0) count++;
            again = Random.Next(2) * 2 + 1; some = Random.Next(2) * 2 + 3; d1 = 3 + Random.Next(6); dd = 1 + Random.Next(2); far = 41 + Random.Next(18); cm = 60 + 10 * Random.Next(5) + Random.Next(9); for (int i = 1; i < far; i++) cm += RobotStep(i);

            Scene.Room = "PatternsExamSea"; diver = Scene.Add("PatternsExamDiver", 0, 0, 0.5); turtle = Scene.Add("PatternsExamTurtle", 0, 0, 0.9); robot = Scene.Add("PatternsExamRobot", 0, 0, 0.5); turtle.Scale = 0.9;
            plane = new Plane(Scene, -0.4, Wide, -Deep, 8, 1, UnitY, new V3(-Wide / 2, 0, 0)) { StepX = 1, StepY = 10, Grid = false, BoardAlpha = 0, NameX = "`n`", NameY = "", TextY = v => v < 0 ? $"{Num(-v)} m" : "" };
            path = plane.Curve(Path, v => -(Best - a * (v - top) * (v - top))); path.Pixels = 2; path.From = 1; line = plane.Line("FDE047"); second = plane.Line("FDE047"); line.Dashed = second.Dashed = true; band = plane.Region("FDE047", _ => 0, 0, Wide, 0.35); lineName = plane.Name("", 0, 0, 90, "713F12"); secondName = plane.Name("", 0, 0, 270, "713F12");
            for (int i = 0; i < Most; i++) { sides[i] = plane.Line(Down); ups[i] = plane.Line(Down); sides[i].Pixels = 1.5; ups[i].Pixels = 5; steps[i] = plane.Name("", 0, 0, 0, InkDown); steps[i].Pixels = 13; }
            for (int i = 0; i < Most; i++) { spots[i] = plane.Spot(Dot, 0, 0, "?", 225); spots[i].Name.Pixels = 14; }
            n = Slider("n", "Reading, `n`", 1, 4, 1, 1, "", Rest); Ask(); Button("steps", "Show the first differences", () => { bool on = !showSteps; Rest(); showSteps = on; }).Text = () => showSteps && machine == 0 ? "Hide the first differences" : "Show the first differences";
            Read("Reading", () => machine > 0 ? "robot" : $"`n = {n.Value}`"); Read("Time", () => machine > 0 ? "–" : $"{2 * n.Value} min"); Read("Depth", () => machine > 0 ? "–" : Text((int)n.Value) + " m");
            Formula = () => machine == 1 ? $"`{Row(RobotStep(1), RobotStep(2), RobotStep(3))}`" : machine == 2 ? $"`T_{far - 1} = {cm} - {Ink(Down, RobotStep(far - 1))} = {cm - RobotStep(far - 1)}`" : !wet.Closed ? $"`{First4}`" : rule.Closed ? $"`T_{n.Value} = {Poly($"({n.Value})", -a, B, C)} = {Ink(Down, D((int)n.Value))}`" : $"`T_{n.Value} = {Ink(Down, D((int)n.Value))}`";
            Message = "Move Naledi from reading to reading. Nobody knows readings 2 and 4 yet, so these two points move up and down together.";
        }
        void Rest() { showSteps = showTurtle = answer = false; machine = 0; edge = double.NaN; }
        string Text(int i) => wet.Closed || i % 2 == 1 ? $"{D(i)}" : i == 2 ? "`x`" : $"`x + {D(4) - D(2)}`";
        /// <summary>The depth of a reading in the picture. Readings 2 and 4 swing about a depth that is not the right one.</summary>
        double Drawn(int i) => wet.Closed || i % 2 == 1 ? D(i) : (D(1) + D(3)) / 2.0 + 3 * Math.Sin(clock * 0.9) + (i == 4 ? D(4) - D(2) : 0);

        /// <summary>The points in the picture now: readings of the diver, or of the robot, whose steps are drawn much larger.</summary>
        (double x, double y)[] Points()
        {
            if (machine == 0) return Enumerable.Range(1, Seen).Select(i => ((double)i, -Drawn(i))).ToArray();
            if (machine == 2) return new[] { (4.0, -12.0), (9.0, -34.0) };
            double y = -8, k = 28.0 / (RobotStep(1) + RobotStep(2) + RobotStep(3)); var all = new List<(double, double)>(); for (int i = 1; i <= 4; i++) { all.Add((3 * i - 1.4, y)); y -= k * RobotStep(i); } return all.ToArray();
        }

        protected override void Pose(double dt)
        {
            clock += dt; n.Max = Seen; var p = Points(); plane.Fill(66, 60, 14); Scene.LowPitch = -10; plane.Axes = plane.Numbers = machine == 0; bool still = showSteps || !double.IsNaN(edge) || answer;
            double goal = machine > 0 ? p.Length : n.Value; at = dt <= 0 ? goal : Math.Abs(goal - at) < 0.002 ? goal : at + Math.Sign(goal - at) * Math.Min(Math.Abs(goal - at), dt * Math.Max(1.2, 2 * Math.Abs(goal - at))); at = Math.Min(p.Length, Math.Max(1, at));

            // The diver or the robot swims from point to point.
            int i0 = Math.Min(p.Length - 1, (int)at); double part = at - i0, x = p[i0 - 1].x, y = p[i0 - 1].y, slope = 0; if (p.Length > 1) { var (q, r) = (p[i0 - 1], p[i0]); x += (r.x - q.x) * part; slope = (r.y - q.y) * UnitY / (r.x - q.x); y = machine == 0 && wet.Closed ? path.F(at) : y + (r.y - q.y) * part; }
            var here = plane.At(x, y); double kick = Math.Sin(clock * 5) * (Math.Abs(goal - at) > 0.01 ? 22 : 8); diver.Visible = machine == 0; robot.Visible = machine > 0; diver.At = new V3(here.X, here.Y, 0.55); robot.At = new V3(here.X, here.Y, 0.55);
            diver.Turn = new V3(0, 0, 0.6 * Math.Atan(slope) * 180 / Math.PI); diver["LegA"].Turn = new V3(0, 0, kick); diver["LegB"].Turn = new V3(0, 0, -kick);
            turtle.Visible = showTurtle && machine == 0; var swim = plane.At(again + 2 + 0.3 * Math.Sin(clock * 0.5), -D(again)); turtle.At = new V3(swim.X, swim.Y + 0.05 * Math.Sin(clock * 1.3), 0.9);

            path.Visible = machine == 0 && wet.Closed; path.To = Seen; bool phone = Scene.ScreenWide < 480;
            for (int i = 0; i < Most; i++)
            {
                var s = spots[i]; bool on = i < p.Length; s.Visible = on; s.Name.Visible = on; bool stair = i + 1 < p.Length && (machine > 0 || showSteps); sides[i].Visible = ups[i].Visible = steps[i].Visible = stair; if (!on) continue;
                s.To(p[i].x, p[i].y); int j = i + 1; bool gold = !double.IsNaN(edge) && D(j) > edge; s.Colour = machine == 0 && gold ? "FDE047" : Dot; s.Pixels = gold ? 7 : 5.5;
                s.Name.Side = machine == 0 && j > top ? 315 : 225; s.Name.Text = machine == 1 ? $"reading {j}" : machine == 2 ? (j == 1 ? $"reading {far - 1}" : $"reading {far}: {cm} cm") : Text(j);
                if (machine == 0 && showSteps && phone && Seen > 8) s.Name.Visible = false;
                if (!stair) continue; var r = p[j]; double change = machine == 1 ? RobotStep(j) : machine == 2 ? RobotStep(far - 1) : D(j + 1) - D(j); string colour = change > 0 ? Down : Up; sides[i].Colour = ups[i].Colour = colour; steps[i].Colour = change > 0 ? InkDown : InkUp;
                sides[i].Points = new[] { p[i], (r.x, p[i].y) }; ups[i].Points = new[] { (r.x, p[i].y), r }; steps[i].To(r.x, (p[i].y + r.y) / 2); steps[i].Side = 0; steps[i].Text = machine == 0 && !wet.Closed ? "?" : (change > 0 ? "+" : "−") + Math.Abs(change) + (machine > 0 ? " cm" : "");
            }
            bool flat = !double.IsNaN(edge) && machine == 0; line.Visible = lineName.Visible = flat || showTurtle || answer; second.Visible = secondName.Visible = band.Visible = answer; double high = answer ? Inner : showTurtle ? D(again) : edge; if (!line.Visible) return;
            line.Points = new[] { (0.0, -high), (Wide - 0.2, -high) }; lineName.To(Wide - 1.6, -high); lineName.Side = answer ? 270 : 90; lineName.Text = answer ? $"`m = {-Inner}`" : showTurtle ? $"{Num(high)} m" : $"`m = {Num(-high)}`"; if (!answer) return;
            second.Points = new[] { (0.0, -(double)Outer), (Wide - 0.2, -Outer) }; secondName.To(Wide - 1.6, -Outer); secondName.Side = 90; secondName.Text = $"`m = {-Outer}`"; band.Top = _ => -Outer; band.Under = _ => -Inner;
        }
        /// <summary>The smallest reading that must stay positive in 1.6, and the largest one that must not.</summary>
        int Inner => D(top + some / 2); int Outer => D(top + some / 2 + 1);

        Action Look(string say, int reading, Action also = null) => () => { Rest(); n.Max = Seen; n.Value = Math.Min(Seen, reading); also?.Invoke(); Message = say; };

        void Ask()
        {
            int t1 = D(1), t3 = D(3), k = D(4) - D(2), x = D(2);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "What makes a pattern quadratic", Marks = 1, Level = 1, Ask = "What is true for every quadratic number pattern, such as Naledi's depths?",
                Options = new[] { "The second differences are equal.", "The first differences are equal.", "Each term is the term before it, times the same number.", "The terms are square numbers." },
                Why = "In a quadratic pattern, the differences between the terms change by the same amount each time: the second differences are equal. Equal first differences make an arithmetic pattern, and the same factor makes a geometric one.",
                Show = Look("Look at the readings that Naledi still has. How do the depths change from one reading to the next?", 1),
                Slips = { new Slip { Option = 1, Code = "arithmetic", Help = "Equal first differences make an arithmetic pattern. Look one step further." }, new Slip { Option = 2, Code = "geometric", Help = "That is a geometric pattern." } }
            });
            Questions.Add(wet = new Question
            {
                Number = "1.2", Concept = "Missing terms of a quadratic pattern", Marks = 4, Level = 2, Ask = "Calculate the value of `x`.", Reply = Whole(x, "x = …"),
                Slips = { new Slip { Code = "treated-as-arithmetic", Typed = () => new Fraction(t1 + t3, 2).ToString(), Help = "You made the first two differences equal. In a quadratic pattern, the second differences are equal." }, new Slip { Code = "gave-reading-4", Typed = () => (x + k).ToString(), Help = "That is reading 4. The question asks for `x`, which is reading 2." } },
                Working = () => new[] { $"First differences: `x - {t1}`; `{t3} - x`; `x + {k} - {t3} = {Shift("x", t3 - k)}`", $"Second differences: `{Exact.Sum((-2, "x"), (t1 + t3, ""))}` and `{Exact.Sum((2, "x"), (k - 2 * t3, ""))}`", $"They are equal: `{Exact.Sum((-2, "x"), (t1 + t3, ""))} = {Exact.Sum((2, "x"), (k - 2 * t3, ""))}`", $"`4x = {4 * x}`, so `x = {x}`" },
                Show = Look("Points 2 and 4 move together, because reading 4 is always the same number of metres deeper. For only one value of `x` do all four points lie on one quadratic pattern. What is equal in a quadratic pattern?", 2), Prove = Look($"With `x = {x}`, the first differences are {D(2) - t1}, {t3 - x} and {D(4) - t3}. Each one is {2 * a} less than the one before it.", 4, () => showSteps = true)
            });
            Questions.Add(rule = new Question
            {
                Number = "1.3", Concept = "General term with a negative second difference", Marks = 3, Level = 2, Ask = "Determine the general term of the pattern in the form `T_n = an^2 + bn + c`.", Reply = InN($"T_n = {Rule}"),
                Follow = () => AlgebraExamParts.After(wet, typed => { double v = Expr.Read(typed.Split('=').Last()).Value; if (!Expr.Real(v) || v != Math.Round(v) || Math.Abs(v) > 500 || 2 * v == t1 + t3) return null; int w = (int)v; var p = new Fraction(t1 - 2 * w + t3, 2); var q = w - t1 - 3 * p; return InN($"T_n = {Poly("n", p, q, t1 - p - q)}"); }),
                Slips = { new Slip { Code = "sign-of-a", Typed = () => Poly("n", a, x - t1 - 3 * a, t1 - (x - t1 - 2 * a)), Help = "The first differences get smaller. What does this say about the sign of the second difference?" }, new Slip { Code = "a-not-halved", Typed = () => Poly("n", -2 * a, x - t1 + 6 * a, t1 - (x - t1 + 4 * a)), Help = "The second difference is `2a`. What is `a`?" }, new Slip { Code = "c-is-first-term", Typed = () => Poly("n", -a, B, t1), Help = "Test your formula with `n = 1`. `T_1` is `a + b + c`, not only `c`." } },
                Working = () => new[] { $"`2a = {-2 * a}`, so `a = {-a}`", $"`3a + b = T_2 - T_1 = {x - t1}`, so `b = {B}`", $"`a + b + c = {t1}`, so `c = {C}`", $"`T_n = {Rule}`" },
                Show = Look("Each yellow step is a first difference. Do the steps get larger or smaller? What does this tell you about `a`?", 4, () => showSteps = true)
            });
            Func<Func<Func<int, double>, double>, Func<Reply>> mine = find => () => AlgebraExamParts.After(rule, typed => { double v = find(Mine(typed)); return Expr.Real(v) && v > 0 && v < 1e4 && v == Math.Round(v) ? Whole((long)v) : null; });
            // The place of the turning point, from three terms of the learner's own formula.
            double Turn(Func<int, double> t) { double p = (t(1) - 2 * t(2) + t(3)) / 2, q = t(2) - t(1) - 3 * p; return p < 0 ? -q / (2 * p) : double.NaN; }
            Questions.Add(deepest = new Question
            {
                Number = "1.4", Concept = "The largest term of a quadratic pattern", Marks = 3, Level = 2, Unit = "m", Ask = "Calculate Naledi's greatest depth.", Reply = Whole(Best, "a depth"), Follow = mine(t => { double v = Turn(t); return v >= 1 && v < 500 && v == Math.Round(v) ? t((int)v) : double.NaN; }),
                Slips = { new Slip { Code = "gave-n", Typed = () => top.ToString(), Help = "That is the number of the reading. How deep is she at that reading?" }, new Slip { Code = "gave-c", Typed = () => C.ToString(), Help = "`c` is not a depth in this pattern. Find the turning point of the parabola." } },
                Working = () => new[] { $"`n = -b/(2a) = -{B}/(2({-a})) = {top}`", $"`T_{top} = {Poly($"({top})", -a, B, C)}`", $"`T_{top} = {Best}`, so her greatest depth is {Best} m.", $"Or: the first differences are `{Row(Enumerable.Range(1, top).Select(i => $"{D(i + 1) - D(i)}"), false)}`. They change sign after reading {top}." },
                Show = Look("The steps get smaller, and later they become negative. Then she comes up. At which reading is she deepest?", 4, () => showSteps = true), Prove = Look($"Her deepest reading is number {top}, at {Best} m. After it, the differences are negative.", top, () => showSteps = true)
            });
            int same = 2 * top - again, seen = D(again);
            Questions.Add(back = new Question
            {
                Number = "1.5", Concept = "Two equal terms of a quadratic pattern", Marks = 3, Level = 3, Ask = $"At reading {again}, Naledi sees a turtle. On her way up, she has a second reading with the same depth as reading {again}. What is the number of this second reading?", Reply = Whole(same, "the number of the reading"), Follow = mine(t => 2 * Turn(t) - again),
                Slips = { new Slip { Code = "first-time", Typed = () => again.ToString(), Help = "That is the reading on her way down. You need the other root of your equation." }, new Slip { Code = "counted-from-the-top", Typed = () => (top - again).ToString(), Help = $"That is how many readings there are from reading {again} to the deepest one. Which reading is just as far on the other side?" }, new Slip { Code = "gave-the-deepest", Typed = () => top.ToString(), Help = "That is the deepest reading. She is back at the depth of the turtle later." } },
                Working = () => new[] { $"`{Rule} = {seen}`", $"`{Poly("n", a, -B, seen - C)} = 0`", (a == 1 ? "" : $"`{Poly("n", 1, -2 * top, 2 * top * again - again * again)} = 0`, so ") + $"`{Factor("n", again)}{Factor("n", same)} = 0`", $"`n = {again}` or `n = {same}`. The second time is reading {same}.", $"Or: reading {again} is {top - again} readings before the deepest one, so the other one is {top - again} readings after it: `{top} + {top - again} = {same}`" },
                Show = Look($"The turtle is at {seen} m, like Naledi at reading {again}. Think of the shape of the whole dive. Where does it cross the line a second time?", again, () => showTurtle = true), Prove = Look($"At reading {same}, Naledi is at {seen} m again. The dive has the same shape on both sides of reading {top}.", same, () => showTurtle = true)
            });
            int half = some / 2, low = top - half, high = top + half;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Add a number to every term", Marks = 3, Level = 4, Ask = $"The dive computer can add the same real number `m` to every reading. Then the pattern becomes `T_n + m`. Determine all the values of `m` for which exactly {some} of the new readings are positive.", Reply = InM($"-{Inner} < m <= -{Outer}"),
                Follow = () => AlgebraExamParts.After(rule, typed => { var t = Mine(typed); var all = Enumerable.Range(1, 60).Select(t).Where(Expr.Real).OrderByDescending(v => v).ToArray(); double u = all[some - 1], v = all[some]; return u > v && u == Math.Round(u) && v == Math.Round(v) ? InM($"{-u} < m <= {-v}") : null; }),
                Slips = { new Slip { Code = "wrong-ends", Typed = () => $"-{Inner} <= m < -{Outer}", Help = $"Test both ends. With `m = -{Inner}`, a reading of {Inner} m becomes 0. Is 0 positive?" }, new Slip { Code = "both-ends-open", Typed = () => $"-{Inner} < m < -{Outer}", Help = $"Test `m = -{Outer}`. How many readings are positive then?" }, new Slip { Code = "both-ends-closed", Typed = () => $"-{Inner} <= m <= -{Outer}", Help = $"Test `m = -{Inner}`. How many readings are positive then?" }, new Slip { Code = "sign-of-m", Typed = () => $"{Outer} <= m < {Inner}", Help = "If you add a positive number, all the readings stay positive. So which sign must `m` have?" } },
                Working = () => new[] { $"The {some} largest terms are `T_{low}` to `T_{high}`, because `T_{top}` is the largest one.", $"The smallest of them must stay positive: `T_{high} + m > 0`, so `{Inner} + m > 0` and `m > -{Inner}`", $"The next one must not be positive: `T_{high + 1} + m <= 0`, so `{Outer} + m <= 0` and `m <= -{Outer}`", $"`-{Inner} < m <= -{Outer}`" },
                Show = Look($"Here `m = -{t1}`. A reading at {t1} m becomes 0. Only the readings below the yellow line stay positive. Must the line go up or down, so that exactly {some} readings stay below it?", Seen, () => edge = t1), Prove = Look($"The line can be anywhere in the yellow strip, and also on its upper edge. Then exactly {some} readings are below the line. On the lower edge, the readings of {Inner} m become 0.", top, () => { answer = true; edge = Outer; })
            });
            int jump = RobotStep(far - 1);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A term from the next term and the first differences", Marks = 3, Level = 3, Unit = "cm", Ask = $"On another day, an underwater robot dives to a shipwreck. It saves its depth in centimetres every second. These depths form a quadratic pattern too, and the first differences of this pattern are `{Row(RobotStep(1), RobotStep(2), RobotStep(3))}` Reading {far} is {cm} cm. Calculate reading {far - 1}.", Reply = Whole(cm - jump, "a depth"),
                Slips = { new Slip { Code = "difference-one-too-far", Typed = () => (cm - RobotStep(far)).ToString(), Help = $"You used first difference number {far}. That one takes the robot from reading {far} to reading {far + 1}." }, new Slip { Code = "added", Typed = () => (cm + jump).ToString(), Help = $"The robot goes down. Was it deeper at reading {far - 1}, or less deep?" }, new Slip { Code = "gave-difference", Typed = () => jump.ToString(), Help = "That is a first difference. Now use it to calculate the depth." } },
                Working = () => new[] { $"The first differences are arithmetic, with `a = {d1}` and `d = {dd}`.", $"`T_{far} - T_{far - 1}` is first difference number {far - 1}: `{d1} + ({far - 1} - 1)({dd}) = {jump}`", $"`T_{far - 1} = {cm} - {jump} = {cm - jump}`" },
                Show = Look($"These are the first four readings of the robot. The first difference takes it from reading 1 to reading 2. Which difference takes it from reading {far - 1} to reading {far}?", 1, () => { machine = 1; at = 1; }), Prove = Look($"First difference number {far - 1} is {jump} cm. The steps are not drawn to scale.", 1, () => { machine = 2; at = 1; })
            });
        }
        static Reply InM(string right) { var r = Reply.Interval(right); r.Hint = "such as −1 < m ≤ 4"; return r; }
        /// <summary>The learner's own formula in 1.3 as a function of n.</summary>
        static Func<int, double> Mine(string typed) { var e = Expr.Read(typed.Split('=').Last()); return i => e.At(_ => i); }
    }
}
