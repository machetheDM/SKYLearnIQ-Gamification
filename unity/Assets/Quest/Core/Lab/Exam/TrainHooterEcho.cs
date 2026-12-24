using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A train drives towards a cliff and its driver hears the echo of the hooter. 1 unit is 2 m.</summary>
    public class TrainHooterEcho : ExamProblem
    {
        const double Sound = 340, Metres = 2, Length = 0.45, Cliff = 9, Home = -5.6;     // m·s⁻¹, metres in a unit, s, units, units
        double fs, vs;                                          // Hz, m·s⁻¹
        double AtCliff => fs * Sound / (Sound - vs);
        double Echo => AtCliff * (Sound + vs) / Sound;

        Prop train, wagon; WavesArcs sent, back;
        LabChoice waves;
        Shape sentGap, backGap; Sign driver, wall, sentName, backName;
        Question cliff, echo;
        bool gaps;

        public override string Id => "exam-train-hooter-echo";
        public override string Title => "A train, a cliff and an echo";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override string Aim => "A sound reflects from a cliff, and the source hears its own echo. Use the Doppler effect twice.";
        public override string[] Problem => new[]
        {
            $"A train travels at a constant velocity of {Num(vs)} m·s⁻¹ along a straight track towards a tunnel in a high cliff. The driver sounds the hooter, which sends out sound with a frequency of {Num(fs)} Hz.",
            "The sound reflects from the cliff. The reflected sound has the same frequency as the sound that reaches the cliff. After a short time the driver hears the reflected sound.",
            "Take the speed of sound in air as 340 m·s⁻¹. Ignore the effects of wind."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 6", "NSC May/June 2023 P1, question 6.1", "NSC May/June 2022 P1, question 6", "NSC May/June 2018 P1, question 6" };
        public override string Model => "The clock runs 20 times slower than real time. Only some of the wave fronts are drawn, and only the part of each one that moves along the track. The cliff reflects sound like a flat wall.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", "v = f λ" };

        protected override void Build()
        {
            fs = 320 + 10 * Random.Next(0, 17); vs = 22 + 2 * Random.Next(0, 7);
            Scene.Room = "WavesValley"; Scene.Look(0.6, 2.0, 0, 20.5, -9, 9);
            wagon = Scene.Add("WavesWagon"); train = Scene.Add("WavesTrain"); train.Tap = "play"; train.Scale = wagon.Scale = 1 / Metres;
            sent = new WavesArcs(Scene, 12, "1D4ED8", 0, 26); back = new WavesArcs(Scene, 13, "C2410C", 180, 26);
            sentGap = Scene.Shape("1D4ED8", 1, true); backGap = Scene.Shape("C2410C", 1, true);
            sentName = Scene.Label("", 0, 0, 0, 0.3, "1D4ED8"); backName = Scene.Label("", 0, 0, 0, 0.3, "9A3412");
            driver = Scene.Label("", 0, 0, 0, 0.3); wall = Scene.Label("", 8.0, 4.6, -1.0, 0.3);
            Ask();
            Timeline(Length, 1 / 20.0);
            waves = Choice("waves", "Show the waves", new[] { "All", "Sent out", "Reflected" }, () => { gaps = false; });
            ReadAfter(cliff, "Frequency at the cliff", () => Num(AtCliff) + " Hz");
            ReadAfter(echo, "Echo that the driver hears", () => Num(Echo) + " Hz");
            Message = "Press Play. The blue waves go to the cliff. The orange waves come back.";
        }

        double Front(double t) => Home + vs * t / Metres;
        /// <summary>The hooter is 1 m behind the front of the train. The driver sits next to it.</summary>
        double Hooter(double t) => Front(t) - 0.5;

        protected override void Pose(double dt)
        {
            const double height = 1.7;
            train.At = new V3(Front(Now), 0, 0); wagon.At = new V3(Front(Now) - 6.6, 0, 0);
            int oneIn = (int)Math.Round(3.6 * fs / (Sound - vs)); double gap = oneIn / fs;    // about one front for each 3,6 m
            var all = new List<WavesFront>();
            for (int k = (int)Math.Floor(Now / gap); k >= 0; k--) all.Add(new WavesFront { From = new V3(Hooter(k * gap), height, 0), Radius = (Now - k * gap) * Sound / Metres });
            // After the cliff a front moves as if it came from behind the rock. It is drawn until it has passed the driver.
            var out1 = all.Where(f => f.From.X + f.Radius < Cliff + 0.05).ToList();
            var back1 = all.Where(f => f.From.X + f.Radius > Cliff + 0.05).Select(f => new WavesFront { From = new V3(2 * Cliff - f.From.X, height, 0), Radius = f.Radius }).ToList();
            var none = new List<WavesFront>();
            sent.Draw(waves.Index == 2 ? none : out1, 30); back.Draw(waves.Index == 1 ? none : back1.Where(f => f.From.X - f.Radius > Hooter(Now) - 1.6).ToList(), 40);

            bool a = gaps && out1.Count > 2 && waves.Index != 2, b = gaps && back1.Count > 2 && waves.Index != 1;
            sentGap.Visible = sentName.Visible = a; backGap.Visible = backName.Visible = b;
            if (a) Gap(sentGap, sentName, out1[out1.Count - 1].From.X + out1[out1.Count - 1].Radius, out1[out1.Count - 2].From.X + out1[out1.Count - 2].Radius, height + 0.55, height + 1.05);
            if (b) Gap(backGap, backName, back1[back1.Count - 1].From.X - back1[back1.Count - 1].Radius, back1[back1.Count - 2].From.X - back1[back1.Count - 2].Radius, height - 0.55, height - 1.0);
            driver.Text = echo.Closed ? "Echo: " + Num(Echo) + " Hz" : "Driver"; driver.At = new V3(Hooter(Now) - 0.5, 2.75, 0);
            wall.Text = cliff.Closed ? "At the cliff: " + Num(AtCliff) + " Hz" : "Cliff";
        }

        void Gap(Shape bar, Sign name, double x, double y, double height, double text)
        {
            WavesShapes.Span(bar, new V3(Math.Min(x, y), height, -0.1), new V3(Math.Max(x, y), height, -0.1), 0.18, 0.08);
            name.At = new V3((x + y) / 2, text, -0.1); name.Text = "same gap";
        }
        Action With(int show, Action a, bool measure = false) => () => { waves.Index = show; a(); gaps = measure; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Name the phenomenon", Marks = 1, Ask = "The driver hears a reflected sound with another frequency than the hooter sends out. Name the phenomenon that explains this change in frequency.",
                Options = new[] { "The Doppler effect", "Reflection", "Refraction", "The photoelectric effect" },
                Why = "Reflection sends the sound back, but it doesn't change the frequency. The motion of the train does.",
                Slips = { new Slip { Option = 1, Code = "echo-changes-frequency", Help = "The cliff reflects the sound with the same frequency that reaches it." } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Wavelength when the train stands still", Marks = 3, Unit = "m", Ask = "Calculate the wavelength of the sound in front of the train if the train stands still.",
                Answer = () => Sound / fs,
                Slips = { new Slip { Code = "formula-upside-down", Value = () => fs / Sound, Help = "Start with v = f λ and make λ the subject." }, new Slip { Code = "moving-train", Value = () => (Sound - vs) / fs, Help = "That is for the moving train. Here the train stands still." } },
                Working = () => new[] { "v = f λ", $"340 = ({Num(fs)})λ", $"λ = {Num(Sound / fs)} m" }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Wave fronts in front of the train", Marks = 2, Ask = "The train moves. How does the distance between the wave fronts in front of it compare with the distance when it stands still?",
                Options = new[]
                {
                    "Smaller, because the train moves forward between one wave front and the next", "Greater, because the train pushes the wave fronts away from it",
                    "The same, because the frequency of the hooter stays the same", "Smaller, because the sound moves slower in front of the train"
                },
                Why = "Each wave front starts a little nearer to the cliff than the one before it. The speed of sound does not change.",
                Slips =
                {
                    new Slip { Option = 1, Code = "source-pushes-waves", Help = "Once a wave front has left the hooter, it moves at the speed of sound. The train can't push it." },
                    new Slip { Option = 2, Code = "hooter-frequency-only", Help = "The hooter sends out a front at equal times. But where is the train each time?" },
                    new Slip { Option = 3, Code = "speed-of-sound-changes", Help = "The speed of sound depends on the air only." }
                },
                Show = With(1, Run(() => 0, () => 0.16, "Watch where the hooter is each time that a new wave front starts."))
            });
            Questions.Add(cliff = new Question
            {
                Number = "1.4", Concept = "Frequency at the cliff", Marks = 4, Unit = "Hz", Within = 0.01, Ask = "Calculate the frequency of the sound that reaches the cliff.",
                Answer = () => AtCliff,
                Slips =
                {
                    new Slip { Code = "wrong-sign", Value = () => fs * Sound / (Sound + vs), Help = "The train moves towards the cliff. Must the frequency at the cliff be higher or lower?" },
                    new Slip { Code = "source-as-listener", Value = () => fs * (Sound + vs) / Sound, Help = "For this step the train is the source and the cliff is the listener. Where does the speed of the source belong?" }
                },
                Working = () => new[] { "The cliff is the listener and it stands still. The train is the source.", "f<sub>L</sub> = v / (v − v<sub>s</sub>) × f<sub>s</sub>", $"= 340 / (340 − {Num(vs)}) × {Num(fs)}", $"= {Num(AtCliff)} Hz" },
                Show = With(1, Run(() => 0, () => 0.16, "Only the blue waves are shown. Which one moves here: the source or the listener?")),
                Prove = With(1, Freeze(() => 0.12, "The blue waves reach the cliff closer together than when the train stands still. The scene shows the frequency there."))
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Echo compared with the sound at the cliff", Marks = 2, Ask = "How does the frequency that the driver hears in the echo compare with the frequency of the reflected sound that leaves the cliff?",
                Options = new[]
                {
                    "It is higher, because the driver moves towards the reflected waves", "It is the same, because the cliff doesn't change the frequency",
                    "It is lower, because the sound has travelled a long way", "It is lower, because the reflected waves move against the train"
                },
                Why = "The driver is now a listener who moves towards the source of the reflected sound, so the driver meets more waves each second.",
                Slips =
                {
                    new Slip { Option = 1, Code = "forgot-second-shift", Help = "That is true at the cliff. But the driver doesn't stand still." }, new Slip { Option = 2, Code = "distance-changes-frequency", Help = "A sound gets softer with distance. Its frequency doesn't change." },
                    new Slip { Option = 3, Code = "against-means-lower", Help = "Does the driver meet more waves each second, or fewer?" }
                },
                Show = With(2, Run(() => 0.16, () => Length, "Only the orange waves are shown. Watch the driver meet them."))
            });
            Questions.Add(echo = new Question
            {
                Number = "1.6", Concept = "Frequency of the echo", Marks = 4, Unit = "Hz", Within = 0.01, Ask = "Calculate the frequency of the reflected sound that the driver hears.",
                Answer = () => Echo,
                Slips =
                {
                    new Slip { Code = "only-second-shift", Value = () => fs * (Sound + vs) / Sound, Help = $"The sound that leaves the cliff doesn't have a frequency of {Num(fs)} Hz. Use your answer to 1.4." },
                    new Slip { Code = "same-formula-twice", Value = () => AtCliff * Sound / (Sound - vs), Help = "In this step the train is the listener, not the source. Where does the speed of the listener belong?" }
                },
                Working = () => new[] { "Now the cliff is the source and it stands still. The driver is the listener.", "f<sub>L</sub> = (v + v<sub>L</sub>) / v × f<sub>s</sub>", $"= (340 + {Num(vs)}) / 340 × {Num(AtCliff)}", $"= {Num(Echo)} Hz" },
                Show = With(2, Run(() => 0.16, () => Length, "The cliff is the source of the orange waves. Which one moves now: the source or the listener?")),
                Prove = With(0, Freeze(() => 0.3, "The reflected waves have the same short wavelength as the waves that reach the cliff. The driver also moves towards them, so the frequency goes up a second time."), true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Hooter heard directly", Marks = 2, Ask = $"What frequency does the driver hear directly from the hooter of the train, before the echo comes back?",
                Options = new[]
                {
                    $"{Num(fs)} Hz, because the driver and the hooter have the same velocity", $"Higher than {Num(fs)} Hz, because the train moves forward",
                    $"Lower than {Num(fs)} Hz, because the driver moves away from the sound", $"{Num(fs)} Hz, because the train moves at a constant velocity"
                },
                Why = "There is no relative motion between the hooter and the driver, so there is no Doppler effect.",
                Slips =
                {
                    new Slip { Option = 1, Code = "moving-means-higher", Help = "Compare the velocity of the driver with the velocity of the hooter." },
                    new Slip { Option = 2, Code = "moving-means-lower", Help = "Compare the velocity of the driver with the velocity of the hooter." },
                    new Slip { Option = 3, Code = "constant-velocity-reason", Help = "The cliff also gets sound from a train with a constant velocity, and there the frequency is higher. What is different for the driver?" }
                },
                Show = With(1, Run(() => 0, () => 0.16, "Look at the distance between the driver and the hooter while the train moves."))
            });
        }
    }
}
