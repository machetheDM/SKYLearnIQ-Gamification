using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Night-vision goggles use the photoelectric effect itself: photons free electrons from a thin layer, and the electrons
    /// light up a green screen. The tube is drawn much larger than the bush behind it.
    /// </summary>
    public class NightVision : Experiment
    {
        const double Work = 2.1;                                    // 10⁻¹⁹ J, about 1,3 eV: a layer of sodium, potassium, antimony and caesium
        static readonly (string name, double nm)[] Lights = { ("Blue light", 450), ("Red light", 650), ("Near infrared", 850), ("Body heat", 10000) };

        class Photon { public double Way; public V3 From, Via, To; public string Colour; public bool Frees; }
        class Electron { public V3 At, To; public double Speed, X; }
        readonly List<Photon> photons = new List<Photon>();
        readonly List<Electron> electrons = new List<Electron>();

        Prop tube, rhino, view;
        LabChoice light;
        LabSlider bright;
        Sign words, electronLabel;
        double due, screen;
        bool on;

        public override string Id => "night-vision";
        public override string Title => "Night vision: how rangers see a rhino in the dark";
        public override string Topic => "Photoelectric effect and spectra";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See how night-vision goggles use the photoelectric effect to turn weak light into a bright picture.";
        public override string[] Method => new[]
        {
            "Switch the goggles on. Follow the photons from the rhino to the thin layer in the tube, and the electrons to the screen.",
            "Change the brightness and watch the number of electrons and the picture.",
            "Change the kind of light. Find the one that never frees an electron, even when it is bright."
        };
        public override string Model => "The tube is cut open and drawn far too large. The bush sends one kind of light at a time, and the four kinds have the same number of photons at each brightness. Real goggles also multiply the electrons thousands of times between the layer and the screen. Goggles that see body heat exist too, but they do not use the photoelectric effect.";
        public override string[] DataSheet => new[] { "E = hf = hc / λ", "E = W<sub>0</sub> + E<sub>k(max)</sub>", "h = 6,63 × 10⁻³⁴ J·s", "c = 3,0 × 10⁸ m·s⁻¹", "Work function of the layer in these goggles: 2,1 × 10⁻¹⁹ J" };

        double Photo => VisibleLight.Energy(Lights[light.Index].nm);
        bool Frees => Photo > Work;
        double Target => on && Frees ? 0.15 + 0.85 * bright.Value / 10 : 0;

        protected override void Build()
        {
            Scene.Room = "NightSky";
            Scene.Look(-0.3, 2.55, 0, 14.2, -8, 9);
            rhino = Scene.Add("Rhino", -4.35, 0, 6.6); rhino.Tap = "light"; rhino.Turn = new V3(0, 8, 0); rhino.Scale = 1.1;
            var tree = Scene.Add("ThornTree", -0.6, 0, 13); tree.Scale = 1.25; var tree2 = Scene.Add("ThornTree", -9.6, 0, 14); tree2.Scale = 1.3;
            foreach (var t in new[] { tree, tree2 }) { t["Trunk"].Colour = "1A1F24"; t["Leaves"].Colour = "18251F"; }
            tube = Scene.Add("ImageTube", -0.35, 1.3, -1.0); tube.Turn = new V3(0, 32, 0); tube.Tap = "power";
            var ranger = Scene.Add("Ranger", 3.9, 0, -0.4); ranger.Scale = 1.45; ranger.Turn = new V3(0, 72, 0); ranger.Tap = "power";
            var mid = V3.Lerp(tube.Anchor("Cathode"), tube.Anchor("Screen"), 0.5); electronLabel = Scene.Label("Electrons", mid.X, 2.55, mid.Z, 0.18);
            view = Scene.Add("GoggleView", 2.5, 4.25, 1.2); view.Tap = "power";
            Scene.Label("What the ranger sees", 2.5, 2.35, 0.6, 0.22);
            var at = tube.Anchor("Cathode"); Scene.Label("Thin metal layer", at.X, 0.15, at.Z - 1.0, 0.18);
            at = tube.Anchor("Screen"); Scene.Label("Green screen", at.X, 0.15, at.Z - 1.0, 0.18);
            words = Scene.Label("", -4.0, 2.75, 6.6, 0.3);

            var power = Button("power", "", () => { on = !on; Say(); }, true); power.Text = () => on ? "Switch the goggles off" : "Switch the goggles on";
            light = Choice("light", "Light from the rhino", Lights.Select(l => l.name).ToArray(), Say); light.Index = 1;
            bright = Slider("brightness", "Brightness", 1, 10, 1, 3, "", Say); bright.Format = v => Num(v) + " of 10";
            Read("Wavelength", () => Num(Lights[light.Index].nm, 0) + " nm" + (VisibleLight.Seen(Lights[light.Index].nm) ? "" : " (invisible)"));
            Read("Energy of one photon", () => Num(Photo) + " × 10⁻¹⁹ J");
            Read("Energy needed (W₀)", () => Num(Work) + " × 10⁻¹⁹ J");
            Message = "It is a dark night. There is too little light for the ranger's eyes. Switch the goggles on.";
            Ask(); WavesLab.Mix(Questions, Seed);
        }

        void Say()
        {
            Message = !on ? "The goggles are off, so the ranger sees almost nothing."
                : light.Index == 3 ? "Many photons reach the layer, but no electrons leave it. Compare the two energies at the top."
                : bright.Value <= 3 ? "The picture is dim. Follow the photons and the electrons through the tube."
                : light.Index == 2 ? "Your eyes can't see near infrared, but its photons still free electrons. The picture is green because the screen gives green light."
                : "The picture is brighter. What changed inside the tube?";
        }

        protected override void Tick(double dt)
        {
            screen = Ease(screen, Target, 3, dt);
            electronLabel.Visible = on && Frees;
            var (name, nm) = Lights[light.Index]; bool seen = VisibleLight.Seen(nm);
            words.Text = name + (seen ? "" : " (invisible)");
            string Lit(string dark, string full) => Mix(dark, full, screen);
            foreach (var (part, full) in new[] { ("Sky", "0F4A26"), ("Ground", "1E7A40"), ("Moon", "D6FFE0"), ("Tree", "0B3319"), ("Animal", "7CF5A6"), ("Horns", "D6FFE0") })
            { view[part].Colour = Lit(part == "Moon" ? "3A4358" : part == "Sky" ? "0A0F1C" : part == "Ground" ? "0C1214" : "10161B", full); }
            tube["Screen"].Colour = Lit("0B2416", "4ADE80"); tube["Screen"].Glow = 0.05 + 0.95 * screen;
            // Weak light hardly shows on the rhino itself.
            string tint = seen ? VisibleLight.Colour(nm) : "33383D";
            rhino["Body"].Colour = Mix("33383D", tint, seen ? 0.015 * bright.Value : 0); rhino["Horns"].Colour = "5A5A54";
            Fly(dt);
        }

        void Fly(double dt)
        {
            V3 layer = tube.Anchor("Cathode"), end = tube.Anchor("Screen"), axis = (end - layer).Unit, side = V3.Cross(axis, V3.Up).Unit;
            V3 Spot(double size) { double a = Random.NextDouble() * 2 * Math.PI, r = Math.Sqrt(Random.NextDouble()) * size; return side * (r * Math.Cos(a)) + V3.Up * (r * Math.Sin(a)); }
            due += dt * bright.Value * 3.2;
            while (due >= 1)
            {
                due--;
                photons.Add(new Photon { From = rhino.Place(new V3(0.4 + Random.NextDouble() * 1.4, 0.8 + Random.NextDouble() * 0.7, -0.5)), Via = tube.Anchor("Lens") + Spot(0.55), To = layer + Spot(0.7) - axis * 0.06, Colour = VisibleLight.Colour(Lights[light.Index].nm), Frees = Frees });
            }
            foreach (var p in photons)
            {
                p.Way += dt * 5.5 / ((p.Via - p.From).Length + (p.To - p.Via).Length);
                if (p.Way >= 1 && on && p.Frees && Random.NextDouble() < 0.5) electrons.Add(new Electron { At = p.To + axis * 0.1, To = p.To + axis * ((end - layer).Length + 0.03), Speed = 0.5 });
            }
            photons.RemoveAll(p => p.Way >= 1);
            // The voltage speeds the electrons up on the way to the screen.
            foreach (var q in electrons) { q.Speed += dt * 3.2; q.X += q.Speed * dt; }
            electrons.RemoveAll(q => q.X >= (q.To - q.At).Length);
            Scene.Dots.Clear();
            foreach (var p in photons) Scene.Dots.Add(new Dot { At = Along(p), Size = 0.055, Alpha = 1, Colour = p.Colour, Bright = true });
            foreach (var q in electrons) Scene.Dots.Add(new Dot { At = q.At + (q.To - q.At).Unit * q.X, Size = 0.06, Alpha = 1, Colour = "FDE047", Bright = true });
        }

        /// <summary>Photons go to the lens first, and from there to the layer.</summary>
        static V3 Along(Photon p)
        {
            double first = (p.Via - p.From).Length, second = (p.To - p.Via).Length, at = p.Way * (first + second);
            return at < first ? V3.Lerp(p.From, p.Via, at / first) : V3.Lerp(p.Via, p.To, (at - first) / second);
        }

        void Ask()
        {
            double nm = new[] { 720, 760, 820, 880 }[Random.Next(4)], energy = VisibleLight.Energy(nm);
            Questions.Add(new Question
            {
                Concept = "Threshold", Marks = 2, Ask = "A warm animal gives out strong infrared light with a wavelength of 10 000 nm. Why do these goggles show no picture of it?",
                Options = new[] { "Each photon has less energy than the work function of the layer", "There are not enough photons from the animal", "The electrons are freed, but they are too slow to be seen" }, Right = 0,
                Why = "hf is smaller than W<sub>0</sub>, so no photon can free an electron. More photons don't help.",
                Slips = { new Slip { Option = 1, Code = "intensity-frees-electrons", Help = "Choose Body heat and turn the brightness up to 10. Do any electrons leave?" }, new Slip { Option = 2, Code = "slow-electrons", Help = "Watch the space behind the layer when you choose Body heat." } }
            });
            Questions.Add(new Question
            {
                Concept = "Brightness", Marks = 2, Ask = "The moon comes out and the same kind of light becomes twice as bright. What happens at the layer?",
                Options = new[] { "Twice as many electrons are freed each second, with the same maximum kinetic energy", "The same number of electrons are freed, with twice the kinetic energy", "Nothing changes" }, Right = 0,
                Why = "Twice as many photons arrive. Each photon still has the same energy hf, and each one can free only one electron.",
                Slips = { new Slip { Option = 1, Code = "intensity-is-energy", Help = "Does a brighter light change the energy of one photon?" }, new Slip { Option = 2, Code = "intensity-ignored", Help = "Change only the brightness and count the electrons." } }
            });
            Questions.Add(new Question
            {
                Concept = "Energy of the electrons", Marks = 4, Unit = "× 10⁻¹⁹ J", Within = 0, WithinAmount = 0.025,
                Ask = $"Light with a wavelength of {Num(nm)} nm falls on the layer. Its work function is 2,1 × 10⁻¹⁹ J. Calculate the maximum kinetic energy of the electrons that leave the layer.",
                Answer = () => energy - Work,
                Slips = { new Slip { Code = "forgot-work-function", Value = () => energy, Help = "That is the energy of the photon. Part of it is needed to free the electron." } },
                Working = () => new[] { "hc / λ = W<sub>0</sub> + E<sub>k(max)</sub>", $"(6,63 × 10⁻³⁴)(3,0 × 10⁸) ÷ ({Num(nm)} × 10⁻⁹) = {Num(energy)} × 10⁻¹⁹ J", $"E<sub>k(max)</sub> = {Num(energy)} × 10⁻¹⁹ − 2,1 × 10⁻¹⁹ = {Num(energy - Work)} × 10⁻¹⁹ J" }
            });
            Questions.Add(new Question
            {
                Concept = "Light as particles", Marks = 1, Ask = "Which idea about light does this effect support?",
                Options = new[] { "Light arrives in separate packets of energy, called photons", "Light is only a wave, and its energy is spread evenly", "Light carries negative charge to the metal" }, Right = 0,
                Why = "One photon gives all its energy to one electron. A spread-out wave could not explain why there is a threshold frequency."
            });
        }
    }
}
