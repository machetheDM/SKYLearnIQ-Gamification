using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11 formal practical, Boyle's law, as "recreate the graph". Air is trapped in a gas syringe joined to a pressure sensor, and
    /// the syringe sits in a water bath. The learner gets a finished graph, of p against V or of p against 1/V, and sets three things
    /// to match it: how much air is trapped, the temperature of the bath, and whether the seal is tight. More air or a warmer bath
    /// raises pV, so the curve moves up and the straight line of p against 1/V gets steeper; a leaking seal lets the pressure creep
    /// towards the pressure outside, so p against 1/V no longer passes through the origin. The gas question in every Grade 11 Paper 2
    /// of 2022 to 2025 is this investigation (see docs/physical-sciences-grade-11-plan.md).
    /// </summary>
    public class RecreateBoyleGraph : Experiment, IGrade11
    {
        public const int Air = 0, Bath = 1, Leak = 2, Count = 3;
        public const double Outside = 100, Least = 10, Most = 60;      // kPa; cm³
        public static readonly double[] Trapped = { 30, 45 };          // cm³ of air at 100 kPa and 20 °C
        public static readonly double[] Celsius = { 20, 60 };
        static readonly string[] AirWords = { "30 cm³ of air at the start", "45 cm³ of air at the start" };
        static readonly string[] BathWords = { "Water bath at 20 °C", "Water bath at 60 °C" };
        static readonly string[] SealWords = { "Tight: no air gets in or out", "Leaking round the plunger" };
        static readonly string[] Kinds = { "p against V", "p against 1/V" };
        static readonly string[] Shapes = { "Pressure is inversely proportional to volume", "Pressure is directly proportional to volume", "Pressure does not depend on volume", "Pressure is proportional to the square of the volume" };
        static readonly string[] Gradients = { "pV: the same at every point while the temperature and the amount of gas stay the same", "The volume of the gas", "The temperature of the gas in °C", "The pressure outside the syringe" };

        /// <summary>One setting of the apparatus, and the graphs it makes.</summary>
        public class Setup
        {
            public readonly int[] Set;
            public Setup(int[] set) { Set = (int[])set.Clone(); }
            /// <summary>pV in kPa·cm³: the air trapped at 100 kPa and 20 °C, warmed to the bath's temperature.</summary>
            public double PV => Outside * Trapped[Set[Air]] * (Celsius[Set[Bath]] + 273) / 293;
            /// <summary>The pressure at a volume. A leak lets the pressure move part of the way to the pressure outside.</summary>
            public double P(double v) { double p = PV / v; return Set[Leak] == 1 ? p + 0.3 * (Outside - p) : p; }
            public IEnumerable<(double x, double y)> Curve(int kind)
            {
                for (int i = 0; i <= 120; i++)
                {
                    if (kind == 0) { double v = Least + (Most - Least) * i / 120; yield return (v, P(v)); }
                    else { double x = 1 / Most + (1 / Least - 1 / Most) * i / 120; yield return (x, P(1 / x)); }
                }
            }
            public bool Same(Setup o) => Enumerable.Range(0, 11).All(i => { double v = Least + (Most - Least) * i / 10; return Math.Abs(P(v) - o.P(v)) < 1e-6; });
        }

        class Round { public int Kind; public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop syringe, stand; Shape gas; Sign card, sensor; LabChoice air, bath, seal, shape, gradient, look; LabChoice[] settings;

        public override string Id => "boyle-recreate-graph";
        public override string Title => "Recreate the graph: Boyle's law";
        public override string Topic => "Ideal gases";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "You get a finished graph of the pressure of trapped air against its volume, or against 1/V. Set the amount of air, the temperature of the water bath and the seal of the syringe so that they make the same graph, and say what the graph shows.";
        public override string[] Method => new[]
        {
            "Read the graph: is it a curve or a straight line? How high does it lie? Does a straight line pass through the origin?",
            "Set the free settings. The others are given.",
            "Run it: the plunger moves slowly, and the pressure sensor gives a reading at each volume. Your graph is the dark line. It must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and run it again.",
            "When the graphs match, say what the graph shows, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The volume of the air"), ("Dependent", "The pressure of the air"), ("Controlled", "The temperature and the amount (mass) of the air") };
        public override string[] Safety => new[] { "Don't push the plunger in with force: a syringe under high pressure can shoot its plunger out.", "Wipe up spilt water from the bath at once." };
        public override string Model => "Air behaves as an ideal gas at these pressures. The plunger moves slowly, so the air stays at the temperature of the bath. A real sensor's readings scatter a little around the line.";
        public override string[] DataSheet => new[] { "p<sub>1</sub>V<sub>1</sub> = p<sub>2</sub>V<sub>2</sub> (constant n and T)", "pV = nRT, R = 8,31 J·K⁻¹·mol⁻¹", "T (K) = t (°C) + 273", "Standard pressure 101,3 kPa" };

        Round Make(int kind, params int[] free)
        {
            var t = new[] { Random.Next(2), Random.Next(2), Random.Next(2) };
            return new Round { Kind = kind, Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            const double Small = 0.8;
            syringe = Scene.Add("GasSyringe", -2.25, 1.75 * Small, 0); syringe.Scale = Small; stand = Scene.Add("SyringeStand", -2.25 + 1.07 * Small, 0, 0); stand.Scale = Small;
            gas = Scene.Shape("EAF6FF", 0.25);
            sensor = Scene.Label("", -3.45, 2.15, 0, 0.18); sensor.Pixels = 13;
            card = Scene.Label("", -2.5, 2.95, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.95, -0.9, -0.5, 3.4) };
            air = Choice("air", "Air in the syringe", AirWords, Chosen); bath = Choice("bath", "Water bath", BathWords, Chosen); seal = Choice("seal", "Seal of the plunger", SealWords, Chosen);
            settings = new[] { air, bath, seal };
            var draw = Button("draw", "Run and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Run and draw";
            shape = Choice("shape", "For a tight seal, this graph shows that …", Shapes);
            gradient = Choice("gradient", "The gradient of p against 1/V is …", Gradients);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The syringe" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            shape.Visible = () => now.Matched && !now.Finished && !running; gradient.Visible = () => now.Matched && !now.Finished && !running && now.Kind == 1;
            next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("pV", "kPa·cm³", 0), new Column("Leak") }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(0, Air)); rounds.Add(Make(1, Bath)); rounds.Add(Make(1, Leak)); rounds.Add(Make(0, Air, Bath)); rounds.Add(Make(1, Air, Bath, Leak));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1) + ", " + Kinds[rounds[i].Kind];
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; shape.Index = gradient.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            if (q.Kind == 0) board.Axes("Volume (cm³)", "Pressure (kPa)", 0, Most * 1.04, 0, 560, 10, 100);
            else board.Axes("1/V (cm⁻³)", "Pressure (kPa)", 0, 0.105, 0, 560, 0.02, 100);
            board.Given(0, "0F766E", "", new Setup(q.Target).Curve(q.Kind));
            if (q.Matched) { board.Mine(0, new Setup(q.Mine).Curve(q.Kind)); clock = 1; board.Seen = End; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and run it." : "Choose the free settings, and run it.");
        }

        double First => now.Kind == 0 ? Least : 1 / Most;
        double End => now.Kind == 0 ? Most : 1 / Least;

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Setup(now.Mine).Curve(now.Kind)); clock = 0; board.Seen = First; running = true;
            Message = now.Kind == 0 ? "The plunger is pulled out slowly. Does your dark line stay inside the pale line?" : "The plunger is pushed in slowly. Does your dark line stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Setup(now.Target); var got = new Setup(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got, now.Kind); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        /// <summary>A hint about what to read on the graph, for the first thing that differs. It never names the setting to choose.</summary>
        public static string Hint(Setup want, Setup got, int kind)
        {
            if (want.Set[Leak] != got.Set[Leak])
                return kind == 1 ? (want.Set[Leak] == 1 ? "The given line doesn't pass through the origin, and yours does. For a fixed amount of gas, p against 1/V goes through the origin. What changes the amount of gas?" : "The given line passes through the origin, and yours doesn't. What keeps the amount of gas the same?")
                                 : (want.Set[Leak] == 1 ? "The given curve stays closer to 100 kPa at both ends than yours. The pressure creeps towards the pressure outside. How could air get in or out?" : "Your curve stays closer to 100 kPa than the given one. Is any air getting in or out of yours?");
            string higher = got.PV < want.PV ? "lower than" : "higher than";
            return kind == 0 ? $"Your curve lies {higher} the given one: pV is {(got.PV < want.PV ? "too small" : "too big")}. pV = nRT: what sets n, and what sets T?"
                             : $"Your line is {(got.PV < want.PV ? "less steep" : "steeper")} than the given one. The gradient of p against 1/V is pV = nRT.";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Random.Next(2), Air, Bath, Leak); q.Title = "Graph " + (rounds.Count + 1) + ", " + Kinds[q.Kind]; rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (shape.Index < 0 || now.Kind == 1 && gradient.Index < 0) { Message = "Answer the question" + (now.Kind == 1 ? "s" : "") + " about the graph first."; return null; }
            if (shape.Index != 0) { Message = "When V is halved, what happens to p? Look at two points on the curve."; return null; }
            if (now.Kind == 1 && gradient.Index != 0) { Message = "p = (pV) × 1/V. Which number multiplies 1/V?"; return null; }
            var p = new Setup(now.Target);
            now.Finished = true; shape.Index = gradient.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, Math.Round(p.PV), p.Set[Leak] == 1 ? "Yes" : "No" };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt / 4; if (clock >= 1) { clock = 1; Finish(); } board.Seen = First + (End - First) * clock; }
            string Word(int i, string[] words, string name) => now.Mine[i] >= 0 ? words[now.Mine[i]] : name + ": ?";
            card.Text = $"{Word(Air, AirWords, "Air")}\n{Word(Bath, BathWords, "Bath")}\n{Word(Leak, SealWords, "Seal")}";
            bool beside = board.ShowsBeside; syringe.Visible = stand.Visible = card.Visible = sensor.Visible = beside;
            // the plunger: pulled out from 10 to 60 cm³ for p against V, pushed in from 60 to 10 cm³ for p against 1/V
            double v = running || now.Matched ? (now.Kind == 0 ? Least + (Most - Least) * clock : 1 / (1 / Most + (1 / Least - 1 / Most) * clock)) : 30;
            double plunger = v / 100 * 1.6; syringe["Plunger"].Move = new V3(plunger, 0, 0);
            gas.At = syringe.Place(new V3(-0.86, 0, 0)); gas.Visible = beside; if (gas.Visible) gas.Rod(0.15 * 0.8, (plunger + 0.02) * 0.8);
            bool known = now.Mine.All(m => m >= 0);
            sensor.Text = known && (running || now.Matched) ? $"Pressure sensor: {Num(new Setup(now.Mine).P(v), 0)} kPa\nV = {Num(v, 0)} cm³" : "Pressure sensor";
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running; public int GraphKind => now.Kind;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The investigative question", Marks = 2, Ask = "Which is a suitable investigative question for this investigation?",
                Options = new[] { "What is the relationship between the pressure and the volume of an enclosed gas at constant temperature?", "Does the syringe leak?", "What is the relationship between pressure and temperature?", "How does a gas syringe work?" },
                Why = "An investigative question names the independent and the dependent variable, and asks how they are related.",
                Slips =
                {
                    new Slip { Option = 1, Code = "not-variables", Help = "Name the two variables that are measured." },
                    new Slip { Option = 2, Code = "wrong-variable", Help = "The temperature is kept the same in this investigation." },
                    new Slip { Option = 3, Code = "apparatus", Help = "The question is about the gas, not the apparatus." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Boyle's law in words", Marks = 2, Ask = "Which statement is Boyle's law?",
                Options = new[] { "The pressure of an enclosed gas is inversely proportional to its volume, provided that the temperature and the amount of gas stay the same", "The pressure of an enclosed gas is directly proportional to its volume at constant temperature", "The volume of an enclosed gas is directly proportional to its temperature at constant pressure", "The pressure of an enclosed gas is inversely proportional to its volume" },
                Why = "Both parts earn a mark: inversely proportional, and the conditions, constant temperature and amount of gas.",
                Slips =
                {
                    new Slip { Option = 1, Code = "direct", Help = "When the volume goes down, the pressure goes up." },
                    new Slip { Option = 2, Code = "charles", Help = "That is Charles's law." },
                    new Slip { Option = 3, Code = "no-conditions", Help = "Say what must stay the same." }
                }
            });
            double p1 = 100 + 10 * Random.Next(0, 5), v1 = 5 * Random.Next(6, 12), v2 = 5 * Random.Next(2, (int)(v1 / 5) - 1);
            Questions.Add(new Question
            {
                Concept = "Pressure after the volume changes", Marks = 3, Unit = "kPa",
                Ask = $"Air in a syringe has a pressure of {Num(p1, 0)} kPa at a volume of {Num(v1, 0)} cm³. The plunger is pushed in slowly until the volume is {Num(v2, 0)} cm³, at the same temperature. Calculate the new pressure.",
                Answer = () => p1 * v1 / v2,
                Working = () => new[] { "p₁V₁ = p₂V₂", $"{Num(p1, 0)} × {Num(v1, 0)} = p₂ × {Num(v2, 0)}", $"p₂ = {Num(p1 * v1 / v2, 1)} kPa" },
                Why = "At constant temperature and amount of gas, pV stays the same. The units of V cancel, so cm³ can stay.",
                Slips =
                {
                    new Slip { Value = () => p1 * v2 / v1, Code = "upside-down", Help = "A smaller volume gives a larger pressure." },
                    new Slip { Value = () => p1 - (v1 - v2), Code = "subtracted", Help = "p and V are inversely proportional: multiply, don't subtract." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Pressure and particles", Marks = 3, Ask = "Use the kinetic theory to explain why the pressure rises when the volume of an enclosed gas gets smaller at constant temperature.",
                Options = new[] { "The particles are closer together, so they collide with the walls more often per unit area: the pressure rises", "The particles move faster, so they hit the walls harder", "The particles get smaller, so more of them fit", "The particles attract each other more strongly" },
                Why = "At the same temperature the particles have the same average kinetic energy. In a smaller volume there are more collisions with each square metre of wall every second.",
                Slips =
                {
                    new Slip { Option = 1, Code = "faster", Help = "The temperature is the same, so the particles' average speed is the same." },
                    new Slip { Option = 2, Code = "smaller", Help = "The particles stay the same size: the spaces between them get smaller." },
                    new Slip { Option = 3, Code = "forces", Help = "An ideal gas has no forces between its particles." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Real gases", Marks = 2, Ask = "Under which conditions does a real gas differ most from an ideal gas?",
                Options = new[] { "At high pressure and low temperature", "At low pressure and high temperature", "At high pressure and high temperature", "At low pressure and low temperature" },
                Why = "At high pressure the particles are close, so their own volume counts; at low temperature they move slowly, so the forces between them count.",
                Slips =
                {
                    new Slip { Option = 1, Code = "reversed", Help = "Those are the conditions where a real gas behaves most like an ideal gas." },
                    new Slip { Option = 2, Code = "high-temperature", Help = "At high temperature the particles move fast and the forces between them matter less." },
                    new Slip { Option = 3, Code = "low-pressure", Help = "At low pressure the particles are far apart, and their volume hardly counts." }
                }
            });
        }
    }
}
