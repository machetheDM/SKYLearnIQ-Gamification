using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A storeroom with one box for every number plate that a rule allows. The digit in the first place says how far to the right the
    /// box is, the second place how far to the back, and the third place how high. So the counting principle is the size of a block,
    /// and a digit that may not come back leaves gaps in it. The digits are 0 to 5. 1 unit is about 30 cm.
    /// </summary>
    public class NumberPlates : MathsActivity
    {
        const int N = 6; const string One = "2563EB", Two = "D97706", Three = "059669", Lit = "DC2626"; const double Yaw = 27, Size = 0.33;
        static readonly string[] Slabs = { "60A5FA", "93C5FD", "60A5FA", "93C5FD", "60A5FA", "93C5FD" };
        /// <summary>A rule for the plates. Last is the test for the digit in the third place, and Many is how many digits pass it. NoZero: a plate can't start with 0.</summary>
        class Rule { public string Words, Short; public bool Again, NoZero; public Func<int, bool> Last = _ => true; public int Many = N; public string Ends = "", Done; public bool Ok(int a, int b, int c) => Last(c) && !(NoZero && a == 0) && (Again || a != b && b != c && a != c); }

        Rule[] rounds; int round; bool asked = true, open; readonly int[] plate = { -1, -1, -1 }; int place;
        Func<int, int, int, int> group; string[] tints; string formula = ""; string built = ""; double spread, grow;
        LabSlider[] ways; LabSlider pull; readonly Shape[] boxes = new Shape[3 * N]; Shape frame, lit; readonly Sign[] marks = new Sign[3 * N], axes = new Sign[3], digits = new Sign[3], faces = new Sign[N]; readonly Prop[] tiles = new Prop[N]; Prop board, van;

        public override string Id => "number-plates";
        public override string Title => "A box for every plate";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how many number plates a rule allows, without writing them all down.";
        public override string[] Method => new[]
        {
            "Read the rule of the round. Tap the tiles to make a few plates. How many tiles can you choose from at each place?",
            "Set the number of choices for the three places. Multiply them.",
            "Open the store. It has one box for every plate. If your numbers are right, the boxes fit.",
            "Pull the slabs of boxes apart and look at one slab. Record the round, and do all four."
        };
        public override string Model => "Real number plates in South Africa have letters and more places, so there are millions of them. Three places and the digits 0 to 5 are enough to see how the counting works.";
        public override string[] DataSheet => new[] { "Counting principle: multiply the numbers of choices.", "A place with a rule: fill it first.", "`P(A) = (n(A))/(n(S))`" };

        protected override void Build()
        {
            Scene.Room = "ProbabilityStore"; van = Scene.Add("TaxiVan", -8.6, 0, 8.4, -28); van.Scale = 0.62;
            for (int i = 0; i < boxes.Length; i++) boxes[i] = Scene.Shape(Slabs[i % N]); frame = Scene.Shape("64748B", 1, true); lit = Scene.Shape(Lit, 1, true); lit.Boxes(new[] { (new V3(-1, -1, -1) * (Size + 0.07), V3.One * (Size + 0.07)) });
            for (int i = 0; i < 3 * N; i++) { marks[i] = Scene.Label($"{i % N}", 0, 0, 0); marks[i].Pixels = 12; marks[i].Card = false; marks[i].Colour = new[] { One, Two, Three }[i / N]; }
            for (int i = 0; i < 3; i++) { axes[i] = Scene.Label(new[] { "1st place", "2nd place", "3rd place" }[i], 0, 0, 0); axes[i].Pixels = 13; axes[i].Colour = new[] { One, Two, Three }[i]; }
            double y = Yaw * Math.PI / 180; V3 right = new V3(Math.Cos(y), 0, Math.Sin(y)), near = new V3(Math.Sin(y), 0, -Math.Cos(y)), desk = near * 6.7;
            board = Scene.Add("ProbabilityPlate", 0, 0, 0, -Yaw); board.At = desk - right * 3.1; board.Scale = 0.95;
            for (int i = 0; i < 3; i++) { digits[i] = Scene.Display(board, $"Slot{i + 1}", 0.95, new[] { One, Two, Three }[i]); digits[i].At += new V3(0, 0.02, -0.17); }
            for (int i = 0; i < N; i++)
            {
                int me = i; tiles[i] = Scene.Add("ProbabilityTile", 0, 0, 0, -Yaw); tiles[i].At = desk + right * (0.25 + 1.02 * i) + near * 0.2; tiles[i].Tap = "tile" + i; faces[i] = Scene.Display(tiles[i], "Face", 0.72, "0F172A"); faces[i].Text = $"{i}";
                Button("tile" + i, $"The tile {i}", () => Put(me)).InScene = true;
            }
            string[] th = { "1st", "2nd", "3rd" }; ways = th.Select((t, i) => { var s = Slider("ways" + (i + 1), $"Choices for the {t} place", 1, 10, 1, 1); s.Visible = () => asked && !open; return s; }).ToArray();
            Button("open", "Open the store", Open, true).Visible = () => asked && !open;
            Button("clear", "Clear the plate", () => { for (int i = 0; i < 3; i++) plate[i] = -1; place = 0; }).Visible = () => plate.Any(p => p >= 0);
            pull = Slider("pull", "Pull the slabs apart", 0, 1, 0.1, 0); pull.Visible = () => open || !asked; pull.Format = v => v == 0 ? "together" : Num(v, 1);
            Button("next", "Next round", () => { round = Math.Min(round + 1, rounds.Length - 1); Task(); }, true).Visible = () => asked && round < rounds.Length - 1 && Kept;
            Button("back", "Back to the round", Task, true).Visible = () => !asked;
            Read("Rule", () => asked ? rounds[round].Short : "see the text");
            Read("Boxes", () => asked && open ? $"{Count(rounds[round])}" : "?");
            Formula = () => asked ? $"`col(7DB4FF ; {ways[0].Value}) * col(FBBF24 ; {ways[1].Value}) * col(4ADE9C ; {ways[2].Value}) = {(open ? $"{Product()}" : "?")}`" : formula;
            Table.Columns = new[] { new Column("Rule"), new Column("Choices"), new Column("Plates", "", 0) };
            MakeRounds(); Task(); Ask();
        }

        void MakeRounds()
        {
            var last = Any(Random, new (string, Func<int, bool>, int)[] { ("an odd digit", c => c % 2 == 1, 3), ("an even digit", c => c % 2 == 0, 3), ("a 4 or a 5", c => c > 3, 2), ("a digit less than 4", c => c < 4, 4) }); int k = last.Item3;
            rounds = new[]
            {
                new Rule { Words = "The digits are 0 to 5, and a digit may be used again.", Short = "digits may repeat", Again = true, Done = "The block is full: 6 slabs, 6 stacks in every slab, and 6 boxes in every stack. Every choice can go with every other choice, so you multiply." },
                new Rule { Words = "No digit may be used twice on a plate.", Short = "no repeats", Done = "Every gap is a plate with a digit that is there twice. Pull the slabs apart: 6 slabs, 5 stacks in each slab, and 4 boxes in each stack. A used digit is gone, so there is one choice less each time." },
                new Rule { Words = $"No digit may be used twice, and the last digit must be {last.Item1}.", Short = $"no repeats, ends with {last.Item1}", Last = last.Item2, Many = k, Ends = last.Item1, Done = $"Only {k} floors of the block are left. The place with the rule gets {k} choices. Then 5 and 4 digits are left for the other two places." },
                new Rule { Words = "No digit may be used twice, and a plate can't start with 0.", Short = "no repeats, no 0 in front", NoZero = true, Done = "The slab of 0 is gone, so 5 slabs are left. Every slab still has 5 stacks: one digit is used, but the 0 may stand in the 2nd place. Then 4 digits are left for the 3rd place." }
            };
        }
        int Count(Rule r) => Every().Count(p => r.Ok(p.a, p.b, p.c));
        static IEnumerable<(int a, int b, int c)> Every() { for (int a = 0; a < N; a++) for (int b = 0; b < N; b++) for (int c = 0; c < N; c++) yield return (a, b, c); }
        int Product() => (int)(ways[0].Value * ways[1].Value * ways[2].Value);
        bool Kept => Table.Rows.Any(r => r[0].Text == rounds[round].Short);

        void Task()
        {
            var r = rounds[round]; asked = true; open = Kept; group = (a, b, c) => r.Ok(a, b, c) ? 0 : -1; tints = null; pull.Value = 0; place = 0; for (int i = 0; i < 3; i++) plate[i] = -1;
            if (Kept) { var w = Right(r); for (int i = 0; i < 3; i++) ways[i].Value = w[i]; Message = r.Done; }
            else { foreach (var w in ways) w.Value = 1; Message = $"Round {round + 1}. {r.Words} How many different plates can be made? Tap tiles to try some."; }
        }
        static int[] Right(Rule r) => r.Again ? new[] { 6, 6, 6 } : r.NoZero ? new[] { 5, 5, 4 } : r.Many == N ? new[] { 6, 5, 4 } : new[] { 5, 4, r.Many };

        /// <summary>May this digit stand in the next empty place?</summary>
        bool Fits(int digit) { var r = asked ? rounds[round] : rounds[0]; return place < 3 && !(r.NoZero && place == 0 && digit == 0) && (r.Again || Array.IndexOf(plate, digit) < 0) && (place < 2 || r.Last(digit)); }
        void Put(int digit)
        {
            if (place > 2) { for (int i = 0; i < 3; i++) plate[i] = -1; place = 0; }
            var r = asked ? rounds[round] : rounds[0];
            if (!Fits(digit)) { Message = !r.Again && Array.IndexOf(plate, digit) >= 0 ? $"The digit {digit} is on this plate already. It may not be used twice." : r.NoZero ? "In this round a plate can't start with 0. The 0 may stand in the other places." : $"The last digit must be {r.Ends}."; return; }
            plate[place++] = digit;
            if (asked && open && place == 3) Message = $"The red box is the box of your plate {string.Concat(plate)}. No other plate has this box.";
            if (asked && !open) Message = place < 3 ? $"Now the {(place == 1 ? "2nd" : "3rd")} place. How many tiles can you still choose from?" : r.Ends != "" ? "This plate is allowed. Make another one that starts with other digits. Do you always have the same number of tiles for the last place?" : "This plate is allowed. Tap a tile to start another one, or set the choices.";
        }

        void Open()
        {
            var r = rounds[round]; int[] w = ways.Select(s => (int)s.Value).ToArray(), right = Right(r);
            bool ok = r.NoZero ? w[0] == 5 && (w[1] == 5 && w[2] == 4 || w[1] == 4 && w[2] == 5) : r.Many < N ? w[2] == r.Many && (w[0] == 5 && w[1] == 4 || w[0] == 4 && w[1] == 5) : w.OrderByDescending(v => v).SequenceEqual(right);
            if (ok) { open = true; grow = 0; Message = r.Done; return; }
            Message = "The store stays closed. " + (r.Again ? (w.All(v => v == 5) ? "Count the tiles again. The 0 is a digit too." : "How many tiles can stand in each place? Every tile comes back after you use it.")
                : r.NoZero ? (w[0] != 5 ? "Start with the 1st place, because it has a rule. How many tiles can stand there?" : "The 1st place is right. One digit is used now. How many tiles are left for the 2nd place? Look at the 0 as well.")
                : r.Many == N ? (w.All(v => v == 6) ? "A digit that is on the plate can't be used again. How many tiles are left for the next place?" : "Make a plate. Count the tiles that you can choose from before each tap.")
                : w[2] != r.Many ? $"Start with the last place, because it has a rule. How many tiles are {(r.Ends.StartsWith("a 4") ? "a 4 or a 5" : r.Ends.Replace("an ", "").Replace("a ", "").Replace("digit", "digits"))}?"
                : "The last place is right. One digit is used there. How many digits are left for the 1st place, and then for the 2nd?");
        }

        protected override Cell[] Measure()
        {
            var r = rounds[round]; if (!asked) { Message = "Go back to the round first."; return null; }
            if (Kept) { Message = round < rounds.Length - 1 ? "This round is recorded already. Press Next round." : "All four rounds are recorded. Go to the questions."; return null; }
            if (!open) { Message = "Set the choices and open the store first."; return null; }
            Message = r.Done; return new Cell[] { r.Short, $"`{ways[0].Value} * {ways[1].Value} * {ways[2].Value}`", Count(r) };
        }

        // ---- the store
        double X(int a) => (a - 2.5) * (1 + 0.75 * spread); static double Z(int b) => b - 2.5; static double Y(int c) => c + 0.62;

        protected override void Tick(double dt)
        {
            spread = Ease(spread, pull.Value, 8, dt); grow = Ease(grow, 1, 3, dt); double w = X(5) + 0.62;
            double y = Yaw * Math.PI / 180; V3 right = new V3(Math.Cos(y), 0, Math.Sin(y)), near = new V3(Math.Sin(y), 0, -Math.Cos(y)), desk = near * 6.7;
            axes[0].At = new V3(-w - 1.7, 0, -3.8); axes[1].At = new V3(w + 2.1, 0, 0.9); axes[2].At = new V3(-w - 0.5, 6.7, -3.2);
            Fit(Scene, Box(-3.1, 3.1, 0, 6.1, -3.1, 3.1).Concat(new[] { desk - right * 5.5, desk + right * 5.95, desk + near * 0.6 - right * 2, new V3(-w, 3, -3), new V3(w, 3, 3), new V3(w + 1, 0, -3), axes[0].At - right * 0.8, axes[1].At + right * 0.9, axes[2].At + new V3(0, 0.3, 0) }), Yaw, 20, 62, 56, 6);
            // A box for every plate, one surface for each slab and each colour. The store is empty until it is opened.
            bool seen = open || !asked; string key = seen ? string.Concat(Every().Select(p => (char)('b' + group(p.a, p.b, p.c)))) : "";
            if (key != built)
            {
                built = key; for (int g = 0; g < 3; g++) for (int a = 0; a < N; a++)
                    { int a0 = a, g0 = g; boxes[g * N + a].Boxes(key == "" ? new (V3, V3)[0] : Every().Where(p => p.a == a0 && group(p.a, p.b, p.c) == g0).Select(p => { var m = new V3(0, Y(p.c), Z(p.b)); return (m - V3.One * Size, m + V3.One * Size); })); }
            }
            for (int i = 0; i < boxes.Length; i++) { var b = boxes[i]; b.Visible = b.Triangles.Length > 0; b.At = new V3(X(i % N), 0, 0); b.Scale = new V3(1, asked ? Math.Max(0.02, grow) : 1, 1); b.Colour = tints == null ? Slabs[i % N] : tints[i / N]; }
            var e = new List<(V3, V3)>(); double h = 6.12; foreach (double x in new[] { -w, w }) foreach (double z in new[] { -3.05, 3.05 }) { e.Add((new V3(x, 0.03, z), new V3(x, h, z))); }
            foreach (double q in new[] { 0.03, h }) { foreach (double z in new[] { -3.05, 3.05 }) e.Add((new V3(-w, q, z), new V3(w, q, z))); foreach (double x in new[] { -w, w }) e.Add((new V3(x, q, -3.05), new V3(x, q, 3.05))); }
            frame.Tubes(e.Select(l => (IList<V3>)new[] { l.Item1, l.Item2 }), 0.028, 4);
            for (int i = 0; i < N; i++) { marks[i].At = new V3(X(i), 0, -3.5); marks[N + i].At = new V3(w + 0.4, 0, Z(i)); marks[2 * N + i].At = new V3(-w - 0.32, Y(i), -3.2); }
            // The plate and the tiles
            for (int i = 0; i < 3; i++) digits[i].Text = plate[i] < 0 ? (i == place && place < 3 ? "_" : "") : $"{plate[i]}"; board.Visible = asked;
            for (int i = 0; i < N; i++) { bool ok = place > 2 || Fits(i); tiles[i].Visible = asked; tiles[i]["Tile"].Colour = ok ? "FDE68A" : "94A3B8"; tiles[i]["Tile"].Move = V3.Zero; faces[i].Colour = ok ? "0F172A" : "CBD5E1"; faces[i].Visible = asked; }
            for (int i = 0; i < 3; i++) digits[i].Visible = asked && digits[i].Text != "";
            lit.Visible = asked && place > 2; if (lit.Visible) lit.At = new V3(X(plate[0]), Y(plate[2]), Z(plate[1]));
        }

        // ---- the questions
        /// <summary>Another store for a question. Each plate gets a colour, or no box.</summary>
        void Store(string say, string form, Func<int, int, int, int> which, string[] colours = null, double apart = 0)
        { asked = false; open = false; group = which; tints = colours; pull.Value = apart; formula = $"`{form}`"; Message = say; }

        void Ask()
        {
            long Power(long b, int n) { long p = 1; for (int i = 0; i < n; i++) p *= b; return p; }
            int k = Random.Next(4, 7);
            Questions.Add(new Question
            {
                Concept = "Counting with repeats", Marks = 1, Level = 1, Ask = $"The PIN of a cellphone has {k} digits, from 0 to 9. A digit may be used more than once. How many different PINs are possible?",
                Reply = Reply.Exact($"{Power(10, k)}"), Slips = { new Slip { Code = "added-choices", Typed = () => $"{10 * k}", Help = "Every choice for the first digit goes with every choice for the second digit. Do you add or multiply?" }, new Slip { Code = "zero-left-out", Typed = () => $"{Power(9, k)}", Help = "Count the digits from 0 to 9 again. A PIN may start with 0." } },
                Working = () => new[] { $"`{string.Join(" * ", Enumerable.Repeat("10", k))} = 10^{k} = {Num(Power(10, k), 0)}`" },
                Show = () => Store("In this store, digits may repeat, so every place has the same number of choices. How many digits can you choose from on a phone?", "? * ? * ? * ...", (a, b, c) => 0)
            });
            int m = Random.Next(3, 6); long free = 1; for (int i = 0; i < m; i++) free *= 10 - i; string factors = string.Join(" * ", Enumerable.Range(0, m).Select(i => $"{10 - i}"));
            Questions.Add(new Question
            {
                Concept = "Counting without repeats", Marks = 2, Level = 2, Ask = $"A safe has a code of {m} digits, from 0 to 9. No digit may be repeated. How many different codes are possible?",
                Reply = Reply.Exact($"{free}"), Slips = { new Slip { Code = "used-repeats", Typed = () => $"{Power(10, m)}", Help = "That is right if digits may repeat. How many digits are left after the first one?" }, new Slip { Code = "zero-left-out", Typed = () => $"{free / 10 * (10 - m)}", Help = "How many digits are there from 0 to 9? A code may start with 0." } },
                Working = () => new[] { "Every place has one choice less than the place before.", $"`{factors} = {Num(free, 0)}`" },
                Show = () => Store("Without repeats, gaps open in the block. Every place has one choice less than the place before.", "? * ? * ? * ...", (a, b, c) => rounds[1].Ok(a, b, c) ? 0 : -1, null, 0.6)
            });
            int L = Random.Next(2, 4), D = 5 - L; string few = L == 2 ? "two letters and then three digits" : "three letters and then two digits";
            Questions.Add(new Question
            {
                Concept = "Letters and digits", Marks = 3, Level = 2, Ask = $"A province plans number plates with {few}. The vowels A, E, I, O and U are not used. Letters and digits may repeat. How many different plates are possible?",
                Reply = Reply.Exact($"{Power(21, L) * Power(10, D)}"),
                Slips = { new Slip { Code = "forbidden-letters", Typed = () => $"{Power(26, L) * Power(10, D)}", Help = "There are 26 letters in the alphabet. How many are left without the five vowels?" }, new Slip { Code = "added-choices", Typed = () => $"{Power(21, L) + Power(10, D)}", Help = "Every group of letters can go with every group of digits. Do you add or multiply?" }, new Slip { Code = "no-repeats", Typed = () => $"{(L == 2 ? 21 * 20 * 720L : 21 * 20 * 19 * 90L)}", Help = "Here letters and digits may repeat." } },
                Working = () => new[] { "Letters that may be used: `26 - 5 = 21`", $"`{string.Join(" * ", Enumerable.Repeat("21", L).Concat(Enumerable.Repeat("10", D)))} = {Num(Power(21, L) * Power(10, D), 0)}`" }
            });
            var (end, e) = Any(Random, new[] { ("odd", 5), ("more than 5", 4), ("less than 3", 3) }); long codes = 26 * 25 * e * 9 * 8;
            Questions.Add(new Question
            {
                Concept = "Fill the place with a rule first", Marks = 3, Level = 3, Ask = $"A ticket has two letters and then three digits, from 0 to 9. No letter and no digit may be repeated. The last digit must be {end}. How many different tickets are possible? All 26 letters may be used.",
                Reply = Reply.Exact($"{codes}"),
                Slips = { new Slip { Code = "rule-place-last", Typed = () => $"{26 * 25 * 10 * 9 * e}", Help = "One digit is already used in the last place. How many digits are left for the other two places?" }, new Slip { Code = "forgot-rule", Typed = () => $"{26 * 25 * 720}", Help = $"The last digit must be {end}. Fill that place first." }, new Slip { Code = "used-repeats", Typed = () => $"{26 * 26 * 100 * e}", Help = "No letter and no digit may be used twice." } },
                Working = () => new[] { $"Last digit first: {e} choices", "Then 9 and 8 digits are left for the other two places.", $"`26 * 25 * 9 * 8 * {e} = {Num(codes, 0)}`" },
                Show = () => Store("Here too the last place has a rule. Only some floors of the block are left. Fill the place with the rule first.", "? * ? * ?", (a, b, c) => rounds[2].Ok(a, b, c) ? 0 : -1)
            });

            int kind = Random.Next(3); string number = kind == 0 ? "even three-digit numbers" : kind == 1 ? "three-digit numbers that can be divided by 5" : "even numbers greater than 300"; string first = kind < 2 ? "It ends in 0" : "It starts with 4", second = kind == 0 ? "It ends in 2 or 4" : kind == 1 ? "It ends in 5" : "It starts with 3 or 5";
            bool Good(int a, int b, int c) => a != b && b != c && a != c && (kind == 0 ? a > 0 && c % 2 == 0 : kind == 1 ? a > 0 && c % 5 == 0 : a >= 3 && c % 2 == 0); bool Case(int a, int c) => kind < 2 ? c == 0 : a == 4;
            int all = Every().Count(p => Good(p.a, p.b, p.c)), one = Every().Count(p => Good(p.a, p.b, p.c) && Case(p.a, p.c)), two = all - one;
            string by1 = kind < 2 ? "5 * 4 * 1" : "1 * 4 * 2", by2 = kind == 0 ? "4 * 4 * 2" : kind == 1 ? "4 * 4 * 1" : "2 * 4 * 3"; string[] pair = { "2563EB", "F59E0B", "F59E0B" };
            Questions.Add(new Question
            {
                Concept = "Two rules that disturb each other", Marks = 4, Level = 4, Uses = new[] { "pull" }, Ask = $"You make three-digit numbers with the digits 0, 1, 2, 3, 4 and 5. No digit may be repeated, and a number can't start with 0. How many {number} can you make?",
                Reply = Reply.Exact($"{all}"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "one-case", Typed = () => kind == 0 ? "60" : kind == 1 ? "40" : "36", Help = kind < 2 ? "Some of your numbers start with 0. Count the numbers that end in 0 on their own." : "If the number starts with 4, the 4 can't be the last digit any more. Count these numbers on their own." },
                    new Slip { Code = "first-case-only", Typed = () => $"{one}", Help = "That is one group of the numbers. There is another group." }, new Slip { Code = "second-case-only", Typed = () => $"{two}", Help = "That is one group of the numbers. There is another group." }
                },
                Working = () => new[] { $"{first}: `{by1} = {one}`", $"{second}: `{by2} = {two}`", $"Together: `{one} + {two} = {all}`" },
                Show = () => Store($"These are the boxes that are left. The gaps are different from slab to slab. So make two groups. Group 1: {first.ToLowerInvariant()}. Group 2: {second.ToLowerInvariant()}.", "? + ? = ?", (a, b, c) => Good(a, b, c) ? 0 : -1, null, 0.5),
                Prove = () => Store($"Blue: {first.ToLowerInvariant()}. Orange: {second.ToLowerInvariant()}. Count the boxes in the slabs.", $"{by1} + {by2} = {all}", (a, b, c) => !Good(a, b, c) ? -1 : Case(a, c) ? 0 : 1, pair, 1)
            });
            int s0 = Random.Next(1, 10); bool odd = Random.Next(2) == 0; int e2 = (s0 % 2 == 1) == odd ? 4 : 5; int hit = 8 * 7 * e2, s1 = 2 + s0 % 2;
            Questions.Add(new Question
            {
                Concept = "Probability from counting", Marks = 3, Level = 3, Ask = $"A computer makes a code of four different digits, from 0 to 9, at random. What is the probability that the code starts with {s0} and ends with an {(odd ? "odd" : "even")} digit?",
                Reply = Reply.Exact(new Fraction(hit, 5040), rounded: 3),
                Slips = { new Slip { Code = "used-digit-counted", Typed = () => $"{8 * 7 * (9 - e2)}/5040", Help = $"Is {s0} itself an {(odd ? "odd" : "even")} digit? How many choices are left for the last place?" }, new Slip { Code = "used-repeats", Typed = () => $"{500}/10000", Help = "The four digits are different." } },
                Working = () => new[] { "`n(S) = 10 * 9 * 8 * 7 = 5040`", $"First digit: 1 choice. Last digit: {e2} choices. The other two: 8 and 7 choices.", $"`n(A) = 1 * 8 * 7 * {e2} = {hit}`", $"`P(A) = {hit}/5040 = {new Fraction(hit, 5040)}`" },
                Show = () => Store($"A smaller store: three different digits from 0 to 5. Every box has the same chance. The orange boxes start with {s1} and end with an {(odd ? "odd" : "even")} digit. Count your codes in the same way.", "P(A) = \"orange boxes\"/\"all the boxes\"", (a, b, c) => !rounds[1].Ok(a, b, c) ? -1 : a == s1 && (c % 2 == 1) == odd ? 1 : 0, pair, 1)
            });
        }
    }
}
