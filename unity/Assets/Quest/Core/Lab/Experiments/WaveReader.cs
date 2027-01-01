using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, transverse pulses and waves. Every Grade 10 November paper counted in docs/physical-sciences-grade-10-plan.md has a
    /// wave diagram to read: the amplitude (often given crest to trough), the wavelength over one and a half or two waves, the period,
    /// f = 1/T and v = fλ. Many also have two pulses that meet. A rope on a grid in metres: a wave train whose amplitude, frequency and
    /// speed the learner sets, with a pause to read it off the grid; and two pulses that meet on the same side or on opposite sides and
    /// add up while they overlap (the principle of superposition), then move on unchanged.
    /// </summary>
    public class WaveReader : Experiment, IGrade10
    {
        public const double Length = 6, High = 0.45;
        public static readonly string[] Modes = { "A wave on a rope", "Two pulses meet" };
        public static readonly string[] Sides = { "Both crests", "A crest and a trough" };
        public static readonly string[] Ropes = { "Slack rope: 1 m·s⁻¹", "Tight rope: 2 m·s⁻¹" };
        double clock; bool paused;
        Plane plane; Outline rope; Sign state; LabChoice mode, side, ropeKind; LabSlider amp, freq, amp2;

        public override string Id => "wave-reader";
        public override string Title => "Read a wave, and watch two pulses meet";
        public override string Topic => "Transverse pulses and waves";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Read the amplitude, wavelength and period of a transverse wave off a grid, use f = 1/T and v = fλ, and see what happens when two pulses meet.";
        public override string[] Method => new[]
        {
            "Choose A wave on a rope. Set the amplitude, the frequency and the rope.",
            "Pause the wave. Read the amplitude and the wavelength off the grid: each square is 0,5 m across and 0,1 m high.",
            "Record the reading. The table works out T = 1/f and v = fλ. Check that v stays the same for one rope when f changes.",
            "Choose Two pulses meet. Send two crests, then a crest and a trough, and watch them overlap and pass."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The frequency of the source"), ("Dependent", "The wavelength"), ("Controlled", "The rope and its tension, so the wave speed stays the same") };
        public override string[] Safety => new[] { "Hold a real slinky or rope firmly at the end, and don't let it go while it is stretched." };
        public override string Model => "The rope is perfect: the pulses and the wave don't lose energy or change shape as they move. A real rope loses a little amplitude.";
        public override string[] DataSheet => new[] { "v = fλ", "T = 1/f", "f = 1/T" };

        public bool Train => mode.Index == 0;
        public double Speed => ropeKind.Index == 0 ? 1 : 2;
        public double Amplitude => amp.Value;
        public double Frequency => freq.Value;
        public double Wavelength => Speed / Frequency;
        public double Period => 1 / Frequency;

        /// <summary>The height of the rope at x (m) and time t (s). The wave comes in from the left; pulses from both ends.</summary>
        public double Y(double x, double t)
        {
            if (Train) { double front = Speed * t; return x > front ? 0 : Amplitude * Math.Sin(2 * Math.PI * (Frequency * t - x / Wavelength)); }
            double w = 0.5, a1 = amp.Value, a2 = (side.Index == 0 ? 1 : -1) * amp2.Value;
            double c1 = -w + Speed * t, c2 = Length + w - Speed * t;
            double Bump(double d) => Math.Abs(d) >= w ? 0 : 0.5 * (1 + Math.Cos(Math.PI * d / w));
            return a1 * Bump(x - c1) + a2 * Bump(x - c2);
        }
        public double Time => clock;
        /// <summary>Whether the pulses overlap now.</summary>
        public bool Overlap => !Train && Math.Abs((-0.5 + Speed * clock) - (Length + 0.5 - Speed * clock)) < 1;

        protected override void Build()
        {
            Scene.Look(0.55, 1.6, 0, 9.2, 0, 4);
            plane = new Plane(Scene, 0, Length, -High, High, 0.9, 3.2, new V3(-2.25, 1.55, 0)) { StepX = 0.5, StepY = 0.1, NameX = "x (m)", NameY = "y (m)", BoardAlpha = 0.95 };
            plane.TextX = v => Num(v, 1); plane.TextY = v => Num(v, 2);
            rope = plane.Line("B91C1C"); rope.Pixels = 4;
            state = Scene.Label("", 0.55, 3.35, 0, 0.2, "0F172A");
            mode = Choice("mode", "Show", Modes, () => { clock = 0; paused = false; Message = Train ? "A source at the left end moves up and down. Pause the wave to read it." : "Two pulses start from the two ends. Press Send."; });
            amp = Slider("amp", "Amplitude", 0.1, 0.3, 0.05, 0.2, "m"); freq = Slider("freq", "Frequency", 0.5, 2, 0.25, 1, "Hz");
            amp2 = Slider("amp2", "Amplitude of the right pulse", 0.1, 0.3, 0.05, 0.1, "m"); amp2.Visible = () => !Train;
            side = Choice("side", "The pulses are", Sides, () => { clock = 0; }); side.Visible = () => !Train;
            ropeKind = Choice("rope", "Rope", Ropes, () => { clock = 0; }); ropeKind.Index = 0;
            freq.Visible = () => Train;
            Button("pause", "Pause", () => { paused = !paused; Message = paused ? "Paused. Read the amplitude and the wavelength off the grid." : "The wave moves on."; }).Text = () => paused ? "Go on" : "Pause";
            Button("send", "Send", () => { clock = 0; paused = false; Message = "The pulses move towards each other."; }, true).Visible = () => !Train;
            Button("restart", "Start again", () => { clock = 0; paused = false; }).Visible = () => Train;
            Read("Time", () => Num(clock, 1) + " s");
            Read("Speed", () => Num(Speed, 0) + " m·s⁻¹");
            Table.Columns = new[] { new Column("Rope"), new Column("f", "Hz", 2), new Column("A", "m", 2), new Column("λ", "m", 2), new Column("T", "s", 2), new Column("v = fλ", "m·s⁻¹", 1) }; Table.Needed = 3; Table.MaxRows = 20;
            Message = "A source at the left end moves up and down. Pause the wave to read it.";
            Ask();
        }

        protected override void Tick(double dt)
        {
            if (!paused) clock += dt;
            if (!Train && clock > (Length + 1) / Speed + 0.5) clock = (Length + 1) / Speed + 0.5;
            var pts = Enumerable.Range(0, 241).Select(i => { double x = Length * i / 240; return (x, Y(x, clock)); }).ToArray();
            rope.Points = pts;
            state.Text = Train ? (paused ? "Paused" : "") : Overlap ? (side.Index == 0 ? "Overlap: they add up: constructive interference" : "Overlap: they cancel in part: destructive interference") : clock > Length / (2 * Speed) + 0.5 ? "They passed through each other unchanged" : "";
            if (!Train && Overlap) Message = side.Index == 0 ? "Where they overlap, the heights add: a bigger crest." : "Where they overlap, a crest and a trough partly cancel.";
            else if (!Train && clock > Length / (2 * Speed) + 0.5 && Message.StartsWith("Where they overlap")) Message = "Each pulse moved on with its own shape and size. Try the other pair, or other amplitudes.";
        }

        protected override Cell[] Measure()
        {
            if (!Train) { Message = "Record readings of the wave on the rope. Choose A wave on a rope."; return null; }
            if (!paused) { Message = "Pause the wave first, and read it off the grid."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Ropes[ropeKind.Index] && r[1].Number == Frequency && r[2].Number == Amplitude)) { Message = "This wave is in the table already. Change the frequency or the amplitude."; return null; }
            return new Cell[] { Ropes[ropeKind.Index], Frequency, Amplitude, Math.Round(Wavelength, 2), Math.Round(Period, 2), Math.Round(Frequency * Wavelength, 1) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            double h = new[] { 20, 30, 40, 50 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "A transverse wave in words", Marks = 2, Ask = "Which statement describes a transverse wave?",
                Options = new[] { "The particles of the medium vibrate perpendicular to the direction in which the wave moves", "The particles of the medium vibrate parallel to the direction in which the wave moves", "The particles of the medium move along with the wave", "The wave needs no medium to move through" },
                Why = "In a transverse wave the particles move up and down while the wave moves along.",
                Slips = { new Slip { Option = 1, Code = "longitudinal", Help = "That is a longitudinal wave, such as sound." }, new Slip { Option = 2, Code = "medium-moves", Help = "The energy moves along. The particles only vibrate about a fixed place." } }
            });
            Questions.Add(new Question
            {
                Concept = "Amplitude from crest to trough", Marks = 3, Unit = "m",
                Ask = $"The vertical distance from a crest to the next trough of a wave is {Num(h, 0)} cm. Calculate the amplitude in metres.",
                Answer = () => h / 200,
                Working = () => new[] { "amplitude = ½ × (crest to trough)", $"= ½ × {Num(h, 0)} cm = {Num(h / 2, 0)} cm", $"= {Num(h / 200, 2)} m" },
                Why = "The amplitude is the largest displacement from the rest position: half the distance from a crest to a trough.",
                Slips =
                {
                    new Slip { Value = () => h / 100, Code = "not-halved", Help = "The amplitude is measured from the rest position, not from the trough." },
                    new Slip { Value = () => h / 2, Code = "cm-not-m", Help = "The answer must be in metres." }
                }
            });
            double d = new[] { 3, 4.5, 6 }[Random.Next(3)], n = new[] { 1.5, 2, 2.5 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Wavelength from a diagram", Marks = 2, Unit = "m",
                Ask = $"From point P to point Q on a diagram of a wave there are {Num(n, 1)} waves. P and Q are {Num(d, 1)} m apart. Calculate the wavelength.",
                Answer = () => d / n,
                Working = () => new[] { $"{Num(n, 1)}λ = {Num(d, 1)} m", $"λ = {Num(d / n, 2)} m" },
                Why = "One wavelength is the length of one whole wave: crest to the next crest.",
                Slips = { new Slip { Value = () => d, Code = "whole-distance", Help = "The distance holds more than one wave. How many?" } }
            });
            double tP = new[] { 0.25, 0.4, 0.5, 0.8 }[Random.Next(4)], lam = new[] { 1.2, 1.5, 2, 2.4 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Speed from the period and the wavelength", Marks = 3, Unit = "m·s⁻¹",
                Ask = $"A wave has a wavelength of {Num(lam, 1)} m and a period of {Num(tP, 2)} s. Calculate the speed of the wave.",
                Answer = () => lam / tP,
                Working = () => new[] { $"f = 1/T = 1/{Num(tP, 2)} = {Num(1 / tP, 2)} Hz", $"v = fλ = ({Num(1 / tP, 2)})({Num(lam, 1)})", $"v = {Num(lam / tP, 2)} m·s⁻¹" },
                Why = "First find the frequency from the period, then v = fλ.",
                Slips = { new Slip { Value = () => lam * tP, Code = "period-as-frequency", Help = "v = fλ, and f is not the period. Use f = 1/T." } }
            });
            double a1 = new[] { 0.2, 0.3 }[Random.Next(2)], a2 = 0.1;
            Questions.Add(new Question
            {
                Concept = "Two pulses meet", Marks = 2,
                Ask = $"A crest with an amplitude of {Num(a1, 1)} m meets a trough with an amplitude of {Num(a2, 1)} m on the same rope. What happens at the moment they overlap completely?",
                Options = new[] { $"Destructive interference: a crest of {Num(a1 - a2, 1)} m", $"Constructive interference: a crest of {Num(a1 + a2, 1)} m", $"Destructive interference: the rope is flat", $"The pulses bounce off each other" },
                Why = "By the principle of superposition, the displacements add: a1 + (−a2). Then each pulse moves on unchanged.",
                Slips = { new Slip { Option = 1, Code = "add-sizes", Help = "A trough is a displacement below the rest position: it counts as negative." }, new Slip { Option = 2, Code = "always-zero", Help = "They only cancel fully when the amplitudes are equal." } }
            });
        }
    }
}
