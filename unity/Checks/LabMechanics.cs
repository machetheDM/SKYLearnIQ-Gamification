using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static double Value(Bench b, string reading) { var t = b.Read(reading).Trim(); int n = 0; while (n < t.Length && "0123456789,+−\u00a0".IndexOf(t[n]) >= 0) n++; Is(Question.Read(t.Substring(0, n).Replace("+", ""), out double v), $"{reading} reads '{t}'"); return v; }
    static string Typed(double v) => v.ToString("R", CultureInfo.InvariantCulture);
    static double Time(Cell c) => c.Text == null ? c.Number : c.Text == "at rest" ? 0 : double.Parse(c.Text.Split(' ')[0].Replace(',', '.'), CultureInfo.InvariantCulture) * (c.Text.EndsWith("left") ? -1 : 1);
    static double Speed(Cell c) { double t = Time(c); return t == 0 ? 0 : 0.1 / t; }
    static bool Can(Bench b, string id) { var c = b.E.Controls.First(x => x.Id == id); return c.Visible() && c.Enabled(); }
    static Bench Trolleys(Bench b, string what, double push, double ma, double mb)
    {
        if (b.E.Controls.OfType<LabButton>().First(x => x.Id == "go").Caption == "Set up again") b.Press("go");
        b.Pick("event", what).Set("massA", ma).Set("massB", mb); if (what != "Spring explosion") b.Set("push", push);
        b.Press("go").Wait(0.1); return b.Until(() => Can(b, "go"), 20);
    }
    static void Climb(Bench b, string pace, double late, double lateStop)
    {
        if (b.E.Controls.OfType<LabButton>().First(x => x.Id == "go").Caption.StartsWith("Back")) b.Press("go");
        b.Pick("pace", pace).Press("go").Until(() => b.E.Scene.Signs.Any(s => s.Text == "GO!"), 5).Wait(late).Press("watch");
        // The top yellow step is 3,06 m up. The learner's front foot lands there.
        b.Until(() => b.E.Controls.OfType<LabButton>().First(x => x.Id == "go").Caption.StartsWith("Back"), 30).Wait(lateStop).Press("watch");
    }

    public static IEnumerable<(string, Action)> Mechanics()
    {
        yield return ("momentum-trolleys: total momentum is the same before and after, within 7%", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("momentum-trolleys", seed);
                foreach (var (what, push, ma, mb) in new[] { ("Stick together", 3, 0.5, 0.75), ("Bounce apart", 4, 1, 0.5), ("Spring explosion", 1, 0.5, 1.0), ("Bounce apart", 5, 0.5, 1), ("Bounce apart", 3, 0.75, 0.75), ("Stick together", 1, 0.5, 1), ("Spring explosion", 1, 1, 0.5) })
                {
                    Trolleys(b, what, push, ma, mb).Record(); var r = b.E.Table.Rows.Last();
                    double before = ma * Speed(r[3]), a = ma * Speed(r[4]), after = a + mb * Speed(r[5]);
                    if (what == "Spring explosion") { Is(before == 0 && a < -0.1, "A moves left"); Close(after, 0, 0.02, what); }
                    else { Is(before > 0.1, "A moves right first"); Close(after / before, 1, 0.07, $"{what} {ma} {mb}, seed {seed}"); }
                    if (what == "Bounce apart" && ma < mb) Is(a < 0, "a light trolley bounces back");
                    if (what == "Bounce apart" && ma == mb) Is(r[4].Text == "at rest", "equal masses swap velocities");
                    if (what == "Stick together") Close(Speed(r[4]), Speed(r[5]), 0.02, "both move together");
                }
                Is(b.E.Graph() == null, "the graph waits for the answers");
                Is(b.AnswerAll() == b.E.Total && b.E.Graph() != null, "full marks");
            }
        });
        yield return ("momentum-trolleys: ignoring direction and using centimetres are recognised", () =>
        {
            var b = new Bench("momentum-trolleys", 3);
            Trolleys(b, "Stick together", 3, 0.5, 0.5).Record(); Trolleys(b, "Bounce apart", 3, 0.5, 0.5).Record();
            Trolleys(b, "Bounce apart", 2, 0.5, 0.5); b.E.Record(); Is(b.E.Table.Rows.Count == 2, "the first three rows must be different events");
            Trolleys(b, "Spring explosion", 3, 0.5, 0.75).Record(); Is(b.E.QuestionsOpen, "open");
            var r = b.E.Table.Rows[2]; var q = b.Q("Direction in momentum"); q.Type(Typed(0.5 * -Speed(r[4]) + 0.75 * Speed(r[5]))); Is(q.Codes[0] == "no-direction", q.Codes[0]);
            q = b.Q("Velocity from a light gate"); q.Type(Typed(10 / Time(b.E.Table.Rows[0][3]))); Is(q.Codes[0] == "cm-not-m", q.Codes[0]);
        });
        yield return ("newtons-cradle: as many swing out as in, and energy is conserved only when elastic", () =>
        {
            var b = new Bench("newtons-cradle");
            foreach (var kind in new[] { "Perfectly elastic", "Real steel balls", "Putty on the balls" })
                for (int n = 1; n <= 4; n++)
                {
                    b.Pick("kind", kind).Set("count", n).Set("angle", 30).Press("go").Wait(6);
                    if (b.E.Table.Rows.Count == b.E.Table.MaxRows) b.E.DeleteRow(0);
                    b.Record(); var r = b.E.Table.Rows.Last();
                    Is(r[2].Number == (kind.StartsWith("Putty") ? 5 : n), $"{kind}: {n} in, {r[2].Number} out");
                    Close(r[4].Number / r[3].Number, 1, 0.013, "momentum");
                    double left = r[6].Number / r[5].Number;
                    if (kind.StartsWith("Perf")) Close(left, 1, 0.013, "energy"); else if (kind.StartsWith("Real")) Is(left > 0.85 && left < 0.985, $"steel keeps {left}"); else Close(left, n / 5.0, 0.013, "putty keeps n/5");
                    // v = √(2gh), and one ball has 0,26 kg
                    Close(r[3].Number, n * 0.26 * Math.Sqrt(2 * 9.8 * 0.2 * (1 - Math.Cos(Math.PI / 6))), 0.02 * n, "speed at the bottom");
                    b.Press("go");
                }
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
        yield return ("newtons-cradle: perfectly elastic balls keep swinging in turn", () =>
        {
            var b = new Bench("newtons-cradle"); b.Set("count", 2).Set("angle", 25).Pick("speed", "Real time").Press("go").Wait(7);
            var p = b.E.Graph().Series[0].Points; Close(p.Last().y / p[0].y, 1, 0.01, "total mechanical energy");
        });
        yield return ("free-fall-g: a careful learner finds g from the gradient", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("free-fall-g", seed); b.Press("timer").Press("release").Until(() => Can(b, "dot"), 20);
                foreach (int n in new[] { 3, 6, 9, 12, 15, 17 }) b.Set("dot", n).Record();
                double g = b.Q("g from the gradient").Answer(); Close(g, 9.74, 0.3, "g, seed " + seed);
                // The learner's own sum, from the first and last rows
                var r = b.E.Table.Rows; double own = (r[5][3].Number - r[0][3].Number) / 0.04 / (r[5][1].Number - r[0][1].Number); Close(own / g, 1, 0.05, "two points");
                b.Pick("chart", "Velocity–time"); Is(b.E.Graph().Series[0].Fit, "line of best fit"); Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("free-fall-g: without the timer the tape is blank, and a light mass gives a lower value", () =>
        {
            var b = new Bench("free-fall-g", 2); b.Press("release").Until(() => Can(b, "again"), 20); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && !Can(b, "dot"), "blank tape");
            var g = new List<double>();
            foreach (var m in new[] { "0,2 kg", "1,0 kg" })
            {
                double sum = 0;
                for (int k = 0; k < 8; k++)
                {
                    b.Press("again").Pick("load", m).Press("timer").Press("release").Until(() => Can(b, "dot"), 20); while (b.E.Table.Rows.Count > 0) b.E.DeleteRow(0);
                    foreach (int n in new[] { 2, 4, 6, 8, 10, 12, 14, 16, 17 }) b.Set("dot", n).Record();
                    sum += b.Q("g from the gradient").Answer() / 8;
                }
                g.Add(sum);
            }
            Is(g[0] < g[1] && g[0] > 9.2, $"{g[0]} and {g[1]}");
        });
        yield return ("ball-thrown-up: heights, times and signs", () =>
        {
            var b = new Bench("ball-thrown-up"); b.Set("speed", 7).Press("go").Wait(0.02).Until(() => Can(b, "look"), 10);
            double down = (7 + Math.Sqrt(49 + 2 * 9.8 * 6)) / 9.8; Is(down - 2.04 < 0.1, "flight time " + down);
            b.Set("look", 0.7).Record(); var r = b.E.Table.Rows[0]; Close(r[3].Number, 7 * 0.7 - 4.9 * 0.49, 1e-6, "position"); Close(r[4].Number, 7 - 9.8 * 0.7, 1e-6, "velocity"); Close(r[5].Number, -9.8, 1e-9, "acceleration");
            b.Pick("positive", "Down").Pick("zero", "Ground").Record(); r = b.E.Table.Rows[1]; Close(r[3].Number, -(6 + 7 * 0.7 - 4.9 * 0.49), 1e-6, "position from the ground, down positive"); Close(r[4].Number, 9.8 * 0.7 - 7, 1e-6, "velocity"); Close(r[5].Number, 9.8, 1e-9, "acceleration");
            b.Set("look", 2).Record(); Is(b.AnswerAll() == b.E.Total, "full marks");
            b.Press("go").Pick("motion", "Dropped, then bounces").Press("go").Until(() => Can(b, "look"), 12).Pick("chart", "Velocity");
            Is(b.E.Graph().Series.Count(s => s.Line) == 6, "three falls, two bounces and the zero line");
        });
        yield return ("ball-thrown-up: forgetting the roof is recognised", () =>
        {
            for (int seed = 1; seed <= 4; seed++) { var q = new Bench("ball-thrown-up", seed).Q("Maximum height"); q.Type(Typed(q.Slips[0].Value())); Is(q.Codes[0] == "forgot-roof", q.Codes[0]); }
        });
        yield return ("work-energy-incline: net work equals the change in kinetic energy", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("work-energy-incline", seed);
                foreach (var (what, angle, pull) in new[] { ("Pulled up", 25, 18), ("Pulled up", 10, 14), ("Slides down", 35, 0), ("Slides down", 20, 0) })
                {
                    if (b.E.Controls.OfType<LabButton>().First(x => x.Id == "go").Caption == "Back to the start") b.Press("go");
                    b.Pick("motion", what).Set("angle", angle); if (pull > 0) b.Set("pull", pull);
                    b.Press("go").Wait(0.1).Until(() => b.E.Message.StartsWith("The clock"), 20).Record(); var r = b.E.Table.Rows.Last();
                    Close(r[2].Number, 0.6, 1e-9, "distance"); Close(r[3].Number + r[4].Number + r[5].Number, r[6].Number, 1e-9, "sum"); Close(r[7].Number / r[6].Number, 1, 0.025, "work-energy theorem");
                    Close(r[4].Number, (pull > 0 ? -1 : 1) * 19.6 * Math.Sin(angle * Math.PI / 180) * 0.6, 1e-6, "work by the weight"); Is(r[5].Number < 0, "friction does negative work");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("work-energy-incline: a weak pull or a gentle slope moves nothing", () =>
        {
            var b = new Bench("work-energy-incline"); b.Set("angle", 35).Set("pull", 8).Press("go").Wait(2); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.Read("Distance moved").StartsWith("0,00 "), "stays");
            b.Pick("motion", "Slides down").Set("angle", 10).Press("go").Wait(2); Is(b.Read("Speed").StartsWith("0,00 "), "stays");
        });
        yield return ("power-stairs: a careful timekeeper finds the same work and more power when running", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("power-stairs", seed); b.Set("mass", 60);
                foreach (var p in new[] { "Walk", "Jog", "Run" }) { Climb(b, p, 0.2, 0.2); b.Record(); }
                var t = b.E.Table.Numbers("Time"); Is(t[0] > t[1] && t[1] > t[2] && t[0] > 9 && t[0] < 13 && t[2] > 3.5 && t[2] < 5.6, string.Join(" ", t));
                Close(b.Q("Work against gravity").Answer(), 60 * 9.8 * 3.06, 1e-6, "work"); double w = b.Q("Average power").Answer(); Close(w, 60 * 9.8 * 3.06 / t[2], 1e-6, "power"); Is(w > 300 && w < 550, "power " + w);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("power-stairs: a bad time is refused", () =>
        {
            var b = new Bench("power-stairs"); b.Pick("pace", "Walk").Press("go").Until(() => b.E.Scene.Signs.Any(s => s.Text == "GO!")).Wait(3).Press("watch").Wait(2).Press("watch").Wait(12); b.E.Record();
            Is(b.E.Table.Rows.Count == 0, "refused: " + b.E.Message);
        });
        yield return ("escape-road: the stopping distance follows the work-energy theorem", () =>
        {
            foreach (var (kmh, slope, t, sand) in new[] { (80, 5, 16, false), (60, 0, 8, false), (60, 0, 26, false), (60, 8, 20, true), (120, 2, 20, false) })
            {
                var b = new Bench("escape-road"); b.Set("speed", kmh).Set("slope", slope).Set("mass", t).Pick("surface", sand ? "Sand" : "Loose gravel").Press("go").Until(() => Can(b, "go"), 60);
                double v = kmh / 3.6, r = slope * Math.PI / 180, far = v * v / (2 * 9.8 * ((sand ? 0.15 : 0.25) * Math.Cos(r) + Math.Sin(r)));
                if (far < 100) { Is(b.E.Message.Contains("stopped after"), b.E.Message); Close(Value(b, "Distance in the bed"), far, 1, "distance"); }
                else { Is(b.E.Message.Contains("did not stop"), b.E.Message); double end = Math.Sqrt(v * v * (1 - 100 / far)) * 3.6; Is(b.E.Message.Contains(Quest.Text.Num(end, 0) + " km·h⁻¹"), b.E.Message); }
            }
            for (int seed = 1; seed <= 6; seed++) { var b = new Bench("escape-road", seed); double x = b.Q("Stopping distance").Answer(); Is(x > 40 && x < 100, "a sensible distance: " + x); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
    }
}
