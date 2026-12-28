using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A finished titration curve: the pH in the flask against the volume of 0,1 mol·dm⁻³ NaOH added. The learner sets the acid
    /// in the flask so that it makes the same curve: a weak acid starts higher, rises in a buffer region and has its equivalence
    /// point above 7; the concentration and the volume of the acid set where the steep part comes (moles of base = moles of acid)
    /// and, with the strength, where the curve starts. Each curve has one setting.
    /// </summary>
    public class RecreatePhCurve : Experiment
    {
        public const int Strength = 0, Concentration = 1, Volume = 2, Count = 3;
        public const double Base = 0.1, Wide = 50, Kw = 1e-14, WeakKa = 1.8e-5;
        static readonly double[] Concentrations = { 0.06, 0.1, 0.14 }, Volumes = { 20, 25 };
        static readonly string[] StrengthWords = { "HCl: strong", "CH₃COOH: weak" }, ConcentrationWords = { "0,06 mol·dm⁻³", "0,10 mol·dm⁻³", "0,14 mol·dm⁻³" }, VolumeWords = { "20 cm³ in the flask", "25 cm³ in the flask" };
        static readonly string[] Steeps = { "The equivalence point: the moles of base equal the moles of acid", "The point where the acid is used up halfway", "The end of the titration, where the burette is empty" };
        static readonly string[] Starts = { "The strength and the concentration of the acid", "The volume of acid in the flask", "The concentration of the base" };

        public class Titration
        {
            public readonly int[] Set; public readonly bool Weak; public readonly double Ca, Va;
            public Titration(int[] set) { Set = (int[])set.Clone(); Weak = set[Strength] == 1; Ca = Concentrations[set[Concentration]]; Va = Volumes[set[Volume]]; }
            public double Equivalence => Ca * Va / Base;
            /// <summary>The pH from the charge balance, [H₃O⁺] + [Na⁺] = [A⁻] + [OH⁻], solved by halving.</summary>
            public double Ph(double v)
            {
                double vt = Va + v, a = Ca * Va / vt, na = Base * v / vt, ka = Weak ? WeakKa : 1e6, lo = 0, hi = 14;
                for (int i = 0; i < 60; i++)
                {
                    double ph = (lo + hi) / 2, h = Math.Pow(10, -ph), excess = h + na - ka * a / (ka + h) - Kw / h;
                    if (excess > 0) lo = ph; else hi = ph;
                }
                return (lo + hi) / 2;
            }
            public bool Same(Titration o) => Set.SequenceEqual(o.Set);
            public IEnumerable<(double x, double y)> Curve() { for (int i = 0; i <= 250; i++) { double v = Wide * i / 250; yield return (v, Ph(v)); } }
        }

        class Round { public int[] Target, Mine; public bool[] Free; public bool Matched, Finished; public string Title = ""; }
        readonly List<Round> rounds = new List<Round>(); Round now; double clock; bool running;
        GraphBoard board; Prop flask, burette; Sign card; LabChoice strength, concentration, volume, steep, start, look; LabChoice[] settings;

        public override string Id => "ph-recreate-curve";
        public override string Title => "Recreate the graph: a titration curve";
        public override string Topic => "Acids and bases";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "You get a finished titration curve: pH against the volume of NaOH added. Set the acid, its concentration and its volume so that the titration makes the same curve, and say what the steep part and the start show.";
        public override string[] Method => new[]
        {
            "Read the curve: where does it start, is there a gentle rise before the steep part, and at what volume is the steep part?",
            "Set the free settings. The others are given.",
            "Titrate and draw. Your curve is the dark line: it must run inside the pale line.",
            "If it leaves the pale line, read the hint, change one setting, and titrate again.",
            "When the curves match, say what the steep part and the start show, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The volume of NaOH added"), ("Dependent", "The pH in the flask"), ("Controlled", "The base: 0,1 mol·dm⁻³ NaOH; 25 °C") };
        public override string[] Safety => new[] { "Wear goggles. Acids and bases burn skin and eyes." };
        public override string Model => "The pH comes from the balance of the charges in the flask. K<sub>a</sub>(CH₃COOH) = 1,8 × 10⁻⁵ and K<sub>w</sub> = 1 × 10⁻¹⁴. A pH meter reads it all the way.";
        public override string[] DataSheet => new[] { "n = cV", "At the equivalence point n(base) = n(acid) for a monoprotic acid", "pH = −log[H₃O⁺]" };

        Round Make(params int[] free)
        {
            var t = new[] { Random.Next(2), Random.Next(3), Random.Next(2) };
            return new Round { Target = t, Free = Enumerable.Range(0, Count).Select(i => free.Contains(i)).ToArray() };
        }

        protected override void Build()
        {
            flask = Scene.Add("Flask", -2.6, 0, 0); flask.Liquid.Volume = 25; flask.Liquid.Colour = "E5EEF6"; flask.Liquid.Alpha = 0.6;
            burette = Scene.Add("Burette", -2.6, 1.45, 0); burette.Scale = 0.55; burette.Liquid.Colour = "DCEBF5"; burette.Liquid.Alpha = 0.6; burette.Liquid.Volume = burette.Model.Capacity * 0.9;
            card = Scene.Label("", -2.0, 3.2, 0.3, 0.15); card.Pixels = 12;
            board = new GraphBoard(Scene, -0.6, 0.15) { Beside = (-3.85, -1.0, -0.4, 3.2) };
            strength = Choice("strength", "Acid", StrengthWords, Chosen); concentration = Choice("concentration", "Concentration of the acid", ConcentrationWords, Chosen); volume = Choice("volume", "Volume of acid", VolumeWords, Chosen);
            settings = new[] { strength, concentration, volume };
            var draw = Button("draw", "Titrate and draw", Draw, true); draw.Text = () => running ? "Drawing…" : "Titrate and draw";
            steep = Choice("steep", "The middle of the steep part is …", Steeps); start = Choice("start", "The pH at the start shows …", Starts);
            var next = Button("next", "Next curve", Next, true);
            look = Choice("look", "Look at", new[] { "The graph", "The titration" }, () => board.LookBeside = look.Index == 1); look.Visible = () => board.Narrow;
            for (int i = 0; i < Count; i++) { int k = i; settings[k].Visible = () => !running && !now.Matched; settings[k].Enabled = () => now.Free[k]; }
            draw.Visible = () => !now.Matched; draw.Enabled = () => !running;
            steep.Visible = start.Visible = () => now.Matched && !now.Finished && !running; next.Visible = () => now.Finished && !running;
            Table.Columns = new[] { new Column("Curve"), new Column("Acid"), new Column("Equivalence volume", "cm³", 1), new Column("pH at equivalence", "", 1) }; Table.Needed = 3; Table.MaxRows = 24;
            rounds.Add(Make(Strength)); rounds.Add(Make(Concentration)); rounds.Add(Make(Volume)); rounds.Add(Make(Strength, Concentration)); rounds.Add(Make(Strength, Concentration, Volume));
            for (int i = 0; i < rounds.Count; i++) rounds[i].Title = "Curve " + (i + 1);
            Open(rounds[0]); Ask();
        }

        void Open(Round q)
        {
            now = q; running = false; clock = 0; steep.Index = start.Index = -1;
            if (q.Mine == null) q.Mine = q.Target.Select((v, i) => q.Free[i] ? -1 : v).ToArray();
            for (int i = 0; i < Count; i++) settings[i].Index = q.Mine[i];
            board.Axes("Volume of NaOH added (cm³)", "pH", 0, Wide * 1.03, 0, 14, 5, 2);
            board.Given(0, "0891B2", "", new Titration(q.Target).Curve());
            if (q.Matched) { board.Mine(0, new Titration(q.Mine).Curve()); clock = Wide; board.Seen = Wide; } else board.NoMine();
            var free = Enumerable.Range(0, Count).Where(i => q.Free[i]).ToArray();
            Message = q.Finished ? "This curve is finished. Go on to the next one." : q.Matched ? "Your curve matches. Now say what it shows, and record it."
                : $"{q.Title}: 0,1 mol·dm⁻³ NaOH is added to an acid. " + (free.Length == 1 ? $"Choose: {settings[free[0]].Label.ToLowerInvariant()}, and titrate." : free.Length == Count ? "Choose every setting." : "Choose the free settings. The others are given.");
        }

        void Chosen() { if (now == null || running || now.Matched) return; for (int i = 0; i < Count; i++) if (now.Free[i]) now.Mine[i] = settings[i].Index; }

        void Draw()
        {
            if (running) return; Chosen(); int missing = Array.FindIndex(now.Mine, m => m < 0);
            if (missing >= 0) { Message = $"First choose: {settings[missing].Label.ToLowerInvariant()}."; return; }
            board.Mine(0, new Titration(now.Mine).Curve()); clock = 0; board.Seen = 0; running = true; Message = "Watch your dark line. Does it stay inside the pale line?";
        }

        void Finish()
        {
            running = false; var want = new Titration(now.Target); var got = new Titration(now.Mine);
            if (!got.Same(want)) { Message = Hint(want, got); return; }
            now.Matched = true; Message = "Your curve matches the given one. Now say what it shows, and record it.";
        }

        public static string Hint(Titration want, Titration got)
        {
            if (want.Weak != got.Weak) return $"Your curve starts {(got.Weak ? "higher" : "lower")} and {(got.Weak ? "has" : "has no")} gentle rise before the steep part. Look at the start and at the pH at the steep part. Is the given acid strong or weak?";
            if (Math.Abs(want.Equivalence - got.Equivalence) > 1e-9) return $"Your steep part comes {(got.Equivalence > want.Equivalence ? "later" : "sooner")} than the given one. There the moles of NaOH equal the moles of acid. Which setting changes the moles of acid?";
            return "Your steep part is in the right place, but your curve starts at another pH. Two settings give the same moles of acid. Which one also changes the concentration in the flask?";
        }

        void Next()
        {
            int i = rounds.IndexOf(now);
            if (i + 1 == rounds.Count) { var q = Make(Strength, Concentration, Volume); q.Title = "Curve " + (rounds.Count + 1); rounds.Add(q); }
            Open(rounds[i + 1]);
        }

        protected override Cell[] Measure()
        {
            if (running || !now.Matched) { Message = "First make your curve match the given one."; return null; } if (now.Finished) { Message = "This curve is recorded already. Go on to the next one."; return null; }
            if (steep.Index < 0 || start.Index < 0) { Message = "Answer both questions about the curve first."; return null; }
            if (steep.Index != 0) { Message = "The pH changes fastest where the last of the acid is used up. What is that point called?"; return null; }
            if (start.Index != 0) { Message = "Before any base is added, only the acid sets the pH. What about the acid?"; return null; }
            var t = new Titration(now.Target); now.Finished = true; steep.Index = start.Index = -1; Message = "Recorded. This curve is finished. Go on to the next one.";
            return new Cell[] { now.Title, StrengthWords[t.Set[Strength]].Split(':')[0], t.Equivalence, Math.Round(t.Ph(t.Equivalence), 1) };
        }

        protected override void Tick(double dt)
        {
            if (running) { clock += dt * Wide / 4; if (clock >= Wide) { clock = Wide; Finish(); } board.Seen = clock; }
            card.Text = $"{(now.Mine[Strength] >= 0 ? StrengthWords[now.Mine[Strength]] : "Acid: ?")}\n{(now.Mine[Concentration] >= 0 ? ConcentrationWords[now.Mine[Concentration]] : "Concentration: ?")}\n{(now.Mine[Volume] >= 0 ? VolumeWords[now.Mine[Volume]] : "Volume: ?")}";
            bool beside = board.ShowsBeside; flask.Visible = burette.Visible = card.Visible = beside;
            if (beside && now.Mine.All(v => v >= 0)) { var t = new Titration(now.Mine); double v = running ? clock : 0; flask.Liquid.Colour = AcidBase.Universal(t.Ph(v)); }
            board.Step(dt, running);
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double va = new[] { 20.0, 25 }[Random.Next(2)], veq = new[] { 18.0, 22, 26 }[Random.Next(3)], ca = Base * veq / va;
            Questions.Add(new Question
            {
                Concept = "Concentration from the curve", Marks = 3, Unit = "mol·dm⁻³", Within = 0.02,
                Ask = $"A titration curve of {Num(va, 0)} cm³ of HCl with 0,1 mol·dm⁻³ NaOH has its steep part at {Num(veq, 0)} cm³. Calculate the concentration of the HCl.",
                Answer = () => ca,
                Slips = { new Slip { Code = "volumes-swapped", Value = () => Base * va / veq, Help = "n(acid) = n(base) at equivalence: caVa = cbVb. Which volume belongs to the acid?" } },
                Working = () => new[] { $"n(NaOH) = (0,1)({Num(veq / 1000, 3)}) = {Num(Base * veq / 1000, 4)} mol = n(HCl)", $"c(HCl) = {Num(Base * veq / 1000, 4)} ÷ {Num(va / 1000, 3)}", $"= {Num(ca, 3)} mol·dm⁻³" }
            });
            double c = new[] { 0.01, 0.05, 0.1 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "The pH at the start", Marks = 2, Unit = "", WithinAmount = 0.02,
                Ask = $"Where does the curve start, before any base is added, for {Num(c, 2)} mol·dm⁻³ HCl? Calculate the pH.",
                Answer = () => -Math.Log10(c),
                Slips = { new Slip { Code = "ln-for-log", Value = () => -Math.Log(c), Help = "pH uses log to base 10, not ln." } },
                Working = () => new[] { $"HCl is strong: [H₃O⁺] = {Num(c, 2)} mol·dm⁻³", $"pH = −log({Num(c, 2)}) = {Num(-Math.Log10(c), 2)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Strong and weak curves", Marks = 2,
                Ask = "Two acids of the same concentration and volume are titrated with the same NaOH. How do their curves differ?",
                Options = new[] { "The weak acid starts at a higher pH and its equivalence point is above 7; the steep part is at the same volume", "The weak acid needs less base, so its steep part comes sooner", "They are the same, because the concentrations are the same" }, Right = 0,
                Why = "Equal moles of acid need equal moles of base, so the volume at equivalence is the same. The weak acid has fewer H₃O⁺ ions at the start, and its salt is basic.",
                Slips = { new Slip { Option = 1, Code = "weak-needs-less", Help = "A weak acid still gives up all its protons to OH⁻ during the titration. Compare the moles of acid." } }
            });
        }

        // ---- for the tests
        public int[] Target => now.Target; public bool[] Free => now.Free; public bool Matched => now.Matched; public bool Running => running;
        public static IEnumerable<int[]> All() { for (int a = 0; a < 2; a++) for (int b = 0; b < 3; b++) for (int c = 0; c < 2; c++) yield return new[] { a, b, c }; }
    }
}
