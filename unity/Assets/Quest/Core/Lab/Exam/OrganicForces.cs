using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Boiling points of three homologous series, with the forces between two molecules of the chosen compound.</summary>
    public class OrganicForces : OrganicProblem
    {
        public static readonly string[][] Compounds =
        {
            new[] { "methanal", "ethanal", "propanal", "butanal", "pentanal" }, new[] { "methanol", "ethanol", "propan-1-ol", "butan-1-ol", "pentan-1-ol" },
            new[] { "methanoic acid", "ethanoic acid", "propanoic acid", "butanoic acid", "pentanoic acid" }
        };
        /// <summary>Boiling points in °C at 101,3 kPa. Checked against the CRC Handbook and the NIST WebBook (tables in the Python package "chemicals").</summary>
        public static readonly double[][] Boiling = { new double[] { -19, 21, 49, 75, 103 }, new double[] { 65, 78, 97, 118, 138 }, new double[] { 101, 118, 141, 164, 186 } };
        static readonly string[] curves = { "P", "Q", "R" }, colours = { "2563EB", "DC2626", "15803D" };

        int[] order; int asked, compared; double apart; bool pulled; (int, int, int) shown = (-1, 0, 0); OrganicPair pair; OrganicPage page; Sign name;
        LabChoice series, look; LabSlider carbons; Question first, match, find;

        public override string Id => "exam-organic-forces";
        public override string Title => "Chains, groups and boiling points";
        public override string Aim => "Use the forces between molecules to explain the boiling points of aldehydes, alcohols and carboxylic acids.";
        public override string[] Problem => new[]
        {
            "The boiling points of unbranched compounds from three homologous series are compared: aldehydes, primary alcohols and carboxylic acids. Each compound has 1 to 5 carbon atoms.",
            "The graph shows the results as curves P, Q and R. It does not say which curve belongs to which series.",
            "The scene shows two molecules of the compound that you choose. Dashed lines show the forces between them. Look at the functional groups, and then at the chains."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 3", "NSC May/June 2025 P2, question 3", "NSC November 2023 P2, question 3", "NSC May/June 2022 P2, question 3", "NSC November 2020 P2, question 3" };
        public override string Model => "The two molecules lie at real distances from each other. In a real liquid each molecule has many neighbours and keeps moving, so chains and functional groups attract at the same time.";
        public override string[] DataSheet => new[] { "Blue lines: hydrogen bonds. Violet lines: dipole-dipole forces. Orange lines: London forces, where H atoms of two chains almost touch." };
        int N => (int)Math.Round(carbons.Value);
        string Chosen => Compounds[series.Index][N - 1];
        string Curve(int kind) => curves[Array.IndexOf(order, kind)];

        protected override void Build()
        {
            order = Enumerable.Range(0, 3).OrderBy(_ => Random.Next()).ToArray(); asked = 2 + Random.Next(3); compared = 2 + Random.Next(3);
            Scene.Room = ""; Scene.Look(0, 3.8, 0, 15.6, 0, 4); OrganicArt.Card(Scene, 0, 1.75, 0, 10, 2.1);
            pair = new OrganicPair(Scene, 0.62, 24); page = new OrganicPage(Scene); name = Scene.Label("", 0, 3.0, -0.3, 0.32);
            var key = new[] { (OrganicPair.Hydrogen, "Hydrogen bond"), (OrganicPair.Dipole, "Dipole-dipole"), (OrganicPair.London, "London force") };
            for (int i = 0; i < 3; i++) { double x = -3.4 + 3.4 * i; new OrganicForce(Scene, key[i].Item1, 0.05).Show(new V3(x - 1.45, 0.22, 0), new V3(x - 0.75, 0.22, 0)); Scene.Label(key[i].Item2, x + 0.45, 0.22, -0.1, 0.3, key[i].Item1); }
            series = Choice("series", "Series", new[] { "Aldehydes", "Alcohols", "Acids" }, Change); carbons = Slider("carbons", "Carbon atoms", 1, 5, 1, 1, "", Change); look = Choice("look", "Look at", new[] { "Functional groups", "Chains" }, Change);
            var pull = Button("pull", "", () => { pulled = !pulled; Message = !pulled ? "The molecules are together again, as in the liquid." : first.Closed ? "The forces between the molecules are overcome. The bonds inside each molecule are still there." : "This happens when the liquid boils. Which lines are gone, and which are still there?"; }, true); pull.Text = () => pulled ? "Put the molecules together" : "Pull the molecules apart";
            Ask(); ReadAfter(match, "Boiling point", () => Num(Boiling[series.Index][N - 1]) + " °C"); Message = "Choose a series and a number of carbon atoms. Then compare the lines between the molecules.";
        }
        void Change() { pulled = false; Message = look.Index == 0 ? "The functional groups lie beside each other." : "The chains lie beside each other. Each orange line is a place where they almost touch."; }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Boiling point against number of carbon atoms", X = "Number of carbon atoms", Y = "Boiling point (°C)", MinX = 0, MaxX = 6, MinY = -50, MaxY = 200 };
            for (int i = 0; i < 3; i++)
            {
                var points = Boiling[order[i]].Select((t, k) => (k + 1.0, t)).ToList(); bool known = match.Closed; string text = curves[i] + (known ? ": " + new[] { "aldehydes", "alcohols", "acids" }[order[i]] : "");
                g.Series.Add(new Series { Name = text, Colour = colours[i], Line = true, Points = points }); g.Series.Add(new Series { Colour = colours[i], Points = points });
            }
            return g;
        }

        protected override void Pose(double dt)
        {
            clock += dt; var now = (series.Index, N, look.Index); var m = OrganicNames.Get(Chosen);
            if (now != shown) { shown = now; if (look.Index == 0) pair.Groups(m); else pair.Chains(m); apart = 0; page.Show(m, new V3(0, 1.75, -0.02), 9.4, 1.9, 0.72, look.Index == 0 ? m.Group : new int[0]); name.Text = m.Name + ", " + m.Condensed; }
            apart = Ease(apart, pulled ? 4 : 0, 2, dt); if (pulled && apart > 3.95) apart = 4;
            double size = Math.Min(1, Math.Min(9.4 / ((pair.Width + 1) * 0.62), 4.1 / (pair.Height * 0.62))), room = look.Index == 0 && series.Index > 0 ? Math.Min(1, 9.6 / ((pair.Width + 5) * 0.62)) : 0.8;
            pair.Put(new V3(0, 5.5, 0), Rock(18, -8), size + (Math.Min(size, room) - size) * apart / 4, apart, 0.06, clock);
        }

        Action At(int kind, int n, int chains, string say, bool open = false) => () => { series.Index = kind; carbons.Value = n; look.Index = chains; pulled = open; Message = say; };

        void Ask()
        {
            first = Pick("1.1", "Bonds and forces when a liquid boils", 2, "Which forces are overcome when liquid propan-1-ol boils?", "Boiling separates the molecules from each other. The molecules themselves do not change.",
                "Only the intermolecular forces, between the molecules", ("Only the covalent bonds, inside the molecules", "covalent-bonds-break", "Propan-1-ol vapour still consists of whole propan-1-ol molecules."), ("Both the covalent bonds and the intermolecular forces", "covalent-bonds-break", "Propan-1-ol vapour still consists of whole propan-1-ol molecules."), ("No forces, because boiling is a physical change", "no-forces", "In a physical change the substance stays the same, but its molecules can still move apart."));
            first.Show = At(1, 3, 0, "Press the button to pull the molecules apart. What changes, and what stays the same?"); first.Prove = At(1, 3, 0, "The hydrogen bond between the molecules is gone. Every bond inside the molecules is still there.", true);
            Pick("1.2", "Controlled variable", 1, "Which variable is controlled for the points on ONE curve?", "All compounds on one curve have the same functional group. Only the number of carbon atoms changes.", "The homologous series", ("The number of carbon atoms", "independent-for-controlled", "That is the independent variable. It changes along the curve."), ("The boiling point", "dependent-for-controlled", "That is the dependent variable. It is measured."), ("The molar mass", "independent-for-controlled", "Longer chains have a larger molar mass, so it changes along the curve."));
            Pick("1.3", "Conclusion from a graph", 2, "Write a conclusion for the results of ONE homologous series.", "A conclusion says how the dependent variable changes when the independent variable changes.",
                "The boiling point increases as the number of carbon atoms increases", ("The number of carbon atoms increases as the boiling point increases", "variables-swapped", "Which variable did the learners choose, and which one did they measure?"), ("The boiling point is directly proportional to the number of carbon atoms", "increase-means-proportional", "A direct proportion is a straight line through the origin."), ("The boiling point decreases as the number of carbon atoms increases", "trend-reversed", "Follow one curve from left to right."));
            var chain = Pick("1.4", "Explain the effect of chain length", 3, "Explain the conclusion of question 1.3.", "A complete answer has three parts: the structure, the strength of the forces between the molecules, and the energy.",
                "The chains become longer, so the surface area increases. The London forces become stronger, and more energy is needed to overcome them.",
                ("The chains become longer, so there are more covalent bonds. More energy is needed to break these bonds.", "covalent-bonds-break", "Which forces are overcome when a liquid boils?"),
                ("Each molecule has more functional groups. The forces between them become stronger, and more energy is needed to overcome them.", "group-count", "How many functional groups does each molecule have?"),
                ("The chains become longer, so the surface area increases. The London forces become weaker, and more energy is needed to overcome them.", "force-strength-reversed", "Weaker forces need less energy."));
            chain.Show = At(1, 1, 1, "Make the chain longer, one carbon atom at a time. What happens to the number of orange lines?"); chain.Prove = At(1, 5, 1, "The long chains almost touch at many more places than the short ones.");
            match = InOrder("1.5", "Match a curve to a series", 1, "Which curve represents the carboxylic acids?", $"The forces between acid molecules are the strongest, so curve {Curve(2)}, with the highest boiling points, is the acids.", curves, Array.IndexOf(order, 2),
                (Array.IndexOf(order, 1), "acid-alcohol-swapped", "Compare the number of blue lines between two alcohol molecules and between two acid molecules."), (Array.IndexOf(order, 0), "boiling-point-reversed", "Strong forces give a high boiling point."));
            match.Show = At(2, 3, 0, "Compare the lines between the functional groups in the three series. Which forces are the strongest?");
            var sites = Pick("1.6", "Explain the effect of the functional group", 3, "Explain why each carboxylic acid boils at a higher temperature than the alcohol with the same number of carbon atoms.", "Name the forces and the number of sites, compare the strength of the forces, and then compare the energy.",
                "An acid molecule has two sites for hydrogen bonding, and an alcohol molecule has one. The forces between acid molecules are stronger, and more energy is needed to overcome them.",
                ("Acid molecules have hydrogen bonds between them, but alcohol molecules have only dipole-dipole forces. More energy is needed to overcome the forces between acid molecules.", "alcohol-no-hydrogen-bond", "Look at the –OH group of the alcohol. H is bonded to O."),
                ("An acid molecule has a double bond, which is stronger than a single bond. More energy is needed to break it.", "covalent-bonds-break", "Do bonds inside a molecule break when a liquid boils?"),
                ("An acid molecule has two sites for hydrogen bonding, and an alcohol molecule has one. The forces between acid molecules are weaker, so they boil at a higher temperature.", "force-strength-reversed", "Do more hydrogen bonds hold the molecules together more strongly, or less?"));
            sites.Show = At(2, 3, 0, "Count the blue lines between two acid molecules. Then choose the alcohols."); sites.Prove = At(2, 3, 0, "Two acid molecules hold each other at two places at the same time.");
            string al = Compounds[0][compared - 1], ol = Compounds[1][compared - 1];
            var vapour = Pick("1.7", "Compare vapour pressures", 2, $"Which compound has the higher vapour pressure at the same temperature: {al} or {ol}? Give a reason.", $"Weak forces let more molecules leave the liquid. {Up(al)} has dipole-dipole forces between its functional groups, and {ol} has the stronger hydrogen bonds.",
                $"{Up(al)}: the forces between its molecules are weaker", ($"{Up(ol)}: the forces between its molecules are stronger", "vapour-pressure-reversed", "Do strong forces make it easier or harder for molecules to leave the liquid?"), ($"{Up(al)}: the forces between its molecules are stronger", "force-strength-reversed", "Compare the lines between the functional groups again."), ($"{Up(ol)}: it has the higher boiling point", "vapour-pressure-reversed", "A liquid with a high vapour pressure boils at a low temperature."));
            vapour.Show = At(0, compared, 0, "Look at the lines between the aldehyde molecules. Then choose the alcohols."); vapour.Prove = At(1, compared, 0, "The hydrogen bond between alcohol molecules is stronger than the dipole-dipole forces between aldehyde molecules.");
            double t = Boiling[1][asked - 1]; string right = Compounds[1][asked - 1];
            find = Pick("1.8", "Name a compound from its boiling point", 2, $"One of the ALCOHOLS boils at {Num(t)} °C. Use the graph, and write down the IUPAC name of this alcohol.", $"The alcohols are curve {Curve(1)}, in the middle. At {Num(t)} °C the curve is at {asked} carbon atoms: {right}.",
                right, (Compounds[1][asked], "graph-misread", "Go across from the boiling point to the curve, and then down to the number of carbon atoms."), (Compounds[1][asked - 2], "graph-misread", "Go across from the boiling point to the curve, and then down to the number of carbon atoms."), (Compounds[2][asked - 1], "wrong-series", "That is a carboxylic acid."));
            find.Show = () => { At(1, 1, 0, $"The alcohols are neither the highest nor the lowest curve. Find {Num(t)} °C on that curve.")(); }; find.Prove = At(1, asked, 0, $"{Up(right)} has {asked} carbon atoms and boils at {Num(t)} °C.");
        }
        static string Up(string s) => char.ToUpper(s[0]) + s.Substring(1);
    }
}
