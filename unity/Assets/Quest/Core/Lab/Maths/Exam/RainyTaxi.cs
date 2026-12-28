using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A tree diagram made of roads. The width of a road is its probability, so a road that splits shows a part of a part, and roads that come
    /// together show a sum. Every place u from 0 to 1 across the first road stands for one morning, and keeps its place in all the roads after it.
    /// </summary>
    public class RainyTaxi : MathsProblem
    {
        const string Lit = "FACC15", Dark = "334155"; const int Moving = 18;
        static readonly double[][] Columns = { new[] { -6.4, -1.2, 4.6 }, new[] { -7, -3.6, -0.2, 3.2 } };
        static readonly string[] Rain = { "3B82F6", "F59E0B" }, Late = { "EF4444", "22C55E" }, Tea = { "A16207", "22B8CF" };

        int rain, lateWet, lateDry;                              // percentages
        int often, dryTea, people, any;                          // tea: how many times as often in the rain, the percentage when it is dry, and in thousandths on any morning
        int red, tickets, price, keep, paid, back;               // the percentage of red, and the rain tickets: how many pay out, and how many cents
        LabChoice picture; LabSlider guess; string formula; readonly bool[] lit = new bool[8]; double time;
        readonly Shape[] roads = new Shape[14], bars = new Shape[5], pads = new Shape[8]; readonly Prop[] taxis = new Prop[Moving], walkers = new Prop[Moving], lamps = new Prop[24], poles = new Prop[3];
        readonly Sign[] names = new Sign[5], branch = new Sign[6], poleNames = new Sign[3];
        Question tree, onTime, cups, reds, winners, payout;

        public override string Id => "exam-probability-rain-traffic";
        public override string Title => "Rain, traffic and a taxi";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use tree diagrams with percentages, with an unknown `x` and with three steps, and use a probability to plan an amount of money.";
        public override string[] Problem => new[]
        {
            $"Nosipho drives a taxi from Umlazi to the centre of Durban every morning. It rains on {rain}% of the mornings. When it rains, the probability that the taxi is late is {lateWet}%. When it does not rain, the probability that it is late is {lateDry}%.",
            $"At a stall in Umlazi, {people} people buy a drink every morning: each person buys a cup of tea or a juice. The probability that a person buys tea is {Times} as high on a morning with rain as on a morning without rain. On any morning, the probability that a person buys tea is {Num(any / 1000.0)}.",
            $"There are three traffic lights on the way. At each traffic light, the probability that the taxi must stop for a red light is {Num(red / 100.0)}. The three traffic lights work independently.",
            $"Passengers can also buy a rain ticket for R{price}. If it rains and the taxi is late on that morning, the ticket pays the passenger a fixed amount. Nosipho sells {tickets} rain tickets in one year. She wants to keep {keep}% of the ticket money."
        };
        string Times => often == 2 ? "twice" : often == 3 ? "three times" : "four times";
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 11.2", "NSC May/June 2025 P1, question 10.2", "NSC November 2023 P1, question 10.2", "NSC May/June 2023 P1, question 10.1", "NSC November 2020 P1, question 11.2" };
        public override string Model => "The rain tickets are for many different mornings, so the number that pays out is close to the expected number. Real traffic lights often work together, so they are not quite independent.";
        public override string[] DataSheet => new[] { "The branches that leave one fork add up to 1.", "Expected number `= n * P(A)` for `n` tries" };

        protected override void Build()
        {
            int N(int a, int b) => Random.Next(a, b + 1);
            do
            {
                rain = 5 * N(3, 8); lateWet = 5 * N(10, 16); lateDry = 5 * N(2, 5); tickets = 100 * N(4, 9); price = Any(Random, new[] { 5, 6, 8, 9, 10, 12 }); keep = Any(Random, new[] { 20, 25, 30, 40, 60 }); paid = tickets * rain * lateWet / 10000;
                back = price * tickets * (100 - keep) / Math.Max(1, paid);
            }
            while (tickets * rain * lateWet % 10000 != 0 || price * tickets * (100 - keep) % paid != 0 || back % 50 != 0 || back < 200 * price || lateWet == 100 - lateDry || lateWet + lateDry == 65 && rain == 40);
            do { often = N(2, 4); dryTea = 5 * N(2, 6); people = Any(Random, new[] { 80, 100, 140, 160, 180, 200 }); any = dryTea * (rain * often + 100 - rain) / 10; }
            while (often * dryTea > 80 || dryTea * (rain * often + 100 - rain) % 10 != 0 || people * dryTea % 100 != 0 || people * any % 1000 == 0 && any == 500);
            red = Any(Random, new[] { 30, 40, 60, 70 });

            Scene.Room = "ProbabilityExamRank"; picture = Choice("picture", "Picture", new[] { "Taxi", "Tea stall", "Traffic lights" }, () => { Clear(); Message = Say(); });
            int most = 5 * ((100 / often - 1) / 5); guess = Slider("x", "Your guess for `x`", 0.05, most / 100.0, 0.05, dryTea == 10 ? 0.15 : 0.1); guess.Visible = () => picture.Index == 1;
            for (int i = 0; i < roads.Length; i++) roads[i] = Scene.Shape("FFFFFF", 0.9, true); for (int i = 0; i < bars.Length; i++) bars[i] = Scene.Shape(Dark, 1, true);
            for (int i = 0; i < 8; i++)
            {
                int me = i; Button("road" + i, "A way through the tree", () => lit[me] = !lit[me]).InScene = true; double z = 3.5 - i; pads[i] = Scene.Shape("FFFFFF", 0.9, true); pads[i].Fill(new[] { new V3(3.35, 0.05, z - 0.42), new V3(6.7, 0.05, z - 0.42), new V3(6.7, 0.05, z + 0.42), new V3(3.35, 0.05, z + 0.42) }, V3.Up); pads[i].Tap = "road" + i;
                for (int k = 0; k < 3; k++) { var lamp = lamps[3 * i + k] = Scene.Add("ProbabilityExamLamp", 4.1 + 0.95 * k, 0.06, z); lamp["Lamp"].Colour = Late[i >> 2 - k & 1]; lamp.Tap = "road" + i; }
            }
            for (int i = 0; i < Moving; i++) { taxis[i] = Scene.Add("ProbabilityExamTaxi"); walkers[i] = Scene.Add("ProbabilityLearner"); walkers[i].Scale = 0.8; walkers[i]["Skin"].Colour = Skins[i % 6]; walkers[i]["Shirt"].Colour = new[] { "2563EB", "DB2777", "F8FAFC", "7C3AED" }[i % 4]; }
            for (int k = 0; k < 3; k++) { double at = Columns[1][k] + 1.7; poles[k] = Scene.Add("ProbabilityExamTrafficLight", at, 0, 4.5); poleNames[k] = Scene.Label($"Light {k + 1}", at, 0.1, 5.5); poleNames[k].Pixels = 14.5; }
            for (int i = 0; i < names.Length; i++) { names[i] = Scene.Label("", 0, 0.1, 0); names[i].Pixels = 14.5; } for (int i = 0; i < branch.Length; i++) { branch[i] = Scene.Label("", 0, 0.12, 0); branch[i].Pixels = 14.5; }
            Ask(); Read("Picture", () => picture.Options[picture.Index]);
            Formula = () => formula ?? (picture.Index == 0 ? $"`P(\"rain\") = {Num(rain / 100.0)}`" : picture.Index == 1 ? $"`P(\"tea\") = {Num(any / 1000.0)}`, `x = P(\"tea without rain\")`" : $"`P(\"red\") = {Num(red / 100.0)}` at each light"); Message = Say();
        }
        string Say() => picture.Index == 0 ? "The width of a road is its probability. Follow the taxis: where does a road split, and where do two roads come together? Tap a road to colour it."
            : picture.Index == 1 ? "`x` is the probability that a person buys tea on a morning without rain. The slider is your guess for `x`. What happens to the two roads to the tea?" : "Each way through the three traffic lights ends at its own row of lamps. Tap a row to colour it.";

        // ---- the roads
        int Steps => picture.Index == 2 ? 3 : 2;
        int Routes => 1 << Steps;
        double Wide => picture.Index == 2 ? 4 : 6;
        double[] Across => Columns[picture.Index == 2 ? 1 : 0];
        /// <summary>The probability of each way through the tree, from the top road to the bottom road.</summary>
        double[] Chances()
        {
            double r = rain / 100.0, q = red / 100.0; if (picture.Index == 2) return Enumerable.Range(0, 8).Select(i => Enumerable.Range(0, 3).Aggregate(1.0, (p, k) => p * ((i >> k & 1) == 0 ? q : 1 - q))).ToArray();
            double a = picture.Index == 0 ? lateWet / 100.0 : often * guess.Value, b = picture.Index == 0 ? lateDry / 100.0 : guess.Value; return new[] { r * a, r * (1 - a), (1 - r) * b, (1 - r) * (1 - b) };
        }
        double[] chance = new double[0], from = new double[0]; double[,] top = new double[8, 4];
        /// <summary>Works out where the upper edge of each way is at every column.</summary>
        void Lay()
        {
            chance = Chances(); int n = Routes; from = chance.Select((_, i) => chance.Take(i).Sum()).ToArray(); double w = Wide;
            for (int i = 0; i < n; i++)
            {
                top[i, 0] = w / 2 - from[i] * w;
                if (picture.Index == 2) { for (int s = 1; s < 4; s++) { int size = n >> s, first = i / size * size; double middle = 3.5 - first - (size - 1) / 2.0, all = chance.Skip(first).Take(size).Sum(); top[i, s] = middle + all * w / 2 - (from[i] - from[first]) * w; } continue; }
                top[i, 1] = (i < 2 ? w / 2 + 0.6 : w / 2 - 0.6) - from[i] * w;
                top[i, 2] = i == 0 ? w / 2 + 0.6 : i == 2 ? w / 2 + 0.6 - chance[0] * w : (i == 1 ? w / 2 - 0.6 - (chance[0] + chance[2]) * w : w / 2 - 0.6 - (chance[0] + chance[2] + chance[1]) * w);
            }
        }
        static double Ease(double t) => t * t * (3 - 2 * t);
        /// <summary>The place at the height u (0 to 1) of the first road, on the way i, at t columns from the start.</summary>
        V3 On(int i, double u, double t)
        {
            int s = Math.Min((int)t, Steps - 1); double f = t - s, off = (u - from[i]) * Wide, x0 = Across[s], x1 = Across[s + 1]; double e = Ease(f); return new V3(x0 + (x1 - x0) * f, 0, top[i, s] + (top[i, s + 1] - top[i, s]) * e - off);
        }
        string[] Kinds(int step) => picture.Index == 2 ? Late : step == 0 ? Rain : picture.Index == 0 ? Late : Tea;

        string drawn = "";
        protected override void Pose(double dt)
        {
            bool lights = picture.Index == 2; Fit(Scene, lights ? Box(-7.3, 6.9, 0, 0, -4.1, 5.9) : Box(-7.3, 8.6, 0, 0, -4.6, 4.5), 0, 76, 62, 56, 4); Lay(); time += dt;
            for (int i = 0; i < Moving; i++)
            {
                // Every round, a taxi takes the place of another morning. The steps of 0,618 spread the mornings evenly over the width.
                double way = time * 0.32 + i * (double)Steps / Moving, round = Math.Floor(way / Steps), t = way - round * Steps, u = ((i + 1) * 0.6180339887 + round * 0.7548776662) % 1; int r = 0; while (r < Routes - 1 && u >= from[r] + chance[r]) r++;
                u = from[r] + Math.Max(Math.Min(0.3 / Wide, chance[r] / 2), Math.Min(chance[r] - Math.Min(0.3 / Wide, chance[r] / 2), u - from[r])); var p = picture.Index == 1 ? walkers[i] : taxis[i]; (picture.Index == 1 ? taxis[i] : walkers[i]).Visible = false; p.Visible = true;
                var at = On(r, u, t); var step = On(r, u, Math.Min(Steps, t + 0.02)) - On(r, u, Math.Max(0, t - 0.02)); p.At = at + V3.Up * 0.1; p.Turn = new V3(0, Math.Atan2(-step.X, -step.Z) * 180 / Math.PI, 0);
            }
            string key = $"{picture.Index} {guess.Value} {string.Concat(lit)} {tree.Closed} {onTime.Closed} {cups.Closed}"; if (key == drawn) return; drawn = key; int road = 0;
            for (int s = 0; s < Steps; s++)
            {
                int size = Routes >> s + 1; for (int g = 0; g < Routes / size; g++, road++)
                {
                    int a = g * size, b = a + size - 1; double u0 = from[a], u1 = from[b] + chance[b], y = 0.03 + 0.004 * road; var at = new List<V3>(); var tri = new List<int>();
                    for (int k = 0; k <= 20; k++) { double t = s + k / 20.0 * 0.99999; var p = On(a, u0, t); at.Add(new V3(p.X, y, p.Z)); at.Add(new V3(p.X, y, p.Z - (u1 - u0) * Wide)); if (k > 0) { int n = 2 * k; tri.AddRange(new[] { n - 2, n, n + 1, n - 2, n + 1, n - 1 }); } }
                    roads[road].Set(at, tri); roads[road].Visible = u1 - u0 > 1e-6; bool all = Enumerable.Range(a, size).All(i => lit[i]); roads[road].Colour = all && size == 1 ? Lit : Kinds(s)[g % 2]; roads[road].Tap = size == 1 ? "road" + a : "";
                }
            }
            for (; road < roads.Length; road++) { roads[road].Visible = false; roads[road].Tap = ""; }
            for (int i = 0; i < 8; i++) { pads[i].Visible = lights; pads[i].Colour = lit[i] ? Lit : "F1F5F9"; } foreach (var lamp in lamps) lamp.Visible = lights; foreach (var p in poles) p.Visible = lights; foreach (var p in poleNames) p.Visible = lights;

            // The bars stand where a road splits, and where two roads come together.
            double Sum(params int[] of) => of.Sum(i => chance[i]) * Wide; var c = Columns[0];
            var bar = new[] { (c[0], top[0, 0], Wide), (c[1], top[0, 1], Sum(0, 1)), (c[1], top[2, 1], Sum(2, 3)), (c[2], top[0, 2], Sum(0, 2)), (c[2], top[1, 2], Sum(1, 3)) };
            for (int i = 0; i < 5; i++) { bars[i].Visible = names[i].Visible = !lights; var (x, z, w) = bar[i]; if (!lights) bars[i].Fill(new[] { new V3(x - 0.09, 0.09, z - w), new V3(x + 0.09, 0.09, z - w), new V3(x + 0.09, 0.09, z), new V3(x - 0.09, 0.09, z) }, V3.Up); }
            bool taxi = picture.Index == 0, sums = taxi ? onTime.Closed : cups.Closed; string With(string name, double p) => sums ? $"{name}: {Num(Math.Round(p, 4))}" : name; double first = lights ? 0 : chance[0] + chance[2];
            string[] text = { "All mornings", "Rain", "No rain", With(taxi ? "Late" : "Tea", first), With(taxi ? "On time" : "Juice", 1 - first) };
            for (int i = 0; i < 5; i++) { var (x, z, w) = bar[i]; names[i].Text = text[i]; names[i].At = i == 0 ? new V3(x + 0.4, 0.1, z + 0.6) : i == 1 ? new V3(x, 0.1, z + 0.55) : i == 2 ? new V3(x, 0.1, z - w - 0.55) : new V3(x + (sums ? 1.5 : 1.3), 0.1, i == 3 ? Math.Max(z - w / 2, 3.1) : z - w / 2); names[i].Colour = i < 1 ? "0F172A" : i < 3 ? new[] { "1D4ED8", "B45309" }[i - 1] : taxi ? new[] { "B91C1C", "15803D" }[i - 3] : new[] { "854D0E", "0E7490" }[i - 3]; }
            for (int i = 0; i < 6; i++)
            {
                branch[i].Visible = !lights || i < 2; if (!branch[i].Visible) continue; int a = lights ? 4 * i : i < 2 ? 2 * i : i - 2, n = lights ? 4 : i < 2 ? 2 : 1; double w = Enumerable.Range(a, n).Sum(k => chance[k]) * Wide; var p = On(a, from[a], lights ? 0.6 : i < 2 ? 0.55 : 1.24); double z = p.Z - w / 2;
                // The two roads after rain are narrow, so their numbers stand a little apart.
                if (!lights && (i == 2 || i == 3)) { var q = On(0, from[0], 1.24); double mid = q.Z - chance[0] * Wide; z = i == 2 ? Math.Max(z, mid + 0.55) : Math.Min(z, mid - 0.55); }
                branch[i].At = new V3(p.X, 0.12, z); double r = rain / 100.0, v = taxi ? new[] { r, 1 - r, lateWet / 100.0, 1 - lateWet / 100.0, lateDry / 100.0, 1 - lateDry / 100.0 }[i] : i < 2 ? (i == 0 ? r : 1 - r) : new[] { often * guess.Value, 1 - often * guess.Value, guess.Value, 1 - guess.Value }[i - 2];
                branch[i].Text = lights ? Num(i == 0 ? red / 100.0 : 1 - red / 100.0) : (taxi ? tree.Closed : i < 2 ? tree.Closed : cups.Closed) ? Num(Math.Round(v, 4)) : "?";
            }
        }

        void Clear() { for (int i = 0; i < 8; i++) lit[i] = false; formula = null; }
        Action Look(int which, string say, Func<int, bool> shade = null, string form = null, bool right = false) => () => { picture.Index = which; Clear(); for (int i = 0; i < 8; i++) lit[i] = shade != null && shade(i); formula = form; if (right) guess.Value = dryTea / 100.0; Message = say; };

        // ---- the questions
        void Ask()
        {
            string D(double p) => Num(Math.Round(p, 6), 6); double r = rain / 100.0, a = lateWet / 100.0, b = lateDry / 100.0, late = r * a + (1 - r) * b, on = 1 - late;
            Gap Pair(string help, params (double p, double q)[] all) => new Gap(all.Concat(new[] { (all[0].q, all[0].p), (all[0].p, all[0].p), (all[0].q, all[0].q) }).Select(o => $"`{D(o.Item1)}` and `{D(o.Item2)}`").Distinct().Take(4).ToArray()) { Help = help };
            Questions.Add(tree = new Question
            {
                Number = "1.1", Concept = "A tree diagram from percentages", Marks = 3, Level = 2, Ask = "Draw a tree diagram for the taxi on paper. Then choose the probabilities on its branches.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Branches", "Probabilities" }, Rows = new[] { "Rain, and no rain | [0]", "After rain: late, and on time | [1]", "After no rain: late, and on time | [2]" },
                    All = new[] { Pair("The two branches at a fork add up to 1.", (r, 1 - r), (r, r), (a, 1 - a), (r, a)), Pair("Use only the mornings with rain. The two branches at a fork add up to 1.", (a, 1 - a), (a, b), (r * a, r * (1 - a)), (b, 1 - b)), Pair("Use only the mornings without rain. The two branches at a fork add up to 1.", (b, 1 - b), (1 - a, 1 - b), ((1 - r) * b, (1 - r) * (1 - b)), (a, 1 - a)) }
                },
                Why = $"`{rain}% = {D(r)}`, and `1 - {D(r)} = {D(1 - r)}`. The other branches start after the weather is known: `{lateWet}%` late with rain, and `{lateDry}%` late without rain.",
                Show = Look(0, "A question mark stands on each branch. At each bar, the road splits into two parts. What do the two parts add up to?"), Prove = Look(0, "Each road has its probability now. At each bar, the two numbers add up to 1.")
            });
            Questions.Add(onTime = new Question
            {
                Number = "1.2", Concept = "P(not) over two routes of a tree", Marks = 3, Level = 2, Ask = "Calculate the probability that the taxi is NOT late on a morning.", Reply = Reply.Exact(D(on), rounded: 2),
                Slips =
                {
                    new Slip { Code = "late-for-not-late", Typed = () => D(late), Help = "That is the probability that the taxi is late." }, new Slip { Code = "one-route", Typed = () => D((1 - r) * (1 - b)), Help = "The taxi can also be on time when it rains." },
                    new Slip { Code = "added-branches", Typed = () => D(2 - a - b), Help = "Multiply along each route first, and then add the two routes." }, new Slip { Code = "average", Typed = () => D((2 - a - b) / 2), Help = "Mornings with rain and without rain are not equally likely." }
                },
                Working = () => new[] { $"Rain, and not late: `{D(r)} * {D(1 - a)} = {D(r * (1 - a))}`", $"No rain, and not late: `{D(1 - r)} * {D(1 - b)} = {D((1 - r) * (1 - b))}`", $"`P(\"not late\") = {D(r * (1 - a))} + {D((1 - r) * (1 - b))} = {D(on)}`" },
                Show = Look(0, "Which roads end at \"On time\"? Tap them. How do you get the probability of one whole route?"), Prove = Look(0, "Two routes end at \"On time\". Multiply along each route, and add the two routes.", i => i % 2 == 1, $"`{D(r * (1 - a))} + {D((1 - r) * (1 - b))} = {D(on)}`")
            });

            double x = dryTea / 100.0, p = any / 1000.0, all = r * often + 1 - r; int sold = people * dryTea / 100;
            Questions.Add(cups = new Question
            {
                Number = "1.3", Concept = "An unknown x on the branches", Marks = 4, Level = 3, Unit = "cups", Uses = new[] { "picture", "x" }, Ask = "How many cups of tea does the stall expect to sell on a morning WITHOUT rain?", Reply = Reply.Exact($"{sold}"),
                Slips =
                {
                    new Slip { Code = "with-rain", Typed = () => $"{sold * often}", Help = "That is the number for a morning with rain." }, new Slip { Code = "any-morning", Typed = () => D(people * p), Help = $"`{D(p)}` is the probability for any morning. Use `x` for a morning without rain." },
                    new Slip { Code = "weather-forgotten", Typed = () => D(Math.Round(people * p / (often + 1), 6)), Help = "The tree has branches for the weather too. Multiply along each route." }, new Slip { Code = "probability-for-number", Typed = () => D(x), Help = $"That is the probability. There are {people} people." }
                },
                Working = () => new[] { $"Let `P(\"tea without rain\") = x`. Then `P(\"tea with rain\") = {often}x`", $"`{D(r)} * {often}x + {D(1 - r)} * x = {D(p)}`", $"`{D(all)}x = {D(p)}`, so `x = {D(x)}`", $"`{D(x)} * {people} = {sold}` cups" },
                Show = Look(1, "Two routes end at \"Tea\". Write the probabilities on the branches with `x`. What must the two routes add up to?", i => i % 2 == 0), Prove = Look(1, $"With `x = {D(x)}`, the two roads to the tea are {D(p)} of all the width.", i => i % 2 == 0, $"`{D(r)} * {D(often * x)} + {D(1 - r)} * {D(x)} = {D(p)}`", true)
            });

            double q = red / 100.0, exact = 3 * q * q * (1 - q), three = q * q * q;
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Three independent events together", Marks = 2, Level = 1, Ask = "Calculate the probability that the taxi must stop for a red light at ALL three traffic lights.", Reply = Reply.Exact(D(three)),
                Slips = { new Slip { Code = "added", Typed = () => D(3 * q), Help = "Add probabilities for one event OR another. Here the taxi stops at the first AND the second AND the third light." }, new Slip { Code = "one-light", Typed = () => D(q), Help = "That is one red light. The taxi must stop at all three." } },
                Working = () => new[] { $"The traffic lights work independently, so multiply: `({D(q)})^3 = {D(three)}`" },
                Show = Look(2, "Tap the row where all three lamps are red. How do you get the probability of that one row?"), Prove = Look(2, "One of the eight ways has three red lights. Multiply along it.", i => i == 0, $"`{D(q)} * {D(q)} * {D(q)} = {D(three)}`")
            });
            Questions.Add(reds = new Question
            {
                Number = "1.5", Concept = "At least two out of three", Marks = 3, Level = 3, Ask = "Calculate the probability that the taxi must stop for a red light at TWO OR MORE of the three traffic lights.", Reply = Reply.Exact(D(exact + three), rounded: 2),
                Slips =
                {
                    new Slip { Code = "exactly-two", Typed = () => D(exact), Help = "\"Two or more\" means two or three." }, new Slip { Code = "one-order-only", Typed = () => D(q * q * (1 - q) + three), Help = "The green light can be the first, the second or the third one." },
                    new Slip { Code = "only-three", Typed = () => D(three), Help = "That is a red light at all three." }
                },
                Working = () => new[] { $"Three red lights: `({D(q)})^3 = {D(three)}`", $"Two red lights, in 3 orders: `3 * ({D(q)})^2 * {D(1 - q)} = {D(exact)}`", $"`P = {D(three)} + {D(exact)} = {D(exact + three)}`" },
                Show = Look(2, "Tap every row with two or three red lamps. How do you get the probability of one row?"), Prove = Look(2, "Four of the eight ways have two or three red lights. They don't have the same probability.", i => Bits(i) <= 1, $"`{D(three)} + 3 * {D(q * q * (1 - q))} = {D(exact + three)}`")
            });

            int money = price * tickets, give = money * (100 - keep) / 100; double both = r * a;
            Questions.Add(winners = new Question
            {
                Number = "1.6.1", Concept = "Expected number from a probability", Marks = 3, Level = 3, Unit = "tickets", Ask = $"How many of the {tickets} rain tickets does Nosipho expect to pay out?", Reply = Reply.Exact($"{paid}"),
                Slips = { new Slip { Code = "rain-only", Typed = () => D(tickets * r), Help = "It must rain AND the taxi must be late." }, new Slip { Code = "weather-forgotten", Typed = () => D(tickets * a), Help = $"{lateWet}% is only for the mornings with rain." }, new Slip { Code = "all-late", Typed = () => D(tickets * late), Help = "A ticket does not pay out if the taxi is late on a morning without rain." } },
                Working = () => new[] { $"`P(\"rain and late\") = {D(r)} * {D(a)}`", $"`= {D(both)}`", $"`{D(both)} * {tickets} = {paid}` tickets" },
                Show = Look(0, "On which route does a rain ticket pay out? Tap the end of this route."), Prove = Look(0, $"Only the yellow route pays out. It is {D(both)} of all the width.", i => i == 0, $"`{D(both)} * {tickets} = {paid}`")
            });
            Questions.Add(payout = new Question
            {
                Number = "1.6.2", Concept = "Pay-out for a planned profit", Marks = 3, Level = 4, Ask = $"What is the largest amount that each of these tickets can pay out, if Nosipho wants to keep {keep}% of the ticket money?", Reply = Reply.Money(back / 100.0),
                Slips = { new Slip { Code = "profit-forgotten", Typed = () => Fixed((double)money / paid, 2), Help = $"Nosipho wants to keep {keep}% of the money." }, new Slip { Code = "profit-paid-out", Typed = () => Fixed((double)(money - give) / paid, 2), Help = "You shared out the money that Nosipho wants to keep." }, new Slip { Code = "all-tickets", Typed = () => Fixed((double)give / tickets, 2), Help = "Not every ticket pays out." } },
                Follow = () => winners.Missed && winners.TypedValue is double w && w > 0 && w <= tickets ? Reply.Money(give / w) : null,
                Working = () => new[] { $"Ticket money: `{tickets} * {Rand(price)} = {Rand(money)}`", $"Money to pay out: `{D((100 - keep) / 100.0)} * {Rand(money)} = {Rand(give)}`", $"For each ticket: `{Rand(give)} / {paid} = {Rand(back / 100.0)}`" },
                Show = Look(0, "All the passengers pay for a ticket, but only the tickets on the yellow route pay out. How much money is there to share?", i => i == 0), Prove = Look(0, $"{paid} tickets share {Rand(give)}.", i => i == 0, $"`{paid} * {Rand(back / 100.0)} = {Rand(give)}`")
            });
        }
        static int Bits(int i) => (i & 1) + (i >> 1 & 1) + (i >> 2 & 1);
    }
}
