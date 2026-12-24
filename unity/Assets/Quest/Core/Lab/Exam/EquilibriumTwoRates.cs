using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// CO + 2H₂ ⇌ CH₃OH in a sealed globe, as a graph of the two reaction rates. Both rates come from the concentrations, with
    /// kf/kr = Kc(T), so every jump and every curve on the graph follows from the change that was made.
    /// </summary>
    public class EquilibriumTwoRates : ExamProblem
    {
        const double PerDot = 0.02, Base = 553, T1 = 24, T2 = 40, T3 = 62, T4 = 82, Last = 100;       // mol·dm⁻³ for each molecule, K, and times in minutes
        static readonly string[] Gases = { "CO", "H₂", "CH₃OH" };
        bool methanol, hot, forwardIsP; RatesEquilibriumRun run; RatesEquilibriumGas gas; RatesEquilibriumBoard board;
        Prop globe; Shape forward, reverse, mark; Shape[] curves; Sign[] names; Sign heat; double shownAt = -1; readonly List<V3> grains = new List<V3>();
        Question which, warmer, last;

        public override string Id => "exam-equilibrium-two-rates";
        public override string Title => "Two rates in one globe";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override string Aim => "Follow the rates of the forward and the reverse reaction. Work out what was changed at each jump in the graph.";
        public override string[] Problem => new[]
        {
            "Carbon monoxide and hydrogen are pumped into an empty globe, which is then closed. They react to form methanol:",
            "CO(g) + 2H₂(g) ⇌ CH₃OH(g)",
            "The graph shows the rates of the forward and the reverse reaction against time. The two curves are named P and Q. Equilibrium is reached for the first time at t₁.",
            $"At t₂ some {(methanol ? "CH₃OH(g)" : "H₂(g)")} is added to the globe. At t₃ the TEMPERATURE of the globe is changed. At t₄ another change is made. The volume of the globe stays the same."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P2, question 6", "NSC May/June 2021 P2, question 6", "NSC February/March 2017 P2, question 6" };
        public override string Model => "Each molecule in the scene stands for 0,02 mol in each dm³. The globe warms up or cools down at once. A green ring marks a forward reaction, and a pink ring a reverse one.";
        public override string[] DataSheet => new[] { "At equilibrium: rate of forward reaction = rate of reverse reaction", "Only the temperature changes K<sub>c</sub>" };

        protected override void Build()
        {
            methanol = Random.Next(0, 2) == 0; hot = Random.Next(0, 2) == 0; forwardIsP = Random.Next(0, 2) == 0;
            run = new RatesEquilibriumRun(new[] { -1, -2, 1 }, 1.2, Base, -91, 60, 0.12, new[] { 0.5, 1.0, 0 }, 1, Base); run.To(T2, 0.2);
            if (methanol) run.N[2] += 0.15; else run.N[1] += 0.24; run.Keep(); run.To(T3, 0.2); run.T += hot ? 12 : -14; run.Keep(); run.To(T4, 0.2); run.Catalyst = 1.6; run.Keep(); run.To(Last, 0.2);

            Scene.Look(0, 2.2, 0, 11.2, 0, 8);
            globe = Scene.Add("EquilibriumGlobe", -1.95, 0, 0); globe.Tap = "play"; heat = Scene.Display(globe, "Display", 0.2, "FDBA74"); var mid = globe.Anchor("Middle");
            gas = new RatesEquilibriumGas(Scene, new Random(5), Gases, new[] { -1, -2, 1 }) { Size = 0.068, Speed = 1.1 }.InBall(mid, 1.04);
            for (int i = 0; i < 3; i++) Scene.Label(Gases[i], -2.85 + i * 0.85, -0.26, -1.75, 0.22);
            var spot = new Random(3); for (int i = 0; i < 26; i++) { double a = spot.NextDouble() * 6.28, r = 0.5 * Math.Sqrt(spot.NextDouble()); grains.Add(mid + new V3(r * Math.Cos(a), -Math.Sqrt(1.3 - r * r), r * Math.Sin(a))); }

            board = new RatesEquilibriumBoard(Scene, 1.65, 1.85, 0.9, 0.98, "Reaction rate", "Time", left: -1.5) { MaxX = Last, MaxY = run.Trace.Max(s => Math.Max(s.Forward, s.Reverse)) * 1.05 }; board.Across.At = new V3(1.55, 0.2, -0.11);
            curves = new[] { board.Line("111827"), board.Line("111827") }; names = new[] { board.Text("", 0, 0, 0.2), board.Text("", 0, 0, 0.2) }; mark = board.Line("DC2626");
            board.Guides((T1, 0, T1, board.MaxY), (T2, 0, T2, board.MaxY), (T3, 0, T3, board.MaxY), (T4, 0, T4, board.MaxY)); double[] times = { T1, T2, T3, T4 }; for (int i = 0; i < 4; i++) board.Under("t" + "₁₂₃₄"[i], times[i], 0.2);
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 1.9, 0.14).At = new V3(1.65 + side * 1.9, 0.95, 1.05);

            forward = Scene.Shape(RatesEquilibriumGas.ForwardColour, 1, true); reverse = Scene.Shape(RatesEquilibriumGas.ReverseColour, 1, true);
            Scene.Label("CO + 2H₂", 0.35, 0.95, -0.3, 0.2); Scene.Label("CH₃OH", 3.15, 0.95, -0.3, 0.2); Scene.Label("rate of the forward reaction →", 1.75, 1.52, -0.3, 0.17, RatesEquilibriumGas.ForwardColour); Scene.Label("← rate of the reverse reaction", 1.75, 0.38, -0.3, 0.17, RatesEquilibriumGas.ReverseColour);
            Ask(); Timeline(Last, 4, "min", 0); gas.Fill(run.At(0).N.Select(n => n / PerDot).ToArray());
            Message = "Press Play. The green arrow is as long as the forward rate, and the pink arrow is as long as the reverse rate.";
        }

        protected override void Pose(double dt)
        {
            var s = run.At(Now); var want = s.N.Select(n => n / PerDot).ToArray();
            // Jumps in time, and gas that is pumped in.
            if (shownAt < 0 || Now < shownAt || Now - shownAt > 2) gas.Fill(want); else if (shownAt < T2 && Now >= T2) { var have = Enumerable.Range(0, 3).Select(k => (double)gas.Count(k)).ToArray(); int k2 = methanol ? 2 : 1; have[k2] = want[k2]; gas.Fill(have, globe.Anchor("Middle") + new V3(0, 0.95, 0)); }
            bool moved = Now != shownAt; shownAt = Now; double limit = board.MaxY / 1.05;
            Scene.Dots.Clear(); gas.Speed = 1.1 * (s.T / Base); gas.Step(Playing || !moved ? dt : 0, want, 9 * Math.Min(s.Forward, s.Reverse) / limit);
            for (int i = 0; i < 3; i++) gas.One(i, new V3(-2.85 + i * 0.85, 0.12, -1.75), new V3(1, 0, 0), 0.09);
            if (last.Closed && Now >= T4) foreach (var g in grains) Scene.Dots.Add(new Dot { At = g, Size = 0.05, Alpha = 1, Colour = "4B5563" });
            double f = 1.95 * s.Forward / limit, r = 1.95 * s.Reverse / limit; forward.Visible = f > 0.03; reverse.Visible = r > 0.03; if (forward.Visible) forward.Arrow(new V3(0.85, 1.22, -0.3), new V3(0.85 + f + 0.05, 1.22, -0.3), 0.05); if (reverse.Visible) reverse.Arrow(new V3(2.75, 0.7, -0.3), new V3(2.75 - r - 0.05, 0.7, -0.3), 0.05);
            heat.Text = Now < T3 ? Num(Base) + " K" : warmer.Closed ? Num(s.T) + " K" : "? K"; double glow = Now >= T3 && warmer.Closed ? hot ? 1 : 0 : 0.5; globe["Heater"].Glow = 0.12 * glow;
            mark.Tube(new[] { board.At(Now, 0, 0.012), board.At(Now, board.MaxY, 0.012) }, 0.011, 5);
            if (dt == 0 || which.Closed != named) Draw();
        }
        bool named;

        void Draw()
        {
            named = which.Closed; double[] at = { 8, 7 };
            for (int k = 0; k < 2; k++)
            {
                bool f = k == 0; double Rate(RatesEquilibriumRun.Sample s) => f ? s.Forward : s.Reverse; curves[k].Colour = named ? f ? RatesEquilibriumGas.ForwardColour : RatesEquilibriumGas.ReverseColour : "111827";
                board.Curve(curves[k], run.Trace.Select(s => (s.Time, Rate(s))), f == forwardIsP ? 0 : 1, 0.034, f ? 0.004 : 0.007);
                var p = board.At(at[k], Rate(run.At(at[k]))); names[k].Text = (f == forwardIsP ? "P" : "Q") + (named ? f ? ": forward" : ": reverse" : ""); names[k].Colour = curves[k].Colour; names[k].At = new V3(p.X + (named ? 0.5 : 0.12), p.Y + (f ? 0.14 : -0.14), -0.12);
            }
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "Reaction rate against time", X = "Time (min)", Y = "Rate (mol·dm⁻³·min⁻¹)", MinX = 0, MaxX = Last, MinY = 0 };
            for (int k = 0; k < 2; k++) { bool f = k == 0 == forwardIsP; var s = new Series { Name = (k == 0 ? "P" : "Q") + (which.Closed ? f ? ": forward" : ": reverse" : ""), Line = true, Colour = which.Closed ? f ? "16A34A" : "DB2777" : k == 0 ? "2563EB" : "D97706" }; foreach (var p in run.Trace) s.Points.Add((p.Time, f ? p.Forward : p.Reverse)); g.Series.Add(s); }
            var now = new Series { Colour = "DC2626" }; now.Points.Add((Now, run.At(Now).Forward)); now.Points.Add((Now, run.At(Now).Reverse)); g.Series.Add(now); return g;
        }

        void Ask()
        {
            string up = hot ? "INCREASED" : "DECREASED", down = hot ? "DECREASED" : "INCREASED", rise = hot ? "increase" : "decrease", more = hot ? "increases" : "decreases", R = forwardIsP ? "Q" : "P", F = forwardIsP ? "P" : "Q";
            Questions.Add(new Question
            {
                Number = "2.1", Concept = "Reversible reaction", Marks = 1, Ask = "What is meant by a reversible reaction?",
                Options = new[] { "A reaction in which the products can be changed back into the reactants", "A reaction in which the reactants are used up completely", "A reaction that goes backwards when the time is up", "A reaction in which the products are the same as the reactants" }, Why = "The double arrow ⇌ shows that the reaction can take place in both directions.",
                Slips = { new Slip { Option = 1, Code = "goes-to-completion", Help = "Look at the double arrow in the equation." }, new Slip { Option = 2, Code = "one-after-the-other", Help = "Watch the rings. Do the two reactions take turns, or do they go on at the same time?" }, new Slip { Option = 3, Code = "same-substances", Help = "Methanol is a different substance from CO and H₂." } }
            });
            Questions.Add(which = new Question
            {
                Number = "2.2", Concept = "Rates before equilibrium", Marks = 2, Ask = "Which curve, P or Q, represents the rate of the REVERSE reaction? Choose the answer with the right reason.",
                Options = new[] { $"{R}, because there is no CH₃OH at the start, so this rate starts at zero", $"{F}, because this rate decreases between t = 0 and t₁", $"{F}, because the rate of the reverse reaction is the highest at the start", $"{R}, because the reactants are used up between t = 0 and t₁" },
                Why = "The reverse reaction needs CH₃OH. Its rate increases from zero while CH₃OH forms. The forward rate starts high and decreases, because CO and H₂ are used.",
                Slips = { new Slip { Option = 1, Code = "falling-is-reverse", Help = "Reverse does not mean that the rate goes down. Which gases does the reverse reaction need?" }, new Slip { Option = 2, Code = "reverse-starts-high", Help = "Look into the globe at the start. Is there any CH₃OH?" }, new Slip { Option = 3, Code = "reason-for-forward", Help = "The curve is right, but this is the reason why the other curve goes down." } },
                Show = Run(() => 0, () => T1, "Look into the globe at the start: which molecules are there? Then watch how the arrows change."), Prove = Run(() => 0, () => T1, "The curves have their names and colours now. The reverse rate grows from zero.")
            });
            Questions.Add(new Question
            {
                Number = "2.3", Concept = "What is true at equilibrium", Marks = 3, Ask = "Choose EVERY statement that is true between t₁ and t₂.",
                Options = new[] { "The forward and the reverse reaction both take place", "The forward and the reverse reaction have the same rate", "The concentration of each gas stays constant", "The concentrations of the three gases are equal", "All the CO has been used up" }, Rights = new[] { 0, 1, 2 },
                Why = "Chemical equilibrium is dynamic: both reactions go on at the same rate, so the amount of each gas stays constant.",
                Slips = { new Slip { Option = 3, Code = "equal-concentrations", Help = "Count the molecules of each kind in the globe." }, new Slip { Option = 4, Code = "goes-to-completion", Help = "Look for CO in the globe between t₁ and t₂." } },
                Show = Run(() => T1, () => T2 - 0.5, "This is the time from t₁ to t₂. Look at the rings, the arrows and the numbers of molecules.")
            });
            Questions.Add(new Question
            {
                Number = "2.4", Concept = "Rates after adding a gas", Marks = 3, Ask = $"At t₂ one rate jumps up. The other rate then rises slowly. Choose the full explanation.",
                Options = methanol
                    ? new[] { "More CH₃OH makes the reverse rate jump. The reverse reaction then forms more CO and H₂, so the forward rate rises slowly", "More CH₃OH makes the forward rate jump. The forward reaction then forms more CH₃OH, so the reverse rate rises slowly", "More CH₃OH makes the reverse rate jump. The forward rate rises slowly because Kc increases", "More gas makes the temperature jump, so both rates increase" }
                    : new[] { "More H₂ makes the forward rate jump. The forward reaction then forms more CH₃OH, so the reverse rate rises slowly", "More H₂ makes the reverse rate jump. The reverse reaction then forms more CO, so the forward rate rises slowly", "More H₂ makes the forward rate jump. The reverse rate rises slowly because Kc increases", "More gas makes the temperature jump, so both rates increase" },
                Why = $"Only the {(methanol ? "reverse" : "forward")} reaction uses the gas that was added, so only its rate jumps. It makes more of the gases that the other reaction needs, until the two rates are equal again.",
                Slips = { new Slip { Option = 1, Code = "wrong-rate-jumps", Help = "Which reaction uses the gas that was added?" }, new Slip { Option = 2, Code = "kc-with-concentration", Help = "Kc changes only with the temperature. What does the faster reaction produce?" }, new Slip { Option = 3, Code = "gas-is-heat", Help = "The temperature stays the same until t₃." } },
                Show = Run(() => T2 - 2, () => T2 + 14, "New molecules come in from the top. Which reaction needs them? Watch the two arrows.")
            });
            Questions.Add(warmer = new Question
            {
                Number = "2.5", Concept = "Temperature from the rates", Marks = 2, Ask = "Was the temperature INCREASED or DECREASED at t₃? Choose the answer with the right reason.",
                Options = new[] { $"{up}, because both rates {rise} suddenly", $"{down}, because both rates {rise} suddenly", $"{up}, because only the forward rate {more}", $"{down}, because the two rates become equal again" }, Why = $"{(hot ? "A higher" : "A lower")} temperature makes BOTH reactions {(hot ? "faster: more" : "slower: fewer")} molecules have enough kinetic energy, so there are {(hot ? "more" : "fewer")} effective collisions per unit time.",
                Slips = { new Slip { Option = 1, Code = "heat-slows-down", Help = "What does a higher temperature do to the rate of any reaction?" }, new Slip { Option = 2, Code = "heat-one-way", Help = "Look at both curves at the moment t₃." }, new Slip { Option = 3, Code = "reads-after-change", Help = "The rates become equal after every change. Look at the moment t₃ itself." } },
                Show = Run(() => T3 - 2, () => T3 + 12, "Watch both arrows at t₃. What does the speed of the molecules do?")
            });
            Questions.Add(new Question
            {
                Number = "2.6", Concept = "Exothermic from the rates", Marks = 3, Ask = "Is the forward reaction EXOTHERMIC or ENDOTHERMIC? Use the graph just after t₃, and choose the full explanation.",
                Options = new[]
                {
                    hot ? "EXOTHERMIC: the reverse rate is higher than the forward rate, and an increase in temperature favours the endothermic reaction" : "EXOTHERMIC: the forward rate is higher than the reverse rate, and a decrease in temperature favours the exothermic reaction",
                    hot ? "ENDOTHERMIC: the reverse rate is higher than the forward rate, and an increase in temperature favours the exothermic reaction" : "ENDOTHERMIC: the forward rate is higher than the reverse rate, and a decrease in temperature favours the endothermic reaction",
                    hot ? "ENDOTHERMIC: the forward rate is higher than the reverse rate, and an increase in temperature favours the endothermic reaction" : "ENDOTHERMIC: the reverse rate is higher than the forward rate, and a decrease in temperature favours the exothermic reaction",
                    $"EXOTHERMIC: both rates {rise}, and that happens only in exothermic reactions"
                },
                Why = hot ? "Just after t₃ the reverse curve lies above the forward curve, so the reverse reaction is favoured. Heat favours the endothermic reaction. So the reverse reaction is endothermic, and the forward reaction is exothermic." : "Just after t₃ the forward curve lies above the reverse curve, so the forward reaction is favoured. Cooling favours the exothermic reaction. So the forward reaction is exothermic.",
                Slips = { new Slip { Option = 1, Code = "exo-endo-swapped", Help = "Le Chatelier: the system opposes the change. Which reaction uses up heat, and which one produces heat?" }, new Slip { Option = 2, Code = "misread-curves", Help = "Find out again which curve is on top just after t₃." }, new Slip { Option = 3, Code = "both-rates-means-exo", Help = "Both rates change like that in every reversible reaction. Which rate changes MORE?" } },
                Show = Freeze(() => T3 + 0.6, "This is the moment just after t₃. Compare the lengths of the two arrows.")
            });
            Questions.Add(last = new Question
            {
                Number = "2.7", Concept = "Catalyst on a rate graph", Marks = 2, Ask = "What change was made at t₄? Choose the answer with the right reason.",
                Options = new[] { "A catalyst was added, because both rates increase equally", "The temperature was increased, because both rates increase", "More CO was added, because the forward rate increases", "CH₃OH was removed, because the rates are equal" }, Why = "A catalyst lowers the activation energy of both reactions, and both rates increase by the same amount. The system is still at equilibrium.",
                Slips = { new Slip { Option = 1, Code = "catalyst-or-heat", Help = "Compare t₄ with t₃. When the temperature changes, do the two rates change equally?" }, new Slip { Option = 2, Code = "catalyst-or-gas", Help = "If CO is added, only one rate jumps at that moment." }, new Slip { Option = 3, Code = "catalyst-or-gas", Help = "If CH₃OH is removed, one rate must drop." } },
                Show = Run(() => T4 - 3, () => Last, "Watch both arrows at t₄. Do they still have the same length?"), Prove = Run(() => T4 - 3, () => Last, "You can see the grains of the catalyst now. Both arrows grow equally.")
            });
            Questions.Add(new Question
            {
                Number = "2.8", Concept = "Catalyst, Kc and yield", Marks = 2, Ask = "How does the change at t₄ affect the amount of CH₃OH and the value of Kc?",
                Options = new[] { "Both REMAIN THE SAME", "Both INCREASE", "The amount of CH₃OH INCREASES, and Kc REMAINS THE SAME", "The amount of CH₃OH REMAINS THE SAME, and Kc INCREASES" }, Why = "The two rates stay equal, so no concentration changes. The temperature is constant, so Kc is constant too.",
                Slips = { new Slip { Option = 1, Code = "rate-changes-kc", Help = "A faster reaction does not mean more product. Are the two rates still equal?" }, new Slip { Option = 2, Code = "catalyst-sets-yield", Help = "CH₃OH forms faster. What happens to the rate at which it is used?" }, new Slip { Option = 3, Code = "catalyst-changes-kc", Help = "What is the only condition that changes Kc?" } }
            });
        }
    }
}
