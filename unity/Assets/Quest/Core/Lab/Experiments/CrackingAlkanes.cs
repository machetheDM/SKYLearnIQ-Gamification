using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Cracking liquid paraffin over a hot catalyst, and collecting the gas over water. If the tube cools while the
    /// delivery tube is under water, the water is sucked back into the hot glass and cracks it.
    /// </summary>
    public class CrackingAlkanes : OrganicExperiment
    {
        const double TubeVolume = 32, Air = 45;     // cm³ in a gas tube, and cm³ of air in the apparatus at the start

        double catalyst = 22, wool = 22, gas, alkene, mixture, oil, water, burnerX = -2.18, clock, lift, flow, shake, crackedAt;
        bool broken;
        class Sample { public string Name = ""; public Prop Tube, Bung; public Shape Bromine; public Sign Tag; public double Gas, Alkene, Hot, Shaken = -1; public bool Full, Recorded; }
        readonly Sample[] samples = new Sample[4];
        int tested = -1;                            // the last sample that was tested

        LabChoice flame; LabButton lifting;
        Prop tube, stand, burner, trough, delivery, receiver, rack;
        Shape hose, back, column; Emitter bubbles, steam, vapour;
        bool up;

        public override string Id => "cracking";
        public override string Title => "Crack a long alkane";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Break the long molecules of liquid paraffin into smaller ones, and find out whether the gas contains an alkene.";
        public override string[] Method => new[]
        {
            "Test some paraffin with bromine water before you heat anything.",
            "Heat the catalyst strongly until it glows. Then heat the wool now and then, to boil off more paraffin.",
            "Collect three tubes of gas over water. The first one is mostly air from the apparatus.",
            "Before you put the burner out, lift the delivery tube out of the water.",
            "Test each tube of gas with bromine water. Record what you see."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The sample: paraffin or gas"), ("Dependent", "Colour of the bromine water after shaking"),
            ("Controlled", "Volume of bromine water, shaking time, size of the tubes")
        };
        public override string[] Safety => new[]
        {
            "Suck-back: if the tube cools while the delivery tube is under water, cold water runs back and shatters the hot glass. Lift the delivery tube out before you take the flame away.",
            "The gas burns easily. Keep the gas tubes closed, and away from the burner.",
            "Wear goggles. Hot glass looks the same as cold glass.", "Bromine water harms the skin and lungs. Use gloves and good ventilation."
        };
        public override string Model => "One second here is about 10 seconds in the laboratory. Real cracking makes a mixture of many short alkanes and alkenes. Here only the share of alkenes in the gas is followed.";
        public override string[] DataSheet => new[] { "long alkane → shorter alkane + alkene", "Alkane: C<sub>n</sub>H<sub>2n+2</sub>. Alkene: C<sub>n</sub>H<sub>2n</sub>.", "Here the catalyst works well above about 500 °C. Bromine water is orange-brown." };

        protected override void Build()
        {
            Scene.Look(-0.1, 1.45, 0, 9.6, 0, 9);
            tube = Scene.Add("CrackTube", -2.2, 2.0, 0); stand = Scene.Add("CrackStand", -1.5, 0, 0); stand["Clamp"].Move = new V3(0, 2.0, 0);
            burner = Scene.Add("Burner", burnerX, 0, 0); burner.Tap = "flame"; tube["Crack"].Visible = false;
            trough = Scene.Add("GasTrough", 0.95, 0, 0); trough.Liquid.Volume = 1430; trough.Liquid.Colour = "BFE0F2"; trough.Liquid.Alpha = 0.38;
            delivery = Scene.Add("DeliveryJ", 0.95, 0, 0); delivery.Tap = "lift";
            receiver = Scene.Add("TestTube", 0.95, 1.92, 0); receiver.Turn = new V3(0, 0, 180); receiver.Tap = "next";
            rack = Scene.Add("GasRack", 2.75, 0, -0.1);
            string[] names = { "Paraffin", "Gas tube 1", "Gas tube 2", "Gas tube 3" };
            for (int i = 0; i < 4; i++)
            {
                var at = rack.Anchor("Tube" + (i + 1));
                var s = samples[i] = new Sample { Name = names[i], Tube = Scene.Add("TestTube", at.X, at.Y, at.Z), Bung = Scene.Add("TubeBung", at.X, at.Y, at.Z), Bromine = Column(0.079, Bromine, 0.8), Tag = Scene.Label(i == 0 ? "Paraffin" : "Gas " + i, at.X, i % 2 == 0 ? 2.08 : 1.94, at.Z, 0.13) };
                s.Tube.Tap = s.Bung.Tap = "test";
            }
            samples[0].Full = true;
            hose = Scene.Shape("7A3B22"); back = Scene.Shape("5BA9D6", 0.9); column = Column(0.078, "A9D3EA", 0.6);
            bubbles = Scene.Emit(new Emitter { Size = 0.045, Colour = "FFFFFF", Speed = new V3(0, 0.9, 0), Spread = 0.02, Wander = 0.05, Life = 2, Alpha = 0.9 });
            vapour = Scene.Emit(new Emitter { Size = 0.03, Colour = "F1F5F9", Speed = new V3(0.7, 0, 0), Spread = 0.05, Life = 1.5, Alpha = 0.4 });
            steam = Scene.Emit(new Emitter { Size = 0.08, Grow = 0.25, Colour = "F8FAFC", Speed = new V3(0, 1.2, 0), Wander = 0.6, Spread = 0.4, Life = 1.2, Alpha = 0.6 });

            flame = Choice("flame", "Burner flame", new[] { "Out", "Under the catalyst", "Under the wool" }, Flame); flame.Enabled = () => !broken;
            lifting = Button("lift", "Lift the delivery tube out", () => { up = !up; Message = up ? "The end of the delivery tube is in the air. Water can't run back." : "The end of the delivery tube is under the water."; });
            lifting.Text = () => up ? "Put the delivery tube in the water" : "Lift the delivery tube out"; lifting.Enabled = () => !broken;
            var next = Button("next", "Close this gas tube and take the next", NextTube); next.Enabled = () => Filling != null && gas > 5 && !broken;
            var test = Button("test", "", Test, true); test.Text = () => ToTest == null ? "Nothing to test yet" : $"Shake {(ToTest == samples[0] ? "paraffin" : "gas from tube " + Array.IndexOf(samples, ToTest))} with bromine water"; test.Enabled = () => ToTest != null && shake <= 0;
            var again = Button("again", "Set up new apparatus", Again, true); again.Visible = () => broken;
            Read("Catalyst", () => Num(Math.Round(catalyst / 10) * 10, 0) + " °C"); Read("Gas in this tube", () => Num(gas, 0) + " cm³");
            Table.Columns = new[] { new Column("Sample"), new Column("Catalyst", "°C", 0), new Column("Gas", "cm³", 0), new Column("Bromine water") };
            Table.Needed = 3; Table.MaxRows = 6;
            Again(); Message = "Start with a test of the paraffin itself. Then heat the catalyst.";
            Questions_();
        }

        Sample Filling => samples.Skip(1).FirstOrDefault(s => !s.Full);
        Sample ToTest => samples.FirstOrDefault(s => s.Full && s.Shaken < 0);

        void Again()
        {
            foreach (var s in samples.Skip(1)) if (!s.Recorded) { s.Full = false; s.Shaken = -1; s.Gas = s.Alkene = 0; }
            broken = false; catalyst = wool = 22; gas = alkene = mixture = water = 0; oil = 1; flame.Index = 0; up = false; tested = -1;
            Message = "New glass, wool and catalyst are ready.";
        }

        void Flame()
        {
            if (flame.Index == 0) Message = up || catalyst < 150 ? "The burner is out. The apparatus cools safely." : "The gas in the tube cools and shrinks. Look at the delivery tube!";
            else Message = flame.Index == 1 ? "The flame heats the catalyst." : "The flame heats the wool. More paraffin turns to vapour.";
        }

        void NextTube()
        {
            var s = Filling; s.Gas = gas; s.Alkene = alkene; s.Hot = catalyst; s.Full = true; gas = alkene = 0;
            Message = Filling == null ? "You have three tubes of gas. Lift the delivery tube out, and then put out the burner." : "The gas tube has a stopper in. The next tube is over the hole.";
        }

        void Test() { var s = ToTest; tested = Array.IndexOf(samples, s); s.Shaken = 0; shake = 1.6; Message = "Bromine water goes in, and the tube is shaken."; }

        /// <summary>How much of the bromine is left: 1 is all of it. Two cm³ of alkene or less can't use it up.</summary>
        double Left(Sample s) => s == samples[0] ? 1 : 1 - Clamp((s.Alkene - 1) / 5);
        string Seen(Sample s) => Left(s) > 0.75 ? "Stays orange-brown" : Left(s) > 0.12 ? "Lighter orange" : "Turns colourless";

        // The way from the end of the delivery tube back to the hot glass.
        List<V3> Way()
        {
            V3 d = delivery.At, o = tube.Anchor("Outlet"), t = delivery.Anchor("Top");
            var way = new List<V3> { d + new V3(0, 0.34, 0), d + new V3(0, 0.21, 0), d + new V3(-0.5, 0.2, 0), d + new V3(-0.55, 0.3, 0), d + new V3(-0.55, 1.85, 0), d + new V3(-0.65, 1.95, 0), t };
            for (int i = 1; i <= 8; i++) way.Add(Hose(t, o, i / 8.0));
            way.Add(tube.Anchor("Catalyst") + new V3(0.35, -0.03, 0));
            return way;
        }
        static V3 Hose(V3 a, V3 b, double t) => V3.Lerp(a, b, t) + V3.Up * (0.2 * 4 * t * (1 - t) * (a.Y > b.Y + 0.3 ? 0.3 : 1));

        protected override void Tick(double dt)
        {
            clock += dt; shake = Math.Max(0, shake - dt);
            // Temperatures: where the flame is, and slow cooling elsewhere.
            catalyst = Ease(catalyst, flame.Index == 1 ? 640 : flame.Index == 2 ? 420 : 22, flame.Index == 1 ? 0.16 : flame.Index == 2 ? 0.05 : 0.1, dt);
            wool = Ease(wool, flame.Index == 1 ? 235 : flame.Index == 2 ? 390 : 22, flame.Index == 2 ? 0.25 : 0.09, dt);
            double boil = oil > 0 && !broken ? Clamp((wool - 150) / 150) : 0, share = Clamp((catalyst - 400) / 130);
            flow = 5.5 * boil * share; oil = Math.Max(0, oil - boil * dt / 75);
            double expand = flame.Index == 1 && catalyst < 500 ? 0.5 : 0;
            if (flow + expand > 0 && !broken)
            {
                double q = (flow + expand) * dt; mixture += (flow * 0.45 / (flow + expand) - mixture) * Math.Min(1, q / Air);
                if (lift < 0.05 && Filling != null && gas < TubeVolume) { double g = Math.Min(q, TubeVolume - gas); gas += g; alkene += g * mixture; if (gas >= TubeVolume - 1e-9) Message = "This gas tube is full. Close it, and take the next one."; }
            }

            // Suck-back starts when nothing pushes the water away.
            bool cooling = flame.Index == 0 && catalyst > 60 && flow < 0.4;
            if (!broken) water = Clamp(water + (cooling && lift < 0.05 ? dt / 5 : -dt * (lift > 0.1 ? 3 : 0.6)));
            if (water > 0.12 && water < 0.9 && cooling) Message = "Water is running back up the delivery tube! Lift it out, or heat the tube again.";
            if (water >= 1 && !broken && catalyst > 90) { broken = true; crackedAt = clock; Message = "Cold water reached the hot glass, and it cracked. This is suck-back. Set up again, and lift the delivery tube out first."; }

            // ---- what you see
            lift = Ease(lift, up ? 1 : 0, 5, dt); if (!up && lift < 0.02) lift = 0;
            double aside = Smooth(lift / 0.35), high = Smooth((lift - 0.3) / 0.7);
            delivery.At = trough.At + new V3(-0.3 * aside, 1.0 * high, 0);
            burnerX = Ease(burnerX, flame.Index == 2 ? -2.88 : -2.18, 5, dt); burner.At = new V3(burnerX, 0, 0);
            burner["Flame"].Visible = burner["Cone"].Visible = flame.Index > 0; burner["Flame"].Scale = new V3(1, 1 + 0.05 * Math.Sin(clock * 19), 1);
            double red = Clamp((catalyst - 380) / 240); tube["Catalyst"].Colour = Mix("B4674A", "FF5A1F", red); tube["Catalyst"].Glow = 0.3 + red * 0.7;
            tube["Wool"].Colour = Mix("8A5A2B", "F7F3E8", 0.35 + 0.65 * oil); tube["Crack"].Visible = broken;
            var path = Way(); var top = delivery.Anchor("Top"); var outlet = tube.Anchor("Outlet");
            if (Math.Abs(lift - drawnLift) > 0.003) { drawnLift = lift; hose.Tube(Enumerable.Range(-1, 14).Select(i => i < 0 ? outlet - new V3(0.12, 0, 0) : i > 11 ? top + new V3(0.12, 0, 0) : Hose(outlet, top, i / 11.0)).ToList(), 0.062, 10); }
            back.Visible = water > 0.02; if (back.Visible && Math.Abs(water - drawnWater) > 0.01) { drawnWater = water; back.Tube(Part(path, water), 0.031, 8); }
            column.At = new V3(trough.At.X, 0.4, 0); column.Scale = new V3(1, Math.Max(0.001, 1.49 * (1 - gas / TubeVolume)), 1);
            receiver.Visible = Filling != null; column.Visible = receiver.Visible && gas < TubeVolume - 0.1;
            bubbles.At = delivery.Anchor("Tip"); bubbles.Rate = lift > 0.05 || broken || Filling == null && lift > 0 ? 0 : Math.Min(16, (flow + expand) * 4); bubbles.Ceiling = gas < TubeVolume ? 0.4 + 1.49 * (1 - gas / TubeVolume) : trough.Surface.Y;
            vapour.At = tube.Anchor("Wool") + new V3(0.2, 0, 0); vapour.Rate = boil > 0 ? 6 + 12 * boil : 0;
            steam.At = tube.Anchor("Catalyst"); steam.Rate = broken && clock - crackedAt < 2.5 ? 40 : 0;

            for (int i = 0; i < 4; i++)
            {
                var s = samples[i]; if (s.Shaken >= 0) s.Shaken = Math.Min(1, s.Shaken + dt / 1.5);
                s.Tube.Visible = s.Bung.Visible = s.Tag.Visible = s.Full; s.Bromine.Visible = s.Shaken >= 0;
                double sway = i == tested && shake > 0 ? 9 * Math.Sin(shake * 30) * Math.Min(1, shake) : 0; s.Tube.Turn = s.Bung.Turn = new V3(0, 0, sway);
                double c = 1 - (1 - Left(s)) * Smooth(s.Shaken);
                if (i == 0)
                {
                    // Paraffin floats on the bromine water, and takes up some of the colour.
                    s.Tube.Liquid.Volume = s.Shaken >= 0 ? 6 : 5; s.Tube.Liquid.Alpha = 0.75; s.Tube.Liquid.Colour = s.Shaken >= 0 ? Mix(Bromine, Mix(Clear, Bromine, 0.45), Smooth(s.Shaken)) : "F1EEDC";
                    s.Bromine.At = s.Tube.Surface; s.Bromine.Colour = Mix("F1EEDC", Bromine, Smooth(s.Shaken)); s.Bromine.Scale = new V3(1, 0.23, 1);
                }
                else { s.Bromine.At = s.Tube.At + V3.Up * 0.06; s.Bromine.Scale = new V3(1, 0.27, 1); s.Bromine.Colour = Mix("EDF3F5", Bromine, c); s.Bromine.Alpha = 0.55 + 0.25 * c; }
                s.Bromine.Turn = s.Tube.Turn;
            }
        }
        double drawnLift = -1, drawnWater = -1;

        static List<V3> Part(List<V3> path, double share)
        {
            double all = path.Zip(path.Skip(1), (a, b) => (b - a).Length).Sum(), left = Math.Max(0.02, all * Math.Min(1, share)); var part = new List<V3> { path[0] };
            for (int i = 1; i < path.Count && left > 0; i++) { double d = (path[i] - path[i - 1]).Length; part.Add(V3.Lerp(path[i - 1], path[i], Math.Min(1, left / Math.Max(d, 1e-9)))); left -= d; }
            return part;
        }

        protected override Cell[] Measure()
        {
            if (tested < 0 || samples[tested].Shaken < 0) { Message = "Test a sample with bromine water first."; return null; }
            var s = samples[tested];
            if (s.Recorded) { Message = "This sample is already in the table. Test the next one."; return null; }
            if (s.Shaken < 1) { Message = "Wait until the tube is shaken."; return null; }
            s.Recorded = true; Message = "Recorded.";
            return tested == 0 ? new Cell[] { s.Name, "Not heated", "–", Seen(s) } : new Cell[] { s.Name, Math.Round(s.Hot / 10) * 10, Math.Round(s.Gas), Seen(s) };
        }

        void Questions_()
        {
            Ask("Why we crack", 1, "Why do oil refineries crack long alkanes?", "Crude oil has too many long molecules. Cars need short alkanes as fuel, and factories make plastics from alkenes.",
                "Short alkanes and alkenes are more useful", ("Long alkanes are poisonous", "", ""), ("It makes the oil heavier", "", ""));
            int n = Random.Next(10, 15), p = Random.Next(5, 8), q = n - p;
            string A(int k) => $"C{Molecule.Sub(k)}H{Molecule.Sub(2 * k + 2)}";
            string E(int k) => $"C{Molecule.Sub(k)}H{Molecule.Sub(2 * k)}";
            Ask("Balanced equation", 2, $"One molecule of {A(n)} cracks into two molecules. One of them is {A(p)}. What is the other?", $"Carbon: {n} − {p} = {q}. Hydrogen: {2 * n + 2} − {2 * p + 2} = {2 * q}. This fits CₙH₂ₙ, an alkene.",
                E(q), (A(q), "two-alkanes", "Count the hydrogen atoms on both sides."), (E(q + 1), "atoms-not-balanced", "Count the carbon atoms on both sides."), ($"C{Molecule.Sub(q)}H{Molecule.Sub(2 * q - 2)}", "atoms-not-balanced", "Count the hydrogen atoms on both sides."));
            Ask("Evidence", 2, "Paraffin leaves bromine water orange-brown, but the gas makes it colourless. What does this show?", "The paraffin has only single bonds. The gas has molecules with C=C bonds, which were made by cracking.",
                "Cracking made molecules with a double bond", ("The paraffin had double bonds that the heat removed", "evidence-reversed", "Which sample reacts with bromine: the one before cracking or after?"), ("The gas is pure hydrogen", "wrong-gas", "Bromine water tests for one kind of bond. Which one?"));
            Ask("First tube", 1, "Why is the first tube of gas not a good sample?", "Hot gas pushes the air out of the apparatus first.",
                "It is mostly air from the apparatus", ("It is too hot to test", "", ""), ("It has too much alkene in it", "", ""));
            Ask("Suck-back", 2, "Three gas tubes are full and the burner is still lit. What must you do first?", "Once the delivery tube is out of the water, nothing can be sucked into the hot glass. Then it is safe to put out the burner.",
                "Lift the delivery tube out of the water", ("Turn off the burner", "suck-back", "What happens to the pressure in the tube when the gas cools?"), ("Pour cold water on the tube", "thermal-shock", "What does cold water do to very hot glass?"));
            Ask("Catalyst", 2, "Refineries use a catalyst for cracking. What is the main advantage?", "With a catalyst the activation energy is lower, so the reaction is fast at a lower temperature. This saves energy.",
                "The reaction is fast at a lower temperature", ("The catalyst supplies the hydrogen atoms", "catalyst-as-reactant", "Is a catalyst used up in a reaction?"), ("The reaction needs no heat at all", "no-heat", "Did cracking start before the catalyst was hot?"));
        }
    }
}
