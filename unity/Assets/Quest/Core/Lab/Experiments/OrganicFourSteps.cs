using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// "Four steps to full marks": explain a difference in boiling point or vapour pressure as the marking guidelines want it.
    /// First say what changed between the molecules. Then build the answer from word cards: structure, strength of the
    /// intermolecular forces, energy to overcome them, and the property. Every wrong card says why it costs a mark.
    /// </summary>
    public class OrganicFourSteps : OrganicExperiment
    {
        public enum Change { Chain, Branches, Group, Sites }
        class Set { public string[] Names; public int Best; public Change What; }
        static Set S(Change what, int best, params string[] names) => new Set { Names = names, Best = best, What = what };
        // The first name is not always the one with the strongest forces: Best says which one it is.
        static readonly Set[] Sets =
        {
            S(Change.Chain, 1, "butane", "pentane"), S(Change.Chain, 0, "hexane", "pentane"), S(Change.Chain, 1, "propan-1-ol", "butan-1-ol"), S(Change.Chain, 0, "pentanal", "butanal"), S(Change.Chain, 1, "propanoic acid", "butanoic acid"),
            S(Change.Branches, 0, "pentane", "2-methylbutane", "2,2-dimethylpropane"), S(Change.Branches, 1, "2-methylpentane", "hexane"), S(Change.Branches, 0, "butan-1-ol", "2-methylpropan-2-ol"), S(Change.Branches, 1, "3-methylbutanal", "pentanal"),
            S(Change.Group, 2, "butane", "propanal", "propan-1-ol"), S(Change.Group, 1, "propanal", "propan-1-ol"), S(Change.Group, 0, "propan-1-ol", "butane"), S(Change.Group, 1, "butane", "propanal"),
            S(Change.Sites, 0, "ethanoic acid", "propan-1-ol")
        };
        static readonly string[] Changes = { "The length of the chain", "The number of branches", "The functional group", "The number of sites for hydrogen bonds" };
        static readonly string[] Steps = { "1. Structure", "2. Strength of the forces", "3. Energy", "4. The property" };
        // Help fades: the full question of each step, then only its name, then nothing but its number.
        static readonly string[] Prompts = { "1. Structure: compare the chain, the branches or the strongest force", "2. Strength: whose intermolecular forces are stronger?", "3. Energy: who needs more energy to overcome them?", "4. The property: the boiling point or the vapour pressure" };
        public static string StepLabel(int round, int k) => round < 3 ? Prompts[k] : round < 6 ? Steps[k] : $"Step {k + 1}";
        /// <summary>Boiling points in °C at sea level, from data tables, rounded to whole degrees.</summary>
        public static readonly Dictionary<string, double> Boils = new Dictionary<string, double>
        {
            ["methane"] = -162, ["ethane"] = -89, ["propane"] = -42, ["butane"] = -1, ["pentane"] = 36, ["hexane"] = 69, ["heptane"] = 98, ["octane"] = 126,
            ["2-methylbutane"] = 28, ["2,2-dimethylpropane"] = 10, ["2-methylpentane"] = 60, ["2-methylpropan-2-ol"] = 82,
            ["methanol"] = 65, ["ethanol"] = 78, ["propan-1-ol"] = 97, ["butan-1-ol"] = 117,
            ["propanal"] = 48, ["butanal"] = 75, ["pentanal"] = 103, ["3-methylbutanal"] = 93,
            ["ethanoic acid"] = 118, ["propanoic acid"] = 141, ["butanoic acid"] = 164
        };

        class Round { public Set Set; public bool Pressure; public string[][] Cards; public int[] Right; public Dictionary<(int, int), string> Why = new Dictionary<(int, int), string>(); public bool Done; }
        readonly List<Round> rounds = new List<Round>(); Round now; int at; double clock;
        readonly OrganicModel[] models = new OrganicModel[3]; readonly Sign[] names = new Sign[3], forces = new Sign[3], states = new Sign[3]; readonly double[] rise = new double[3]; Sign heading;
        LabChoice what; LabSlider heat; readonly LabChoice[] steps = new LabChoice[4];

        public override string Id => "organic-four-steps";
        public override string Title => "Four steps to full marks: explain a boiling point";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Learn the four steps that earn the marks when you explain a difference in boiling point, melting point or vapour pressure.";
        public override string[] Method => new[]
        {
            "Look at the molecules. Say what changed between them, and what stayed the same.",
            "Step 1, structure: the chain, the branches, or the strongest force in each compound.",
            "Step 2, strength: whose intermolecular forces are stronger, or the strongest of three?",
            "Step 3, energy: who needs more energy to OVERCOME the intermolecular forces? Never write that bonds break.",
            "Step 4, the property: the higher boiling point, or the lower vapour pressure.",
            "Check your answer. Each step gets a mark, as in the marking guidelines."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The chain, the branches or the functional group"), ("Dependent", "The boiling point or the vapour pressure"), ("Controlled", "The other parts of the molecules, such as the number of C atoms or the molecular mass") };
        public override string[] Safety => new[] { "Most of these compounds burn easily. Heat them in a water bath, never over a flame." };
        public override string Model => "The models show one molecule of each compound. The forces between molecules are drawn as words, not to scale.";
        public override string[] DataSheet => new[] { "Boiling point: the temperature at which the vapour pressure of a substance equals the atmospheric pressure", "Vapour pressure: the pressure of a vapour in equilibrium with its liquid in a closed system", "Hydrogen bonds > dipole–dipole forces > London forces, for molecules of about the same size" };

        static string Force(string name) { var s = OrganicPassports.SeriesOf(name); return s == OrganicPassports.Series.Alcohol || s == OrganicPassports.Series.CarboxylicAcid ? "hydrogen bonds" : s == OrganicPassports.Series.Alkane || s == OrganicPassports.Series.Alkene ? "London forces" : "dipole–dipole forces"; }

        Round Make(Set set, bool pressure)
        {
            var r = new Round { Set = set, Pressure = pressure, Cards = new string[4][], Right = new int[4] }; bool three = set.Names.Length == 3; string x = set.Names[set.Best], er = three ? "strongest" : "stronger";
            string other = three ? "the others" : set.Names[1 - set.Best];
            var cards = new List<(string text, string why)>[4];
            // Step 1: structure
            var one = new List<(string, string)>();
            switch (set.What)
            {
                case Change.Chain: one.Add(($"{x} has the longer chain, so it has a larger surface area", null)); one.Add(($"{x} has the shorter chain, so it has a larger surface area", "A longer chain gives a larger surface area, and more places where the molecules touch.")); one.Add(($"{x} has more branches", "The molecules have no branches here. What changed is the length of the chain.")); one.Add(($"{x} has stronger bonds between its atoms", "The bonds inside a molecule don't change when it boils. Compare the chain.")); break;
                case Change.Branches: one.Add(($"{x} has {(three ? "no" : "fewer")} branches: its chain is longer, with a larger surface area", null)); one.Add(($"{x} has more branches, so its surface area is larger", "Branches make a molecule more compact, like a ball, with a smaller surface area.")); one.Add(($"{x} has a different functional group", "Both are in the same homologous series. What changed is the branches.")); one.Add(($"{x} has a higher molecular mass", "These compounds are isomers. Their molecular mass is the same.")); break;
                case Change.Group:
                    one.Add((string.Join("; ", set.Names.Select(n => $"{n}: {Force(n)}")), null));
                    one.Add((string.Join("; ", set.Names.Select((n, i) => $"{n}: {Force(set.Names[(i + 1) % set.Names.Length])}")), "Name the strongest force of each compound from its functional group: –OH gives hydrogen bonds, C=O gives dipole–dipole forces, and an alkane has only London forces."));
                    one.Add((string.Join("; ", set.Names.Select(n => $"{n}: London forces only")), "All molecules have London forces, but the question is about the STRONGEST force of each compound."));
                    one.Add(($"{x} has a longer chain", "The chains are about the same size. What changed is the functional group.")); break;
                default: one.Add(($"{x} has two sites for hydrogen bonds; {other} has one", null)); one.Add(($"{x} has one site for hydrogen bonds; {other} has two", "A –COOH group has two places where hydrogen bonds form: the C=O and the –OH.")); one.Add(($"{x} has dipole–dipole forces; {other} has hydrogen bonds", "Both compounds have an –OH group, so both have hydrogen bonds. Count the sites.")); one.Add(($"{x} has a longer chain", "Both have about the same size. Count the sites for hydrogen bonds.")); break;
            }
            cards[0] = one;
            string F = set.What == Change.Group || set.What == Change.Sites ? "intermolecular forces" : "London forces";
            cards[1] = new List<(string, string)> { ($"The {F} in {x} are {er}", null), ($"The bonds in {x} are {er}", "Boiling doesn't break bonds inside molecules. Say intermolecular forces: this costs a mark every year."), ($"The {x} molecules are {er}", "The FORCES between the molecules are stronger, not the molecules."), ($"The {F} in {x} are {(three ? "weakest" : "weaker")}", "Look at step 1 again. Which compound has the larger surface area or the stronger kind of force?") };
            if (three) cards[1][3] = ($"The {F} in {x} are stronger", "There are three compounds. Use the word strongest.");
            cards[2] = new List<(string, string)> { ($"More energy is needed to overcome the intermolecular forces in {x}", null), ($"More energy is needed to break the bonds in {x}", "Say overcome the intermolecular forces. Writing that bonds break costs the mark."), ($"Less energy is needed to overcome the intermolecular forces in {x}", "Stronger forces need more energy, not less."), ($"{x} has more energy", "The energy is what must be added to overcome the forces. Say that more energy is needed.") };
            string high = three ? "highest" : "higher", low = three ? "lowest" : "lower";
            cards[3] = pressure ? new List<(string, string)> { ($"So {x} has the {low} vapour pressure", null), ($"So {x} has the {high} vapour pressure", "Stronger forces mean fewer molecules escape into the vapour, so the vapour pressure is lower."), ($"So {x} has the {high} boiling point", "The question asks about the vapour pressure. Answer what is asked."), ($"So {x} evaporates faster", "Stronger forces make a liquid evaporate more slowly.") }
                : new List<(string, string)> { ($"So {x} has the {high} boiling point", null), ($"So {x} has the {low} boiling point", "More energy is needed to make it boil, so its boiling point is higher."), ($"So {x} has the {low} vapour pressure", "The question asks about the boiling point. Answer what is asked."), ($"So {x} boils faster", "The question is about the temperature at which it boils, not about time.") };
            for (int k = 0; k < 4; k++)
            {
                var all = cards[k].Take(4).OrderBy(_ => Random.Next()).ToList(); r.Cards[k] = all.Select(c => c.text).ToArray(); r.Right[k] = all.FindIndex(c => c.why == null);
                for (int i = 0; i < all.Count; i++) if (all[i].why != null) r.Why[(k, i)] = all[i].why;
            }
            return r;
        }

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.65, 0, 15, 0, 4);
            OrganicArt.Card(Scene, 0, 1.75, 0, 10, 4.1);
            for (int i = 0; i < 3; i++) { models[i] = new OrganicModel(Scene, 0.55); names[i] = Scene.Label("", 0, 0, -0.4, 0.3); forces[i] = Scene.Label("", 0, 0, -0.4, 0.24, "1D4ED8"); states[i] = Scene.Label("", 0, 0, -0.4, 0.22, "B45309"); }
            heading = Scene.Label("", 0, 3.4, -0.4, 0.26, "334155");
            what = Choice("what", "What changed between them?", Changes); what.Visible = () => !now.Done;
            heat = Slider("heat", "See it: heat the liquids to", -170, 170, 1, 25, "°C", Heated);
            for (int k = 0; k < 4; k++) { steps[k] = Choice("step" + (k + 1), Steps[k], new[] { "" }); steps[k].Visible = () => !now.Done; }
            var check = Button("check", "Check my answer", Check, true); check.Visible = () => !now.Done;
            Button("next", "Next question", Next, true).Visible = () => now.Done;
            Table.Columns = new[] { new Column("Compounds"), new Column("What changed"), new Column("Strongest forces") }; Table.Needed = 3; Table.MaxRows = 30;
            var order = Sets.OrderBy(_ => Random.Next()).ToList(); for (int i = 0; i < order.Count; i++) rounds.Add(Make(order[i], i % 3 == 2));
            Open(0); Ask(); Data();
        }

        void Open(int i)
        {
            at = i; now = rounds[i]; what.Index = -1;
            for (int k = 0; k < 4; k++) { steps[k].Options = now.Cards[k]; steps[k].Index = -1; steps[k].Enabled = () => true; steps[k].Label = StepLabel(i, k); }
            for (int k = 0; k < 3; k++) rise[k] = 0;
            what.Enabled = () => true;
            string prop = now.Pressure ? "vapour pressure" : "boiling point";
            heading.Text = now.Set.Names.Length == 3 ? $"Explain the difference in {prop} of these three compounds." : $"Explain the difference in {prop}.";
            Message = $"Question {i + 1}: explain the difference in {prop} between {string.Join(", ", now.Set.Names.Take(now.Set.Names.Length - 1))} and {now.Set.Names.Last()}. First say what changed."
                + (i == 3 ? " Less help now: the steps show only their names." : i == 6 ? " No help now: the steps show only their numbers, as on an empty exam page." : "");
        }

        void Next() => Open((at + 1) % rounds.Count);

        /// <summary>See it: the liquid with the weaker intermolecular forces boils first, because less energy overcomes them.</summary>
        void Heated()
        {
            double t = heat.Value; var gas = now.Set.Names.Where(n => Boils[n] <= t).ToArray(); var liquid = now.Set.Names.Where(n => Boils[n] > t).ToArray();
            Message = gas.Length == 0 ? $"At {Num(t, 0)} °C every compound is still a liquid. Heat them more."
                : liquid.Length == 0 ? $"At {Num(t, 0)} °C every compound has boiled: all their intermolecular forces are overcome."
                : $"At {Num(t, 0)} °C, {string.Join(" and ", gas)} {(gas.Length == 1 ? "has" : "have")} boiled, but {string.Join(" and ", liquid)} {(liquid.Length == 1 ? "is" : "are")} still liquid. {(liquid.Length == 1 ? "Its" : "Their")} intermolecular forces need more energy to overcome.";
        }

        void Check()
        {
            if (what.Index < 0 || steps.Any(s => s.Index < 0)) { Message = "Say what changed, and choose a card for each of the four steps."; return; }
            if (what.Index != (int)now.Set.What) { Message = now.Set.What == Change.Group ? "The molecules are about the same size, but they belong to different series. What is different?" : now.Set.What == Change.Sites ? "Both have hydrogen bonds. Look at how many places each molecule has for them." : "Both compounds are in the same series. Compare their chains."; return; }
            what.Enabled = () => false; int marks = 0; string first = null;
            for (int k = 0; k < 4; k++)
            {
                if (steps[k].Index == now.Right[k]) { marks++; steps[k].Enabled = () => false; continue; }
                if (first == null) first = $"{Steps[k]} costs a mark: {now.Why[(k, steps[k].Index)]}";
            }
            if (marks == 4) { now.Done = true; Message = "Four steps, four marks. This is the answer that the marking guidelines want. Record it, then try the next question."; return; }
            Message = $"{marks} of 4 marks. {first}";
        }

        protected override Cell[] Measure()
        {
            if (!now.Done) { Message = "Get all four marks first."; return null; }
            string list = string.Join(", ", now.Set.Names); if (Table.Rows.Any(r => r[0].Text == list)) { Message = "This one is recorded already. Go on to the next question."; return null; }
            Message = "Recorded. Go on to the next question.";
            return new Cell[] { list, Changes[(int)now.Set.What], now.Set.Names[now.Set.Best] };
        }

        protected override void Tick(double dt)
        {
            clock += dt; int n = now.Set.Names.Length; var turn = new V3(-12, 26 * Math.Sin(clock * 0.55), 0); bool named = what.Index == (int)now.Set.What && !what.Enabled();
            for (int i = 0; i < 3; i++)
            {
                bool on = i < n; models[i].Visible = names[i].Visible = states[i].Visible = on; forces[i].Visible = on && (named || now.Done) && now.Set.What == Change.Group; if (!on) continue;
                double x = n == 2 ? (i == 0 ? -2.4 : 2.4) : (i - 1) * 3.2; var s = OrganicNames.Get(now.Set.Names[i]);
                models[i].Show(s, null, s.Group); double size = Math.Min((n == 2 ? 4.2 : 3.0) / (s.Long + 0.9), 2.4 / (s.Tall + 0.4)) / models[i].Scale; models[i].Put(new V3(x, 5.4, 0), turn, Math.Min(1, size));
                names[i].Text = now.Set.Names[i]; names[i].At = new V3(x, 2.4, -0.4); forces[i].Text = Force(now.Set.Names[i]); forces[i].At = new V3(x, 1.8, -0.4);
                // A boiled compound floats up: its molecules are pulled apart.
                bool boiled = Boils[now.Set.Names[i]] <= heat.Value; rise[i] = Ease(rise[i], boiled ? 0.9 : 0, 3, dt);
                if (rise[i] > 0.01) models[i].Put(new V3(x + 0.12 * Math.Sin(clock * 7 + i), 5.4 + rise[i], 0), turn, Math.Min(1, size));
                states[i].Visible = true; states[i].Text = boiled ? "gas" : "liquid"; states[i].At = new V3(x, 1.25, -0.4);
            }
            heading.At = new V3(0, 3.4, -0.4);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Mark somebody else's answer", Marks = 2, IsSolution = true, Right = 2, Ask = "Thandi explains why pentane has a higher boiling point than butane. Which line of her answer costs a mark?",
                Options = new[] { "Pentane has a longer chain, so it has a larger surface area.", "The London forces between pentane molecules are stronger.", "More energy is needed to break the bonds in pentane.", "So pentane has the higher boiling point." },
                Why = "Boiling doesn't break the bonds inside molecules. The right line is: more energy is needed to overcome the intermolecular forces between pentane molecules.",
                Slips = { new Slip { Option = 0, Code = "chain-line", Help = "A longer chain does give a larger surface area. Read the other lines again." }, new Slip { Option = 3, Code = "property-line", Help = "That conclusion is right. Which line uses a word that markers don't accept?" } }
            });
            Ask("Boiling point", 2, "Which is the definition of BOILING POINT?", "The marking guidelines want the vapour pressure and the atmospheric pressure in the definition.",
                "The temperature at which the vapour pressure of a substance equals the atmospheric pressure", ("The temperature at which a liquid starts to form bubbles", "bubbles", "That is what you see. The definition is about the vapour pressure."), ("The temperature at which all the bonds in a liquid break", "bonds-break", "No bonds break when a liquid boils."), ("The temperature at which a solid becomes a liquid", "melting", "That is the melting point."));
            Ask("Vapour pressure and boiling point", 2, "Compound P has a higher vapour pressure than compound Q at 25 °C. Which statement is TRUE?", "A higher vapour pressure means weaker intermolecular forces, so less energy is needed and the boiling point is lower.",
                "P has the lower boiling point", ("P has the higher boiling point", "vp-bp-same", "Weaker forces let more molecules escape into the vapour. Do they also need more energy to boil?"), ("P has the stronger intermolecular forces", "vp-forces", "More molecules escape from a liquid with weaker forces."), ("P and Q have the same boiling point", "", ""));
            Ask("The strongest of three", 2, "Butane, propanal and propan-1-ol have about the same molecular mass. Which has the HIGHEST boiling point?", "Propan-1-ol has hydrogen bonds, propanal dipole–dipole forces and butane only London forces. The strongest forces need the most energy to overcome.",
                "Propan-1-ol", ("Propanal", "dipole-strongest", "Propanal has dipole–dipole forces. Which compound has an –OH group?"), ("Butane", "longest-chain", "Butane has the most C atoms in its chain, but only London forces."));
            Ask("A fair comparison", 2, "A learner compares the boiling points of butan-1-ol and 2-methylpropan-2-ol. What is the CONTROLLED variable?", "Both are alcohols with the formula C₄H₁₀O, so the molecular mass and the functional group stay the same. Only the branches change.",
                "The molecular mass", ("The boiling point", "dependent", "That is what is measured: the dependent variable."), ("The number of branches", "independent", "That is what changes: the independent variable."), ("The intermolecular forces", "forces-controlled", "The strength of the forces changes with the branches."));
        }

        /// <summary>The data round: the short questions that go with a table of boiling points.</summary>
        void Data()
        {
            var four = new[] { "butane", "pentane", "hexane", "heptane" }; string table = string.Join("; ", four.Select(n => $"{n} {Num(Boils[n], 0)} °C"));
            Ask("Phase at room temperature", 1, $"The boiling points of four alkanes are: {table}. Which ONE is a GAS at 25 °C?", "Butane boils at −1 °C, below 25 °C, so at 25 °C it has boiled already: it is a gas.",
                "Butane", ("Heptane", "highest-for-gas", "Heptane boils at 98 °C. Is it a gas or a liquid at 25 °C?"), ("Pentane", "near-room", "Pentane boils at 36 °C, which is above 25 °C."), ("Hexane", "", ""));
            Ask("Independent variable", 1, $"A learner uses the table ({table}) to investigate a trend. What is the INDEPENDENT variable?", "The learner chooses the compounds, so the chain length is what changes on purpose. The boiling point is measured.",
                "The chain length, or the number of C atoms", ("The boiling point", "dependent-for-independent", "The boiling point is what is measured: the dependent variable."), ("The functional group", "controlled-for-independent", "All four are alkanes: the functional group stays the same."), ("The temperature of the room", "", ""));
            Ask("A conclusion from the data", 2, $"Which conclusion can be drawn from the table ({table})?", "As the chain gets longer, the boiling point increases. It is not directly proportional: the values don't double when the chain doubles, and butane boils below 0 °C.",
                "The boiling point increases as the chain length increases", ("The boiling point is directly proportional to the chain length", "directly-proportional", "Directly proportional means that doubling the chain doubles the boiling point. Does it?"), ("The boiling point decreases as the chain length increases", "trend-reversed", "Read the values from butane to heptane. Do they go up or down?"), ("The vapour pressure increases as the chain length increases", "vp-trend", "Stronger forces in longer chains mean that fewer molecules escape. Does the vapour pressure go up?"));
            Ask("Negative temperatures", 1, $"Ethane boils at {Num(Boils["ethane"], 0)} °C and propane at {Num(Boils["propane"], 0)} °C. Which has the LOWER boiling point?", "−89 °C is colder than −42 °C: on a number line it lies further below zero.",
                "Ethane", ("Propane", "negative-temperature", "89 is the larger number, but −89 °C is the colder temperature."));
            Ask("Another air pressure", 2, "Hexane boils at 69 °C at sea level. A learner boils it on a high mountain, where the air pressure is lower. How does its boiling point change?", "A liquid boils when its vapour pressure equals the pressure of the air. With less air pressure, a lower vapour pressure is enough, so it boils at a lower temperature.",
                "It is lower", ("It is higher", "pressure-higher", "With less air pressing down, does the vapour need more pressure, or less, to equal it?"), ("It stays the same", "pressure-ignored", "The boiling point is the temperature at which the vapour pressure equals the air pressure. What if the air pressure changes?"));
        }

        // ---- for the tests
        public string[] Compounds => now.Set.Names;
        public string Best => now.Set.Names[now.Set.Best];
        public string WhatChanged => Changes[(int)now.Set.What];
        public bool AboutPressure => now.Pressure;
        public int Count => rounds.Count;
    }
}
