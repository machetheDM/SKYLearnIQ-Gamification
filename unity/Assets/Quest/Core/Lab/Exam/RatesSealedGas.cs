using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// 2NO + O₂ → 2NO₂ in a sealed box that slowly turns brown, with a graph of [O₂] against time. The rate is k[NO][O₂], and k
    /// is chosen so that the concentration at 10 s is a value that can be read.
    /// </summary>
    public class RatesSealedGas : ExamProblem
    {
        const double Volume = 2, Last = 60, Moment = 10; const int Steps = 1200;       // dm³, s, s
        static readonly string[] Gases = { "NO", "O₂", "NO₂" };
        double oxygen, end, read, k, perDot; bool oxygenLeft;       // mol·dm⁻³ of O₂ at 0 s, in the end and at 10 s
        double[] usual, small, warm; double shownAt = -1, wallAt = 1.8; string drawn = "";
        RatesEquilibriumGas gas; RatesEquilibriumBoard board; Shape curve, second, mark, wall, haze; Sign name, topValue; LabChoice size, heat; Prop heater; Sign shown;
        Question smaller;

        public override string Id => "exam-rates-sealed-gas";
        public override string Title => "The gas that turns brown";
        public override string Topic => "Reaction rate";
        public override string Subject => "Chemistry";
        public override string Aim => "Two colourless gases form a brown one. Use a concentration–time graph and the molecules to explain how the rate changes.";
        public override string[] Problem => new[]
        {
            $"Nitrogen monoxide and oxygen react in a sealed container of {Num(Volume)} dm³ at a constant temperature. NO and O₂ are colourless, and NO₂ is brown:",
            "2NO(g) + O₂(g) → 2NO₂(g)",
            $"The graph shows the concentration of O₂(g) against time. It is {Num(oxygen, 2)} mol·dm⁻³ at the start, {Num(read, 2)} mol·dm⁻³ after {Num(Moment)} s and {Num(end, 2)} mol·dm⁻³ when the reaction is over, after about {Num(Last)} s."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 5.2", "NSC May/June 2023 P2, question 5" };
        public override string Model => "The rate here is directly proportional to [NO] and to [O₂]. The real rate depends even more strongly on [NO]. The reverse reaction is left out, because very little NO₂ breaks up at this temperature.";
        public override string[] DataSheet => new[] { "c = n / V", "n = m / M", "M(NO₂) = 46 g·mol⁻¹", "Average rate = change in amount / change in time" };

        double Nitric => oxygenLeft ? 2 * (oxygen - end) : 3.2 * oxygen;            // mol·dm⁻³ of NO at the start
        /// <summary>The part of the O₂ (mol·dm⁻³ in the usual container) that has reacted, for each step.</summary>
        double[] React(double squeeze, double speed)
        {
            var x = new double[Steps + 1];
            for (int i = 1; i <= Steps; i++) { double u = x[i - 1]; for (int s = 0; s < 8; s++) u += k * speed * squeeze * Math.Max(0, Nitric - 2 * u) * Math.Max(0, oxygen - u) * (Last / Steps / 8); x[i] = u; }
            return x;
        }
        double At(double[] run, double t) { double u = Math.Max(0, Math.Min(Steps, t / Last * Steps)); int i = Math.Min(Steps - 1, (int)u); return run[i] + (run[i + 1] - run[i]) * (u - i); }

        protected override void Build()
        {
            oxygenLeft = Random.Next(0, 2) == 0; oxygen = 0.4 + 0.1 * Random.Next(0, 3); end = oxygenLeft ? oxygen / 2 - 0.05 * Random.Next(0, 2) : 0; read = Math.Round(oxygen - (oxygen - end) * 0.7, 2);
            double low = 1e-3, high = 10; for (int i = 0; i < 40; i++) { k = Math.Sqrt(low * high); usual = React(1, 1); if (At(usual, Moment) < oxygen - read) low = k; else high = k; }
            small = React(2, 1); warm = React(1, 2.2); perDot = (oxygen + Nitric) / 62;

            Scene.Look(0, 2.7, 0.3, 11.6, 0, 8);
            heater = Scene.Add("ParticleHeater", 0, 0, 0); shown = Scene.Display(heater, "Display", 0.17, "FDBA74"); var box = Scene.Add("ParticleBox", 0, 0.3, 0); box.Tap = "play";
            haze = Scene.Shape("9A3412", 0.1); wall = Scene.Shape("64748B").Block(0.1, 2.16, 1.96);
            gas = new RatesEquilibriumGas(Scene, new Random(7), Gases, new[] { -2, -1, 2 }) { Size = 0.085, Speed = 1.3 }.InBox(() => (new V3(-1.68, 0.52, -0.86), new V3(wallAt - 0.14, 2.48, 0.86)));
            for (int i = 0; i < 3; i++) Scene.Label(Gases[i], -2.75, 2.2 - i * 0.72, -0.6, 0.22);
            board = new RatesEquilibriumBoard(Scene, 0, 2.85, 1.7, 1.08, "Concentration of O₂ (mol·dm⁻³)", "Time (s)") { MaxX = Last, MaxY = oxygen * 1.1 };
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 3, 0.14).At = new V3(side * 2.0, 1.5, 1.95);
            curve = board.Line("1E3A8A"); second = board.Line("D97706"); mark = board.Line("DC2626"); name = board.Text("1 dm³", 0, 0, 0.19, "D97706"); board.Text("0", -1.4, 0.36, 0.16);
            foreach (int t in new[] { 10, 20, 30, 40, 50, 60 }) board.Under(t.ToString(), t); topValue = board.Beside(Num(oxygen, 2), oxygen); values = new[] { board.Beside(Num(read, 2), read), end > 0 ? board.Beside(Num(end, 2), end) : null };

            size = Choice("size", "Container", new[] { "2 dm³", "1 dm³" }, () => Message = "The amounts of the gases are the same. Start the clock again and compare."); heat = Choice("heat", "Temperature", new[] { "T₁", "Higher (T₂)" }, () => Message = "Compare the speed of the molecules. Then start the clock again.");
            Ask(); Timeline(Last, 4, "s", 0); Fill(); Message = "Press Play. Every green ring is an effective collision.";
        }
        Sign[] values;

        double[] Current => heat.Index == 1 ? warm : size.Index == 1 ? small : usual;
        double[] Want() { double x = At(Current, Now); return new[] { (Nitric - 2 * x) / perDot, (oxygen - x) / perDot, 2 * x / perDot }; }
        void Fill() => gas.Fill(Want());

        protected override void Pose(double dt)
        {
            if (shownAt < 0 || Now < shownAt || Now - shownAt > 1.5) Fill(); shownAt = Now;
            double to = size.Index == 1 ? 0.0 : 1.8; wallAt = dt == 0 ? to : wallAt + Math.Sign(to - wallAt) * Math.Min(Math.Abs(to - wallAt), 2 * dt); wall.At = new V3(wallAt + 0.02, 1.5, 0); wall.Visible = wallAt < 1.75;
            Scene.Dots.Clear(); gas.Speed = heat.Index == 1 ? 2.1 : 1.3; gas.Step(dt, Want(), 0);
            for (int i = 0; i < 3; i++) gas.One(i, new V3(-2.75, 2.55 - i * 0.72, -0.6), new V3(1, 0, 0), 0.1);
            double brown = 2 * At(Current, Now) * (size.Index == 1 ? 2 : 1); haze.Visible = brown > 0.005; haze.Alpha = Math.Min(0.6, 0.6 * brown); haze.Block(wallAt + 1.76, 2.14, 1.94).At = new V3((wallAt - 1.76) / 2, 1.49, 0);
            heater["Plate"].Colour = Mix("4A3B38", "F0522B", heat.Index); heater["Plate"].Glow = heat.Index; shown.Text = heat.Index == 1 ? "T₂" : "T₁";
            mark.Tube(new[] { board.At(Now, 0, 0.012), board.At(Now, board.MaxY, 0.012) }, 0.011, 5);
            string now = $"{smaller.Closed}{size.Index}"; if (dt == 0 || now != drawn) { drawn = now; Draw(); }
        }

        void Draw()
        {
            bool both = smaller.Closed && size.Index == 1; board.MaxY = oxygen * (both ? 2.1 : 1.1); second.Visible = name.Visible = both;
            var times = Enumerable.Range(0, 121).Select(i => i * 0.5); board.Curve(curve, times.Select(t => (t, oxygen - At(usual, t)))); board.Curve(second, times.Select(t => (t, 2 * (oxygen - At(small, t)))), 1);
            var lines = new List<(double, double, double, double)> { (0, read, Moment, read), (Moment, 0, Moment, read) }; if (end > 0) lines.Add((0, end, Last, end)); board.Guides(lines.ToArray());
            foreach (var (s, y) in new[] { (topValue, oxygen), (values[0], read), (values[1], end) }) if (s != null) s.At = new V3(s.At.X, board.At(0, y).Y, s.At.Z);
            if (values[1] != null) values[1].Visible = !both;
            var p = board.At(3, 2 * (oxygen - At(small, 3))); name.At = new V3(p.X + 0.38, p.Y + 0.1, -0.12);
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Concentration of O₂ against time", X = "Time (s)", Y = "[O₂] (mol·dm⁻³)", MinX = 0, MaxX = Last, MinY = 0 };
            Series Of(string text, string colour, double[] run, double f) { var s = new Series { Name = text, Colour = colour, Line = true }; for (int i = 0; i <= 60; i++) s.Points.Add((i, f * (oxygen - At(run, i)))); return s; }
            bool both = smaller.Closed && size.Index == 1; g.Series.Add(Of(both ? "2 dm³" : "", "2563EB", usual, 1)); if (both) g.Series.Add(Of("1 dm³", "D97706", small, 2)); return g;
        }

        /// <summary>Sets the two choices, but keeps the message of the question.</summary>
        void Set(int s, int h) { string say = Message; size.Set(s); heat.Set(h); Message = say; }

        void Ask()
        {
            double used = oxygen - read, rate = 2 * used * Volume / Moment, made = 2 * (oxygen - end) * Volume; string more = oxygenLeft ? "O₂" : "NO", less = oxygenLeft ? "NO" : "O₂";
            Questions.Add(new Question
            {
                Number = "4.1", Concept = "Compare rates on a curve", Marks = 2, Ask = "Is the reaction rate at 10 s HIGHER THAN, LOWER THAN or EQUAL TO the rate at 30 s? Choose the answer with the right reason.",
                Options = new[] { "HIGHER THAN, because the gradient of the graph is steeper at 10 s", "LOWER THAN, because less NO₂ has formed at 10 s", "HIGHER THAN, because the concentration of NO₂ is higher at 10 s", "EQUAL TO, because the temperature is constant" },
                Why = "The gradient of a concentration–time graph shows the rate. The curve is steeper at 10 s than at 30 s.",
                Slips = { new Slip { Option = 1, Code = "amount-for-rate", Help = "The amount that has formed is not the rate. What shows how fast [O₂] changes?" }, new Slip { Option = 2, Code = "wrong-reason", Help = "Look at the colour of the gas. Is there more NO₂ at 10 s or at 30 s?" }, new Slip { Option = 3, Code = "constant-t-constant-rate", Help = "The temperature is constant, but what happens to the concentrations?" } },
                Show = Run(() => 0, () => 35, "Count the green rings near 10 s, and again near 30 s.", () => Set(0, 0))
            });
            Questions.Add(new Question
            {
                Number = "4.2", Concept = "Average rate in mol per second", Marks = 5, Unit = "mol·s⁻¹", Within = 0.03, Ask = $"Calculate the average rate at which NO₂(g) forms, in mol·s⁻¹, during the first {Num(Moment)} s.",
                Answer = () => rate,
                Slips =
                {
                    new Slip { Code = "rate-of-oxygen", Value = () => rate / 2, Help = "That is the rate at which O₂ is used. Compare the coefficients in the equation." },
                    new Slip { Code = "used-concentration-left", Value = () => 2 * read * Volume / Moment, Help = "Use the CHANGE in concentration, not the concentration that is left." },
                    new Slip { Code = "forgot-time", Value = () => 2 * used * Volume, Help = "That is the amount of NO₂. Now find how much forms in each second." },
                    new Slip { Code = "ratio-upside-down", Value = () => rate / 4, Help = "Look at the mole ratio again: 1 mol of O₂ gives 2 mol of NO₂." }
                },
                Working = () => new[] { $"Δc(O₂) = {Num(oxygen, 2)} − {Num(read, 2)} = {Num(used, 2)} mol·dm⁻³", $"n(O₂) used = cV = {Num(used, 2)} × {Num(Volume)} = {Num(used * Volume, 3)} mol", $"n(NO₂) formed = 2 × {Num(used * Volume, 3)} = {Num(2 * used * Volume, 3)} mol", $"Average rate = Δn / Δt = {Num(2 * used * Volume, 3)} / {Num(Moment)}", $"= {Num(rate, 4)} mol·s⁻¹" },
                Show = Run(() => 0, () => Moment, "This is the first 10 s. Look at one reaction: how many NO₂ molecules form for each O₂ molecule that is used?", () => Set(0, 0))
            });
            Questions.Add(new Question
            {
                Number = "4.3", Concept = "Reactant in excess", Marks = 2, Ask = "Which reactant, NO or O₂, is in EXCESS? Choose the answer with the right reason.",
                Options = new[] { oxygenLeft ? "O₂, because some O₂ is left when the reaction stops" : "NO, because all the O₂ has been used when the reaction stops", oxygenLeft ? "NO, because some O₂ is left when the reaction stops" : "O₂, because all the O₂ has been used when the reaction stops", "NO, because its coefficient in the equation is larger", oxygenLeft ? "NEITHER, because the graph becomes horizontal" : "NEITHER, because the concentration becomes zero" },
                Why = $"The reaction stops when one reactant is used up. The graph shows that the concentration of O₂ {(oxygenLeft ? "does not reach zero, so the NO has been used up" : "reaches zero, so some NO is left")}.",
                Slips = { new Slip { Option = 1, Code = "excess-is-limiting", Help = "The reactant in excess is the one that is NOT used up first." }, new Slip { Option = 2, Code = "coefficient-is-excess", Help = "The coefficients give the ratio in which they react. They don't say how much there is." }, new Slip { Option = 3, Code = "flat-means-none", Help = "The reaction is over. Which reactant ran out?" } },
                Show = Freeze(() => 0, "This is the start. Then move the time slider to the end, and look at which reactant can still be seen on the graph.", () => Set(0, 0)), Prove = Freeze(() => Last, $"The reaction is over. There are {more} molecules left, but no {less}.", () => Set(0, 0))
            });
            Questions.Add(new Question
            {
                Number = "4.4", Concept = "Collision theory: rate decreases", Marks = 2, Ask = "Use the collision theory to explain why the reaction rate decreases with time.",
                Options = new[] { "There are fewer reactant molecules per unit volume, so there are fewer effective collisions per unit time", "The molecules lose kinetic energy, so there are fewer effective collisions per unit time", "The activation energy increases, so fewer molecules have enough energy", "The NO₂ molecules keep the reactants apart, so collisions stop" },
                Why = "The reactants are used up, so their concentrations decrease. The temperature is constant, so the average kinetic energy is constant.",
                Slips = { new Slip { Option = 1, Code = "particles-slow-down", Help = "The temperature is constant. What does that tell you about the average kinetic energy?" }, new Slip { Option = 2, Code = "ea-changes", Help = "The activation energy does not change while the reaction goes on." }, new Slip { Option = 3, Code = "product-blocks", Help = "The volume does not change. What happens to the number of NO and O₂ molecules in it?" } },
                Show = Run(() => 0, () => Last, "Watch the NO and O₂ molecules from start to end. What happens to their number, and to their speed?", () => Set(0, 0))
            });
            Questions.Add(new Question
            {
                Number = "4.5", Concept = "Mass of product", Marks = 4, Unit = "g", Ask = "Calculate the mass of NO₂(g) in the container when the reaction is over.",
                Answer = () => made * 46,
                Slips =
                {
                    new Slip { Code = "forgot-ratio", Value = () => made / 2 * 46, Help = "Look at the mole ratio: 1 mol of O₂ gives 2 mol of NO₂." }, new Slip { Code = "forgot-volume", Value = () => made / Volume * 46, Help = "You used a concentration. Multiply by the volume to get moles." },
                    new Slip { Code = "only-ten-seconds", Value = () => 2 * used * Volume * 46, Help = "That is the mass after 10 s." }, new Slip { Code = "wrong-molar-mass", Value = () => made * 30, Help = "That is the molar mass of NO. Use the one of NO₂." }
                },
                Working = () => new[] { $"Δc(O₂) = {Num(oxygen, 2)} − {Num(end, 2)} = {Num(oxygen - end, 2)} mol·dm⁻³", $"n(O₂) used = cV = {Num(oxygen - end, 2)} × {Num(Volume)} = {Num(made / 2, 2)} mol", $"n(NO₂) = 2 × {Num(made / 2, 2)} = {Num(made, 2)} mol", $"m(NO₂) = nM = {Num(made, 2)} × 46", $"= {Num(made * 46, 1)} g" },
                Show = Freeze(() => Last, "The reaction is over, and the box is brown. How much O₂ was used to make this gas?", () => Set(0, 0))
            });
            Questions.Add(smaller = new Question
            {
                Number = "4.6", Concept = "Smaller container", Marks = 2, Ask = "The experiment is repeated with the same amounts of gas and the same temperature, but in a container of 1 dm³. How does the graph of [O₂] against time differ at the start?",
                Options = new[] { "It starts at a higher concentration, and it is steeper", "It starts at the same concentration, and it is steeper", "It starts at a higher concentration, and it is less steep", "It is the same, because the amounts of gas are the same" },
                Why = "The same number of moles in half the volume has twice the concentration. There are more molecules per unit volume, so there are more effective collisions per unit time.",
                Slips = { new Slip { Option = 1, Code = "same-start", Help = "c = n / V. What happens to c when V becomes smaller?" }, new Slip { Option = 2, Code = "crowded-is-slow", Help = "The molecules are closer together. Do they collide more often or less often?" }, new Slip { Option = 3, Code = "amount-is-concentration", Help = "The graph shows the concentration. Does that stay the same in a smaller volume?" } },
                Show = Freeze(() => 0, "The wall has moved in, and no molecule got out. How close together are the molecules now?", () => Set(1, 0)), Prove = Run(() => 0, () => 20, "The dashed curve is for 1 dm³. It starts twice as high, and it is steeper.", () => Set(1, 0))
            });
            Questions.Add(new Question
            {
                Number = "4.7", Concept = "Collision theory: temperature", Marks = 3, Ask = "The first experiment is repeated at a HIGHER temperature. Use the collision theory to explain why the rate is higher. Choose EVERY statement that belongs in the explanation.",
                Options = new[] { "The average kinetic energy of the molecules is higher", "More molecules have enough kinetic energy to react", "There are more effective collisions per unit time", "The activation energy is lower", "There are more molecules per unit volume" }, Rights = new[] { 0, 1, 2 },
                Why = "The molecules move faster. More of them have at least the activation energy, so more collisions per unit time are effective.",
                Slips = { new Slip { Option = 3, Code = "heat-lowers-ea", Help = "Only a catalyst gives a path with a lower activation energy." }, new Slip { Option = 4, Code = "heat-adds-molecules", Help = "The container is sealed, and its volume is the same." } },
                Show = Run(() => 0, () => 20, "The box is heated. Compare the speed of the molecules with that at T₁.", () => Set(0, 1))
            });
        }
    }
}
