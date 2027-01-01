using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Activities made for Grade 9 Natural Sciences, in the order of the plan in docs/natural-sciences-grade-9-plan.md.</summary>
    public static class Grade9Lab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new Ns9CircuitPredictor(), () => new Ns9CircuitDrawer(), () => new Ns9ResistanceGraph(), () => new Ns9ElectricityBill(),
            () => new Ns9ForceSorter(), () => new Ns9MassWeight(), () => new Ns9MagnetField(), () => new Ns9Lightning(),
            () => new Ns9LemonCell(), () => new Ns9PowerStation(), () => new Ns9SafePlug(),
            () => new Ns9RockCycle(), () => new Ns9EarthLayers(), () => new Ns9OreToMetal(), () => new Ns9Atmosphere(), () => new Ns9Greenhouse(), () => new Ns9Spheres(), () => new Ns9StarLife(), () => new Ns9TwoMarksEnergyEarth(),
            () => new Ns9Formulae(), () => new Ns9EquationBuilder(), () => new Ns9BurnInOxygen(), () => new Ns9Rust(), () => new Ns9PhGraph(), () => new Ns9Neutralise(), () => new Ns9AcidRain(),
            () => new Ns9BuildCell(), () => new Ns9BodySystems(), () => new Ns9OxygenJourney(), () => new Ns9HeartRate(), () => new Ns9Digestion(), () => new Ns9Reproduction(), () => new Ns9TwoMarksLifeMatter()
        };
    }

    /// <summary>One thing to decide: what to find, the choices, the help for each wrong one, and the line that the right one writes.</summary>
    public class Ns9Move
    {
        public string Ask = "", Line = ""; public string[] Options = new string[0]; public int Right; public string[] Help = new string[0];
        /// <summary>Happens in the scene when the learner has it right.</summary>
        public Action Then = () => { };
        internal bool keep;
    }

    /// <summary>
    /// The steps that most Grade 9 activities share: a question, a choice and a Check button. A wrong choice gives its own help and the
    /// learner chooses again. A right one writes its line, changes the scene and asks the next question.
    /// </summary>
    public class Ns9Steps
    {
        readonly Experiment e; readonly Random random;
        public readonly LabChoice Pick; public readonly LabButton Button;
        public Ns9Move[] All { get; private set; } = new Ns9Move[0];
        public int Done { get; private set; }
        public int Wrong { get; private set; }
        /// <summary>Runs after the last step. It returns what to say.</summary>
        public Func<string> End = () => "Done.";
        /// <summary>The steps show only while this is true.</summary>
        public Func<bool> Open = () => true;
        public bool Finished => Done >= All.Length;
        public Ns9Move Now => Finished ? null : All[Done];

        public Ns9Steps(Experiment e, Random random, string label = "Your choice", string check = "Check")
        {
            this.e = e; this.random = random;
            Pick = new LabChoice { Id = "pick", Label = label, Options = new[] { "" }, Visible = () => Open() && !Finished }; e.Controls.Add(Pick);
            Button = new LabButton { Id = "check", Label = check, Press = Check, Main = true, Visible = () => Open() && !Finished }; e.Controls.Add(Button);
        }

        /// <summary>The right option comes first here. The learner sees them in another order, unless keep is true: then right is its place.</summary>
        public static Ns9Move Move(string ask, string line, string right, params (string text, string help)[] wrong) =>
            new Ns9Move { Ask = ask, Line = line, Options = new[] { right }.Concat(wrong.Select(w => w.text)).ToArray(), Help = new[] { "" }.Concat(wrong.Select(w => w.help)).ToArray() };

        /// <summary>A step whose options keep their order, such as increases, decreases, stays the same.</summary>
        public static Ns9Move Ordered(string ask, string line, string[] options, int right, Func<int, string> help) =>
            new Ns9Move { Ask = ask, Line = line, Options = options, Right = right, Help = options.Select((_, i) => i == right ? "" : help(i)).ToArray(), keep = true };

        public void Begin(IEnumerable<Ns9Move> moves, string first = "")
        {
            All = moves.ToArray(); Done = Wrong = 0;
            foreach (var m in All)
            {
                if (m.keep) continue;
                var o = Enumerable.Range(0, m.Options.Length).OrderBy(_ => random.Next()).ToArray();
                m.Options = o.Select(i => m.Options[i]).ToArray(); m.Help = o.Select(i => m.Help[i]).ToArray(); m.Right = Array.IndexOf(o, m.Right); m.keep = true;
            }
            Offer(first);
        }

        void Offer(string before) { if (Finished) return; Pick.Options = Now.Options; Pick.Index = 0; e.Message = (before + " " + Now.Ask).Trim(); }

        void Check()
        {
            if (Finished) return;
            if (Pick.Index != Now.Right) { Wrong++; e.Message = Now.Help[Pick.Index]; return; }
            var m = Now; Done++; m.Then();
            string line = m.Line == "" ? "Right." : "Right: " + m.Line.TrimEnd('.') + ".";
            if (Finished) e.Message = (line + " " + End()).Trim(); else Offer(line);
        }

        /// <summary>Says how it went, for the last message.</summary>
        public string Went => Wrong == 0 ? "Every choice was right the first time." : Wrong == 1 ? "One wrong choice on the way." : Wrong + " wrong choices on the way.";

        /// <summary>Breaks a long line at spaces, so that it fits a board.</summary>
        public static string Wrap(string s, int width)
        {
            var lines = new List<string>();
            foreach (var part in s.Split('\n'))
            {
                var line = "";
                foreach (var w in part.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
                lines.Add(line);
            }
            return string.Join("\n", lines);
        }
    }

    /// <summary>Short ways to write the questions of a Grade 9 activity. The right option comes first.</summary>
    static class Ns9Ask
    {
        public static Question Pick(string concept, int marks, string ask, string why, string right, params (string text, string code, string help)[] wrong)
        {
            var q = new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Options = new[] { right }.Concat(wrong.Select(w => w.text)).ToArray() };
            for (int i = 0; i < wrong.Length; i++) q.Slips.Add(new Slip { Option = i + 1, Code = wrong[i].code, Help = wrong[i].help });
            return q;
        }

        public static Question Many(string concept, int marks, string ask, string why, string[] right, params (string text, string code, string help)[] wrong)
        {
            var q = new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Rights = Enumerable.Range(0, right.Length).ToArray(), Options = right.Concat(wrong.Select(w => w.text)).ToArray() };
            for (int i = 0; i < wrong.Length; i++) q.Slips.Add(new Slip { Option = right.Length + i, Code = wrong[i].code, Help = wrong[i].help });
            return q;
        }

        public static Question Number(string concept, int marks, string ask, double answer, string unit, string[] working, params (double value, string code, string help)[] wrong)
        {
            var q = new Question { Concept = concept, Marks = marks, Ask = ask, Unit = unit, Answer = () => answer, Working = () => working };
            foreach (var w in wrong) if (Math.Abs(w.value - answer) > Math.Abs(answer) * 0.03 && q.Slips.All(s => Math.Abs(s.Value() - w.value) > 1e-9)) q.Slips.Add(new Slip { Value = () => w.value, Code = w.code, Help = w.help });
            return q;
        }

        /// <summary>A table with gaps. Each gap has its right option first.</summary>
        public static Question Table(string concept, int marks, string ask, string why, string[] heads, string[] rows, params Gap[] gaps) =>
            new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Gaps = new Gaps { Heads = heads, Rows = rows, All = gaps } };
        public static Gap Gap(string help, params string[] options) => new Gap(options) { Help = help };
        /// <summary>A gap whose options keep their order.</summary>
        public static Gap Trend(string help, int right, params string[] options) => new Gap(options) { Help = help, Right = right, KeepOrder = true };

        public static Question Order(string concept, int marks, string ask, string why, string[] lines, params string[] extra) =>
            new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Steps = new Steps { Lines = lines, Extra = extra } };
    }

    /// <summary>Small things that several Grade 9 scenes draw.</summary>
    static class Ns9Draw
    {
        /// <summary>Plus signs, in one surface that faces the viewer.</summary>
        public static Shape Pluses(Shape s, IEnumerable<V3> at, double size) => s.Strips(at.SelectMany(p => new[] { (p - new V3(size / 2, 0, 0), p + new V3(size / 2, 0, 0)), (p - new V3(0, size / 2, 0), p + new V3(0, size / 2, 0)) }), size * 0.3, new V3(0, 0, -1));
        public static Shape Minuses(Shape s, IEnumerable<V3> at, double size) => s.Strips(at.Select(p => (p - new V3(size / 2, 0, 0), p + new V3(size / 2, 0, 0))), size * 0.3, new V3(0, 0, -1));
        /// <summary>A box from its middle and its size.</summary>
        public static (V3, V3) Box(double x, double y, double z, double wide, double high, double deep) => (new V3(x - wide / 2, y - high / 2, z - deep / 2), new V3(x + wide / 2, y + high / 2, z + deep / 2));
        /// <summary>A flat round disc that faces the viewer.</summary>
        public static Shape Disc(Shape s, double r, int n = 48) { var p = new List<V3> { V3.Zero }; var t = new List<int>(); for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; p.Add(new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0)); t.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); } return s.Set(p, t); }
        /// <summary>A flat picture part that faces the viewer, from its corners (x, y).</summary>
        public static Shape Flat(Scene scene, string colour, double z, params (double x, double y)[] corners) => scene.Shape(colour, 1, true).Fill(corners.Select(c => new V3(c.x, c.y, z)).ToArray(), new V3(0, 0, -1));
        /// <summary>A smooth line through the points.</summary>
        public static List<V3> Smooth(params V3[] p)
        {
            var o = new List<V3>(); for (int i = 0; i + 1 < p.Length; i++) { V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)]; for (int k = 0; k < 8; k++) { double t = k / 8.0; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * 0.5); } } o.Add(p[p.Length - 1]); return o;
        }
        /// <summary>A soft closed tube through the points, with its own thickness at each: an arm, a stomach, a lung.</summary>
        public static Shape Bag(Shape s, V3[] at, double[] r, int round = 18)
        {
            var c = Smooth(at); int n = c.Count; double R(int i) { double t = (double)i / (n - 1) * (r.Length - 1); int k = Math.Min((int)t, r.Length - 2); double f = t - k; f = f * f * (3 - 2 * f); return r[k] + (r[k + 1] - r[k]) * f; }
            var p = new List<V3>(); var t3 = new List<int>();
            for (int i = 0; i < n; i++) { V3 way = (c[Math.Min(n - 1, i + 1)] - c[Math.Max(0, i - 1)]).Unit, side = V3.Cross(way, new V3(0, 0, 1)); side = side.Length < 0.05 ? new V3(1, 0, 0) : side.Unit; V3 up = V3.Cross(side, way).Unit; for (int k = 0; k < round; k++) { double a = 2 * Math.PI * k / round; p.Add(c[i] + side * (Math.Cos(a) * R(i)) + up * (Math.Sin(a) * R(i))); } }
            for (int i = 0; i + 1 < n; i++) for (int k = 0; k < round; k++) { int a = i * round + k, b = i * round + (k + 1) % round, d = a + round, e = b + round; t3.AddRange(new[] { a, d, b, b, d, e }); }
            p.Add(c[0]); p.Add(c[n - 1]); for (int k = 0; k < round; k++) { t3.AddRange(new[] { p.Count - 2, k, (k + 1) % round }); t3.AddRange(new[] { p.Count - 1, (n - 1) * round + (k + 1) % round, (n - 1) * round + k }); }
            return s.Set(p, t3);
        }
        /// <summary>A flat heart that faces the viewer.</summary>
        public static Shape Heart(Shape s, double size) { var p = new List<V3> { V3.Zero }; var t = new List<int>(); const int n = 40; for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n; p.Add(new V3(16 * Math.Pow(Math.Sin(a), 3), 13 * Math.Cos(a) - 5 * Math.Cos(2 * a) - 2 * Math.Cos(3 * a) - Math.Cos(4 * a), 0) * (size / 16)); t.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); } return s.Set(p, t); }
        /// <summary>The same words with a small first letter.</summary>
        public static string Low(string s) => s.Length == 0 ? s : char.ToLower(s[0]) + s.Substring(1);
    }

    /// <summary>A chain of cards above a scene: three in a row, and the second row runs back. A card fills when its step is right.</summary>
    class Ns9Cards
    {
        const double Wide = 3.7, High = 1.15, Gap = 0.55;
        readonly Shape[] cards = new Shape[6], rims = new Shape[6], arrows = new Shape[5]; readonly Sign[] words = new Sign[6]; readonly V3 middle; string[] chain = new string[0];
        /// <summary>Middle is between the two rows.</summary>
        public Ns9Cards(Scene scene, V3 middle)
        {
            this.middle = middle;
            for (int i = 0; i < 6; i++) { rims[i] = scene.Shape("94A3B8", 1, true); cards[i] = scene.Shape("FFFFFF", 1, true); words[i] = scene.Label("", 0, 0, 0, 0.4); words[i].Floats = false; if (i < 5) arrows[i] = scene.Shape("F59E0B", 1, true); }
        }
        public void Set(string[] chain)
        {
            this.chain = chain; int n = chain.Length;
            for (int i = 0; i < 6; i++)
            {
                bool on = i < n; rims[i].Visible = cards[i].Visible = words[i].Visible = on; if (i < 5) arrows[i].Visible = i < n - 1; if (!on) continue;
                var at = middle + new V3((i < 3 ? i - 1 : 4 - i) * (Wide + Gap), i < 3 ? 0.78 : -0.78, 0); rims[i].Panel(Wide + 0.1, High + 0.1); rims[i].At = at + new V3(0, 0, 0.02); cards[i].Panel(Wide, High); cards[i].At = at; words[i].At = at + new V3(0, 0, -0.03);
                if (i < n - 1) arrows[i].Set(i == 2 ? new[] { at + new V3(-0.25, -High / 2 - 0.1, -0.04), at + new V3(0.25, -High / 2 - 0.1, -0.04), at + new V3(0, -High / 2 - 0.33, -0.04) }
                    : i > 2 ? new[] { at + new V3(-Wide / 2 - 0.1, 0.22, -0.04), at + new V3(-Wide / 2 - 0.1, -0.22, -0.04), at + new V3(-Wide / 2 - 0.47, 0, -0.04) } : new[] { at + new V3(Wide / 2 + 0.1, -0.22, -0.04), at + new V3(Wide / 2 + 0.1, 0.22, -0.04), at + new V3(Wide / 2 + 0.47, 0, -0.04) }, new[] { 0, 1, 2 });
            }
        }
        /// <summary>The first cards show their words, and the next one has a question mark.</summary>
        public void Show(int done)
        { for (int i = 0; i < chain.Length; i++) { bool on = i < done; words[i].Text = on ? chain[i] : i == done ? "?" : ""; cards[i].Colour = on ? "FEF3C7" : "FFFFFF"; rims[i].Colour = i == done ? "2563EB" : on ? "F59E0B" : "94A3B8"; } }
    }
}
