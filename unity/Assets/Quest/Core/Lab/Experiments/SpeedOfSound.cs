using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10 formal practical, sound: the speed of sound in air by an echo. A learner stands a measured distance from a tall wall,
    /// claps and times the echo with a stopwatch. The sound goes to the wall and back, so it travels 2d in the time t. A human's
    /// reaction time adds an error of about a tenth of a second, which matters less when the wall is further away and when the
    /// results of many distances are put on one graph: 2d against t is a straight line, and its gradient is the speed of sound.
    /// Echo distances, two listeners and ultrasound appear in most Grade 10 Paper 1s (see docs/physical-sciences-grade-10-plan.md).
    /// </summary>
    public class SpeedOfSound : Experiment, IGrade10
    {
        public const double Error = 0.12;         // s, the spread of a stopwatch started and stopped by a person
        double vAir, temperature, clock, timed = double.NaN; bool running;
        Prop learner; Shape wall, front; Sign gapTag, watchTag; LabSlider distance;

        public override string Id => "speed-of-sound";
        public override string Title => "Clap at a wall: how fast is sound?";
        public override string Topic => "Longitudinal waves and sound";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the speed of sound in air from the time an echo takes to come back from a wall at different distances.";
        public override string[] Method => new[]
        {
            "Measure the distance from the learner to the wall.",
            "Clap once, and start the stopwatch. Stop it when you hear the echo.",
            "Record the time. Repeat for at least five distances.",
            "The sound travels to the wall and back: 2d. Draw a graph of 2d against t. Its gradient is the speed of sound."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance to the wall"), ("Dependent", "The time for the echo"), ("Controlled", "The air: its temperature, on one day") };
        public override string[] Safety => new[] { "Work on a school field away from roads.", "Don't shout into someone's ear: loud sound can damage hearing." };
        public override string Model => "The stopwatch has a human error of about 0,1 s. A real echo is also hard to hear over wind and noise, and the air's temperature changes the speed a little.";
        public override string[] DataSheet => new[] { "v = Δx/Δt", "v = fλ", "An echo travels to the surface and back: 2d" };

        public double Speed => vAir;
        public double Distance => distance.Value;
        public double Timed => timed;

        protected override void Build()
        {
            temperature = 15 + Random.Next(0, 16); vAir = 331 + 0.6 * temperature;
            Scene.Room = "Pass"; Scene.Look(-1, 3.5, 0, 54, 0, 12);
            wall = Scene.Shape("B45309").Boxes(new[] { (new V3(14, 0, -6), new V3(15.2, 9, 6)) });
            learner = Scene.Add("Learner", -12, 0, 0, 90); learner.Scale = 1.8; learner.Tap = "clap";
            front = Scene.Shape("2563EB", 0.5).Ring(0.9, 1.1, 48); front.Turn = new V3(90, 0, 0); front.Visible = false;
            gapTag = Scene.Label("", 0, 0.6, 3, 0.9, "0F172A"); watchTag = Scene.Label("", -14, 6.2, 0, 0.9, "0F172A");
            distance = Slider("distance", "Distance to the wall", 50, 200, 25, 100, "m");
            Button("clap", "Clap and time the echo", Clap, true).Enabled = () => !running;
            Read("Stopwatch", () => double.IsNaN(timed) ? "-" : Num(timed, 2) + " s");
            Read("Distance", () => Num(Distance, 0) + " m");
            Table.Columns = new[] { new Column("d", "m", 0), new Column("2d", "m", 0), new Column("t", "s", 2) }; Table.Needed = 5; Table.MaxRows = 24;
            Message = "Set the distance to the wall, then clap and time the echo.";
            Ask();
        }

        void Clap()
        {
            if (running) return; running = true; clock = 0; timed = double.NaN;
            Message = "Clap! The sound goes to the wall and comes back.";
        }


        protected override void Tick(double dt)
        {
            double wallAt = 14, me = wallAt - 30 * Distance / 200;
            learner.At = new V3(me, 0, 0);
            gapTag.Text = $"d = {Num(Distance, 0)} m"; gapTag.At = new V3((me + wallAt) / 2, 0.6, 4);
            if (running)
            {
                clock += dt; double trip = 2.0, f = clock / trip;     // the echo plays in 2 s
                double x = f < 0.5 ? me + (wallAt - me) * f * 2 : wallAt - (wallAt - me) * (f - 0.5) * 2;
                front.Visible = true; front.At = new V3(x, 2.8, 0); front.Scale = new V3(1 + 1.5 * Math.Sin(Math.PI * f), 1 + 1.5 * Math.Sin(Math.PI * f), 1);
                if (f >= 1)
                {
                    running = false; front.Visible = false;
                    timed = Math.Max(0.05, Math.Round(2 * Distance / vAir + Wobble(Error), 2));
                    Message = $"The stopwatch reads {Num(timed, 2)} s. Record it, then try another distance.";
                }
            }
            watchTag.Text = double.IsNaN(timed) ? "" : Num(timed, 2) + " s"; watchTag.At = new V3(me, 6.2, 0);
        }

        protected override Cell[] Measure()
        {
            if (running || double.IsNaN(timed)) { Message = "Clap and time the echo first."; return null; }
            var cells = new Cell[] { Distance, 2 * Distance, timed }; timed = double.NaN;
            return cells;
        }

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            var g = new Graph { Title = "Distance there and back against time", X = "Time (s)", Y = "2d (m)", MinX = 0, MinY = 0 };
            g.Series.Add(new Series { Name = "Echoes", Colour = "2563EB", Points = Table.Rows.Select(r => (r[2].Number, r[1].Number)).ToList(), Fit = true });
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A longitudinal wave in words", Marks = 2, Ask = "Why is sound called a longitudinal wave?",
                Options = new[] { "The particles of the medium vibrate parallel to the direction in which the wave moves", "The particles of the medium vibrate perpendicular to the direction in which the wave moves", "It can travel through a vacuum", "It has crests and troughs" },
                Why = "In sound, the air particles move back and forth along the direction of the wave, making compressions and rarefactions.",
                Slips = { new Slip { Option = 1, Code = "transverse", Help = "That describes a transverse wave." }, new Slip { Option = 2, Code = "vacuum", Help = "Sound needs a medium. Which waves don't?" } }
            });
            double t1 = new[] { 0.8, 1.2, 1.5 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Distance from an echo", Marks = 4, Unit = "m",
                Ask = $"A learner shouts and hears the echo from a cliff {Num(t1, 1)} s later. The speed of sound is 340 m·s⁻¹. Calculate the distance to the cliff.",
                Answer = () => 340 * t1 / 2,
                Working = () => new[] { $"Δx = vΔt = (340)({Num(t1, 1)}) = {Num(340 * t1, 0)} m there and back", $"d = {Num(340 * t1, 0)} ÷ 2 = {Num(170 * t1, 0)} m" },
                Why = "The echo goes to the cliff and comes back, so the sound travels twice the distance to the cliff.",
                Slips = { new Slip { Value = () => 340 * t1, Code = "not-halved", Help = "That is the distance there and back." } }
            });
            double gap = new[] { 50, 60, 85 }[Random.Next(3)], tA = new[] { 0.4, 0.5, 0.6 }[Random.Next(3)], tB = tA + gap / 340;
            Questions.Add(new Question
            {
                Concept = "Two listeners", Marks = 4, Unit = "m·s⁻¹", Within = 0.02,
                Ask = $"Sam and James stand in a straight line with a siren, James {Num(gap, 0)} m further away than Sam. Sam hears the siren {Num(tA, 2)} s after it starts and James {Num(tB, 3)} s after it starts. Calculate the speed of sound.",
                Answer = () => gap / (tB - tA),
                Working = () => new[] { $"The sound takes {Num(tB, 3)} − {Num(tA, 2)} = {Num(tB - tA, 3)} s to cover the last {Num(gap, 0)} m", $"v = Δx/Δt = {Num(gap, 0)}/{Num(tB - tA, 3)} = {Num(gap / (tB - tA), 0)} m·s⁻¹" },
                Why = "Both hear the same sound. The extra time is the time it takes to cover the extra distance.",
                Slips = { new Slip { Value = () => gap / tB, Code = "one-time", Help = $"James is not {Num(gap, 0)} m from the siren. Use the difference in the times." } }
            });
            double lam = new[] { 5, 3, 2.5 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Ultrasound from a dolphin", Marks = 3, Unit = "Hz", Within = 0.02,
                Ask = $"A dolphin makes a sound with a wavelength of {Num(lam, 1)} cm in water, where sound travels at 1 500 m·s⁻¹. Calculate its frequency.",
                Answer = () => 1500 / (lam / 100),
                Working = () => new[] { $"λ = {Num(lam, 1)} cm = {Num(lam / 100, 3)} m", $"f = v/λ = 1 500/{Num(lam / 100, 3)} = {Num(1500 / (lam / 100), 0)} Hz" },
                Why = "v = fλ, with λ in metres. Above 20 000 Hz, humans can't hear it: it is ultrasound.",
                Slips = { new Slip { Value = () => 1500 / lam, Code = "cm-not-m", Help = "Change the wavelength into metres first." }, new Slip { Value = () => 340 / (lam / 100), Code = "air-speed", Help = "The dolphin is in water, not air." } }
            });
            Questions.Add(new Question
            {
                Concept = "Pitch and loudness", Marks = 2, Ask = "A musician plays the same note more loudly. What changes?",
                Options = new[] { "The amplitude of the sound wave", "The frequency of the sound wave", "The speed of the sound wave", "The wavelength of the sound wave" },
                Why = "Loudness depends on the amplitude. Pitch depends on the frequency, and the same note has the same pitch.",
                Slips = { new Slip { Option = 1, Code = "loud-is-high", Help = "A higher frequency gives a higher pitch, not a louder sound." } }
            });
        }
    }
}
