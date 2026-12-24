using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Chromium and an unknown metal M. The concentration of M²⁺ is changed, and a graph of emf against concentration is given.</summary>
    public class EmfConcentration : ElectrochemGalvanic
    {
        const double Hours = 60;
        ElectrochemMetal m, cr;
        double ask, volume;                // mol·dm⁻³ to read off the graph; dm³ of chromium solution to prepare
        LabSlider strength;
        Question ions, bridge, read, potential;

        public override string Id => "exam-emf-concentration";
        public override string Title => "How concentration changes the emf";
        public override string Aim => "Use a graph of emf against concentration to identify a metal, and prepare a solution for the cell.";
        double E(double c) => m.Potential - cr.Potential + 0.0592 / 2 * Math.Log10(c);
        public override string[] Problem => new[]
        {
            "A group of learners builds this cell: Cr(s) | Cr³⁺(aq) || M²⁺(aq) | M(s). M is an unknown metal.",
            "They change the concentration of the M²⁺(aq) ions and measure the initial emf each time. The chromium half-cell always has 1 mol·dm⁻³ of Cr³⁺(aq) ions, and the laboratory is at 25 °C. Their results are in the graph on the Scene tab.",
            "The salt bridge contains potassium nitrate, KNO₃. A small motor can be connected, so that a current flows.",
            $"They prepare the chromium solution by dissolving chromium(III) sulphate, Cr₂(SO₄)₃, in water. They need {Num(volume * 1000)} cm³ of it."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 8", "NSC May/June 2024 P2, question 8", "NSC November 2022 P2, question 8.2", "NSC November 2021 P2, question 8" };
        public override string Model => "The voltmeter shows only the size of the emf. The change in the strips is drawn larger than it is. The strips are clean: in a real laboratory chromium has a thin oxide layer that changes the reading. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[]
        {
            "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "c = n / V", "c = m / MV", "n = m / M", "Cr³⁺ + 3e⁻ ⇌ Cr: −0,74 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Cd²⁺ + 2e⁻ ⇌ Cd: −0,40 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V", "Pb²⁺ + 2e⁻ ⇌ Pb: −0,13 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V",
            "M(Cr) = 52 g·mol⁻¹, M(S) = 32 g·mol⁻¹, M(O) = 16 g·mol⁻¹"
        };

        protected override void Build()
        {
            cr = ElectrochemMetal.Get("Cr"); var known = ElectrochemMetal.Get(new[] { "Cu", "Pb", "Ni" }[Random.Next(3)]);
            m = new ElectrochemMetal { Name = known.Name, Symbol = "M", Ion = "M²⁺", Charge = 2, Potential = known.Potential, MolarMass = known.MolarMass, Colour = "B3A79A", Solution = "D3E3F0", Dot = "6B7FB0" };
            ask = new[] { 0.2, 0.3, 0.4 }[Random.Next(3)]; volume = new[] { 0.2, 0.3, 0.4, 0.5 }[Random.Next(4)];
            left = Half(-1, "Cr", false); left.Sort = ElectrochemSort.Metal; left.Metal = cr;
            right = Half(1, "M", false); right.Sort = ElectrochemSort.Metal; right.Metal = m;
            Rest(); view.Options = new[] { "Whole cell", "Surface of Cr", "Surface of M" };
            strength = Slider("strength", "Initial concentration of M²⁺", 0.05, 1.2, 0.05, 1, "mol·dm⁻³", () => { Use(strength.Value); Freeze(() => 0, read.Closed ? "Read the voltmeter, and compare it with the graph." : "The meter stays hidden until you have read the graph. What happens to the emf when the concentration is lower?")(); });
            Ask();
            Timeline(Hours, 6, "h", 1);
            SeeMeter = () => read.Closed && potential.Closed;
            SeeBridge = () => bridge.Closed; SeeWire = () => ions.Closed; SeeLens = () => ions.Closed; SeeElectrons = h => ions.Closed;
            Prepare(Hours, 6);
            Message = "Press Play to connect the motor. The graph for this cell is lower down on this tab.";
        }

        /// <summary>Changes the concentration, but leaves the clock and the message alone.</summary>
        void Use(double c) { strength.Value = right.Start = Math.Round(c, 2); Prepare(Hours, 6); }

        protected override void Pose(double dt) => DrawCell(dt);

        public override Graph Graph()
        {
            var line = new Series { Line = true }; for (double c = 0.1; c < 1.2001; c += 0.02) line.Points.Add((c, E(c)));
            var dots = new Series(); foreach (double c in new[] { 0.1, 0.25, 0.5, 0.75, 1, 1.2 }) dots.Points.Add((c, E(c)));
            double low = Math.Floor((E(0.1) - 0.002) * 100) / 100;
            var g = new Graph { Title = "Emf against concentration of M²⁺", X = "[M²⁺] (mol·dm⁻³)", Y = "Emf (V)", MinX = 0, MaxX = 1.2, MinY = low, MaxY = low + 0.05, Series = { line, dots } };
            if (read.Closed && potential.Closed) { double c = Math.Min(1.2, right.Concentration(Extent(Now))); if (c >= 0.1 && Now == 0) g.Series.Add(new Series { Colour = "DC2626", Name = "Your cell", Points = { (c, E(c)) } }); }
            return g;
        }

        void Ask()
        {
            double molar = 392, need = volume * molar / 2;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define electrolyte", Marks = 2, Ask = "Define the term electrolyte.",
                Options = new[] { "A substance whose aqueous solution contains ions", "A substance that conducts electricity as a solid", "A solution through which electrons move", "A substance that is used to make an electrode" },
                Why = "An electrolyte dissolves in water to give a solution that conducts electricity through the movement of ions.",
                Slips = { new Slip { Option = 2, Code = "electrons-in-solution", Help = "Which particles carry the charge in a solution?" }, new Slip { Option = 1, Code = "solid-conductor", Help = "Solid potassium nitrate does not conduct, but it is an electrolyte." } }
            });
            Questions.Add(ions = new Question
            {
                Number = "1.2", Concept = "Which concentration increases", Marks = 2, Ask = "Which ion concentration increases while the cell works? Choose the answer with the right reason.",
                Options = new[] { "Cr³⁺: chromium is oxidised", "M²⁺: metal M is oxidised", "Cr³⁺: chromium ions are reduced", "Both: ions leave both strips" },
                Why = "In the cell notation the anode is on the left. Chromium is the reducing agent: Cr → Cr³⁺ + 3e⁻. At the cathode M²⁺ ions are used up.",
                Slips = { new Slip { Option = 1, Code = "anode-cathode-swapped", Help = "In cell notation, which half-cell is written on the left?" }, new Slip { Option = 2, Code = "reduction-makes-ions", Help = "If Cr³⁺ ions were reduced, would there be more of them or fewer?" }, new Slip { Option = 3, Code = "both-oxidised", Help = "If one substance is oxidised, what must happen to another one?" } },
                Show = Run(() => 0, () => Hours * 0.7, "Compare the two strips. One gets thinner and the other gets thicker. Where do the atoms go, or come from?", () => { Use(1); Look(0); }),
                Prove = Run(() => 0, () => Hours * 0.7, "Chromium atoms leave the strip as Cr³⁺ ions, so there are more and more of them in the solution.", () => { Use(1); Look(1); })
            });
            Questions.Add(bridge = new Question
            {
                Number = "1.3", Concept = "Ions in the salt bridge", Marks = 2, Ask = "To which half-cell do the K⁺ ions in the salt bridge move, and why?",
                Options = new[] { "To M: positive M²⁺ ions are used up there", "To Cr: positive Cr³⁺ ions are formed there", "To M: K⁺ ions are reduced at strip M", "To Cr: the chromium strip is the negative electrode" },
                Why = "M²⁺ ions leave the solution, so it becomes less positive. K⁺ ions move in and keep it neutral. NO₃⁻ ions move to the chromium half-cell.",
                Slips =
                {
                    new Slip { Option = 1, Code = "bridge-direction", Help = "That solution gets more positive ions. Does it need still more, or negative ones?" }, new Slip { Option = 2, Code = "spectator-ion", Help = "K⁺ is a much weaker oxidising agent than M²⁺. It does not react." },
                    new Slip { Option = 3, Code = "electrode-attracts-bridge", Help = "Think about the solutions: which one loses positive ions?" }
                },
                Show = Run(() => 0, () => Hours * 0.7, "Watch strip M grow. It takes positive ions out of its solution. What does that solution need?", () => { Use(1); Look(0); }),
                Prove = Run(() => 0, () => Hours * 0.7, "Purple K⁺ ions move to M. Orange NO₃⁻ ions move to Cr.", () => { Use(1); Look(0); })
            });
            Questions.Add(read = new Question
            {
                Number = "1.4", Concept = "Reading the graph", Marks = 2, Unit = "mol·dm⁻³", Within = 0, WithinAmount = 0.051, Ask = $"Use the graph. Which concentration of M²⁺ gives an emf of {Redox.Fixed(E(ask), 2)} V?",
                Answer = () => Math.Pow(10, (Math.Round(E(ask), 2) - E(1)) * 2 / 0.0592),
                Slips = { new Slip { Code = "standard-concentration", Value = () => 1, Help = "At 1 mol·dm⁻³ the emf is higher. Go across from the emf axis to the curve, and then down." } },
                Working = () => new[] { $"Go across from {Redox.Fixed(E(ask), 2)} V to the curve, and then down to the concentration axis.", $"[M²⁺] = {Num(read.Answer(), 2)} mol·dm⁻³ (a little more or less is accepted)" },
                Show = Freeze(() => 0, "Open the graph on the Scene tab. Find the emf on the vertical axis first.", () => Look(0)),
                Prove = Freeze(() => 0, "This is the lower concentration. When question 1.5 is closed too, the voltmeter shows its emf.", () => { Use(Math.Round(read.Answer() / 0.05) * 0.05); Look(0); })
            });
            Questions.Add(potential = new Question
            {
                Number = "1.5", Concept = "Reduction potential of M", Marks = 5, Unit = "V", Within = 0, WithinAmount = 0.0101, Ask = "Use the graph to calculate the standard reduction potential of the half-cell M²⁺ | M. Then find the name of M on the table.",
                Answer = () => m.Potential,
                Slips =
                {
                    new Slip { Code = "sign-lost", Value = () => m.Potential + 2 * 0.74, Help = "Chromium has a negative potential: −0,74 V. Put it in brackets when you substitute." }, new Slip { Code = "emf-as-potential", Value = () => E(1), Help = "The emf is the difference between two potentials. Use chromium's potential too." },
                    new Slip { Code = "m-as-anode", Value = () => -0.74 - E(1), Help = "Is M the cathode or the anode in this cell?" }
                },
                Working = () => new[] { $"Standard conditions: at [M²⁺] = 1 mol·dm⁻³ the emf is {Redox.Fixed(E(1), 2)} V.", "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", $"{Redox.Fixed(E(1), 2)} = E°<sub>M</sub> − (−0,74)", $"E°<sub>M</sub> = {Redox.Fixed(m.Potential, 2)} V, so M is {m.Name}." },
                Show = Freeze(() => 0, "The E° values on the table are for standard conditions. Which concentration must you use on the graph?", () => { Use(0.6); Look(0); }),
                Prove = Freeze(() => 0, $"At 1 mol·dm⁻³ the voltmeter shows {Redox.Fixed(E(1), 2)} V. The red dot is this cell on the graph.", () => { Use(1); Look(0); })
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Mass of salt for the solution", Marks = 4, Unit = "g", Within = 0.006, Ask = $"Calculate the mass of Cr₂(SO₄)₃ needed to prepare {Num(volume * 1000)} cm³ of the chromium solution, so that the cell works under standard conditions.",
                Answer = () => need,
                Slips =
                {
                    new Slip { Code = "ion-ratio", Value = () => volume * molar, Help = "How many Cr³⁺ ions form when one unit of Cr₂(SO₄)₃ dissolves?" }, new Slip { Code = "ratio-upside-down", Value = () => 2 * volume * molar, Help = "The ratio is the other way round: 1 mol of the salt gives 2 mol of Cr³⁺." },
                    new Slip { Code = "cm3-not-dm3", Value = () => need * 1000, Help = "Change cm³ to dm³ first." }
                },
                Working = () => new[] { $"n(Cr³⁺) = cV = (1)({Num(volume)}) = {Num(volume)} mol", $"n(Cr₂(SO₄)₃) = ½ n(Cr³⁺) = {Num(volume / 2)} mol", $"m = nM = ({Num(volume / 2)})(392) = {Num(need)} g" },
                Show = Freeze(() => 0, "Which concentration must the Cr³⁺ ions have at the start? The salt has two chromium ions in its formula.", () => { Use(1); Look(1); })
            });
        }
    }
}
