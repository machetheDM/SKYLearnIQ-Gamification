using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished graph of the maximum kinetic energy of the photoelectrons against the frequency of the light. The learner picks
    /// the metal and the brightness of the lamp so that the photocell makes the same graph. The metal moves the line along the
    /// frequency axis; the gradient is always Planck's constant; the brightness changes nothing on this graph.
    /// </summary>
    public class RecreatePhotoGraph : Experiment
    {
        public const int Metal = 0, Bright = 1, Count = 2;
        const double H = 0.663, E = 1.6, Top = 16;                    // 10⁻¹⁹ J per 10¹⁴ Hz; 1 eV = 1,6 × 10⁻¹⁹ J; the highest frequency on the graph
        // Accepted work functions of clean metals, as in the photoelectric lab.
        static readonly (string name, double work)[] Metals = { ("Caesium", 2.14 * E), ("Sodium", 2.36 * E), ("Calcium", 2.87 * E), ("Zinc", 4.30 * E) };
        static readonly string[] Brights = { "Dim", "Bright" };
        static readonly string[] Gradients = { "Planck's constant, h", "The work function", "The threshold frequency", "The intensity of the light" };
        static readonly string[] Crossings = { "The threshold frequency", "The work function", "Planck's constant", "The speed of the electrons" };

        /// <summary>E<sub>k(max)</sub> in 10⁻¹⁹ J for a frequency in 10¹⁴ Hz: zero below the threshold frequency.</summary>
        public static double Energy(int metal, double f) => Math.Max(0, H * f - Metals[metal].work);
        public static double Threshold(int metal) => Metals[metal].work / H;
        static IEnumerable<(double x, double y)> Curve(int metal) { double f0 = Threshold(metal); yield return (0, 0); yield return (f0, 0); yield return (Top, Energy(metal, Top)); }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop cell, lamp; Sign card; LabChoice metal, bright, gradient, crossing, look; LabChoice[] settings;

        public override string Id => "photoelectric-recreate-graph";
        public override string Title => "Recreate the graph: the photoelectric effect";
        public override string Topic => "Photoelectric effect";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished graph of the maximum kinetic energy of photoelectrons against the frequency of the light. Choose the metal and the lamp that make the same graph, and say what the gradient and the intercept mean.";
        public override string[] Method => new[]
        {
            "Read where the line meets the frequency axis: below that frequency no electrons are released.",
            "Choose the metal of the photocell, and the brightness of the lamp.",
            "Shine the light at every frequency, and draw. Your line is the dark one: it must run inside the pale line.",
            "If it doesn't, read the hint and choose again. When the lines match, say what the gradient and the crossing mean."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The frequency of the light, the metal and the brightness"), ("Dependent", "The maximum kinetic energy of the photoelectrons"), ("Controlled", "The metal and the brightness during one line") };
        public override string[] Safety => new[] { "Ultraviolet light harms the eyes and the skin. Never look into an ultraviolet lamp." };
        public override string Model => "Every photon gives all its energy to one electron. The fastest electrons lose none of it on the way out of the metal.";
        public override string[] DataSheet => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", "E = hf and W<sub>0</sub> = hf<sub>0</sub>", "h = 6,63 × 10⁻³⁴ J·s", "Work functions here: caesium 2,14 eV, sodium 2,36 eV, calcium 2,87 eV, zinc 4,30 eV; 1 eV = 1,6 × 10⁻¹⁹ J" };

        Round Make(params int[] free) => new Round { Target = new[] { Random.Next(Metals.Length), Random.Next(2) }, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };

        protected override void Build()
        {
            cell = Scene.Add("Photocell", -2.5, 0, 0); cell.Scale = 0.38; cell.Tap = "draw";
            lamp = Scene.Add("LightSource", -1.75, 1.9, 0); lamp.Scale = 0.45; lamp.Turn = new V3(0, 0, 230);
            card = Scene.Label("", -2.4, 2.9, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 4.2) };
            metal = Choice("metal", "Metal of the photocell", Metals.Select(m => m.name).ToArray(), Chosen); bright = Choice("bright", "Brightness of the lamp", Brights, Chosen); settings = new[] { metal, bright };
            var draw = Button("draw", "Shine the light and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Shine the light and draw";
            gradient = Choice("gradient", "The gradient of this line is …", Gradients); crossing = Choice("crossing", "Where the line meets the frequency axis, it shows …", Crossings);
            var next = Button("next", "Next graph", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The photocell" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            gradient.Visible = crossing.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Graph"), new Column("Metal"), new Column("Threshold frequency", "× 10¹⁴ Hz", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Metal)); rounds.Add(Make(Metal, Bright)); rounds.Add(Make(Metal, Bright));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Graph " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; gradient.Index = crossing.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Frequency (× 10¹⁴ Hz)", "Eₖ₍ₘₐₓ₎ (× 10⁻¹⁹ J)", 0, Top + 0.6, 0, 8.5, 2, 1);
            board.Given(0, "7C3AED", "", Curve(q.Target[Metal]));
            if (q.Matched) { board.Mine(0, Curve(q.Mine[Metal])); clock = Top; board.Seen = Top; } else board.NoMine();
            Message = q.Finished ? "This graph is finished. Go on to the next one." : q.Matched ? "Your line matches. Now say what the graph shows, and record it."
                : $"{q.Title}: the maximum kinetic energy of the electrons against the frequency of the light. " + (q.Free[Bright] ? "Choose the metal and the brightness, and draw." : "Choose the metal, and draw.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose the {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, Curve(now.Mine[Metal])); clock = 0; board.Seen = 0; running = true; Message = "The lamp sweeps from low to high frequency. Watch your dark line.";
        }

        void Finish()
        {
            running = false;
            if (now.Mine[Metal] != now.Target[Metal]) { Message = Hint(now.Target[Metal], now.Mine[Metal]); return; }
            now.Matched = true;
            Message = "Your line matches." + (now.Free[Bright] ? $" The lamp was {Brights[now.Mine[Bright]].ToLowerInvariant()}{(now.Mine[Bright] == now.Target[Bright] ? "" : ", not as in the given graph, and it still matches")}: brightness gives more photons each second, not photons with more energy." : "") + " Now say what the graph shows.";
        }

        /// <summary>What to read on the graph, without the answer.</summary>
        public static string Hint(int want, int got)
        {
            bool later = Threshold(want) > Threshold(got);
            return $"Your line meets the frequency axis {(later ? "to the left of" : "to the right of")} the given one, so its threshold frequency is too {(later ? "low" : "high")}. A metal with a {(later ? "larger" : "smaller")} work function needs photons with {(later ? "more" : "less")} energy. The gradient is the same for every metal.";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Metal, Bright); q.Title = "Graph " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your line match the given one."; return null; } if (now.Finished) { Message = "This graph is recorded already. Go on to the next one."; return null; }
            if (gradient.Index < 0 || crossing.Index < 0) { Message = "Answer both questions about the graph first."; return null; }
            if (gradient.Index != 0) { Message = "E = W₀ + Eₖ₍ₘₐₓ₎ and E = hf, so Eₖ₍ₘₐₓ₎ = hf − W₀. Which number is in front of f?"; return null; }
            if (crossing.Index != 0) { Message = "On the frequency axis Eₖ₍ₘₐₓ₎ is zero: the photons have just enough energy. Which frequency is that?"; return null; }
            now.Finished = true; gradient.Index = crossing.Index = -1; Message = "Recorded. This graph is finished. Go on to the next one.";
            return new Cell[] { now.Title, Metals[now.Target[Metal]].name, Math.Round(Threshold(now.Target[Metal]), 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Top / 3; if (clock >= Top) { clock = Top; Finish(); } board.Seen = clock; }
            int m = now.Mine[Metal]; string f = running ? $"\n{Num(clock, 1)} × 10¹⁴ Hz" : "";
            card.Text = $"{(m >= 0 ? Metals[m].name : "? metal")}, {(now.Mine[Bright] >= 0 ? Brights[now.Mine[Bright]].ToLowerInvariant() : "?")} lamp{f}";
            bool beside = board.ShowsBeside; cell.Visible = lamp.Visible = card.Visible = beside;
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Work function from the graph", Marks = 3, Unit = "× 10⁻¹⁹ J", Within = 0.02,
                Ask = "The line of a metal meets the frequency axis at 5,5 × 10¹⁴ Hz. Calculate the work function of the metal. h = 6,63 × 10⁻³⁴ J·s.",
                Answer = () => 6.63 * 5.5 / 10, Slips = { new Slip { Code = "frequency-for-work", Value = () => 5.5, Help = "The crossing is the threshold frequency. The work function is h times it." } },
                Working = () => new[] { "W₀ = hf₀", "= (6,63 × 10⁻³⁴)(5,5 × 10¹⁴)", "= 3,65 × 10⁻¹⁹ J" }
            });
            Questions.Add(new Question
            {
                Concept = "A brighter lamp", Marks = 2, Ask = "The lamp is made brighter, at the same frequency above the threshold. What happens to the maximum kinetic energy of the electrons?",
                Options = new[] { "It stays the same", "It increases", "It decreases" }, Right = 0,
                Why = "A brighter lamp sends more photons each second, so more electrons come out and the current is larger. Each photon still has the energy hf.",
                Slips = { new Slip { Option = 1, Code = "brighter-faster", Help = "Brighter light has more photons. Does each photon have more energy?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Two metals on one graph", Marks = 2, Ask = "The lines of two metals are drawn on the same graph. How do they compare?",
                Options = new[] { "They are parallel, and the metal with the larger work function is further to the right", "They have different gradients", "They meet the frequency axis at the same point", "They are parallel, and the metal with the larger work function is further to the left" }, Right = 0,
                Why = "The gradient is h for every metal. A larger work function needs a higher threshold frequency, so the line starts further to the right.",
                Slips = { new Slip { Option = 1, Code = "gradient-differs", Help = "The gradient is Planck's constant. Is that different for another metal?" }, new Slip { Option = 3, Code = "threshold-side", Help = "A larger work function needs photons with more energy, so a higher frequency." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static int MetalCount => Metals.Length;
    }
}
