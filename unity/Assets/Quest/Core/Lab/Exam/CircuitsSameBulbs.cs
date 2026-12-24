using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Three identical bulbs connected in three ways, side by side.</summary>
    public class CircuitsSameBulbs : CircuitsProblem
    {
        double emf, ohm;
        CircuitsPart w, zb;
        Question brightest, power, order, extra, unscrew, total;

        double Full => emf * emf / ohm;
        double Half => emf * emf / 4 / ohm;

        public override string Id => "exam-circuit-same-bulbs";
        public override string Title => "Identical bulbs, different brightness";
        public override string Aim => "Compare the brightness of identical bulbs in three circuits, and predict what happens when a bulb is added or taken out.";
        public override string[] Problem => new[]
        {
            "Three identical bulbs, X, Y and Z, are connected in three ways, as shown in circuits A, B and C.",
            $"Each battery has an emf of {Num(emf)} V and negligible internal resistance. The resistance of each bulb is {Num(ohm)} Ω, and it stays constant.",
            "Circuit A also has an empty holder, W, for a fourth bulb of the same kind."
        };
        protected override string Try => "Put bulb W in and take bulb Z out. Watch the moving charge.";
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 8.2", "NSC November 2025 P1, question 1.8", "NSC February/March 2017 P1, question 8.1" };
        public override string[] DataSheet => new[] { "R = V / I", "P = VI = I²R = V² / R", "R<sub>s</sub> = R₁ + R₂ + ...", "1/R<sub>p</sub> = 1/R₁ + 1/R₂ + ..." };
        protected override bool Lit(CircuitsPart bulb)
        {
            if (!brightest.Closed) return false;
            if (bulb.Middle.X < -0.8) return w.Open || extra.Closed;                                                        // circuit A
            return bulb.Middle.X > 1 || (bulb.Name == "X" || order.Closed) && (!zb.Open || unscrew.Closed);                 // C, and B
        }

        protected override void Build()
        {
            emf = new[] { 6, 9, 12 }[Random.Next(3)]; ohm = new[] { 5, 6, 8, 10 }[Random.Next(4)]; Pace = 0.45 * ohm / emf; Lift = 2.2 / emf;
            const double top = 1.3, low = -1.2;
            CircuitsPart Bulb(string n, double x, double from, double to) => Lamp(n, ohm, Full, x, from, x, to, -1);
            double x0 = -3.1, gap = 0.68;                                          // A: X and Y in series, in parallel with Z
            Battery("", null, emf, 0, x0, low, x0, top); Bulb("X", x0 + gap, top, 0.05); Bulb("Y", x0 + gap, 0.05, low); Bulb("Z", x0 + 2 * gap, top, low);
            w = Bulb("W", x0 + 3 * gap, top, low); w.Open = w.Taken = true; Wire(x0, top, x0 + 3 * gap, top); Wire(x0, low, x0 + 3 * gap, low);
            x0 = -0.5; gap = 0.62;                                                 // B: X in series with Y and Z in parallel
            Battery("", null, emf, 0, x0, low, x0, top); Bulb("X", x0 + gap, top, 0.05); Bulb("Y", x0 + gap, 0.05, low); zb = Bulb("Z", x0 + 2 * gap, 0.05, low); zb.Taken = true;
            Wire(x0, top, x0 + gap, top); Wire(x0 + gap, 0.05, x0 + 2 * gap, 0.05); Wire(x0, low, x0 + 2 * gap, low);
            x0 = 1.22; gap = 0.63;                                                  // C: all in parallel
            Battery("", null, emf, 0, x0, low, x0, top); for (int i = 0; i < 3; i++) Bulb("XYZ".Substring(i, 1), x0 + (i + 1) * gap, top, low);
            Wire(x0, top, x0 + 3 * gap, top); Wire(x0, low, x0 + 3 * gap, low);
            Assemble(0, 10.9, 0.98);
            Heading("A", -2.08, -1.52); Heading("B", 0.12, -1.52); Heading("C", 2.21, -1.52);
            var add = Button("w", "Bulb W", () => { w.Open = !w.Open; Change(); Message = w.Open ? "Holder W is empty again." : "Bulb W is in circuit A now. Look at the charge in X." + (extra.Closed ? "" : Dark + "1.4."); }); add.Text = () => w.Open ? "Circuit A: put in bulb W" : "Circuit A: take out bulb W";
            var take = Button("z", "Bulb Z", () => { zb.Open = !zb.Open; Change(); Message = zb.Open ? "Bulb Z is out of circuit B. Look at the charge in X and Y." + (unscrew.Closed ? "" : Dark + "1.5.") : "Bulb Z is back in circuit B."; }); take.Text = () => zb.Open ? "Circuit B: put Z back" : "Circuit B: take out bulb Z";
            w.Prop.Tap = "w"; zb.Prop.Tap = "z";
            Ask();
            Message = "The bulbs stay dark until you have answered the questions about them. Use the moving charge and the heights to predict how bright they are.";
        }
        const string Dark = " The bulbs stay dark until you have answered question ";
        protected override void Reset() { w.Open = true; zb.Open = false; }

        void Ask()
        {
            Questions.Add(brightest = new Question
            {
                Number = "1.1", Concept = "Brightest bulb", Marks = 3, Ask = "In which circuit does bulb X burn the brightest? Choose the answer with the right reason.",
                Options = new[]
                {
                    "C: the potential difference across X equals the emf, and P is directly proportional to V²",
                    "A: X is in series with only one other bulb, so it has the largest current",
                    "B: X is the only bulb that has the whole current of the battery",
                    "All the same: the bulbs and the batteries are identical"
                },
                Why = "In C the potential difference across X is the full emf. In A it is only half of the emf, and in B two thirds. R is the same, so P = V² / R is largest in C.",
                Slips =
                {
                    new Slip { Option = 1, Code = "series-larger", Help = "In A, X and Y must share the potential difference of the battery." }, new Slip { Option = 2, Code = "whole-current", Help = "X does have the whole current in B. But is that current larger than the current of X in the other circuits?" },
                    new Slip { Option = 3, Code = "identical", Help = "Identical bulbs differ in brightness when their potential differences differ." }
                },
                Show = See("Compare how far the charge goes down in bulb X in each circuit.", true),
                Prove = See("Compare X in the three circuits now. In circuit B, Y and Z stay dark until you have answered question 1.3.", false)
            });
            Questions.Add(power = new Question
            {
                Number = "1.2", Concept = "Power of a bulb in series", Marks = 4, Unit = "W", Ask = "Calculate the power dissipated by bulb X in circuit A.", Answer = () => Half,
                Slips =
                {
                    new Slip { Code = "full-emf", Value = () => Full, Help = "X shares the potential difference with Y." }, new Slip { Code = "both-bulbs", Value = () => 2 * Half, Help = "That is the power of X and Y together." }, new Slip { Code = "current-only", Value = () => emf / (2 * ohm), Help = "That is the current in X. Now calculate the power." }
                },
                Working = () => new[] { "X and Y are identical and in series, so each has half of the emf.", $"V<sub>X</sub> = {Num(emf)} / 2 = {Num(emf / 2)} V", "P = V² / R", $"P = ({Num(emf / 2)})² / {Num(ohm)} = {Num(Half)} W" },
                Show = See("In circuit A, follow the charge down through X and Y. Then follow it down through Z.", true)
            });
            Questions.Add(order = new Question
            {
                Number = "1.3", Concept = "Bulbs before and after a branch", Marks = 2, Ask = "In circuit B, how does the brightness of X compare with that of Y? Choose the answer with the right reason.",
                Options = new[] { "X is brighter, because the current in X splits between Y and Z", "Y is brighter, because it is in a parallel part", "They are equally bright, because they are identical", "X is brighter, because it uses up some of the current first" },
                Why = "The current in X is twice the current in Y. P = I²R and R is the same, so X has four times the power of Y.",
                Slips = { new Slip { Option = 1, Code = "parallel-brighter", Help = "Compare the current in Y with the current in X." }, new Slip { Option = 2, Code = "identical", Help = "Do they have the same current?" }, new Slip { Option = 3, Code = "current-used-up", Help = "Current is not used up. It divides at the branch point." } },
                Show = See("In circuit B, compare the speed of the charge in X with the speed in Y.", false),
                Prove = See("Compare X and Y in circuit B.", false)
            });
            Questions.Add(extra = new Question
            {
                Number = "1.4", Concept = "Another bulb in parallel", Marks = 2, Ask = "Bulb W is now put into its holder in circuit A. How does the brightness of X change? Choose the answer with the right reason.",
                Options = new[] { "It remains the same, because the potential difference across X does not change", "It decreases, because the current is now shared by more bulbs", "It increases, because the current in the battery increases", "It decreases, because the total resistance increases" },
                Why = "The battery has no internal resistance, so the potential difference across each branch stays equal to the emf. The battery just supplies more current.",
                Slips = { new Slip { Option = 1, Code = "battery-constant-current", Help = "A battery does not supply a fixed current. Each new branch takes its own extra current." }, new Slip { Option = 2, Code = "all-get-more", Help = "The current in the battery does increase. Where does the extra current go?" }, new Slip { Option = 3, Code = "more-resistance", Help = "One more branch in parallel makes the total resistance smaller." } },
                Show = () => { See("Bulb W is in circuit A. Compare the slope and the charge of X with how they were. Use the button to take W out again.", true)(); w.Open = false; Change(); },
                Prove = () => { See("Take W out and put it back. X does not change.", false)(); w.Open = false; Change(); }
            });
            Questions.Add(unscrew = new Question
            {
                Number = "1.5", Concept = "A bulb is taken out", Marks = 3, Ask = "Bulb Z is taken out of circuit B. How does the brightness of X and of Y change?",
                Options = new[] { "X decreases and Y increases", "X increases and Y decreases", "X remains the same and Y increases", "X and Y both go out" },
                Why = "Without Z the total resistance is larger, so the current in X decreases. X and Y now share the emf equally, so Y has half of it instead of one third.",
                Slips = { new Slip { Option = 1, Code = "swapped", Help = "Without Z, is the total resistance larger or smaller? What does that do to the current in X?" }, new Slip { Option = 2, Code = "x-unchanged", Help = "X is in series with all the others. The current in the battery changes, so X changes." }, new Slip { Option = 3, Code = "all-out", Help = "There is still a complete path through X and Y." } },
                Show = () => { See("Bulb Z is out of circuit B. Look at the heights of the slopes of X and Y. Use the button to put Z back, and compare.", true)(); zb.Open = true; Change(); },
                Prove = () => { See("Put Z back and take it out again. Watch X and Y in circuit B.", false)(); zb.Open = true; Change(); }
            });
            Questions.Add(total = new Question
            {
                Number = "1.6", Concept = "Current in the battery", Marks = 3, Unit = "A", Ask = "Calculate the current in the battery of circuit C.", Answer = () => 3 * emf / ohm,
                Slips = { new Slip { Code = "one-bulb", Value = () => emf / ohm, Help = "That is the current in one bulb." }, new Slip { Code = "as-series", Value = () => emf / (3 * ohm), Help = "In circuit C the bulbs are in parallel." } },
                Working = () => new[] { "The potential difference across each bulb is the emf.", $"I = V / R = {Num(emf)} / {Num(ohm)} = {Num(emf / ohm)} A in each bulb", $"I = 3 × {Num(emf / ohm)} = {Num(3 * emf / ohm)} A" },
                Show = See("In circuit C, look how the charge splits at each branch point.", false)
            });
        }
    }
}
