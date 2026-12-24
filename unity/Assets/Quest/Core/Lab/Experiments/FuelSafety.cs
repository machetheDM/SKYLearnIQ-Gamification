using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Fuels at home and on the road: complete and incomplete combustion, and carbon monoxide in a closed room.
    /// In the kitchen 1 unit is 10 cm. In the garage 1 unit is 50 cm.
    /// </summary>
    public class FuelSafety : OrganicExperiment
    {
        class Fuel
        {
            public string Name = "", Formula = "", Complete = "", Incomplete = ""; public int Carbon; public double Mass;
            // Fuel burnt (g·min⁻¹), size of the room (m³), energy (kJ·g⁻¹) with water as a gas, and the share of carbon that becomes CO: always, and extra in stale air.
            public double Burns, Space, Full, Part, Always, Stale;
        }
        // Energies come from standard enthalpies of formation: CO₂ −393,5, CO −110,5 and H₂O(g) −241,8 kJ·mol⁻¹.
        static readonly Fuel[] fuels =
        {
            new Fuel { Name = "LPG (propane)", Formula = "C₃H₈", Carbon = 3, Mass = 44, Burns = 3.3, Space = 30, Full = 46.4, Part = 27.2, Always = 0.003, Stale = 0.09, Complete = "C₃H₈(g) + 5O₂(g) → 3CO₂(g) + 4H₂O(g)", Incomplete = "2C₃H₈(g) + 7O₂(g) → 6CO(g) + 8H₂O(g)" },
            new Fuel { Name = "Paraffin (dodecane)", Formula = "C₁₂H₂₆", Carbon = 12, Mass = 170, Burns = 2, Space = 30, Full = 44.2, Part = 24.2, Always = 0.01, Stale = 0.17, Complete = "2C₁₂H₂₆(g) + 37O₂(g) → 24CO₂(g) + 26H₂O(g)", Incomplete = "2C₁₂H₂₆(g) + 25O₂(g) → 24CO(g) + 26H₂O(g)" },
            new Fuel { Name = "Petrol (octane)", Formula = "C₈H₁₈", Carbon = 8, Mass = 114, Burns = 15, Space = 40, Full = 44.5, Part = 24.6, Always = 0.09, Stale = 0.05, Complete = "2C₈H₁₈(g) + 25O₂(g) → 16CO₂(g) + 18H₂O(g)", Incomplete = "2C₈H₁₈(g) + 17O₂(g) → 16CO(g) + 18H₂O(g)" }
        };

        double minutes, ppm, stale, burnt, energy, clock, open, soot, bad;
        bool lit;
        LabChoice place; LabSlider air;
        Prop kitchen, garage, ring, wick, pot, taxi, alarm; Shape flames; Emitter smoke, good, poison, waterGas, boil;
        Sign display, equation, key1, key2, key3;

        public override string Id => "fuel-safety";
        public override string Title => "Fuels at home and in a taxi";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See how fresh air changes the way that gas, paraffin and petrol burn, and why carbon monoxide is so dangerous.";
        public override string[] Method => new[]
        {
            "Choose the gas stove, the paraffin stove or the taxi.",
            "Close the window or door, and light the fuel. Watch the flame and the alarm.",
            "Open the window or door. Compare what changes, and how quickly.",
            "Compare the balanced equations and the energy from each gram of fuel."
        };
        public override string[] Safety => new[]
        {
            "Carbon monoxide has no colour and no smell. It stops the blood from carrying oxygen.",
            "Never bring a braai or a brazier indoors, and never run an engine in a garage, even with the door open.",
            "Headache, dizziness and sleepiness are warning signs. Get everyone into fresh air, and call 112 or 10177.",
            "Keep paraffin in a marked bottle with a safety cap, away from children."
        };
        public override string Model => "One second here is one minute. LPG, paraffin and petrol are mixtures, so one typical compound stands for each. The gas spreads evenly in a room of 30 m³ or a garage of 40 m³. In the picture there are more red dots than the real share of carbon monoxide, so that you can see them. Real rooms, stoves and engines differ a lot, so never use these numbers to decide what is safe.";
        public override string[] DataSheet => new[] { "Complete combustion: hydrocarbon + O₂ → CO₂ + H₂O", "Incomplete combustion, with too little O₂: CO, soot (carbon) and H₂O form", "Energy values are for water as a gas.", "energy per gram = energy per mole ÷ molar mass" };

        Fuel F => fuels[place.Index];
        double Fresh => air.Value / 100;

        protected override void Build()
        {
            Scene.Room = "";
            kitchen = Scene.Add("HomeKitchen"); garage = Scene.Add("StreetGarage");
            ring = Scene.Add("GasRing", -0.6, 0.02, 0); wick = Scene.Add("WickStove", -0.6, 0.02, 0); pot = Scene.Add("CookPot"); ring.Tap = wick.Tap = pot.Tap = "light";
            taxi = Scene.Add("TaxiVan", 0.9, 0, 1.6); taxi.Tap = "light";
            alarm = Scene.Add("GasAlarm"); display = Scene.Display(alarm, "Display", 0.34);
            flames = Scene.Shape("3B82F6", 0.8, true);
            smoke = Scene.Emit(new Emitter { Colour = "26262A", Size = 0.05, Grow = 0.03, Life = 2.4, Alpha = 0.75 });
            good = Scene.Emit(new Emitter { Colour = "3B82F6", Life = 3, Alpha = 1 }); waterGas = Scene.Emit(new Emitter { Colour = "F8FAFC", Life = 3, Alpha = 1 }); poison = Scene.Emit(new Emitter { Colour = "DC2626", Life = 4.5, Alpha = 1 });
            boil = Scene.Emit(new Emitter { Colour = "F8FAFC", Size = 0.05, Grow = 0.06, Speed = new V3(0.1, 0.9, 0), Spread = 0.12, Wander = 0.22, Life = 1.7, Alpha = 0.4 });
            equation = Scene.Label("", 0, 0, 0, 0.4); key1 = Scene.Label("CO₂: blue", 0, 0, 0, 0.33, "1D4ED8"); key2 = Scene.Label("CO: red", 0, 0, 0, 0.33, "B91C1C"); key3 = Scene.Label("H₂O: white", 0, 0, 0, 0.33, "475569");

            place = Choice("place", "Place and fuel", new[] { "Gas stove", "Paraffin stove", "Taxi in a garage" }, Move);
            air = Slider("air", "Window open", 0, 100, 10, 0); air.Format = v => v == 0 ? "Closed" : v == 100 ? "Wide open" : Num(v) + " %";
            Button("light", "Light the stove", Light, true).Text = () => place.Index == 2 ? (lit ? "Switch the engine off" : "Start the engine") : lit ? "Put the stove out" : "Light the stove";
            Button("reset", "Air the room and start again", () => { CleanAir(); Message = "The air is clean again."; }).Enabled = () => minutes > 0;
            Read("Time", () => Num(Math.Floor(minutes), 0) + " min"); Read("CO", () => Num(Round(ppm), 0) + " ppm");
            Read("Fuel", () => Num(burnt, 0) + " g"); Read("Energy", () => Num(energy / 1000, 2) + " MJ");
            Move(); Message = "The window is closed. Light the stove and watch the flame.";
            Questions_();
        }

        static double Round(double v) => v < 100 ? Math.Round(v) : Math.Round(v / 10) * 10;

        void CleanAir() { lit = false; minutes = ppm = stale = burnt = energy = bad = soot = 0; foreach (var e in new[] { smoke, good, poison, waterGas, boil }) e.Clear(); }

        void Move()
        {
            CleanAir(); bool car = place.Index == 2;
            air.Label = car ? "Garage door open" : "Window open";
            kitchen.Visible = !car; garage.Visible = car; ring.Visible = place.Index == 0; wick.Visible = place.Index == 1; pot.Visible = !car; taxi.Visible = car;
            if (!car) { var s = place.Index == 0 ? ring : wick; pot.At = s.Anchor("Top"); flames.At = s.Anchor("Ring"); Scene.Look(1.1, 3.0, 0, 17, 4, 6); alarm.At = new V3(5.4, 7.6, 6.6); alarm.Scale = 1.35; }
            else { Scene.Look(-0.1, 2.3, 0, 18.5, 8, 10); alarm.At = new V3(5.85, 4.5, 6.2); alarm.Scale = 1.1; }
            if (car) Flames(new[] { V3.Zero }, 0.01, 0.01); else { double r = place.Index == 0 ? 0.52 : 0.47; int n = place.Index == 0 ? 14 : 18; Flames(Enumerable.Range(0, n).Select(i => new V3(r * Math.Cos(2 * Math.PI * i / n), 0, r * Math.Sin(2 * Math.PI * i / n))).ToArray(), place.Index == 0 ? 0.075 : 0.09, 0.42); }
            var foot = car ? new V3(-0.1, -0.35, -3.6) : new V3(1.1, 0.05, -2.9);
            equation.At = foot; key1.At = foot + new V3(-2.35, -0.55, 0); key2.At = foot + new V3(-0.25, -0.55, 0); key3.At = foot + new V3(2, -0.55, 0);
            Message = car ? "An old taxi without a catalytic converter stands in a garage." : place.Index == 0 ? "A pot of water stands on a gas ring." : "A pot of water stands on a paraffin stove.";
        }

        /// <summary>A ring of small cones, for the flames.</summary>
        void Flames(V3[] at, double r, double h)
        {
            var p = new List<V3>(); var t = new List<int>(); const int sides = 7;
            foreach (var a in at)
            {
                int n = p.Count; double[] rs = { 0.6 * r, r, 0.6 * r, 0 }, ys = { 0, 0.25 * h, 0.6 * h, h };
                for (int j = 0; j < 4; j++) for (int k = 0; k < sides; k++) { double b = 2 * Math.PI * k / sides; p.Add(a + new V3(rs[j] * Math.Cos(b), ys[j], rs[j] * Math.Sin(b))); }
                for (int j = 1; j < 4; j++) for (int k = 0; k < sides; k++) { int q = (k + 1) % sides, m = n + j * sides; t.AddRange(new[] { m + k - sides, m + k, m + q - sides, m + q - sides, m + k, m + q }); }
            }
            flames.Set(p, t);
        }

        void Light()
        {
            lit = !lit;
            Message = !lit ? (ppm > 35 ? "The fuel is off, but the carbon monoxide is still in the room. Open up!" : "The fuel is off.") : Fresh < 0.25 ? "It is burning, and little fresh air comes in. Watch the alarm." : "It is burning, and fresh air comes in.";
            told = 0;
        }
        int told;

        protected override void Tick(double dt)
        {
            clock += dt; open = Ease(open, Fresh, 4, dt); var f = F; bool car = place.Index == 2;
            if (lit || ppm > 0.5) minutes += dt;
            // Used-up air collects in a closed room, and less oxygen gives more carbon monoxide.
            stale = Ease(stale, lit ? Math.Pow(1 - Fresh, 2) : 0, lit ? 0.16 : 0.1 + Fresh, dt);
            double share = f.Always + f.Stale * stale; bad = Ease(bad, lit ? stale : 0, 3, dt);
            if (lit)
            {
                double g = f.Burns * dt; burnt += g; energy += g * (f.Full * (1 - share) + f.Part * share);
                // Moles of CO, with 24,5 dm³ for each mole at 25 °C, in parts per million of the room.
                ppm += g / f.Mass * f.Carbon * share * 24.5 / (f.Space * 1000) * 1e6;
            }
            ppm *= Math.Exp(-(0.02 + 0.35 * Math.Pow(Fresh, 1.5)) * dt); ppm = Math.Min(ppm, 6000);
            Warn();

            // ---- what you see
            kitchen["Sash"].Move = new V3(0, 2.4 * open, 0); garage["Door"].Scale = new V3(1, 1 - 0.88 * open, 1);
            soot = Clamp(soot + (lit && !car ? bad * f.Stale * dt * 0.35 : 0)); pot["Soot"].Colour = Mix("B9BEC6", "1A1A1C", soot);
            double yellow = Clamp(car ? 0 : bad * (place.Index == 1 ? 1.3 : 1.1) + (place.Index == 1 ? 0.12 : 0));
            flames.Visible = lit && !car; flames.Colour = Mix("2F6FF0", "FDB022", yellow); flames.Alpha = 0.75 + 0.2 * yellow;
            flames.Scale = new V3(1, (1 + 0.55 * yellow) * (1 + (0.05 + 0.15 * yellow) * Math.Sin(clock * 13)), 1);
            wick["Wick"].Glow = lit ? 1 : 0; ring["Knob"].Turn = wick["Knob"].Turn = new V3(0, 0, lit ? 90 : 0);
            if (car) taxi.At = new V3(0.9, lit ? 0.012 * Math.Sin(clock * 40) : 0, 1.6);
            var from = car ? taxi.Anchor("Exhaust") : flames.At + V3.Up * 0.5;
            var push = car ? new V3(-0.6, 0.35, -0.3) : new V3(0, 1.0, 0);
            void Puff(Emitter e, double rate, double size) { e.At = from; e.Speed = push; e.Rate = lit ? rate : 0; e.Size = size; e.Spread = car ? 0.08 : 1.35; e.Wander = car ? 0.45 : 0.35; }
            // One dot is a molecule. The share of red dots is made larger than the real share, so that it can be seen.
            double seen = Math.Min(0.75, share * 4);
            Puff(good, 9 * (1 - seen), 0.09); Puff(poison, 9 * seen, 0.1); Puff(waterGas, 10, 0.07); Puff(smoke, 50 * (car ? 0.25 + 0.3 * bad : Math.Max(0, bad - 0.25) * (place.Index == 1 ? 1 : 0.6)), 0.05);
            smoke.Grow = car ? 0.06 : 0.03;
            boil.At = pot.Anchor("Steam"); boil.Rate = !car && energy > 600 && lit ? 26 : 0;
            display.Text = Num(Round(ppm), 0) + " ppm"; bool danger = ppm >= 35; alarm["Light"].Glow = danger && Math.Sin(clock * 9) > 0 ? 1 : 0; alarm["Light"].Colour = danger ? "FF2A1F" : "7F1D1D";
            bool poor = lit && share > 0.045; equation.Text = !lit ? f.Name + ", " + f.Formula : poor ? "Some of it: " + f.Incomplete : f.Complete; equation.Colour = poor ? "B91C1C" : "0F172A";
            equation.Size = equation.Text.Length > 44 ? 0.31 : 0.36;
        }

        /// <summary>What this much carbon monoxide does to people. Times are typical values for healthy adults.</summary>
        void Warn()
        {
            int level = ppm >= 1600 ? 4 : ppm >= 800 ? 3 : ppm >= 200 ? 2 : ppm >= 35 ? 1 : 0;
            if (level == told) return;
            if (level > told) Message = level switch
            {
                1 => "The alarm sounds at 35 ppm. Nobody can see or smell this gas.",
                2 => "At 200 ppm people get a headache within 2 to 3 hours, and often blame flu.",
                3 => "At 800 ppm people are dizzy and sick within 45 minutes, and may then pass out.",
                _ => "At 1 600 ppm people die within about 2 hours. A real alarm has long since told everyone to get out."
            };
            else if (level == 0) Message = "The reading is below 35 ppm again. Keep it open.";
            told = level;
        }

        void Questions_()
        {
            Ask("Carbon monoxide", 1, "Why do people often not notice carbon monoxide in a room?", "You can't see or smell it. Sleeping people don't wake up. An alarm or fresh air is the only protection.",
                "It has no colour and no smell", ("It sinks into the floor", "", ""), ("It is only made outdoors", "", ""));
            var (n, name, heat) = new[] { (2, "Ethane", 1428), (4, "Butane", 2657), (5, "Pentane", 3245) }[Random.Next(3)];
            int h = 2 * n + 2, mass = 12 * n + h; string formula = $"C{Molecule.Sub(n)}H{Molecule.Sub(h)}"; double oxygen = (3 * n + 1) / 2.0;
            Questions.Add(new Question
            {
                Concept = "Balanced equation", Marks = 2, Unit = "mol", Within = 0, WithinAmount = 0.01, Ask = $"How many moles of O₂ are needed for the complete combustion of 1 mole of {name.ToLowerInvariant()}, {formula}?", Answer = () => oxygen,
                Slips = { new Slip { Code = "to-carbon-monoxide", Value = () => (2 * n + 1) / 2.0, Help = "In complete combustion all the carbon becomes CO₂, not CO." }, new Slip { Code = "oxygen-atoms", Value = () => 3 * n + 1, Help = "You counted oxygen atoms. How many are there in one O₂ molecule?" } },
                Working = () => new[] { $"Carbon gives {n} CO₂, and hydrogen gives {n + 1} H₂O", $"Oxygen atoms: {n} × 2 + {n + 1} = {3 * n + 1}", $"O₂ molecules: {3 * n + 1} ÷ 2 = {Num(oxygen, 1)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Energy per gram", Marks = 3, Unit = "kJ·g⁻¹", Within = 0.01, Ask = $"One mole of {name.ToLowerInvariant()}, {formula}, releases {Num(heat)} kJ when it burns completely. Calculate the energy released by 1 g.", Answer = () => (double)heat / mass,
                Slips = { new Slip { Code = "multiplied", Value = () => (double)heat * mass, Help = "One gram is much less than one mole. Should the answer be bigger or smaller?" }, new Slip { Code = "upside-down", Value = () => (double)mass / heat, Help = "You divided the wrong way round. The unit is kJ for each gram." }, new Slip { Code = "divided-by-carbon", Value = () => (double)heat / (12 * n), Help = "Include the hydrogen atoms in the molar mass." } },
                Working = () => new[] { $"M({formula}) = {n}(12) + {h}(1) = {mass} g·mol⁻¹", $"{Num(heat)} ÷ {mass} = {Num((double)heat / mass, 1)} kJ·g⁻¹" }
            });
            Ask("Incomplete combustion", 2, "A blue gas flame turns yellow, and black marks form on the pot. What is the cause?", "Without enough oxygen, some carbon does not burn fully. It glows yellow in the flame and lands on the pot as soot.",
                "Too little oxygen reaches the flame", ("Too much oxygen reaches the flame", "oxygen-direction", "Think about when it happened: with the window open or closed?"), ("The gas is almost finished", "fuel-amount", "Black soot is carbon that did not burn. What was missing?"));
            Ask("What to do", 2, "A family sleeps in a closed room with a burning brazier. You find them with headaches and very sleepy. What must happen first?", "Fresh air comes first. Then call for help, because carbon monoxide stays in the blood for hours.",
                "Get everyone outside into fresh air", ("Give them water and let them sleep", "carbon-monoxide-signs", "What gas does a brazier make in a closed room?"), ("Pour water on the brazier and stay inside", "still-in-room", "Does that take away the gas that is already in the room?"));
        }
    }
}
