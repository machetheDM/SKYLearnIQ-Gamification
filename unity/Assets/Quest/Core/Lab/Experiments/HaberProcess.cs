using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Running an ammonia plant. N₂ + 3H₂ ⇌ 2NH₃, ΔH = −92 kJ·mol⁻¹. The equilibrium yield uses Gillespie and Beattie's
    /// equation for Kp. The share of that yield reached in one pass depends on the rate: temperature, pressure and catalyst.
    /// In this scene 1 unit is about 2 m.
    /// </summary>
    public class HaberProcess : Experiment
    {
        LabSlider temp, press; LabChoice catalyst;
        Prop converter, compressor, condenser, truck, sphere;
        double hot = 300, atm = 50, wheel, day = -1, truckAt; bool ran;
        readonly List<(V3[] path, string kind)> pipes = new List<(V3[], string)>();
        readonly List<(int pipe, double at, int kind)> flow = new List<(int, double, int)>(); Random chance;

        public override string Id => "haber-process";
        public override string Title => "Run a fertiliser plant: the Haber process";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Companies such as Sasol make ammonia for fertiliser and explosives. You are the plant operator: make at least 1 000 tonnes a day and earn at least R1 million a day.";
        public override string[] Method => new[]
        {
            "Set the temperature and pressure of the converter, and choose if it holds an iron catalyst.",
            "Watch the graph: the blue line is the yield at equilibrium, and the orange line is what one pass through the converter really makes.",
            "Run the plant for a day and record the result.",
            "Find settings that reach both targets, and explain why they work."
        };
        public override string[] Safety => new[] { "Ammonia gas is poisonous and burns the eyes and lungs.", "Hydrogen at high pressure can explode. Real plants use thick steel and gas alarms." };
        public override string Model => "The equilibrium yields come from published equations for ideal gases and are a few percent lower than real yields at high pressure. The rate, prices and costs are simple estimates made for this lab, not figures from a real company. Real plants pump the unused gas back to be used again, as the grey pipe shows.";
        public override string[] DataSheet => new[] { "N₂(g) + 3H₂(g) ⇌ 2NH₃(g)   ΔH < 0", "Molar mass: N₂ 28 g·mol⁻¹, H₂ 2 g·mol⁻¹, NH₃ 17 g·mol⁻¹", "1 atm = 101,3 kPa" };

        /// <summary>Percentage of ammonia at equilibrium when N₂ and H₂ start in the ratio 1 : 3.</summary>
        public static double Yield(double celsius, double atm)
        {
            double t = celsius + 273, kp = Math.Pow(10, -2.691122 * Math.Log10(t) - 5.519265e-5 * t + 1.848863e-7 * t * t + 2001.6 / t + 2.6899);
            double k = Math.Sqrt(27) / 16 * kp * atm;       // y/(1−y)² = k
            return 100 * (2 * k + 1 - Math.Sqrt(4 * k + 1)) / (2 * k);
        }
        /// <summary>The percentage made in one pass.</summary>
        public static double OnePass(double celsius, double atm, bool iron) =>
            Yield(celsius, atm) * (1 - Math.Exp(-1.1 * Boost(95, celsius + 273, 723) * (atm / 200) * (iron ? 1 : 2e-4)));
        public static double Tonnes(double celsius, double atm, bool iron) => 75 * OnePass(celsius, atm, iron);
        /// <summary>Millions of rand each day: sales, less gas, compression, thick steel, heating and catalyst.</summary>
        public static double Profit(double celsius, double atm, bool iron) =>
            Tonnes(celsius, atm, iron) * 0.0055 - 0.000062 * atm * atm - 0.3 * Math.Log(atm) - 0.0022 * (celsius - 20) - (iron ? 0.25 + 0.03 * Math.Max(0, celsius - 525) : 0);

        bool Iron => catalyst.Index == 1;
        static string Rand(double millions) => (millions < 0 ? "−R" : "R") + Fix(Math.Abs(millions), 1) + " million";

        protected override void Build()
        {
            chance = new Random(Seed);
            Scene.Room = "PlantYard"; Scene.Look(-0.35, 2.35, 0, 15.6, 0, 9);
            compressor = Scene.Add("Compressor", -4.4, 0.03, 0); compressor.Tap = "press";
            converter = Scene.Add("Converter", -1.55, 0.03, 0.3); converter.Tap = "temp";
            condenser = Scene.Add("Condenser", 1.05, 0.03, 0);
            sphere = Scene.Add("AmmoniaSphere", 3.75, 0.03, 0.5);
            truck = Scene.Add("FertiliserTruck", 3.1, 0.03, -2.5);
            foreach (var (text, x, y) in new[] { ("Compressor", -4.4, 2.25), ("Converter", -1.55, 5.6), ("Cooler", 1.05, 3.55), ("Storage", 3.75, 3.65) }) Scene.Label(text, x, y, -0.2, 0.24);

            V3 a = compressor.Anchor("Out"), top = converter.Anchor("Top"), foot = converter.Anchor("Foot"), into = condenser.Anchor("In"), low = condenser.Anchor("Out"), high = condenser.Anchor("Top"), tank = sphere.Anchor("In"), inlet = compressor.Anchor("In");
            Pipe("gas", "9DB7D1", 0.4, a, new V3(a.X, 4.2, a.Z), new V3(-3.4, 5.35, 0.2), new V3(top.X, 5.35, top.Z), top - V3.Up * 0.05);
            Pipe("mix", "9DB7D1", 0.4, foot - new V3(0.05, 0, 0), new V3(-0.15, foot.Y, 0.2), new V3(-0.15, into.Y, 0), into + new V3(0.05, 0, 0));
            Pipe("ammonia", "7FD0B5", 0.45, low - new V3(0.05, 0, 0), new V3(2.3, low.Y, 0), new V3(2.3, tank.Y, 0.4), tank + new V3(0.1, 0, 0));
            Pipe("gas", "9CA3AF", 0.5, high - V3.Up * 0.05, new V3(1.05, 3.15, 1.6), new V3(1.05, 0.35, 2.0), new V3(-5.9, 0.35, 1.9), new V3(-5.9, inlet.Y, 0), inlet + new V3(0.1, 0, 0));

            temp = Slider("temp", "Temperature", 300, 600, 25, 300, "°C", Changed);
            press = Slider("press", "Pressure", 50, 400, 25, 50, "atm", Changed);
            catalyst = Choice("catalyst", "Catalyst", new[] { "None", "Iron" }, Changed);
            temp.Enabled = press.Enabled = catalyst.Enabled = () => day < 0;
            var go = Button("run", "Run the plant for a day", () => { day = 0; ran = false; Message = "The plant is running."; }, true); go.Enabled = () => day < 0;
            Read("At equilibrium", () => Fix(Yield(temp.Value, press.Value), 0) + "% NH₃");
            Read("Made in a day", () => ran ? Num(Tonnes(temp.Value, press.Value, Iron), 0) + " t" : "–");
            Read("Profit", () => ran ? Rand(Profit(temp.Value, press.Value, Iron)) : "–");
            Table.Columns = new[] { new Column("Temperature", "°C", 0), new Column("Pressure", "atm", 0), new Column("Catalyst"), new Column("Yield at equilibrium", "%", 0), new Column("Ammonia made", "t", 0), new Column("Profit", "R million", 1) };
            Table.Needed = 2; Table.MaxRows = 12;
            for (int i = 0; i < 110; i++) flow.Add((i % 4, chance.NextDouble(), chance.Next(4)));
            Message = "The converter is at a low temperature and pressure, with no catalyst. Run the plant for a day and see what it makes.";
            Ask();
        }

        void Pipe(string kind, string colour, double alpha, params V3[] path)
        {
            path = Rounded(path); Scene.Shape(colour, alpha).Tube(path, 0.11); pipes.Add((path, kind));
        }

        void Changed() { ran = false; Message = Iron && temp.Value > 525 ? "Careful: above about 525 °C the iron catalyst loses its power and must be replaced often." : "Run the plant for a day to see the result."; }

        protected override void Tick(double dt)
        {
            hot = Ease(hot, temp.Value, 3, dt); atm = Ease(atm, press.Value, 3, dt);
            double made = Tonnes(temp.Value, press.Value, Iron), busy = day >= 0 ? 1 : 0.35;
            if (day >= 0)
            {
                day += dt / 4;
                if (day >= 1)
                {
                    day = -1; ran = true; double p = Profit(temp.Value, press.Value, Iron);
                    Message = made < 5 ? "Almost no ammonia formed. The reaction is far too slow." : made >= 1000 && p >= 1 ? $"Both targets reached: {Num(made, 0)} t of ammonia and a profit of {Rand(p)}. Record it."
                        : made >= 1000 ? $"{Num(made, 0)} t of ammonia, but the profit is {Rand(p)}. The costs are too high." : $"Only {Num(made, 0)} t of ammonia. The target is 1 000 t.";
                }
            }
            wheel += dt * 400 * busy; compressor["Wheel"].Turn = new V3(0, 0, -wheel % 360);
            compressor["Needle"].Turn = new V3(0, 0, 225 - atm / 450 * 270);
            double glow = (hot - 250) / 350; converter["Beds"].Colour = Iron ? Mix("4B3A33", "E0561F", glow) : Mix("8E8A84", "D98A6A", glow * 0.7); converter["Beds"].Glow = Iron ? glow * 0.9 : glow * 0.3; converter["Beds"].Visible = true;
            level = Ease(level, day >= 0 || ran ? Math.Min(1.5, 0.05 + made / 1500) : 0.05, 1.2, dt); condenser["Level"].Scale = new V3(1, level, 1);
            // The tanker drives off at the end of a good day and the next one comes in.
            truckAt = day >= 0 ? 0 : ran && made >= 300 ? Math.Min(1, truckAt + dt / 3) : Math.Max(0, truckAt - dt);
            double go = truckAt < 0.5 ? Smooth(truckAt * 2) * 9 : -14 + 14 * Smooth(truckAt * 2 - 1); truck.At = new V3(3.1 + go, 0.03, -2.5); truck.Visible = Math.Abs(go) < 8.9 && go > -7;

            // Specks inside the pipes: blue nitrogen, white hydrogen and green ammonia, in the shares that the converter really makes.
            Scene.Dots.Clear(); double share = OnePass(temp.Value, press.Value, Iron) / 100;
            for (int i = 0; i < flow.Count; i++)
            {
                var (pipe, at, kind) = flow[i]; var (path, what) = pipes[pipe];
                at += dt * (0.12 + 0.3 * busy) * (pipe == 3 ? 0.4 : 1); if (at > 1) { at -= 1; kind = chance.NextDouble() < (what == "mix" ? share : 0) ? 9 : chance.Next(4); }
                flow[i] = (pipe, at, kind); if (what == "ammonia" && (i / 4) % 27 >= made / 1200 * 20) continue;
                Scene.Dots.Add(new Dot { At = Along(path, at), Size = what == "ammonia" || kind == 9 ? 0.075 : 0.055, Alpha = 1, Bright = true, Colour = what == "ammonia" || kind == 9 ? "0F9D75" : kind == 0 ? "2F6FE4" : "FFFFFF" });
            }
        }
        double level = 0.05;

        static V3 Along(V3[] path, double at)
        {
            double total = 0; for (int i = 1; i < path.Length; i++) total += (path[i] - path[i - 1]).Length;
            double want = 0.03 * total + at * total * 0.94;
            for (int i = 1; i < path.Length; i++) { double l = (path[i] - path[i - 1]).Length; if (want <= l) return V3.Lerp(path[i - 1], path[i], want / l); want -= l; }
            return path[path.Length - 1];
        }

        protected override Cell[] Measure()
        {
            if (!ran) { Message = day >= 0 ? "Wait until the day is over." : "Run the plant for a day first."; return null; }
            double t = Tonnes(temp.Value, press.Value, Iron), p = Profit(temp.Value, press.Value, Iron); ran = false;
            Message = "Recorded. Change the settings and try to do better.";
            return new Cell[] { temp.Value, press.Value, catalyst.Picked, Math.Round(Yield(temp.Value, press.Value)), Math.Round(t), Math.Round(p, 1) };
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = $"Ammonia at {Num(press.Value)} atm", X = "Temperature (°C)", Y = "NH₃ in the gas (%)", MinX = 300, MaxX = 600, MinY = 0, MaxY = 80 };
            var eq = new Series { Name = "At equilibrium", Colour = "2563EB", Line = true }; var real = new Series { Name = Iron ? "Made in one pass, with iron" : "Made in one pass, no catalyst", Colour = "EA580C", Line = true };
            for (int t = 300; t <= 600; t += 10) { eq.Points.Add((t, Yield(t, press.Value))); real.Points.Add((t, OnePass(t, press.Value, Iron))); }
            var now = new Series { Name = "Your settings", Colour = "111827" }; now.Points.Add((temp.Value, OnePass(temp.Value, press.Value, Iron)));
            g.Series.AddRange(new[] { eq, real, now }); return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Choosing the temperature", Marks = 2, Ask = "Plants use about 450 °C, although a lower temperature gives a higher yield at equilibrium. Why?",
                Options = new[] { "At a lower temperature the reaction is too slow, so less ammonia is made each day", "A higher temperature favours the forward reaction", "The catalyst works only at exactly 450 °C" },
                Right = 0, Why = "The forward reaction is exothermic, so cold gas gives a high yield, but very slowly. About 450 °C is a compromise between yield and rate.",
                Slips = { new Slip { Option = 1, Code = "heat-direction", Help = "ΔH < 0. Which reaction does heating favour? Look at the blue line." }, new Slip { Option = 2, Code = "catalyst-exact", Help = "Try the catalyst at 425 °C and 475 °C." } }
            });
            Questions.Add(new Question
            {
                Concept = "Choosing the pressure", Marks = 2, Ask = "High pressure increases both the yield and the rate. Why does the plant not use the highest pressure?",
                Options = new[] { "The pumps, thick steel and energy cost more than the extra ammonia earns", "Very high pressure favours the reverse reaction", "The ammonia would become solid" },
                Right = 0, Why = "Four moles of gas become two, so pressure always favours ammonia. The cost and danger of very high pressure set the limit.",
                Slips = { new Slip { Option = 1, Code = "pressure-direction", Help = "Count the moles of gas on each side of the equation." }, new Slip { Option = 2, Code = "wrong-cause", Help = "Compare the profit in your table at different pressures." } }
            });
            Questions.Add(new Question
            {
                Concept = "Catalyst and yield", Marks = 2, Ask = "What does the iron catalyst do to the yield at equilibrium?",
                Options = new[] { "Nothing: equilibrium is only reached faster", "It increases the yield", "It decreases the yield" },
                Right = 0, Why = "A catalyst speeds up the forward and reverse reactions equally. K<sub>c</sub> and the equilibrium yield stay the same.",
                Slips = { new Slip { Option = 1, Code = "catalyst-shifts", Help = "Switch the catalyst on and off and watch the blue line." }, new Slip { Option = 2, Code = "catalyst-shifts", Help = "Switch the catalyst on and off and watch the blue line." } }
            });
            Questions.Add(new Question
            {
                Concept = "Percentage yield", Marks = 4, Unit = "t", Within = 0.02, Ask = "56 t of nitrogen passes through the converter with enough hydrogen, and 15% of it reacts. Calculate the mass of ammonia that forms, in tonnes.",
                Answer = () => 10.2,
                Slips =
                {
                    new Slip { Code = "forgot-percentage", Value = () => 68, Help = "That is the mass if all the nitrogen reacts. Only 15% reacts." },
                    new Slip { Code = "mole-ratio", Value = () => 5.1, Help = "One mole of N₂ gives two moles of NH₃." },
                    new Slip { Code = "mass-ratio", Value = () => 8.4, Help = "That is the mass of nitrogen that reacts. Now use the mole ratio and the molar masses." }
                },
                Working = () => new[] { "Nitrogen that reacts = 15% of 56 t = 8,4 t", "28 g of N₂ gives 2 × 17 = 34 g of NH₃", "m(NH₃) = 8,4 × 34 ÷ 28 = 10,2 t" }
            });
        }
    }
}
