// Tests of the Mathematics activities of the topic Euclid. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsEuclid()
    {
        yield return ("maths euclid: the board measures, and its marks follow the pins", () =>
        {
            var scene = new Scene(); var b = new EuclidBoard(scene, -7, 7, -6, 6); var c = b.Circle(EuclidBoard.Ink, 0.5, -0.25, 5); var random = new Random(4);
            EuclidPin p = b.OnRim(c, "P", 10), q = b.OnRim(c, "Q", 100), r = b.OnRim(c, "R", 200), m = b.OnLine(p, q, "M", 50); m.Share = true; var angle = b.Angle(p, r, q, EuclidBoard.Red); var reflex = b.Angle(p, r, q, EuclidBoard.Red); reflex.Reflex = true; b.Equal(p, m); b.Parallel(p, r, 2); b.Band(EuclidBoard.Blue, p, q, r); b.Piece("C98B4F", p, q, r);
            for (int i = 0; i < 300; i++)
            {
                p.Turn = random.Next(0, 110); q.Turn = random.Next(125, 230); r.Turn = random.Next(245, 350); c.R = 3 + random.NextDouble() * 2; b.Update(); scene.Step(0.02);
                // the sine rule and the cosine rule measure the same angle in other ways
                double pq = EuclidBoard.Length(p.At, q.At), pr = EuclidBoard.Length(p.At, r.At), qr = EuclidBoard.Length(q.At, r.At); Close(Math.Cos(angle.Size * Math.PI / 180), (pr * pr + qr * qr - pq * pq) / (2 * pr * qr), 1e-9, "cosine rule"); Close(pq / Math.Sin(angle.Size * Math.PI / 180), 2 * c.R, 1e-9, "sine rule"); Close(reflex.Size + angle.Size, 360, 1e-9, "reflex");
                var (x, y, z) = EuclidBoard.Through(p.At, q.At, r.At); Close(x, c.X, 1e-7, "x"); Close(y, c.Y, 1e-7, "y"); Close(z, c.R, 1e-7, "r"); Close(EuclidBoard.Length(p.At, m.At), pq / 2, 1e-9, "midpoint"); var f = EuclidBoard.Foot(r.At, p.At, q.At); Close((r.X - f.x) * (q.X - p.X) + (r.Y - f.y) * (q.Y - p.Y), 0, 1e-9, "foot"); Close((f.x - p.X) * (q.Y - p.Y), (f.y - p.Y) * (q.X - p.X), 1e-9, "the foot is on the line PQ");
            }
            foreach (var reason in new[] { EuclidReason.Alt("AB ∥ CD"), EuclidReason.Prop("DE ∥ BC"), "tan ⊥ radius", "radii" }) Is(EuclidReason.Accepted(reason), reason); Is(!EuclidReason.Accepted("alt ∠s") && !EuclidReason.Accepted("because"), "not a reason");
        });
        yield return ("maths euclid: every activity fits, and uses the accepted reasons", () =>
        {
            foreach (var make in Catalogue.All.Where(m => m().Topic == MathsTopic.Euclid && m() is MathsActivity)) for (int seed = 1; seed <= 12; seed++)
            {
                var e = make(); e.Start(seed); Fits(e, "at the start");
                foreach (var q in e.Questions)
                {
                    if (q.Gaps != null && q.Gaps.Heads.Last() == "Reason") foreach (var g in q.Gaps.All.Where((g, i) => q.Gaps.Rows.Any(row => Gaps.Columns(row).Last() == $"[{i}]"))) foreach (var o in g.Options) Is(EuclidReason.Accepted(o), $"{e.Id}: '{o}' isn't an accepted reason");
                    q.Show?.Invoke(); for (int i = 0; i < 80; i++) e.Step(0.05); Whole(e, "after Show"); Apart(e, "after Show for " + q.Concept); Fits(e, "after Show for " + q.Concept); Bench.Answer(q); q.Prove?.Invoke(); for (int i = 0; i < 80; i++) e.Step(0.05); Whole(e, "after Prove"); Apart(e, "after Prove for " + q.Concept); Fits(e, "after Prove for " + q.Concept);
                }
                Is(e.Total >= 8 && e.Total <= 16 && e.Questions.Count >= 4 && e.Questions.Count <= 8, $"{e.Id}: {e.Questions.Count} questions for {e.Total} marks");
            }
        });
        yield return ("chord-and-centre: both directions hold for every chord, and the table shows it", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("chord-and-centre", seed); double r = Pins(b)["A"].radius;
                for (int row = 0; row < 3; row++)
                {
                    b.E.Record(); Is(b.E.Table.Rows.Count == row, "M must not start at the middle"); b.Set("m", 50).Wait(0.04); var at = Pins(b); double am = Far(at["A"], at["M"]), mb = Far(at["M"], at["B"]), om = Far(at["O"], at["M"]), oa = Far(at["O"], at["A"]);
                    Close(am, mb, 1e-9, "AM = MB"); Close(oa * oa, om * om + am * am, 1e-6, "Pythagoras says that the angle is 90°"); b.Record(); var cells = b.E.Table.Rows[row]; Close(cells[0].Number, am + mb, 1e-6, "chord"); Close(cells[2].Number, am, 1e-6, "AM"); Is(cells[1].Number == 90, "90°"); if (row < 2) b.Press("next").Wait(0.04);
                }
                // The centre of the broken plate: as far from P as from Q and R.
                b.Press("broken").Set("s", 50).Set("t", 50).Wait(0.04); var p = Pins(b); Close(Far(p["C"], p["P"]), Far(p["C"], p["Q"]), 1e-7, "CP = CQ"); Close(Far(p["C"], p["R"]), Far(p["C"], p["Q"]), 1e-7, "CR = CQ"); Close(Far(p["C"], p["O"]), 0, 1e-7, "C is the centre");
                // The last question: the circle through P, Q and T by its three points.
                var n = NumbersList(b.Q("Radius from a small piece").Ask); double half = n[0] / 2, h = n[1]; Close(EuclidBoard.Through((-half, 0), (half, 0), (0, h)).r, Expr.Read(b.Q("Radius from a small piece").Reply.Model).Value, 1e-9, "radius");
            }
        });
        yield return ("angle-at-centre: the angle at the centre is twice the other one, in every kind of picture", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("angle-at-centre", seed); var random = new Random(seed); var kinds = new HashSet<string>();
                for (int guard = 0; b.E.Table.Rows.Count < 5 && guard < 400; guard++) { foreach (var id in new[] { "a", "b", "p" }) b.Set(id, 10 * random.Next(36)); b.Wait(0.02); b.E.Record(); }
                Is(b.E.Table.Rows.Count == 5 && b.E.Table.Rows.Select(r => r[0].Text).Distinct().Count() == 3, "all three kinds"); foreach (var row in b.E.Table.Rows) Close(row[2].Number, 2 * row[1].Number, 1e-9, "twice");
                // The name of the picture is right: is O inside the angle at P? Work it out from the places of the pins.
                var at = Pins(b); (double x, double y) V(string k) => (at[k].x, at[k].y); double apb = EuclidBoard.Angle(V("A"), V("P"), V("B")), apo = EuclidBoard.Angle(V("A"), V("P"), (0, 0)), bpo = EuclidBoard.Angle(V("B"), V("P"), (0, 0)); string last = b.E.Table.Rows[4][0].Text;
                Close(b.E.Table.Rows[4][1].Number, apb, 1e-9, "angle at P"); Is(last.Contains("inside") == (Math.Abs(apo + bpo - apb) < 1e-6 && apb < 90) && last.Contains("short") == apb > 90, last + " " + apb + " " + apo + " " + bpo);
                // The questions, with pins at places that fit the given numbers.
                (double, double) Rim(double d) => (Math.Cos(d * Math.PI / 180), Math.Sin(d * Math.PI / 180));
                double wide = NumbersList(b.Q("P on the short arc").Ask)[0]; Close(EuclidBoard.Angle(Rim(0), Rim(wide * 0.3), Rim(wide)), Expr.Read(b.Q("P on the short arc").Reply.Model).Value, 1e-7, "short arc");
                var m = Notation.Split(b.Q("Find x with the theorem").Ask); double x = Expr.Read(b.Q("Find x with the theorem").Reply.Model).Value, small = Expr.Read(m[1].Split('=')[1].Replace("°", "")).At(_ => x), big = Expr.Read(m[3].Split('=')[1].Replace("°", "")).At(_ => x); Is(big < 180 && small > 0, "angles that exist"); Close(EuclidBoard.Angle(Rim(0), Rim(200 + big / 2), Rim(big)), small, 1e-6, "x");
                double u = NumbersList(b.Q("Equal chords").Ask)[0], cod = Expr.Read(b.Q("Equal chords").Reply.Model).Value; Close(2 * Math.Sin(u * Math.PI / 180), EuclidBoard.Length(Rim(50), Rim(50 + cod)), 1e-9, "the chord of the angle at P is as long as the chord of the angle at O");
                var q = b.Q("A beam of 90°"); q.Show(); b.Wait(0.04); q.CheckDrawing(); Is(!q.Closed, "not right at the start"); q.Solve(); b.Wait(0.04); at = Pins(b); Close(at["A"].x, -at["B"].x, 1e-9, "a diameter"); Close(EuclidBoard.Angle(V("A"), V("P"), V("B")), 90, 1e-7, "90°"); q.CheckDrawing(); Is(q.Closed && q.Got > 0, "right");
            }
        });
        yield return ("cyclic-quad-hinges: the corners lie on one circle exactly when opposite angles add up to 180°", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("cyclic-quad-hinges", seed); var t = (LabSlider)b.E.Controls[0]; double[] rods = null;
                for (int frame = 0; frame < (seed <= 30 ? 3 : 0); frame++)   // moving the scene is slow, so for a few seeds
                {
                    int fits = 0; rods = null;
                    for (double v = t.Min; v <= t.Max; v++)
                    {
                        b.Set("t", v).Wait(0.02); var at = Pins(b); (double x, double y) V(string k) => (at[k].x, at[k].y); double S(string p, string q) => EuclidBoard.Length(V(p), V(q)); var now = new[] { S("A", "B"), S("B", "C"), S("C", "D"), S("D", "A") }; rods = rods ?? now; for (int i = 0; i < 4; i++) Close(now[i], rods[i], 1e-7, "the rods keep their lengths");
                        double sum = EuclidBoard.Angle(V("D"), V("A"), V("B")) + EuclidBoard.Angle(V("B"), V("C"), V("D")); bool ptolemy = Math.Abs(S("A", "C") * S("B", "D") - now[0] * now[2] - now[1] * now[3]) < 1e-7;       // Ptolemy: equal only for a cyclic quadrilateral
                        Is(ptolemy == Math.Abs(sum - 180) < 1e-6, $"seed {seed}: {sum}"); int rows = b.E.Table.Rows.Count; if (ptolemy) { fits++; b.Record(); var r = b.E.Table.Rows[rows]; Close(r[1].Number + r[3].Number, 180, 1e-6, "A + C"); Close(r[2].Number + r[4].Number, 180, 1e-6, "B + D"); } else { b.E.Record(); Is(b.E.Table.Rows.Count == rows, "only a frame that fits is recorded"); }
                    }
                    Is(fits == 1, "one place fits"); if (frame < 2) b.Press("next").Wait(0.02);
                }
                (double x, double y) Rim(double d) => (Math.Cos(d * Math.PI / 180), Math.Sin(d * Math.PI / 180));
                var n = Notation.Split(b.Q("Exterior angle of a cyclic quadrilateral").Ask); double y = Expr.Read(b.Q("Exterior angle of a cyclic quadrilateral").Reply.Model).Value, outside = Expr.Read(n[1].Split('=')[1].Replace("°", "")).At(_ => y), d4 = Expr.Read(n[3].Split('=')[1].Replace("°", "")).At(_ => y);
                var (A, B, C, D) = (Rim(0), Rim(70), Rim(2 * d4), Rim(2 * d4 + (360 - 2 * d4) / 2)); Is(d4 > 35 && d4 < 175, "an angle that exists"); Close(180 - EuclidBoard.Angle(A, B, C), d4, 1e-6, "exterior angle at B"); Close(outside, d4, 1e-9, "y"); Close(EuclidBoard.Angle(A, D, C), d4, 1e-6, "D");
                double p = NumbersList(b.Q("Cyclic quadrilateral with a diameter").Ask)[0]; Close(EuclidBoard.Angle(Rim(180), Rim(2 * p + 0.4 * (180 - 2 * p)), Rim(2 * p)), Expr.Read(b.Q("Cyclic quadrilateral with a diameter").Reply.Model).Value, 1e-6, "ADC");
            }
        });
        yield return ("tangent-chord-swing: the angle at P never changes, and it is the angle of the tangent in the end", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("tangent-chord-swing", seed); var random = new Random(seed); (double x, double y) V(string k) { var p = Pins(b)[k]; return (p.x, p.y); }
                for (int row = 0; row < 3; row++)
                {
                    double cc; do cc = 116 + 2 * random.Next(38); while (b.E.Table.Rows.Any(r => r[0].Number == (270 - cc) / 2)); b.Set("c", cc).Set("s", 4 * random.Next(1, 25)).Wait(0.04); double atB = EuclidBoard.Angle(V("A"), V("B"), V("C")); Close(EuclidBoard.Angle(V("A"), V("P"), V("C")), atB, 1e-9, "angle at P"); b.E.Record(); Is(b.E.Table.Rows.Count == row, "a line that cuts is no tangent");
                    b.Set("s", 0).Wait(0.04).Record(); var r2 = b.E.Table.Rows[row];
                    // The tangent at the lowest point is horizontal, so the angle with it follows from the gradient of AC.
                    var (a, c) = (V("A"), V("C")); Close(r2[1].Number, Math.Atan2(c.y - a.y, Math.Abs(c.x - a.x)) * 180 / Math.PI, 1e-6, "tangent and chord"); Close(r2[0].Number, atB, 1e-9, "B"); Close(r2[2].Number, 90, 1e-9, "radius");
                }
                var n = NumbersList(b.Q("Two tangents from one point").Ask); double t = Expr.Read(b.Q("Two tangents from one point").Reply.Model).Value; Close(n[0] * n[0] + t * t, n[1] * n[1], 1e-9, "Pythagoras");
                double s = NumbersList(b.Q("Angles with two tangents").Ask)[0] * Math.PI / 180, turn = Math.PI / 2 - s / 2; (double, double) Rim(double u) => (Math.Cos(u), Math.Sin(u)); Close(EuclidBoard.Angle(Rim(turn), (1 / Math.Sin(s / 2), 0), Rim(-turn)) * Math.PI / 180, s, 1e-9, "S"); Close(EuclidBoard.Angle(Rim(turn), Rim(3), Rim(-turn)), Expr.Read(b.Q("Angles with two tangents").Reply.Model).Value, 1e-6, "ACB");
                var q = b.Q("Converse of the tan chord theorem"); q.CheckDrawing(); Is(!q.Closed, "Show comes first"); q.Show(); b.Wait(0.04); q.Solve(); b.Wait(0.04); var o = EuclidBoard.Through(V("A"), V("B"), V("C")); Close((V("T").x - V("A").x) * (o.x - V("A").x) + (V("T").y - V("A").y) * (o.y - V("A").y), 0, 1e-9, "at right angles to the radius");
            }
        });
        yield return ("parallel-line-ratio: the ball stays only on a beam that divides both sides in the same ratio", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("parallel-line-ratio", seed); var e = (LabSlider)b.E.Controls[0]; (double x, double y) V(string k) { var p = Pins(b)[k]; return (p.x, p.y); }
                for (int roof = 0; roof < 3; roof++)
                {
                    if (seed <= 12) { b.Press("ball").Until(() => b.E.Message.Contains("rolled off"), 30); Is(b.E.Message.Contains("E is too low") == V("E").y < V("D").y, b.E.Message); b.E.Record(); Is(b.E.Table.Rows.Count == roof, "a sloping beam is not recorded"); }
                    int level = 0; double likely = (e.Max + 0.4) * EuclidBoard.Length(V("A"), V("D")) / EuclidBoard.Length(V("A"), V("B")); for (double v = e.Min; v <= e.Max + 1e-9; v += 0.1) { if (seed > 12 && Math.Abs(v - likely) > 0.25) continue; b.Set("e", v); b.E.Step(0); if (Math.Abs(V("E").y - V("D").y) < 1e-7) { level++; b.Press("ball").Wait(0.2).Record(); var r = b.E.Table.Rows[roof]; Close(r[0].Number / r[1].Number, r[2].Number / r[3].Number, 1e-9, "the ratios"); Close(EuclidBoard.Length(V("A"), V("D")) / EuclidBoard.Length(V("D"), V("B")), r[4].Number, 1e-9, "the drawing"); Close(EuclidBoard.Length(V("A"), V("E")) / EuclidBoard.Length(V("E"), V("C")), r[5].Number, 1e-9, "the drawing"); break; } }
                    Is(level == 1, "one place is level"); if (roof < 2) b.Press("next").Wait(0.02);
                }
                // The questions on a triangle with coordinates.
                (double x, double y) A = (1, 5), B = (-3, 0), C = (6, 0); (double x, double y) Cut((double x, double y) p, (double x, double y) q, double t) => (p.x + (q.x - p.x) * t, p.y + (q.y - p.y) * t); double Area((double x, double y) p, (double x, double y) q, (double x, double y) r) => Math.Abs((q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y)) / 2;
                double Right(string k) => Expr.Read(b.Q(k).Reply.Model).Value; var n = NumbersList(b.Q("Length from a ratio").Ask); double t = n[0] / (n[0] + n[1]); Close(Cut(A, C, n[2] / (n[2] + Right("Length from a ratio"))).y, Cut(A, B, t).y, 1e-9, "EC");
                n = NumbersList(b.Q("Converse: is the line parallel?").Ask); bool same = Math.Abs(Cut(A, B, n[0] / (n[0] + n[1])).y - Cut(A, C, n[2] / (n[2] + n[3])).y) < 1e-9; var q = b.Q("Converse: is the line parallel?"); Is(q.Options[q.Right].StartsWith(same ? "Yes: " : "No: `"), q.Options[q.Right]);
                n = NumbersList(b.Q("Ratio of areas").Ask); t = n[0] / (n[0] + n[1]); Close(Area(A, Cut(A, B, t), Cut(A, C, t)) / Area(A, B, C), Right("Ratio of areas"), 1e-9, "areas");
                var m = Notation.Split(b.Q("Midpoint theorem").Ask); double x = Right("Midpoint theorem"), de = Expr.Read(m[1].Split('=')[1]).At(_ => x), bc = Expr.Read(m[3].Split('=')[1]).At(_ => x); Is(de > 0, "a length"); Close(bc, 2 * de, 1e-9, "midpoint theorem");
            }
        });
    }

    // ---- helpers
    /// <summary>Where the named points of the first plane are. radius is their distance from (0 ; 0).</summary>
    static Dictionary<string, (double x, double y, double radius)> Pins(Bench b)
    {
        var plane = b.E.Scene.Planes[0]; var all = new Dictionary<string, (double, double, double)>(); var things = (List<Drawn>)typeof(Plane).GetField("things", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(plane);
        foreach (var s in things.OfType<Spot>()) if (s.Name != null && s.Name.Text != "" && (s.Visible || !all.ContainsKey(s.Name.Text))) all[s.Name.Text] = (s.X, s.Y, Math.Sqrt(s.X * s.X + s.Y * s.Y)); return all;
    }
    /// <summary>The names that cover each other, for the message of a test.</summary>
    static void Apart(Experiment e, string when)
    {
        foreach (var (w, h) in new[] { (390.0, 328.0), (680.0, 584.0) })
        {
            e.Scene.View(w, h); e.Step(0.02); double px = e.Scene.Pixel; var s = e.Scene.Signs.Where(x => x.Visible && x.Text != "" && x.Pixels > 0).ToArray();
            for (int i = 0; i < s.Length; i++) for (int j = 0; j < i; j++) { double u = (s[i].Wide + s[j].Wide) / 2 / px - Math.Abs(s[i].At.X - s[j].At.X) / px, v = (s[i].Pixels + s[j].Pixels) * 0.45 - Math.Abs(s[i].At.Y - s[j].At.Y) / px; Is(u < 3 || v < 3, $"{e.Id} seed {e.Seed} {when}, {w} wide: '{s[i].Text}' covers '{s[j].Text}' by {u:0} by {v:0}"); }
        }
    }
    static double Far((double x, double y, double) p, (double x, double y, double) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));

    /// <summary>The readings and the formula fit on one line of a phone, so that they cover nothing.</summary>
    static void Fits(Experiment e, string when)
    {
        double W(string t, double size) => (Notation.Has(t) ? Notation.Line(t, true).Width : Widths.Of(t, true)) * size; double sum = e.Readings.Sum(r => Math.Max(W(r.Name, 12.5), W(r.Value(), 16.5)) + 26); Is(sum < 372, $"{e.Id} {when}: the readings are {sum:0} wide on a phone: {string.Join(" | ", e.Readings.Select(r => r.Name + " " + r.Value()))}");
        if (e.Formula != null) Is(W(e.Formula(), 19) < 345, $"{e.Id} {when}: the formula is {W(e.Formula(), 19):0} wide on a phone: {e.Formula()}");
        var hidden = e.Scene.Signs.Where(s => s.Visible && s.Text != "" && s.Pixels > 0 && (Math.Abs(s.At.X - e.Scene.Target.X) > e.Scene.SeenWide || e.Scene.Pitch < 5 && Math.Abs(s.At.Y - e.Scene.Target.Y) > e.Scene.SeenHigh)).Select(s => s.Text).ToArray(); Is(hidden.Length == 0, $"{e.Id} {when}: outside the screen: {string.Join(", ", hidden)}");
    }
}
