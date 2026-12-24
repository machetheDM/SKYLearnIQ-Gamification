using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// The potential energy graph of X₂ + Y₂ ⇌ 2XY as a mountain. Colliding molecules climb as high as their energy lets
    /// them. A catalyst opens a lower pass beside the old one. The energies come from the Maxwell–Boltzmann distribution.
    /// </summary>
    public class RatesEnergyPass : ExamProblem
    {
        const double Width = 4.4, Depth = 0.95, Top = 24;           // half the depth; Top is the end of the kinetic energy axis
        const double Barrier = 14, Cool = 5, Warm = 7;              // on the screen's own energy axis: Ea, and RT at T₁ and T₂
        double reactants, products, peak, lower;                    // kJ
        double unit;                                                // height of 1 kJ in the scene
        bool exo;

        class Pair { public double X, Lane, Energy, Wait; public int Way = 1; public bool Stops; }
        readonly List<Pair> pairs = new List<Pair>(); Random chance; double due, open;
        LabChoice catalyst, heat, amount; Shape back, front, skirt, edge, high, guides, first, second, area, line, oldLine; Sign lowerName, eaName, secondName, firstName, ask;
        RatesEquilibriumBoard board; string drawn = "";
        Question hotter, more;

        public override string Id => "exam-rates-energy-pass";
        public override string Title => "Over the energy mountain";
        public override string Topic => "Reaction rate";
        public override string Subject => "Chemistry";
        public override string Aim => "Send molecules over a potential energy graph. See what a catalyst, the temperature and more gas change, and what they don't.";
        public override string[] Problem => new[]
        {
            "Two gases react in a closed container according to this hypothetical equation:",
            "X₂(g) + Y₂(g) ⇌ 2XY(g)",
            $"The mountain in the scene is the potential energy graph of the FORWARD reaction. The potential energy of the reactants is {Num(reactants)} kJ, that of the activated complex is {Num(peak)} kJ and that of the product is {Num(products)} kJ. With a catalyst, the energy of the activated complex is {Num(lower)} kJ.",
            "The screen shows the Maxwell–Boltzmann distribution curve of the gas at temperature T₁. E<sub>a</sub> is the activation energy of the forward reaction without a catalyst."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 5.3", "NSC November 2024 P2, question 5.2", "NSC May/June 2024 P2, question 5", "NSC November 2023 P2, question 5", "NSC May/June 2023 P2, question 5.4", "NSC November 2022 P2, question 5" };
        public override string Model => "Many more pairs get over here than in a real gas. The energies on the screen do not have the same scale as the mountain. Pairs that come back from the product side are left out.";
        public override string[] DataSheet => new[] { "ΔH = E(products) − E(reactants)", "E<sub>a</sub> = E(activated complex) − E(reactants)", "Exothermic: ΔH &lt; 0", "Endothermic: ΔH > 0" };

        static double S(double v) => Smooth(Math.Max(0, Math.Min(1, v)));
        /// <summary>Potential energy in kJ at a place on the mountain.</summary>
        double Energy(double x, double z)
        {
            double pass = peak - (peak - lower) * open * S((0.3 - z) / 0.5), k = x / 1.35;
            return k <= -1 ? reactants : k >= 1 ? products : k < 0 ? reactants + (pass - reactants) * S(k + 1) : products + (pass - products) * S(1 - k);
        }
        double High(double x, double z) => 0.15 + Energy(x, z) * unit;
        V3 On(double x, double z, double lift = 0) => new V3(x, High(x, z) + lift, z);

        protected override void Build()
        {
            chance = new Random(Seed + 3); exo = Random.Next(0, 2) == 0;
            reactants = (exo ? 105 : 45) + 5 * Random.Next(0, 4); products = reactants + (exo ? -1 : 1) * (55 + 5 * Random.Next(0, 4));
            peak = Math.Max(reactants, products) + 75 + 5 * Random.Next(0, 4); lower = peak - 35 - 5 * Random.Next(0, 2); unit = 1.95 / peak;

            Scene.Look(-0.15, 2.72, 0.3, 11.9, 0, 13);
            back = Scene.Shape("8FA9C9"); front = Scene.Shape("8FA9C9"); skirt = Scene.Shape("4B6A92"); edge = Scene.Shape("0F2A56"); high = Scene.Shape("0F2A56"); guides = Scene.Shape("334155");
            Scene.Shape("4B6A92").Sheet(1, 1, (u, v) => new V3(-Width / 2, v * High(-Width / 2, 0), Depth - 2 * Depth * u)); Scene.Shape("4B6A92").Sheet(1, 1, (u, v) => new V3(Width / 2, v * High(Width / 2, 0), -Depth + 2 * Depth * u));
            Scene.Shape("334155").Arrow(new V3(-2.5, 0, -Depth), new V3(-2.5, 2.45, -Depth), 0.022);
            Scene.Label("Potential energy (kJ)", -2.35, 2.62, -Depth, 0.19);
            Level(reactants, -1.5); Level(peak, 0); Level(products, Width / 2); lowerName = Level(lower, 0);
            Scene.Label("X₂ + Y₂", -1.78, -0.03, -1.5, 0.22); Scene.Label("2XY", 1.78, -0.03, -1.5, 0.22); Scene.Label("Course of reaction →", 0, -0.03, -1.5, 0.19);

            board = new RatesEquilibriumBoard(Scene, 0, 2.55, 1.9, 1.1, "Number of molecules at each energy", "Kinetic energy", left: -1.75) { MaxX = Top, MaxY = 0.17 };
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 2.7, 0.14).At = new V3(side * 1.95, 1.3, 2.05);
            area = board.Line("F97316", 0.7); first = board.Line("1E3A8A"); second = board.Line("D97706"); oldLine = board.Line("94A3B8"); line = board.Line("DC2626");
            eaName = board.Text("Ea", 0, 0, 0.2, "DC2626"); firstName = board.Text("T₁", 0, 0, 0.2, "1E3A8A"); secondName = board.Text("", 0, 0, 0.2, "D97706"); ask = board.Text("", 0.6, 1.98, 0.18, "D97706");

            catalyst = Choice("catalyst", "Catalyst", new[] { "Without", "With" }, () => Say(catalyst.Index == 1 ? "The catalyst opens another path. Compare the two passes." : "Only the old path is left."));
            heat = Choice("heat", "Temperature", new[] { "T₁", "Higher (T₂)" }, () => Say("An orange ring marks a pair with enough energy to get over. Compare how many there are."));
            amount = Choice("amount", "Amount of gas", new[] { "Normal", "More X₂ and Y₂" }, () => Say("The volume of the container stays the same."));
            Ask(); Message = "Each pair of molecules climbs as high as its energy lets it. An orange ring marks a pair that gets over.";
        }
        void Say(string text) => Message = text;
        void Set(int c, int h, int a, string say) { catalyst.Set(c); heat.Set(h); amount.Set(a); Message = say; }

        /// <summary>A value on the energy axis, with a thin line to the graph.</summary>
        Sign Level(double energy, double to)
        {
            double y = 0.15 + energy * unit;
            var s = Scene.Shape(energy == lower ? "15803D" : "334155"); s.Tube(new[] { new V3(-2.5, y, -Depth - 0.02), new V3(to, y, -Depth - 0.02) }, 0.009, 5); if (energy == lower) guides = s;
            return Scene.Label(Num(energy), -2.78, y, -Depth, 0.2, energy == lower ? "15803D" : "0F172A");
        }

        static double Share(double e, double rt) => 2 / Math.Sqrt(Math.PI) * Math.Pow(rt, -1.5) * Math.Sqrt(e) * Math.Exp(-e / rt);
        double RT => heat.Index == 1 ? Warm : Cool;
        double Bell() => Math.Sqrt(-2 * Math.Log(1 - chance.NextDouble())) * Math.Cos(2 * Math.PI * chance.NextDouble());
        double Pick() { double a = Bell(), b = Bell(), c = Bell(); return (a * a + b * b + c * c) / 2 * RT; }

        protected override void Pose(double dt)
        {
            double before = open; open = dt == 0 ? catalyst.Index : Ease(open, catalyst.Index, 4, dt); if (Math.Abs(open - catalyst.Index) < 0.002) open = catalyst.Index;
            if (dt == 0 || before != open) Mountain();
            guides.Visible = lowerName.Visible = catalyst.Index == 1;
            string now = $"{catalyst.Index}{heat.Index}{amount.Index}{hotter.Closed}{more.Closed}"; if (now != drawn) { drawn = now; Curves(); }

            due += dt * (amount.Index == 1 ? 2.6 : 1.5); if (due >= 1 && pairs.Count < 22) { due -= 1; Send(); }
            if (dt == 0 && pairs.Count == 0) for (int i = 0; i < 4; i++) { Send(); pairs[i].X = -2 + i * 0.3; }
            Scene.Dots.Clear();
            foreach (var p in pairs) Climb(p, dt);
            pairs.RemoveAll(p => p.X > Width / 2 - 0.05 || p.X < -Width / 2);
        }

        void Send()
        {
            double lane = catalyst.Index == 1 && chance.Next(4) > 0 ? -0.72 + 0.4 * chance.NextDouble() : -0.7 + 1.4 * chance.NextDouble();
            pairs.Add(new Pair { X = -Width / 2 + 0.05, Lane = lane, Energy = Pick() });
        }

        void Climb(Pair p, double dt)
        {
            double scale = (peak - reactants) / Barrier, total = p.Stops ? 1e9 : reactants + p.Energy * scale, need = Energy(0, p.Lane);
            bool enough = p.Stops || total >= need;
            // Slower where the potential energy is high: the kinetic energy has changed into potential energy.
            double left = p.Stops ? 60 : total - Energy(p.X, p.Lane), speed = 0.35 + 0.13 * Math.Sqrt(Math.Max(0, left));
            if (p.Way > 0 && !enough && left < 1.5) p.Way = -1;
            if (p.Stops && p.X >= -0.01 && p.Wait < 6) { p.Wait += dt; p.X = 0; } else p.X += p.Way * speed * dt;
            double near = S(1 - Math.Abs(p.X) / 1.0); bool made = p.X > 0; double y = p.Stops ? 0.24 : 0.16;
            // Before: X–X and Y–Y. At the top all four atoms are close. After: two XY.
            double u = made ? 0.075 + 0.012 * near : 0.26 - 0.17 * near, v = made ? 0.26 - 0.17 * near : 0.075 + 0.012 * near; double size = p.Stops ? 0.12 : 0.082, big = size / 0.082;
            foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 })
                Scene.Dots.Add(new Dot { At = On(p.X, p.Lane, y) + new V3((i * u + j * v * 0.35) * big, j * v * big * 0.6, j * v * big * 0.72), Size = size, Alpha = 1, Colour = i < 0 ? "7C3AED" : "F59E0B" });
            if (enough) for (int k = 0; k < 10; k++) { double a = k * Math.PI / 5, r = p.Stops ? 0.42 : 0.33; Scene.Dots.Add(new Dot { At = On(p.X, p.Lane, y) + new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0), Size = 0.032, Alpha = 1, Colour = "F97316", Bright = true }); }
        }

        void Mountain()
        {
            double X(double u) => -Width / 2 + Width * u;
            front.Sheet(60, 6, (u, v) => On(X(u), -Depth + v * (Depth + 0.3))); back.Sheet(60, 3, (u, v) => On(X(u), 0.3 + v * (Depth - 0.3)));
            skirt.Sheet(60, 1, (u, v) => new V3(X(u), v * High(X(u), -Depth), -Depth)); front.Colour = Mix("8FA9C9", "A7D8B9", open);
            edge.Tube(Enumerable.Range(0, 61).Select(i => On(X(i / 60.0), -Depth, 0.01)).ToList(), 0.022, 6); high.Tube(Enumerable.Range(0, 61).Select(i => On(X(i / 60.0), 0.3, 0.01)).ToList(), 0.016, 6); high.Visible = open > 0.1;
            edge.Colour = Mix("0F2A56", "15803D", open);
        }

        void Curves()
        {
            IEnumerable<(double, double)> Points(double rt, double n, double from = 0) => Enumerable.Range(0, 81).Select(i => from + (Top - from) * i / 80).Select(e => (e, n * Share(e, rt)));
            bool hot = heat.Index == 1, much = amount.Index == 1, known = (!hot || hotter.Closed) && (!much || more.Closed); double rt = hot ? Warm : Cool, count = much ? 1.4 : 1, ea = catalyst.Index == 1 ? Barrier * (lower - reactants) / (peak - reactants) : Barrier;
            board.Curve(first, Points(Cool, 1)); var a = board.At(Cool * 0.5 + 0.6, Share(Cool * 0.5, Cool)); firstName.At = new V3(a.X, a.Y + 0.13, -0.12);
            second.Visible = secondName.Visible = known && (hot || much); if (second.Visible) { board.Curve(second, Points(rt, count), 1); secondName.Text = hot && much ? "T₂, more gas" : hot ? "T₂" : "more gas"; double e = hot ? 10.5 : 4.2; var p = board.At(e, count * Share(e, rt)); secondName.At = new V3(p.X + 0.15 + 0.1 * secondName.Text.Length, p.Y + 0.12, -0.12); }
            ask.Text = known ? "" : "Sketch the new curve yourself"; ask.Visible = !known;
            // The area under the curve from Ea on: the molecules with enough energy.
            double k = known ? count : 1, t = known ? rt : Cool; area.Area(Points(t, k, ea).Select(p => board.At(p.Item1, p.Item2, 0.001)).ToList(), board.At(0, 0).Y);
            board.Curve(line, new[] { (ea, 0.0), (ea, 0.1) }, 0, 0.03, 0.012); board.Curve(oldLine, new[] { (Barrier, 0.0), (Barrier, 0.1) }, 1, 0.025, 0.01); oldLine.Visible = catalyst.Index == 1;
            var at = board.At(ea, 0.1); eaName.Text = catalyst.Index == 1 ? "Ea with catalyst" : "Ea"; eaName.At = new V3(at.X + (catalyst.Index == 1 ? 0.42 : 0), at.Y + 0.13, -0.12);
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Potential energy of the forward reaction", X = "Course of reaction", Y = "Potential energy (kJ)", MinY = 0 };
            Series Of(string name, string colour, double top) { var s = new Series { Name = name, Colour = colour, Line = true }; for (int i = 0; i <= 60; i++) { double k = i / 30.0 - 1, q = Math.Abs(k) * 1.6; s.Points.Add((i / 6.0, q >= 1 ? k < 0 ? reactants : products : (k < 0 ? reactants : products) + (top - (k < 0 ? reactants : products)) * S(1 - q))); } return s; }
            g.Series.Add(Of("Without catalyst", "2563EB", peak)); if (catalyst.Index == 1) g.Series.Add(Of("With catalyst", "15803D", lower));
            return g;
        }

        void Ask()
        {
            double dh = products - reactants; string kind = exo ? "EXOTHERMIC" : "ENDOTHERMIC", not = exo ? "ENDOTHERMIC" : "EXOTHERMIC", side = exo ? "lower" : "higher", other = exo ? "higher" : "lower";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define activated complex", Marks = 2, Ask = "Define the term activated complex.",
                Options = new[] { "The unstable transition state from reactants to products", "The minimum energy that is needed for a reaction to take place", "The product with the highest potential energy", "A substance that speeds up a reaction" },
                Why = "At the top of the graph the old bonds are breaking while the new bonds form. This arrangement of atoms is unstable and exists for a very short time.",
                Slips = { new Slip { Option = 1, Code = "complex-is-ea", Help = "That is the activation energy. The activated complex is an arrangement of atoms." }, new Slip { Option = 2, Code = "complex-is-product", Help = "Is the reaction complete at the top of the graph?" }, new Slip { Option = 3, Code = "complex-is-catalyst", Help = "That is a catalyst." } },
                Show = () => { Set(0, 0, 0, "This pair stops at the top for a few seconds. Look at its four atoms. Are the old bonds still there?"); pairs.Clear(); pairs.Add(new Pair { X = -1, Lane = -0.55, Stops = true }); }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Exothermic or endothermic", Marks = 2, Ask = "Is the forward reaction EXOTHERMIC or ENDOTHERMIC? Choose the answer with the right reason.",
                Options = new[] { $"{kind}, because the products have a {side} potential energy than the reactants", $"{not}, because the products have a {side} potential energy than the reactants", $"{not}, because the products have a {other} potential energy than the reactants", "ENDOTHERMIC, because the reactants need activation energy" },
                Why = exo ? "The potential energy decreases from reactants to products, so energy is released: ΔH < 0." : "The potential energy increases from reactants to products, so energy is absorbed: ΔH > 0.",
                Slips = { new Slip { Option = 1, Code = "exo-endo-swapped", Help = "If the products have less energy, where did the energy go? If they have more, where did it come from?" }, new Slip { Option = 2, Code = "misread-graph", Help = "Look again at the flat parts on the two sides of the mountain." }, new Slip { Option = 3, Code = "ea-means-endo", Help = "Exothermic reactions need activation energy too. Compare the start with the end." } },
                Show = () => Set(0, 0, 0, "Compare the two flat parts: the left side is the reactants, and the right side is the products.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Activation energy from the graph", Marks = 2, Unit = "kJ", WithinAmount = 0.5, Ask = "Calculate the activation energy of the forward reaction WITHOUT a catalyst.",
                Answer = () => peak - reactants,
                Slips = { new Slip { Code = "peak-is-ea", Value = () => peak, Help = "That is the energy of the activated complex. How much do the molecules have to climb?" }, new Slip { Code = "ea-reverse", Value = () => peak - products, Help = "That is for the reverse reaction. Start at the reactants." }, new Slip { Code = "ea-with-catalyst", Value = () => lower - reactants, Help = "That is with the catalyst." } },
                Working = () => new[] { "E<sub>a</sub> = E(activated complex) − E(reactants)", $"= {Num(peak)} − {Num(reactants)}", $"= {Num(peak - reactants)} kJ" },
                Show = () => Set(0, 0, 0, "Watch the pairs climb from the left. From which level to which level must they climb?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "ΔH of the reverse reaction", Marks = 2, Unit = "kJ", WithinAmount = 0.5, Ask = "Write down the heat of reaction (ΔH) for the REVERSE reaction. Give the sign as well.",
                Answer = () => reactants - products,
                Slips = { new Slip { Code = "dh-sign", Value = () => products - reactants, Help = "Read again which reaction this is. Where does it start, and where does it end?" }, new Slip { Code = "dh-is-ea", Value = () => peak - products, Help = "That is the activation energy of the reverse reaction." } },
                Working = () => new[] { "ΔH(reverse) = E(X₂ + Y₂) − E(2XY)", $"= {Num(reactants)} − {Num(products)}", $"= {(reactants > products ? "+" : "−")}{Num(Math.Abs(reactants - products))} kJ" },
                Show = () => Set(0, 0, 0, "Read the graph from right to left. The reverse reaction starts at 2XY.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Activation energy with a catalyst", Marks = 2, Unit = "kJ", WithinAmount = 0.5, Ask = "Calculate the activation energy of the REVERSE reaction WITH the catalyst.",
                Answer = () => lower - products,
                Slips = { new Slip { Code = "ea-forward", Value = () => lower - reactants, Help = "That is for the forward reaction. Where does the reverse reaction start?" }, new Slip { Code = "ea-no-catalyst", Value = () => peak - products, Help = "That is without the catalyst. Use the lower pass." } },
                Working = () => new[] { "E<sub>a</sub>(reverse) = E(activated complex) − E(2XY)", $"= {Num(lower)} − {Num(products)}", $"= {Num(lower - products)} kJ" },
                Show = () => Set(1, 0, 0, "The green path is the one with the catalyst. Imagine a molecule that starts on the right.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "How a catalyst works", Marks = 3, Ask = "Use the collision theory to explain how the catalyst increases the reaction rate. Choose EVERY statement that belongs in the explanation.",
                Options = new[] { "It provides an alternative path with a lower activation energy", "More molecules have enough kinetic energy to react", "There are more effective collisions per unit time", "It gives the molecules more kinetic energy", "It makes the heat of reaction smaller" },
                Rights = new[] { 0, 1, 2 },
                Why = "The energy of the molecules stays the same, but they need less of it on the lower path. The start and the end of the graph do not move, so ΔH stays the same.",
                Slips = { new Slip { Option = 3, Code = "catalyst-gives-energy", Help = "Only a higher temperature does that. What did the catalyst change: the molecules or the mountain?" }, new Slip { Option = 4, Code = "catalyst-changes-dh", Help = "Look at the two flat sides of the mountain. Did they move?" } },
                Show = () => Set(1, 0, 0, "Compare the two paths, and count the pairs with an orange ring on each. Then switch the catalyst off again.")
            });
            Questions.Add(hotter = new Question
            {
                Number = "1.7", Concept = "Maxwell–Boltzmann: higher temperature", Marks = 3, Ask = "The temperature is increased from T₁ to T₂. Copy the distribution curve on paper, and sketch the curve for T₂ on the same axes. Then choose EVERY statement that is true of the curve for T₂.",
                Options = new[] { "Its peak is lower than that of T₁", "Its peak is to the right of that of T₁", "The area under it for energies above the activation energy is larger", "Its peak is higher than that of T₁", "It starts above the origin" },
                Rights = new[] { 0, 1, 2 },
                Why = "At a higher temperature the average kinetic energy is higher, so the curve moves to the right. The number of molecules, which is the total area, stays the same, so the peak must be lower. More molecules have at least the activation energy.",
                Slips = { new Slip { Option = 3, Code = "hot-curve-higher", Help = "The total area stays the same. If the curve gets wider, what must happen to its peak?" }, new Slip { Option = 4, Code = "curve-not-at-origin", Help = "How many molecules have no kinetic energy at all?" } },
                Show = () => Set(0, 1, 0, "The gas is at T₂ now. Look at the pairs on the mountain. How has their energy changed?"),
                Prove = () => Set(0, 1, 0, "Both curves are on the screen now. The orange area shows the molecules with enough energy at T₂.")
            });
            Questions.Add(more = new Question
            {
                Number = "1.8", Concept = "Maxwell–Boltzmann: more gas", Marks = 2, Ask = "More X₂ and Y₂ are now added at temperature T₁. The volume stays the same. How does the new distribution curve compare with the first one?",
                Options = new[] { "It is higher, and its peak is at the same kinetic energy", "It is higher, and its peak is further to the right", "It is lower, and its peak is further to the right", "It is exactly the same" },
                Why = "There are more molecules at every energy, so the whole curve is higher. The temperature is the same, so the most common energy is the same.",
                Slips = { new Slip { Option = 1, Code = "more-gas-more-energy", Help = "The peak moves sideways only when the temperature changes." }, new Slip { Option = 2, Code = "gas-like-heat", Help = "That is the curve for a higher temperature." }, new Slip { Option = 3, Code = "more-gas-no-change", Help = "The upright axis is the number of molecules. Is it still the same?" } },
                Show = () => Set(0, 0, 1, "There is more gas now. Are there more pairs? Do they climb higher than before?"),
                Prove = () => Set(0, 0, 1, "The new curve is higher everywhere, but its peak is at the same energy.")
            });
        }
    }
}
