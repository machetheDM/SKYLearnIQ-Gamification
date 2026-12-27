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

        Prop flask, dropper, pipette, acid, funnel;
        Emitter tears;
        LabChoice part, name, use, inside, names;
        VectorArrow marker; Sign markerName, insideSign;
        readonly List<Sign> nameCards = new List<Sign>();
        int[] order; int asked, misses;
        // The bead board on the wall: each bead is 0,0005 mol. One acid bead pairs with two NaOH beads, as in the equation.
        public const int AcidBeads = 5, BaseBeads = 2 * AcidBeads, MostBeads = BaseBeads + 4;
        readonly Shape[] acidBeads = new Shape[AcidBeads], baseBeads = new Shape[MostBeads]; Shape board; Sign boardName, pairName;
        LabChoice beads;

        // ---- part 1: the instruments, what each one is for, and where to point at it
        static readonly string[] Instruments = { "Burette", "Tap of the burette", "Retort stand and clamp", "Pipette", "Conical flask", "White tile", "Funnel", "Volumetric flask" };
        static readonly string[] Uses =
        {
            "Measures the volume of solution that is added", "Lets the solution run fast, slowly or drop by drop", "Holds the burette upright and still",
            "Measures an exact volume of solution into the flask", "Holds the solution that reacts, and can be swirled without spilling",
            "Makes the change of colour easy to see", "Fills the burette without spilling. Take it out before you titrate", "Makes a standard solution with an exact volume"
        };

        public override string Id => "titration-oxalic";
        public override string Title => "Titrate oxalic acid with sodium hydroxide";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Name the instruments of a titration and say what each one is for. Then find the concentration of a sodium hydroxide solution by titrating it against a standard oxalic acid solution.";
        public override string[] Method => new[]
        {
            "Part 1: name each instrument that the arrow points at, and say what it is for.",
            "Part 2: add phenolphthalein to the 25 cm³ of oxalic acid in the flask.",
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
            acid = Scene.Add("MeasuringFlask", -1.9, 0, 0.3);
            acid.Liquid.Volume = 175;
            BenchLabels.Add(Scene.Label("Oxalic acid\n0,1 mol·dm⁻³", -1.9, 2.25, 0.3, 0.17));
            pipette = Scene.Add("Pipette", -4.7, 0.24, 1.5); pipette.Turn = new V3(0, 0, -90); pipette.Tap = "fresh";
            var phenol = Scene.Add("Dropper", 1.45, 0, -0.5);
            phenol.Tap = "indicator";
            BenchLabels.Add(Scene.Label("Phenolphthalein", 1.45, 1.38, -0.5, 0.15));
            dropper = Scene.Add("DropPipette", Rest.X, Rest.Y, Rest.Z); dropper.Turn = Lying; dropper.Tap = "indicator";
            tears = Scene.Emit(new Emitter { Size = 0.035, Colour = "B9D3E3", Gravity = 20, Life = 0.35 });
            funnel = Scene.Add("Funnel", 3.35, 0, -0.6);
            marker = new VectorArrow(Scene, "7C3AED", 0.05); markerName = Scene.Label("?", 0, 0, 0, 0.3, "6D28D9"); markerName.Pixels = 18;
            foreach (var n in Instruments) { var card = Scene.Label(n, 0, 0, 0, 0.2, "1E293B"); card.Pixels = 13; card.Visible = false; nameCards.Add(card); }

            part = Choice("part", "Part", new[] { "1. Know the instruments", "2. Titrate" }, () => { Tap.Set(0); Message = part.Index == 0 ? Ask1() : indicator ? "Open the burette tap." : "Add the indicator to the acid in the flask."; });
            name = Choice("name", "What is this instrument?", Instruments); use = Choice("use", "What is it used for?", Uses);
            var check = Button("check", "Check", Check, true);
            name.Visible = use.Visible = check.Visible = () => part.Index == 0 && asked < Instruments.Length;
            names = Choice("names", "Names on the instruments", new[] { "Hidden", "Shown" }); names.Visible = () => asked >= Instruments.Length;
            inside = Choice("inside", "Inside the flask", new[] { "Hidden", "Shown" }); inside.Visible = () => part.Index == 1;
            order = Enumerable.Range(0, Instruments.Length).OrderBy(_ => Random.Next()).ToArray();

            var add = Button("indicator", "Add indicator", AddIndicator, true); add.Enabled = () => !Busy; add.Visible = () => !indicator && part.Index == 1;
            AddTap(); AddView("Bench", "Flask", "Burette scale"); Tap.Visible = View.Visible = () => part.Index == 1;
            var fresh = Button("fresh", "Start a fresh flask", Fresh); fresh.Enabled = () => Added > 0 && !Busy; fresh.Visible = () => part.Index == 1;
            insideSign = Scene.Label("", 1.0, 2.1, -0.2, 0.16, "1E293B"); insideSign.Pixels = 13; insideSign.Visible = false;
            board = Scene.Shape("F8FAFC", 1, true).Panel(3.0, 1.45); board.At = new V3(BoardX, BoardY, BoardZ + 0.01);
            for (int i = 0; i < AcidBeads; i++) acidBeads[i] = Scene.Shape("F59E0B", 1, true).Ball(0.11, 14);
            for (int i = 0; i < MostBeads; i++) baseBeads[i] = Scene.Shape("3B82F6", 1, true).Ball(0.08, 12);
            boardName = Scene.Label("1 (COOH)₂ pairs with 2 NaOH", BoardX, BoardY + 0.92, BoardZ, 0.15, "1E293B"); boardName.Pixels = 12;
            pairName = Scene.Label("", BoardX, BoardY - 0.95, BoardZ, 0.15, "1E293B"); pairName.Pixels = 12;
            beads = Choice("beads", "Moles as beads", new[] { "Shown", "Hidden" }); beads.Visible = () => part.Index == 1;
            Read("Burette reading", () => "about " + Num(Level, 0) + " cm³");
            Read("Reading at the start", () => One(FirstReading) + " cm³");
            Table.Columns = new[] { new Column("Initial reading", "cm³", 1), new Column("Final reading", "cm³", 1), new Column("Volume added", "cm³", 1), new Column("Flask colour") };
            Table.Needed = 3; Table.MaxRows = 6;
            Refill(); Measured();
            Message = Ask1();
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

        /// <summary>Where the arrow points for each instrument, on the bench.</summary>
        V3 Where(int i)
        {
            switch (i)
            {
                case 0: return new V3(0.09, 4.4, 0);
                case 1: return Burette.Anchor("Tip") + new V3(0.1, 0.62, 0);
                case 2: return new V3(-0.25, 3.35, 0);
                case 3: return pipette.At + new V3(0.9, 0.05, 0);
                case 4: return flask.At + new V3(0.3, 0.6, 0);
                case 5: return new V3(0.3, 0.12, -0.6);
                case 6: return funnel.At + new V3(0.15, 0.38, 0);
                default: return acid.At + new V3(0.2, 1.2, 0);
            }
        }

        string Ask1() => asked >= Instruments.Length ? "You know every instrument. Choose Part 2 to titrate." : asked == 0 ? "The purple arrow points at an instrument. What is it called, and what is it used for?" : "What is this instrument, and what is it used for?";

        void Check()
        {
            if (asked >= Instruments.Length) return; int k = order[asked];
            if (name.Index < 0 || use.Index < 0) { Message = "Choose a name and a use first."; return; }
            if (name.Index != k) { misses++; Message = name.Index == 0 && k == 1 || name.Index == 1 && k == 0 ? "Look closely: is the arrow at the whole tube, or at the part that opens and closes?" : $"That is not the {Instruments[name.Index].ToLowerInvariant()}. Look at the shape of the instrument that the arrow points at."; return; }
            if (use.Index != k) { misses++; Message = $"Yes, it is the {Instruments[k].ToLowerInvariant()}. But that is not what it is used for. Try another use."; return; }
            nameCards[k].Visible = true; asked++; name.Index = use.Index = -1;
            if (asked < Instruments.Length) { Message = $"Right: the {Instruments[k].ToLowerInvariant()}. {Uses[k]}. Now the next one."; return; }
            names.Index = 1; Message = "You know every instrument. The names stay on the bench, and you can hide them. Choose Part 2 to titrate.";
        }

        const double BoardX = 2.3, BoardY = 4.35, BoardZ = 0.9;

        /// <summary>The bead board: the acid beads in a row, and the NaOH beads that the burette has added, two under each acid bead.
        /// Beads past the equivalence point stand on their own, in excess.</summary>
        void Beads()
        {
            bool on = part.Index == 1 && beads.Index == 0 && View.Index == 0;
            board.Visible = boardName.Visible = pairName.Visible = on;
            int added = Math.Min(MostBeads, (int)Math.Floor(Added / endpoint * BaseBeads + 1e-6)), paired = Math.Min(AcidBeads, added / 2);
            for (int i = 0; i < AcidBeads; i++)
            {
                acidBeads[i].Visible = on; acidBeads[i].At = new V3(BoardX - 0.9 + i * 0.45, BoardY + 0.3, BoardZ);
                acidBeads[i].Colour = i < paired ? "16A34A" : "F59E0B";
            }
            for (int i = 0; i < MostBeads; i++)
            {
                baseBeads[i].Visible = on && i < added;
                baseBeads[i].At = i < BaseBeads ? new V3(BoardX - 0.9 + i / 2 * 0.45 + (i % 2 == 0 ? -0.09 : 0.09), BoardY - 0.2, BoardZ) : new V3(BoardX - 0.9 + (i - BaseBeads) * 0.25, BoardY - 0.55, BoardZ);
                baseBeads[i].Colour = i < BaseBeads ? "3B82F6" : "DC2626";
            }
            pairName.Text = added == 0 ? "Each bead is 0,0005 mol" : added < BaseBeads ? $"{paired} of {AcidBeads} acid beads paired, {added} NaOH"
                : added == BaseBeads ? "All 5 paired, with 10 NaOH: n(NaOH) = 2 × n(acid)" : $"All paired. {added - BaseBeads} NaOH in excess (red)";
        }

        void Point()
        {
            Beads();
            bool bench = View.Index == 0, show = part.Index == 0 && asked < Instruments.Length && bench;
            if (show) { var at = Where(order[asked]); marker.Show(at + new V3(-0.75, 0.75, -0.3), new V3(0.62, -0.62, 0.25)); markerName.At = at + new V3(-0.95, 0.95, -0.3); }
            else marker.Show(V3.Zero, V3.Zero, false);
            markerName.Visible = show;
            // What happens inside the flask: the acid that is left, and then the base in excess. The indicator changes just after the equivalence point.
            insideSign.Visible = part.Index == 1 && inside.Index == 1 && View.Index < 2;
            insideSign.Text = Added < endpoint ? $"Oxalic acid not yet neutralised: {Num(100 * (1 - Added / endpoint), 0)} %" : Added - endpoint < 0.005 ? "Equivalence point: all the acid has reacted" : $"All the acid has reacted. NaOH in excess: {Num(Added - endpoint, 2)} cm³";
            for (int i = 0; i < nameCards.Count; i++)
            {
                bool done = Array.IndexOf(order, i) < asked;
                nameCards[i].Visible = bench && done && (part.Index == 0 || names.Index == 1); nameCards[i].At = Where(i) + new V3(0.35, 0.22, -0.3);
            }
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
            StepMoves(dt); StepBurette(dt); Point();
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
            Message = colour == "Faint pink" ? "Good end point. The equivalence point, where all the acid had reacted, came a moment before it: the indicator needs a tiny excess of base to turn pink. Start a fresh flask to check your volume."
                : colour == "Dark pink" ? "Past the end point, so this is a rough run. Every drop after the equivalence point makes the volume, and the concentration of the acid you work out, too large." : "The acid is not neutralised yet, so this is not an end point.";
            if (Table.Rows.Count == 0 && inside.Index == 0) Message += " To see the acid and the base inside the flask, choose Inside the flask: Shown.";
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
                Concept = "Name the apparatus", Marks = 1, Ask = "Which apparatus measures exactly 25 cm³ of the oxalic acid solution into the conical flask?",
                Options = new[] { "A pipette", "A burette", "A volumetric flask", "A beaker" }, Right = 0,
                Why = "A pipette delivers one exact volume. The burette measures the volume that is added during the titration, and the volumetric flask is for making the standard solution.",
                Slips = { new Slip { Option = 1, Code = "burette-for-pipette", Help = "The burette measures what you add from it during the titration. Which instrument puts the sample into the flask?" }, new Slip { Option = 2, Code = "volumetric-flask", Help = "The volumetric flask holds a larger exact volume, for a standard solution. How do you take 25 cm³ out of it?" } }
            });
            Questions.Add(new Question
            {
                Concept = "End point and equivalence point", Marks = 2, Ask = "What is the difference between the equivalence point and the end point of a titration?",
                Options = new[]
                {
                    "At the equivalence point the acid and the base have reacted completely. At the end point the indicator changes colour",
                    "At the end point the acid and the base have reacted completely. At the equivalence point the indicator changes colour",
                    "There is no difference: both are the moment when the pH is 7",
                    "The equivalence point is when the burette is empty, and the end point is when the flask is full"
                },
                Right = 0, Why = "The equivalence point is where the moles of acid and base are in the ratio of the balanced equation. The end point is what you see: the colour change. A good indicator changes colour very close to the equivalence point.",
                Slips = { new Slip { Option = 1, Code = "points-swapped", Help = "Which of the two can you see in the flask?" }, new Slip { Option = 2, Code = "always-ph-7", Help = "Here a weak acid reacts with a strong base. Is the solution neutral when they have reacted completely?" } }
            });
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
            // Help fades: a worked example with one gap, then the five steps with gaps, then a question with no help at all.
            Questions.Add(new Question
            {
                Concept = "The mole ratio", Marks = 1,
                Ask = "A worked example: 20 cm³ of 0,1 mol·dm⁻³ H₂SO₄ reacts exactly with 25 cm³ of NaOH. Read the steps, and fill the one gap.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "1. Balanced equation | H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O",
                        "2. Given | Acid: c = 0,1 mol·dm⁻³, V = 0,020 dm³. Base: V = 0,025 dm³, c = ?",
                        "3. n = cV for the acid | n(H₂SO₄) = 0,1 × 0,020 = 0,002 mol",
                        "4. The mole ratio | n(NaOH) = [0] × 0,002 = 0,004 mol",
                        "5. What is asked | c(NaOH) = 0,004 ÷ 0,025 = 0,16 mol·dm⁻³"
                    },
                    All = new[] { new Gap("2", "½", "1") { Help = "On the bead board, one acid bead pairs with two NaOH beads. Here too: read the numbers in front of H₂SO₄ and NaOH." } }
                },
                Why = "Each H₂SO₄ gives two H⁺ ions, so it needs two NaOH. The mole ratio is always read from the balanced equation, as the beads pair up on the board."
            });
            // The five steps, with help: the first steps are filled in. The next question has no help at all.
            double other = Math.Round(2 * 0.0025 / (0.16 + 0.01 * Random.Next(0, 9)) * 1000, 1), nb = 0.005, cb = nb / (other / 1000);
            Questions.Add(new Question
            {
                Concept = "The five steps of a titration calculation", Marks = 6, KeepOrder = true,
                Ask = $"In another school, 25 cm³ of the same 0,1 mol·dm⁻³ oxalic acid needs {Num(other, 1)} cm³ of a sodium hydroxide solution. Fill the gaps in the five steps to find the concentration of the base.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "1. Write the balanced equation. | (COOH)₂ + 2NaOH → (COONa)₂ + 2H₂O",
                        $"2. Write what is given under each substance, with V in dm³. | Acid: c = 0,1 mol·dm⁻³, V = [0]. Base: V = {Num(other / 1000, 4)} dm³, c = ?",
                        "3. Find n of the substance whose c and V are both known. | n(acid) = cV = [1]",
                        "4. Use the mole ratio of the equation. | n(NaOH) = [2] × n(acid) = [3]",
                        "5. Calculate what is asked. | c(NaOH) = n ÷ V = [4]",
                        "Check with the formula. | c<sub>a</sub>V<sub>a</sub> ÷ c<sub>b</sub>V<sub>b</sub> = n<sub>a</sub> ÷ n<sub>b</sub> = [5]"
                    },
                    All = new[]
                    {
                        new Gap("0,025 dm³", "25 dm³", "0,25 dm³") { Help = "Divide cm³ by 1 000 to get dm³." },
                        new Gap("0,0025 mol", "2,5 mol", "0,025 mol") { Help = "Multiply c by V in dm³: 0,1 × 0,025." },
                        new Gap("2", "½", "1") { Help = "Read the numbers in front of (COOH)₂ and NaOH in the equation." },
                        new Gap("0,005 mol", "0,00125 mol", "0,0025 mol") { Help = "There are twice as many moles of NaOH as of acid." },
                        new Gap($"{Num(cb, 3)} mol·dm⁻³", $"{Num(cb / 2, 3)} mol·dm⁻³", $"{Num(nb / other, 5)} mol·dm⁻³") { Help = "Divide the moles of NaOH by its volume in dm³, not in cm³." },
                        new Gap("1 ÷ 2", "2 ÷ 1", "1 ÷ 1") { Help = "n<sub>a</sub> is the number in front of the acid, and n<sub>b</sub> the one in front of the base." }
                    }
                },
                Why = $"c(NaOH) = 0,005 ÷ {Num(other / 1000, 4)} = {Num(cb, 3)} mol·dm⁻³. The same five steps work for every titration, and also when a reactant is in excess. The formula works only when the acid and the base have reacted exactly."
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
