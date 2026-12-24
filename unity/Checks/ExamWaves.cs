using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>A number from a reading or a sentence, such as "612,5 Hz".</summary>
    static double WavesNumber(string s)
    {
        var m = System.Text.RegularExpressions.Regex.Match(s.Replace("\u00a0", ""), @"−?\d+(,\d+)?");
        Is(m.Success && Question.Read(m.Value, out _), "no number in " + s); Question.Read(m.Value, out double v); return v;
    }
    static void WavesNear(double a, double b, double part, string what) => Close(a, b, Math.Abs(b) * part + 1e-12, what);
    static List<double> WavesNumbers(string s) => System.Text.RegularExpressions.Regex.Matches(s.Replace("\u00a0", ""), @"−?\d+(,\d+)?").Select(m => { Question.Read(m.Value, out double v); return v; }).ToList();
    static List<Shape> WavesVisible(Bench b, string colour) => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == colour).ToList();

    public static IEnumerable<(string, Action)> ExamWaves()
    {
        yield return ("exam-siren-drives-past: the wave fronts give the same answers as the formula", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-siren-drives-past", seed); var car = b.E.Scene.Props.Find(p => p.Model.Name == "Ambulance");
                Is(b.Read("Thandi's phone") == "?" && b.Read("Speed of the ambulance") == "?" && b.E.Graph() == null, "nothing is given away");
                var given = WavesNumbers(((ExamProblem)b.E).Problem[1]); double f1 = given[0], f2 = given[1];
                // Speed from two places of the ambulance and the clock.
                b.Set("time", 0.1).Wait(0.02); double x1 = car.At.X * 2; b.Set("time", 0.8).Wait(0.02); double v = (car.At.X * 2 - x1) / 0.695;
                WavesNear(b.Q("Speed of the ambulance").Answer(), v, 0.02, "speed");
                WavesNear(f1 / f2, (340 + v) / (340 - v), 0.005, "the two readings"); double fs = b.Q("Frequency of the siren").Answer(); Is(fs < f1 && fs > f2, "the siren is between the readings");
                // The gaps between the drawn wave fronts, in front and behind, are in the ratio of the two wavelengths.
                b.Set("time", 0.3).Wait(0.02); var rings = b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == "1D4ED8" && s.Alpha > 0.05).GroupBy(s => s.Scale.X).Select(g => g.First()).OrderBy(s => s.Scale.X).ToList();
                double front = rings[2].At.X + rings[2].Scale.X - rings[1].At.X - rings[1].Scale.X, back = rings[1].At.X - rings[1].Scale.X - rings[2].At.X + rings[2].Scale.X;
                WavesNear(back / front, f1 / f2, 0.002, "gaps"); WavesNear(front / (front + back) * 2, fs / f1, 0.002, "wavelength in front");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Graph() != null, "the graph appears at the end");
                b.Q("Speed of the ambulance").Prove(); b.Wait(9); var sign = WavesNumbers(b.E.Scene.Signs.First(s => s.Text.Contains(" m in ")).Text);
                WavesNear(sign[0] / sign[1], WavesNumber(b.Read("Speed of the ambulance")), 0.01, "the measured speed");
            }
        });
        yield return ("exam-drive-towards-siren: readings, graph and answers agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-drive-towards-siren", seed); var given = WavesNumbers(((ExamProblem)b.E).Problem[1]); double f10 = given.First(x => x > 300), f20 = given.Last();
                b.Pick("speed", "0 m·s⁻¹"); Is(b.Read("App in the car") == "?", "the frequency of the siren is hidden"); b.Pick("speed", "30 m·s⁻¹"); Is(b.Read("App in the car") == "?", "the third reading is hidden");
                b.Pick("speed", "20 m·s⁻¹"); Close(WavesNumber(b.Read("App in the car")), f20, 0.051, "reading at 20"); Is(b.E.Graph().Series[0].Points.Min(p => p.x) == 10, "the line does not reach the axis yet");
                double fs = b.Q("Frequency of the siren from the graph").Answer(), v = b.Q("Speed of sound").Answer();
                Is(v > 325 && v < 356, "the speed of sound is possible: " + v); WavesNear((v + 10) / v * fs, f10, 0.0002, "10 m/s"); WavesNear((v + 20) / v * fs, f20, 0.0002, "20 m/s");
                WavesNear((v + 30) / v * b.Q("A new siren and a faster car").Answer(), f10, 1e-6, "the new siren");
                b.AnswerAll(); b.Q("Speed of sound").Prove(); b.Wait(10);
                Close(WavesNumber(b.Read("Waves sent out")) / 0.6, fs, 1.7, "waves from the siren"); Close(WavesNumber(b.Read("Waves that reached the car")) / 0.6, f10, 1.7, "waves at the car");
                b.Q("Graph for driving away").Prove(); b.Wait(1); WavesNear(WavesNumber(b.Read("App in the car")), (v - 30) / v * fs, 0.001, "driving away");
            }
        });
        yield return ("exam-train-hooter-echo: the drawn fronts reach the driver at the frequency of the echo", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-train-hooter-echo", seed); var train = b.E.Scene.Props.Find(p => p.Model.Name == "WavesTrain");
                var n = WavesNumbers(((ExamProblem)b.E).Problem[0]); double vs = n[0], fs = n.Last(), echo = b.Q("Frequency of the echo").Answer(), wall = b.Q("Frequency at the cliff").Answer();
                WavesNear(echo, fs * (340 + vs) / (340 - vs), 1e-9, "both shifts"); WavesNear(wall * (340 - vs), fs * 340, 1e-9, "one shift"); Is(b.Read("Frequency at the cliff") == "?", "hidden");
                // At one moment, find how far apart the reflected fronts are, and how fast the train closes on them.
                b.Set("time", 0.27).Wait(0.02); var fronts = WavesVisible(b, "C2410C").Select(s => (s.At.X - s.Scale.X) * 2).OrderBy(x => x).ToList(); Is(fronts.Count >= 3, "fronts are visible");
                double gap = fronts[2] - fronts[1]; int each = (int)Math.Round(gap / (340 / wall)); WavesNear(gap / each, 340 / wall, 0.001, "wavelength of the reflected sound"); WavesNear((340 + vs) / (gap / each), echo, 0.001, "waves met each second");
                double x = train.At.X; b.Set("time", 0.36).Wait(0.02); WavesNear((train.At.X - x) * 2 / 0.09, vs, 0.03, "speed of the train");
                Is(train.At.X < 8, "the train stops before the cliff"); b.AnswerAll(); Is(b.E.Percent == 100, "all right");
            }
        });
        yield return ("exam-star-spectra-shift: the lines that shift to the red belong to the galaxy that moves away", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-star-spectra-shift", seed); var dark = b.E.Scene.Shapes.Where(s => s.Colour == "05070B").ToList(); double Nm(Shape s) => 600 + s.At.X / 7.5 * 500;
                var x = dark.Take(4).Select(Nm).ToList(); bool Longer(int row) => Enumerable.Range(0, 4).All(i => Nm(dark[row * 4 + i]) > x[i]); Is(Longer(1) != Longer(2), "one of each");
                var q = b.Q("Which galaxy moves away"); Is(q.Options[q.Right].StartsWith(Longer(1) ? "Y: " : "Z: "), "the right spectrum");
                double seen = Nm(dark[(Longer(1) ? 1 : 2) * 4 + 1]); WavesNear(b.Q("Frequency of the shifted line").Answer(), 3e8 / (seen * 1e-9) / 1e14, 0.002, "frequency");
                Is(dark.All(s => VisibleWavesNm(Nm(s))), "every line can be seen"); b.AnswerAll(); q.Prove(); b.Wait(1);
                var white = b.E.Scene.Shapes.Where(s => s.Colour == "FFFFFF").ToList(); for (int i = 0; i < 4; i++) Close(white[(Longer(1) ? 0 : 4) + i].At.X, dark[(Longer(1) ? 4 : 8) + i].At.X, 0.02, "the copy fits");
            }
        });
        yield return ("exam-photocell-three-colours: energies, speed and photons from full constants, and only red ejects nothing", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-photocell-three-colours", seed); var p = ((ExamProblem)b.E).Problem; var f = WavesNumbers(p[2].Replace("10¹⁴", "")); double fg = f[0] * 1e14, fb = f[1] * 1e14;
                double ek = WavesNumbers(p[1].Substring(p[1].IndexOf("values is")))[0] * 1e-20, w = VisibleLight.H * fg - ek;
                WavesNear(b.Q("Work function of the metal").Answer() * 1e-19, w, 1e-6, "work function"); Is(Math.Abs(w - 3.42e-19) < 0.01e-19 || Math.Abs(w - 3.78e-19) < 0.01e-19, "a known metal: " + w); Is(VisibleLight.H * 4.5e14 < w, "red is below the threshold");
                double v = Math.Sqrt(2 * (VisibleLight.H * fb - w) / 9.11e-31); WavesNear(b.Q("Speed with blue light").Answer() * 1e5, v, 1e-6, "speed"); Is(v < 1e6, "far below the speed of light");
                foreach (double hz in new[] { 4.5e14, fg, fb }) Is(VisibleLight.Seen(3e8 / hz * 1e9), "a colour that can be seen");
                double amp = WavesNumbers(b.Q("Number of photons").Ask).First(x => x < 10); WavesNear(b.Q("Number of photons").Answer() * 1e14 * 1.6e-19 / 10, amp * 1e-6, 0.002, "photons give the current");
                int Black() => b.E.Scene.Dots.Count(d => d.Colour == "111827");
                b.Pick("lamp", "Red"); Is(b.Read("Ammeter") == "?", "red is hidden"); b.Pick("bright", "High").Wait(5); Is(Black() == 0, "red ejects nothing");
                b.Pick("lamp", "Green"); b.Pick("bright", "Normal").Wait(5); int few = Black(); Is(few > 0, "green ejects electrons"); Close(WavesNumber(b.Read("Ammeter")), amp, 0.006, "current");
                b.Pick("bright", "High").Wait(5); Is(Black() > few, "brighter light gives more electrons"); Is(b.Read("Ammeter") == "?", "the effect of intensity is hidden");
                b.AnswerAll(); Is(b.E.Percent == 100, "all right"); b.Pick("lamp", "Red"); Is(WavesNumber(b.Read("Ammeter")) == 0, "no current");
            }
        });
        yield return ("exam-photon-energy-graph: both points lie on one line with gradient 2/m", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-photon-energy-graph", seed); var n = WavesNumbers(((ExamProblem)b.E).Problem[1].Replace("× 10⁻¹⁹", "").Replace("× 10¹¹", "").Replace("v²", "").Replace("m²", "")); double high = n[0], sq = n[1], low = n[2];
                double w = b.Q("Work function from the graph").Answer(), x = b.Q("Value of X").Answer();
                WavesNear((high - w) * 1e-19, 0.5 * 9.11e-31 * sq * 1e11, 1e-6, "energy at the first point"); WavesNear((sq - x) * 1e11 / ((high - low) * 1e-19), 2 / 9.11e-31, 1e-6, "gradient"); Is(x > 0.5, "X is above zero");
                var m = b.Q("Name the metal"); Close(WavesNumber(m.Options[m.Right]), w, 0.006, "the metal");
                Is(b.E.Graph().Series.Sum(s => s.Points.Count) == 1, "only the given point is shown");
                b.Set("energy", w + 0.05).Wait(0.1); Is(!System.Text.RegularExpressions.Regex.IsMatch(b.E.Controls.OfType<LabSlider>().First(c => c.Id == "energy").Text, "^[0-9,]+$") || Math.Abs(w + 0.05 - high) < 0.06, "the work function is not on the slider"); Is(b.Read("v²<sub>max</sub> (× 10¹¹ m²·s⁻²)") == "?" || Math.Abs(w + 0.05 - high) < 0.05, "v² is hidden");
                b.Set("energy", 3.2).Wait(4); Is(b.E.Scene.Dots.All(d => d.Colour != "111827"), "too little energy ejects nothing");
                b.AnswerAll(); Is(b.E.Percent == 100, "all right"); b.Set("energy", low).Wait(0.1); Close(WavesNumber(b.Read("v²<sub>max</sub> (× 10¹¹ m²·s⁻²)")), x, 0.006, "X in the scene");
                var g = b.E.Graph(); double Grad(int i) => (g.Series[i].Points[1].y - g.Series[i].Points[0].y) / (g.Series[i].Points[1].x - g.Series[i].Points[0].x);
                WavesNear(Grad(0), 0.663, 0.001, "gradient h"); WavesNear(Grad(1), 0.663, 0.001, "gradient h for zinc"); Is(g.Series[1].Points[0].x > g.Series[0].Points[0].x, "zinc starts further right");
            }
        });
        yield return ("exam-electroscope-ultraviolet: only ultraviolet light lets the foil fall", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-electroscope-ultraviolet", seed); var foil = b.E.Scene.Props.Find(p => p.Model.Name == "WavesElectroscope")["Foil"]; var n = WavesNumbers(((ExamProblem)b.E).Problem[1]);
                double q = Math.Abs(n[0]), nm = n[1], f = 3e8 / (nm * 1e-9), f0 = b.Q("Threshold frequency of zinc").Answer() * 1e15;
                WavesNear(f0 * VisibleLight.H, 6.88e-19, 1e-6, "threshold"); Is(f > f0 && 3e8 / 530e-9 < f0, "ultraviolet is above it and green is below");
                WavesNear(b.Q("Kinetic energy with ultraviolet light").Answer() * 1e-19, VisibleLight.H * (f - f0), 1e-6, "kinetic energy"); WavesNear(b.Q("Number of photons").Answer() * 1e10 * 1.6e-19, q * 1e-9, 1e-6, "charge");
                double full = foil.Turn.Z; Is(full > 30, "the foil stands out"); b.Pick("light", "Green"); b.Pick("bright", "High").Wait(8); Close(foil.Turn.Z, full, 0.5, "green does nothing");
                b.Pick("light", "Ultraviolet").Wait(12); Close(foil.Turn.Z, 0, 0.5, "the foil hangs down"); b.Press("charge").Wait(0.1); b.AnswerAll(); Is(b.E.Percent == 100, "all right");
            }
        });
        yield return ("exam-energy-levels-spectra: the lines, the arrows and the answers use the same energies", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-energy-levels-spectra", seed); var p = ((ExamProblem)b.E).Problem[1]; var e = System.Text.RegularExpressions.Regex.Matches(p, @"= (\d,\d) ×").Select(m => WavesNumber(m.Groups[1].Value)).ToList(); Is(e.Count == 4, "four levels");
                WavesNear(b.Q("Frequency from two energy levels").Answer() * 1e14 * VisibleLight.H, (e[2] - e[0]) * 1e-19, 1e-6, "frequency");
                double f0 = WavesNumbers(b.Q("Light from the gas on a metal").Ask.Split("threshold")[1])[0]; WavesNear(b.Q("Light from the gas on a metal").Answer() * 1e-19, (e[3] - e[0]) * 1e-19 - VisibleLight.H * f0 * 1e14, 1e-6, "kinetic energy"); Is(b.Q("Light from the gas on a metal").Answer() > 0.5, "electrons are ejected");
                // The six gaps, sorted: only the falls to E1 can be seen, and the smallest gap is the answer to 1.4.
                var gaps = new List<(double gap, int from, int to)>(); for (int i = 1; i < 4; i++) for (int j = 0; j < i; j++) gaps.Add((e[i] - e[j], i + 1, j + 1)); gaps.Sort();
                foreach (var g in gaps) Is(VisibleLight.Seen(3e8 * VisibleLight.H / (g.gap * 1e-19) * 1e9) == (g.to == 1), $"E{g.from} to E{g.to}");
                Is(gaps[1].gap - gaps[0].gap > 0.15, "one gap is clearly the smallest"); var q = b.Q("Longest wavelength"); Is(q.Options[q.Right] == $"E<sub>{gaps[0].from}</sub> to E<sub>{gaps[0].to}</sub>", "longest wavelength");
                double odd = WavesNumbers(b.Q("Which photons can be absorbed").Ask)[0]; Is(gaps.Where(g => g.to == 1).All(g => Math.Abs(g.gap - odd) > 0.2), "the odd photon fits no gap");
                b.Pick("gas", "Cool gas in white light").Wait(1); Is(WavesVisible(b, "05070B").Count == 0, "the dark lines are hidden"); Is(b.Read("Wavelength") == "?", "hidden");
                b.Pick("gas", "Hot gas").Wait(1); var bright = b.E.Scene.Shapes.Where(s => s.Visible && s.At.Y > 4.8).Select(s => s.At.X).ToList(); Is(bright.Count == 3, "three bright lines");
                b.AnswerAll(); Is(b.E.Percent == 100, "all right"); b.Pick("gas", "Cool gas in white light").Wait(1); var dark = WavesVisible(b, "05070B").Select(s => s.At.X).ToList(); Is(dark.SequenceEqual(bright), "dark lines at the same places");
            }
        });
    }
    static bool VisibleWavesNm(double nm) => nm > 380 && nm < 750;
}
