using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Three chain isomers that boil at different temperatures. Vapour pressures come from the Antoine equation.</summary>
    public class OrganicBranch : OrganicProblem
    {
        /// <summary>The constants of the Antoine equation for pressure in mmHg and temperature in °C. The boiling points and the vapour pressures at 25 °C were checked against published tables.</summary>
        public static readonly Dictionary<string, (double a, double b, double c)> Antoine = new Dictionary<string, (double, double, double)>
        {
            ["pentane"] = (6.87632, 1075.78, 233.205), ["2-methylbutane"] = (6.83315, 1040.73, 235.445), ["2,2-dimethylpropane"] = (6.60427, 883.42, 227.782),
            ["hexane"] = (6.87024, 1168.72, 224.21), ["2-methylpentane"] = (6.8391, 1135.41, 226.572), ["2,2-dimethylbutane"] = (6.75483, 1081.176, 229.343)
        };
        /// <summary>Vapour pressure in kPa.</summary>
        public static double Pressure(string name, double t) { var (a, b, c) = Antoine[name]; return Math.Pow(10, a - b / (c + t)) * 0.133322; }
        public static double Boils(string name, double kPa) { var (a, b, c) = Antoine[name]; return b / (a - Math.Log10(kPa / 0.133322)) - c; }

        const double Sea = 101.3, High = 83, Most = 200; static readonly string[] colours = { "2563EB", "DC2626", "15803D" }, curves = { "X", "Y", "Z" };
        static readonly double[] xs = { -3.35, 0, 3.35 };
        string[] names; int[] order; double low, high, warm; bool five;      // order[i] is the compound of curve i
        LabSlider temperature; LabChoice air, lid; OrganicPair[] pairs; Shape[] lids; Sign[] states; Question curve;

        public override string Id => "exam-organic-branch";
        public override string Title => "Same formula, different boiling points";
        public override string Aim => "Compare three isomers. Use forces between molecules to explain their vapour pressures and boiling points.";
        double Air => air.Index == 0 ? Sea : High;
        public override string[] Problem => new[]
        {
            $"The boiling points of three compounds are compared. A is {names[0]}, B is {names[1]} and C is {names[2]}. They all have the molecular formula {M(0).Formula}.",
            "The graph shows how the vapour pressure of each compound changes with temperature. The curves are called X, Y and Z, but NOT in the same order as the compounds.",
            "The scene shows some of each liquid in a flask, and two of its molecules beside each other. The orange lines show places where the molecules almost touch."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 3", "NSC May/June 2024 P2, question 3", "NSC May/June 2023 P2, question 3", "NSC November 2022 P2, question 3", "NSC November 2021 P2, question 3", "NSC May/June 2021 P2, question 3" };
        public override string Model => "The curves come from measured data. In a real liquid each molecule has many neighbours and keeps moving, so the two molecules show only one way in which they can lie. The dots are vapour: more dots mean a higher vapour pressure.";
        public override string[] DataSheet => new[] { "Air pressure at sea level: 101,3 kPa. On the Highveld: about 83 kPa." };
        OrganicStructure M(int i) => OrganicNames.Get(names[i]);

        protected override void Build()
        {
            five = Random.Next(2) == 0; names = five ? new[] { "pentane", "2-methylbutane", "2,2-dimethylpropane" } : new[] { "hexane", "2-methylpentane", "2,2-dimethylbutane" };
            order = Enumerable.Range(0, 3).OrderBy(_ => Random.Next()).ToArray(); if (order[0] == 0 && order[1] == 1) order = new[] { 2, 0, 1 };
            low = five ? 0 : 20; high = five ? 50 : 90; warm = five ? 20 : 55;
            Scene.Room = ""; Scene.Look(0, 3.8, 0, 15.6, 0, 4); OrganicArt.Card(Scene, 0, 3.2, 0, 10.2, 2.0);
            pairs = new OrganicPair[3]; lids = new Shape[3]; states = new Sign[3];
            for (int i = 0; i < 3; i++)
            {
                pairs[i] = new OrganicPair(Scene, 0.42, 24).Chains(M(i)); new OrganicPage(Scene) { Colours = true }.Show(M(i), new V3(xs[i], 3.2, -0.02), 3.1, 1.85, 0.6);
                var glass = Scene.Shape("BFDBFE", 0.3); glass.Spin(new[] { (0.0, 0.0), (1.3, 0.0), (1.3, 1.65) }); glass.At = new V3(xs[i], 0.05, 0);
                var liquid = Scene.Shape("7DD3FC", 0.75); liquid.Spin(new[] { (0.0, 0.0), (1.24, 0.0), (1.24, 0.5), (0.0, 0.5) }); liquid.At = new V3(xs[i], 0.08, 0);
                lids[i] = Scene.Shape("64748B"); lids[i].Spin(new[] { (0.0, 0.0), (1.36, 0.0), (1.36, 0.13), (0.0, 0.13) }); lids[i].At = new V3(xs[i], 1.7, 0);
                Scene.Label($"{"ABC"[i]}: {names[i]}", xs[i], 4.45, -0.3, 0.27); states[i] = Scene.Label("", xs[i], -0.25, -1.3, 0.27, "334155");
            }
            temperature = Slider("temperature", "Temperature", low, high, 1, low, "°C");
            lid = Choice("lid", "Flasks", new[] { "Closed", "Open" }, () => Message = lid.Index == 0 ? "The vapour can't leave. Each vapour is in equilibrium with its liquid." : "The air presses on the liquids. A liquid boils when its vapour pressure is as large as the air pressure.");
            air = Choice("air", "Place", new[] { "Sea level", "Highveld" }, () => Message = air.Index == 0 ? "The air pressure is 101,3 kPa." : "High above the sea, the air pressure is lower: about 83 kPa."); air.Visible = () => lid.Index == 1;
            Ask(); Message = "Warm the liquids slowly. In which flask does the most vapour form?";
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Vapour pressure against temperature", X = "Temperature (°C)", Y = "Vapour pressure (kPa)", MinX = low, MaxX = high, MinY = 0, MaxY = Most };
            for (int i = 0; i < 3; i++) { var s = new Series { Name = curves[i], Colour = colours[i], Line = true }; for (double t = low; t <= high + 1e-9; t += 1) { double p = Pressure(names[order[i]], t); if (p <= Most) s.Points.Add((t, p)); } g.Series.Add(s); }
            g.Series.Add(new Series { Name = "Air pressure", Colour = "64748B", Line = true, Points = { (low, Air), (high, Air) } });
            var now = new Series { Name = "Now", Colour = "111827" }; for (int i = 0; i < 3; i++) { double p = Pressure(names[order[i]], temperature.Value); if (p <= Most) now.Points.Add((temperature.Value, p)); } g.Series.Add(now);
            return g;
        }

        protected override void Pose(double dt)
        {
            clock += dt; Scene.Dots.Clear(); double t = temperature.Value;
            for (int i = 0; i < 3; i++)
            {
                double p = Pressure(names[i], t); bool open = lid.Index == 1, boils = open && p >= Air; lids[i].Visible = !open;
                double size = Math.Min(3.1 / (pairs[i].Width * 0.42), 2.85 / (pairs[i].Height * 0.42)); pairs[i].Put(new V3(xs[i], 6.2, 0), Rock(20, -8), size, 0, 0.05 + 0.1 * (t - low) / (high - low), clock);
                int n = (int)Math.Round(p / 4); if (open) n = Math.Min(n, 12);
                OrganicGas.Fill(Scene.Dots, new V3(xs[i] - 0.85, 0.7, -0.8), new V3(xs[i] + 0.85, open ? 2.0 : 1.55, 0.8), n, clock, 0.06, "0369A1", 1, 40 * i);
                if (boils) for (int k = 0; k < 26; k++) { double a = k * 0.618 % 1, up = (clock * 0.9 + k * 0.377) % 1; Scene.Dots.Add(new Dot { At = new V3(xs[i] + 1.05 * Math.Cos(k * 2.4) * Math.Sqrt(a), 0.12 + 0.44 * up, 1.05 * Math.Sin(k * 2.4) * Math.Sqrt(a)), Size = 0.05 + 0.06 * up, Colour = "FFFFFF", Alpha = 0.95, Bright = true }); }
                states[i].Text = boils ? "It boils" : open ? "Liquid" : "Liquid and vapour"; states[i].Colour = boils ? "B91C1C" : "334155";
            }
        }

        Action At(double t, int open, string say, int place = 0) => () => { temperature.Value = t; lid.Index = open; air.Index = place; Message = say; };

        void Ask()
        {
            string a = names[0], b = names[1], c = names[2];
            Pick("1.1", "Define boiling point", 2, "Define the term boiling point.", "In an open flask, bubbles of vapour can form inside the liquid once the vapour pushes as hard as the air.",
                "The temperature at which the vapour pressure of a substance equals the atmospheric pressure", ("The temperature at which a solid and its liquid are in equilibrium", "melting-for-boiling", "That is the melting point."), ("The pressure of a vapour in equilibrium with its liquid in a closed system", "vapour-pressure-instead", "That is the vapour pressure. A boiling point is a temperature."), ("The temperature at which a liquid starts to evaporate", "evaporation-for-boiling", "A liquid evaporates at any temperature."));
            Pick("1.2", "Type of structural isomer", 1, "What type of structural isomers are A, B and C?", "They have the same molecular formula, but their chains are different: unbranched or branched.", "Chain isomers", ("Positional isomers", "positional-for-chain", "No functional group or side group only moves. The length of the longest chain changes."), ("Functional isomers", "functional-for-chain", "All three are alkanes."), ("They are not isomers", "not-isomers", "Count the atoms."));
            curve = InOrder("1.3", "Match a curve to a compound", 2, "Which curve represents compound C?", $"C has the weakest forces between its molecules, so it evaporates most easily and has the highest vapour pressure at each temperature. That is curve {curves[Array.IndexOf(order, 2)]}.", curves, Array.IndexOf(order, 2),
                (Array.IndexOf(order, 0), "vapour-pressure-reversed", "That curve has the lowest vapour pressures. Do weak forces give more vapour, or less?"), (Array.IndexOf(order, 1), "middle-curve", "C has more branches than both other compounds."));
            curve.Show = At(warm, 0, "Compare the vapour in the three flasks at the same temperature. Then compare the curves at that temperature."); curve.Prove = At(warm, 0, $"Flask C holds the most vapour. At {Num(warm)} °C, curve {curves[Array.IndexOf(order, 2)]} is the highest.");
            var why = Pick("1.4", "Explain the effect of branches", 3, $"Explain why {a} has a higher boiling point than {c}.", "A complete answer has three parts: the structure, the strength of the forces between the molecules, and the energy.",
                "A has no branches, so it has a larger surface area. The London forces between its molecules are stronger, and more energy is needed to overcome them.",
                ("A has no branches, so its covalent bonds are stronger. More energy is needed to break these bonds.", "covalent-bonds-break", "Do bonds inside a molecule break when a liquid boils?"),
                ("A has a larger molar mass. The London forces between its molecules are stronger, and more energy is needed to overcome them.", "mass-of-isomers", "Isomers have the same molar mass."),
                ("C has more branches, so it has a larger surface area. The London forces between its molecules are weaker, and less energy is needed to overcome them.", "surface-area-reversed", "Which molecules touch at more places: long ones or round ones?"));
            why.Show = At(low, 0, "Count the orange lines in each pair. At how many places do the molecules almost touch?"); why.Prove = At(low, 0, $"{pairs[0].Lines.Count} lines for A, but only {pairs[2].Lines.Count} for C. The unbranched molecules touch at more places.");
            int y = Array.IndexOf(order, 1); double boil = Boils(b, Sea);
            var read = new Question
            {
                Number = "1.5", Concept = "Read a boiling point", Marks = 2, Ask = $"Use the graph. What is the boiling point of the compound with curve {curves[y]} at sea level, where the air pressure is 101,3 kPa?", Unit = "°C", Answer = () => boil, WithinAmount = five ? 2.5 : 3,
                Working = () => new[] { "At the boiling point, vapour pressure = air pressure = 101,3 kPa", $"Go across from 101,3 kPa to curve {curves[y]}, and then down to the temperature axis: about {Num(boil, 0)} °C" }, Why = "The boiling point is the temperature where the curve crosses the line of the air pressure.",
                Show = At(low, 0, "The grey line on the graph shows the air pressure at sea level. Find the place where the curve crosses it."), Prove = At(Math.Ceiling(boil), 1, $"At {Num(Math.Ceiling(boil))} °C, compound B has just started to boil.")
            };
            read.Slips.Add(new Slip { Value = () => Boils(a, Sea), Code = "wrong-curve", Help = "That is where another curve crosses the line. Check the colour of the curve." }); read.Slips.Add(new Slip { Value = () => Boils(c, Sea), Code = "wrong-curve", Help = "That is where another curve crosses the line. Check the colour of the curve." }); Questions.Add(read);
            var phase = InOrder("1.6", "Phase at a temperature", 1, $"Which compound is a gas at {Num(warm)} °C at sea level?", $"Only C has a boiling point below {Num(warm)} °C, so its vapour pressure is already above 101,3 kPa.", new[] { "Compound A", "Compound B", "Compound C", "None of them" }, 2);
            phase.Show = At(low, 0, $"Look at {Num(warm)} °C on the graph. Which curves are above the line of the air pressure, and which are below it?"); phase.Prove = At(warm, 1, $"At {Num(warm)} °C only C boils. If it stays at this temperature, it all becomes gas.");
            var highveld = Pick("1.7", "Air pressure and boiling point", 2, "The experiment is done again on the Highveld, where the air pressure is lower. How do the boiling points change? Give a reason.", "The liquid doesn't change, but its vapour now needs less pressure to push the air away.",
                "They decrease: the vapour pressure equals the lower air pressure at a lower temperature", ("They increase: more energy is needed when the air is thin", "air-pressure-reversed", "At the boiling point, the vapour pressure equals the air pressure. Is a smaller vapour pressure reached earlier or later?"), ("They stay the same: the forces between the molecules do not change", "air-pressure-ignored", "The forces stay the same, but boiling also depends on the air."), ("They decrease: the forces between the molecules become weaker", "forces-change-with-air", "Does the air pressure change the molecules?"));
            highveld.Show = At(Math.Floor(Boils(a, Sea)) - 1, 1, "Look at compound A. Then choose Highveld, and watch the grey line on the graph."); highveld.Prove = At(Math.Floor(Boils(a, Sea)) - 1, 1, "Compound A boils on the Highveld at a temperature that is too low at sea level.", 1);
        }
    }
}
