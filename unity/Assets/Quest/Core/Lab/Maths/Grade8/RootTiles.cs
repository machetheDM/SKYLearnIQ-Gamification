using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The square root of a number is the side of a square of that many tiles, and the cube root is the edge of a cube of that many blocks.</summary>
    public class RootTiles : Grade8Activity
    {
        (int n, bool cube)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider side; G8Shape tiles, rest; Sign name, left;
        public override string Id => "g8-root-tiles";
        public override string Title => "Sides of squares and cubes";
        public override string Topic => Grade8Topic.Integers;
        public override string Aim => "Find square roots and cube roots by building, and see between which whole numbers other roots lie.";
        public override string[] Method => new[] { "Each task gives you a number of blocks.", "Choose the length of the side. Can you build a full square or a full cube?", "If blocks are left over for every whole number, build the largest square that you can.", "Record three tasks, and then answer the questions." };
        public override string Model => "Blocks can't be cut, so only whole sides can be built. The root of 50 is a number between 7 and 8 that never ends.";
        public override string[] DataSheet => new[] { "`sqrt(49) = 7`, because `7^2 = 49`", "`root(3 ; 125) = 5`, because `5^3 = 125`", "`root(3 ; -8) = -2`, because `(-2)^3 = -8`" };

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; int a = From(Random, 6, 11), b = Of(Random, 3, 4, 5), c = From(Random, 5, 10); while (c == a) c = From(Random, 5, 10); int extra = From(Random, 2, 2 * c - 1);
            tasks = new[] { (a * a, false), (b * b * b, true), (c * c + extra, false) }; tiles = new G8Shape(Scene, "3B82F6"); rest = new G8Shape(Scene, "F59E0B"); name = Scene.Label("", 0, 0, 0); left = Scene.Label("", 0, 0, 0); name.Pixels = left.Pixels = 15;
            side = Slider("side", "Length of the side", 1, 12, 1, 2); Button("next", "Next task", () => { at++; side.Set(2); Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Blocks", () => $"{Now.n}"); Read("Used", () => Fits ? $"{Used}" : "too few"); Read("Left over", () => Fits ? $"{Now.n - Used}" : "–");
            Formula = () => Now.cube ? $"`{Ink(InkAmber, side.Value)}^3 = {side.Value * side.Value * side.Value}`" : $"`{Ink(InkAmber, side.Value)}^2 = {side.Value * side.Value}`";
            Table.Columns = new[] { new Column("Blocks", "", 0), new Column("Shape"), new Column("Side", "", 0), new Column("Left over", "", 0) }; Table.Needed = 3; Say(); Ask();
        }
        (int n, bool cube) Now => tasks[at]; int Used => (int)(Now.cube ? Math.Pow(side.Value, 3) : side.Value * side.Value); bool Fits => Used <= Now.n;
        int Best => Enumerable.Range(1, 12).Last(k => (Now.cube ? k * k * k : k * k) <= Now.n);
        void Say() => Message = $"Task {at + 1}. " + (at == 2 ? $"Build the largest square that you can with {Now.n} tiles." : $"Use all {Now.n} {(Now.cube ? "blocks for one cube" : "tiles for one square")}. How long is the side?");
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (side.Value != Best) { Message = Fits ? "There is room for a larger one." : "There are not enough blocks for this side."; return null; } kept.Add(at); int k = Best;
            Message = (Now.n == Used ? Now.cube ? $"`root(3 ; {Now.n}) = {k}`, because `{k}^3 = {Now.n}`. " : $"`sqrt({Now.n}) = {k}`, because `{k}^2 = {Now.n}`. " : $"`{k}^2 = {k * k}` is too small and `{k + 1}^2 = {(k + 1) * (k + 1)}` is too large, so `sqrt({Now.n})` lies between {k} and {k + 1}. ") + (at < 2 ? "Go to the next task." : "Answer the questions."); return new Cell[] { Now.n, Now.cube ? "cube" : "square", side.Value, Now.n - Used };
        }
        protected override void Tick(double dt)
        {
            int k = (int)side.Value, n = Now.n; double u = Now.cube ? 0.62 : 0.46; string key = $"{at} {k}"; double span = Now.cube ? 4.2 : 6;
            tiles.Shape.Colour = Fits ? Used == n ? "10B981" : "3B82F6" : "F1A7A7"; int layers = Now.cube ? k : 1, shown = Math.Min(Used, n);
            tiles.Draw(key, m => { double x0 = -k * u / 2 - 0.9, z0 = -k * u / 2; int i = 0; for (int y = 0; y < layers; y++) for (int z = 0; z < k; z++) for (int x = 0; x < k && i < n; x++, i++) { if (Now.cube && y < layers - 1 && x > 0 && x < k - 1 && z > 0) continue; m.Box(new V3(x0 + x * u + 0.015, y * u, z0 + z * u + 0.015), new V3(x0 + (x + 1) * u - 0.015, (y + 1) * (Now.cube ? u : 0.16) - 0.015, z0 + (z + 1) * u - 0.015)); } return m; });
            rest.Draw(key, m => { for (int i = 0; i < n - shown; i++) { int col = i % 6, row = i / 6 % 10, up = i / 60; double w = 0.3; m.Box(new V3(3.0 + col * w, up * w, -1.5 + row * w), new V3(3.0 + col * w + w - 0.03, up * w + w * 0.9, -1.5 + row * w + w - 0.03)); } return m; });
            name.Text = Fits ? $"`{k}`" : "not enough"; name.At = new V3(-0.9, 0, -k * u / 2 - 16 * Scene.Pixel); left.Visible = n > shown; left.Text = $"{n - shown} left"; left.At = new V3(3.8, 0, -1.5 - 16 * Scene.Pixel);
            PatternsParts.Frame(Scene, new V3(0.4, Now.cube ? 0.7 : 0, 0), 9.2, Now.cube ? 4.4 : span * 0.8, Now.cube ? 24 : 0, Now.cube ? 30 : 56); Scene.LowPitch = 8; Scene.HighPitch = 90;
        }
        void Ask()
        {
            Action hint(string t) => () => Message = t; int a = From(Random, 7, 15), b = From(Random, 2, 6), c = Of(Random, 2, 3, 4, 5);
            Questions.Add(Typed("Square root", 1, 1, $"Calculate `sqrt({a * a})`.", Num(a), new[] { $"`{a}^2 = {a * a}`, so `sqrt({a * a}) = {a}`" }, hint("Which number times itself gives this?"), S("halved", Exact.Num(a * a / 2.0), "A square root is not half of the number. Which number times itself gives it?")));
            Questions.Add(Typed("Cube root of a negative number", 2, 2, $"Calculate `root(3 ; -{c * c * c})`.", Num(-c), new[] { $"`(-{c})^3 = (-{c})(-{c})(-{c}) = -{c * c * c}`", $"so `root(3 ; -{c * c * c}) = -{c}`" }, hint("A negative number times itself three times is negative."), S("sign", c.ToString(), $"`{c}^3` is `+{c * c * c}`."), S("divided", Exact.Num(Math.Round(-c * c * c / 3.0, 2)), "A cube root is not a third of the number.")));
            var (p, q, r) = Of(Random, (9, 16, 5), (36, 64, 10), (25, 144, 13), (64, 225, 17), (81, 144, 15)); int sp = (int)Math.Sqrt(p), sq = (int)Math.Sqrt(q);
            Questions.Add(Typed("Root of a sum", 2, 3, $"Calculate `sqrt({p} + {q})`.", Num(r), new[] { $"`{p} + {q} = {r * r}`", $"`sqrt({r * r}) = {r}`" }, hint("The line of the root works like a bracket."), S("root-of-each", (sp + sq).ToString(), $"You took the root of each number. Add first: a square of {p} tiles and a square of {q} tiles don't make one square with side {sp + sq}.")));
            int m = From(Random, 4, 11), n = m * m + From(Random, 1, 2 * m);
            Questions.Add(Pick("Between two whole numbers", 2, 2, $"Between which two whole numbers does `sqrt({n})` lie?", $"`{m}^2 = {m * m}` and `{m + 1}^2 = {(m + 1) * (m + 1)}`, and {n} lies between them.", hint("Which squares are just below and just above this number?"), $"{m} and {m + 1}", ($"{m - 1} and {m}", $"`{m}^2 = {m * m}`. Is that too large or too small?"), ($"{m + 1} and {m + 2}", $"`{m + 1}^2 = {(m + 1) * (m + 1)}`. Is that too large or too small?"), ($"{n / 2 - 1} and {n / 2}", "A square root is not half of the number.")));
            int k2 = From(Random, 2, 5), v = a - 2 * b + k2 * k2;
            Questions.Add(Typed("Roots and powers together", 3, 2, $"Calculate `sqrt({a * a}) - 2 * root(3 ; {b * b * b}) + (-{k2})^2`.", Num(v), new[] { $"`= {a} - 2 * {b} + {k2 * k2}`", $"`= {a} - {2 * b} + {k2 * k2}`", $"`= {v}`" }, hint("Roots and powers first, then multiply, then add and subtract."), S("square-of-negative", (a - 2 * b - k2 * k2).ToString(), $"`(-{k2})^2 = (-{k2})(-{k2})`, and that is positive."), S("left-to-right", ((a - 2) * b + k2 * k2).ToString(), "Multiply before you subtract.")));
        }
    }
}
