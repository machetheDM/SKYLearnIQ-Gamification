using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A farm reservoir whose water gauge is broken. Only the rate f′(x) = m(x − p)(x − q) is known, and the learner draws the level f above it, on the same x-axis.
    /// m is 3 or 6 (or −3, −6) and is chosen so that f has whole coefficients. The water in the tank stands at the same height as the point on the graph of f.
    /// </summary>
    public class ReservoirRate : MathsProblem
    {
        const string InkF = "1D4ED8", InkD = "047857", Mine = "B45309", More = "7C3AED", Good = "16A34A", Bad = "DC2626"; const double Wide = 10.4, High = 4.5, Low = 2.9, Foot = 3.5, Under = 3.1, Tank = 1.05;
        int m, p, q, d; bool rise, top, up;                                                                // the questions ask where f increases, for the local maximum, and where f is concave up
        int R => m * p * q; int A => m / 3; int B => -m * (p + q) / 2; Fraction Bend => new Fraction(p + q, 2); Fraction Peak => new Fraction(m * (q - p) * (q - p), 4);       // Peak: how far the turning point of f′ is from the x-axis, with the sign of m
        double F(double x) => ((A * x + B) * x + R) * x + d; double D(double x) => m * (x - p) * (x - q);
        string TextF => Poly("x", A, B, R, d); string TextD => Poly("x", m, -m * (p + q), R); int Max => m > 0 ? p : q; int Min => m > 0 ? q : p;
        string Outer => $"x < {p} or x > {q}"; string Inner => $"{p} < x < {q}"; string Up => m > 0 ? Outer : Inner; string Down => m > 0 ? Inner : Outer;

        Plane level, rate; Curve graph, sketch, bowl, dome, parabola, falls, climbs, more, moreF; Region left, middle, right; Outline link, across; Spot sP, sQ, sR, now, nowD, bend, start; Name nameF, nameUp, nameDown; readonly Handle[] grips = new Handle[3];
        Shape water, front, arrow, needle; Sign secret; LabSlider x, t, px, py; LabChoice point; Question inc, local, turn, bow, draw, find, never; double x0, x1, y0, y1, v0, v1, ux, from, to; readonly double[] gx = new double[2], gy = new double[2]; bool moving, playing, signs, bows, added;
        static readonly string[] Letters = { "A", "B", "C" };

        public override string Id => "exam-calculus-derivative-graph";
        public override string Title => "The reservoir without a gauge";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Read the graph of a derivative: find where the function increases, its turning points and its concavity. Then draw the function and find its equation.";
        public override string[] Problem => new[]
        {
            "Water runs into and out of a round reservoir on Lindiwe's farm near Middelburg in the Eastern Cape. The gauge that shows the water level is broken. But a meter in the pipes still shows how fast the level changes.",
            "Let `f(x)` be the water level in cm, `x` hours after midnight. The level is measured from a red mark on the wall, so it is negative when the water is below the mark. At `x = -2` the time is 22:00.",
            $"The meter gives the graph of the DERIVATIVE, `f'`, in cm per hour. It is a parabola that cuts the `x`-axis at `P({p} ; 0)` and `Q({q} ; 0)`, and the `y`-axis at `R(0 ; {R})`.",
            $"At midnight the water was {Math.Abs(d)} cm {(d > 0 ? "above" : "below")} the red mark: `f(0) = {d}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 5.3", "NSC November 2024 P1, question 9", "NSC November 2022 P1, question 8", "NSC November 2020 P1, question 8" };
        public override string Model => "In a real reservoir the rate doesn't follow one simple formula. The tank is drawn narrow, and is cut open so that you can see the water.";
        public override string[] DataSheet => new[] { "`f` increases where `f'(x) > 0`, and decreases where `f'(x) < 0`.", "Concave up: `f''(x) > 0`. Concave down: `f''(x) < 0`" };

        void Choose()
        {
            int w; do { w = new[] { 2, 3, 4, 4, 6, 6 }[Random.Next(6)]; m = (w == 6 ? 3 : w == 4 ? 3 * (1 + Random.Next(2)) : 6) * (Random.Next(2) * 2 - 1); p = Random.Next(-7, 4); q = p + w; }
            while (p == 0 || q == 0 || p + q == 0 || Math.Abs(R) > 30 || w == 3 && (p == -1 || p == -2) || w == 4 && (p == -1 || p == -3) && Math.Abs(m) == 3 || w == 2 && (p == 1 || p == -3) && m < 0);      // some papers have the last ones
            rise = Random.Next(2) == 0; top = Random.Next(2) == 0; up = Random.Next(2) == 0; do d = Random.Next(-24, 25); while (Math.Abs(d) < 5);
            x0 = Math.Min(p, 0) - 1.4; x1 = Math.Max(q, 0) + 1.4; ux = Wide / (x1 - x0); double[] ys = { F(p), F(q), d, 0 }, vs = { D(Bend.Value), R, 0 }; double pad = Math.Max(8, 0.3 * (ys.Max() - ys.Min())); y0 = Math.Floor(ys.Min() - pad); y1 = Math.Ceiling(ys.Max() + pad);
            pad = 0.32 * (vs.Max() - vs.Min()); v0 = vs.Min() - pad; v1 = vs.Max() + pad; from = to = Bend.Value; double edge = 0.03 * (y1 - y0); while (from > x0 && Inside(from - 0.05)) from -= 0.05; while (to < x1 && Inside(to + 0.05)) to += 0.05; bool Inside(double at) => F(at) > y0 + edge && F(at) < y1 - edge;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusFarm"; double uy = High / (y1 - y0), uv = Low / (v1 - v0), mid = (x0 + x1) / 2, tank = -Wide / 2 - 0.35 - Tank; Barrel(tank, uy);
            level = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-mid * ux, Foot - y0 * uy, 0)) { StepX = 1, NameY = "`f(x)`" }; rate = new Plane(Scene, x0, x1, v0, v1, ux, uv, new V3(-mid * ux, Under - v1 * uv, 0)) { StepX = 1, NameY = "`f'(x)`", TextY = _ => "" };
            left = rate.Region(Good, D, x0, p, 0.35); middle = rate.Region(Good, D, p, q, 0.35); right = rate.Region(Good, D, q, x1, 0.35); left.Colour = right.Colour = m > 0 ? Good : Bad; middle.Colour = m > 0 ? Bad : Good;
            graph = level.Curve(InkF, F); graph.Pixels = 4; sketch = level.Curve(Mine, Sketch); sketch.Pixels = 4; bowl = level.Curve(Good, F); dome = level.Curve(Bad, F); moreF = level.Curve(More, u => F(u) + Math.Sign(m) * t.Value * u); moreF.Dashed = true;
            parabola = rate.Curve(InkD, D); parabola.Pixels = 4; climbs = rate.Curve(Good, D); falls = rate.Curve(Bad, D); more = rate.Curve(More, u => D(u) + Math.Sign(m) * t.Value); more.Dashed = true; foreach (var c in new[] { bowl, dome, climbs, falls }) c.Pixels = 5.5; (m > 0 ? bowl : dome).From = (m > 0 ? climbs : falls).From = (m > 0 ? dome : bowl).To = (m > 0 ? falls : climbs).To = Bend.Value;
            link = level.Line("64748B"); across = level.Line("2563EB"); link.Dashed = across.Dashed = true; link.Pixels = across.Pixels = 2; var linkD = rate.Line("64748B"); linkD.Dashed = true; linkD.Pixels = 2; under = linkD;
            sP = rate.Spot("0F172A", p, 0, $"`P({p} ; 0)`", m > 0 ? 45 : 60); sQ = rate.Spot("0F172A", q, 0, $"`Q({q} ; 0)`", m > 0 ? 135 : 120); sR = rate.Spot("0F172A", 0, R, $"`R(0 ; {R})`", 20); now = level.Spot(InkF, 0, 0); nowD = rate.Spot(InkD, 0, 0); bend = level.Spot(More, Bend.Value, F(Bend.Value), $"`x = {Bend}`", 0); start = level.Spot(Mine, 0, d, $"`(0 ; {d})`", 0);
            nameF = level.Name("`f`", 0, 0, 0, InkF); nameUp = level.Name("concave up", 0, 0, 0, Good); nameDown = level.Name("concave down", 0, 0, 0, Bad);

            x = Slider("x", "Time, `x` hours after midnight", Math.Ceiling(from * 10) / 10, Math.Floor(to * 10) / 10, 0.1, Math.Ceiling(from * 10) / 10, "", () => playing = false);
            var play = Button("play", "Play", () => { if (playing) { playing = false; return; } if (x.Value >= x.Max - 1e-9) x.Value = x.Min; playing = true; }, true); play.Text = () => playing ? "Pause" : "Let the hours go by"; play.Visible = () => Seen;
            point = Choice("point", "Which point do you move?", Letters, Pick); px = Slider("px", "`x`", Math.Ceiling(x0 * 2) / 2, Math.Floor(x1 * 2) / 2, 0.5, 0, "", () => Put(point.Index, px.Value, Y(point.Index))); py = Slider("py", "`y`", y0, y1, 1, 0, "", () => Put(point.Index, X(point.Index), py.Value)); point.Visible = py.Visible = () => !Seen; px.Visible = () => !Seen && point.Index < 2;
            t = Slider("t", "The extra rate, `t`", 0, Math.Ceiling(1.35 * Math.Abs(Peak.Value)), 0.5, 0, "", () => added = true); t.Format = v => never.Closed ? Text.Num(v) : "?";
            for (int i = 0; i < 3; i++) { int n = i; grips[i] = level.Grip(Letters[i], "point " + Letters[i], 0, 0, (u, v) => { point.Index = n; Put(n, Math.Round(u * 2) / 2, Math.Round(v)); }, 0, i < 2 ? "DC2626" : "1D4ED8"); }
            gx[0] = Math.Ceiling(x0) + 0.5; gx[1] = Math.Floor(x1) - 0.5; Pick(); Ask();
            Formula = () => find.Closed ? $"`f(x) = {TextF}`" : $"`f'({p}) = 0`, `f'({q}) = 0`, `f(0) = {d}`";
            Read("Time", () => Clock(x.Value)); Read("Rate on the meter", () => find.Closed && never.Closed ? $"{Text.Num(D(x.Value), 1)} cm/h" : "?"); Read("Water level", () => Seen ? $"{Text.Num(F(x.Value), 1)} cm" : "?");
            Message = "The lower graph shows the RATE at which the level changes, and not the level itself. Move the time. The needle of the meter shows if the rate is positive (+) or negative (−).";
        }
        Outline under;
        static string Clock(double at) { int minutes = (int)Math.Round((at + 48) * 60) % 1440; return $"{minutes / 60:00}:{minutes % 60:00}"; }

        /// <summary>A round tank on legs, cut open, with the meter under it. The floor and the rim of the tank are at the bottom and the top of the plane, so that the water stands as high as the graph.</summary>
        void Barrel(double at, double uy)
        {
            var wall = Scene.Shape("A9B4BC"); water = Scene.Shape("3B9BD4", 0.92, true); front = Scene.Shape("8E9BA5"); arrow = Scene.Shape("FFFFFF", 1, true); var floor = Scene.Shape("7B858D"); var mark = Scene.Shape("DC2626", 1, true);
            V3 Round(double turn, double y, double r) => new V3(at + r * Math.Cos(turn), y, 0.4 - r * Math.Sin(turn) * 0.8); wall.Sheet(24, 1, (u, v) => Round(-Math.PI * u, Foot + High * v, Tank)); front.Sheet(24, 1, (u, v) => Round(Math.PI * (1 - u), Foot + High * v, Tank + 0.02));
            floor.Boxes(new[] { (new V3(at - Tank - 0.12, Foot - 0.3, -0.5), new V3(at + Tank + 0.12, Foot, 1.4)), (new V3(at - Tank - 0.08, Foot, 0.3), new V3(at - Tank, Foot + High + 0.05, 0.5)), (new V3(at + Tank, Foot, 0.3), new V3(at + Tank + 0.08, Foot + High + 0.05, 0.5)) });
            var legs = Scene.Shape("64707A"); legs.Boxes(new[] { -1.0, 1.0 }.SelectMany(k => new[] { 0.0, 1.0 }.Select(z => (new V3(at + k * (Tank - 0.12) - 0.07, 0, z - 0.07), new V3(at + k * (Tank - 0.12) + 0.07, Foot - 0.3, z + 0.07)))).Append((new V3(at - Tank + 0.1, 0.55, -0.04), new V3(at + Tank - 0.1, 0.67, 0.04))));
            var pipe = Scene.Shape("2F6FA8"); pipe.Tube(new[] { new V3(at, Foot - 0.3, 0.1), new V3(at, 0, 0.1) }, 0.1, 10); var rim = Scene.Shape("334155"); rim.Ring(0, 0.72); rim.At = new V3(at, Dial, -0.2); var dial = Scene.Shape("F8FAFC", 1, true); dial.Ring(0, 0.62); dial.At = new V3(at, Dial, -0.24); rim.Turn = dial.Turn = new V3(-90, 0, 0); needle = Scene.Shape("DC2626", 1, true);
            foreach (var (text, k) in new[] { ("+", 1), ("−", -1) }) { var tag = Scene.Label(text, at + 0.3, Dial + 0.36 * k, -0.3, 0.2, "0F172A"); tag.Card = false; tag.Pixels = 14; }
            double zero = Foot - y0 * uy; mark.Boxes(new[] { (new V3(at - Tank, zero - 0.025, 0.24), new V3(at - Tank + 0.45, zero + 0.025, 0.26)), (new V3(at + Tank - 0.45, zero - 0.025, 0.24), new V3(at + Tank, zero + 0.025, 0.26)) }); secret = Scene.Label("?", at, Foot + High * 0.55, -0.7, 0.8, "0F172A"); secret.Pixels = 26; middleX = at;
        }
        double middleX; const double Dial = 1.75;

        /// <summary>The level stays hidden until the learner has drawn it and has answered the questions before the drawing.</summary>
        bool Seen => inc.Closed && local.Closed && turn.Closed && bow.Closed && draw.Closed;
        double X(int i) => i < 2 ? gx[i] : 0; double Y(int i) => i < 2 ? gy[i] : Clamp(Sketch(0)); double Clamp(double y) => Math.Max(y0, Math.Min(y1, y));
        void Pick() { moving = true; px.Value = X(point.Index); py.Value = Math.Round(Y(point.Index)); moving = false; }
        void Put(int i, double u, double v)
        {
            if (moving) return; v = Clamp(v); if (i < 2) { u = Math.Max(px.Min, Math.Min(px.Max, u)); if (u == gx[1 - i]) u += u + 0.5 <= px.Max ? 0.5 : -0.5; gx[i] = u; gy[i] = v; }
            else { double by = v - Sketch(0), low = y0 - gy.Min(), high = y1 - gy.Max(); by = Math.Max(low, Math.Min(high, by)); gy[0] += by; gy[1] += by; }       // C moves the whole graph up or down
            Pick();
        }
        /// <summary>The learner's graph: the only cubic with turning points at A and B.</summary>
        double Sketch(double u) { double s = (u - gx[0]) / (gx[1] - gx[0]); return gy[0] + (gy[1] - gy[0]) * s * s * (3 - 2 * s); }

        protected override void Pose(double dt)
        {
            Scene.Fit(-Wide / 2 - 0.45 - 2 * Tank, Wide / 2 + 0.05, Under - Low, Foot + High, 66, Scene.ScreenHigh < 400 ? 52 : 62); bool seen = Seen;
            if (playing) { x.Value = Math.Min(x.Max, x.Value + dt * (x.Max - x.Min) / 9); if (x.Value >= x.Max - 1e-9) playing = false; }
            double u = x.Value, y = F(u), v = D(u), uy = High / (y1 - y0); level.StepY = 10; front.Visible = secret.Visible = !seen; water.Visible = seen;
            if (seen) { double at = Foot + (y - y0) * uy; water.Boxes(new[] { (new V3(middleX - Tank + 0.02, Foot, 0.28), new V3(middleX + Tank - 0.02, at, 0.34)) }); double big = Math.Sign(v) * Math.Min(1.1, 0.3 + 0.9 * Math.Abs(v / Peak.Value)); arrow.Visible = Math.Abs(v) > 0.02 * Math.Abs(Peak.Value); if (arrow.Visible) arrow.Arrow(new V3(middleX, at - 0.08 - Math.Max(0, big), 0.1), new V3(middleX, at - 0.08 - Math.Max(0, big) + big, 0.1), 0.05); } else arrow.Visible = false;
            double lean = Math.Max(-1.2, Math.Min(1.2, v / Math.Max(Math.Abs(Peak.Value), Math.Abs(R)))); needle.Arrow(new V3(middleX, Dial, -0.28), new V3(middleX + 0.52 * Math.Cos(lean), Dial + 0.52 * Math.Sin(lean), -0.28), 0.03);
            graph.Visible = seen && !bows; sketch.Visible = !seen; bowl.Visible = dome.Visible = nameUp.Visible = nameDown.Visible = seen && bows; bend.Visible = seen && bows; start.Visible = !seen && draw.Closed || seen && u < x.Min + 1e-9; start.Colour = seen ? InkF : Mine;
            parabola.Visible = !bows; climbs.Visible = falls.Visible = bows; left.Visible = middle.Visible = right.Visible = signs; more.Visible = added; moreF.Visible = added && seen && never.Closed;
            now.Visible = across.Visible = link.Visible = seen; now.To(u, y); nowD.To(u, v); nowD.Visible = under.Visible = v > v0 && v < v1; across.To((x0, y), (u, y)); link.To((u, y0), (u, y)); under.To((u, v), (u, v1));
            for (int i = 0; i < 3; i++) { grips[i].Visible = !draw.Closed; level.Put(grips[i], X(i), Y(i)); }
            bool phone = Scene.ScreenHigh < 400; sP.Name.Text = phone ? "P" : $"`P({p} ; 0)`"; sQ.Name.Text = phone ? "Q" : $"`Q({q} ; 0)`";      // on a phone the numbers on the axis are enough
            nameF.Visible = seen && !bows; double end = to - (to - Math.Max(q, 0)) * 0.3; nameF.To(end, F(end)); nameF.Side = m > 0 ? 180 : 0; double far = (q - p) * 0.42, b = Bend.Value; nameUp.To(m > 0 ? b + far : b - far, F(m > 0 ? b + far : b - far)); nameDown.To(m > 0 ? b - far : b + far, F(m > 0 ? b - far : b + far)); nameUp.Side = -90; nameDown.Side = 90;
        }

        Action Look(string say, double at, Action also = null, bool run = false) => () => { signs = bows = added = false; playing = run && Seen; x.Value = playing ? x.Min : Math.Round(Math.Max(x.Min, Math.Min(x.Max, at)), 6); also?.Invoke(); Message = say; };

        void Ask()
        {
            string want = rise ? "INCREASE" : "DECREASE", bowed = up ? "up" : "down"; bool after = m > 0 == up;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "A rate read from the graph of f′", Marks = 1, Level = 1, Unit = "cm/h", Ask = "How fast does the water level change at midnight, when `x = 0`? Give the rate in cm per hour, with a minus sign if the level falls.", Reply = Reply.Exact($"{R}"),
                Slips = { new Slip { Code = "sign", Typed = () => $"{-R}", Help = $"Read the graph of `f'` where it cuts the `y`-axis. Is that point above or below the `x`-axis?" } },
                Working = () => new[] { $"`f'(0) = {R}`: the graph of `f'` cuts the `y`-axis at `R(0 ; {R})`. So at midnight the level {(R > 0 ? "rises" : "falls")} by {Math.Abs(R)} cm per hour." },
                Show = Look("This graph shows the rate. Where on it is midnight?", 0), Prove = Look($"At `x = 0` the graph of `f'` is at R. The level {(R > 0 ? "rises" : "falls")} at {Math.Abs(R)} cm per hour.", 0)
            });
            Questions.Add(inc = new Question
            {
                Number = "1.2", Concept = "Where f increases or decreases, from the graph of f′", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` does `f` {want}?", Reply = Reply.Increasing(rise ? Up : Down),
                Slips =
                {
                    new Slip { Code = "sign-of-derivative", Typed = () => rise ? Down : Up, Help = $"There the graph of `f'` lies {(rise ? "below" : "above")} the `x`-axis. Is the rate positive or negative there?" },
                    new Slip { Code = "slope-of-derivative", Typed = () => $"x {(m > 0 == rise ? ">" : "<")} {Bend}", Help = $"That is where the graph of `f'` goes {(rise ? "up" : "down")}. But the question is about `f`: look at the SIGN of `f'(x)`." }
                },
                Working = () => new[] { $"`f` {(rise ? "increases" : "decreases")} where `f'(x) {(rise ? ">" : "<")} 0`: the graph of `f'` lies {(rise ? "above" : "below")} the `x`-axis.", $"`{(rise ? Up : Down)}`" },
                Show = Look("This graph shows the rate. What does the water level do when the rate is positive? And when it is negative?", p), Prove = Look("Green: the rate is positive, so the level rises. Red: the rate is negative, so the level falls.", p, () => signs = true)
            });
            Questions.Add(local = new Question
            {
                Number = "1.3", Concept = "A local maximum or minimum, from the graph of f′", Marks = 1, Level = 2, Uses = new[] { "x" }, Ask = $"Write down the `x`-coordinate of the local {(top ? "MAXIMUM" : "MINIMUM")} of `f`.", Reply = Reply.Values($"x = {(top ? Max : Min)}"),
                Slips =
                {
                    new Slip { Code = "other-turning-point", Typed = () => $"x = {(top ? Min : Max)}", Help = $"`f` has a turning point there. But does the level first {(top ? "fall and then rise, or first rise and then fall" : "rise and then fall, or first fall and then rise")}?" },
                    new Slip { Code = "turning-point-of-derivative", Typed = () => $"x = {Bend}", Help = "That is the turning point of `f'`. At a turning point of `f` the rate is 0." }
                },
                Working = () => new[] { $"At `x = {(top ? Max : Min)}`, `f'(x) = 0` and changes from {(top ? "positive to negative" : "negative to positive")}. So `f` first {(top ? "increases and then decreases" : "decreases and then increases")}." },
                Show = Look($"At a local {(top ? "maximum the level first rises, stands still for a moment, and then falls" : "minimum the level first falls, stands still for a moment, and then rises")}. What does the rate do?", Bend.Value),
                Prove = Look($"The colour changes from {(top ? "green to red: the level rises before this moment and falls after it" : "red to green: the level falls before this moment and rises after it")}.", top ? Max : Min, () => signs = true)
            });
            Questions.Add(turn = new Question
            {
                Number = "1.4", Concept = "The point of inflection, from the graph of f′", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = "Determine the `x`-coordinate of the point of inflection of `f`.", Reply = Reply.Values($"x = {Bend}"),
                Slips =
                {
                    new Slip { Code = "turning-points", Typed = () => $"x = {p} or x = {q}", Help = "Those are the turning points of `f`. At the point of inflection `f''(x) = 0`: there the graph of `f'` has gradient 0." }, new Slip { Code = "turning-points", Typed = () => $"x = {p}", Help = "That is a turning point of `f`. At the point of inflection `f''(x) = 0`." }, new Slip { Code = "turning-points", Typed = () => $"x = {q}", Help = "That is a turning point of `f`. At the point of inflection `f''(x) = 0`." },
                    new Slip { Code = "zero-for-inflection", Typed = () => "x = 0", Help = "At `x = 0` the graph cuts the `y`-axis. Look for the turning point of `f'`." }
                },
                Working = () => new[] { $"`f''(x) = 0` at the turning point of `f'`, halfway between P and Q: `x = ({p} + {(q < 0 ? $"({q})" : $"{q}")})/2`", $"`x = {Bend}`" },
                Show = Look("f″ is the gradient of the graph that you see. Where is this gradient 0?", p), Prove = Look("Here the graph of f′ turns. Before this moment and after it, the level bends in different ways.", Bend.Value, () => bows = true)
            });
            Questions.Add(bow = new Question
            {
                Number = "1.5", Concept = "Where f is concave up or down, from the graph of f′", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` is `f` concave {bowed}?", Reply = Reply.Interval($"x {(after ? ">" : "<")} {Bend}"), Follow = () => turn.Missed && Learners(turn.Typed) is Expr own && Expr.Real(own.Value) ? Reply.Interval($"x {(after ? ">" : "<")} {Neat(own.Value)}") : null,
                Slips =
                {
                    new Slip { Code = "other-concavity", Typed = () => $"x {(after ? "<" : ">")} {Bend}", Help = $"Your number is right. But concave {bowed} means that `f''(x)` is {(up ? "positive, so the graph of `f'` goes up" : "negative, so the graph of `f'` goes down")}." },
                    new Slip { Code = "sign-of-derivative", Typed = () => up ? Up : Down, Help = $"There `f'(x)` is {(up ? "positive" : "negative")}, so `f` {(up ? "increases" : "decreases")}. For the concavity you need the sign of `f''(x)`, the gradient of this graph." }
                },
                Working = () => new[] { $"Concave {bowed}: `f''(x) {(up ? ">" : "<")} 0`, so the graph of `f'` {(up ? "increases" : "decreases")}.", $"`x {(after ? ">" : "<")} {Bend}`" },
                Show = Look($"Concave {bowed} means that the gradient of f gets {(up ? "larger and larger" : "smaller and smaller")}. This graph IS the gradient of f. Where does it do that?", p), Prove = Look("Green: f′ increases, so f is concave up. Red: f′ decreases, so f is concave down.", Bend.Value, () => bows = true)
            });
            Questions.Add(draw = new Question
            {
                Number = "1.6", Concept = "Draw f from the graph of f′", Marks = 4, Level = 3, Uses = new[] { "point", "px", "py" },
                Ask = $"Draw a sketch graph of `f` in the upper plane. A and B are its turning points, and C is where it cuts the `y`-axis. Remember that `f(0) = {d}`. You can't know the heights of A and B yet, but the shape must be right. Move A and B first, and then C.",
                Check = Drawn, Solve = () => { gx[0] = p; gx[1] = q; gy[0] = Math.Round((y0 + y1) / 2 + Math.Sign(m) * (y1 - y0) / 5); gy[1] = Math.Round((y0 + y1) / 2 - Math.Sign(m) * (y1 - y0) / 5); Put(2, 0, d); },
                Why = $"`f` has a local maximum at `x = {Max}`, a local minimum at `x = {Min}` and a point of inflection at `x = {Bend}`. It cuts the `y`-axis at `(0 ; {d})`.",
                Show = Look("Compare the two planes: they have the same x-axis. Where the lower graph cuts its x-axis, the upper graph must turn.", p), Prove = Look("The tank is open now. The water stands as high as the point on the blue graph, and the white arrow shows how fast the level changes. This is the real graph: compare its shape with your sketch.", from, null, true)
            });
            Questions.Add(find = new Question
            {
                Number = "1.7", Concept = "The equation of f, from the graph of f′", Marks = 5, Level = 3, Ask = "`f` is a cubic function. Determine the equation of `f`, in the form `f(x) = ax^3 + bx^2 + cx + d`.", Reply = Reply.Expression($"f(x) = {TextF}"),
                Slips =
                {
                    new Slip { Code = "derivative-not-changed", Typed = () => $"f(x) = {Poly("x", m, -m * (p + q), R, d)}", Help = $"Differentiate your answer: is it `{TextD}`? In `f'(x) = 3ax^2 + 2bx + c` the numbers are `3a` and `2b`." },
                    new Slip { Code = "gives-derivative", Typed = () => $"f(x) = {TextD}", Help = "That is right for `f'(x)`. Now find the cubic function that has this derivative." },
                    new Slip { Code = "constant-missing", Typed = () => $"f(x) = {Poly("x", A, B, R, 0)}", Help = $"The derivative is right. But what is `f(0)`? It must be `{d}`." },
                    new Slip { Code = "factor-of-parabola", Typed = () => $"f(x) = {Poly("x", new Fraction(1, 3), -Bend, p * q, d)}", Help = $"Your `f'(x)` is 0 at P and Q, but does its graph also pass through `R(0 ; {R})`? Start with `f'(x) = k{Factor("x", p)}{Factor("x", q)}`." }
                },
                Working = () => new[]
                {
                    $"`f'(x) = k{Factor("x", p)}{Factor("x", q)}`, and at R: `{R} = k({-p})({-q})`", $"`k = {m}`, so `f'(x) = {TextD}`", $"`f'(x) = 3ax^2 + 2bx + c`, so `3a = {m}` and `a = {A}`", $"`2b = {-m * (p + q)}`, so `b = {B}`, and `c = {R}`", $"`d = f(0) = {d}`, so `f(x) = {TextF}`"
                },
                Show = Look("You know three points of this parabola: P, Q and R. First find the equation of f′. Then think: which cubic function has this derivative?", 0), Prove = Look("Now you know the level at any time. Check your equation: the graph and the water agree with it.", 0)
            });
            string what = m > 0 ? "fall" : "rise", limit = Num(Math.Abs(Peak.Value));
            Questions.Add(never = new Question
            {
                Number = "1.8", Concept = "Shift f′ so that f never turns", Marks = 3, Level = 4, Uses = new[] { "t" }, Reply = Reply.Interval($"t >= {limit}"), Follow = FollowNever,
                Ask = m > 0 ? "Suppose that a second pump brings `t` cm per hour more water, all the time. Then the rate is `g'(x) = f'(x) + t`. For which values of `t` does the level NEVER fall?" : "Suppose that a second pipe takes out `t` cm per hour more, all the time. Then the rate is `g'(x) = f'(x) - t`. For which values of `t` does the level NEVER rise?",
                Slips =
                {
                    new Slip { Code = "equal-allowed", Typed = () => $"t > {limit}", Help = $"Your number is right. Test it: with `t = {limit}` the rate is 0 at one moment only. Does the level {what} then?" },
                    new Slip { Code = "other-side", Typed = () => $"t <= {limit}", Help = $"Your number is right. But with a smaller `t`, is there still a time when the level {(m > 0 ? "falls" : "rises")}?" },
                    new Slip { Code = "sign-of-shift", Typed = () => $"t >= -{limit}", Help = $"Test `t = 0`: it is one of your values. Does the level never {what} then? The number `{limit}` is right, but look at its sign." }
                },
                Working = () => new[] { $"The {(m > 0 ? "lowest" : "highest")} rate is at `x = {Bend}`.", $"`f'({Bend}) = {Num(-Peak.Value)}`", $"`{Num(-Peak.Value)} {(m > 0 ? "+" : "-")} t {(m > 0 ? ">=" : "<=")} 0`, so `t >= {limit}`" },
                Show = Look($"Move `t`: the graph of the rate moves {(m > 0 ? "up" : "down")}. When does no part of it lie {(m > 0 ? "below" : "above")} the `x`-axis any more?", Bend.Value, () => { t.Value = Math.Round(Math.Abs(Peak.Value)) / 2; added = true; }),
                Prove = Look($"With `t = {limit}` the purple rate only touches the `x`-axis. The purple level stands still for one moment, but it never {(m > 0 ? "falls" : "rises")}.", Bend.Value, () => { t.Value = Math.Abs(Peak.Value); added = true; })
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowNever()
        {
            if (!find.Missed || Learners(find.Typed, "x") is not Expr own) return null;
            double f0 = own.At(_ => 0), f1 = own.At(_ => 1), f2 = own.At(_ => 2), f3 = own.At(_ => 3), a = (f3 - 3 * f2 + 3 * f1 - f0) / 6, b = (f2 - 2 * f1 + f0) / 2 - 3 * a, c = f1 - f0 - a - b, limit = -Math.Sign(m) * (c - b * b / (3 * a));
            return Expr.Real(limit) && a * m > 0 && limit > 0 && Math.Abs(own.At(_ => 5) - (((a * 5 + b) * 5 + c) * 5 + f0)) < 1e-6 ? Reply.Interval($"t >= {Neat(limit)}", rounded: 2) : null;
        }
        Verdict Drawn()
        {
            int left = gx[0] < gx[1] ? 0 : 1; double a = gx[left], b = gx[1 - left], fall = gy[left] - gy[1 - left], off = Math.Max(1, (y1 - y0) / 50); bool one = Math.Abs(a - p) < 0.26, two = Math.Abs(b - q) < 0.26, tall = Math.Abs(fall) > 0.1 * (y1 - y0), shape = tall && fall * m > 0, cut = Math.Abs(Sketch(0) - d) <= off;
            if (one && two && shape && cut) return Verdict.Right(); double part = (one ? 0.25 : 0) + (two ? 0.25 : 0) + (shape ? 0.25 : 0) + (cut && tall ? 0.25 : 0);
            if (!tall) return Verdict.Wrong("flat", "Your graph is almost flat. Which turning point is a maximum, and which one is a minimum? Put them at clearly different heights.", part);
            if (one && two && !shape) return Verdict.Wrong("upside-down", "The turning points are at the right `x`-values, but your graph is upside down. Where does the level rise?", part);
            if (!one || !two) return Verdict.Wrong(Math.Abs(a - Bend.Value) < 0.26 || Math.Abs(b - Bend.Value) < 0.26 ? "turning-point-of-derivative" : "turning-points", "Look at the `x`-values of A and B. The graph of `f` turns where `f'(x) = 0`.", part);
            return Verdict.Wrong("y-intercept", $"The shape is right. Now move C, so that the graph cuts the `y`-axis at `(0 ; {d})`.", part);
        }
    }
}
