using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Sulphuric acid and potassium hydroxide are mixed, and one of them is in excess. The learner finds which one, its
    /// concentration in the whole mixture, and the pH. A red pair on the board is one H₂SO₄, a blue bead is one KOH.
    /// </summary>
    public class ExamAcidsMixture : AcidsProblem
    {
        // cm³ and mol·dm⁻³ of H₂SO₄, cm³ and mol·dm⁻³ of KOH
        static readonly (double va, double ca, double vb, double cb)[] sets = { (40, 0.1, 60, 0.2), (40, 0.15, 60, 0.25), (50, 0.12, 75, 0.2), (60, 0.1, 40, 0.2), (75, 0.08, 50, 0.16), (50, 0.14, 50, 0.2) };
        const double Water = 100;       // cm³ added at the end
        double va, ca, vb, cb;
        double Acid => va * ca / 1000;
        double Alkali => vb * cb / 1000;
        double Volume => (va + vb) / 1000;
        bool Basic => Alkali > 2 * Acid;
        double Excess => Math.Abs(Alkali - 2 * Acid);
        double C => Excess / Volume;
        double PH => Basic ? 14 + Math.Log10(C) : -Math.Log10(C);
        string Ion => Basic ? "OH<sup>−</sup>" : "H<sub>3</sub>O<sup>+</sup>";

        Prop acid, alkali, beaker, bottle; Shape stream; AcidsMoles board; AcidsDrop lens; Sign meter, unknown;
        Question excess, conc, ph, water;
        static readonly V3 AcidHome = new V3(-3.1, 0.02, -0.5), AlkaliHome = new V3(-1.65, 0.02, -0.5), BottleHome = new V3(1.15, 0, 0.55);

        public override string Id => "exam-acids-mixture";
        public override string Title => "Acid and base mixed: find the pH";
        public override string Aim => "Mix sulphuric acid with potassium hydroxide. Find out which one is left over, and the pH of the final solution.";
        public override string[] Problem => new[]
        {
            $"Sipho pours {Num(va)} cm³ of a dilute sulphuric acid solution, H<sub>2</sub>SO<sub>4</sub>(aq), of concentration {Num(ca)} mol·dm⁻³ into a beaker.",
            $"He then adds {Num(vb)} cm³ of a potassium hydroxide solution, KOH(aq), of concentration {Num(cb)} mol·dm⁻³. The balanced equation for the reaction is:",
            "H<sub>2</sub>SO<sub>4</sub>(aq) + 2KOH(aq) → K<sub>2</sub>SO<sub>4</sub>(aq) + 2H<sub>2</sub>O(l)",
            "The temperature is 25 °C. Assume that the sulphuric acid ionises completely, and that the final volume is the sum of the two volumes."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P2, question 7.2", "NSC November 2021 P2, question 7.2", "NSC May/June 2018 P2, question 7.7", "NSC February/March 2018 P2, question 7.2.2" };
        public override string Model => "Both ionisation steps of sulphuric acid are taken as complete, as in the problem. In a real solution the second step is not quite complete. The lens shows only a few of the ions, and no water.";
        public override string[] DataSheet => new[] { "c = n/V", "K<sub>w</sub> = [H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>] = 1 × 10⁻¹⁴ at 25 °C", "pH = −log[H<sub>3</sub>O<sup>+</sup>]" };

        protected override void Build()
        {
            (va, ca, vb, cb) = sets[Random.Next(sets.Length)];
            Scene.Look(-0.22, 2.62, 0, 10.7, 3, 7);
            board = new AcidsMoles(Scene, -1.25, 1.25);
            beaker = Scene.Add("Beaker", 0, 0.02, -0.4); beaker.Liquid.Alpha = 0.6; beaker.Tap = "play";
            acid = Scene.Add("BeakerSmall", AcidHome.X, AcidHome.Y, AcidHome.Z); alkali = Scene.Add("BeakerSmall", AlkaliHome.X, AlkaliHome.Y, AlkaliHome.Z);
            acid.Liquid.Colour = "F6C9C9"; alkali.Liquid.Colour = "C7D8FA"; acid.Liquid.Alpha = alkali.Liquid.Alpha = 0.7; acid.Tap = alkali.Tap = "play";
            Scene.Label($"H₂SO₄\n{Num(va)} cm³\n{Num(ca)} mol·dm⁻³", AcidHome.X, 1.28, AcidHome.Z, 0.19, "B91C1C"); Scene.Label($"KOH\n{Num(vb)} cm³\n{Num(cb)} mol·dm⁻³", AlkaliHome.X, 1.28, AlkaliHome.Z, 0.19, "1D4ED8");
            bottle = Scene.Add("WashBottle", BottleHome.X, 0, BottleHome.Z); Scene.Display(bottle, "Label", 0.12).Text = "Distilled\nwater";
            var probe = Scene.Add("PhProbe", 0.12, 0.26, -0.6); probe.Turn = new V3(-6, 0, -10);
            var box = Scene.Add("PhMeter", 2.2, 0, -0.35, 6); meter = Scene.Display(box, "Display", 0.26);
            Scene.Cable(probe.Anchor("Cable"), box.Anchor("Socket"), "1F2937", 0.25);
            stream = Scene.Shape("F6C9C9", 0.7);
            lens = new AcidsDrop(Scene, 2.42, 4.0, 1.0, 42, 0.95); unknown = Scene.Label("?", 2.42, 4.0, 0.9, 0.9, "1D4ED8");
            Ask();
            Story((2, "Two solutions", "On the board, each pair of red beads is one H₂SO₄: it can give 2 H⁺. Press Play."),
                (3.5, "Acid goes in", "The acid is in the beaker. The lens shows the ions in one drop of it."),
                (6, "KOH goes in", "Each OH⁻ takes one H⁺ and makes water. This goes on until one of them is used up."),
                (2.5, "After mixing", "The reaction is over. The ions that are left over decide the pH."),
                (4, "Add water", "Water goes in. The number of ions that are left over stays the same."));
        }

        protected override void Pose(double dt)
        {
            double pa = Empty(acid, AcidHome, beaker, Part(1), va, stream), pb = 0;
            if (StepNow >= 2) pb = Empty(alkali, AlkaliHome, beaker, Part(2), vb, stream); else { alkali.At = AlkaliHome; alkali.Turn = V3.Zero; alkali.Liquid.Volume = vb; }
            double w = Clamp((Part(4) - 0.3) / 0.5), lift = Part(4, 0, 0.25) - Part(4, 0.85, 1);
            Carry(bottle, BottleHome, beaker.Anchor("Mouth") + new V3(0.66, -0.72, 0), lift, 0.3);
            if (w > 0.01 && w < 0.99) Pour(stream, true, bottle.Anchor("Tip"), beaker.Surface, "CFE6F3", 0.02);
            double volume = va * pa + vb * pb + Water * w; beaker.Liquid.Volume = volume;
            double n = 2 * Acid * pa, m = Alkali * pb;
            beaker.Liquid.Colour = Mix("D9ECF5", n > m ? "F6C9C9" : "C7D8FA", volume < 0.1 ? 0 : Math.Min(1, Math.Abs(n - m) / Math.Max(1e-9, volume / 1000) * 12));
            bool open = excess.Closed || pb <= 0; meter.Text = "pH " + (volume < 1 ? "–" : ph.Closed && (w <= 0 || water.Closed) ? Fix(AcidBase.PH(m / volume * 1000, n / volume * 1000), 2) : "?");
            if (!open) beaker.Liquid.Colour = "D9ECF5";

            Scene.Dots.Clear();
            // Before the first answer the end of the row is covered. Then the picture shows what is left, and at last it is to scale.
            bool real = conc.Closed; int pairs = real ? (int)Math.Round(Acid * 1000) : Basic ? 4 : 6, blue = real ? (int)Math.Round(Alkali * 1000) : Basic ? 13 : 8, slots = Math.Max(2 * pairs, blue);
            board.Begin(slots, real ? "1 red bead = 0,001 mol of H⁺     1 blue bead = 0,001 mol of OH⁻" : "The number of beads is not to scale");
            board.Top(2 * pairs, AcidsMoles.Acid, 2, "EAB308", new AcidsMoles.Team { Units = blue, Go = pb, From = beaker.At + V3.Up * 1.2 });
            if (real) board.Span(0, 0, 2 * pairs, true, "H⁺ from H₂SO₄: " + Num(2 * Acid, 4) + " mol", AcidsMoles.Acid); else board.Span(0, 0, excess.Closed ? 2 * pairs : 6, true, "H⁺ from H₂SO₄", AcidsMoles.Acid);
            if (!excess.Closed) board.Cover(6, slots, "Which one\nruns out first?");
            else if (pb >= 1)
            {
                int both = Math.Min(2 * pairs, blue); board.Span(1, 0, both, false, "reacted", "475569");
                board.Span(2, both, slots, false, (Basic ? "OH⁻ left over" : "H⁺ left over") + (real ? "\n" + Num(Excess, 4) + " mol" : ""), Basic ? AcidsMoles.Base : AcidsMoles.Acid);
            }
            int h = Basic ? 8 : 12, o = Basic ? 13 : 8, thin = w > 0.4 ? 2 : 1;
            unknown.Visible = !open; int both2 = (int)Math.Round(pb * o);
            if (!open) lens.Set(); else if (volume < 1) lens.Set(("H₃O⁺", h), ("SO₄²⁻", h / 2));
            else
            {
                var show = new List<(string, int)>();
                if (h > both2) show.Add(("H₃O⁺", (h - both2) / thin)); if (both2 > h) show.Add(("OH⁻", (both2 - h + thin - 1) / thin));
                show.Add(("SO₄²⁻", h / 2 / thin)); if (both2 > 0) show.Add(("K⁺", both2 / thin));
                lens.Set(show.ToArray());
            }
            lens.Step(dt); Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Dilute acid", Marks = 2, Ask = "What is meant by a dilute acid?",
                Options = new[] { "An acid with a small number of moles of acid in proportion to the volume of water", "An acid that ionises only partly in water", "An acid that forms a low concentration of H<sub>3</sub>O<sup>+</sup> ions, even when a lot of it is dissolved", "An acid with a pH close to 7" },
                Why = "Dilute and concentrated tell how much acid is in the water. Weak and strong tell how much of it ionises. This acid is dilute and strong.",
                Slips = { new Slip { Option = 1, Code = "dilute-is-weak", Help = "That is a weak acid. Dilute is about the amount of acid in the water." }, new Slip { Option = 2, Code = "dilute-is-weak", Help = "That is a weak acid. Dilute is about the amount of acid in the water." } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Strong acid", Marks = 1, Ask = "Give a reason why sulphuric acid is called a strong acid.",
                Options = new[] { "It ionises completely in water", "It can give two protons for each molecule", "It is very corrosive", "It has a high concentration" },
                Why = "Strong means that the acid ionises completely in water. Giving two protons makes it a diprotic acid.",
                Slips = { new Slip { Option = 1, Code = "strong-is-diprotic", Help = "That makes it diprotic. Carbonic acid is diprotic too, but weak." } },
                Show = See(1, 0.99, "This is one drop of the acid. Can you find any whole H₂SO₄ molecules?")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Moles of sulphuric acid", Marks = 3, Unit = "mol", Why = "Each mole of H<sub>2</sub>SO<sub>4</sub> can give 2 mol of H<sup>+</sup>.", Ask = "Calculate the number of moles of H<sub>2</sub>SO<sub>4</sub> that Sipho pours into the beaker.",
                Answer = () => Acid,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Acid * 1000, Help = "Change cm³ to dm³ first." }, new Slip { Code = "wrong-solution", Value = () => Alkali, Help = "That is the KOH." } },
                Working = () => new[] { "n = cV", $"n = ({Num(ca)})({Num(va / 1000, 4)})", $"n = {Num(Acid, 4)} mol" },
                Show = See(1, 0.99, "The acid is in the beaker now. Each red pair on the board is one H₂SO₄.")
            });
            Questions.Add(excess = new Question
            {
                Number = "1.4", Concept = "Which one is in excess", Marks = 3, Ask = "Calculate the number of moles of KOH too. Then decide which reactant is in excess.",
                Options = new[] { "KOH, because n(KOH) is more than 2 × n(H<sub>2</sub>SO<sub>4</sub>)", "KOH, because n(KOH) is more than n(H<sub>2</sub>SO<sub>4</sub>)", "H<sub>2</sub>SO<sub>4</sub>, because n(KOH) is less than 2 × n(H<sub>2</sub>SO<sub>4</sub>)", "Neither, because an acid and a base always neutralise each other completely" },
                Right = Basic ? 0 : 2,
                Why = $"n(KOH) = ({Num(cb)})({Num(vb / 1000, 4)}) = {Num(Alkali, 4)} mol. The acid needs 2 × {Num(Acid, 4)} = {Num(2 * Acid, 4)} mol of KOH. So {(Basic ? "some KOH is" : "there is too little KOH, and some acid is")} left over.",
                Slips = { new Slip { Option = 1, Code = "ratio-ignored", Help = "Look at the equation: how many KOH does one H₂SO₄ need?" }, new Slip { Option = 3, Code = "always-neutral", Help = "They react in the ratio of the equation, until one is used up." } },
                Show = Watch(2, 2, "Look at one pair of red beads. How many blue beads does it take? The rest of the row is covered."),
                Prove = Watch(2, 3, "The cover is gone. Look for beads without a partner.")
            });
            Questions.Add(conc = new Question
            {
                Number = "1.5", Concept = "Concentration of the ion in excess", Marks = 4, Unit = "mol·dm⁻³", Why = "Use the moles that are left over, and the volume of the whole mixture.",
                Ask = "Calculate the concentration of the ion that is in excess (H<sub>3</sub>O<sup>+</sup> or OH<sup>−</sup>) in the final solution.",
                Answer = () => C, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "one-to-one", Value = () => Math.Abs(Alkali - Acid) / Volume, Help = "One H₂SO₄ reacts with 2 KOH. Use the ratio before you subtract." },
                    new Slip { Code = "volume-of-one", Value = () => Excess / ((Basic ? vb : va) / 1000), Help = "The ions that are left spread through the whole mixture. Use the total volume." },
                    new Slip { Code = "nothing-reacted", Value = () => (Basic ? Alkali : 2 * Acid) / Volume, Help = "Some of it reacted. First subtract the moles that were used." }
                },
                Working = () => new[]
                {
                    Basic ? $"n(KOH) used = 2n(H<sub>2</sub>SO<sub>4</sub>) = 2({Num(Acid, 4)}) = {Num(2 * Acid, 4)} mol" : $"n(H<sup>+</sup>) = 2n(H<sub>2</sub>SO<sub>4</sub>) = 2({Num(Acid, 4)}) = {Num(2 * Acid, 4)} mol",
                    Basic ? $"n(OH<sup>−</sup>) in excess = {Num(Alkali, 4)} − {Num(2 * Acid, 4)} = {Num(Excess, 4)} mol" : $"n(H<sup>+</sup>) in excess = {Num(2 * Acid, 4)} − {Num(Alkali, 4)} = {Num(Excess, 4)} mol",
                    $"V = {Num(va / 1000, 4)} + {Num(vb / 1000, 4)} = {Num(Volume, 4)} dm³",
                    $"[{Ion}] = n/V = {Num(Excess, 4)}/{Num(Volume, 4)} = {Num(C, 4)} mol·dm⁻³"
                },
                Show = See(3, 0.5, "The reaction is over. Look at the level in the beaker: through what volume are the ions spread?"),
                Prove = See(3, 0.5, "The board is to scale now. Count the bright beads that are left over, then divide by the volume.")
            });
            Questions.Add(ph = new Question
            {
                Number = "1.6", Concept = "pH of the final solution", Marks = 3, Why = "Check with the ion in excess: more H<sub>3</sub>O<sup>+</sup> gives a pH below 7, and more OH<sup>−</sup> gives a pH above 7.", Ask = "Calculate the pH of the final solution.",
                Answer = () => PH, Within = 0.003, WithinAmount = 0.035,
                Slips = { new Slip { Code = "poh-for-ph", Value = () => 14 - PH, Help = "Which ion did you use? pH is −log[H₃O⁺]. Is this solution acidic or basic?" } },
                Working = () => Basic ? new[] { "[H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>] = 1 × 10⁻¹⁴", $"[H<sub>3</sub>O<sup>+</sup>] = (1 × 10⁻¹⁴)/{Num(C, 4)} = {Sci(1e-14 / C)} mol·dm⁻³", "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"pH = {Num(PH)}" }
                    : new[] { "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"pH = −log({Num(C, 4)})", $"pH = {Num(PH)}" },
                Show = See(3, 0.5, "Look in the lens. Which of the two ions is left: H₃O⁺ or OH⁻?"),
                Prove = See(3, 0.5, "Read the pH meter.")
            });
            Questions.Add(water = new Question
            {
                Number = "1.7", Concept = "Diluting the mixture", Marks = 2, Ask = $"Sipho now adds {Num(Water)} cm³ of distilled water to the final solution. How will the pH change?",
                Options = new[]
                {
                    Basic ? "It will decrease, because the concentration of OH<sup>−</sup> decreases" : "It will increase, because the concentration of H<sub>3</sub>O<sup>+</sup> decreases",
                    Basic ? "It will increase, because there is more solution now" : "It will decrease, because there is more solution now",
                    "It will not change, because the number of moles of ions in excess stays the same",
                    "It will become exactly 7, because distilled water is neutral"
                },
                Why = $"The same number of ions is spread through a larger volume. The concentration of {(Basic ? "OH⁻" : "H₃O⁺")} becomes smaller, so the pH moves closer to 7.",
                Slips = { new Slip { Option = 2, Code = "moles-not-concentration", Help = "The moles stay the same, but pH depends on concentration." }, new Slip { Option = 3, Code = "water-makes-neutral", Help = "Water spreads the ions out, but it doesn't remove them." } },
                Show = Watch(4, 4, "Watch the lens while the water goes in. It shows a drop of the same size."),
                Prove = Watch(4, 4, "Watch the pH meter while the water goes in.")
            });
        }
    }
}
