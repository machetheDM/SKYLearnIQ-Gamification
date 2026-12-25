using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A zinc–copper cell that lights a lamp, in fast motion, until it is flat. The emf follows the Nernst equation at
    /// 25 °C. The current also depends on how fast copper(II) ions reach the strip, so it fades when few of them are left.
    /// A power supply can push the reaction back.
    /// </summary>
    public class CellGoesFlat : Experiment
    {
        const double Volume = 0.315, Lamp = 20, Inside = 2, Few = 0.5;      // dm³ in each beaker; Ω; Ω of the solutions; mol·dm⁻³ at which the inside resistance has doubled
        const double Day = 86400, Standard = 1.10, ChargeCurrent = 0.12;    // s; V; A
        static readonly double[] Strengths = { 0.5, 1, 2 };
        static readonly ElectrochemMetal Zinc = ElectrochemMetal.Get("Zn"), Copper = ElectrochemMetal.Get("Cu");

        class Side { public Prop Jar, Strip; public Sign Label, Pole; public ElectrochemLens Lens; public double X; }
        Side zinc, copper; Prop lamp, supply, meter, tube; Lead red, black, inA, inB; (Shape wire, List<V3> path) backA, backB; Sign display, salt, ions, electrons, plus, minus, amps;
        LabChoice cu, zn, size, view;
        double moved, days, phase, shown, sampled; bool running, charging, flat, half;
        readonly List<(double t, double v, double cu, double zn)> history = new List<(double, double, double, double)>();

        public override string Id => "cell-goes-flat";
        public override string Title => "Watch a cell go flat";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find out what changes inside a galvanic cell while it works, and why it goes flat.";
        public override string[] Method => new[]
        {
            "Before you switch on, change the concentrations and the size of the strips. Which of them change the emf?",
            "Switch the lamp on. One second is one day. Watch the voltmeter, the blue colour and the masses of the strips.",
            "Look at the surface of each strip. What do the atoms, the ions and the electrons do?",
            "Wait until the lamp is off. Then look at the graph, and recharge the cell."
        };
        public override string[] Safety => new[] { "Copper(II) sulphate is harmful and hurts eyes. Wear goggles, and don't pour it down the drain.", "Never recharge an ordinary battery. It can get hot, leak or burst. Recharge only cells that are made for it." };
        public override string Model => "One second is one day. The lamp is a very small one: a real beaker cell gives too little current for a torch bulb. While the lamp shines, the voltmeter reads slightly less than the emf. The last few copper(II) ions would take very long to react, so that part is skipped. The strips change more in the picture than in reality; the masses are correct.";
        public override string[] DataSheet => new[] { "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "M(Zn) = 65 g·mol⁻¹", "M(Cu) = 63,5 g·mol⁻¹" };

        // ---- the chemistry
        double Area => size.Index == 0 ? 1 : 2;
        double StripMass => size.Index == 0 ? 50 : 100;
        /// <summary>mol·dm⁻³ now. At equilibrium a very small number of Cu²⁺ ions is left.</summary>
        public double CuIons => flat ? ZnIons * Math.Pow(10, -2 * Standard / 0.0592) : Strengths[cu.Index] - moved / Volume;
        public double ZnIons => Strengths[zn.Index] + moved / Volume;
        public double ZnMass => StripMass - 65 * moved;
        public double CuMass => StripMass + 63.5 * moved;
        public double Emf => Math.Max(0, Standard - 0.0592 / 2 * Math.Log10(ZnIons / CuIons));
        double InsideNow => Inside / Area * (1 + Few / Math.Max(1e-12, CuIons));
        double Current => running ? Emf / (Lamp + InsideNow) : 0;
        /// <summary>What the voltmeter shows.</summary>
        public double Vcell => flat ? 0 : running ? Current * Lamp : charging ? Emf + ChargeCurrent * Inside / Area : Emf;

        protected override void Build()
        {
            zinc = Make(-1, Zinc); copper = Make(1, Copper);
            tube = Scene.Add("SaltBridge"); Scene.Add("MeterStool", 0, 0, 1.05); meter = Scene.Add("Meter", 0, 1.5, 1.05); display = Scene.Display(meter, "Display", 0.18);
            Scene.Signs.Add(new Sign { Id = "volt", Text = "V", Floats = true, Size = 0.16, Parent = meter, At = new V3(0.42, 0.72, -0.2) });
            lamp = Scene.Add("Lamp", 0, 0, -1.3); lamp.Scale = 1.1; lamp.Turn = new V3(0, 180, 0); lamp.Tap = "run";
            supply = Scene.Add("PowerSupply", 0, 0, -1.2); supply.Scale = 0.62; supply.Tap = "recharge"; amps = Scene.Display(supply, "Display", 0.22, "7CF29A");
            plus = new Sign { Id = "p1", Text = "+", Parent = supply, At = new V3(-0.6, 0.55, -0.64), Size = 0.2, Colour = "B91C1C" }; minus = new Sign { Id = "p2", Text = "−", Parent = supply, At = new V3(-0.2, 0.55, -0.64), Size = 0.2, Colour = "111827" }; Scene.Signs.Add(plus); Scene.Signs.Add(minus);
            red = new Lead(Scene, Redox.Red, 0.3); black = new Lead(Scene, Redox.Black, 0.3); inA = new Lead(Scene, "64748B", 0.12); inB = new Lead(Scene, "64748B", 0.12); backA = Over("Minus", zinc); backB = Over("Plus", copper);
            salt = Scene.Label("salt bridge (KNO₃)", 0, 1.17, -0.1, 0.14); ions = Scene.Label("", 0, 0.92, -0.1, 0.155, "334155"); electrons = Scene.Label("", 0, 0.03, -1.74, 0.155, "8A5A00");

            cu = Choice("copper", "Cu²⁺ at the start (mol·dm⁻³)", new[] { "0,5", "1", "2" }, Compare); cu.Index = 1;
            zn = Choice("zinc", "Zn²⁺ at the start (mol·dm⁻³)", new[] { "0,5", "1", "2" }, Compare); zn.Index = 1;
            size = Choice("size", "Metal strips", new[] { "Small", "Large" }, Compare);
            cu.Enabled = zn.Enabled = size.Enabled = () => moved == 0 && !running && !charging;
            var run = Button("run", "Switch the lamp on", () =>
            {
                running = !running;
                Message = running ? "Electrons flow from the zinc through the lamp to the copper. Watch what changes." : $"The lamp is off, and no current flows. The voltmeter now reads the emf: {Redox.Fixed(Emf, 3)} V.";
            }, true);
            run.Text = () => running ? "Switch the lamp off" : "Switch the lamp on"; run.Enabled = () => !flat && !charging;
            var recharge = Button("recharge", "Recharge the cell", () =>
            {
                charging = !charging; if (charging) flat = false;
                Message = charging ? "The power supply pushes electrons back to the zinc strip. Electrical energy becomes chemical energy: the cell is now electrolytic." : "The power supply is off.";
            }, true);
            recharge.Text = () => charging ? "Stop recharging" : "Recharge the cell"; recharge.Visible = () => charging || !running && moved > 0; recharge.Enabled = () => charging || moved > 0.02;
            var fresh = Button("fresh", "Fresh strips and solutions", () => { Fresh(); Message = "Two clean strips and fresh solutions."; }); fresh.Enabled = () => moved > 0 && !running && !charging;
            view = Choice("view", "Look at", new[] { "Whole cell", "Zinc surface", "Copper surface" }, See);
            Read("Voltmeter", () => Redox.Fixed(shown, 3) + " V"); Read("Time", () => Num(Math.Round(days)) + (Math.Round(days) == 1 ? " day" : " days"));
            Fresh(); shown = Vcell; See(); Message = "The voltmeter reads the emf, because the lamp is still off. Change a concentration, or switch the lamp on.";
            Ask();
        }

        Side Make(double x, ElectrochemMetal m)
        {
            var s = new Side { X = x, Jar = Scene.Add("CellBeaker", x) }; s.Jar.Liquid.Volume = 315;
            s.Strip = Scene.Add("MetalStrip", x * 1.12, 0.13, 0, x < 0 ? 0 : 180); s.Strip["Dipped"].Colour = s.Strip["Top"].Colour = m.Colour; s.Strip["Coat"].Colour = Mix(m.Colour, "5B4A40", x < 0 ? 0.1 : 0.22); s.Strip.Tap = "view";
            s.Label = Scene.Label("", x * 1.52, -0.14, -0.7, 0.16); s.Pole = Scene.Label("", x * 1.66, 1.27, 0, 0.16);
            s.Lens = new ElectrochemLens(Scene, new V3(x * 1.82, 2.4, -0.1), new V3(x * 1.12, 0.42, -0.05), x, 0.95, "view") { Metal = m.Colour, Electrons = true };
            return s;
        }

        /// <summary>A lead from a strip, over the power supply, to a terminal at its front.</summary>
        (Shape, List<V3>) Over(string terminal, Side s)
        {
            V3 from = s.Strip.Anchor("Clip"), to = supply.Anchor(terminal);
            var p = new[] { from, V3.Lerp(from, new V3(to.X, 1.0, -0.9), 0.5) + V3.Up * 0.1, new V3(to.X, 1.0, -0.95), new V3(to.X, 0.85, -1.72), new V3(to.X, 0.5, to.Z - 0.22), to };
            var path = new List<V3>();
            for (int i = 0; i < p.Length - 1; i++) for (int k = 0; k < 6; k++)
                {
                    V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)]; double t = k / 6.0;
                    path.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * 0.5);
                }
            path.Add(to);
            return (Scene.Shape("64748B").Tube(path, 0.024, 7), path);
        }

        void See()
        {
            if (view.Index == 0) { Scene.Look(0, 1.5, 0, 7.9, 3, 7); return; }
            (view.Index == 1 ? zinc : copper).Lens.Look();
            Message = view.Index == 1 ? (charging ? "Zn²⁺ ions take electrons and join the zinc strip: reduction." : "Zinc atoms leave two electrons behind and go into the solution as Zn²⁺: oxidation.") : charging ? "Copper atoms lose two electrons and go back into the solution as Cu²⁺: oxidation." : "Cu²⁺ ions take two electrons and become copper atoms on the strip: reduction.";
        }

        void Fresh() { moved = days = 0; running = charging = flat = half = false; history.Clear(); sampled = -1; }

        void Compare()
        {
            Fresh(); string now = $"emf {Redox.Fixed(Emf, 3)} V. ";
            Message = now + (size.Index != lastSize ? "The size of the strips does not change the emf. Larger strips only last longer and let a larger current flow." : cu.Index != lastCu ? "Cu²⁺ is a reactant. More of it gives a higher emf, and less of it a lower emf."
                : "Zn²⁺ is a product. More of it gives a lower emf, and less of it a higher emf.");
            lastSize = size.Index; lastCu = cu.Index;
        }
        int lastSize, lastCu = 1;

        protected override void Tick(double dt)
        {
            if (running) Discharge(dt); else if (charging) Charge(dt);
            if ((running || charging) && days - sampled > 0.2)
            {
                sampled = days; history.Add((days, Vcell, CuIons, ZnIons));
                if (history.Count > 240) for (int i = history.Count - 2; i > 0; i -= 2) history.RemoveAt(i);
            }
            shown = dt == 0 ? Vcell : Ease(shown, Vcell, 9, dt); if (Math.Abs(shown - Vcell) < 0.0006) shown = Vcell;
            Draw(dt);
        }

        void Discharge(double dt)
        {
            const int parts = 12;
            for (int i = 0; i < parts; i++) moved += Math.Min(0.3 * CuIons * Volume, Current * Day * dt / parts / (2 * Redox.Faraday));
            days += dt;
            if (!half && CuIons < Strengths[cu.Index] / 2) { half = true; Message = "Half of the Cu²⁺ ions are used, and new Zn²⁺ ions have taken their place. The blue colour fades and the voltmeter reading falls."; }
            if (Vcell > 0.012) return;
            // The rest of the ions react without a change that anyone could see.
            moved = Strengths[cu.Index] * Volume; flat = true; running = false; history.Add((days, 0, CuIons, ZnIons));
            Message = "The cell is flat: Vcell = 0. The cell reaction has reached equilibrium, so no net change takes place. Read the graph, or recharge the cell.";
        }

        void Charge(double dt)
        {
            double back = ChargeCurrent * Day * dt / (2 * Redox.Faraday); days += dt; moved = Math.Max(0, moved - back);
            if (moved > 0) return;
            charging = false; half = false; Message = "The cell is charged again: the ions and the strips are back where they started. Every change was reversed.";
        }

        void Draw(double dt)
        {
            bool whole = view.Index == 0, supplyIn = charging, live = running || charging; double pace = running ? Math.Min(1, Current / 0.05) : charging ? 1 : 0;
            phase += dt * 1.6 * pace; Scene.Dots.Clear();
            display.Text = Redox.Fixed(shown, 3); amps.Text = "ON";
            lamp.Visible = !supplyIn; supply.Visible = amps.Visible = plus.Visible = minus.Visible = supplyIn;
            double bright = Math.Min(1, Math.Pow(Current / 0.05, 2)); lamp["Filament"].Colour = Mix("4A4038", bright < 0.4 ? "FF9A3C" : "FFF1B8", Math.Min(1, bright * 2.5)); lamp["Filament"].Glow = bright;
            V3 l = zinc.Strip.Anchor("Clip"), r = copper.Strip.Anchor("Clip");
            red.Join(meter.Anchor("Plus"), r); black.Join(meter.Anchor("Minus"), l);
            inA.Join(l, lamp.Anchor("B")); inB.Join(lamp.Anchor("A"), r); inA.Visible = inB.Visible = !supplyIn; backA.wire.Visible = backB.wire.Visible = supplyIn;
            if (running) { inA.Carry(Scene.Dots, phase, true, 8); inB.Carry(Scene.Dots, phase, true, 8); }
            // The supply takes electrons from the copper strip and pushes them to the zinc strip.
            if (charging) { Redox.Along(Scene.Dots, backB.path, phase, 10, Redox.Electron, 0.042, true); Redox.Along(Scene.Dots, backA.path, -phase, 10, Redox.Electron, 0.042, true); }
            electrons.Text = live ? charging ? "← electrons" : "electrons →" : "";
            if (live)
            {
                var path = Enumerable.Range(0, 15).Select(i => { double t = i / 14.0 * 2 - 1; return Math.Abs(t) > 0.62 ? new V3(Math.Sign(t) * 0.74, 0.2 + (1 - Math.Abs(t)) / 0.38 * 0.98, -0.06) : new V3(t / 0.62 * 0.6, 1.4, -0.06); }).ToList();
                double way = charging ? -0.5 : 0.5;
                Redox.Along(Scene.Dots, path.Select(p => p + new V3(0, 0.022, 0)).ToList(), way * phase, 7, "9333EA", 0.042); Redox.Along(Scene.Dots, path.Select(p => p - new V3(0, 0.022, 0)).ToList(), 0.5 - way * phase, 7, "EA580C", 0.042);
            }
            ions.Text = !live ? "" : charging ? "← K⁺    NO₃⁻ →" : "← NO₃⁻    K⁺ →";
            foreach (var s in new[] { zinc, copper })
            {
                bool isZinc = s == zinc; double c = isZinc ? ZnIons : CuIons, gone = moved / 0.63;       // 0,63 mol is the most that can react
                s.Label.Text = $"[{(isZinc ? "Zn²⁺" : "Cu²⁺")}] {(c < 0.005 && moved > 0 ? "almost 0" : Redox.Fixed(c, 2))}\nstrip {Redox.Fixed(isZinc ? ZnMass : CuMass, 1)} g";
                bool anode = isZinc != charging; s.Pole.Text = live ? $"{(isZinc ? "−" : "+")} {(anode ? "anode" : "cathode")}" : "";
                double wide = size.Index == 0 ? 1 : 1.5, kept = isZinc ? 1 - 0.75 * Math.Sqrt(gone) * (size.Index == 0 ? 1 : 0.75) : 1, grown = isZinc ? 0 : Math.Sqrt(gone) / Math.Sqrt(Area);
                s.Strip["Top"].Scale = new V3(wide, 1, 1); s.Strip["Dipped"].Scale = new V3(wide * (0.25 + 0.75 * kept), 1, kept);
                s.Strip["Coat"].Visible = grown > 0.01; s.Strip["Coat"].Scale = new V3(wide * (0.95 + 0.4 * grown), 1, 0.8 + 0.75 * grown);
                s.Jar.Liquid.Colour = isZinc ? "DCECF4" : Mix("DCECF4", "1565C8", Math.Pow(Math.Min(1, c), 0.7)); s.Jar.Liquid.Alpha = isZinc ? 0.3 : 0.3 + 0.36 * Math.Min(1, c) + 0.12 * Math.Max(0, c - 1);
                var lens = s.Lens; lens.Moving = live; lens.Waiting.Clear(); lens.Waiting.Add(((isZinc ? Zinc : Copper).Dot, 0.075, (int)Math.Round(Math.Min(12, 4 * c))));
                lens.Changes = new[] { isZinc ? charging ? zincJoins : zincLeaves : charging ? copperLeaves : copperJoins };
                lens.Hidden = !live; lens.Title = whole ? "" : isZinc ? "The zinc strip, magnified" : "The copper strip, magnified"; lens.Draw(dt, pace);
                s.Label.Visible = s.Pole.Visible = whole;
            }
            salt.Visible = ions.Visible = electrons.Visible = whole;
        }
        static readonly ElectrochemChange zincLeaves = ElectrochemChange.Leave(Zinc), zincJoins = ElectrochemChange.Join(Zinc), copperLeaves = ElectrochemChange.Leave(Copper), copperJoins = ElectrochemChange.Join(Copper);

        public override Graph Graph()
        {
            if (history.Count < 4) return null;
            return new Graph
            {
                Title = "Inside the cell", X = "Time (days)", Y = "Vcell (V); ions (mol·dm⁻³)", MinX = 0, MinY = 0,
                Series =
                {
                    new Series { Name = "Vcell", Colour = "DC2626", Line = true, Points = history.Select(h => (h.t, h.v)).ToList() }, new Series { Name = "Cu²⁺", Colour = "2563EB", Line = true, Points = history.Select(h => (h.t, h.cu)).ToList() },
                    new Series { Name = "Zn²⁺", Colour = "64748B", Line = true, Points = history.Select(h => (h.t, h.zn)).ToList() }
                }
            };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Ions in a working cell", Marks = 2, Ask = "This cell is delivering a current: Fe(s) | Fe<sup>2+</sup>(aq) || Ag<sup>+</sup>(aq) | Ag(s). What happens to the concentrations of the ions?",
                Options = new[] { "[Fe<sup>2+</sup>] increases and [Ag<sup>+</sup>] decreases", "[Fe<sup>2+</sup>] decreases and [Ag<sup>+</sup>] increases", "Both increase", "Both stay the same, because of the salt bridge" }, Right = 0,
                Why = "Fe → Fe²⁺ + 2e⁻ at the anode makes the product ions. Ag⁺ + e⁻ → Ag at the cathode uses the reactant ions.",
                Slips =
                {
                    new Slip { Option = 1, Code = "ions-reversed", Help = "Write the half-reaction at the iron anode. Does it make ions or use them?" }, new Slip { Option = 2, Code = "both-dissolve", Help = "One of the two strips becomes heavier. Where do its new atoms come from?" },
                    new Slip { Option = 3, Code = "bridge-replaces-ions", Help = "K⁺ and NO₃⁻ ions move through the bridge. They keep the solutions neutral, but they are other ions." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Why a cell goes flat", Marks = 2, Ask = "Why does V<sub>cell</sub> of a flat cell read 0 V?",
                Options = new[] { "The cell reaction has reached equilibrium", "All the electrons in the cell are used up", "The zinc strip is completely used up", "The salt bridge has run out of ions" }, Right = 0,
                Why = "While the cell works, reactant ions are used and product ions build up, so V<sub>cell</sub> decreases. At equilibrium there is no net reaction, and V<sub>cell</sub> = 0.",
                Slips =
                {
                    new Slip { Option = 1, Code = "charge-used-up", Help = "Electrons go round the circuit. They are not used up." }, new Slip { Option = 2, Code = "strip-used-up", Help = "Look at the mass of the zinc strip when the cell is flat." }, new Slip { Option = 3, Code = "bridge-empty", Help = "Look at the graph. Which ions have almost gone?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Raising the emf", Marks = 2, Ask = "A Zn–Cu cell has 1 mol·dm⁻³ solutions. Which change gives a higher initial emf?",
                Options = new[] { "Use 2 mol·dm⁻³ Cu<sup>2+</sup>", "Use 2 mol·dm⁻³ Zn<sup>2+</sup>", "Use a larger zinc strip", "Use larger beakers with more of the same solutions" }, Right = 0,
                Why = "Cu²⁺ is a reactant. A higher concentration favours the forward reaction, so the emf is higher. The size of a strip or a beaker has no effect on the emf.",
                Slips =
                {
                    new Slip { Option = 1, Code = "product-raises-emf", Help = "Is Zn²⁺ a reactant or a product of the cell reaction?" }, new Slip { Option = 2, Code = "electrode-size", Help = "Take fresh strips and solutions. Change the size and read the voltmeter." },
                    new Slip { Option = 3, Code = "volume-changes-emf", Help = "The cell will last longer. But is the concentration different?" }
                }
            });
            double n = new[] { 0.1, 0.2, 0.3 }[Random.Next(3)], gain = 63.5 * n;
            Questions.Add(new Question
            {
                Concept = "Mass of the electrodes", Marks = 4, Unit = "g", Within = 0.01, Ask = $"In a Zn–Cu cell the mass of the copper strip increases by {Num(gain)} g. Calculate the decrease in the mass of the zinc strip.",
                Answer = () => 65 * n,
                Slips =
                {
                    new Slip { Code = "same-mass", Value = () => gain, Help = "One Zn atom leaves for every Cu atom that arrives, but the atoms don't have the same mass." }, new Slip { Code = "molar-masses-swapped", Value = () => gain / 65 * 63.5, Help = "Use M(Cu) for the copper and M(Zn) for the zinc." },
                    new Slip { Code = "two-electrons-in-ratio", Value = () => 130 * n, Help = "Both half-reactions have 2 electrons. So what is the ratio of Zn to Cu?" }
                },
                Working = () => new[] { $"n(Cu) = m ÷ M = {Num(gain)} ÷ 63,5 = {Num(n)} mol", $"Zn + Cu²⁺ → Zn²⁺ + Cu, so n(Zn) = {Num(n)} mol", $"m(Zn) = nM = {Num(n)} × 65 = {Num(65 * n)} g" }
            });
            Questions.Add(new Question
            {
                Concept = "Recharging", Marks = 2, Ask = "The Zn–Cu cell is being recharged. Which half-reaction takes place at the zinc strip?",
                Options = new[] { "Zn<sup>2+</sup> + 2e<sup>−</sup> → Zn", "Zn → Zn<sup>2+</sup> + 2e<sup>−</sup>", "Cu<sup>2+</sup> + 2e<sup>−</sup> → Cu", "Cu → Cu<sup>2+</sup> + 2e<sup>−</sup>" }, Right = 0,
                Why = "Recharging reverses the cell reaction. The supply pushes electrons to the zinc strip, and Zn²⁺ ions are reduced there. Electrical energy is changed to chemical energy, as in every electrolytic cell.",
                Slips =
                {
                    new Slip { Option = 1, Code = "recharge-not-reversed", Help = "This happens while the cell works. What does recharging do to the reaction?" }, new Slip { Option = 2, Code = "wrong-electrode", Help = "This half-reaction belongs to the other strip, and to a working cell." },
                    new Slip { Option = 3, Code = "wrong-electrode", Help = "This does happen while recharging, but at which strip?" }
                }
            });
        }
    }
}
