using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two bulbs that must work as rated, and what happens to one when the other burns out.</summary>
    public class CircuitsRatedBulbs : CircuitsProblem
    {
        // P₁, V₁, P₂, V₂, series resistor, r. The emf follows from these.
        static readonly double[][] Sets = { new[] { 9, 6, 12, 12, 2, 0.4 }, new[] { 9, 6, 18, 18, 3, 0.6 }, new[] { 9, 6, 24, 24, 4, 0.8 }, new[] { 16, 8, 18, 18, 4, 0.5 }, new[] { 12, 6, 18, 18, 4, 0.5 } };
        double p1, v1, p2, v2, rs, r; double tariff; int hours; double fail = -1;
        CircuitsPart l1, l2, a1, a2;
        Question second, main, series, emfQ, after;

        double I1 => p1 / v1;
        double I2 => p2 / v2;
        double I => I1 + I2;
        double Rx => (v2 - v1) / I1;
        double Emf => v2 + I * (rs + r);
        double Rl2 => v2 / I2;
        double Alone => Emf / (Rl2 + rs + r);
        static string Rand(double v) => "R" + v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        double Energy => (p1 + p2) / 1000 * hours;          // kWh

        public override string Id => "exam-circuit-rated-bulbs";
        public override string Title => "Two rated bulbs, and one burns out";
        public override string Aim => "Use the ratings of two bulbs to find currents, a resistance, the emf and the cost. Then find out what happens when one bulb burns out.";
        public override string[] Problem => new[]
        {
            $"Two light bulbs have these ratings. L₁: {Num(p1)} W, {Num(v1)} V. L₂: {Num(p2)} W, {Num(v2)} V.",
            $"They are connected to a battery with an internal resistance of {Num(r)} Ω, as shown. Resistor R₁ is chosen so that both bulbs work exactly as rated. The resistance of R₂ is {Num(rs)} Ω.",
            "The ammeters and the connecting wires have negligible resistance. The resistance of each bulb stays constant."
        };
        protected override string Try => "Press the button to let L₁ burn out. Watch the meters, the bulbs and the moving charge.";
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 8", "NSC May/June 2019 P1, question 8", "NSC May/June 2016 P1, question 9" };

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; p1 = x[0]; v1 = x[1]; p2 = x[2]; v2 = x[3]; rs = x[4]; r = x[5]; tariff = 3 + 0.2 * Random.Next(0, 5); hours = 50 * Random.Next(3, 9);
            Lift = 2.2 / Emf; Pace = 1.4 / I;
            Battery("emf", $"r = {Num(r)} Ω", Emf, r, -0.7, 1.35, 2.6, 1.35);
            Resistor($"R₂ = {Num(rs)} Ω", rs, -2.6, 1.35, -2.6, 0, 1).At = 0.68;
            a1 = Ammeter("A₁", -2.6, 1.35, -0.7, 1.35, 1, () => !(l1.Open ? after : main).Closed); a1.At = 0.72;
            a2 = Ammeter("A₂", 2.6, 0, 0.6, 0, 1, () => !(l1.Open ? after : second).Closed);
            l2 = Lamp("L₂", Rl2, p2, 0.6, 0, -2.6, 0);
            Resistor("R₁", Rx, 2.6, -1.3, 0.6, -1.3); l1 = Lamp("L₁", v1 / I1, p1, 0.6, -1.3, -2.6, -1.3);
            Wire(2.6, 1.35, 2.6, 0, 2.6, -1.3); Wire(-2.6, 0, -2.6, -1.3);
            l1.At = l2.At = 0.38;
            Assemble();
            var burn = Button("burn", "L₁ burns out", () => { bool out_ = l1.Open; Reset(); l1.Open = !out_; Change(); Message = l1.Open ? "L₁ is an open circuit now. Look at L₂." : "Both bulbs are new, and work as rated."; });
            burn.Text = () => l1.Open ? "Put in new bulbs" : "Let L₁ burn out";
            Ask();
            Message = "Both bulbs work as rated. Follow the charge through each branch.";
        }
        protected override void Reset() { l2.Open = false; fail = -1; }
        protected override void Pose(double dt)
        {
            if (fail > 0 && (fail -= dt) <= 0) { l2.Open = true; Change(); Message = "L₂ had more than its rated power, so it burnt out too. Both bulbs are off."; }
            base.Pose(dt);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define power", Marks = 2, Ask = "Define the term power.",
                Options = new[] { "The rate at which work is done", "The work done on each unit of charge", "The total energy that is transferred", "The rate at which charge flows" },
                Why = "Power is work done or energy transferred per unit time. A bulb of 1 W uses 1 J of energy in each second.",
                Slips = { new Slip { Option = 1, Code = "work-per-charge", Help = "Work per unit charge is potential difference." }, new Slip { Option = 2, Code = "energy", Help = "Two bulbs can use the same energy in different times. Which one has more power?" }, new Slip { Option = 3, Code = "current", Help = "The rate of flow of charge is current." } }
            });
            Questions.Add(second = new Question
            {
                Number = "1.2.1", Concept = "Current in the second bulb", Marks = 3, Unit = "A", Ask = "Calculate the reading on ammeter A₂.", Answer = () => I2,
                Slips = { new Slip { Code = "upside-down", Value = () => v2 / p2, Help = "P = VI, so I = P ÷ V." }, new Slip { Code = "wrong-bulb", Value = () => I1, Help = "A₂ is in the branch of L₂." } },
                Working = () => new[] { "P = VI", $"{Num(p2)} = {Num(v2)}I", $"I = {Num(I2)} A" },
                Show = See("Find A₂. Which bulb does its current go through?", false, (l1, true)),
                Prove = See("Read A₂ now.", false, (l1, true))
            });
            Questions.Add(main = new Question
            {
                Number = "1.2.2", Concept = "Current in the battery", Marks = 3, Unit = "A", Ask = "Calculate the reading on ammeter A₁.", Answer = () => I,
                Slips = { new Slip { Code = "one-bulb-only", Value = () => I1, Help = "That is the current in L₁ only. A₁ carries the current of both branches." } },
                Working = () => new[] { "For L₁: P = VI", $"{Num(p1)} = {Num(v1)}I, so I = {Num(I1)} A", $"A₁ = {Num(I1)} + {Num(I2)} = {Num(I)} A" },
                Show = See("Look at the two branch points. The current splits at one and joins again at the other. Where is A₁?", false, (l1, true)),
                Prove = See("Read A₁ now. It is the sum of the currents in the two branches.", false, (l1, true))
            });
            Questions.Add(series = new Question
            {
                Number = "1.2.3", Concept = "Resistor in series with a bulb", Marks = 4, Unit = "Ω", Ask = "Calculate the resistance of R₁.", Answer = () => Rx,
                Slips =
                {
                    new Slip { Code = "whole-branch", Value = () => v2 / I1, Help = "That is the resistance of the whole branch. L₁ is a part of it." },
                    new Slip { Code = "bulb-resistance", Value = () => v1 / I1, Help = "That is the resistance of bulb L₁." },
                    new Slip { Code = "total-current", Value = () => (v2 - v1) / I, Help = "The current in R₁ is the same as the current in L₁, not the total current." }
                },
                Working = () => new[] { $"The two branches are in parallel, so V<sub>R1</sub> + V<sub>L1</sub> = V<sub>L2</sub>", $"V<sub>R1</sub> = {Num(v2)} − {Num(v1)} = {Num(v2 - v1)} V", "R = V / I", $"R₁ = {Num(v2 - v1)} / {Num(I1)} = {Num(Rx)} Ω" },
                Show = See("Both branches start at the same height and end at the same height. In the front branch the charge goes down in two steps.", true, (l1, true))
            });
            Questions.Add(emfQ = new Question
            {
                Number = "1.2.4", Concept = "Emf of the battery", Marks = 4, Unit = "V", Ask = "Calculate the emf of the battery.", Answer = () => Emf,
                Slips =
                {
                    new Slip { Code = "left-out-series", Value = () => v2 + I * r, Help = "R₂ carries the whole current too." }, new Slip { Code = "left-out-internal", Value = () => v2 + I * rs, Help = "That is the potential difference across the terminals. Add the volts lost inside the battery." },
                    new Slip { Code = "added-bulbs", Value = () => v1 + v2 + I * (rs + r), Help = "The bulbs are in different branches. Go down one branch only." }
                },
                Working = () => new[] { "emf = V<sub>ext</sub> + Ir", $"V<sub>R2</sub> = IR₂ = ({Num(I)})({Num(rs)}) = {Num(I * rs)} V", $"emf = ({Num(v2)} + {Num(I * rs)}) + ({Num(I)})({Num(r)})", $"emf = {Num(Emf)} V" },
                Show = See("Start at the red emf line and go down one way only: r, then one branch, then R₂. How many slopes are there?", true, (l1, true))
            });
            Questions.Add(after = new Question
            {
                Number = "1.3", Concept = "Bulb left after a burn-out", Marks = 5, Unit = "A", Within = 0.015, Ask = $"Bulb L₁ burns out. Calculate the current that would now flow in L₂. Compare it with the rated current of {Num(I2)} A: will L₂ keep working?", Answer = () => Alone,
                Slips =
                {
                    new Slip { Code = "same-current", Value = () => I2, Help = "The circuit has changed: the branch of L₁ carries no current. Start again from emf = I(R + r)." }, new Slip { Code = "total-current", Value = () => I, Help = "The total resistance changed, so the current in the battery changed too." },
                    new Slip { Code = "left-out-internal", Value = () => Emf / (Rl2 + rs), Help = "Include the internal resistance." }
                },
                Working = () => new[]
                {
                    $"R<sub>L2</sub> = V / I = {Num(v2)} / {Num(I2)} = {Num(Rl2)} Ω", "emf = I(R + r)", $"{Num(Emf)} = I({Num(Rl2)} + {Num(rs)} + {Num(r)})", $"I = {Num(Alone)} A",
                    $"This is more than {Num(I2)} A. The power of L₂ would be {Num(Alone * Alone * Rl2)} W, but it is rated {Num(p2)} W. So L₂ burns out too."
                },
                Show = See("L₁ has burnt out, so its branch carries no current. Which slopes are left? Compare L₂ with how it looked before.", true, (l1, false)),
                Prove = () => { See("L₂ is much brighter than its rating allows. Watch it.", false, (l1, false))(); fail = 3.5; }
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Cost of electricity", Marks = 3, Unit = "rand", Ask = $"New bulbs are put in, and both work as rated for {hours} hours. Electrical energy costs {Rand(tariff)} per kWh. Calculate the cost of the energy used by the two bulbs.",
                Answer = () => Math.Round(Energy * tariff, 2),
                Slips = { new Slip { Code = "watts-not-kilowatts", Value = () => Energy * 1000 * tariff, Help = "Change the power to kilowatts first." }, new Slip { Code = "one-bulb", Value = () => p2 / 1000 * hours * tariff, Help = "Both bulbs use energy." } },
                Working = () => new[] { $"P = {Num(p1)} + {Num(p2)} = {Num(p1 + p2)} W = {Num((p1 + p2) / 1000, 3)} kW", "W = PΔt", $"W = ({Num((p1 + p2) / 1000, 3)})({hours}) = {Num(Energy, 3)} kWh", $"Cost = ({Num(Energy, 3)})({Num(tariff)}) = {Rand(Energy * tariff)}" }
            });
        }
    }
}
