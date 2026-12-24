using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    enum ElectrochemSort { Metal, Chlorine, Hydrogen, IronIons }

    /// <summary>One half-cell. x is the amount, in mol, of electrons that have flowed.</summary>
    class ElectrochemHalf
    {
        public const double Volume = 0.315;             // dm³ in each beaker
        public ElectrochemSort Sort; public ElectrochemMetal Metal;
        public double Start = 1;                        // mol·dm⁻³ of the ions at the beginning
        public bool Anode;
        public Prop Jar, Electrode;
        public Sign Letter, Solution, Pole;
        public ElectrochemLens Lens;
        public Emitter Bubbles;

        public double Standard => Sort == ElectrochemSort.Metal ? Metal.Potential : Sort == ElectrochemSort.Chlorine ? 1.36 : Sort == ElectrochemSort.Hydrogen ? 0 : 0.77;
        int Charge => Sort == ElectrochemSort.Metal ? Metal.Charge : 1;
        /// <summary>mol·dm⁻³ of the metal's ions, H⁺ or Cl⁻, or of Fe³⁺ in the iron half-cell.</summary>
        public double Concentration(double x)
        {
            bool grows = Sort == ElectrochemSort.Chlorine ? !Anode : Anode;     // Cl⁻ is the product when chlorine is reduced
            return Math.Max(1e-20, Start + (grows ? 1 : -1) * x / (Charge * Volume));
        }
        public double Potential(double x)
        {
            double c = Concentration(x);
            return Standard + 0.0592 * (Sort == ElectrochemSort.Metal ? Math.Log10(c) / Metal.Charge : Sort == ElectrochemSort.Hydrogen ? Math.Log10(c) : Sort == ElectrochemSort.Chlorine ? -Math.Log10(c) : Math.Log10(c / (Start + (Anode ? -1 : 1) * x / Volume)));
        }
        /// <summary>The most electrons that can flow before the ions of a cathode run out.</summary>
        public double Limit => Anode || Sort == ElectrochemSort.Chlorine ? 1e9 : Start * Volume * Charge;
        public string Ion => Sort == ElectrochemSort.Metal ? Metal.Ion : Sort == ElectrochemSort.Chlorine ? "Cl⁻" : Sort == ElectrochemSort.Hydrogen ? "H⁺" : "Fe³⁺, Fe²⁺";
        public bool Gas => Sort == ElectrochemSort.Chlorine || Sort == ElectrochemSort.Hydrogen;
    }

    /// <summary>
    /// Two half-cells in beakers with a voltmeter, a salt bridge, a small motor, and a magnified view of each electrode.
    /// The left half-cell is electrode P and the right one is Q. The time is in hours while the motor is connected.
    /// </summary>
    public abstract class ElectrochemGalvanic : ExamProblem
    {
        internal ElectrochemHalf left, right;
        protected LabChoice view;
        /// <summary>Labels that only belong in the view of the whole cell.</summary>
        protected readonly List<Sign> OnlyWhole = new List<Sign>();
        Prop tube, meter, fan;
        Lead red, black, motorIn, motorOut;
        Sign display, salt, ions, electrons;
        double shown, phase, spin;
        double[] extent = { 0, 0 };
        double hours = 1;

        /// <summary>False while a question asks about these. They are read again in every frame.</summary>
        protected Func<bool> SeeMeter = () => true, SeeWire = () => true, SeeBridge = () => true, SeeLens = () => true;
        internal Func<ElectrochemHalf, bool> SeeElectrons = _ => true;

        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";

        internal ElectrochemHalf Anode => left.Anode ? left : right;
        internal ElectrochemHalf Cathode => left.Anode ? right : left;
        /// <summary>mol of electrons that have flowed by a time.</summary>
        protected double Extent(double t) { double k = Math.Min(1, Math.Max(0, t / hours)) * (extent.Length - 1); int i = Math.Min(extent.Length - 2, (int)k); return extent[i] + (extent[i + 1] - extent[i]) * (k - i); }
        protected double Emf(double x) => Math.Max(0, Cathode.Potential(x) - Anode.Potential(x));
        protected double StandardEmf => Math.Round(Math.Abs(left.Standard - right.Standard), 2);

        internal ElectrochemHalf Half(double side, string letter, bool gas)
        {
            var h = new ElectrochemHalf();
            h.Jar = Scene.Add("CellBeaker", side); h.Jar.Liquid.Volume = 315;
            h.Electrode = gas ? Scene.Add("ElectrochemGasElectrode", side * 1.12, 0.06, 0) : Scene.Add("MetalStrip", side * 1.12, 0.13, 0, side < 0 ? 0 : 180);
            h.Solution = Scene.Label("", side * 1.1, 0.1, -0.62, 0.14);
            h.Letter = Scene.Label(letter, side * (gas ? 1.27 : 1.42), gas ? 1.97 : 1.5, 0, 0.19, "1D4ED8");
            h.Pole = Scene.Label("", side * 1.62, 1.26, 0, 0.13);
            h.Lens = new ElectrochemLens(Scene, new V3(side * 1.82, 2.5, -0.1), new V3(side * 1.12, gas ? 0.36 : 0.42, -0.05), side, 0.95, "view");
            h.Bubbles = Scene.Emit(new Emitter { Size = 0.016, Life = 1.2, Spread = 0.09, Speed = new V3(0, 0.34, 0), Ceiling = 0.63, Alpha = 0.8 });
            return h;
        }

        /// <summary>Puts out the meter, the bridge and the motor. Call it after both half-cells are made.</summary>
        protected void Rest()
        {
            tube = Scene.Add("SaltBridge");
            Scene.Add("MeterStool", 0, 0, 1.05); meter = Scene.Add("Meter", 0, 1.5, 1.05);
            display = Scene.Display(meter, "Display", 0.21);
            Scene.Signs.Add(new Sign { Id = "volt", Text = "V", Floats = true, Size = 0.15, Parent = meter, At = new V3(0.42, 0.72, -0.2) });
            fan = Scene.Add("CellFan", 0, 0, -1.25);
            red = new Lead(Scene, "475569", 0.3); black = new Lead(Scene, "475569", 0.3); motorIn = new Lead(Scene, "64748B", 0.1); motorOut = new Lead(Scene, "64748B", 0.1);
            salt = Scene.Label("salt bridge (KNO₃)", 0, 1.17, -0.1, 0.12); ions = Scene.Label("", 0, 0.94, -0.1, 0.13, "334155");
            electrons = Scene.Label("", 0, -0.14, -1.6, 0.14, "8A5A00");
            view = Choice("view", "Look at", new[] { "Whole cell", "Surface of P", "Surface of Q" }, See);
            Look(0);
        }

        /// <summary>0 is the whole cell, 1 the surface of P and 2 the surface of Q.</summary>
        protected void Look(int i) { view.Index = i; See(); }
        void See()
        {
            if (view.Index == 0) Scene.Look(0, 1.52, 0, 7.9, 3, 7);
            else (view.Index == 1 ? left : right).Lens.Look();
        }

        /// <summary>Call this when the half-cells have changed. It works out how far the reaction goes in this number of hours.</summary>
        protected void Prepare(double hours, double resistance)
        {
            this.hours = hours;
            left.Anode = left.Standard < right.Standard; right.Anode = !left.Anode;
            // The reaction stops where the emf is zero, a hair before the ions run out.
            double most = Math.Min(Cathode.Limit, 0.9), low = 0, high = most;
            if (Emf(most * (1 - 1e-15)) > 1e-3) low = most; else for (int i = 0; i < 80; i++) { double mid = (low + high) / 2; if (Emf(mid) > 1e-6) low = mid; else high = mid; }
            var x = new List<double> { 0 };
            for (int i = 0; i < 400; i++) { double now = x[i]; for (int k = 0; k < 10; k++) now = Math.Min(low, now + Emf(now) / resistance * hours / 4000 * 3600 / Redox.Faraday); x.Add(now); }
            extent = x.ToArray();
            foreach (var h in new[] { left, right }) Dress(h);
        }

        void Dress(ElectrochemHalf h)
        {
            bool metal = h.Sort == ElectrochemSort.Metal; string platinum = "C3C7CB";
            if (!h.Gas) { h.Electrode["Dipped"].Colour = h.Electrode["Top"].Colour = metal ? h.Metal.Colour : platinum; }
            h.Lens.Metal = metal ? h.Metal.Colour : platinum;
            h.Lens.Title = (h.Letter.Text) + ", magnified";
            h.Lens.Changes = new[]
            {
                metal ? h.Anode ? ElectrochemChange.Leave(h.Metal) : ElectrochemChange.Join(h.Metal)
                : h.Sort == ElectrochemSort.Chlorine ? ElectrochemChange.GasToIons("Cl₂", "Cl⁻", ElectrochemChange.Chlorine) : h.Sort == ElectrochemSort.Hydrogen ? ElectrochemChange.HydrogenToIons() : ElectrochemChange.IronIons()
            };
            h.Solution.Text = h.Ion + "(aq)";
        }

        /// <summary>Call this from Pose.</summary>
        protected void DrawCell(double dt)
        {
            double x = Extent(Now); bool live = Playing && Emf(x) > 0.02;
            shown = Ease(shown, Emf(x), dt == 0 ? 1e9 : 6, dt == 0 ? 1 : dt); if (Math.Abs(shown - Emf(x)) < 0.004) shown = Emf(x);
            display.Text = SeeMeter() ? Redox.Fixed(shown, 2) : "?";
            // Both leads are grey, and the meter shows only the size of the emf: the colours would tell which electrode is positive.
            V3 a = left.Electrode.Anchor("Clip"), b = right.Electrode.Anchor("Clip");
            red.Join(meter.Anchor("Plus"), a); black.Join(meter.Anchor("Minus"), b);
            motorIn.Join(a, fan.Anchor("A")); motorOut.Join(fan.Anchor("B"), b);
            spin = (spin + (live ? 420 * dt * Math.Min(1, Emf(x)) : 0)) % 360; fan["Fan"].Turn = new V3(0, 0, spin);

            Scene.Dots.Clear();
            if (live) phase += dt * 1.6;
            bool wire = SeeWire() && live, bridge = SeeBridge() && live; double toRight = left.Anode ? 1 : -1;
            if (wire) { motorIn.Carry(Scene.Dots, phase, left.Anode, 8); motorOut.Carry(Scene.Dots, phase, left.Anode, 8); }
            electrons.Text = SeeWire() && Now > 0 && view.Index == 0 ? left.Anode ? "electrons →" : "← electrons" : "";
            if (bridge)
            {
                var path = Enumerable.Range(0, 15).Select(i => { double t = i / 14.0 * 2 - 1; return Math.Abs(t) > 0.62 ? new V3(Math.Sign(t) * 0.74, 0.2 + (1 - Math.Abs(t)) / 0.38 * 0.98, -0.06) : new V3(t / 0.62 * 0.6, 1.4, -0.06); }).ToList();
                Redox.Along(Scene.Dots, path.Select(p => p + new V3(0, 0.022, 0)).ToList(), toRight * phase * 0.5, 7, "9333EA", 0.042);
                Redox.Along(Scene.Dots, path.Select(p => p - new V3(0, 0.022, 0)).ToList(), -toRight * phase * 0.5 + 0.5, 7, "EA580C", 0.042);
            }
            ions.Text = SeeBridge() && Now > 0 && view.Index == 0 ? left.Anode ? "← NO₃⁻    K⁺ →" : "← K⁺    NO₃⁻ →" : "";
            salt.Visible = view.Index == 0; foreach (var o in OnlyWhole) o.Visible = view.Index == 0;
            foreach (var h in new[] { left, right }) Side(h, x, live, dt);
        }

        void Side(ElectrochemHalf h, double x, bool live, double dt)
        {
            bool whole = view.Index == 0;
            h.Letter.Visible = h.Solution.Visible = h.Pole.Visible = whole;
            h.Pole.Text = SeeWire() ? h.Anode ? "− anode" : "+ cathode" : "";
            double c = h.Concentration(x);
            if (h.Sort == ElectrochemSort.Metal)
            {
                double done = x / Math.Max(1e-9, extent[extent.Length - 1]);       // the change in the strips is drawn larger than it is
                h.Jar.Liquid.Colour = Mix("DCECF4", h.Metal.Solution, Math.Pow(Math.Min(1, c), 0.8));
                h.Jar.Liquid.Alpha = 0.3 + (h.Metal.Solution == "DCECF4" ? 0 : 0.36 * Math.Min(1, c) + 0.08 * Math.Min(1.5, Math.Max(0, c - 1)));
                double kept = h.Anode ? 1 - 0.8 * done : 1, grown = h.Anode ? 0 : done;
                h.Electrode["Dipped"].Scale = new V3(0.2 + 0.8 * kept, 1, kept);
                h.Electrode["Coat"].Visible = grown > 0.005; h.Electrode["Coat"].Scale = new V3(0.95 + 0.4 * grown, 1, 0.78 + 1.6 * grown); h.Electrode["Coat"].Colour = Mix(h.Metal.Colour, "5B4A40", 0.22);
            }
            else if (h.Sort == ElectrochemSort.IronIons)
            {
                h.Jar.Liquid.Colour = Mix("BFDDB4", "D99B3D", Math.Min(1, c)); h.Jar.Liquid.Alpha = 0.55;
                h.Electrode["Coat"].Visible = false; h.Electrode["Dipped"].Scale = V3.One;
            }
            else
            {
                h.Jar.Liquid.Colour = "DCECF4"; h.Jar.Liquid.Alpha = 0.32;
                h.Bubbles.At = h.Electrode.At + V3.Up * 0.2; h.Bubbles.Rate = 9; h.Bubbles.Colour = h.Sort == ElectrochemSort.Chlorine ? "C9D968" : "FFFFFF";
            }
            var lens = h.Lens; lens.Moving = live && SeeLens(); lens.Hidden = !SeeLens(); lens.Electrons = SeeElectrons(h);
            lens.Waiting.Clear();
            int many(double amount) => (int)Math.Round(Math.Min(9, 4 * amount));
            if (h.Sort == ElectrochemSort.Metal) lens.Waiting.Add((h.Metal.Dot, 0.075, many(c)));
            else if (h.Sort == ElectrochemSort.Chlorine) lens.Waiting.Add((ElectrochemChange.Chlorine, 0.075, many(c)));
            else if (h.Sort == ElectrochemSort.Hydrogen) lens.Waiting.Add((ElectrochemChange.Hydrogen, 0.06, many(c)));
            else { lens.Waiting.Add(("C77B1E", 0.075, many(c))); lens.Waiting.Add(("6FA86A", 0.075, many(2 - c))); }
            lens.Draw(dt);
        }
    }
}
