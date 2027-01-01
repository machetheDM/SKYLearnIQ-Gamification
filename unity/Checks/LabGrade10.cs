using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10()
    {
        yield return ("grade 10 shelf: every item exists, stands under a topic of the Grade 10 ATP, and Mathematics stays on Grade 12", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var kv in Grades.AlsoGrade10)
            {
                Is(all.Any(e => e.Id == kv.Key), "the Grade 10 shelf names " + kv.Key + ", which exists");
                Is(Grades.Grade10Topics.Contains(kv.Value), kv.Key + ": the topic " + kv.Value + " is in the Grade 10 ATP");
            }
            Is(Grades.Grade10Topics.Distinct().Count() == Grades.Grade10Topics.Length, "each Grade 10 topic is named once");
            foreach (var e in all)
            {
                var g = Grades.Of(e);
                Is(g.Length > 0 && g.Distinct().Count() == g.Length, e.Id + ": its grades are listed once each");
                if (e.Subject == "Mathematics") Is(g.SequenceEqual(new[] { 12 }), e.Id + " is Grade 12 only");
                if (e is IGrade10) Is(Grades.Grade10Topics.Contains(e.Topic) && !Grades.AlsoGrade10.ContainsKey(e.Id) && !(e is IGrade11), e.Id + ": a Grade 10 item has a Grade 10 topic");
                if (Grades.On(e, 10)) Is(Grades.Grade10Topics.Contains(Grades.TopicIn(e, 10)), e.Id + ": its Grade 10 topic is in the ATP");
                if (!(e is IGrade10) && !(e is IGrade11)) Is(Grades.On(e, 12) && Grades.TopicIn(e, 12) == e.Topic, e.Id + ": a Grade 12 item keeps its own topic on Grade 12");
            }
            Is(Grades.On(all.First(e => e.Id == "mole-road-map"), 10) && Grades.On(all.First(e => e.Id == "mole-road-map"), 11), "an item can stand on the Grade 10 and the Grade 11 shelf");
            Is(all.Count(e => Grades.On(e, 10)) >= 7, "the shelf has the items already in the lab");
        });
        yield return ("trolley-recreate-graph: x, v and a of one motion agree, each free setting has one answer, and a careful learner gets full marks", () =>
        {
            foreach (var s in RecreateTrolleyGraph.All())
            {
                var p = new RecreateTrolleyGraph.Setup(s);
                for (int i = 1; i <= 10; i++) { double t = i * 0.5, h = 1e-4; Is(Math.Abs((p.X(t + h) - p.X(t - h)) / (2 * h) - p.V(t)) < 1e-6 && Math.Abs((p.V(t + h) - p.V(t - h)) / (2 * h) - p.A) < 1e-6, "v is the gradient of x, and a of v"); }
                foreach (var kind in new[] { RecreateTrolleyGraph.XT, RecreateTrolleyGraph.VT, RecreateTrolleyGraph.AT })
                {
                    Is(p.Curve(kind).All(c => kind == 0 ? c.y > -1.5 && c.y < 4.6 : kind == 1 ? c.y > -0.6 && c.y < 1.5 : c.y > -0.15 && c.y < 0.25), "the graph fits the axes");
                    for (int k = 0; k < RecreateTrolleyGraph.Count; k++)
                    {
                        if (kind == RecreateTrolleyGraph.AT && k == RecreateTrolleyGraph.Begin) continue;
                        Is(Enumerable.Range(0, 3).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateTrolleyGraph.Setup(o).Same(p, kind); }) == 1, $"setting {k} alone has one answer on graph {kind}");
                    }
                }
            }
            Is(Enumerable.Range(0, 5).All(m => RecreateTrolleyGraph.All().Any(s => new RecreateTrolleyGraph.Setup(s).Motion == m)), "every description of motion is the right one for some setting");
            string[] ids = { "start", "runway" };
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("trolley-recreate-graph", seed); var e = (RecreateTrolleyGraph)b.E;
                for (int round = 0; round < 8; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateTrolleyGraph.Count).Where(i => e.Free[i]).ToArray();
                    Is(free.Length > 0, "every graph has something to set");
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % 3]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.Length > 20 && !e.Message.Contains("Tilted") && !e.Message.Contains("Pushed"), e.Message);
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    var p = new RecreateTrolleyGraph.Setup(t);
                    b.Pick("reading", RecreateTrolleyGraph.GraphReadings[(RecreateTrolleyGraph.ReadingOf(e.KindNow) + 1) % 5]).Pick("motion", RecreateTrolleyGraph.Motions[p.Motion]); b.E.Record(); Is(!e.Message.StartsWith("Recorded"), e.Message);
                    b.Pick("reading", RecreateTrolleyGraph.GraphReadings[RecreateTrolleyGraph.ReadingOf(e.KindNow)]).Pick("motion", RecreateTrolleyGraph.Motions[(p.Motion + 1) % 5]); b.E.Record(); Is(!e.Message.StartsWith("Recorded"), e.Message);
                    b.Pick("motion", RecreateTrolleyGraph.Motions[p.Motion]).Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("trolley-recreate-graph", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("motion-two-vehicles: the equations of motion agree with the moving cars, every problem has five steps, and the numbers are sound", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("motion-two-vehicles", seed); var e = (MotionTwoVehicles)b.E;
                foreach (var name in MotionTwoVehicles.Problems)
                {
                    b.Pick("problem", name); var st = e.Steps(); Is(st.Length == 5 && st.All(x => x.rule != "" && x.work != ""), name + ": five steps");
                    b.Press("go").Wait(7); b.Record();
                    if (e.Problem == MotionTwoVehicles.CatchUp) Is(Math.Abs(e.XA(e.CatchTime) - e.XB(e.CatchTime)) < 1e-6 && e.CatchTime > 0, "B catches A at the time of step 4");
                    if (e.Problem == MotionTwoVehicles.Stop)
                    {
                        double tStop = 0.0; while (e.XA(tStop + 0.001) > e.XA(tStop)) tStop += 0.001;
                        Is(Math.Abs(e.XA(tStop) - e.StopDistance) < 0.05, $"the car stops after {e.StopDistance} m: {e.XA(tStop)}");
                        Is(Math.Abs(e.StopDistance - e.Questions.First(q => q.Concept == "Stopping distance").Answer()) < 1e-9, "the question and the scene agree");
                    }
                    if (e.Problem == MotionTwoVehicles.Ahead) Is(e.Gap >= 2, "the two cars are clearly apart");
                    for (int i = 0; i < 5; i++) b.Press("step"); Is(e.Steps().Length == 5, "all steps shown");
                    b.Press("again");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code} {sl.Value()} vs {a}"); }
            }
        });
        yield return ("water-of-crystallisation: heating to constant mass gives x = 5, stopping early gives less, and the numbers are sound", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("water-of-crystallisation", seed); var e = (WaterOfCrystallisation)b.E;
                b.Press("weigh").Record(); b.Press("add").Press("weigh").Record();
                var rows = e.Table.Rows; double mDish = rows[0][2].Number, mFull = rows[1][2].Number;
                double last = mFull, early = double.NaN;
                for (int i = 0; i < 12; i++)
                {
                    b.Press("heat").Until(() => e.Readings.Count() > 0 && e.Heated >= i + 1 && e.Message.StartsWith("The dish has cooled")); b.Press("weigh").Record();
                    double m = e.Table.Rows.Last()[2].Number; Is(m <= last + 0.011, "the mass never goes up"); if (i == 1) early = m;
                    if (Math.Abs(m - last) <= 0.01 && i > 2) { last = m; break; } last = m;
                }
                double nWater = (mFull - last) / 18, nSalt = (last - mDish) / 160;
                Is(Math.Abs(nWater / nSalt - 5) < 0.35, $"x from constant mass is near 5: {nWater / nSalt}");
                double xEarly = ((mFull - early) / 18) / ((early - mDish) / 160); Is(xEarly < nWater / nSalt - 0.3, $"stopping after 2 min gives a smaller x: {xEarly}");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("wave-reader: v = fλ on each rope, the wavelength on the grid is v/f, pulses add while they overlap and pass unchanged", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("wave-reader", seed); var e = (WaveReader)b.E;
                foreach (var rope in WaveReader.Ropes)
                    foreach (var f in new[] { "0,5", "1", "2" })
                    {
                        b.Pick("rope", rope); var fs = e.Controls.OfType<LabSlider>().First(c => c.Id == "freq"); fs.Value = double.Parse(f.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                        b.Press("restart").Wait(6.5); b.Press("pause");
                        double t = e.Time, lam = e.Wavelength; Is(Math.Abs(lam * e.Frequency - e.Speed) < 1e-9, "v = fλ");
                        Is(Math.Abs(e.Y(1.0, t) - e.Y(1.0 + lam, t)) < 1e-9 || 1.0 + lam > e.Speed * t, "the wave repeats after one wavelength");
                        Is(Math.Abs(e.Y(0.5, t) - e.Y(0.5, t + e.Period)) < 1e-9, "each point repeats after one period");
                        b.Record(); b.Press("pause");
                    }
                Is(e.Table.Rows.Count == 6, "six waves recorded");
                foreach (var row in e.Table.Rows) Is(Math.Abs(row[5].Number - (row[0].Text.Contains("1 m") ? 1 : 2)) < 0.06, "v stays the same for one rope");
                b.Pick("mode", WaveReader.Modes[1]);
                foreach (var side in WaveReader.Sides)
                {
                    b.Pick("side", side); b.Press("send");
                    double meet = (WaveReader.Length / 2 + 0.5) / e.Speed; b.Wait(meet - 0.01);
                    double peak = e.Y(WaveReader.Length / 2, meet); double a1 = e.Controls.OfType<LabSlider>().First(c => c.Id == "amp").Value, a2 = e.Controls.OfType<LabSlider>().First(c => c.Id == "amp2").Value;
                    Is(Math.Abs(peak - (side == WaveReader.Sides[0] ? a1 + a2 : a1 - a2)) < 1e-9, $"superposition at the middle: {peak}");
                    Is(e.Overlap, "they overlap at the middle");
                    double later = meet + 1.5 / e.Speed; double c1 = -0.5 + e.Speed * later; Is(Math.Abs(e.Y(c1, later) - a1) < 1e-9, "the left pulse moves on unchanged");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("speed-of-sound: the gradient of 2d against t is the speed of sound, and the numbers are sound", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("speed-of-sound", seed); var e = (SpeedOfSound)b.E; var d = e.Controls.OfType<LabSlider>().First(c => c.Id == "distance");
                b.E.Record(); Is(e.Table.Rows.Count == 0, "nothing to record before a clap");
                foreach (var m in new[] { 50.0, 75, 100, 125, 150, 175, 200 }) { d.Value = m; b.Press("clap").Until(() => !double.IsNaN(e.Timed)); b.Record(); }
                var pts = e.Table.Rows.Select(r => (r[2].Number, r[1].Number)).ToList(); var (grad, _) = Graph.BestFit(pts);
                Is(Math.Abs(grad - e.Speed) < 0.12 * e.Speed, $"gradient {grad} near {e.Speed}");
                Is(e.Speed > 335 && e.Speed < 352, "a speed of sound for a South African day");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("circuit-chain-10: every step has one right answer and help for the others, the chain agrees with the circuit, and predictions follow", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("circuit-chain-10", seed); var e = (CircuitChain10)b.E;
                foreach (var kind in CircuitChain10.Kinds)
                {
                    b.Pick("kind", kind);
                    Is(Math.Abs(e.I * e.RTotal - e.Emf) < 1e-9 && Math.Abs(e.V1 + e.Vp - e.Emf) < 1e-9 && Math.Abs(e.Vp / e.R2 + e.I3 - e.I) < 1e-9, "the readings agree: Kirchhoff's rules");
                    while (!e.Solved)
                    {
                        var m = e.Steps[e.Done]; Is(m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": the choices differ: " + string.Join(" | ", m.Options));
                        var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                        for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                        c.Index = m.Right; b.Press("check");
                    }
                    if (e.KindNow == 0) b.Record();
                    b.Press("new");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("energy-track: Ep + Ek stays the same, the speed doesn't depend on the mass, and the cart passes C only with enough energy", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("energy-track", seed); var e = (EnergyTrack)b.E;
                var hs = e.Controls.OfType<LabSlider>().First(c => c.Id == "height"); var ps = e.Controls.OfType<LabSlider>().First(c => c.Id == "push");
                foreach (var h in new[] { 6.0, 10, 14, 20 })
                    foreach (var v0 in new[] { 0.0, 4, 8 })
                    {
                        hs.Value = h; ps.Value = v0; double vB2 = e.Speed(EnergyTrack.At[1]);
                        b.Pick("mass", EnergyTrack.Masses[1]); Is(Math.Abs(e.Speed(EnergyTrack.At[1]) - vB2) < 1e-9, "the speed at B doesn't depend on the mass");
                        b.Pick("mass", EnergyTrack.Masses[0]);
                        Is(Math.Abs(vB2 - Math.Sqrt(v0 * v0 + 2 * 9.8 * h)) < 1e-9, "v at B from energy conservation");
                        b.Press("go"); double far = 0; for (int k = 0; k < 900 && e.Running; k++) { b.Wait(0.05); far = Math.Max(far, e.X); }
                        Is((far >= EnergyTrack.At[3] - 0.01) == e.PassesC, $"h {h}, v {v0}: reached {far}, passes C {e.PassesC}");
                        if (e.Running) b.Press("stop");
                    }
                hs.Value = 20; ps.Value = 0;
                for (int i = 0; i < 4; i++) { e.Park(i); b.Record(); }
                var sums = e.Table.Rows.Select(r => r[6].Number).ToList(); Is(sums.Max() - sums.Min() <= 1, "Ep + Ek is the same at every point");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("heating-curve-reader: the flat parts sit at the melting and boiling points, Ek changes only on the sloping parts, and the numbers are sound", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("heating-curve-reader", seed); var e = (CurveReader)b.E;
                foreach (var s in CurveReader.Samples)
                {
                    b.Pick("sample", s.Name);
                    Is(Math.Abs(e.T(0) - s.From) < 1e-9 && Math.Abs(e.T(CurveReader.End) - s.To) < 1e-9, s.Name + ": starts and ends where it should");
                    double start = 0;
                    for (int i = 0; i < 5; i++)
                    {
                        double mid = start + CurveReader.Parts[i] / 2, a = e.T(start + 0.5), z = e.T(start + CurveReader.Parts[i] - 0.5);
                        if (i % 2 == 1) { double flat = i == 1 ? (s.Cooling ? s.Bp : s.Mp) : (s.Cooling ? s.Mp : s.Bp); Is(Math.Abs(a - flat) < 1e-9 && Math.Abs(z - flat) < 1e-9, s.Name + ": flat at the change"); Is(e.KineticAt(mid) == "stays the same", "Ek stays the same on a flat part"); }
                        else Is(s.Cooling ? z < a : z > a, s.Name + ": the temperature changes in one phase");
                        start += CurveReader.Parts[i];
                    }
                    var t = e.Controls.OfType<LabSlider>().First(c => c.Id == "time");
                    foreach (var m in new[] { 2.0, 9, 18, 30, 40 }) { t.Value = m; b.Wait(0.1); b.Record(); }
                }
                Is(e.Table.Rows.Count == 20, "five times for each substance");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("atom-builder: the boxes fill by Aufbau, Hund and Pauli, ions and isotopes count right, and the numbers are sound", () =>
        {
            Is(AtomBuilder.Notation(11) == "1s² 2s² 2p⁶ 3s¹" && AtomBuilder.Notation(20) == "1s² 2s² 2p⁶ 3s² 3p⁶ 4s²", "sp notation");
            var n = AtomBuilder.Boxes(7); Is(n[2][0] == 1 && n[3][0] == 1 && n[4][0] == 1 && n[2][1] == 0, "nitrogen: three single 2p electrons (Hund)");
            var o = AtomBuilder.Boxes(8); Is(o[2][0] == 1 && o[2][1] == 1 && o[3][1] == 0, "oxygen: one pair in 2p");
            for (int e = 0; e <= 20; e++) Is(AtomBuilder.Boxes(e).Sum(x => x[0] + x[1]) == e && AtomBuilder.Boxes(e).All(x => x[1] <= x[0]), "every electron is in a box, two at most");
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("atom-builder", seed); var e = (AtomBuilder)b.E; var z = e.Controls.OfType<LabSlider>().First(c => c.Id == "z");
                foreach (var zz in new[] { 1, 6, 8, 11, 12, 13, 17, 20 })
                {
                    z.Value = zz; if (AtomBuilder.UsualCharge(zz) != 0) b.Pick("charge", "The atom"); if (e.Placed < e.Electrons) b.Press("all"); Is(e.Electrons == zz && e.Placed == zz, "an atom is neutral"); b.Record();
                    if (AtomBuilder.UsualCharge(zz) != 0) { b.Pick("charge", "Its usual ion"); if (e.Placed < e.Electrons) b.Press("all"); Is(e.Electrons == zz - AtomBuilder.UsualCharge(zz), "an ion"); b.Record(); }
                }
                z.Value = 17; b.Pick("charge", "Its usual ion"); if (e.Placed < e.Electrons) b.Press("all"); Is(AtomBuilder.Notation(e.Electrons) == AtomBuilder.Notation(18), "Cl⁻ has the electrons of argon");
                z.Value = 11; b.Pick("charge", "Its usual ion"); if (e.Placed < e.Electrons) b.Press("all"); Is(AtomBuilder.Notation(e.Electrons) == AtomBuilder.Notation(10), "Na⁺ has the electrons of neon");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept + " is positive"); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("periodic-trends: every trend goes the right way, each point has one right answer and help, and all nine trends record", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("periodic-trends", seed); var e = (PeriodicTrends)b.E;
                foreach (var prop in PeriodicTrends.Properties)
                    foreach (var row in PeriodicTrends.Rows)
                    {
                        b.Pick("prop", prop); b.Pick("row", row);
                        bool across = row == PeriodicTrends.Rows[0], radius = prop == PeriodicTrends.Properties[0];
                        Is(e.Grows == (across != radius), $"{prop} {row}: the right direction");
                        Is(e.Done == 0 && e.Steps.Count == 4, "a fresh explanation");
                        while (!e.Solved)
                        {
                            var m = e.Steps[e.Done]; Is(m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": the choices differ");
                            var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                            c.Index = m.Right; b.Press("check");
                        }
                        b.Record();
                    }
                Is(e.Table.Rows.Count == 9, "nine trends");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("touching-spheres: charge is conserved, the electrons counted and their direction agree, and every step has one right answer", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("touching-spheres", seed); var e = (TouchingSpheres)b.E;
                foreach (var kind in TouchingSpheres.Kinds)
                {
                    b.Pick("kind", kind);
                    Is(Math.Abs(2 * e.Q1 - e.QA - e.QB) < 1e-9 && e.Q1 == Math.Round(e.Q1), "A and B share the total equally, in whole nC");
                    if (e.KindNow == 2) Is(Math.Abs(2 * e.Q2 - e.Q1 - e.QC) < 1e-9 && e.Q2 == Math.Round(e.Q2), "B and C share");
                    Is(!e.Touched, "not touched yet"); b.Press("touch"); for (int k = 0; k < 200 && !e.Touched; k++) b.Wait(0.05); Is(e.Touched, "touched and separated");
                    while (!e.Solved)
                    {
                        var m = e.Steps[e.Done]; Is(m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": the choices differ: " + string.Join(" | ", m.Options));
                        var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                        for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                        c.Index = m.Right; b.Press("check");
                    }
                    var dir = e.Steps[3].Options[e.Steps[3].Right]; double before = e.KindNow == 0 ? e.QA : e.KindNow == 1 ? e.QB : e.QC, after = e.KindNow == 2 ? e.Q2 : e.Q1;
                    string who = e.KindNow == 0 ? "A" : e.KindNow == 1 ? "B" : "C";
                    Is(dir.StartsWith("From " + who) == (after > before), $"{kind}: {who} goes from {before} to {after}, and electrons move {dir}");
                    Is(Math.Abs(TouchingSpheres.Electrons(1) - 6.25e9) < 1, "1 nC is 6,25 × 10⁹ electrons");
                    b.Record(); b.Press("new");
                }
                Is(e.Table.Rows.Count == 3, "one of each kind");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("lewis-bonding: formulae cancel the charges, the pairs account for every valence electron, and every step has one right answer", () =>
        {
            foreach (var c in LewisBonding.Ionics) Is(c.M * LewisBonding.Valence[c.Metal] == c.X * (8 - LewisBonding.Valence[c.NonMetal]) && LewisBonding.Gcd(c.M, c.X) == 1, c.Formula + ": the charges cancel in the smallest ratio");
            Is(LewisBonding.Ionics.Any(c => c.Formula == "Al₂O₃") && LewisBonding.Ionics.Any(c => c.Formula == "MgCl₂") && LewisBonding.Ionics.Any(c => c.Formula == "K₂O") && LewisBonding.Ionics.Any(c => c.Formula == "AlN"), "the formulae read as a data book's");
            foreach (var c in LewisBonding.Covalents)
            {
                Is(c.Count * c.Order == LewisBonding.Needs(c.Centre) && c.Order == LewisBonding.Needs(c.Outer), c.Formula + ": every atom fills its outer level");
                Is(2 * LewisBonding.Lone(c) + c.Count * c.Order == LewisBonding.Valence[c.Centre] && 2 * LewisBonding.OuterLone(c) + c.Order == LewisBonding.Valence[c.Outer], c.Formula + ": every valence electron is in a pair");
            }
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("lewis-bonding", seed); var e = (LewisBonding)b.E;
                foreach (var kind in LewisBonding.Kinds)
                {
                    b.Pick("kind", kind);
                    var names = e.KindNow == 0 ? LewisBonding.Ionics.Select(c => c.Formula).ToArray() : LewisBonding.Covalents.Select(c => c.Formula).ToArray();
                    foreach (var n in names)
                    {
                        b.Pick(e.KindNow == 0 ? "ionic" : "covalent", n); Is(e.Done == 0 && e.Steps.Count == 5, n + ": a fresh diagram");
                        while (!e.Solved)
                        {
                            var m = e.Steps[e.Done]; Is(m.Options.Length >= 2 && m.Options.Distinct().Count() == m.Options.Length, n + " " + m.Ask + ": the choices differ: " + string.Join(" | ", m.Options));
                            var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                            c.Index = m.Right; b.Press("check");
                        }
                        b.Wait(0.1); b.Record();
                    }
                }
                Is(e.Table.Rows.Count == LewisBonding.Ionics.Length + LewisBonding.Covalents.Length, "every compound records once");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("equation-balancer: the right numbers balance every element and the mass, in the smallest ratio, and wrong numbers are named", () =>
        {
            foreach (var q in EquationBalancer.Equations)
            {
                var l = EquationBalancer.Count(q, q.Right, true); var r = EquationBalancer.Count(q, q.Right, false);
                Is(EquationBalancer.Elements(q).All(el => l[el] == r[el]), q.Name + ": every element balances");
                Is(Math.Abs(EquationBalancer.Mass(q, q.Right, true) - EquationBalancer.Mass(q, q.Right, false)) < 1e-9, q.Name + ": the mass is the same on both sides");
                Is(q.Right.Aggregate((a, b) => { while (b != 0) { var t = a % b; a = b; b = t; } return a; }) == 1, q.Name + ": the smallest whole numbers");
            }
            Is(EquationBalancer.Written(EquationBalancer.Equations[6], EquationBalancer.Equations[6].Right) == "C₃H₈ + 5O₂ → 3CO₂ + 4H₂O", "propane reads as on a paper");
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("equation-balancer", seed); var e = (EquationBalancer)b.E;
                for (int i = 0; i < EquationBalancer.Equations.Length; i++)
                {
                    var q = EquationBalancer.Equations[i]; b.Pick("equation", q.Name);
                    var sliders = Enumerable.Range(0, q.S.Length).Select(j => e.Controls.OfType<LabSlider>().First(c => c.Id == "k" + j)).ToArray();
                    if (q.Right.Any(x => x != 1)) { b.Press("check"); Is(!e.Balanced && e.Message.Contains("doesn't balance"), q.Name + ": all ones don't balance, and the element is named"); }
                    for (int j = 0; j < q.S.Length; j++) sliders[j].Value = 2 * q.Right[j];
                    b.Press("check"); Is(!e.Balanced && e.Message.Contains("smallest"), q.Name + ": doubled numbers are not the smallest");
                    for (int j = 0; j < q.S.Length; j++) sliders[j].Value = q.Right[j];
                    b.Press("check"); Is(e.Balanced, q.Name + ": balanced"); b.Record();
                    Is(Math.Abs(e.Table.Rows.Last()[1].Number - e.Table.Rows.Last()[2].Number) < 1e-9, q.Name + ": the same mass recorded on both sides");
                }
                Is(e.Table.Rows.Count == EquationBalancer.Equations.Length, "every equation records once");
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("em-spectrum: the regions run in order, E = hc/λ, a photon's energy takes four steps, and every use has its radiation", () =>
        {
            Is(EmSpectrum.Region(500e-9) == 3 && EmSpectrum.Region(250e-9) == 4 && EmSpectrum.Region(1e-5) == 2 && EmSpectrum.Region(0.1) == 1 && EmSpectrum.Region(100) == 0 && EmSpectrum.Region(1e-10) == 5 && EmSpectrum.Region(1e-13) == 6, "the regions");
            Is(Math.Abs(EmSpectrum.Energy(500e-9) - 3.978e-19) < 1e-21, "E for 500 nm");
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("em-spectrum", seed); var e = (EmSpectrum)b.E; var s = e.Controls.OfType<LabSlider>().First(c => c.Id == "log");
                foreach (var v in new[] { 2.0, -1.5, -4.5, -6.3, -7.5, -10, -12 }) { s.Value = v; b.Wait(0.05); b.Record(); }
                Is(e.Table.Rows.Select(r => r[0].Text).Distinct().Count() == 7, "one of each region, explored");
                foreach (var kind in EmSpectrum.Kinds.Skip(1))
                    for (int round = 0; round < 3; round++)
                    {
                        if (round == 0) b.Pick("kind", kind); else b.Press("new");
                        Is(e.Steps.Count == (e.KindNow == 1 ? 4 : 5) && e.Done == 0, kind + ": fresh steps");
                        while (!e.Solved)
                        {
                            var m = e.Steps[e.Done]; Is(m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": the choices differ: " + string.Join(" | ", m.Options));
                            var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                            c.Index = m.Right; b.Press("check");
                        }
                        if (e.KindNow == 1) { Is(e.Steps[3].Options[e.Steps[3].Right] == EmSpectrum.Regions[EmSpectrum.Region(e.Nm * 1e-9)], "the region of the problem"); b.Record(); }
                    }
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("vectors-in-line: the resultant is the sum with signs, the distance adds sizes, and every step has one right answer", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("vectors-in-line", seed); var e = (VectorsInLine)b.E;
                foreach (var kind in VectorsInLine.Kinds)
                    for (int round = 0; round < 3; round++)
                    {
                        if (round == 0) b.Pick("kind", kind); else b.Press("new");
                        Is(e.Resultant != 0 && e.Parts.Any(p => p > 0) && e.Parts.Any(p => p < 0) && (e.KindNow == 0 || e.Parts.Count == 2), kind + ": vectors both ways");
                        Is(Math.Abs(e.Distance - e.Parts.Sum(Math.Abs)) < 1e-9 && e.Distance > Math.Abs(e.Resultant), "distance is more than the displacement");
                        while (!e.Solved)
                        {
                            var m = e.Steps[e.Done]; Is(m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": the choices differ: " + string.Join(" | ", m.Options));
                            var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong choice gets help"); }
                            c.Index = m.Right; b.Press("check");
                        }
                        var last = e.Steps.Last(); string dir = last.Options[last.Right];
                        Is(dir.Contains(Quest.Text.Num(Math.Abs(e.Resultant))) && dir.EndsWith(e.KindNow == 0 ? (e.Resultant > 0 ? "right" : "left") : (e.Resultant > 0 ? "east" : "west")), "the direction follows the sign: " + dir);
                        b.Record();
                    }
                Is(b.AnswerAll() == b.E.Total, "full marks");
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept + " is positive"); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("definitions-drill-10: every definition is a Grade 10 topic with a blank for each gap, and both papers can be finished", () =>
        {
            foreach (var d in DefinitionsDrill10.All)
            {
                Is(Grades.Grade10Topics.Contains(d.Topic), d.Term + ": a Grade 10 topic");
                Is(d.Text.Split('{').Length - 1 == d.Blanks.Length, d.Term + ": one blank for each gap");
                foreach (var bl in d.Blanks) Is(bl.Wrong.Length >= 2 && bl.Wrong.All(w => w.help != "" && w.text != bl.Right), d.Term + ": wrong words with help");
            }
            Is(DefinitionsDrill10.All.Select(d => d.Term).Distinct().Count() == DefinitionsDrill10.All.Length, "each term once");
            Is(DefinitionsDrill10.All.Count(d => d.Paper == 1) >= 10 && DefinitionsDrill10.All.Count(d => d.Paper == 2) >= 10, "both papers");
            for (int seed = 1; seed <= 3; seed++)
                foreach (var paper in DefinitionsDrill10.Papers.Skip(1))
                {
                    var b = new Bench("definitions-drill-10", seed); var e = (DefinitionsDrill10)b.E; b.Pick("paper", paper);
                    var seen = new HashSet<string>();
                    for (int n = 0; n < DefinitionsDrill10.All.Length; n++)
                    {
                        var d = e.Now; Is(paper.StartsWith("Paper " + d.Paper), d.Term + ": the paper chosen"); seen.Add(d.Term);
                        foreach (var m in e.Steps.ToList())
                        {
                            for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{d.Term} {j}");
                            b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                        }
                        Is(e.Solved && !e.Shown().Contains("___"), d.Term + ": complete");
                        b.Press("next");
                    }
                    Is(seen.Count == DefinitionsDrill10.All.Count(x => paper.StartsWith("Paper " + x.Paper)), "every definition of the paper comes up");
                }
            for (int seed = 1; seed <= 5; seed++) { var b = new Bench("definitions-drill-10", seed); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("classify-matter: two of each kind come up, a wrong kind gets help, and every substance can be sorted and recorded", () =>
        {
            Is(Enumerable.Range(0, 4).All(k => ClassifyMatter.Items.Count(i => i.kind == k) >= 4), "at least four of each kind");
            Is(ClassifyMatter.Items.Select(i => i.name).Distinct().Count() == ClassifyMatter.Items.Length, "each substance once");
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("classify-matter", seed); var e = (ClassifyMatter)b.E;
                for (int round = 0; round < 3; round++)
                {
                    if (round > 0) b.Press("new");
                    Is(e.Steps.Count == 8 && Enumerable.Range(0, 4).All(k => e.Steps.Count(m => m.Right == k) == 2), "two of each kind");
                    while (!e.Solved)
                    {
                        var m = e.Steps[e.Done]; var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "pick");
                        for (int i = 0; i < 4; i++) if (i != m.Right) { c.Index = i; b.Press("check"); Is(e.Done == e.Steps.IndexOf(m) && m.Help[i] != "", m.Ask + ": a wrong kind gets help"); }
                        c.Index = m.Right; b.Press("check"); b.Wait(0.05);
                    }
                }
                Is(e.Table.Rows.Count >= 16 && e.Table.Rows.All(r => ClassifyMatter.Classes[ClassifyMatter.Items.First(i => i.name == r[0].Text).kind] == r[1].Text), "the sorted substances are recorded with their kinds");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
