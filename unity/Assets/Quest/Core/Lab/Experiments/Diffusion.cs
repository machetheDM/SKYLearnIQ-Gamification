using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the particle model of matter: diffusion in gases, liquids and solids, and at two temperatures. Every June paper that we read
    /// asks why it happens in a gas and a liquid and not in a solid, and one asks the investigation of temperature
    /// (see docs/natural-sciences-grade-8-plan.md). It stands here as that investigation: variables, a clock, a table and a conclusion.
    /// </summary>
    public class Diffusion : Experiment, IGrade8
    {
        public static readonly string[] Media = { "Gas: perfume in air", "Liquid: ink in water", "Solid: two metals that touch" }, Heats = { "Cold, 10 °C", "Hot, 60 °C" };
        static readonly string[] Short = { "Gas", "Liquid", "Solid" };
        const int N = 96, Across = 16; const double X0 = -6.1, X1 = 6.1, Y0 = -2.6, Y1 = 2.3;
        /// <summary>The time in minutes in which the difference between the two sides falls to about a third.</summary>
        public static double Slow(int medium, int hot) => medium == 0 ? (hot == 1 ? 2.5 : 4) : medium == 1 ? (hot == 1 ? 7 : 14) : double.PositiveInfinity;
        /// <summary>When the two are evenly mixed: 95 % of the way.</summary>
        public static double Even(int medium, int hot) => Slow(medium, hot) * Math.Log(20);

        readonly V3[] at = new V3[N], v = new V3[N], home = new V3[N]; readonly int[] on = new int[N]; double swaps; readonly Random shake = new Random(23); double clock, wobble; bool open, done; double stopped;
        AtpForcesBoard board; LabChoice medium, heat; Shape wall; Sign title, time, left, right;

        public override string Id => "diffusion";
        public override string Title => "Diffusion: how fast do particles mix?";
        public override string Topic => "Particle model of matter";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the state of a substance, and the temperature, change the time that particles take to mix.";
        public override string[] Method => new[]
        {
            "Start with the cold gas. Take the wall away and watch the two kinds of particles.",
            "When they are evenly mixed, the clock stops. Record the time.",
            "Do the same with the hot gas, and then with the liquid, cold and hot.",
            "Try the solid. Stop it yourself when you have waited long enough.",
            "Compare your rows and answer the questions."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature, or the state"), ("Dependent", "The time to mix evenly"), ("Controlled", "The size of the box and the number of particles") };
        public override string[] Safety => new[] { "Hot water can burn you. Carry it in a beaker with a firm grip.", "Smell a gas by waving a little of it towards your nose." };
        public override string Model => "One second here is one minute on the clock. Nobody stirs or shakes the box, and there is no wind: then real diffusion can be even slower. In real solids the particles do mix, but far too slowly to see.";

        public bool Done => done; public double Clock => clock;

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            var box = pen.New("334155", 0.03); Draw(box, Box(X0 - 0.06, Y0 - 0.06, X1 + 0.06, Y1 + 0.06), 0.09); wall = pen.New("0F172A", 0.25); Draw(wall, new[] { Seg(0, Y0, 0, Y1 + 0.35) }, 0.14);
            title = board.Words("", -2.2, 3.15, 0.4); time = board.Words("", 4.6, 3.15, 0.44, "1D4ED8"); left = board.Words("", -3, -3.2, 0.32, "475569"); right = board.Words("", 3, -3.2, 0.32, "475569");
            medium = Choice("medium", "State", Media, Reset); heat = Choice("heat", "Temperature", Heats, Reset);
            Button("go", "Take the wall away", () => { open = true; Message = medium.Index == 2 ? "The two metals touch. Watch the particles." : "The particles move by themselves. Nobody stirs."; }, true).Visible = () => !open;
            Button("stop", "Stop waiting", () => { done = true; stopped = clock; Message = medium.Index == 2 ? "The particles of a solid can't leave their places. Record: no mixing." : "Not yet evenly mixed. Start again and wait for the clock."; }).Visible = () => open && !done;
            Button("again", "Put the wall back", Reset, true).Visible = () => done;
            Read("Time", () => Num(Math.Floor(clock), 0) + " min"); Read("Mixed", () => done && stopped == 0 ? "Evenly" : open ? Num(Math.Round(100 * Mixed), 0) + " %" : "0 %");
            Table.Columns = new[] { new Column("State"), new Column("Temperature", "°C", 0), new Column("Time to mix") }; Table.Needed = 4; Table.MaxRows = 8;
            Reset(); Ask();
        }

        double Mixed => medium.Index == 2 || !open ? 0 : 1 - Math.Exp(-clock / Slow(medium.Index, heat.Index));
        void Reset()
        {
            open = done = false; clock = stopped = 0; int m = medium.Index; var r = new Random(7);
            for (int i = 0; i < N; i++)
            {
                int side = i % 2, k = i / 2; double x = k % 8, y = k / 8; double w = (X1 - X0) / 2;
                home[i] = m == 2 ? new V3((side == 0 ? -1 : 1) * 0.66 * (x + 0.5), Y0 + 0.33 + 0.66 * y, 0) : new V3((side == 0 ? X0 : 0) + w * (x + 0.5) / 8, Y0 + 0.5 + (Y1 - Y0 - 1.0) * y / 5, 0); at[i] = home[i] + (m == 2 ? V3.Zero : new V3(r.NextDouble() - 0.5, r.NextDouble() - 0.5, 0) * 0.5); v[i] = V3.Zero;
            }
            // the liquid is full: its particles lie side by side, the ink on the left of the wall
            if (m == 1) { int a = 0, b = 1; for (int c = 0; c < Across; c++) for (int y = 0; y < N / Across; y++) { bool ink = c < Across / 2; int i = ink ? a : b; if (ink) a += 2; else b += 2; on[c * 6 + y] = i; home[i] = Place(c * 6 + y); at[i] = home[i]; } }
            Message = $"{new[] { "Perfume and air", "Ink and water", "Two metals" }[m]}, {(heat.Index == 0 ? "cold, 10 °C" : "hot, 60 °C")}. Take the wall away.";
        }

        static V3 Place(int k) => new V3(X0 + (X1 - X0) * (k / 6 + 0.5) / Across, Y0 + (Y1 - Y0) * (k % 6 + 0.5) / 6, 0);

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); int m = medium.Index; wobble += dt;
            if (open && !done) { clock += dt; if (m < 2 && clock >= Even(m, heat.Index)) { done = true; clock = Even(m, heat.Index); Message = $"Evenly mixed after {Num(Math.Round(clock), 0)} minutes. Record it."; } }
            wall.Visible = !open; title.Text = Media[m]; time.Text = Num(Math.Floor(clock), 0) + " min"; left.Text = new[] { "perfume", "ink", "gold" }[m]; right.Text = new[] { "air", "water", "lead" }[m];
            // a walk with a memory: its spreading rate gives the time above, and its memory makes the movement smooth
            double wide = X1 - X0, slow = m == 2 ? 1 : Slow(m, heat.Index), spread = wide * wide / (Math.PI * Math.PI * slow), memory = m == 0 ? 0.35 : 0.12, pace = Math.Sqrt(spread / memory); double r = m == 0 ? 0.15 : m == 1 ? 0.35 : 0.31;
            if (m == 1 && open && !done && dt > 0)
            {   // two neighbours in a liquid slide past each other and change places
                double a = wide / Across; swaps += dt * spread / (a * a) * (Across - 1) * 6 * 1.25;
                for (; swaps >= 1; swaps--) { bool up = shake.Next(5) == 0; int k = up ? shake.Next(Across) * 6 + shake.Next(5) : shake.Next((Across - 1) * 6), n = k + (up ? 1 : 6); (on[k], on[n]) = (on[n], on[k]); home[on[k]] = Place(k); home[on[n]] = Place(n); }
            }
            Scene.Dots.Clear();
            for (int i = 0; i < N; i++)
            {
                if (m == 2) at[i] = home[i] + new V3(Math.Sin(wobble * 23 + i * 1.7), Math.Cos(wobble * 19 + i * 2.3), 0) * (heat.Index == 1 ? 0.07 : 0.035);
                else if (m == 1) { double h = Math.Min(dt, 0.05); v[i] = (v[i] + (home[i] - at[i]) * (h * 90)) * Math.Exp(-h * 11); at[i] += v[i] * h; if (!done) at[i] += new V3(shake.NextDouble() - 0.5, shake.NextDouble() - 0.5, 0) * 0.03; }
                else if (dt > 0 && !done)
                {
                    double keep = Math.Exp(-dt / memory), kick = pace * Math.Sqrt(1 - keep * keep); double G() => Math.Sqrt(-2 * Math.Log(1 - shake.NextDouble())) * Math.Cos(2 * Math.PI * shake.NextDouble());
                    v[i] = new V3(v[i].X * keep + kick * G(), v[i].Y * keep + kick * G(), 0); var p = at[i] + v[i] * dt; double lo = !open && i % 2 == 1 ? 0.1 : X0, hi = !open && i % 2 == 0 ? -0.1 : X1;
                    if (p.X < lo + r || p.X > hi - r) { v[i] = new V3(-v[i].X, v[i].Y, 0); p = new V3(Math.Max(lo + r, Math.Min(hi - r, p.X)), p.Y, 0); } if (p.Y < Y0 + r || p.Y > Y1 - r) { v[i] = new V3(v[i].X, -v[i].Y, 0); p = new V3(p.X, Math.Max(Y0 + r, Math.Min(Y1 - r, p.Y)), 0); } at[i] = p;
                }
                var q = board.At(at[i].X, at[i].Y, 0.15); Scene.Dots.Add(new Dot { At = q, Size = r, Alpha = 1, Colour = i % 2 == 0 ? (m == 2 ? "D97706" : "7C3AED") : m == 2 ? "64748B" : "38BDF8" });
            }
        }
        /// <summary>The part of the left-hand kind that is on the right now.</summary>
        public double Crossed => Enumerable.Range(0, N / 2).Count(k => at[2 * k].X > 0) / (N / 2.0);

        protected override Cell[] Measure()
        {
            if (!done || stopped > 0 && medium.Index < 2) { Message = open ? "Wait until the particles are evenly mixed." : "Take the wall away first."; return null; }
            double t = heat.Index == 0 ? 10 : 60; if (Table.Rows.Any(x => x[0].Text == Short[medium.Index] && x[1].Number == t)) { Message = "You already have this row. Change the state or the temperature."; return null; }
            Message = "Recorded. Change only one thing, and compare."; return new Cell[] { Short[medium.Index], t, medium.Index == 2 ? "no mixing" : Num(Math.Round(clock), 0) + " min" };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What diffusion is", Marks = 2, Ask = "What is diffusion?",
                Options = new[] { "Particles spread by themselves from where there are many of them to where there are few", "Particles spread because someone stirs them", "Particles move from where there are few of them to where there are many", "Particles grow until they fill the container" }, Why = "One mark is for the movement of the particles, and one is for the direction: from a high to a low concentration.",
                Slips = { new Slip { Option = 1, Code = "needs-stirring", Help = "Did anyone stir the box?" }, new Slip { Option = 2, Code = "direction", Help = "The perfume started where there was a lot of perfume." } }
            });
            Questions.Add(new Question
            {
                Concept = "Not in a solid", Marks = 2, Ask = "Why does diffusion not take place in a solid?",
                Options = new[] { "The particles are held in fixed places and can only vibrate", "The particles do not move at all", "The particles of a solid are too large", "A solid has no particles" }, Why = "Strong forces hold the particles in place, and there is almost no space to move into.",
                Slips = { new Slip { Option = 1, Code = "no-motion", Help = "Look closely: do they vibrate?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The variables", Marks = 2, Ask = "You compare ink in cold water with ink in hot water. Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Variable", "In this test" }, Rows = new[] { "Independent | [0]", "Dependent | [1]", "Controlled | The amount of water and ink" }, All = new[] { new Gap("The temperature of the water", "The time to mix evenly", "The amount of ink") { Help = "The independent variable is the one that you change." }, new Gap("The time to mix evenly", "The temperature of the water", "The amount of water") { Help = "The dependent variable is the one that you measure." } } }, Why = "You change the temperature and measure the time."
            });
            Questions.Add(new Question
            {
                Concept = "Gas against liquid", Marks = 2, Ask = "Why is diffusion faster in a gas than in a liquid?",
                Options = new[] { "Gas particles move faster and have much more space between them", "Gas particles are smaller than liquid particles", "Gas particles are always hot", "Liquid particles do not move" }, Why = "With large spaces, a gas particle goes far before it hits another one.",
                Slips = { new Slip { Option = 1, Code = "particle-size", Help = "The same particles make water and steam." } }
            });
            Questions.Add(new Question
            {
                Concept = "The conclusion", Marks = 2, Ask = "Which conclusion fits your rows for cold and hot?",
                Options = new[] { "The higher the temperature, the faster the diffusion", "The higher the temperature, the slower the diffusion", "Hot water is better", "The temperature makes no difference" }, Why = "Warmer particles have more energy and move faster.",
                Slips = { new Slip { Option = 2, Code = "no-relation", Help = "A conclusion names both variables." }, new Slip { Option = 1, Code = "time-for-rate", Help = "A shorter time means faster diffusion." } }
            });
        }
    }
}
