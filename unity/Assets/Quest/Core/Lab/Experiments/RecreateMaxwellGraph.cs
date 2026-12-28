using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished Maxwell–Boltzmann distribution: the number of particles against their kinetic energy, with the activation energy
    /// marked. The learner sets the gas so that it makes the same graph: the temperature moves the peak and flattens the curve, the
    /// amount of gas changes the area under it, and a catalyst moves the activation energy to the left. Each setting changes the
    /// graph in its own way, so only one setting makes each graph.
    /// </summary>
    public class RecreateMaxwellGraph : Experiment
    {
        public const int Temperature = 0, Amount = 1, Catalyst = 2, Count = 3;
        static readonly double[] Kt = { 14, 20, 28 }, Amounts = { 1, 1.5 }, Barriers = { 80, 50 };     // kJ·mol⁻¹ of kT; times the gas; kJ·mol⁻¹
        const double Wide = 140, Scale = 1960;
        static readonly string[] TemperatureWords = { "Lower temperature", "Room temperature", "Higher temperature" }, AmountWords = { "Less gas", "More gas" }, CatalystWords = { "No catalyst", "With a catalyst" };
        static readonly string[] Areas = { "The particles with enough kinetic energy to react", "The particles that have reacted", "The activation energy", "All the particles in the gas" };
        static readonly string[] Causes = { "More particles have a kinetic energy equal to or above the activation energy", "The activation energy is lower", "There are more particles in the gas", "The particles are bigger" };

        public class Distribution
        {
            public readonly int[] Set; public readonly double Kt, Amount, Ea;
            public Distribution(int[] set) { Set = (int[])set.Clone(); Kt = RecreateMaxwellGraph.Kt[set[Temperature]]; Amount = Amounts[set[RecreateMaxwellGraph.Amount]]; Ea = Barriers[set[Catalyst]]; }
            public double N(double e) => e <= 0 ? 0 : Scale * Amount * Math.Sqrt(e) * Math.Pow(Kt, -1.5) * Math.Exp(-e / Kt);
            public bool Same(Distribution o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 200; i++) { double e = Wide * i / 200; yield return (e, N(e)); } }
            public IEnumerable<(double x, double y)> Line() { yield return (Ea, 0); yield return (Ea, 100); }
            /// <summary>The part of the particles with at least the activation energy.</summary>
            public double Above { get { double all = 0, high = 0; for (int i = 1; i <= 4000; i++) { double e = 400.0 * i / 4000, n = N(e); all += n; if (e >= Ea) high += n; } return high / all; } }
            public double Peak => Kt / 2;
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop jar, burner; Sign card; LabChoice temperature, amount, catalyst, area, cause, look; LabChoice[] settings;

        public override string Id => "maxwell-recreate-graph";
        public override string Title => "Recreate the graph: Maxwell–Boltzmann";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished Maxwell–Boltzmann distribution. Set the temperature, the amount of gas and the catalyst so that the gas makes the same graph, and say what the graph shows about the rate.";
        public override string[] Method => new[]
        {
            "Read the graph: where is the peak, how tall is it, and where is the activation energy line?",
            "Set the free settings. The others are given.",
            "Measure the energies and draw. Your graph is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and draw again.",
            "When the graphs match, say what they show, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature, the amount of gas and the catalyst"), ("Dependent", "The distribution of kinetic energies and the part above the activation energy"), ("Controlled", "The kind of gas") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is drawing only." };
        public override string Model => "The curve is the distribution of kinetic energies in a gas. The numbers of particles have no units here. A catalyst doesn't change the curve: it gives another path with a lower activation energy.";
        public override string[] DataSheet => new[] { "The area under the curve is the number of particles", "Particles with E<sub>k</sub> ≥ E<sub>a</sub> can react when they collide", "A higher temperature: the peak is lower and further to the right" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(3), Random.Next(2), Random.Next(2) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            jar = Scene.Add("GasJar", -2.6, 0, 0); burner = Scene.Add("Burner", -2.6, 0, 0.9); burner.Scale = 0.7;
            card = Scene.Label("", -2.4, 2.6, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            temperature = Choice("temperature", "Temperature", TemperatureWords, Chosen); amount = Choice("amount", "Amount of gas", AmountWords, Chosen); catalyst = Choice("catalyst", "Catalyst", CatalystWords, Chosen);
            settings = new[] { temperature, amount, catalyst };
            var draw = Button("draw", "Measure and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Measure and draw";
            area = Choice("area", "The area under the curve to the right of Eₐ shows …", Areas); cause = Choice("cause", "At a higher temperature the rate is higher because …", Causes);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The gas" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            area.Visible = cause.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Temperature"), new Column("Catalyst"), new Column("Particles with Eₖ ≥ Eₐ", "%", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Temperature)); rounds.Add(Make(Catalyst)); rounds.Add(Make(Amount)); rounds.Add(Make(Temperature, Catalyst)); rounds.Add(Make(Temperature, Amount, Catalyst));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; area.Index = cause.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Kinetic energy (kJ·mol⁻¹)", "Number of particles", 0, Wide * 1.03, 0, 100, 20, 20);
            var t = new Distribution(q.Target);
            board.Given(0, "2563EB", "", t.Curve()); board.Given(1, "DC2626", "Eₐ", t.Line());
            if (q.Matched) { var m = new Distribution(q.Mine); board.Mine(0, m.Curve()); board.Mine(1, m.Line()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your graph matches. Now say what it shows, and record it."
                : $"{q.Title}: the kinetic energies of the particles in a gas. " + (free.Length == 1 ? $"Choose the {settings[free[0]].Label.ToLowerInvariant()}, and draw." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            var m = new Distribution(now.Mine); board.Mine(0, m.Curve()); board.Mine(1, m.Line()); clock = 0; board.Seen = 0; running = true;
            Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Distribution(now.Target); var got = new Distribution(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your graph matches the given one. Now say what it shows, and record it.";
        }

        /// <summary>What to read on the graph, without the answer.</summary>
        public static string Hint(Distribution want, Distribution got)
        {
            if (Math.Abs(want.Kt - got.Kt) > 1e-9) return $"Your peak is {(got.Peak > want.Peak ? "further to the right" : "further to the left")} than the given one. Where the peak stands, and how flat the curve is, show the temperature. Is the given gas hotter or colder than yours?";
            if (Math.Abs(want.Amount - got.Amount) > 1e-9) return $"Your curve has the right shape but is {(got.Amount > want.Amount ? "taller" : "lower")} all along: the area under it is {(got.Amount > want.Amount ? "larger" : "smaller")}. What does the area under the curve show?";
            return $"Your curve is right, but your Eₐ line is {(got.Ea > want.Ea ? "further to the right" : "further to the left")}. Which setting moves the activation energy without changing the curve?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Temperature, Amount, Catalyst); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (area.Index < 0 || cause.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (area.Index != 0) { Message = "The Eₐ line divides the particles. Those to the right of it have at least the activation energy. What can they do when they collide?"; return null; }
            if (cause.Index != 0) { Message = "Heating doesn't change the activation energy or the number of particles. Look at the area to the right of the Eₐ line at a higher temperature."; return null; }
            var d = new Distribution(now.Target); now.Finished = true; area.Index = cause.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, TemperatureWords[d.Set[Temperature]], CatalystWords[d.Set[Catalyst]], Math.Round(100 * d.Above, 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            int t = now.Mine[Temperature];
            card.Text = $"{(t >= 0 ? TemperatureWords[t] : "Temperature: ?")}\n{(now.Mine[Amount] >= 0 ? AmountWords[now.Mine[Amount]] : "Amount: ?")}\n{(now.Mine[Catalyst] >= 0 ? CatalystWords[now.Mine[Catalyst]] : "Catalyst: ?")}";
            bool beside = board.ShowsBeside; jar.Visible = card.Visible = burner.Visible = beside;
            burner["Flame"].Visible = beside && t == 2;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A higher temperature on the graph", Marks = 2, Ask = "The temperature of a gas is raised. How does its Maxwell–Boltzmann curve change?",
                Options = new[] { "The peak is lower and further to the right; the area under the curve stays the same", "The peak is higher and further to the right", "The whole curve moves to the right with the same shape", "The activation energy line moves to the left" }, Right = 0,
                Why = "More particles have high kinetic energies, so the curve spreads to the right and its peak drops. The number of particles, the area, stays the same.",
                Slips = { new Slip { Option = 3, Code = "temperature-moves-ea", Help = "The temperature doesn't change the activation energy. What changes is how many particles reach it." } }
            });
            Questions.Add(new Question
            {
                Concept = "Why heating speeds up a reaction", Marks = 3, Ask = "Use the collision theory to explain why a higher temperature increases the rate of a reaction.",
                Options = new[] { "More particles have a kinetic energy equal to or above the activation energy, so there are more effective collisions per unit time", "The activation energy is lower, so more collisions are effective", "The particles collide more often, and that is the only reason" }, Right = 0,
                Why = "The area to the right of the Eₐ line grows: more molecules have enough energy, so the number of effective collisions per unit time increases. (They also collide more often, but that is the smaller effect.)",
                Slips = { new Slip { Option = 1, Code = "temperature-moves-ea", Help = "That is what a catalyst does. Heating leaves Eₐ where it is." } }
            });
            Questions.Add(new Question
            {
                Concept = "A catalyst on the graph", Marks = 2, Ask = "A catalyst is added to the gas. What happens on the Maxwell–Boltzmann graph?",
                Options = new[] { "The curve stays the same, and the Eₐ line moves to the left: more particles have enough energy", "The curve moves to the right, and the Eₐ line stays", "Both the curve and the Eₐ line move to the right" }, Right = 0,
                Why = "A catalyst gives another path with a lower activation energy. The kinetic energies of the particles don't change.",
                Slips = { new Slip { Option = 1, Code = "catalyst-heats", Help = "A catalyst doesn't give the particles more energy. What does it change?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The area under the curve", Marks = 1, Ask = "What does the total area under a Maxwell–Boltzmann curve show?",
                Options = new[] { "The total number of particles in the gas", "The activation energy", "The rate of the reaction" }, Right = 0,
                Why = "Each slice of area is the number of particles with that range of kinetic energy, so the whole area counts all the particles."
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 3; a++) for (int b = 0; b < 2; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
