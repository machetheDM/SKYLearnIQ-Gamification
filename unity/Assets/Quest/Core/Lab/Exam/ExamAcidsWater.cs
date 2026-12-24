using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Water can give a proton and take one. On the board one proton moves between two large molecules. On the bench pure
    /// water is heated: its pH falls below 7, but it stays neutral.
    /// </summary>
    public class ExamAcidsWater : AcidsProblem
    {
        static readonly (double t, double kw)[] sets = { (40, 2.9e-14), (60, 9.6e-14), (80, 2.5e-13) };     // °C and Kw, from pKw = 4470,99/T − 6,0875 + 0,01706T
        const double Base = 0.02;                // mol·dm⁻³ of NaOH in the last question
        double hot, kw;
        double H3O => Math.Sqrt(kw);
        double PH => -Math.Log10(H3O);

        Prop board, beaker, plate, thermometer; AcidsDrop lens; Emitter steam; Sign degrees, meter, title, note, left, right; readonly List<Sign> rows = new List<Sign>();
        Question ph;

        public override string Id => "exam-acids-water";
        public override string Title => "Water: acid, base or neutral?";
        public override string Aim => "Follow one proton to see what water does. Then find the pH of pure water when it is hot.";
        public override string[] Problem => new[]
        {
            "The hydrogen carbonate ion, HCO<sub>3</sub><sup>−</sup>, reacts with water. One of the reactions is: HCO<sub>3</sub><sup>−</sup>(aq) + H<sub>2</sub>O(l) ⇌ H<sub>2</sub>CO<sub>3</sub>(aq) + OH<sup>−</sup>(aq)",
            "Water molecules also react with each other: 2H<sub>2</sub>O(l) ⇌ H<sub>3</sub>O<sup>+</sup>(aq) + OH<sup>−</sup>(aq)",
            $"Ayesha heats a beaker of pure water from 25 °C to {Num(hot)} °C. The ionisation constant of water, K<sub>w</sub>, is 1 × 10⁻¹⁴ at 25 °C and {Sci(kw, 1)} at {Num(hot)} °C."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 7.1 and 7.2", "NSC November 2025 P2, question 7.1" };
        public override string Model => "The molecules on the board are far too large, and the lens shows far too many ions: in pure water at 25 °C only about 2 in every 1 000 million molecules are ionised. The water heats faster than in real life.";
        public override string[] DataSheet => new[] { "K<sub>w</sub> = [H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>]", "pH = −log[H<sub>3</sub>O<sup>+</sup>]" };

        Sign Words(double u, double v, double size, string colour)
        {
            var s = new Sign { Id = "t" + (Scene.Signs.Count + 1), Size = size, Colour = colour, Parent = board, At = new V3(u, board.Model.Anchors["Face"].Y + v, -0.06) };
            Scene.Signs.Add(s); return s;
        }

        protected override void Build()
        {
            (hot, kw) = sets[Random.Next(sets.Length)];
            Scene.Look(-0.22, 2.62, 0, 10.7, 3, 7);
            board = Scene.Add("AcidsBoard", -1.25, 0, 1.25);
            title = Words(0, 0.88, 0.27, "0F172A"); note = Words(0, -1.05, 0.2, "B45309"); left = Words(-1.05, -0.68, 0.32, "0F172A"); right = Words(1.05, -0.68, 0.32, "0F172A");
            for (int i = 0; i < 6; i++) rows.Add(Words(new[] { -1.75, 0, 1.75 }[i % 3], i < 3 ? 0.2 : -0.45, 0.25, i < 3 ? "1D4ED8" : "B91C1C"));
            plate = Scene.Add("AcidsHotplate", -0.6, 0, -0.2); plate.Tap = "play"; var top = plate.Anchor("Plate");
            beaker = Scene.Add("Beaker", top.X, top.Y, top.Z); beaker.Tap = "play"; beaker.Liquid.Volume = 240; beaker.Liquid.Colour = "CFE8F5"; beaker.Liquid.Alpha = 0.6;
            thermometer = Scene.Add("Thermometer", top.X - 0.16, top.Y + 0.1, top.Z); thermometer.Scale = 0.72; thermometer.Turn = new V3(0, 0, 5);
            var probe = Scene.Add("PhProbe", top.X + 0.13, top.Y + 0.12, top.Z - 0.1); probe.Turn = new V3(-4, 0, -9);
            var box = Scene.Add("PhMeter", 1.9, 0, -0.3, 6); meter = Scene.Display(box, "Display", 0.26); Scene.Cable(probe.Anchor("Cable"), box.Anchor("Socket"), "1F2937", 0.3);
            degrees = Scene.Label("", top.X - 0.95, 1.75, top.Z, 0.28, "B91C1C");
            steam = Scene.Emit(new Emitter { Size = 0.05, Grow = 0.12, Colour = "FFFFFF", Speed = new V3(0, 0.4, 0), Spread = 0.22, Wander = 0.15, Life = 1.3, Alpha = 0.16 });
            lens = new AcidsDrop(Scene, 2.42, 4.0, 1.0, 42, 0.95) { Glow = true };
            Ask();
            Story((4.5, "HCO₃⁻ and water", "The orange ball on the board is a proton, H⁺. Press Play and see where it goes."),
                (4.5, "Water and water", "Now two water molecules meet. One gives a proton, and the other one takes it."),
                (2.5, "Water at 25 °C", "The beaker holds pure water. The ions glow. For each H₃O⁺ ion there is one OH⁻ ion."),
                (5, "Heat the water", "The temperature goes up. Watch the number of ions in the lens."),
                (2.5, $"Water at {Num(hot)} °C", "There are more ions now, but still one OH⁻ for each H₃O⁺."));
        }

        protected override void Pose(double dt)
        {
            double warm = Part(3), temp = 25 + (hot - 25) * warm; bool hopping = StepNow < 2;
            degrees.Text = Num(temp, 0) + " °C"; thermometer["Thread"].Scale = new V3(1, (0.4 + 0.02 * temp) / 2.4, 1);
            plate["Ring"].Colour = Mix("3B3F46", "E2502A", StepNow == 3 ? 1 : 0.15 * warm); plate["Ring"].Glow = StepNow == 3 ? 1.2 : 0; plate["Knob"].Turn = new V3(0, 0, StepNow == 3 ? -110 : 0);
            steam.At = beaker.Surface + V3.Up * 0.1; steam.Rate = temp > 45 ? (temp - 45) * 0.35 : 0;
            meter.Text = StepNow < 2 ? "pH –" : warm <= 0 ? "pH 7,00" : ph.Closed ? "pH " + Fix(warm >= 1 ? PH : Warm(temp) / 2, 2) : "pH ?";

            Scene.Dots.Clear();
            title.Text = StepNow == 0 ? "HCO₃⁻ + H₂O ⇌ H₂CO₃ + OH⁻" : "2H₂O ⇌ H₃O⁺ + OH⁻"; note.Text = hopping ? "Orange: the proton (H⁺) that moves" : "";
            left.Visible = right.Visible = hopping; foreach (var r in rows) r.Visible = !hopping;
            if (hopping) Hop(StepNow == 0, Part(StepNow, 0.25, 0.75));
            else
            {
                string[] cells = { "25 °C", "Kw = 1 × 10⁻¹⁴", "pH 7,00", $"{Num(hot)} °C", $"Kw = {Sci(kw, 1)}", ph.Closed ? "pH " + Fix(PH, 2) : "pH ?" };
                for (int i = 0; i < 6; i++) { rows[i].Text = cells[i]; if (i >= 3) rows[i].Visible = warm >= 1; }
            }
            int ions = 2 + (int)Math.Round(warm * 4); lens.Set(("H₂O", 12), ("H₃O⁺", ions), ("OH⁻", ions)); lens.Step(dt); Tell();
        }

        /// <summary>pKw at a temperature in °C.</summary>
        static double Warm(double t) { double k = t + 273.15; return 4470.99 / k - 6.0875 + 0.01706 * k; }

        /// <summary>Two large molecules on the board. The one on the right gives a proton to the one on the left.</summary>
        void Hop(bool carbonate, double k)
        {
            const string oxygen = "D7263D", carbon = "4B5563", hydrogen = "AEBBCB", proton = "F59E0B";
            double y = board.Model.Anchors["Face"].Y + 0.08;
            void Ball(double u, double v, double size, string colour, double front = 0) => Scene.Dots.Add(new Dot { At = board.Place(new V3(u, y + v, -0.3 - front)), Size = size, Colour = colour, Alpha = 1 });
            double near = 0.35 * Math.Sin(k * Math.PI), a = -1.05 + near, b = 1.05 - near;
            V3 landing;
            if (carbonate)
            {
                Ball(a, 0, 0.17, carbon); Ball(a - 0.16, 0.27, 0.19, oxygen); Ball(a - 0.16, -0.27, 0.19, oxygen); Ball(a + 0.31, 0, 0.19, oxygen); Ball(a - 0.38, 0.34, 0.12, hydrogen);
                landing = new V3(a + 0.55, 0.05, 0);
            }
            else { Ball(a, 0, 0.21, oxygen); Ball(a - 0.13, 0.22, 0.12, hydrogen); Ball(a - 0.13, -0.22, 0.12, hydrogen); landing = new V3(a + 0.26, 0, 0); }
            Ball(b, 0, 0.21, oxygen); Ball(b + 0.17, 0.19, 0.12, hydrogen);
            var p = V3.Lerp(new V3(b - 0.24, -0.08, 0), landing, k); Ball(p.X, p.Y, 0.13, proton, 0.05);
            left.Text = carbonate ? k < 0.5 ? "HCO₃⁻" : "H₂CO₃" : k < 0.5 ? "H₂O" : "H₃O⁺"; right.Text = k < 0.5 ? "H₂O" : "OH⁻";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Ampholyte", Marks = 2, Ask = "Both water and HCO<sub>3</sub><sup>−</sup> are ampholytes. Define the term ampholyte.",
                Options = new[] { "A substance that can act as an acid or as a base", "A substance that is neither an acid nor a base", "A substance that can give two protons", "A substance that conducts electricity when it is dissolved" },
                Why = "An ampholyte can give a proton in one reaction and take a proton in another one.",
                Slips = { new Slip { Option = 1, Code = "ampholyte-is-neutral", Help = "It is the other way round: it can be both." }, new Slip { Option = 2, Code = "ampholyte-is-diprotic", Help = "That is a diprotic acid." }, new Slip { Option = 3, Code = "ampholyte-is-electrolyte", Help = "That is an electrolyte." } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The role of water", Marks = 2, Ask = "Does water act as an acid or as a base in its reaction with HCO<sub>3</sub><sup>−</sup> to form H<sub>2</sub>CO<sub>3</sub>? Choose the correct answer and reason.",
                Options = new[] { "As an acid, because it donates a proton to HCO<sub>3</sub><sup>−</sup>", "As a base, because it accepts a proton from HCO<sub>3</sub><sup>−</sup>", "As a base, because OH<sup>−</sup> ions form", "As neither, because water is neutral" },
                Why = "H₂O becomes OH⁻, so it has lost a proton. The substance that donates a proton is the acid.",
                Slips = { new Slip { Option = 1, Code = "direction-of-proton", Help = "Compare H₂O with OH⁻. Did it gain or lose an H⁺?" }, new Slip { Option = 2, Code = "product-names-role", Help = "Look at what water does with its proton, not at what is formed." } },
                Show = Watch(0, 0, "Follow the orange proton. Which particle had it first, and which one has it at the end?")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Conjugate base", Marks = 1, Ask = "Write down the formula of the conjugate base of HCO<sub>3</sub><sup>−</sup>.",
                Options = new[] { "CO<sub>3</sub><sup>2−</sup>", "H<sub>2</sub>CO<sub>3</sub>", "OH<sup>−</sup>", "CO<sub>2</sub>" },
                Why = "The conjugate base is what is left when the acid has given away one proton: HCO₃⁻ → CO₃²⁻ + H⁺.",
                Slips = { new Slip { Option = 1, Code = "conjugate-acid-given", Help = "That is the conjugate acid: it has one more proton." }, new Slip { Option = 2, Code = "wrong-pair", Help = "OH⁻ belongs to the pair H₂O and OH⁻." } }
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Is the ionisation endothermic", Marks = 3, Ask = "Is the ionisation of water exothermic or endothermic? Use the values of K<sub>w</sub>.",
                Options = new[]
                {
                    "Endothermic: K<sub>w</sub> increases with temperature, so heating favours the forward reaction", "Exothermic: K<sub>w</sub> increases with temperature, so heating favours the forward reaction",
                    "Exothermic: K<sub>w</sub> increases with temperature, so heating favours the reverse reaction", "Endothermic: K<sub>w</sub> decreases with temperature, so heating favours the reverse reaction"
                },
                Why = "A larger K<sub>w</sub> means more products. An increase in temperature favours the endothermic reaction, so the forward reaction is endothermic.",
                Slips = { new Slip { Option = 1, Code = "heat-favours-exothermic", Help = "Which reaction does an increase in temperature favour, by Le Chatelier's principle?" }, new Slip { Option = 2, Code = "k-larger-reverse", Help = "A larger Kw means a larger concentration of ions. Which reaction makes ions?" }, new Slip { Option = 3, Code = "powers-of-ten", Help = "Compare the two values again. Which one is larger?" } },
                Show = Watch(3, 3, "Watch the ions in the lens while the temperature increases.")
            });
            Questions.Add(ph = new Question
            {
                Number = "1.5", Concept = "pH of hot water", Marks = 4, Ask = $"Calculate the pH of pure water at {Num(hot)} °C.",
                Why = "In pure water [H<sub>3</sub>O<sup>+</sup>] = [OH<sup>−</sup>] at every temperature, so K<sub>w</sub> = [H<sub>3</sub>O<sup>+</sup>]<sup>2</sup>.",
                Answer = () => PH, Within = 0.003, WithinAmount = 0.03,
                Slips = { new Slip { Code = "root-forgotten", Value = () => -Math.Log10(kw), Help = "Kw is the product of two concentrations that are equal. Take the square root first." }, new Slip { Code = "always-seven", Value = () => 7, Help = "That is only at 25 °C. Use the new value of Kw." } },
                Working = () => new[] { "K<sub>w</sub> = [H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>], and [H<sub>3</sub>O<sup>+</sup>] = [OH<sup>−</sup>]", $"{Sci(kw, 1)} = [H<sub>3</sub>O<sup>+</sup>]<sup>2</sup>", $"[H<sub>3</sub>O<sup>+</sup>] = {Sci(H3O)} mol·dm⁻³", $"pH = −log({Sci(H3O)}) = {Num(PH)}" },
                Show = See(4, 0.5, "Count the H₃O⁺ ions and the OH⁻ ions in the lens."),
                Prove = See(4, 0.5, "Read the pH meter.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Hot water is neutral", Marks = 2, Ask = $"Is pure water at {Num(hot)} °C acidic, basic or neutral?",
                Options = new[] { "Neutral, because [H<sub>3</sub>O<sup>+</sup>] is equal to [OH<sup>−</sup>]", "Acidic, because its pH is less than 7", "Acidic, because it contains more H<sub>3</sub>O<sup>+</sup> than at 25 °C", "Basic, because it contains more OH<sup>−</sup> than at 25 °C" },
                Why = "Neutral means equal concentrations of H₃O⁺ and OH⁻. A neutral solution has a pH of 7 only at 25 °C.",
                Slips = { new Slip { Option = 1, Code = "neutral-is-seven", Help = "A pH of 7 is neutral only at 25 °C. Compare the two ions." }, new Slip { Option = 2, Code = "more-ions-acidic", Help = "There is more OH⁻ too. Compare the two ions with each other." }, new Slip { Option = 3, Code = "more-ions-basic", Help = "There is more H₃O⁺ too. Compare the two ions with each other." } },
                Show = See(4, 0.5, "Compare the number of H₃O⁺ ions with the number of OH⁻ ions.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A base in hot water", Marks = 3, Unit = "mol·dm⁻³", Ask = $"A sodium hydroxide solution, NaOH(aq), has a concentration of {Num(Base)} mol·dm⁻³. Calculate the concentration of its H<sub>3</sub>O<sup>+</sup> ions at {Num(hot)} °C.",
                Why = "K<sub>w</sub> holds for every solution in water, but its value must be the one for the right temperature.",
                Answer = () => kw / Base, Within = 0.02,
                Slips = { new Slip { Code = "kw-of-25", Value = () => 1e-14 / Base, Help = $"You used Kw at 25 °C. The solution is at {Num(hot)} °C." }, new Slip { Code = "gave-hydroxide", Value = () => Base, Help = "That is [OH⁻]. Use Kw to find [H₃O⁺]." } },
                Working = () => new[] { $"NaOH is a strong base, so [OH<sup>−</sup>] = {Num(Base)} mol·dm⁻³", "K<sub>w</sub> = [H<sub>3</sub>O<sup>+</sup>][OH<sup>−</sup>]", $"{Sci(kw, 1)} = [H<sub>3</sub>O<sup>+</sup>]({Num(Base)})", $"[H<sub>3</sub>O<sup>+</sup>] = {Sci(kw / Base)} mol·dm⁻³" }
            });
        }
    }
}
