using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Will it react? Three places on the bench: copper in silver nitrate (left), magnesium and copper in acid (middle), and
    /// an iron can and a copper can for a solution of metal ions (right).
    /// </summary>
    public class MetalsInSolutions : ExamProblem
    {
        static readonly double[] Place = { -4.6, 0, 4.6 };
        const double End30 = 30;
        ElectrochemMetal y; string salt;
        LabChoice view;
        Prop silverNitrate, copper, magnesium, copper2, ironCan, copperCan;
        Prop[] acid = new Prop[2];
        ElectrochemLens first, mg, cu, iron, still;
        Emitter gas;
        Question blue, acidQ, can;

        public override string Id => "exam-metals-in-solutions";
        public override string Title => "Will the metal react? Strips, acid and cans";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override string Aim => "Use the relative strengths of oxidising and reducing agents to explain and predict what happens to metals in solutions.";
        public override string[] Problem => new[]
        {
            "Experiment 1: Sipho hangs a copper strip in silver nitrate solution, AgNO₃(aq). At first the solution has no colour. Half an hour later it is blue.",
            "Experiment 2: a strip of magnesium and a strip of copper are placed in dilute hydrochloric acid, HCl(aq). Magnesium reacts and hydrogen gas forms. Copper does not react.",
            $"Experiment 3: a laboratory must store a solution of {salt}, which contains {y.Ion}(aq) ions. It has an iron can and a copper can.",
            "All the solutions have a concentration of 1 mol·dm⁻³ and a temperature of 25 °C."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 8.1", "NSC November 2024 P2, question 9.1", "NSC November 2023 P2, question 8", "NSC November 2022 P2, question 8.1", "NSC May/June 2022 P2, question 8.2" };
        public override string Model => "The metals are clean. The wall of a real can takes days, not minutes, to show the damage that you see here. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[]
        {
            "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", "Mg²⁺ + 2e⁻ ⇌ Mg: −2,36 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V", "Sn²⁺ + 2e⁻ ⇌ Sn: −0,14 V", "Pb²⁺ + 2e⁻ ⇌ Pb: −0,13 V", "2H⁺ + 2e⁻ ⇌ H₂: 0,00 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V"
        };

        protected override void Build()
        {
            y = ElectrochemMetal.Get(new[] { "Ni", "Sn", "Pb" }[Random.Next(3)]);
            salt = y.Symbol == "Ni" ? "nickel(II) sulphate" : y.Symbol == "Sn" ? "tin(II) chloride" : "lead(II) nitrate";
            ElectrochemMetal copperM = ElectrochemMetal.Get("Cu"), silver = ElectrochemMetal.Get("Ag"), magnesiumM = ElectrochemMetal.Get("Mg"), ironM = ElectrochemMetal.Get("Fe");
            Prop Beaker(double x) { var b = Scene.Add("CellBeaker", x); b.Liquid.Volume = 330; b.Tap = "play"; return b; }
            Prop Strip(double x, ElectrochemMetal m) { var s = Scene.Add("RedoxStrip", x - 0.12, 0.09, 0.05); s.Turn = new V3(0, 0, -10); s.Scale = 0.95; s["Metal"].Colour = m.Colour; s["Coat"].Visible = s["Needles"].Visible = false; return s; }

            double a = Place[0]; silverNitrate = Beaker(a - 0.75); copper = Strip(a - 0.75, copperM);
            Scene.Label("copper strip", a - 0.62, 1.72, 0, 0.12); Scene.Label("AgNO₃(aq)", a - 0.75, -0.02, -0.75, 0.14);
            first = new ElectrochemLens(Scene, new V3(a + 0.65, 1.05, 0), new V3(a - 0.72, 0.4, 0), -1, 1.15) { Metal = copperM.Colour, Title = "surface of the copper" };
            var join = ElectrochemChange.Join(silver); join.Joined = "F1F3F4"; first.Changes = new[] { ElectrochemChange.Leave(copperM), join };

            acid[0] = Beaker(-1); acid[1] = Beaker(1); magnesium = Strip(-1, magnesiumM); copper2 = Strip(1, copperM);
            Scene.Label("Mg in HCl(aq)", -1, -0.02, -0.75, 0.14); Scene.Label("Cu in HCl(aq)", 1, -0.02, -0.75, 0.14);
            mg = new ElectrochemLens(Scene, new V3(-1, 2.6, 0.3), new V3(-1, 0.5, 0), -1) { Metal = magnesiumM.Colour, Title = "surface of the magnesium", Changes = new[] { ElectrochemChange.Leave(magnesiumM), ElectrochemChange.IonsToHydrogen() } };
            cu = new ElectrochemLens(Scene, new V3(1, 2.6, 0.3), new V3(1, 0.5, 0), -1) { Metal = copperM.Colour, Title = "surface of the copper" };
            gas = Scene.Emit(new Emitter { At = new V3(-0.98, 0.15, 0.02), Size = 0.017, Life = 1.7, Spread = 0.08, Speed = new V3(0, 0.42, 0), Ceiling = 0.68, Alpha = 0.85 });

            double c = Place[2]; ironCan = Scene.Add("ElectrochemCan", c - 1); copperCan = Scene.Add("ElectrochemCan", c + 1);
            foreach (var (can, m) in new[] { (ironCan, ironM), (copperCan, copperM) }) { can.Liquid.Volume = 380; can["Can"].Colour = can["Lid"].Colour = m.Colour; }
            Scene.Label("iron can", c - 1, -0.02, -0.75, 0.14); Scene.Label("copper can", c + 1, -0.02, -0.75, 0.14); Scene.Label(y.Ion + "(aq)", c, 0.55, -0.4, 0.14);
            iron = new ElectrochemLens(Scene, new V3(c - 1, 2.45, 0.3), new V3(c - 0.8, 0.5, 0.35), 1) { Metal = ironM.Colour, Title = "inside wall, iron" };
            var plate = ElectrochemChange.Join(y); plate.Joined = Mix(y.Colour, "FFFFFF", 0.35); iron.Changes = new[] { ElectrochemChange.Leave(ironM), plate };
            still = new ElectrochemLens(Scene, new V3(c + 1, 2.45, 0.3), new V3(c + 1.2, 0.5, 0.35), 1) { Metal = copperM.Colour, Title = "inside wall, copper" };

            view = Choice("view", "Look at", new[] { "Experiment 1", "Experiment 2", "Experiment 3" }, () =>
            {
                See();
                Message = view.Index == 0 ? "Experiment 1: a copper strip in silver nitrate solution." : view.Index == 1 ? "Experiment 2: magnesium and copper in dilute hydrochloric acid." : can.Closed ? "Experiment 3: press Play to see what happens in the two cans." : "Experiment 3: the cans stay closed until you have chosen one in question 1.3.";
            });
            Ask();
            Timeline(End30, 3, "min", 1);
            Look(0);
            Message = "Press Play and watch the copper strip and the solution. Then look at the other experiments.";
        }

        void Look(int i) { view.Index = i; See(); }
        void See()
        {
            double x = Place[view.Index];
            if (view.Index == 0) Scene.Look(x - 0.12, 0.88, 0, 5.2, 0, 7); else Scene.Look(x, 1.5, 0, 6.9, 0, 7);
        }

        protected override void Pose(double dt)
        {
            Scene.Dots.Clear();
            bool live = Playing; double p = Now / End30;
            // 1. Copper goes into solution and silver crystals grow.
            double cover = 1 - Math.Exp(-p * 5);
            silverNitrate.Liquid.Colour = Mix("DCECF4", "5FAEE6", cover); silverNitrate.Liquid.Alpha = 0.3 + 0.3 * cover;
            copper["Coat"].Visible = copper["Needles"].Visible = p > 0.01;
            copper["Coat"].Scale = new V3(0.95 + 0.15 * p, 0.8, 0.7 + 0.9 * p); copper["Coat"].Colour = Mix("9A7B66", "8E949A", cover);
            copper["Needles"].Scale = new V3(0.8 + 0.6 * p, 0.8, 0.6 + 2.2 * p); copper["Needles"].Colour = "D5DADF";
            // 2. Magnesium gets thinner in the acid.
            magnesium["Metal"].Scale = new V3(1 - 0.6 * p, 1, 1 - 0.4 * p); gas.Rate = live ? 30 * (1 - 0.6 * p) : 0;
            // 3. The cans stay covered until the learner has decided.
            bool open = can.Closed; double eaten = open ? p : 0;
            foreach (var x in new[] { ironCan, copperCan }) { x["Lid"].Visible = x["Cover"].Visible = !open; x["Coat"].Visible = x["Pits"].Visible = false; x.Liquid.Colour = y.Solution; x.Liquid.Alpha = y.Symbol == "Ni" ? 0.36 : 0.2; }
            ironCan["Coat"].Visible = eaten > 0.02; ironCan["Coat"].Colour = Mix(ElectrochemMetal.Get("Fe").Colour, y.Symbol == "Ni" ? "C9C3AE" : y.Symbol == "Sn" ? "DFE1E1" : "3F454D", Math.Min(1, eaten * 3)); ironCan["Pits"].Visible = eaten > 0.4;
            ironCan.Liquid.Colour = Mix(y.Solution, "BFDDB4", eaten);

            void Window(ElectrochemLens lens, int at, bool moves, bool electrons, params (string, double, int)[] ions)
            {
                lens.Visible = view.Index == at && (at < 2 || open); lens.Moving = live && moves; lens.Hidden = !moves; lens.Electrons = electrons; lens.Waiting.Clear(); lens.Waiting.AddRange(ions); lens.Draw(dt);
            }
            int gone = (int)Math.Round(4 * cover); string blueDot = ElectrochemMetal.Get("Cu").Dot;
            Window(first, 0, blue.Closed, blue.Closed, (ElectrochemMetal.Get("Ag").Dot, 0.08, 6 - gone), (blueDot, 0.075, blue.Closed ? gone : 0));
            Window(mg, 1, true, acidQ.Closed, (ElectrochemChange.Hydrogen, 0.06, 6)); Window(cu, 1, false, false, (ElectrochemChange.Hydrogen, 0.06, 8));
            Window(iron, 2, true, true, (y.Dot, 0.075, 6)); Window(still, 2, false, false, (y.Dot, 0.075, 7));
        }

        void Ask()
        {
            string Y = y.Symbol, ion = y.Ion;
            double emf = y.Potential - 0.80;
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Another observation", Marks = 1, Ask = "Experiment 1: what else can you see, besides the blue solution?",
                Options = new[] { "A silver-grey solid forms on the copper strip", "The copper strip becomes thicker with copper", "Bubbles of hydrogen form", "Red-brown rust forms on the strip" }, Why = "Silver ions become silver atoms. They form crystals on the strip, while the copper itself is slowly eaten away.",
                Show = Run(() => 0, () => End30, "Watch the surface of the strip. You can go closer with your fingers or the mouse wheel.", () => Look(0))
            });
            Questions.Add(new Question
            {
                Number = "1.1.2", Concept = "The oxidising agent", Marks = 1, Ask = "Experiment 1: write down the formula of the oxidising agent.",
                Options = new[] { "Ag⁺", "Cu", "Cu²⁺", "NO₃⁻", "Ag" }, Why = "Ag⁺ ions gain electrons from copper. They are reduced, so they are the oxidising agent."
            });
            Questions.Add(blue = new Question
            {
                Number = "1.1.3", Concept = "Why the solution turns blue", Marks = 3, Ask = "Experiment 1: explain why the solution turns blue, in terms of the relative strengths of the oxidising agents.",
                Options = new[] { "Ag⁺ is a stronger oxidising agent than Cu²⁺, and it oxidises Cu to Cu²⁺", "Cu²⁺ is a stronger oxidising agent than Ag⁺, and it oxidises Ag to Ag⁺", "Ag⁺ is a stronger oxidising agent than Cu²⁺, and it reduces Cu to Cu²⁺", "Cu is a stronger oxidising agent than Ag, and it oxidises Ag⁺ to Ag" },
                Why = "Copper atoms lose electrons to silver ions and go into the solution. Cu²⁺ ions make the solution blue.",
                Slips =
                {
                    new Slip { Option = 1, Code = "oxidising-strength", Help = "Oxidising agents are on the left of ⇌. The one with the higher E° is stronger." }, new Slip { Option = 2, Code = "oxidise-or-reduce", Help = "Copper goes from Cu to Cu²⁺. Is that a gain or a loss of electrons?" },
                    new Slip { Option = 3, Code = "metal-as-oxidising-agent", Help = "A metal can only lose electrons. Can it be an oxidising agent?" }
                },
                Show = Run(() => 0, () => End30, "Something from the strip makes the solution blue. Find Ag⁺ and Cu²⁺ on the table. Which one takes electrons more easily?", () => Look(0)),
                Prove = Run(() => 0, () => End30, "In the window, a copper atom leaves its electrons behind. Silver ions take them and become silver atoms.", () => Look(0))
            });
            Questions.Add(new Question
            {
                Number = "1.1.4", Concept = "Net ionic equation", Marks = 3, Ask = "Experiment 1: choose the balanced net ionic equation.",
                Options = new[] { "Cu + 2Ag⁺ → Cu²⁺ + 2Ag", "Cu + Ag⁺ → Cu²⁺ + Ag", "Cu²⁺ + 2Ag → Cu + 2Ag⁺", "Cu + 2Ag⁺ + 2e⁻ → Cu²⁺ + 2Ag + 2e⁻" },
                Why = "Cu → Cu²⁺ + 2e⁻ and 2Ag⁺ + 2e⁻ → 2Ag. The two electrons cancel.",
                Slips =
                {
                    new Slip { Option = 1, Code = "charge-not-balanced", Help = "Count the charges: +1 on the left and +2 on the right." }, new Slip { Option = 2, Code = "reaction-reversed", Help = "Which metal is there at the start?" },
                    new Slip { Option = 3, Code = "electrons-not-cancelled", Help = "The net equation must not show any electrons." }
                },
                Show = Freeze(() => 0, "Which particles are there before the reaction: atoms of which metal, and ions of which metal?", () => Look(0))
            });
            Questions.Add(acidQ = new Question
            {
                Number = "1.2", Concept = "Copper and acid", Marks = 2, Ask = "Experiment 2: explain why copper does not react with dilute hydrochloric acid, in terms of the relative strengths of the reducing agents.",
                Options = new[] { "Cu is a weaker reducing agent than H₂, so it cannot reduce H⁺ ions", "Cu is a stronger reducing agent than H₂, so it cannot reduce H⁺ ions", "Cu is a weaker reducing agent than Cl⁻, so it cannot reduce Cl⁻ ions", "Cu is a weaker reducing agent than Mg, so magnesium protects it" },
                Why = "Copper has a higher E° than hydrogen, so it does not give its electrons to H⁺ ions. Magnesium is a stronger reducing agent than H₂, and it reduces H⁺ to H₂.",
                Slips = { new Slip { Option = 1, Code = "reducing-strength", Help = "The stronger reducing agent has the lower E°. Compare +0,34 V with 0,00 V." }, new Slip { Option = 2, Code = "wrong-pair", Help = "Which ions in the acid would have to gain electrons?" }, new Slip { Option = 3, Code = "wrong-pair", Help = "The two strips are in different beakers. Compare copper with the substance that would form." } },
                Show = Run(() => 0, () => End30, "Compare the two strips and the two windows. What would H⁺ ions need before they can become H₂?", () => Look(1)),
                Prove = Run(() => 0, () => End30, "Magnesium gives its electrons to H⁺ ions. Copper keeps its electrons, so nothing happens.", () => Look(1))
            });
            Questions.Add(can = new Question
            {
                Number = "1.3", Concept = "Choosing a can", Marks = 4, Ask = $"Experiment 3: which can is suitable for the solution with {ion} ions? Choose the full explanation.",
                Options = new[]
                {
                    $"Copper: Cu is a weaker reducing agent than {Y} and will not reduce {ion}. Fe is stronger than {Y} and will reduce {ion}", $"Iron: Fe is a weaker reducing agent than {Y} and will not reduce {ion}. Cu is stronger than {Y} and will reduce {ion}",
                    $"Iron: Fe is a stronger reducing agent than {Y}, so {ion} cannot react with it", $"Copper: Cu is a stronger reducing agent than {Y} and will not be oxidised by {ion}"
                },
                Why = $"Iron would reduce the {ion} ions: Fe + {ion} → Fe²⁺ + {Y}. The wall of the iron can would be eaten away.",
                Slips =
                {
                    new Slip { Option = 1, Code = "reducing-strength", Help = "The stronger reducing agent has the lower E°. Put Fe, " + Y + " and Cu in order." }, new Slip { Option = 2, Code = "strong-means-safe", Help = "A stronger reducing agent loses electrons more easily. Is that good for a can?" },
                    new Slip { Option = 3, Code = "reducing-strength", Help = $"Compare the E° values of copper and {y.Name}. Which one is the stronger reducing agent?" }
                },
                Show = Freeze(() => 0, $"The cans stay closed until you decide. For each can, ask: can this metal give its electrons to {ion}?", () => Look(2)),
                Prove = Run(() => 0, () => End30, $"The iron wall is eaten away, and a layer of {y.Name} forms on it. The copper can stays the same.", () => Look(2))
            });
            Questions.Add(new Question
            {
                Number = "1.4.1", Concept = "E° of a reaction", Marks = 4, Unit = "V", Within = 0, WithinAmount = 0.0051, Ask = $"A silver spoon falls into the solution with {ion} ions. Calculate E°<sub>cell</sub> for this reaction: 2Ag(s) + {ion}(aq) → 2Ag⁺(aq) + {Y}(s).",
                Answer = () => emf,
                Slips =
                {
                    new Slip { Code = "sign-forced", Value = () => -emf, Help = $"Use the reaction as it is written. Which substance is reduced: Ag or {ion}?" }, new Slip { Code = "sign-lost", Value = () => 0.80 + y.Potential, Help = "Subtract the potential of the substance that is oxidised." },
                    new Slip { Code = "potential-doubled", Value = () => y.Potential - 1.6, Help = "Never multiply a reduction potential, even when the equation has 2Ag." }
                },
                Working = () => new[] { $"{ion} is reduced and Ag is oxidised.", "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", $"= {Redox.Fixed(y.Potential, 2)} − (0,80)", $"= {Redox.Fixed(emf, 2)} V" }
            });
            Questions.Add(new Question
            {
                Number = "1.4.2", Concept = "Spontaneous or not", Marks = 1, Ask = "Is the reaction in question 1.4.1 spontaneous?", KeepOrder = true,
                Options = new[] { "Yes, because E°<sub>cell</sub> is positive", "Yes, because E°<sub>cell</sub> is negative", "No, because E°<sub>cell</sub> is positive", "No, because E°<sub>cell</sub> is negative" }, Right = 3,
                Why = "A reaction is spontaneous under standard conditions only when E°cell is positive. The silver spoon does not react."
            });
        }
    }
}
