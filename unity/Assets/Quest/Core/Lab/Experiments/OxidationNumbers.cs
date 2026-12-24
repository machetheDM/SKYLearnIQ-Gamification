using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Six real reactions. The learner gives four atoms their oxidation numbers with the help of the rules, runs the
    /// reaction, and sees which atom climbs the ladder of oxidation numbers and which one falls.
    /// </summary>
    public class OxidationNumbers : Experiment
    {
        /// <summary>An atom that the learner gets: A and B are one element before and after, and C and D another.</summary>
        class Atom { public string Element, In, Rule, Sum; public int Number, Item; public double X, Y; }
        class Reaction
        {
            public string Name, Equation, Given, Seen, Oxidation, Reduction, Oxidiser, Reducer, Adding, Kind; public string[] Left, Right; public Atom[] Atoms;
            public int Electrons, Oxidised;                      // 0: the element of A and B, 1: that of C and D, 2: nothing
            public string Before, After; public double AlphaBefore = 0.5, AlphaAfter = 0.5; public string Gas;
        }

        const string Free = "An element on its own, not in a compound, always has the oxidation number 0.", Ion = "An ion of one atom has an oxidation number equal to its charge.";
        static readonly Reaction[] reactions =
        {
            new Reaction
            {
                Name = "Mg + HCl", Equation = "Mg + 2HCl → MgCl₂ + H₂", Left = new[] { "Mg", "HCl" }, Right = new[] { "MgCl₂", "H₂" }, Given = "Given: Cl is −1", Electrons = 2, Oxidised = 0,
                Atoms = new[]
                {
                    new Atom { Element = "Mg", In = "Mg", Number = 0, Item = 0, Rule = Free, Sum = "Mg is an element here. It has not lost or gained electrons." }, new Atom { Element = "Mg", In = "MgCl₂", Number = 2, Item = 2, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "Cl is −1, and there are two of them: Mg + 2(−1) = 0." },
                    new Atom { Element = "H", In = "HCl", Number = 1, Item = 1, X = 0.31, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "Cl is −1: H + (−1) = 0." }, new Atom { Element = "H", In = "H₂", Number = 0, Item = 3, Rule = Free, Sum = "H₂ is an element, although it has two atoms." }
                },
                Oxidation = "Mg → Mg²⁺ + 2e⁻", Reduction = "2H⁺ + 2e⁻ → H₂", Oxidiser = "HCl (its H⁺ ions)", Reducer = "Mg", Adding = "Both have 2e⁻, so you can add them at once: Mg + 2H⁺ → Mg²⁺ + H₂.", Seen = "The magnesium gets smaller and bubbles of hydrogen rise.", Before = "DCECF4", After = "DCECF4", Gas = "FFFFFF"
            },
            new Reaction
            {
                Name = "MnO₂ + HCl", Equation = "MnO₂ + 4HCl → MnCl₂ + Cl₂ + 2H₂O", Left = new[] { "MnO₂", "HCl" }, Right = new[] { "MnCl₂", "Cl₂", "H₂O" }, Given = "Given: H is +1 and O is −2", Electrons = 2, Oxidised = 1,
                Atoms = new[]
                {
                    new Atom { Element = "Mn", In = "MnO₂", Number = 4, Item = 0, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "O is −2, and there are two of them: Mn + 2(−2) = 0." }, new Atom { Element = "Mn", In = "MnCl₂", Number = 2, Item = 2, Rule = "In a compound the numbers of all the atoms add up to 0. Cl in a chloride is −1.", Sum = "Mn + 2(−1) = 0." },
                    new Atom { Element = "Cl", In = "HCl", Number = -1, Item = 1, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "H is +1: (+1) + Cl = 0." }, new Atom { Element = "Cl", In = "Cl₂", Number = 0, Item = 3, Rule = Free, Sum = "Cl₂ is an element, although it has two atoms." }
                },
                Oxidation = "2Cl⁻ → Cl₂ + 2e⁻", Reduction = "MnO₂ + 4H⁺ + 2e⁻ → Mn²⁺ + 2H₂O", Oxidiser = "MnO₂", Reducer = "HCl (its Cl⁻ ions)", Adding = "Both have 2e⁻, so you can add them at once.", Seen = "The black solid disappears and a pale green gas rises: poisonous chlorine.", Before = "DCECF4", After = "F3E7E4", Gas = "BFD45A"
            },
            new Reaction
            {
                Name = "MnO₄⁻ + Fe²⁺", Equation = "MnO₄⁻ + 5Fe²⁺ + 8H⁺ → Mn²⁺ + 5Fe³⁺ + 4H₂O", Left = new[] { "MnO₄⁻", "Fe²⁺", "H⁺" }, Right = new[] { "Mn²⁺", "Fe³⁺", "H₂O" }, Given = "Given: H is +1 and O is −2", Electrons = 5, Oxidised = 1,
                Atoms = new[]
                {
                    new Atom { Element = "Mn", In = "MnO₄⁻", Number = 7, Item = 0, Rule = "In an ion of many atoms the numbers add up to the charge of the ion.", Sum = "O is −2, and there are four. The charge is −1: Mn + 4(−2) = −1." }, new Atom { Element = "Mn", In = "Mn²⁺", Number = 2, Item = 3, Rule = Ion, Sum = "Look at the charge of Mn²⁺." },
                    new Atom { Element = "Fe", In = "Fe²⁺", Number = 2, Item = 1, Rule = Ion, Sum = "Look at the charge of Fe²⁺." }, new Atom { Element = "Fe", In = "Fe³⁺", Number = 3, Item = 4, Rule = Ion, Sum = "Look at the charge of Fe³⁺." }
                },
                Oxidation = "Fe²⁺ → Fe³⁺ + e⁻", Reduction = "MnO₄⁻ + 8H⁺ + 5e⁻ → Mn²⁺ + 4H₂O", Oxidiser = "MnO₄⁻", Reducer = "Fe²⁺", Adding = "Multiply the oxidation by 5, so that both have 5e⁻. Then add them.", Seen = "The purple colour of MnO₄⁻ disappears. Fe³⁺ makes the solution yellow.", Before = "7A1F8C", After = "EBCB6A", AlphaBefore = 0.85, AlphaAfter = 0.7
            },
            new Reaction
            {
                Name = "Cr₂O₇²⁻ + SO₂", Equation = "Cr₂O₇²⁻ + 3SO₂ + 2H⁺ → 2Cr³⁺ + 3SO₄²⁻ + H₂O", Left = new[] { "Cr₂O₇²⁻", "SO₂", "H⁺" }, Right = new[] { "Cr³⁺", "SO₄²⁻", "H₂O" }, Given = "Given: H is +1 and O is −2", Electrons = 6, Oxidised = 1,
                Atoms = new[]
                {
                    new Atom { Element = "Cr", In = "Cr₂O₇²⁻", Number = 6, Item = 0, X = -0.32, Rule = "In an ion of many atoms the numbers add up to the charge of the ion.", Sum = "There are two Cr atoms and seven O atoms. The charge is −2: 2(Cr) + 7(−2) = −2." }, new Atom { Element = "Cr", In = "Cr³⁺", Number = 3, Item = 3, Rule = Ion, Sum = "Look at the charge of Cr³⁺." },
                    new Atom { Element = "S", In = "SO₂", Number = 4, Item = 1, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "O is −2, and there are two of them: S + 2(−2) = 0." }, new Atom { Element = "S", In = "SO₄²⁻", Number = 6, Item = 4, Rule = "In an ion of many atoms the numbers add up to the charge of the ion.", Sum = "S + 4(−2) = −2." }
                },
                Oxidation = "SO₂ + 2H₂O → SO₄²⁻ + 4H⁺ + 2e⁻", Reduction = "Cr₂O₇²⁻ + 14H⁺ + 6e⁻ → 2Cr³⁺ + 7H₂O", Oxidiser = "Cr₂O₇²⁻", Reducer = "SO₂", Adding = "Multiply the oxidation by 3, so that both have 6e⁻. Then add them, and cancel the extra H⁺ and H₂O.", Seen = "The orange solution turns green. Cr³⁺ ions are green.", Before = "F08A24", After = "3E9463", AlphaBefore = 0.85, AlphaAfter = 0.85
            },
            new Reaction
            {
                Name = "HCl + NaOH", Equation = "HCl + NaOH → NaCl + H₂O", Left = new[] { "HCl", "NaOH" }, Right = new[] { "NaCl", "H₂O" }, Given = "Given: H is +1 and Na is +1", Oxidised = 2, Kind = "a neutralisation: a proton moves, not an electron",
                Atoms = new[]
                {
                    new Atom { Element = "Cl", In = "HCl", Number = -1, Item = 0, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "(+1) + Cl = 0." }, new Atom { Element = "Cl", In = "NaCl", Number = -1, Item = 2, X = 0.2, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "(+1) + Cl = 0." },
                    new Atom { Element = "O", In = "NaOH", Number = -2, Item = 1, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "(+1) + O + (+1) = 0." }, new Atom { Element = "O", In = "H₂O", Number = -2, Item = 3, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "2(+1) + O = 0." }
                },
                Seen = "You see no change, but the solution gets warmer.", Before = "DCECF4", After = "DCECF4"
            },
            new Reaction
            {
                Name = "AgNO₃ + NaCl", Equation = "AgNO₃ + NaCl → AgCl + NaNO₃", Left = new[] { "AgNO₃", "NaCl" }, Right = new[] { "AgCl", "NaNO₃" }, Given = "Given: Na is +1, Cl is −1 and O is −2", Oxidised = 2, Kind = "a precipitation: ions change partners and make a solid",
                Atoms = new[]
                {
                    new Atom { Element = "Ag", In = "AgNO₃", Number = 1, Item = 0, X = -0.42, Rule = "AgNO₃ is made of two ions, and one of them is NO₃⁻. The compound has no charge.", Sum = "The charge of NO₃⁻ is −1, so what is the charge of the silver ion?" }, new Atom { Element = "Ag", In = "AgCl", Number = 1, Item = 2, X = -0.2, Rule = "In a compound the numbers of all the atoms add up to 0.", Sum = "Ag + (−1) = 0." },
                    new Atom { Element = "N", In = "AgNO₃", Number = 5, Item = 0, X = 0.2, Rule = "Look at the ion NO₃⁻. The numbers add up to its charge.", Sum = "O is −2, and there are three. The charge is −1: N + 3(−2) = −1." }, new Atom { Element = "N", In = "NaNO₃", Number = 5, Item = 3, X = 0.2, Rule = "Look at the ion NO₃⁻. The numbers add up to its charge.", Sum = "N + 3(−2) = −1." }
                },
                Seen = "Two clear solutions make a white solid: silver chloride.", Before = "DCECF4", After = "F7F9FB", AlphaAfter = 0.96
            }
        };

        LabChoice pick, atom, oxidised; LabSlider number;
        AtpIonsBoard board; Prop ladder, beaker, coil; Sign equation, arrow, line1, line2, line3; Shape mark; Emitter gas; readonly Shape[] ghosts = new Shape[2];
        readonly Sign[] names = new Sign[6], tags = new Sign[4], tokens = new Sign[2];
        readonly bool[] found = new bool[4]; readonly int[] tries = new int[4];
        double k, clock; bool ran, running, told;

        public override string Id => "oxidation-numbers";
        public override string Title => "Oxidation numbers: who loses electrons?";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Give atoms their oxidation numbers, and use them to find out what is oxidised and what is reduced.";
        public override string[] Method => new[]
        {
            "Choose a reaction. Four atoms have the letters A, B, C and D. Give each one its oxidation number and check it.",
            "Run the reaction. Watch the ladder. Which atom goes up, and which one goes down?",
            "Decide what was oxidised, or if nothing was. Then read the half-reactions on the board.",
            "Do at least one of the first four reactions, and one of the last two. What is the difference?"
        };
        public override string[] Safety => new[] { "MnO₂ with concentrated HCl makes poisonous chlorine. Your teacher does this in a fume cupboard.", "Dichromates are poisonous and can cause cancer. SO₂ hurts the lungs.", "Silver nitrate stains the skin. Wear gloves and goggles." };
        public override string Model => "An oxidation number is a way of counting electrons. In MnO₄⁻ the manganese does not really carry a charge of +7, because its bonds with oxygen are covalent. The balls show which atoms belong together, not their true sizes.";
        public override string[] DataSheet => new[]
        {
            "An element on its own: 0", "An ion of one atom: its charge", "Oxygen in compounds: −2 (in peroxides −1)", "Hydrogen in compounds: +1 (with metals −1)", "Group 1 metals in compounds: +1. Group 2: +2", "A compound: all the numbers add up to 0", "An ion of many atoms: all the numbers add up to its charge",
            "Oxidation: loss of electrons; the oxidation number increases", "Reduction: gain of electrons; the oxidation number decreases"
        };

        Reaction R => reactions[pick.Index];
        static string Signed(int n) => n > 0 ? "+" + n : n < 0 ? "−" + -n : "0";

        protected override void Build()
        {
            Scene.Look(0, 2.6, 0, 11.4, 0, 5);
            board = new AtpIonsBoard(Scene, -1.2, 0.9, 1); board.Prop.At = new V3(-1.2, -0.62, 0.9);
            equation = board.Words(0, 1.0, 0.23); arrow = board.Words(0, 0, 0.36); line1 = board.Words(0, -0.5, 0.19); line2 = board.Words(0, -0.78, 0.19); line3 = board.Words(0, -1.06, 0.19);
            mark = board.Patch(0, 0, 0.62, 0.27, "FDE68A");
            for (int i = 0; i < 6; i++) names[i] = board.Words(0, 0, 0.18, "475569");
            for (int i = 0; i < 4; i++) tags[i] = board.Words(0, 0, 0.23, i < 2 ? "6D28D9" : "B45309");
            ladder = Scene.Add("AtpIonsLadder", 2.75, 0, 0.5);
            for (int i = 0; i < 2; i++) { tokens[i] = Scene.Label("", 0, 0, 0, 0.24, i == 0 ? "6D28D9" : "B45309"); ghosts[i] = Scene.Shape(i == 0 ? "6D28D9" : "B45309", 1, true).Ring(0.17, 0.02); }
            beaker = Scene.Add("BeakerSmall", -1.2, 0, -0.9); beaker.Scale = 1.5; beaker.Liquid.Volume = 45; beaker.Tap = "run";
            coil = Scene.Add("MagnesiumCoil", -1.2, 0.2, -0.95); coil.Scale = 2.2;
            gas = Scene.Emit(new Emitter { Size = 0.035, Life = 2.2, Spread = 0.2, Speed = new V3(0, 0.55, 0), Alpha = 0.85 });

            pick = Choice("reaction", "Reaction", reactions.Select(r => r.Name).ToArray(), () => { Fresh(); Message = "Which atom do you want to start with? The oxidation numbers of the other atoms are given on the board."; });
            atom = Choice("atom", "Atom", new[] { "A", "B", "C", "D" }, () => { number.Set(0); Message = Say(); }); atom.Visible = () => !found.All(f => f);
            number = Slider("number", "Oxidation number", -3, 7, 1, 0); number.Format = v => Signed((int)Math.Round(v)); number.Visible = atom.Visible;
            var check = Button("check", "Check this number", Check, true); check.Visible = atom.Visible; check.Enabled = () => !found[atom.Index];
            var run = Button("run", "Run the reaction", () => { running = true; k = 0; told = false; gas.Clear(); Message = R.Seen; }, true); run.Visible = () => found.All(f => f); run.Enabled = () => !running; run.Text = () => ran ? "Run it again" : "Run the reaction";
            oxidised = Choice("oxidised", "What was oxidised?", new[] { "The element of A and B", "The element of C and D", "Nothing" });
            var tell = Button("tell", "Check my answer", Tell, true); oxidised.Visible = tell.Visible = () => ran && !told && !running;
            Read("Atoms found", () => $"{found.Count(f => f)} of 4");
            Fresh(); Message = "Atom A is the magnesium on the left. Set its oxidation number and check it.";
            Ask();
        }

        void Fresh() { for (int i = 0; i < 4; i++) { found[i] = false; tries[i] = 0; } atom.Index = 0; number.Value = 0; ran = running = told = false; k = 0; gas.Clear(); gas.Rate = 0; oxidised.Index = 2; }
        string Say() { var a = R.Atoms[atom.Index]; return found[atom.Index] ? $"{atom.Picked}: {a.Element} in {a.In} is {Signed(a.Number)}." : $"{atom.Picked} is {a.Element} in {a.In}. What is its oxidation number?"; }

        void Check()
        {
            int i = atom.Index; var a = R.Atoms[i];
            if ((int)Math.Round(number.Value) != a.Number) { Message = tries[i]++ == 0 ? "Not yet. " + a.Rule : "Not yet. " + a.Sum; return; }
            found[i] = true; string right = $"Right: {a.Element} in {a.In} is {Signed(a.Number)}. ";
            int next = Enumerable.Range(1, 3).Select(d => (i + d) % 4).FirstOrDefault(j => !found[j]);
            if (found.All(f => f)) { Message = right + "All four are on the board. Now run the reaction."; return; }
            atom.Index = next; number.Value = 0; Message = right + Say();
        }

        void Tell()
        {
            var r = R; int mine = oxidised.Index;
            if (mine == r.Oxidised)
            {
                told = true;
                if (r.Oxidised == 2) { Message = $"Right. No oxidation number changes, so no electrons move. This is not a redox reaction. It is {r.Kind}."; return; }
                var up = r.Atoms[r.Oxidised * 2]; var after = r.Atoms[r.Oxidised * 2 + 1];
                Message = $"Right. {up.Element} loses electrons, and its number increases from {Signed(up.Number)} to {Signed(after.Number)}. That is oxidation. {r.Adding}"; return;
            }
            if (mine == 2) Message = "Look at the ladder again. Did a token move?";
            else if (r.Oxidised == 2) { var a = r.Atoms[mine * 2]; Message = $"{a.Element} is {Signed(a.Number)} before and after. Did it lose electrons?"; }
            else { var a = r.Atoms[mine * 2]; Message = $"The number of {a.Element} becomes smaller, so {a.Element} gains electrons. That is reduction. What is oxidation?"; }
        }

        protected override void Tick(double dt)
        {
            clock += dt; Scene.Dots.Clear(); var r = R;
            if (running) { k += dt / 4; if (k >= 1) { k = 1; running = false; ran = true; Message = R.Seen + " What was oxidised?"; } }
            double now = ran && !running ? 1 : k, move = Math.Min(1, Math.Max(0, (now - 0.3) / 0.5)); move = move * move * (3 - 2 * move);

            // The board.
            equation.Text = r.Equation; int all = r.Left.Length + r.Right.Length; double step = 5.15 / (all + 0.55), size = all > 5 ? 0.52 : 0.68;
            double U(int i) => -2.575 + step * (i + 0.5 + (i >= r.Left.Length ? 0.55 : 0));
            arrow.At = board.Local(-2.575 + step * (r.Left.Length + 0.27), 0.27); arrow.Text = "→";
            for (int i = 0; i < 6; i++)
            {
                names[i].Text = i < all ? i < r.Left.Length ? r.Left[i] : r.Right[i - r.Left.Length] : ""; if (i >= all) continue;
                names[i].At = board.Local(U(i), -0.17); board.Molecule(U(i), 0.24, names[i].Text, size);
            }
            for (int i = 0; i < 4; i++)
            {
                // Two atoms in one molecule get tags beside each other.
                var a = r.Atoms[i]; double u = U(a.Item) + a.X * size; bool twin = r.Atoms.Count(b => b.Item == a.Item) > 1; if (twin) u += a.X < 0 ? -0.08 : 0.14;
                tags[i].At = board.Local(u, 0.66); tags[i].Text = "ABCD"[i] + (found[i] ? ": " + Signed(a.Number) : ": ?");
                if (i == atom.Index) mark.At = board.Local(u, 0.66, 0.012);
            }
            mark.Visible = !found.All(f => f);
            bool redox = r.Oxidised != 2; string Colour(int pair) => pair == 0 ? "6D28D9" : "B45309";
            line1.Colour = redox ? Colour(r.Oxidised) : "0F172A"; line2.Colour = redox ? Colour(1 - r.Oxidised) : "0F172A"; line3.Colour = "0F172A";
            line1.Text = !told ? r.Given : redox ? "Oxidation: " + r.Oxidation : "No oxidation number has changed"; line2.Text = !told ? "" : redox ? "Reduction: " + r.Reduction : "Not a redox reaction";
            line3.Text = told && redox ? $"Oxidising agent: {r.Oxidiser}. Reducing agent: {r.Reducer}" : ""; line3.Size = line3.Text.Length > 62 ? 0.155 : 0.17;

            // The ladder.
            var at = new V3[2];
            for (int p = 0; p < 2; p++)
            {
                var a = r.Atoms[2 * p]; var b = r.Atoms[2 * p + 1]; double side = p == 0 ? -1 : 1, level = a.Number + (b.Number - a.Number) * move;
                V3 On(double n) => ladder.Anchor("Zero") + new V3(side * 0.62, 0.4 * n, -0.12);
                at[p] = On(level); bool on = found[2 * p]; tokens[p].Visible = on; tokens[p].Text = a.Element; tokens[p].At = at[p] + new V3(side * 0.42, 0, 0);
                if (on) Scene.Dots.Add(new Dot { At = at[p], Size = 0.15, Colour = Colour(p), Alpha = 1 });
                ghosts[p].Visible = found[2 * p + 1]; ghosts[p].At = On(b.Number); ghosts[p].Alpha = 0.6;
            }
            // Electrons jump from the atom that climbs to the atom that falls.
            if (redox && now > 0.25 && now < 0.86)
            {
                var from = at[r.Oxidised]; var to = at[1 - r.Oxidised];
                for (int i = 0; i < r.Electrons; i++)
                {
                    double t = (now - 0.27 - 0.06 * i) / 0.22; if (t < 0 || t > 1) continue;
                    Scene.Dots.Add(new Dot { At = V3.Lerp(from, to, t) + new V3(0, 0.5 * 4 * t * (1 - t), -0.35), Size = 0.085, Colour = Redox.Electron, Alpha = 1, Bright = true });
                }
            }

            // The beaker.
            double done = Math.Min(1, Math.Max(0, (now - 0.1) / 0.75));
            beaker.Liquid.Colour = Mix(r.Before, r.After, done); beaker.Liquid.Alpha = r.AlphaBefore + (r.AlphaAfter - r.AlphaBefore) * done;
            coil.Visible = pick.Index == 0; double left = Math.Sqrt(1 - 0.75 * done); coil["Ribbon"].Scale = new V3(left, left, 0.5 + 0.5 * left);
            if (pick.Index == 1) for (int i = 0; i < 26; i++) { double a = i * 2.4, q = 0.42 * Math.Sqrt((i + 0.5) / 26), s = 0.045 * (1 - done); if (s > 0.006) Scene.Dots.Add(new Dot { At = beaker.At + new V3(q * Math.Cos(a), 0.09, q * Math.Sin(a) * 0.8), Size = s, Colour = "1F1B1B", Alpha = 1 }); }
            if (pick.Index == 5 && now > 0) for (int i = 0; i < 40; i++) { double a = i * 2.4, q = 0.4 * Math.Sqrt((i + 0.5) / 40), fall = Math.Min(1, now * 1.5 - 0.02 * i); if (fall > 0) Scene.Dots.Add(new Dot { At = beaker.At + new V3(q * Math.Cos(a), 0.08 + 0.5 * (1 - fall), q * Math.Sin(a) * 0.8 - 0.05), Size = 0.04, Colour = "FFFFFF", Alpha = 1 }); }
            gas.Colour = r.Gas ?? "FFFFFF"; gas.At = beaker.At + new V3(0, 0.15, 0); gas.Rate = r.Gas != null && running && done < 0.95 ? 26 : 0; gas.Ceiling = pick.Index == 1 ? 1.9 : beaker.Surface.Y;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Oxidation number in an ion", Marks = 2, Within = 0.001, Ask = "Calculate the oxidation number of carbon in the oxalate ion, C<sub>2</sub>O<sub>4</sub><sup>2−</sup>.",
                Answer = () => 3,
                Slips =
                {
                    new Slip { Code = "charge-ignored", Value = () => 4, Help = "The numbers must add up to the charge of the ion, not to 0." }, new Slip { Code = "both-atoms-together", Value = () => 6, Help = "That is the total for all the carbon atoms. How many are there?" },
                    new Slip { Code = "sign-of-number", Value = () => -3, Help = "Oxygen is negative. Can carbon be negative too?" }
                },
                Working = () => new[] { "O is −2: 2(C) + 4(−2) = −2", "2(C) = +6", "C = +3" }
            });
            Questions.Add(new Question
            {
                Concept = "Redox or not", Marks = 2, Ask = "Which one is a redox reaction? Use oxidation numbers.",
                Options = new[] { "CuO + H<sub>2</sub> → Cu + H<sub>2</sub>O", "Na<sub>2</sub>CO<sub>3</sub> + 2HCl → 2NaCl + H<sub>2</sub>O + CO<sub>2</sub>", "Pb(NO<sub>3</sub>)<sub>2</sub> + 2KI → PbI<sub>2</sub> + 2KNO<sub>3</sub>", "NH<sub>3</sub> + HNO<sub>3</sub> → NH<sub>4</sub>NO<sub>3</sub>" }, Right = 0,
                Why = "Cu goes from +2 to 0 and H goes from 0 to +1, so electrons move. In the other reactions every atom keeps its oxidation number.",
                Slips =
                {
                    new Slip { Option = 1, Code = "gas-means-redox", Help = "A gas forms, but does a number change? Work out C in CO₃²⁻ and in CO₂." }, new Slip { Option = 2, Code = "precipitation-is-redox", Help = "Two solutions make a solid. Compare this with AgNO₃ and NaCl on the board." },
                    new Slip { Option = 3, Code = "neutralisation-is-redox", Help = "An acid and a base react. Which particle moves in a neutralisation?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Reducing agent", Marks = 2, Ask = "Fe<sub>2</sub>O<sub>3</sub> + 3CO → 2Fe + 3CO<sub>2</sub>. Which substance is the reducing agent, and why?",
                Options = new[] { "CO, because the oxidation number of C increases from +2 to +4", "CO, because the oxidation number of C decreases from +4 to +2", "Fe<sub>2</sub>O<sub>3</sub>, because the oxidation number of Fe decreases from +3 to 0", "Fe<sub>2</sub>O<sub>3</sub>, because Fe gains electrons" }, Right = 0,
                Why = "A reducing agent loses electrons, so it is oxidised and its oxidation number increases. The carbon in CO goes from +2 to +4.",
                Slips =
                {
                    new Slip { Option = 1, Code = "number-direction", Help = "Work out C in CO, and then C in CO₂." }, new Slip { Option = 2, Code = "agent-is-reduced", Help = "This substance is reduced. Does it give electrons or take them?" }, new Slip { Option = 3, Code = "agent-is-reduced", Help = "A substance that gains electrons takes them from another substance. So which kind of agent is it?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Counting electrons", Marks = 2, Within = 0.001, Ask = "In acid, Cr<sub>2</sub>O<sub>7</sub><sup>2−</sup> changes to Cr<sup>3+</sup>. How many electrons does one Cr<sub>2</sub>O<sub>7</sub><sup>2−</sup> ion gain?",
                Answer = () => 6, Slips = { new Slip { Code = "one-atom-only", Value = () => 3, Help = "That is right for one Cr atom. How many are in the ion?" }, new Slip { Code = "used-old-number", Value = () => 12, Help = "Compare the number before with the number after. The difference is what each atom gains." } },
                Working = () => new[] { "In Cr₂O₇²⁻: 2(Cr) + 7(−2) = −2, so Cr = +6", "Each Cr goes from +6 to +3 and gains 3e⁻", "Two Cr atoms gain 2 × 3 = 6e⁻" }
            });
            Questions.Add(new Question
            {
                Concept = "Adding half-reactions", Marks = 2, Ask = "Al → Al<sup>3+</sup> + 3e<sup>−</sup> and Cu<sup>2+</sup> + 2e<sup>−</sup> → Cu. Which is the balanced net ionic equation?",
                Options = new[] { "2Al + 3Cu<sup>2+</sup> → 2Al<sup>3+</sup> + 3Cu", "Al + Cu<sup>2+</sup> → Al<sup>3+</sup> + Cu", "3Al + 2Cu<sup>2+</sup> → 3Al<sup>3+</sup> + 2Cu", "2Al<sup>3+</sup> + 3Cu → 2Al + 3Cu<sup>2+</sup>" }, Right = 0,
                Why = "Multiply the oxidation by 2 and the reduction by 3, so that both have 6e⁻. The electrons then cancel, and the charge is +6 on both sides.",
                Slips =
                {
                    new Slip { Option = 1, Code = "electrons-not-equal", Help = "The atoms balance, but add up the charge on each side." }, new Slip { Option = 2, Code = "multipliers-swapped", Help = "How many electrons do 3 Al atoms lose, and how many do 2 Cu²⁺ ions gain?" },
                    new Slip { Option = 3, Code = "reaction-reversed", Help = "In the half-reactions, is Al used up or made?" }
                }
            });
        }
    }
}
