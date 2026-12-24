using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static LabButton AtpChangeButton(Bench b, string id) => b.E.Controls.OfType<LabButton>().First(c => c.Id == id);
    static bool AtpChangeRest(Bench b) => b.E.Message.Contains("quilibrium") && b.E.Message.Contains("Kc = ");

    public static IEnumerable<(string, Action)> AtpChange()
    {
        yield return ("energy-profile: one cup warms and one cools as the published energies say", () =>
        {
            var b = new Bench("energy-profile"); b.Press("go").Wait(12); var g = b.E.Graph(); double top = g.Series[0].Points.Max(p => p.y), low = g.Series[1].Points.Min(p => p.y);
            Close(top, 22 + 2187 / 213.0, 1.2, "warm cup"); Close(low, 22 - 1600 / 226.0, 1, "cold cup"); Is(top < 22 + 2187 / 213.0 && low > 22 - 1600 / 226.0, "some energy is exchanged with the room");
            b.Wait(25); Is(AtpChangeButton(b, "go").Caption == "Start again", "the cups finish");
        });
        yield return ("energy-profile: the gauges, the graph and ΔH agree in both directions, with and without a catalyst", () =>
        {
            foreach (bool back in new[] { false, true }) foreach (bool fast in new[] { false, true })
            {
                double lastIn = 0, lastOut = 0, peak = 0;
                for (int i = 0; i <= 200; i++) { var (x, y) = EnergyProfile.Account(i / 200.0, back, fast); Is(x >= lastIn - 1e-9 && y >= lastOut - 1e-9, $"energy never runs back {i} {back} {fast}: {x} {y}"); lastIn = x; lastOut = y; peak = Math.Max(peak, x - y); }
                Close(lastIn, back ? 532 : 306, 1e-6, "absorbed"); Close(lastOut, back ? 306 : 532, 1e-6, "released"); Close(peak, (back ? 360 : 134) - (fast ? 60 : 0), 0.1, "activation energy");
                var b = new Bench("energy-profile"); b.Pick("part", "Bonds and graph"); if (back) b.Pick("way", "CO₂ + NO → CO + NO₂"); if (fast) b.Pick("catalyst", "With");
                b.Press("go").Wait(4); Is(b.E.Message.Contains("activated complex"), b.E.Message); b.Press("go").Wait(4); Is(b.E.Message.Contains("heat of reaction"), b.E.Message);
                var line = b.E.Graph().Series[0].Points; Close(line.Last().y - line[0].y, back ? 226 : -226, 1e-6, "ΔH"); Is(b.E.Graph().Series.Count == (fast ? 2 : 1), "curves");
                if (fast) { var green = b.E.Graph().Series[1].Points; Close(green.Last().y - green[0].y, back ? 226 : -226, 1e-6, "ΔH with a catalyst"); }
            }
            for (int seed = 1; seed <= 12; seed++) { var b = new Bench("energy-profile", seed); double dh = b.Q("Calculate ΔH").Answer(); Is(Math.Abs(dh + 184) < 1 || Math.Abs(dh - 182) < 1, "published ΔH of HCl and NO"); Is(b.Q("Activation energy of the reverse reaction").Answer() > 40, "a sensible Ea"); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("rate-metals: Mg, Zn, Fe and Cu in the right order, and the weak acid gives the same volume later", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("rate-metals", seed); var go = AtpChangeButton(b, "go"); double full = 0.025 * 1.74 / 24.3 * 24470;
                void Race(string acid, string iron) { if (go.Caption.StartsWith("Set up")) b.Press("go"); b.Pick("acid", acid).Pick("iron", iron).Press("go"); for (int i = 0; i < 3; i++) { b.Until(() => go.Enabled()).Record(); if (i < 2) b.Press("go"); } }
                Race("Hydrochloric acid", "Strip"); Race("Ethanoic acid", "Strip"); Race("Hydrochloric acid", "Steel wool");
                Is(Cell(b, 0, 3) > 15 && Cell(b, 0, 3) < full, "magnesium is still reacting after 30 s"); Close(Cell(b, 1, 3), full, 0.6, "all the magnesium"); Close(Cell(b, 5, 3), full, 0.6, "the same volume in the weak acid"); Is(Cell(b, 3, 3) < Cell(b, 0, 3) / 4, "the weak acid is slower");
                Is(Cell(b, 2, 4) > Cell(b, 2, 5) + 4 && Cell(b, 2, 5) > 0.9, "zinc beats iron"); for (int i = 0; i < 9; i++) Is(Cell(b, i, 6) == 0, "copper never reacts");
                Is(Cell(b, 8, 5) > Cell(b, 8, 4) * 2 && Cell(b, 8, 5) < 60, "steel wool beats the zinc strip, and fits the syringe"); Is(Cell(b, 7, 3) == Cell(b, 1, 3), "the other metals are the same");
                Close(PropOf(b, "AtpChangeSyringe").Parts["Plunger"].Move.Y / (1.13 / 60), Cell(b, 8, 3), 0.3, "the plunger shows the volume"); Close(b.Q("Average rate").Answer(), 0.58, 0.08, "rate of zinc");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            var early = new Bench("rate-metals"); early.E.Record(); Is(early.E.Table.Rows.Count == 0 && early.E.Message.Contains("first"), "nothing to record yet");
        });
        yield return ("kc-size: every mixture settles at its own Kc from both sides, and only temperature changes Kc", () =>
        {
            foreach (var (name, kc, share, hotter) in new[] { ("H₂ + Cl₂ ⇌ 2HCl", 3.3e10, 1.0, 0.13), ("CO + H₂O ⇌ CO₂ + H₂", 0.99, 0.499, 0.72), ("N₂ + O₂ ⇌ 2NO", 3.6e-4, 0.0094, 1.7), ("CaCO₃ ⇌ CaO + CO₂", 0.0104, 0.347, 3.7) })
            {
                foreach (string from in new[] { "Only reactants", "Only products" })
                {
                    var b = new Bench("kc-size"); if (name[0] != 'H') b.Pick("reaction", name); if (from != "Only reactants") b.Pick("from", from); var e = (KcSize)b.E;
                    b.Press("go").Until(() => AtpChangeRest(b), 60); Close(e.Now.ratio / kc, 1, 0.01, name + " " + from); Close(e.Now.share, share, 0.003, "share of products");
                    b.Press("make").Until(() => b.E.Message.StartsWith("New"), 60); Close(e.Now.ratio / kc, 1, 0.01, name + " after adding more");
                    b.Pick("change", "Heat it by 100 K").Press("make").Until(() => b.E.Message.StartsWith("New"), 60); Close(e.Now.ratio / kc, hotter, hotter * 0.05, name + " when hotter"); Close(e.Now.ratio / e.Now.kc, 1, 0.01, "at its new Kc");
                }
            }
            double Wait(bool with) { var b = new Bench("kc-size"); if (with) b.Pick("catalyst", "With"); b.Press("go"); double t = 0; while (!AtpChangeRest(b)) { b.Wait(0.1); t += 0.1; } Close(((KcSize)b.E).Now.ratio / 3.3e10, 1, 0.01, "Kc with a catalyst"); return t; }
            Is(Wait(true) < Wait(false) * 0.6, "a catalyst only saves time");
        });
        yield return ("kc-size: with the door open there is no equilibrium", () =>
        {
            var b = new Bench("kc-size", 3); b.Pick("reaction", "CaCO₃ ⇌ CaO + CO₂").Press("go").Until(() => AtpChangeRest(b), 60).Press("door").Wait(3); var e = (KcSize)b.E;
            Is(e.Now.ratio < e.Now.kc * 0.6 && e.Now.share > 0.4, "CO₂ escapes, and limestone goes on breaking up"); var g = e.Graph(); Is(g.Series[0].Points.Last().y > g.Series[1].Points.Last().y * 1.5, "the reverse rate stays behind");
            b.Press("door").Until(() => AtpChangeRest(b), 60); Close(e.Now.ratio, 0.0104, 0.0002, "closed again: equilibrium"); b.Press("door").Wait(30); Close(e.Now.share, 1, 1e-6, "all lime"); Is(b.E.Scene.Dots.Count == 0, "no gas is left");
            for (int seed = 1; seed <= 4; seed++) { var x = new Bench("kc-size", seed); Is(x.AnswerAll() == x.E.Total, "full marks"); var q = x.Q("Write a Kc expression"); Is(q.Options[q.Right] == "K<sub>c</sub> = [CO₂]<sup>3</sup> ÷ [CO]<sup>3</sup>", "the right expression"); }
        });
    }
}
