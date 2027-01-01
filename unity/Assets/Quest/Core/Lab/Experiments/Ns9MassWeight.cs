using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, mass, weight and gravity. All nine Term 3 and 4 papers ask it: tell mass and weight apart, and calculate w = m × g (see
    /// docs/natural-sciences-grade-9-plan.md). A learner stands on a scale on Earth, the Moon and Mars, and jumps. The mass stays, the
    /// weight changes, and the jump shows the gravity. Then the sums come step by step, forwards and turned round.
    /// </summary>
    public class Ns9MassWeight : Experiment, IGrade9
    {
        public static readonly string[] Places = { "Earth", "Moon", "Mars" }, On = { "on Earth", "on the Moon", "on Mars" };
        public static readonly double[] G = { 9.8, 1.6, 3.7 };
        const double Leap = 2.4;        // m/s, the speed at which the learner leaves the ground everywhere

        LabChoice mode, place; LabSlider mass; Ns9Steps steps; Prop places, person, scale; AtpForcesVector arrow; Sign weight, plate; double jump = -1, sum; int solved; bool hidden;

        public override string Id => "ns9-mass-weight";
        public override string Title => "Mass and weight: jump on the Moon";
        public override string Topic => "Forces";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what stays the same and what changes when you go from Earth to the Moon or to Mars. Then calculate weight, and mass from weight.";
        public override string[] Method => new[]
        {
            "Choose a place. Read the mass and the weight, and record them.",
            "Jump. Where does the learner go the highest, and why?",
            "Keep the same mass and record the other two places. Then change the mass.",
            "Choose Calculate, and work out the weight step by step."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The place, or the mass of the learner"), ("Dependent", "The weight"), ("Controlled", "The same learner, and the same speed when the jump starts") };
        public override string[] Safety => new[] { "There is no air on the Moon, and the air on Mars can't be breathed. Real astronauts wear a space suit." };
        public override string Model => "The learner has no space suit here, so that you can see them. A real suit would add to the mass. The scale shows the weight in newtons; a bathroom scale divides it by 9,8 and shows kilograms.";
        public override string[] DataSheet => new[] { "w = m × g", "g on Earth = 9,8 m/s²", "g on the Moon = 1,6 m/s²", "g on Mars = 3,7 m/s²" };

        double Gravity => G[place.Index]; public double Weight => mass.Value * Gravity; public Ns9Steps Steps => steps; public double Sum => sum;

        protected override void Build()
        {
            Scene.Room = ""; places = Scene.Add("AtpForcesPlaces"); places["OrbitEarth"].Visible = places["OrbitSky"].Visible = false;
            scale = Scene.Add("AtpForcesScale"); person = Scene.Add("Learner"); scale.Scale = 1.5;
            arrow = new AtpForcesVector(Scene, "DC2626", 0.05); weight = Scene.Label("", 0, 0, 0, 0.16, "B91C1C"); plate = Scene.Label("", -1.15, 0.45, -0.4, 0.16);
            mode = Choice("mode", "What to do", new[] { "Explore", "Calculate" }, () => { if (mode.Index == 1) Problem(); else { hidden = false; Message = "Choose a place and record the mass and the weight."; } });
            place = Choice("place", "Place", Places, () => { jump = -1; }); place.Visible = () => mode.Index == 0;
            mass = Slider("mass", "Mass of the learner", 20, 80, 5, 50, "kg"); mass.Visible = () => mode.Index == 0;
            Button("jump", "Jump", () => { if (jump < 0) jump = 0; }).Enabled = () => jump < 0;
            steps = new Ns9Steps(this, Random) { Open = () => mode.Index == 1 }; steps.End = () => { solved++; hidden = false; return steps.Went; };
            Button("new", "Another sum", Problem, true).Visible = () => mode.Index == 1 && steps.Finished;
            Read("Mass", () => hidden && steps.Done < askMass ? "?" : Num(mass.Value) + " kg"); Read("Weight", () => hidden ? "?" : Num(Weight, 1) + " N");
            Table.Columns = new[] { new Column("Place"), new Column("Mass", "kg", 0), new Column("g", "m/s²", 1), new Column("Weight", "N", 0) }; Table.Needed = 3;
            Message = "Choose a place and record the mass and the weight. Then jump."; Ask();
        }
        int askMass;

        static Ns9Move Numbers(string ask, double right, string unit, string line, params (double v, string help)[] wrong)
        {
            string S(double v) => Num(v, 1) + " " + unit; var all = new List<(string, string)>(); foreach (var w in wrong) if (S(w.v) != S(right) && all.All(a => a.Item1 != S(w.v))) all.Add((S(w.v), w.help));
            return Ns9Steps.Move(ask, line, S(right), all.ToArray());
        }

        /// <summary>A new sum: the weight from the mass, or the mass from the weight, with the place changed in the scene.</summary>
        void Problem()
        {
            int p = Random.Next(1, 3); double m = 5 * Random.Next(5, 17), w = m * G[p]; bool back = solved % 2 == 1; place.Index = p; mass.Value = m; hidden = true; jump = -1; sum = back ? m : w; askMass = back ? 9 : 0;
            var g = Ns9Steps.Move($"What is the value of g {On[p]}?", $"g = {Num(G[p])} m/s² {On[p]}", Num(G[p]) + " m/s²", (Num(G[0]) + " m/s²", "That is the value on Earth. Look on the data sheet, under Prepare."), (Num(G[3 - p]) + " m/s²", $"That is the value {On[3 - p]}."), ("0 m/s²", $"There is gravity {On[p]} too. Without it, the learner would float away."));
            if (!back) steps.Begin(new[]
            {
                Ns9Steps.Move($"A learner has a mass of {Num(m)} kg on Earth. What is their mass {On[p]}?", $"The mass stays {Num(m)} kg, because the learner is made of just as much matter", $"{Num(m)} kg", ($"{Num(Math.Round(m / 6, 1))} kg", "The weight gets smaller, but the learner is still made of the same amount of matter."), ("0 kg", "The learner didn't disappear. Mass is the amount of matter."), ($"{Num(m * 9.8)} kg", "That is a weight on Earth, and weight is measured in newtons.")),
                g, Numbers("Calculate the weight: w = m × g.", w, "N", $"w = {Num(m)} × {Num(G[p])} = {Num(w, 1)} N", (m * 9.8, "You used g on Earth."), (m / G[p], "Multiply m by g. Don't divide."), (m, "That is the mass. Weight is a force, so multiply by g."))
            });
            else steps.Begin(new[]
            {
                g, Ns9Steps.Move($"A learner weighs {Num(w, 1)} N {On[p]}. How do you find the mass?", "w = m × g, so m = w ÷ g", "m = w ÷ g", ("m = w × g", "w = m × g. To get m alone, do the opposite of multiplying."), ("m = g ÷ w", "You turned it over. Divide the weight by g."), ("m = w", "Mass and weight are not the same. Weight has g in it.")),
                Numbers("Calculate the mass.", m, "kg", $"m = {Num(w, 1)} ÷ {Num(G[p])} = {Num(m)} kg", (w * G[p], "Divide by g. Don't multiply."), (w / 9.8, "You used g on Earth."), (w, "That is the weight. Divide it by g."))
            });
        }

        protected override Cell[] Measure()
        {
            if (mode.Index == 1) { Message = "Choose Explore to record readings."; return null; }
            Message = Table.Rows.Any(r => r[0].Text == place.Picked && r[1].Number == mass.Value) ? "Recorded again." : "Recorded. What changed, and what stayed the same?";
            return new Cell[] { place.Picked, mass.Value, Gravity, Math.Round(Weight) };
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0.1, phone ? 1.65 : 1.5, 0, phone ? 7.4 : 7, 4, 4);
            for (int i = 0; i < 3; i++) places[Places[i] + "Land"].Visible = places[Places[i] + "Sky"].Visible = i == place.Index;
            double y = 0; if (jump >= 0) { jump += dt; y = Leap * jump - Gravity * jump * jump / 2; if (y <= 0 && jump > 0.05) { y = 0; jump = -1; if (mode.Index == 0) Message = $"The learner went {Num(Leap * Leap / 2 / Gravity, 1)} m up {On[place.Index]}. " + (place.Index == 0 ? "Try the same jump on the Moon." : "There the gravity is weaker, so it takes longer to pull the learner back."); } }
            person.At = new V3(0, 0.12 + Math.Max(0, y), 0); bool up = y > 0; foreach (var side in new[] { "ThighL", "ThighR" }) person[side].Turn = new V3(0, 0, 0);
            var hip = person.At + new V3(0, 0.95, -0.35); double length = 1.5 * Weight / 784; arrow.Show(hip + new V3(0.55, 0.35, 0), new V3(0, -Math.Max(0.1, length), 0), !hidden); weight.At = hip + new V3(1.2, 0.2, 0); weight.Text = hidden ? "w = ?" : $"w = {Num(Weight, 1)} N";
            plate.Text = hidden && steps.Done < askMass ? "m = ?" : $"m = {Num(mass.Value)} kg"; plate.Visible = !up;
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Mass or weight", 4, "Complete the table.", "Mass is the amount of matter, in kilograms. Weight is the force of gravity on an object, in newtons.",
                new[] { "", "Mass", "Weight" }, new[] { "What it is | the amount of matter in an object | [0]", "Unit | [1] | [2]", "On the Moon | [3] | smaller than on Earth" },
                Ns9Ask.Gap("Weight is a force.", "the force of gravity on an object", "the size of an object", "how fast an object falls"), Ns9Ask.Gap("Look at the readings.", "kilogram", "newton", "metre"), Ns9Ask.Gap("Weight is a force, and every force has the same unit.", "newton", "kilogram", "gram"), Ns9Ask.Trend("The amount of matter doesn't change on the way.", 0, "the same as on Earth", "smaller than on Earth", "zero")));
            double m1 = 10 * Random.Next(3, 9); Questions.Add(Ns9Ask.Number("Weight on Earth", 3, $"Calculate the weight of a person with a mass of {Num(m1)} kg on Earth. Use g = 9,8 m/s².", m1 * 9.8, "N", new[] { "w = m × g", $"= {Num(m1)} × 9,8", $"= {Num(m1 * 9.8)} N" }, (m1 / 9.8, "divided", "Multiply the mass by g."), (m1, "mass", "That is the mass. Weight is a force.")));
            double m2 = 5 * Random.Next(3, 12); Questions.Add(Ns9Ask.Number("Mass from weight", 3, $"An object weighs {Num(m2 * 1.6)} N on the Moon, where g = 1,6 m/s². Calculate its mass on Earth.", m2, "kg", new[] { "m = w ÷ g", $"= {Num(m2 * 1.6)} ÷ 1,6 = {Num(m2)} kg on the Moon", "The mass is the same on Earth." }, (m2 * 1.6 * 1.6, "multiplied", "w = m × g, so divide by g."), (m2 * 1.6 / 9.8, "earth-g", "The object was weighed on the Moon. Use g on the Moon."), (m2 * 1.6 * 9.8, "earth-g", "First find the mass: divide the weight by g on the Moon.")));
            Questions.Add(Ns9Ask.Pick("Why less weight", 2, "Why does an astronaut weigh less on the Moon than on Earth?", "One mark for the cause, the Moon's weaker gravity, and one for the effect, a smaller force on the same mass.",
                "The Moon's gravity is weaker, so it pulls the same mass with a smaller force", ("There is no gravity on the Moon", "no-gravity", "The learner came down again after each jump. Something pulled them."), ("The astronaut loses mass on the way to the Moon", "mass-changes", "Look at your table. Did the mass change?"), ("There is no air on the Moon to push the astronaut down", "air", "Weight is the pull of gravity, not a push of air.")));
        }
    }
}
