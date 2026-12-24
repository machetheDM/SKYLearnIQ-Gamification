using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A loudspeaker on a motor-driven trolley, a microphone and a frequency meter. One unit in the scene is 40 cm.</summary>
    public class DopplerMeasure : Experiment
    {
        const double Metres = 0.4, HalfSpeed = 0.5, Left = -5.4, Right = 4.2;   // metres per unit, slow motion, ends of the run
        double source, air, sound;                  // Hz, °C, m·s⁻¹
        double real, gate, x = Left, wait, noise, noiseTimer, spin;
        double? towards, away;
        int running;                                // 1 towards the microphone, −1 away, 0 at rest

        Prop trolley;
        LabSlider speed;
        Sign meter;

        public override string Id => "doppler-measure";
        public override string Title => "Measure the speed of sound with the Doppler effect";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Measure how the frequency changes with the speed of a sound source, and use it to find the speed of sound in the hall.";
        public override string[] Method => new[]
        {
            "Set the speed of the trolley.",
            "Run the trolley towards the microphone and note the frequency.",
            "Run it back, away from the microphone, and note the frequency.",
            "Record the readings. Repeat for at least four speeds, from slow to fast."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Speed and direction of the source"), ("Dependent", "Frequency measured by the microphone"),
            ("Controlled", "Frequency of the source, air temperature, position of the microphone")
        };
        public override string[] Safety => new[] { "Keep hands, hair and clothes away from the moving cable and trolley.", "A steady high sound can damage hearing. Keep it soft and switch it off between runs." };
        public override string Model => "The motion is shown at half speed. The motor starts and stops the trolley at once; a real trolley needs more track. The frequency meter is good to about 1 Hz.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", "v = f λ" };

        protected override void Build()
        {
            source = 3600 + 200 * Random.Next(0, 4);
            air = Random.Next(6, 35);
            sound = 331 + 0.6 * air;

            Scene.Room = "SchoolHall";
            Scene.Look(0.1, 1.3, 0, 21, 5, 16);
            Scene.Add("SoundTrack");
            trolley = Scene.Add("SoundTrolley", Left, 0.5, 0); trolley.Tap = "go";
            var mic = Scene.Add("Microphone", 6.5, 0, 0);
            var box = Scene.Add("FrequencyMeter", 2.6, 0, -4.6); box.Scale = 1.3;
            meter = Scene.Display(box, "Display", 0.52, "7CFFB2");
            Scene.Cable(mic.Anchor("Plug"), box.Anchor("Plug"), "1F2937", -0.45);
            Scene.Display(trolley, "Display", 0.2).Text = Num(source, 0) + " Hz";
            Scene.Label("Microphone", 6.0, 1.85, 0, 0.32);
            Scene.Label("Light gates measure the speed", 0, 2.05, 0, 0.32);

            speed = Slider("speed", "Set the speed", 1, 5, 0.5, 2, "m·s⁻¹", NewSpeed);
            speed.Enabled = () => running == 0;
            var go = Button("go", "", Go, true);
            go.Text = () => running != 0 ? "Running…" : x < 0 ? "Run towards the microphone" : "Run away from the microphone";
            go.Enabled = () => running == 0;
            Read("Air temperature", () => Num(air, 0) + " °C");
            Read("Source", () => Num(source, 0) + " Hz");
            Read("Light gates", () => towards == null && away == null ? "…" : Num(gate) + " m·s⁻¹");
            Read("Towards", () => towards == null ? "…" : Num(towards.Value, 0) + " Hz");
            Read("Away", () => away == null ? "…" : Num(away.Value, 0) + " Hz");
            Table.Columns = new[] { new Column("Trolley speed", "m·s⁻¹"), new Column("Frequency towards", "Hz", 0), new Column("Frequency away", "Hz", 0) };
            Table.Needed = 4; Table.MaxRows = 9;
            NewSpeed();
            Message = "The loudspeaker plays one steady note. Run the trolley towards the microphone.";
            Ask(); WavesLab.Mix(Questions, Seed);
        }

        /// <summary>The motor never runs at exactly the speed on the dial, so the light gates measure it.</summary>
        void NewSpeed()
        {
            towards = away = null;
            real = speed.Value * (1 + Wobble(0.03));
            gate = Math.Round(real * (1 + Wobble(0.004)), 2);
        }

        void Go()
        {
            running = x < 0 ? 1 : -1; wait = 0.3;
            Message = running > 0 ? "The source moves towards the microphone. Compare the meter with the source." : "The source moves away from the microphone. Watch the meter.";
        }

        double Heard => running == 0 || wait > 0 ? source : running > 0 ? source * sound / (sound - real) : source * sound / (sound + real);

        protected override void Tick(double dt)
        {
            if (wait > 0) wait -= dt;
            else if (running != 0)
            {
                double step = real * HalfSpeed / Metres * dt * running;
                x += step; spin -= step / 0.13 * 180 / Math.PI;
                if (running > 0 && x >= Right) { x = Right; Finish(ref towards); }
                else if (running < 0 && x <= Left) { x = Left; Finish(ref away); }
            }
            noiseTimer -= dt;
            if (noiseTimer <= 0) { noiseTimer = 0.2; noise = Wobble(0.9); }
            trolley.At = new V3(x, 0.5, 0);
            foreach (var w in new[] { "Wheel1", "Wheel2", "Wheel3", "Wheel4" }) trolley[w].Turn = new V3(0, 0, spin % 360);
            meter.Text = Num(Heard + noise, 0) + " Hz";
        }

        void Finish(ref double? reading)
        {
            reading = Math.Round(Heard + Wobble(0.8));
            running = 0;
            Message = towards != null && away != null ? "You have both frequencies for this speed. Record them, then choose another speed." : "Good. Now run it the other way at the same speed.";
        }

        protected override Cell[] Measure()
        {
            if (running != 0) { Message = "Wait until the trolley stops."; return null; }
            if (towards == null || away == null) { Message = "Run the trolley both ways at this speed first."; return null; }
            if (Table.Numbers("Trolley speed").Contains(gate)) { Message = "You have already recorded this run. Choose another speed."; return null; }
            Message = Table.Rows.Count + 1 < Table.Needed ? "Recorded. Choose another speed." : "Recorded. Use the graph, then answer the questions.";
            return new Cell[] { gate, towards.Value, away.Value };
        }

        public override Graph Graph() => Table.Rows.Count == 0 ? null : new Graph
        {
            Title = "Frequency against speed", X = "Speed of the source (m·s⁻¹)", Y = "Frequency heard (Hz)", FromZero = false, MinX = 0,
            Series =
            {
                new Series { Name = "Towards the microphone", Colour = "2563EB", Fit = true, Points = Pairs("Frequency towards") },
                new Series { Name = "Away from the microphone", Colour = "DC2626", Fit = true, Points = Pairs("Frequency away") }
            }
        };
        List<(double, double)> Pairs(string column) => Table.Numbers("Trolley speed").Zip(Table.Numbers(column), (a, b) => (a, b)).ToList();

        // The fastest run has the largest change of frequency, so a 1 Hz error matters least there.
        (double v, double f) Best => Table.Rows.Count == 0 ? (4, source * sound / (sound - 4)) : Table.Rows.Select(r => (r[0].Number, r[1].Number)).OrderBy(r => r.Item1).Last();
        double Found { get { var (v, f) = Best; return f * v / Math.Max(1, f - source); } }

        void Ask()
        {
            double cyclist = new[] { 11, 12, 13, 14 }[Random.Next(4)], horn = new[] { 1800, 2200, 2400 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Frequency at a steady speed", Marks = 2, Ask = "The trolley comes closer to the microphone at a steady speed. What does the frequency meter show during the run?",
                Options = new[] { "A steady frequency that is higher than the source", "A frequency that rises all the time as the trolley gets nearer", "A steady frequency that is lower than the source" }, Right = 0,
                Why = "The change depends on the speed of the source, not on its distance. A steady speed gives a steady frequency.",
                Slips = { new Slip { Option = 1, Code = "distance-changes-pitch", Help = "The sound gets louder as it comes nearer. Is that the same as a higher frequency?" }, new Slip { Option = 2, Code = "sign", Help = "Are the crests closer together or further apart in front of a moving source?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Choice of source", Marks = 2, Ask = "Why does this experiment use a high frequency, and not a low one such as 200 Hz?",
                Options = new[] { "The change in frequency is larger, so a 1 Hz reading error matters less", "High frequencies travel faster through the air", "The Doppler effect only happens at high frequencies" }, Right = 0,
                Why = "The change is a fixed fraction of the source frequency. At 200 Hz it would be only about 2 or 3 Hz, which this meter can hardly measure.",
                Slips = { new Slip { Option = 1, Code = "pitch-changes-speed", Help = "At a concert, do the high and low notes reach you at different times?" }, new Slip { Option = 2, Code = "only-high", Help = "You hear the Doppler effect with a truck engine too, and that is a low sound." } }
            });
            Questions.Add(new Question
            {
                Concept = "Calculate the speed of sound", Marks = 4, Unit = "m·s⁻¹", Within = 0.015,
                Ask = $"Use your fastest run towards the microphone. The source is {Num(source, 0)} Hz. Calculate the speed of sound in the hall.",
                Answer = () => Found,
                Slips =
                {
                    new Slip { Code = "listener-moves", Value = () => Best.v * source / Math.Max(1, Best.f - source), Help = "You used the formula for a moving listener. Here the source moves, so its speed is below the line." },
                    new Slip { Code = "used-away", Value = () => { double f = Table.Rows.Count == 0 ? 1 : Table.Rows.OrderBy(r => r[0].Number).Last()[2].Number; return f * Best.v / Math.Max(1, source - f); }, Help = "That uses the frequency from the run away from the microphone." }
                },
                Working = () => new[] { "f<sub>L</sub> = v / (v − v<sub>s</sub>) × f<sub>s</sub>", $"{Num(Best.f, 0)} = v / (v − {Num(Best.v)}) × {Num(source, 0)}", $"{Num(Best.f, 0)}v − ({Num(Best.f, 0)})({Num(Best.v)}) = {Num(source, 0)}v", $"v = ({Num(Best.f, 0)})({Num(Best.v)}) ÷ ({Num(Best.f, 0)} − {Num(source, 0)}) = {Num(Found, 0)} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Predict a frequency", Marks = 3, Unit = "Hz", Within = 0.004,
                Ask = $"In this hall, a buzzer of {Num(horn)} Hz moves away from you at {Num(cyclist)} m·s⁻¹. You stand still. Use your speed of sound to calculate the frequency that you hear.",
                Answer = () => horn * Found / (Found + cyclist),
                Slips = { new Slip { Code = "sign", Value = () => horn * Found / (Found - cyclist), Help = "The buzzer moves away. Should you hear a higher or a lower frequency?" } },
                Working = () => new[] { "f<sub>L</sub> = v / (v + v<sub>s</sub>) × f<sub>s</sub>", $"= {Num(Found, 0)} / ({Num(Found, 0)} + {Num(cyclist)}) × {Num(horn)}", $"= {Num(horn * Found / (Found + cyclist), 0)} Hz" }
            });
            Questions.Add(new Question
            {
                Concept = "Sound and temperature", Marks = 2, Ask = "Sound travels slower in cold air. A class repeats this experiment on a very cold morning in Sutherland, with the same source and the same trolley speeds. What happens to the change in frequency?",
                Options = new[] { "It is a little larger", "It is a little smaller", "It is exactly the same" }, Right = 0,
                Why = "With a smaller v, the trolley's speed is a larger fraction of the speed of sound, so v / (v − v<sub>s</sub>) is larger.",
                Slips = { new Slip { Option = 1, Code = "slow-sound-small-shift", Help = "Try it with numbers. Work out v / (v − 5) for v = 350 and for v = 330." }, new Slip { Option = 2, Code = "ignores-v", Help = "The speed of sound is in the formula. It is not the same on a cold day." } }
            });
        }
    }
}
