using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Magnesium and excess acid with a gas syringe. Mg + 2HCl → MgCl₂ + H₂. The reaction heats its own 12 cm³ of acid, so it
    /// speeds up at first and slows down when the magnesium is nearly used up: an S-shaped volume–time graph.
    /// Rate = k × area × [HCl], with k from the Arrhenius equation at the temperature of the mixture.
    /// </summary>
    public class RatesGasSyringe : ExamProblem
    {
        const double MgMass = 24, GasVolume = 24000, Acid = 0.012, Strong = 1.5, Heat = 467, Energy = 55, End0 = 120;    // g·mol⁻¹, cm³·mol⁻¹, dm³, factor for B, kJ·mol⁻¹, s
        const int Steps = 600;
        double mass, conc, k0; double[] a, b; double[] mark = new double[4];     // t₁ to t₄
        double total;                                                                  // cm³ of gas in the end

        Prop syringe, bung, ribbon; Shape hose, gas, curve, second, ruler, dot; Emitter bubbles; RatesEquilibriumBoard board; Sign secondName, firstName; bool shownSecond;
        Question left, sketch, warmth;

        public override string Id => "exam-rates-gas-syringe";
        public override string Title => "Magnesium, acid and a gas syringe";
        public override string Topic => "Reaction rate";
        public override string Subject => "Chemistry";
        public override string Aim => "The volume–time graph is not a simple curve. Use its gradient to find out what happens in the flask.";
        double V2 => Math.Round(Volume(a, mark[1]));
        double Left => mass - V2 / GasVolume * MgMass;
        public override string[] Problem => new[]
        {
            $"A piece of magnesium ribbon with a mass of {Num(mass, 2)} g reacts with EXCESS dilute hydrochloric acid of concentration {Num(conc)} mol·dm⁻³. The balanced equation is:",
            "Mg(s) + 2HCl(aq) → MgCl₂(aq) + H₂(g)",
            "The hydrogen gas is collected in a gas syringe. The graph on the screen shows the volume of hydrogen against time. The flask is small, so the temperature of the mixture changes during the reaction.",
            $"At time t₂ the volume of hydrogen is {Num(V2)} cm³. The reaction ends at t₄. Take the molar gas volume as {Num(GasVolume)} cm³·mol⁻¹."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 5", "NSC November 2024 P2, question 5.1", "NSC November 2021 P2, question 5", "NSC November 2020 P2, question 5" };
        public override string Model => "The flask holds only 12 cm³ of acid, and no heat leaves it, so the mixture warms up a little more than a real one. The gas cools to room temperature in the syringe. The clock runs five times faster than real time.";
        public override string[] DataSheet => new[] { "n = m / M", "n = V / V<sub>m</sub>", $"V<sub>m</sub> = {Num(GasVolume)} cm³·mol⁻¹ here", "M(Mg) = 24 g·mol⁻¹", "Average rate = change in volume / change in time" };

        double Volume(double[] run, double t) { double x = Math.Max(0, Math.Min(Steps, t / End0 * Steps)); int i = Math.Min(Steps - 1, (int)x); return run[i] + (run[i + 1] - run[i]) * (x - i); }
        double Rate(double[] run, double t) => (Volume(run, t + 0.4) - Volume(run, t - 0.4)) / (Math.Min(End0, t + 0.4) - Math.Max(0, t - 0.4));
        double Celsius(double t) => 25 + Volume(a, t) / GasVolume * Heat * 1000 / (Acid * 1000 * 4.18);

        double[] React(double c)
        {
            var v = new double[Steps + 1]; double all = mass / MgMass, made = 0;
            for (int i = 1; i <= Steps; i++)
            {
                for (int s = 0; s < 20; s++)
                {
                    double t = 298 + made * Heat * 1000 / (Acid * 1000 * 4.18), acid = c - 2 * made / Acid;
                    made = Math.Min(all, made + k0 * Boost(Energy, t, 298) * all * Math.Pow(1 - made / all, 0.67) * acid * (End0 / Steps / 20));
                }
                v[i] = made * GasVolume;
            }
            return v;
        }

        protected override void Build()
        {
            mass = 0.07 + 0.01 * Random.Next(0, 3); conc = 1.5 + 0.1 * Random.Next(0, 3); total = mass / MgMass * GasVolume;
            // Choose the size of the rate so that the reaction ends at a fixed time.
            double low = 1e-4, high = 1; double stop = 84 + 3 * Random.Next(0, 5);
            for (int i = 0; i < 40; i++) { k0 = Math.Sqrt(low * high); a = React(conc); if (Volume(a, stop) >= total * 0.9999) high = k0; else low = k0; }
            b = React(conc * Strong);
            int fastest = Enumerable.Range(1, Steps - 1).OrderByDescending(i => a[i + 1] - a[i - 1]).First(); double peak = fastest * End0 / Steps;
            mark = new[] { Math.Round(peak * 0.25), Math.Round(peak), Math.Round(peak + (stop - peak) * 0.55), stop };

            Scene.Look(0.1, 2.85, 0, 11.2, 0, 7);
            var flask = Scene.Add("FlaskSmall", -2.35, 0, 0); flask.Tap = "play"; flask.Liquid.Volume = 24; flask.Liquid.Colour = "DCEBF3"; flask.Liquid.Alpha = 0.4; flask.Scale = 1.3;
            ribbon = Scene.Add("RatesRibbon", -2.35, 0.1, 0); ribbon.Scale = 1.5; bung = Scene.Add("Bung", -2.35, 1.27, 0); bung.Scale = 1.3;
            Scene.Add("SyringeStand", 1.55, -0.45, 0); syringe = Scene.Add("GasSyringe", 0.2, 1.3, 0); syringe.Tap = "play"; syringe.Scale = 1.12;
            foreach (int v in new[] { 0, 20, 40, 60, 80, 100 }) Scene.Signs.Add(new Sign { Id = "v" + v, Parent = syringe, Text = v.ToString(), Size = 0.17, At = new V3(-0.75 + v * 0.016, 0.3, -0.17), Colour = "0F172A" });
            Scene.Signs.Add(new Sign { Id = "unit", Parent = syringe, Text = "cm³", Size = 0.17, At = new V3(1.17, 0.31, -0.17), Colour = "0F172A" });
            var plate = Scene.Shape("F8FAFC"); plate.Parent = syringe; plate.Block(2.25, 0.21, 0.015); plate.At = new V3(0.22, 0.3, -0.15);
            hose = Scene.Shape("9A3B1E").Hose(0.05, bung.Anchor("Outlet"), bung.Anchor("Outlet") + new V3(0.35, 0, 0), syringe.Anchor("Nozzle") - new V3(0.3, 0, 0), syringe.Anchor("Nozzle") + new V3(0.08, 0, 0));
            gas = Scene.Shape("9CCBEB", 0.55); gas.Parent = syringe; gas.At = new V3(-0.86, 0, 0);
            bubbles = Scene.Emit(new Emitter { At = new V3(-2.35, 0.2, 0), Size = 0.026, Colour = "FFFFFF", Alpha = 0.95, Speed = new V3(0, 0.55, 0), Spread = 0.17, Wander = 0.08, Life = 1.6, Ceiling = 0.44 });

            board = new RatesEquilibriumBoard(Scene, 0.1, 2.1, 0.9, 1.1, "Volume of hydrogen (cm³)", "Time (s)", left: -1.45) { MaxX = End0, MaxY = total * 1.08 };
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 2.3, 0.14).At = new V3(0.1 + side * 2.0, 1.1, 1.05);
            curve = board.Line("1E3A8A"); second = board.Line("D97706"); ruler = board.Line("DC2626"); dot = board.Line("DC2626"); dot.Ring(0, 0.055, 18).Turn = new V3(-90, 0, 0);
            firstName = board.Text("A", 0, 0, 0.21, "1E3A8A"); secondName = board.Text("B", 0, 0, 0.21, "D97706"); firstName.Visible = secondName.Visible = false;
            board.Curve(curve, Enumerable.Range(0, 121).Select(i => ((double)i, Volume(a, i)))); board.Clear(second);
            board.Guides(mark.Select(t => (t, 0.0, t, Volume(a, t))).Append((0.0, V2, mark[1], V2)).ToArray());
            for (int i = 0; i < 4; i++) board.Under("t" + "₁₂₃₄"[i], mark[i], 0.2); board.Beside(Num(V2), V2, 0.18); board.Text("0", -1.45, 0.36, 0.16);
            Ask();
            Timeline(End0, 5, "s", 0);
            ReadAfter(warmth, "Temperature of the mixture", () => Num(Celsius(Now), 0) + " °C");
            Message = "Press Play. The red line touches the curve and shows its gradient.";
        }

        protected override void Pose(double dt)
        {
            double v = Volume(a, Now), rate = Rate(a, Now), over = v >= total * 0.9999 ? 0 : 1;
            syringe["Plunger"].Move = new V3(v * 0.016, 0, 0); gas.Visible = v > 1; if (gas.Visible) gas.Rod(0.15, v * 0.016 + 0.02);
            double rest = Math.Max(0, 1 - v / total); ribbon.Visible = rest > 0.002; ribbon["Metal"].Scale = new V3(1, 1, 1) * Math.Max(0.05, Math.Pow(rest, 0.45));
            bubbles.Rate = over * (Playing || Now > 0 ? 8 + 45 * rate / Rate(a, mark[1]) : 0);
            // A piece of the tangent, always about as long.
            double sx = 3.2 / End0, sy = 1.5 / board.MaxY, span = 0.42 / Math.Sqrt(sx * sx + rate * sy * rate * sy), x0 = Math.Max(0, Now - span), x1 = Math.Min(End0, Now + span);
            board.Curve(ruler, new[] { (x0, Math.Max(0, v + rate * (x0 - Now))), (x1, v + rate * (x1 - Now)) }, 0, 0.03, 0.012); dot.At = board.At(Now, v, 0.016);
            if (sketch.Closed != shownSecond)
            {
                shownSecond = sketch.Closed; firstName.Visible = secondName.Visible = shownSecond;
                board.Curve(second, Enumerable.Range(0, 121).Select(i => ((double)i, Volume(b, i))), 1, 0.035, 0.008);
                double Half(double[] r) => Enumerable.Range(0, Steps).First(i => r[i] > total * 0.6) * End0 / Steps;
                var p = board.At(Half(a), total * 0.6); firstName.At = new V3(p.X + 0.2, p.Y - 0.06, -0.12); p = board.At(Half(b), total * 0.6); secondName.At = new V3(p.X - 0.18, p.Y + 0.06, -0.12);
            }
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Volume of hydrogen against time", X = "Time (s)", Y = "Volume (cm³)", MinX = 0, MaxX = End0, MinY = 0 };
            Series Of(string name, string colour, double[] run) { var s = new Series { Name = name, Colour = colour, Line = true }; for (int i = 0; i <= 60; i++) s.Points.Add((i * 2, Volume(run, i * 2))); return s; }
            g.Series.Add(Of(sketch.Closed ? "A: " + Num(conc) + " mol·dm⁻³" : "", "2563EB", a)); if (sketch.Closed) g.Series.Add(Of("B: " + Num(conc * Strong, 2) + " mol·dm⁻³", "D97706", b));
            var now = new Series { Colour = "DC2626" }; now.Points.Add((Now, Volume(a, Now))); g.Series.Add(now);
            return g;
        }

        void Ask()
        {
            string dv = Num(V2 / GasVolume, 5);
            Questions.Add(new Question
            {
                Number = "2.1", Concept = "Meaning of excess", Marks = 2, Ask = "Explain what is meant by EXCESS hydrochloric acid.",
                Options = new[] { "There are more moles of acid than are needed to react with all the magnesium", "The acid is concentrated", "There is a larger volume of acid than of magnesium", "The acid is used up before the magnesium" },
                Why = "The magnesium is used up first. Some acid is left over at the end.",
                Slips = { new Slip { Option = 1, Code = "excess-is-concentrated", Help = "Concentrated tells you how much acid is in each dm³. Excess compares amounts." }, new Slip { Option = 2, Code = "excess-is-volume", Help = "Compare moles, with the ratio of the balanced equation." }, new Slip { Option = 3, Code = "excess-is-limiting", Help = "The substance that is used up first is the limiting reagent." } },
                Show = Freeze(() => End0, "The reaction is over. Which reactant can you still see in the flask?")
            });
            Questions.Add(new Question
            {
                Number = "2.2", Concept = "Rate from the gradient", Marks = 2, Ask = "At which time, t₁, t₂ or t₃, is the reaction rate the highest? Choose the answer with the right reason.",
                Options = new[] { "t₂, because the gradient of the graph is the steepest", "t₃, because the volume of gas is the largest", "t₁, because there is the most magnesium left", "t₁, because the acid is the most concentrated" },
                Why = "The gradient of a volume–time graph is the rate at which gas forms. It is the steepest at t₂.",
                Slips = { new Slip { Option = 1, Code = "height-for-gradient", Help = "The height of the graph is the volume. What shows how fast the volume changes?" }, new Slip { Option = 2, Code = "ignores-graph", Help = "That would be true at a constant temperature. What does the graph show?" }, new Slip { Option = 3, Code = "ignores-graph", Help = "That would be true at a constant temperature. What does the graph show?" } },
                Show = Run(() => 0, () => mark[3], "Watch how the red line turns. When does it stand the most upright?"),
                Prove = Freeze(() => mark[1], "The red line is the steepest here, and the bubbles form the fastest.")
            });
            Questions.Add(warmth = new Question
            {
                Number = "2.3", Concept = "Exothermic from the graph", Marks = 3, Ask = "The reaction is EXOTHERMIC. Choose EVERY statement that belongs in an explanation that uses the graph between t₁ and t₂.",
                Options = new[] { "The gradient of the graph increases", "The volume of gas that forms per unit time increases", "The temperature of the mixture increases", "The concentration of the acid increases", "The energy of the products is higher than that of the reactants" },
                Rights = new[] { 0, 1, 2 },
                Why = "The curve gets steeper, so the rate increases, although the reactants are being used up. The reason is that the reaction releases energy, which heats the mixture.",
                Slips = { new Slip { Option = 3, Code = "acid-increases", Help = "The acid is used in the reaction. Can its concentration go up?" }, new Slip { Option = 4, Code = "exothermic-energy", Help = "In an exothermic reaction, energy is released. Which side then has less energy?" } },
                Show = Run(() => mark[0], () => mark[1], "This is the time from t₁ to t₂. The reactants are being used up. What does the rate do?"),
                Prove = Run(() => 0, () => mark[3], "The temperature of the mixture is on the scene now. Watch it rise.")
            });
            Questions.Add(new Question
            {
                Number = "2.4", Concept = "Collision theory: rate decreases", Marks = 3, Ask = "Use the collision theory to explain why the reaction rate decreases between t₃ and t₄.",
                Options = new[]
                {
                    "Less magnesium is left, so fewer particles are exposed to the acid, and there are fewer effective collisions per unit time",
                    "The particles get tired and move slower, so there are fewer effective collisions per unit time",
                    "The activation energy increases while the reaction goes on, so fewer collisions are effective",
                    "The syringe is nearly full, so the gas stops the reaction"
                },
                Why = "The ribbon gets smaller, so its surface area gets smaller too. The reactants are being used up, and there are fewer effective collisions per unit time.",
                Slips = { new Slip { Option = 1, Code = "particles-slow-down", Help = "The mixture is still warm. What happens to the amount of the reactants?" }, new Slip { Option = 2, Code = "ea-changes", Help = "The activation energy belongs to the reaction. It does not change with time." }, new Slip { Option = 3, Code = "gas-pushes-back", Help = "The plunger moves freely. Look into the flask." } },
                Show = Run(() => mark[2], () => mark[3], "This is the time from t₃ to t₄. Look at the ribbon in the flask.")
            });
            Questions.Add(left = new Question
            {
                Number = "2.5", Concept = "Mass of magnesium left", Marks = 5, Unit = "g", WithinAmount = 0.0012, Ask = "Calculate the mass of magnesium that is still in the flask at t₂.",
                Answer = () => Left,
                Slips =
                {
                    new Slip { Code = "mass-used", Value = () => V2 / GasVolume * MgMass, Help = "That is the mass that has reacted. How much is left?" },
                    new Slip { Code = "mole-ratio", Value = () => mass - V2 / GasVolume / 2 * MgMass, Help = "Check the mole ratio of magnesium to hydrogen in the balanced equation." },
                    new Slip { Code = "used-hydrogen-mass", Value = () => mass - V2 / GasVolume * 2, Help = "Change the moles of hydrogen to moles of magnesium, and use the molar mass of magnesium." }
                },
                Working = () => new[] { $"n(H₂) = V / V<sub>m</sub> = {Num(V2)} / {Num(GasVolume)} = {dv} mol", $"n(Mg) used = n(H₂) = {dv} mol", $"m(Mg) used = nM = {dv} × 24 = {Num(V2 / GasVolume * MgMass, 3)} g", $"m(Mg) left = {Num(mass, 2)} − {Num(V2 / GasVolume * MgMass, 3)}", $"= {Num(Left, 3)} g" },
                Show = Freeze(() => mark[1], "This is t₂. Read the gas syringe. Where did this hydrogen come from?")
            });
            Questions.Add(sketch = new Question
            {
                Number = "2.6", Concept = "Sketch for a higher concentration", Marks = 3, Ask = $"The experiment is repeated with acid of concentration {Num(conc * Strong, 2)} mol·dm⁻³. All other conditions stay the same. Copy the graph on paper and label it A. Sketch the new graph on the same axes and label it B. Then choose EVERY statement that is true of graph B.",
                Options = new[] { "Its steepest part is steeper than that of graph A", "It becomes horizontal sooner than graph A", "It ends at the same volume as graph A", "It ends at a larger volume than graph A", "It starts above zero" },
                Rights = new[] { 0, 1, 2 },
                Why = "A higher concentration gives a higher rate, so graph B is steeper and ends sooner. The mass of magnesium, the limiting reagent, is the same, so the volume of gas is the same.",
                Slips = { new Slip { Option = 3, Code = "concentration-sets-yield", Help = "The acid is in excess in both experiments. Which reactant decides how much gas forms?" }, new Slip { Option = 4, Code = "start-not-zero", Help = "How much gas is there at t = 0?" } },
                Show = Freeze(() => 0, "Look at the ribbon and the empty syringe. What changes in the new experiment, and what stays the same?"),
                Prove = Freeze(() => End0, "Graph B is on the screen now. It is steeper, but it ends at the same volume.")
            });
            Questions.Add(new Question
            {
                Number = "2.7", Concept = "Powder and the final volume", Marks = 1, KeepOrder = true, Right = 2, Ask = "The first experiment is repeated with the same mass of magnesium POWDER. How does the final volume of hydrogen compare with that in the first experiment?",
                Options = new[] { "GREATER THAN", "LESS THAN", "EQUAL TO" }, Why = "Powder has a larger surface area, so the rate is higher. The mass is the same, so the same volume of gas forms.",
                Slips = { new Slip { Option = 0, Code = "area-sets-yield", Help = "A larger surface area changes the rate. Does it change the number of moles?" } }
            });
        }
    }
}
