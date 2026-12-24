using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.AtpMatterAtoms;

namespace Quest.Lab
{
    /// <summary>Half a mole of a very cold solid is heated until it is a gas. The same substances then evaporate in a closed flask at 25 °C.</summary>
    public class HeatingCurve : AtpMatterExperiment
    {
        class Substance
        {
            public string Name, Colour, Force; public double Mass, Melts, Boils, Pressure, Fuse, Boil, Solid, Liquid, Gas, Volume;
            /// <summary>The energy in J that half a mole has taken in at the end of each part: solid, melting, liquid, boiling, gas.</summary>
            public double[] Ends;
        }
        const double Moles = 0.5, Cold = -150, Past = 20, Speed = 25, Room = 25;
        // Melting and boiling points at 101,3 kPa, molar heats of melting and boiling and heat capacities of the liquids: CRC Handbook. Vapour pressures at 25 °C
        // in kPa: Perry's Handbook. Heat capacities of the solids are estimates, and so are those of two of the gases.
        static readonly Substance[] all =
        {
            Make("Pentane", "2563EB", "London forces", 72, -129.7, 36.1, 68.4, 8400, 25790, 100, 167, 120, 57.6),
            Make("Butanal", "D97706", "London and dipole-dipole forces", 72, -96.9, 74.8, 15.0, 10770, 31500, 100, 164, 105, 45),
            Make("Heptane", "0F766E", "London forces", 100, -90.6, 98.4, 6.1, 14030, 31770, 140, 225, 165, 73),
            Make("Butan-1-ol", "7C3AED", "London forces and hydrogen bonds", 74, -88.6, 117.6, 0.9, 9370, 43290, 110, 177, 108, 45.8),
            Make("Propanoic acid", "DC2626", "London forces and hydrogen bonds", 74, -20.5, 141.1, 0.5, 10660, 32140, 105, 153, 100, 37.4)
        };
        static Substance Make(string name, string colour, string force, double mass, double melts, double boils, double pressure, double fuse, double boil, double solid, double liquid, double gas, double volume)
        {
            var s = new Substance { Name = name, Colour = colour, Force = force, Mass = mass, Melts = melts, Boils = boils, Pressure = pressure, Fuse = fuse, Boil = boil, Solid = solid, Liquid = liquid, Gas = gas, Volume = volume, Ends = new double[5] };
            double e = 0; e += Moles * solid * (melts - Cold); s.Ends[0] = e; e += Moles * fuse; s.Ends[1] = e; e += Moles * liquid * (boils - melts); s.Ends[2] = e; e += Moles * boil; s.Ends[3] = e; e += Moles * gas * Past; s.Ends[4] = e; return s;
        }
        class Run { public Substance Of; public double Power; public readonly List<(double t, double y)> Points = new List<(double, double)>(); public bool Done; }

        LabChoice part, pick, power; Prop chamber, cell, screen, box, gauge; ScreenPlot plot; Sign lcd, title, along, state; readonly Sign[] ticks = new Sign[4], keys = new Sign[4];
        readonly Shape[] curves = new Shape[4]; readonly Shape[] grid = new Shape[4]; Shape lump, stopper, hose; Emitter bubbles;
        readonly List<Run> runs = new List<Run>(), pressures = new List<Run>(); readonly Dictionary<string, (double melts, double boils)> curveOf = new Dictionary<string, (double, double)>(); readonly HashSet<string> pressureOf = new HashSet<string>();
        readonly List<string> written = new List<string>(); Run now; double energy, temperature, pressure, clock, drawn = 1; int stage; bool closedShown;

        public override string Id => "heating-curve";
        public override string Title => "From solid to gas: the heating curve";
        public override string Topic => "Organic molecules";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the melting point, the boiling point and the vapour pressure of different substances, and link them to the forces between the molecules.";
        public override string[] Method => new[]
        {
            "Choose a substance. It starts as a very cold solid at −150 °C.",
            "Heat it, and watch the temperature, the graph and the molecules. When does the temperature stay the same?",
            "Choose \"Closed flask at 25 °C\". Let the same substance evaporate until the pressure stays the same.",
            "Record the row. Do both parts for at least three substances.",
            "Heat one substance again with the other heater power, and compare the two graphs."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The substance"), ("Dependent", "Melting point, boiling point and vapour pressure"), ("Controlled", "Amount of substance (0,5 mol), heater power, and 25 °C for the vapour pressure")
        };
        public override string[] Safety => new[]
        {
            "These substances burn easily. Work in a fume cupboard, with an electric heater and no flame.", "At −150 °C a cold object burns the skin like a hot one. Wear thick gloves.",
            "A closed glass flask with low pressure inside can break. Wear safety goggles, and never heat a closed flask."
        };
        public override string Model => "The melting points, boiling points and vapour pressures are real values at 101,3 kPa. The time runs 25 times faster than in reality. The slopes are approximate, and all the energy of the heater goes into the substance. In a real open flask most of the gas escapes, but here all of it is heated. Melting points also depend on how well the molecules pack in the solid, so they do not always follow the strength of the forces as neatly as in these five substances.";
        public override string[] DataSheet => all.Select(s => $"{s.Name}: M = {Num(s.Mass)} g·mol⁻¹, {s.Force}").Concat(new[] { "Atmospheric pressure at sea level: 101,3 kPa" }).ToArray();

        Substance Now => all[pick.Index];
        bool Closed => part.Index == 1;
        bool Running => now != null && !now.Done;
        double Watts => power.Index == 0 ? 50 : 100;

        protected override void Build()
        {
            Scene.Look(0.12, 2.9, 0, 10.9, 0, 6);
            screen = Scene.Add("WallScreen", 0.25, 2.35, 1.1); screen.Scale = 1.12; foreach (int s in new[] { -1, 1 }) { var leg = Scene.Shape("1E2630").Block(0.14, 2.5, 0.1); leg.At = new V3(0.25 + 1.9 * s, 1.25, 1.2); }
            chamber = Scene.Add("AtpMatterChamber", -1.85, 0, 0); chamber.Tap = "go"; lcd = Scene.Display(chamber, "Display", 0.18, "FDE68A");
            cell = Scene.Add("AtpMatterCell"); cell.At = chamber.Anchor("Vessel"); cell.Scale = 1.25; lump = Scene.Shape("F1F5F9").Ball(1, 24); lump.Parent = cell;
            bubbles = Scene.Emit(new Emitter { Size = 0.035, Colour = "FFFFFF", Speed = new V3(0, 0.5, 0), Spread = 0.17, Life = 1 });
            box = Scene.Add("ParticleBox", 1.55, 0, -0.1); box.Scale = 0.78; state = Scene.Label("", 1.55, 2.02, -0.9, 0.2);
            gauge = Scene.Add("AtpMatterGauge", 0.02, 0, 0); gauge.Scale = 0.92; stopper = Scene.Shape("1F2937").Rod(0.168, 0.18); stopper.At = chamber.Anchor("Vessel") + new V3(0, 1.52, 0); hose = Scene.Shape("4B5563");
            var up = chamber.Anchor("Vessel") + new V3(0.09, 1.66, 0); var end = gauge.Anchor("In"); hose.Hose(0.03, up, new V3(up.X, 2.62, 0), new V3(end.X - 0.12, 2.62, 0), new V3(end.X - 0.12, end.Y, 0), end + new V3(0.05, 0, 0));

            plot = new ScreenPlot(Scene, screen); title = plot.Label("Title", "", 0.17); along = plot.Label("XLabel", "", 0.15);
            for (int i = 0; i < 4; i++) { grid[i] = plot.Curve("CBD5E1"); ticks[i] = plot.Text("", V3.Zero, 0.13); curves[i] = plot.Curve("2563EB"); keys[i] = plot.Text("", V3.Zero, 0.14); }

            part = Choice("part", "What to do", new[] { "Heating curve", "Closed flask at 25 °C" }, Fresh); pick = Choice("pick", "Substance", all.Select(s => s.Name).ToArray(), Fresh); power = Choice("power", "Power of the heater", new[] { "50 W", "100 W" }, Fresh); power.Index = 1;
            part.Visible = pick.Visible = () => !Running; power.Visible = () => !Running && !Closed;
            var go = Button("go", "", Go, true); go.Enabled = () => !Running;
            go.Text = () => Running ? Closed ? "It evaporates…" : "It gets warmer…" : Closed ? "Pump the air out and close the flask" : "Start to heat";
            Read("Temperature", () => Closed ? "25 °C" : Num(temperature, 1) + " °C"); Read("Pressure in flask", () => Closed ? RatesTools.Fix(pressure, 1) + " kPa" : "101,3 kPa (open)");
            Table.Columns = new[] { new Column("Substance"), new Column("Molar mass", "g·mol⁻¹", 0), new Column("Melting point", "°C", 1), new Column("Boiling point", "°C", 1), new Column("Vapour pressure at 25 °C", "kPa", 1) };
            Table.Needed = 3; Table.MaxRows = 5;
            Fresh(); Questions_();
        }

        void Fresh()
        {
            now = null; energy = 0; stage = 0; temperature = Cold; pressure = 0; drawn = 1;
            Message = Closed ? $"The chamber stays at 25 °C. The flask with {Now.Name.ToLowerInvariant()} will be closed." : $"The flask has 0,5 mol of solid {Now.Name.ToLowerInvariant()} at −150 °C. Heat it, and watch the graph.";
        }

        void Go()
        {
            energy = 0; stage = -1; temperature = Cold; pressure = 0; var list = Closed ? pressures : runs; list.RemoveAll(r => r.Of == Now && (Closed || r.Power == Watts)); now = new Run { Of = Now, Power = Watts }; list.Add(now); if (list.Count > 4) list.RemoveAt(0);
            now.Points.Add((0, Closed ? 0 : Cold)); if (Closed) Message = "There is no air in the flask now. Molecules leave the liquid, and the pressure rises.";
        }

        protected override void Tick(double dt)
        {
            clock += dt; if (Running && dt > 0) { if (Closed) Evaporate(dt); else Heat(dt); }
            if (closedShown != Closed) { closedShown = Closed; drawn = 1; }
            Apparatus(); Molecules(); if ((drawn += dt) > 0.2) { drawn = 0; Draw(); }
        }

        void Heat(double dt)
        {
            double before = energy, t0 = now.Points[now.Points.Count - 1].t, start = Time(before); energy = Math.Min(Now.Ends[4], energy + Watts * Speed * dt);
            // The corners of the graph are exact.
            for (int i = 0; i < 4; i++) if (Now.Ends[i] > before && Now.Ends[i] <= energy) now.Points.Add((Time(Now.Ends[i]), At(Now.Ends[i])));
            temperature = At(energy); int s = Enumerable.Range(0, 5).First(i => energy < Now.Ends[i] || i == 4);
            if (Time(energy) - t0 > 0.12 || energy >= Now.Ends[4]) now.Points.Add((Time(energy), temperature));
            if (s != stage)
            {
                stage = s; string t = Num(temperature, 1);
                Message = s switch
                {
                    0 => "This is a solid. The molecules shake in their places, and shake more as it gets warmer.",
                    1 => $"It melts at {Num(Now.Melts, 1)} °C. The solid and the liquid are at equilibrium: this is the melting point. The heater is still on.",
                    2 => "All of it is liquid. The temperature rises again, and the molecules move faster.",
                    3 => $"It boils at {Num(Now.Boils, 1)} °C. The vapour pressure is now equal to the atmospheric pressure: this is the boiling point.",
                    _ => "All of it is gas. The temperature rises again."
                };
            }
            if (energy < Now.Ends[4]) return;
            now.Done = true; if (!curveOf.ContainsKey(Now.Name)) curveOf[Now.Name] = (Math.Round(Now.Melts + Wobble(0.2), 1), Math.Round(Now.Boils + Wobble(0.3), 1)); Message = "The curve is complete. " + Next();
        }
        double Time(double e) => e / Watts / 60;
        double At(double e)
        {
            var n = Now.Ends; if (e <= n[0]) return Cold + (Now.Melts - Cold) * e / n[0]; if (e <= n[1]) return Now.Melts;
            if (e <= n[2]) return Now.Melts + (Now.Boils - Now.Melts) * (e - n[1]) / (n[2] - n[1]); if (e <= n[3]) return Now.Boils; return Now.Boils + Past * Math.Min(1, (e - n[3]) / (n[4] - n[3]));
        }

        void Evaporate(double dt)
        {
            energy += dt; pressure = Now.Pressure * (1 - Math.Exp(-energy / 1.7)); double t0 = now.Points[now.Points.Count - 1].t; if (energy - t0 > 0.15) now.Points.Add((energy, pressure));
            if (energy < 10) return;
            pressure = Now.Pressure; now.Points.Add((energy, pressure)); now.Done = true; pressureOf.Add(Now.Name); Message = $"The pressure stays at {RatesTools.Fix(pressure, 1)} kPa. As many molecules return to the liquid as leave it. This is the vapour pressure at 25 °C. " + Next();
        }
        string Next() => written.Contains(Now.Name) && Table.Rows.Any(r => r[0].Text == Now.Name) ? "Try another substance, or another heater power." : !pressureOf.Contains(Now.Name) ? "Now measure its vapour pressure in the closed flask." : !curveOf.ContainsKey(Now.Name) ? "Now find its heating curve." : "Record the row.";

        // ---- what the learner sees
        (double melted, double boiled) Share()
        {
            var n = Now.Ends; return Closed ? (1, 0) : (Clamp((energy - n[0]) / (n[1] - n[0])), Clamp((energy - n[2]) / (n[3] - n[2])));
        }

        void Apparatus()
        {
            var (melted, boiled) = Share(); bool on = Running && !Closed; chamber["Coil"].Colour = on ? Watts > 60 ? "FF5A2C" : "C2452A" : "5B4A45"; chamber["Coil"].Glow = on ? Watts > 60 ? 1 : 0.5 : 0; chamber["Knob"].Turn = new V3(0, 0, on ? -Watts * 1.2 : 0);
            lcd.Text = Closed ? "25 °C" : Num(temperature, 0) + " °C"; gauge.Visible = stopper.Visible = hose.Visible = Closed; gauge["Needle"].Turn = new V3(0, 0, 135 - 2.7 * pressure); state.Size = 0.2;
            box.At = new V3(Closed ? 2.12 : 1.0, 0, -0.1); box.Scale = Closed ? 0.7 : 0.78; state.At = new V3(box.At.X, Closed ? 1.86 : 2.05, -0.9);
            double volume = Now.Volume * (1 - 0.97 * boiled); bool gone = boiled >= 1; cell.Liquid.Volume = gone ? 0 : volume; cell.Liquid.Colour = melted <= 0 ? "EEF2F7" : "BFE0F0"; cell.Liquid.Alpha = melted <= 0 ? 0.97 : 0.5;
            lump.Visible = melted > 0 && melted < 1; double size = Math.Pow(1 - melted, 1 / 3.0), level = cell.Model.LevelFor(Now.Volume) - 0.04; lump.Scale = new V3(0.27, level / 2 * 0.9, 0.27) * size; lump.At = new V3(0, 0.05 + level / 2 * 0.9 * size, 0);
            bubbles.Rate = on && stage == 3 ? Watts * 0.35 : 0; bubbles.At = cell.Place(new V3(0, 0.08, 0)); bubbles.Ceiling = cell.Surface.Y;
            state.Text = Closed ? "Liquid and vapour" : melted <= 0 ? "Solid" : melted < 1 ? "Solid and liquid" : boiled <= 0 ? "Liquid" : boiled < 1 ? "Liquid and gas" : "Gas";
        }

        void Molecules()
        {
            Scene.Dots.Clear(); var (melted, boiled) = Share(); double k = box.Scale, hot = Closed ? 0.6 : (temperature - Cold) / 300, shake = 0.012 + 0.045 * hot; const int Wide = 8, Deep = 3, High = 2; string dark = Mix(Now.Colour, "FFFFFF", 0.15);
            void Dot(V3 at) => Scene.Dots.Add(new Dot { At = box.At + at * k, Size = 0.115 * k, Alpha = 1, Colour = dark });
            V3 Fly(int i) { double a = clock * (0.16 + 0.1 * hot); return new V3(-1.6 + 3.2 * Bounce(Any(i, 4) + a * (0.7 + 0.6 * Any(i, 5))), 0.3 + 1.85 * Bounce(Any(i, 6) + a * (0.7 + 0.6 * Any(i, 7))), -0.85 + 1.7 * Bounce(Any(i, 8) + a * (0.7 + 0.6 * Any(i, 9)))); }
            int count = Wide * Deep * High;
            for (int i = 0; i < count; i++)
            {
                int x = i % Wide, z = i / Wide % Deep, y = i / Wide / Deep; double order = (Any(i, 1) + x) / Wide;
                var solid = new V3((x - 3.5) * 0.29, 0.24 + 0.27 * y, (z - 1) * 0.29) + new V3(Math.Sin(clock * 17 + i), Math.Sin(clock * 19 + 2 * i), Math.Sin(clock * 16 + 3 * i)) * shake;
                double q = clock * (0.7 + hot); var liquid = new V3((x - 3.5) * 0.43 + 0.2 * Math.Sin(q * (1.1 + Any(i, 2)) + 5 * i), 0.26 + 0.31 * y + 0.12 * Math.Sin(q * (1.3 + Any(i, 3)) + 3 * i), (z - 1) * 0.6 + 0.2 * Math.Sin(q * (1.2 + Any(i, 10)) + 7 * i));
                double m = Smooth((melted - order * 0.85) / 0.15), g = Smooth((boiled - (1 - (y + Any(i, 11)) / High) * 0.85) / 0.15);
                if (melted >= 1) m = 1; if (boiled >= 1) g = 1; Dot(V3.Lerp(V3.Lerp(solid, liquid, m), Fly(i), g));
            }
            if (!Closed || now == null) return;
            // One molecule in the vapour is about 5 kPa. Each one leaves the liquid, flies about, and returns; then another one leaves.
            double many = pressure / 5;
            for (int i = 0; i < 14; i++)
            {
                double there = Clamp(many - i), period = 5 + 3 * Any(i, 12), t = clock / period + Any(i, 13); t -= Math.Floor(t); if (i == 0) there = Math.Max(there, 0.22); if (t >= there) continue;
                double way = Math.Sin(Math.PI * t / there), lift = Smooth(way * 1.6); var f = Fly(i + 60); Dot(new V3(f.X, 0.5 + (f.Y * 0.85 + 0.25 - 0.5) * lift, f.Z));
            }
        }

        void Draw()
        {
            double low = Closed ? 0 : Cold, high = Closed ? 80 : 180; plot.MinX = 0; plot.MaxX = Closed ? 13.5 : 18; plot.MaxY = high - low; var list = Closed ? pressures : runs;
            title.Text = Closed ? "Pressure of the vapour (kPa)" : "Temperature (°C)"; along.Text = Closed ? "Time" : "Time, from 0 to 18 minutes";
            var marks = Closed ? new double[] { 20, 40, 60, 80 } : new double[] { -100, 0, 100, 180 };
            for (int i = 0; i < 4; i++)
            {
                bool use = Closed || i < 3; grid[i].Visible = ticks[i].Visible = use; var a = plot.At(0, marks[i] - low); var b = plot.At(plot.MaxX, marks[i] - low); grid[i].Ribbon(new[] { a, b }, 0.01); ticks[i].Text = Num(marks[i]); ticks[i].At = new V3(a.X - 0.2, a.Y, -0.1);
                bool show = i < list.Count && list[i].Points.Count > 1; curves[i].Visible = keys[i].Visible = show; if (!show) continue; var r = list[i]; bool newest = r == now; curves[i].Colour = r.Of.Colour; keys[i].Colour = r.Of.Colour;
                curves[i].Alpha = newest || now == null ? 1 : 0.45; curves[i].Ribbon(r.Points.Select(p => plot.At(p.t, p.y - low, 0.004 * (i + 1) + (newest ? 0.02 : 0))).ToList(), newest ? 0.042 : 0.03);
            }
            // Names next to the ends of the curves, kept apart.
            double last = Closed ? plot.At(0, 0).Y - 0.08 : -9; foreach (int i in Enumerable.Range(0, list.Count).OrderBy(i => list[i].Points.Last().y))
            {
                var r = list[i]; var p = r.Points.Last(); var at = plot.At(p.t, p.y - low); double y = Math.Max(at.Y, last + 0.17); last = y; keys[i].Text = Closed || r.Power > 60 && list.All(o => o.Power > 60) ? r.Of.Name : $"{r.Of.Name}, {Num(r.Power)} W"; double half = keys[i].Text.Length * 0.036;
                keys[i].At = new V3(Math.Min(at.X + half + 0.08, 1.97 - half), y, -0.13);
            }
        }

        protected override Cell[] Measure()
        {
            string name = Now.Name; if (Running) { Message = "Wait until this run ends."; return null; }
            if (!curveOf.TryGetValue(name, out var c)) { Message = "First find the heating curve of this substance."; return null; }
            if (!pressureOf.Contains(name)) { Message = "Also measure the vapour pressure of this substance, in the closed flask."; return null; }
            if (Table.Rows.Any(r => r[0].Text == name)) { Message = $"{name} is already in the table. Choose another substance."; return null; }
            written.Add(name); Message = Table.Rows.Count < 2 ? "Recorded. Do both parts for another substance." : "Recorded. Compare the substances: look for patterns between the three columns.";
            return new Cell[] { name, Now.Mass, c.melts, c.boils, Math.Round(Now.Pressure, 1) };
        }

        public override Graph Graph()
        {
            if (Closed)
            {
                var both = all.Where(s => curveOf.ContainsKey(s.Name) && pressureOf.Contains(s.Name)).ToList(); if (both.Count == 0) return null;
                var v = new Graph { Title = "Vapour pressure and boiling point", X = "Boiling point (°C)", Y = "Vapour pressure at 25 °C (kPa)", MinX = 0, MaxX = 160, MinY = 0, MaxY = 80 };
                foreach (var s in both) v.Series.Add(new Series { Name = s.Name, Colour = s.Colour, Points = { (curveOf[s.Name].boils, s.Pressure) } }); return v;
            }
            var some = runs.Where(r => r.Points.Count > 1).ToList(); if (some.Count == 0) return null;
            var g = new Graph { Title = "Heating curves of 0,5 mol", X = "Time (min)", Y = "Temperature (°C)", MinX = 0, MaxX = 18, MinY = -150, MaxY = 200 };
            foreach (var r in some) g.Series.Add(new Series { Name = $"{r.Of.Name}, {Num(r.Power)} W", Colour = r.Power > 60 ? r.Of.Colour : Mix(r.Of.Colour, "FFFFFF", 0.45), Line = true, Points = r.Points.ToList() }); return g;
        }

        void Questions_()
        {
            var many = Pick("Definitions", 3, "Choose ALL the true statements.", "Melting point: solid and liquid are at equilibrium. Boiling point: the vapour pressure equals the atmospheric pressure. Vapour pressure: the pressure of a vapour at equilibrium with its liquid in a closed system.",
                "At the melting point, the solid and the liquid phases of a substance are at equilibrium.", ("At the boiling point, the vapour pressure of a substance equals the atmospheric pressure.", "", ""), ("Vapour pressure is the pressure exerted by a vapour at equilibrium with its liquid in a closed system.", "", ""),
                ("At the boiling point, the bonds inside the molecules break.", "bonds-break", "When a substance boils, its molecules move apart. Do the molecules themselves change?"), ("Vapour pressure is the pressure of the air on the surface of a liquid.", "vapour-is-air", "The air was pumped out of the closed flask. What pushed the needle of the gauge?"));
            many.Rights = new[] { 0, 1, 2 };
            Pick("Constant temperature", 2, "While a solid melts, the heater gives it energy all the time. Why does its temperature stay the same?", "Temperature is a measure of the average kinetic energy of the molecules. During melting and boiling, the energy increases the potential energy instead: it is used to overcome forces between molecules.",
                "The energy is used to overcome forces between the molecules, so their average kinetic energy stays the same", ("The energy is used to break the covalent bonds inside the molecules", "bonds-break", "Is it still the same substance after it melts?"), ("The substance gives all the energy away to the air", "energy-lost", "If all the energy went to the air, would the solid melt?"), ("The molecules stop moving while the solid melts", "molecules-stop", "Look at the molecules in the box while the solid melts."));
            Pick("Strength of the forces", 2, "Two liquids are in closed flasks at the same temperature. The vapour pressure of X is 21 kPa, and that of Y is 4 kPa. What can you say about Y?", "The molecules of Y don't leave the liquid as easily, because the forces between them are stronger. So Y must be hotter before its vapour pressure equals the atmospheric pressure.",
                "Y has stronger intermolecular forces and a higher boiling point", ("Y has weaker intermolecular forces and a lower boiling point", "vapour-pressure-direction", "If the forces are weak, do many or few molecules leave the liquid?"), ("Y has stronger intermolecular forces and a lower boiling point", "boiling-point-direction", "Compare the boiling points and the vapour pressures in your table."), ("Y has a smaller volume of liquid", "volume-of-liquid", "At equilibrium, vapour pressure depends on the substance and the temperature, not on how much liquid there is."));
            Pick("Phase from a table", 2, "P melts at −98 °C and boils at 65 °C. Q melts at 17 °C and boils at 118 °C. R melts at −188 °C and boils at −42 °C. What are their phases at 5 °C?", "Below the melting point it is a solid, above the boiling point it is a gas, and between them it is a liquid. For P, 5 °C is between −98 °C and 65 °C. For Q, 5 °C is below 17 °C. For R, 5 °C is above −42 °C.",
                "P is a liquid, Q is a solid and R is a gas", ("P is a solid, Q is a liquid and R is a gas", "phase-table", "Put 5 °C on a number line with the two temperatures of each substance."), ("P is a liquid, Q is a solid and R is a liquid", "negative-temperatures", "Is 5 °C higher or lower than −42 °C?"), ("P is a gas, Q is a liquid and R is a gas", "phase-table", "Put 5 °C on a number line with the two temperatures of each substance."));
            Pick("Power of the heater", 2, "The same amount of a liquid is heated again, but with TWICE the power. How does the part of the graph where it boils change?", "The energy to boil it is the same, so with twice the power it takes half the time. The boiling point does not depend on the heater.",
                "It is shorter, at the same temperature", ("It is shorter, at a higher temperature", "power-raises-boiling-point", "Heat one substance with 50 W and with 100 W, and compare the two graphs."), ("It has the same length, at a higher temperature", "power-raises-boiling-point", "Heat one substance with 50 W and with 100 W, and compare the two graphs."), ("It is longer, at the same temperature", "power-longer", "Does more power need more time or less time to give the same energy?"));
            Pick("Reading a heating curve", 1, "A solid is heated until it is a gas. Its temperature–time graph has two flat parts. Which phases are in the flask during the SECOND flat part?", "The first flat part is melting. The second one is boiling: liquid changes to gas.",
                "Liquid and gas", ("Only gas", "flat-part", "On a flat part the substance changes from one phase to another."), ("Only liquid", "flat-part", "On a flat part the substance changes from one phase to another."), ("Solid and liquid", "first-flat-part", "What happens first when a solid is heated?"));
        }
    }
}
