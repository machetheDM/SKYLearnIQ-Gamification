using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string AtpMatterRight(Question q) => q.Options[q.Right];
    /// <summary>Balances both equations and leaves the first reaction ready.</summary>
    static Bench AtpMatterBalanced(int seed)
    {
        var b = new Bench("conservation-of-mass", seed).Pick("formula1", "HCl").Set("number", 2).Press("check");
        return b.Pick("what", "CuSO₄ and NaOH").Pick("formula2", "NaOH").Set("number", 2).Press("check").Pick("what", "CaCO₃ and acid");
    }
    static double AtpMatterChange(Bench b, string what, string bottle, double grams = 2)
    {
        b.Pick("what", what).Pick("bottle", bottle); if (what != "CuSO₄ and NaOH") b.Set("solid", grams);
        b.Press("mix").Until(() => b.E.Message.Contains("Record the masses"), 20).Record().Press("mix").Wait(0.2); return b.E.Table.Rows.Last()[5].Number;
    }

    public static IEnumerable<(string, Action)> AtpMatter()
    {
        // ---- conservation-of-mass
        yield return ("conservation-of-mass: only the balanced equation with the smallest numbers passes", () =>
        {
            var b = new Bench("conservation-of-mass"); bool Bench_() => b.E.Controls.First(c => c.Id == "mix").Visible();
            b.Press("check"); Is(!Bench_() && b.E.Message.Contains("of H on the left and 2 on the right"), b.E.Message);
            b.Pick("formula1", "HCl").Set("number", 4); foreach (var f in new[] { "CaCO₃", "CaCl₂", "H₂O", "CO₂" }) b.Pick("formula1", f).Set("number", 2);
            b.Press("check"); Is(!Bench_() && b.E.Message.Contains("divided by 2"), b.E.Message);
            foreach (var f in new[] { "CaCO₃", "CaCl₂", "H₂O", "CO₂" }) b.Pick("formula1", f).Set("number", 1); b.Pick("formula1", "HCl").Set("number", 2); b.Wait(0.1); Is(b.Read("Mass") == "left 173 g, right 173 g", b.Read("Mass"));
            b.Press("check"); Is(Bench_(), b.E.Message);
            b.Pick("what", "CuSO₄ and NaOH"); Is(!Bench_(), "the second equation was not balanced"); b.Press("check"); Is(!Bench_(), b.E.Message); b.Pick("formula2", "NaOH").Set("number", 2).Wait(0.1); Is(b.Read("Mass") == "left 239,5 g, right 239,5 g", b.Read("Mass")); b.Press("check"); Is(Bench_(), b.E.Message);
        });
        yield return ("conservation-of-mass: only escaping gas changes the mass, and the acid limits it", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = AtpMatterBalanced(seed);
                Close(AtpMatterChange(b, "CuSO₄ and NaOH", "Open"), 0, 0.021, "salts, open"); Close(AtpMatterChange(b, "CaCO₃ and acid", "Closed with a cap", 4), 0, 0.021, "carbonate, closed");
                foreach (var (g, co2) in new[] { (1.0, 0.44), (2, 0.88), (3, 1.1), (4, 1.1), (5, 1.1) }) Close(AtpMatterChange(b, "CaCO₃ and acid", "Open", g), -co2, 0.021, g + " g open");
                Is(b.E.Graph().Series[0].Points.Count == 5, "the graph has the open runs only");
                double lost = -AtpMatterChange(b, "Eggshell and acid", "Open", 2), pure = b.Q("Percentage purity").Answer(); Close(pure, lost / 44 * 100 / 2 * 100, 0.01, "purity"); Is(pure > 82 && pure < 99.5, "eggshell is " + pure);
                Close(b.Q("Conservation of mass").Answer() / 142, new[] { 0.05, 0.1, 0.2 }.OrderBy(n => Math.Abs(n - b.Q("Conservation of mass").Answer() / 142)).First(), 1e-9, "salt");
                Is(b.AnswerAll() == b.E.Total && b.E.Total == 14, "marks: " + b.E.Total);
            }
        });
        yield return ("conservation-of-mass: a run is recorded once, and only when it has ended", () =>
        {
            var b = AtpMatterBalanced(1); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "recorded before mixing"); b.Press("mix").Wait(2); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "recorded too soon");
            b.Wait(8).Record(); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "recorded twice"); Close(AtpMatterAtomsLeft(b), 0, 0.5, "carbon atoms on the board");
        });
        // ---- molar-gas-volume
        yield return ("molar-gas-volume: one mole of each gas has the same volume at 0 °C, and more at 25 °C", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("molar-gas-volume", seed); var volumes = new List<double>();
                foreach (var (gas, m) in new[] { ("H₂", 2.0), ("O₂", 32), ("CO₂", 44) })
                {
                    b.Pick("gas", gas).Set("valve", 2).Until(() => AtpMatterRead(b.Read("Mass of gas")) > m * 0.85, 60).Set("valve", 1).Until(() => AtpMatterRead(b.Read("Mass of gas")) >= m * 0.998, 60).Set("valve", 0); Is(b.E.Message.Contains("one mole"), b.E.Message);
                    b.Record(); var r = b.E.Table.Rows.Last(); Close(r[2].Number, 1, 0.012, gas + " moles"); Close(r[4].Number / r[2].Number, 22.4, 0.35, gas + " molar volume"); volumes.Add(r[4].Number);
                    if (gas == "CO₂") { b.Pick("bath", "Warm water, 25 °C").Wait(6).Record(); Close(b.E.Table.Rows.Last()[4].Number, 24.4, 0.45, "warm"); }
                    b.Press("empty");
                }
                Close(b.Q("Molar volume from your results").Answer(), 22.4, 0.4, "from the table"); Is(b.AnswerAll() == 14, "marks");
            }
        });
        yield return ("molar-gas-volume: hydrogen and oxygen react two to one", () =>
        {
            foreach (var (h, o, left) in new[] { (30.0, 30.0, 15.0), (40, 20, 0), (60, 30, 0), (60, 10, 40), (10, 40, 35) })
            {
                var b = new Bench("molar-gas-volume").Pick("part", "Gases that react").Set("hydrogen", h).Set("oxygen", o).Wait(1.5); Close(AtpMatterRead(b.Read("Volume of gas")), h + o, 0.6, "before");
                b.Press("spark").Wait(3); Close(AtpMatterRead(b.Read("Volume of gas")), left, 0.01, "after"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "no table here"); b.Press("spark").Wait(1).Pick("part", "One mole of gas");
            }
        });
        // ---- intermolecular-forces
        yield return ("intermolecular-forces: every substance has the right force and boils at the table value", () =>
        {
            var b = new Bench("intermolecular-forces"); var kinds = new[] { "Kind of force", "Size", "Branches", "H on N, O or F" }; var points = new Dictionary<string, double>();
            for (int s = 0; s < 4; s++)
            {
                b.Pick("set", kinds[s]); var pick = (LabChoice)b.E.Controls.First(c => c.Id == "pick" + (s + 1)); Is(pick.Visible(), "the substances of this group are shown");
                foreach (string name in pick.Options.ToArray())
                {
                    b.Pick(pick.Id, name).Wait(0.3); bool Shows(string t) => b.E.Scene.Signs.Any(x => x.Visible && x.Text.Contains(t));
                    string force = new[] { "Propan-1-ol", "Ethanoic acid", "Water", "Ammonia", "Hydrogen fluoride" }.Contains(name) ? "hydrogen bonds" : name == "Propanal" ? "dipole-dipole" : "London"; Is(Shows(force), name + " has " + force);
                    Is(b.Read("Boiling point") == "not known yet" || points.ContainsKey(name), "the boiling point is given away"); int triangles = b.E.Scene.Shapes.Where(x => x.Visible).Sum(x => x.Triangles.Length / 3); Is(triangles < 45000, name + ": " + triangles + " triangles");
                    b.Press("heat").Until(() => b.E.Message.Contains("still whole"), 15); points[name] = AtpMatterRead(b.Read("Boiling point"));
                }
                Is(b.E.Graph().Series.Count == pick.Options.Length, "the graph shows the group");
            }
            void Rising(params string[] n) { for (int i = 1; i < n.Length; i++) Is(points[n[i]] > points[n[i - 1]], n[i] + " boils above " + n[i - 1]); }
            Rising("Butane", "Propanal", "Propan-1-ol", "Ethanoic acid"); Rising("Propane", "Pentane", "Heptane"); Rising("2,2-dimethylpropane", "2-methylbutane", "Pentane"); Rising("Methane", "Ammonia", "Hydrogen fluoride", "Water");
            Is(b.AnswerAll() == b.E.Total && b.E.Total == 10, "marks: " + b.E.Total);
        });
        yield return ("intermolecular-forces: two neighbours lie at real distances from each other", () =>
        {
            foreach (string n in new[] { "butane", "propanal", "propan-1-ol", "ethanoic acid", "propane", "heptane", "2-methylbutane", "2,2-dimethylpropane", "methane", "ammonia", "water", "hydrogen fluoride" })
            {
                var m = AtpMatterMolecule.Get(n).Pair(); Is(m.Lines.Count > 0, n + " has lines");
                foreach (var (a, b, _) in m.Bonds) { double d = (m.At[a] - m.At[b]).Length; Is(d > 0.9 && d < 1.6, n + " bond of " + d); Close((m.B[a] - m.B[b]).Length, d, 1e-9, n + " second molecule"); }
                double nearest = m.A.SelectMany(p => m.B.Select(q => (p - q).Length)).Min(); bool h = m.Force == AtpMatterForce.Hydrogen; Is(nearest > (h ? 1.5 : 2.3) && nearest < (h ? 2.4 : 3.4), n + ": nearest atoms " + nearest);
                foreach (var (a, b) in m.Lines) Is((m.A[a] - m.B[b]).Length < 4.6, n + ": a line of " + (m.A[a] - m.B[b]).Length);
            }
        });
        // ---- heating-curve
        yield return ("heating-curve: the temperature stops at the melting and boiling points, and the record gives real values", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("heating-curve", seed);
                foreach (var (name, melts, boils, p) in new[] { ("Pentane", -129.7, 36.1, 68.4), ("Butanal", -96.9, 74.8, 15.0), ("Heptane", -90.6, 98.4, 6.1), ("Butan-1-ol", -88.6, 117.6, 0.9), ("Propanoic acid", -20.5, 141.1, 0.5) })
                {
                    b.Pick("part", "Heating curve").Pick("pick", name).Press("go").Until(() => b.E.Message.StartsWith("It melts"), 40).Wait(0.1); Close(AtpMatterRead(b.Read("Temperature")), melts, 0.01, name + " melts"); Is(b.E.Scene.Signs.Any(s => s.Text == "Solid and liquid"), "the phases");
                    b.Until(() => b.E.Message.StartsWith("It boils"), 40).Wait(0.5); Close(AtpMatterRead(b.Read("Temperature")), boils, 0.01, name + " boils"); b.E.Record(); int before = b.E.Table.Rows.Count;
                    b.Until(() => b.E.Message.StartsWith("The curve is complete"), 40); b.E.Record(); Is(b.E.Table.Rows.Count == before, "recorded without the vapour pressure");
                    b.Pick("part", "Closed flask at 25 °C").Press("go").Until(() => b.E.Message.StartsWith("The pressure stays"), 15); Close(AtpMatterRead(b.Read("Pressure in flask")), p, 1e-9, name + " vapour pressure"); b.Record(); b.E.Record();
                }
                var t = b.E.Table.Rows; Is(t.Count == 5, "five rows, not " + t.Count);
                for (int i = 1; i < 5; i++) Is(t[i][2].Number > t[i - 1][2].Number && t[i][3].Number > t[i - 1][3].Number && t[i][4].Number < t[i - 1][4].Number, t[i][0].Text + " fits the pattern");
                Is(b.AnswerAll() == b.E.Total && b.E.Total == 12, "marks: " + b.E.Total);
            }
        });
        yield return ("heating-curve: twice the power halves every time and keeps the temperatures", () =>
        {
            var b = new Bench("heating-curve").Pick("pick", "Heptane"); foreach (string w in new[] { "100 W", "50 W" }) b.Pick("power", w).Press("go").Until(() => b.E.Message.StartsWith("The curve"), 60);
            var fast = b.E.Graph().Series[0].Points; var slow = b.E.Graph().Series[1].Points; Close(slow.Last().Item1, 2 * fast.Last().Item1, 0.001, "time"); Is(slow.Last().Item1 < 18, "the curve fits on the axis");
            double Flat(List<(double, double)> p, double at) { var q = p.Where(x => Math.Abs(x.Item2 - at) < 1e-6).ToList(); return q.Last().Item1 - q.First().Item1; }
            Close(Flat(slow, 98.4), 2 * Flat(fast, 98.4), 0.001, "boiling"); Close(Flat(fast, 98.4), 0.5 * 31770 / 100 / 60, 0.001, "energy to boil"); Close(Flat(slow, -90.6), 2 * Flat(fast, -90.6), 0.001, "melting");
        });
    }
    static double AtpMatterRead(string reading) => Question.Read(reading.Split(' ')[0], out double v) ? v : throw new Exception("not a number: " + reading);
    static double AtpMatterAtomsLeft(Bench b) => double.Parse(b.E.Scene.Signs.First(s => s.Text.StartsWith("C: ")).Text.Substring(3).Split('\n')[0]);
}
