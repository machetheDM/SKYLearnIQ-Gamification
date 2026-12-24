using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Crystals of hydrated sodium carbonate are dissolved, and a sample is titrated. The mass that is not sodium
    /// carbonate is water, which gives x in Na₂CO₃·xH₂O. One bead on the board is 0,0002 mol.
    /// </summary>
    public class ExamAcidsWashingSoda : AcidsTitration
    {
        const double Sample = 25;
        // mol·dm⁻³ and cm³ of HCl, the first reading, and x
        static readonly (double c, double v, double start, int x)[] sets = { (0.1, 24, 1.2, 10), (0.1, 24, 0.8, 7), (0.12, 25, 2.1, 10), (0.08, 25, 1.5, 7), (0.12, 20, 3.4, 10), (0.1, 28, 1.6, 1) };
        double c, v, start, mass; int x;
        double Acid => c * v / 1000;
        double InSample => Acid / 2;
        double All => InSample * Made / Sample;
        double Dry => All * 106;
        double X => (mass - Dry) / 18 / All;

        Prop boat, pile; Sign display; V3 pan;
        Question acid, inSample, dry, water;

        public override string Id => "exam-acids-washing-soda";
        public override string Title => "How much water is in the crystals?";
        public override string Aim => "Titrate a solution of washing soda. Find how many water molecules go with each unit of sodium carbonate.";
        public override string[] Problem => new[]
        {
            "Washing soda is hydrated sodium carbonate, Na<sub>2</sub>CO<sub>3</sub>·xH<sub>2</sub>O. The crystals contain water, and x is a whole number.",
            $"Lerato dissolves {Fix(mass, 2)} g of the crystals in distilled water and makes {Num(Made)} cm³ of a standard solution. She puts {Num(Sample)} cm³ of this solution in a conical flask and adds a few drops of methyl orange.",
            $"She titrates the sample with a {Num(c)} mol·dm⁻³ hydrochloric acid solution. The burette reading is {Fix(start, 1)} cm³ at the start and {Fix(start + v, 1)} cm³ at the end point. The balanced equation is:",
            "Na<sub>2</sub>CO<sub>3</sub>(aq) + 2HCl(aq) → 2NaCl(aq) + H<sub>2</sub>O(l) + CO<sub>2</sub>(g)"
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P2, question 7", "NSC May/June 2024 P2, question 7.1" };
        public override string Model => "A learner would stir the crystals in a beaker first, and would repeat the titration. The titration here runs faster than a real one.";
        public override string[] DataSheet => new[] { "c = n/V", "n = m/M", "M(Na<sub>2</sub>CO<sub>3</sub>) = 106 g·mol⁻¹", "M(H<sub>2</sub>O) = 18 g·mol⁻¹" };

        protected override void Build()
        {
            (c, v, start, x) = sets[Random.Next(sets.Length)]; mass = Math.Round(All * (106 + 18 * x), 2);
            Rig();
            var balance = Scene.Add("Balance", -3.0, 0, -0.3); balance.Scale = 0.85; display = Scene.Display(balance, "Display", 0.2, "8CF5B0"); pan = balance.Anchor("Pan");
            boat = Scene.Add("WeighBoat", pan.X, pan.Y, pan.Z); pile = Scene.Add("CrystalPile", pan.X, pan.Y, pan.Z); boat.Tap = pile.Tap = "play";
            Ask();
            Story((2, "Weigh crystals", "The balance shows the mass of the crystals: sodium carbonate and water together. Press Play."),
                (5, "Make solution", $"The crystals dissolve, and water fills the flask up to the {Num(Made)} cm³ mark."),
                (5, "25 cm³ sample", $"The pipette takes {Num(Sample)} cm³ of the solution. Each blue pair on the board is one CO₃²⁻: it can take 2 H⁺."),
                (6, "HCl runs in", "Each HCl gives one H⁺. The red beads on the board come from the burette."),
                (2.5, "End point", "All the CO₃²⁻ has reacted. The indicator changes from yellow to orange."));
        }

        protected override void Pose(double dt)
        {
            double lift = Part(1, 0, 0.16) - Part(1, 0.3, 0.45), tip = Part(1, 0.14, 0.22) - Part(1, 0.26, 0.34), fall = Clamp((Part(1) - 0.18) / 0.08), melt = Part(1, 0.3, 0.85);
            var mouth = Volumetric.Anchor("Mouth"); var over = mouth + new V3(-0.5, 0.35, 0);
            Carry(boat, pan, over, lift, 0.4); boat.Turn = new V3(0, 0, -65 * tip);
            pile.At = fall > 0 ? V3.Lerp(over + new V3(0.4, 0, 0), new V3(mouth.X, 0.07, mouth.Z), fall * fall) : boat.At + V3.Up * 0.02; pile.Scale = (1 - 0.45 * Math.Min(1, fall * 3)) * Math.Pow(1 - melt, 0.5); pile.Visible = melt < 0.98;
            display.Text = Fix(lift > 0.02 || fall > 0 ? 0 : mass, 2) + " g";
            double filled = Made * Fill(Clamp((Part(1) - 0.4) / 0.6));
            var (taken, given) = Transfer(Part(2), new V3(VolumetricAt.X, 0.85, VolumetricAt.Z), new V3(Here.X, 0.95, Here.Z), Sample, "D9ECF5");
            Volumetric.Liquid.Volume = filled - Sample * taken; Volumetric.Liquid.Colour = "D9ECF5";
            double run = Clamp((Part(3) - 0.2) / 0.8); Flask.Liquid.Volume = Sample * given + v * run;
            double ran = Titrate(Part(3, 0, 0.16), run, start, v), volume = Sample + ran;
            Flask.Liquid.Colour = Indicator.MethylOrange.Colour(AcidBase.PH(2 * InSample / volume * 1000, c * ran / volume, new AcidBase.Weak(InSample / volume * 1000, 0, AcidBase.Carbonic1, AcidBase.Carbonic2)));

            Scene.Dots.Clear();
            const string salt = "64748B", wet = "38A3DB";
            if (StepNow < 2)
            {
                bool one = water.Closed, real = dry.Closed;
                if (one) { Board.Begin(12, "1 grey bead = 1 Na₂CO₃     1 light blue bead = 1 H₂O"); Board.Row((1, salt), (x, wet)); Board.Span(0, 0, 1 + x, true, $"Na₂CO₃·{(x == 1 ? "" : x.ToString())}H₂O", AcidsMoles.Ink); }
                else
                {
                    int part = real ? (int)Math.Round(20 * Dry / mass) : 8;
                    Board.Begin(20, real ? "The length of the row is the mass" : "The two parts are not to scale"); Board.Row((part, salt), (20 - part, wet));
                    Board.Span(0, 0, 20, true, $"crystals: {Fix(mass, 2)} g", AcidsMoles.Ink);
                    Board.Span(1, 0, part, false, $"Na₂CO₃\n{(real ? Num(Dry) : "?")} g", salt); Board.Span(2, part, 20, false, $"water\n{(real ? Num(mass - Dry) : "?")} g", "0369A1");
                }
            }
            else
            {
                bool real = inSample.Closed; int beads = real ? (int)Math.Round(Acid * 5000) : 16;
                Board.Begin(Math.Max(12, beads), real ? "1 red bead = 0,0002 mol of HCl" : "The number of beads is not to scale");
                if (given > 0.5)
                {
                    Board.Top(beads, AcidsMoles.Base, 2, "334155", new AcidsMoles.Team { Units = beads, Colour = AcidsMoles.Acid, Go = run, From = Under + V3.Up * 1.3 });
                    Board.Span(0, 0, beads, true, "CO₃²⁻ in the sample: " + (real ? Num(InSample, 5) : "?") + " mol", AcidsMoles.Base);
                }
                if (run >= 1) Board.Span(1, 0, beads, false, "HCl used\n" + (acid.Closed ? Num(Acid, 4) : "?") + " mol", AcidsMoles.Acid);
            }
            Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Standard solution", Marks = 1, Ask = "What is a standard solution?",
                Options = new[] { "A solution of precisely known concentration", "A solution with a concentration of 1 mol·dm⁻³", "A solution at 25 °C", "A solution with a volume of exactly 250 cm³" },
                Why = "Lerato knows the mass of the crystals and the volume of the solution, so the solution always has the same known mass in each dm³.",
                Slips = { new Slip { Option = 1, Code = "standard-is-one-molar", Help = "It can have any concentration, as long as you know it exactly." } },
                Show = Watch(1, 1, "Lerato weighs the crystals, and she fills the flask exactly to the mark.")
            });
            Questions.Add(acid = new Question
            {
                Number = "1.2", Concept = "Moles of hydrochloric acid", Marks = 3, Unit = "mol", Ask = "Calculate the number of moles of HCl that react with the sample.",
                Why = "The volume that ran out of the burette is the difference between the two readings.",
                Answer = () => Acid, Within = 0.01,
                Slips = { new Slip { Code = "final-reading", Value = () => c * (start + v) / 1000, Help = "The burette did not start at zero. Subtract the first reading." }, new Slip { Code = "sample-volume", Value = () => c * Sample / 1000, Help = "That is the volume of the other solution. Use the burette readings." }, new Slip { Code = "cm3-not-dm3", Value = () => Acid * 1000, Help = "Change cm³ to dm³." } },
                Working = () => new[] { $"V = {Fix(start + v, 1)} − {Fix(start, 1)} = {Fix(v, 1)} cm³ = {Num(v / 1000, 4)} dm³", "n = cV", $"n = ({Num(c)})({Num(v / 1000, 4)}) = {Num(Acid, 4)} mol" },
                Show = Watch(3, 3, "Watch the level in the burette go down. Where did it start, and where does it stop?")
            });
            Questions.Add(inSample = new Question
            {
                Number = "1.3", Concept = "Moles of sodium carbonate in the sample", Marks = 2, Unit = "mol", Ask = $"Calculate the number of moles of Na<sub>2</sub>CO<sub>3</sub> in the {Num(Sample)} cm³ sample.",
                Why = "Each CO<sub>3</sub><sup>2−</sup> ion takes two H<sup>+</sup> ions.",
                Answer = () => InSample, Within = 0.01,
                Slips = { new Slip { Code = "ratio-one-to-one", Value = () => Acid, Help = "Look at the equation: how many HCl does one Na₂CO₃ need?" }, new Slip { Code = "ratio-upside-down", Value = () => 2 * Acid, Help = "There are fewer moles of Na₂CO₃ than of HCl." } },
                Working = () => new[] { "n(Na<sub>2</sub>CO<sub>3</sub>) : n(HCl) = 1 : 2", $"n(Na<sub>2</sub>CO<sub>3</sub>) = ½({Num(Acid, 4)}) = {Num(InSample, 5)} mol" },
                Show = Watch(3, 4, "Look at one blue pair. How many red beads does it take?"),
                Prove = See(4, 0.5, "The board is to scale now. Count the blue pairs: each pair is 0,0002 mol of Na₂CO₃.")
            });
            Questions.Add(dry = new Question
            {
                Number = "1.4", Concept = "Mass of sodium carbonate", Marks = 4, Unit = "g", Ask = $"Calculate the mass of pure Na<sub>2</sub>CO<sub>3</sub> (without the water) in the crystals that Lerato weighed.",
                Why = $"The {Num(Made)} cm³ of solution holds {Num(Made / Sample)} times as much as the {Num(Sample)} cm³ sample.",
                Answer = () => Dry, Within = 0.01,
                Slips = { new Slip { Code = "sample-only", Value = () => InSample * 106, Help = $"That is the mass in the sample. All the crystals went into {Num(Made)} cm³." }, new Slip { Code = "one-to-one-mass", Value = () => 2 * Dry, Help = "Use the moles of Na₂CO₃, not the moles of HCl." } },
                Working = () => new[] { $"n in {Num(Made)} cm³ = {Num(InSample, 5)} × {Num(Made)}/{Num(Sample)} = {Num(All, 4)} mol", "m = nM", $"m = ({Num(All, 4)})(106) = {Num(Dry, 3)} g" },
                Show = See(2, 0.4, $"The pipette holds {Num(Sample)} cm³. The flask held {Num(Made)} cm³ when it was full to the mark."),
                Prove = See(0, 0.5, "The board shows the mass of the crystals again. Now you know both parts.")
            });
            Questions.Add(water = new Question
            {
                Number = "1.5", Concept = "The value of x", Marks = 4, Ask = "Calculate the value of x in the formula Na<sub>2</sub>CO<sub>3</sub>·xH<sub>2</sub>O. Give a whole number.",
                Why = "x compares the moles of water with the moles of Na<sub>2</sub>CO<sub>3</sub>.",
                Answer = () => x, WithinAmount = 0.2,
                Slips = { new Slip { Code = "mass-ratio", Value = () => (mass - Dry) / Dry, Help = "That is the ratio of the masses. Change both masses to moles first." }, new Slip { Code = "water-from-all", Value = () => mass / 18 / All, Help = "Only part of the mass is water. Subtract the mass of Na₂CO₃ first." } },
                Working = () => new[] { $"m(H<sub>2</sub>O) = {Fix(mass, 2)} − {Num(Dry, 3)} = {Num(mass - Dry, 3)} g", $"n(H<sub>2</sub>O) = m/M = {Num(mass - Dry, 3)}/18 = {Num((mass - Dry) / 18, 4)} mol", $"x = n(H<sub>2</sub>O)/n(Na<sub>2</sub>CO<sub>3</sub>) = {Num((mass - Dry) / 18, 4)}/{Num(All, 4)} = {Num(X)}", $"x = {x}" },
                Show = See(0, 0.5, "The crystals are made of two things. The part of the mass that is not Na₂CO₃ is water."),
                Prove = See(0, 0.5, "Count the water molecules that go with one Na₂CO₃.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Choice of indicator", Marks = 2, Ask = "Why is methyl orange (pH range 3,1–4,4) a suitable indicator for this titration?",
                Options = new[] { "A strong acid reacts with a weak base, so the pH at the equivalence point is below 7", "A strong acid reacts with a strong base, so the pH at the equivalence point is 7", "A weak acid reacts with a strong base, so the pH at the equivalence point is above 7", "It is orange in every acid and yellow in every base" },
                Why = "The indicator must change colour near the equivalence point. For a strong acid and a weak base that is in the acidic range.",
                Slips = { new Slip { Option = 1, Code = "carbonate-strong-base", Help = "HCl is strong, but the carbonate ion takes protons from only some water molecules." }, new Slip { Option = 2, Code = "strengths-swapped", Help = "Which one is strong here: the acid or the base?" } },
                Show = Watch(3, 4, "Watch the colour in the flask. The last drops change it.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Rinsing the flask", Marks = 2, Ask = "Lerato rinses the inside of the conical flask with a little distilled water during the titration. How does this affect the volume of HCl that she needs?",
                Options = new[] { "It has no effect, because the number of moles of Na<sub>2</sub>CO<sub>3</sub> in the flask stays the same", "She needs more HCl, because the volume in the flask is larger", "She needs less HCl, because the solution in the flask is more dilute", "She needs less HCl, because water also reacts with Na<sub>2</sub>CO<sub>3</sub>" },
                Why = "The water changes the concentration in the flask, but not the number of moles that must react.",
                Slips = { new Slip { Option = 1, Code = "volume-needs-acid", Help = "Water doesn't use up HCl. What does?" }, new Slip { Option = 2, Code = "dilute-needs-less", Help = "The concentration is lower, but how many moles are in the flask?" } }
            });
        }
    }
}
