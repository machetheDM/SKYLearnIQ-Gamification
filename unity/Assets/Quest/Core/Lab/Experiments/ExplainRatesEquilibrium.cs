using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The two explanations that come in every sitting of Paper 2 from June 2023 to November 2026: Le Chatelier in question 6
    /// (32 marks) and collision theory in question 5 (30 marks; docs/exam-scenarios/rates-equilibrium-subquestions.md). The marks
    /// go for the links of a chain, in order. The board builds the chain for any reaction and change, one link at a time, and the
    /// questions ask the learner to put the links together.
    /// </summary>
    public class ExplainRatesEquilibrium : Experiment
    {
        public class Reaction
        {
            public string Equation, Product, Reactant, Solid = ""; public bool Exo; public int GasLeft, GasRight;
        }
        public static readonly Reaction[] Reactions =
        {
            new Reaction { Equation = "N₂(g) + 3H₂(g) ⇌ 2NH₃(g)   ΔH < 0", Reactant = "N₂", Product = "NH₃", Exo = true, GasLeft = 4, GasRight = 2 },
            new Reaction { Equation = "2SO₂(g) + O₂(g) ⇌ 2SO₃(g)   ΔH < 0", Reactant = "O₂", Product = "SO₃", Exo = true, GasLeft = 3, GasRight = 2 },
            new Reaction { Equation = "N₂O₄(g) ⇌ 2NO₂(g)   ΔH > 0", Reactant = "N₂O₄", Product = "NO₂", Exo = false, GasLeft = 1, GasRight = 2 },
            new Reaction { Equation = "C(s) + CO₂(g) ⇌ 2CO(g)   ΔH > 0", Reactant = "CO₂", Product = "CO", Solid = "C", Exo = false, GasLeft = 1, GasRight = 2 },
            new Reaction { Equation = "H₂(g) + I₂(g) ⇌ 2HI(g)   ΔH < 0", Reactant = "H₂", Product = "HI", Exo = true, GasLeft = 2, GasRight = 2 }
        };
        public const int AddReactant = 0, RemoveProduct = 1, Hotter = 2, Cooler = 3, Squeeze = 4, Expand = 5, Catalyst = 6, AddSolid = 7;
        public static readonly string[] Changes = { "Add more of a reactant", "Remove some product", "Raise the temperature", "Lower the temperature", "Raise the pressure (smaller volume)", "Lower the pressure (larger volume)", "Add a catalyst", "Add more of the solid" };
        public const string Forward = "The forward reaction is favoured", Reverse = "The reverse reaction is favoured", Neither = "Neither reaction is favoured";

        /// <summary>The chain for one change: which reaction is favoured, why, and what happens to the product and to Kc.</summary>
        public class Chain { public string Favoured, Why, Product, Kc; public string[] Links; }
        public static Chain Explain(Reaction r, int change)
        {
            string Side(bool forward) => forward ? Forward : Reverse;
            Chain c(string fav, string why) => new Chain
            {
                Favoured = fav, Why = why,
                Product = fav == Forward ? "increases" : fav == Reverse ? "decreases" : "stays the same",
                Kc = (change == Hotter || change == Cooler) ? (fav == Forward ? "increases" : "decreases") : "stays the same"
            };
            Chain x;
            switch (change)
            {
                case AddReactant: x = c(Forward, $"to use up some of the added {r.Reactant}"); break;
                case RemoveProduct: x = c(Forward, $"to replace some of the {r.Product} that was removed"); break;
                case Hotter: x = c(Side(!r.Exo), $"the endothermic reaction is favoured, to absorb some of the heat"); break;
                case Cooler: x = c(Side(r.Exo), $"the exothermic reaction is favoured, to release heat"); break;
                case Squeeze: x = r.GasLeft == r.GasRight ? c(Neither, "both sides have the same number of gas molecules") : c(Side(r.GasRight < r.GasLeft), "the reaction that makes fewer gas molecules is favoured, to lower the pressure"); break;
                case Expand: x = r.GasLeft == r.GasRight ? c(Neither, "both sides have the same number of gas molecules") : c(Side(r.GasRight > r.GasLeft), "the reaction that makes more gas molecules is favoured, to raise the pressure"); break;
                case Catalyst: x = c(Neither, "a catalyst speeds up the forward and the reverse reaction equally"); break;
                default: x = c(Neither, "a solid is left out of Kc: adding it does not change any concentration"); break;
            }
            bool shift = x.Favoured != Neither;
            x.Links = new[]
            {
                $"The change: {Changes[change].ToLowerInvariant()}.",
                shift ? "By Le Chatelier's principle, the system reacts to oppose the change." : "The equilibrium is not disturbed.",
                $"{x.Favoured}: {x.Why}.",
                $"The amount of {r.Product} {x.Product}; Kc {x.Kc}."
            };
            return x;
        }
        public static bool Possible(Reaction r, int change) => change != AddSolid || r.Solid != "";

        // ---- collision theory
        public static readonly string[] Factors = { "Higher concentration", "Higher temperature", "Larger surface area", "A catalyst", "The rate falls as the reaction goes on" };
        public static readonly string[][] Collision =
        {
            new[] { "More particles per unit volume", "More collisions per unit time", "More effective collisions per unit time", "The rate increases" },
            new[] { "The particles have more kinetic energy", "More particles have enough energy (E ≥ Ea)", "More effective collisions per unit time", "The rate increases" },
            new[] { "More particles are exposed to the other reactant", "More collisions per unit time", "More effective collisions per unit time", "The rate increases" },
            new[] { "An alternative path with a lower activation energy", "More particles have enough energy (E ≥ Ea)", "More effective collisions per unit time", "The rate increases" },
            new[] { "The concentration of the reactant decreases", "Fewer particles per unit volume", "Fewer effective collisions per unit time", "The rate decreases" }
        };

        LabChoice mode, reaction, change, factor; int step; RatesEquilibriumBoard board; Sign head; readonly Sign[] links = new Sign[4];
        public int Mode => mode.Index; public int StepNow => step; public string Link(int i) => links[i].Text;

        public override string Id => "explain-rates-equilibrium";
        public override string Title => "Explain it: Le Chatelier and collision theory, link by link";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Build the two explanations that every Paper 2 asks: what a change does to an equilibrium and why, and why a factor changes the rate of a reaction. The marks go for the links, in order.";
        public override string[] Method => new[]
        {
            "Choose Le Chatelier or collision theory, then a reaction and a change, or a factor.",
            "Say the next link aloud, then press Next link to check it.",
            "Answer the questions: each puts the links of a chain in place."
        };
        public override string Model => "The wording is ours, with the words that the marking guidelines look for: favoured, oppose the change, effective collisions per unit time.";

        protected override void Build()
        {
            Scene.Look(0, 2.3, 0, 10.5, 0, 5);
            board = new RatesEquilibriumBoard(Scene, 0, 0.95, 0.9, 1.2, "", "").Table(); var legs = Scene.Shape("1E2630").Block(1.2, 0.95, 0.3); legs.At = new V3(0, 0.47, 0.95);
            head = board.Text("", 0, 2.0, 0.13, "1E3A8A"); head.Pixels = 12;
            for (int i = 0; i < 4; i++) { links[i] = board.Text("", 0, 1.55 - i * 0.33, 0.13, i == 3 ? "065F46" : "1E293B"); links[i].Pixels = 12; }
            mode = Choice("mode", "Explain", new[] { "Le Chatelier", "Collision theory" }, Fresh);
            reaction = Choice("reaction", "Reaction", Reactions.Select(r => r.Equation).ToArray(), Fresh); reaction.Visible = () => mode.Index == 0;
            change = Choice("change", "Change", Changes, Fresh); change.Visible = () => mode.Index == 0;
            factor = Choice("factor", "Factor", Factors, Fresh); factor.Visible = () => mode.Index == 1;
            var next = Button("next", "Next link", Next, true); next.Enabled = () => step < 4 && Valid; next.Text = () => step < 4 ? $"Next link ({step + 1} of 4)" : "The chain is complete";
            Read("Favoured", () => mode.Index == 1 || step < 3 || !Valid ? "–" : Explain(Reactions[reaction.Index], change.Index).Favoured);
            Fresh(); Ask();
        }

        bool Valid => mode.Index == 1 || Possible(Reactions[reaction.Index], change.Index);
        void Fresh() { step = 0; Draw(); Message = !Valid ? "This reaction has no solid. Choose another change." : "Say the first link aloud, then press Next link."; }
        void Next() { if (step >= 4 || !Valid) return; step++; Draw(); Message = Links()[step - 1]; }
        string[] Links() => mode.Index == 0 ? Explain(Reactions[reaction.Index], change.Index).Links : Collision[factor.Index].Select((l, i) => i == 0 ? l : "→ " + l).ToArray();
        void Draw()
        {
            head.Text = mode.Index == 0 ? Reactions[reaction.Index].Equation + "\n" + Changes[change.Index] : "Collision theory\n" + Factors[factor.Index];
            var l = Valid ? Links() : new string[4]; for (int i = 0; i < 4; i++) links[i].Text = step > i ? l[i] : "";
        }
        protected override void Tick(double dt) { }

        static Gap Way(string right, string help) => right == "stays the same" ? new Gap(right, "increases", "decreases") { Help = help } : new Gap(right, right == "increases" ? "decreases" : "increases", "stays the same") { Help = help };
        static Gap Fav(string right, string help) => new Gap(right, right == Forward ? Reverse : Forward, right == Neither ? Reverse : Neither) { Help = help };

        void Ask()
        {
            void Le(int r, int ch, string help)
            {
                var re = Reactions[r]; var x = Explain(re, ch); int rr = r, cc = ch;
                Questions.Add(new Question
                {
                    Concept = $"Le Chatelier: {Changes[ch].ToLowerInvariant()}", Marks = 3, KeepOrder = true, Show = () => { mode.Index = 0; reaction.Index = rr; change.Index = cc; Fresh(); },
                    Ask = $"The system {re.Equation} is at equilibrium in a closed container. {Changes[ch]}. Fill the gaps.",
                    Gaps = new Gaps
                    {
                        Heads = new[] { "Link", "Answer" },
                        Rows = new[] { "Which reaction is favoured | [0]", $"The amount of {re.Product} | [1]", "Kc | [2]" },
                        All = new[] { Fav(x.Favoured, help), Way(x.Product, "The favoured reaction decides whether more product forms."), Way(x.Kc, "Only a change of temperature changes Kc.") }
                    },
                    Why = string.Join(" ", x.Links)
                });
            }
            Le(0, Hotter, "Raising the temperature favours the endothermic reaction. Here the forward reaction is exothermic.");
            Le(2, Squeeze, "A higher pressure favours the side with fewer gas molecules: count them on each side.");
            Le(1, AddReactant, "The system uses up some of what was added.");
            Le(4, Squeeze, "Count the gas molecules on each side: if they are the same, the pressure has no effect.");
            Le(3, AddSolid, "A solid is left out of Kc. Does adding more of it change any concentration?");
            Le(0, Catalyst, "A catalyst speeds up both reactions equally.");
            Questions.Add(new Question
            {
                Concept = "Exothermic or endothermic from Kc", Marks = 2, Show = () => { mode.Index = 0; reaction.Index = 2; change.Index = Hotter; Fresh(); },
                Ask = "Kc of an equilibrium is smaller at a higher temperature. Is the forward reaction exothermic or endothermic?",
                Options = new[] { "Exothermic: the higher temperature favours the reverse reaction, so there is less product", "Endothermic: the higher temperature favours the forward reaction", "Neither: Kc does not depend on temperature" }, Right = 0,
                Why = "A smaller Kc means less product, so the reverse reaction was favoured. Heat favours the endothermic reaction, so the reverse is endothermic and the forward exothermic.",
                Slips = { new Slip { Option = 1, Code = "kc-temperature-backwards", Help = "A smaller Kc means less product. Which reaction does that mean was favoured?" }, new Slip { Option = 2, Code = "kc-fixed", Help = "Kc stays the same only at one temperature." } }
            });
            for (int f = 0; f < Factors.Length; f++)
            {
                var links = Collision[f]; int ff = f;
                var second = f == 1 || f == 3 ? new Gap(links[1], "The activation energy increases", "Fewer collisions per unit time") : f == 4 ? new Gap(links[1], "More particles per unit volume", "More particles have enough energy (E ≥ Ea)") : new Gap(links[1], "More particles have enough energy (E ≥ Ea)", "Fewer collisions per unit time");
                second.Help = f == 1 || f == 3 ? "The key link for temperature and a catalyst is the number of particles with E ≥ Ea." : f == 4 ? "As the reactant is used up, there are fewer of its particles in each unit of volume." : "For concentration and surface area, the number of collisions per unit time changes, not the energy.";
                Questions.Add(new Question
                {
                    Concept = "Collision theory: " + Factors[f].ToLowerInvariant(), Marks = 3, KeepOrder = true, Show = () => { mode.Index = 1; factor.Index = ff; Fresh(); },
                    Ask = $"{Factors[f]}. Explain the effect on the rate with collision theory. Fill the gaps.",
                    Gaps = new Gaps
                    {
                        Heads = new[] { "Link", "Answer" },
                        Rows = new[] { "What changes | [0]", "So | [1]", "So | [2]" },
                        All = new[]
                        {
                            new Gap(links[0], f == 3 ? "The catalyst gives the particles more energy" : f == 1 ? "The activation energy becomes lower" : "The particles move faster", "The particles become larger") { Help = f == 3 ? "A catalyst does not give energy: it offers another path with a lower Ea." : f == 1 ? "Temperature does not change Ea: it changes the energy of the particles." : "Look at what the factor changes in the reacting mixture." },
                            second,
                            new Gap(links[2], f == 4 ? "More effective collisions per unit time" : "Fewer effective collisions per unit time", "More collisions in total") { Help = "The marks need effective collisions PER UNIT TIME." }
                        }
                    },
                    Why = string.Join(", so ", links) + "."
                });
            }
        }
    }
}
