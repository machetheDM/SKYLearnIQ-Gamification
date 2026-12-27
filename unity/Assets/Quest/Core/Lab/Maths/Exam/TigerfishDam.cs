using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A tigerfish jumps out of a dam along the parabola f(x) = -a(x - p)² + q, and a swallow flies along the line g. The calm water shows the image h(x) = -f(x).
    /// The learner moves both animals (PQ is the distance between g and h), or moves the jump sideways, f(x + m), until its path touches g.
    /// </summary>
    public class TigerfishDam : MathsProblem
    {
        const string InkF = "1D4ED8", InkH = "B45309", InkG = "7C3AED", InkN = "0F766E", Red = "DC2626", Good = "10B981", LightF = "7DB4FF", LightG = "C4A5FD", LightH = "FDBA74"; const double Wide = 14.5, High = 10.5;
        Fraction a, M, K, m, e, d, U, V; int p, q, from, to;               // f(x) = -a(x - p)² + q, g(x) = Mx + K, f(x + m) touches g, r is f moved by e and d, k has its turning point at (U ; V), and PQ is asked from `from` to `to`
        Fraction B => 2 * a * p; Fraction C => q - a * p * p; Fraction Mid => p + M / (2 * a); Fraction Most => M * Mid + K + q - a * (Mid - p) * (Mid - p); Fraction Touch => p - M / (2 * a); Fraction Level => q - a;
        double Half => Math.Sqrt(q / a.Value); double F(double x) => q - a.Value * (x - p) * (x - p); double G(double x) => M.Value * x + K.Value;
        string TextF => Poly("x", -a, B, C); string TextG => Sum((M, "x"), (K, "")); string Bracket(Fraction x, Fraction y) => $"-{a} {Factor("x", x)}^2 {(y.Top < 0 ? $"- {-y}" : $"+ {y}")}";
        string Words(Fraction x, Fraction y) => $"{Size(x)} to the {(x.Top > 0 ? "right" : "left")} and {Size(y)} {(y.Top > 0 ? "up" : "down")}"; static string Size(Fraction v) { long n = Math.Abs(v.Top); return n == 1 ? "1 unit" : $"{n} units"; }

        Plane plane; Curve f, h, other; readonly Curve[] far = new Curve[4]; Outline g, drop, across, up, axis; readonly Outline[] bars = new Outline[2], posts = new Outline[2]; Spot sT, sN, sP, sQ, touch; Name nameF, nameG, nameH, nameN; Prop fish, twin, swallow; LabChoice mode; LabSlider x, move; Handle grip;
        Question turn, words, shift, reflect, rises, longest, tangent; double X, y0, y1; int extra; bool named;                       // extra: which new path is in the picture, 1 r, 2 k, 3 w; named: its turning point has the name T'

        public override string Id => "exam-functions-shift-reflect";
        public override string Title => "The tigerfish and the swallow";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A fish jumps along a parabola. Move this graph and reflect it: say in words how it moved, find the length between a point and its image, the longest distance to a line, and the place where the line becomes a tangent.";
        public override string[] Problem => new[]
        {
            "In a dam at Mapungubwe, in Limpopo, tigerfish jump out of the water and catch swallows in the air. The picture shows the dam from the side. The `x`-axis is the surface of the water, and on both axes 1 unit is 10 cm.",
            $"A tigerfish jumps along the graph of `f(x) = {TextF}`. T is the highest point of its path. A swallow flies along the straight line `g(x) = {TextG}`.",
            "The water is calm, so it works like a mirror. In the water you see the path of the fish upside down. This image is the graph of `h(x) = -f(x)`.",
            "P is a point on `g`, and Q is the point on `h` straight below P, so PQ is parallel to the `y`-axis. Give your answers in the units of the axes."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 4", "NSC November 2024 P1, question 6", "NSC May/June 2024 P1, question 6", "NSC May/June 2022 P1, question 4", "NSC May/June 2021 P1, question 5", "NSC November 2020 P1, question 5" };
        public override string Model => "Scientists really filmed tigerfish that catch flying swallows in this way. A real fish has a parabola as its path only while it is in the air. There is nothing at Q: the light comes from the water, but it looks as if the image is there. The animals are not drawn to scale.";
        public override string[] DataSheet => new[] { "`x = -b/(2a)` (axis of symmetry)", "`y = f(x + p) + q` is the graph of `f`, moved sideways and up or down", "`y = -f(x)` and `y = f(-x)` are reflections of the graph of `f` in the axes" };

        void Choose()
        {
            while (true)
            {
                a = Random.Next(2) == 0 ? new Fraction(1, 2) : new Fraction(1, 4); p = new[] { -4, -2, 2, 4 }[Random.Next(4)]; q = a.Low == 2 ? 5 + Random.Next(4) : 4 + Random.Next(3); if (C.Top == 0) continue;
                int up = Random.Next(2) == 0 ? 1 : -1, level = 2 + Random.Next(q - 3), n = (int)Math.Floor(Half + 1e-9); M = up * 2 * a; K = level - M * p; m = Touch - (Level - K) / M; if (K.Top == 0 || Math.Abs(m.Value) < 1.4 || Math.Abs(m.Value) > 6 || Math.Abs((Touch - m).Value) > 8 || Touch - m == m) continue;
                // The interval is a part of the jump. T is not in its middle, and the swallow is above the water everywhere in it.
                int left = 2 + Random.Next(n - 1), right = 2 + Random.Next(n - 1); from = p - left; to = p + right; if (left == right || G(from) < 0.4 || G(to) < 0.4) continue;
                e = (2 + Random.Next(3)) * (Random.Next(2) == 0 ? 1 : -1); d = (Random.Next(2) == 0 ? 1 : -1) * (1 + Random.Next(2)); U = Random.Next(13) - 6; V = 2 + Random.Next(q - 1);
                var us = U - p; if (Math.Abs((p + e).Value) > 7 || p + e == 0 || e == d || e == -d || U.Top == 0 || us.Top == 0 || V == q || U == -p || U == p + e || Math.Abs(us.Value) > 7 || U == V) continue; return;
            }
        }

        protected override void Build()
        {
            Choose(); X = Math.Max(9, Math.Abs(p) + Half + 0.8); y0 = -q - 1.3; y1 = q + 3.2; double ux = Wide / (2 * X), uy = High / (y1 - y0); Scene.Room = "FunctionsExamFishDam";
            plane = new Plane(Scene, -X, X, y0, y1, ux, uy) { StepX = 1, StepY = 1, BoardAlpha = 0.5 };
            // Above and below the water the paths are full lines. The other parts of the graphs are thin.
            for (int i = 0; i < 4; i++) { bool image = i > 1; far[i] = plane.Curve(image ? InkH : InkF, v => image ? -F(v) : F(v)); far[i].Pixels = 1.8; far[i].Dashed = true; if (i % 2 == 0) far[i].To = p - Half; else far[i].From = p + Half; }
            h = plane.Curve(InkH, v => -F(v)); f = plane.Curve(InkF, F); f.Pixels = h.Pixels = 4.5; f.From = h.From = p - Half; f.To = h.To = p + Half; other = plane.Curve(InkN, New); other.Pixels = 4;
            g = plane.Line(InkG); g.Pixels = 3.5; drop = plane.Line(Red); drop.Pixels = 4; across = plane.Line(Red); up = plane.Line(Red); foreach (var o in new[] { across, up }) { o.Arrow = true; o.Pixels = 3.5; } axis = plane.Line("475569"); axis.Dashed = true; axis.Pixels = 2.2;
            for (int i = 0; i < 2; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; posts[i] = plane.Line("334155"); posts[i].Pixels = 2.2; posts[i].Dashed = true; }
            sT = plane.Spot("0F172A", p, q, "T", 90); sN = plane.Spot(InkN, 0, 0, "`T'`", 90); sP = plane.Spot(InkG, 0, 0, "P", 20); sQ = plane.Spot(InkH, 0, 0, "Q", -90); touch = plane.Spot(Good, 0, 0); touch.Pixels = 8;
            nameF = plane.Name("`f`", 0, 0, p > 0 ? 20 : 160, InkF); nameH = plane.Name("`h`", 0, 0, p > 0 ? -20 : 200, InkH); nameG = plane.Name("`g`", 0, 0, 90, InkG); nameN = plane.Name("", 0, 0, 90, InkN);
            fish = Scene.Add("FunctionsExamTigerfish"); twin = Scene.Add("FunctionsExamTigerfish"); swallow = Scene.Add("AnalyticalExamSwallow"); twin["Body"].Colour = "C6A988";

            mode = Choice("mode", "What do you want to move?", new[] { "The two animals", "The whole jump, sideways" }, () => Clear()); double low = Math.Ceiling((p - Half) * 4) / 4, high = Math.Floor((p + Half) * 4) / 4;
            x = Slider("x", "Both animals, at `x`", low, high, 0.25, Math.Round((low + p) * 2) / 4, "", () => Clear()); x.Visible = () => mode.Index == 0; x.Format = v => turn.Closed ? Text.Num(v) : "?"; move = Slider("m", "`m`", -7, 7, 0.25, 0); move.Visible = () => mode.Index == 1; move.Format = v => tangent.Closed ? Text.Num(v) : "?";
            grip = plane.Grip("animals", "both animals", 0, 0, (u, _) => x.Set(u), 0.25, Red); Ask();
            Formula = () => mode.Index == 1 ? $"`y = f(x + m)`" + (tangent.Closed ? $" with `m = {Num(move.Value)}`" : "") : rises.Closed ? $"`g(x) = col({LightG} ; {TextG})` and `h(x) = col({LightH} ; {Poly("x", a, -B, -C)})`" : $"`f(x) = col({LightF} ; {TextF})` and `g(x) = col({LightG} ; {TextG})`";
            ReadAfter(turn, "The fish", () => mode.Index == 0 ? $"{Text.Num(F(x.Value) * 10, 0)} cm high" : "–"); ReadAfter(longest, "PQ", () => mode.Index == 0 ? Text.Num(G(x.Value) + F(x.Value), 3) : "–"); Read("Places where the path meets `g`", () => Meets(mode.Index == 1 ? move.Value : 0).ToString());
            Clear(); Message = "Drag the red circle to move both animals. In the water you see the image of the fish.";
        }
        /// <summary>The new path in the picture: f(x + m), or the graph of a question.</summary>
        double New(double v) => mode.Index == 1 ? F(v + move.Value) : extra == 1 ? F(v - e.Value) + d.Value : extra == 2 ? V.Value - a.Value * (v - U.Value) * (v - U.Value) : F(-v);
        (double x, double y) Top => mode.Index == 1 ? (p - move.Value, q) : extra == 1 ? ((p + e).Value, (q + d).Value) : extra == 2 ? (U.Value, V.Value) : (-p, q);
        /// <summary>How often the path f(x + s) meets g.</summary>
        int Meets(double s) { double far = Level.Value - G(Touch.Value - s); return Math.Abs(far) < 1e-9 ? 1 : far > 0 ? 2 : 0; }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); bool sideways = mode.Index == 1, animals = !sideways; plane.Numbers = plane.Grid = turn.Closed && (animals || tangent.Closed); double v = x.Value, y = F(v), bird = G(v);
            double u0 = (plane.Y0 - K.Value) / M.Value, u1 = (plane.Y1 - K.Value) / M.Value, left = Math.Max(-X, Math.Min(u0, u1)), right = Math.Min(X, Math.Max(u0, u1)); g.To((left, G(left)), (right, G(right)));
            bool image = !sideways; h.Visible = nameH.Visible = image; far[2].Visible = far[3].Visible = image; bool drawn = sideways || extra > 0; other.Visible = nameN.Visible = drawn; f.Pixels = sideways ? 2.5 : 4.5;
            grip.Visible = animals; sP.Visible = sQ.Visible = sP.Name.Visible = sQ.Name.Visible = drop.Visible = animals && extra == 0; sP.To(v, bird); sQ.To(v, -y); drop.To((v, bird), (v, -y)); plane.Put(grip, v, 0); sP.Name.Side = v > p ? 20 : 160; touch.Visible = sideways && Meets(move.Value) == 1; touch.To((Touch.Value - move.Value), Level.Value);
            // The names of the graphs stand at their sides, away from T and from the y-axis.
            double t = p > 0 ? 1 : -1, side = p + t * Half * 0.72; nameF.To(side, F(side)); nameH.To(side, -F(side)); double end = (t > 0 ? left : right) + t * 1.2; if (G(end) > y1 - 2) end = (y1 - 2 - K.Value) / M.Value; nameG.To(end, G(end));
            var top = Top; string text = sideways ? "`y = f(x + m)`" : extra == 1 ? "`r`" : extra == 2 ? "`k`" : "`w`"; nameN.Text = text; double way = top.x < p ? -1 : 1, at = top.x + way * Half * 0.6; if (sideways) at = top.x + way * 0.6; else if (Math.Abs(at) > X - 1.2) at = top.x - way * Half * 0.6; nameN.To(at, New(at)); nameN.Side = way > 0 ? 40 : 140; sN.To(top.x, top.y); sN.Name.Visible = named;
            // The animals stand a little in front of the plane, but on the screen they are exactly at their points.
            double near = 1 - 0.5 / Math.Max(4, Scene.Distance), k = plane.UnitY / plane.UnitX; V3 Front(double a, double b) { var s = plane.At(a, b); return new V3(Scene.Target.X + (s.X - Scene.Target.X) * near, Scene.Target.Y + (s.Y - Scene.Target.Y) * near, -0.5); }
            fish.Visible = twin.Visible = swallow.Visible = animals; fish.Scale = twin.Scale = Math.Max(0.85, 26 * plane.Pixel); swallow.Scale = Math.Max(0.8, 26 * plane.Pixel); double tilt = Math.Atan(-2 * a.Value * (v - p) * k) * 180 / Math.PI; fish.At = Front(v, y); fish.Turn = new V3(0, 0, tilt); twin.At = Front(v, -y); twin.Turn = new V3(180, 0, tilt); swallow.At = Front(v, bird); swallow.Turn = new V3(0, 0, Math.Atan(M.Value * k) * 180 / Math.PI);
        }

        void Clear() { extra = 0; named = false; sN.Visible = across.Visible = up.Visible = axis.Visible = false; for (int i = 0; i < 2; i++) bars[i].Visible = posts[i].Visible = false; }
        Action Look(int what, string say, Action also = null) => () => { mode.Index = what; Clear(); also?.Invoke(); Message = say; };
        Action At(double where, string say, Action also = null) => Look(0, say, () => { x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(where * 4) / 4)); also?.Invoke(); });
        void Draw(int which) { extra = which; var t = Top; sN.To(t.x, t.y); sN.Visible = true; }
        void Arrows() { var t = Top; across.To((p, q), (t.x, q)); up.To((t.x, q), (t.x, t.y)); across.Visible = Math.Abs(t.x - p) > 0.01; up.Visible = Math.Abs(t.y - q) > 0.01; }
        void Posts() { for (int i = 0; i < 2; i++) { double u = i == 0 ? from : to; posts[i].To((u, -F(u)), (u, G(u))); posts[i].Visible = true; } bars[0].To((from, 0), (to, 0)); bars[0].Visible = true; }

        void Ask()
        {
            string b2 = Sub(-a); Fraction u = U - p, w = V - q; var T = Point(p, q);
            Questions.Add(turn = new Question
            {
                Number = "1.1", Concept = "The highest point of the jump", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = "Calculate the coordinates of T, the turning point of `f`.", Reply = Reply.Point(p, q),
                Slips = { new Slip { Code = "sign-of-axis", Typed = () => Point(-p, q), Help = "The axis of symmetry is `x = -b/(2a)`. Both `a` and `b` have a sign." }, new Slip { Code = "used-y-intercept", Typed = () => Point(p, C), Help = "That is the height at `x = 0`. Put your own `x` into `f`." }, new Slip { Code = "forgot-the-2", Typed = () => Point(2 * p, C), Help = "You divided by `a`. The formula divides by `2a`." } },
                Working = () => new[] { $"`x = -b/(2a) = -{Sub(B)}/(2{b2}) = {p}`", $"`y = f({p}) = {q}`, so `T{T}`" },
                Show = At(p - Half * 0.7, "Move the fish along its path. Where does it stop going up? The dashed line goes through this place.", () => { axis.To((p, y0), (p, y1)); axis.Visible = true; }), Prove = At(p, $"The fish is at T. It is {Say(q * 10)} cm above the water, and both halves of its path are equal.")
            });
            Questions.Add(words = new Question
            {
                Number = "1.2", Concept = "Describe a translation in words", Marks = 2, Level = 2, Ask = $"The fish jumps again. The new path is the graph of `r(x) = {Bracket(p + e, q + d)}`. Describe the translation from `f` to `r`.",
                Options = new[] { Words(e, d), Words(-e, d), Words(e, -d), Words(p + e, q + d) }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "shift-direction", Help = $"Where is the turning point of `r`? For which `x` is the bracket `{Factor("x", p + e)}` equal to 0?" }, new Slip { Option = 2, Code = "up-or-down", Help = "Compare the heights of the two turning points." }, new Slip { Option = 3, Code = "counted-from-the-origin", Help = "You gave the place of the new turning point. How far is it from T, the old one?" } },
                Why = $"T is `{T}`, and the turning point of `r` is `{Point(p + e, q + d)}`. The graph moved {Words(e, d)}.",
                Show = Look(0, "The green path is the graph of `r`. Each point of `f` moved in the same way. Compare the two turning points.", () => Draw(1)), Prove = Look(0, $"The arrows go from T to the turning point of `r`: {Words(e, d)}.", () => { Draw(1); Arrows(); })
            });
            Questions.Add(shift = new Question
            {
                Number = "1.3", Concept = "f(x + p) + q from its maximum", Marks = 3, Level = 2, Ask = $"After the next jump the path is the graph of `k(x) = f(x + p) + q`. It has a maximum value of `{V}` at `x = {U}`. Determine the values of `p` and `q`. Type them as `(p ; q)`.", Reply = Hinted(Reply.Point(-u, w), "(p ; q)"),
                Follow = () => After(turn, s => { var o = Pair(s); return Reply.Point($"({Num(o.x - U.Value, 6)} ; {Num(V.Value - o.y, 6)})"); }),
                Slips =
                {
                    new Slip { Code = "sign-of-p", Typed = () => Point(u, w), Help = $"The distances are right. But `f(x + 1)` lies 1 unit to the left of `f`. Which sign must `p` have here?" }, new Slip { Code = "sign-of-q", Typed = () => Point(-u, -w), Help = "`q` is positive if the graph goes up. Compare the two maximum values." },
                    new Slip { Code = "gave-the-new-point", Typed = () => Point(U, V), Help = "That is the new turning point. How far did T move, and in which direction?" }, new Slip { Code = "bracket-of-the-new-graph", Typed = () => Point(-U, V), Help = "These numbers belong in the equation of `k`. But `p` and `q` say how `f` moved, and T was not at the origin." }
                },
                Working = () => new[] { $"The turning point moves from `T{T}` to `{Point(U, V)}`.", $"{Size(u)} to the {(u.Top > 0 ? "right" : "left")}, so `p = {-u}`", $"{Size(w)} {(w.Top > 0 ? "up" : "down")}, so `q = {w}`" },
                Show = Look(0, "The green path is the graph of `k`. In which direction did it move away from T? Which sign belongs to this direction inside the bracket?", () => Draw(2)), Prove = Look(0, $"T moved {Words(u, w)}. To the {(u.Top > 0 ? "right, so `p` is negative" : "left, so `p` is positive")}.", () => { Draw(2); Arrows(); })
            });
            Questions.Add(reflect = new Question
            {
                Number = "1.4", Concept = "The length between a point and its image", Marks = 2, Level = 3, Ask = $"Another fish jumps along the graph of `w(x) = {Poly("x", -a, -B, C)}`. A single transformation changes `f` into `w`, and `T'` is the image of T. Calculate the length of `TT'`.", Reply = Reply.Exact(2 * Math.Abs(p)), Follow = () => After(turn, s => { double o = Math.Abs(Pair(s).x); return o > 0 ? Reply.Exact(Num(2 * o, 6), rounded: 2) : null; }),
                Slips = { new Slip { Code = "only-one-half", Typed = () => $"{Math.Abs(p)}", Help = "That is the distance from T to the `y`-axis. How far is `T'` on the other side?" }, new Slip { Code = "wrong-axis", Typed = () => $"{2 * q}", Help = "That is the distance after a reflection in the `x`-axis. Which sign is different in `f` and `w`?" }, new Slip { Code = "negative-length", Typed = () => $"{-2 * Math.Abs(p)}", Help = "A length is never negative." } },
                Working = () => new[] { $"`w(x) = f(-x)`: a reflection in the `y`-axis, so `T'{Point(-p, q)}`", $"`TT' = {Math.Max(p, -p)} - ({Math.Min(p, -p)}) = {2 * Math.Abs(p)}`" },
                Show = Look(0, "The green path is the graph of `w`. Compare the equations of `f` and `w`. Only one sign is different. In which line is `w` the mirror image of `f`?", () => Draw(3)), Prove = Look(0, $"The `y`-axis is the mirror. T and `T'` are both {Math.Abs(p)} units away from it, at the same height.", () => { Draw(3); named = true; across.To((p, q), (-p, q)); across.Visible = true; })
            });
            Questions.Add(rises = new Question
            {
                Number = "1.5", Concept = "Where the reflected graph increases", Marks = 1, Level = 1, Uses = new[] { "x" }, Ask = "Write down the values of `x` for which `h` is increasing.", Reply = Hinted(Reply.Increasing($"x > {p}"), "such as x < 9"), Follow = () => After(turn, s => Reply.Increasing($"x > {Num(Pair(s).x, 6)}")),
                Slips = { new Slip { Code = "used-f", Typed = () => $"x < {p}", Help = "There `f` increases. What happens to its image in the water?" }, new Slip { Code = "used-y-values", Typed = () => $"x > {-q}", Help = "That is the lowest value of `h(x)`. The question asks for values of `x`." } },
                Working = () => new[] { $"`h` has its lowest point at `{Point(p, -q)}`. To the right of it the graph goes up: `x > {p}`" },
                Show = At(p - Half * 0.6, "Move the fish slowly to the right, and look only at its image in the water. When does the image go up?"), Prove = At(p + Half * 0.6, $"Now the fish goes down and its image goes up. This happens on the green part of the `x`-axis, to the right of {Say(p)}.", () => { bars[0].To((p, 0), (X, 0)); bars[0].Visible = true; })
            });
            Fraction db = B + M, dc = C + K; double early = Mid.Value > p ? from + 0.25 : to - 0.25;
            Questions.Add(longest = new Question
            {
                Number = "1.6", Concept = "The longest distance to a reflected graph", Marks = 5, Level = 3, Uses = new[] { "x" }, Ask = $"Calculate the maximum length of PQ for `x elem [{from} ; {to}]`.", Reply = Reply.Exact(Most, rounded: 2),
                Slips =
                {
                    new Slip { Code = "used-turning-point", Typed = () => $"{(Fraction)(M * p + K + q)}", Help = "That is PQ at the turning points. But the line is not level, so PQ is not longest there. Write PQ in terms of `x` first." }, new Slip { Code = "gave-x", Typed = () => $"{Mid}", Help = "That is the `x` where PQ is longest. Now calculate PQ there." },
                    new Slip { Code = "used-f-not-h", Typed = () => $"{Num((Level - (M * Touch + K)).Value, 6)}", Help = "That is the distance between `f` and `g`. Q is on `h`, the image in the water." }, new Slip { Code = "used-an-end", Typed = () => $"{Num(Math.Max(G(from) + F(from), G(to) + F(to)), 6)}", Help = "That is PQ at an end of the interval. PQ is longer somewhere between the ends." }
                },
                Working = () => new[] { $"`PQ = g(x) - h(x) = {TextG} - ({Poly("x", a, -B, -C)})`", $"`PQ = {Poly("x", -a, db, dc)}`", $"`(PQ)' = {Poly("x", -2 * a, db)} = 0`, or use `x = -b/(2a)`", $"`x = {Mid}`, and it is between `{from}` and `{to}`", $"`PQ = {Poly("x", -a, db, dc).Replace("x", $"({Mid})")} = {Most}`" },
                Show = At(early, "The red line is PQ, between the swallow and the image of the fish. Move the animals between the dashed lines. PQ grows, and then it shrinks again. Which height do you subtract from which?", Posts), Prove = At(Mid.Value, $"PQ is longest at `x = {Mid}`. There PQ = {Say(Most.Value)}. Move a little to both sides: PQ gets shorter.", Posts)
            });
            string moved = Bracket(p - m, q); Fraction place = Touch - m;
            Questions.Add(tangent = new Question
            {
                Number = "1.7", Concept = "Shift a parabola until a line is a tangent", Marks = 5, Level = 4, Uses = new[] { "m" }, Ask = "One day the fish begins its jump in another place, and it touches the path of the swallow at only one point. The path is now the graph of `y = f(x + m)`. Determine the value of `m` so that `g` is a tangent to this graph.", Reply = Reply.Exact(m, rounded: 2),
                Slips =
                {
                    new Slip { Code = "shift-direction", Typed = () => $"{-m}", Help = "The distance is right. If `m` is positive, does `f(x + m)` lie to the left or to the right of `f`?" }, new Slip { Code = "moved-the-turning-point", Typed = () => $"{(Fraction)(p - (q - K) / M)}", Help = "Then T lies on `g`. But the path is level at its highest point, and `g` is not. So `g` still cuts the path twice." },
                    new Slip { Code = "gave-x", Typed = () => $"{place}", Help = "That is the `x` of the point where they touch. How far did the graph move?" }
                },
                Working = () => new[]
                {
                    $"The gradient of `g` is `{M}`. On `f`: `f'(x) = {Poly("x", -2 * a, B)} = {M}`", $"`x = {Touch}` and `f({Touch}) = {Level}`. A move to the side does not change this height.", $"On `g`: `{TextG} = {Level}`, so `x = {place}`",
                    $"The point moves from `x = {Touch}` to `x = {place}`, so `{place} + m = {Touch}`", $"`m = {m}`", $"Or: `f(x + m) = {TextG}` must have equal roots, so `Delta = 0` and `m = {m}`."
                },
                Show = Look(1, "Move the green path sideways, and count the places where it meets the line `g`. The gradient of a tangent is the gradient of the graph at that point. Where on `f` do you find the gradient of `g`?", () => move.Value = 0), Prove = Look(1, $"With `m = {Num(m.Value)}` the path touches `g` at one point only, at `x = {Num(place.Value)}`. The height there is {Say(Level.Value)}.", () => move.Value = m.Value)
            });
        }
    }
}
