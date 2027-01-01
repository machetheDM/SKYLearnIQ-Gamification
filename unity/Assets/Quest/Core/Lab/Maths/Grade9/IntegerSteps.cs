using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Integers as counters: yellow counters are +1 and red ones are -1. A pair of both is 0, so there are always enough counters to take some away. The number
    /// line above shows each step. So the learner sees why taking away negative counters makes a number larger.
    /// </summary>
    public class IntegerSteps : MathsActivity
    {
        const int Pairs = 12; const double S = 0.86; class Task { public int From, To; public bool Take, Many; } readonly Task[] tasks = new Task[4]; int round; bool done, guest; int gFrom, gGroups, gEach; bool gTake, gRed; readonly HashSet<int> kept = new HashSet<int>();
        LabChoice act, what; LabSlider groups, each; Shape yellow, red, fresh, ghost, arrow, ruler, zero; Spot here, there; Plane plane; readonly Sign[] marks = new Sign[19]; Sign plusName, minusName; string drawn = "";
        int p1, q1, a2, b2, c2, a3, b3, a4, b4, a5, b5, c5, t7, d7, h7;

        public override string Id => "integer-steps";
        public override string Title => "Take away a negative";
        public override string Topic => Grade9Maths.Integers;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Add, subtract and multiply negative numbers with counters, and see why `-(-3)` makes a number larger.";
        public override string[] Method => new[]
        {
            "A yellow counter is worth `+1`, and a red counter is worth `-1`. One of each together is worth 0.",
            "So you may put in as many pairs as you like: the number doesn't change. That is why there are always red counters to take away.",
            "In each round you get from one number to another in ONE step. Choose what you do, with which counters, and how many.",
            "The pairs in the blue band are worth 0. Only the counters outside it count. Compare them with the number line, and record the step."
        };
        public override string Model => "You can't hold a negative number in your hand. The red counters only stand for it, like money that you owe.";
        public override string[] DataSheet => new[] { "`a + (-b) = a - b` and `a - (-b) = a + b`", "Equal signs: the product is positive. Different signs: the product is negative.", "`(-3)^2 = (-3)(-3) = 9`, but `-3^2 = -(3 * 3) = -9`", "Order: brackets, powers and roots, then multiply and divide from left to right, then add and subtract from left to right." };

        bool Take => act.Index == 1; bool Red => what.Index == 1; int Each => (int)each.Value; int Groups => (int)groups.Value; Task Now => tasks[round]; int From => guest ? gFrom : Now.From; int Change(bool take, bool red, int k) => (take ? -1 : 1) * (red ? -1 : 1) * k;
        bool Show => guest ? true : done; (int from, bool take, bool red, int g, int k) Move => guest ? (gFrom, gTake, gRed, gGroups, gEach) : (Now.From, Take, Red, Groups, Each);
        static string Calc((int from, bool take, bool red, int g, int k) s, bool answer) { string n = s.red ? $"(-{s.k})" : s.g > 1 ? $"({s.k})" : $"{s.k}"; return $"{s.from} {(s.take ? "-" : "+")} {(s.g > 1 ? $"({s.g})" : "")}{n} = {(answer ? $"{s.from + (s.take ? -1 : 1) * (s.red ? -1 : 1) * s.g * s.k}" : "?")}"; }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -14, 14, -0.8, 8.6, S, 1, new V3(0, -3, 0)) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.95 };
            ruler = Scene.Shape("334155", 1, true); zero = Scene.Shape("BFDBFE", 1, true); yellow = Scene.Shape("FACC15"); red = Scene.Shape("DC2626"); fresh = Scene.Shape("16A34A"); ghost = Scene.Shape("94A3B8", 0.35, true); arrow = Scene.Shape("7C3AED"); here = plane.Spot("0F172A", 0, 6.4); there = plane.Spot("7C3AED", 0, 6.4); here.Pixels = there.Pixels = 6;
            for (int i = 0; i < marks.Length; i++) { marks[i] = Scene.Label("", 0, 0, 0); marks[i].Card = false; marks[i].Colour = "334155"; } plusName = Scene.Label("", 0, 0, 0, 0.3, "A16207"); minusName = Scene.Label("", 0, 0, 0, 0.3, "B91C1C"); plusName.Pixels = minusName.Pixels = 15;
            act = Choice("act", "What do you do?", new[] { "Add", "Take away" }, Changed); what = Choice("what", "Which counters?", new[] { "yellow (+1)", "red (−1)" }, Changed); groups = Slider("groups", "Number of groups", 1, 4, 1, 1, "", Changed); each = Slider("each", "Counters in each group", 1, 12, 1, 1, "", Changed); act.Visible = what.Visible = groups.Visible = each.Visible = () => !guest && !done && !kept.Contains(round);
            Button("do", "Do this step", Do, true).Visible = () => !guest && !done && !kept.Contains(round); Button("undo", "Go back and try again", () => { done = false; Tell(); }, true).Visible = () => !guest && done && !kept.Contains(round); Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && round < 3 && kept.Contains(round); Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Start", () => $"{Num(From)}"); Read("Goal", () => guest ? "–" : $"{Num(Now.To)}"); Formula = () => $"`{Calc(Move, Show && !(guest && hide))}`"; Table.Columns = new[] { new Column("Calculation"), new Column("You went") }; Lay(); Ask();
        }
        bool hide;
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); int N(int lo, int hi) { int v; do v = R(lo, hi); while (v == 0); return v; }
            int f = -R(2, 6); tasks[0] = new Task { From = f, To = R(2, 5) }; do f = N(-4, 3); while (f == tasks[0].From); tasks[1] = new Task { From = f, To = f + R(3, 6), Take = true }; int g = R(2, 3), k = R(2, 4); f = R(2, 6); tasks[2] = new Task { From = f, To = f - g * k, Many = true }; do { g = R(2, 4); k = R(2, 4); } while (g * k > 12 || g * k == tasks[2].From - tasks[2].To); f = -R(3, 7); tasks[3] = new Task { From = f, To = f + g * k, Take = true, Many = true };
            do { p1 = R(3, 12); q1 = R(2, 9); } while (p1 == q1); do { a2 = R(2, 7); b2 = R(3, 8); c2 = R(3, 15); } while (a2 == b2 || a2 * b2 == c2); do { a3 = R(3, 9); b3 = R(2, 4); } while (a3 == b3 || a3 * a3 == b3 * b3 * b3); var triple = new[] { (3, 4), (6, 8), (5, 12), (8, 6) }[Random.Next(4)]; a4 = triple.Item1; b4 = triple.Item2; c4 = R(2, 4);
            do { a5 = 6 * R(2, 6); b5 = R(1, 4); c5 = b5 + R(2, 3); d5 = R(2, 4); } while (a5 % (c5 - b5) != 0 || a5 % ((c5 - b5) * d5) != 0); do { t7 = -R(2, 7); d7 = R(2, 5); h7 = R(3, 5); } while (t7 - d7 * h7 == -(Math.Abs(t7) * 1) || -d7 * h7 == t7 || d7 == h7 || d7 * h7 == 2 * -t7);
        }
        int c4, d5;

        // ---- the rounds
        void Lay() { guest = hide = false; done = kept.Contains(round); if (!done) { act.Index = what.Index = 0; groups.Value = each.Value = 1; } else Settle(); Tell(); }
        void Settle() { var t = Now; int k = Math.Abs(t.To - t.From); act.Index = t.Take ? 1 : 0; what.Index = t.To > t.From != t.Take ? 0 : 1; int g = t.Many ? Enumerable.Range(2, 3).First(v => k % v == 0 && k / v > 1) : 1; groups.Value = g; each.Value = k / g; }
        void Changed() { if (!guest) Tell(); }
        void Tell()
        {
            var t = Now; if (guest) return; if (kept.Contains(round)) { Message = round < 3 ? "This round is recorded. Press Next round." : "All four rounds are done. Go to the questions."; return; }
            Message = $"Round {round + 1}. Go from {Num(t.From)} to {Num(t.To)} in one step. " + (round == 0 ? "You may add counters, or take some away." : t.Take ? $"You may only TAKE AWAY counters{(t.Many ? ", in two or more equal groups" : "")}." : "You may only ADD counters, in two or more equal groups.");
        }
        void Do()
        {
            int k = Groups * Each, has = Red ? Pairs + Math.Max(0, -Now.From) : Pairs + Math.Max(0, Now.From); if (k > 16) { Message = "There is no room for so many counters. You need fewer."; return; } if (Take && k > has) { Message = $"There are only {has} of these counters."; return; }
            done = true; int to = Now.From + Change(Take, Red, k); Message = to == Now.To && !Fits() ? "You are at the goal, but not in the way that this round asks. Read the round again." : to == Now.To ? $"You are at {Num(to)}, the goal. Record it." : $"You are at {Num(to)}, but the goal is {Num(Now.To)}. Go back and try again.";
        }
        bool Fits() => (round == 0 || Take == Now.Take) && (!Now.Many || Groups > 1);
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (kept.Contains(round)) { Tell(); return null; } if (!done) { Message = "Do the step first."; return null; } int to = Now.From + Change(Take, Red, Groups * Each);
            if (to != Now.To) { Message = $"You are at {Num(to)}, but the goal is {Num(Now.To)}. Go back and try again."; return null; } if (!Fits()) { Message = Now.Many ? $"{(Now.Take ? "Take away" : "Add")} two or more equal groups in this round." : "In this round you may only take away counters."; return null; }
            kept.Add(round); Tell(); return new Cell[] { $"`{Calc(Move, true)}`", to > Now.From ? "up" : "down" };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            plane.Fill(66, 62, 10); var s = Move; int k = s.g * s.k, to = s.from + Change(s.take, s.red, k); bool shown = Show && !(guest && hide); int plus = Pairs + Math.Max(0, s.from), minus = Pairs + Math.Max(0, -s.from); bool small = Scene.ScreenHigh < 400; string key = $"{s}{shown}";
            if (key != drawn)
            {
                drawn = key; int widest = 29; (V3, V3) At(int i, double y, double high = 1.3) => (plane.At(-14 + 0.5 + i * 27.0 / widest, y) + new V3(0.04, 0, -0.32), plane.At(-14 + 0.5 + (i + 1) * 27.0 / widest, y + high) + new V3(-0.04, 0, -0.02)); int newP = shown && !s.take && !s.red ? k : 0, newM = shown && !s.take && s.red ? k : 0, goneP = shown && s.take && !s.red ? k : 0, goneM = shown && s.take && s.red ? k : 0;
                yellow.Boxes(Enumerable.Range(0, plus - goneP).Select(i => At(i, 2.5))); red.Boxes(Enumerable.Range(0, minus - goneM).Select(i => At(i, 0.3))); fresh.Boxes(Enumerable.Range(plus, newP).Select(i => At(i, 2.5)).Concat(Enumerable.Range(minus, newM).Select(i => At(i, 0.3)))); ghost.Boxes(Enumerable.Range(plus - goneP, goneP).Select(i => At(i, 2.5)).Concat(Enumerable.Range(minus - goneM, goneM).Select(i => At(i, 0.3))));
                P2 = plus - goneP + newP; M2 = minus - goneM + newM; G1 = Math.Max(plus, P2); G2 = Math.Max(minus, M2); int both = Math.Min(P2, M2); var f0 = At(0, 0.05).Item1; var f1 = At(Math.Max(0, both - 1), 2.5, 1.55).Item2; zero.Boxes(both == 0 ? new (V3, V3)[0] : new[] { (new V3(f0.X - 0.1, f0.Y, -0.2), new V3(f1.X + 0.1, f1.Y, -0.1)) }); (V3, V3) Bar(double x0, double x1, double y0, double y1) => (plane.At(x0, y0) + new V3(0, 0, -0.06), plane.At(x1, y1) + new V3(0, 0, -0.02)); ruler.Boxes(new[] { Bar(-13.3, 13.3, 6.36, 6.44) }.Concat(Enumerable.Range(-13, 27).Select(i => Bar(i - 0.03, i + 0.03, i % 2 == 0 ? 6.1 : 6.22, 6.65))));
                arrow.Visible = shown && to != s.from; if (arrow.Visible) { arrow.At = plane.At(s.from, 7.3); arrow.Arrow(V3.Zero, plane.At(to, 7.3) - plane.At(s.from, 7.3), 0.07); }
            }
            int each2 = small ? 4 : 2, used = 0; for (int v = -12; v <= 12 && used < marks.Length; v += each2) { var m = marks[used++]; m.Visible = true; m.Text = Num(v); m.Pixels = 13; m.At = plane.At(v, 5.35); } for (; used < marks.Length; used++) marks[used].Visible = false;
            here.To(s.from, 6.4); there.To(to, 6.4); there.Visible = shown; plusName.Text = $"{P2} yellow"; minusName.Text = $"{M2} red"; double End(int n) => Math.Min(11.6, -13.5 + n * 27.0 / 29 + 2.7); plusName.At = plane.At(End(G1), 3.15); minusName.At = plane.At(End(G2), 0.95);
        }
        int P2, M2, G1, G2;

        // ---- the questions
        Action See(string say, int from, bool take, bool isRed, int g, int k, bool answer = false) => () => { guest = true; hide = !answer; gFrom = from; gTake = take; gRed = isRed; gGroups = g; gEach = k; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Subtract a negative number", Marks = 1, Level = 1, Ask = $"Calculate: `-{p1} - (-{q1})`", Reply = Reply.Exact($"{q1 - p1}"), Slips = { new Slip { Code = "two-negatives-added", Typed = () => $"{-p1 - q1}", Help = $"Taking away {q1} red counters makes the number larger." } }, Working = () => new[] { $"`-{p1} - (-{q1}) = -{p1} + {q1}`", $"`= {q1 - p1}`" },
                Show = See("Red counters are taken away. Is the number larger or smaller after that?", -4, true, true, 1, 3)
            });
            Questions.Add(new Question
            {
                Concept = "Multiply negative numbers", Marks = 2, Level = 1, Ask = $"Calculate: `(-{a2})(-{b2}) + (-{c2})`", Reply = Reply.Exact($"{a2 * b2 - c2}"), Slips = { new Slip { Code = "sign-of-product", Typed = () => $"{-a2 * b2 - c2}", Help = "Equal signs: the product is positive." }, new Slip { Code = "sign-of-sum", Typed = () => $"{a2 * b2 + c2}", Help = $"Adding `-{c2}` makes the number smaller." } },
                Working = () => new[] { $"`(-{a2})(-{b2}) = {a2 * b2}`", $"`{a2 * b2} - {c2} = {a2 * b2 - c2}`" }, Show = See("Three groups of two red counters are taken away: that is `-(3)(-2)`. In which direction do you go?", 0, true, true, 3, 2)
            });
            int cube = b3 * b3 * b3; Questions.Add(new Question
            {
                Concept = "Powers of negative numbers", Marks = 2, Level = 2, Ask = $"Calculate: `-{a3}^2 + (-{b3})^3`", Reply = Reply.Exact($"{-a3 * a3 - cube}"), Slips = { new Slip { Code = "minus-inside-power", Typed = () => $"{a3 * a3 - cube}", Help = $"Only the {a3} is squared. The minus sign stands in front of the power." }, new Slip { Code = "sign-of-cube", Typed = () => $"{-a3 * a3 + cube}", Help = $"Three negative factors: what is the sign of `(-{b3})(-{b3})(-{b3})`?" }, new Slip { Code = "power-as-product", Typed = () => $"{-2 * a3 - 3 * b3}", Help = $"`{a3}^2` means `{a3} * {a3}`, and not `{a3} * 2`." } },
                Working = () => new[] { $"`-{a3}^2 = -({a3} * {a3}) = -{a3 * a3}`", $"`(-{b3})^3 = (-{b3})(-{b3})(-{b3}) = -{cube}`", $"`-{a3 * a3} - {cube} = {-a3 * a3 - cube}`" }
            });
            int root = (int)Math.Round(Math.Sqrt(a4 * a4 + b4 * b4)), c43 = c4 * c4 * c4; Questions.Add(new Question
            {
                Concept = "Roots", Marks = 2, Level = 2, Ask = $"Calculate without a calculator: `sqrt({a4 * a4} + {b4 * b4}) + root(3 ; -{c43})`", Reply = Reply.Exact($"{root - c4}"), Slips = { new Slip { Code = "root-of-each-term", Typed = () => $"{a4 + b4 - c4}", Help = "Add under the root first. Then take the root of the sum." }, new Slip { Code = "sign-of-cube", Typed = () => $"{root + c4}", Help = $"Which number, multiplied by itself three times, gives −{c43}?" } },
                Working = () => new[] { $"`sqrt({a4 * a4 + b4 * b4}) = {root}`", $"`root(3 ; -{c43}) = -{c4}`, because `(-{c4})^3 = -{c43}`", $"`{root} - {c4} = {root - c4}`" }
            });
            int q5 = a5 / (b5 - c5); Questions.Add(new Question
            {
                Concept = "Order of operations", Marks = 3, Level = 2, Ask = $"Calculate: `{a5} -: ({b5} - {c5}) xx {d5}`", Reply = Reply.Exact($"{q5 * d5}"), Slips = { new Slip { Code = "multiplied-first", Typed = () => $"{a5 / ((b5 - c5) * d5)}", Help = "Multiply and divide from LEFT to RIGHT. Here the division comes first." }, new Slip { Code = "sign-of-product", Typed = () => $"{-q5 * d5}", Help = "Check the sign of the number in the brackets." } },
                Working = () => new[] { $"`{b5} - {c5} = {b5 - c5}`", $"`{a5} -: ({b5 - c5}) = {q5}`", $"`{q5} * {d5} = {q5 * d5}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Negative numbers in a story", Marks = 2, Level = 2, Unit = "°C", Ask = $"In Sutherland it is {Num(t7)} °C at 22:00. In the next {h7} hours, it gets {d7} °C colder every hour. What is the temperature then?", Reply = Reply.Exact($"{t7 - d7 * h7}"), Slips = { new Slip { Code = "one-step-only", Typed = () => $"{t7 - d7}", Help = $"That is the temperature after one hour. {h7} hours go by." }, new Slip { Code = "wrong-direction", Typed = () => $"{t7 + d7 * h7}", Help = "It gets colder. Does the number become larger or smaller?" } },
                Working = () => new[] { $"`{t7} + ({h7})(-{d7}) = {t7} - {d7 * h7}`", $"`= {t7 - d7 * h7}`" }, Show = See("Every group of red counters is one hour.", t7, false, true, h7, d7 * h7 <= 12 ? d7 : 2)
            });
        }
    }
}
