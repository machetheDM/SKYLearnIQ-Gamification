using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Working back from a pH: a sample of barium hydroxide solution meets some hydrochloric acid, and the pH afterwards
    /// tells how much hydroxide there was. One bead on the board is 0,0005 mol.
    /// </summary>
    public class ExamAcidsBarium : AcidsProblem
    {
        const double Sample = 25, M = 171;       // cm³, g·mol⁻¹
        // mol·dm⁻³ of Ba(OH)₂ (unknown to the learner), cm³ made, cm³ and mol·dm⁻³ of HCl
        static readonly (double cb, double made, double va, double ca)[] sets = { (0.1, 200, 20, 0.15), (0.12, 250, 25, 0.1), (0.08, 200, 25, 0.12), (0.14, 250, 35, 0.1), (0.1, 250, 15, 0.1) };
        double cb, made, va, ca, ph;            // the pH as the meter shows it, with two decimals
        double Volume => (Sample + va) / 1000;
        double OH => Math.Pow(10, ph - 14);
        double Left => OH * Volume;
        double Acid => va * ca / 1000;
        double InSample => (Left + Acid) / 2;
        double Mass => InSample * made / Sample * M;

        Prop stock, acid, beaker, pipette; Shape stream; AcidsMoles board; AcidsDrop lens; Sign meter;
        Question conc, left, used, moles;
        static readonly V3 AcidHome = new V3(-1.35, 0.02, -0.55), StockHome = new V3(-3.0, 0.02, -0.3);

        public override string Id => "exam-acids-barium";
        public override string Title => "Work back from the pH: how much base was there?";
        public override string Aim => "Barium hydroxide reacts with some acid, and the pH is measured afterwards. Find the mass of base at the start.";
        public override string[] Problem => new[]
        {
            $"Ayanda dissolves an unknown mass of barium hydroxide, Ba(OH)<sub>2</sub>, in water and makes {Num(made)} cm³ of solution. Barium hydroxide is a strong base: Ba(OH)<sub>2</sub>(s) → Ba<sup>2+</sup>(aq) + 2OH<sup>−</sup>(aq)",
            $"She puts {Num(Sample)} cm³ of this solution in a beaker and adds {Num(va)} cm³ of a {Num(ca)} mol·dm⁻³ hydrochloric acid solution. The balanced equation is:",
            "Ba(OH)<sub>2</sub>(aq) + 2HCl(aq) → BaCl<sub>2</sub>(aq) + 2H<sub>2</sub>O(l)",
            $"The pH of the mixture in the beaker is {Fix(ph, 2)} at 25 °C. Assume that the volumes can be added."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 7.2", "NSC November 2022 P2, question 7.2", "NSC May/June 2022 P2, question 7.2" };
        public override string Model => "The base dissociates completely and the volumes simply add up. The lens shows only a few of the ions, and no water. The powder is already dissolved when the scene starts.";
        public override string[] DataSheet => new[] { "c = n/V", "n = m/M", "M[Ba(OH)<sub>2</sub>] = 171 g·mol⁻¹", "[H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>] = 1 × 10⁻¹⁴ at 25 °C", "pH = −log[H<sub>3</sub>O<sup>+</sup>]" };

        protected override void Build()
        {
            (cb, made, va, ca) = sets[Random.Next(sets.Length)];
            ph = Math.Round(14 + Math.Log10((2 * cb * Sample - va * ca) / (Sample + va)), 2);
            Scene.Look(-0.22, 2.62, 0, 10.7, 3, 7);
            board = new AcidsMoles(Scene, -1.25, 1.25);
            stock = Scene.Add("Beaker", StockHome.X, StockHome.Y, StockHome.Z); stock.Tap = "play";
            pipette = Scene.Add("Pipette"); pipette.Scale = 0.6; pipette.Tap = "play";
            acid = Scene.Add("BeakerSmall", AcidHome.X, AcidHome.Y, AcidHome.Z); acid.Tap = "play";
            beaker = Scene.Add("Beaker", 0.25, 0.02, -0.4); beaker.Tap = "play";
            stock.Liquid.Colour = "C7D8FA"; acid.Liquid.Colour = "F6C9C9"; beaker.Liquid.Colour = "C7D8FA"; stock.Liquid.Alpha = acid.Liquid.Alpha = beaker.Liquid.Alpha = 0.7;
            Scene.Label($"Ba(OH)₂\n{Num(made)} cm³", StockHome.X + 0.1, 0.05, -1.5, 0.2, "1D4ED8"); Scene.Label($"HCl\n{Num(va)} cm³\n{Num(ca)} mol·dm⁻³", AcidHome.X, 1.25, AcidHome.Z, 0.2, "B91C1C");
            var probe = Scene.Add("PhProbe", 0.37, 0.12, -0.6); probe.Turn = new V3(-6, 0, -10);
            var box = Scene.Add("PhMeter", 2.25, 0, -0.35, 6); meter = Scene.Display(box, "Display", 0.26);
            Scene.Cable(probe.Anchor("Cable"), box.Anchor("Socket"), "1F2937", 0.25);
            stream = Scene.Shape("F6C9C9", 0.7);
            lens = new AcidsDrop(Scene, 2.42, 4.0, 1.0, 42, 0.95);
            Ask();
            Story((1.5, "The solution", "This beaker holds all the solution that Ayanda made. We don't know how much Ba(OH)₂ is in it. Press Play."),
                (5, "25 cm³ sample", "The pipette takes 25 cm³ of the solution. On the board, each blue pair is one Ba(OH)₂: it gives 2 OH⁻."),
                (6, "HCl goes in", "Each HCl gives one H⁺, and it takes one OH⁻. There is not enough HCl for all of them."),
                (2.5, "Measure the pH", "Blue beads are left over. These OH⁻ ions give the pH that the meter shows."));
        }

        protected override void Pose(double dt)
        {
            var dip = new V3(StockHome.X, 0.22, StockHome.Z);
            var (taken, given) = Pipette(pipette, new V3(StockHome.X, 0.6, StockHome.Z), dip, new V3(beaker.At.X - 0.12, 0.5, beaker.At.Z), Part(1), Sample, "C7D8FA", 1.1);
            double pa = 0;
            if (StepNow >= 2) pa = Empty(acid, AcidHome, beaker, Part(2), va, stream); else { acid.At = AcidHome; acid.Turn = V3.Zero; acid.Liquid.Volume = va; stream.Visible = false; }
            stock.Liquid.Volume = made - Sample * taken; beaker.Liquid.Volume = Sample * given + va * pa;
            meter.Text = StepNow == 3 ? "pH " + Fix(ph, 2) : "pH –";

            Scene.Dots.Clear();
            bool real = moles.Closed; int pairs = real ? (int)Math.Round(cb * Sample / 0.5) : 6, red = real ? (int)Math.Round(va * ca / 0.5) : 4, all = 2 * pairs;
            board.Begin(Math.Max(all, 12), real ? "1 bead = 0,0005 mol" : "The number of beads is not to scale");
            if (given > 0.5) board.Top(all, AcidsMoles.Base, 2, "0D9488", new AcidsMoles.Team { Units = red, Colour = AcidsMoles.Acid, Go = pa, From = beaker.At + V3.Up * 1.2 });
            if (given > 0.5) board.Span(0, 0, all, true, "OH⁻ in the 25 cm³ sample: " + (real ? Num(2 * InSample, 4) : "?") + " mol", AcidsMoles.Base);
            if (pa >= 1) { board.Span(1, 0, red, false, "used by HCl\n" + (used.Closed ? Num(Acid, 4) : "?") + " mol", AcidsMoles.Acid); board.Span(2, red, all, false, "left over\n" + (left.Closed ? Num(Left, 4) : "?") + " mol", AcidsMoles.Base); }
            int gone = (int)Math.Round(pa * 4);
            if (gone == 0) lens.Set(("OH⁻", 12), ("Ba²⁺", 6)); else lens.Set(("OH⁻", 12 - gone), ("Ba²⁺", 6), ("Cl⁻", gone));
            lens.Step(dt); Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Strong base", Marks = 2, Ask = "Define the term strong base.",
                Options = new[] { "A base that dissociates completely in water to form a high concentration of OH<sup>−</sup> ions", "A base that has many moles dissolved in each dm³ of water", "A base that dissociates incompletely in water to form a low concentration of OH<sup>−</sup> ions", "A base that has two OH<sup>−</sup> ions in its formula" },
                Why = "Strong is about how much of the base dissociates. How much base is in the water is its concentration.",
                Slips = { new Slip { Option = 1, Code = "strong-is-concentrated", Help = "That is a concentrated solution of a base." }, new Slip { Option = 2, Code = "weak-base-definition", Help = "That is a weak base." }, new Slip { Option = 3, Code = "strong-is-two-oh", Help = "NaOH is a strong base with only one OH⁻." } },
                Show = See(1, 0.99, "The lens shows a drop of the Ba(OH)₂ solution. Are there any whole Ba(OH)₂ units, or only ions?")
            });
            Questions.Add(conc = new Question
            {
                Number = "1.2", Concept = "Hydroxide ions in the mixture", Marks = 4, Unit = "mol·dm⁻³", Why = "A pH above 7 means that OH<sup>−</sup> ions are left over.", Ask = "Calculate the concentration of the hydroxide ions in the mixture after the reaction.",
                Answer = () => OH, Within = 0.03,
                Slips = { new Slip { Code = "hydronium-given", Value = () => Math.Pow(10, -ph), Help = "That is [H₃O⁺]. Use Kw to find [OH⁻]." } },
                Working = () => new[] { "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"[H<sub>3</sub>O<sup>+</sup>] = 10<sup>−{Fix(ph, 2)}</sup> = {Sci(Math.Pow(10, -ph))} mol·dm⁻³", "[H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>] = 1 × 10⁻¹⁴", $"[OH<sup>−</sup>] = (1 × 10⁻¹⁴)/({Sci(Math.Pow(10, -ph))}) = {Num(OH, 4)} mol·dm⁻³" },
                Show = See(3, 0.5, "The meter shows the pH of the whole mixture. Which ions are left in the lens?")
            });
            Questions.Add(left = new Question
            {
                Number = "1.3", Concept = "Moles of hydroxide left over", Marks = 2, Unit = "mol", Why = "The ions are in the whole mixture, so both volumes count.", Ask = "Calculate the number of moles of OH<sup>−</sup> ions that are left over in the beaker.",
                Answer = () => Left, Within = 0.04,
                Slips = { new Slip { Code = "sample-volume-only", Value = () => OH * Sample / 1000, Help = "The beaker holds the sample and the acid. Add the two volumes." }, new Slip { Code = "cm3-not-dm3", Value = () => Left * 1000, Help = "Change cm³ to dm³ first." } },
                Working = () => new[] { $"V = {Num(Sample / 1000, 4)} + {Num(va / 1000, 4)} = {Num(Volume, 4)} dm³", "n = cV", $"n = ({Num(OH, 4)})({Num(Volume, 4)}) = {Sci(Left)} mol" },
                Show = See(3, 0.5, "Look at the level in the beaker. The ions that are left over are spread through all of it.")
            });
            Questions.Add(used = new Question
            {
                Number = "1.4", Concept = "Moles of hydroxide used by the acid", Marks = 3, Unit = "mol", Why = "Each HCl gives one H<sup>+</sup> ion, and that takes one OH<sup>−</sup> ion.", Ask = "Calculate the number of moles of OH<sup>−</sup> ions that reacted with the hydrochloric acid.",
                Answer = () => Acid,
                Slips = { new Slip { Code = "ratio-twice", Value = () => 2 * Acid, Help = "The 2 in the equation belongs to one Ba(OH)₂. How many OH⁻ does one H⁺ take?" }, new Slip { Code = "ratio-half", Value = () => Acid / 2, Help = "That is the number of moles of Ba(OH)₂. The question asks for OH⁻ ions." } },
                Working = () => new[] { "n(HCl) = cV", $"n(HCl) = ({Num(ca)})({Num(va / 1000, 4)}) = {Num(Acid, 4)} mol", "n(OH<sup>−</sup>) : n(H<sup>+</sup>) = 1 : 1", $"n(OH<sup>−</sup>) = {Num(Acid, 4)} mol" },
                Show = Watch(2, 2, "Watch one red bead. How many blue beads does it pair with?")
            });
            Questions.Add(moles = new Question
            {
                Number = "1.5", Concept = "Moles of barium hydroxide in the sample", Marks = 4, Unit = "mol", Why = "All the OH<sup>−</sup> of the sample is either used or left over.", Ask = $"Calculate the number of moles of Ba(OH)<sub>2</sub> in the {Num(Sample)} cm³ sample.",
                Answer = () => InSample, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "two-oh-forgotten", Value = () => 2 * InSample, Help = "That is the number of moles of OH⁻. Each Ba(OH)₂ gives two of them." },
                    new Slip { Code = "left-over-only", Value = () => Left / 2, Help = "Some OH⁻ ions reacted with the acid. They were in the sample too." },
                    new Slip { Code = "used-only", Value = () => Acid / 2, Help = "There were more OH⁻ ions than the acid could use. Add the ones that are left over." }
                },
                Working = () => new[] { "n(OH<sup>−</sup>) at the start = n(OH<sup>−</sup>) used + n(OH<sup>−</sup>) left over", $"n(OH<sup>−</sup>) at the start = {Num(Acid, 4)} + {Sci(Left)} = {Sci(2 * InSample)} mol", "n[Ba(OH)<sub>2</sub>] = ½n(OH<sup>−</sup>)", $"n[Ba(OH)<sub>2</sub>] = {Sci(InSample)} mol" },
                Show = See(3, 0.5, "The top row is all the OH⁻ that was in the sample. It has two parts now."),
                Prove = See(3, 0.5, "The board is to scale now. Count the blue pairs: each pair is 0,0005 mol of Ba(OH)₂.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Mass used to make the solution", Marks = 4, Unit = "g", Why = "The concentration is the same everywhere in the solution, so the moles grow in the same ratio as the volume.", Ask = $"Calculate the mass of Ba(OH)<sub>2</sub> that Ayanda used to make the {Num(made)} cm³ of solution.",
                Answer = () => Mass, Within = 0.03,
                Slips = { new Slip { Code = "sample-mass", Value = () => InSample * M, Help = $"That is the mass in the 25 cm³ sample. She made {Num(made)} cm³." }, new Slip { Code = "mixture-volume", Value = () => InSample / Volume * made / 1000 * M, Help = "The sample had a volume of 25 cm³ before the acid went in." } },
                Working = () => new[] { $"n in {Num(made)} cm³ = {Sci(InSample)} × {Num(made)}/{Num(Sample)} = {Sci(InSample * made / Sample)} mol", "m = nM", $"m = ({Sci(InSample * made / Sample)})(171) = {Num(Mass)} g" },
                Show = See(0, 0.5, "This is all the solution. The pipette takes only 25 cm³ of it. How many samples of 25 cm³ could it take?"),
                Prove = Watch(1, 1, $"The pipette could take {Num(made / Sample)} samples like this one from the full beaker.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "The same amount of a weak acid", Marks = 2, Ask = "Ayanda repeats the experiment. She uses the same volume and the same concentration of ethanoic acid, a weak acid, in the place of hydrochloric acid. How many moles of OH<sup>−</sup> will react?",
                Options = new[] { "The same number, because each mole of the acid can still give one mole of protons to OH<sup>−</sup>", "Fewer, because only a few ethanoic acid molecules are ionised", "More, because a weak acid needs more base", "None, because ethanoic acid is not a strong acid" },
                Why = "When OH⁻ takes the few H₃O⁺ ions away, more acid molecules ionise. This goes on until all the acid has reacted.",
                Slips = { new Slip { Option = 1, Code = "weak-means-less-base", Help = "OH⁻ takes the H₃O⁺ ions away. What do the other acid molecules do then?" } }
            });
        }
    }
}
