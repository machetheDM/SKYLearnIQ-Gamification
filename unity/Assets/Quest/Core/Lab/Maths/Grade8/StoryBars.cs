using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>From words to an equation. Each amount in a story is a bar made of the unknown and a known part, and together they must be as high as the total.</summary>
    public class StoryBars : Grade8Activity
    {
        class Story { public string Text, Right, What; public string[] Wrong, Names; public (int k, int plus)[] Bars; public int X, Sum; }
        Story[] stories; int at; bool agreed; readonly HashSet<int> kept = new HashSet<int>(); LabChoice pick; LabSlider x; G8Towers towers; Shape line; Sign total; string[][] shown;
        public override string Id => "g8-story-bars";
        public override string Title => "From a story to an equation";
        public override string Topic => Grade8Topic.Equations;
        public override string Aim => "Write a story as an equation: choose what `x` is, and then say everything else with `x`.";
        public override string[] Method => new[] { "Read the story. The smallest unknown number is `x`.", "Look at the bars. Blue parts are `x`, and yellow parts are numbers that the story gives.", "Choose the equation that says the same as the story.", "Then change `x` until the last bar is as high as the red line. Record three stories." };
        public override string Model => "The bars are only as exact as the slider. An equation gives the exact answer.";
        public override string[] DataSheet => new[] { "5 more than `x`: `x + 5`", "3 times `x`: `3x`", "Consecutive numbers: `x`, `x + 1`, `x + 2`", "Together or sum: add. Difference: subtract." };
        protected override void Build()
        {
            Scene.Room = "PatternsMarket"; int x1 = From(Random, 9, 16), d1 = From(Random, 2, 6), x2 = 10 * From(Random, 2, 5), k2 = From(Random, 2, 3), x3 = From(Random, 11, 24), x4 = From(Random, 5, 12), d4 = From(Random, 2, 6);
            var all = new[]
            {
                new Story { X = x1, Sum = 2 * x1 + d1, What = "Sipho's age", Names = new[] { "Sipho", "Thandi" }, Bars = new[] { (1, 0), (1, d1) }, Text = $"Thandi is {d1} years older than Sipho. Together they are {2 * x1 + d1} years old. Sipho is `x` years old.", Right = $"`x + (x + {d1}) = {2 * x1 + d1}`", Wrong = new[] { $"`x + {d1} = {2 * x1 + d1}`", $"`x + {d1}x = {2 * x1 + d1}`" } },
                new Story { X = x2, Sum = (k2 + 1) * x2, What = "Ayo's money", Names = new[] { "Ayo", "Ben" }, Bars = new[] { (1, 0), (k2, 0) }, Text = $"Ben has {(k2 == 2 ? "twice" : "three times")} as much money as Ayo. Together they have {R((k2 + 1) * x2)}. Ayo has `x` rand.", Right = $"`x + {k2}x = {(k2 + 1) * x2}`", Wrong = new[] { $"`x + {k2} = {(k2 + 1) * x2}`", $"`{k2}x = {(k2 + 1) * x2}`" } },
                new Story { X = x3, Sum = 3 * x3 + 3, What = "the smallest number", Names = new[] { "first", "second", "third" }, Bars = new[] { (1, 0), (1, 1), (1, 2) }, Text = $"The sum of three consecutive numbers is {3 * x3 + 3}. The smallest one is `x`.", Right = $"`x + (x + 1) + (x + 2) = {3 * x3 + 3}`", Wrong = new[] { $"`x + 2x + 3x = {3 * x3 + 3}`", $"`3x = {3 * x3 + 3}`" } },
                new Story { X = x4, Sum = 2 * x4 + 2 * (x4 + d4), What = "the width", Names = new[] { "2 widths", "2 lengths" }, Bars = new[] { (2, 0), (2, 2 * d4) }, Text = $"A flag is {d4} cm longer than it is wide. Its perimeter is {4 * x4 + 2 * d4} cm. The width is `x` cm.", Right = $"`2x + 2(x + {d4}) = {4 * x4 + 2 * d4}`", Wrong = new[] { $"`x + (x + {d4}) = {4 * x4 + 2 * d4}`", $"`2x + {d4} = {4 * x4 + 2 * d4}`" } }
            };
            stories = all.OrderBy(_ => Random.Next()).Take(3).ToArray(); shown = stories.Select(s => s.Wrong.Append(s.Right).OrderBy(_ => Random.Next()).ToArray()).ToArray(); towers = new G8Towers(Scene, 4, 1.7, -0.4); line = Scene.Shape(Red, 1, true); total = Scene.Label("", 0, 0, 0); total.Pixels = 14; total.Colour = Red;
            pick = Choice("pick", "Which equation tells the story?", shown[0]); pick.Visible = () => !agreed; Button("check", "Check my equation", Check, true).Visible = () => !agreed; x = Slider("x", "Value of `x`", 1, 60, 1, 1); x.Visible = () => agreed;
            Button("next", "Next story", () => { at++; agreed = false; pick.Options = shown[at]; pick.Index = 0; x.Set(1); Say(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("`x`", () => $"{x.Value}"); Read("Together", () => $"{Sum}"); Read("It must be", () => $"{Now.Sum}"); Formula = () => agreed ? Sum == Now.Sum ? Now.Right : "`" + Now.Right.Trim('`').Replace("=", "!=") + "`" : "?";
            Table.Columns = new[] { new Column("Equation"), new Column("Solution") }; Table.Needed = 3; Say(); Ask();
        }
        Story Now => stories[at]; int Sum => Now.Bars.Sum(b => b.k * (int)x.Value + b.plus); void Say() => Message = $"Story {at + 1}. {Now.Text}";
        void Check() { if (pick.Picked == Now.Right) { agreed = true; Message = $"That equation says the same as the story. Now change `x` until the last bar reaches the red line. {Now.Text}"; } else Message = $"Test it with a number. If `x` is 10, {string.Join(" and ", Now.Names.Select((n, i) => $"{n}: {Now.Bars[i].k * 10 + Now.Bars[i].plus}"))}. Does your equation add exactly these? {Now.Text}"; }
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (!agreed) { Message = "Choose the equation first, and check it."; return null; } if (Sum != Now.Sum) { Message = Sum < Now.Sum ? "Together it is still too little." : "Together it is too much."; return null; } kept.Add(at); Message = $"`x = {Now.X}`, and that is {Now.What}. " + (at < 2 ? "Go to the next story." : "Answer the questions."); return new Cell[] { Now.Right, $"`x = {Now.X}`" }; }
        protected override void Tick(double dt)
        {
            double u = 3.0 / Now.Sum; int n = Now.Bars.Length; foreach (var t in towers.All) { t.Parts.Clear(); t.Under = t.Above = ""; } void Add(G8Towers.Tower t, (int k, int plus) b) { for (int i = 0; i < b.k; i++) t.Parts.Add((Blue, x.Value * u)); t.Parts.Add((Amber, b.plus * u)); }
            for (int i = 0; i < n; i++) { Add(towers[i], Now.Bars[i]); towers[i].Under = Now.Names[i]; towers[i].Above = $"`{Exact.Poly("x", Now.Bars[i].k, Now.Bars[i].plus)}`"; } foreach (var b in Now.Bars) Add(towers[3], b); towers[3].Under = "together"; towers[3].Above = $"{Sum}"; towers.Draw();
            line.Strips(new[] { (new V3(towers[3].X - 0.9, 3, -1.0), new V3(towers[3].X + 0.9, 3, -1.0)) }, 3 * Scene.Pixel, new V3(0, 0, -1)); total.Text = $"{Now.Sum}"; total.At = new V3(towers[3].X + 0.9 + 16 * Scene.Pixel, 3, -1.0); double top = Math.Min(7, Math.Max(3.3, towers[3].High)); PatternsParts.Frame(Scene, new V3(0.15, top / 2, -0.4), 7.8, top + 0.9, 0, 8); Scene.LowPitch = 2;
        }
        void Ask()
        {
            Action hint(string h) => () => Message = h; Reply Eq(string e) { var q = Reply.Equation(e); q.Keys = new[] { "x", "+", "−", "=", "(", ")" }; return q; } Reply X(int v, string h) { var q = BalanceSteps.X(v); q.Hint = h; return q; }
            int a = From(Random, 2, 6), b = From(Random, 3, 12), n0 = From(Random, 4, 15); Questions.Add(Typed("Words to an equation", 2, 2, $"{b} more than {a} times a number is {a * n0 + b}. Write this as an equation. Use `x` for the number.", Eq($"{a}x + {b} = {a * n0 + b}"), new[] { $"{a} times the number: `{a}x`", $"{b} more: `{a}x + {b} = {a * n0 + b}`" }, hint("What happens to the number first?"), S("bracket", $"{a}(x + {b}) = {a * n0 + b}", $"Here {b} is added first. The story multiplies first."), S("swapped", $"{b}x + {a} = {a * n0 + b}", $"Read again: {a} *times* the number, and {b} *more*.".Replace("*", ""))));
            var first = Questions[0]; Questions.Add(Typed("Solve the equation of a story", 2, 2, "What is the number in question 1?", X(n0, "the number"), new[] { $"`{a}x = {a * n0}`", $"`x = {n0}`" }, hint($"Take {b} away, and then divide by {a}."), S("did-not-divide", (a * n0).ToString(), $"That is {a} times the number.")));
            int s0 = From(Random, 11, 30); int c = 3 * s0 + 3; Questions.Add(Typed("Consecutive numbers", 3, 3, $"The sum of three consecutive numbers is {c}. What is the largest of the three numbers?", X(s0 + 2, "the largest"), new[] { $"`x + (x + 1) + (x + 2) = {c}`", $"`3x + 3 = {c}`, so `x = {s0}`", $"The largest is `{s0} + 2 = {s0 + 2}`" }, hint("Call the smallest number `x`. What are the next two?"), S("the-smallest", s0.ToString(), "That is the smallest one. Read the question again."), S("the-middle", (s0 + 1).ToString(), "That is the middle one.")));
            int kid = From(Random, 6, 14), m = From(Random, 3, 4), dad = m * kid; Questions.Add(Typed("Ages", 3, 3, $"A mother is {m} times as old as her daughter. The mother is {dad - kid} years older than the daughter. How old is the daughter?", X(kid, "years"), new[] { $"Daughter: `x`. Mother: `{m}x`", $"`{m}x - x = {dad - kid}`", $"`{m - 1}x = {dad - kid}`, so `x = {kid}`" }, hint("Call the daughter's age `x`. Write the mother's age in two ways."), S("divided-by-the-times", Exact.Num(Math.Round((dad - kid) / (double)m, 2)), $"The difference is `{m}x - x`, and that is `{m - 1}x`."), S("the-mother", dad.ToString(), "That is the mother's age.")));
        }
    }
}
