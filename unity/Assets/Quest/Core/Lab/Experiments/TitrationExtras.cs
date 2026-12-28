using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The parts of a titration question that the papers add around the calculation (docs/exam-scenarios/acids-subquestions.md):
    /// a solution diluted before it is titrated, the water of crystallisation of oxalic acid, readings of a burette, and the
    /// effect of a mistake on the answer. Each part runs on the bench, one step at a time, and a board on the wall keeps the
    /// numbers.
    /// </summary>
    public class TitrationExtras : AcidsExperiment
    {
        public const int Dilute = 0, Crystals = 1, ReadPart = 2, Mistakes = 3;
        public static readonly string[] Parts = { "1 Diluted first", "2 Water of crystallisation", "3 Burette readings", "4 Mistakes" };
        public static readonly (string name, string titre, string answer, int effect)[] Errors =
        {
            ("The burette is rinsed with water, not with the NaOH", "The NaOH is diluted, so more of it is needed: the volume is larger.", "higher", 0),
            ("The flask is rinsed with the acid before the acid is pipetted into it", "There is more acid in the flask, so more NaOH is needed: the volume is larger.", "higher", 0),
            ("Water is added to the flask to wash the sides", "The moles of acid in the flask don't change, so the same volume of NaOH is needed.", "the same", 2),
            ("The pipette is rinsed with water, not with the acid", "The acid in the pipette is diluted, so there is less acid in the flask: the volume is smaller.", "lower", 1),
            ("The titration goes past the end point: the flask is dark pink", "More NaOH than needed was added: the volume is larger.", "higher", 0),
            ("An air bubble in the tip of the burette comes out during the titration", "The burette reads a larger volume than the NaOH that went into the flask.", "higher", 0)
        };
        public static readonly string[] Effects = { "Higher than the true value", "Lower than the true value", "No change" };
        public const double BaseC = 0.1, Aliquot = 25, Flask = 250, OxalicM = 126;

        // The numbers of this learner.
        public double Stock { get; private set; }          // mol·dm⁻³ of the HCl before it is diluted
        public double Mass { get; private set; }           // g of H₂C₂O₄·2H₂O in 250 cm³
        public double First { get; private set; }          // the first reading of the burette
        public double DiluteTitre => Aliquot * Stock / 10 / BaseC;
        public double CrystalTitre => 2 * Mass / OxalicM / 10 / BaseC * 1000;
        public double Titre => part.Index == Crystals ? CrystalTitre : DiluteTitre;
        public double Mistaken(int e) => Errors[e].effect == 2 ? DiluteTitre : Errors[e].effect == 0 ? DiluteTitre * (e == 4 ? 1.08 : e == 5 ? 1.05 : 1.12) : DiluteTitre * 0.9;

        LabChoice part, mistake; int step; bool recorded;
        Prop bottle, vol, pipette, flask, burette, balance, boat, pile; Sign board, bottleName, volName, flaskName, scale;
        Shape rightBar, wrongBar, frame;
        public int Done => step;
        public int StepsInPart => part.Index == Dilute ? 4 : part.Index == Crystals ? 4 : part.Index == ReadPart ? 2 : 1;
        public int Part => part.Index;

        public override string Id => "titration-extras";
        public override string Title => "Titration extras: dilution, crystals, readings and mistakes";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Practise the parts that papers add around a titration: a solution diluted before it is titrated, the water of crystallisation of oxalic acid, readings of a burette, and how a mistake changes the answer.";
        public override string[] Method => new[]
        {
            "Choose a part. Press Next step and watch the bench; the board on the wall keeps the numbers.",
            "Diluted first: 25 cm³ of the acid is made up to 250 cm³, and 25 cm³ of that is titrated with 0,1 mol·dm⁻³ NaOH.",
            "Water of crystallisation: oxalic acid crystals are weighed, made up to 250 cm³, and 25 cm³ is titrated.",
            "ReadPart and mistakes: read the burette before and after, and choose a mistake to see what it does to the volume and the answer."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The volume of NaOH added"), ("Dependent", "The colour of the indicator, and the concentration worked out"), ("Controlled", "The volumes of the pipette and the volumetric flask, and the indicator")
        };
        public override string[] Safety => new[] { "Wear goggles. Never pipette by mouth: use a pipette filler.", "Oxalic acid is poisonous. Wash your hands after weighing it." };
        public override string Model => "The steps are much faster than in a real laboratory. Phenolphthalein turns pink at the end point. Oxalic acid crystals are H₂C₂O₄·2H₂O. The mistakes are shown with sizes that are easy to see, not with real sizes.";
        public override string[] DataSheet => new[] { "n = cV and n = m/M", "c₁V₁ = c₂V₂ for a dilution", "H₂C₂O₄ + 2NaOH → Na₂C₂O₄ + 2H₂O", "HCl + NaOH → NaCl + H₂O", "M(H₂C₂O₄) = 90 g·mol⁻¹, M(H₂O) = 18 g·mol⁻¹" };

        protected override void Build()
        {
            Stock = 0.04 * Random.Next(18, 36);
            Mass = 0.05 * Random.Next(24, 37);
            First = 0.1 * Random.Next(2, 19);
            Scene.Look(0, 2.4, 0, 11.6, 0, 6);
            bottle = Scene.Add("Bottle", -2.6, 0, -0.4); bottleName = Scene.Display(bottle, "Label", 0.11, "B91C1C");
            balance = Scene.Add("Balance", -2.5, 0, -0.2); boat = Scene.Add("WeighBoat"); pile = Scene.Add("CrystalPile"); pile.Scale = 0.5; pile["Crystals"].Colour = "F8FAFC";
            scale = Scene.Display(balance, "Display", 0.2);
            vol = Scene.Add("VolumetricFlask", -1.1, 0, -0.2); vol.Liquid.Colour = "E0EEF7"; vol.Liquid.Alpha = 0.5; volName = Scene.Label("", -1.1, 2.15, -0.2, 0.13);
            pipette = Scene.Add("Pipette", Rest.X, Rest.Y, Rest.Z); pipette.Turn = Lying; pipette.Liquid.Colour = "E0EEF7";
            flask = Scene.Add("Flask", 1.6, 0, 0); flask.Liquid.Alpha = 0.6; flaskName = Scene.Label("", 1.6, 1.55, 0, 0.13);
            Scene.Add("Stand", 1.6)["Clamp"].Move = new V3(0, 2.7, 0);
            burette = Scene.Add("Burette", 1.6, 1.42, 0); burette.Scale = 0.62; burette.Liquid.Colour = "DCEBF5"; burette.Liquid.Alpha = 0.6; burette.Tap = "next";
            board = Scene.Label("", -1.6, 4.3, 0.9, 0.13, "0F172A"); board.Pixels = 12;
            frame = Scene.Shape("F1F5F9", 1, true).Panel(2.2, 0.9); frame.At = new V3(-1.6, 3.15, 0.93);
            rightBar = Scene.Shape("15803D", 1, true).Panel(1, 0.2); wrongBar = Scene.Shape("DC2626", 1, true).Panel(1, 0.2);

            part = Choice("part", "Part", Parts, Fresh);
            mistake = Choice("mistake", "The mistake", Errors.Select(e => e.name).ToArray(), Fresh); mistake.Visible = () => part.Index == Mistakes;
            var next = Button("next", "Next step", Next, true); next.Enabled = () => !Busy; next.Text = () => step >= StepsInPart ? "Start again" : "Next step";
            Read("Burette at the start", () => One(First) + " cm³");
            Read("Burette now", () => One(First + (Titrated ? Shown : 0)) + " cm³");
            Read("NaOH added", () => step >= StepsInPart ? One(Shown) + " cm³" : "–");
            Table.Columns = new[] { new Column("Part"), new Column("NaOH added", "cm³", 1), new Column("Answer") };
            Table.Needed = 2; Table.MaxRows = 8;
            Fresh();
            Ask();
        }

        bool Titrated => part.Index == ReadPart ? step >= 1 && !Busy : step >= StepsInPart && !Busy;
        static readonly V3 Rest = new V3(0.1, 0.13, -0.9), Lying = new V3(0, 0, 90);
        double Shown => part.Index == Mistakes ? Mistaken(mistake.Index) : Titre;

        void Fresh()
        {
            step = 0; recorded = false;
            int p = part.Index; bool crystals = p == Crystals;
            balance.Visible = boat.Visible = pile.Visible = scale.Visible = crystals; bottle.Visible = bottleName.Visible = !crystals;
            boat.At = balance.Anchor("Pan"); boat.Turn = V3.Zero; pile.At = boat.Anchor("Middle"); scale.Text = Num(Mass, 2) + " g";
            vol.Visible = volName.Visible = p <= Crystals; pipette.Visible = p <= Crystals; pipette.At = Rest; pipette.Turn = Lying; pipette.Liquid.Volume = 0;
            vol.Liquid.Volume = 0; volName.Text = "250 cm³";
            bottleName.Text = p == Dilute ? "HCl\nc = ?" : "HCl"; flask.Liquid.Volume = p <= Crystals ? 0 : 25; flask.Liquid.Colour = "EEF2F7";
            flaskName.Text = p <= Crystals ? "" : "25 cm³ HCl";
            SetBurette(0);
            rightBar.Visible = wrongBar.Visible = frame.Visible = p == Mistakes;
            Board();
            Message = p == Dilute ? "The acid is too concentrated to titrate. Press Next step to dilute it ten times first."
                : p == Crystals ? $"{Num(Mass, 2)} g of oxalic acid crystals, H₂C₂O₄·xH₂O, are on the balance. Press Next step to make the solution."
                : p == ReadPart ? "The flask holds 25 cm³ of the diluted HCl. Read the burette before you start: the bottom of the curve, at eye level."
                : $"{Errors[mistake.Index].name}. Predict: will the volume of NaOH be larger, smaller or the same? Then press Next step.";
        }

        void SetBurette(double used)
        {
            double cap = burette.Model.Capacity, top = cap * (1 - First / 55);
            burette.Liquid.Volume = Math.Max(0, top - cap * used / 55);
        }

        void Next()
        {
            if (Busy) return;
            if (step >= StepsInPart) { Fresh(); return; }
            int p = part.Index; step++;
            if (p == Dilute || p == Crystals)
            {
                if (step == 1 && p == Dilute)
                {
                    Carry(0.8, pipette, new V3(-2.6, 1.3, -0.4), V3.Zero);
                    Then(0.6, k => pipette.Liquid.Volume = pipette.Model.Capacity * 0.8 * k);
                    Carry(0.8, pipette, new V3(-1.1, 1.95, -0.2), V3.Zero);
                    Then(0.6, k => { pipette.Liquid.Volume = pipette.Model.Capacity * 0.8 * (1 - k); vol.Liquid.Volume = vol.Model.Capacity * 0.1 * k; });
                    Then(() => { volName.Text = "25 cm³ HCl"; Message = "25 cm³ of the acid is in the volumetric flask. Next, fill it with water to the mark."; });
                }
                else if (step == 1)
                {
                    Carry(0.8, boat, vol.Anchor("Mouth") + new V3(0.15, 0.25, 0), new V3(0, 0, 70));
                    Then(0.6, k => { pile.Visible = k < 0.5; pile.At = boat.Anchor("Middle"); vol.Liquid.Volume = vol.Model.Capacity * 0.3 * k; });
                    Carry(0.6, boat, balance.Anchor("Pan"), V3.Zero);
                    Then(() => { pile.Visible = false; volName.Text = "crystals + water"; scale.Text = "0,00 g"; Message = "The crystals are rinsed into the volumetric flask and dissolved in some water. Next, fill it to the mark."; });
                }
                else if (step == 2)
                {
                    Then(1.2, k => vol.Liquid.Volume = vol.Model.Capacity * (p == Dilute ? 0.1 : 0.3 + 0) + (vol.Model.Capacity * (p == Dilute ? 0.86 : 0.66)) * k);
                    Then(() => { volName.Text = "250 cm³"; Message = p == Dilute ? $"Filled to the mark and shaken: 250 cm³. The acid is now ten times more dilute: c = c(stock) ÷ 10." : "Filled to the mark and shaken: 250 cm³ of oxalic acid solution. Next, pipette 25 cm³ into the flask."; });
                }
                else if (step == 3)
                {
                    Carry(0.7, pipette, vol.Anchor("Mouth") + new V3(0, 0.1, 0), V3.Zero);
                    Then(0.5, k => pipette.Liquid.Volume = pipette.Model.Capacity * 0.8 * k);
                    Carry(0.8, pipette, flask.Anchor("Mouth") + new V3(0, 0.05, 0), V3.Zero);
                    Then(0.6, k => { pipette.Liquid.Volume = pipette.Model.Capacity * 0.8 * (1 - k); flask.Liquid.Volume = 25 * k; });
                    Carry(0.6, pipette, Rest, Lying);
                    Then(() => { flaskName.Text = "25 cm³ + phenolphthalein"; Message = "25 cm³ of the dilute solution is in the flask, with phenolphthalein. Next, titrate with 0,1 mol·dm⁻³ NaOH."; });
                }
                else Titrate(Titre);
            }
            else if (p == ReadPart)
            {
                if (step == 1) Titrate(Titre, false);
                else Message = $"The final reading is {One(First + Titre)} cm³. The volume added is final − first = {One(First + Titre)} − {One(First)} = {One(Titre)} cm³.";
            }
            else Titrate(Mistaken(mistake.Index));
            Board();
        }

        void Titrate(double volume, bool last = true)
        {
            Then(1.6, k => { SetBurette(volume * k); flask.Liquid.Volume = (part.Index == ReadPart || part.Index == Mistakes ? 25 : 25) + volume * k; flask.Liquid.Colour = k > 0.97 ? "F9C6E0" : "EEF2F7"; });
            Then(() =>
            {
                Board();
                if (!last) { Message = $"Faint pink: the end point. Read the burette again, then press Next step."; return; }
                var e = Errors[mistake.Index];
                Message = part.Index == Dilute ? $"Faint pink after {One(volume)} cm³ of NaOH. Work out c of the dilute acid, then multiply by 10 for the stock."
                    : part.Index == Crystals ? $"Faint pink after {One(volume)} cm³ of NaOH. Work out the moles of oxalic acid in 25 cm³, then in 250 cm³, then M and x."
                    : $"{One(volume)} cm³ of NaOH, against {One(DiluteTitre)} cm³ without the mistake. {e.titre} So the concentration worked out is {e.answer}.";
            });
        }

        void Board()
        {
            int p = part.Index; bool done = step >= StepsInPart;
            board.Text = p == Dilute ? $"25 cm³ stock → 250 cm³ (÷ 10)\n25 cm³ titrated with 0,1 mol·dm⁻³ NaOH\nNaOH added: {(done ? One(DiluteTitre) + " cm³" : "?")}"
                : p == Crystals ? $"{Num(Mass, 2)} g H₂C₂O₄·xH₂O in 250 cm³\n25 cm³ titrated with 0,1 mol·dm⁻³ NaOH\nNaOH added: {(done ? One(CrystalTitre) + " cm³" : "?")}"
                : p == ReadPart ? $"First reading: {One(First)} cm³\nFinal reading: {(step >= 2 ? One(First + Titre) + " cm³" : "?")}\nVolume added = final − first"
                : $"green: the true volume, {One(DiluteTitre)} cm³\nred: with the mistake{(done ? ", " + One(Mistaken(mistake.Index)) + " cm³" : "")}";
            if (p != Mistakes) return;
            double unit = 1.8 / 45, right = DiluteTitre * unit, wrong = done ? Mistaken(mistake.Index) * unit : 0.001;
            rightBar.Scale = new V3(right, 1, 1); rightBar.At = new V3(-2.5 + right / 2, 3.32, 0.9);
            wrongBar.Scale = new V3(Math.Max(0.001, wrong), 1, 1); wrongBar.At = new V3(-2.5 + wrong / 2, 2.98, 0.9); wrongBar.Visible = done;
        }

        protected override void Tick(double dt) => StepMoves(dt);

        protected override Cell[] Measure()
        {
            if (step < StepsInPart) { Message = "Finish the part first."; return null; }
            if (recorded) { Message = "Already recorded. Choose another part or mistake."; return null; }
            recorded = true;
            string answer = part.Index == Dilute ? $"c(stock) = {Num(Stock, 2)} mol·dm⁻³" : part.Index == Crystals ? "x = 2" : part.Index == ReadPart ? $"{One(Titre)} cm³" : Errors[mistake.Index].answer;
            return new Cell[] { Parts[part.Index], Math.Round(Shown, 1), answer };
        }

        void Put(int p, int e = 0) { part.Index = p; mistake.Index = e; Fresh(); }

        void Ask()
        {
            double v1 = Math.Round(DiluteTitre, 1), n1 = BaseC * v1 / 1000, c1 = n1 / 0.025;
            // 1. The dilution, with gaps.
            Questions.Add(new Question
            {
                Concept = "Diluted before titrating", Marks = 5, KeepOrder = true, Show = () => Put(Dilute),
                Ask = $"25 cm³ of a stock solution of HCl is made up to 250 cm³. 25 cm³ of the dilute solution needs {One(v1)} cm³ of 0,1 mol·dm⁻³ NaOH. Fill the gaps to find the concentration of the stock solution.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[] { "n(NaOH) | (0,1)(" + Num(v1 / 1000, 4) + ") = [0]", "n(HCl) in 25 cm³ | [1]", "c(dilute HCl) | n/V = [2]", "c(stock HCl) | [3]" },
                    All = new[]
                    {
                        new Gap($"{Sci(n1)} mol", $"{Num(0.1 * v1, 2)} mol", $"{Sci(n1 * 10)} mol") { Help = "n = cV, with V in dm³." },
                        new Gap($"{Sci(n1)} mol, as HCl : NaOH = 1 : 1", $"{Sci(n1 / 2)} mol", $"{Sci(2 * n1)} mol") { Help = "HCl + NaOH → NaCl + H₂O: one to one." },
                        new Gap($"{Sci(n1)} ÷ 0,025 = {Num(c1, 3)} mol·dm⁻³", $"{Sci(n1)} ÷ 0,25 = {Num(c1 / 10, 4)} mol·dm⁻³", $"{Sci(n1)} × 0,025") { Help = "The moles are in the 25 cm³ in the flask." },
                        new Gap($"{Num(c1, 3)} × 10 = {Num(c1 * 10, 2)} mol·dm⁻³", $"{Num(c1, 3)} mol·dm⁻³", $"{Num(c1, 3)} ÷ 10 = {Num(c1 / 10, 4)} mol·dm⁻³") { Help = "The stock was diluted ten times (25 to 250 cm³), so it is ten times MORE concentrated." }
                    }
                },
                Why = $"n(HCl) = {Sci(n1)} mol in 25 cm³, so the dilute acid is {Num(c1, 3)} mol·dm⁻³ and the stock is ten times that: {Num(c1 * 10, 2)} mol·dm⁻³."
            });

            // 2. The same with other numbers, typed.
            double v2 = 0.5 * Random.Next(36, 70), made = new[] { 100.0, 250, 500 }[Random.Next(3)], taken = new[] { 10.0, 20, 25 }[Random.Next(3)], factor = made / taken, stock2 = BaseC * v2 / 25 * factor;
            Questions.Add(new Question
            {
                Concept = "The concentration of the stock", Marks = 4, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Put(Dilute),
                Ask = $"{Num(taken, 0)} cm³ of a stock solution of HCl is diluted to {Num(made, 0)} cm³ in a volumetric flask. 25 cm³ of the dilute solution needs {One(v2)} cm³ of 0,1 mol·dm⁻³ NaOH. Calculate the concentration of the stock solution.",
                Answer = () => stock2,
                Slips =
                {
                    new Slip { Code = "dilute-only", Value = () => BaseC * v2 / 25, Help = "That is the DILUTE acid. The stock is more concentrated: c₁V₁ = c₂V₂." },
                    new Slip { Code = "divided", Value = () => BaseC * v2 / 25 / factor, Help = $"The stock was diluted from {Num(taken, 0)} to {Num(made, 0)} cm³, so it is {Num(factor, 1)} times MORE concentrated." }
                },
                Working = () => new[] { $"n(NaOH) = (0,1)({Num(v2 / 1000, 4)}) = {Sci(BaseC * v2 / 1000)} mol = n(HCl) in 25 cm³", $"c(dilute) = {Sci(BaseC * v2 / 1000)} ÷ 0,025 = {Num(BaseC * v2 / 25, 4)} mol·dm⁻³", $"c(stock) × {Num(taken, 0)} = {Num(BaseC * v2 / 25, 4)} × {Num(made, 0)}, so c(stock) = {Num(stock2, 3)} mol·dm⁻³" }
            });

            // 3 and 4. Water of crystallisation.
            double v3 = Math.Round(CrystalTitre, 1), nb3 = BaseC * v3 / 1000, na3 = nb3 / 2, total3 = na3 * 10, m3 = Mass / total3, x3 = (m3 - 90) / 18;
            Questions.Add(new Question
            {
                Concept = "The molar mass of the crystals", Marks = 5, Unit = "g·mol⁻¹", Within = 0.02, Show = () => Put(Crystals),
                Ask = $"{Num(Mass, 2)} g of oxalic acid crystals, H₂C₂O₄·xH₂O, is dissolved and made up to 250 cm³. 25 cm³ of the solution needs {One(v3)} cm³ of 0,1 mol·dm⁻³ NaOH: H₂C₂O₄ + 2NaOH → Na₂C₂O₄ + 2H₂O. Calculate the molar mass of the crystals.",
                Answer = () => m3,
                Slips =
                {
                    new Slip { Code = "wrong-ratio", Value = () => Mass / (nb3 * 10), Help = "H₂C₂O₄ : NaOH = 1 : 2. There are half as many moles of the acid as of NaOH." },
                    new Slip { Code = "sample-only", Value = () => Mass / na3, Help = "Only 25 cm³ of the 250 cm³ was titrated. The crystals made all 250 cm³: ten times as many moles." }
                },
                Working = () => new[] { $"n(NaOH) = (0,1)({Num(v3 / 1000, 4)}) = {Sci(nb3)} mol", $"n(H₂C₂O₄) in 25 cm³ = ½ × {Sci(nb3)} = {Sci(na3)} mol", $"in 250 cm³: {Sci(total3)} mol", $"M = m ÷ n = {Num(Mass, 2)} ÷ {Sci(total3)} = {Num(m3, 0)} g·mol⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "The water of crystallisation", Marks = 2, Unit = "", WithinAmount = 0.2, Show = () => Put(Crystals),
                Ask = "Use your molar mass of H₂C₂O₄·xH₂O. M(H₂C₂O₄) = 90 g·mol⁻¹ and M(H₂O) = 18 g·mol⁻¹. Calculate x.",
                Answer = () => x3,
                Slips = { new Slip { Code = "no-subtract", Value = () => m3 / 18, Help = "First take away the 90 g·mol⁻¹ of H₂C₂O₄. The rest is the water." } },
                Working = () => new[] { $"90 + 18x = {Num(m3, 0)}", $"18x = {Num(m3 - 90, 0)}", $"x = {Num(x3, 1)}, so x = 2" }
            });

            // 5. Burette readings.
            double first5 = 0.1 * Random.Next(10, 50), vol5 = 0.1 * Random.Next(180, 320), last5 = first5 + vol5;
            Questions.Add(new Question
            {
                Concept = "Volume from two burette readings", Marks = 1, Unit = "cm³", WithinAmount = 0.05, Show = () => Put(ReadPart),
                Ask = $"The first reading of a burette is {One(first5)} cm³ and the final reading is {One(last5)} cm³. What volume was added?",
                Answer = () => vol5,
                Slips =
                {
                    new Slip { Code = "final-only", Value = () => last5, Help = "The burette didn't start at 0. Volume added = final reading − first reading." },
                    new Slip { Code = "added-readings", Value = () => last5 + first5, Help = "Subtract the readings, don't add them." }
                },
                Working = () => new[] { "Volume added = final reading − first reading", $"= {One(last5)} − {One(first5)} = {One(vol5)} cm³" }
            });
            Questions.Add(new Question
            {
                Concept = "How to read a burette", Marks = 1, Show = () => Put(ReadPart),
                Ask = "How do you read a burette of colourless solution correctly?",
                Options = new[] { "At eye level, at the bottom of the curved surface", "At eye level, at the top of the curved surface where it touches the glass", "From above, at the bottom of the curved surface" }, Right = 0,
                Why = "Read the bottom of the meniscus with your eye level with it. From above or below, the reading moves (parallax).",
                Slips = { new Slip { Option = 2, Code = "parallax", Help = "From above, the scale seems to move against the liquid. Bring your eye level with the meniscus." } }
            });

            // 6 to 8. Mistakes.
            foreach (var (e, concept) in new[] { (0, "A burette rinsed with water"), (3, "A pipette rinsed with water"), (2, "Water added to the flask") })
            {
                var err = Errors[e];
                Questions.Add(new Question
                {
                    Concept = concept, Marks = 2, Show = () => Put(Mistakes, e),
                    Ask = $"The acid in the flask is titrated with NaOH from the burette. {err.name}. How does this change the concentration of the acid that is worked out?",
                    Options = Effects, Right = err.effect,
                    Why = err.titre + $" The concentration worked out is {err.answer}.",
                    Slips = { new Slip { Option = err.effect == 0 ? 1 : 0, Code = "effect-reversed", Help = "Think first about the volume of NaOH that is read off. A larger volume gives a larger answer for the acid." } }
                });
            }
        }

        static string Sci(double v) => ElectrochemText.Sci(v, 2);

        // ---- for the tests
        public int MistakeIndex => mistake.Index;
    }
}
