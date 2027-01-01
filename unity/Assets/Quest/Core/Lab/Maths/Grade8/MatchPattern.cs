using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Patterns that grow by the same number of matchsticks each time. The learner finds the rule from the picture: what is added, and what was there before the first step.</summary>
    public class MatchPattern : Grade8Activity
    {
        class Kind8 { public string Name; public int Add, Start; public Func<int, IEnumerable<((double, double), (double, double))>> Sticks; }
        static IEnumerable<((double, double), (double, double))> Part(int from, int to, Func<int, ((double, double), (double, double))[]> part) { for (int i = from; i <= to; i++) foreach (var s in part(i)) yield return s; }
        // Part 0 is what stands there before stage 1. Part k is what stage k adds.
        static readonly Kind8[] Kinds =
        {
            new Kind8 { Name = "squares", Add = 3, Start = 1, Sticks = k => Part(k, k, i => i == 0 ? new[] { ((0.0, 0.0), (0.0, 1.0)) } : new[] { ((i - 1.0, 0.0), ((double)i, 0.0)), ((i - 1.0, 1.0), ((double)i, 1.0)), (((double)i, 0.0), ((double)i, 1.0)) }) },
            new Kind8 { Name = "triangles", Add = 2, Start = 1, Sticks = k => { (double, double) P(int j) => (j * 0.5, j % 2 == 0 ? 0 : 0.87); return Part(k, k, i => i == 0 ? new[] { (P(0), P(1)) } : new[] { (P(i - 1), P(i + 1)), (P(i), P(i + 1)) }); } },
            new Kind8 { Name = "houses", Add = 5, Start = 1, Sticks = k => Part(k, k, i => i == 0 ? new[] { ((0.0, 0.0), (0.0, 1.0)) } : new[] { ((i - 1.0, 0.0), ((double)i, 0.0)), ((i - 1.0, 1.0), ((double)i, 1.0)), (((double)i, 0.0), ((double)i, 1.0)), ((i - 1.0, 1.0), (i - 0.5, 1.75)), (((double)i, 1.0), (i - 0.5, 1.75)) }) },
            new Kind8 { Name = "windows", Add = 5, Start = 2, Sticks = k => Part(k, k, i => i == 0 ? new[] { ((0.0, 0.0), (0.0, 1.0)), ((0.0, 1.0), (0.0, 2.0)) } : new[] { ((i - 1.0, 0.0), ((double)i, 0.0)), ((i - 1.0, 1.0), ((double)i, 1.0)), ((i - 1.0, 2.0), ((double)i, 2.0)), (((double)i, 0.0), ((double)i, 1.0)), (((double)i, 1.0), ((double)i, 2.0)) }) },
            new Kind8 { Name = "stars on a line", Add = 4, Start = 1, Sticks = k => Part(k, k, i => i == 0 ? new[] { ((0.0, 0.5), (0.5, 0.5)) } : new[] { ((i - 0.5, 0.5), (i + 0.5, 0.5)), ((i - 0.5, 0.0), (i - 0.5, 0.5)), ((i - 0.5, 0.5), (i - 0.5, 1.0)), ((i - 0.25, 0.1), (i + 0.05, 0.4)) }) }
        };
        Kind8[] rounds; int at; bool tested; readonly HashSet<int> kept = new HashSet<int>(); LabSlider stage, m, c; Shape first, older, newest; string key = "";

        public override string Id => "g8-match-pattern";
        public override string Title => "The matchstick rule";
        public override string Topic => Grade8Topic.Patterns;
        public override string Aim => "Find the rule of a pattern that grows by the same number each time, and use it for a stage that you can't build.";
        public override string[] Method => new[] { "Move through the stages. The orange sticks are new in this stage.", "How many sticks are new each time? What stood there before the first step? That stick is blue.", "Set your rule: a number times `n`, plus another number. Then test it on stages 1 to 5.", "Find the rules of three patterns, and answer the questions." };
        public override string Model => "Every stick is used once. A stick between two shapes belongs to both of them.";
        public override string[] DataSheet => new[] { "`n` is the number of the stage, and `T_n` is the number of sticks in stage `n`.", "If the same number `d` is added each time, the rule is `T_n = d * n + c`." };

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; rounds = new[] { Kinds[Random.Next(2)], Kinds[2 + Random.Next(2)], Kinds[4] }.OrderBy(_ => Random.Next()).ToArray(); first = Scene.Shape("2563EB"); older = Scene.Shape("7C4A1E"); newest = Scene.Shape("EA7A0C");
            stage = Slider("n", "Stage `n`", 1, 5, 1, 1); m = Slider("m", "My rule: `n` times", 1, 8, 1, 1, "", () => tested = false); c = Slider("c", "My rule: plus", 0, 8, 1, 0, "", () => tested = false);
            Button("test", "Test my rule", Test, true).Visible = () => !tested; Button("next", "Next pattern", () => { at++; stage.Set(1); m.Set(1); c.Set(0); tested = false; Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Sticks in this stage", () => $"{Count((int)stage.Value)}"); Read("My rule gives", () => $"{m.Value * stage.Value + c.Value}");
            Formula = () => $"`T_{stage.Value} = {Ink(InkAmber, m.Value)} * {stage.Value} + {Ink(InkBlue, c.Value)} = {m.Value * stage.Value + c.Value}`";
            Table.Columns = new[] { new Column("Pattern"), new Column("Stage 1", "", 0), new Column("New each time", "", 0), new Column("My rule") }; Table.Needed = 3; Say(); Ask();
        }
        Kind8 Now => rounds[at]; int Count(int n) => Now.Add * n + Now.Start; bool Right => m.Value == Now.Add && c.Value == Now.Start;
        void Say() => Message = $"Pattern {at + 1}: {Now.Name}. Move the slider through the stages and count the sticks. What is the rule?";
        void Test()
        {
            tested = true; if (Right) { Message = $"Your rule is right for every stage. Stage 100 would need {Count(100)} sticks. Record it."; return; }
            int n = Enumerable.Range(1, 5).First(k => m.Value * k + c.Value != Count(k)); Message = $"For stage {n} your rule gives {m.Value * n + c.Value}, but there are {Count(n)} sticks. " + (m.Value == 1 && c.Value == Now.Add ? $"You add {Now.Add} each time, so each stage has {Now.Add} more. That is {Now.Add} times `n`." : m.Value == Now.Add ? "The first number is right. Which sticks stood there before stage 1?" : "How many sticks are new in each stage?");
        }
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this pattern. Go to the next one."; return null; } if (!Right || !tested) { Message = "Test a rule that is right for every stage first."; return null; }
            kept.Add(at); Message = at < 2 ? "Recorded. Go to the next pattern." : "Three rules are found. Answer the questions."; return new Cell[] { Now.Name, Count(1), Now.Add, $"`{Exact.Poly("n", Now.Add, Now.Start)}`" };
        }
        protected override void Tick(double dt)
        {
            int n = (int)stage.Value; string now = $"{at} {n}";
            if (now != key)
            {
                key = now; var all = Enumerable.Range(0, n + 1).SelectMany(k => Now.Sticks(k)).SelectMany(s => new[] { s.Item1, s.Item2 }).ToArray(); double x = all.Max(p => p.Item1) / 2, y = all.Max(p => p.Item2) / 2;
                void Lay(Shape s, int from, int to) => s.Tubes(Enumerable.Range(from, Math.Max(0, to - from + 1)).SelectMany(k => Now.Sticks(k)).Select(p => { V3 a = new V3(p.Item1.Item1 - x, 0.08, p.Item1.Item2 - y), b = new V3(p.Item2.Item1 - x, 0.08, p.Item2.Item2 - y), d = (b - a) * 0.05; return (IList<V3>)new[] { a + d, b - d }; }), 0.055, 6);
                Lay(first, 0, 0); Lay(older, 1, n - 1); Lay(newest, n, n);
            }
            PatternsParts.Frame(Scene, new V3(0, 0, 0), 5.8, 2.6, 0, 60); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        Action See(int n, string say) => () => { stage.Set(n); Message = say; };
        void Ask()
        {
            int d = From(Random, 3, 9), a = From(Random, -6, 12); if (a == d) a++; int T(int n) => a + d * (n - 1);
            Questions.Add(Typed("Next terms", 2, 1, $"Write down the next two terms: `{Row(T(1), T(2), T(3), T(4))}`", Nums(T(5), T(6)), new[] { $"`{d}` is added each time", $"`{T(4)} + {d} = {T(5)}` and `{T(5)} + {d} = {T(6)}`" }, () => Message = "How much is added each time?", S("one-too-far", Row(T(6), T(7)), "You left out a term."), S("first-difference-wrong", Row(T(4) + d - 1, T(4) + 2 * d - 2), "Check the difference between two terms.")));
            Questions.Add(Typed("The general term", 3, 2, $"Determine the rule for `T_n` of the pattern `{Row(T(1), T(2), T(3), T(4))}`. Write it in the form `T_n = ...`", In("n", Exact.Poly("n", d, a - d)), new[] { $"The difference is {d}, so the rule starts with `{d}n`", $"`{d} * 1 = {d}`, and the first term is `{a}`, so add `{a - d}`", $"`T_n = {Exact.Poly("n", d, a - d)}`" }, See(1, "The blue stick is what is left when you take away one step from stage 1."),
                S("plus-the-difference", Exact.Poly("n", 1, d), $"`n + {d}` adds {d} only once. The difference must be multiplied by `n`."), S("plus-the-first-term", Exact.Poly("n", d, a), $"Test your rule with `n = 1`. It must give `{a}`.")));
            int n0 = From(Random, 15, 40), d2 = From(Random, 3, 8), c2 = From(Random, 1, 9);
            Questions.Add(Typed("Use the rule for a far term", 2, 2, $"The rule of a pattern is `T_n = {Exact.Poly("n", d2, c2)}`. Calculate `T_{n0}`.", Num(d2 * n0 + c2), new[] { $"`T_{n0} = {d2}({n0}) + {c2}`", $"`= {d2 * n0 + c2}`" }, () => Message = "Put the number of the term in the place of `n`.", S("added", (d2 + n0 + c2).ToString(), $"`{d2}n` means `{d2} * n`, and not `{d2} + n`."), S("digits", int.Parse($"{d2}{n0}") + c2 + "", $"`{d2}n` means `{d2} * n`. Don't write the digits next to each other.")));
            int n1 = From(Random, 12, 30);
            Questions.Add(Typed("Which term", 3, 3, $"Which term of the pattern `T_n = {Exact.Poly("n", d2, c2)}` is equal to {d2 * n1 + c2}?", Num(n1, "the number of the term"), new[] { $"`{Exact.Poly("n", d2, c2)} = {d2 * n1 + c2}`", $"`{d2}n = {d2 * n1}`", $"`n = {n1}`, so it is term {n1}" }, () => Message = "The value is known, and the number of the term is not.", S("used-as-n", (d2 * (d2 * n1 + c2) + c2).ToString(), $"{d2 * n1 + c2} is the value `T_n`, and not `n`."), S("did-not-subtract", Exact.Num(Math.Round((d2 * n1 + c2) / (double)d2, 2)), $"First take away {c2}, and then divide.")));
            int g = Of(Random, 2, 3, 4, 5), s0 = From(Random, 1, 4) * (Random.Next(2) == 0 ? 1 : -1); bool minus = g < 5 && Random.Next(2) == 0; int q = minus ? -g : g; int G(int k) => s0 * (int)Math.Pow(q, k);
            Questions.Add(Typed("A constant ratio", 2, 2, $"Write down the next term: `{Row(G(0), G(1), G(2), G(3))}`", Num(G(4)), new[] { $"Each term is the one before it times `{q}`", $"`{G(3)} * {Exact.Sub(q)} = {G(4)}`" }, () => Message = "Nothing is added here. By what do you multiply?", S("added", (G(3) + G(3) - G(2)).ToString(), "The difference is not the same each time. Divide a term by the one before it."), S("sign", (-G(4)).ToString(), "Check the sign.")));
        }
    }
}
