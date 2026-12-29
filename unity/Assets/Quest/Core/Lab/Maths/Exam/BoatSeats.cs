using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A crew draws lots for the seats of a long boat. The board behind the boat has one square for each pair of seats that two of the learners can
    /// have, and its columns stand above the seats. Every square belongs to the same number of orders, so a rule about the two learners is a pattern of squares.
    /// </summary>
    public class BoatSeats : MathsProblem
    {
        const double Wide = 1.2, Low = 2.5, BoardZ = 1.4, Deck = -0.3, Jetty = -0.1;
        const string Free = "DCE5EE", Same = "64748B", Marked = "FACC15", Good = "22C55E";
        static readonly string[] Jackets = { "DC2626", "2563EB", "F5B81C" };

        int n, a, b, c, between, least; string one, two;                             // the numbers and names of the problem
        int[] seat; bool[,] marks; Func<int, int, string> proof; string formula; int[] block = new int[0]; string built = "";
        Prop boat; Prop[] crew; V3[] at; Shape[,] cells; Shape frame, mat; Sign[] tags; Sign head; LabSlider first, second; Question all;

        public override string Id => "exam-probability-seating";
        public override string Title => "Who sits where in the boat?";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Count orders with rules about learners who sit together, apart or a number of seats from each other, and use the counts to calculate probabilities.";
        public override string[] Problem => new[]
        {
            $"A school crew rows in a long boat on Emmarentia Dam in Johannesburg. The boat has {n} seats in one line, one behind the other. Seat 1 is right in front.",
            $"The crew has {n} learners: {a} from Grade 12 (red jackets), {b} from Grade 11 (blue jackets) and {c} from Grade 10 (yellow jackets). {one} is in Grade 12 and {two} is in Grade 11.",
            "The learners draw lots for the seats. So every order of the learners has the same chance."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 11.3", "NSC November 2023 P1, question 10.3", "NSC May/June 2023 P1, question 10.3", "NSC November 2021 P1, question 12.2" };
        public override string Model => "A real crew does not draw lots. The coach thinks about weight and strength, so that the boat lies flat on the water.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "`n! = n * (n-1) * (n-2) * ... * 2 * 1`" };

        protected override void Build()
        {
            var size = Any(Random, new[] { (9, 3, 3, 3), (9, 4, 2, 3), (9, 3, 2, 4), (11, 4, 4, 3), (11, 3, 4, 4), (11, 4, 3, 4), (11, 3, 5, 3) }); (n, a, b, c) = size;
            least = Random.Next(2, 5); do between = Random.Next(2, n - 4); while (between == least); var names = Mixed(Random, new[] { "Riaan", "Zanele", "Imraan", "Keshav", "Lerato", "Themba", "Aisha", "Naledi" }); one = names[0]; two = names[1];

            Scene.Room = "ProbabilityExamDam"; boat = Scene.Add("ProbabilityExamBoat"); boat["Hull"].Scale = new V3((n * Wide + 4.4) / 17.6, 1, 1); seat = Enumerable.Range(0, n).ToArray(); marks = new bool[n, n]; crew = new Prop[n]; at = new V3[n];
            double left = Column(0) - Wide / 2, right = Column(n - 1) + Wide / 2, top = Low + n * High; Scene.Shape("334155").Boxes(new[] { (new V3(left - 1, Low - 0.68, BoardZ + 0.1), new V3(right + 0.2, top + 0.85, BoardZ + 0.2)), (new V3(left + 0.4, -0.5, BoardZ + 0.1), new V3(left + 0.6, Low, BoardZ + 0.2)), (new V3(right - 0.6, -0.5, BoardZ + 0.1), new V3(right - 0.4, Low, BoardZ + 0.2)) });
            Scene.Shape("F8FAFC").Boxes(new[] { (new V3(left - 0.92, Low - 0.6, BoardZ + 0.05), new V3(right + 0.12, top + 0.77, BoardZ + 0.1)) });
            for (int i = 0; i < n; i++)
            {
                crew[i] = Scene.Add("ProbabilityLearner"); crew[i].Scale = 0.95; crew[i]["Shirt"].Colour = Jackets[Grade(i)]; crew[i]["Skin"].Colour = Skins[(i * 5 + 2) % 6];
                var under = Scene.Label($"{i + 1}", Column(i), Low - 0.3, BoardZ, 0.3); var beside = Scene.Label($"{i + 1}", left - 0.45, Row(i), BoardZ, 0.3); foreach (var s in new[] { under, beside }) { s.Pixels = 14; s.Card = false; }
            }
            cells = new Shape[n, n];
            for (int i = 0; i < n; i++) for (int k = 0; k < n; k++)
                {
                    int p = i, q = k; double x = Column(i), y = Row(k), dx = Wide / 2 - 0.045, dy = High / 2 - 0.035; cells[i, k] = Scene.Shape(Free).Boxes(new[] { (new V3(x - dx, y - dy, BoardZ), new V3(x + dx, y + dy, BoardZ + 0.05)) }); if (i == k) continue;
                    cells[i, k].Tap = $"pair{i}-{k}"; Button(cells[i, k].Tap, $"{one} in seat {i + 1}, {two} in seat {k + 1}", () => { Put(0, p); Put(a, q); Mark(); }).InScene = true;
                }
            head = Scene.Label($"Across: {one}'s seat. Down: {two}'s seat.", (left + right) / 2 - 0.4, top + 0.38, BoardZ, 0.3); head.Pixels = 14; head.Card = false; frame = Scene.Shape("0F172A"); mat = Scene.Shape("F97316");
            tags = new[] { one, two }.Select(name => { var s = Scene.Label(name.Substring(0, 1), 0, 0, 0, 0.3); s.Pixels = 13; return s; }).ToArray();

            first = Slider("first", $"{one}'s seat", 1, n, 1, 1); first.Changed = () => { Put(0, (int)first.Value - 1); Message = Say(); }; second = Slider("second", $"{two}'s seat", 1, n, 1, 2); second.Changed = () => { Put(a, (int)second.Value - 1); Message = Say(); };
            Button("mark", "", Mark).Text = () => Sits && marks[seat[0], seat[a]] ? "Take the mark off this pair" : "Mark this pair of seats";
            Button("draw", "Draw lots for the seats", () => { Clear(""); seat = Mixed(Random, Enumerable.Range(0, n)); Sync(); Message = $"This is one of the orders. {Say()}"; }, true); Button("clear", "Clear the board", () => Clear("The board is empty. Tap a square to mark a pair of seats.")).Visible = () => proof != null || marks.Cast<bool>().Any(m => m);
            Read("Between them", () => Sits ? $"{Math.Abs(seat[0] - seat[a]) - 1}" : "–"); Read("Marked squares", () => $"{marks.Cast<bool>().Count(m => m)}");
            Formula = () => $"`{formula ?? $"{n - 2}! \"orders for each square\""}`";
            seat = Mixed(Random, Enumerable.Range(0, n)); for (int i = 0; i < n; i++) at[i] = Goal(i); Sync(); Ask(); Clear($"Each square on the board is one pair of seats for {one} and {two}. Tap a square, and watch the boat."); Pose(9);
        }

        // ---- the seats and the board
        double High => n == 9 ? 0.68 : 0.58;
        double Column(int i) => (i - (n - 1) / 2.0) * Wide; double Row(int k) => Low + (n - 1 - k + 0.5) * High; int Grade(int i) => i < a ? 0 : i < a + b ? 1 : 2; bool Sits => seat[0] >= 0 && seat[a] >= 0;
        string Say() { int d = Math.Abs(seat[0] - seat[a]) - 1; return $"{(seat[0] < seat[a] ? one : two)} sits in front of {(seat[0] < seat[a] ? two : one)}, with {(d == 0 ? "nobody" : d == 1 ? "1 learner" : $"{d} learners")} between them."; }
        void Sync() { if (seat[0] >= 0) first.Value = seat[0] + 1; if (seat[a] >= 0) second.Value = seat[a] + 1; }
        /// <summary>Gives this learner the seat. Who sat there gets the other seat. Learners on the jetty take the empty seats first.</summary>
        void Put(int who, int to)
        {
            for (int i = 0; i < n; i++) if (seat[i] < 0) seat[i] = Enumerable.Range(0, n).First(s => !seat.Contains(s));
            int other = Array.IndexOf(seat, to); seat[other] = seat[who]; seat[who] = to; block = new int[0]; Sync();
        }
        void Mark() { if (!Sits) Put(0, (int)first.Value - 1); if (proof != null) { proof = null; formula = null; } int p = seat[0], q = seat[a]; marks[p, q] = !marks[p, q]; Message = Say() + (marks[p, q] ? "" : " The mark is gone."); }
        void Clear(string say) { marks = new bool[n, n]; proof = null; formula = null; block = new int[0]; Message = say; }
        /// <summary>Seats the learners in this order, with −1 for a learner on the jetty.</summary>
        Action Look(string say, Func<int[]> seats, string form = null, Func<int, int, string> board = null, int[] together = null) => () => { Clear(say); seat = seats(); Sync(); formula = form; proof = board; block = together ?? block; };
        /// <summary>An order that begins with these learners for these seats. The others follow in the empty seats, or stay on the jetty.</summary>
        int[] With(bool rest, params (int who, int seat)[] set) { var s = Enumerable.Repeat(-1, n).ToArray(); foreach (var (w, t) in set) s[w] = t; if (rest) for (int i = n - 1; i >= 0; i--) if (s[i] < 0) s[i] = Enumerable.Range(0, n).First(t => !s.Contains(t)); return s; }
        V3 Goal(int i) => seat[i] >= 0 ? new V3(Column(seat[i]), Deck, 0) : new V3(Column(i), Jetty, -2);

        protected override void Pose(double dt)
        {
            double wide = n * Wide / 2; Fit(Scene, Box(-wide - 1.05, wide + 0.25, -0.3, Low + n * High + 0.8, 0, BoardZ).Concat(Box(-wide, wide, -0.1, 1.2, -2, -2)), 0, 9, 60, 56, 6);
            for (int i = 0; i < n; i++)
            {
                // Everyone walks over the jetty: to the front on one side of it, and to the back on the other side.
                double go = 9 * dt; var to = Goal(i); double way = to.X - at[i].X, turn = seat[i] >= 0 ? 90 : 0;
                double Near(double from, double goal) => Math.Abs(goal - from) <= go ? goal : from + Math.Sign(goal - from) * go;
                if (dt > 5) at[i] = to;
                else if (Math.Abs(way) > 0.01) { double lane = way < 0 ? -1.45 : -2.4; if (Math.Abs(at[i].Z - lane) > 0.01) at[i] = new V3(at[i].X, Jetty, Near(at[i].Z, lane)); else { at[i] = new V3(Near(at[i].X, to.X), Jetty, lane); turn = way < 0 ? 90 : -90; } }
                else { double z = Near(at[i].Z, to.Z); at[i] = new V3(to.X, z > -0.6 ? Deck : Jetty, z); }
                crew[i].At = at[i]; double off = ((turn - crew[i].Turn.Y) % 360 + 540) % 360 - 180; crew[i].Turn = new V3(0, crew[i].Turn.Y + off * (1 - Math.Exp(-12 * dt)), 0);
            }
            for (int i = 0; i < 2; i++) tags[i].At = at[i * a] + new V3(0, 1.58, 0);
            for (int i = 0; i < n; i++) for (int k = 0; k < n; k++) cells[i, k].Colour = i == k ? Same : proof?.Invoke(i, k) ?? (marks[i, k] ? Marked : Free);
            string key = $"{(Sits ? $"{seat[0]} {seat[a]}" : "")}|{string.Join(" ", block.Select(i => seat[i]))}"; if (key == built) return; built = key; frame.Visible = Sits; mat.Visible = block.Length > 0;
            if (Sits) { double x = Column(seat[0]), y = Row(seat[a]), w = Wide / 2, h = High / 2, z = BoardZ - 0.03; frame.Tube(new[] { new V3(x - w, y - h, z), new V3(x + w, y - h, z), new V3(x + w, y + h, z), new V3(x - w, y + h, z), new V3(x - w, y - h, z) }, 0.055, 6); }
            if (mat.Visible) mat.Boxes(new[] { (new V3(Column(block.Min(i => seat[i])) - 0.55, -0.22, -0.72), new V3(Column(block.Max(i => seat[i])) + 0.55, 0.3, -0.6)) });
        }

        // ---- the questions
        void Ask()
        {
            string N(long v) => Num(v, 0); long F(int k) => Factorial(k); long total = F(n), rest = F(n - 2); string near = "directly behind each other";
            string P(long count) => new Fraction(count, total).ToString();
// The number of all the orders that the learner used, if question 1.1 was wrong.
            double Mine() => all.Missed && all.TypedValue == Math.Floor(all.TypedValue) && all.TypedValue < 1e12 ? all.TypedValue : 0;
            Reply After(long count, int places) => Mine() >= count ? Reply.Exact(new Fraction(count, (long)Mine()), rounded: places) : null;
            Questions.Add(all = new Question
            {
                Number = "1.1", Concept = "All in a row", Marks = 1, Level = 1, Ask = $"In how many different orders can the {n} learners sit in the boat?", Reply = Reply.Exact($"{total}"),
                Slips = { new Slip { Code = "used-again", Typed = () => $"{Math.Pow(n, n):0}", Help = "A learner can sit in one seat only. How many learners are left for seat 2?" }, new Slip { Code = "added-choices", Typed = () => $"{n * (n + 1) / 2}", Help = "Every choice for seat 1 goes with every choice for seat 2. Do you add or multiply?" }, new Slip { Code = "one-seat-less", Typed = () => $"{F(n - 1)}", Help = "Count the seats again. How many learners can sit in seat 1?" } },
                Working = () => new[] { $"`{n}! = {N(total)}`" }, Show = Look("Two learners sit already. The others wait on the jetty. How many of them can take seat 3?", () => With(false, (n - 1, 0), (1, 1))),
                Prove = Look($"Seat 1 has {n} choices, seat 2 has {n - 1}, and so on, down to 1 learner for the last seat.", () => With(true), $"{n}! = {N(total)}")
            });
            var reds = Enumerable.Range(0, a).ToArray(); var yellows = Enumerable.Range(a + b, c).ToArray(); long group = F(n - a + 1) * F(a);
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A probability from equal chances", Marks = 1, Level = 1, Ask = $"What is the probability that {one} sits in seat 1? Give a fraction.", Reply = Reply.Exact(new Fraction(1, n)),
                Slips = { new Slip { Code = "count-not-probability", Typed = () => $"{F(n - 1)}", Help = $"That is the number of orders with {one} in seat 1. Divide it by the number of all the orders." }, new Slip { Code = "grade-not-person", Typed = () => new Fraction(a, n).ToString(), Help = $"That is the probability for any Grade 12 learner. The question asks for {one} only." } },
                Working = () => new[] { $"Each of the {n} learners has the same chance of seat 1: `1/{n}`", $"Or: `({n - 1}!)/({n}!) = 1/{n}`" },
                Show = Look($"Every learner is as likely as every other one to draw seat 1. How many learners can it be?", () => With(true))
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "One block", Marks = 2, Level = 2, Ask = $"In how many of these orders do the {a} Grade 12 learners all sit together, with nobody else between them?", Reply = Reply.Exact($"{group}"),
                Slips = { new Slip { Code = "inside-forgotten", Typed = () => $"{F(n - a + 1)}", Help = $"The {a} Grade 12 learners can change seats inside their block. Count these orders too." }, new Slip { Code = "block-forgotten", Typed = () => $"{F(n - a) * F(a)}", Help = "The block is one of the things in the row. How many things do you put in a row?" }, new Slip { Code = "rule-forgotten", Typed = () => $"{total}", Help = "That is the number of orders without a rule." } },
                Working = () => new[] { $"The Grade 12 learners are one block. With the {n - a} others there are {n - a + 1} things: `{n - a + 1}!`", $"`{n - a + 1}! * {a}! = {N(group)}`" },
                Show = Look("The learners at the orange line stay together. Think of them as one long thing. What else is in the row?", () => With(true, reds.Select(i => (i, i + 2)).ToArray()), null, null, reds),
                Prove = Look($"The block and the {n - a} others are {n - a + 1} things in a row. Inside the block, the {a} learners have `{a}!` orders.", () => With(true, reds.Select(i => (i, i + 2)).ToArray()), $"{n - a + 1}! * {a}! = {N(group)}", null, reds)
            });
            int things = n - 1 - c; long ends = a * b * F(c) * F(things);
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Rules for the ends, and a block", Marks = 4, Level = 3, Ask = $"Calculate the probability that a Grade 12 learner gets seat 1, a Grade 11 learner gets seat {n}, and the {c} Grade 10 learners all sit together. Give a fraction, or round to FOUR decimal places.", Reply = Reply.Exact(new Fraction(ends, total), rounded: 4),
                Slips =
                {
                    new Slip { Code = "inside-forgotten", Typed = () => P(a * b * F(things)), Help = $"The {c} Grade 10 learners can change seats inside their block." }, new Slip { Code = "ends-forgotten", Typed = () => P(F(c) * F(things)), Help = $"How many learners can get seat 1? And how many can get seat {n}?" },
                    new Slip { Code = "block-forgotten", Typed = () => P(a * b * F(c) * F(things - 1)), Help = "Put the ends in first. How many learners are left, and how many things are they, if the block is one thing?" }, new Slip { Code = "rule-forgotten", Typed = () => P(a * b * rest), Help = "That is right for the two ends. The Grade 10 learners must sit together too." },
                    new Slip { Code = "count-for-probability", Typed = () => $"{ends}", Help = "That is the number of orders. Now compare it with all the orders." }
                },
                Follow = () => After(ends, 4),
                Working = () => new[] { $"Seat 1: {a} choices. Seat {n}: {b} choices.", $"Between them: {n - 2 - c} learners and one block are {things} things: `{things}!`. Inside the block: `{c}!`", $"`P = ({a} * {b} * {things}! * {c}!)/({n}!) = {N(ends)}/({N(total)})`", $"`= {P(ends)} ≈ {Num((double)ends / total, 4)}`" },
                Show = Look($"Fill seat 1 and seat {n} first, because they have a rule of their own. How many learners could sit there? Then look at the others: the yellow jackets are one block.", () => With(false, (1, 0), (a + 1, n - 1))),
                Prove = Look($"{a} choices in front, {b} choices at the back, `{things}!` orders for the things between them, and `{c}!` orders inside the block.", () => With(true, new[] { (1, 0), (a + 1, n - 1) }.Concat(yellows.Select((w, i) => (w, i + 3))).ToArray()), $"P = ({a} * {b} * {things}! * {c}!)/({n}!) = {P(ends)}", null, yellows)
            });
            long close = 2 * F(n - 1);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Not next to each other", Marks = 3, Level = 3, Uses = new[] { "first", "second", "mark" }, Ask = $"Calculate the probability that {one} and {two} do NOT sit {near}.", Reply = Reply.Exact(new Fraction(total - close, total), rounded: 2),
                Slips = { new Slip { Code = "counted-together", Typed = () => P(close), Help = $"That is the probability that they do sit {near}." }, new Slip { Code = "inside-forgotten", Typed = () => P(total - F(n - 1)), Help = $"Either {one} or {two} can be the one in front." }, new Slip { Code = "count-for-probability", Typed = () => $"{total - close}", Help = "That is the number of orders. Now compare it with all the orders." } },
                Follow = () => Mine() > close ? Reply.Exact(new Fraction((long)Mine() - close, (long)Mine()), rounded: 2) : null,
                Working = () => new[] { $"{char.ToUpperInvariant(near[0]) + near.Substring(1)}, as one block: `{n - 1}! * 2! = {N(close)}` orders", $"`P = 1 - ({n - 1}! * 2!)/({n}!)`", $"`= 1 - 2/{n} = {P(total - close)}`" },
                Show = Look($"Which squares break the rule? {one} is in seat 3 now. Mark the squares in this column where {two} sits just before or just after {one}. Then look for the same pattern in the other columns.", () => With(true, (0, 2), (a, n - 1))),
                Prove = Look($"In the {2 * (n - 1)} yellow squares they sit {near}. The green squares are left: {(n - 1) * (n - 2)} of the {n * (n - 1)} squares.", () => With(true, (0, 2), (a, 6)), $"P = 1 - ({n - 1}! * 2!)/({n}!) = {P(total - close)}", (i, k) => Math.Abs(i - k) == 1 ? Marked : Good)
            });
            int places = n - 1 - between; long apart = 2 * places * rest;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Exactly so many between two", Marks = 4, Level = 3, Uses = new[] { "first", "second", "mark" }, Ask = $"Calculate the probability that exactly {between} learners sit between {one} and {two}.", Reply = Reply.Exact(new Fraction(apart, total), rounded: 2),
                Slips =
                {
                    new Slip { Code = "one-order-only", Typed = () => P(places * rest), Help = $"{two} can also sit in front of {one}." }, new Slip { Code = "one-place-only", Typed = () => P(2 * rest), Help = $"That is right for one pair of seats, such as 1 and {between + 2}. Which other pairs of seats are possible?" },
                    new Slip { Code = "seats-counted-wrong", Typed = () => P(2 * (places + 1) * rest), Help = $"If the front one of the two is in seat 1, the other one is in seat {between + 2}. How far back can the two move?" }, new Slip { Code = "count-for-probability", Typed = () => $"{apart}", Help = "That is the number of orders. Now compare it with all the orders." }
                },
                Follow = () => After(apart, 2),
                Working = () => new[] { $"Their seats can be 1 and {between + 2}, 2 and {between + 3}, up to {n - 1 - between} and {n}: {places} pairs of seats", $"Either of the two can be in front, and the others have `{n - 2}!` orders: `{places} * 2 * {n - 2}! = {N(apart)}`", $"`P = {N(apart)}/({N(total)})`", $"`= {P(apart)}`" },
                Show = Look($"{one} is in seat 1. Where must {two} sit, so that exactly {between} learners are between them? Mark that square. Then move {one} one seat back, and look for all the other squares.", () => With(true, (0, 0), (a, 1))),
                Prove = Look($"There are {places} squares with {one} in front, and {places} squares with {two} in front. Each square has `{n - 2}!` orders.", () => With(true, (0, 0), (a, between + 1)), $"P = ({places} * 2 * {n - 2}!)/({n}!) = {P(apart)}", (i, k) => Math.Abs(i - k) == between + 1 ? Good : null)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "One directly after the other", Marks = 2, Level = 2, Ask = $"In how many orders does {two} sit directly behind {one}?", Reply = Reply.Exact($"{F(n - 1)}"),
                Slips = { new Slip { Code = "either-order", Typed = () => $"{close}", Help = $"Here {two} must be the one at the back. Can the two still change seats?" }, new Slip { Code = "one-place-only", Typed = () => $"{rest}", Help = $"That is the number of orders with {one} in seat 1 and {two} in seat 2. In which other seats can the two sit?" }, new Slip { Code = "rule-forgotten", Typed = () => $"{total}", Help = "That is the number of orders without a rule." } },
                Working = () => new[] { $"The two are one block that can't change inside. With the {n - 2} others there are {n - 1} things.", $"`{n - 1}! * 1 = {N(F(n - 1))}`" },
                Show = Look($"{two} sits directly behind {one}. If the two change seats, is the rule still true? Try it with a tap on another square.", () => With(true, (0, 3), (a, 4)), null, null, new[] { 0, a }),
                Prove = Look($"There are {n - 1} green squares, and each one has `{n - 2}!` orders: `{n - 1} * {n - 2}! = {n - 1}!`.", () => With(true, (0, 3), (a, 4)), $"{n - 1}! = {N(F(n - 1))}", (i, k) => k == i + 1 ? Good : null, new[] { 0, a })
            });
            int most = n - 1 - least; long pairs = most * (most + 1) / 2, far = pairs * rest; string word = new[] { "TWO", "THREE", "FOUR" }[least - 2], sum = string.Join(" + ", Enumerable.Range(1, most).Reverse());
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "At least so many between two, in this order", Marks = 4, Level = 4, Uses = new[] { "first", "second", "mark" }, Ask = $"Calculate the probability that {two} sits further back than {one}, with {word} OR MORE learners between them.", Reply = Reply.Exact(new Fraction(far, total), rounded: 2),
                Slips =
                {
                    new Slip { Code = "either-order", Typed = () => P(2 * far), Help = $"{two} must sit further back than {one}. Which of your orders have {one} at the back?" }, new Slip { Code = "exactly", Typed = () => P(most * rest), Help = $"That is right for exactly {least} learners between them. There may be more." },
                    new Slip { Code = "more-than", Typed = () => P(pairs * rest - most * rest), Help = $"{word} OR MORE: exactly {least} learners between them is allowed too." }, new Slip { Code = "seats-counted-wrong", Typed = () => P((pairs + most + 1) * rest), Help = $"If {one} is in seat 1, what is the first seat that {two} can have?" },
                    new Slip { Code = "first-seat-only", Typed = () => $"{most}/{n - 1}", Help = $"That is right if {one} is in seat 1. {one} can sit in other seats too." }, new Slip { Code = "count-for-probability", Typed = () => $"{far}", Help = "That is the number of orders. Now compare it with all the orders." }
                },
                Follow = () => After(far, 2),
                Working = () => new[] { $"{one} in seat 1: {two} has {most} seats, from {least + 2} to {n}. {one} in seat 2: {most - 1} seats, and so on.", $"`({sum}) * {n - 2}! = {pairs} * {n - 2}! = {N(far)}`", $"`P = {N(far)}/({N(total)})`", $"`= {P(far)}`" },
                Show = Look($"{one} is in seat 1. In which seats can {two} sit now? Mark these squares. Then move {one} to seat 2. How does the number of seats for {two} change?", () => With(true, (0, 0), (a, 1))),
                Prove = Look($"Count the green squares in each column: {sum} = {pairs}. Each square has `{n - 2}!` orders of the others.", () => With(true, (0, 0), (a, least + 1)), $"P = ({pairs} * {n - 2}!)/({n}!) = {P(far)}", (i, k) => k - i > least ? Good : null)
            });
        }
    }
}
