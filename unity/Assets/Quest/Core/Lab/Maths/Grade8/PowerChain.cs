using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A power written out as a chain of equal factors. Chains are joined, cancelled and repeated, and the learner counts what is left.</summary>
    public class PowerChain : Grade8Activity
    {
        (int m, int n, char op)[] tasks; int at; bool open; readonly HashSet<int> kept = new HashSet<int>(); LabSlider mine; G8Shape a, b, gone; Shape bar; readonly Sign[] xs = new Sign[24]; double t;
        public override string Id => "g8-power-chain";
        public override string Title => "Chains of factors";
        public override string Topic => Grade8Topic.Exponents;
        public override string Aim => "Find the laws of exponents by writing powers out, and see why `x^0 = 1`.";
        public override string[] Method => new[] { "Read the calculation, and predict the exponent of the answer.", "Write the powers out. Each block is one factor `x`.", "Count the blocks that are left. Was your prediction right? Record it.", "Do all four calculations, and then answer the questions." };
        public override string Model => "`x` can be any number except 0, because you can't divide by 0.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m+n)`", "`a^m/a^n = a^(m-n)`", "`(a^m)^n = a^(m*n)`", "`(a * b)^n = a^n * b^n`", "`a^0 = 1`" };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; int p = From(Random, 2, 5), q = From(Random, 2, 5); while (q == p) q = From(Random, 2, 5); int r = From(Random, 5, 8), s = From(Random, 2, r - 2); var (u, v) = Of(Random, (3, 2), (2, 3), (4, 2), (3, 3), (2, 4)); int w = From(Random, 3, 5); tasks = new[] { (p, q, '*'), (r, s, '/'), (u, v, '^'), (w, w, '/') };
            a = new G8Shape(Scene, "F59E0B"); b = new G8Shape(Scene, "3B82F6"); gone = new G8Shape(Scene, "CBD5E1", 0.45); bar = Scene.Shape("0F172A", 1, true); for (int i = 0; i < xs.Length; i++) { xs[i] = Scene.Label("`x`", 0, 0, 0); xs[i].Card = false; xs[i].Pixels = 15; }
            mine = Slider("mine", "My prediction: the exponent is", 0, 16, 1, 1); mine.Visible = () => !open;
            Button("open", "Write it out", () => { open = true; t = 0; Message = (Now.op == '/' ? "Every `x` below the line cancels one `x` above it. " : Now.op == '*' ? "The two chains become one chain. " : $"The chain of {Now.m} stands there {Now.n} times. ") + (mine.Value == Left ? "Your prediction was right. Record it." : $"You predicted {mine.Value}. Count the blocks that are left, and record it."); }, true).Visible = () => !open;
            Button("next", "Next calculation", () => { at++; open = false; mine.Set(1); Say(); }, true).Visible = () => kept.Contains(at) && at < 3;
            Read("Calculation", () => $"`{Text}`"); Read("Factors left", () => open ? $"{Left}" : "?"); Formula = () => open ? $"`{Text} = {(Left == 0 ? "x^0 = 1" : Pow(Left))}`" : $"`{Text} = x^(?)`".Replace("x^(?)", "?");
            Table.Columns = new[] { new Column("Calculation"), new Column("Factors left", "", 0), new Column("Answer") }; Table.Needed = 4; Say(); Ask();
        }
        static string Pow(int n, string x = "x") => n == 0 ? "1" : n == 1 ? x : $"{x}^{n}";
        (int m, int n, char op) Now => tasks[at]; int Left => Now.op == '*' ? Now.m + Now.n : Now.op == '/' ? Now.m - Now.n : Now.m * Now.n; string Text => Now.op == '*' ? $"{Pow(Now.m)} * {Pow(Now.n)}" : Now.op == '/' ? $"{Pow(Now.m)}/{Pow(Now.n)}" : $"({Pow(Now.m)})^{Now.n}";
        void Say() => Message = $"Calculation {at + 1}: `{Text}`. What will the exponent of the answer be?" + (at == 3 ? " Think about what is left when everything cancels." : "");
        protected override Cell[] Measure() { if (!open) { Message = "Predict first, and then write the powers out."; return null; } if (!kept.Add(at)) { Message = "You recorded this already."; return null; } Message = (Left == 0 ? "Everything cancels, and `1` is left. So `x^0 = 1`. " : "") + (at < 3 ? "Recorded. Go to the next calculation." : "Recorded. Which rule do you see for each kind? Answer the questions."); return new Cell[] { $"`{Text}`", Left, $"`{(Left == 0 ? "1" : Pow(Left))}`" }; }
        protected override void Tick(double dt)
        {
            t = Math.Min(1, t + dt / 1.1); var (m, n, op) = Now; double s = Smooth(t); var pa = new List<V3>(); var pb = new List<V3>(); var off = new List<V3>(); const double w = 0.8;
            if (!open) { pa.Add(new V3(-w, 0, 0)); if (op != '^') pb.Add(new V3(w, 0, 0)); }
            else if (op == '*') { double L = (m + n) * w; for (int i = 0; i < m + n; i++) (i < m ? pa : pb).Add(new V3(-L / 2 + (i + 0.5) * w + (i < m ? -1 : 1) * 0.5 * (1 - s), 0, 0)); }
            else if (op == '^') for (int j = 0; j < n; j++) for (int i = 0; i < m; i++) (j % 2 == 0 ? pa : pb).Add(new V3((i - (m - 1) / 2.0) * w, 0, (n - 1) / 2.0 * 0.95 - j * 0.95 * s));
            else for (int i = 0; i < m; i++) { V3 top = new V3((i - (m - 1) / 2.0) * w, 0, 0.55), low = new V3((i - (m - 1) / 2.0) * w, 0, -0.55); if (i < n) { if (s < 0.5) { pa.Add(top); pb.Add(low); } else { off.Add(top); off.Add(low); } } else pa.Add(top); }
            G8Mesh Lay(G8Mesh g, List<V3> all) { foreach (var p in all) g.Box(p - new V3(0.35, 0, 0.35), p + new V3(0.35, 0.35, 0.35)); return g; } string key = $"{at} {open} {s:0.00}"; a.Draw(key, g => Lay(g, pa)); b.Draw(key, g => Lay(g, pb)); gone.Draw(key, g => Lay(g, off));
            bar.Strips(open && op == '/' ? new[] { (new V3(-m * w / 2 - 0.1, 0.02, 0), new V3(m * w / 2 + 0.1, 0.02, 0)) } : new (V3, V3)[0], 0.07, V3.Up); int k = 0; var at2 = pa.Concat(pb).Concat(off).ToArray(); foreach (var x in xs) { x.Visible = k < at2.Length; if (k < at2.Length) { x.At = at2[k] + V3.Up * 0.37; x.Text = open ? "`x`" : $"`{(k == 0 ? Pow(m) : Pow(n))}`"; x.Colour = k >= pa.Count + pb.Count ? "94A3B8" : "0F172A"; } k++; }
            PatternsParts.Frame(Scene, V3.Zero, 8.4, 3.9, 0, 62); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        static double Smooth(double t) => PatternsParts.Smooth(t);
        void Ask()
        {
            Action hint(string h) => () => Message = h; string v = Of(Random, "a", "k", "p", "y"); int m = From(Random, 3, 7), n = From(Random, 2, 6);
            Questions.Add(Typed("Multiply powers", 1, 1, $"Simplify `{v}^{m} * {v}^{n}`.", In(v, $"{v}^{m + n}"), new[] { $"`{v}^({m} + {n}) = {v}^{m + n}`" }, hint("How many factors stand in the whole chain?"), S("multiplied-exponents", $"{v}^{m * n}", "The chains are joined, so add the exponents.")));
            int c = From(Random, 2, 5), d = From(Random, 2, 4), e = From(Random, 3, 6), f = From(Random, 2, 5);
            Questions.Add(Typed("Multiply powers with numbers", 2, 2, $"Simplify `{c}{v}^{e} * {d}{v}^{f}`.", In(v, $"{c * d}{v}^{e + f}"), new[] { $"Numbers: `{c} * {d} = {c * d}`", $"Powers: `{v}^({e} + {f}) = {v}^{e + f}`, so `{c * d}{v}^{e + f}`" }, hint("Multiply the numbers, and add the exponents."), S("added-numbers", $"{c + d}{v}^{e + f}", $"`{c} * {d}` is not `{c} + {d}`."), S("multiplied-exponents", $"{c * d}{v}^{e * f}", "Add the exponents. Multiply only the numbers in front.")));
            int g = From(Random, 2, 6), h = g + From(Random, 2, 5), q = From(Random, 2, 4), r = From(Random, 2, 6);
            Questions.Add(Typed("Divide powers", 2, 2, $"Simplify `({q * r}{v}^{h})/({q}{v}^{g})`.", In(v, $"{r}{v}^{h - g}"), new[] { $"Numbers: `{q * r}/{q} = {r}`", $"Powers: `{v}^({h} - {g}) = {v}^{h - g}`, so `{r}{v}^{h - g}`" }, hint("How many factors below the line can cancel?"), S("divided-exponents", h % g == 0 ? $"{r}{v}^{h / g}" : $"{r}{v}^{h + g}", "Each factor below the line cancels one above it, so subtract the exponents."), S("subtracted-numbers", $"{q * r - q}{v}^{h - g}", $"Divide the numbers: `{q * r}/{q}`.")));
            int i2 = From(Random, 2, 4), j = From(Random, 2, 5), k = From(Random, 2, 3);
            Questions.Add(Typed("Power of a product", 2, 2, $"Simplify `({i2}{v}^{j})^{k}`.", In(v, $"{(int)Math.Pow(i2, k)}{v}^{j * k}"), new[] { $"`= {i2}^{k} * ({v}^{j})^{k}`", $"`= {(int)Math.Pow(i2, k)}{v}^{j * k}`" }, hint($"The whole bracket stands there {k} times."), S("number-forgotten", $"{i2}{v}^{j * k}", $"The {i2} is inside the bracket too, so it also gets the exponent {k}."), S("number-times", $"{i2 * k}{v}^{j * k}", $"`{i2}^{k}` is not `{i2} * {k}`."), S("added-exponents", $"{(int)Math.Pow(i2, k)}{v}^{j + k}", $"The chain of {j} stands there {k} times, so multiply.")));
            int z = From(Random, 2, 9), y = From(Random, 2, 4), o = From(Random, 3, 9);
            Questions.Add(Typed("The exponent 0", 2, 2, $"Calculate `{z}{v}^0 + {y}^3 - {o}^0`, if `{v}` is not 0.", Num(z + y * y * y - 1), new[] { $"`{v}^0 = 1`, so `{z}{v}^0 = {z} * 1 = {z}`, and `{o}^0 = 1`", $"`{z} + {y * y * y} - 1 = {z + y * y * y - 1}`" }, hint("Something to the power 0 is 1, and not 0."), S("zero", (y * y * y).ToString(), $"`{v}^0` is 1, and not 0."), S("number-too", (1 + y * y * y - 1).ToString(), $"Only the `{v}` has the exponent 0. The {z} stays.")));
        }
    }
}
