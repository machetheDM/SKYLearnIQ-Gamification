using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// An ambulance passes a listener, or a listener in a car passes a parked ambulance. Physics is in metres and in the
    /// scene's own slow clock; one unit in the scene is 2 m.
    /// </summary>
    public class DopplerAmbulance : Experiment
    {
        const double Sound = 340, Slow = 15, Metres = 2, Run = 11;  // m·s⁻¹, times slower, metres per unit, metres before and after
        const int OneIn = 7;                                        // one crest in this many is drawn

        class Crest { public double X, Z, Born; }
        struct Past { public double T, X, Speed, Pitch; }

        readonly List<Crest> crests = new List<Crest>();
        readonly List<Past> past = new List<Past>();                // where the siren has been
        readonly List<(double, double)> heardLine = new List<(double, double)>();
        double now, x, phase, blink, drove, heard, nextPoint;
        int hearing;                                                // the entry in past that is being heard now
        bool driving, passed, frozen;

        Prop ambulance, car, person;
        LabSlider speed, pitch;
        LabChoice mover;
        Sign ear;
        readonly List<(Shape ring, Shape arch, Shape dome, double[] built)> shells = new List<(Shape, Shape, Shape, double[])>();

        public override string Id => "doppler-ambulance";
        public override string Title => "An ambulance drives past";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See and calculate how the frequency you hear changes when a siren or a listener moves.";
        public override string[] Method => new[]
        {
            "Look at the sound waves around the parked ambulance. They are the same on every side.",
            "Choose a speed and press Drive past. Compare the waves in front of the ambulance with the waves behind it.",
            "Watch the frequency that the listener hears before and after the ambulance passes.",
            "Choose Listener, so that a car drives past a parked ambulance. Look at the waves again."
        };
        public override string Model => $"The clock runs {Num(Slow)} times slower than real time and only one wave crest in {OneIn} is drawn. A real siren goes up and down; this one keeps one note. The air is still and sound travels at 340 m·s⁻¹. The siren and the listener pass side by side, not head on, so the change is quick but not sudden, and the shift is a little smaller than the formula gives.";
        public override string[] DataSheet => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", "v = f λ", "Speed of sound in air here: 340 m·s⁻¹" };

        bool SourceMoves => mover.Index == 0;
        double V => driving || passed ? speed.Value : 0;
        double SourceX => SourceMoves ? x : 0;
        double SourceZ => SourceMoves ? 0 : 3.6;
        double ListenerX => SourceMoves ? 0 : x;
        double ListenerZ => SourceMoves ? 2.7 : 0;

        protected override void Build()
        {
            Scene.Room = "Street";
            Scene.Look(0, 1.6, 0.6, 20, 5, 14);
            ambulance = Scene.Add("Ambulance"); ambulance.Scale = 1 / Metres; ambulance.Tap = "drive";
            car = Scene.Add("FamilyCar"); car.Scale = 1 / Metres; car.Tap = "drive";
            person = Scene.Add("Listener", 0, 0.075, ListenerSpot); person.Scale = 1.15 / Metres; person.Tap = "who";
            ear = Scene.Label("", 0, 1.45, ListenerSpot, 0.3);
            for (int i = 0; i < 16; i++)
            {
                var s = (Scene.Shape("1D4ED8", 1, true), Scene.Shape("1D4ED8", 1, true), Scene.Shape("3B82F6", 0.05, true), new double[1]);
                s.Item3.Spin(Enumerable.Range(0, 9).Select(k => (Math.Cos(k * Math.PI / 16), Math.Sin(k * Math.PI / 16))).ToList(), 36);
                shells.Add(s);
            }

            Button("drive", "", Drive, true).Text = () => passed ? "Drive past again" : "Drive past";
            Controls[0].Enabled = () => !driving;
            speed = Slider("speed", "Speed", 10, 40, 5, 30, "m·s⁻¹");
            pitch = Slider("pitch", "Siren frequency", 400, 1200, 50, 700, "Hz");
            mover = Choice("who", "Who moves?", new[] { "Ambulance", "Listener" }, Park);
            Button("freeze", "", () => { frozen = !frozen; if (frozen) Message = "The clock has stopped. Compare the gaps between the waves on each side."; }).Text = () => frozen ? "Start the clock" : "Stop the clock";
            Controls[4].Enabled = () => !passed;
            Read("Siren sends out", () => Num(pitch.Value, 0) + " Hz");
            Read("Listener hears", () => Num(heard, 0) + " Hz");
            Read("Wavelength in front", () => Num((Sound - (SourceMoves ? V : 0)) / pitch.Value * 100, 1) + " cm");
            Read("Wavelength behind", () => Num((Sound + (SourceMoves ? V : 0)) / pitch.Value * 100, 1) + " cm");
            Park();
            Message = "The ambulance is parked with its siren on. The waves spread equally in all directions.";
            Ask(); WavesLab.Mix(Questions, Seed);
        }
        const double ListenerSpot = 1.35;

        /// <summary>Back to the start, with the siren already on for a while.</summary>
        void Park()
        {
            driving = passed = frozen = false; x = -Run; drove = 0; nextPoint = 0;
            heardLine.Clear(); crests.Clear(); past.Clear(); phase = 0; hearing = 0;
            now = -0.12; past.Add(new Past { T = -9, X = SourceX, Pitch = pitch.Value });
            while (now < 0) Sing(0.002);
            Message = SourceMoves ? "The ambulance is parked with its siren on. Press Drive past." : "The ambulance is parked and the listener is in the car. Press Drive past.";
        }

        void Drive()
        {
            if (passed) Park();
            driving = true; frozen = false;
            Message = SourceMoves ? "The ambulance comes closer. Compare the gaps between the waves in front of it and behind it." : "The car comes closer. Look at the gaps between the waves on each side of the ambulance.";
        }

        /// <summary>Moves the sound on by dt real seconds: the siren sends out crests and the listener receives them.</summary>
        void Sing(double dt)
        {
            now += dt;
            phase += dt * pitch.Value / OneIn;
            while (phase >= 1) { phase--; double ago = phase * OneIn / pitch.Value; crests.Add(new Crest { X = SourceX - (SourceMoves && driving ? speed.Value * ago : 0), Z = SourceZ, Born = now - ago }); }
            past.Add(new Past { T = now, X = SourceX, Speed = SourceMoves && driving ? speed.Value : 0, Pitch = pitch.Value });
            crests.RemoveAll(c => (now - c.Born) * Sound > 27);
            if (past.Count > 4000) { int cut = Math.Min(hearing, 2000); past.RemoveRange(0, cut); hearing -= cut; }
            // The sound heard now left the siren a little earlier.
            while (hearing + 1 < past.Count && past[hearing + 1].T + Away(past[hearing + 1].X) / Sound <= now) hearing++;
            var p = past[hearing];
            double towards = (ListenerX - p.X) / Away(p.X);
            double listener = !SourceMoves && driving ? speed.Value : 0;
            heard = p.Pitch * (Sound - listener * towards) / (Sound - p.Speed * towards);
        }
        double Away(double sourceX) => Math.Sqrt((ListenerX - sourceX) * (ListenerX - sourceX) + (ListenerZ - SourceZ) * (ListenerZ - SourceZ));

        protected override void Tick(double dt)
        {
            if (!frozen && !passed)
                for (double left = dt / Slow; left > 1e-12; left -= 0.0005)
                {
                    double t = Math.Min(left, 0.0005), before = x;
                    if (driving)
                    {
                        x += speed.Value * t; drove += t;
                        if (before < 0 && x >= 0) Message = SourceMoves ? "The ambulance passes. Watch the frequency above the listener." : "The car passes the siren. Watch the frequency that the driver hears.";
                    }
                    Sing(t);
                    if (driving && drove >= nextPoint) { nextPoint += 0.01; heardLine.Add((drove, heard)); }
                    if (x >= Run) { driving = false; passed = true; Message = $"{(SourceMoves ? "The ambulance" : "The car")} has passed. Before, the listener heard {Num(heardLine.Max(p => p.Item2), 0)} Hz. Now it is {Num(heard, 0)} Hz."; break; }
                }

            var moving = SourceMoves ? ambulance : car;
            ambulance.At = SourceMoves ? new V3(x / Metres, 0, 0) : new V3(0, 0.075, SourceZ / Metres);
            car.Visible = !SourceMoves; person.Visible = SourceMoves;
            car.At = new V3(x / Metres, 0, 0);
            foreach (var w in new[] { "Wheel1", "Wheel2", "Wheel3", "Wheel4" }) moving[w].Turn = new V3(0, 0, -(x + Run) / 0.36 * 180 / Math.PI % 360);
            blink += frozen ? 0 : dt;
            bool left1 = blink % 0.7 < 0.35;
            foreach (var (n, on) in new[] { ("LampA", left1), ("LampB", !left1) }) { ambulance[n].Colour = on ? "FF2A1F" : "7F1D1D"; ambulance[n].Glow = on ? 1 : 0.1; }
            ear.Text = "Hears " + Num(heard, 0) + " Hz";
            ear.At = SourceMoves ? new V3(0, 1.42, ListenerSpot) : new V3(x / Metres, 1.25, 0);
            Draw();
        }

        /// <summary>Each crest is a half ball of sound, with a ring on the road and an arch above it.</summary>
        void Draw()
        {
            for (int i = 0; i < shells.Count; i++)
            {
                var (ring, arch, dome, built) = shells[i];
                double r = 0; Crest c = null;
                if (i < crests.Count) { c = crests[crests.Count - 1 - i]; r = (now - c.Born) * Sound / Metres; }
                ring.Visible = arch.Visible = dome.Visible = r > 0.15;
                if (r <= 0.15) continue;
                if (built[0] == 0 || r / built[0] > 1.35 || r / built[0] < 0.74)
                {
                    // Keep the line about 6 cm thick whatever the size of the ring.
                    built[0] = r; double w = 0.055 / r;
                    ring.Ring(1 - w, 1, 48);
                    var flat = new List<V3>(); var tri = new List<int>();
                    for (int k = 0; k <= 28; k++)
                    {
                        double a = k * Math.PI / 28; flat.Add(new V3(Math.Cos(a) * (1 - w), Math.Sin(a) * (1 - w), 0)); flat.Add(new V3(Math.Cos(a), Math.Sin(a), 0));
                        if (k > 0) { int n = k * 2; tri.AddRange(new[] { n - 2, n, n - 1, n - 1, n, n + 1 }); }
                    }
                    arch.Set(flat, tri);
                }
                double fade = Math.Round(Math.Max(0, Math.Min(1, 1.15 - r / 13)) * 20) / 20;
                ring.At = arch.At = dome.At = new V3(c.X / Metres, 0.09, c.Z / Metres);
                ring.Scale = arch.Scale = dome.Scale = new V3(r, r, r);
                ring.Alpha = fade * 0.85; arch.Alpha = fade * 0.6; dome.Alpha = 0.02 + 0.05 * fade;
            }
        }

        public override Graph Graph() => heardLine.Count < 2 ? null : new Graph
        {
            Title = "Frequency heard as time passes", X = "Time (s)", Y = "Frequency heard (Hz)", FromZero = false,
            MinX = 0, MaxX = Math.Max(2 * Run / speed.Value, heardLine[heardLine.Count - 1].Item1), MinY = Math.Floor(Math.Min(pitch.Value * 0.86, heardLine.Min(p => p.Item2)) / 50) * 50, MaxY = Math.Ceiling(Math.Max(pitch.Value * 1.14, heardLine.Max(p => p.Item2)) / 50) * 50,
            Series = { new Series { Points = heardLine.ToList(), Line = true } }
        };

        void Ask()
        {
            double vs = new[] { 22, 24, 28, 32 }[Random.Next(4)], fs = new[] { 620, 680, 840, 960 }[Random.Next(4)];
            double right = Sound / (Sound - vs) * fs;
            Questions.Add(new Question
            {
                Concept = "The Doppler effect", Marks = 2, Ask = "Why does the listener hear a higher frequency while the ambulance comes closer?",
                Options = new[] { "The crests in front of the ambulance are closer together, so more of them reach the listener each second", "The sound travels faster because the ambulance pushes it forward", "The sound gets louder as the ambulance comes closer, and louder means higher" }, Right = 0,
                Why = "The siren moves after its own waves. This shortens the wavelength in front. The speed of sound in the air stays the same, so f = v / λ gives a higher frequency.",
                Slips = { new Slip { Option = 1, Code = "sound-faster", Help = "The speed of sound depends on the air, not on the speed of the ambulance." }, new Slip { Option = 2, Code = "loudness-is-pitch", Help = "Loudness and pitch are different. Look at the gaps between the waves." } }
            });
            Questions.Add(new Question
            {
                Concept = "Calculate the frequency heard", Marks = 4, Unit = "Hz", Within = 0.004,
                Ask = $"An ambulance drives at {Num(vs)} m·s⁻¹ towards a person who stands still. Its siren sends out {Num(fs)} Hz. Calculate the frequency that the person hears. Use 340 m·s⁻¹ for the speed of sound.",
                Answer = () => right,
                Slips =
                {
                    new Slip { Code = "sign", Value = () => Sound / (Sound + vs) * fs, Help = "Your answer is lower than the siren. Should it be lower when the ambulance comes closer? Check the sign." },
                    new Slip { Code = "source-as-listener", Value = () => (Sound + vs) / Sound * fs, Help = "The source moves here, not the listener. Its speed belongs below the line." }
                },
                Working = () => new[] { "f<sub>L</sub> = (v ± v<sub>L</sub>) / (v ± v<sub>s</sub>) × f<sub>s</sub>", $"= (340 + 0) / (340 − {Num(vs)}) × {Num(fs)}", $"= {Num(right, 1)} Hz" }
            });
            Questions.Add(new Question
            {
                Concept = "After the ambulance has passed", Marks = 2, Ask = "The ambulance has passed and now drives away along a straight road at a constant speed. Which sentence describes the frequency that the listener hears?",
                Options = new[] { "It stays the same, and it is lower than the frequency of the siren", "It keeps getting lower as the ambulance gets further away", "It is the same as the frequency of the siren" }, Right = 0,
                Why = "The frequency depends on the speed, not on the distance. The sound gets softer with distance, but its frequency stays constant.",
                Slips = { new Slip { Option = 1, Code = "distance-changes-pitch", Help = "Look at the formula. Is there a distance in it?" }, new Slip { Option = 2, Code = "no-shift-away", Help = "Look at the gaps between the waves behind the ambulance." } }
            });
            Questions.Add(new Question
            {
                Concept = "A moving listener", Marks = 2, Ask = "Now the ambulance is parked and the listener drives towards it. Why does the listener hear a higher frequency?",
                Options = new[] { "The listener meets more crests each second, although the wavelength stays the same", "The wavelength gets shorter in front of the ambulance", "The siren sends out more waves each second" }, Right = 0,
                Why = "Waves from a parked siren are evenly spaced. A listener who moves towards them crosses more crests each second.",
                Slips = { new Slip { Option = 1, Code = "wavelength-moving-listener", Help = "Choose Listener and look at the waves around the parked ambulance. Are they squashed?" }, new Slip { Option = 2, Code = "source-changes", Help = "The siren itself never changes. Only the listener moves." } }
            });
        }
    }
}
