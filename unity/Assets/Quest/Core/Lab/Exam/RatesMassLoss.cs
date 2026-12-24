using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Marble chips in three acids on three balances. CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. The acid eats into each chip at a steady
    /// speed that is directly proportional to the concentration, so the mass of a chip is m(1 − t/τ)³.
    /// </summary>
    public class RatesMassLoss : ExamProblem
    {
        const double GasVolume = 24.5, Speed = 420, Short = 180;       // dm³·mol⁻¹, s·mol·dm⁻³, s on the unfinished graph
        static readonly string[] Letters = { "A", "B", "C" };
        double chips, start, read; double[] acid;                       // g, g, s, mol·dm⁻³ for experiments 1 to 3
        int[] letter;                                                   // letter[e] is the curve of experiment e
        int slow, middle, fast;                                         // which experiment has the lowest concentration

        class Station { public Prop Balance, Flask, Chips, Lens; public Sign Shown; public Emitter Gas; public Shape Curve; public Sign Name; public readonly List<(V3 at, V3 v)> Acid = new List<(V3, V3)>(); }
        readonly Station[] stations = new Station[3]; readonly List<(V3 at, double age)> flashes = new List<(V3, double)>();
        RatesEquilibriumBoard board; Sign[] values; Sign first, readTime, last; bool drawnFull; Random chance;
        Question which, final;

        public override string Id => "exam-rates-mass-loss";
        public override string Title => "Marble chips on three balances";
        public override string Topic => "Reaction rate";
        public override string Subject => "Chemistry";
        public override string Aim => "Three flasks lose mass at different rates. Use the mass–time graph to compare the rates and to calculate one.";
        public override string[] Problem => new[]
        {
            "Learners study the reaction between marble chips (calcium carbonate) and EXCESS hydrochloric acid. The balanced equation is:",
            "CaCO₃(s) + 2HCl(aq) → CaCl₂(aq) + H₂O(l) + CO₂(g)",
            $"They do three experiments at the same temperature. Each flask holds {Fix(chips, 2)} g of the same kind of marble chips and the same volume of acid. The concentration of the acid is {Num(acid[0])} mol·dm⁻³ in experiment 1, {Num(acid[1])} mol·dm⁻³ in experiment 2 and {Num(acid[2])} mol·dm⁻³ in experiment 3. Assume that these concentrations stay the same during the reaction.",
            $"Each flask stands on a balance. The graph on the screen shows the mass of a flask and its contents against time. It is not finished yet. Curves A, B and C belong to the three experiments, but not in that order. At {Num(read)} s the masses are {string.Join(", ", new[] { slow, middle, fast }.Select(e => Fix(MassRead(e), 2) + " g").ToArray())}.",
            $"Take the molar gas volume as {Num(GasVolume)} dm³·mol⁻¹."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 5", "NSC May/June 2018 P2, question 5", "NSC February/March 2017 P2, question 5" };
        public override string Model => "The acid dissolves the surface of each chip at a steady speed that is directly proportional to the concentration. The round windows show a few acid particles near the marble, and leave out the water. In reality the concentration drops a little.";
        public override string[] DataSheet => new[] { "n = m / M", "V = nV<sub>m</sub>", $"V<sub>m</sub> = {Num(GasVolume)} dm³·mol⁻¹ here", "M(CO₂) = 44 g·mol⁻¹", "Average rate = change in volume / change in time" };

        double Life(int e) => Speed / acid[e];
        double Part(int e, double t) { double left = Math.Max(0, 1 - t / Life(e)); return 1 - left * left * left; }
        double Gas => chips / 100 * 44;                                 // g of CO₂ in the end
        double Mass(int e, double t) => start - Gas * Part(e, t);
        double MassRead(int e) => Math.Round(Mass(e, read), 2);
        double Lost => start - MassRead(middle);
        double Answer => Lost / 44 * GasVolume / read;

        protected override void Build()
        {
            chance = new Random(Seed + 9);
            chips = 2 + 0.5 * Random.Next(0, 3); start = 238 + Random.Next(0, 400) / 20.0; read = 90 + 30 * Random.Next(0, 3);
            double low = Random.Next(0, 2) == 0 ? 0.4 : 0.5; var set = new[] { low, 2 * low, 4 * low };
            var order = Enumerable.Range(0, 3).OrderBy(_ => Random.Next()).ToArray(); acid = order.Select(i => set[i]).ToArray();
            slow = Array.IndexOf(order, 0); middle = Array.IndexOf(order, 1); fast = Array.IndexOf(order, 2);
            letter = Enumerable.Range(0, 3).OrderBy(_ => Random.Next()).ToArray();

            Scene.Look(0, 2.72, 0, 12.3, 0, 7);
            for (int e = 0; e < 3; e++)
            {
                double x = (e - 1) * 2.3; var s = stations[e] = new Station(); int k = e;
                s.Balance = Scene.Add("Balance", x, 0, 0); s.Balance.Tap = "play"; s.Shown = Scene.Display(s.Balance, "Display", 0.19, "A7F3D0");
                var pan = s.Balance.Anchor("Pan"); s.Flask = Scene.Add("WideFlask", pan.X, pan.Y, pan.Z); s.Flask.Tap = "play"; s.Flask.Liquid.Volume = 230; s.Flask.Liquid.Colour = "CFE6F2"; s.Flask.Liquid.Alpha = 0.4;
                s.Chips = Scene.Add("RatesChips", pan.X, pan.Y + 0.05, pan.Z);
                Scene.Add("RatesCotton", pan.X, pan.Y + 0.95, pan.Z);
                s.Lens = Scene.Add("RatesLens", x, 2.42, -0.1);
                Scene.Shape("3E5C76", 0.55).Tube(new[] { new V3(x + 0.38, 1.9, -0.1), new V3(x + 0.12, pan.Y + 0.2, pan.Z - 0.2) }, 0.012, 6); Scene.Shape("3E5C76", 0.55).Tube(new[] { new V3(x - 0.38, 1.9, -0.1), new V3(x - 0.12, pan.Y + 0.2, pan.Z - 0.2) }, 0.012, 6);
                Scene.Label($"{e + 1}: {Num(acid[e])} mol·dm⁻³", x, -0.12, -1.35, 0.25);
                s.Gas = Scene.Emit(new Emitter { At = pan + new V3(0, 0.14, 0), Size = 0.022, Colour = "FFFFFF", Alpha = 0.95, Speed = new V3(0, 0.45, 0), Spread = 0.26, Wander = 0.08, Life = 2, Ceiling = pan.Y + 0.42 });
                for (int i = 0; i < Math.Round(acid[e] / low * 5); i++) s.Acid.Add((Near(), Way()));
            }
            board = new RatesEquilibriumBoard(Scene, 0, 3.15, 0.9, 1.22, "Mass of flask and contents (g)", "Time (s)", left: -1.2) { MaxX = Short, MinY = start - Gas * 1.06, MaxY = start };
            Scene.Shape("1E2630").Block(1.6, 3.3, 0.2).At = new V3(0, 1.6, 1.0);
            for (int e = 0; e < 3; e++) { stations[e].Curve = board.Line("1E3A8A"); stations[e].Name = board.Text(Letters[letter[e]], 0, 0, 0.21, "1E3A8A"); }
            first = board.Beside(Fix(start, 2), start); values = Enumerable.Range(0, 3).Select(e => board.Beside(Fix(MassRead(e), 2), MassRead(e))).ToArray();
            board.Text("0", -1.2, 0.36, 0.15); readTime = board.Under(Num(read), read); last = board.Under("", Short);
            Ask();
            Timeline(Short, 12, "s", 0);
            Message = "Press Play. Compare the bubbles, and look into the round windows.";
        }

        V3 Way() { double a = chance.NextDouble() * 2 * Math.PI; return new V3(Math.Cos(a), Math.Sin(a), 0); }
        V3 Near() { for (; ; ) { var p = new V3((chance.NextDouble() - 0.5) * 1.05, -0.2 + chance.NextDouble() * 0.7, 0); if (p.Length < 0.5) return p; } }

        protected override void Pose(double dt)
        {
            bool full = final.Closed;
            if (full != drawnFull || dt == 0) { drawnFull = full; Draw(); if (full) SetEnd(Math.Ceiling(Life(slow) / 60) * 60); }
            Scene.Dots.Clear();
            for (int e = 0; e < 3; e++)
            {
                var s = stations[e]; double left = Math.Pow(1 - Part(e, Now), 1 / 3.0); bool over = left <= 0.001;
                for (int i = 1; i <= 7; i++) { var c = s.Chips["Chip" + i]; c.Scale = V3.One * Math.Max(0.02, left); c.Visible = !over; }
                s.Gas.Rate = Playing || Now > 0 && !over ? 34 * acid[e] / acid[fast] * left * left : 0;
                s.Shown.Text = which.Closed ? Fix(Mass(e, Now), 2) : "– – –";
                Window(e, dt, !over);
            }
            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                var (at, age) = flashes[i]; age += dt; if (age > 0.4) { flashes.RemoveAt(i); continue; }
                flashes[i] = (at, age);
                for (int k = 0; k < 6; k++) { double a = k * Math.PI / 5; Scene.Dots.Add(new Dot { At = at + new V3(Math.Cos(a), Math.Sin(a), -0.1) * (0.06 + age * 0.4), Size = 0.04 * (1 - age), Alpha = 1 - age * 2, Colour = "F59E0B", Bright = true }); }
            }
        }

        /// <summary>Acid particles near the marble. Each one that hits it gives a flash: an effective collision.</summary>
        void Window(int e, double dt, bool solid)
        {
            var s = stations[e]; s.Lens["Marble"].Visible = solid;
            for (int i = 0; i < s.Acid.Count; i++)
            {
                var (p, v) = s.Acid[i]; p += v * (0.55 * dt);
                if (p.Length > 0.51) { var o = p.Unit; p = o * 0.51; v -= o * (2 * Math.Max(0, V3.Dot(v, o))); }
                if (p.Y < -0.2) { p = new V3(p.X, -0.2, 0); v = new V3(v.X, Math.Abs(v.Y), 0); if (solid && Now > 0 && chance.Next(3) == 0 && flashes.Count < 12) flashes.Add((s.Lens.At + p * s.Lens.Scale - new V3(0, 0.03, 0), 0)); }
                s.Acid[i] = (p, v);
                Scene.Dots.Add(new Dot { At = s.Lens.At + p, Size = 0.055, Alpha = 1, Colour = "DC2626" });
            }
        }

        void Draw()
        {
            double end = drawnFull ? Math.Ceiling(Life(slow) / 60) * 60 : Short; board.MaxX = end;
            for (int e = 0; e < 3; e++)
            {
                int k = e; board.Curve(stations[e].Curve, Enumerable.Range(0, 81).Select(i => (end * i / 80, Mass(k, end * i / 80))));
                double at = drawnFull ? Life(e) * 0.42 : end * (e == slow ? 0.95 : e == middle ? 0.56 : 0.3); var p = board.At(at, Mass(e, at)); stations[e].Name.At = new V3(p.X + 0.1, p.Y + 0.14, -0.12);
            }
            board.Guides(Enumerable.Range(0, 3).Select(e => (0.0, MassRead(e), read, MassRead(e))).Append((read, board.MinY, read, start)).ToArray());
            readTime.At = new V3(board.At(read, 0).X, readTime.At.Y, readTime.At.Z); last.Text = Num(end);
            // Two values that are close together keep apart.
            var up = Enumerable.Range(0, 3).OrderBy(MassRead).ToArray(); double y = -9;
            foreach (int e in up) { double at = Math.Max(board.At(0, MassRead(e)).Y, y + 0.17); values[e].At = new V3(values[e].At.X, at, values[e].At.Z); y = at; }
        }

        public override Graph Graph()
        {
            double end = drawnFull ? Math.Ceiling(Life(slow) / 60) * 60 : Short; string[] colours = { "2563EB", "D97706", "059669" };
            var g = new Graph { Title = "Mass of flask and contents against time", X = "Time (s)", Y = "Mass (g)", MinX = 0, MaxX = end, FromZero = false };
            foreach (int k in Enumerable.Range(0, 3))
            {
                int e = Array.IndexOf(letter, k); var s = new Series { Name = "Curve " + Letters[k], Line = true, Colour = colours[k] };
                for (int i = 0; i <= 60; i++) s.Points.Add((end * i / 60, Mass(e, end * i / 60)));
                g.Series.Add(s);
            }
            return g;
        }

        void Ask()
        {
            string B = Letters[letter[middle]];
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define reaction rate", Marks = 2, Ask = "Define the term reaction rate.",
                Options = new[] { "The change in concentration of reactants or products per unit time", "The time that a reaction takes from start to end", "The change in concentration of reactants or products", "The number of collisions per unit time" },
                Why = "A rate always says how much changes in each unit of time. The change may be in concentration, amount, volume or mass.",
                Slips = { new Slip { Option = 1, Code = "rate-is-time", Help = "A fast reaction takes a short time. So rate and time are not the same thing." }, new Slip { Option = 2, Code = "no-per-time", Help = "Something is missing: a rate compares a change with time." }, new Slip { Option = 3, Code = "all-collisions", Help = "Not every collision leads to a reaction. What do the learners measure here?" } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Controlled variable", Marks = 1, Ask = "Write down ONE controlled variable for this investigation.",
                Options = new[] { "Mass of the marble chips", "Concentration of the acid", "Rate of the reaction", "Volume of carbon dioxide that forms each second" },
                Why = "The mass of marble, the size of the chips and the temperature are the same in all three experiments. The concentration is the independent variable.",
                Slips = { new Slip { Option = 1, Code = "independent-for-controlled", Help = "The learners change that on purpose." }, new Slip { Option = 2, Code = "dependent-for-controlled", Help = "That is what they want to find out." } },
                Show = Freeze(() => 0, "Compare the three flasks before the reaction starts. What is the same?")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Why the mass decreases", Marks = 1, Ask = "Give a reason why the mass of a flask and its contents decreases.",
                Options = new[] { "Carbon dioxide gas escapes from the flask", "The marble chips get smaller", "The products have less mass than the reactants", "Water is used up in the reaction" },
                Why = "The chips dissolve, but what dissolves stays in the flask. Only the gas leaves, through the cotton wool.",
                Slips = { new Slip { Option = 1, Code = "dissolved-is-gone", Help = "Dissolved substances are still on the balance." }, new Slip { Option = 2, Code = "mass-not-conserved", Help = "Mass is conserved in every reaction. Does everything stay on the balance?" } },
                Show = Run(() => 0, () => Short, "Follow the bubbles. Can they get out of the flask?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Average rate in dm³ per second", Marks = 6, Unit = "dm³·s⁻¹", Within = 0.05, Ask = $"For curve {B}, calculate the average rate at which CO₂(g) is produced during the first {Num(read)} s.",
                Answer = () => Answer,
                Slips =
                {
                    new Slip { Code = "rate-in-grams", Value = () => Lost / read, Help = "That is in grams per second. Change the mass of gas to moles, and then to a volume." },
                    new Slip { Code = "rate-in-moles", Value = () => Lost / 44 / read, Help = "That is in moles per second. Use the molar gas volume too." },
                    new Slip { Code = "forgot-time", Value = () => Lost / 44 * GasVolume, Help = "That is the volume of gas. Now find the volume for each second." },
                    new Slip { Code = "used-flask-mass", Value = () => MassRead(middle) / 44 * GasVolume / read, Help = "That is the mass of the whole flask. How much mass did it lose?" }
                },
                Working = () => new[] { $"m(CO₂) = {Fix(start, 2)} − {Fix(MassRead(middle), 2)} = {Num(Lost, 2)} g", $"n(CO₂) = m / M = {Num(Lost, 2)} / 44 = {Num(Lost / 44, 4)} mol", $"V(CO₂) = nV<sub>m</sub> = {Num(Lost / 44, 4)} × {Num(GasVolume)} = {Num(Lost / 44 * GasVolume, 3)} dm³", $"Rate = ΔV / Δt = {Num(Lost / 44 * GasVolume, 3)} / {Num(read)}", $"= {Num(Answer, 5)} dm³·s⁻¹" },
                Show = Freeze(() => read, $"This is {Num(read)} s. Find the mass on curve {B}, and compare it with the mass at the start. Where did the rest go?")
            });
            Questions.Add(which = new Question
            {
                Number = "1.5", Concept = "Match a curve to a concentration", Marks = 2, KeepOrder = true, Right = letter[slow], Ask = $"Which curve represents experiment {slow + 1}?",
                Options = Letters.ToArray(), Why = $"Experiment {slow + 1} has the lowest concentration, so its rate is the lowest. Curve {Letters[letter[slow]]} has the smallest gradient: that flask lost the least mass in the first {Num(read)} s.",
                Slips = { new Slip { Option = letter[fast], Code = "steep-is-slow", Help = "The steepest curve loses mass the fastest. Is that what you expect here?" }, new Slip { Option = letter[middle], Code = "middle-curve", Help = "Put the three concentrations in order. Then put the three gradients in order." } },
                Show = Run(() => 0, () => read, $"Look at flask {slow + 1}. How fast do the bubbles form there, compared with the other two?"),
                Prove = Run(() => 0, () => read, "Now the balances show their readings. Compare them with the values on the graph.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Collision theory and concentration", Marks = 3, Ask = $"Use the collision theory to explain your answer to question 1.5. Choose EVERY statement that belongs in the explanation.",
                Options = new[] { $"Experiment {slow + 1} has the fewest acid particles per unit volume", $"Experiment {slow + 1} has the fewest effective collisions per unit time", $"The acid particles in experiment {slow + 1} move the slowest", $"The activation energy is the highest in experiment {slow + 1}" },
                Rights = new[] { 0, 1 },
                Why = "A lower concentration means fewer particles per unit volume. So there are fewer effective collisions per unit time, and the rate is lower. The speed depends on the temperature, which is the same.",
                Slips = { new Slip { Option = 2, Code = "concentration-changes-speed", Help = "What decides how fast the particles move? Is it different in the three flasks?" }, new Slip { Option = 3, Code = "concentration-changes-ea", Help = "It is the same reaction without a catalyst in all three flasks." } },
                Show = Run(() => 0, () => Short, "Look into the round windows. Every red dot is an acid particle, and every flash is an effective collision.")
            });
            Questions.Add(final = new Question
            {
                Number = "1.7", Concept = "Total mass of gas", Marks = 2, Ask = $"The reactions go on until they stop. How does the total mass of CO₂(g) produced in experiment {middle + 1} compare with that in experiment {fast + 1}? Give the reason too.",
                Options = new[] { "The same: each flask starts with the same mass of marble, and the acid is in excess", $"Less: the acid in experiment {middle + 1} is less concentrated", $"More: experiment {middle + 1} runs for a longer time", $"Less: experiment {middle + 1} has a lower rate" },
                Why = "The marble is the limiting reagent. When it is used up, the same mass of gas has formed. The rate decides only how soon that happens.",
                Slips = { new Slip { Option = 1, Code = "concentration-sets-yield", Help = "The acid is in excess in every flask. Which reactant runs out first?" }, new Slip { Option = 2, Code = "time-sets-yield", Help = "It runs longer, but it is also slower." }, new Slip { Option = 3, Code = "rate-sets-yield", Help = "A slow reaction needs more time. Does it make less in the end?" } },
                Show = Freeze(() => 0, "Compare the marble chips in the flasks before the start."),
                Prove = Freeze(() => End, "The graph is finished now. All three curves end at the same mass, but not at the same time.")
            });
        }
    }
}
