using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Chooses the right option of every step until the steps are done. Returns how many there were.</summary>
    static int Solve9(Bench b, Ns9Steps s) { int n = 0; while (!s.Finished) { if (++n > 200) throw new Exception(b.E.Id + ": the steps never end"); b.Pick("pick", s.Now.Options[s.Now.Right]).Press("check").Wait(0.1); } return n; }
    /// <summary>Every step gives its own help for each wrong option, never the same words twice, and the wrong one doesn't move on.</summary>
    static void Steps9(Bench b, Ns9Steps s)
    {
        int guard = 0;
        while (!s.Finished)
        {
            if (++guard > 200) throw new Exception(b.E.Id + ": the steps never end"); var m = s.Now; int done = s.Done;
            Is(m.Options.Distinct().Count() == m.Options.Length && m.Options.Length >= 2, $"{b.E.Id}: options of '{m.Ask}'");
            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { Is(m.Help[i].Length > 8, $"{b.E.Id}: '{m.Options[i]}' needs help for '{m.Ask}'"); b.Pick("pick", m.Options[i]).Press("check"); Is(s.Done == done && b.E.Message == m.Help[i], $"{b.E.Id}: a wrong choice stays on the step: {b.E.Message}"); }
            b.Pick("pick", m.Options[m.Right]).Press("check").Wait(0.1); Is(s.Done == done + 1, $"{b.E.Id}: the right choice moves on from '{m.Ask}'");
        }
    }

    public static IEnumerable<(string, Action)> Grade9()
    {
        yield return ("grade 9 shelf: every item stands under a topic of the Grade 9 ATP with its strand, and on no other shelf", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var e in all)
            {
                Is(e is IGrade9 == Grades.Of(e).SequenceEqual(new[] { 9 }), e.Id + ": its shelf");
                if (e is IGrade9) Is(Grades.OrderIn9(e) >= 0 && Grades.Grade9Topics[Grades.OrderIn9(e)].strand == e.Subject && e.Id.StartsWith("ns9-"), e.Id + ": its topic and strand"); else Is(Grades.OrderIn9(e) == -1, e.Id + " is not in Grade 9");
            }
            Is(Grade9Lab.All.Length == all.Count(e => e is IGrade9), "every Grade 9 item is in the list");
        });
        yield return ("ns9-circuit-predictor: every change gives what the physics says, and a careful learner gets all four", () =>
        {
            const int up = 1, down = 2, same = 3, zero = 4;
            var want = new Dictionary<string, int[]>        // A₁, V₁, V₂ or A₂, bulb 1
            {
                ["0 Add one more bulb in series"] = new[] { down, same, down, down }, ["0 Add one more cell in series"] = new[] { up, up, up, up },
                ["0 Open the switch"] = new[] { zero, same, zero, zero }, ["0 Move the ammeter to the other side of the bulbs"] = new[] { same, same, same, same },
                ["1 Add one more bulb in parallel"] = new[] { up, same, same, same }, ["1 Take out bulb 2"] = new[] { down, same, same, same },
                ["1 Add one more cell in series"] = new[] { up, up, up, up }, ["1 Open the main switch"] = new[] { zero, same, zero, zero },
            };
            int seen = 0;
            for (int n = 0; n < 2; n++) foreach (var c in n == 0 ? Ns9CircuitPredictor.Series : Ns9CircuitPredictor.Parallel)
            {
                var b = new Bench("ns9-circuit-predictor", 4); var e = (Ns9CircuitPredictor)b.E;
                if (n == 1) b.Pick("network", "Bulbs in parallel"); if (c != (n == 0 ? Ns9CircuitPredictor.Series : Ns9CircuitPredictor.Parallel)[0]) b.Pick("change", c.Name);
                var a = e.Answers(); Is(a.SequenceEqual(want[n + " " + c.Name]), $"{n} {c.Name}: {string.Join(",", a)}"); seen++;
                b.Press("make"); Is(e.Message.StartsWith("Make all four"), "predictions come first");
                for (int i = 0; i < 4; i++) b.Pick("guess" + i, Ns9CircuitPredictor.Trends[a[i]]);
                string before = b.Read("A₁"); b.Press("make").Wait(1); Is(e.Message.StartsWith("All 4"), e.Message); Is((before == b.Read("A₁")) == (a[0] == same), c.Name + ": A₁ " + before + " " + b.Read("A₁"));
                foreach (var w in c.Wrong) { b.Pick("pick", w.Item1).Press("check"); Is(e.Message == w.Item2, e.Message); }
                b.Pick("pick", c.Right).Press("check"); Is(e.Table.Rows.Count == 1 && e.Table.Rows[0][2].Number == 4, c.Name + " is recorded: " + e.Message);
                b.Press("again").Wait(0.3); Is(b.Read("A₁") == before, c.Name + ": the circuit is as it was");
            }
            Is(seen == want.Count, "every change is checked");
            var x = new Bench("ns9-circuit-predictor", 1); Is(x.Read("A₁") == "0,30 A" && x.Read("V₁") == "3,0 V" && x.Read("V₂ or A₂") == "1,5 V", x.Read("A₁") + x.Read("V₁") + x.Read("V₂ or A₂"));
            x.Pick("network", "Bulbs in parallel").Wait(0.4); Is(x.Read("A₁") == "1,20 A" && x.Read("V₂ or A₂") == "0,60 A", x.Read("A₁") + x.Read("V₂ or A₂"));
        });
        yield return ("ns9-circuit-drawer: the right diagram earns 5, and each wrong part gets its own help", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("ns9-circuit-drawer", seed); var e = (Ns9CircuitDrawer)b.E; var o = new[] { Ns9CircuitDrawer.CellsOf, Ns9CircuitDrawer.SwitchOf, Ns9CircuitDrawer.BulbsOf, Ns9CircuitDrawer.AmmeterOf, Ns9CircuitDrawer.VoltmeterOf };
                for (int turn = 0; turn < 3; turn++)
                {
                    var a = e.Answers(); b.Press("check"); Is(e.Message.StartsWith("0 out of 5. Something is still missing"), e.Message);
                    for (int i = 0; i < 5; i++) b.Pick("part" + i, o[i][a[i]]);
                    for (int i = 0; i < 5; i++) for (int w = 1; w < o[i].Length; w++) if (w != a[i]) { b.Pick("part" + i, o[i][w]).Press("check"); Is(e.Message == "4 out of 5. " + Ns9CircuitDrawer.Help(i, w, a[i]), e.Message); b.Pick("part" + i, o[i][a[i]]); }
                    b.Press("check"); Is(e.Solved, e.Message); b.Press("new"); Is(!e.Solved, "a new circuit");
                }
            }
        });
        yield return ("ns9-resistance-graph: the given wire matches, every other one gives a hint, and the variable and conclusion are marked", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("ns9-resistance-graph", seed); var e = (Ns9ResistanceGraph)b.E; string[] id = { "stuff", "thick", "length" };
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, 3).Where(i => e.Free[i]).ToArray();
                    void Put(int k, int o) => b.Pick(id[k], e.Controls.OfType<LabChoice>().First(c => c.Id == id[k]).Options[o]);
                    foreach (int f in free)
                    {
                        foreach (int g in free) Put(g, g == f ? 1 - t[g] : t[g]);
                        b.Press("draw").Until(() => !e.Running, 8); Is(!e.Matched && e.Message.Contains("You need a wire with"), e.Message);
                    }
                    foreach (int g in free) Put(g, t[g]); b.Press("draw").Until(() => !e.Running, 8); Is(e.Matched, e.Message);
                    b.Pick("independent", Ns9ResistanceGraph.Independents[2]).Pick("conclusion", Ns9ResistanceGraph.Conclusions[0]); e.Record(); Is(e.Message.Contains("dependent variable"), e.Message);
                    b.Pick("independent", Ns9ResistanceGraph.Independents[e.GraphKind]).Pick("conclusion", Ns9ResistanceGraph.Conclusions[e.GraphKind * 2 + 1]); int n = e.Table.Rows.Count; e.Record(); Is(e.Table.Rows.Count == n, "a wrong conclusion is not recorded");
                    b.Pick("conclusion", Ns9ResistanceGraph.Conclusions[e.GraphKind * 2]).Record().Press("next");
                }
            }
            var w = new Ns9ResistanceGraph.Setup(0, new[] { 0, 0, 1 }); Close(w.R(100), 15.56, 0.02, "1 m of thin nichrome"); Close(w.R(50) * 2, w.R(100), 1e-9, "R is proportional to length");
            var d = new Ns9ResistanceGraph.Setup(1, new[] { 1, 0, 1 }); Close(d.R(0.4) * 4, d.R(0.2), 1e-9, "twice as thick has a quarter of the resistance");
        });
        yield return ("ns9-electricity-bill: every kind of sum gives power × time × price, and every slip has its help", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
            {
                var b = new Bench("ns9-electricity-bill", seed); var e = (Ns9ElectricityBill)b.E;
                foreach (var k in Ns9ElectricityBill.Kinds)
                {
                    b.Pick("kind", k); var p = e.Now; double kw = p.What.Watts / 1000.0;
                    if (p.Kind == 0) Close(p.Answer, kw * p.Hours * p.Days * p.Price, 0.006, "the cost"); else if (p.Kind == 1) Close(p.Answer * kw * p.Price, p.Voucher, 0.006, "the voucher"); else Close(p.Answer, 0.05 * p.Hours * 30 * p.Price, 0.006, "the saving");
                    Steps9(b, e.Steps); Is(e.Message.Contains(p.Kind == 1 ? "lasts" : Ns9ElectricityBill.Rand(p.Answer)), e.Message); b.Wait(5); b.Press("new"); Solve9(b, e.Steps);
                }
                Is(e.Solved == 6, "six problems solved");
            }
        });
        yield return ("ns9-force-sorter: seven pictures, each with its force, its kind and its pair", () =>
        {
            var b = new Bench("ns9-force-sorter", 3); var e = (Ns9ForceSorter)b.E;
            for (int i = 0; i < Ns9ForceSorter.Cases.Length; i++) { Is(e.Steps.All[1].Right == (e.Now.Field ? 1 : 0), e.Now.Name); Steps9(b, e.Steps); b.Wait(2); b.Press("next"); }
            Is(e.Solved == 7 && Ns9ForceSorter.Cases.Count(c => c.Field) == 3, "three field forces");
        });
        yield return ("ns9-mass-weight: the mass stays, the weight is m × g, and the jump is the highest on the Moon", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("ns9-mass-weight", seed); var e = (Ns9MassWeight)b.E; var high = new double[3];
                for (int i = 0; i < 3; i++) { if (i > 0) b.Pick("place", Ns9MassWeight.Places[i]); Close(e.Weight, 50 * Ns9MassWeight.G[i], 1e-9, "the weight"); Is(b.Read("Mass") == "50 kg", b.Read("Mass")); b.Press("jump"); for (double t = 0; t < 4; t += 0.02) { e.Step(0.02); high[i] = Math.Max(high[i], e.Scene.Props.First(p => p.Model.Name == "Learner").At.Y); } b.Record(); }
                Is(high[1] > high[2] && high[2] > high[0] && high[0] > 0.3, "the jumps: " + string.Join(", ", high));
                b.Pick("mode", "Calculate"); for (int k = 0; k < 4; k++) { Is(b.Read("Weight") == "?", "the weight is hidden"); double sum = e.Sum; Steps9(b, e.Steps); Close(sum, k % 2 == 0 ? e.Weight : e.Weight / Ns9MassWeight.G[Array.IndexOf(Ns9MassWeight.Places, e.Controls.OfType<LabChoice>().First(c => c.Id == "place").Picked)], 1e-9, "the sum"); b.Press("new"); }
            }
        });
        yield return ("ns9-magnet-field: lines leave the north pole, unlike poles pull and like poles push, and the field is zero between like poles", () =>
        {
            Is(Ns9MagnetField.Field(0, 1, new V3(0, 1, 0)).X > 0, "above one magnet with N on the left, the field points right, to S"); Is(Ns9MagnetField.Field(0, 1, new V3(-1.5, 0, 0)).X < 0, "the field leaves N");
            Is(Ns9MagnetField.Field(1, 1.5, V3.Zero).X > 0.5, "from N across to S"); foreach (int w in new[] { 2, 3 }) Close(Ns9MagnetField.Field(w, 1.5, V3.Zero).Length, 0, 1e-9, "no field in the middle");
            var b = new Bench("ns9-magnet-field", 2); var e = (Ns9MagnetField)b.E;
            for (int w = 0; w < 4; w++) { Is(e.Way == w, "the arrangement"); double g = e.GapNow; Steps9(b, e.Steps); b.Wait(8); if (w > 0) Is(e.GapNow < g == (w == 1), $"way {w}: the gap goes from {g} to {e.GapNow}"); Is(e.Scene.Shapes[1].Visible && e.Scene.Shapes[1].Triangles.Length > 300, "the lines are drawn"); b.Press("next"); }
        });
        yield return ("ns9-lightning: both stories can be told link by link", () =>
        {
            var b = new Bench("ns9-lightning", 5); var e = (Ns9Lightning)b.E; Steps9(b, e.Steps); b.Wait(4); b.Press("other"); Steps9(b, e.Steps); b.Wait(4); Is(e.Solved == 2, "both are done"); b.Press("again"); Is(!e.Steps.Finished, "start again");
        });
        yield return ("ns9-lemon-cell: only two different metals work, and two lemons are enough for the LED", () =>
        {
            var b = new Bench("ns9-lemon-cell", 3); var e = (Ns9LemonCell)b.E; Close(e.Volts, 0.9, 1e-9, "one lemon"); Is(!e.Lit, "one is not enough"); b.Wait(1).Record();
            b.Set("count", 2).Wait(1); Is(e.Lit && b.Read("LED") == "on", "two lemons"); b.Record().Set("count", 4).Pick("pair", "Copper and copper").Wait(1); Is(!e.Lit && e.Volts == 0, "two strips of copper"); b.Record().Pick("pair", "Zinc and iron").Wait(1); Is(!e.Lit && e.Volts > 1, "zinc and iron");
        });
        yield return ("ns9-power-station: four chains, all with a turbine, a generator and two transformers, and the house lights up at the end", () =>
        {
            var b = new Bench("ns9-power-station", 3); var e = (Ns9PowerStation)b.E; var house = e.Scene.Props.First(p => p.Model.Name == "GridHouse");
            foreach (var s in Ns9PowerStation.Stations) { b.Wait(0.2); Is(house["Windows"].Glow == 0, s + ": dark at first"); Is(e.Chain.Length == e.Steps.All.Length && e.Chain.Contains("Turbine") && e.Chain.Contains("Generator") && e.Chain.Count(c => c.Contains("transformer")) == 2, s); Steps9(b, e.Steps); b.Wait(2); Is(house["Windows"].Glow > 0.5, s + ": the light is on"); b.Press("next"); }
            Is(e.Solved == 4, "all four");
        });
        yield return ("ns9-safe-plug: brown right, blue left, green and yellow on top, and the breaker trips in both faults", () =>
        {
            var b = new Bench("ns9-safe-plug", 3); var e = (Ns9SafePlug)b.E; for (int i = 0; i < 3; i++) Is(e.Steps.All[i].Right == i && e.Steps.All[i].Ask.Contains(new[] { "brown", "blue", "green and yellow" }[i]), "the wires");
            for (int i = 0; i < 3; i++) { Steps9(b, e.Steps); b.Wait(1); if (i > 0) Is(e.Scene.Signs.Any(s => s.Visible && s.Text == "Tripped: off"), "the breaker trips"); b.Press("next"); } Is(e.Solved == 3, "all three");
        });
        yield return ("ns9-rock-cycle, ns9-earth-layers, ns9-ore-to-metal: every step has help, and the scenes follow", () =>
        {
            var b = new Bench("ns9-rock-cycle", 3); var r = (Ns9RockCycle)b.E; Steps9(b, r.Steps); b.Wait(3); Is(r.Scene.Signs.Count(s => s.Visible) >= 7, "every change has its name on the picture"); b.Press("other"); Steps9(b, r.Steps); Is(r.Solved == 2 && Ns9RockCycle.Kinds.Select((_, k) => Ns9RockCycle.Rocks.Count(x => x.Kind == k)).All(n => n == 2), "two rocks of each kind");
            b = new Bench("ns9-earth-layers", 3); var l = (Ns9EarthLayers)b.E; Is(b.Read("State") == "solid", "the crust"); Steps9(b, l.Steps); b.Wait(3); Is(b.Read("State") == "solid metal", b.Read("State")); b.Set("depth", 4000).Wait(3); Is(b.Read("State") == "liquid metal", "the outer core");
            for (double km = 10; km <= 6370; km += 10) Is(Ns9EarthLayers.Heat(km) > Ns9EarthLayers.Heat(km - 10), "hotter and hotter at " + km);
            b = new Bench("ns9-ore-to-metal", 3); var o = (Ns9OreToMetal)b.E; for (int i = 0; i < 3; i++) { Steps9(b, o.Steps); b.Wait(4); b.Press("next"); } Is(o.Solved == 3, "all three jobs");
        });
        yield return ("ns9-atmosphere: the temperature falls, rises, falls and rises again, and the steps take the learner up", () =>
        {
            for (int k = 1; k <= 120; k++) { double d = Ns9Atmosphere.Heat(k) - Ns9Atmosphere.Heat(k - 1); int l = Ns9Atmosphere.LayerAt(k); Is(l == 0 || l == 2 ? d < 0 : d >= 0, $"at {k} km: {d}"); }
            var b = new Bench("ns9-atmosphere", 3); var e = (Ns9Atmosphere)b.E; Steps9(b, e.Steps); b.Wait(4); Is(b.Read("Height") == "110 km", b.Read("Height")); foreach (var l in Ns9Atmosphere.Layers) Is(e.Scene.Signs.Any(s => s.Text == l), l);
        });
        yield return ("ns9-greenhouse: more carbon dioxide gives a higher temperature, which is recorded only when it is steady", () =>
        {
            var b = new Bench("ns9-greenhouse", 3); var e = (Ns9Greenhouse)b.E; b.Record(); double last = -99;
            foreach (var l in Ns9Greenhouse.Levels) { b.Pick("level", l); if (e.Table.Rows.Count == 1) { int n = e.Table.Rows.Count; b.Wait(0.1); e.Record(); Is(e.Table.Rows.Count == n, "not steady yet"); } b.Wait(8).Record(); Is(e.Temperature > last, l + ": warmer than before"); last = e.Temperature; }
            Is(e.Scene.Dots.Count <= 400, "dots: " + e.Scene.Dots.Count); b.Pick("mode", "Explain it"); Steps9(b, e.Steps);
        });
        yield return ("ns9-spheres, ns9-star-life: every event has two different spheres, and both stars live and die", () =>
        {
            var b = new Bench("ns9-spheres", 3); var s = (Ns9Spheres)b.E; for (int i = 0; i < Ns9Spheres.Events.Length; i++) { Is(s.Now.From != s.Now.To, s.Now.Name); Steps9(b, s.Steps); b.Wait(0.5).Press("next"); } Is(s.Solved == 7 && Enumerable.Range(0, 4).All(k => Ns9Spheres.Events.Any(e => e.From == k || e.To == k)), "every sphere is in an event");
            b = new Bench("ns9-star-life", 3); var l = (Ns9StarLife)b.E; for (int i = 0; i < 2; i++) { Steps9(b, l.Steps); b.Wait(4); Is(l.Scene.Signs.Any(x => x.Text == (i == 0 ? "White dwarf" : "Black hole or neutron star")), "how it ends"); b.Set("age", 2).Wait(1); Is(l.Scene.Signs.Any(x => x.Text == "Main-sequence star"), "back in time"); b.Press("other"); } Is(l.Solved == 2, "both stars");
        });
        yield return ("ns9-two-marks: every explanation has a cause, an effect and help, and every term is right", () =>
        {
            foreach (var id in Grade9Lab.All.Select(m => m()).OfType<Ns9TwoMarks>().Select(e => e.Id))
            {
                var b = new Bench(id, 3); var e = (Ns9TwoMarks)b.E; Is(e.Terms.Select(t => t.Word).Distinct().Count() == e.Terms.Length && e.Terms.All(t => !t.Meaning.ToLower().Contains(t.Word.ToLower()) && !t.Near.Contains(t.Word)), id + ": the terms");
                for (int i = 0; i < e.Whys.Length; i++) { Steps9(b, e.Steps); b.Press("next"); } Is(e.WhysDone == e.Whys.Length, "all explanations"); b.Pick("mode", "Name the term"); for (int i = 0; i < e.Terms.Length / 5; i++) { Steps9(b, e.Steps); b.Press("next"); } Is(e.TermsDone == e.Terms.Length / 5 * 5, "all terms");
            }
        });
        yield return ("ns9-formulae: the units match their formulae, wrong numbers get help, and right ones build the compound", () =>
        {
            foreach (var c in Ns9Formulae.Compounds) Is(Ns9Atoms.Count(c.Formula, c.A) == c.Na && Ns9Atoms.Count(c.Formula, c.B) == c.Nb && Ns9Atoms.Unit(c.Formula).Length == c.Na + c.Nb, c.Formula);
            for (int seed = 1; seed <= 4; seed++) { var q = new Bench("ns9-formulae", seed); Steps9(q, ((Ns9Formulae)q.E).Steps); }
            var b = new Bench("ns9-formulae", 3); var e = (Ns9Formulae)b.E; b.Pick("job", "Build a compound");
            for (int i = 0; i < Ns9Formulae.Compounds.Length; i++) { b.Press("build"); Is(e.Built == i, "the first numbers are wrong"); b.Set("a", 0).Press("build"); Is(e.Message.Contains("both"), e.Message); if (e.Now.Na <= 2 && e.Now.Nb <= 2) { b.Set("a", 2 * e.Now.Na).Set("b", 2 * e.Now.Nb).Press("build"); Is(e.Message.Contains("smallest"), e.Message); } b.Set("a", e.Now.Na).Set("b", e.Now.Nb).Press("build").Wait(1); Is(e.Built == i + 1 && e.Scene.Signs.Any(s => s.Text == e.Now.Formula), e.Now.Name); b.Press("next"); }
            b.Pick("job", "Read a formula"); Steps9(b, e.Steps); b.Wait(0.1);
        });
        yield return ("ns9-equation-builder: each balance has the same atoms on both sides, and only the smallest numbers pass", () =>
        {
            var b = new Bench("ns9-equation-builder", 3); var e = (Ns9EquationBuilder)b.E;
            for (int i = 0; i < Ns9EquationBuilder.Reactions.Length; i++)
            {
                var r = e.Now; var all = r.Left.Concat(r.Right).ToArray(); foreach (var x in Ns9Atoms.Elements(all)) Is(r.Left.Select((f, k) => r.Balance[k] * Ns9Atoms.Count(f, x)).Sum() == r.Right.Select((f, k) => r.Balance[k + r.Left.Length] * Ns9Atoms.Count(f, x)).Sum(), r.Words + ": " + x);
                Steps9(b, e.Steps); if (r.Balance.All(n => n == 1)) { Is(e.Balanced, "balanced from the start"); b.Press("next"); continue; }
                b.Press("balance"); Is(!e.Balanced && e.Message.StartsWith("Count the"), e.Message); if (r.Balance.Max() <= 2) { for (int k = 0; k < all.Length; k++) b.Set("n" + k, 2 * r.Balance[k]); b.Press("balance"); Is(!e.Balanced && e.Message.Contains("smallest"), e.Message); }
                for (int k = 0; k < all.Length; k++) b.Set("n" + k, r.Balance[k]); b.Press("balance").Wait(0.2); Is(e.Balanced, e.Message); b.Press("next");
            }
            Is(e.Solved == 6, "all six");
        });
        yield return ("ns9-burn-in-oxygen: the oxides of non-metals are acidic, and a row needs the whole test", () =>
        {
            var b = new Bench("ns9-burn-in-oxygen", 3); var e = (Ns9BurnInOxygen)b.E; Is(Ns9BurnInOxygen.Fuels.Where(f => f.Kind == "non-metal").All(f => f.Ph < 7) && Ns9BurnInOxygen.Fuels.Where(f => f.Kind == "metal").All(f => f.Ph >= 7), "the pH");
            foreach (var f in Ns9BurnInOxygen.Fuels) { b.Pick("fuel", f.Name); e.Record(); Is(e.Message.StartsWith("First burn"), e.Message); b.Press("lower").Wait(3); Steps9(b, e.Steps); b.Wait(3); Is(b.Read("pH") == Quest.Text.Num(f.Ph), b.Read("pH")); b.Record(); } Is(e.Table.Rows.Count == 4 && b.AnswerAll() == e.Questions.Sum(q => q.Marks), "all rows and questions");
        });
        yield return ("ns9-rust: only the nails with water and oxygen rust, and salt makes it faster", () =>
        {
            var b = new Bench("ns9-rust", 3); var e = (Ns9Rust)b.E; e.Record(); Is(e.Table.Rows.Count == 0 && e.Message.Contains("14"), e.Message); b.Set("days", 14).Wait(5); foreach (var t in Ns9Rust.Tubes) b.Pick("tube", t).Record(); var m = e.Table.Numbers("Increase in mass"); Is(m[0] == 0 && m[1] == 0 && m[2] == 42 && m[3] == 98 && m[4] == 0, string.Join(" ", m)); Steps9(b, e.Steps);
        });
        yield return ("ns9-ph-graph: the pH rises, is 7 at 20 ml, and the scale gives the right word", () =>
        {
            for (int v = 1; v <= 40; v++) Is(Ns9PhGraph.Ph(v) > Ns9PhGraph.Ph(v - 1), $"at {v} ml"); Close(Ns9PhGraph.Ph(0), 1, 1e-9, "the acid"); Close(Ns9PhGraph.Ph(20), 7, 1e-9, "neutral"); Is(Ns9PhGraph.Ph(40) < 13, "the base");
            var b = new Bench("ns9-ph-graph", 3); var e = (Ns9PhGraph)b.E; foreach (var v in new[] { 0, 10, 18, 20, 22, 30 }) b.Set("volume", v).Wait(7).Record(); Is(e.Table.Rows[3][2].Text == "neutral" && e.Table.Rows[2][2].Text == "acidic" && e.Table.Rows[4][2].Text == "basic", "the words"); Is(e.Graph().Draw().Marks.Count == 1, "a graph"); b.Pick("mode", "The pH scale"); Steps9(b, e.Steps);
        });
        yield return ("ns9-neutralise, ns9-acid-rain: the acid ends at pH 7, and the rain turns sour and cleaner again", () =>
        {
            var b = new Bench("ns9-neutralise", 3); var e = (Ns9Neutralise)b.E; Close(e.PhNow, 1, 1e-9, "acid"); Steps9(b, e.Steps); b.Wait(8); Close(e.PhNow, 7, 0.05, "neutral"); b.Press("next"); Steps9(b, e.Steps); Is(e.Solved == 2, "both jobs");
            b = new Bench("ns9-acid-rain", 3); var r = (Ns9AcidRain)b.E; while (r.Steps.Done < 4) b.Pick("pick", r.Steps.Now.Options[r.Steps.Now.Right]).Press("check"); b.Wait(5); Close(r.PhNow, 4.1, 0.05, "acid rain"); Steps9(b, r.Steps); b.Wait(5); Close(r.PhNow, 5.4, 0.05, "after the filter"); b.Press("again"); Steps9(b, r.Steps);
        });
        yield return ("ns9-build-cell, ns9-body-systems, ns9-oxygen-journey, ns9-digestion, ns9-reproduction: every step has its help, and every job can be finished", () =>
        {
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("ns9-build-cell", seed); var c = (Ns9BuildCell)b.E; for (int i = 0; i < 3; i++) { Steps9(b, c.Steps); b.Wait(0.5).Press("next"); } Is(c.Solved == 3, "both cells and the differences");
                b = new Bench("ns9-body-systems", seed); var s = (Ns9BodySystems)b.E; Is(s.Steps.All.Length == 12, "two steps for each system"); Steps9(b, s.Steps); b.Pick("look", "Respiratory system").Wait(0.1); Is(s.Scene.Signs.Any(x => x.Text == "Respiratory system"), "look again");
                b = new Bench("ns9-oxygen-journey", seed); var o = (Ns9OxygenJourney)b.E; while (!o.Steps.Finished) { b.Pick("pick", o.Steps.Now.Options[o.Steps.Now.Right]).Press("check").Wait(3); } Is(o.Scene.Signs.Any(x => x.Text == "carbon dioxide"), "the way back"); b.Press("again"); Steps9(b, o.Steps);
                b = new Bench("ns9-digestion", seed); var d = (Ns9Digestion)b.E; for (int i = 0; i < 2; i++) { Steps9(b, d.Steps); b.Wait(2).Press("next"); } Is(d.Solved == 2, "food and nutrients");
                b = new Bench("ns9-reproduction", seed); var r = (Ns9Reproduction)b.E; for (int i = 0; i < 4; i++) { Steps9(b, r.Steps); b.Wait(1).Press("next"); } Is(r.Solved == 4, "all four parts");
            }
            for (int day = 2; day <= 28; day++) { double x = Ns9Reproduction.Lining(day) - Ns9Reproduction.Lining(day - 1); Is(day <= 5 || day > 26 ? x < 0 : x > 0, "the lining on day " + day); }
        });
        yield return ("ns9-heart-rate: the pulse rises with exercise and falls afterwards, and the fit learner recovers sooner", () =>
        {
            for (int w = 0; w < 2; w++) { Close(Ns9HeartRate.Pulse(w, 0), w == 0 ? 62 : 78, 1e-9, "at rest"); for (double m = 2; m < 7; m += 0.5) Is(Ns9HeartRate.Pulse(w, m + 0.5) > Ns9HeartRate.Pulse(w, m), "running"); for (double m = 7; m < 15; m += 0.5) Is(Ns9HeartRate.Pulse(w, m + 0.5) < Ns9HeartRate.Pulse(w, m), "recovering"); }
            Is(Ns9HeartRate.Pulse(0, 10) - 62 < 0.5 * (Ns9HeartRate.Pulse(1, 10) - 78), "recovery"); var b = new Bench("ns9-heart-rate", 3); var e = (Ns9HeartRate)b.E; foreach (var m in new[] { 0, 2, 4, 6, 7, 9, 11, 15 }) b.Set("time", m).Wait(4).Record(); Is(e.Graph().Draw().Marks.Count == 2, "two sets of points"); Steps9(b, e.Steps);
        });
    }
}
