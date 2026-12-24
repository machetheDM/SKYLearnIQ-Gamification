using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Hydrogen lines in the light of a moving galaxy, and a small universe that expands. Not to scale.</summary>
    public class RedShift : Experiment
    {
        const double C = 300000;                                    // km·s⁻¹
        const double PerUnit = 2200;                                // km·s⁻¹ for each unit of distance, when 1 unit is 100 million light years
        static readonly double[] Lines = { 656.3, 486.1, 434.0, 410.2 };
        static readonly V3 Band = new V3(0, 0.55, -1.6);            // the lower left-hand edge of the spectra is at this height
        static readonly V3 Near = new V3(-3.3, 5.5, 5), Dome = new V3(3.1, 2.55, 3);
        // Where the galaxies of the second view start, compared with the middle.
        static readonly V3[] Places =
        {
            new V3(0, 0, 0), new V3(1.0, 0.5, -0.4), new V3(-1.5, -0.6, 0.5), new V3(0.6, -1.25, 0.8), new V3(-0.9, 1.3, 0.2), new V3(2.3, -0.6, 0.6),
            new V3(1.9, 1.5, 1.2), new V3(-2.6, 0.7, 1.0), new V3(-2.4, -1.4, -0.3), new V3(3.1, 0.6, -0.2), new V3(-0.5, 2.1, 1.6)
        };

        Prop rainbow, telescope, main;
        readonly List<Prop> galaxies = new List<Prop>();
        readonly List<Shape> arrows = new List<Shape>(), lab = new List<Shape>(), seen = new List<Shape>(), only1 = new List<Shape>();
        readonly List<Sign> signs1 = new List<Sign>(), signs2 = new List<Sign>();
        Shape shift, motion;
        Sign home, infrared, moving;
        LabChoice view;
        LabSlider speed;
        double wave, size = 1, shown, drawnSpeed = double.NaN;
        int at;
        bool growing;

        public override string Id => "red-shift";
        public override string Title => "Light from moving galaxies";
        public override string Topic => "Doppler effect";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See how the lines in a galaxy's light shift when it moves, and what this says about the universe.";
        public override string[] Method => new[]
        {
            "Compare the dark hydrogen lines in the laboratory with the lines in the galaxy's light.",
            "Make the galaxy move away. Watch which way its lines shift.",
            "Make it move towards us and compare.",
            "Choose Many galaxies and let space expand. Then stand in another galaxy and look again."
        };
        public override string Model => "Sizes and distances are not to scale, and the wave is drawn far too long. No large galaxy is known to come towards us at more than a few hundred km·s⁻¹, so the large blue shifts here are only imagined. For distant galaxies, light is stretched because space itself expands while the light travels; it has the same effect on the lines as moving away.";
        public override string[] DataSheet => new[] { "v = f λ", "c = 3,0 × 10⁸ m·s⁻¹ = 300 000 km·s⁻¹", "Visible light: about 380 nm (violet) to 750 nm (red)" };

        double Stretch(double v) => Math.Sqrt((1 + v / C) / (1 - v / C));
        static double X(double nm) => (nm - 600) / 500 * 7.5;

        protected override void Build()
        {
            Scene.Room = "NightSky";
            rainbow = Scene.Add("Rainbow", Band.X, Band.Y, Band.Z);
            rainbow["Black"].Visible = false;
            foreach (var p in new[] { "White", "Invisible" }) rainbow[p].Scale = new V3(1, 1.7, 1);
            telescope = Scene.Add("Telescope", Dome.X, Dome.Y, Dome.Z);
            telescope.Scale = 1.15;
            main = Scene.Add("Galaxy", Near.X, Near.Y, Near.Z); main.Scale = 1.75; main.Tap = "speed";
            for (int i = 0; i < Places.Length; i++)
            {
                var g = Scene.Add("Galaxy"); g.Scale = 0.62; g.Turn = new V3(0, 0, i * 47); galaxies.Add(g);
                arrows.Add(Scene.Shape("F87171", 1, true));
            }

            only1.Add(Bar("FFFFFF", 7.5, 0.035, Band + new V3(0, 0.85, -0.03)));
            foreach (double nm in Lines)
            {
                lab.Add(Bar("05070B", 0.05, 0.82, new V3(X(nm), Band.Y + 1.28, Band.Z - 0.025)));
                seen.Add(Bar("05070B", 0.05, 0.82, new V3(0, Band.Y + 0.42, Band.Z - 0.025)));
            }
            only1.AddRange(lab); only1.AddRange(seen);
            shift = Scene.Shape("FFFFFF", 1, true); motion = Scene.Shape("F87171", 1, true);
            only1.Add(motion);
            for (int nm = 400; nm <= 800; nm += 100) signs1.Add(Scene.Label(nm + " nm", X(nm), Band.Y - 0.17, Band.Z, 0.2));
            signs1.Add(Scene.Label("Hydrogen in the laboratory", -0.75, Band.Y + 1.92, Band.Z, 0.25));
            signs1.Add(Scene.Label("Hydrogen in the galaxy's light", -1.8, Band.Y - 0.6, Band.Z, 0.25));
            infrared = Scene.Label("Infrared (invisible)", 2.75, Band.Y + 1.92, Band.Z, 0.22); signs1.Add(infrared);
            signs1.Add(Scene.Label("UV (invisible)", -3.3, Band.Y + 1.92, Band.Z, 0.22));
            moving = Scene.Label("", Near.X, Near.Y - 1.75, Near.Z, 0.3); signs1.Add(moving);
            signs1.Add(Scene.Label("Telescope at Sutherland", Dome.X + 0.1, Dome.Y + 2.75, Dome.Z, 0.25));
            home = Scene.Label("We are here", 0, 0, 0, 0.26); signs2.Add(home);

            view = Choice("view", "Look at", new[] { "One galaxy", "Many galaxies" }, () =>
            {
                size = 1; growing = false; at = 0; Show();
                Message = view.Index == 0 ? "Move the galaxy and watch its lines." : "Eleven galaxies, with us in one of them. Let space expand.";
            });
            speed = Slider("speed", "Speed of the galaxy", -30000, 60000, 3000, 0, "", Moved);
            speed.Format = v => v == 0 ? "Not moving" : Num(Math.Abs(v)) + " km·s⁻¹ " + (v > 0 ? "away" : "towards us");
            speed.Visible = () => view.Index == 0;
            var grow = Button("grow", "", () => { if (size > 1.01) { size = 1; growing = false; Message = "Back to the start."; } else { growing = true; Message = "Space expands. The galaxies move apart, but each galaxy keeps its size."; } }, true);
            grow.Text = () => size > 1.01 ? "Start again" : "Let space expand"; grow.Visible = () => view.Index == 1; grow.Enabled = () => !growing || size >= Most;
            var stand = Button("stand", "Stand in another galaxy", () => { at = new[] { 0, 5, 7 }[(Array.IndexOf(new[] { 0, 5, 7 }, at) + 1) % 3]; Message = at == 0 ? "You are back in our galaxy." : "You are in another galaxy now. From here, all the others move away too, so no galaxy is the centre."; });
            stand.Visible = () => view.Index == 1;
            Message = "The galaxy is not moving, so its lines are in the same places as in the laboratory. Make it move away.";
            Show(); Ask();
        }

        Shape Bar(string colour, double w, double h, V3 where) { var s = Scene.Shape(colour, 1, true).Panel(w, h); s.At = where; return s; }

        void Show()
        {
            bool one = view.Index == 0;
            if (one) Scene.Look(0, 3.1, 0, 13.9, 0, 7); else Scene.Look(0, Space.Y, 0, 15.6, 0, 3);
            rainbow.Visible = telescope.Visible = main.Visible = one;
            foreach (var g in galaxies) g.Visible = !one;
            foreach (var s in only1) s.Visible = one;
            foreach (var s in arrows) s.Visible = !one;
            foreach (var s in signs1) s.Visible = one;
            foreach (var s in signs2) s.Visible = !one;
            Readings.Clear();
            if (one)
            {
                Read("Red hydrogen line in the laboratory", () => "656 nm");
                Read("The same line in the galaxy's light", () => { double nm = Lines[0] * Stretch(speed.Value); return Num(nm, 0) + " nm, " + VisibleLight.Name(nm); });
            }
            else
            {
                Read("Nearest galaxy moves away at", () => Num(Math.Round(Far(false) * PerUnit / 100) * 100) + " km·s⁻¹");
                Read("Furthest galaxy moves away at", () => Num(Math.Round(Far(true) * PerUnit / 100) * 100) + " km·s⁻¹");
            }
        }
        double Far(bool most) { var d = Places.Select(p => (p - Places[at]).Length).Where(v => v > 0.01); return most ? d.Max() : d.Min(); }

        void Moved()
        {
            double v = speed.Value;
            Message = v == 0 ? "Not moving, so there is no shift."
                : v < 0 ? "Blue shift: every line moves towards the violet end. The galaxy comes towards us."
                : v < 9000 ? "Red shift: every line moves towards the red end. The Coma galaxies move away at about 7 000 km·s⁻¹."
                : v < 45000 ? "Red shift: every line moves towards the red end. A higher speed gives a larger shift."
                : "A very large red shift. The red hydrogen line is now infrared, so an eye can't see it, but a detector can.";
        }

        const double Most = 1.75;
        // High above the ground, so that only the sky is behind the galaxies.
        static readonly V3 Space = new V3(0, 60, 2);

        protected override void Tick(double dt)
        {
            Scene.Dots.Clear();
            if (view.Index == 0) OneGalaxy(dt); else { shift.Visible = false; ManyGalaxies(dt); }
        }

        void OneGalaxy(double dt)
        {
            shown = Ease(shown, speed.Value, 6, dt); if (Math.Abs(shown - speed.Value) < 20) shown = speed.Value;
            double k = Stretch(shown);
            if (shown != drawnSpeed)
            {
                drawnSpeed = shown;
                for (int i = 0; i < Lines.Length; i++)
                {
                    double nm = Lines[i] * k;
                    seen[i].At = new V3(X(nm), Band.Y + 0.42, Band.Z - 0.025);
                    seen[i].Colour = VisibleLight.Seen(nm) ? "05070B" : "E5E7EB";
                }
                double a = X(Lines[0]), b = X(Lines[0] * k);
                shift.Visible = Math.Abs(b - a) > 0.12;
                if (shift.Visible) shift.Arrow(new V3(a, Band.Y + 0.85, Band.Z - 0.08), new V3(b, Band.Y + 0.85, Band.Z - 0.08), 0.035);
                double len = Math.Abs(shown) / 60000 * 2.2;
                motion.Visible = len > 0.05;
                if (motion.Visible)
                {
                    var away = new V3(-0.9, 0.42, 0).Unit; motion.Colour = "FDE047";
                    var from = Near + new V3(0, 0.12, -1.6);
                    motion.Arrow(from, from + away * (shown > 0 ? len : -len), 0.055);
                }
                moving.Text = speed.Text;
            }
            // The red hydrogen light on its way to us. Its wavelength is stretched in the same proportion as the lines.
            wave += dt * 1.1;
            var start = Near + new V3(0.5, -0.35, -0.6); var end = telescope.Anchor("Opening"); var d = end - start;
            string colour = VisibleLight.Colour(Lines[0] * k); double gap = 0.62 * k;
            for (int i = 0; i <= 130; i++) { double s = i / 130.0 * d.Length; Scene.Dots.Add(new Dot { At = start + d.Unit * s + V3.Up * (0.17 * Math.Sin(2 * Math.PI * (s - wave) / gap)), Size = 0.04, Alpha = 1, Colour = colour, Bright = true }); }
        }

        void ManyGalaxies(double dt)
        {
            if (growing) { size = Math.Min(Most, size + dt * 0.09); if (size >= Most) { growing = false; Message = "Every galaxy moved away from us. The galaxies that were further away moved further in the same time, so they are faster."; } }
            var middle = Space;
            for (int i = 0; i < galaxies.Count; i++)
            {
                var d = (Places[i] - Places[at]) * size;
                // Keep the whole group in view while the learner stands in a galaxy at its edge.
                galaxies[i].At = middle + Places[at] * 0.3 + d * 0.9;
                arrows[i].Visible = i != at;
                double long1 = d.Length / size * 0.3;
                if (i != at) { if (!arrowLength.TryGetValue(i, out double was) || was != at) { arrowLength[i] = at; arrows[i].Arrow(d.Unit * 0.3, d.Unit * (0.3 + long1), 0.03); } arrows[i].At = galaxies[i].At + new V3(0, 0, -0.1); }
            }
            home.At = galaxies[at].At + V3.Up * 0.85; home.Text = at == 0 ? "We are here" : "Now you are here";
        }
        readonly Dictionary<int, double> arrowLength = new Dictionary<int, double>();

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What a red shift means", Marks = 2, Ask = "The dark lines in a galaxy's light are all nearer to the red end than the same lines in a laboratory. What does this tell us?",
                Options = new[] { "The galaxy moves away from us", "The galaxy moves towards us", "The galaxy is cooler than the laboratory", "The galaxy is made of red gas" }, Right = 0,
                Why = "When a source moves away, its light reaches us with longer wavelengths and lower frequencies. This is a red shift.",
                Slips = { new Slip { Option = 1, Code = "shift-direction", Help = "Think of an ambulance that comes closer. Do its waves get longer or shorter?" }, new Slip { Option = 2, Code = "temperature", Help = "The pattern of lines is the same. Only its position changed." }, new Slip { Option = 3, Code = "red-colour", Help = "All the lines moved by the same pattern, the blue and violet ones too." } }
            });
            Questions.Add(new Question
            {
                Concept = "What changes in the light", Marks = 2, Ask = "Compare red-shifted light with light from the same atoms at rest. Which sentence is correct?",
                Options = new[] { "The wavelength is longer, the frequency is lower and the speed is the same", "The wavelength is longer, the frequency is lower and the speed is lower", "The wavelength is shorter, the frequency is higher and the speed is the same" }, Right = 0,
                Why = "Light always travels at c in empty space. From c = f λ, a longer wavelength means a lower frequency.",
                Slips = { new Slip { Option = 1, Code = "light-slower", Help = "What do you know about the speed of light in empty space?" }, new Slip { Option = 2, Code = "shift-direction", Help = "Which end of the spectrum has the longest wavelengths?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The expanding universe", Marks = 2, Ask = "Astronomers find that nearly all galaxies have a red shift, and that galaxies further away have a larger one. What does this support?",
                Options = new[] { "The universe is expanding", "Our galaxy is the centre of the universe", "Galaxies get redder as they get older" }, Right = 0,
                Why = "If space expands, every galaxy moves away from every other galaxy, and the ones further away move faster.",
                Slips = { new Slip { Option = 1, Code = "we-are-centre", Help = "Stand in another galaxy. What do you see from there?" }, new Slip { Option = 2, Code = "red-colour", Help = "A shift of the lines tells us about motion, not about age." } }
            });
            Questions.Add(new Question
            {
                Concept = "Blue shift", Marks = 1, Ask = "The lines in the light of the Andromeda galaxy are shifted slightly towards the violet end. How does Andromeda move?",
                Options = new[] { "Towards us", "Away from us", "It does not move" }, Right = 0,
                Why = "Shorter wavelengths mean that the source comes closer. Andromeda is one of the few galaxies near enough for gravity to pull it towards us."
            });
        }
    }
}
