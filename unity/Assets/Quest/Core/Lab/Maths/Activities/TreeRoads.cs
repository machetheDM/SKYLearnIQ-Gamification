using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A tree diagram made of roads. People take a ball from a basket at each fork, and walk along the road of its colour. The learner
    /// packs the second baskets, and taps the places at the end that belong to an event. End 0 is red red, 1 is red blue, 2 is blue red
    /// and 3 is blue blue. 1 unit is 1 m.
    /// </summary>
    public class TreeRoads : MathsActivity
    {
        const string Red = "DC2626", Blue = "2563EB", Rain = "0369A1", Dry = "D97706", Late = "BE123C", Green = "059669", Lit = "FACC15";
        static readonly V3 Gate = new V3(-7.6, 0, 0), Fork = new V3(-6, 0, 0);
        static readonly V3[] Middle = { new V3(-0.6, 0, 4.1), new V3(-0.6, 0, -4.1) }, Ends = { new V3(6.9, 0, 6), new V3(6.9, 0, 1.95), new V3(6.9, 0, -2.15), new V3(6.9, 0, -6.2) };
        class Round { public int R, B; public bool Back; public string Event, Words, After; public Func<int, bool> Want; public int T => R + B; public int People => Back ? T * T : T * (T - 1); public int At(int e) { int first = e < 2 ? R : B, second = e % 2 == 0 ? R : B; return first * (Back || e == 1 || e == 2 ? second : second - 1); } }

        Round[] rounds; int round; bool asked = true, walked; readonly bool[] lit = new bool[4];
        LabSlider[] pack; readonly string[] branch = new string[6], ends = new string[4]; string formula = "";
        readonly Shape[] roads = new Shape[7], strips = new Shape[6], pads = new Shape[4], balls = new Shape[30]; readonly Sign[] branches = new Sign[6], places = new Sign[4]; readonly Prop[] flags = new Prop[8], baskets = new Prop[3]; Prop gate; double open;
        readonly List<ProbabilityPerson> people = new List<ProbabilityPerson>(); readonly int[] to = new int[25]; readonly double[] wait = new double[25];

        public override string Id => "tree-roads";
        public override string Title => "A tree made of roads";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Send people down a tree of roads, and find out why you multiply along the roads and add between them.";
        public override string[] Method => new[]
        {
            "Everyone takes one ball from the first basket and walks along the road of that colour. At the next basket they take a second ball.",
            "Read the rule of the round. Does the first ball go back, or does it stay out? Pack the two baskets on the right in the same way.",
            "Open the gate and watch how many people reach each end.",
            "Tap the ends that belong to the event. Record it, and do all three rounds."
        };
        public override string Model => "Here every group splits in exactly the expected way. Real people who draw balls come close to these numbers, but seldom hit them exactly.";
        public override string[] DataSheet => new[] { "Along a road: multiply the probabilities.", "Different ends: add the probabilities.", "All the branches that leave one fork add up to 1." };

        protected override void Build()
        {
            Scene.Room = "ProbabilityVeld"; gate = Scene.Add("ProbabilityGate", Gate.X, 0, 0); gate.Scale = 0.75;
            for (int i = 0; i < 7; i++) { roads[i] = Scene.Shape("DCC69A", 1, true); Ribbon(roads[i], i == 6 ? new[] { new V3(-12, 0, 0), Fork } : Way(i), 0.5, 0.02 + 0.002 * i); }
            for (int i = 0; i < 6; i++) { strips[i] = Scene.Shape(Red, 1, true); Ribbon(strips[i], Way(i), 0.13, 0.05); branches[i] = Scene.Label("", 0, 0, 0); branches[i].Pixels = 15; }
            for (int i = 0; i < 6; i++) { var w = Way(i); var m = w[w.Length / 2]; bool up = i % 2 == 0; branches[i].At = new V3(i < 2 ? -3.3 : 2.1, 0.1, m.Z + (i < 2 ? (up ? 1.0 : -1.0) : up ? 1.0 : -1.0)); }
            for (int i = 0; i < 4; i++)
            {
                int me = i; var p = Ends[i]; pads[i] = Scene.Shape("F1F5F9", 0.5, true); pads[i].Tap = "end" + i; pads[i].Fill(new[] { p + new V3(-2.1, 0.06, -1.2), p + new V3(2.1, 0.06, -1.2), p + new V3(2.1, 0.06, 1.2), p + new V3(-2.1, 0.06, 1.2) }, V3.Up);
                Button("end" + i, "An end of the roads", () => { if (asked && Kept) return; lit[me] = !lit[me]; if (asked && walked) Message = Order; }).InScene = true;
                for (int k = 0; k < 2; k++) { flags[2 * i + k] = Scene.Add("ProbabilityFlag", p.X + 2.4 + 0.8 * k, 0, p.Z - 0.3); }
                places[i] = Scene.Label("", p.X, 0.1, p.Z + 1.85); places[i].Pixels = 13;
            }
            var stands = new[] { new V3(-6.1, 0, 3.4), new V3(-1.9, 0, 6.6), new V3(-1.9, 0, -6.6) }; for (int i = 0; i < 3; i++) baskets[i] = Scene.Add("ProbabilityBasket", stands[i].X, 0, stands[i].Z);
            for (int i = 0; i < 30; i++) balls[i] = Scene.Shape(Red).Ball(0.23, 12);
            for (int i = 0; i < 25; i++) { var p = new ProbabilityPerson(Scene, i, 1.05) { Speed = 4.6 }; p.Shirt = "F1F5F9"; people.Add(p); }

            string[] name = { "Upper basket: red balls", "Upper basket: blue balls", "Lower basket: red balls", "Lower basket: blue balls" };
            pack = name.Select((n, i) => { var s = Slider(new[] { "up-red", "up-blue", "low-red", "low-blue" }[i], n, 0, 5, 1, 0); s.Visible = () => asked && !walked; return s; }).ToArray();
            Button("gate", "Open the gate", Go, true).Visible = () => asked && !walked;
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => asked && round < 2 && Kept;
            Button("back", "Back to the round", Task, true).Visible = () => !asked;
            Read("In the yellow places", () => asked && walked ? $"{Enumerable.Range(0, 4).Where(e => lit[e]).Sum(rounds[round].At)} of {rounds[round].People} people" : "?");
            Formula = () => asked ? Sum() : formula;
            Table.Columns = new[] { new Column("First ball"), new Column("Event"), new Column("People", "", 0), new Column("Probability") };
            MakeRounds(); Task(); Ask();
        }

        void MakeRounds()
        {
            int r = 2 + Random.Next(2); bool more = Random.Next(2) == 0;
            rounds = new[]
            {
                new Round { R = r, B = 5 - r, Back = true, Event = "\"both red\"", Words = "both balls are red", Want = e => e == 0, After = "Only one road leads there, so you multiply along it. The second draw is the same as the first, because the ball went back." },
                new Round { R = r, B = 5 - r, Event = "\"different colours\"", Words = "the two balls have different colours", Want = e => e == 1 || e == 2, After = "Two roads lead there. Multiply along each road, and then add the two answers." },
                more ? new Round { R = 3, B = 1, Event = "\"at least one blue\"", Words = "at least one ball is blue", Want = e => e > 0, After = "Nobody can reach blue, blue: the only blue ball is already out. You can also calculate 1 − P(both red)." }
                    : new Round { R = 2, B = 2, Event = "\"at least one red\"", Words = "at least one ball is red", Want = e => e < 3, After = "Three roads lead there. It is faster to calculate 1 − P(both blue)." }
            };
        }

        bool Kept => Table.Rows.Any(r => r[1].Text == $"`{rounds[round].Event}`");
        string Rule => rounds[round].Back ? "Everyone puts the first ball back." : "The first ball stays out.";
        string Order => $"Now tap every end where {rounds[round].Words}. Then record it.";

        void Task()
        {
            var r = rounds[round]; asked = true; for (int i = 0; i < 4; i++) lit[i] = Kept && r.Want(i);
            Colours(Red, Blue, Red, Blue); foreach (var b in baskets) b.Visible = true; walked = Kept; foreach (var s in pack) s.Value = 0;
            if (Kept) { Pack(); for (int i = 0; i < r.People; i++) people[i].Stand(Spot(i)); Message = r.After; }
            else { Queue(); Message = $"Round {round + 1}. The first basket has {r.R} red and {r.B} blue {(r.B == 1 ? "ball" : "balls")}. {Rule} Pack the other two baskets as they are for the second draw, and open the gate."; }
        }

        void Pack() { var r = rounds[round]; int out1 = r.Back ? 0 : 1; pack[0].Value = r.R - out1; pack[1].Value = r.B; pack[2].Value = r.R; pack[3].Value = r.B - out1; }

        void Queue()
        {
            int n = rounds[round].People; var goes = new List<int>(); for (int e = 0; e < 4; e++) for (int k = 0; k < rounds[round].At(e); k++) goes.Add(e); goes = Mixed(new Random(round + 3), goes).ToList();
            for (int i = 0; i < 25; i++) { people[i].Prop.Visible = i < n; if (i >= n) continue; to[i] = goes[i]; wait[i] = 0; people[i].Stand(new V3(-8.6 - 0.72 * (i / 5), 0, (i % 5 - 2) * 1.2 + 0.25 * (i / 5 % 2))); }
        }

        V3 Spot(int i) { int before = Enumerable.Range(0, i).Count(k => to[k] == to[i]); return Ends[to[i]] + new V3(-1.65 + 0.8 * (before % 5), 0, before < 5 ? 0.15 : -0.85); }

        void Go()
        {
            var r = rounds[round]; int less = r.Back ? 0 : 1; bool up = pack[0].Value == r.R - less && pack[1].Value == r.B, low = pack[2].Value == r.R && pack[3].Value == r.B - less;
            if (!up || !low)
            {
                string where = up ? "lower" : "upper", colour = up ? "blue" : "red";
                Message = r.Back ? $"The gate stays closed. Look at the {where} basket. Everyone put the first ball back. How many balls of each colour can they choose from now?"
                    : $"The gate stays closed. Look at the {where} basket. Everyone who comes here took one {colour} ball out of {r.R} red and {r.B} blue, and kept it. Which balls are left?";
                return;
            }
            walked = true; Message = $"{r.People} people walk. Watch where they go. {Order}";
            for (int i = 0; i < r.People; i++) { int e = to[i]; wait[i] = 0.4 + 0.16 * i; var path = new List<V3> { Gate, Fork }; path.AddRange(Way(e / 2)); path.AddRange(Way(2 + e)); path.Add(Spot(i)); people[i].Go(path.ToArray()); }
        }

        /// <summary>P(yellow) as a sum of products, with "?" until the people have walked.</summary>
        string Sum()
        {
            var on = Enumerable.Range(0, 4).Where(e => lit[e]).ToArray(); if (on.Length == 0) return "`P(\"yellow\") = 0`"; if (pack[0].Value + pack[1].Value == 0 || pack[2].Value + pack[3].Value == 0) return "`P(\"yellow\") = ?`"; var r = rounds[round];
            string end = walked ? $"{on.Sum(r.At)}/{r.People}" : "?"; if (walked && on.Length > 3) return $"`P(\"yellow\") = {r.People}/{r.People} = 1`";
            return "`" + (on.Length > 2 ? "P" : "P(\"yellow\")") + " = " + string.Join(" + ", on.Select(e => $"{branch[e / 2]} * {branch[2 + e]}")) + $" = {end}`";
        }

        protected override Cell[] Measure()
        {
            var r = rounds[round]; if (!asked) { Message = "Go back to the round first."; return null; }
            if (Kept) { Message = round < 2 ? "This round is recorded already. Press Next round." : "All three rounds are recorded. Go to the questions."; return null; }
            if (!walked) { Message = "Pack the two baskets and open the gate first."; return null; }
            int wrong = Enumerable.Range(0, 4).Where(e => lit[e] != r.Want(e)).DefaultIfEmpty(-1).First();
            if (wrong >= 0) { Message = $"Not yet. Look at the end {Named(wrong)}. Is it true there that {r.Words}?"; return null; }
            Message = r.After; int n = Enumerable.Range(0, 4).Where(r.Want).Sum(r.At); var p = new Fraction(n, r.People);
            return new Cell[] { r.Back ? "goes back" : "stays out", $"`{r.Event}`", n, $"`{n}/{r.People}{(p.Low < r.People ? $" = {p}" : "")}`" };
        }
        static string Named(int e) => (e < 2 ? "red" : "blue") + ", " + (e % 2 == 0 ? "red" : "blue");

        // ---- the land
        /// <summary>Road 0 and 1 leave the first fork, and 2 to 5 lead to the ends.</summary>
        static V3[] Way(int road)
        {
            V3 a = road < 2 ? Fork : Middle[(road - 2) / 2], b = road < 2 ? Middle[road] : Ends[road - 2] + new V3(-2, 0, 0);
            return Enumerable.Range(0, 15).Select(i => { double t = i / 14.0, s = t * t * (3 - 2 * t); return new V3(a.X + (b.X - a.X) * t, 0, a.Z + (b.Z - a.Z) * s); }).ToArray();
        }
        static void Ribbon(Shape s, V3[] way, double half, double high)
        {
            var at = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < way.Length; i++)
            {
                var d = (way[Math.Min(i + 1, way.Length - 1)] - way[Math.Max(0, i - 1)]).Unit; var side = new V3(-d.Z, 0, d.X) * half; int n = at.Count; at.Add(way[i] - side + V3.Up * high); at.Add(way[i] + side + V3.Up * high);
                if (i > 0) tri.AddRange(new[] { n - 2, n - 1, n + 1, n - 2, n + 1, n });
            }
            s.Set(at, tri);
        }
        void Colours(string a, string b, string c, string d)
        { string[] first = { a, b }, second = { c, d }; for (int i = 0; i < 6; i++) strips[i].Colour = i < 2 ? first[i] : second[i % 2]; for (int e = 0; e < 4; e++) { flags[2 * e]["Cloth"].Colour = first[e / 2]; flags[2 * e + 1]["Cloth"].Colour = second[e % 2]; } }

        protected override void Tick(double dt)
        {
            Fit(Scene, Box(-11.9, 11.1, 0, 0, -7.6, 8.1), 0, 64, 56, 54, 4); var r = rounds[round];
            open = Ease(open, walked && asked ? 1 : 0, 5, dt); gate["Boom"].Turn = new V3(0, -88 * open, 0);
            int[] many = { r.R, r.B, (int)pack[0].Value, (int)pack[1].Value, (int)pack[2].Value, (int)pack[3].Value };
            if (asked)
            {
                branch[0] = $"{r.R}/{r.T}"; branch[1] = $"{r.B}/{r.T}"; for (int i = 0; i < 2; i++) { int all = many[2 + 2 * i] + many[3 + 2 * i]; for (int k = 0; k < 2; k++) branch[2 + 2 * i + k] = all == 0 ? "?" : $"{many[2 + 2 * i + k]}/{all}"; }
                for (int e = 0; e < 4; e++) ends[e] = walked && people.Take(r.People).All(p => !p.Walking) ? $"{Named(e)}: {r.At(e)}" : Named(e);
            }
            for (int i = 0; i < 6; i++) { branches[i].Text = branch[i] == "" ? "" : $"`{branch[i]}`"; branches[i].Visible = branch[i] != ""; }
            for (int e = 0; e < 4; e++) { pads[e].Colour = lit[e] ? Lit : "F1F5F9"; pads[e].Alpha = lit[e] ? 0.85 : 0.5; places[e].Text = ends[e]; }
            for (int k = 0; k < 3; k++) for (int i = 0; i < 10; i++)
            {
                var b = balls[10 * k + i]; b.Visible = asked && i < many[2 * k] + many[2 * k + 1]; if (!b.Visible) continue; b.Colour = i < many[2 * k] ? Red : Blue;
                double a = i * Math.PI / 3; b.At = baskets[k].Anchor("Balls") + (i < 6 ? new V3(0.5 * Math.Cos(a), 0, 0.5 * Math.Sin(a)) : i == 6 ? V3.Zero : new V3(0.27 * Math.Cos(2 * a), 0.36, 0.27 * Math.Sin(2 * a)));
            }
            Scene.Dots.Clear();
            for (int i = 0; i < 25; i++)
            {
                var p = people[i]; p.Prop.Visible = asked && i < r.People; if (!p.Prop.Visible) continue; if (walked && wait[i] > 0) { wait[i] -= dt; p.Jump = 0; continue; }
                p.Jump = walked && !p.Walking && lit[to[i]] ? 0.25 : 0; p.Step(dt); if (!walked) continue;
                if (p.Ground.X > Fork.X) Scene.Dots.Add(new Dot { At = p.Prop.At + new V3(-0.27, 1.95, 0), Size = 0.2, Alpha = 1, Colour = to[i] < 2 ? Red : Blue });
                if (p.Ground.X > Middle[0].X) Scene.Dots.Add(new Dot { At = p.Prop.At + new V3(0.27, 1.95, 0), Size = 0.2, Alpha = 1, Colour = to[i] % 2 == 0 ? Red : Blue });
            }
        }

        // ---- the questions
        /// <summary>Another tree for a question: six branches and four ends in words.</summary>
        void Put(string say, string form, string[] six, string[] four, params int[] yellow)
        { asked = false; for (int i = 0; i < 6; i++) branch[i] = six[i]; for (int e = 0; e < 4; e++) { ends[e] = four[e]; lit[e] = yellow.Contains(e); } foreach (var b in baskets) b.Visible = false; formula = $"`{form}`"; Message = say; }

        void Ask()
        {
            int N(int a, int b) => Random.Next(a, b + 1); string[] unknown = { "?", "?", "?", "?", "?", "?" }, coloured = { "red, red", "red, blue", "blue, red", "blue, blue" };
            int R, B; do { R = N(3, 7); B = N(3, 7); } while (R == B || R + B > 11 || R + B < 7); int T = R + B, same = R * (R - 1) + B * (B - 1), all = T * (T - 1);
            string[] full = { $"{R}/{T}", $"{B}/{T}", $"{R - 1}/{T - 1}", $"{B}/{T - 1}", $"{R}/{T - 1}", $"{B - 1}/{T - 1}" };
            void Bag() => Colours(Red, Blue, Red, Blue);
            Questions.Add(new Question
            {
                Concept = "A branch without putting back", Marks = 1, Level = 1, Ask = $"A bag has {R} red and {B} blue balls. Lerato takes a ball at random and keeps it. It is blue. Then Lerato takes another ball. What is the probability that the second ball is red?",
                Reply = Reply.Exact(new Fraction(R, T - 1), rounded: 2), Slips = { new Slip { Code = "same-total", Typed = () => $"{R}/{T}", Help = "How many balls are in the bag for the second draw?" }, new Slip { Code = "took-red", Typed = () => $"{R - 1}/{T - 1}", Help = "The first ball was blue. How many red balls are still in the bag?" } },
                Working = () => new[] { $"{T - 1} balls are left, and {R} of them are red: `P = {R}/{T - 1}`" },
                Show = () => { Bag(); Put("Follow the blue road to the lower fork. The next branch up is the one that you need.", "P = ?", new[] { $"{R}/{T}", $"{B}/{T}", "?", "?", "?", "?" }, coloured); },
                Prove = () => { Bag(); Put($"At the lower fork, {T - 1} balls are left. The two branches add up to 1.", $"{R}/{T - 1} + {B - 1}/{T - 1} = 1", full, coloured); }
            });
            Questions.Add(new Question
            {
                Concept = "Two ends without putting back", Marks = 3, Level = 2, Ask = $"Lerato starts again with {R} red and {B} blue balls, and takes two balls without putting the first one back. Calculate the probability that both balls have the same colour.",
                Reply = Reply.Exact(new Fraction(same, all), rounded: 2),
                Slips =
                {
                    new Slip { Code = "put-back", Typed = () => $"{R * R + B * B}/{T * T}", Help = "The first ball stays out. Both numbers of the second fraction change." },
                    new Slip { Code = "one-end", Typed = () => $"{R * (R - 1)}/{all}", Help = "That is red and red. Which other end has the same colour twice?" },
                    new Slip { Code = "different", Typed = () => $"{all - same}/{all}", Help = "That is the probability of two different colours." }
                },
                Working = () => new[] { $"`P(\"red, red\") = {full[0]} * {full[2]} = {R * (R - 1)}/{all}`", $"`P(\"blue, blue\") = {full[1]} * {full[5]} = {B * (B - 1)}/{all}`", $"`P(\"same colour\") = {R * (R - 1)}/{all} + {B * (B - 1)}/{all} = {same}/{all}{(new Fraction(same, all).Low < all ? $" = {new Fraction(same, all)}" : "")}`" },
                Show = () => { Bag(); Put("Read the names of the four ends. Which ends belong to the event? Fill in the branches that lead to them.", "P = ?", unknown, coloured); },
                Prove = () => { Bag(); Put("Multiply along each yellow road, and add the two answers.", $"P = {full[0]} * {full[2]} + {full[1]} * {full[5]} = {same}/{all}", full, coloured, 0, 3); }
            });
            Questions.Add(new Question
            {
                Concept = "When draws are independent", Marks = 2, Level = 1, Ask = "Two balls are taken from a bag with red and blue balls. `A`: the first ball is red. `B`: the second ball is red. When are `A` and `B` independent?",
                Options = new[] { "When the first ball is put back, because then the first draw does not change the second one", "When the first ball stays out, because then the two balls are different", "Always, because the balls are taken at random", "Never, because both balls come from the same bag" },
                Why = "When the ball goes back, the probability of red is the same at both second forks. When it stays out, the second probability depends on the first ball.",
                Slips = { new Slip { Option = 1, Code = "without-independent", Help = "Compare the red branches at the upper and at the lower fork. Are they equal when the ball stays out?" }, new Slip { Option = 2, Code = "random-independent", Help = "Random is not enough. Does the first ball change what is in the bag?" } },
                Show = () => { Bag(); Put("Compare the red branch of the upper fork with the red branch of the lower fork. When are they equal?", "P = ?", new[] { "", "", "?", "", "?", "" }, coloured); },
                Prove = () => { Bag(); Put("Here the ball went back. The red branch is 3/5 at every fork, so the first ball changes nothing.", "P(A \"and\" B) = P(A) * P(B) = 3/5 * 3/5 = 9/25", new[] { "3/5", "2/5", "3/5", "2/5", "3/5", "2/5" }, coloured, 0); }
            });

            int rain, wet, dry; do { rain = N(2, 6); wet = N(5, 8); dry = N(1, 4); } while (rain == 5 || wet == 5 || rain * wet == (10 - rain) * dry); int late = rain * wet + (10 - rain) * dry; string D(int n, int of) => Num((double)n / of, 4);
            string[] days = { D(rain, 10), D(10 - rain, 10), D(wet, 10), D(10 - wet, 10), D(dry, 10), D(10 - dry, 10) }, weather = { "rain, late", "rain, on time", "dry, late", "dry, on time" };
            Questions.Add(new Question
            {
                Concept = "A tree about the weather", Marks = 3, Level = 2, Ask = $"In summer, the probability of rain in the morning is {days[0]}. When it rains, the probability that Sipho's taxi is late is {days[2]}. When it is dry, the probability that it is late is {days[4]}. Calculate the probability that the taxi is late on a summer morning.",
                Reply = Reply.Exact(D(late, 100)),
                Slips =
                {
                    new Slip { Code = "rain-only", Typed = () => D(rain * wet, 100), Help = "The taxi can also be late on a dry morning." },
                    new Slip { Code = "added-branches", Typed = () => D(wet + dry, 10), Help = "First multiply each of these by the probability of rain, or of a dry morning." },
                    new Slip { Code = "forgot-dry-share", Typed = () => D(rain * wet + rain * dry, 100), Help = "What is the probability of a dry morning?" }
                },
                Working = () => new[] { $"`P(\"rain and late\") = {days[0]} * {days[2]} = {D(rain * wet, 100)}`", $"`P(\"dry and late\") = {days[1]} * {days[4]} = {D((10 - rain) * dry, 100)}`", $"`P(\"late\") = {D(rain * wet, 100)} + {D((10 - rain) * dry, 100)} = {D(late, 100)}`" },
                Show = () => { Colours(Rain, Dry, Late, Green); Put("First the weather, then the taxi. Write the three given numbers on their branches. Every fork adds up to 1.", "P = ?", unknown, weather); },
                Prove = () => { Colours(Rain, Dry, Late, Green); Put($"Think of 100 mornings: {rain * 10} with rain and {100 - rain * 10} dry. The taxi is late on {rain * wet} + {(10 - rain) * dry} = {late} of them.", $"P = {days[0]} * {days[2]} + {days[1]} * {days[4]} = {D(late, 100)}", days, new[] { $"rain, late: {rain * wet}", $"rain, on time: {rain * (10 - wet)}", $"dry, late: {(10 - rain) * dry}", $"dry, on time: {(10 - rain) * (10 - dry)}" }, 0, 2); }
            });

            int m = N(3, 5); string[] guess = { "right, right", "right, wrong", "wrong, right", "wrong, wrong" }, chance = { $"1/{m}", $"{m - 1}/{m}", $"1/{m}", $"{m - 1}/{m}", $"1/{m}", $"{m - 1}/{m}" }; int cube = m * m * m, miss = (m - 1) * (m - 1) * (m - 1);
            Questions.Add(new Question
            {
                Concept = "At least one", Marks = 3, Level = 3, Ask = $"Thandi guesses the answers of three questions. Each question has {m} options, and one of them is right. Calculate the probability that Thandi gets at least one answer right.",
                Reply = Reply.Exact(new Fraction(cube - miss, cube), rounded: 2),
                Slips =
                {
                    new Slip { Code = "none-right", Typed = () => $"{miss}/{cube}", Help = "That is the probability that no answer is right. Which event is its complement?" },
                    new Slip { Code = "all-right", Typed = () => $"1/{cube}", Help = "That is the probability that all three answers are right." },
                    new Slip { Code = "exactly-one", Typed = () => $"{3 * (m - 1) * (m - 1)}/{cube}", Help = "That is exactly one right answer. At least one can also be two or three." }
                },
                Working = () => new[] { $"`P(\"all wrong\") = {m - 1}/{m} * {m - 1}/{m} * {m - 1}/{m} = {miss}/{cube}`", $"`P(\"at least one right\") = 1 - {miss}/{cube}`", $"`= {cube - miss}/{cube}`" },
                Show = () => { Colours(Green, Late, Green, Late); Put("This tree shows only two questions. At how many of its ends is at least one answer right? At how many is no answer right? Your problem has one more question.", "P = ?", unknown, guess); },
                Prove = () => { Colours(Green, Late, Green, Late); Put($"Only one end has no right answer. With a third question it has the probability {m - 1}/{m} once more.", $"1 - {m - 1}/{m} * {m - 1}/{m} * {m - 1}/{m} = {cube - miss}/{cube}", chance, guess, 0, 1, 2); }
            });

            int r, t; do { t = N(5, 11); r = N(2, t - 2); } while (Gcd(r, t) != 1 || r == t - r);
            Questions.Add(new Question
            {
                Concept = "How many blue balls", Marks = 3, Level = 3, Ask = $"A bag has {r} red balls and some blue balls. A ball is taken at random and put back. Then a ball is taken again. The probability that both balls are red is `{r * r}/{t * t}`. How many blue balls are in the bag?",
                Reply = Reply.Exact($"{t - r}"),
                Slips = { new Slip { Code = "total-for-blue", Typed = () => $"{t}", Help = "That is the number of all the balls in the bag." }, new Slip { Code = "forgot-root", Typed = () => $"{t * t - r * r}", Help = "The fraction is the product of two equal branches. What is one branch?" } },
                Working = () => new[] { $"`P(\"red\") * P(\"red\") = {r * r}/{t * t}`", $"`P(\"red\") = {r}/{t}`", $"There are {t} balls, and `{t} - {r} = {t - r}` of them are blue." },
                Show = () => { Bag(); Put("The ball goes back, so both red branches on the yellow road are equal. Their product is given.", $"? * ? = {r * r}/{t * t}", new[] { "?", "", "?", "", "", "" }, coloured, 0); },
                Prove = () => { Bag(); Put($"{t} balls, of which {r} are red and {t - r} are blue.", $"{r}/{t} * {r}/{t} = {r * r}/{t * t}", new[] { $"{r}/{t}", $"{t - r}/{t}", $"{r}/{t}", $"{t - r}/{t}", $"{r}/{t}", $"{t - r}/{t}" }, coloured, 0); }
            });
        }
    }
}
