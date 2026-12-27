using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Three alarms at four water works, as Venn diagrams with probabilities. The bar below a diagram is 1 long, and every part of the diagram is a block in it.
    /// A part has a number: 1 for alarm A, 2 for B and 4 for C, added together. Works 1: an unknown part. Works 2: A and B are independent. Works 3: A and B
    /// are mutually exclusive. Works 4: any three events, and the formula for P(A or B or C).
    /// </summary>
    public class WaterAlarms : MathsProblem
    {
        const string Lit = "FACC15", Unknown = "94A3B8"; const double X1 = 7.9, Z0 = -6.5, Z1 = 6.2, BarZ = -7.45, BarHalf = 0.42, BarX = 7;
        static readonly string[] Inks = { "2563EB", "DC2626", "047857" }, Pale = { "7DB4FF", "F87171", "4ADE9C" }, Body = { "FFFFFF", "2563EB", "DC2626", "A21CAF", "059669", "0891B2", "B45309", "4C1D95" }, Letters = { "A", "B", "C" }, Off = { "1E3A8A", "7F1D1D", "064E3B" };
        static readonly int[] Order = { 1, 2, 4, 3, 5, 6, 7, 0 };
        static readonly (double x, double z, double r)[] Three = { (-2.35, 1.75, 4.0), (2.35, 1.75, 4.0), (0, -2.25, 4.0) }, Two = { (-2.5, 0, 4.3), (2.5, 0, 4.3) }, Apart = { (-4.1, 1.1, 3.5), (4.1, 1.1, 3.5), (0, -1.2, 3.5) };
        static (double x, double z, double r)[] RingsOf(int works) => works == 1 ? Two : works == 2 ? Apart : Three;
        /// <summary>Where the number of each part stands, for each works.</summary>
        static readonly V3[][] Spots = Enumerable.Range(0, 4).Select(w => Enumerable.Range(0, 8).Select(m => Middle(RingsOf(w), m)).ToArray()).ToArray();

        readonly int[][] many = new int[4][]; readonly int[] whole = { 100, 100, 20, 100 }; int times;      // every part of works w is many[w][m]/whole[w]
        readonly bool[] lit = new bool[8]; bool layers; string formula, drawn = "";
        readonly Shape[] parts = new Shape[8], blocks = new Shape[9], rings = new Shape[3]; readonly Sign[] signs = new Sign[8], names = new Sign[3]; readonly Prop[] lamps = new Prop[3]; Sign unknown;
        LabChoice works; Question none, middle, wholeA, exclusive, onlyA, onlyC, derive, use;

        public override string Id => "exam-probability-only-one";
        public override string Title => "The alarms at the water works";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use Venn diagrams with probabilities to find the chance of only one event, of at least one event and of no event, and find a formula for any three events.";
        int In(int w, int bits) => many[w].Where((_, m) => (m & bits) == bits).Sum();
        string P(int w, int n) => whole[w] == 100 ? Num(n / 100.0) : new Fraction(n, whole[w]).ToString();
        string Either => P(0, 100 - many[0][0]);
        public override string[] Problem => new[]
        {
            "Refilwe looks after four water works in Limpopo. Each water works has three alarms. She chooses one day at random. `A`: the pump alarm rings on that day. `B`: the tank alarm rings on that day. `C`: the filter alarm rings on that day.",
            $"Works 1. The Venn diagram shows the probability of each part, with two unknown values `x` and `y`. The probability that at least one of the three alarms rings is {Either}.",
            $"Works 2. Look only at `A` and `B` here. They are independent events. `P(A \"and\" B) = {P(1, many[1][3])}` and `P(\"only \" B) = {P(1, many[1][2])}`.",
            $"Works 3. `A` and `B` never happen on the same day. `P(A) = {P(2, In(2, 1))}`, `P(B) = {P(2, In(2, 2))}`, `P(A \"or\" C) = {P(2, whole[2] - many[2][0] - many[2][2])}` and `P(A \"and\" C) = {P(2, many[2][5])}`. It is also given that `P(A \"and\" C) = {times} * P(B \"and\" C)`.",
            $"Works 4. `P(A) = {P(3, In(3, 1))}`, `P(B) = {P(3, In(3, 2))}` and `P(C) = {P(3, In(3, 4))}`. `P(A \"and\" B) = {P(3, In(3, 3))}`, `P(A \"and\" C) = {P(3, In(3, 5))}` and `P(B \"and\" C) = {P(3, In(3, 6))}`. The probability that no alarm rings is {P(3, many[3][0])}."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P1, question 10.2", "NSC November 2022 P1, question 10.1", "NSC November 2021 P1, question 12.1" };
        public override string Model => "The size of a ring means nothing, but the length of each block in the bar is its probability. At a real water works, one fault often sets off two alarms, so real alarms are almost never exactly independent.";
        public override string[] DataSheet => new[] { "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`", "`P(A) = (n(A))/(n(S))`" };

        void Choose()
        {
            int N(int a, int b) => Random.Next(a, b + 1); bool Differ(params int[] v) => v.Distinct().Count() == v.Length;
            do { many[0] = new[] { 0, N(6, 21), N(6, 21), N(6, 21), N(3, 14), N(3, 14), N(3, 14), N(2, 12) }; many[0] = new[] { 100 - many[0].Sum(), many[0][1], many[0][2], many[0][4], many[0][3], many[0][5], many[0][6], many[0][7] }; }
            while (many[0][0] < 7 || many[0][0] > 34 || !Differ(many[0]) || many[0][0] % 10 == 0);
            int a, b; do { a = Any(Random, new[] { 2, 3, 4, 6, 7, 8 }); b = Any(Random, new[] { 2, 3, 4, 5, 6, 7, 8 }); } while (a == b || a + b == 10 || a * (10 - b) == a * b); many[1] = new[] { (10 - a) * (10 - b), a * (10 - b), b * (10 - a), a * b, 0, 0, 0, 0 };
            do
            {
                whole[2] = Any(Random, new[] { 20, 24, 30, 40 }); times = N(3, 4); int bc = N(1, whole[2] / 12), ac = times * bc; many[2] = new[] { 0, N(2, whole[2] / 4), N(2, whole[2] / 4), 0, N(2, whole[2] / 4), ac, bc, 0 }; many[2][0] = whole[2] - many[2].Sum();
            }
            while (many[2][0] < 2 || many[2][0] > whole[2] / 3 || !Differ(many[2][1], many[2][4], many[2][5], many[2][6]) || many[2][2] == many[2][6] || In(2, 1) == In(2, 2));
            do { many[3] = new[] { 0, N(8, 24), N(8, 24), N(4, 14), N(8, 24), N(4, 14), N(4, 14), N(3, 12) }; many[3][0] = 100 - many[3].Sum(); }
            while (many[3][0] < 6 || many[3][0] > 30 || !Differ(many[3]) || !Differ(In(3, 1), In(3, 2), In(3, 4), In(3, 3), In(3, 5), In(3, 6)) || 2 * many[3][0] == 100 - many[3][7]);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "ProbabilityExamControlRoom";
            for (int m = 0; m < 8; m++) { int me = m; parts[m] = Scene.Shape("FFFFFF", 0.1, true); parts[m].Tap = "part" + m; Button("part" + m, "A part of the diagram", () => { if (me == 0 || many[works.Index][me] > 0) lit[me] = !lit[me]; }).InScene = true; signs[m] = Scene.Label("", 0, 0.1, 0); signs[m].Pixels = 15; }
            for (int i = 0; i < 9; i++) { blocks[i] = Scene.Shape(i < 8 ? Body[i] : Unknown); if (i < 8) blocks[i].Tap = "part" + i; } unknown = Scene.Label("?", 0, 0.45, BarZ); unknown.Pixels = 15;
            for (int i = 0; i < 3; i++) { rings[i] = Scene.Shape(Inks[i]); names[i] = Scene.Label($"`{Letters[i]}`", 0, 0.1, 0, 0.2, Inks[i]); names[i].Pixels = 17; lamps[i] = Scene.Add("ProbabilityExamAlarm"); }
            foreach (int end in new[] { 0, 1 }) Scene.Label($"{end}", (end == 0 ? -1 : 1) * (BarX + 0.45), 0.1, BarZ).Pixels = 15;
            works = Choice("works", "Water works", new[] { "1", "2", "3", "4" }, () => { Clear(); Message = Say(); }); Ask();
            Read("Water works", () => $"{works.Index + 1}"); Read("Yellow part", () => { int n = lit.Count(v => v); return n == 0 ? "none" : n > 1 ? $"{n} parts" : Told(Array.IndexOf(lit, true)); });
            Formula = () => formula ?? new[] { $"`P(\"at least one alarm\") = {Either}`", $"`P(A \"and\" B) = {P(1, many[1][3])}`,  `P(\"only \" B) = {P(1, many[1][2])}`", $"`P(A \"or\" C) = {P(2, whole[2] - many[2][0] - many[2][2])}`,  `P(A) = {P(2, In(2, 1))}`", $"`P(\"no alarm\") = {P(3, many[3][0])}`" }[works.Index]; Message = Say(); Draw();
        }
        static string Say() => "Tap a part of the diagram: the lamps show which alarms ring on such a day. The bar is 1 long, and each part of the diagram is a block in it.";
        string Told(int m) => m == 0 ? "no alarm" : m == 7 ? "all three" : works.Index == 1 ? new[] { "", "only A", "only B", "A and B" }[m] : new[] { "", "only A", "only B", "A and B, not C", "only C", "A and C, not B", "B and C, not A" }[m];

        /// <summary>The place in a part that is as far as possible from the rings and the edges.</summary>
        static V3 Middle((double x, double z, double r)[] of, int m)
        {
            if (m == 0) return new V3(6.5, 0.1, -5.5); double best = -1; var at = V3.Zero;
            for (double x = -X1 + 0.4; x < X1; x += 0.1) for (double z = Z0 + 0.4; z < Z1; z += 0.1) { if (InRings(of, x, z) != m) continue; double room = of.Min(c => Math.Abs(Math.Sqrt((x - c.x) * (x - c.x) + (z - c.z) * (z - c.z)) - c.r)) - 0.02 * Math.Abs(x); if (room > best) { best = room; at = new V3(x, 0.1, z); } }
            return at;
        }

        /// <summary>What the learner knows about a part by now. Null when the diagram must show a question mark.</summary>
        string Label(int m)
        {
            int w = works.Index, n = many[w][m]; if (w == 0) return m == 7 && !middle.Closed ? "`x`" : m == 0 && !none.Closed ? "`y`" : $"`{P(0, n)}`"; if (layers && w == 3) return m == 0 ? "0" : $"{(m & 1) + (m >> 1 & 1) + (m >> 2)}";
            bool known = w == 1 ? onlyA.Closed || m == 3 || m == 2 : w == 2 ? onlyC.Closed || m == 5 : use.Closed || m == 0; return known ? $"`{P(w, n)}`" : null;
        }
        bool Known(int m) => many[works.Index][m] == 0 || (layers ? use.Closed || m == 0 : Label(m) is string s && s != "`x`" && s != "`y`");

        void Draw()
        {
            int w = works.Index; var of = RingsOf(w); string key = $"{w} {layers} {string.Concat(Enumerable.Range(0, 8).Select(m => Known(m) ? 1 : 0))}"; if (key == drawn) return; bool moved = drawn == "" || drawn[0] != key[0]; drawn = key;
            if (moved)
            {
                for (int m = 0; m < 8; m++) { bool has = m == 0 || many[w][m] > 0; parts[m].Visible = signs[m].Visible = has; if (has) { Area(parts[m], of, m, -X1, X1, Z0, Z1); signs[m].At = Spots[w][m]; } }
                for (int i = 0; i < 3; i++)
                {
                    bool has = i < of.Length; rings[i].Visible = names[i].Visible = lamps[i].Visible = has; if (!has) continue; var (u, v, r) = of[i]; rings[i].Tube(Enumerable.Range(0, 49).Select(k => new V3(u + r * Math.Cos(k * Math.PI / 24), 0.08, v + r * Math.Sin(k * Math.PI / 24))).ToArray(), 0.085, 6);
                    names[i].At = i == 2 ? new V3(-5.2, 0.1, -5.6) : new V3((i == 0 ? -1 : 1) * 6, 0.1, 5.5); lamps[i].At = i == 2 ? new V3(-6.6, 0.02, -5.6) : new V3((i == 0 ? -1 : 1) * 7.2, 0.02, 5.4);
                }
            }
            // The bar: the known parts from the left, then one grey block for all that is not known yet, and the days without an alarm at the end.
            double at = -BarX, per = 2 * BarX / whole[w]; void Block(Shape s, double wide)
            {
                s.Visible = wide > 0; if (wide <= 0) return; double a = at + 0.03, b = at + wide - 0.03, h = 0.36, n = BarZ - BarHalf, f = BarZ + BarHalf; at += wide; var c = new[] { new V3(a, h, n), new V3(b, h, n), new V3(b, h, f), new V3(a, h, f), new V3(a, 0.02, n), new V3(b, 0.02, n) };
                s.Set(c, new[] { 0, 3, 2, 0, 2, 1, 4, 0, 1, 4, 1, 5 });
            }
            foreach (int m in Order) if (m != 0) Block(blocks[m], Known(m) ? many[w][m] * per : 0); double left = Enumerable.Range(0, 8).Where(m => !Known(m)).Sum(m => many[w][m]) * per; unknown.At = new V3(at + left / 2, 0.45, BarZ); unknown.Visible = left > 0; Block(blocks[8], left); Block(blocks[0], Known(0) ? many[w][0] * per : 0);
        }

        protected override void Pose(double dt)
        {
            Draw(); Fit(Scene, Box(-X1, X1, 0, 0, BarZ - 0.6, Z1).Concat(new[] { new V3(-X1, 1, Z1 - 0.8), new V3(X1, 1, Z1 - 0.8) }), 0, 64, Scene.ScreenHigh < 420 ? 64 : 86, 54, 4); int n = lit.Count(v => v), one = n == 1 ? Array.IndexOf(lit, true) : -1;
            for (int m = 0; m < 8; m++) { parts[m].Colour = lit[m] ? Lit : m == 0 ? "FFFFFF" : "F1F5F9"; parts[m].Alpha = lit[m] ? 0.8 : m == 0 ? 0.92 : 0.95; signs[m].Text = Label(m) ?? "?"; blocks[m].Colour = lit[m] ? Lit : Body[m]; }
            for (int i = 0; i < 3; i++) { bool on = one > 0 && (one >> i & 1) == 1; lamps[i]["Dome"].Colour = on ? Pale[i] : Off[i]; lamps[i]["Dome"].Glow = on ? 1 : 0; }
        }

        void Clear() { for (int m = 0; m < 8; m++) lit[m] = false; layers = false; formula = null; }
        Action Look(int which, string say, Func<int, bool> shade = null, string form = null, bool count = false) => () => { works.Index = which - 1; Clear(); for (int m = 0; m < 8; m++) lit[m] = shade != null && shade(m) && (m == 0 || many[which - 1][m] > 0); layers = count; formula = form; Message = say; };

        // ---- the questions
        void Ask()
        {
            string D(int n) => Num(n / 100.0);
            var p = many[0]; int sum = p[1] + p[2] + p[3] + p[4] + p[5] + p[6], either = 100 - p[0], x = p[7]; string sums = string.Join(" + ", new[] { 1, 2, 4, 3, 5, 6 }.Select(m => D(p[m])));
            Questions.Add(none = new Question
            {
                Number = "1.1.1", Concept = "P(none) from P(at least one)", Marks = 1, Level = 1, Ask = "Look at works 1. Calculate the value of `y`.", Reply = Reply.Exact(D(p[0])).With("y", "=", "/"),
                Slips = { new Slip { Code = "x-forgotten", Typed = () => D(100 - sum), Help = "The part with `x` belongs to \"at least one alarm\" too. Use the probability that the problem gives." }, new Slip { Code = "at-least-one", Typed = () => D(either), Help = "That is the probability that at least one alarm rings. The part `y` lies outside all three rings." } },
                Working = () => new[] { $"`y = 1 - P(\"at least one\") = 1 - {D(either)} = {D(p[0])}`" },
                Show = Look(1, "The yellow part lies outside the three rings: no alarm rings. All the other parts together are \"at least one alarm\".", m => m == 0), Prove = Look(1, "The whole bar is 1. The white block at the end is what is left after \"at least one alarm\".", null, $"`{D(either)} + {D(p[0])} = 1`")
            });
            Questions.Add(middle = new Question
            {
                Number = "1.1.2", Concept = "An unknown part of a Venn diagram with probabilities", Marks = 1, Level = 1, Ask = "Calculate the value of `x`.", Reply = Reply.Exact(D(x)).With("x", "=", "/"),
                Slips = { new Slip { Code = "none-forgotten", Typed = () => D(100 - sum), Help = "That is `x + y`. The seven parts inside the rings add up to \"at least one alarm\", and not to 1." }, new Slip { Code = "found-only", Typed = () => D(sum), Help = "That is the sum of the six known parts. How much is missing?" } },
                Working = () => new[] { $"`x = {D(either)} - ({sums})`", $"`x = {D(either)} - {D(sum)} = {D(x)}`" },
                Show = Look(1, "Seven parts lie inside the rings. Six of them have a number. What must all seven add up to?", m => m == 7), Prove = Look(1, "Now every block of the bar has its length, and the blocks fill the bar exactly.", m => m == 7, $"`{D(sum)} + {D(x)} = {D(either)}`")
            });
            Questions.Add(wholeA = new Question
            {
                Number = "1.1.3", Concept = "The probability of a whole event from its parts", Marks = 2, Level = 1, Ask = "Calculate `P(A)`, the probability that the pump alarm rings.", Reply = Reply.Exact(D(In(0, 1))).With("/", "+"),
                Slips = { new Slip { Code = "only-one-part", Typed = () => D(p[1]), Help = "That is `P(\"only \" A)`. Alarm A also rings on days when other alarms ring." }, new Slip { Code = "middle-forgotten", Typed = () => D(p[1] + p[3] + p[5]), Help = "The middle part lies in the ring for `A` too." }, new Slip { Code = "only-shared-parts", Typed = () => D(p[3] + p[5] + x), Help = "Don't forget the days on which only alarm A rings." } },
                Follow = () => middle.Missed && middle.TypedValue > 0 && middle.TypedValue < 1 ? Reply.Exact(Num((p[1] + p[3] + p[5]) / 100.0 + middle.TypedValue, 6)) : null,
                Working = () => new[] { $"`P(A) = {D(p[1])} + {D(p[3])} + {D(p[5])} + {D(x)}`", $"`P(A) = {D(In(0, 1))}`" },
                Show = Look(1, "Tap every part inside the blue ring. How many parts are there?"), Prove = Look(1, "The four yellow parts make the whole ring for `A`.", m => (m & 1) == 1, $"`P(A) = {D(In(0, 1))}`")
            });

            var q = many[1]; int a = In(1, 1), b = In(1, 2);
            Questions.Add(exclusive = new Question
            {
                Number = "1.2.1", Concept = "Independent is not mutually exclusive", Marks = 1, Level = 1, Ask = "Look at works 2. Are `A` and `B` mutually exclusive? Choose the answer with the correct reason.",
                Options = new[] { $"No, because `P(A \"and\" B) = {D(q[3])}`, and that is not 0.", "Yes, because `A` and `B` are independent.", $"No, because `P(\"only \" B) = {D(q[2])}`, and that is not 0.", "Yes, because one alarm does not change the chance of the other." },
                Why = "Mutually exclusive events can't happen together: `P(A \"and\" B) = 0`. Here there are days on which both alarms ring.",
                Slips = { new Slip { Option = 1, Code = "independent-as-exclusive", Help = "\"Independent\" and \"mutually exclusive\" are two different ideas." }, new Slip { Option = 2, Code = "reason-of-another-part", Help = "The answer \"No\" is right. But which part of the diagram is empty when two events are mutually exclusive?" }, new Slip { Option = 3, Code = "independence-as-reason", Help = "That is what \"independent\" means. When are events mutually exclusive?" } },
                Show = Look(2, "Tap the part where the two rings lie over each other, and look at the lamps."), Prove = Look(2, "On the days in the yellow part, both alarms ring.", m => m == 3)
            });
            Questions.Add(onlyA = new Question
            {
                Number = "1.2.2", Concept = "P(only A) for independent events", Marks = 4, Level = 3, Ask = "Calculate `P(\"only \" A)`.", Reply = Reply.Exact(D(q[1])).With("/"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "whole-event", Typed = () => D(a), Help = "That is `P(A)`. Take away the days on which both alarms ring." }, new Slip { Code = "none-forgotten", Typed = () => D(100 - b), Help = "You made the three parts inside the rings equal to 1. But on some days no alarm rings." },
                    new Slip { Code = "only-b-as-b", Typed = () => new Fraction(q[3], q[2]).ToString(), Help = $"You used `P(B) = {D(q[2])}`. That is only a part of the ring for `B`." }, new Slip { Code = "found-only", Typed = () => D(b), Help = "That is `P(B)`. Use it to find `P(A)`." }
                }.Where(s => Expr.Read(s.Typed()).Value != q[1] / 100.0).ToList(),
                Working = () => new[] { $"`P(B) = {D(q[3])} + {D(q[2])} = {D(b)}`", $"`P(A \"and\" B) = P(A) * P(B)`, so `{D(q[3])} = P(A) * {D(b)}`", $"`P(A) = {D(a)}`", $"`P(\"only \" A) = {D(a)} - {D(q[3])} = {D(q[1])}`" },
                Show = Look(2, "The two yellow parts make the whole ring for `B`. What is `P(B)`? The events are independent, so you can find `P(A)` next.", m => (m & 2) == 2), Prove = Look(2, "The yellow part is what is left of the ring for `A` without the days on which both alarms ring.", m => m == 1, $"`P(A \"and\" B) = {D(a)} * {D(b)} = {D(q[3])}`")
            });

            var c = many[2]; int n3 = whole[2], or = n3 - c[0] - c[2]; string F(int n) => P(2, n);
            Questions.Add(onlyC = new Question
            {
                Number = "1.3", Concept = "P(only C) from P(A or C)", Marks = 3, Level = 3, Ask = "Look at works 3. Calculate `P(\"only \" C)`.", Reply = Reply.Exact(new Fraction(c[4], n3), rounded: 2).With("/", "−"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "third-event-forgotten", Typed = () => $"{c[4] + c[6]}/{n3}", Help = "That is the part of `C` outside `A`. On some of these days alarm B rings too." }, new Slip { Code = "both-subtracted-twice", Typed = () => $"{Math.Abs(c[4] - c[5])}/{n3}", Help = "The part `A \"and\" C` is already in `P(A)`. Don't subtract it again." },
                    new Slip { Code = "whole-event", Typed = () => $"{In(2, 4)}/{n3}", Help = "That is `P(C)`. Take away the days on which another alarm rings too." }, new Slip { Code = "multiplied-not-divided", Typed = () => $"{Math.Abs(c[4] + c[6] - times * c[5])}/{n3}", Help = $"`P(A \"and\" C)` is {times} times as large as `P(B \"and\" C)`. So which of the two is smaller?" }
                }.Where(s => { double v = Expr.Read(s.Typed()).Value; return v > 0 && v < 1 && Math.Abs(v - (double)c[4] / n3) > 0.006; }).ToList(),
                Working = () => new[] { $"`P(B \"and\" C) = 1/{times} * {F(c[5])} = {F(c[6])}`", $"`P(\"only \" C) = P(A \"or\" C) - P(A) - P(B \"and\" C) = {F(or)} - {F(In(2, 1))} - {F(c[6])}`", $"`P(\"only \" C) = {F(c[4])}`" },
                Show = Look(3, "The yellow parts are the event `A \"or\" C`. Which of these parts must you take away, so that only `C` is left?", m => (m & 5) > 0), Prove = Look(3, "Take away the whole ring for `A`, and then the part that `C` shares with `B`.", m => m == 4, $"`{F(In(2, 1))} + {F(c[6])} + {F(c[4])} = {F(or)}`")
            });

            const string AB = "P(A \"and\" B)", AC = "P(A \"and\" C)", BC = "P(B \"and\" C)", ABC = "P(A \"and\" B \"and\" C)"; Gap Times(int right, string help) => new Gap(new[] { right }.Concat(new[] { 0, 1, 2, 3 }.Where(v => v != right)).Select(v => v == 0 ? "not at all" : v == 1 ? "once" : v == 2 ? "twice" : "three times").ToArray()) { Help = help };
            Questions.Add(derive = new Question
            {
                Number = "1.4.1", Concept = "Derive the formula for P(A or B or C)", Marks = 4, Level = 3, Ask = "`A`, `B` and `C` can be any three events. Refilwe wants a formula for `P(A \"or\" B \"or\" C)`, in which every part of the diagram must be counted exactly once. She adds the three rings, and then she subtracts the three places where two rings lie over each other. How often is each part counted? Fill in the gaps, and finish the formula.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part", "In `P(A) + P(B) + P(C)`", $"After `- {AB} - {AC} - {BC}`" },
                    Rows = new[] { "Only one alarm | once | once", "Exactly two alarms | [0] | [1]", "All three alarms | [2] | [3]", "Last step of the formula | [4] | " },
                    All = new[] { Times(2, "Take a day with alarms A and B. In which of the three rings does it lie?"), Times(1, "A day with exactly two alarms lies in only one of the three places where two rings lie over each other."), Times(3, "The middle part lies in all three rings."), Times(0, $"The middle part belongs to `{AB}`, to `{AC}` and to `{BC}`. It is subtracted three times."), new Gap($"add `{ABC}`", $"subtract `{ABC}`", $"add `2{ABC}`", "nothing more") { Help = "In the end, the middle part must be counted once." } }
                },
                Why = $"The middle part is added three times and subtracted three times, so you must add it again: `P(A \"or\" B \"or\" C) = P(A) + P(B) + P(C) - {AB} - {AC} - {BC} + {ABC}`.",
                Show = Look(4, "Tap one part after the other, and look at the lamps. A part with two lamps lies in two rings. How many rings is the middle part in?", m => m == 7), Prove = Look(4, "The numbers show how often each part is counted in `P(A) + P(B) + P(C)`. Every number must become 1.", null, "`P(A) + P(B) + P(C)`", true)
            });
            var d = many[3]; int singles = In(3, 1) + In(3, 2) + In(3, 4), pairs = In(3, 3) + In(3, 5) + In(3, 6), any = 100 - d[0];
            Questions.Add(use = new Question
            {
                Number = "1.4.2", Concept = "Use the formula for P(A or B or C)", Marks = 3, Level = 2, Ask = $"Look at works 4. Calculate `{ABC}`.", Reply = Reply.Exact(D(d[7])).With("/", "−"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "none-as-at-least-one", Typed = () => D(Math.Abs(d[0] - singles + pairs)), Help = $"{D(d[0])} is the probability that no alarm rings. What is `P(A \"or\" B \"or\" C)`?" }, new Slip { Code = "found-only", Typed = () => D(any), Help = "That is the probability that at least one alarm rings. Put it into the formula." },
                    new Slip { Code = "one-for-at-least-one", Typed = () => D(100 - singles + pairs), Help = "You used 1 for `P(A \"or\" B \"or\" C)`. But on some days no alarm rings." }
                }.Where(s => Expr.Read(s.Typed()).Value != d[7] / 100.0).ToList(),
                Working = () => new[] { $"`P(A \"or\" B \"or\" C) = 1 - {D(d[0])} = {D(any)}`", $"`{D(any)} = {D(In(3, 1))} + {D(In(3, 2))} + {D(In(3, 4))} - {D(In(3, 3))} - {D(In(3, 5))} - {D(In(3, 6))} + {ABC}`", $"`{ABC} = {D(any)} - {D(singles - pairs)} = {D(d[7])}`" },
                Show = Look(4, "The grey block is \"at least one alarm\". How long is it? Then use the formula from question 1.4.1.", m => m == 7), Prove = Look(4, "Now you can fill in the whole diagram from the middle, and the blocks fill the bar exactly.", m => m == 7, $"`{D(singles)} - {D(pairs)} + {D(d[7])} = {D(any)}`")
            });
        }
    }
}
