using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static void AtpForcesRide(Bench b, string motion, string way = null, double rate = 0)
    {
        b.Pick("motion", motion); if (way != null) b.Pick("way", way); if (rate > 0) b.Set(Can(b, "rateMoon") ? "rateMoon" : "rate", rate);
        if (motion != "At rest") b.Press("go").Wait(4.5); b.Record();
    }
    static bool AtpForcesSays(Bench b, string words) => b.E.Scene.Signs.Any(s => s.Visible && s.Text.Contains(words));
    static void AtpForcesPull(Bench b, double load, bool record = true)
    {
        var go = b.E.Controls.OfType<LabButton>().First(c => c.Id == "go"); if (go.Caption == "Put the block back") b.Press("go");
        b.Set("load", load).Press("go").Until(() => go.Caption == "Put the block back", 30); if (record) b.Record();
    }
    static string AtpForcesRight(Bench b, string concept) { var q = b.Q(concept); return q.Options[q.Right]; }

    public static IEnumerable<(string, Action)> AtpForces()
    {
        yield return ("newton-lift: N = m(g + a) in every motion, and the gradient is the mass", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("newton-lift", seed); b.Record(); double w = Value(b, "Scale");
                AtpForcesRide(b, "Constant velocity", "Up"); Close(b.E.Table.Rows.Last()[3].Number, w, 5, "constant velocity");
                AtpForcesRide(b, "Speeds up", "Up", 2.5); double up = b.E.Table.Rows.Last()[3].Number; Is(up > w + 100, "speeds up, up");
                Is(!Can(b, "place"), "the Earth comes first");
                AtpForcesRide(b, "Slows down", "Down", 2.5); Close(b.E.Table.Rows.Last()[3].Number, up, 5, "down and slowing is also an upward acceleration"); Is(b.E.Table.Rows.Last()[2].Number == 2.5, "a is up");
                b.Pick("motion", "Speeds up").Pick("way", "Down").Press("go").Wait(4.5); b.E.Record(); Is(b.E.Table.Rows.Count == 4 && b.E.Message.Contains("cut the cable"), "free fall comes next");
                Is(!AtpForcesSays(b, "no normal force"), "N is there"); AtpForcesRide(b, "Cable cut"); Is(b.E.Table.Rows.Last()[3].Number == 0 && AtpForcesSays(b, "no normal force"), "free fall");
                AtpForcesRide0(b, "Speeds up", "Down", 3); Is(b.E.Table.Rows.Count == 5, "another place comes next");
                b.Pick("place", "Moon"); AtpForcesRide(b, "At rest"); double moon = b.E.Table.Rows.Last()[3].Number; Close(moon / w, 1.6 / 9.8, 0.01, "weight on the Moon");
                AtpForcesRide(b, "Speeds up", "Down", 1.5); AtpForcesRide(b, "Speeds up", "Up", 1.5);
                b.Pick("place", "Mars"); AtpForcesRide(b, "At rest"); Close(b.E.Table.Rows.Last()[3].Number / w, 3.7 / 9.8, 0.01, "weight on Mars");
                b.Pick("place", "In orbit").Record(); Is(b.E.Table.Rows.Last()[3].Number == 0 && AtpForcesSays(b, "w = "), "in orbit the scale shows 0, but there is a weight");
                double m = b.Q("Mass from the graph").Answer(); Close(m * 9.8, w, 12, "mass from the gradient, seed " + seed);
                var lines = b.E.Graph().Series; Close(Graph.BestFit(lines.First(s => s.Name == "Moon").Points).gradient, m, 2.5, "the same mass on the Moon");
                Is(b.AnswerAll() == b.E.Total && b.E.Total == 16, "full marks: " + b.E.Total);
            }
        });
        yield return ("newton-lift: known mistakes are recognised", () =>
        {
            var b = new Bench("newton-lift", 3); foreach (var _ in new[] { 1 }) { b.Record(); AtpForcesRide(b, "Speeds up", "Up", 1); AtpForcesRide(b, "Speeds up", "Down", 1); AtpForcesRide(b, "Slows down", "Up", 3); AtpForcesRide(b, "Cable cut"); b.Pick("place", "Mars"); AtpForcesRide(b, "At rest"); }
            var q = b.Q("Reading when the lift slows down"); q.Type(Typed(q.Slips[0].Value())); Is(q.Codes[0] == "wrong-direction-of-a", q.Codes[0]);
            Is(AtpForcesRight(b, "Weightlessness").Contains("only force"), "weightless"); Is(AtpForcesRight(b, "Constant velocity in a lift").StartsWith("It is equal"), "constant velocity");
            var less = b.Q("Less than the weight"); Is(less.Rights.All(r => less.Options[r].Contains("down and speeds up") || less.Options[r].Contains("up and slows down")), "acceleration down");
        });
        yield return ("newton-friction: friction depends on N and the surface, not on area or speed", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("newton-friction", seed);
                // While the block is at rest, friction is equal to the pull and grows with it.
                b.Set("load", 2).Press("go").Wait(0.6); double early = Value(b, "Pull now"); b.Wait(0.5).Press("go"); double later = Value(b, "Pull now"); Is(later > early && AtpForcesSays(b, "Static f = " + b.Read("Pull now")), "static friction grows"); b.Press("go");
                b.Until(() => AtpForcesSays(b, "Kinetic f"), 20); Is(AtpForcesSays(b, "Constant velocity"), "it slides");
                foreach (double n in new[] { 0, 1, 2 }) { b.Until(() => b.E.Controls.OfType<LabButton>().First(c => c.Id == "go").Caption == "Put the block back", 30); AtpForcesPull(b, n); }
                Is(!Can(b, "side"), "loads first"); AtpForcesPull(b, 4);
                AtpForcesPull(b, 3, false); b.E.Record(); Is(b.E.Table.Rows.Count == 4 && b.E.Message.Contains("narrow"), "then the narrow side");
                b.Press("go").Pick("side", "Narrow side"); AtpForcesPull(b, 4); b.Press("go").Pick("speed", "8 cm·s⁻¹"); AtpForcesPull(b, 4);
                var r = b.E.Table.Rows; for (int i = 4; i < 6; i++) { Close(r[i][4].Number / r[3][4].Number, 1, 0.045, "area and speed, static"); Close(r[i][5].Number / r[3][5].Number, 1, 0.045, "area and speed, kinetic"); }
                Is(r.All(x => x[5].Number < x[4].Number), "kinetic is smaller");
                b.Press("go").Pick("surface", "Sandpaper"); AtpForcesPull(b, 4); Is(r[6][5].Number > 1.4 * r[5][5].Number && r[6][4].Number < 20, "sandpaper");
                double mu = b.Q("Coefficient of static friction from the graph").Answer(); Is(mu > 0.31 && mu < 0.44, "μ is " + mu); Close(mu, r[3][4].Number / r[3][3].Number, 0.02, "gradient, seed " + seed);
                Is(b.AnswerAll() == b.E.Total && b.E.Total == 13, "full marks: " + b.E.Total);
            }
        });
        yield return ("newton-seat-belt: the first law, and a belt makes the time longer and the force smaller", () =>
        {
            foreach (double kmh in new[] { 20, 40, 60 })
            {
                var b = new Bench("newton-seat-belt"); double u = kmh / 3.6;
                b.Pick("event", "Hits a barrier").Set("speed", kmh).Press("go").Until(() => Can(b, "go"), 20);
                var g = b.E.Graph().Series; var taxi = g[0].Points; var belt = g[1].Points; var loose = g[2].Points;
                double stop = taxi.First(p => p.y < 0.01).x; Is(loose.Where(p => p.x <= stop).All(p => Math.Abs(p.y - u) < 1e-9), "without a belt the velocity stays constant until the taxi has stopped");
                Close(stop, 1.2 / u, 0.04 / u, "stopping time of the taxi"); Is(belt.First(p => p.y < 0.01).x > stop, "the belt gives");
                double f = Value(b, "Net force, front"), h = Value(b, "Net force, back"); Close(f, 60 * u * u / 1.7, 60, "force with a belt"); Close(h / f, 1.7 / 0.16, 0.7, "about ten times larger without");
                b.Press("go").Pick("event", "Brakes hard").Press("go").Until(() => Can(b, "go"), 20); Close(Value(b, "Net force, front"), 420, 50, "braking"); Is(Value(b, "Net force, back") > 3000, "hits the seat"); Close(b.E.Graph().Series[2].Points.Last().y, 0, 1e-6, "it ends at rest");
                b.Press("go").Pick("event", "Pulls away").Press("go").Until(() => Can(b, "go"), 20); Close(Value(b, "Net force, front"), 150, 60, "pulling away");
            }
        });
        yield return ("newton-seat-belt: only three action–reaction pairs", () =>
        {
            var b = new Bench("newton-seat-belt"); b.Pick("part", "Pairs of forces"); int pairs = 0;
            var names = b.E.Controls.OfType<LabChoice>().First(c => c.Id == "first").Options;
            foreach (var x in names) foreach (var y in names) { b.Pick("first", x).Pick("second", y).Wait(0.1); bool ok = AtpForcesSays(b, "Action–reaction pair"); if (ok) { pairs++; Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text.EndsWith("? no") || s.Text.StartsWith("Both act"))), $"{x} and {y}"); } }
            Is(pairs == 6 && b.Read("Pairs found") == "3 of 3", "pairs " + pairs); b.Pick("first", "Earth on passenger (w)").Pick("second", "Seat on passenger (N)").Wait(0.1); Is(AtpForcesSays(b, "Equal in size? yes") && AtpForcesSays(b, "Both act on the passenger") && AtpForcesSays(b, "Not a pair"), "w and N");
            Is(b.AnswerAll() == b.E.Total && b.E.Total == 11, "full marks: " + b.E.Total);
        });
        yield return ("momentum-change: Δp = F Δt, and its direction is that of the net force", () =>
        {
            var b = new Bench("momentum-change");
            foreach (var (name, id, p0, sign, unit) in new[] { ("Rocket speeds up", "rocket", 6e6, 1, 1000.0), ("Car brakes", "car", 24000.0, -1, 1000.0), ("Ball is kicked back", "ball", 5.16, -1, 0.001) })
            {
                if (b.E.Controls.OfType<LabButton>().First(c => c.Id == "go").Caption == "Set up again") b.Press("go"); b.Pick("which", name);
                foreach (bool low in new[] { true, false })
                {
                    foreach (var what in new[] { "force-", "time-" }) { var s = (LabSlider)b.E.Controls.First(c => c.Id == what + id); if (low) b.Set(s.Id, s.Min); else b.Set(s.Id, s.Max); }
                    double f = ((LabSlider)b.E.Controls.First(c => c.Id == "force-" + id)).Value, t = ((LabSlider)b.E.Controls.First(c => c.Id == "time-" + id)).Value;
                    b.Press("go").Wait(0.5); Close(Value(b, "Momentum now"), p0, p0 * 1e-3, "no net force, no change"); b.Wait(6);
                    double p = Value(b, "Momentum now"); Close(p, p0 + sign * f * t * unit, p0 * 2e-3, name); Is(id == "ball" ? p < 0 : p >= 0, name + " ends at " + p);
                    var line = b.E.Graph().Series.Last().Points; Close((line.Last().y - line[0].y) * (id == "rocket" ? 1e6 : id == "car" ? 1e3 : 1) / (line.Last().x - line[0].x), sign * f * (id == "ball" ? 1 : 1000), 1, "the gradient is the net force"); b.Press("go");
                }
            }
            b.Pick("part", "Systems");
            foreach (var (which, system, isolated) in new[] { ("Rocket speeds up", "Rocket only", false), ("Rocket speeds up", "Rocket and its gas", true), ("Car brakes", "Car only", false), ("Car brakes", "Car and Earth", true), ("Ball is kicked back", "Ball only", false), ("Ball is kicked back", "Ball and player", false) })
            { b.Pick("which", which).Pick("system", system).Wait(0.1); Is(AtpForcesSays(b, "external force is zero: an isolated") == isolated, system); }
            Is(b.AnswerAll() == b.E.Total && b.E.Total == 12, "full marks: " + b.E.Total);
        });
        yield return ("momentum-change: ignoring direction is recognised", () =>
        {
            var b = new Bench("momentum-change", 4); var q = b.Q("Change in momentum of a ball that turns back"); q.Type(Typed(q.Slips[0].Value())); Is(q.Codes[0] == "direction-ignored", q.Codes[0]);
            Is(AtpForcesRight(b, "Isolated system").Contains("net external force is zero"), "isolated");
        });
    }

    /// <summary>A ride that the experiment must refuse to record.</summary>
    static void AtpForcesRide0(Bench b, string motion, string way, double rate) { b.Pick("motion", motion).Pick("way", way).Set("rate", rate).Press("go").Wait(4.5); b.E.Record(); }
}
