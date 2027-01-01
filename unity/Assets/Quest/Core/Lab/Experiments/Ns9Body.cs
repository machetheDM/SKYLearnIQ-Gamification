using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, systems in the human body: which system does what, which organs belong to it, and what can go wrong with it (see
    /// docs/natural-sciences-grade-9-plan.md). The organs light up in a see-through body.
    /// </summary>
    public class Ns9BodySystems : Experiment, IGrade9
    {
        public static readonly string[] Systems = { "Digestive system", "Circulatory system", "Respiratory system", "Musculoskeletal system", "Excretory system", "Nervous system" }; static readonly string[] Jobs = { "It breaks food down into small substances that the blood can take up", "It carries oxygen, food and waste round the body", "It takes in oxygen and gets rid of carbon dioxide", "It holds the body up, protects it and makes it move", "It takes waste out of the blood and makes urine", "It carries messages between the brain and all parts of the body" }, Organs = { "the stomach and the intestines", "the heart and the blood vessels", "the lungs and the windpipe", "the bones, joints and muscles", "the kidneys and the bladder", "the brain, the spinal cord and the nerves" }, Ills = { "Diarrhoea", "High blood pressure", "Asthma", "Arthritis, in which the joints are sore and swollen", "Kidney failure", "A stroke, or damage to the spinal cord" };
        static readonly string[] Colours = { "F59E0B", "DC2626", "60A5FA", "A89470", "A16207", "A855F7" }; LabChoice look; Ns9Steps steps; readonly List<Shape>[] parts = Enumerable.Range(0, 6).Select(_ => new List<Shape>()).ToArray(); int[] order; int shown = -1, solved; Sign name, organs; double t; Shape heart;

        public override string Id => "ns9-body-systems";
        public override string Title => "Six systems, one body";
        public override string Topic => "Systems in the human body";
        public override string Subject => "Life";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Match each system of the body with its job, its organs and a health problem.";
        public override string[] Method => new[] { "Read the job and choose the system. Its organs light up.", "Name its organs, and a problem that it can have.", "Afterwards, look at any system again.", "Cover the names and say the job of each system aloud." };
        public override string Model => "The organs are simplified, and some are left out, such as the liver. The seventh system, the reproductive system, has an activity of its own.";
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = ""; Shape Skin() => Scene.Shape("94A3B8", 0.22); var head = Skin().Ball(0.62, 24); head.At = new V3(0, 6.5, 0); head.Scale = new V3(0.85, 1.1, 0.9); Ns9Draw.Bag(Skin(), new[] { new V3(0, 5.95, 0), new V3(0, 5.5, 0), new V3(0, 4.9, 0), new V3(0, 4.0, 0), new V3(0, 3.1, 0), new V3(0, 2.5, 0) }, new[] { 0.24, 0.45, 0.95, 0.85, 0.72, 0.85, 0.5 }, 24);
            foreach (int s in new[] { -1, 1 }) { Ns9Draw.Bag(Skin(), new[] { new V3(0.95 * s, 5.3, 0), new V3(1.3 * s, 4.4, 0), new V3(1.5 * s, 3.4, 0), new V3(1.6 * s, 2.5, 0) }, new[] { 0.27, 0.25, 0.18, 0.15 }); Ns9Draw.Bag(Skin(), new[] { new V3(0.45 * s, 2.6, 0), new V3(0.5 * s, 1.4, 0), new V3(0.5 * s, 0.1, 0), new V3(0.5 * s, -1.0, 0) }, new[] { 0.42, 0.35, 0.24, 0.16 }); }
            Shape P(int i, double alpha = 1) { var x = Scene.Shape(Colours[i], alpha); parts[i].Add(x); return x; }
            // digestive
            P(0).Tubes(new[] { new[] { new V3(0, 6.1, -0.35), new V3(0, 5.2, -0.3), new V3(0.05, 4.35, -0.35) } }, 0.06); Ns9Draw.Bag(P(0), new[] { new V3(0.08, 4.3, -0.5), new V3(0.42, 4.1, -0.5), new V3(0.4, 3.8, -0.5), new V3(0.05, 3.65, -0.5) }, new[] { 0.1, 0.24, 0.24, 0.09 }); var gut = new List<V3>(); for (int i = 0; i < 6; i++) { double y = 3.45 - 0.14 * i; gut.Add(new V3(i % 2 == 0 ? -0.3 : 0.3, y, -0.6)); gut.Add(new V3(i % 2 == 0 ? 0.3 : -0.3, y - 0.03, -0.6)); } P(0).Tube(Ns9Draw.Smooth(gut.ToArray()), 0.06); P(0).Tube(Ns9Draw.Smooth(new V3(-0.5, 2.7, -0.55), new V3(-0.52, 3.5, -0.55), new V3(0, 3.58, -0.55), new V3(0.52, 3.5, -0.55), new V3(0.5, 2.7, -0.55), new V3(0.1, 2.5, -0.55), new V3(0, 2.25, -0.5)), 0.085);
            // circulatory
            heart = P(1); Ns9Draw.Bag(heart, new[] { new V3(-0.1, 0.2, 0), new V3(0.02, 0.05, 0), new V3(0.14, -0.25, 0) }, new[] { 0.14, 0.24, 0.05 }); heart.At = new V3(0.1, 4.75, -0.75); P(1).Tubes(new[] { new[] { new V3(0.08, 4.9, -0.6), new V3(0.05, 5.6, -0.5), new V3(0.2, 6.4, -0.5) }, new[] { new V3(0.08, 4.7, -0.5), new V3(0.1, 2.7, -0.5), new V3(0.5, 1.4, -0.4), new V3(0.5, -0.8, -0.25) }, new[] { new V3(0.1, 2.7, -0.5), new V3(-0.5, 1.4, -0.4), new V3(-0.5, -0.8, -0.25) }, new[] { new V3(0.1, 5.1, -0.5), new V3(0.95, 5.15, -0.35), new V3(1.45, 3.6, -0.25), new V3(1.6, 2.5, -0.2) }, new[] { new V3(0.1, 5.1, -0.5), new V3(-0.95, 5.15, -0.35), new V3(-1.45, 3.6, -0.25), new V3(-1.6, 2.5, -0.2) } }, 0.045);
            // respiratory
            P(2).Tubes(new[] { new[] { new V3(0, 6.2, -0.45), new V3(0, 5.3, -0.4) }, new[] { new V3(0, 5.3, -0.4), new V3(-0.35, 4.95, -0.4) }, new[] { new V3(0, 5.3, -0.4), new V3(0.35, 4.95, -0.4) } }, 0.07); foreach (int s in new[] { -1, 1 }) Ns9Draw.Bag(P(2, 0.9), new[] { new V3(0.3 * s, 5.35, -0.45), new V3(0.4 * s, 5.0, -0.45), new V3(0.47 * s, 4.5, -0.45), new V3(0.48 * s, 4.15, -0.45) }, new[] { 0.06, 0.25, 0.33, 0.12 });
            // bones
            P(3).Boxes(Enumerable.Range(0, 13).Select(i => Ns9Draw.Box(0, 5.6 - 0.24 * i, -0.3, 0.17, 0.18, 0.17)).Concat(new[] { Ns9Draw.Box(0, 2.5, -0.35, 1.0, 0.25, 0.25) }).ToArray()); var bones = new List<V3[]>(); foreach (int s in new[] { -1, 1 }) { bones.Add(new[] { new V3(0.95 * s, 5.2, -0.3), new V3(1.3 * s, 4.3, -0.3) }); bones.Add(new[] { new V3(1.33 * s, 4.15, -0.3), new V3(1.57 * s, 2.7, -0.25) }); bones.Add(new[] { new V3(0.45 * s, 2.5, -0.35), new V3(0.5 * s, 0.9, -0.35) }); bones.Add(new[] { new V3(0.5 * s, 0.7, -0.3), new V3(0.5 * s, -0.95, -0.25) }); bones.Add(new[] { new V3(0, 5.4, -0.4), new V3(0.9 * s, 5.3, -0.35) }); for (int i = 0; i < 4; i++) bones.Add(new[] { new V3(0, 5.05 - 0.28 * i, -0.3), new V3(0.5 * s, 5.1 - 0.28 * i, -0.45), new V3(0.66 * s, 4.95 - 0.28 * i, -0.55), new V3(0.15 * s, 4.75 - 0.28 * i, -0.8) }); } P(3).Tubes(bones, 0.055); var skull = P(3, 0.85).Ball(0.45, 20); skull.At = new V3(0, 6.55, -0.65); skull.Scale = new V3(0.9, 1.05, 0.5);
            // kidneys
            foreach (int s in new[] { -1, 1 }) { Ns9Draw.Bag(P(4), new[] { new V3(0.33 * s, 4.0, -0.5), new V3(0.44 * s, 3.8, -0.5), new V3(0.35 * s, 3.58, -0.5) }, new[] { 0.1, 0.17, 0.1 }); } P(4).Tubes(new[] { new[] { new V3(-0.33, 3.75, -0.5), new V3(-0.14, 3.2, -0.5), new V3(-0.1, 2.75, -0.5) }, new[] { new V3(0.33, 3.75, -0.5), new V3(0.14, 3.2, -0.5), new V3(0.1, 2.75, -0.5) } }, 0.035); var bladder = P(4).Ball(0.22, 18); bladder.At = new V3(0, 2.6, -0.55);
            // nerves
            var brain = P(5).Ball(0.42, 22); brain.At = new V3(0, 6.68, -0.4); brain.Scale = new V3(1, 0.85, 0.9); var nerves = new List<V3[]> { new[] { new V3(0, 6.4, -0.4), new V3(0, 2.7, -0.45) } }; foreach (int s in new[] { -1, 1 }) { nerves.Add(new[] { new V3(0, 5.3, -0.45), new V3(0.95 * s, 5.1, -0.35), new V3(1.58 * s, 2.5, -0.25) }); nerves.Add(new[] { new V3(0, 2.8, -0.45), new V3(0.48 * s, 2.2, -0.4), new V3(0.5 * s, -0.9, -0.25) }); for (int i = 0; i < 3; i++) nerves.Add(new[] { new V3(0, 4.6 - 0.5 * i, -0.45), new V3(0.55 * s, 4.35 - 0.5 * i, -0.45) }); } P(5).Tubes(nerves, 0.04);
            name = Scene.Label("", 0, 7.75, -0.5, 0.34, "7C2D12"); organs = Scene.Label("", 0, -1.55, -0.5, 0.25); order = Enumerable.Range(0, 6).OrderBy(_ => Random.Next()).ToArray();
            look = Choice("look", "Look again at", Systems, () => shown = look.Index); look.Visible = () => steps.Finished; steps = new Ns9Steps(this, Random) { End = () => { solved++; shown = look.Index = order[5]; return "All six systems. " + steps.Went; } }; Button("again", "Start again", Open).Visible = () => steps.Finished; Open(); Ask();
        }

        void Open()
        {
            shown = -1; steps.Begin(order.SelectMany((k, i) =>
            {
                int[] near = Enumerable.Range(0, 6).Where(x => x != k).OrderBy(_ => Random.Next()).Take(2).ToArray(); var which = Ns9Steps.Move(Jobs[k] + ". Which system is it?", $"{Ns9Draw.Low(Systems[k])}: {Organs[k]}", Systems[k], near.Select(x => (Systems[x], Systems[x] + ": " + Ns9Draw.Low(Jobs[x]) + ".")).ToArray()); which.Then = () => shown = k;
                return new[] { which, Ns9Steps.Move($"Which problem belongs to the {Ns9Draw.Low(Systems[k])}?", $"{Ns9Draw.Low(Ills[k])} is a problem of the {Ns9Draw.Low(Systems[k])}", Ills[k], near.Select(x => (Ills[x], $"That is a problem of the {Ns9Draw.Low(Systems[x])}.")).ToArray()) };
            }));
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; t += dt; Scene.Look(0, phone ? 3.2 : 3.1, 0, phone ? 19 : 17.8, 8 * Math.Sin(t * 0.35), 2); for (int i = 0; i < 6; i++) foreach (var p in parts[i]) p.Visible = shown == i; heart.Scale = V3.One * (1 + 0.08 * Math.Max(0, Math.Sin(t * 7))); name.Text = shown < 0 ? "Which system?" : Systems[shown]; organs.Visible = shown >= 0; if (shown >= 0) organs.Text = char.ToUpper(Organs[shown][0]) + Organs[shown].Substring(1);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Organs and systems", 4, "To which system does each organ belong?", "Kidneys: excretory. Lungs: respiratory. Spinal cord: nervous. Stomach: digestive.", new[] { "Organ", "System" }, new[] { "Kidney | [0]", "Lung | [1]", "Spinal cord | [2]", "Stomach | [3]" }, Ns9Ask.Gap("It takes waste out of the blood.", "Excretory", "Digestive", "Nervous"), Ns9Ask.Gap("Gases are exchanged there.", "Respiratory", "Circulatory", "Excretory"), Ns9Ask.Gap("It carries messages.", "Nervous", "Musculoskeletal", "Circulatory"), Ns9Ask.Gap("It breaks food down.", "Digestive", "Excretory", "Respiratory")));
            Questions.Add(Ns9Ask.Pick("Systems work together", 2, "Explain how the respiratory and the circulatory system work together.", "One system takes oxygen in, and the other carries it to the cells.", "The lungs take in oxygen, and the blood carries it to all the cells", ("The lungs pump the blood, and the heart takes in air", "turned", "The jobs have changed places."), ("Both break down food", "food", "That is the job of the digestive system."), ("They don't work together", "apart", "How does the oxygen get from the lungs to your toes?")));
            Questions.Add(Ns9Ask.Pick("Name the system", 1, "Which system protects the organs and lets the body move?", "Bones, joints and muscles.", "Musculoskeletal system", ("Nervous system", "nervous", "That system sends the messages to the muscles."), ("Circulatory system", "circulatory", "That system carries the blood."), ("Excretory system", "excretory", "That system removes waste.")));
        }
    }

    /// <summary>
    /// Grade 9, circulation and breathing: 24 % of the Term 1 marks (see docs/natural-sciences-grade-9-plan.md). The learner follows one
    /// breath of oxygen from the air to a muscle cell, and the carbon dioxide back out again, through both loops of the blood.
    /// </summary>
    public class Ns9OxygenJourney : Experiment, IGrade9
    {
        static readonly V3[] Round = { new V3(1.5, 0.7, 0), new V3(0, 0.55, 0), new V3(-1.5, 0.7, 0), new V3(-2.5, 1.5, 0), new V3(-2.3, 2.9, 0), new V3(-0.55, 3.35, 0), new V3(-0.6, 4.1, 0), new V3(-2.0, 4.6, 0), new V3(-2.1, 5.7, 0), new V3(0, 6.1, 0), new V3(2.1, 5.7, 0), new V3(2.0, 4.6, 0), new V3(0.6, 4.1, 0), new V3(0.55, 3.35, 0), new V3(2.3, 2.9, 0), new V3(2.5, 1.5, 0), new V3(1.5, 0.7, 0) };
        List<V3> path = new List<V3>(); Ns9Steps steps; Shape muscle, heartL, heartR, dome, pipe; readonly Shape[] lungs = new Shape[2]; readonly Sign[] names = new Sign[6]; readonly Shape[] leads = new Shape[6]; Sign gas; double t, where; int solved;

        public override string Id => "ns9-oxygen-journey";
        public override string Title => "The journey of one breath";
        public override string Topic => "Circulatory and respiratory systems";
        public override string Subject => "Life";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Follow oxygen from the air to a muscle cell, and carbon dioxide back out again.";
        public override string[] Method => new[] { "Answer each step. The bright ball moves on to the next place.", "Blue blood has little oxygen, and red blood has a lot.", "Count how often the blood goes through the heart in one full round.", "Tell the whole journey to a friend without looking." };
        public override string Model => "You look at the person from the front, so the left side of the heart is on the right of the picture. Blood with little oxygen is dark red in reality. It is drawn blue here, as in your books.";
        public override string[] DataSheet => new[] { "Respiration: glucose + oxygen → carbon dioxide + water, and energy is set free", "Arteries carry blood away from the heart, veins carry it back, and capillaries join them" };
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = ""; path = Ns9Draw.Smooth(Round); int n = path.Count; int A = 8 * 9, B = 8 * 1; Shape Line(string c, int from, int to) => Scene.Shape(c).Tube(path.Skip(from).Take(to - from + 1).ToList(), 0.11); Line("DC2626", A, n - 1); Line("DC2626", 0, B); Line("3B5FC0", B, A);
            foreach (int i in new[] { 0, 1 }) { int s = i * 2 - 1; lungs[i] = Scene.Shape("F9A8B4", 0.55); Ns9Draw.Bag(lungs[i], new[] { new V3(1.05 * s, 1.25, 0.1), new V3(1.35 * s, 0.7, 0.1), new V3(1.65 * s, -0.1, 0.1), new V3(1.75 * s, -0.8, 0.1), new V3(1.75 * s, -1.05, 0.1) }, new[] { 0.1, 0.6, 0.85, 0.8, 0.35 }); lungs[i].At = new V3(0, 5.9, 0.2); } pipe = Scene.Shape("93C5FD"); pipe.Tubes(new[] { new[] { new V3(0, 8.0, 0.1), new V3(0, 6.9, 0.1) }, new[] { new V3(0, 6.9, 0.1), new V3(-1.3, 6.2, 0.1) }, new[] { new V3(0, 6.9, 0.1), new V3(1.3, 6.2, 0.1) } }, 0.13);
            dome = Scene.Shape("B45309"); heartR = Scene.Shape("3B5FC0"); Ns9Draw.Bag(heartR, new[] { new V3(-0.48, 0.55, 0), new V3(-0.5, 0.1, 0), new V3(-0.2, -0.5, 0) }, new[] { 0.3, 0.45, 0.2 }); heartL = Scene.Shape("DC2626"); Ns9Draw.Bag(heartL, new[] { new V3(0.48, 0.55, 0), new V3(0.5, 0.1, 0), new V3(0.15, -0.6, 0) }, new[] { 0.32, 0.5, 0.2 }); heartL.At = heartR.At = new V3(0, 3.6, -0.15); muscle = Scene.Shape("E58A7B"); Ns9Draw.Bag(muscle, new[] { new V3(-2.0, 0, 0), new V3(-1.0, 0, 0), new V3(0, 0, 0), new V3(1.0, 0, 0), new V3(2.0, 0, 0) }, new[] { 0.12, 0.45, 0.62, 0.45, 0.12 }); muscle.At = new V3(0, 0.35, 0.3);
            V3[] at = { new V3(2.2, 7.7, -0.8), new V3(4.4, 6.2, -0.8), new V3(3.0, 3.8, -0.8), new V3(4.2, 2.2, -0.8), new V3(0, -0.65, -0.8), new V3(-4.0, 2.5, -0.8) }; V3[] to = { new V3(0.1, 7.6, -0.6), new V3(2.1, 5.8, -0.9), new V3(0.8, 3.7, -0.9), new V3(2.5, 1.9, -0.7), new V3(0, 0.1, -0.7), new V3(-2.5, 2.1, -0.7) }; string[] text = { "Nose and\nwindpipe", "Alveoli in\nthe lungs", "Left side of\nthe heart", "Arteries", "Muscle cells", "Veins, then the\nright side of\nthe heart" }; for (int i = 0; i < 6; i++) { names[i] = Scene.Label(text[i], at[i].X, at[i].Y, at[i].Z, 0.28); leads[i] = Scene.Shape("334155", 1, true).Strips(new[] { (at[i] + new V3(0, 0, 0.1), to[i]) }, 0.03, new V3(0, 0, -1)); } gas = Scene.Label("", 0, 0, 0, 0.26);
            steps = new Ns9Steps(this, Random) { End = () => { solved++; return "The blood goes through the heart twice in each round. " + steps.Went; } }; Button("again", "Start again", Open).Visible = () => steps.Finished; Open(); Ask();
        }

        void Open() { where = 0; steps.Begin(new[]
        {
            Ns9Steps.Move("You breathe in. What makes the air flow into the lungs?", "the diaphragm moves down and the ribs move up, so there is more space and the air flows in", "The diaphragm moves down and the chest becomes larger", ("The heart sucks the air in", "The heart pumps blood, not air."), ("The diaphragm moves up and the chest becomes smaller", "That pushes air out: breathing out.")),
            Ns9Steps.Move("The air goes down the windpipe and into millions of tiny air sacs. What are they called?", "the air sacs are the alveoli. Their walls are very thin and have many capillaries round them", "Alveoli", ("Arteries", "Arteries carry blood."), ("Kidneys", "Kidneys clean the blood.")),
            Ns9Steps.Move("How does the oxygen get into the blood?", "oxygen diffuses through the thin walls, from where there is more of it to where there is less", "It diffuses through the thin walls into the capillaries", ("The heart pumps it in", "The heart only pumps blood. Oxygen moves by itself from more to less."), ("It is swallowed", "That is the way for food.")),
            Ns9Steps.Move("The blood from the lungs is rich in oxygen. Where does it go first?", "it goes back to the left side of the heart", "To the left side of the heart", ("Straight to the muscles", "It needs a push first. Which organ pumps?"), ("To the right side of the heart", "That side gets the blood that comes back from the body.")),
            Ns9Steps.Move("The heart pumps this blood out to the body. Through which vessels?", "arteries have thick walls, because the pressure in them is high", "Arteries", ("Veins", "Veins bring blood back to the heart."), ("Nerves", "Nerves carry messages, not blood.")),
            Ns9Steps.Move("In the muscle cells, oxygen is used with glucose. What is this for?", "respiration sets energy free: glucose + oxygen → carbon dioxide + water", "To set energy free: respiration", ("To make food: photosynthesis", "Only plants do that, in chloroplasts."), ("To cool the muscle", "Respiration makes it warmer. What does a muscle need in order to move?")),
            Ns9Steps.Move("The cells give off carbon dioxide into the blood. How does it leave the body?", "veins bring the blood to the right side of the heart, which pumps it to the lungs, and there we breathe the carbon dioxide out", "Through the veins and the right side of the heart to the lungs, and out", ("Through the arteries to the kidneys", "Carbon dioxide is a gas. Where do we breathe out gases?"), ("It stays in the muscles", "Then it would become poisonous. The blood takes it away."))
        }); }
        /// <summary>Where the ball is after each step, along the round. Below zero it is still in the windpipe.</summary>
        static readonly double[] Stop = { -1, -0.7, -0.35, 0.5625, 0.8125, 0.92, 1.0625, 1.5625 };

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; int d = steps.Done; t += dt; Scene.Look(0, phone ? 3.7 : 3.6, 0, phone ? 20.5 : 19.5, 0, 2); double b = 0.5 + 0.5 * Math.Sin(t * 1.5), beat = 1 + 0.07 * Math.Max(0, Math.Sin(t * 7)); foreach (var l in lungs) l.Scale = V3.One * (0.94 + 0.1 * b); heartL.Scale = heartR.Scale = V3.One * beat; muscle.Scale = new V3(1 - 0.05 * b, 1 + 0.12 * b, 1);
            var arc = Enumerable.Range(0, 13).Select(i => { double x = -2.7 + 0.45 * i; return new V3(x, 4.55 + (0.45 - 0.35 * b) * (1 - x * x / 7.3), 0.9); }).ToList(); dome.Tube(arc, 0.07);
            double to = Stop[d]; where = dt == 0 ? to : where < to ? Math.Min(to, where + 0.16 * dt) : to < 0 && where > to + 0.01 && d == 0 ? to : where; if (d == 0) where = -1; int n = path.Count - 1; V3 At(double k) { k -= Math.Floor(k); double f = k * n; int i = (int)f; return path[i] + (path[Math.Min(n, i + 1)] - path[i]) * (f - i); }
            V3 ball = where < 0.5 && where < 0 ? where < -0.7 ? new V3(0, 8.1 - 4 * (where + 1), -0.2) : new V3(1.3 * (where + 0.7) / 0.35, 6.9 - 0.8 * (where + 0.7) / 0.35, -0.2) : At(Math.Max(0.5625, where) ); if (where >= 0 && where < 0.5625) where = 0.5625; bool waste = where > 1.08; if (d == 7 && where > 1.55) ball = new V3(0, 7.0 + (t * 0.5) % 1.2, -0.2);
            Scene.Dots.Clear(); for (int i = 0; i < 60; i++) { double k = (i / 60.0 + t * 0.03) % 1; var p = At(k); bool red = k < 1.0 / 16 || k > 9.0 / 16; Scene.Dots.Add(new Dot { At = p + new V3(0, 0, -0.14), Size = 0.07, Alpha = 1, Colour = red ? "FCA5A5" : "BFD3FF" }); } Scene.Dots.Add(new Dot { At = ball + new V3(0, 0, -0.5), Size = 0.2, Alpha = 1, Colour = waste ? "1F2937" : "FACC15", Bright = true });
            gas.Text = waste ? "carbon dioxide" : "oxygen"; gas.At = ball + new V3(0, 0.42, -0.9); int[] when = { 1, 2, 4, 5, 6, 7 }; for (int i = 0; i < 6; i++) names[i].Visible = leads[i].Visible = d >= when[i];
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("The way of oxygen", 4, "Put the way of oxygen in order.", "Windpipe, alveoli, left side of the heart, arteries, cells.", new[] { "Windpipe", "Alveoli", "Left side of the heart", "Artery", "Muscle cell" }, "Stomach"));
            Questions.Add(Ns9Ask.Table("Breathing in and out", 4, "What happens when we breathe?", "In: down and larger. Out: up and smaller.", new[] { "", "Breathing in", "Breathing out" }, new[] { "The diaphragm moves | [0] | [1]", "The space in the chest becomes | [2] | [3]" }, Ns9Ask.Gap("It makes room for air.", "down", "up"), Ns9Ask.Gap("It pushes the air out.", "up", "down"), Ns9Ask.Gap("More air needs more space.", "larger", "smaller"), Ns9Ask.Gap("The air is pushed out.", "smaller", "larger")));
            Questions.Add(Ns9Ask.Pick("Why alveoli work so well", 2, "How do the alveoli help oxygen to enter the blood quickly?", "Thin walls give a short way, and millions of sacs give a large surface.", "There are millions of them, so the surface is large, and their walls are very thin", ("They are thick and strong, so nothing leaks", "thick", "Oxygen has to get through the wall."), ("They pump the oxygen into the blood", "pump", "Oxygen diffuses. Nothing pumps it."), ("They are full of blood", "blood", "They are full of air. The blood is in the capillaries round them.")));
            Questions.Add(Ns9Ask.Table("Blood vessels", 3, "Which vessel is it?", "Arteries away, veins back, capillaries between.", new[] { "What it does", "Vessel" }, new[] { "Carries blood away from the heart | [0]", "Carries blood back to the heart | [1]", "Lets substances move into the cells | [2]" }, Ns9Ask.Gap("A for away.", "Artery", "Vein", "Capillary"), Ns9Ask.Gap("It has valves.", "Vein", "Artery", "Capillary"), Ns9Ask.Gap("Its wall is one cell thick.", "Capillary", "Artery", "Vein")));
            Questions.Add(Ns9Ask.Pick("Respiration in words", 2, "Which word equation is respiration?", "Glucose and oxygen go in, carbon dioxide and water come out.", "glucose + oxygen → carbon dioxide + water", ("carbon dioxide + water → glucose + oxygen", "photosynthesis", "That is photosynthesis, in plants."), ("oxygen → carbon dioxide", "no-glucose", "Carbon must come from somewhere: from glucose."), ("glucose + carbon dioxide → oxygen", "mixed", "We breathe oxygen in and carbon dioxide out.")));
        }
    }

    /// <summary>
    /// Grade 9, pulse and exercise: the investigation with a graph that Term 1 papers ask (see docs/natural-sciences-grade-9-plan.md). Two
    /// learners run from minute 2 to minute 7. The learner records both pulses and reads rest, top and recovery from the graph.
    /// </summary>
    public class Ns9HeartRate : Experiment, IGrade9
    {
        public static double Pulse(int who, double min) { double rest = who == 0 ? 62 : 78, top = who == 0 ? 138 : 170, up = who == 0 ? 1.1 : 1.3, down = who == 0 ? 1.3 : 2.6; double Run(double m) => rest + (top - rest) * (1 - Math.Exp(-m / up)); return min <= 2 ? rest : min <= 7 ? Run(min - 2) : rest + (Run(5) - rest) * Math.Exp(-(min - 7) / down); }
        LabSlider time; Ns9Steps steps; readonly Prop[] people = new Prop[2]; readonly Shape[] hearts = new Shape[2]; readonly Sign[] names = new Sign[2]; readonly double[] beat = new double[2]; Shape belts; Sign doing; double shown, stride;

        public override string Id => "ns9-heart-rate";
        public override string Title => "Exercise and the heart: read the graph";
        public override string Topic => "Circulatory and respiratory systems";
        public override string Subject => "Life";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find out how exercise changes the pulse, and what the graph says about how fit a person is.";
        public override string[] Method => new[] { "Two learners rest for 2 minutes, run for 5 minutes and then rest again.", "Record both pulses at minute 0. Move the time forward and record again, at least seven times.", "Record often between minute 7 and minute 12, when they recover.", "Read the graph, and answer the steps." };
        public override (string, string)[] Variables => new[] { ("Independent", "The time, with exercise from minute 2 to minute 7"), ("Dependent", "The pulse, in beats per minute"), ("Controlled", "The speed of running, the age of the learners and the temperature") };
        public override string[] Safety => new[] { "Anyone with a heart or chest problem should not take part. Stop if you feel dizzy.", "Wear shoes that don't slip, and drink water afterwards." };
        public override string Model => "The pulses are typical for 15-year-olds, and real ones jump up and down a little. A pulse at rest between 60 and 100 is normal.";
        public override string[] DataSheet => new[] { "To find your pulse, count the beats for 15 seconds and multiply by 4", "Recovery time: how long the pulse needs to go back to what it was at rest" };
        public Ns9Steps Steps => steps;

        protected override void Build()
        {
            belts = Scene.Shape("334155").Boxes(new[] { Ns9Draw.Box(-1.5, 0.12, 0, 2.4, 0.24, 1.0), Ns9Draw.Box(1.9, 0.12, 0, 2.4, 0.24, 1.0), Ns9Draw.Box(-0.4, 0.95, 0.3, 0.08, 1.7, 0.08), Ns9Draw.Box(3.0, 0.95, 0.3, 0.08, 1.7, 0.08), Ns9Draw.Box(-0.5, 1.8, 0, 0.3, 0.08, 0.8), Ns9Draw.Box(2.9, 1.8, 0, 0.3, 0.08, 0.8) });
            for (int i = 0; i < 2; i++) { people[i] = Scene.Add("Learner", i == 0 ? -1.6 : 1.8, 0.24, 0); people[i].Scale = 1.45; hearts[i] = Scene.Shape("DC2626", 1, true); Ns9Draw.Heart(hearts[i], 0.19); hearts[i].At = new V3(i == 0 ? -2.75 : 0.65, 2.45, -0.3); names[i] = Scene.Label("", i == 0 ? -1.6 : 1.8, 3.05, -0.3, 0.2); } doing = Scene.Label("", 0.15, 3.75, -0.3, 0.24, "7C2D12");
            time = Slider("time", "Minute", 0, 15, 0.5, 0, "min"); steps = new Ns9Steps(this, Random) { Open = () => Table.Rows.Count >= 7, End = () => "Now open the questions. " + steps.Went }; Read("Lerato", () => Num(Math.Round(Pulse(0, shown))) + " per min"); Read("Anele", () => Num(Math.Round(Pulse(1, shown))) + " per min"); Table.Columns = new[] { new Column("Time", "min", 1), new Column("Lerato", "beats/min", 0), new Column("Anele", "beats/min", 0) }; Table.Needed = 7; Table.MaxRows = 16;
            steps.Begin(new[]
            {
                Ns9Steps.Move("You count 21 beats in 15 seconds. What is the pulse in beats per minute?", "there are 4 times 15 seconds in a minute: 21 × 4 = 84", "84", ("21", "That is for 15 seconds only. How many times 15 seconds are in a minute?"), ("315", "You multiplied by 15. A minute has 4 times 15 seconds.")),
                Ns9Steps.Move("What happens to the pulse when the running begins?", "the pulse increases quickly and then levels off", "It increases", ("It decreases", "Compare minute 2 with minute 5 in your table."), ("It stays the same", "Look at the graph between minute 2 and minute 7.")),
                Ns9Steps.Move("Why does the heart beat faster when we run?", "the muscles need more energy, so the blood has to bring oxygen and glucose faster, and take carbon dioxide away", "The muscles need more oxygen and glucose, so the blood must flow faster", ("The heart wants to rest", "It is working harder. What do the muscles need?"), ("The blood is used up by the muscles", "Blood is not used up. It goes round.")),
                Ns9Steps.Move("Who is fitter, and how can you see it?", "Lerato's pulse is lower at rest and returns to it sooner. A trained heart pumps more blood with each beat", "Lerato: a lower pulse at rest, and a shorter recovery time", ("Anele: a higher pulse means a stronger heart", "A strong heart needs fewer beats for the same work."), ("You can't tell from the graph", "Compare the pulses at minute 0 and at minute 10."))
            });
            Message = "Record both pulses at rest, at minute 0. Then move the time forward."; Ask();
        }

        protected override Cell[] Measure()
        {
            if (Math.Abs(shown - time.Value) > 0.01) { Message = "Wait until the clock reaches the time."; return null; } if (Table.Numbers("Time").Any(v => Math.Abs(v - shown) < 0.01)) { Message = "You have this time. Move the time forward."; return null; } Message = Table.Rows.Count == 6 ? "Recorded. " + steps.Now?.Ask : Table.Rows.Count < 6 ? "Recorded. Move the time forward." : "Recorded."; return new Cell[] { shown, Math.Round(Pulse(0, shown)), Math.Round(Pulse(1, shown)) };
        }
        public override Graph Graph()
        {
            var g = new Graph { Title = "Pulse against time", X = "Time (min)", Y = "Pulse (beats per minute)", MinX = 0, MaxX = 15, MinY = 40, MaxY = 180 }; var x = Table.Numbers("Time"); foreach (var (who, colour) in new[] { ("Lerato", "2563EB"), ("Anele", "DC2626") }) { var p = x.Zip(Table.Numbers(who), (a, b) => (a, b)).OrderBy(q => q.a).ToList(); g.Series.Add(new Series { Name = who, Colour = colour, Points = p }); g.Series.Add(new Series { Colour = colour, Points = p, Line = true }); } return g;
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0.15, 1.95, 0, phone ? 11 : 10, 0, 6); shown = dt == 0 ? time.Value : shown < time.Value ? Math.Min(time.Value, shown + 1.5 * dt) : Math.Max(time.Value, shown - 6 * dt); bool run = shown > 2 && shown < 7; stride += run ? dt * 9 : 0; doing.Text = run ? "Running" : shown <= 2 ? "Resting" : "Recovering";
            for (int i = 0; i < 2; i++)
            {
                double p = Pulse(i, shown); beat[i] += dt * p / 60; double k = beat[i] - Math.Floor(beat[i]); hearts[i].Scale = V3.One * (1 + 0.35 * Math.Exp(-k * 7)); names[i].Text = (i == 0 ? "Lerato, who trains often: " : "Anele, who never trains: ") + Num(Math.Round(p)); names[i].Text = Ns9Steps.Wrap(names[i].Text, 20); double a = run ? 34 * Math.Sin(stride + i) : 0; var q = people[i]; q.At = new V3(q.At.X, 0.24 + (run ? 0.06 * Math.Abs(Math.Sin(stride + i)) : 0), 0); Swing(q, a);
            }
        }
        /// <summary>Turns the legs about the hip and the arms about the shoulder.</summary>
        static void Swing(Prop q, double a)
        {
            void Turn(string part, double angle, double pivot) { double r = angle * Math.PI / 180; q[part].Turn = new V3(0, 0, angle); q[part].Move = new V3(pivot * Math.Sin(r), pivot * (1 - Math.Cos(r)), 0); }
            foreach (var (s, k) in new[] { ("L", 1.0), ("R", -1.0) }) { Turn("Thigh" + s, a * k, 0.92); Turn("Shin" + s, a * k, 0.92); Turn("Foot" + s, a * k, 0.92); Turn("Arm" + s, -a * k, 1.36); Turn("Hand" + s, -a * k, 1.36); }
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("The variables", 3, "Name the variables of this investigation.", "Time with exercise; the pulse; the running speed.", new[] { "Variable", "In this investigation" }, new[] { "Independent | [0]", "Dependent | [1]", "Controlled | [2]" }, Ns9Ask.Gap("It is on the x-axis.", "The time", "The pulse", "The running speed"), Ns9Ask.Gap("It is on the y-axis.", "The pulse", "The time", "The running speed"), Ns9Ask.Gap("It was the same for both learners.", "The running speed", "The pulse", "The time")));
            Questions.Add(Ns9Ask.Number("From 15 seconds to a minute", 1, "Sipho counts 19 beats in 15 seconds. What is the pulse in beats per minute?", 76, "beats per minute", new[] { "60 ÷ 15 = 4", "19 × 4 = 76" }, (19, "raw", "That is for 15 seconds. Multiply by 4."), (285, "times-15", "Multiply by 4, not by 15.")));
            Questions.Add(Ns9Ask.Pick("Writing a conclusion", 2, "Which conclusion fits the graph?", "It names exercise and pulse, and the direction of the change.", "Exercise increases the pulse, and rest afterwards brings it down again", ("Exercise decreases the pulse", "inverse", "Look at the minutes of running."), ("The pulse was 138", "reading", "That is one reading. A conclusion says how one variable changes with the other."), ("Running is healthy", "opinion", "That may be true, but the graph doesn't show it.")));
            Questions.Add(Ns9Ask.Pick("Recovery", 2, "Two runners have the same top pulse. After the run, one needs 2 minutes to recover and the other 8 minutes. What does this show?", "A short recovery time shows that the heart and lungs work well.", "The one with the short recovery time is fitter", ("The one with the long recovery time is fitter", "turned", "A fit heart returns to rest soon."), ("The one with the long recovery time ran faster", "speed", "Nothing was said about the speed."), ("Recovery has nothing to do with being fit", "none", "Compare Lerato and Anele.")));
            Questions.Add(Ns9Ask.Pick("Breathing too", 2, "Why do we also breathe faster while we run?", "More respiration needs more oxygen and makes more carbon dioxide.", "The cells need more oxygen, and more carbon dioxide has to leave the body", ("The air is thinner when we run", "air", "The air is the same. What do the cells do?"), ("The lungs become smaller", "lungs", "They take in more air, not less."), ("To make the heart slow down", "heart", "The heart beats faster at the same time.")));
        }
    }
}
