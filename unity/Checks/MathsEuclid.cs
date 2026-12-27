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
        yield return ("kite-sticks: the diagonals decide the shape, and the sides and the angles say the same", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("kite-sticks", seed); var random = new Random(seed); (double x, double y) V(string k) { var z = Pins(b)[k]; return (z.x, z.y); } double Max(string id) => ((LabSlider)b.E.Controls.First(c => c.Id == id)).Max;
                double h = Max("ao") - 12, p = 2 * h, cm = p / 7.6; bool Same(double u, double v) => Math.Abs(u - v) < 1e-7;
                // The name of the shape, from the sides and the angle at A in the scene. The activity uses only the sticks.
                string Seen()
                {
                    b.E.Step(0); var (A, B, C, D) = (V("A"), V("B"), V("C"), V("D")); double S((double x, double y) u, (double x, double y) v) => EuclidBoard.Length(u, v); double ab = S(A, B), bc = S(B, C), cd = S(C, D), da = S(D, A); bool right = Same(EuclidBoard.Angle(D, A, B), 90);
                    if (Same(ab, cd) && Same(bc, da)) return Same(ab, bc) ? right ? "square" : "rhombus" : right ? "rectangle" : "parallelogram"; return Same(ab, da) && Same(bc, cd) || Same(ab, bc) && Same(cd, da) ? "kite" : "other";
                }
                void Sticks(double ao, double bo, double od, double turn) { b.Set("ao", ao).Set("bo", bo).Set("od", od).Set("turn", turn); }
                Is(Seen() == "other", "no order fits at the start");
                for (int order = 0; order < 4; order++)
                {
                    string want = System.Text.RegularExpressions.Regex.Match(b.E.Message, @"Order \d: an? (\w+)").Groups[1].Value; Is(want != "", b.E.Message); int tries = 0;
                    foreach (var (ao, bo, od, turn) in new[] { (p / 2, h - 8, h - 8, 70.0), (p / 2, h - 4, h - 4, 90), (p / 2, p / 2, p / 2, 115), (p / 2 - 6, h - 4, h - 4, 90), (p / 2, h - 6, h + 2, 90), (p / 2, p / 2, p / 2, 90), (p / 2, h - 8, h - 8, 95) }.OrderBy(_ => random.Next()))
                    {
                        Sticks(ao, bo, od, turn); string seen = Seen(); int rows = b.E.Table.Rows.Count; if (rows > order) break; b.E.Record(); bool took = b.E.Table.Rows.Count > rows; Is(took == (seen == want), $"seed {seed}: wants {want}, sees {seen}, {b.E.Message}"); if (!took) { MathsText("hint", b.E.Message); continue; }
                        tries++; var r = b.E.Table.Rows[order]; Is(r[0].Text.ToLower() == want, r[0].Text); Close(r[1].Number, cm * EuclidBoard.Length(V("A"), V("O")), 1e-7, "AO"); Close(r[2].Number, cm * EuclidBoard.Length(V("O"), V("C")), 1e-7, "OC"); Close(r[3].Number, cm * EuclidBoard.Length(V("B"), V("O")), 1e-7, "BO"); Close(r[4].Number, cm * EuclidBoard.Length(V("O"), V("D")), 1e-7, "OD"); Close(r[5].Number, EuclidBoard.Angle(V("A"), V("O"), V("B")), 1e-7, "AOB");
                        bool bisect = r[1].Number == r[2].Number && r[3].Number == r[4].Number; Is(bisect == (want != "kite"), "bisect each other"); break;
                    }
                    Is(tries == 1, $"seed {seed}: no {want}");
                }
                Is(b.E.QuestionsOpen, "four orders open the questions"); b.E.Record(); Is(b.E.Table.Rows.Count == 4, "four rows");
                if (seed <= 25) for (int i = 0; i < 40; i++)
                {   // any sticks: the hints name the shape that the sides show
                    b.Set("ao", random.Next(3) == 0 ? p / 2 : h - 12 + 2 * random.Next(13)).Set("bo", h - 12 + 2 * random.Next(10)).Set("od", random.Next(2) == 0 ? ((LabSlider)b.E.Controls.First(c => c.Id == "bo")).Value : h - 12 + 2 * random.Next(10)).Set("turn", random.Next(2) == 0 ? 90 : 50 + 5 * random.Next(17)); b.E.Step(0);
                    foreach (var k in new[] { "A", "B", "C", "D" }) Is(Math.Abs(V(k).x) < 5.3 && V(k).y < 4.5 && V(k).y > -4.4, k + " is on the board");
                }
                // The square: only four equal sides and a right angle are right.
                var q = b.Q("Make a square with its diagonals"); Is(q.Check().Is == Judged.Wrong && q.Check().Code == "old-frame", "Show comes first"); q.Show(); b.Wait(0.04); Is(Seen() == "other", "not a square at the start");
                foreach (var (ao, bo, od, turn) in new[] { (p / 2, h - 4, h - 4, 90.0), (p / 2, p / 2, p / 2, 85), (p / 2, h - 8, h - 8, 60), (p / 2 - 2, p / 2, p / 2, 90), (p / 2, p / 2, p / 2 - 2, 90), (p / 2, p / 2, p / 2, 90) }) { Sticks(ao, bo, od, turn); Is(q.Check().Is == Judged.Right == (Seen() == "square"), Seen()); if (Seen() != "square") Is(q.Check().Code.EndsWith(Seen()) || q.Check().Code == "not-bisected", q.Check().Code); }
                Sticks(p / 2, h - 8, h - 8, 60); q.Solve(); Is(Seen() == "square", "Solve makes a square"); q.CheckDrawing(); Is(q.Closed && q.Got == q.Marks, "right");
                // The side of the rhombus, with coordinates, and in the picture.
                q = b.Q("Side of a rhombus from its diagonals"); var n = NumbersList(q.Ask); Close(EuclidBoard.Length((0, n[0] / 2), (n[1] / 2, 0)), Expr.Read(q.Reply.Model).Value, 1e-9, "AB"); q.Show(); b.Wait(0.04); Is(Seen() == "rhombus", "the picture is a rhombus"); Close(EuclidBoard.Length(V("A"), V("C")) / EuclidBoard.Length(V("B"), V("D")), n[0] / n[1], 1e-9, "the picture has the shape of the question");
                // The broken stick: the angle AOC in the picture decides.
                q = b.Q("When is AOC a straight line?"); q.Show(); b.Wait(0.04); n = NumbersList(q.Ask); Close(EuclidBoard.Angle(V("A"), V("O"), V("B")), n[0], 1e-6, "AOB"); Close(EuclidBoard.Angle(V("B"), V("O"), V("C")), n[1], 1e-6, "BOC"); Is(q.Options[q.Right].StartsWith("Yes") == Math.Abs(EuclidBoard.Angle(V("A"), V("O"), V("C")) - 180) < 1e-4, q.Options[q.Right]);
                // The last proof: every line is true in the picture.
                q = b.Q("Proof: another parallelogram inside"); q.Show(); b.Wait(0.04); foreach (var (u, v, w, z) in new[] { ("A", "B", "D", "C"), ("A", "D", "B", "C"), ("A", "E", "F", "C"), ("A", "F", "E", "C") }) { Close(V(v).x - V(u).x, V(z).x - V(w).x, 1e-9, u + v); Close(V(v).y - V(u).y, V(z).y - V(w).y, 1e-9, u + v); }
                Close(EuclidBoard.Angle(V("A"), V("E"), V("B")), 90, 1e-7, "E"); Close(EuclidBoard.Angle(V("C"), V("F"), V("D")), 90, 1e-7, "F"); Close(EuclidBoard.Length(V("B"), V("E")) + EuclidBoard.Length(V("E"), V("D")), EuclidBoard.Length(V("B"), V("D")), 1e-9, "E is on BD");
                q = b.Q("Proof: diagonals that bisect each other"); q.Show(); b.Wait(0.04); Is(Seen() == "parallelogram", "an ordinary parallelogram");
            }
            // These reasons were nowhere in the lab before. The learner chooses each of them here.
            var chosen = Catalogue.Open("kite-sticks", 1).Questions.Where(x => x.Gaps != null).SelectMany(x => x.Gaps.All.Select(g => g.Options[g.Right])).ToHashSet(); foreach (var r in new[] { EuclidReason.ConverseParmParallel, EuclidReason.ConverseParmSides, EuclidReason.ConverseParmAngles, EuclidReason.ConverseParmDiags, EuclidReason.ParmPair, EuclidReason.ParmArea, EuclidReason.RhombusSides, EuclidReason.SquareSides, EuclidReason.RectDiags, EuclidReason.AAS }) Is(chosen.Contains(r), r);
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
        yield return ("similar-shadows: one line goes over both tops exactly when the shadows end together, and the ratio stays the same", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("similar-shadows", seed); var random = new Random(seed); var sun = (LabSlider)b.E.Controls[0]; var pole = (LabSlider)b.E.Controls[1]; (double x, double y) V(string k) { var p = Pins(b).First(at => at.Key == k || at.Key.Contains($"hat({k})")).Value; return (p.x, p.y); } double height = Expr.Read(b.Q("Height from similar triangles").Reply.Model).Value;
                foreach (double s in new[] { 1.2, 1.4, 1.6, 1.8, 2, 2.2, 2.4, 2.6, 2.8, 3, 3.2 }.OrderBy(_ => random.Next()).Take(3))
                {
                    b.Set("sun", s); int fits = 0, rows = b.E.Table.Rows.Count;
                    for (double x = pole.Min; x <= pole.Max + 1e-9; x += 0.1)
                    {
                        if (seed > 8 && Math.Abs(x - s * (height / 2 - 1)) > 0.25) continue; b.Set("pole", x); b.E.Step(0); var (a, d, t) = (V("A"), V("D"), V("T")); bool line = Math.Abs((a.x - t.x) * (d.y - t.y) - (d.x - t.x) * (a.y - t.y)) < 1e-6; b.E.Record(); Is(b.E.Table.Rows.Count == rows + (line && fits == 0 ? 1 : fits), "only a pole that fits is recorded"); if (!line) continue;
                        fits++; var r = b.E.Table.Rows[rows]; Close(r[2].Number / r[1].Number, height / 2, 1e-9, "ratio"); Close(Math.Tan(r[0].Number * Math.PI / 180) * r[2].Number, height, 1e-9, "the height by trigonometry"); Close(a.y, height, 1e-9, "the tree in the scene"); Close(EuclidBoard.Angle(a, t, V("B")), r[0].Number, 1e-7, "angle at T");
                    }
                    Is(fits == 1, "one place fits");
                }
                // The converse: the angles by the cosine rule.
                var q = b.Q("Converse: sides in proportion"); var n = NumbersList(q.Ask); double Cos(double opposite, double u, double v) => (u * u + v * v - opposite * opposite) / (2 * u * v); double p2 = Cos(n[1], n[0], n[2]); var kl = new Dictionary<string, double> { ["K"] = Cos(n[4], n[3], n[5]), ["L"] = Cos(n[5], n[3], n[4]), ["M"] = Cos(n[3], n[4], n[5]) };
                double Size(double cos) => Math.Acos(cos) * 180 / Math.PI; var equal = kl.Where(k => Math.Abs(k.Value - p2) < 1e-9).ToArray(); Is(Math.Abs(p2) < 1 && equal.Length == 1, "one equal angle"); double right = Expr.Read(q.Reply.Model).Value; Close(right, Size(p2), 0.5, $"seed {seed}: P"); Close(n[6], Size(kl["K"]), 0.5, "K"); Close(n[7], Size(kl["L"]), 0.5, "L"); if (equal[0].Key == "M") Close(right, 180 - n[6] - n[7], 1e-9, "the angles add up");
                q.Show(); b.Wait(0.04); Close(EuclidBoard.Angle(V("Q"), V("P"), V("R")), Size(p2), 1e-6, "P in the picture"); Close(EuclidBoard.Angle(V("L"), V("K"), V("M")), Size(kl["K"]), 1e-6, "K in the picture"); Close(EuclidBoard.Angle(V("K"), V("L"), V("M")), Size(kl["L"]), 1e-6, "L in the picture");
                // The mirror: turn the ray over at the mirror. It must arrive at the eye.
                var m = b.Q("A mirror and similar triangles"); m.Show(); b.Wait(0.04); var (top, mirror, eye) = (V("A"), V("M"), V("P")); Close((mirror.x - top.x) / top.y, (eye.x - mirror.x) / eye.y, 1e-9, "the ray"); Close(top.y, Expr.Read(m.Reply.Model).Value, 1e-9, "the second tree"); var k2 = NumbersList(m.Ask); Close(k2[0], mirror.x, 1e-9, "BM"); Close(k2[1], eye.x - mirror.x, 1e-9, "MQ");
                // The cards for the proof: DEF is as large as AXY, and fits on it.
                var proof = b.Q("Proof: equiangular triangles are similar"); proof.Show(); b.Wait(0.04); var c = Pins(b); foreach (var (u, v, w, z) in new[] { ("A", "X", "D", "E"), ("A", "Y", "D", "F"), ("X", "Y", "E", "F") }) Close(Far(c[u], c[v]), Far(c[w], c[z]), 1e-9, "the small card"); Close(EuclidBoard.Angle(V("E"), V("D"), V("F")), EuclidBoard.Angle(V("B"), V("A"), V("C")), 1e-7, "equal angles");
                // The second proof: the sides are in proportion, and the picture shows no angles before the answer.
                var back = b.Q("Proof: triangles with sides in proportion are similar"); back.Show(); b.Wait(0.04); c = Pins(b); double all = Far(c["A"], c["B"]) / Far(c["D"], c["E"]); Is(all > 1.2, "a larger triangle"); Close(Far(c["A"], c["C"]) / Far(c["D"], c["F"]), all, 1e-9, "AC/DF"); Close(Far(c["B"], c["C"]) / Far(c["E"], c["F"]), all, 1e-9, "BC/EF"); Close(Far(c["X"], c["Y"]), Far(c["E"], c["F"]), 1e-9, "XY = EF");
                Close(EuclidBoard.Angle(V("A"), V("X"), V("Y")), EuclidBoard.Angle(V("A"), V("B"), V("C")), 1e-7, "XY is parallel to BC"); Is(!b.E.Formula().Contains("hat"), "no angles are given"); Is(b.E.Total == 16, $"{b.E.Total} marks"); proof.Show(); b.Wait(0.04);
            }
        });
        yield return ("pythagoras-similar: the pieces have the shape of the cloth for one cut only, and the areas agree", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("pythagoras-similar", seed); (double x, double y) V(string k) { var z = Pins(b)[k]; return (z.x, z.y); } int fits = 0; b.Wait(0.02);
                double S(string u, string v) => EuclidBoard.Length(V(u), V(v)); double[] Shape(string u, string v, string w) { var s = new[] { S(u, v), S(v, w), S(u, w) }.OrderBy(k => k).ToArray(); return new[] { s[1] / s[0], s[2] / s[0] }; }
                Close(S("B", "A") * S("B", "A") + S("C", "A") * S("C", "A"), S("B", "C") * S("B", "C"), 1e-9, "Pythagoras");
                for (int v = 10; v <= 90; v++)
                {
                    if (seed > 20 && v % 7 != seed % 7 && Math.Abs(Math.Pow(S("B", "A") / S("B", "C"), 2) * 100 - v) > 1.5) continue;
                    b.Set("d", v); b.E.Step(0); var whole = Shape("B", "C", "A"); bool same = new[] { Shape("B", "D", "A"), Shape("A", "D", "C") }.All(s => Math.Abs(s[0] - whole[0]) + Math.Abs(s[1] - whole[1]) < 1e-6); if (same) { fits++; Close(EuclidBoard.Angle(V("B"), V("D"), V("A")), 90, 1e-6, "90° at D"); }
                    if (seed > 8 && !same) continue; b.Set("one", 180).Set("two", 180); b.E.Step(0); Is(b.E.Message.Contains("Both pieces fit") == same, $"{v}: {b.E.Message}");
                    // The pieces in the scene: after turning over they lie flat, and their edge is parallel to a side only for this cut.
                    var piece = b.E.Scene.Shapes.Where(s => s.Visible && s.Triangles.Length == 6 && s.Points.Length == 18).ToArray(); Is(piece.Length == 2, "two pieces");
                    for (int i = 0; i < 2; i++) { var at = piece[i].Points; (double x, double y) K(int n) => ((at[n * 3] + at[n * 3 + 9]) / 2, (at[n * 3 + 1] + at[n * 3 + 10]) / 2); var (from, to) = i == 0 ? (V("C"), V("A")) : (V("B"), V("A")); double cross = (K(1).x - K(2).x) * (to.y - from.y) - (K(1).y - K(2).y) * (to.x - from.x); Is(Math.Abs(cross) < 1e-6 == same, "parallel " + cross); Close(at[5], at[8], 1e-9, "flat"); }
                }
                Is(fits == 1, "one cut");
                // The numbers of the questions, with coordinates: B(0 ; 0), C(p + q ; 0), A(p ; h).
                double Right(string k) => Expr.Read(b.Q(k).Reply.Model).Value; var n = NumbersList(b.Q("The height on the longest side").Ask.Replace("90°", "")); double h = Right("The height on the longest side"); Close(EuclidBoard.Angle((0, 0), (n[0], h), (n[0] + n[1], 0)), 90, 1e-7, "right angle at A"); Close(EuclidBoard.Length((n[0], h), (n[0] + n[1], 0)), Right("A side from similar triangles"), 1e-9, "AC");
                var r = NumbersList(b.Q("Ratio of the parts of the longest side").Ask.Replace("90°", "").Replace("/", " / ")); var f = EuclidBoard.Foot((0, 0), (r[0], 0), (0, r[1])); Close(EuclidBoard.Length(f, (r[0], 0)) / EuclidBoard.Length(f, (0, r[1])), Right("Ratio of the parts of the longest side"), 1e-9, "BD : DC");
                // The converse, with coordinates: the right angle comes from the picture, and the answer from the lengths alone.
                var q = b.Q("Converse of Pythagoras"); var t = NumbersList(q.Ask); (double x, double y) P = (0, 0), Q = (t[0], 0), T; T.x = (t[0] * t[0] + t[2] * t[2] - t[1] * t[1]) / (2 * t[0]); T.y = Math.Sqrt(Math.Max(0, t[2] * t[2] - T.x * T.x));
                var size = new Dictionary<string, double> { ["P"] = EuclidBoard.Angle(Q, P, T), ["Q"] = EuclidBoard.Angle(P, Q, T), ["R"] = EuclidBoard.Angle(P, T, Q) }; Is(size.Values.Count(z => Math.Abs(z - 90) < 1e-6) == 1, "one right angle"); var hats = System.Text.RegularExpressions.Regex.Matches(q.Ask, @"hat\(([PQR])\)").Select(z => z.Groups[1].Value).ToArray();
                Is(hats.Length == 2 && hats[0] != hats[1] && hats.All(k => size[k] < 89), "the two acute angles"); Close(size[hats[0]], t[3], 0.0501, "given"); Close(size[hats[1]], Right("Converse of Pythagoras"), 0.0501, "answer");
                q.Show(); b.Wait(0.02); foreach (var k in size.Keys) Close(EuclidBoard.Angle(V(k == "P" ? "Q" : "P"), V(k), V(k == "R" ? "Q" : "R")), size[k], 1e-6, k + " in the picture");
                // The squares and the rectangles: measure each area from its corners.
                b.Q("Prove Pythagoras with similar triangles").Prove(); foreach (int v in new[] { 20, 20 + seed % 60, 80 })
                {
                    b.Set("m", v).Wait(0.02); double Area(string colour, int which) { var s = b.E.Scene.Shapes.Where(z => z.Visible && z.Colour == colour).ElementAt(which); double sum = 0; for (int k = 0; k < s.Triangles.Length; k += 3) { V3 At(int n) => new V3(s.Points[3 * n], s.Points[3 * n + 1], 0); V3 one = At(s.Triangles[k]), two = At(s.Triangles[k + 1]), three = At(s.Triangles[k + 2]); double z = V3.Cross(two - one, three - one).Z; if (z > 0) sum += z / 2; } return sum; }
                    Close(Area("93C5FD", 0), S("A", "B") * S("A", "B"), 1e-6, "the square on AB"); Close(Area("93C5FD", 1), Area("93C5FD", 0), 1e-6, "the blue rectangle"); Close(Area("FCA5A5", 1), Area("FCA5A5", 0), 1e-6, "the red rectangle"); Close(Area("93C5FD", 1) + Area("FCA5A5", 1), S("B", "C") * S("B", "C"), 1e-6, "the square on BC"); Close(S("A", "D") * S("A", "D"), S("B", "D") * S("D", "C"), 1e-9, "AD² = BD · DC");
                }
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
            for (int i = 0; i < s.Length; i++) for (int j = 0; j < i; j++) { double u = (s[i].Wide + s[j].Wide) / 2 / px - Math.Abs(s[i].At.X - s[j].At.X) / px, v = (s[i].Pixels + s[j].Pixels) * 0.45 - Math.Abs(e.Scene.Pitch > 80 ? s[i].At.Z - s[j].At.Z : s[i].At.Y - s[j].At.Y) / px; Is(u < 3 || v < 3, $"{e.Id} seed {e.Seed} {when}, {w} wide: '{s[i].Text}' covers '{s[j].Text}' by {u:0} by {v:0}"); }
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
