using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A wire that is a circle from the front, a coil when it is pulled out, and the graph of sin, cos or tan when it is laid flat.
    /// All the angles with the same ratio lie a whole turn apart on it. The learner lights exactly those places: the general solution.
    /// </summary>
    public class CoilSolutions : MathsActivity
    {
        const double R = 2.35, Mid = 4.45, Low = -360, High = 720, Wide = 11.4; const string A1 = "DC2626", B1 = "1D4ED8", Level = "0E9F6E", Steel = "64748B";
        class Task { public string F, Text; public double M; }
        static readonly (string text, double v)[] Halves = { ("1/2", 0.5), ("-1/2", -0.5), ("sqrt(3)/2", Math.Sqrt(0.75)), ("-sqrt(3)/2", -Math.Sqrt(0.75)), ("sqrt(2)/2", Math.Sqrt(0.5)), ("-sqrt(2)/2", -Math.Sqrt(0.5)) }, Slopes = { ("1", 1), ("-1", -1), ("sqrt(3)", Math.Sqrt(3)), ("-sqrt(3)", -Math.Sqrt(3)) };

        Task[] tasks; Task now; bool asking, dark, solved; double pose; string drawn = ""; List<(double at, bool right, int family)> lamps = new List<(double, bool, int)>(); double[] own = new double[0];
        LabSlider first, second; LabChoice look, period; Plane wave, steep; Curve steepLine; Outline line, steepLevel; Shape wire, sheet, edge, legs; readonly Shape[] bulbs = new Shape[16], marks = new Shape[8]; readonly Sign[] names = new Sign[16];

        public override string Id => "general-solution-coil";
        public override string Title => "Pull out the coil";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Light every place on a coil where `sin theta`, `cos theta` or `tan theta` has a given value, and write all those angles in one line.";
        public override string[] Method => new[]
        {
            "The wire is a circle from the front. Pull it out: it makes one turn after another. Lay it flat: it is a graph.",
            "The green sheet shows where the ratio has the given value. It meets the wire at the dark points.",
            "Choose the first angle, and how far it is to the next lamp. Look which dark points are still without a lamp.",
            "When every dark point has a lamp, and no lamp stands anywhere else, record it. Do this for `sin`, `cos` and `tan`."
        };
        public override string Model => "This wire has only three turns, from `-360°` to 720°. The real pattern goes on without end in both directions, so `k` can be any whole number, also a negative one.";
        public override string[] DataSheet => new[] { "`k elem ZZ` means that `k` is a whole number: ... `-2 ; -1 ; 0 ; 1 ; 2` ...", "`sin(180° - theta) = sin theta`, `cos(-theta) = cos theta`, `tan(180° + theta) = tan theta`" };

        int Round => Math.Min(2, Table.Rows.Count); double Period => new[] { 90.0, 180, 360 }[period.Index];
        static double Smooth(double t) => t * t * (3 - 2 * t);

        protected override void Build()
        {
            Scene.Room = "TrigonometryHall"; Scene.Add("TrigonometryPlinth", 0, 0, 0);
            var (st, sv) = Halves[Random.Next(6)]; var (ct, cv) = Halves[Random.Next(6)]; var (tt, tv) = Slopes[Random.Next(4)]; while (cv == sv) (ct, cv) = Halves[Random.Next(6)];
            tasks = new[] { new Task { F = "sin", Text = st, M = sv }, new Task { F = "cos", Text = ct, M = cv }, new Task { F = "tan", Text = tt, M = tv } }; now = tasks[0];
            wave = new Plane(Scene, Low, High, -1.3, 1.35, Wide / 1080, R, new V3(-Wide / 6, Mid, 0)) { StepX = 90, StepY = 0.5, TextX = v => $"{Num(v)}°", NameX = "`theta`" };
            steep = new Plane(Scene, Low, High, -3.1, 3.2, Wide / 1080, R * 0.42, new V3(-Wide / 6, Mid, 0)) { StepX = 90, StepY = 1, TextX = v => $"{Num(v)}°", NameX = "`theta`", NameY = "`tan theta`" };
            steepLine = steep.Curve(Steel, Tan); line = wave.Line(Level); steepLevel = steep.Line(Level); line.Pixels = steepLevel.Pixels = 3;
            wire = Scene.Shape(Steel); sheet = Scene.Shape("34D399", 0.3, true); edge = Scene.Shape(Level, 1, true); legs = Scene.Shape("94A3B8");
            for (int i = 0; i < 8; i++) marks[i] = Scene.Shape(Ink, 1, true).Ball(1, 12);
            for (int i = 0; i < 16; i++) { bulbs[i] = Scene.Shape(A1, 1, true).Ball(1, 14); names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 13; }

            look = Choice("look", "The wire is", new[] { "a circle", "a coil", "a graph" }); look.Index = 1; pose = 1;
            first = Slider("first", "First angle of the red lamps", -360, 360, 5, 0, "°"); second = Slider("second", "First angle of the blue lamps", -360, 360, 5, 90, "°"); second.Visible = () => now.F != "tan" && !asking; first.Visible = () => !asking;
            period = Choice("period", "To the next lamp", new[] { "90°", "180°", "360°" }); period.Index = 0; period.Visible = () => !asking;
            Button("back", "Back to the lamps", () => { asking = dark = false; now = tasks[Round]; look.Set(1); Say(); }, true).Visible = () => asking;
            Formula = () => asking ? $"`{now.F} theta = {now.Text}`" : $"`theta = col({LightRed} ; {Num(first.Value)}°) + k * {Num(Period)}°{(now.F == "tan" ? "" : $" \"or\" col({LightX} ; {Num(second.Value)}°) + k * {Num(Period)}°")}`";
            Read("The equation", () => $"`{now.F} theta = {now.Text}`"); Read("Points with a lamp", () => asking ? "?" : $"{Hits} of {Goals().Length}");
            Table.Columns = new[] { new Column("Equation"), new Column("First angle"), new Column("Second angle"), new Column("Period") }; Table.MaxRows = 3;
            Say(); Ask();
        }

        void Say() => Message = Table.Rows.Count > 2 ? "All three equations are done. Answer the questions." : $"Equation {Round + 1} of 3: put a lamp at every point where `{tasks[Round].F} theta = {tasks[Round].Text}`.";
        /// <summary>All the solutions on the wire.</summary>
        double[] Goals()
        {
            double a = now.F == "sin" ? Math.Asin(now.M) : now.F == "cos" ? Math.Acos(now.M) : Math.Atan(now.M); a = Math.Round(a * 180 / Math.PI, 9);
            var from = now.F == "sin" ? new[] { a, 180 - a } : now.F == "cos" ? new[] { a, -a } : new[] { a, a + 180 }; return from.SelectMany(f => Enumerable.Range(-3, 8).Select(k => Math.Round(f + 360 * k, 9))).Where(t => t >= Low && t <= High).Distinct().OrderBy(t => t).ToArray();
        }
        int Hits => Goals().Count(g => lamps.Any(l => Math.Abs(l.at - g) < 1e-6));
        bool Same(double t) { double v = Value(now.F, t); return !double.IsNaN(v) && Math.Abs(v - now.M) < 1e-7; }

        /// <summary>A place near the wire: u and v are the coordinates in the circle, and the angle says how far along the coil it is.</summary>
        V3 Place(double u, double v, double angle, double graph)
        {
            double s = Math.Min(1, pose), length = 0.12 + (9.2 - 0.12) * s, turn = 40 * s, w = (angle - 180) / 1080 * length, c = Cos(turn), q = Sin(turn);
            var coil = new V3((u * R * (1 - 0.1 * s)) * c + w * q * 1.1, Mid + v * R * (1 - 0.1 * s), (-u * R * q + w * c) * 0.42); if (pose <= 1) return coil;
            return V3.Lerp(coil, now.F == "tan" ? steep.At(angle, graph, 6) : wave.At(angle, graph, 6), Smooth(pose - 1));
        }
        V3 OnWire(double t) => Place(Cos(t), Sin(t), t, Math.Max(-3, Math.Min(3, double.IsNaN(Value(now.F, t)) ? 3 : Value(now.F, t))));

        protected override void Tick(double dt)
        {
            pose = look.Index > pose ? Math.Min(look.Index, pose + dt * 1.1) : Math.Max(look.Index, pose - dt * 1.1); if (dt == 0) pose = look.Index;
            See(Scene, -6.1, 6.1, 1.0, 7.75, 68, 56, 10); double lean = pose <= 1 ? pose : 2 - pose; Scene.Pitch = 12 * lean;
            lamps.Clear(); if (!asking) { void Family(double from, int n) { for (double t = from - Math.Floor((from - Low) / Period) * Period; t <= High + 1e-9; t += Period) lamps.Add((t, Same(t), n)); } Family(first.Value, 0); if (now.F != "tan") Family(second.Value, 1); } else if (!dark) foreach (double t in own.OrderBy(t => t)) lamps.Add((t, true, 0));
            bool all = !asking && Hits == Goals().Length && lamps.All(l => l.right); if (all && !solved && Table.Rows.Count < 3) Message = "Every point has a lamp, and no lamp is wrong. Record it."; solved = all;
            bool flat = pose > 1.6, tan = now.F == "tan"; wave.Show(flat && !tan); steep.Show(flat && tan); wave.NameY = $"`{now.F} theta`"; steepLine.Visible = steepLevel.Visible = flat && tan; line.Visible = flat && !tan; line.To((Low, now.M), (High, now.M)); steepLevel.To((Low, now.M), (High, now.M));
            string key = $"{pose:0.####} {now.F} {now.M} {Scene.Pixel:0.#####}";
            if (key != drawn)
            {
                drawn = key; var path = Enumerable.Range(0, 217).Select(i => OnWire(Low + i * 5)).ToArray(); double thick = Math.Max(0.045, 2 * Scene.Pixel);
                wire.Tube(path, thick, 6); wire.Visible = !(tan && pose > 1.02);
                double g = now.M, a = tan ? Math.Atan(now.M) * 180 / Math.PI : 0; (double u, double v) P(int side) => now.F == "sin" ? (side * 1.28, now.M) : now.F == "cos" ? (now.M, side * 1.28) : (side * 1.28 * Cos(a), side * 1.28 * Sin(a));
                var corners = new[] { (1, Low), (1, High), (-1, High), (-1, Low) }.Select(c => { var (u, v) = P(c.Item1); return Place(u, v, c.Item2, g); }).ToArray();
                sheet.Set(corners, new[] { 0, 1, 2, 0, 2, 3 }); edge.Tube(corners.Append(corners[0]).ToList(), Math.Max(0.02, 1.2 * Scene.Pixel), 6); sheet.Visible = edge.Visible = pose < 1.6;
                V3 l = OnWire(Low), h = OnWire(High); legs.Tubes(new[] { (IList<V3>)new[] { l, new V3(l.X, 1, l.Z) }, new[] { h, new V3(h.X, 1, h.Z) } }, 0.05, 8); legs.Visible = pose < 1.3;
            }
            var goals = Goals(); for (int i = 0; i < 8; i++) { marks[i].Visible = i < goals.Length; if (i < goals.Length) { marks[i].At = OnWire(goals[i]); marks[i].Scale = V3.One * (4.5 * Scene.Pixel); } }
            bool named = pose > 0.9 && !(asking && dark);
            for (int i = 0; i < 16; i++)
            {
                bool on = i < lamps.Count; bulbs[i].Visible = on; names[i].Visible = on && named; if (!on) continue; var (t, right, family) = lamps[i];
                bulbs[i].At = OnWire(t) + new V3(0, 0, -0.1); bulbs[i].Scale = V3.One * ((right ? 7.5 : 5.5) * Scene.Pixel); bulbs[i].Colour = right ? (family == 0 ? A1 : B1) : "CBD5E1"; names[i].Text = $"{Num(t, 1)}°".Replace("-", "−"); names[i].Colour = right ? (family == 0 ? A1 : B1) : "64748B"; names[i].Visible &= right || Period > 100;
                double up = 17 * Scene.Pixel * (now.F == "tan" || asking ? (i % 2 == 0 ? 1 : -1) : family == 0 ? 1 : -1); names[i].At = bulbs[i].At + new V3(0, up, -0.1);
            }
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the lamps first."; return null; }
            if (Table.Rows.Count > 2) { Message = "All three equations are done."; return null; }
            if (!solved) { int bad = lamps.Count(l => !l.right), left = Goals().Length - Hits; Message = bad > 0 && Hits > 0 ? $"Some of your lamps are right, but {bad} {(bad == 1 ? "is" : "are")} not on the green sheet. Is the step to the next lamp right?" : bad > 0 ? "Your lamps are not on the green sheet yet. Change the first angle." : $"{left} {(left == 1 ? "point has" : "points have")} no lamp yet. {(now.F == "tan" ? "Is the step to the next lamp right?" : "Look for the other angle in one turn.")}"; return null; }
            var row = new Cell[] { $"`{now.F} theta = {now.Text}`", $"{Num(first.Value)}°".Replace("-", "−"), now.F == "tan" ? "none" : $"{Num(second.Value)}°".Replace("-", "−"), $"{Num(Period)}°" };
            int next = Table.Rows.Count + 1; if (next < 3) { now = tasks[next]; Message = $"Recorded. Equation {next + 1} of 3: put a lamp at every point where `{now.F} theta = {now.Text}`."; } else Message = "All three equations are done. Answer the questions."; return row;
        }

        // ---- the questions
        Action Look(string say, string f, string text, double m, int view, double[] lit = null) => () => { asking = true; dark = lit == null; own = lit ?? new double[0]; now = new Task { F = f, Text = text, M = m }; look.Set(view); Message = say; };
        static double[] Every(params (double from, double step)[] some) => some.SelectMany(s => Enumerable.Range(-8, 20).Select(k => s.from + k * s.step)).Where(t => t >= Low && t <= High).ToArray();
        static string Deg(double v) => Fixed(v, 2) + "°";

        void Ask()
        {
            string[] keys = { "x", "=", "°", "k", "·", "+", "−", "or", "±", ",", "∈", "ℤ" };
            Questions.Add(new Question
            {
                Concept = "What k means", Marks = 1, Level = 1, Ask = "Why do we write `+ k * 360°`, with `k elem ZZ`, in the general solution of `sin theta = 1/2`?",
                Options = new[] { "Each whole turn brings the arm back to the same place, so the sine is the same", "The sine becomes 360 times as large in every turn", "`theta` must be a multiple of 360°", "`k` is the angle that the calculator gives" }, Why = "After `k` whole turns the point on the circle is the same, so its sine is the same too.",
                Slips = { new Slip { Option = 2, Code = "multiple-of-360", Help = "Test it: is `sin 360°` equal to `1/2`?" } }, Show = Look("Change between the circle and the coil. What do the dark points above each other have in common?", "sin", "1/2", 0.5, 1)
            });
            bool sine = Random.Next(2) == 0; double m = (Random.Next(2) == 0 ? -1 : 1) * (0.15 + 0.01 * Random.Next(71)); m = Math.Round(m, 2); string f = sine ? "sin" : "cos", mt = Num(m); double a = (sine ? Math.Asin(m) : Math.Acos(m)) * 180 / Math.PI, b = sine ? 180 - a : -a;
            Questions.Add(new Question
            {
                Concept = "General solution with sin or cos", Marks = 3, Level = 2, Ask = $"Determine the general solution of `{f} x = {mt}`. Round angles to TWO decimal places.", Reply = Reply.General($"x = {Deg(a)} + k*360° or x = {Deg(b)} + k*360°").With(keys),
                Slips = { new Slip { Code = "one-family", Typed = () => $"x = {Deg(a)} + k*360°", Help = $"That is one family of angles. Where else in one turn is the {(sine ? "sine" : "cosine")} equal to this?" }, new Slip { Code = "wrong-second-family", Typed = () => $"x = {Deg(a)} + k*360° or x = {Deg(sine ? -a : 180 - a)} + k*360°", Help = sine ? "Points with the same height lie on the left and on the right: use `180° - x`." : "Points with the same `x`-coordinate lie above and below the axis: use `-x`." }, new Slip { Code = "period-of-tan", Typed = () => $"x = {Deg(a)} + k*180° or x = {Deg(b)} + k*180°", Help = "Half a turn changes the sign. Which period do `sin` and `cos` have?" } },
                Working = () => new[] { $"Calculator: `x = {Deg(a)}`", sine ? $"Second angle: `x = 180° - {(a < 0 ? $"({Deg(a)})" : Deg(a))} = {Deg(b)}`" : $"Second angle: `x = {Deg(b)}`, because `cos(-x) = cos x`", $"`x = {Deg(a)} + k * 360°` or `x = {Deg(b)} + k * 360°`, `k elem ZZ`" },
                Show = Look("Look at the dark points. How many are there in one turn, and what do they have in common?", f, mt, m, 1), Prove = Look("Every dark point has a lamp now.", f, mt, m, 2, Every((a, 360), (b, 360)))
            });
            double tm = (Random.Next(2) == 0 ? -1 : 1) * (0.3 + 0.1 * Random.Next(22)); tm = Math.Round(tm, 1); if (Math.Abs(tm) == 1) tm *= 1.2; tm = Math.Round(tm, 1); double ta = Math.Atan(tm) * 180 / Math.PI;
            Questions.Add(new Question
            {
                Concept = "General solution with tan", Marks = 2, Level = 2, Ask = $"Determine the general solution of `tan x = {Num(tm)}`. Round angles to TWO decimal places.", Reply = Reply.General($"x = {Deg(ta)} + k*180°").With(keys),
                Slips = { new Slip { Code = "period-of-tan", Typed = () => $"x = {Deg(ta)} + k*360°", Help = "These angles are right, but there are more. After how many degrees does `tan` repeat?" } }, Working = () => new[] { $"Calculator: `x = {Deg(ta)}`", $"`tan` repeats after half a turn: `x = {Deg(ta)} + k * 180°`, `k elem ZZ`" },
                Show = Look("The dark points lie on a line through the middle of the circle. How far is it from one to the next?", "tan", Num(tm), tm, 0), Prove = Look("One family of lamps is enough for tan.", "tan", Num(tm), tm, 2, Every((ta, 180)))
            });
            bool s2 = Random.Next(2) == 0; var (dt, dv) = Halves[Random.Next(6)]; double da = Math.Round((s2 ? Math.Asin(dv) : Math.Acos(dv)) * 180 / Math.PI, 6), db = s2 ? 180 - da : -da; string df = s2 ? "sin" : "cos";
            Questions.Add(new Question
            {
                Concept = "General solution of a double angle", Marks = 3, Level = 3, Ask = $"Determine the general solution of `{df} 2x = {dt}` without a calculator.", Reply = Reply.General($"x = {Num(da / 2)}° + k*180° or x = {Num(db / 2)}° + k*180°").With(keys),
                Slips = { new Slip { Code = "period-not-divided", Typed = () => $"x = {Num(da / 2)}° + k*360° or x = {Num(db / 2)}° + k*360°", Help = "Divide every term by 2, also `k * 360°`." }, new Slip { Code = "forgot-to-divide", Typed = () => $"x = {Num(da)}° + k*360° or x = {Num(db)}° + k*360°", Help = "These are the values of `2x`. What is `x`?" } },
                Working = () => new[] { $"`2x = {Num(da)}° + k * 360°` or `2x = {Num(db)}° + k * 360°`", $"`x = {Num(da / 2)}° + k * 180°` or `x = {Num(db / 2)}° + k * 180°`, `k elem ZZ`" },
                Show = Look("Let θ = 2x. First find every θ, and then every x.", df, dt, dv, 1), Prove = Look("The lamps show θ = 2x. Divide each angle by 2, and also the step of 360°.", df, dt, dv, 2, Every((da, 360), (db, 360)))
            });
            bool c5 = Random.Next(2) == 0; var (it, iv) = Halves[Random.Next(6)]; double ia = Math.Round((c5 ? Math.Acos(iv) : Math.Asin(iv)) * 180 / Math.PI, 6), ib = c5 ? -ia : 180 - ia; string fi = c5 ? "cos" : "sin"; double[] inside = Every((ia, 360), (ib, 360)).Where(t => t >= -180 && t <= 360).Distinct().OrderBy(t => t).ToArray();
            string number = it.Contains("sqrt") ? it.Contains("3") ? "sqrt(3)" : "sqrt(2)" : "1", given = $"2{fi} x {(iv < 0 ? "+" : "-")} {number} = 0", list = string.Join(" or ", inside.Select(t => $"x = {Num(t)}°")), turn = string.Join(" or ", inside.Where(t => t >= 0).Select(t => $"x = {Num(t)}°"));
            Questions.Add(new Question
            {
                Concept = "Solutions in an interval", Marks = 3, Level = 2, Ask = $"Solve for `x` if `{given}` and `x elem [-180° ; 360°]`. Don't use a calculator.", Reply = Reply.Values(list).With("x", "=", "°", "or", "−"),
                Working = () => new[] { $"`{fi} x = {it}`", $"`x = {Num(ia)}° + k * 360°` or `x = {Num(ib)}° + k * 360°`", $"Inside the interval: `{string.Join(" ; ", inside.Select(t => Num(t) + "°"))}`" },
                Show = Look("Read the interval on the axis. How many dark points lie in it?", fi, it, iv, 2), Prove = Look("These lamps are inside the interval.", fi, it, iv, 2, inside)
            });
            if (turn != list) Questions[Questions.Count - 1].Slips.Add(new Slip { Code = "negative-angles-missing", Typed = () => turn, Help = "These are right. The interval starts at `-180°`: try `k = -1` too." });
            int shift = 15 * (1 + Random.Next(4)); double one = (90 + shift) / 3.0, other = shift - 90;
            Questions.Add(new Question
            {
                Concept = "An equation with sin and cos", Marks = 4, Level = 3, Ask = $"Determine the general solution of `cos(2x - {shift}°) = sin x`.", Reply = Reply.General($"x = {Num(one)}° + k*120° or x = {Num(other)}° + k*360°").With(keys),
                Slips = { new Slip { Code = "one-family", Typed = () => $"x = {Num(one)}° + k*120°", Help = "That is one family. If `cos A = cos B`, then `A = B` or `A = -B`, each with `+ k * 360°`." }, new Slip { Code = "period-not-divided", Typed = () => $"x = {Num(one)}° + k*360° or x = {Num(other)}° + k*360°", Help = "In one family you divide by 3. Divide `k * 360°` too." } },
                Working = () => new[] { $"`cos(2x - {shift}°) = cos(90° - x)`", $"`2x - {shift}° = 90° - x + k * 360°` or `2x - {shift}° = -(90° - x) + k * 360°`", $"`3x = {90 + shift}° + k * 360°` or `x = {Num(other)}° + k * 360°`", $"`x = {Num(one)}° + k * 120°` or `x = {Num(other)}° + k * 360°`, `k elem ZZ`" }
            });
        }
    }
}
