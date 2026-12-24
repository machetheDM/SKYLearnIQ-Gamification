using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An ambulance drives past a listener, who records two frequencies. 1 unit is 2 m.</summary>
    public class SirenDrivesPast : ExamProblem
    {
        const double Sound = 340, Metres = 2, Length = 0.9, Pass = Length / 2;      // m·s⁻¹, metres in a unit, s, the moment of passing
        double near, away;                                      // Hz, the two readings, in whole numbers
        double Speed => Sound * (near - away) / (near + away);  // m·s⁻¹
        double Siren => near * (Sound - Speed) / Sound;         // Hz

        Prop ambulance; WavesRings rings; Sign ear, distance, front, behind;
        Shape track, frontGap, behindGap;
        Question which, speed, siren, sketch;
        double blink; double? begin; bool gaps;

        public override string Id => "exam-siren-drives-past";
        public override string Title => "A siren comes closer and drives away";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override string Aim => "Two frequencies are recorded as an ambulance passes. Find its speed and the frequency of its siren.";
        public override string[] Problem => new[]
        {
            "Thandi stands next to a straight road. An ambulance comes closer at a constant velocity, passes her, and drives away. Its siren sends out sound with a constant frequency.",
            $"An app on her phone records the frequency of the sound. It shows only two different values: {Num(near)} Hz and {Num(away)} Hz.",
            "Take the speed of sound in air as 340 m·s⁻¹. Ignore the effects of wind."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 6", "NSC May/June 2024 P1, question 6", "NSC November 2020 P1, question 6", "NSC May/June 2019 P1, question 6" };
        public override string Model => "The clock runs 15 times slower than real time, and only some of the wave fronts are drawn. The scene works out the sound as if the ambulance drives right through the place where Thandi stands. In real life it passes beside her, and the frequency drops in a short time and not all at once.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", "v = f λ" };

        protected override void Build()
        {
            double vs = 22 + 2 * Random.Next(0, 7), fs = 520 + 20 * Random.Next(0, 18);
            near = Math.Round(fs * Sound / (Sound - vs)); away = Math.Round(fs * Sound / (Sound + vs));
            Scene.Room = "Street"; Scene.Look(0, 1.5, 0.6, 22, 4, 14);
            ambulance = Scene.Add("Ambulance"); ambulance.Scale = 1 / Metres; ambulance.Tap = "play";
            var person = Scene.Add("Listener", 0, 0.075, 1.35); person.Scale = 1.15 / Metres;
            ear = Scene.Label("", 0, 1.5, 1.35, 0.3);
            rings = new WavesRings(Scene, 15);
            track = Scene.Shape("EA580C", 1, true); distance = Scene.Label("", 0, 0, 0, 0.32, "9A3412");
            frontGap = Scene.Shape("7C3AED", 1, true); behindGap = Scene.Shape("EA580C", 1, true);
            front = Scene.Label("shorter λ", 0, 0, 0, 0.3, "5B21B6"); behind = Scene.Label("longer λ", 0, 0, 0, 0.3, "9A3412");
            Ask();
            Timeline(Length, 1 / 15.0);
            ReadAfter(which, "Thandi's phone", () => Num(Heard) + " Hz");
            ReadAfter(speed, "Speed of the ambulance", () => Num(Speed) + " m·s⁻¹");
            Message = "Press Play. Look at the gaps between the wave fronts in front of the ambulance and behind it.";
        }

        double Heard => Now < Pass ? near : away;
        double X(double t) => Speed * (t - Pass) / Metres;

        /// <summary>The wave fronts at the time Now, the newest first. The siren was on before the scene started.</summary>
        List<WavesFront> Fronts()
        {
            int oneIn = (int)Math.Round(3.2 * Siren / Sound); double gap = oneIn / Siren;     // about one front for each 3,2 m
            var all = new List<WavesFront>();
            for (int k = (int)Math.Floor(Now / gap); (Now - k * gap) * Sound / Metres < 13; k--) all.Add(new WavesFront { From = new V3(X(k * gap), 0.09, 0), Radius = (Now - k * gap) * Sound / Metres });
            return all;
        }

        protected override void Pose(double dt)
        {
            blink += dt; WavesShapes.Drive(ambulance, X(Now), 0, Metres, blink);
            var fronts = Fronts(); rings.Draw(fronts, 13);
            ear.Text = which.Closed ? "Hears " + Num(Heard) + " Hz" : "Hears ? Hz";
            // The distance that the ambulance covers, for the proof of its speed.
            track.Visible = distance.Visible = begin != null && Now > begin + 0.02;
            if (track.Visible)
            {
                double a = X(begin.Value), b = X(Now); WavesShapes.Span(track, new V3(a, 0.35, -1.2), new V3(b, 0.35, -1.2), 0.2, 0.07);
                distance.At = new V3((a + b) / 2, 0.75, -1.3); distance.Text = $"{Num(Speed * (Now - begin.Value), 1)} m in {Num(Now - begin.Value)} s";
            }
            frontGap.Visible = behindGap.Visible = front.Visible = behind.Visible = gaps;
            if (gaps)
            {
                // Two neighbouring fronts, on the line that the siren moves along.
                double Edge(int i, int way) => fronts[i].From.X + way * fronts[i].Radius;
                WavesShapes.Span(frontGap, new V3(Edge(1, 1), 0.3, 0), new V3(Edge(2, 1), 0.3, 0), 0.22, 0.09);
                WavesShapes.Span(behindGap, new V3(Edge(2, -1), 0.3, 0), new V3(Edge(1, -1), 0.3, 0), 0.22, 0.09);
                front.At = new V3((Edge(1, 1) + Edge(2, 1)) / 2, 0.8, 0); behind.At = new V3((Edge(1, -1) + Edge(2, -1)) / 2, 0.8, 0);
            }
        }

        public override Graph Graph()
        {
            if (!sketch.Closed) return null;
            var line = new Series { Line = true }; line.Points.AddRange(new[] { (0, near), (Pass, near), (Pass, away), (Length, away) });
            var now = new Series { Colour = "DC2626" }; now.Points.Add((Now, Heard));
            return new Graph { Title = "Recorded frequency against time", X = "Time (s)", Y = "Frequency (Hz)", MinX = 0, MaxX = Length, MinY = Math.Floor(away / 50) * 50 - 50, MaxY = Math.Ceiling(near / 50) * 50 + 50, Series = { line, now } };
        }

        Action Plain(Action a) => () => { begin = null; gaps = false; a(); };

        void Ask()
        {
            string n = Num(near), a = Num(away);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "State the Doppler effect", Marks = 2, Ask = "State the Doppler effect.",
                Options = new[]
                {
                    "The change in the frequency of the sound detected by a listener, because the source and the listener have different velocities relative to the medium",
                    "The change in the loudness of the sound detected by a listener, because the source comes closer or moves away",
                    "The change in the speed of sound, because the source and the listener have different velocities relative to the medium",
                    "The change in the frequency that a source sends out when it moves"
                },
                Why = "The detected frequency changes. The source and the listener must have different velocities.",
                Slips =
                {
                    new Slip { Option = 1, Code = "loudness", Help = "The siren also gets louder, but that is not the Doppler effect. Think of the pitch." },
                    new Slip { Option = 2, Code = "speed-of-sound-changes", Help = "The speed of sound depends on the air, not on the ambulance." },
                    new Slip { Option = 3, Code = "source-frequency-changes", Help = "The siren itself keeps the same frequency. Who detects a different one?" }
                },
                Show = Plain(Run(() => 0, () => Length, "The siren makes the same sound all the time. Think of what Thandi hears."))
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Why the frequency is higher", Marks = 3, Ask = "While the ambulance comes closer, Thandi hears a higher frequency than the siren sends out. Explain why.",
                Options = new[]
                {
                    "The siren follows its own waves, so the wave fronts in front of it are closer together. More waves reach her each second.",
                    "The siren pushes the waves forward, so the sound travels faster towards her. More waves reach her each second.",
                    "The siren comes closer, so the sound gets louder, and a louder sound has a higher frequency.",
                    "The siren follows its own waves, so the wave fronts in front of it are further apart. Longer waves have a higher frequency."
                },
                Why = "The speed of sound stays the same. With v = f λ, a shorter wavelength means a higher frequency.",
                Slips =
                {
                    new Slip { Option = 1, Code = "speed-of-sound-changes", Help = "All the wave fronts spread at the same speed. Look at the gaps between them." },
                    new Slip { Option = 2, Code = "loudness", Help = "Loudness has to do with amplitude, not with frequency." },
                    new Slip { Option = 3, Code = "longer-is-higher", Help = "Use v = f λ. The speed stays the same." }
                },
                Show = Plain(Freeze(() => Pass - 0.12, "The clock has stopped. Each circle is a wave front. Compare the gaps on the two sides of the ambulance.")),
                Prove = () => { Freeze(() => Pass - 0.12, "The two bars show the gap between neighbouring wave fronts. In front, the wavelength is shorter.")(); begin = null; gaps = true; }
            });
            Questions.Add(which = new Question
            {
                Number = "1.3", Concept = "Reading while it comes closer", Marks = 1, Ask = "Which frequency does the app record while the ambulance comes closer?",
                Options = new[] { n + " Hz", a + " Hz" },
                Why = "The detected frequency is higher when the source comes closer.",
                Slips = { new Slip { Option = 1, Code = "towards-is-lower", Help = "Waves that are closer together reach her more often." } },
                Show = Plain(Run(() => 0, () => Pass, "The ambulance comes closer. Are the wave fronts that reach Thandi close together or far apart?"))
            });
            Questions.Add(speed = new Question
            {
                Number = "1.4", Concept = "Speed of the ambulance", Marks = 6, Unit = "m·s⁻¹", Ask = "Calculate the speed of the ambulance.",
                Answer = () => Speed,
                Slips =
                {
                    new Slip { Code = "second-reading-is-source", Value = () => Sound * (near - away) / near, Help = $"The siren does not send out {a} Hz. That is also a changed frequency. Write one equation for each reading." },
                    new Slip { Code = "first-reading-is-source", Value = () => Sound * (near - away) / away, Help = $"The siren does not send out {n} Hz. That is also a changed frequency. Write one equation for each reading." }
                },
                Working = () => new[]
                {
                    "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>, with v<sub>L</sub> = 0", $"Closer: {n} = 340 / (340 − v<sub>s</sub>) × f<sub>s</sub>", $"Away: {a} = 340 / (340 + v<sub>s</sub>) × f<sub>s</sub>",
                    $"f<sub>s</sub> is the same in both: {n}(340 − v<sub>s</sub>) = {a}(340 + v<sub>s</sub>)", $"v<sub>s</sub> = {Num(Speed)} m·s⁻¹"
                },
                Show = Plain(Run(() => 0, () => Length, "The same siren gives both readings. The formula needs a minus sign for one part and a plus sign for the other. Which part is which?")),
                Prove = () => { gaps = false; begin = 0.2; Run(() => 0.2, () => 0.7, "The orange bar measures how far the ambulance moves. Divide the distance by the time.")(); }
            });
            Questions.Add(siren = new Question
            {
                Number = "1.5", Concept = "Frequency of the siren", Marks = 3, Unit = "Hz", Within = 0.01, Ask = "Calculate the frequency of the sound that the siren sends out.",
                Answer = () => Siren,
                Slips =
                {
                    new Slip { Code = "wrong-sign", Value = () => near * (Sound + Speed) / Sound, Help = "Check the sign. The siren's own frequency must lie between the two readings." },
                    new Slip { Code = "formula-upside-down", Value = () => near * Sound / (Sound - Speed), Help = "The app's reading is f<sub>L</sub>. Solve for f<sub>s</sub>." }
                },
                Working = () => new[] { "f<sub>L</sub> = v / (v − v<sub>s</sub>) × f<sub>s</sub>", $"{n} = 340 / (340 − {Num(Speed)}) × f<sub>s</sub>", $"f<sub>s</sub> = {Num(Siren)} Hz" }
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.6", Concept = "Frequency–time graph", Marks = 3, Ask = "Sketch a graph of the recorded frequency against time on paper, from before the ambulance passes until after it has passed. Then choose every statement that is true of your graph.",
                Options = new[]
                {
                    "The first part is a horizontal line", "The second part is a horizontal line that is lower than the first part", "The frequency drops when the ambulance passes Thandi",
                    "The line rises while the ambulance comes closer", "The line falls slowly to zero while the ambulance drives away"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "The velocity is constant, so the detected frequency is constant in each part. Only the direction of the motion changes the value.",
                Slips =
                {
                    new Slip { Option = 3, Code = "frequency-rises-with-distance", Help = "The sound gets louder as the ambulance comes closer. Does the gap between the wave fronts also change?" },
                    new Slip { Option = 4, Code = "frequency-fades", Help = "The sound gets softer. Does the gap between the wave fronts behind the ambulance change?" }
                },
                Show = Plain(Run(() => 0, () => Length, "Look only at the gaps between the wave fronts that reach Thandi. When do they change?")),
                Prove = Plain(Run(() => 0, () => Length, "Open the Scene tab. The red dot moves along the graph with the ambulance."))
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A faster ambulance", Marks = 3, Ask = "The next day the same ambulance passes at a higher constant speed. Choose every statement that is true.",
                Options = new[]
                {
                    "The speed of the sound in air stays the same", "The frequency that the siren sends out stays the same", "The recorded frequency is even higher while the ambulance comes closer",
                    "The recorded frequency is higher than before when the ambulance has passed", "The sound travels faster while the ambulance comes closer"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "The air decides the speed of sound, and the siren decides f<sub>s</sub>. A faster source changes only the detected frequency: higher in front and lower behind.",
                Slips =
                {
                    new Slip { Option = 3, Code = "faster-is-always-higher", Help = "Behind a faster ambulance, are the wave fronts closer together or further apart?" },
                    new Slip { Option = 4, Code = "speed-of-sound-changes", Help = "After a wave front has left the siren, the siren can't push it." }
                },
                Show = Plain(Freeze(() => Pass + 0.1, "Think of the ambulance moving further between two wave fronts. What happens to the gap in front, and to the gap behind?"))
            });
        }
    }
}
