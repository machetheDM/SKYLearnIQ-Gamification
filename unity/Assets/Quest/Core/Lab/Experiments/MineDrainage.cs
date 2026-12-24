using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Real life: acid water from an old gold mine is treated with lime before it may flow into a stream.
    /// H₂SO₄ + Ca(OH)₂ → CaSO₄ + 2H₂O. In this scene 1 unit is 1 m, and the tank is drawn smaller than it is.
    /// </summary>
    public class MineDrainage : AcidsExperiment
    {
        const double LimeM = 74, StoneM = 100, Low = 5.5, High = 9.5;       // g·mol⁻¹, and the pH range for the stream
        double volume, start;       // m³ and pH of the mine water
        double lime, adding, mixed, shownPh, clock, outflow, streamPh = 7.4, fishy;
        bool released; int tries;
        LabSlider dose; Sign board; Emitter powder, splash;
        Prop tank; readonly Prop[] fish = new Prop[4];
        Shape river, fall;

        public override string Id => "mine-drainage";
        public override string Title => "Clean the acid water of a gold mine";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Work out how much lime neutralises acid mine water, so that fish can live in the stream.";
        public override string[] Method => new[]
        {
            "Read the pH and the volume of the mine water in the tank.",
            "Work out the moles of H₃O⁺, and then the mass of lime, Ca(OH)₂, that neutralises them.",
            "Set the mass and add the lime. Watch the pH while the paddle mixes the water.",
            "If the pH is between 5,5 and 9,5, open the gate to the stream."
        };
        public override string[] Safety => new[] { "Lime powder burns eyes, skin and lungs. Workers wear goggles, gloves and a dust mask.", "Never drink water from an old mine or swim in it. It can also contain poisonous metals." };
        public override string Model => "All the acid is treated as free H₃O⁺ from sulphuric acid. Real mine water also holds dissolved iron and other metals that need extra lime, so workers test a sample first. Mixing takes hours in real life. The water takes up a little carbon dioxide from the air.";
        public override string[] DataSheet => new[] { "pH = −log[H₃O⁺]", "Ca(OH)₂ + 2H₃O⁺ → Ca²⁺ + 4H₂O", "M(Ca(OH)₂) = 74 g·mol⁻¹", "1 m³ = 1 000 dm³", "1 kg = 1 000 g" };

        double Acid => Math.Pow(10, -start);                                // mol·dm⁻³ of H₃O⁺ before treatment
        double Needed => Acid * volume * 1000 / 2 * LimeM / 1000;           // kg

        /// <summary>
        /// The pH with so many kg of lime. The mixed water is in contact with air, but can take up no more than
        /// 0,001 mol·dm⁻³ of carbon dioxide in this time. So a little extra lime does little, and a lot does much.
        /// </summary>
        double PHWith(double kg)
        {
            const double inAir = 1.36e-5, most = 1e-3;
            double plus = 2 * kg * 1000 / LimeM / (volume * 1000), low = 0, high = 14;
            for (int i = 0; i < 50; i++)
            {
                double ph = (low + high) / 2, h = Math.Pow(10, -ph), one = inAir * AcidBase.Carbonic1 / h, two = one * AcidBase.Carbonic2 / h;
                if (plus - Acid + h - AcidBase.Kw / h - one - 2 * two > 0) low = ph; else high = ph;
            }
            double hh = Math.Pow(10, -low), taken = inAir * (1 + AcidBase.Carbonic1 / hh * (1 + AcidBase.Carbonic2 / hh));
            return taken <= most ? low : AcidBase.PH(plus, Acid, new AcidBase.Weak(most, 0, AcidBase.Carbonic1, AcidBase.Carbonic2));
        }

        protected override void Build()
        {
            volume = new[] { 500, 1000, 1500 }[Random.Next(3)]; start = 2;
            Scene.Room = "MineSite";
            Scene.Look(0.1, 1.55, 1.2, 19.5, 5, 17);
            tank = Scene.Add("TreatmentTank", 0, 0, 3.6); tank.Tap = "add"; tank.Liquid.Alpha = 0.93;
            var silo = Scene.Add("LimeSilo", -4.05, 0, 2.5); silo.Tap = "add";
            var sign = Scene.Add("PhBoard", 4.6, 0, 3.4); board = Scene.Display(sign, "Display", 0.62, "FFD21F");
            var bed = Scene.Add("RiverBed", 0, 0, -2.2); bed.Tap = "release";
            river = Scene.Shape("4F97A8", 0.62); river.At = new V3(0, 0.03, -2.2);
            fall = Scene.Shape("9CCFD6", 0.85);
            for (int i = 0; i < 4; i++) fish[i] = Scene.Add("Fish", 0, 0, -2.2);
            powder = Scene.Emit(new Emitter { At = silo.Anchor("Spout"), Speed = new V3(0.5, -0.6, 0), Colour = "FAFAF5", Size = 0.09, Spread = 0.08, Wander = 0.25, Gravity = 5, Life = 0.55 });
            splash = Scene.Emit(new Emitter { At = new V3(0, 0.1, -1.1), Speed = new V3(0, 0.7, -0.3), Colour = "FFFFFF", Size = 0.05, Spread = 0.25, Wander = 0.4, Gravity = 3, Life = 0.5 });
            Scene.Label("Treatment tank", 0, 3.35, 3.6, 0.34); Scene.Label("Stream", 5.2, 0.75, -2.0, 0.34);

            dose = Slider("dose", "Lime to add", 0, 800, 5, 0, "kg"); dose.Visible = () => !released; dose.Enabled = () => !Busy;
            var add = Button("add", "Add the lime", AddLime, true); add.Visible = () => !released; add.Enabled = () => !Busy && dose.Value > 0;
            var open = Button("release", "Open the gate to the stream", Release); open.Visible = () => !released; open.Enabled = () => !Busy;
            var again = Button("again", "Fill the tank with new mine water", Again); again.Visible = () => released || lime > 0; again.Enabled = () => !Busy;
            Read("Water in the tank", () => Num(volume) + " m³"); Read("pH of the tank", () => Num(shownPh, 1)); Read("Lime added", () => Num(lime) + " kg");
            shownPh = start;
            Message = $"This mine water has a pH of 2. Work out how many kilograms of lime will neutralise {Num(volume)} m³.";
            Ask();
        }

        void AddLime()
        {
            double from = lime, extra = dose.Value; tries++;
            Message = "Lime falls into the tank and the paddle mixes it.";
            Then(1.6, k => { adding = k < 1 ? 1 : 0; lime = Math.Round(from + extra * k); });
            Then(2.6, k => mixed = PHWith(from + extra * k));
            Then(1.2, k => { });
            Then(() =>
            {
                lime = from + extra; dose.Set(0); double ph = PHWith(lime);
                Message = ph < 3.5 ? "The water is still very acidic. There is not enough lime yet."
                    : ph < Low ? "Almost there, but the water is still too acidic for the stream."
                    : ph <= High ? "The pH is safe. The dissolved iron has settled out and the water is clear. You can open the gate."
                    : "Too much lime. Now the water is too basic for the stream.";
            });
        }

        void Release()
        {
            released = true; double ph = PHWith(lime);
            bool safe = ph >= Low && ph <= High;
            Message = "The gate is open. Watch the fish.";
            Then(1.0, k => outflow = k);
            Then(2.4, k => { streamPh = 7.4 + (ph - 7.4) * k; if (!safe) fishy = Math.Max(0, k * 1.4 - 0.4); });
            Then(() => Message = safe ? "The fish are fine. Your calculation protected the stream."
                : ph < Low ? "The stream turned acidic and the fish died. Fill the tank again and calculate the mass of lime." : "The stream turned too basic and the fish died. Fill the tank again and use less lime.");
        }

        void Again()
        {
            released = false; lime = adding = outflow = fishy = 0; streamPh = 7.4; dose.Set(0); mixed = start;
            Message = $"The tank holds {Num(volume)} m³ of new mine water. Its pH is 2.";
        }

        protected override void Tick(double dt)
        {
            clock += dt; if (mixed == 0) mixed = start;
            StepMoves(dt);
            if (!Busy) mixed = PHWith(lime);
            shownPh = Ease(shownPh, mixed, 4, dt);

            // Dissolved iron makes the water orange. It settles as the acid is neutralised. Too much lime makes the water milky.
            string colour = shownPh < 6 ? Mix("C46A28", "8FC7CC", (shownPh - 3) / 3) : Mix("8FC7CC", "EDEFE8", (shownPh - 9) / 2);
            tank.Liquid.Colour = colour; tank.Liquid.Volume = tank.Model.Capacity * (0.86 - 0.16 * outflow);
            tank["Paddle"].Turn = new V3(0, clock * (Busy && !released ? 150 : 40) % 360, 0);
            powder.Rate = adding * 60; powder.Floor = tank.Surface.Y;
            board.Text = "pH " + Num(shownPh, 1); board.Colour = shownPh < Low || shownPh > High ? "FF6B5E" : "7CF29A";

            string water = streamPh < 6 ? Mix("C46A28", "4F97A8", (streamPh - 3) / 3) : Mix("4F97A8", "DDE5DE", (streamPh - 9) / 2);
            river.Colour = water; river.Alpha = 0.6;
            river.Sheet(36, 4, (u, v) => new V3((u - 0.5) * 26, 0.022 * Math.Sin(u * 95 - clock * 3 + v * 3) + 0.015 * Math.Sin(u * 41 - clock * 2), (v - 0.5) * 2.95));
            fall.Visible = outflow > 0.05; fall.Colour = colour;
            if (fall.Visible) fall.Tube(Enumerable.Range(0, 6).Select(i => new V3(0, 0.38 - 0.4 * i * i / 25.0, -0.9 - 0.09 * i)).ToList(), 0.17 * outflow, 10);
            splash.Rate = outflow * 26;

            for (int i = 0; i < 4; i++)
            {
                // Live fish swim to and fro below the surface. Dead fish drift on their backs at the surface.
                double speed = 0.35 + 0.08 * i, phase = clock * speed + i * 1.9, turnTime = Math.Cos(phase);
                double x = -0.9 + (i - 1.5) * 1.9 + 1.3 * Math.Sin(phase), z = -2.75 + 0.35 * i;
                if (fishy > 0) { x = stopped[i] + 0.15 * (clock - stopClock); }
                else { stopped[i] = x; stopClock = clock; facing[i] = Ease(facing[i], turnTime > 0 ? 0 : 180, 5, dt); }
                var f = fish[i];
                f.At = new V3(x, -0.2 + 0.03 * Math.Sin(clock * 2 + i) + 0.25 * fishy, z); f.Scale = 1.7;
                f.Turn = new V3(165 * fishy, facing[i] + (fishy > 0 ? 0 : 7 * Math.Sin(clock * 9 + i)), 0);
                f["Body"].Colour = Mix("D07A2D", "B9B3A6", fishy);
            }
        }
        readonly double[] stopped = new double[4], facing = new double[4]; double stopClock;

        double Moles => Acid * volume * 1000;
        double Stone => Moles / 2 * StoneM / 1000;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "[H₃O⁺] from pH", Marks = 2, Unit = "mol·dm⁻³", Ask = "The mine water has a pH of 2. Calculate the concentration of its H₃O⁺ ions.",
                Answer = () => 0.01, Slips = { new Slip { Code = "pH-not-power", Value = () => 2, Help = "pH is a logarithm. Undo it with 10 to the power −pH." }, new Slip { Code = "sign-of-power", Value = () => 100, Help = "Check the sign of the power." } },
                Working = () => new[] { "pH = −log[H₃O⁺]", "[H₃O⁺] = 10<sup>−2</sup> = 0,01 mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Moles in the tank", Marks = 2, Unit = "mol", Ask = $"How many moles of H₃O⁺ are in {Num(volume)} m³ of this water?",
                Answer = () => Moles, Slips = { new Slip { Code = "m3-not-dm3", Value = () => Acid * volume, Help = "Change m³ to dm³: 1 m³ is 1 000 dm³." } },
                Working = () => new[] { $"V = {Num(volume)} × 1 000 = {Num(volume * 1000)} dm³", "n = cV", $"= (0,01)({Num(volume * 1000)}) = {Num(Moles)} mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Limestone instead of lime", Marks = 4, Unit = "kg", Ask = "Limestone, CaCO₃, is cheaper than lime. Calculate the mass of limestone that neutralises the same tank: CaCO₃ + 2H₃O⁺ → Ca²⁺ + CO₂ + 3H₂O. M(CaCO₃) = 100 g·mol⁻¹.",
                Answer = () => Stone,
                Slips =
                {
                    new Slip { Code = "mole-ratio", Value = () => Stone * 2, Help = "Look at the equation. One mole of limestone reacts with two moles of H₃O⁺." },
                    new Slip { Code = "ratio-upside-down", Value = () => Stone * 4, Help = "The ratio is the other way round. You need fewer moles of limestone than of H₃O⁺." },
                    new Slip { Code = "wrong-molar-mass", Value = () => Needed, Help = "That is the mass of lime. Limestone has a different molar mass." },
                    new Slip { Code = "g-not-kg", Value = () => Stone * 1000, Help = "Change the mass from grams to kilograms." }
                },
                Working = () => new[] { $"n(CaCO₃) = {Num(Moles)} ÷ 2 = {Num(Moles / 2)} mol", $"m = nM = ({Num(Moles / 2)})(100) = {Num(Stone * 1000)} g", $"= {Num(Stone)} kg" }
            });
            Questions.Add(new Question
            {
                Concept = "Too much of a good thing", Marks = 2, Ask = "Why can't the workers just add a lot of extra lime to be safe?",
                Options = new[] { "The extra OH⁻ ions make the water too basic for living things", "Extra lime makes the water acidic again", "Lime does not dissolve in neutral water" },
                Right = 0, Why = "After all the H₃O⁺ is used up, every extra mole of Ca(OH)₂ adds two moles of OH⁻. The pH rises quickly above 9,5.",
                Slips = { new Slip { Option = 1, Code = "excess-reverses", Help = "Lime is a base. Can more base make water acidic?" } }
            });
        }
    }
}
