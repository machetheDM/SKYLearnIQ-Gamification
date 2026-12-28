// Tests of the Mathematics exam problems of the topic Euclid. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamEuclid()
    {
        yield return ("maths euclid exam: every problem fits, and uses the accepted reasons", () =>
        {
            foreach (var make in Catalogue.All.Where(m => m().Topic == MathsTopic.Euclid && m() is MathsProblem)) for (int seed = 1; seed <= 12; seed++)
            {
                var e = make(); e.Start(seed); for (int i = 0; i < 5; i++) e.Step(0.02); Apart(e, "at the start"); Fits(e, "at the start"); Is(e.Total >= 14 && e.Total <= 20, $"{e.Id}: {e.Total} marks"); Is(2 * e.Questions.Where(q => q.Reply != null).Sum(q => q.Marks) >= e.Total, e.Id + ": half of the marks must be typed");
                foreach (var q in e.Questions)
                {
                    if (q.Gaps != null && q.Gaps.Heads.Last() == "Reason") foreach (var row in q.Gaps.Rows.Select(row => Gaps.Columns(row).Last())) if (row != "") for (int i = 0; i < q.Gaps.All.Length; i++) if (row == $"[{i}]") foreach (var o in q.Gaps.All[i].Options) Is(EuclidReason.Accepted(o), $"{e.Id}: '{o}' isn't an accepted reason");
                    q.Show(); for (int i = 0; i < 10; i++) e.Step(0.05); Whole(e, "after Show"); Apart(e, "after Show for " + q.Concept); Fits(e, "after Show for " + q.Concept); Bench.Answer(q); q.Prove?.Invoke(); for (int i = 0; i < 10; i++) e.Step(0.05); Whole(e, "after Prove"); Apart(e, "after Prove for " + q.Concept); Fits(e, "after Prove for " + q.Concept);
                }
            }
        });
        yield return ("maths euclid: learners pick every accepted reason of section 4.1 as a right answer somewhere", () =>
        {
            var picked = new HashSet<string>();
            void Add(Question q)
            {
                if (q.Gaps != null && q.Gaps.Heads.Last() == "Reason") for (int i = 0; i < q.Gaps.All.Length; i++) if (q.Gaps.Rows.Any(row => Gaps.Columns(row).Last() == $"[{i}]")) picked.Add(q.Gaps.All[i].Options[q.Gaps.All[i].Right]);
                if (q.Gaps == null && q.Steps == null && q.Reply == null && q.Options.Length > 1 && q.Options.All(EuclidReason.Accepted)) picked.Add(q.Options[q.Right]);
                // An answer that ends with its reason in brackets, when the other answers have other reasons or none
                if (q.Gaps == null && q.Steps == null && q.Reply == null && q.Options.Length > 1) foreach (var r in EuclidReason.Section41) if (q.Options[q.Right].EndsWith($"({r})") && q.Options.Where((o, i) => i != q.Right).All(o => !o.EndsWith($"({r})"))) picked.Add(r);
            }
            foreach (var make in Catalogue.All.Where(m => m().Topic == MathsTopic.Euclid)) for (int seed = 1; seed <= 6; seed++) { var e = make(); e.Start(seed); foreach (var q in e.Questions) { q.Show?.Invoke(); Add(q); } }
            // Still only in worked answers. Take a reason off this list when a learner can pick it (docs/maths-portions.md).
            var notYet = new string[0];
            var missing = EuclidReason.Section41.Where(r => !picked.Contains(r) && !notYet.Contains(r)).ToList();
            Is(missing.Count == 0, $"{missing.Count} reasons are never a right answer to pick: " + string.Join(" / ", missing));
            foreach (var r in notYet) Is(!picked.Contains(r), $"'{r}' can be picked now: take it off the list notYet");
        });
        yield return ("exam-euclid-chord-lengths: the lengths are right when the circle is searched for them", () =>
        {
            // How far from the centre is the chord of this width in a circle with radius r? Halve the interval, without Pythagoras.
            double Level(double r, double width) { double lo = 0, hi = Math.PI / 2; for (int i = 0; i < 60; i++) { double a = (lo + hi) / 2; if (EuclidBoard.Length((r * Math.Cos(a), r * Math.Sin(a)), (-r * Math.Cos(a), r * Math.Sin(a))) > width) lo = a; else hi = a; } return r * Math.Sin(lo); }
            double Value(Question q) => Expr.Read(q.Reply.Model).Value;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-chord-lengths", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; double r = NumbersList(e.Problem[0])[0], ab = NumbersList(e.Problem[1])[0]; Question om = b.Q("Distance from the centre to a chord"), deep = b.Q("Depth from the radius"), rise = b.Q("Two parallel chords on both sides of the centre"), radius = b.Q("Radius from a chord and its distance");
                double cd = NumbersList(rise.Ask)[0], d = Level(r, ab), up = Math.Round(Level(r, cd), 6); Close(Value(om), d, 1e-6, at + ": OM"); Close(Value(deep), r - d, 1e-6, at + ": depth"); Close(Value(rise), d + up, 1e-6, at + ": rise");
                // The pins of the scene, before and after the rain.
                rise.Show(); b.Wait(0.04); var p = Pins(b); foreach (var name in "ABCDT") Close(p[$"{name}"].radius, r, 1e-7, $"{at}: {name} is on the circle"); Close(Far(p["A"], p["B"]), ab, 1e-6, at + ": AB"); Close(Far(p["C"], p["D"]), cd, 1e-6, at + ": CD"); Close(Far(p["M"], p["N"]), Value(rise), 1e-6, at + ": MN"); Close(Far(p["M"], p["T"]), Value(deep), 1e-6, at + ": MT"); Is(p["N"].y > 0 && p["M"].y < 0, at + ": O lies between the chords");
                // The second pipe: measure the angle and the lengths in the scene, with OK as the scale.
                radius.Show(); b.Wait(0.04); p = Pins(b); var n = Notation.Split(radius.Ask).Where(t => t.Contains("=")).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray(); double one = n[1] / Far(p["O"], p["K"]); (double, double) V(string s) => (p[s].x, p[s].y);
                Close(EuclidBoard.Angle(V("O"), V("K"), V("B")), 90, 1e-7, at + ": the angle at K"); Close(one * Far(p["A"], p["B"]), n[0], 1e-6, at + ": AB of the second pipe"); Close(one * Far(p["O"], p["B"]) / 2, Value(radius), 1e-6, at + ": the radius of the small circle");
                Close(EuclidBoard.Through(V("O"), V("K"), V("B")).r * one, Value(radius), 1e-6, at + ": the circle through O, K and B");
                // The scene doesn't show an answer before its question is closed, also not at another level.
                b.Press("back").Wait(0.04); Is(b.Read("Depth of the water") == "?", at + ": the depth is hidden"); Bench.Answer(b.E.Questions[0]); Bench.Answer(om); Bench.Answer(deep); b.Set("depth", r + up).Wait(0.04); Is(b.Read("Depth of the water") == "?" && b.E.Scene.Signs.All(s => !s.Visible || !s.Text.StartsWith($"{up} ")), at + ": ON is hidden"); Is(b.Read("Width of the surface") == Exact.Num(cd) + " cm", $"{at}: the width at the new level is {b.Read("Width of the surface")}, not {cd}");
            }
        });
        yield return ("exam-euclid-chord-lengths: a wrong OM still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                AlgebraFollows("exam-euclid-chord-lengths", seed, "Distance from the centre to a chord", "10,5", "Depth from the radius", b => Exact.Num(NumbersList(((ExamProblem)b.E).Problem[0])[0] - 10.5));
                AlgebraFollows("exam-euclid-chord-lengths", seed, "Distance from the centre to a chord", "10,5", "Two parallel chords on both sides of the centre", b => { double r = NumbersList(((ExamProblem)b.E).Problem[0])[0], c = NumbersList(b.Q("Two parallel chords on both sides of the centre").Ask)[0] / 2; return Exact.Num(10.5 + Math.Sqrt(r * r - c * c)); });
            }
        });
        yield return ("exam-euclid-circle-angles: every angle is right when it is measured on the circle", () =>
        {
            string[] asked = { "ACB", "BDC", "BCD", "AOB", "AEF", "ADE" };
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-circle-angles", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; b.Wait(0.04); var given = NumbersList(e.Problem[2]); var p = Pins(b); (double, double) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2]));
                Close(Size("BAC"), given[0], 1e-7, at + ": BAC"); Close(Size("CAD"), given[1], 1e-7, at + ": CAD"); Close(Far(p["B"], p["C"]), Far(p["D"], p["E"]), 1e-9, at + ": BC = DE"); Close(Far(p["A"], p["C"]), 10, 1e-9, at + ": AC is a diameter"); Close(Size("DEF"), 180, 1e-5, at + ": DEF is a straight line"); foreach (char k in "ABCDE") Close(p[$"{k}"].radius, 5, 1e-9, $"{at}: {k} is on the circle");
                var around = "ABCDE".Select(k => (Math.Atan2(p[$"{k}"].y, p[$"{k}"].x) - Math.Atan2(p["A"].y, p["A"].x) - 1e-9) % (2 * Math.PI)).Select(t => t > 0 ? t - 2 * Math.PI : t).ToArray(); for (int i = 1; i < 5; i++) Is(around[i] < around[i - 1] - 0.3, at + ": the letters go around the circle in order, and are not too close");
                for (int i = 0; i < asked.Length; i++) { var q = b.E.Questions[i]; Is(q.Ask.Contains($"{asked[i][0]} hat({asked[i][1]}) {asked[i][2]}"), $"{at}: {q.Ask}"); double right = Expr.Read(q.Reply.Model).Value; Close(Size(asked[i]), right, 1e-6, $"{at}: {asked[i]}"); Is(right >= 15 && right <= 160, $"{at}: {asked[i]} is {right}"); }
                // The proof: each statement holds for every place of D.
                var move = (LabSlider)b.E.Controls[0]; foreach (double d in new[] { move.Min, move.Max, (move.Min + move.Max) / 2 })
                {
                    b.Set("d", d).Wait(0.04); p = Pins(b); Close(Size("CEB"), Size("BDC"), 1e-7, at + ": same segment"); Close(Size("BDC"), Size("DCE"), 1e-7, at + ": equal chords"); Close(Size("BCD") + Size("CBE"), 180, 1e-7, at + ": co-interior"); Close(Size("BCD") + Size("BED"), 180, 1e-7, at + ": opposite angles"); Close(Size("CBE"), Size("BED"), 1e-7, at + ": the conclusion");
                    Close((p["E"].x - p["B"].x) * (p["D"].y - p["C"].y) - (p["E"].y - p["B"].y) * (p["D"].x - p["C"].x), 0, 1e-7, at + ": BE and CD are parallel");
                }
                Is(b.E.Readings.Skip(1).All(r => r.Value() == "?"), at + ": the sizes stay hidden");
            }
        });
        yield return ("exam-euclid-circle-angles: a wrong angle still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                AlgebraFollows("exam-euclid-circle-angles", seed, "Angle in a semicircle", "71,5", "Angle at the centre", b => "143");
                AlgebraFollows("exam-euclid-circle-angles", seed, "Exterior angle of a cyclic quadrilateral", "81,5", "Equal chords", b => Exact.Num(81.5 - NumbersList(((ExamProblem)b.E).Problem[2])[0]));
            }
        });
        yield return ("exam-euclid-centre-proof: every angle is right when it is measured on the clock", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-centre-proof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Question proof = b.Q("Proof: angle at the centre"), marks = b.Q("Angle at the centre on the minute marks"), equation = b.Q("Reflex angle at the centre"), wait = b.Q("From an angle to minutes"), opposite = b.Q("Opposite angles in terms of y"), rhombus = b.Q("A rhombus with a corner at the centre");
                double Right(Question q) => Expr.Read(q.Reply.Model).Value; Dictionary<string, (double x, double y, double radius)> p = null; double Size(string s) => EuclidBoard.Angle((p[$"{s[0]}"].x, p[$"{s[0]}"].y), (p[$"{s[1]}"].x, p[$"{s[1]}"].y), (p[$"{s[2]}"].x, p[$"{s[2]}"].y));
                double Minute(char k) => (Math.Atan2(p[$"{k}"].x, p[$"{k}"].y) * 30 / Math.PI + 60) % 60;                    // clockwise from the top, as on a clock
                // Figure 1: the marks of the problem, and O inside the angle at P for every place of the slider.
                b.Wait(0.04); p = Pins(b); var given = NumbersList(e.Problem[1]); Close(Minute('A'), given[1], 1e-6, at + ": A"); Close(Minute('B'), given[2], 1e-6, at + ": B"); var move = (LabSlider)b.E.Controls.First(c => c.Id == "p"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the sizes stay hidden"); Is(b.E.Scene.Signs.All(s => !s.Visible || !s.Text.Contains("°")), at + ": no size in the scene");
                foreach (double v in new[] { move.Min, move.Value, move.Max }) { b.Set("p", v).Wait(0.04); p = Pins(b); Close(Size("APB"), Right(marks), 1e-6, at + ": APB"); Close(Size("AOB"), 2 * Size("APB"), 1e-6, at + ": AOB"); Close(Size("APO") + Size("OPB"), Size("APB"), 1e-6, at + ": O lies inside the angle at P"); Close(Size("OAP"), Size("APO"), 1e-6, at + ": A = P1"); Close(180 - Size("AOP"), 2 * Size("APO"), 1e-6, at + ": O1 = 2 P1"); }
                proof.Show(); b.Wait(0.04); p = Pins(b); Close(Size("POQ"), 180, 1e-5, at + ": POQ is straight");
                // Figure 2: put x into the two expressions, and compare them with the places of D, C and E.
                equation.Show(); b.Wait(0.04); p = Pins(b); double x = Right(equation); var parts = Notation.Split(equation.Ask).Where(t => t.Contains("=")).Select(t => Expr.Read(t.Split('=')[1].Replace("°", "").Replace("x", $"({x})")).Value).ToArray(); Close(Size("DOE"), parts[0], 1e-6, at + ": DOE"); Is(parts[0] > 90 && parts[0] < 180, at + ": DOE is obtuse");
                foreach (string end in new[] { "Min", "Max" }) { var c = (LabSlider)b.E.Controls.First(k => k.Id == "c"); b.Set("c", end == "Min" ? c.Min : c.Max).Wait(0.04); p = Pins(b); Close(Size("DCE"), parts[1], 1e-6, at + ": DCE"); Close(360 - Size("DOE"), 2 * Size("DCE"), 1e-6, at + ": reflex"); Is((Minute('C') - Minute('D') + 60) % 60 < Right(wait), at + ": the hand passes C"); }
                Close((Minute('E') - Minute('D') + 60) % 60, Right(wait), 1e-6, at + ": minutes"); Is(Math.Abs(Minute('D') / 5 % 1 - 0.5) < 0.45 && Math.Abs(Minute('E') / 5 % 1 - 0.5) < 0.45, at + ": not at the hour marks");
                // Figure 3: only one place of K makes four equal sides, and there the angle at N is y.
                rhombus.Show(); b.Wait(0.04); p = Pins(b); foreach (var (u, v) in new[] { ("O", "K"), ("K", "L"), ("L", "M"), ("M", "O") }) Close(Far(p[u], p[v]), 5, 1e-7, at + ": a side of the rhombus"); double y = Size("KNM"); Close(y, Right(rhombus), 1e-6, at + ": y"); Close(Size("KLM"), Expr.Read(opposite.Reply.Model.Replace("y", $"({y})")).Value, 1e-6, at + ": KLM"); Close(Size("KOM"), Size("KLM"), 1e-6, at + ": opposite angles of the rhombus");
                foreach (string k in new[] { "A", "B", "P", "Q", "C", "D", "E", "K", "L", "M", "N" }) Close(p[k].radius, 5, 1e-7, $"{at}: {k} is on the circle"); var open = (LabSlider)b.E.Controls.First(c => c.Id == "k"); int fits = 0; for (double v = open.Min; v <= open.Max + 1e-9; v += open.Step) { b.Set("k", v).Wait(0.02); p = Pins(b); Close(Size("KLM") + Size("KNM"), 180, 1e-6, at + ": cyclic"); if (Math.Abs(Size("KOM") - Size("KLM")) < 1e-6) fits++; } Is(fits == 1, at + ": one rhombus");
                foreach (var q in new[] { opposite }) foreach (var typed in new[] { "180 - y", "180° - y", "-y + 180°" }) Is(q.Reply.Judge(typed).Is == Judged.Right, $"{typed} is right");
            }
        });
        yield return ("exam-euclid-centre-proof: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-centre-proof", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-centre-proof: a wrong x still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-euclid-centre-proof", seed, "Reflex angle at the centre", "12,5", "From an angle to minutes", b =>
            {
                string s = Notation.Split(b.Q("Reflex angle at the centre").Ask).First(t => t.Contains("=")).Split('=')[1].Replace("°", ""); return Exact.Num(Expr.Read(s.Replace("x", "(12.5)")).Value / 6, 2);
            });
        });
        yield return ("exam-euclid-cyclic-proof: every angle is right when it is measured on the circle", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-cyclic-proof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; double Size(string s) => EuclidBoard.Angle((p[$"{s[0]}"].x, p[$"{s[0]}"].y), (p[$"{s[1]}"].x, p[$"{s[1]}"].y), (p[$"{s[2]}"].x, p[$"{s[2]}"].y));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double z = NumbersList(e.Problem[3]).Last(); Question corner = b.Q("Opposite angles in terms of x"), cross = b.Q("Angle between the diagonals"), centre = b.Q("Angle at the centre in terms of x"), cyclic = b.Q("Proof: a cyclic quadrilateral through the centre"), last = b.Q("Equal lines give the value of x");
                // Figure 1: the steps of the proof hold for every place of N.
                foreach (double v in new[] { Of("n").Min, Of("n").Value, Of("n").Max }) { b.Set("n", v).Wait(0.04); p = Pins(b); Close(Size("KOM"), 2 * Size("KNM"), 1e-6, at + ": O1 = 2N"); Close(360 - Size("KOM"), 2 * Size("KLM"), 1e-6, at + ": O2 = 2L"); Close(Size("KLM") + Size("KNM"), 180, 1e-6, at + ": L + N"); Is(Size("KOM") < 170, at + ": angle 1 is on the side of L"); foreach (string k in new[] { "K", "L", "M", "N" }) Close(p[k].radius, 5, 1e-9, at + ": on the circle"); }
                // Figure 2: put the measured x into the answers, for every place of D.
                cross.Show(); double Value(Question q, double x) => Expr.Read(q.Reply.Model.Replace("°", "").Replace("x", $"*({x:R})").Replace("- *", "- ").TrimStart('*')).Value; int equal = 0;
                for (double v = Of("d").Min; v <= Of("d").Max + 1e-9; v += Of("d").Step)
                {
                    b.Set("d", v).Wait(0.02); p = Pins(b); double x = Size("ACD"); Close(Size("ACB"), z, 1e-6, at + ": ACB"); Close((p["B"].x - p["A"].x) * (p["C"].y - p["D"].y) - (p["B"].y - p["A"].y) * (p["C"].x - p["D"].x), 0, 1e-7, at + ": AB and DC are parallel"); foreach (string k in new[] { "A", "B", "C", "D" }) Close(p[k].radius, 5, 1e-9, at + ": on the circle");
                    Close(Size("AFC"), 180, 1e-4, at + ": F on AC"); Close(Size("BFD"), 180, 1e-4, at + ": F on BD"); Close(Size("DAB"), Value(corner, x), 1e-6, at + ": DAB"); Close(Size("AFD"), Value(cross, x), 1e-6, at + ": AFD"); Close(Size("AOD"), Value(centre, x), 1e-6, at + ": AOD"); Close(Size("BDC"), x, 1e-6, at + ": BDC");
                    var (cx, cy, r) = EuclidBoard.Through((p["A"].x, p["A"].y), (p["F"].x, p["F"].y), (p["D"].x, p["D"].y)); Close(Math.Sqrt(cx * cx + cy * cy), r, 1e-6, at + ": O is on the circle through A, F and D"); Is(Size("AFO") + Size("ADO") > 179.999 && Size("AFO") + Size("ADO") < 180.001 && Far(p["F"], p["O"]) > 0.8, at + ": AFOD is a quadrilateral in this order");
                    if (Math.Abs(Far(p["A"], p["C"]) - Far(p["D"], p["C"])) < 1e-6) { equal++; Close(x, Expr.Read(last.Reply.Model).Value, 1e-6, at + ": x"); Is(Of("d").Text == "AC = DC", at + ": the slider says so"); } else Is(Of("d").Text == (Far(p["A"], p["C"]) < Far(p["D"], p["C"]) ? "AC is shorter than DC" : "AC is longer than DC"), $"{at}: {Of("d").Text}");
                }
                Is(equal == 1, at + ": AC = DC at one place"); last.Show(); b.Wait(0.04); p = Pins(b); Close(Far(p["A"], p["C"]), Far(p["D"], p["C"]), 1e-7, at + ": AC = DC"); Is(b.E.Readings.Skip(1).All(r => r.Value() == "?") && b.E.Scene.Signs.All(s => !s.Visible || !s.Text.Contains("°") || s.Text == $"{z}°"), at + ": the sizes stay hidden");
                if (seed == 1) { foreach (var typed in new[] { $"{180 - z} - x", $"-x + {180 - z}°", $"180° - (x + {z}°)", $"180 - x - {z}" }) Is(corner.Reply.Judge(typed).Is != Judged.Wrong, typed + " isn't wrong"); foreach (var typed in new[] { "2x", "2*x", "x + x" }) Is(cross.Reply.Judge(typed).Is != Judged.Wrong, typed + " isn't wrong"); }
            }
        });
        yield return ("exam-euclid-cyclic-proof: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-cyclic-proof", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-tangent-chord: every angle and length is right when it is measured on the mirror", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-tangent-chord", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double, double) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; Question atA = b.Q("Two tangents from the same point"), atD = b.Q("Angle between a tangent and a chord"), rest = b.Q("Tangent and diameter"), radius = b.Q("Radius from a tangent");
                // Figure 1: each step of the proof holds for every place of R. O is no longer the origin, so the distances are measured from O.
                b.E.Questions[0].Show(); foreach (double v in Ends(Of("r"))) { b.Set("r", v).Wait(0.04); p = Pins(b); foreach (char k in "KLRN") Close(EuclidBoard.Length(V('O'), V(k)), EuclidBoard.Length(V('O'), V('K')), 1e-9, $"{at}: {k} is on the circle"); Close(Size("PKQ"), 180, 1e-5, at + ": the shelf is straight"); Close(Size("OKQ"), 90, 1e-7, at + ": the shelf is a tangent"); Close(Size("KON"), 180, 1e-5, at + ": KN is a diameter"); Close(Size("KLN"), 90, 1e-7, at + ": semicircle"); Close(Size("LKQ"), Size("KRL"), 1e-7, at + ": the theorem"); Close(Size("KNL"), Size("KRL"), 1e-7, at + ": same segment"); }
                // Figure 2: measure the angles that the learner calculates, and the steps of the proof for every strap.
                atA.Show(); b.Wait(0.04); p = Pins(b); Close(Size("ASB"), NumbersList(e.Problem[2]).Last(), 1e-6, at + ": ASB"); Close(Size("SAB"), Right(atA), 1e-6, at + ": SAB"); Close(Size("ADB"), Right(atD), 1e-6, at + ": ADB"); Close(Size("BAD"), Right(rest), 1e-6, at + ": BAD"); Is(new[] { Right(atA), Right(atD), Right(rest) }.All(v => v % 1 == 0 && v >= 28 && v <= 62), at + ": sizes"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the sizes stay hidden");
                foreach (double v in Ends(Of("s"))) { b.Set("s", v).Wait(0.04); p = Pins(b); Close(Size("ASB"), v, 1e-6, at + ": the slider shows ASB"); Close(Size("OAS"), 90, 1e-7, at + ": SA is a tangent"); Close(Size("OBS"), 90, 1e-7, at + ": SB is a tangent"); foreach (char k in "BD") Close(EuclidBoard.Length(V('O'), V(k)), EuclidBoard.Length(V('O'), V('A')), 1e-9, $"{at}: {k} is on the circle"); Close(Size("AOD"), 180, 1e-5, at + ": AD is a diameter"); Close(Size("ABD"), 90, 1e-7, at + ": ABD"); Close(Size("AMO"), 90, 1e-7, at + ": AMO"); Close(Size("AMB"), 180, 1e-4, at + ": M on AB"); Close(Size("OMS"), 180, 1e-4, at + ": M on OS"); Close((p["D"].x - p["B"].x) * (p["S"].y - p["O"].y) - (p["D"].y - p["B"].y) * (p["S"].x - p["O"].x), 0, 1e-7, at + ": DB and OS are parallel"); }
                // Figure 3: take SA as the scale, and measure the others in the scene.
                radius.Show(); b.Wait(0.04); p = Pins(b); var given = NumbersList(e.Problem[3]).TakeLast(2).ToArray(); double one = given[0] / EuclidBoard.Length(V('S'), V('A')); Close(Size("OAS"), 90, 1e-7, at + ": the tangent of figure 3"); Close(Size("OTS"), 180, 1e-5, at + ": OTS is straight"); Close(one * EuclidBoard.Length(V('T'), V('S')), given[1], 1e-6, at + ": TS"); Close(one * EuclidBoard.Length(V('O'), V('A')), Right(radius), 1e-6, at + ": OA"); Close(one * EuclidBoard.Length(V('O'), V('T')), Right(radius), 1e-6, at + ": OT");
            }
        });
        yield return ("exam-euclid-tangent-chord: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-tangent-chord", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-tangent-chord: a wrong angle at A still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) { AlgebraFollows("exam-euclid-tangent-chord", seed, "Two tangents from the same point", "41,5", "Angle between a tangent and a chord", b => "41,5"); AlgebraFollows("exam-euclid-tangent-chord", seed, "Two tangents from the same point", "41,5", "Tangent and diameter", b => "48,5"); }
        });
        yield return ("exam-euclid-prove-tangent: every angle and length is right when it is measured on the ring", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-prove-tangent", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1]));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x); Question ask = b.Q("Angle in a triangle with a parallel tangent"); double Value(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                void Ring(string pins) { var (cx, cy, r) = EuclidBoard.Through(V('A'), V('B'), V('C')); Close(r, 3.7, 1e-6, at + ": the radius"); foreach (char k in pins) Close(EuclidBoard.Length((cx, cy), V(k)), r, 1e-6, $"{at}: {k} is on the ring"); Close(EuclidBoard.Angle((cx, cy), V('C'), V('K')), 90, 1e-6, at + ": KL is a tangent"); Close(EuclidBoard.Angle((cx, cy), V('C'), V('L')), 90, 1e-6, at + ": KL is a tangent"); Close(Cross("KL", "AB"), 0, 1e-6, at + ": AB is parallel to KL"); }
                // Figure 1, for every place of P: what is given, the steps of the proof, and the circle AQP, which CA only touches at A.
                foreach (double v in Ends(Of("p")))
                {
                    b.Set("p", v).Wait(0.04); p = Pins(b); Ring("Q"); double x = Size("KCA"); Close(Size("ACB"), Expr.Read(ask.Reply.Model.Replace("°", "").Replace("x", $"*({x:R})")).Value, 1e-6, at + ": ACB"); Close(Size("ABP"), 180, 1e-4, at + ": AB is produced to P"); Close(Size("CQP"), 180, 1e-4, at + ": Q lies between C and P");
                    Close(Size("CQA"), x, 1e-6, at + ": CQA"); Close(Size("CAB"), x, 1e-6, at + ": CAB"); Close(Size("CQA"), Size("QAP") + Size("APQ"), 1e-6, at + ": exterior angle"); Close(Size("CAQ"), Size("APQ"), 1e-6, at + ": the proof"); var (cx, cy, r) = EuclidBoard.Through(V('A'), V('Q'), V('P')); foreach (double t in new[] { -0.5, 0.01, 0.4, 1 }) Is(EuclidBoard.Length((cx, cy), (V('A').x + t * (V('C').x - V('A').x), V('A').y + t * (V('C').y - V('A').y))) > r, at + ": CA cuts the circle AQP"); Is(Long("BP") > 1.4 && Long("QP") > 1.2 && Long("CQ") > 1.4, at + ": the letters have room");
                }
                Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the sizes stay hidden");
                // Figure 2: the given lengths give the scale, and every asked length is measured.
                b.Q("Length from two equal products").Show(); b.Wait(0.04); p = Pins(b); Ring("D"); var given = NumbersList(e.Problem[3]); double one = Long("DA") / given[given.Count - 3]; Close(Long("DB") / one, given[given.Count - 2], 1e-6, at + ": DB"); Close(Long("DE") / one, given.Last(), 1e-6, at + ": DE"); Close(Long("DC") / one, Value("Length from two equal products"), 1e-6, at + ": DC"); Close(Long("CA") / one, Value("The square of a side from similar triangles"), 1e-6, at + ": CA"); Close(Long("EB") / one, Value("Another side of the similar triangles"), 1e-6, at + ": EB");
                Is(b.E.Scene.Signs.Where(s => s.Visible && NumbersList(s.Text).Count == 1).Select(s => NumbersList(s.Text)[0]).OrderBy(v => v).SequenceEqual(given.Skip(given.Count - 3).OrderBy(v => v)), at + ": the figure shows only the given lengths"); seen.Add(e.Problem[3] + V('A').x.ToString("0.0")); foreach (var q in b.E.Questions) foreach (var s in q.Slips.Where(s => s.Typed != null)) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}: the slip {s.Code} is right");
                foreach (double v in Ends(Of("d")))
                {
                    b.Set("d", v).Wait(0.04); p = Pins(b); Ring("D"); foreach (string s in new[] { "AEB", "CED" }) Close(Size(s), 180, 1e-4, $"{at}: {s} is straight"); double x = Size("KCA"); Close(Size("ADC"), x, 1e-6, at + ": ADC"); Close(Size("EDB"), x, 1e-6, at + ": EDB"); Close(Size("ACD"), Size("ABD"), 1e-6, at + ": ACD"); Close(Long("DA") / Long("DE"), Long("DC") / Long("DB"), 1e-6, at + ": the sides are in proportion"); Close(Long("DA") * Long("DB"), Long("DC") * Long("DE"), 1e-6, at + ": the products"); Is(p.Where(q => q.Key != "P" && q.Key != "Q").All(q => Math.Abs(q.Value.x) < 6.75 && Math.Abs(q.Value.y) < 4.45), at + ": on the board");
                }
            }
            Is(seen.Count > 45, $"only {seen.Count} different problems");
        });
        yield return ("exam-euclid-prove-tangent: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-prove-tangent", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-prove-tangent: a wrong DC or CA still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-euclid-prove-tangent", dc = "Length from two equal products", ca = "The square of a side from similar triangles"; double Given(Bench b, int i) { var n = NumbersList(((ExamProblem)b.E).Problem[3]); return n[n.Count - 3 + i]; }
                AlgebraFollows(id, seed, dc, "101", ca, b => Exact.Num(Math.Sqrt(101 * (101 - Given(b, 2))), 2)); AlgebraFollows(id, seed, ca, "101", "Another side of the similar triangles", b => Exact.Num(101 * Given(b, 2) / Given(b, 0), 2));
            }
        });
        yield return ("exam-euclid-prove-cyclic: every angle is right when it is measured on the board", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-prove-cyclic", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1]));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x);
                void Four(string s) { var (cx, cy, r) = EuclidBoard.Through(V(s[0]), V(s[1]), V(s[2])); Close(EuclidBoard.Length((cx, cy), V(s[3])), r, 1e-6, $"{at}: {s} lie on one circle"); double turn = Enumerable.Range(0, 4).Sum(i => 180 - Size($"{s[i]}{s[(i + 1) % 4]}{s[(i + 2) % 4]}")); Close(turn, 360, 1e-5, $"{at}: {s} is a quadrilateral in this order"); }
                Question first = b.Q("Angles in terms of x with a cyclic quadrilateral"), acf = b.Q("Angles in the same segment"), aef = b.Q("Exterior angle of the new cyclic quadrilateral"), fde = b.Q("The centre of the circle through four points");
                // Figure 1: what is given, and the steps, for every place of M. The angle at N doesn't change.
                foreach (double v in Ends(Of("m")))
                {
                    b.Set("m", v).Wait(0.04); p = Pins(b); foreach (char k in "UVNK") Close(Long("O" + k), Long("OT"), 1e-7, $"{at}: {k} is on the circle"); Close(Size("OTW"), 90, 1e-6, at + ": WT is a tangent"); Close(Long("UM"), Long("MV"), 1e-7, at + ": M is the midpoint"); Close(Size("UMV"), 180, 1e-4, at + ": M on UV"); Close(Size("WUV"), 180, 1e-4, at + ": U between W and V"); Close(Size("TMN"), 180, 1e-4, at + ": TM produced to N"); Close(Cross("NK", "VW"), 0, 1e-6, at + ": NK is parallel to VW");
                    Close(Size("OMW"), 90, 1e-6, at + ": OMW"); Four("OMWT"); double x = Size("OWT"); Close(Size("TNK"), Expr.Read(first.Reply.Model.Replace("°", "").Replace("x", $"({x:R})")).Value, 1e-6, at + ": TNK"); Close(Size("TMW"), Size("TOW"), 1e-6, at + ": same segment"); Close(Size("TNK"), Size("TMW"), 1e-6, at + ": corresponding angles"); Is(Long("NK") > 1.5 && Long("OM") > 0.9, at + ": the letters have room");
                }
                Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the sizes stay hidden");
                // Figure 2: the given angles, then measure what the learner calculates. The steps hold for every triangle.
                var given = NumbersList(e.Problem[2]); fde.Show(); b.Wait(0.04); p = Pins(b); Close(Size("ABE"), given[given.Count - 2], 1e-6, at + ": ABE"); Close(Size("FCB"), given.Last(), 1e-6, at + ": FCB"); Close(Size("ACF"), Expr.Read(acf.Reply.Model).Value, 1e-6, at + ": ACF"); Close(Size("AEF"), Expr.Read(aef.Reply.Model).Value, 1e-6, at + ": AEF"); Close(Size("FDE"), Expr.Read(fde.Reply.Model).Value, 1e-6, at + ": FDE");
                foreach (double v in Ends(Of("a"))) { b.Set("a", v).Wait(0.04); p = Pins(b); Close(Size("BEA"), 90, 1e-6, at + ": BE is an altitude"); Close(Size("CFA"), 90, 1e-6, at + ": CF is an altitude"); foreach (string s in new[] { "AEC", "AFB", "BHE", "CHF", "BDC" }) Close(Size(s), 180, 1e-4, $"{at}: {s} is straight"); Close(Long("BD"), Long("DC"), 1e-7, at + ": D"); Four("AFHE"); Four("BFEC"); foreach (char k in "EF") Close(Long("D" + k), Long("DB"), 1e-6, at + ": D is the centre"); Is(p.Values.All(q => Math.Abs(q.x) < 6.75 && Math.Abs(q.y) < 4.45), at + ": on the board"); }
                if (seed == 1) foreach (var typed in new[] { "90 - x", "-x + 90°", "180° - 90° - x" }) Is(first.Reply.Judge(typed).Is != Judged.Wrong, typed + " isn't wrong");
            }
        });
        yield return ("exam-euclid-prove-cyclic: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-prove-cyclic", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-prove-cyclic: a wrong angle at C still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-euclid-prove-cyclic", seed, "Angles in the same segment", "41,5", "The centre of the circle through four points", b => "83");
        });
        yield return ("exam-euclid-proportion-proof: every length is right when it is measured on the sails and the flag", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-proportion-proof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1]));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x); double Area(string s) => Math.Abs(Cross($"{s[0]}{s[1]}", $"{s[0]}{s[2]}")) / 2; double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                Question equation = b.Q("An equation from a ratio"), seam = b.Q("Similar triangles from parallel lines"), midpt = b.Q("Proof with the midpoint theorem"), whole = b.Q("Length on a produced chord"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the readings stay hidden");
                // Figure 1: the steps of the proof, with areas from the corners, for every place of D.
                foreach (double v in Ends(Of("d"))) { b.Set("d", v).Wait(0.04); p = Pins(b); Close(Cross("DE", "BC"), 0, 1e-7, at + ": DE is parallel to BC"); Close(Size("ADB"), 180, 1e-4, at + ": D on AB"); Close(Size("AEC"), 180, 1e-4, at + ": E on AC"); Close(Area("DBE"), Area("DEC"), 1e-7, at + ": equal areas"); Close(Area("ADE") / Area("DBE"), Long("AD") / Long("DB"), 1e-7, at + ": row 2"); Close(Area("ADE") / Area("DEC"), Long("AE") / Long("EC"), 1e-7, at + ": row 3"); Close(Long("AD") / Long("DB"), Long("AE") / Long("EC"), 1e-7, at + ": the theorem"); }
                // Figure 2: put x into the two lengths, and compare them with the drawing. QR gives the scale.
                equation.Show(); b.Wait(0.04); p = Pins(b); var parts = Notation.Split(e.Problem[2]); double Of2(string name) { string t = parts.First(s => s.StartsWith(name + " = ")).Split('=')[1]; return Expr.Read(t.Contains("x") ? System.Text.RegularExpressions.Regex.Replace(t, @"(\d*)x", m => (m.Groups[1].Value == "" ? "1" : m.Groups[1].Value) + $"*({Right(equation)})") : t).Value; }
                double one = Of2("QR") / Long("QR"); var share = NumbersList(e.Problem[2].Substring(e.Problem[2].IndexOf("SQ ="))).Take(2).ToArray(); Close(one * Long("PT"), Of2("PT"), 1e-6, at + ": PT"); Close(one * Long("PR"), Of2("PR"), 1e-6, at + ": PR"); Close(Long("PS") / Long("SQ"), share[0] / share[1], 1e-9, at + ": PS : SQ"); Close(Cross("ST", "QR"), 0, 1e-7, at + ": ST is parallel to QR"); Close(Size("PTR"), 180, 1e-4, at + ": T on PR"); Close(Size("PSQ"), 180, 1e-4, at + ": S on PQ"); Close(one * Long("ST"), Right(seam), 1e-6, at + ": ST");
                Is(Right(equation) % 1 == 0 && Of2("PT") >= 2 && Of2("PR") <= 16 && Of2("QR") <= 14 && one * Long("PQ") < 16 && V('P').y > 1, at + ": a sail of a sensible size"); Is(b.E.Scene.Signs.All(s => !s.Visible || !s.Text.EndsWith(" m") || s.Text == Exact.Num(Of2("QR")) + " m"), at + ": no length in the scene gives an answer");
                // Figure 3: the circle, the chord and the point V, for every place of O. GH gives the scale.
                whole.Show(); share = NumbersList(e.Problem[3].Substring(e.Problem[3].IndexOf("VW ="))).ToArray(); foreach (double v in Ends(Of("o")))
                {
                    b.Set("o", v).Wait(0.04); p = Pins(b); foreach (char k in "FH") Close(Long("O" + k), Long("OG"), 1e-7, $"{at}: {k} is on the circle"); Close(Size("GOF"), 180, 1e-4, at + ": FG is a diameter"); Close(Size("OMG"), 90, 1e-6, at + ": OM is perpendicular to GH"); Close(Size("GHW"), 180, 1e-4, at + ": GH produced"); Close(Long("GM"), Long("MH"), 1e-7, at + ": M"); Close(Cross("OM", "FH"), 0, 1e-7, at + ": OM is parallel to FH"); Close(Long("FH"), 2 * Long("OM"), 1e-7, at + ": FH = 2 OM"); Close(Size("OVW"), 180, 1e-4, at + ": V on OW"); Close(Size("FVH"), 180, 1e-4, at + ": V on FH"); Close(Long("OV") / Long("VW"), share[0] / share[1], 1e-7, at + ": OV : VW"); Close(share[2] / Long("GH") * Long("GW"), Right(whole), 1e-6, at + ": GW");
                    Is(p.Where(q => "OFGHMVW".Contains(q.Key)).All(q => Math.Abs(q.Value.x) < 6.4 && Math.Abs(q.Value.y) < 4.5) && Math.Abs(V('O').y) + Long("OG") < 4.75 && Math.Abs(V('O').x) + Long("OG") < 6.6, at + ": on the flag");
                }
                if (seed == 1) foreach (var typed in new[] { "x = " + equation.Reply.Model, equation.Reply.Model }) Is(equation.Reply.Judge(typed).Is == Judged.Right, typed + " is right");
            }
        });
        yield return ("exam-euclid-proportion-proof: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-proportion-proof", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-proportion: every length, ratio and area is right when it is measured in the vineyards", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-proportion", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1]));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x); double Area(string s) => Math.Abs(Enumerable.Range(0, s.Length).Sum(i => V(s[i]).x * V(s[(i + 1) % s.Length]).y - V(s[i]).y * V(s[(i + 1) % s.Length]).x)) / 2; double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                Question length = b.Q("Length from a ratio of the whole side"), proof = b.Q("Proof: two sides divided in proportion"), ratio = b.Q("Ratio of two sides of a parallelogram"), area = b.Q("Area of a block as a part of the whole"), part = b.Q("Ratio on another side of the triangle"), cross = b.Q("Ratio from two triangles with parallel lines");
                // Vineyard 1 at the start: BC gives the scale, and the drawing must agree with every number of the problem.
                b.Wait(0.04); p = Pins(b); var given = NumbersList(e.Problem[1].Substring(e.Problem[1].IndexOf("DB ="))).ToArray(); double one = (given[3] + given[4]) / Long("BC"); Close(Long("AD") / Long("DB"), given[0] / given[1], 1e-9, at + ": AD : DB"); Close(one * Long("AC"), given[2], 1e-6, at + ": AC"); Close(one * Long("BF"), given[3], 1e-6, at + ": BF"); Close(one * Long("AB"), NumbersList(ratio.Ask)[0], 1e-6, at + ": AB");
                Close(one * Long("EC"), Right(length), 1e-6, at + ": EC"); Close(Long("DB") / Long("DE"), Right(ratio), 1e-6, at + ": DB : DE"); Close(Area("DBFE") / Area("ABC"), Right(area), 1e-6, at + ": the area of the block"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the readings stay hidden"); Is(b.E.Scene.Signs.All(s => !s.Visible || !s.Text.EndsWith(" m") || s.Text == Exact.Num(given[3]) + " m" || s.Text == Exact.Num(given[4]) + " m"), at + ": the scene shows the given lengths only");
                foreach (double v in Ends(Of("d"))) { b.Set("d", v).Wait(0.04); p = Pins(b); foreach (string s in new[] { "ADB", "AEC", "BFC" }) Close(Size(s), 180, 1e-4, $"{at}: {s} is straight"); Close(Cross("DE", "BC"), 0, 1e-7, at + ": DE is parallel to BC"); Close(Cross("EF", "AB"), 0, 1e-7, at + ": EF is parallel to AB"); Close(Long("CE") / Long("EA"), Long("CF") / Long("FB"), 1e-7, at + ": the ratios"); Is(Area("DBFE") / Area("ABC") < 0.5 + 1e-9, at + ": the block is at most half"); }
                // Vineyard 2: the two parallel paths and the two ratios, for every place of P.
                cross.Show(); given = NumbersList(e.Problem[2].Substring(e.Problem[2].IndexOf("SQ ="))).ToArray(); foreach (double v in Ends(Of("p")))
                {
                    b.Set("p", v).Wait(0.04); p = Pins(b); foreach (string s in new[] { "PSQ", "QTR", "PVT", "RVS", "QWT" }) Close(Size(s), 180, 1e-4, $"{at}: {s} is straight"); Close(Cross("SW", "PT"), 0, 1e-7, at + ": SW is parallel to PT"); Close(Long("PS") / Long("SQ"), given[0] / given[1], 1e-7, at + ": PS : SQ"); Close(Long("QT") / Long("TR"), given[2] / given[3], 1e-7, at + ": QT : TR");
                    Close(Long("QW") / Long("WT"), Right(part), 1e-6, at + ": QW : WT"); Close(Long("RV") / Long("VS"), Right(cross), 1e-6, at + ": RV : VS"); Is(p.Values.All(q => Math.Abs(q.x) < 6.6 && Math.Abs(q.y) < 4.45), at + ": on the land");
                }
                Is(new[] { ratio, area, cross }.All(q => Right(q) > 0.05 && Right(q) < 20), at + ": ratios of a sensible size");
                if (seed == 1) foreach (var q in new[] { ratio, area, part, cross }) Is(q.Reply.Judge(Exact.Fixed(Right(q), 2)).Is == Judged.Right, "two decimals are right");
            }
        });
        yield return ("exam-euclid-proportion: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-proportion", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Apart(b.E, "after Show for " + q.Number); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-proportion: a wrong QW/WT still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) foreach (var (typed, r) in new[] { ("7/3", 7.0 / 3), ("2,4", 2.4) }) AlgebraFollows("exam-euclid-proportion", seed, "Ratio on another side of the triangle", typed, "Ratio from two triangles with parallel lines", b => { var given = NumbersList(((ExamProblem)b.E).Problem[2]).TakeLast(2).ToArray(); return Exact.Num(given[1] / (given[0] / (r + 1)), 2); });
        });
        yield return ("exam-euclid-similar-proof: every length and area is right when it is measured on the plates and the gate", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-similar-proof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1]));
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x); double Area(string s) => Math.Abs(Enumerable.Range(0, s.Length).Sum(i => V(s[i]).x * V(s[(i + 1) % s.Length]).y - V(s[(i + 1) % s.Length]).x * V(s[i]).y)) / 2; double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                Question proof = b.Q("Proof: equiangular triangles are similar"), rail = b.Q("A length from similar triangles"), brace = b.Q("Another pair of similar triangles"), area = b.Q("Ratio of areas with similar triangles"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the readings stay hidden");
                // Figure 1: the angles that are given, and the steps of the proof, for every place of P and of the small plate.
                proof.Show(); foreach (double v in Ends(Of("p"))) foreach (double w in new[] { 0, 50, 100 })
                {
                    b.Set("p", v).Set("lay", w).Wait(0.04); p = Pins(b); foreach (var (big, small) in new[] { ("QPR", "LKM"), ("PQR", "KLM"), ("PRQ", "KML") }) Close(Size(big), Size(small), 1e-6, $"{at}: {big} = {small}"); Close(Size("PVQ"), 180, 1e-4, at + ": V on PQ"); Close(Size("PWR"), 180, 1e-4, at + ": W on PR"); Close(Long("PV"), Long("KL"), 1e-7, at + ": PV = KL"); Close(Long("PW"), Long("KM"), 1e-7, at + ": PW = KM");
                    Close(Cross("VW", "QR"), 0, 1e-7, at + ": VW is parallel to QR"); Close(Long("PQ") / Long("KL"), Long("PR") / Long("KM"), 1e-7, at + ": the theorem"); Close(Long("PQ") / Long("KL"), Long("QR") / Long("LM"), 1e-7, at + ": the third side"); if (w == 100) Close(Long("LV") + Long("MW") + Long("KP"), 0, 1e-7, at + ": the small plate fits");
                }
                // Figure 2: measured in the drawing, where BC gives the scale. BD must fit too, on every road.
                var given = NumbersList(e.Problem[3]); Is(given.Count() == 4 && Exact.Gcd((int)given.ElementAt(0), (int)given.ElementAt(1)) == 1, at + ": four numbers are given"); double ba = given.ElementAt(0), ta = given.ElementAt(1), bc = given.ElementAt(2), bd = given.ElementAt(3); rail.Show(); foreach (double v in Ends(Of("road")))
                {
                    b.Set("road", v).Wait(0.04); p = Pins(b); double one = bc / Long("BC"); Close(one * Long("BD"), bd, 1e-6, at + ": BD"); Close(Long("BA") / Long("AT"), ba / ta, 1e-7, at + ": BA : AT"); Close(Cross("AD", "BC"), 0, 1e-7, at + ": AD is parallel to BC"); Close(Cross("AB", "CD"), 0, 1e-7, at + ": AB is parallel to CD"); foreach (var s in new[] { "AFD", "TFC", "TGC", "BGD", "BAT" }) Close(Size(s), 180, 1e-4, $"{at}: {s} is a straight line"); Close(V('B').x, V('T').x, 1e-9, at + ": the post is upright");
                    Close(one * Long("FD"), Right(rail), 1e-6, at + ": FD"); Close(one * Long("GD"), Right(brace), 1e-6, at + ": GD"); Close(Area("TAF") / Area("ABCF"), Right(area), 1e-7, at + ": areas"); Is(one * Long("AB") > 65 && one * Long("AB") < 230 && one * Long("BT") < 340, at + ": a gate of a sensible size"); Is(p.Where(q => "ABCDTFG".Contains(q.Key)).All(q => Math.Abs(q.Value.x) < 5.5 && Math.Abs(q.Value.y) < 4), at + ": in the window");
                }
                Is(Right(rail) % 1 == 0 && Right(brace) % 1 == 0, at + ": whole lengths"); Is(b.E.Scene.Signs.All(s => !s.Visible || !s.Text.EndsWith(" cm") || s.Text == Exact.Num(bc) + " cm"), at + ": no length in the scene gives an answer");
            }
        });
        yield return ("exam-euclid-similar-proof: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-similar-proof", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-similar-circle: every length is right when it is measured in the park", () =>
        {
            var seen = new HashSet<string>(); for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-similar-circle", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1])); double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                Question tangent = b.Q("Length of a tangent from a product"), times = b.Q("The ratio of the third sides"), walk = b.Q("Length of the second boardwalk"), radius = b.Q("The radius from the shortest distance"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the readings stay hidden"); b.Wait(0.04); p = Pins(b);
                // Only PA gives the scale. The other lengths come from the drawing, in which the circle is a real circle.
                var given = NumbersList(e.Problem[4]).ToArray(); double pe = NumbersList(radius.Ask).Last(), one = given[0] / Long("PA"); seen.Add(e.Problem[4]); Is(given.Length == 3, at + ": three lengths are given"); Close(one * Long("AB"), given[1], 1e-6, at + ": AB"); Close(one * Long("PC"), given[2], 1e-6, at + ": PC"); Close(one * Long("PE"), pe, 1e-6, at + ": PE");
                Close(one * Long("PT"), Right(tangent), 1e-6, at + ": PT"); Close(Long("TB") / Long("TA"), Right(times), 1e-7, at + ": TB/TA"); Close(one * Long("CD"), Right(walk), 1e-6, at + ": CD"); foreach (char k in "TABCDE") Close(one * Long("O" + k), Right(radius), 1e-6, $"{at}: {k} is on the circle");
                Is(new[] { tangent, walk }.All(q => Right(q) % 1 == 0) && 2 * Right(radius) % 1 == 0, at + ": whole lengths"); Close(Size("PEO"), 180, 1e-4, at + ": E on PO"); Close(Size("PCD"), 180, 1e-4, at + ": C on PD");
                var turn = (LabSlider)b.E.Controls.First(c => c.Id == "turn"); Is(turn.Max - turn.Min >= 4, at + ": the boardwalk turns"); foreach (double v in new[] { turn.Min, 0, turn.Max })
                {
                    b.Set("turn", v).Wait(0.04); p = Pins(b); Close(Size("OTP"), 90, 1e-6, at + ": PT is a tangent"); Close(Size("PAB"), 180, 1e-4, at + ": A on PB"); Close(Size("PTA"), Size("PBT"), 1e-6, at + ": 1.1"); Close(Size("PAT"), Size("PTB"), 1e-6, at + ": 1.1, the third angle"); Close(Size("PAC"), Size("PDB"), 1e-6, at + ": 1.4"); Close(Size("PCA"), Size("PBD"), 1e-6, at + ": 1.4, the third angle");
                    Close(Long("PA") * Long("PB"), Long("PT") * Long("PT"), 1e-6, at + ": PT squared"); Close(Long("PC") * Long("PD"), Long("PA") * Long("PB"), 1e-6, at + ": equal products"); Is(p.Values.All(q => Math.Abs(q.x) < 6.3 && Math.Abs(q.y) < 4.3), at + ": in the window");
                }
                b.Set("turn", 0); foreach (int k in new[] { 0, 1, 2 }) { ((LabChoice)b.E.Controls.First(c => c.Id == "part")).Index = k; b.Wait(0.04); foreach (var s in b.E.Scene.Signs.Where(s => s.Visible && s.Text.EndsWith(" m"))) Is(given.Append(pe).Any(v => s.Text == Exact.Num(v) + " m"), $"{at}: {s.Text} in the scene isn't given"); }
            }
            Is(seen.Count >= 15, $"only {seen.Count} different dams");
        });
        yield return ("exam-euclid-similar-circle: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-similar-circle", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-similar-circle: a wrong PT still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                double Given(Bench b, int k) => NumbersList(((ExamProblem)b.E).Problem[4])[k]; const string first = "Length of a tangent from a product"; AlgebraFollows("exam-euclid-similar-circle", seed, first, "170", "The ratio of the third sides", b => Exact.Num(170 / Given(b, 0), 2)); AlgebraFollows("exam-euclid-similar-circle", seed, first, "170", "Length of the second boardwalk", b => Exact.Num(28900 / Given(b, 2) - Given(b, 2), 2));
                AlgebraFollows("exam-euclid-similar-circle", seed, first, "170", "The radius from the shortest distance", b => { double e = NumbersList(b.Q("The radius from the shortest distance").Ask).Last(); return Exact.Num((28900 / e - e) / 2, 2); });
            }
        });
        yield return ("exam-euclid-last-rider: every angle, product and length is right when it is measured on the hanging", () =>
        {
            var seen = new HashSet<string>(); for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-last-rider", seed); string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1])); double Right(Question q) => Expr.Read(q.Reply.Model).Value;
                Question whole = b.Q("A length from the product"), side = b.Q("A length from a second pair of triangles"), last = b.Q("A product as a sum, from a third pair of triangles"); Is(b.E.Readings.All(r => r.Value() == "?"), at + ": the readings stay hidden"); b.Wait(0.04); p = Pins(b);
                // Only AB gives the scale. Every other length is measured in the drawing, in which the circle is a real circle.
                var given = NumbersList(whole.Ask).ToArray(); double one = given[0] / Long("AB"); seen.Add(whole.Ask); Is(given.Length == 3, at + ": three lengths are given"); Close(one * Long("AC"), given[1], 1e-6, at + ": AC"); Close(one * Long("AE"), given[2], 1e-6, at + ": AE"); Close(one * Long("AD"), Right(whole), 1e-6, at + ": AD"); Close(one * Long("DB"), Right(side), 1e-6, at + ": DB");
                foreach (var s in b.E.Scene.Signs.Where(s => s.Visible && s.Text.EndsWith(" cm"))) Is(given.Any(v => s.Text == Exact.Num(v) + " cm"), $"{at}: {s.Text} in the scene isn't given");
                var c = EuclidBoard.Through(V('A'), V('B'), V('C')); Close(EuclidBoard.Length((c.x, c.y), V('D')), c.r, 1e-7, at + ": D is on the circle"); Is(2 * c.r * one < 81, at + ": a cloth of a sensible size");
                var move = (LabSlider)b.E.Controls.First(k => k.Id == "a"); Is(move.Max - move.Min >= 10, at + ": A moves"); double x = Size("BAD"); foreach (double v in new[] { move.Min, 0, move.Max })
                {
                    b.Set("a", v).Wait(0.04); p = Pins(b); foreach (string s in new[] { "BAD", "DAC", "CBD", "BCD", "BDP", "CDQ" }) Close(Size(s), x, 1e-6, $"{at}: {s} = x"); Close(V('P').y, V('D').y, 1e-9, at + ": PQ is level"); Close(c.x, V('D').x, 1e-7, at + ": PQ is a tangent at D"); Close(V('B').y, V('C').y, 1e-7, at + ": BC is parallel to PQ"); Close(Size("BEC"), 180, 1e-4, at + ": E on BC"); Close(Size("AED"), 180, 1e-4, at + ": E on AD");
                    foreach (var (s, t) in new[] { ("ADB", "ACE"), ("ABD", "AEC"), ("DBE", "DAB"), ("DEB", "DBA"), ("AEB", "CED"), ("ABE", "CDE") }) Close(Size(s), Size(t), 1e-6, $"{at}: {s} = {t}"); Close(Long("AB") / Long("AE"), Long("AD") / Long("AC"), 1e-7, at + ": the ratio of 1.3"); Close(Long("AB") * Long("AC"), Long("AD") * Long("AE"), 1e-7, at + ": 1.3"); Close(Long("DB") * Long("DB"), Long("DE") * Long("DA"), 1e-7, at + ": 1.5");
                    var letters = last.Reply.Model.Replace("mn", $"({Long("BE"):R})*({Long("EC"):R})").Replace("p", $"({Long("AE"):R})"); Close(Expr.Read(letters).Value, Long("AB") * Long("AC"), 1e-6, at + ": 1.6"); Is(p.Values.All(q => Math.Abs(q.x) < 5.5 && q.y > -3 && q.y < 4.4) && Long("ED") > 0.9 && Math.Min(Long("AB"), Long("AC")) > 1.5, at + ": the letters have room");
                }
                if (seed == 1) { foreach (var typed in new[] { "mn + p²", "p*p + n*m", "p(p + mn/p)" }) Is(last.Reply.Judge(typed).Is == Judged.Right, typed + " is right"); foreach (var typed in new[] { "p² + m*n*p", "(p + m)n" }) Is(last.Reply.Judge(typed).Is == Judged.Wrong, typed + " is wrong"); }
            }
            Is(seen.Count >= 15, $"only {seen.Count} different hangings");
        });
        yield return ("exam-euclid-last-rider: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-last-rider", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-last-rider: a wrong AD still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-euclid-last-rider", seed, "A length from the product", "71,5", "A length from a second pair of triangles", b => Exact.Num(Math.Sqrt(71.5 * (71.5 - NumbersList(b.Q("A length from the product").Ask)[2])), 2));
        });
        yield return ("exam-euclid-equal-sides: every angle and length is right when it is measured on the plan", () =>
        {
            var seen = new HashSet<string>(); for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-euclid-equal-sides", seed); string at = $"seed {seed}"; Dictionary<string, (double x, double y, double radius)> p = null; (double x, double y) V(char k) => (p[$"{k}"].x, p[$"{k}"].y); double Size(string s) => EuclidBoard.Angle(V(s[0]), V(s[1]), V(s[2])); double Long(string s) => EuclidBoard.Length(V(s[0]), V(s[1])); double Cross(string s, string t) => (V(s[1]).x - V(s[0]).x) * (V(t[1]).y - V(t[0]).y) - (V(s[1]).y - V(s[0]).y) * (V(t[1]).x - V(t[0]).x);
                LabSlider Of(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Ends(LabSlider c) => new[] { c.Min, c.Value, c.Max }; Question apex = b.Q("The third angle of an isosceles triangle in terms of x"), middle = b.Q("An angle between parallel lines in terms of x"), wall = b.Q("A length from all the proofs"); double Put(Question q, double x) => Expr.Read(q.Reply.Model.Replace("°", "").Replace("2x", $"2*({x:R})")).Value;
                Is(b.E.Readings.Skip(1).All(r => r.Value() == "?"), at + ": the sizes stay hidden");
                // Figure 1: what the proof says, for every place of the counter.
                foreach (double v in Ends(Of("m"))) { b.Set("m", v).Wait(0.04); p = Pins(b); Close(Long("OK"), Long("OL"), 1e-9, at + ": radii"); Close(Size("OMK"), 90, 1e-7, at + ": OM is perpendicular to KL"); Close(Size("KML"), 180, 1e-4, at + ": M on KL"); Close(Long("KM"), Long("ML"), 1e-9, at + ": KM = ML"); }
                // Figure 2: only the parallelogram and the circle through A, B and C count as given. Measure the rest, for every place of C.
                wall.Show(); var given = NumbersList(wall.Ask).Take(2).ToArray(); seen.Add(wall.Ask); foreach (double v in new[] { Of("c").Min, Of("c").Max, 0 })
                {
                    b.Set("c", v).Wait(0.04); p = Pins(b); double x = Size("ABC"); Close(Cross("AB", "DC"), 0, 1e-7, at + ": AB is parallel to DC"); Close(Cross("AD", "BC"), 0, 1e-7, at + ": AD is parallel to BC"); var c = EuclidBoard.Through(V('A'), V('B'), V('C')); Close(EuclidBoard.Length((c.x, c.y), V('E')), c.r, 1e-7, at + ": E is on the circle"); Close(Size("DEC"), 180, 1e-4, at + ": E between D and C");
                    Close(Size("ADE"), x, 1e-6, at + ": the angle at D"); Close(Size("AED"), x, 1e-6, at + ": the angle at E"); Close(Long("AD"), Long("AE"), 1e-7, at + ": 1.2"); Close(Size("DAE"), Put(apex, x), 1e-6, at + ": 1.3"); Close(Size("BAC"), 90 - x, 1e-6, at + ": BAC"); Close(Size("EAC"), Put(middle, x), 1e-6, at + ": 1.4"); Is(Size("EAC") > 13, at + ": EAC is large enough to see");
                    Close(Size("ACT"), 180, 1e-4, at + ": C on AT"); Close(Size("ATB"), x, 1e-6, at + ": ATB"); Close(Size("ANG"), 90 + x, 1e-6, at + ": ANG"); Close(Long("AN"), Long("NB"), 1e-9, at + ": N"); Close(Size("BGT"), 180, 1e-4, at + ": G on BT"); Close(Size("ACB"), 90, 1e-6, at + ": ACB"); Close(EuclidBoard.Length((c.x, c.y), V('N')), 0, 1e-7, at + ": N is the centre"); Close(Size("ABT"), 90, 1e-6, at + ": BT is a tangent"); Close(Cross("NG", "AT"), 0, 1e-7, at + ": NG is parallel to AT"); Close(Long("BG"), Long("GT"), 1e-7, at + ": 1.5");
                    Is(p.Where(q => "ABCDETNG".Contains(q.Key)).All(q => Math.Abs(q.Value.x) < 5.5 && q.Value.y < 4.6) && Long("CT") > 0.5, at + ": the letters have room");
                }
                double one = given[0] / Long("NG"); Close(one * Long("BG"), given[1], 1e-6, at + ": BG"); Close(one * Long("AE"), Expr.Read(wall.Reply.Model).Value, 1e-6, at + ": AE"); Is(wall.Reply.Judge(Exact.Fixed(one * Long("AE"), 2)).Is == Judged.Right, at + ": two decimals are right");
                Is(b.E.Scene.Signs.All(s => !s.Visible || !s.Text.EndsWith(" m") || given.Any(v => s.Text == Exact.Num(v) + " m")), at + ": no length in the scene gives the answer");
                if (seed == 1) { foreach (var typed in new[] { "180 - 2x", "-2x + 180°", "180° - x - x" }) Is(apex.Reply.Judge(typed).Is == Judged.Right, typed + " is right"); foreach (var typed in new[] { "2x - 90", "x - (90° - x)", "-90 + 2x" }) Is(middle.Reply.Judge(typed).Is == Judged.Right, typed + " is right"); }
            }
            Is(seen.Count >= 8, $"only {seen.Count} different lodges");
        });
        yield return ("exam-euclid-equal-sides: the names stay apart for 60 seeds", () =>
        {
            for (int seed = 1; seed <= 60; seed++) { var b = new Bench("exam-euclid-equal-sides", seed); foreach (var q in b.E.Questions) { q.Show(); NamesApart(b.E, $"seed {seed} after Show for {q.Number}"); Bench.Answer(q); q.Prove(); NamesApart(b.E, $"seed {seed} after Prove for {q.Number}"); } }
        });
        yield return ("exam-euclid-equal-sides: a wrong angle DAE still earns the marks that follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++) AlgebraFollows("exam-euclid-equal-sides", seed, "The third angle of an isosceles triangle in terms of x", "180° - 3x", "An angle between parallel lines in terms of x", b => "3x - 90°");
        });
    }
}
