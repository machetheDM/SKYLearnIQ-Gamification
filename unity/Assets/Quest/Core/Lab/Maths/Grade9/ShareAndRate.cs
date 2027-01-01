using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two rounds of sharing money in a ratio, with a bar that is cut into equal parts, and two rounds of a rate, with a double number line. In a ratio of 3 : 5 there are 8
    /// equal parts, and not 3 or 5. On the double line, two values belong together when they lie exactly above each other.
    /// </summary>
    public class ShareAndRate : MathsActivity
    {
        const string Ink = "0F172A", Blue = "1D4ED8", Orange = "C2410C", Green = "15803D", Grey = "64748B"; readonly (int a, int b, int one)[] shares = new (int, int, int)[2]; readonly (int x1, int rate, int x2)[] rates = new (int, int, int)[2]; int round; bool guest; int scene; readonly bool[] done = new bool[4];
        LabSlider parts, much; Plane plane; readonly Outline[] bar = new Outline[16]; readonly Name[] worth = new Name[16]; Outline top, low, known, mine; readonly Outline[] ticks = new Outline[26]; readonly Spot[] ends = new Spot[4]; readonly Name[] names = new Name[6]; int qa, qb, q1, pa, pb, p1, v, t, slow, dist, half, work, days, work2, rand, dollars;

        public override string Id => "share-and-rate";
        public override string Title => "Share it, and keep the speed";
        public override string Topic => Grade9Maths.Numbers;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Share an amount in a ratio, and use a rate such as kilometres per hour or rands per kilogram.";
        public override string[] Method => new[]
        {
            "Rounds 1 and 2: two people share money in a ratio. Cut the bar into the right number of EQUAL parts. Then each person gets their parts.", "Rounds 3 and 4: one pair of values is known, like a distance and a time. Set the value that belongs to the other time or mass.",
            "Record each round. Look for the value of ONE part, ONE hour or ONE kilogram: it helps you every time."
        };
        public override string Model => "The taxi drives at the same speed all the time, and the price per kilogram doesn't change.";
        public override string[] DataSheet => new[] { "In the ratio 2\u00a0:\u00a03 there are `2 + 3 = 5` equal parts.", "`\"speed\" = \"distance\"/\"time\"`", "A rate compares two different units, such as km and h, or R and kg." };
        bool Done => done[round]; int Here => guest ? scene : round; bool Share => Here < 2; (int a, int b, int one) S => shares[Here]; (int x1, int rate, int x2) T => rates[Here - 2]; static string[] Who(int i) => i == 0 ? new[] { "Lindiwe", "Sipho" } : new[] { "Zanele", "Peter" };

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -0.9, 11.2, -0.4, 4.6) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.95 }; for (int i = 0; i < bar.Length; i++) { bar[i] = plane.Polygon(Ink, "60A5FA"); bar[i].Pixels = 2; worth[i] = plane.Name("", 0, 0, 0, Ink); worth[i].Middle = true; worth[i].Pixels = 14; }
            top = plane.Line(Blue); low = plane.Line(Orange); known = plane.Line(Grey); known.Dashed = true; mine = plane.Line(Green); top.Pixels = low.Pixels = 4; known.Pixels = mine.Pixels = 3; for (int i = 0; i < ticks.Length; i++) { ticks[i] = plane.Line(i % 2 == 0 ? Blue : Orange); ticks[i].Pixels = 2; } for (int i = 0; i < 4; i++) { ends[i] = plane.Spot(i < 2 ? Grey : Green, 0, 0); ends[i].Pixels = 6; } for (int i = 0; i < 6; i++) names[i] = plane.Name("", 0, 0, i % 2 == 0 ? 90 : 270, i < 2 ? Ink : i < 4 ? Grey : Green);
            parts = Slider("parts", "Cut the bar into equal parts", 1, 14, 1, 1, "", Changed); parts.Visible = () => !guest && !Done && Share; much = Slider("much", "The value that belongs to it", 10, 900, 10, 100, "", Changed); much.Visible = () => !guest && !Done && !Share; Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && Done && round < 3; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("One part or unit", () => guest ? "?" : Share ? $"R{Num(Whole / parts.Value, 2)}" : Here == 2 ? $"{Num(much.Value / T.x2, 1)} km" : $"R{Num(much.Value / T.x2, 2)}"); Formula = () => Share ? $"{S.a}\u00a0:\u00a0{S.b}" : Here == 2 ? "km and hours" : "rands and kilograms"; Table.Columns = new[] { new Column("You know"), new Column("One part or unit"), new Column("Answer") }; Table.Needed = 4; Lay(); Ask();
        }
        int Whole => (S.a + S.b) * S.one;
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); bool Simple(int a, int b) { for (int i = 2; i <= Math.Min(a, b); i++) if (a % i == 0 && b % i == 0) return false; return a != b; } (int, int) Ratio(int most) { int a, b; do { a = R(1, 7); b = R(2, 7); } while (!Simple(a, b) || a + b > most); return (a, b); }
            for (int i = 0; i < 2; i++) { int a, b; do (a, b) = Ratio(10); while (i == 1 && a + b == shares[0].a + shares[0].b || a == 1 && i == 0); shares[i] = (a, b, 10 * R(3, 9)); } do rates[0] = (R(2, 4), 10 * R(6, 11), R(3, 7)); while (rates[0].x1 == rates[0].x2 || rates[0].x2 % rates[0].x1 == 0); do rates[1] = (R(2, 5), 10 * R(2, 6), R(3, 9)); while (rates[1].x1 == rates[1].x2 || rates[1].x2 % rates[1].x1 == 0);
            do { (qa, qb) = Ratio(9); q1 = 10 * R(4, 12); } while (qa < 2 || qa > qb); do { (pa, pb) = Ratio(9); p1 = 10 * R(3, 9); } while (pa < 2 || (pa, pb) == (qa, qb)); v = 10 * R(7, 11); t = R(2, 4); do { slow = 10 * R(6, 10); half = R(1, 3); dist = slow * (2 * half + 1) / 2; } while (slow == v || slow * (2 * half + 1) % 2 != 0); do { work = R(4, 9); work2 = R(3, 12); days = R(4, 15); } while (work == work2 || work * days % work2 != 0 || work * days / work2 == days || work2 * days == work * (work * days / work2) || work2 * days % work != 0 || days + work - work2 == work * days / work2); rand = new[] { 16, 18, 20 }[R(0, 2)]; dollars = 5 * R(3, 12);
        }

        // ---- the rounds
        void Lay() { guest = false; if (Done) { if (Share) parts.Value = S.a + S.b; else much.Value = T.rate * T.x2; } else { parts.Value = 1; if (!Share) much.Value = Math.Round(T.rate * T.x1 / 10.0) * 10; } Tell(); }
        void Changed() { if (!guest) Tell(); }
        void Tell()
        {
            if (Done) { Message = round < 3 ? "This round is recorded. Go to the next one." : "All four rounds are done. What did you calculate first in every round? Go to the questions."; return; }
            if (Share) { var w = Who(round); int n = (int)parts.Value, need = S.a + S.b; Message = $"Round {round + 1}. {w[0]} and {w[1]} share R{Num(Whole)} in the ratio {S.a}\u00a0:\u00a0{S.b}. " + (n == 1 ? "Into how many equal parts must you cut the bar?" : n < need ? "There are not enough parts for both." : n > need ? "Some parts belong to nobody." : "Every part belongs to someone."); }
            else Message = round == 2 ? $"Round 3. A taxi drives {T.rate * T.x1} km in {T.x1} hours. How far does it drive in {T.x2} hours at the same speed?" : $"Round 4. {T.x1} kg of meat cost R{T.rate * T.x1}. What do {T.x2} kg cost?";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; }
            if (Share) { if (parts.Value != S.a + S.b) { Message = $"One person gets {S.a} equal parts, and the other one {S.b}. How many parts is that together?"; return null; } var w = Who(round); done[round] = true; Tell(); return new Cell[] { $"R{Num(Whole)} in {S.a}\u00a0:\u00a0{S.b}", $"R{S.one}", $"R{S.a * S.one} and R{S.b * S.one}" }; }
            if (much.Value != T.rate * T.x2) { Message = round == 2 ? $"In your answer the taxi drives {Num(much.Value / T.x2, 1)} km in each hour. Is that the speed of the first trip?" : $"In your answer 1 kg costs R{Num(much.Value / T.x2, 2)}. Is that the price of the first piece of meat?"; return null; } done[round] = true; Tell(); return new Cell[] { round == 2 ? $"{T.rate * T.x1} km in {T.x1} h" : $"R{T.rate * T.x1} for {T.x1} kg", round == 2 ? $"{T.rate} km" : $"R{T.rate}", round == 2 ? $"{T.rate * T.x2} km" : $"R{T.rate * T.x2}" };
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 60, 12); bool share = Share; int n = share ? guest ? S.a + S.b : (int)parts.Value : 0; for (int i = 0; i < bar.Length; i++) { bool on = i < n; bar[i].Visible = on; double w = 10.0 / Math.Max(1, n); worth[i].Visible = on && w > 1.25 && !guest; if (!on) continue; bar[i].To((i * w, 1.2), ((i + 1) * w, 1.2), ((i + 1) * w, 2.8), (i * w, 2.8)); bar[i].Inside = i < S.a ? "60A5FA" : i < S.a + S.b ? "FB923C" : "CBD5E1"; worth[i].Text = $"R{Num((double)Whole / n, 2)}"; worth[i].To((i + 0.5) * w, 2); }
            top.Visible = low.Visible = known.Visible = mine.Visible = !share; foreach (var q in ends) q.Visible = !share; foreach (var q in ticks) q.Visible = false; foreach (var q in names) q.Visible = true;
            if (share)
            {
                var who = Who(Here); double w = 10.0 / n; int a = Math.Min(S.a, n), b = Math.Min(S.b, n - a); names[0].Text = guest ? "?" : $"R{Num(Whole)}"; names[0].To(5, 2.9); names[1].Visible = false; names[2].Text = a == S.a ? $"{who[0]}, {S.a} part{(S.a == 1 ? "" : "s")}" : $"{who[0]}, {a} of {S.a} parts"; names[2].Colour = Blue; names[2].Side = 270; names[2].To(a * w / 2, 1.1); names[3].Visible = b > 0; names[3].Text = b == S.b ? $"{who[1]}, {S.b} parts" : $"{who[1]}, {b} of {S.b} parts"; names[3].Colour = Orange; names[3].To((a + b / 2.0) * w, 1.1); names[4].Visible = names[5].Visible = false; return;
            }
            int most = Math.Max(T.x1, T.x2) + 1; double k = 10.0 / most; string Top(double y) => Here == 2 ? $"{Num(y)} km" : $"R{Num(y)}"; string Low(int x) => Here == 2 ? $"{x} h" : $"{x} kg"; top.To((0, 3), (10.6, 3)); low.To((0, 1.2), (10.6, 1.2)); for (int i = 0; i <= most; i++) { ticks[2 * i].Visible = ticks[2 * i + 1].Visible = true; ticks[2 * i].To((i * k, 2.9), (i * k, 3.1)); ticks[2 * i + 1].To((i * k, 1.1), (i * k, 1.3)); }
            double y2 = guest ? T.rate * T.x2 : much.Value, at = Math.Min(10.6, y2 / T.rate * k); known.To((T.x1 * k, 1.2), (T.x1 * k, 3)); mine.To((T.x2 * k, 1.2), (at, 3)); ends[0].To(T.x1 * k, 3); ends[1].To(T.x1 * k, 1.2); ends[2].To(at, 3); ends[3].To(T.x2 * k, 1.2); names[2].Side = 90; names[2].Colour = names[3].Colour = Grey; names[2].Text = Top(T.rate * T.x1); names[2].To(T.x1 * k, 3.05); names[3].Text = Low(T.x1); names[3].To(T.x1 * k, 1.15); names[4].Text = guest ? "?" : Top(y2); names[4].To(at, 3.05); names[5].Text = Low(T.x2); names[5].To(T.x2 * k, 1.15); names[0].Text = "0"; names[0].To(0, 3.05); names[1].Text = "0"; names[1].To(0, 1.15);
            bool meet = Math.Abs(at - T.x1 * k) < 1.7; if (meet) { names[4].To(at, 2.9); names[4].Side = at > T.x1 * k ? 300 : 240; } else names[4].Side = 90;
        }

        // ---- the questions
        Action See(string say, int which) => () => { guest = true; scene = which; Message = say; };
        void Ask()
        {
            int all = (qa + qb) * q1; Questions.Add(new Question
            {
                Concept = "Share in a ratio", Marks = 2, Level = 2, Ask = $"Thabo and Aisha share R{Num(all)} in the ratio {qa}\u00a0:\u00a0{qb}. How much does Aisha get?", Reply = Reply.Exact($"{qb * q1}"), Slips = { new Slip { Code = "ratio-other-way-round", Typed = () => $"{qa * q1}", Help = "That is the share of Thabo. Keep the order of the names." }, new Slip { Code = "one-number-for-the-sum", Typed = () => new Fraction(all * qa, qb).ToString(), Help = $"There are `{qa} + {qb}` equal parts altogether." }, new Slip { Code = "one-part-only", Typed = () => $"{q1}", Help = "That is one part." } }, Working = () => new[] { $"`{qa} + {qb} = {qa + qb}` parts", $"One part: `{all}/{qa + qb} = {q1}`", $"Aisha: `{qb} * {q1} = {qb * q1}`, so R{Num(qb * q1)}" }, Show = See("Cut the whole amount into equal parts. How many parts are there together?", 0)
            });
            Questions.Add(new Question
            {
                Concept = "The whole amount from one share", Marks = 2, Level = 3, Ask = $"Ben and Cindy share some money in the ratio {pa}\u00a0:\u00a0{pb}. Cindy gets R{Num(pb * p1)}. How much money do they share altogether?", Reply = Reply.Exact($"{(pa + pb) * p1}"), Slips = { new Slip { Code = "share-as-whole", Typed = () => $"{pa * p1}", Help = "That is what Ben gets. Add both shares." }, new Slip { Code = "ratio-other-way-round", Typed = () => new Fraction(pb * p1 * (pa + pb), pa).ToString(), Help = $"R{Num(pb * p1)} is the value of {pb} parts, and not of {pa}." } }, Working = () => new[] { $"One part: `{pb * p1}/{pb} = {p1}`", $"`{pa} + {pb} = {pa + pb}` parts", $"`{pa + pb} * {p1} = {(pa + pb) * p1}`, so R{Num((pa + pb) * p1)}" }, Show = See("You know how much some of the parts are worth. What is one part worth?", 1)
            });
            Questions.Add(new Question
            {
                Concept = "Distance from speed and time", Marks = 1, Level = 1, Unit = "km", Ask = $"A bus drives at {v} km/h for {t} hours. How far does it drive?", Reply = Reply.Exact($"{v * t}"), Slips = { new Slip { Code = "divided-for-multiplied", Typed = () => new Fraction(v, t).ToString(), Help = $"In ONE hour the bus drives {v} km." } }, Working = () => new[] { $"`{v} * {t} = {v * t}` km" }, Show = See("The dashed line shows two values that belong together.", 2)
            });
            Questions.Add(new Question
            {
                Concept = "Time from distance and speed", Marks = 2, Level = 3, Unit = "minutes", Ask = $"Another bus drives {Num(dist)} km at {slow} km/h. How many MINUTES does this take?", Reply = Reply.Exact($"{(2 * half + 1) * 30}"), Slips = { new Slip { Code = "hours-for-minutes", Typed = () => $"{half},5", Help = "That is the time in hours." }, new Slip { Code = "decimal-read-as-minutes", Typed = () => $"{half * 60 + 5}", Help = "0,5 of an hour is not 5 minutes. One hour has 60 minutes." } }, Working = () => new[] { "`\"time\" = \"distance\"/\"speed\"`", $"`{dist}/{slow} = {half},5` hours", $"`{half},5 * 60 = {(2 * half + 1) * 30}` minutes" }
            });
            int need = work * days / work2; Questions.Add(new Question
            {
                Concept = "More workers, less time", Marks = 2, Level = 3, Unit = "days", Ask = $"{work} workers need {days} days to build a wall. How long do {work2} workers need, if all work equally fast?", Reply = Reply.Exact($"{need}"), Slips = { new Slip { Code = "direct-for-inverse", Typed = () => $"{work2 * days / work}", Help = "More workers need LESS time. First calculate how many days ONE worker needs." } }, Working = () => new[] { $"One worker needs `{work} * {days} = {work * days}` days.", $"{work2} workers need `{work * days}/{work2} = {need}` days." }
            });
            Questions.Add(new Question
            {
                Concept = "Exchange rate", Marks = 2, Level = 2, Ask = $"One US dollar costs R{rand}. Naledi has R{Num(rand * dollars)}. How many dollars can Naledi buy, without any costs at the bank?", Reply = Reply.Exact($"{dollars}"), Slips = { new Slip { Code = "multiplied-for-divided", Typed = () => $"{rand * rand * dollars}", Help = "Each dollar costs many rands. Do you get more dollars than rands, or fewer?" } }, Working = () => new[] { $"`{rand * dollars}/{rand} = {dollars}` dollars" }, Show = See("This works like the price per kilogram: how many times does the price of one fit in?", 3)
            });
        }
    }
}
