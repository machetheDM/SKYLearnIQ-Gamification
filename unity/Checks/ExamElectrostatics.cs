using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static Shape ElectrostaticsArrowOf(Bench b, string name) { int i = b.E.Scene.Signs.FindIndex(s => s.Text == name); Is(i >= 0, "there is no arrow called " + name); var sign = b.E.Scene.Signs[i]; return b.E.Scene.Shapes.Where(s => s.Colour == sign.Colour && s.Bright && s.Visible).OrderBy(s => (s.At - sign.At).Length).FirstOrDefault(); }
    /// <summary>The length of an arrow as it is drawn, or 0 if it is hidden.</summary>
    static V3 ElectrostaticsTip(Shape s) => s == null ? V3.Zero : new V3(s.Points[s.Points.Length - 3], s.Points[s.Points.Length - 2], s.Points[s.Points.Length - 1]);
    static List<Prop> ElectrostaticsBalls(Bench b, string model = "ElectrostaticsSphere") => b.E.Scene.Props.Where(p => p.Model.Name == model).ToList();
    static void ElectrostaticsNoLeak(string id, int seed, Func<Bench, IEnumerable<string>> hidden)
    {
        var b = new Bench(id, seed);
        foreach (var q in b.E.Questions) { q.Show?.Invoke(); b.Wait(0.1); foreach (var name in hidden(b)) Is(b.Read(name) == "?", $"{id}: {name} is hidden while question {q.Number} is open"); }
    }

    public static IEnumerable<(string, Action)> ExamElectrostatics()
    {
        yield return ("exam-zero-field: the arrows and the forces agree with the answers", () =>
        {
            ElectrostaticsNoLeak("exam-zero-field", 3, b => new[] { "Force on each", "Net field at X" });
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-zero-field", seed); var balls = ElectrostaticsBalls(b); var probe = b.E.Scene.Props.Find(p => p.Model.Name == "ElectrostaticsProbe");
                // Find by hand the place where the arrows are equally long.
                double Unequal(double v) { b.Set("place", v).Wait(0.05); return ElectrostaticsTip(ElectrostaticsArrowOf(b, "E from P")).X + ElectrostaticsTip(ElectrostaticsArrowOf(b, "E from S")).X; }
                var slider = (LabSlider)b.E.Controls.First(c => c.Id == "place"); Is(slider.Text == "r = ?", "the slider does not give r away");
                double best = slider.Min; for (double v = slider.Min; v <= slider.Max; v += slider.Step) if (Math.Abs(Unequal(v)) < Math.Abs(Unequal(best))) best = v;
                double r = b.Q("Point of zero field").Answer(); Close(best, r, 0.02 * r, "the place where the arrows are equal");
                b.Set("place", best).Wait(0.05); double wide = balls[1].At.X - balls[0].At.X, share = (probe.At.X - balls[0].At.X) / wide; Close(share, 1 / (1 + Math.Sqrt(ElectrostaticsMicro(ElectrostaticsName(b, "S")) / ElectrostaticsMicro(ElectrostaticsName(b, "P")))), 0.02, "the place in the scene");
                b.AnswerAll(); b.Press("touch").Until(() => balls[0].At.X > -1, 3).Wait(6);
                Is(ElectrostaticsName(b, "P") == ElectrostaticsName(b, "S"), "the charges are equal after the spheres touch");
                b.Q("Zero field after contact").Prove(); b.Wait(0.1); Is(b.Read("Net field at X") == "0 N·C⁻¹", "no field halfway"); Close(probe.At.X, 0, 0.01, "halfway");
            }
        });
    }
    /// <summary>The charge that stands next to a sphere's name in the scene.</summary>
    static string ElectrostaticsName(Bench b, string name) => b.E.Scene.Signs.First(s => s.Text.StartsWith(name + "  ")).Text.Substring(3);
    static double ElectrostaticsMicro(string text) { Is(Question.Read(text.Replace("+", "").Split(' ')[0], out double v), text); return v; }
}
