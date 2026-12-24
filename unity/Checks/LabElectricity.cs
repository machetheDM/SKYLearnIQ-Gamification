using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static readonly int[] ElectricSeeds = { 1, 2, 3, 4, 5, 6, 7, 8 };

    public static IEnumerable<(string, Action)> Electricity()
    {
        yield return ("internal-resistance: quick readings give the battery's emf and internal resistance", () =>
        {
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("internal-resistance", seed);
                double emf = Amount(b, "Voltmeter");            // no current yet, so this is the emf
                foreach (double s in new[] { 100, 60, 40, 25, 15, 10 }) b.Set("slider", s).Press("switch").Wait(3).Record().Press("switch").Wait(8);
                double r = b.Q("Internal resistance").Answer();
                Close(b.Q("emf from the graph").Answer(), emf, 0.05, "emf");
                Is(r > 0.75 && r < 1.65, "internal resistance " + r);
                Close(r * 10, Math.Round(r * 10), 0.5, "internal resistance");
                foreach (var row in b.E.Table.Rows) Close(emf - row[0].Number * r, row[1].Number, 0.06, "the point lies on the line");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("internal-resistance: a switch left closed makes the readings drift, and rest brings them back", () =>
        {
            var b = new Bench("internal-resistance"); b.Set("slider", 5).Press("switch").Wait(1); double first = Amount(b, "Voltmeter");
            b.Wait(40); Is(Amount(b, "Voltmeter") < first - 0.3 && b.E.Message.Contains("drift"), "drift from " + first + " to " + Amount(b, "Voltmeter"));
            b.Press("switch").Wait(90).Press("switch").Wait(0.5); Close(Amount(b, "Voltmeter"), first, 0.06, "after a rest");
            b = new Bench("internal-resistance"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "no reading with the switch open");
        });
        yield return ("series-parallel: measured and calculated resistance agree, and the parts add up", () =>
        {
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("series-parallel", seed);
                b.Set("supply", 6).Pick("network", "Series–parallel").Wait(1).Record();
                double v = Last(b, 2), i = Last(b, 3);
                b.Pick("place", "R₁").Wait(1).Record(); double v1 = Last(b, 2);
                b.Pick("place", "R₂").Wait(1).Record(); double v2 = Last(b, 2);
                b.Pick("place", "R₃").Wait(1).Record(); Close(Last(b, 2), v2, 0.03, "the same potential difference across parallel resistors");
                Close(v1 + v2, v, 0.05, "potential differences add up"); Close(Last(b, 3), i, 0.02, "the voltmeter does not change the current");
                double made = b.Q("Equivalent resistance").Answer(), found = b.Q("Measured resistance").Answer();
                Close(found, v / i, 1e-9, "uses the learner's readings"); Close(found, made, made * 0.04, "measured resistance");
                b.Pick("place", "Whole network").Pick("network", "Series").Wait(1); double series = Amount(b, "Ammeter");
                b.Pick("network", "Parallel").Set("supply", 3).Wait(1); Is(Amount(b, "Ammeter") > i / 2 && i > series, "parallel takes the largest current and series the smallest");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            var trip = new Bench("series-parallel"); trip.Pick("network", "Parallel").Set("supply", 12).Wait(1);
            Is(Amount(trip, "Ammeter") == 0 && trip.E.Message.Contains("switched itself off"), "the supply protects itself");
        });
        yield return ("emf-terminal-pd: more lamps give more current, more lost volts and dimmer lamps", () =>
        {
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("emf-terminal-pd", seed); b.Wait(1).Record(); double emf = Last(b, 2), bright = 2; Close(Last(b, 1), 0, 0, "no current");
                for (int n = 1; n <= 3; n++)
                {
                    b.Press("lamp" + n).Wait(2).Record();
                    double now = b.E.Scene.Props.First(p => p.Model.Name == "Lamp")["Filament"].Glow;
                    Is(Last(b, 1) > b.E.Table.Rows[n - 1][1].Number && Last(b, 2) < b.E.Table.Rows[n - 1][2].Number - 0.2, "current rises and potential difference falls");
                    Is(now < bright - 0.1 && now > 0.1, $"lamp 1 is visibly dimmer: {bright} to {now}"); bright = now;
                }
                double r = b.Q("Internal resistance").Answer();
                foreach (var row in b.E.Table.Rows) Close(emf - row[1].Number * r, row[2].Number, 0.05, "emf = V + Ir");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("ohms-law-lamp: the resistor keeps its resistance and the lamp does not", () =>
        {
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("ohms-law-lamp", seed);
                foreach (string part in new[] { "Resistor", "Filament lamp" })
                {
                    if (part != "Resistor") b.Pick("part", part);
                    foreach (double v in new[] { 1.0, 2, 3.5, 5, 6 }) b.Set("supply", v).Wait(1.5).Record();
                    var ratios = b.E.Table.Rows.Where(r => r[0].Text == part).Select(r => r[1].Number / r[2].Number).ToList();
                    if (part == "Resistor") Is(ratios.Max() / ratios.Min() < 1.06, "V ÷ I is constant"); else for (int i = 1; i < 5; i++) Is(ratios[i] > ratios[i - 1] * 1.08, "V ÷ I rises for the lamp");
                }
                double answer = b.Q("Resistance from a graph").Answer(); Close(answer * 2, Math.Round(answer * 2), 0.3, "resistance " + answer);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("electromagnetic-induction: Faraday's law holds and the needle follows the change of flux", () =>
        {
            double Run(Bench b) { b.Press("move").Wait(0.1).Until(() => b.E.Controls.First(c => c.Id == "move").Enabled()).Record(); return Last(b, 5); }
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("electromagnetic-induction", seed);
                double In = Run(b), Out = Run(b); Is(In > 0, "north in is positive"); Close(Out, -In, Math.Abs(In) * 0.06, "out is the opposite of in");
                b.Set("speed", 0.3); Close(Run(b), In / 2, In * 0.05, "half the speed gives half the emf"); Run(b); b.Set("speed", 0.6);
                b.Pick("change", "Number of turns").Pick("turns", "600"); Close(Run(b), In * 1.5, In * 0.08, "turns"); Run(b); b.Pick("turns", "400");
                b.Pick("change", "Strength of magnet").Pick("magnets", "Two"); Close(Run(b), In * 2, In * 0.1, "two magnets"); Run(b); b.Pick("magnets", "One");
                b.Pick("change", "Pole").Pick("facing", "South"); Close(Run(b), -In, In * 0.06, "south in"); Close(Run(b), In, In * 0.06, "south out");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            var n = new Bench("electromagnetic-induction"); double Needle() => n.E.Scene.Props.First(p => p.Model.Name == "Galvanometer")["Needle"].Turn.Z;
            n.Press("move").Wait(1.8); Is(Needle() < -4, "the needle goes to the right: " + Needle()); n.Wait(6); Close(Needle(), 0, 0.1, "the needle rests while the magnet is still inside");
        });
        yield return ("dc-motor: the force follows the left-hand rule and keeps the coil turning one way", () =>
        {
            var b = new Bench("dc-motor"); var coil = b.E.Scene.Props.First(p => p.Model.Name == "Armature");
            double Turned(double seconds)
            {
                double sum = 0, last = coil.Turn.Z;
                for (double t = 0; t < seconds; t += 0.02) { b.Wait(0.02); double d = coil.Turn.Z - last; if (d > 180) d -= 360; if (d < -180) d += 360; sum += d; last = coil.Turn.Z; }
                return sum;
            }
            Close(Turned(2), 0, 1e-9, "no current, no motion");
            b.Pick("pace", "Slow").Set("amps", 2).Wait(3); double forward = Turned(4); Is(forward > 300, "current away from the viewer on the left turns the coil anticlockwise: " + forward);
            b.Press("reverse").Wait(5); Is(Turned(4) < -300, "reversed"); b.Press("reverse").Pick("magnet", "Strong").Wait(5); Is(Turned(4) > forward * 1.3, "stronger magnets turn it faster");
            b.Set("amps", 0).Wait(8); Close(Turned(1), 0, 1, "it stops");
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("ac-dc-generator: slip rings give AC, the split ring gives DC, and speed raises both height and frequency", () =>
        {
            (double low, double high, int crossings) Watch(Bench b, double seconds)
            {
                double low = 0, high = 0, last = 0; int n = 0;
                for (double t = 0; t < seconds; t += 0.02) { b.Wait(0.02); double v = Amount(b, "emf"); low = Math.Min(low, v); high = Math.Max(high, v); if (v * last < 0) n++; if (v != 0) last = v; }
                return (low, high, n);
            }
            var g = new Bench("ac-dc-generator"); g.Wait(3); var slow = Watch(g, 8); Close(slow.high, -slow.low, 0.02, "AC is symmetrical"); Close(slow.high, 50 * 0.1 * 0.034 * Math.PI, 0.02, "greatest emf = NBAω"); Is(Math.Abs(slow.crossings - 8) <= 1, "two changes of sign each turn: " + slow.crossings);
            g.Set("hand", 1).Wait(3); var fast = Watch(g, 8); Close(fast.high, 2 * slow.high, 0.03, "twice the speed, twice the emf"); Is(Math.Abs(fast.crossings - 16) <= 1, "twice the frequency");
            g.Pick("rings", "Split ring").Wait(1); var dc = Watch(g, 8); Is(dc.low == 0 && dc.crossings == 0, "DC never changes sign"); Close(dc.high, fast.high, 0.02, "the same height");
            // The emf is zero with the coil upright and greatest when it is flat.
            g = new Bench("ac-dc-generator"); g.Set("hand", 0.25).Wait(2).Until(() => Math.Abs(Amount(g, "Coil has turned") - 90) < 2); double flat = Amount(g, "emf"); g.Until(() => Math.Abs(Amount(g, "Coil has turned") - 180) < 2);
            Close(flat, 0.267, 0.01, "flat"); Close(Amount(g, "emf"), 0, 0.02, "upright"); g.Press("freeze"); double turned = Amount(g, "Coil has turned"); g.Wait(2); Is(Amount(g, "Coil has turned") == turned, "frozen");
            Is(g.AnswerAll() == g.E.Total, "full marks");
        });
        yield return ("ac-rms: the matching DC voltage is the maximum divided by root two", () =>
        {
            foreach (int seed in ElectricSeeds)
            {
                var b = new Bench("ac-rms", seed);
                foreach (double s in new[] { 1, 2, 4, 6 })
                {
                    b.Pick("source", "AC").Set("ac", s).Wait(2); double want = Amount(b, "Light on AC"); b.Pick("source", "DC").Set("dc", 0);
                    for (double v = 0.1; v <= 12 && Amount(b, "Light now") < want; v += 0.1) { b.Set("dc", v).Wait(0.1); }
                    b.Record();
                }
                Close(b.Q("Ratio from your results").Answer(), Math.Sqrt(0.5), 0.02, "ratio"); Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("power-to-the-home: ten times the voltage cuts the loss a hundred times", () =>
        {
            var b = new Bench("power-to-the-home"); b.Set("homes", 5000).Pick("volts", "11 kV").Wait(1); Close(Amount(b, "Line current"), 909, 1, "P = VI"); Is(b.Read("Lost as heat").StartsWith("3,31 MW"), b.Read("Lost as heat"));
            double before = Amount(b, "In the homes"); b.Pick("volts", "132 kV").Wait(1); Is(b.Read("Lost as heat").StartsWith("23 kW"), b.Read("Lost as heat")); Is(Amount(b, "In the homes") > before + 50, "the homes get more");
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("circuits: electricity scenes are light enough for cheap phones", () =>
        {
            foreach (var make in ElectricityLab.All)
            {
                var e = make(); e.Start(1); int dots = 0;
                foreach (var c in e.Controls.ToList()) { if (c is LabSlider s) s.Set(s.Max); if (c is LabChoice h) h.Set(h.Options.Length - 1); if (c is LabButton b) b.Press(); for (int i = 0; i < 200; i++) { e.Step(0.02); dots = Math.Max(dots, e.Scene.AllDots.Count); } }
                int parts = e.Scene.Props.Count + e.Scene.Shapes.Count, triangles = e.Scene.Shapes.Sum(s => s.Triangles.Length / 3);
                Is(parts <= 150 && dots <= 400 && triangles <= 25000, $"{e.Id}: {parts} parts, {dots} dots, {triangles} triangles in shapes");
            }
        });
        yield return ("circuits: every lead ends on a terminal", () =>
        {
            foreach (string id in new[] { "internal-resistance", "series-parallel", "emf-terminal-pd", "ohms-law-lamp", "electromagnetic-induction", "dc-motor", "ac-dc-generator", "ac-rms" })
            {
                var e = Catalogue.Open(id, 1); e.Step(0.02);
                foreach (var c in e.Controls.OfType<LabChoice>().ToList()) for (int i = 0; i < c.Options.Length; i++)
                    {
                        if (c.Visible() && c.Enabled()) c.Set(i); e.Step(0.02);
                        var posts = e.Scene.Props.Where(p => p.Visible).SelectMany(p => p.Model.Anchors.Keys.Select(p.Anchor)).ToList();
                        // Leads are the bench shapes in lead colours. Their two plugs are the last 36 points, 9 round each ring.
                        foreach (var s in e.Scene.Shapes.Where(s => s.Visible && s.Parent == null && !s.Bright && new[] { "DC2626", "1F2937", "2563EB", "059669" }.Contains(s.Colour)))
                            for (int plug = 0; plug < 2; plug++)
                            {
                                int from = s.Points.Length - 3 * (36 - 18 * plug); var at = V3.Zero;
                                for (int k = 0; k < 9; k++) at += new V3(s.Points[from + k * 3], s.Points[from + k * 3 + 1], s.Points[from + k * 3 + 2]) * (1.0 / 9);
                                Is(posts.Any(p => (p - at).Length < 0.03), $"{id}, {c.Picked}: the lead {s.Id} ends in the air at {at.X:0.00}, {at.Y:0.00}, {at.Z:0.00}");
                            }
                    }
            }
        });
    }
    static double Last(Bench b, int column) => b.E.Table.Rows[b.E.Table.Rows.Count - 1][column].Number;
    /// <summary>The number at the start of a reading.</summary>
    static double Amount(Bench b, string name)
    {
        var s = b.Read(name).Replace("\u00a0", ""); int n = 0; while (n < s.Length && (char.IsDigit(s[n]) || s[n] == ',' || s[n] == '−')) n++;
        Is(Question.Read(s.Substring(0, n), out double v), $"{name} reads {s}"); return v;
    }
}
