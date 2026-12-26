using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A machine that reads sigma notation. A counter k runs from the lower value to the upper value, and for every k one crate with T_k
    /// oranges comes out. The learner programs the machine for three orders. The crates travel to the left, so that
    /// the first one stands on the left, as in a written series.
    /// </summary>
    public class SigmaConveyor : MathsActivity
    {
        const int Most = 8; const double Gap = 1.55, Left = -7.0, Mouth = 6.6, Every = 0.9, Speed = 9;
        class Order { public int A, D, R, Count, Start; public string Task; public int Term(int i) => R > 0 ? A * (int)Math.Pow(R, i) : A + i * D; }
        Order[] orders; int round; readonly HashSet<int> kept = new HashSet<int>(); int[] wanted = new int[0];
        LabChoice kind; LabSlider low, top, p, q, a, r; Prop machine; readonly Prop[] crates = new Prop[Most]; readonly Sign[] counts = new Sign[Most], ks = new Sign[Most], cards = new Sign[Most]; Sign screen, title; Shape ribs;
        double time = -1; bool free, open = true, told; string setting = "";

        public override string Id => "sigma-conveyor";
        public override string Title => "The machine that reads sigma";
        public override string Topic => MathsTopic.Patterns;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Program a packing machine with sigma notation. For each value of the counter `k` it fills one crate. Find out what the lower value, the upper value and the formula do.";
        public override string[] Method => new[]
        {
            "Read the order on the cards above the belt. Each card is the number of oranges in one crate.",
            "Set the lower value, the upper value and the formula. Then start the machine.",
            "Compare each crate with its card. The number under the crate is the value of `k`.",
            "Fill three orders. In the second order the counter starts at another number. How must the formula change?"
        };
        public override string Model => "A crate in the scene never shows more than 24 oranges. The number on the crate is the true one.";
        public override string[] DataSheet => new[] { "`sum_(k=1)^(n) T_k = T_1 + T_2 + ... + T_n`", "number of terms `=` upper value `-` lower value `+ 1`", "`S_n = n/2 [2a + (n - 1)d]`", "`S_n = (a(r^n - 1))/(r - 1)`", "`T_n = S_n - S_(n - 1)`, for `n > 1`" };

        bool Powers => kind.Index == 1;
        int Low => (int)low.Value; int High => (int)top.Value; int Terms => Math.Max(0, High - Low + 1); int Shown => Math.Min(Most, Terms);
        double T(int k) => Powers ? a.Value * Math.Pow(r.Value, k - 1) : p.Value * k + q.Value;
        static string Line(int p, int q) => Exact.Poly("k", p, q);
        static string Sigma(object low, object high, string of) => $"sum_(k={low})^({high}) {(of.Contains(" ") && !of.Contains("*") ? $"({of})" : of)}";
        string Times => (p.Value == 1 ? "" : Ink(InkChange, Num(p.Value))) + "k";
        string Inside => Powers ? $"{Ink(InkFirst, Num(a.Value))} * {Ink(InkChange, Num(r.Value))}^(k - 1)" : q.Value == 0 ? Times : $"({Times} {(q.Value > 0 ? "+" : "-")} {Ink(InkFirst, Num(Math.Abs(q.Value)))})";
        double Oranges { get { double s = 0; for (int k = Low; k <= High; k++) s += T(k); return s; } }

        protected override void Build()
        {
            Scene.Room = "PatternsPackhouse"; machine = Scene.Add("PatternsMachine", 7.9); machine.Tap = "run"; ribs = Scene.Shape("4B525B"); var m = new PatternsMesh(); for (int i = 0; i < 24; i++) m.Box(new V3(-7.6 + i * 0.6, 1.01, 0), new V3(0.07, 0.03, 1.4)); m.Into(ribs);
            for (int i = 0; i < Most; i++)
            {
                crates[i] = Scene.Add("PatternsCrate"); counts[i] = Scene.Label("", 0, 0, 0); ks[i] = Scene.Label("", 0, 0, 0, 0.2, Count); ks[i].Pixels = 13; cards[i] = Scene.Label("", 0, 0, 0, 0.2, "7C2D12"); counts[i].Pixels = cards[i].Pixels = 15;
            }
            screen = Scene.Label("", 0, 0, 0, 0.2, Count); screen.Pixels = 14; title = Scene.Label("Order", 0, 0, 0, 0.2, "7C2D12"); title.Pixels = 13;

            low = Slider("low", "Lower value of `k`", 0, 5, 1, 1); top = Slider("top", "Upper value of `k`", 1, 12, 1, 3); low.Enabled = () => free || round != 1;
            kind = Choice("kind", "Formula", new[] { "`pk + q`", "`a * r^(k - 1)`" });
            p = Slider("p", "`p`", 1, 6, 1, 1); q = Slider("q", "`q`", -12, 12, 1, 0); a = Slider("a", "`a`", 1, 6, 1, 1); r = Slider("r", "`r`", 2, 4, 1, 2); p.Visible = q.Visible = () => !Powers; a.Visible = r.Visible = () => Powers;
            Button("run", "Start the machine", () => { time = 0; told = false; setting = Setting; Message = Terms == 0 ? "The upper value is less than the lower value, so no crate comes out." : "The counter runs. For each `k` one crate comes out."; }, true);
            Button("next", "Next order", () => { round = Math.Min(2, round + 1); Task(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to the order", Task, true).Visible = () => free;

            Formula = () => !open ? "`sum = ?`" : $"`sum_(k={Ink(InkCount, Low)})^({Ink(InkCount, High)}) {Inside}{(Done && Shown == Terms && Terms > 0 ? $" = {Num(Oranges)}" : "")}`";
            Read("Crates", () => time < 0 || !open ? "–" : Out.ToString()); Read("Oranges", () => time < 0 || !open ? "–" : Num(Enumerable.Range(0, Out).Sum(i => T(Low + i))));
            Table.Columns = new[] { new Column("Order", "", 0), new Column("Sigma notation"), new Column("Terms", "", 0), new Column("Sum", "", 0) };
            MakeOrders(); Task(); Ask();
        }

        void MakeOrders()
        {
            int d1 = 2 + Random.Next(4), a1 = d1 + 1 + Random.Next(5), d2; do d2 = 2 + Random.Next(4); while (d2 == d1); int start = new[] { 0, 2, 3 }[Random.Next(3)], a2 = d2 + 1 + Random.Next(6), ratio = 2 + Random.Next(2);
            Order one = new Order { A = a1, D = d1, Count = 4 + Random.Next(3), Start = 1 }, two = new Order { A = a2, D = d2, Count = 5 + Random.Next(3), Start = start }, three = new Order { A = 2 + Random.Next(3), R = ratio, Count = ratio == 2 ? 5 + Random.Next(2) : 4 + Random.Next(2), Start = 1 };
            one.Task = $"Order 1. The {one.Count} crates must hold {List(one)} oranges. Program the machine. The lower value can be 1.";
            two.Task = $"Order 2. The {two.Count} crates must hold {List(two)} oranges. The counter is stuck: it starts at `k = {start}`. Which formula and upper value do you need now?";
            three.Task = $"Order 3. The {three.Count} crates must hold {List(three)} oranges. Which formula makes this pattern?"; orders = new[] { one, two, three };
        }
        static string List(Order o) => $"`{Row(Enumerable.Range(0, o.Count).Select(i => o.Term(i).ToString()), false)}`";

        void Task()
        {
            var o = orders[round]; free = false; open = true; time = -1; told = false; wanted = Enumerable.Range(0, o.Count).Select(o.Term).ToArray(); bool done = kept.Contains(round);
            low.Set(o.Start); top.Set(o.Start + 2); kind.Index = 0; p.Set(1); q.Set(0); a.Set(1); r.Set(ratio3 == 2 ? 3 : 2);
            if (done) { top.Set(o.Start + o.Count - 1); if (o.R > 0) { kind.Index = 1; a.Set(o.A); r.Set(o.R); } else { p.Set(o.D); q.Set(o.A - o.D * o.Start); } }
            Message = done && round == 2 ? "All three orders are packed. Answer the questions." : o.Task; setting = Setting;
        }
        int ratio3 => orders[2].R;
        string Setting => $"{Low} {High} {kind.Index} {p.Value} {q.Value} {a.Value} {r.Value}";

        /// <summary>How many crates have come out, and whether the last one stands still.</summary>
        int Out => time < 0 ? 0 : Math.Min(Shown, (int)(time / Every) + 1);
        bool Done => time >= 0 && time > (Shown - 1) * Every + (Mouth - Left - (Shown - 1) * Gap) / Speed + 0.1;
        bool Agrees(int i) => i < wanted.Length && i < Shown && T(Low + i) == wanted[i];
        bool Fits => !free && Terms == wanted.Length && Enumerable.Range(0, wanted.Length).All(Agrees);

        protected override void Tick(double dt)
        {
            if (Setting != setting) { setting = Setting; time = -1; told = false; }
            if (time >= 0) time += dt; bool moving = time >= 0 && !Done; if (moving) ribs.At = new V3(-(time * 3 % 0.6), 0, 0);
            double px = Scene.Pixel; Frame(Scene, new V3(1.0, 2.6, 0), 17.4, 5.4, 0, 12, 74, 78, 14, 14); Scene.Dots.Clear();
            screen.At = machine.Anchor("Screen"); screen.Text = !open ? "" : time < 0 ? $"`k = {Low}`" : $"`k = {(Terms == 0 ? Low : Low + Math.Max(0, Out - 1))}`";
            title.Visible = wanted.Length > 0; title.At = new V3(Left - 0.4 + title.Wide / 2, 3.2 + 26 * px, 0);
            for (int i = 0; i < Most; i++)
            {
                double x = Left + i * Gap, now = Math.Max(x, Mouth - Speed * (time - i * Every)); bool on = time >= 0 && time >= i * Every && i < Shown; int k = Low + i; double t = T(k);
                cards[i].Visible = i < wanted.Length; if (cards[i].Visible) { cards[i].Text = wanted[i].ToString(); cards[i].At = new V3(x, 3.2, 0); }
                crates[i].Visible = counts[i].Visible = ks[i].Visible = on; if (!on) continue;
                crates[i].At = new V3(now, 1.02, 0); counts[i].Text = Num(t); counts[i].At = new V3(now, 2.25, -0.2); counts[i].Colour = wanted.Length == 0 ? "0F172A" : Agrees(i) ? Count : First; ks[i].Text = open ? $"`k = {k}`" : ""; ks[i].At = new V3(now, 0.86 - (Scene.ScreenWide < 480 && i % 2 == 1 ? 17 * px : 0), -0.9);
                for (int j = 0; j < Math.Min(24, Math.Max(0, t)); j++) Scene.Dots.Add(new Dot { At = new V3(now - 0.42 + j % 4 * 0.28, 1.2 + j / 12 * 0.26 + 0.18, -0.26 + j / 4 % 3 * 0.26), Size = 0.155, Alpha = 1, Colour = j % 3 == 0 ? "F59A2B" : "E98A1F" });
            }
            if (Done && !told) { told = true; if (!free) Say(); }
        }

        void Say()
        {
            if (Fits) { Message = kept.Contains(round) ? "This order is right." : "Every crate agrees with its card. Record the order."; return; }
            if (Terms != wanted.Length) { Message = $"The machine made {Terms} {(Terms == 1 ? "crate" : "crates")}, and the order has {wanted.Length}. How many values does `k` have from {Low} to {High}?"; return; }
            int bad = Enumerable.Range(0, wanted.Length).First(i => !Agrees(i)); Message = bad == 0 ? $"Crate 1 is wrong. Put `k = {Low}` into your formula." : "The first crate is right, but a later one is wrong. What must happen each time that `k` goes up by 1?";
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the order first."; return null; }
            if (!Done || Setting != setting) { Message = "Start the machine first, and wait for the last crate."; return null; }
            if (!Fits) { Say(); return null; }
            if (!kept.Add(round)) { Message = "This order is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next order." : "All three orders are packed. Go to the questions.";
            return new Cell[] { round + 1, $"`{(Powers ? Sigma(Low, High, $"{Num(a.Value)} * {Num(r.Value)}^(k - 1)") : Sigma(Low, High, Line((int)p.Value, (int)q.Value)))}`", Terms, Oranges };
        }

        // ---- the questions
        Action Look(string say, int from, int to, int toP, int toQ, bool known = true, bool powers = false, bool run = true) => () =>
        { free = true; open = known; wanted = new int[0]; low.Set(from); top.Set(to); kind.Index = powers ? 1 : 0; if (powers) { a.Set(toP); r.Set(toQ); } else { p.Set(toP); q.Set(toQ); } setting = Setting; time = run ? 0 : -1; told = false; Message = say; };

        static long Sum(int p, int q, int from, int to) { long s = 0; for (int k = from; k <= to; k++) s += p * k + q; return s; }

        void Ask()
        {
            int c1 = 3 + Random.Next(4), c2 = 18 + Random.Next(15), cp = 2 + Random.Next(3), cq = 1 + Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "Number of terms", Marks = 1, Level = 1, Ask = $"How many terms does `{Sigma(c1, c2, Line(cp, cq))}` have?",
                Reply = Whole(c2 - c1 + 1), Slips = { new Slip { Code = "forgot-plus-1", Typed = () => (c2 - c1).ToString(), Help = "Try it with a short one: `k` from 3 to 5 is 3, 4 and 5. How many values is that?" }, new Slip { Code = "upper-value", Typed = () => c2.ToString(), Help = $"The counter does not start at 1. It starts at {c1}." } },
                Working = () => new[] { "number of terms `=` upper value `-` lower value `+ 1`", $"`{c2} - {c1} + 1 = {c2 - c1 + 1}`" },
                Show = Look($"Here `k` goes only from {c1} to {c1 + 3}. Count the crates, and compare with {c1 + 3} − {c1}.", c1, c1 + 3, cp, cq)
            });

            int sp = 2 + Random.Next(4), sq = Random.Next(2) == 0 ? -(1 + Random.Next(4)) : 1 + Random.Next(5), s1 = 2 + Random.Next(4); while (Sum(sp, sq, 1, s1 - 1) == 0) sq--; int sn = 20 + 2 * Random.Next(6), s2 = s1 + sn - 1, first = sp * s1 + sq; long ss = Sum(sp, sq, s1, s2);
            Questions.Add(new Question
            {
                Concept = "Sum in sigma notation", Marks = 3, Level = 2, Ask = $"Calculate `{Sigma(s1, s2, Line(sp, sq))}`.",
                Reply = Whole(ss), Slips = { new Slip { Code = "one-term-short", Typed = () => (ss - (sp * s2 + sq)).ToString(), Help = $"Count the terms again. From {s1} to {s2} there is one more than you used." }, new Slip { Code = "started-at-1", Typed = () => Sum(sp, sq, 1, s2).ToString(), Help = $"You started at `k = 1`. The lower value is {s1}." }, new Slip { Code = "a-from-k-1", Typed = () => (sn * (2 * (sp + sq) + (sn - 1) * sp) / 2).ToString(), Help = $"The number of terms is right. The first term is the one for `k = {s1}`." } },
                Working = () => new[] { $"`a = {sp}({s1}) {(sq > 0 ? "+" : "-")} {Math.Abs(sq)} = {first}` and `d = {sp}`", $"`n = {s2} - {s1} + 1 = {sn}`", $"`S_{sn} = {sn}/2 [2({first}) + {sn - 1}({sp})] = {ss}`" },
                Show = Look("These are the first four crates. What are `a` and `d`? Then count all the terms.", s1, s1 + 3, sp, sq, known: false)
            });

            int wd = 3 + Random.Next(4), wa = wd + 1 + Random.Next(5), wn = 14 + Random.Next(12), last = wa + (wn - 1) * wd;
            Questions.Add(new Question
            {
                Concept = "Write a series in sigma notation", Marks = 3, Level = 2, Ask = $"Write `{wa} + {wa + wd} + {wa + 2 * wd} + ... + {last}` in sigma notation. The counter starts at `k = 1`.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part", "Value" }, Rows = new[] { $"common difference `d` | [0]", "formula for `T_k` | [1]", "upper value | [2]" },
                    All = new[]
                    {
                        new Gap(wd.ToString(), wa.ToString(), (wa + wd).ToString()) { Help = "Subtract a term from the next one." }, new Gap($"`{Line(wd, wa - wd)}`", $"`{Line(wd, wa)}`", $"`{Line(wa, wd - wa)}`") { Help = $"Put `k = 1` into the formula. It must give {wa}." },
                        new Gap(wn.ToString(), (wn - 1).ToString(), last.ToString()) { Help = $"The upper value is the last value of `k`, and not the last term. For which `k` is `T_k = {last}`?" }
                    }
                },
                Why = $"`T_k = {Line(wd, wa - wd)}`, and `{Line(wd, wa - wd)} = {last}` gives `k = {wn}`. So the series is `{Sigma(1, wn, Line(wd, wa - wd))}`.",
                Show = Look("These are the first three crates. Which number is added each time?", 1, 3, wd, wa - wd, known: false), Prove = Look("With this formula the crates hold the terms of the series.", 1, 5, wd, wa - wd)
            });

            int hp = 2 + Random.Next(4), hq = 1 + Random.Next(5), hn = 8 + Random.Next(8), to = Random.Next(2) == 0 ? 0 : 3, by = 1 - to;
            Questions.Add(new Question
            {
                Concept = "The same series with another start", Marks = 2, Level = 3, Ask = $"`{Sigma(1, hn, Line(hp, hq))}` and `{Sigma(to, hn + to - 1, "T_k")}` are the same series. Determine the formula for `T_k` in the second one.",
                Reply = InN($"T_k = {Line(hp, hq + hp * by)}", "k"),
                Slips = { new Slip { Code = "same-formula", Typed = () => Line(hp, hq), Help = $"Put `k = {to}` into your formula. Does it give the first term, {hp + hq}?" }, new Slip { Code = "moved-the-wrong-way", Typed = () => Line(hp, hq - hp * by), Help = $"Test it: `k = {to}` must give the first term, {hp + hq}." } },
                Working = () => new[] { $"The first term is `{hp}(1) + {hq} = {hp + hq}`, and `d = {hp}`.", $"`{hp}({to}) + q = {hp + hq}`, so `q = {hq + hp * by}`", $"`T_k = {Line(hp, hq + hp * by)}`" },
                Show = Look($"These crates come from the first formula. The new counter calls the first crate `k = {to}`.", 1, 5, hp, hq), Prove = Look("Another counter and another formula, but the same crates.", to, to + 4, hp, hq + hp * by)
            });

            int ga = 2 + Random.Next(4), gr = 2 + Random.Next(2), gn = gr == 2 ? 8 + Random.Next(3) : 6 + Random.Next(2); long power = (long)Math.Pow(gr, gn), gs = ga * (power - 1) / (gr - 1);
            Questions.Add(new Question
            {
                Concept = "Geometric series in sigma notation", Marks = 3, Level = 2, Ask = $"Calculate `{Sigma(1, gn, $"{ga} * {gr}^(k - 1)")}`.",
                Reply = Whole(gs), Slips = { new Slip { Code = "last-term-only", Typed = () => (ga * power / gr).ToString(), Help = "That is only the last term. Add all the terms." }, new Slip { Code = "one-term-short", Typed = () => (ga * (power / gr - 1) / (gr - 1)).ToString(), Help = "The power in the sum formula is `n`, the number of terms, and not `n - 1`." } },
                Working = () => new[] { $"`a = {ga}`, `r = {gr}` and `n = {gn}`", $"`S_{gn} = ({ga}({gr}^{gn} - 1))/({gr} - 1)`", $"`S_{gn} = {gs}`" },
                Show = Look("These are the first four crates. What happens from one crate to the next?", 1, 4, ga, gr, true, true)
            });

            int up = 1 + Random.Next(3), uq = 2 + Random.Next(5), un = 7 + Random.Next(8); int S(int n) => up * n * n + uq * n; string total = Exact.Poly("n", up, uq, 0);
            Questions.Add(new Question
            {
                Concept = "A term from the sum", Marks = 2, Level = 3, Ask = $"The first `n` crates of another order hold `S_n = {total}` oranges together. How many oranges are in crate {un} alone?",
                Reply = Whole(S(un) - S(un - 1)),
                Slips = { new Slip { Code = "sum-for-term", Typed = () => S(un).ToString(), Help = $"That is all the oranges in crates 1 to {un}. Which crates must you take away?" }, new Slip { Code = "one-crate-late", Typed = () => (S(un + 1) - S(un)).ToString(), Help = $"That is crate {un + 1}. Take away the crates before crate {un}." } },
                Working = () => new[] { $"`T_{un} = S_{un} - S_{un - 1}`", $"`S_{un} = {S(un)}` and `S_{un - 1} = {S(un - 1)}`", $"`T_{un} = {S(un)} - {S(un - 1)} = {S(un) - S(un - 1)}`" },
                Show = Look("This is a different order. Watch the number of oranges at the top. By how much does it grow when crate 4 comes out?", 1, 4, 3, 2), Prove = Look($"This is the order, with `T_k = {Line(2 * up, uq - up)}`. Compare the total after each crate with `S_n = {total}`.", 1, 6, 2 * up, uq - up)
            });

            int ep = 2 + Random.Next(3), eq = 1 + Random.Next(4), e1 = 3 + Random.Next(3), e2 = e1 + 17 + 2 * Random.Next(3), en = e2 - e1, ea = ep * e1 + eq, es = en * (2 * ea + (en - 1) * ep) / 2;
            Questions.Add(new Question
            {
                Concept = "Find the mistake", Marks = 2, Level = 3, Ask = $"Sipho calculates `{Sigma(e1, e2, Line(ep, eq))}`. The first wrong line spoils the rest. Which line is it?", IsSolution = true,
                Options = new[] { $"`a = {ep}({e1}) + {eq} = {ea}`", $"`d = {ep}`", $"`n = {e2} - {e1} = {en}`", $"`S_{en} = {en}/2 [2({ea}) + {en - 1}({ep})]`", $"`S_{en} = {es}`" }, Right = 2,
                Why = $"From {e1} to {e2} there are `{e2} - {e1} + 1 = {en + 1}` terms. The lines after it use the wrong `n`, but their method is right.",
                Slips = { new Slip { Option = 0, Code = "first-term-is-right", Help = $"The first term is the one for `k = {e1}`. This line is right." }, new Slip { Option = 1, Code = "difference-is-right", Help = "When `k` goes up by 1, how much is added? This line is right." }, new Slip { Option = 3, Code = "carried-mistake", Help = "This line uses the numbers from the lines above it. Look for the first mistake." }, new Slip { Option = 4, Code = "carried-mistake", Help = "This line follows from the one above it. Look for the first mistake." } },
                Show = Look($"Test Sipho's lines with a short series: here `k` goes from {e1} to {e1 + 2}.", e1, e1 + 2, ep, eq)
            });
        }
    }
}
