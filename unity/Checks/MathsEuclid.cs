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
