using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Closes every question before this one, so that its forces and numbers show.</summary>
    static Bench NewtonAnswer(Bench b, params string[] concepts) { foreach (var c in concepts) Bench.Answer(b.Q(c)); return b; }
    static Prop NewtonProp(Bench b, string model, int which = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(which);
    /// <summary>The number on a label in the scene, such as T = 17,12 N. The label must be visible.</summary>
    static double NewtonLabel(Bench b, string name)
    {
        var s = b.E.Scene.Signs.FirstOrDefault(x => x.Visible && x.Text.StartsWith(name + " = ")) ?? throw new Exception($"{b.E.Id}: there is no label {name}. There is {string.Join("; ", b.E.Scene.Signs.Where(x => x.Visible).Select(x => x.Text))}");
        Is(Question.Read(s.Text.Substring(name.Length + 3).Split(' ')[0].Replace("N", ""), out double v), s.Text); return v;
    }
    /// <summary>Plays from the start and measures the acceleration of a body in m·s⁻² from where it is.</summary>
    static double NewtonAccelerationSeen(Bench b, Prop p, double unitsPerMetre)
    {
        var slider = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time"); double end = slider.Max;
        V3 At(double part) { slider.Set(end * part); b.E.Step(0.02); return p.At; }
        double t = slider.Step * 100; V3 start = At(0), half = At(0.5), last = At(1);
        return ((last - half) - (half - start)).Length / unitsPerMetre / (end * end / 4) * (t > 0 ? 1 : 0);
    }

    public static IEnumerable<(string, Action)> ExamNewton()
    {
        yield return ("exam-newton-table-pulley: the motion, the arrows and the answers agree", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-table-pulley", seed); Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text == "f" || s.Text == "T")), "no force is shown before the diagram is closed");
                b.Pick("look", "Crate A alone").Wait(1.5); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text == "table") && !b.E.Scene.Signs.Any(s => s.Visible && s.Text == "N"), "only the places of contact are marked");
                b.Pick("look", "Whole scene").Wait(1.5); double seen = NewtonAccelerationSeen(b, NewtonProp(b, "NewtonCrate"), 5), other = NewtonAccelerationSeen(b, NewtonProp(b, "NewtonBlock"), 5);
                b.AnswerAll(); double a = b.Q("Acceleration of joined bodies").Answer(); Close(seen, a, 0.03, "acceleration of A"); Close(other, a, 0.03, "acceleration of B"); Is(a > 0.8 && a < 2.4, "a sensible acceleration " + a);
                b.Pick("look", "Crate A alone").Wait(1.5); double w = NewtonLabel(b, "w"), ma = w / 9.8, f = NewtonLabel(b, "f"), t = NewtonLabel(b, "T"); b.Pick("draw", "Components").Wait(0.1);
                Close(NewtonLabel(b, "F cos θ") - f - t, ma * a, 0.03, "Newton's second law for A"); Close(NewtonLabel(b, "N") + NewtonLabel(b, "F sin θ"), w, 0.02, "vertical forces on A"); Is(NewtonLabel(b, "N") > 10, "the crate stays on the table");
                b.Pick("look", "Block B alone").Wait(1.5); double wb = NewtonLabel(b, "w"); Close(NewtonLabel(b, "T") - wb, wb / 9.8 * a, 0.02, "Newton's second law for B"); Close(NewtonLabel(b, "T"), t, 0.001, "one tension");
            }
        });
        yield return ("exam-newton-slip-graph: friction holds the crate up to the limit, and then the crate slips", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-slip-graph", seed); var box = NewtonProp(b, "NewtonCrateBig"); var hanger = NewtonProp(b, "NewtonHanger");
                double Slides(double m) { b.Set("hanging", m).Wait(0.1); return NewtonAccelerationSeen(b, box, 5); }
                double least = 0.5; while (Slides(least) < 0.01) least = Math.Round(least + 0.1, 1);
                Is(b.E.Readings.All(r => r.Value() == "?"), "the readings wait for the answers"); b.AnswerAll();
                double mu = b.Q("Coefficient of static friction").Answer(); b.Set("hanging", least - 0.1).Pick("look", "Crate alone").Wait(1.5);
                Close(NewtonLabel(b, "T"), NewtonLabel(b, "f"), 1e-9, "at rest"); Close(NewtonLabel(b, "f") / NewtonLabel(b, "N"), mu, 0.001, "the coefficient from the arrows");
                double large = double.Parse(b.Q("Acceleration from the graph").Ask.Split("is ")[1].Split(' ')[0]), y = b.Q("Acceleration from the graph").Answer();
                b.Pick("look", "Whole scene").Wait(1.5); Close(Slides(large), y, 0.03, "Y from the motion"); Close(NewtonAccelerationSeen(b, hanger, 5), y, 0.03, "the hanger");
                Is(b.E.Graph().Series.Any(s => s.Points.Any(p => Math.Abs(p.x - large) < 0.2 && Math.Abs(p.y - y) < 0.25)), "Y lies on the graph");
                b.Pick("look", "Crate alone").Wait(1.5); double m = NewtonLabel(b, "w") / 9.8; Close(NewtonLabel(b, "T") - NewtonLabel(b, "f"), m * y, 0.05, "Newton's second law"); Is(NewtonLabel(b, "f") < mu * m * 9.8 - 1, "kinetic friction is smaller");
            }
        });
        yield return ("exam-newton-sloping-string: the string's slope, the friction and the break", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-sloping-string", seed); Prop low = NewtonProp(b, "NewtonCrate"), tall = NewtonProp(b, "NewtonCrateTall");
                double a = NewtonAccelerationSeen(b, low, 5); Close(a, NewtonAccelerationSeen(b, tall, 5), 1e-6, "both crates accelerate together"); b.AnswerAll();
                double angle = b.Q("Angle of the string").Answer(), fb = b.Q("Friction from the second law").Answer();
                Is(((ExamProblem)b.E).Problem[1].Contains(Quest.Text.Num(a) + " m·s⁻²"), "the acceleration given is the one seen: " + a);
                // the string's own slope, from where its two ends are
                var from = low.Anchor("Right"); var left = tall.Anchor("Left") + tall["Left"].Move; Close(Math.Atan2(left.Y - from.Y, left.X - from.X) * 180 / Math.PI, angle, 0.3, "slope of the string");
                b.Pick("look", "Crate A alone").Pick("draw", "Components").Wait(1.5); double ma = NewtonLabel(b, "w") / 9.8, tx = NewtonLabel(b, "T cos θ"), ty = NewtonLabel(b, "T sin θ"), n = NewtonLabel(b, "N"), f = NewtonLabel(b, "f");
                Close(tx - f, ma * a, 0.02, "second law for A"); Close(n + ty, ma * 9.8, 0.02, "vertical forces on A"); Is(((ExamProblem)b.E).Problem[2].Contains(Quest.Text.Num(f / n)), "the coefficient of friction");
                b.Pick("look", "Crate B alone").Wait(1.5); double mb = NewtonLabel(b, "w") / 9.8; Close(NewtonLabel(b, "f"), fb, 0.01, "friction on B"); Close(NewtonLabel(b, "F") - tx - fb, mb * a, 0.02, "second law for B"); Close(NewtonLabel(b, "N"), mb * 9.8 + ty, 0.02, "the string pulls B down");
                b.Q("Friction when the string breaks").Prove(); b.Wait(1.5); Is(NewtonLabel(b, "f") > f + 0.3, "friction on A is larger after the break"); Close(NewtonLabel(b, "N"), ma * 9.8, 0.01, "N equals the weight after the break");
                b.Q("Friction when the string breaks").Show(); b.Wait(6); Is(tall.At.X - low.At.X > 5.2, "crate A stays behind");
            }
        });
        yield return ("exam-newton-ramp-pair: the forces along the ramp, and friction on a flatter ramp", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-ramp-pair", seed); double seen = NewtonAccelerationSeen(b, NewtonProp(b, "NewtonCrate"), 5); double tilt = NewtonProp(b, "NewtonRamp").Turn.Z * Math.PI / 180;
                Is(((ExamProblem)b.E).Problem[1].Contains($"at {Quest.Text.Num(seen)} m"), "the acceleration given is the one seen: " + seen); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text == "F"), "F has no number yet");
                b.AnswerAll(); double t = b.Q("Tension on a slope").Answer(), force = b.Q("Force on the front crate").Answer();
                b.Pick("look", "Crate A alone").Pick("draw", "Components").Wait(1.5); double wa = NewtonLabel(b, "w∥") / Math.Sin(tilt), fa = NewtonLabel(b, "f"), na = NewtonLabel(b, "N"); Close(NewtonLabel(b, "T"), t, 0.01, "tension"); Close(t - fa - wa * Math.Sin(tilt), wa / 9.8 * seen, 0.05, "second law for A"); Close(na, NewtonLabel(b, "w⊥"), 0.001, "perpendicular forces balance");
                b.Pick("look", "Crate B alone").Wait(1.5); double wb = NewtonLabel(b, "w∥") / Math.Sin(tilt), fb = NewtonLabel(b, "f"); Close(force - t - fb - wb * Math.Sin(tilt), wb / 9.8 * seen, 0.08, "second law for B"); Close(fa / na, fb / NewtonLabel(b, "N"), 0.002, "one coefficient");
                // the whole system, which the marking guideline does not accept as a method but which must agree
                Close(force, (wa + wb) / 9.8 * seen + fa + fb + (wa + wb) * Math.Sin(tilt), 0.1, "both crates together");
                b.Pick("look", "Crate A alone").Set("tilt", 10).Wait(2); Is(NewtonLabel(b, "f") > fa + 0.2 && NewtonLabel(b, "N") > na + 1, "friction grows on a flatter ramp"); Close(NewtonLabel(b, "f") / NewtonLabel(b, "N"), fa / na, 0.002, "the coefficient stays the same");
            }
        });
        yield return ("exam-newton-steady-slope: constant velocity at two angles, and what other angles do", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-steady-slope", seed); var box = NewtonProp(b, "NewtonCrateBig"); var ramp = NewtonProp(b, "NewtonRamp"); Close(NewtonAccelerationSeen(b, box, 5), 0, 1e-6, "constant velocity with the rope"); double steep = ramp.Turn.Z * Math.PI / 180;
                b.AnswerAll(); double force = b.Q("Force at constant velocity on a slope").Answer(), mu = b.Q("Coefficient of kinetic friction").Answer(), flat = b.Q("Angle for constant velocity").Answer();
                b.Pick("stage", "Steep, with the rope").Pick("look", "Crate alone").Pick("draw", "Components").Wait(2); double w = NewtonLabel(b, "w∥") / Math.Sin(steep); Close(NewtonLabel(b, "F") + NewtonLabel(b, "f"), NewtonLabel(b, "w∥"), 0.011, "zero net force with the rope"); Close(NewtonLabel(b, "f") / NewtonLabel(b, "N"), mu, 0.002, "the coefficient"); Close(NewtonLabel(b, "F"), force, 0.011, "force F");
                b.Pick("look", "Whole scene").Pick("stage", "Flatter, without the rope").Wait(2); Close(NewtonAccelerationSeen(b, box, 5), 0, 1e-6, "constant velocity without the rope"); Close(ramp.Turn.Z, flat, 0.06, "the ramp is at θ"); Close(Math.Tan(flat * Math.PI / 180), mu, 0.001, "tan θ");
                foreach (double by in new[] { 8.0, -5.0 })
                {
                    b.Set("tilt", flat + by).Wait(2); double t = (flat + by) * Math.PI / 180, a = 9.8 * (Math.Sin(t) - mu * Math.Cos(t)), along = 0; double X(double at) { b.Set("time", at).Wait(0.02); return -box.At.X / Math.Cos(t) / 5; }
                    var time = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time"); double step = time.Step * 25, x0 = X(0), x1 = X(step); along = (X(2 * step) - 2 * x1 + x0) / step / step; Close(along, a, 0.02, "acceleration at another angle, down the ramp"); Is(Math.Sign(a) == Math.Sign(by), "a steeper ramp makes it faster");
                }
            }
        });
        yield return ("exam-newton-angled-pull: the limit of static friction for pulls and pushes", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-angled-pull", seed); var box = NewtonProp(b, "NewtonCrateBig"); b.AnswerAll(); double theta = b.Q("Angle from the horizontal component").Answer(), mu = b.Q("Coefficient of static friction").Answer(), r = Math.PI / 180;
                b.Pick("way", "Pulls").Set("tilt", Math.Round(theta)).Pick("look", "Crate alone").Pick("draw", "Components").Wait(2);
                double w = NewtonLabel(b, "w"), n = NewtonLabel(b, "N"), f = NewtonLabel(b, "f"), level = NewtonLabel(b, "F cos θ"), up = NewtonLabel(b, "F sin θ"); Close(level, f, 0.011, "horizontal forces balance"); Close(n + up, w, 0.02, "vertical forces balance"); Close(Math.Atan2(up, level) / r, theta, 0.02, "θ"); Close(f / n, mu, 0.001, "on the point of moving");
                double force = Math.Sqrt(level * level + up * up); b.Pick("look", "Whole scene").Wait(2); Close(NewtonAccelerationSeen(b, box, 5), 0, 1e-9, "the crate stays at rest");
                for (int degrees = 0; degrees <= 45; degrees += 3)
                {
                    if (degrees == Math.Round(theta)) continue;
                    bool slips = force * Math.Cos(degrees * r) > mu * (w - force * Math.Sin(degrees * r)); b.Set("tilt", degrees).Wait(1); Is(NewtonAccelerationSeen(b, box, 5) > 0.01 == slips || Math.Abs(force * Math.Cos(degrees * r) - mu * (w - force * Math.Sin(degrees * r))) < 0.1, "slips only past the limit, at " + degrees); Is(!slips || degrees > theta, "a lower rope never moves the crate");
                }
                b.Pick("way", "Pushes").Set("tilt", Math.Round(theta)).Wait(1); Close(NewtonAccelerationSeen(b, box, 5), 0, 1e-9, "a push does not move it"); b.Pick("look", "Crate alone").Wait(2); Close(NewtonLabel(b, "N"), w + up, 0.02, "the push presses the crate down"); Close(NewtonLabel(b, "f"), level, 0.02, "friction balances the push");
            }
        });
        yield return ("exam-newton-gravitation: weights, heights and other planets", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-gravitation", seed); var text = ((ExamProblem)b.E).Problem; b.AnswerAll();
                double[] Numbers(string line) => System.Text.RegularExpressions.Regex.Matches(line.Replace("\u00a0", "").Replace("10²⁴", "").Replace("10⁶", ""), @"\d+(,\d+)?").Select(m => double.Parse(m.Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                double m = Numbers(text[0])[0], big = Numbers(text[0])[1] * 1e24, r = Numbers(text[0])[2] * 1e6, h = Numbers(text[1])[0] * 1000, ry = Numbers(text[2])[0] * 1e6, wy = Numbers(text[2])[1];
                double w = 6.67e-11 * big * m / r / r; Close(b.Q("Weight on a planet's surface").Answer(), w, w * 1e-6, "weight"); Is(w / m > 3.5 && w / m < 11, "a sensible planet"); Close(b.Q("Gravitational force at a height").Answer(), 6.67e-11 * big * m / (r + h) / (r + h), 0.01, "force at the height");
                double my = b.Q("Mass of a planet from a weight").Answer() * 1e24; Close(6.67e-11 * my * m / ry / ry, wy, 0.01, "weight on planet Y");
                double Seen() => double.Parse(b.E.Scene.Signs.First(s => s.Visible && s.Text.StartsWith("F on the probe = ")).Text.Substring(17).Replace(" N", "").Replace("\u00a0", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                b.Q("Weight on a planet's surface").Prove(); b.Wait(2); Close(Seen(), w, 0.51, "the number in the scene"); var probe = NewtonProp(b, "NewtonSatellite"); double start = probe.At.X;
                b.Q("Force and distance: the inverse square").Prove(); b.Wait(3); Close(Seen(), w / 4, 0.51, "a quarter at a height R"); Close(probe.At.X - start, NewtonProp(b, "NewtonPlanet").Scale, 0.02, "the probe is one radius higher");
                b.Q("Weight on a planet with other mass and radius").Prove(); b.Wait(2); Close(Seen(), w / 2, 0.51, "half the weight on planet Z");
            }
        });
        yield return ("exam-newton-ceiling-pulley: the fall, the masses and the flight of block A", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-ceiling-pulley", seed); var a = NewtonProp(b, "NewtonBlock"); var heavy = NewtonProp(b, "NewtonCrate"); double drop = heavy.At.Y / 3; b.AnswerAll();
                double g = 9.8, acc = b.Q("Acceleration from an equation of motion").Answer(), m = b.Q("Mass of a block on a pulley").Answer(), high = b.Q("Maximum height after the string is loose").Answer();
                b.Pick("look", "Whole scene").Set("time", 0).Wait(2); var time = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time"); double lands = 0, most = 0, topA = 0;
                for (int i = 0; i <= 200; i++) { b.Set("time", time.Step * i).Wait(0.02); if (heavy.At.Y > 1e-6) lands = time.Step * i; if (a.At.Y > most) { most = a.At.Y; topA = time.Step * i; } Is(a.At.Y + 1.29 < 9, "A stays below the pulley"); }
                Close(most / 3, high, 0.001, "the highest point"); Close(lands, Math.Sqrt(2 * drop / acc), time.Step * 1.1, "time of the fall"); Is(topA > lands, "A rises after B lands");
                // both blocks together give the same acceleration, and energy gives the same height
                b.Set("time", time.Step * 60).Pick("look", "Block B alone").Wait(2); double mb = NewtonLabel(b, "w") / g, t = NewtonLabel(b, "T"); Close((mb - m) * g / (mb + m), acc, 0.01, "acceleration of the two blocks"); Close((mb - m) * g * drop / (mb + m) / g, high - drop, 0.005, "energy");
                b.Pick("look", "Block A alone").Wait(2); Close(NewtonLabel(b, "T"), t, 0.001, "one tension"); Close(t - NewtonLabel(b, "w"), m * acc, 0.02, "second law for A");
                b.Pick("look", "Whole scene").Set("time", time.Max * 0.98).Pick("look", "Block A alone").Wait(1); Is(!b.E.Scene.Signs.Any(s => s.Visible && s.Text.StartsWith("T")), "a loose string does not pull");
            }
        });
    }
}
