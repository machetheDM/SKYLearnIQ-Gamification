using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Two cakes, seen from above. The learner draws h(x) = a/(x − p) + q on the first one: two ribbons for the asymptotes, a sweet on each axis and a
    /// sweet on the other part of the graph. On the second one the learner draws g(x) = b^x + s, and then stretches it to v(x) = a·g(x).
    /// </summary>
    public class FarewellCakes : MathsProblem
    {
        const string InkH = "1D4ED8", InkG = "BE185D", InkV = "6D28D9", Mine = "DC2626", Ribbon = "B45309", Good = "059669", Dark = "0F172A", LightH = "7DB4FF", LightG = "F9A8D4", LightV = "C4A5FD"; const double Side = 5.7, Unit = 0.87;
        int a, p, q, s, sign, m2, c; Fraction b, zero, k, cut, root; bool strict;                        // h(x) k with its critical place cut; g(x) = b^x + s with the x-intercept root; w(x) = m2/2 g(x); c is the height of the line with the candles. Sign and strict: how h(x) is compared with k
        Fraction Up => q - new Fraction(a, p); Fraction M => new Fraction(m2, 2); Fraction Edge => new Fraction(c, s); Fraction Low => s + 1;
        double H(double x) => a / (x - p) + q; double G(double x) => Math.Pow(b.Value, x) + s;
        static string Plus(int v) => v < 0 ? $"- {-v}" : $"+ {v}"; string Part => $"{(a < 0 ? "-" : "")}{Math.Abs(a)}/({Shift("x", p)})"; string TextH => $"{Part} {Plus(q)}"; string Base => b.IsWhole ? $"{b}" : $"({b})"; string TextG => $"{Base}^x {Plus(s)}"; string TextW => $"{M} * g(x)";
        string Rel => sign > 0 ? strict ? ">" : ">=" : strict ? "<" : "<=";

        Plane plane; Prop cake, bag; readonly Prop[] candles = new Prop[11]; Curve sketch, true1, true2, stretched; Outline ribbonX, ribbonY, line, edgeV; readonly Outline[] bars = new Outline[2], arrows = new Outline[4]; Spot sA, sB, sT; Name nameX, nameY, nameH, nameG, nameV, nameLine;
        LabChoice which; LabSlider v, w, ax, by, tx, ty, u, cx, dy, stretch; Handle gripX, gripY, gripA, gripB, gripT; double pipe1, pipe2; string known = "", word = "v"; int lineAt = -1; bool green, arrowsOn, edgeOn; int sets; Question lines, start, domain, meet, drawH, less, drawG, range, miss;
        /// <summary>The sweets of cake 1 can move: the ribbons are right, or this is a mock paper, where the learner's own ribbons stay as they are.</summary>
        bool Free => lines.Closed || Sealed; double AtX => lines.Closed ? p : v.Value; double AtY => lines.Closed ? q : w.Value;
        double[] begun; bool Moved(int from) => Places().Skip(from).Take(from == 0 ? 4 : 3).Where((x, i) => !Same(x, begun[from + i])).Any(); double[] Places() => new[] { ax, by, tx, ty, u, dy, cx }.Select(o => o.Value).ToArray();
        bool First => which.Index == 0; static readonly string[] Cakes = { "Cake 1: `h`", "Cake 2: `g`" };

        public override string Id => "exam-functions-draw-graphs";
        public override string Title => "The two farewell cakes";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "Draw a hyperbola and an exponential graph from their equations: first the asymptotes, then the intercepts, and then the graph. Use your graphs for an inequality, and stretch a graph.";
        public override string[] Problem => new[]
        {
            "Refilwe bakes two square cakes for the matric farewell of a school in Kuruman. You see them from above. She draws a graph on each cake with coloured icing. The axes are lines in the icing, and 1 unit is 4 cm.",
            $"On cake 1 she draws the graph of `h(x) = {TextH}`.",
            $"On cake 2 she draws the graph of `g(x) = {TextG}`.",
            "First she puts a ribbon on each asymptote. Then she puts a sweet on each point where the graph cuts an axis. After that she draws the graph."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 4", "NSC May/June 2024 P1, question 4", "NSC May/June 2023 P1, question 4.2", "NSC November 2021 P1, question 5", "NSC May/June 2021 P1, question 4", "NSC November 2020 P1, question 4.1" };
        public override string Model => "A graph has no width, and it goes on without end. A line of icing is about half a centimetre wide and stops at the edge of the cake. So real icing touches the ribbon at some place, but the graph never touches its asymptote.";
        public override string[] DataSheet => new[] { "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`", "`y = b^x + q` has the asymptote `y = q`", "`x`-intercept: make `y = 0`. `y`-intercept: make `x = 0`" };

        static bool Half(Fraction f) => (f * 2).IsWhole; static double Snap(double x) => Math.Round(x * 2) / 2;
        void Choose()
        {
            for (; ; )
            {
                // Both intercepts of h are on the same part of the graph, so the learner must find the other part.
                a = (1 + Random.Next(6)) * (Random.Next(2) * 2 - 1); p = Random.Next(-3, 4); q = Random.Next(-3, 4); if (a * p * q <= 0 || a == p * q || p == 1 && Math.Abs(q) == 2) continue; zero = p - new Fraction(a, q); if (!Half(zero) || !Half(Up) || Math.Abs(zero.Value) > 5.5 || Math.Abs(Up.Value) > 5.5) continue;
                int there = Enumerable.Range(1, 11).Count(i => { double x = p + Math.Sign(p) * i / 2.0; return Math.Abs(x) <= 5.5 && Math.Abs(H(x)) <= 5.5 && H(x) * 2 == Math.Round(H(x) * 2); }); if (there < 2) continue;
                var places = Enumerable.Range(-11, 23).Select(i => new Fraction(i, 2)).Where(x => x != p && x != zero && x != 0).Select(x => (x, y: q + a / (x - p))).Where(o => Half(o.y) && o.y != 0 && Math.Abs(o.y.Value) <= 5 && Math.Abs(o.y.Value - q) >= 1).ToArray(); if (places.Length == 0) continue;
                (cut, k) = places[Random.Next(places.Length)]; sign = Random.Next(2) * 2 - 1; strict = Random.Next(2) == 0; break;
            }
            var all = new (Fraction b, int s, Fraction root)[] { (2, -2, 1), (3, -3, 1), (4, -2, new Fraction(1, 2)), (4, -4, 1), (new Fraction(1, 2), -4, -2), (new Fraction(1, 2), -2, -1), (new Fraction(1, 3), -3, -1), (new Fraction(1, 4), -2, new Fraction(-1, 2)), (new Fraction(1, 4), -4, -1) };
            (b, s, root) = all[Random.Next(all.Length)]; do m2 = Random.Next(-6, 7); while (m2 == 0 || m2 == 2 || m2 == -2 || Math.Abs(m2 * s) > 11 || m2 % 2 != 0 && Math.Abs(m2) > 3); do c = Random.Next(-4, 6); while (c == 0 || c == s || c == -s || Math.Abs(Edge.Value) > 3 || Edge == M || c < s);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamBakery"; plane = new Plane(Scene, -Side, Side, -Side, Side, Unit, Unit, new V3(0, 0.02, 0), true) { StepX = 1, StepY = 1, TextX = o => Text.Num(Math.Round(o)) }; cake = Scene.Add("FunctionsExamCake");
            true1 = plane.Curve(InkH, H); true2 = plane.Curve(InkG, G); true1.Pixels = true2.Pixels = 7; stretched = plane.Curve(InkV, x => stretch.Value * G(x)); stretched.Pixels = 5; sketch = plane.Curve(Mine, x => First ? Sketch1(x) : Sketch2(x)); sketch.Pixels = 3.5;
            ribbonX = plane.Line(Ribbon); ribbonY = plane.Line(Ribbon); edgeV = plane.Line(InkV); line = plane.Line(Good); foreach (var o in new[] { ribbonX, ribbonY, edgeV, line }) o.Dashed = true; ribbonX.Pixels = ribbonY.Pixels = 5; for (int i = 0; i < 2; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; } for (int i = 0; i < 4; i++) { arrows[i] = plane.Line(Dark); arrows[i].Arrow = true; }
            sA = plane.Spot(Mine, 0, 0, "A", 50); sB = plane.Spot(Mine, 0, 0, "B", 20); sT = plane.Spot(Mine, 0, 0, "T", 40); foreach (var o in new[] { sA, sB, sT }) o.Pixels = 7;
            nameX = plane.Name("", 0, 0, 0, Ribbon); nameY = plane.Name("", 0, 0, 90, Ribbon); nameH = plane.Name("`h`", 0, 0, 45, InkH); nameG = plane.Name("`g`", 0, 0, 0, InkG); nameV = plane.Name("`v`", 0, 0, 0, InkV); nameLine = plane.Name("", 0, 0, 90, Good);
            for (int i = 0; i < candles.Length; i++) { candles[i] = Scene.Add("FunctionsExamCandle"); candles[i].At = plane.At(-5 + i, c); } bag = Scene.Add("FunctionsExamPiping");

            which = Choice("cake", "Which cake do you see?", Cakes, () => { });
            LabSlider Move(string id, string label, double at, Func<bool> on) { var o = Slider(id, label, -5.5, 5.5, 0.5, at); o.Visible = on; return o; }
            bool Lines() => First && !lines.Closed; bool Points() => First && Free && !drawH.Closed; bool Second() => !First && !drawG.Closed;
            v = Move("v", "The upright ribbon, at `x`", 3.5, Lines); w = Move("w", "The flat ribbon, at `y`", -3.5, Lines); ax = Move("ax", "A, on the `x`-axis", 0, Points); by = Move("by", "B, on the `y`-axis", 0, Points); tx = Move("tx", "T, at `x`", 0, Points); ty = Move("ty", "T, at `y`", 0, Points);
            u = Move("u", "The ribbon, at `y`", 4, Second); cx = Move("cx", "A, on the `x`-axis", -4, Second); dy = Move("dy", "B, on the `y`-axis", 2, Second); stretch = Slider("a", "The number `a` in `v(x) = a * g(x)`", -3, 3, 0.25, 1); stretch.Visible = () => !First && drawG.Closed;
            ax.Value = p < 0 ? -4.5 : 4.5; if (zero == new Fraction(p < 0 ? -9 : 9, 2)) ax.Value *= 0.5 / 4.5; by.Value = Up.Value > 0 ? -4 : 4; tx.Value = p < 0 ? 4 : -4; ty.Value = q > 0 ? -5 : 5;
            gripX = plane.Grip("ribbon-x", "the upright ribbon", 0, 0, (x, _) => v.Set(x), 0.5, Mine); gripY = plane.Grip("ribbon-y", "the flat ribbon", 0, 0, (_, y) => (First ? w : u).Set(y), 0.5, Mine); gripA = plane.Grip("a", "A", 0, 0, (x, _) => (First ? ax : cx).Set(x), 0.5, Mine); gripB = plane.Grip("b", "B", 0, 0, (_, y) => (First ? by : dy).Set(y), 0.5, Mine); gripT = plane.Grip("t", "T", 0, 0, (x, y) => { tx.Set(x); ty.Set(y); }, 0.5, Mine);
            begun = Places(); Ask(); Read("The ribbons", () => First ? $"`x = {Num(ribbonX.Points[0].x)}` and `y = {Num(ribbonY.Points[0].y)}`" : $"`y = {Num(ribbonY.Points[0].y)}`");
            Formula = () => First ? $"`h(x) = col({LightH} ; {TextH})`" : stretched.Visible ? $"`{word}(x) = col({LightV} ; {Num(stretch.Value, 3)} * g(x))`, `g(x) = col({LightG} ; {TextG})`" : $"`g(x) = col({LightG} ; {TextG})`";
            Clear(); Place(); Message = "The cakes are ready, but they have no graphs yet. Begin with the two ribbons on cake 1.";
        }

        /// <summary>The graph through the learner's points, next to the ribbons. It is the true graph when all the points are right.</summary>
        double Sketch1(double x)
        {
            double p = AtX, q = AtY; var at = new[] { (x: ax.Value, y: 0.0), (x: 0.0, y: by.Value), (x: tx.Value, y: ty.Value) }.Where(o => (o.x - p) * (x - p) > 1e-9).Select(o => (o.x, area: (o.x - p) * (o.y - q))).OrderBy(o => o.x).ToList(); if (at.Count == 0) return double.NaN; double area = at[0].area;
            for (int i = 1; i < at.Count; i++) if (x > at[i - 1].x && at[i].x > at[i - 1].x) area = at[i - 1].area + (at[i].area - at[i - 1].area) * Math.Min(1, (x - at[i - 1].x) / (at[i].x - at[i - 1].x));
            return area / (x - p) + q;
        }
        double Sketch2(double x)
        {
            double low = u.Value, atB = dy.Value - low, atA = -low; if (atA * atB <= 0 || cx.Value == 0) return double.NaN; return low + atB * Math.Pow(atA / atB, x / cx.Value);
        }

        void Place()
        {
            bool one = First, done = one ? drawH.Closed : drawG.Closed, fixedLines = one ? lines.Closed : done; double x = one && lines.Closed ? p : v.Value, y = one ? lines.Closed ? q : w.Value : done ? s : u.Value;
            ribbonX.Visible = nameX.Visible = one; ribbonX.To((x, -Side), (x, Side)); ribbonY.To((-Side, y), (Side, y)); nameX.Text = $"`x = {Num(x)}`"; nameX.To(x, -4.9); nameY.Text = $"`y = {Num(y)}`"; nameY.To(one ? p > 0 ? -4.6 : 4.6 : b.Value > 1 ? -4.6 : 4.6, y);
            plane.Put(gripX, x, 4.8); plane.Put(gripY, 4.8, y); gripX.Visible = one && !fixedLines; gripY.Visible = !fixedLines;
            // The learner's own points while the graph isn't finished. After that, or to show an answer, the true ones.
            bool points = one ? Free && !done : !done, trueA = done || one && known == "A", trueB = done || one && known == "B"; double za = (trueA ? one ? zero.Value : root.Value : (one ? ax : cx).Value), zb = (trueB ? one ? Up.Value : Low.Value : (one ? by : dy).Value);
            sA.To(za, 0); sB.To(0, zb); sT.To(tx.Value, ty.Value); bool free = points && (known == "" || !one); sA.Visible = trueA || free; sB.Visible = trueB || free; sT.Visible = free && one; sA.Colour = trueA ? one ? InkH : InkG : Mine; sB.Colour = trueB ? one ? InkH : InkG : Mine;
            plane.Put(gripA, za, 0); plane.Put(gripB, 0, zb); plane.Put(gripT, tx.Value, ty.Value); gripA.Visible = gripB.Visible = free; gripT.Visible = free && one; sketch.Visible = free;
        }

        protected override void Pose(double dt)
        {
            plane.Fill(58, 56); Place(); bool one = First; cake["Top"].Colour = one ? "8CC7BA" : "E2C284"; cake["Edge"].Colour = one ? "5FA596" : "C99A54";
            // When a drawing is finished, the bag draws the graph with icing, from left to right.
            if (one && drawH.Closed) pipe1 = Math.Min(1, pipe1 + dt / 4); if (!one && drawG.Closed) pipe2 = Math.Min(1, pipe2 + dt / 4); double pipe = one ? pipe1 : pipe2, tip = -Side + 2 * Side * pipe, high = one ? H(tip) : G(tip);
            true1.Visible = one && drawH.Closed; true2.Visible = !one && drawG.Closed; true1.To = true2.To = tip; bag.Visible = pipe > 0 && pipe < 1 && plane.Inside(tip, high); if (bag.Visible) bag.At = plane.At(tip, high, 6); bag["Icing"].Colour = one ? InkH : InkG;
            nameH.Visible = one && pipe1 >= 1; double e = p + (p > 0 ? 1 : -1) * Math.Sqrt(Math.Abs(a)) * 1.3; nameH.To(e, H(e)); nameH.Side = (p > 0 ? 45 : 135) * (H(e) > q ? 1 : -1); nameG.Visible = !one && pipe2 >= 1; double top = 4.8, eg = Math.Log(top - s) / Math.Log(b.Value); nameG.To(eg, top); nameG.Side = b.Value > 1 ? 180 : 0;
            double f = stretch.Value; stretched.Visible = !one && drawG.Closed && f != 1; nameV.Visible = stretched.Visible && f != 0; nameV.Text = $"`{word}`"; if (f != 0) { double level = f > 0 ? 3.4 : -3.4, inside = level / f - s, ev = inside > 0 ? Math.Log(inside) / Math.Log(b.Value) : 0; ev = Math.Max(-5.2, Math.Min(5.2, ev)); nameV.To(ev, Math.Max(-5.3, Math.Min(5.3, f * G(ev)))); nameV.Side = b.Value > 1 ? 0 : 180; }
            line.Visible = nameLine.Visible = lineAt == which.Index; foreach (var o in candles) o.Visible = lineAt == 1 && !one; for (int i = 0; i < 2; i++) bars[i].Visible = one && green && i < sets; for (int i = 0; i < 4; i++) arrows[i].Visible = !one && arrowsOn && i < sets; edgeV.Visible = !one && edgeOn; edgeV.To((-Side, f * s), (Side, f * s));
        }

        void Clear() { known = ""; word = "v"; lineAt = -1; green = arrowsOn = edgeOn = false; sets = 0; }
        Action Look(string say, int cakeAt = 0, Action also = null) => () => { Clear(); which.Index = cakeAt; if (drawG.Closed) stretch.Value = 1; also?.Invoke(); Message = say; };
        void Level(Fraction at) { lineAt = which.Index; line.To((-Side, at.Value), (Side, at.Value)); nameLine.Text = $"`y = {at}`"; nameLine.To(which.Index == 0 && p < 0 || which.Index == 1 && b.Value > 1 ? -4.6 : 4.6, at.Value); }
        void Green() { Level(k); green = true; foreach (var o in NumberLine.Read(less.Reply.Model).Pieces) bars[sets++].To((Math.Max(-Side, o.Low), 0), (Math.Min(Side, o.High), 0)); }
        void Wax(double at) { Level(c); if (drawG.Closed) stretch.Value = at; }
        void Stretch()
        {
            word = "w"; stretch.Value = M.Value; edgeOn = arrowsOn = true;
            foreach (double x in Enumerable.Range(-5, 11).Select(n => (double)n).OrderBy(x => Math.Abs(x - root.Value)).Where(x => x != 0)) { if (sets == 4) break; double from = G(x), to = M.Value * from; if (Math.Abs(to - from) < 0.8 || !plane.Inside(x, from) || !plane.Inside(x, to)) continue; arrows[sets++].To((x, from), (x, to)); }
        }

        static bool Same(double x, double y) => Math.Abs(x - y) < 1e-6;
        Verdict Ribbons()
        {
            bool one = Same(v.Value, p), two = Same(w.Value, q); if (one && two) return Verdict.Right(); double part = one || two ? 0.5 : 0;
            if (Same(v.Value, q) && Same(w.Value, p)) return Verdict.Wrong("asymptotes-swapped", "You changed the places of the two numbers. Which one belongs to `x`?");
            if (Same(v.Value, -p)) return Verdict.Wrong("sign-of-p", $"Look at the upright ribbon. For which `x` is `{Shift("x", p)} = 0`?", part);
            return Verdict.Wrong("asymptotes-wrong", one ? "The upright ribbon is right. Which number does `h(x)` come near to when `x` is very large?" : two ? "The flat ribbon is right. For which `x` do you divide by 0?" : "The upright ribbon: for which `x` do you divide by 0? The flat ribbon: which number does `h(x)` come near to when `x` is very large?", part);
        }
        /// <summary>The learner's own intercept, if the question about it closed with a wrong answer.</summary>
        static bool Own(Question ask, bool first, double place) { if (!ask.Missed) return false; try { var o = Pair(ask.Typed); return Same(first ? o.x : o.y, place); } catch (MathError) { return false; } }
        Verdict Drawn1()
        {
            if (!First && !Moved(0)) return Verdict.Unread("You see cake 2 now. Choose cake 1, and draw the graph of `h` there."); if (!lines.Closed) return Verdict.Unread("Answer question 1.1 first. When the ribbons are in place, you can move the three sweets.");
            bool one = Same(ax.Value, zero.Value) || Own(meet, true, ax.Value), two = Same(by.Value, Up.Value) || Own(start, false, by.Value), on = tx.Value != p && Same((tx.Value - p) * (ty.Value - q), a), far = (tx.Value - p) * p > 0, three = on && far; if (one && two && three) return Verdict.Right(); double part = ((one ? 1 : 0) + (two ? 1 : 0) + (three ? 1 : 0)) / 3.0;
            if (one && two && on) return Verdict.Wrong("one-part-only", "A and B are right. T is on the graph too, but on the same part as A and B. A hyperbola has two parts: put T on the other one.", part);
            if (one && two) return Verdict.Wrong("other-part-wrong", $"A and B are right. For T, choose a value of `x` on the other side of the ribbon `x = {p}`, and calculate `h(x)`.", part);
            if (Same(ax.Value, Up.Value) && Same(by.Value, zero.Value)) return Verdict.Wrong("intercepts-swapped", "You changed the places of the two intercepts. On which axis is `y = 0`?", part);
            var bad = new[] { one ? "" : "A", two ? "" : "B", three ? "" : "T" }.Where(o => o != "").ToArray(); return Verdict.Wrong("points-wrong", $"Look at {string.Join(" and ", bad)} again. {(one ? "" : "At A, `h(x) = 0`. ")}{(two ? "" : "At B, `x = 0`. ")}{(three ? "" : $"T must be on the graph, on the other side of the ribbon `x = {p}`.")}".Trim(), part);
        }
        Verdict Drawn2()
        {
            if (First && !Moved(4)) return Verdict.Unread("You see cake 1 now. Choose cake 2, and draw the graph of `g` there.");
            bool one = Same(u.Value, s), two = Same(dy.Value, Low.Value), three = Same(cx.Value, root.Value); if (one && two && three) return Verdict.Right(); double part = ((one ? 1 : 0) + (two ? 1 : 0) + (three ? 1 : 0)) / 3.0;
            if (one && two && Same(cx.Value, -root.Value)) return Verdict.Wrong("increasing-or-decreasing", $"The ribbon and B are right. But is the graph of a power with the base `{b}` increasing or decreasing?", part);
            if (one && Same(dy.Value, s)) return Verdict.Wrong("power-0-is-0", $"The ribbon is right. At B, `x = 0`. What is `{Base}^0`? It is not 0.", part);
            return Verdict.Wrong("points-wrong", $"{(one ? "" : $"The ribbon: `{Base}^x` comes near to 0, so which number does `g(x)` come near to? ")}{(two ? "" : "B: calculate `g(0)`. ")}{(three ? "" : "A: solve `g(x) = 0`, with powers of the same base.")}".Trim(), part);
        }

        void Ask()
        {
            Questions.Add(lines = new Question
            {
                Number = "1.1", Concept = "Draw the asymptotes of a hyperbola", Marks = 2, Level = 1, Uses = new[] { "v", "w" }, Ask = "Draw the asymptotes of `h`. Drag the two ribbons on cake 1 to the right places, or use the sliders. The labels show the equations of your two lines.",
                Check = Ribbons, Solve = () => { which.Index = 0; v.Value = p; w.Value = q; }, Why = $"The bottom of the fraction is 0 when `x = {p}`, and `{Part}` comes near to 0 when `x` is very large. So the asymptotes are `x = {p}` and `y = {q}`.",
                Show = Look("A ribbon shows a line that the graph never reaches. The upright one stands where you would divide by 0."), Prove = Look($"There is no `h({p})`. And `{Part}` is never 0, so `h(x)` is never `{q}`.")
            });
            Questions.Add(start = new Question
            {
                Number = "1.2", Concept = "y-intercept of a hyperbola", Marks = 2, Level = 1, Ask = "Write down the coordinates of the `y`-intercept of `h`.", Reply = Reply.Point(0, Up),
                Slips = { new Slip { Code = "sign-of-fraction", Typed = () => Point(0, q + new Fraction(a, p)), Help = $"Put `x = 0` into `{Shift("x", p)}`. You get `{-p}`, and not `{p}`." }, new Slip { Code = "found-x-intercept", Typed = () => Point(zero, 0), Help = "That is where the graph cuts the `x`-axis. On the `y`-axis, `x = 0`." }, new Slip { Code = "swapped-coordinates", Typed = () => Point(Up, 0), Help = "The point is on the `y`-axis. Which coordinate is 0?" } },
                Working = () => new[] { $"`x = 0`", $"`h(0) = {a}/({-p}) {Plus(q)} = {Up}`, so the point is `{Point(0, Up)}`" },
                Show = Look("Look at the `y`-axis. What is `x` at every point of this axis?"), Prove = Look($"B is the `y`-intercept: `h(0) = {Up}`.", 0, () => known = "B")
            });
            Questions.Add(domain = new Question
            {
                Number = "1.3", Concept = "Domain of a hyperbola", Marks = 1, Level = 1, Ask = "Write down the domain of `h`.", Reply = Hinted(Reply.Interval($"x != {p}"), "such as x ≠ 7"),
                Slips = new List<Slip> { new Slip { Code = "sign-of-p", Typed = () => $"x != {-p}", Help = "Which value of `x` makes the bottom of the fraction 0?" }, new Slip { Code = "used-q", Typed = () => $"x != {q}", Help = "That number belongs to the range. The domain is about `x`." } }.Where(o => p != q || o.Code != "used-q").ToList(),
                Working = () => new[] { $"`x elem RR`, `x != {p}`" },
                Show = Look("For which values of `x` can you calculate `h(x)`? One value of `x` gives an error on your calculator."), Prove = Look($"The graph has a point at every `x`, but not on the upright ribbon `x = {p}`.")
            });
            string top0 = $"{a}/({Shift("x", p)}) = {-q}";
            Questions.Add(meet = new Question
            {
                Number = "1.4", Concept = "x-intercept of a hyperbola", Marks = 2, Level = 2, Ask = "Calculate the coordinates of the `x`-intercept of `h`.", Reply = Reply.Point(zero, 0),
                Slips = { new Slip { Code = "sign-of-q", Typed = () => Point(p + new Fraction(a, q), 0), Help = $"First take `{q}` to the other side of the equation. What happens to its sign?" }, new Slip { Code = "found-y-intercept", Typed = () => Point(0, Up), Help = "That is where the graph cuts the `y`-axis. On the `x`-axis, `y = 0`." }, new Slip { Code = "swapped-coordinates", Typed = () => Point(0, zero), Help = "The point is on the `x`-axis. Which coordinate is 0?" } },
                Working = () => new[] { $"`{TextH} = 0`, so `{top0}`", $"`{Shift("x", p)} = {new Fraction(-a, q)}`, so `x = {zero}`", $"The point is `{Point(zero, 0)}`." },
                Show = Look("Look at the `x`-axis. What is `h(x)` at every point of this axis?"), Prove = Look($"A is the `x`-intercept: `h({zero}) = 0`.", 0, () => known = "A")
            });
            double given = Enumerable.Range(1, 11).Select(i => p + Math.Sign(p) * i / 2.0).First(x => Math.Abs(x) <= 5.5 && Math.Abs(H(x)) <= 5.5 && H(x) * 2 == Math.Round(H(x) * 2));
            Questions.Add(drawH = new Question
            {
                Number = "1.5", Concept = "Draw a hyperbola", Marks = 3, Level = 2, Uses = new[] { "cake", "ax", "by", "tx", "ty" }, Ask = "Draw the graph of `h` on cake 1. Drag sweet A to the `x`-intercept and sweet B to the `y`-intercept. The graph has another part, which cuts no axis: drag sweet T to any point on that part. You can also use the sliders.",
                Check = Drawn1, Solve = () => { which.Index = 0; ax.Value = zero.Value; by.Value = Up.Value; tx.Value = given; ty.Value = H(given); },
                Why = $"The intercepts are `{Point(zero, 0)}` and `{Point(0, Up)}`. They are {(p > 0 ? "to the left" : "to the right")} of the asymptote `x = {p}`, so the other part is {(p > 0 ? "to the right" : "to the left")} of it, {((H(given) > q) ? "above" : "below")} `y = {q}`. One point there is `{Point(given, H(given))}`.",
                Show = Look("The red line goes through your sweets. A hyperbola has two parts, in opposite corners of the asymptotes."), Prove = Look("Each part comes closer and closer to both ribbons, and never reaches them. Turn the cake through 180° about the point where the ribbons cross: the two parts change places.")
            });
            string set = Where(sign * (k.Value < q ? 1 : -1), (p, true), (cut, strict)), other = Where(sign * (k.Value < q ? -1 : 1), (p, true), (cut, strict)), eq = strict ? "" : "=", half = sign > 0 == k.Value < q ? $"x >{eq} {cut}" : $"x <{eq} {cut}", shut = Where(sign * (k.Value < q ? 1 : -1), (p, false), (cut, strict)), where = sign > 0 ? "above" : "below";
            Questions.Add(less = new Question
            {
                Number = "1.6", Concept = "An inequality read from a hyperbola", Marks = 2, Level = 3, Ask = $"Use your graph to determine the values of `x` for which `h(x) {Rel} {k}`.", Reply = Reply.Interval(set),
                Slips = { new Slip { Code = "forgot-the-asymptote", Typed = () => half, Help = $"The number `{cut}` is right. But the graph has two parts, and it jumps at the ribbon `x = {p}`. Look at each part." }, new Slip { Code = "wrong-side", Typed = () => other, Help = $"Your numbers are right. But there the graph is on the other side of the line `y = {k}`." }, new Slip { Code = "asymptote-included", Typed = () => shut, Help = $"`h({p})` does not exist, so `x = {p}` can't be in the answer." }, new Slip { Code = "forgot-the-graph-point", Typed = () => Where(sign * (k.Value < q ? 1 : -1), (p, true), (cut, !strict)), Help = $"What is `h({cut})`? Look at the sign in the question." } },
                Working = () => new[] { $"`{TextH} = {k}` when `x = {cut}`", $"The graph of `h` is {where} the line `y = {k}`{(strict ? "" : ", or on it,")} for {Each(set)}" },
                Show = Look($"The green line is `y = {k}`. Which parts of your graph are {where} it?", 0, () => Level(k)), Prove = Look($"The green parts of the `x`-axis are the answer. There the graph is {where} the line `y = {k}`.", 0, Green)
            });
            string powers = $"{Base}^x = {-s}";
            Questions.Add(drawG = new Question
            {
                Number = "1.7", Concept = "Draw an exponential graph", Marks = 3, Level = 2, Uses = new[] { "cake", "u", "dy", "cx" }, Ask = "Now choose cake 2, and draw the graph of `g`. Drag the ribbon to the asymptote, sweet A to the `x`-intercept and sweet B to the `y`-intercept. You can also use the sliders.",
                Check = Drawn2, Solve = () => { which.Index = 1; u.Value = s; cx.Value = root.Value; dy.Value = Low.Value; },
                Why = $"The asymptote is `y = {s}`. `g(0) = 1 {Plus(s)} = {Low}`, so `B{Point(0, Low)}`. `{powers}` gives `x = {root}`, so `A{Point(root, 0)}`. The function is {(b.Value > 1 ? "increasing, because the base is larger than 1" : "decreasing, because the base is between 0 and 1")}.",
                Show = Look("This graph has only one asymptote. The red line goes through your two sweets and comes near to your ribbon.", 1), Prove = Look($"On the {(b.Value > 1 ? "left" : "right")} the graph comes closer and closer to the ribbon `y = {s}`.", 1)
            });
            Fraction far2 = M * s; string way = m2 > 0 ? ">" : "<", back = m2 > 0 ? "<" : ">";
            Questions.Add(range = new Question
            {
                Number = "1.8", Concept = "The range of a·f(x)", Marks = 2, Level = 3, Ask = $"The graph of `w` is another line of icing on cake 2, and `w(x) = {TextW}`. Write down the range of `w`.", Reply = Hinted(Reply.Interval($"y {way} {far2}"), "such as y ≤ 7"),
                Slips = { new Slip { Code = "forgot-the-factor", Typed = () => $"y > {s}", Help = $"That is the range of `g`. Each height of `w` is `{M}` times a height of `g`." }, new Slip { Code = "side-of-the-asymptote", Typed = () => $"y {back} {far2}", Help = m2 > 0 ? "The number is right. A positive factor keeps the graph on the same side of its asymptote." : "The number is right. But the factor is negative, so the graph is reflected in the `x`-axis too." }, new Slip { Code = "added-the-factor", Typed = () => $"y > {s + M}", Help = $"`{TextW}` means that you multiply each height by `{M}`. You added it." } },
                Working = () => new[] { $"Range of `g`: `y > {s}`. Every height is multiplied by `{M}`, and `{M} * {Sub(s)} = {far2}`", $"Range of `w`: `y {way} {far2}`" + (m2 < 0 ? ". The sign turns, because the factor is negative" : "") },
                Show = Look($"Take one point of the graph of `g`. Its height is multiplied by `{M}`. What happens to the height of the ribbon?", 1), Prove = Look($"Each arrow goes from `g(x)` to `w(x)`. The asymptote moves to `y = {far2}`. A stays in its place, because `{M} * 0 = 0`.", 1, Stretch)
            });
            string line = $"y = {c}", answer = c > 0 ? $"{Edge} <= a < 0" : $"0 < a <= {Edge}", sa = $"{(s == -1 ? "-" : $"{s}")}a";
            Questions.Add(miss = new Question
            {
                Number = "1.9", Concept = "A stretched graph that misses a line", Marks = 3, Level = 4, Uses = new[] { "a" }, Ask = $"Refilwe also thinks of the graph of `v(x) = a * g(x)`, where `a != 0`. A row of candles stands on the line `{line}` of cake 2. For which values of `a` does the graph of `v` never meet the line `{line}`?", Reply = Hinted(Reply.Interval(answer), "such as 1 ≤ a < 5"),
                Slips =
                {
                    new Slip { Code = "forgot-the-other-end", Typed = () => c > 0 ? $"a >= {Edge}" : $"a <= {Edge}", Help = $"The number is right, but test a {(c > 0 ? "positive" : "negative")} value of `a` too. Does its graph miss the line?" }, new Slip { Code = "wrong-side", Typed = () => c > 0 ? $"a < {Edge}" : $"a > {Edge}", Help = $"For these values the graph does meet the line. Where is its asymptote, `y = {sa}`?" },
                    new Slip { Code = "asymptote-on-the-line", Typed = () => c > 0 ? $"{Edge} < a < 0" : $"0 < a < {Edge}", Help = $"Test `a = {Edge}`. Then the line `{line}` is the asymptote. Does the graph reach it?" }, new Slip { Code = "sign-of-a", Typed = () => c > 0 ? $"0 < a <= {-Edge}" : $"{-Edge} <= a < 0", Help = "Check the sign of `a`. For a negative `a` the graph lies below its asymptote." }
                },
                Working = () => new[]
                {
                    $"The asymptote of `v` is `y = {sa}`. The graph is above it for `a > 0`, and below it for `a < 0`.",
                    c > 0 ? $"For `a > 0`, `{sa} < 0 < {c}`, so the graph meets the line. So `a < 0`, and the graph must stay below the line: `{sa} <= {c}`" : $"For `a < 0`, `{sa} > 0 > {c}`, so the graph meets the line. So `a > 0`, and the graph must stay above the line: `{sa} >= {c}`",
                    $"`a {(c > 0 ? ">=" : "<=")} {Edge}`, so `{answer}`"
                },
                Show = Look("Change `a`, and look at the asymptote and at the side on which the graph lies. When can it reach the candles?", 1, () => Wax(-1)), Prove = Look($"For `a = {Edge}` the candles stand on the asymptote, and the graph never reaches them. Move `a` nearer to 0: the graph stays away from the candles.", 1, () => { Wax(Edge.Value); edgeOn = true; })
            });
        }
    }
}
