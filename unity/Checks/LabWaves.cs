using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static double FirstWave(string text) { var s = new string(text.Replace("\u00a0", "").TakeWhile(c => char.IsDigit(c) || c == ',').ToArray()); Is(Question.Read(s, out double v), "no number in " + text); return v; }

    public static IEnumerable<(string, Action)> Waves()
    {
        yield return ("waves: the right option moves around, and help stays with its option", () =>
        {
            foreach (var make in WavesLab.All)
            {
                string id = make().Id; var places = new HashSet<int>(); var help = new HashSet<string>();
                for (int seed = 1; seed <= 12; seed++)
                {
                    var q = new Bench(id, seed).E.Questions.Last(x => !x.IsNumber); places.Add(q.Right);
                    help.Add(q.Options[q.Right] + "|" + string.Join("|", q.Slips.Select(s => q.Options[s.Option] + s.Help)));
                }
                Is(places.Count == 3, id + ": right option in " + places.Count + " places"); Is(help.Count == 1, id + ": help moved to another option");
            }
        });
        yield return ("doppler-ambulance: the listener hears what the formula says", () =>
        {
            foreach (var who in new[] { "Ambulance", "Listener" })
                foreach (double v in new[] { 10.0, 30, 40 })
                {
                    var b = new Bench("doppler-ambulance").Set("speed", v);
                    if (who == "Listener") b.Pick("who", who);
                    b.Wait(0.5); Close(FirstWave(b.Read("Listener hears")), 700, 0.6, "parked");
                    // The first new sound needs about 13 m / 340 m·s⁻¹ to arrive.
                    b.Press("drive").Wait(1);
                    double near = FirstWave(b.Read("Listener hears")), front = FirstWave(b.Read("Wavelength in front")), back = FirstWave(b.Read("Wavelength behind"));
                    b.Until(() => b.E.Message.Contains("has passed")).Wait(1);
                    double far = FirstWave(b.Read("Listener hears"));
                    double up = who == "Ambulance" ? 700 * 340 / (340 - v) : 700 * (340 + v) / 340, down = who == "Ambulance" ? 700 * 340 / (340 + v) : 700 * (340 - v) / 340;
                    // They pass side by side, so the shift is up to an eighth smaller than the head-on formula gives, and never larger.
                    double nearly = (near - 700) / (up - 700), after = (700 - far) / (700 - down);
                    Is(nearly > 0.88 && near < up + 0.6, $"{who} coming closer at {v}: {near}, formula {up}"); Is(after > 0.88 && far > down - 0.6, $"{who} moving away at {v}: {far}, formula {down}");
                    if (who == "Ambulance") { Close(front, (340 - v) / 7, 0.06, "in front"); Close(back, (340 + v) / 7, 0.06, "behind"); }
                    else Is(front == back, "a moving listener does not change the waves");
                }
        });
        yield return ("doppler-ambulance: the drawn crests are squashed as much as the wavelength", () =>
        {
            var b = new Bench("doppler-ambulance").Set("speed", 40).Press("drive"); b.Until(() => b.E.Message.Contains("passes")).Press("freeze").Wait(0.2);
            // Rings on the road: middles and radii.
            var rings = b.E.Scene.Shapes.Where((s, i) => i % 3 == 0 && s.Visible).OrderBy(s => s.Scale.X).Take(4).ToList();
            double front = rings[1].At.X + rings[1].Scale.X - rings[0].At.X - rings[0].Scale.X, back = rings[0].At.X - rings[0].Scale.X - rings[1].At.X + rings[1].Scale.X;
            Close(front / back, 300 / 380.0, 0.01, "ratio of the gaps");
        });
        yield return ("doppler-measure: a careful learner finds the speed of sound", () =>
        {
            var all = new List<double>();
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("doppler-measure", seed);
                foreach (double v in new[] { 2.0, 3, 4, 5 })
                    b.Set("speed", v).Press("go").Until(() => b.E.Controls[1].Enabled()).Press("go").Until(() => b.E.Controls[1].Enabled()).Record();
                double sound = 331 + 0.6 * FirstWave(b.Read("Air temperature")), found = b.Q("Calculate the speed of sound").Answer();
                Close(found, sound, sound * 0.02, "speed of sound, seed " + seed); all.Add(sound);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            Is(all.Distinct().Count() > 4, "the speed of sound differs between attempts");
        });
        yield return ("doppler-measure: no row without both runs, and the moving-listener formula is recognised", () =>
        {
            var b = new Bench("doppler-measure"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "nothing measured yet");
            b.Set("speed", 5).Press("go").Until(() => b.E.Controls[1].Enabled()); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "one run only");
            b.Press("go").Until(() => b.E.Controls[1].Enabled()).Record();
            var row = b.E.Table.Rows[0]; double fs = FirstWave(b.Read("Source"));
            var q = b.Q("Calculate the speed of sound"); q.Type((row[0].Number * fs / (row[1].Number - fs)).ToString(System.Globalization.CultureInfo.InvariantCulture));
            Is(q.Codes[0] == "correct" || q.Codes[0] == "listener-moves", q.Codes[0]);
        });
        yield return ("red-shift: lines move the right way and keep their pattern", () =>
        {
            var b = new Bench("red-shift").Set("speed", 30000).Wait(3);
            Close(FirstWave(b.Read("Galaxy: the same line")), 656.3 * Math.Sqrt(1.1 / 0.9), 0.6, "red shift");
            b.Set("speed", -30000).Wait(3); Close(FirstWave(b.Read("Galaxy: the same line")), 656.3 * Math.Sqrt(0.9 / 1.1), 0.6, "blue shift");
            b.Set("speed", 60000).Wait(3); Is(b.Read("Galaxy: the same line").EndsWith("infrared"), "past the red end");
            b.Pick("view", "Many galaxies").Press("grow").Wait(10);
            for (int i = 0; i < 3; i++) { double near = FirstWave(b.Read("Nearest moves away at")), far = FirstWave(b.Read("Furthest moves away at")); Is(near > 0 && far > 2 * near, "further is faster"); b.Press("stand").Wait(0.1); }
        });
        yield return ("photoelectric: a careful learner finds h, the threshold and the work function", () =>
        {
            foreach (var (metal, work, start) in new[] { ("Caesium", 3.42, 6.0), ("Sodium", 3.78, 6.4), ("Calcium", 4.59, 7.6), ("Zinc", 6.88, 11.0) })
                for (int seed = 1; seed <= 5; seed++)
                {
                    var b = new Bench("photoelectric", seed).Pick("metal", metal);
                    for (int i = 0; i < 6; i++)
                    {
                        b.Set("voltage", 0).Set("frequency", start + i * (14 - start) / 5);
                        double v = 0; do { v += 0.05; b.Set("voltage", v).Wait(0.6); } while (FirstWave(b.Read("Ammeter")) > 0);
                        b.Record();
                    }
                    b.Wait(0.1);
                    Is(b.Q("Work function").Ask.Contains(metal.ToLowerInvariant()), "asks about the metal that was measured");
                    Close(b.Q("Planck's constant").Answer(), 6.63, 0.33, $"h for {metal}, seed {seed}");
                    Close(b.Q("Threshold frequency").Answer(), work / 0.663, 0.2, "threshold for " + metal);
                    Close(b.Q("Work function").Answer(), work, 0.14, "work function of " + metal);
                    Is(b.AnswerAll() == b.E.Total, "full marks");
                }
        });
        yield return ("photoelectric: brightness changes the current and never the stopping voltage", () =>
        {
            var b = new Bench("photoelectric").Pick("metal", "Sodium").Set("frequency", 4.4).Set("brightness", 100).Wait(3);
            Is(FirstWave(b.Read("Ammeter")) == 0, "red light frees nothing"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "nothing to stop");
            b.Set("frequency", 8).Set("brightness", 50).Wait(3); double half = FirstWave(b.Read("Ammeter")); b.Set("brightness", 100).Wait(3);
            Close(FirstWave(b.Read("Ammeter")), 2 * half, 0.2, "twice the photons, twice the current");
            Is(b.E.Scene.Dots.Count(d => d.Colour == "111827") > 3, "electrons are seen");
            double stop = 0.414375 * 8 - 2.36;
            foreach (double bright in new[] { 20.0, 100 }) { b.Set("brightness", bright).Set("voltage", stop + 0.06).Wait(6); Is(FirstWave(b.Read("Ammeter")) == 0, "stopped at any brightness"); }
            b.Set("voltage", stop - 0.15).Wait(6); Is(FirstWave(b.Read("Ammeter")) > 0, "the fastest electrons get through");
        });
        yield return ("photoelectric: a graph in the wrong power of ten is recognised", () =>
        {
            var q = new Bench("photoelectric").Q("Planck's constant"); q.Type("0,663"); Is(q.Codes[0] == "powers-of-ten" && !q.Closed, q.Codes[0]);
        });
        yield return ("spectra: lines are where they should be, and the unknown gas can be identified", () =>
        {
            var lines = new Dictionary<string, double[]> { ["Hydrogen"] = new[] { 656.0, 486, 434, 410 }, ["Helium"] = new[] { 668.0, 588, 502, 447 }, ["Neon"] = new[] { 703.0, 640, 614, 585 }, ["Sodium"] = new[] { 589.0 }, ["Mercury"] = new[] { 578.0, 546, 436, 405 } };
            var found = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("spectra", seed);
                bool Has(double nm) { int n = b.E.Table.Rows.Count; b.Set("pointer", nm); b.E.Record(); return b.E.Table.Rows.Count > n; }
                foreach (var g in lines) { b.Pick("gas", g.Key).Wait(0.1); Is(g.Value.All(Has), g.Key); while (b.E.Table.Rows.Count > 0) b.E.DeleteRow(0); }
                b.Pick("gas", "Unknown").Wait(0.1);
                var match = lines.Where(g => { while (b.E.Table.Rows.Count > 0) b.E.DeleteRow(0); return g.Value.All(Has); }).OrderByDescending(g => g.Value.Length).Select(g => g.Key).ToList();
                var q = b.Q("Identify the gas");
                // Sodium's one yellow line is close to a helium line, so the whole pattern has to fit.
                Is(match.Count > 0 && q.Options[q.Right] == match[0], "unknown gas: " + string.Join(", ", match)); found.Add(match[0]);
                b.Pick("setup", "White light through cool gas"); lines[match[0]].All(Has);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            Is(found.Count >= 3, "different gases");
            var c = new Bench("spectra"); c.Set("pointer", 540); c.E.Record(); Is(c.E.Table.Rows.Count == 0, "the pointer must be on a line");
        });
        yield return ("night-vision: only photons with enough energy give a picture", () =>
        {
            string Rhino(Bench b) => b.E.Scene.Props.First(p => p.Model.Name == "GoggleView")["Animal"].Colour;
            var b = new Bench("night-vision").Wait(1); string dark = Rhino(b);
            foreach (var (light, sees) in new[] { ("Blue light", true), ("Red light", true), ("Near infrared", true), ("Body heat", false) })
            {
                b = new Bench("night-vision").Press("power").Pick("light", light).Set("brightness", 10).Wait(5);
                Is((Rhino(b) != dark) == sees, light); Is(b.E.Scene.Dots.Any(d => d.Colour == "FDE047") == sees, "electrons for " + light);
                Is((FirstWave(b.Read("Energy of one photon")) > 2.1) == sees, "energies for " + light);
            }
        });
    }
}
