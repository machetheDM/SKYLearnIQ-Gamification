using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// [Co(H₂O)₆]²⁺ (pink) + 4Cl⁻ ⇌ [CoCl₄]²⁻ (blue) + 6H₂O, forward endothermic.
    /// Real amounts: 15 cm³ of 0,1 mol·dm⁻³ cobalt with 3,5 mol·dm⁻³ chloride, which is violet at 25 °C.
    /// </summary>
    public class CobaltEquilibrium : Experiment
    {
        const double K25 = 7.4e-4, Heat = 50, StartVolume = 15, StartChloride = 3.5 * 15, Dose = 3;   // mmol of Cl⁻
        double volume, chloride, solid, warm, blue, settle, dose;    // solid is AgCl in mmol, warm in °C, blue is the share of [CoCl₄]²⁻
        double act = -1, cloud; string change = "", before = ""; bool pending; int place, from;       // 0 rack, 1 hot, 2 ice

        LabChoice stress, guess;
        Prop tube, rack, hot, ice, pipette, plate;
        Prop[] bottles; Shape sediment;
        Emitter drops;
        Sign tag;
        static readonly string[] Stresses = { "Hot water", "Ice water", "Concentrated HCl", "Water", "Silver nitrate" };

        public override string Id => "equilibrium-cobalt";
        public override string Title => "Shift an equilibrium: pink and blue cobalt ions";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use colour to see how temperature and concentration shift an equilibrium, and explain it with Le Chatelier's principle.";
        public override string[] Method => new[]
        {
            "Look at the colour of the test mixture. The tube next to it stays unchanged, so that you can compare.",
            "Choose a change and predict the new colour.",
            "Make the change, wait until the colour is steady, and record it.",
            "Take a fresh tube when you want to go back to the start."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The change you make: temperature, or the ions and water in the tube"), ("Dependent", "Colour of the solution"), ("Controlled", "The starting mixture, and 3 cm³ for every liquid you add") };
        public override string[] Safety => new[] { "Cobalt salts are poisonous and may cause cancer. Wear gloves and do not pour them down the drain.", "Concentrated hydrochloric acid gives off harmful fumes. Use a fume cupboard.", "Silver nitrate stains and burns the skin." };
        public override string Model => "The colours follow the real equilibrium equation, with a constant and a ΔH of about the right size. Real solutions also hold small amounts of other cobalt ions. The silver nitrate is very concentrated (5 mol·dm⁻³), because the tube holds a lot of chloride.";
        public override string[] DataSheet => new[] { "[Co(H₂O)₆]²⁺ + 4Cl⁻ ⇌ [CoCl₄]²⁻ + 6H₂O", "[Co(H₂O)₆]²⁺ is pink", "[CoCl₄]²⁻ is blue", "Ag⁺ + Cl⁻ → AgCl (white solid)" };

        static readonly V3 HotAt = new V3(-0.5, 0.3, 0.1), IceAt = new V3(0.68, 0, 0.1);

        protected override void Build()
        {
            Scene.Look(0.2, 1.05, 0, 8.9, 0, 12);
            rack = Scene.Add("PairRack", -2.05, 0, 0);
            foreach (var (n, text) in new[] { (1, "Compare"), (2, "Test") }) { var s = Scene.Display(rack, "Label" + n, 0.13); s.Text = text; }
            var same = Scene.Add("HotTube"); same.At = rack.Anchor("Tube1"); same.Liquid.Volume = StartVolume; Paint(same, Share(StartChloride / StartVolume, 25));
            tube = Scene.Add("HotTube"); tube.Tap = "do"; tag = Scene.Label("", 0, 0, 0, 0.14);
            plate = Scene.Add("HotPlate", HotAt.X, 0, 0.1); plate["Plate"].Glow = 0.8; plate["Plate"].Colour = "D4472A"; Scene.Display(plate, "Display", 0.12, "FDBA74").Text = "80 °C";
            hot = Scene.Add("Beaker", HotAt.X, HotAt.Y, HotAt.Z); hot.Liquid.Volume = 210; hot.Liquid.Alpha = 0.18;
            ice = Scene.Add("Beaker", IceAt.X, IceAt.Y, IceAt.Z); ice.Liquid.Volume = 210; ice.Liquid.Alpha = 0.2; ice.Liquid.Colour = "CDE8F7";
            Scene.Add("Ice", IceAt.X, 0.57, IceAt.Z);
            foreach (var at in new[] { HotAt, IceAt }) { var back = Scene.Add("Tile", at.X, 0.7, 0.75); back.Turn = new V3(-90, 0, 0); back.Scale = 0.95; }
            bottles = new[] { ("HCl", 0.19, "FFFFFF", 1.55), ("Water", 0.18, "BFE0F5", 2.25), ("AgNO₃", 0.17, "E5E7EB", 2.95) }.Select(b =>
            { var p = Scene.Add("Bottle", b.Item4, 0, 0.3); p.Scale = 0.92; p["Label"].Colour = b.Item3; Scene.Display(p, "Label", b.Item2).Text = b.Item1; return p; }).ToArray();
            pipette = Scene.Add("RatePipette", 0, 3, 0);
            sediment = Scene.Shape("F7F7F2"); sediment.Parent = tube;
            drops = Scene.Emit(new Emitter { Size = 0.028, Colour = "E4EEF4", Gravity = 12, Life = 0.35, Alpha = 0.95 });

            stress = Choice("stress", "Change", Stresses); stress.Enabled = () => act < 0;
            guess = Choice("guess", "I predict that the solution becomes", new[] { "Bluer", "Pinker", "No change" }); guess.Enabled = () => act < 0 && !pending;
            var go = Button("do", "Make the change", Do, true);
            go.Text = () => stress.Index == 0 ? "Put the tube in hot water" : stress.Index == 1 ? "Put the tube in ice water" : "Add 3 cm³ to the tube";
            go.Enabled = () => act < 0 && (stress.Index < 2 ? place != stress.Index + 1 : volume < 40);
            Button("fresh", "Take a fresh tube", Fresh).Enabled = () => act < 0;
            Read("Tube", () => $"{Num(warm, 0)} °C, {Num(volume, 0)} cm³");
            Table.Columns = new[] { new Column("Change"), new Column("Prediction"), new Column("Colour before"), new Column("Colour after") };
            Table.Needed = 4; Table.MaxRows = 10;
            Fresh();
            Message = "At 25 °C the mixture is violet: it holds pink and blue ions. Choose a change and predict what you will see.";
            Ask();
        }

        void Fresh()
        {
            volume = StartVolume; chloride = StartChloride; solid = 0; warm = 25; place = from = 0; act = -1; pending = false; cloud = 0; dose = 0;
            blue = Share(chloride / volume, warm); tube.At = rack.Anchor("Tube2"); Message = "A fresh violet mixture at 25 °C.";
        }

        /// <summary>The share of cobalt that is [CoCl₄]²⁻ at equilibrium. There is far more chloride than cobalt.</summary>
        static double Share(double cl, double celsius) { double r = K25 * Boost(Heat, celsius + 273, 298) * Math.Pow(cl, 4); return r / (1 + r); }

        /// <summary>How blue it looks. The blue ion colours the water much more strongly than the pink one.</summary>
        static double Look(double share) => 8 * share / (8 * share + 1 - share);
        static string Colour(double share) { double s = Look(share); return s < 0.25 ? "Pink" : s < 0.4 ? "Pink-violet" : s < 0.6 ? "Violet" : s < 0.8 ? "Blue-violet" : "Blue"; }
        static void Paint(Prop p, double share)
        {
            double s = Look(share);
            p.Liquid.Colour = s < 0.5 ? Mix("F27FA5", "8A4FC0", s * 2) : Mix("8A4FC0", "1747D1", s * 2 - 1); p.Liquid.Alpha = 0.82;
        }

        void Do()
        {
            before = Colour(blue); act = 0; dose = 0; pending = true; change = Stresses[stress.Index]; from = place; settle = 0;
            if (stress.Index < 2) { place = stress.Index + 1; Message = place == 1 ? "The tube warms up in the hot water." : "The tube cools down in the ice water."; }
            else { place = 0; Message = $"Adding 3 cm³ of {(stress.Index == 2 ? "concentrated hydrochloric acid" : stress.Index == 3 ? "water" : "silver nitrate solution")}."; }
        }

        V3 Spot(int where) => where == 0 ? rack.Anchor("Tube2") : (where == 1 ? HotAt : IceAt) + V3.Up * 0.07;

        protected override void Tick(double dt)
        {
            if (act >= 0)
            {
                act += dt; double carry = from == place ? 0 : 1.6, pour = stress.Index >= 2 ? 2.2 : 0;
                tube.At = from == place ? Spot(place) : Carry(Spot(from), Spot(place), act / carry, 1.75);
                double p = act - carry;
                if (pour > 0 && p > 0.7 && p < 1.7) Add(Math.Min(Dose - dose, Dose * dt / 0.9));
                if (pour > 0 && p >= 1.7 && dose < Dose) Add(Dose - dose);
                if (p >= pour && (settle += dt) > 3.2 && Math.Abs(warm - Bath) < 1.5)
                {
                    act = -1; Message = solid > 0.1 && change == "Silver nitrate" ? "A white solid has formed and the colour is steady. Record what you see." : "The colour is steady. Record what you see.";
                }
                double reach = pour == 0 ? 0 : Smooth(p / 0.6) * (1 - Smooth((p - 1.7) / 0.5));
                pipette.Visible = pour > 0 && p > 0;
                if (pipette.Visible)
                {
                    pipette.At = V3.Lerp(bottles[stress.Index - 2].Anchor("Label") + new V3(0, 1.1, -0.5), Spot(0) + V3.Up * 1.72, reach);
                    pipette["Fill"].Scale = new V3(1, Math.Max(0.02, 1 - dose / Dose), 1); pipette["Fill"].Colour = "DCEBF7";
                }
                drops.At = Spot(0) + V3.Up * 1.7; drops.Rate = pour > 0 && p > 0.7 && p < 1.6 ? 26 : 0;
            }
            else { tube.At = Spot(place); pipette.Visible = false; drops.Rate = 0; }

            // In a bath the tube warms or cools; in the rack it slowly goes back to room temperature.
            warm = Ease(warm, Bath, 1.3, act >= 0 && from != place && act < 1.6 ? 0 : dt);
            blue = Ease(blue, Share(chloride / volume, warm), 2.2, dt);
            cloud = Ease(cloud, 0, 0.7, dt);
            Paint(tube, blue); tube.Liquid.Volume = volume;
            if (cloud > 0.02) { tube.Liquid.Colour = Mix(tube.Liquid.Colour, "F7F7F2", cloud); tube.Liquid.Alpha = 0.82 + 0.15 * cloud; }
            double depth = Math.Min(0.3, solid * 0.004) * (1 - cloud);
            sediment.Visible = depth > 0.01;
            if (sediment.Visible) sediment.Spin(new[] { (0.0, 0.015), (0.075, 0.035), (0.111, 0.09), (0.12, 0.1 + depth), (0.0, 0.1 + depth) }, 26);
            tag.At = tube.At + V3.Up * 1.78; tag.Text = Colour(blue); tag.Visible = act < 0;
        }
        double Bath => place == 1 ? 80 : place == 2 ? 1 : 25;

        void Add(double v)
        {
            dose += v; volume += v;
            if (stress.Index == 2) chloride += 11 * v;                      // concentrated acid is about 11 mol·dm⁻³
            if (stress.Index == 4) { double ag = Math.Min(5 * v, chloride - 0.5); chloride -= ag; solid += ag; cloud = Math.Min(1, cloud + v / Dose * 1.1); }
        }

        protected override Cell[] Measure()
        {
            if (act >= 0) { Message = "Wait until the colour is steady."; return null; }
            if (!pending) { Message = "Make a change first."; return null; }
            pending = false; string after = Colour(blue);
            Message = "Recorded. Try another change, or take a fresh tube.";
            return new Cell[] { change, guess.Picked, before, after + (change == "Silver nitrate" ? ", white solid" : "") };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Heat and equilibrium", Marks = 2, Ask = "Use your results for hot and ice water. What do they show about the forward reaction (towards blue)?",
                Options = new[] { "It is endothermic", "It is exothermic", "It is not affected by temperature" },
                Right = 0, Why = "Heating favours the endothermic reaction. The tube turned blue in hot water, so the forward reaction takes in heat.",
                Slips = { new Slip { Option = 1, Code = "heat-direction", Help = "Heating favours the reaction that uses up heat. Which colour did you see in hot water?" }, new Slip { Option = 2, Code = "no-effect", Help = "Compare the two colours in your table." } }
            });
            Questions.Add(new Question
            {
                Concept = "Adding an ion", Marks = 2, Ask = "Which explanation fits what concentrated hydrochloric acid does?",
                Options = new[] { "More Cl⁻ ions: the forward reaction is favoured to use some of them up", "More H⁺ ions: the reverse reaction is favoured to use some of them up", "The acid warms the tube, so the exothermic reaction is favoured" },
                Right = 0, Why = "By Le Chatelier's principle the system works against the change. It uses up chloride ions, which forms more blue [CoCl₄]²⁻.",
                Slips = { new Slip { Option = 1, Code = "wrong-ion", Help = "Look at the equation. Which ion of the acid is in it?" }, new Slip { Option = 2, Code = "wrong-stress", Help = "The important change is a concentration. Which ion in the equation comes from the acid?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Removing an ion", Marks = 3, Ask = "Silver nitrate has no cobalt and no chloride ions. Why does the colour change?",
                Options = new[] { "Ag⁺ takes Cl⁻ out of the solution as solid AgCl, so the reverse reaction is favoured", "Ag⁺ is pink and hides the blue colour", "Ag⁺ takes Cl⁻ out of the solution as solid AgCl, so the forward reaction is favoured", "NO₃⁻ reacts with the blue ion" },
                Right = 0, Why = "The white solid is silver chloride. The concentration of Cl⁻ drops, so the reverse reaction is favoured to make more Cl⁻. That also makes more pink ions.",
                Slips =
                {
                    new Slip { Option = 1, Code = "colour-of-reagent", Help = "Silver nitrate solution is colourless. What was the white solid?" },
                    new Slip { Option = 2, Code = "shift-direction", Help = "You found the white solid. Now think: which reaction makes more chloride ions?" },
                    new Slip { Option = 3, Code = "wrong-ion", Help = "What was the white solid, and which ion did it take out?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Equilibrium constant", Marks = 2, Ask = "Acid is added at constant temperature and more blue ions form. What happens to K<sub>c</sub>?",
                Options = new[] { "It stays the same", "It increases", "It decreases" },
                Right = 0, Why = "K<sub>c</sub> changes only when the temperature changes. The concentrations change until their ratio equals K<sub>c</sub> again.",
                Slips = { new Slip { Option = 1, Code = "kc-with-concentration", Help = "Which one factor can change K<sub>c</sub>?" }, new Slip { Option = 2, Code = "kc-with-concentration", Help = "Which one factor can change K<sub>c</sub>?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Fair comparison", Marks = 2, Ask = "The acid and the silver nitrate are both solutions in water. Why is it useful to test plain water as well?",
                Options = new[] { "To see what part of the colour change comes from dilution", "To make sure that the tube is clean", "To cool the mixture down between tests" },
                Right = 0, Why = "Every solution that you add also adds water, and water shifts this equilibrium. The test with plain water is the control."
            });
        }
    }
}
