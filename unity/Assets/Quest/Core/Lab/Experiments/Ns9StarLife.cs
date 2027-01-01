using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the birth, life and death of stars (3.3 % of the Terms 3 and 4 exam, see docs/natural-sciences-grade-9-plan.md). A star like
    /// the Sun and a much larger one begin in the same way and end differently. The learner takes each one from cloud to grave, and can
    /// then move through its life with a slider.
    /// </summary>
    public class Ns9StarLife : Experiment, IGrade9
    {
        public static readonly string[] Stars = { "A star like the Sun", "A much larger star" };
        /// <summary>Each stage: its name, the radius on the picture, its colour and how wide it glows.</summary>
        static readonly (string name, double r, string colour, double glow)[][] Lives =
        {
            new[] { ("Nebula", 0.0, "C084FC", 0.0), ("Young star", 0.5, "FF9E5E", 1.5), ("Main-sequence star", 0.95, "FFE97A", 1.35), ("Red giant", 2.3, "F0512D", 1.15), ("White dwarf", 0.2, "F5FAFF", 2.2) },
            new[] { ("Nebula", 0.0, "C084FC", 0.0), ("Young star", 0.7, "FF9E5E", 1.5), ("Main-sequence star", 1.35, "BFD9FF", 1.4), ("Red supergiant", 2.75, "E23B1E", 1.12), ("Supernova", 0.9, "FFF3C4", 3.4), ("Black hole or neutron star", 0.38, "05070D", 1.0) }
        };
        LabChoice which; LabSlider age; Ns9Steps steps; Shape ball, halo, wide, ring; Sign name; double r, t, burst; int solved; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-star-life";
        public override string Title => "The life of a star";
        public override string Topic => "Birth, life and death of stars";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Take two stars from birth to death, and find out why a large star ends in another way than the Sun.";
        public override string[] Method => new[] { "Choose a star.", "Answer each step. The star grows older each time.", "When its life is complete, move the slider to go back and forward in time.", "Do the other star. Where do the two lives become different?" };
        public override string Model => "The sizes are not to scale: a red giant is more than a hundred times as wide as the Sun, and a white dwarf is about as large as the Earth. The Sun's life takes about 10 thousand million years.";
        public Ns9Steps Steps => steps; public int Solved => solved; int Last => Lives[which.Index].Length - 1;

        protected override void Build()
        {
            Scene.Room = "NightSky"; wide = Scene.Shape("FFFFFF", 0.14, true).Ball(1, 28); halo = Scene.Shape("FFFFFF", 0.3, true).Ball(1, 28); ball = Scene.Shape("FFFFFF", 1, true).Ball(1, 32); ring = Scene.Shape("FDBA74", 1, true); ring.Ring(1.3, 1.9, 48); name = Scene.Label("", 0, 1.4, -3, 0.36);
            which = Choice("which", "Which star", Stars, Open); age = Slider("age", "Time", 0, 5, 1, 0); age.Format = v => Lives[which.Index][(int)Math.Min(Last, v)].name; age.Visible = () => steps.Finished;
            steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(which.Index); age.Max = Last; age.Value = Last; return seen.Count == 2 ? "You know both lives now. " + steps.Went : "Move the slider to go back in time, or take the other star."; } };
            Button("other", "The other star", () => { which.Index = 1 - which.Index; Open(); }, true).Visible = () => steps.Finished; Open(); Ask();
        }

        void Open()
        {
            bool big = which.Index == 1; r = 0; burst = 0; age.Value = 0; var start = new[]
            {
                Ns9Steps.Move("Where are stars born?", "a star is born in a nebula, a huge cloud of gas and dust", "In a nebula, a cloud of gas and dust", ("In a black hole", "A black hole is the end of a large star."), ("In the atmosphere of a planet", "A star is far too large for that. Think of a cloud in space.")),
                Ns9Steps.Move("What pulls the gas and dust together?", "gravity pulls the cloud together. It gets smaller, and very hot", "Gravity", ("Magnets", "The force that acts between all things with mass does this."), ("The wind", "There is no wind in empty space.")),
                Ns9Steps.Move("The centre becomes so hot that nuclear reactions begin. What happens there?", "hydrogen changes into helium, and that gives off light and heat. A star spends most of its life like this", "Hydrogen changes into helium and gives off energy", ("Coal and gas burn", "Burning needs oxygen. A star is mostly hydrogen."), ("Uranium splits", "That happens in a nuclear power station. In a star, small nuclei join together."))
            };
            steps.Begin(start.Concat(big ? new[]
            {
                Ns9Steps.Move("After some million years the hydrogen in the centre runs out. What does a very large star become?", "a very large star swells into a red supergiant", "A red supergiant", ("A white dwarf", "That is how a star like the Sun ends."), ("A nebula", "It was a nebula at the beginning.")),
                Ns9Steps.Move("The centre falls in, and the star explodes. What is this explosion called?", "a supernova is an explosion that can shine brighter than all the other stars together", "A supernova", ("The Big Bang", "That was the beginning of the whole universe."), ("A solar eclipse", "In an eclipse the Moon stands in front of the Sun. Nothing explodes.")),
                Ns9Steps.Move("What is left over after the explosion?", "a neutron star is left, or a black hole, with a gravity so strong that not even light gets out", "A neutron star or a black hole", ("A red giant", "That came before the explosion."), ("Nothing at all", "The centre is pressed together very tightly. Something is left."))
            } : new[]
            {
                Ns9Steps.Move("After about 10 thousand million years the hydrogen in the centre runs out. What does a star like the Sun become?", "the star swells and becomes cooler on the outside: a red giant", "A red giant", ("A black hole", "The Sun is too small for that. Only very large stars can become one."), ("A supernova", "Only very large stars explode like that.")),
                Ns9Steps.Move("Its outer layers drift away into space. What is left in the middle?", "a white dwarf is left: small, white and hot. It cools down slowly", "A white dwarf", ("A planet", "A white dwarf is about as large as a planet, but it is the hot centre of a star."), ("A neutron star", "That is what can be left of a very large star."))
            }), Stars[which.Index] + ".");
        }
        /// <summary>How far the star is: 0 for the cloud.</summary>
        int Stage { get { if (steps.Finished) return (int)Math.Min(Last, age.Value); int d = steps.Done; return d <= 1 ? 0 : d - 1; } }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; t += dt; var at = new V3(0, 5, 0); Scene.Look(0, phone ? 4.9 : 4.7, 0, phone ? 14.5 : 14, 0, 2); int s = Stage; var (title, size, colour, glow) = Lives[which.Index][s]; bool nova = title == "Supernova", hole = s == 5;
            r = dt == 0 ? size : Ease(r, size, nova ? 5 : 1.6, dt); burst = nova ? burst + dt : 0; double beat = 1 + 0.015 * Math.Sin(t * 3); ball.Visible = r > 0.03; ball.At = halo.At = wide.At = ring.At = at; ball.Scale = V3.One * Math.Max(0.001, r * beat); ball.Colour = colour; halo.Visible = wide.Visible = r > 0.03 && glow > 1.01; double spread = nova ? 1 + 2.2 * (1 - Math.Exp(-burst * 1.2)) : glow; halo.Scale = V3.One * Math.Max(0.001, r * (1 + (spread - 1) * 0.55)); wide.Scale = V3.One * Math.Max(0.001, r * spread); halo.Colour = wide.Colour = nova ? "FDBA74" : colour; ring.Visible = hole; ring.Turn = new V3(-20, 0, 0); ring.Scale = V3.One * 0.75;
            name.Text = steps.Done == 0 ? "?" : title; name.At = new V3(0, 1.75, -2);
            Scene.Dots.Clear(); if (s == 0 || s == 1 || nova || title == "White dwarf") { double pull = s == 0 ? steps.Done > 1 ? 0.55 : 1 : s == 1 ? 0.45 : 1; cloud = Ease(cloud, pull, 1.2, dt); for (int i = 0; i < 170; i++) { double a = i * 2.39996 + t * (s < 2 ? 0.12 : 0.02), q = Math.Sqrt((i + 0.5) / 170), lift = Math.Sin(i * 1.7) * 0.9 * (1 - 0.4 * q); double reach = nova ? 1 + 3.6 * (1 - Math.Exp(-burst * 0.7)) : s < 2 ? 3.3 * cloud : 2.9; double ringy = s < 2 || nova ? q : 0.75 + 0.25 * q; Scene.Dots.Add(new Dot { At = at + new V3(Math.Cos(a) * reach * ringy, Math.Sin(a) * reach * ringy * 0.72 + lift * (s < 2 ? cloud : 0.5), Math.Sin(i * 0.9) * 0.8), Size = s < 2 ? 0.16 : 0.07, Alpha = s < 2 ? 0.5 : 0.6, Colour = i % 3 == 0 ? "F472B6" : i % 3 == 1 ? "A78BFA" : "60A5FA", Bright = true }); } }
        }
        double cloud = 1;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("The life of the Sun", 4, "Put the life of a star like the Sun in order.", "Nebula, main-sequence star, red giant, white dwarf.", new[] { "A cloud of gas and dust, called a nebula", "A star in which hydrogen changes into helium", "A red giant", "A white dwarf" }, "A black hole"));
            Questions.Add(Ns9Ask.Pick("Where the energy comes from", 2, "How does the Sun make its light and heat?", "This is nuclear fusion: small nuclei join to make larger ones.", "Hydrogen nuclei join to make helium, and this gives off energy", ("Hydrogen burns with oxygen", "burns", "There is almost no oxygen in the Sun."), ("Uranium atoms split", "fission", "That is how a nuclear power station works."), ("It reflects the light of other stars", "reflects", "The Moon reflects light. The Sun makes its own.")));
            Questions.Add(Ns9Ask.Pick("A different end", 2, "Why will the Sun never become a black hole?", "Only the largest stars have enough mass, and so enough gravity, to fall in so far.", "Its mass is too small", ("It is too far from the other stars", "far", "The distance to other stars makes no difference."), ("It is too old", "old", "Every star grows old. What is different about the stars that become black holes?"), ("It is yellow", "colour", "The colour shows how hot it is now.")));
            Questions.Add(Ns9Ask.Pick("Light years", 1, "A star is 8 light years away. What does that mean?", "A light year is a distance: how far light travels in one year.", "Its light takes 8 years to reach us", ("The star is 8 years old", "age", "A light year is a distance, not an age."), ("A rocket needs 8 years to get there", "rocket", "A rocket is much, much slower than light."), ("It shines for 8 years", "shines", "Stars shine for millions of years or more.")));
        }
    }
}
