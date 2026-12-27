using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A metal leaf between the graph of f(x) = ax², x ≥ 0, and the graph of its inverse, a square root. The middle vein is y = x. The learner moves P on one
    /// edge and P' on the other, or looks at the whole parabola to see why only one half has an inverse that is a function.
    /// </summary>
    public class SilverLeaf : MathsProblem
    {
        const string InkF = "1D4ED8", InkI = "C2410C", InkN = "7C3AED", Grey = "475569", Red = "DC2626", Strip = "D97706", Good = "10B981", LightF = "7DB4FF", LightI = "FDBA74", LightN = "C4A5FD";
        Fraction S, k, from, to;                                // f(x) = x²/S, so the tip of the leaf is L(S ; S). A is the point with x = k, and the strip goes from x = from to x = to
        Fraction a => 1 / S; Fraction Of(Fraction x) => x * x / S; double Size => S.Value; double F(double x) => x * x / Size; double I(double x) => x < 0 ? double.NaN : Math.Sqrt(x * Size);
        string A => a.Top == 1 && a.IsWhole ? "" : $"{a} "; string TextF => $"{A}x^2"; string TextI => Rooted(S); static readonly double Two = Math.Sqrt(2);
        static string Rooted(Fraction s) => s.IsWhole ? IsSquare(s.Top) ? $"{Root(s.Top)}sqrt(x)" : $"sqrt({s}x)" : $"sqrt(({s.Top}x)/{s.Low})";
        /// <summary>A fraction of √2.</summary>
        static string Times2(Fraction f) => (f.Top == 1 ? "sqrt(2)" : $"{f.Top}sqrt(2)") + (f.IsWhole ? "" : $"/{f.Low}");

        Plane plane; Curve f, inverse, left, image, strip; Outline mirror, bar, axisBar, level, upright, strip2; readonly Outline[] posts = new Outline[2]; Spot sP, sQ, sA, sL; readonly Spot[] cut = new Spot[2], cut2 = new Spot[2]; Name nameF, nameI, nameN, nameM; Prop leaf; Shape pole; LabChoice mode; LabSlider x, c; Handle grip;
        Question number, inverted, why, other, tip, domain, longest; bool half, taped, taped2;     // half: only the left half of the parabola is in the picture; taped: the strip is on the lower edge, taped2: and on the upper edge

        public override string Id => "exam-functions-mirror-parabola";
        public override string Title => "The silver leaf";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "One edge of a metal leaf is half of a parabola, and the other edge is its inverse. Find the equation of the inverse, see why only half of the parabola is used, and calculate how wide the leaf is.";
        public override string[] Problem => new[]
        {
            "The silver tree grows on the slopes of Table Mountain. An artist in Cape Town makes a large metal leaf of this tree for a garden. On both axes 1 unit is 10 cm.",
            $"The lower edge of the leaf is a part of the graph of `f(x) = ax^2`, for `x >= 0`. `A{Point(k, Of(k))}` is a point on this edge.",
            "The upper edge is a part of the graph of `f^-1`. It is the mirror image of the lower edge in the line `y = x`, which is the middle vein of the leaf. The two edges meet at the origin and at L, the tip of the leaf.",
            "P is a point on the lower edge, and `P'` is its mirror image on the upper edge."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 5", "NSC November 2023 P1, question 4", "NSC November 2022 P1, question 5" };
        public override string Model => "The leaf of a real silver tree is only about as long as your hand, and it is narrower. Its edges are not exactly parabolas.";
        public override string[] DataSheet => new[] { "The inverse of `f`: change the places of `x` and `y`", "The image of `(x ; y)` in the line `y = x` is `(y ; x)`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`" };

        void Choose()
        {
            var all = new List<(Fraction, Fraction, Fraction, Fraction)>(); Fraction h = new Fraction(1, 2);
            foreach (var (s, places, ends) in new[]
            {
                (new Fraction(4), new Fraction[] { 2, 3 }, new Fraction[] { 1, 2, 3 }), (5, new Fraction[] { 2, 3, 4 }, new Fraction[] { 1, 2, 3, 4 }), (6, new Fraction[] { 2, 3, 4 }, new Fraction[] { 1, 2, 3, 4 }), (8, new Fraction[] { 2, 4, 6 }, new Fraction[] { 2, 4, 6 }),
                (9, new Fraction[] { 3, 6 }, new Fraction[] { 3, 6 }), (10, new Fraction[] { 4, 5, 6 }, new Fraction[] { 2, 4, 5, 6, 8 }), (9 * h, new Fraction[] { 3 * h, 3 }, new Fraction[] { 3 * h, 3 }), (5 * h, new Fraction[] { 2 }, new Fraction[] { 1, 2 })
            })
                foreach (var p in places) foreach (var u in ends) foreach (var v in ends) if (u.Value < v.Value && u != p && v != p || ends.Length == 2 && u.Value < v.Value) all.Add((s, p, u, v));
            (S, k, from, to) = all[Random.Next(all.Count)];
        }

        protected override void Build()
        {
            Choose(); double unit = 7.4 / Size; Scene.Room = "FunctionsExamSilverTrees"; plane = new Plane(Scene, -0.45 * Size, 1.55 * Size, -0.22 * Size, 1.2 * Size, unit, unit, new V3(-0.5 * Size * unit, 0.8 * Size * unit, 0)) { StepX = Size < 3 ? 0.5 : 1, StepY = Size < 3 ? 0.5 : 1, BoardAlpha = 0.34 };
            leaf = Scene.Add("FunctionsExamLeaf"); leaf.Scale = 7.4; pole = Scene.Shape("6B7780"); pole.Boxes(new[] { (new V3(-0.62 * 7.4 - 0.09, -0.1, 0.06), new V3(-0.62 * 7.4 + 0.09, 0.66 * 7.4, 0.24)) });
            mirror = plane.Line(Grey); mirror.Dashed = true; mirror.Pixels = 2.2; left = plane.Curve(InkN, F); left.To = 0; image = plane.Curve(InkN, v => -I(v)); image.From = 0; f = plane.Curve(InkF, F); inverse = plane.Curve(InkI, I); f.From = inverse.From = 0; f.Pixels = inverse.Pixels = left.Pixels = image.Pixels = 4;
            strip = plane.Curve(Strip, F); strip.From = from.Value; strip.To = to.Value; strip2 = plane.Line(Strip, Enumerable.Range(0, 41).Select(i => from.Value + (to - from).Value * i / 40).Select(v => (F(v), v)).ToArray()); strip.Pixels = strip2.Pixels = 9; axisBar = plane.Line(Good, (F(from.Value), 0), (F(to.Value), 0)); axisBar.Pixels = 9;
            for (int i = 0; i < 2; i++) { var v = i == 0 ? from : to; posts[i] = plane.Line(Grey); posts[i].Dashed = true; posts[i].Pixels = 2; cut[i] = plane.Spot(Red, 0, 0); cut2[i] = plane.Spot(Red, 0, 0); } level = plane.Line(Red); upright = plane.Line(Red); level.Pixels = upright.Pixels = 2.5; level.Dashed = upright.Dashed = true;
            bar = plane.Line(Red); bar.Pixels = 5; sA = plane.Spot("0F172A", k.Value, F(k.Value), $"`A{Point(k, Of(k))}`", -30); sL = plane.Spot("0F172A", Size, Size, "L", 45); sP = plane.Spot(InkF, 0, 0, "P", -60); sQ = plane.Spot(InkI, 0, 0, "`P'`", 150);
            nameF = plane.Name("`f`", 1.09 * Size, F(1.09 * Size), 180, InkF); nameI = plane.Name("`f^-1`", 1.4 * Size, I(1.4 * Size), 270, InkI); nameN = plane.Name("", 0, 0, 200, InkN); nameM = plane.Name("`y = x`", -0.17 * Size, -0.17 * Size, 180, Grey);

            mode = Choice("mode", "What do you want to see?", new[] { "The leaf", "The whole parabola" }, () => Clear()); x = Slider("x", "P, at `x`", 0, Size, 0.25, Math.Round(Size * 0.8) / 4 * 1, "", () => Clear()); x.Visible = () => mode.Index == 0; x.Format = v => tip.Closed ? Text.Num(v) : "?";
            c = Slider("c", "Move the red line", 0, Math.Floor(Size * 4) / 4, 0.25, Math.Round(Size * 2) / 4); c.Visible = () => mode.Index == 1; c.Format = v => tip.Closed ? Text.Num(v) : "?"; grip = plane.Grip("P", "P", 0, 0, (u, _) => x.Set(u), 0.25, InkF); Ask();
            Formula = () => mode.Index == 1 && half ? $"`f(x) = col({LightN} ; {(number.Closed ? TextF : "ax^2")})` for `x <= 0`" + (other.Closed ? $" and `f^-1(x) = col({LightN} ; -{TextI})`" : "") : mode.Index == 1 ? $"`f(x) = {(number.Closed ? TextF : "ax^2")}` for all real `x`" : $"`f(x) = col({LightF} ; {(number.Closed ? TextF : "ax^2")})`" + (inverted.Closed ? $" and `f^-1(x) = col({LightI} ; {TextI})`" : " for `x >= 0`");
            ReadAfter(tip, "P", () => mode.Index == 0 ? $"`{Point(x.Value, F(x.Value))}`" : "–"); ReadAfter(tip, "`P'`", () => mode.Index == 0 ? $"`{Point(F(x.Value), x.Value)}`" : "–"); ReadAfter(longest, "`PP'`", () => mode.Index == 0 ? Text.Num(Two * Math.Abs(x.Value - F(x.Value)), 2) : "–");
            Clear(); Message = "Drag P along the lower edge. Its mirror image moves along the upper edge.";
        }

        protected override void Pose(double dt)
        {
            bool whole = mode.Index == 1, seen = other.Closed; double s = Size; if (whole) plane.Window(-1.2 * s, 1.5 * s, -1.12 * s, 1.2 * s); else plane.Window(-0.45 * s, 1.55 * s, -0.22 * s, 1.2 * s); plane.Fill(66, 62); plane.Numbers = plane.Grid = tip.Closed;
            double low = Math.Max(plane.X0, plane.Y0), high = Math.Min(plane.X1, plane.Y1), v = x.Value, y = F(v), h = c.Value, w = I(h); mirror.To((low, low), (high, high)); mirror.Visible = nameM.Visible = !whole || half || seen;
            // The leaf hangs just behind the plane, so that the curves lie on its edges.
            double far = 1 + 0.12 / Math.Max(4, Scene.Distance); var o = plane.At(0, 0); leaf.At = new V3(Scene.Target.X + (o.X - Scene.Target.X) * far, Scene.Target.Y + (o.Y - Scene.Target.Y) * far, 0.12); leaf.Scale = 7.4 * far; leaf.Visible = pole.Visible = !whole;
            f.Visible = nameF.Visible = !whole || !half; inverse.Visible = nameI.Visible = !whole || (seen && !half); left.Visible = whole; image.Visible = whole && seen; nameN.Visible = whole && half; if (whole && half) { nameN.Text = "`f`, `x <= 0`"; nameN.To(-0.7 * s, F(0.7 * s)); }
            bool leafy = !whole && !taped; sP.Visible = sQ.Visible = bar.Visible = leafy; sP.Name.Visible = sQ.Name.Visible = leafy; sP.To(v, y); sQ.To(y, v); bar.To((v, y), (y, v)); grip.Visible = leafy; plane.Put(grip, v, y); sA.Visible = sA.Name.Visible = leafy; sL.Visible = sL.Name.Visible = !whole;
            level.Visible = whole && !half; level.To((plane.X0, h), (plane.X1, h)); upright.Visible = whole && !half && seen; upright.To((h, plane.Y0), (h, plane.Y1)); for (int i = 0; i < 2; i++) { int t = i == 0 ? -1 : 1; cut[i].Visible = level.Visible; cut[i].To(t * w, h); cut2[i].Visible = upright.Visible; cut2[i].To(h, t * w); }
            strip.Visible = posts[0].Visible = posts[1].Visible = !whole && taped; strip2.Visible = axisBar.Visible = !whole && taped2; for (int i = 0; i < 2; i++) { double u = (i == 0 ? from : to).Value; if (taped2) posts[i].To((F(u), 0), (F(u), u)); else posts[i].To((u, 0), (u, F(u))); }
        }
        void Clear() { half = taped = taped2 = false; }
        Action Look(int what, string say, Action also = null) => () => { mode.Index = what; Clear(); also?.Invoke(); Message = say; };
        Action At(double where, string say, Action also = null) => Look(0, say, () => { x.Value = Math.Max(0, Math.Min(Size, Math.Round(where * 4) / 4)); also?.Invoke(); });

        /// <summary>The answer that follows from the learner's own a, as 1/a.</summary>
        Func<Reply> Own(Func<double, Reply> make) => () => After(number, s => { double own = Expr.Read(s.Substring(s.IndexOf('=') + 1)).Value; return own > 0 && Expr.Real(own) ? make(1 / own) : null; });

        void Ask()
        {
            Fraction y = Of(k), least = Of(from), most = Of(to); string swap = $"x = {A}y^2", square = S.IsWhole ? $"{S}x" : $"({S.Top}x)/{S.Low}"; string N(double v) => Num(v, 6);
            Questions.Add(number = new Question
            {
                Number = "1.1", Concept = "The number a of the parabola", Marks = 2, Level = 1, Ask = "Calculate the value of `a`.", Reply = Reply.Exact(a),
                Slips = { new Slip { Code = "forgot-the-square", Typed = () => $"{(Fraction)(y / k)}", Help = $"`x` is squared in `f(x) = ax^2`. What is `{Sub(k)}^2`?" }, new Slip { Code = "upside-down", Typed = () => $"{S}", Help = $"You have `{y} = a * {k * k}`. Divide both sides by `{k * k}`." }, new Slip { Code = "swapped-coordinates", Typed = () => $"{(Fraction)(k / (y * y))}", Help = "The first number of A is `x`, and the second one is `y`." } },
                Working = () => new[] { $"`{y} = a({k})^2`", $"`{k * k} a = {y}`, so `a = {a}`" },
                Show = At(k.Value, "P is now at A. Every point on the lower edge makes `y = ax^2` true. What are `x` and `y` here?"), Prove = At(k.Value, $"With `a = {a}` the graph goes through A: `{A}({k})^2 = {y}`.")
            });
            Questions.Add(inverted = new Question
            {
                Number = "1.2", Concept = "The equation of the upper edge", Marks = 3, Level = 2, Ask = "Determine the equation of `f^-1` in the form `y = ...`", Reply = Reply.Equation($"y = {TextI}", "y"), Follow = Own(s => Reply.Equation($"y = sqrt({N(s)}x)", "y")),
                Slips =
                {
                    new Slip { Code = "wrong-root", Typed = () => $"y = -{TextI}", Help = "The upper edge is above the `x`-axis. Which root fits?" }, new Slip { Code = "forgot-the-root", Typed = () => $"y = {square}", Help = "That is `y^2`. The question asks for `y`." },
                    new Slip { Code = "multiplied-by-a", Typed = () => $"y = sqrt({a} x)", Help = $"You have `{swap}`. What must you do to both sides to get `y^2` alone?" }, new Slip { Code = "one-over-f", Typed = () => $"y = {S}/x^2", Help = "That is `1/(f(x))`. For the inverse, change the places of `x` and `y`." }
                },
                Working = () => new[] { $"`{swap}`", $"`y^2 = {square}`", $"`y = {TextI}`, because `x >= 0` on `f` gives `y >= 0` on `f^-1`" },
                Show = At(Size * 0.7, "Each point `(x ; y)` on the lower edge gives the point `(y ; x)` on the upper edge. So change the places of `x` and `y`, and make `y` the subject."), Prove = At(k.Value, $"P is at A, so `P'` is `{Point(y, k)}`. Test the equation: if `x = {y}`, then `y = {k}`.")
            });
            Questions.Add(why = new Question
            {
                Number = "1.3", Concept = "Why only half of the parabola is used", Marks = 1, Level = 1, Uses = new[] { "c" }, Ask = "If the domain of `f` were all real numbers, its inverse would not be a function. Give the reason.",
                Options = new[] { "Then two values of `x` have the same `f(x)`: `f` is not one-to-one.", "Then one value of `x` has two values of `f(x)`: `f` is not a function.", "Then `f(x)` can be negative, and a negative number has no square root.", "Then the graph of `f` does not cut the line `y = x`." }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "f-not-a-function", Help = "Think of a vertical line. How often does it cut the parabola?" }, new Slip { Option = 2, Code = "negative-values", Help = $"`{TextF}` is never negative." } },
                Why = "A horizontal line cuts the whole parabola in two points. In the inverse, `x` and `y` change places. Then one `x` has two values of `y`.",
                Show = Look(1, "This is the whole parabola. Move the red line up and down. In how many points does it cut the graph?", () => c.Value = Math.Round(Size * 2) / 4), Prove = Look(1, "The two red points have the same height, but they are on different sides of the `y`-axis. With `x >= 0` only one of them is left.", () => c.Value = Math.Round(Size * 2) / 4)
            });
            Questions.Add(other = new Question
            {
                Number = "1.4", Concept = "The inverse of the other half", Marks = 2, Level = 3, Ask = "For another leaf the artist takes the other half of the same parabola: `f(x) = ax^2`, for `x <= 0`. Determine the equation of `f^-1` now, in the form `y = ...`", Reply = Reply.Equation($"y = -{TextI}", "y"), Follow = Own(s => Reply.Equation($"y = -sqrt({N(s)}x)", "y")),
                Slips = { new Slip { Code = "same-root", Typed = () => $"y = {TextI}", Help = "All the `x`-values on this half are negative or 0. So which `y`-values does the inverse have?" }, new Slip { Code = "sign-inside-the-root", Typed = () => $"y = sqrt(-{square})", Help = "The minus sign does not belong under the root. The heights on this half are still positive, and they are the `x`-values of the inverse." } },
                Working = () => new[] { $"`y^2 = {square}`, so `y = +-{TextI}`", $"`x <= 0` on `f` gives `y <= 0` on `f^-1`, so `y = -{TextI}`" },
                Show = Look(1, "The purple graph is the other half. The dashed line is the mirror `y = x`. Will the mirror image be above or below the `x`-axis?", () => half = true), Prove = Look(1, "The mirror image of the left half is below the `x`-axis, so the root has a minus sign.", () => half = true)
            });
            Questions.Add(tip = new Question
            {
                Number = "1.5", Concept = "Where a parabola meets its inverse", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = "Now look at the first leaf again, with `x >= 0`. Calculate the coordinates of L.", Reply = Reply.Point(S, S), Follow = Own(s => Reply.Point($"({N(s)} ; {N(s)})")),
                Slips = { new Slip { Code = "gave-the-origin", Typed = () => "(0 ; 0)", Help = "The edges meet there too, but L is at the other end of the leaf." }, new Slip { Code = "gave-a", Typed = () => Point(a, a), Help = $"You have `{A}x = 1`. What is `x`?" }, new Slip { Code = "gave-the-x-axis", Typed = () => Point(S, 0), Help = "The `x` is right. L is not on the `x`-axis. On which line is it?" } },
                Working = () => new[] { $"The graphs meet on the line `y = x`: `{TextF} = x`", $"`x({A}x - 1) = 0`, so `x = 0` or `x = {S}`", $"L is not the origin, so `L{Point(S, S)}`" },
                Show = At(Size * 0.85, "Move P to the tip. P and `P'` come nearer to each other. On which line do they meet?"), Prove = At(Size, $"At L the points P and `P'` are the same. `f({S}) = {S}`, so this point does not change if `x` and `y` change places.")
            });
            Questions.Add(domain = new Question
            {
                Number = "1.6", Concept = "The domain of the inverse of a part", Marks = 2, Level = 2, Ask = $"The artist fixes a rubber strip to the lower edge, from `x = {from}` to `x = {to}`. So the strip is the graph of `f` for `{from} <= x <= {to}`. An equal strip goes onto the upper edge. It is the graph of the inverse of the first strip. Write down the domain of this inverse.", Reply = Reply.Interval($"{least} <= x <= {most}"),
                Follow = Own(s => Reply.Interval($"{N((from * from).Value / s)} <= x <= {N((to * to).Value / s)}", 2)),
                Slips = { new Slip { Code = "domain-of-f", Typed = () => $"{from} <= x <= {to}", Help = "That is the domain of the lower strip. For the upper strip these numbers are the `y`-values." }, new Slip { Code = "forgot-a", Typed = () => $"{from * from} <= x <= {to * to}", Help = $"You only squared the numbers. The heights are `{TextF}`." }, new Slip { Code = "ends-left-out", Typed = () => $"{least} < x < {most}", Help = "The ends of the strip belong to it." } },
                Working = () => new[] { $"`f({from}) = {least}` and `f({to}) = {most}`", $"The range of `f` is the domain of the inverse: `{least} <= x <= {most}`" },
                Show = Look(0, "The orange strip is on the lower edge. How high are its two ends? What do these heights become for the mirror image?", () => taped = true), Prove = Look(0, $"The green part of the `x`-axis is below the upper strip: from `{least}` to `{most}`.", () => taped = taped2 = true)
            });
            Fraction middle = S / 2, width = S / 4;
            Questions.Add(longest = new Question
            {
                Number = "1.7", Concept = "The widest place of the leaf", Marks = 5, Level = 4, Uses = new[] { "x" }, Ask = "The artist puts a bar `PP'` across the leaf to make it stronger. Calculate the maximum length of `PP'`.", Reply = Reply.Exact(Times2(width), rounded: 2), Follow = Own(s => Reply.Exact($"sqrt(2) * {N(s)}/4", rounded: 2)),
                Slips =
                {
                    new Slip { Code = "forgot-the-other-side", Typed = () => $"{width}", Help = "That is the largest value of `x - f(x)`. But `PP'` is not horizontal or vertical. Use the distance formula." }, new Slip { Code = "gave-x", Typed = () => $"{middle}", Help = "That is the `x` of P where the leaf is widest. Now calculate the length there." },
                    new Slip { Code = "length-of-the-leaf", Typed = () => Times2(S), Help = "That is the length of the leaf, from the origin to L. The bar goes across it." }
                },
                Working = () => new[]
                {
                    $"`P(x ; {TextF})` and `P'({TextF} ; x)`", $"`PP' = sqrt(2(x - {TextF})^2) = sqrt(2) (x - {TextF})`", $"`x - {TextF}` is largest when `1 - {2 * a} x = 0`".Replace("- 1 x", "- x"), $"`x = {middle}`", $"`PP' = sqrt(2) ({middle} - {Of(middle)}) = {Times2(width)}`"
                },
                Show = At(Size * 0.2, "The red bar is `PP'`. Move P and watch the bar. Write the coordinates of P and `P'` with `x` only. How far apart are they in the `x`-direction, and in the `y`-direction?"), Prove = At(middle.Value, $"The leaf is widest where P is at `x = {middle}`. There `PP'` is about {Say(Math.Round(Two * width.Value, 2))} units, or {Say(Math.Round(Two * width.Value * 10))} cm.")
            });
        }
    }
}
