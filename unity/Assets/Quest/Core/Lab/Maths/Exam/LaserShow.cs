using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// A light show. A laser on a turntable makes a spot at the height tan(x + p) on a screen, so its graph has asymptotes. A lamp on the rim of a wheel
    /// that turns K times as fast has the height a sin Kx or a cos Kx. The learner draws the graph of the lamp with two turning points, uses both graphs, and at the end
    /// draws the laser's graph after a shift with an x-intercept and the point 45° further on.
    /// </summary>
    public class LaserShow : MathsProblem
    {
        const string Laser = "DC2626", Lamp = "1D4ED8", Mine = "7C3AED", Level = "B45309", Answer = "16A34A"; const double Mid = 3.9, MachineX = -5.2, High = 3.4, Reach = 2.15;
        int p, low, high, a, K; string F; bool periodOfLamp;                      // f(x) = tan(x + p) and g(x) = a F Kx, from low to high
        Fraction m; int c, move, slide; int from, to, at, from2, to2, side, root; string sign, sign2, inside, inside2;

        Plane plane, stage; Curve f, g, sketch, moved; Outline ray, back, link, level, floor, ceiling, arc, spoke, one; readonly List<Outline> walls = new List<Outline>(), newWalls = new List<Outline>(); readonly Outline[] marks = new Outline[3]; Spot walker, light, second; Name nameF, nameG, nameH, nameAngle, nameA, nameOne;
        Prop laser, wheel; LabChoice mode, point; LabSlider x, px, py; readonly Handle[] grips = new Handle[2]; readonly double[] gx = new double[2], gy = new double[2]; Question draw; bool busy;
        LabChoice point2; LabSlider qx, qy; Curve tanSketch; readonly Handle[] tanGrips = new Handle[2]; readonly double[] tx = new double[2], ty = new double[2]; readonly List<Outline> sketchWalls = new List<Outline>(); Question drawTan;
        bool showLevel, showEnds, showH, showWalls; double levelAt; string mark = "";

        double Light(double v) => Tan(v + p); double Height(double v) => a * Value(F, K * v); string TextF => Wave(1, "tan", 1, p); string TextG => Wave(a, F, K);
        int Period => 360 / K; string Interval(int l, int h) => $"x elem [{l}° ; {h}°]"; List<int> Walls(int shift) => Enumerable.Range(-3, 7).Select(i => 90 + 180 * i - p + shift).Where(v => v >= low && v <= high).ToList();

        public override string Id => "exam-trig-graph-shift";
        public override string Title => "The laser and the lamp";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "A laser on a turntable and a lamp on a wheel make two graphs. Draw the graph of the lamp, move the graphs to the left or right, and read inequalities from them.";
        public override string[] Problem => new[]
        {
            "The science club of a school in Kariega builds a light show. A laser stands on a turntable, 1 m from a tall screen. It shines from both ends, so one of its two beams points towards the screen.",
            $"When the turntable has turned through the angle `x`, the light on the screen is `f(x) = {TextF}` metres above the middle of the screen. The graph of `f` is drawn.",
            $"A blue lamp sits on the rim of a wheel. The wheel turns {(K == 2 ? "two" : "three")} times as fast as the turntable. The lamp is `g(x) = {TextG}` metres above the middle of the wheel.",
            $"Both machines turn for `{Interval(low, high)}`. A negative angle is a turn in the other direction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 7", "NSC November 2025 P2, question 7", "NSC November 2018 P2, question 6", "NSC November 2023 P2, question 6", "NSC May/June 2023 P2, question 6" };
        public override string Model => "A real screen has an end, so the light leaves it when the beam is almost parallel to the screen. The function `f` has no highest value. A strong laser can damage eyes: a real show never points one at people.";
        public override string[] DataSheet => new[] { "`y = a sin kx` and `y = a cos kx`: the period is `(360°)/k`", "`y = tan(x + p)`: the period is 180°" };

        void Choose()
        {
            int Of(params int[] v) => v[Random.Next(v.Length)];
            while (true)
            {
                p = Of(-60, -30, 30, 45, 60); (low, high) = new[] { (-90, 180), (-180, 90), (-180, 180), (-135, 135) }[Random.Next(4)]; a = Of(-2, -1, 1, 2); K = Of(2, 3); F = Random.Next(2) == 0 ? "sin" : "cos"; periodOfLamp = Random.Next(2) == 0;
                m = new[] { new Fraction(2), new Fraction(3), new Fraction(-2), new Fraction(-3), new Fraction(1, 2), new Fraction(-1, 2) }[Random.Next(6)]; c = Of(-3, -2, -1, 1, 2, 3);
                move = Of(-1, 1) * Of(90, 180) / K; if (a * a == 1 && K == 2 && (Math.Abs(move) == 45 || F == "cos" && low == -90)) continue;       // these are in the papers
                slide = Of(-1, 1) * Of(10, 15, 20, 25); if (Walls(0).Count != 2 || Walls(slide).Count != 2 || Walls(slide).Concat(Walls(0)).Any(v => v == low || v == high)) continue;
                var parts = new[] { (-90, 90), (0, 180), (-180, 0), (0, 90), (-90, 0), (-45, 90), (-90, 45), (-90, 180), (-180, 90) }.Where(t => t.Item1 >= low && t.Item2 <= high).ToArray();
                (from, to) = parts[Random.Next(parts.Length)]; at = Of(-1, 0, 1); sign = new[] { "<", ">", "<=", ">=" }[Random.Next(4)]; if (at == 1 && sign == ">") continue;
                inside = Where(v => sign[0] == '>' ? Light(v) - at : at - Light(v), from, to, sign.Length > 1); if (inside == null || inside.Contains("or") || !Walls(0).Any(v => inside.StartsWith($"{v}°") || inside.EndsWith($" {v}°"))) continue;
                var ends = Pieces(inside)[0]; if (ends.high - ends.low < 15 || ends.low == from && ends.high == to) continue;
                (from2, to2) = parts[Random.Next(parts.Length)]; side = Of(-1, 1); root = Of(1, 2, 3); sign2 = new[] { "<", ">", "<=", ">=" }[Random.Next(4)]; double value = side * Math.Sqrt(root) / 2; if (F == "cos" && K == 2 && side == 1 && root == 1) continue;
                inside2 = Where(v => (sign2[0] == '>' ? 1 : -1) * (Value(F, K * v) - value), from2, to2, sign2.Length > 1); if (inside2 == null || Other2 == null) continue;
                var all = Pieces(inside2); if (all.Count > 2 || all.Any(t => t.high - t.low < 10) || Critical.Length < 2 || Critical.Length > 4) continue; return;
            }
        }
        /// <summary>The answer of somebody who forgets to turn the sign of the second inequality.</summary>
        string Other2 => Where(v => (sign2[0] == '>' ? -1 : 1) * (Value(F, K * v) - side * Math.Sqrt(root) / 2), from2, to2, sign2.Length > 1);
        /// <summary>The angles in the interval where sin or cos has exactly the value of the second inequality.</summary>
        int[] Critical => Enumerable.Range(from2, to2 - from2 + 1).Where(v => Math.Abs(Value(F, K * v) - side * Math.Sqrt(root) / 2) < 1e-9).ToArray();
        static List<(int low, int high)> Pieces(string text) => text == "" ? new List<(int, int)>() : text.Split(new[] { " or " }, StringSplitOptions.None).Select(t => { var n = t.Split('°'); return (int.Parse(n[0]), int.Parse(n[1].Substring(n[1].LastIndexOf(' ') + 1))); }).ToList();

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryLightHall"; laser = Scene.Add("TrigonometryLaser", MachineX, Mid); wheel = Scene.Add("TrigonometryLampWheel", MachineX, Mid); wheel.Scale = Math.Abs(a);
            double unit = 9.7 / (high - low + 20); plane = new Plane(Scene, low - 8, high + 12, -High, High, unit, 1, new V3(-2.3 - (low - 8) * unit, Mid, 0)) { StepX = Math.Abs(p) == 45 && K == 2 ? 45 : 30, StepY = 1, TextX = v => $"{Num(v)}°", BoardAlpha = 1 };
            stage = new Plane(Scene, -2.4, 2.3, -High, High, 1, 1, new V3(MachineX, Mid, 0)) { Board = null, Grid = false, Numbers = false, Axes = false };
            foreach (int v in Walls(0)) walls.Add(Wall(v, Grey)); foreach (int v in Walls(slide)) newWalls.Add(Wall(v, Mine));
            f = plane.Curve(Laser, Light); g = plane.Curve(Lamp, Height); sketch = plane.Curve(Mine, Sketch); moved = plane.Curve(Mine, v => 0); foreach (var d in new[] { f, g, sketch, moved }) { d.From = low; d.To = high; }
            floor = plane.Line(Lamp, (low, -Math.Abs(a)), (high, -Math.Abs(a))); ceiling = plane.Line(Lamp, (low, Math.Abs(a)), (high, Math.Abs(a))); level = plane.Line(Level); foreach (var d in new[] { floor, ceiling, level }) { d.Dashed = true; d.Pixels = 2.5; }
            for (int i = 0; i < marks.Length; i++) { marks[i] = plane.Line(Answer); marks[i].Pixels = 7; }
            link = plane.Line(Laser); link.Dashed = true; link.Pixels = 2; walker = plane.Spot(Laser, 0, 0); walker.Pixels = 6;
            ray = stage.Line("22C55E"); back = stage.Line("22C55E"); ray.Pixels = back.Pixels = 3.5; one = stage.Line("CBD5E1", (0, 0), (1, 0)); one.Dashed = true; one.Pixels = 2; arc = stage.Line("FBBF24"); arc.Pixels = 2.5; spoke = stage.Line("CBD5E1"); spoke.Dashed = true; spoke.Pixels = 2;
            light = stage.Spot(Laser, 0, 0); light.Pixels = 7; second = stage.Spot(Mine, 0, 0); second.Pixels = 7; nameAngle = stage.Name($"`x {(p > 0 ? "+" : "-")} {Math.Abs(p)}°`", 0, 0, 0, "92400E"); nameOne = stage.Name("1 m", 0.5, 0, 270); nameA = stage.Name($"{Math.Abs(a)} m", 0, 0, 90);
            // The names of the graphs: f on a steep part, g at a turning point.
            int f0 = new[] { 63, -63, 117, -117, 243, -243 }.Select(v => v - p).First(v => v > low + 12 && v < high - 12); nameF = plane.Name("`f`", f0, Light(f0), 0, Laser); int g0 = Turns.OrderByDescending(v => Walls(0).Min(w => Math.Abs(w - v))).First(); nameG = plane.Name("`g`", g0, Height(g0), Height(g0) > 0 ? 90 : 270, Lamp); nameH = plane.Name("`h`", 0, 0, 90, Mine);

            mode = Choice("mode", "What do you want to turn?", new[] { "The laser: `f`", "The lamp: `g`" }, () => { Clear(); Message = mode.Index == 0 ? (DrawingTan ? "Turn the laser and watch the light. Then drag C and D, so that your purple graph is the graph of `f` after the shift." : "Turn the laser. The light on the screen and the point on the graph have the same height.") : Drawing ? "Turn the lamp and watch its height. Then drag A and B, so that your purple graph shows this height for every `x`." : "The lamp and the point on the graph have the same height."; });
            x = Slider("x", "The turntable has turned by `x`", low, high, 5, 10, "°");
            point = Choice("point", "Which point do you move?", new[] { "A", "B" }, Pick); point.Visible = () => Drawing && mode.Index == 1;
            px = Slider("px", "The place of this point: `x`", low, high, 15, 0, "°", () => Put(point.Index, px.Value, gy[point.Index])); py = Slider("py", "The height of this point: `y`", -3, 3, 0.5, 0, "", () => Put(point.Index, gx[point.Index], py.Value)); px.Visible = py.Visible = () => Drawing && mode.Index == 1;
            for (int i = 0; i < 2; i++) { int n = i; grips[i] = plane.Grip("AB"[i].ToString(), "point " + "AB"[i], 0, 0, (u, v) => { point.Index = n; Put(n, u, v); }, 0, Mine); }
            // The second drawing: the graph of f after the shift of 1.6, with C at an x-intercept and D 45° further on.
            point2 = Choice("point2", "Which point do you move?", new[] { "C", "D" }, Pick2); point2.Visible = () => DrawingTan && mode.Index == 0;
            qx = Slider("qx", "The place of this point: `x`", low, high, 5, 0, "°", () => Put2(point2.Index, qx.Value, ty[point2.Index])); qy = Slider("qy", "The height of this point: `y`", -3, 3, 0.5, 0, "", () => Put2(point2.Index, tx[point2.Index], qy.Value)); qx.Visible = qy.Visible = () => DrawingTan && mode.Index == 0;
            for (int i = 0; i < 2; i++) { int n = i; tanGrips[i] = plane.Grip("CD"[i].ToString(), "point " + "CD"[i], 0, 0, (u, v) => { point2.Index = n; Put2(n, u, v); }, 0, Mine); }
            tanSketch = plane.Curve(Mine, TanSketch); tanSketch.From = low; tanSketch.To = high; tanSketch.Pixels = 4.5; for (int i = 0; i < 8; i++) sketchWalls.Add(Wall(low, Mine));
            Put(0, -60, 0.5); Put(1, 60, -0.5); Put2(0, low + 20, 1); Put2(1, low + 50, 2); Ask(); Read("`x`", () => $"`{Num(x.Value)}°`"); Read("`f(x)`", () => { double v = Light(x.Value); return Expr.Real(v) ? Num(v, 2) + " m" : "no value"; }); Read("`g(x)`", () => draw.Closed ? Num(Height(x.Value), 2) + " m" : "?");
            Formula = () => mode.Index == 0 ? $"`f(x) = {TextF}`" : $"`g(x) = {TextG}`"; Message = "Read the problem. Then turn the laser and the lamp with the slider.";
        }
        Outline Wall(int v, string colour) { var l = plane.Line(colour, (v, -High), (v, High)); l.Dashed = true; l.Pixels = 2.5; return l; }

        // ---- the drawing: a wave with A at one turning point and B at the next one
        bool Drawing => draw != null && !draw.Closed; int First => (F == "sin" ? 90 : 0) / K; IEnumerable<int> Turns => Enumerable.Range(-9, 19).Select(i => First + i * 180 / K).Where(v => v >= low && v <= high);
        double Sketch(double v) => gx[0] == gx[1] ? double.NaN : (gy[0] + gy[1]) / 2 + (gy[0] - gy[1]) / 2 * Cos(180 * (v - gx[0]) / (gx[1] - gx[0]));
        void Pick() { busy = true; px.Value = gx[point.Index]; py.Value = gy[point.Index]; busy = false; }
        void Put(int i, double u, double v) { if (busy) return; gx[i] = Math.Max(low, Math.Min(high, Math.Round(u / 15) * 15)); gy[i] = Math.Max(-3, Math.Min(3, Math.Round(v * 2) / 2)); Pick(); }
        Verdict Drawn()
        {
            if (gx[0] == gx[1]) return Verdict.Unread("A and B are above each other. Put them at two turning points that are next to each other.");
            if (Enumerable.Range(0, 91).All(i => Math.Abs(Sketch(low + i * 4) - Height(low + i * 4)) < 1e-9)) return Verdict.Right();
            bool tall = Math.Abs(gy[0]) == Math.Abs(a) && gy[0] == -gy[1], wide = Math.Abs(gx[0] - gx[1]) == 180 / K, placed = Turns.Contains((int)gx[0]) && Turns.Contains((int)gx[1]); double part = ((tall ? 1 : 0) + (wide ? 1 : 0) + (placed ? 1 : 0)) / 3.0;
            if (!wide) return Verdict.Wrong("period", $"Look at the period. From a highest point to the NEXT lowest point is half of a period.", part);
            if (!tall) return Verdict.Wrong("amplitude", "Look at the amplitude. How high and how low does the lamp go?", part);
            return placed ? Verdict.Wrong("upside-down", "Your turning points are at the right angles, but the graph is upside down. Work out `g(x)` at A.", part) : Verdict.Wrong("intercepts", "The shape is right, but it stands at the wrong place. Work out `g(0°)` and compare it with your graph.", part);
        }

        // ---- the second drawing: tan with C at an x-intercept and D 45° further on. Its asymptotes follow C and D.
        bool DrawingTan => drawTan != null && !drawTan.Closed; double Moved(double v) => Light(v - slide); string TextMoved => Wave(1, "tan", 1, p - slide);
        List<int> Zeros(int shift) => Enumerable.Range(-3, 7).Select(i => 180 * i - p + shift).Where(v => v >= low && v <= high).ToList();
        double TanSketch(double v) => tx[0] == tx[1] ? double.NaN : ty[0] + (ty[1] - ty[0]) * Tan(45 * (v - tx[0]) / (tx[1] - tx[0]));
        List<double> SketchWalls => tx[0] == tx[1] ? new List<double>() : Enumerable.Range(-20, 41).Select(i => tx[0] + (tx[1] - tx[0]) * (2 + 4 * i)).Where(v => v > low && v < high).Distinct().ToList();
        void Pick2() { busy = true; qx.Value = tx[point2.Index]; qy.Value = ty[point2.Index]; busy = false; }
        void Put2(int i, double u, double v) { if (busy) return; tx[i] = Math.Max(low, Math.Min(high, Math.Round(u / 5) * 5)); ty[i] = Math.Max(-3, Math.Min(3, Math.Round(v * 2) / 2)); Pick2(); }
        Verdict DrawnTan()
        {
            if (tx[0] == tx[1]) return Verdict.Unread("C and D are above each other. Put C at an `x`-intercept and D 45° to its right.");
            double d = tx[1] - tx[0]; bool Defined(double v) => Math.Abs(Cos(v + p - slide)) > 0.2 && Math.Abs(Cos(45 * (v - tx[0]) / d)) > 0.2;
            var test = Enumerable.Range(0, 361).Select(i => low + i * (high - low) / 360.0).Where(Defined).ToList();
            if (test.Count > 20 && test.All(v => Math.Abs(TanSketch(v) - Moved(v)) < 1e-9)) return Verdict.Right();
            bool axis = ty[0] == 0, cut = axis && Zeros(slide).Contains((int)tx[0]), step = Math.Abs(d) == 45, tall = step && ty[1] == Math.Sign(d); double part = ((cut ? 1 : 0) + (step ? 1 : 0) + (tall ? 1 : 0)) / 3.0;
            string Side(int m) => m < 0 ? "left" : "right";
            if (!axis) return Verdict.Wrong("intercept", "C must be on the `x`-axis, at a place where the new graph cuts it.", part);
            if (!cut && Zeros(0).Contains((int)tx[0])) return Verdict.Wrong("not-moved", $"C is at an `x`-intercept of `f`. The new graph is `f` moved {Math.Abs(slide)}° to the {Side(slide)}, and its `x`-intercepts move too.", part);
            if (!cut && Zeros(-slide).Contains((int)tx[0])) return Verdict.Wrong("p-direction", $"You moved C {Math.Abs(slide)}° to the {Side(-slide)}. To the {Side(slide)}, every `x` becomes {(slide > 0 ? "larger" : "smaller")}.", part);
            if (!cut) return Verdict.Wrong("intercept", "C is on the `x`-axis, but the new graph doesn't cut it there. Where is the new graph 0?", part);
            if (!step) return Verdict.Wrong("spacing", "C is right. Now put D 45° to the right of C.", part);
            return Verdict.Wrong("height", "C is right. How high is the new graph 45° after an `x`-intercept? Think of `tan 45°`.", part);
        }

        void Clear() { showLevel = showEnds = showH = showWalls = false; mark = ""; }
        Action Look(int which, string say, double turn, Action also = null) => () => { mode.Index = which; Clear(); x.Value = turn; also?.Invoke(); Message = say; };

        protected override void Pose(double dt)
        {
            See(Scene, -7.6, 7.6, Mid - High - 0.1, Mid + High + 0.1, 66, 62, 6); bool lamp = mode.Index == 1, seen = draw.Closed; double v = x.Value, u = v + p, y = lamp ? Height(v) : Light(v); bool hit = Expr.Real(y) && Math.Abs(y) <= High;
            laser.Visible = !lamp; wheel.Visible = lamp; laser["Tube"].Turn = new V3(0, 0, u); double turn = K * v + (F == "cos" ? 90 : 0) + (a < 0 ? 180 : 0); wheel["Wheel"].Turn = new V3(0, 0, turn);
            // Both beams go on until they meet the screen or leave the picture.
            (double, double) End(double angle) { double dx = Cos(angle), dy = Sin(angle), t = 9; if (dx > 1e-9) t = Math.Min(t, 1 / dx); if (dx < -1e-9) t = Math.Min(t, -Reach / dx); if (Math.Abs(dy) > 1e-9) t = Math.Min(t, High / Math.Abs(dy)); return (t * dx, t * dy); }
            ray.Visible = back.Visible = one.Visible = arc.Visible = nameAngle.Visible = nameOne.Visible = !lamp; ray.To((0, 0), End(u)); back.To((0, 0), End(u + 180)); double half = u / 2; arc.Points = Math.Abs(u) < 1 ? new (double, double)[0] : Plane.Round(0, 0, 0.62, 0, u); nameAngle.To(0.62 * Cos(half), 0.62 * Sin(half)); nameAngle.Side = Cos(half) > 0.3 && Math.Abs(half) < 80 ? (half < 0 ? 250 : 110) : half;
            light.Visible = hit; light.Colour = lamp ? Lamp : Laser; light.To(lamp ? Math.Abs(a) * Cos(turn) : 1, hit ? y : 0); spoke.Visible = nameA.Visible = lamp; spoke.To((0, 0), (Math.Abs(a) * Cos(turn), Math.Abs(a) * Sin(turn))); nameA.To(Math.Abs(a) * 0.55 * Cos(turn), Math.Abs(a) * 0.55 * Sin(turn)); nameA.Side = turn + 90;
            second.Visible = lamp && showH; second.To(Math.Abs(a) * Cos(turn + K * -move), Math.Abs(a) * Sin(turn + K * -move));
            bool tanDrawing = DrawingTan && !lamp; tanSketch.Visible = tanDrawing; for (int i = 0; i < 2; i++) { tanGrips[i].Visible = tanDrawing; plane.Put(tanGrips[i], tx[i], ty[i]); }
            var sw = tanDrawing ? SketchWalls : new List<double>(); for (int i = 0; i < sketchWalls.Count; i++) { sketchWalls[i].Visible = i < sw.Count; if (i < sw.Count) sketchWalls[i].To((sw[i], -High), (sw[i], High)); }
            g.Visible = nameG.Visible = seen && !showWalls && !tanDrawing; sketch.Visible = !seen && lamp; for (int i = 0; i < 2; i++) { grips[i].Visible = !seen && lamp; plane.Put(grips[i], gx[i], gy[i]); }
            walker.Visible = hit && (seen || !lamp); walker.Colour = link.Colour = lamp ? Lamp : Laser; walker.To(v, hit ? y : 0); link.Visible = hit; if (hit) link.To((plane.Of(stage.At(light.X, 0)).x, y), (v, y));
            level.Visible = showLevel; level.To((low, levelAt), (high, levelAt)); floor.Visible = ceiling.Visible = showEnds; foreach (var w in newWalls) w.Visible = showWalls;
            moved.Visible = showH || showWalls; nameH.Visible = showH; if (showH || showWalls) { moved.F = showWalls ? w => Light(w - slide) : (Func<double, double>)(w => Height(w - move)); moved.Dashed = showWalls; double best = Turns.Select(t => t + move).Where(t => t >= low && t <= high).OrderByDescending(t => Math.Abs(t - nameG.X)).First(); nameH.To(best, Height(best - move)); nameH.Side = Height(best - move) > 0 ? 90 : 270; }
            var pieces = Pieces(mark); for (int i = 0; i < marks.Length; i++) { marks[i].Visible = i < pieces.Count; if (i < pieces.Count) marks[i].To((pieces[i].low, 0), (pieces[i].high, 0)); }
        }

        void Ask()
        {
            string Side(int d) => d < 0 ? "left" : "right"; int swing = periodOfLamp ? 360 : 180, per = periodOfLamp ? Period : 180;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Period of a graph", Marks = 1, Level = 1, Unit = "°", Ask = $"Write down the period of `{(periodOfLamp ? "g" : "f")}`, in degrees.", Reply = Reply.Exact($"{per}").With("°"),
                Slips = periodOfLamp ? new List<Slip> { new Slip { Code = "k-forgotten", Typed = () => "360", Help = $"That is the period of `y = {F} x`. The wheel of the lamp turns faster." }, new Slip { Code = "times-k", Typed = () => $"{360 * K}", Help = "The wheel turns faster, so the period becomes shorter, not longer." }, new Slip { Code = "half-period", Typed = () => $"{180 / K}", Help = "That is from a highest point to the next lowest point. A period is the whole wave." } }
                    : new List<Slip> { new Slip { Code = "period-of-sin", Typed = () => "360", Help = "The laser shines from both ends. After which turn is the light at the same place again, and moves in the same way?" }, new Slip { Code = "shift-for-period", Typed = () => $"{Math.Abs(p)}", Help = "That number moves the graph to the left or right. How far is it from one asymptote to the next?" } },
                Working = () => new[] { periodOfLamp ? $"`(360°)/{K} = {per}°`" : "The graph of `tan` repeats after 180°. The shift doesn't change that." },
                Show = periodOfLamp ? Look(1, "Turn the lamp from here. After how many degrees of `x` has the wheel turned once?", 0) : Look(0, "Turn the laser from here. After how many degrees does a beam shine on the same place again?", low + 45), Prove = periodOfLamp ? Look(1, $"The wheel turns once when `x` grows by {per}°.", 0) : Look(0, "The two beams change places after 180°. The distance between the asymptotes is 180° too.", 10)
            });
            var zeros = Enumerable.Range(-9, 19).Select(i => (F == "sin" ? 0 : 90) + 180 * i).Where(v => v % K == 0).Select(v => v / K).Where(v => v >= low && v <= high).ToArray(); var turns = Turns.ToArray();
            Questions.Add(draw = new Question
            {
                Number = "1.2", Concept = "Draw a sine or cosine graph", Marks = 3, Level = 2, Uses = new[] { "point", "px", "py" },
                Ask = $"Draw the graph of `g(x) = {TextG}` on the same axes as `f`. Drag A to a turning point of `g`, and B to the turning point next to it. The rest of the wave follows A and B. You may use the sliders.",
                Check = Drawn, Solve = () => { mode.Index = 1; gx[0] = turns[0]; gx[1] = turns[1]; gy[0] = Height(turns[0]); gy[1] = Height(turns[1]); Pick(); },
                Why = $"The amplitude is {Math.Abs(a)} and the period is {Period}°. The turning points are at {string.Join(", ", turns.Select(v => $"{v}°"))}, and `g({turns[0]}°) = {Height(turns[0])}`. The `x`-intercepts are at {string.Join(", ", zeros.Select(v => $"{v}°"))}.".Replace(" -", " −"),
                Show = Look(1, "Turn the lamp first. Watch its height: where is it highest, and where lowest? A and B must stand there on the graph.", 0), Prove = Look(1, "This is the graph of `g`. Turn the lamp: the point on the graph has the same height as the lamp.", 30)
            });
            string outside = $"{Sum((m, "g(x)"), (c, ""))}"; Fraction big = (m.Top < 0 ? -m : m) * Math.Abs(a), least = -big + c, most = big + c;
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Range after a change", Marks = 2, Level = 2, Ask = $"Write down the range of `y = {outside}`.", Reply = Reply.Interval($"{least} <= y <= {most}").With("y", "≤", "<", "≥", "∈", "[", ";", "]", "/", "−"),
                Slips = { new Slip { Code = "range-of-g", Typed = () => $"{-Math.Abs(a)} <= y <= {Math.Abs(a)}", Help = "That is the range of `g`. Now change every height as the new equation says." }, new Slip { Code = "forgot-q", Typed = () => $"{-big} <= y <= {big}", Help = $"You multiplied. The number {Num(c).Replace("-", "−")} still moves every height." }, new Slip { Code = "multiplied-all", Typed = () => { var l = (new Fraction(-Math.Abs(a)) + c) * (m.Top < 0 ? -m : m); var h = (new Fraction(Math.Abs(a)) + c) * (m.Top < 0 ? -m : m); return $"{l} <= y <= {h}"; }, Help = "Multiply first, and then add or subtract. Which part of the equation is multiplied?" } },
                Working = () => new[] { $"Range of `g`: `{-Math.Abs(a)} <= g(x) <= {Math.Abs(a)}`", $"Range of `{Sum((m, "g(x)"))}`: `{-big} <= {Sum((m, "g(x)"))} <= {big}`", $"{(c > 0 ? "Add" : "Subtract")} {Math.Abs(c)}: `{least} <= y <= {most}`" },
                Show = Look(1, "Begin with the lamp: what are its highest and its lowest place? Then change these two heights as the equation says.", 0), Prove = Look(1, $"`g` stays between the dashed lines. The highest and lowest values of `{outside}` are {most} and {least}.".Replace(" -", " −").Replace("and −", "and −"), 0, () => showEnds = true)
            });
            var (s, w) = Simpler(F, -K * move); string answer = Wave(a * s, w, K); var (s2, w2) = Simpler(F, K * move); string opposite = Wave(a * s2, w2, K), inBrackets = Wave(a, F, K, -K * move);
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Equation after a shift", Marks = 2, Level = 3, Ask = $"The graph of `g` moves {Math.Abs(move)}° to the {Side(move)}. It becomes the graph of `h`. Determine the equation of `h` in its simplest form.", Reply = SimplestWave(answer),
                Slips = new List<Slip>
                {
                    new Slip { Code = "p-direction", Typed = () => opposite, Help = $"To move a graph to the {Side(move)}, write `x {(move < 0 ? "+" : "-")} {Math.Abs(move)}°` in the place of `x`." }, new Slip { Code = "shift-not-multiplied", Typed = () => Wave(a, F, K, -move), Help = $"Put brackets around `x {(move < 0 ? "+" : "-")} {Math.Abs(move)}°`: the {K} multiplies both parts." },
                    new Slip { Code = "other-sign", Typed = () => Wave(-a * s, w, K), Help = "You have the right ratio. Check its sign with one point of the graph." }
                }.Where(t => t.Code != "p-direction" || opposite != answer).ToList(),
                Working = () => new[] { $"`h(x) = {Wave(a, F, 1).Replace(F + " x", "")}{F} {K}(x {(move < 0 ? "+" : "-")} {Math.Abs(move)}°) = {inBrackets}`", $"`h(x) = {answer}`" },
                Show = Look(1, $"Every point of `g` moves {Math.Abs(move)}° to the {Side(move)}. Which `x` gives `h` the height that `g` has at 0°?", 0), Prove = Look(1, $"The purple graph is `h`. It belongs to the purple place on the wheel, {Math.Abs(K * move)}° {(move < 0 ? "ahead of" : "behind")} the lamp.", 20, () => showH = true)
            });
            var piece = Pieces(inside)[0]; bool Is(int v) => Walls(0).Contains(v); string far = Where(v => { double t = Light(v); bool past = Is(piece.high) ? v >= piece.high : Is(piece.low) && v <= piece.low; return past ? 1 : (sign[0] == '>' ? t - at : at - t); }, from, to, sign.Length > 1); int edge = Is(piece.low) ? piece.low : piece.high;
            Questions.Add(new Question
            {
                Number = "1.5.1", Concept = "Inequality with tan from the graph", Marks = 2, Level = 3, Ask = $"Use the graphs. For which values of `x`, with `{Interval(from, to)}`, is `f(x) {sign} {at}`?", Reply = Reply.Interval(inside).With("x", "<", "≤", ">", "≥", "°", "or", "−"),
                Slips = far == null || far == inside ? new List<Slip>() : new List<Slip> { new Slip { Code = "past-the-asymptote", Typed = () => far, Help = "One end is right. But follow the graph: what happens to `f` at the asymptote?" } },
                Working = () => new[] { $"`f(x) = {at}` where `x {(p > 0 ? "+" : "-")} {Math.Abs(p)}° = {45 * at}°`, and again after each 180°", $"The graph has an asymptote at `x = {edge}°`. `f` has no value there.", $"`{inside}`" },
                Show = Look(0, $"The dashed line has the height {at}. Where is the red graph {(sign[0] == '>' ? "above" : "below")} it? Remember the asymptotes.".Replace(" -", " −"), 0, () => { showLevel = true; levelAt = at; }), Prove = Look(0, $"On the green part of the `x`-axis the red graph is {(sign[0] == '>' ? "above" : "below")} the dashed line.", 0, () => { showLevel = true; levelAt = at; mark = inside; })
            });
            string half = Times(new Fraction(side, 2), root), scaled = Times(new Fraction(side * a, 2), root), turned = a < 0 ? (sign2[0] == '>' ? "<" : ">") + sign2.Substring(1) : sign2, number = root == 1 ? "1" : $"sqrt({root})", asked = $"{Wave(2, F, K)} {(side > 0 ? "-" : "+")} {number} {sign2} 0", other = Other2;
            Questions.Add(new Question
            {
                Number = "1.5.2", Concept = "Trigonometric inequality with a graph", Marks = 4, Level = 4, Ask = $"Use the graphs. For which values of `x`, with `{Interval(from2, to2)}`, is `{asked}`?", Reply = Reply.Interval(inside2).With("x", "<", "≤", ">", "≥", "°", "or", "−"),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => other, Help = a < 0 ? "Your angles are right. If you multiply by a negative number, the sign of the inequality turns round." : "Your angles are right. Look again at which side of the line you need." } },
                Working = () => new[] { $"`{Wave(1, F, K)} {sign2} {half}`", a == 1 ? $"So `g(x) {turned} {scaled}`" : $"Multiply by {a}: `{TextG} {turned} {scaled}`, so `g(x) {turned} {scaled}`".Replace("by -", "by −"), $"`g(x) = {scaled}` at {string.Join(", ", Critical.Select(v => $"`x = {v}°`"))}", $"From the graph: `{inside2}`" },
                Show = Look(1, $"First write the inequality with only `{F} {K}x` on the left. Then make the left side equal to `g(x)`. Which height on the graph must you look for?", 0), Prove = Look(1, $"The dashed line has the height `{scaled}`. On the green parts of the `x`-axis the inequality is true.", Critical[0], () => { showLevel = true; levelAt = a * side * Math.Sqrt(root) / 2; mark = inside2; })
            });
            string Two(List<int> v) => string.Join(" or ", v.Select(t => $"x = {t}°")); var wrong = Walls(-slide);
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Asymptotes after a shift", Marks = 2, Level = 2, Ask = $"The graph of `f` moves {Math.Abs(slide)}° to the {Side(slide)}. Write down the equations of the asymptotes of the new graph for `{Interval(low, high)}`.", Reply = Reply.Values(Two(Walls(slide))).With("x", "=", "°", "or", "−"),
                Slips = new List<Slip> { new Slip { Code = "asymptotes-of-f", Typed = () => Two(Walls(0)), Help = "These are the asymptotes of `f`. They move with the graph." }, new Slip { Code = "p-direction", Typed = () => Two(wrong), Help = $"To the {Side(slide)}, every `x` becomes {(slide > 0 ? "larger" : "smaller")}." } }.Where(t => t.Code != "p-direction" || wrong.Count > 0).ToList(),
                Working = () => new[] { $"`f` has its asymptotes where `x {(p > 0 ? "+" : "-")} {Math.Abs(p)}° = 90° + k * 180°`: `{Two(Walls(0))}`".Replace("° or x", "°` or `x"), $"{Math.Abs(slide)}° to the {Side(slide)}: `{Two(Walls(slide))}`".Replace("° or x", "°` or `x") },
                Show = Look(0, "At an asymptote the beam is parallel to the screen. Every point of the graph moves by the same angle, and so does an asymptote.", Walls(0)[0]), Prove = Look(0, "The purple graph is the new one. Its asymptotes moved with it.", 0, () => showWalls = true)
            });
            int z = Zeros(slide).First(v => v + 45 <= high); var cuts = Zeros(slide);
            Questions.Add(drawTan = new Question
            {
                Number = "1.7", Concept = "Draw a tan graph after a shift", Marks = 3, Level = 3, Uses = new[] { "point2", "qx", "qy" },
                Ask = $"Draw the graph of `f` after it moves {Math.Abs(slide)}° to the {Side(slide)}. Drag C to an `x`-intercept of the new graph, and D to the point of the new graph 45° to the right of C. The asymptotes and the rest of the graph follow C and D. You may use the sliders.",
                Check = DrawnTan, Solve = () => { mode.Index = 0; tx[0] = z; tx[1] = z + 45; ty[0] = 0; ty[1] = 1; Pick2(); },
                Why = $"The new graph is `y = {TextMoved}`. It cuts the `x`-axis at {string.Join(" and ", cuts.Select(v => $"{v}°"))}. 45° after an `x`-intercept its height is 1, because `tan 45° = 1`. Its asymptotes are at {string.Join(" and ", Walls(slide).Select(v => $"{v}°"))}.".Replace(" -", " −"),
                Show = Look(0, $"Begin with an `x`-intercept of the red graph. Every point moves {Math.Abs(slide)}° to the {Side(slide)}. Then think of `tan 45°`.", 0), Prove = Look(0, $"The dashed purple graph is the new one: `y = {TextMoved}`. It is 0 at {z}°, and 1 at {z + 45}°.".Replace(" -", " −"), 0, () => showWalls = true)
            });
        }
    }
}
