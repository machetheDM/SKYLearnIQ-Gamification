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
    }
}
