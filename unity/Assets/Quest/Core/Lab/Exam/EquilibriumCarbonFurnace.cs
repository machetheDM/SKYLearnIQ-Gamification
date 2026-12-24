using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// C(s) + CO₂(g) ⇌ 2CO(g) in a sealed furnace with a piston. The amounts are chosen first, and the temperature then follows
    /// from the real equilibrium constant: ΔG = 170 700 − 174,5T J·mol⁻¹. The reaction runs live, so every change is a real one.
    /// </summary>
    public class EquilibriumCarbonFurnace : ExamProblem
    {
        const double V0 = 2, PerDot = 0.05, Inner = 160.3, Hotter = 100, Left = -1.95;     // dm³, mol, kJ·mol⁻¹ (the energy change at constant volume), K
        double carbon, dioxide, used, kc, temp, kcHot;                                     // g, mol, mol, –, K, –
        double added, time, volume = V0, heat; bool hold;
        RatesEquilibriumRun run; RatesEquilibriumGas gas; Prop furnace; readonly List<Prop> lumps = new List<Prop>(); LabSlider piston; LabChoice hot;
        Sign shown; readonly List<Sign> change = new List<Sign>(), end = new List<Sign>(), conc = new List<Sign>(); Sign size;
        readonly List<(double t, double a, double b)> trace = new List<(double, double, double)>();
        Question mass, constant;

        public override string Id => "exam-equilibrium-carbon-furnace";
        public override string Title => "Carbon and carbon dioxide in a furnace";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override string Aim => "Find the equilibrium constant from the mass of carbon that is left. Then change the volume, the carbon and the temperature.";
        public override string[] Problem => new[]
        {
            $"{Num(carbon)} g of carbon and {Num(dioxide, 2)} mol of carbon dioxide gas are sealed in a furnace with a volume of {Num(V0)} dm³ at a temperature of {Num(temp)} K. The furnace is empty otherwise. The reaction reaches equilibrium according to this balanced equation:",
            "C(s) + CO₂(g) ⇌ 2CO(g)",
            $"At equilibrium, {Num(LeftCarbon, 2)} g of carbon is left in the furnace.",
            "The furnace has a piston, so its volume can be changed. You can also add carbon or heat the furnace, and see what happens to the gas."
        };
        double LeftCarbon => carbon - 12 * used;
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 6.2", "NSC May/June 2025 P2, question 6", "NSC November 2019 P2, question 6" };
        public override string Model => "The equilibrium constant of this reaction in the furnace is close to the real one. Both reactions take place on the surface of the carbon. The scene runs much faster than a real furnace.";
        public override string[] DataSheet => new[] { "n = m / M", "c = n / V", "M(C) = 12 g·mol⁻¹", "M(CO₂) = 44 g·mol⁻¹", "Leave solids out of the K<sub>c</sub> expression" };

        protected override void Build()
        {
            // Amounts that a learner can work with, and a Kc that is not too large or too small.
            var sets = new[] { (1.0, 0.6), (1.2, 0.6), (0.9, 0.5), (1.0, 0.5), (1.1, 0.6), (0.8, 0.45) }; (dioxide, used) = sets[Random.Next(sets.Length)]; carbon = 24 + 6 * Random.Next(0, 3);
            kc = 4 * used * used / (V0 * (dioxide - used)); double low = 800, high = 2000;
            for (int i = 0; i < 60; i++) { temp = (low + high) / 2; if (Math.Exp(-(170700 - 174.5 * temp) / (8.314 * temp)) / (0.08206 * temp) < kc) low = temp; else high = temp; }
            temp = Math.Round(temp); kcHot = kc * Boost(Inner, temp + Hotter, temp);

            Scene.Look(0.1, 2.6, 0, 11.3, 0, 9);
            furnace = Scene.Add("EquilibriumFurnace", 0, 0, 0); shown = Scene.Display(furnace, "Display", 0.2, "FDBA74");
            lumps.Add(Scene.Add("EquilibriumCoal", -1.15, 0.45, 0)); lumps.Add(Scene.Add("EquilibriumCoal", -1.0, 0.66, 0.1)); lumps[1].Turn = new V3(0, 70, 0);
            size = Scene.Label("", 1.2, -0.08, -1.35, 0.2);
            gas = new RatesEquilibriumGas(Scene, new Random(8), new[] { "CO₂", "CO" }, new[] { -1, 2 }) { Size = 0.075, Speed = 1.2 }.InBox(() => (new V3(Left + 0.12, 0.6, -0.5), new V3(Left - 0.12 + 0.9 * volume, 2.0, 0.5)));
            var spot = new Random(4); gas.Solid = () => { var p = lumps[added > 0 && spot.Next(2) == 0 ? 1 : 0].At; return new V3(p.X + (spot.NextDouble() - 0.5) * 0.7, 0.98, p.Z + (spot.NextDouble() - 0.5) * 0.4); };
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 2.8, 0.14).At = new V3(0.1 + side * 1.9, 1.35, 1.25);

            var board = new RatesEquilibriumBoard(Scene, 0.1, 2.62, 1.1, 1.05, "The first mixture in the furnace", "").Table(); double[] at = { 0.35, 1.05, 1.65 }; string[] heads = { "C", "CO₂", "CO" };
            for (int i = 0; i < 3; i++) { board.Text(heads[i], at[i], 1.88, 0.21, "1E3A8A"); board.Text(i == 0 ? Num(carbon / 12, 2) : i == 1 ? Num(dioxide, 2) : "0", at[i], 1.5, 0.2, "111827"); change.Add(board.Text("?", at[i], 1.12, 0.2, "111827")); end.Add(board.Text("?", at[i], 0.74, 0.2, "111827")); conc.Add(board.Text(i == 0 ? "–" : "?", at[i], 0.36, 0.2, "111827")); }
            string[] rows = { "Initial amount (mol)", "Change (mol)", "Equilibrium (mol)", "Equilibrium (mol·dm⁻³)" }; for (int i = 0; i < 4; i++) board.Text(rows[i], -1.05, 1.5 - i * 0.38, 0.165);
            for (int i = 0; i < 4; i++) { var l = board.Line("CBD5E1"); l.Tube(new[] { new V3(-1.95, 1.69 - i * 0.38, -0.092), new V3(1.95, 1.69 - i * 0.38, -0.092) }, 0.007, 4); }

            piston = Slider("volume", "Volume of the furnace", 2, 4, 0.5, V0, "dm³", () => { hold = false; Message = "Watch the rings. Which reaction takes place more often now?"; });
            hot = Choice("heat", "Temperature", new[] { Num(temp) + " K", Num(temp + Hotter) + " K" }, () => { hold = false; Message = "Watch the rings. Which reaction takes place more often now?"; });
            Button("carbon", "Add 24 g of carbon", () => { hold = false; added = 24; Message = "There is more carbon in the furnace now. Does the gas change?"; }).Enabled = () => added == 0;
            Button("again", "Start again", () => { Fresh(false); Message = "The furnace is filled again. Green rings: forward reaction. Pink rings: reverse reaction."; }, true);
            Read("Mass of carbon", () => Fix(carbon + added - 12 * (dioxide - run.N[0]), 1) + " g");
            Ask(); Fresh(false); Message = "Green rings mark the forward reaction, and pink rings the reverse one. Wait until both are equally common.";
        }

        /// <summary>Fills the furnace with the first mixture, or with the mixture at equilibrium.</summary>
        void Fresh(bool settled)
        {
            run = new RatesEquilibriumRun(new[] { -1, 2 }, kc, temp, Inner, 60, 0.3, settled ? new[] { dioxide - used, 2 * used } : new[] { dioxide, 0 }, V0, temp); volume = piston.Value = V0; hot.Index = 0; added = 0; hold = false; time = 0; trace.Clear(); gas.Fill(run.N.Select(n => n / PerDot).ToArray());
        }
        Action Settled(string say, Action then = null) => () => { Fresh(true); then?.Invoke(); Message = say; };

        protected override void Pose(double dt)
        {
            double to = piston.Value; volume = dt == 0 ? to : volume + Math.Sign(to - volume) * Math.Min(Math.Abs(to - volume), dt * 1.5); run.V = volume; run.T = hot.Index == 1 ? temp + Hotter : temp;
            if (!hold) { run.Advance(dt); time += dt; }
            if (trace.Count == 0 || time - trace[trace.Count - 1].t > 0.25) trace.Add((time, run.N[0], run.N[1])); if (trace.Count > 480) trace.RemoveAt(0);
            furnace["Piston"].Move = new V3(0.9 * volume, 0, 0);
            Scene.Dots.Clear(); gas.Step(dt, run.N.Select(n => n / PerDot).ToArray(), hold ? 0 : 1.0);
            heat = dt == 0 ? hot.Index : Ease(heat, hot.Index, 2, dt); furnace["Coils"].Colour = Mix("E2703A", "FFC24B", heat); furnace["Coils"].Glow = 0.6 + 0.4 * heat;
            double left = carbon - 12 * (dioxide - run.N[0]);
            for (int i = 0; i < 2; i++) { lumps[i].Scale = Math.Pow(Math.Max(0.05, i == 0 ? left / carbon : added / 24), 1 / 3.0); foreach (int k in Enumerable.Range(1, 6)) lumps[i]["Lump" + k].Visible = i == 0 || added > 0; }
            shown.Text = Num(run.T) + " K"; size.Text = "Volume: " + Fix(volume, 1) + " dm³";
            bool amounts = mass.Closed, all = constant.Closed; string[] c = { "−", "−", "+" }; double[] x = { used, used, 2 * used }, first = { carbon / 12, dioxide, 0 };
            for (int i = 0; i < 3; i++)
            {
                change[i].Text = amounts ? c[i] + Num(x[i], 2) : "?"; double e = first[i] + (i == 2 ? 1 : -1) * x[i]; end[i].Text = amounts ? Num(e, 2) : "?"; if (i > 0) conc[i].Text = all ? Num(e / V0, 3) : "?";
            }
        }

        public override Graph Graph()
        {
            if (!mass.Closed || trace.Count < 2) return null;
            var g = new Graph { Title = "Amounts of the gases against time", X = "Time in the scene (s)", Y = "Amount (mol)", MinX = trace[0].t, MaxX = Math.Max(20, trace[trace.Count - 1].t), MinY = 0 };
            var a = new Series { Name = "CO₂", Line = true, Colour = "374151" }; var b = new Series { Name = "CO", Line = true, Colour = "DC2626" }; foreach (var p in trace) { a.Points.Add((p.t, p.a)); b.Points.Add((p.t, p.b)); }
            g.Series.Add(a); g.Series.Add(b); return g;
        }

        void Ask()
        {
            double left = dioxide - used, made = 2 * used, c1 = left / V0, c2 = made / V0; string nu = Num(used, 2), nl = Num(left, 2);
            Questions.Add(new Question
            {
                Number = "3.1", Concept = "Closed container", Marks = 1, Ask = "Why must the furnace be SEALED for the reaction to reach equilibrium?",
                Options = new[] { "So that no reactants or products can escape", "So that no heat can leave the furnace", "So that the gas stays at a high temperature", "So that the reverse reaction cannot take place" },
                Why = "If CO could escape, the reverse reaction could not keep up with the forward one, and all the carbon or all the CO₂ would be used up.",
                Slips = { new Slip { Option = 1, Code = "closed-is-isolated", Help = "A closed system may exchange heat with its surroundings. What may it not exchange?" }, new Slip { Option = 2, Code = "sealed-for-heat", Help = "The coils keep the temperature constant. What could get out through a hole?" }, new Slip { Option = 3, Code = "no-reverse", Help = "At equilibrium both reactions take place." } }
            });
            Questions.Add(mass = new Question
            {
                Number = "3.2", Concept = "Mass at equilibrium", Marks = 6, Unit = "g", Ask = "Calculate the mass of CO₂(g) in the furnace at equilibrium.",
                Answer = () => left * 44,
                Slips =
                {
                    new Slip { Code = "mass-reacted", Value = () => used * 44, Help = "That is the mass of CO₂ that has reacted. How much is left?" },
                    new Slip { Code = "used-carbon-left", Value = () => (dioxide - LeftCarbon / 12) * 44, Help = "You used the carbon that is left. Find how much carbon has reacted." },
                    new Slip { Code = "ratio-one-two", Value = () => (dioxide - 2 * used) * 44, Help = "Look at the equation: how many moles of CO₂ react with 1 mol of C?" },
                    new Slip { Code = "mass-of-co", Value = () => made * 28, Help = "That is the mass of the CO. The question asks for CO₂." }
                },
                Working = () => new[] { $"n(C) used = m / M = ({Num(carbon)} − {Num(LeftCarbon, 2)}) / 12 = {nu} mol", $"n(CO₂) used = n(C) used = {nu} mol", $"n(CO₂) at equilibrium = {Num(dioxide, 2)} − {nu} = {nl} mol", $"m(CO₂) = nM = {nl} × 44", $"= {Num(left * 44, 2)} g" },
                Show = () => { Fresh(false); Message = "The reaction starts again. Watch the mass of carbon at the top. Where does the lost carbon go, and what does it react with?"; },
                Prove = Settled("The table shows the amounts now. Every molecule in the scene is 0,05 mol, so you can count them.")
            });
            Questions.Add(constant = new Question
            {
                Number = "3.3", Concept = "Calculate Kc", Marks = 5, Within = 0.03, Ask = $"Calculate the equilibrium constant (K<sub>c</sub>) for this reaction at {Num(temp)} K.",
                Answer = () => kc,
                Slips =
                {
                    new Slip { Code = "kc-moles", Value = () => made * made / left, Help = "You used moles. Divide each amount by the volume first." },
                    new Slip { Code = "kc-upside-down", Value = () => c1 / (c2 * c2), Help = "Products go on top, and reactants at the bottom." },
                    new Slip { Code = "kc-no-power", Value = () => c2 / c1, Help = "Each concentration gets the power of its coefficient in the balanced equation." },
                    new Slip { Code = "kc-times-two", Value = () => 2 * c2 / c1, Help = "The coefficient 2 is a power, not a factor." },
                    new Slip { Code = "kc-with-solid", Value = () => c2 * c2 / (c1 * LeftCarbon / 12 / V0), Help = "Carbon is a solid. Is it in the Kc expression?" },
                    new Slip { Code = "co-ratio", Value = () => used / V0 * used / V0 / c1, Help = "How many moles of CO form from 1 mol of CO₂?" }
                },
                Working = () => new[] { $"n(CO) = 2 × {nu} = {Num(made, 2)} mol", $"[CO₂] = {nl} / {Num(V0)} = {Num(c1, 3)} mol·dm⁻³", $"[CO] = {Num(made, 2)} / {Num(V0)} = {Num(c2, 3)} mol·dm⁻³", $"K<sub>c</sub> = [CO]² / [CO₂] = ({Num(c2, 3)})² / {Num(c1, 3)}", $"= {Num(kc, 2)}" },
                Show = Settled("This is the equilibrium. In which part of the furnace is the carbon, and in which part are the gases?", () => hold = true)
            });
            Questions.Add(new Question
            {
                Number = "3.4", Concept = "Adding a solid", Marks = 2, Ask = "More carbon is now added. The temperature and the volume of the gas stay the same. How does this affect the amount of CO(g) at equilibrium?",
                Options = new[] { "It REMAINS THE SAME, because the concentration of a solid is constant", "It INCREASES, because more of a reactant is added", "It DECREASES, because the carbon takes up CO₂", "It INCREASES, because the surface area of the carbon is larger" },
                Why = "A solid does not appear in the Kc expression. More carbon speeds up the forward and the reverse reaction equally.",
                Slips = { new Slip { Option = 1, Code = "solid-shifts-equilibrium", Help = "That is true for a gas. Does the carbon have a concentration that can change?" }, new Slip { Option = 2, Code = "solid-shifts-equilibrium", Help = "Look at the Kc expression. Is carbon in it?" }, new Slip { Option = 3, Code = "area-shifts-equilibrium", Help = "Both reactions take place on that surface. Which one gets faster?" } },
                Show = Settled("The extra carbon is in the furnace, and the reaction waits. Has the concentration of either GAS changed?", () => { added = 24; hold = true; }),
                Prove = Settled("The reaction runs with the extra carbon. Green and pink rings stay equally common.", () => added = 24)
            });
            Questions.Add(new Question
            {
                Number = "3.5", Concept = "Effect of a larger volume", Marks = 1, KeepOrder = true, Ask = $"The volume of the furnace is now increased to 4 dm³ at {Num(temp)} K. How does this affect the amount (in moles) of CO(g)?",
                Options = new[] { "INCREASES", "DECREASES", "REMAINS THE SAME" }, Why = "The larger volume lowers the pressure, and the forward reaction makes more molecules of gas.",
                Slips = { new Slip { Option = 1, Code = "amount-is-concentration", Help = "The concentration drops when the volume increases. The question asks for the number of moles after the reaction has adjusted." }, new Slip { Option = 2, Code = "volume-no-effect", Help = "Count the moles of GAS on each side of the equation." } },
                Show = Settled("The volume is larger, and the reaction waits. What has happened to the pressure? How will the system work against that?", () => { piston.Value = 4; hold = true; }),
                Prove = Settled("Now the reaction runs. For a while there are more green rings than pink ones, and the number of CO molecules grows.", () => piston.Value = 4)
            });
            Questions.Add(new Question
            {
                Number = "3.6", Concept = "Le Chatelier: volume", Marks = 3, Ask = "Explain your answer to question 3.5 with Le Chatelier's principle. Choose EVERY statement that belongs in the explanation.",
                Options = new[] { "The pressure decreases when the volume increases", "The reaction that produces the larger number of moles of gas is favoured", "The forward reaction is favoured", "The value of Kc increases", "The reaction that produces the smaller number of moles of gas is favoured" },
                Rights = new[] { 0, 1, 2 },
                Why = "There is 1 mol of gas on the left and 2 mol on the right. The system opposes the decrease in pressure by making more molecules of gas. The temperature is the same, so Kc is too.",
                Slips = { new Slip { Option = 3, Code = "kc-with-pressure", Help = "Only one condition changes Kc. Was it changed here?" }, new Slip { Option = 4, Code = "pressure-wrong-way", Help = "The system opposes the change. Does it need more gas or less gas to bring the pressure up again?" } }
            });
            Questions.Add(new Question
            {
                Number = "3.7", Concept = "Kc and temperature", Marks = 3, Ask = $"At {Num(temp + Hotter)} K the value of K<sub>c</sub> is {Num(kcHot, 2)}. Is the forward reaction EXOTHERMIC or ENDOTHERMIC? Compare this value with your answer to question 3.3, and choose the full explanation.",
                Options = new[]
                {
                    "ENDOTHERMIC: Kc is larger at the higher temperature, so an increase in temperature favours the forward reaction",
                    "EXOTHERMIC: Kc is larger at the higher temperature, so an increase in temperature favours the forward reaction",
                    "EXOTHERMIC: Kc is smaller at the higher temperature, so an increase in temperature favours the reverse reaction",
                    "ENDOTHERMIC: the furnace is very hot, and hot reactions are endothermic"
                },
                Why = "A larger Kc means more products and fewer reactants at equilibrium. An increase in temperature always favours the endothermic reaction, so here that is the forward one.",
                Slips = { new Slip { Option = 1, Code = "heat-favours-exo", Help = "Which reaction takes in energy, and so works against an increase in temperature?" }, new Slip { Option = 2, Code = "compared-wrong", Help = "Compare the two values again." }, new Slip { Option = 3, Code = "hot-is-endo", Help = "Many exothermic reactions take place at high temperatures too. Use the two Kc values." } },
                Prove = Settled("The furnace is hotter now. More CO₂ changes into CO, and more carbon is used.", () => hot.Index = 1)
            });
        }
    }
}
