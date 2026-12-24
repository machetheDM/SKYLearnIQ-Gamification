using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A Hall–Héroult cell, cut open. 1 unit is 1 m and one second is one hour. The rates are those of a real cell at
    /// 325 kA; only the depth of the metal rises faster than it does in a real, much longer cell.
    /// </summary>
    public class AluminiumSmelter : Experiment
    {
        const double Current = 325, Efficiency = 0.94, Heel = 0.22, BathTop = 1.74, Gap = 0.14;     // kA, fraction, m
        double hours, made, inCell, energy, carbonDioxide, alumina, temperature, anodes, volts, phase, tapping = -1, changing = -1, flicker;
        bool power, feeding, frozen, warned;
        Prop pot, ladle;
        Shape plus, minus;
        List<V3> plusPath, minusPath;
        Emitter bubbles, fumes, powder;
        Sign metalName, bathName, aluminiumIons, oxideIons, plusName, minusName;

        public override string Id => "aluminium-smelter";
        public override string Title => "Aluminium at Hillside, Richards Bay";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Run one cell of an aluminium smelter, like those at Hillside in Richards Bay, and see what it uses and what it makes.";
        public override string[] Method => new[]
        {
            "Switch on the current and start the alumina feeder.", "Follow the ions: which electrode does each kind move to?", "Tap the molten aluminium and fit new carbon anodes when they are needed.",
            "Stop the feeder, or switch off the power for some hours. See why a smelter can't simply stop."
        };
        public override string[] Safety => new[] { "The liquid in the cell is at about 960 °C. Splashes of water or metal cause explosions and severe burns.", "Fluoride gases are poisonous, so the cells are covered and the gas is cleaned. The cover is left off here so that you can see inside." };
        public override string Model => "One second is one hour. The amounts of metal, energy and carbon are close to those of a real cell at 325\u00a0000 A. The metal rises faster here than in a real cell, which is about 15 m long. The front is cut away.";
        public override string[] DataSheet => new[] { "Al³⁺ + 3e⁻ ⇌ Al", "2Al₂O₃ → 4Al + 3O₂, and C + O₂ → CO₂", "M(Al) = 27 g·mol⁻¹", "Alumina melts at about 2\u00a0050 °C. In molten cryolite (Na₃AlF₆) it dissolves at about 960 °C." };

        protected override void Build()
        {
            Scene.Room = "SmelterHall";
            Scene.Look(0.7, 2.3, 0, 14.8, 6, 8);
            pot = Scene.Add("SmelterPot"); pot.Tap = "anodes";
            ladle = Scene.Add("TapLadle", 2.03, 1.07, -1.15); ladle.Tap = "tap"; ladle.Visible = false;
            V3 a = pot.Anchor("Plus"), b = pot.Anchor("Minus");
            plusPath = new List<V3> { a, a + new V3(-0.7, 0, 0), a + new V3(-0.9, -0.5, 0), a + new V3(-0.9, -1.0, 0), a + new V3(-3.4, -1.0, 0) };
            minusPath = new List<V3> { b, b + new V3(-2.7, 0, 0) };
            plus = Scene.Shape("B08D57").Tube(plusPath, 0.09, 12); minus = Scene.Shape("7E8790").Tube(minusPath, 0.09, 12);
            plusName = Scene.Label("+", -3.75, 3.35, -1.2, 0.34, "B91C1C"); minusName = Scene.Label("−", -3.75, 1.16, -1.4, 0.34);
            Scene.Label("carbon anodes", 1.05, 2.86, -1.6, 0.2); Scene.Label("carbon cathode", 0, 0.72, -1.6, 0.2);
            metalName = Scene.Label("molten aluminium", 0, 1.1, -1.6, 0.2); bathName = Scene.Label("cryolite and alumina", -1.02, 1.62, -1.6, 0.18);
            aluminiumIons = Scene.Label("", 1.62, 1.44, -1.6, 0.18, "1E3A8A"); oxideIons = Scene.Label("", 0.42, 1.44, -1.6, 0.18, "991B1B");
            bubbles = Scene.Emit(new Emitter { Colour = "FFF1DC", Size = 0.03, Life = 1.3, Speed = new V3(0, 0.45, 0), Wander = 0.12, Ceiling = 1.78, Alpha = 0.95 });
            fumes = Scene.Emit(new Emitter { Colour = "C9CDD0", Size = 0.05, Grow = 0.09, Life = 2.4, Speed = new V3(-0.1, 0.55, 0.3), Wander = 0.15, Alpha = 0.16 });
            powder = Scene.Emit(new Emitter { Colour = "FFFFFF", Size = 0.028, Life = 0.6, Spread = 0.04, Speed = new V3(0, -0.8, 0), Gravity = 4, Floor = 1.76, Alpha = 1 });

            var on = Button("power", "Switch on the current", Power, true);
            on.Text = () => frozen ? "Start with a new cell" : power ? "Cut the power" : "Switch on the current";
            var feed = Button("feeder", "Start the alumina feeder", () => { feeding = !feeding; Message = feeding ? "Alumina falls into the cryolite and dissolves." : "The feeder is off. Watch the voltage of the cell."; });
            feed.Text = () => feeding ? "Stop the alumina feeder" : "Start the alumina feeder"; feed.Enabled = () => !frozen;
            Button("tap", "Tap the aluminium", () => { tapping = 0; Message = "A pump sucks the molten metal from the bottom of the cell into a ladle."; }).Enabled = () => inCell > 400 && tapping < 0 && !frozen;
            Button("anodes", "Fit new anodes", () => { changing = 0; Message = "New carbon blocks hang from the beam. The old stubs are recycled."; }).Enabled = () => anodes < 0.6 && changing < 0 && !frozen;
            Read("Time", () => Num(hours, 0) + " h");
            Read("Voltage", () => Num(volts, 1) + " V");
            Read("Aluminium made", () => Num(made, 0) + " kg");
            Read("Energy used", () => Num(energy, 0) + " kWh");
            Read("CO₂ from the anodes", () => Num(carbonDioxide, 0) + " kg");
            NewCell();
            Message = "The cell is hot and ready. Switch on the current: 325\u00a0000 A at only about 4 V.";
            Ask(); Questions.Shuffle(Random);
        }

        void NewCell()
        {
            hours = made = inCell = energy = carbonDioxide = volts = 0; alumina = 3.5; temperature = 960; anodes = 0.36; tapping = changing = -1; power = feeding = frozen = warned = false;
        }

        void Power()
        {
            if (frozen) { NewCell(); Message = "A new cell is hot and ready. Rebuilding a frozen cell takes weeks and costs millions of rand."; return; }
            power = !power;
            Message = power ? feeding ? "The current flows and keeps the cell hot." : "The current flows. Now start the alumina feeder." : "The power is off. The current also keeps the cell hot, so it now cools.";
        }

        /// <summary>Too little alumina: the voltage jumps, and gases that warm the climate form.</summary>
        bool AnodeEffect => power && alumina < 1;

        protected override void Tick(double dt)
        {
            if (!frozen && (power || hours > 0)) hours += dt;
            if (power)
            {
                // Al³⁺ + 3e⁻ → Al
                double metal = AnodeEffect ? 0.25 : Efficiency, kg = Current * 1000 * 3600 / (3 * Redox.Faraday) * 0.027 * metal * dt;
                made += kg; inCell += kg; carbonDioxide += kg * 1.5; energy += volts * Current * dt;
                alumina -= 0.55 * dt; anodes = Math.Max(0.16, anodes - dt / 600);
                temperature = Ease(temperature, AnodeEffect ? 985 : 960, 0.3, dt);
                if (AnodeEffect && !warned) { warned = true; Message = "Anode effect! There is too little alumina, so the voltage jumps and energy is wasted. The cryolite also breaks down and gives CF₄, a strong greenhouse gas. Start the feeder."; }
                if (!AnodeEffect && warned) { warned = false; Message = "The voltage is back to normal."; }
                if (tapping < 0 && inCell > 3300 && inCell - kg <= 3300) Message = "There is plenty of metal in the cell. Tap the aluminium.";
                if (anodes < 0.27 && anodes + dt / 600 >= 0.27) Message = "The anodes have almost burnt away. Fit new ones.";
            }
            else if (!frozen && hours > 0)
            {
                temperature -= 11 * dt;
                if (temperature < 890) { frozen = true; feeding = false; Message = "The cryolite and the metal are solid. The cell is ruined. A smelter needs electricity day and night."; }
            }
            if (feeding) alumina = Math.Min(3.6, alumina + (power ? 1.3 : 0.2) * dt);
            if (tapping >= 0) { tapping += dt; if (tapping > 1 && tapping < 5) inCell = Math.Max(0, inCell - 1100 * dt); if (tapping > 6) { tapping = -1; Message = "The metal goes to the casting house. Some always stays in the cell to protect the cathode."; } }
            if (changing >= 0) { double old = changing; changing += dt; if (old < 1.2 && changing >= 1.2) anodes = 1; if (changing > 2.6) changing = -1; }
            flicker += dt;
            volts = Ease(volts, !power ? 0 : AnodeEffect ? 28 + 4 * Math.Sin(flicker * 17) : 4.3, 6, dt); if (volts < 0.05) volts = 0;
            Draw(dt);
        }

        void Draw(double dt)
        {
            double metal = Heel + 0.24 * Math.Min(1, inCell / 5000), top = 1 + metal, hot = Math.Min(1, Math.Max(0, (temperature - 850) / 110));
            pot["Metal"].Scale = new V3(1, metal, 1); pot["Metal"].Colour = Mix("8E9397", "E9DCD2", hot); pot["Metal"].Glow = 0.15 + 0.25 * hot;
            pot["Bath"].Move = new V3(0, metal, 0); pot["Bath"].Scale = new V3(1, BathTop - top, 1);
            pot["Bath"].Colour = frozen ? "A9A49C" : AnodeEffect ? Mix("FF8427", "FFC36B", 0.5 + 0.5 * Math.Sin(flicker * 23)) : Mix("8A4A24", "FF8427", hot); pot["Bath"].Glow = frozen ? 0.05 : 0.1 + 0.35 * hot;
            // The blocks burn away from below, so the beam is lowered to keep the same gap above the metal.
            double height = 0.8 * anodes, lift = changing >= 0 ? Math.Sin(Math.PI * Math.Min(1, changing / 2.4)) * 1.1 : 0, down = top + Gap + height - 2.2 + lift;
            pot["Carbon"].Move = pot["Rods"].Move = new V3(0, down, 0); pot["Carbon"].Scale = new V3(1, anodes, 1);
            pot["Carbon"].Colour = "33363B";
            metalName.At = new V3(0, 1 + metal * 0.5, -1.6); metalName.Text = frozen ? "solid aluminium" : "molten aluminium"; bathName.Text = frozen ? "solid cryolite" : "cryolite and alumina";

            ladle.Visible = tapping >= 0;
            if (tapping >= 0) { double slide = Math.Min(1, tapping / 0.8) * Math.Min(1, (6 - tapping) / 0.8); ladle.At = new V3(2.03, 1.07 + (1 - Math.Max(0, slide)) * 1.6, -1.15); ladle["Pipe"].Colour = tapping > 1 && tapping < 5 ? "FF9A45" : "8B939A"; ladle["Pipe"].Glow = tapping > 1 && tapping < 5 ? 0.5 : 0; }

            // Bubbles of carbon dioxide leave the lower faces of the front anodes.
            bubbles.At = new V3(side * 1.02 + 0.75 * Math.Sin(flicker * 9.7), top + Gap, -1.47); side = -side;
            bubbles.Rate = power ? 26 : 0;
            fumes.At = new V3(side * 0.9, 2.3, 0.2); fumes.Rate = power ? AnodeEffect ? 50 : 18 : 0; fumes.Colour = AnodeEffect ? "E8B98A" : "C9CDD0";
            powder.At = pot.Anchor("Spout"); powder.Rate = feeding && !frozen ? 45 : 0;

            Scene.Dots.Clear();
            aluminiumIons.Text = power ? "Al³⁺ ↓" : ""; oxideIons.Text = power ? "O²⁻ ↑" : "";
            if (!power) return;
            phase += dt * 1.5;
            // Electrons leave the anodes for the + terminal, and come from the − terminal to the cathode.
            Redox.Along(Scene.Dots, plusPath, phase, 9, Redox.Electron, 0.125, true);
            Redox.Along(Scene.Dots, minusPath, -phase, 6, Redox.Electron, 0.125, true);
            for (int i = 0; i < 12; i++)
            {
                double t = (phase * 0.2 + i / 12.0) % 1, x = (i % 2 == 0 ? -1 : 1) * (0.42 + 0.115 * (i * 5 % 12)), low = top + 0.02, high = top + Gap + 0.12;
                Scene.Dots.Add(new Dot { At = new V3(x, high - (high - low) * t, -1.47), Size = 0.05, Colour = "1E3A8A", Alpha = Math.Min(1, 5 * (1 - t)) });
                Scene.Dots.Add(new Dot { At = new V3(x + 0.06, low + (Gap - 0.03) * t, -1.47), Size = 0.05, Colour = "991B1B", Alpha = Math.Min(1, 5 * (1 - t)) });
            }
        }
        double side = 1;

        void Ask()
        {
            double tonnes = 1 + Random.Next(0, 7) * 0.5, mol = tonnes * 1e6 / 27;
            Questions.Add(new Question
            {
                Concept = "Half-reaction at the cathode", Marks = 2, Ask = "Which half-reaction takes place at the carbon cathode?",
                Options = new[] { "Al³⁺ + 3e⁻ → Al", "Al → Al³⁺ + 3e⁻", "2O²⁻ → O₂ + 4e⁻", "C + O₂ → CO₂" }, Right = 0,
                Why = "Al³⁺ ions gain electrons at the cathode. The metal is denser than the molten cryolite, so it collects at the bottom.",
                Slips = { new Slip { Option = 1, Code = "oxidation-at-cathode", Help = "Aluminium must form here, not dissolve." }, new Slip { Option = 2, Code = "anode-cathode-swapped", Help = "O²⁻ is negative. Which electrode does it move to?" }, new Slip { Option = 3, Code = "anode-burning", Help = "This is why one of the electrodes burns away. Which one?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Why cryolite is used", Marks = 2, Ask = "Why is the alumina dissolved in molten cryolite?",
                Options = new[] { "The mixture is liquid at a much lower temperature than pure alumina, which saves energy", "Cryolite supplies the oxygen", "Cryolite stops the aluminium ions from moving", "Alumina would explode without it" }, Right = 0,
                Why = "Pure alumina melts at about 2\u00a0050 °C. The mixture works at about 960 °C. Its ions can move, so it conducts.",
                Slips = { new Slip { Option = 2, Code = "ions-must-move", Help = "If ions could not move, no current would flow." } }
            });
            Questions.Add(new Question
            {
                Concept = "Replacing the anodes", Marks = 2, Ask = "Why must the carbon anodes be replaced every few weeks?",
                Options = new[] { "Oxygen forms there and reacts with the hot carbon to form CO₂", "They melt at 960 °C", "Aluminium coats them", "The electrons use up the carbon" }, Right = 0,
                Why = "2O²⁻ → O₂ + 4e⁻, and then C + O₂ → CO₂. The anodes burn away and carbon dioxide leaves the cell.",
                Slips = { new Slip { Option = 1, Code = "carbon-melts", Help = "Carbon stays solid at far higher temperatures. Which gas forms at this electrode?" }, new Slip { Option = 2, Code = "electrode-swap", Help = "Aluminium ions are positive. Do they move to the positive electrode?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Electrons for aluminium", Marks = 4, Unit = "mol", Within = 0.02, Ask = $"A cell makes {Num(tonnes, 1)} t of aluminium (1 t = 1\u00a0000 kg). Calculate the amount, in mol, of electrons needed.",
                Answer = () => 3 * mol,
                Slips =
                {
                    new Slip { Code = "electron-ratio", Value = () => mol, Help = "That is the amount of aluminium. How many electrons does each Al³⁺ ion need?" }, new Slip { Code = "ratio-upside-down", Value = () => mol / 3, Help = "More electrons than aluminium atoms are needed, not fewer." },
                    new Slip { Code = "kg-not-g", Value = () => 3 * mol / 1000, Help = "Molar mass is in g·mol⁻¹. Change the mass to grams." }
                },
                Working = () => new[] { $"n(Al) = m / M = {Num(tonnes * 1e6, 0)} ÷ 27 = {Num(mol, 0)} mol", "Al³⁺ + 3e⁻ → Al", $"n(e⁻) = 3 × {Num(mol, 0)} = {Num(3 * mol, 0)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Effect on the environment", Marks = 2, Ask = "Which step reduces the harm done by making aluminium cans the most?",
                Options = new[] { "Recycle the cans: melting them needs only about 5% of the energy", "Use thicker cans", "Make the aluminium at a lower voltage than the reaction needs", "Paint the cans" }, Right = 0,
                Why = "Making new aluminium uses a great deal of electricity, and most South African electricity comes from burning coal. Recycling also needs no new bauxite and no carbon anodes.",
                Slips = { new Slip { Option = 2, Code = "minimum-voltage", Help = "Electrolysis does not take place below a certain voltage." } }
            });
        }
    }
}
