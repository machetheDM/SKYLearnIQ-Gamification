using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Impure limestone in an excess of hydrochloric acid. The pH afterwards tells how much acid is left, and so how
    /// much calcium carbonate there was. One bead on the board is 0,002 mol of HCl.
    /// </summary>
    public class ExamAcidsLimestone : AcidsProblem
    {
        const double V = 250;           // cm³
        // mol·dm⁻³ of HCl, mmol left over, g of limestone
        static readonly (double c, int rest, double sample)[] sets = { (0.16, 8, 2.1), (0.12, 6, 1.5), (0.2, 10, 2.3), (0.16, 4, 2.0), (0.2, 6, 2.5) };
        double c, sample, ph; int rest;
        double H3O => Math.Pow(10, -ph);
        double Added => c * V / 1000;
        double Used => Added - H3O * V / 1000;
        double Pure => Used / 2 * 100;           // g
        double Purity => Pure / sample * 100;

        Prop beaker, boat, rocks; AcidsMoles board; AcidsDrop lens; Emitter gas; Sign meter, mass;
        Question conc, used, purity, change;
        V3 pan;

        public override string Id => "exam-acids-limestone";
        public override string Title => "How pure is the limestone?";
        public override string Aim => "Dissolve impure limestone in too much acid. Use the pH afterwards to find its percentage purity.";
        public override string[] Problem => new[]
        {
            $"A quarry in Limpopo sells crushed limestone. It is mostly calcium carbonate, CaCO<sub>3</sub>, with sand and clay as impurities. Pieter weighs a sample of {Num(sample)} g.",
            $"He adds the sample to {Num(V)} cm³ of a {Num(c)} mol·dm⁻³ hydrochloric acid solution, HCl(aq). The acid is in excess. The balanced equation is:",
            "CaCO<sub>3</sub>(s) + 2HCl(aq) → CaCl<sub>2</sub>(aq) + CO<sub>2</sub>(g) + H<sub>2</sub>O(l)",
            $"When the bubbles stop, all the CaCO<sub>3</sub> has reacted and all the CO<sub>2</sub> has left the solution. The impurities don't react. The volume is still {Num(V)} cm³, and the pH is now {Fix(ph, 2)}."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 7.4", "NSC November 2023 P2, question 7", "NSC November 2020 P2, question 7.2", "NSC November 2018 P2, question 7.2 and 7.3" };
        public override string Model => "The limestone reacts faster than real lumps would, and the impurities don't react at all. The lens shows only a few of the ions, and no water.";
        public override string[] DataSheet => new[] { "c = n/V", "n = m/M", "M(CaCO<sub>3</sub>) = 100 g·mol⁻¹", "pH = −log[H<sub>3</sub>O<sup>+</sup>]" };

        protected override void Build()
        {
            (c, rest, sample) = sets[Random.Next(sets.Length)]; ph = Math.Round(-Math.Log10(rest / V), 2);
            Scene.Look(-0.22, 2.62, 0, 10.7, 3, 7);
            board = new AcidsMoles(Scene, -1.25, 1.25);
            var balance = Scene.Add("Balance", -2.6, 0, -0.1); mass = Scene.Display(balance, "Display", 0.24, "8CF5B0"); pan = balance.Anchor("Pan");
            boat = Scene.Add("WeighBoat", pan.X, pan.Y, pan.Z); boat.Tap = "play"; boat.Scale = 1.1;
            rocks = Scene.Add("AcidsLimestone", pan.X, pan.Y, pan.Z); rocks.Tap = "play"; rocks.Scale = 1.05;
            beaker = Scene.Add("Beaker", 0.25, 0.02, -0.4); beaker.Tap = "play"; beaker.Liquid.Alpha = 0.55;
            Scene.Label($"HCl\n{Num(V)} cm³\n{Num(c)} mol·dm⁻³", -0.85, 0.42, -0.9, 0.2, "B91C1C");
            var probe = Scene.Add("PhProbe", 0.4, 0.3, -0.6); probe.Turn = new V3(-6, 0, -10);
            var box = Scene.Add("PhMeter", 2.25, 0, -0.35, 6); meter = Scene.Display(box, "Display", 0.26);
            Scene.Cable(probe.Anchor("Cable"), box.Anchor("Socket"), "1F2937", 0.25);
            gas = Scene.Emit(new Emitter { Size = 0.026, Colour = "FFFFFF", Speed = new V3(0, 0.55, 0), Spread = 0.17, Wander = 0.1, Life = 1.6, Alpha = 0.95 });
            lens = new AcidsDrop(Scene, 2.42, 4.0, 1.0, 42, 0.95);
            Ask();
            Story((2, "Weigh the sample", "The white lumps are CaCO₃. The brown grains are impurities. The red beads are the HCl in the beaker. Press Play."),
                (7, "Limestone reacts", "Each CaCO₃ (a grey lump on the board) takes 2 HCl. Bubbles of CO₂ leave the beaker."),
                (3, "Bubbles stop", "All the CaCO₃ is gone, but some acid is left. The brown grains did not react."));
        }

        protected override void Pose(double dt)
        {
            double lift = Part(1, 0, 0.14), tip = Part(1, 0.12, 0.2) - Part(1, 0.24, 0.32), back = Part(1, 0.28, 0.42), fall = Part(1, 0.16, 0.24), eaten = Part(1, 0.24, 0.96);
            var over = beaker.Anchor("Mouth") + new V3(-0.45, 0.45, 0);
            Carry(boat, pan, over, lift - back, 0.4); boat.Turn = new V3(0, 0, -70 * tip);
            var floor = beaker.At + new V3(-0.05, 0.05, 0);
            rocks.At = fall > 0 ? V3.Lerp(over + new V3(0.3, 0, 0), floor, fall * fall) : boat.At + V3.Up * 0.02; rocks.Turn = fall > 0 ? V3.Zero : boat.Turn;
            rocks.Scale = 1.05 - 0.25 * fall; double size = Math.Pow(1 - eaten, 0.45); rocks["Rock"].Scale = new V3(size, size, size); rocks["Rock"].Visible = eaten < 0.985;
            rocks["Sand"].Scale = new V3(1, 1 - 0.75 * eaten, 1); gas.At = floor + V3.Up * 0.1; gas.Ceiling = floor.Y + 0.62; gas.Rate = eaten > 0 && eaten < 0.97 ? 60 : 0;
            beaker.Liquid.Volume = V; gas.Ceiling = beaker.Surface.Y;
            mass.Text = Num(lift > 0.02 ? 0 : sample) + " g";
            double left = (Added - (Added - rest / 1000.0) * eaten) / V * 1000; meter.Text = "pH " + (StepNow == 2 ? Fix(ph, 2) : change.Closed ? Fix(-Math.Log10(left), 2) : "–");
            beaker.Liquid.Colour = Mix("D9ECF5", "F6C9C9", left / c);

            Scene.Dots.Clear();
            bool real = used.Closed; int total = real ? (int)Math.Round(Added * 500) : 20, over2 = real ? rest / 2 : 6, lumps = (total - over2) / 2;
            board.Begin(total, real ? "1 red bead = 0,002 mol of HCl     1 lump = 0,002 mol of CaCO₃" : "The number of beads is not to scale");
            board.Top(total, AcidsMoles.Acid, 1, null, new AcidsMoles.Team { Units = lumps, Links = 2, Lump = true, Colour = "475569", Go = eaten, From = beaker.At + V3.Up * 0.8 });
            board.Span(0, 0, total, true, "HCl added: " + (used.Closed ? Num(Added, 4) : "?") + " mol", AcidsMoles.Ink);
            if (StepNow == 2) { board.Span(1, 0, total - over2, false, "used by CaCO₃\n" + (used.Closed ? Num(Used, 4) : "?") + " mol", "475569"); board.Span(2, total - over2, total, false, "left over\n" + (used.Closed ? Num(Added - Used, 4) : "?") + " mol", AcidsMoles.Acid); }
            int gone = (int)Math.Round(eaten * 10);
            lens.Set(("H₃O⁺", 14 - gone), ("Cl⁻", 14)); lens.Step(dt); Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Arrhenius acid", Marks = 2, Ask = "Define an acid in terms of the Arrhenius theory.",
                Options = new[] { "A substance that produces hydrogen ions (H<sup>+</sup>), or hydronium ions (H<sub>3</sub>O<sup>+</sup>), when it dissolves in water", "A proton (H<sup>+</sup> ion) donor", "A substance that produces hydroxide ions (OH<sup>−</sup>) when it dissolves in water", "A substance that contains hydrogen atoms" },
                Why = "Arrhenius looked at the ions that form in water. Lowry and Brønsted looked at the proton that is given.",
                Slips = { new Slip { Option = 1, Code = "lowry-bronsted-definition", Help = "That is the definition of Lowry-Brønsted." }, new Slip { Option = 2, Code = "arrhenius-base", Help = "That is a base." } },
                Show = See(0, 0.5, "The lens shows a drop of the acid. Which ions did HCl make in the water?")
            });
            Questions.Add(conc = new Question
            {
                Number = "1.2", Concept = "Hydronium ions afterwards", Marks = 3, Unit = "mol·dm⁻³", Why = "HCl is a strong acid, so this is also the concentration of the HCl that is left over.", Ask = "Calculate the concentration of the H<sub>3</sub>O<sup>+</sup> ions in the solution when the bubbles have stopped.",
                Answer = () => H3O, Within = 0.03,
                Slips = { new Slip { Code = "sign-of-power", Value = () => Math.Pow(10, ph), Help = "The power of 10 must be negative: pH = −log[H₃O⁺]." }, new Slip { Code = "acid-at-start", Value = () => c, Help = "That is the acid at the start. Use the pH." } },
                Working = () => new[] { "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"{Fix(ph, 2)} = −log[H<sub>3</sub>O<sup>+</sup>]", $"[H<sub>3</sub>O<sup>+</sup>] = 10<sup>−{Fix(ph, 2)}</sup> = {Num(H3O, 4)} mol·dm⁻³" },
                Show = See(2, 0.6, "The bubbles have stopped. The pH meter tells how many H₃O⁺ ions are left in each dm³.")
            });
            Questions.Add(used = new Question
            {
                Number = "1.3", Concept = "Moles of acid that reacted", Marks = 5, Unit = "mol", Why = "Used = added − left over. The volume is the same before and after.", Ask = "Calculate the number of moles of HCl that reacted with the calcium carbonate.",
                Answer = () => Used, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "all-the-acid", Value = () => Added, Help = "That is all the HCl. Some of it is still in the beaker." },
                    new Slip { Code = "left-over-given", Value = () => Added - Used, Help = "That is the HCl that is left over. Which part does the question ask for?" },
                    new Slip { Code = "cm3-not-dm3", Value = () => Used * 1000, Help = "Change cm³ to dm³." }
                },
                Working = () => new[] { "n = cV", $"n(HCl) at the start = ({Num(c)})({Num(V / 1000)}) = {Num(Added, 4)} mol", $"n(HCl) left over = ({Num(H3O, 4)})({Num(V / 1000)}) = {Num(Added - Used, 4)} mol", $"n(HCl) used = {Num(Added, 4)} − {Num(Added - Used, 4)} = {Num(Used, 4)} mol" },
                Show = Watch(1, 2, "Watch the row of acid. At the end it has two parts."),
                Prove = See(2, 0.6, "The board is to scale now. The pale red beads are the acid that reacted.")
            });
            Questions.Add(purity = new Question
            {
                Number = "1.4", Concept = "Percentage purity", Marks = 5, Unit = "%", Why = "Purity compares the mass of pure CaCO<sub>3</sub> with the mass of the whole sample.", Ask = "Calculate the percentage purity of the limestone.",
                Answer = () => Purity, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "ratio-one-to-one", Value = () => 2 * Purity, Help = "That is more than 100%, or close to it. How many HCl does one CaCO₃ need?" },
                    new Slip { Code = "impurity-percentage", Value = () => 100 - Purity, Help = "That is the percentage of impurities." },
                    new Slip { Code = "all-the-acid", Value = () => Added / 2 * 100 / sample * 100, Help = "Use only the HCl that reacted." }
                },
                Working = () => new[] { "n(CaCO<sub>3</sub>) = ½n(HCl) used", $"n(CaCO<sub>3</sub>) = ½({Num(Used, 4)}) = {Num(Used / 2, 4)} mol", $"m = nM = ({Num(Used / 2, 4)})(100) = {Num(Pure)} g", $"Percentage purity = ({Num(Pure)}/{Num(sample)}) × 100 = {Num(Purity, 1)}%" },
                Show = See(1, 0.6, "Each lump of CaCO₃ takes two red beads. The brown grains are part of the mass too, but they take nothing."),
                Prove = See(2, 0.6, "Count the lumps on the board. Each one is 0,002 mol, or 0,2 g, of pure CaCO₃. The brown grains in the beaker are the rest of the sample.")
            });
            Questions.Add(change = new Question
            {
                Number = "1.5", Concept = "The pH during the reaction", Marks = 2, Ask = "How does the pH of the solution change while the limestone reacts?",
                Options = new[] { "It increases, because the concentration of H<sub>3</sub>O<sup>+</sup> ions decreases", "It decreases, because the concentration of H<sub>3</sub>O<sup>+</sup> ions decreases", "It increases, because the concentration of H<sub>3</sub>O<sup>+</sup> ions increases", "It does not change, because the volume stays the same" },
                Why = "pH = −log[H₃O⁺]. The CaCO₃ uses up H₃O⁺ ions, so [H₃O⁺] decreases and the pH increases.",
                Slips = { new Slip { Option = 1, Code = "ph-same-direction", Help = "pH and [H₃O⁺] change in opposite directions. Think of the minus sign in the formula." }, new Slip { Option = 2, Code = "ions-increase", Help = "Look in the lens: do the H₃O⁺ ions become more or fewer?" } },
                Show = Watch(1, 1, "Watch the H₃O⁺ ions in the lens. Then think of pH = −log[H₃O⁺]."),
                Prove = Watch(1, 2, "Now the meter shows the pH while the limestone reacts.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Limestone and acid lakes", Marks = 2, Ask = "Limestone helps to protect lakes from acid rain. A little of it dissolves, and the carbonate ion reacts with water. Which equation shows why the water becomes less acidic?",
                Options = new[]
                {
                    "CO<sub>3</sub><sup>2−</sup>(aq) + H<sub>2</sub>O(l) ⇌ HCO<sub>3</sub><sup>−</sup>(aq) + OH<sup>−</sup>(aq)", "HCO<sub>3</sub><sup>−</sup>(aq) + H<sub>2</sub>O(l) ⇌ CO<sub>3</sub><sup>2−</sup>(aq) + H<sub>3</sub>O<sup>+</sup>(aq)",
                    "Ca<sup>2+</sup>(aq) + 2H<sub>2</sub>O(l) ⇌ Ca(OH)<sub>2</sub>(s) + 2H<sup>+</sup>(aq)", "CaCO<sub>3</sub>(s) → CaO(s) + CO<sub>2</sub>(g)"
                },
                Why = "The carbonate ion takes a proton from water. This is hydrolysis, and it makes OH⁻ ions, which react with the H₃O⁺ ions in the acid water.",
                Slips = { new Slip { Option = 1, Code = "makes-acid", Help = "This makes H₃O⁺ ions. Which ion neutralises an acid?" }, new Slip { Option = 2, Code = "makes-acid", Help = "This makes H⁺ ions. Which ion neutralises an acid?" }, new Slip { Option = 3, Code = "heating-limestone", Help = "This happens when limestone is heated strongly, not in a lake." } }
            });
        }
    }
}
