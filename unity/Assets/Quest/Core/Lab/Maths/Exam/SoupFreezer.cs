using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Soup in a freezer: f(x) = b^x + q, for x ≥ s, gives the temperature at a time. Its inverse gives the time at a temperature. The learner moves the
    /// time, draws the graph of the inverse, and moves the inverse to the right, as for a thermometer that reads too high.
    /// </summary>
    public class SoupFreezer : MathsProblem
    {
        const string InkF = "1D4ED8", InkI = "C2410C", InkH = "7C3AED", Grey = "475569", Mine = "DC2626", Good = "10B981", LightF = "7DB4FF", LightI = "FDBA74", LightH = "C4A5FD"; const double High = 10.6;
        Fraction b, q, s, r, top; int d, n; bool open, before;                 // b^x + q for x >= s, its x-intercept r, and top = f(s); h is d to the right, asked from the place where it is n; open: "x > c"; before: the question asks for negative times
        Fraction Cut => q + 1; Fraction From => (n == 0 ? Cut : 0) + d; Fraction Level => n == 0 ? 0 : r; double F(double x) => Math.Pow(b.Value, x) + q.Value; double I(double x) => x > q.Value ? Math.Log(x - q.Value) / Math.Log(b.Value) : double.NaN;
        string Plus => q.Top < 0 ? $"- {-q}" : $"+ {q}"; string TextF => $"({b})^x {Plus}"; string Inner => $"x {(q.Top < 0 ? $"+ {-q}" : $"- {q}")}"; string TextI => $"log_({b}) ({Inner})";

        Plane plane; Curve inverse, moved, sketch; Outline edge, edgeI, bar, shiftArrow; Spot now, then, sJ, sK, sD, sB; Name nameI, nameH; LabSlider t, px, py, shift; LabChoice point; readonly Handle[] grips = new Handle[3]; Handle grip; readonly double[] gx = new double[3], gy = new double[3];
        Prop box; Shape red; double x0, x1, y0, y1; bool moving; Question asym, zero, formula, why, domain, asymI, draw, early, range; static readonly string[] Points = { "J, on the `x`-axis", "K, on the `y`-axis", "`D'`" };

        public override string Id => "exam-functions-log-inverse";
        public override string Title => "The soup in the freezer";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "Hot soup becomes cold in a freezer. Find the inverse of the exponential function, with its domain and its asymptote, draw its graph, and use it to read the time from the temperature.";
        public override string[] Problem => new[]
        {
            "Lindiwe cooks soup for a crèche in Kimberley. She puts a jar of hot soup into a freezer and measures its temperature the whole day.",
            $"The temperature is given by `f(x) = {TextF}`, for `x >= {s}`. Here `x` is the time in hours after 12:00, so a negative `x` is a time before 12:00. The temperature `f(x)` is in tens of degrees: 3 means 30 °C.",
            "D is the first point of the graph of `f`, and B is its `x`-intercept. The graph of `f^-1` is the reflection of the graph of `f` in the line `y = x`. With `f^-1` you put in a temperature, and you get the time."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 4", "NSC November 2025 P1, question 4", "NSC November 2023 P1, question 4", "NSC May/June 2023 P1, question 4" };
        public override string Model => "Real soup stays at about the same temperature for some time while it changes to ice. The function leaves this out. It also says that the soup never becomes quite as cold as the freezer.";
        public override string[] DataSheet => new[] { "`y = log_b x` means `b^y = x`, for `b > 0`, `b != 1` and `x > 0`", "The inverse of `f`: change the places of `x` and `y`", "`y = f(x - d)` is the graph of `f`, moved `d` units to the right" };

        void Choose()
        {
            var all = new (Fraction b, Fraction q, Fraction s, Fraction r, Fraction top)[]
            {
                (new Fraction(1, 2), -4, -3, -2, 4), (new Fraction(1, 3), -3, -2, -1, 6), (new Fraction(1, 4), -2, new Fraction(-3, 2), new Fraction(-1, 2), 6), (new Fraction(1, 4), -4, new Fraction(-3, 2), -1, 4), (new Fraction(2, 5), new Fraction(-5, 2), -2, -1, new Fraction(15, 4))
            };
            (b, q, s, r, top) = all[Random.Next(all.Length)]; d = 2 + Random.Next(q == -2 ? 2 : 3); n = Random.Next(2); open = Random.Next(2) == 0; before = Random.Next(2) == 0;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamColdRoom"; y0 = Math.Min(q.Value, s.Value) - 1; y1 = top.Value + 1; x0 = y0 - 0.9; x1 = top.Value + d + 1; double unit = High / (y1 - y0), mx = (x0 + x1) / 2, my = (y0 + y1) / 2;
            plane = new Plane(Scene, x0, x1, y0, y1, unit, unit, new V3(-mx * unit, -my * unit, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.86 };
            var mirror = plane.Line(Grey, (Math.Max(x0, y0), Math.Max(x0, y0)), (Math.Min(x1, y1), Math.Min(x1, y1))); mirror.Dashed = true; mirror.Pixels = 2; edge = plane.Line(InkF, (x0, q.Value), (x1, q.Value)); edgeI = plane.Line(InkI, (q.Value, y0), (q.Value, y1)); edge.Dashed = edgeI.Dashed = true; edge.Pixels = edgeI.Pixels = 2.5;
            var f = plane.Curve(InkF, F); f.From = s.Value; f.Pixels = 4; inverse = plane.Curve(InkI, I); inverse.To = top.Value; inverse.Pixels = 4; moved = plane.Curve(InkH, x => I(x - shift.Value)); moved.Pixels = 4; sketch = plane.Curve(Mine, Sketch); sketch.Pixels = 3.5; bar = plane.Line(Good); bar.Pixels = 9; shiftArrow = plane.Line(InkH); shiftArrow.Arrow = true; shiftArrow.Pixels = 4;
            plane.Spot("0F172A", s.Value, top.Value, "D", 45); sB = plane.Spot("0F172A", r.Value, 0, "B", 200); now = plane.Spot(InkF, 0, 0); then = plane.Spot(InkI, 0, 0); sJ = plane.Spot(Mine, 0, 0, "J", 60); sK = plane.Spot(Mine, 0, 0, "K", 20); sD = plane.Spot(Mine, 0, 0, "`D'`", 40);
            double e = x1 - 0.8; plane.Name("`f`", e, F(e), 90, InkF); nameI = plane.Name("`f^-1`", 0, 0, 180, InkI); nameH = plane.Name("`h`", 0, 0, 0, InkH); double m = Math.Max(x0, y0) + 0.7; plane.Name("`y = x`", m, m, 180, Grey);
            // The freezer stands in the empty corner of the axes. The red column is the temperature.
            double left = Math.Max(1.6, q.Value + d + 1.1), low = 1.1, wide = (x1 - 0.4 - left) * unit, high = (y1 - 0.3 - low) * unit; box = Scene.Add("FunctionsExamFreezer"); box.Scale = Math.Min(wide / 3.6, high / 2.75); box.At = plane.At(x1 - 0.4, low) + new V3(-1.8 * box.Scale, 0, -0.75); red = Scene.Shape("DC2626", 1, true);
            var marks = new List<(V3, V3)>(); for (int k = -4; k <= 6; k++) marks.Add((new V3(1.24, Height(k) - 0.008, 0.02), new V3(k == 0 ? 1.42 : 1.36, Height(k) + 0.008, 0.06))); var scale = Scene.Shape("334155"); scale.Boxes(marks); scale.Parent = box; red.Parent = box;

            t = Slider("t", "The time, at `x`", s.Value, Math.Floor((x1 - 0.2) * 4) / 4, 0.25, s.Value + 0.5); t.Format = v => Text.Num(v);
            point = Choice("point", "Which point do you move?", Points, Pick); point.Visible = () => Drawing; px = Slider("px", "`x`", Math.Ceiling((x0 + 0.2) * 4) / 4, Math.Floor((x1 - 0.2) * 4) / 4, 0.25, 0, "", () => Put(point.Index, px.Value, gy[point.Index])); py = Slider("py", "`y`", Math.Ceiling((y0 + 0.2) * 4) / 4, Math.Floor((y1 - 0.2) * 4) / 4, 0.25, 0, "", () => Put(point.Index, gx[point.Index], py.Value));
            px.Visible = () => Drawing && point.Index != 1; py.Visible = () => Drawing && point.Index != 0; shift = Slider("shift", "Move the graph of `f^-1` to the right", 0, d, 0.25, 0); shift.Visible = () => draw.Closed;
            grip = plane.Grip("time", "the time", 0, 0, (u, _) => t.Set(u), 0.25, InkF); for (int i = 0; i < 3; i++) { int k = i; grips[i] = plane.Grip("p" + i, new[] { "J", "K", "D′" }[i], 0, 0, (u, v) => { if (!Drawing) return; point.Index = k; Put(k, u, v); }, 0.25, Mine); }
            (gx[0], gy[1], gx[2], gy[2]) = (1.5, 1.5, 3, -0.5); Pick(); Ask();
            Formula = () => $"`f(x) = col({LightF} ; {TextF})`" + (moved.Visible && range.Closed ? $" and `h(x) = col({LightH} ; f^-1(x - {d}))`" : formula.Closed ? $" and `f^-1(x) = col({LightI} ; {TextI})`" : "");
            Read("The clock", () => { int all = (int)Math.Round(12 * 60 + t.Value * 60); return $"{all / 60 % 24:00}:{all % 60:00}"; }); ReadAfter(zero, "The soup", () => F(t.Value) - q.Value < 0.05 ? $"just above {Text.Num(q.Value * 10)} °C" : $"{Text.Num(F(t.Value) * 10, 0)} °C"); ReadAfter(draw, "On the graph of `f^-1`", () => $"`({Num(F(t.Value), 2)} ; {Num(t.Value)})`");
            Clear(); Message = "Move the time, and look at the soup and at the thermometer. How cold can the soup become?";
        }
        static double Height(double tens) => 0.62 + (tens + 4) * 0.155;
        /// <summary>The axes have numbers when B is known. The learner can draw when the asymptote of the inverse is known too, and after that the true graph appears.</summary>
        bool Drawing => zero.Closed && asymI.Closed && !draw.Closed; void Pick() { moving = true; px.Value = gx[point.Index]; py.Value = gy[point.Index]; moving = false; }
        void Put(int i, double u, double v) { if (moving) return; gx[i] = i == 1 ? 0 : Math.Max(px.Min, Math.Min(px.Max, u)); gy[i] = i == 0 ? 0 : Math.Max(py.Min, Math.Min(py.Max, v)); Pick(); }
        /// <summary>The curve from the asymptote through the three points of the learner. It is the true graph when the points are right.</summary>
        double Sketch(double x)
        {
            double W(double u) => Math.Log(u - q.Value); if (x <= q.Value || x > gx[2]) return double.NaN; var at = Enumerable.Range(0, 3).Where(i => gx[i] > q.Value).Select(i => (x: gx[i], y: gy[i])).OrderBy(o => o.x).ToList();
            for (int i = at.Count - 1; i > 0; i--) if (at[i].x - at[i - 1].x < 1e-9) at.RemoveAt(i); if (at.Count < 2) return double.NaN; int k = 1; while (k < at.Count - 1 && x > at[k].x) k++;
            return at[k - 1].y + (at[k].y - at[k - 1].y) * (W(x) - W(at[k - 1].x)) / (W(at[k].x) - W(at[k - 1].x));
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); bool done = draw.Closed, busy = Drawing; plane.Numbers = plane.Grid = zero.Closed; double x = t.Value, y = F(x), by = shift.Value;
            now.To(x, y); then.To(y, x); plane.Put(grip, x, y); then.Visible = inverse.Visible = nameI.Visible = done; edge.Visible = asym.Closed; edgeI.Visible = asymI.Closed; sketch.Visible = busy;
            if (done) { (gx[0], gy[1], gx[2], gy[2]) = (Cut.Value, r.Value, top.Value, s.Value); }
            sJ.To(gx[0], 0); sK.To(0, gy[1]); sD.To(gx[2], gy[2]); for (int i = 0; i < 3; i++) { var o = new[] { sJ, sK, sD }[i]; o.Visible = o.Name.Visible = busy || done; o.Colour = done ? InkI : Mine; plane.Put(grips[i], gx[i], gy[i]); grips[i].Visible = busy; }
            double at = I(y1 - 1.4) > 0 ? q.Value + Math.Pow(b.Value, y1 - 1.4) : q.Value + 0.05; nameI.To(at, y1 - 1.4); moved.Visible = nameH.Visible = done && by > 0; moved.To = top.Value + by; double low = I(top.Value * 0.55); nameH.To(top.Value * 0.55 + by, low); nameH.Side = 80; shiftArrow.Visible &= moved.Visible; if (shiftArrow.Visible) shiftArrow.To((top.Value, s.Value), (top.Value + by, s.Value));
            double cold = Math.Max(0, Math.Min(1, (y + 0.6) / 1.2)); box["Soup"].Colour = Mix("A9CBE0", "E8792B", cold); box["Ice"].Visible = y < 0; red.Boxes(new[] { (new V3(1.06, 0.42, -0.02), new V3(1.18, Height(y), 0.05)), (new V3(1.0, 0.38, -0.03), new V3(1.24, 0.6, 0.05)) });
        }
        void Clear() { bar.Visible = shiftArrow.Visible = false; }
        Action Look(string say, double at, double by = 0, Action also = null) => () => { Clear(); t.Set(at); shift.Set(by); also?.Invoke(); Message = say; };
        void Along(double from, double to) { bar.To((Math.Max(x0, from), 0), (Math.Min(x1, to), 0)); bar.Visible = true; }
        void Upward(double from, double to) { bar.To((0, from), (0, to)); bar.Visible = true; }

        Verdict Drawn()
        {
            if (!zero.Closed || !asymI.Closed) return Verdict.Unread("Answer questions 1.2 and 1.6 first. Then you see numbers on the axes and the asymptote of `f^-1`, and you can drag the three points.");
            bool Near(double u, double v) => Math.Abs(u - v) < 0.13; double own = r.Value; if (zero.Missed) try { own = Pair(zero.Typed).x; } catch (MathError) { }
            bool j = Near(gx[0], Cut.Value), k = Near(gy[1], r.Value) || Near(gy[1], own), e = Near(gx[2], top.Value) && Near(gy[2], s.Value); if (j && k && e) return Verdict.Right(); double part = ((j ? 1 : 0) + (k ? 1 : 0) + (e ? 1 : 0)) / 3.0;
            if (Near(gx[0], r.Value) && Near(gy[1], Cut.Value)) return Verdict.Wrong("drew-f-again", "J and K are now at the intercepts of `f`. For the inverse, `x` and `y` change places.", part);
            var bad = new[] { j ? "" : "J", k ? "" : "K", e ? "" : "`D'`" }.Where(o => o != "").ToArray(); return Verdict.Wrong("points-wrong", $"Look at {string.Join(" and ", bad)} again. Take the point on `f` that you know, and change the places of its two coordinates.", part);
        }

        void Ask()
        {
            string small = $"{q} < x <= {top}", first = $"({b})^({s})";
            Questions.Add(asym = new Question
            {
                Number = "1.1", Concept = "The asymptote of an exponential function", Marks = 1, Level = 1, Uses = new[] { "t" }, Ask = "Write down the equation of the asymptote of `f`.", Reply = Hinted(Reply.Equation($"y = {q}"), "such as y = 7"),
                Slips = { new Slip { Code = "sign-of-q", Typed = () => $"y = {-q}", Help = $"`({b})^x` comes near to 0. Which number does `f(x)` come near to then?" }, new Slip { Code = "vertical", Typed = () => $"x = {q}", Help = "That is a vertical line. The graph of `f` comes near to a horizontal line." }, new Slip { Code = "forgot-the-shift", Typed = () => "y = 0", Help = $"That is the asymptote of `y = ({b})^x`. The graph of `f` is lower." } },
                Working = () => new[] { $"`({b})^x` comes near to 0, so `f(x)` comes near to `{q}`: `y = {q}`" },
                Show = Look("Let the time become later and later. The soup becomes colder. Does its temperature go down without end?", x1 - 2), Prove = Look($"The dashed line `y = {q}` is the temperature of the freezer, {Say(q.Value * 10)} °C. The soup never becomes quite as cold.", x1 - 0.5)
            });
            Questions.Add(zero = new Question
            {
                Number = "1.2", Concept = "The x-intercept of an exponential function", Marks = 2, Level = 2, Uses = new[] { "t" }, Ask = "Calculate the coordinates of B.", Reply = Reply.Point(r, 0),
                Slips = { new Slip { Code = "sign-of-exponent", Typed = () => Point(-r, 0), Help = $"The base is smaller than 1. Is `({b})^x` larger than 1 for positive or for negative values of `x`?" }, new Slip { Code = "gave-y-intercept", Typed = () => Point(0, Cut), Help = "That is where `f` cuts the `y`-axis. At B, `y = 0`." }, new Slip { Code = "swapped-coordinates", Typed = () => Point(0, r), Help = "B is on the `x`-axis. Which coordinate is 0?" } },
                Working = () => new[] { $"`{TextF} = 0`, so `({b})^x = {-q}`", $"`x = {r}`, so `B({r} ; 0)`" },
                Show = Look("At B the soup is at 0 °C. Make `f(x) = 0`, and write both sides as powers with the same base.", s.Value + 0.25), Prove = Look($"`({b})^({r}) = {-q}`, so `f({r}) = 0`. At this time the thermometer shows 0 °C.", r.Value)
            });
            Questions.Add(formula = new Question
            {
                Number = "1.3", Concept = "The inverse of an exponential function with a shift", Marks = 3, Level = 2, Ask = "Determine the equation of `f^-1` in the form `y = ...`", Reply = Reply.Equation($"y = {TextI}", "y"),
                Slips =
                {
                    new Slip { Code = "sign-of-q", Typed = () => $"y = log_({b}) (x {Plus})", Help = $"You have `x = ({b})^y {Plus}`. Take `{(q.Top < 0 ? $"-{-q}" : $"{q}")}` to the other side. What happens to its sign?" }, new Slip { Code = "shift-outside", Typed = () => $"y = log_({b}) (x) {Plus}", Help = $"First get `({b})^y` alone on one side. Only then change to a logarithm." },
                    new Slip { Code = "forgot-the-shift", Typed = () => $"y = log_({b}) (x)", Help = $"That is the inverse of `y = ({b})^x`. What must you do with the `{q}`?" }, new Slip { Code = "base-upside-down", Typed = () => $"y = log_({1 / b}) ({Inner})", Help = $"The base stays `{b}`." }
                },
                Working = () => new[] { $"`x = ({b})^y {Plus}`", $"`{Inner} = ({b})^y`", $"`y = {TextI}`" },
                Show = Look("`f` changes a time into a temperature. The inverse changes the temperature back into the time. So change the places of `x` and `y`, and make `y` the subject.", s.Value + 0.5), Prove = Look($"Test it with B and D: `log_({b}) (0 {(q.Top < 0 ? $"+ {-q}" : $"- {q}")}) = {r}` and `log_({b}) ({top} {(q.Top < 0 ? $"+ {-q}" : $"- {q}")}) = {s}`.", s.Value)
            });
            Questions.Add(why = new Question
            {
                Number = "1.4", Concept = "Why the inverse is a function", Marks = 1, Level = 1, Ask = "Give a reason why `f^-1` is a function.",
                Options = new[] { "The soup has each temperature at only one time: `f` is one-to-one.", "The soup has only one temperature at each time: `f` is a function.", "The graph of `f` has an asymptote.", "The inverse of every function is a function." }, Right = 0,
                Why = "Each value of `y` on the graph of `f` belongs to only one value of `x`. So `f` is one-to-one, and then its inverse gives only one value for each `x`.",
                Show = Look("For the inverse, the temperature comes first. Does one temperature ever belong to two different times?", s.Value + 0.5), Prove = Look("The soup only becomes colder. A horizontal line cuts the graph of `f` in one point only.", 0)
            });
            Questions.Add(domain = new Question
            {
                Number = "1.5", Concept = "The domain of the inverse", Marks = 2, Level = 2, Uses = new[] { "t" }, Ask = "Determine the domain of `f^-1`.", Reply = Reply.Interval(small),
                Slips =
                {
                    new Slip { Code = "domain-of-f", Typed = () => $"x >= {s}", Help = "That is the domain of `f`. The domain of `f^-1` is the range of `f`." }, new Slip { Code = "forgot-the-start", Typed = () => $"x > {q}", Help = "The soup was not hotter than at the beginning. Calculate the height of D." },
                    new Slip { Code = "asymptote-included", Typed = () => $"{q} <= x <= {top}", Help = $"Does the soup ever have exactly the temperature of the freezer?" }, new Slip { Code = "start-left-out", Typed = () => $"{q} < x < {top}", Help = "D belongs to the graph of `f`." }
                },
                Working = () => new[] { $"`f({s}) = {first} {Plus} = {top}`, so the range of `f` is `{q} < y <= {top}`", $"Domain of `f^-1`: `{small}`" },
                Show = Look("You put temperatures into `f^-1`. The soup is hottest at D, at the beginning. Which temperatures does it have during the day?", s.Value), Prove = Look($"D is at the height `{top}`, and the asymptote is at `{q}`. The green part of the `x`-axis is the domain of the inverse.", s.Value, 0, () => Along(q.Value, top.Value))
            });
            Questions.Add(asymI = new Question
            {
                Number = "1.6", Concept = "The asymptote of the inverse", Marks = 1, Level = 1, Ask = "Write down the equation of the asymptote of `f^-1`.", Reply = Hinted(Reply.Equation($"x = {q}"), "such as x = 7"), Follow = () => After(asym, a => { double v = Expr.Read(a.Substring(a.IndexOf('=') + 1)).Value; return a.Contains("x") ? null : Reply.Equation($"x = {Num(v, 6)}"); }),
                Slips = { new Slip { Code = "same-asymptote", Typed = () => $"y = {q}", Help = "That is the asymptote of `f`. What does the reflection in `y = x` do to a horizontal line?" }, new Slip { Code = "sign-of-q", Typed = () => $"x = {-q}", Help = $"For which `x` is `{Inner} = 0`?" }, new Slip { Code = "forgot-the-shift", Typed = () => "x = 0", Help = $"That is the asymptote of `y = log_({b}) x`." } },
                Working = () => new[] { $"The asymptote of `f` is `y = {q}`, so the asymptote of `f^-1` is `x = {q}`." },
                Show = Look("The asymptote of `f` is a horizontal line. Think of its mirror image in the line `y = x`.", x1 - 2), Prove = Look($"The vertical dashed line `x = {q}` is the image of `y = {q}`.", x1 - 0.5)
            });
            Questions.Add(draw = new Question
            {
                Number = "1.7", Concept = "Draw the graph of the inverse", Marks = 3, Level = 2, Uses = new[] { "point", "px", "py" }, Ask = "Draw the graph of `f^-1` in the scene. Drag J to its `x`-intercept, K to its `y`-intercept, and `D'` to the image of D. You can also use the sliders.",
                Check = Drawn, Solve = () => { (gx[0], gy[1], gx[2], gy[2]) = (Cut.Value, r.Value, top.Value, s.Value); Pick(); },
                Why = $"The `y`-intercept of `f` is `{Point(0, Cut)}`, so `J{Point(Cut, 0)}`. `B{Point(r, 0)}` gives `K{Point(0, r)}`, and `D{Point(s, top)}` gives `D'{Point(top, s)}`.",
                Show = Look("Each point `(x ; y)` on `f` gives the point `(y ; x)` on `f^-1`. Which point of `f` gives a point on the `x`-axis?", 0), Prove = Look("The two graphs are mirror images in the dashed line `y = x`. Move the time, and look at the two points.", s.Value + 0.5)
            });
            string sign = before ? "<" : ">=", set = before ? $"{Cut} < x <= {top}" : $"{q} < x <= {Cut}", half = before ? $"x > {Cut}" : $"x <= {Cut}";
            Questions.Add(early = new Question
            {
                Number = "1.8", Concept = "The sign of the inverse", Marks = 2, Level = 3, Uses = new[] { "t" }, Ask = $"For which values of `x` is `f^-1(x) {sign} 0`?", Reply = Reply.Interval(set),
                Slips =
                {
                    new Slip { Code = "forgot-the-domain", Typed = () => half, Help = before ? $"`f^-1(x)` does not exist for every one of these values. How hot was the soup at the beginning?" : "`f^-1(x)` does not exist for every one of these values. How cold is the freezer?" }, new Slip { Code = "wrong-side", Typed = () => before ? $"{q} < x < {Cut}" : $"{Cut} <= x <= {top}", Help = $"These are the temperatures {(before ? "after" : "before")} 12:00." },
                    new Slip { Code = "gave-times", Typed = () => before ? $"{s} <= x < 0" : "x >= 0", Help = "Those are times. For `f^-1`, `x` is a temperature." }, new Slip { Code = "wrong-end-signs", Typed = () => before ? $"{Cut} <= x <= {top}" : $"{q} < x < {Cut}", Help = $"What is `f^-1({Cut})`? Look at the sign in the question." }
                },
                Working = () => new[] { $"`f^-1(x) = 0` at the `x`-intercept, `x = {Cut}`", $"The graph of `f^-1` is {(before ? "below" : "above")} the `x`-axis" + (before ? "" : ", or meets it,") + $" for `{set}`" },
                Show = Look($"`f^-1(x)` is the time. {(before ? "It is negative before 12:00" : "It is 0 at 12:00, and positive after 12:00")}. Which temperatures did the soup have then?", before ? r.Value : 0.5), Prove = Look($"The green part of the `x`-axis has the temperatures {(before ? "before 12:00" : "from 12:00 on")}. There the graph of `f^-1` is {(before ? "below" : "not below")} the axis.", 0, 0, () => Along(before ? Cut.Value : q.Value, before ? top.Value : Cut.Value))
            });
            string more = open ? ">" : ">=", less = open ? "<" : "<=", ends = $"{s} <= y {less} {Level}"; Fraction start = From;
            Questions.Add(range = new Question
            {
                Number = "1.9", Concept = "The y-values of the shifted inverse", Marks = 3, Level = 4, Uses = new[] { "shift" }, Ask = $"Another thermometer always shows {d}0 °C too much. When it shows `x` tens of degrees, the time is `h(x)`. So the graph of `h` is the graph of `f^-1`, moved {d} units to the right. Determine all the values of `h(x)` for `x {more} {start}`.", Reply = Hinted(Reply.Interval(ends), "such as −1 < y ≤ 4"),
                Slips =
                {
                    new Slip { Code = "forgot-the-end-of-the-graph", Typed = () => $"y {less} {Level}", Help = "The graph of `h` has an end. Where is the image of `D'`?" }, new Slip { Code = "wrong-direction", Typed = () => $"y {more} {Level}", Help = "The graph of `h` goes down from left to right. What happens to `h(x)` when `x` becomes larger?" },
                    new Slip { Code = "moved-the-y-values", Typed = () => $"{s + d} <= y {less} {Level + d}", Help = "A graph that moves to the right keeps its heights." }, new Slip { Code = "gave-x-values", Typed = () => $"{start} {less} x <= {top + d}", Help = "Those are values of `x`. The question asks for the values of `h(x)`." }, new Slip { Code = "wrong-end-signs", Typed = () => open ? $"{s} <= y <= {Level}" : $"{s} <= y < {Level}", Help = $"Does `x = {start}` belong to the question? Look at the sign." }
                },
                Working = () => new[] { $"`h(x) = f^-1(x - {d})`, so `h({start}) = f^-1({start - d}) = {Level}`", $"The graph of `h` decreases. It ends at `({top} + {d} ; {s}) = {Point(top + d, s)}`", $"`{ends}`" },
                Show = Look($"Move the graph {d} units to the right. Every point keeps its height. Which point of `f^-1` arrives at `x = {start}`?", 0, 0.25), Prove = Look($"At `x = {start}` the height is `{Level}`, and at the end of the graph it is `{s}`. The green part of the `y`-axis has the values of `h(x)`.", x1 - 0.5, d, () => { Upward(s.Value, Level.Value); shiftArrow.Visible = true; })
            });
        }
    }
}
