using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>An equation as a balance: closed boxes with the same unknown mass, and weights of 1 kg. It stays level only when the same is done on both sides.</summary>
    public class BalanceSteps : Grade8Activity
    {
        class Pan { public int Box, One; } (int a, int b, int c, int d, int x)[] tasks; int at, mass; Pan l = new Pan(), r = new Pan(); readonly HashSet<int> kept = new HashSet<int>(); Prop beam, panL, panR; G8Shape boxes, ones; readonly Sign[] tags = new Sign[14], sides = new Sign[2]; double tilt; string first = "";
        public override string Id => "g8-balance-steps";
        public override string Title => "Keep it level";
        public override string Topic => Grade8Topic.Equations;
        public override string Aim => "Solve equations by doing the same on both sides of a balance.";
        public override string[] Method => new[] { "Each closed box has the same unknown mass, `x` kg. The small weights are 1 kg each.", "Take boxes and weights off. The balance stays level only if you do the same on both sides.", "When only boxes are left on one side and only weights on the other, share equally.", "Solve three equations, and then answer the questions." };
        public override string Model => "The boxes themselves weigh nothing here. Only what is inside counts.";
        public override string[] DataSheet => new[] { "What you do on one side, you do on the other side.", "Check your answer: put it in the place of `x` on both sides." };
        protected override void Build()
        {
            Scene.Room = "AlgebraHall"; var all = new List<(int, int, int, int, int)>(); foreach (bool right in new[] { false, true, true }) { int a, b, c, d, x; do { a = From(Random, 2, 5); c = right ? From(Random, 1, a - 1) : 0; x = From(Random, 2, 6); b = From(Random, 1, 6); d = (a - c) * x + b; } while (d > 15 || a - c < 2 && !right || all.Any(t => t.Item5 == x)); all.Add((a, b, c, d, x)); } tasks = all.ToArray();
            beam = Scene.Add("AlgebraBalance"); panL = Scene.Add("AlgebraPan", -3, 2.2, 0); panR = Scene.Add("AlgebraPan", 3, 2.2, 0); boxes = new G8Shape(Scene, "B45309"); ones = new G8Shape(Scene, "475569"); for (int i = 0; i < tags.Length; i++) { tags[i] = Scene.Label("`x`", 0, 0, 0); tags[i].Card = false; tags[i].Pixels = 14; } for (int i = 0; i < 2; i++) { sides[i] = Scene.Label("", 0, 0, 0); sides[i].Pixels = 17; }
            void Take(string id, string label, Func<Pan> p, bool box) { var b = Button(id, label, () => { if (box) p().Box--; else p().One--; Look(); }); b.Visible = () => !kept.Contains(at); b.Enabled = () => (box ? p().Box : p().One) > 0; }
            Take("left-box", "Left: take off one box", () => l, true); Take("right-box", "Right: take off one box", () => r, true); Take("left-one", "Left: take off 1 kg", () => l, false); Take("right-one", "Right: take off 1 kg", () => r, false);
            var share = Button("share", "", Share, true); share.Text = () => $"Share both sides into {Math.Max(l.Box, r.Box)} equal parts"; share.Visible = () => Sharing; Button("again", "Start this one again", Load).Visible = () => !kept.Contains(at); Button("next", "Next equation", () => { at++; Load(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Left side", () => $"`{Side(l)}`"); Read("Right side", () => $"`{Side(r)}`"); Formula = () => Level ? $"`{Side(l)} = {Side(r)}`" : $"`{Side(l)} != {Side(r)}`"; Table.Columns = new[] { new Column("Equation"), new Column("Solution") }; Table.Needed = 3; Load(); Ask();
        }
        const double PanTop = 0.62; static string Side(Pan p) => Exact.Poly("x", p.Box, p.One); int Mass(Pan p) => p.Box * mass + p.One; bool Level => Mass(l) == Mass(r); bool Sharing => Level && (l.Box > 1 && l.One == 0 && r.Box == 0 || r.Box > 1 && r.One == 0 && l.Box == 0); bool Solved => Level && (l.Box == 1 && l.One == 0 && r.Box == 0 || r.Box == 1 && r.One == 0 && l.Box == 0);
        void Load() { var t = tasks[at]; mass = t.x; l = new Pan { Box = t.a, One = t.b }; r = new Pan { Box = t.c, One = t.d }; first = $"{Side(l)} = {Side(r)}"; Message = $"Equation {at + 1}: `{first}`. How much is in one box? Take off the same on both sides."; }
        void Share() { if (!Sharing) return; int n = Math.Max(l.Box, r.Box); foreach (var p in new[] { l, r }) { p.Box /= n; p.One /= n; } Look(); }
        void Look() => Message = Solved ? $"One box is level with {mass} weights, so `x = {mass}`. Record it." : !Level ? $"The balance tips to the {(Mass(l) > Mass(r) ? "left" : "right")}. Do the same on the other side." : Sharing ? "Only boxes on one side, and only weights on the other. Now share equally." : "Level again. What can still come off both sides?";
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (!Solved) { Message = "Go on until one box stands alone on one side, and the balance is level."; return null; } kept.Add(at); Message = at < 2 ? "Recorded. Go to the next equation." : "Three equations are solved. Answer the questions."; return new Cell[] { $"`{first}`", $"`x = {mass}`" }; }
        protected override void Tick(double dt)
        {
            double want = Math.Max(-12, Math.Min(12, (Mass(l) - Mass(r)) * 3)); tilt += (want - tilt) * (dt <= 0 ? 1 : 1 - Math.Exp(-6 * dt)); beam["Beam"].Turn = new V3(0, 0, tilt); double c = Math.Cos(tilt * Math.PI / 180) * 3, s = Math.Sin(tilt * Math.PI / 180) * 3; panL.At = new V3(-c, 2.2 - s, 0); panR.At = new V3(c, 2.2 + s, 0);
            var box = new List<V3>(); var one = new List<V3>(); foreach (var (p, pan) in new[] { (l, panL), (r, panR) }) { V3 b0 = pan.At + new V3(0, PanTop, 0); for (int i = 0; i < p.Box; i++) box.Add(b0 + new V3(-0.7 + i % 2 * 0.58, i / 2 * 0.57, 0)); for (int i = 0; i < p.One; i++) one.Add(b0 + new V3(0.34 + i % 3 * 0.29, i / 3 * 0.26, 0)); if (p.Box == 0) for (int i = one.Count - p.One; i < one.Count; i++) one[i] = one[i] - new V3(0.63, 0, 0); }
            string key = $"{tilt:0.0} {l.Box} {l.One} {r.Box} {r.One}"; boxes.Draw(key, m => { foreach (var p in box) m.Box(p - new V3(0.28, 0, 0.28), p + new V3(0.28, 0.55, 0.28)); return m; }); ones.Draw(key, m => { foreach (var p in one) m.Round(p, 12, (0, 0), (0.13, 0), (0.13, 0.2), (0.06, 0.24), (0, 0.24)); return m; });
            for (int i = 0; i < tags.Length; i++) { tags[i].Visible = i < box.Count; if (i < box.Count) { tags[i].At = box[i] + new V3(0, 0.27, -0.3); tags[i].Colour = "FFFFFF"; } } sides[0].Text = $"`{Side(l)}`"; sides[1].Text = $"`{Side(r)}`"; sides[0].At = panL.At + new V3(0, -0.45, -1.2); sides[1].At = panR.At + new V3(0, -0.45, -1.2); PatternsParts.Frame(Scene, new V3(0, 2.2, 0), 9.6, 5, 0, 9); Scene.LowPitch = 2;
        }
        internal static Reply X(Fraction v) { var q = Reply.Exact(v.ToString()); q.Hint = "x = …"; q.Keys = new[] { "x", "=", "−", "/" }; return q; }
        void Ask()
        {
            Action hint(string h) => () => Message = h; int a = From(Random, 3, 15), x0 = From(Random, 2, 12); Questions.Add(Typed("Solve by inspection", 1, 1, $"Solve for `x`: `x + {a} = {a + x0}`.", X(x0), new[] { $"`x = {a + x0} - {a} = {x0}`" }, hint("Which number plus the first number gives the second?"), S("added", (2 * a + x0).ToString(), $"Take {a} away on both sides.")));
            int x1 = Of(Random, -1, 1) * From(Random, 2, 9), p = From(Random, 4, 8), q = From(Random, 2, p - 2), b = From(Random, 3, 12), d = (p - q) * x1 - b;
            Questions.Add(Typed("Letters on both sides", 3, 2, $"Solve for `x`: `{Exact.Poly("x", p, -b)} = {Exact.Poly("x", q, d)}`.", X(x1), new[] { $"`{p}x - {q}x = {d} + {b}`", $"`{p - q}x = {d + b}`", $"`x = {x1}`" }, hint("First get all the boxes on one side."), S("sign", new Fraction(d - b, p - q).ToString(), $"To remove `-{b}`, add {b} on both sides."), S("added-the-letters", new Fraction(d + b, p + q).ToString(), $"Take `{q}x` away on both sides.")));
            int x2, k, m, n; do { x2 = From(Random, 2, 9); k = From(Random, 3, 5); m = From(Random, 2, 6); n = k * (x2 - m) - x2; } while (n == 0); Questions.Add(Typed("Equation with brackets", 3, 2, $"Solve for `x`: `{k}(x - {m}) = {Exact.Poly("x", 1, n)}`.", X(x2), new[] { $"`{k}x - {k * m} = {Exact.Poly("x", 1, n)}`", $"`{k - 1}x = {n + k * m}`", $"`x = {x2}`" }, hint("First multiply out the bracket. Both terms!"), S("first-term-only", new Fraction(n + m, k - 1).ToString(), $"The {k} also multiplies `-{m}`.")));
            int x3 = From(Random, 2, 8), v = From(Random, 2, 6), w = From(Random, 2, 9); Questions.Add(Typed("Equation with a fraction", 3, 2, $"Solve for `x`: `x/{v} + {w} = {x3 + w}`.", X(x3 * v), new[] { $"`x/{v} = {x3 + w} - {w}`", $"`x/{v} = {x3}`", $"`x = {x3} * {v} = {x3 * v}`" }, hint("First take the number away. Then multiply."), S("divided", new Fraction(x3, v).ToString(), $"`x` was divided by {v}. To undo that, multiply by {v}."), S("did-not-multiply", x3.ToString(), $"That is `x/{v}`, and not `x`.")));
            int c = Of(Random, 2, 3, 5), e = c == 2 ? From(Random, 3, 6) : c == 3 ? From(Random, 2, 4) : From(Random, 2, 3), pow = (int)Math.Pow(c, e); Questions.Add(Typed("The letter as an exponent", 2, 2, $"Solve for `x`: `{c}^x = {pow}`.", X(e), new[] { $"`{pow} = {c}^{e}`", $"`x = {e}`" }, hint($"Write the number as a power of {c}."), S("divided", new Fraction(pow, c).ToString(), $"`{c}^x` is not `{c} * x`.")));
        }
    }
}
