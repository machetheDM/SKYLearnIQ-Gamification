using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, pure substances and mixtures: is a particle picture an element, a compound or a mixture, and why? This is about 17 % of the marks
    /// of the June papers of 2023 to 2025, mostly from pictures (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class ElementCompoundMixture : Experiment, IGrade8
    {
        /// <summary>The atoms of one particle: element, x and y.</summary>
        static readonly Dictionary<string, (string e, double x, double y)[]> Particles = new Dictionary<string, (string, double, double)[]>
        {
            ["Ne"] = new[] { ("Ne", 0.0, 0.0) }, ["He"] = new[] { ("He", 0.0, 0.0) }, ["O2"] = new[] { ("O", -0.22, 0.0), ("O", 0.22, 0.0) }, ["N2"] = new[] { ("N", -0.21, 0.0), ("N", 0.21, 0.0) }, ["H2"] = new[] { ("H", -0.14, 0.0), ("H", 0.14, 0.0) },
            ["H2O"] = new[] { ("O", 0.0, 0.08), ("H", -0.27, -0.14), ("H", 0.27, -0.14) }, ["CO2"] = new[] { ("C", 0.0, 0.0), ("O", -0.45, 0.0), ("O", 0.45, 0.0) }, ["CH4"] = new[] { ("C", 0.0, 0.0), ("H", 0.33, 0.0), ("H", -0.33, 0.0), ("H", 0.0, 0.33), ("H", 0.0, -0.33) }, ["NH3"] = new[] { ("N", 0.0, 0.06), ("H", -0.3, -0.12), ("H", 0.3, -0.12), ("H", 0.0, 0.38) }
        };
        static readonly Dictionary<string, (string name, string colour, double size)> Atoms = new Dictionary<string, (string, string, double)>
        { ["H"] = ("Hydrogen", "CBD5E1", 0.17), ["O"] = ("Oxygen", "DC2626", 0.27), ["C"] = ("Carbon", "334155", 0.28), ["N"] = ("Nitrogen", "2563EB", 0.26), ["Ne"] = ("Neon", "F97316", 0.25), ["He"] = ("Helium", "EAB308", 0.21) };
        public class Sample { public string Name; public string[] In; public int Class => In.Length > 1 ? 2 : Particles[In[0]].Select(a => a.e).Distinct().Count() == 1 ? 0 : 1; }
        public static readonly string[] Classes = { "An element", "A compound", "A mixture" }, Kinds = { "Look and compare", "Decide and explain" };
        /// <summary>The first six can be chosen by name. Hydrogen with oxygen stands beside water on purpose: the same atoms, joined and not joined.</summary>
        public static readonly Sample[] All =
        {
            new Sample { Name = "Neon", In = new[] { "Ne" } }, new Sample { Name = "Oxygen", In = new[] { "O2" } }, new Sample { Name = "Water", In = new[] { "H2O" } }, new Sample { Name = "Hydrogen with oxygen", In = new[] { "H2", "O2" } }, new Sample { Name = "Carbon dioxide", In = new[] { "CO2" } }, new Sample { Name = "Air", In = new[] { "N2", "O2" } },
            new Sample { Name = "Helium", In = new[] { "He" } }, new Sample { Name = "Hydrogen", In = new[] { "H2" } }, new Sample { Name = "Nitrogen", In = new[] { "N2" } }, new Sample { Name = "Methane", In = new[] { "CH4" } }, new Sample { Name = "Ammonia", In = new[] { "NH3" } }, new Sample { Name = "A diver's gas: helium and oxygen", In = new[] { "He", "O2" } }, new Sample { Name = "Fizzy water", In = new[] { "H2O", "CO2" } }, new Sample { Name = "Methane and water", In = new[] { "CH4", "H2O" } }
        };
        const int N = 15; const double X0 = -6.3, X1 = 1.9, Y0 = -3.3, Y1 = 2.6, R = 0.68;
        readonly V3[] at = new V3[N], v = new V3[N]; readonly double[] tilt = new double[N], spin = new double[N]; readonly Random shake = new Random(5); readonly Sign[] key = new Sign[3];
        AtpForcesBoard board; LabChoice kind, pick; Grade8Trail trail; Sign title, verdict, why; int now, round; readonly int[] last = new int[3];
        public Grade8Trail Trail => trail; public Sample Now => All[now]; bool Looking => kind.Index == 0;

        public override string Id => "element-compound-mixture";
        public override string Title => "Element, compound or mixture?";
        public override string Topic => "Atoms and the periodic table";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Tell elements, compounds and mixtures apart from pictures of their particles, and give the reason.";
        public override string[] Method => new[] { "Look at oxygen and then at water. What is the difference between one particle of each?", "Compare water with hydrogen mixed with oxygen. Both have the same atoms. What is different?", "Choose Decide and explain. Count the kinds of particles first, then the kinds of atoms in one particle." };
        public override string[] Safety => new[] { "Hydrogen mixed with air explodes when it is lit. Never collect it near a flame." };
        public override string Model => "Each ball is an atom, and balls that touch are joined. The colours are only to tell the atoms apart. In the real liquids the particles would touch each other.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board); Draw(pen.New("334155", 0.03), Box(X0 - 0.05, Y0 - 0.05, X1 + 0.05, Y1 + 0.05), 0.09);
            title = board.Words("", -2.2, 3.2, 0.36); verdict = board.Words("", 4.3, 3.1, 0.46, "1D4ED8"); why = board.Words("", 4.3, 2.55, 0.27, "475569"); for (int i = 0; i < 3; i++) key[i] = board.Words("", 4.6, 1.3 - 0.8 * i, 0.32);
            kind = Choice("kind", "What to do", Kinds, () => { if (Looking) Look(); else New(); }); pick = Choice("sample", "In the box", All.Take(6).Select(s => s.Name).ToArray(), Look); pick.Visible = () => Looking;
            trail = new Grade8Trail(this, Random, () => !Looking, "Next box", New) { Ending = () => $"The box holds {(now == 11 ? "a diver's gas: helium and oxygen" : Now.Name.ToLowerInvariant())}." };
            Read("It is", () => Looking || trail.Finished ? Classes[Now.Class] : "?"); Look(); Ask();
        }

        void Look()
        {
            Place(pick.Index); Message = new[]
            {
                "Neon is an element: every particle is a single neon atom.", "Oxygen is an element too. Two atoms are joined, but they are the same kind.", "Water is a compound: every particle has two hydrogen atoms and one oxygen atom, joined together.",
                "The same atoms as in water, but hydrogen and oxygen are not joined to each other. This is a mixture.", "Carbon dioxide is a compound: one carbon atom joined to two oxygen atoms.", "Air is a mixture: mostly nitrogen and oxygen, not joined to each other."
            }[now];
        }
        void Place(int which) { now = which; for (int i = 0; i < N; i++) { at[i] = new V3(X0 + 0.85 + i % 5 * 1.63, Y0 + 1.0 + i / 5 * 1.95, 0); double w = shake.NextDouble() * 2 * Math.PI; v[i] = new V3(Math.Cos(w), Math.Sin(w), 0) * 0.9; tilt[i] = w; spin[i] = shake.NextDouble() * 1.6 - 0.8; } }

        /// <summary>The three classes take turns, and no box comes twice in a row.</summary>
        public void New() { var of = Enumerable.Range(0, All.Length).Where(i => All[i].Class == round % 3 && i != last[round % 3] && i != 11).ToArray(); int k = of[Random.Next(of.Length)]; last[round++ % 3] = k; Make(k); }
        public void Make(int which)
        {
            Place(which); trail.Clear(); int c = Now.Class;
            trail.AddOrder("How many kinds of particles are in the box?", c == 2 ? "there are two kinds of particles." : "all the particles are the same.", new[] { "One kind", "Two kinds" }, c == 2 ? 1 : 0, c == 2 ? "Compare a few particles. They are not all the same." : "Count particles, not atoms. Atoms that touch belong to the same particle.");
            if (c == 2) trail.Add("Are the two kinds joined to each other?", "they only move among each other.", "No, they only lie among each other", ("Yes, they are joined", "Joined atoms touch and move together. Watch whether the two kinds stay together."));
            else trail.AddOrder("Look at one particle. What is it made of?", c == 0 ? "only one kind of atom." : "different kinds of atoms, joined together.", new[] { "Only one kind of atom", "Different kinds of atoms, joined" }, c, c == 0 ? "Even if two atoms are joined, look at their colour: they are the same." : "Look at the colours of the balls that touch.");
            trail.AddOrder("So what is in the box?", new[] { "one kind of atom only: an element.", "different atoms joined in every particle: a compound.", "two kinds of particles, not joined: a mixture." }[c], Classes, c, new[] { "With only one kind of atom it can't be a compound or a mixture.", "All the particles are the same, and each has different atoms joined together.", "There are two kinds of particles that are not joined." }[c]);
            var ways = new[] { ("It can't be broken down into simpler substances", "That is true of an element. Is this one?"), ("Only with a chemical reaction", "That is how a compound is broken down. Is this one?"), ("With a physical method, such as filtering or distilling", "Physical methods separate particles that are not joined.") };
            trail.Add(c == 2 ? "How can it be separated?" : "How can it be broken down?", new[] { "an element can't be broken down into simpler substances.", "a compound is broken down only by a chemical reaction.", "a mixture is separated by physical methods." }[c], ways[c].Item1, ways.Where((_, i) => i != c).ToArray());
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); bool tell = Looking || trail.Finished; int c = Now.Class;
            title.Text = Looking ? Now.Name : "What is in the box?"; verdict.Text = tell ? Classes[c] : "?"; verdict.Colour = tell ? new[] { "1D4ED8", "7C3AED", "B45309" }[c] : "94A3B8"; why.Text = tell ? new[] { "one kind of atom", "different atoms, joined", "different particles, not joined" }[c] : "";
            var kinds = Now.In.SelectMany(p => Particles[p]).Select(a => a.e).Distinct().ToArray(); Scene.Dots.Clear();
            for (int i = 0; i < 3; i++) { key[i].Visible = i < kinds.Length; if (i >= kinds.Length) continue; var a = Atoms[kinds[i]]; key[i].Text = a.name + " atom"; Scene.Dots.Add(new Dot { At = board.At(2.75, 1.3 - 0.8 * i, 0.15), Size = a.size, Alpha = 1, Colour = a.colour }); }
            for (int i = 0; i < N && dt > 0; i++)
            {
                at[i] += v[i] * dt; tilt[i] += spin[i] * dt;
                for (int j = 0; j < i; j++) { var d = at[i] - at[j]; double l = d.Length; if (l >= 2 * R || l < 1e-6) continue; var n = d * (1 / l); at[i] += n * ((2 * R - l) / 2); at[j] -= n * ((2 * R - l) / 2); double a = V3.Dot(v[j], n), b = V3.Dot(v[i], n); if (a > b) { v[j] += n * (b - a); v[i] += n * (a - b); } }
                double x = at[i].X, y = at[i].Y; if (x < X0 + R || x > X1 - R) v[i] = new V3(Math.Sign(-2.2 - x) * Math.Abs(v[i].X), v[i].Y, 0); if (y < Y0 + R || y > Y1 - R) v[i] = new V3(v[i].X, Math.Sign(-0.35 - y) * Math.Abs(v[i].Y), 0); at[i] = new V3(Math.Max(X0 + R, Math.Min(X1 - R, x)), Math.Max(Y0 + R, Math.Min(Y1 - R, y)), 0);
            }
            for (int i = 0; i < N; i++) foreach (var (e, x, y) in Particles[Now.In[i % Now.In.Length]]) { double s = Math.Sin(tilt[i]), k = Math.Cos(tilt[i]); Scene.Dots.Add(new Dot { At = board.At(at[i].X + x * k - y * s, at[i].Y + x * s + y * k, 0.3), Size = Atoms[e].size, Alpha = 1, Colour = Atoms[e].colour }); }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Compound", Marks = 2, Ask = "Why is water a compound and not an element?", Options = new[] { "Its particles have two kinds of atoms joined together", "Its particles have more than one atom", "It is a liquid", "It has two kinds of particles" }, Why = "Hydrogen and oxygen atoms are joined, always two to one. Oxygen gas also has two atoms in a particle, but they are the same kind.",
                Slips = { new Slip { Option = 1, Code = "two-atoms-compound", Help = "Oxygen has two atoms in each particle, and it is an element." }, new Slip { Option = 3, Code = "compound-mixture", Help = "All the particles of water are the same." } }
            });
            Questions.Add(new Question
            {
                Concept = "Classify", Marks = 4, Ask = "Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Substance", "It is" }, Rows = new[] { "Oxygen gas | [0]", "Carbon dioxide | [1]", "Air | [2]", "Table salt, sodium chloride | [3]" }, All = new[] { new Gap("An element", "A compound", "A mixture") { Help = "How many kinds of atoms does it have?" }, new Gap("A compound", "An element", "A mixture") { Help = "Its name holds two elements, and they are joined." }, new Gap("A mixture", "An element", "A compound") { Help = "Nitrogen and oxygen in the air are not joined to each other." }, new Gap("A compound", "An element", "A mixture") { Help = "Its name holds two elements, and they are joined." } } }, Why = "Elements and compounds are pure substances. Air is a mixture."
            });
            Questions.Add(new Question
            {
                Concept = "Joined or mixed", Marks = 2, Ask = "Hydrogen is mixed with oxygen in a jar. Why is this not water?", Options = new[] { "The hydrogen and the oxygen atoms are not joined to each other", "There is too little hydrogen", "The jar is too cold", "Water has other atoms in it" }, Why = "Only a chemical reaction joins them. Then a new substance forms.",
                Slips = { new Slip { Option = 2, Code = "state-change", Help = "Cooling changes the state, not the particles." }, new Slip { Option = 3, Code = "water-atoms", Help = "Compare the keys of the two boxes." } }
            });
            Questions.Add(new Question
            {
                Concept = "Separate", Marks = 2, Ask = "Which one can be separated with a physical method?", Options = new[] { "Sand in water", "Hydrogen from oxygen in pure water", "Carbon from oxygen in carbon dioxide", "Neon" }, Why = "Filtering catches the sand. The others need a chemical reaction, and neon can't be broken down.",
                Slips = { new Slip { Option = 1, Code = "compound-physical", Help = "In water the atoms are joined. That takes a chemical reaction." } }
            });
        }
    }
}
