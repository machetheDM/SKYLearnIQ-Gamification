using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, the atom. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md asks about the atom, about 13 of 100
    /// marks: an Aufbau diagram of an atom or an ion, a table of protons, neutrons and electrons, isotopes, and the relative atomic
    /// mass (or the missing abundance) from the isotopes. The learner chooses an element from H to Ca, a charge and an isotope, and
    /// fills the orbital boxes one electron at a time: the lowest energy first (Aufbau), one in each p box before any pair (Hund's rule),
    /// and two opposite spins in a box at most (Pauli).
    /// </summary>
    public class AtomBuilder : Experiment, IGrade10
    {
        public static readonly string[] Symbols = { "H", "He", "Li", "Be", "B", "C", "N", "O", "F", "Ne", "Na", "Mg", "Al", "Si", "P", "S", "Cl", "Ar", "K", "Ca" };
        public static readonly string[] Names = { "hydrogen", "helium", "lithium", "beryllium", "boron", "carbon", "nitrogen", "oxygen", "fluorine", "neon", "sodium", "magnesium", "aluminium", "silicon", "phosphorus", "sulphur", "chlorine", "argon", "potassium", "calcium" };
        /// <summary>The mass numbers of the common isotopes of each element.</summary>
        public static readonly int[][] Isotopes = { new[] { 1, 2 }, new[] { 4 }, new[] { 6, 7 }, new[] { 9 }, new[] { 10, 11 }, new[] { 12, 13, 14 }, new[] { 14, 15 }, new[] { 16, 18 }, new[] { 19 }, new[] { 20, 22 },
            new[] { 23 }, new[] { 24, 25, 26 }, new[] { 27 }, new[] { 28, 29, 30 }, new[] { 31 }, new[] { 32, 34 }, new[] { 35, 37 }, new[] { 40 }, new[] { 39, 41 }, new[] { 40, 44 } };
        /// <summary>The usual ions: the charge an element of this group takes, or 0 for none.</summary>
        public static int UsualCharge(int z) { int g = z <= 2 ? (z == 1 ? 1 : 18) : z <= 10 ? z - 2 : z <= 18 ? z - 10 : z - 18; return g == 1 ? 1 : g == 2 ? 2 : g == 3 ? 3 : g == 6 ? -2 : g == 7 ? -1 : g == 5 ? -3 : 0; }
        /// <summary>The boxes in Aufbau order: name, how many boxes, energy level for the diagram.</summary>
        public static readonly (string name, int boxes, double level)[] Orbitals = { ("1s", 1, 0), ("2s", 1, 1), ("2p", 3, 1.6), ("3s", 1, 2.5), ("3p", 3, 3.1), ("4s", 1, 3.9) };
        Plane plane; readonly List<Outline> arrows = new List<Outline>(); Sign card; LabSlider z; LabChoice charge, mass; int placed;

        public override string Id => "atom-builder";
        public override string Title => "Build an atom: Aufbau diagrams, ions and isotopes";
        public override string Topic => "The atom";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill the Aufbau diagram of an atom or an ion one electron at a time, find its protons, neutrons and electrons, and work with isotopes and relative atomic mass.";
        public override string[] Method => new[]
        {
            "Choose an element, then the atom or its ion, and an isotope.",
            "Press Add an electron. Watch where each one goes: the lowest energy first, one in each p box before any pair, two at most in a box.",
            "Read the protons, neutrons and electrons, and the sp notation.",
            "Record it, and compare an atom with its ion, and two isotopes of one element."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The element, its charge and its isotope"), ("Dependent", "The electron configuration and the numbers of particles"), ("Controlled", "The rules for filling: Aufbau, Hund's rule and the Pauli principle") };
        public override string[] Safety => new[] { "Nothing here is dangerous: it is a model of the atom." };
        public override string Model => "The boxes show orbitals as energy levels. Real electrons are in clouds, not boxes, and from potassium on the 4s fills before 3d.";
        public override string[] DataSheet => new[] { "Atomic number Z = the number of protons", "Mass number A = protons + neutrons", "Relative atomic mass = the average of the isotopes' masses, weighted by their abundance" };

        public int Z => (int)z.Value; public int Charge => charge.Index == 0 ? 0 : UsualCharge(Z); public int Electrons => Z - Charge; public int A => Isotopes[Z - 1][Math.Min(mass.Index, Isotopes[Z - 1].Length - 1)];
        public int Neutrons => A - Z; public int Placed => placed;

        /// <summary>How many electrons each orbital holds when n electrons fill the atom by the rules.</summary>
        public static int[] Fill(int n) { var f = new int[Orbitals.Length]; for (int i = 0; i < Orbitals.Length && n > 0; i++) { int c = Math.Min(n, 2 * Orbitals[i].boxes); f[i] = c; n -= c; } return f; }
        /// <summary>The sp notation, such as 1s² 2s² 2p⁶ 3s¹.</summary>
        public static string Notation(int n) { var f = Fill(n); return string.Join(" ", Enumerable.Range(0, Orbitals.Length).Where(i => f[i] > 0).Select(i => Orbitals[i].name + Sup(f[i]))); }
        static string Sup(int v) => string.Concat(v.ToString().Select(c => "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']));
        /// <summary>The spins in each box after n electrons: +1 up, −1 down, 0 empty, by Hund's rule.</summary>
        public static int[][] Boxes(int n)
        {
            var f = Fill(n); var all = new List<int[]>();
            for (int i = 0; i < Orbitals.Length; i++)
            {
                int k = Orbitals[i].boxes, e = f[i]; var up = new int[k]; var down = new int[k];
                for (int j = 0; j < e; j++) { if (j < k) up[j] = 1; else down[j - k] = 1; }
                for (int j = 0; j < k; j++) all.Add(new[] { up[j], down[j] });
            }
            return all.ToArray();
        }
        public static string IonName(int z, int q) => q == 0 ? Names[z - 1] + " atom" : q > 0 ? $"{Names[z - 1]} ion ({Symbols[z - 1]}{(q > 1 ? q.ToString() : "")}⁺)" : $"{Names[z - 1]} ion ({Symbols[z - 1]}{(q < -1 ? (-q).ToString() : "")}⁻)";

        protected override void Build()
        {
            Scene.Look(0.1, 2.05, 0, 9.4, 0, 2);
            plane = new Plane(Scene, 0, 12, 0, 6.3, 0.5, 0.5, new V3(-2.9, 0.25, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            plane.Line("64748B", (0.6, 0.2), (0.6, 5.9)).Arrow = true; plane.Name("Energy", 0.75, 6.05);
            for (int i = 0; i < Orbitals.Length; i++)
            {
                var (name, n, level) = Orbitals[i]; double y = 0.5 + level * 1.15, x0 = name.EndsWith("p") ? 3.0 : 1.6;
                for (int j = 0; j < n; j++)
                {
                    double x = x0 + j * 0.9; plane.Polygon("0F172A", "FFFFFF", (x, y), (x + 0.8, y), (x + 0.8, y + 0.7), (x, y + 0.7));
                    var a = plane.Line("B91C1C"); a.Pixels = 3; a.Arrow = true; arrows.Add(a); var b2 = plane.Line("1D4ED8"); b2.Pixels = 3; b2.Arrow = true; arrows.Add(b2);
                }
                plane.Name(name, x0 - 0.45, y + 0.35);
            }
            card = Scene.Label("", 2.0, 2.6, 0, 0.19, "0F172A");
            z = Slider("z", "Atomic number Z", 1, 20, 1, 8, "", Changed); charge = Choice("charge", "Atom or ion", new[] { "The atom", "Its usual ion" }, Changed); mass = Choice("mass", "Isotope", new[] { "The first", "The second", "The third" }, Changed);
            charge.Enabled = () => UsualCharge(Z) != 0; mass.Enabled = () => Isotopes[Z - 1].Length > 1;
            Button("add", "Add an electron", () => { if (placed < Electrons) { placed++; Message = Say(); } }, true).Enabled = () => placed < Electrons;
            Button("all", "Fill them all", () => { placed = Electrons; Message = Say(); }).Enabled = () => placed < Electrons;
            Button("empty", "Empty the boxes", () => { placed = 0; Message = "The boxes are empty. Add the electrons one at a time."; });
            Read("Protons", () => Z.ToString()); Read("Neutrons", () => Neutrons.ToString()); Read("Electrons", () => Electrons.ToString());
            Table.Columns = new[] { new Column("Particle"), new Column("A", "", 0), new Column("p", "", 0), new Column("n", "", 0), new Column("e", "", 0), new Column("sp notation") }; Table.Needed = 3; Table.MaxRows = 30;
            Changed(); Ask();
        }

        void Changed() { if (plane == null) return; if (charge.Index == 1 && UsualCharge(Z) == 0) charge.Index = 0; if (mass.Index >= Isotopes[Z - 1].Length) mass.Index = 0; placed = 0; Message = $"{IonName(Z, Charge)}: {Z} protons and {Electrons} electrons. Add the electrons one at a time."; }

        string Say()
        {
            if (placed == Electrons) return $"All {Electrons} electrons are in: {Notation(Electrons)}. Record it.";
            var f = Fill(placed); int i = Array.FindLastIndex(f, c => c > 0); var o = Orbitals[i];
            return o.boxes == 3 && f[i] <= 3 ? $"Electron {placed} goes into an empty {o.name} box: Hund's rule, one in each p box before any pair." : o.boxes == 3 ? $"Electron {placed} pairs up in a {o.name} box with the opposite spin: the Pauli principle." : f[i] == 2 ? $"Electron {placed} fills {o.name} with the opposite spin: two at most in a box." : $"Electron {placed} goes into {o.name}, the lowest empty energy level: the Aufbau principle.";
        }

        protected override void Tick(double dt)
        {
            var boxes = Boxes(placed); int k = 0; int b = 0;
            for (int i = 0; i < Orbitals.Length; i++)
            {
                var (name, n, level) = Orbitals[i]; double y = 0.5 + level * 1.15, x0 = name.EndsWith("p") ? 3.0 : 1.6;
                for (int j = 0; j < n; j++, b++)
                {
                    double x = x0 + j * 0.9; var up = arrows[k++]; var down = arrows[k++];
                    up.Points = boxes[b][0] == 1 ? new[] { (x + 0.27, y + 0.08), (x + 0.27, y + 0.62) } : new (double, double)[0];
                    down.Points = boxes[b][1] == 1 ? new[] { (x + 0.53, y + 0.62), (x + 0.53, y + 0.08) } : new (double, double)[0];
                }
            }
            card.Text = $"{IonName(Z, Charge)}\n{Symbols[Z - 1]}-{A}: {Z} p, {Neutrons} n, {Electrons} e\n{(placed > 0 ? Notation(placed) : "")}";
        }

        protected override Cell[] Measure()
        {
            if (placed < Electrons) { Message = "Fill all the electrons first."; return null; }
            string who = IonName(Z, Charge) + $", {Symbols[Z - 1]}-{A}";
            if (Table.Rows.Any(r => r[0].Text == who)) { Message = "This one is recorded already. Choose another."; return null; }
            return new Cell[] { who, A, Z, Neutrons, Electrons, Notation(Electrons) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            var iso = new[] { ("chlorine", 35, 75.0, 37, 25.0), ("boron", 10, 20.0, 11, 80.0), ("copper", 63, 69.0, 65, 31.0), ("magnesium", 24, 79.0, 26, 21.0) }[Random.Next(4)];
            double ram = (iso.Item2 * iso.Item3 + iso.Item4 * iso.Item5) / 100;
            Questions.Add(new Question
            {
                Concept = "Relative atomic mass from isotopes", Marks = 3, Unit = "",
                Ask = $"Naturally occurring {iso.Item1} is {Num(iso.Item3, 0)} % {iso.Item1}-{iso.Item2} and {Num(iso.Item5, 0)} % {iso.Item1}-{iso.Item4}. Calculate its relative atomic mass.",
                Answer = () => ram,
                Working = () => new[] { $"A(r) = ({iso.Item2} × {Num(iso.Item3, 0)} + {iso.Item4} × {Num(iso.Item5, 0)}) ÷ 100", $"A(r) = {Num(ram, 2)}" },
                Why = "The relative atomic mass is the average of the isotopes' masses, each weighted by how much of it there is.",
                Slips = { new Slip { Value = () => ram * 100, Code = "not-divided", Help = "The percentages add up to 100. Divide by 100." } }
            });
            double ra = new[] { 28.11, 28.09, 28.15 }[Random.Next(3)], p29 = new[] { 4.7, 5.0, 5.6 }[Random.Next(3)];
            double p30 = (100 * ra - 28 * (100 - p29) - 29 * p29) / (30 - 28), p28 = 100 - p29 - p30;
            Questions.Add(new Question
            {
                Concept = "A missing abundance", Marks = 5, Unit = "%", Within = 0.03,
                Ask = $"Silicon has three isotopes: Si-28, Si-29 ({Num(p29, 1)} %) and Si-30. Its relative atomic mass is {Num(28 * p28 / 100 + 29 * p29 / 100 + 30 * p30 / 100, 3)}. Calculate the percentage of Si-30.",
                Answer = () => p30,
                Working = () => new[] { $"Let Si-30 be x %, so Si-28 is (100 − {Num(p29, 1)} − x) %", $"{Num(28 * p28 / 100 + 29 * p29 / 100 + 30 * p30 / 100, 3)} = [28(100 − {Num(p29, 1)} − x) + 29({Num(p29, 1)}) + 30x] ÷ 100", $"x = {Num(p30, 2)} %" },
                Why = "All the abundances add up to 100 %, so one unknown is enough to write the equation.",
                Slips = { new Slip { Value = () => 100 - p29, Code = "two-isotopes", Help = "There are three isotopes. Si-28 is part of the rest too." } }
            });
            Questions.Add(new Question
            {
                Concept = "An ion's particles", Marks = 2, Ask = "How many protons, neutrons and electrons does ²⁷₁₃Al³⁺ have?",
                Options = new[] { "13 protons, 14 neutrons, 10 electrons", "13 protons, 14 neutrons, 16 electrons", "13 protons, 27 neutrons, 10 electrons", "14 protons, 13 neutrons, 13 electrons" },
                Why = "Z = 13 protons. A − Z = 27 − 13 = 14 neutrons. A 3+ ion has lost 3 electrons: 13 − 3 = 10.",
                Slips = { new Slip { Option = 1, Code = "gained", Help = "A positive ion has lost electrons, not gained them." }, new Slip { Option = 2, Code = "a-as-n", Help = "The mass number counts protons and neutrons together." } }
            });
            Questions.Add(new Question
            {
                Concept = "Hund's rule", Marks = 2, Ask = "In the Aufbau diagram of nitrogen, the three 2p electrons are in three different boxes with the same spin. Which rule is that?",
                Options = new[] { "Hund's rule", "The Pauli exclusion principle", "The Aufbau principle", "The law of constant composition" },
                Why = "Hund's rule: electrons go one into each orbital of the same energy before any pair up.",
                Slips = { new Slip { Option = 1, Code = "pauli", Help = "Pauli says at most two electrons, of opposite spin, in one orbital." }, new Slip { Option = 2, Code = "aufbau", Help = "Aufbau is about filling the lowest energy first." } }
            });
            Questions.Add(new Question
            {
                Concept = "Isotopes in words", Marks = 2, Ask = "Which statement describes isotopes?",
                Options = new[] { "Atoms of the same element with the same number of protons but different numbers of neutrons", "Atoms of different elements with the same mass number", "Atoms of the same element with different numbers of protons", "Ions of the same element with different charges" },
                Why = "Isotopes have the same atomic number, so they are the same element, but different mass numbers.",
                Slips = { new Slip { Option = 2, Code = "protons-differ", Help = "A different number of protons means a different element." } }
            });
        }
    }
}
