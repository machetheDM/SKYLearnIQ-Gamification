using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, factors that affect resistance, as "recreate the graph". A third of the marks on this topic are an investigation with a
    /// graph or a table (see docs/natural-sciences-grade-9-plan.md): name the variables, read the graph, write the conclusion. The
    /// learner gets a finished graph of resistance against length, or against thickness, chooses the wire that makes the same graph,
    /// measures it with an ohmmeter, and then says what the investigation shows, as the papers ask.
    /// </summary>
    public class Ns9ResistanceGraph : Experiment, IGrade9
    {
        public const int Stuff = 0, Thick = 1, Long = 2, Count = 3;
        public static readonly double[] Resistivity = { 1.1e-6, 4.9e-7 }, Diameter = { 0.3, 0.6 }, Length = { 0.3, 1.0 };      // Ω·m; mm; m
        static readonly string[] StuffWords = { "Nichrome", "Constantan" }, ThickWords = { "Thin wire, 0,3 mm", "Thick wire, 0,6 mm" }, LongWords = { "Short wire, 30 cm", "Long wire, 100 cm" };
        static readonly string[] Kinds = { "resistance against length", "resistance against thickness" };
        public static readonly string[] Independents = { "The length of the wire", "The thickness of the wire", "The resistance of the wire", "The kind of metal" };
        public static readonly string[] Conclusions =
        {
            "The longer the wire, the larger its resistance", "The longer the wire, the smaller its resistance",
            "The thicker the wire, the smaller its resistance", "The thicker the wire, the larger its resistance"
        };

        /// <summary>One wire, and the graph it makes.</summary>
        public class Setup
        {
            public readonly int[] Set; public readonly int Kind;
            public Setup(int kind, int[] set) { Kind = kind; Set = (int[])set.Clone(); }
            static double Ohms(double rho, double metres, double mm) => rho * metres / (Math.PI * mm * mm / 4 * 1e-6);
            /// <summary>The resistance at a length in cm, or at a thickness in mm.</summary>
            public double R(double x) => Kind == 0 ? Ohms(Resistivity[Set[Stuff]], x / 100, Diameter[Set[Thick]]) : Ohms(Resistivity[Set[Stuff]], Length[Set[Long]], x);
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 120; i++) { double x = From(Kind) + (To(Kind) - From(Kind)) * i / 120; yield return (x, R(x)); } }
            public bool Same(Setup o) => Math.Abs(R(50) - o.R(50)) < 1e-9;
            public static double From(int kind) => kind == 0 ? 0 : 0.2; public static double To(int kind) => kind == 0 ? 100 : 1;
        }

        class Round { public int Kind; public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Shape plank, marks, wire, clips, leads; Prop meter; Sign ohms, card, where; LabChoice stuff, thick, length, independent, conclusion, look; LabChoice[] settings;

        public override string Id => "ns9-resistance-graph";
        public override string Title => "Recreate the graph: what changes the resistance of a wire?";
        public override string Topic => "Resistance";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "You get the graph of an investigation. Find the wire that makes the same graph, then name the variable that was changed and write the conclusion.";
        public override string[] Method => new[]
        {
            "Read the names of the axes. What was changed, and what was measured?",
            "Choose the wire. Only the free settings can change. The others are given.",
            "Measure and draw. Your graph is the dark line. It must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting and measure again.",
            "When the graphs match, choose the independent variable and the conclusion, and record."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The one that you change: length, or thickness"), ("Dependent", "The resistance of the wire"), ("Controlled", "The kind of metal, the temperature, and the length or the thickness, whichever you don't change") };
        public override string[] Safety => new[] { "A wire can get hot when a current goes through it. Switch off between readings.", "Keep the wire straight and hold the clips by their plastic." };
        public override string Model => "The ohmmeter measures the resistance directly. The wire stays at the same temperature, and the clips and leads have no resistance. In a real investigation the points lie a little above and below the line.";
        public override string[] DataSheet => new[] { "Resistance is measured in ohm (Ω)", "Factors that affect resistance: the kind of metal, its length, its thickness and its temperature" };

        Round Make(int kind, params int[] free) => new Round { Kind = kind, Target = new[] { Random.Next(2), Random.Next(2), Random.Next(2) }, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };

        protected override void Build()
        {
            plank = Scene.Shape("E8C48A").Boxes(new[] { (new V3(-3.85, 0.25, -0.05), new V3(-1.15, 0.62, 0.05)) });
            marks = Scene.Shape("334155", 1, true).Strips(Enumerable.Range(0, 11).Select(i => (new V3(-3.75 + 0.25 * i, 0.25, -0.06), new V3(-3.75 + 0.25 * i, i % 5 == 0 ? 0.43 : 0.36, -0.06))), 0.016, new V3(0, 0, -1));
            foreach (int i in new[] { 0, 5, 10 }) { var s = Scene.Label(i * 10 + (i == 10 ? " cm" : ""), -3.75 + 0.25 * i, 0.12, -0.06, 0.1); s.Card = false; s.Pixels = 11; numbers.Add(s); }
            wire = Scene.Shape("9CA3AF"); clips = Scene.Shape("DC2626"); leads = Scene.Shape("1F2937");
            meter = Scene.Add("Meter", -2.45, 1.05, 0.1); meter.Scale = 0.72; ohms = Scene.Display(meter, "Display", 0.235);
            card = Scene.Label("", -2.5, 2.95, 0.3, 0.15); card.Pixels = 12; where = Scene.Label("", 0, 0.88, -0.1, 0.12); where.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.95, -0.9, -0.3, 3.4) };
            stuff = Choice("stuff", "Kind of metal", StuffWords, Chosen); thick = Choice("thick", "Thickness", ThickWords, Chosen); length = Choice("length", "Length", LongWords, Chosen); settings = new[] { stuff, thick, length };
            var draw = Button("draw", "Measure and draw", Draw, true); draw.Text = () => running ? "Measuring…" : "Measure and draw";
            independent = Choice("independent", "The independent variable is …", Independents); conclusion = Choice("conclusion", "The conclusion is …", Conclusions);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The wire" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            settings[Stuff].Visible = () => !running && !now.Matched; settings[Thick].Visible = () => !running && !now.Matched && now.Kind == 0; settings[Long].Visible = () => !running && !now.Matched && now.Kind == 1;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running; independent.Visible = conclusion.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Independent variable"), new Column("Conclusion") }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(0, Stuff)); rounds.Add(Make(1, Long)); rounds.Add(Make(0, Thick)); rounds.Add(Make(1, Stuff, Long)); rounds.Add(Make(0, Stuff, Thick));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1) + ", " + Kinds[rounds[i].Kind];
            Open(rounds[0]); Ask();
        }
        readonly List<Sign> numbers = new List<Sign>();

        void Open(Round q)
        {
            now = q; running = false; clock = 0; independent.Index = conclusion.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            if (q.Kind == 0) board.Axes("Length of the wire (cm)", "Resistance (Ω)", 0, 104, 0, 17, 20, 2); else board.Axes("Thickness of the wire (mm)", "Resistance (Ω)", 0, 1.04, 0, 37, 0.2, 5);
            board.Given(0, "B45309", "", new Setup(q.Kind, q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Setup(q.Kind, q.Mine).Curve()); clock = 1; board.Seen = Setup.To(q.Kind); } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Choose the independent variable and the conclusion, and record."
                : $"{q.Title}. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, then measure." : $"Choose the {string.Join(" and the ", free.Select(i => settings[i].Label.ToLowerInvariant()))}, then measure.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0); if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Setup(now.Kind, now.Mine).Curve()); clock = 0; running = true;
            Message = now.Kind == 0 ? "The clip slides along the wire. Does your dark line stay inside the pale line?" : "One wire after another goes into the clips, each a little thicker. Does your dark line stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Setup(now.Kind, now.Target); var got = new Setup(now.Kind, now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Choose the independent variable and the conclusion, and record.";
        }

        /// <summary>A hint about what to read on the graph. It never names the setting to choose.</summary>
        public static string Hint(Setup want, Setup got)
        {
            double x = want.Kind == 0 ? 100 : 0.2; string at = want.Kind == 0 ? "At 100 cm" : "At 0,2 mm"; bool more = want.R(x) > got.R(x);
            return $"{at} the given wire has {Num(want.R(x), 1)} Ω and yours has {Num(got.R(x), 1)} Ω. You need a wire with {(more ? "more" : "less")} resistance. What gives a wire {(more ? "more" : "less")} resistance?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { int kind = Random.Next(2); var q = Make(kind, Stuff, kind == 0 ? Thick : Long); q.Title = "Graph " + (rounds.Count + 1) + ", " + Kinds[kind]; rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (independent.Index < 0 || conclusion.Index < 0) { Message = "Choose the independent variable and the conclusion first."; return null; }
            if (independent.Index != now.Kind) { Message = independent.Index == 2 ? "The resistance is what was measured. That is the dependent variable." : "The independent variable is the one that was changed on purpose. It stands on the axis at the bottom of the graph."; return null; }
            if (conclusion.Index != now.Kind * 2) { Message = conclusion.Index / 2 != now.Kind ? "The conclusion must be about the variable that was changed in this graph." : now.Kind == 0 ? "Follow the line to the right. Does the resistance go up or down?" : "Follow the curve to the right, to thicker wires. Does the resistance go up or down?"; return null; }
            var row = new Cell[] { now.Title, Independents[now.Kind], Conclusions[now.Kind * 2] }; now.Finished = true; independent.Index = conclusion.Index = -1; Message = "Recorded. " + Conclusions[now.Kind * 2] + ". Go on to the next graph.";
            return row;
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt / 4; if (clock >= 1) { clock = 1; Finish(); } }
            double from = Setup.From(now.Kind), to = Setup.To(now.Kind), x = from + (to - from) * clock; if (running) board.Seen = x;
            string Word(int i, string[] words, string name) => now.Mine[i] >= 0 ? words[now.Mine[i]] : name + ": ?";
            card.Text = now.Kind == 0 ? $"{Word(Stuff, StuffWords, "Metal")}\n{Word(Thick, ThickWords, "Thickness")}" : $"{Word(Stuff, StuffWords, "Metal")}\n{Word(Long, LongWords, "Length")}";
            bool live = running || now.Matched, known = now.Mine.All(m => m >= 0);
            if (!live) x = now.Kind == 0 ? 60 : 0.5; else if (now.Kind == 1) x = Math.Round(x, 1);
            double cm = now.Kind == 0 ? x : 100 * Length[Math.Max(0, now.Mine[Long])], mm = now.Kind == 1 ? x : Diameter[Math.Max(0, now.Mine[Thick])];
            double left = -3.75, end = left + 2.5 * cm / 100, y = 0.7; int metal = Math.Max(0, now.Mine[Stuff]);
            string key = $"{Math.Round(end, 3)} {mm} {metal}"; if (key != laid)
            {
                laid = key; wire.Colour = metal == 0 ? "8A8F98" : "C08457"; wire.Tube(new[] { new V3(left - 0.05, y, -0.02), new V3(now.Kind == 0 ? left + 2.55 : end + 0.05, y, -0.02) }, 0.012 + 0.04 * mm, 10);
                clips.Boxes(new[] { left, end }.Select(c => (new V3(c - 0.05, y - 0.07, -0.1), new V3(c + 0.05, y + 0.07, 0.06))));
                leads.Tubes(new[] { ("Plus", left), ("Minus", end) }.Select(c => { var a = meter.Anchor(c.Item1); double side = c.Item1 == "Plus" ? -0.55 : 0.55; return (IList<V3>)new[] { a, a + new V3(0, 0.14, 0), a + new V3(side * 0.7, 0.12, 0), new V3(a.X + side, 1.5, 0.05), new V3((a.X + side + c.Item2) / 2, 1.1, 0), new V3(c.Item2, y + 0.05, -0.02) }; }), 0.022, 7);
            }
            ohms.Text = known && live ? Fix1(new Setup(now.Kind, now.Mine).R(x)) + " Ω" : "-- Ω"; where.Text = now.Kind == 0 ? Num(cm, 0) + " cm" : Num(mm, 1) + " mm thick"; where.At = new V3((left + end) / 2, y + 0.2, -0.1);
            bool beside = board.ShowsBeside; foreach (var s in new[] { plank, marks, wire, clips, leads }) s.Visible = beside; meter.Visible = ohms.Visible = card.Visible = where.Visible = beside; foreach (var s in numbers) s.Visible = beside;
            board.Step(dt, running);
        }
        string laid = "";
        static string Fix1(double v) { string s = Num(v, 1); return s.Contains(",") ? s : s + ",0"; }

        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running; public int GraphKind => now.Kind;

        void Ask()
        {
            Questions.Add(Ns9Ask.Pick("The investigative question", 2, "Learners measure the resistance of wires with the same length and made of the same metal, but with different thicknesses. Which is the best investigative question?",
                "A good question names the independent and the dependent variable: one mark for each.",
                "How does the thickness of a wire affect its resistance?", ("How does the length of a wire affect its resistance?", "wrong-variable", "The length was kept the same."), ("Is a thick wire better than a thin one?", "no-variables", "\"Better\" can't be measured. Name what was measured."), ("How does an ohmmeter work?", "apparatus", "The question is about the wire, not about the instrument.")));
            Questions.Add(Ns9Ask.Table("Variables", 3, "Learners measure the resistance of a wire at different lengths. Say what kind of variable each one is.", "You change the independent variable, measure the dependent variable and keep the controlled variables the same.",
                new[] { "In the investigation", "Variable" }, new[] { "The length of the wire | [0]", "The resistance of the wire | [1]", "The thickness of the wire | [2]" },
                Ns9Ask.Trend("The learners changed this one on purpose.", 0, "independent", "dependent", "controlled"), Ns9Ask.Trend("The learners measured this one.", 1, "independent", "dependent", "controlled"), Ns9Ask.Trend("This one must stay the same, or the test isn't fair.", 2, "independent", "dependent", "controlled")));
            double per = Random.Next(2, 7), a = 10 * Random.Next(2, 5), k = Random.Next(2, 4), r = per * a / 10;
            Questions.Add(Ns9Ask.Number("Reading the pattern", 2, $"A graph of resistance against length is a straight line through 0. A wire of {Num(a)} cm has a resistance of {Num(r)} Ω. What is the resistance of {Num(a * k)} cm of the same wire?", r * k, "Ω",
                new[] { $"{Num(a * k)} cm is {Num(k)} times as long as {Num(a)} cm.", $"{Num(r)} × {Num(k)} = {Num(r * k)} Ω" }, (r / k, "inverse", "A longer wire has more resistance, not less."), (r + a * k - a, "added", "The line goes through 0, so if the length doubles, the resistance doubles."), (r, "same", "The length changed, so the resistance changes too.")));
            Questions.Add(Ns9Ask.Pick("Why length matters", 2, "Why does a longer wire have more resistance?", "A resistor opposes the current. In a longer wire the electrons meet more metal particles on the way.",
                "The electrons must pass more metal particles, so the current is opposed more", ("The electrons get tired and stop", "electrons-tired", "Electrons don't get tired. Think about what they meet on the way."), ("A longer wire has more space for the current", "space", "That is a reason for a thicker wire, and it has less resistance."), ("The cells are further away from the bulb", "distance", "The distance from the cells doesn't matter. What is inside the wire?")));
            Questions.Add(Ns9Ask.Pick("Choosing a wire", 2, "The cables in the walls of a house must carry a current without getting hot. Which wire is best?", "A thick wire has less resistance than a thin one, and copper has less resistance than nichrome. So little energy is lost as heat.",
                "Thick copper wire", ("Thin copper wire", "thin", "A thin wire has more resistance, so it gets hotter."), ("Thick nichrome wire", "nichrome", "Nichrome has a high resistance. It is used in heaters and toasters."), ("Thin nichrome wire", "nichrome", "That wire has the most resistance of the four. It would glow.")));
            Questions.Add(Ns9Ask.Many("Factors that affect resistance", 3, "Choose every factor that affects the resistance of a wire.", "Kind of metal, length, thickness and temperature affect resistance. The colour of the plastic does nothing.",
                new[] { "The kind of metal", "The length", "The temperature" }, ("The colour of its plastic cover", "colour", "The plastic is on the outside. The current goes through the metal."), ("The direction in which it points", "direction", "A wire has the same resistance in every direction.")));
        }
    }
}
