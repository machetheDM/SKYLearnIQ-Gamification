using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Five learners with letters on their shirts sit on five chairs on the stage of a school hall. The board behind them has one small row of
    /// colours for each of the 120 orders. So "the orders inside the block" are the rows of one little group, and a rule takes rows away.
    /// 1 unit is about 70 cm.
    /// </summary>
    public class SeatsInARow : MathsActivity
    {
        const int N = 5; const double Size = 1.6, Gap = 2.9, Back = 3, Front = -1.4;
        static readonly string[] Warm = { "DC2626", "F59E0B", "DB2777" }, Cool = { "2563EB", "16A34A", "7C3AED", "0891B2", "475569" };
        enum Is { Free, Together, Apart, Ends, Letters }
        /// <summary>A rule for the row. Who are the learners that the rule is about. A, B and Plan are the right numbers and calculation.</summary>
        class Rule
        {
            public Is Is; public int[] Who = new int[0]; public string Letters = "ABCDE", Words, Short, Done; public int A, B = 1, Plan;
            public bool Ok(int[] row)
            {
                var at = Who.Select(w => Array.IndexOf(row, w)).ToArray();
                return Is == Is.Free || Is == Is.Letters || Is == Is.Ends && at.Min() == 0 && at.Max() == N - 1 || Is == Is.Together && at.Max() - at.Min() == Who.Length - 1 || Is == Is.Apart && at.Max() - at.Min() > 1;
            }
        }

        Rule[] rounds; int round; bool asked = true, open; readonly int[] seat = new int[N]; readonly HashSet<string> made = new HashSet<string>();
        string letters = "ABCDE", formula = "", built = ""; string[] tints = new string[N]; int[][] rows; int block = 6; Func<int[], int> state; int[][] groups = new int[0][]; string word = "";
        LabSlider a, b; LabChoice plan, paint;
        readonly ProbabilityPerson[] people = new ProbabilityPerson[N]; readonly Prop[] chairs = new Prop[N], shirts = new Prop[7]; readonly Sign[] chests = new Sign[N], marks = new Sign[7]; readonly Shape[] cells = new Shape[N + 2]; Shape mat, lit, line; Sign head;

        public override string Id => "seats-in-a-row";
        public override string Title => "Who sits where?";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Count the orders in which people or letters can stand in a row, with factorials such as `5!`.";
        public override string[] Method => new[]
        {
            "Read the rule of the round. Tap a learner to give them the next empty chair. Tap a learner on a chair to let them stand up.",
            "Each full row that the rule allows goes onto the board. Make two or three.",
            "Now calculate the number of all the orders. Set the numbers, and choose the calculation.",
            "Fill the board. If your calculation is right, it shows all the orders. Look at the small groups of rows.",
            "Record the round, and do all five."
        };
        public override string Model => "Only the order counts here. We don't ask if an order is a good one, and in the last round a \"word\" need not mean anything.";
        public override string[] DataSheet => new[] { "`n! = n * (n-1) * (n-2) * ... * 2 * 1`", "People or things that stay together: treat them as one block.", "`P(A) = (n(A))/(n(S))`" };

        protected override void Build()
        {
            Scene.Room = "ProbabilityHall";
            for (int i = 0; i < N; i++)
            {
                int me = i; chairs[i] = Scene.Add("ProbabilityChair", Chair(i).X, 0, Back); chairs[i].Scale = Size; people[i] = new ProbabilityPerson(Scene, i, Size) { Speed = 11 }; people[i].Stand(Home(i)); people[i].Prop.Tap = "learner" + i;
                chests[i] = new Sign { Id = "chest" + i, Parent = people[i].Prop, At = new V3(0, 0.84, -0.2), Size = 0.36, Colour = "FFFFFF" }; Scene.Signs.Add(chests[i]);
                var press = Button("learner" + i, "", () => Tap(me)); press.InScene = true; press.Text = () => $"Learner {letters[me]}"; press.Enabled = () => asked;
            }
            for (int i = 0; i < shirts.Length; i++) { shirts[i] = Scene.Add("ProbabilityShirt"); shirts[i].Scale = 1.2; marks[i] = Scene.Display(shirts[i], "Letter", 0.62, "FFFFFF"); }
            for (int i = 0; i < cells.Length; i++) cells[i] = Scene.Shape("CBD5E1", 1, true); mat = Scene.Shape("FDE68A"); lit = Scene.Shape("0F172A", 1, true); line = Scene.Shape("475569").Tube(new[] { new V3(-12, 3.3, 1.5), new V3(12, 3.3, 1.5) }, 0.04, 6);
            head = Scene.Label("", 0, 9.1, 5.1); head.Pixels = 14; head.Card = false;
            a = Slider("a", "", 1, 6, 1, 1); a.Visible = () => asked && !open; b = Slider("b", "", 1, 5, 1, 1); b.Visible = () => asked && !open && round > 0;
            plan = Choice("plan", "Calculation", new[] { "`a! * b!`", "`5! - a! * b!`", "`(a!)/(b!)`" }); plan.Visible = () => asked && !open && round > 0;
            Button("open", "Fill the board", Open, true).Visible = () => asked && !open;
            Button("clear", "Everyone stands up", () => { Rise(); Message = "The chairs are empty. Tap a learner for the first chair."; }).Visible = () => asked && seat.Any(p => p >= 0);
            paint = Choice("paint", "", new[] { "Two colours", "One colour" }, Painted); paint.Visible = () => asked && open && Now.Is == Is.Letters;
            Button("next", "Next round", () => { round = Enumerable.Range(1, N).Select(i => (round + i) % N).First(i => !Has(i)); Task(); }, true).Visible = () => asked && Has(round) && rounds.Any(r => !Table.Rows.Any(t => t[0].Text == r.Short));
            Button("back", "Back to the round", Task, true).Visible = () => !asked;
            Read("Rule", () => asked ? Now.Short : "see the text");
            Read("Rows on the board", () => asked ? $"{(open ? (paint.Index == 0 && Now.Is == Is.Letters ? 120 : Count(Now)) : made.Count)}" : "see the text");
            Formula = () => !asked ? formula : round == 0 ? open ? $"`col(7DB4FF ; 5!) = {Product(5)} = 120`" : $"`{string.Join(" * ", Enumerable.Range(0, N).Select(i => i < Sitting ? $"{N - i}" : "?"))} = col(7DB4FF ; {a.Value}!) \" ?\"`" : $"`{Sum()} = {(open ? $"{Count(Now)}" : "?")}`";
            Table.Columns = new[] { new Column("Rule"), new Column("Calculation"), new Column("Orders", "", 0) }; Table.Needed = N;
            MakeRounds(); Task(); Ask();
        }

        void MakeRounds()
        {
            var mixed = Mixed(Random, Enumerable.Range(0, N)); int[] three = mixed.Take(3).OrderBy(i => i).ToArray(), two = Mixed(Random, Enumerable.Range(0, N)).Take(2).OrderBy(i => i).ToArray(), ends = Mixed(Random, Enumerable.Range(0, N)).Take(2).OrderBy(i => i).ToArray();
            string L(int i) => $"{"ABCDE"[i]}"; string row = Any(Random, new[] { "KAROO", "ROBOT", "BRAAI", "KUDUS" }); char twice = row.First(c => row.Count(d => d == c) == 2); int[] same = Enumerable.Range(0, N).Where(i => row[i] == twice).ToArray();
            rounds = new[]
            {
                new Rule { Is = Is.Free, A = 5, Words = "Five learners sit on five chairs. There is no rule.", Short = "no rule", Done = "There are 5 choices for the first chair, then 4, 3, 2 and 1. We write this product as `5!` and say \"five factorial\". The board has 120 rows, one for each order." },
                new Rule { Is = Is.Together, Who = three, A = 3, B = 3, Words = $"Learners {L(three[0])}, {L(three[1])} and {L(three[2])} are friends. They must sit next to each other, in any order.", Short = $"{L(three[0])}, {L(three[1])}, {L(three[2])} together", Done = "Treat the friends as one block. The block and the other two learners are 3 things, so they have `3!` orders. In each of these, the friends can change places inside the block in `3!` ways. That is one small group of 6 rows on the board. The grey rows break the rule." },
                new Rule { Is = Is.Apart, Who = two, A = 4, B = 2, Plan = 1, Words = $"Learners {L(two[0])} and {L(two[1])} talk too much. They must not sit next to each other.", Short = $"{L(two[0])} and {L(two[1])} not together", Done = $"All the orders are `5! = 120`. In the grey rows, {L(two[0])} and {L(two[1])} sit together: `4! * 2! = 48`. Take these away, and the 72 rows in colour are left." },
                new Rule { Is = Is.Ends, Who = ends, A = 3, B = 2, Words = $"Learners {L(ends[0])} and {L(ends[1])} hold the banner. They must sit on the two end chairs.", Short = $"{L(ends[0])} and {L(ends[1])} at the ends", Done = "Fill the places with the rule first. The two learners at the ends can change places: `2!`. The other three learners fill the middle in `3!` ways." },
                new Rule { Is = Is.Letters, Who = same, Letters = row, A = 5, B = 2, Plan = 2, Words = $"The shirts now spell {row}. Two learners have the letter {twice}. How many different words can the row show? A word need not mean anything.", Short = $"letters of {row}", Done = $"The two learners with {twice} are different people, so there are `5!` rows. But when only these two change places, you read the same word. Every word is there `2!` times, so divide by `2!`." }
            };
        }

        Rule Now => rounds[round]; bool Has(int i) => Table.Rows.Any(r => r[0].Text == rounds[i].Short); int Sitting => seat.Count(p => p >= 0);
        static string Key(int[] row) => string.Concat(row); string Read(int[] row) => string.Concat(row.Select(p => letters[p]));
        static int Count(Rule r) => Orders(N).Count(r.Ok) / (r.Is == Is.Letters ? 2 : 1);
        string Sum() { string x = $"col(7DB4FF ; {a.Value}!)", y = $"col(FBBF24 ; {b.Value}!)"; return plan.Index == 0 ? $"{x} * {y}" : plan.Index == 1 ? $"5! - {x} * {y}" : $"({x})/({y})"; }

        void Task()
        {
            var r = Now; asked = true; open = Has(round); made.Clear(); a.Label = round == 0 ? "Which factorial is this product?" : r.Is == Is.Ends ? "`a`: learners for the middle" : r.Is == Is.Letters ? "`a`: learners in the row" : "`a`: things to put in a row";
            b.Label = r.Is == Is.Ends ? "`b`: learners for the ends" : r.Is == Is.Letters ? "`b`: learners with the same letter" : "`b`: learners inside the block"; a.Value = open ? r.A : 1; b.Value = open ? r.B : 1; plan.Index = open ? r.Plan : 0; paint.Index = 0; paint.Label = r.Is == Is.Letters ? $"The two letters {r.Letters[r.Who[0]]}" : "The two letters";
            Dress(r.Letters, r.Who, r.B == 1 ? 6 : (int)Factorial(r.B)); state = o => open ? r.Ok(o) && !(Twin(o) && paint.Index == 1) ? 1 : 2 : made.Contains(Key(o)) ? 1 : 0; head.Text = r.Short; head.Text = char.ToUpperInvariant(head.Text[0]) + head.Text.Substring(1);
            Rise(); Message = open ? r.Done : $"Round {round + 1}. {r.Words}{(r.Is == Is.Letters ? "" : " How many orders are possible?")} Tap a learner for the first chair.";
        }

        /// <summary>Gives the learners their letters and colours, and sorts the 120 orders so that rows that differ only in the order of these learners are below each other.</summary>
        void Dress(string say, int[] who, int size)
        {
            letters = say; block = size; int w = 0, c = 0; for (int i = 0; i < N; i++) tints[i] = who.Contains(i) ? Warm[w++] : Cool[c++]; groups = new int[0][]; word = "";
            rows = Orders(N).OrderBy(o => asked ? (Now.Ok(o) ? 0 : 1) : state(o) == 1 ? 0 : 1).ThenBy(o => string.Concat(o.Select(p => who.Contains(p) ? '*' : (char)('0' + p))), StringComparer.Ordinal).ThenBy(o => string.Concat(o.Where(who.Contains)), StringComparer.Ordinal).ToArray();
        }
        /// <summary>In the round with letters: the second one of two orders that read the same.</summary>
        bool Twin(int[] o) => Now.Is == Is.Letters && Array.IndexOf(o, Now.Who[0]) > Array.IndexOf(o, Now.Who[1]);

        // ---- the learners and the chairs
        static V3 Chair(int i) => new V3((i - 2) * Gap, 0, Back); static V3 Home(int i) => new V3((i - 2) * Gap, 0, Front); static V3 Lap(int i) => Chair(i) + new V3(0, 0.11 * Size, -0.2 * Size); static readonly V3 Before = new V3(0, 0, -1.3);
        void Rise() { for (int i = 0; i < N; i++) { int at = Array.IndexOf(seat, i); if (at >= 0 && people[i].Ground.Z > Front) people[i].Go(Chair(at) + Before, Home(i)); else people[i].Go(Home(i)); } for (int i = 0; i < N; i++) seat[i] = -1; }
        void Sit(params int[] row) { for (int i = 0; i < N; i++) { seat[i] = row[i]; if (row[i] >= 0) people[row[i]].Go(Chair(i) + Before, Lap(i)); } }

        void Tap(int me)
        {
            if (!asked) return; var r = Now; int at = Array.IndexOf(seat, me);
            if (at >= 0) { seat[at] = -1; people[me].Go(Chair(at) + Before, Home(me)); Message = $"Learner {letters[me]} stands up again. Chair {at + 1} is empty."; return; }
            at = Array.IndexOf(seat, -1); if (at < 0) return; seat[at] = me; people[me].Go(Chair(at) + Before, Lap(at)); int left = N - Sitting;
            if (left > 0) { Message = $"Learner {letters[me]} takes chair {at + 1}. {(left == 1 ? "Only 1 learner is" : $"{left} learners are")} left for the next chair."; return; }
            var row = seat.ToArray(); string who = r.Who.Length == 0 ? "" : string.Join(" and ", r.Who.Select(w => letters[w]));
            if (!r.Ok(row)) { Message = r.Is == Is.Together ? "The three friends don't sit next to each other. This row does not go onto the board." : r.Is == Is.Apart ? $"{who} sit next to each other. This row breaks the rule." : $"{who} must sit on the first and the last chair. This row breaks the rule."; return; }
            if (open) { Message = $"The dark frame on the board is round your row: {Read(row)}."; return; }
            if (made.Contains(Key(row))) { Message = "This row is on the board already. Change two learners."; return; }
            bool again = r.Is == Is.Letters && Orders(N).Any(o => made.Contains(Key(o)) && Read(o) == Read(row)); made.Add(Key(row));
            Message = again ? $"You read {Read(row)} again. Only the two learners with {letters[r.Who[0]]} changed places. So other learners, but the same word." : made.Count == 1 ? "This row is allowed, and it goes onto the board. Tap two learners to let them stand up, and give them each other's chair." : $"You have {made.Count} different rows now. To make them all takes long, so calculate the number.";
        }

        void Open()
        {
            var r = Now; int x = (int)a.Value, y = (int)b.Value;
            if (x == r.A && (round == 0 || y == r.B && plan.Index == r.Plan)) { open = true; paint.Index = 0; Message = r.Is == Is.Letters ? $"`5! = 120` rows fit on the board, because the two learners with {letters[r.Who[0]]} have two colours. Now give both letters one colour, and look at the pairs." : r.Done; return; }
            string two = r.Who.Length < 2 ? "" : $"{letters[r.Who[0]]} and {letters[r.Who[1]]}";
            Message = "The board stays empty. " + (r.Is == Is.Free ? "Let all five learners sit down, and look at the product. With which number does it start?"
                : r.Is == Is.Together ? (y != 3 ? "How many friends are there in the block?" : x == 5 ? "The three friends stay together, so they are one block. How many things are in the row now?" : x != 3 ? "Count the block as one thing. Then count the learners who are not in the block too." : "Every order of the things goes with every order inside the block. Do you add, take away, multiply or divide?")
                : r.Is == Is.Apart ? (y != 2 || x != 4 ? $"First count the rows in which {two} do sit together. Then they are one block with 2 learners. How many things are in the row?" : plan.Index == 0 ? $"This is the number of rows in which {two} sit together. Which rows do you want?" : $"Your numbers are right for the rows with {two} together. How do you get all the other rows from them?")
                : r.Is == Is.Ends ? (y != 2 ? "How many learners must sit at the ends?" : x != 3 ? "Two learners are at the ends. How many learners are left for the middle?" : "Every order at the ends goes with every order in the middle. Which calculation is that?")
                : x != 5 ? "Think of five different people first. How many learners are in the row?" : y != 2 ? "How many learners have the same letter?" : "Every word is there more than once. How do you get the number of different words?");
        }
        void Painted() { var r = Now; Message = paint.Index == 1 ? r.Done : $"The two learners with {letters[r.Who[0]]} have two colours again. The rows stand in pairs. What is the difference between the two rows of a pair?"; }

        protected override Cell[] Measure()
        {
            var r = Now; if (!asked) { Message = "Go back to the round first."; return null; }
            if (Has(round)) { Message = Enumerable.Range(0, N).All(Has) ? "All five rounds are recorded. Go to the questions." : "This round is recorded already. Press Next round."; return null; }
            if (!open) { Message = "Calculate the number and fill the board first."; return null; }
            Message = r.Done; return new Cell[] { r.Short, round == 0 ? "`5!`" : $"`{(r.Plan == 1 ? $"5! - {r.A}! * {r.B}!" : r.Plan == 2 ? $"({r.A}!)/({r.B}!)" : $"{r.A}! * {r.B}!")}`", Count(r) };
        }

        // ---- the scene: the place of a row on the board, 12 rows in each column
        double RowHigh => (5.9 - (12 / block - 1) * 0.14) / 12;
        V3 Row(int i) => new V3(-7.35 + 1.47 * (i / 12) + 0.095, 8.62 - RowHigh * (i % 12 + 0.5) - 0.14 * (i % 12 / block), 5.2);

        protected override void Tick(double dt)
        {
            Fit(Scene, Box(-7.7, 7.7, 2.3, 9.75, 5.3, 5.3).Concat(Box(-2 * Gap - 0.8, 2 * Gap + 0.8, 0, 1.6 * Size, Front - 0.5, Front)), 0, 19, 60, 56, 6);
            bool wash = word != ""; line.Visible = wash;
            for (int i = 0; i < N; i++) { people[i].Shirt = tints[i]; if (Now.Is == Is.Letters && asked && open && paint.Index == 1 && Now.Who.Contains(i)) people[i].Shirt = Warm[0]; chests[i].Text = $"{letters[i]}"; chests[i].Visible = people[i].Prop.Visible = chairs[i].Visible = !wash; people[i].Step(dt); chairs[i]["Seat"].Colour = asked && Now.Is == Is.Ends && (i == 0 || i == N - 1) ? "F59E0B" : "94A3B8"; }
            for (int i = 0; i < shirts.Length; i++) { bool on = i < word.Length; shirts[i].Visible = marks[i].Visible = on; if (on) { shirts[i].At = new V3((i - (word.Length - 1) / 2.0) * 2.05, 3.3, 1.5); marks[i].Text = $"{word[i]}"; } }
            // A mat under the block of friends, when they sit together
            var seats = new List<(V3, V3)>(); foreach (var g in groups.Length > 0 ? groups : asked && (Now.Is == Is.Together || Now.Is == Is.Apart) ? new[] { Now.Who } : new int[0][]) { var at = g.Select(p => Array.IndexOf(seat, p)).ToArray(); if (at.Min() >= 0 && at.Max() - at.Min() == g.Length - 1) seats.Add((Chair(at.Min()) + new V3(-1.3, 0, -1.4), Chair(at.Max()) + new V3(1.3, 0.05, 1))); }
            string key = string.Concat(rows.Select(o => (char)('0' + state(o)))) + string.Concat(tints) + block + paint.Index + letters + string.Join("", seats.Select(s => $"{s.Item1.X:0.0}{s.Item2.X:0.0}")) + round + asked;
            if (key != built)
            {
                built = key; mat.Boxes(seats); mat.Visible = seats.Count > 0; var bits = Enumerable.Range(0, N + 2).Select(_ => new List<(V3, V3)>()).ToArray();
                for (int i = 0; i < rows.Length; i++)
                {
                    int s = state(rows[i]); if (s == 0) continue; var at = Row(i);
                    for (int k = 0; k < N; k++) { int p = rows[i][k], into = s == 2 ? N + (Array.IndexOf(Warm, tints[p]) >= 0 ? 1 : 0) : asked && Now.Is == Is.Letters && paint.Index == 1 && Now.Who.Contains(p) ? Now.Who[0] : p; bits[into].Add((at + new V3(0.256 * k, 0, 0), at + new V3(0.256 * k + 0.236, 0, 0))); }
                }
                for (int i = 0; i < cells.Length; i++) { cells[i].Visible = bits[i].Count > 0; cells[i].Strips(bits[i], RowHigh * 0.74, new V3(0, 0, -1)); cells[i].Colour = i < N ? tints[i] : i == N ? "DDE1E6" : "B4BCC6"; }
            }
            int mine = Sitting == N ? Array.FindIndex(rows, o => o.SequenceEqual(seat)) : -1; lit.Visible = mine >= 0 && asked && state(rows[mine]) > 0;
            if (lit.Visible) { var q = Row(mine); double h = RowHigh * 0.5, w = 1.3; lit.Tube(new[] { q + new V3(-0.04, -h, -0.03), q + new V3(w, -h, -0.03), q + new V3(w, h, -0.03), q + new V3(-0.04, h, -0.03), q + new V3(-0.04, -h, -0.03) }, 0.035, 4); }
            head.Visible = head.Text != "";
        }

        // ---- the questions
        /// <summary>Another row for a question: who sits (−1 is an empty chair), which learners have warm colours, the groups on mats, and which rows the board shows.</summary>
        void Stage(string say, string form, int[] row, int[] who, int[][] mats = null, Func<int[], int> board = null, string title = "", string names = "ABCDE")
        {
            asked = false; open = false; state = board ?? (_ => 0); Dress(names, who, who.Length < 2 ? 6 : 2); Rise(); Sit(row); groups = mats ?? new int[0][]; formula = $"`{form}`"; Message = say; head.Text = title;
        }
        /// <summary>The letters of a word on a washing line. With one, equal letters have equal colours.</summary>
        void Wash(string of, bool one, string say, string form)
        {
            Stage(say, form, new[] { -1, -1, -1, -1, -1 }, new int[0]); word = of; string[] all = { "DC2626", "2563EB", "16A34A", "D97706", "7C3AED", "0891B2", "DB2777" };
            for (int i = 0; i < of.Length; i++) shirts[i]["Shirt"].Colour = all[one ? of.IndexOf(of[i]) : i];
        }
        static bool Close(int[] row, params int[] who) { var at = who.Select(w => Array.IndexOf(row, w)).ToArray(); return at.Max() - at.Min() == who.Length - 1; }

        void Ask()
        {
            long F(int k) => Factorial(k); string Fmt(long v) => Num(v, 0);
            int n = Random.Next(6, 9); string first = Any(Random, new[] { $"On a shelf, {n} different books stand in a row. In how many different orders can they stand?", $"In a race, {n} runners finish one after the other. In how many different orders can they finish?", $"Naledi plays {n} different songs, each one once. In how many different orders can the songs play?" }); long add = n * (n + 1) / 2;
            Questions.Add(new Question
            {
                Concept = "All in a row", Marks = 1, Level = 1, Ask = first, Reply = Reply.Exact($"{F(n)}"),
                Slips = { new Slip { Code = "used-again", Typed = () => $"{Math.Pow(n, n)}", Help = "Each one has only one place in the row. How many are left for the second place?" }, new Slip { Code = "added-choices", Typed = () => $"{add}", Help = "Every choice for the first place goes with every choice for the second place. Do you add or multiply?" } },
                Working = () => new[] { $"`{n}! = {Product(n)} = {Fmt(F(n))}`" },
                Show = () => Stage($"Two learners sit, and three are left for the next chair. Every place has one choice less than the place before. How many choices does the first place have in the question?", "? * ? * ? * ...", new[] { 2, 0, -1, -1, -1 }, new int[0])
            });
            int c = Random.Next(6, 9), t = Random.Next(3, 5), things = c - t + 1; if (things == t) t = 7 - t; if (c == 8) t = 4; things = c - t + 1;
            Questions.Add(new Question
            {
                Concept = "One block", Marks = 3, Level = 2, Ask = $"A row has {c} parking places, and {c} different cars park there. {t} of the cars are taxis. The taxis must be next to each other. In how many different ways can the cars park?", Reply = Reply.Exact($"{F(things) * F(t)}"),
                Slips = { new Slip { Code = "inside-forgotten", Typed = () => $"{F(things)}", Help = "The taxis can change places inside the block. Count these orders too." }, new Slip { Code = "block-forgotten", Typed = () => $"{F(c - t) * F(t)}", Help = "The block of taxis is a thing in the row too. How many things do you put in a row?" }, new Slip { Code = "rule-forgotten", Typed = () => $"{F(c)}", Help = "That is right without the rule. The taxis must be next to each other." } },
                Working = () => new[] { $"The taxis are one block. With the other {c - t} cars there are {things} things: `{things}!`", $"The taxis inside the block: `{t}!`", $"`{things}! * {t}! = {Fmt(F(things) * F(t))}`" },
                Show = () => Stage("The three learners on the mat stay together, like the taxis. The mat is one thing in the row. Inside the mat, the learners can change places.", "(\"things in the row\")! * (\"inside the block\")!", new[] { 3, 0, 1, 2, 4 }, new[] { 0, 1, 2 }, new[] { new[] { 0, 1, 2 } })
            });
            int p = Random.Next(6, 9); var pair = Mixed(Random, new[] { "Lwazi", "Fatima", "Johan", "Zinhle", "Priya", "Kagiso" });
            Questions.Add(new Question
            {
                Concept = "Not next to each other", Marks = 3, Level = 3, Ask = $"For a photo, {p} learners stand in a row. {pair[0]} and {pair[1]} are two of them, and they must not stand next to each other. In how many different ways can the learners stand?", Reply = Reply.Exact($"{F(p) - 2 * F(p - 1)}"),
                Slips = { new Slip { Code = "counted-together", Typed = () => $"{2 * F(p - 1)}", Help = "That is the number of rows in which they do stand next to each other." }, new Slip { Code = "inside-forgotten", Typed = () => $"{F(p) - F(p - 1)}", Help = "When the two stand together, either one of them can be on the left." }, new Slip { Code = "rule-forgotten", Typed = () => $"{F(p)}", Help = "That is right without the rule. Which rows must you take away?" } },
                Working = () => new[] { $"All the orders: `{p}! = {Fmt(F(p))}`", $"Next to each other, as one block: `{p - 1}! * 2! = {Fmt(2 * F(p - 1))}`", $"`{Fmt(F(p))} - {Fmt(2 * F(p - 1))} = {Fmt(F(p) - 2 * F(p - 1))}`" },
                Show = () => Stage("Here five learners stand in a row. In the grey rows, the red and the orange one are next to each other. It is easier to count the grey rows than the rows in colour.", "\"all the rows\" - \"the grey rows\"", new[] { 0, 2, 1, 3, 4 }, new[] { 0, 1 }, null, o => Close(o, 0, 1) ? 2 : 1, "Red and orange not together")
            });
            int g = Random.Next(3, 5), boys = Random.Next(3, 5), all = g + boys; long ends = g * (g - 1) * F(all - 2);
            Questions.Add(new Question
            {
                Concept = "A rule for the ends", Marks = 2, Level = 2, Ask = $"In a row there are {g} girls and {boys} boys. There must be a girl at each end. In how many different ways can they sit?", Reply = Reply.Exact($"{ends}"),
                Slips = { new Slip { Code = "two-girls-only", Typed = () => $"{2 * F(all - 2)}", Help = $"There are {g} girls. How many choices are there for the first place, and then for the last place?" }, new Slip { Code = "girls-and-boys-apart", Typed = () => $"{F(g) * F(boys)}", Help = "Only the ends must be girls. The other girls and the boys can sit anywhere in the middle." }, new Slip { Code = "used-again", Typed = () => $"{g * g * F(all - 2)}", Help = "The girl on the first chair can't sit on the last chair too." } },
                Working = () => new[] { $"The ends first: `{g} * {g - 1}`. Then the other {all - 2} in the middle: `{all - 2}!`", $"`{g} * {g - 1} * {all - 2}! = {Fmt(ends)}`" },
                Show = () => Stage("Three girls have warm colours, and two boys have cool colours. Fill the two ends first. How many girls can you choose from for each end?", "\"first\" * \"last\" * (\"middle\")!", new[] { 0, -1, -1, -1, 1 }, new[] { 0, 1, 2 }, null, null, "", "GGGBB")
            });
            string w = Any(Random, new[] { "LIMPOPO", "NAMIBIA", "SESOTHO", "BANANA" }); var twice = w.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => (letter: x.Key, times: x.Count())).ToArray(); int m = w.Length; long same = F(m) / twice.Aggregate(1L, (x, y) => x * F(y.times)), over = F(m) / same; string low = string.Join(" * ", twice.Select(x => $"{x.times}!"));
            var different = new Question
            {
                Concept = "Equal letters, as different letters", Marks = 1, Level = 1, Ask = $"You make \"words\" with all the letters of {w}. A word need not mean anything. Equal letters are treated as different letters, as if they had different colours. How many different words can you make?", Reply = Reply.Exact($"{F(m)}"),
                Slips = { new Slip { Code = "used-again", Typed = () => $"{Math.Pow(m, m)}", Help = "Each letter is used once only. How many letters are left for the second place?" }, new Slip { Code = "treated-as-equal", Typed = () => $"{same}", Help = "Here the equal letters are treated as different. Then there is nothing to divide by." } },
                Working = () => new[] { $"{m} different letters: `{m}! = {Fmt(F(m))}`" },
                Show = () => Wash(w, false, "Every shirt has its own colour. So two shirts with the same letter are still different.", "(\"number of letters\")!")
            };
            Questions.Add(different);
            Questions.Add(new Question
            {
                Concept = "Equal letters, as the same", Marks = 2, Level = 2, Ask = $"Now equal letters of {w} are treated as the same. How many different words can you make with all the letters?", Reply = Reply.Exact($"{same}"),
                Slips = { new Slip { Code = "treated-as-different", Typed = () => $"{F(m)}", Help = "Two equal letters can change places, and you read the same word. What must you divide by?" }, new Slip { Code = "one-letter-only", Typed = () => $"{F(m) / F(twice[0].times)}", Help = "Look at the word again. Another letter is there more than once too." }, new Slip { Code = "one-letter-only", Typed = () => $"{F(m) / F(twice[1].times)}", Help = "Look at the word again. Another letter is there more than once too." } },
                Follow = () => { double v = different.TypedValue; return different.Closed && !different.Correct && v > 0 && v < 1e12 && v % over == 0 ? Reply.Exact($"{(long)v / over}") : null; },
                Working = () => new[] { string.Join(", and ", twice.Select(x => $"{x.letter} is there {x.times} times")), $"`({m}!)/({low}) = {Fmt(F(m))}/{over} = {Fmt(same)}`" },
                Show = () => Wash(w, true, "Shirts with the same letter now have the same colour. If they change places, nobody sees it.", "(\"number of letters\"!)/(\"orders that look the same\")")
            });
            var (d, e, s) = Any(Random, new[] { (3, 2, 2), (2, 2, 2), (3, 3, 2), (4, 2, 2) }); int people = d + e + s; long inside = F(d) * F(e) * F(s), good = 6 * inside; string mult = $"{d}! * {e}! * {s}!";
            Questions.Add(new Question
            {
                Concept = "Probability with blocks", Marks = 4, Level = 4, Ask = $"At a school concert, {d} drummers, {e} dancers and {s} singers sit in a row in any order, by chance. What is the probability that the drummers sit together, the dancers sit together and the singers sit together? Give a fraction, or round to three decimals.", Reply = Reply.Exact(new Fraction(good, F(people)), rounded: 3),
                Slips = { new Slip { Code = "block-order-forgotten", Typed = () => $"{inside}/{F(people)}", Help = "The three groups can also change places with each other." }, new Slip { Code = "inside-forgotten", Typed = () => $"6/{F(people)}", Help = "You counted the orders of the three groups. Inside each group, the learners can change places too." } },
                Working = () => new[] { $"`n(S) = {people}! = {Fmt(F(people))}`", "The three groups are three blocks: `3!`", $"Inside the groups: `{mult}`", $"`P(A) = (3! * {mult})/({people}!) = {good}/{F(people)} = {new Fraction(good, F(people))}`" },
                Show = () => Stage("This smaller row has 2 drummers, 2 dancers and 1 singer. In the coloured rows, every group sits together. Every row has the same chance.", "P(A) = \"coloured rows\"/\"all the rows\"", new[] { 0, 1, 2, 3, 4 }, new[] { 0, 1 }, new[] { new[] { 0, 1 }, new[] { 2, 3 }, new[] { 4 } }, o => Close(o, 0, 1) && Close(o, 2, 3) ? 1 : 2, "Every group together", "DDAAS")
            });
        }
    }
}
