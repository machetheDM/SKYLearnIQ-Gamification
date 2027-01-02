// Tests of the questions of one mark for the mock papers of Grade 9. Every answer is worked out again here from the words of the question.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static double BankValue(string maths, double x = 0, double y = 0) => Expr.Read(maths).At(v => v == "x" ? x : v == "y" ? y : v == "n" ? x : throw new Exception("There is a letter " + v + " in " + maths));
    /// <summary>The numbers of a text as they are written: 12 500 is one number, 2,5 is 2.5, and a minus sign counts.</summary>
    static double[] BankNumbers(string text) => NumbersSigned(Regex.Replace(Regex.Replace(text.Replace("`", ""), @"(?<=\d)[\u00a0\u2009\u202f ](?=\d{3}(?!\d))", ""), @"(?<=\d),(?=\d)", ".").Replace("R", " "));
    static long BankGcd(long a, long b) => b == 0 ? a : BankGcd(b, a % b);

    /// <summary>The answer as a number, worked out again from the words. The answers that are words, expressions or points have their own checks below.</summary>
    static readonly Dictionary<string, Func<double[], string, double>> BankAnswers = new Dictionary<string, Func<double[], string, double>>
    {
        ["lcm"] = (n, t) => Enumerable.Range(1, 9999).First(i => i % n[0] == 0 && i % n[1] == 0), ["hcf"] = (n, t) => Enumerable.Range(1, 99).Last(i => n[0] % i == 0 && n[1] % i == 0),
        ["ratio-share"] = (n, t) => n[0] / (n[1] + n[2]) * n[2], ["inverse-proportion"] = (n, t) => n[0] * n[1] / n[2], ["simple-interest"] = (n, t) => n[0] * n[1] / 100 * n[2], ["discount"] = (n, t) => n[0] * (100 - n[1]) / 100,
        ["part-of-a-part"] = (n, t) => n[0] / n[1] * (1 - n[2] / n[3]), ["temperature"] = (n, t) => n[1] - n[0],
        ["powers-multiplied"] = (n, t) => Enumerable.Range(1, 30).First(k => Math.Abs(Math.Pow(n[0], k) / (Math.Pow(n[0], Math.Abs(BankExponent(t, 0))) * Math.Pow(n[0], Math.Abs(BankExponent(t, 1)))) - 1) < 1e-9),
        ["exponent-zero"] = (n, t) => BankValue(Regex.Match(t, "`([^`]*x\\^0[^`]*)`").Groups[1].Value, 7), ["next-term"] = (n, t) => 2 * n[3] - n[2], ["next-term-ratio"] = (n, t) => n[3] * n[3] / n[2],
        ["which-term"] = (n, t) => { var rule = Regex.Match(t, "T_n = ([^`]*)`").Groups[1].Value; return Enumerable.Range(1, 99).First(i => BankValue(rule, i) == n.Last()); },
        ["term-of-square-rule"] = (n, t) => BankValue(Regex.Match(t, "T_n = ([^`]*)`").Groups[1].Value, double.Parse(Regex.Match(t, "T_(\\d+)").Groups[1].Value)), ["matches"] = (n, t) => { double all = n[1]; for (int i = 2; i <= n[3]; i++) all += n[2]; return all; },
        ["use-a-rule"] = (n, t) => BankRule(t), ["square-of-negative"] = (n, t) => BankRule(t), ["output-to-input"] = (n, t) => { var rule = Regex.Match(t, "`y = ([^`]*x[^`]*)`").Groups[1].Value; return Enumerable.Range(-50, 101).First(i => BankValue(rule, i) == n.Last()); },
        ["flow-diagram"] = (n, t) => n[2] * n[0] - n[1], ["coefficient"] = (n, t) => { var e = Regex.Match(t, "in `([^`]*)`").Groups[1].Value; return (BankValue(e, 1) + BankValue(e, -1)) / 2 - BankValue(e, 0); },
        ["degree"] = (n, t) => Regex.Matches(t, "\\^(\\d+)").Cast<Match>().Max(m => double.Parse(m.Groups[1].Value)), ["substitute"] = (n, t) => BankValue(Regex.Match(t, "value of `([^`]*)`").Groups[1].Value, BankNumbers(Regex.Match(t, "`x = ([^`]*)`").Groups[1].Value)[0]),
        ["consecutive"] = (n, t) => Enumerable.Range(1, 999).First(i => i + i + 1 + i + 2 == n.Last()), ["straight-line"] = (n, t) => 180 - n[0] - n[1], ["around-a-point"] = (n, t) => (360 - n[1]) / (1 + n[0]),
        ["triangle-sum"] = (n, t) => 180 - n[0] - n[1], ["triangle-equation"] = (n, t) => 180 / (1 + (n.Length > 1 ? n[0] : 1) + n.Last()), ["quadrilateral-sum"] = (n, t) => 360 - n[0] - n[1] - n[2], ["parallelogram-angle"] = (n, t) => t.Contains("`hat(C)`") ? n[0] : 180 - n[0],
        ["rhombus-diagonal"] = (n, t) => 180 - 2 * n[0], ["similar-side"] = (n, t) => n[1] * n[2] / n[0], ["similar-angles"] = (n, t) => 180 - n[1] - n[2],
        ["hypotenuse"] = (n, t) => Math.Sqrt(n[0] * n[0] + n[1] * n[1]), ["short-side"] = (n, t) => Math.Sqrt(n[0] * n[0] - n[1] * n[1]), ["area-trapezium"] = (n, t) => n[2] * n[0] + n[2] * (n[1] - n[0]) / 2, ["area-triangle"] = (n, t) => { var s = n.Sum() / 2; return Math.Sqrt(s * (s - n[0]) * (s - n[1]) * (s - n[2])); },
        ["square-units"] = (n, t) => n[0] * (t.Contains("km²") ? 1e6 : 1e4), ["square-area-to-perimeter"] = (n, t) => 4 * Math.Sqrt(n[0]), ["circle-area"] = (n, t) => Math.PI * n[0] * n[0] / 4, ["circumference"] = (n, t) => Math.PI * 2 * n[0],
        ["mean"] = (n, t) => n.Average(), ["median-even"] = (n, t) => { var s = n.OrderBy(x => x).ToArray(); return (s[2] + s[3]) / 2; }, ["range"] = (n, t) => n.Max() - n.Min(), ["missing-value"] = (n, t) => 4 * n[0] - n[1] - n[2] - n[3], ["pie-angle"] = (n, t) => 3.6 * n[0],
        ["one-event"] = (n, t) => n[0] / (n[0] + n[1] + n[2]), ["not-event"] = (n, t) => 1 - n[0] / n[1], ["relative-frequency"] = (n, t) => n[1] / n[0], ["expected-number"] = (n, t) => n[0] * Enumerable.Range(1, 6).Count(i => t.Contains("a 6") ? i == 6 : t.Contains("even") ? i % 2 == 0 : t.Contains("larger") ? i > 4 : i < 5) / 6,
        ["two-coins"] = (n, t) => new[] { "HH", "HT", "TH", "TT" }.Count(c => t.Contains("two heads") ? c == "HH" : t.Contains("one head") ? c[0] != c[1] : c == "TT") / 4.0, ["two-dice"] = (n, t) => { int k = 0; for (int i = 1; i <= 6; i++) for (int j = 1; j <= 6; j++) if (i + j == n[0]) k++; return k / 36.0; },
        ["count-outcomes"] = (n, t) => n[0] * n[1], ["two-draws"] = (n, t) => Math.Pow(n[0] / (n[0] + n[1]), 2), ["prism-volume"] = (n, t) => n[0] * n[1] * n[2], ["prism-surface"] = (n, t) => 2 * n[0] * n[1] + 2 * n[2] * (n[0] + n[1]), ["cube-surface"] = (n, t) => 6 * Math.Pow(Math.Cbrt(n[0]), 2),
        ["cylinder-volume"] = (n, t) => Math.PI * n[0] * n[0] * n[1], ["litres"] = (n, t) => n[0] * 1000, ["euler"] = (n, t) => n[0] + n[1] - 2, ["tent-volume"] = (n, t) => n[0] * n[1] * n[2] / 2, ["height-from-volume"] = (n, t) => n[2] / n[0] / n[1],
        ["count-edges"] = (n, t) => { int k = t.Contains("triangular") ? 3 : t.Contains("hexagonal") ? 6 : 4; bool pyramid = t.Contains("pyramid"); return t.Contains("FACES") ? pyramid ? k + 1 : k + 2 : t.Contains("EDGES") ? pyramid ? 2 * k : 3 * k : pyramid ? k + 1 : 2 * k; },
        ["scale-factor"] = (n, t) => n[1] / n[0], ["enlarged-perimeter"] = (n, t) => n[0] * n[1], ["enlarged-area"] = (n, t) => n[0] * n[1] * n[1], ["gradient-two-points"] = (n, t) => (n[3] - n[1]) / (n[2] - n[0]),
    };
    static int BankExponent(string t, int which) => int.Parse(Regex.Matches(t, "\\^(\\d+)")[which].Groups[1].Value);
    static double BankRule(string t) => BankValue(Regex.Match(t, "`y = ([^`]*)`").Groups[1].Value, BankNumbers(Regex.Match(t, "`x = ([^`]*)`").Groups[1].Value)[0]);

    /// <summary>The answers that are points: what the question does to its own point.</summary>
    static readonly Dictionary<string, Func<double[], string, (double, double)>> BankPoints = new Dictionary<string, Func<double[], string, (double, double)>>
    {
        ["reflect-x-axis"] = (n, t) => (n[0], -n[1]), ["reflect-y-axis"] = (n, t) => (-n[0], n[1]), ["reflect-y-is-x"] = (n, t) => (n[1], n[0]), ["translate"] = (n, t) => (n[0] - n[2], n[1] + n[3]), ["translate-back"] = (n, t) => (n[2] - n[0], n[3] + Math.Abs(n[1])),
        ["y-intercept"] = (n, t) => (0, BankValue(Regex.Match(t, "`y = ([^`]*)`").Groups[1].Value, 0)), ["x-intercept"] = (n, t) => { var r = Regex.Match(t, "`y = ([^`]*)`").Groups[1].Value; return (Enumerable.Range(-60, 121).First(i => BankValue(r, i) == 0), 0); },
    };

    /// <summary>Expressions in the question and in an answer, compared at a few values of the letters.</summary>
    static bool BankSame(string a, string b) => new[] { (2.3, 1.7), (-3.1, 0.4), (5.9, -2.2), (1.13, 3.3) }.All(p => Math.Abs(BankValue(a, p.Item1, p.Item2) - BankValue(b, p.Item1, p.Item2)) < 1e-6 * Math.Max(1, Math.Abs(BankValue(a, p.Item1, p.Item2))));
    /// <summary>What is between the ` signs of an option, or the option itself.</summary>
    static string BankMaths(string s) => s.Contains('`') ? s.Split('`')[1] : s;

    public static IEnumerable<(string, Action)> MathsGrade9Bank()
    {
        yield return ("maths: grade 9 bank: each item has its own name, a topic and an activity of the shelf", () =>
        {
            var all = Grade9Bank.All; Is(all.Select(i => i.Key).Distinct().Count() == all.Count && all.Select(i => i.Concept).Distinct().Count() == all.Count, "two items share a name");
            var shelf = Grade9Maths.Shelf; var ids = shelf.Items.Select(m => m()).Where(e => e is MathsActivity).Select(e => e.Id).Concat(shelf.Also.Keys).ToHashSet();
            foreach (var i in all) { Is(shelf.Order(i.Topic) >= 0 && ids.Contains(i.Activity) && i.Level >= 1 && i.Level <= 3, i.Key); MathsText(i.Key, i.Concept); }
            foreach (var t in shelf.Topics) { var (need, brief) = Grade9Paper.Share[t.Name]; var mine = all.Where(i => i.Topic == t.Name).ToArray(); Is(mine.Length >= need + 2 && mine.Count(i => i.Short) >= brief + 1, $"{t.Name} has {mine.Length} items for {need} places, and {mine.Count(i => i.Short)} for {brief} short ones"); }
            Is(Grade9Paper.Share.Values.Sum(s => s.all) == 90 && Grade9Paper.Share.Values.Sum(s => s.brief) == 30, "the shares");
        });
        for (int k = 0; k < 4; k++)
        {
            int part = k;
            yield return ($"maths: grade 9 bank: the words, the options and the answers, worked out again ({k + 1} of 4)", () =>
            {
                var left = new List<string>();
                foreach (var item in Grade9Bank.All.Where((_, i) => i % 4 == part)) try
                {
                    var random = new Random(item.Key.Length * 7 + 1); var asks = new HashSet<string>(); bool worked = false;
                    for (int n = 0; n < 120; n++)
                    {
                        var d = item.Draw(random); string at = $"{item.Key}: {d.Ask} [{d.Right}]"; asks.Add(d.Ask + d.Right); if (n == 0 && Environment.GetEnvironmentVariable("BANK") != null) Console.WriteLine($"BANK {item.Key} L{item.Level} | {d.Ask} | {string.Join(" / ", d.Options)} | {d.Why} | {string.Join(" / ", d.Wrong.Select(w => w.help))}"); Is(d.Reply != null == item.Short, at + " short or not");
                        foreach (string t in d.Options.Concat(d.Wrong.Select(w => w.help)).Append(d.Ask).Append(d.Why)) { MathsText(at, t); Is(!t.Contains("  ") && !t.Contains("--") && !t.Contains("+ -") && !Regex.IsMatch(t, @"(?<![\d,])1x(?!\w)|\b0x"), $"{at}: '{t}'"); }
                        Is(d.Why != "" && d.Ask != "" && d.Options.Length == 4 && d.Options.Distinct().Count() == 4 && d.Wrong.Length == 3 && d.Wrong[0].help != "", at + ": four options, help for the first wrong one, and a Why");
                        if (d.Reply != null) { Is(d.Reply.Judge(d.Reply.Model).Is == Judged.Right && d.Reply.Judge(d.Right).Is == Judged.Right, $"{at}: the model {d.Reply.Model}"); foreach (var w in d.Wrong) Is(d.Reply.Judge(w.text).Is == Judged.Wrong, $"{at}: {w.text} is not wrong"); }
                        var numbers = BankNumbers(d.Ask); string expr = Regex.Replace(Regex.Match(d.Ask, @"^(?:Simplify|Multiply|Factorise|Factorise fully|Factorise FULLY|Calculate): `([^`]*)`").Groups[1].Value, @"-: (\d+/\d+)", "/ ($1)"), equation = Regex.Match(d.Ask, @"^Solve for `x`: `([^`]*)`").Groups[1].Value;
                        if (expr != "") { worked = true; Is(BankSame(expr, BankMaths(d.Right)), $"{at}: not equal to {expr}"); foreach (var w in d.Wrong) Is(item.Key == "factorise-twice" && w == d.Wrong[0] || !BankSame(expr, BankMaths(w.text)), $"{at}: {w.text} is equal to {expr}"); }
                        else if (equation != "")
                        {
                            worked = true; var side = equation.Split('='); bool Fits(double x) => Math.Abs(BankValue(side[0], x) - BankValue(side[1], x)) < 1e-9; var mine = BankNumbers(Regex.Replace(d.Right, "x = ", " ")); Is(mine.Length > 0 && mine.All(Fits), at + ": the answer doesn't fit");
                            Is(mine.Length == Enumerable.Range(-200, 401).Count(x => Fits(x)), at + ": another answer fits too"); foreach (var w in d.Wrong) { var no = BankNumbers(Regex.Replace(w.text, "x = ", " ")); Is(w.text.Contains('/') || w.text.Contains("only") || no.Length != mine.Length || !no.All(Fits), $"{at}: {w.text} fits"); }
                        }
                        else if (BankAnswers.TryGetValue(item.Key, out var solve)) { worked = true; Close(Expr.Read(d.Right).Value, solve(numbers, d.Ask), 1e-6, at); }
                        else if (BankPoints.TryGetValue(item.Key, out var point)) { worked = true; var (x, y) = point(numbers, d.Ask); var p = BankNumbers(d.Right); Is(p[0] == x && p[1] == y, $"{at}: ({x} ; {y})"); }
                        else if (BankOther(item.Key, d)) worked = true;
                    }
                    Is(asks.Count >= 3, $"{item.Key} has only {asks.Count} different questions"); if (!worked) left.Add(item.Key + " has no check of its answer");
                }
                catch (Exception e) { left.Add(e.Message); }      // all the items at once, so that one run shows every mistake
                Is(left.Count == 0, string.Join("\n      ", left));
            });
        }
    }

    /// <summary>The other kinds of answer: options that are words, rules and lists. False when an item has no check.</summary>
    static bool BankOther(string key, BankDraft d)
    {
        string t = d.Ask, right = BankMaths(d.Right); var n = BankNumbers(t); string at = key + ": " + t + " [" + d.Right + "]"; var wrong = d.Wrong.Select(w => BankMaths(w.text)).ToArray(); var all = new[] { d.Right }.Concat(d.Wrong.Select(w => w.text)).ToArray();
        // For a question with one right option: the test must hold for the first option only.
        bool One(Func<string, bool> test) { Is(test(all[0]), at + ": the right option fails"); for (int i = 1; i < 4; i++) Is(!test(all[i]), $"{at}: '{all[i]}' is right too"); return true; }
        switch (key)
        {
            case "prime-factors": return One(s => { var f = BankMaths(s).Split("xx").Select(x => x.Trim().Split('^')[0]).ToArray(); return BankValue(BankMaths(s)) == n[0] && f.All(x => x == "2" || x == "3"); });
            case "ratio-units": return One(s => { var r = BankNumbers(s); return Math.Abs(r[0] / r[1] - n[0] / (100 * n[1])) < 1e-9 && BankGcd((long)r[0], (long)r[1]) == 1; });
            case "trip-time": return One(s => { var r = BankNumbers(s); return Math.Abs(r[0] * 60 + r[1] - n[0] / n[1] * 60) < 1e-9; });
            case "best-buy": { double Each(string s) { var r = BankNumbers(s); return r[1] / r[0]; } return One(s => Each(s) <= all.Min(Each) + 1e-9); }
            case "compound-formula": { double v = n[0]; for (int i = 0; i < n[1]; i++) v += v * n[2] / 100; return One(s => Math.Abs(BankValue(BankMaths(s)) - v) < 1e-6 * v); }
            case "kinds-of-numbers": { bool Rational(string s) { s = BankMaths(s); if (s == "pi") return false; var m = Regex.Match(s, "^sqrt\\((\\d+)\\)$"); return !m.Success || Math.Sqrt(int.Parse(m.Groups[1].Value)) % 1 == 0; } return One(s => Rational(s) == t.Contains(" RATIONAL")); }
            case "scientific-large": case "scientific-small": return One(s => { var r = BankMaths(s); return Math.Abs(BankValue(r) / n[0] - 1) < 1e-9 && BankValue(r.Split("xx")[0]) is double f && f >= 1 && f < 10; });
            case "equal-powers-added": { double v = 2 * Math.Pow(2, BankExponent(t, 0)); return One(s => BankValue(BankMaths(s)) == v); }
            case "general-term": case "square-pattern": return One(s => { var rule = Regex.Replace(BankMaths(s), "^T_n = ", ""); return Enumerable.Range(1, 4).All(i => BankValue(rule, i) == n[i - 1]); });
            case "rule-of-table": return One(s => { var rule = BankMaths(s).Substring(4); return Enumerable.Range(1, 4).All(i => BankValue(rule, i) == n[3 + i]); });
            case "dependent-variable": Is(new[] { "The cost", "The height of the water", "The pay" }.Contains(d.Right), at); return true;
            case "words-to-algebra": { double x = 3.7, v = t.Contains("product") ? n[0] * (x + n[1]) : n[1] * x - n[0]; return One(s => Math.Abs(BankValue(BankMaths(s), x) - v) < 1e-9); }
            case "area-with-x": { double x = 2.9; return One(s => Math.Abs(BankValue(BankMaths(s), x) - BankValue(t.Split('`')[1], x) * BankValue(t.Split('`')[3], x)) < 1e-9); }
            case "divide-by-monomial": case "cancel-a-bracket": { string e = t.Split('`')[1]; Is(BankSame(e, right) && wrong.All(w => !BankSame(e, w)), at); return true; }
            case "equation-from-ages": return One(s => { var side = BankMaths(s).Split('='); double k = n[0], sum = n[1], x = sum / (k + 1); return Math.Abs(BankValue(side[0], x) - BankValue(side[1], x)) < 1e-9; });
            case "flat-line": return One(s => { var side = BankMaths(s).Split(" = "); return t.Contains("parallel to the `x`-axis") ? side[0] == "y" && side[1] == $"{n[1]}" : side[0] == "x" && side[1] == $"{n[0]}"; });
            case "parallel-line": { double M(string s) { var r = BankMaths(s).Substring(4); return BankValue(r, 1) - BankValue(r, 0); } double m = M(t); return One(s => Math.Abs(M(s) - m) < 1e-9); }
            case "point-on-line": { string r = Regex.Match(t, "`y = ([^`]*)`").Groups[1].Value; return One(s => { var p = BankNumbers(s); return BankValue(r, p[0]) == p[1]; }); }
            case "falling-line": return One(s => { var r = BankMaths(s).Substring(4); return BankValue(r, 1) < BankValue(r, 0); });
            case "diagonals": Is(t.Contains(d.Right == "Rectangle" ? "don't cross at 90° " : "") && d.Right == (t.Contains("ONE") ? "Kite" : t.Contains("don't cross") ? "Rectangle" : t.Contains("not equally") ? "Rhombus" : "Square") || d.Right == "Rectangle" && t.Contains("don't cross at 90°"), at); return true;
            case "name-quadrilateral": Is(d.Right == (t.Contains("only one pair") ? "Trapezium" : t.Contains("four equal sides") ? "Rhombus" : t.Contains("next to each other") ? "Kite" : "Rectangle"), at); return true;
            case "kinds-of-triangles": { string a = n[2] > 90 || n.Max() > 90 ? "Obtuse-angled" : n.Max() == 90 ? "Right-angled" : "Acute-angled"; return One(s => s == a + " and " + (n.Distinct().Count() < 3 ? "isosceles" : "scalene")); }
            case "congruent-case": { int angles = Regex.Matches(t, "hat\\(\\w\\) = hat").Count; bool square = t.Contains("90°"); Is(d.Right == (square ? "RHS" : angles == 0 ? "SSS" : angles == 1 ? "SAS" : "AAS"), at); return true; }
            case "congruent-partner": { var m = Regex.Match(t, "tri (\\w+) == tri (\\w+)`.*long as (\\w\\w)"); string one = m.Groups[1].Value, two = m.Groups[2].Value, side = m.Groups[3].Value; return One(s => s == $"{two[one.IndexOf(side[0])]}{two[one.IndexOf(side[1])]}"); }
            case "similar-sizes": return One(s => { var r = BankNumbers(s); return Math.Abs(r[0] / n[0] - r[1] / n[1]) < 1e-9 && Math.Abs(r[1] / n[1] - r[2] / n[2]) < 1e-9; });
            case "right-angled-or-not": return One(s => { var r = BankNumbers(s); return r[0] * r[0] + r[1] * r[1] == r[2] * r[2]; });
            case "larger-sides": return One(s => BankNumbers(s)[0] == n[0] * n[0]);
            case "double-the-edges": { double k = t.Contains("twice") ? 2 : n[0]; return One(s => s != "It becomes twice as large" && BankNumbers(s)[0] == k * k * k); }
            case "translation-rule": return One(s => { var r = Regex.Match(BankMaths(s), @"-> \((.*) ; (.*)\)"); return BankValue(r.Groups[1].Value, n[0], n[1]) == n[2] && BankValue(r.Groups[2].Value, n[0], n[1]) == n[3]; });
            case "name-the-rule": { var r = Regex.Match(t, @"-> \((.*) ; (.*)\)`"); double x = BankValue(r.Groups[1].Value, 3, 1), y = BankValue(r.Groups[2].Value, 3, 1); return One(s => s.Contains("`x`-axis") ? (x, y) == (3, -1) : s.Contains("`y`-axis") ? (x, y) == (-3, 1) : s.Contains("y = x") ? (x, y) == (1, 3) : (x, y) == (3, 0)); }
            case "quadrant": return One(s => s == (n[0] > 0 ? n[1] > 0 ? "First" : "Fourth" : n[1] > 0 ? "Second" : "Third"));
            case "possible-probability": return One(s => { double v = BankValue(BankMaths(s).Replace("%", "/100")); return v < 0 || v > 1; });
            case "solid-from-net": Is(d.Right == (t.Contains("circles") ? "A cylinder" : t.Contains("three rectangles") ? "A triangular prism" : t.Contains("four triangles") ? "A square-based pyramid" : "A cube"), at); return true;
            case "platonic": Is(d.Right == (n[0] switch { 4 => "A tetrahedron", 6 => "A cube", 8 => "An octahedron", 12 => "A dodecahedron", _ => "An icosahedron" }), at); return true;
            case "best-graph": Is(d.Right == (t.Contains("part of") ? "A pie chart" : t.Contains("140") ? "A histogram" : t.Contains("hour to hour") ? "A broken-line graph" : "A scatter plot"), at); return true;
            case "outlier-effect": Is(d.Right == "The mean", at); return true;
            case "population": Is(d.Right.StartsWith("All the ") && t.Contains(d.Right.Substring(1)), at); return true;
            case "fair-sample": Is(d.Right.Contains("drawn by lot"), at); return true;
            default: return d.See != null;      // a question about a picture: the next test measures the picture
        }
    }
}
