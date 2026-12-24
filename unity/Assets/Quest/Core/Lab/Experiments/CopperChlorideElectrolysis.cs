using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Electrolysis of copper(II) chloride solution between carbon rods. The left rod is on the + terminal, so it is the
    /// anode: 2Cl⁻ → Cl₂ + 2e⁻. The right rod is the cathode: Cu²⁺ + 2e⁻ → Cu. Its mass is measured at different times.
    /// </summary>
    public class CopperChlorideElectrolysis : Experiment
    {
        const double Volume = 0.25, Strength = 0.5, Speed = 2;       // dm³, mol·dm⁻³, minutes of the experiment in one second
        double minutes, deposited, rod, phase, weighing = -1, wet, bleached, shownMass, weighed, smell;
        bool on, recorded;
        Prop beaker, supply, balance, anode, cathode, paper;
        LabSlider current;
        LabChoice litmus;
        Lead red, black;
        Emitter chlorine, gas;
        Sign amps, scale, ions;

        public override string Id => "electrolysis-copper-chloride";
        public override string Title => "Electrolysis of copper(II) chloride solution";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Identify the products at the two electrodes, and find how the mass of copper changes with time.";
        public override string[] Method => new[]
        {
            "Choose a current. Keep it the same for all your readings.", "Switch on. Watch both carbon rods.", "Hold damp blue litmus paper near each rod in turn.",
            "Switch off and record. The right-hand rod is rinsed, dried and weighed for you.", "Switch on again for longer. Take at least four readings."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Time that the current flows"), ("Dependent", "Mass of copper on the cathode"), ("Controlled", "Current, concentration of the solution, size of the electrodes") };
        public override string[] Safety => new[] { "Chlorine is poisonous. Work in a fume cupboard and use only a small current.", "Copper(II) chloride is harmful if swallowed. Wear gloves and goggles.", "Switch off before you touch the electrodes." };
        public override string Model => "One second is two minutes. All the current makes copper and chlorine. In a real cell some copper may fall off the rod, and some chlorine stays in the water.";
        public override string[] DataSheet => new[] { "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V", "n = m / M", "M(Cu) = 63,5 g·mol⁻¹", "1 mol of gas has a volume of 22,4 dm³ at STP" };

        protected override void Build()
        {
            rod = 17.6 + 0.1 * Random.Next(0, 12) + 0.01 * Random.Next(0, 10);
            Scene.Look(0.68, 1.2, 0, 6.7, 8, 11);
            beaker = Scene.Add("CellBeaker"); beaker.Liquid.Volume = 330;
            Scene.Add("RodHolder");
            anode = Scene.Add("GraphiteRod", -0.2, 0.1, 0); cathode = Scene.Add("GraphiteRod", 0.2, 0.1, 0);
            anode["Copper"].Visible = false; cathode.Tap = "switch";
            Scene.Add("MeterStool", 0, 0, 1.15);
            supply = Scene.Add("PowerSupply", 0, 1.5, 1.15); supply.Scale = 0.65; supply.Tap = "switch";
            amps = Scene.Display(supply, "Display", 0.2, "7CF29A");
            Terminal("+", "Plus", "B91C1C"); Terminal("−", "Minus", "111827");
            balance = Scene.Add("Balance", 1.55, 0, 0.15);
            scale = Scene.Display(balance, "Display", 0.17, "7CF29A");
            paper = Scene.Add("RedoxLitmus"); paper.Tap = "litmus";
            Scene.Label("CuCl₂ solution", 0, 0.03, -0.7, 0.12); ions = Scene.Label("", 0, -0.14, -0.7, 0.12, "1550A8");
            red = new Lead(Scene, Redox.Red, 0.12); black = new Lead(Scene, Redox.Black, 0.12);
            chlorine = Scene.Emit(new Emitter { Size = 0.017, Colour = "E4EC9C", Life = 1.6, Spread = 0.06, Wander = 0.04, Speed = new V3(0, 0.32, 0), Ceiling = 0.62, Alpha = 0.9 });
            gas = Scene.Emit(new Emitter { Size = 0.035, Grow = 0.05, Colour = "D3DE7A", Life = 1.8, Spread = 0.1, Wander = 0.06, Speed = new V3(-0.05, 0.16, 0), Alpha = 0.22 });

            current = Slider("current", "Current", 0.4, 1, 0.1, 0.6, "A"); current.Enabled = () => minutes == 0;
            var sw = Button("switch", "Switch on", () =>
            {
                on = !on; recorded = false;
                Message = on ? "The current flows. Compare the two rods." : "Switched off. Record now, and the rod will be dried and weighed.";
            }, true);
            sw.Text = () => on ? "Switch off" : "Switch on"; sw.Enabled = () => weighing < 0 && minutes < 120;
            litmus = Choice("litmus", "Damp blue litmus paper", new[] { "Away", "Left rod", "Right rod" }, () => { wet = bleached = 0; Message = litmus.Index == 0 ? "The litmus paper is away." : on || smell > 0.3 ? "Watch the paper." : "Switch on, so that there is something to test."; });
            var again = Button("fresh", "Start again with clean rods", Fresh); again.Enabled = () => minutes > 0 && Table.Rows.Count == 0 || Table.Rows.Count > 0 && CanDelete && !on && weighing < 0;
            Read("Current", () => amps.Text);
            Read("Time", () => Num(minutes, 0) + " min");
            Table.Columns = new[] { new Column("Time", "min", 0), new Column("Mass of rod", "g", 2), new Column("Mass of copper", "g", 2) };
            Table.Needed = 4; Table.MaxRows = 8;
            Message = $"The clean cathode rod has a mass of {Num(rod)} g. Choose a current and switch on.";
            Ask(); Questions.Shuffle(Random);
        }

        void Terminal(string sign, string anchor, string colour) { var a = supply.Model.Anchors[anchor]; Scene.Signs.Add(new Sign { Id = "pole" + anchor, Text = sign, Parent = supply, At = new V3(a.X, 0.55, -0.64), Size = 0.22, Colour = colour }); }

        void Fresh()
        {
            on = false; minutes = deposited = smell = 0; recorded = false; Table.Rows.Clear(); litmus.Set(0);
            Message = $"Clean rods and fresh solution. The cathode rod has a mass of {Num(rod)} g.";
        }

        protected override void Tick(double dt)
        {
            if (on)
            {
                double step = Math.Min(dt * Speed, 120 - minutes);
                minutes += step; deposited += current.Value * step * 60 / (2 * Redox.Faraday) * 63.5;
                if (minutes >= 120) { on = false; Message = "Two hours have passed, so the supply switched off."; }
            }
            smell = Ease(smell, on ? 1 : 0, on ? 1.2 : 0.5, dt);
            if (litmus.Index == 1 && smell > 0.3) { wet = Math.Min(1, wet + dt / 1.2); if (wet >= 1) bleached = Math.Min(1, bleached + dt / 3); if (bleached >= 1 && wet < 2) { wet = 2; Message = "Look at the paper. Note both changes that you saw."; } }
            else if (litmus.Index == 2 && on && wet < 1) { wet += dt / 3; if (wet >= 1) Message = "The paper stays blue at this rod."; }
            Draw(dt);
        }

        void Draw(double dt)
        {
            // Blue copper(II) ions are used up at the cathode.
            double left = Strength - deposited / 63.5 / Volume;
            beaker.Liquid.Colour = Mix("D5ECF2", "1488C8", Math.Pow(left / Strength, 1.6)); beaker.Liquid.Alpha = 0.2 + 0.12 * left / Strength;
            double thick = Math.Min(1, deposited / 1.6);
            cathode["Copper"].Visible = deposited > 0.004;
            cathode["Copper"].Scale = new V3(0.95 + 0.8 * thick, 1, 0.95 + 0.8 * thick);
            cathode["Copper"].Colour = Mix("8A4A2A", "DB6A2E", Math.Min(1, deposited / 0.15));

            var home = new V3(0.2, 0.1, 0);
            if (weighing >= 0)
            {
                weighing += dt;
                // Up, across to the pan, rest, and back.
                double go = Math.Min(1, weighing / 1.2), back = Math.Min(1, Math.Max(0, (weighing - 2.6) / 1.2)), k = Smooth(go) - Smooth(back);
                var pan = balance.Anchor("Pan") + new V3(0.65, 0.09, 0);
                cathode.At = V3.Lerp(home, pan, k) + V3.Up * (1.35 * Math.Sin(Math.PI * Math.Min(1, Math.Max(0, k)))); cathode.Turn = new V3(0, 0, 90 * k);
                shownMass = k > 0.97 ? weighed : 0;
                if (weighing > 3.8) { weighing = -1; cathode.At = home; cathode.Turn = V3.Zero; shownMass = 0; }
            }
            scale.Text = Redox.Fixed(shownMass, 2) + " g";
            amps.Text = Redox.Fixed(on ? current.Value : 0, 1) + " A";
            supply["Knob"].Turn = new V3(0, 0, -200 * (current.Value - 0.4) / 0.6);

            red.Join(supply.Anchor("Plus"), anode.Anchor("Clip"));
            black.Join(supply.Anchor("Minus"), new V3(0.2, 0.1 + 1.56, 0)); black.Visible = weighing < 0;
            chlorine.At = new V3(-0.2, 0.14, 0); chlorine.Rate = on ? 30 * current.Value : 0;
            gas.At = new V3(-0.24, 0.64, 0); gas.Rate = on ? 16 * current.Value : 0;

            Scene.Dots.Clear(); ions.Text = on ? "← Cl⁻   Cu²⁺ →" : "";
            if (on)
            {
                phase += dt * (0.8 + current.Value);
                red.Carry(Scene.Dots, phase, false, 4, 0.036); black.Carry(Scene.Dots, phase, true, 4, 0.036);     // from the anode to +, and from − to the cathode
                for (int i = 0; i < 8; i++)
                {
                    double t = (phase * 0.22 + i / 8.0) % 1, y = 0.17 + 0.05 * i, wave = 0.05 * Math.Sin(i * 5 + t * 6);
                    Scene.Dots.Add(new Dot { At = new V3(-0.1 + 0.24 * t, y, -0.16 + 0.1 * t + wave * 0.4), Size = 0.034, Colour = "1550A8", Alpha = Math.Min(1, 5 * (1 - t)) });
                    Scene.Dots.Add(new Dot { At = new V3(0.1 - 0.24 * t, y + 0.025, -0.16 + 0.1 * t - wave * 0.4), Size = 0.034, Colour = "22A34A", Alpha = Math.Min(1, 5 * (1 - t)) });
                }
            }

            // The paper is held inside the beaker, just above the solution.
            paper.Visible = true;
            var hold = litmus.Index == 0 ? new V3(-0.95, 0.02, -0.75) : new V3(litmus.Index == 1 ? -0.26 : 0.26, 0.66, -0.13);
            paper.At = hold; paper.Turn = litmus.Index == 0 ? new V3(84, 0, 0) : new V3(0, litmus.Index == 1 ? 180 : 0, 0);
            string colour = "4B6FC4";
            if (litmus.Index == 1) colour = bleached > 0 ? Mix("D9455F", "F6F1EC", bleached) : Mix(colour, "D9455F", Math.Min(1, wet));
            paper["Paper"].Colour = colour;
        }
        static double Smooth(double t) => t * t * (3 - 2 * t);

        protected override Cell[] Measure()
        {
            if (minutes == 0) { Message = "No current has flowed yet. Switch on first."; return null; }
            if (on) { Message = "Switch off before you take out the rod."; return null; }
            if (weighing >= 0 || recorded) { Message = "You have already weighed the rod at this time. Switch on again for longer."; return null; }
            recorded = true; weighing = 0;
            double mass = weighed = Math.Round(rod + deposited + Wobble(0.012), 2);
            Message = Table.Rows.Count < 3 ? "The dry rod is weighed. Switch on again for longer." : "Weighed. You can answer the questions, or take more readings.";
            return new Cell[] { Math.Round(minutes), mass, mass - rod };
        }

        public override Graph Graph() => Table.Rows.Count < 2 ? null : new Graph
        {
            Title = "Mass of copper against time", X = "Time (min)", Y = "Mass of copper (g)",
            Series = { new Series { Points = Table.Rows.Select(r => (r[0].Number, r[2].Number)).ToList(), Fit = true, Colour = "B45309" } }
        };

        double Largest => Table.Rows.Count == 0 ? 0.6 : Math.Max(0.02, Table.Rows.Max(r => r[2].Number));
        double Electrons => 2 * Largest / 63.5;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Where copper forms", Marks = 1, Ask = "Copper forms on the rod joined to the negative terminal. What is this electrode called?",
                Options = new[] { "The cathode, because reduction takes place there", "The anode, because it is negative", "The cathode, because oxidation takes place there" }, Right = 0,
                Why = "Reduction always takes place at the cathode. In an electrolytic cell the cathode is joined to the negative terminal."
            });
            Questions.Add(new Question
            {
                Concept = "Testing the gas", Marks = 2, Ask = "Damp blue litmus paper at the positive rod turned red and then white. What does this show?",
                Options = new[] { "Chlorine: it makes an acid with water, and it bleaches", "Hydrogen: it makes an acid with water", "Oxygen: it bleaches the paper", "Copper ions reached the paper" }, Right = 0,
                Why = "Chlorine reacts with water to form acids, so the paper turns red. One of these acids then bleaches the dye.",
                Slips = { new Slip { Option = 1, Code = "gas-hydrogen", Help = "Hydrogen doesn't change litmus. Which negative ions are in this solution?" }, new Slip { Option = 2, Code = "gas-oxygen", Help = "Oxygen doesn't bleach litmus. Which negative ions are in this solution?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Half-reaction at the anode", Marks = 2, Ask = "Which half-reaction takes place at the anode?",
                Options = new[] { "2Cl⁻ → Cl₂ + 2e⁻", "Cl₂ + 2e⁻ → 2Cl⁻", "Cu²⁺ + 2e⁻ → Cu", "Cu → Cu²⁺ + 2e⁻" }, Right = 0,
                Why = "Chloride ions move to the positive electrode and lose electrons there. Losing electrons is oxidation.",
                Slips = { new Slip { Option = 1, Code = "reduction-at-anode", Help = "This half-reaction gains electrons. What happens at an anode?" }, new Slip { Option = 2, Code = "anode-cathode-swapped", Help = "Which rod became covered with copper?" }, new Slip { Option = 3, Code = "carbon-not-copper", Help = "The electrodes are carbon here. There is no copper on the anode." } }
            });
            Questions.Add(new Question
            {
                Concept = "Electrons that passed", Marks = 3, Unit = "mol", Within = 0.03, Ask = "Use the largest mass of copper in your table. Calculate the amount, in mol, of electrons that reached the cathode.",
                Answer = () => Electrons,
                Slips = { new Slip { Code = "electron-ratio", Value = () => Electrons / 2, Help = "That is the amount of copper. How many electrons does each Cu²⁺ ion need?" }, new Slip { Code = "ratio-upside-down", Value = () => Electrons / 4, Help = "Each copper ion needs two electrons, so there are more electrons than copper atoms." }, new Slip { Code = "used-rod-mass", Value = () => 2 * (Largest + rod) / 63.5, Help = "Use the mass of copper, not the mass of the rod." } },
                Working = () => new[] { $"n(Cu) = m / M = {Num(Largest)} ÷ 63,5 = {Num(Largest / 63.5, 4)} mol", "Cu²⁺ + 2e⁻ → Cu", $"n(e⁻) = 2 × {Num(Largest / 63.5, 4)} = {Num(Electrons, 4)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Volume of chlorine", Marks = 3, Unit = "dm³", Within = 0.03, Ask = "Calculate the volume of chlorine, at STP, that formed in the same time.",
                Answer = () => Electrons / 2 * 22.4,
                Slips = { new Slip { Code = "electron-ratio", Value = () => Electrons * 22.4, Help = "Two electrons are lost for each chlorine molecule, not one." }, new Slip { Code = "atoms-not-molecules", Value = () => Electrons / 4 * 22.4, Help = "Look at the anode half-reaction again. How many electrons for one Cl₂?" } },
                Working = () => new[] { "2Cl⁻ → Cl₂ + 2e⁻, so n(Cl₂) = n(e⁻) ÷ 2", $"n(Cl₂) = {Num(Electrons, 4)} ÷ 2 = {Num(Electrons / 2, 4)} mol", $"V = n × 22,4 = {Num(Electrons / 2 * 22.4, 3)} dm³" }
            });
            Questions.Add(new Question
            {
                Concept = "A larger current", Marks = 2, Ask = "The experiment is repeated with twice the current. How does the graph of mass against time change?",
                Options = new[] { "The gradient doubles", "The gradient stays the same", "The gradient halves", "The line starts higher on the mass axis" }, Right = 0,
                Why = "Twice the current means twice as many electrons each second, so copper forms twice as fast. The line still starts at zero.",
                Slips = { new Slip { Option = 1, Code = "current-ignored", Help = "Current is charge per second. What does each copper ion need from the current?" }, new Slip { Option = 3, Code = "intercept-not-gradient", Help = "How much copper is on the rod at time zero?" } }
            });
        }
    }
}
