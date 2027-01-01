using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the particle model: expansion and contraction (the ball and ring), and the pressure of a gas (the tin whose lid pops off). In TIMSS 2019
    /// one Grade 9 learner in five knew that heated particles move further apart and do not grow (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class ExpansionPressure : Experiment, IGrade8
    {
        public static readonly string[] Kinds = { "Ball and ring", "Gas in a tin", "Explain" };
        /// <summary>The ball no longer fits above this temperature, and the lid flies off above this pressure, compared with 12 particles at 20 °C.</summary>
        public const double Tight = 180, Pops = 1.25; public static double Pressure(double particles, double t) => particles / 12 * (t + 273) / 293;
        const int Most = 24; const double R = 0.16, X0 = -5.6, X1 = -1.4, Y0 = -3.0, Y1 = 0.9;
        readonly V3[] at = new V3[Most], v = new V3[Most]; readonly Random shake = new Random(3); AtpForcesBoard board; LabChoice kind; LabSlider heat, gas; Grade8Trail trail; Shape ring, chain, tin, lid, ball, flame, lens; Sign title, left, say, big; readonly Sign[] note = new Sign[2];
        double shown = 20, drop, up, clock; bool lower, popped, tinNow; int round, many = 12; double hot = 20, hits, rate;
        public Grade8Trail Trail => trail; bool Explaining => kind.Index == 2; bool Tin => kind.Index == 1 || Explaining && tinNow; public bool Popped => popped; public bool Through => drop > 0.95; public double Now => Pressure(many, shown);

        public override string Id => "expansion-pressure";
        public override string Title => "Expansion and gas pressure: ball, ring and tin";
        public override string Topic => "Particle model of matter";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use the particle model to explain why things expand when they are heated, and why a gas presses on its container.";
        public override string[] Method => new[] { "Lower the cold ball through the ring. Lift it, heat it, and try again.", "Look at the particles in the magnifying glass. What changes, and what does not?", "Choose Gas in a tin. Heat the closed tin slowly and read the pressure.", "Put more gas in, and heat it again. Record when the lid flies off.", "Choose Explain, and give every step of the reason." };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature"), ("Dependent", "The size of the ball, or the pressure of the gas"), ("Controlled", "The ring, or the tin and the amount of gas") };
        public override string[] Safety => new[] { "Never heat a closed tin yourself: it can burst. Your teacher can show it behind a screen.", "The ball stays hot for a long time. Hold it only by its handle." };
        public override string Model => "The expansion is drawn much larger than it is: a real iron ball grows by less than one part in a hundred. The lid of this tin is loose, and flies off at 1,25 times the pressure outside. Air outside also presses on the tin, but is not drawn.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board); title = board.Words("", 0, 3.3, 0.36);
            ring = pen.New("475569", 0.06); var l = new List<(V3, V3)> { Seg(-5.9, -0.9, -4.45, -0.9), Seg(-2.55, -0.9, -2.0, -0.9), Seg(-5.9, -0.9, -5.9, -3.2), Seg(-6.4, -3.2, -2.2, -3.2) }; Draw(ring, l, 0.2);
            chain = pen.New("64748B", 0.03); ball = pen.New("B45309", 0.05); tin = pen.New("334155", 0.05); lid = pen.New("0F766E", 0.06); flame = pen.New("F97316", 0.03); lens = pen.New("334155", 0.05); Draw(lens, Ring(3.4, -0.2, 2.35, 44), 0.1);
            left = board.Words("", -3.5, 2.6, 0.32, "475569"); say = board.Words("", 3.4, 2.55, 0.3, "475569"); big = board.Words("", 3.4, 1.4, 0.56, "1D4ED8"); for (int i = 0; i < 2; i++) note[i] = board.Words("", 3.4, 0.3 - i * 0.7, 0.32);
            kind = Choice("kind", "What to do", Kinds, () => { if (Explaining) New(); else Reset(); }); heat = Slider("heat", "Temperature", 20, 400, 10, 20, "°C", () => { hot = heat.Value; lower = false; Tell(); }); gas = Slider("gas", "Particles of gas", 12, 24, 2, 12, "", () => { many = (int)gas.Value; Tell(); });
            heat.Visible = () => !Explaining && !(Tin && popped); gas.Visible = () => kind.Index == 1 && !popped;
            Button("lower", "Lower the ball", () => { lower = true; Message = hot <= Tight ? "The ball passes through the ring." : "The ball has expanded. It rests on the ring and can't pass."; }, true).Visible = () => kind.Index == 0 && !lower; Button("raise", "Lift the ball", () => { lower = false; Tell(); }).Visible = () => kind.Index == 0 && lower;
            Button("lid", "Put the lid back", Reset, true).Visible = () => kind.Index == 1 && popped;
            trail = new Grade8Trail(this, Random, () => Explaining, "Next one", New); Read("Temperature", () => Num(Math.Round(shown), 0) + " °C"); Read("Pressure", () => !Tin ? "–" : popped ? "1,0 ×" : Num(Now, 2) + " ×");
            Table.Columns = new[] { new Column("Test"), new Column("Temperature", "°C", 0), new Column("Result") }; Table.Needed = 4; Table.MaxRows = 10; Reset(); Ask();
        }

        void Reset() { popped = lower = false; up = drop = 0; hot = heat.Value = shown = 20; gas.Value = many = 12; Fillup(); Tell(); }
        void Fillup() { for (int i = 0; i < Most; i++) { at[i] = new V3(X0 + 0.5 + i % 6 * 0.62, Y0 + 0.5 + i / 6 * 0.9, 0); double w = shake.NextDouble() * 7; v[i] = new V3(Math.Cos(w), Math.Sin(w), 0) * 2; } }
        void Tell() => Message = Tin ? (hot > 20 || many > 12 ? "The particles hit the walls more often, and harder when it is hot. That raises the pressure." : "The particles hit the walls all the time. That is the pressure of the gas. Heat it, or put more gas in.") : hot > 20 ? "The particles move faster and further apart. Each particle stays the same size. Does the ball still fit?" : "The ball is cold. Lower it through the ring.";

        // ── Explain ──────────────────────────────────────────────────────────────────────

        public void New() => Make(round++ % 4);
        /// <summary>0 heats the ball, 1 cools it again, 2 heats the tin, 3 pumps more gas in.</summary>
        public void Make(int which)
        {
            trail.Clear(); tinNow = which > 1; popped = lower = false; up = drop = 0; many = 12; shown = hot = which == 1 ? 350 : 20; Fillup();
            string[] size = { "Each particle gets larger", "Each particle stays the same size", "Each particle gets smaller" };
            if (which < 2)
            {
                bool heats = which == 0;
                trail.AddOrder(heats ? "The ball is heated. What happens to its particles first?" : "The hot ball is cooled. What happens to its particles first?", heats ? "they gain energy and vibrate faster." : "they lose energy and vibrate slower.", new[] { "They gain energy and vibrate faster", "They lose energy and vibrate slower" }, heats ? 0 : 1, heats ? "Heating gives energy to the particles." : "Cooling takes energy away from the particles.").Then = () => hot = heats ? 350 : 20;
                trail.AddOrder("What happens to the spaces between the particles?", heats ? "the particles move further apart." : "the particles move closer together.", new[] { "They get larger", "They get smaller", "They stay the same" }, heats ? 0 : 1, "Look through the magnifying glass, and compare the distance between two particles.");
                trail.AddOrder("What happens to the particles themselves?", "each particle stays the same size. Only the spaces change.", size, 1, "Look at one ball in the magnifying glass. Only the distance to its neighbours changes.");
                trail.AddOrder("So what happens to the iron ball?", heats ? "it expands." : "it contracts.", new[] { "It expands", "It contracts", "It melts" }, heats ? 0 : 1, heats ? "The particles are further apart, so the ball takes up more space." : "The particles are closer together, so the ball takes up less space.");
                trail.AddOrder("Will it pass through the ring?", heats ? "it is too large now, so it rests on the ring." : "it fits again and passes through.", new[] { "Yes", "No" }, heats ? 1 : 0, "Compare the ball with the hole in the ring.").Then = () => lower = true;
                if (heats) trail.Add("Why are small gaps left between the rails of a railway line?", "on a hot day the rails expand into the gaps and don't bend.", "The rails expand on hot days and need the space", ("The rails shrink on hot days", "Metals expand when they are heated."), ("The gaps let the rain water out", "Think of what the sun does to a long piece of steel."));
                else trail.Add("Power lines hang lower in summer than in winter. Why?", "the warm wires expand and become longer.", "The wires expand in the heat and get longer", ("The wires become heavier", "The number of particles stays the same, so the mass does too."), ("The air presses on them", "Think of what the sun does to a long metal wire."));
            }
            else
            {
                bool heats = which == 2; trail.Add("What causes the pressure inside the tin?", "the particles hit the walls of the tin, and that is the pressure.", "The particles hit the walls of the tin", ("The particles hit each other", "They do, but that does not push the tin. What pushes its walls?"), ("The mass of the lid", "The gas itself pushes on all the walls."));
                trail.AddOrder(heats ? "The closed tin is heated. What happens to the particles?" : "More gas is pumped in. What happens to the number of particles?", heats ? "they gain energy and move faster." : "there are more particles in the same space.", heats ? new[] { "They move faster", "They move slower", "They get larger" } : new[] { "There are more particles in the same space", "There are fewer particles", "The number stays the same" }, 0, heats ? "Heating gives energy to the particles. They don't grow." : "Each push of the pump adds particles.").Then = () => { if (heats) hot = 80; else many = 14; };
                trail.AddOrder("How often do they hit the walls now?", heats ? "they hit the walls more often and harder." : "they hit the walls more often.", new[] { "More often", "Less often", "Just as often" }, 0, heats ? "Faster particles reach the walls sooner." : "Twice as many particles would hit the walls twice as often.");
                trail.AddOrder("What happens to the pressure?", "the pressure rises.", new[] { "It rises", "It falls", "It stays the same" }, 0, "More hits on the walls mean more pressure.").Then = () => { if (heats) hot = 120; else many = 18; };
                trail.Add("What happened to the lid?", "the pressure inside became larger than the lid could hold.", "The pressure inside pushed it off", ("The heat made it lighter", "Heating does not change the mass of the lid."), ("The tin became smaller", "The tin stayed as it was. What changed inside it?"));
            }
            trail.Start();
        }

        // ── The scene ────────────────────────────────────────────────────────────────────

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); clock += dt; shown = Math.Abs(shown - hot) < 1 ? hot : Ease(shown, hot, 1.8, dt); Scene.Dots.Clear(); bool t = Tin;
            foreach (var s in new[] { ring, chain, ball, lens }) s.Visible = !t; foreach (var s in new[] { tin, lid }) s.Visible = t; flame.Visible = shown > 25 && (t || !lower);
            title.Text = t ? "A closed tin of gas" : "An iron ball and a ring"; say.Text = t ? "Pressure inside" : "Particles of the ball, seen up close"; big.Visible = t; note[0].Visible = note[1].Visible = t;
            double warm = (shown - 20) / 380, fire = 0.35 + 0.5 * warm + 0.06 * Math.Sin(clock * 17); double fy = t ? -3.62 : -3.1, fx = -3.5; if (flame.Visible) flame.Fill(new[] { new V3(fx - 0.3, fy, 0), new V3(fx - 0.22, fy + fire * 0.5, 0), new V3(fx, fy + fire, 0), new V3(fx + 0.22, fy + fire * 0.5, 0), new V3(fx + 0.3, fy, 0) }, new V3(0, 0, -1));
            if (!t)
            {
                bool fits = shown <= Tight + 1; double r = 0.86 + 0.28 * warm, rest = -0.9 + Math.Sqrt(Math.Max(0, r * r - 0.95 * 0.95)) + 0.06; drop = Ease(drop, lower ? 1 : 0, 2.6, dt); if (lower && drop > 0.97) drop = 1; double low = fits ? -2.05 : Math.Max(rest, -0.3), y = 1.35 + (low - 1.35) * drop;
                ball.Colour = Mix("64748B", "EF4444", Math.Min(1, warm * 1.1)); var p = new V3[33]; for (int i = 0; i < 33; i++) { double w = -2 * Math.PI * i / 32; p[i] = new V3(-3.5 + r * Math.Cos(w), y + r * Math.Sin(w), 0); } ball.Fill(p.Take(32).ToArray(), new V3(0, 0, -1)); Draw(chain, new[] { Seg(-3.5, y + r, -3.5, 2.25) }, 0.08);
                left.Text = drop < 0.5 ? "" : fits ? "It passes" : "It is too large"; left.Visible = left.Text != "";
                double gap = 0.62 + 0.2 * warm, amp = 0.02 + 0.06 * warm; for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++) { double x = gap * i, yy = gap * j; if (x * x + yy * yy > 2.02 * 2.02) continue; Scene.Dots.Add(new Dot { At = board.At(3.4 + x + amp * Math.Sin(clock * 21 + i * 5 + j), -0.2 + yy + amp * Math.Cos(clock * 24 + j * 7 + i), 0.15), Size = 0.27, Alpha = 1, Colour = "D97706" }); }
                return;
            }
            if (!popped && Now > Pops) { popped = true; if (!Explaining) Message = $"The lid flew off at {Num(Math.Round(shown), 0)} °C. The pressure inside was larger than the lid could hold."; }
            up = popped ? Math.Min(1, up + dt * 2.2) : 0; var b = new List<(V3, V3)> { Seg(X0, Y1, X0, Y0), Seg(X0, Y0, X1, Y0), Seg(X1, Y0, X1, Y1) }; Draw(tin, b, 0.14); V3 L = new V3(X0 - 0.15, Y1 + 0.07, 0), M = new V3(X1 + 0.15, Y1 + 0.07, 0); double ly = 1.25 * Math.Sin(Math.PI / 2 * up), tip = 0.5 * up; L += new V3(0, ly - tip, 0); M += new V3(0, ly + tip, 0); Draw(lid, new[] { (L, M) }, 0.2);
            left.Visible = false; double pace = 2.2 * Math.Sqrt((shown + 273) / 293) * (1 + 1.5 * warm); dt = Math.Min(dt, 0.05);
            for (int i = 0; i < many; i++)
            {
                if (dt > 0)
                {
                    v[i] = v[i].Unit * pace * (0.8 + 0.4 * (i % 5) / 4.0); var q = at[i] + v[i] * dt; double roof = popped ? 3.4 : Y1 - R; if (q.X < X0 + R || q.X > X1 - R) { if (q.Y < Y1) { v[i] = new V3(-v[i].X, v[i].Y, 0); hits++; } else if (q.X < X0 - 0.6 || q.X > X1 + 0.6) v[i] = new V3(-v[i].X, v[i].Y, 0); } if (q.Y < Y0 + R || q.Y > roof) { v[i] = new V3(v[i].X, -v[i].Y, 0); hits++; }
                    bool inside = q.Y < Y1; at[i] = new V3(Math.Max((inside ? X0 : X0 - 0.6) + R, Math.Min((inside ? X1 : X1 + 0.6) - R, q.X)), Math.Max(Y0 + R, Math.Min(roof, q.Y)), 0);
                }
                Scene.Dots.Add(new Dot { At = board.At(at[i].X, at[i].Y, 0.15), Size = R, Alpha = 1, Colour = Mix("2563EB", "DC2626", Math.Min(1, warm * 3)) });
            }
            if (dt > 0) { rate = Ease(rate, hits / dt, 0.8, dt); hits = 0; }
            big.Text = popped ? "The lid is off" : Num(Now, 2) + " times"; big.Colour = popped ? "B45309" : "1D4ED8"; note[0].Text = popped ? "The gas is at the pressure outside" : "the pressure outside"; note[1].Text = popped ? "" : $"about {Num(Math.Round(rate / 5) * 5, 0)} hits on the walls each second"; note[1].Visible = !popped;
        }

        protected override Cell[] Measure()
        {
            if (Explaining) { Message = "Choose Ball and ring, or Gas in a tin, to record."; return null; }
            if (!Tin) { if (!lower) { Message = "Lower the ball first."; return null; } return Once("Ball and ring", hot <= Tight ? "Passes" : "Too large"); }
            return Once($"Tin, {many} particles", popped ? "Lid flies off" : "Lid stays on");
        }
        Cell[] Once(string test, string result) { if (Table.Rows.Any(r => r[0].Text == test && r[1].Number == hot)) { Message = "You already have this row. Change the temperature."; return null; } Message = "Recorded."; return new Cell[] { test, hot, result }; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Why it expands", Marks = 3, Ask = "Why does a metal ball expand when it is heated? Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Step", "What happens" }, Rows = new[] { "1. Energy | The particles [0]", "2. Spaces | The spaces [1]", "3. Particles | Each particle [2]" }, All = new[] { new Gap("gain energy and vibrate faster", "lose energy and vibrate slower") { Help = "Heating gives energy." }, new Gap("get larger", "get smaller", "stay the same") { Help = "Look through the magnifying glass." }, new Gap("stays the same size", "gets larger", "melts") { Help = "Look at one particle while the ball is heated." } } }, Why = "The ball grows because the spaces grow. The particles do not."
            });
            Questions.Add(new Question
            {
                Concept = "Gas pressure", Marks = 2, Ask = "What is the pressure of a gas caused by?", Options = new[] { "Its particles hitting the walls of the container", "Its particles growing when they move", "Its particles sticking to the walls", "The container pulling the gas in" }, Why = "Every hit pushes the wall a little. More hits, or harder hits, give more pressure.",
                Slips = { new Slip { Option = 1, Code = "particles-grow", Help = "Particles keep their size." } }
            });
            Questions.Add(new Question
            {
                Concept = "Heating a closed container", Marks = 2, Ask = "Why must you never throw an empty spray can into a fire?", Options = new[] { "The gas left in it is heated, its pressure rises, and the can may burst", "The can melts and puts the fire out", "The gas in it freezes", "An empty can has no gas, so it is safe, but it smells" }, Why = "An empty can still holds gas. Its particles move faster and hit the walls harder and more often.",
                Slips = { new Slip { Option = 3, Code = "empty-no-gas", Help = "There is always some gas left in the can." } }
            });
            Questions.Add(new Question
            {
                Concept = "Smaller volume", Marks = 2, Ask = "You close a bicycle pump with your finger and push the handle in. What happens to the pressure, and why?", Options = new[] { "It rises, because the same particles hit the smaller walls more often", "It falls, because there is less space", "It stays the same, because no gas was added", "It rises, because the particles get larger" }, Why = "In a smaller space the particles reach the walls sooner.",
                Slips = { new Slip { Option = 2, Code = "same-gas-same-pressure", Help = "The number of particles is the same, but how far apart are the walls?" }, new Slip { Option = 3, Code = "particles-grow", Help = "Particles keep their size." } }
            });
        }
    }
}
