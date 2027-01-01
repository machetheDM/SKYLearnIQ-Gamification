using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The HCF is the longest piece that cuts two ribbons without a rest. The LCM is the first height at which two towers of blocks are equal.</summary>
    public class EqualPieces : Grade8Activity
    {
        (int a, int b, bool hcf)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider piece, na, nb; G8Shape one, two, rest; Shape cuts; readonly Sign[] names = new Sign[2];
        public override string Id => "g8-equal-pieces";
        public override string Title => "Cut equal, stack equal";
        public override string Topic => Grade8Topic.Whole;
        public override string Aim => "See what the highest common factor and the lowest common multiple of two numbers are, and when you need each one.";
        public override string[] Method => new[] { "Task 1: cut two ribbons into equal pieces that are as long as possible, with nothing left over.", "Tasks 2 and 3: stack blocks of two sizes until the two towers are equally high, and as low as possible.", "Record each task, and then answer the questions. Ask each time: do I cut up, or do I build up?" };
        public override string Model => "All the lengths are whole centimetres.";
        public override string[] DataSheet => new[] { "HCF: the highest common factor. Multiply the prime factors that both numbers have.", "LCM: the lowest common multiple. Use every prime factor the largest number of times that it stands in one of the numbers.", "A prime number has exactly two factors. 1 is not a prime number." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; int g = Of(Random, 6, 8, 9, 12), u = Of(Random, 2, 3), v = u + 1 + 2 * Random.Next(2); while (Exact.Gcd(u, v) > 1 || g * v > 60) { g = Of(Random, 6, 8, 12); u = Of(Random, 2, 3); v = u + 1 + Random.Next(2); }
            var (c, d) = Of(Random, (4, 6), (6, 8), (6, 9), (8, 12)); var (e, f) = Of(Random, (3, 5), (4, 7), (5, 8), (10, 15), (9, 12)); tasks = new[] { (g * u, g * v, true), (c, d, false), (e, f, false) };
            one = new G8Shape(Scene, "F472B6"); two = new G8Shape(Scene, "38BDF8"); rest = new G8Shape(Scene, "DC2626"); cuts = Scene.Shape("0F172A", 1, true); for (int i = 0; i < 2; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 15; }
            piece = Slider("piece", "Length of one piece", 1, 30, 1, 5, "cm"); na = Slider("na", "", 1, 12, 1, 1); nb = Slider("nb", "", 1, 12, 1, 1); piece.Visible = () => Now.hcf; na.Visible = nb.Visible = () => !Now.hcf;
            Button("next", "Next task", () => { at++; na.Value = nb.Value = 1; Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Pink", () => Now.hcf ? $"{Now.a} cm" : $"{na.Value * Now.a} cm"); Read("Blue", () => Now.hcf ? $"{Now.b} cm" : $"{nb.Value * Now.b} cm");
            Formula = () => Now.hcf ? $"`{Now.a} = {(int)(Now.a / piece.Value)} * {piece.Value}{Left(Now.a)}`, `{Now.b} = {(int)(Now.b / piece.Value)} * {piece.Value}{Left(Now.b)}`" : $"`{na.Value} * {Now.a} = {na.Value * Now.a}`, `{nb.Value} * {Now.b} = {nb.Value * Now.b}`";
            Table.Columns = new[] { new Column("Two numbers"), new Column("Found"), new Column("Value", "cm", 0) }; Table.Needed = 3; Say(); Ask();
        }
        string Left(int n) => n % piece.Value == 0 ? "" : $" + {n % piece.Value}"; (int a, int b, bool hcf) Now => tasks[at]; int Hcf => (int)Exact.Gcd(Now.a, Now.b); int Lcm => Now.a * Now.b / Hcf;
        void Say() { na.Label = $"Pink blocks of {Now.a} cm"; nb.Label = $"Blue blocks of {Now.b} cm"; Message = Now.hcf ? $"Task 1. One ribbon is {Now.a} cm long and the other is {Now.b} cm. All the pieces must be equally long, and nothing may be left over. What is the longest piece?" : $"Task {at + 1}. Pink blocks are {Now.a} cm high and blue blocks are {Now.b} cm high. Make the two towers equally high with as few blocks as possible."; }
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } int p = (int)piece.Value, x = (int)na.Value * Now.a, y = (int)nb.Value * Now.b;
            if (Now.hcf && (Now.a % p != 0 || Now.b % p != 0)) { Message = "A red piece is left over. Try another length."; return null; } if (Now.hcf && p < Hcf) { Message = $"Nothing is left over, but there is a longer piece than {p} cm."; return null; } if (!Now.hcf && x != y) { Message = "The towers are not equally high."; return null; } if (!Now.hcf && x > Lcm) { Message = $"They are equally high at {x} cm. Can you do it with fewer blocks?"; return null; }
            kept.Add(at); Message = (Now.hcf ? $"The highest common factor of {Now.a} and {Now.b} is {p}. " : $"The lowest common multiple of {Now.a} and {Now.b} is {x}. ") + (at < 2 ? "Go to the next task." : "Answer the questions."); return new Cell[] { $"{Now.a} and {Now.b}", Now.hcf ? "HCF" : "LCM", Now.hcf ? p : x };
        }
        protected override void Tick(double dt)
        {
            var lines = new List<(V3, V3)>(); string key = $"{at} {piece.Value} {na.Value} {nb.Value}"; int[] len = { Now.a, Now.b };
            if (Now.hcf)
            {
                double s = 8.0 / Now.b; int p = (int)piece.Value; for (int r = 0; r < 2; r++) { double z = r == 0 ? 0.7 : -0.7; for (int k = p; k <= len[r]; k += p) lines.Add((new V3(-4 + k * s, 0.09, z - 0.4), new V3(-4 + k * s, 0.09, z + 0.4))); names[r].Text = $"{len[r]} cm"; names[r].At = new V3(-4 + len[r] * s / 2, 0, z - 0.4 - 11 * Scene.Pixel); }
                G8Mesh Strip(G8Mesh m, int r, bool over) { int full = len[r] / p * p; double z = r == 0 ? 0.7 : -0.7; if (over ? full < len[r] : full > 0) m.Box(new V3(-4 + (over ? full : 0) * s, 0, z - 0.35), new V3(-4 + (over ? len[r] : full) * s, 0.06, z + 0.35)); return m; }
                one.Draw(key, m => Strip(m, 0, false)); two.Draw(key, m => Strip(m, 1, false)); rest.Draw(key, m => Strip(Strip(m, 0, true), 1, true)); cuts.Strips(lines, 2.5 * Scene.Pixel, V3.Up); PatternsParts.Frame(Scene, V3.Zero, 8.8, 3.4, 0, 62);
            }
            else
            {
                int[] n = { (int)na.Value, (int)nb.Value }; double top = Math.Max(Lcm * 1.25, Math.Max(n[0] * Now.a, n[1] * Now.b)), s = 4.2 / top;
                G8Mesh Stack(G8Mesh m, int r) { double x = r == 0 ? -1.1 : 1.1; for (int k = 0; k < n[r]; k++) m.Box(new V3(x - 0.55, k * len[r] * s, -0.4), new V3(x + 0.55, (k + 1) * len[r] * s - 0.03, 0.7)); return m; }
                one.Draw(key, m => Stack(m, 0)); two.Draw(key, m => Stack(m, 1)); rest.Draw("none", m => m); for (int r = 0; r < 2; r++) { names[r].Text = $"{n[r] * len[r]} cm"; names[r].At = new V3(r == 0 ? -1.1 : 1.1, n[r] * len[r] * s + 13 * Scene.Pixel, -0.4); }
                bool same = n[0] * Now.a == n[1] * Now.b; cuts.Strips(same ? new[] { (new V3(-2.4, n[0] * Now.a * s, -0.45), new V3(2.4, n[0] * Now.a * s, -0.45)) } : new (V3, V3)[0], 3 * Scene.Pixel, new V3(0, 0, -1)); PatternsParts.Frame(Scene, new V3(0, 2.2, 0), 5.4, 5.2, 0, 10);
            }
            Scene.LowPitch = 4; Scene.HighPitch = 90;
        }
        static string Primes(int n) { var all = new List<(int p, int k)>(); for (int p = 2; n > 1; p++) { int k = 0; while (n % p == 0) { n /= p; k++; } if (k > 0) all.Add((p, k)); } return string.Join(" * ", all.Select(x => x.k == 1 ? $"{x.p}" : $"{x.p}^{x.k}")); }
        void Ask()
        {
            Action hint(string t) => () => Message = t; int n = Of(Random, 60, 72, 84, 90, 120, 126, 140, 150); string right = Primes(n); string[] wrong = { n == 72 ? "`8 * 9`" : $"`2 * {n / 2}`", $"`{Primes(n / 2 * 3)}`", $"`{Primes(n * 2)}`" };
            Questions.Add(Pick("Product of prime factors", 2, 2, $"Write {n} as a product of its prime factors.", $"`{right} = {n}`, and every base is a prime number.", hint("Divide by 2 as long as you can, then by 3, then by 5."), $"`{right}`", (wrong[0], "Are all these numbers prime?"), (wrong[1], "Multiply the factors. Do you get the number?"), (wrong[2], "Multiply the factors. Do you get the number?")));
            int g = From(Random, 4, 15), u = Of(Random, 2, 3, 4), v = u + 1; int a = g * u, b = g * v;
            Questions.Add(Typed("Highest common factor", 2, 2, $"Determine the HCF of {a} and {b}.", Num(g), new[] { $"`{a} = {Primes(a)}` and `{b} = {Primes(b)}`", $"HCF `= {g}`" }, hint("This is the longest piece that cuts both lengths."), S("lcm", (g * u * v).ToString(), "That is the LCM. A factor is never larger than the number."), S("only-a-common-factor", g % 2 == 0 ? (g / 2).ToString() : "1", "That is a common factor, but not the highest one.")));
            int h = From(Random, 2, 6), x = h * u, y = h * v;
            Questions.Add(Typed("Lowest common multiple", 2, 2, $"Determine the LCM of {x} and {y}.", Num(h * u * v), new[] { $"Multiples of {y}: `{Row(y, 2 * y, 3 * y)} ; ...`", $"The first one that {x} divides is {h * u * v}" }, hint("This is the first height at which the two towers are equal."), S("product", h == 1 ? "0" : (x * y).ToString(), "That is a common multiple, but not the lowest one."), S("hcf", h.ToString(), "That is the HCF. A multiple is never smaller than the number.")));
            var (t1, t2) = Of(Random, (12, 18), (15, 20), (20, 30), (10, 25), (12, 20), (15, 25)); int meet = t1 * t2 / (int)Exact.Gcd(t1, t2);
            Questions.Add(Typed("LCM in a story", 3, 3, $"A taxi to town leaves every {t1} minutes, and a taxi to the hospital leaves every {t2} minutes. They leave together at 06:00. After how many minutes do they leave together again?", Num(meet, "minutes"), new[] { $"Town: `{Row(Enumerable.Range(1, meet / t1).Select(k => (double)k * t1))}`", $"Hospital: `{Row(Enumerable.Range(1, meet / t2).Select(k => (double)k * t2))}`", $"The first time in both lists is {meet} minutes" }, hint("Write down the times at which each taxi leaves. Do you build up or cut up?"), S("hcf", Exact.Gcd(t1, t2).ToString(), $"After {Exact.Gcd(t1, t2)} minutes no taxi has left yet. You found the HCF."), S("added", (t1 + t2).ToString(), $"Does the first taxi leave after {t1 + t2} minutes?")));
            Questions.Add(Pick("Commutative property", 1, 1, "Which statement is false?", "`5 - 3 = 2` and `3 - 5 = -2`. You may change the order when you add or multiply, and not when you subtract.", hint("Try each statement with small numbers."), "`a - b = b - a`", ("`a + b = b + a`", "`5 + 3` and `3 + 5` are both 8."), ("`a * b = b * a`", "`5 * 3` and `3 * 5` are both 15."), ("`a(b + c) = ab + ac`", "`2(3 + 4) = 14` and `2 * 3 + 2 * 4 = 14`.")));
        }
    }
}
