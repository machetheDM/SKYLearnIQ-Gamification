using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// The members of a triathlon club put their bottles into three rings on a beach. The number x in the middle is not known. A part has
    /// a number: 1 for swimming, 2 for cycling and 4 for running, added together.
    /// </summary>
    public class VennTriathlon : MathsProblem
    {
        const string Lit = "FACC15"; const double X1 = 7.9, Z0 = -6.9, Z1 = 6.4; const int Most = 150;
        static readonly string[] Inks = { "2563EB", "DC2626", "047857" }, Pale = { "7DB4FF", "F87171", "4ADE9C" };
        static readonly string[] Body = { "F8FAFC", "2563EB", "DC2626", "A21CAF", "059669", "0891B2", "B45309", "4C1D95" };
        static readonly (double x, double z, double r)[] Rings = { (-2.35, 1.75, 4.0), (2.35, 1.75, 4.0), (0, -2.25, 4.0) };
        /// <summary>Where the number of each part is, and the places for its bottles, in the order in which they fill.</summary>
        static readonly (V3 sign, V3[] at)[] Spots = Enumerable.Range(0, 8).Select(Places).ToArray();

        readonly int[] many = new int[8]; int all, x1, joins; bool free;          // the bottles in each part, all the members, the answer, and new members
        LabSlider x; readonly bool[] lit = new bool[8]; int extra; string formula;
        readonly Shape[] parts = new Shape[8]; readonly Sign[] signs = new Sign[8]; readonly Prop[] bottles = new Prop[Most]; readonly int[] home = new int[Most], seat = new int[Most];
        Question pair, fill, solve;

        public override string Id => "exam-probability-venn-sports";
        public override string Title => "Three sports in one club";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use a Venn diagram with three events and an unknown `x` to find probabilities, and test if events are independent.";
        public override string[] Problem => new[]
        {
            $"A triathlon club in Gqeberha has {all} members. Each member puts one bottle on the beach. The three rings are for the members who swam (`S`), cycled (`C`) and ran (`R`) this week.",
            $"{In(1)} members swam, {In(2)} members cycled and {In(4)} members ran. {many[0]} members did none of the three sports.",
            $"{In(3)} members swam and cycled, {In(5)} members swam and ran, and {In(6)} members cycled and ran. The `x` members who did all three sports are part of each of these numbers."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 10", "NSC November 2024 P1, question 11", "NSC May/June 2024 P1, question 11", "NSC November 2022 P1, question 10" };
        public override string Model => "Every member has the same chance to be chosen. The size of a ring means nothing: only the number of bottles counts.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/n` for `n` members", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`" };

        /// <summary>How many members are in all of these rings, and perhaps in others too.</summary>
        int In(int rings) => many.Where((_, m) => (m & rings) == rings).Sum();
        /// <summary>The number of members in only one ring is this number plus x.</summary>
        int Base(int ring) => many[ring] - x1;
        /// <summary>How many bottles stand in a part when the slider is at v.</summary>
        int Count(int m, int v) => Bits(m) == 0 ? many[0] : Bits(m) == 1 ? Base(m) + v + (m == 4 ? extra : 0) : Bits(m) == 2 ? In(m) - v : v;
        static int Bits(int m) => (m & 1) + (m >> 1 & 1) + (m >> 2 & 1);
        static string Plus(int k, string x) => Sum((k, ""), (1, x));

        protected override void Build()
        {
            int N(int a, int b) => Random.Next(a, b + 1); free = Random.Next(2) == 0;
            do
            {
                all = Any(Random, new[] { 50, 60, 75, 80 }); x1 = many[7] = N(3, 7); foreach (int m in new[] { 3, 5, 6 }) many[m] = N(2, 8); foreach (int m in new[] { 1, 2, 4 }) many[m] = N(x1 + 1, 19); many[0] = 0; many[0] = all - many.Sum();
                joins = In(1) * In(2) / In(3) - all;
            }
            while (many[0] < 4 || new[] { 3, 5, 6 }.Max(In) > 12 || many[0] > 9 || many[0] == x1 || new[] { many[1], many[2], many[4] }.Distinct().Count() < 3 || new[] { many[3], many[5], many[6] }.Distinct().Count() < 3 || new[] { In(1), In(2), In(4) }.Distinct().Count() < 3
                || (free ? In(1) * In(4) != all * In(5) : Math.Abs((double)In(1) * In(4) / all - In(5)) < 0.025 * all) || In(1) * In(2) % In(3) != 0 || joins < 5 || joins > 20);

            Scene.Room = "ProbabilityExamBeach";
            for (int m = 0; m < 8; m++)
            {
                int me = m; parts[m] = Scene.Shape("FFFFFF", 0.1, true); Area(parts[m], Rings, m, -X1, X1, Z0, Z1); parts[m].Tap = "part" + m; Button("part" + m, "A part of the diagram", () => lit[me] = !lit[me]).InScene = true;
                signs[m] = Scene.Label("", Spots[m].sign.X, 0.1, Spots[m].sign.Z); signs[m].Pixels = 15;
            }
            for (int i = 0; i < 3; i++)
            {
                var (u, w, r) = Rings[i]; Scene.Shape(Inks[i]).Tube(Enumerable.Range(0, 49).Select(k => new V3(u + r * Math.Cos(k * Math.PI / 24), 0.08, w + r * Math.Sin(k * Math.PI / 24))).ToArray(), 0.085, 6);
                double way = new[] { 152, 28, -28 }[i] * Math.PI / 180; var s = Scene.Label(new[] { "`S`: swam", "`C`: cycled", "`R`: ran" }[i], u + r * Math.Cos(way) + Math.Sign(Math.Cos(way)) * 1.1, 0.1, w + r * Math.Sin(way) + (i < 2 ? 0.4 : 0), 0.2, Inks[i]); s.Pixels = 15;
            }
            for (int i = 0; i < Most; i++) { bottles[i] = Scene.Add("ProbabilityExamBottle"); bottles[i].Scale = 0.85; bottles[i].Visible = false; home[i] = -1; }
            x = Slider("x", "Your guess for `x`", 1, new[] { In(3), In(5), In(6), x1 + 4 }.Min(), 1, x1 == 3 ? 5 : 3); Ask();
            Read("Members", () => $"{all}"); ReadAfter(solve, "Bottles in the picture", () => $"{Enumerable.Range(0, 8).Sum(m => Count(m, (int)x.Value))}");
            Formula = () => formula ?? $"`n(S) = col({Pale[0]} ; {In(1)})`,  `n(C) = col({Pale[1]} ; {In(2)})`,  `n(R) = col({Pale[2]} ; {In(4)})`"; Message = "The slider is your guess for `x`. When one more bottle stands in the middle, what happens to the parts around it? Tap a part to colour it.";
            Place(); foreach (var b in bottles) if (b.Visible) b.At = Goal(Array.IndexOf(bottles, b));
        }

        static (V3, V3[]) Places(int m)
        {
            double Room(double a, double b) => Rings.Select(c => Math.Abs(Math.Sqrt((a - c.x) * (a - c.x) + (b - c.z) * (b - c.z)) - c.r)).Concat(new[] { a + X1, X1 - a, b - Z0, Z1 - b }).Min();
            var spots = new List<(double x, double z, double room)>();
            for (int i = 0; i * 0.2 < 2 * X1; i++) for (int k = 0; k * 0.2 < Z1 - Z0; k++) { double a = -X1 + i * 0.2, b = Z0 + k * 0.2; if (InRings(Rings, a, b) == m && InRings(Rings, a, b + 0.3) == m) { double room = Math.Min(Room(a, b), Room(a, b + 0.3)); if (room > 0.33) spots.Add((a, b, room)); } }
            var mid = m == 0 ? spots.OrderByDescending(s => s.x * 0.6 - s.z).First() : spots.OrderByDescending(s => s.room - 0.05 * Math.Abs(s.x)).First(); double wide = m == 7 ? 0.6 : m == 0 || Bits(m) == 2 ? 0.8 : 1.05;
            // Each next bottle stands as far as possible from the others, and never on the number of the part.
            var left = spots.Where(s => Math.Abs(s.x - mid.x) > wide || s.z > mid.z + 0.75 || s.z < mid.z - 0.6).ToList(); var at = new List<V3>(); var gap = left.Select(_ => 1.4).ToArray();
            while (at.Count < 45)
            {
                int best = 0; for (int i = 1; i < gap.Length; i++) if (gap[i] + 0.05 * left[i].room > gap[best] + 0.05 * left[best].room) best = i;
                if (gap[best] < 0.36) break; var p = left[best]; at.Add(new V3(p.x, 0.03, p.z)); for (int i = 0; i < gap.Length; i++) gap[i] = Math.Min(gap[i], Math.Sqrt((left[i].x - p.x) * (left[i].x - p.x) + (left[i].z - p.z) * (left[i].z - p.z)));
            }
            return (new V3(mid.x, 0, mid.z), at.ToArray());
        }

        // ---- the bottles
        V3 Goal(int i) => Spots[home[i]].at[seat[i]];
        /// <summary>Gives every part its number of bottles. A bottle that is not needed any more moves to a part that needs one.</summary>
        void Place()
        {
            var from = new List<int>(); var want = Enumerable.Range(0, 8).Select(m => Math.Min(Count(m, (int)x.Value), Spots[m].at.Length)).ToArray();
            for (int i = 0; i < Most; i++) if (home[i] >= 0 && seat[i] >= want[home[i]]) { from.Add(i); home[i] = -1; }
            for (int m = 0; m < 8; m++)
            {
                int have = home.Count(h => h == m); for (; have < want[m]; have++)
                { int i = from.Count > 0 ? from[from.Count - 1] : Array.FindIndex(home, h => h < 0); if (from.Count > 0) from.RemoveAt(from.Count - 1); home[i] = m; seat[i] = have; if (!bottles[i].Visible) { bottles[i].Visible = true; bottles[i].At = Goal(i) + V3.Up * 3; } bottles[i]["Body"].Colour = Body[m]; }
            }
            for (int i = 0; i < Most; i++) if (home[i] < 0) bottles[i].Visible = false;
        }

        protected override void Pose(double dt)
        {
            Fit(Scene, Box(-X1, X1, 0, 0, Z0, Z1).Concat(new[] { new V3(-X1, 0.8, Z1 - 0.6), new V3(X1, 0.8, Z1 - 0.6) }), 0, 60, 58, 54, 4); Place(); double k = 1 - Math.Exp(-7 * dt);
            for (int i = 0; i < Most; i++) if (home[i] >= 0) bottles[i].At = bottles[i].At + (Goal(i) - bottles[i].At) * k;
            for (int m = 0; m < 8; m++) { parts[m].Colour = lit[m] ? Lit : m == 0 ? "FFFFFF" : "F1F5F9"; parts[m].Alpha = lit[m] ? 0.75 : m == 0 ? 0.08 : 0.3; signs[m].Text = Label(m); }
        }
        /// <summary>The number of a part: only what the learner knows by now.</summary>
        string Label(int m) => m == 0 ? $"{many[0]}" : solve.Closed ? $"{Count(m, (int)x.Value)}" : m == 7 ? "`x`" : fill.Closed && Bits(m) == 1 ? $"`{Plus(Base(m), "x")}`" : fill.Closed || m == 3 && pair.Closed ? $"`{In(m)} - x`" : "?";

        Action Look(string say, Func<int, bool> shade = null, string form = null, bool right = false, int more = 0) => () => { for (int m = 0; m < 8; m++) lit[m] = shade != null && shade(m); formula = form; extra = more; if (right) x.Value = x1; Message = say; };

        // ---- the questions
        void Ask()
        {
            int s = In(1), c = In(2), r = In(4), sc = In(3), sr = In(5), cr = In(6), none = many[0], a = Base(1), b = Base(2), d = Base(4), two = sc + sr + cr - 2 * x1, or = many[1] + many[2] + many[3];
            string Part(int n, int of) => $"{n}/{of}{(new Fraction(n, of).Low < of ? $" = {new Fraction(n, of)}" : "")}"; string Dec(double v) => Num(v, 3);
            Questions.Add(pair = new Question
            {
                Number = "1.1", Concept = "Two rings but not the third", Marks = 1, Level = 1, Uses = new[] { "x" }, Ask = "How many members swam and cycled, but did not run? Give your answer in terms of `x`.", Reply = Reply.Expression($"{sc} - x"),
                Slips = { new Slip { Code = "third-ring-forgotten", Typed = () => $"{sc}", Help = "Some of these members ran too. Which part of the diagram are they in?" }, new Slip { Code = "added-the-middle", Typed = () => $"{sc} + x", Help = $"The `x` members are already among the {sc}." } },
                Working = () => new[] { $"`{sc} - x`" }, Show = Look("The two yellow parts together are the members who swam and cycled. Which of them ran too?", m => (m & 3) == 3)
            });
            Gap Only(int k, int total, int p, int q) => new Gap($"`{Plus(k, "x")}`", $"`{Sum((k, ""), (-1, "x"))}`", $"`{k}`", $"`{Sum((total - p, ""), (-1, "x"))}`") { Help = "Take away both parts that lie in two rings, and the middle too." };
            Questions.Add(fill = new Question
            {
                Number = "1.2", Concept = "Fill in a Venn diagram with x", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = "Complete the Venn diagram. How many members did only one sport?",
                Gaps = new Gaps { Heads = new[] { "Part of the diagram", "Members" }, Rows = new[] { "All three sports | `x`", "Swam only | [0]", "Cycled only | [1]", "Ran only | [2]" }, All = new[] { Only(a, s, sc, sr), Only(b, c, sc, cr), Only(d, r, sr, cr) } },
                Why = $"For swimming only: `{s} - ({sc} - x) - ({sr} - x) - x = {Plus(a, "x")}`. In the same way, cycling only is `{c} - ({sc} - x) - ({cr} - x) - x = {Plus(b, "x")}`, and running only is `{r} - ({sr} - x) - ({cr} - x) - x = {Plus(d, "x")}`.",
                Show = Look($"The four yellow parts together are the {s} members who swam. Three of them are not \"swam only\".", m => (m & 1) > 0), Prove = Look("Move the slider: when `x` grows by 1, each part in only one ring grows by 1, and each part in two rings gets 1 less.")
            });
            int known = a + b + d + sc + sr + cr + none;
            Questions.Add(solve = new Question
            {
                Number = "1.3", Concept = "Find x from the total", Marks = 3, Level = 3, Ask = "Calculate the value of `x`.", Reply = Reply.Exact($"{x1}"),
                Slips = { new Slip { Code = "outside-forgotten", Typed = () => $"{x1 + none}", Help = $"There are {all} members on the whole beach. Did you count the bottles outside the rings?" } },
                Working = () => new[] { $"`({Plus(a, "x")}) + ({Plus(b, "x")}) + ({Plus(d, "x")}) + ({sc} - x) + ({sr} - x) + ({cr} - x) + x + {none} = {all}`", $"`{known} + x = {all}`", $"`x = {x1}`" },
                Show = Look("The eight parts together hold one bottle for each member. Write an equation.", m => true), Prove = Look($"With {x1} bottles in the middle, there are {all} bottles: one for each member.", null, $"`{string.Join(" + ", new[] { 1, 2, 4, 3, 5, 6, 7, 0 }.Select(m => many[m]))} = {all}`", true)
            });
            // The learner's own x, when it was wrong but leaves no part with less than nobody.
            int? Mine() => solve.Closed && solve.Got == 0 && solve.TypedValue is double w && w == Math.Floor(w) && w >= 0 && w <= Math.Min(sc, Math.Min(sr, cr)) ? (int)w : (int?)null;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "At least two of three", Marks = 2, Level = 2, Ask = "One member is chosen at random. Calculate the probability that this member did at least two of the three sports.", Reply = Reply.Exact(new Fraction(two, all), rounded: 2),
                Slips = { new Slip { Code = "exactly-two", Typed = () => $"{two - x1}/{all}", Help = "\"At least two\" means two or three." }, new Slip { Code = "middle-three-times", Typed = () => $"{sc + sr + cr}/{all}", Help = "You counted the members in the middle three times." } },
                Follow = () => Mine() is int w ? Reply.Exact(new Fraction(sc + sr + cr - 2 * w, all), rounded: 2) : null, Working = () => new[] { $"`{many[3]} + {many[5]} + {many[6]} + {x1} = {two}`", $"`P = {Part(two, all)}`" },
                Show = Look("Tap every part that lies in two rings or in three rings."), Prove = Look($"{two} of the {all} members did two or three sports.", m => Bits(m) >= 2, $"`P = {Part(two, all)}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "One or the other, but not the third", Marks = 2, Level = 2, Ask = "Calculate the probability that a member who is chosen at random swam or cycled, but did not run.", Reply = Reply.Exact(new Fraction(or, all), rounded: 2),
                Slips = { new Slip { Code = "or-without-both", Typed = () => $"{or - many[3]}/{all}", Help = "In Mathematics, \"or\" also means both. Are the members who swam and cycled in your answer?" }, new Slip { Code = "third-ring-forgotten", Typed = () => $"{s + c - sc}/{all}", Help = "You counted members who ran." }, new Slip { Code = "only-both", Typed = () => $"{many[3]}/{all}", Help = "That is swam AND cycled, but did not run." } },
                Follow = () => Mine() is int w ? Reply.Exact(new Fraction(a + b + sc + w, all), rounded: 2) : null, Working = () => new[] { $"`{many[1]} + {many[2]} + {many[3]} = {or}`", $"`P = {Part(or, all)}`" },
                Show = Look("Tap the parts in the ring for `S` or the ring for `C`. Then take away every part that is in the ring for `R`."), Prove = Look($"{or} of the {all} members are in the yellow parts.", m => m > 0 && m < 4, $"`P = {Part(or, all)}`", true)
            });
            var times = new Fraction(s * r, all * all); double product = times.Value, both = (double)sr / all;
            Questions.Add(new Question
            {
                Number = "1.6.1", Concept = "The product of two probabilities", Marks = 3, Level = 2, Ask = "Look only at swimming and running. Calculate `P(S) * P(R)`. Give a fraction, or a decimal correct to THREE decimal places.", Reply = Reply.Exact(times, rounded: 3),
                Slips = { new Slip { Code = "added", Typed = () => new Fraction(s + r, all).ToString(), Help = "Multiply the two probabilities." }, new Slip { Code = "found-only", Typed = () => new Fraction(many[1] * many[4], all * all).ToString(), Help = "`S` is everyone who swam, not only those who did nothing else." } },
                Working = () => new[] { $"`P(S) = {Part(s, all)}`", $"`P(R) = {Part(r, all)}`", $"`P(S) * P(R) = {times} {(Math.Abs(product * 1000 - Math.Round(product * 1000)) < 1e-9 ? "=" : "≈")} {Dec(product)}`" },
                Show = Look("The whole ring for `S` belongs to the event `S`, also the parts that lie in other rings.", m => (m & 1) > 0), Prove = Look($"{s} members swam and {r} members ran.", null, $"`P(S) * P(R) = {s}/{all} * {r}/{all}`", true)
            });
            const string Is = "`P(S \"and\" R) = P(S) * P(R)`", Not = "`P(S \"and\" R) != P(S) * P(R)`"; string yes = $"Yes, because {Is}.", no = $"No, because {Not}.";
            Questions.Add(new Question
            {
                Number = "1.6.2", Concept = "Test for independent events", Marks = 2, Level = 3, Ask = "Are the events `S` and `R` independent? First calculate `P(S \"and\" R)`.",
                Options = new[] { free ? yes : no, free ? no : yes, "No, because some members swam and ran.", "Yes, because a member can swim without running." },
                Why = $"`P(S \"and\" R) = {Part(sr, all)}`, which is {Dec(both)} as a decimal, and `P(S) * P(R)` is {Dec(product)}. They are {(free ? "equal, so the events are independent" : "not equal, so the events are not independent")}.",
                Slips = { new Slip { Option = 1, Code = "independence-not-tested", Help = "Compare the two numbers again. Use all the members who swam and ran, with the middle." }, new Slip { Option = 2, Code = "independent-as-exclusive", Help = "That shows only that `S` and `R` are not mutually exclusive." }, new Slip { Option = 3, Code = "independence-from-words", Help = "Independent events have a test with numbers. Use it." } },
                Show = Look("The yellow parts are the event `S \"and\" R`. Compare its probability with your answer to 1.6.1.", m => (m & 5) == 5), Prove = Look($"{sr} of the {all} members swam and ran.", m => (m & 5) == 5, $"`P(S \"and\" R) = {Part(sr, all)}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Use independence to find a number", Marks = 3, Level = 4, Unit = "members", Ask = $"Next month `k` new members join the club, and all of them only run. The other members do the same sports as before. Now the events `S` and `C` are independent. Calculate `k`.", Reply = Reply.Exact($"{joins}"),
                Slips = { new Slip { Code = "total-for-new", Typed = () => $"{all + joins}", Help = "That is the number of members after the new ones have joined." } },
                Working = () => new[] { $"`P(S \"and\" C) = P(S) * P(C)`", $"`{sc}/({all} + k) = {s}/({all} + k) * {c}/({all} + k)`", $"`{sc}({all} + k) = {s} * {c}`", $"`{all} + k = {s * c / sc}`, so `k = {joins}`" },
                Show = Look("New bottles will stand in the yellow part. Which of `n(S)`, `n(C)`, `n(S \"and\" C)` and the total change?", m => m == 4), Prove = Look($"Now there are {all + joins} members, and {joins} of them are new.", m => m == 4, $"`{sc}/{all + joins} = {s}/{all + joins} * {c}/{all + joins}`", true, joins)
            });
        }
    }
}
