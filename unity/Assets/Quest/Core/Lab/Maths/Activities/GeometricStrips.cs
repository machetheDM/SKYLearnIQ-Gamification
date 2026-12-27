using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// The terms of a geometric series are strips of cloth on a rail. A second rail holds the same series times r. When it slides one
    /// place to the right, equal strips hang next to each other. They cancel, and only a and ar^n are left: that is the proof of
    /// the sum. The strips hang down from y = 7, and the longest one is always 5,9 units long.
    /// </summary>
    public class GeometricStrips : MathsActivity
    {
        const double Slot = 1.5, Wide = 0.58, Rail = 7, High = 7.75, Longest = 5.9, Beam = 9.25; const int Most = 6;
        static readonly Fraction Half = new Fraction(1, 2), OneHalf = new Fraction(3, 2);
        static readonly (int a, Fraction r)[] Sets = { (2, 2), (64, Half), (32, OneHalf), (20, 1) };

        class Round { public int A, N; public Fraction R; public string Task, Goal; }
        Round[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider n, slide; LabChoice words, other; LabButton roll; Shape red, blue, amber, dots, ropes; Prop railOne, railTwo; Handle grip; readonly Sign[] one = new Sign[Most], two = new Sign[Most]; Sign nameOne, nameTwo;
        int a; Fraction r; bool free, asked, open = true, rolled; double fit; string built = "";      // free: this is not a round; asked: a question has set the scene

        public override string Id => "geometric-strips";
        public override string Title => "Strips that cancel";
        public override string Topic => MathsTopic.Patterns;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find a fast way to add the terms of a geometric series, and prove that `S_n = (a(r^n - 1))/(r - 1)`.";
        public override string[] Method => new[]
        {
            "The red strip and the blue strips are the terms of `S_n`. Each yellow strip is `r` times as long as the strip next to it at the start, so the yellow strips are `rS_n`.",
            "Drag the grip on the yellow rail to the right, until equal strips hang next to each other. The slider does the same.",
            "Roll up the equal pairs. Which two strips are left?",
            "Finish the three rounds. Work on paper first. Then change the words on the strips to `a` and `r`, and say why the formula is true."
        };
        public override string Model => "The scene is drawn smaller when the strips become longer, so compare the strips by the numbers under them. A real strip of cloth stretches a little when it hangs.";
        public override string[] DataSheet => new[] { "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, for `r != 1`" };

        int N => (int)n.Value; double S => slide.Value; bool Placed => Math.Abs(S - Math.Round(S)) < 1e-6; int Shift => (int)Math.Round(S);
        static Fraction Pow(Fraction r, int k) { Fraction p = 1; for (int i = 0; i < k; i++) p *= r; return p; }
        static Fraction Sum(Fraction a, Fraction r, int n) => r == 1 ? a * n : a * (Pow(r, n) - 1) / (r - 1);
        static string Say(Fraction v) => v.Low == 1 || v.Low > 8 ? v.ToString() : Num(v.Value, 3);
        static string Times(Fraction r, string what) => r.IsWhole ? r == 1 ? $"1 * {what}" : r + what : $"{r} {what}";
        bool Letters => words.Index == 1;
        string Name(int power) => !Letters ? Say(a * Pow(r, power)) : power == 0 ? "a" : power == 1 ? "ar" : $"ar^{power}";
        string Second => Letters ? $"rS_{N}" : Times(r, $"S_{N}");
        /// <summary>Does the strip in this place of the first row hang next to an equal strip of the second row?</summary>
        bool Pair(int place) => Placed && place >= 1 && place <= N && place - Shift >= 1 && place - Shift <= N && (Shift == 1 || r == 1);
        bool AnyPair => Enumerable.Range(1, N).Any(Pair);

        protected override void Build()
        {
            Scene.Room = "PatternsMarket"; railOne = Scene.Add("PatternsRail"); railTwo = Scene.Add("PatternsRail"); railTwo["Rail"].Colour = "E0A800";
            red = Scene.Shape(First); blue = Scene.Shape("3B82F6"); amber = Scene.Shape("FBBF24"); dots = Scene.Shape("FFFFFF"); ropes = Scene.Shape("8A6B4F");
            for (int i = 0; i < Most; i++) { one[i] = Scene.Label("", 0, 0, 0); two[i] = Scene.Label("", 0, 0, 0, 0.2, "92400E"); one[i].Colour = i == 0 ? First : Change; }
            nameOne = Scene.Label("", 0, 0, 0, 0.2, Change); nameTwo = Scene.Label("", 0, 0, 0, 0.2, "92400E"); nameOne.Pixels = nameTwo.Pixels = 15;

            n = Slider("n", "`n`: strips in each row", 2, Most, 1, 4); n.Enabled = () => !asked && (free || round > 0); n.Changed = Down;
            slide = Slider("slide", "Places that the yellow row moves to the right", 0, 2, 0.05, 0); slide.Changed = () => { Down(); if (!free && Shift == 1 && Placed) Message = "Equal strips hang next to each other now. Roll up the equal pairs."; }; slide.Format = v => Num(v, 2);
            grip = Scene.Handle("grip", "yellow row", V3.Zero, p => { double to = (p.X - Left) / Slot - N, near = Math.Round(to); slide.Set(Math.Abs(to - near) < 0.13 ? near : to); }, "E0A800");
            roll = Button("roll", "", Roll, true); roll.Text = () => rolled ? "Let the strips down again" : "Roll up the equal pairs";
            words = Choice("words", "Words on the strips", new[] { "Length in cm", "`a` and `r`" });
            other = Choice("other", "Strips", new[] { "The strips of round 3" }.Concat(Sets.Select(s => $"`{Row(Enumerable.Range(0, 3).Select(k => Say(s.a * Pow(s.r, k))))}`")).ToArray(), () =>
            {
                if (other.Index == 0) { Task(); return; } var s = Sets[other.Index - 1]; free = open = true; asked = false; a = s.a; r = s.r; slide.Set(0); n.Set(4); Down(); Message = r == 1 ? "All the strips are equally long, so `r = 1`. Slide, roll up, and look at what is left. Can the formula work here?" : "Slide the yellow row, and roll up the equal pairs.";
            }); other.Visible = () => kept.Count == 3 && !asked;
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Task, true).Visible = () => asked;

            Formula = Live;
            Read("Goal", () => asked ? "answer the question" : free ? "try other strips" : rounds[round].Goal);
            Read("All the strips of `S_n`", () => Known ? $"{Say(Sum(a, r, N))} cm" : "?");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`a`", "cm", 0), new Column("`r`", "", 1), new Column("`n`", "", 0), new Column("`ar^n`", "cm", 1), new Column("`S_n`", "cm", 1) };
            MakeRounds(); Task(); Ask();
        }

        bool Known => free ? open : kept.Contains(round);

        string Live()
        {
            if (!open) return "`S_n = ?`"; string f = Ink(InkFirst, Name(0)), l = Ink(InkSum, Name(N)), row = $"S_{N}";
            if (rolled && Shift == 0) return $"`{Second} - {row} = 0`";
            if (rolled) return r.Value < 1 && !Letters ? $"`{row} - {Second} = {f} - {l}`" : $"`{Second} - {row} = {l} - {f}{(r == 1 && !Letters ? " = 0" : "")}`";
            return S < 0.5 ? $"`{row} = {f} + {string.Join(" + ", Enumerable.Range(1, N - 1).Select(k => Ink(InkChange, Name(k))))}`" : $"`{Second} = {string.Join(" + ", Enumerable.Range(1, N).Select(k => Ink(InkSum, Name(k))))}`";
        }

        void MakeRounds()
        {
            Round x = new Round { A = new[] { 2, 3, 5 }[Random.Next(3)], R = 2, N = 4 + Random.Next(2) }, y = new Round { A = new[] { 64, 96, 160 }[Random.Next(3)], R = Half }, z = new Round { A = 32 * (1 + Random.Next(2)), R = OneHalf, N = 4 + Random.Next(2) };
            y.N = y.A == 64 ? 4 + Random.Next(3) : 4 + Random.Next(2); string end = Say(y.A * Pow(Half, y.N)), all = Say(Sum(z.A, z.R, z.N));
            x.Task = $"Round 1. The red and blue strips are `S_{x.N}`. The yellow strips are `2S_{x.N}`: each one is twice as long. Slide the yellow row until equal strips hang next to each other. Then roll up the equal pairs."; x.Goal = "only two strips left";
            y.Task = $"Round 2. Strip 1 is {y.A} cm, and each next strip is half as long. After you roll up the equal pairs, the two strips that are left must be {y.A} cm and {end} cm. How many strips must hang in each row?"; y.Goal = $"{y.A} cm and {end} cm left";
            z.Task = $"Round 3. Strip 1 is {z.A} cm, and `r = 3/2`. The red and blue strips must be {all} cm long together. How many strips? Work it out with the two strips that are left."; z.Goal = $"`S_n = {all}` cm";
            rounds = new[] { x, y, z };
        }

        void Task()
        {
            var t = rounds[round]; bool done = kept.Contains(round); free = asked = false; open = true; other.Index = 0; words.Index = 0; a = t.A; r = t.R; n.Set(done || round == 0 ? t.N : 3); slide.Set(done ? 1 : 0); Down(); if (done) { rolled = true; fit = 1; }
            Message = done && round == 2 ? "All three rounds are done. Answer the questions, or choose other strips." : t.Task;
        }

        void Down() { rolled = false; fit = 0; }

        void Roll()
        {
            if (rolled) { rolled = false; return; }
            if (!AnyPair) { Message = "A pair may only go when the two strips hang next to each other and are equally long. Slide the yellow row first."; return; }
            rolled = true; Message = Shift == 0 ? "Every strip has a partner, so nothing is left." : r == 1 ? "The two strips that are left are equal too. So `S_n - S_n = 0`, and that does not tell us the sum. When `r = 1`, just multiply: `S_n = na`." : "Every pair is gone. Only the first strip of `S_n` and the last yellow strip are left.";
            if (!free && !kept.Contains(round) && N == rounds[round].N && round < 2) Message += " Record it.";
        }

        // ---- the scene
        double Left => -(N + 1) * Slot / 2;                                                    // where place 1 starts
        double Length(int power) => Longest * (a * Pow(r, power)).Value / Math.Max(a, (a * Pow(r, N)).Value);
        double X(bool second, int k) => Left + (second ? S + k - 1 : k - 1) * Slot + (second ? 1.06 : 0.44);

        void Hang()
        {
            string key = $"{a} {r} {N} {S} {fit}"; if (key == built) return; built = key;
            PatternsMesh first = new PatternsMesh(), next = new PatternsMesh(), copy = new PatternsMesh(), white = new PatternsMesh(), cord = new PatternsMesh();
            void Strip(PatternsMesh m, double x, double z, double length, bool pair)
            {
                double up = pair ? Smooth(fit) : 0, now = length * (1 - up);
                if (up > 0) m.Box(new V3(x, Rail - 0.1, z), new V3(Wide, 0.1 + 0.14 * up, 0.1 + 0.14 * up), true);
                if (now < 0.02) return; m.Box(new V3(x, Rail - now / 2, z), new V3(Wide, now, 0.05), true);
                for (int i = 0; 0.3 + i * 0.32 < now - 0.12; i++) white.Box(new V3(x + (i % 2 == 0 ? -0.13 : 0.13), Rail - 0.3 - i * 0.32, z - 0.03), new V3(0.09, 0.09, 0.02));
            }
            for (int k = 1; k <= N; k++)
            {
                Strip(k == 1 ? first : next, X(false, k), 0, Length(k - 1), Pair(k)); Strip(copy, X(true, k), -0.3, Length(k), Pair(k + Shift));
                cord.Box(new V3(X(true, k), (Rail + High) / 2, -0.3), new V3(0.04, High - Rail, 0.04));
            }
            foreach (int side in new[] { 0, 1 }) { cord.Box(new V3(Left + side * N * Slot + (side == 0 ? 0.2 : -0.2), (Rail + Beam) / 2, 0.05), new V3(0.04, Beam - Rail, 0.04)); cord.Box(new V3(Left + (S + side * N) * Slot + (side == 0 ? 0.75 : -0.25), (High + Beam) / 2, -0.25), new V3(0.04, Beam - High, 0.04)); }
            first.Into(red); next.Into(blue); copy.Into(amber); white.Into(dots); cord.Into(ropes);
        }

        protected override void Tick(double dt)
        {
            fit = dt <= 0 ? (rolled ? 1 : 0) : Math.Min(1, Math.Max(0, fit + (rolled ? dt : -dt) / 1.2)); Hang();
            double wide = (N + 1.4 + Math.Max(0, S - 1)) * Slot, middle = Math.Max(0, S - 1) * Slot / 2;
            Frame(Scene, new V3(middle - 0.1, 4.5, 0), wide, 7.6, 0, 3, 70, 66, 30, 36); Scene.LowPitch = 0; Scene.HighPitch = 40;
            double px = Scene.Pixel, letters = Math.Max(10, Math.Min(15, Slot / 2 / px * 0.46));
            railOne.At = new V3(Left + N * Slot / 2, Rail, 0); railTwo.At = new V3(Left + (S + N / 2.0) * Slot + 0.25, High, -0.3); railOne["Rail"].Scale = railTwo["Rail"].Scale = new V3((N * Slot + 0.1) / 11.4, 1, 1);
            for (int k = 1; k <= Most; k++) foreach (bool second in new[] { false, true })
            {
                var s = (second ? two : one)[k - 1]; bool pair = Pair(second ? k + Shift : k); s.Visible = k <= N && !(pair && fit > 0); if (!s.Visible) continue;
                int power = second ? k : k - 1; s.Text = Letters ? $"`{Name(power)}`" : Name(power); s.Pixels = letters; s.At = new V3(X(second, k), Rail - Length(power) - 12 * px, second ? -0.35 : -0.1);
            }
            nameOne.Text = $"`S_{N}`"; nameTwo.Text = $"`{Second}`"; nameOne.At = new V3(Left - 6 * px - nameOne.Wide / 2, Math.Min(Rail, High - (Letters || r.IsWhole ? 25 : 33) * px), -0.1); nameTwo.At = new V3(Left + S * Slot + 0.2 - 6 * px - nameTwo.Wide / 2, High, -0.35);
            grip.At = new V3(Left + (S + N) * Slot, High, -0.45);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the round first."; return null; }
            var t = rounds[round]; if (!rolled) { Message = "Slide the yellow row, and roll up the equal pairs before you record."; return null; }
            if (N != t.N) { Fraction off = Sum(a, r, N) - Sum(t.A, t.R, t.N); Message = round == 1 ? $"The yellow strip that is left must be {Say(a * Pow(r, t.N))} cm long. Now it is {Say(a * Pow(r, N))} cm." : $"The strips of `S_n` are together {Say(off.Top < 0 ? -off : off)} cm too {(off.Top > 0 ? "long" : "short")}."; return null; }
            if (!kept.Add(round)) { Message = "This round is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions, or choose other strips."; Fraction end = a * Pow(r, N);
            return new Cell[] { round + 1, a, r.Value, N, end.Value, Sum(a, r, N).Value };
        }

        // ---- the questions
        Action Look(string say, int toA, Fraction toR, int toN, int places = 0, bool up = false, bool letters = false, bool known = true) => () =>
        { free = asked = true; open = known; a = toA; r = toR; n.Set(toN); slide.Set(places); words.Index = letters ? 1 : 0; Down(); rolled = up; Message = say; };

        void Ask()
        {
            int la = 2 + Random.Next(5), ln = 7 + Random.Next(3); long Power(long b, int k) => Pow(b, k).Top; long left = la * Power(3, ln) - la;
            Questions.Add(new Question
            {
                Concept = "The terms that are left", Marks = 2, Level = 2, Ask = $"A geometric series starts with {la} and has `r = 3`. It has {ln} terms. Calculate `3S_{ln} - S_{ln}` without adding all the terms.",
                Reply = Whole(left), Slips =
                {
                    new Slip { Code = "last-term-of-s", Typed = () => (la * Power(3, ln - 1) - la).ToString(), Help = $"The last term of `S_{ln}` has a partner. Which term of `3S_{ln}` has no partner?" },
                    new Slip { Code = "forgot-first", Typed = () => (la * Power(3, ln)).ToString(), Help = $"One term of `S_{ln}` has no partner either. Take it away too." },
                    new Slip { Code = "gave-sum", Typed = () => (left / 2).ToString(), Help = $"That is `S_{ln}`. The question asks for `3S_{ln} - S_{ln}`, which is `2S_{ln}`." }
                },
                Working = () => new[] { $"`3S_{ln} - S_{ln} = ar^{ln} - a`, because all the other terms cancel", $"`= {la}(3)^{ln} - {la} = {left}`" },
                Show = Look("These are only the first 3 strips of each row. Slide the yellow row. Which strips have no partner?", la, 3, 3, known: false), Prove = Look($"With 3 strips, `a` and `ar^3` are left. With {ln} strips, `a` and `ar^{ln}` are left.", la, 3, 3, 1, true)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the sum of a geometric series", Marks = 4, Level = 1, Ask = "Prove that `S_n = (a(r^n - 1))/(r - 1)`, where `r != 1`. Put the lines of the proof in the right order. Leave out the lines with a mistake.",
                Steps = new Steps
                {
                    Lines = new[] { "`S_n = a + ar + ar^2 + ... + ar^(n - 1)`", "`rS_n = ar + ar^2 + ... + ar^(n - 1) + ar^n`", "`rS_n - S_n = ar^n - a`", "`S_n (r - 1) = a(r^n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`" },
                    Extra = new[] { "`S_n = a + ar + ar^2 + ... + ar^n`", "`rS_n - S_n = ar^(n - 1) - a`" }
                },
                Why = "Write the sum. Multiply every term by `r`, and write equal terms under each other. Subtract: all the terms cancel, except `ar^n` and `a`. Take out the common factors `S_n` and `a`. Then divide by `r - 1`, which is allowed because `r != 1`. You may also write `S_n - rS_n = a - ar^n`. Then you get `S_n = (a(1 - r^n))/(1 - r)`, which is the same.",
                Show = Look("The strips are the terms of `S_n` and of `rS_n`, for `n = 4`. What do you do with the two rows?", 16, OneHalf, 4, letters: true, known: false), Prove = Look("Only `ar^n` and `a` are left. Here `n = 4`.", 16, OneHalf, 4, 1, true, true)
            });
            Questions.Add(new Question
            {
                Concept = "Why r may not be 1", Marks = 1, Level = 1, Ask = "For which value of `r` can you not use this formula, and why?",
                Options = new[] { "`r = 1`, because you may not divide by `r - 1 = 0`", "`r < 0`, because a length can't be negative", "`r > 1`, because the terms become larger and larger", "`r < 1`, because `r - 1` is negative" },
                Why = "The last step of the proof divides by `r - 1`. If `r = 1`, that is 0. But then every term is `a`, and the sum is easy: `S_n = a + a + ... + a = na`. For all other values of `r`, also negative ones, the formula works.",
                Show = Look("Read the last two lines of the proof again. Which step is not always allowed?", 32, OneHalf, 4, letters: true, known: false), Prove = Look("Here `r = 1`. The strips that are left are equal, so we get `0 = 0` and not the sum. But `S_4 = 4 * 20 = 80`.", 20, 1, 4, 1, true)
            });
            int sa = 3 + Random.Next(5), sr = -2 - Random.Next(2), sn = 2 * (4 + Random.Next(2)); long top = sa * (Power(sr, sn) - 1) / (sr - 1);
            Questions.Add(new Question
            {
                Concept = "Sum of a geometric series", Marks = 2, Level = 2, Ask = $"Calculate the sum of the first {sn} terms of the geometric series `{Series(Enumerable.Range(0, 4).Select(k => sa * Pow(sr, k)))}`",
                Reply = Whole(top), Slips =
                {
                    new Slip { Code = "no-brackets", Typed = () => new Fraction(sa * (-Power(sr, sn) - 1), sr - 1).ToString(), Help = $"Put `r` in brackets: `({sr})^{sn}`. Is the answer of an even power positive or negative?" },
                    new Slip { Code = "n-minus-1", Typed = () => new Fraction(sa * (Power(sr, sn - 1) - 1), sr - 1).ToString(), Help = "The power in the formula for `S_n` is `n`. In `T_n` it is `n - 1`." },
                    new Slip { Code = "gave-term", Typed = () => (sa * Power(sr, sn - 1)).ToString(), Help = $"That is `T_{sn}`, one term. The question asks for the sum of {sn} terms." }
                },
                Working = () => new[] { $"`a = {sa}` and `r = {sr}`", $"`S_{sn} = ({sa}[({sr})^{sn} - 1])/({sr} - 1)`", $"`S_{sn} = {top}`" },
                Show = Look("These strips have `r = 2`, but the same formula works for a negative `r`. Find `r` first: divide a term by the one before it.", 3, 2, 4, 1, known: false)
            });
            int fr = 2 + Random.Next(2), fa = 3 + Random.Next(5), fn = fr == 2 ? 8 + Random.Next(5) : 6 + Random.Next(4); if (fa == la) fa++; long fs = fa * (Power(fr, fn) - 1) / (fr - 1), full = Power(fr, fn);
            Questions.Add(new Question
            {
                Concept = "Number of terms from the sum", Marks = 3, Level = 3, Ask = $"`{Series(Enumerable.Range(0, 3).Select(k => fa * Pow(fr, k)))}` is a geometric series. The sum of the first `n` terms is {Num(fs)}. Calculate `n`.",
                Reply = Whole(fn), Slips = { new Slip { Code = "n-minus-1", Typed = () => (fn + 1).ToString(), Help = "Test your answer in the formula. Is the power in `S_n` equal to `n` or to `n - 1`?" }, new Slip { Code = "gave-power", Typed = () => full.ToString(), Help = $"That is `{fr}^n`. Now find the power `n`." } },
                Working = () => new[] { $"`({fa}({fr}^n - 1))/({fr} - 1) = {fs}`", $"`{fr}^n = {full}`", $"`n = log_({fr}) ({full}) = {fn}`" },
                Show = Look($"With 3 strips in each row, `a` and `ar^3` are left. Use `n` strips, and put `S_n` equal to {Num(fs)}.", fa, fr, 3, 1, true, true, false)
            });
            int ca, part, metres; double real; do { ca = 5 * (4 + Random.Next(5)); part = 5 * (2 + Random.Next(3)); metres = 10 + Random.Next(21); real = Math.Log(1 + metres * 100.0 * part / 100 / ca) / Math.Log(1 + part / 100.0); } while (real - Math.Floor(real) < 0.15 || real - Math.Floor(real) > 0.85);
            int cn = (int)Math.Floor(real); string cr = Num(1 + part / 100.0); double reach = 1 + metres * 1.0 * part / ca;
            Questions.Add(new Question
            {
                Concept = "A sum in a real situation", Marks = 4, Level = 3, Ask = $"Zanele cuts strips from a roll of cloth that is {metres} m long. Strip 1 is {ca} cm long, and each next strip is {part}% longer than the one before it. How many strips can Zanele cut?",
                Reply = Whole(cn), Slips =
                {
                    new Slip { Code = "rounded-up", Typed = () => (cn + 1).ToString(), Help = "Test your answer. Is there enough cloth for the last strip?" },
                    new Slip { Code = "equal-strips", Typed = () => (metres * 100 / ca).ToString(), Help = "The strips are not equally long. Each one is longer than the one before it." },
                    new Slip { Code = "not-rounded", Typed = () => Num(real, 2), Help = "Your calculation is good. But how many whole strips is that?" }
                },
                Working = () => new[] { $"`a = {ca}` and `r = 1 + {Num(part / 100.0)} = {cr}`. The roll is {Num(metres * 100)} cm.", $"`({ca}({cr}^n - 1))/({cr} - 1) <= {metres * 100}`", $"`{cr}^n <= {Num(reach, 4)}`", $"`n <= log_({cr}) ({Num(reach, 4)}) = {Num(real, 2)}`, so Zanele can cut {cn} strips" },
                Show = Look("Each strip is longer than the one before it. Is the length of the roll one term, or the sum of the terms? Use the same unit for all the lengths.", 32, OneHalf, 4, known: false)
            });
        }
    }
}
