using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A contingency table made of learners in a school yard. The top row lives in town and the bottom row on farms. A fence in each
    /// row stands between the taxi learners and those who walk, at their share of the row. When the two fences are in line, the
    /// events are independent. 1 unit is 1 m.
    /// </summary>
    public class TwoWayTable : MathsActivity
    {
        const string Taxi = "D97706", Walk = "059669", Line = "7C3AED"; const double X0 = -6.4, Long = 12.8, Deep = 1.4;
        /// <summary>People stand in this many ranks in each row, and in so many files.</summary>
        class Crowd { public int Up, Low, Files, A, C; public int Town => Up * Files; public int Farm => Low * Files; public int All => Town + Farm; public int X => A + C; public bool Free => A * All == Town * X; public Crowd With(int a, int c) => new Crowd { Up = Up, Low = Low, Files = Files, A = a, C = c }; }

        Crowd now; (int a, int c, string ask, string done)[] rounds; int round; bool asked = true, seen = true, crowd = true; string formula = "";
        LabSlider a, c; Handle gripUp, gripLow; readonly List<ProbabilityPerson> people = new List<ProbabilityPerson>(); string placed = "";
        readonly Shape[] cells = new Shape[4], ropes = new Shape[2]; Shape line; readonly Prop[] posts = new Prop[4]; readonly Sign[] counts = new Sign[9], names = new Sign[4]; Prop van; readonly string[] table = new string[9]; double xUp, xLow;

        public override string Id => "two-way-table";
        public override string Title => "A table made of learners";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Move learners between the cells of a two-way table, and see when two events are independent.";
        public override string[] Method => new[]
        {
            "Every learner stands in one of four cells: town or farm, and taxi or walk.",
            "Drag the fence in each row, or use the sliders. Learners on the left of a fence come by taxi.",
            "The dashed purple line shows the share of all the learners together. Compare it with the fences, and compare the two sides of the formula.",
            "Do the three rounds, record each one, and answer the questions."
        };
        public override string Model => "The learners stand far apart in equal rows, so that the place of a fence shows the share of its row. Real data from a survey is almost never exactly independent.";
        public override string[] DataSheet => new[] { "`A` and `B` are independent if `P(A \"and\" B) = P(A) * P(B)`.", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`" };

        protected override void Build()
        {
            Scene.Room = "ProbabilityYard"; van = Scene.Add("TaxiVan"); van.Scale = 0.36;
            for (int i = 0; i < 4; i++) { cells[i] = Scene.Shape(i % 2 == 0 ? "FBBF24" : "34D399", 0.5, true); posts[i] = Scene.Add("ProbabilityPost"); }
            for (int i = 0; i < 2; i++) ropes[i] = Scene.Shape("7A5636"); line = Scene.Shape(Line, 1, true);
            for (int i = 0; i < 9; i++) { counts[i] = Scene.Label("", 0, 0, 0); counts[i].Pixels = i < 4 ? 16 : 15; if (i >= 4) counts[i].Colour = "334155"; }
            string[] name = { "`X`: taxi", "`W`: walks", "`T`: town", "`F`: farm" }, ink = { Taxi, Walk, "0F172A", "0F172A" }; for (int i = 0; i < 4; i++) { names[i] = Scene.Label(name[i], 0, 0, 0); names[i].Pixels = 14.5; names[i].Colour = ink[i]; }
            for (int i = 0; i < 40; i++) people.Add(new ProbabilityPerson(Scene, i, 1.0) { Speed = 6 });
            MakeRounds();
            a = Slider("town", "Town learners who come by taxi", 0, now.Town, 1, now.A); c = Slider("farm", "Farm learners who come by taxi", 0, now.Farm, 1, now.C); a.Visible = c.Visible = () => asked;
            gripUp = Scene.Handle("fence-town", "the fence of the town row", V3.Zero, p => a.Set(Math.Round((p.X - X0) / Long * now.Town)), "7A5636"); gripLow = Scene.Handle("fence-farm", "the fence of the farm row", V3.Zero, p => c.Set(Math.Round((p.X - X0) / Long * now.Farm)), "7A5636");
            foreach (var g in new[] { gripUp, gripLow }) { g.Face = V3.Up; g.Pixels = 10; g.Enabled = () => asked; g.Visible = true; }
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => asked && round < 2 && Kept;
            Button("back", "Back to the round", Task, true).Visible = () => !asked;
            Read("`P(T \"and\" X)`", () => seen ? Num((double)now.A / now.All) : "?"); Read("`P(T) * P(X)`", () => seen ? Num((double)now.Town * now.X / now.All / now.All) : "?");
            Formula = () => asked ? $"`{now.A}/{now.All} {(now.Free ? "=" : "!=")} {now.Town}/{now.All} * {now.X}/{now.All}`" : formula;
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`P(T \"and\" X)`"), new Column("`P(T) * P(X)`"), new Column("Independent?") };
            Task(); xUp = X0 + Long * now.A / now.Town; xLow = X0 + Long * now.C / now.Farm; Ask();
        }

        Crowd base1;
        void MakeRounds()
        {
            var (up, low, files) = Any(Random, new[] { (3, 2, 8), (3, 1, 8), (2, 1, 9), (3, 2, 7) }); base1 = new Crowd { Up = up, Low = low, Files = files }; int nT = base1.Town, nF = base1.Farm, n = base1.All, one, two, k = Random.Next(2, files - 1), m = Random.Next(3, nF - 1);
            do { one = Random.Next(3, nT - 2); two = Random.Next(2, nF); } while (base1.With(one, two).Free || Math.Abs(one * nF - two * nT) < 0.25 * nT * nF || Math.Abs(one - nT / 2) < 2 && Math.Abs(two - nF / 2) < 2);
            rounds = new[]
            {
                (one, two, $"{nT} learners live in town and {nF} on farms. {one + two} of all the learners come by taxi, and {one} of these live in town. Move the fences until the table fits.", $"The missing number was {one + two} − {one} = {two}. The fences are not in line: {(one * nF > two * nT ? "town learners" : "farm learners")} take a taxi more often, so where you live and how you travel are not independent."),
                (up * k, low * k, $"Again {(up + low) * k} learners come by taxi. Share them between town and farm so that `T` and `X` are independent.", $"The fences are in line. {new Fraction(k, files)} of the town row and {new Fraction(k, files)} of the farm row come by taxi. Where you live changes nothing, so T and X are independent."),
                (0, m, $"Now {m} learners come by taxi. Make `T` and `X` mutually exclusive.", "Nobody is in the cell of town and taxi. If you know that a learner lives in town, you know that they do not come by taxi. So mutually exclusive events like these are not independent.")
            };
            rounds[1].ask = rounds[1].ask.Replace("Again", "Now"); now = base1.With(nT / 2, nF / 2);
        }
        bool Kept => Table.Rows.Any(r => (int)r[0].Number == round + 1);
        void Task()
        {
            asked = seen = crowd = true; var r = rounds[round]; now = base1.With((int)a.Value, (int)c.Value); if (Kept) { a.Value = r.a; c.Value = r.c; }
            Message = Kept ? r.done : $"Round {round + 1}. {r.ask}";
        }

        protected override Cell[] Measure()
        {
            var r = rounds[round]; if (!asked) { Message = "Go back to the round first."; return null; } if (Kept) { Message = round < 2 ? "This round is recorded already. Press Next round." : "All three rounds are recorded. Go to the questions."; return null; }
            if (now.A != r.a || now.C != r.c)
            {
                Message = now.X != r.a + r.c ? $"Not yet. {now.A} + {now.C} = {now.X} learners come by taxi now. It must be {r.a + r.c}."
                    : round == 0 ? $"The total is right, but the number of town learners who come by taxi must be {r.a}."
                    : round == 1 ? $"The total is right. But now {now.A} of the {now.Town} town learners and {now.C} of the {now.Farm} farm learners come by taxi. Are these two shares equal?"
                    : "The total is right. Mutually exclusive means that no learner is in both T and X. Which cell must be empty?"; return null;
            }
            Message = r.done; return new Cell[] { round + 1, $"`{now.A}/{now.All}{(now.A == 0 ? " = 0" : $" = {Num((double)now.A / now.All, 3)}")}`", $"`{Num((double)now.Town * now.X / now.All / now.All, 3)}`", now.Free ? "yes" : "no" };
        }

        // ---- the yard
        double Top => 0.35 + Deep * now.Up; double Foot => -0.35 - Deep * now.Low;
        IEnumerable<V3> Places()
        {
            foreach (var (left, right, n, ranks, low, k) in new[] { (X0, X0 + Long * now.A / now.Town, now.A, now.Up, 0.35, 0), (X0 + Long * now.A / now.Town, X0 + Long, now.Town - now.A, now.Up, 0.35, 1), (X0, X0 + Long * now.C / now.Farm, now.C, now.Low, Foot, 2), (X0 + Long * now.C / now.Farm, X0 + Long, now.Farm - now.C, now.Low, Foot, 3) })
            { int at = 0; for (int j = 0; j < ranks; j++) { int here = n / ranks + (j < n % ranks ? 1 : 0); for (int i = 0; i < here; i++, at++) yield return new V3(left + (right - left) * (i + 0.5) / here, k, low + Deep * (j + 0.3)); } }
        }

        protected override void Tick(double dt)
        {
            if (asked) now = base1.With((int)a.Value, (int)c.Value);
            string key = $"{now.Up} {now.Low} {now.Files} {now.A} {now.C} {crowd}";
            if (key != placed)
            {
                bool walk = placed != "" && placed.StartsWith($"{now.Up} {now.Low} {now.Files} ") && placed.EndsWith("True"); placed = key; int i = 0;
                foreach (var p in Places()) { var q = people[i++]; q.Prop.Visible = crowd; var at = new V3(p.X, 0, p.Z); if (walk) q.Go(at); else q.Stand(at); q.Shirt = (int)p.Y % 2 == 0 ? "F59E0B" : "10B981"; } for (; i < 40; i++) people[i].Prop.Visible = false;
            }
            Fit(Scene, Box(-9.6, 8.6, 0, 0, Foot - 1.5, Top + 1.6).Concat(new[] { new V3(-4, 2, Top + 2.6) }), 0, 62, 60, 56, 4);
            foreach (var p in people) if (p.Prop.Visible) p.Step(dt);
            xUp = Ease(xUp, X0 + Long * now.A / now.Town, 10, dt); xLow = Ease(xLow, X0 + Long * now.C / now.Farm, 10, dt); double mid = X0 + Long * now.X / now.All;
            van.At = new V3(-4.2, 0, Top + 2.9);
            void Cell(int i, double l, double r, double low, double high) { cells[i].Visible = r - l > 0.02; cells[i].Set(new[] { new V3(l, 0.03, low), new V3(r, 0.03, low), new V3(r, 0.03, high), new V3(l, 0.03, high) }, new[] { 0, 2, 1, 0, 3, 2 }); }
            double lu = seen ? xUp : X0 + Long / 2, ll = seen ? xLow : X0 + Long / 2;
            Cell(0, X0, lu, 0.3, Top); Cell(1, lu, X0 + Long, 0.3, Top); Cell(2, X0, ll, Foot, -0.3); Cell(3, ll, X0 + Long, Foot, -0.3);
            for (int k = 0; k < 2; k++)
            {
                double x = k == 0 ? lu : ll, z0 = k == 0 ? 0.3 : Foot, z1 = k == 0 ? Top : -0.3; posts[2 * k].At = new V3(x, 0, z0 + 0.05); posts[2 * k + 1].At = new V3(x, 0, z1 - 0.05);
                ropes[k].Tubes(new[] { 0.45, 0.8 }.Select(h => (IList<V3>)new[] { new V3(x, h, z0), new V3(x, h, z1) }), 0.05); (k == 0 ? gripUp : gripLow).At = new V3(x, 0.95, (z0 + z1) / 2);
            }
            gripUp.Visible = gripLow.Visible = asked;
            line.Visible = seen; line.Strips(Enumerable.Range(0, 12).Select(i => (new V3(mid, 0.05, Foot - 0.35 + i * (Top - Foot + 0.7) / 12), new V3(mid, 0.05, Foot - 0.35 + (i + 0.6) * (Top - Foot + 0.7) / 12))), 0.12, V3.Up);
            // The numbers of the table
            int[] many = { now.A, now.Town - now.A, now.C, now.Farm - now.C, now.Town, now.Farm, now.X, now.All - now.X, now.All }; if (asked) for (int i = 0; i < 9; i++) table[i] = $"{many[i]}";
            double[] xs = { (X0 + lu) / 2, (lu + X0 + Long) / 2, (X0 + ll) / 2, (ll + X0 + Long) / 2, X0 + Long + 0.9, X0 + Long + 0.9, X0 + 1.6, X0 + Long - 1.6, X0 + Long + 0.9 }, zs = { 0.45, 0.45, Foot + 0.05, Foot + 0.05, (0.3 + Top) / 2, (Foot - 0.3) / 2, Foot - 1.0, Foot - 1.0, Foot - 1.0 };
            for (int i = 0; i < 9; i++) { counts[i].Text = i < 4 ? table[i] : table[i] == "" ? "" : (i < 8 ? "" : "all: ") + table[i]; counts[i].Visible = counts[i].Text != ""; counts[i].At = new V3(xs[i], 0, zs[i]); }
            counts[6].Colour = Taxi; counts[7].Colour = Walk;
            names[0].At = new V3(X0 + 1.6, 0, Top + 0.7); names[1].At = new V3(X0 + Long - 1.6, 0, Top + 0.7); names[2].At = new V3(X0 - 1.6, 0, (0.3 + Top) / 2); names[3].At = new V3(X0 - 1.6, 0, (Foot - 0.3) / 2);
        }

        // ---- the questions
        /// <summary>Another table for a question. Show gives the numbers that may be seen; the learners and the fences come with all.</summary>
        void Put(Crowd g, bool all, string[] show, string say, string form) { asked = false; now = g; seen = crowd = all; for (int i = 0; i < 9; i++) table[i] = show[i]; formula = $"`{form}`"; Message = say; }

        void Ask()
        {
            var (up, low, files) = Any(Random, new[] { (3, 2, 8), (3, 1, 10), (2, 2, 10) }); var g = new Crowd { Up = up, Low = low, Files = files }; bool free = Random.Next(2) == 0; int n = 40;
            var tables = new List<Crowd>(); for (int p = 3; p < g.Town - 2; p++) for (int q = 2; q < g.Farm - 1; q++) { var t = g.With(p, q); if (t.Free == free && (free || Math.Abs(p * n - g.Town * t.X) >= 60) && q != g.Farm - q && (p != q || free) && p != g.Town - p) tables.Add(t); }
            g = Any(Random, tables);
            int tx = g.A, tw = g.Town - g.A, fx = g.C, fw = g.Farm - g.C, T = g.Town, F = g.Farm, X = g.X, W = n - g.X; string D(int p, int q = 40) => Num((double)p / q, 4);
            string[] given = { $"{tx}", "?", "?", "?", $"{T}", "?", $"{X}", "?", "40" }, full = { $"{tx}", $"{tw}", $"{fx}", $"{fw}", $"{T}", $"{F}", $"{X}", $"{W}", "40" };
            string[] Near(int right, params int[] others) => new[] { right }.Concat(others.Where(o => o != right && o > 0)).Concat(new[] { right + 2, right + 3 }).Distinct().Take(3).Select(v => $"{v}").ToArray();
            string known = $"40 learners are asked where they live and how they come to school. {T} live in town (`T`), and {X} come by taxi (`X`). {tx} live in town and come by taxi. The others live on a farm (`F`) or walk (`W`).";
            Questions.Add(new Question
            {
                Concept = "Complete a two-way table", Marks = 3, Level = 1, Ask = known + " Complete the table.",
                Gaps = new Gaps { Heads = new[] { "", "Taxi", "Walks", "Total" }, Rows = new[] { $"Town | {tx} | [0] | {T}", $"Farm | [1] | [2] | {F}", $"Total | {X} | {W} | 40" }, All = new[] { new Gap(Near(tw, W, n - tx)) { Help = $"The numbers in the town row must add up to {T}." }, new Gap(Near(fx, X, n - T - 1)) { Help = $"The taxi column must add up to {X}." }, new Gap(Near(fw, W, F)) { Help = $"The farm row must add up to {F}." } } },
                Why = $"Every row and every column adds up to its total: `{T} - {tx} = {tw}`, `{X} - {tx} = {fx}` and `{F} - {fx} = {fw}`.",
                Show = () => Put(g, false, given, "These are the numbers that you know. Which row or column has only one gap?", "P = ?"), Prove = () => Put(g, true, full, "Every learner stands in one cell. Count a cell if you like.", $"{tx} + {tw} + {fx} + {fw} = 40")
            });
            Questions.Add(new Question
            {
                Concept = "One event or the other", Marks = 2, Level = 2, Ask = "One of these 40 learners is chosen at random. Use your table. What is the probability that the learner lives on a farm or walks?",
                Reply = Reply.Exact(new Fraction(n - tx, n), rounded: 2),
                Slips = { new Slip { Code = "counted-twice", Typed = () => $"{F + W}/40", Help = $"The {fw} learners who live on a farm and walk are in both totals. You counted them twice." }, new Slip { Code = "and-for-or", Typed = () => $"{fw}/40", Help = "That is farm and walk. The question says or." } },
                Working = () => new[] { $"`P(F \"or\" W) = P(F) + P(W) - P(F \"and\" W)`", $"`= {F}/40 + {W}/40 - {fw}/40`", $"`= {n - tx}/40{(new Fraction(n - tx, n).Low < 40 ? $" = {new Fraction(n - tx, n)}" : "")}`" },
                Show = () => Put(g, false, new[] { "", "", "", "", $"{T}", $"{F}", $"{X}", $"{W}", "40" }, "Which of the four cells have learners who live on a farm, or who walk, or both?", "P = ?"), Prove = () => Put(g, true, full, "Only the learners who live in town and come by taxi are left out.", $"P(F \"or\" W) = 1 - {tx}/40 = {n - tx}/40")
            });
            string yes = "`P(T \"and\" X) = P(T) * P(X)`, so `T` and `X` are independent", no = "`P(T \"and\" X) != P(T) * P(X)`, so `T` and `X` are not independent";
            Questions.Add(new Question
            {
                Concept = "Test for independence", Marks = 3, Level = 2, Ask = $"In the same group, {T} of the 40 learners live in town, {X} come by taxi, and {tx} do both. Are `T` and `X` independent? Put the lines of the solution in order, and leave out the lines that are wrong.",
                Steps = new Steps { Lines = new[] { $"`P(T \"and\" X) = {tx}/40 = {D(tx)}`", $"`P(T) * P(X) = {T}/40 * {X}/40 = {D(T * X, 1600)}`", g.Free ? yes : no }, Rank = new[] { 0, 0, 1 }, Extra = new[] { g.Free ? no : yes, $"`P(T) * P(X) = {T}/40 + {X}/40 = {D(T + X)}`" } },
                Why = g.Free ? $"Both sides are {D(tx)}. Then the events are independent." : $"{D(tx)} is not equal to {D(T * X, 1600)}. One difference is enough to say that the events are not independent.",
                Show = () => Put(g, false, new[] { $"{tx}", "", "", "", $"{T}", "", $"{X}", "", "40" }, "You need only four numbers of the table. Calculate the two sides, and compare them at the end.", "P(T \"and\" X) = ?"),
                Prove = () => Put(g, true, full, g.Free ? "The fences are in line. The share of taxi learners is the same in both rows." : "The fences are not in line. The share of taxi learners is not the same in the two rows.", $"{tx}/40 {(g.Free ? "=" : "!=")} {T}/40 * {X}/40")
            });

            var (u2, l2, f2) = Any(Random, new[] { (3, 2, 8), (3, 1, 10), (4, 1, 8) }); int k2; do k2 = Random.Next(2, f2 - 1); while (2 * k2 == f2); var h = new Crowd { Up = u2, Low = l2, Files = f2, A = u2 * k2, C = l2 * k2 }; int e = Any(Random, new[] { 3, 5, 6, 10 }), all = 40 * e, town = h.Town * e, both = h.A * e, x = h.X * e;
            Questions.Add(new Question
            {
                Concept = "A missing value when events are independent", Marks = 3, Level = 3, Ask = $"At a large school, {all} learners are asked. {town} live in town. {both} live in town and come by taxi. Living in town and coming by taxi are independent events. How many of the {all} learners come by taxi?",
                Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "doubled", Typed = () => $"{2 * both}", Help = "The two rows do not have the same number of learners." }, new Slip { Code = "exclusive", Typed = () => $"{both + all - town}", Help = "Not all the farm learners come by taxi. Use `P(A \"and\" B) = P(A) * P(B)`." } },
                Working = () => new[] { "`P(T \"and\" X) = P(T) * P(X)`", $"`{both}/{all} = {town}/{all} * x/{all}`", $"`x = ({both} * {all})/{town} = {x}`" },
                Show = () => Put(h, false, new[] { $"{both}", "", "?", "", $"{town}", $"{all - town}", "?", "", $"{all}" }, "Independent means that the share of taxi learners is the same in both rows.", $"{both}/{all} = {town}/{all} * x/{all}", e),
                Prove = () => Put(h, true, new[] { $"{both}", $"{town - both}", $"{x - both}", $"{all - town - x + both}", $"{town}", $"{all - town}", $"{x}", $"{all - x}", $"{all}" }, $"Here every learner in the yard stands for {e} learners. The fences are in line.", $"{both}/{town} = {x}/{all} = {new Fraction(x, all)}")
            });
            Questions.Add(new Question
            {
                Concept = "Mutually exclusive or independent", Marks = 2, Level = 3, Ask = "`P(A) = 0,4` and `P(B) = 0,3`. Can `A` and `B` be mutually exclusive and independent at the same time?",
                Options = new[] { "No. Mutually exclusive gives `P(A \"and\" B) = 0`, but independent gives `P(A \"and\" B) = 0,12`", "Yes. Both words mean that the events have nothing to do with each other", "Yes. In both cases `P(A \"and\" B) = 0,12`", "No. Mutually exclusive events must add up to 1, and `0,4 + 0,3 = 0,7`" },
                Why = "`P(A \"and\" B)` cannot be 0 and 0,12 at the same time. If mutually exclusive events are both possible, they are always dependent.",
                Slips = { new Slip { Option = 1, Code = "exclusive-same-as-independent", Help = "If `A` happens and the events are mutually exclusive, what do you know about `B`?" }, new Slip { Option = 2, Code = "exclusive-product", Help = "How many learners stand in the cell of both events when they are mutually exclusive?" }, new Slip { Option = 3, Code = "exclusive-complementary", Help = "Only complementary events add up to 1." } },
                Show = () => { var z = new Crowd { Up = 2, Low = 2, Files = 10, A = 6, C = 6 }; Put(z, false, new[] { "?", "", "", "", "", "", "", "", "" }, "Think of the cell where both events happen. How many learners are there if the events are mutually exclusive? And if they are independent?", "P(A \"and\" B) = ?"); }
            });
        }
    }
}
