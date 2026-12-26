using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A warning about pyramid schemes. Everybody in a village stands on the school field, and every figure is one person. The people of
    /// a round stand in a ring, and each ring needs k times as many people as the ring inside it. Green people were paid, and red
    /// people lost their money. After a few rounds the next ring needs more people than there are.
    /// </summary>
    public class PyramidScheme : MathsActivity
    {
        const string Green = "15803D", Red = "DC2626", Grey = "E2E8F0", Slate = "334155", InkK = "FBBF24", InkN = "7DB4FF"; const double Wide = 7.2, Rise = 0.36, Country = 63e6; const int Tiers = 13;

        // ---- what stands on the field now: a scheme in which each person brings k others, after some full rounds, among so many people
        int k = 4, rounds; double people, per = 1; bool broken, free, hide, stacks; double clock = 9, view = Wide, need;
        int village, pay, prize; readonly HashSet<int> tried = new HashSet<int>(); string newest = "", older = "", top = "", ask = "";
        Shape[] floor, won, lost; Shape waiting, starter, edge; Sign tagNew, tagOld, tagRest, tagTop, tagLeft, tagRight; LabSlider bring, guess; FinanceStacks[] own, more; string drawn = "";
        readonly Dictionary<Shape, (int from, int to, double all)> crowds = new Dictionary<Shape, (int, int, double)>();
        double bankNow, advertNow, start; string bankText = "", advertText = "", time = "";

        public override string Id => "pyramid-scheme";
        public override string Title => "The scheme that runs out of people";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use geometric sequences to show why a pyramid scheme must break, and why most of its members lose their money. These schemes are against the law in South Africa.";
        public override string[] Method => new[]
        {
            $"Everybody in Zanele's village stands on the school field. Every figure is one person. An advert says: \"Golden Pumpkin Club! Pay {R(pay)}, bring {k} people, and get {R(prize)}!\" The money for the {R(prize)} can only come from the people who join next.",
            "How many rounds will it take before there are not enough people? Set your guess.",
            "Press Next round, and watch the rings. Green people were paid. Red people paid, and got nothing back.",
            "When the scheme breaks, record the result. Then choose another number of people that each member must bring.",
            "Do this for three different numbers. Is there a number with which most people don't lose?"
        };
        public override string Model => "Here every member finds all the people, and everybody in the village joins. In real life, people refuse, so a scheme breaks much earlier. The person who starts a scheme often takes the money and disappears. To start or promote a pyramid scheme, or to join one when you know what it is, is against the law (Consumer Protection Act, section 43).";
        public override string[] DataSheet => new[] { "`T_n = ar^(n-1)`", "`S_n = (a(r^n - 1))/(r - 1)`", "`A = P(1 + i)^n`", "`1 + i_(\"eff\") = (1 + i_(\"nom\")/m)^m`" };

        /// <summary>The new people of round n: k, k^2, k^3 and so on.</summary>
        static double New(int k, int n) => Math.Pow(k, n);
        /// <summary>Everybody who joined in rounds 1 to n.</summary>
        static double Sum(int k, int n) => k * (Math.Pow(k, n) - 1) / (k - 1);
        static int LastFull(int k, double people) { int n = 0; while (Sum(k, n + 1) <= people) n++; return n; }
        double Left => people - Sum(k, rounds);
        /// <summary>Members of the last full round who still find all their people when the scheme breaks.</summary>
        double Lucky => Math.Floor(Left / k + 1e-9);
        bool Settled => clock >= 1.1;
        double Losers => rounds == 0 && !broken ? 0 : broken ? Left + New(k, rounds) - Lucky : New(k, rounds);

        protected override void Build()
        {
            Scene.Room = "ProbabilityField";
            Shape[] Many() => Enumerable.Range(0, Tiers + 1).Select(_ => { var s = Scene.Shape(Green); s.Visible = false; return s; }).ToArray();
            floor = Many(); won = Many(); lost = Many(); foreach (var s in floor) Disc(s); foreach (var s in lost) s.Colour = Red;
            waiting = Scene.Shape(Grey); starter = Scene.Shape("0F172A"); edge = Scene.Shape(Red, 1, true); edge.Visible = false;
            own = new[] { new FinanceStacks(Scene, "2563EB"), new FinanceStacks(Scene, "2563EB") }; more = new[] { new FinanceStacks(Scene, Green), new FinanceStacks(Scene, "F59E0B") };
            Sign Tag(string colour) { var t = Scene.Label("", 0, 0, 0, 0.2, colour); t.Pixels = 14; return t; }
            tagRest = Tag(Slate); tagOld = Tag(Green); tagNew = Tag("B91C1C"); tagTop = Tag("0F172A"); tagLeft = Tag("0F172A"); tagRight = Tag("0F172A");

            do village = 10 * Random.Next(90, 136); while (Enumerable.Range(2, 4).Any(q => village - Sum(q, LastFull(q, village)) < 25));
            pay = 100 * Random.Next(2, 7); prize = pay * 9 / 5; k = 4;
            bring = Slider("bring", "Each member must bring", 2, 5, 1, k, "people", () => { if (!free && rounds == 0 && !broken) { k = (int)bring.Value; Say(); } }); bring.Visible = () => !free && rounds == 0 && !broken;
            guess = Slider("guess", "My guess: the scheme breaks in round", 2, 20, 1, 12); guess.Visible = () => !free && rounds == 0 && !broken;
            var next = Button("next", "Next round", Next, true); next.Visible = () => !free && !broken; next.Enabled = () => Settled;
            Button("again", "Try another number", () => { rounds = 0; broken = false; clock = 9; int other = Enumerable.Range(2, 4).FirstOrDefault(q => !tried.Contains(q)); if (other > 0) bring.Set(other); k = (int)bring.Value; Say(); }, true).Visible = () => !free && broken && tried.Contains(k);
            Button("back", "Back to the village", Home, true).Visible = () => free;
            Read("", () => stacks ? (hide ? "?" : bankText) : hide ? "?" : rounds == 0 ? "0" : Num(broken ? Left : New(k, rounds), 0));
            Read("", () => stacks ? (hide ? "?" : advertText) : hide ? "?" : Num(broken ? 0 : Left, 0));
            Read("", () => stacks ? (hide ? "?" : time) : hide || !Settled ? "?" : Num(Losers, 0));
            Formula = Line;
            Table.Columns = new[] { new Column("Each member brings", "people", 0), new Column("Breaks in round", "", 0), new Column("People who lose", "", 0), new Column("Part who lose", "%", 1) };
            Home(); Ask();
        }

        string Line()
        {
            if (stacks) return "`A = P(1 + i)^n`"; if (hide || rounds == 0) return "`T_n = ar^(n-1)` | `S_n = (a(r^n - 1))/(r - 1)`";
            string a = Ink(InkK, k.ToString()), n = Ink(InkN, (broken ? rounds + 1 : rounds).ToString());
            return broken ? $"`T_{rounds + 1} = {a}^{n} = {Num(New(k, rounds + 1), 0)}`" : $"`T_{rounds} = {a}^{n} = {Num(New(k, rounds), 0)}` | `S_{rounds} = ({a}({a}^{n} - 1))/({a} - 1) = {Num(Sum(k, rounds), 0)}`";
        }

        void Home() { bool same = !free && people == village; free = hide = stacks = false; people = village; per = 1; k = (int)bring.Value; if (!same) { rounds = 0; broken = false; } clock = 9; newest = older = top = ""; Say(); }

        void Next()
        {
            if (New(k, rounds + 1) <= Left) rounds++; else broken = true;
            clock = 0; Say();
        }

        void Say()
        {
            if (free) return;
            if (rounds == 0 && !broken) { Message = $"Zanele's village has {Num(village, 0)} people. Each member pays {R(pay)}, and must bring {k} others to get {R(prize)}. In which round will there be too few people? Set your guess, and press Next round."; return; }
            if (!broken)
            {
                Message = rounds == 1 ? $"Round 1. The person who starts the scheme finds {k} people. Each one pays {R(pay)}." : $"Round {rounds}. {Num(New(k, rounds - 1), 0)} people each bring {k} others. The {Num(New(k, rounds), 0)} new people pay for the {R(prize)} of the round before.";
                return;
            }
            int end = rounds + 1, g = (int)guess.Value; string mine = g == end ? "Your guess was right." : g > end ? $"You guessed round {g}. It broke earlier." : $"You guessed round {g}.";
            Message = tried.Contains(k) ? (tried.Count < 3 ? "Recorded. Try another number." : "Compare the last column of your table. Each person who is paid needs the money of all the people that they brought, so most people always lose.")
                : $"Round {end} needs {Num(New(k, end), 0)} new people, but only {Num(Left, 0)} are left. The scheme breaks, and all the red people lose {R(pay)}. {mine} Record it.";
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the village first."; return null; }
            if (!broken) { Message = "Press Next round until the scheme breaks. Then record it."; return null; }
            if (tried.Contains(k)) { Message = $"You recorded {k} people already. Try another number."; return null; }
            tried.Add(k); Say(); return new Cell[] { k, rounds + 1, Losers, 100 * Losers / people };
        }

        // ---- the scene
        /// <summary>Everybody stands in a spiral, the first members in the middle. All figures get the same room.</summary>
        int Figures(double number) => (int)Math.Round(number / per, MidpointRounding.AwayFromZero);
        double Radius(double number) => Wide * Math.Sqrt((number / per + 1.5) / (people / per + 2));
        double Size => Math.Min(0.8, Wide * Math.Sqrt(Math.PI / (people / per + 2)));
        V3 Spot(int i) { double r = Wide * Math.Sqrt((i + 2) / (people / per + 2)), a = i * 2.399963; return new V3(r * Math.Cos(a), 0, r * Math.Sin(a)); }

        static readonly V3[] Person = Enumerable.Range(0, 5).Select(j => Round(0.33, j * 2 * Math.PI / 5, 0)).Append(new V3(0, 1, 0)).Concat(Enumerable.Range(0, 4).Select(j => Round(0.2, j * Math.PI / 2 + 0.4, 1.12))).Append(new V3(0, 1.32, 0)).Append(new V3(0, 0.92, 0)).ToArray();
        static readonly int[] Faces = Enumerable.Range(0, 5).SelectMany(j => new[] { j, 5, (j + 1) % 5 }).Concat(Enumerable.Range(0, 4).SelectMany(j => { int u = 6 + j, v = 6 + (j + 1) % 4; return new[] { u, 10, v, v, 11, u }; })).ToArray();
        static V3 Round(double r, double a, double y) => new V3(r * Math.Cos(a), y, r * Math.Sin(a));

        /// <summary>Simple people in one surface: a body like a cone, and a head.</summary>
        void Crowd(Shape shape, int from, int to, double size, bool middle = false)
        {
            shape.Visible = to > from; var key = (from, to, people / per); if (!shape.Visible || crowds.TryGetValue(shape, out var old) && old == key) return; crowds[shape] = key;   // the same people as before
            var at = new V3[(to - from) * Person.Length]; var tri = new int[(to - from) * Faces.Length]; int n = 0, m = 0; var body = Person.Select(v => v * size).ToArray();
            for (int i = from; i < to; i++) { var p = middle ? V3.Zero : Spot(i); int first = n; foreach (var v in body) at[n++] = p + v; foreach (int f in Faces) tri[m++] = first + f; }
            shape.Set(at, tri);
        }

        /// <summary>A round step with radius 1 and height 1. Scale gives it its size.</summary>
        static void Disc(Shape shape)
        {
            const int sides = 56; var at = new List<V3>(); var tri = new List<int>(); V3 P(int s, double y) { double a = 2 * Math.PI * s / sides; return new V3(Math.Cos(a), y, Math.Sin(a)); }
            for (int s = 0; s < sides; s++) at.Add(P(s, 1)); for (int s = 1; s + 1 < sides; s++) tri.AddRange(new[] { 0, s + 1, s });
            for (int s = 0; s < sides; s++) { at.Add(P(s, 0)); at.Add(P(s, 1)); } for (int s = 0; s < sides; s++) { int u = sides + 2 * s, v = sides + 2 * ((s + 1) % sides); tri.AddRange(new[] { u, u + 1, v, v, u + 1, v + 1 }); }
            shape.Set(at, tri);
        }

        void Draw()
        {
            int all = Figures(people), last = broken ? rounds + 1 : rounds, start = Math.Min(all, Figures(Sum(k, rounds))); double size = Size;
            for (int t = 1; t <= Tiers; t++)
            {
                int from = Math.Min(all, Figures(Sum(k, t - 1))), to = t == rounds + 1 && broken ? all : Math.Min(all, Figures(Sum(k, t))); bool here = t <= last && to > from; floor[t].Visible = here;
                if (!here) { won[t].Visible = lost[t].Visible = false; continue; }
                int paid = t > rounds || t == rounds && !broken ? from : t == rounds ? Math.Min(to, from + Figures(Lucky)) : to; if (t == last - 1 && !Settled) paid = from;
                Crowd(won[t], from, paid, size); Crowd(lost[t], paid, to, size);
                double r = t == rounds + 1 ? Radius(people) : Radius(Sum(k, t)); floor[t].Scale = new V3(r, Math.Max(0.05, floor[t].Scale.Y > 5 ? 0.05 : floor[t].Scale.Y), r); floor[t].Colour = paid * 2 > from + to ? "BBF7D0" : "FECACA";
            }
            Crowd(waiting, broken ? all : start, all, size); Crowd(starter, 0, 1, Math.Max(0.55, 1.35 * size), true);
            need = broken ? Wide * Math.Sqrt((Sum(k, rounds + 1) / per + 1.5) / (people / per + 2)) : 0; edge.Visible = broken;
            if (broken) edge.Strips(Enumerable.Range(0, 60).Select(s => { V3 P(double a) => new V3(need * Math.Cos(a), 0.05, need * Math.Sin(a)); double u = s * Math.PI / 30; return (P(u), P(u + 0.062)); }), 0.16, V3.Up);
        }

        protected override void Tick(double dt)
        {
            clock += dt; Scene.Dots.Clear(); double w = Scene.ScreenWide, h = Scene.ScreenHigh; bool phone = w < 500;
            Readings[0].Name = stacks ? "At the bank" : broken ? $"New in round {rounds + 1}" : rounds == 0 ? "New people" : $"New in round {rounds}"; Readings[1].Name = stacks ? "The advert" : "Not in it yet"; Readings[2].Name = stacks ? "Time" : "Got nothing back";
            foreach (var t in new[] { tagLeft, tagRight }) t.Visible = stacks; foreach (var s in own.Concat(more)) s.Clear();
            if (stacks) { Money(w, h); foreach (var s in own.Concat(more)) s.Draw(); return; }
            foreach (var s in own.Concat(more)) s.Draw(false);

            string state = $"{k} {rounds} {people} {per} {broken} {Settled}"; if (state != drawn) { drawn = state; Draw(); }
            int last = broken ? rounds + 1 : rounds; double high = 0.05;
            for (int t = 1; t <= Tiers; t++)
            {
                // A new ring starts on the ground, and lifts all the rings that joined before it.
                double goal = 0.05 + Rise * Math.Max(0, last - t), now = floor[t].Scale.Y; if (t >= last) now = goal; else now = dt > 0 ? Ease(now, goal, 5, dt) : goal; if (Math.Abs(now - goal) < 0.002) now = goal;
                floor[t].Scale = new V3(floor[t].Scale.X, now, floor[t].Scale.Z); won[t].At = lost[t].At = new V3(0, now, 0); if (t <= last && floor[t].Visible) high = Math.Max(high, now);
            }
            starter.At = new V3(0, high, 0); double Step(int t) => t < 1 ? high : floor[t].Scale.Y;

            // The money of the new members goes to the ring inside.
            if (!free && clock < 1.05 && last >= 1)
            {
                int from = (int)Sum(k, last - 1), to = broken ? (int)people : (int)Sum(k, last), before = last > 1 ? (int)Sum(k, last - 2) : 0, skip = 1 + (to - from) / 220;
                for (int i = from; i < to; i += skip)
                {
                    int host = before + (i - from) / k; if (broken && (i - from) / k >= Lucky) break; V3 a = Spot(i) + new V3(0, 0.5, 0), b = last == 1 ? new V3(0, high + 0.6, 0) : Spot(host) + new V3(0, Step(last - 1) + 0.5, 0);
                    double p = Math.Min(1, Math.Max(0, (clock - 0.1 - 0.15 * ((i * 7) % 10) / 10) / 0.75)); if (p <= 0 || p >= 1) continue;
                    Scene.Dots.Add(new Dot { At = V3.Lerp(a, b, p) + V3.Up * (2.2 * p * (1 - p)), Size = 0.13, Alpha = 1, Colour = "FBBF24", Bright = true });
                }
            }

            double seen = broken && Settled ? Math.Max(Wide, need) : Wide; view = dt > 0 ? Ease(view, seen, 2.5, dt) : seen; const double pitch = 40;
            double lean = Math.Sin(pitch * Math.PI / 180), unit = Math.Max(2.24 * view / Math.Max(60, w - 12), (2 * view * lean + 1.2) / Math.Max(60, h - (phone ? 142 : 170))); Scene.Look(0, 0.4 - (phone ? 2 : 34) * unit, 0, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, pitch);

            foreach (var t in new[] { tagNew, tagOld, tagRest, tagTop }) t.Pixels = phone ? 13 : 14;
            void Put(Sign tag, string text, double z, double y) { tag.Text = text; tag.Visible = text != ""; tag.At = new V3(0, y, z); }
            double up = Size * 1.3; double Mid(int t) => -(Radius(Sum(k, t - 1)) + (t == rounds + 1 ? Radius(people) : Radius(Sum(k, t)))) / 2; double ring = last == 0 ? 0 : broken ? Radius(people) : Radius(Sum(k, last)); bool small = ring < 95 * unit;   // the names of a small ring stand in front of it
            string fresh = last == 0 ? "" : newest != "" ? newest : broken ? $"Round {last}: {Num(Left, 0)} people" : $"Round {last}: {Num(New(k, last), 0)} people";
            Put(tagNew, free && broken && newest == "" ? "" : fresh, last == 0 ? 0 : small ? -ring - 18 * unit / lean : Mid(last), 0.05 + up);
            Put(tagOld, last < 2 || small || hide && older == "" || !Settled || newest == "" && broken && free ? "" : older != "" ? older : broken && !free ? "" : last == 2 ? "Round 1: paid" : $"Rounds 1 to {last - 1}: paid", last < 2 ? 0 : Math.Min(Mid(last - 1), Mid(last) + 26 * unit / lean), Rise + up);
            Put(tagRest, broken ? $"Round {last} needs {Num(New(k, last), 0)} people" : ask != "" && free ? ask : Left < 0.5 || free ? "" : last == 0 ? $"{Num(Left, 0)} people" : $"{Num(Left, 0)} people left", broken ? -need : Wide * 0.96, broken ? 0.3 : up + 0.3); tagRest.Colour = broken ? "B91C1C" : Slate; if (broken && !Settled) tagRest.Visible = false;
            Put(tagTop, top != "" ? top : last == 0 && !free ? "The starter" : "", 0, high + Math.Max(0.55, 1.35 * Size) * 1.4 + 14 * unit);
        }

        /// <summary>Two stacks of coins: what a bank pays, and what the advert promises.</summary>
        void Money(double w, double h)
        {
            foreach (var s in floor.Concat(won).Concat(lost)) s.Visible = false; waiting.Visible = starter.Visible = edge.Visible = false; foreach (var t in new[] { tagNew, tagOld, tagRest, tagTop }) t.Visible = false; drawn = "";
            double tall = 4.2 / Math.Max(bankNow, advertNow), unit = Math.Max(8.6 / Math.Max(60, w - 16), 7.4 / Math.Max(60, h - 120)); Scene.Look(0, 2.3, 0, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, 10); view = Wide;
            for (int s = 0; s < 2; s++)
            {
                double x = s == 0 ? -2.1 : 2.1, end = hide && !(s == 1 && advertText != "") ? start : s == 0 ? bankNow : advertNow; own[s].Coins(x, 0, 0.9, 0, start * tall, 0.16); more[s].Coins(x, 0, 0.9, start * tall, end * tall, 0.16);
                var t = s == 0 ? tagLeft : tagRight; t.Pixels = w < 500 ? 13 : 15; t.Text = (s == 0 ? "Bank: " : "Advert: ") + (hide && !(s == 1 && advertText != "") ? $"{R(start)} + ?" : s == 0 ? bankText : advertText); t.At = new V3(x, end * tall + 0.5, 0);
            }
        }

        // ---- the questions
        Action Field(int by, int n, string say, string last = "", string before = "", string above = "", bool hidden = false, double among = 0, bool breaks = false, string rest = "") => () =>
        {
            free = true; stacks = false; hide = hidden; k = by; rounds = n; broken = breaks; people = among > 0 ? among : Sum(by, n); per = Math.Max(1, people / 1250); clock = 9; newest = last; older = before; top = above; ask = rest; Message = say;
        };
        Action Coins(double from, double bank, double advert, string bankSays, string advertSays, string when, string say, bool hidden) => () =>
        { free = stacks = true; hide = hidden; start = from; bankNow = bank; advertNow = advert; bankText = bankSays; advertText = advertSays; time = when; Message = say; };

        void Ask()
        {
            string Whole(double v) => v.ToString("0", System.Globalization.CultureInfo.InvariantCulture); T Any<T>(params T[] list) => list[Random.Next(list.Length)];
            const string rule = "The person who starts it brings {0} people in round 1. Then each new member must bring {0} others in the next round.";

            int k1 = Random.Next(6, 10), n1 = k1 < 8 ? Random.Next(4, 6) : 4; double t1 = New(k1, n1);
            Questions.Add(new Question
            {
                Concept = "New people in a round", Marks = 2, Level = 2, Ask = $"In the Lucky Kettle Circle, each member must bring {k1} people. " + string.Format(rule, k1) + $" How many new people must join in round {n1}?",
                Reply = Reply.Exact(Whole(t1)),
                Slips = { new Slip { Code = "added-not-multiplied", Typed = () => Whole(k1 * n1), Help = $"That adds {k1} people in each round. But every new member brings {k1} people." }, new Slip { Code = "one-round-less", Typed = () => Whole(New(k1, n1 - 1)), Help = $"That is round {n1 - 1}. Round 1 already has {k1} people." }, new Slip { Code = "sum-not-term", Typed = () => Whole(Sum(k1, n1)), Help = "That is everybody who joined so far. The question asks for the new people of one round." } },
                Working = () => new[] { $"The rounds are a geometric sequence with `a = {k1}` and `r = {k1}`.", $"`T_{n1} = {k1} * {k1}^{n1 - 1} = {Num(t1, 0)}`" },
                Show = Field(k1, n1, $"Each ring has {k1} times as many people as the ring inside it.", $"Round {n1}: ? people", hidden: true), Prove = Field(k1, n1, $"The last ring is much larger than all the other rings together.{(Sum(k1, n1) > 1250 ? " Here one figure stands for several people." : "")}")
            });

            int k2 = Any(4, 5, 7, 8), n2 = 1; while (New(k2, n2) <= Country) n2++; double log = Math.Log(Country) / Math.Log(k2);
            Questions.Add(new Question
            {
                Concept = "More people than the country has", Marks = 3, Level = 3, Ask = $"In another scheme, each member must bring {k2} people. " + string.Format(rule, k2) + " South Africa has about 63 million people. Which is the first round that needs more new people than there are in the whole country?",
                Reply = Reply.Exact(n2.ToString()),
                Slips = { new Slip { Code = "rounded-down", Typed = () => (n2 - 1).ToString(), Help = "That round still needs fewer people than the country has. Find the first round that needs more." }, new Slip { Code = "round-is-not-whole", Typed = () => Fixed(log, 2), Help = "Your logarithm is right. But the number of a round is a whole number." }, new Slip { Code = "divided", Typed = () => Whole(Country / k2), Help = $"In each round, the number of people is multiplied by {k2}. It is not {k2} more each time." } },
                Working = () => new[] { $"`T_n = {k2}^n > 63 000 000`", $"`n > (log 63 000 000)/(log {k2}) = {Num(log, 2)}`", $"So it is round {n2}." },
                Show = Field(k2, 0, "This is everybody in South Africa. Here one figure stands for about 50 000 people.", hidden: true, among: Country, rest: "63 million people"), Prove = Field(k2, n2 - 1, $"The dashed ring shows how many people round {n2} needs. Every person in the country is already inside.", among: Country, breaks: true)
            });

            int k3 = Random.Next(3, 7), n3 = k3 == 3 ? Random.Next(5, 7) : k3 == 6 ? 4 : Random.Next(4, 6), in3 = 50 * Random.Next(6, 17), out3 = in3 + 100 * Random.Next(3, 7); double all = Sum(k3, n3), paid = Sum(k3, n3 - 1), kept = in3 * all - out3 * paid;
            Questions.Add(new Question
            {
                Concept = "Money in and money out", Marks = 3, Level = 3, Ask = $"In the Silver Teapot Club, each member pays {R(in3)} once, and must bring {k3} people. " + string.Format(rule, k3) + $" When a member's {k3} people have paid, the member gets {R(out3)}. Rounds 1 to {n3} are full. Then nobody else joins. How much more did all the members together pay in than they got back?",
                Reply = Reply.Money(kept),
                Slips = { new Slip { Code = "last-round-was-not-paid", Typed = () => Rand(Math.Abs(in3 * all - out3 * all)), Help = $"Did the members of round {n3} bring anybody? Who was paid?" }, new Slip { Code = "only-money-in", Typed = () => Rand(in3 * all), Help = "That is all the money that members paid in. How much was paid out?" }, new Slip { Code = "only-last-round", Typed = () => Rand(in3 * New(k3, n3)), Help = $"That is only the money of round {n3}. Work with everybody who paid, and with everybody who was paid." } },
                Working = () => new[] { $"In: `S_{n3} = ({k3}({k3}^{n3} - 1))/({k3} - 1) = {Num(all, 0)}` members, and `{Num(all, 0)} * {R(in3)} = {R(in3 * all)}`", $"Out: `S_{n3 - 1} = {Num(paid, 0)}` members were paid, and `{Num(paid, 0)} * {R(out3)} = {R(out3 * paid)}`", $"`{R(in3 * all)} - {R(out3 * paid)} = {R(kept)}`" },
                Show = Field(k3, n3, "Everybody paid once. Only the green people were paid. Count both groups.", $"Round {n3}: paid {R(in3)}, got nothing", $"Paid {R(in3)}, got {R(out3)}", hidden: true), Prove = Field(k3, n3, $"The person who started the scheme took {R(kept)}. The red people paid for it.", $"Round {n3}: got nothing", $"Rounds 1 to {n3 - 1}: {R(out3)} each", $"The starter: {R(kept)}")
            });
            double part = 100 * New(k3, n3) / all;
            Questions.Add(new Question
            {
                Concept = "How many members lose", Marks = 2, Level = 3, Unit = "%", Ask = $"The Silver Teapot Club stops after round {n3}. Each member had to bring {k3} people. What percentage of all its members got nothing back? Round to ONE decimal.",
                Reply = Reply.Rounded(part, 1),
                Slips = { new Slip { Code = "winners-not-losers", Typed = () => Fixed(100 - part, 1), Help = "That is the percentage of members who were paid." }, new Slip { Code = "one-round-of-n", Typed = () => Fixed(100.0 / n3, 1), Help = "The rounds don't have the same number of people. Compare people, not rounds." }, new Slip { Code = "compared-with-winners", Typed = () => Fixed(100 * New(k3, n3) / paid, 1), Help = "Compare the people who lost with all the members." } },
                Working = () => new[] { $"Members who lost: `T_{n3} = {k3}^{n3} = {Num(New(k3, n3), 0)}`", $"`({Num(New(k3, n3), 0)})/({Num(all, 0)}) * 100% = {Fixed(part, 1)}%`" },
                Why = $"Each member who is paid needs the money of {k3} others. So fewer than 1 in {k3} members can be paid, in whichever round the scheme stops.",
                Show = Field(k3, n3, "Which part of all these people is red?", $"Round {n3}: got nothing", "Were paid", hidden: true), Prove = Field(k3, n3, "One more round makes the scheme larger, but the part that is red stays almost the same.", $"{Fixed(part, 1)}% got nothing", $"{Fixed(100 - part, 1)}% were paid")
            });

            int month = Random.Next(10, 31); double grown = Compound(1, month / 100.0, 12), eff = 100 * grown - 100;
            Questions.Add(new Question
            {
                Concept = "The rate that an advert promises", Marks = 2, Level = 2, Unit = "%", Ask = $"An advert says: \"Your money grows by {month}% every month!\" Calculate the effective annual rate that it promises, as a percentage rounded to ONE decimal.",
                Reply = Reply.Rounded(eff, 1),
                Slips = { new Slip { Code = "nominal-rate", Typed = () => Whole(12 * month), Help = "That is the nominal rate. In each month, there is also growth on the growth of the months before." }, new Slip { Code = "forgot-minus-one", Typed = () => Fixed(100 * grown, 1), Help = "That is all the money at the end. The rate is only the part that was added." } },
                Working = () => new[] { $"`1 + i_(\"eff\") = (1 + {Rate(month / 100.0)})^12 = {Num(grown, 4)}`", $"`i_(\"eff\") = {Num(grown - 1, 4)}`, so {Fixed(eff, 1)}%" },
                Why = "No honest investment can promise this. A bank pays about 8% in a year. South African law also forbids a promise of 20% or more above the repo rate.",
                Show = Coins(100, 108, 100 * grown, "", "", "", "Both stacks start with R100. How much is in each one after 12 months?", true), Prove = Coins(100, 108, 100 * grown, "R108", R(100 * grown), "1 year", "This is R100 after one year. The orange coins are only a promise. Where would they come from?", false)
            });

            int put = 50 * Random.Next(6, 21), goal; double r6, years, x; do { goal = 50 * (int)Math.Round(put * (1.5 + 0.1 * Random.Next(11)) / 50); r6 = 0.065 + 0.0025 * Random.Next(13); x = Math.Log((double)goal / put) / Math.Log(1 + r6 / 12); years = x / 12; } while (Math.Abs(years * 10 - Math.Floor(years * 10) - 0.5) < 0.1); int weeks = Random.Next(3, 7);
            Questions.Add(new Question
            {
                Concept = "The same growth at a bank", Marks = 3, Level = 3, Unit = "years", Ask = $"A scheme promises to turn {R(put)} into {R(goal)} in {weeks} weeks. A bank pays {Percent(r6)} p.a., compounded monthly. How many years does it take for {R(put)} to grow to {R(goal)} at the bank? Round to ONE decimal.",
                Reply = Reply.Rounded(years, 1),
                Slips = { new Slip { Code = "months-not-years", Typed = () => Fixed(x, 1), Help = "That is the number of months." }, new Slip { Code = "simple-interest", Typed = () => Fixed(((double)goal / put - 1) / r6, 1), Help = "That is with simple interest. The bank compounds the interest every month." } },
                Working = () => new[] { $"`{Num(goal)} = {Num(put)}(1 + {Rate(r6)}/12)^n`", $"`n = (log ({Num(goal)}/{Num(put)}))/(log (1 + {Rate(r6)}/12)) = {Num(x, 2)}` months", $"`{Num(x, 2)}/12 = {Fixed(years, 1)}` years" },
                Why = "Honest growth takes time. A promise of fast, certain growth is a warning.",
                Show = Coins(put, goal, goal, "", R(goal), "", $"The advert promises {R(goal)} after {weeks} weeks. How long must the money stay in the bank?", true), Prove = Coins(put, goal, goal, R(goal), R(goal), $"{Fixed(years, 1)} years", $"The bank needs {Fixed(years, 1)} years, and it really pays. The scheme can only pay while new people join.", false)
            });

            string friend = Any("Kagiso", "Priya", "Anele", "Ruan", "Naledi"); int k7 = Random.Next(3, 6), fee = 100 * Random.Next(2, 9);
            Questions.Add(new Question
            {
                Concept = "What to do", Marks = 1, Level = 1, Ask = $"{friend} gets this message: \"Pay {R(fee)}, bring {k7} friends, and get {R(2 * fee)}! It really works. My cousin was paid last week.\" What should {friend} do?",
                Options = new[] { "Not join, and not send it on. It is a pyramid scheme: it is against the law, and most members lose their money", "Join now, because people who join early can't lose", "Join, because a scheme that has paid somebody is legal", "Wait until more friends have been paid, and then join" },
                Why = "The cousin was paid with the money of newer members, not with money that was earned. A stokvel is different: its members share only the money that they put in, and nobody has to bring new people.",
                Slips = { new Slip { Option = 1, Code = "early-is-safe", Help = "Nobody knows in which round it will stop. And who loses when an early member is paid?" }, new Slip { Option = 2, Code = "paid-so-legal", Help = "Where did that money come from? The law looks at that." }, new Slip { Option = 3, Code = "wait-and-join", Help = "Look at the rings. In which round are most of the members, and what happens to them?" } },
                Show = Field(k7, 4, "Where does the money of the green people come from?", "The newest members", "Were paid", hidden: true), Prove = Field(k7, 4, "Every rand of the green people came from other members. You can report a scheme to the National Consumer Commission.", "Lost their money", "Paid with money of others")
            });
        }
    }
}
