using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the atmosphere: its layers and the temperature graph, in all nine Term 3 and 4 papers (6.5 %, see
    /// docs/natural-sciences-grade-9-plan.md). The learner rides up from the ground to 120 km beside the same graph that the papers
    /// print. At each layer: its name, whether the temperature rises or falls on the way up, and why.
    /// </summary>
    public class Ns9Atmosphere : Experiment, IGrade9
    {
        public static readonly string[] Layers = { "Troposphere", "Stratosphere", "Mesosphere", "Thermosphere" }; public static readonly double[] Tops = { 12, 50, 85, 120 };
        static readonly string[] Colours = { "9FD3F2", "6FB1E4", "4379B8", "23407A" };
        static readonly (double km, double c)[] Curve = { (0, 15), (12, -57), (20, -57), (50, 0), (85, -90), (95, -84), (105, -55), (112, -5), (120, 60) };
        const double High = 7.2;

        LabSlider height; Ns9Steps steps; readonly Sign[] names = new Sign[4]; Shape balloon, basket, strings, mark, guide, ozone, plane, meteors, aurora; Sign ozoneName; double shown, t; int solved;

        public override string Id => "ns9-atmosphere";
        public override string Title => "Ride up through the atmosphere";
        public override string Topic => "Atmosphere";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Ride from the ground to 120 km. Name each layer, and read on the graph how the temperature changes.";
        public override string[] Method => new[] { "Move the slider to ride up and down. The red dot shows where you are on the graph.", "Answer the steps. They take you up, one layer at a time.", "Watch where the temperature turns round: that is where a new layer begins.", "Draw the graph in your book from memory, with the names of the layers." };
        public override string Model => "No balloon can really go higher than about 53 km. The heights where the layers begin change a little with the place and the season. The thermosphere goes on to about 500 km and becomes hotter than 1 000 °C, but the graph stops at 120 km.";
        public override string[] DataSheet => new[] { "Troposphere: 0 to about 12 km", "Stratosphere: about 12 to 50 km", "Mesosphere: about 50 to 85 km", "Thermosphere: above about 85 km" };
        public Ns9Steps Steps => steps;

        public static int LayerAt(double km) => km <= 12 ? 0 : km <= 50 ? 1 : km <= 85 ? 2 : 3;
        public static double Heat(double km) { for (int i = 1; i < Curve.Length; i++) if (km <= Curve[i].km) { double k = (km - Curve[i - 1].km) / (Curve[i].km - Curve[i - 1].km); return Curve[i - 1].c + (Curve[i].c - Curve[i - 1].c) * k; } return Curve[Curve.Length - 1].c; }
        static double Y(double km) => 0.3 + High * km / 120; static double X(double c) => 2.75 + c / 100 * 2.2;

        protected override void Build()
        {
            Scene.Room = ""; for (int i = 0; i < 4; i++) { double a = Y(i == 0 ? 0 : Tops[i - 1]), b = Y(Tops[i]); Ns9Draw.Flat(Scene, Colours[i], 0.3, (-5.2, a), (-5.2, b), (-0.3, b), (-0.3, a)); Ns9Draw.Flat(Scene, i % 2 == 0 ? "FFFFFF" : "F1F5F9", 0.3, (-0.25, a), (-0.25, b), (5.2, b), (5.2, a)); names[i] = Scene.Label("", -1.75, (a + b) / 2, -0.1, 0.27); }
            Ns9Draw.Flat(Scene, "65A30D", 0.28, (-5.2, -0.2), (-5.2, 0.34), (-3.6, 0.62), (-2, 0.36), (-0.3, 0.5), (-0.3, -0.2));
            // the graph: temperature across, height up
            var grid = Scene.Shape("CBD5E1", 1, true); grid.Strips(new[] { -100, -50, 0, 50, 100 }.Select(c => (new V3(X(c), Y(0), 0.25), new V3(X(c), Y(120), 0.25))).Concat(new[] { 20, 40, 60, 80, 100 }.Select(k => (new V3(X(-100), Y(k), 0.25), new V3(X(100), Y(k), 0.25)))), 0.02, new V3(0, 0, -1)); var axes = Scene.Shape("334155", 1, true); axes.Strips(new[] { (new V3(X(-100), Y(0), 0.24), new V3(X(-100), Y(120), 0.24)), (new V3(X(-100), Y(0), 0.24), new V3(X(100), Y(0), 0.24)) }, 0.04, new V3(0, 0, -1));
            foreach (int c in new[] { -100, -50, 0, 50, 100 }) Plain(Num(c), X(c), Y(0) - 0.28, 0.2); foreach (int k in new[] { 20, 40, 60, 80, 100 }) Plain(Num(k), X(-100) - 0.27, Y(k), 0.2); Plain("Temperature (°C)", X(0), Y(0) - 0.62, 0.23); Plain("Height (km)", X(-62), Y(120) + 0.22, 0.23);
            var line = Scene.Shape("B91C1C", 1, true); var pts = Enumerable.Range(0, 121).Select(k => new V3(X(Heat(k)), Y(k), 0.2)).ToList(); line.Strips(pts.Zip(pts.Skip(1), (a, b) => (a, b)), 0.07, new V3(0, 0, -1)); mark = Ns9Draw.Disc(Scene.Shape("DC2626", 1, true), 0.15); guide = Scene.Shape("F59E0B", 1, true);
            balloon = Scene.Shape("F97316").Spin(new[] { (0.0, -0.5), (0.18, -0.4), (0.42, -0.05), (0.48, 0.2), (0.34, 0.48), (0.0, 0.6) }, 20); basket = Scene.Shape("8B5A2B").Boxes(new[] { Ns9Draw.Box(0, -0.78, 0, 0.22, 0.16, 0.22) }); strings = Scene.Shape("475569").Tubes(new[] { new[] { new V3(-0.15, -0.4, 0), new V3(-0.1, -0.7, 0) }, new[] { new V3(0.15, -0.4, 0), new V3(0.1, -0.7, 0) } }, 0.012);
            ozone = Scene.Shape("A78BFA", 0.55, true).Panel(4.9, Y(32) - Y(18)); ozone.At = new V3(-2.75, Y(25), 0.27); ozoneName = Plain("", -4.35, Y(25), 0.2); plane = Scene.Shape("FFFFFF", 1, true).Boxes(new[] { Ns9Draw.Box(0, 0, 0, 0.5, 0.07, 0.05), Ns9Draw.Box(-0.2, 0.08, 0, 0.08, 0.15, 0.04), Ns9Draw.Box(0.02, -0.04, -0.03, 0.14, 0.03, 0.2) });
            meteors = Scene.Shape("FDE68A", 1, true).Strips(new[] { (new V3(-4.9, Y(82), 0.2), new V3(-4.4, Y(74), 0.2)), (new V3(-4.4, Y(80), 0.2), new V3(-4.0, Y(73), 0.2)) }, 0.05, new V3(0, 0, -1)); aurora = Scene.Shape("4ADE80", 0.5, true); aurora.Strips(Enumerable.Range(0, 14).Select(i => (new V3(-5 + 0.16 * i, Y(100), 0.22), new V3(-5 + 0.16 * i, Y(108 + 5 * Math.Sin(i * 0.9)), 0.22))), 0.13, new V3(0, 0, -1));
            height = Slider("height", "Height above the ground", 0, 120, 1, 0, "km"); steps = new Ns9Steps(this, Random) { End = () => { solved++; return "You named all four layers. " + steps.Went; } }; Button("again", "Start again", Open).Visible = () => steps.Finished;
            Read("Height", () => Num(Math.Round(shown)) + " km"); Read("Temperature", () => Num(Math.Round(Heat(shown))) + " °C"); Open(); Ask();
        }
        Sign Plain(string text, double x, double y, double size) { var s = Scene.Label(text, x, y, -0.15, size); s.Floats = false; return s; }

        void Open()
        {
            height.Value = 0; Ns9Move To(double km, Ns9Move m) { m.Then = () => height.Value = km; return m; } var ways = new[] { "It increases", "It decreases", "It stays the same" };
            Ns9Move Layer(int i, string clue, string line, params (string, string)[] wrong) => Ns9Steps.Move(clue, line, Layers[i], wrong);
            steps.Begin(new[]
            {
                To(6, Layer(0, "You are on the ground. What is the lowest layer called, where we live and where the weather happens?", "the troposphere has nearly all the clouds and weather", (Layers[1], "That layer comes next. It is above the clouds."), (Layers[3], "That is the highest one."))),
                To(12, Ns9Steps.Ordered("Look at the graph. What happens to the temperature as you go up through the troposphere?", "it decreases to about −57 °C, because the air is heated from below, by the warm ground", ways, 1, i => i == 0 ? "Follow the red line up from the ground. Does it go to the left or to the right?" : "The red line slopes to the left. Left means colder.")),
                To(25, Layer(1, "At 12 km the line turns. You are in a new layer. What is it called?", "the stratosphere begins above the clouds. The ozone layer is in it", (Layers[0], "You have just left it."), (Layers[2], "That comes after this one."))),
                To(50, Ns9Steps.Move("In the stratosphere the temperature increases on the way up. Why?", "ozone takes in ultraviolet rays from the Sun, and that warms the air", "Ozone takes in ultraviolet rays from the Sun, and that warms the air", ("It is closer to the Sun", "50 km is nothing beside 150 million km. Something in this layer takes in the rays."), ("Hot air from the ground rises up there", "The air just below is at −57 °C. The heat comes from the Sun's rays."), ("Aeroplanes heat the air", "Aeroplanes fly lower, and they are far too few."))),
                To(68, Layer(2, "At 50 km the line turns again. What is this layer, where most meteors burn up?", "most meteors burn up in the mesosphere. We see them as shooting stars", (Layers[1], "You have just left it."), (Layers[3], "That is the last one. The line must turn once more first."))),
                To(85, Ns9Steps.Ordered("What happens to the temperature as you go up through the mesosphere?", "it decreases to about −90 °C. The top of the mesosphere is the coldest place", ways, 1, i => i == 0 ? "Look at the red line between 50 km and 85 km. Left means colder." : "The red line slopes to the left between 50 km and 85 km.")),
                To(110, Layer(3, "At 85 km the line turns for the last time. What is the highest layer called?", "in the thermosphere the gas takes in strong rays from the Sun and gets very hot. The space station moves round the Earth in it", (Layers[2], "You have just left it."), (Layers[0], "That is the lowest one. We began there.")))
            });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; t += dt; Scene.Look(0, phone ? 4.15 : 4.05, 0, phone ? 17.6 : 17.2, 0, 1); shown = dt == 0 ? height.Value : Math.Abs(shown - height.Value) < 0.05 ? height.Value : Ease(shown, height.Value, 2.2, dt);
            balloon.At = basket.At = strings.At = new V3(-3.1, Math.Max(1.1, Y(shown) + 0.05), -0.5); double x = X(Heat(shown)), y = Y(shown); mark.At = new V3(x, y, -0.05); if (Math.Abs(y - drawn) > 0.01) { drawn = y; guide.Strips(new[] { (new V3(-5.2, y, 0), new V3(5.2, y, 0)) }, 0.03, new V3(0, 0, -1)); }
            int[] when = { 1, 3, 5, 7 }; for (int i = 0; i < 4; i++) { names[i].Text = steps.Done >= when[i] ? Layers[i] : "?"; } ozone.Visible = steps.Done >= 4; ozoneName.Visible = steps.Done >= 4; ozoneName.Text = "ozone"; meteors.Visible = steps.Done >= 5; aurora.Visible = steps.Done >= 7; plane.Visible = steps.Done >= 1; plane.At = new V3(-4.85 + (t * 0.35) % 1.4, Y(10), 0.1);
        }
        double drawn = -1;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("Up through the layers", 3, "Put the layers of the atmosphere in order, from the ground up.", "Troposphere, stratosphere, mesosphere, thermosphere.", Layers.ToArray(), "Lithosphere"));
            Questions.Add(Ns9Ask.Table("Which layer", 4, "In which layer does each thing happen?", "Weather below, ozone in the stratosphere, meteors in the mesosphere, and the space station in the thermosphere.", new[] { "What happens there", "Layer" }, new[] { "Clouds and rain | [0]", "Ozone takes in ultraviolet rays | [1]", "Most meteors burn up | [2]", "The International Space Station moves round the Earth | [3]" },
                Ns9Ask.Trend("It is close to the ground.", 0, Layers), Ns9Ask.Trend("It is just above the clouds.", 1, Layers), Ns9Ask.Trend("It is the coldest one.", 2, Layers), Ns9Ask.Trend("It is the highest one.", 3, Layers)));
            Questions.Add(Ns9Ask.Pick("Reading the graph", 2, "On the graph, the temperature is −57 °C at 12 km and 0 °C at 50 km. What can you conclude?", "A conclusion says how one variable changes with the other, in words.", "In the stratosphere the temperature increases with height", ("In the stratosphere the temperature decreases with height", "sign", "−57 °C is colder than 0 °C."), ("In the stratosphere the temperature stays the same", "same", "Compare the two values."), ("It is always warmer when you go up", "general", "Look at the troposphere and the mesosphere too.")));
            Questions.Add(Ns9Ask.Pick("The ozone layer", 2, "Why is a hole in the ozone layer dangerous for people?", "Cause: less ozone lets more ultraviolet rays through. Effect: skin cancer and damage to the eyes.", "More ultraviolet rays reach the ground, and they can cause skin cancer", ("The oxygen we breathe leaks out into space", "leak", "Gravity holds the air. The hole means less ozone, not less air."), ("The Earth gets colder", "colder", "Think of what ozone takes in."), ("More meteors reach the ground", "meteors", "Meteors burn up higher, in the mesosphere.")));
        }
    }
}
