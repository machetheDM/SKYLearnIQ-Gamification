using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the volume of hydrogen against time, for zinc and hydrochloric acid. The learner sets the zinc and the
    /// acid so that the reaction makes the same graph. The gradient shows the rate: the surface area of the zinc, the concentration
    /// and the temperature of the acid. The final volume shows the zinc, which is the limiting reactant: the acid is always in
    /// excess here. Different settings can give the same rate, so every setting that makes the same graph is right.
    /// </summary>
    public class RecreateRateGraph : Experiment
    {
        public const int Form = 0, Mass = 1, Concentration = 2, Temperature = 3, Count = 4;
        static readonly string[] Forms = { "Granules", "Powder" }, Masses = { "0,05 g", "0,10 g", "0,15 g" }, Concentrations = { "0,5 mol·dm⁻³", "1,0 mol·dm⁻³", "2,0 mol·dm⁻³" }, Temperatures = { "20 °C", "30 °C", "40 °C" };
        static readonly double[] Areas = { 1, 3 }, Grams = { 0.05, 0.10, 0.15 }, Moles = { 0.5, 1.0, 2.0 }, Degrees = { 20, 30, 40 };
        static readonly string[] Gradients = { "Rate of the reaction", "Volume of hydrogen at the end", "Concentration of the acid", "Mass of the zinc" };
        static readonly string[] Flats = { "All the zinc has reacted", "All the acid has reacted", "The reaction has reached equilibrium", "The syringe is full" };
        const double Small = 0.7, K0 = 1 / 40.0, MolarVolume = 24000, Zinc = 65;    // per s; cm³·mol⁻¹ at room conditions; g·mol⁻¹

        /// <summary>The reaction that a setting gives: V = V<sub>final</sub>(1 − e<sup>−kt</sup>).</summary>
        public class Reaction
        {
            public readonly int[] Set; public readonly double K, Final;
            public Reaction(int[] set) { Set = (int[])set.Clone(); K = K0 * Areas[set[Form]] * Moles[set[Concentration]] * Math.Pow(2, (Degrees[set[Temperature]] - 20) / 10); Final = Grams[set[Mass]] / Zinc * MolarVolume; }
            public double V(double t) => Final * (1 - Math.Exp(-K * t));
            public bool Same(Reaction o) => Math.Abs(K - o.K) < 1e-9 && Math.Abs(Final - o.Final) < 1e-9;
            public IEnumerable<(double x, double y)> Curve(double end) { for (int i = 0; i <= 120; i++) { double t = end * i / 120; yield return (t, V(t)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; public double End; }
        readonly List<Round> rounds = new List<Round>(); Round now; Reaction mine; double clock; bool running;
        GraphBoard board; Prop flask, bung, syringe, plate, stand; Shape hose, gas; Sign plateText, bottleText; Emitter bubbles;
        LabChoice form, mass, conc, temp, gradient, flat, look; LabChoice[] settings; LabButton draw, next;

        public override string Id => "rate-recreate-graph";
        public override string Title => "Recreate the graph: the volume of a gas";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the volume of hydrogen against time. Set up the zinc and the acid so that the reaction makes the same graph, and say what the gradient and the flat part mean.";
        public override string[] Method => new[]
        {
            "Read the graph: how steep it is at the start, and where it becomes flat.",
            "The start gradient is the rate. The surface area of the zinc, and the concentration and temperature of the acid, change it.",
            "The flat part is the final volume. It shows how much zinc there was, because the acid is in excess.",
            "Set the free settings, and start the reaction. Your graph is the dark line. It must run inside the pale line.",
            "When the graphs match, say what the gradient and the flat part mean, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The form and mass of the zinc, and the concentration and temperature of the acid"), ("Dependent", "The volume of hydrogen against time"), ("Controlled", "50 cm³ of acid, always in excess, and the pressure") };
        public override string[] Safety => new[] { "Hydrogen burns and can explode. Keep flames away.", "Hydrochloric acid harms skin and eyes. Wear goggles." };
        public override string Model => "The rate is taken as proportional to the surface area and to the concentration, and it doubles for every 10 °C, as a rule of thumb. Time runs faster than in real life.";
        public override string[] DataSheet => new[] { "Zn + 2HCl → ZnCl₂ + H₂", "Rate = ΔV ÷ Δt: the gradient of the graph", "n = m ÷ M, with M(Zn) = 65 g·mol⁻¹; V<sub>m</sub> = 24 dm³·mol⁻¹" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(2), Random.Next(3), Random.Next(3), Random.Next(3) }; var r = new Reaction(t);
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray(), End = Math.Min(240, Math.Max(20, Math.Ceiling(5 / r.K / 10) * 10)) };
        }

        protected override void Build()
        {
            flask = Scene.Add("FlaskSmall", -3.6, 0.3, 0); flask.Liquid.Volume = 50; flask.Liquid.Colour = "DCEBF3"; flask.Liquid.Alpha = 0.45; flask.Tap = "draw";
            plate = Scene.Add("HotPlate", -3.6, 0, 0); plateText = Scene.Display(plate, "Display", 0.12, "FDBA74");
            bung = Scene.Add("Bung"); syringe = Scene.Add("GasSyringe", -2.3, 1.75 * Small, 0); syringe.Scale = Small; stand = Scene.Add("SyringeStand", -2.3 + 1.07 * Small, 0, 0); stand.Scale = Small;
            hose = Scene.Shape("9A3B1E"); gas = Scene.Shape("EAF6FF", 0.25);
            bottleText = Scene.Label("", -2.5, 2.3, 0.3, 0.15); bottleText.Pixels = 12;
            bubbles = Scene.Emit(new Emitter { Size = 0.018, Colour = "FFFFFF", Alpha = 0.9, Speed = new V3(0, 0.5, 0), Spread = 0.16, Wander = 0.1, Life = 2 });
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.6) };

            form = Choice("form", "Form of the zinc", Forms, Chosen); mass = Choice("mass", "Mass of the zinc", Masses, Chosen); conc = Choice("conc", "Concentration of the acid", Concentrations, Chosen); temp = Choice("temp", "Temperature of the acid", Temperatures, Chosen);
            settings = new[] { form, mass, conc, temp };
            draw = Button("draw", "Start the reaction and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Start the reaction and draw";
            gradient = Choice("gradient", "The gradient of this graph is the …", Gradients); flat = Choice("flat", "The graph becomes flat because …", Flats);
            next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The flask" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            gradient.Visible = flat.Visible = () => now.Matched && !now.Finished && !running;
            next.Visible = () => now.Finished && !running;
            Read("Time", () => Num(Math.Min(clock, now.End), 0) + " s"); Read("Volume of hydrogen", () => Num(mine == null ? 0 : mine.V(Math.Min(clock, now.End)), 1) + " cm³");
            Table.Columns = new[] { new Column("Graph"), new Column("Rate at the start", "cm³·s⁻¹", 2), new Column("Final volume", "cm³", 1), new Column("Limiting reactant") }; Table.Needed = 3; Table.MaxRows = 24;

            rounds.Add(Make(Mass)); rounds.Add(Make(Concentration)); rounds.Add(Make(Form)); rounds.Add(Make(Temperature)); rounds.Add(Make(Mass, Concentration)); rounds.Add(Make(Form, Mass, Concentration, Temperature));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; mine = null; clock = 0; gradient.Index = flat.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            var target = new Reaction(q.Target); double top = Math.Ceiling(target.Final * 1.25 / 10) * 10;
            board.Axes("Time (s)", "Volume of H₂ (cm³)", 0, q.End * 1.05, 0, Math.Max(30, top), q.End > 100 ? 40 : q.End > 50 ? 20 : 10, 10);
            board.Given(0, "2563EB", "", target.Curve(q.End));
            if (q.Matched) { mine = new Reaction(q.Mine); board.Mine(0, mine.Curve(q.End)); clock = q.End; board.Seen = clock; } else board.NoMine();
            Message = Invite();
        }

        string Invite()
        {
            if (now.Finished) return "This graph is finished. Go on to the next one."; if (now.Matched) return "Your graph matches. Now say what the graph shows, and record it.";
            var free = Enumerable.Range(0, Count).Where(i => now.Free[i]).ToArray();
            return $"{now.Title}: the volume of hydrogen against time. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, and start the reaction." : free.Length == Count ? "Choose every setting. More than one setting can make the same graph." : "Choose the free settings, and start the reaction. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            mine = new Reaction(now.Mine); board.Mine(0, mine.Curve(now.End)); clock = 0; board.Seen = 0; running = true;
            Message = "Watch the plunger and your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Reaction(now.Target);
            if (!mine.Same(want)) { Message = Hint(want, mine); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what the gradient and the flat part mean, and record it.";
        }

        /// <summary>What to read on the graph, without the answer.</summary>
        public static string Hint(Reaction want, Reaction got)
        {
            if (Math.Abs(want.Final - got.Final) > 1e-9)
                return $"Your graph becomes flat {(got.Final > want.Final ? "higher" : "lower")} than the given one. The flat part is the volume of hydrogen in all. The acid is in excess: which reactant decides how much hydrogen forms?";
            return $"At the start your graph is {(got.K > want.K ? "steeper" : "less steep")} than the given one: your reaction is {(got.K > want.K ? "faster" : "slower")}. The gradient is the rate. Which of your settings change the rate, and which way?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Form, Mass, Concentration, Temperature); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || flat.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (gradient.Index != 0) { Message = "The gradient is the change in volume divided by the change in time. What does that measure?"; return null; }
            if (flat.Index != 0) { Message = flat.Index == 1 ? "The acid is in excess here. Which reactant runs out?" : flat.Index == 2 ? "The hydrogen escapes into the syringe, so the reaction can't go back. Which reactant runs out?" : "The syringe holds 100 cm³. Is the graph flat at 100 cm³?"; return null; }
            now.Finished = true; gradient.Index = flat.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            var r = new Reaction(now.Target);
            return new Cell[] { now.Title, Math.Round(r.Final * r.K, 2), Math.Round(r.Final, 1), "Zinc" };
        }

        protected override void Tick(double dt)
        {
            // Time on the graph runs so that every reaction takes about six seconds on the screen.
            if (running) { clock += dt * now.End / 6; if (clock >= now.End) { clock = now.End; Finish(); } board.Seen = clock; }
            double v = mine == null ? 0 : mine.V(Math.Min(clock, now.End)), rate = mine == null || !running ? 0 : mine.K * (mine.Final - v);
            bung.At = flask.Anchor("Mouth");
            V3 outlet = bung.Anchor("Outlet"), nozzle = syringe.Anchor("Nozzle"); hose.Hose(0.04, outlet, outlet + new V3(0.05, 0.2, 0), nozzle - new V3(0.15, 0, 0), nozzle + new V3(0.04, 0, 0));
            double plunger = Math.Min(1.6, v / 100 * 1.6); syringe["Plunger"].Move = new V3(plunger, 0, 0);
            gas.At = syringe.Place(new V3(-0.86, 0, 0)); gas.Visible = plunger > 0.01 && board.ShowsBeside; if (gas.Visible) gas.Rod(0.15 * Small, (plunger + 0.02) * Small);
            bubbles.At = flask.At + new V3(0, 0.07, 0); bubbles.Ceiling = flask.Surface.Y - 0.01; bubbles.Rate = board.ShowsBeside ? Math.Min(90, rate * 6) : 0;
            plateText.Text = (now.Mine[Temperature] >= 0 ? Temperatures[now.Mine[Temperature]] : "? °C");
            bottleText.Text = $"{(now.Mine[Mass] >= 0 ? Masses[now.Mine[Mass]] : "? g")} {(now.Mine[Form] >= 0 ? Forms[now.Mine[Form]].ToLowerInvariant() : "")}\n{(now.Mine[Concentration] >= 0 ? Concentrations[now.Mine[Concentration]] : "? mol·dm⁻³")} HCl";
            bool beside = board.ShowsBeside; flask.Visible = plate.Visible = bung.Visible = syringe.Visible = stand.Visible = hose.Visible = bottleText.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Read the rate", Marks = 2, Ask = "Graph A is steeper at the start than graph B, and both become flat at the same volume. What is the same, and what is different?",
                Options = new[] { "The same amount of zinc reacted, but A was faster", "A made more hydrogen, at the same rate", "A used more zinc, and was faster", "Both were the same, but A started earlier" }, Right = 0,
                Why = "The gradient is the rate, so A is faster. The same final volume means that the same amount of hydrogen formed: the same amount of the limiting reactant.",
                Slips = { new Slip { Option = 1, Code = "steep-is-more", Help = "Steeper means faster. Where does a graph show how much hydrogen formed in all?" }, new Slip { Option = 2, Code = "final-ignored", Help = "Look at the flat parts: are they at the same height?" } }
            });
            Questions.Add(new Question
            {
                Concept = "More zinc", Marks = 2, Ask = "The acid is in excess. A learner uses twice the mass of zinc granules, with everything else the same. What happens to the final volume of hydrogen?",
                Options = new[] { "It doubles", "It stays the same", "It halves" }, Right = 0,
                Why = "Zinc is the limiting reactant, so twice the zinc gives twice the moles of hydrogen: Zn : H₂ = 1 : 1.",
                Slips = { new Slip { Option = 1, Code = "excess-limits", Help = "The acid is in excess. Which reactant runs out first?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Collision theory", Marks = 2, Ask = "Why does zinc powder react faster than zinc granules of the same mass?",
                Options = new[] { "The powder has a larger surface area, so there are more effective collisions per second", "The powder has more zinc atoms", "The powder lowers the activation energy", "The powder makes the acid more concentrated" }, Right = 0,
                Why = "More of the zinc touches the acid, so more particles collide per second, and more collisions are effective.",
                Slips = { new Slip { Option = 1, Code = "more-atoms", Help = "The mass is the same, so the number of zinc atoms is the same." }, new Slip { Option = 2, Code = "area-is-catalyst", Help = "A catalyst lowers the activation energy. Powder is the same zinc." } }
            });
            Questions.Add(new Question
            {
                Concept = "Rate from the graph", Marks = 3, Unit = "cm³·s⁻¹", Within = 0.05,
                Ask = "In one run, 20 cm³ of hydrogen forms in the first 25 s. Calculate the average rate of the reaction in that time.",
                Answer = () => 0.8, Slips = { new Slip { Code = "rate-upside-down", Value = () => 1.25, Help = "Rate is the volume divided by the time, not the time divided by the volume." } },
                Working = () => new[] { "Rate = ΔV ÷ Δt", "= 20 ÷ 25", "= 0,8 cm³·s⁻¹" }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int f = 0; f < 2; f++) for (int m = 0; m < 3; m++) for (int c = 0; c < 3; c++) for (int t = 0; t < 3; t++) yield return new[] { f, m, c, t }; }
    }
}
