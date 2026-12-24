using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static double First(string s) { Question.Read(new string(s.TakeWhile(c => char.IsDigit(c) || c == ',' || c == '−' || c == '\u00a0').ToArray()), out double v); return v; }
    static double Cell(Bench b, int row, int column) => b.E.Table.Rows[row][column].Number;
    static string Word(Bench b, int row, int column) => b.E.Table.Rows[row][column].Text;
    static Prop PropOf(Bench b, string model, int which = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(which);

    /// <summary>Watches the liquid as a person does, and stops the clock a quarter of a second after the cross is gone.</summary>
    static void Cross(Bench b, double thio, double water, double temp)
    {
        if (b.E.Controls.OfType<LabButton>().First(c => c.Id == "go").Caption.StartsWith("Rinse")) b.Press("go");
        b.Set("thio", thio).Set("water", water).Set("temp", temp).Press("go").Wait(2.4);
        b.Until(() => Math.Pow(1 - PropOf(b, "WideFlask").Liquid.Alpha, 2) < 0.022).Wait(0.25).Press("go").Record();
    }

    public static IEnumerable<(string, Action)> RatesEquilibrium()
    {
        yield return ("rate-thiosulphate: 1/t is proportional to concentration and rises with temperature", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("rate-thiosulphate", seed);
                foreach (double v in new[] { 50.0, 40, 30, 20, 10 }) Cross(b, v, 50 - v, 20);
                var p = Enumerable.Range(0, 5).Select(i => (Cell(b, i, 0), Cell(b, i, 4))).ToList(); var (m, c) = Graph.BestFit(p);
                Is(Math.Abs(c) < 0.12 * m * 0.15, $"the line should pass near the origin: {c}"); Close(m * 0.15, 1 / 25.0, 0.006, "rate at full strength");
                double half = Cell(b, 3, 3) / Cell(b, 1, 3); Close(half, 2, 0.25, "half the concentration takes twice as long");
                foreach (double t in new[] { 30.0, 40, 50 }) Cross(b, 10, 40, t);
                var hot = Enumerable.Range(4, 4).Select(i => Cell(b, i, 4)).ToList();
                for (int i = 1; i < 4; i++) Is(hot[i] > hot[i - 1] * 1.4 && hot[i] < hot[i - 1] * 2.3, "about double for every 10 °C: " + string.Join(" ", hot));
                b.Pick("axis", "Temperature"); Is(b.E.Graph().Series[0].Points.Count == 4, "the temperature graph has four fair points");
                b.Pick("axis", "Concentration"); Is(b.E.Graph().Series[0].Points.Count == 5, "the concentration graph has five fair points");
                Is(b.AnswerAll() == b.E.Total, "full marks"); Close(b.Q("Reading the graph").Answer(), 25 / 0.7, 4, "predicted time");
            }
        });
        yield return ("rate-thiosulphate: changing two things, or the total volume, is noticed", () =>
        {
            var b = new Bench("rate-thiosulphate"); Cross(b, 50, 0, 20); Cross(b, 20, 30, 40);
            Is(b.E.Message.Contains("together"), b.E.Message); Is(b.E.Graph().Series[0].Points.Count == 1, "unfair runs are kept apart");
            Cross(b, 20, 10, 20); Is(b.E.Message.Contains("total volume"), b.E.Message);
            b.Press("go").Press("go").Wait(2.5).Press("go"); Is(b.E.Message.Contains("early"), b.E.Message);
        });
        yield return ("rate-gas-syringe: the limiting reagent sets the volume, and the rate follows the conditions", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("rate-gas-syringe", seed); var button = b.E.Controls.OfType<LabButton>().First(c => c.Id == "go");
                void Run(string form, double g, double c, double t)
                { if (button.Caption.StartsWith("Set up")) b.Press("go"); b.Pick("form", form).Set("mass", g).Set("acid", c).Set("temp", t).Press("go").Until(() => button.Caption.StartsWith("Set up")).Record(); }
                Run("Granules", 0.1, 0.5, 20); Run("Powder", 0.1, 0.5, 20); Run("Granules", 0.1, 0.3, 20); Run("Granules", 0.1, 0.5, 40); Run("Granules", 0.2, 0.5, 20); Run("Powder", 0.25, 0.1, 50);
                double full = 0.1 / 65 * 24000;
                foreach (int i in new[] { 0, 1, 2, 3 }) Close(Cell(b, i, 5), full, 1.6, "0,1 g of zinc, run " + i);
                Close(Cell(b, 4, 5), full * 2, 2.5, "twice the zinc gives twice the gas"); Close(Cell(b, 5, 5), 60, 1.6, "the acid is the limiting reagent");
                Is(Cell(b, 1, 4) > Cell(b, 0, 4) * 2, "powder is faster"); Is(Cell(b, 2, 4) < Cell(b, 0, 4) * 0.75, "dilute acid is slower"); Is(Cell(b, 3, 4) > Cell(b, 0, 4) * 1.5, "hot acid is faster");
                Close(PropOf(b, "GasSyringe")["Plunger"].Move.X, Cell(b, 5, 5) * 0.016, 0.03, "the plunger shows the volume");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("rate-catalyst: faster with more catalyst, the same gas, and the catalyst is not used up", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("rate-catalyst", seed); var next = b.E.Controls.First(c => c.Id == "next");
                foreach (double m in new[] { 0, 0.2, 0.6, 1.0 })
                {
                    if (next.Visible()) b.Press("next");
                    b.Set("mass", m).Press("go").Until(() => next.Visible()).Press("splint").Wait(4.2);
                    if (m > 0) { int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "the powder must be weighed first"); b.Press("weigh").Wait(3); }
                    b.Record();
                }
                Is(Cell(b, 0, 2) == 0 && Word(b, 0, 4) == "Only glows", "nothing without a catalyst");
                for (int i = 1; i < 4; i++) { Close(Cell(b, i, 2), 90, 1.8, "gas"); Close(Cell(b, i, 3), Cell(b, i, 0), 0.011, "mass of catalyst"); Is(Word(b, i, 4) == "Bursts into flame", "oxygen"); Is(Cell(b, i, 1) > Cell(b, i - 1, 1) + 5, "faster"); }
                b.Pick("graph", "Energy"); var e = b.E.Graph().Series; Close(e[0].Points.Max(p => p.y) - e[0].Points[0].y, 75, 0.5, "Ea without"); Close(e[1].Points.Max(p => p.y) - e[1].Points[0].y, 58, 0.5, "Ea with"); Close(e[0].Points.Last().y - e[0].Points[0].y, -98, 0.1, "ΔH");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("collision-theory: the particles agree with the curve, and the counts with exp(−Ea/RT)", () =>
        {
            foreach (var (t, cat) in new[] { (300, "Without"), (450, "Without"), (600, "Without"), (600, "With"), (300, "With") })
            {
                var b = new Bench("collision-theory", t); b.Set("count", 80).Set("temp", t).Pick("catalyst", cat).Wait(5);
                int all = 0, good = 0; double balls = 0, curve = 0, ea = cat == "With" ? 6 : 10;
                for (int i = 0; i < 6; i++) { b.Press("time").Until(() => b.E.Message.Contains("effective")).Record(); all += (int)Cell(b, i, 4); good += (int)Cell(b, i, 5); var (x, y) = ((CollisionTheory)b.E).ShareAbove(cat == "With" ? 6.25 : 10); balls += x / 6; curve += y / 6; }
                double chance = Math.Exp(-ea / (0.00831 * t)); Close((double)good / all, chance, 0.012 + chance * 0.15, $"share of effective collisions at {t} K {cat}"); Close(balls, curve, 0.035, $"share of particles above Ea at {t} K");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("collision-theory: more particles and more surface give more collisions", () =>
        {
            int Count(double n, string solid) { var b = new Bench("collision-theory", 3); b.Set("count", n).Set("temp", 450).Pick("solid", solid).Wait(3); int all = 0; for (int i = 0; i < 4; i++) { b.Press("time").Until(() => b.E.Message.Contains("effective")).Record(); all += (int)Cell(b, i, 4); } return all; }
            Close((double)Count(80, "None") / Count(40, "None"), 4, 1, "twice as many particles collide four times as often");
            // Balls of radius 0,1 also reach the edges and corners, so eight pieces catch 2,85 times as many as the lump.
            Close((double)Count(60, "Small pieces") / Count(60, "One lump"), 2.85, 0.45, "more surface, more collisions");
        });
        yield return ("equilibrium-cobalt: every change shifts the colour the right way", () =>
        {
            var b = new Bench("equilibrium-cobalt"); var go = b.E.Controls.First(c => c.Id == "do"); var stress = b.E.Controls.First(c => c.Id == "stress"); int row = 0;
            void Change(string what, string guess, string expect, bool fresh = true)
            { if (fresh) b.Press("fresh"); b.Pick("stress", what); b.Pick("guess", guess); b.Press("do").Until(() => stress.Enabled()).Record(); Is(Word(b, row, 3).StartsWith(expect), $"{what}: {Word(b, row, 3)}"); if (fresh) Is(Word(b, row, 2) == "Violet", "starts violet"); row++; }
            Change("Hot water", "Bluer", "Blue"); Change("Ice water", "Pinker", "Pink"); Change("Concentrated HCl", "Bluer", "Blue-violet"); Change("Concentrated HCl", "Bluer", "Blue", false);
            Change("Water", "Pinker", "Pink-violet"); Change("Silver nitrate", "Pinker", "Pink"); Is(Word(b, 5, 3).Contains("white solid"), "silver chloride forms");
            Change("Hot water", "Bluer", "Blue"); Change("Ice water", "Pinker", "Pink", false);
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("equilibrium-no2: Kc is real, hot is darker, and squeezing gets darker and then lighter", () =>
        {
            Close(No2Equilibrium.Kc(25), 165, 3, "Kc at 25 °C"); Is(No2Equilibrium.Kc(80) < 6.5 && No2Equilibrium.Kc(0) > 1000, "Kc falls when it is heated");
            var b = new Bench("equilibrium-no2", 2);
            b.Pick("bath", "Hot water (80 °C)").Wait(9).Record().Pick("bath", "Ice water (0 °C)").Wait(9).Record().Pick("bath", "Rack (25 °C)").Wait(9).Record();
            Is(Cell(b, 0, 4) > Cell(b, 2, 4) * 2 && Cell(b, 1, 4) < Cell(b, 2, 4) * 0.6, "hot is darker, cold is lighter");
            b.Pick("mode", "Pressure").Wait(1).Set("volume", 30).Wait(7).Record().Set("volume", 90).Wait(7).Record();
            double start = Cell(b, 2, 4), peak = First(Word(b, 3, 3)), end = Cell(b, 3, 4);
            Close(peak, start * 2, 0.5, "half the volume, twice the concentration at first"); Is(end < peak - 2 && end > start + 2, $"darker, then slightly lighter: {start} {peak} {end}");
            Is(First(Word(b, 4, 3)) < Cell(b, 4, 4), "pulling out: lighter, then slightly darker");
            double total = 0.0324 * 60 / 30, no2 = end / 1000; Close((total - no2) / 2 / (no2 * no2), 165, 8, "Kc is the same after squeezing");
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("equilibrium-chromate: acid and base shift the colour both ways", () =>
        {
            foreach (var (acid, volume) in new[] { (0.0, 15.0), (0.75, 16), (1.5, 15), (-2, 20), (5, 20) })
            {
                var (o, ph) = ChromateEquilibrium.Solve(acid, volume); double cr = 1.5 / volume, h = Math.Pow(10, -ph), y = o * cr / 2, x = cr - 2 * y;
                Close(h - 1e-14 / h + 2 * y, acid / volume, 1e-6, "acid is conserved"); if (x > 1e-6 && y > 1e-9) Close(Math.Log10(y / (x * x * h * h)), Math.Log10(4.2e14), 0.02, "K");
            }
            var b = new Bench("equilibrium-chromate"); var add = b.E.Controls.First(c => c.Id == "add");
            void Add(int times) { for (int i = 0; i < times; i++) b.Press("add").Until(() => add.Enabled()).Wait(1.5); b.Record(); }
            Add(4); b.Pick("liquid", "Base (OH⁻)"); Add(5); b.Pick("tube", "B (dichromate)"); Add(4); b.Pick("liquid", "Acid (H⁺)"); Add(5);
            Is(Word(b, 0, 3) == "Yellow" && Word(b, 0, 4) == "Orange" && Word(b, 1, 4) == "Yellow", "tube A goes both ways"); Is(Word(b, 2, 3) == "Orange" && Word(b, 2, 4) == "Yellow" && Word(b, 3, 4) == "Orange", "tube B goes both ways");
            Is(Word(b, 0, 1) == "2 cm³ acid", Word(b, 0, 1)); Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("equilibrium-kc: the table always gives the real Kc, and only temperature changes it", () =>
        {
            foreach (var (name, kc, falls) in new[] { ("H₂ + I₂ ⇌ 2HI", 54.0, 0.9), ("2SO₂ + O₂ ⇌ 2SO₃", 280, 0.35), ("N₂ + 3H₂ ⇌ 2NH₃", 0.06, 0.45) })
            {
                var b = new Bench("equilibrium-kc", 4); if (name != "H₂ + I₂ ⇌ 2HI") b.Pick("reaction", name);
                var go = b.E.Controls.OfType<LabButton>().First(c => c.Id == "go"); bool Rest() => go.Caption == "Make this change"; int[] nu = name[0] == 'H' ? new[] { 1, 1, 2 } : name[0] == '2' ? new[] { 2, 1, 2 } : new[] { 1, 3, 2 };
                double K(int row) => Math.Pow(Cell(b, row, 5), nu[2]) / Math.Pow(Cell(b, row, 3), nu[0]) / Math.Pow(Cell(b, row, 4), nu[1]);
                double began = b.E.Table.Rows.Count; b.Until(Rest, 120).Record(); int n = 0; Close(K(0) / kc, 1, 0.06, name);
                foreach (string c in new[] { "Add first reactant", "Remove product", "Push piston in", "Pull piston out", "Add a catalyst" }) { b.Pick("change", c).Press("go").Until(Rest, 120).Record(); Close(K(++n) / kc, 1, 0.06, name + " after " + c); }
                b.Pick("change", "Heat by 50 K").Press("go").Until(Rest, 120).Record(); Is(K(6) < kc * falls * 1.06, $"{name}: heating lowers Kc: {K(6)}");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("equilibrium-kc: a disturbance changes the rates and concentrations as in NSC graphs", () =>
        {
            var b = new Bench("equilibrium-kc", 1); b.Pick("reaction", "N₂ + 3H₂ ⇌ 2NH₃"); b.Pick("show", "Rate"); var go = b.E.Controls.OfType<LabButton>().First(c => c.Id == "go"); bool Rest() => go.Caption == "Make this change";
            (double f, double r) Jump(string c) { b.Until(Rest, 120).Pick("change", c); double was = b.E.Graph().Series[0].Points.Last().y; b.Press("go"); var g = b.E.Graph().Series; return (g[0].Points.Last().y / was, g[1].Points.Last().y / was); }
            var (f, r) = Jump("Add a catalyst"); Close(f, 4, 0.1, "catalyst, forward"); Close(r, 4, 0.1, "catalyst, reverse");
            (f, r) = Jump("Push piston in"); Close(f, 16, 0.6, "half the volume, forward"); Close(r, 4, 0.2, "half the volume, reverse");
            (f, r) = Jump("Heat by 50 K"); Is(f > 1.5 && r > f * 1.5, "heating raises both rates, the endothermic one more"); (f, r) = Jump("Remove product"); Close(f, 1, 0.02, "forward unchanged"); Close(r, 0.25, 0.02, "reverse drops");
            for (int seed = 1; seed <= 8; seed++) { var m = new Bench("equilibrium-kc", seed); var again = m.E.Controls.OfType<LabButton>().First(c => c.Id == "go"); m.Until(() => again.Enabled(), 120).Press("mystery"); Is(m.Read("Temperature") == "?" && !m.E.Message.Contains("K") , "the mystery stays secret: " + m.E.Message); m.Q("Reading the graphs").Pick(m.Q("Reading the graphs").Right); Is(m.Read("Temperature") != "?", "then it is shown"); }
        });
        yield return ("haber-process: yields are realistic and both targets can be reached", () =>
        {
            // Published equilibrium percentages (Larson and Dodge), with room for the ideal gas simplification.
            foreach (var (t, p, y) in new[] { (400, 200, 38.0), (450, 200, 27.0), (500, 200, 18.0), (500, 100, 10.6), (400, 100, 25.0) }) Close(HaberProcess.Yield(t, p), y, 3.5, $"yield at {t} °C and {p} atm");
            var b = new Bench("haber-process"); var run = b.E.Controls.First(c => c.Id == "run"); void Day(double t, double p, string c) => b.Set("temp", t).Set("press", p).Pick("catalyst", c).Press("run").Until(() => run.Enabled()).Record();
            Day(300, 400, "None"); Day(450, 200, "Iron"); Day(300, 200, "Iron"); Day(600, 400, "Iron"); Day(450, 400, "Iron");
            Is(Cell(b, 0, 4) < 5, "nothing without a catalyst"); Is(Cell(b, 1, 4) >= 1000 && Cell(b, 1, 5) >= 1, "the usual settings reach both targets"); Is(Cell(b, 2, 4) < 200, "too cold is too slow"); Is(Cell(b, 3, 5) < 0 && Cell(b, 4, 5) < Cell(b, 1, 5), "too hot or too high a pressure costs too much");
            Is(HaberProcess.OnePass(450, 200, true) < HaberProcess.Yield(450, 200), "one pass never beats equilibrium"); Is(b.AnswerAll() == b.E.Total, "full marks");
        });
    }
}
