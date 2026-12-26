using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A vertical tower TF and two observers, P and Q, on level ground. The learner moves Qhawe, chooses which of the four triangles
    /// to use first, and goes to the next one through the common side. The tower stands at the origin, and 1 unit is 10 m.
    /// </summary>
    public class TowerTwoObservers : MathsActivity
    {
        const string Blue = "1D4ED8", Pink = "BE185D", Amber = "B45309", Purple = "7C3AED", Found = "047857"; const double M = 0.1;
        static readonly string[] Triangles = { "TFP", "TFQ", "PFQ", "TPQ" }, Colours = { Blue, Pink, Amber, Purple }, Rules = { "sin, cos or tan", "Sine rule", "Cosine rule", "Area rule" };
        static readonly string[] Sides = { "TF", "PF", "QF", "PQ", "TP", "TQ" }, Angles = { "TPF", "TQF", "PFQ", "FPQ", "FQP", "PTQ", "TPQ", "TQP" };
        const int Ratio = 0, Sine = 1, Cosine = 2, Area = 3;

        /// <summary>One triangle on the way to the answer: which rule fits it, what it needs, and the side that it gives.</summary>
        class Leg { public string Tri, Find, Rule; public int Fits; public string[] Needs; public Func<double> Value; public Func<string> Work; }
        class Job { public string Say, Find; public string[] Given; public Leg[] Steps; }

        // ---- the figure, in metres and degrees. P and Q stand at a direction from the foot F.
        double high, pf, qf, toP, angle;
        V3 T => new V3(0, high * M, 0); V3 F => V3.Zero; V3 P => On(pf, toP); V3 Q => On(qf, toP + angle);
        static V3 On(double far, double way) => new V3(far * M * Cos(way), 0, far * M * Sin(way));
        V3 At(char c) => c == 'T' ? T : c == 'F' ? F : c == 'P' ? P : Q;
        /// <summary>A side in metres, or the angle at the middle letter in degrees.</summary>
        double True(string part)
        {
            if (part.Length == 2) return (At(part[0]) - At(part[1])).Length / M;
            V3 u = (At(part[0]) - At(part[1])).Unit, v = (At(part[2]) - At(part[1])).Unit; return Math.Acos(Math.Max(-1, Math.Min(1, V3.Dot(u, v)))) * 180 / Math.PI;
        }
        static string Sign(string part) => part.Length == 2 ? part : $"{part[0]} hat({part[1]}) {part[2]}";
        static string Tri(string t) => $"`tri {t}`";
        static bool In(string part, string tri) => part.Length == 2 ? part.All(c => tri.Contains(c)) : part.All(c => tri.Contains(c));

        Job[] jobs; int round; double startQ; readonly Dictionary<string, double> known = new Dictionary<string, double>(); readonly List<Leg> used = new List<Leg>(); Leg now; string strip = "", result = "";
        bool asking, corners, straight; Dictionary<string, string> marks = new Dictionary<string, string>();
        TrigonometrySpace space; readonly Shape[] fills = new Shape[4]; readonly Dictionary<string, TrigonometrySpace.Line> edges = new Dictionary<string, TrigonometrySpace.Line>(); readonly Dictionary<string, TrigonometrySpace.Arc> arcs = new Dictionary<string, TrigonometrySpace.Arc>(); readonly Dictionary<string, TrigonometrySpace.Tag> tags = new Dictionary<string, TrigonometrySpace.Tag>();
        readonly Shape[] dots = new Shape[4]; Prop tower, palesa, qhawe; Handle grip; LabChoice triangle, rule, view; LabSlider around, away; string key = "";

        public override string Id => "tower-two-observers";
        public override string Title => "A tower and two observers";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Palesa and Qhawe measure a tower from two places on level ground. Find lengths in three dimensions, one triangle at a time.";
        public override string[] Method => new[]
        {
            "Move Qhawe: drag the red grip, or use the sliders. Watch the angles of elevation.",
            "Choose a triangle and look straight at it. Which triangles are vertical, and which one is horizontal?",
            "In Jobs 2 to 4, start with the triangle in which you know enough. Then choose the rule that fits it.",
            "The answer is a side that belongs to the next triangle too. Use it there, until you have what the job asks."
        };
        public override string Model => "The ground is perfectly level, and all angles are measured at the ground itself. A real theodolite stands about 1,5 m high, and a surveyor adds that height. The people are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "In any `tri ABC`: `a/(sin A) = b/(sin B) = c/(sin C)`", "`a^2 = b^2 + c^2 - 2bc cos A`", "Area of `tri ABC = 1/2 ab sin C`" };

        protected override void Build()
        {
            Scene.Room = "TrigonometryPlain"; space = new TrigonometrySpace(Scene); high = 5 * Random.Next(7, 11); pf = 5 * Random.Next(10, 15); toP = 205; angle = 5 * Random.Next(17, 25); do startQ = 5 * Random.Next(8, 17); while (Math.Abs(startQ - pf) < 11); qf = startQ;
            tower = Scene.Add("TrigonometryTower"); palesa = Scene.Add("TrigonometryObserver"); qhawe = Scene.Add("TrigonometryObserver"); palesa["Shirt"].Colour = "3B82F6"; qhawe["Shirt"].Colour = "EC4899"; palesa.Scale = qhawe.Scale = 0.85;
            for (int i = 0; i < 4; i++) fills[i] = Scene.Shape(Colours[i], 0.1, true);
            foreach (var s in Sides) { edges[s] = space.Edge(s == "TF" ? "DC2626" : "334155", 2.4); tags[s] = space.Name(); }
            foreach (var a in Angles) { arcs[a] = space.Angle(Colours[Array.FindIndex(Triangles, t => In(a, t))]); tags[a] = space.Name(); tags[a].On = arcs[a]; }
            foreach (var a in new[] { "TFP", "TFQ" }) arcs[a] = space.Angle(a == "TFP" ? Blue : Pink, true);
            for (int i = 0; i < 4; i++) { dots[i] = Scene.Shape(Ink, 1, true).Ball(1, 12); tags["TFPQ"[i].ToString()] = space.Name("TFPQ"[i].ToString()); }
            grip = Scene.Handle("qhawe", "Qhawe", Q, p => { if (!Free) return; double far = Math.Sqrt(p.X * p.X + p.Z * p.Z) / M, way = Turn(p.X, p.Z) - toP; if (way < -90) way += 360; if (way > 220) way -= 360; around.Set(way); away.Set(far); }); grip.Face = V3.Up; grip.Pixels = 8;

            triangle = Choice("triangle", "Which triangle do you use now?", Triangles.Select(Tri).ToArray(), PickTriangle); triangle.Index = -1; triangle.Visible = () => !asking;
            rule = Choice("rule", "Which rule fits this triangle?", Rules, PickRule); rule.Index = -1; rule.Visible = () => !asking && now != null;
            view = Choice("view", "Look", new[] { "At the whole scene", "Straight at my triangle", "From above" }, () => { if (view.Index == 1 && triangle.Index < 0) Message = "Choose a triangle first."; }); view.Visible = () => !asking;
            around = Slider("around", "Qhawe walks around the tower", 60, 130, 5, angle, "", () => { angle = around.Value; Moved(); }); around.Format = v => $"place {Num((v - 55) / 5)}"; away = Slider("away", "Qhawe walks away from the tower", 40, 80, 5, qf, "", () => { qf = away.Value; Moved(); }); away.Format = v => $"place {Num((v - 35) / 5)}";
            around.Visible = away.Visible = () => !asking && Free;
            Button("again", "Start this job again", Begin).Visible = () => !asking && round > 0 && used.Count > 0 && Table.Rows.Count == round;
            Button("next", "Next job", () => { round++; away.Set(starts[round].far); around.Set(starts[round].way); Begin(); }, true).Visible = () => !asking && Table.Rows.Count > round && round < 3;
            Button("back", "Back to the jobs", () => { asking = corners = straight = false; toP = 205; high = home.high; pf = home.pf; Begin(); }, true).Visible = () => asking; home = (high, pf);
            starts = Enumerable.Range(0, 4).Select(_ => { double far; do far = 5 * Random.Next(8, 17); while (Math.Abs(far - pf) < 6); return (far, 5.0 * Random.Next(14, 25)); }).ToArray();      // Qhawe starts each job at another place
            Formula = () => strip; Read("Find", () => asking ? "?" : round == 0 ? "equal angles" : $"`{jobs[round].Find}`"); Read("Your triangle", () => triangle.Index < 0 ? "none yet" : triangle.Index < 2 ? "vertical" : triangle.Index == 2 ? "horizontal" : "slanting");
            Table.Columns = new[] { new Column("Job", "", 0), new Column("Triangles, in order"), new Column("Common side"), new Column("Result") }; Table.Needed = 4; Table.MaxRows = 4;
            MakeJobs(); Begin(); Ask();
        }
        (double high, double pf) home; (double far, double way)[] starts;

        // ---- the jobs
        double K(string part) => known[part]; string N(string part) => Num(K(part), 1); string Deg(string part) => Num(K(part), 1) + "°"; static double Arcs(double v) => Math.Acos(v) * 180 / Math.PI;
        void MakeJobs()
        {
            Leg ByTan(string t, string foot) => new Leg { Tri = t, Fits = Ratio, Find = foot, Needs = new[] { "TF", $"T{foot[0]}F" }, Rule = $"tan T hat({foot[0]}) F = (TF)/({foot})", Value = () => K("TF") / Tan(K($"T{foot[0]}F")), Work = () => $"`tan {Deg($"T{foot[0]}F")} = {N("TF")}/({foot})`" };
            jobs = new[]
            {
                new Job { Say = "Job 1. T is the top of the tower. Move Qhawe until he sees T at the same angle of elevation as Palesa. Then record.", Find = "QF", Given = new string[0], Steps = new Leg[0] },
                new Job { Say = "Job 2. How far apart are P and Q? They know the height of the tower, both angles of elevation, and `P hat(F) Q` on the ground. Move Qhawe if you like. Then choose the first triangle.", Find = "PQ", Given = new[] { "TF", "TPF", "TQF", "PFQ" }, Steps = new[]
                {
                    ByTan("TFP", "PF"), ByTan("TFQ", "QF"),
                    new Leg { Tri = "PFQ", Fits = Cosine, Find = "PQ", Needs = new[] { "PF", "QF", "PFQ" }, Rule = "PQ^2 = PF^2 + QF^2 - 2 * PF * QF cos P hat(F) Q", Value = () => Math.Sqrt(K("PF") * K("PF") + K("QF") * K("QF") - 2 * K("PF") * K("QF") * Cos(K("PFQ"))), Work = () => $"`PQ^2 = {N("PF")}^2 + {N("QF")}^2 - 2 * {N("PF")} * {N("QF")} cos {Deg("PFQ")}`" }
                } },
                new Job { Say = "Job 3. A fence around the tower keeps everyone out. They measured PQ, two angles on the ground, and the angle of elevation at P. How high is the tower?", Find = "TF", Given = new[] { "PQ", "FPQ", "FQP", "TPF" }, Steps = new[]
                {
                    new Leg { Tri = "PFQ", Fits = Sine, Find = "PF", Needs = new[] { "PQ", "FPQ", "FQP" }, Rule = "(PF)/(sin F hat(Q) P) = (PQ)/(sin P hat(F) Q)", Value = () => K("PQ") * Sin(K("FQP")) / Sin(180 - K("FPQ") - K("FQP")), Work = () => $"`P hat(F) Q = 180° - {Deg("FPQ")} - {Deg("FQP")} = {Num(180 - K("FPQ") - K("FQP"), 1)}°`, and `(PF)/(sin {Deg("FQP")}) = {N("PQ")}/(sin {Num(180 - K("FPQ") - K("FQP"), 1)}°)`" },
                    new Leg { Tri = "TFP", Fits = Ratio, Find = "TF", Needs = new[] { "PF", "TPF" }, Rule = "tan T hat(P) F = (TF)/(PF)", Value = () => K("PF") * Tan(K("TPF")), Work = () => $"`tan {Deg("TPF")} = (TF)/{N("PF")}`" }
                } },
                new Job { Say = "Job 4. A laser at P measured the slanting distance TP. They also know PQ, `T hat(P) Q`, and the angle of elevation at Q. How high is the tower?", Find = "TF", Given = new[] { "TP", "PQ", "TPQ", "TQF" }, Steps = new[]
                {
                    new Leg { Tri = "TPQ", Fits = Cosine, Find = "TQ", Needs = new[] { "TP", "PQ", "TPQ" }, Rule = "TQ^2 = TP^2 + PQ^2 - 2 * TP * PQ cos T hat(P) Q", Value = () => Math.Sqrt(K("TP") * K("TP") + K("PQ") * K("PQ") - 2 * K("TP") * K("PQ") * Cos(K("TPQ"))), Work = () => $"`TQ^2 = {N("TP")}^2 + {N("PQ")}^2 - 2 * {N("TP")} * {N("PQ")} cos {Deg("TPQ")}`" },
                    new Leg { Tri = "TFQ", Fits = Ratio, Find = "TF", Needs = new[] { "TQ", "TQF" }, Rule = "sin T hat(Q) F = (TF)/(TQ)", Value = () => K("TQ") * Sin(K("TQF")), Work = () => $"`sin {Deg("TQF")} = (TF)/{N("TQ")}`" }
                } }
            };
        }
        /// <summary>Qhawe may walk until the first triangle is used.</summary>
        bool Free => used.Count == 0 && Table.Rows.Count == round;
        bool Done => round > 0 && used.Count == jobs[round].Steps.Length;

        void Begin()
        {
            used.Clear(); now = null; result = ""; rule.Index = triangle.Index = -1; view.Index = 0; qf = away.Value; angle = around.Value; Measured();
            Message = Table.Rows.Count > 3 ? "All four jobs are done. Answer the questions." : Table.Rows.Count > round ? "This job is recorded. Press Next job." : jobs[round].Say;
        }
        void Moved() { if (!Free) return; now = null; rule.Index = -1; Measured(); }
        /// <summary>What the observers measured, to one decimal place.</summary>
        void Measured()
        {
            known.Clear(); foreach (var g in jobs[round].Given) known[g] = Math.Round(True(g), 1);
            strip = round == 0 ? $"`T hat(P) F = {Num(True("TPF"), 1)}°`, `T hat(Q) F = {Num(True("TQF"), 1)}°`" : $"Find `{jobs[round].Find}`";
        }
        static string Position(string t) => t == "PFQ" ? $"{Tri(t)} is horizontal: it lies on the ground." : t == "TPQ" ? $"{Tri(t)} is slanting. It has no right angle at F, because F is not one of its corners." : $"{Tri(t)} is vertical, with a right angle at F. Look straight at it to see that it is 90°.";
        static string List(IList<string> all) => all.Count < 2 ? string.Concat(all) : string.Join(", ", all.Take(all.Count - 1)) + " and " + all[all.Count - 1];

        void PickTriangle()
        {
            if (triangle.Index < 0 || asking) return; string t = Triangles[triangle.Index]; rule.Index = -1; now = null;
            if (round == 0 || Table.Rows.Count > round) { Message = Position(t); return; } if (Done) { Message = $"You have `{jobs[round].Find}`. Record it."; return; }
            if (used.Any(s => s.Tri == t)) { Message = $"You have used {Tri(t)} already. Which other triangle has the side `{used[used.Count - 1].Find}` too?"; return; }
            var have = known.Keys.Where(k => In(k, t)).Select(k => $"`{Sign(k)}`").ToList(); if (t[1] == 'F' && t[0] == 'T') have.Insert(0, "the right angle at F"); var step = jobs[round].Steps.FirstOrDefault(s => s.Tri == t && s.Needs.All(known.ContainsKey));
            if (step == null) { Message = $"{Position(t)} Here you know only {(have.Count == 0 ? "the names of the corners" : List(have))}. You need three parts, and at least one side."; return; }
            now = step; strip = $"{Tri(t)}: find `{step.Find}`"; Message = $"{Tri(t)} has enough: you know {List(have)}. Which rule gives `{step.Find}`?";
        }

        void PickRule()
        {
            if (rule.Index < 0 || now == null || asking) return; int r = rule.Index; bool square = now.Fits == Ratio;
            bool also = square && r == Sine;   // the sine rule is right in a triangle with a right angle too
            if (r == now.Fits || also)
            {
                double v = now.Value(); known[now.Find] = v; used.Add(now); strip = $"`{now.Rule}`"; result = $"`{now.Find} = {Num(v, 1)}` m"; string work = (also ? "The sine rule works here too. Because `sin 90° = 1`, one ratio is shorter: " : "") + $"{now.Work()}, so {result}. "; var next = jobs[round].Steps.FirstOrDefault(s => !used.Contains(s) && s.Needs.Contains(now.Find)); string side = now.Find; now = null;
                Message = work + (next == null ? "Record it." : $"`{side}` is a common side: {Tri(next.Tri)} has it too. Choose the next triangle."); return;
            }
            Message = r == Area ? $"The area rule gives an area. You need the side `{now.Find}`." : r == Ratio ? $"{Tri(now.Tri)} has no right angle, so these ratios don't work in it." : r == Sine ? "The sine rule needs a side and the angle opposite it. You don't have such a pair here." : "The cosine rule needs two sides and the angle between them, or three sides. You have only one side here.";
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the jobs first."; return null; } if (Table.Rows.Count > round) { Message = round < 3 ? "This job is recorded. Press Next job." : "All four jobs are recorded. Answer the questions."; return null; }
            if (round == 0)
            {
                if (Math.Abs(pf - qf) > 1e-6) { Message = $"Not yet. Qhawe's angle is {(qf < pf ? "larger" : "smaller")} than Palesa's. Must he walk towards the tower, or away from it?"; return null; }
                Message = "The angles are equal, so QF = PF. He can stand anywhere on the circle around F through P. Press Next job."; return new Cell[] { 1, "`tri TFP`, `tri TFQ`", "`TF`", $"`QF = PF = {Num(pf)}` m" };
            }
            if (!Done) { Message = $"You don't have `{jobs[round].Find}` yet. Choose a triangle, and then a rule that fits it."; return null; }
            Message = round < 3 ? "Recorded. Press Next job." : "All four jobs are done. Answer the questions."; return new Cell[] { round + 1, string.Join(", ", used.Select(s => Tri(s.Tri))), string.Join(", ", used.Take(used.Count - 1).Select(s => $"`{s.Find}`")), result };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            string t = triangle.Index < 0 ? "" : Triangles[triangle.Index]; bool flat = !asking && view.Index == 2, alone = flat || (asking ? straight : view.Index == 1) && t != ""; if (flat) t = "PFQ";
            if (alone) { var (yaw, pitch) = TrigonometrySpace.Straight(At(t[0]), At(t[1]), At(t[2])); space.See(t.Select(At).ToArray(), yaw, pitch, bottom: 90, side: 70); }
            else if (!asking && Free) space.See(new[] { T, F, P + P.Unit * 0.6, On(80, toP + 60), On(80, toP + 130) }, -20, 17); else space.See(new[] { T, F, P + P.Unit * 0.6, Q + Q.Unit * 0.6 }, asking ? -12 : -20, 17);
            tower["Mast"].Scale = new V3(1, high * M, 1); tower["Head"].Move = new V3(0, high * M, 0); palesa.At = P; palesa.Turn = new V3(0, 180 - toP, 0); qhawe.At = Q; qhawe.Turn = new V3(0, 180 - toP - angle, 0); palesa.Visible = !alone || t.Contains('P'); qhawe.Visible = !alone || t.Contains('Q');
            grip.At = Q; grip.Visible = !asking && Free && (!alone || flat); double px = Scene.Pixel; V3 middle = (T + F + P + Q) * 0.25;
            for (int i = 0; i < 4; i++)
            {
                char c = "TFPQ"[i]; bool seen = !alone || t.Contains(c); var tag = tags[c.ToString()]; tag.At = At(c); tag.From = alone ? (At(t[0]) + At(t[1]) + At(t[2])) * (1 / 3.0) : c == 'F' ? T : middle; tag.Visible = seen; dots[i].At = At(c); dots[i].Scale = V3.One * (4 * px); dots[i].Visible = seen && !(c == 'Q' && grip.Visible);
                fills[i].Visible = !alone || t == Triangles[i]; fills[i].Alpha = t == Triangles[i] ? 0.42 : i == 2 ? 0.2 : 0.05;
            }
            foreach (var s in Sides)
            {
                var e = edges[s]; e.A = At(s[0]); e.B = At(s[1]); bool mine = t != "" && In(s, t); e.Visible = !alone || mine; e.Pixels = mine ? 3.6 : 2.2; e.Colour = mine ? Colours[Array.IndexOf(Triangles, t)] : s == "TF" ? "DC2626" : "334155";
                var tag = tags[s]; string text = Label(s); tag.Text = text; tag.Visible = e.Visible; tag.Colour = asking || text.Contains("?") ? Ink : used.Any(u => u.Find == s) ? Found : Ink; tag.At = (e.A + e.B) * 0.5; tag.From = alone ? At(t.First(c => !s.Contains(c))) : s == "PQ" ? F : s == "TF" ? P : s.Contains('P') ? Q : P;
            }
            foreach (var a in arcs)
            {
                bool square = a.Value.Right; a.Value.V = At(a.Key[1]); a.Value.A = At(a.Key[0]); a.Value.B = At(a.Key[2]); string text = square ? "" : Label(a.Key); bool seen = !alone || In(a.Key, t);
                a.Value.Visible = seen && (square ? !asking || corners : text != ""); if (square) continue; tags[a.Key].Text = text; tags[a.Key].Visible = seen; tags[a.Key].Colour = a.Value.Colour;
            }
            space.Update(); string k = $"{high} {pf} {qf} {toP} {angle}"; if (k == key) return; key = k;
            for (int i = 0; i < 4; i++) { V3 a = At(Triangles[i][0]), b = At(Triangles[i][1]), c = At(Triangles[i][2]); fills[i].Set(i == 2 ? new[] { a + V3.Up * 0.02, b + V3.Up * 0.02, c + V3.Up * 0.02 } : new[] { a, b, c }, new[] { 0, 1, 2 }); }
        }
        /// <summary>What stands at a side or an angle now.</summary>
        string Label(string part)
        {
            if (asking) return marks.TryGetValue(part, out var m) ? m : ""; if (round == 0) return part == "TPF" || part == "TQF" ? $"{Num(True(part), 1)}°" : "";
            return known.ContainsKey(part) ? part.Length == 2 ? $"{N(part)} m" : Deg(part) : part == jobs[round].Find ? "?" : "";
        }

        // ---- the questions
        /// <summary>Puts the figure of a question in the scene. Names are the parts and what to write there.</summary>
        Action Look(string say, (double high, double pf, double qf, double angle) shape, string tri = "", bool square = true, bool front = false, params (string part, string text)[] names) => () =>
        {
            asking = true; (high, pf, qf, angle) = shape; toP = 252 - angle / 2; now = null; triangle.Index = Array.IndexOf(Triangles, tri); corners = square; straight = front; strip = "`TF` is vertical"; marks = names.ToDictionary(n => n.part, n => n.text); Message = say;
        };
        static (string, string) D(string part, double v) => (part, part.Length == 2 ? $"{Num(v)} m" : $"{Num(v)}°");

        void Ask()
        {
            const string Scene3 = "TF is a vertical tower. F, P and Q are on level ground. ";
            var shape = (45.0, 60.0, 65.0, 5.0 * Random.Next(17, 22));
            Questions.Add(new Question
            {
                Concept = "Right angles", Marks = 2, Level = 1, Ask = Scene3 + "Which angles are right angles? Choose all of them.", Options = new[] { "`T hat(F) P`", "`T hat(F) Q`", "`P hat(F) Q`", "`T hat(P) Q`" }, Rights = new[] { 0, 1 },
                Slips = { new Slip { Option = 2, Code = "ground-angle", Help = "`P hat(F) Q` lies on the ground. It can have any size." }, new Slip { Option = 3, Code = "slanting-angle", Help = "`T hat(P) Q` lies in the slanting triangle. Nothing says that it is 90°." } },
                Why = "A vertical line makes 90° with every line on level ground through its foot. In a drawing these angles often don't look like 90°.", Show = Look("Think of a pole that stands straight up on a flat floor.", shape, "", false), Prove = Look("Look straight at `tri TFP`: the angle at F is 90°. It is the same in `tri TFQ`.", shape, "TFP", true, true)
            });
            var (know, find, first, says) = new[]
            {
                (new[] { "TF", "TPF", "PQ", "PFQ" }, "F hat(Q) P", "TFP", "It gives `PF`, the common side. Then the sine rule works in `tri PFQ`."), (new[] { "TP", "TPQ", "TQP", "TQF" }, "TF", "TPQ", "The sine rule gives `TQ`, the common side. Then `sin T hat(Q) F` gives `TF`."),
                (new[] { "PQ", "FPQ", "PFQ", "TQF" }, "TF", "PFQ", "The sine rule gives `QF`, the common side. Then `tan T hat(Q) F` gives `TF`.")
            }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Where to start", Marks = 1, Level = 2, KeepOrder = true, Ask = $"{Scene3}You know {List(know.Select(p => $"`{Sign(p)}`").ToList())}. You must find `{find}`. Which triangle do you use first?", Options = Triangles.Select(Tri).ToArray(), Right = Array.IndexOf(Triangles, first),
                Why = $"{Tri(first)} is the only one with three known parts. {says}", Show = Look("The parts that you know have names in the scene. In which triangle are there three? Count a right angle too.", shape, "", true, false, know.Select(p => (p, p.Length == 2 ? p : $"`{Sign(p)}`")).ToArray())
            });

            // The height from two angles on the ground and one angle of elevation. A learner who goes on with the rounded PF gets the same height.
            int k, x, y, e; double base1, top1; do { k = Random.Next(40, 91); x = Random.Next(35, 71); y = Random.Next(35, 71); e = Random.Next(28, 49); base1 = k * Sin(y) / Sin(x + y); top1 = base1 * Tan(e); } while (Math.Abs(x - y) < 5 || x + y < 65 || x + y > 120 || top1 < 25 || top1 > 65 || base1 > 85 || k * Sin(x) / Sin(x + y) > 85 || Fixed(Math.Round(base1, 2) * Tan(e), 2) != Fixed(top1, 2));
            var figure = (top1, base1, k * Sin(x) / Sin(x + y), 180.0 - x - y); var given = new[] { D("PQ", k), D("FPQ", x), D("FQP", y), D("TPF", e) }; double F3 = 180 - x - y;
            var ground = new Question
            {
                Concept = "The horizontal triangle", Marks = 3, Level = 2, Unit = "m", Ask = $"{Scene3}`PQ = {k}` m, `F hat(P) Q = {x}°`, `F hat(Q) P = {y}°` and `T hat(P) F = {e}°`. Calculate the length of `PF`. Round to TWO decimal places.", Reply = Reply.Rounded(base1, 2),
                Slips = { new Slip { Code = "angle-not-opposite", Typed = () => Fixed(k * Sin(x) / Sin(x + y), 2), Help = "That is `QF`. Which angle lies opposite `PF`?" }, new Slip { Code = "sine-rule-upside-down", Typed = () => Fixed(k * Sin(x + y) / Sin(y), 2), Help = "Each side is divided by the sine of its own opposite angle. Check your equation." } },
                Working = () => new[] { $"`P hat(F) Q = 180° - ({x}° + {y}°) = {Num(F3)}°`", $"`(PF)/(sin {y}°) = {k}/(sin {Num(F3)}°)`", $"`PF = ({k} sin {y}°)/(sin {Num(F3)}°) = {Fixed(base1, 2)}` m" },
                Show = Look("Three known parts are in the triangle on the ground.", figure, "", true, false, given), Prove = Look("From above you see the real shape of `tri PFQ`. `PF` lies opposite the angle at Q.", figure, "PFQ", true, true, given.Append(("PF", $"{Fixed(base1, 2)} m")).ToArray())
            };
            Questions.Add(ground);
            Questions.Add(new Question
            {
                Concept = "The vertical triangle", Marks = 2, Level = 2, Unit = "m", Ask = "Now calculate the height of the tower, `TF`. Round to TWO decimal places.", Reply = Reply.Rounded(top1, 2),
                Follow = () => ground.Closed && ground.Got == 0 && ground.TypedValue > 0 ? Reply.Rounded(ground.TypedValue * Tan(e), 2) : null,
                Slips = { new Slip { Code = "sin-for-tan", Typed = () => Fixed(base1 * Sin(e), 2), Help = "`PF` is not the hypotenuse of `tri TFP`. Where is the right angle?" }, new Slip { Code = "tan-upside-down", Typed = () => Fixed(base1 / Tan(e), 2), Help = "`TF` lies opposite the angle at P, and `PF` lies next to it." } },
                Working = () => new[] { $"In `tri TFP`: `tan {e}° = (TF)/(PF)`", $"`TF = {Fixed(base1, 2)} tan {e}° = {Fixed(top1, 2)}` m" },
                Show = Look("`PF` is the common side of the triangle on the ground and a vertical triangle.", figure, "", true, false, given), Prove = Look("Look straight at `tri TFP`: it has a right angle at F.", figure, "TFP", true, true, given.Append(("PF", $"{Fixed(base1, 2)} m")).Append(("TF", $"{Fixed(top1, 2)} m")).ToArray())
            });

            // The slanting triangle
            int a, b, c; double h, fp, fq, square2, inside; do { a = Random.Next(60, 91); b = Random.Next(60, 91); c = Random.Next(48, 77); h = Random.Next(35, 51); fp = Math.Sqrt(a * a - h * h); fq = Math.Sqrt(b * b - h * h); square2 = a * a + b * b - 2 * a * b * Cos(c); inside = (fp * fp + fq * fq - square2) / (2 * fp * fq); } while (Math.Abs(a - b) < 4 || Math.Abs(inside) > 0.95 || Arcs(inside) < 70 || Arcs(inside) > 125);
            double apart = Math.Sqrt(square2), area = 0.5 * a * b * Sin(c); var slant = (h, fp, fq, Arcs(inside)); var lines = new[] { D("TP", a), D("TQ", b), D("PTQ", c) };
            Questions.Add(new Question
            {
                Concept = "The slanting triangle", Marks = 2, Level = 2, Unit = "m", Ask = $"In another place, two straight cables join the top of a tower to the ground. `TP = {a}` m, `TQ = {b}` m and `P hat(T) Q = {c}°`. Calculate the distance `PQ`. Round to TWO decimal places.", Reply = Reply.Rounded(apart, 2),
                Slips = { new Slip { Code = "no-square-root", Typed = () => Fixed(square2, 2), Help = "That is `PQ^2`. One step is left." }, new Slip { Code = "pythagoras", Typed = () => Fixed(Math.Sqrt(a * a + b * b), 2), Help = "Pythagoras needs a right angle. The angle at T is not 90°." } },
                Working = () => new[] { $"`PQ^2 = {a}^2 + {b}^2 - 2 * {a} * {b} cos {c}°`", $"`PQ = sqrt({Num(square2, 2)}) = {Fixed(apart, 2)}` m" },
                Show = Look("The two cables and the line PQ make a slanting triangle. The rules work in every flat triangle, however it stands.", slant, "TPQ", true, false, lines), Prove = Look("This is `tri TPQ`, seen straight on.", slant, "TPQ", true, true, lines.Append(("PQ", $"{Fixed(apart, 2)} m")).ToArray())
            });
            Questions.Add(new Question
            {
                Concept = "Area of the slanting triangle", Marks = 2, Level = 2, Unit = "m²", Ask = $"Use the same cables: `TP = {a}` m, `TQ = {b}` m and `P hat(T) Q = {c}°`. Calculate the area of `tri TPQ`. Round to TWO decimal places.", Reply = Reply.Rounded(area, 2),
                Slips = { new Slip { Code = "half-missing", Typed = () => Fixed(2 * area, 2), Help = "That is the area of a parallelogram. A triangle is half of it." }, new Slip { Code = "cos-for-sin", Typed = () => Fixed(0.5 * a * b * Cos(c), 2), Help = "Which ratio of the angle does the area rule use?" } },
                Working = () => new[] { $"Area `= 1/2 * TP * TQ sin P hat(T) Q = 1/2 * {a} * {b} sin {c}°`", $"Area `= {Fixed(area, 2)}` m²" }, Show = Look("You know two sides and the angle between them.", slant, "TPQ", true, false, lines), Prove = Look("This is `tri TPQ`, seen straight on.", slant, "TPQ", true, true, lines)
            });

            bool sine = Random.Next(2) == 0; Steps steps; string ask; (string, string)[] letters; (double, double, double, double) drawn;
            if (sine)
            {
                ask = "`PQ = k`, `F hat(P) Q = x`, `F hat(Q) P = y` and `T hat(P) F = alpha`. Show that `TF = (k sin y tan alpha)/(sin(x + y))`."; letters = new[] { ("PQ", "`k`"), ("FPQ", "`x`"), ("FQP", "`y`"), ("TPF", "`alpha`") }; drawn = (45, 75 * Sin(38) / Sin(90), 75 * Sin(52) / Sin(90), 90);
                steps = new Steps { Lines = new[] { "In `tri PFQ`: `P hat(F) Q = 180° - (x + y)`", "`(PF)/(sin y) = k/(sin(180° - (x + y)))`, by the sine rule", "`PF = (k sin y)/(sin(x + y))`, because `sin(180° - theta) = sin theta`", "In `tri TFP`: `TF = PF tan alpha = (k sin y tan alpha)/(sin(x + y))`" }, Extra = new[] { "`(PF)/(sin x) = k/(sin(180° - (x + y)))`, by the sine rule", "In `tri TFP`: `TF = PF sin alpha = (k sin y sin alpha)/(sin(x + y))`" } };
            }
            else
            {
                ask = "`PQ = k`, `P hat(F) Q = theta`, and T is seen from both P and Q at the angle of elevation `alpha`. Show that `TF = (k tan alpha)/(sqrt(2 - 2cos theta))`."; letters = new[] { ("PQ", "`k`"), ("PFQ", "`theta`"), ("TPF", "`alpha`"), ("TQF", "`alpha`") }; drawn = (45, 60, 60, 95);
                steps = new Steps { Lines = new[] { "`PF = (TF)/(tan alpha)` and `QF = (TF)/(tan alpha)`, so `PF = QF`", "`k^2 = PF^2 + PF^2 - 2 * PF * PF cos theta`, by the cosine rule in `tri PFQ`", "`k^2 = PF^2 (2 - 2cos theta)`, so `PF = k/(sqrt(2 - 2cos theta))`", "In `tri TFP`: `TF = PF tan alpha = (k tan alpha)/(sqrt(2 - 2cos theta))`" }, Extra = new[] { "`k^2 = PF^2 + PF^2 - 2 * PF * PF cos alpha`, by the cosine rule in `tri PFQ`", "In `tri TFP`: `TF = PF sin alpha = (k sin alpha)/(sqrt(2 - 2cos theta))`" } };
            }
            Questions.Add(new Question
            {
                Concept = "The height as a formula", Marks = 4, Level = 3, Ask = Scene3 + ask + " Put the lines in order, and leave out the two wrong lines.", Steps = steps,
                Why = "It is the same way as with numbers. The common side `PF` is written in letters, and then it goes into the vertical triangle.", Show = Look("Which triangle has the side k? Which side does it share with a vertical triangle?", drawn, "", true, false, letters), Prove = Look("`PF` belongs to `tri PFQ` and to `tri TFP`.", drawn, "TFP", true, false, letters)
            });
        }
    }
}
