using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A farm dam that is cut open. First its depth changes with the time: D(t) = (t³ − 3(p+q)/2 t² + 3pq t)/k + c, so the level is highest at p and lowest at q, and it falls fastest halfway.
    /// The graph of D stands next to the dam, with the same scale for the height. Then the volume changes with the depth: the water is a wedge, V = wL/(2H) h², and its rate of change is the area of the surface.
    /// </summary>
    public class FarmDam : MathsProblem
    {
        const string InkD = "1D4ED8", Red = "DC2626", Grey = "64748B", InkL = "B45309", InkW = "7C3AED"; const double Foot = 0.55, High = 4.2, Long = 4.3, Deep = 2.5, Gate = -0.75, Wide = 5.2;
        int p, q, k, last, from, to, at; Fraction start; int full, reach, width; Fraction low, given, wanted;                    // start: the depth at t = 0. full: H. reach: L. low: the depth in 1.2.2. wanted: the depth in 1.2.3, and given its rate
        int Middle => (p + q) / 2; Fraction F(Fraction t) => t * t * t - new Fraction(3 * (p + q), 2) * t * t + new Fraction(3 * p * q) * t; Fraction D(Fraction t) => F(t) / k + start; Fraction Rate(Fraction t) => new Fraction(3, k) * (t - p) * (t - q);
        double D(double t) => (t * t * t - 1.5 * (p + q) * t * t + 3 * p * q * t) / k + start.Value; double Rate(double t) => 3.0 / k * (t - p) * (t - q); Fraction Mean => (D((Fraction)to) - D((Fraction)from)) / (to - from);
        int C => width * reach / (2 * full); double V(double h) => C * h * h; double Surface(double h) => 2 * C * h; string N(Fraction v) => Num(v.Value, 6); double Unit => High / full;
        string TextD => $"1/{k} ({Poly("t", 1, -3 * (p + q) / 2, 3 * p * q, 0)}) + {N(start)}"; string TextRate => $"3/{k} ({Poly("t", 1, -(p + q), p * q)})"; string TextL => new Fraction(reach, full) is Fraction r && r.Low == 1 ? $"{r.Top}h" : $"{N(new Fraction(reach, full))}h";

        LabChoice mode; LabSlider clock, depth; Question average, moment, lowest, fastest, slower, volume, area, which; Plane board; Curve graph, slowing; Outline tangent, chord, across; Spot dot, one, two; Shape water, skin, dash, sizes, rise; Sign nameH, nameL, nameW, nameFull, nameBack;
        bool playing, moving, fixedTime, secant, slow, layer; double time;

        public override string Id => "exam-calculus-filling-dam";
        public override string Title => "The level of a farm dam";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Use the derivative as a rate of change: how fast the level of a dam rises or falls, when it falls fastest, and how fast the volume grows when the water gets deeper.";
        public override string[] Problem => new[]
        {
            "Zanele measures the water in her farm dam near Robertson every week. First it rains, then there are dry weeks, and then it rains again.",
            $"The depth of the water at the dam wall, in metres, is `D(t) = {TextD}`, for `0 <= t <= {last}`. The time `t` is in weeks.",
            $"The floor of the dam is flat and rises evenly from the wall to the far end. Seen from the side, the water is a right-angled triangle. The dam is {width} m wide everywhere.",
            $"When the dam is full, the water is {full} m deep at the wall, and it reaches {reach} m back from the wall."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 9", "NSC November 2024 P1, question 10" };
        public override string Model => "One side of the dam is cut away, and the depth is drawn much larger than the length. A real dam has an uneven floor, and its level does not follow a formula exactly.";
        public override string[] DataSheet => new[] { "Average rate of change of `D` from `t = a` to `t = b`: `(D(b) - D(a))/(b - a)`", "Rate of change of `D` at one moment: `D'(t)`", "Volume of a prism: area of the base `*` height" };

        void Choose()
        {
            while (true)
            {
                (p, q, k, last) = new[] { (1, 5, 10, 7), (1, 7, 40, 9), (1, 7, 50, 9), (1, 9, 100, 11), (2, 8, 40, 10), (2, 8, 50, 10), (2, 10, 100, 12), (3, 11, 100, 13), (1, 11, 200, 13), (3, 13, 200, 15) }[Random.Next(10)]; start = 0;
                double drop = -D((double)q), up = D((double)p); int c = (int)Math.Ceiling(1.6 + drop) + Random.Next(3); start = c; if (c + up > 8.4) continue; full = Math.Max(6, (int)Math.Ceiling(c + up + 0.1)); if (full > 9) continue;
                from = 1 + Random.Next(q - 3); to = from + 2 + Random.Next(4); at = 1 + Random.Next(last - 1); if (to > last || Mean.Top == 0 || at == p || at == q || at == Middle) continue;
                var r = Rate((Fraction)at); if (Math.Abs(r.Value) < 0.02 || Math.Abs(Mean.Value) < 0.02 || r == Mean || Rate((Fraction)to) == Mean || (Rate((Fraction)from) + Rate((Fraction)to)) / 2 == Mean) continue;
                if (Math.Abs(Mean.Value * 10000 - Math.Round(Mean.Value * 10000)) > 1e-6) continue;
                width = 2 * Random.Next(10, 21); reach = 10 * Random.Next(6, 16); if (width * reach % (2 * full) != 0 || new Fraction(reach, full).Value < 8 || Math.Abs(1000.0 * reach / full - Math.Round(1000.0 * reach / full)) > 1e-9) continue;
                low = Random.Next(3, full); wanted = new Fraction(Random.Next(3, 2 * full - 1), 2); if (wanted == low || wanted == low * 2 || low == wanted * 2) continue; given = wanted * (2 * C); if (given.Low != 1) continue; break;
            }
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusFarm"; double end = Gate - Long, brim = Foot + High, far = end - 0.7; V3 P(double x, double y, double z) => new V3(x, y, z);
            var cut = Scene.Shape("8B6B4A"); cut.Fill(new[] { P(far, 0, 0), P(Gate, 0, 0), P(Gate, Foot, 0), P(end, brim, 0), P(far, brim, 0) }, P(0, 0, -1)); Slab("C9AE7C", P(Gate, Foot, 0), P(end, brim, 0), P(end, brim, Deep), P(Gate, Foot, Deep));
            Slab("9DB26B", P(end, brim, 0), P(far, brim, 0), P(far, brim, Deep + 0.6), P(end, brim, Deep + 0.6)); Slab("7A5D40", P(far, 0, 0), P(far, brim, 0), P(far, brim, Deep), P(far, 0, Deep)); var bank = Scene.Shape("A88C62"); bank.Boxes(new[] { (P(far, 0, Deep), P(Gate + 0.32, brim, Deep + 0.6)) }); var lawn = Scene.Shape("9DB26B"); lawn.Boxes(new[] { (P(far, brim - 0.01, Deep), P(Gate + 0.32, brim + 0.05, Deep + 0.6)) });
            var wall = Scene.Shape("B4BCC6"); wall.Boxes(new[] { (P(Gate, 0, -0.04), P(Gate + 0.32, brim + 0.12, Deep)) });
            water = Scene.Shape("2F86C9", 0.8, true); skin = Scene.Shape("7CC4F2", 0.92, true); dash = Scene.Shape(Grey, 1, true); dash.Boxes(Enumerable.Range(0, 5).Select(i => (P(Gate + 0.36 + i * 0.2, -0.014, -0.06), P(Gate + 0.48 + i * 0.2, 0.014, -0.05))).Where(b => b.Item2.X < 0.35)); sizes = Scene.Shape(InkL, 1, true); rise = Scene.Shape(InkD, 1, true);
            nameH = Scene.Label("`h`", 0, 0, 0, 0.2, InkD); nameL = Scene.Label("", 0, 0, 0, 0.2, InkL); nameW = Scene.Label($"{width} m", Gate + 0.16, brim + 0.32, Deep / 2, 0.2, InkW); nameFull = Scene.Label($"{full} m", Gate + 0.85, Foot + High / 2, -0.05, 0.2, "0F172A"); nameBack = Scene.Label($"{reach} m", Gate - Long / 2, brim + 0.24, -0.05, 0.2, InkL); foreach (var s in new[] { nameH, nameL, nameW, nameFull, nameBack }) s.Pixels = 15;
            var lines = new List<(V3, V3)> { (P(Gate + 0.5, Foot, -0.06), P(Gate + 0.53, brim, -0.04)), (P(Gate + 0.4, Foot - 0.015, -0.06), P(Gate + 0.63, Foot + 0.015, -0.04)), (P(Gate + 0.4, brim - 0.015, -0.06), P(Gate + 0.63, brim + 0.015, -0.04)) }; for (int i = 0; i < 18; i++) lines.Add((P(end + i * Long / 18, brim - 0.012, -0.06), P(end + (i + 0.55) * Long / 18, brim + 0.012, -0.05))); sizes.Boxes(lines); sizes.Colour = "334155";

            board = new Plane(Scene, 0, last * 1.04, 0, full * 1.17, Wide / (1.04 * last), Unit, new V3(0.35, Foot, 0)) { NameX = "`t` (weeks)", NameY = "`D` (m)", BoardAlpha = 0.96 }; graph = board.Curve(InkD, t => D(t)); graph.From = 0; graph.To = last; graph.Pixels = 4; slowing = board.Curve(Red, t => D(t)); slowing.From = Middle; slowing.To = q; slowing.Pixels = 7;
            across = board.Line(Grey); across.Dashed = true; across.Pixels = 2; tangent = board.Line("0F172A"); chord = board.Line("7C3AED"); tangent.Pixels = chord.Pixels = 3; dot = board.Spot(Red, 0, 0); one = board.Spot("7C3AED", from, D((double)from), $"`t = {from}`", 90); two = board.Spot("7C3AED", to, D((double)to), $"`t = {to}`", 90);

            mode = Choice("mode", "What changes?", new[] { "The depth in time", "The volume with the depth" }, () => { Clear(); playing = false; Message = mode.Index == 0 ? "The graph has the same height as the water. Move the time." : "Now the time does not matter. Change the depth, and watch the volume and the surface of the water."; });
            Button("play", "", () => { if (playing) { playing = false; return; } Clear(); if (time > last - 0.02) time = 0; playing = true; }, true).Text = () => playing ? "Stop" : "Let the weeks pass"; Controls.Last().Visible = () => mode.Index == 0;
            clock = Slider("t", "The time `t`", 0, last, 0.05, 0, "weeks", () => { if (moving) return; Clear(); playing = false; time = clock.Value; }); clock.Visible = () => mode.Index == 0; clock.Format = _ => Timed ? $"{Text.Num(time, 2)} weeks" : "?"; depth = Slider("h", "The depth of the water, `h`", 0.5, full, 0.05, full / 2.0, "m", () => { if (!moving) Clear(); }); depth.Visible = () => mode.Index == 1; Ask();
            Formula = () => mode.Index == 0 ? $"`D(t) = {TextD}`" : volume.Closed ? $"`V(h) = {C}h^2`" : "volume = area of the triangle `*` width";
            Read("Time", () => mode.Index == 1 ? "–" : Timed ? $"{Text.Num(time, 2)} weeks" : "?"); Read("Depth", () => mode.Index == 1 ? $"{Text.Num(depth.Value, 2)} m" : average.Closed ? $"{Text.Num(D(time), 2)} m" : "?");
            Read("Rate", () => mode.Index == 1 ? "–" : moment.Closed && Timed ? $"{Text.Num(Rate(time), 3)} m/week" : "?"); Read("Volume", () => mode.Index == 0 ? "–" : volume.Closed ? $"{Text.Num(V(depth.Value), 0)} m³" : "?"); Read("Surface", () => mode.Index == 0 ? "–" : area.Closed && (which.Closed || fixedTime) ? $"{Text.Num(Surface(depth.Value), 0)} m²" : "?");
            Message = "Let the weeks pass. Watch the water and its graph together. There are no numbers yet: you calculate them.";
        }
        void Slab(string colour, params V3[] at) => Scene.Shape(colour).Set(at, new[] { 0, 1, 2, 0, 2, 3 });
        /// <summary>The time may be read when no question asks for it any more, or when the question itself gives it.</summary>
        bool Timed => lowest.Closed && fastest.Closed && slower.Closed || fixedTime;
        void Clear() => fixedTime = secant = slow = layer = false;
        void Go(double t) { moving = true; time = t; clock.Value = t; moving = false; playing = false; }

        protected override void Pose(double dt)
        {
            bool first = mode.Index == 0; if (playing) { time = Math.Min(last, time + dt * last / 8); if (time >= last) playing = false; moving = true; clock.Value = Math.Round(time * 20) / 20; moving = false; }
            bool free = lowest.Closed && fastest.Closed && slower.Closed; board.Frame(first); board.Grid = board.Numbers = first && free && average.Closed; board.StepX = free ? 0 : 1000; board.StepY = free && average.Closed ? 0 : 1000; double h = first ? D(time) : depth.Value, y = h * Unit, l = h / full * Long, x = Gate - l, top = Foot + y;
            graph.Visible = dot.Visible = across.Visible = first; slowing.Visible = first && slow; dot.To(time, h); across.To((0, h), (time, h)); chord.Visible = one.Visible = two.Visible = one.Name.Visible = two.Name.Visible = first && secant;
            double g = Rate(time), far = 1.25 / Math.Sqrt(board.UnitX * board.UnitX + g * g * board.UnitY * board.UnitY); tangent.Visible = first && !secant && !slow; double back = Math.Min(far, time), on = Math.Min(far, 1.04 * last - time); tangent.To((time - back, h - g * back), (time + on, h + g * on)); chord.To((from, D((double)from)), (to, D((double)to)));
            // The water: a wedge with its deep end at the wall.
            V3 P(double u, double v, double z) => new V3(u, v, z); water.Set(new[] { P(Gate, Foot, -0.012), P(Gate, top, -0.012), P(x, top, -0.012) }, new[] { 0, 2, 1, 0, 1, 2 }); skin.Set(new[] { P(x, top, -0.012), P(Gate, top, -0.012), P(Gate, top, Deep), P(x, top, Deep) }, new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }); skin.Colour = layer ? "F59E0B" : "7CC4F2"; skin.Alpha = layer ? 1 : 0.92; dash.At = new V3(0, top, 0); dash.Visible = first;
            foreach (var s in new[] { nameH, nameL, nameW, nameFull, nameBack }) s.Visible = !first; sizes.Visible = rise.Visible = !first; if (!first) rise.Boxes(new[] { (P(Gate - 0.12, Foot, -0.05), P(Gate - 0.08, top, -0.03)) });
            nameH.At = P(Gate - 0.32, Foot + Math.Max(0.3, 0.55 * y), -0.06); nameL.At = P(Gate - l * 0.6, top + 0.2, -0.05); nameL.Text = volume.Closed ? $"`{TextL}`" : "?"; nameL.Visible = !first && full - h > 0.6;
            Scene.LowPitch = -2; Scene.HighPitch = 70; if (first) { Scene.Fit(Gate - Long - 0.75, Wide + 0.6, 0.1, Foot + High * 1.17 + 0.1, 64, 62, 14); return; }
            double over = 7.6, up = 6.4, unit = Math.Max(over / Math.Max(60, Scene.ScreenWide - 40), up / Math.Max(60, Scene.ScreenHigh - 140)); Scene.Look(Gate - Long / 2 + 0.2, Foot + High / 2 + 5 * unit, 0.6, unit * Scene.ScreenHigh / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * Scene.ScreenHigh / Scene.ScreenWide), 24, 24);
        }

        Action Time(double t, string say, bool given = false, bool line = false, bool part = false) => () => { mode.Index = 0; Clear(); Go(t); fixedTime = given; secant = line; slow = part; Message = say; };
        Action Water(double h, string say, bool given = false, bool top = false) => () => { mode.Index = 1; Clear(); playing = false; moving = true; depth.Value = Math.Round(h * 20) / 20; moving = false; fixedTime = given; layer = top; Message = say; };

        void Ask()
        {
            string[] weeks = { "t", "play" }, metres = { "h" }; Fraction a = D((Fraction)from), b = D((Fraction)to), r = Rate((Fraction)at); string sum = $"{Poly("t", 1, -(p + q), p * q)}";
            Questions.Add(average = new Question
            {
                Number = "1.1.1", Concept = "An average rate of change", Marks = 3, Level = 2, Unit = "m/week", Ask = $"Calculate the AVERAGE rate at which the depth changes from `t = {from}` to `t = {to}`.", Reply = Reply.Exact(N(Mean)),
                Slips =
                {
                    new Slip { Code = "change-for-rate", Typed = () => N(b - a), Help = "That is how much the depth changes in all these weeks together. How much is it for each week?" }, new Slip { Code = "sign", Typed = () => N(Mean * -1), Help = "Take the later depth minus the earlier depth. A depth that gets smaller has a negative rate." },
                    new Slip { Code = "derivative-for-average", Typed = () => N(Rate((Fraction)to)), Help = $"That is the rate at the moment `t = {to}`. An average needs the depths at both ends of the time." }, new Slip { Code = "divided-by-end", Typed = () => Num(((b - a) / to).Value, 6), Help = $"How many weeks are there from `t = {from}` to `t = {to}`?" }
                },
                Working = () => new[] { $"`D({from}) = {N(a)}` and `D({to}) = {N(b)}`", $"Average rate `= ({N(b)} - {N(a)})/({to} - {from})`", $"`= {N(Mean)}` m/week" },
                Show = Time(from, "The purple line joins the two points on the graph. What does its gradient tell you?", false, true), Prove = Time(to, $"The gradient of the purple line is {Text.Num(Mean.Value, 6)}. On average the level {(Mean.Value > 0 ? "rises" : "falls")} {Text.Num(Math.Abs(Mean.Value), 6)} m each week.", true, true)
            });
            Questions.Add(new Question
            {
                Number = "1.1.2", Concept = "Derivative of a cubic", Marks = 2, Level = 1, Ask = "Determine `D'(t)`.", Reply = Reply.Expression($"D'(t) = {TextRate}"),
                Slips = { new Slip { Code = "constant-stays", Typed = () => $"{TextRate} + {N(start)}", Help = $"The derivative of a constant such as `{N(start)}` is 0." }, new Slip { Code = "factor-forgotten", Typed = () => $"3({Poly("t", 1, -(p + q), p * q)})", Help = $"The factor `1/{k}` stays in front when you differentiate." } },
                Working = () => new[] { $"`D'(t) = 1/{k} ({Poly("t", 3, -3 * (p + q), 3 * p * q)}) = {TextRate}`. The constant {N(start)} falls away." },
                Show = Time(from, "`D'(t)` gives the gradient of the graph of the depth at every moment: how fast the water rises or falls."), Prove = Time(from, "Where `D'(t) = 0`, the graph is level for a moment: the water stops rising or falling.")
            });
            Questions.Add(moment = new Question
            {
                Number = "1.1.3", Concept = "The rate of change at one moment", Marks = 2, Level = 2, Unit = "m/week", Uses = new[] { "t" }, Ask = $"At which rate does the depth change at the moment when `t = {at}`? Your answer must show if the level rises (+) or falls (−).", Reply = Reply.Exact(N(r)),
                Slips =
                {
                    new Slip { Code = "depth-for-rate", Typed = () => N(D((Fraction)at)), Help = "That is the depth of the water. How FAST the depth changes is given by `D'(t)`." }, new Slip { Code = "factor-forgotten", Typed = () => N(r * k), Help = $"The factor `1/{k}` stays in front when you differentiate." },
                    new Slip { Code = "sign", Typed = () => N(r * -1), Help = "Look at the sign again. Does the level rise or fall at that moment?" }, new Slip { Code = "depth-over-time", Typed = () => Num((D((Fraction)at) / at).Value, 6), Help = "Depth divided by time is not the rate at one moment. Differentiate first." }
                },
                Working = () => new[] { $"`D'(t) = 1/{k} ({Poly("t", 3, -3 * (p + q), 3 * p * q)})`", $"`D'({at}) = {N(r)}` m/week, so the level {(r.Value > 0 ? "rises" : "falls")}" },
                Show = Time(at, "The black line is the tangent to the graph at this moment. Its gradient is the rate that you need.", true), Prove = Time(at, $"The gradient of the tangent is {Text.Num(r.Value, 6)}. So at this moment the level {(r.Value > 0 ? "rises" : "falls")}.", true)
            });
            Questions.Add(lowest = new Question
            {
                Number = "1.1.4", Concept = "When something is at its lowest", Marks = 3, Level = 2, Unit = "weeks", Uses = weeks, Ask = "After how many weeks is the water at its LOWEST level?", Reply = Reply.Exact(q),
                Slips =
                {
                    new Slip { Code = "highest-for-lowest", Typed = () => $"{p}", Help = "`D'(t) = 0` there too. But is the level rising or falling just before that moment?" }, new Slip { Code = "second-derivative", Typed = () => $"{Middle}", Help = "There `D''(t) = 0`. At the lowest level the RATE of change is 0." },
                    new Slip { Code = "end-for-lowest", Typed = () => $"{last}", Help = "Let the weeks pass. Is the level at the end the lowest one?" }, new Slip { Code = "lowest-value", Typed = () => N(D((Fraction)q)), Help = "That is the lowest DEPTH. The question asks for the time." }
                },
                Working = () => new[] { $"`D'(t) = {TextRate}`", $"`{sum} = 0`, so `{Factor("t", p)}{Factor("t", q)} = 0`: `t = {p}` or `t = {q}`", $"The level rises until `t = {p}`, and then it falls until `t = {q}`. `D({q}) = {N(D((Fraction)q))}` is also less than `D(0) = {N(start)}`. So the lowest level is at `t = {q}`" },
                Show = Time(0, "Let the weeks pass, and watch the tangent. Two times it is flat for a moment. What is the rate of change then?"), Prove = Time(q, $"Here the tangent is level, and the water is only {Text.Num(D((double)q), 3)} m deep.", true)
            });
            Questions.Add(fastest = new Question
            {
                Number = "1.1.5", Concept = "When something falls fastest", Marks = 2, Level = 3, Unit = "weeks", Uses = weeks, Ask = "After how many weeks does the level fall FASTEST?", Reply = Reply.Exact(Middle),
                Slips = { new Slip { Code = "lowest-for-fastest", Typed = () => $"{q}", Help = "At the lowest level the water does not fall any more: the rate is 0." }, new Slip { Code = "highest-for-fastest", Typed = () => $"{p}", Help = "At the highest level the rate is 0. Where is the graph steepest on its way down?" } },
                Working = () => new[] { $"The rate `D'(t)` has its smallest value where `D''(t) = 0`: `D''(t) = 3/{k} ({Poly("t", 2, -(p + q))}) = 0`", $"`t = {Middle}`" },
                Show = Time(p + 0.25 * (q - p), "The level falls now. Move the time, and watch the tangent. When is it steepest on the way down?"), Prove = Time(Middle, $"The tangent is steepest here: the level falls {Text.Num(Math.Abs(Rate((double)Middle)), 3)} m per week. This is the point of inflection of the graph.", true)
            });
            Questions.Add(slower = new Question
            {
                Number = "1.1.6", Concept = "When something falls more and more slowly", Marks = 2, Level = 4, Uses = weeks, Ask = "For which values of `t` does the level FALL, but more and more SLOWLY?", Reply = Reply.Increasing($"{Middle} < t < {q}"), Follow = FollowSlower,
                Slips =
                {
                    new Slip { Code = "faster-for-slower", Typed = () => $"{p} < t < {Middle}", Help = "The level falls there, but the graph gets steeper and steeper. So it falls faster and faster." }, new Slip { Code = "whole-fall", Typed = () => $"{p} < t < {q}", Help = "The level falls all this time. But in the first part it falls faster and faster." },
                    new Slip { Code = "rising", Typed = () => $"{q} < t < {last}", Help = "Does the level fall there?" }
                },
                Working = () => new[] { $"The level falls when `D'(t) < 0`: `{p} < t < {q}`", $"It falls fastest at `t = {Middle}`. After that the rate gets closer to 0, because `D''(t) > 0`. So `{Middle} < t < {q}`" },
                Show = Time(p + 0.75 * (q - p), "Two things must be true. The graph goes down, and the tangent gets less and less steep."), Prove = Time(q, "The red part goes down and becomes less steep. The graph is concave up there.", true, false, true)
            });
            Questions.Add(volume = new Question
            {
                Number = "1.2.1", Concept = "The volume of a wedge in terms of its depth", Marks = 3, Level = 3, Uses = metres, Ask = "The water is `h` metres deep at the wall. Determine the volume `V(h)` of the water, in m³, in terms of `h` only. Simplify your answer.", Reply = Reply.Expression($"V(h) = {C}h^2"),
                Slips =
                {
                    new Slip { Code = "half-forgotten", Typed = () => $"{2 * C}h^2", Help = "From the side the water is a TRIANGLE, not a rectangle." }, new Slip { Code = "full-length", Typed = () => $"{width * reach / 2}h", Help = $"The water reaches {reach} m back only when the dam is full. Use similar triangles for the length when the depth is `h`." },
                    new Slip { Code = "width-forgotten", Typed = () => $"{N(new Fraction(reach, 2 * full))}h^2", Help = "That is the area of the triangle at the side. What must you multiply it by to get a volume?" }
                },
                Working = () => new[] { $"Similar triangles: `(length)/h = {reach}/{full}`, so the length is `{TextL}`", $"`V = 1/2 * {TextL} * h * {width}`", $"`V(h) = {C}h^2`" },
                Show = Water(0.55 * full, "The blue triangle and the triangle of the full dam have the same form. How long is the water when it is `h` m deep?"), Prove = Water(0.55 * full, $"The surface is always `{TextL}` long. Half of the length times the depth times the width gives the volume.")
            });
            Questions.Add(area = new Question
            {
                Number = "1.2.2", Concept = "The rate of change of a volume", Marks = 2, Level = 2, Unit = "m³ per metre", Uses = metres, Ask = $"Calculate the rate of change of the volume with respect to the depth when `h = {N(low)}`.", Reply = Reply.Exact(N(low * (2 * C))), Follow = () => FollowRate(low),
                Slips =
                {
                    new Slip { Code = "volume-for-rate", Typed = () => N(low * low * C), Help = "That is the volume at this depth. The rate of change is `V'(h)`." }, new Slip { Code = "average-for-rate", Typed = () => N(low * C), Help = "Volume divided by depth is an average. Differentiate `V(h)` first." }
                },
                Working = () => new[] { $"`V'(h) = {2 * C}h`", $"`V'({N(low)}) = {N(low * (2 * C))}` m³ for each metre of depth" },
                Show = Water(low.Value, "The next water makes a thin layer on top of the orange surface. A large surface needs much water for each centimetre.", true, true), Prove = Water(low.Value, $"The orange surface is {Text.Num(low.Value * reach / full, 3)} m long and {width} m wide. Its area is the same number as `V'(h)`.", true, true)
            });
            Questions.Add(which = new Question
            {
                Number = "1.2.3", Concept = "The depth when a rate is given", Marks = 2, Level = 2, Unit = "m", Uses = metres, Ask = $"At which depth is the rate of change of the volume equal to {Text.Num(given.Value)} m³ per metre?", Reply = Reply.Exact(N(wanted)), Follow = FollowDepth,
                Slips = { new Slip { Code = "volume-for-rate", Typed = () => $"sqrt({N(given)}/{C})", Help = $"You solved `V(h) = {N(given)}`. But {Text.Num(given.Value)} is a RATE, so use `V'(h)`." }, new Slip { Code = "factor-two", Typed = () => N(wanted * 2), Help = "Check your derivative of `h^2`." } },
                Working = () => new[] { $"`{2 * C}h = {N(given)}`", $"`h = {N(wanted)}` m" },
                Show = Water(full / 2.0, "Change the depth. The orange surface gets larger when the water gets deeper. Which equation says that the rate is the given number?", false, true), Prove = Water(wanted.Value, $"At this depth the water surface is {Text.Num(given.Value)} m².", true, true)
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowSlower()
        {
            if (!lowest.Missed && !fastest.Missed) return null; double a = fastest.Missed ? fastest.TypedValue : Middle, b = lowest.Missed ? lowest.TypedValue : q; return a >= 0 && b > a && b <= last ? Reply.Increasing($"{Neat(a)} < t < {Neat(b)}") : null;
        }
        /// <summary>The learner's own V as ah^2 + bh, when it is one. Its derivative is then 2ah + b.</summary>
        bool Own(out double a, out double b)
        {
            a = b = 0; if (!volume.Missed || !(Learners(volume.Typed, "h") is Expr own)) return false; double one_ = own.At(_ => 1), two_ = own.At(_ => 2), three = own.At(_ => 3); a = (two_ - 2 * one_) / 2; b = one_ - a; return Expr.Real(one_) && Expr.Real(two_) && Expr.Real(three) && a > 0 && Math.Abs(own.At(_ => 0)) < 1e-9 && Math.Abs(three - 9 * a - 3 * b) < 1e-6 * (1 + Math.Abs(three));
        }
        Reply FollowRate(Fraction h) => Own(out double a, out double b) ? Reply.Exact(Neat(2 * a * h.Value + b), rounded: 2) : null;
        Reply FollowDepth() => Own(out double a, out double b) && (given.Value - b) / (2 * a) > 0 ? Reply.Exact(Neat((given.Value - b) / (2 * a)), rounded: 2) : null;
    }
}
