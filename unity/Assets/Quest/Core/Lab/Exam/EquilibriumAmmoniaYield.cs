using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// N₂ + 3H₂ ⇌ 2NH₃. The percentage yield for every pressure and temperature is one curved surface, and the graphs in the
    /// papers are lines on it. The yield comes from the lab's Haber process, which uses the real equilibrium constant.
    /// </summary>
    public class EquilibriumAmmoniaYield : ExamProblem
    {
        const double X0 = -3.3, X1 = 0.4, Front = -1.15, Back = 1.15, Floor = 0.12, High = 2.7, Low = 50, Most = 400;    // the block, and atm
        static readonly string[] Warmth = { "60A5FA", "A7D8B9", "FCD34D", "FB923C" };
        double pRead, tRead, pCalc, tCalc, yield, start, volume;                 // atm, °C, atm, °C, %, mol of N₂, dm³
        double p, t; Prop vessel; Sign shown; Shape ball, guide; RatesEquilibriumGas gas; LabSlider pressure, heat; Question read; double level = 2;

        public override string Id => "exam-equilibrium-ammonia-yield";
        public override string Title => "The yield of ammonia";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override string Aim => "Walk over a surface that shows the yield of ammonia at every pressure and temperature. Explain its shape, and calculate Kc.";
        public override string[] Problem => new[]
        {
            "Ammonia is made from nitrogen and hydrogen, which are mixed in the mole ratio 1 : 3. The reaction reaches equilibrium in a closed container:",
            "N₂(g) + 3H₂(g) ⇌ 2NH₃(g), with ΔH < 0",
            "The curved surface shows the percentage yield of ammonia at equilibrium. Each line on it is a graph of yield against pressure at one temperature. A yield of 100% means that all the nitrogen and hydrogen have changed into ammonia.",
            "Use the sliders to move the red ball over the surface. The container on the right shows the molecules at that pressure and temperature."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2019 P2, question 6", "NSC February/March 2018 P2, question 6" };
        public override string Model => "The yields are close to real ones. The container starts with 11 N₂ and 33 H₂ molecules. Its volume changes less than in reality, so that you can see the molecules at high pressure.";
        public override string[] DataSheet => new[] { "n = m / M", "c = n / V", "% yield = actual amount / maximum amount × 100", "ΔH < 0 for the forward reaction" };

        /// <summary>The percentage of the nitrogen that has reacted at equilibrium.</summary>
        public static double Percent100(double celsius, double atm) { double f = HaberProcess.Yield(celsius, atm) / 100; return 200 * f / (1 + f); }
        static V3 At(double atm, double celsius, double lift = 0) => new V3(X0 + (X1 - X0) * (atm - Low) / (Most - Low), Floor + High * Percent100(celsius, atm) / 100 + lift, Back + (Front - Back) * (celsius - 300) / 300);

        protected override void Build()
        {
            tRead = Random.Next(0, 2) == 0 ? 400 : 500; pRead = 200 + 50 * Random.Next(0, 4); tCalc = tRead == 400 ? 500 : 400; pCalc = tCalc == 500 ? 300 + 50 * Random.Next(0, 3) : 100 + 50 * Random.Next(0, 3);
            yield = Math.Round(Percent100(tCalc, pCalc)); start = 4 + Random.Next(0, 4); double x = yield / 100; volume = Math.Round(start * (4 - 2 * x) * 0.08206 * (tCalc + 273) / pCalc, 1);

            Scene.Look(-0.32, 1.85, 0, 12, -4, 14);
            double Atm(double u) => Low + (Most - Low) * u;
            for (int s = 0; s < 3; s++) { int k = s; Scene.Shape(Warmth[k + (k > 1 ? 1 : 0)]).Sheet(28, 6, (u, v) => At(Atm(u), 300 + 100 * (k + 1 - v))); }
            Scene.Shape("7C2D12").Sheet(28, 1, (u, v) => { var a = At(Atm(u), 600); return new V3(a.X, a.Y * v, a.Z); }); Scene.Shape("475569").Sheet(16, 1, (u, v) => { var a = At(Most, 600 - 300 * u); return new V3(a.X, a.Y * v, a.Z); });
            Scene.Shape("475569").Sheet(16, 1, (u, v) => { var a = At(Low, 300 + 300 * u); return new V3(a.X, a.Y * v, a.Z); });
            for (int c = 300; c <= 600; c += 100) { int k = c; Scene.Shape("111827").Tube(Enumerable.Range(0, 29).Select(i => At(Atm(i / 28.0), k, 0.012)).ToList(), 0.018, 6); var end = At(Most, c); Scene.Label(c + " °C", end.X + 0.42, end.Y + 0.02, end.Z, 0.19); }
            // The axis of the yield stands at the left front, with a wall of thin lines behind the surface.
            Scene.Shape("334155").Tube(new[] { new V3(X0, 0, Front), new V3(X0, Floor + High + 0.1, Front) }, 0.018, 6); var net = Scene.Shape("94A3B8");
            for (int y = 0; y <= 100; y += 20) { double h = Floor + High * y / 100; Scene.Label(y.ToString(), X0 - 0.26, h, Front, 0.19); (y == 0 ? net : Scene.Shape("94A3B8")).Tube(new[] { new V3(X0, h, Front), new V3(X0, h, Back), new V3(X1, h, Back) }, 0.008, 4); }
            Scene.Label("Yield (%)", X0 + 0.1, Floor + High + 0.3, Front, 0.2); foreach (int a in new[] { 100, 200, 300, 400 }) Scene.Label(a.ToString(), At(a, 600).X, -0.06, Front - 0.3, 0.19); Scene.Label("Pressure (atm)", -1.5, -0.1, Front - 0.85, 0.2);
            ball = Scene.Shape("DC2626", 1, true).Ball(0.085); guide = Scene.Shape("DC2626", 1, true);

            vessel = Scene.Add("PistonVessel", 2.35, 0, 0.1); shown = Scene.Display(vessel, "Display", 0.2, "A7F3D0"); vessel.Scale = 0.86; string[] names = { "N₂", "H₂", "NH₃" }; for (int i = 0; i < 3; i++) Scene.Label(names[i], 1.65 + i * 0.7, -0.24, -1.6, 0.22);
            gas = new RatesEquilibriumGas(Scene, new Random(6), names, new[] { -1, -3, 2 }) { Size = 0.062, Speed = 1.2 }.InCylinder(new V3(2.35, 0, 0.1), 0.69, () => (0.56, 0.36 + 0.645 * level));

            pressure = Slider("pressure", "Pressure", Low, Most, 25, 200, "atm", () => Message = "Follow the ball. What happens to the number of NH₃ molecules?"); heat = Slider("heat", "Temperature", 300, 600, 25, 450, "°C", () => Message = "Follow the ball. What happens to the number of NH₃ molecules?");
            Ask(); ReadAfter(read, "Yield at the red ball", () => Num(Percent100(t, p), 0) + "%");
            p = pressure.Value; t = heat.Value; level = Level(); gas.Fill(Want()); Message = "Move the sliders. The red ball shows the yield at that pressure and temperature.";
        }

        double Level() => 3.7 * Math.Pow(50 / p, 0.62) * Math.Pow((t + 273) / 873, 0.62);
        double[] Want() { double x = Percent100(t, p) / 100; return new[] { 11 * (1 - x), 33 * (1 - x), 22 * x }; }

        protected override void Pose(double dt)
        {
            double Go(double from, double to, double speed) => dt == 0 ? to : from + Math.Sign(to - from) * Math.Min(Math.Abs(to - from), dt * speed);
            p = Go(p, pressure.Value, 130); t = Go(t, heat.Value, 110); level = Level(); vessel["Piston"].Move = new V3(0, 0.75 * level, 0);
            Scene.Dots.Clear(); gas.Speed = 1.2 * Math.Sqrt((t + 273) / 723); gas.Step(dt, Want(), 0.8);
            for (int i = 0; i < 3; i++) gas.One(i, new V3(1.65 + i * 0.7, 0.12, -1.6), new V3(1, 0, 0), 0.085);
            var at = At(p, t, 0.07); ball.At = at; double h = at.Y - 0.05; guide.Tube(new[] { new V3(at.X, h, at.Z), new V3(X0 + 0.01, h, at.Z), new V3(X0 - 0.01, h, Front) }, 0.014, 6);
            shown.Text = Num(p, 0) + " atm"; double hot = (t - 300) / 300; vessel["Coil"].Colour = Mix("8A939C", "F0522B", hot); vessel["Coil"].Glow = hot;
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Yield of ammonia against pressure", X = "Pressure (atm)", Y = "Yield (%)", MinX = Low, MaxX = Most, MinY = 0, MaxY = 100 }; string[] colours = { "2563EB", "059669", "D97706", "DC2626" };
            for (int k = 0; k < 4; k++) { var s = new Series { Name = 300 + 100 * k + " °C", Line = true, Colour = colours[k] }; for (int i = 0; i <= 35; i++) s.Points.Add((Low + 10 * i, Percent100(300 + 100 * k, Low + 10 * i))); g.Series.Add(s); }
            var now = new Series { Colour = "111827" }; now.Points.Add((p, Percent100(t, p))); g.Series.Add(now); return g;
        }

        Action Go(Func<double> atm, Func<double> celsius, string say) => () => { pressure.Set(atm()); heat.Set(celsius()); Message = say; };

        void Ask()
        {
            double x = yield / 100, nN = start * (1 - x), nH = 3 * start * (1 - x), nA = 2 * start * x, cN = nN / volume, cH = nH / volume, cA = nA / volume; double Kc() => cA * cA / (cN * cH * cH * cH);
            Questions.Add(read = new Question
            {
                Number = "1.1", Concept = "Read a yield graph", Marks = 1, Unit = "%", WithinAmount = 4, Ask = $"Write down the percentage yield of ammonia at {Num(pRead)} atm and {Num(tRead)} °C.",
                Answer = () => Percent100(tRead, pRead), Slips = { new Slip { Code = "wrong-line", Value = () => Percent100(900 - tRead, pRead), Help = $"That is the line for {Num(900 - tRead)} °C." } },
                Working = () => new[] { $"Go up from {Num(pRead)} atm to the line for {Num(tRead)} °C.", $"Read the yield on the upright axis: about {Num(Percent100(tRead, pRead), 0)}%." },
                Show = Go(() => 50, () => tRead, $"The ball is on the line for {Num(tRead)} °C. Move it along this line with the pressure slider, and follow the red line to the axis.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Yield and temperature", Marks = 3, Ask = "At a constant pressure, the yield decreases when the temperature increases. Explain this. Choose EVERY statement that belongs in the explanation.",
                Options = new[] { "The forward reaction is exothermic", "An increase in temperature favours the endothermic reaction", "The reverse reaction is favoured", "An increase in temperature makes the reaction rate lower", "An increase in temperature favours the exothermic reaction" },
                Rights = new[] { 0, 1, 2 }, Why = "ΔH < 0, so the forward reaction is exothermic and the reverse reaction is endothermic. The system opposes the increase in temperature with the endothermic reaction, which uses up ammonia.",
                Slips = { new Slip { Option = 3, Code = "yield-is-rate", Help = "A higher temperature makes both reactions faster. The yield is about how much forms, not how fast." }, new Slip { Option = 4, Code = "heat-favours-exo", Help = "The system works against the change. Which reaction takes in energy?" } },
                Show = () => { pressure.Set(200); t = 300; heat.Set(600); Message = "The gas is heated from 300 °C to 600 °C. Watch the rings: pink ones mark the reverse reaction."; }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Yield and pressure", Marks = 3, Ask = "At a constant temperature, the yield increases when the pressure increases. Explain this with Le Chatelier's principle.",
                Options = new[]
                {
                    "An increase in pressure favours the reaction that produces the smaller number of moles of gas. This is the forward reaction: 4 mol to 2 mol",
                    "An increase in pressure favours the reaction that produces the larger number of moles of gas. This is the forward reaction: 2 mol to 4 mol",
                    "An increase in pressure always favours the forward reaction",
                    "An increase in pressure gives the molecules more energy, so more ammonia forms"
                },
                Why = "The system opposes the increase in pressure by making fewer molecules of gas. Four moles of reactants change into two moles of ammonia.",
                Slips = { new Slip { Option = 1, Code = "pressure-wrong-way", Help = "Add the coefficients on the left and those on the right." }, new Slip { Option = 2, Code = "always-forward", Help = "For some reactions a higher pressure favours the reverse reaction. What does it depend on?" }, new Slip { Option = 3, Code = "pressure-is-heat", Help = "The temperature is constant. So the average kinetic energy is too." } },
                Show = () => { heat.Set(450); p = 50; pressure.Set(400); Message = "The pressure increases from 50 atm to 400 atm. Compare the number of molecules before and after."; }
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Maximum amount of product", Marks = 2, Unit = "mol", WithinAmount = 0.05, Ask = $"In one experiment, {Num(start)} mol of N₂ and {Num(3 * start)} mol of H₂ are sealed in a container. Calculate the MAXIMUM amount of NH₃ that could form if the yield were 100%.",
                Answer = () => 2 * start, Slips = { new Slip { Code = "mole-ratio", Value = () => start, Help = "Look at the coefficients. How many moles of NH₃ form from 1 mol of N₂?" }, new Slip { Code = "adds-reactants", Value = () => 4 * start, Help = "The moles of the reactants and the products are not equal here. Use the ratio in the equation." }, new Slip { Code = "ratio-from-hydrogen", Value = () => 3 * start, Help = "3 mol of H₂ gives only 2 mol of NH₃." } },
                Working = () => new[] { "1 mol of N₂ gives 2 mol of NH₃", $"n(NH₃) = 2 × {Num(start)}", $"= {Num(2 * start)} mol" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Kc from the yield", Marks = 7, Within = 0.04, Ask = $"The mixture in question 1.4 reaches equilibrium at {Num(tCalc)} °C and {Num(pCalc)} atm, where the yield is {Num(yield)}%. The volume of the container is then {Num(volume, 1)} dm³. Calculate the equilibrium constant (K<sub>c</sub>) at {Num(tCalc)} °C.",
                Answer = Kc,
                Slips =
                {
                    new Slip { Code = "kc-moles", Value = () => nA * nA / (nN * nH * nH * nH), Help = "You used moles. Divide each amount by the volume first." },
                    new Slip { Code = "kc-upside-down", Value = () => 1 / Kc(), Help = "Products go on top, and reactants at the bottom." },
                    new Slip { Code = "kc-no-power", Value = () => cA / (cN * cH), Help = "Each concentration gets the power of its coefficient." },
                    new Slip { Code = "kc-initial", Value = () => cA * cA / (start / volume * Math.Pow(3 * start / volume, 3)), Help = "Use the amounts at equilibrium. How much N₂ and H₂ has reacted?" }
                },
                Working = () => new[] { $"n(NH₃) = {Num(yield)}% × {Num(2 * start)} = {Num(nA, 3)} mol", $"n(N₂) = {Num(start)} − {Num(nA, 3)} / 2 = {Num(nN, 3)} mol", $"n(H₂) = {Num(3 * start)} − 3 × {Num(nA / 2, 3)} = {Num(nH, 3)} mol", $"c = n / V: [NH₃] = {Num(cA, 3)}; [N₂] = {Num(cN, 3)}; [H₂] = {Num(cH, 3)} mol·dm⁻³", $"K<sub>c</sub> = [NH₃]² / ([N₂][H₂]³) = ({Num(cA, 3)})² / ({Num(cN, 3)} × ({Num(cH, 3)})³)", $"= {Num(Kc(), 3)}" },
                Show = () => { Go(() => pCalc, () => tCalc, "This is the equilibrium. Every gas is still there. First find the amount of NH₃, and then what is left of N₂ and H₂.")(); }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "What changes Kc", Marks = 2, Ask = "How does the value of Kc for the forward reaction change if ONLY the pressure is increased, and if ONLY the temperature is increased?",
                Options = new[] { "Pressure: Kc remains the same. Temperature: Kc decreases", "Pressure: Kc increases. Temperature: Kc decreases", "Pressure: Kc remains the same. Temperature: Kc increases", "Pressure: Kc remains the same. Temperature: Kc remains the same" },
                Why = "Only the temperature changes Kc. The forward reaction is exothermic, so at a higher temperature there is less product and more reactant: Kc is smaller.",
                Slips = { new Slip { Option = 1, Code = "kc-with-pressure", Help = "The yield changes with the pressure, but the concentrations of the reactants change too. What is the only condition that changes Kc?" }, new Slip { Option = 2, Code = "kc-wrong-way", Help = "At a higher temperature, is there more product or less? Is Kc then larger or smaller?" }, new Slip { Option = 3, Code = "kc-never-changes", Help = "Kc is constant only while one condition stays the same. Which one?" } }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Catalyst and yield", Marks = 2, Ask = "Iron powder is added as a catalyst. How does this affect the percentage yield at equilibrium?",
                Options = new[] { "It REMAINS THE SAME: the rates of the forward and the reverse reaction increase equally", "It INCREASES: only the forward reaction gets faster", "It INCREASES: the activation energy is lower, so more ammonia forms", "It DECREASES: the catalyst is used up in the reaction" },
                Why = "A catalyst lowers the activation energy of both reactions. Equilibrium is reached sooner, but it is the same equilibrium.",
                Slips = { new Slip { Option = 1, Code = "catalyst-one-way", Help = "The lower path is there for molecules from both sides." }, new Slip { Option = 2, Code = "catalyst-sets-yield", Help = "Ammonia forms faster. What happens to the rate at which it breaks up?" }, new Slip { Option = 3, Code = "catalyst-used-up", Help = "A catalyst is not used up." } }
            });
            read.Prove = Go(() => pRead, () => tRead, "This is the point. The reading at the top gives the yield there.");
        }
    }
}
