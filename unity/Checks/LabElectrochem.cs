using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string Colour(Bench b, string model, string part, int which = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(which)[part].Colour;
    static V3 Stretch(Bench b, string model, string part, int which = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(which)[part].Scale;
    static double Shown(Bench b, string reading) { Question.Read(new string(b.Read(reading).TakeWhile(c => char.IsDigit(c) || " \u00a0,−".Contains(c)).ToArray()), out double v); return v; }
    static int Channel(string colour, int i) => Convert.ToInt32(colour.Substring(i * 2, 2), 16);

    /// <summary>How far dots of one colour move in a short time. Dots that jump back to their start are left out.</summary>
    static V3 Drift(Bench b, string colour, Func<Dot, bool> where = null)
    {
        var before = b.E.Scene.Dots.ToList(); b.Wait(0.02); var after = b.E.Scene.Dots.ToList();
        var steps = before.Zip(after, (p, q) => (p, q)).Where(x => x.p.Colour == colour && (where == null || where(x.p)) && (x.q.At - x.p.At).Length < 0.25).Select(x => x.q.At - x.p.At).ToList();
        Is(steps.Count > 2, $"{b.E.Id}: no moving dots of colour {colour}");
        return steps.Aggregate(V3.Zero, (s, v) => s + v) * (1.0 / steps.Count);
    }

    /// <summary>
    /// The supply stands behind the cell, so electrons go back (+z) in the red lead, from the anode to the supply, and forward
    /// in the black lead, to the cathode. The red lead's dots come first, and it must end at the anode.
    /// </summary>
    static void ElectronsLeaveTheAnode(Bench b, bool anodeOnLeft = true)
    {
        List<V3> Electrons() => b.E.Scene.Dots.Where(d => d.Colour == "FFD400").Select(d => d.At).ToList();
        var before = Electrons(); b.Wait(0.02); var after = Electrons(); int half = before.Count / 2;
        Is(half > 2 && after.Count == before.Count, b.E.Id + ": both leads carry electrons");
        for (int lead = 0; lead < 2; lead++)
        {
            var steps = Enumerable.Range(lead * half, half).Select(i => after[i] - before[i]).Where(v => v.Length < 0.2).ToList();
            Is(steps.Count > 1 && (lead == 0 ? steps.Average(v => v.Z) > 0 : steps.Average(v => v.Z) < 0), $"{b.E.Id}: electrons go the wrong way in the {(lead == 0 ? "red" : "black")} lead");
        }
        double anode = before.Take(half).OrderBy(v => v.Z).First().X, cathode = before.Skip(half).OrderBy(v => v.Z).First().X;
        Is(anode < cathode == anodeOnLeft, $"{b.E.Id}: the red lead goes to the wrong electrode");
    }

    public static IEnumerable<(string, Action)> Electrochem()
    {
        yield return ("galvanic-cell: the right emf, the unknown metal and full marks", () =>
        {
            var potentials = new Dictionary<string, double> { ["Mg"] = -2.36, ["Zn"] = -0.76, ["Fe"] = -0.44, ["Pb"] = -0.13, ["Cu"] = 0.34, ["Ag"] = 0.80 };
            var found = new HashSet<double>();
            for (int seed = 1; seed <= 9; seed++)
            {
                var b = new Bench("galvanic-cell", seed);
                b.Pick("lead", "Left").Wait(2); Is(Shown(b, "Voltmeter") == 0, "no bridge, no reading");
                b.E.Record(); Is(b.E.Table.Rows.Count == 0, "zero is not recorded");
                b.Pick("bridge", "KNO₃").Wait(2); Close(Shown(b, "Voltmeter"), -1.10, 0.021, "leads the wrong way round");
                b.Pick("lead", "Right").Wait(2); Close(Shown(b, "Voltmeter"), 1.10, 0.021, "zinc-copper"); b.Record();
                b.Press("more").Pick("right", "Ag").Wait(2).Record(); Close(b.E.Table.Rows[1][4].Number, 1.56, 0.021, "zinc-silver");
                b.Pick("left", "Fe").Pick("right", "Pb").Wait(2).Record(); b.Pick("left", "Pb").Pick("right", "Cu").Wait(2).Record();
                Is(!b.E.QuestionsOpen, "the unknown metal is needed first");
                b.Pick(seed % 2 == 0 ? "left" : "right", "X").Pick(seed % 2 == 0 ? "right" : "left", seed % 3 == 0 ? "Cu" : seed % 3 == 1 ? "Zn" : "Ag").Wait(2).Record();
                Is(b.E.QuestionsOpen, "questions open");
                double x = b.Q("The unknown metal").Answer(), nearest = new[] { -0.40, -0.27, -0.14 }.OrderBy(v => Math.Abs(v - x)).First();
                Close(x, nearest, 0.021, "potential of X"); found.Add(nearest);
                foreach (var r in b.E.Table.Rows.Where(r => r[0].Text != "X" && r[1].Text != "X")) Close(r[4].Number, potentials[r[1].Text] - potentials[r[0].Text], 0.021, "emf from the table");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            Is(found.Count == 3, "each unknown metal turns up");
        });
        yield return ("galvanic-cell: what the learner sees while the motor runs", () =>
        {
            var b = new Bench("galvanic-cell"); b.Pick("bridge", "KNO₃").Pick("lead", "Right").Wait(2); double first = Shown(b, "Voltmeter");
            Is(!b.E.Controls.First(c => c.Id == "more").Enabled(), "record before trying other metals");
            var jar = b.E.Scene.Props.Where(p => p.Model.Name == "CellBeaker").ToList(); double blue = jar[1].Liquid.Alpha;
            b.Press("motor").Wait(1); Is(Shown(b, "Voltmeter") < first * 0.8, "the reading drops under load");
            Is(Drift(b, "FFD400").X > 0, "electrons go from zinc to copper");
            Is(Drift(b, "9333EA").X > 0 && Drift(b, "EA580C").X < 0, "K⁺ goes to the copper side and NO₃⁻ to the zinc side");
            b.Wait(25);
            Is(Stretch(b, "MetalStrip", "Dipped", 0).Z < 0.9 && Stretch(b, "MetalStrip", "Dipped", 1).Z > 0.99, "only zinc gets thinner");
            Is(Stretch(b, "MetalStrip", "Coat", 1).Z > 1.1, "copper grows"); Is(jar[1].Liquid.Alpha < blue - 0.15, "the blue fades");
            b.Until(() => !b.E.Controls.First(c => c.Id == "motor").Enabled()).Wait(3); double last = Shown(b, "Voltmeter");
            Is(last < first - 0.02 && last > first - 0.08, $"the emf falls a little: {first} to {last}");
        });
        yield return ("galvanic-cell: electrons turn round when the metals are swapped, and chloride spoils a silver half-cell", () =>
        {
            var b = new Bench("galvanic-cell"); b.Pick("bridge", "KNO₃").Pick("lead", "Right").Wait(1).Record().Press("more").Pick("left", "Ag").Pick("right", "Zn").Wait(2);
            Is(Shown(b, "Voltmeter") < -1.5, "silver is the positive side"); Is(Drift(b, "9333EA").X < 0, "K⁺ now goes left");
            double clean = Shown(b, "Voltmeter"); b.Pick("bridge", "KCl").Wait(14);
            Is(Shown(b, "Voltmeter") > clean + 0.02 && b.E.Message.Contains("white solid"), "silver chloride: " + b.E.Message);
            Is(b.E.Scene.AllDots.Any(d => d.Colour == "FFFFFF"), "the solid can be seen");
            b.Pick("bridge", "KNO₃").Pick("left", "Cu").Pick("right", "Cu").Wait(2); Is(Shown(b, "Voltmeter") == 0, "two copper sides give nothing");
        });
        yield return ("galvanic-cell: adding the potentials is recognised", () =>
        {
            var q = new Bench("galvanic-cell").Q("E° of a cell"); q.Type("-1,32"); Is(q.Codes[0] == "added-potentials" && !q.Closed, q.Codes[0]); q.Type("2,0"); Is(q.Got == 2, "second try earns half");
        });

        yield return ("metal-displacement: every pair follows the reduction potentials", () =>
        {
            var metals = new[] { ("Magnesium", -2.36), ("Zinc", -0.76), ("Iron", -0.44), ("Copper", 0.34) };
            var salts = new[] { ("MgSO₄", -2.36), ("ZnSO₄", -0.76), ("FeSO₄", -0.44), ("CuSO₄", 0.34), ("AgNO₃", 0.80) };
            var b = new Bench("metal-displacement"); int right = 0;
            foreach (var (metal, e) in metals)
            {
                if (metal != "Zinc") b.Pick("metal", metal); else b.Pick("metal", "Copper").Pick("metal", "Zinc");
                foreach (var (salt, ion) in salts)
                {
                    bool reacts = e < ion;
                    b.Pick("solution", salt).Pick("guess", reacts ? "Yes" : "No").Press("dip").Wait(1); b.E.Record(); Is(b.E.Table.Rows.Count == right, "wait for the 20 minutes");
                    b.Wait(8).Record(); right++;
                    string seen = b.E.Table.Rows.Last()[3].Text;
                    Is(reacts == (seen.Contains("coat") && !seen.Contains("no coat") || seen.Contains("crystals")), $"{metal} in {salt}: {seen}");
                    int tube = Array.IndexOf(new[] { "CuSO₄", "AgNO₃", "ZnSO₄", "FeSO₄", "MgSO₄" }, salt);
                    var strip = b.E.Scene.Props.Where(p => p.Model.Name == "RedoxStrip").ElementAt(tube);
                    Is(strip["Coat"].Visible == reacts && strip["Needles"].Visible == (reacts && salt == "AgNO₃"), $"{metal} in {salt}: what is drawn");
                }
            }
            Is(b.Read("Right predictions") == "20 of 20", b.Read("Right predictions"));
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("metal-displacement: the blue fades with zinc and appears with copper in silver nitrate", () =>
        {
            var b = new Bench("metal-displacement"); string Tube(int i) => b.E.Scene.Props.Where(p => p.Model.Name == "RedoxTube").ElementAt(i).Liquid.Colour;
            string start = Tube(0); b.Pick("guess", "Yes").Press("dip").Wait(10); Is(Channel(Tube(0), 0) > Channel(start, 0) + 120, "blue fades");
            b.Pick("metal", "Copper").Pick("solution", "AgNO₃"); string clear = Tube(1); b.Pick("guess", "No").Press("dip").Wait(10); Is(Channel(Tube(1), 0) < Channel(clear, 0) - 50, "blue appears");
            Is(b.Read("Right predictions") == "1 of 2", "a wrong prediction counts as wrong");
        });

        yield return ("halogen-displacement: every pair gives the right colours", () =>
        {
            var b = new Bench("halogen-displacement"); var layers = new[] { "Almost colourless", "Orange", "Purple" };
            string[] halogens = { "Chlorine water", "Bromine water", "Iodine water" }, salts = { "KCl", "KBr", "KI" };
            for (int h = 0; h < 3; h++)
            {
                if (h > 0) b.Pick("halogen", halogens[h]);
                for (int s = 0; s < 3; s++)
                {
                    if (b.E.Table.Rows.Count > 0 || s > 0) b.Pick("salt", salts[s]);
                    b.Pick("guess", h < s ? "Yes" : "No").Press("add").Wait(4); b.E.Record(); Is(b.E.Message.Contains("cyclohexane"), "both layers are needed");
                    b.Press("add").Wait(7).Record();
                    Is(b.E.Table.Rows.Last()[3].Text == layers[Math.Max(h, s)], $"{halogens[h]} in {salts[s]}");
                    var layer = b.E.Scene.Shapes.Where(x => x.Parent != null && x.Parent.Model.Name == "RedoxTube" && !x.Id.StartsWith("liquid")).ElementAt(s);
                    Is(layer.Visible && (Math.Max(h, s) != 2 || Channel(layer.Colour, 2) > Channel(layer.Colour, 1) + 80), "iodine is purple in the top layer");
                    Is(layer.Points.Where((_, i) => i % 3 == 1).Min() > 0.3, "the top layer floats on the water");
                }
            }
            Is(b.Read("Right predictions") == "9 of 9", b.Read("Right predictions")); Is(b.AnswerAll() == b.E.Total, "full marks");
        });

        yield return ("electrolysis-copper-chloride: mass against time follows the charge", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("electrolysis-copper-chloride", seed); double amps = 0.4 + 0.1 * seed; b.Set("current", amps);
                for (int i = 0; i < 4; i++) { b.Press("switch").Wait(12); if (i == 1) Rods(b); b.E.Record(); Is(b.E.Table.Rows.Count == i, "not while it is on"); b.Press("switch").Record().Wait(4.5); }
                var g = b.E.Graph(); var (m, c) = Graph.BestFit(g.Series[0].Points);
                Close(m, amps * 60 / (2 * 96500) * 63.5, 0.0009, "gradient"); Close(c, 0, 0.03, "intercept");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            static void Rods(Bench b)
            {
                ElectronsLeaveTheAnode(b);
                Is(Drift(b, "1550A8").X > 0 && Drift(b, "22A34A").X < 0, "Cu²⁺ goes to the cathode and Cl⁻ to the anode");
            }
        });
        yield return ("electrolysis-copper-chloride: litmus turns red and then white only at the anode", () =>
        {
            var b = new Bench("electrolysis-copper-chloride"); string Paper() => Colour(b, "RedoxLitmus", "Paper");
            b.Pick("litmus", "Left rod").Wait(4); Is(Paper() == "4B6FC4", "no gas yet"); b.Press("switch").Pick("litmus", "Right rod").Wait(8); Is(Paper() == "4B6FC4", "blue at the cathode");
            b.Pick("litmus", "Left rod").Wait(1.4); Is(Channel(Paper(), 0) > 190 && Channel(Paper(), 1) < 110, "red first: " + Paper()); b.Wait(4); Is(Channel(Paper(), 1) > 220, "then white: " + Paper());
            Is(Stretch(b, "GraphiteRod", "Copper", 1).X > 0.95 && b.E.Scene.Props.Where(p => p.Model.Name == "GraphiteRod").First()["Copper"].Visible == false, "copper on the right rod only");
        });
        yield return ("electrolysis-copper-chloride: forgetting two electrons is recognised", () =>
        {
            var q = new Bench("electrolysis-copper-chloride").Q("Electrons that passed"); q.Type((q.Answer() / 2).ToString("R", System.Globalization.CultureInfo.InvariantCulture)); Is(q.Codes[0] == "electron-ratio", q.Codes[0]);
        });

        yield return ("copper-refining: the bar loses more than the sheet gains, and the blue stays", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("copper-refining", seed); var solution = b.E.Scene.Shapes[0]; string blue = solution.Colour;
                b.Pick("poles", "+ terminal").Record();
                for (int i = 0; i < 3; i++) { b.Press("switch").Wait(10); if (i == 0) { ElectronsLeaveTheAnode(b); Is(Drift(b, "1550A8").X > 0, "Cu²⁺ goes to the cathode"); } b.Press("switch").Record(); }
                var r = b.E.Table.Rows; double lost = r[0][2].Number - r[3][2].Number, gained = r[3][3].Number - r[0][3].Number;
                Close(gained, 6 * r[3][1].Number * 3600 / (2 * 96500.0) * 63.5, 0.6, "copper from the charge");
                Is(lost > gained * 1.015 && lost < gained * 1.05, $"lost {lost}, gained {gained}"); Is(solution.Colour == blue, "the colour stays the same");
                Is(b.E.Scene.Props.First(p => p.Model.Name == "Sludge").Visible, "sludge"); Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("copper-refining: the wrong terminal and the spoon", () =>
        {
            var b = new Bench("copper-refining"); double sheet = Shown(b, "Right electrode"); b.Press("switch").Wait(8); ElectronsLeaveTheAnode(b, false); b.Press("switch"); Is(Shown(b, "Right electrode") < sheet - 30, "the pure sheet dissolves");
            Is(!b.E.Scene.Props.First(p => p.Model.Name == "Sludge").Visible, "no sludge");
            b.Pick("job", "Silver-plate a spoon").Pick("poles", "+ terminal"); double spoon = Shown(b, "Right electrode"), silver = Shown(b, "Left electrode"); b.Press("switch").Wait(15).Press("switch");
            double coat = Shown(b, "Right electrode") - spoon; Close(coat, 0.3 * 1800 / 96500 * 108, 0.02, "silver on the spoon"); Close(silver - Shown(b, "Left electrode"), coat, 0.011, "the anode loses the same"); b.Record(); Is(b.E.Message.Contains("smooth"), b.E.Message);
            b.Press("fresh").Set("coat", 1).Press("switch").Wait(15).Press("switch").Record(); Is(b.E.Message.Contains("rough"), "a large current gives a rough coat");
        });

        yield return ("electrolysis-brine: gases, sodium hydroxide and tests", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("electrolysis-brine", seed); double amps = seed % 4 * 0.5 + 0.5; b.Press("indicator").Set("current", amps).Press("switch").Wait(2); Membrane(b);
                for (int i = 0; i < 4; i++) b.Wait(6 / amps * 0.95).Record();
                double minutes = b.E.Table.Rows.Last()[0].Number, gas = b.E.Table.Rows.Last()[1].Number; Close(gas, amps * minutes * 60 / (2 * 96500) * 22400, 2.0, "hydrogen at STP");
                Is(b.E.Table.Rows.All(r => r[2].Number <= r[1].Number && r[3].Text == "Dark pink"), "less chlorine, and pink"); Close(b.Q("Amount of sodium hydroxide").Answer(), amps * minutes * 60 / 96500, 0.0002, "hydroxide equals the electrons");
                b.Pick("tests", "Litmus, left tap").Wait(1.3); Is(Channel(Colour(b, "RedoxLitmus", "Paper"), 1) < 110, "red"); b.Wait(4); Is(Channel(Colour(b, "RedoxLitmus", "Paper"), 1) > 220, "bleached");
                b.Pick("tests", "Litmus, right tap").Wait(6); Is(Colour(b, "RedoxLitmus", "Paper") == "4B6FC4", "hydrogen does nothing"); b.Pick("tests", "Flame, right tap").Wait(2); Is(b.E.Message.StartsWith("Pop"), b.E.Message);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            static void Membrane(Bench b)
            {
                ElectronsLeaveTheAnode(b);
                Is(Drift(b, "8B5CF6").X > 0 && Drift(b, "22A34A").X > 0, "Na⁺ crosses to the right, and Cl⁻ comes to the anode from the far left"); Is(!b.E.Scene.Dots.Any(d => d.Colour == "22A34A" && d.At.X > 0), "no Cl⁻ crosses");
            }
        });

        yield return ("aluminium-smelter: rates of a real cell, too little alumina, and a power cut", () =>
        {
            var b = new Bench("aluminium-smelter"); b.Press("power").Press("feeder").Wait(24);
            double kg = Shown(b, "Aluminium made"), kwh = Shown(b, "Energy used"); Is(kg > 2350 && kg < 2550, kg + " kg a day"); Is(kwh / kg > 12.5 && kwh / kg < 15, kwh / kg + " kWh for 1 kg");
            Is(Drift(b, "FFD400", d => d.At.Y > 1.5).X < 0 && Drift(b, "FFD400", d => d.At.Y < 1.5).X > 0, "electrons leave the anodes and reach the cathode"); Is(Drift(b, "1E3A8A").Y < 0 && Drift(b, "991B1B").Y > 0, "Al³⁺ goes down and O²⁻ up");
            b.Press("tap").Wait(7).Press("anodes").Wait(3).Press("feeder").Wait(8); Is(Shown(b, "Voltage") > 20 && b.E.Message.Contains("Anode effect"), b.E.Message);
            b.Press("feeder").Wait(6); Close(Shown(b, "Voltage"), 4.3, 0.11, "back to normal"); b.Press("power").Wait(3); Is(!b.E.Message.Contains("solid"), "a short cut does no harm");
            b.Press("power").Wait(15).Press("power").Wait(9); Is(b.E.Message.Contains("solid"), "a long cut freezes the cell"); b.Press("power"); Is(Shown(b, "Aluminium made") == 0, "a new cell"); Is(b.AnswerAll() == b.E.Total, "full marks");
        });

        yield return ("rusting-protection: only zinc keeps a scraped hull from rusting", () =>
        {
            double Lost(string kind, bool scrape, double years = 3)
            {
                var b = new Bench("rusting-protection"); if (kind != "None") b.Pick("kind", kind);
                if (scrape) b.Press("scrape"); b.Press("time").Wait(1); if (kind != "Paint" || scrape) Is(b.E.Scene.Dots.Any(d => d.Colour == "FFD400") || kind == "Zinc coat" && !scrape, kind + ": electrons"); b.Wait(years * 3 - 1);
                return Shown(b, "Steel lost at the worst place");
            }
            double bare = Lost("None", false); Is(bare > 0.3 && bare < 0.5, "bare steel " + bare); Is(Lost("Paint", false) == 0, "paint"); Is(Lost("Paint", true) > 0.4, "scraped paint");
            foreach (var kind in new[] { "Zinc coat", "Paint and zinc blocks" }) Is(Lost(kind, true) == 0, kind); Is(Lost("Zinc blocks", false) == 0, "blocks"); Is(Lost("Copper plate", false) > 3 * bare, "copper makes it worse");
            Is(Lost("Zinc blocks", false, 8) > 0.3, "rust starts when the zinc is gone");
            var z = new Bench("rusting-protection"); z.Pick("kind", "Zinc blocks").Press("time").Wait(9).Press("fit").Wait(9); Is(Shown(z, "Steel lost at the worst place") == 0, "new blocks in time"); z.Record(); Is(z.AnswerAll() == z.E.Total, "full marks");
            // Electrons go from the zinc to the steel, and from the steel to copper.
            var c = new Bench("rusting-protection"); c.Pick("kind", "Copper plate").Press("time").Wait(1); var plate = c.E.Scene.Props[0].Anchor("Copper"); var near = c.E.Scene.Dots.ToList(); c.Wait(0.02);
            var steps = near.Zip(c.E.Scene.Dots, (p, q) => (p, q)).Where(x => (x.q.At - x.p.At).Length < 0.1).ToList(); Is(steps.Count > 5 && steps.All(x => (x.q.At - plate).Length < (x.p.At - plate).Length + 1e-9), "electrons go to the copper");
        });
    }
}
