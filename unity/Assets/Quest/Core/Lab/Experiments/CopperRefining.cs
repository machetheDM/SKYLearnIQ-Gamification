using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Refining and electroplating in one tank. The left electrode is the metal that supplies ions and the right one is to
    /// be coated. The learner chooses the terminals, so the wrong electrode can be made the anode.
    /// </summary>
    public class CopperRefining : Experiment
    {
        static readonly string[] Jobs = { "Refine copper", "Copper-plate a spoon", "Silver-plate a spoon" };
        // Mass fractions of the impure bar. Zinc and iron dissolve; silver and gold do not.
        double zinc, iron, noble;
        double leftStart, rightStart, leftMass, rightMass, onLeft, onRight, mud, dissolved, hours, phase, burnt;
        bool on, recorded;
        Prop bar, plate, sheet, spoon, heap, supply;
        LabChoice job, poles;
        LabSlider refine, coat;
        Lead red, black;
        Shape liquid;
        Emitter specks;
        Sign leftName, rightName, amps, mudName, leftPole, rightPole;

        public override string Id => "copper-refining";
        public override string Title => "Refine copper and electroplate a spoon";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use electrolysis to purify copper, and to cover a spoon with a thin layer of metal.";
        public override string[] Method => new[]
        {
            "Choose a job. Decide which terminal the left electrode must go to.", "Set the current and switch on. Watch both electrodes, the solution and the floor of the tank.",
            "Switch off and record the masses. Do this at least three times while you refine the copper.", "Then plate a spoon. A small current gives a smooth coat."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Time that the current flows"), ("Dependent", "Mass of each electrode"), ("Controlled", "Current, solution, temperature, distance between the electrodes") };
        public override string[] Safety => new[] { "Copper(II) sulphate and silver nitrate are harmful. Wear gloves and goggles.", "Switch off the supply before you touch the electrodes.", "Factories use silver cyanide for plating. It is very poisonous, so schools must not use it." };
        public override string Model => "One second is one hour of refining, or two minutes of plating. The bar holds more impurities than real blister copper, which is about 99% pure, so that you can see them. A real steel spoon first gets a thin coat of nickel, or the copper would not stick.";
        public override string[] DataSheet => new[] { "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V", "Au³⁺ + 3e⁻ ⇌ Au: +1,50 V", "M(Cu) = 63,5 g·mol⁻¹" };

        bool Refining => job.Index == 0;
        bool Silver => job.Index == 2;
        double Current => Refining ? refine.Value : coat.Value;
        bool LeftIsAnode => poles.Index == 0;

        protected override void Build()
        {
            Scene.Look(0, 1.35, 0, 7.2, 24, 13);
            Scene.Add("PlateTank");
            liquid = Scene.Block("2A86D9", 0.5); liquid.At = new V3(0, 0.045, 0); liquid.Scale = new V3(1.99, 1.02, 0.79);
            bar = Scene.Add("ImpureBar", -0.55, 1.24, 0); plate = Scene.Add("MetalSheet", -0.55, 1.24, 0);
            sheet = Scene.Add("MetalSheet", 0.55, 1.24, 0); spoon = Scene.Add("PlatingSpoon", 0.55, 1.24, 0);
            heap = Scene.Add("Sludge", -0.55, 0.045, 0);
            Scene.Add("MeterStool", 0, 0, 1.3);
            supply = Scene.Add("PowerSupply", 0, 1.5, 1.3); supply.Scale = 0.65; supply.Tap = "switch";
            amps = Scene.Display(supply, "Display", 0.2, "7CF29A");
            Scene.Signs.Add(new Sign { Id = "p1", Text = "+", Parent = supply, At = new V3(-0.6, 0.55, -0.64), Size = 0.22, Colour = "B91C1C" });
            Scene.Signs.Add(new Sign { Id = "p2", Text = "−", Parent = supply, At = new V3(-0.2, 0.55, -0.64), Size = 0.22, Colour = "111827" });
            red = new Lead(Scene, Redox.Red, 0.15); black = new Lead(Scene, Redox.Black, 0.15);
            leftName = Scene.Label("", -0.75, -0.12, -0.6, 0.13); rightName = Scene.Label("", 0.75, -0.12, -0.6, 0.13);
            leftPole = Scene.Label("", -0.55, 1.45, -0.62, 0.14); rightPole = Scene.Label("", 0.55, 1.45, -0.62, 0.14);
            mudName = Scene.Label("", -0.55, 0.32, -0.45, 0.12, "3A322C");
            specks = Scene.Emit(new Emitter { Colour = "4A4038", Size = 0.014, Life = 2.6, Spread = 0.1, Speed = new V3(0, -0.22, 0), Floor = 0.08, Alpha = 1 });

            job = Choice("job", "Job", Jobs, Fresh); job.Enabled = () => !on;
            poles = Choice("poles", "Left electrode goes to", new[] { "+ terminal", "− terminal" }, () => Message = $"The left electrode is on the {(LeftIsAnode ? "positive" : "negative")} terminal."); poles.Enabled = () => !on;
            poles.Index = 1;
            refine = Slider("refine", "Current", 2, 10, 1, 6, "A"); refine.Visible = () => Refining;
            coat = Slider("coat", "Current", 0.1, 1, 0.1, 0.3, "A"); coat.Visible = () => !Refining;
            var sw = Button("switch", "Switch on", () => { on = !on; recorded = false; Message = on ? "Watch both electrodes." : "Switched off. Record the masses."; }, true);
            sw.Text = () => on ? "Switch off" : "Switch on"; sw.Enabled = () => on || !Worn;
            Button("fresh", "Fresh electrodes and solution", Fresh).Enabled = () => !on && hours > 0;
            Read("Time", () => Clock);
            Read("Left electrode", () => Num(leftMass, Refining ? 0 : 2) + " g");
            Read("Right electrode", () => Num(rightMass, Refining ? 0 : 2) + " g");
            Table.Columns = new[] { new Column("Job"), new Column("Time", "h", 1), new Column("Mass at +", "g", 2), new Column("Mass at −", "g", 2) };
            Table.Needed = 4; Table.MaxRows = 12;
            Fresh();
            Message = "The left bar is impure copper, and the right sheet is pure copper. Choose the terminal for the impure bar.";
            Ask(); Questions.Shuffle(Random);
        }

        string Clock => Refining ? Num(hours, 0) + " h" : Num(hours * 60, 0) + " min";

        void Fresh()
        {
            on = recorded = false; hours = onLeft = onRight = mud = dissolved = burnt = 0; specks.Clear();
            zinc = 0.008 + 0.012 * Random.NextDouble(); iron = 0.008 + 0.012 * Random.NextDouble(); noble = 0.02 + 0.02 * Random.NextDouble();
            leftStart = leftMass = Math.Round(Refining ? 760 + Wobble(20) : 190 + Wobble(8), Refining ? 0 : 2);
            rightStart = rightMass = Math.Round(Refining ? 190 + Wobble(8) : 42 + Wobble(3), Refining ? 0 : 2);
            Message = Refining ? "A new bar of impure copper and a thin sheet of pure copper." : $"A steel spoon on the right and a sheet of pure {(Silver ? "silver" : "copper")} on the left.";
        }

        bool Worn => leftMass < leftStart * 0.3 || rightMass < rightStart * 0.5 || !Refining && hours > 4;

        protected override void Tick(double dt)
        {
            if (on)
            {
                double step = dt * (Refining ? 1 : 1 / 30.0);
                hours += step;
                Move(Current * step * 3600 / Redox.Faraday);
                if (Worn) { on = false; Message = "Switched off: " + (Refining ? "too little of one electrode is left." : "stop here, or use fresh electrodes."); }
            }
            Draw(dt);
        }

        /// <summary>Moves this many moles of electrons round the circuit.</summary>
        void Move(double e)
        {
            double gain = Silver ? 108 * e : 63.5 * e / 2;
            if (LeftIsAnode)
            {
                if (Refining)
                {
                    // Copper, zinc and iron leave as ions. The silver and gold between them fall out.
                    double copper = 1 - zinc - iron - noble, perGram = 2 * (copper / 63.5 + zinc / 65 + iron / 56), loss = e / perGram;
                    leftMass -= loss; mud += loss * noble; dissolved += loss * (zinc + iron);
                }
                else leftMass -= gain;
                rightMass += gain; onRight += gain;
                if (!Refining && Current > 0.6) burnt += gain;
            }
            else
            {
                // The wrong way round: the clean sheet or the steel spoon is oxidised, and metal goes onto the left electrode.
                rightMass -= Refining ? gain : e / 2 * 56;
                leftMass += gain; onLeft += gain;
                if (!Refining) dissolved += e / 2 * 56;
            }
        }

        void Draw(double dt)
        {
            bar.Visible = sheet.Visible = Refining; plate.Visible = spoon.Visible = !Refining;
            leftName.Text = Refining ? "impure copper" : Silver ? "pure silver" : "pure copper"; rightName.Text = Refining ? "pure copper" : "steel spoon";
            double thin = Math.Min(1.35, leftMass / leftStart);
            bar["Bar"].Scale = new V3(thin, 0.86 + 0.14 * Math.Min(1, thin), 0.86 + 0.14 * Math.Min(1, thin));
            bar["Bar"].Colour = Mix("85482A", "C2683A", Math.Min(1, onLeft / 60));
            plate["Sheet"].Colour = Silver ? "DDE1E4" : "C9743F"; plate["Sheet"].Scale = new V3(Math.Min(1.5, leftMass / leftStart), 1, 1);
            sheet["Sheet"].Scale = new V3(Math.Max(0.3, rightMass / rightStart), 1, 1); sheet["Sheet"].Colour = "D07A45";
            // About 0,4 g covers a spoon completely.
            double cover = Math.Min(1, onRight / 0.4), rough = onRight > 0.01 ? Math.Min(1, burnt / onRight) : 0;
            spoon["Metal"].Colour = Mix("8E959C", Mix(Silver ? "F2F4F5" : "D27B45", Silver ? "8B8C8A" : "6B3A26", rough), cover);
            spoon["Metal"].Scale = LeftIsAnode ? V3.One : new V3(1, 1, Math.Max(0.6, rightMass / rightStart));
            liquid.Colour = Silver ? "DCECF4" : Mix("2A86D9", "4FA06F", Refining || LeftIsAnode ? 0 : Math.Min(0.5, dissolved / 8)); liquid.Alpha = Silver ? 0.35 : 0.5;
            heap.Visible = mud > 0.05; double size = Math.Pow(Math.Min(1, mud / 14), 0.4);
            heap.Scale = 1; heap["Heap"].Scale = new V3(0.35 + 0.65 * size, 0.2 + 1.1 * size, 0.35 + 0.65 * size);
            mudName.Text = mud > 2 ? "sludge" : "";
            specks.At = bar.At - V3.Up * 0.86; specks.Rate = on && Refining && LeftIsAnode ? 2.2 * Current : 0;

            V3 left = new V3(-0.55, 1.24, 0.6), right = new V3(0.55, 1.24, 0.6), plus = supply.Anchor("Plus"), minus = supply.Anchor("Minus");
            red.Join(plus, LeftIsAnode ? left : right); black.Join(minus, LeftIsAnode ? right : left);
            leftPole.Text = on ? LeftIsAnode ? "+ anode" : "− cathode" : ""; rightPole.Text = on ? LeftIsAnode ? "− cathode" : "+ anode" : "";
            string a = Num(on ? Current : 0, 1); amps.Text = (a.Contains(",") ? a : a + ",0") + " A";
            supply["Knob"].Turn = new V3(0, 0, -200 * (Refining ? (refine.Value - 2) / 8 : (coat.Value - 0.1) / 0.9));

            Scene.Dots.Clear();
            if (on)
            {
                phase += dt * (Refining ? 0.8 + 0.12 * Current : 0.8 + Current);
                red.Carry(Scene.Dots, phase, false, 7); black.Carry(Scene.Dots, phase, true, 7);
                string ion = Silver ? "8FA3B0" : "1550A8";
                if (!LeftIsAnode && !Refining) ion = "6E9C62";
                double way = LeftIsAnode ? 1 : -1;
                for (int i = 0; i < 12; i++)
                {
                    double t = (phase * 0.16 + i / 12.0) % 1, x = (-0.42 + 0.84 * t) * way;
                    Scene.Dots.Add(new Dot { At = new V3(x, 0.4 + 0.045 * (i * 5 % 12), -0.3 + 0.05 * (i * 7 % 12)), Size = 0.032, Colour = !LeftIsAnode && !Refining && t > 0.5 ? Silver ? "8FA3B0" : "1550A8" : ion, Alpha = Math.Min(1, Math.Min(6 * t, 6 * (1 - t))) });
                }
            }
            // Zinc and iron ions stay in the solution.
            int foreign = Refining && LeftIsAnode ? (int)Math.Min(12, dissolved * 0.9) : 0;
            for (int i = 0; i < foreign; i++)
                Scene.Dots.Add(new Dot { At = new V3(-0.15 + 0.08 * (i * 5 % 12) + 0.03 * Math.Sin(phase + i), 0.2 + 0.065 * (i * 7 % 12), -0.32 + 0.02 * i), Size = 0.032, Colour = i % 2 == 0 ? "A3ADB5" : "7FA66B", Alpha = 1 });
        }

        protected override Cell[] Measure()
        {
            if (on) { Message = "Switch off before you take out the electrodes."; return null; }
            if (recorded) { Message = "You have already recorded these masses. Switch on again for longer."; return null; }
            recorded = true;
            double l = Math.Round(leftMass + (hours > 0 ? Wobble(0.03) : 0), 2), r = Math.Round(rightMass + (hours > 0 ? Wobble(0.03) : 0), 2);
            Message = hours == 0 ? "Starting masses recorded. Now switch on."
                : !LeftIsAnode ? Refining ? "The pure sheet has lost mass. Is that what you want?" : "The spoon has lost mass and has no coat. Is it on the right terminal?"
                : Refining ? "Recorded. Compare the mass that the bar lost with the mass that the sheet gained."
                : burnt > 0.4 * onRight ? "Recorded. The coat is dark and rough. Try a smaller current." : "Recorded. The coat is smooth and shiny.";
            return new Cell[] { Refining ? "Refine" : Silver ? "Silver" : "Copper", hours, LeftIsAnode ? l : r, LeftIsAnode ? r : l };
        }

        public override Graph Graph()
        {
            var rows = Table.Rows.Where(r => r[0].Text == "Refine").ToList();
            return rows.Count < 2 ? null : new Graph
            {
                Title = "Mass of the electrodes while refining", X = "Time (h)", Y = "Mass (g)",
                Series =
                {
                    new Series { Name = "Electrode at +", Colour = "B91C1C", Points = rows.Select(r => (r[1].Number, r[2].Number)).ToList() },
                    new Series { Name = "Electrode at −", Colour = "1D4ED8", Points = rows.Select(r => (r[1].Number, r[3].Number)).ToList() }
                }
            };
        }

        void Ask()
        {
            double gained = 25.4 + 12.7 * Random.Next(0, 9), moles = gained / 63.5;      // g on the cathode, a whole number of fifths of a mole
            Questions.Add(new Question
            {
                Concept = "Connecting the impure copper", Marks = 2, Ask = "To which terminal must the impure copper be connected, and why?",
                Options = new[] { "Positive: it must be oxidised, so it is the anode", "Negative: it must be oxidised, so it is the anode", "Negative: copper ions must be attracted to it", "Positive: it must be reduced, so it is the cathode" }, Right = 0,
                Why = "The impure copper must dissolve: Cu → Cu²⁺ + 2e⁻. The positive terminal takes electrons away from it. In an electrolytic cell the anode is positive.",
                Slips = { new Slip { Option = 1, Code = "anode-sign", Help = "The anode is negative in a galvanic cell. Here a supply drives the reaction." }, new Slip { Option = 2, Code = "impure-as-cathode", Help = "What would happen to the mass of the impure bar then?" }, new Slip { Option = 3, Code = "electrode-names", Help = "Reduction adds copper. Do you want to add copper to the impure bar?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The blue colour", Marks = 2, Ask = "Why does the blue colour of the solution stay almost the same while the copper is refined?",
                Options = new[] { "Copper ions form at the anode as fast as they are used at the cathode", "No copper ions take part in the reaction", "The sulphate ions give the blue colour", "The impurities are also blue" }, Right = 0,
                Why = "Each Cu²⁺ ion that is reduced at the cathode is replaced by one from the anode. The concentration of Cu²⁺ hardly changes.",
                Slips = { new Slip { Option = 1, Code = "ions-not-used", Help = "How does copper reach the cathode?" }, new Slip { Option = 2, Code = "sulphate-blue", Help = "Zinc sulphate also has sulphate ions, and it is colourless." } }
            });
            Questions.Add(new Question
            {
                Concept = "The sludge", Marks = 2, Ask = "Why do silver and gold fall to the bottom instead of going into solution?",
                Options = new[] { "They are weaker reducing agents than copper, so they are not oxidised", "They are stronger reducing agents than copper", "They are reduced at the anode", "They are too heavy to be reduced at the cathode" }, Right = 0,
                Why = "Silver and gold have higher reduction potentials than copper. Copper, zinc and iron give up electrons first. The sludge is valuable, and refineries collect it.",
                Slips = { new Slip { Option = 1, Code = "reducing-strength", Help = "Find Ag and Cu on the data sheet. Which one gives up electrons more easily?" }, new Slip { Option = 2, Code = "reduction-at-anode", Help = "Reduction doesn't take place at the anode." } }
            });
            Questions.Add(new Question
            {
                Concept = "Zinc and iron ions", Marks = 2, Ask = "Zinc and iron in the bar also dissolve. Why do they not coat the pure copper sheet?",
                Options = new[] { "Cu²⁺ is a stronger oxidising agent than Zn²⁺ and Fe²⁺, so it is reduced first", "Zn²⁺ and Fe²⁺ are negative ions", "Zinc and iron turn into sludge", "Zn²⁺ and Fe²⁺ move to the anode" }, Right = 0,
                Why = "Cu²⁺ has the highest reduction potential of the three ions. While there is plenty of Cu²⁺, only copper forms at the cathode.",
                Slips = { new Slip { Option = 2, Code = "all-impurities-sludge", Help = "They were oxidised to ions. Where are those ions now?" }, new Slip { Option = 3, Code = "ion-direction", Help = "They are positive ions. Which electrode attracts them?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Electrons for refining", Marks = 3, Unit = "mol", Within = 0.02, Ask = $"In another cell the cathode gains {Num(gained, 1)} g of copper. Calculate the amount, in mol, of electrons that flowed.",
                Answer = () => 2 * moles,
                Slips = { new Slip { Code = "electron-ratio", Value = () => moles, Help = "That is the amount of copper. Each Cu²⁺ ion needs two electrons." }, new Slip { Code = "ratio-upside-down", Value = () => moles / 2, Help = "There are more electrons than copper atoms, not fewer." } },
                Working = () => new[] { $"n(Cu) = m / M = {Num(gained, 1)} ÷ 63,5 = {Num(moles, 2)} mol", "Cu²⁺ + 2e⁻ → Cu", $"n(e⁻) = 2 × {Num(moles, 2)} = {Num(2 * moles, 2)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Plating with silver", Marks = 2, Ask = "Which set-up covers a spoon with silver?",
                Options = new[] { "Spoon at −, silver at +, solution with Ag⁺ ions", "Spoon at +, silver at −, solution with Ag⁺ ions", "Spoon at −, silver at +, solution with Cu²⁺ ions only", "Spoon at −, carbon at +, solution of sodium chloride" }, Right = 0,
                Why = "The spoon is the cathode, where Ag⁺ + e⁻ → Ag. The silver anode dissolves and keeps the concentration of Ag⁺ the same.",
                Slips = { new Slip { Option = 1, Code = "object-as-anode", Help = "At the positive terminal the spoon would lose electrons and dissolve." }, new Slip { Option = 2, Code = "plating-solution", Help = "Which metal would coat the spoon first from this solution?" } }
            });
        }
    }
}
