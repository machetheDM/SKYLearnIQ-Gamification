using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Integers as counters of +1 and −1. A pair of them is 0. To take away a counter that isn't there, the learner first puts in zero pairs.</summary>
    public class ZeroPairs : Grade8Activity
    {
        (int a, int b, bool minus)[] tasks; int at, plus, less, putPlus, putLess; readonly HashSet<int> kept = new HashSet<int>(); G8Shape yes, no; readonly Sign[] marks = new Sign[40]; Sign zero; Shape ring;
        public override string Id => "g8-zero-pairs";
        public override string Title => "Counters that cancel";
        public override string Topic => Grade8Topic.Integers;
        public override string Aim => "See why subtracting a negative number is the same as adding a positive one.";
        public override string[] Method => new[] { "An orange counter is worth `+1`, and a blue counter is worth `-1`. Together they are 0.", "Read the calculation. The first number lies there already.", "To add, put counters in. To subtract, take counters out. If there are not enough, first put in zero pairs.", "Record the answer. Do three calculations, and then answer the questions." };
        public override string Model => "Counters only work for whole numbers. The rules that you see here hold for all numbers.";
        public override string[] DataSheet => new[] { "`a - (-b) = a + b` and `a + (-b) = a - b`", "Same signs: the product and the quotient are positive.", "Different signs: the product and the quotient are negative.", "Order: brackets, then `*` and `/`, then `+` and `-`, from left to right." };

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; int s = From(Random, 2, 4), t = From(Random, 2, 4), u = From(Random, 2, 5);
            tasks = new[] { Random.Next(2) == 0 ? (s, -(s + t), false) : (-(s + t), s, false), (-(t + 2 + Random.Next(2)), -t, true), Random.Next(2) == 0 ? (t, -u, true) : (-t, u, true) };
            yes = new G8Shape(Scene, "F59E0B"); no = new G8Shape(Scene, "60A5FA"); ring = Scene.Shape("10B981", 0.35, true); for (int i = 0; i < marks.Length; i++) { marks[i] = Scene.Label("", 0, 0, 0); marks[i].Card = false; marks[i].Pixels = 22; marks[i].Colour = "0F172A"; } zero = Scene.Label("these pairs are 0", 0, 0, 0); zero.Pixels = 13; zero.Colour = Green;
            void Put(string id, string label, int p, int l, bool pair = false) { var b = Button(id, label, () => { plus += p; less += l; if (!pair) { putPlus += p; putLess += l; } Look(); }); b.Enabled = () => plus + p >= 0 && less + l >= 0 && plus + p <= 18 && less + l <= 18; }
            Put("in-plus", "Put in `+1`", 1, 0); Put("in-minus", "Put in `-1`", 0, 1); Put("out-plus", "Take out `+1`", -1, 0); Put("out-minus", "Take out `-1`", 0, -1); Put("pair", "Put in a zero pair", 1, 1, true);
            Button("reset", "Start this one again", Reset).Visible = () => !kept.Contains(at); Button("next", "Next calculation", () => { at++; Reset(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Calculation", () => $"`{Text(tasks[at])}`"); Read("Worth now", () => $"`{plus - less}`");
            Formula = () => $"`{Ink(InkAmber, plus)} + {Ink(InkBlue, $"(-{less})")} = {plus - less}`";
            Table.Columns = new[] { new Column("Calculation"), new Column("Answer", "", 0) }; Table.Needed = 3; Reset(); Ask();
        }
        static string Text((int a, int b, bool minus) t) => $"{t.a} {(t.minus ? "-" : "+")} {(t.b < 0 ? $"({t.b})" : t.b.ToString())}";
        static int Value((int a, int b, bool minus) t) => t.minus ? t.a - t.b : t.a + t.b;
        void Reset()
        {
            var t = tasks[at]; plus = Math.Max(0, t.a); less = Math.Max(0, -t.a); putPlus = putLess = 0;
            Message = $"Calculation {at + 1}: `{Text(t)}`. The counters for `{t.a}` lie there. Now {(t.minus ? "take out" : "put in")} the counters for `{t.b}`.";
        }
        bool Done { get { var t = tasks[at]; int want = t.minus ? -Math.Abs(t.b) : Math.Abs(t.b); return t.b > 0 ? putPlus == want && putLess == 0 : putLess == want && putPlus == 0; } }
        void Look()
        {
            var t = tasks[at]; int left = Math.Abs(t.b) - Math.Abs(t.b > 0 ? putPlus : putLess); bool have = t.b > 0 ? plus > 0 : less > 0;
            Message = Done ? $"Done. Count what is left when the pairs cancel, and record it." : t.minus && left > 0 && !have ? $"There is no `{(t.b > 0 ? "+1" : "-1")}` left to take out. Put in a zero pair: it is worth 0, so the number doesn't change." : (t.b > 0 ? putLess : putPlus) != 0 || (t.b > 0 ? putPlus : putLess) * (t.minus ? -1 : 1) < 0 ? $"Read the calculation again: {(t.minus ? "take out" : "put in")} `{(t.b > 0 ? "+1" : "-1")}` counters." : left > 0 ? $"{left} more to {(t.minus ? "take out" : "put in")}." : "That is too many.";
        }
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this one already."; return null; } if (!Done) { Message = $"Finish the calculation first: {(tasks[at].minus ? "take out" : "put in")} the counters for `{tasks[at].b}`."; return null; }
            kept.Add(at); var t = tasks[at]; Message = (t.minus ? $"`{Text(t)} = {Value(t)}`. It is the same as `{t.a} {(t.b < 0 ? "+" : "-")} {Math.Abs(t.b)}`. " : $"`{Text(t)} = {Value(t)}`. ") + (at < 2 ? "Go to the next one." : "Answer the questions."); return new Cell[] { $"`{Text(t)}`", Value(t) };
        }
        protected override void Tick(double dt)
        {
            double X(int i) => (i % 9 - 4) * 0.82; double Z(int i, bool top) => (top ? 0.5 : -0.38) + (i / 9 == 0 ? 0 : top ? 0.88 * 2 : 0) - (i / 9 == 1 && !top ? -0.88 * 2 : 0); int n = 0; string key = $"{plus} {less}";
            V3 P(int i, bool top) => new V3(X(i), 0, Z(i, top)); G8Mesh Chips(G8Mesh m, int k, bool top) { for (int i = 0; i < k; i++) m.Round(P(i, top), 20, (0, 0), (0.36, 0), (0.38, 0.04), (0.38, 0.13), (0.34, 0.17), (0, 0.17)); return m; }
            yes.Draw(key, m => Chips(m, plus, true)); no.Draw(key, m => Chips(m, less, false)); foreach (var s in marks) s.Visible = false;
            for (int i = 0; i < plus; i++) { marks[n].Visible = true; marks[n].Text = "+"; marks[n++].At = P(i, true) + V3.Up * 0.2; } for (int i = 0; i < less; i++) { marks[n].Visible = true; marks[n].Text = "−"; marks[n++].At = P(i, false) + V3.Up * 0.2; }
            int pairs = Math.Min(plus, less); ring.Visible = zero.Visible = pairs > 0; var lines = new List<(V3, V3)>(); for (int i = 0; i < pairs; i++) lines.Add((new V3(X(i), 0.01, Z(i, false) - 0.44), new V3(X(i), 0.01, Z(i, true) + 0.44))); ring.Strips(lines, 0.8, V3.Up); zero.At = new V3(X(0) + Math.Min(pairs - 1, 8) * 0.41, 0, -1.15);
            bool two = plus > 9 || less > 9; PatternsParts.Frame(Scene, new V3(0, 0, two ? 0.85 : 0), 7.8, two ? 4.2 : 3, 0, 58); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        void Ask()
        {
            int a = From(Random, 4, 15), b = a + From(Random, 3, 12); Action hint(string t) => () => Message = t;
            Questions.Add(Typed("Add integers", 1, 1, $"Calculate `{a} + (-{b})`.", Num(a - b), new[] { $"`{a} - {b} = {a - b}`" }, hint("Which counters are there more of?"), S("sign", (b - a).ToString(), "There are more negative counters, so the answer is negative."), S("added", (-a - b).ToString(), "The signs are different, so the counters cancel.")));
            int c = From(Random, 3, 14), d = From(Random, 2, 12);
            Questions.Add(Typed("Subtract a negative number", 2, 2, $"Calculate `-{c} - (-{d})`.", Num(d - c), new[] { $"`-{c} + {d}`", $"`= {d - c}`" }, hint("Taking out negative counters makes a number larger."), S("two-minuses-more", (-c - d).ToString(), $"`-(-{d})` is `+{d}`. Taking away a negative number makes it larger.")));
            int p = From(Random, 3, 9), q = From(Random, 2, 8), r = From(Random, 2, 6);
            Questions.Add(Typed("Multiply and divide integers", 2, 2, $"Calculate `(-{p * r}) / {r} * (-{q})`.".Replace($"(-{p * r}) / {r}", $"(-{p * r})/{r}"), Num(p * q), new[] { $"`(-{p * r})/{r} = -{p}`", $"`-{p} * (-{q}) = {p * q}`" }, hint("Work from left to right. Decide on the sign first."), S("sign", (-p * q).ToString(), "A negative number times a negative number is positive.")));
            int e = From(Random, 2, 6), f = From(Random, 2, 8), g = f + From(Random, 2, 7), h = From(Random, 2, 9); int v = -e * (f - g) - h;
            Questions.Add(Typed("Order of operations with integers", 3, 2, $"Calculate `-{e}({f} - {g}) - {h}`.", Num(v), new[] { $"Brackets first: `{f} - {g} = {f - g}`", $"`-{e} * ({f - g}) = {-e * (f - g)}`", $"`{-e * (f - g)} - {h} = {v}`" }, hint("Brackets first. Then multiply. Subtract last."), S("sign", (e * (f - g) - h).ToString(), "Negative times negative is positive."), S("left-to-right", (-e * f - g - h).ToString(), $"The `-{e}` multiplies the whole bracket.")));
            int cold = From(Random, 2, 8), warm = From(Random, 9, 21);
            Questions.Add(Typed("Integers in a story", 2, 2, $"On a winter night in Sutherland it is `-{cold}` °C. At noon it is {warm} °C. By how many degrees did the temperature rise?", Num(warm + cold, "°C"), new[] { $"`{warm} - (-{cold})`", $"`= {warm + cold}`" }, hint("How far is it up to 0, and from 0 to the temperature at noon?"), S("subtracted", (warm - cold).ToString(), "That would be right if the night was above zero.")));
        }
    }
}
