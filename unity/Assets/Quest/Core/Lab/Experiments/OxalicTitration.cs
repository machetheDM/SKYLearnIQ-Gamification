using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The formal titration: standard oxalic acid in the flask, sodium hydroxide of unknown concentration in the burette.
    /// (COOH)₂ + 2NaOH → (COONa)₂ + 2H₂O
    /// </summary>
    public class OxalicTitration : Experiment
    {
        const double AcidVolume = 25, AcidConcentration = 0.1;      // cm³, mol·dm⁻³
        double unknown;             // the sodium hydroxide concentration to find
        double endpoint;            // cm³ of base that just neutralises this flask
        double level, start, added; // burette reading, reading at the start of this run, and base added
        double shownPink, flow, dropTimer;
        bool indicator, ready, recorded;

        Prop flask, burette;
        LabSlider tap;
        Emitter drops;

        public override string Id => "titration-oxalic";
        public override string Title => "Titrate oxalic acid with sodium hydroxide";
        public override string Topic => "Acids and bases";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the concentration of a sodium hydroxide solution by titrating it against a standard oxalic acid solution.";
        public override string[] Method => new[]
        {
            "Add phenolphthalein to the 25 cm³ of oxalic acid in the flask.",
            "Open the burette tap. Close it to single drops when pink flashes start to linger.",
            "Stop when one drop leaves a faint pink that stays. Record the volume.",
            "Start a fresh flask and repeat until you have a rough run and at least two accurate runs."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Volume of sodium hydroxide added"), ("Dependent", "Colour of the indicator"),
            ("Controlled", "Volume and concentration of oxalic acid, indicator, temperature")
        };
        public override string[] Safety => new[] { "Sodium hydroxide burns skin and eyes. Wear goggles and rinse splashes with water.", "Oxalic acid is poisonous. Use a pipette filler, never your mouth." };
        public override string Model => "The flask swirls and mixes by itself. Burette readings have a small random reading error of up to 0,05 cm³.";
        public override string[] DataSheet => new[] { "c = n / V", "n<sub>a</sub> : n<sub>b</sub> = 1 : 2", "(COOH)₂ + 2NaOH → (COONa)₂ + 2H₂O", "1 dm³ = 1 000 cm³" };

        protected override void Build()
        {
            unknown = 0.18 + 0.01 * Random.Next(0, 8);
            level = 0;

            Scene.Look(0.2, 3.1, 0, 14, 14, 8);
            var stand = Scene.Add("Stand");
            stand["Clamp"].Move = new V3(0, 3.2, 0);
            burette = Scene.Add("Burette", 0, 1.55, 0);
            burette.Liquid.Colour = "DCEBF7";
            burette.Tap = "tap";
            Scene.Add("Tile", 0, 0.12, 0);
            flask = Scene.Add("Flask", 0, 0.17, 0);
            flask.Tap = "indicator";
            var bottle = Scene.Add("Bottle", 2.1, 0, 0.4);
            Scene.Display(bottle, "Label", 0.17).Text = "NaOH";
            var acid = Scene.Add("VolumetricFlask", -1.9, 0, 0.4);
            acid.Liquid.Volume = 200;
            Scene.Label("Oxalic acid 0,1 mol·dm⁻³", -1.9, 2.25, 0.4, 0.15);
            var phenol = Scene.Add("Dropper", 1.35, 0, -0.5);
            phenol.Tap = "indicator";
            drops = Scene.Emit(new Emitter { Size = 0.045, Colour = "DCEBF7", Alpha = 0.95, Gravity = 24, Life = 0.32 });

            Button("indicator", "Add indicator", () => { indicator = true; Message = "Three drops of phenolphthalein added. It is colourless in acid."; }, true).Enabled = () => !indicator;
            tap = Slider("tap", "Burette tap", 0, 10, 1, 0);
            tap.Format = v => v == 0 ? "Closed" : v <= 2 ? "Drops" : v <= 5 ? "Slow stream" : "Open";
            tap.Enabled = () => level < 50;
            Button("fresh", "Start a fresh flask", Fresh).Enabled = () => added > 0;
            Read("Burette reading", () => Num(level, 1) + " cm³");
            Read("Base added", () => Num(added, 1) + " cm³");
            Table.Columns = new[] { new Column("Initial reading", "cm³", 1), new Column("Final reading", "cm³", 1), new Column("Volume added", "cm³", 1), new Column("Flask colour") };
            Table.Needed = 3; Table.MaxRows = 6;
            Fresh();
            Ask();
        }

        void Fresh()
        {
            if (level > 20) { level = 0; Message = "Fresh acid in the flask. The burette was refilled to zero."; }
            else if (ready) Message = "Fresh acid in the flask. Add the indicator.";
            start = level; added = 0; recorded = false; indicator = false; tap?.Set(0); ready = true;
            // A pipette is good to about 0,1 %, so each flask differs slightly.
            endpoint = 2 * AcidConcentration * (AcidVolume + Wobble(0.03)) / unknown;
        }

        /// <summary>How pink the flask is, from 0 to 1. The colour appears within about half a drop of the endpoint.</summary>
        double Pink => indicator ? 1 / (1 + Math.Exp(-(added - endpoint - 0.05) / 0.03)) * Math.Min(1, 0.25 + Math.Max(0, added - endpoint) * 0.35) : 0;

        protected override void Tick(double dt)
        {
            double open = level < 50 ? tap.Value : 0;
            // One drop is 0,05 cm³. Wide open gives about 2 cm³ each second.
            flow = open == 0 ? 0 : open <= 2 ? 0 : 0.12 * Math.Pow(open - 2, 1.35);
            double before = added;
            if (open > 0 && open <= 2) { dropTimer += dt * open * 0.9; while (dropTimer >= 1) { dropTimer--; Add(0.05); } }
            else { dropTimer = 0; Add(flow * dt); }
            if (level >= 50) tap.Set(0);

            // Pink flashes near the end where the drops land, before they mix.
            double near = added > before && indicator ? Math.Max(0, 1 - (endpoint - added) / 5) * 0.35 : 0;
            shownPink = Ease(shownPink, Math.Max(Pink, Pink < 0.2 ? near : 0), 5, dt);
            flask.Liquid.Volume = AcidVolume + added;
            flask.Liquid.Colour = Mix("E3F0F6", "E0218A", shownPink);
            flask.Liquid.Alpha = 0.5 + shownPink * 0.3;
            flask.Turn = new V3(open > 0 ? 3 * Math.Sin(clock * 9) : 0, 0, open > 0 ? 3 * Math.Cos(clock * 9) : 0);
            clock += dt;

            // Zero is at the top: 50 cm³ of scale runs from the anchor Zero to the anchor Fifty.
            burette.Liquid.Volume = VolumeAt(level);
            burette["Tap"].Turn = new V3(0, 0, 90 - 9 * open);
            drops.At = burette.Anchor("Tip");
            drops.Rate = open == 0 ? 0 : open <= 2 ? open * 0.9 : 30;
        }
        double clock;

        double VolumeAt(double reading)
        {
            double y0 = burette.Model.Anchors["Zero"].Y, y1 = burette.Model.Anchors["Fifty"].Y, y = y0 + (y1 - y0) * reading / 50;
            double low = 0, high = burette.Model.Capacity;
            for (int i = 0; i < 30; i++) { double mid = (low + high) / 2; if (burette.Model.LevelFor(mid) < y) low = mid; else high = mid; }
            return low;
        }

        void Add(double v) { v = Math.Min(v, 50 - level); level += v; added += v; }

        protected override Cell[] Measure()
        {
            if (!indicator) { Message = "Without an indicator you can't see the endpoint."; return null; }
            if (tap.Value > 0) { Message = "Close the tap before you read the burette."; return null; }
            if (added < 0.05) { Message = "No base has been added yet."; return null; }
            if (recorded) { Message = "You have already recorded this flask. Start a fresh one."; return null; }
            recorded = true;
            string colour = Pink < 0.1 ? "Colourless" : added - endpoint < 0.4 ? "Faint pink" : "Dark pink";
            Message = colour == "Faint pink" ? "Good endpoint. Start a fresh flask to check it." : colour == "Dark pink" ? "Past the endpoint, so this is a rough run." : "The acid is not neutralised yet, so this is not an endpoint.";
            double first = Round(start), last = Round(level + Wobble(0.05));
            return new Cell[] { first, last, last - first, colour };
        }

        static double Round(double v) => Math.Round(v, 1);

        /// <summary>The runs that stopped at a faint pink. Dark or colourless flasks are not endpoints.</summary>
        List<double> Good => Table.Rows.Where(r => r[3].Text == "Faint pink").Select(r => r[2].Number).ToList();
        // With no good runs yet, use the true value so that the questions can still be answered.
        double Average => Good.Count > 0 ? Good.Average() : endpoint;
        double Moles => AcidConcentration * AcidVolume / 1000;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Indicators", Marks = 1, Ask = "Why is phenolphthalein a suitable indicator here?",
                Options = new[] { "It changes colour in the basic range, like this endpoint", "It changes colour at exactly pH 7", "It works for every acid and base" },
                Right = 0, Why = "A weak acid and a strong base give a slightly basic solution at the endpoint. Phenolphthalein changes between about pH 8 and pH 10."
            });
            Questions.Add(new Question
            {
                Concept = "Reliable results", Marks = 2, Unit = "cm³", Within = 0, WithinAmount = 0.051,
                Ask = "Calculate the average volume of sodium hydroxide from your runs that ended faint pink.",
                Answer = () => Average,
                Slips = { new Slip { Code = "used-rough", Value = () => Table.Rows.Select(r => r[2].Number).DefaultIfEmpty(0).Average(), Help = "Leave out the runs that were colourless or dark pink. They are not endpoints." } },
                Working = () => new[] { Good.Count == 0 ? $"You have no faint pink runs. A good run would give {Num(Average, 1)} cm³." : $"V<sub>b</sub> = ({string.Join(" + ", Good.Select(v => Num(v, 1)))}) ÷ {Good.Count} = {Num(Average, 2)} cm³" }
            });
            Questions.Add(new Question
            {
                Concept = "n = cV", Marks = 2, Unit = "mol", Ask = "Calculate the number of moles of oxalic acid in the 25 cm³ sample.",
                Answer = () => Moles,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Moles * 1000, Help = "Change 25 cm³ to dm³ first: divide by 1 000." } },
                Working = () => new[] { "n = cV", $"= ({Num(AcidConcentration)})(0,025)", "= 0,0025 mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Concentration from a titration", Marks = 4, Unit = "mol·dm⁻³", Ask = "Calculate the concentration of the sodium hydroxide solution.",
                Answer = () => 2 * Moles / (Average / 1000), Within = 0.03,
                Slips =
                {
                    new Slip { Code = "mole-ratio", Value = () => Moles / (Average / 1000), Help = "Look at the balanced equation. One mole of oxalic acid reacts with two moles of sodium hydroxide." },
                    new Slip { Code = "ratio-upside-down", Value = () => Moles / 2 / (Average / 1000), Help = "The ratio is the other way round: there are twice as many moles of base as acid." },
                    new Slip { Code = "cm3-not-dm3", Value = () => 2 * Moles / Average, Help = "Change the volume of base to dm³." }
                },
                Working = () => new[] { "n<sub>b</sub> = 2 × 0,0025 = 0,005 mol", "c<sub>b</sub> = n / V", $"= 0,005 ÷ {Num(Average / 1000, 5)}", $"= {Num(2 * Moles / (Average / 1000), 3)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Sources of error", Marks = 2, Ask = "A learner rinses the burette with water but not with sodium hydroxide. How does this change the calculated concentration of the base?",
                Options = new[] { "It is too low", "It is too high", "It does not change" },
                Right = 0, Why = "Water left in the burette dilutes the base, so more is needed to reach the endpoint. A larger volume gives a smaller calculated concentration.",
                Slips = { new Slip { Option = 1, Code = "error-direction", Help = "The base is now more dilute. Would you need more or less of it?" }, new Slip { Option = 2, Code = "error-ignored", Help = "Water left in the burette mixes with the base. What does that do to it?" } }
            });
        }
    }
}
