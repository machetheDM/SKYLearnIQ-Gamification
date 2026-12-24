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
    }
    static bool VisibleWavesNm(double nm) => nm > 380 && nm < 750;
}
