using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// 2SO₂ + O₂ ⇌ 2SO₃ with three disturbances on a concentration–time graph without names. The learner tries changes in a
    /// real container, sees what each does to the molecules and to the graph, and compares that with the exam graph.
    /// </summary>
    public class EquilibriumThreeChanges : ExamProblem
    {
        const double Kc = 280, KcAt = 1000, Heat = -198, Energy = 30, Base = 1180, V0 = 2, PerDot = 0.055;     // kJ·mol⁻¹, K, dm³, mol for each molecule
        const double T1 = 8, T2 = 28, T3 = 48, Last = 68, Before = 3, Length = 22, Pace = 2.6;                 // min, and min of the graph in each second
        static readonly string[] Gases = { "SO₂", "O₂", "SO₃" }, Letters = { "X", "Y", "Z" }, Colours = { "B45309", "DC2626", "2563EB" };
        static readonly string[] Changes = { "Add O₂", "Add SO₂", "Push the piston in", "Pull the piston out", "Heat", "Cool" };
        int added, newVolumeWay, heatWay; int[] letter; double[] start;            // letter[g] is the name of gas g on the graph

        RatesEquilibriumRun exam, test; double clock, until; bool replay, going; int change;
        RatesEquilibriumGas gas; Prop vessel; Shape[] lines = new Shape[3], mine = new Shape[3]; Shape dot; Sign[] mineNames = new Sign[3]; Sign shown, mineTitle, mineAt; RatesEquilibriumBoard top, low;
        LabChoice pick; readonly Random chance = new Random(5); double volume = V0, drawn; int events;

        public override string Id => "exam-equilibrium-three-changes";
        public override string Title => "Three changes on one graph";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override string Aim => "A graph shows three changes to a gas at equilibrium. Make the changes yourself, and find out what each one does.";
        public override string[] Problem => new[]
        {
            "Sulphur dioxide, oxygen and sulphur trioxide are at equilibrium in a closed container that has a piston:",
            "2SO₂(g) + O₂(g) ⇌ 2SO₃(g), with ΔH < 0",
            "The upper screen shows the concentrations of the three gases, which are named X, Y and Z only. At time t₁ some of ONE of the REACTANTS is added. At t₂ the pressure is changed by changing the volume. At t₃ the temperature is changed.",
            "The lower screen is yours. Choose a change and make it in the container. Every test starts from the same equilibrium mixture."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 6", "NSC November 2024 P2, question 6.1", "NSC May/June 2024 P2, question 6", "NSC November 2023 P2, question 6", "NSC May/June 2022 P2, question 6.1" };
        public override string Model => "Each molecule in the scene stands for 0,055 mol. The gas is heated or cooled at once. A real container needs time for that. A green ring marks a forward reaction, and a pink ring a reverse one.";
        public override string[] DataSheet => new[] { "2SO₂(g) + O₂(g) ⇌ 2SO₃(g)", "ΔH < 0 for the forward reaction" };

        RatesEquilibriumRun Fresh() => new RatesEquilibriumRun(new[] { -2, -1, 2 }, Kc, KcAt, Heat, Energy, 0.2, start, V0, Base).Settle();
        RatesEquilibriumRun Exam()
        {
            var r = Fresh(); r.To(T1, 0.25); Apply(r, added); r.To(T2, 0.25); Apply(r, newVolumeWay); r.To(T3, 0.25); Apply(r, heatWay); return r.To(Last, 0.25);
        }
        void Apply(RatesEquilibriumRun r, int what)
        {
            if (what == 0) r.N[1] += 0.8; else if (what == 1) r.N[0] += 0.9; else if (what == 2) r.V *= 0.62; else if (what == 3) r.V *= 1.55; else r.T += what == 4 ? 110 : -90;
            r.Keep();
        }

        protected override void Build()
        {
            // Either little oxygen or much oxygen at the start. The rest follows from Kc.
            bool much = Random.Next(0, 2) == 0; added = much ? 1 : Random.Next(0, 2); newVolumeWay = Random.Next(2, 4); heatWay = Random.Next(4, 6); letter = Enumerable.Range(0, 3).OrderBy(_ => Random.Next()).ToArray();
            // Of a few mixtures, take the one whose curves stay the furthest apart.
            double best = -1; double[] take = null; var sets = much ? new[] { new[] { 0.5, 1.6, 1.2 }, new[] { 0.6, 2, 1.1 }, new[] { 0.7, 1.9, 0.6 }, new[] { 0.4, 1.3, 1.3 } } : new[] { new[] { 1.0, 0.5, 1.4 }, new[] { 1.4, 0.4, 1.2 }, new[] { 0.8, 0.4, 1.9 }, new[] { 1.8, 0.6, 0.8 } };
            foreach (var set in sets) { start = set; var r = Exam(); double gap = new[] { 0, T1 + 1, T2 - 1, T3 - 1, Last }.Min(t => Enumerable.Range(0, 3).Min(g => Math.Abs(r.At(t).C(g) - r.At(t).C((g + 1) % 3)))) / r.Trace.Max(s => Enumerable.Range(0, 3).Max(s.C)); if (gap > best) { best = gap; take = set; exam = r; } }
            start = take;

            Scene.Look(0.05, 2.02, 0, 11, 0, 7);
            vessel = Scene.Add("PistonVessel", -2.05, 0, 0); shown = Scene.Display(vessel, "Display", 0.18, "A7F3D0");
            for (int g = 0; g < 3; g++) Scene.Label(Gases[g], -2.95 + g * 0.9, -0.24, -1.9, 0.23);
            gas = new RatesEquilibriumGas(Scene, chance, Gases, new[] { -2, -1, 2 }) { Size = 0.068, Speed = 1.1 }.InCylinder(new V3(-2.05, 0, 0), 0.82, () => (0.68, 0.42 + 0.75 * volume));

            top = new RatesEquilibriumBoard(Scene, 1.6, 2.42, 0.95, 0.88, "The problem: concentration", "Time") { MaxX = Last, MaxY = exam.Trace.Max(s => Enumerable.Range(0, 3).Max(s.C)) * 1.12 };
            low = new RatesEquilibriumBoard(Scene, 1.6, 0.18, 0.95, 0.88, "", "Time") { MaxX = Length };
            for (int g = 0; g < 3; g++)
            {
                int k = g; lines[g] = top.Line("111827"); top.Curve(lines[g], Enumerable.Range(0, 341).Select(i => i * Last / 340).Select(t => (t, exam.At(t).C(k))), letter[g], 0.034);
                mine[g] = low.Line(Colours[g]); mineNames[g] = low.Text(Gases[g], 0, 0, 0.19, Colours[g]);
            }
            double high = -9; foreach (int g in Enumerable.Range(0, 3).OrderBy(g => exam.At(0).C(g))) { var at = top.At(0, exam.At(0).C(g)); high = Math.Max(at.Y, high + 0.2); top.Text(Letters[letter[g]], at.X - 0.16, high, 0.22, "111827"); }
            top.Across.At = low.Across.At = new V3(1.45, 0.2, -0.11);
            top.Guides((T1, 0, T1, top.MaxY), (T2, 0, T2, top.MaxY), (T3, 0, T3, top.MaxY)); top.Under("t₁", T1, 0.2); top.Under("t₂", T2, 0.2); top.Under("t₃", T3, 0.2);
            dot = top.Line("DC2626"); dot.Visible = false; mineTitle = low.Text("Your test", 0, 2.24, 0.19); mineAt = low.Under("change", Before, 0.17); low.Guides((Before, 0, Before, 1));

            pick = Choice("change", "Your change", Changes, () => { });
            Button("make", "Make this change", () => Test(pick.Index, "Watch the molecules and the lower screen. Which concentrations jump, and which change slowly?"), true);
            Ask(); Reset(); Message = "Watch the molecules. A green ring marks a forward reaction, and a pink ring a reverse one.";
        }

        void Reset() { test = Fresh(); test.To(Before, 0.25); replay = going = false; clock = 0; events = 0; volume = V0; change = -1; Fill(test.At(0)); }
        void Fill(RatesEquilibriumRun.Sample s) => gas.Fill(s.N.Select(n => n / PerDot).ToArray());
        void Test(int what, string say)
        {
            pick.Index = what; Reset(); change = what; Apply(test, what); test.To(Length, 0.25); going = true; until = Length; Message = say;
        }
        void Replay(double from, double to, string say) { replay = going = true; clock = from; until = to; Message = say; var s = exam.At(from); volume = s.V; Fill(s); events = Passed(exam, from); }
        static int Passed(RatesEquilibriumRun r, double t) => r.Trace.Zip(r.Trace.Skip(1), (a, b) => a.Time == b.Time && a.Time <= t ? 1 : 0).Sum();

        protected override void Pose(double dt)
        {
            if (going) { clock += dt * Pace; if (clock >= until) { clock = until; going = false; } }
            var run = replay ? exam : test; var s = run.At(clock);
            volume = dt == 0 ? s.V : Ease(volume, s.V, 9, dt); vessel["Piston"].Move = new V3(0, 0.75 * volume, 0);
            var want = s.N.Select(n => n / PerDot).ToArray();
            int now = Passed(run, clock);
            if (now != events)      // something was added, or the volume changed
            {
                events = now; var have = Enumerable.Range(0, 3).Select(k => (double)gas.Count(k)).ToArray(); int jump = Enumerable.Range(0, 3).Select(k => want[k] - have[k] > 7 ? k : -1).Max();
                if (jump >= 0) { have[jump] = want[jump]; gas.Fill(have, vessel.Anchor("Inlet") + new V3(-0.35, 0, 0)); }
            }
            Scene.Dots.Clear(); gas.Speed = 1.1 * Math.Sqrt(s.T / Base); gas.Step(dt, want, 1.4);
            for (int g = 0; g < 3; g++) gas.One(g, new V3(-2.95 + g * 0.9, 0.13, -1.9), new V3(1, 0, 0), 0.1);
            shown.Text = Num(s.T) + " K"; double hot = Math.Max(0, (s.T - Base) / 110), cold = Math.Max(0, (Base - s.T) / 90); vessel["Coil"].Colour = Mix(Mix("8A939C", "F0522B", hot), "60A5FA", cold); vessel["Coil"].Glow = hot;
            dot.Visible = replay; if (replay) dot.Tube(new[] { top.At(clock, 0, 0.012), top.At(clock, top.MaxY, 0.012) }, 0.011, 5);
            if (dt == 0 || (drawn += dt) > 0.12) { drawn = 0; Draw(); }
        }

        /// <summary>The learner's own graph, as far as the test has run.</summary>
        void Draw()
        {
            double now = replay ? Length : clock; low.MaxY = Math.Max(1.2, test.Trace.Max(s => Enumerable.Range(0, 3).Max(s.C)) * 1.12); low.Guides((Before, 0, Before, low.MaxY));
            mineTitle.Text = change < 0 ? "Your test: concentration" : "Your test: " + Changes[change].Substring(0, 1).ToLowerInvariant() + Changes[change].Substring(1); if (change >= 0 && change < 2) mineTitle.Text = "Your test: add " + (change == 0 ? "O₂" : "SO₂");
            double seen = change < 0 ? Before : now; var ends = Enumerable.Range(0, 3).OrderBy(g => test.At(0).C(g)).ToArray(); double y = -9;
            foreach (int g in ends)
            {
                low.Curve(mine[g], Enumerable.Range(0, 111).Select(i => i * Length / 110).Where(t => t <= Math.Max(seen, 0.2)).Select(t => (t, test.At(t).C(g))), 0, 0.034);
                var at = low.At(0, test.At(0).C(g)); y = Math.Max(at.Y, y + 0.17); mineNames[g].At = new V3(at.X - 0.27, y, -0.12);
            }
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Your test: concentration against time", X = "Time (min)", Y = "Concentration (mol·dm⁻³)", MinX = 0, MaxX = Length, MinY = 0 };
            double seen = replay ? Length : Math.Max(clock, 0.5); if (change < 0) seen = Before;
            for (int k = 0; k < 3; k++) { var s = new Series { Name = Gases[k], Colour = Colours[k], Line = true }; foreach (var p in test.Trace.Where(p => p.Time <= seen)) s.Points.Add((p.Time, p.C(k))); g.Series.Add(s); }
            return g;
        }

        void Ask()
        {
            string X(int g) => Letters[letter[g]]; int other = 1 - added; bool up = newVolumeWay == 2, hot = heatWay == 4;
            string way = up ? "INCREASED" : "DECREASED", wrong = up ? "DECREASED" : "INCREASED", fav = up ? "FORWARD" : "REVERSE", not = up ? "REVERSE" : "FORWARD", change1 = up ? "increase" : "decrease", few = up ? "smaller" : "larger", many = up ? "larger" : "smaller";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define chemical equilibrium", Marks = 2, Ask = "What is meant by the term chemical equilibrium?",
                Options = new[] { "The rate of the forward reaction equals the rate of the reverse reaction", "The forward and the reverse reaction have both stopped", "The concentrations of the reactants and products are equal", "All the reactants have changed into products" },
                Why = "Both reactions go on at the same rate, so the concentrations of reactants and products stay constant.",
                Slips = { new Slip { Option = 1, Code = "equilibrium-stops", Help = "Look at the green and pink rings in the container. Do they stop?" }, new Slip { Option = 2, Code = "equal-concentrations", Help = "The lines on the graph are horizontal at equilibrium. Are they at the same height?" }, new Slip { Option = 3, Code = "goes-to-completion", Help = "In a closed container with a reversible reaction, some of every gas stays." } },
                Show = () => { Reset(); Message = "The gas is at equilibrium. Count the green rings and the pink rings for a while."; }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Le Chatelier's principle", Marks = 2, Ask = "Which statement is Le Chatelier's principle?",
                Options = new[]
                {
                    "When the equilibrium in a closed system is disturbed, the system re-instates a new equilibrium by favouring the reaction that opposes the disturbance",
                    "When the equilibrium in a closed system is disturbed, the system always favours the forward reaction",
                    "When the equilibrium in an isolated system is disturbed, the system goes back to exactly the same concentrations",
                    "The rate of a reaction is directly proportional to the change that disturbs it"
                },
                Why = "The favoured reaction works against the change. The new equilibrium has other concentrations than the old one.",
                Slips = { new Slip { Option = 1, Code = "always-forward", Help = "It depends on the change. Make two opposite changes and compare." }, new Slip { Option = 2, Code = "back-to-old", Help = "Look at the graph after a change. Do the lines return to their old heights? An isolated system is also not the same as a closed one." }, new Slip { Option = 3, Code = "le-chatelier-is-rate", Help = "The principle is about the direction, not about how fast." } }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Which gas was added", Marks = 1, KeepOrder = true, Right = letter[added], Ask = "Which curve, X, Y or Z, represents the gas that was added at t₁?",
                Options = Letters.ToArray(), Why = $"The concentration of {X(added)} increases suddenly at t₁. The other two change only gradually, because of the reaction.",
                Slips = { new Slip { Option = letter[other], Code = "used-for-added", Help = "This curve goes down after t₁. What happens to a gas at the moment when you add it?" }, new Slip { Option = letter[2], Code = "gradual-for-added", Help = "This curve rises gradually. How does the concentration change at the moment when gas is added?" } },
                Show = () => Test(1, "Here SO₂ is added. Watch its curve at the moment of the change, and compare it with the others."),
                Prove = () => Replay(T1 - 2, T1 + 15, $"This is the change at t₁. The added gas is {Gases[added]}, which is curve {X(added)}.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Pressure change from the graph", Marks = 2, Ask = "Was the pressure INCREASED or DECREASED at t₂? Choose the answer with the right reason.",
                Options = new[] { $"{way}, because all three concentrations {change1} suddenly", $"{wrong}, because all three concentrations {change1} suddenly", $"{wrong}, because one curve goes up and another goes down after t₂", $"{way}, because more gas was added to the container" },
                Why = $"The volume became {(up ? "smaller" : "larger")}, so every concentration {(up ? "increased" : "decreased")} at the same moment: c = n / V.",
                Slips = { new Slip { Option = 1, Code = "pressure-swapped", Help = "Think of the volume. In a smaller volume, are the molecules closer together or further apart?" }, new Slip { Option = 2, Code = "reads-after-change", Help = "That is the reaction afterwards. Look at the moment t₂ itself." }, new Slip { Option = 3, Code = "pressure-by-adding", Help = "If a gas is added, only one curve jumps. How many jump at t₂?" } },
                Show = () => Test(2, "Here the piston is pushed in. What do all three curves do at that moment? Test the other direction as well."),
                Prove = () => Replay(T2 - 2, T2 + 15, $"This is the change at t₂. The piston moves {(up ? "in" : "out")}, and every concentration changes at once.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Le Chatelier: pressure", Marks = 2, Ask = "Which reaction is favoured by this change in pressure at t₂? Choose the answer with the right reason.",
                Options = new[] { $"{fav}: {(up ? "an" : "a")} {change1} in pressure favours the reaction that produces the {few} number of moles of gas", $"{not}: {(up ? "an" : "a")} {change1} in pressure favours the reaction that produces the {many} number of moles of gas", $"{not}: the reaction that produces heat is favoured", "NEITHER: the pressure does not affect a reaction between gases" },
                Why = $"There are 3 mol of gas on the left of the equation and 2 mol on the right. The system opposes the {change1} in pressure by making {(up ? "fewer" : "more")} molecules.",
                Slips = { new Slip { Option = 1, Code = "pressure-wrong-way", Help = "The system works AGAINST the change. Which reaction does that?" }, new Slip { Option = 2, Code = "pressure-is-heat", Help = "Heat matters when the temperature changes. Count the moles of gas on each side." }, new Slip { Option = 3, Code = "pressure-no-effect", Help = "Count the moles of gas on the two sides of the equation. Are they equal?" } },
                Show = () => Test(newVolumeWay, "Count the green rings and the pink rings after the piston has moved. Which colour is more common?")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Find the product on the graph", Marks = 2, KeepOrder = true, Right = letter[2], Ask = "Which curve, X, Y or Z, represents SO₃(g)? Use what happens AFTER each sudden change.",
                Options = Letters.ToArray(), Why = $"When one reactant is used, so is the other, and SO₃ forms. So the curve of SO₃ always moves in the opposite direction to the other two. That is {X(2)}.",
                Slips = { new Slip { Option = letter[added], Code = "added-is-product", Help = "Only a reactant was added at t₁, and this curve jumped there." }, new Slip { Option = letter[other], Code = "reactant-for-product", Help = "Compare this curve with the one that jumped at t₁. Afterwards, do they move in the same direction?" } },
                Show = () => Test(0, "After the change, two curves move in the same direction and one moves the other way. Which gas is the odd one out, and why?")
            });
            string hotWay = hot ? "INCREASED" : "DECREASED", hotNot = hot ? "DECREASED" : "INCREASED";
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Le Chatelier: temperature", Marks = 3, Ask = "Was the temperature INCREASED or DECREASED at t₃? Choose the answer with the right explanation.",
                Options = new[]
                {
                    $"{hotWay}: the {(hot ? "reverse reaction, which is endothermic," : "forward reaction, which is exothermic,")} is favoured",
                    $"{hotNot}: the {(hot ? "reverse reaction, which is exothermic," : "forward reaction, which is endothermic,")} is favoured",
                    $"{hotWay}: the {(hot ? "forward reaction, which is exothermic," : "reverse reaction, which is endothermic,")} is favoured",
                    $"{hotNot}: the {(hot ? "forward reaction, which is exothermic," : "reverse reaction, which is endothermic,")} is favoured"
                },
                Why = $"After t₃ the concentration of SO₃ {(hot ? "decreases and those of SO₂ and O₂ increase, so the reverse reaction is favoured. ΔH < 0, so the reverse reaction is endothermic. An increase in temperature favours the endothermic reaction." : "increases and those of SO₂ and O₂ decrease, so the forward reaction is favoured. ΔH < 0, so the forward reaction is exothermic. A decrease in temperature favours the exothermic reaction.")}",
                Slips = { new Slip { Option = 1, Code = "exo-endo-swapped", Help = "ΔH < 0 for the forward reaction. Is the forward reaction then exothermic or endothermic?" }, new Slip { Option = 2, Code = "read-wrong-way", Help = "Look at the curve of SO₃ after t₃. Does it go up or down?" }, new Slip { Option = 3, Code = "read-wrong-way", Help = "Look at the curve of SO₃ after t₃. Which reaction must be favoured?" } },
                Show = () => Test(4, "Here the gas is heated. Which concentrations go up? Then test Cool, and compare both with the upper screen."),
                Prove = () => Replay(T3 - 2, Last, $"This is the change at t₃. The gas is {(hot ? "heated" : "cooled")}, and there are more {(hot ? "pink" : "green")} rings than {(hot ? "green" : "pink")} ones for a while.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "What changes Kc", Marks = 2, Ask = "At which time or times does the value of the equilibrium constant (Kc) for this reaction change?",
                Options = new[] { "Only at t₃", "Only at t₁", "At t₂ and t₃", "At t₁, t₂ and t₃" },
                Why = "Only a change in temperature changes the value of Kc. After a change in concentration or pressure, the reaction goes on until the old value is reached again.",
                Slips = { new Slip { Option = 1, Code = "kc-with-concentration", Help = "After t₁ the concentrations change until Kc has its old value again." }, new Slip { Option = 2, Code = "kc-with-pressure", Help = "One of these two does not change Kc. What is the only condition that does?" }, new Slip { Option = 3, Code = "kc-always-changes", Help = "Kc is called a constant. What is the only condition that changes it?" } }
            });
        }
    }
}
