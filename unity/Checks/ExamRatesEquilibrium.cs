using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string RatesEquilibriumRight(Question q) => q.Options[q.Right];

    public static IEnumerable<(string, Action)> ExamRatesEquilibrium()
    {
        yield return ("exam-rates-mass-loss: the graph, the balances and the rates agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-mass-loss", seed); var e = (ExamProblem)b.E; var g = b.E.Graph();
                double At(string curve, double t) { var p = g.Series.First(s => s.Name == "Curve " + curve).Points; int i = p.FindIndex(q => q.x >= t - 1e-9); return p[i].y; }
                var rate = b.Q("Average rate in dm³ per second"); string middle = rate.Ask.Substring(10, 1); double time = double.Parse(rate.Ask.Split("first ")[1].Split(' ')[0]);
                Close(rate.Answer() * time / 24.5 * 44, At(middle, 0) - At(middle, time), 0.011, "mass lost");
                // The lowest curve belongs to the most concentrated acid.
                var order = new[] { "A", "B", "C" }.OrderByDescending(c => At(c, time)).ToArray(); Is(order[1] == middle, "the question is about the middle curve");
                Is(RatesEquilibriumRight(b.Q("Match a curve to a concentration")) == order[0], "the slowest curve");
                Is(b.E.Scene.Signs.Count(s => s.Text == "– – –") == 3, "the balances are hidden");
                b.AnswerAll(); b.Wait(0.1); b.Q("Total mass of gas").Prove(); b.Wait(0.1); g = b.E.Graph(); var ends = g.Series.Select(s => s.Points[s.Points.Count - 1].y).ToArray();
                Close(ends.Max(), ends.Min(), 1e-9, "all flasks end at the same mass");
                var shown = b.E.Scene.Signs.Where(s => s.Parent != null && s.Parent.Model.Name == "Balance").Select(s => s.Text).Distinct().ToArray(); Is(shown.Length == 1 && shown[0] == RatesTools2(ends[0]), "the balances agree with the graph: " + string.Join(" ", shown));
            }
        });
        yield return ("exam-rates-gas-syringe: the syringe, the graph and the masses agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-gas-syringe", seed); var syringe = b.E.Scene.Props.Find(p => p.Model.Name == "GasSyringe"); var e = (ExamProblem)b.E;
                double Gas() => syringe["Plunger"].Move.X / 0.016; double Said(string text, string before) => double.Parse(text.Split(before)[1].Trim().Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double mass = Said(e.Problem[0], "mass of"), v2 = Said(e.Problem[3], "hydrogen is");
                Is(b.Read("Temperature of the mixture") == "?", "the temperature is hidden");
                b.Q("Mass of magnesium left").Show(); b.Wait(0.1); Close(Gas(), v2, 0.6, "the syringe at t2");
                Close(b.Q("Mass of magnesium left").Answer(), mass * (1 - v2 / (mass / 24 * 24000)), 0.0002, "magnesium left"); Is(v2 > 0.25 * mass * 1000 && v2 < 0.8 * mass * 1000, "t2 is in the middle of the reaction: " + v2);
                // Steepest at t2, from the picture itself.
                var g = b.E.Graph().Series[0].Points; int best = Enumerable.Range(1, g.Count - 2).OrderByDescending(i => g[i + 1].y - g[i - 1].y).First(); double at = g.OrderBy(p => Math.Abs(p.y - v2)).First().x; Close(g[best].x, at, 4.1, "steepest at t2"); Is(best >= 5, "the rate rises first");
                b.AnswerAll(); b.Wait(0.1); b.Q("Sketch for a higher concentration").Prove(); b.Wait(0.1); Close(Gas(), mass * 1000, 0.05, "all the magnesium reacts"); g = b.E.Graph().Series[0].Points; var h = b.E.Graph().Series[1].Points;
                Close(g.Last().y, h.Last().y, 0.05, "same final volume"); Is(Enumerable.Range(1, 20).All(i => h[i].y > g[i].y), "B is above A at first"); Is(double.Parse(b.Read("Temperature of the mixture").Split(' ')[0]) is > 45 and < 75, b.Read("Temperature of the mixture"));
            }
        });
        yield return ("exam-rates-energy-pass: the answers match the graph, and more pairs get over with a catalyst or heat", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-energy-pass", seed); b.Pick("catalyst", "With"); b.Wait(0.1); var g = b.E.Graph().Series; double left = g[0].Points[0].y, right = g[0].Points.Last().y, top = g[0].Points.Max(p => p.y), low = g[1].Points.Max(p => p.y);
                Close(b.Q("Activation energy from the graph").Answer(), top - left, 1e-6, "Ea"); Close(b.Q("ΔH of the reverse reaction").Answer(), left - right, 1e-6, "reverse heat"); Close(b.Q("Activation energy with a catalyst").Answer(), low - right, 1e-6, "Ea with catalyst"); Is(low > Math.Max(left, right) + 20, "a real pass");
                Is(RatesEquilibriumRight(b.Q("Exothermic or endothermic")).StartsWith(right < left ? "EXO" : "ENDO"), "exothermic or not");
                Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text == "T₂" || s.Text == "more gas")), "new curves are hidden"); b.Pick("heat", "Higher (T₂)"); b.Wait(0.1); Is(!b.E.Scene.Signs.Any(s => s.Visible && s.Text == "T₂"), "T2 is hidden"); b.AnswerAll(); b.Wait(0.1); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text == "T₂"), "T2 is shown");
            }
            // The share of orange pairs, over a minute. The orange ring of a pair has ten dots, and the pair itself four.
            double Over(string catalyst, string heat) { var b = new Bench("exam-rates-energy-pass", 3); b.Pick("catalyst", catalyst).Pick("heat", heat); double orange = 0, all = 0; for (int i = 0; i < 300; i++) { b.Wait(0.2); orange += b.E.Scene.Dots.Count(d => d.Colour == "F97316") / 10.0; all += b.E.Scene.Dots.Count(d => d.Colour == "7C3AED") / 2.0; } return orange / all; }
            double none = Over("Without", "T₁"), with = Over("With", "T₁"), hot = Over("Without", "Higher (T₂)"); Is(none > 0.03 && with > none * 1.3 && hot > none * 1.3, $"{none} {with} {hot}");
        });
        yield return ("exam-equilibrium-three-changes: the curves obey Kc and Le Chatelier, and tests agree with the exam graph", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-equilibrium-three-changes", seed);
                double[] Ends(string change) { b.Pick("change", change).Press("make").Wait(12); return b.E.Graph().Series.Select(s => s.Points.Last().y).ToArray(); }
                double Kc(double[] c) => c[2] * c[2] / (c[0] * c[0] * c[1]);
                double T(double k) => 1 / (1 / 1000.0 - Math.Log(k / 280) * 8.31 / -198000);      // van 't Hoff, solved for T
                Close(T(Kc(b.E.Graph().Series.Select(s => s.Points[0].y).ToArray())), 1180, 1, "Kc at the start");
                var zero = b.E.Graph().Series.Select(s => s.Points[0].y).ToArray(); var o = Ends("Add O₂"); Close(T(Kc(o)), 1180, 2.5, "adding a gas keeps Kc"); Is(o[0] < zero[0] && o[1] > zero[1] && o[2] > zero[2], "add O₂");
                var small = Ends("Push the piston in"); Close(T(Kc(small)), 1180, 2.5, "volume keeps Kc"); Is(small[2] / small[0] > zero[2] / zero[0], "a smaller volume favours SO₃"); var large = Ends("Pull the piston out"); Is(large[2] / large[0] < zero[2] / zero[0], "a larger volume favours SO₂");
                var hot = Ends("Heat"); Close(T(Kc(hot)), 1290, 3, "Kc when hot"); Is(hot[2] < zero[2], "heat favours the reverse reaction"); var cold = Ends("Cool"); Close(T(Kc(cold)), 1090, 12, "Kc when cold"); Is(cold[2] > zero[2], "cooling favours the forward reaction");
                // What the learner sees in the container at the end of a test agrees with the graph.
                int sulphur = b.E.Scene.Dots.Count(d => d.Colour == "F5C518") - 2; Close(sulphur * 0.055, 2 * (cold[0] + cold[2]), 0.25, "molecules with sulphur");
                b.AnswerAll(); b.Q("Le Chatelier: temperature").Prove(); b.Wait(10); string right = RatesEquilibriumRight(b.Q("Le Chatelier: temperature")); string display = b.E.Scene.Signs.First(s => s.Text.Contains(" K")).Text; Is(right.StartsWith("INCREASED") == display.Contains("290"), right + " " + display);
                b.Q("Pressure change from the graph").Prove(); b.Wait(5); double v = b.E.Scene.Props.Find(p => p.Model.Name == "PistonVessel")["Piston"].Move.Y / 0.75; Is(RatesEquilibriumRight(b.Q("Pressure change from the graph")).StartsWith("INCREASED") == v < 2, "the piston");
            }
        });
        yield return ("exam-equilibrium-carbon-furnace: counting the molecules gives the answers", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-equilibrium-carbon-furnace", seed); (int dioxide, int carbon) Count() { var d = b.E.Scene.Dots; int o = d.Count(p => p.Colour == "E53935"), c = d.Count(p => p.Colour == "374151"); return (o - c, 2 * c - o); }
                Is(b.E.Graph() == null, "no graph before the answer"); Is(b.E.Scene.Signs.Count(s => s.Text == "?") == 8, "the table is hidden");
                b.Wait(30); double massLeft = b.Q("Mass at equilibrium").Answer(), kc = b.Q("Calculate Kc").Answer(); double m = double.Parse(b.Read("Mass of carbon").Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                Is(((ExamProblem)b.E).Problem[2].Contains(Quest.Text.Num(m, 1)), "the carbon that is left: " + m + " " + ((ExamProblem)b.E).Problem[2]);
                double a = 0, o = 0; for (int i = 0; i < 40; i++) { b.Wait(0.5); var (x, y) = Count(); a += x / 40.0; o += y / 40.0; } Close(a * 0.05 * 44, massLeft, 2.5, "counted CO₂"); double c1 = massLeft / 44 / 2, total = a * 0.05 + o * 0.05 / 2; double c2 = 2 * (total - massLeft / 44) / 2; Close(c2 * c2 / c1, kc, kc * 0.2, "Kc from the count");
                b.Press("carbon").Wait(10); var added = b.Read("Mass of carbon"); Is(added.StartsWith(Quest.Text.Num(Math.Floor(m + 24.0))), "extra carbon changes nothing: " + added); b.Set("volume", 4).Wait(30); double less = double.Parse(b.Read("Mass of carbon").Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); Is(less < m + 24 - 0.5, "a larger volume makes more CO");
                b.AnswerAll(); b.Q("Kc and temperature").Prove(); b.Wait(30); var p1 = b.E.Graph().Series.Select(s => s.Points.Last().y).ToArray(); double hot = double.Parse(b.Q("Kc and temperature").Ask.Split("</sub> is ")[1].Split(' ')[0].TrimEnd('.').Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); Close(p1[1] * p1[1] / 2 / p1[0], hot, hot * 0.03, "Kc when hotter"); Is(hot > kc, "endothermic");
            }
        });
        yield return ("exam-equilibrium-ammonia-yield: the constant is the same at every pressure, and falls with temperature", () =>
        {
            // Kc from the yield, with the volume from pV = nRT, for 1 mol of N₂ and 3 mol of H₂.
            double Kc(double celsius, double atm) { double x = EquilibriumAmmoniaYield.Percent100(celsius, atm) / 100, v = (4 - 2 * x) * 0.08206 * (celsius + 273) / atm; return Math.Pow(2 * x / v, 2) / ((1 - x) / v * Math.Pow(3 * (1 - x) / v, 3)); }
            foreach (int t in new[] { 300, 400, 500, 600 }) Close(Kc(t, 60), Kc(t, 390), Kc(t, 60) * 0.02, "Kc at " + t); Is(Kc(300, 100) > Kc(400, 100) && Kc(400, 100) > Kc(500, 100), "exothermic");
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-equilibrium-ammonia-yield", seed); var q = b.Q("Kc from the yield"); double t = double.Parse(q.Ask.Split("equilibrium at ")[1].Split(' ')[0]), p = double.Parse(q.Ask.Split("°C and ")[1].Split(' ')[0]);
                Close(q.Answer(), Kc(t, p), Kc(t, p) * 0.12, "Kc from rounded data"); Is(b.Read("Yield at the red ball") == "?", "the yield is hidden");
                b.Set("heat", t).Set("pressure", p).Wait(20); double made = 0; for (int i = 0; i < 40; i++) { b.Wait(0.3); made += (b.E.Scene.Dots.Count(d => d.Colour == "2F6FE4")) / 40.0; } Close(made - 3, 22, 1.5, "nitrogen atoms stay the same");
                b.AnswerAll(); b.Q("Read a yield graph").Prove(); b.Wait(5); Close(double.Parse(b.Read("Yield at the red ball").TrimEnd('%')), b.Q("Read a yield graph").Answer(), 0.51, "the ball stops at the point");
            }
        });
        yield return ("exam-equilibrium-two-rates: the rates jump and meet as the explanations say", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-equilibrium-two-rates", seed); string right = RatesEquilibriumRight(b.Q("Rates before equilibrium")); var g = b.E.Graph(); var rev = g.Series.First(s => s.Name == right.Substring(0, 1)).Points; var fwd = g.Series.First(s => s.Name != right.Substring(0, 1)).Points;
                double At(List<(double x, double y)> p, double t) => p.Last(q => q.x <= t + 1e-9).y; Is(rev[0].y == 0 && fwd[0].y > 0, "the reverse rate starts at zero");
                foreach (double t in new[] { 24.0, 39, 61, 81, 99 }) Close(At(fwd, t), At(rev, t), At(fwd, t) * 0.04, "equal rates at " + t);
                Is(!b.E.Scene.Dots.Any(d => d.Colour == "4B5563") && !b.E.Scene.Signs.Any(s => s.Text.Contains(((ExamProblem)b.E).Problem[3].Contains("H₂") ? "565 K" : "539 K")), "nothing is given away");
                double fJump = At(fwd, 40) / At(fwd, 39.8), rJump = At(rev, 40) / At(rev, 39.8); bool methanol = ((ExamProblem)b.E).Problem[3].Contains("CH₃OH"); Is(methanol ? rJump > 1.4 && Math.Abs(fJump - 1) < 0.02 : fJump > 1.4 && Math.Abs(rJump - 1) < 0.02, "the jump at t2");
                fJump = At(fwd, 62) / At(fwd, 61.8); rJump = At(rev, 62) / At(rev, 61.8); bool hot = RatesEquilibriumRight(b.Q("Temperature from the rates")).StartsWith("INC"); Is(hot ? fJump > 1.1 && rJump > fJump * 1.2 : fJump < 0.9 && rJump < fJump * 0.85, "the jump at t3"); Close(At(fwd, 82) / At(fwd, 81.8), 1.6, 0.02, "the catalyst"); Close(At(rev, 82) / At(rev, 81.8), 1.6, 0.02, "the catalyst");
                b.Press("play").Wait(26); int carbon = b.E.Scene.Dots.Count(d => d.Colour == "374151") - 2; Close(carbon, methanol ? 32.5 : 25, 1.6, "carbon atoms are not lost");
            }
        });
        yield return ("exam-rates-sealed-gas: molecules, graph and masses agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-sealed-gas", seed); var g = b.E.Graph().Series[0].Points; double start = g[0].y, ten = g[10].y, over = g[60].y; double rate = b.Q("Average rate in mol per second").Answer(), mass = b.Q("Mass of product").Answer();
                Close(rate, (start - ten) * 2 * 2 / 10, 0.0002, "the rate from the graph"); Close(mass, (start - over) * 2 * 2 * 46, mass * 0.012, "the mass from the graph"); Is(start - ten > ten - g[20].y, "the rate decreases");
                (int no, int o2, int no2) Count() { var d = b.E.Scene.Dots; int n = d.Count(p => p.Colour == "2F6FE4") - 2, o = d.Count(p => p.Colour == "E53935") - 5; return (n, o, 0); }      // the key has 2 N and 5 O
                b.Wait(0.1); var first = Count(); b.Q("Compare rates on a curve").Show(); b.Press("play").Wait(17); b.Press("play").Wait(0.1); var later = Count(); Close(first.no, later.no, 2.1, "nitrogen atoms stay the same"); Close(first.o2, later.o2, 4.1, "oxygen atoms stay the same");
                bool oxygen = RatesEquilibriumRight(b.Q("Reactant in excess")).StartsWith("O₂"); Is(oxygen == over > 0.01, "which one is left");
                b.AnswerAll(); b.Q("Smaller container").Prove(); b.Wait(1); var two = b.E.Graph().Series; Close(two[1].Points[0].y, 2 * two[0].Points[0].y, 1e-6, "twice the concentration"); Is(two[1].Points[0].y - two[1].Points[3].y > 2 * (two[0].Points[0].y - two[0].Points[3].y), "steeper");
            }
        });
    }

    static string RatesTools2(double v) { string s = Quest.Text.Num(v, 2); if (!s.Contains(',')) s += ","; return s.PadRight(s.IndexOf(',') + 3, '0'); }
}
