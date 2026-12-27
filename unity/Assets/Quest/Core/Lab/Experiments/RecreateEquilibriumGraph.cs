using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of an equilibrium with one, two or three disturbances. The learner chooses the change at each time and
    /// runs it. The container reacts, and the learner's graph is drawn over the given one. When the graphs match, the learner
    /// says why with Le Chatelier's principle. New reactions and graphs come without end.
    /// </summary>
    public class RecreateEquilibriumGraph : Experiment
    {
        public enum Kinds { Concentration, Moles, Rate }
        // One number for each change: 0 to 3 add that gas, 4 to 7 remove it.
        public const int Add = 0, Remove = 4, Smaller = 8, Larger = 9, Heat = 10, Cool = 11, Catalyst = 12;
        const double First = 8, Period = 20, Before = 3, Pace = 7, V0 = 1.6, Every = 0.5;

        /// <summary>Kc is at 0 K+T, in mol and dm³. ΔH is in kJ·mol⁻¹. Coefficients are negative for reactants.</summary>
        class Reaction
        {
            public string Equation; public string[] Names; public int[] Nu; public double Kc, KcAt, Heat, T; public double[][] Starts;
            public int Gases => Nu.Sum();                                    // moles of gas on the right less those on the left
            public Reaction Turned(string equation) => new Reaction { Equation = equation, Names = Names, Nu = Nu.Select(n => -n).ToArray(), Kc = 1 / Kc, KcAt = KcAt, Heat = -Heat, T = T, Starts = Starts };
            /// <summary>The gas that is alone on its side, so that its curve moves against the other two.</summary>
            public int Odd => Enumerable.Range(0, Nu.Length).First(i => Enumerable.Range(0, Nu.Length).All(j => j == i || Nu[i] * Nu[j] < 0));
        }
        static readonly Reaction Sulphur = new Reaction { Equation = "2SO₂(g) + O₂(g) ⇌ 2SO₃(g)", Names = new[] { "SO₂", "O₂", "SO₃" }, Nu = new[] { -2, -1, 2 }, Kc = 280, KcAt = 1000, Heat = -198, T = 1180, Starts = new[] { new[] { 1.0, 2.4, 0.6 }, new[] { 1.3, 0.4, 2.8 }, new[] { 2.8, 1.3, 0.4 }, new[] { 0.4, 1.3, 2.8 } } };
        static readonly Reaction Ammonia = new Reaction { Equation = "N₂(g) + 3H₂(g) ⇌ 2NH₃(g)", Names = new[] { "N₂", "H₂", "NH₃" }, Nu = new[] { -1, -3, 2 }, Kc = 0.06, KcAt = 773, Heat = -92, T = 733, Starts = new[] { new[] { 1.3, 1.3, 1.6 }, new[] { 2.4, 1.0, 1.0 }, new[] { 1.0, 1.6, 0.4 } } };
        // An invented reaction, as papers use them too: the same number of moles of gas on both sides.
        static readonly Reaction Invented = new Reaction { Equation = "A₂(g) + B₂(g) ⇌ 2AB(g)", Names = new[] { "A₂", "B₂", "AB" }, Nu = new[] { -1, -1, 2 }, Kc = 4, KcAt = 700, Heat = -80, T = 700, Starts = new[] { new[] { 1.5, 0.7, 1.6 }, new[] { 0.6, 1.7, 1.5 }, new[] { 1.2, 0.8, 2.4 } } };
        static readonly Reaction Dioxide = new Reaction { Equation = "N₂O₄(g) ⇌ 2NO₂(g)", Names = new[] { "N₂O₄", "NO₂" }, Nu = new[] { -1, 2 }, Kc = 0.36, KcAt = 373, Heat = 57.2, T = 373, Starts = new[] { new[] { 1.3, 0.9 }, new[] { 0.9, 0.5 } } };
        static readonly Reaction[] All = { Sulphur, Ammonia, Invented, Dioxide, Sulphur.Turned("2SO₃(g) ⇌ 2SO₂(g) + O₂(g)"), Ammonia.Turned("2NH₃(g) ⇌ N₂(g) + 3H₂(g)"), Invented.Turned("2AB(g) ⇌ A₂(g) + B₂(g)") };
        static readonly string[] Colours = { "B45309", "1D4ED8", "BE123C" }, Letters = { "X", "Y", "Z" }, Times = { "t₁", "t₂", "t₃" };
        static readonly string[] Factors = { "Concentration", "Volume", "Temperature", "Catalyst" };
        static readonly string[] Favours = { "Forward", "Reverse", "Neither" }, KcWays = { "Increases", "Decreases", "Stays the same" };
        static readonly string[] Reasons = { "It uses up some of the gas that was added", "It makes more of the gas that was removed", "It makes fewer moles of gas", "It makes more moles of gas", "It is endothermic: it absorbs heat", "It is exothermic: it releases heat", "Both rates change equally" };
        /// <summary>What the problem tells the learner, and the changes that this rules out.</summary>
        static readonly (string text, int from, int to)[] Given_ = { ("The temperature stays the same", Heat, Cool), ("The volume stays the same", Smaller, Larger), ("No catalyst is added", Catalyst, Catalyst) };

        /// <summary>What happened at one disturbance: just before it, just after it, and at the end of its period.</summary>
        class Part { public RatesEquilibriumRun.Sample Before, After, End; }
        class Sim { public RatesEquilibriumRun Run; public readonly List<Part> Parts = new List<Part>(); }

        class Round
        {
            public Reaction R; public Kinds Kind; public int[] Target; public int[] Letter; public double[] Start; public Sim Sim; public double Max; public int Told = -1;
            public bool Named => Letter == null; public int Count => Target.Length; public double Last => First + Period * Target.Length;
            // ---- the learner's work
            public int[] Mine, State, Tries; public bool Matched, Test, HideHeat, Finished; public int Reasoned; public string Title = "";
            public int Curves => Kind == Kinds.Rate ? 2 : R.Names.Length;
            public string Name(int gas) => Named ? R.Names[gas] : Letters[Letter[gas]];
        }

        readonly List<Round> rounds = new List<Round>(); Round now, test, last; int at; double clock, until; bool running;
        GraphBoard board; Prop vessel; Sign shown; RatesEquilibriumGas gas; Random chance; Sim mine; double volume = V0, perDot = 0.06; int events; Sign[] keys;
        LabChoice when, factor, how, look, favoured, because, kc, which; LabButton draw, next, back, example; int[] menu = new int[0]; bool showing;

        public override string Id => "equilibrium-recreate-graph";
        public override string Title => "Recreate the graph: Le Chatelier's principle";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of a reaction at equilibrium. Find out what was changed at each time, make the same graph yourself, and explain it with Le Chatelier's principle.";
        public override string[] Method => new[]
        {
            "Read the equation, the sign of ΔH and the axes. Is it a concentration, a moles or a rate graph?",
            "Look at the graph at t₁. What jumps, and what changes slowly? Choose the change that does this.",
            "Draw your graph. The dark lines are yours. They must run inside the pale lines of the given graph.",
            "If they leave the pale lines, read the hint, and try another change.",
            "When the graphs match, give the reason for each change and record it.",
            "Go on to the next graph. The questions open after three records."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The change you make at each time"), ("Dependent", "Concentrations, moles or rates after the change"), ("Controlled", "The reaction, the mixture at the start, and the times of the changes") };
        public override string[] Safety => new[] { "Most of these gases are poisonous, and the real reactions need a strong, closed container.", "Never heat a closed glass container." };
        public override string Model => "Each change happens at once, and time is not to scale. The rates follow the balanced equation, which is simpler than many real reactions. The equilibrium constants are close to real values, except for A₂ + B₂ ⇌ 2AB, which is an invented reaction. The gas is mixed evenly, and each molecule stands for about 0,06 mol.";
        public override string[] DataSheet => new[] { "Le Chatelier's principle: when the equilibrium in a closed system is disturbed, the system will re-instate a new equilibrium by favouring the reaction that will oppose the disturbance.", "c = n / V", "The volume in K<sub>c</sub> is in dm³. Only a change in temperature changes K<sub>c</sub>." };

        // ---- the chemistry
        static bool Same(double a, double b) => Math.Abs(a - b) < 1e-9;
        /// <summary>How far to heat or cool, so that Kc becomes about 2,6 times larger or smaller.</summary>
        static double Warmer(Reaction r, bool hot) { double by = Math.Log(2.6) * R / Math.Max(40, Math.Abs(r.Heat)) / 1000, t = 1 / (1 / r.T + (hot ? -by : by)); return Math.Round((t - r.T) / 5) * 5; }

        static void Apply(RatesEquilibriumRun run, Reaction r, double most, int change)
        {
            if (change < Remove) run.N[change] += 0.45 * most; else if (change < Smaller) run.N[change - Remove] *= 0.45;
            else if (change == Smaller) run.V *= 0.62; else if (change == Larger) run.V *= 1.5; else if (change == Catalyst) run.Catalyst *= 1.6; else run.T += Warmer(r, change == Heat);
            run.Keep();
        }

        static Sim Simulate(Reaction r, double[] start, int[] changes, double tail = Period)
        {
            var first = new RatesEquilibriumRun(r.Nu, r.Kc, r.KcAt, r.Heat, 30, 1, start, V0, r.T).Settle();
            // Choose the speed so that the mixture settles in a good part of each period, whatever the reaction.
            double sum = 0; for (int i = 0; i < r.Nu.Length; i++) sum += r.Nu[i] * r.Nu[i] / (first.N[i] / first.V);
            var run = new RatesEquilibriumRun(r.Nu, r.Kc, r.KcAt, r.Heat, 30, 1 / (3.2 * first.Forward * sum), first.N, V0, r.T); double most = run.N.Max(); var sim = new Sim { Run = run };
            run.To(First, Every);
            for (int k = 0; k < changes.Length; k++)
            {
                var p = new Part { Before = run.Trace.Last() }; Apply(run, r, most, changes[k]); p.After = run.Trace.Last(); run.To(First + Period * k + tail, Every); p.End = run.Trace.Last(); sim.Parts.Add(p);
            }
            return sim;
        }

        static double[] Values(Kinds kind, RatesEquilibriumRun.Sample s) => kind == Kinds.Rate ? new[] { s.Forward, s.Reverse } : s.N.Select(n => kind == Kinds.Moles ? n : n / s.V).ToArray();
        static double Most(Kinds kind, Sim sim) => sim.Run.Trace.Max(s => Values(kind, s).Max());

        /// <summary>What a person sees at one time: for each curve, does it jump up or down, and does it then go up or down?</summary>
        static (int jump, int drift)[] Look(Kinds kind, Part p, double max)
        {
            int Sign(double v) => v > 0.011 * max ? 1 : v < -0.011 * max ? -1 : 0; var a = Values(kind, p.Before); var b = Values(kind, p.After); var c = Values(kind, p.End);
            return Enumerable.Range(0, a.Length).Select(i => (Sign(b[i] - a[i]), Sign(c[i] - b[i]))).ToArray();
        }

        /// <summary>0 forward, 1 reverse, 2 neither, from the principle and not from the simulation.</summary>
        static int Favoured(Reaction r, int c)
        {
            if (c == Catalyst) return 2; if (c == Smaller || c == Larger) return r.Gases == 0 ? 2 : r.Gases < 0 == (c == Smaller) ? 0 : 1;
            if (c == Heat || c == Cool) return r.Heat > 0 == (c == Heat) ? 0 : 1;
            return r.Nu[c % 4] < 0 == c < Remove ? 0 : 1;
        }
        static int Reason(Reaction r, int c) => c < Remove ? 0 : c < Smaller ? 1 : c == Catalyst || Favoured(r, c) == 2 ? 6 : c == Smaller ? 2 : c == Larger ? 3 : c == Heat ? 4 : 5;
        static int KcWay(Reaction r, int c) => c == Heat || c == Cool ? r.Heat > 0 == (c == Heat) ? 0 : 1 : 2;

        /// <summary>The changes that a learner can choose for this graph. A rate graph can't show which reactant was added.</summary>
        static IEnumerable<int> Menu(Reaction r, Kinds kind, int factor)
        {
            if (factor == 1) return new[] { Smaller, Larger }; if (factor == 2) return new[] { Heat, Cool }; if (factor == 3) return new[] { Catalyst };
            int left = Array.FindIndex(r.Nu, n => n < 0), right = Array.FindIndex(r.Nu, n => n > 0); var gases = kind == Kinds.Rate ? new[] { left, right } : Enumerable.Range(0, r.Nu.Length).ToArray();
            return gases.Select(g => Add + g).Concat(gases.Select(g => Remove + g));
        }
        static IEnumerable<int> Everything(Reaction r, Kinds kind) => Enumerable.Range(0, 4).SelectMany(f => Menu(r, kind, f));
        static int FactorOf(int c) => c < Smaller ? 0 : c < Heat ? 1 : c < Catalyst ? 2 : 3;
        static string Say(Round q, int c)
        {
            if (c < Smaller) return (c < Remove ? "Add " : "Remove ") + (q.Kind == Kinds.Rate ? q.R.Nu[c % 4] < 0 ? "a reactant" : "a product" : q.Name(c % 4));
            return c == Smaller ? "Smaller volume" : c == Larger ? "Larger volume" : c == Heat ? "Heat" : c == Cool ? "Cool" : "Add a catalyst";
        }

        /// <summary>A graph that can be read: every change shows, and only one answer fits with what the problem tells.</summary>
        Round Make(Kinds kind, int count, bool named, Func<int[], bool> want = null, Reaction only = null)
        {
            for (int guard = 0; guard < 4000; guard++)
            {
                var r = only ?? All[Random.Next(All.Length)]; if (!named && r.Names.Length < 3) continue;
                var q = new Round { R = r, Kind = kind, Start = r.Starts[Random.Next(r.Starts.Length)], Target = new int[count], Letter = named ? null : Enumerable.Range(0, r.Names.Length).OrderBy(_ => Random.Next()).ToArray() };
                for (int k = 0; k < count; k++) { int f = Random.Next(10); var menu = Menu(r, kind, f < 4 ? 0 : f < 7 ? 1 : f < 9 ? 2 : 3).ToArray(); q.Target[k] = menu[Random.Next(menu.Length)]; }
                var t = q.Target; if (t.Count(c => FactorOf(c) == 1) > 1 || t.Count(c => c == Catalyst) > 1 || t.Count(c => FactorOf(c) == 2) > 1 || t.Distinct().Count() < count || want != null && !want(t)) continue;
                if (Prepare(q)) return q;
            }
            throw new InvalidOperationException("No graph was found.");
        }

        static bool Prepare(Round q)
        {
            q.Sim = Simulate(q.R, q.Start, q.Target); q.Max = Most(q.Kind, q.Sim); double max = q.Max;
            for (int k = 0; k < q.Count; k++)
            {
                var p = q.Sim.Parts[k]; int c = q.Target[k]; var a = Values(q.Kind, p.Before); var b = Values(q.Kind, p.After); var d = Values(q.Kind, p.End); var seen = Look(q.Kind, p, max);
                if (Math.Abs(p.End.Forward / p.End.Reverse - 1) > 0.04) return false;          // it must be at equilibrium again before the next change
                bool still = seen.All(s => s == (0, 0)); if (still && c != Catalyst && !(q.Kind == Kinds.Moles && q.R.Gases == 0)) return false;
                if (still) continue;
                if (c < Smaller && q.Kind != Kinds.Rate && Math.Abs(b[c % 4] - a[c % 4]) < 0.1 * max) return false;
                // Which way the mixture goes must be clear, and no curve may be so flat that its direction is a guess.
                bool goes = Favoured(q.R, c) != 2; double least = Enumerable.Range(0, a.Length).Min(i => Math.Abs(d[i] - b[i])), most = Enumerable.Range(0, a.Length).Max(i => Math.Abs(d[i] - b[i]));
                if (goes && (least < 0.02 * max || most < 0.06 * max)) return false;
                if (q.Kind == Kinds.Rate && Enumerable.Range(0, 2).Max(i => Math.Abs(b[i] - a[i])) < 0.07 * max) return false;
                if (q.Kind == Kinds.Rate && c >= Smaller && Math.Abs(b[0] - a[0]) < 0.03 * max) return false;
            }
            if (q.Kind != Kinds.Rate) foreach (var e in q.Sim.Parts.Select(p => p.End).Append(q.Sim.Run.Trace[0]).Select(p => Values(q.Kind, p))) for (int i = 0; i < e.Length; i++) for (int j = 0; j < i; j++) if (Math.Abs(e[i] - e[j]) < 0.07 * max) return false;     // two curves on each other can't be read
            // Other changes that look the same must be ruled out by one sentence in the problem.
            var twins = Enumerable.Range(0, q.Count).SelectMany(k => Twins(q, k)).Distinct().ToArray(); q.Told = -1; if (twins.Length == 0) return true;
            for (int g = 0; g < Given_.Length; g++) if (twins.All(c => c >= Given_[g].from && c <= Given_[g].to) && !q.Target.Any(c => c >= Given_[g].from && c <= Given_[g].to)) { q.Told = g; return true; }
            return false;
        }

        /// <summary>Other changes at this time that give curves of the same shape.</summary>
        static IEnumerable<int> Twins(Round q, int k)
        {
            var seen = Look(q.Kind, q.Sim.Parts[k], q.Max);
            foreach (int c in Everything(q.R, q.Kind)) if (c != q.Target[k] && Look(q.Kind, Simulate(q.R, q.Start, q.Target.Take(k).Append(c).ToArray()).Parts[k], q.Max).SequenceEqual(seen)) yield return c;
        }

        // ---- the scene
        protected override void Build()
        {
            chance = new Random(Seed + 5);
            vessel = Scene.Add("PistonVessel", -2.35, 0, 0); shown = Scene.Display(vessel, "Display", 0.2, "A7F3D0");
            keys = Enumerable.Range(0, 3).Select(i => { var s = Scene.Label("", 0, 0, 0); s.Pixels = 13; return s; }).ToArray();
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 5.1) };

            when = Choice("time", "Time of the change", Times.ToArray(), Choices); factor = Choice("factor", "What is changed?", Factors, () => { how.Index = -1; Choices(); }); how = Choice("how", "How?", new[] { "" }, Chosen);
            draw = Button("draw", "Draw my graph", Draw, true); draw.Text = () => running ? "Drawing…" : "Draw my graph";
            favoured = Choice("favoured", "Which reaction is favoured?", Favours); because = Choice("because", "Why this reaction?", Reasons); kc = Choice("kc", "What happens to Kc?", KcWays); which = Choice("which", "", Letters);
            example = Button("example", "Show me how", Example, true); next = Button("next", "Next graph", Next, true); back = Button("back", "Back to my graphs", () => Open(last), false);
            look = Choice("look", "Look at", new[] { "The graph", "The container" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            bool Set() => !running && !now.Matched && !showing; bool Why() => now.Matched && !now.Finished && !running && !now.Test && now != rounds[0];
            when.Visible = () => now.Count > 1 && Set(); factor.Visible = () => Set() && now.Title != ""; how.Visible = () => Set() && factor.Index >= 0 && factor.Index < 3 && now.Title != "";
            draw.Visible = () => !now.Matched && !showing && now.Title != "" && !(now.Test && !Closed("Build a graph")); draw.Enabled = () => !running;
            favoured.Visible = because.Visible = kc.Visible = Why; which.Visible = () => Why() && !now.Named && now.Reasoned == 0;
            example.Visible = () => now == rounds[0] && !now.Matched && !running; next.Visible = () => now.Title != "" && !now.Test && !running && (now.Finished || now == rounds[0] && now.Matched); back.Visible = () => now.Test || now.Title == "";

            Read("Reaction", () => now.R.Equation + (now.HideHeat ? "" : now.R.Heat < 0 ? ", ΔH < 0" : ", ΔH > 0")); Formula = () => now.Told < 0 ? "" : Given_[now.Told].text;
            Table.Columns = new[] { new Column("Graph"), new Column("Change"), new Column("Favoured reaction"), new Column("K<sub>c</sub>") }; Table.Needed = 3; Table.MaxRows = 24;

            var demo = Make(Kinds.Concentration, 1, true, t => t[0] == Add + 1, Ammonia); demo.Title = "Example"; rounds.Add(demo);
            rounds.Add(Make(Kinds.Concentration, 1, true, t => t[0] >= Remove && t[0] != Catalyst)); rounds.Add(Make(Kinds.Rate, 2, true, t => t.Any(c => c < Smaller))); rounds.Add(Make(Kinds.Moles, 2, true, t => t.Any(c => c < Smaller) && t.Any(c => c >= Smaller)));
            rounds.Add(Make(Kinds.Concentration, 3, false)); for (int i = 1; i < rounds.Count; i++) rounds[i].Title = "Graph " + i;
            test = Make(Kinds.Concentration, 3, true, t => t.Select(FactorOf).OrderBy(f => f).SequenceEqual(new[] { 0, 1, 2 })); test.Test = true; test.Title = "The graph of the question";
            Open(rounds[0]); Message = "This is an example. Press Show me how, and watch the container and the two graphs."; Ask();
        }

        bool Closed(string concept) => Questions.Any(q => q.Concept == concept && q.Closed);

        void Open(Round q)
        {
            now = q; if (!q.Test && q.Title != "") last = q; running = showing = false; at = 0; mine = null; when.Options = Times.Take(q.Count).ToArray(); when.Index = 0; factor.Index = how.Index = -1; because.Index = favoured.Index = kc.Index = which.Index = -1;
            if (q.Mine == null) { q.Mine = Enumerable.Repeat(-1, q.Count).ToArray(); q.State = new int[q.Count]; q.Tries = new int[q.Count]; }
            double end = q.Last; bool rate = q.Kind == Kinds.Rate; board.Axes("Time", q.Kind == Kinds.Moles ? "Amount (mol)" : rate ? "Rate of reaction" : "Concentration (mol·dm⁻³)", 0, end * (rate ? 1.24 : 1.13), -0.1 * q.Max, 1.34 * q.Max);
            string[] names = rate ? new[] { "forward", "reverse" } : Enumerable.Range(0, q.R.Names.Length).Select(q.Name).ToArray(); var colours = Colour(q);
            for (int i = 0; i < q.Curves; i++) { int k = i; board.Given(i, colours[i], names[i], q.Sim.Run.Trace.Select(s => (s.Time, Values(q.Kind, s)[k]))); }
            for (int k = 0; k < q.Count; k++) board.Guide(k, First + Period * k, Times[k]);
            gas = new RatesEquilibriumGas(Scene, chance, q.R.Names, q.R.Nu) { Size = 0.068, Speed = 1.1 }.InCylinder(new V3(-2.35, 0, 0), 0.82, () => (0.68, 0.42 + Tall)); perDot = q.Sim.Run.Trace[0].N.Sum() / 44;
            which.Label = $"Which curve is {q.R.Names[q.Named ? 0 : q.R.Odd]}?"; clock = 0; Rest(q.Sim.Run.Trace[0]); if (q.Matched) { Simulate(q); clock = until = q.Last; board.Seen = clock; }
            Label(); Marks(); Choices(); Message = Invite();
        }

        void Label() { string t = Times[Math.Min(now.Reasoned, now.Count - 1)]; favoured.Label = $"At {t}: which reaction is favoured?"; because.Label = $"At {t}: why this reaction?"; kc.Label = $"At {t}: what happens to Kc?"; }
        static string[] Colour(Round q) => q.Kind == Kinds.Rate ? new[] { RatesEquilibriumGas.ForwardColour, RatesEquilibriumGas.ReverseColour } : Colours;
        string Invite()
        {
            if (now.Test) return "Choose a change for t₁, t₂ and t₃. Then check your answer at the question. Your graph is drawn after that.";
            if (now.Finished) return "This graph is finished. Go on to the next one."; if (now.Matched) return "Your graph matches. Now give the reason for the change at " + Times[now.Reasoned] + ".";
            string what = now.Kind == Kinds.Concentration ? "a concentration graph" : now.Kind == Kinds.Moles ? "a moles graph" : "a rate graph";
            return $"{now.Title} is {what}." + (now.Named ? "" : " The curves have only letters.") + (now.Count == 1 ? " What was changed at t₁?" : " Start with t₁. What jumps there, and what changes slowly?");
        }
        double Tall => Math.Min(2.9, 0.75 * volume);
        void Rest(RatesEquilibriumRun.Sample s) { volume = s.V; gas.Fill(s.N.Select(n => n / perDot).ToArray()); events = 0; }

        // ---- the learner's choices
        void Choices()
        {
            if (now == null) return; int k = Math.Max(0, when.Index);
            if (factor.Index < 0 && now.Mine[k] >= 0 || when.Index != at) { factor.Index = now.Mine[k] < 0 ? -1 : FactorOf(now.Mine[k]); how.Index = -1; }
            at = when.Index;
            if (factor.Index < 0) { menu = new int[0]; how.Options = new[] { "" }; how.Index = -1; return; }
            menu = Menu(now.R, now.Kind, factor.Index).ToArray(); how.Options = menu.Select(c => Say(now, c)).ToArray(); how.Index = Array.IndexOf(menu, now.Mine[k]);
            if (factor.Index == 3) { how.Index = 0; Chosen(); }
        }
        void Chosen()
        {
            if (how.Index < 0 || how.Index >= menu.Length || running || now.Matched) return; int k = Math.Max(0, when.Index), c = menu[how.Index]; if (now.Mine[k] == c) return;
            now.Mine[k] = c; for (int i = k; i < now.Count; i++) now.State[i] = 0; Marks();
            if (now.Test) Message = now.Mine.Any(m => m < 0) ? "Go on until t₁, t₂ and t₃ each have a change." : "All the times have a change. Check your answer at the question.";
        }
        /// <summary>What the learner chose, at the top of each part of the graph.</summary>
        void Marks()
        {
            for (int k = 0; k < 3; k++)
            {
                bool any = k < now.Count && now.Mine[k] >= 0 && now.Title != ""; int state = any ? now.State[k] : 0;
                board.Over(k, First + Period * (k + 0.5), 1.13 * now.Max, any ? Say(now, now.Mine[k]) : "", state > 0 ? "15803D" : state < 0 ? "B91C1C" : "0F172A");
            }
        }

        void Simulate(Round q) { mine = Simulate(q.R, q.Start, q.Mine.TakeWhile(c => c >= 0).ToArray()); Lines(); }
        void Lines() { for (int i = 0; i < now.Curves; i++) { int k = i; board.Mine(i, mine.Run.Trace.Select(s => (s.Time, Values(now.Kind, s)[k]))); } }

        void Draw()
        {
            if (running) return; int set = now.Mine.TakeWhile(c => c >= 0).Count(); if (set == 0) { Message = "First choose what is changed at t₁."; return; }
            int wrong = -1, from = Math.Max(0, Array.FindIndex(now.State, 0, set, v => v <= 0)); for (int k = set - 1; k >= 0; k--) if (now.Mine[k] != now.Target[k]) wrong = k;
            int stop = wrong >= 0 ? wrong : set - 1;
            mine = Simulate(now.R, now.Start, now.Mine.Take(stop + 1).ToArray()); Lines(); clock = Math.Max(0, First + Period * from - Before); if (from == 0) clock = 0; until = First + Period * (stop + 1); running = true; var s = mine.Run.At(clock); Rest(s); events = Passed(clock);
            Message = "Watch the container and your dark lines. Do they stay inside the pale lines?";
        }
        int Passed(double t) => mine.Parts.Count(p => p.After.Time <= t + 1e-9);

        void Example() { now.Mine[0] = now.Target[0]; factor.Index = 0; Choices(); Marks(); Draw(); Message = "H₂ is added at t₁. Its curve jumps at that moment. The other curves only change slowly, because the reaction makes the change."; }

        /// <summary>Shows a graph that belongs to a question. With drawn, the learner's lines run over it as well.</summary>
        void Demo(Round q, bool drawn, string say)
        {
            q.Mine = null; Open(q); if (drawn) { now.Mine = (int[])now.Target.Clone(); mine = Simulate(q.R, q.Start, q.Target); Lines(); until = q.Last; running = true; } showing = true; Message = say;
        }

        void Finish()
        {
            running = false; int stop = mine.Parts.Count - 1; if (showing) { return; }
            for (int k = 0; k <= stop; k++) now.State[k] = now.Mine[k] == now.Target[k] ? 1 : -1; Marks();
            if (now.State[stop] < 0) { now.Tries[stop]++; if (when.Index != stop) { when.Index = stop; Choices(); } Message = Hint(now, stop, now.Mine[stop], mine.Parts[stop]); return; }
            if (stop + 1 < now.Count) { when.Index = stop + 1; Choices(); Message = $"The graphs match up to here. Now choose the change at {Times[stop + 1]}."; return; }
            now.Matched = true; if (now == rounds[0]) { Message = "The dark lines ran inside the pale lines, so the change was right. More H₂ favours the forward reaction. Now try it yourself."; return; }
            if (now.Test) { Message = "This is the right graph. Every dark line runs inside a pale one."; now.Finished = true; return; }
            Message = "Your graph matches the given one. Now give the reason for the change at t₁, and record it.";
        }

        /// <summary>What to look at, without the answer.</summary>
        static string Hint(Round q, int k, int c, Part p)
        {
            string t = Times[k]; int right = q.Target[k]; if (q.Told >= 0 && c >= Given_[q.Told].from && c <= Given_[q.Told].to) return $"Your curves have the right shape at {t}, but the problem says: {Lower(Given_[q.Told].text)}. Which other change does this?";
            var want = Look(q.Kind, q.Sim.Parts[k], q.Max); var got = Look(q.Kind, p, q.Max); int n = want.Length, jumps = want.Count(s => s.jump != 0), mine = got.Count(s => s.jump != 0);
            string curves(int j) => j == 0 ? "no curve jumps" : j == n ? n == 2 ? "both curves jump" : "all the curves jump" : j == 1 ? "only one curve jumps" : $"{j} curves jump";
            if (want.All(s => s == (0, 0))) return $"In the given graph nothing happens at {t}. All the lines stay horizontal. Which change does not disturb this graph?";
            if (got.All(s => s == (0, 0))) return $"Your lines stay horizontal at {t}, but the given ones do not. Look at them again.";
            if (jumps != mine) return $"Look at the moment {t} itself. In the given graph {curves(jumps)}. In yours {curves(mine)}. " + (jumps == 0 ? "Which change gives only a slow change?" : jumps == n && q.Kind != Kinds.Rate ? "What changes every concentration at once?" : jumps == n ? "What changes both rates at once?" : "What changes only one curve at once?");
            if (jumps > 0 && jumps < n && Enumerable.Range(0, n).Any(i => want[i].jump != 0 && got[i].jump == 0)) return $"One curve jumps at {t}, but it is not the one that jumps in yours. Which curve is it?";
            if (jumps > 0 && Enumerable.Range(0, n).Any(i => want[i].jump * got[i].jump < 0)) { string way = want.First(s => s.jump != 0).jump > 0 ? "up" : "down"; return jumps == 1 ? $"At {t} the given curve jumps {way}, and yours jumps the other way." : $"At {t} the given curves jump {way}, and yours jump the other way."; }
            if (q.Kind == Kinds.Rate && want.All(s => s.drift == 0)) return $"At {t} both given rates jump equally, and then stay the same. In your graph one rate jumps more than the other.";
            if (q.Kind == Kinds.Rate) return $"The moment {t} looks right. But which rate jumps the most in the given graph? That reaction is favoured.";
            return $"After {t} the given curves go one way, and yours go the other way. Which reaction is favoured in the given graph? Which change does that when ΔH {(q.R.Heat < 0 ? "<" : ">")} 0?";
        }
        static string Lower(string s) => s.Substring(0, 1).ToLowerInvariant() + s.Substring(1);

        void Next()
        {
            int i = rounds.IndexOf(now); if (i + 1 == rounds.Count) { int k = Random.Next(5); var kind = k < 2 ? Kinds.Concentration : k < 4 ? Kinds.Rate : Kinds.Moles; var q = Make(kind, kind == Kinds.Moles ? 2 : 3, kind == Kinds.Rate || Random.Next(2) == 0); q.Title = "Graph " + rounds.Count; rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (showing || now.Test) { Message = "Go back to your graphs first."; return null; } if (now == rounds[0]) { Message = "This is only the example. Record the graphs that you make yourself."; return null; }
            if (running || !now.Matched) { Message = "First make your graph match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            int k = now.Reasoned, c = now.Target[k]; var r = now.R; if (!now.Named && k == 0 && which.Index < 0 || favoured.Index < 0 || because.Index < 0 || kc.Index < 0) { Message = $"Answer every question about {Times[k]} first."; return null; }
            if (!now.Named && k == 0 && which.Index != now.Letter[r.Odd]) { Message = $"Look at the curves after each jump. {r.Names[r.Odd]} is alone on its side of the equation. So its curve moves against the other two."; return null; }
            if (favoured.Index != Favoured(r, c))
            {
                Message = c < Smaller ? "The system works against the change. Which reaction does that? Look at the direction of the curves after the jump." : FactorOf(c) == 1 ? "Count the moles of gas on each side of the equation. Which reaction works against the change in pressure?"
                    : c == Catalyst ? "A catalyst speeds up both reactions equally. Is one of them then favoured?" : $"ΔH {(r.Heat < 0 ? "<" : ">")} 0 for the forward reaction. Is it then exothermic or endothermic? Which one works against the change?"; return null;
            }
            if (because.Index != Reason(r, c)) { Message = $"The {(favoured.Index == 2 ? "first answer" : Favours[favoured.Index].ToLowerInvariant() + " reaction")} is right. The reason must belong to this change: {Lower(Say(now, c))}."; return null; }
            if (kc.Index != KcWay(r, c)) { Message = KcWay(r, c) == 2 ? "Only one kind of change gives Kc another value. Was that the change here?" : "The temperature changed, so Kc changes. Are there now more products or fewer products at equilibrium?"; return null; }
            now.Reasoned++; now.Finished = now.Reasoned == now.Count; favoured.Index = because.Index = kc.Index = -1; Label();
            Message = now.Finished ? "Recorded. This graph is finished. Go on to the next one." : $"Recorded. Now give the reason for the change at {Times[now.Reasoned]}.";
            return new Cell[] { $"{(now.Kind == Kinds.Moles ? "Moles" : now.Kind.ToString())}, {Times[k]}", c < Smaller && now.Kind != Kinds.Rate ? (c < Remove ? "Add " : "Remove ") + r.Names[c % 4] : Say(now, c), Favours[Favoured(r, c)], KcWays[KcWay(r, c)] };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Pace; if (clock >= until) { clock = until; Finish(); } board.Seen = clock; }
            var s = mine != null ? mine.Run.At(clock) : now.Sim.Run.Trace[0]; volume = dt == 0 ? s.V : Ease(volume, s.V, 9, dt); vessel["Piston"].Move = new V3(0, Tall, 0);
            var want = s.N.Select(n => n / perDot).ToArray(); int passed = mine == null ? 0 : Passed(clock);
            if (passed != events)
            {   // Something was added or taken away: it goes in at the inlet, or disappears, at once.
                events = passed; var have = Enumerable.Range(0, want.Length).Select(k => (double)gas.Count(k)).ToArray(); int c = passed > 0 ? now.Mine[passed - 1] : Catalyst;
                if (c < Smaller) { have[c % 4] = want[c % 4]; gas.Fill(have, vessel.Anchor("Inlet") + new V3(-0.35, 0, 0)); }
            }
            Scene.Dots.Clear(); gas.Speed = 1.1 * Math.Sqrt(s.T / now.R.T); gas.Step(dt, want, 1.4);
            double px = Scene.Pixel; int m = now.R.Names.Length; for (int g = 0; g < 3; g++) { keys[g].Visible = g < m; if (g >= m) continue; double x = -2.35 + (g - (m - 1) / 2.0) * 0.86; gas.One(g, new V3(x, 4.75, 0), new V3(1, 0, 0), 0.085); keys[g].Text = now.R.Names[g]; keys[g].At = new V3(x, 4.75 - 0.14 - 12 * px, 0); }
            shown.Text = Num(s.T, 0) + " K"; double hot = Math.Max(0, Math.Min(1, (s.T - now.R.T) / 60)), cold = Math.Max(0, Math.Min(1, (now.R.T - s.T) / 60)); vessel["Coil"].Colour = Mix(Mix("8A939C", "F0522B", hot), "60A5FA", cold); vessel["Coil"].Glow = hot;
            bool beside = board.ShowsBeside; vessel.Visible = shown.Visible = beside; if (!beside) { Scene.Dots.Clear(); foreach (var k in keys) k.Visible = false; }
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        // ---- the questions
        void Ask()
        {
            var one = Make(Kinds.Concentration, 1, true, t => FactorOf(t[0]) == 1); one.Title = ""; bool small = one.Target[0] == Smaller; string jump = small ? "up" : "down", other = small ? "down" : "up";
            Questions.Add(new Question
            {
                Concept = "Read a concentration graph", Marks = 2, Ask = "Press Show me. The graph shows the concentrations in a closed container. What was done at t₁? Choose the answer with the right reason.",
                Options = new[] { $"The volume was made {(small ? "SMALLER" : "LARGER")}, because all the concentrations jump {jump} at the same moment", $"The volume was made {(small ? "LARGER" : "SMALLER")}, because all the concentrations jump {jump} at the same moment", $"The gas was {(small ? "HEATED" : "COOLED")}, because all the concentrations jump {jump} at the same moment", $"One of the gases was {(small ? "ADDED" : "REMOVED")}, because the curves jump at t₁" },
                Why = $"c = n / V. At the moment t₁ the amounts are still the same, so {(small ? "a smaller" : "a larger")} volume changes every concentration at once.",
                Slips = { new Slip { Option = 1, Code = "volume-swapped", Help = "Use c = n / V. What happens to c when V becomes larger?" }, new Slip { Option = 2, Code = "temperature-jumps", Help = "Heat changes the rates at once. Can it change an amount at once?" }, new Slip { Option = 3, Code = "one-gas", Help = "If one gas is added or removed, how many curves jump?" } },
                Show = () => Demo(one, false, "Look at the moment t₁ first. How many curves jump?"), Prove = () => Demo(one, true, small ? "The piston goes in, and every concentration jumps up." : "The piston goes out, and every concentration jumps down.")
            });

            // A graph of rates, where the learner finds the sign of ΔH.
            var heat = Make(Kinds.Rate, 1, true, t => t[0] == Heat); heat.Title = ""; heat.HideHeat = true; heat.Told = -1; bool endo = heat.R.Heat > 0; string more = endo ? "forward" : "reverse", less = endo ? "reverse" : "forward";
            Questions.Add(new Question
            {
                Concept = "Find ΔH from a rate graph", Marks = 3, Ask = $"Press Show me. The TEMPERATURE of this mixture is INCREASED at t₁: {heat.R.Equation}. Is the forward reaction EXOTHERMIC or ENDOTHERMIC? Choose the answer with the right reason.",
                Options = new[]
                {
                    $"{(endo ? "ENDOTHERMIC" : "EXOTHERMIC")}: the {more} rate increases more, and an increase in temperature favours the endothermic reaction",
                    $"{(endo ? "EXOTHERMIC" : "ENDOTHERMIC")}: the {more} rate increases more, and an increase in temperature favours the exothermic reaction",
                    "EXOTHERMIC: both rates increase when the temperature increases", "ENDOTHERMIC: both rates increase when the temperature increases"
                },
                Why = $"Both rates increase, but the {more} rate increases more. So the {more} reaction is favoured, and it must be the endothermic one.{(endo ? "" : " The forward reaction is then exothermic.")}",
                Slips = { new Slip { Option = 1, Code = "heat-favours-exo", Help = "The system works against the change. Which reaction uses up heat?" }, new Slip { Option = 2, Code = "both-rates", Help = "Both rates always increase with temperature. What is the difference between them here?" }, new Slip { Option = 3, Code = "both-rates", Help = "Both rates always increase with temperature. What is the difference between them here?" } },
                Show = () => Demo(heat, false, "Compare the two jumps at t₁. Which rate changes the most?"), Prove = () => Demo(heat, true, $"The {more} rate jumps higher. For a while the {more} reaction is faster.")
            });

            Questions.Add(new Question
            {
                Concept = "Build a graph", Marks = 6, Uses = new[] { "time", "factor", "how" }, Ask = $"Press Show me. This graph is for {test.R.Equation}, with ΔH {(test.R.Heat < 0 ? "<" : ">")} 0. Choose the change that was made at t₁, at t₂ and at t₃. Then check your answer.",
                Check = Judge, Solve = () => { if (now != test) Open(test); for (int k = 0; k < 3; k++) test.Mine[k] = test.Target[k]; factor.Index = -1; Choices(); Marks(); },
                Why = string.Join(" ", Enumerable.Range(0, 3).Select(k => $"At {Times[k]}: {Lower(Say(test, test.Target[k]))}, because {Shape(test, k)}.")),
                Show = () => { if (now != test) Open(test); else Message = Invite(); },
                Prove = () => { for (int k = 0; k < 3; k++) { test.Mine[k] = test.Target[k]; test.State[k] = 0; } test.Matched = test.Finished = false; Open(test); Draw(); Message = "Watch the three changes. The dark lines are drawn with the right answers."; }
            });
            int hotAt = Array.FindIndex(test.Target, c => FactorOf(c) == 2); bool up = KcWay(test.R, test.Target[hotAt]) == 0;
            Questions.Add(new Question
            {
                Concept = "What changes Kc", Marks = 2, KeepOrder = true, Right = hotAt, Ask = "Look at the graph of question 3 again. At which time does the equilibrium constant, K<sub>c</sub>, get a new value?", Options = Times.Append("At all three times").ToArray(),
                Why = $"Only a change in temperature changes K<sub>c</sub>, and that is at {Times[hotAt]}. There K<sub>c</sub> becomes {(up ? "larger" : "smaller")}.",
                Slips = Enumerable.Range(0, 3).Where(k => k != hotAt).Select(k => new Slip { Option = k, Code = FactorOf(test.Target[k]) == 1 ? "kc-with-pressure" : "kc-with-concentration", Help = "Here the concentrations change until K<sub>c</sub> has its old value again. What is the only condition that changes K<sub>c</sub>?" }).Append(new Slip { Option = 3, Code = "kc-always-changes", Help = "K<sub>c</sub> is a constant at one temperature." }).ToList(),
                Show = () => Open(test)
            });
            Questions.Add(new Question
            {
                Concept = "Moles against concentration", Marks = 2, Ask = "The piston of a container with SO₂, O₂ and SO₃ at equilibrium is pushed in at t₁. The temperature stays the same: 2SO₂(g) + O₂(g) ⇌ 2SO₃(g). How does the curve of SO₃ on a MOLES–time graph look from t₁?",
                Options = new[] { "It has no jump, and then rises slowly until it is horizontal again", "It jumps up, and then rises slowly until it is horizontal again", "It has no jump, and then falls slowly until it is horizontal again", "It stays horizontal, because nothing was added" },
                Why = "Pushing the piston in doesn't add any gas, so no amount jumps. The forward reaction is favoured, because it makes fewer moles of gas. So the amount of SO₃ rises slowly.",
                Slips = { new Slip { Option = 1, Code = "moles-jump", Help = "The CONCENTRATION jumps, because V changes. Does n change at that moment?" }, new Slip { Option = 2, Code = "pressure-wrong-way", Help = "Count the moles of gas on each side. Which reaction lowers the pressure?" }, new Slip { Option = 3, Code = "no-shift", Help = "Nothing was added, but the equilibrium was disturbed. What does the system do then?" } },
                Prove = () => Demo(squeeze ??= Squeeze(), true, "No curve jumps on a moles graph when the piston moves. The curve of SO₃ rises slowly.")
            });
            Questions.Add(new Question
            {
                Concept = "A catalyst at equilibrium", Marks = 3, Rights = new[] { 0, 1, 2 }, Ask = "A catalyst is added to a mixture that is at equilibrium. Choose ALL the statements that are true.",
                Options = new[] { "The forward and the reverse rate increase equally", "The amount of product stays the same", "The value of K<sub>c</sub> stays the same", "The amount of product increases", "Only the rate of the forward reaction increases" },
                Why = "A catalyst lowers the activation energy of both reactions. Both rates jump equally, so the equilibrium is not disturbed.",
                Slips = { new Slip { Option = 3, Code = "catalyst-yield", Help = "If both rates increase equally, does one reaction win?" }, new Slip { Option = 4, Code = "catalyst-forward", Help = "The activation energy becomes lower for both directions." } }
            });
        }
        Round squeeze; static Round Squeeze() { var q = new Round { R = Sulphur, Kind = Kinds.Moles, Start = Sulphur.Starts[1], Target = new[] { Smaller } }; Prepare(q); q.Told = 0; return q; }

        static string Shape(Round q, int k)
        {
            int c = q.Target[k]; if (c < Smaller) return $"only the curve of {q.Name(c % 4)} jumps {(c < Remove ? "up" : "down")}"; if (FactorOf(c) == 1) return $"all the curves jump {(c == Smaller ? "up" : "down")}";
            return $"no curve jumps, and the {(Favoured(q.R, c) == 0 ? "forward" : "reverse")} reaction, which is {(c == Heat ? "endothermic" : "exothermic")}, is favoured";
        }

        Verdict Judge()
        {
            if (now != test) return Verdict.Unread("Press Show me to see the graph first."); if (test.Mine.Any(c => c < 0)) return Verdict.Unread("Choose a change for t₁, t₂ and t₃ first.");
            int good = Enumerable.Range(0, 3).Count(k => test.Mine[k] == test.Target[k]); if (good == 3) return Verdict.Right();
            int bad = Enumerable.Range(0, 3).First(k => test.Mine[k] != test.Target[k]); var part = Simulate(test.R, test.Start, test.Target.Take(bad).Append(test.Mine[bad]).ToArray()).Parts[bad];
            int a = test.Mine[bad], b = test.Target[bad]; string code = FactorOf(a) != FactorOf(b) ? "wrong-factor" : FactorOf(a) == 0 && a % 4 != b % 4 ? "wrong-gas" : "wrong-direction";
            return Verdict.Wrong(code, $"{(good == 0 ? "None" : good == 1 ? "One" : "Two")} of the three changes {(good == 2 ? "are" : "is")} right. {Hint(test, bad, a, part)}", good / 3.0);
        }

        // ---- for the tests
        public string[] TargetWords() => now.Target.Select(c => Say(now, c)).ToArray();
        public int[] Target() => (int[])now.Target.Clone();
        public GraphBoard Board => board;
    }
}
