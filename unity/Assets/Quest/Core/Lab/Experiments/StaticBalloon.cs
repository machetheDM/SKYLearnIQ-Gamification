using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, static electricity: rub, and only electrons move; a charged balloon sticks to a neutral wall; like charges repel; lightning. About 12 % of
    /// the November papers of 2022 to 2025, a third of it explanations (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class StaticBalloon : Experiment, IGrade8
    {
        public static readonly string[] Kinds = { "Rub and hold near a wall", "Two balls", "Lightning", "Explain" }, Pairs = { "Balloon with wool", "Glass with silk" }, Charges = { "Positive", "Neutral", "Negative" };
        /// <summary>How many rubs the object needs before it can hold on to the wall.</summary>
        public const int Holds = 4; const int N = 8, W = 15; const double Wall = 4.3;
        AtpForcesBoard board; LabChoice kind, pair, one, two; LabSlider rubs; Grade8Trail trail; Shape cloth, body, clothIn, bodyIn, wallIn, wall, strings, ground, cloud, bolt, plus, minus; readonly Shape[] ball = new Shape[2]; Sign title, clothName, bodyName, wallName, foot; readonly V3[] e = new V3[2 * N], w = new V3[W];
        double x = -1.2, y = 0.1, swing, charged, flash, clock; bool near; int scene, round, shownRubs;
        public Grade8Trail Trail => trail; bool Explaining => kind.Index == 3; int At => Explaining ? scene : kind.Index; bool Glass => pair.Index == 1; public bool Sticks => near && shownRubs >= Holds && x > 2.5; public double Swing => swing; public bool Struck { get; private set; }

        public override string Id => "static-balloon";
        public override string Title => "Static electricity: rub, stick and spark";
        public override string Topic => "Static electricity";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Show what moves when two objects are rubbed together, and explain why a charged balloon sticks to a neutral wall.";
        public override string[] Method => new[] { "Count the + and − charges on the balloon and on the wool. Both are neutral.", "Rub the balloon. Watch which charges move, and where they go.", "Hold the balloon near the wall. Look at the charges inside the wall.", "Choose Two balls, and try every pair of charges.", "Choose Lightning. Then choose Explain, and give the reasons." };
        public override string[] Safety => new[] { "Lightning kills. When you hear thunder, go inside a building or a car. Never stand under a tree or in open veld.", "Never touch the metal parts of a Van de Graaff generator without your teacher." };
        public override string Model => "Only a few charges are drawn. A real balloon has far more of them, and a rub moves only a tiny part of its electrons. On a damp day the charge leaks away, and the balloon doesn't stick.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board); title = board.Words("", 0, 3.3, 0.36); foot = board.Words("", 0, -3.45, 0.3, "475569");
            clothIn = pen.New("FDE68A", 0.02); bodyIn = pen.New("FBCFE8", 0.035); cloth = pen.New("B45309", 0.03); body = pen.New("BE185D", 0.045); wallIn = pen.New("E2E8F0", 0.02); Rect(wallIn, Wall, -3.1, 6.58, 2.7); wall = pen.New("475569", 0.03); Draw(wall, Box(Wall, -3.1, 6.58, 2.7), 0.1);
            strings = pen.New("64748B", 0.02); for (int i = 0; i < 2; i++) ball[i] = pen.Disc("CBD5E1", 0.75, 0, 0, 0.03); ground = pen.New("65A30D", 0.02); Rect(ground, -6.6, -3.1, 6.6, -2.5); cloud = pen.New("94A3B8", 0.02); var c = new List<V3>(); for (int i = 0; i <= 30; i++) { double a = Math.PI - Math.PI * i / 30; c.Add(new V3(-1 + 3.6 * Math.Cos(a), 1.2 + (1.35 + 0.16 * Math.Cos(i * 2.1)) * Math.Sin(a), 0)); } cloud.Fill(c, new V3(0, 0, -1)); bolt = pen.New("F59E0B", 0.05);
            plus = pen.New("DC2626", 0.06); minus = pen.New("1D4ED8", 0.065); clothName = board.Words("", -5.05, -2.0, 0.3, "475569"); bodyName = board.Words("", 0, 0, 0.3, "475569"); wallName = board.Words("wall", 5.45, 2.95, 0.3, "475569");
            kind = Choice("kind", "What to do", Kinds, () => { if (Explaining) New(); else Reset(); }); pair = Choice("pair", "Rub", Pairs, () => { rubs.Value = 0; Reset(); }); rubs = Slider("rubs", "Number of rubs", 0, N, 1, 0, "", () => { near = false; Tell(); }); pair.Visible = rubs.Visible = () => kind.Index == 0;
            Button("near", "Hold it near the wall", () => { near = true; Message = shownRubs == 0 && rubs.Value == 0 ? $"The {Body} is neutral. It does not stick to the wall. Rub it first." : rubs.Value < Holds ? "It has too little charge: the pull is too weak to hold it up. Rub it more." : Why; }, true).Visible = () => kind.Index == 0 && !near; Button("back", "Take it away from the wall", () => { near = false; Tell(); }).Visible = () => kind.Index == 0 && near;
            one = Choice("one", "Left ball", Charges, Tell); two = Choice("two", "Right ball", Charges, Tell); two.Index = 0; one.Visible = two.Visible = () => kind.Index == 1;
            Button("storm", "Let the storm build up", () => { charged = 0.01; Struck = false; Message = "Ice and water drops rub against each other in the cloud. The charges separate."; }, true).Visible = () => kind.Index == 2 && (charged == 0 || Struck);
            trail = new Grade8Trail(this, Random, () => Explaining, "Next one", New);
            Read("Charge", () => At == 0 ? (shownRubs == 0 ? "Neutral" : Glass ? $"{shownRubs} more +" : $"{shownRubs} more −") : At == 1 ? Result : Struck ? "Discharged" : charged > 0.05 ? "Building up" : "Neutral"); Reset(); Ask();
        }
        string Body => Glass ? "glass" : "balloon"; string Cloth => Glass ? "silk" : "wool";
        string Why => Glass ? "The electrons in the wall move towards the positive glass. Opposite charges are now close together, so it sticks." : "The electrons in the wall move away from the negative balloon. The positive charges are now closer to it, so it sticks.";
        static void Rect(Shape s, double x0, double y0, double x1, double y1) => s.Fill(new[] { new V3(x0, y0, 0), new V3(x0, y1, 0), new V3(x1, y1, 0), new V3(x1, y0, 0) }, new V3(0, 0, -1));
        int Sign(int i) => 1 - (i == 0 ? one : two).Index; public int Push => Sign(0) * Sign(1) > 0 ? 1 : Sign(0) == 0 && Sign(1) == 0 ? 0 : -1; string Result => Push > 0 ? "They repel" : Push < 0 ? "They attract" : "No force";

        void Reset() { near = Struck = false; charged = 0; x = -1.2; y = 0.1; if (kind.Index != 0) rubs.Value = 0; shownRubs = 0; for (int i = 0; i < 2 * N; i++) e[i] = Home(i); for (int i = 0; i < W; i++) w[i] = new V3(Wall + 0.72 + i % 3 * 0.6, 2.2 - i / 3 * 1.15, 0); Tell(); }
        void Tell()
        {
            int k = (int)rubs.Value; Message = kind.Index == 0 ? (k == 0 ? $"The {Body} and the {Cloth} are neutral: each has as many − as +. Rub them together." : Glass ? $"{k} electron{(k == 1 ? "" : "s")} moved from the glass to the silk. The glass is positive now." : $"{k} electron{(k == 1 ? "" : "s")} moved from the wool to the balloon. The balloon is negative now.")
                : kind.Index == 1 ? (Push > 0 ? "Like charges repel each other." : Push == 0 ? "Both are neutral. There is no force between them." : Sign(0) * Sign(1) < 0 ? "Opposite charges attract each other." : "A charged object attracts a neutral one, because the electrons in the neutral one shift.") : "The cloud and the ground are neutral. Let the storm build up.";
        }

        // ── Explain ──────────────────────────────────────────────────────────────────────

        public void New() => Make(round++ % 4);
        /// <summary>0 balloon and wool, 1 glass and silk, 2 two balls, 3 lightning.</summary>
        public void Make(int which)
        {
            trail.Clear(); scene = which < 2 ? 0 : which - 1; pair.Index = which == 1 ? 1 : 0; rubs.Value = 0; Reset();
            if (which < 2)
            {
                bool g = which == 1; string a = g ? "glass" : "balloon", b = g ? "silk" : "wool", from = g ? a : b, to = g ? b : a;
                trail.Add($"The {a} is rubbed with {b}. What moves from one to the other?", $"electrons move from the {from} to the {to}.", "Only electrons", ("Only protons", "Protons are held inside the nucleus. They can't move to the other object."), ("Electrons and protons", "Protons are held inside the nucleus. Only electrons can move.")).Then = () => rubs.Value = 6;
                trail.Add($"Look at the {a}. What is its charge now, and why?", g ? "the glass is positive, because it lost electrons." : "the balloon is negative, because it gained electrons.", g ? "Positive, because it lost electrons" : "Negative, because it gained electrons", g ? ("Positive, because it gained protons", "Protons never move. Count the electrons that are left.") : ("Negative, because it lost protons", "Protons never move. Count the electrons that came."), ("Neutral, because it was rubbed", "Count the + and the − charges. They are no longer equal."));
                trail.Add($"The {a} is held near a neutral wall. What do the electrons in the wall do?", g ? "opposite charges attract, so the electrons move towards the glass." : "like charges repel, so the electrons move away from the balloon.", g ? "They move towards the glass" : "They move away from the balloon", g ? ("They move away from the glass", "The glass is positive, and electrons are negative.") : ("They move towards the balloon", "The balloon is negative, and electrons are negative too."), ("They jump out of the wall", "They stay in the wall. They only shift a little.")).Then = () => near = true;
                trail.Add($"Why does the {a} stick to the wall?", "the opposite charges are closest to each other, and they attract.", "Opposite charges are close together and attract", ("The wall became charged by rubbing", "The wall is still neutral: no electron left it."), ("Like charges attract", "Like charges repel each other."));
            }
            else if (which == 2)
            {
                int a = Random.Next(2) * 2, b = Random.Next(2) * 2; one.Index = 1; two.Index = 1; bool like = a == b;
                trail.AddOrder($"The left ball is {Charges[a].ToLowerInvariant()} and the right ball is {Charges[b].ToLowerInvariant()}. What will they do?", like ? "like charges repel." : "opposite charges attract.", new[] { "Attract each other", "Repel each other", "Nothing" }, like ? 1 : 0, "Compare the two charges: are they the same or opposite?").Then = () => { one.Index = a; two.Index = b; };
                trail.Add($"The left ball is {Charges[a].ToLowerInvariant()}. What does that mean?", a == 0 ? "it has fewer electrons than protons." : "it has more electrons than protons.", a == 0 ? "It has fewer electrons than protons" : "It has more electrons than protons", a == 0 ? ("It has more electrons than protons", "Electrons are negative. What would more of them make?") : ("It has fewer electrons than protons", "Electrons are negative. What must be too many?"), ("It has no electrons at all", "It still has very many. Only the balance changed."));
                trail.AddOrder("Now the right ball is made neutral. What will they do?", "a charged object attracts a neutral one.", new[] { "Attract each other", "Repel each other", "Nothing" }, 0, "Remember the balloon and the wall: the wall was neutral.").Then = () => two.Index = 1;
            }
            else
            {
                trail.Add("How does a storm cloud get its charge?", "ice and water drops rub against each other, and the charges separate.", "Ice and water drops rub against each other", ("The sun charges it", "Think of the balloon. How did it get its charge?"), ("It takes electricity from power lines", "Clouds were charged long before there were power lines.")).Then = () => charged = Math.Max(charged, 0.01);
                trail.AddOrder("The bottom of the cloud is negative. What is the charge of the ground just below it?", "the electrons in the ground are pushed away, so the surface is positive.", new[] { "Positive", "Negative", "Neutral" }, 0, "It is the same as the balloon and the wall. What do the electrons in the ground do?");
                trail.Add("What is a lightning flash?", "the electrons jump through the air in one large spark: a discharge.", "A large spark: electrons jump through the air", ("Two clouds that hit each other", "Clouds are only drops and ice. They don't clap."), ("Fire that falls from the cloud", "It is hot and bright, but nothing burns in the cloud.")).Then = () => charged = Math.Max(charged, 1);
                trail.Add("You are outside and hear thunder. Where is the safest place?", "the charge runs through the outside of a building or a car to the ground.", "Inside a building or a car", ("Under the tallest tree", "Lightning often strikes the tallest thing."), ("In the middle of an open field", "There you are the tallest thing yourself."));
            }
            trail.Start();
        }

        // ── The scene ────────────────────────────────────────────────────────────────────

        /// <summary>The place of an electron: the first 8 belong to the object that is rubbed, the other 8 to the cloth.</summary>
        V3 Home(int i)
        {
            bool mine = i < N; int k = i % N; bool moved = k < shownRubs && mine == Glass;
            if (moved) mine = !mine; var c = mine ? new V3(x, y, 0) : new V3(-5.05, 0.1, 0); if (moved) { double a = 2 * Math.PI * k / N + 0.35; return c + (mine ? new V3(0.98 * Math.Cos(a), 1.12 * Math.Sin(a), 0) : new V3(0.95 * Math.Cos(a), 1.55 * Math.Sin(a), 0)); }
            return c + Seat(k) + new V3(0.24, 0, 0);
        }
        static V3 Seat(int k) => new V3(k % 2 == 0 ? -0.5 : 0.22, 0.66 - k / 2 * 0.44, 0);

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); clock += dt; int at = At; bool rub = at == 0, two2 = at == 1, storm = at == 2;
            foreach (var s in new[] { cloth, body, clothIn, bodyIn, wallIn, wall }) s.Visible = rub; foreach (var s in new[] { clothName, bodyName, wallName }) s.Visible = rub; strings.Visible = ball[0].Visible = ball[1].Visible = two2; ground.Visible = cloud.Visible = storm; bolt.Visible = storm && flash > 0;
            var p = new List<(V3, V3)>(); var m = new List<(V3, V3)>(); void Plus(double a, double b) { p.Add(Seg(a - 0.11, b, a + 0.11, b)); p.Add(Seg(a, b - 0.11, a, b + 0.11)); } void Minus(V3 v) => m.Add(Seg(v.X - 0.11, v.Y, v.X + 0.11, v.Y));
            title.Text = rub ? Pairs[pair.Index] : two2 ? "Two balls on strings" : "A storm cloud and the ground"; foot.Text = "";
            if (rub)
            {
                // while it is rubbed the object moves up and down the cloth, and one electron crosses at a time
                int want = (int)rubs.Value; if (shownRubs != want && dt > 0) { charged += dt; if (charged > 0.16) { charged = 0; shownRubs += Math.Sign(want - shownRubs); } } bool busy = shownRubs != want; bool hold = shownRubs >= Holds; double tx = near ? Wall - 1.12 : busy ? -2.95 : -1.2, ty = near ? (hold ? 0.1 : x > Wall - 1.5 ? -1.9 : 0.1) : busy ? 0.1 + 0.5 * Math.Sin(clock * 14) : 0.1; x = Ease(x, tx, 3.2, dt); y = Ease(y, ty, busy ? 9 : 2.6, dt);
                Rect(clothIn, -6.25, -1.65, -3.85, 1.85); Draw(cloth, Box(-6.25, -1.65, -3.85, 1.85), 0.08); var ring = new V3[32]; for (int i = 0; i < 32; i++) { double a = -2 * Math.PI * i / 32, c = Math.Cos(a), s = Math.Sin(a); ring[i] = Glass ? new V3(x + 1.08 * Math.Sign(c) * Math.Pow(Math.Abs(c), 0.35), y + 1.3 * Math.Sign(s) * Math.Pow(Math.Abs(s), 0.35), 0) : new V3(x + 1.1 * c, y + 1.28 * s, 0); }
                bodyIn.Colour = Glass ? "CFFAFE" : "FBCFE8"; body.Colour = Glass ? "0E7490" : "BE185D"; bodyIn.Fill(ring, new V3(0, 0, -1)); var edge = Enumerable.Range(0, 32).Select(i => (ring[i], ring[(i + 1) % 32])).ToList(); if (!Glass) { edge.Add(Seg(x, y - 1.28, x - 0.14, y - 1.5)); edge.Add(Seg(x, y - 1.28, x + 0.14, y - 1.5)); edge.Add(Seg(x - 0.14, y - 1.5, x + 0.14, y - 1.5)); } Draw(body, edge, 0.08);
                clothName.Text = Cloth; bodyName.Text = Body; var q = board.At(x, y + 1.62, 0.05); bodyName.At = q; for (int k = 0; k < N; k++) { var s = Seat(k); Plus(x + s.X, y + s.Y); Plus(-5.05 + s.X, 0.1 + s.Y); }
                for (int i = 0; i < 2 * N; i++) { var h = Home(i); e[i] = dt > 0 ? e[i] + (h - e[i]) * (1 - Math.Exp(-9 * dt)) : h; Minus(e[i]); }
                double pull = Math.Max(0, 1 - Math.Max(0, Wall - 1.1 - x) / 2.5) * shownRubs / N; for (int i = 0; i < W; i++) { double wx = Wall + 0.36 + i % 3 * 0.62, wy = 2.2 - i / 3 * 1.15, by = Math.Exp(-(wy - y) * (wy - y) / 2.2); Plus(wx, wy); var h = new V3(wx + 0.28 + (Glass ? -0.5 : 0.26) * pull * by, wy + (Glass ? 0.25 : 0) * pull * by, 0); w[i] = dt > 0 ? w[i] + (h - w[i]) * (1 - Math.Exp(-5 * dt)) : h; Minus(w[i]); }
                foot.Text = near && hold && x > Wall - 1.4 ? "It sticks: opposite charges are closest" : near && !hold && y < -1.2 ? "It slides down" : "";
            }
            else if (two2)
            {
                swing = Ease(swing, Push * 0.95, 2.2, dt); var l = new List<(V3, V3)> { Seg(-3, 2.6, 3, 2.6) };
                for (int i = 0; i < 2; i++)
                {
                    int side = i == 0 ? -1 : 1; double bx = side * (1.3 + (swing > 0 ? swing : swing * 0.5)), by = -0.9 + 0.12 * swing * swing; l.Add(Seg(side * 1.3, 2.6, bx, by + 0.7)); ball[i].At = board.At(bx, by, 0.03); ball[i].Colour = Sign(i) > 0 ? "FECACA" : Sign(i) < 0 ? "BFDBFE" : "E2E8F0";
                    int pl = Sign(i) >= 0 ? 4 : 2, mi = Sign(i) > 0 ? 2 : 4; double shift = Sign(i) == 0 && Push < 0 ? (Sign(1 - i) < 0 ? side * 0.16 : -side * 0.16) : 0; for (int k = 0; k < pl; k++) Plus(bx - 0.27 - shift, by + 0.42 - 0.28 * k); for (int k = 0; k < mi; k++) Minus(new V3(bx + 0.27 + (side > 0 || shift == 0 ? shift : shift), by + 0.42 - 0.28 * k, 0));
                }
                Draw(strings, l, 0.06); foot.Text = Result;
            }
            else
            {
                if (charged > 0 && !Struck && dt > 0) { charged = Math.Min(charged + dt * 0.3, Explaining && charged < 1 ? 0.95 : 1.01); if (charged >= 1) { Struck = true; flash = 0.9; if (!Explaining) Message = "The electrons jumped from the cloud to the ground in one large spark: a discharge. The cloud is neutral again."; } }
                flash = Math.Max(0, flash - dt); double apart = Struck && flash <= 0.3 ? 0 : Math.Min(1, charged); for (int k = 0; k < 8; k++)
                {
                    double cx = -3.45 + k * 0.7, up = 1.55 + 0.7 * apart * Math.Sqrt(Math.Max(0, 1 - Math.Pow((cx + 1) / 3.6, 2))); Plus(cx, up); Minus(new V3(cx + 0.26 * (1 - apart), 1.55 - 0.18 * apart, 0)); double gx = -4.1 + k * 0.9; Plus(gx, -2.68); Minus(new V3(gx + 0.3, -2.68 - 0.26 * apart, 0));
                }
                if (bolt.Visible) { var z = new[] { new V3(-1.6, 1.1, 0), new V3(-1.1, 0.2, 0), new V3(-1.7, -0.1, 0), new V3(-1.0, -1.2, 0), new V3(-1.5, -1.5, 0), new V3(-0.9, -2.5, 0) }; Draw(bolt, Enumerable.Range(0, 5).Select(i => (z[i], z[i + 1])), 0.16); }
                foot.Text = Struck ? "Discharge" : charged > 0.5 ? "The bottom of the cloud is negative, the ground below it is positive" : "";
            }
            foot.Visible = foot.Text != ""; Draw(plus, p, 0.055); Draw(minus, m, 0.06);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What moves", Marks = 2, Ask = "A plastic ruler is rubbed with a cloth and becomes negative. What happened?", Options = new[] { "Electrons moved from the cloth to the ruler", "Protons moved from the ruler to the cloth", "Electrons moved from the ruler to the cloth", "New electrons were made by the rubbing" }, Why = "Rubbing makes no charges. It moves electrons from one object to the other.",
                Slips = { new Slip { Option = 1, Code = "protons-move", Help = "Protons stay in the nucleus." }, new Slip { Option = 2, Code = "wrong-way", Help = "The ruler is negative. Did it gain or lose electrons?" }, new Slip { Option = 3, Code = "charge-made", Help = "Count all the electrons before and after the rubbing." } }
            });
            Questions.Add(new Question
            {
                Concept = "Forces between charges", Marks = 3, Ask = "Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Charges", "What they do" }, Rows = new[] { "Negative and negative | [0]", "Positive and negative | [1]", "Negative and neutral | [2]" }, All = new[] { new Gap("Repel", "Attract", "Nothing") { Help = "Try it with the two balls." }, new Gap("Attract", "Repel", "Nothing") { Help = "Try it with the two balls." }, new Gap("Attract", "Repel", "Nothing") { Help = "Think of the balloon and the wall." } } }, Why = "Like charges repel, opposite charges attract, and a charged object attracts a neutral one."
            });
            Questions.Add(new Question
            {
                Concept = "The neutral wall", Marks = 2, Ask = "A negative balloon sticks to a neutral wall. Is the wall still neutral?", Options = new[] { "Yes, its electrons only shifted inside the wall", "No, it became positive, because electrons left it", "No, it became negative, because electrons came from the balloon", "Yes, because nothing in the wall moved" }, Why = "The wall keeps all its electrons. They only move a little away from the balloon, and leave positive charges closest to it.",
                Slips = { new Slip { Option = 1, Code = "wall-charged", Help = "Count the charges in the wall. Did any leave?" }, new Slip { Option = 3, Code = "nothing-moved", Help = "Compare the electrons in the wall before and after." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lightning", Marks = 2, Ask = "Why do tall buildings have a metal lightning conductor?", Options = new[] { "It lets the charge run safely into the ground", "It pushes the clouds away", "It stores the electricity for the building", "It makes the lightning weaker" }, Why = "Metal conducts well. The charge takes this easy road and not the one through the building.",
                Slips = { new Slip { Option = 2, Code = "stores", Help = "The flash lasts less than a second, and the metal goes straight to the ground." } }
            });
        }
    }
}
