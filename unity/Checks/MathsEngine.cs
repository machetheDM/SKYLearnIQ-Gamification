// Checks the parts of the engine that Mathematics uses: notation, answers, steps, gaps, grips and the plane.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static void Judge(Reply r, string typed, Judged want, string code = null)
    { var v = r.Judge(typed); Is(v.Is == want && (code == null || v.Code == code), $"'{typed}' for {r.Model} was {v.Is} {v.Code} ({v.Help}), not {want} {code}"); }

    public static IEnumerable<(string, Action)> MathsEngine()
    {
        yield return ("maths: expressions have the right value", () =>
        {
            foreach (var (t, v) in new[]
            {
                ("3/4", 0.75), ("-2^2", -4), ("(-2)^2", 4), ("2 + 3*4", 14), ("2sqrt(3)/2", Math.Sqrt(3)), ("√5", Math.Sqrt(5)), ("√(9+16)", 5), ("root(3;-8)", -2), ("(-8)^(1/3)", -2), ("(-8)^(2/3)", 4), ("8^(-2/3)", 0.25),
                ("1/2*6", 3), ("12/2/3", 2), ("2,5", 2.5), ("2.5", 2.5), ("12 500,25", 12500.25), ("sin 30°", 0.5), ("sin(30)", 0.5), ("cos^2 30° + sin^2 30°", 1), ("2sin 15°cos 15°", 0.5), ("tan 45", 1), ("sin -30°", -0.5),
                ("log_2 8", 3), ("log 100", 2), ("log(100)/log(10)", 2), ("5!", 120), ("25%", 0.25), ("2^-1", 0.5), ("2^3^2", 512), ("|3 - 5|", 2), ("½", 0.5), ("3²", 9), ("2⁻³", 0.125), ("2π", 2 * Math.PI), ("(1+0,08/12)^12", Math.Pow(1 + 0.08 / 12, 12)), ("−3", -3), ("2(3+4)", 14), ("1/2(4)", 2), ("10000", 10000), ("3 : 4", 0.75)
            }) Close(Expr.Read(t).Value, v, 1e-9, t);
            foreach (var bad in new[] { "", "2+", "(3", "3)", "*4", "sin", "2..5+", "()", "√" }) { bool ok = false; try { double v = Expr.Read(bad).Value; } catch (MathError) { ok = true; } Is(ok, "should not be read: " + bad); }
            Is(Expr.Same(Expr.Read("2x(x-3)"), Expr.Read("2x^2 - 6x")) && !Expr.Same(Expr.Read("2x(x-3)"), Expr.Read("2x^2 - 6")), "2x(x − 3)");
            Close(Expr.Read("sin^2 135°").Value, 0.5, 1e-9, "the space after a power ends it"); Close(Expr.Read("2^3 100").Value, 800, 1e-9, "2³ · 100"); Close(Expr.Read("1 250").Value, 1250, 1e-9, "thousands");
            Is(Expr.Same(Expr.Read("sin 2x"), Expr.Read("2sin x cos x")) && Expr.Same(Expr.Read("1/2x"), Expr.Read("x/2")) && Expr.Same(Expr.Read("xy"), Expr.Read("y x")) && Expr.Same(Expr.Read("x^(1/2)"), Expr.Read("√x")), "equal forms");
        });
        yield return ("maths: exact answers", () =>
        {
            var r = Reply.Exact("3/4", simplest: true);
            foreach (var ok in new[] { "3/4", "0,75", "0.75", "x = 3/4", " 3 / 4 ", "-3/-4" }) Judge(r, ok, Judged.Right);
            Judge(r, "6/8", Judged.Unread); Judge(r, "-3/4", Judged.Wrong, "sign"); Judge(r, "0,7", Judged.Wrong); Judge(r, "abc", Judged.Unread); Judge(r, "", Judged.Unread);
            Judge(Reply.Exact("16/3"), "5,33", Judged.Wrong, "rounded"); Judge(Reply.Exact("16/3", rounded: 2), "5,33", Judged.Right); Judge(Reply.Exact("6sqrt(2)", simplest: true), "√72", Judged.Unread); Judge(Reply.Exact("6sqrt(2)", simplest: true), "6√2", Judged.Right); Judge(Reply.Exact("6sqrt(2)"), "√72 units", Judged.Right); Judge(Reply.Exact("2^-24"), "(1/2)^24", Judged.Right);
        });
        yield return ("maths: rounded answers and money", () =>
        {
            var r = Reply.Rounded(35.2644); Is(r.Model == "35,26", r.Model);
            foreach (var ok in new[] { "35,26", "35.26°", "θ = 35,26°", "35,264" }) Judge(r, ok, Judged.Right);
            Judge(r, "35,3", Judged.Wrong, "rounded-early"); Judge(r, "35,28", Judged.Wrong, "rounded-early"); Judge(r, "-35,26", Judged.Wrong, "sign"); Judge(r, "54,74", Judged.Wrong);
            var m = Reply.Money(12500.254); Is(m.Model == "R12\u00a0500,25", m.Model);
            foreach (var ok in new[] { "R12 500,25", "12500.25", "R 12 500,25", "12,500.25", "R12500,25", "12500,26" }) Judge(m, ok, Judged.Right);
            Judge(m, "12510", Judged.Wrong, "rounded-early"); Judge(m, "R13 000", Judged.Wrong);
        });
        yield return ("maths: expressions and equations in any form", () =>
        {
            var e = Reply.Expression("6x^2 - 4/x^3");
            foreach (var ok in new[] { "6x^2 - 4x^-3", "6x² − 4/x³", "f'(x) = 6x^2 - 4/x^3", "2(3x^2 - 2x^(-3))" }) Judge(e, ok, Judged.Right);
            Judge(e, "6x^2 - 4x^3", Judged.Wrong); Judge(e, "6t^2", Judged.Unread);
            var f = Reply.Expression("(x-2)(x+3)", Form.Factors); Judge(f, "(x+3)(x-2)", Judged.Right); Judge(f, "x^2+x-6", Judged.Unread); Judge(f, "(x+2)(x-3)", Judged.Wrong);
            var full = Reply.Expression("3(x-5)(x+5)", Form.Full); foreach (var ok in new[] { "3(x+5)(x-5)", "(x-5)(3)(x+5)", "-3(5-x)(x+5)" }) Judge(full, ok, Judged.Right); foreach (var early in new[] { "3(x^2-25)", "(3x-15)(x+5)" }) { Judge(full, early, Judged.Wrong); Is(full.Judge(early).Code == "not-fully" && full.Judge(early).Part == 0.5, early); } Judge(full, "3x^2-75", Judged.Unread); Judge(full, "3(x-5)^2", Judged.Wrong);
            var power = Reply.Expression("2x(x+3)^2", Form.Full); Judge(power, "2x(x+3)(x+3)", Judged.Right); Judge(power, "2(x+3)(x^2+3x)", Judged.Wrong); Judge(power, "2x(x^2+6x+9)", Judged.Wrong);
            var tidy = Reply.Expression("3x^2+7x", Form.Simplest); Judge(tidy, "7x+3x^2", Judged.Right); Judge(tidy, "5x^2+3x-2x^2+4x", Judged.Unread); Judge(tidy, "x(3x+7)", Judged.Unread); Judge(tidy, "10x^2", Judged.Wrong);
            var part = Reply.Expression("(x-4)/x", Form.Simplest); foreach (var ok in new[] { "(x-4)/x", "(-4+x)/x", "1-4/x" }) Judge(part, ok, Judged.Right); Judge(part, "(x^2-16)/(x^2+4x)", Judged.Unread); Judge(part, "((x-4)(x+4))/(x(x+4))", Judged.Unread); Judge(part, "-4/x", Judged.Wrong);
            var whole = Reply.Expression("2(x-3)"); Judge(whole, "2x-6", Judged.Right); Judge(whole, "(2x^2-18)/(x+3)", Judged.Unread);
            var n = Reply.Expression("x^2 + x - 6", Form.NoBrackets); Judge(n, "x^2+x-6", Judged.Right); Judge(n, "(x-2)(x+3)", Judged.Unread);
            var l = Reply.Equation("y = -3/4 x + 5");
            foreach (var ok in new[] { "y = -3/4x + 5", "4y = -3x + 20", "3x + 4y - 20 = 0", "y - 5 = -0,75x", "f(x) = -3x/4 + 5" }) Judge(l, ok, Judged.Right);
            Judge(l, "y = 3/4x + 5", Judged.Wrong); Judge(l, "-3/4x + 5", Judged.Unread); Judge(Reply.Equation("y = 2x + 1", "y"), "2x - y + 1 = 0", Judged.Unread); Judge(Reply.Equation("y = 2x + 1", "y"), "y = 1 + 2x", Judged.Right);
            var c = Reply.Equation("(x - 2)^2 + (y + 3)^2 = 25");
            foreach (var ok in new[] { "(x-2)²+(y+3)²=25", "x^2 + y^2 - 4x + 6y - 12 = 0", "(2-x)^2 + (y+3)^2 = 5^2" }) Judge(c, ok, Judged.Right);
            Judge(c, "(x+2)^2+(y-3)^2=25", Judged.Wrong); Judge(c, "(x-2)^2+(y+3)^2=5", Judged.Wrong);
            var h = Reply.Equation("y = 4/(x - 1) + 2"); Judge(h, "(x-1)(y-2) = 4", Judged.Right); Judge(h, "y = 4/(x+1) + 2", Judged.Wrong); Judge(h, "y = 4/x-1 + 2", Judged.Wrong);
            var g = Reply.Equation("y = log_3 x"); Judge(g, "y = log x / log 3", Judged.Right); Judge(g, "x = 3^y", Judged.Right); Judge(g, "y = log_x 3", Judged.Wrong); Judge(Reply.Equation("y = 2^(x)"), "f^-1(x) = 2^x", Judged.Right); Judge(Reply.Equation("x = 3"), "x = 3", Judged.Right); Judge(Reply.Equation("x = 3"), "y = 3", Judged.Wrong);
        });
        yield return ("maths: points and values", () =>
        {
            var p = Reply.Point("(2 ; -3/2)");
            foreach (var ok in new[] { "(2 ; -3/2)", "(2;-1,5)", "2 ; −1,5", "A(2 ; -1.5)", "x = 2 ; y = -1,5", "x=2 and y=-3/2" }) Judge(p, ok, Judged.Right);
            Judge(p, "(-3/2 ; 2)", Judged.Wrong, "swapped"); Judge(p, "(2 ; 3/2)", Judged.Wrong, "one-coordinate"); Judge(p, "2", Judged.Unread);
            var v = Reply.Values("x = 1/2 or x = -3");
            foreach (var ok in new[] { "x = -3 or x = 1/2", "0,5 ; -3", "x=0,5 or x=−3", "-3, 1/2" }) Judge(v, ok, Judged.Right);
            Judge(v, "-3", Judged.Wrong, "value-missing"); Judge(v, "x = -1/2 or x = 3", Judged.Wrong, "sign"); Judge(v, "1/2 or -3 or 4", Judged.Wrong, "extra-value"); Judge(v, "1/2 or 4", Judged.Wrong, "one-value-wrong");
            Judge(Reply.Values("x = -0,28 or x = -1,52", 2), "x = -1,52 or x = -0,28", Judged.Right); Judge(Reply.Values("x = 2 + sqrt(3) or x = 2 - sqrt(3)"), "x = 2 ± √3", Judged.Right); Judge(Reply.Values("3 or -3"), "x = ±3", Judged.Right);
        });
        yield return ("maths: intervals and inequalities", () =>
        {
            var a = Reply.Interval("-1 < x <= 4");
            foreach (var ok in new[] { "-1<x<=4", "−1 < x ≤ 4", "x ∈ (-1 ; 4]", "(-1;4]", "x > -1 and x ≤ 4", "4 ≥ x > -1" }) Judge(a, ok, Judged.Right);
            Judge(a, "-1 ≤ x ≤ 4", Judged.Wrong, "end-points"); Judge(a, "x < -1 or x ≥ 4", Judged.Wrong); Judge(a, "5", Judged.Unread); Judge(a, "4 < x < -1", Judged.Wrong, "nothing-left");
            var b = Reply.Interval("x < -2 or x > 1/2");
            foreach (var ok in new[] { "x > 0,5 or x < -2", "x ∈ (-∞ ; -2) ∪ (1/2 ; ∞)", "-2 > x or 1/2 < x" }) Judge(b, ok, Judged.Right);
            Judge(b, "-2 < x < 1/2", Judged.Wrong, "wrong-side"); Judge(b, "x < -2", Judged.Wrong);
            Judge(Reply.Interval("y ∈ ℝ"), "RR", Judged.Right); Judge(Reply.Interval("x != 3"), "x ∈ ℝ ; x ≠ 3", Judged.Right); Judge(Reply.Interval("x != 3"), "x < 3 or x > 3", Judged.Right); Judge(Reply.Interval("y >= -4"), "[-4 ; ∞)", Judged.Right); Judge(Reply.Interval("y >= -4"), "y ≥ −4", Judged.Right);
        });
        yield return ("maths: general solutions", () =>
        {
            var g = Reply.General("x = 30° + k*360° or x = 150° + k*360°");
            foreach (var ok in new[] { "x = 30° + k.360° or x = 150° + k.360°".Replace("k.", "k·"), "x=150+360k or x=30+360k, k ∈ ℤ", "x = 30° + 360°k or x = -210° + 360°k", "x = 30° − k·360° or x = 150° + k360°" }) Judge(g, ok, Judged.Right);
            Judge(g, "x = 30° + k·360°", Judged.Wrong, "solution-missing"); Judge(g, "x = 30° or x = 150°", Judged.Wrong, "no-period"); Judge(g, "x = 30° + k·180° or x = 150° + k·180°", Judged.Wrong, "extra-solution"); Judge(g, "x = 40° + k·360°", Judged.Wrong);
            Judge(Reply.General("x = 60° + k*360° or x = -60° + k*360°"), "x = ±60° + k·360°, k ∈ ℤ", Judged.Right); Judge(Reply.General("x = 45° + k*180°"), "x = 45° + k·360° or x = 225° + k·360°", Judged.Right); Judge(Reply.General("x = 20,91° + k*180°"), "x = 20,9° + k·180°", Judged.Wrong); Judge(Reply.General("x = 20,91° + k*180°"), "x = 20,91° + k·180°", Judged.Right);
        });
        yield return ("maths: exact numbers and polynomials are written properly", () =>
        {
            void Text(string a, string b) => Is(a == b, $"{a} is not {b}");
            Text(new Fraction(6, -8).ToString(), "-3/4"); Text((new Fraction(1, 2) + new Fraction(1, 3)).ToString(), "5/6"); Text((new Fraction(3, 4) / new Fraction(3, 2)).ToString(), "1/2"); Text(Exact.Poly("x", 1, -5, 6), "x^2 - 5x + 6"); Text(Exact.Poly("x", -1, 0, 1), "-x^2 + 1"); Text(Exact.Poly("n", new Fraction(1, 2), 3, 0), "1/2 n^2 + 3n");
            Text(Exact.Root(72), "6sqrt(2)"); Text(Exact.Root(49), "7"); Text(Exact.Root(5), "sqrt(5)"); Text(Exact.Factor("x", -3), "(x + 3)"); Text(Exact.Factor("x", 0), "x"); Text(Exact.Factor("x", new Fraction(1, 2)), "(2x - 1)"); Text(Exact.Rand(12500), "R12\u00a0500,00"); Text(Exact.Point(2, new Fraction(-3, 2)), "(2 ; -3/2)");
            foreach (var (_, inside) in Enumerable.Range(1, 200).Select(n => Exact.Surd(n))) Is(Enumerable.Range(2, 13).All(k => inside % (k * k) != 0), "surds");
        });
        yield return ("maths: notation lays out without letters on top of each other, and the fonts have every sign", () =>
        {
            foreach (var t in new[]
            {
                "x = (-b +- sqrt(b^2 - 4ac))/(2a)", "sum_(k=1)^(n) (2k + 1)", "f'(x) = lim_(h->0) (f(x+h) - f(x))/h", "S_n = (a(r^n - 1))/(r - 1)", "root(3 ; 27x^4)", "tri ABC ||| tri DEF", "hat(A)_1 = hat(C)", "A hat(B) C = 90°", "((3/2))^x", "x ∈ [0° ; 360°]", "bar(x) = (sum x)/n",
                "sin(alpha + beta) = sin alpha cos beta + cos alpha sin beta", "(x-2)^2 + (y+3)^2 = 25", "1/2x", "3x/(2y)", "sin x/cos x", "log_(1/3) x", "col(DC2626 ; a)(x - p)^2 + q", "2^(x+1) * 4", "AB || CD", "AB perp CD", ":. x = 2", "P(A \"or\" B) = 0,75", "(x", "x)", "", "^", "/", "sqrt", "k ∈ ZZ", "f^-1(x)", "d/(dx)"
            })
            {
                foreach (var b in Notation.Lay(t).Append(Notation.One(t)))
                {
                    Is(Expr.Real(b.Width) && b.Width >= 0 && b.Up < 6 && b.Down < 6, t);
                    foreach (var r in b.Runs) { Is(r.X >= -0.01 && r.X + r.Width <= b.Width + 0.06, $"{t}: {r.Text} runs out of its box"); Is(r.Text.All(Widths.Has), $"{t}: the fonts have no {r.Text}"); Is(r.Y + 0.72 * r.Size <= b.Up + 0.02 && -r.Y <= b.Down + 0.02, $"{t}: {r.Text} is higher or lower than its box"); }
                    for (int i = 0; i < b.Runs.Count; i++) for (int j = 0; j < i; j++) { MathRun p = b.Runs[i], q = b.Runs[j]; double x = Math.Min(p.X + p.Width, q.X + q.Width) - Math.Max(p.X, q.X), y = Math.Min(p.Y + 0.5 * p.Size, q.Y + 0.5 * q.Size) - Math.Max(p.Y, q.Y); Is(x < 0.07 || y < 0.03, $"{t}: {p.Text} is on top of {q.Text}"); }
                }
            }
            Is(Notation.Lay("x^2 - 5x + 6 = 0").Length > 2 && Notation.Lay("x = -2").Length == 1, "a long line may break before + and =");
            Is(Notation.Words("Solve `x^2 >= 4`.") == "Solve x^2 ≥ 4.", Notation.Words("Solve `x^2 >= 4`."));
        });
        yield return ("maths: marks for typed answers, follow-through, steps and gaps", () =>
        {
            Question New(int marks) => new Question { Concept = "c", Ask = "a", Marks = marks, Reply = Reply.Exact("6"), Slips = { new Slip { Code = "half", Typed = () => "3", Help = "Double it." } } };
            var q = New(3); q.Type("?"); Is(q.Codes.Count == 0 && q.Feedback != "", "an answer that can't be read costs nothing"); q.Type("3"); Is(q.Codes[0] == "half" && q.Feedback == "Double it.", "slip"); q.Type("6"); Is(q.Closed && q.Got == 2, "second try");
            q = New(3); q.Follow = () => Reply.Exact("8"); q.Type("8"); Is(q.Closed && q.Got == 3 && q.Codes[0] == "follow-through", "follow-through");
            foreach (string near in new[] { "235", "237" }) { var v = Reply.Rounded(236, 0).Judge(near); Is(v.Is == Judged.Wrong && v.Code != "rounded-early", near + " payments is wrong"); } Is(Reply.Rounded(236, 0).Judge("236").Is == Judged.Right, "236 payments");
            foreach (string t in new[] { "x < 2", "x <= 2" }) { Is(Reply.Increasing("x < 2").Judge(t).Is == Judged.Right, t + ": both ends are right for increasing"); Is(Reply.Interval("x < 2").Judge(t).Is == (t == "x < 2" ? Judged.Right : Judged.Wrong), t); }
            var odd = New(3); odd.Follow = () => Reply.Exact("not a number at all ("); odd.Type("8"); Is(!odd.Closed && odd.Codes.Count == 1, "an earlier answer from which nothing follows doesn't stop the marking");
            Is(q.Missed, "marks for following through, but the answer itself is wrong"); q = New(3); q.Type("3"); Is(!q.Missed, "still open"); q.Type("6"); Is(q.Closed && !q.Missed, "a right answer at the second try isn't missed");
            q = new Question { Concept = "c", Ask = "a", Marks = 2, Reply = Reply.Point("(2; 5)") }; q.Type("(2; 4)"); q.Type("(2; 4)"); q.Type("(2; 4)"); Is(q.Closed && q.Got == 1 && q.Missed, $"one right coordinate has a mark, and later questions still use the point: {q.Closed} {q.Got}");
            var s = new Question { Marks = 4, Steps = new Steps { Lines = new[] { "a", "b", "c", "d" }, Extra = new[] { "e" }, Rank = new[] { 0, 0, 1, 2 } } }; s.Shuffle(new Random(1));
            int I(string line) => Array.IndexOf(s.Steps.Shown, line); s.Place(new[] { I("b"), I("a"), I("d"), I("c") }); Is(!s.Closed && s.Codes[0] == "order", "order"); s.Place(new[] { I("b"), I("a"), I("c"), I("d") }); Is(s.Closed && s.Got == 2, "steps");
            var g = new Question { Marks = 4, Gaps = new Gaps { Rows = new[] { "x | [0]", "y | [1]" }, All = new[] { new Gap("p", "q"), new Gap("r", "s", "t") } } }; g.Shuffle(new Random(2));
            int R(int i) => g.Gaps.All[i].Right; g.Fill(new[] { R(0), -1 }); Is(g.Codes.Count == 0, "an empty gap costs nothing"); g.Fill(new[] { R(0), (R(1) + 1) % 3 }); Is(!g.Closed && g.Gaps.Marks[0] == 1 && g.Gaps.Marks[1] == -1, "gaps are marked"); g.Fill(new[] { R(0), R(1) }); Is(g.Closed && g.Got == 3, "gaps: " + g.Got);
        });
        yield return ("maths: the plane traces graphs, and keeps names apart", () =>
        {
            var scene = new Scene(); var p = new Plane(scene, -5, 5, -5, 5); p.Fill();
            var h = p.Trace(x => 2 / (x - 1) + 1, -5, 5); Is(h.Count == 2 && h[0].All(q => q.x < 1) && h[1].All(q => q.x > 1), "a hyperbola has two parts"); Is(h.SelectMany(x => x).All(q => q.y >= -5 - 1e-6 && q.y <= 5 + 1e-6), "inside the window");
            var t = p.Trace(x => Expr.Read("tan(36x)").At(_ => x), -5, 5); Is(t.Count == 3 || t.Count == 4 || t.Count == 5, "tan: " + t.Count);
            var l = p.Trace(x => Math.Log(x) / Math.Log(2), -5, 5); Is(l.Count == 1 && l[0][0].y < -4.9 && l[0][0].x > 0, "log starts at its asymptote");
            var r = p.Trace(x => Math.Sqrt(x - 1), -5, 5); Is(r.Count == 1 && Math.Abs(r[0][0].x - 1) < 1e-6, "a root starts at its end point");
            p.Curve("2563EB", x => x * x - 3); for (int i = 0; i < 6; i++) p.Spot("DC2626", i * 0.6 - 1.5, 1 + i % 2 * 0.3, $"`P_{i}({i} ; {i})`"); foreach (var (w, hi) in new[] { (680.0, 584.0), (390.0, 320.0) }) { scene.View(w, hi); p.Fill(); scene.Step(0.02); Is(p.Overlap() < 20, $"names cover each other at {w}: {p.Overlap()}"); }
        });
        yield return ("maths: removing a row never closes the questions", () =>
        {
            foreach (var e in Catalogue.All.Select(make => make()).OfType<MathsActivity>().Where(e => e.Questions.Count > 0))
            {
                var row = new Cell[e.Table.Columns.Length]; for (int i = 0; i < row.Length; i++) row[i] = 1;
                while (e.Table.Rows.Count < Math.Max(e.Table.Needed, e.Table.MaxRows)) { e.Table.Rows.Add(row); e.DeleteRow(0); Is(e.Table.Rows.Count < e.Table.Needed || e.QuestionsOpen, e.Id); if (!e.CanDelete && e.Table.Rows.Count >= e.Table.MaxRows) break; if (e.Table.Rows.Count == e.Table.MaxRows - 1 && e.QuestionsOpen) break; }
                Is(e.QuestionsOpen, e.Id + ": the questions are closed");
            }
        });
        yield return ("maths: a finger finds and drags a grip, and taps a region", () =>
        {
            var scene = new Scene(); var p = new Plane(scene, -5, 5, -5, 5); double gx = 0, gy = 0; var grip = p.Grip("g", "grip", 1, 2, (x, y) => { gx = x; gy = y; }); p.Fill(); scene.Step(0.02);
            var eye = new V3(0, 0, -20); Is(scene.Pick(eye, grip.At - eye, 0.02) == "drag g" && scene.Pick(eye, new V3(0, 0, 1), 0.02) == "", "pick"); scene.Drag("g", eye, p.At(-2.1, 3.4, 8) - eye); Close(gx, -2, 1e-6, "x snaps"); Close(gy, 3.5, 1e-6, "y snaps");
            var late = p.Spot("DC2626", 1, 1); late.Visible = false; scene.Step(0.02); late.Visible = true; scene.Step(0.02); Is(late.Shape.Points.Length > 0 && late.Shape.Visible, "a point that is hidden at first is drawn later");
            var area = p.Polygon("2563EB", "2563EB", (-1, -1), (-1, -3), (-3, -3), (-3, -1)); scene.Step(0.02); area.Fill.Tap = "area"; Is(scene.Pick(eye, p.At(-2, -2) - eye, 0.02) == "tap area", "tap"); Is(scene.Pick(eye, p.At(2, -2) - eye, 0.02) == "", "outside");
            var dent = new Shape().Fill(new[] { new V3(0, 0, 0), new V3(4, 0, 0), new V3(4, 4, 0), new V3(2, 1, 0), new V3(0, 4, 0) }, new V3(0, 0, -1)); double sum = 0; for (int i = 0; i < dent.Triangles.Length; i += 3) { V3 P(int k) => new V3(dent.Points[dent.Triangles[i + k] * 3], dent.Points[dent.Triangles[i + k] * 3 + 1], 0); sum += V3.Cross(P(1) - P(0), P(2) - P(0)).Length / 2; } Close(sum, 10, 1e-9, "a shape with a dent");
        });
    }
}
