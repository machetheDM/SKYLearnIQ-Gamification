using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A titration in two reactions, which books call a back titration. Impure limestone reacts with hydrochloric acid in excess:
    /// CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. The acid that is left is then titrated with sodium hydroxide: HCl + NaOH → NaCl + H₂O.
    /// One bar shows n(acid added) = n(used by the limestone) + n(left for the titration).
    /// </summary>
    public class BackTitration : BuretteExperiment
    {
        const double AcidVolume = 50, AcidConcentration = 0.4, BaseConcentration = 0.25, Sample = 1.0, M = 100;     // cm³, mol·dm⁻³, g, g·mol⁻¹
        double purity;              // the fraction of the sample that is calcium carbonate: what the learner finds
        double endpoint;            // cm³ of base for the acid that is left in this flask
        double reacted, shownPink, clock, before, fizz;
        bool indicator, recorded, known;
        enum Stage { Ready, Reacting, Done }
        Stage step;

        Prop flask, dropper, boat, pile, balance;
        Emitter tears, bubbles, powder;
        Shape frame, used, left;
        Sign barName, usedName, leftName;
        LabChoice evidence;

        public override string Id => "titration-back";
        public override string Title => "Two reactions: how much acid is left over?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the percentage of calcium carbonate in impure limestone. The limestone reacts with acid in excess, and the acid that is left over is then titrated with a base.";
        public override string[] Method => new[]
        {
            "Reaction 1: add the 1,00 g of limestone powder to the 50 cm³ of hydrochloric acid in the flask, and watch the bubbles.",
            "Say how you know that some acid is left over.",
            "Reaction 2: add phenolphthalein, and titrate the acid that is left with the sodium hydroxide in the burette, to a faint pink.",
            "Read the burette at the bottom of the meniscus and record. Repeat with a fresh flask and a new sample until two runs agree.",
            "Watch the bar: the acid that was added is the acid used by the limestone plus the acid that is left."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The sample of limestone"), ("Dependent", "Volume of sodium hydroxide needed for the acid that is left"),
            ("Controlled", "Mass of the sample, volume and concentration of the acid, concentration of the base, indicator")
        };
        public override string[] Safety => new[] { "Hydrochloric acid and sodium hydroxide are corrosive. Wear goggles and rinse splashes with water.", "The reaction gives off carbon dioxide. Add the powder slowly, so that it doesn't froth over." };
        public override string Model => "All the carbon dioxide leaves the solution, and the impurities in the limestone don't react with the acid. The flask swirls and mixes by itself, and each sample has the same mass.";
        public override string[] DataSheet => new[] { "c = n / V", "CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂", "HCl + NaOH → NaCl + H₂O", "M(CaCO₃) = 100 g·mol⁻¹", "1 dm³ = 1 000 cm³" };

        double Added0 => AcidConcentration * AcidVolume / 1000;                 // mol of HCl added: 0,02
        double Used => 2 * Sample * purity / M;                                // mol of HCl used by the limestone
        double Left => Added0 - Used;

        protected override void Build()
        {
            purity = 0.6 + 0.05 * Random.Next(0, 7);

            BenchView = (new V3(0.45, 3.05, 0), 13.8, 12, 7); FlaskView = (new V3(0.15, 1.05, 0), 4.6, 12, 10);
            AddBurette(0, 1.6, "CFE4F3");
            Scene.Add("Tile", 0, 0.12, 0);
            flask = Scene.Add("Flask", 0, 0.17, 0); flask.Tap = "limestone";
            BenchLabels.Add(Scene.Label("HCl: 50 cm³ of\n0,40 mol·dm⁻³", 0.85, 1.75, -0.4, 0.15));
            var bottle = Scene.Add("Bottle", 2.35, 0, 0.5);
            Scene.Display(bottle, "Label", 0.15).Text = "NaOH\n0,25 mol·dm⁻³";
            balance = Scene.Add("Balance", -2.2, 0, 0.3); Scene.Display(balance, "Display", 0.16, "A7F3D0").Text = "1,00 g";
            boat = Scene.Add("WeighBoat"); pile = Scene.Add("CrystalPile"); pile.Scale = 0.55; pile["Crystals"].Colour = "E7E1D3"; boat.Tap = "limestone";
            BenchLabels.Add(Scene.Label("Limestone powder", -2.2, 1.4, 0.3, 0.15));
            var phenol = Scene.Add("Dropper", 1.45, 0, -0.5); phenol.Tap = "indicator";
            BenchLabels.Add(Scene.Label("Phenolphthalein", 1.45, 1.38, -0.5, 0.15));
            dropper = Scene.Add("DropPipette", Rest.X, Rest.Y, Rest.Z); dropper.Turn = Lying; dropper.Tap = "indicator";
            tears = Scene.Emit(new Emitter { Size = 0.035, Colour = "B9D3E3", Gravity = 20, Life = 0.35 });
            bubbles = Scene.Emit(new Emitter { Colour = "C9DDEA", Size = 0.036, Life = 0.9, Speed = new V3(0, 0.55, 0), Wander = 0.1, Spread = 0.12, Alpha = 0.9 });
            powder = Scene.Emit(new Emitter { Colour = "E7E1D3", Size = 0.025, Life = 0.6, Spread = 0.03, Speed = new V3(0, -0.6, 0), Gravity = 6, Alpha = 1 });

            // The bar on the wall: the acid that was added, split into what the limestone used and what the base neutralised.
            const double bx = 1.95, by = 3.9, bz = 0.9;
            frame = Scene.Shape("CBD5E1", 1, true).Panel(BarWide + 0.08, 0.38); frame.At = new V3(bx, by, bz + 0.01);
            used = Scene.Shape("F59E0B", 1, true).Panel(1, 0.3); left = Scene.Shape("3B82F6", 1, true).Panel(1, 0.3);
            barName = Scene.Label("HCl added = HCl used + HCl left", bx, by + 0.42, bz, 0.15, "1E293B"); barName.Pixels = 12;
            usedName = Scene.Label("used in reaction 1", 0, by - 0.4, bz, 0.15, "92400E"); usedName.Pixels = 12;
            leftName = Scene.Label("neutralised in reaction 2", 0, by - 0.4, bz, 0.15, "1D4ED8"); leftName.Pixels = 12;

            var add = Button("limestone", "Add the limestone", AddLimestone, true); add.Visible = () => step == Stage.Ready; add.Enabled = () => !Busy;
            evidence = Choice("evidence", "How do you know that some acid is left over?", new[] { "The acid was added in excess, so the solution stays acidic", "The bubbles stopped", "The powder is all gone", "The solution is colourless" }, Evidence);
            evidence.Visible = () => step == Stage.Done && !known;
            var ind = Button("indicator", "Add indicator", AddIndicator, true); ind.Enabled = () => !Busy; ind.Visible = () => step == Stage.Done && known && !indicator;
            AddTap(); AddView("Bench", "Flask", "Burette scale");
            var fresh = Button("fresh", "Start a fresh flask", Fresh); fresh.Enabled = () => step == Stage.Done && !Busy && Added > 0;
            Read("Burette reading", () => "about " + Num(Level, 0) + " cm³");
            Read("Reading at the start", () => One(FirstReading) + " cm³");
            Table.Columns = new[] { new Column("Initial reading", "cm³", 1), new Column("Final reading", "cm³", 1), new Column("Volume added", "cm³", 1), new Column("Flask colour") };
            Table.Needed = 3; Table.MaxRows = 6;
            Refill(); Measured(); Place();
            Message = "Reaction 1: add the limestone powder to the hydrochloric acid in the flask.";
            Ask();
        }

        const double BarWide = 2.6;
        static readonly V3 Rest = new V3(0.95, 0.07, -1.0), Lying = new V3(0, 0, -90), BoatHome = new V3(-2.2, 0.55, 0.15);
        protected override V3 Landing => new V3(0, flask.Surface.Y, 0);
        protected override bool CanPour => step == Stage.Done && indicator;

        void Place() { boat.At = balance.Anchor("Pan"); boat.Turn = V3.Zero; pile.At = boat.Anchor("Middle"); pile.Visible = true; }

        // Each sample differs a little, as with a real balance and pipette.
        void Measured() => endpoint = Math.Max(0.5, (Left + Wobble(0.00003)) / BaseConcentration * 1000);

        void AddLimestone()
        {
            if (step != Stage.Ready) return;
            var above = new V3(-0.25, 1.75, 0);
            Carry(0.6, boat, above, V3.Zero, 0.4);
            Then(0.2, k => pile.At = boat.Anchor("Middle"));
            Then(0.7, k => { boat.Turn = new V3(0, 0, -55 * k); pile.At = boat.Anchor("Middle"); powder.At = boat.Place(new V3(0.12, 0.05, 0)); powder.Rate = 30; });
            Then(() => { powder.Rate = 0; pile.Visible = false; step = Stage.Reacting; Message = "Bubbles of carbon dioxide: CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. The orange part of the bar grows as the acid is used."; });
            Carry(0.5, boat, BoatHome, V3.Zero, 0.4);
        }

        void Evidence()
        {
            if (evidence.Index < 0) return;
            if (evidence.Index == 0) { known = true; Message = "Right. More acid was added than the limestone can use. Reaction 2: add the indicator, and titrate the acid that is left."; return; }
            Message = evidence.Index == 1 ? "The bubbles stop when all the calcium carbonate has reacted. Was there enough acid for that, or more than enough?" : evidence.Index == 2 ? "The impurities and the carbonate are both powder. Think about how much acid was put in." : "An acid and a neutral solution are both colourless. Think about how much acid was put in.";
            evidence.Index = -1;
        }

        void AddIndicator()
        {
            var above = new V3(0.13, 1.6, -0.12);
            Carry(0.5, dropper, above, new V3(0, 0, -38), 0.5);
            Then(0.6, k => { tears.At = dropper.Anchor("Tip"); tears.Rate = 5; });
            Then(() => { tears.Rate = 0; indicator = true; Message = "Phenolphthalein is colourless in the acid that is left. Open the burette tap, and stop at a faint pink that stays."; });
            Carry(0.5, dropper, Rest, Lying, 0.4);
        }

        void Fresh()
        {
            Tap.Set(0);
            Measured();
            if (Level + 1.3 * endpoint > 50) { Refill(); Message = $"A fresh flask of acid and a new sample, and the burette is full again. It reads {One(FirstReading)} cm³. Add the limestone."; }
            else { if (Table.Rows.Count > 0 && recorded) FirstReading = Table.Rows[Table.Rows.Count - 1][1].Number; else FirstReading = Math.Round(Level, 1); Message = "A fresh flask of acid and a new sample of 1,00 g. Add the limestone."; }
            Added = before = 0; recorded = indicator = false; reacted = 0; step = Stage.Ready; Place();
            if (View.Index == 2) View.Set(0);
        }

        double Pink => indicator ? 1 / (1 + Math.Exp(-(Added - endpoint - 0.05) / 0.03)) * Math.Min(1, 0.25 + Math.Max(0, Added - endpoint) * 0.35) : 0;

        protected override void Tick(double dt)
        {
            StepMoves(dt); StepBurette(dt); clock += dt;
            if (step == Stage.Reacting)
            {
                reacted = Math.Min(1, reacted + dt / 5);
                if (reacted >= 1) { step = Stage.Done; Message = known ? "The bubbles have stopped. Add the indicator, and titrate the acid that is left." : "The bubbles have stopped: all the calcium carbonate has reacted. Some powder stays, because the impurities don't react. How do you know that some acid is left over?"; }
            }
            fizz = Ease(fizz, step == Stage.Reacting ? 1 - reacted * 0.8 : 0, 4, dt);
            bubbles.At = new V3(0, 0.3, 0); bubbles.Rate = 60 * fizz; bubbles.Ceiling = flask.Surface.Y;
            double near = Added > before && indicator ? Math.Max(0, 1 - (endpoint - Added) / 5) * 0.35 : 0;
            before = Added;
            shownPink = Ease(shownPink, Math.Max(Pink, Pink < 0.2 ? near : 0), 5, dt);
            flask.Liquid.Volume = AcidVolume + Added;
            flask.Liquid.Colour = Mix(Mix(Indicator.Clear, "EEE7DA", reacted * 0.5), "E0218A", shownPink);
            flask.Liquid.Alpha = 0.55 + shownPink * 0.3;
            flask.Turn = Open || step == Stage.Reacting ? new V3(2.5 * Math.Sin(clock * 9), 0, 2.5 * Math.Cos(clock * 9)) : V3.Zero;
            Bar();
        }

        /// <summary>The bar: orange grows in reaction 1, blue in reaction 2. Together they fill it, at the equivalence point.</summary>
        void Bar()
        {
            const double bx = 1.95, by = 3.9, bz = 0.9; double start = bx - BarWide / 2;
            double a = BarWide * Used / Added0 * reacted, b = BarWide * (Left / Added0) * Math.Min(1, indicator ? Added / Math.Max(0.01, endpoint) : 0);
            bool bench = View.Index == 0;
            used.Visible = bench && a > 0.005; used.Scale = new V3(Math.Max(0.001, a), 1, 1); used.At = new V3(start + a / 2, by, bz);
            left.Visible = bench && b > 0.005; left.Scale = new V3(Math.Max(0.001, b), 1, 1); left.At = new V3(start + BarWide * Used / Added0 + b / 2, by, bz);
            frame.Visible = barName.Visible = bench;
            usedName.Visible = used.Visible; usedName.At = new V3(start + Math.Max(a, 0.9) / 2, by - 0.4, bz);
            leftName.Visible = left.Visible; leftName.At = new V3(start + BarWide * Used / Added0 + Math.Max(b, 1.2) / 2 + 0.1, by - 0.4 - (usedName.Visible ? 0.3 : 0), bz);
        }

        protected override Cell[] Measure()
        {
            if (step != Stage.Done) { Message = "First let the limestone react with the acid."; return null; }
            if (recorded) { Message = "You have already recorded this flask. Start a fresh one."; return null; }
            if (!indicator) { Message = "Without an indicator you can't see the end point."; return null; }
            if (Added < 0.05) { Message = "No base has been added yet."; return null; }
            var last = TakeReading();
            if (last == null) return null;
            recorded = true;
            string colour = Pink < 0.1 ? "Colourless" : Added - endpoint < 0.4 ? "Faint pink" : "Dark pink";
            Message = colour == "Faint pink" ? "Good end point. The blue and orange parts now fill the bar. Start a fresh flask to check your volume." : colour == "Dark pink" ? "Past the end point, so this is a rough run." : "Some acid is still left, so this is not an end point.";
            return new Cell[] { FirstReading, last.Value, Math.Round(last.Value - FirstReading, 1), colour };
        }

        List<double> Good => Table.Rows.Where(r => r[3].Text == "Faint pink").Select(r => r[2].Number).ToList();
        double Average => Good.Count > 0 ? Good.Average() : endpoint;
        double LeftFound => BaseConcentration * Average / 1000;
        double PurityFound => (Added0 - LeftFound) / 2 * M / Sample * 100;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Why the acid is in excess", Marks = 2, Ask = "Why is MORE hydrochloric acid added than the limestone can use?",
                Options = new[] { "So that all the calcium carbonate reacts, and the acid that is left can be measured", "So that the impurities react too", "So that the reaction is faster, and nothing else", "So that no titration is needed" }, Right = 0,
                Why = "With acid in excess, every bit of calcium carbonate reacts. The acid that is left is then found by titration, and the difference is the acid that the limestone used.",
                Slips = { new Slip { Option = 1, Code = "impurities-react", Help = "The impurities stay as powder. What must react completely to find the purity?" }, new Slip { Option = 3, Code = "no-titration", Help = "How would you know how much acid was used, without measuring what is left?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Moles of acid added", Marks = 2, Unit = "mol", Ask = "Calculate the number of moles of HCl that was added to the flask.",
                Answer = () => Added0,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Added0 * 1000, Help = "Change 50 cm³ to dm³ first: divide by 1 000." } },
                Working = () => new[] { "n = cV", "= (0,4)(0,05)", "= 0,02 mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Moles of acid left", Marks = 3, Unit = "mol", Within = 0.03, Ask = "Use your average volume of the faint pink runs. Calculate the number of moles of HCl that was LEFT after reaction 1.",
                Answer = () => LeftFound,
                Slips =
                {
                    new Slip { Code = "cm3-not-dm3", Value = () => LeftFound * 1000, Help = "Change the volume of base to dm³." },
                    new Slip { Code = "used-for-left", Value = () => Added0 - LeftFound, Help = "That is the acid that the limestone used. The titration measures the acid that is left." }
                },
                Working = () => new[] { "HCl : NaOH = 1 : 1", $"n(NaOH) = cV = (0,25)({Num(Average / 1000, 5)}) = {Num(LeftFound, 5)} mol", $"n(HCl left) = {Num(LeftFound, 5)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Two reactions in one calculation", Marks = 6, KeepOrder = true,
                Ask = "Another learner adds 50 cm³ of 0,4 mol·dm⁻³ HCl to 1 g of limestone. The acid that is left needs 20 cm³ of 0,25 mol·dm⁻³ NaOH. Fill the gaps to find the percentage of CaCO₃.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "n(HCl) added | = cV = (0,4)(0,05) = 0,02 mol",
                        "Reaction 2: n(HCl) left | = n(NaOH) = (0,25)(0,02) = [0]",
                        "n(HCl) used in reaction 1 | = [1]",
                        "Reaction 1: CaCO₃ : HCl = [2] | n(CaCO₃) = [3]",
                        "Mass of CaCO₃ | m = nM = [4]",
                        "Percentage of CaCO₃ | = [5]"
                    },
                    All = new[]
                    {
                        new Gap("0,005 mol", "5 mol", "0,0125 mol") { Help = "HCl and NaOH react 1 : 1. Change 20 cm³ to dm³." },
                        new Gap("0,02 − 0,005 = 0,015 mol", "0,005 mol", "0,02 + 0,005 = 0,025 mol") { Help = "The acid added is the acid used plus the acid left. Look at the bar." },
                        new Gap("1 : 2", "2 : 1", "1 : 1") { Help = "Use the equation of reaction 1, not the one of the titration." },
                        new Gap("0,0075 mol", "0,03 mol", "0,015 mol") { Help = "There is half as much CaCO₃ as HCl used." },
                        new Gap("0,75 g", "7,5 g", "0,075 g") { Help = "M(CaCO₃) = 100 g·mol⁻¹." },
                        new Gap("75 %", "0,75 %", "25 %") { Help = "Divide the mass of CaCO₃ by the mass of the sample, and multiply by 100." }
                    }
                },
                Why = "n added − n left = n used. Only the acid that was used belongs to reaction 1, so use its ratio: CaCO₃ : HCl = 1 : 2. 0,75 g of the 1 g sample is calcium carbonate."
            });
            Questions.Add(new Question
            {
                Concept = "Percentage purity", Marks = 4, Unit = "%", Within = 0.03, Ask = "Use your own results. Calculate the percentage of calcium carbonate in the limestone.",
                Answer = () => PurityFound,
                Slips =
                {
                    new Slip { Code = "forgot-subtract", Value = () => LeftFound / 2 * M / Sample * 100, Help = "That uses the acid that is LEFT. The limestone used the acid added minus the acid left." },
                    new Slip { Code = "wrong-ratio", Value = () => (Added0 - LeftFound) * 2 * M / Sample * 100, Help = "CaCO₃ : HCl = 1 : 2. Is there more or less CaCO₃ than HCl?" },
                    new Slip { Code = "titration-ratio", Value = () => (Added0 - LeftFound) * M / Sample * 100, Help = "That uses the ratio of the titration, 1 : 1. Use the ratio of reaction 1." }
                },
                Working = () => new[] { $"n(HCl) used = 0,02 − {Num(LeftFound, 5)} = {Num(Added0 - LeftFound, 5)} mol", $"n(CaCO₃) = ½ × {Num(Added0 - LeftFound, 5)} = {Num((Added0 - LeftFound) / 2, 5)} mol", $"m = nM = {Num((Added0 - LeftFound) / 2, 5)} × 100 = {Num((Added0 - LeftFound) / 2 * M, 3)} g", $"Percentage = {Num((Added0 - LeftFound) / 2 * M, 3)} ÷ 1,00 × 100 = {Num(PurityFound, 1)} %" }
            });

            Variations();
        }

        /// <summary>The ways the papers change the story: a diprotic acid, a base in excess, a pH in place of a titration, a sample
        /// of a larger flask, and an unknown metal. The numbers are new for every learner, and each one comes out exactly.</summary>
        void Variations()
        {
            // 1. A diprotic acid in excess. MgCO₃ + H₂SO₄ → MgSO₄ + H₂O + CO₂, then H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O.
            double left1 = 0.001 * Random.Next(4, 9), v1 = 2 * left1 / 0.5 * 1000, used1 = 0.02 - left1, pct1 = used1 * 84 / 1.5 * 100;
            Questions.Add(new Question
            {
                Concept = "A diprotic acid in excess", Marks = 5, Unit = "%", Within = 0.01,
                Ask = $"1,5 g of impure magnesium carbonate is added to 40 cm³ of 0,5 mol·dm⁻³ H₂SO₄, which is in excess: MgCO₃ + H₂SO₄ → MgSO₄ + H₂O + CO₂. The acid that is left needs {Num(v1, 0)} cm³ of 0,5 mol·dm⁻³ NaOH: H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O. Calculate the percentage of MgCO₃ in the sample. M(MgCO₃) = 84 g·mol⁻¹.",
                Answer = () => pct1,
                Slips =
                {
                    new Slip { Code = "titration-ratio", Value = () => (0.02 - 2 * left1) * 84 / 1.5 * 100, Help = "H₂SO₄ is diprotic: one H₂SO₄ needs two NaOH. So the acid left is HALF the moles of NaOH." },
                    new Slip { Code = "forgot-subtract", Value = () => left1 * 84 / 1.5 * 100, Help = "That is the acid that is LEFT. The carbonate used the acid added minus the acid left." },
                    new Slip { Code = "cm3-not-dm3", Value = () => (20 - left1 * 1000) * 84 / 1.5 * 100, Help = "Change 40 cm³ to dm³ before n = cV." }
                },
                Working = () => new[] { "n(H₂SO₄) added = (0,5)(0,04) = 0,02 mol", $"n(NaOH) = (0,5)({Num(v1 / 1000, 3)}) = {Num(2 * left1, 3)} mol, so n(H₂SO₄) left = ½ × {Num(2 * left1, 3)} = {Num(left1, 3)} mol", $"n(H₂SO₄) used = 0,02 − {Num(left1, 3)} = {Num(used1, 3)} mol = n(MgCO₃)", $"m = nM = {Num(used1, 3)} × 84 = {Num(used1 * 84, 3)} g", $"Percentage = {Num(used1 * 84, 3)} ÷ 1,5 × 100 = {Num(pct1, 1)} %" }
            });
            // 2. A base in excess, titrated with an acid. NH₄Cl + NaOH → NaCl + NH₃ + H₂O; the ammonia is boiled off. Then NaOH + HCl.
            double left2 = 0.001 * Random.Next(4, 9), v2 = left2 / 0.25 * 1000, used2 = 0.025 - left2;
            Questions.Add(new Question
            {
                Concept = "A base in excess", Marks = 4, Unit = "g", Within = 0.01,
                Ask = $"A fertiliser sample is boiled with 50 cm³ of 0,5 mol·dm⁻³ NaOH, which is in excess, until all the ammonia has gone: NH₄Cl + NaOH → NaCl + NH₃ + H₂O. The NaOH that is left needs {Num(v2, 0)} cm³ of 0,25 mol·dm⁻³ HCl. Calculate the mass of NH₄Cl in the sample. M(NH₄Cl) = 53,5 g·mol⁻¹.",
                Answer = () => used2 * 53.5,
                Slips =
                {
                    new Slip { Code = "forgot-subtract", Value = () => left2 * 53.5, Help = "That is the base that is LEFT. The ammonium chloride used the base added minus the base left." },
                    new Slip { Code = "added-for-used", Value = () => 0.025 * 53.5, Help = "Not all the NaOH reacted with the fertiliser: some was left for the titration. Subtract it." }
                },
                Working = () => new[] { "n(NaOH) added = (0,5)(0,05) = 0,025 mol", $"n(NaOH) left = n(HCl) = (0,25)({Num(v2 / 1000, 3)}) = {Num(left2, 3)} mol", $"n(NaOH) used = 0,025 − {Num(left2, 3)} = {Num(used2, 3)} mol = n(NH₄Cl)", $"m = nM = {Num(used2, 3)} × 53,5 = {Num(used2 * 53.5, 3)} g" }
            });
            // 3. The pH of the acid that is left, in place of a titration. The volume stays 100 cm³.
            double ph = new[] { 1.0, 1.3 }[Random.Next(2)], h = Math.Pow(10, -ph), left3 = h * 0.1, used3 = 0.05 - left3, m3 = used3 / 2 * 100;
            Questions.Add(new Question
            {
                Concept = "The pH of the excess", Marks = 5, Unit = "g", Within = 0.02,
                Ask = $"A piece of marble is added to 100 cm³ of 0,5 mol·dm⁻³ HCl, which is in excess: CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. When the bubbles stop, the pH of the solution is {Num(ph, 1)}. Take the volume as 100 cm³. Calculate the mass of CaCO₃ that reacted. M(CaCO₃) = 100 g·mol⁻¹.",
                Answer = () => m3,
                Slips =
                {
                    new Slip { Code = "forgot-subtract", Value = () => left3 / 2 * 100, Help = "The pH gives the acid that is LEFT. The marble used the acid added minus the acid left." },
                    new Slip { Code = "wrong-ratio", Value = () => used3 * 100, Help = "CaCO₃ : HCl = 1 : 2. There is half as much CaCO₃ as HCl used." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph, 1)}) = {Num(h, 4)} mol·dm⁻³", $"n(HCl) left = cV = ({Num(h, 4)})(0,1) = {Num(left3, 5)} mol", $"n(HCl) used = 0,05 − {Num(left3, 5)} = {Num(used3, 5)} mol", $"n(CaCO₃) = ½ × {Num(used3, 5)} = {Num(used3 / 2, 5)} mol", $"m = nM = {Num(m3, 3)} g" }
            });
            // 4. Only a sample of a larger flask is titrated: 25 cm³ of 250 cm³.
            double part4 = 0.0001 * Random.Next(20, 41), v4 = part4 / 0.2 * 1000, left4 = 10 * part4, used4 = 0.1 - left4, pct4 = used4 / 2 * 100 / 4.5 * 100;
            Questions.Add(new Question
            {
                Concept = "Only a sample is titrated", Marks = 6, Unit = "%", Within = 0.01,
                Ask = $"4,5 g of limestone reacts with 100 cm³ of 1,0 mol·dm⁻³ HCl, which is in excess. The solution is made up to 250 cm³ with water in a volumetric flask. 25 cm³ of it needs {Num(v4, 1)} cm³ of 0,2 mol·dm⁻³ NaOH. Calculate the percentage of CaCO₃ in the limestone.",
                Answer = () => pct4,
                Slips =
                {
                    new Slip { Code = "sample-only", Value = () => (0.1 - part4) / 2 * 100 / 4.5 * 100, Help = "Only 25 cm³ of the 250 cm³ was titrated. The whole flask holds ten times as much acid." },
                    new Slip { Code = "forgot-subtract", Value = () => left4 / 2 * 100 / 4.5 * 100, Help = "That is the acid that is LEFT. The limestone used the acid added minus the acid left." },
                    new Slip { Code = "wrong-ratio", Value = () => used4 * 100 / 4.5 * 100, Help = "CaCO₃ : HCl = 1 : 2. There is half as much CaCO₃ as HCl used." }
                },
                Working = () => new[] { "n(HCl) added = (1,0)(0,1) = 0,1 mol", $"In 25 cm³: n(HCl) = n(NaOH) = (0,2)({Num(v4 / 1000, 5)}) = {Num(part4, 4)} mol", $"In 250 cm³: n(HCl) left = 10 × {Num(part4, 4)} = {Num(left4, 3)} mol", $"n(HCl) used = 0,1 − {Num(left4, 3)} = {Num(used4, 3)} mol, n(CaCO₃) = {Num(used4 / 2, 4)} mol", $"m = {Num(used4 / 2 * 100, 2)} g, percentage = {Num(pct4, 1)} %" }
            });
            // 5. Find M of an unknown carbonate MCO₃, and name the metal.
            var metals = new[] { ("magnesium", 24.0), ("calcium", 40.0), ("zinc", 65.0), ("barium", 137.0) }; var (metal, ar) = metals[Random.Next(metals.Length)];
            double n5 = 0.001 * Random.Next(10, 21), mm = ar + 60, mass5 = Math.Round(n5 * mm, 2), left5 = 0.05 - 2 * n5, v5 = left5 / 1.0 * 1000;
            n5 = mass5 / mm;   // the mass is rounded to 2 decimals, so work back from it
            left5 = 0.05 - 2 * n5; v5 = Math.Round(left5 * 1000, 1); left5 = v5 / 1000; n5 = (0.05 - left5) / 2;
            Questions.Add(new Question
            {
                Concept = "An unknown metal carbonate", Marks = 5, Unit = "g·mol⁻¹", Within = 0.02,
                Ask = $"{Num(mass5, 2)} g of a pure metal carbonate, MCO₃, reacts with 50 cm³ of 1,0 mol·dm⁻³ HCl, which is in excess: MCO₃ + 2HCl → MCl₂ + H₂O + CO₂. The acid that is left needs {Num(v5, 1)} cm³ of 1,0 mol·dm⁻³ NaOH. Calculate the molar mass of MCO₃.",
                Answer = () => mass5 / n5,
                Slips =
                {
                    new Slip { Code = "wrong-ratio", Value = () => mass5 / (0.05 - left5), Help = "MCO₃ : HCl = 1 : 2. There are half as many moles of MCO₃ as of HCl used." },
                    new Slip { Code = "forgot-subtract", Value = () => mass5 / (left5 / 2), Help = "That uses the acid that is LEFT. The carbonate used the acid added minus the acid left." }
                },
                Working = () => new[] { "n(HCl) added = (1,0)(0,05) = 0,05 mol", $"n(HCl) left = n(NaOH) = {Num(left5, 4)} mol", $"n(HCl) used = {Num(0.05 - left5, 4)} mol, n(MCO₃) = {Num(n5, 4)} mol", $"M = m ÷ n = {Num(mass5, 2)} ÷ {Num(n5, 4)} = {Num(mass5 / n5, 0)} g·mol⁻¹" }
            });
            var names = metals.Select(x => x.Item1).ToArray();
            Questions.Add(new Question
            {
                Concept = "Name the metal", Marks = 2, Ask = "Use your molar mass of MCO₃ from the question before. CO₃ has a molar mass of 60 g·mol⁻¹. Which metal is M?",
                Options = names.Select(x => char.ToUpperInvariant(x[0]) + x.Substring(1)).ToArray(), Right = Array.IndexOf(names, metal),
                Why = $"M(MCO₃) − 60 = {Num(mm, 0)} − 60 = {Num(ar, 0)} g·mol⁻¹, the relative atomic mass of {metal} in the periodic table."
            });
        }

        // ---- for the tests
        public double Endpoint => endpoint;
        public double Purity => purity;
    }
}
