using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A bottle of ammonia cleaner is too concentrated to titrate, so it is diluted ten times first. Two lenses compare
    /// a drop before and after. One bead on the board is 0,0002 mol.
    /// </summary>
    public class ExamAcidsCleaner : AcidsTitration
    {
        const double Taken = 25, Sample = 20, Drop = 0.05;
        static readonly (double c, double v)[] sets = { (0.1, 24), (0.1, 22), (0.12, 25), (0.08, 27.5), (0.15, 20), (0.1, 28) };       // HCl: mol·dm⁻³ and cm³
        double c, v;
        double Acid => c * v / 1000;
        double Thin => Acid / (Sample / 1000);
        double Thick => Thin * Made / Taken;

        Prop cleaner; AcidsDrop before, after; Sign beforeName, afterName;
        Question sample, thin, end;

        public override string Id => "exam-acids-cleaner";
        public override string Title => "How strong is the ammonia cleaner?";
        public override string Aim => "Dilute a cleaner, titrate a sample, and work back to the ammonia in the bottle.";
        public override string[] Problem => new[]
        {
            "Khanya Clean is a cleaner for kitchens. It is a concentrated solution of ammonia, NH<sub>3</sub>(aq), in water. Ammonia is a weak base.",
            $"Bongani puts {Num(Taken)} cm³ of the cleaner in a volumetric flask. He adds distilled water until the volume of the solution is {Num(Made)} cm³.",
            $"He then titrates {Num(Sample)} cm³ of the diluted solution with a {Num(c)} mol·dm⁻³ hydrochloric acid solution. At the end point, {Fix(v, 1)} cm³ of the acid has been added. The balanced equation is:",
            "NH<sub>3</sub>(aq) + HCl(aq) → NH<sub>4</sub>Cl(aq)"
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P2, question 7.2", "NSC November 2017 P2, question 7.1 and 7.3" };
        public override string Model => "Khanya Clean is not a real product. The lenses leave out the water and the few ions that ammonia forms. The titration runs faster than a real one. The last drop of acid, which changes the colour, is not counted.";
        public override string[] DataSheet => new[] { "c = n/V", "n = m/M", "M(NH<sub>3</sub>) = 17 g·mol⁻¹", "NH<sub>3</sub>(aq) + H<sub>2</sub>O(l) ⇌ NH<sub>4</sub><sup>+</sup>(aq) + OH<sup>−</sup>(aq)" };

        protected override void Build()
        {
            (c, v) = sets[Random.Next(sets.Length)];
            Rig();
            cleaner = Scene.Add("AcidsCleanerBottle", -3.0, 0, -0.1); cleaner.Tap = "play";
            Scene.Display(cleaner, "Name", 0.15, "FFFFFF").Text = "KHANYA\nCLEAN"; Scene.Display(cleaner, "Label", 0.11).Text = "Ammonia\nNH₃";
            before = new AcidsDrop(Scene, -2.4, 4.2, 1.0, -48, 1.0); after = new AcidsDrop(Scene, 0.35, 4.2, 1.0, 48, 1.0);
            beforeName = Scene.Label("The cleaner", -2.4, 5.45, 1.0, 0.26); afterName = Scene.Label("Diluted", 0.35, 5.45, 1.0, 0.26);
            Ask();
            Story((5, "Take 25 cm³", "The pipette takes 25 cm³ of the cleaner to the volumetric flask. The lens shows one drop of the cleaner. Press Play."),
                (4, "Add water", $"Water fills the flask to {Num(Made)} cm³. The two lenses show drops of the same size."),
                (5, "20 cm³ sample", $"The pipette takes {Num(Sample)} cm³ of the diluted solution to the conical flask. Each blue bead is one NH₃."),
                (6, "HCl runs in", "Each HCl gives one H⁺, and one NH₃ takes it."),
                (2.5, "End point", "All the NH₃ has reacted. The indicator changes colour."),
                (2.5, "In the flask", "The flask now holds NH₄⁺ ions and Cl⁻ ions in water. The lens shows one drop of it."));
        }

        protected override void Pose(double dt)
        {
            var dip = new V3(VolumetricAt.X, 0.85, VolumetricAt.Z);
            var (t1, g1) = StepNow == 0 ? Transfer(Part(0), cleaner.Anchor("Mouth") - V3.Up * 0.6, new V3(dip.X, 1.35, dip.Z), Taken, "D5E6E4") : (1, 1);
            cleaner["Cap"].Visible = Part(0) <= 0 || Part(0) >= 1;
            double w = Fill(Part(1));
            var (t2, g2) = StepNow == 0 ? (0, 0) : Transfer(Part(2), dip, new V3(Here.X, 0.95, Here.Z), Sample, "DCECF2");
            Volumetric.Liquid.Volume = Taken * g1 + (Made - Taken) * w - Sample * t2; Volumetric.Liquid.Colour = Mix("C9E3DD", "DCECF2", w);
            double run = Clamp((Part(3) - 0.2) / 0.8); Flask.Liquid.Volume = Sample * g2 + v * run;
            double ran = Titrate(Part(3, 0, 0.16), run, 0.5, v), volume = Sample + ran, over = run >= 1 ? Drop : 0;
            Flask.Liquid.Colour = Indicator.MethylOrange.Colour(AcidBase.PH(0, c * (ran + over) / volume, new AcidBase.Weak(Acid / volume * 1000, 1, AcidBase.Ammonium)));

            Scene.Dots.Clear();
            bool lenses = StepNow < 2, last = StepNow == 5; Board.Show(!lenses && !last);
            before.Visible = beforeName.Visible = lenses; after.Visible = afterName.Visible = lenses && w > 0 || last;
            afterName.Text = last ? "In the flask" : "Diluted"; double x = last ? -1.2 : 0.35; after.At = new V3(x, 4.2, 1.0); afterName.At = new V3(x, 5.45, 1.0);
            before.Set(("NH₃", 20));
            if (last) { if (end.Closed) after.Set(("NH₄⁺", 11), ("Cl⁻", 12), ("H₃O⁺", 1), ("NH₃", 1)); else after.Set(("NH₄⁺", 12), ("Cl⁻", 12)); }
            else after.Set(("NH₃", (int)Math.Round(20 * Taken / (Taken + (Made - Taken) * w))));
            before.Step(dt); after.Step(dt);
            if (!lenses && !last)
            {
                bool real = sample.Closed; int beads = real ? (int)Math.Round(Acid * 5000) : 14;
                Board.Begin(Math.Max(12, beads), real ? "1 bead = 0,0002 mol" : "The number of beads is not to scale");
                if (g2 > 0.5)
                {
                    Board.Top(beads, AcidsMoles.Base, 1, null, new AcidsMoles.Team { Units = beads, Colour = AcidsMoles.Acid, Go = run, From = Under + V3.Up * 1.3 });
                    Board.Span(0, 0, beads, true, "NH₃ in the 20 cm³ sample: " + (real ? Num(Acid, 4) : "?") + " mol", AcidsMoles.Base);
                }
                if (run >= 1) Board.Span(1, 0, beads, false, "HCl used\n" + (real ? Num(Acid, 4) : "?") + " mol", AcidsMoles.Acid);
            }
            Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Weak base", Marks = 2, Ask = "The cleaner is a concentrated solution, but ammonia is a weak base. What does weak base mean?",
                Options = new[] { "It ionises incompletely in water and forms a low concentration of OH<sup>−</sup> ions", "It has a small number of moles in each dm³ of water", "It ionises completely in water and forms a high concentration of OH<sup>−</sup> ions", "It can take only one proton" },
                Why = "Most NH₃ molecules stay as molecules in water. That is true for a concentrated and for a dilute solution.",
                Slips = { new Slip { Option = 1, Code = "weak-is-dilute", Help = "That is a dilute solution. This cleaner is concentrated, and ammonia is still weak." }, new Slip { Option = 2, Code = "strong-base-definition", Help = "That is a strong base." } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Conjugate acid of ammonia", Marks = 1, Ask = "Write down the formula of the conjugate acid of NH<sub>3</sub>.",
                Options = new[] { "NH<sub>4</sub><sup>+</sup>", "NH<sub>2</sub><sup>−</sup>", "OH<sup>−</sup>", "HCl" },
                Why = "A base becomes its conjugate acid when it takes one proton: NH₃ + H⁺ → NH₄⁺.",
                Slips = { new Slip { Option = 1, Code = "conjugate-base-given", Help = "Here NH₃ lost a proton. A base takes one." }, new Slip { Option = 2, Code = "wrong-pair", Help = "OH⁻ is the conjugate base of water." } },
                Show = Watch(3, 3, "Each NH₃ takes one H⁺. What does it become?")
            });
            Questions.Add(sample = new Question
            {
                Number = "1.3", Concept = "Moles of ammonia in the sample", Marks = 3, Unit = "mol", Ask = $"Calculate the number of moles of NH<sub>3</sub> in the {Num(Sample)} cm³ sample.",
                Why = "NH<sub>3</sub> and HCl react 1 : 1.", Answer = () => Acid, Within = 0.01,
                Slips = { new Slip { Code = "sample-volume", Value = () => c * Sample / 1000, Help = "You used the concentration of the acid with the volume of the ammonia. Use the volume of the acid." }, new Slip { Code = "cm3-not-dm3", Value = () => Acid * 1000, Help = "Change cm³ to dm³." } },
                Working = () => new[] { "n(HCl) = cV", $"n(HCl) = ({Num(c)})({Num(v / 1000, 4)}) = {Num(Acid, 4)} mol", $"n(NH<sub>3</sub>) = n(HCl) = {Num(Acid, 4)} mol" },
                Show = Watch(3, 4, "Watch the beads: how many HCl go to each NH₃?"),
                Prove = See(4, 0.5, "The board is to scale now. Each blue bead has one red partner.")
            });
            Questions.Add(thin = new Question
            {
                Number = "1.4", Concept = "Concentration of the diluted solution", Marks = 2, Unit = "mol·dm⁻³", Ask = "Calculate the concentration of NH<sub>3</sub> in the diluted solution.",
                Why = "The sample has the same concentration as the rest of the diluted solution.", Answer = () => Thin, Within = 0.01,
                Slips = { new Slip { Code = "acid-volume", Value = () => Acid / (v / 1000), Help = "That is the concentration of the acid. The ammonia was in 20 cm³." }, new Slip { Code = "flask-volume", Value = () => Acid / (Made / 1000), Help = "These moles were in the 20 cm³ sample, not in all 250 cm³." } },
                Working = () => new[] { "c = n/V", $"c = {Num(Acid, 4)}/{Num(Sample / 1000)}", $"c = {Num(Thin, 4)} mol·dm⁻³" },
                Show = See(2, 0.75, "All the ammonia of the sample came out of 20 cm³ of the diluted solution.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Ammonia in the cleaner", Marks = 5, Unit = "g", Ask = "Calculate the mass of NH<sub>3</sub> in 1 dm³ of the cleaner from the bottle.",
                Why = $"The water spread the same moles through {Num(Made / Taken)} times the volume. So the cleaner is {Num(Made / Taken)} times as concentrated as the diluted solution.", Answer = () => Thick * 17, Within = 0.01,
                Slips = { new Slip { Code = "dilution-forgotten", Value = () => Thin * 17, Help = "That is for the diluted solution. Bongani added water to the cleaner first." }, new Slip { Code = "diluted-wrong-way", Value = () => Thin * Taken / Made * 17, Help = "Is the cleaner more or less concentrated than the diluted solution?" }, new Slip { Code = "moles-not-mass", Value = () => Thick, Help = "That is the number of moles in 1 dm³. Use m = nM." } },
                Working = () => new[] { "n(NH<sub>3</sub>) before = n(NH<sub>3</sub>) after dilution", "c<sub>1</sub>V<sub>1</sub> = c<sub>2</sub>V<sub>2</sub>", $"c<sub>1</sub>({Num(Taken)}) = ({Num(Thin, 4)})({Num(Made)})", $"c<sub>1</sub> = {Num(Thick, 3)} mol·dm⁻³", $"m = nM = ({Num(Thick, 3)})(17) = {Num(Thick * 17)} g in 1 dm³" },
                Show = Watch(1, 1, "Compare the two drops while the water goes in. How does the number of NH₃ in one drop change?"),
                Prove = See(1, 0.99, $"Count the NH₃ in the two lenses: 20 before and 2 after. The cleaner is {Num(Made / Taken)} times as concentrated.")
            });
            Questions.Add(end = new Question
            {
                Number = "1.6", Concept = "pH at the end point", Marks = 3, Ask = "At the end point the flask holds a solution of ammonium chloride, NH<sub>4</sub>Cl. Is its pH greater than 7, equal to 7 or less than 7?",
                Options = new[] { "Less than 7: NH<sub>4</sub><sup>+</sup>(aq) + H<sub>2</sub>O(l) ⇌ NH<sub>3</sub>(aq) + H<sub>3</sub>O<sup>+</sup>(aq)", "Greater than 7: NH<sub>4</sub><sup>+</sup>(aq) + OH<sup>−</sup>(aq) ⇌ NH<sub>3</sub>(aq) + H<sub>2</sub>O(l)", "Equal to 7: all the acid and all the base have reacted", "Less than 7: Cl<sup>−</sup>(aq) + H<sub>2</sub>O(l) ⇌ HCl(aq) + OH<sup>−</sup>(aq)" },
                Why = "The ammonium ion is the conjugate acid of a weak base. It gives protons to water: this is hydrolysis. The H₃O⁺ ions make the solution slightly acidic.",
                Slips = { new Slip { Option = 2, Code = "end-point-always-seven", Help = "Only a strong acid with a strong base gives pH 7. Can NH₄⁺ react with water?" }, new Slip { Option = 3, Code = "chloride-hydrolysis", Help = "Cl⁻ comes from a strong acid. It does not react with water." }, new Slip { Option = 1, Code = "ammonia-still-there", Help = "Ammonia is basic, but it has all reacted. What does NH₄⁺ do in water?" } },
                Show = See(5, 0.6, "These ions are in the flask now. Which one could give a proton to water?"),
                Prove = See(5, 0.6, "One NH₄⁺ ion has given a proton to a water molecule. Find the H₃O⁺ ion. In a real drop only about 1 in 10 000 NH₄⁺ ions does this.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Water in the burette", Marks = 2, Ask = "Bongani rinses the burette with water just before he fills it with HCl. Some water is left inside. How does this affect the concentration of ammonia that he calculates?",
                Options = new[] { "It is too high, because a larger volume of the diluted acid is needed", "It is too low, because the acid in the burette is more dilute", "It is correct, because the moles of ammonia did not change", "It is too low, because water reacts with the acid" },
                Why = "The water makes the HCl more dilute, so more of it must run in. He multiplies this larger volume by the old concentration, and the answer is too high.",
                Slips = { new Slip { Option = 1, Code = "dilute-gives-low", Help = "The acid is more dilute. Will he need more or less of it?" }, new Slip { Option = 2, Code = "burette-like-flask", Help = "Water in the flask would not matter. Water in the burette changes the acid." } }
            });
        }
    }
}
