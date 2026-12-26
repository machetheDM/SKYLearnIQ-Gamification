// Tests of the Mathematics activities of the topic Probability. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsProbability()
    {
        yield return ("venn-field: the counts, the taps and the table agree with where the learners stand", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("venn-field", seed); var s = b.E.Scene; b.Wait(4); int most = 0;
                for (int round = 0; round < 6; round++)
                {
                    // Which rings is a learner in? Measure it from the ropes, which are the first coloured tubes.
                    var ropes = s.Shapes.Where(x => x.Visible && x.Tap == "" && !x.Bright).Select(x => { var p = Enumerable.Range(0, x.Points.Length / 3).Select(i => (x: x.Points[3 * i], z: x.Points[3 * i + 2])).ToArray(); double u = (p.Min(q => q.x) + p.Max(q => q.x)) / 2, v = (p.Min(q => q.z) + p.Max(q => q.z)) / 2; return (u, v, r: (p.Max(q => q.x) - p.Min(q => q.x)) / 2 - 0.085); }).ToArray();
                    var people = s.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityLearner").ToArray(); bool In(V3 at, int i) => i < ropes.Length && Math.Sqrt(Math.Pow(at.X - ropes[i].u, 2) + Math.Pow(at.Z - ropes[i].v, 2)) < ropes[i].r;
                    string e = Notation.Split(b.E.Message)[1]; int Number(V3 p) => (In(p, 0) ? 1 : 0) + (In(p, 1) ? 1 : 0) + (In(p, 2) ? 1 : 0);
                    Func<V3, bool> want = e switch
                    {
                        "S \"and\" C" => p => In(p, 0) && In(p, 1), "A \"and\" B" => p => In(p, 0) && In(p, 1), "S \"or\" C" => p => In(p, 0) || In(p, 1), "\"not\" S" => p => !In(p, 0), "\"not\" C" => p => !In(p, 1), "\"at least two clubs\"" => p => Number(p) >= 2,
                        "\"exactly one club\"" => p => Number(p) == 1, "S \"and\" C \"but not\" D" => p => In(p, 0) && In(p, 1) && !In(p, 2), "\"not\" (S \"or\" C)" => p => !In(p, 0) && !In(p, 1), _ => throw new Exception("an event that the test does not know: " + e)
                    };
                    // A finger straight above a learner's feet touches the part in which that learner stands. Touch each part once.
                    var done = new HashSet<string>(); int n = 0; most = Math.Max(most, ropes.Length);
                    foreach (var p in people) { var at = new V3(p.At.X, 0, p.At.Z); for (int i = 0; i < ropes.Length; i++) Is(Math.Abs(Math.Sqrt(Math.Pow(at.X - ropes[i].u, 2) + Math.Pow(at.Z - ropes[i].v, 2)) - ropes[i].r) > 0.35, "a learner stands on a rope"); if (!want(at)) continue; n++; string tap = s.Pick(at + new V3(0, 20, 0), new V3(0, -1, 0), 0); Is(tap.StartsWith("tap part"), "a tap: " + tap); if (done.Add(tap)) b.Press(tap.Substring(4)); }
                    foreach (var p in people) foreach (var q in people) if (p != q) Is((p.At - q.At).Length > 0.55, $"seed {seed}, round {round + 1}: two learners stand on the same place");
                    b.Record(); var row = b.E.Table.Rows[round]; Close(row[1].Number, n, 0, e); Close(row[2].Number, people.Length, 0, "all"); Close(Expr.Read(Notation.Split(row[3].Text)[1].Split('=')[0]).Value, (double)n / people.Length, 1e-9, "probability");
                    if (e.Contains("\"or\" C") && !e.Contains("not")) { b.Wait(0.1); Is(s.Props.Count(p => p.Visible && p.Model.Name == "ProbabilityBalloon") == people.Count(p => In(p.At, 0)) + people.Count(p => In(p.At, 1)), "one balloon for each ring that a learner is in"); }
                    if (round < 5) b.Press("next").Wait(5);
                }
                Is(most == 3, "three rings");
            }
        });
        yield return ("venn-field: wrong shading is not recorded", () =>
        {
            var b = new Bench("venn-field"); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.StartsWith("Not yet"), b.E.Message); b.Press("part3").Press("part1"); b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("only soccer"), b.E.Message); b.Press("part1").Record();
        });
        yield return ("venn-field: the answers agree with counting", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("venn-field", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; string at = $"seed {seed}: "; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                var g = N("The addition rule").Select(v => (int)Math.Round(v * 20)).ToArray(); int union = Enumerable.Range(0, 60).Count(i => i < g[0] || i >= g[0] - g[2] && i < g[0] - g[2] + g[1]); Close(A("The addition rule"), union / 20.0, 1e-9, at + "or"); Is(union <= 20, at + "too many");
                var x = N("Mutually exclusive: a missing probability"); Close(x[0] + A("Mutually exclusive: a missing probability"), x[1], 1e-9, at + "exclusive");
                var f = N("Independent events and the addition rule"); int hit = 0; for (int i = 0; i < 20; i++) for (int j = 0; j < 20; j++) if (i < f[0] * 20 - 1e-9 || j < f[1] * 20 - 1e-9) hit++; Close(A("Independent events and the addition rule"), hit / 400.0, 1e-9, at + "independent");
                var t = N("Three events with an unknown").Select(v => (int)v).ToArray(); var fits = new List<int>();
                for (int k = 0; k <= 60; k++) { int sc = t[4] - k, sd = t[5] - k, cd = t[6] - k, so = t[1] - sc - sd - k, co = t[2] - sc - cd - k, dr = t[3] - sd - cd - k; if (new[] { sc, sd, cd, so, co, dr }.Min() >= 0 && sc + sd + cd + so + co + dr + k + t[7] == t[0]) { fits.Add(k); Close(A("At least two of three"), (double)(sc + sd + cd + k) / t[0], 1e-9, at + "at least two"); } }
                Is(fits.Count == 1 && fits[0] == A("Three events with an unknown"), at + "x is " + string.Join(", ", fits));
            }
        });
        yield return ("venn-field: a wrong x still earns the marks that follow from it", () =>
        {
            int earned = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("venn-field", seed); var q = b.Q("Three events with an unknown"); var t = NumbersList(q.Ask).Select(v => (int)v).ToArray(); int right = int.Parse(q.Reply.Model), mine = right == 1 ? 2 : right - 1; q.Type($"{mine}"); q.Type($"{mine}");
                var next = b.Q("At least two of three"); next.Type($"{t[4] + t[5] + t[6] - 2 * mine}/{t[0]}"); if (next.Got == 2 && next.Codes[0] == "follow-through") earned++;
            }
            Is(earned == 20, $"only {earned} of 20");
        });
        yield return ("tree-roads: the people who arrive agree with drawing every pair of balls", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("tree-roads", seed); var s = b.E.Scene;
                for (int round = 0; round < 3; round++)
                {
                    var n = NumbersList(b.E.Message); bool back = b.E.Message.Contains("puts the first ball back"); int R = (int)n[1], B = (int)n[2], T = R + B;
                    b.Set("up-red", R).Set("up-blue", back ? B - 1 : B).Press("gate"); Is(b.E.Message.StartsWith("The gate stays closed"), "wrong baskets must not open the gate");
                    b.Set("up-red", back ? R : R - 1).Set("up-blue", B).Set("low-red", R).Set("low-blue", back ? B : B - 1).Press("gate"); string words = b.E.Message.Split(new[] { "every end where " }, StringSplitOptions.None)[1].Split('.')[0]; b.Wait(14);
                    // Draw every pair of balls, one by one. Balls 0 to R-1 are red.
                    var ends = new int[4]; int all = 0; for (int i = 0; i < T; i++) for (int j = 0; j < T; j++) if (back || i != j) { all++; ends[(i < R ? 0 : 2) + (j < R ? 0 : 1)]++; }
                    // Count the people who stand on each place.
                    var people = s.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityLearner").ToArray(); Is(people.Length == all, $"{people.Length} people for {all} pairs");
                    for (int e = 0; e < 4; e++) { string tap = "tap end" + e; Is(people.Count(p => s.Pick(new V3(p.At.X, 20, p.At.Z), new V3(0, -1, 0), 0) == tap) == ends[e], $"seed {seed}, round {round + 1}, end {e}"); }
                    bool Want(int e) => words switch { "both balls are red" => e == 0, "the two balls have different colours" => e == 1 || e == 2, "at least one ball is blue" => e > 0, "at least one ball is red" => e < 3, _ => throw new Exception(words) };
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "nothing is yellow yet"); for (int e = 0; e < 4; e++) if (Want(e)) b.Press("end" + e);
                    double hit = Enumerable.Range(0, 4).Where(Want).Sum(e => ends[e]); var f = b.E.Formula().Trim('`').Split('='); Close(Expr.Read(f[1]).Value, hit / all, 1e-9, "the products in the formula"); Close(Expr.Read(f[2]).Value, hit / all, 1e-9, "the formula");
                    b.Record(); Close(b.E.Table.Rows[round][2].Number, hit, 0, "people"); Close(Expr.Read(b.E.Table.Rows[round][3].Text.Trim('`').Split('=')[0]).Value, hit / all, 1e-9, "probability"); if (round < 2) b.Press("next").Wait(0.1);
                }
            }
        });
        yield return ("tree-roads: the answers agree with drawing every pair of balls", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("tree-roads", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask); string at = $"seed {seed}: ";
                var n = N("A branch without putting back"); int R = (int)n[0], T = R + (int)n[1], blue = 0, then = 0, same = 0, all = 0;
                for (int i = 0; i < T; i++) for (int j = 0; j < T; j++) if (i != j) { all++; if (i >= R) { blue++; if (j < R) then++; } if (i < R == j < R) same++; }
                Close(A("A branch without putting back"), (double)then / blue, 1e-9, at + "branch"); Close(A("Two ends without putting back"), (double)same / all, 1e-9, at + "same colour");
                var w = N("A tree about the weather"); int late = 0; for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) if (j < (i < w[0] * 10 - 1e-9 ? w[1] : w[2]) * 10 - 1e-9) late++; Close(A("A tree about the weather"), late / 100.0, 1e-9, at + "late");
                int m = (int)NumbersList(b.Q("At least one").Ask.Split(new[] { "question has" }, StringSplitOptions.None)[1])[0], some = 0; for (int i = 0; i < m * m * m; i++) if (i % m == 0 || i / m % m == 0 || i / m / m == 0) some++; Close(A("At least one"), (double)some / (m * m * m), 1e-9, at + "at least one");
                var q = N("How many blue balls"); double red = q[0], left = A("How many blue balls"); Close(red / (red + left) * (red / (red + left)), q[1], 1e-9, at + "blue balls"); Is(left > 0 && left == Math.Floor(left), at + "whole");
            }
        });
        yield return ("two-way-table: every round can be solved, and only independent tables have fences in line", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("two-way-table", seed); var s = b.E.Scene; LabSlider S(string id) => (LabSlider)b.E.Controls.First(x => x.Id == id); int nT = (int)S("town").Max, nF = (int)S("farm").Max, n = nT + nF;
                for (int round = 0; round < 3; round++)
                {
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "the start must not be the answer"); if (round < 1) b = new Bench("two-way-table", seed); s = b.E.Scene; string ask = b.E.Message; var facts = NumbersList(ask);
                    // Try every table, and keep the ones that fit the words of the round.
                    if (round > 0) { b.Press("next"); ask = b.E.Message; facts = NumbersList(ask); }
                    var fit = new List<(int, int)>(); for (int p = 0; p <= nT; p++) for (int q = 0; q <= nF; q++) if (round == 0 ? p + q == facts[3] && p == facts[4] : p + q == facts[1] && (round == 1 ? p * nF == q * nT : p == 0)) fit.Add((p, q)); Is(fit.Count == 1, $"seed {seed}, round {round + 1}: {fit.Count} answers for {ask}");
                    var (a, c) = fit[0]; b.Set("town", a).Set("farm", c).Wait(3);
                    // Count the shirts on the left and the right of the fences.
                    var people = s.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityLearner").ToArray(); Is(people.Length == n, "all the learners"); double up = s.Handles[0].At.X, low = s.Handles[1].At.X;
                    Is(people.Count(p => p.At.Z > 0 && p.At.X < up) == a && people.Count(p => p.At.Z < 0 && p.At.X < low) == c && people.Count(p => p.At.Z > 0) == nT, $"seed {seed}: the learners stand in their cells"); Is(people.Count(p => p["Shirt"].Colour == "F59E0B") == a + c, "taxi shirts");
                    bool line = Math.Abs(up - low) < 0.01, free = Math.Abs((double)a / n - (double)nT / n * (a + c) / n) < 1e-9; Is(line == free && b.E.Formula().Contains("!=") == !free, "the fences and the formula");
                    b.Record(); Is(b.E.Table.Rows[round][3].Text == (free ? "yes" : "no") && free == (round == 1), "independent?");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("two-way-table: the fences follow a finger", () =>
        {
            var b = new Bench("two-way-table"); var s = b.E.Scene; b.Wait(1); var h = s.Handles[0]; var eye = h.At + new V3(0, 20, 0); s.Drag(h.Id, eye, new V3(-60, h.At.Y, h.At.Z) - eye); b.Wait(1); Is(((LabSlider)b.E.Controls[0]).Value == 0, "the fence is at the left end");
        });
        yield return ("two-way-table: the answers agree with a list of learners", () =>
        {
            int yes = 0;
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("two-way-table", seed); string at = $"seed {seed}: "; var q = NumbersList(b.Q("Complete a two-way table").Ask); int T = (int)q[1], X = (int)q[2], both = (int)q[3];
                // Learner i lives in town if i < T, and the taxi learners are the first ones of each part.
                var all = Enumerable.Range(0, 40).Select(i => (town: i < T, taxi: i < both || i >= T && i < T + X - both)).ToArray(); var g = b.Q("Complete a two-way table").Gaps; string G(int i) => g.All[i].Options[g.All[i].Right];
                Is(G(0) == $"{all.Count(p => p.town && !p.taxi)}" && G(1) == $"{all.Count(p => !p.town && p.taxi)}" && G(2) == $"{all.Count(p => !p.town && !p.taxi)}", at + "the table"); Is(g.All.All(x => x.Options.Length == 3), at + "three options");
                Close(Expr.Read(b.Q("One event or the other").Reply.Model).Value, all.Count(p => !p.town || !p.taxi) / 40.0, 1e-9, at + "or");
                bool free = Math.Abs(both / 40.0 - T / 40.0 * X / 40.0) < 1e-9; var st = b.Q("Test for independence").Steps; Is(st.Lines[2].Contains("not independent") == !free, at + "independence"); foreach (var l in st.Lines.Take(2)) { var m = Notation.Split(l)[1].Split('='); Close(Expr.Read(m[1]).Value, Expr.Read(m[2]).Value, 1e-9, at + l); } if (free) yes++;
                var v = NumbersList(b.Q("A missing value when events are independent").Ask); var fits = Enumerable.Range(1, (int)v[0]).Where(x => Math.Abs(v[2] * v[0] - v[1] * x) < 1e-6).ToArray(); Is(fits.Length == 1 && $"{fits[0]}" == b.Q("A missing value when events are independent").Reply.Model && fits[0] > v[2] && fits[0] - v[2] < v[0] - v[1], at + "missing value");
            }
            Is(yes > 80 && yes < 170, $"both kinds of tables: {yes}");
        });
        yield return ("many-tries: a careful learner finds the loaded die, and the graph and the table agree", () =>
        {
            var found = new HashSet<int>();
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("many-tries", seed); var rate = new double[3]; string[] names = { "Blue", "Green", "Orange" };
                for (int d = 0; d < 3; d++)
                {
                    b.Pick("die", names[d]).Pick("many", "1 000").Press("throw"); for (int i = 0; i < 40; i++) b.E.Step(0.05); if (seed < 4) for (int k = 0; k < 2; k++) { b.Press("throw"); for (int i = 0; i < 40; i++) b.E.Step(0.05); }
                    b.Record(); var row = b.E.Table.Rows[d]; Close(row[1].Number, seed < 4 ? 3000 : 1000, 0, "throws"); Close(row[3].Number, row[2].Number / row[1].Number, 1e-12, "relative frequency"); rate[d] = row[3].Number;
                }
                int most = Array.IndexOf(rate, rate.Max()); var q = b.Q("Find the loaded die"); Is(q.Right == most && rate.Max() - rate.OrderBy(x => x).ElementAt(1) > 0.015, $"seed {seed}: {string.Join(" ", rate)}"); found.Add(most);
                foreach (var x in rate) if (x != rate.Max()) Close(x, 1 / 6.0, 0.055, $"seed {seed}: a fair die"); 
            }
            Is(found.Count == 3, "any die can be the loaded one");
        });
        yield return ("many-tries: the number on top of a die is the last throw", () =>
        {
            // Pips on a side: 1 is on top, 6 below, 2 in front, 5 behind, 3 on the right and 4 on the left of the model.
            var side = new Dictionary<int, V3> { [1] = new V3(0, 1, 0), [6] = new V3(0, -1, 0), [2] = new V3(0, 0, -1), [5] = new V3(0, 0, 1), [3] = new V3(1, 0, 0), [4] = new V3(-1, 0, 0) }; var seen = new HashSet<int>();
            var b = new Bench("many-tries", 5); b.Pick("many", "1"); for (int k = 0; k < 60; k++) { b.Press("throw").Wait(2.5); var die = b.E.Scene.Props.First(p => p.Model.Name == "ProbabilityDie"); int top = side.OrderByDescending(x => x.Value.Turned(die.Turn).Y).First().Key; Is(side[top].Turned(die.Turn).Y > 0.99, "flat"); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text == $"{top}" && s.Pixels == 14 && Math.Abs(s.At.Z + 1.2) < 0.1), $"{top} is on top"); seen.Add(top); } Is(seen.Count == 6, "all six numbers");
        });
        yield return ("many-tries: the answers agree with counting", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("many-tries", seed); string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                var r = N("Relative frequency"); Close(A("Relative frequency") * r[0], r[1], 1e-9, at + "relative frequency"); Is(r[1] < r[0], at + "part of all");
                var e = N("Expected number of times"); int count = 0; for (int i = 0; i < e[0]; i++) if (1 + i % 6 >= e[1]) count++; Close(A("Expected number of times"), count, 1e-9, at + "expected");
                int sum = (int)N("Two dice")[0], ways = 0; for (int i = 1; i <= 6; i++) for (int j = 1; j <= 6; j++) if (i + j == sum) ways++; Close(A("Two dice"), ways / 36.0, 1e-9, at + "two dice");
                var g = N("A game at the school fair"); Is(g[1] == sum, at + "the same sum"); Close(g[2] * g[0] - g[2] * ways / 36 * A("A game at the school fair"), g[3], 1e-9, at + "the school keeps its money"); Is(A("A game at the school fair") > g[0], at + "a prize is more than the price");
            }
        });
        yield return ("many-tries: the 36 dots are seen, and the red ones are the pairs with the sum", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("many-tries", seed); int Dots(string c) => b.E.Scene.Shapes.Count(x => x.Visible && x.Colour == c && x.Triangles.Length > 0 && Math.Abs(x.Scale.X / b.E.Scene.Pixel - (c == "DC2626" ? 7 : 5)) < 0.01); b.Wait(0.1); Is(Dots("94A3B8") == 0, "no dots on the graph");
                var q = b.Q("Two dice"); q.Show(); b.Wait(0.1); Is(Dots("94A3B8") == 36 && Dots("DC2626") == 0, "36 grey dots"); q.Prove(); b.Wait(0.1); int red = Dots("DC2626"); Is(red + Dots("94A3B8") == 36, "36 dots"); Close(red / 36.0, Expr.Read(q.Reply.Model).Value, 1e-9, "the red dots"); b.Press("back").Wait(0.1); Is(Dots("DC2626") == 0, "back to the graph");
            }
        });
        yield return ("number-plates: the store has one box for every plate that the rule allows", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("number-plates", seed); var s = b.E.Scene; int Boxes() => s.Shapes.Where(x => x.Visible && x.Colour != "DC2626" && x.Triangles.Length % 36 == 0 && x.Points.Length == x.Triangles.Length * 2 && x.Scale.Y > 0.5).Sum(x => x.Triangles.Length / 36);
                for (int round = 0; round < 4; round++)
                {
                    b.E.Step(0.01); // Make every plate with the tiles, as a very patient learner would, and count those that are accepted.
                    string text = b.E.Message; var made = new HashSet<string>(); string Plate() => string.Concat(s.Signs.Where(x => x.Parent?.Model.Name == "ProbabilityPlate").Select(x => x.Text));
                    if (seed < 6 || round > 1) for (int i = 0; i < 216; i++) { if (s.Signs.Any(x => x.Parent?.Model.Name == "ProbabilityPlate" && x.Text != "" && x.Text != "_")) b.Press("clear"); foreach (int d in new[] { i / 36, i / 6 % 6, i % 6 }) b.Press("tile" + d); b.E.Step(0.01); string p = Plate(); if (p.Length == 3 && !p.Contains("_")) { made.Add(p); Is(p == $"{i / 36}{i / 6 % 6}{i % 6}", p); } }
                    else for (int i = 0; i < 216; i++) if (round == 0 || i / 36 != i / 6 % 6 && i / 6 % 6 != i % 6 && i / 36 != i % 6) made.Add($"{i}");
                    b.Set("ways1", 6).Set("ways2", 6).Set("ways3", 5).Press("open"); Is(b.E.Message.StartsWith("The store stays closed"), "wrong numbers must not open the store"); b.E.Record(); Is(b.E.Table.Rows.Count == round, "closed");
                    int[] w = round == 0 ? new[] { 6, 6, 6 } : round == 1 ? new[] { 4, 5, 6 } : round == 2 ? new[] { 5, 4, made.Count / 20 } : new[] { 5, 5, 4 }; for (int i = 0; i < 3; i++) b.Set("ways" + (i + 1), w[i]); b.Press("open").Wait(2);
                    Is(Boxes() == made.Count, $"seed {seed}, round {round + 1}: {Boxes()} boxes for {made.Count} plates"); b.Record(); Close(b.E.Table.Rows[round][2].Number, made.Count, 0, "the table"); Close(Expr.Read(b.E.Formula().Replace("col(7DB4FF ; ", "(").Replace("col(FBBF24 ; ", "(").Replace("col(4ADE9C ; ", "(").Trim('`').Split('=')[0]).Value, made.Count, 0, "the formula");
                    if (round < 3) b.Press("next");
                }
            }
        });
        yield return ("number-plates: the coloured boxes of the questions agree with the answers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("number-plates", seed); int Boxes(string c = null) => b.E.Scene.Shapes.Where(x => x.Visible && x.Triangles.Length % 36 == 0 && x.Points.Length == x.Triangles.Length * 2 && x.Colour != "DC2626" && (c == null || x.Colour == c)).Sum(x => x.Triangles.Length / 36);
                foreach (var each in b.E.Questions.Where(x => x.Show != null)) { each.Show(); b.Wait(0.1); Is(Boxes() > 0, each.Concept); }
                var q = b.Q("Two rules that disturb each other"); double all = Expr.Read(q.Reply.Model).Value; q.Show(); b.Wait(0.1); Close(Boxes(), all, 0, $"seed {seed}: the picture"); Is(Boxes("F59E0B") == 0, "Show has one colour");
                q.Prove(); b.Wait(0.1); Close(Boxes("2563EB") + Boxes("F59E0B"), all, 0, "two colours"); Close(Expr.Read(b.E.Formula().Trim('`').Split('=')[0]).Value, all, 0, "the sum"); Close(Expr.Read(b.E.Formula().Trim('`').Split('+')[0]).Value, Boxes("2563EB"), 0, "the blue boxes");
                var p = b.Q("Probability from counting"); p.Show(); b.Wait(0.1); string say = b.E.Message; char first = say.Split(new[] { "start with " }, StringSplitOptions.None)[1][0]; int hit = 0, codes = 0;
                for (int i = 0; i < 1000; i++) { string t = i.ToString("000"); if (t.Distinct().Count() < 3 || t.Any(c => c > '5')) continue; codes++; if (t[0] == first && (t[2] - '0') % 2 == (say.Contains("an odd") ? 1 : 0)) hit++; }
                Is(Boxes("F59E0B") == hit && Boxes() == codes, $"seed {seed}: {Boxes("F59E0B")} orange boxes of {Boxes()}"); b.Press("back").Wait(0.1); Is(Boxes() == 0, "the store is closed again");
            }
        });
        yield return ("number-plates: the answers agree with a list of all the codes", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("number-plates", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask); string at = $"seed {seed}: ";
                int k = (int)N("Counting with repeats")[0]; Close(Math.Log10(A("Counting with repeats")), k, 1e-9, at + "PIN");
                int m = (int)N("Counting without repeats")[0], n = 0, top = (int)Math.Pow(10, m); if (seed <= 12) { for (int i = 0; i < top; i++) { int used = 0, v = i; bool ok = true; for (int j = 0; j < m; j++, v /= 10) { if ((used >> v % 10 & 1) == 1) { ok = false; break; } used |= 1 << v % 10; } if (ok) n++; } Close(A("Counting without repeats"), n, 0, at + "safe"); }
                string plate = b.Q("Letters and digits").Ask; int letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Count(c => !"AEIOU".Contains(c)); double all = 1; for (int i = 0; i < (plate.Contains("two letters") ? 2 : 3); i++) all *= letters; for (int i = 0; i < (plate.Contains("two digits") ? 2 : 3); i++) all *= 10; Is(plate.Contains("two letters") != plate.Contains("two digits"), at + plate); Close(A("Letters and digits"), all, 0, at + "plates");
                string t = b.Q("Fill the place with a rule first").Ask; int pairs = 0, digits = 0; for (int i = 0; i < 26; i++) for (int j = 0; j < 26; j++) if (i != j) pairs++; for (int i = 0; i < 1000; i++) { int x = i / 100, y = i / 10 % 10, z = i % 10; if (x != y && y != z && x != z && (t.Contains("odd") ? z % 2 == 1 : t.Contains("more than 5") ? z > 5 : z < 3)) digits++; } Close(A("Fill the place with a rule first"), pairs * digits, 0, at + "tickets");
                string q = b.Q("Two rules that disturb each other").Ask; int hits = 0; for (int i = 100; i < 1000; i++) { string s = $"{i}"; if (s.Distinct().Count() == 3 && s.All(c => c <= '5') && (q.Contains("divided by 5") ? i % 5 == 0 : i % 2 == 0) && (!q.Contains("greater than 300") || i > 300)) hits++; } Close(A("Two rules that disturb each other"), hits, 0, at + q);
                string p = b.Q("Probability from counting").Ask; char start = p.Split(new[] { "starts with " }, StringSplitOptions.None)[1][0]; int some = 0, good = 0; for (int i = 0; i < 10000; i++) { string s = i.ToString("0000"); if (s.Distinct().Count() < 4) continue; some++; if (s[0] == start && (s[3] - '0') % 2 == (p.Contains("an odd") ? 1 : 0)) good++; } Close(A("Probability from counting"), (double)good / some, 1e-9, at + "probability");
            }
        });
        yield return ("seats-in-a-row: a patient learner makes every order, and the calculation gives the same number", () =>
        {
            for (int seed = 1; seed <= 24; seed++)
            {
                var b = new Bench("seats-in-a-row", seed); var s = b.E.Scene; string[] warm = { "DC2626", "F59E0B", "DB2777" }, grey = { "DDE1E6", "B4BCC6" };
                int Cells(Func<string, bool> c) => s.Shapes.Where(x => x.Visible && x.Bright && c(x.Colour) && x.Colour != "0F172A").Sum(x => x.Points.Length / 12);
                for (int round = 0; round < 5; round++)
                {
                    b.E.Step(0.02); string say = b.E.Message; var letters = Enumerable.Range(0, 5).Select(i => s.Signs.First(x => x.Id == "chest" + i).Text[0]).ToArray(); Is(say.StartsWith($"Round {round + 1}."), say);
                    // Read the rule as a learner does, and judge every order with it.
                    var named = System.Text.RegularExpressions.Regex.Matches(say.Substring(9), @"\b[A-E]\b").Where(_ => round < 4).Select(m => m.Value[0]).ToArray(); int accepted = 0; var words = new HashSet<string>();
                    foreach (var o in Arrange("01234"))
                    {
                        string row = string.Concat(o.Select(c => letters[c - '0'])); var at = named.Select(c => row.IndexOf(c)).OrderBy(i => i).ToArray();
                        bool ok = round == 0 || round == 4 || round == 1 && at[2] == at[0] + 2 || round == 2 && at[1] != at[0] + 1 || round == 3 && at[0] == 0 && at[1] == 4;
                        if (!ok || seed < 4) { foreach (char c in o) b.Press("learner" + c); int now = int.Parse(b.Read("Rows on the board")); Is(now == accepted + (ok ? 1 : 0), $"seed {seed}, {row}: {b.E.Message}"); if (!ok) Is(b.E.Message.Contains("break") || b.E.Message.Contains("does not go"), b.E.Message); if (ok) accepted++; b.Press("clear"); }
                        if (ok) words.Add(row);
                    }
                    Is(named.Length == new[] { 0, 3, 2, 2, 0 }[round], "named: " + say); b.E.Record(); Is(b.E.Table.Rows.Count == round, "nothing to record yet"); int opened = 0; string plan = "";
                    foreach (int p in new[] { 0, 1, 2 }) for (int x = 1; x <= 6; x++) for (int y = 1; y <= 5; y++)
                    {
                        if (opened > 0 || round == 0 && (y > 1 || p > 0)) continue; b.Set("a", x); if (round > 0) { b.Set("b", y); ((LabChoice)b.E.Controls.First(c => c.Id == "plan")).Set(p); } b.Press("open"); if (b.E.Message.StartsWith("The board stays empty")) continue; opened++;
                        double v = Fact(x) * Fact(y); if (round > 0) v = p == 0 ? v : p == 1 ? 120 - v : (double)Fact(x) / Fact(y); Close(v, words.Count, 0, $"seed {seed}, round {round + 1}: the calculation"); plan = $"{x} {y} {p}";
                    }
                    Is(opened == 1, $"round {round + 1}: opened {opened}"); b.Wait(0.1); int shown = Cells(c => !grey.Contains(c));
                    if (round == 4) { Is(shown == 600 && Cells(c => grey.Contains(c)) == 0, "120 rows in two colours"); b.Pick("paint", "One colour").Wait(0.1); shown = Cells(c => !grey.Contains(c)); }
                    Is(shown == 5 * words.Count && Cells(c => grey.Contains(c)) == 600 - shown, $"seed {seed}, round {round + 1}: {shown} cells for {words.Count} orders"); if (round > 0) { string f = System.Text.RegularExpressions.Regex.Replace(b.E.Formula().Trim('`'), @"col\(\w+ ; (\d!)\)", "$1"); Close(Expr.Read(f.Split('=')[0]).Value, words.Count, 0, f); Is(f.EndsWith($"= {words.Count}"), f); }
                    // The dark frame goes round the learner's own row.
                    if (b.E.Controls.First(c => c.Id == "clear").Visible()) b.Press("clear"); foreach (int i in new[] { 1, 3, 0, 2, 4 }) b.Press("learner" + i); b.Wait(2.5);
                    var frame = s.Shapes.First(x => x.Colour == "0F172A" && x.Bright); if (frame.Visible) { double Mid(Shape x, int k) { var q = Enumerable.Range(0, x.Points.Length / 3).Select(i => x.Points[3 * i + k]).ToArray(); return (q.Min() + q.Max()) / 2; } double fy = Mid(frame, 1), fx = Mid(frame, 0); var tint = Enumerable.Range(0, 5).Select(i => s.Props.First(q => q.Tap == "learner" + i)["Shirt"].Colour).ToArray(); var inside = new List<(double x, string c)>(); foreach (var x in s.Shapes.Where(q => q.Visible && q.Bright && q != frame && !grey.Contains(q.Colour))) for (int i = 0; i + 11 < x.Points.Length; i += 12) { double cx = (x.Points[i] + x.Points[i + 3] + x.Points[i + 6] + x.Points[i + 9]) / 4, cy = (x.Points[i + 1] + x.Points[i + 4] + x.Points[i + 7] + x.Points[i + 10]) / 4; if (Math.Abs(cy - fy) < 0.1 && Math.Abs(cx - fx) < 0.7) inside.Add((cx, x.Colour)); } if (inside.Count > 0) Is(inside.OrderBy(q => q.x).Select(q => q.c).SequenceEqual(new[] { 1, 3, 0, 2, 4 }.Select(i => tint[i])), $"seed {seed}, round {round + 1}: the frame is round another row"); }
                    var seated = Enumerable.Range(0, 5).Select(i => s.Props.First(q => q.Tap == "learner" + i)).OrderBy(q => q.At.X).Select(q => q.Tap).ToArray(); Is(string.Concat(seated.Select(q => q.Last())) == "13024", "the learners sit in this order: " + string.Concat(seated)); Is(s.Props.Where(q => q.Tap != "").All(q => q.At.Z > 2 && q.At.Y > 0), "on their chairs");
                    b.Record(); Close(b.E.Table.Rows[round][2].Number, words.Count, 0, "the table"); if (round < 4) b.Press("next"); else Is(!b.E.Controls.First(c => c.Id == "next").Visible(), "the last round");
                }
                b.E.DeleteRow(1); b.Press("next").Wait(0.1); Is(b.E.Message.StartsWith("Round 2."), "a deleted round comes back: " + b.E.Message);
            }
        });
        yield return ("seats-in-a-row: the answers agree with a list of all the orders", () =>
        {
            var known = new Dictionary<string, double>(); double Many(string what, Func<double> count) => known.TryGetValue(what, out double v) ? v : known[what] = count();
            // Every order of n places, without a formula: how many pass the test. The letters a, b, c ... are different people.
            double Pass(int n, Func<string, bool> ok) => Arrange("abcdefgh".Substring(0, n)).Count(ok); bool Block(string o, string who) { var at = who.Select(c => o.IndexOf(c)).ToArray(); return at.Max() - at.Min() == who.Length - 1; }
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("seats-in-a-row", seed); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; int[] N(string c) => NumbersList(b.Q(c).Ask).Select(v => (int)v).ToArray(); string at = $"seed {seed}: ";
                int n = N("All in a row")[0]; Close(A("All in a row"), Many("all" + n, () => Pass(n, _ => true)), 0, at + "all");
                var c = N("One block"); Is(c[0] == c[1] && c[2] < c[0] - 1, at + "cars"); Close(A("One block"), Many($"cars{c[0]},{c[2]}", () => Pass(c[0], o => Block(o, "abcdefgh".Substring(0, c[2])))), 0, at + "taxis");
                int p = N("Not next to each other")[0]; Close(A("Not next to each other"), Many("photo" + p, () => Pass(p, o => !o.Contains("ab") && !o.Contains("ba"))), 0, at + "photo");
                var g = N("A rule for the ends"); Close(A("A rule for the ends"), Many($"girls{g[0]},{g[1]}", () => Pass(g[0] + g[1], o => o[0] - 'a' < g[0] && o[o.Length - 1] - 'a' < g[0])), 0, at + "girls");
                string word = b.Q("Equal letters, as the same").Ask.Split(' ').First(w => w.Length > 5 && w.All(char.IsUpper)); Is(b.Q("Equal letters, as different letters").Ask.Contains(word), at + word); Close(A("Equal letters, as different letters"), Many("different" + word, () => Pass(word.Length, _ => true)), 0, at + "different"); Close(A("Equal letters, as the same"), Many("same" + word, () => Arrange("abcdefgh".Substring(0, word.Length)).Select(o => string.Concat(o.Select(q => word[q - 'a']))).Distinct().Count()), 0, at + word);
                var k = N("Probability with blocks"); string all = "abcdefgh"; int d = k[0], e = k[1], s = k[2]; Close(A("Probability with blocks"), Many($"concert{d},{e},{s}", () => Pass(d + e + s, o => Block(o, all.Substring(0, d)) && Block(o, all.Substring(d, e)) && Block(o, all.Substring(d + e, s))) / Pass(d + e + s, _ => true)), 1e-12, at + "concert");
                Is(b.E.Total == 16, "16 marks"); foreach (var q in b.E.Questions) foreach (var x in q.Slips) foreach (var y in q.Slips) Is(x.Code == y.Code || !q.Reply.Same(x.Typed(), y.Typed()), $"{at}{q.Concept}: {x.Code} and {y.Code} are the same number, so the help may be wrong"); if (seed > 12) continue;
                // An earlier wrong answer still earns the marks of the division.
                var q1 = b.Q("Equal letters, as different letters"); var q2 = b.Q("Equal letters, as the same"); int wrong = word.Length == 7 ? 5080 : 744; q1.Type($"{wrong}"); q1.Type($"{wrong}"); q2.Type($"{wrong / (word == "BANANA" ? 12 : 4)}"); Is(q2.Got == 2, $"{at}{word}: {q2.Got} marks, {q2.Feedback}");
            }
        });
        yield return ("seats-in-a-row: the pictures of the questions show what the text says", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("seats-in-a-row", seed); var s = b.E.Scene; int Cells(bool grey) => s.Shapes.Where(x => x.Visible && x.Bright && x.Colour != "0F172A" && (x.Colour == "DDE1E6" || x.Colour == "B4BCC6") == grey).Sum(x => x.Points.Length / 12);
                void See(string c) { b.Q(c).Show(); b.Wait(4); } string Row() => string.Concat(s.Props.Where(q => q.Tap != "" && q.At.Z > 2).OrderBy(q => q.At.X).Select(q => q.Tap.Last()));
                See("Not next to each other"); int apart = Arrange("01234").Count(o => !o.Contains("01") && !o.Contains("10")); Is(Cells(false) == 5 * apart && Cells(true) == 600 - 5 * apart, $"{Cells(false)} cells"); Is(Row() == "02134", Row());
                See("Probability with blocks"); int groups = Arrange("01234").Count(o => (o.Contains("01") || o.Contains("10")) && (o.Contains("23") || o.Contains("32"))); Is(Cells(false) == 5 * groups && Cells(true) == 600 - 5 * groups, $"{Cells(false)} cells"); Is(Row() == "01234", Row());
                foreach (string c in new[] { "Equal letters, as different letters", "Equal letters, as the same" })
                {
                    See(c); var hung = s.Props.Where(q => q.Visible && q.Model.Name == "ProbabilityShirt").OrderBy(q => q.At.X).ToArray(); string word = string.Concat(s.Signs.Where(q => q.Visible && q.Parent?.Model.Name == "ProbabilityShirt").OrderBy(q => q.Parent.At.X).Select(q => q.Text)); Is(b.Q(c).Ask.Contains(word) && hung.Length == word.Length, word);
                    Is(hung.Select(q => q["Shirt"].Colour).Distinct().Count() == (c.EndsWith("same") ? word.Distinct().Count() : word.Length), "colours"); if (c.EndsWith("same")) for (int i = 0; i < word.Length; i++) for (int j = 0; j < i; j++) Is((word[i] == word[j]) == (hung[i]["Shirt"].Colour == hung[j]["Shirt"].Colour), "equal letters have equal colours");
                }
                See("One block"); Is(Row() == "30124" && Cells(false) + Cells(true) == 0, Row()); See("A rule for the ends"); Is(Row() == "01", Row()); See("All in a row"); Is(Row() == "20", Row());
                b.Press("back").Wait(3); Is(Row() == "" && Cells(false) + Cells(true) == 0 && b.E.Message.StartsWith("Round 1."), "back to the round");
            }
        });
    }
    /// <summary>Every order of these letters, one after the other, made by putting each letter into every place.</summary>
    static IEnumerable<string> Arrange(string of) => of.Length < 2 ? new[] { of } : Arrange(of.Substring(1)).SelectMany(o => Enumerable.Range(0, of.Length).Select(i => o.Insert(i, of.Substring(0, 1))));
    static long Fact(int n) => n < 2 ? 1 : n * Fact(n - 1);
}
