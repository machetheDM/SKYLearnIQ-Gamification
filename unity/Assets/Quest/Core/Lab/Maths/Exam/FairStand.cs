using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// The stand of a Grade 12 class at a market day, with six things on its wall: a word on shirts, outfits, bags in every pair of colours, the tickets
    /// of one hundred, bars for the buyers, and a bar that shows who wins a game of turns. The wall is at z = 0, and 1 unit is about 40 cm.
    /// </summary>
    public class FairStand : MathsProblem
    {
        enum On { Word, Outfits, Bags, Tickets, Buyers, Game }
        const string Grey = "CBD5E1", Orange = "F97316", Purple = "7C3AED", Blue = "2563EB", Green = "22C55E", Ink = "0F172A";
        static readonly Dictionary<string, string> Tint = new Dictionary<string, string> { ["red"] = "DC2626", ["blue"] = Blue, ["green"] = "15803D", ["black"] = "1F2937", ["purple"] = Purple, ["white"] = "F8FAFC", ["yellow"] = "FACC15", ["pink"] = "F472B6", ["orange"] = Orange };

        string word; int caps1, caps2, shirts1, shirts2, shirts3, shorts, sizes, wide, from, to, digit, hit; double rail, pc, pb, or; string[] bagColours, prints, players;   // the numbers and words of the problem
        LabChoice view, paint, light; LabSlider hundred, throws; int[] order; int held = -1; readonly int[] wear = { -1, -1, -1 }; string formula, built = ""; bool closed;
        readonly List<(On view, Action<bool> show)> parts = new List<(On, Action<bool>)>(); Prop[] letters; Sign[] marks, turns = new Sign[4]; Prop[][] rows; Prop[,] bags; readonly Shape[] squares = new Shape[4], bars = new Shape[5];

        public override string Id => "exam-probability-word-letters";
        public override string Title => "A stand at the market day";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Count words with equal letters and things in colours that may not go together, and use counts, sums and a series to calculate probabilities.";
        public override string[] Problem => new[]
        {
            "The Grade 12 class of a school in Thohoyandou has a stand at a market day. On its wall are shirts, caps, shorts and bags, and there is a game with a ring and a bottle.",
            $"Outfits: an outfit is one cap, one shirt and one pair of shorts. There are {caps1} orange and {caps2} blue caps, {shirts1} purple, {shirts2} white and {shirts3} yellow shirts, and {shorts} pairs of shorts. No two of these things are the same.",
            $"Bags: there are {sizes} sizes. The bag is {List(bagColours)}. The star on the bag is {List(prints)}. The star never has the same colour as the bag.",
            $"Tickets: the tickets for a lucky draw have the numbers {from}00 to {to}99.",
            $"Game: {players[0]} and {players[1]} take turns to throw a ring over a bottle. {players[0]} throws first. For both of them, the probability of a hit is {Num(hit / 10.0)} in every throw. The first one with a hit wins."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 10.1", "NSC November 2019 P1, question 11.2", "NSC May/June 2025 P1, question 11", "NSC May/June 2023 P1, question 10.2.1", "NSC November 2020 P1, question 11.3" };
        public override string Model => "Real players get better or tired. Here the probability of a hit stays the same in every throw.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`", "`S_oo = a/(1-r)` for `-1 < r < 1`" };

        static string List(string[] all) => string.Join(", ", all.Take(all.Length - 1)) + " or " + all[all.Length - 1];
        int Bags => sizes * (bagColours.Length * prints.Length - bagColours.Count(prints.Contains));

        protected override void Build()
        {
            word = Any(Random, new[] { "BOBOTIE", "ROOIBOS", "MOROGO", "PAPAYA", "MARULA", "PAWPAW" }); players = Mixed(Random, new[] { "Rudzani", "Pieter", "Mpho", "Shanti", "Vusi", "Chantel" }).Take(2).ToArray();
            caps1 = Random.Next(2, 5); caps2 = Random.Next(2, 5); shirts1 = Random.Next(2, 4); shirts2 = Random.Next(2, 4); shirts3 = Random.Next(1, 3); shorts = Random.Next(3, 6);
            int both = Random.Next(2, 4); do { bagColours = Mixed(Random, new[] { "red", "blue", "green", "black", "purple" }).Take(Random.Next(4, 6)).ToArray(); prints = Mixed(Random, bagColours.Take(both).Concat(Mixed(Random, new[] { "white", "yellow", "pink", "orange" }).Take(Random.Next(5, 7) - both))); } while (bagColours.Length == 4 && prints.Length == 6);
            do { sizes = Random.Next(3, 7); wide = Any(Random, new[] { 6, 7, 8, 9, 11, 12 }); } while (Bags * wide % 100 == 0 || Bags * wide % 100 < 15 && Bags * wide < 300); rail = Math.Floor(Bags * wide / 100.0) + Random.Next(2);
            from = Random.Next(1, 5); to = Math.Min(9, from + Random.Next(3, 6)); do digit = Random.Next(from, to + 1); while (from == 5 && digit == 5); hit = Any(Random, new[] { 2, 3, 4, 6 });
            int c = Random.Next(6, 11), b = Random.Next(4, 9), shared = Random.Next(2) == 0 ? 0 : Random.Next(1, 4); while (shared * 20 == c * b) shared++; pc = c / 20.0; pb = b / 20.0; or = (c + b - shared) / 20.0;

            Scene.Room = "ProbabilityExamStand"; view = Choice("view", "Look at", new[] { "Word", "Outfits", "Bags", "Tickets", "Buyers", "Game" }, () => { Clear(); Message = Hello(); });
            Words(); Outfits(); BagWall(); Tickets(); Buyers(); Game(); Ask(); Read("On the wall", Seen); Formula = () => $"`{formula ?? new[] { "n! = n * (n-1) * (n-2) * ... * 1", "\"cap\" * \"shirt\" * \"shorts\"", "\"sizes\" * \"bags on the wall\"", "P(\"not \"A) = 1 - P(A)", "P(C \"or\" B) = P(C) + P(B) - P(C \"and\" B)", "S_oo = a/(1-r)" }[view.Index]}`"; Message = Hello(); Pose(9);
        }

        // ---- the six walls
        On Wall => (On)view.Index;
        Prop Hang(On on, string model, double x, double y, double z, double scale) { var p = Scene.Add(model, x, y, z); p.Scale = scale; parts.Add((on, v => p.Visible = v)); return p; }
        Sign Write(On on, string text, double x, double y, double pixels = 14, double z = 0) { var s = Scene.Label(text, x, y, z, 0.3, Ink); s.Pixels = pixels; s.Card = false; parts.Add((on, v => s.Visible = v)); return s; }
        Shape Paint(On on, string colour) { var s = Scene.Shape(colour); parts.Add((on, v => s.Visible = v)); return s; }
        void Tap(On on, Prop p, string id, string name, Action press) { p.Tap = id; var b = Button(id, name, press); b.InScene = true; b.Visible = () => Wall == on; }
        static (V3, V3) Block(double x0, double x1, double y, double high, double z = 0) => (new V3(x0, y - high / 2, z - 0.08), new V3(x1, y + high / 2, z + 0.2));

        void Words()
        {
            int n = word.Length; letters = new Prop[n]; marks = new Sign[n]; Paint(On.Word, "475569").Tube(new[] { new V3(-7.6, 4.6, -0.3), new V3(7.6, 4.6, -0.3) }, 0.04, 6);
            for (int i = 0; i < n; i++) { int me = i; letters[i] = Hang(On.Word, "ProbabilityShirt", 0, 4.6, -0.3, 1.25); marks[i] = Scene.Display(letters[i], "Letter", 0.7, "FFFFFF"); var m = marks[i]; parts.Add((On.Word, v => m.Visible = v)); Tap(On.Word, letters[i], "letter" + i, $"Letter {i + 1}, {word[i]}", () => Swap(me)); }
            paint = Choice("paint", "Equal letters", new[] { "Different colours", "The same colour" }); paint.Visible = () => Wall == On.Word; order = Enumerable.Range(0, n).ToArray();
        }
        string Spelt => string.Concat(order.Select(i => word[i]));
        void Swap(int me)
        {
            if (held < 0 || held == me) { held = held == me ? -1 : me; Message = held < 0 ? "Tap a shirt." : "Now tap the shirt that must change places with it."; return; }
            string was = Spelt; int a = Array.IndexOf(order, held), b = Array.IndexOf(order, me); (order[a], order[b]) = (order[b], order[a]); held = -1; Message = was == Spelt ? $"Two shirts changed places, but you still read {Spelt}. It is the same word." : $"A new word: {Spelt}.";
        }

        void Outfits()
        {
            rows = new[] { ("ProbabilityExamCap", caps1 + caps2, 5.55, 1.05), ("ProbabilityShirt", shirts1 + shirts2 + shirts3, 4.2, 0.85), ("ProbabilityExamShorts", shorts, 1.45, 1.05) }.Select((r, row) => Enumerable.Range(0, r.Item2).Select(i =>
            {
                var p = Hang(On.Outfits, r.Item1, (i - (r.Item2 - 1) / 2.0) * 1.62 + 0.75, r.Item3, 0, r.Item4); Tap(On.Outfits, p, $"wear{row}-{i}", $"{new[] { "Cap", "Shirt", "Shorts" }[row]} {i + 1}", () => Wear(row, i)); return p;
            }).ToArray()).ToArray(); 
            foreach (var (t, y) in new[] { ("Caps", 5.55), ("Shirts", 3.6), ("Shorts", 1.45) }) Write(On.Outfits, t, -6.85, y);
            string[] blues = { "475569", "0F766E", "78716C", "1D4ED8", "9A3412" }; for (int i = 0; i < shorts; i++) rows[2][i]["Shorts"].Colour = blues[i];
        }
        string Colour(int row, int i) => row == 0 ? i < caps1 ? "orange" : "blue" : i < shirts1 ? "purple" : i < shirts1 + shirts2 ? "white" : "yellow";
        bool Clash(int row, int i) => row < 2 && wear[1 - row] >= 0 && (row == 0 ? Colour(0, i) == "orange" && Colour(1, wear[1]) == "purple" : Colour(1, i) == "purple" && Colour(0, wear[0]) == "orange");
        void Wear(int row, int i)
        {
            if (wear[row] == i) wear[row] = -1; else if (Clash(row, i)) { Message = "Orange and purple don't go together in one outfit. Take one of them off first."; return; } else wear[row] = i;
            Message = wear.All(w => w >= 0) ? "This is one outfit. Tap other things to make another one." : "Choose one thing in each row. Tap it again to put it back.";
        }

        void BagWall()
        {
            int n = bagColours.Length, m = prints.Length; bags = new Prop[n, m]; double X(int i) => (i - (n - 1) / 2.0) * 2.1 + 1.2; double Y(int k) => 5.45 - k * 1.06;
            for (int i = 0; i < n; i++) { Write(On.Bags, bagColours[i], X(i), 6.35, 13); for (int k = 0; k < m; k++) { var p = bags[i, k] = Hang(On.Bags, "ProbabilityExamBag", X(i), Y(k), 0, 1.06); p["Bag"].Colour = Tint[bagColours[i]]; p["Print"].Colour = Tint[prints[k]]; } }
            for (int k = 0; k < m; k++) Write(On.Bags, prints[k], -5.6, Y(k), 13); Write(On.Bags, "Star", -5.6, 6.35, 13);
        }

        void Tickets()
        {
            for (int i = 0; i < 10; i++) { Write(On.Tickets, $"{i}", Cell(0, i).x, 6.0, 13); Write(On.Tickets, $"{i}", -5.55, Cell(i, 0).y, 13); } Write(On.Tickets, "Units digit", 0.4, 6.55, 13); Write(On.Tickets, "Tens", -6.75, Cell(4, 0).y, 13);
            for (int i = 0; i < 4; i++) squares[i] = Paint(On.Tickets, new[] { "E2E8F0", "7DB4FF", "1D4ED8", Green }[i]);
            hundred = Slider("hundred", "First digit", from, to, 1, digit == from ? to : from); light = Choice("light", $"Colour the tickets with a {digit}", new[] { "No", "As tens digit", "As units digit", "Both" }); hundred.Visible = light.Visible = () => Wall == On.Tickets;
        }
        static (double x, double y) Cell(int tens, int units) => (-4.6 + 1.12 * units, 5.5 - 0.6 * tens);

        void Buyers()
        {
            foreach (var (i, colour) in new[] { (0, Orange), (1, Blue), (2, "94A3B8"), (3, "DC2626") }) bars[i] = Paint(On.Buyers, colour); double[] y = { 5.4, 3.6, 1.8 }; string[] name = { "Cap", "Bag", "Cap or bag" }; double[] p = { pc, pb, or };
            for (int i = 0; i < 3; i++) { Write(On.Buyers, name[i], -6.35, y[i], 13); var s = Write(On.Buyers, Num(p[i]), 0, y[i], 14, -0.4); int me = i; parts.Add((On.Buyers, _ => s.At = new V3(Along(me == 1 && closed ? pc + pb / 2 : p[me] / 2), me == 1 && closed ? y[0] : y[me], -0.4))); s.Card = true; }
            var line = Paint(On.Buyers, "475569"); line.Boxes(Enumerable.Range(0, 11).Select(i => Block(Along(i / 10.0) - 0.02, Along(i / 10.0) + 0.02, 0.65, i % 5 == 0 ? 0.4 : 0.22)).Append(Block(Along(0), Along(1), 0.65, 0.05))); foreach (double v in new[] { 0, 0.5, 1 }) Write(On.Buyers, Num(v), Along(v), 0.1, 13);
        }
        static double Along(double p) => -4.7 + 11.6 * p;

        void Game()
        {
            foreach (var (i, colour) in new[] { (0, Orange), (1, Blue), (2, Grey) }) gameBars[i] = Paint(On.Game, colour); for (int i = 0; i < 4; i++) { turns[i] = Write(On.Game, $"{i + 1}", 0, 5, 14, -0.4); turns[i].Card = true; }
            for (int i = 0; i < 2; i++) { var p = Hang(On.Game, "ProbabilityLearner", i == 0 ? -4.6 : 4.6, -0.55, -1.4, 1.35); p["Shirt"].Colour = i == 0 ? Orange : Blue; p["Skin"].Colour = Skins[Random.Next(6)]; Write(On.Game, players[i], i == 0 ? -4.6 : 4.6, 2.05, 14, -1.4).Card = true; }
            Hang(On.Game, "ProbabilityExamBottle", 0, -0.55, -1.4, 1.5); var ring = Paint(On.Game, "DC2626"); ring.Tube(Enumerable.Range(0, 25).Select(i => new V3(0.55 * Math.Cos(i * Math.PI / 12), -0.47, -1.4 + 0.55 * Math.Sin(i * Math.PI / 12))).ToArray(), 0.05, 6); Write(On.Game, "Who has won?", 0, 6.4);
            throws = Slider("throws", "Throws", 0, 30, 1, 1); throws.Visible = () => Wall == On.Game;
        }
        readonly Shape[] gameBars = new Shape[3]; double Miss => 1 - hit / 10.0;
        static double Bar(double p) => -6 + 12 * p;

        string Seen() => Wall == On.Word ? Spelt : Wall == On.Outfits ? $"{wear.Count(w => w >= 0)} of 3 things" : Wall == On.Bags ? "one size" : Wall == On.Tickets ? $"{hundred.Value:0}00 to {hundred.Value:0}99" : Wall == On.Buyers ? "probabilities" : throws.Value == 1 ? "after 1 throw" : $"after {throws.Value:0} throws";
        string Hello() => new[]
        {
            "Tap two shirts, and they change places. When do you read a new word, and when not?", "Tap a cap, a shirt and a pair of shorts to make an outfit.", "Every column is a colour of the bag, and every row is a colour of the star. The wall shows one size.",
            "One square is one ticket. The rows are the tens digits, and the columns are the units digits. Move the slider for the first digit.", "The length of a bar is a probability.", "The whole bar is 1. An orange or a blue part is the probability that somebody wins with this throw. Move the slider."
        }[view.Index];
        void Clear() { formula = null; closed = false; held = -1; for (int i = 0; i < 3; i++) wear[i] = -1; order = Enumerable.Range(0, word.Length).ToArray(); paint.Index = 0; light.Index = 0; }
        Action Look(On on, string say, string form = null, Action also = null) => () => { view.Index = (int)on; Clear(); Message = say; formula = form; closed = form != null; also?.Invoke(); };

        protected override void Pose(double dt)
        {
            Fit(Scene, Box(-7.7, 7.7, -0.4, 6.8, -0.3, 0), 0, 4, 60, 56, 6); foreach (var (on, show) in parts) show(on == Wall);
            string[] tones = { "DC2626", Blue, "15803D", "B45309", Purple, "0E7490", "DB2777" };
            for (int i = 0; i < letters.Length; i++) { var p = letters[i]; int at = Array.IndexOf(order, i); double x = (at - (letters.Length - 1) / 2.0) * 2.1, z = held == i ? -0.8 : -0.3; p.At = dt > 5 ? new V3(x, 4.6, z) : new V3(Ease(p.At.X, x, 8, dt), 4.6, Ease(p.At.Z, z, 10, dt)); p["Shirt"].Colour = tones[paint.Index == 1 ? word.IndexOf(word[i]) : i]; marks[i].Text = $"{word[i]}"; }
            for (int r = 0; r < 3; r++) for (int i = 0; i < rows[r].Length; i++) { var p = rows[r][i]; bool on = wear[r] == i; p.At = new V3(p.At.X, p.At.Y, dt > 5 ? 0 : Ease(p.At.Z, on ? -0.9 : 0, 10, dt)); p.Scale = (r == 1 ? 0.85 : 1.05) * (on ? 1.3 : 1); if (r < 2) p[r == 0 ? "Cap" : "Shirt"].Colour = Clash(r, i) ? Grey : new Dictionary<string, string> { ["orange"] = Orange, ["blue"] = Blue, ["purple"] = Purple, ["white"] = "FFFFFF", ["yellow"] = "FACC15" }[Colour(r, i)]; }
            if (Wall == On.Bags) for (int i = 0; i < bagColours.Length; i++) for (int k = 0; k < prints.Length; k++) if (closed && bagColours[i] == prints[k]) bags[i, k].Visible = false;
            if (Wall == On.Game) { double x = 0; for (int i = 0; i < 4; i++) { double part = Math.Pow(Miss, i) * hit / 10; turns[i].Visible = i < throws.Value && part > 0.05; turns[i].At = new V3(Bar(x + part / 2), 5, -0.4); x += part; } }
            string key = $"{hundred.Value} {light.Index} {throws.Value} {closed}"; if (key == built) return; built = key;
            var list = squares.Select(_ => new List<(V3, V3)>()).ToArray();
            for (int t = 0; t < 10; t++) for (int u = 0; u < 10; u++) { int seen = (light.Index % 2 == 1 && t == digit ? 1 : 0) + (light.Index >= 2 && u == digit ? 1 : 0), many = (t == digit ? 1 : 0) + (u == digit ? 1 : 0) + ((int)hundred.Value == digit ? 1 : 0); var (x, y) = Cell(t, u); list[closed ? many == 1 ? 3 : 0 : seen].Add(Block(x - 0.52, x + 0.52, y, 0.52)); }
            for (int i = 0; i < 4; i++) squares[i].Boxes(list[i]);
            bars[0].Boxes(new[] { Block(Along(0), Along(pc), 5.4, 1.1) }); bars[1].Boxes(new[] { closed ? Block(Along(pc), Along(pc + pb), 5.4, 1.1) : Block(Along(0), Along(pb), 3.6, 1.1) }); bars[2].Boxes(new[] { Block(Along(0), Along(or), 1.8, 1.1) }); bars[3].Boxes(closed && pc + pb - or > 0.001 ? new[] { Block(Along(or), Along(pc + pb), 4.65, 0.2) } : new (V3, V3)[0]);
            var won = gameBars.Select(_ => new List<(V3, V3)>()).ToArray(); double sum = 0, first = 0; for (int i = 0; i < throws.Value; i++) { double part = Math.Pow(Miss, i) * hit / 10, gap = Math.Min(0.012, 2 * part); won[i % 2].Add(Block(Bar(sum) + gap, Bar(sum + part) - gap, 5, 1.6)); if (i % 2 == 0) { if (closed) won[0].Add(Block(Bar(first), Bar(first + part), 3.2, 0.8)); first += part; } sum += part; }
            won[2].Add(Block(Bar(sum), Bar(1), 5, 1.6)); for (int i = 0; i < 3; i++) gameBars[i].Boxes(won[i]);
        }

        // ---- the questions
        void Ask()
        {
            string N(long v) => Num(v, 0); int n = word.Length; var equal = word.GroupBy(l => l).Where(g => g.Count() > 1).Select(g => (letter: g.Key, times: g.Count())).ToArray(); long words = Factorial(n) / equal.Aggregate(1L, (x, y) => x * Factorial(y.times)), product = equal.Aggregate(1L, (x, y) => x * y.times); string low = string.Join(" * ", equal.Select(g => $"{g.times}!"));
            var letterSlips = new List<Slip> { new Slip { Code = "treated-as-different", Typed = () => $"{Factorial(n)}", Help = "If two equal letters change places, you still read the same word. How often did you count each word?" } };
            if (equal.Length > 1) letterSlips.Add(new Slip { Code = "one-letter-only", Typed = () => $"{Factorial(n) / Factorial(equal[0].times)}", Help = $"{equal[0].letter} is not the only letter that you see more than once." }); if (Factorial(n) / product != words) letterSlips.Add(new Slip { Code = "divided-by-count", Typed = () => $"{Factorial(n) / product}", Help = $"In how many orders can {equal.Max(g => g.times)} equal letters stand?" });
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Equal letters are the same", Marks = 2, Level = 2, Ask = $"The class prints one letter on each shirt, and hangs the {n} letters of {word} in a row. A \"word\" need not mean anything. Equal letters look the same. How many different words can the row show?", Reply = Reply.Exact($"{words}"), Slips = letterSlips,
                Working = () => new[] { $"{n} letters, with {string.Join(" and ", equal.Select(g => $"{g.times} times {g.letter}"))}: `({n}!)/({low})`", $"`= {N(words)}`" },
                Show = Look(On.Word, $"Tap two shirts with the letter {equal[0].letter}. They have different colours, and they change places. Do you read a new word?"),
                Prove = Look(On.Word, $"Now equal letters have the same colour. All the `{n}!` orders show each word `{low}` times, so we divide.", $"({n}!)/({low}) = {N(words)}", () => paint.Index = 1)
            });
            int caps = caps1 + caps2, shirts = shirts1 + shirts2 + shirts3, all = caps * shirts * shorts, bad = caps1 * shirts1 * shorts;
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Two colours that don't go together", Marks = 3, Level = 3, Ask = "Nobody wears orange and purple at the same time. How many different outfits are possible?", Reply = Reply.Exact($"{all - bad}"),
                Slips = { new Slip { Code = "rule-forgotten", Typed = () => $"{all}", Help = "That is the number of outfits without the rule. How many of them have orange and purple?" }, new Slip { Code = "counted-the-bad", Typed = () => $"{bad}", Help = "That is the number of outfits with orange and purple. Nobody wears these." }, new Slip { Code = "shorts-forgotten", Typed = () => $"{all - caps1 * shirts1}", Help = "Every orange cap with a purple shirt can also go with each pair of shorts." }, new Slip { Code = "both-colours-left-out", Typed = () => $"{caps2 * (shirts2 + shirts3) * shorts}", Help = "An orange cap with a white shirt is allowed. Only orange and purple together are not." }, new Slip { Code = "added-choices", Typed = () => $"{caps + shirts + shorts}", Help = "Every cap can go with every shirt. Do you add or multiply?" } },
                Working = () => new[] { $"All the outfits: `{caps} * {shirts} * {shorts} = {all}`", $"Orange cap and purple shirt: `{caps1} * {shirts1} * {shorts} = {bad}`", $"`{all} - {bad} = {all - bad}`" },
                Show = Look(On.Outfits, "An orange cap is chosen. The grey shirts can't go with it. Now tap a blue cap. What changes?", null, () => wear[0] = 0),
                Prove = Look(On.Outfits, $"Each of the {caps1} orange caps loses {shirts1} purple shirts, and each of these pairs could have {shorts} pairs of shorts.", $"{all} - {caps1} * {shirts1} * {shorts} = {all - bad}", () => wear[0] = 0)
            });
            int a = bagColours.Length, b = prints.Length, m = bagColours.Count(prints.Contains), count = Bags; string same = string.Join(" and ", bagColours.Where(prints.Contains)), need = Num(count * wide / 100.0); Question kinds; bool fits = rail > count * wide / 100.0;
            Questions.Add(kinds = new Question
            {
                Number = "1.3.1", Concept = "The same colour twice is not allowed", Marks = 4, Level = 3, Ask = "A size, a colour for the bag and a colour for the star make one kind of bag. How many different kinds of bags are there?", Reply = Reply.Exact($"{count}"),
                Slips = { new Slip { Code = "rule-forgotten", Typed = () => $"{sizes * a * b}", Help = "The star never has the same colour as the bag. Which pairs of colours must go?" }, new Slip { Code = "sizes-forgotten", Typed = () => $"{a * b - m}", Help = "That is the number for one size. How many sizes are there?" }, new Slip { Code = "one-pair-only", Typed = () => $"{sizes * a * b - m}", Help = "Each pair of equal colours is there in every size." }, new Slip { Code = "less-for-every-bag", Typed = () => $"{sizes * a * (b - 1)}", Help = $"Not every colour of the bags is also a colour for the star. Look at {bagColours.First(x => !prints.Contains(x))}." } },
                Working = () => new[] { $"{char.ToUpperInvariant(same[0]) + same.Substring(1)} bags: `{sizes} * {m} * {b - 1} = {sizes * m * (b - 1)}`", $"The other colours of bags: `{sizes} * {a - m} * {b} = {sizes * (a - m) * b}`", $"`{sizes * m * (b - 1)} + {sizes * (a - m) * b} = {count}`", $"Or: `{sizes} * {a} * {b} - {sizes} * {m} = {count}`" },
                Show = Look(On.Bags, "Here every colour of the bag meets every colour of the star, for one size. On which bags can you not see the star?"),
                Prove = Look(On.Bags, $"The bags with a star of the same colour are gone. {a * b - m} bags are left for one size, and there are {sizes} sizes.", $"{sizes} * ({a} * {b} - {m}) = {count}")
            });
            Questions.Add(new Question
            {
                Number = "1.3.2", Concept = "Space for all of them", Marks = 1, Level = 2, Unit = "m", Ask = $"The class wants to hang one bag of each kind on a rail. Each bag needs {wide} cm of the rail. How many metres of rail do they need?", Reply = Reply.Exact(need),
                Slips = { new Slip { Code = "centimetres", Typed = () => $"{count * wide}", Help = "That is the length in centimetres. How many centimetres are 1 metre?" }, new Slip { Code = "divided", Typed = () => new Fraction(count, wide).ToString(), Help = $"Each bag needs {wide} cm. Do you multiply or divide?" } },
                Follow = () => { double mine = kinds.TypedValue; return kinds.Missed && mine >= 1 && mine < 1e5 && mine == Math.Floor(mine) ? Reply.Exact(Num(mine * wide / 100, 2)) : null; }, Working = () => new[] { $"`{count} * {wide} = {count * wide}` cm `= {need}` m" }
            });
            Questions.Add(new Question
            {
                Number = "1.3.3", Concept = "Is there enough space?", Marks = 1, Level = 1, Ask = $"The rail is {Num(rail)} m long. Is there enough space for one bag of each kind?", Options = new[] { "Yes", "No" }, KeepOrder = true, Right = fits ? 0 : 1, Why = $"They need {need} m of rail, and this is {(fits ? "less" : "more")} than {Num(rail)} m.", Working = () => new[] { $"`{need} {(fits ? "<" : ">")} {Num(rail)}`, so there is {(fits ? "enough" : "not enough")} space." }
            });
            int others = to - from, tickets = 100 * (others + 1), one = 81 + 18 * others; var not = new Fraction(tickets - one, tickets);
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Not exactly one of a digit", Marks = 4, Level = 3, Uses = new[] { "hundred", "light" }, Ask = $"One ticket is drawn at random. Calculate the probability that its number does NOT have exactly one {digit} in it.", Reply = Reply.Exact(not, rounded: 2),
                Slips = { new Slip { Code = "forgot-complement", Typed = () => new Fraction(one, tickets).ToString(), Help = $"That is the probability that the number does have exactly one {digit}." }, new Slip { Code = "no-digit-at-all", Typed = () => new Fraction(81 * others, tickets).ToString(), Help = $"That counts the numbers without a {digit}. Numbers with two or three of them also don't have exactly one." }, new Slip { Code = "count-for-probability", Typed = () => $"{tickets - one}", Help = "That is the number of tickets. Now compare it with all the tickets." } },
                Working = () => new[] { $"The first digit is {digit}: `1 * 9 * 9 = 81`", $"The tens digit or the units digit is {digit}: `{others} * 1 * 9 + {others} * 9 * 1 = {18 * others}`", $"There are {tickets} tickets, and `81 + {18 * others} = {one}` of them have exactly one {digit}.", $"`P = 1 - {one}/{tickets} = {not} ≈ {Num(not.Value, 2)}`" },
                Show = Look(On.Tickets, $"Colour the tickets with a {digit} as tens digit, and then those with a {digit} as units digit. Which ticket has both? Then move the first digit to {digit}. Which tickets have exactly one {digit} now?"),
                Prove = Look(On.Tickets, $"The green tickets have exactly one {digit}: 81 in this hundred, and 18 in each other hundred. Move the first digit.", $"P = 1 - {one}/{tickets} = {not}", () => hundred.Value = digit)
            });
            double shared = Math.Round(pc + pb - or, 2); string sum = $"P(C \"and\" B) = {Num(pc)} + {Num(pb)} - {Num(or)} = {Num(shared)}", wrong = $"`P(C \"and\" B) = {Num(pc)} * {Num(pb)} = {Num(pc * pb)}`"; bool apart = shared == 0;
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Test for mutually exclusive events", Marks = 2, Level = 2, Ask = $"A person at the stand is chosen at random. `C` is the event that this person buys a cap, and `B` is the event that this person buys a bag. `P(C) = {Num(pc)}`, `P(B) = {Num(pb)}` and `P(C \"or\" B) = {Num(or)}`. Are `C` and `B` mutually exclusive?",
                Options = apart ? new[] { $"Yes, because `{sum}`", $"No, because {wrong}, and this is not 0", "No, because `P(C \"or\" B)` is not 1", "No, because `P(C)` and `P(B)` are not 0" } : new[] { $"No, because `{sum}`, and this is not 0", $"No, because {wrong}, and this is not 0", "Yes, because `P(C \"or\" B)` is less than 1", $"Yes, because `P(C) + P(B)` is not {Num(or)}" }, Right = 0,
                Why = apart ? "Nobody buys both. So the events are mutually exclusive." : "Some people buy both. So the events are not mutually exclusive.", Slips = { new Slip { Code = "used-independent", Option = 1, Help = "`P(C) * P(B)` is right only for independent events. Nobody says that these events are independent." } },
                Working = () => new[] { "`P(C \"or\" B) = P(C) + P(B) - P(C \"and\" B)`", $"`{sum}`", apart ? "`P(C \"and\" B) = 0`, so the events are mutually exclusive." : "`P(C \"and\" B) != 0`, so the events are not mutually exclusive." },
                Show = Look(On.Buyers, "In your mind, put the blue bar at the end of the orange bar. Are they together as long as the grey bar? What does it mean if they are longer?"),
                Prove = Look(On.Buyers, apart ? "Together, the two bars are just as long as the grey bar. Nobody is counted twice." : $"Together, the two bars are longer than the grey bar. The red line shows the difference: {Num(shared)}. These people buy both, so they are counted twice.", sum)
            });
            string p = Num(hit / 10.0), q = Num(Miss); var win = new Fraction(10, 20 - hit);
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Taking turns until the first hit", Marks = 3, Level = 4, Uses = new[] { "throws" }, Ask = $"Calculate the probability that {players[0]}, who throws first, wins the game.", Reply = Reply.Exact(win, rounded: 2),
                Slips = { new Slip { Code = "first-throw-only", Typed = () => p, Help = $"{players[0]} can also win later: with throw 3, 5, 7 and so on." }, new Slip { Code = "wrong-ratio", Typed = () => "1", Help = $"You added the parts of both players. Between two throws of {players[0]}, two throws must miss. What is `r`?" }, new Slip { Code = "same-chance", Typed = () => "0.5", Help = $"The two have the same probability in each throw, but {players[0]} always throws first." }, new Slip { Code = "two-turns-only", Typed = () => Num(hit / 10.0 * (1 + Miss * Miss), 6), Help = "You stopped after the second turn. The game can go on for ever, so use a sum to infinity." } },
                Working = () => new[] { $"`P = {p} + {q} * {q} * {p} + {q}^4 * {p} + ...`", $"This is a geometric series with `a = {p}` and `r = {q}^2 = {Num(Miss * Miss)}`: `P = {p}/(1 - {Num(Miss * Miss)})`", $"`= {win} ≈ {Num(win.Value, 2)}`" },
                Show = Look(On.Game, $"With throw 1, {players[0]} wins the first orange part. With which throws can {players[0]} still win? What must happen before such a throw?", null, () => throws.Value = 2),
                Prove = Look(On.Game, $"The lower bar has all the parts of {players[0]}, one after the other. Each part is {Num(Miss * Miss)} times as long as the one before.", $"P = {p}/(1 - {q}^2) = {win}", () => throws.Value = 30)
            });
        }
    }
}
