using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Three dice, and one of them is loaded. The learner throws them up to ten thousand times and watches the relative frequency of a
    /// six settle. The graph has the number of throws on a scale of powers of ten: x is 0 for 1 throw and 4 for 10 000 throws.
    /// </summary>
    public class ManyTries : MathsActivity
    {
        static readonly string[] Inks = { "2563EB", "059669", "D97706" }, Names = { "blue", "green", "orange" }; const int Most = 10000;
        /// <summary>How to turn the model so that this number is on top.</summary>
        static readonly V3[] Up = { V3.Zero, new V3(0, 0, 0), new V3(90, 0, 0), new V3(0, 0, 90), new V3(0, 0, -90), new V3(-90, 0, 0), new V3(180, 0, 0) };
        class Die { public double Six; public int Throws, Sixes, Last = 1, Due; public double Spin; public readonly List<(double x, double y)> Path = new List<(double, double)>(); }

        readonly Die[] dice = new Die[3]; int loaded; double rate; Random luck; bool shown = true; string formula = "";
        LabChoice which, many; Plane plane, grid; readonly Outline[] lines = new Outline[3]; Curve fair; Name fairName; readonly Prop[] props = new Prop[3]; readonly Sign[] tops = new Sign[3]; readonly Spot[] pairs = new Spot[36];

        public override string Id => "many-tries";
        public override string Title => "Which die is loaded?";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "One of three dice shows a six too often. Throw them thousands of times, and see how the relative frequency comes close to the probability.";
        public override string[] Method => new[]
        {
            "Choose a die, and how many times to throw it. Then press Throw.",
            "Watch its line on the graph. The dashed line is `1/6`, the probability of a six with a fair die.",
            "Try 10 throws first. Can you already say which die is loaded? Then throw many more times.",
            "Record the results of all three dice. Then answer the questions."
        };
        public override string Model => "A real die would need hours for ten thousand throws. Here the computer chooses every number at random, one by one. The graph has more room for few throws than for many.";
        public override string[] DataSheet => new[] { "`\"relative frequency\" = \"times that it happened\"/\"number of tries\"`", "`P(A) = (n(A))/(n(S))`" };

        protected override void Build()
        {
            Scene.Room = "ProbabilityGames"; luck = new Random(Seed * 31 + 7); loaded = Random.Next(3); double six = Random.Next(2) == 0 ? 0.25 : 0.3;
            for (int i = 0; i < 3; i++) dice[i] = new Die { Six = i == loaded ? six : 1.0 / 6 };
            plane = new Plane(Scene, 0, 4, 0, 0.6, 2, 8, new V3(-4, 0, 0)) { StepX = 1, StepY = 0.1, TextX = x => Num(Math.Pow(10, x), 0), NameX = "throws", NameY = "relative frequency of a six" };
            fair = plane.Curve("0F172A", _ => 1.0 / 6); fair.Dashed = true; fair.Pixels = 2.5; fairName = plane.Name("`1/6`", 3.85, 1.0 / 6, 270); fairName.Pixels = 14;
            grid = new Plane(Scene, 0, 10, 0, 8, 0.6, 0.6, new V3(-3, 0, 0)) { StepX = 1, StepY = 1, NameX = "first die", NameY = "second die", TextX = v => v > 6 ? "" : Num(v), TextY = v => v > 6 ? "" : Num(v) };
            for (int i = 0; i < 36; i++) { pairs[i] = grid.Spot("94A3B8", 1 + i % 6, 1 + i / 6); pairs[i].Pixels = 5; }
            for (int i = 0; i < 3; i++)
            {
                lines[i] = plane.Line(Inks[i]); lines[i].Pixels = 4; props[i] = Scene.Add("ProbabilityDie", -2.6 + 2.6 * i, -1.75, -1.2); props[i].Scale = 0.72; props[i]["Cube"].Colour = Inks[i]; props[i].Tap = "tap-" + i;
                int me = i; Button("tap-" + i, $"The {Names[i]} die", () => { which.Index = me; Go(); }).InScene = true; tops[i] = Scene.Label("", props[i].At.X + 0.95, -1.7, -1.2); tops[i].Pixels = 14; tops[i].Colour = Inks[i];
            }
            which = Choice("die", "Die", new[] { "Blue", "Green", "Orange" }); many = Choice("many", "Number of throws", new[] { "1", "10", "100", "1 000" }); many.Index = 1; which.Visible = many.Visible = () => shown;
            Button("throw", "Throw", Go, true).Visible = () => shown; Button("back", "Back to the dice", () => { shown = true; Message = "Choose a die and throw it."; }, true).Visible = () => !shown;
            Read("Throws", () => shown ? $"{Num(Now.Throws)}" : "?"); Read("Sixes", () => shown ? $"{Num(Now.Sixes)}" : "?");
            Formula = () => !shown ? formula : Now.Throws == 0 ? "`\"relative frequency\" = ?`" : $"`\"relative frequency\" = {Now.Sixes}/{Now.Throws} {(Math.Abs(Math.Round(Rate(Now), 3) - Rate(Now)) < 1e-9 ? "=" : "~=")} {Num(Rate(Now), 3)}`";
            Table.Columns = new[] { new Column("Die"), new Column("Throws", "", 0), new Column("Sixes", "", 0), new Column("Relative frequency", "", 3) };
            Message = "One die is loaded: it shows a six more often than a fair die does. Which one? Choose a die and throw it."; Ask();
        }
        Die Now => dice[which.Index]; static double Rate(Die d) => (double)d.Sixes / d.Throws;

        void Go()
        {
            if (!shown) return; var d = Now; int n = new[] { 1, 10, 100, 1000 }[many.Index]; if (d.Due > 0) return;
            if (d.Throws + n > Most) { Message = $"The {Names[which.Index]} die has {Num(d.Throws)} throws already. That is enough."; return; }
            d.Due = n; rate = Math.Max(1, n / 1.6); Message = n < 100 ? $"{(n == 1 ? "One throw" : "Ten throws")} of the {Names[which.Index]} die. Look how much the line still jumps." : $"{Num(n)} throws of the {Names[which.Index]} die. Does the line come to rest near 1/6, or above it?";
        }

        void Throw(Die d)
        {
            double u = luck.NextDouble(); d.Last = u < d.Six ? 6 : 1 + luck.Next(5); d.Throws++; d.Due--; if (d.Last == 6) d.Sixes++;
            double x = Math.Log10(d.Throws); if (d.Path.Count == 0 || x - d.Path[d.Path.Count - 1].x > 0.02 || d.Due == 0) d.Path.Add((x, Math.Min(0.6, Rate(d))));
        }

        protected override Cell[] Measure()
        {
            var d = Now; if (!shown) { Message = "Go back to the dice first."; return null; } if (d.Due > 0) { Message = "Wait until the die has stopped."; return null; } if (d.Throws == 0) { Message = "Throw this die first."; return null; }
            string name = Names[which.Index]; if (Table.Rows.Any(r => r[0].Text == name && r[1].Number == d.Throws)) { Message = "This result is recorded already. Throw again, or choose another die."; return null; }
            Message = d.Throws < 500 ? $"Recorded. But with only {d.Throws} {(d.Throws == 1 ? "throw" : "throws")}, luck still plays a large part." : "Recorded. With so many throws, luck plays only a small part."; return new Cell[] { name, d.Throws, d.Sixes, Rate(d) };
        }

        double due; bool drawn;
        protected override void Tick(double dt)
        {
            double unit = Math.Max(8.6 / Math.Max(60, Scene.ScreenWide - 52), 7.5 / Math.Max(60, Scene.ScreenHigh - 134)); plane.Fill(78, 56 + 2.7 / unit, 26); Scene.Pitch = 10;
            for (int i = 0; i < 3; i++)
            {
                var d = dice[i]; if (d.Due > 0) { due += rate * dt; while (due >= 1 && d.Due > 0) { due--; Throw(d); } d.Spin += dt; if (d.Due == 0) { due = 0; d.Spin = 0; } }
                double t = d.Spin, hop = d.Due > 0 ? 0.75 * Math.Abs(Math.Sin(t * 6)) : 0; props[i].At = new V3(-2.6 + 2.6 * i - 0.25, -1.75 + 0.06 + hop, -1.2); props[i].Turn = d.Due > 0 ? new V3(t * 520 % 360, 22 + t * 300 % 360, t * 410 % 360) : Faced(d.Last);
                tops[i].Text = shown && d.Throws > 0 && d.Due == 0 ? $"{d.Last}" : ""; tops[i].Visible = tops[i].Text != "";
                lines[i].Visible = shown && d.Path.Count > 1; if (d.Path.Count > 1) lines[i].Points = d.Path.ToArray(); lines[i].Pixels = i == which.Index ? 5 : 2.5; props[i].Visible = shown || i < 2;
            }
            fair.Visible = fairName.Visible = shown; Set(plane, shown); Set(grid, !shown); foreach (var p in pairs) p.Visible = !shown || !drawn; drawn = true;      // a spot that is hidden at the first step is never drawn
        }
        static void Set(Plane p, bool on) { p.Axes = p.Grid = p.Numbers = on; p.Board = on ? "FFFFFF" : null; }
        /// <summary>The number is on top, and the die is turned a little to the side, so that two more faces are seen.</summary>
        static V3 Faced(int top)
        {   // The engine turns about z, then x, then y. A last turn about y keeps the top face on top.
            var t = Up[top]; return new V3(t.X, 24, t.Z);
        }

        // ---- the questions. The grid shows every pair that two dice can make.
        void Pairs(string say, string form, Func<int, int, bool> hit = null)
        { shown = false; formula = $"`{form}`"; Message = say; for (int i = 0; i < 36; i++) { bool on = hit != null && hit(1 + i % 6, 1 + i / 6); pairs[i].Colour = on ? "DC2626" : "94A3B8"; pairs[i].Pixels = on ? 7 : 5; } }
        Action Dice(string say) => () => { shown = true; Message = say; };

        void Ask()
        {
            string L = Names[loaded];
            Questions.Add(new Question
            {
                Concept = "Find the loaded die", Marks = 2, Level = 2, KeepOrder = true, Uses = new[] { "die", "many", "throw" }, Ask = $"Which die is loaded? Throw every die at least {Num(1000)} times before you answer.",
                Options = Names.Select(n => $"The {n} die").ToArray(), Right = loaded, Why = $"After many throws, the relative frequency of the {L} die stays well above `1/6`, which is about 0,167. The other two come close to `1/6`.",
                Slips = Enumerable.Range(0, 3).Where(i => i != loaded).Select(i => new Slip { Option = i, Code = "too-few-throws", Help = "Compare the ends of the three lines after at least 1\u00a0000 throws each. Which one stays away from the dashed line?" }).ToList(),
                Show = Dice("Look only at the right-hand ends of the lines, after many throws.")
            });
            int all = 50 * Random.Next(3, 9), red = all / 50 * Random.Next(11, 24);
            Questions.Add(new Question
            {
                Concept = "Relative frequency", Marks = 1, Level = 1, Ask = $"A spinner has a red part. Zanele turns it {all} times, and it stops on red {red} times. What is the relative frequency of red?",
                Reply = Reply.Exact(new Fraction(red, all), rounded: 2), Slips = { new Slip { Code = "red-to-other", Typed = () => $"{red}/{all - red}", Help = "Divide by all the tries, not only by the others." } }, Working = () => new[] { $"`{red}/{all} = {Num((double)red / all, 4)}`" }
            });
            int throws = 60 * Random.Next(4, 11), least = Random.Next(3, 6); int good = 7 - least;
            Questions.Add(new Question
            {
                Concept = "Expected number of times", Marks = 2, Level = 2, Ask = $"A fair die is thrown {throws} times. About how many times do you expect a number that is {least} or more?",
                Reply = Reply.Exact($"{throws * good / 6}"), Slips = new List<Slip> { new Slip { Code = "one-number", Typed = () => $"{throws / 6}", Help = $"That is for one number only. Which numbers are {least} or more?" }, new Slip { Code = "left-out-first", Typed = () => $"{throws * (good - 1) / 6}", Help = $"\"{least} or more\" has {least} in it too." } }.Take(good == 2 ? 1 : 2).ToList(),
                Working = () => new[] { $"`P({least} \"or more\") = {good}/6`", $"`{good}/6 * {throws} = {throws * good / 6}`" }
            });
            Questions.Add(new Question
            {
                Concept = "A die has no memory", Marks = 2, Level = 1, Ask = "A fair die shows a six in five throws after each other. What is the probability of a six in the next throw?",
                Options = new[] { "`1/6`, the same as before", "Less than `1/6`, because there were too many sixes", "More than `1/6`, because six is lucky today", "`(1/6)^6`" }, Why = "The throws are independent. What happened before does not change the die.",
                Slips = { new Slip { Option = 1, Code = "gamblers-mistake", Help = "Can the die know what it showed before?" }, new Slip { Option = 2, Code = "hot-hand", Help = "Can the die know what it showed before?" }, new Slip { Option = 3, Code = "all-six", Help = "That is the probability of six sixes, before you throw at all. Five of them have already happened." } }
            });
            Questions.Add(new Question
            {
                Concept = "What many tries tell us", Marks = 2, Level = 2, Ask = "What happens to the relative frequency of a six when you throw a fair die more and more times?",
                Options = new[] { "It comes closer to `1/6`, but it need not be exactly `1/6`", "It becomes exactly `1/6` after 600 throws", "It jumps up and down as much as in the beginning", "It keeps growing, because there are more and more sixes" }, Why = "One more throw changes the relative frequency only a little when there are many throws already. So the line settles near the probability.",
                Slips = { new Slip { Option = 1, Code = "exact-frequency", Help = "Would you be surprised by 98 sixes in 600 throws?" }, new Slip { Option = 2, Code = "no-settling", Help = "Compare the left and the right part of a line on the graph." }, new Slip { Option = 3, Code = "count-for-frequency", Help = "The number of sixes grows. What do you divide it by?" } },
                Show = Dice("Compare the left part of a line, with few throws, and the right part, with many throws.")
            });
            int sum = Any(Random, new[] { 4, 5, 6, 8, 9, 10 }), ways = 6 - Math.Abs(sum - 7); string list = string.Join(", ", Enumerable.Range(1, 6).Where(i => sum - i >= 1 && sum - i <= 6).Select(i => $"`({i} ; {sum - i})`"));
            Questions.Add(new Question
            {
                Concept = "Two dice", Marks = 2, Level = 2, Ask = $"Two fair dice are thrown together. What is the probability that the sum of the two numbers is {sum}?",
                Reply = Reply.Exact(new Fraction(ways, 36), rounded: 2), Slips = new List<Slip> { new Slip { Code = "eleven-sums", Typed = () => "1/11", Help = "The eleven sums from 2 to 12 do not have the same chance. Count pairs." }, new Slip { Code = "pairs-once", Typed = () => $"{(ways + 1) / 2}/36", Help = "`(1 ; 3)` and `(3 ; 1)` are two different pairs." } }.Where(s => Math.Abs(Expr.Read(s.Typed()).Value - ways / 36.0) > 1e-9).ToList(),
                Working = () => new[] { $"There are `6 * 6 = 36` pairs with the same chance.", $"The pairs {list} have the sum {sum}.", $"`P = {ways}/36{(new Fraction(ways, 36).Low < 36 ? $" = {new Fraction(ways, 36)}" : "")}`" },
                Show = () => Pairs("Every dot is one pair of numbers. All 36 pairs have the same chance. Which ones have the right sum?", "P = ?"), Prove = () => Pairs($"The red dots are the pairs with the sum {sum}.", $"P = {ways}/36", (i, j) => i + j == sum)
            });
            int pay = Any(Random, new[] { 5, 10 }), people = 360, winners = people * ways / 36, prize; do prize = Random.Next(2, 13) * (pay == 5 ? 2 : 4); while (prize <= pay || winners * prize > 0.8 * people * pay || winners * prize < 0.2 * people * pay); int keep = people * pay - winners * prize;
            Questions.Add(new Question
            {
                Concept = "A game at the school fair", Marks = 3, Level = 4, Ask = $"At a school fair, a player pays R{pay} to throw two dice once. A player whose sum is {sum} wins a prize. {people} people play. The school wants to keep R{keep}. How many rand can each winner get, if things go as expected?",
                Reply = Reply.Exact($"{prize}"), Slips = { new Slip { Code = "all-paid-out", Typed = () => $"{Num((double)people * pay / winners)}", Help = $"The school keeps R{keep} first. Only the rest is for prizes." } },
                Working = () => new[] { $"Expected winners: `{ways}/36 * {people} = {winners}`", $"Money for prizes: `{people} * {pay} - {keep} = {people * pay - keep}`", $"Each winner: `{people * pay - keep}/{winners} = {prize}`, so R{prize}" },
                Show = () => Pairs($"First find how many of the {people} players you expect to win.", "\"winners\" = ?"), Prove = () => Pairs($"{ways} of the 36 pairs win, so you expect {winners} of the {people} players to win.", $"{winners} * {prize} + {keep} = {people * pay}", (i, j) => i + j == sum)
            });
        }
    }
}
