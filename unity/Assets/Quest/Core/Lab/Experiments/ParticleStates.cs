using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the particle model of matter: solids, liquids and gases, and the changes between them. The particle model is about 32 % of
    /// the marks of the June papers of 2023 to 2025, and a third of that asks for an explanation (see docs/natural-sciences-grade-8-plan.md).
    /// In TIMSS 2019 only one Grade 9 learner in five knew that heated particles move further apart and do not grow, so every round asks it.
    /// </summary>
    public class ParticleStates : Experiment, IGrade8
    {
        public class Stuff { public string Name; public double Melts, Boils; public string Colour; }
        public static readonly Stuff[] All =
        {
            new Stuff { Name = "Water", Melts = 0, Boils = 100, Colour = "2563EB" }, new Stuff { Name = "Candle wax", Melts = 60, Boils = 370, Colour = "D97706" },
            new Stuff { Name = "Oxygen", Melts = -218, Boils = -183, Colour = "DC2626" }, new Stuff { Name = "Element X", Melts = 25, Boils = 70, Colour = "7C3AED" }
        };
        public static readonly string[] Kinds = { "Heat and cool", "Explain a change" }, States = { "Solid", "Liquid", "Gas" };
        /// <summary>0 solid, 1 liquid, 2 gas.</summary>
        public static int State(Stuff s, double t) => t < s.Melts ? 0 : t < s.Boils ? 1 : 2;

        const int N = 36; const double R = 0.27, X0 = -5.9, X1 = 0.9, Y0 = -3.2, Y1 = 2.6;
        readonly V3[] at = new V3[N], v = new V3[N]; readonly Random shake = new Random(11);
        AtpForcesBoard board; LabChoice kind, stuff; LabSlider heat; Grade8Trail trail; double shown, target; int round;
        Sign title, state; readonly Sign[] facts = new Sign[6]; Shape tube, fill, marks;

        public override string Id => "particle-states";
        public override string Title => "Solid, liquid, gas: what do the particles do?";
        public override string Topic => "Particle model of matter";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use the particle model to describe solids, liquids and gases, and to explain melting, boiling, condensing and freezing.";
        public override string[] Method => new[]
        {
            "Choose a substance and change its temperature slowly.",
            "Look at how far apart the particles are, and how they move. Record each state.",
            "Find the temperatures where the state changes: the melting point and the boiling point.",
            "Then explain a change, one step at a time."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature"), ("Dependent", "The state, and the spacing and movement of the particles"), ("Controlled", "The substance and the number of particles") };
        public override string[] Safety => new[] { "Steam burns badly. Keep your hands and face away from it.", "Never heat candle wax over an open flame. Use warm water." };
        public override string Model => "Each ball stands for one particle. Real particles are far too small to see, and there are far more of them. In a real gas they are even further apart. Element X is not a real element: the exams use such a letter. Water is special: its ice takes up a little more space than the water did.";

        public Grade8Trail Trail => trail; bool Exploring => kind.Index == 0; Stuff Now => All[stuff.Index]; public double Temperature => shown;

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            var box = pen.New("334155", 0.03); Draw(box, Box(X0 - 0.05, Y0 - 0.05, X1 + 0.05, Y1 + 0.05), 0.09);
            title = board.Words("", -2.5, 3.25, 0.36); state = board.Words("", 4.65, 3.15, 0.5, "1D4ED8");
            for (int i = 0; i < 6; i++) facts[i] = board.Words("", 4.65, 2.35 - i * 0.55 - (i > 2 ? 0.25 : 0), i % 3 == 0 ? 0.27 : 0.29, i % 3 == 0 ? "64748B" : "0F172A");
            tube = pen.New("334155", 0.03); Draw(tube, Box(2.0, -3.3, 2.5, 2.3), 0.06); fill = pen.New("DC2626", 0.028); marks = pen.New("0F766E", 0.032);
            kind = Choice("kind", "What to do", Kinds, () => { if (Exploring) { Put(target); Message = "Change the temperature and watch the particles."; } else New(); });
            stuff = Choice("stuff", "Substance", All.Select(s => s.Name).ToArray(), () => { target = Exploring ? heat.Value : target; Say(); }); stuff.Visible = () => Exploring;
            heat = Slider("heat", "Temperature", -240, 400, 5, 20, "°C", () => { target = heat.Value; Say(); }); heat.Visible = () => Exploring;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next change", New) { Ending = () => "Watch the change in the box." };
            shown = target = 20; for (int i = 0; i < N; i++) { at[i] = new V3(X0 + 0.4 + i % 11 * 0.58, Y0 + 0.4 + i / 11 * 0.58, 0); }
            Read("Temperature", () => Num(Math.Round(shown), 0) + " °C"); Read("State", () => !Exploring && !trail.Finished ? "?" : States[State(Now, shown)]);
            Table.Columns = new[] { new Column("Substance"), new Column("Temperature", "°C", 0), new Column("State"), new Column("Particles") }; Table.Needed = 3; Table.MaxRows = 10;
            Message = "Water at 20 °C is a liquid. Make it colder, and then hotter."; Ask();
        }

        void Put(double t) { heat.Value = Math.Max(heat.Min, Math.Min(heat.Max, Math.Round(t / 5) * 5)); target = heat.Value; }
        void Say()
        {
            int s = State(Now, target); Message = new[] { "Below the melting point: a solid. The particles are packed in rows and only vibrate.", "Between the melting point and the boiling point: a liquid. The particles are close together and slide past each other.", "Above the boiling point: a gas. The particles are far apart and move fast in all directions." }[s];
        }

        // ── Explain a change ─────────────────────────────────────────────────────────────

        static readonly string[] Names = { "Melting", "Boiling (a liquid becomes a gas)", "Condensing", "Freezing" };
        /// <summary>A round. Change is 0 melting, 1 boiling, 2 condensing, 3 freezing.</summary>
        public void New() => Make(round++ % 4, Random.Next(All.Length));
        public void Make(int change, int which)
        {
            stuff.Index = which; var s = Now; double gap = Math.Min(40, (s.Boils - s.Melts) * 0.4); gap = Math.Round(gap / 5) * 5; double point = change == 0 || change == 3 ? s.Melts : s.Boils; bool up = change < 2;
            double from = Math.Round(point + (up ? -gap : gap)), to = Math.Round(point + (up ? gap : -gap)); int a = State(s, from), b = State(s, to); shown = target = from; trail.Clear();
            string name = s.Name, data = $"{name} melts at {Num(s.Melts, 0)} °C and boils at {Num(s.Boils, 0)} °C.";
            trail.AddOrder($"What is its state at {Num(from, 0)} °C?", $"at {Num(from, 0)} °C it is a {States[a].ToLowerInvariant()}.", States, a, "Below the melting point it is a solid. Between the two points it is a liquid. Above the boiling point it is a gas.");
            trail.AddOrder($"It is {(up ? "heated" : "cooled")} to {Num(to, 0)} °C. What is this change called?", new[] { "a solid becomes a liquid: melting.", "a liquid becomes a gas: boiling.", "a gas becomes a liquid: condensing.", "a liquid becomes a solid: freezing." }[change], Names, change, $"It changes from a {States[a].ToLowerInvariant()} to a {States[b].ToLowerInvariant()}.");
            trail.AddOrder("What happens to the energy of the particles?", up ? "the particles gain energy and move faster." : "the particles lose energy and move slower.", new[] { "They gain energy and move faster", "They lose energy and move slower", "Their energy stays the same" }, up ? 0 : 1, up ? "The substance is heated." : "The substance is cooled.");
            trail.AddOrder("What happens to the size of each particle?", "each particle stays the same size.", new[] { "It gets larger", "It gets smaller", "It stays the same" }, 2, "Look at the balls while you heat and cool. Only the spaces between them change.");
            bool near = change == 0 || change == 3;
            trail.Add("What happens to the arrangement of the particles?", new[] { "they leave their fixed places and slide past each other.", "they break free and move far apart.", "they come close together and touch again.", "they settle into fixed places and only vibrate." }[change],
                new[] { "They leave their fixed places and slide past each other", "They move far apart and fill the container", "They come close together, but still slide past each other", "They settle into fixed places and only vibrate" }[change],
                new[] { 0, 1, 2, 3 }.Where(k => k != change && !(change == 0 && k == 2)).Take(2).Select(k => (new[] { "They leave their fixed places and slide past each other", "They move far apart and fill the container", "They come close together, but still slide past each other", "They settle into fixed places and only vibrate" }[k], $"That is not how a {States[b].ToLowerInvariant()} looks. Think of the state at the end.")).ToArray()).Then = () => target = to;
            trail.Start(data);
        }

        // ── The particles ────────────────────────────────────────────────────────────────

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3);
            shown = Math.Abs(shown - target) < 0.5 ? target : Ease(shown, target, 2.2, dt); var s = Now; int st = State(s, shown); bool tell = Exploring || trail.Finished;
            title.Text = $"{s.Name}: {N} particles"; state.Text = tell ? States[st] : "?"; state.Colour = tell ? new[] { "0369A1", "1D4ED8", "B45309" }[st] : "94A3B8";
            facts[0].Text = tell ? "Spaces" : ""; facts[1].Text = tell ? new[] { "very small", "small", "very large" }[st] : ""; facts[3].Text = tell ? "Movement" : ""; facts[4].Text = tell ? new[] { "vibrate in place", "slide past each other", "fast, in all directions" }[st] : "";
            for (int i = 0; i < 6; i++) facts[i].Visible = facts[i].Text != "";
            // the thermometer: 5,6 units for 240 °C below zero to 400 °C, with a mark at each of the two points
            double Y(double t) => -3.25 + 5.5 * (Math.Max(-240, Math.Min(400, t)) + 240) / 640; double top = Y(shown); fill.Fill(new[] { new V3(2.05, -3.27, 0), new V3(2.05, top, 0), new V3(2.45, top, 0), new V3(2.45, -3.27, 0) }, new V3(0, 0, -1));
            Draw(marks, new[] { Seg(1.85, Y(s.Melts), 2.65, Y(s.Melts)), Seg(1.85, Y(s.Boils), 2.65, Y(s.Boils)) }, 0.07);

            double speed = st == 0 ? 0 : st == 1 ? 0.9 + 0.6 * (shown - s.Melts) / (s.Boils - s.Melts) : 3.2; dt = Math.Min(dt, 0.05);
            for (int i = 0; i < N && dt > 0; i++)
            {
                double Swing() => shake.NextDouble() * 2 - 1;
                if (st == 0)
                {   // rows on the floor of the container, each particle vibrating about its own place
                    double warm = Math.Min(1, Math.Max(0.25, 1 - (s.Melts - shown) / 80)); var home = new V3(X0 + 1.5 + i % 9 * 2.02 * R + (i / 9 % 2) * R, Y0 + R + 0.02 + i / 9 * 1.76 * R, 0);
                    v[i] = v[i] * 0.86 + (home - at[i]) * (dt * 26) + new V3(Swing(), Swing(), 0) * (0.34 * warm);
                }
                else if (st == 1) { v[i] = v[i] * 0.97 + new V3(Swing() * speed * 0.55, Swing() * speed * 0.3 - 9 * dt, 0); double l = v[i].Length; if (l > speed * 2.4) v[i] = v[i] * (speed * 2.4 / l); }
                else { double l = v[i].Length; if (l < 0.4) v[i] = new V3(Swing(), Swing() + 0.3, 0); v[i] = v[i].Unit * Ease(l, speed * (0.7 + 0.6 * (i % 7) / 6.0), 3, dt); }
                at[i] += v[i] * dt;
            }
            if (st == 2 && dt > 0) for (int i = 0; i < N; i++) for (int j = i + 1; j < N; j++)
            {   // two gas particles bounce off each other
                var d = at[j] - at[i]; double l = d.Length; if (l >= 2 * R || l < 1e-6) continue; var n = d * (1 / l); double a = V3.Dot(v[i], n), c = V3.Dot(v[j], n); at[i] -= n * ((2 * R - l) / 2); at[j] += n * ((2 * R - l) / 2); if (a > c) { v[i] += n * (c - a); v[j] += n * (a - c); }
            }
            for (int pass = 0; pass < 3 && dt > 0; pass++)
            {
                if (st == 1) for (int i = 0; i < N; i++) for (int j = i + 1; j < N; j++) { var d = at[j] - at[i]; double l = d.Length; if (l < 2 * R && l > 1e-6) { var push = d * ((2 * R - l) / l * 0.5); at[i] -= push; at[j] += push; } }
                for (int i = 0; i < N; i++)
                {
                    double x = at[i].X, y = at[i].Y; bool side = x < X0 + R || x > X1 - R, end = y < Y0 + R || y > Y1 - R; if (!side && !end) continue;
                    at[i] = new V3(Math.Max(X0 + R, Math.Min(X1 - R, x)), Math.Max(Y0 + R, Math.Min(Y1 - R, y)), 0); if (pass == 0) v[i] = new V3(side ? Math.Sign((X0 + X1) / 2 - x) * Math.Abs(v[i].X) : v[i].X, end ? Math.Sign((Y0 + Y1) / 2 - y) * Math.Abs(v[i].Y) * (st == 2 ? 1 : 0.2) : v[i].Y, 0);
                }
            }
            Scene.Dots.Clear(); foreach (var p in at) { var q = board.At(p.X, p.Y, 0.3); Scene.Dots.Add(new Dot { At = q, Size = R, Alpha = 1, Colour = s.Colour }); }
        }
        /// <summary>The mean distance from each particle to its nearest neighbour, for the tests.</summary>
        public double Spacing => Enumerable.Range(0, N).Average(i => Enumerable.Range(0, N).Where(j => j != i).Min(j => (at[i] - at[j]).Length));
        public double Height => at.Max(p => p.Y) - Y0;

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose Heat and cool to record."; return null; }
            int st = State(Now, target); if (Table.Rows.Any(r => r[0].Text == Now.Name && r[2].Text == States[st])) { Message = $"You already have {Now.Name.ToLowerInvariant()} as a {States[st].ToLowerInvariant()}. Find another state."; return null; }
            shown = target; Message = "Recorded. Find another state, or another substance."; return new Cell[] { Now.Name, target, States[st], new[] { "in rows, vibrate", "close, slide", "far apart, fast" }[st] };
        }

        void Ask()
        {
            int t = 5 * Random.Next(6, 13);
            Questions.Add(new Question
            {
                Concept = "State at a temperature", Marks = 2, KeepOrder = true, Ask = $"The melting point of an element is 25 °C and its boiling point is 70 °C. What is its state at {t} °C?", Options = States, Right = 1, Why = $"{t} °C is above the melting point and below the boiling point, so it is a liquid.",
                Slips = { new Slip { Option = 0, Code = "above-melting-solid", Help = "It has already melted at 25 °C." }, new Slip { Option = 2, Code = "below-boiling-gas", Help = "It becomes a gas only at 70 °C." } }
            });
            Questions.Add(new Question
            {
                Concept = "Three states", Marks = 4, Ask = "Complete the table.",
                Gaps = new Gaps { Heads = new[] { "", "Solid", "Gas" }, Rows = new[] { "Arrangement | [0] | Far apart, in no order", "Forces between particles | [1] | [2]", "Movement | [3] | Fast, in all directions" }, All = new[] { new Gap("Packed close together, in order", "Far apart, in no order") { Help = "Look at the particles below the melting point." }, new Gap("Strong", "Very weak") { Help = "What holds a solid in its shape?" }, new Gap("Very weak", "Strong") { Help = "Gas particles are far apart and move freely." }, new Gap("Vibrate in one place", "Slide past each other", "Do not move at all") { Help = "Even in a solid the particles move a little." } } }, Why = "Strong forces keep the particles of a solid in fixed places."
            });
            Questions.Add(new Question
            {
                Concept = "Heating a gas", Marks = 2, Ask = "A gas in a balloon is heated, and the balloon gets bigger. What happens to the particles?",
                Options = new[] { "They move faster and further apart, and stay the same size", "Each particle gets bigger", "More particles are made", "The particles melt" }, Why = "Heating gives the particles energy. They move faster and the spaces between them get larger. The particles do not change.",
                Slips = { new Slip { Option = 1, Code = "particles-grow", Help = "Look at one ball while you heat the gas. Does it grow?" }, new Slip { Option = 2, Code = "particles-made", Help = "Count: there are always 36 particles in the box." } }
            });
            Questions.Add(new Question
            {
                Concept = "Shape of a solid", Marks = 2, Ask = "Why does a solid keep its shape?", Options = new[] { "Strong forces hold its particles in fixed places", "Its particles do not have any energy", "Its particles are harder than those of a liquid", "There is no space between its particles" }, Why = "The particles can only vibrate in their places.",
                Slips = { new Slip { Option = 1, Code = "no-motion", Help = "They still vibrate." }, new Slip { Option = 2, Code = "particles-have-state", Help = "One particle is not hard or soft. The same particles make ice and water." } }
            });
        }
    }
}
