using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade11()
    {
        yield return ("grade 11 shelf: every item exists, stands under a topic of the Grade 11 ATP, and Mathematics stays on Grade 12", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var kv in Grades.AlsoGrade11)
            {
                Is(all.Any(e => e.Id == kv.Key), "the Grade 11 shelf names " + kv.Key + ", which exists");
                Is(Grades.Grade11Topics.Contains(kv.Value), kv.Key + ": the topic " + kv.Value + " is in the Grade 11 ATP");
            }
            foreach (var e in all)
            {
                var g = Grades.Of(e);
                if (e.Subject == "Mathematics") Is(g.SequenceEqual(new[] { 12 }), e.Id + " is Grade 12 only");
                if (e is IGrade11) Is(Grades.Grade11Topics.Contains(e.Topic) && !Grades.AlsoGrade11.ContainsKey(e.Id), e.Id + ": a Grade 11 item has a Grade 11 topic");
                if (Grades.On(e, 11)) Is(Grades.Grade11Topics.Contains(Grades.TopicIn(e, 11)), e.Id + ": its Grade 11 topic is in the ATP");
                else Is(Grades.TopicIn(e, 12) == e.Topic, e.Id + ": the Grade 12 topic is its own");
            }
            Is(all.Count(e => Grades.On(e, 11)) >= 40, "the shelf has the items already in the lab");
        });
        yield return ("free-body-diagrams: the right diagram of every situation earns full marks, and the sizes follow the physics", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
                for (int i = 0; i < FreeBodyDiagrams.Order.Length; i++)
                {
                    var b = new Bench("free-body-diagrams", seed); var e = (FreeBodyDiagrams)b.E;
                    b.Pick("situation", b.E.Controls.OfType<LabChoice>().First(c => c.Id == "situation").Options[i]);
                    var s = e.Now; Is(s.Sizes.Length == s.Forces.Length && s.Sizes.All(x => x > 0), s.Name + ": every force has a size");
                    foreach (var (n, w) in s.Forces) b.Pick("force", FreeBodyDiagrams.Names[n]).Pick("way", FreeBodyDiagrams.Ways[w]).Press("add");
                    Is(e.Drawn.Count == s.Forces.Length, s.Name + ": " + e.Message);
                    b.Press("check").Wait(0.1); Is(e.Done && e.Message.StartsWith("Right: " + s.Forces.Length + "/" + s.Forces.Length), s.Name + ": " + e.Message);
                    b.Press("scale").Wait(0.1); Is(b.E.Scene.Signs.Any(x => x.Visible && x.Text.StartsWith("w = ")), s.Name + ": the sizes show to scale");
                    if (s.Name.Contains("Pulled at an angle")) Is(s.Sizes[1] < s.Sizes[0], "a rope at an angle makes N less than w");
                    if (s.Name.Contains("Pushed at an angle")) Is(s.Sizes[1] > s.Sizes[0], "a pole at an angle makes N more than w");
                    if (s.Name.Contains("Pulled up")) Is(s.Sizes[2] > s.Sizes[3] + s.Sizes[0] * 0.3, "the pull up the slope beats friction and the part of the weight");
                    b.Press("next"); Is(!e.Done && e.Drawn.Count == 0, "the next situation starts empty");
                }
        });
        yield return ("free-body-diagrams: each mistake of the marking guidelines gets its own help, and is marked as a memo does", () =>
        {
            var b = new Bench("free-body-diagrams", 3); var e = (FreeBodyDiagrams)b.E;
            const int W = FreeBodyDiagrams.W, N = FreeBodyDiagrams.N, F = FreeBodyDiagrams.F, A = FreeBodyDiagrams.A, T = FreeBodyDiagrams.T;
            void At(string id) => b.Pick("situation", b.E.Controls.OfType<LabChoice>().First(c => c.Id == "situation").Options[Array.IndexOf(FreeBodyDiagrams.Order, id)]);
            void Expect(string id, string code, int marks, params (int, int)[] d) { At(id); var m = e.Mark(d); Is(m.code == code && m.marks == marks, $"{id}: wanted {code} {marks}, got {m.code} {m.marks}: {m.help}"); }
            int up = FreeBodyDiagrams.Up, down = FreeBodyDiagrams.Down, left = FreeBodyDiagrams.Left, right = FreeBodyDiagrams.Right;
            Expect("pulled", "force-of-motion", 3, (W, down), (N, up), (A, right), (F, left), (FreeBodyDiagrams.Motion, right));
            Expect("pulled", "", 4, (W, down), (N, up), (T, right), (F, left));           // a rope's pull may be called T
            Expect("pulled", "missing-friction", 3, (W, down), (N, up), (A, right));
            Expect("smooth", "friction-on-smooth", 2, (W, down), (N, up), (A, right), (F, left));
            Expect("rest", "net-as-force", 1, (W, down), (N, up), (FreeBodyDiagrams.Net, up));
            Expect("hanging", "normal-without-surface", 1, (W, down), (T, up), (N, up));
            Expect("hanging", "string-is-tension", 0, (W, down), (A, up));
            Expect("table", "string-is-tension", 2, (W, down), (N, up), (A, right), (F, left));
            Expect("slope-rest", "normal-straight-up", 2, (W, down), (N, up), (F, FreeBodyDiagrams.UpSlope));
            Expect("slope-rest", "weight-not-down", 2, (W, FreeBodyDiagrams.Into), (N, FreeBodyDiagrams.Away), (F, FreeBodyDiagrams.UpSlope));
            Expect("slope-rest", "friction-direction", 2, (W, down), (N, FreeBodyDiagrams.Away), (F, FreeBodyDiagrams.DownSlope));
            Expect("angle-pull", "applied-direction", 3, (W, down), (N, up), (A, FreeBodyDiagrams.Below), (F, left));
            Expect("rest", "missing-normal", 1, (W, down));
            Expect("rest", "missing-weight", 1, (N, up));
            Expect("rest", "pull-without-rope", 1, (W, down), (N, up), (A, right));
            Expect("rest", "same-force-twice", 1, (W, down), (N, up), (W, down));
            At("rest"); b.Pick("way", "Up the slope").Press("add"); Is(e.Drawn.Count == 0 && e.Message.Contains("no slope"), "slope directions need a slope");
            b.Pick("force", "Weight w").Pick("way", "Up").Press("add").Press("check").Press("check"); Is(b.E.Controls.First(c => c.Id == "show").Visible(), "Show me comes after two tries");
            b.Press("show"); Is(e.Done && e.Drawn.Count == 2, "Show me draws the diagram");
        });
        yield return ("newton-joined-trainer: every system gives a sensible a and T, and the board and readings agree", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
                foreach (var sys in NewtonJoined.Systems)
                {
                    var b = new Bench("newton-joined-trainer", seed); var e = (NewtonJoined)b.E; b.Pick("system", sys);
                    Is(e.A > 0.8 && e.A < 6 && e.T > 0, $"{sys}: a = {e.A}, T = {e.T}");
                    b.Press("go").Wait(2); Is(b.Read("Acceleration") == Quest.Text.Num(e.A, 2) + " m·s⁻²", "the reading is the acceleration");
                    for (int i = 0; i < 5; i++) b.Press("step"); b.Wait(0.1);
                    var lines = b.E.Scene.Signs.Where(x => x.Visible && x.Text.Contains("m·s⁻²")).Select(x => x.Text).ToList();
                    Is(lines.Any(l => l.Contains(Quest.Text.Num(e.A, 2) + " m·s⁻²")), sys + ": the board gives a: " + string.Join(" / ", lines));
                    b.Record(); Is(b.E.Table.Rows.Count == 1, "one row");
                }
        });
        yield return ("newton-joined-trainer: the gaps have one right option each, and every slip gives another answer", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("newton-joined-trainer", seed);
                foreach (var q in b.E.Questions)
                {
                    if (q.Gaps != null) foreach (var g in q.Gaps.All) Is(g.Options.Distinct().Count() == g.Options.Length, $"{q.Concept}: the options of a gap differ: {string.Join(" / ", g.Options)}");
                    if (q.IsNumber) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > Math.Abs(a) * 0.05, $"{q.Concept}: {sl.Code}"); }
                }
                Is(b.AnswerAll() == b.E.Total, "right answers earn every mark");
            }
        });
        yield return ("newton-recreate-graph: a = (F − f)/m, straight only with a constant mass, and each setting alone has one answer", () =>
        {
            foreach (var s in RecreateNewtonGraph.All())
            {
                var p = new RecreateNewtonGraph.Setup(s);
                Is(p.A(0.05) == 0 || p.F0 == 0, "no motion until the pull beats friction");
                double a1 = p.A(0.4), a2 = p.A(0.5), a3 = p.A(0.6); bool straight = Math.Abs((a3 - a2) - (a2 - a1)) < 1e-9;
                Is(straight == (s[RecreateNewtonGraph.Pieces] == 0), "the line is straight only when the pieces come from the trolley");
                Is(p.Curve().Max(x => x.y) < 1.3, "the graph fits the axes");
                for (int k = 0; k < RecreateNewtonGraph.Count; k++)
                    Is(Enumerable.Range(0, k == 0 ? 3 : 2).Count(v => { var o = (int[])s.Clone(); o[k] = v; return new RecreateNewtonGraph.Setup(o).Same(p); }) == 1, $"setting {k} alone has one answer");
            }
            string[] ids = { "mass", "runway", "pieces" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("newton-recreate-graph", seed); var e = (RecreateNewtonGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateNewtonGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % C(w).Options.Length]).Press("draw").Until(() => !e.Running); Is(!e.Matched && (e.Message.EndsWith("?") || e.Message.Contains("1/m") || e.Message.Contains("stay the same")), e.Message);
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    b.Pick("gradient", "The mass of the system").Pick("crossing", "Friction that the runway doesn't make up for"); b.E.Record(); Is(e.Message.StartsWith("a = F/m"), e.Message);
                    b.Pick("gradient", "1/m: one over the mass of the system").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("newton-recreate-graph", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("mole-road-map: every problem of every kind can be walked, every other road is refused with help, and the answers are sound", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
                foreach (var kind in MoleRoadMap.Kinds)
                    for (int round = 0; round < 6; round++)
                    {
                        var b = new Bench("mole-road-map", seed * 10 + round); var e = (MoleRoadMap)b.E; if (round == 0 || true) b.Pick("kind", kind);
                        var p = e.Now; Is(p.Answer > 0 && !double.IsInfinity(p.Answer), p.Story);
                        if (p.Unit == "%") Is(p.Answer > 50 && p.Answer < 100, p.Story + ": " + p.Answer);
                        var order = p.Steps.Select(x => x.road).ToList(); if (p.Free == 2 && round % 2 == 1) { var t = order[0]; order[0] = order[1]; order[1] = t; }
                        foreach (var want in order)
                        {
                            foreach (var other in Enumerable.Range(0, MoleRoadMap.Roads.Length).Where(r => !order.Skip(e.Done).Take(p.Free == 2 && e.Done < 2 ? 2 - e.Done : 1).Contains(r)))
                                Is(e.Check(other) != "", $"{p.Story}: road {other} at step {e.Done} must be refused");
                            b.Pick("road", MoleRoadMap.Roads[want]).Press("take"); 
                        }
                        Is(e.Solved && e.Message.StartsWith("Solved"), p.Story + ": " + e.Message);
                        if (kind == MoleRoadMap.Kinds[0]) Is(p.Steps.Count == 3, "three moves");
                        if (kind == MoleRoadMap.Kinds[1]) Is(p.Steps[2].line.Contains("limiting reagent"), "the limiting reagent is named");
                        if (kind == MoleRoadMap.Kinds[3]) Is(p.Steps.Count == 4 && p.Steps[3].line.Contains("% yield") && p.Steps[2].line.Contains("theoretical"), p.Story + ": yield from the theoretical mass");
                        if (kind == MoleRoadMap.Kinds[4]) Is(p.Formula && e.Message.Contains(p.Text) && p.Steps[0].road == MoleRoadMap.MtoN, p.Story + ": the formula is the answer");
                    }
            // every compound gives back its own formula, and the whole-number step comes only when the ratio needs it
            var found = new HashSet<string>(); bool times = false, straight = false;
            for (int seed = 1; seed <= 300 && found.Count < MoleRoadMap.Compounds.Length; seed++)
            {
                var b = new Bench("mole-road-map", seed); var e = (MoleRoadMap)b.E; b.Pick("kind", MoleRoadMap.Kinds[4]); var p = e.Now;
                var c = MoleRoadMap.Compounds.First(x => p.Story.Contains(x.masses ? (x.atoms[0].el == "Fe" ? "iron" : "magnesium") : "% " + x.atoms[0].el) && (x.masses || x.atoms.All(a => p.Story.Contains(a.el))) &&
                    (x.masses || !x.molecules || p.Story.Contains(Quest.Text.Num(x.atoms.Sum(a => a.count * MoleRoadMap.Elements[a.el]), 0) + " g")));
                int g = c.atoms.Select(a => a.count).Aggregate((u, v) => { while (v != 0) (u, v) = (v, u % v); return u; });
                string ef = MoleRoadMap.Write(c.atoms.Select(a => (a.el, a.count / g)));
                Is(p.Steps.Any(x => x.line.EndsWith("empirical formula is " + ef)), p.Story + ": empirical " + ef);
                if (c.molecules) Is(p.Text == MoleRoadMap.Write(c.atoms) && p.Steps.Last().road == MoleRoadMap.Molecular, p.Story + ": molecular formula"); else Is(p.Text == ef, p.Story);
                bool whole = c.atoms.Any(a => (a.count / g) % c.atoms.Min(m => m.count / g) != 0);
                Is(p.Steps.Any(x => x.road == MoleRoadMap.Whole) == whole, p.Story + ": the whole-number step only when needed");
                times |= whole; straight |= !whole; found.Add(MoleRoadMap.Write(c.atoms));
            }
            Is(found.Count == MoleRoadMap.Compounds.Length && times && straight, "every compound comes up: " + found.Count);
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("mole-road-map", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("coulomb-field-board: every kind can be worked step by step, every wrong choice gets help, and the numbers are sound", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
                foreach (var kind in CoulombFieldBoard.Kinds)
                    for (int round = 0; round < 4; round++)
                    {
                        var b = new Bench("coulomb-field-board", seed * 10 + round); var e = (CoulombFieldBoard)b.E; b.Pick("kind", kind);
                        var p = e.Now; Is(p != null && p.Net > 0 && !double.IsInfinity(p.Net), kind);
                        // the net is the vector sum of the two parts
                        var sum = p.Way[0] * p.Size[0] + p.Way[1] * p.Size[1]; Is(Math.Abs(sum.Length - p.Net) < 1e-9 * p.Net, p.Story);
                        Is(p.Steps.Count == 6, p.Story + ": six steps");
                        foreach (var st in p.Steps)
                        {
                            Is(st.Options.Distinct().Count() == st.Options.Length, p.Story + ": options differ: " + string.Join(" | ", st.Options));
                            for (int j = 0; j < st.Options.Length; j++) Is((e.Help(j) == "") == (j == st.Right), $"{p.Story}: step {e.Done}, choice {j}");
                            if (st.Size) Is(st.Options.Length >= 3, p.Story + ": at least two slips");
                            b.Pick("pick", st.Options[(st.Right + 1) % st.Options.Length]).Press("check");
                            b.Pick("pick", st.Options[st.Right]).Press("check");
                        }
                        Is(e.Solved && e.Message.StartsWith("Solved"), p.Story + ": " + e.Message);
                        Is(e.Message.Contains("wrong choice"), "the slips were counted");
                        if (kind.StartsWith("Force")) Is(p.Unit == "N", "force in N"); else Is(p.Unit == "N·C⁻¹", "field in N·C⁻¹");
                        if (kind.Contains("right angle")) Is(p.Steps[4].Right == 2, "Pythagoras at a right angle"); else Is(p.Steps[4].Right != 2, "no Pythagoras in a line");
                    }
            // a known case: +2 µC and −3 µC, 0,3 m apart; the force is 0,6 N
            Is(Math.Abs(CoulombFieldBoard.K * 2e-6 * 3e-6 / 0.09 - 0.6) < 1e-9, "Coulomb's law");
            Is(CoulombFieldBoard.Size(0.6) == "0,6" && CoulombFieldBoard.Size(123456).Contains("10⁵"), "sizes are written as on a memo");
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("coulomb-field-board", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("circuit-solver: every circuit can be solved step by step, every wrong choice gets help, and the physics holds", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
                foreach (var kind in CircuitSolver.Kinds.Take(2))
                {
                    var b = new Bench("circuit-solver", seed); var e = (CircuitSolver)b.E; b.Pick("kind", kind); var p = e.Now;
                    // the readings agree with each other
                    Is(Math.Abs(p.Emf - p.I * (p.R1 + p.Rp + p.R)) < 1e-9, "ε = I(R + r)");
                    Is(Math.Abs(p.I - p.Vp / p.R2 - p.I3) < 1e-9, "the branch currents add up to the current from the battery");
                    Is(Math.Abs(p.Terminal - (p.I * p.R1 + p.Vp)) < 1e-9, "the potential differences round the outside add up to the terminal potential difference");
                    Is(p.Steps.Count == 7, "seven steps");
                    foreach (var st in p.Steps)
                    {
                        Is(st.Options.Length >= 3 && st.Options.Distinct().Count() == st.Options.Length, st.Ask + ": " + string.Join(" | ", st.Options));
                        for (int j = 0; j < st.Options.Length; j++) Is((e.Help(j) == "") == (j == st.Right), $"{st.Ask}: choice {j}");
                        b.Pick("pick", st.Options[(st.Right + 1) % st.Options.Length]).Press("check");
                        b.Pick("pick", st.Options[st.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved") && e.Message.Contains("7 wrong choices"), e.Message);
                    if (kind == CircuitSolver.Kinds[1]) Is(p.R == 0 && p.Steps[5].Ask.Contains("power"), "an ideal battery has no lost volts");
                }
            // predictions: each change, with and without internal resistance, and the trends that physics demands
            for (int seed = 1; seed <= 40; seed++)
                foreach (var kind in CircuitSolver.Kinds.Skip(2))
                {
                    var b = new Bench("circuit-solver", seed); var e = (CircuitSolver)b.E; b.Pick("kind", kind); var p = e.Now;
                    Is(p.Predict, "a prediction"); bool ideal = kind.Contains("ideal");
                    Is(p.Steps.Count == (ideal ? 5 : 6), kind + ": steps");
                    string Trend(string start) => CircuitSolver.Trends[p.Steps.First(s => s.Ask.Contains(start)).Right];
                    if (p.Change == 0) { Is(Trend("total resistance") == "Increases" && Trend("A₁") == "Decreases" && Trend("V₂") == "Increases" && Trend("A₂") == "Becomes zero", "S opened"); }
                    else { Is(Trend("total resistance") == "Decreases" && Trend("A₁") == "Increases" && Trend("V₂") == "Increases" && Trend("A₂") == "Increases", "R₁ bypassed"); }
                    Is(Trend("V₁") == (ideal ? "Stays the same" : p.Change == 0 ? "Increases" : "Decreases"), "V₁ goes against the lost volts");
                    foreach (var st in p.Steps)
                    {
                        for (int j = 0; j < st.Options.Length; j++) Is((e.Help(j) == "") == (j == st.Right), $"{st.Ask}: choice {j}");
                        b.Pick("pick", st.Options[(st.Right + 1) % st.Options.Length]).Press("check"); b.Pick("pick", st.Options[st.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("circuit-solver", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("lewis-shapes: every molecule's data obey the octet rule, every diagram can be built, and every wrong choice gets help", () =>
        {
            foreach (var m in LewisShapes.Molecules)
            {
                int v = LewisShapes.Elements[m.Center].valence, bonds = m.Outer.Sum(o => o.count * o.bond);
                Is(v - bonds - m.Dative == 2 * m.Lone, m.Name + ": the central atom's electrons add up");
                int around = 2 * bonds + 2 * m.Lone;
                Is(around == (m.Center == "B" ? 6 : m.Center == "P" ? 10 : m.Name == "SF₆" ? 12 : 8), m.Name + ": electrons around the central atom");
                foreach (var o in m.Outer) { int ve = LewisShapes.Elements[o.el].valence; Is(o.el == "H" ? o.bond == 1 : 2 * o.bond + 2 * ((ve - o.bond) / 2) == 8, m.Name + ": " + o.el + " has an octet"); }
                Is(m.Shape == (m.Atoms == 1 || m.Atoms == 2 && m.Lone == 0 ? 0 : m.Atoms == 2 ? 1 : m.Atoms == 3 && m.Lone == 0 ? 2 : m.Atoms == 3 ? 3 : m.Atoms == 4 ? 4 : m.Atoms == 5 ? 5 : 6), m.Name + ": VSEPR shape");
            }
            for (int seed = 1; seed <= 3; seed++)
                foreach (var m in LewisShapes.Molecules)
                {
                    var b = new Bench("lewis-shapes", seed); var e = (LewisShapes)b.E; b.Pick("molecule", m.Name); Is(e.Now == m, m.Name);
                    // a wrong diagram first: every control set wrong in turn gets help
                    b.Pick("bondA", LewisShapes.Bonds[m.Outer[0].bond % 3]); Is(e.DiagramHelp() != "", m.Name + ": wrong bond"); b.Press("draw"); Is(!e.Drawn, "refused");
                    b.Pick("bondA", LewisShapes.Bonds[m.Outer[0].bond - 1]);
                    if (m.Outer.Length > 1) b.Pick("bondB", LewisShapes.Bonds[m.Outer[1].bond - 1]);
                    b.Pick("lone", ((m.Lone + 1) % 4).ToString()); Is(e.DiagramHelp() != "", m.Name + ": wrong lone pairs");
                    b.Pick("lone", m.Lone.ToString());
                    if (m.Ion) { Is(e.DiagramHelp() != "", m.Name + ": the dative bond is missing"); b.Pick("dative", "One"); }
                    Is(e.DiagramHelp() == "", m.Name + ": " + e.DiagramHelp()); b.Press("draw"); Is(e.Drawn, m.Name + " drawn");
                    Is(e.Steps.Count == (m.Ion ? 2 : 3), m.Name + ": steps");
                    foreach (var st in e.Steps.ToList())
                    {
                        for (int j = 0; j < st.Options.Length; j++) Is((e.StepHelp(j) == "") == (j == st.Right), $"{m.Name}: {st.Ask} {j}");
                        b.Pick("pick", st.Options[(st.Right + 1) % st.Options.Length]).Press("check"); b.Pick("pick", st.Options[st.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved"), m.Name + ": " + e.Message);
                }
            for (int seed = 1; seed <= 5; seed++) { var b = new Bench("lewis-shapes", seed); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("boyle-recreate-graph: pV stays the same with a tight seal, p against 1/V goes through the origin only then, and each setting alone has one answer", () =>
        {
            foreach (var s in RecreateBoyleGraph.All())
            {
                var p = new RecreateBoyleGraph.Setup(s); bool tight = s[RecreateBoyleGraph.Leak] == 0;
                Is(tight == (Math.Abs(p.P(20) * 20 - p.P(50) * 50) < 1e-9), "pV is constant only with a tight seal");
                var line = p.Curve(1).ToArray(); double k = (line[120].y - line[0].y) / (line[120].x - line[0].x), cut = line[0].y - k * line[0].x;
                Is(tight == (Math.Abs(cut) < 1e-6), "the line of p against 1/V passes through the origin only with a tight seal");
                Is(p.Curve(0).Max(x => x.y) < 560 && p.Curve(1).Max(x => x.y) < 560, "the graph fits the axes");
                for (int c = 0; c < RecreateBoyleGraph.Count; c++)
                    Is(Enumerable.Range(0, 2).Count(v => { var o = (int[])s.Clone(); o[c] = v; return new RecreateBoyleGraph.Setup(o).Same(p); }) == 1, $"setting {c} alone has one answer");
            }
            Is(RecreateBoyleGraph.All().Select(s => new RecreateBoyleGraph.Setup(s)).Distinct().Count() == 8, "eight settings");
            string[] ids = { "air", "bath", "seal" };
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("boyle-recreate-graph", seed); var e = (RecreateBoyleGraph)b.E;
                for (int round = 0; round < 6; round++)
                {
                    var t = e.Target; var free = Enumerable.Range(0, RecreateBoyleGraph.Count).Where(i => e.Free[i]).ToArray();
                    LabChoice C(int k) => e.Controls.OfType<LabChoice>().First(x => x.Id == ids[k]);
                    b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    int w = free[0]; foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Pick(ids[w], C(w).Options[(t[w] + 1) % 2]).Press("draw").Until(() => !e.Running); Is(!e.Matched && e.Message.Contains("?") || !e.Matched && e.Message.Contains("nRT"), e.Message);
                    foreach (int k in free) b.Pick(ids[k], C(k).Options[t[k]]);
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched, e.Message);
                    var shape = e.Controls.OfType<LabChoice>().First(x => x.Id == "shape"); var grad = e.Controls.OfType<LabChoice>().First(x => x.Id == "gradient");
                    b.Pick("shape", shape.Options[1]); if (e.GraphKind == 1) b.Pick("gradient", grad.Options[0]); b.E.Record(); Is(e.Message.StartsWith("When V is halved"), e.Message);
                    b.Pick("shape", shape.Options[0]).Record(); Is(e.Message.StartsWith("Recorded"), e.Message); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("boyle-recreate-graph", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
            }
        });
        yield return ("redox-balancer: every half-reaction and net equation balances atoms and charge, and every reaction can be worked with help for each slip", () =>
        {
            int Charge(string sp) { int sign = sp.EndsWith("⁻") ? -1 : sp.EndsWith("⁺") ? 1 : 0; if (sign == 0) return 0; var sup = "⁰¹²³⁴⁵⁶⁷⁸⁹"; var d = sp.Substring(0, sp.Length - 1); int k = d.Length > 0 ? sup.IndexOf(d[d.Length - 1]) : -1; return sign * (k > 0 ? k : 1); }
            Dictionary<string, int> Atoms(string sp)
            {
                var sub = "₀₁₂₃₄₅₆₇₈₉"; var at = new Dictionary<string, int>(); int i = 0;
                while (i < sp.Length)
                {
                    if (!char.IsUpper(sp[i])) { i++; continue; }
                    string el = sp[i].ToString(); i++; if (i < sp.Length && char.IsLower(sp[i])) { el += sp[i]; i++; }
                    int n = 0; while (i < sp.Length && sub.IndexOf(sp[i]) >= 0) { n = n * 10 + sub.IndexOf(sp[i]); i++; }
                    at[el] = (at.TryGetValue(el, out var x) ? x : 0) + Math.Max(1, n);
                }
                return at;
            }
            void Balanced(string what, IEnumerable<(string sp, int n)> left, IEnumerable<(string sp, int n)> right, int eLeft, int eRight)
            {
                var a = new Dictionary<string, int>();
                foreach (var (sp, n) in left) foreach (var kv in Atoms(sp)) a[kv.Key] = (a.TryGetValue(kv.Key, out var x) ? x : 0) + n * kv.Value;
                foreach (var (sp, n) in right) foreach (var kv in Atoms(sp)) a[kv.Key] = (a.TryGetValue(kv.Key, out var x) ? x : 0) - n * kv.Value;
                Is(a.Values.All(v => v == 0), what + ": atoms balance " + string.Join(",", a.Where(kv => kv.Value != 0).Select(kv => kv.Key + kv.Value)));
                Is(left.Sum(x => x.n * Charge(x.sp)) - eLeft == right.Sum(x => x.n * Charge(x.sp)) - eRight, what + ": charge balances");
            }
            foreach (var r in RedoxBalancer.Reactions)
            {
                Balanced(r.Skeleton + " oxidation", r.Ox.Left, r.Ox.Right, 0, r.Ox.E);
                Balanced(r.Skeleton + " reduction", r.Red.Left, r.Red.Right, r.Red.E, 0);
                int a = r.TimesOx, b = r.TimesRed; Is(a * r.Ox.E == b * r.Red.E, "electrons equal");
                Balanced(r.Skeleton + " net", r.Red.Left.Select(x => (x.sp, x.n * b)).Concat(r.Ox.Left.Select(x => (x.sp, x.n * a))), r.Red.Right.Select(x => (x.sp, x.n * b)).Concat(r.Ox.Right.Select(x => (x.sp, x.n * a))), 0, 0);
            }
            for (int seed = 1; seed <= 4; seed++)
                foreach (var r in RedoxBalancer.Reactions)
                {
                    var b = new Bench("redox-balancer", seed); var e = (RedoxBalancer)b.E; b.Pick("reaction", r.Skeleton.Replace(" (in acid)", "")); Is(e.Now == r, r.Skeleton);
                    Is(e.Steps.Count == 7, "seven steps");
                    foreach (var st in e.Steps.ToList())
                    {
                        Is(st.Options.Length >= 3 && st.Options.Distinct().Count() == st.Options.Length, st.Ask + ": " + string.Join(" | ", st.Options));
                        for (int j = 0; j < st.Options.Length; j++) Is((e.Help(j) == "") == (j == st.Right), $"{r.Skeleton}: {st.Ask} {j}");
                        b.Pick("pick", st.Options[(st.Right + 1) % st.Options.Length]).Press("check"); b.Pick("pick", st.Options[st.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved") && !e.Message.Contains("e⁻ →"), r.Skeleton + ": " + e.Message);
                }
            for (int seed = 1; seed <= 5; seed++) { var b = new Bench("redox-balancer", seed); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("imf-point-by-point: the data agree with the forces, every comparison can be explained point by point, and every slip gets help", () =>
        {
            foreach (var st in ForcesPointByPoint.Sets)
            {
                var all = st.All; var best = st.Best;
                Is(all.All(a => a == best || a.Boils < best.Boils && (a.Name == "CO₂" || a.Melts < best.Melts)), string.Join(",", st.Names) + ": the best boils and melts highest");
                if (st.Size) Is(all.Select(a => a.Force).Distinct().Count() == 1 && all.OrderBy(a => a.M).Last() == best, string.Join(",", st.Names) + ": same force, the largest wins");
                else Is(all.All(a => a == best || a.Force < best.Force), string.Join(",", st.Names) + ": the stronger kind of force wins");
            }
            for (int seed = 1; seed <= 6; seed++)
                for (int k = 0; k < ForcesPointByPoint.Sets.Length; k++)
                {
                    var b = new Bench("imf-point-by-point", seed); var e = (ForcesPointByPoint)b.E; var st = ForcesPointByPoint.Sets[k];
                    b.Pick("set", string.Join(", ", st.Names)); Is(e.Now == st, "set");
                    Is(e.Steps.Count == st.Names.Length + 3, "a point for each force, then three");
                    foreach (var m in e.Steps.ToList())
                    {
                        Is(m.Options.Length >= 3 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                        for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{m.Ask} {j}");
                        b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                    Is(e.Steps.Any(m => m.Help.Any(h => h.Contains("overcome"))), "the slip of breaking bonds is there");
                }
            for (int seed = 1; seed <= 5; seed++) { var b = new Bench("imf-point-by-point", seed); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("acid-base-pairs: every pair differs by one H⁺, every neutralisation can be worked, and every slip gets help", () =>
        {
            int H(string sp) { var sub = "₀₁₂₃₄₅₆₇₈₉"; int n = 0; for (int i = 0; i < sp.Length; i++) if (sp[i] == 'H') { int k = i + 1 < sp.Length ? sub.IndexOf(sp[i + 1]) : -1; n += k > 0 ? k : 1; } return n; }
            foreach (var t in AcidBasePairs.Transfers)
            {
                Is(H(t.Acid) == H(t.ConjBase) + 1 || t.Acid == "CH₃COOH" && t.ConjBase == "CH₃COO⁻", AcidBasePairs.Equation(t) + ": the acid loses one H");
                Is(H(t.ConjAcid) == H(t.Base) + 1, AcidBasePairs.Equation(t) + ": the base gains one H");
            }
            for (int seed = 1; seed <= 3; seed++)
                for (int k = 0; k < 2; k++)
                {
                    var b = new Bench("acid-base-pairs", seed); var e = (AcidBasePairs)b.E; b.Pick("kind", AcidBasePairs.Kinds[k]);
                    int count = k == 0 ? AcidBasePairs.Transfers.Length : AcidBasePairs.Neutrals.Length;
                    for (int r = 0; r < count; r++)
                    {
                        var which = e.Controls.OfType<LabChoice>().First(c => c.Id == "which"); b.Pick("which", which.Options[r]);
                        Is(e.Steps.Count >= 2, "steps");
                        foreach (var m in e.Steps.ToList())
                        {
                            Is(m.Options.Length >= 2 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                            for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{m.Ask} {j}");
                            b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                        }
                        Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                    }
                }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("acid-base-pairs", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("faraday-flux: Φ = BA cos θ and ε = NΔΦ/Δt hold, every kind can be worked step by step, and every slip gets help", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
                foreach (var kind in FaradayFlux.Kinds)
                {
                    var b = new Bench("faraday-flux", seed); var e = (FaradayFlux)b.E; b.Pick("kind", kind); var p = e.Now;
                    Is(Math.Abs(p.F1 - p.B1 * p.A * Math.Cos(p.T1 * Math.PI / 180)) < 1e-12, "Φ₁ = BA cos θ");
                    Is(Math.Abs(p.Emf - p.N * Math.Abs(p.F2 - p.F1) / p.Dt) < 1e-9 && Math.Abs(p.I * p.R - p.Emf) < 1e-9, "ε = NΔΦ/Δt and I = ε/R");
                    if (kind != FaradayFlux.Kinds[0]) Is(p.F2 == 0, "the flux ends at zero");
                    Is(p.Steps.Count == 6, "six steps");
                    foreach (var m in p.Steps)
                    {
                        Is(m.Options.Length >= 3 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                        for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{m.Ask} {j}");
                        b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("faraday-flux", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("definitions-drill: every definition has its blanks with distinct choices and help, and every one can be completed", () =>
        {
            foreach (var d in DefinitionsDrill.All)
            {
                Is(Grades.Grade11Topics.Contains(d.Topic), d.Term + ": a Grade 11 topic");
                Is(d.Text.Split('{').Length - 1 == d.Blanks.Length, d.Term + ": one blank for each gap");
                foreach (var bl in d.Blanks) { Is(bl.Wrong.Length >= 2 && bl.Wrong.All(w => w.help != "" && w.text != bl.Right), d.Term + ": wrong words with help"); }
            }
            Is(DefinitionsDrill.All.Count(d => d.Paper == 1) >= 10 && DefinitionsDrill.All.Count(d => d.Paper == 2) >= 10, "both papers");
            for (int seed = 1; seed <= 3; seed++)
                foreach (var paper in DefinitionsDrill.Papers.Skip(1))
                {
                    var b = new Bench("definitions-drill", seed); var e = (DefinitionsDrill)b.E; b.Pick("paper", paper);
                    var seen = new HashSet<string>();
                    for (int n = 0; n < DefinitionsDrill.All.Length; n++)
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
                    Is(seen.Count == DefinitionsDrill.All.Count(x => paper.StartsWith("Paper " + x.Paper)), "every definition of the paper comes up");
                }
            for (int seed = 1; seed <= 5; seed++) { var b = new Bench("definitions-drill", seed); Is(b.AnswerAll() == b.E.Total, "full marks"); }
        });
        yield return ("gravitation-ratios: every kind follows the inverse square law, can be worked step by step, and every slip gets help", () =>
        {
            Is(GravitationRatios.Factor(6, 4) == "× 3/2" && GravitationRatios.Factor(8, 4) == "× 2", "factors in lowest terms");
            for (int seed = 1; seed <= 25; seed++)
                foreach (var kind in GravitationRatios.Kinds)
                {
                    var b = new Bench("gravitation-ratios", seed); var e = (GravitationRatios)b.E; b.Pick("kind", kind); var p = e.Now;
                    if (p.Kind == 0) Is(Math.Abs(p.End - p.Start * p.A * p.B * p.D * p.D / (p.C * p.C)) < 1e-9, "F ∝ m₁m₂/r²");
                    if (p.Kind == 2) Is(Math.Abs(p.End * (p.A + 1) * (p.A + 1) - p.Start) < 1e-9, "w ∝ 1/(R + h)²");
                    foreach (var m in p.Steps)
                    {
                        Is(m.Options.Length >= 3 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                        for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{m.Ask} {j}");
                        b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("gravitation-ratios", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("bond-energy-graph: every kind can be worked step by step, every slip gets help, and the curves are right", () =>
        {
            foreach (var m in BondEnergyGraph.Molecules)
            {
                Is(Math.Abs(BondEnergyGraph.Energy(m, m.Length) + m.Energy) < 1e-9, m.Name + ": lowest at the bond length, the bond energy deep");
                Is(BondEnergyGraph.Energy(m, m.Length * 0.9) > -m.Energy && BondEnergyGraph.Energy(m, m.Length * 1.1) > -m.Energy, m.Name + ": a minimum");
                Is(Math.Abs(BondEnergyGraph.Energy(m, BondEnergyGraph.Zero(m))) < 1e-6 * m.Energy && BondEnergyGraph.Energy(m, m.Length * 8) > -0.01 * m.Energy, m.Name + ": zero near and far");
                Is(BondEnergyGraph.Wins(m, m.Length * 0.8).StartsWith("Repulsion") && BondEnergyGraph.Wins(m, m.Length * 1.5).StartsWith("Attraction") && BondEnergyGraph.Wins(m, m.Length).Contains("balance"), m.Name + ": forces");
            }
            foreach (var (a, c) in BondEnergyGraph.Pairs) { var x = BondEnergyGraph.Of(a); var y = BondEnergyGraph.Of(c); Is(x.Length < y.Length && x.Energy > y.Energy, a + " is shorter and stronger than " + c); }
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
                foreach (var kind in BondEnergyGraph.Kinds)
                {
                    var b = new Bench("bond-energy-graph", seed); var e = (BondEnergyGraph)b.E; b.Pick("kind", kind); var p = e.Now;
                    seen.Add(p.M.Name + (p.N?.Name ?? ""));
                    Is(p.Rmax >= 1.9 * Math.Max(p.M.Length, p.N?.Length ?? 0) && -p.Elow > Math.Max(p.M.Energy, p.N?.Energy ?? 0), "the axes hold the curves");
                    foreach (var m in p.Steps)
                    {
                        Is(m.Options.Length >= 3 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                        for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{p.Story} {m.Ask} {j}");
                        b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                    }
                    Is(e.Solved && e.Message.StartsWith("Solved") && e.Message.Contains("wrong choice"), e.Message);
                    if (p.Kind == 0) Is(p.Steps[1].Line.Contains(Quest.Text.Num(p.M.Length, 0) + " pm") && p.Steps[2].Line.Contains(Quest.Text.Num(p.M.Energy, 0)), "length and energy read at X");
                    else
                    {
                        var shortOne = p.M.Length < p.N.Length ? p.M : p.N; string shortCurve = shortOne == p.M ? "P" : "Q";
                        Is(p.Steps[1].Line.Contains("curve " + shortCurve), p.Story + ": the shorter bond is the deeper curve");
                    }
                    for (double r = e.Now.M.Length * 0.7; r < 400; r += 7) { b.Set("gap", r); }
                    Is(b.Read("Potential energy").EndsWith("kJ·mol⁻¹"), "the energy is read");
                }
            Is(seen.Count >= 12, "many molecules and pairs come up: " + seen.Count);
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("bond-energy-graph", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("vector-resultant: components and the resultant agree, every problem can be worked step by step, and every slip gets help", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("vector-resultant", seed); var e = (VectorResultant)b.E; var p = e.Now;
                Is(Math.Abs(p.Forces.Sum(f => f.X) - p.Rx) < 1e-9 && Math.Abs(p.Forces.Sum(f => f.Y) - p.Ry) < 1e-9, "components add");
                Is(Math.Abs(p.R * p.R - p.Rx * p.Rx - p.Ry * p.Ry) < 1e-6, "Pythagoras");
                Is(p.Angled.Deg % 90 != 0, "one force at an angle");
                double fromX = Math.Abs(Math.Atan(p.Angled.Y / p.Angled.X)) * 180 / Math.PI; Is(p.Steps[0].Ask.Contains($"at {Quest.Text.Num(fromX, 0)}° to the x-axis"), p.Steps[0].Ask + ": the angle given is the angle from the x-axis");
                Is(p.Steps[0].Line.Contains(Quest.Text.Num(Math.Abs(p.Angled.X), 1)), p.Steps[0].Line + ": the x-component in the working");
                Is(p.Steps.Count == 7, "seven steps");
                foreach (var m in p.Steps)
                {
                    Is(m.Options.Length >= 2 && m.Options.Distinct().Count() == m.Options.Length, m.Ask + ": " + string.Join(" | ", m.Options));
                    for (int j = 0; j < m.Options.Length; j++) Is((e.Help(j) == "") == (j == m.Right), $"{m.Ask} {j}");
                    b.Pick("pick", m.Options[(m.Right + 1) % m.Options.Length]).Press("check"); b.Pick("pick", m.Options[m.Right]).Press("check");
                }
                Is(e.Solved && e.Message.StartsWith("Solved"), e.Message);
                b.Press("new"); Is(!e.Solved, "a new problem");
            }
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("vector-resultant", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber)) { double a = q.Answer(); Is(a > 0, q.Concept); foreach (var sl in q.Slips) Is(Math.Abs(sl.Value() - a) > a * 0.05, $"{q.Concept}: {sl.Code}"); }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("free-body-diagrams: the numbers of the questions work for every seed, and each slip gives another answer", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("free-body-diagrams", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber))
                {
                    double a = q.Answer(); Is(a > 0, q.Concept + ": " + a);
                    foreach (var s in q.Slips) Is(Math.Abs(s.Value() - a) > a * 0.05, $"{q.Concept}: slip {s.Code} must differ from the answer");
                }
            }
        });

    }
}
