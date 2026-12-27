using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two robots on straight tracks in a warehouse. The distance s of Robot A is a cubic that turns at t = p and at t = q, so the robot drives away, comes back and drives away again.
    /// For Robot B only the speed is given, −kt² + kTt, and the distance must be found from it. A board above the track shows the graph; its numbers stay away while they would give an answer.
    /// </summary>
    public class WarehouseRobots : MathsProblem
    {
        const string BlueA = "1D4ED8", OrangeB = "C2410C", Back = "DC2626", Ink = "0F172A", InkA = "7DB4FF", InkB = "FBBF24"; const double Wide = 13.5, High = 5.6, Shelf = 1.0, Foot = 2.7;     // the track is at height Shelf, and the board starts at Foot
        int a, p, q, end, s0, at, bend, stop; Fraction k;                                                   // end: the last minute of A. at and bend: the times of 1.1.2 and 1.1.4. stop: when B stops
        Fraction S2 => new Fraction(-3 * a * (p + q), 2); int S1 => 3 * a * p * q; Fraction S(int t) => ((a * t + S2) * t + S1) * t + s0; double S(double t) => ((a * t + S2.Value) * t + S1) * t + s0;
        double V(double t) => 3 * a * (t - p) * (t - q); int Speed(int t) => 3 * a * (t - p) * (t - q); int Push(int t) => 3 * a * (2 * t - p - q);
        Fraction D3 => -k / 3; Fraction D2 => k * stop / 2; Fraction D(Fraction t) => (D3 * t + D2) * t * t; Fraction D(int t) => D((Fraction)t); double D(double t) => (D3.Value * t + D2.Value) * t * t; double Fast(double t) => k.Value * t * (stop - t); Fraction Top => k * stop * stop / 4; Fraction Half => new Fraction(stop, 2);
        Fraction[] Legs => new[] { S(p) - s0, S(p) - S(q), S(end) - S(q) }; Fraction All => Legs[0] + Legs[1] + Legs[2]; static string N(Fraction v) => Num(v.Value, 4);
        string TextS => Poly("t", a, S2, S1, s0); string TextV => Poly("t", 3 * a, 2 * S2, S1); string TextA => Poly("t", 6 * a, 2 * S2); string TextF => Poly("t", -k, k * stop, 0); string TextD => Poly("t", D3, D2, 0, 0);

        Plane boardA, boardB, trackA, trackB; Curve distance, home, speed; Outline tangent; readonly Outline[] drops = new Outline[2], legs = new Outline[3]; Outline fall, whole; Spot dotA, dotB, mark, shelfP, shelfQ; Name nameS, nameD, nameTable, nameWhole; readonly Name[] nameLegs = new Name[3]; readonly List<Name> numbersA = new List<Name>(), numbersB = new List<Name>();
        Prop robot, table; Shape ticksA, ticksB; LabChoice mode; LabSlider tA, tB; Question start, fast, back, push, far, peak, between; double longA, longB, time; bool playing, moving, turns, trail; int place = -1;

        public override string Id => "exam-calculus-motion";
        public override string Title => "Two robots in a warehouse";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Use derivatives to find the speed and the acceleration of something that moves on a straight line. Then work the other way: find a distance when only the speed is given.";
        public override string[] Problem => new[]
        {
            "Two robots carry cartons in a warehouse in Epping, Cape Town. Each robot drives forwards and backwards on a straight track. The time `t` is in minutes.",
            $"The distance between Robot A and the packing table, in metres, is `s(t) = {TextS}`, for `0 <= t <= {end}`.",
            $"Robot B starts at shelf P and stops for the first time at shelf Q. Its distance from P, in metres, is `d(t)`. Only its speed is known, in metres per minute: `d'(t) = {TextF}`."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 10" };
        public override string Model => "A real robot can't change its acceleration in one moment, as Robot A would have to do at the start. The robots are drawn much larger than the metres on the track, and each distance is measured to the middle of the robot.";
        public override string[] DataSheet => new[] { "Velocity: `s'(t)`. The speed is its size, without the sign.", "Acceleration: `s''(t)`, the rate of change of the velocity" };

        void Choose()
        {
            while (true)
            {
                (a, p, q) = new[] { (1, 1, 3), (1, 2, 4), (1, 1, 5), (1, 2, 6), (1, 3, 5), (2, 1, 2), (2, 2, 3), (2, 1, 4), (2, 2, 5) }[Random.Next(9)]; end = q + 1; s0 = 0; int low = Math.Min(0, (int)S(q).Value); s0 = 2 + Random.Next(6) - low;
                (k, stop) = new[] { (new Fraction(3), 4), (new Fraction(6), 3), (new Fraction(6), 4), (new Fraction(6), 5), (new Fraction(3, 2), 6), (new Fraction(3, 2), 8), (new Fraction(3), 5) }[Random.Next(7)];
                var forward = Enumerable.Range(1, end).Where(i => Speed(i) > 0).ToArray(); at = forward[Random.Next(forward.Length)]; bend = 1 + Random.Next(end);
                if (bend == at || Push(bend) == 0 || Push(bend) == Speed(bend) || S(at) == Speed(at) || Push(at) == Speed(at) || S(at) == at * Speed(at) || S(end) == All || S(end) == s0 || S(end) - s0 == Legs[0] || S(end) == Legs[0]) continue;
                if (Top == Half || D(stop) == Top * stop) continue; break;
            }
            double Length(double most) { foreach (double l in new double[] { 15, 20, 25, 30, 40, 50, 60, 70, 80, 100, 120, 140 }) if (l >= most * 1.04) return l; return 160; }
            longA = Length(Math.Max(S(p).Value, S(end).Value)); longB = Length(D(stop).Value);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "ProbabilityStore"; var ledge = Scene.Shape("5B6B7F"); var rail = Scene.Shape("CBD5E1"); ledge.Boxes(new[] { (new V3(-Wide / 2 - 1.1, 0, -0.7), new V3(Wide / 2 + 1.1, Shelf - 0.08, 1.5)) }); rail.Boxes(new[] { (new V3(-Wide / 2 - 1.1, Shelf - 0.08, -0.7), new V3(Wide / 2 + 1.1, Shelf, 1.5)) });
            Plane Board(double last, double top, string name) => new Plane(Scene, -0.08 * last, 1.12 * last, 0, top, Wide / (1.2 * last), High / top, new V3(-Wide / 2 + Wide / 15, Foot, 0.9)) { BoardAlpha = 1, NameX = "`t` (min)", NameY = name }; Plane Track(double length) => new Plane(Scene, -length * 0.08, length * 1.08, 0, Foot + High, Wide / length, 1, new V3(-Wide / 2, 0, -0.72)) { Axes = false, Grid = false, Numbers = false, Board = null };
            boardA = Board(end, 1.16 * Enumerable.Range(0, 101).Max(i => S(i * end / 100.0)), "`s` (m)"); boardB = Board(stop, Top.Value * 1.2, "`d'` (m/min)"); trackA = Track(longA); trackB = Track(longB);
            distance = boardA.Curve(BlueA, S); home = boardA.Curve(Back, S); home.From = p; home.To = q; distance.From = 0; distance.To = end; distance.Pixels = 4; home.Pixels = 6; speed = boardB.Curve(OrangeB, Fast); speed.From = 0; speed.To = stop; speed.Pixels = 4; tangent = boardA.Line(Ink); tangent.Pixels = 3;
            for (int i = 0; i < 2; i++) { int u = i == 0 ? p : q; drops[i] = boardA.Line("64748B", (u, S((double)u)), (u, 0)); drops[i].Dashed = true; drops[i].Pixels = 2.5; } fall = boardB.Line("64748B", (Half.Value, Top.Value), (Half.Value, 0)); fall.Dashed = true; fall.Pixels = 2.5;
            dotA = boardA.Spot(Ink, 0, 0); dotB = boardB.Spot(Ink, 0, 0); dotA.Pixels = dotB.Pixels = 7; mark = boardA.Spot(Ink, 0, 0, "t", 90); nameS = boardA.Name("`s`", end, S((double)end), 0, BlueA); nameD = boardB.Name("`d'`", stop * 0.86, Fast(stop * 0.86), 30, OrangeB);
            double[] stops = { s0, S(p).Value, S(q).Value, S(end).Value }; for (int i = 0; i < 3; i++) { double h = Foot + High * (0.8 - 0.3 * i); string c = i == 1 ? Back : BlueA; legs[i] = trackA.Line(c, (stops[i], h), (stops[i + 1], h)); legs[i].Arrow = true; legs[i].Pixels = 7; nameLegs[i] = trackA.Name($"{N(Legs[i])} m", Math.Max(stops[i], stops[i + 1]), h, 0, c); }
            double to = D(stop).Value; whole = trackB.Line(OrangeB, (0, Foot + High * 0.4), (to, Foot + High * 0.4)); whole.Arrow = true; whole.Pixels = 7; nameWhole = trackB.Name($"{N(D(stop))} m", to / 2, Foot + High * 0.4, 90, OrangeB);
            nameTable = trackA.Name("packing table", 0, Shelf + 0.2, 0); shelfP = trackB.Spot(OrangeB, 0, Shelf - 0.04, "P", 90); shelfQ = trackB.Spot(OrangeB, to, Shelf - 0.04, "Q", 90);
            Shape Marks(Plane on, List<Name> into, double length)
            {
                double step = length <= 30 ? 5 : length <= 70 ? 10 : 20, small = length <= 30 ? 1 : length <= 70 ? 2 : 5; var lines = new List<(V3, V3)>(); for (double m = 0; m <= length + 0.01; m += small) { double x = (m / length - 0.5) * Wide; lines.Add((new V3(x - 0.02, Shelf - 0.32, -0.71), new V3(x + 0.02, Shelf - 0.1, -0.7))); }
                for (double m = 0; m <= length + 0.01; m += step) { var n = on.Name(Text.Num(m) + (m + step > length + 0.01 ? " m" : ""), m, 0.4); n.Fixed = n.Middle = true; n.Pixels = 12.5; into.Add(n); } var all = Scene.Shape("F8FAFC", 1, true); all.Boxes(lines); return all;
            }
            ticksA = Marks(trackA, numbersA, longA); ticksB = Marks(trackB, numbersB, longB); robot = Scene.Add("CalculusExamRobot"); robot.Tap = "play"; table = Scene.Add("CalculusExamTable"); table.At = new V3(-Wide / 2 - 0.25, Shelf, 1.05);

            mode = Choice("mode", "Which robot do you want to watch?", new[] { "Robot A", "Robot B" }, () => { Clear(); Go(0); }); Button("play", "", Play, true).Text = () => playing ? "Stop" : "Drive"; 
            LabSlider Clock(string id, int which, double last) { LabSlider c = null; c = Slider(id, "The time `t`", 0, last, 0.05, 0, "min", () => { if (!moving) { playing = false; Clear(); time = c.Value; } }); c.Visible = () => mode.Index == which; c.Format = v => Timed ? $"{Text.Num(v)} min" : "?"; return c; } tA = Clock("t", 0, end); tB = Clock("u", 1, stop); Ask();
            Formula = () => mode.Index == 0 ? $"`s(t) = col({InkA} ; {TextS})`" : between.Closed && Scene.ScreenWide > 480 ? $"`d'(t) = col({InkB} ; {TextF})` and `d(t) = col({InkB} ; {TextD})`" : $"`d'(t) = col({InkB} ; {TextF})`";
            Read("Time", () => Timed ? $"{Text.Num(time)} min" : "?"); Read("Distance", () => Placed ? $"{Text.Num(mode.Index == 0 ? S(time) : D(time), 1)} m" : "?"); Read("Speed", () => Quick ? $"{Text.Num(mode.Index == 0 ? Math.Abs(V(time)) : Fast(time), 2)} m/min" : "?");
            Message = "Press Drive, and watch the robot and its graph. There are no numbers yet: you calculate them.";
        }

        // What may be read off in the scene, because the question about it is closed.
        bool Timed => mode.Index == 0 ? back.Closed : peak.Closed; bool Placed => mode.Index == 0 ? far.Closed : between.Closed; bool Quick => mode.Index == 0 ? fast.Closed && back.Closed : peak.Closed;
        double Last => mode.Index == 0 ? end : stop;
        void Clear() { turns = trail = false; place = -1; }
        LabSlider Clocked => mode.Index == 0 ? tA : tB; void Go(double to) { moving = true; Clocked.Value = to; time = to; moving = false; playing = false; }
        void Play() { if (playing) { playing = false; return; } Clear(); if (time > Last - 0.02) time = 0; playing = true; }

        protected override void Pose(double dt)
        {
            bool one = mode.Index == 0; if (playing) { time = Math.Min(Last, time + dt * Last / 7); if (time >= Last) playing = false; moving = true; Clocked.Value = Math.Round(time * 20) / 20; moving = false; }
            Frame(High + Foot); foreach (var (b, on) in new[] { (boardA, one), (boardB, !one) }) { b.Axes = on && !trail; b.Numbers = b.Grid = on && !trail && Timed; b.Board = on ? "FFFFFF" : null; b.StepX = Timed ? 1 : 1000; b.StepY = Timed && (!one || Placed) ? 0 : 10000; }
            distance.Visible = nameS.Visible = one && !trail; home.Visible = one && turns; speed.Visible = nameD.Visible = !one && !trail; dotA.Visible = one && !trail; dotB.Visible = !one && !trail; dotA.To(time, S(time)); dotB.To(time, Fast(time)); drops[0].Visible = drops[1].Visible = one && turns; fall.Visible = !one && turns;
            mark.Visible = one && place >= 0 && !trail; if (place >= 0) { mark.To(place, S((double)place)); mark.Name.Text = $"`t = {place}`"; }
            tangent.Visible = one && !trail && !turns; double g = V(time), reach = 1.6 / Math.Sqrt(boardA.UnitX * boardA.UnitX + g * g * boardA.UnitY * boardA.UnitY); (double, double) On(double x) => (x, S(time) + g * (x - time)); tangent.To(On(Math.Max(0, time - reach)), On(time + reach));
            ticksA.Visible = one; ticksB.Visible = !one; foreach (var n in numbersA) n.Visible = one && Placed; foreach (var n in numbersB) n.Visible = !one && Placed; for (int i = 0; i < 3; i++) legs[i].Visible = nameLegs[i].Visible = one && trail; whole.Visible = nameWhole.Visible = !one && trail;
            double here = one ? S(time) / longA : D(time) / longB; robot.At = new V3((here - 0.5) * Wide, Shelf, 0.4); robot["Body"].Colour = one ? "3B82F6" : "F59E0B"; table.Visible = one; nameTable.Visible = one && here > 0.42; shelfP.Visible = shelfQ.Visible = !one; shelfP.Name.Visible = here > 0.1; shelfQ.Name.Visible = here < D(stop).Value / longB - 0.1;
        }
        /// <summary>Looks straight at the board and the track below it.</summary>
        void Frame(double high)
        {
            double w = Scene.ScreenWide, h = Scene.ScreenHigh, free = Math.Max(60, h - 132), wide = Wide + 1.6, each = Math.Max(wide / Math.Max(60, w - 24), high / free); Scene.Look(0, high / 2, 0, each * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, 0); Scene.LowPitch = -5; Scene.HighPitch = 60;
        }

        Action Look(int which, double when, string say, Action also = null) => () => { mode.Index = which; Clear(); Go(when); also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(start = new Question
            {
                Number = "1.1.1", Concept = "The distance at the start", Marks = 1, Level = 1, Unit = "m", Ask = "How far is Robot A from the packing table at the start?", Reply = Reply.Exact(s0),
                Slips = { new Slip { Code = "starts-at-zero", Typed = () => "0", Help = "At the start the TIME is 0. Substitute `t = 0` into `s(t)`." } }, Working = () => new[] { $"`s(0) = {s0}`, so it is {s0} m from the table" },
                Show = Look(0, 0, "This is Robot A at the start. What is the time then?"), Prove = Look(0, 0, $"At `t = 0` the robot is already {s0} m from the table.")
            });
            Questions.Add(fast = new Question
            {
                Number = "1.1.2", Concept = "The speed at a time", Marks = 2, Level = 2, Unit = "m/min", Uses = new[] { "t", "play" }, Ask = $"Calculate the speed of Robot A when `t = {at}`.", Reply = Reply.Exact(Speed(at)),
                Slips =
                {
                    new Slip { Code = "distance-for-speed", Typed = () => $"{S(at)}", Help = "That is the distance from the table. The speed is the rate of change of the distance: use `s'(t)`." }, new Slip { Code = "average-speed", Typed = () => $"{S(at) / at}", Help = "Distance divided by time gives an average. For the speed at one moment you need `s'(t)`." },
                    new Slip { Code = "acceleration-for-speed", Typed = () => $"{Push(at)}", Help = "That is the acceleration, `s''(t)`. For the speed, differentiate once." }
                },
                Working = () => new[] { $"`s'(t) = {TextV}`", $"`s'({at}) = {Speed(at)}`, so the speed is {Speed(at)} m/min" },
                Show = Look(0, at, "The black line is the tangent to the graph at this moment. Its gradient is the speed of the robot.", () => place = at), Prove = Look(0, at, $"The gradient of the tangent at `t = {at}` is {Speed(at)}: each minute the robot would drive {Speed(at)} m at this speed.", () => place = at)
            });
            Questions.Add(back = new Question
            {
                Number = "1.1.3", Concept = "When something moves back", Marks = 3, Level = 2, Uses = new[] { "t", "play" }, Ask = "For which values of `t` does Robot A drive BACK towards the packing table?", Reply = Reply.Increasing($"{p} < t < {q}"),
                Slips =
                {
                    new Slip { Code = "other-direction", Typed = () => $"0 < t < {p} or {q} < t < {end}", Help = "The two times are right. But then `s'(t)` is positive, so the distance from the table grows." },
                    new Slip { Code = "acceleration-for-velocity", Typed = () => $"0 < t < {new Fraction(p + q, 2)}", Help = "There the acceleration `s''(t)` is negative. The robot drives back when the VELOCITY `s'(t)` is negative." }
                },
                Working = () => new[] { "The robot drives back when `s'(t) < 0`.", $"`{TextV} = 0`: `{3 * a}{Factor("t", p)}{Factor("t", q)} = 0`, so `t = {p}` or `t = {q}`", $"`{p} < t < {q}`" },
                Show = Look(0, 0, "Press Drive. The robot turns round twice. What is its velocity at the moment when it turns round?"), Prove = Look(0, (p + q) / 2.0, "On the red part of the graph the distance gets smaller: the robot drives back.", () => turns = true)
            });
            Questions.Add(push = new Question
            {
                Number = "1.1.4", Concept = "The acceleration at a time", Marks = 2, Level = 2, Unit = "m/min²", Uses = new[] { "t" }, Ask = $"Calculate the acceleration of Robot A when `t = {bend}`.", Reply = Reply.Exact(Push(bend)),
                Slips =
                {
                    new Slip { Code = "velocity-for-acceleration", Typed = () => $"{Speed(bend)}", Help = "That is the velocity `s'(t)`. The acceleration is the derivative of the velocity: differentiate once more." }, new Slip { Code = "forgets-a-term", Typed = () => $"{6 * a * bend}", Help = $"Differentiate the term with `t` in `s'(t)` too. It gives a number." },
                    new Slip { Code = "sign", Typed = () => $"{-Push(bend)}", Help = "Look at the sign. The velocity can get smaller, and then the acceleration is negative." }
                },
                Working = () => new[] { $"`s''(t) = {TextA}`", $"`s''({bend}) = {Push(bend)}`, so the acceleration is {Push(bend)} m/min²".Replace("is -", "is −") },
                Show = Look(0, bend, "Move the time a little to the left and to the right. Does the gradient of the black tangent get larger or smaller?", () => place = bend), Prove = Look(0, bend, Push(bend) > 0 ? "The gradient of the tangent grows here, so the acceleration is positive." : "The gradient of the tangent gets smaller here, so the acceleration is negative.", () => place = bend)
            });
            Questions.Add(far = new Question
            {
                Number = "1.1.5", Concept = "The total distance with turns", Marks = 4, Level = 4, Unit = "m", Uses = new[] { "t", "play" }, Ask = $"Calculate the TOTAL distance that Robot A drives in the {end} minutes.", Reply = Reply.Exact(All), Follow = FollowFar,
                Slips =
                {
                    new Slip { Code = "displacement-for-distance", Typed = () => $"{S(end) - s0}", Help = "That is only the change from the start to the end. The robot also drove back for a while, and that part counts too." }, new Slip { Code = "end-position", Typed = () => $"{S(end)}", Help = "That is how far the robot is from the table at the end. How far did it drive in each direction?" },
                    new Slip { Code = "first-part-only", Typed = () => $"{Legs[0]}", Help = $"That is the part until `t = {p}`. After that the robot turns round and keeps on driving." }
                },
                Working = () => new[] { $"The robot turns round at `t = {p}` and at `t = {q}`.", $"`s(0) = {s0}`, `s({p}) = {S(p)}`, `s({q}) = {S(q)}` and `s({end}) = {S(end)}`", $"The three parts are {N(Legs[0])} m, {N(Legs[1])} m and {N(Legs[2])} m.", $"Total distance `= {N(Legs[0])} + {N(Legs[1])} + {N(Legs[2])} = {N(All)}` m" },
                Show = Look(0, 0, "Press Drive, and count the parts of the trip. Where is the robot each time when it turns round?"), Prove = Look(0, end, "The arrows show the three parts of the trip above the track. The red one is the way back. All three count.", () => trail = true)
            });
            Questions.Add(peak = new Question
            {
                Number = "1.2.1", Concept = "The maximum speed", Marks = 3, Level = 2, Unit = "m/min", Uses = new[] { "u", "play" }, Ask = "Calculate the maximum speed that Robot B reaches between P and Q.", Reply = Reply.Exact(Top),
                Slips =
                {
                    new Slip { Code = "time-for-speed", Typed = () => $"{Half}", Help = "That is the TIME of the maximum speed. Substitute it into `d'(t)`." }, new Slip { Code = "end-for-maximum", Typed = () => "0", Help = "At P and at Q the speed is 0. The maximum speed is where the derivative of `d'(t)` is 0." }
                },
                Working = () => new[] { $"At the maximum speed `d''(t) = {Poly("t", -2 * k, k * stop)} = 0`", $"`t = {N(Half)}`", $"`d'({N(Half)}) = {N(Top)}`, so the maximum speed is {N(Top)} m/min" },
                Show = Look(1, stop * 0.2, "Now the graph shows the SPEED of Robot B, and not the distance. Drive the robot. Where is its speed the greatest?"), Prove = Look(1, Half.Value, "The turning point of the speed graph is the maximum speed.", () => turns = true)
            });
            Questions.Add(between = new Question
            {
                Number = "1.2.2", Concept = "The distance when the speed is given", Marks = 5, Level = 3, Unit = "m", Uses = new[] { "u", "play" }, Ask = "Calculate the distance between P and Q.", Reply = Reply.Exact(D(stop)),
                Slips =
                {
                    new Slip { Code = "half-of-the-trip", Typed = () => $"{D(Half)}", Help = $"That is the distance until the maximum speed. Robot B reaches Q when its speed is 0 again." }, new Slip { Code = "maximum-speed-times-time", Typed = () => $"{Top * stop}", Help = "The robot does not drive at its maximum speed all the time. Find `d(t)` first." },
                    new Slip { Code = "same-coefficients", Typed = () => "0", Help = "Did you use the numbers of `d'(t)` for `d(t)`? The derivative of `at^3` is `3at^2`, so compare `3a` with the number in front of `t^2`." }
                },
                Working = () => new[]
                {
                    $"Robot B stops when `d'(t) = 0`: `{Poly("t", -k, 0)}{Factor("t", stop)} = 0`", $"`t = 0` at P, so `t = {stop}` at Q", $"Let `d(t) = at^3 + bt^2`. Then `d'(t) = 3at^2 + 2bt`, so `3a = {-k}` and `2b = {k * stop}`: `a = {D3}` and `b = {D2}`",
                    $"`d({stop}) = {(D3 == -1 ? "-" : D3.IsWhole ? $"{D3}" : $"({D3})")}({stop})^3 + {(D2.IsWhole ? $"{D2}" : $"({D2})")}({stop})^2`", $"`= {N(D(stop))}`, so the distance is {N(D(stop))} m"
                },
                Show = Look(1, 0, "When does Robot B stop? Then think backwards: the derivative of which function `d(t)` is the given speed? Try `d(t) = at^3 + bt^2`."), Prove = Look(1, stop, "Robot B has stopped at Q. The arrow is the distance `d(t)` at that time.", () => trail = true)
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        /// <summary>The total distance with the learner's own two times for turning round.</summary>
        Reply FollowFar()
        {
            if (!back.Missed) return null;
            try
            {
                var own = NumberLine.Read(back.Typed).Pieces; if (own.Count != 1) return null; double u = own[0].Low, v = own[0].High; if (!(u >= 0 && v <= end)) return null;
                double all = Math.Abs(S(u) - s0) + Math.Abs(S(v) - S(u)) + Math.Abs(S((double)end) - S(v)); return Reply.Exact(CalculusExamParts.Neat(all), rounded: 2);
            }
            catch (MathError) { return null; }
        }
    }
}
