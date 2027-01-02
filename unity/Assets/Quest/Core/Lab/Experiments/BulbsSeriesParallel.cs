using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, series and parallel circuits: bulbs, brightness and the ammeter. This cluster is about 17 % of the marks of the November
    /// papers of 2022 to 2025: 42 % of it asks for an explanation and 20 % is an investigation of bulbs in series against brightness
    /// (see docs/natural-sciences-grade-8-plan.md). The learner first investigates, then predicts a change as the memos mark it:
    /// the total resistance, the current, and then the brightness.
    /// </summary>
    public class BulbsSeriesParallel : ElectricityBase, IGrade8
    {
        public static readonly string[] Kinds = { "Investigate: you change the circuit", "Predict: what will change?" };
        const double Lamp = 5, Each = 1.5, Inside = 0.02;      // Ω for a bulb, V for a cell, Ω for the leads and the cells

        /// <summary>A circuit of identical cells and bulbs, and every value in it.</summary>
        public class Setup
        {
            public int Cells = 1, Bulbs = 1; public bool Parallel, Broken, Closed = true;      // Broken: the last bulb has burnt out
            public int Working => Broken ? Bulbs - 1 : Bulbs;
            public bool Path => Closed && (Parallel ? Working > 0 : !Broken);
            public double Resistance => Parallel ? (Working == 0 ? double.PositiveInfinity : Lamp / Working) : Broken ? double.PositiveInfinity : Lamp * Bulbs;
            public double Current => Path ? Cells * Each / (Resistance + Inside) : 0;
            /// <summary>The current in bulb i.</summary>
            public double In(int i) => i >= Bulbs || Broken && i == Bulbs - 1 || !Path ? 0 : Parallel ? Current / Working : Current;
            /// <summary>The energy that a bulb gives out each second, compared with one bulb on one cell.</summary>
            public double Bright(int i) { double a = In(i) * Lamp / Each; return a * a; }
            public Setup Copy() => (Setup)MemberwiseClone();
        }
        public static string Word(double bright) => bright < 0.01 ? "No light" : bright < 0.17 ? "Very dim" : bright < 0.6 ? "Dim" : bright < 1.6 ? "Bright" : "Very bright";

        Setup now = new Setup(), after; string change = ""; bool changed; int changeKind, last = -1;
        readonly Prop[] cells = new Prop[3]; readonly Bulb[] lamps = new Bulb[3]; readonly double[] shine = new double[3]; Prop swtch; Dial ammeter; Sign note, burnt;
        Lead toMeter, toLamps, toSwitch, toCells; readonly Lead[] cellLinks = new Lead[2], right = new Lead[2], left = new Lead[2];
        readonly Flow into = new Flow(), back = new Flow(); readonly Flow[] rows = { new Flow(), new Flow(), new Flow() }, rights = { new Flow(), new Flow() }, lefts = { new Flow(), new Flow() };
        LabChoice kind, join; LabSlider bulbs, cellCount; Grade8Trail trail;

        public override string Id => "bulbs-series-parallel";
        public override string Title => "Bulbs in series and in parallel: what happens to the light?";
        public override string Topic => "Series and parallel circuits";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the number of bulbs, and the way they are connected, changes the current and the brightness of the bulbs.";
        public override string[] Method => new[]
        {
            "Connect one bulb in series. Read the ammeter and look at the bulb. Record it.",
            "Add a second bulb in series, and then a third. Record each time.",
            "Connect the bulbs in parallel and do the same.",
            "Compare your rows. Then choose Predict, and say what will change before you see it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The number of bulbs in series (or in parallel)"), ("Dependent", "The current and the brightness of the bulbs"), ("Controlled", "The number of cells, identical bulbs, the same wires") };
        public override string[] Safety => new[] { "Bulbs get hot. Let them cool before you touch them.", "Open the switch before you change the circuit." };
        public override string Model => "The bulbs and the cells are identical. The cells do not run down, and each bulb keeps the same resistance. " + DotsShow;

        public Setup Now => now; public Grade8Trail Trail => trail; public bool Exploring => kind.Index == 0;

        protected override void Build()
        {
            Scene.Look(-0.55, 0.45, 0, 12.2, 4, 31);
            for (int i = 0; i < 3; i++) { cells[i] = Scene.Add("Cell", 0, 0, 1.35); cells[i].Tap = "cells"; }
            ammeter = Meter("A", 1.9, 1.35, () => now.Current, 0.003); swtch = Scene.Add("Switch", -2.75, 0, -0.9); swtch.Tap = "switch";
            for (int i = 0; i < 3; i++) { lamps[i] = AddLamp(0, 0); lamps[i].Prop.Tap = "bulbs"; }
            Lead L(string colour) => new Lead { Shape = Scene.Shape(colour) };
            toMeter = L(Red); toLamps = L(Red); toSwitch = L(Black); toCells = L(Black);
            for (int i = 0; i < 2; i++) { cellLinks[i] = L(Green); right[i] = L(Green); left[i] = L(Green); }
            note = Scene.Label("", 0, 2.55, 0, 0.24, "B45309"); burnt = Scene.Label("burnt out", 0, 0, 0, 0.2, "B91C1C");

            kind = Choice("kind", "What to do", Kinds, () => { if (Exploring) { now = new Setup(); Wire(); Message = "Change one thing at a time. Record each circuit."; } else New(); });
            join = Choice("join", "Connect the bulbs", new[] { "In series", "In parallel" }, Changed); join.Visible = () => Exploring;
            bulbs = Slider("bulbs", "Number of bulbs", 1, 3, 1, 1, "", Changed); bulbs.Visible = () => Exploring;
            cellCount = Slider("cells", "Number of cells", 1, 3, 1, 1, "", Changed); cellCount.Visible = () => Exploring;
            var s = Button("switch", "Open the switch", () => { now.Closed = !now.Closed; ReadNow(); Message = now.Closed ? "The switch is closed. The path is complete again." : "The switch is open. The path is broken, so the current is zero everywhere."; });
            s.Text = () => now.Closed ? "Open the switch" : "Close the switch"; s.Visible = () => Exploring;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next change", New) { Ending = () => "Look at the circuit now: it has changed." };
            Read("Ammeter", () => Fix(ammeter.Shown, 2) + " A"); Read("Bulbs", () => Word(now.Bright(0)));
            Table.Columns = new[] { new Column("Connected"), new Column("Bulbs", "", 0), new Column("Cells", "", 0), new Column("Current", "A"), new Column("Brightness") }; Table.Needed = 4; Table.MaxRows = 12;
            Message = "One bulb and one cell. Record this circuit first, then add a bulb.";
            Wire(); Ask();
        }

        void Changed()
        {
            int before = now.Bulbs; now = new Setup { Cells = (int)cellCount.Value, Bulbs = (int)bulbs.Value, Parallel = join.Index == 1, Closed = now.Closed };
            Wire(); Message = now.Bulbs == 1 ? "With one bulb there is only one path." : $"{(now.Bulbs == 2 ? "Two" : "Three")} bulbs {(now.Parallel ? "in parallel: each bulb has its own path." : "in series: one path goes through every bulb.")} Look at the ammeter and the bulbs.";
        }

        /// <summary>Puts out the cells, bulbs and leads of the circuit. The current enters each bulb at B, on its right.</summary>
        void Wire()
        {
            for (int i = 0; i < 3; i++)
            {
                cells[i].Visible = i < now.Cells; cells[i].At = new V3(-2.9 + 1.28 * i, 0, 1.35);
                lamps[i].Prop.Visible = i < now.Bulbs; lamps[i].Prop.At = now.Parallel ? new V3(0.5, 0, 0.35 - 1.15 * i) : new V3(2.6 - 1.55 * i - (now.Bulbs == 1 ? 1.5 : 0), 0, -0.9);
            }
            V3 A(int i) => lamps[i].Prop.Anchor("A"); V3 B(int i) => lamps[i].Prop.Anchor("B"); int n = now.Bulbs, end = now.Cells - 1;
            for (int i = 0; i < 2; i++)
            {
                cellLinks[i].Shape.Visible = i < end; if (i < end) Lay(cellLinks[i], cells[i].Anchor("Plus"), cells[i + 1].Anchor("Minus"));
                right[i].Shape.Visible = i < n - 1; left[i].Shape.Visible = i < n - 1 && now.Parallel; if (i >= n - 1) continue;
                if (now.Parallel) { Lay(right[i], B(i), B(i + 1)); Lay(left[i], A(i + 1), A(i)); } else Lay(right[i], A(i), B(i + 1));
            }
            Lay(toMeter, cells[end].Anchor("Plus"), Pin(ammeter, "Plus")); Lay(toLamps, Pin(ammeter, "Minus"), B(0), new V3(3.5, 0, 0.9), new V3(3.5, 0, lamps[0].Prop.At.Z));
            Lay(toSwitch, A(now.Parallel ? 0 : n - 1), swtch.Anchor("B")); Lay(toCells, swtch.Anchor("A"), cells[0].Anchor("Minus"), new V3(-4.0, 0, -0.5), new V3(-4.0, 0, 1.0));
            var through = Enumerable.Range(0, now.Cells).SelectMany(i => i < end ? cells[i].Anchor("Minus").To(cells[i].Anchor("Plus")).Concat(cellLinks[i].Path) : cells[i].Anchor("Minus").To(cells[i].Anchor("Plus")));
            into.Set(through, toMeter.Path, ThroughMeter(ammeter.Prop), toLamps.Path); back.Set(toSwitch.Path, Back(Through(swtch, "A", "B", new V3(-0.24, 0.25, 0), new V3(0.26, 0.25, 0))), toCells.Path);
            for (int i = 0; i < n; i++) rows[i].Set(Back(ThroughLamp(lamps[i].Prop)), !now.Parallel && i < n - 1 ? right[i].Path : new List<V3>());
            if (now.Parallel) for (int i = 0; i < n - 1; i++) { rights[i].Set(right[i].Path); lefts[i].Set(left[i].Path); }
            ReadNow();
        }

        // ── Predictions ──────────────────────────────────────────────────────────────────

        static readonly string[] Trend = { "Increases", "Decreases", "Stays the same", "Becomes zero" }, Light = { "Brighter than before", "Dimmer than before", "As bright as before", "They go out" };
        public static readonly string[] Changes = { "Another bulb is added in series.", "Another bulb is added in parallel.", "Another cell is added.", "One bulb burns out. The bulbs are in series.", "One bulb burns out. The bulbs are in parallel." };

        public void New()
        {
            do changeKind = Random.Next(Changes.Length); while (changeKind == last); last = changeKind; Make(changeKind, Random.Next(2) == 0);
        }

        /// <summary>A round: the circuit before the change, and the steps in the order that the memos mark them.</summary>
        public void Make(int k, bool more)
        {
            now = k == 0 ? new Setup { Cells = more ? 2 : 1, Bulbs = more ? 2 : 1 } : k == 1 ? new Setup { Cells = more ? 2 : 1, Bulbs = more ? 2 : 1, Parallel = true }
                : k == 2 ? new Setup { Cells = more ? 2 : 1, Bulbs = 2, Parallel = more } : new Setup { Cells = 2, Bulbs = more ? 3 : 2, Parallel = k == 4 };
            after = now.Copy(); if (k < 2) after.Bulbs++; else if (k == 2) after.Cells++; else after.Broken = true;
            change = Changes[k]; changed = false; Wire(); trail.Clear();
            int T(double a, double b) => b < 1e-9 ? 3 : Math.Abs(a - b) < 0.02 * Math.Max(a, b) ? 2 : b > a ? 0 : 1;
            string verb(int t) => new[] { "increases", "decreases", "stays the same", "becomes zero" }[t];
            if (k != 3)
            {
                int r = T(now.Resistance, after.Resistance);
                trail.AddOrder("What happens to the total resistance of the circuit?", k == 0 ? "the charge must go through one more bulb, so the total resistance increases." : k == 1 ? "the charge has one more path, so the total resistance decreases." : k == 2 ? "the bulbs are the same, so the resistance stays the same." : "the charge has one path less, so the total resistance increases.",
                    Trend.Take(3).ToArray(), r, k == 0 ? "In series, the charge must pass through every bulb. Each bulb opposes it." : k == 1 ? "In parallel, a new bulb is a new path. More paths make it easier for the charge." : k == 2 ? "A cell gives energy. Did the bulbs or their connection change?" : "A path has gone. Is it now easier or harder for the charge?");
            }
            int i = T(now.Current, after.Current);
            trail.AddOrder("What happens to the reading on the ammeter?", k == 3 ? "the burnt bulb breaks the only path, so the current becomes zero." : k == 2 ? "more cells push harder, so the current increases." : $"the resistance {(k == 1 ? "decreased" : "increased")}, so the current {verb(i)}.", Trend, i,
                k == 3 ? "In series there is only one path. What does a burnt-out bulb do to it?" : k == 2 ? "An extra cell in series pushes harder on the charge." : "More resistance means a smaller current. Less resistance means a larger current.");
            int l = T(now.Bright(0), after.Bright(0));
            trail.AddOrder(k > 2 ? "What happens to the bulbs that did not burn out?" : "How bright are the bulbs that were there already?", k == 0 ? "a smaller current goes through each bulb, so they are dimmer." : k == 1 ? "each bulb still has its own path straight to the cells, so they are as bright as before." : k == 2 ? "a larger current goes through each bulb, so they are brighter." : k == 3 ? "no current flows, so they go out." : "each one still has its own complete path, so they are as bright as before.",
                Light, l, k == 1 || k == 4 ? "In parallel, each bulb has its own path to the cells. The other paths do not change it." : "The brightness follows the current through the bulb.").Then = () => { now = after; changed = true; Wire(); };
            trail.Start(change);
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(phone ? -0.3 : -0.55, 0.45, 0, phone ? 11.6 : 12.2, 4, phone ? 34 : 31);
            ReadMeters(dt); swtch["Lever"].Turn = new V3(0, 0, Ease(swtch["Lever"].Turn.Z, now.Closed ? 0 : 45, 14, dt == 0 ? 1 : dt));
            note.Text = Exploring ? "" : (changed ? "After: " : "Change: ") + change; note.Visible = note.Text != "";
            burnt.Visible = now.Broken; burnt.At = lamps[now.Bulbs - 1].Prop.At + new V3(0, 1.15, 0);
            for (int i = 0; i < 3; i++) { shine[i] = Ease(shine[i], 0.62 * Math.Pow(now.Bright(i), 0.6), 9, dt == 0 ? 1 : dt); Shine(lamps[i], shine[i]); }
            Scene.Dots.Clear(); const double k = 2.6; double I = now.Current; Move(into, I * k, dt); Move(back, I * k, dt);
            for (int i = 0; i < now.Bulbs; i++)
            {
                Move(rows[i], now.In(i) * k, dt); if (!now.Parallel || i >= now.Bulbs - 1) continue;
                double beyond = Enumerable.Range(i + 1, now.Bulbs - i - 1).Sum(now.In); Move(rights[i], beyond * k, dt); Move(lefts[i], beyond * k, dt);
            }
        }

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose Investigate to record readings."; return null; }
            if (!now.Closed) { Message = "Close the switch first."; return null; }
            string how = now.Bulbs == 1 ? "One bulb" : now.Parallel ? "Parallel" : "Series";
            if (Table.Rows.Any(r => r[0].Text == how && r[1].Number == now.Bulbs && r[2].Number == now.Cells)) { Message = "You already have this circuit. Change one thing."; return null; }
            Message = "Recorded. Now change only one thing, and compare the two rows.";
            return new Cell[] { how, (double)now.Bulbs, (double)now.Cells, ammeter.Shown, Word(now.Bright(0)) };
        }

        public override Graph Graph()
        {
            if (Table.Rows.Count < 2) return null; var g = new Graph { Title = "Current against number of bulbs, with one cell", X = "Number of bulbs", Y = "Current (A)", MinX = 0, MinY = 0, MaxX = 4 };
            foreach (var (name, colour) in new[] { ("Series", "2563EB"), ("Parallel", "DC2626") })
            {
                var p = Table.Rows.Where(r => r[2].Number == 1 && (r[0].Text == name || r[0].Text == "One bulb")).Select(r => (r[1].Number, r[3].Number)).OrderBy(q => q.Item1).ToList();
                if (p.Count > 0) g.Series.Add(new Series { Name = name, Colour = colour, Points = p });
            }
            return g.Series.Count == 0 ? null : g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The variable you change", Marks = 1, Ask = "You investigate how the number of bulbs in series changes their brightness. What is the independent variable?",
                Options = new[] { "The number of bulbs", "The brightness of the bulbs", "The number of cells" }, Why = "The independent variable is the one that you change. The brightness is the dependent variable: you look to see what it does.",
                Slips = { new Slip { Option = 1, Code = "variables-swapped", Help = "That is what you look at." } }
            });
            Questions.Add(new Question
            {
                Concept = "A fair test", Marks = 2, Ask = "Which TWO things must stay the same in this investigation?",
                Options = new[] { "The number of cells", "The kind of bulb", "The number of bulbs", "The brightness of the bulbs" }, Rights = new[] { 0, 1 }, Why = "If you also change the cells or the kind of bulb, you can't say which change made the difference.",
                Slips = { new Slip { Option = 2, Code = "independent-controlled", Help = "You change the number of bulbs on purpose." }, new Slip { Option = 3, Code = "dependent-controlled", Help = "The brightness is what you look at." } }
            });
            Questions.Add(new Question
            {
                Concept = "The conclusion", Marks = 2, Ask = "Which conclusion fits your rows for bulbs in series?",
                Options = new[] { "The more bulbs in series, the dimmer each bulb is", "The more bulbs in series, the brighter each bulb is", "The bulbs are dim", "The number of bulbs makes no difference" }, Why = "A conclusion names both variables and says how one changes when the other changes.",
                Slips = { new Slip { Option = 2, Code = "observation-only", Help = "That is only what you saw. Link it to the number of bulbs." }, new Slip { Option = 1, Code = "trend-reversed", Help = "Compare your rows again." } }
            });
            Questions.Add(new Question
            {
                Concept = "Current in series", Marks = 2, Ask = "Three identical bulbs are in series. Which bulb is the brightest?",
                Options = new[] { "They are equally bright, because the same current goes through all of them", "The bulb nearest the positive terminal, because it gets the current first", "The bulb nearest the negative terminal", "The bulb in the middle" }, Why = "Bulbs do not use up current. The same current goes through each part of a series circuit.",
                Slips = { new Slip { Option = 1, Code = "current-used-up", Help = "Does a bulb use up current? Look at the yellow dots before and after a bulb." } }
            });
            Questions.Add(new Question
            {
                Concept = "More bulbs in parallel", Marks = 2, Ask = "Another bulb is added in parallel. Why does the ammeter reading increase?",
                Options = new[] { "There is one more path, so the total resistance decreases", "There is one more bulb, so the total resistance increases", "The cells become stronger", "The new bulb makes its own current" }, Why = "More paths make it easier for the charge to flow. A smaller resistance gives a larger current.",
                Slips = { new Slip { Option = 1, Code = "parallel-adds", Help = "That is what happens in series." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lights at home", Marks = 2, Ask = "Give TWO reasons why the lights in a house are connected in parallel.",
                Options = new[] { "If one light burns out, the others stay on", "Each light can have its own switch", "It uses only one path", "It makes every light dimmer" }, Rights = new[] { 0, 1 }, Why = "Each light has its own path, so it works by itself and gets the full push of the supply."
            });
        }
    }

    static class Grade8Paths
    {
        /// <summary>A straight path between two points.</summary>
        public static IEnumerable<V3> To(this V3 a, V3 b) => new[] { a, b };
    }
}
