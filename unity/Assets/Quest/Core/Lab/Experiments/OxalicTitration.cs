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
    public class OxalicTitration : BuretteExperiment
    {
        const double AcidVolume = 25, AcidConcentration = 0.1;      // cm³, mol·dm⁻³
        double unknown;             // the sodium hydroxide concentration to find
        double endpoint;            // cm³ of base that just neutralises this flask
        double shownPink, clock, before;
        bool indicator, recorded;

        Prop flask, dropper;
        Emitter tears;

        public override string Id => "titration-oxalic";
        public override string Title => "Titrate oxalic acid with sodium hydroxide";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the concentration of a sodium hydroxide solution by titrating it against a standard oxalic acid solution.";
        public override string[] Method => new[]
        {
            "Add phenolphthalein to the 25 cm³ of oxalic acid in the flask.",
            "Open the burette tap. Close it to single drops when pink flashes start to linger.",
            "Stop when one drop leaves a faint pink that stays.",
            "Go close to the burette scale. Move the red line to the bottom of the meniscus and record.",
            "Start a fresh flask and repeat until you have a rough run and at least two accurate runs."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Volume of sodium hydroxide added"), ("Dependent", "Colour of the indicator"),
            ("Controlled", "Volume and concentration of oxalic acid, indicator, temperature")
        };
        public override string[] Safety => new[] { "Sodium hydroxide burns skin and eyes. Wear goggles and rinse splashes with water.", "Oxalic acid is poisonous. Use a pipette filler, never your mouth." };
        public override string Model => "The flask swirls and mixes by itself. Each pipetted sample differs by up to 0,03 cm³, as with a real pipette. The rest of the error comes from your own readings.";
        public override string[] DataSheet => new[] { "c = n / V", "n<sub>a</sub> : n<sub>b</sub> = 1 : 2", "(COOH)₂ + 2NaOH → (COONa)₂ + 2H₂O", "1 dm³ = 1 000 cm³" };

        protected override void Build()
        {
            unknown = 0.18 + 0.01 * Random.Next(0, 8);

            BenchView = (new V3(0.25, 3.05, 0), 13.4, 12, 7); FlaskView = (new V3(0.15, 1.05, 0), 4.6, 12, 10);
            AddBurette(0, 1.6, "CFE4F3");
            Scene.Add("Tile", 0, 0.12, 0);
            flask = Scene.Add("Flask", 0, 0.17, 0);
            flask.Tap = "indicator";
            var bottle = Scene.Add("Bottle", 2.35, 0, 0.5);
            Scene.Display(bottle, "Label", 0.15).Text = "NaOH\nc = ?";
            var acid = Scene.Add("MeasuringFlask", -1.9, 0, 0.3);
            acid.Liquid.Volume = 175;
            BenchLabels.Add(Scene.Label("Oxalic acid\n0,1 mol·dm⁻³", -1.9, 2.25, 0.3, 0.17));
            var pipette = Scene.Add("Pipette", -4.7, 0.24, 1.5); pipette.Turn = new V3(0, 0, -90); pipette.Tap = "fresh";
            var phenol = Scene.Add("Dropper", 1.45, 0, -0.5);
            phenol.Tap = "indicator";
            BenchLabels.Add(Scene.Label("Phenolphthalein", 1.45, 1.38, -0.5, 0.15));
            dropper = Scene.Add("DropPipette", Rest.X, Rest.Y, Rest.Z); dropper.Turn = Lying; dropper.Tap = "indicator";
            tears = Scene.Emit(new Emitter { Size = 0.035, Colour = "B9D3E3", Gravity = 20, Life = 0.35 });

            var add = Button("indicator", "Add indicator", AddIndicator, true); add.Enabled = () => !Busy; add.Visible = () => !indicator;
            AddTap(); AddView("Bench", "Flask", "Burette scale");
            Button("fresh", "Start a fresh flask", Fresh).Enabled = () => Added > 0 && !Busy;
            Read("Burette reading", () => "about " + Num(Level, 0) + " cm³");
            Read("Reading at the start", () => One(FirstReading) + " cm³");
            Table.Columns = new[] { new Column("Initial reading", "cm³", 1), new Column("Final reading", "cm³", 1), new Column("Volume added", "cm³", 1), new Column("Flask colour") };
            Table.Needed = 3; Table.MaxRows = 6;
            Refill(); Measured();
            Message = "Add the indicator to the acid in the flask.";
            Ask();
        }

        static readonly V3 Rest = new V3(0.95, 0.07, -1.0), Lying = new V3(0, 0, -90);
        protected override V3 Landing => new V3(0, flask.Surface.Y, 0);

        void AddIndicator()
        {
            var above = new V3(0.13, 1.6, -0.12);
            Carry(0.5, dropper, above, new V3(0, 0, -38), 0.5);
            Then(0.6, k => { tears.At = dropper.Anchor("Tip"); tears.Rate = 5; });
            Then(() => { tears.Rate = 0; indicator = true; Message = "Three drops of phenolphthalein added. Open the burette tap."; });
            Carry(0.5, dropper, Rest, Lying, 0.4);
        }

        // A pipette is good to about 0,1 %, so each flask differs slightly.
        void Measured() => endpoint = 2 * AcidConcentration * (AcidVolume + Wobble(0.03)) / unknown;

        void Fresh()
        {
            Tap.Set(0);
            if (Level > 20) { Refill(); Message = $"Fresh acid in the flask, and the burette is full again. It reads {One(FirstReading)} cm³. Add the indicator."; }
            else { if (Table.Rows.Count > 0 && recorded) FirstReading = Table.Rows[Table.Rows.Count - 1][1].Number; else FirstReading = Math.Round(Level, 1); Message = "Fresh acid in the flask. Add the indicator."; }
            Added = before = 0; recorded = false; indicator = false; Measured();
            if (View.Index == 2) View.Set(0);
        }

        /// <summary>How pink the flask is, from 0 to 1. The colour appears within about half a drop of the endpoint.</summary>
        double Pink => indicator ? 1 / (1 + Math.Exp(-(Added - endpoint - 0.05) / 0.03)) * Math.Min(1, 0.25 + Math.Max(0, Added - endpoint) * 0.35) : 0;

        protected override void Tick(double dt)
        {
            StepMoves(dt); StepBurette(dt);
            // Pink flashes near the end where the drops land, before they mix.
            double near = Added > before && indicator ? Math.Max(0, 1 - (endpoint - Added) / 5) * 0.35 : 0;
            before = Added; clock += dt;
            shownPink = Ease(shownPink, Math.Max(Pink, Pink < 0.2 ? near : 0), 5, dt);
            flask.Liquid.Volume = AcidVolume + Added;
            flask.Liquid.Colour = Mix(Indicator.Clear, "E0218A", shownPink);
            flask.Liquid.Alpha = 0.55 + shownPink * 0.3;
            flask.Turn = Open ? new V3(2.5 * Math.Sin(clock * 9), 0, 2.5 * Math.Cos(clock * 9)) : V3.Zero;
        }

        protected override Cell[] Measure()
        {
            if (recorded) { Message = "You have already recorded this flask. Start a fresh one."; return null; }
            if (!indicator) { Message = "Without an indicator you can't see the endpoint."; return null; }
            if (Added < 0.05) { Message = "No base has been added yet."; return null; }
            var last = TakeReading();
            if (last == null) return null;
            recorded = true;
            string colour = Pink < 0.1 ? "Colourless" : Added - endpoint < 0.4 ? "Faint pink" : "Dark pink";
            Message = colour == "Faint pink" ? "Good endpoint. Start a fresh flask to check it." : colour == "Dark pink" ? "Past the endpoint, so this is a rough run." : "The acid is not neutralised yet, so this is not an endpoint.";
            return new Cell[] { FirstReading, last.Value, Math.Round(last.Value - FirstReading, 1), colour };
        }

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
