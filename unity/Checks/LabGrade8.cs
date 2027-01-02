using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Walks a trail: every wrong choice is refused with its own help, and the right ones finish the round.</summary>
    static void WalkTrail(Bench b, Grade8Trail t, string where)
    {
        while (!t.Finished)
        {
            var m = t.Moves[t.Done]; Is(m.Options.Distinct().Count() == m.Options.Length && m.Options.Length >= 2, $"{where}: the choices differ: {string.Join(" / ", m.Options)}"); int at = t.Done;
            for (int i = 0; i < m.Options.Length; i++)
            {
                if (i == m.Right) continue;
                Is(m.Help[i].Length > 10, $"{where}: '{m.Options[i]}' needs help"); b.Pick("pick", m.Options[i]); b.Press("check"); Is(t.Done == at && b.E.Message.Contains(m.Help[i]), $"{where}: {b.E.Message}");
            }
            b.Pick("pick", m.Options[m.Right]).Press("check"); Is(t.Done == at + 1 && b.E.Message.StartsWith("Right: "), $"{where}: {b.E.Message}"); b.Wait(0.3);
        }
    }

    public static IEnumerable<(string, Action)> NaturalSciences8()
    {
        yield return ("grade 8 shelf: every item stands under a topic of the Grade 8 ATP, and on no other shelf", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList(); Is(all.OfType<IGrade8>().Count() == NaturalSciences8Lab.All.Length, "the list holds every Grade 8 item");
            foreach (var e in all) { Is(Grades.On(e, 8) == (e is IGrade8), e.Id); if (e is IGrade8) { Is(Grades.Grade8Topics.Contains(e.Topic), e.Id + ": " + e.Topic); Is(Grades.Of(e).SequenceEqual(new[] { 8 }), e.Id + " is Grade 8 only"); } }
        });
        yield return ("circuit-symbols: every description can be drawn, and each mistake gets its help", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("circuit-symbols", seed); var e = (CircuitSymbols)b.E;
                void Put(int p, int s) { b.Pick("place", CircuitSymbols.Places[p]).Pick("symbol", CircuitSymbols.Names[s]).Press("put"); }
                for (int round = 0; round < 6; round++)
                {
                    var c = e.Now; bool two = c.Branches.Length > 0; var main = c.Main.ToList(); while (main.Count < (two ? 2 : 3)) main.Insert(0, CircuitSymbols.Wire);
                    main.Reverse(); int[] d = { c.Cells, main[0], main[1], two ? c.Branches[1] : main[2], two ? c.Branches[0] : 0 };      // another right order than Show me
                    Is(e.Mark(d) == (c.Marks, "", ""), c.Say + " " + e.Mark(d)); Is(c.Marks >= 3 && c.Marks <= 4, c.Say);
                    int[] With(int p, int s) { var x = (int[])d.Clone(); x[p] = s; return x; }
                    Is(e.Mark(With(0, c.Cells == CircuitSymbols.Cell1 ? CircuitSymbols.Cell2 : CircuitSymbols.Cell1)).code == "cell-count", "cells"); Is(e.Mark(With(0, 0)).code == "no-cells", "no cells");
                    if (two) { Is(e.Mark(With(4, 0)).code == "not-parallel", "one branch"); Is(e.Mark(With(4, CircuitSymbols.Wire)).code == "short-circuit", "short"); } else Is(e.Mark(With(4, CircuitSymbols.Bulb)).code == "not-series", "two branches");
                    int sw = Array.FindIndex(d, x => x == CircuitSymbols.Open || x == CircuitSymbols.Closed); if (sw > 0) Is(e.Mark(With(sw, d[sw] == CircuitSymbols.Open ? CircuitSymbols.Closed : CircuitSymbols.Open)).code == "switch-state", "switch");
                    if (sw > 0) Is(e.Mark(With(sw, CircuitSymbols.Wire)).code == "part-missing", "missing"); int wire = Array.IndexOf(d, CircuitSymbols.Wire); if (wire > 0) { Is(e.Mark(With(wire, CircuitSymbols.Ammeter)).code is "extra-part", "extra"); Is(e.Mark(With(wire, 0)).code == "gap", "gap"); }
                    if (round % 2 == 0) { for (int p = 0; p < 5; p++) if (d[p] != 0) Put(p, d[p]); b.Press("check"); } else { b.Press("check").Press("check").Press("show"); }
                    Is(e.Done && e.Mark(e.Drawn).help == "", e.Message); Is(e.Message.Contains(c.Flows ? "complete" : "open"), e.Message); b.Wait(0.5); Is(b.E.Scene.Dots.Count > 0 == c.Flows, "the charges move only on a complete path");
                    b.Press("new"); Is(!e.Done && e.Drawn.All(x => x == 0), "the next one starts empty");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("bulbs-series-parallel: the readings follow the circuit, and the investigation gives the right conclusion", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("bulbs-series-parallel", seed); b.Wait(1).Record(); b.Set("bulbs", 2).Wait(1).Record().Set("bulbs", 3).Wait(1).Record(); b.Pick("join", "In parallel").Wait(1).Record(); b.Set("bulbs", 2).Wait(1).Record();
                var t = b.E.Table; double I(int r) => t.Rows[r][3].Number; Is(I(0) > I(1) && I(1) > I(2) && I(3) > I(4) && I(4) > I(0), "series lowers the current and parallel raises it: " + string.Join(" ", t.Numbers("Current")));
                Close(I(1), 0.15, 0.011, "two bulbs in series"); Close(I(3), 0.9, 0.02, "three in parallel"); Is(t.Rows[0][4].Text == "Bright" && t.Rows[1][4].Text == "Dim" && t.Rows[2][4].Text == "Very dim" && t.Rows[3][4].Text == "Bright", "brightness");
                b.Press("switch").Wait(1); Is(b.Read("Bulbs") == "No light", "open switch"); b.E.Record(); Is(t.Rows.Count == 5, "no row with an open switch"); b.Press("switch"); Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("bulbs-series-parallel: every prediction can be walked and the circuit then shows it", () =>
        {
            var b = new Bench("bulbs-series-parallel", 2); var e = (BulbsSeriesParallel)b.E; b.Pick("kind", BulbsSeriesParallel.Kinds[1]);
            for (int k = 0; k < 5; k++) foreach (bool more in new[] { false, true })
            {
                e.Make(k, more); double i = e.Now.Current, l = e.Now.Bright(0); var t = e.Trail; WalkTrail(b, t, BulbsSeriesParallel.Changes[k]); double j = e.Now.Current, m = e.Now.Bright(0);
                Is(k == 0 ? j < i && m < l : k == 1 ? j > i && Math.Abs(m - l) < 0.03 * l : k == 2 ? j > i && m > l : k == 3 ? j == 0 && m == 0 : j < i && Math.Abs(m - l) < 0.03 * l, $"change {k}: {i} to {j}, {l} to {m}");
                b.Press("new"); Is(!t.Finished, "a new round");
            }
        });
        yield return ("light-rays: the angles are right, and every diagram can be labelled", () =>
        {
            Close(LightRays.Bent(30), 19.47, 0.01, "refraction"); var seen = new HashSet<string>();
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("light-rays", seed); var e = (LightRays)b.E; foreach (int a in new[] { 20, 40, 60 }) b.Set("angle", a == 40 ? 45 : a).Wait(0.1).Record(); Is(b.E.Table.Rows.All(r => r[1].Number == r[2].Number), "the two angles at a mirror are equal");
                b.Pick("kind", "Glass block").Record(); Is(b.E.Table.Rows[3][2].Number < b.E.Table.Rows[3][1].Number, "towards the normal in glass"); Is(b.AnswerAll() == b.E.Total, "full marks");
                b = new Bench("light-rays", seed); e = (LightRays)b.E; b.Pick("mode", "Label and explain"); for (int r = 0; r < 9; r++) { seen.Add(e.Trail.Moves[0].Ask); WalkTrail(b, e.Trail, "light-rays " + r); b.Press("new"); }
            }
            Is(seen.Count == 3, "mirror, block and prism take turns");
        });
        yield return ("light-colours: the shirt looks like the light that it reflects, and every one can be explained", () =>
        {
            Is(LightColours.Look(0, 1) == 1 && LightColours.Look(1, 3) == 4 && LightColours.Look(2, 0) == 2 && LightColours.Look(0, 4) == 4 && LightColours.Look(0, 0) == 0 && LightColours.Look(3, 3) == 3, "the colours");
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("light-colours", seed); var e = (LightColours)b.E; foreach (var l in LightColours.Lamps) { b.Pick("lamp", l).Record(); } Is(b.E.Table.Rows[0][2].Text == "Red" && b.E.Table.Rows[2][2].Text == "Black", "a red shirt"); Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (int k in new[] { 1, 3 }) { b.Pick("kind", LightColours.Kinds[k]); for (int r = 0; r < 8; r++) { WalkTrail(b, e.Trail, "light-colours " + b.E.Message); b.Press("new"); } }
            }
        });
        yield return ("particle-states: the particles spread out as the state changes, and every change can be explained", () =>
        {
            var b = new Bench("particle-states", 3); var e = (ParticleStates)b.E; var gap = new double[3]; var tall = new double[3];
            foreach (var (t, k) in new[] { (-30, 0), (40, 1), (160, 2) }) { b.Set("heat", t).Wait(8); gap[k] = e.Spacing; tall[k] = e.Height; Is(b.Read("State") == ParticleStates.States[k], b.Read("State")); b.Record(); }
            Is(tall[0] < 2.6 && tall[1] < 3.4 && tall[2] > 4.5, "only the gas fills the container: " + string.Join(" ", tall)); Is(gap[1] > gap[0] * 0.9 && gap[2] > gap[1] * 1.25, "the gas is spread out: " + string.Join(" ", gap)); Is(b.E.Scene.Dots.Select(d => d.Size).Distinct().Count() == 1, "no particle grows");
            b.Set("heat", -30).Wait(8); Is(e.Height < 2.6, "it freezes again: " + e.Height); Is(b.E.Table.Rows.Count == 3, "three states"); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", ParticleStates.Kinds[1]);
            for (int c = 0; c < 4; c++) for (int s = 0; s < ParticleStates.All.Length; s++) { e.Make(c, s); var t = e.Trail; WalkTrail(b, t, $"change {c} of {ParticleStates.All[s].Name}"); b.Wait(4); Is(b.Read("State") == ParticleStates.States[new[] { 1, 2, 1, 0 }[c]], "it ends as a " + b.Read("State")); }
        });
        yield return ("diffusion: a gas mixes faster than a liquid, heat makes both faster, and a solid does not mix", () =>
        {
            var b = new Bench("diffusion", 4); var e = (Diffusion)b.E; var times = new List<double>();
            for (int m = 0; m < 2; m++) for (int h = 0; h < 2; h++)
            {
                b.Pick("medium", Diffusion.Media[m]).Pick("heat", Diffusion.Heats[h]).Wait(1); Is(e.Crossed == 0, "the wall keeps them apart"); b.Press("go").Wait(Diffusion.Even(m, h) + 0.5); Is(e.Done, "the clock stops"); Is(e.Crossed > 0.25 && e.Crossed < 0.75, $"{Diffusion.Media[m]}: {e.Crossed} crossed"); times.Add(e.Clock); b.Record();
            }
            Is(times[1] < times[0] && times[3] < times[2] && times[0] < times[2], string.Join(" ", times)); b.Pick("medium", Diffusion.Media[2]).Press("go").Wait(20); Is(!e.Done && e.Crossed == 0, "a solid does not mix"); b.Press("stop").Record(); Is(b.E.Table.Rows.Count == 5, "five rows"); Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("atom-builder-8: every atom can be built, and each mistake gets its help", () =>
        {
            Is(string.Join(" ", AtomBuilder8.All.Select(x => x.Symbol)) == "H He Li Be B C N O F Ne Na Mg Al Si P S Cl Ar K Ca" && AtomBuilder8.All.Select(x => (x.Period, x.Group)).Distinct().Count() == 20, "20 elements, each in its own place"); var b = new Bench("atom-builder-8", 5); var e = (AtomBuilder8)b.E;
            for (int r = 0; r < 12; r++)
            {
                var g = e.Goal; b.Set("p", g.Z == 20 ? 19 : g.Z + 1).Press("test"); Is(!e.Right && e.Message.Contains("protons"), e.Message); b.Set("p", g.Z).Set("n", g.N + (g.N > 0 ? -1 : 1)).Press("test"); Is(!e.Right && e.Message.Contains("neutrons"), e.Message); b.Set("n", g.N).Press("test"); Is(!e.Right && e.Message.Contains("Not neutral"), e.Message);
                b.Set("e", g.Z).Press("test").Wait(0.2); Is(e.Right && b.E.Scene.Dots.Count == 2 * g.Z + g.N && b.E.Scene.Dots.Count(d => d.Colour == "DC2626") == g.Z, e.Message); b.Press("another"); Is(e.Goal != g, "another");
            }
            Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", AtomBuilder8.Kinds[1]); for (int z = 0; z < 20; z++) { e.Make(z); WalkTrail(b, e.Trail, AtomBuilder8.All[z].Name); } for (int s = 1; s < 30; s++) { b = new Bench("atom-builder-8", s); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("element-compound-mixture: every box can be classed, from its particles", () =>
        {
            var b = new Bench("element-compound-mixture", 5); var e = (ElementCompoundMixture)b.E; Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", ElementCompoundMixture.Kinds[1]); Is(string.Join("", ElementCompoundMixture.All.Select(s => s.Class)) == "00121200011222", "classes: " + string.Join("", ElementCompoundMixture.All.Select(s => s.Class)));
            for (int i = 0; i < ElementCompoundMixture.All.Length; i++) { e.Make(i); WalkTrail(b, e.Trail, ElementCompoundMixture.All[i].Name); b.Wait(2); } for (int i = 0; i < 12; i++) { b.Press("new"); int c = e.Now.Class; WalkTrail(b, e.Trail, e.Now.Name); Is(c == (i + 1) % 3, "the classes take turns"); }
        });
        yield return ("density-float: the density does not depend on the size, and it decides what floats", () =>
        {
            var b = new Bench("density-float", 6); var e = (DensityFloat)b.E; b.E.Record(); Is(b.E.Table.Rows.Count == 0, "drop it first");
            for (int o = 0; o < 6; o++) foreach (int v in new[] { 20, 50 })
            {
                b.Pick("thing", DensityFloat.Objects[o].name).Set("size", v); for (int l = 0; l < 3; l++) { b.E.Controls.OfType<LabChoice>().First(c => c.Id == "liquid").Index = l; Is(e.Floats == DensityFloat.Objects[o].density < DensityFloat.Liquids[l].density, "floats"); } b.E.Controls.OfType<LabChoice>().First(c => c.Id == "liquid").Index = 0;
                Is(Math.Abs(e.Mass - Math.Round(e.Mass)) < 1e-9, $"{DensityFloat.Objects[o].name} {v}: {e.Mass}"); b.Press("drop").Wait(2); if (b.E.Table.Rows.Count < 10) { b.Record(); Close(b.E.Table.Rows.Last()[3].Number, DensityFloat.Objects[o].density, 0.001, "density"); }
            }
            Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", DensityFloat.Kinds[1]); for (int o = 0; o < 6; o++) for (int v = 20; v <= 50; v += 10) { e.Make(o, v); WalkTrail(b, e.Trail, $"{DensityFloat.Objects[o].name} {v}"); b.Wait(1); }
        });
        yield return ("expansion-pressure: the hot ball does not fit, the heated tin opens, and both can be explained", () =>
        {
            var b = new Bench("expansion-pressure", 6); var e = (ExpansionPressure)b.E; b.Press("lower").Wait(3); Is(e.Through, "a cold ball passes"); b.Record().Press("raise").Set("heat", 300).Wait(4).Press("lower").Wait(3).Record(); Is(b.E.Table.Rows[0][2].Text == "Passes" && b.E.Table.Rows[1][2].Text == "Too large", "ball");
            b.Pick("kind", ExpansionPressure.Kinds[1]).Set("heat", 80).Wait(5); Is(!e.Popped, "the lid stays on"); b.Record().Set("heat", 110).Wait(5); Is(e.Popped, "the lid flies off"); b.Record().Press("lid").Set("gas", 20).Wait(0.2); Is(e.Popped, "more gas opens it too"); Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Pick("kind", ExpansionPressure.Kinds[2]); for (int k = 0; k < 4; k++) { e.Make(k); WalkTrail(b, e.Trail, "expansion " + k); b.Wait(4); Is(k > 1 ? e.Popped : e.Through, "the scene shows it " + k); }
        });
        yield return ("static-balloon: only electrons move, a charged balloon sticks, and every scene can be explained", () =>
        {
            var b = new Bench("static-balloon", 2); var e = (StaticBalloon)b.E; b.Press("near").Wait(4); Is(!e.Sticks, "a neutral balloon does not stick"); b.Press("back").Set("rubs", 2).Wait(3).Press("near").Wait(4); Is(!e.Sticks, "too little charge"); b.Press("back").Set("rubs", 6).Wait(3).Press("near").Wait(4); Is(e.Sticks && b.Read("Charge") == "6 more −", b.Read("Charge"));
            b.Press("back").Pick("pair", StaticBalloon.Pairs[1]).Set("rubs", 5).Wait(3).Press("near").Wait(4); Is(e.Sticks && b.Read("Charge") == "5 more +", b.Read("Charge"));
            b.Pick("kind", StaticBalloon.Kinds[1]); foreach (var (l, r, push) in new[] { (0, 0, 1), (2, 2, 1), (0, 2, -1), (2, 0, -1), (1, 1, 0), (1, 2, -1), (0, 1, -1) }) { b.Pick("one", StaticBalloon.Charges[l]).Pick("two", StaticBalloon.Charges[r]).Wait(3); Is(e.Push == push && Math.Sign(Math.Round(e.Swing, 2)) == push, $"{l} {r}: {e.Swing}"); }
            b.Pick("kind", StaticBalloon.Kinds[2]).Press("storm").Wait(5); Is(e.Struck, "lightning"); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", StaticBalloon.Kinds[3]); for (int s = 0; s < 12; s++) { e.Make(s % 4); WalkTrail(b, e.Trail, "static " + s); b.Wait(4); if (s % 4 < 2) Is(e.Sticks, "it sticks"); if (s % 4 == 3) Is(e.Struck, "struck"); }
        });
        yield return ("current-effects: turns, current and iron make the magnet stronger, and every effect can be explained", () =>
        {
            for (int s = 1; s < 5; s++)
            {
                var b = new Bench("current-effects", s); var e = (CurrentEffects)b.E; b.Set("amps", 3).Wait(5); Is(e.Warm > 750, "red hot " + e.Warm); b.Pick("kind", CurrentEffects.Kinds[1]).Set("amps", 2); foreach (int t in new[] { 10, 20, 40 }) b.Set("turns", t).Wait(1).Record(); b.Set("amps", 3).Record(); Is(string.Join(" ", b.E.Table.Numbers("Paper clips")) == "2 4 8 12", string.Join(" ", b.E.Table.Numbers("Paper clips")));
                b.Pick("core", CurrentEffects.Cores[1]).Record(); Is(b.E.Table.Rows[4][3].Number == 0, "wood"); b.Pick("kind", CurrentEffects.Kinds[2]).Set("amps", 2).Wait(5); Is(e.Plated > 0.3, "copper"); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", CurrentEffects.Kinds[3]); for (int k = 0; k < 4; k++) { e.Make(k); WalkTrail(b, e.Trail, "effect " + k); b.Wait(1); }
            }
        });
        yield return ("atoms-rearranged: no atom is made or lost, and every reaction and change can be explained", () =>
        {
            var b = new Bench("atoms-rearranged", 2); var e = (AtomsRearranged)b.E; foreach (var r in AtomsRearranged.All) { Is(AtomsRearranged.Count(r.Left).SequenceEqual(AtomsRearranged.Count(r.Right)), r.Name); b.Pick("which", r.Name).Press("react").Wait(3); Is(e.Done == 1, "it finished"); b.Press("before"); } Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Pick("kind", AtomsRearranged.Kinds[1]); for (int r = 0; r < 4; r++) { e.Make(r); WalkTrail(b, e.Trail, AtomsRearranged.All[r].Name); b.Wait(2); } b.Pick("kind", AtomsRearranged.Kinds[2]); for (int c = 0; c < AtomsRearranged.Changes.Length; c++) { e.Judge(c); WalkTrail(b, e.Trail, AtomsRearranged.Changes[c].what); b.Wait(0.1); }
        });
        yield return ("investigation-trainer: every investigation goes from its question to its conclusion", () =>
        {
            for (int s = 1; s < 4; s++) { var b = new Bench("investigation-trainer", s); var e = (InvestigationTrainer)b.E; Is(b.AnswerAll() == b.E.Total, "full marks"); for (int i = 0; i < InvestigationTrainer.All.Length; i++) { e.Make(i); b.Wait(0.1); WalkTrail(b, e.Trail, InvestigationTrainer.All[i].Ask); b.Press("new"); Is(!e.Trail.Finished, "another"); } }
        });
        yield return ("grade 8 words: every word has one meaning, and every round can be finished", () =>
        {
            foreach (var id in new[] { "words-life", "words-matter", "words-energy", "words-space" })
            {
                var b = new Bench(id, 3); var e = (Grade8Words)b.E; var all = Enumerable.Range(0, e.GroupCount).SelectMany(g => e.Words(g)).ToArray(); Is(all.Select(w => w.word).Distinct().Count() == all.Length && all.Select(w => w.meaning).Distinct().Count() == all.Length, "no word twice"); Is(b.AnswerAll() == b.E.Total, "full marks");
                for (int g = 0; g < e.GroupCount; g++) for (int r = 0; r < 4; r++) { e.Make(g); WalkTrail(b, e.Trail, $"{id} {g}"); }
            }
        });
        yield return ("solar-system: the table is in order, the year grows with the distance, and every round can be finished", () =>
        {
            var all = SolarSystem.All; for (int i = 1; i < 8; i++) Is(all[i].Away > all[i - 1].Away && all[i].Days > all[i - 1].Days, all[i].Name); foreach (var p in all) Close(Math.Pow(p.Years, 2), Math.Pow(p.Away / 149.6, 3), 0.03 * Math.Pow(p.Years, 2), "Kepler's third law: " + p.Name);
            var b = new Bench("solar-system", 3); var e = (SolarSystem)b.E; foreach (var p in all.Take(5)) b.Pick("look", p.Name).Wait(0.2).Record(); Is(b.E.Table.Rows.Count == 5, "five planets"); foreach (var o in new[] { "Asteroid belt", "Pluto", "Comet" }) { b.Pick("look", o).Wait(0.2); b.E.Record(); } Is(b.E.Table.Rows.Count == 5, "only planets"); Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Pick("kind", SolarSystem.Kinds[1]); for (int k = 0; k < 8; k++) { e.Scan(k); WalkTrail(b, e.Trail, "table " + k); } b.Pick("kind", SolarSystem.Kinds[2]); for (int k = 0; k < 4; k++) { e.Make(k); WalkTrail(b, e.Trail, "solar " + k); }
        });
        yield return ("life-on-earth: the temperatures fit the real planets, and only a planet like the Earth has life", () =>
        {
            Close(LifeZone.Warmth(1, 1), 15, 1, "Earth"); Close(LifeZone.Warmth(0.723, 2), 464, 2, "Venus"); Close(LifeZone.Warmth(1.524, 0), -65, 3, "Mars"); Is(LifeZone.Life(1, 1) && !LifeZone.Life(1, 0) && !LifeZone.Life(1, 2) && !LifeZone.Life(1.3, 1) && !LifeZone.Life(0.5, 1), "life");
            var b = new Bench("life-on-earth", 3); var e = (LifeZone)b.E; b.Wait(0.2).Record().Set("away", 1.5).Record().Set("away", 0.5).Record().Set("away", 1).Pick("air", LifeZone.Airs[0]).Record(); Is(string.Join(" ", b.E.Table.Rows.Select(r => r[4].Text)) == "Possible No No No", "table"); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", LifeZone.Kinds[1]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "life " + k); }
        });
        yield return ("light-years: every beam arrives, and the light year is a distance", () =>
        {
            var b = new Bench("light-years", 3); var e = (LightYears)b.E; foreach (var g in LightYears.All) { b.Pick("goal", g.Name).Press("send").Wait(4.2); Is(e.There && e.Message.Contains(g.Time), e.Message); } b.Pick("kind", LightYears.Kinds[1]).Wait(1).Pick("side", "From the side").Wait(1); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", LightYears.Kinds[2]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "light years " + k); b.Wait(1); }
        });
        yield return ("looking-into-space: only the radio telescope works under clouds, and the flag finds south", () =>
        {
            var b = new Bench("looking-into-space", 3); var e = (LookingIntoSpace)b.E; foreach (var t in LookingIntoSpace.Types) foreach (var s in LookingIntoSpace.Skies) { b.Pick("type", t).Pick("sky", s).Wait(0.1); Is(e.Works == (s == LookingIntoSpace.Skies[0] || t == LookingIntoSpace.Types[2]), t + " " + s); }
            b.Pick("kind", LookingIntoSpace.Kinds[1]); for (int n = 0; n < 20; n++) { b.Press("south"); Is(!e.Found, "the flag starts at the wrong place"); b.Set("mark", e.South).Press("south").Wait(0.1); Is(e.Found, e.Message); b.Press("night"); } Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", LookingIntoSpace.Kinds[2]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "looking " + k); b.Wait(0.5); }
        });
        yield return ("photosynthesis-lab: more light gives more bubbles, and every leaf can be tested", () =>
        {
            int last = 0; foreach (int d in new[] { 60, 50, 40, 30, 20, 10 }) { int n = PhotosynthesisLab.Bubbles(d, 0, true); Is(n > last && PhotosynthesisLab.Bubbles(d, 1, true) > n && PhotosynthesisLab.Bubbles(d, 0, false) == 0, $"{d}: {n}"); last = n; }
            var b = new Bench("photosynthesis-lab", 2); var e = (PhotosynthesisLab)b.E; b.Record().Set("away", 30).Wait(0.5).Record().Set("away", 10).Record().Pick("lamp", "Off").Record(); Is(string.Join(" ", b.E.Table.Numbers("Bubbles")) == "8 20 36 0", string.Join(" ", b.E.Table.Numbers("Bubbles"))); Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Pick("kind", PhotosynthesisLab.Kinds[1]); for (int k = 0; k < 4; k++) { e.Test(k); WalkTrail(b, e.Trail, PhotosynthesisLab.Leaves[k].name); } b.Pick("kind", PhotosynthesisLab.Kinds[2]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "photosynthesis " + k); }
        });
        yield return ("respiration-lime-water: living things turn it milky, and the plant only in the dark", () =>
        {
            var b = new Bench("respiration-lime-water", 2); var e = (RespirationTest)b.E; b.E.Record(); Is(b.E.Table.Rows.Count == 0, "wait first"); foreach (var a in RespirationTest.All) { b.Pick("what", a.name).Press("wait").Wait(4.2); Is(e.Milky == a.gives, a.name); b.Record(); } Is(string.Join(" ", b.E.Table.Rows.Select(r => r[1].Text)) == "Milky Clear Milky Clear Milky Clear", "table"); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", RespirationTest.Kinds[1]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "respiration " + k); }
        });
        yield return ("food-web: without one, its food grows and its eaters shrink, and every case can be explained", () =>
        {
            Is(FoodWeb.Links.All(l => FoodWeb.All[l.food].y < FoodWeb.All[l.eater].y), "every arrow points up"); for (int i = 0; i < 10; i++) { bool plants = FoodWeb.Food(i).Any(f => FoodWeb.All[f].role == 0), animals = FoodWeb.Food(i).Any(f => FoodWeb.All[f].role > 0); Is(FoodWeb.All[i].role == (plants ? animals ? 2 : 1 : animals ? 3 : 0), FoodWeb.All[i].name); }
            for (int i = 0; i < 10; i++) { var (more, fewer) = FoodWeb.Changed(i); Is(!FoodWeb.Food(i).Any() || FoodWeb.Food(i).Any(more.Contains), FoodWeb.All[i].name + ": food grows"); Is(!FoodWeb.Eaters(i).Any() || FoodWeb.Eaters(i).Any(fewer.Contains), FoodWeb.All[i].name + ": eaters shrink"); }
            var b = new Bench("food-web", 2); var e = (FoodWeb)b.E; foreach (var o in FoodWeb.All) b.Pick("look", o.name).Wait(0.1); b.Pick("kind", FoodWeb.Kinds[1]); foreach (var o in new[] { "Snake", "Impala", "Grass" }) { b.Pick("gone", o).Press("take").Wait(5).Record(); Is(e.Amounts[FoodWeb.All.ToList().FindIndex(a => a.name == o)] < 0.01, o); b.Press("put"); } Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Pick("kind", FoodWeb.Kinds[2]); foreach (int i in new[] { 6, 3, 4, 7 }) { e.Without(i); WalkTrail(b, e.Trail, "without " + FoodWeb.All[i].name); } for (int k = 0; k < 20; k++) { e.Reading(); WalkTrail(b, e.Trail, "reading"); }
        });
        yield return ("energy-pyramid and ecosystem-trainer: every round can be finished", () =>
        {
            Is(EnergyPyramid.At(20000, 2) == 200, "a tenth of a tenth"); var b = new Bench("energy-pyramid", 2); var e = (EnergyPyramid)b.E; for (int l = 2; l <= 5; l++) b.Set("levels", l).Wait(0.1); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", EnergyPyramid.Kinds[1]); for (int k = 0; k < 3; k++) for (int g = 1; g <= 5; g++) { e.Make(k, 10000 * g); WalkTrail(b, e.Trail, $"pyramid {k} {g}"); }
            b = new Bench("ecosystem-trainer", 2); var t = (EcosystemTrainer)b.E; Is(b.AnswerAll() == b.E.Total, "full marks"); for (int k = 0; k < 3; k++) { t.Parts(k); WalkTrail(b, t.Trail, "parts " + k); } for (int k = 0; k < EcosystemTrainer.Adapted.Length; k++) { t.Adapt(k); WalkTrail(b, t.Trail, EcosystemTrainer.Adapted[k].who); } for (int k = 0; k < EcosystemTrainer.Upsets.Length; k++) { t.Upset(k); WalkTrail(b, t.Trail, EcosystemTrainer.Upsets[k].what); }
        });
        yield return ("microscope-microbes: every kind can be seen, and every disease explained", () =>
        {
            var b = new Bench("microscope-microbes", 2); var e = (Microscope)b.E; foreach (var t in Microscope.All) { b.Pick("type", t.Name).Wait(0.3); } Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", Microscope.Kinds[1]); for (int k = 0; k < Microscope.Diseases.Length; k++) { e.Disease(k); WalkTrail(b, e.Trail, Microscope.Diseases[k].name); } e.Useful(); WalkTrail(b, e.Trail, "useful"); for (int k = 0; k < 8; k++) { b.Press("new"); WalkTrail(b, e.Trail, "round " + k); }
        });
        yield return ("stop-the-spread: more vaccines and clean habits mean fewer ill people", () =>
        {
            for (int h = 0; h < 2; h++) { double last = 99; for (int v = 0; v <= 90; v += 10) { double n = StopTheSpread.EverIll(v, h, 90); Is(n < last && n >= 2, $"{v} {h}: {n}"); last = n; Is(StopTheSpread.EverIll(v, 1, 90) <= StopTheSpread.EverIll(v, 0, 90), "habits help"); } }
            var b = new Bench("stop-the-spread", 2); var e = (StopTheSpread)b.E; foreach (int v in new[] { 0, 30, 60 }) { b.Set("vaccine", v).Press("go").Wait(16); Is(e.Over && e.Caught == (int)Math.Round(StopTheSpread.EverIll(v, 0, 90)), $"{v}: {e.Caught}"); b.Record(); } b.Set("vaccine", 0).Pick("habit", StopTheSpread.Habits[1]).Press("go").Wait(16).Record(); var n4 = b.E.Table.Numbers("People who were ill"); Is(n4[0] > 65 && n4[0] > n4[1] && n4[1] > n4[2] && n4[3] < n4[0], string.Join(" ", n4)); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", StopTheSpread.Kinds[1]); for (int k = 0; k < 3; k++) { e.Make(k); WalkTrail(b, e.Trail, "spread " + k); }
        });
        yield return ("yeast-balloon: the most gas at 40 degrees, none when it is boiled or has no sugar", () =>
        {
            var all = Enumerable.Range(0, 9).Select(k => YeastBalloon.Gas(10 * k, 2)).ToArray(); Is(all.Max() == all[4] && all[6] == 0 && all[8] == 0 && all[2] < all[3], string.Join(" ", all)); Is(YeastBalloon.Gas(40, 0) == 0 && YeastBalloon.Gas(40, 3) > YeastBalloon.Gas(40, 1), "sugar"); var b = new Bench("yeast-balloon", 2); var e = (YeastBalloon)b.E; foreach (int t in new[] { 20, 40, 60, 0 }) b.Set("heat", t).Press("wait").Wait(4.2).Record(); Is(b.AnswerAll() == b.E.Total, "full marks"); b.Pick("kind", YeastBalloon.Kinds[1]); for (int k = 0; k < 2; k++) { e.Make(k); WalkTrail(b, e.Trail, "yeast " + k); }
        });
    }
}
