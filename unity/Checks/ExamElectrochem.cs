using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string ElectrochemMeter(Bench b) => b.E.Scene.Signs.First(s => s.Parent?.Model.Name == "Meter" && !s.Floats).Text;
    static double ElectrochemNumber(string text) { Is(Question.Read(new string(text.TakeWhile(c => char.IsDigit(c) || c == ',' || c == '−').ToArray()), out double v), "a number in " + text); return v; }
    /// <summary>CAPS Table 4 values, typed here again as a check on the problem's own table.</summary>
    static readonly Dictionary<string, double> ElectrochemTable = new Dictionary<string, double> { ["Zn"] = -0.76, ["Cr"] = -0.74, ["Fe"] = -0.44, ["Cd"] = -0.40, ["Ni"] = -0.27, ["Sn"] = -0.14, ["Pb"] = -0.13, ["Cu"] = 0.34, ["Ag"] = 0.80, ["Cl"] = 1.36 };
    static readonly Dictionary<string, double> ElectrochemMass = new Dictionary<string, double> { ["Zn"] = 65, ["Cr"] = 52, ["Ni"] = 59, ["Cu"] = 63.5, ["Ag"] = 108 };
    static LabChoice ElectrochemChoice(Bench b, string id) => (LabChoice)b.E.Controls.First(c => c.Id == id);
    static string ElectrochemProblem(Bench b) => string.Join(" ", ((ExamProblem)b.E).Problem);
    static string ElectrochemRight(Question q) => q.Options[q.Right];
    static void ElectrochemAnswer(Bench b, params string[] concepts) { foreach (var c in concepts) Bench.Answer(b.Q(c)); }

    public static IEnumerable<(string, Action)> ExamElectrochem()
    {
        yield return ("exam-chlorine-cell: the emf, the electrons and the effect of chloride", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-chlorine-cell", seed); string metal = new[] { "Zn", "Ni", "Fe" }.First(m => ElectrochemProblem(b).Contains(", " + m + ", in")); seen.Add(metal);
                Is(ElectrochemMeter(b) == "?", "the meter is hidden");
                b.Press("play").Wait(2); Is(b.E.Scene.Dots.All(d => d.Colour != "FFD400"), "no electrons are shown before the question about them");
                var strip = b.E.Scene.Props.First(p => p.Model.Name == "MetalStrip")["Dipped"]; Is(strip.Scale.Z < 0.99, "strip P gets thinner");
                Bench.Answer(b.Q("Electron flow")); b.Wait(0.1); Is(ElectrochemRight(b.Q("Electron flow")) == "From P to Q through the wires", "direction");
                Is(Drift(b, "FFD400", d => d.At.X < -0.36 && d.At.Z < -0.12 && d.At.Y < 1.6).Y < 0, "electrons go down the wire from P to the motor"); Is(Drift(b, "FFD400", d => d.At.X > 0.36 && d.At.Z < -0.12 && d.At.Y < 1.6).Y > 0, "and up the wire to Q");
                Is(Drift(b, "9333EA").X > 0 && Drift(b, "EA580C").X < 0, "K⁺ goes to the cathode and NO₃⁻ to the anode");
                Is(ElectrochemRight(b.Q("Reduction half-reaction")) == "Cl₂ + 2e⁻ → 2Cl⁻", "reduction");
                double emf = b.Q("Initial emf").Answer(); Close(emf, 1.36 - ElectrochemTable[metal], 1e-9, "emf");
                b.AnswerAll(); b.Q("Initial emf").Prove(); b.Wait(2); Close(ElectrochemNumber(ElectrochemMeter(b)), emf, 1e-9, "the meter agrees");
                b.Q("More chloride ions").Prove(); b.Wait(2); Close(ElectrochemNumber(ElectrochemMeter(b)), emf - 0.0592 * Math.Log10(3), 0.0051, "more chloride lowers the emf");
            }
            Is(seen.Count == 3, "all three metals come up");
        });
        yield return ("exam-hydrogen-cell: 0,77 V, a flat cell, and metal X", () =>
        {
            var found = new HashSet<string>();
            for (int seed = 1; seed <= 24; seed++)
            {
                var b = new Bench("exam-hydrogen-cell", seed); Is(ElectrochemMeter(b) == "?", "the meter is hidden");
                Is(!b.E.Scene.Signs.Any(s => s.Text.Contains("cathode")), "the poles are hidden");
                Bench.Answer(b.Q("Reading of cell 1")); b.Wait(1); Close(ElectrochemNumber(ElectrochemMeter(b)), 0.77, 1e-9, "cell 1");
                Bench.Answer(b.Q("The cathode of cell 1")); b.Press("play").Wait(3);
                Is(Drift(b, "FFD400", d => d.At.X > 0.36 && d.At.Z < -0.12 && d.At.Y < 1.6).Y < 0, "electrons leave B");
                double before = ElectrochemNumber(ElectrochemMeter(b)); Is(before < 0.77 && before > 0.6, "the emf falls slowly at first: " + before);
                b.Q("Reading of zero").Show(); b.Wait(9); Is(ElectrochemMeter(b) == "0,00", "the cell is flat: " + ElectrochemMeter(b));
                b.Pick("cell", "Cell 2: metal X").Wait(2); double e = ElectrochemNumber(ElectrochemMeter(b)); string x = ElectrochemRight(b.Q("Name of metal X")); found.Add(x);
                Close(b.Q("Reduction potential of X").Answer(), -e, 1e-9, "X is the anode"); string symbol = new Dictionary<string, string> { ["zinc"] = "Zn", ["iron"] = "Fe", ["cadmium"] = "Cd", ["nickel"] = "Ni" }[x]; Close(ElectrochemTable[symbol], -e, 1e-9, x);
                Is(!b.E.Scene.Signs.Any(s => s.Text.Contains(symbol)) && !ElectrochemProblem(b).Contains(x), "nothing names X");
                Is(ElectrochemRight(b.Q("Order of oxidising agents")) == "X²⁺ ; H⁺ ; Fe³⁺", "order");
            }
            Is(found.Count == 4, "all four metals come up");
        });
        yield return ("exam-emf-concentration: the graph, metal M and the mass of salt", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-emf-concentration", seed); var curve = b.E.Graph().Series[0].Points;
                var q = b.Q("Reading the graph"); double c = q.Answer(), target = ElectrochemNumber(q.Ask.Substring(q.Ask.IndexOf("emf of ") + 7));
                double read = curve.OrderBy(p => Math.Abs(p.y - target)).First().x; Close(read, c, 0.02, "the concentration on the curve");
                double e1 = curve.OrderBy(p => Math.Abs(p.x - 1)).First().y, m = b.Q("Reduction potential of M").Answer(); Close(e1 - 0.74, m, 1e-6, "E° of M");
                b.Press("play").Wait(4); Is(ElectrochemMeter(b) == "?" && b.E.Scene.Dots.All(d => d.Colour != "FFD400"), "hidden before the answers");
                var strips = b.E.Scene.Props.Where(p => p.Model.Name == "MetalStrip").ToList(); Is(strips[0]["Dipped"].Scale.Z < 0.9 && strips[1]["Coat"].Scale.Z > 0.9, "Cr dissolves and M grows");
                double volume = ElectrochemNumber(ElectrochemProblem(b).Split("They need ")[1]) / 1000; Close(b.Q("Mass of salt for the solution").Answer(), volume * 0.5 * (2 * 52 + 3 * (32 + 64)), 1e-9, "mass");
                ElectrochemAnswer(b, "Which concentration increases", "Ions in the salt bridge", "Reading the graph", "Reduction potential of M");
                b.Q("Ions in the salt bridge").Prove(); b.Wait(1); Is(Drift(b, "9333EA").X > 0, "K⁺ goes to M");
                q.Prove(); b.Wait(2); Close(ElectrochemNumber(ElectrochemMeter(b)), target, 0.011, "the meter at that concentration");
                b.Set("strength", 1).Wait(2); Close(ElectrochemNumber(ElectrochemMeter(b)), e1, 0.0051, "the meter at 1 mol·dm⁻³");
            }
        });
        yield return ("exam-metals-in-solutions: only the right pairs react", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-metals-in-solutions", seed); var strips = b.E.Scene.Props.Where(p => p.Model.Name == "RedoxStrip").ToList(); var cans = b.E.Scene.Props.Where(p => p.Model.Name == "ElectrochemCan").ToList();
                string ion = b.Q("Choosing a can").Ask.Split("solution with ")[1].Substring(0, 2); double e = ElectrochemTable[ion];
                Is(ElectrochemTable["Fe"] < e && e < ElectrochemTable["Cu"], "iron reduces the ion and copper does not");
                b.Press("play").Wait(5);
                Is(strips[0]["Coat"].Visible && strips[0]["Needles"].Visible, "silver grows on copper"); Is(strips[1]["Metal"].Scale.X < 0.9, "magnesium dissolves"); Is(!strips[2]["Coat"].Visible && strips[2]["Metal"].Scale.X == 1, "copper does not react with the acid");
                b.Pick("view", "Experiment 3").Wait(1); Is(cans.All(c => c["Cover"].Visible && !c["Coat"].Visible) && b.E.Scene.Props.Where(p => p.Model.Name == "ElectrochemLens").All(p => !p.Visible), "the cans are closed before the question");
                Bench.Answer(b.Q("Choosing a can")); Is(ElectrochemRight(b.Q("Choosing a can")).StartsWith("Copper: Cu is a weaker"), "the copper can");
                b.Q("Choosing a can").Prove(); b.Wait(9); Is(cans[0]["Coat"].Visible && cans[0]["Pits"].Visible && !cans[1]["Coat"].Visible && !cans[1]["Pits"].Visible, "only the iron can reacts");
                double cell = b.Q("E° of a reaction").Answer(); Close(cell, e - 0.8, 1e-9, "E° cell"); Is(cell < 0 && ElectrochemRight(b.Q("Spontaneous or not")).StartsWith("No, because E°<sub>cell</sub> is negative"), "not spontaneous");
            }
        });
        yield return ("exam-electroplating: the terminal, the charge and the current", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-electroplating", seed); string text = ElectrochemProblem(b); string metal = text.Contains("chromium") ? "Cr" : text.Contains("nickel") ? "Ni" : "Ag"; seen.Add(metal);
                int z = metal == "Cr" ? 3 : metal == "Ni" ? 2 : 1;
                Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text == "+" || s.Text.Contains("cathode"))), "the terminals are covered");
                double minutes = ElectrochemNumber(text.Split("constant for ")[1]), mass = ElectrochemNumber(text.Split("a mass of ")[1]);
                double atoms = mass / ElectrochemMass[metal] * 6.02e23, charge = atoms * z * 1.6e-19;       // the other route in the memo
                Close(b.Q("Charge from mass").Answer(), charge, charge * 0.004, "charge"); Close(b.Q("Current").Answer(), charge / (minutes * 60), charge / minutes / 60 * 0.004, "current");
                Is(b.Q("Current").Answer() > 0.5 && b.Q("Current").Answer() < 4, "a sensible current");
                b.Press("play").Wait(3); Is(b.E.Scene.Dots.All(d => d.Colour != "FFD400"), "no electrons before the questions");
                Is(ElectrochemRight(b.Q("Half-reaction on the trophy")).EndsWith("→ " + metal), "metal forms");
                b.AnswerAll(); b.Q("Direction of the electrons").Prove(); b.Wait(1);
                Is(Drift(b, "FFD400", d => d.At.X > 0.3 && d.At.X < 0.8 && d.At.Y < 1.75 && d.At.Z > 0).Y < 0, "electrons go down to the trophy");
                b.Wait(12); Is(b.Read("Metal") == Redox.Fixed(mass, 2) + " g", "the mass at the end"); Close(ElectrochemNumber(b.Read("Charge").Replace(" ", "").Replace("\u00a0", "")), charge, charge * 0.005, "the charge at the end");
            }
            Is(seen.Count == 3, "all three metals come up");
        });
        yield return ("exam-impure-copper: electrons balance between R and S", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-impure-copper", seed); string text = ElectrochemProblem(b);
                double gain = ElectrochemNumber(text.Split("increases by ")[1]), hours = ElectrochemNumber(text.Split("flows for ")[1]), a = ElectrochemNumber(b.Q("Mass of copper and zinc from R").Ask.Split("changes by ")[1]);
                double loss = b.Q("Mass of copper and zinc from R").Answer(), current = b.Q("Current from mass").Answer();
                // R loses x mol of copper and a mol of zinc: both ends must carry the same charge.
                double x = (loss - a * 65) / 63.5; Close(2 * x + 2 * a, 2 * gain / 63.5, 1e-9, "electrons"); Close(current * hours * 3600, 2 * gain / 63.5 * 96500, 1e-6 * 96500, "charge"); Close(gain / 63.5 - x, a, 1e-9, "the solution loses a mol of Cu²⁺");
                b.Press("play").Wait(4); Is(b.Read("Change in Cu²⁺") == "?" && !b.E.Scene.Props.First(p => p.Model.Name == "Sludge").Visible, "hidden before the questions");
                b.AnswerAll(); b.Q("Silver in the sludge").Prove(); b.Wait(12); Is(b.E.Scene.Props.First(p => p.Model.Name == "Sludge").Visible, "silver on the floor");
                Is(b.Read("S gains") == Redox.Fixed(gain, 2) + " g" && b.Read("R loses (Cu, Zn)") == Redox.Fixed(loss, 2) + " g", "both masses at the end");
            }
        });
        yield return ("exam-brine-electrolysis: the gases, the pH and the electrons", () =>
        {
            var sides = new HashSet<string>();
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-brine-electrolysis", seed); string text = ElectrochemProblem(b), cathode = text.Split("collected at electrode ")[1].Substring(0, 1), anode = cathode == "P" ? "Q" : "P"; sides.Add(anode);
                double volume = ElectrochemNumber(text.Split(" cm³")[0].Split(' ').Last());
                Close(b.Q("Electrons from gas volume").Answer(), 2 * volume / 24000 * 602, 1e-6, "electrons in 10²¹"); Is(ElectrochemRight(b.Q("Which electrode is the anode")).StartsWith(anode + ": it is on the positive"), "anode");
                b.Press("play").Wait(3); Is(b.E.Scene.Dots.All(d => d.Colour != "FFD400") && b.Read("pH") == "?", "hidden before the questions");
                Bench.Answer(b.Q("Which electrode is the anode")); b.Wait(0.1); double side = anode == "P" ? -1 : 1;
                Is(Drift(b, ElectrochemChange.Chlorine, d => d.At.Y < 1.3).X * side > 0 && Drift(b, "7C6BC4", d => d.At.Y < 1.3).X * side < 0, "Cl⁻ goes to the anode and Na⁺ to the cathode");
                b.AnswerAll(); b.Q("pH of the solution").Prove(); b.Wait(12); Close(ElectrochemNumber(b.Read("Gas at " + cathode)), volume, 1e-9, "gas");
                // Two OH⁻ ions for each H₂ molecule, in 1 dm³.
                Close(ElectrochemNumber(b.Read("pH")), 14 + Math.Log10(2 * volume / 24000), 0.051, "pH"); Is(ElectrochemNumber(b.Read("pH")) > 7, "basic");
            }
            Is(sides.Count == 2, "both electrodes can be the anode");
        });
        yield return ("exam-copper-chloride: the mass of copper, and the bromide", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-copper-chloride", seed); string text = ElectrochemProblem(b), cathode = text.Split("the mass of rod ")[1].Substring(0, 1), anode = cathode == "X" ? "Y" : "X";
                double before = ElectrochemNumber(text.Split("the mass of rod ")[1].Substring(5)), current = ElectrochemNumber(text.Split("current of ")[1]), minutes = ElectrochemNumber(text.Split("flows for ")[1]);
                double charge = current * minutes * 60, copper = charge / 1.6e-19 / 2 / 6.02e23 * 63.5;       // the other route in the memo
                Close(b.Q("Charge from current").Answer(), charge, 1e-6, "charge"); Close(b.Q("Final mass of the cathode").Answer(), before + copper, 0.02, "mass");
                Is(b.Q("Possible reactions at the anode").Rights.Select(i => b.Q("Possible reactions at the anode").Options[i]).OrderBy(x => x).SequenceEqual(new[] { "2Cl⁻ → Cl₂ + 2e⁻", "2H₂O → O₂ + 4H⁺ + 4e⁻" }.OrderBy(x => x)), "both oxidations");
                Is(ElectrochemRight(b.Q("Products with a bromide added")) == $"Bromine at {anode} and copper at {cathode}", "products");
                b.Q("Products with a bromide added").Show(); b.Press("play").Wait(4); Is(b.E.Scene.Dots.All(d => d.Colour != "FFD400") && b.E.Scene.Props.Where(p => p.Model.Name == "GraphiteRod").All(p => !p["Copper"].Visible) && b.E.Graph() == null, "nothing gives the products away");
                b.AnswerAll(); b.Q("Final mass of the cathode").Prove(); b.Wait(12); Close(ElectrochemNumber(b.Read("Mass of rod " + cathode)), before + copper, 0.02, "the scene agrees"); Is(b.E.Graph() != null, "graph");
            }
        });
        yield return ("exam electrochemistry: Show and Prove work from any state of the scene", () =>
        {
            var switches = new Dictionary<string, Action<Bench, int>>
            {
                ["exam-chlorine-cell"] = (b, i) => ElectrochemChoice(b, "chloride").Set(i), ["exam-hydrogen-cell"] = (b, i) => ElectrochemChoice(b, "cell").Set(i), ["exam-emf-concentration"] = (b, i) => b.Set("strength", i == 0 ? 1 : 0.35),
                ["exam-metals-in-solutions"] = (b, i) => ElectrochemChoice(b, "view").Set(2 * i), ["exam-electroplating"] = (b, i) => ElectrochemChoice(b, "view").Set(i), ["exam-impure-copper"] = (b, i) => ElectrochemChoice(b, "view").Set(i),
                ["exam-brine-electrolysis"] = (b, i) => ElectrochemChoice(b, "view").Set(i), ["exam-copper-chloride"] = (b, i) => ElectrochemChoice(b, "salt").Set(i)
            };
            foreach (var one in switches)
                foreach (bool prove in new[] { false, true })
                {
                    var a = new Bench(one.Key, 3); var c = new Bench(one.Key, 3); if (prove) { a.AnswerAll(); c.AnswerAll(); }
                    for (int q = 0; q < a.E.Questions.Count; q++)
                    {
                        string Try(Bench b, int state)
                        {
                            one.Value(b, state); b.Wait(0.1); var go = prove ? b.E.Questions[q].Prove : b.E.Questions[q].Show; if (go == null) return "";
                            go(); string said = b.E.Message; b.Wait(1); return said + ((LabSlider)b.E.Controls.First(x => x.Id == "time")).Text + string.Join(" ", b.E.Controls.OfType<LabChoice>().Where(x => x.Id != "chloride").Select(x => x.Index));
                        }
                        string first = Try(a, 0), second = Try(c, 1); Is(first == second, $"{one.Key} {a.E.Questions[q].Number}: '{first}' but '{second}'");
                    }
                }
        });
    }
}
