using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The ethanoic acid in shop vinegar: dilute it, titrate it against standard sodium hydroxide and check the label.
    /// CH₃COOH + NaOH → CH₃COONa + H₂O
    /// </summary>
    public class VinegarTitration : BuretteExperiment
    {
        const double Sample = 25, Base = 0.1, M = 60;       // cm³, mol·dm⁻³, g·mol⁻¹
        static readonly (string name, double label, string liquid, string band)[] brands =
        {
            ("Kasi White", 5, "EEF5F2", "1D4ED8"), ("Cape Apple", 5, "DDAE57", "15803D"), ("Karoo Grape", 6, "8A3A2C", "9F1239")
        };
        readonly double[] percent = new double[3];          // the true content, in g per 100 cm³

        double endpoint, shownPink, clock, before;
        bool ready, recorded, diluted; int brand, inFlask = -1;   // the brand that is already diluted in the volumetric flask
        double thinned;                                     // its concentration, mol·dm⁻³
        Prop flask, pipette, volumetric;
        readonly Prop[] bottles = new Prop[3];
        LabChoice pick, dilute;
        Shape water;

        public override string Id => "titration-vinegar";
        public override string Title => "How much acid is in vinegar?";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the percentage of ethanoic acid in a shop vinegar, and check it against the label.";
        public override string[] Method => new[]
        {
            "Choose a vinegar. Choose whether to dilute it first.",
            "Prepare the flask: 25 cm³ of vinegar solution and three drops of phenolphthalein.",
            "Add sodium hydroxide of 0,1 mol·dm⁻³ from the burette until one drop leaves a faint pink.",
            "Read the burette scale and record. Repeat until two volumes agree.",
            "If you have time, test another vinegar."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The vinegar that is tested"), ("Dependent", "Volume of sodium hydroxide needed"),
            ("Controlled", "Volume of the sample, dilution, concentration of sodium hydroxide, indicator")
        };
        public override string[] Safety => new[] { "Sodium hydroxide burns skin and eyes. Wear goggles and rinse splashes with water.", "Don't taste anything in the laboratory, not even vinegar." };
        public override string Model => "The names on the bottles are invented. All the acid in the vinegar is treated as ethanoic acid. Pipetting and filling up are done for you, with small errors.";
        public override string[] DataSheet => new[] { "c = n / V", "CH₃COOH + NaOH → CH₃COONa + H₂O", "M(CH₃COOH) = 60 g·mol⁻¹", "% ethanoic acid = grams of acid in 100 cm³ of vinegar" };

        protected override V3 Landing => new V3(flask.At.X, flask.Surface.Y, flask.At.Z);
        protected override bool CanPour => ready;
        static readonly V3 Under = new V3(0.7, 0.17, 0), Front = new V3(1.55, 0, -1.35), PipetteRest = new V3(-4.55, 0.24, -1.15);
        static readonly V3 Flat = new V3(0, 0, -90);

        protected override void Build()
        {
            for (int i = 0; i < 3; i++) percent[i] = brands[i].label * (0.99 + 0.025 * Random.NextDouble());
            int weak = Random.Next(3);
            percent[weak] = brands[weak].label * (0.85 + 0.05 * Random.NextDouble());

            BenchView = (new V3(-0.35, 3.0, 0), 13.6, 10, 7); FlaskView = (new V3(0.8, 1.05, 0), 4.6, 12, 10);
            AddBurette(0.7, 1.6, "D9E9F5");
            Scene.Add("Tile", 0.7, 0.12, 0);
            flask = Scene.Add("Flask", Under.X, Under.Y, Under.Z); flask.Tap = "prepare";
            for (int i = 0; i < 3; i++)
            {
                var b = bottles[i] = Scene.Add("VinegarBottle", -4.0 + i * 0.85, 0, 0.35);
                Face(b, 2, -13.4); b.Tap = "vinegar"; b.Liquid.Colour = brands[i].liquid; b.Liquid.Alpha = 0.75; b.Liquid.Volume = 410;
                b["Band"].Colour = b["Cap"].Colour = brands[i].band;
                Scene.Display(b, "Name", 0.095, "FFFFFF").Text = brands[i].name;
                Scene.Display(b, "Label", 0.105).Text = "VINEGAR\n" + Num(brands[i].label) + " % acid";
            }
            volumetric = Scene.Add("MeasuringFlask", -0.85, 0, -0.35); volumetric["Stopper"].Move = new V3(0.5, -1.72, -0.35);
            BenchLabels.Add(Scene.Label("250 cm³", -0.85, 2.1, -0.35, 0.15));
            pipette = Scene.Add("Pipette", PipetteRest.X, PipetteRest.Y, PipetteRest.Z); pipette.Turn = Flat;
            var naoh = Scene.Add("Bottle", 2.75, 0, 0.6);
            Scene.Display(naoh, "Label", 0.115).Text = "NaOH\n0,1\nmol·dm⁻³";
            water = Scene.Shape("CFE4F3", 0.7);
            var wash = Scene.Add("WashBottle", 3.75, 0, 0.5);
            Scene.Display(wash, "Label", 0.1, "1E3A8A").Text = "Distilled\nwater";

            pick = Choice("vinegar", "Vinegar", brands.Select(b => b.name).ToArray(), () => Message = $"{pick.Picked}: the label says {Num(brands[pick.Index].label)} % ethanoic acid.");
            dilute = Choice("dilute", "Dilution", new[] { "Use it as it is", "Dilute 10 times" });
            pick.Visible = dilute.Visible = () => !ready; pick.Enabled = dilute.Enabled = () => !Busy;
            var prepare = Button("prepare", "Prepare the flask", Prepare, true); prepare.Visible = () => !ready; prepare.Enabled = () => !Busy;
            AddTap(); Tap.Visible = () => ready;
            AddView("Bench", "Flask", "Burette scale");
            var fresh = Button("fresh", "Start a new flask", Fresh); fresh.Visible = () => ready; fresh.Enabled = () => !Busy;
            Read("Burette reading", () => "about " + Num(Level, 0) + " cm³");
            Read("Reading at the start", () => One(FirstReading) + " cm³");
            Table.Columns = new[] { new Column("Vinegar"), new Column("Dilution"), new Column("Final reading", "cm³", 1), new Column("Base added", "cm³", 1), new Column("Flask colour") };
            Table.Needed = 3; Table.MaxRows = 9;
            Refill();
            Message = "Choose a vinegar, then prepare the flask.";
            Ask();
        }

        void Fresh()
        {
            Tap.Set(0); ready = recorded = false; Added = before = 0; flask.Liquid.Volume = 0;
            Refill(); if (View.Index != 0) View.Set(0);
            Message = $"The burette is full again. It reads {One(FirstReading)} cm³. Prepare the next flask.";
        }

        void Prepare()
        {
            if (View.Index != 0) View.Set(0);
            brand = pick.Index; diluted = dilute.Index == 1;
            // A pipette and a volumetric flask are each good to about 0,1 %.
            double c = percent[brand] * 10 / M;
            bool again = diluted && inFlask == brand && volumetric.Liquid.Volume > 2 * Sample;
            if (diluted) { if (!again) thinned = c * 0.1 * (1 + Wobble(0.0015)); c = thinned; inFlask = brand; }
            endpoint = c * (Sample + Wobble(0.03)) / Base;
            V3 mouth = bottles[brand].Anchor("Mouth"), standing = V3.Zero;
            string raw = brands[brand].liquid, thin = Mix(raw, Indicator.Clear, 0.88);
            void Draw(V3 at, string colour, Action<double> source)
            {
                pipette.Liquid.Colour = colour; pipette.Liquid.Alpha = 0.8;
                Carry(0.5, pipette, at + V3.Up * 0.5, standing, 0.3);
                Carry(0.25, pipette, at, standing);
                Then(0.5, k => { pipette.Liquid.Volume = Sample * k; source(k); });
                Carry(0.3, pipette, at + V3.Up * 0.8, standing);
            }
            void Empty(Prop into, V3 at, double start)
            {
                Carry(0.45, pipette, at + V3.Up * 0.5, standing, 0.2);
                Carry(0.2, pipette, at, standing);
                Then(0.5, k => { pipette.Liquid.Volume = Sample * (1 - k); into.Liquid.Volume = start + Sample * k; });
                Carry(0.2, pipette, at + V3.Up * 0.6, standing);
            }
            Carry(0.4, flask, Front, V3.Zero, 0.3);
            if (!again)
            {
                Then(() => { bottles[brand]["Cap"].Visible = false; Message = $"A pipette takes exactly 25 cm³ of {brands[brand].name}."; });
                Draw(mouth - V3.Up * 1.3, raw, k => bottles[brand].Liquid.Volume = 410 - Sample * k);
            }
            if (diluted && !again)
            {
                Then(() => { volumetric.Liquid.Colour = raw; volumetric.Liquid.Alpha = 0.7; });
                Empty(volumetric, volumetric.Anchor("Mouth") - V3.Up * 0.6, 0);
                Then(1.4, k =>
                {
                    Message = "Distilled water fills the volumetric flask to 250 cm³. Then it is shaken.";
                    volumetric.Liquid.Volume = Sample + 225 * k; volumetric.Liquid.Colour = Mix(raw, thin, Math.Min(1, k * 1.4));
                    if (k < 0.95) Pour(water, volumetric.Anchor("Mouth") + new V3(0, 0.3, 0), new V3(volumetric.At.X, volumetric.Surface.Y, volumetric.At.Z), 0.014, "CFE4F3");
                });
                Then(0.8, k => volumetric.Turn = new V3(0, 0, 14 * Math.Sin(k * 20) * (1 - k)));
            }
            if (diluted)
            {
                double left = again ? volumetric.Liquid.Volume : 250;
                Then(() => { pipette.Liquid.Colour = thin; Message = "A clean pipette moves 25 cm³ of the diluted vinegar to the flask."; });
                Draw(volumetric.Anchor("Mouth") - V3.Up * 1.35, thin, k => volumetric.Liquid.Volume = left - Sample * k);
            }
            Empty(flask, Front + new V3(0, 0.75, 0), 0);
            Carry(0.5, pipette, PipetteRest, Flat, 0.3);
            Carry(0.4, flask, Under, V3.Zero, 0.1);
            Then(() => { ready = true; bottles[brand]["Cap"].Visible = true; Message = "Three drops of phenolphthalein are in the flask. Open the burette tap."; });
        }

        double Pink => ready ? 1 / (1 + Math.Exp(-(Added - endpoint - 0.05) / 0.03)) * Math.Min(1, 0.25 + Math.Max(0, Added - endpoint) * 0.35) : 0;

        protected override void Tick(double dt)
        {
            water.Visible = false;
            StepMoves(dt);
            double was = Level;
            StepBurette(dt);
            if (Level >= 50 && was < 50 && Pink < 0.1) Message = "The burette is empty, but the acid is not neutralised yet. The vinegar is too concentrated for this burette.";
            double near = Added > before ? Math.Max(0, 1 - (endpoint - Added) / 5) * 0.35 : 0;
            before = Added; clock += dt;
            shownPink = Ease(shownPink, Math.Max(Pink, Pink < 0.2 ? near : 0), 5, dt);
            if (ready)
            {
                string raw = brands[brand].liquid;
                flask.Liquid.Volume = Sample + Added;
                flask.Liquid.Colour = Mix(diluted ? Mix(raw, Indicator.Clear, 0.92) : Mix(raw, Indicator.Clear, Added / (Added + Sample)), "E0218A", shownPink);
                flask.Liquid.Alpha = 0.55 + shownPink * 0.3;
                flask.Turn = Open ? new V3(2.5 * Math.Sin(clock * 9), 0, 2.5 * Math.Cos(clock * 9)) : V3.Zero;
            }
            else if (flask.Liquid.Volume > 0) flask.Liquid.Colour = pipette.Liquid.Colour;
        }

        protected override Cell[] Measure()
        {
            if (!ready) { Message = "Prepare the flask first."; return null; }
            if (recorded) { Message = "You have already recorded this flask. Start a new one."; return null; }
            if (Added < 0.05) { Message = "No base has been added yet."; return null; }
            var last = TakeReading();
            if (last == null) return null;
            recorded = true;
            string colour = Pink < 0.1 ? "Colourless" : Added - endpoint < 0.4 ? "Faint pink" : "Dark pink";
            Message = colour == "Faint pink" ? "Good endpoint. Repeat it with a new flask." : colour == "Dark pink" ? "Past the endpoint, so this is a rough run." : "This is not an endpoint, because the flask is still colourless.";
            var row = new Cell[] { brands[brand].name, diluted ? "10 times" : "None", last.Value, Math.Round(last.Value - FirstReading, 1), colour };
            if (colour == "Faint pink" && Good.Count == 0) Settle(brand);
            return row;
        }

        // ---- the questions are about the first vinegar with a good endpoint
        int tested;
        List<double> Good => Table.Rows.Where(r => r[4].Text == "Faint pink" && r[1].Text == "10 times" && r[0].Text == brands[tested].name).Select(r => r[3].Number).ToList();
        double Average => Good.Count > 0 ? Good.Average() : percent[tested] * 10 / M * 0.1 * Sample / Base;
        double Moles => Base * Average / 1000;
        double Diluted => Moles / (Sample / 1000);
        double Content => Diluted * 10 * M / 10;

        void Settle(int i)
        {
            if (!diluted || Questions.Any(q => q.Codes.Count > 0)) return;
            tested = i;
            string name = brands[i].name;
            Questions[1].Ask = $"Use the average of your faint pink runs with {name}. Calculate the number of moles of sodium hydroxide that were added.";
            Questions[5].Ask = $"The label on {name} says {Num(brands[i].label)} %. What do your results show?";
            Questions[5].Right = percent[i] < brands[i].label * 0.95 ? 1 : 0;
            Questions[5].Slips[0].Option = 1 - Questions[5].Right;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Why dilute?", Marks = 1, Ask = "Why is the vinegar diluted before the titration?",
                Options = new[] { "Vinegar is so concentrated that one burette of base is not enough", "Ethanoic acid only reacts when it is dilute", "Diluting turns the weak acid into a strong acid" },
                Right = 0, Why = "The volume of base must fit in the burette. Diluting does not change the acid itself, and we can calculate back.",
                Slips = { new Slip { Option = 2, Code = "dilute-means-strength", Help = "Strength is about how far the acid ionises. Water does not change which acid it is." } }
            });
            Questions.Add(new Question
            {
                Concept = "n = cV", Marks = 2, Unit = "mol", Ask = $"Use the average of your faint pink runs with {brands[0].name}. Calculate the number of moles of sodium hydroxide that were added.",
                Answer = () => Moles, Within = 0.015,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Moles * 1000, Help = "Change the volume to dm³ first: divide by 1 000." } },
                Working = () => new[] { Good.Count == 0 ? $"You have no faint pink runs with diluted vinegar. A good run would need {Num(Average, 1)} cm³." : $"V = ({string.Join(" + ", Good.Select(One))}) ÷ {Good.Count} = {Num(Average, 2)} cm³", "n = cV", $"= (0,1)({Num(Average / 1000, 5)}) = {Num(Moles, 5)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Concentration of the diluted vinegar", Marks = 3, Unit = "mol·dm⁻³", Ask = "Calculate the concentration of ethanoic acid in the diluted vinegar.",
                Answer = () => Diluted, Within = 0.02,
                Slips = { new Slip { Code = "ratio-not-one", Value = () => Diluted / 2, Help = "Look at the balanced equation. The acid and the base react 1 : 1." }, new Slip { Code = "wrong-volume", Value = () => Base, Help = "Use the volume of the acid sample, which is 25 cm³." } },
                Working = () => new[] { $"n<sub>a</sub> = n<sub>b</sub> = {Num(Moles, 5)} mol", $"c<sub>a</sub> = n / V = {Num(Moles, 5)} ÷ 0,025", $"= {Num(Diluted, 4)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Undo the dilution", Marks = 1, Unit = "mol·dm⁻³", Ask = "25 cm³ of vinegar was made up to 250 cm³. What was the concentration of ethanoic acid in the bottle?",
                Answer = () => Diluted * 10, Within = 0.02,
                Slips = { new Slip { Code = "diluted-wrong-way", Value = () => Diluted / 10, Help = "The vinegar in the bottle is more concentrated than the diluted one." } },
                Working = () => new[] { "It was diluted 250 ÷ 25 = 10 times", $"c = 10 × {Num(Diluted, 4)} = {Num(Diluted * 10, 3)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Percentage of acid", Marks = 3, Unit = "%", Ask = "Calculate the percentage of ethanoic acid in the vinegar: the mass in grams in 100 cm³.",
                Answer = () => Content, Within = 0.02,
                Slips = { new Slip { Code = "per-dm3", Value = () => Diluted * 10 * M, Help = "That is the mass in 1 dm³. How much is in 100 cm³?" }, new Slip { Code = "forgot-dilution", Value = () => Content / 10, Help = "Use the concentration in the bottle, before it was diluted." } },
                Working = () => new[] { "In 100 cm³: n = cV", $"= ({Num(Diluted * 10, 3)})(0,1) = {Num(Diluted, 4)} mol", $"m = nM = ({Num(Diluted, 4)})(60) = {Num(Content, 2)} g", $"So the vinegar has {Num(Content, 2)} % ethanoic acid" }
            });
            Questions.Add(new Question
            {
                Concept = "Check the label", Marks = 2, KeepOrder = true,       // Settle sets the right answer by its place
                Ask = $"The label on {brands[0].name} says {Num(brands[0].label)} %. What do your results show?",
                Options = new[] { "The label agrees with my result, within a few per cent", "The vinegar has clearly less acid than the label says", "The vinegar has clearly more acid than the label says" },
                Right = percent[0] < brands[0].label * 0.95 ? 1 : 0, Why = "Compare the size of the difference with the size of your measuring error. Good runs differ by less than 2 %, so a difference of 10 % is real.",
                Slips = { new Slip { Option = percent[0] < brands[0].label * 0.95 ? 0 : 1, Code = "label-conclusion", Help = "Work out how far your percentage is from the label, as a part of the label's value." } }
            });
        }
    }
}
