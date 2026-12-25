using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Learners stand in rope rings on a sports field: a Venn diagram that one can count. The learner taps the parts that belong to
    /// an event. A part is named by a number: 1 for the first ring, 2 for the second and 4 for the third, added together. 1 unit is 1 m.
    /// </summary>
    public class VennField : MathsActivity
    {
        const string One = "2563EB", Two = "DC2626", Three = "059669", Lit = "FACC15";
        static readonly string[] Inks = { One, Two, Three }, Pale = { "7DB4FF", "F87171", "4ADE9C" };
        static readonly (double x, double z, double r)[] Pair = { (-2.5, 0, 4.3), (2.5, 0, 4.3) }, Apart = { (-4.35, 0, 3.9), (4.35, 0, 3.9) }, Trio = { (-2.35, 1.75, 4.0), (2.35, 1.75, 4.0), (0, -2.25, 4.0) };

        /// <summary>The rings, their names, and how many learners stand in each part.</summary>
        class Ground { public (double x, double z, double r)[] Rings; public string[] Letters, Names; public int[] Many; public int All => Many.Sum(); public int Of(Func<int, bool> want) => Many.Where((_, m) => want(m)).Sum(); }
        /// <summary>One event to shade.</summary>
        class Round { public Ground On; public string Event, Words, After; public Func<int, bool> Want; }

        Round[] rounds; int round;
        Ground ground; readonly bool[] lit = new bool[8]; bool balloons, asked, solving; string[] numbers = new string[8]; string formula = "";
        readonly Shape[] parts = new Shape[8], ropes = new Shape[3]; readonly Sign[] counts = new Sign[8], names = new Sign[3]; Sign outside;
        readonly List<ProbabilityPerson> people = new List<ProbabilityPerson>(); readonly List<int> where = new List<int>(); readonly Prop[] strings = new Prop[26];
        double x0, x1, z0, z1;

        public override string Id => "venn-field";
        public override string Title => "Rings on the sports field";
        public override string Topic => MathsTopic.Probability;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Tap the parts of a Venn diagram that belong to an event, and find out why `P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`.";
        public override string[] Method => new[]
        {
            "Read the event. It is a rule about one learner who is chosen at random.",
            "Tap every part of the field where a learner makes the event true. Tap again to undo.",
            "Press Record these readings to check it. The scene shows the probability.",
            "Do at least four rounds. Then answer the questions."
        };
        public override string Model => "Every learner on the field has the same chance to be chosen. The rings show only who belongs to what. Their size means nothing.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`" };

        protected override void Build()
        {
            Scene.Room = "ProbabilityField";
            for (int m = 0; m < 8; m++)
            {
                int me = m; parts[m] = Scene.Shape("FFFFFF", 0.1, true); parts[m].Tap = "part" + m; var b = Button("part" + m, "A part of the field", () => { if (solving) return; lit[me] = !lit[me]; Changed(); }); b.InScene = true; b.Visible = () => parts[me].Visible;
                counts[m] = Scene.Label("", 0, 0.05, 0); counts[m].Pixels = 15;
            }
            for (int i = 0; i < 3; i++) { ropes[i] = Scene.Shape(Inks[i]); names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 15; names[i].Colour = Inks[i]; }
            outside = Scene.Label("", 0, 0, 0); outside.Pixels = 14; outside.Colour = "334155";
            for (int i = 0; i < 30; i++) people.Add(new ProbabilityPerson(Scene, i));
            for (int i = 0; i < strings.Length; i++) { strings[i] = Scene.Add("ProbabilityBalloon"); strings[i].Visible = false; }

            Button("next", "Next round", () => { round = Math.Min(round + 1, rounds.Length - 1); Task(); }, true).Visible = () => asked && round < rounds.Length - 1 && Kept;
            Button("back", "Back to the round", Task, true).Visible = () => !asked;
            Button("clear", "Clear the field", () => { Clear(); Changed(); }).Visible = () => asked && !Kept;
            Read("In the yellow parts", () => numbers.All(n => n == "?" || string.IsNullOrEmpty(n)) || Shown == null ? "?" : $"{Shown} of {ground.All} learners");
            Formula = () => formula != "" ? formula : $"`P(\"yellow\") = {Shown ?? 0}/{ground.All}`";
            Table.Columns = new[] { new Column("Event"), new Column("Learners", "", 0), new Column("On the field", "", 0), new Column("Probability") }; Table.Needed = 4;
            MakeRounds(); Task(); Ask();
        }

        /// <summary>This round is in the table. A learner may delete a row and do the round again.</summary>
        bool Kept => Table.Rows.Any(r => r[0].Text == $"`{rounds[round].Event}`");
        int? Shown => numbers.Any(n => n != "") && !hidden ? ground.Of(m => lit[m]) : (int?)null;
        bool hidden;

        // ---- the rounds
        void MakeRounds()
        {
            int N(int a, int b) => Random.Next(a, b + 1);
            var clubs = new Ground { Rings = Pair, Letters = new[] { "S", "C" }, Names = new[] { "S: soccer", "C: choir" } };
            do { clubs.Many = new[] { N(3, 6), N(4, 8), N(3, 7), N(3, 5) }; } while (clubs.All != 20 && clubs.All != 24 || clubs.Many[1] == clubs.Many[2]);
            var grades = new Ground { Rings = Apart, Letters = new[] { "A", "B" }, Names = new[] { "A: in Grade 10", "B: in Grade 12" } };
            do { grades.Many = new[] { N(3, 6), N(5, 9), N(5, 9), 0 }; } while (grades.All != 20 || grades.Many[1] == grades.Many[2]);
            var three = new Ground { Rings = Trio, Letters = new[] { "S", "C", "D" }, Names = new[] { "S: soccer", "C: choir", "D: drama" } };
            do { three.Many = new[] { N(3, 5), N(3, 5), N(3, 5), N(2, 3), N(3, 5), N(2, 3), N(2, 3), N(1, 3) }; } while (three.All != 25 && three.All != 30);
            Round Make(Ground on, string e, string words, Func<int, bool> want, string after) => new Round { On = on, Event = e, Words = words, Want = want, After = after };
            int s = clubs.Of(m => m % 2 == 1), c = clubs.Of(m => m >= 2), both = clubs.Many[3];
            rounds = new[]
            {
                Make(clubs, "S \"and\" C", "the learner plays soccer and sings in the choir", m => m == 3, "Right. \"And\" means that both are true for the same learner."),
                Make(clubs, "S \"or\" C", "the learner plays soccer or sings in the choir", m => m > 0, $"Look at the balloons: blue for soccer, red for choir. There are {s} + {c} = {s + c} balloons, but only {s + c - both} learners. The {both} learners in the middle hold two, so take {both} away once."),
                Random.Next(2) == 0 ? Make(clubs, "\"not\" S", "the learner does not play soccer", m => m % 2 == 0, "Right. Everyone is either in S or not in S, so P(S) + P(not S) = 1. These two events are complementary.") : Make(clubs, "\"not\" C", "the learner does not sing in the choir", m => m < 2, "Right. Everyone is either in C or not in C, so P(C) + P(not C) = 1. These two events are complementary."),
                Make(grades, "A \"and\" B", "the learner is in Grade 10 and in Grade 12", m => m == 3, "Right. Nobody can be in both, so the probability is 0. These events are mutually exclusive. Only then is P(A or B) = P(A) + P(B)."),
                Random.Next(2) == 0 ? Make(three, "\"at least two clubs\"", "the learner is in at least two of the three clubs", m => Rings(m) >= 2, "Right. \"At least two\" means two or three clubs.") : Make(three, "\"exactly one club\"", "the learner is in exactly one of the three clubs", m => Rings(m) == 1, "Right. \"Exactly one\" leaves out the learners who are in two or three clubs."),
                Random.Next(2) == 0 ? Make(three, "S \"and\" C \"but not\" D", "the learner is in soccer and in the choir, but not in drama", m => m == 3, "Right. The learners in the middle are in drama too, so they don't count.") : Make(three, "\"not\" (S \"or\" C)", "the learner is not in soccer or the choir", m => (m & 3) == 0, "Right. The learners who do only drama belong to this event too.")
            };
        }
        static int Rings(int m) => (m & 1) + (m >> 1 & 1) + (m >> 2 & 1);

        void Task()
        {
            var r = rounds[round]; asked = true; solving = hidden = false; Clear(); Lay(r.On); Count(); formula = "";
            if (Kept) { for (int m = 0; m < 8; m++) lit[m] = Exists(m) && r.Want(m); Done(); } else Message = $"Round {round + 1}. Shade the event `{r.Event}`: {r.Words}.";
        }

        /// <summary>The field after a round is right: the event has its name and its probability.</summary>
        void Done()
        {
            var r = rounds[round]; int n = r.On.Of(r.Want), all = r.On.All; solving = true; Message = r.After;
            if (r.Event == "S \"or\" C") { balloons = true; formula = $"`P(S \"or\" C) = col({Pale[0]} ; {r.On.Of(m => (m & 1) > 0)}/{all}) + col({Pale[1]} ; {r.On.Of(m => (m & 2) > 0)}/{all}) - {r.On.Many[3]}/{all} = {n}/{all}`"; }
            else formula = r.Event.StartsWith("\"at") || r.Event.StartsWith("\"ex") ? $"`P({r.Event}) = {n}/{all}`" : $"`P({r.Event}) = {n}/{all}{(n == 0 ? " = 0" : "")}`";
        }

        protected override Cell[] Measure()
        {
            var r = rounds[round];
            if (!asked) { Message = "Go back to the round first."; return null; }
            if (Kept) { Message = round < rounds.Length - 1 ? "This round is recorded already. Press Next round." : "All the rounds are recorded. Go to the questions."; return null; }
            int wrong = Enumerable.Range(0, 8).Where(m => Exists(m) && lit[m] != r.Want(m)).DefaultIfEmpty(-1).First();
            if (wrong >= 0) { Message = $"Not yet. Look at {Who(wrong)}. Is the event `{r.Event}` true for them?{(lit[wrong] ? " You shaded their part." : " You did not shade their part.")}"; return null; }
            Done(); int n = r.On.Of(r.Want), all = r.On.All; var p = new Fraction(n, all);
            return new Cell[] { $"`{r.Event}`", n, all, n == 0 ? "`0`" : $"`{n}/{all}{(p.Low < all ? $" = {p}" : "")}`" };
        }

        string Who(int m)
        {
            string[] w = ground.Names.Select(n => n.Substring(3)).ToArray(); var on = w.Where((_, i) => (m >> i & 1) > 0).ToArray();
            string all = ground.Letters[0] == "A" ? "of the learners" : "of them"; if (m == 0) return "the learners outside the rings";
            return on.Length == 1 ? (ground.Letters[0] == "A" ? $"the learners {on[0]}" : $"the learners who do only {on[0]}") : on.Length == w.Length && w.Length == 3 ? "the learners who do all three" : $"the learners who do both {on[0]} and {on[1]}" + (w.Length == 3 ? $", but not {w.First(x => !on.Contains(x))}" : "");
        }

        // ---- the field
        bool Exists(int m) => ground.Rings == Trio || m < 3 || m == 3 && ground.Rings == Pair;
        void Clear() { for (int m = 0; m < 8; m++) lit[m] = false; balloons = false; }
        void Count() { for (int m = 0; m < 8; m++) numbers[m] = Exists(m) ? $"{ground.Many[m]}" : ""; }
        void Changed() { if (asked) Message = $"Round {round + 1}. Shade the event `{rounds[round].Event}`: {rounds[round].Words}."; }

        int Inside(double x, double z) { int m = 0; for (int i = 0; i < ground.Rings.Length; i++) { var (a, b, r) = ground.Rings[i]; if ((x - a) * (x - a) + (z - b) * (z - b) < r * r) m |= 1 << i; } return m; }
        double Room(double x, double z) => ground.Rings.Select(c => Math.Abs(Math.Sqrt((x - c.x) * (x - c.x) + (z - c.z) * (z - c.z)) - c.r)).Concat(new[] { x - x0, x1 - x, z - z0, z1 - z }).Min();

        void Lay(Ground g, bool crowd = true)
        {
            ground = g; x1 = g.Rings == Apart ? 9 : g.Rings == Trio ? 7.9 : 8.3; x0 = -x1; z0 = g.Rings == Trio ? -6.9 : -5.2; z1 = g.Rings == Trio ? 6.4 : 5.2; if (g.Rings == Apart) { z0 = -4.7; z1 = 4.7; }
            for (int m = 0; m < 8; m++) { parts[m].Visible = Exists(m); if (Exists(m)) Area(parts[m], m); }
            for (int i = 0; i < 3; i++)
            {
                bool any = i < g.Rings.Length; ropes[i].Visible = names[i].Visible = any; if (!any) continue; var (x, z, r) = g.Rings[i];
                ropes[i].Tube(Enumerable.Range(0, 49).Select(k => new V3(x + r * Math.Cos(k * Math.PI / 24), 0.08, z + r * Math.Sin(k * Math.PI / 24))).ToArray(), 0.085, 6);
                double way = (g.Rings == Trio ? (i == 0 ? 152 : i == 1 ? 28 : -28) : g.Rings == Pair ? (i == 0 ? 128 : 52) : 90) * Math.PI / 180; names[i].Text = "`" + g.Letters[i] + "`" + g.Names[i].Substring(1);
                double off = g.Rings == Trio ? 1.1 : 0; names[i].At = new V3(x + r * Math.Cos(way) + Math.Sign(Math.Cos(way)) * off, 0.1, z + r * Math.Sin(way) + (g.Rings == Trio && i < 2 ? 0.4 : 0));
            }
            // People stand far from each other, from the ropes, and from the number of their part. A person hides the grass behind them, so their middle on the screen is a little further away.
            var stand = new List<V3>(); where.Clear();
            for (int m = 0; m < 8; m++)
            {
                counts[m].Text = ""; if (!Exists(m)) continue; var spots = new List<(double x, double z, double room)>();
                for (double x = x0 + 0.5; x <= x1 - 0.5; x += 0.3) for (double z = z0 + 0.3; z <= z1 - 0.9; z += 0.3) if (Inside(x, z) == m && Inside(x, z + 0.5) == m) { double room = Math.Min(Room(x, z), Room(x, z + 0.5)); if (room > 0.42) spots.Add((x, z, room)); }
                var middle = m == 0 ? spots.OrderByDescending(s => s.x * 0.6 - s.z).First() : spots.OrderByDescending(s => Math.Min(s.room, 2.2) - 0.05 * Math.Abs(s.x)).First(); counts[m].At = new V3(middle.x, 0.1, middle.z + 0.45);
                var here = new List<(double x, double z)> { (middle.x, middle.z) };
                for (int k = 0; k < g.Many[m] && spots.Count > 0; k++)
                {
                    var best = spots.OrderByDescending(s => Math.Min(here.Skip(1).Select(h => Gap(h, s)).DefaultIfEmpty(9).Min(), Math.Min(1.7, Gap(here[0], s) * 1.0)) + 0.25 * Math.Min(1, s.room)).First();
                    here.Add((best.x, best.z)); stand.Add(new V3(best.x, 0, best.z)); where.Add(m);
                }
            }
            for (int i = 0; i < people.Count; i++)
            {
                bool any = crowd && i < stand.Count; people[i].Prop.Visible = any; if (!any) continue; int m = where[i];
                if (people[i].Goal.Length > 0) people[i].Go(stand[i]); else people[i].Stand(stand[i]);
                people[i].Shirt = m == 0 ? "E2E8F0" : m == 7 ? "7C3AED" : Rings(m) == 1 ? Inks[m == 1 ? 0 : m == 2 ? 1 : 2] : m == 3 ? "A21CAF" : m == 5 ? "0891B2" : "B45309";
            }
        }
        static double Gap((double x, double z) a, (double x, double z, double room) b) => Math.Sqrt(Math.Pow(a.x - b.x, 2) + 0.75 * Math.Pow(a.z - b.z, 2));

        /// <summary>The flat surface of one part: thin strips from left to right, cut where the ropes are.</summary>
        void Area(Shape shape, int part)
        {
            var cuts = new SortedSet<double> { z0, z1 }; var rings = ground.Rings;
            for (int i = 0; i < rings.Length; i++) { var (x, z, r) = rings[i]; for (int k = 0; k <= 30; k++) cuts.Add(z - r * Math.Cos(k * Math.PI / 30)); for (int j = 0; j < i; j++) { var (u, v, s) = rings[j]; double d2 = (u - x) * (u - x) + (v - z) * (v - z), d = Math.Sqrt(d2); if (d < 2 * r) { double h = Math.Sqrt(r * r - d2 / 4); foreach (int e in new[] { -1, 1 }) cuts.Add((z + v) / 2 + e * h * (u - x) / d); } } }
            var at = new List<V3>(); var tri = new List<int>(); var levels = cuts.Where(c => c >= z0 && c <= z1).ToArray();
            for (int i = 1; i < levels.Length; i++)
            {
                double a = levels[i - 1], b = levels[i], mid = (a + b) / 2; if (b - a < 1e-6) continue;
                var edges = new List<Func<double, double>> { _ => x0, _ => x1 };
                foreach (var (x, z, r) in rings) if (Math.Abs(mid - z) < r) foreach (int s in new[] { -1, 1 }) edges.Add(q => x + s * Math.Sqrt(Math.Max(0, r * r - (q - z) * (q - z))));
                var from = edges.OrderBy(e => e(mid)).ToArray();
                for (int k = 1; k < from.Length; k++) if (Inside((from[k - 1](mid) + from[k](mid)) / 2, mid) == part) { int n = at.Count; at.AddRange(new[] { new V3(from[k - 1](a), 0.03, a), new V3(from[k](a), 0.03, a), new V3(from[k](b), 0.03, b), new V3(from[k - 1](b), 0.03, b) }); tri.AddRange(new[] { n, n + 3, n + 2, n, n + 2, n + 1 }); }
            }
            shape.Set(at, tri);
        }

        protected override void Tick(double dt)
        {
            Fit(Scene, Box(x0, x1, 0, 0, z0, z1).Concat(new[] { new V3(x0, 1.3, z1 - 1), new V3(x1, 1.3, z1 - 1) }), 0, 60, 58, 54, 4);
            for (int m = 0; m < 8; m++)
            {
                parts[m].Colour = lit[m] ? Lit : m == 0 ? "FFFFFF" : "F1F5F9"; parts[m].Alpha = lit[m] ? 0.72 : m == 0 ? 0.08 : 0.22;
                counts[m].Text = numbers[m] ?? ""; counts[m].Visible = parts[m].Visible && counts[m].Text != "";
            }
            int used = 0;
            for (int i = 0; i < people.Count; i++)
            {
                var p = people[i]; if (!p.Prop.Visible) continue; int m = where[i]; p.Jump = lit[m] && !hidden ? 0.28 : 0; p.Step(dt);
                if (balloons) for (int k = 0; k < 2; k++) if ((m >> k & 1) > 0 && used < strings.Length) { var s = strings[used++]; s.At = p.Prop.At + new V3(k == 0 ? -0.36 : 0.36, 0.72, 0); s.Turn = new V3(0, 0, k == 0 ? 10 : -10); s["Balloon"].Colour = Inks[k]; s.Visible = true; }
            }
            for (int i = used; i < strings.Length; i++) strings[i].Visible = false;
        }

        // ---- the questions. Show and Prove put other learners on the field, and the button Back to the round returns.
        /// <summary>Lays out rings for a question. The labels are what the learner may know, from part number to text.</summary>
        void Put(Ground g, bool crowd, Func<int, string> label, string say, string form = "`P = ?`")
        { asked = false; Clear(); Lay(g, crowd); hidden = !crowd; for (int m = 0; m < 8; m++) numbers[m] = Exists(m) ? label(m) : ""; formula = form; solving = false; Message = say; }

        void Ask()
        {
            string Dec(int n, int all) => Num((double)n / all, 4); int N(int a, int b) => Random.Next(a, b + 1);
            Ground Two(int none, int a, int b, int both, bool apart = false) => new Ground { Rings = apart ? Apart : Pair, Letters = new[] { "A", "B" }, Names = new[] { "A ", "B " }, Many = new[] { none, a, b, both } };

            Questions.Add(new Question
            {
                Concept = "Mutually exclusive and complementary", Marks = 2, Level = 1, Ask = "`A` and `B` are mutually exclusive events. Choose every statement that must be true.",
                Options = new[] { "`A` and `B` cannot happen at the same time", "`P(A \"or\" B) = P(A) + P(B)`", "`P(A) + P(B) = 1`", "`P(A \"and\" B) = P(A) * P(B)`" }, Rights = new[] { 0, 1 },
                Why = "Nothing is in both, so `P(A \"and\" B) = 0`, and there is nothing to take away in `P(A \"or\" B)`. `P(A) + P(B) = 1` is true only when `A` and `B` are complementary: then one of them must happen.",
                Slips = { new Slip { Option = 2, Code = "exclusive-for-complementary", Help = "Look at the learners outside both rings. Is it certain that `A` or `B` happens?" }, new Slip { Option = 3, Code = "exclusive-for-independent", Help = "That is the rule for independent events. What is `P(A \"and\" B)` when nobody is in both rings?" } },
                Show = () => Put(Two(5, 8, 7, 0, true), true, _ => "", "These rings do not touch. Which learners are in A, in B, and in neither?"),
                Prove = () => Put(Two(5, 8, 7, 0, true), true, m => m == 0 ? "5" : m == 1 ? "8" : "7", "Nobody is in both rings. The 5 learners outside show that P(A) + P(B) is less than 1.", "`P(A \"or\" B) = 8/20 + 7/20 = 15/20`")
            });

            int oa, ob, ab; do { oa = N(3, 8); ob = N(3, 8); ab = N(2, 5); } while (oa == ob || oa + ob + ab > 17 || oa + ob + ab < 11 || oa == ab || ob == ab); int un = oa + ob + ab;
            var add = Two(20 - un, oa, ob, ab);
            Questions.Add(new Question
            {
                Concept = "The addition rule", Marks = 2, Level = 2, Ask = $"For two events, `P(A) = {Dec(oa + ab, 20)}`, `P(B) = {Dec(ob + ab, 20)}` and `P(A \"and\" B) = {Dec(ab, 20)}`. Calculate `P(A \"or\" B)`.",
                Reply = Reply.Exact(Dec(un, 20)),
                Slips = { new Slip { Code = "forgot-both", Typed = () => Dec(un + ab, 20), Help = "You counted the learners in both rings twice." }, new Slip { Code = "only-one", Typed = () => Dec(oa + ob, 20), Help = "The learners in both rings are in `A \"or\" B` too. Count them once." } },
                Working = () => new[] { "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`", $"`= {Dec(oa + ab, 20)} + {Dec(ob + ab, 20)} - {Dec(ab, 20)}`", $"`= {Dec(un, 20)}`" },
                Show = () => { Put(add, false, m => m == 3 ? $"`{Dec(ab, 20)}`" : "?", "How many times do you count the yellow part when you add P(A) and P(B)?"); lit[3] = true; },
                Prove = () => { Put(add, true, m => $"{add.Many[m]}", $"There are 20 learners, and {un} of them are in the yellow parts.", $"`P(A \"or\" B) = {un}/20 = {Dec(un, 20)}`"); for (int m = 1; m < 4; m++) lit[m] = true; }
            });

            int ea, eb; do { ea = N(4, 9); eb = N(4, 9); } while (ea == eb || ea + eb > 17); var apart = Two(20 - ea - eb, ea, eb, 0, true);
            Questions.Add(new Question
            {
                Concept = "Mutually exclusive: a missing probability", Marks = 2, Level = 2, Ask = $"`A` and `B` are mutually exclusive. `P(A) = {Dec(ea, 20)}` and `P(A \"or\" B) = {Dec(ea + eb, 20)}`. Calculate `P(B)`.",
                Reply = Reply.Exact(Dec(eb, 20)), Slips = { new Slip { Code = "added", Typed = () => Dec(2 * ea + eb, 20), Help = "`P(A \"or\" B)` already contains `P(A)`." }, new Slip { Code = "complement", Typed = () => Dec(20 - ea, 20), Help = "Mutually exclusive does not mean complementary. Some learners may be in neither ring." } },
                Working = () => new[] { "`P(A \"or\" B) = P(A) + P(B)`, because `P(A \"and\" B) = 0`", $"`{Dec(ea + eb, 20)} = {Dec(ea, 20)} + P(B)`", $"`P(B) = {Dec(eb, 20)}`" },
                Show = () => { Put(apart, false, m => m == 1 ? $"`{Dec(ea, 20)}`" : "?", "The two yellow rings together are A or B. One ring is known."); lit[1] = lit[2] = true; },
                Prove = () => { Put(apart, true, m => $"{apart.Many[m]}", $"{eb} of the 20 learners are in B.", $"`P(B) = {eb}/20 = {Dec(eb, 20)}`"); lit[2] = true; }
            });

            int f, q; do { f = N(2, 4); q = N(1, 3); } while (4 * f == 5 * q || f * q > 8); int inA = 4 * f, inB = 5 * q, inBoth = f * q; var free = Two(20 - inA - inB + inBoth, inA - inBoth, inB - inBoth, inBoth);
            Questions.Add(new Question
            {
                Concept = "Independent events and the addition rule", Marks = 3, Level = 2, Ask = $"`A` and `B` are independent events with `P(A) = {Dec(inA, 20)}` and `P(B) = {Dec(inB, 20)}`. Calculate `P(A \"or\" B)`.",
                Reply = Reply.Exact(Dec(inA + inB - inBoth, 20)),
                Slips =
                {
                    new Slip { Code = "independent-as-exclusive", Typed = () => Dec(inA + inB, 20), Help = "Independent events can happen together. First calculate `P(A \"and\" B)`." },
                    new Slip { Code = "found-and", Typed = () => Dec(inBoth, 20), Help = "That is `P(A \"and\" B)`. Now use the addition rule." }
                },
                Working = () => new[] { $"`P(A \"and\" B) = P(A) * P(B) = {Dec(inA, 20)} * {Dec(inB, 20)} = {Dec(inBoth, 20)}`", $"`P(A \"or\" B) = {Dec(inA, 20)} + {Dec(inB, 20)} - {Dec(inBoth, 20)}`", $"`= {Dec(inA + inB - inBoth, 20)}`" },
                Show = () => { Put(free, false, _ => "?", "Find the yellow part first. Which rule do independent events give you for it?"); lit[3] = true; },
                Prove = () => { Put(free, true, m => $"{free.Many[m]}", $"{inA} of all 20 learners are in A. Of the {inB} learners in B, {inBoth} are in A. That is the same share, so A and B are independent.", $"`{inBoth}/{inB} = {inA}/20 = {new Fraction(inA, 20)}`"); for (int m = 1; m < 4; m++) lit[m] = true; }
            });

            var kinds = new (string words, Func<int, bool> want, string why, string slipWords, Func<int, bool> slip, string help)[]
            {
                ("the choir or drama, but not soccer", m => m != 0 && (m & 1) == 0, "Three parts belong to it: only `C`, only `D`, and `C` with `D` outside `S`.", "only-one", m => m == 2 || m == 4, "Can a learner be in the choir and in drama, and not in soccer?"),
                ("exactly two of the three clubs", m => Rings(m) == 2, "Three parts lie in exactly two rings. The middle part lies in three.", "middle-too", m => Rings(m) >= 2, "The learners in the middle are in three clubs."),
                ("soccer and at least one other club", m => (m & 1) > 0 && Rings(m) >= 2, "Inside `S`, every part belongs to it except only soccer.", "left-middle", m => (m & 1) > 0 && Rings(m) == 2, "\"At least one other\" may also be two others.")
            };
            var kind = Any(Random, kinds); var draw = new Ground { Rings = Trio, Letters = new[] { "S", "C", "D" }, Names = new[] { "S: soccer", "C: choir", "D: drama" }, Many = new[] { 4, 5, 4, 3, 5, 2, 2, 2 } };
            Questions.Add(new Question
            {
                Concept = "Shade an event of three clubs", Marks = 2, Level = 2, Ask = $"Press Show me first. Then tap the parts of the field where a learner is in {kind.words}. Check your drawing.",
                Check = () =>
                {
                    if (ground != draw) return Verdict.Unread("Press Show me in the scene first."); var on = Enumerable.Range(0, 8); int bad = on.Count(m => lit[m] != kind.want(m));
                    return bad == 0 ? Verdict.Right() : on.All(m => lit[m] == kind.slip(m)) ? Verdict.Wrong(kind.slipWords, kind.help, 0.5) : Verdict.Wrong(on.Any(m => lit[m] && !kind.want(m)) ? "part-too-many" : "part-missing", on.Any(m => lit[m] && !kind.want(m)) ? "One of your parts does not belong. Choose one learner in each yellow part, and test the words on them." : "There is another part where the words are true.", bad == 1 ? 0.5 : 0);
                },
                Solve = () => { if (ground != draw) Put(draw, true, _ => "", ""); for (int m = 0; m < 8; m++) lit[m] = kind.want(m); }, Why = kind.why,
                Show = () => Put(draw, true, _ => "", "Tap the parts that belong to the event."),
                Prove = () => { Put(draw, true, m => $"{draw.Many[m]}", "The learners who jump are the ones in the event."); for (int m = 0; m < 8; m++) lit[m] = kind.want(m); formula = $"`P = {draw.Of(kind.want)}/{draw.All}`"; }
            });

            // Three clubs with an unknown number in the middle.
            var big = new Ground { Rings = Trio, Letters = new[] { "S", "C", "D" }, Names = draw.Names, Many = new int[8] }; int x, sc, sd, cd, s1, c1, d1;
            do { x = N(3, 9); sc = N(2, 9); sd = N(2, 9); cd = N(2, 9); s1 = N(8, 24); c1 = N(8, 24); d1 = N(8, 24); big.Many = new[] { N(5, 15), s1, c1, sc, d1, sd, cd, x }; } while (big.All % 10 != 0 || big.All < 80 || big.All > 120 || new[] { sc, sd, cd }.Distinct().Count() < 3);
            int S = s1 + sc + sd + x, C = c1 + sc + cd + x, D = d1 + sd + cd + x, all = big.All, none = big.Many[0], two = sc + sd + cd;
            string Ex(int k, int c) => Sum((c, "x"), (k, "")); Question middle;
            string[] LabelsX() => new[] { $"{none}", $"`{Ex(S - sc - sd - 2 * x, 1)}`", $"`{Ex(C - sc - cd - 2 * x, 1)}`", $"`{sc + x} - x`", $"`{Ex(D - sd - cd - 2 * x, 1)}`", $"`{sd + x} - x`", $"`{cd + x} - x`", "`x`" };
            Questions.Add(middle = new Question
            {
                Concept = "Three events with an unknown", Marks = 3, Level = 3,
                Ask = $"A school asks {all} learners about their clubs. {S} play soccer, {C} sing in the choir and {D} do drama. {sc + x} do soccer and choir, {sd + x} do soccer and drama, and {cd + x} do choir and drama. {none} do none of the three. `x` learners do all three. Calculate `x`.",
                Reply = Reply.Exact(x.ToString()), Slips = { new Slip { Code = "forgot-none", Typed = () => $"{x + none}", Help = $"Not all {all} learners are in the rings. {none} of them stand outside." } },
                Working = () => new[] { $"Only two clubs: `{sc + x} - x`, `{sd + x} - x` and `{cd + x} - x`", $"Only soccer: `{S} - ({sc + x} - x) - ({sd + x} - x) - x = {LabelsX()[1].Trim('`')}`. In the same way only choir is `{LabelsX()[2].Trim('`')}`, and only drama is `{LabelsX()[4].Trim('`')}`", $"All the parts together: `{none + S + C + D - two - 3 * x} + x = {all}`", $"`x = {x}`" },
                Show = () => { Put(big, false, m => m == 7 ? "`x`" : m == 0 ? $"{none}" : "?", $"Start in the middle. {sc + x} learners do soccer and choir, and x of them also do drama. How many are left?"); lit[7] = true; },
                Prove = () => Put(big, false, m => $"{big.Many[m]}", $"All the parts together make {all} learners.", $"`x = {x}`")
            });
            Questions.Add(new Question
            {
                Concept = "At least two of three", Marks = 2, Level = 2, Ask = $"One of these {all} learners is chosen at random. Use your `x`. What is the probability that this learner is in at least two of the three clubs?",
                Reply = Reply.Exact(new Fraction(two + x, all), rounded: 2),
                Slips = { new Slip { Code = "exactly-two", Typed = () => $"{two}/{all}", Help = "At least two means two or three." }, new Slip { Code = "middle-three-times", Typed = () => $"{two + 3 * x}/{all}", Help = "You counted the learners in the middle three times." } },
                Follow = () => middle.Closed && middle.Got == 0 && middle.TypedValue is double w && w == Math.Floor(w) && w > 0 && w < Math.Min(sc, Math.Min(sd, cd)) + x ? Reply.Exact(new Fraction(two + 3 * x - 2 * (int)w, all), rounded: 2) : null,
                Working = () => new[] { $"`({sc + x} - {x}) + ({sd + x} - {x}) + ({cd + x} - {x}) + {x} = {two + x}`", $"`P = {two + x}/{all}{(new Fraction(two + x, all).Low < all ? $" = {new Fraction(two + x, all)}" : "")}`" },
                Show = () => { Put(big, false, m => "?", "The yellow parts lie in two or three rings. You know the numbers now."); for (int m = 0; m < 8; m++) lit[m] = Rings(m) >= 2; },
                Prove = () => { Put(big, false, m => $"{big.Many[m]}", $"{sc} + {sd} + {cd} + {x} = {two + x} of the {all} learners.", $"`P = {two + x}/{all}`"); for (int m = 0; m < 8; m++) lit[m] = Rings(m) >= 2; }
            });
        }
    }
}
