using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A chain of messages about saving water. In round n the message goes to T_n = ar^(n - 1) new people. They stand in rings around the girl who
    /// started it, and every person gets the same area on the ground, so a ring is as large as its round and the whole disc is S_n. The first
    /// rounds show each person. For many rounds only the rings are drawn.
    /// </summary>
    public class WaterChain : MathsProblem
    {
        const string LightA = "BFDBFE", LightB = "93C5FD", Blue = "2563EB", Orange = "F59E0B", Grey = "CBD5E1"; const double Edge = 6.2; const int Most = 170;
        // a and r, the round in the problem, and the largest number of rounds in 1.4. The first term is a power of the same prime as r.
        static readonly (int a, int r, int prime, int given, int top)[] Plans = { (4, 2, 2, 6, 13), (8, 2, 2, 6, 13), (16, 2, 2, 4, 12), (16, 2, 2, 6, 12), (9, 3, 3, 4, 9), (2, 4, 2, 4, 9), (8, 4, 2, 4, 8) };
        int a, r, prime, given, all, low, high, asked, known, bas, x;     // rounds: given, all of 1.4, from low to high in 1.5, asked in 1.3 (the power known of the prime, and x of the base)
        LabSlider n, guess; readonly Shape[] floors = new Shape[5], people = new Shape[2]; Shape links; Prop girl; readonly Sign[] names = new Sign[3]; Question ratio, general, last;
        double seen = 2; int mode, shown, from, to; string line, built = "";         // mode: 0 the people, 1 rings with the rounds from..to in blue, 2 the first rounds and all the others, 3 one round next to all the rounds before it

        public override string Id => "exam-patterns-savings-chain";
        public override string Title => "The water-saving chain";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "A message about saving water goes from phone to phone, and every round reaches more people. Work with a geometric sequence and with the sum of its terms.";
        public override string[] Problem => new[]
        {
            $"There is little water left in the dams near East London. Nosipho starts a chain of messages about how to save water. In round 1, she sends the message to {a} people.",
            "In each next round, everyone who got the message in the round before sends it to `r` new people. Nobody gets the message twice.",
            $"In round {given}, the message goes to {Num(T(given))} people. The numbers of people in the rounds form a geometric sequence. `T_n` is the number of people who get the message in round `n`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 2.2", "NSC May/June 2024 P1, question 2.2", "NSC November 2023 P1, question 3.1", "NSC November 2022 P1, question 2.1" };
        public override string Model => "In a real chain, some people don't send the message on, and others get it twice. So a real chain grows more slowly, and it stops.";
        public override string[] DataSheet => new[] { "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`" };

        long T(int i) => a * Pow(r, i - 1); long S(int i) => a * (Pow(r, i) - 1) / (r - 1); static long Pow(long b, int e) { long v = 1; while (e-- > 0) v *= b; return v; }
        int Ratio => ratio.Closed ? r : (int)guess.Value; long Count(int i) => a * Pow(Ratio, i - 1); long Sum(int i) => a * (Pow(Ratio, i) - 1) / (Ratio - 1);
        /// <summary>How many rounds can show every person. The round in the problem stays hidden while r is not known.</summary>
        int Few { get { int i = 2; while (Sum(i + 1) <= Most && (ratio.Closed || i + 1 < given)) i++; return i; } }

        protected override void Build()
        {
            int top; (a, r, prime, given, top) = Plans[Random.Next(Plans.Length)]; all = top - Random.Next(r == 2 ? 3 : 2); do { high = all - 1 - Random.Next(2); low = high - 2 - Random.Next(3); } while (low < 3 || low == given || high - low + 1 == low);
            int first = 0, step = r == 4 ? 2 : 1; while (Pow(prime, first) < a) first++; int[] powers = r == 4 ? new[] { 1, 3 } : new[] { 2, 3 }; int j;
            do { asked = 7 + Random.Next(6); known = first + step * (asked - 1); j = powers[Random.Next(2)]; } while (known % j != 0 || known / j == asked - 1 || asked == given); bas = (int)Pow(prime, j); x = known / j;

            Scene.Room = "PatternsExamTown"; for (int i = 0; i < 5; i++) floors[i] = Scene.Shape(new[] { LightA, LightB, Blue, Orange, Grey }[i]); people[0] = Scene.Shape("1E3A8A"); people[1] = Scene.Shape("9A3412"); links = Scene.Shape("475569"); girl = Scene.Add("AlgebraGirl");
            for (int i = 0; i < 3; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 13; }
            guess = Slider("r", "Try a value of `r`", 2, 5, 1, 5, "", () => { Rest(); n.Value = Math.Min(n.Value, Few); seen = n.Value; }); guess.Visible = () => !ratio.Closed;
            n = Slider("n", "Rounds, `n`", 1, 2, 1, 2, "", Rest);
            Button("next", "Send the next round", () => { if (mode > 0) seen = n.Value; Rest(); n.Value++; }, true).Enabled = () => n.Value < n.Max; Ask();
            Read("Round", () => mode == 0 ? $"`n = {n.Value}`" : "–"); Read("New people in it", () => mode == 0 ? Num(Count((int)n.Value)) : "–"); Read("All the rounds", () => mode == 0 ? Num(Sum((int)n.Value)) : "–");
            Formula = () => { int i = (int)n.Value; return line ?? (i == 1 ? $"`T_1 = {a}`" : $"`T_{i} = {Num(Count(i - 1))} * {Ink(InkChange, Ratio)} = {Ink(InkSum, Count(i))}`"); };
            Message = "You don't know `r` yet. Try some values, and send the message round by round. How do the numbers grow?";
        }
        void Rest() { mode = 0; line = null; }

        // ---- the disc: s rounds fill it, and s need not be whole while the disc grows
        double Area(double s, double q) => a * (0.35 + (Math.Pow(q, s) - 1) / (q - 1));
        protected override void Pose(double dt)
        {
            n.Max = last.Closed ? all : Few; if (n.Value > n.Max) n.Value = n.Max; if (dt <= 0 || mode > 0) seen = n.Value; else seen += Math.Max(-3 * dt, Math.Min(dt / 1.1, n.Value - seen)); if (seen > n.Max) seen = n.Max;
            double s = mode > 0 ? shown : seen, q = Ratio, whole = Area(s, q); double Out(double i) => i <= 0 ? Edge * Math.Sqrt(Area(0, q) / whole) : Edge * Math.Sqrt(Area(Math.Min(i, s), q) / whole);
            int rounds = (int)Math.Ceiling(s - 1e-9); bool each = Sum(rounds) <= Most && mode != 2; double size = Edge * Math.Sqrt(Math.PI / whole);
            string key = FormattableString.Invariant($"{mode} {s:0.000} {q} {from} {to}"); if (key != built) { built = key; Lay(rounds, s, Out, each, size); }
            girl.Visible = each; girl.Scale = 1.9 * size; girl.Turn = new V3(0, 90, 0); Frame(Scene, new V3(0, 0.2, 0), 13, 10.7, 0, 54, 70, 64); Scene.LowPitch = 12; Scene.HighPitch = 88;

            double px = Scene.Pixel; bool phone = Scene.ScreenWide < 480; void Tag(int i, bool on, string text, double at, string colour = "0F172A") { var t = names[i]; t.Visible = on; t.Text = text; t.Colour = colour; t.At = new V3(0, 0.25, -at); }
            double Middle(int i) => (Out(i - 1) + Out(i)) / 2; double free = 24 * px;
            if (mode == 0) for (int i = 0; i < 3; i++) { int j = (int)n.Value - i; bool on = j >= 1 && seen > n.Value - 0.02 && (i == 0 || Out(j) - Out(j - 1) > free); Tag(i, on, on ? phone ? $"{Num(Count(j))}" : $"round {j}: {Num(Count(j))}" : "", on ? Middle(j) : 0); }
            else if (mode == 1) { Tag(0, true, $"round {to}", Middle(to), Blue); Tag(1, from < to && Middle(to) - Middle(from) > free, $"round {from}", Middle(from), Blue); Tag(2, false, "", 0); }
            else if (mode == 2) { Tag(0, true, $"all together: {Num(S(shown))} people", (Out(to) + Edge) / 2 + 0.4, "9A3412"); Tag(1, true, $"the first {to} rounds", -Math.Max(Out(to), 0.3) - 14 * px, Blue); Tag(2, false, "", 0); }
            else { Tag(0, true, $"`T_{shown} = {Num(T(shown))}`", Middle(shown), "9A3412"); Tag(1, true, $"`S_{shown - 1} = {Num(S(shown - 1))}`", -Out(shown - 1) * 0.6, Blue); Tag(2, false, "", 0); }
        }
        void Lay(int rounds, double s, Func<double, double> edge, bool each, double size)
        {
            var rings = Enumerable.Range(0, 5).Select(_ => new List<(double, double)>()).ToArray();
            if (mode == 2) { rings[2].Add((0, edge(to))); if (!plain) rings[3].Add((edge(to), Edge)); else for (int i = to + 1; i <= rounds; i++) rings[3].Add((edge(i - 1) + (i > to + 1 ? 0.04 : 0), edge(i))); }
            else for (int i = 1; i <= rounds; i++) rings[mode == 3 ? i == rounds ? 3 : 2 : mode == 1 && i >= from && i <= to ? 2 : mode == 1 ? 4 : i % 2].Add((edge(i - 1) + (mode > 0 ? 0.04 : 0), edge(i)));
            if (mode != 2) rings[4].Add((0, edge(0))); for (int i = 0; i < 5; i++) Rings(floors[i], rings[i]);
            foreach (var p in people) p.Visible = each; links.Visible = each; if (!each) return;

            // Everyone stands in the part of the ring that belongs to the person who sent the message.
            int q = Ratio; V3 Place(int i, int k) { if (i == 0) return new V3(0, 0, 0); double inner = edge(i - 1), wide = edge(i) - inner, at = 2 * Math.PI * (k + 0.5) / Count(i) + 0.5, d = inner + wide * (k % q + 0.75) / (q + 0.5); return new V3(d * Math.Sin(at), 0, d * Math.Cos(at)); }
            var crowd = new[] { new PatternsMesh(), new PatternsMesh() }; var ways = new List<(V3, V3)>();
            for (int i = 1; i <= rounds; i++)
            {
                double part = Math.Min(1, s - i + 1), high = 0.52 * size * Smooth(part);
                for (int k = 0; k < Count(i); k++) { V3 me = Place(i, k), sender = Place(i - 1, k / q); crowd[i % 2].Pawn(me, high); ways.Add((sender + V3.Up * 0.05, sender + (me - sender) * Math.Min(1, 1.4 * part) + V3.Up * 0.05)); }
            }
            for (int i = 0; i < 2; i++) crowd[i].Into(people[i]); links.Strips(ways, 0.045 * Math.Min(1, size), V3.Up);
        }
        bool plain;                                             // the rings of 1.4 may be counted
        static void Rings(Shape to, List<(double inner, double outer)> rings)
        {
            const int Sides = 96; var points = new List<V3>(); var triangles = new List<int>();
            foreach (var (inner, outer) in rings)
            {
                int b = points.Count; for (int i = 0; i <= Sides; i++) { double w = 2 * Math.PI * i / Sides; points.Add(new V3(inner * Math.Sin(w), 0.03, inner * Math.Cos(w))); points.Add(new V3(outer * Math.Sin(w), 0.03, outer * Math.Cos(w))); }
                for (int i = 0; i < Sides; i++) { int k = b + 2 * i; triangles.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); }
            }
            to.Set(points, triangles);
        }

        /// <summary>The people of the first rounds. The number of rounds is as many as fit, or fewer.</summary>
        Action Crowd(string say, int rounds, string formula = null) => () => { Rest(); n.Max = Few; n.Value = Math.Min(Few, rounds); seen = Math.Max(1, n.Value - 1); line = formula; Message = say; };
        Action View(string say, int view, int rounds, int first, int end, string formula, bool count = false) => () => { mode = view; shown = rounds; from = first; to = end; line = formula; plain = count; built = ""; Message = say; };

        void Ask()
        {
            var also = new[] { a, r, bas }.Where(v => v != prime).Distinct().OrderBy(v => v).ToArray(); string rule = $"{a} * {r}^(n-1)"; int other = low > 5 ? low - 1 : low + 1; long some = S(high) - S(low - 1);
            Questions.Add(ratio = new Question
            {
                Number = "1.1", Concept = "The common ratio from two terms", Marks = 2, Level = 2, Ask = "Calculate the value of `r`, the number of new people to whom each person sends the message.", Reply = Whole(r, "r = …"),
                Slips = { new Slip { Code = "no-root", Typed = () => Pow(r, given - 1).ToString(), Help = $"That is `r^{given - 1}`. What is `r`?" }, new Slip { Code = "arithmetic", Typed = () => new Fraction(T(given) - a, given - 1).ToString(), Help = "You worked with a difference. In this sequence you multiply by the same number each time." } },
                Working = () => new[] { $"`T_{given} = {a}r^{given - 1} = {Num(T(given))}`", $"`r^{given - 1} = {Num(Pow(r, given - 1))} = {r}^{given - 1}`, so `r = {r}`" },
                Show = Crowd($"Here `r` has the value that you chose. How many times do you multiply {a} by `r` to get from round 1 to round {given}?", 3), Prove = Crowd($"Each person sends the message to {r} new people. So every round has {r} times as many people as the round before.", 9)
            });
            Questions.Add(general = new Question
            {
                Number = "1.2", Concept = "General term of a geometric sequence", Marks = 1, Level = 1, Ask = "Write down the general term, `T_n`, of the sequence.", Reply = InN($"T_n = {rule}"),
                Follow = () => AlgebraExamParts.After(ratio, typed => { double v = Expr.Read(typed.Split('=').Last()).Value; return Expr.Real(v) && v > 1 && v < 1000 && v == Math.Round(v) ? InN($"T_n = {a} * {v}^(n-1)") : null; }),
                Slips = { new Slip { Code = "n-not-n-minus-1", Typed = () => $"{a} * {r}^n", Help = $"Test your formula with `n = 1`. Does it give {a}?" }, new Slip { Code = "arithmetic", Typed = () => $"{a} + (n-1)({r})", Help = "That is the general term of an arithmetic sequence. Here you multiply each time." }, new Slip { Code = "multiplied-bases", Typed = () => $"{a * r}^(n-1)", Help = $"The power belongs to the {r} only. You can't multiply {a} by it first." } },
                Working = () => new[] { $"`a = {a}` and `r = {r}`, so `T_n = {rule}`" },
                Show = Crowd($"Round 1 has {a} people. In round 2 you have multiplied by `r` once, and in round 3 twice. How many times is it in round `n`?", 3)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "A term as a power", Marks = 2, Level = 2, Ask = $"The number of people in round {asked} can be written as `T_{asked} = {bas}^x`. Determine the value of `x` without a calculator.", Reply = Whole(x, "x = …"),
                Follow = () => AlgebraExamParts.After(general, typed => { double v = Expr.Read(typed.Split('=').Last()).At(_ => asked), e = Math.Log(v) / Math.Log(bas); if (!Expr.Real(e) || e <= 0 || e > 60) return null; for (int d = 1; d <= 3; d++) if (Math.Abs(e * d - Math.Round(e * d)) < 1e-9) return Whole(() => new Fraction((long)Math.Round(e * d), d).ToString(), "x = …"); return null; }),
                Working = () => new[] { $"`T_{asked} = {a} * {r}^{asked - 1} = {Two(prime, a)}{(r == prime ? $" * {prime}^{asked - 1}" : $" * ({prime}^2)^{asked - 1}")} = {prime}^{known}`", bas == prime ? $"So `x = {x}`." : $"`{prime}^{known} = ({Two(prime, bas)})^{x} = {bas}^{x}`, so `x = {x}`" },
                Show = Crowd($"{(also.Length == 1 ? $"The number {also[0]} is a power" : $"The numbers {string.Join(" and ", also)} are powers")} of {prime}. First write round {asked} as one power of {prime}.", 9)
            });
            if (bas != prime) Questions[2].Slips.Add(new Slip { Code = "power-of-the-prime", Typed = () => known.ToString(), Help = $"That is the power of {prime}. The question asks for a power of {bas}." });
            Questions[2].Slips.Add(new Slip { Code = "first-term-left-out", Typed = () => new Fraction((r == 4 ? 2 : 1) * (asked - 1), (int)Math.Round(Math.Log(bas) / Math.Log(prime))).ToString(), Help = $"Did you leave out the first term, {a}? It is a power of {prime} too." });
            long times = S(all) * (r - 1) / a;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "How many more terms give a sum", Marks = 4, Level = 3, Ask = $"Nosipho looks at the chain after round {given}. How many more rounds are needed so that the message has gone to {Num(S(all))} people in all the rounds together?", Reply = Whole(all - given, "the number of rounds"),
                Slips = { new Slip { Code = "all-the-rounds", Typed = () => all.ToString(), Help = $"That is the number of all the rounds. {given} of them are already done." }, new Slip { Code = "counted-the-old-round", Typed = () => (all - given + 1).ToString(), Help = $"Round {given} is already done. The first new round is round {given + 1}." } },
                Working = () => new[] { $"`S_n = ({a}({r}^n - 1))/({r} - 1) = {Num(S(all))}`", $"`{r}^n - 1 = {Num(times)}`, so `{r}^n = {Num(times + 1)}`", $"`{r}^n = {r}^{all}`, so `n = {all}`. You may use a logarithm: `n = log_{r} {Num(times + 1)}`", $"`{all} - {given} = {all - given}` more rounds" },
                Show = View($"The whole disc is {Num(S(all))} people. The blue part in the middle is the first {given} rounds. How many rounds fill the whole disc, and how many of them are done?", 2, all, 1, given, $"`S_n = {Num(S(all))}`"), Prove = View($"Count the orange rings: {all - given} more rounds. After round {all}, the message has gone to {Num(S(all))} people.", 2, all, 1, given, $"`S_{all} = {Ink(InkSum, Num(S(all)))}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "An unknown lower value", Marks = 5, Level = 3, Ask = $"In the rounds from round `k` to round {high}, the message goes to {Num(some)} people. So `sum_(n=k)^({high}) T_n = {Num(some)}`. Calculate the value of `k`.", Reply = Whole(low, "k = …"),
                Slips = { new Slip { Code = "last-round-outside", Typed = () => (low - 1).ToString(), Help = "That is the last round that you left out. Which round is the first one in the sum?" }, new Slip { Code = "number-of-rounds", Typed = () => (high - low + 1).ToString(), Help = "That is how many rounds are in the sum. The question asks for the number of the first one." } },
                Working = () => new[] { $"`S_{high} = ({a}({r}^{high} - 1))/({r} - 1) = {Num(S(high))}`", $"Before round `k`: `S_(k-1) = {Num(S(high))} - {Num(some)} = {Num(S(low - 1))}`", $"`({a}({r}^(k-1) - 1))/({r} - 1) = {Num(S(low - 1))}`", $"`{r}^(k-1) = {Num(Pow(r, low - 1))} = {r}^{low - 1}`", $"`k - 1 = {low - 1}`, so `k = {low}`", $"Or: the first term is `{a} * {r}^(k-1)`, and there are `{high + 1} - k` terms: `({a} * {r}^(k-1)({r}^({high + 1}-k) - 1))/({r} - 1) = {Num(some)}`" },
                Show = View($"This is only an example, with `k = {other}`. The blue rings are the rounds in the sum. You can find the whole disc, and you know the blue part. What is the grey part in the middle?", 1, high, other, high, $"`sum_(n=k)^({high}) T_n = {Num(some)}`"), Prove = View($"With `k = {low}`, the blue rings are {Num(some)} people. The grey part is the first {low - 1} rounds: {Num(S(low - 1))} people.", 1, high, low, high, $"`S_{high} - S_{low - 1} = {Num(S(high))} - {Num(S(low - 1))} = {Ink(InkSum, Num(some))}`")
            });
            string before = r == 2 ? "S_n" : $"{r - 1}S_n"; int small = Math.Min(4, S(4) <= Most ? 4 : 3);
            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "A new term and the sum before it", Marks = 3, Level = 4, Ask = $"Nosipho says: \"Every new round goes to more people than all the rounds before it together.\" Prove more than that: show that `T_(n+1) = {before} + {a}`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps
                {
                    Lines = r == 2 ? new[] { $"`S_n = ({a}(2^n - 1))/(2 - 1)`", $"`S_n = {a} * 2^n - {a}`", $"`{a} * 2^n = S_n + {a}`", $"`T_(n+1) = {a} * 2^n`, so `T_(n+1) = S_n + {a}`" } : new[] { $"`S_n = ({a}({r}^n - 1))/({r} - 1)`", $"`{r - 1}S_n = {a} * {r}^n - {a}`", $"`{a} * {r}^n = {r - 1}S_n + {a}`", $"`T_(n+1) = {a} * {r}^n`, so `T_(n+1) = {r - 1}S_n + {a}`" },
                    Extra = new[] { $"`T_(n+1) = {a} * {r}^(n+1)`" }
                },
                Why = $"Put `n + 1` into the general term: `{a} * {r}^(n+1-1) = {a} * {r}^n`. Test it with `n = 1`: `T_2 = {T(2)}` and `{(r == 2 ? "" : $"{r - 1} * ")}{S(1)} + {a} = {(r - 1) * S(1) + a}`. So Nosipho is right: a new round is always larger than all the rounds before it together.",
                Show = View($"The orange ring is round {small}. The blue part is all the rounds before it. Compare the two numbers. Then begin with the formula for `S_n`.", 3, small, 1, small - 1, "`S_n = (a(r^n - 1))/(r - 1)`"), Prove = View($"The orange ring is always larger than the whole blue part. For these rounds: `{(r == 2 ? "" : $"{r - 1} * ")}{Num(S(small - 1))} + {a} = {Num(T(small))}`.", 3, small, 1, small - 1, $"`T_(n+1) = {before} + {a}`")
            });
        }
        /// <summary>A power of the prime as a power, such as 2^3 for 8.</summary>
        static string Two(int prime, int value) { int e = 0; while (Pow(prime, e) < value) e++; return e == 1 ? $"{prime}" : $"{prime}^{e}"; }
    }
}
