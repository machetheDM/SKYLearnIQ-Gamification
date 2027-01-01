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

    public static IEnumerable<(string, Action)> Grade8()
    {
        yield return ("grade 8 shelf: every item stands under a topic of the Grade 8 ATP, and on no other shelf", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList(); Is(all.OfType<IGrade8>().Count() == Grade8Lab.All.Length, "the list holds every Grade 8 item");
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
    }
}
