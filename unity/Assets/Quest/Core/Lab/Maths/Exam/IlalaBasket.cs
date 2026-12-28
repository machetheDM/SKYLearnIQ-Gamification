using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A basket is one long coil. Its rounds get longer by the same number of stitches, because every round lies one width of the coil further out:
    /// an arithmetic sequence. The rounds can open into straight strips, and a copy that runs backwards makes them a rectangle, which is the proof of
    /// the sum. The strips of palm are rinsed in jars of water, and the dye in the jars is a geometric sequence. Until a question is closed, the scene
    /// only shows an example basket and example jars, so that nobody can read an answer from it.
    /// </summary>
    public class IlalaBasket : MathsProblem
    {
        const int Example = 8, Tubs = 10; const double Wide = 11.4, Tall = 4.2; const string Red = "DC2626", Blue = "2563EB", Yellow = "FBBF24", Dye = "C2410C", Limit = "047857";
        static readonly (int top, int low)[] Ratios = { (3, 5), (4, 5), (3, 4), (2, 3), (7, 10) };
        // Basket A: first round a, difference d, and the rounds p and q in the text. Basket B: S_n = half/2 n² + more/2 n, with last rounds. The dye: whole mg, ratio r, first jar one, and jar under is the first with less than few mg.
        int a, d, p, q, half, more, last, whole, one, few, under; Fraction r;
        LabSlider n, step, part; LabChoice view; readonly Shape[] stitches = new Shape[6]; Shape rings, glass, water, second, line; readonly Sign[] names = new Sign[2 * Tubs + 2]; Question sum, ratio;
        int mode; double open, copy; bool strips; string say, built = "";     // mode: 0 the learner's own look, 1 the proof, 2 two rounds of basket A, 3 all of basket A, 4 the last round of a basket, 5 the two rows of jars, 6 the last jars, 7 the first jars of the text

        public override string Id => "exam-patterns-two-facts";
        public override string Title => "The basket of palm leaves";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "A basket grows round by round, and dye washes out jar by jar. Prove a formula for a sum, and find a whole sequence from only two facts.";
        public override string[] Problem => new[]
        {
            "Nomcebo lives near Hlabisa in KwaZulu-Natal. She makes baskets from strips of palm leaf. She sews one long coil round and round. In each basket, every round has the same number of stitches more than the round before it.",
            $"Basket A has {T(p)} stitches in round {p}, and {T(q)} stitches in round {q}. `T_n` is the number of stitches in round `n`.",
            $"Before she sews, Nomcebo dyes the strips. There is {Num(whole)} mg of loose dye on them. She rinses them again and again, each time in a new jar of clean water. The masses of dye in the jars form a geometric sequence. If she could go on forever, all the loose dye would come out: `S_oo = {Num(whole)}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2021 P1, question 3.2", "NSC May/June 2022 P1, question 2.1", "NSC May/June 2024 P1, question 3.2", "NSC November 2019 P1, question 2.2" };
        public override string Model => "Real stitches are not all equally long, so the number of stitches in a real round can be one or two more or less. A real basket has many more stitches than this one. In the scene, the height of the colour shows the mass of the dye in a jar.";
        public override string[] DataSheet => new[] { "`T_n = a + (n - 1)d`", "`S_n = n/2 [2a + (n - 1)d]`", "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`", "`S_oo = a/(1 - r)`, `-1 < r < 1`" };

        int T(int i) => a + (i - 1) * d; int SumB(int i) => (half * i * i + more * i) / 2; int TermB(int i) => half * i + (more - half) / 2; int RoundB(int i) => Example + (i - 1) * (int)step.Value;
        double Jar(int i) => one * Math.Pow(r.Value, i - 1); int Seen(int i) => mode is 2 or 3 ? T(i) : RoundB(i); int Rounds => mode switch { 1 => 6, 2 => q, 3 => q, 4 => 6, _ => (int)n.Value }; bool Jars => mode == 0 ? view.Index == 1 : mode >= 5;

        protected override void Build()
        {
            do { a = 9 + Random.Next(8); d = 5 + Random.Next(5); p = 3 + Random.Next(3); q = p + 4 + Random.Next(3); } while (a < d || a > 2.2 * d);
            do { half = 5 + Random.Next(4); more = 2 * Random.Next(9) + half % 2; last = 12 + Random.Next(7); } while ((half + more) / 2 < half || (half + more) / 2 > 2 * half || TermB(1) == a || half == d);
            double real; do
            {
                var (top, low) = Ratios[Random.Next(Ratios.Length)]; r = new Fraction(top, low); whole = low * low * (low == 10 ? 2 + Random.Next(7) : low == 5 ? 10 + 2 * Random.Next(13) : 20 + 5 * Random.Next(13)); one = (int)(whole * (1 - r)).Value; few = new[] { 1, 2, 5, 10 }[Random.Next(4)];
                real = Math.Log((double)few / one) / Math.Log(r.Value); under = (int)Math.Floor(real) + 2;
            } while (whole % 10 != 0 || whole > 960 || one == 100 || real - Math.Floor(real) < 0.12 || real - Math.Floor(real) > 0.88 || under < 7 || under == few);

            Scene.Room = "ProbabilityExamCraftTable"; rings = Scene.Shape("CBB994"); for (int i = 0; i < 6; i++) stitches[i] = Scene.Shape(new[] { "E3BE7A", "7C3F1D", Red, Blue, Yellow, "F97316" }[i]);
            water = Scene.Shape(Dye); second = Scene.Shape("F59E0B"); line = Scene.Shape(Limit); glass = Scene.Shape("BFDBFE", 0.28); for (int i = 0; i < names.Length; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 13; }
            view = Choice("view", "Look at", new[] { "An example basket", "Example jars" }, () => { Rest(); Message = view.Index == 0 ? "This is an example, and not basket A. Change it, and open the rounds into straight strips." : "This is an example with 100 mg in the first jar. Change `r`. When does the dye go down fast?"; });
            n = Slider("n", "Rounds or jars, `n`", 1, 9, 1, 5, "", Rest); step = Slider("d", "More stitches in each round, `d`", 4, 9, 1, 6, "", Rest); step.Visible = () => !Jars; part = Slider("r", "The ratio of the jars, `r`", 0.3, 0.9, 0.05, 0.5, "", Rest); part.Visible = () => Jars;
            var button = Button("open", "", () => { bool on = !strips; Rest(); strips = on; Message = on ? "Each strip is one round. Red is the first round, and blue is what the later rounds have more." : "The strips are rounds of the basket again."; }, true); button.Text = () => strips ? "Close the strips into a basket" : "Open the rounds into straight strips"; button.Visible = () => !Jars; Ask();
            Read("`n`", () => mode == 0 ? $"{n.Value}" : "–"); Read("`T_n`", () => mode > 0 ? "–" : Jars ? $"{Num(Small((int)n.Value), 2)} mg" : $"{RoundB((int)n.Value)} stitches");
            Formula = () => say ?? (Jars ? $"`T_{n.Value} = 100 * {Ink(InkChange, $"({Num(part.Value, 2)})")}^{n.Value - 1} = {Ink(InkSum, Num(Small((int)n.Value), 2))}`" : $"`T_{n.Value} = {Ink(InkFirst, Example)} + ({n.Value} - 1)({Ink(InkChange, step.Value)}) = {RoundB((int)n.Value)}`");
            Message = "This is an example, and not basket A. Change it, and open the rounds into straight strips.";
        }
        double Small(int i) => 100 * Math.Pow(part.Value, i - 1);
        void Rest() { mode = 0; say = null; strips = false; }

        protected override void Pose(double dt)
        {
            double goal = strips ? 1 : 0, two = mode == 1 ? 1 : 0; if (dt <= 0) { open = goal; copy = two; } else { open += Math.Max(-dt / 1.3, Math.Min(dt / 1.3, goal - open)); copy = two == 0 ? 0 : Math.Min(1, copy + (open < 1 ? 0 : dt / 1.3)); }
            foreach (var s in names) s.Visible = false; bool jars = Jars; rings.Visible = !jars; foreach (var s in stitches) s.Visible = !jars; glass.Visible = water.Visible = jars; second.Visible = mode == 5; line.Visible = mode == 6; if (jars) Shelf(); else Basket();
        }
        void Name(int i, string text, V3 at, string colour = "0F172A") { var s = names[i]; s.Text = text; s.At = at; s.Colour = colour; s.Visible = text != ""; }

        // ---- the basket. A round is a strip that bends: its curve goes from 1/radius to 0. One stitch is as long as it is in every round.
        void Basket()
        {
            int many = Rounds, now = many; double more = (Seen(2) - Seen(1)), first = Seen(1), flat = Smooth(open), stitch = 2 * Math.PI / more; double Radius(int i) => i - 1 + first / more; double edge = Radius(many) + 0.5, full = flat > 0 && mode == 1 ? 2 * first + (many - 1) * more : Seen(many);
            double w = full * stitch, stretch = Math.Max(1, Math.Min(3, w * 0.42 / (many * 1.5))), row = 1.5 * stretch, h = many * row; double Mix(double x, double y) => x + (y - x) * flat; bool phone = Scene.ScreenWide < 480; double unit = 10 / Mix(2 * edge, Math.Max(w, h * 1.9)); V3 At(double x, double y, double z) => new V3(x, y, z) * unit;
            string key = FormattableString.Invariant($"{mode} {many} {more} {flat:0.000} {copy:0.000}");
            if (key != built)
            {
                built = key; double deep = Mix(1, stretch); var mesh = new PatternsMesh[6]; for (int i = 0; i < 6; i++) mesh[i] = new PatternsMesh(); var plain = new PatternsMesh();
                for (int i = 1; i <= many; i++)
                {
                    int count = Seen(i); double length = count * stitch, bend = (1 - flat) / Radius(i), x0 = Mix(0, -w / 2 + length / 2), z0 = Mix(-Radius(i), ((many + 1) / 2.0 - i) * row), y0 = Mix(0.12 * Math.Pow(i - 1, 1.35), 0); bool grey = mode == 2 && i != p && i != q || mode == 4 && i < many;
                    // Grey rounds have no stitches to count. A ring of 60 flat pieces is enough.
                    int pieces = grey ? 60 : count; double wide = length / pieces;
                    for (int k = 0; k < pieces; k++)
                    {
                        double s = (k + 0.5) * wide - length / 2, turn = bend * s, x = bend < 1e-6 ? s : Math.Sin(turn) / bend, z = bend < 1e-6 ? 0 : (1 - Math.Cos(turn)) / bend, c = Math.Cos(turn), e = Math.Sin(turn);
                        var to = grey ? plain : mesh[mode == 2 || mode == 4 ? 5 - k % 2 : flat > 0.5 ? k < first ? 2 : 3 : k % 2]; to.To = v => At(x0 + x + v.X * c - v.Z * e, y0 + v.Y, z0 + z + v.X * e + v.Z * c);
                        to.Box(new V3(0, 0.3, 0), new V3(wide * (grey ? 1.02 : 0.84), 0.6, 0.86 * deep));
                    }
                    if (mode == 1 && copy > 0) for (int k = 0; k < Seen(many + 1 - i); k++) { double x = -w / 2 + length + (k + 0.5) * stitch + (1 - Smooth(copy)) * w * 0.8; mesh[4].To = v => At(x + v.X, v.Y, z0 + v.Z); mesh[4].Box(new V3(0, 0.3, 0), new V3(stitch * 0.84, 0.6, 0.86 * deep)); }
                }
                for (int i = 0; i < 6; i++) mesh[i].Into(stitches[i]); plain.Into(rings);
            }
            double pitch = Mix(58, 76), tilt = pitch * Math.PI / 180, high = Mix(2 * edge * Math.Sin(tilt) + 2, h) * unit, side = mode == 1 ? 0 : 1.2; V3 middle = At(0, 0.2, 0); Frame(Scene, middle, Mix(2 * edge, w) * unit + 0.6 + side * flat, high + 0.5, 0, pitch, 70, 66); Scene.LowPitch = 12; Scene.HighPitch = 88;
            double px = Scene.Pixel; string Stitches(int i) => phone ? $"{Seen(i)}" : $"round {i}: {Seen(i)}";
            if (flat > 0.99) for (int i = 1; i <= many && i <= names.Length; i++) { if (mode == 1) { if (i == 1 || i == many) Name(i - 1, i == 1 ? "`a`" : "`l = a + (n - 1)d`", At(-w / 2 + Seen(i) * stitch / 2, 0.7, ((many + 1) / 2.0 - i) * row)); } else Name(i - 1, $"{Seen(i)}", At(-w / 2 + Seen(i) * stitch, 0.4, ((many + 1) / 2.0 - i) * row) + new V3(16 * px, 0, 0)); }
            else if (flat < 0.01 && mode == 2) { Name(0, Stitches(p), At(0, 1.2, -Radius(p))); Name(1, Stitches(q), At(0, 1.2, -Radius(q))); }
            else if (flat < 0.01 && mode == 4) { Name(0, "the last round", At(0, 1.2, -Radius(many)), "9A3412"); Name(1, "all the rounds before it", At(0, 1.2, Radius(many - 2) * 0.55)); }
            else if (flat < 0.01) Name(0, Stitches(now), At(0, 1.2, -Radius(now)));
        }

        // ---- the jars, in a row. In mode 5 a second row stands in front: every mass times r, one place further on.
        void Shelf()
        {
            bool pair = mode == 5, end = mode >= 6; int count = pair ? 6 : end ? 6 : (int)n.Value, from = mode == 6 ? under - 4 : 1, slots = pair || end ? 6 : 9; double slot = Wide / slots, thick = Math.Min(0.5, slot * 0.34), tall = pair ? 1.9 : Tall, px = Scene.Pixel;
            double X(int k) => -Wide / 2 + (k + 0.5) * slot; double scale = end ? 0.92 * tall / Jar(from) : tall * 0.95 / (pair ? 1 : 100); double Mass(int k) => pair ? Math.Pow(0.75, k) : end ? Jar(from + k) : Small(k + 1); double Row(int row) => pair ? row == 0 ? 2.55 : 0 : 0;
            var jars = new List<(double x, double y, double low, double high)>(); var back = new List<(double x, double y, double low, double high)>(); var front = new List<(double x, double y, double low, double high)>();
            // S_n has the terms 1 to 5, and rS_n the terms 2 to 6. Those are the same masses, so they stand above each other.
            for (int k = 0; k < count; k++) { if (!pair || k < 5) { jars.Add((X(k), Row(0), 0, tall)); back.Add((X(k), Row(0), 0.03, Math.Max(0.05, Mass(k) * scale))); } if (pair && k > 0) { jars.Add((X(k), Row(1), 0, tall)); front.Add((X(k), Row(1), 0.03, Mass(k) * scale)); } }
            string key = FormattableString.Invariant($"jars {mode} {count} {part.Value} {pair && ratioLine}"); if (key != built) { built = key; if (pair && ratioLine) { back = back.Take(1).ToList(); front = front.Skip(4).ToList(); } Cylinders(glass, jars, thick); Cylinders(water, back, thick * 0.88); Cylinders(second, front, thick * 0.88); double y = few * scale; line.Boxes(new[] { (new V3(-Wide / 2, y - 0.02, -thick - 0.06), new V3(Wide / 2, y + 0.02, -thick - 0.02)) }); }
            double high = pair ? 4.6 : Tall; Frame(Scene, new V3(0, high / 2, 0), Wide + 0.2, high + 1.3, 0, 7, 72, 66); Scene.LowPitch = 0; Scene.HighPitch = 60; px = Scene.Pixel; bool phone = Scene.ScreenWide < 480;
            for (int k = 0; k < count; k++)
            {
                V3 Over(int row, double up) => new V3(X(k), Row(row) + up, -thick - 0.1); string power(int e) => e == 0 ? "`a`" : e == 1 ? "`ar`" : $"`ar^{(e == 4 ? "(n-1)" : e == 5 ? "n" : e.ToString())}`";
                if (pair) { if (k < 5) Name(k, k == 3 ? "..." : power(k), Over(0, tall * 0.5)); if (k > 0) Name(6 + k, k == 3 ? "..." : power(k), Over(1, tall * 0.5)); }
                else { bool know = end && sumsDone; string mass = end ? know ? $"{Num(Mass(k), 2)}" : "" : Num(Mass(k), slot > 60 * px ? 1 : 0); Name(k, mass, new V3(X(k), Math.Max(0.05, Mass(k) * scale) + 15 * px, -thick - 0.1), "9A3412"); Name(Tubs + k, end && !know ? "?" : phone ? $"{from + k}" : $"jar {from + k}", new V3(X(k), -15 * px, -thick - 0.1), "334155"); }
            }
            if (pair) { Name(5, "`S_n`", new V3(X(5), Row(0) + tall * 0.5, 0), "9A3412"); Name(6, "`rS_n`", new V3(X(0), Row(1) + tall * 0.5, 0), "9A3412"); }
            if (mode == 6) Name(2 * Tubs, $"{few} mg", new V3(X(0), few * scale + 14 * px, -thick - 0.1), Limit);
        }
        bool ratioLine, sumsDone;                                 // the equal terms have cancelled; the last jars have their numbers
        static void Cylinders(Shape to, List<(double x, double y, double low, double high)> all, double thick)
        {
            const int Side = 14; var points = new List<V3>(); var triangles = new List<int>();
            foreach (var j in all)
            {
                int b = points.Count; foreach (var (q, y) in new[] { (thick, j.low), (thick, j.high), (thick, j.high), (0.0, j.high) }) for (int i = 0; i < Side; i++) { double w = 2 * Math.PI * i / Side; points.Add(new V3(j.x + q * Math.Sin(w), j.y + y, q * Math.Cos(w))); }
                foreach (int row in new[] { 0, 2 }) for (int i = 0; i < Side; i++) { int s = b + row * Side + i, t = b + row * Side + (i + 1) % Side; triangles.AddRange(new[] { s, t, t + Side, s, t + Side, s + Side }); }
            }
            to.Set(points, triangles);
        }

        Action See(string text, int what, bool opened = false, string formula = null, bool done = false) => () => { mode = what; strips = opened; say = formula ?? ""; ratioLine = sumsDone = done; built = ""; if (what == 1) copy = 0; Message = text; };

        void Ask()
        {
            string rule = Poly("n", d, a - d), sumB = $"{Of(half, "n^2")} + {Of(more, "n")}", termB = Poly("n", half, new Fraction(more - half, 2)); int lastB = TermB(last), s2 = (int)(whole * (1 - r * r)).Value; Fraction gone = new Fraction(s2, whole);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Proof of the sum of an arithmetic series", Marks = 4, Level = 1, Ask = "A basket has `n` rounds, `a` stitches in the first round, and `d` stitches more in each next round. Prove that it has `S_n = n/2 [2a + (n - 1)d]` stitches altogether. `l` is the number of stitches in the last round. Put the lines of the proof in the right order. Leave out the lines with a mistake.",
                Steps = new Steps
                {
                    Lines = new[] { "`S_n = a + (a + d) + ... + (l - d) + l`", "`S_n = l + (l - d) + ... + (a + d) + a`", "`2S_n = (a + l) + (a + l) + ... + (a + l)`, with `n` brackets", "`2S_n = n(a + l)`, so `S_n = n/2 (a + l)`", "`l = a + (n - 1)d`, so `S_n = n/2 [2a + (n - 1)d]`" },
                    Extra = new[] { "`2S_n = 2n(a + l)`, so `S_n = n(a + l)`", "`l = a + nd`, so `S_n = n/2 [2a + nd]`" }, Rank = new[] { 0, 0, 1, 2, 3 }
                },
                Why = "Write the sum forwards and backwards, and add the two lines. Every pair has the same sum, `a + l`, and there are `n` pairs. That is the sum of two baskets, so divide by 2. The last round is `n - 1` steps after the first one, so `l = a + (n - 1)d`.",
                Show = See("The rounds of a basket are open now. Then the same rounds come again in yellow, but backwards. How long is every row?", 1, true), Prove = See("Every row has `a + l` stitches, and there are `n` rows. That is two baskets, so one basket has half of it.", 1, true, "`2S_n = n(a + l)`")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Proof of the sum of a geometric series", Marks = 4, Level = 1, Ask = "A geometric series has the first term `a` and the constant ratio `r`, with `r != 1`. Prove that the sum of its first `n` terms is `S_n = (a(1 - r^n))/(1 - r)`. Put the lines of the proof in the right order. Leave out the lines with a mistake.",
                Steps = new Steps
                {
                    Lines = new[] { "`S_n = a + ar + ar^2 + ... + ar^(n - 1)`", "`rS_n = ar + ar^2 + ... + ar^(n - 1) + ar^n`", "`S_n - rS_n = a - ar^n`", "`S_n (1 - r) = a(1 - r^n)`", "`S_n = (a(1 - r^n))/(1 - r)`, because `r != 1`" },
                    Extra = new[] { "`rS_n = ar + ar^2 + ... + ar^(n - 1)`", "`S_n - rS_n = a - ar^(n - 1)`" }
                },
                Why = "Multiply every term by `r`: each term of `rS_n` is the next term of `S_n`. Subtract, and all the terms cancel except `a` and `ar^n`. Take `S_n` out as a common factor, and divide by `1 - r`, which is not 0 because `r != 1`. The data sheet writes the same sum as `(a(r^n - 1))/(r - 1)`: multiply the top and the bottom by `-1`.",
                Show = See("The top row is `S_n`, and the bottom row is `rS_n`. Equal terms stand above each other. What do they do when you subtract?", 5), Prove = See("The equal terms cancel. Only `a` from the top row and `ar^n` from the bottom row are left.", 5, false, "`S_n - rS_n = a - ar^n`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "General term from two terms", Marks = 4, Level = 2, Ask = $"Basket A has {T(p)} stitches in round {p}, and {T(q)} stitches in round {q}. Determine the general term, `T_n`, for basket A.", Reply = InN($"T_n = {rule}"),
                Slips = { new Slip { Code = "n-not-n-minus-1", Typed = () => $"{a} + {d}n", Help = $"You have the right `a` and `d`. Test your formula with `n = {p}`. Does it give {T(p)}?" }, new Slip { Code = "one-step-too-many", Typed = () => $"{a - d} + (n - 1)({d})", Help = $"From round {p} back to round 1 there are {p - 1} steps, not {p}." }, new Slip { Code = "given-term-as-first", Typed = () => $"{T(p)} + (n - 1)({d})", Help = $"{T(p)} stitches are in round {p}, and not in round 1. Now find `a`." } },
                Working = () => new[] { $"`T_{p} = a + {p - 1}d = {T(p)}`", $"`T_{q} = a + {q - 1}d = {T(q)}`", $"Subtract: `{q - p}d = {T(q) - T(p)}`, so `d = {d}`", $"`a = {T(p)} - {p - 1}({d}) = {a}`, so `T_n = {a} + (n - 1)({d}) = {rule}`" },
                Show = See($"The two orange rounds are the ones that you know. How many steps are there from round {p} to round {q}? And how many from round 1 to round {p}?", 2), Prove = See($"These are the rounds of basket A. Each round has {d} stitches more. Test your formula with every row.", 3, true, $"`T_n = {rule}`")
            });
            Questions.Add(sum = new Question
            {
                Number = "1.4", Concept = "A term from the sum", Marks = 3, Level = 4, Ask = $"For basket B, the sum of the stitches in the first `n` rounds is `S_n = {sumB}`. The last round of basket B has {lastB} stitches. How many stitches does the whole of basket B have?", Reply = Whole(SumB(last), "the number of stitches"),
                Slips = { new Slip { Code = "gave-n", Typed = () => last.ToString(), Help = "That is the number of rounds. How many stitches are in all of them?" }, new Slip { Code = "term-in-the-sum", Typed = () => SumB(lastB).ToString(), Help = $"{lastB} is the number of stitches in the last round, and not the number of rounds. First find `n`." }, new Slip { Code = "without-last-round", Typed = () => SumB(last - 1).ToString(), Help = "You left out the last round." } },
                Working = () => new[] { $"`T_n = S_n - S_(n - 1)`. Or: `T_1 = S_1 = {SumB(1)}`, `T_2 = S_2 - S_1 = {SumB(2)} - {SumB(1)} = {TermB(2)}`, so `d = {half}`. Then `T_n = {termB}`", $"`{termB} = {lastB}`, so `n = {last}`", $"`S_{last} = {Of(half, $"({last})^2")} + {Of(more, $"({last})")} = {Num(SumB(last))}`" },
                Show = See($"This is only an example with 6 rounds. The formula `S_n` counts all the rounds together. How do you get the last round alone, the orange one, from two of those sums?", 4, false, $"`S_n = {sumB}`"), Prove = See($"Basket B has {last} rounds, and the picture shows only 6. The last round is the whole basket without the rounds before it.", 4, false, $"`T_{last} = S_{last} - S_{last - 1} = {Num(SumB(last))} - {Num(SumB(last - 1))} = {lastB}`")
            });
            Questions.Add(ratio = new Question
            {
                Number = "1.5", Concept = "Constant ratio from two sums", Marks = 4, Level = 3, Ask = $"All the loose dye together is {Num(whole)} mg, so `S_oo = {Num(whole)}`. The first two jars together have {Num(s2)} mg of dye. Calculate the value of `r`, the constant ratio of the masses in the jars.", Reply = Ratio(r),
                Slips = { new Slip { Code = "no-root", Typed = () => (r * r).ToString(), Help = "That is `r^2`. What is `r`?" }, new Slip { Code = "part-that-came-out", Typed = () => gone.ToString(), Help = "That is the part of the dye that came out in two rinses. It is `1 - r^2`." }, new Slip { Code = "negative-root", Typed = () => (-r).ToString(), Help = "A jar can't have a negative mass of dye." } },
                Working = () => new[] { $"`S_oo = a/(1 - r) = {Num(whole)}`", $"`S_2 = (a(1 - r^2))/(1 - r) = {Num(s2)}`", $"`{Num(whole)}(1 - r^2) = {Num(s2)}`, so `r^2 = 1 - {gone} = {r * r}`", $"`r = {r}`, because the masses are positive", $"Or: `a = {Num(whole)}(1 - r)` and `a + ar = {Num(s2)}`, which gives the same `r^2`." },
                Show = () => { Rest(); view.Index = 1; n.Value = 2; Message = "This is an example with other numbers. Two rinses are done. All the dye that is still on the strips comes out in the next jars. Write both facts with `a` and `r`. Which part is the same in both formulas?"; say = "`S_oo = a/(1 - r)`"; },
                Prove = See($"These are the first six jars. `a = {Num(whole)}(1 - {r}) = {one}`. The second jar has {Num(Jar(2), 2)} mg, so the first two jars together have {Num(s2)} mg.", 7, false, $"`{one} + {Num(Jar(2), 2)} = {Num(s2)}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "First term under a value", Marks = 4, Level = 3, Ask = $"Nomcebo stops when a jar has less than {few} mg of dye. Calculate which jar is the first one with less than {few} mg.", Reply = Whole(under, "the number of the jar"),
                Follow = () => AlgebraExamParts.After(ratio, typed => { double v = Expr.Read(typed.Split('=').Last()).Value; if (!Expr.Real(v) || v <= 0 || v >= 1) return null; double mass = whole * (1 - v); for (int i = 1; i <= 400; i++, mass *= v) if (mass < few) return Whole(i, "the number of the jar"); return null; }),
                Slips = { new Slip { Code = "rounded-down", Typed = () => (under - 1).ToString(), Help = $"Test your answer. Does that jar already have less than {few} mg?" }, new Slip { Code = "forgot-the-one", Typed = () => (under - 2).ToString(), Help = "The power in the general term is `n - 1`. Now find `n`." }, new Slip { Code = "all-the-dye-as-first-term", Typed = () => ((int)Math.Floor(Math.Log((double)few / whole) / Math.Log(r.Value)) + 2).ToString(), Help = $"{Num(whole)} mg is the sum of all the jars, `S_oo`. What is `a`, the mass in the first jar?" } },
                Working = () => new[] { $"`a = {Num(whole)}(1 - {r}) = {one}`", $"`{one}({r})^(n - 1) < {few}`", $"`({r})^(n - 1) < {new Fraction(few, one)}`, so `n - 1 > log_({r}) ({new Fraction(few, one)})`. The sign turns, because `{r} < 1`.", $"`n - 1 > {Num(real(), 2)}`, so `n > {Num(real() + 1, 2)}`. The answer is `n = {under}`." },
                Show = See($"The green line is {few} mg. You see some of the last jars, without their numbers. The heights are the masses. Which jar is the first one under the line?", 6), Prove = See($"Jar {under - 1} has {Num(Jar(under - 1), 2)} mg, and jar {under} has {Num(Jar(under), 2)} mg.", 6, false, $"`T_{under} = {one} * ({r})^{under - 1} = {Num(Jar(under), 2)}`", true)
            });
            double real() => Math.Log((double)few / one) / Math.Log(r.Value);
        }
        static string Of(int twice, string what) => twice == 2 ? what : twice % 2 == 0 ? $"{twice / 2}{what}" : $"{twice}/2 {what}";
        static Reply Ratio(Fraction right) { var x = Reply.Exact(right, false, 2); x.Hint = "r = …"; return x; }
        static Reply Terms(string right) { var x = Reply.Expression(right); x.Keys = new[] { "a", "r", "n", "^", "(", ")", "−" }; x.Hint = "in terms of a, r and n"; return x; }
    }
}
