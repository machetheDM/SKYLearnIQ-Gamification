using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the lithosphere: the layers of the Earth, which eight of the nine Term 3 and 4 papers ask the learner to label (see
    /// docs/natural-sciences-grade-9-plan.md). A probe goes down from the surface to the centre, and the layers get their names one by one.
    /// </summary>
    public class Ns9EarthLayers : Experiment, IGrade9
    {
        public const double Centre = 6371; const double Up = 4.6;      // above the ground of the night scene
        public static readonly string[] Layers = { "Crust", "Mantle", "Outer core", "Inner core" }; public static readonly double[] Ends = { 35, 2890, 5150, Centre };
        static readonly double[] Drawn = { 3.3, 3.05, 1.85, 0.72 }; static readonly string[] Colours = { "7C5A3A", "E07B39", "F5B83D", "FFF1B8" };
        LabSlider depth; Ns9Steps steps; readonly Sign[] names = new Sign[4]; readonly Shape[] leads = new Shape[4]; Shape probe, hole; int solved; double shown;

        public override string Id => "ns9-earth-layers";
        public override string Title => "Down to the centre of the Earth";
        public override string Topic => "Lithosphere";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Send a probe down to the centre of the Earth, and name each layer that it goes through.";
        public override string[] Method => new[] { "Move the slider to send the probe down. Read the layer's temperature and state.", "Answer the steps. Each right answer writes a name on the picture.", "Draw the circle in your book and label the four layers from memory." };
        public override string Model => "No one has ever drilled deeper than about 12 km. We know the deep layers from earthquake waves. The crust is drawn much too thick here: on a ball of this size it would be as thin as a line. The temperatures are estimates.";
        public override string[] DataSheet => new[] { "Crust: 5 km to 70 km thick", "Mantle: down to about 2 900 km", "Outer core: down to about 5 150 km", "Inner core: down to the centre, 6 371 km" };
        public Ns9Steps Steps => steps;

        public static int LayerAt(double km) => km < Ends[0] ? 0 : km < Ends[1] ? 1 : km < Ends[2] ? 2 : 3;
        /// <summary>About how hot it is, in °C.</summary>
        public static double Heat(double km)
        {
            (double d, double t)[] p = { (0, 20), (35, 600), (100, 1300), (2890, 3700), (2891, 4000), (5150, 5000), (5151, 5200), (Centre, 5400) };
            for (int i = 1; i < p.Length; i++) if (km <= p[i].d) return p[i - 1].t + (p[i].t - p[i - 1].t) * (km - p[i - 1].d) / (p[i].d - p[i - 1].d); return p[p.Length - 1].t;
        }
        public static string State(double km) => new[] { "solid", "solid, flows very slowly", "liquid metal", "solid metal" }[LayerAt(km)];
        /// <summary>The radius on the picture for a depth.</summary>
        static double Radius(double km) { int l = LayerAt(km); double from = l == 0 ? 0 : Ends[l - 1], inner = l == 3 ? 0 : Drawn[l + 1]; return Drawn[l] + (inner - Drawn[l]) * (km - from) / (Ends[l] - from); }

        protected override void Build()
        {
            Scene.Room = "NightSky"; var globe = Scene.Shape("2F6FB3").Ball(3.34, 40); globe.At = new V3(-0.9, Up, 0.2); globe.Scale = new V3(1, 1, 0.9);
            for (int i = 0; i < 4; i++) { var s = Ns9Draw.Disc(Scene.Shape(Colours[i], 1, true), Drawn[i], 64); s.At = new V3(-0.9, Up, -3.1 - 0.02 * i); }
            hole = Scene.Shape("1F2937", 1, true); probe = Scene.Shape("DC2626", 1, true); probe.Ball(0.16, 16);
            double[] y = { 3.0, 1.7, 0.4, -0.9 }; double[] to = { 3.18, 2.45, 1.3, 0.3 }, angle = { 62, 38, 14, -40 };
            for (int i = 0; i < 4; i++) { names[i] = Scene.Label("", 4.15, Up + y[i], -3.4, 0.34); var end = new V3(-0.9 + to[i] * Math.Cos(angle[i] * Math.PI / 180), Up + to[i] * Math.Sin(angle[i] * Math.PI / 180), -3.3); leads[i] = Scene.Shape("FFFFFF", 1, true).Strips(new[] { (end, new V3(3.0, Up + y[i], -3.3)) }, 0.05, new V3(0, 0, -1)); }
            depth = Slider("depth", "Depth of the probe", 0, 6370, 10, 0, "km"); steps = new Ns9Steps(this, Random) { End = () => { solved++; return "All four layers have their names. " + steps.Went; } }; Button("again", "Start again", Open).Visible = () => steps.Finished;
            Read("Temperature", () => "about " + Num(Math.Round(Heat(shown) / 10) * 10) + " °C"); Read("State", () => State(shown));
            Open(); Ask();
        }

        void Go(double km) { depth.Value = km; }
        void Open()
        {
            depth.Value = 0; var core1 = Ns9Steps.Move("At 3 000 km the probe reaches liquid metal. Which layer is this?", "the outer core is liquid iron and nickel, and it makes the Earth's magnetic field", "Outer core", ("Inner core", "The inner core is deeper, and it is solid."), ("Mantle", "The mantle is rock. This is metal.")); core1.Then = () => Go(4000);
            var crust = Ns9Steps.Move("The probe is at the surface. What is the thin, hard layer of rock that we live on?", "the crust is the thin, solid layer on the outside", "Crust", ("Mantle", "The mantle is the thick layer below it."), ("Lithosphere", "Nearly: the lithosphere is the crust together with the hard top of the mantle. What is the outside layer alone?")); crust.Then = () => Go(1500);
            var mantle = Ns9Steps.Move("Now the probe is in the thickest layer. It is hot rock that flows very slowly. What is it called?", "the mantle is the thickest layer. The crust's plates move on it", "Mantle", ("Crust", "The crust is thin. The probe has passed it."), ("Outer core", "The outer core is metal. This is still rock.")); mantle.Then = () => Go(3000);
            var inner = Ns9Steps.Move("In the centre it is hottest of all. Which layer is this?", "the inner core is solid iron and nickel", "Inner core", ("Outer core", "The probe has passed the outer core."), ("Magma chamber", "Magma chambers are near the surface, under volcanoes.")); inner.Then = () => Go(6370);
            var why = Ns9Steps.Move("The inner core is hotter than the outer core. Why is it solid?", "the pressure in the centre is so large that the metal stays solid", "The pressure is so large that it can't melt", ("It is cold in the centre", "Read the temperature. It is the hottest place of all."), ("It is made of rock", "It is made of iron and nickel, like the outer core."));
            steps.Begin(new[] { crust, mantle, core1, inner, why });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0.85, Up + (phone ? 0.35 : 0.2), 0, phone ? 18.6 : 18.2, 0, 2); shown = dt == 0 ? depth.Value : Math.Abs(shown - depth.Value) < 5 ? depth.Value : Ease(shown, depth.Value, 3, dt);
            double r = Radius(shown); probe.At = new V3(-0.9, Up + r, -3.35); hole.Visible = shown > 1; if (Math.Abs(r - dug) > 0.01) { dug = r; hole.Strips(new[] { (new V3(-0.9, Up + 3.36, -3.25), new V3(-0.9, Up + r, -3.25)) }, 0.1, new V3(0, 0, -1)); }
            for (int i = 0; i < 4; i++) { names[i].Text = steps.Done > i ? Layers[i] : "?"; }
        }
        double dug;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("From the outside in", 3, "Put the layers of the Earth in order, from the outside to the centre.", "Crust, mantle, outer core, inner core.", new[] { "Crust", "Mantle", "Outer core", "Inner core" }, "Atmosphere"));
            Questions.Add(Ns9Ask.Table("What each layer is like", 4, "Match each layer with its description.", "Two layers are rock and two are metal. Only the outer core is liquid.", new[] { "Layer", "Description" }, new[] { "Crust | [0]", "Mantle | [1]", "Outer core | [2]", "Inner core | [3]" },
                Ns9Ask.Gap("We stand on it.", "thin, solid rock", "the thickest layer, of hot rock", "liquid iron and nickel", "solid iron and nickel"), Ns9Ask.Gap("Move the probe down and see how long you stay in it.", "the thickest layer, of hot rock", "thin, solid rock", "liquid iron and nickel", "solid iron and nickel"), Ns9Ask.Gap("Read the state at 4 000 km.", "liquid iron and nickel", "thin, solid rock", "the thickest layer, of hot rock", "solid iron and nickel"), Ns9Ask.Gap("Read the state at the centre.", "solid iron and nickel", "thin, solid rock", "the thickest layer, of hot rock", "liquid iron and nickel")));
            Questions.Add(Ns9Ask.Pick("The lithosphere", 1, "What is the lithosphere?", "Lithos means stone. It is all the hard rock on the outside: the crust and the upper part of the mantle.", "The crust and the hard, upper part of the mantle", ("The whole Earth", "whole", "It is only the hard outside part."), ("All the water on Earth", "hydro", "That is the hydrosphere."), ("The inner and the outer core", "core", "Those are the centre of the Earth.")));
            Questions.Add(Ns9Ask.Pick("How we know", 2, "No one has been deeper than a few kilometres. How do scientists know what is inside the Earth?", "Earthquake waves bend, slow down or stop when they enter another layer.", "They study how earthquake waves travel through the Earth", ("They sent a submarine to the core", "submarine", "No machine has gone deeper than about 12 km."), ("They take photographs from space", "photos", "A photograph shows only the surface."), ("They count the volcanoes", "volcanoes", "Volcanoes show what is just below the crust, not the core.")));
        }
    }
}
