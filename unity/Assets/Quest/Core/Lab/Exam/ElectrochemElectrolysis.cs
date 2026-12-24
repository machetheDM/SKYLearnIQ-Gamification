using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// An electrolytic cell with a power supply, two leads and a magnified view of each electrode. A problem adds its own tank
    /// and electrodes, sets the clips in every Pose, and calls DrawCircuit.
    /// </summary>
    public abstract class ElectrochemElectrolysis : ExamProblem
    {
        /// <summary>The left electrode is joined to the positive terminal.</summary>
        protected bool LeftIsAnode;
        protected double Current;                       // A
        protected V3 LeftClip, RightClip;
        protected LabChoice View;
        internal ElectrochemLens LeftLens, RightLens;
        internal ElectrochemLens AnodeLens => LeftIsAnode ? LeftLens : RightLens;
        internal ElectrochemLens CathodeLens => LeftIsAnode ? RightLens : LeftLens;
        /// <summary>Labels that only belong in the view of the whole cell.</summary>
        protected readonly List<Sign> OnlyWhole = new List<Sign>();
        /// <summary>Ions that move through the solution: their colour, and 1 for ions that go to the cathode or −1 for the anode.</summary>
        protected readonly List<(string colour, int toCathode)> Movers = new List<(string, int)>();
        protected V3 LiquidLow = new V3(-0.42, 0.4, -0.3), LiquidHigh = new V3(0.42, 0.95, 0.25);
        protected Prop Supply;
        Shape card; Lead leftLead, rightLead; Sign amps, plus, minus, flow; protected Sign LeftPole, RightPole;
        double phase, lookY, lookFar;
        /// <summary>The middle of the view of the whole cell.</summary>
        protected double LookX;

        /// <summary>False while a question asks about these. They are read again in every frame.</summary>
        protected Func<bool> SeeTerminals = () => true, SeePoles = () => true, SeeWire = () => true, SeeIons = () => true, SeeCurrent = () => true, SeeAnode = () => true, SeeCathode = () => true;

        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        protected double Charge(double seconds) => Current * seconds;

        protected void Equip(V3 supply, V3 leftSpot, V3 rightSpot, string left, string right, V3 lens, double lookY = 1.52, double lookFar = 7.9)
        {
            this.lookY = lookY; this.lookFar = lookFar;
            Supply = Scene.Add("PowerSupply", supply.X, supply.Y, supply.Z); Supply.Scale = 0.65; Supply.Tap = "play";
            amps = Scene.Display(Supply, "Display", 0.2, "7CF29A");
            Sign Terminal(string sign, string anchor, string colour) { var s = new Sign { Id = "pole" + anchor, Text = sign, Parent = Supply, At = new V3(Supply.Model.Anchors[anchor].X, 0.55, -0.64), Size = 0.22, Colour = colour }; Scene.Signs.Add(s); return s; }
            plus = Terminal("+", "Plus", "B91C1C"); minus = Terminal("−", "Minus", "111827");
            card = Scene.Block("C9B48A", 1); card.At = supply + new V3(-0.26, 0.02, -0.56); card.Scale = new V3(0.56, 0.46, 0.02);
            leftLead = new Lead(Scene, "475569", 0.15); rightLead = new Lead(Scene, "475569", 0.15);
            LeftPole = Scene.Label("", LeftX(leftSpot), 1.5, -0.62, 0.14); RightPole = Scene.Label("", RightX(rightSpot), 1.5, -0.62, 0.14);
            flow = Scene.Label("", 0, 0, -0.75, 0.13, "334155");
            LeftLens = new ElectrochemLens(Scene, new V3(-lens.X, lens.Y, lens.Z), leftSpot, -1, 0.95, "view") { Title = left + ", magnified" };
            RightLens = new ElectrochemLens(Scene, lens, rightSpot, 1, 0.95, "view") { Title = right + ", magnified" };
            View = Choice("view", "Look at", new[] { "Whole cell", "Surface of " + left, "Surface of " + right }, See);
            Look(0);
        }
        double LeftX(V3 spot) => Math.Min(-0.72, spot.X - 0.2);
        double RightX(V3 spot) => Math.Max(0.72, spot.X + 0.2);

        /// <summary>0 is the whole cell, 1 the surface of the left electrode and 2 of the right one.</summary>
        protected void Look(int i) { View.Index = i; See(); }
        protected void LookAtAnode() => Look(LeftIsAnode ? 1 : 2);
        protected void LookAtCathode() => Look(LeftIsAnode ? 2 : 1);
        void See() { if (View.Index == 0) Scene.Look(LookX, lookY, 0, lookFar, 3, 7); else (View.Index == 1 ? LeftLens : RightLens).Look(); }

        /// <summary>Call this from Pose, after the clips are set. Text is what the label about moving ions says.</summary>
        protected void DrawCircuit(double dt, string ions, double ionsY = 0.05)
        {
            bool live = Playing, whole = View.Index == 0, known = SeeTerminals(), wire = SeeWire() && live;
            Scene.Dots.Clear(); if (live) phase += dt * 1.6;
            card.Visible = !known; plus.Visible = minus.Visible = known;
            V3 a = Supply.Anchor("Plus"), b = Supply.Anchor("Minus");
            V3 hiddenLeft = Supply.At + new V3(-0.44, 0.3, -0.57), hiddenRight = Supply.At + new V3(-0.08, 0.3, -0.57);
            leftLead.Join(known ? LeftIsAnode ? a : b : hiddenLeft, LeftClip); rightLead.Join(known ? LeftIsAnode ? b : a : hiddenRight, RightClip);
            // Electrons go from the anode to the supply, and from the supply to the cathode.
            if (wire && known) { leftLead.Carry(Scene.Dots, phase, !LeftIsAnode, 8); rightLead.Carry(Scene.Dots, phase, LeftIsAnode, 8); }
            amps.Text = SeeCurrent() ? Redox.Fixed(live || Now > 0 && Now < End ? Current : 0, 2) + " A" : "? A";
            LeftPole.Text = known && SeePoles() ? LeftIsAnode ? "+ anode" : "− cathode" : ""; RightPole.Text = known && SeePoles() ? LeftIsAnode ? "− cathode" : "+ anode" : "";
            flow.Text = SeeIons() && Now > 0 ? ions : ""; flow.At = new V3(0, ionsY, -0.75);
            LeftPole.Visible = RightPole.Visible = flow.Visible = whole; foreach (var s in OnlyWhole) s.Visible = whole;
            if (live && SeeIons())
                for (int k = 0; k < Movers.Count; k++)
                    for (int i = 0; i < 9; i++)
                    {
                        double t = (phase * 0.14 + i / 9.0 + k * 0.05) % 1, way = Movers[k].toCathode * (LeftIsAnode ? 1 : -1), u = way > 0 ? t : 1 - t;
                        Scene.Dots.Add(new Dot { At = new V3(LiquidLow.X + (LiquidHigh.X - LiquidLow.X) * u, LiquidLow.Y + (LiquidHigh.Y - LiquidLow.Y) * ((i * 5 + k * 3) % 9) / 8.0, LiquidLow.Z + (LiquidHigh.Z - LiquidLow.Z) * ((i * 4 + k * 2) % 9) / 8.0), Size = 0.032, Colour = Movers[k].colour, Alpha = Math.Min(1, Math.Min(6 * t, 6 * (1 - t))) });
                    }
            AnodeLens.Moving = live && SeeAnode(); CathodeLens.Moving = live && SeeCathode();
            AnodeLens.Hidden = !SeeAnode(); CathodeLens.Hidden = !SeeCathode(); AnodeLens.Electrons = SeeAnode(); CathodeLens.Electrons = SeeCathode();
            LeftLens.Draw(dt); RightLens.Draw(dt);
        }
    }
}
