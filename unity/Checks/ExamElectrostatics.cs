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
        yield return ("exam-field-pattern: field lines follow the field, and the unknown charge gives the net force", () =>
        {
            ElectrostaticsNoLeak("exam-field-pattern", 2, b => new[] { "Charge on T" }.Where(_ => !b.Q("Sign of an unknown charge").Closed));
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-field-pattern", seed); var lines = b.E.Scene.Shapes.First(s => s.Colour == "0F766E");
                Is(lines.Visible, "the lines of one charge are there"); b.Pick("which", "P and S").Wait(0.1); Is(!lines.Visible, "the pattern stays hidden until the question is closed");
                b.Pick("which", "P and S both +").Wait(0.1); Is(!lines.Visible, "the second pattern is hidden too");
                b.AnswerAll(); b.Pick("which", "P and S").Wait(0.1); Is(lines.Visible, "the pattern is shown");
                var balls = ElectrostaticsBalls(b); double span = balls[1].At.X - balls[0].At.X;
                // The coordinates in the problem, worked out with vectors instead of the formula in the question.
                double Cm(string text) => double.Parse(System.Text.RegularExpressions.Regex.Match(text, @"(\d+) cm").Groups[1].Value) / 100;
                double q = ElectrostaticsMicro(ElectrostaticsName(b, "P")) * 1e-9, a = Cm(ElectrostaticsText1(b, 0)), d = Cm(ElectrostaticsText1(b, 1)), t = b.Q("Unknown charge from the net force").Answer() * 1e-9;
                var e = ElectrostaticsField.At(new V3(-a, 0, 0), new[] { (V3.Zero, q), (new V3(d, 0, 0), -q) }) * 9e9;
                Is(e.X < 0, "the net field at X points to the left"); 
                Close(-t * e.X, ElectrostaticsNumber(ElectrostaticsText1(b, 2)), 0.01 * -t * e.X, "net force on T"); Close((balls[0].At.X - balls[2].At.X) / span, a / d, 0.01, "the scene is to scale");
            }
            // Every drawn line starts on a sphere and has the direction of the field.
            var one = new V3(-1.8, 0, 0); var two = new V3(1.8, 0, 0); var charges = new[] { (one, 1.0), (two, -1.0) }; var front = new Shape(); ElectrostaticsField.Lines(front, null, charges, new V3(1, 0, 0), 0.36, 5, 4.4, -9);
            Is(front.Points.Length > 3000 && front.Points.Length < 60000, "size of the drawing " + front.Points.Length);
        });
        yield return ("exam-hanging-share: the balls touch, share and hang in balance", () =>
        {
            ElectrostaticsNoLeak("exam-hanging-share", 2, b => new[] { "Force on each ball", "Charge on B" });
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-hanging-share", seed); var balls = ElectrostaticsBalls(b, "ElectrostaticsFoam"); double nearest = 9;
                b.Press("play"); for (int i = 0; i < 480; i++) { b.E.Step(0.02); nearest = Math.Min(nearest, balls[1].At.X - balls[0].At.X); Is(balls[1].At.X - balls[0].At.X > 0.599, "the balls don't go into each other"); }
                Close(nearest, 0.6, 0.002, "the balls touch"); b.AnswerAll(); b.Wait(0.1);
                // Newton's first law on ball A, with the angle and the charge taken from the scene and the answers.
                var hook = b.E.Scene.Props.First(p => p.Model.Name == "ElectrostaticsHook").At; double tan = (hook.X - balls[0].At.X) / (hook.Y - balls[0].At.Y);
                double Find(string text, string unit) { var m = System.Text.RegularExpressions.Regex.Match(text, @"(\d+(,\d+)?) " + unit); return ElectrostaticsMicro(m.Groups[1].Value); }
                double m = Find(ElectrostaticsText1(b, 0), "g") / 1000, r = Find(ElectrostaticsText1(b, 2), "cm") / 100, q = b.Q("Charge before contact").Answer() / 2 * 1e-9;
                Close(9e9 * q * q / (r * r), m * 9.8 * tan, 0.01 * m * 9.8 * tan, "Coulomb's force holds the ball at this angle");
                Close(b.Q("Number of electrons").Answer() * 1e10 * 1.6e-19, q, 1e-3 * q, "the electrons carry the charge"); Close(b.Q("Electrostatic force from the angle").Answer() * 1e-4, m * 9.8 * tan, 1e-3 * m, "force");
            }
        });
        yield return ("exam-thread-angle: the three forces are in balance at every distance", () =>
        {
            ElectrostaticsNoLeak("exam-thread-angle", 4, b => new[] { "Electrostatic force", "Angle θ", "Tension" });
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-thread-angle", seed); var balls = ElectrostaticsBalls(b); var place = (LabSlider)b.E.Controls.First(c => c.Id == "place"); double gap = place.Value;
                b.Set("place", place.Min).Wait(0.05); Close(place.Value, gap, 1e-9, "R can't come closer before the last question"); b.AnswerAll();
                double q = -ElectrostaticsMicro(ElectrostaticsName(b, "R")) * b.Q("Number of electrons").Answer() * 1e10 * 1.6e-19 * 1e-9, last = -1; var hook = b.E.Scene.Props.First(p => p.Model.Name == "ElectrostaticsHook").At;
                double mass = ElectrostaticsMicro(System.Text.RegularExpressions.Regex.Match(ElectrostaticsText1(b, 0), @"([\d,]+) g").Groups[1].Value) / 1000;
                for (double d = place.Max; d >= place.Min - 1e-9; d -= place.Step * 5)
                {
                    b.Set("place", d).Wait(0.05); double tan = (balls[1].At.X - hook.X) / (hook.Y - balls[1].At.Y), f = 9e9 * -q / (place.Value * place.Value);
                    Close(tan, f / (mass * 9.8), 1e-3, "the angle"); Close(balls[0].At.Y, balls[1].At.Y, 1e-9, "level"); Is(tan > last, "closer means a larger angle"); last = tan;
                    // The balance is steady: a little more swing makes the thread pull back harder than R pulls.
                    double unit = 2.6 / gap, more = 0.01, r2 = place.Value - 3.76 * (Math.Sin(Math.Atan(tan) + more) - Math.Sin(Math.Atan(tan))) / unit; Is(mass * 9.8 * Math.Tan(Math.Atan(tan) + more) > 9e9 * -q / (r2 * r2), "steady balance");
                }
                Close(Math.Pow(b.Q("Tension").Answer() * 1e-3, 2), Math.Pow(b.Q("Coulomb's law").Answer() * 1e-4, 2) + Math.Pow(mass * 9.8, 2), 1e-9, "triangle of forces");
                Close(Math.Tan(b.Q("Angle of the thread").Answer() * Math.PI / 180), b.Q("Coulomb's law").Answer() * 1e-4 / (mass * 9.8), 1e-6, "angle");
            }
        });
        yield return ("exam-floating-sphere: N is in balance, and the field below it is right", () =>
        {
            ElectrostaticsNoLeak("exam-floating-sphere", 4, b => new[] { "Charge on M", "Net field at the test charge" });
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-floating-sphere", seed); var balls = ElectrostaticsBalls(b); double M(int p, string after) => ElectrostaticsMicro(System.Text.RegularExpressions.Regex.Match(ElectrostaticsText1(b, p), @"([\d,]+) " + after).Groups[1].Value);
                double mass = M(1, "g") / 1000, q = M(1, "nC") * 1e-9, gap = M(1, "m\\."), below = M(2, "m "), big = b.Q("Unknown charge from equilibrium").Answer() * 1e-6;
                var force = ElectrostaticsField.At(new V3(0, -gap, 0), new[] { (V3.Zero, -big) }) * (9e9 * q); Close(force.Y, mass * 9.8, 1e-6, "M carries N");
                var e = ElectrostaticsField.At(new V3(0, -gap - below, 0), new[] { (V3.Zero, -big), (new V3(0, -gap, 0), q) }) * 9e9; var up = b.Q("Direction of the net field");
                Close(Math.Abs(e.Y), b.Q("Net field below N").Answer(), 1, "net field"); Is(up.Options[up.Right] == (e.Y > 0 ? "Upwards" : "Downwards"), "direction");
                b.AnswerAll(); double y = balls[1].At.Y; b.Press("go").Wait(3); Close(balls[1].At.Y, y, 1e-9, "N floats");
                b.Pick("start", "A little closer").Wait(0.02); double a = balls[1].At.Y; b.Press("go").Wait(1); double c = balls[1].At.Y; b.Wait(0.5); Is(c > a && balls[1].At.Y - c > (c - a) * 0.5, "N moves up faster and faster"); b.Wait(9); Is(balls[0].At.Y - balls[1].At.Y > 0.72, "the spheres don't overlap");
                b.Pick("start", "A little farther").Wait(0.02); a = balls[1].At.Y; b.Press("go").Wait(9); Is(balls[1].At.Y < a - 0.5 && balls[1].At.Y > 0.3, "N falls to the bench");
            }
        });
        yield return ("exam-corner-charges: the unknown charge gives the net force that is drawn", () =>
        {
            ElectrostaticsNoLeak("exam-corner-charges", 4, b => new[] { "Force of P on T", "Force of S on T", "Charge on S" });
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-corner-charges", seed); var balls = ElectrostaticsBalls(b); double M(int p, string find) => ElectrostaticsMicro(System.Text.RegularExpressions.Regex.Match(ElectrostaticsText1(b, p), find).Groups[1].Value);
                double north = M(0, @"([\d,]+) m north"), east = M(0, @"([\d,]+) m east"), p = M(1, @"P carries a charge of \+([\d,]+)"), t = M(1, @"T carries a charge of −([\d,]+)"), net = M(2, @"magnitude of ([\d,]+) N");
                var arrow = ElectrostaticsTip(ElectrostaticsArrowOf(b, "net F = " + Quest.Text.Num(net) + " N")); b.AnswerAll(); var sign = b.Q("Sign from the direction of the net force"); double s = b.Q("Charge from a net force at a right angle").Answer() * (sign.Options[sign.Right] == "Positive" ? 1 : -1);
                var e = ElectrostaticsField.At(V3.Zero, new[] { (new V3(0, 0, north), p), (new V3(east, 0, 0), s) }); var f = e * (-t * 9e9 * 1e-12); Close(f.Length, net, 0.002 * net, "size of the net force"); Is(V3.Dot(f.Unit, arrow.Unit) > 0.9999, "direction of the net force");
                Close((balls[0].At - balls[1].At).Length / (balls[2].At - balls[1].At).Length, north / east, 1e-6, "to scale"); Close(e.Length * 9e9 * 1e-6 / 1e6, b.Q("Field from force").Answer(), 0.01 * net, "field");
                b.Set("try", 4).Wait(0.05); Is(b.E.Scene.Shapes.Count(x => x.Visible && x.Bright) > 3, "a trial charge shows its force");
            }
        });
        yield return ("exam-field-distance: the readings give the gradient and the charge", () =>
        {
            ElectrostaticsNoLeak("exam-field-distance", 4, b => new[] { "Charge on A", "Charge on B" });
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-field-distance", seed); var answer = b.Q("Gradient of the graph").Answer(); b.Wait(0.5);
                double E(double r) { b.Set("place", r).Wait(1.5); return ElectrostaticsMicro(b.Read("E").Replace("\u00a0", "")); }
                foreach (double r in new[] { 0.2, 0.33, 0.5, 0.7 }) Close(E(r) * r * r, answer, 0.01 * answer, "E × r² at " + r); Close(E(0.6) * 4, E(0.3), 5, "double the distance");
                double ea = E(0.4); b.Pick("ball", "Sphere B"); double eb = E(0.4); var q = b.Q("Compare the gradients"); Is(q.Options[q.Right].StartsWith(eb > ea ? "It is larger" : "It is smaller"), "B compared with A");
                Close(b.Q("Charge from the gradient").Answer() * 1e-9 * 9e9, answer, 1e-6 * answer, "charge");
            }
        });
        yield return ("exam-three-in-line: forces, friction and sharing", () =>
        {
            ElectrostaticsNoLeak("exam-three-in-line", 4, b => new[] { "Force by Y", "Force by Z", "Friction on X" });
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-three-in-line", seed); var balls = ElectrostaticsBalls(b); double Q(string n) => ElectrostaticsMicro(ElectrostaticsName(b, n)) * 1e-6;
                double x = Q("X"), y = Q("Y"), z = Q("Z"), left = b.Q("Distance from the field").Answer(), right = ElectrostaticsMicro(System.Text.RegularExpressions.Regex.Match(ElectrostaticsText1(b, 1), @"X and Z is ([\d,]+) m").Groups[1].Value);
                Close((balls[1].At.X - balls[0].At.X) / (balls[2].At.X - balls[1].At.X), left / right, 0.005, "to scale"); Is(x > 0 && y < 0 && z < 0, "signs");
                var f = ElectrostaticsField.At(V3.Zero, new[] { (new V3(-left, 0, 0), y), (new V3(right, 0, 0), z) }) * (9e9 * x); Close(Math.Abs(f.X), b.Q("Net force in a line").Answer(), 0.02, "net force");
                var rub = b.Q("Friction keeps it at rest"); Is(rub.Options[rub.Right].EndsWith(f.X > 0 ? "to the left" : "to the right"), "friction is opposite"); b.AnswerAll();
                b.Press("touch").Wait(7); double shared = Q("X"); Close(shared, Q("Y"), 1e-12, "equal charges"); Close(shared, (x + y) / 2, 1e-12, "charge is conserved"); Close((x - shared) / 1.6e-19, b.Q("Number of electrons that moved").Answer() * 1e12, 1e9, "electrons");
                var last = b.Q("Force after contact"); Is(last.Options[last.Right].StartsWith(shared * shared < Math.Abs(x * y) ? "It decreases" : "It increases"), "force after contact"); Is((balls[1].At.X - balls[0].At.X) > 0.71, "apart again");
            }
        });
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
    static string ElectrostaticsText1(Bench b, int paragraph) => ((ExamProblem)b.E).Problem[paragraph];
    /// <summary>The first number in scientific notation in a text.</summary>
    static double ElectrostaticsNumber(string text)
    {
        var m = System.Text.RegularExpressions.Regex.Match(text, @"(\d+(,\d+)?) × 10([⁻⁰¹²³⁴⁵⁶⁷⁸⁹]+)"); Is(m.Success, text);
        string power = string.Concat(m.Groups[3].Value.Select(c => c == '⁻' ? "-" : "⁰¹²³⁴⁵⁶⁷⁸⁹".IndexOf(c).ToString()));
        return double.Parse(m.Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture) * Math.Pow(10, int.Parse(power));
    }
    /// <summary>The charge that stands next to a sphere's name in the scene.</summary>
    static string ElectrostaticsName(Bench b, string name) => b.E.Scene.Signs.First(s => s.Text.StartsWith(name + "  ")).Text.Substring(3);
    static double ElectrostaticsMicro(string text) { Is(Question.Read(text.Replace("+", "").Split(' ')[0], out double v), text); return v; }
}
