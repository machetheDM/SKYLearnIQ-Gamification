using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A learner in a car drives towards a town siren at different speeds and records the frequency. 1 unit is 2 m.</summary>
    public class DriveTowardsSiren : ExamProblem
    {
        const double Metres = 2, Length = 0.6, SirenX = 4.4;    // metres in a unit, s, units
        const int Slow = 10, Fast = 20, Third = 30;             // m·s⁻¹
        double at10, at20;                                      // Hz, the readings, to one decimal
        double Source => 2 * at10 - at20;                       // Hz, where the line meets the vertical axis
        double Sound => Source * Slow / (at10 - Source);        // m·s⁻¹
        double NewSiren => at10 * Sound / (Sound + Third);      // Hz

        Prop car, pole; WavesRings rings; Sign app;
        LabChoice speed, way;
        Question source, sound, away;
        double blink;

        public override string Id => "exam-drive-towards-siren";
        public override string Title => "Driving towards a siren at different speeds";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override string Aim => "A listener moves and the source stands still. Use a graph to find the frequency of the siren and the speed of sound.";
        public override string[] Problem => new[]
        {
            "Sipho investigates how the speed of a listener affects the frequency that the listener detects. A town siren stands next to a straight road and sends out sound with a constant frequency.",
            $"Sipho sits in a car that moves towards the siren at a constant velocity. An app records the frequency of the sound. At {Slow} m·s⁻¹ the app records {WavesShapes.Fix(at10, 1)} Hz. At {Fast} m·s⁻¹ it records {WavesShapes.Fix(at20, 1)} Hz.",
            "The graph of recorded frequency against the speed of the car is a straight line. The Scene tab shows the part between these two readings.",
            "Ignore the effects of wind."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 6.1", "NSC November 2025 P1, question 6", "NSC November 2022 P1, question 6", "NSC May/June 2021 P1, question 6" };
        public override string Model => "The clock runs about 15 times slower than real time, and only some of the wave fronts are drawn. The siren stands beside the road, but the scene works out the sound as if the car drives straight towards it.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", "v = f λ" };

        double Speed => 10 * speed.Index;
        bool Away => way.Index == 1;
        double At(double v) => Source * (Sound + v) / Sound;    // a negative speed is away from the siren
        double Heard => At(Away ? -Speed : Speed);
        /// <summary>The app hides the readings that a question still asks for.</summary>
        bool Known => Speed == 0 ? source.Closed : !Away && Speed < Third || sound.Closed && (!Away || away.Closed);

        protected override void Build()
        {
            double v = 334 + 3 * Random.Next(0, 5), f = 600 + 20 * Random.Next(0, 16);
            at10 = Math.Round(f * (v + Slow) / v, 1); at20 = Math.Round(f * (v + Fast) / v, 1);
            Scene.Room = "Street"; Scene.Look(-1.3, 1.6, 0.6, 20.5, 3, 14);
            pole = Scene.Add("WavesSirenPole", SirenX, 0.05, 1.5);
            car = Scene.Add("FamilyCar"); car.Scale = 1 / Metres; car.Tap = "play";
            rings = new WavesRings(Scene, 15);
            app = Scene.Label("", 0, 0, 0, 0.3); Scene.Label("Siren", SirenX, 2.75, 1.5, 0.28);
            Ask();
            Timeline(Length, 1 / 15.0);
            speed = Choice("speed", "Speed of the car", new[] { "0 m·s⁻¹", "10 m·s⁻¹", "20 m·s⁻¹", "30 m·s⁻¹" }, Restart); speed.Index = 1;
            way = Choice("way", "The car drives", new[] { "Towards the siren", "Away from the siren" }, Restart);
            Read("App in the car", () => Known ? WavesShapes.Fix(Heard, 1) + " Hz" : "?");
            ReadAfter(sound, "Waves sent out", () => Num(Math.Floor(Source * Now)));
            ReadAfter(sound, "Waves that reached the car", () => Known ? Num(Math.Floor(Heard * Now)) : "?");
            Message = "Press Play. The wave fronts spread from the siren and the car drives into them.";
        }

        void Restart() => Freeze(() => 0, Speed == 0 ? "The car stands still. Press Play." : $"The car drives {(Away ? "away from" : "towards")} the siren at {Num(Speed)} m·s⁻¹. Press Play.")();
        Action Set(int fast, int direction, Action then) => () => { speed.Index = fast; way.Index = direction; then(); };

        protected override void Pose(double dt)
        {
            blink += dt;
            double x = Away ? 2.6 - Speed * Now / Metres : -7 + Speed * Now / Metres;
            WavesShapes.Drive(car, x, Away ? -1.7 : 0, Metres, blink, Away);
            pole["Light"].Glow = blink % 0.8 < 0.4 ? 1 : 0.15;
            double v = Sound; int oneIn = (int)Math.Round(3.2 * Source / v); double gap = oneIn / Source;
            var fronts = new List<WavesFront>();
            for (int k = (int)Math.Floor(Now / gap); (Now - k * gap) * v / Metres < 17; k--) fronts.Add(new WavesFront { From = new V3(SirenX, 0.09, 1.5), Radius = (Now - k * gap) * v / Metres });
            rings.Draw(fronts, 17);
            app.Text = Known ? "App: " + WavesShapes.Fix(Heard, 1) + " Hz" : "App: ? Hz";
            app.At = new V3(x, 1.35, Away ? -1.7 : 0);
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = away.Closed ? "Recorded frequency against speed" : "Recorded frequency against speed, towards the siren", X = "Speed of the car (m·s⁻¹)", Y = "Recorded frequency (Hz)", MinX = 0, MaxX = 30, MinY = Math.Floor(At(-32) / 20) * 20, MaxY = Math.Ceiling(At(32) / 20) * 20 };
            var line = new Series { Line = true, Name = away.Closed ? "Towards the siren" : "" };
            double a = source.Closed ? 0 : Slow, b = sound.Closed ? Third : Fast;
            line.Points.Add((a, At(a))); line.Points.Add((b, At(b))); g.Series.Add(line);
            g.Series.Add(new Series { Points = { (Slow, at10), (Fast, at20) } });
            if (away.Closed) g.Series.Add(new Series { Line = true, Colour = "EA580C", Name = "Away from the siren", Points = { (0, Source), (Third, At(-Third)) } });
            return g;
        }

        void Ask()
        {
            string f1 = WavesShapes.Fix(at10, 1), f2 = WavesShapes.Fix(at20, 1);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Independent variable", Marks = 1, Ask = "Write down the independent variable of this investigation.",
                Options = new[] { "The speed of the car", "The frequency that the app records", "The frequency of the siren", "The speed of sound in air" },
                Why = "Sipho chooses the speed of the car. The recorded frequency depends on it.",
                Slips = { new Slip { Option = 1, Code = "dependent-for-independent", Help = "That is what Sipho measures. Which quantity does Sipho change?" } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Controlled variables", Marks = 2, Ask = "Choose every quantity that must stay the same in this investigation.",
                Options = new[] { "The frequency that the siren sends out", "The speed of sound in air", "The speed of the car", "The frequency that the app records" },
                Rights = new[] { 0, 1 },
                Why = "If the siren or the air also changed, Sipho could not tell what caused the change in the recorded frequency.",
                Slips = { new Slip { Option = 2, Code = "independent-as-controlled", Help = "Sipho changes the speed of the car on purpose." }, new Slip { Option = 3, Code = "dependent-as-controlled", Help = "The recorded frequency is the result of the investigation." } }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Why a moving listener hears a higher frequency", Marks = 2, Ask = "The siren stands still, so the wave fronts are equally far apart on all sides. Why does the app still record a higher frequency than the siren sends out?",
                Options = new[]
                {
                    "The car drives into the waves, so more wave fronts reach it each second", "The car pushes the wave fronts closer together", "The siren sends out more waves when a car comes closer", "The sound gets louder near the siren, so its frequency is higher"
                },
                Why = "The waves move towards the car and the car moves towards the waves. The car meets more wave fronts each second than a person who stands still.",
                Slips =
                {
                    new Slip { Option = 1, Code = "listener-changes-wavelength", Help = "Stop the clock and look at the gaps. Are they smaller near the car?" },
                    new Slip { Option = 2, Code = "source-frequency-changes", Help = "The siren doesn't know that there is a car. It keeps its own frequency." },
                    new Slip { Option = 3, Code = "loudness", Help = "Loudness and frequency are different quantities." }
                },
                Show = Set(2, 0, Run(() => 0, () => Length, "Look at the front of the car. Each wave front that crosses it is one more wave for the app."))
            });
            Questions.Add(source = new Question
            {
                Number = "1.4", Concept = "Frequency of the siren from the graph", Marks = 2, Unit = "Hz", Within = 0.004, Ask = "Use the graph to find the frequency of the sound that the siren sends out.",
                Answer = () => Source,
                Slips = { new Slip { Code = "used-reading", Value = () => at10, Help = "The app records this when the car moves. What does it record when the car stands still?" } },
                Working = () => new[] { "When the speed of the car is zero, there is no Doppler effect, so f<sub>L</sub> = f<sub>s</sub>.", "Draw the straight line back to the vertical axis.", $"From 20 to 10 m·s⁻¹ the frequency falls by {f2} − {f1} = {WavesShapes.Fix(at20 - at10, 1)} Hz.", $"From 10 to 0 m·s⁻¹ it falls by the same amount: {f1} − {WavesShapes.Fix(at20 - at10, 1)} = {WavesShapes.Fix(Source, 1)} Hz" },
                Show = Set(0, 0, Run(() => 0, () => Length, "The car stands still now. Where is this point on the graph? Open the Scene tab to see the graph.")),
                Prove = Set(0, 0, Run(() => 0, () => Length, "The car stands still, and the app records the frequency of the siren itself."))
            });
            Questions.Add(sound = new Question
            {
                Number = "1.5", Concept = "Speed of sound", Marks = 5, Unit = "m·s⁻¹", Ask = "Calculate the speed of sound in air on that day.",
                Answer = () => Sound, Within = 0.021,
                Slips =
                {
                    new Slip { Code = "car-as-source", Value = () => at20 * Fast / (at20 - Source), Help = "Your equation has the speed of the car below the line. The car carries the listener, not the source." },
                    new Slip { Code = "used-speed-of-light-or-data", Value = () => 300, Help = "Use a reading from the graph and the Doppler formula." }
                },
                Working = () => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>, with v<sub>s</sub> = 0", $"{f1} = (v + {Slow}) / v × {WavesShapes.Fix(Source, 1)}", $"{f1}v = {WavesShapes.Fix(Source, 1)}v + {WavesShapes.Fix(Source * Slow, 0)}", $"v = {Num(Sound)} m·s⁻¹" },
                Show = Set(1, 0, Run(() => 0, () => Length, "The source stands still and the listener moves. Which speed in the formula is zero?")),
                Prove = Set(1, 0, Run(() => 0, () => Length, $"Compare the two counters. In {Num(Length)} s the car meets more waves than the siren sends out, because it drives into them."))
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A new siren and a faster car", Marks = 5, Unit = "Hz", Within = 0.01, Ask = $"The siren is replaced by a siren with another frequency. Sipho now drives towards it at {Third} m·s⁻¹, and the app records {f1} Hz again. Calculate the frequency of the new siren. Use your answer to 1.5 for the speed of sound.",
                Answer = () => NewSiren,
                Slips =
                {
                    new Slip { Code = "wrong-sign", Value = () => at10 * (Sound + Third) / Sound, Help = $"You found a frequency above {f1} Hz. The car moves towards the siren. Which one is lower: f<sub>s</sub> or f<sub>L</sub>?" },
                    new Slip { Code = "same-siren", Value = () => Source, Help = "That is the first siren. The car is faster now, but the recorded frequency is the same." }
                },
                Working = () => new[] { "f<sub>L</sub> = (v + v<sub>L</sub>) / v × f<sub>s</sub>", $"{f1} = ({Num(Sound)} + {Third}) / {Num(Sound)} × f<sub>s</sub>", $"f<sub>s</sub> = {Num(NewSiren)} Hz" }
            });
            Questions.Add(away = new Question
            {
                Number = "1.7", Concept = "Graph for driving away", Marks = 3, Ask = "Sipho repeats the investigation with the first siren, but now the car drives away from it at each speed. Sketch both graphs on the same axes on paper. Then choose every statement that is true of the new graph.",
                Options = new[] { "It is a straight line that slopes down", "It starts at the same point on the vertical axis as the first graph", "All its other points are lower than the frequency of the siren", "It is parallel to the first graph", "It is a curve, because frequency is inversely proportional to speed" },
                Rights = new[] { 0, 1, 2 },
                Why = "f<sub>L</sub> = f<sub>s</sub> − (f<sub>s</sub> / v)v<sub>L</sub> is a straight line. At zero speed, f<sub>L</sub> = f<sub>s</sub> in both graphs.",
                Slips =
                {
                    new Slip { Option = 3, Code = "parallel-lines", Help = "What happens to the recorded frequency when the car drives away faster and faster?" },
                    new Slip { Option = 4, Code = "falling-means-inverse", Help = "A quantity that decreases is not always inversely proportional. Try f<sub>L</sub> = (v − v<sub>L</sub>) / v × f<sub>s</sub> for 10, 20 and 30 m·s⁻¹." }
                },
                Show = Set(2, 1, Run(() => 0, () => Length, "The car drives away now, and the wave fronts must catch up with it. Does it meet more waves each second, or fewer?")),
                Prove = Set(3, 1, Run(() => 0, () => Length, "Open the Scene tab. The orange line is for driving away."))
            });
        }
    }
}
