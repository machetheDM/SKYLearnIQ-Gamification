using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Rows of tiles that must end together. First two kinds of tiles make two rows of the same length: the shortest one is the LCM. Then two rows of a given length must be
    /// filled with one kind of tile, and no gap may stay open: the longest tile is the HCF.
    /// </summary>
    public class TileRows : MathsActivity
    {
        const string Ink = "0F172A", Blue = "1D4ED8", Orange = "C2410C", Red = "DC2626"; readonly (int a, int b)[] pairs = new (int, int)[4]; int round; bool guest; (int a, int b, bool cut, int x, int y) scene; readonly bool[] done = new bool[4]; LabSlider up, low, tile; Plane plane; readonly Outline[] upper = new Outline[46], lower = new Outline[46]; readonly Outline[] gaps = new Outline[2], frames = new Outline[2]; readonly Name[] ends = new Name[2], first = new Name[2];
        int e1, t1, e2, t2, m1, m2, p, q, h, known, other, hcf, lcm;

        public override string Id => "tile-rows";
        public override string Title => "Rows that end together";
        public override string Topic => Grade9Maths.Numbers;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use rows of tiles to find the lowest common multiple and the highest common factor, and decide which of the two a story needs.";
        public override string[] Method => new[]
        {
            "Rounds 1 and 2: you have two kinds of tiles. Choose how many of each you lay, until both rows are equally long. Find the SHORTEST length that works.", "Rounds 3 and 4: two rows have a fixed length. Fill both with the same kind of tile, without a gap. Find the LONGEST tile that works.",
            "Record each round. Then compare: which question gives a large number, and which one gives a small number?"
        };
        public override string Model => "There is no space for cement between the tiles.";
        public override string[] DataSheet => new[] { "Multiples of 6: 6, 12, 18, 24, … Factors of 24: 1, 2, 3, 4, 6, 8, 12, 24.", "LCM: the lowest common multiple, the smallest number that both numbers divide into.", "HCF: the highest common factor, the largest number that divides into both." };
        static int Hcf(int a, int b) => b == 0 ? a : Hcf(b, a % b); static int Lcm(int a, int b) => a / Hcf(a, b) * b; bool Done => done[round]; bool Cut => guest ? scene.cut : round > 1; (int a, int b) Pair => guest ? (scene.a, scene.b) : pairs[round];
        int LongA => Cut ? Pair.a : Pair.a * (guest ? scene.x : (int)up.Value); int LongB => Cut ? Pair.b : Pair.b * (guest ? scene.y : (int)low.Value); int Size => guest ? scene.x : (int)tile.Value; bool Fits => Cut ? Pair.a % Size == 0 && Pair.b % Size == 0 : LongA == LongB;

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -0.4, 11.2, -0.6, 4.8) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.95 }; for (int i = 0; i < upper.Length; i++) { upper[i] = plane.Polygon(Blue, "60A5FA"); lower[i] = plane.Polygon(Orange, "FB923C"); upper[i].Pixels = lower[i].Pixels = 2; } for (int i = 0; i < 2; i++) { gaps[i] = plane.Polygon(Red, "FECACA"); gaps[i].Dashed = true; frames[i] = plane.Polygon(Ink, null); frames[i].Pixels = 3; ends[i] = plane.Name("", 0, 0, 90, i == 0 ? Blue : Orange); first[i] = plane.Name("", 0, 0, 0, Ink); first[i].Middle = true; }
            up = Slider("up", "Blue tiles", 1, 15, 1, 1, "", Changed); low = Slider("low", "Orange tiles", 1, 15, 1, 1, "", Changed); tile = Slider("tile", "Length of one tile", 1, 20, 1, 1, "cm", Changed); up.Visible = low.Visible = () => !guest && !Done && !Cut; tile.Visible = () => !guest && !Done && Cut;
            Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && Done && round < 3; Button("back", "Back to my tiles", Lay, true).Visible = () => guest; Read("Blue row", () => guest ? "?" : Cut ? Left(LongA) : $"{LongA} cm"); Read("Orange row", () => guest ? "?" : Cut ? Left(LongB) : $"{LongB} cm");
            Formula = () => guest ? Cut ? "HCF" : "LCM" : Cut ? Done ? $"HCF of {Pair.a} and {Pair.b}: {Size}" : $"Rows of {Pair.a} cm and {Pair.b} cm" : Done ? $"LCM of {Pair.a} and {Pair.b}: {LongA}" : $"Tiles of {Pair.a} cm and {Pair.b} cm"; Table.Columns = new[] { new Column("Round"), new Column("Numbers"), new Column("Answer", "cm", 0), new Column("Name") }; Table.Needed = 4; Lay(); Ask();
        }
        string Left(int length) => length % Size == 0 ? "no gap" : $"{length % Size} cm open";
        void Choose()
        {
            var l = new[] { (4, 6), (6, 8), (6, 9), (8, 12), (9, 12), (10, 15), (4, 10), (6, 10) }.OrderBy(_ => Random.Next()).ToArray(); var h9 = new[] { (24, 36), (18, 30), (16, 24), (20, 28), (30, 45), (24, 42), (27, 36) }.OrderBy(_ => Random.Next()).ToArray(); pairs[0] = l[0]; pairs[1] = l.First(v => Lcm(v.Item1, v.Item2) != Lcm(l[0].Item1, l[0].Item2)); pairs[2] = h9[0]; pairs[3] = h9[1];
            do { e1 = Random.Next(2, 4); e2 = Random.Next(2, 4); t1 = Random.Next(1, 3); t2 = Random.Next(1, 3); } while (e1 == e2 || t1 == t2 || e2 > e1 && t2 > t1); do { m1 = Random.Next(4, 13) * 2; m2 = Random.Next(5, 15) * 2; } while (m1 >= m2 || m2 % m1 == 0 || Lcm(m1, m2) > 120 || Hcf(m1, m2) < 4 || Lcm(m1, m2) == 60); do { h = Random.Next(4, 13); p = h * Random.Next(2, 6); q = h * Random.Next(3, 8); } while (Hcf(p, q) != h || p == q || q % p == 0 || q > 72 || p < 16);
            do { hcf = Random.Next(3, 9); int u = Random.Next(2, 6), v = Random.Next(2, 8); known = hcf * u; other = hcf * v; lcm = Lcm(known, other); } while (Hcf(known, other) != hcf || known == other || known % other == 0 || other % known == 0 || lcm / known == other);
        }

        // ---- the rounds
        void Lay() { guest = false; if (Done) { int l = Lcm(Pair.a, Pair.b); if (Cut) tile.Value = Hcf(Pair.a, Pair.b); else { up.Value = l / Pair.a; low.Value = l / Pair.b; } } else { up.Value = low.Value = tile.Value = 1; } Tell(); }
        void Changed() { if (!guest) Message = Fits ? Cut ? "Both rows are full. Is there a longer tile that also fits?" : "Both rows are equally long. Is there a shorter length that also works?" : Cut ? "There is a gap. This tile does not divide into both lengths." : "The rows don't end together yet."; }
        void Tell() { Message = Done ? round < 3 ? "This round is recorded. Go to the next one." : "All four rounds are done. When did you need a multiple, and when a factor? Go to the questions." : Cut ? $"Round {round + 1}. One row is {Pair.a} cm long and the other one {Pair.b} cm. Which is the longest tile that fills both without a gap?" : $"Round {round + 1}. Blue tiles are {Pair.a} cm long, and orange tiles {Pair.b} cm. What is the shortest length of two equal rows?"; }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your tiles first."; return null; } if (Done) { Tell(); return null; } if (!Fits) { Message = Cut ? "There is still a gap. The length of the tile must divide into both numbers." : "The two rows must be equally long first."; return null; }
            int want = Cut ? Hcf(Pair.a, Pair.b) : Lcm(Pair.a, Pair.b); if (Cut && Size < want) { Message = $"A tile of {Size} cm fits into both rows. But a longer one fits too."; return null; } if (!Cut && LongA > want) { Message = $"{LongA} cm works for both. But a shorter length works too."; return null; } done[round] = true; Tell(); return new Cell[] { $"{round + 1}", $"{Pair.a} and {Pair.b}", want, Cut ? "HCF" : "LCM" };
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 60, 12); int longest = Math.Max(Math.Max(LongA, LongB), Cut ? 1 : Lcm(Pair.a, Pair.b) * 5 / 4); double k = 10.0 / longest; var rows = new[] { (upper, LongA, Cut ? Size : Pair.a, 2.7), (lower, LongB, Cut ? Size : Pair.b, 0.3) };
            for (int r = 0; r < 2; r++)
            {
                var (tiles, length, size, y) = rows[r]; int n = length / size; (double x, double y)[] Box(double x0, double x1) => new (double, double)[] { (x0 * k, y), (x1 * k, y), (x1 * k, y + 1.1), (x0 * k, y + 1.1) }; for (int i = 0; i < tiles.Length; i++) { if (tiles[i].Visible = i < n) tiles[i].To(Box(i * size, (i + 1) * size)); } gaps[r].Visible = n * size < length; if (gaps[r].Visible) gaps[r].To(Box(n * size, length)); frames[r].Visible = Cut; if (Cut) frames[r].To(Box(0, length));
                ends[r].Text = guest ? Cut ? $"{length}" : "?" : $"{length} cm"; ends[r].To(length * k - 0.1, y + 1.1); ends[r].Side = 90; first[r].Visible = size * k > 1.05 && n > 0 && !(guest && Cut); first[r].Text = $"{size}"; first[r].To(size * k / 2, y + 0.55);
            }
        }

        // ---- the questions
        Action Rows(string say, int a, int b) => () => { guest = true; scene = (a, b, false, Lcm(a, b) / a, Lcm(a, b) / b); Message = say; }; Action Fill(string say, int a, int b) => () => { guest = true; scene = (a, b, true, Hcf(a, b), 0); Message = say; };
        void Ask()
        {
            string P(int v, int n) => n == 1 ? $"{v}" : $"{v}^{n}"; int A = (int)(Math.Pow(2, e1) * Math.Pow(3, t1)), B = (int)(Math.Pow(2, e2) * Math.Pow(3, t2) * 5), high = Hcf(A, B), lowest = Lcm(A, B); string facts = $"`{A} = {P(2, e1)} * {P(3, t1)}` and `{B} = {P(2, e2)} * {P(3, t2)} * 5`"; int e = Math.Min(e1, e2), t = Math.Min(t1, t2), E = Math.Max(e1, e2), T = Math.Max(t1, t2);
            Questions.Add(new Question
            {
                Concept = "HCF from prime factors", Marks = 2, Level = 2, Ask = $"{facts}. Determine the HCF of {A} and {B}.", Reply = Reply.Exact($"{high}"), Slips = { new Slip { Code = "lcm-for-hcf", Typed = () => $"{lowest}", Help = "That is the LCM. The HCF must divide INTO both numbers." }, new Slip { Code = "factors-without-powers", Typed = () => "6", Help = "Look at the exponents too." } }, Working = () => new[] { "Take the factors that BOTH numbers have:", $"`{P(2, e)} * {P(3, t)} = {high}`" }
            });
            Questions.Add(new Question
            {
                Concept = "LCM from prime factors", Marks = 2, Level = 2, Ask = $"{facts}. Determine the LCM of {A} and {B}.", Reply = Reply.Exact($"{lowest}"), Slips = { new Slip { Code = "hcf-for-lcm", Typed = () => $"{high}", Help = "That is the HCF. Both numbers must divide into the LCM." }, new Slip { Code = "product-for-lcm", Typed = () => $"{A * B}", Help = "The product is a common multiple, but not the lowest one." } }, Working = () => new[] { "Take each prime factor with its highest power:", $"`{P(2, E)} * {P(3, T)} * 5 = {lowest}`" }
            });
            int meet = Lcm(m1, m2); Questions.Add(new Question
            {
                Concept = "A story that needs the LCM", Marks = 2, Level = 2, Unit = "minutes", Ask = $"At a rank in Polokwane, a taxi to Seshego leaves every {m1} minutes, and a taxi to Mankweng every {m2} minutes. At 07:00 both leave together. After how many minutes do they leave together again?", Reply = Reply.Exact($"{meet}"), Slips = { new Slip { Code = "hcf-for-lcm", Typed = () => $"{Hcf(m1, m2)}", Help = "Does a taxi leave so early? The time must be a multiple of both numbers." }, new Slip { Code = "product-for-lcm", Typed = () => $"{m1 * m2}", Help = "They do leave together then, but not for the first time." } }, Working = () => new[] { $"{m1}: {List(m1, meet)}", $"{m2}: {List(m2, meet)}", $"The LCM is {meet}, so after {meet} minutes." }, Show = Rows("Each tile is the time between two taxis. Where do the rows end together?", m1, m2)
            });
            Questions.Add(new Question
            {
                Concept = "A story that needs the HCF", Marks = 2, Level = 2, Ask = $"A teacher has {p} pens and {q} pencils. All the packs must be the same, and nothing may be left over. What is the largest number of packs?", Reply = Reply.Exact($"{h}"), Slips = { new Slip { Code = "lcm-for-hcf", Typed = () => $"{Lcm(p, q)}", Help = "Can there be more packs than pens? The number must divide INTO both." } }, Working = () => new[] { $"The number of packs must divide into {p} and into {q}.", $"The HCF of {p} and {q} is {h}.", $"Each pack gets {p / h} pens and {q / h} pencils." }, Show = Fill("The same number must fit into both rows without a gap.", p, q)
            });
            Questions.Add(new Question
            {
                Concept = "Choose the LCM or the HCF", Marks = 1, Level = 2, Ask = "You cut two ropes of 48 cm and 60 cm into pieces. All pieces must be equally long, and nothing may be left over. How do you find the longest possible piece?", Options = new[] { "With the HCF of 48 and 60", "With the LCM of 48 and 60", "With `60 - 48`", "With `(48 + 60)/2`" }, Why = "The length of a piece must be a factor of both lengths.", Slips = { new Slip { Option = 1, Code = "lcm-for-hcf", Help = "The LCM is longer than both ropes." } }, Show = Fill("This is like filling both rows with the same tile.", 48, 60)
            });
            Questions.Add(new Question
            {
                Concept = "HCF and LCM together", Marks = 2, Level = 3, Ask = $"The HCF of two numbers is {hcf}, and their LCM is {lcm}. One number is {known}. Calculate the other number.", Reply = Reply.Exact($"{other}"), Slips = { new Slip { Code = "hcf-left-out", Typed = () => $"{lcm / known}", Help = "HCF times LCM is equal to the product of the two numbers." } }, Working = () => new[] { "`\"HCF\" * \"LCM\" = \"first number\" * \"second number\"`", $"`{hcf} * {lcm} = {known} * x`", $"`x = {hcf * lcm}/{known} = {other}`" }
            });
        }
        static string List(int step, int to) => string.Join(", ", Enumerable.Range(1, to / step).Select(i => $"{i * step}"));
    }
}
