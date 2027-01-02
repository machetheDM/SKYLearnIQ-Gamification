using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, atoms and the first 20 elements. Atoms are about 24 % of the marks of the June papers of 2023 to 2025: name the three particles and
    /// their charges, say where they are, count them from the atomic number, and read a period and a group (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class AtomBuilder8 : Experiment, IGrade8
    {
        public class Element { public string Name, Symbol; public int Z, N, Period, Group, Kind; }
        /// <summary>The first 20 elements. N is the number of neutrons of the most common atom. Kind is 0 metal, 1 semi-metal, 2 non-metal.</summary>
        public static readonly Element[] All = new[]
        {
            "Hydrogen H 0 1 1 2", "Helium He 2 1 18 2", "Lithium Li 4 2 1 0", "Beryllium Be 5 2 2 0", "Boron B 6 2 13 1", "Carbon C 6 2 14 2", "Nitrogen N 7 2 15 2", "Oxygen O 8 2 16 2", "Fluorine F 10 2 17 2", "Neon Ne 10 2 18 2",
            "Sodium Na 12 3 1 0", "Magnesium Mg 12 3 2 0", "Aluminium Al 14 3 13 0", "Silicon Si 14 3 14 1", "Phosphorus P 16 3 15 2", "Sulfur S 16 3 16 2", "Chlorine Cl 18 3 17 2", "Argon Ar 22 3 18 2", "Potassium K 20 4 1 0", "Calcium Ca 20 4 2 0"
        }.Select((t, i) => { var w = t.Split(' '); return new Element { Name = w[0], Symbol = w[1], Z = i + 1, N = int.Parse(w[2]), Period = int.Parse(w[3]), Group = int.Parse(w[4]), Kind = int.Parse(w[5]) }; }).ToArray();
        public static readonly string[] Kinds = { "Build an atom", "Read the table" }, Classes = { "Metal", "Semi-metal", "Non-metal" };
        static readonly string[] Tints = { "BFDBFE", "BBF7D0", "FDE68A" }; static readonly int[] Groups = { 1, 2, 13, 14, 15, 16, 17, 18 }, Full = { 2, 8, 8, 2 }; static readonly double[] Far = { 1.5, 1.95, 2.4, 2.8 };
        const double Cx = -3.55, Cy = -0.35, Tile = 0.78, Tx = 0.2, Ty = 2.15;

        AtpForcesBoard board; LabChoice kind; LabSlider p, n, e; Grade8Trail trail; Shape here; Sign name, count, charge, title; double turn; bool right; int goal;
        public Grade8Trail Trail => trail; public Element Goal => All[goal]; public bool Right => right; bool Building => kind.Index == 0;

        public override string Id => "atom-builder-8";
        public override string Title => "Build an atom: the first 20 elements";
        public override string Topic => "Atoms and the periodic table";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Build neutral atoms from protons, neutrons and electrons, and find each element in the periodic table.";
        public override string[] Method => new[]
        {
            "Read which atom you must build, and find its atomic number in the table.",
            "Set the protons, the neutrons and the electrons. Watch where each one goes.",
            "Check your atom. A neutral atom has as many electrons as protons.",
            "Then choose Read the table, and use the period and the group of an element."
        };
        public override string Model => "The nucleus is drawn far too large. In a real atom the electrons move in a space about 100 000 times wider than the nucleus, and they have no fixed paths. The number of neutrons is that of the most common atom of each element.";
        public override string[] DataSheet => new[] { "Proton: charge +1, in the nucleus", "Neutron: no charge, in the nucleus", "Electron: charge −1, outside the nucleus" };

        static V3 Spot(Element x) => new V3(Tx + Tile * (Array.IndexOf(Groups, x.Group) + 0.5), Ty - Tile * (x.Period - 0.5), 0);

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            pen.Disc("DBEAFE", 3.0, Cx, Cy, 0.02); title = board.Words("", Cx, 3.3, 0.34);
            board.Words("Group", Tx + 4 * Tile, 3.05, 0.26, "475569"); for (int g = 0; g < 8; g++) board.Words(Groups[g].ToString(), Tx + Tile * (g + 0.5), 2.55, 0.28, "475569");
            board.Words("Period", 0.02, 2.55, 0.2, "475569"); for (int r = 1; r < 5; r++) board.Words(r.ToString(), 0, Ty - Tile * (r - 0.5), 0.28, "475569");
            for (int k = 0; k < 3; k++)
            {
                var s = pen.New(Tints[k], 0.025); var v = new List<V3>(); var t = new List<int>();
                foreach (var x in All.Where(x => x.Kind == k)) { var c = Spot(x); const double h = Tile / 2 - 0.03; int o = v.Count; v.AddRange(new[] { c + new V3(-h, -h, 0), c + new V3(-h, h, 0), c + new V3(h, h, 0), c + new V3(h, -h, 0) }); t.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 }); }
                s.Set(v, t); board.Words(Classes[k] + "s", 1.5 + 2 * k, -1.3, 0.27, new[] { "1D4ED8", "15803D", "B45309" }[k]);
            }
            foreach (var x in All) { var c = Spot(x); board.Words(x.Symbol, c.X, c.Y - 0.08, 0.34); board.Words(x.Z.ToString(), c.X, c.Y + 0.25, 0.17, "475569"); }
            here = pen.New("DC2626", 0.045); name = board.Words("", 3.3, -1.95, 0.44, "1D4ED8"); count = board.Words("", 3.3, -2.5, 0.29); charge = board.Words("", 3.3, -3.0, 0.29);
            kind = Choice("kind", "What to do", Kinds, () => { if (Building) Another(); else New(); });
            p = Slider("p", "Protons", 0, 20, 1, 1); n = Slider("n", "Neutrons", 0, 22, 1, 0); e = Slider("e", "Electrons", 0, 20, 1, 0); foreach (var s in new[] { p, n, e }) { s.Visible = () => Building; s.Changed = () => right = false; }
            Button("test", "Check my atom", Test, true).Visible = () => Building && !right; Button("another", "Another element", Another, true).Visible = () => Building && right;
            trail = new Grade8Trail(this, Random, () => !Building, "Next element", New) { Ending = () => "Count the particles in the atom to see it." };
            Read("Atomic number", () => p.Value < 1 ? "?" : Num(p.Value, 0)); Read("Protons and neutrons", () => Num(p.Value + n.Value, 0)); Another(); Ask();
        }

        void Set(int a, int b, int c) { p.Value = a; n.Value = b; e.Value = c; }
        void Another() { int old = goal; while (goal == old) goal = Random.Next(All.Length); Set(1, 0, 0); right = false; Message = $"Build a neutral atom of {Goal.Name.ToLowerInvariant()} with {Goal.N} neutron{(Goal.N == 1 ? "" : "s")}."; }
        void Test()
        {
            var g = Goal; string who = g.Name.ToLowerInvariant();
            if (p.Value != g.Z) { Message = $"Not yet. The number of protons decides which element it is. Find {g.Symbol} in the table: its atomic number is the number of protons."; return; }
            if (n.Value != g.N) { Message = $"It is {who}. Now the neutrons: {(n.Value < g.N ? "it needs more" : "there are too many")}. They don't change the element."; return; }
            if (e.Value != g.Z) { Message = $"Not neutral yet: {p.Value} positive proton{(p.Value == 1 ? "" : "s")} and {e.Value} negative electron{(e.Value == 1 ? "" : "s")}. They must be equal."; return; }
            right = true; Message = $"Right: {g.Z} proton{(g.Z == 1 ? "" : "s")}, {g.N} neutron{(g.N == 1 ? "" : "s")} and {g.Z} electron{(g.Z == 1 ? "" : "s")}. The charges cancel, so the atom is neutral.";
        }

        public void New() { int old = goal; while (goal == old) goal = Random.Next(All.Length); Make(goal); }
        public void Make(int which)
        {
            goal = which; var g = Goal; string who = g.Name.ToLowerInvariant(); Set(0, 0, 0); trail.Clear();
            var near = All.Where(x => x != g && x.Period == g.Period).OrderBy(x => Math.Abs(x.Z - g.Z)).First(); var column = All.Where(x => x != g && x.Group == g.Group).OrderBy(x => Math.Abs(x.Z - g.Z)).First();
            trail.Add($"Which element is in Period {g.Period} and Group {g.Group}?", $"Period {g.Period}, Group {g.Group} is {who}, {g.Symbol}.", g.Name, (near.Name, $"{near.Name} is in Group {near.Group}. The group is the number above the column."), (column.Name, $"{column.Name} is in Period {column.Period}. Count the rows from the top."));
            string Many(int k) => k.ToString(); var used = new HashSet<int> { g.Z }; var no = new List<(string, string)>();
            foreach (var (v, help) in new[] { (g.Z + g.N, "That is the protons and the neutrons together."), (g.N, "That is the number of neutrons of this atom."), (2 * g.Z, "Don't double it: the atomic number is the number of protons."), (g.Z + 1, "Read the small number above the symbol.") }) if (v > 0 && used.Add(v) && no.Count < 2) no.Add((Many(v), help));
            trail.Add($"The atomic number of {who} is {g.Z}. How many protons does one atom have?", $"the atomic number is the number of protons: {g.Z}.", Many(g.Z), no.ToArray()).Then = () => p.Value = g.Z;
            trail.Add("Where are the protons and the neutrons?", "they are in the nucleus, in the middle of the atom.", "In the nucleus", ("In the space around the nucleus", "That is where the electrons move."), ("The protons inside the nucleus, and the neutrons outside it", "Neutrons are in the nucleus too. Only the electrons are outside it.")).Then = () => n.Value = g.N;
            trail.Add("The atom is neutral. How many electrons does it have, and where are they?", $"{g.Z} electron{(g.Z == 1 ? "" : "s")} and {g.Z} proton{(g.Z == 1 ? "" : "s")}, so the charges cancel.", $"{g.Z}, outside the nucleus", ($"{g.Z}, inside the nucleus", "The electrons move around the nucleus, not in it."), ("None, because it is neutral", "Neutral does not mean that there are no charges. It means that the positive and the negative charges are equal.")).Then = () => e.Value = g.Z;
            trail.AddOrder($"Is {who} a metal, a semi-metal or a non-metal?", $"{who} is a {Classes[g.Kind].ToLowerInvariant()}.", Classes, g.Kind, g.Z == 1 ? "Hydrogen stands on the left, but look at its colour in the table." : "Look at its colour in the table. Metals stand on the left and non-metals on the right, with the semi-metals between them.");
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); turn += dt; int a = (int)p.Value, b = (int)n.Value, c = (int)e.Value; bool tell = Building || trail.Done > 0;
            title.Text = Building ? "Your atom" : "The atom so far"; var x = a > 0 ? All[a - 1] : null; var shown = Building ? x : trail.Done > 0 ? Goal : null;
            here.Visible = shown != null; if (shown != null) { var q = Spot(shown); const double h = Tile / 2; Draw(here, Box(q.X - h, q.Y - h, q.X + h, q.Y + h), 0.08); }
            name.Text = shown == null ? "?" : $"{shown.Name}, {shown.Symbol}"; count.Text = $"{a} protons, {b} neutrons, {c} electrons"; count.Visible = charge.Visible = a + b + c > 0;
            charge.Text = a == c ? "Neutral: the charges are equal" : a > c ? $"Not neutral: {a - c} more positive" : $"Not neutral: {c - a} more negative"; charge.Colour = a == c ? "15803D" : "B45309";
            Scene.Dots.Clear(); int all = a + b; const double R = 0.17;
            // the nucleus: a round heap, with the protons spread through it
            for (int i = 0, seen = 0; i < all; i++)
            {
                double r = R * 0.98 * Math.Sqrt(i + (all > 1 ? 0.6 : 0)), w = i * 2.39996; bool plus = (i + 1) * a / all > seen; if (plus) seen++;
                Scene.Dots.Add(new Dot { At = board.At(Cx + r * Math.Cos(w), Cy + r * Math.Sin(w), 0.12 + 0.03 * (i % 3)), Size = R, Alpha = 1, Colour = plus ? "DC2626" : "94A3B8" });
            }
            for (int i = 0, ring = 0, at = 0; i < c; i++, at++)
            {
                if (at == Full[ring]) { ring++; at = 0; } int n = Math.Min(Full[ring], c - i + at); double w = 2 * Math.PI * at / n + turn * (0.9 - 0.15 * ring) * (ring % 2 == 0 ? 1 : -1) + ring;
                Scene.Dots.Add(new Dot { At = board.At(Cx + Far[ring] * Math.Cos(w), Cy + Far[ring] * Math.Sin(w), 0.12), Size = 0.1, Alpha = 1, Colour = "1D4ED8" });
            }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The three particles", Marks = 4, Ask = "Complete the table of the particles in an atom.",
                Gaps = new Gaps { Heads = new[] { "Particle", "Charge", "Where" }, Rows = new[] { "Proton | [0] | In the nucleus", "Neutron | [1] | [2]", "Electron | Negative | [3]" }, All = new[] { new Gap("Positive", "Negative", "Neutral") { Help = "P for proton and for positive." }, new Gap("Neutral", "Positive", "Negative") { Help = "The name sounds like its charge." }, new Gap("In the nucleus", "Around the nucleus") { Help = "Add neutrons and watch where they go." }, new Gap("Around the nucleus", "In the nucleus") { Help = "Add electrons and watch where they go." } } }, Why = "Protons and neutrons make the nucleus. Electrons move around it."
            });
            var x = All[Random.Next(2, 20)];
            Questions.Add(new Question
            {
                Concept = "Atomic number", Marks = 2, Ask = $"The atomic number of {x.Name.ToLowerInvariant()} is {x.Z}, and its atom is neutral. What does the atom have?",
                Options = new[] { $"{x.Z} protons and {x.Z} electrons", $"{x.Z} protons and no electrons", $"{x.Z + x.N} protons and {x.Z} electrons", $"{x.Z} protons and neutrons together" }, Why = "The atomic number gives the protons. In a neutral atom the electrons are equal to the protons.",
                Slips = { new Slip { Option = 1, Code = "neutral-no-electrons", Help = "Neutral means equal charges, not no charges." }, new Slip { Option = 3, Code = "atomic-mass", Help = "The atomic number counts the protons only." } }
            });
            var y = All[Random.Next(2, 20)];
            Questions.Add(new Question
            {
                Concept = "Symbols", Marks = 2, Ask = $"Which symbol and position belong to {y.Name.ToLowerInvariant()}?", Options = new[] { $"{y.Symbol}, Period {y.Period}, Group {y.Group}", $"{y.Symbol}, Period {y.Group}, Group {y.Period}", $"{All[(y.Z + 7) % 20].Symbol}, Period {y.Period}, Group {y.Group}" }.Distinct().ToArray(), Why = "A period is a row, and a group is a column.",
                Slips = { new Slip { Option = 1, Code = "period-group", Help = "A period goes across, like a line of writing. A group goes down." } }
            });
            Questions.Add(new Question
            {
                Concept = "What makes an element", Marks = 2, Ask = "What decides which element an atom is?", Options = new[] { "The number of protons", "The number of neutrons", "The size of the atom", "Its state at room temperature" }, Why = "Change one proton and it is another element. Change a neutron and it is still the same element.",
                Slips = { new Slip { Option = 1, Code = "neutrons-decide", Help = "Add one neutron to your atom. Does its name change?" } }
            });
        }
    }
}
