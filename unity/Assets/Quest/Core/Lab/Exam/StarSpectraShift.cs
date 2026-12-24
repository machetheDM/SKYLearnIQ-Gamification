using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Absorption lines of hydrogen in the laboratory and in the light of two galaxies. Not to scale.</summary>
    public class StarSpectraShift : ExamProblem
    {
        static readonly double[] Lines = { 656.3, 486.1, 434.0, 410.2 };    // nm, measured
        static readonly double[] Rows = { 3.05, 1.8, 0.55 };                // heights of the lower edges of X, Y and Z
        const double High = 0.8, Depth = -1.6;
        double red, blue; int moving;                           // the change in wavelength as a fraction, and which row moves away: 1 or 2
        double Seen => Math.Round(486 * (1 + red));             // nm, the 486 nm line in the light of the galaxy that moves away

        readonly Prop[] galaxies = new Prop[2];
        readonly Shape[] arrows = new Shape[2]; readonly Sign[] motions = new Sign[2];
        readonly List<Shape> copies = new List<Shape>();
        LabSlider slide;
        Question which;
        double clock, drawn = double.NaN;

        public override string Id => "exam-star-spectra-shift";
        public override string Title => "Which galaxy moves away?";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override string Aim => "Compare the dark lines in the light of two galaxies with the lines from a laboratory. Decide how the galaxies move.";
        public override string[] Problem => new[]
        {
            "The scene shows three spectra. Spectrum X is made in a laboratory on Earth: white light goes through cool hydrogen gas. Spectra Y and Z are made with the light of two galaxies that contain hydrogen.",
            "One galaxy moves away from the Earth and the other one moves towards the Earth.",
            "You can slide a white copy of the lines of X over the other two spectra.",
            "Take the speed of light as 3,0 × 10⁸ m·s⁻¹."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 6.2", "NSC November 2023 P1, question 6.2", "NSC May/June 2023 P1, question 6.2", "NSC November 2016 P1, question 6.2" };
        public override string Model => "The shift towards blue is much larger than for any galaxy that we know, so that you can see it. Sizes and distances are not to scale. For distant galaxies the light is stretched because space itself expands. This has the same effect on the lines as moving away.";
        public override string[] DataSheet => new[] { "c = f λ", "c = 3,0 × 10⁸ m·s⁻¹", "1 nm = 10⁻⁹ m" };

        static double X(double nm) => (nm - 600) / 500 * 7.5;

        protected override void Build()
        {
            red = 0.035 + 0.005 * Random.Next(0, 6); blue = -0.03 - 0.005 * Random.Next(0, 4); moving = 1 + Random.Next(0, 2);
            Scene.Room = "NightSky"; Scene.Look(0, 3.3, 0, 14.6, 0, 5);
            for (int row = 0; row < 3; row++)
            {
                var band = Scene.Add("Rainbow", 0, Rows[row], Depth); band["Black"].Visible = false;
                foreach (var p in new[] { "White", "Invisible" }) band[p].Scale = new V3(1, High, 1);
                foreach (double nm in Lines) Bar("05070B", 0.055, High, nm * (1 + Shift(row)), row, 0.025);
                Scene.Label("XYZ".Substring(row, 1), -4.05, Rows[row] + High / 2, Depth, 0.42);
            }
            Scene.Label("Blue end", -2.7, Rows[0] + High + 0.25, Depth, 0.25, "1D4ED8"); Scene.Label("Red end", 1.9, Rows[0] + High + 0.25, Depth, 0.25, "B91C1C");
            for (int nm = 400; nm <= 700; nm += 100) Scene.Label(nm + " nm", X(nm), Rows[2] - 0.2, Depth, 0.2);
            for (int row = 1; row < 3; row++) foreach (double nm in Lines) copies.Add(Bar("FFFFFF", 0.03, High + 0.16, nm, row, 0.05));
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -2.3 : 2.3;
                galaxies[i] = Scene.Add("Galaxy", x, 5.75, 4); galaxies[i].Scale = 1.05; galaxies[i].Turn = new V3(0, 0, i * 50); galaxies[i].Tap = "copy";
                Scene.Label("Galaxy " + "YZ"[i], x, 4.72, 2, 0.28);
                arrows[i] = Scene.Shape("FDE047", 1, true); motions[i] = Scene.Label("", x, 6.95, 2, 0.26);
            }
            Ask();
            Button("copy", "Put the copy on spectrum X again", () => slide.Set(0));
            slide = Slider("slide", "Slide the copy of the lines of X", -6, 10, 0.5, 0, "%", () => Message = slide.Value == 0 ? "The white lines are at the same wavelengths as in the laboratory." : "Try to put the white lines exactly on the dark lines of Y, and then on those of Z.");
            slide.Format = v => v == 0 ? "Not moved" : v > 0 ? "To the red end" : "To the blue end";
            ReadAfter(which, "Spectrum Y", () => moving == 1 ? "Red shift" : "Blue shift"); ReadAfter(which, "Spectrum Z", () => moving == 2 ? "Red shift" : "Blue shift");
            Message = "Compare the dark lines of Y and Z with the lines of X. The pattern is the same, but it is not in the same place.";
        }

        double Shift(int row) => row == 0 ? 0 : row == moving ? red : blue;
        Shape Bar(string colour, double w, double h, double nm, int row, double before)
        { var s = Scene.Shape(colour, 1, true).Panel(w, h); s.At = new V3(X(nm), Rows[row] + High / 2, Depth - before); return s; }

        protected override void Pose(double dt)
        {
            clock += dt;
            if (slide.Value != drawn) { drawn = slide.Value; for (int i = 0; i < copies.Count; i++) { double nm = Lines[i % 4] * (1 + drawn / 100); copies[i].At = new V3(X(nm), copies[i].At.Y, copies[i].At.Z); } }
            for (int i = 0; i < 2; i++)
            {
                // After the question about the motion, the galaxies move: away and smaller, or closer and larger.
                bool away = i + 1 == moving; double t = which.Closed ? clock % 5 / 5 : 0, x = i == 0 ? -2.3 : 2.3;
                var way = new V3(x > 0 ? 0.45 : -0.45, 0.16, 0.9) * (away ? 1 : -1);
                galaxies[i].At = new V3(x, 5.75, 4) + way * (which.Closed ? (t - (away ? 0 : 1)) * 3.2 + (away ? 0 : 3.2 * 0.6) : 0);
                arrows[i].Visible = which.Closed; motions[i].Visible = which.Closed;
                if (!which.Closed || motions[i].Text != "") continue;
                motions[i].Text = away ? "moves away" : "moves towards the Earth";
                var tail = new V3(x + (x > 0 ? 0.75 : -0.75), 5.55, 1); var tip = way.Unit; var flat = new V3(tip.X * 2.2, tip.Y * 2.2, tip.Z * 1.2);
                arrows[i].Arrow(tail - flat * 0.25, tail + flat * 0.45, 0.06);
            }
        }

        void Ask()
        {
            string y = moving == 1 ? "Y" : "Z", other = moving == 1 ? "Z" : "Y";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Type of spectrum", Marks = 1, Ask = "Name the type of spectrum that is shown.",
                Options = new[] { "Line absorption spectrum", "Line emission spectrum", "Continuous spectrum" },
                Why = "It has all the colours with dark lines, where the cool gas has absorbed certain wavelengths.",
                Slips = { new Slip { Option = 1, Code = "emission-for-absorption", Help = "An emission spectrum has bright lines on a dark background." }, new Slip { Option = 2, Code = "missed-dark-lines", Help = "A continuous spectrum has no dark lines." } },
                Show = () => { slide.Set(0); Message = "Look at the background of each spectrum, and at the lines."; }
            });
            Questions.Add(which = new Question
            {
                Number = "1.2", Concept = "Which galaxy moves away", Marks = 3, Ask = "Which spectrum is from the galaxy that moves away from the Earth? Choose the answer with the right explanation.",
                Options = new[]
                {
                    $"{y}: its lines are shifted towards the red end, so the detected wavelengths are longer", $"{other}: its lines are shifted towards the blue end, so the detected wavelengths are shorter",
                    $"{y}: its lines are shifted towards the red end, so the detected frequencies are higher", $"{other}: its lines are shifted towards the blue end, so the light has become weaker"
                },
                Why = "When a source moves away, the waves that reach us are longer and their frequency is lower. Red light has longer wavelengths than blue light.",
                Slips =
                {
                    new Slip { Option = 1, Code = "blue-shift-is-away", Help = "Think of a siren that drives away. Is the wavelength behind it longer or shorter?" }, new Slip { Option = 2, Code = "red-is-high-frequency", Help = "Your spectrum is right. But does red light have a high or a low frequency?" },
                    new Slip { Option = 3, Code = "shift-is-brightness", Help = "The lines have moved to other wavelengths. This has nothing to do with brightness." }
                },
                Show = () => { slide.Set(0); Message = "Find the line in the red part of X. Now find the same line in Y and in Z. Slide the white copy to follow it."; },
                Prove = () => { slide.Set(Math.Round(red * 200) / 2); Message = $"The white copy fits on the lines of {y} when it moves towards the red end. The galaxies now show how they move."; }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Meaning of red shift", Marks = 2, Ask = "What does the term red shift mean?",
                Options = new[]
                {
                    "The spectral lines are detected at longer wavelengths, closer to the red end of the spectrum, because the source moves away", "All the light of a source turns red, because the source moves away",
                    "The spectral lines are detected at higher frequencies, closer to the red end of the spectrum, because the source moves away", "The spectral lines are detected at longer wavelengths, because the source is hotter"
                },
                Why = "Red shift is the Doppler effect for light. Longer wavelength means lower frequency.",
                Slips =
                {
                    new Slip { Option = 1, Code = "turns-red", Help = "All the colours are still there. What has moved?" }, new Slip { Option = 2, Code = "red-is-high-frequency", Help = "Use c = f λ. The wavelength is longer, so what happens to f?" },
                    new Slip { Option = 3, Code = "temperature", Help = "This shift is caused by motion." }
                },
                Show = () => { slide.Set(5); Message = "The white copy has moved towards the red end. Read the scale: are its wavelengths longer or shorter now?"; }
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Frequency of the shifted line", Marks = 3, Unit = "× 10¹⁴ Hz", Within = 0.012, Ask = $"A line has a wavelength of 486 nm in the laboratory. In the light of the galaxy that moves away, the same line has a wavelength of {Num(Seen)} nm. Calculate the frequency of this line as it is detected on Earth.",
                Answer = () => 3000 / Seen,
                Slips =
                {
                    new Slip { Code = "laboratory-wavelength", Value = () => 3000 / 486.0, Help = "That is the frequency in the laboratory. Use the wavelength that is detected on Earth." },
                    new Slip { Code = "powers-of-ten", Value = () => 3e8 / Seen, Help = "Change nm to m first: 1 nm = 10⁻⁹ m. Then type only the number in front of 10¹⁴." }
                },
                Working = () => new[] { "c = f λ", $"3,0 × 10⁸ = f({Num(Seen)} × 10⁻⁹)", $"f = {Num(3000 / Seen)} × 10¹⁴ Hz" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "What changes for light from a source that moves away", Marks = 3, Ask = "Compare the light that we detect from the galaxy that moves away with light from the same gas in the laboratory. Choose every statement that is true.",
                Options = new[] { "The wavelength of each line is longer", "The frequency of each line is lower", "The speed of the light is the same", "The speed of the light is lower", "Some lines are shifted to the red end and others to the blue end" },
                Rights = new[] { 0, 1, 2 },
                Why = "Light always moves at 3,0 × 10⁸ m·s⁻¹ in a vacuum. With c = f λ, a longer wavelength gives a lower frequency.",
                Slips = { new Slip { Option = 3, Code = "speed-of-light-changes", Help = "The speed of light in a vacuum doesn't depend on the motion of the source." }, new Slip { Option = 4, Code = "lines-move-apart", Help = "One slide of the copy fits all four lines. What does this tell you?" } },
                Show = () => { slide.Set(3); Message = "All the white lines move together. In which direction did each one move?"; }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A larger red shift", Marks = 2, Ask = "The lines of another galaxy, W, have a larger red shift than the lines of the galaxy that moves away. What can you conclude about galaxy W?",
                Options = new[] { "It moves away faster", "It moves away more slowly", "It moves towards the Earth faster", "It is larger" },
                Why = "The faster a source moves away, the more its wavelengths are stretched.",
                Slips = { new Slip { Option = 1, Code = "larger-shift-slower", Help = "What shift does a galaxy have that doesn't move?" }, new Slip { Option = 2, Code = "red-shift-is-towards", Help = "A red shift shows that a source moves away." }, new Slip { Option = 3, Code = "shift-is-size", Help = "The shift shows motion only." } },
                Show = () => { slide.Set(2); Message = "This is a small shift. Slide the copy further to the red end to make a larger one. Which speed belongs to a shift of zero?"; }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Uses of the Doppler effect", Marks = 2, Ask = "Choose every instrument or method that uses the Doppler effect.",
                Options = new[] { "Measuring how fast blood flows with ultrasound", "Listening to the heartbeat of an unborn baby with ultrasound", "Listening to a heartbeat with a stethoscope", "A light meter that measures how bright a room is" },
                Rights = new[] { 0, 1 },
                Why = "The blood and the walls of the heart move, so the ultrasound that they reflect has another frequency.",
                Slips = { new Slip { Option = 2, Code = "stethoscope", Help = "A stethoscope only carries the sound to the ear. Its frequency is not compared with anything." }, new Slip { Option = 3, Code = "light-meter", Help = "Nothing moves here. A light meter uses the photoelectric effect." } }
            });
        }
    }
}
