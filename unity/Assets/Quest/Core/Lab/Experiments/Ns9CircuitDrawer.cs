using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, series and parallel circuits: draw the circuit diagram of a real circuit. The papers show a picture of cells, bulbs, a
    /// switch and meters and ask for the diagram, with a mark for each part and its place (see docs/natural-sciences-grade-9-plan.md).
    /// The learner builds the diagram part by part. Check marks it as a marking guideline does and says which part to look at again.
    /// </summary>
    public class Ns9CircuitDrawer : Ns9CircuitBench
    {
        public static readonly string[] CellsOf = { "No cells yet", "1 cell", "2 cells", "3 cells" }, SwitchOf = { "No switch yet", "Open", "Closed" };
        public static readonly string[] BulbsOf = { "No bulbs yet", "1 bulb", "2 in series", "3 in series", "2 in parallel", "3 in parallel" };
        public static readonly string[] AmmeterOf = { "No ammeter yet", "In the path of the current", "Across the cells" }, VoltmeterOf = { "No voltmeter yet", "Across the cells", "Across bulb 1", "In the path of the current" };
        readonly LabChoice[] parts = new LabChoice[5]; bool acrossBulb, done; int drawn, checks; string inked = "";
        V3 at; Shape ink, sheet, edge; readonly List<Sign> letters = new List<Sign>(); int lettersUsed;

        public override string Id => "ns9-circuit-drawer";
        public override string Title => "Draw the circuit you see";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Look at a real circuit on the bench and draw its circuit diagram with the right symbols, each part in its right place.";
        public override string[] Method => new[]
        {
            "Look at the bench. Count the cells and the bulbs, and look at the switch.",
            "Choose each part. It appears on the diagram behind the bench.",
            "Follow the wires of the two meters to see where each one belongs.",
            "Check your diagram. When all five parts are right, draw another circuit."
        };
        public override string[] Safety => new[] { "Draw the diagram before you build a circuit, and build with the switch open." };
        public override string Model => "The symbols are the ones in CAPS. In a diagram the wires are straight lines, and only the way that the parts are joined counts. " + DotsShow;

        /// <summary>The right choices: cells, switch, bulbs, ammeter and voltmeter.</summary>
        public int[] Answers() => new[] { now.Cells, now.Closed ? 2 : 1, now.Bulbs == 1 ? 1 : (now.Parallel ? 2 : 0) + now.Bulbs, 1, acrossBulb ? 2 : 1 };
        public bool Solved => done;

        protected override void Build()
        {
            PutOut(); at = new V3(0, 3.95, 3.3);
            edge = Scene.Shape("334155", 1, true).Panel(7.5, 3.5); edge.At = at + new V3(0, 0, 0.02); sheet = Scene.Shape("FFFFFF", 1, true).Panel(7.36, 3.36); sheet.At = at;
            ink = Scene.Shape("0F172A", 1, true); ink.At = at + new V3(0, 0, -0.03);
            string[] asks = { "Cells", "Switch", "Bulbs", "Ammeter", "Voltmeter" }; var options = new[] { CellsOf, SwitchOf, BulbsOf, AmmeterOf, VoltmeterOf };
            for (int i = 0; i < 5; i++) { parts[i] = Choice("part" + i, asks[i], options[i], Draw); parts[i].Enabled = () => !done; }
            Button("check", "Check my diagram", Check, true).Visible = () => !done; Button("new", "Another circuit", New, true).Visible = () => done;
            New(); Ask();
        }

        void New()
        {
            State s; do { s = new State { Cells = Random.Next(1, 4), Bulbs = Random.Next(1, 4), Parallel = Random.Next(2) == 0, Closed = Random.Next(3) > 0 }; if (s.Bulbs == 1) s.Parallel = false; } while (s.Cells == now.Cells && s.Bulbs == now.Bulbs || s.Parallel && s.Cells == 3);
            acrossBulb = Random.Next(2) == 0; done = false; checks = 0; foreach (var p in parts) p.Index = 0; Connect(s, false, acrossBulb); ReadNow(); inked = ""; Draw();
            Message = "Draw this circuit. Start with the cells: how many are there?";
        }

        void Check()
        {
            var want = Answers(); int right = Enumerable.Range(0, 5).Count(i => parts[i].Index == want[i]), bad = Enumerable.Range(0, 5).FirstOrDefault(i => parts[i].Index != want[i]); checks++;
            if (right == 5) { done = true; drawn++; Message = "5 out of 5. " + (drawn > 1 ? $"That makes {drawn} diagrams. " : "") + (checks == 1 ? "Right the first time." : $"Right after {checks} checks.") + " Every symbol is in its place."; return; }
            Message = $"{right} out of 5. " + (parts[bad].Index == 0 ? "Something is still missing: " + parts[bad].Label.ToLowerInvariant() + "." : Help(bad, parts[bad].Index, want[bad]));
        }

        public static string Help(int part, int chosen, int want)
        {
            if (part == 0) return "Count the cells on the bench again. Each cell is one long line and one short line.";
            if (part == 1) return want == 1 ? "Look at the lever of the switch. It is up, so there is a gap: the switch is open." : "Look at the lever of the switch. It is down, so the path is complete: the switch is closed.";
            if (part == 2) return chosen >= 4 != want >= 4 && want > 1 ? (want >= 4 ? "Follow the current. It splits, and each bulb has its own path. That is parallel." : "Follow the current. There is only one path, and it goes through every bulb. That is series.") : "Count the bulbs on the bench again.";
            if (part == 3) return "An ammeter measures the current that goes through it. So it must be in the path, in series.";
            return chosen == 3 ? "A voltmeter compares two points. So it goes across a part, in parallel with it." : "Follow the two blue wires of the voltmeter. Which part do they join on to?";
        }

        // ---- the diagram
        void Draw()
        {
            string key = string.Join(",", parts.Select(p => p.Index)); if (key == inked) return; inked = key; lettersUsed = 0; foreach (var s in letters) s.Visible = false;
            var l = new List<(V3, V3)>(); void Line(double a, double b, double c, double d) => l.Add((new V3(a, b, 0), new V3(c, d, 0)));
            void Circle(double x, double y, double r) { const int n = 24; for (int i = 0; i < n; i++) { double a = 2 * Math.PI * i / n, b = 2 * Math.PI * (i + 1) / n; Line(x + r * Math.Cos(a), y + r * Math.Sin(a), x + r * Math.Cos(b), y + r * Math.Sin(b)); } }
            void Letter(string t, double x, double y) { if (lettersUsed == letters.Count) { var n = Scene.Label("", 0, 0, 0, 0.27); n.Floats = false; letters.Add(n); } var s = letters[lettersUsed++]; s.Text = t; s.At = at + new V3(x, y, -0.06); s.Visible = true; }
            void Bulb(double x, double y) { const double r = 0.22, k = 0.155; Circle(x, y, r); Line(x - k, y - k, x + k, y + k); Line(x - k, y + k, x + k, y - k); }
            void Meter(string t, double x, double y) { Circle(x, y, 0.25); Letter(t, x, y - 0.01); }
            const double top = 0.85, low = -0.6, left = -2.7, right = 2.7;
            int cells = parts[0].Index, sw = parts[1].Index, bulbs = parts[2].Index, am = parts[3].Index, vo = parts[4].Index; var gaps = new List<(double from, double to)>();
            // the top wire: cells on the left, the switch on the right
            double c0 = -1.5, cw = cells == 0 ? 0 : 0.14 + 0.32 * (cells - 1); if (cells > 0) { for (int i = 0; i < cells; i++) { double x = c0 - cw / 2 + 0.32 * i; Line(x, top - 0.28, x, top + 0.28); Line(x + 0.14, top - 0.13, x + 0.14, top + 0.13); if (i < cells - 1) Line(x + 0.14, top, x + 0.32, top); } gaps.Add((c0 - cw / 2, c0 + cw / 2)); }
            if (sw > 0) { gaps.Add((1.0, 1.7)); Line(1.0, top, sw == 1 ? 1.58 : 1.7, sw == 1 ? top + 0.38 : top); Circle(1.0, top, 0.045); Circle(1.7, top, 0.045); }
            if (vo == 3) { gaps.Add((-0.35, 0.15)); Meter("V", -0.1, top); }
            Gapped(left, right, top, gaps);
            // the left and right wires. The ammeter stands in the left one, next to the cells
            if (am == 1) { Meter("A", left, 0.12); Line(left, top, left, 0.37); Line(left, -0.13, left, low); } else Line(left, top, left, low);
            Line(right, top, right, low);
            void Across(string t, double x, double wide, double y, double up) { Line(x - wide, y, x - wide, y + up); Line(x + wide, y, x + wide, y + up); Line(x - wide, y + up, x - 0.25, y + up); Line(x + 0.25, y + up, x + wide, y + up); Meter(t, x, y + up); }
            if (vo == 1) Across("V", c0, 0.72, top, 0.5); if (am == 2) Across("A", c0, 0.9, top, -0.62);
            // the bulbs in the bottom wire, or on paths under each other
            bool par = bulbs >= 4; int n2 = par ? bulbs - 2 : bulbs; var under = new List<(double, double)>(); double x1 = 0;
            if (par) { for (int i = 0; i < n2; i++) { double y = low - 0.5 * i + 0.25; Gapped(-1.1, 1.1, y, new List<(double, double)> { (-0.22, 0.22) }); Bulb(0, y); } Line(-1.1, low + 0.25, -1.1, low + 0.25 - 0.5 * (n2 - 1)); Line(1.1, low + 0.25, 1.1, low + 0.25 - 0.5 * (n2 - 1)); Line(left, low, -1.1, low); Line(1.1, low, right, low); }
            else { for (int i = 0; i < n2; i++) { double x = ((n2 - 1) / 2.0 - i) * 1.35; if (i == 0) x1 = x; under.Add((x - 0.22, x + 0.22)); Bulb(x, low); } Gapped(left, right, low, under); }
            if (vo == 2) { if (par) Across("V", 0, 0.62, low + 0.25, 0.55); else Across("V", x1, 0.5, low, 0.58); }
            ink.Strips(l, 0.045, new V3(0, 0, -1));
            void Gapped(double from, double to, double y, List<(double from, double to)> holes) { double x = from; foreach (var g in holes.OrderBy(g => g.from)) { Line(x, y, g.from, y); x = g.to; } Line(x, y, to, y); }
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 2.1 : 1.95, 0.6, phone ? 14.6 : 15, 0, 22); Run(dt);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Symbols", 3, "What does each symbol in a circuit diagram stand for?", "A cell is a long and a short line. A bulb is a circle with a cross. A resistor is a rectangle, and a meter is a circle with its letter.",
                new[] { "Symbol", "Part" }, new[] { "A circle with a cross in it | [0]", "One long line and one short line | [1]", "A rectangle | [2]" },
                Ns9Ask.Gap("The cross stands for the wire that glows.", "a bulb", "an ammeter", "a cell"), Ns9Ask.Gap("The long line is the positive side.", "a cell", "a switch", "a resistor"), Ns9Ask.Gap("It limits the current.", "a resistor", "a voltmeter", "a bulb")));
            Questions.Add(Ns9Ask.Pick("Connecting an ammeter", 1, "How must an ammeter be connected, to measure the current through a bulb?", "All the current that it measures must go through it.",
                "In series with the bulb", ("In parallel with the bulb", "meters-swapped", "Then the current that goes through the ammeter is not the current of the bulb."), ("In parallel with the cells", "meters-swapped", "An ammeter across the cells gives the current an easy path. The wires get hot.")));
            Questions.Add(Ns9Ask.Pick("Connecting a voltmeter", 1, "How must a voltmeter be connected, to measure the potential difference across a bulb?", "A voltmeter compares the two ends of the bulb.",
                "In parallel with the bulb", ("In series with the bulb", "meters-swapped", "A voltmeter lets almost no current through, so the bulb would go off."), ("Next to the switch, in the same path", "meters-swapped", "That is in series. A voltmeter needs the two ends of the bulb.")));
            Questions.Add(Ns9Ask.Pick("Series or parallel", 2, "A current leaves the cells, splits, goes through two bulbs and joins again. How are the bulbs connected, and how do you know?", "More than one path means parallel. One path means series.",
                "In parallel, because there is more than one path for the current", ("In series, because both bulbs are on", "path-count", "Bulbs can be on in both kinds of circuit. Count the paths."), ("In series, because the current joins again", "path-count", "The current splits first. In a series circuit it never splits."), ("In parallel, because there are two bulbs", "path-count", "Two bulbs can also be in series. Count the paths, not the bulbs.")));
        }
    }
}
