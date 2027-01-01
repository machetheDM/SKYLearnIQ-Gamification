using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, electrostatic force: a ruler that is rubbed, and lightning. All nine Term 3 and 4 papers ask it and a quarter of its marks
    /// are explanations (see docs/natural-sciences-grade-9-plan.md). The learner builds each explanation link by link, and the charges in
    /// the scene move as each link is right. Only electrons move: that is the slip that the help keeps coming back to.
    /// </summary>
    public class Ns9Lightning : Experiment, IGrade9
    {
        public static readonly string[] Stories = { "Rub a ruler with a cloth", "How lightning strikes" };
        LabChoice story; Ns9Steps steps; double t, flash; int solved;
        readonly List<Shape> rubbing = new List<Shape>(), storm = new List<Shape>(); Shape ruler, cloth, bits, pos, neg, bolt, glow; Sign a, b; readonly List<Prop> land = new List<Prop>();

        public override string Id => "ns9-lightning";
        public override string Title => "Static charge: from a ruler to lightning";
        public override string Topic => "Forces";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Explain how rubbing charges a ruler, why the ruler picks up paper, and how lightning forms, one step after the other.";
        public override string[] Method => new[] { "Choose the ruler or the lightning.", "Choose the next link of the explanation. Watch what the charges do.", "At the end, say the whole explanation in your own words.", "Write it down: one mark for each cause and one for each effect." };
        public override string Model => "Red plus signs are protons and blue minus signs are electrons. There are far more of them than the scene can show. In a real cloud, pieces of ice rub and bump against each other, and scientists are still studying exactly how the charges separate.";
        public override string[] Safety => new[] { "In a thunderstorm, go into a house or a car. Keep away from tall trees, metal fences, water and open fields.", "Never fly a kite or play golf when there is lightning." };
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = "GridLand";
            ruler = Scene.Shape("7DD3FC").Boxes(new[] { Ns9Draw.Box(0, 0, 0, 3.6, 0.5, 0.1) }); cloth = Scene.Shape("F59E0B").Boxes(new[] { Ns9Draw.Box(0, 0, 0, 1.1, 0.95, 0.25), Ns9Draw.Box(0.1, 0.05, -0.05, 0.9, 0.7, 0.25) });
            bits = Scene.Shape("FFFFFF", 1, true).Boxes(Enumerable.Range(0, 11).Select(i => Ns9Draw.Box(-1.5 + 0.3 * i, 0.04 * (i % 3), 0.02 * (i % 4), 0.14, 0.03, 0.1)));
            var cloud = Scene.Shape("64748B").Spin(new[] { (0.0, -0.45), (1.9, -0.4), (2.4, -0.1), (2.2, 0.3), (1.2, 0.75), (0.0, 0.9) }.Select(q => (q.Item1, q.Item2)).ToList(), 30); cloud.At = new V3(0, 4.0, 0.6);
            var puffs = new[] { (-1.6, 4.35, 0.85), (0.1, 4.75, 1.05), (1.6, 4.4, 0.8), (-0.7, 4.2, 0.9), (0.9, 4.2, 0.85) }.Select(q => { var s = Scene.Shape("7B8798").Ball(q.Item3, 20); s.At = new V3(q.Item1, q.Item2, 0.7); return s; }).ToList();
            storm.Add(cloud); storm.AddRange(puffs); rubbing.AddRange(new[] { ruler, cloth, bits });
            var house = Scene.Add("GridHouse", -2.1, 0, 0.6); house.Scale = 0.9; var pole = Scene.Add("GridPylon", 2.3, 0, 0.9); pole.Scale = 0.62; land.Add(house); land.Add(pole);
            pos = Scene.Shape("DC2626", 1, true); neg = Scene.Shape("1D4ED8", 1, true); bolt = Scene.Shape("FDE047", 1, true); glow = Scene.Shape("FFF7C2", 0.5, true); a = Scene.Label("", 0, 0, 0, 0.24); b = Scene.Label("", 0, 0, 0, 0.24);
            story = Choice("story", "What to explain", Stories, Open);
            steps = new Ns9Steps(this, Random, "The next link") { End = () => { solved++; return steps.Went + " Now say it all once in your own words."; } };
            Button("again", "Start again", Open).Visible = () => steps.Finished; Button("other", "The other story", () => { story.Index = 1 - story.Index; Open(); }, true).Visible = () => steps.Finished;
            Open(); Ask();
        }

        const string Protons = "Protons stay inside the atoms. Only electrons can move from one thing to another.";
        void Open()
        {
            t = flash = 0;
            steps.Begin(story.Index == 0 ? new[]
            {
                Ns9Steps.Move("Before rubbing, the ruler and the cloth are neutral. What does neutral mean?", "neutral: as many protons as electrons", "They have as many protons as electrons", ("They have no charges at all", "Look at the signs. There are charges, both plus and minus."), ("They have only neutrons", "Every atom has protons and electrons too.")),
                Ns9Steps.Move("You rub the ruler with the cloth. What moves?", "rubbing moves electrons from the cloth to the ruler", "Electrons move from the cloth to the ruler", ("Protons move from the ruler to the cloth", Protons), ("Protons and electrons change places", Protons)),
                Ns9Steps.Move("What is the charge of the ruler now, and why?", "the ruler is negative, because it has gained electrons", "Negative, because it has gained electrons", ("Negative, because it has lost protons", Protons), ("Positive, because it has gained electrons", "Electrons are negative. What do extra electrons make the ruler?")),
                Ns9Steps.Move("What is the charge of the cloth?", "the cloth is positive, because it has lost electrons", "Positive, because it has lost electrons", ("Positive, because it has gained protons", Protons), ("Negative, because it was rubbed", "The cloth lost negative charges. What is left over?")),
                Ns9Steps.Move("The ruler comes close to small pieces of neutral paper. Why do they jump up?", "electrons in the paper are pushed away from the ruler, so its top side becomes positive and is attracted", "The ruler pushes electrons in the paper away, so the top of the paper becomes positive and is attracted", ("The ruler is a magnet", "A magnet doesn't attract paper. This is an electrostatic force."), ("The paper is positive because it lost protons", Protons))
            } : new[]
            {
                Ns9Steps.Move("What happens first, inside the cloud?", "air currents make ice and water drops rub against each other", "Ice and water drops rub against each other", ("The cloud fills up with electricity from the power lines", "A cloud makes its own charge. Think of the cloth and the ruler."), ("The Sun heats the cloud until it burns", "A cloud is made of water and ice. It doesn't burn.")),
                Ns9Steps.Move("What does the rubbing do?", "the charges separate: the bottom of the cloud becomes negative and the top positive", "It separates the charges: electrons gather at the bottom of the cloud", ("It makes new electrons", "Charges are not made. They move to another place."), ("It moves the protons down to the ground", Protons)),
                Ns9Steps.Move("What happens on the ground under the cloud?", "the negative cloud pushes electrons away, so the ground's surface becomes positive", "Electrons are pushed away, so the surface becomes positive", ("The surface becomes negative too, because the cloud is close", "Like charges repel. Where do the electrons in the ground go?"), ("Nothing, because the cloud doesn't touch the ground", "An electrostatic force is a field force. It acts over a distance.")),
                Ns9Steps.Move("The charges grow until the air can't hold them apart. What happens?", "electrons jump through the air to the ground: an electrical discharge, which is the lightning", "A large number of electrons jump through the air to the ground", ("Fire falls out of the cloud", "What you see is hot, glowing air. Something moved through it."), ("The cloud and the ground touch each other", "The cloud stays where it is. What can jump across a gap?")),
                Ns9Steps.Move("Where does the thunder come from?", "the lightning heats the air so quickly that the air expands with a bang: that is the thunder", "The lightning heats the air, and it expands very quickly with a bang", ("Two clouds bump into each other", "Clouds are only drops and ice. Two of them make no sound when they meet."), ("The electrons hit the ground hard", "Electrons are far too small to make that sound. Think of the hot air.")),
                Ns9Steps.Move("Why do you see the lightning before you hear the thunder?", "light travels much faster than sound", "Light travels much faster than sound", ("The lightning happens before the thunder", "They happen at the same time. What travels faster?"), ("Your eyes work faster than your ears", "The difference comes from the way through the air."))
            }, story.Picked + ".");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; bool rub = story.Index == 0; int d = steps.Done; t += dt;
            if (rub) Scene.Look(0, phone ? 1.95 : 1.75, 0, phone ? 9 : 8.6, 0, 5); else Scene.Look(0, phone ? 2.95 : 2.75, 0, phone ? 12 : 11.6, 0, 3);
            foreach (var s in rubbing) s.Visible = rub; foreach (var s in storm) s.Visible = !rub; foreach (var p in land) p.Visible = !rub;
            var plus = new List<V3>(); var minus = new List<V3>();
            if (rub)
            {
                double near = d >= 4 ? Math.Min(1, lift += dt * 0.7) : lift = 0; ruler.At = new V3(0, 1.75 - 0.7 * near, 0); double shake = d == 1 ? 0.9 * Math.Sin(t * 5) : 0; cloth.At = d >= 4 ? new V3(-1.1, 2.75, -0.05) : d <= 1 ? new V3(d == 1 ? shake : -1.1, d == 1 ? 1.95 : 2.75, -0.2) : new V3(-1.1, 2.75, -0.05);
                moved = d >= 2 ? Math.Min(1, moved + dt * 0.8) : 0;
                for (int i = 0; i < 8; i++) { double x = -1.55 + 0.44 * i; plus.Add(ruler.At + new V3(x, 0.1, -0.08)); minus.Add(ruler.At + new V3(x + 0.1, -0.12, -0.08)); }
                for (int i = 0; i < 6; i++) { var c = cloth.At + new V3(-0.3 + 0.32 * (i % 3), i < 3 ? 0.18 : -0.18, -0.22); plus.Add(c); var own = c + new V3(0.12, -0.12, 0); if (i < 2) { minus.Add(own); continue; } var to = ruler.At + new V3(-1.33 + 0.88 * (i - 2), 0.02, -0.09); minus.Add(V3.Lerp(own, to, moved)); }
                double up = d >= 5 ? Math.Min(1, jump += dt * 1.6) : jump = 0; bits.At = new V3(0, 0.12 + 0.6 * up, -0.02);
                if (d >= 4) for (int i = 0; i < 6; i++) { plus.Add(bits.At + new V3(-1.2 + 0.48 * i, 0.16, -0.1)); minus.Add(bits.At + new V3(-1.2 + 0.48 * i, -0.13, -0.1)); }
                a.Text = d < 3 ? "Ruler" : "Ruler: negative"; a.At = ruler.At + new V3(2.1, 0.45, -0.1); b.Text = d < 4 ? "Cloth" : "Cloth: positive"; b.At = cloth.At + new V3(1.45, 0.25, -0.1); bolt.Visible = glow.Visible = false;
            }
            else
            {
                split = d >= 2 ? Math.Min(1, split + dt * 0.6) : 0; ground = d >= 3 ? Math.Min(1, ground + dt * 0.6) : 0; double stir = d == 1 ? 0.12 : 0.03;
                for (int i = 0; i < 9; i++) { double x = -1.6 + 0.4 * i; var mix = new V3(x, 3.95 + 0.28 * (i % 3) + stir * Math.Sin(t * 6 + i), -1.9); plus.Add(V3.Lerp(mix, new V3(x, 4.75 + 0.1 * (i % 2), -1.9), split)); minus.Add(V3.Lerp(mix + new V3(0.2, 0.12, 0), new V3(x, 3.5 + 0.16 * (i % 2), -1.9), split)); }
                for (int i = 0; i < 9; i++) { double x = -2.4 + 0.6 * i; plus.Add(new V3(x, 0.12, -1)); minus.Add(new V3(x + 0.25, 0.12 - 0.42 * ground, -1)); }
                if (d >= 4) { flash += dt; if (flash > 2.6) flash = 0; } bolt.Visible = d >= 4 && flash < 0.45; glow.Visible = bolt.Visible && flash < 0.3;
                if (bolt.Visible && !struck) { struck = true; var path = new List<V3> { new V3(0.2, 3.5, -0.5) }; for (int i = 1; i <= 8; i++) path.Add(new V3(0.2 + 1.9 * i / 8 + (i == 8 ? 0 : 0.28 * (i % 2 == 0 ? -1 : 1)), 3.5 - 1.95 * i / 8, -0.2 + 0.1 * i)); bolt.Tube(path, 0.055, 6); glow.Tube(path, 0.16, 8); } else if (!bolt.Visible) struck = false;
                if (d >= 4 && flash < 0.5) for (int i = 0; i < minus.Count; i++) if (i < 9 && i % 2 == 0) minus[i] = new V3(0.2 + 1.9 * flash * 2, 3.5 - 1.95 * flash * 2, -1);
                a.Text = d < 2 ? "Thundercloud" : "Top: positive, bottom: negative"; a.At = new V3(0, 5.55, -0.6); b.Text = d < 3 ? "" : "Surface: positive"; b.At = new V3(0, 0.55, -1.2); b.Visible = d >= 3;
            }
            if (rub) b.Visible = true; Ns9Draw.Pluses(pos, plus, rub ? 0.17 : 0.24); Ns9Draw.Minuses(neg, minus, rub ? 0.17 : 0.24);
        }
        double lift, moved, jump, split, ground; bool struck;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("How lightning forms", 4, "Put the steps of a lightning strike in the right order.", "Rubbing, separation, a positive surface below, and then the discharge.", new[] { "Ice and water drops in the cloud rub against each other.", "Electrons gather at the bottom of the cloud.", "Electrons in the ground are pushed away, so the surface becomes positive.", "Electrons jump from the cloud to the ground.", "The hot air expands with a bang." }, "Protons fall from the cloud to the ground."));
            Questions.Add(Ns9Ask.Pick("Charged by rubbing", 2, "You rub a balloon on your hair and the balloon becomes negative. Explain why.", "Cause: electrons move from the hair to the balloon. Effect: the balloon has more electrons than protons.", "Electrons moved from your hair to the balloon, so the balloon has more electrons than protons", ("Protons moved from the balloon to your hair, so electrons are left over", "protons-move", Protons), ("Rubbing made new electrons on the balloon", "made-charge", "Charge is not made. It moves from one thing to the other."), ("Your hair is magnetic", "magnetic", "Hair is not magnetic. This is about charges.")));
            Questions.Add(Ns9Ask.Pick("Like charges", 1, "Two balloons were both rubbed with the same cloth. They hang close to each other. What happens?", "Both have the same kind of charge, and like charges repel.", "They move away from each other", ("They move towards each other", "like-attract", "They have the same charge."), ("They hang still", "nothing", "Charged things push or pull each other without touching.")));
            Questions.Add(Ns9Ask.Pick("A safe place", 2, "You are on a soccer field and a thunderstorm comes. What is the safest thing to do, and why?", "Lightning often strikes the highest point. In a house or a car, the current goes round you.", "Go into a building or a car, because lightning often strikes the tallest thing on open ground", ("Stand under a tall tree, because it keeps you dry", "tree", "A tall tree is the most likely thing to be struck."), ("Lie in the dam, because water is not metal", "water", "Water conducts electricity."), ("Run across the field with an umbrella", "umbrella", "Then you are the highest point, with metal in your hand.")));
            Questions.Add(Ns9Ask.Pick("The lightning conductor", 2, "How does a lightning conductor protect a building?", "It is a thick metal rod, higher than the building and joined to the ground. The charge takes the easy path.", "It gives the charge an easy path to the ground, past the building", ("It pushes the lightning back to the cloud", "push-back", "It can't stop lightning. It leads it away."), ("It is made of rubber, so lightning can't strike it", "insulator", "It is called a conductor. What is it made of?"), ("It stores the electricity for the building", "store", "The charge goes into the ground, and nobody uses it.")));
        }
    }
}
