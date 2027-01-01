using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, atomic combinations: the potential energy graph for two atoms that form a bond. Every November paper of 2022 to 2025
    /// has it, for 4 to 8 marks (see docs/physical-sciences-grade-11-plan.md): name the point where the molecule is most stable, read
    /// the bond length and the bond energy, explain why the energy falls and then rises, and compare two curves by atomic size or by
    /// the number of shared pairs. A slider brings the two atoms together, with a dot on the curve and the force that wins. The steps
    /// then read and explain the graph, and every wrong choice is a slip that the examiners report.
    /// </summary>
    public class BondEnergyGraph : Experiment, IGrade11
    {
        public static readonly string[] Kinds = { "Read one graph", "Compare two curves" };
        /// <summary>A diatomic molecule: its two atoms, bond, length in pm and bond energy in kJ·mol⁻¹ (textbook values).</summary>
        public class Molecule { public string Name, A, B, Bond; public double Length, Energy, RA, RB; public int Pairs = 1; }
        public static readonly Molecule[] Molecules =
        {
            new Molecule { Name = "H₂", A = "H", B = "H", Bond = "H–H", Length = 74, Energy = 436, RA = 0.25, RB = 0.25 },
            new Molecule { Name = "HF", A = "H", B = "F", Bond = "H–F", Length = 92, Energy = 567, RA = 0.25, RB = 0.32 },
            new Molecule { Name = "HCl", A = "H", B = "Cl", Bond = "H–Cl", Length = 127, Energy = 431, RA = 0.25, RB = 0.42 },
            new Molecule { Name = "HBr", A = "H", B = "Br", Bond = "H–Br", Length = 141, Energy = 366, RA = 0.25, RB = 0.48 },
            new Molecule { Name = "HI", A = "H", B = "I", Bond = "H–I", Length = 161, Energy = 299, RA = 0.25, RB = 0.56 },
            new Molecule { Name = "Cl₂", A = "Cl", B = "Cl", Bond = "Cl–Cl", Length = 199, Energy = 242, RA = 0.42, RB = 0.42 },
            new Molecule { Name = "Br₂", A = "Br", B = "Br", Bond = "Br–Br", Length = 228, Energy = 193, RA = 0.48, RB = 0.48 },
            new Molecule { Name = "O₂", A = "O", B = "O", Bond = "O=O", Length = 121, Energy = 498, RA = 0.33, RB = 0.33, Pairs = 2 },
            new Molecule { Name = "N₂", A = "N", B = "N", Bond = "N≡N", Length = 110, Energy = 945, RA = 0.35, RB = 0.35, Pairs = 3 }
        };
        /// <summary>Pairs for the comparison: the second has the longer, weaker bond.</summary>
        public static readonly (string a, string b)[] Pairs = { ("HF", "HCl"), ("HCl", "HBr"), ("HBr", "HI"), ("HCl", "HI"), ("Cl₂", "Br₂"), ("N₂", "O₂") };
        public static Molecule Of(string name) => Molecules.First(m => m.Name == name);

        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public class Problem
        {
            public int Kind; public Molecule M, N; public bool MisP = true; public string Story; public List<Move> Steps = new List<Move>();
            public double Rmax, Etop, Elow;
        }

        /// <summary>The potential energy of two atoms at a distance r (pm) apart, in kJ·mol⁻¹: a Morse curve with its lowest point at the
        /// bond length and the bond energy below zero.</summary>
        public static double Energy(Molecule m, double r) { double a = 2.2 / m.Length, e = 1 - Math.Exp(-a * (r - m.Length)); return m.Energy * (e * e - 1); }
        /// <summary>Where the curve crosses zero, nearer than the bond length.</summary>
        public static double Zero(Molecule m) => m.Length - Math.Log(2) * m.Length / 2.2;

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign story, result, eAxis, rAxis, force; readonly Sign[] log = new Sign[6]; readonly List<Sign> ticks = new List<Sign>(); readonly Sign[] points = new Sign[4]; Sign pName, qName;
        Shape axes, grid, curveP, curveQ, drop, dot, atomA, atomB; Sign nameA, nameB; LabChoice kind, pick; LabSlider gap;
        const double X0 = -5.4, X1 = 0.5, YTop = 2.35, YLow = -3.2;

        public override string Id => "bond-energy-graph";
        public override string Title => "The potential energy graph of a bond";
        public override string Topic => "Atomic combinations";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Follow the potential energy of two atoms as they come together, and read the bond length and the bond energy from the graph. Then compare two bonds.";
        public override string[] Method => new[]
        {
            "Move the two atoms together with the slider. Watch the dot on the curve and the force that wins.",
            "Answer each step about the graph. Each right step writes its line on the board.",
            "Choose “Compare two curves”, and use the bond lengths and energies to tell the two molecules apart."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance between the nuclei"), ("Dependent", "The potential energy of the two atoms"), ("Controlled", "The two kinds of atom") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is reading graphs only." };
        public override string Model => "Each curve is a Morse curve through the molecule's real bond length and bond energy from data tables. Its width is an example. The energy is zero when the atoms are too far apart to attract or repel each other.";
        public override string[] DataSheet => new[] { "Bond energy: the energy needed to break one mole of a bond and separate the atoms completely", "Bond length: the average distance between the nuclei of two bonded atoms", "The shorter the bond, the stronger it is" };

        public Problem Now => now; public int Done => done; public bool Solved => done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.35, 0.27);
            grid = Scene.Shape("E2E8F0", 1, true); axes = Scene.Shape("334155", 1, true); curveP = Scene.Shape("2563EB", 1, true); curveQ = Scene.Shape("DC2626", 1, true);
            drop = Scene.Shape("94A3B8", 1, true); foreach (var s in new[] { grid, axes, curveP, curveQ, drop }) s.At = board.At(0, 0, 0) + new V3(0, 0, -0.03);
            dot = board.Mark("F59E0B", 0.13, 0, 0);
            eAxis = board.Words("Eₚ (kJ·mol⁻¹)", X0 + 0.2, YTop + 0.45, 0.24, "334155"); rAxis = board.Words("distance between the nuclei (pm)", (X0 + X1) / 2, YLow - 0.47, 0.24, "334155");
            for (int i = 0; i < points.Length; i++) points[i] = board.Words("ABXC"[i].ToString(), 0, 0, 0.3, "7C2D12");
            pName = board.Words("", 0, 0, 0.26, "2563EB"); qName = board.Words("", 0, 0, 0.26, "DC2626");
            atomA = Scene.Shape("64748B", 1, true); atomB = Scene.Shape("16A34A", 1, true); nameA = board.Words("", 0, 0, 0.24, "FFFFFF"); nameB = board.Words("", 0, 0, 0.24, "FFFFFF");
            force = board.Words("", 3.7, 1.25, 0.26, "6D28D9");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 3.7, 0.65 - 0.46 * i, 0.25, "0F172A");
            result = board.Words("", 3.7, -2.35, 0.3, "047857");
            kind = Choice("kind", "Kind of problem", Kinds, New);
            gap = Slider("gap", "Distance between the nuclei", 20, 400, 1, 400, "pm");
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}");
            Read("Potential energy", () => $"{Num(Energy(now.M, gap.Value), 0)} kJ·mol⁻¹");
            Table.Columns = new[] { new Column("Kind"), new Column("Molecules"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        public void New()
        {
            done = 0; wrong = 0; now = Make(kind.Index); pick.Options = now.Steps[0].Options; pick.Index = 0;
            gap.Min = Math.Round(Zero(now.M) * 0.9); gap.Max = now.Rmax; gap.Value = now.Rmax;
            Draw(); Message = now.Story + " " + now.Steps[0].Ask;
        }

        void Add(Problem p, string ask, string line, string right, params (string text, string help)[] slips)
        {
            var all = new List<(string text, string help)> { (right, "") };
            foreach (var x in slips) if (all.Count < 4 && all.All(a => a.text != x.text)) all.Add(x);
            var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
            p.Steps.Add(new Move { Ask = ask, Line = line, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
        }
        /// <summary>A step whose options keep their order, such as the letters on the graph or the two curves.</summary>
        void AddFixed(Problem p, string ask, string line, string[] options, int right, string[] help) =>
            p.Steps.Add(new Move { Ask = ask, Line = line, Options = options, Right = right, Help = help });

        static string Kj(double e) => $"{Num(e, 0)} kJ·mol⁻¹";

        Problem Make(int k)
        {
            var p = new Problem { Kind = k };
            if (k == 0)
            {
                var m = p.M = Molecules[Random.Next(Molecules.Length)];
                Scale(p, m.Energy, m.Length);
                string atoms = m.A == m.B ? $"two {m.A} atoms" : $"an {m.A} atom and a{("FIO".Contains(m.B[0]) ? "n" : "")} {m.B} atom";
                if (m.A == "H" && m.B != "H") atoms = $"an H atom and {(m.B == "Cl" ? "a" : "an")} {m.B} atom";
                p.Story = $"The graph shows the potential energy of {atoms} as they come together to form {m.Name}.";
                string[] letters = { "A", "B", "X", "C" };
                AddFixed(p, "At which point is the molecule most stable?", "X: lowest energy, the most stable", letters, 2, new[]
                {
                    "At A the nuclei are pushed together and the energy is high: the molecule is least stable there.",
                    "At B the energy is zero, but it falls further as the atoms come closer.",
                    "",
                    "At C the atoms are far apart and don't yet attract each other."
                });
                double zero = Zero(m);
                Add(p, "What is the bond length?", $"Bond length = {Num(m.Length, 0)} pm (at X)", $"{Num(m.Length, 0)} pm",
                    ($"{Num(zero, 0)} pm", "That is where the energy is zero. Read the distance at the lowest point, X."),
                    ($"{Num(m.Length / 2, 0)} pm", "The bond length is the whole distance between the two nuclei at X."),
                    ($"{Num(p.Rmax, 0)} pm", "At C the atoms are far apart. Read the distance at X."));
                Add(p, "What is the bond energy?", $"Bond energy = {Kj(m.Energy)} (depth of X)", Kj(m.Energy),
                    ($"−{Kj(m.Energy)}", "−" + Kj(m.Energy) + " is the potential energy at X. The bond energy is the energy needed to BREAK the bond, so it is positive."),
                    (Kj(p.Etop * 0.6), "That is the energy at A. The bond energy is how deep X is below zero."),
                    ("0 kJ·mol⁻¹", "Zero is the energy of the separate atoms. The bond energy is how deep X is below zero."));
                Add(p, "Why does the potential energy decrease from C to X?", "C to X: attraction is greater than repulsion",
                    "Each nucleus attracts the other atom's electrons more strongly than the atoms repel",
                    ("The nuclei repel each other more strongly", "Repulsion would raise the energy. From C to X the energy falls, so attraction wins."),
                    ("The atoms lose electrons to each other", "In a covalent bond the atoms share electrons. Nothing is lost."),
                    ("Gravity pulls the atoms together", "Gravity between atoms is far too weak. The forces are electrostatic."));
                Add(p, "Why does the potential energy rise steeply from X to A?", "X to A: repulsion is greater than attraction",
                    "The repulsion between the nuclei becomes greater than the attraction",
                    ("The attraction becomes greater", "Greater attraction would lower the energy further. The curve rises, so repulsion wins."),
                    ("The bond breaks", "At A the atoms are closer than in the bond, not further apart."),
                    ("The electrons move further apart", "The nuclei are pushed very close together, and they repel strongly."));
                Add(p, "Why is the potential energy zero at C?", "C: the atoms are too far apart to interact",
                    "The atoms are too far apart to attract or repel each other",
                    ("The bond is strongest there", "The bond is strongest at X, at the lowest energy."),
                    ("The atoms have no electrons there", "The atoms keep their electrons. They are only too far apart to interact."),
                    ("The molecule is most stable there", "The molecule is most stable at X."));
            }
            else
            {
                var (a, b) = Pairs[Random.Next(Pairs.Length)]; var shortOne = Of(a); var longOne = Of(b);
                p.MisP = Random.Next(2) == 0; p.M = p.MisP ? shortOne : longOne; p.N = p.MisP ? longOne : shortOne;
                Scale(p, Math.Max(shortOne.Energy, longOne.Energy), longOne.Length);
                string asked = Random.Next(2) == 0 ? longOne.Name : shortOne.Name; bool askLong = asked == longOne.Name;
                string pName = "P", qName = "Q"; string longCurve = p.MisP ? qName : pName, shortCurve = p.MisP ? pName : qName;
                p.Story = $"Curves P and Q are for {shortOne.Name} and {longOne.Name}, in some order.";
                AddFixed(p, "Which curve shows the longer bond?", $"Longer bond: curve {longCurve} ({Num(longOne.Length, 0)} pm)", new[] { "P", "Q", "Both are the same" }, longCurve == "P" ? 0 : 1,
                    new[] { longCurve == "P" ? "" : "Compare the distances at the lowest points: the lowest point of P is nearer.", longCurve == "Q" ? "" : "Compare the distances at the lowest points: the lowest point of Q is nearer.", "Read the distance at each lowest point: they differ." });
                AddFixed(p, "Which curve shows the greater bond energy?", $"Greater bond energy: curve {shortCurve} ({Kj(shortOne.Energy)})", new[] { "P", "Q", "Both are the same" }, shortCurve == "P" ? 0 : 1,
                    new[] { shortCurve == "P" ? "" : "The bond energy is the depth of the lowest point below zero. Q goes deeper.", shortCurve == "Q" ? "" : "The bond energy is the depth of the lowest point below zero. P goes deeper.", "Compare how deep the two lowest points are: they differ." });
                string reason, slip1, slip2;
                if (longOne.Pairs != shortOne.Pairs)
                {
                    reason = $"{shortOne.Bond} has more shared pairs, which hold the nuclei closer and more strongly";
                    slip1 = $"{longOne.Name} has more electrons, so its bond is shorter"; slip2 = $"{longOne.A} atoms are much larger than {shortOne.A} atoms";
                }
                else
                {
                    string small = shortOne.B, big = longOne.B;
                    reason = $"{big} atoms are larger than {small} atoms, so the {longOne.Bond} bond is longer and weaker";
                    slip1 = $"{big} is more electronegative than {small}"; slip2 = $"{longOne.Name} has more bonds between its atoms";
                }
                string curveOfAsked = askLong ? longCurve : shortCurve;
                AddFixed(p, $"Which curve is for {asked}?", $"{asked}: curve {curveOfAsked}", new[] { "P", "Q", "The graph can't show it" }, curveOfAsked == "P" ? 0 : 1, new[]
                {
                    curveOfAsked == "P" ? "" : (askLong ? $"{asked} has the longer, weaker bond. Which curve has its lowest point further and higher?" : $"{asked} has the shorter, stronger bond. Which curve has its lowest point nearer and deeper?"),
                    curveOfAsked == "Q" ? "" : (askLong ? $"{asked} has the longer, weaker bond. Which curve has its lowest point further and higher?" : $"{asked} has the shorter, stronger bond. Which curve has its lowest point nearer and deeper?"),
                    "The bond length and the bond energy on the graph tell the two molecules apart."
                });
                Add(p, "Why?", "Reason: " + (longOne.Pairs != shortOne.Pairs ? "more shared pairs, shorter and stronger" : "larger atoms, longer and weaker bond"), reason,
                    (slip1, longOne.Pairs != shortOne.Pairs ? "The number of shared electron pairs decides here: more pairs pull the nuclei closer." : "Size decides here: the larger the atom, the further its nucleus is from the shared pair."),
                    (slip2, longOne.Pairs != shortOne.Pairs ? $"{longOne.A} and {shortOne.A} atoms are about the same size. Count the shared pairs." : "Each molecule has one single bond."),
                    ("The longer bond has the greater bond energy", "It's the other way round: the shorter the bond, the stronger it is."));
                Add(p, "How are bond length and bond energy related?", "The shorter the bond, the greater the bond energy", "The shorter the bond, the greater the bond energy",
                    ("The longer the bond, the greater the bond energy", "Read the graph: the curve with the nearer lowest point goes deeper."),
                    ("Bond length doesn't affect bond energy", "Read the graph: the nearer lowest point is also the deeper one."));
            }
            return p;
        }

        /// <summary>The axes: distances up to about twice the longest bond, energies down past the deepest bond.</summary>
        static void Scale(Problem p, double deepest, double longest)
        {
            p.Rmax = Math.Max(150, 50 * Math.Ceiling(longest * 2.0 / 50)); p.Elow = -100 * Math.Ceiling(deepest * 1.12 / 100); p.Etop = -0.5 * p.Elow;
        }

        V3 Point(double r, double e) => board.At(X0 + (X1 - X0) * r / now.Rmax, YLow + (YTop - YLow) * (e - now.Elow) / (now.Etop - now.Elow), 0) - board.At(0, 0, 0);
        (double x, double y) Flat(double r, double e) { var v = Point(r, e); return (v.X, v.Y); }

        List<(V3, V3)> Curve(Molecule m, bool dashed)
        {
            var list = new List<(V3, V3)>(); double r0 = Zero(m); while (Energy(m, r0) < now.Etop) r0 -= 0.5; r0 += 0.5;
            int n = 140; V3 last = Point(r0, Energy(m, r0));
            for (int i = 1; i <= n; i++) { double r = r0 + (now.Rmax - r0) * Math.Pow((double)i / n, 1.4); var pt = Point(r, Energy(m, r)); if (!dashed || i % 4 < 2) list.Add((last, pt)); last = pt; }
            return list;
        }

        void Draw()
        {
            var face = new V3(0, 0, 1); var p = now;
            axes.Strips(new[] { (Point(0, p.Etop), Point(0, p.Elow)), (Point(0, 0), Point(p.Rmax, 0)) }, 0.05, face);
            var g = new List<(V3, V3)>();
            for (double r = 50; r <= p.Rmax + 1e-9; r += 50) g.Add((Point(r, p.Etop), Point(r, p.Elow)));
            double eStep = p.Elow < -600 ? 200 : 100;
            for (double e = eStep; e <= p.Etop + 1e-9; e += eStep) g.Add((Point(0, e), Point(p.Rmax, e)));
            for (double e = -eStep; e >= p.Elow - 1e-9; e -= eStep) g.Add((Point(0, e), Point(p.Rmax, e)));
            grid.Strips(g, 0.025, face);
            foreach (var t in ticks) t.Visible = false;
            int used = 0;
            Sign Tick(string text, double x, double y, string colour = "475569")
            {
                if (used == ticks.Count) ticks.Add(board.Words("", 0, 0, 0.2));
                var s = ticks[used++]; s.Text = text; s.Colour = colour; s.At = board.At(x, y, 0.05); s.Visible = true; return s;
            }
            for (double r = 50; r <= p.Rmax + 1e-9; r += 50) Tick(Num(r, 0), Flat(r, 0).x, YLow - 0.2);
            for (double e = eStep; e <= p.Etop + 1e-9; e += eStep) Tick(Num(e, 0), X0 - 0.4, Flat(0, e).y);
            Tick("0", X0 - 0.4, Flat(0, 0).y);
            for (double e = -eStep; e >= p.Elow - 1e-9; e -= eStep) Tick(Num(e, 0), X0 - 0.45, Flat(0, e).y);
            curveP.Strips(Curve(p.M, false), 0.07, face);
            curveQ.Visible = p.Kind == 1; if (p.Kind == 1) curveQ.Strips(Curve(p.N, true), 0.07, face);
            // the letters of the one-curve graph
            double rA = Zero(p.M); while (Energy(p.M, rA) < 0.6 * p.Etop) rA -= 0.5;
            var spots = new[] { (rA, 0.6 * p.Etop), (Zero(p.M), 0.0), (p.M.Length, -p.M.Energy), (p.Rmax * 0.93, Energy(p.M, p.Rmax * 0.93)) };
            // B and X carry their values, as the papers print them, so that the learner chooses which one is asked
            string[] names = { "A", $"B ({Num(Zero(p.M), 0)} pm; 0)", $"X ({Num(p.M.Length, 0)} pm; −{Num(p.M.Energy, 0)} kJ·mol⁻¹)", "C" };
            double[] dx = { 0.3, -0.95, 0.2, 0 }, dy = { 0, 0.25, -0.32, 0.3 };
            for (int i = 0; i < 4; i++)
            {
                var (x, y) = Flat(spots[i].Item1, spots[i].Item2); points[i].Text = names[i]; points[i].Size = i == 1 || i == 2 ? 0.22 : 0.3;
                points[i].At = board.At(x + dx[i], y + dy[i], 0.05); points[i].Visible = p.Kind == 0;
            }
            // the curve names beside their lowest points
            var (px, py) = Flat(p.M.Length, -p.M.Energy); pName.At = board.At(px + 0.45, py - 0.05, 0.05); pName.Text = p.Kind == 1 ? "P" : "";
            if (p.Kind == 1) { var (qx, qy) = Flat(p.N.Length, -p.N.Energy); qName.At = board.At(qx + 0.45, qy - 0.05, 0.05); qName.Text = "Q"; } else qName.Text = "";
        }

        public string Help(int choice) => Solved ? "" : choice == now.Steps[done].Right ? "" : now.Steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; Message = "Solved. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[now.Kind], now.Kind == 0 ? now.M.Name : $"{now.M.Name} (P), {now.N.Name} (Q)", wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line + ". " + now.Steps[done].Ask;
        }

        /// <summary>Which force wins at a distance: attraction beyond the bond length, repulsion nearer.</summary>
        public static string Wins(Molecule m, double r) =>
            r > m.Length * 2.6 ? "Too far apart: no force" : Math.Abs(r - m.Length) < 0.04 * m.Length ? "Forces balance: the bond length" :
            r > m.Length ? "Attraction is greater" : "Repulsion is greater";

        void Disc(Shape s, V3 at, double r) { var pts = new List<V3> { V3.Zero }; var tri = new List<int>(); for (int i = 0; i < 28; i++) { double a = -2 * Math.PI * i / 28; pts.Add(new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0)); tri.AddRange(new[] { 0, 1 + i, 1 + (i + 1) % 28 }); } s.Set(pts, tri); s.At = at; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            story.Text = phone ? "" : now.Story;
            var m = now.M; double r = gap.Value;
            var (x, y) = Flat(Math.Min(r, now.Rmax), Math.Min(Energy(m, r), now.Etop)); dot.At = board.At(x, y, 0.07);
            // the two atoms, to scale with the bond: the bond length is 1,6 board units
            double scale = 1.6 / m.Length, half = Math.Min(r * scale, 4.6) / 2;
            Disc(atomA, board.At(3.7 - half, 1.95, 0.06), m.RA); Disc(atomB, board.At(3.7 + half, 1.95, 0.06), m.RB);
            atomB.Colour = m.A == m.B ? "64748B" : "16A34A";
            nameA.Text = m.A; nameB.Text = m.B; nameA.At = board.At(3.7 - half, 1.95, 0.08); nameB.At = board.At(3.7 + half, 1.95, 0.08);
            force.Text = Wins(m, r);
            var lines = now.Steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
            result.Text = Solved ? (now.Kind == 0 ? $"{m.Name}: {Num(m.Length, 0)} pm, {Kj(m.Energy)}" : "The shorter bond is the stronger bond") : "";
            // the drop lines from the lowest point once the length and energy are read
            var face = new V3(0, 0, 1); var drops = new List<(V3, V3)>();
            if (now.Kind == 0 && done >= 2) for (double t = 0; t < 0.999; t += 0.08) { var a = Point(m.Length, -m.Energy * (1 - t)); var b = Point(m.Length, -m.Energy * (1 - Math.Min(1, t + 0.04))); drops.Add((a, b)); }
            if (now.Kind == 0 && done >= 3) for (double t = 0; t < 0.999; t += 0.04) { var a = Point(m.Length * t, -m.Energy); var b = Point(m.Length * Math.Min(1, t + 0.02), -m.Energy); drops.Add((a, b)); }
            drop.Visible = drops.Count > 0; if (drops.Count > 0) drop.Strips(drops, 0.035, face);
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Define bond energy", Marks = 2, Ask = "Which statement defines bond energy?",
                Options = new[] { "The energy needed to break one mole of a bond and separate the atoms completely", "The energy released when one bond breaks", "The potential energy of the atoms at the bond length", "The energy of the electrons shared in a bond" },
                Why = "Bond energy is the energy needed to break one mole of its bonds and separate the atoms completely, so it is positive.",
                Slips = { new Slip { Option = 1, Code = "break-releases", Help = "Breaking a bond takes in energy." }, new Slip { Option = 2, Code = "minimum-for-bond-energy", Help = "That energy is negative: it is below zero by the bond energy." } }
            });
            Questions.Add(new Question
            {
                Concept = "Define bond length", Marks = 2, Ask = "Which statement defines bond length?",
                Options = new[] { "The average distance between the nuclei of two bonded atoms", "The distance between the outer electrons of two bonded atoms", "The sum of the diameters of the two atoms", "The distance where the potential energy is zero" },
                Why = "Bond length is measured from nucleus to nucleus, at the lowest point of the potential energy graph.",
                Slips = { new Slip { Option = 3, Code = "zero-for-minimum", Help = "Read the distance at the lowest point, not where the energy is zero." }, new Slip { Option = 1, Code = "electrons", Help = "Measure from nucleus to nucleus." } }
            });
            Questions.Add(new Question
            {
                Concept = "Bond energy and atomic size", Marks = 2, Ask = "Which bond has the greatest bond energy?",
                Options = new[] { "H–F", "H–Cl", "H–Br", "H–I" },
                Why = "F is the smallest of these atoms, so H–F is the shortest bond and the strongest: 567 kJ·mol⁻¹.",
                Slips = { new Slip { Option = 3, Code = "bigger-stronger", Help = "Larger atoms give longer, weaker bonds." } }
            });
            double mol = new[] { 0.5, 1.5, 2, 2.5, 3 }[Random.Next(5)];
            Questions.Add(new Question
            {
                Concept = "Energy to break bonds", Marks = 2, Unit = "kJ", Within = 0.01,
                Ask = $"The bond energy of H–H is 436 kJ·mol⁻¹. How much energy is needed to break the bonds in {Num(mol, 1)} mol of H₂?",
                Answer = () => mol * 436,
                Working = () => new[] { $"E = n × bond energy = {Num(mol, 1)} × 436 = {Num(mol * 436, 0)} kJ" },
                Why = "Each mole of H₂ has one mole of H–H bonds.",
                Slips = { new Slip { Value = () => mol * 436 * 2, Code = "two-atoms", Help = "One H₂ molecule has one bond, not two." }, new Slip { Value = () => 436 / mol, Code = "divided", Help = "More moles need more energy: multiply." } }
            });
        }
    }
}
