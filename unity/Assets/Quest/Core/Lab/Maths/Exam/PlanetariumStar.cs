using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A star on the dome of a planetarium. From the middle of the floor it stands at the angle 2x, and from the edge at the angle x. So the dome shows the
    /// double angles: the height sin 2x is AP times sin x, and AP is 2cos x. The circle of radius 1 is drawn 3.4 units large.
    /// </summary>
    public class PlanetariumStar : MathsProblem
    {
        const double Big = 3.4; const string Violet = "7C3AED";
        int a, h; string asked; bool sineOnTop; string known;                      // tan a = k; asked is a ratio that is sin a or cos a
        string part, value; Fraction times; bool flipped;                          // the expression with half angles, and its value: times * k or times / k
        bool sines, negative; int kind, size; string expression, single; int[] holes; string where;
        int most, extreme; bool highest; Fraction top; string g; Func<double, double> G;

        Plane plane; TrigonometryGraph root, wave; Prop projector; Outline op, ap, bp, pn, on, floor, wall, arcO, arcA; Spot o, sa, sb, p, n, t; Name nameO, nameA, nameWall, nameLong, nameFloor, namePN, nameON, nameAP; LabSlider star;
        int stage; bool half, sides, chords; double shown; Question first, simplify, maximum;

        public override string Id => "exam-trig-double-in-terms";
        public override string Title => "The star on the dome";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "A star on the dome of a planetarium shows an angle and half of it at the same time. Use double angles to write ratios with one letter, to simplify an expression, and to find a greatest or smallest value.";
        public override string[] Problem => new[]
        {
            "A small planetarium for schools in Upington has a dome. Cut through the middle, the dome is half of a circle with centre O and diameter AB on the floor. We use the radius of the dome as 1 unit.",
            "The projector at O makes a star P on the dome. Thabo lies on the floor at A and looks at the star. `B hat(A) P = x`. The angle at the centre is twice the angle at the circle, so `B hat(O) P = 2x`.",
            $"At the start of the show `B hat(O) P = {a}°`, and it is given that `tan {a}° = k`.",
            "Answer ALL the questions WITHOUT using a calculator."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 5.1 and 5.2", "NSC November 2024 P2, question 6.3", "NSC November 2023 P2, question 5.2.3 and 5.4", "NSC November 2022 P2, question 5.5" };
        public override string Model => "The picture is a cut through the middle of the dome, so it is flat. A real dome is half of a ball. A real projector stands on a foot, and its light starts a little above the floor.";
        public override string[] DataSheet => new[] { "`tan A = (sin A)/(cos A)`", "`sin^2 A + cos^2 A = 1`", "`sin(A + B) = sin A * cos B + cos A * sin B`", "`sin(A - B) = sin A * cos B - cos A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`", "`cos(A - B) = cos A * cos B + sin A * sin B`", "`sin 2A = 2sin A * cos A`", "`cos 2A = cos^2 A - sin^2 A`", "`cos 2A = 1 - 2sin^2 A`", "`cos 2A = 2cos^2 A - 1`" };

        void Choose()
        {
            do a = 22 + 2 * Random.Next(13); while (a == 30 || a == 40); h = a / 2;
            var ratios = new[] { ($"cos {90 - a}°", true, $"cos {90 - a}° = sin {a}°"), ($"sin {90 - a}°", false, $"sin {90 - a}° = cos {a}°"), ($"sin {180 - a}°", true, $"sin {180 - a}° = sin {a}°"), ($"cos {360 - a}°", false, $"cos {360 - a}° = cos {a}°") };
            (asked, sineOnTop, known) = ratios[Random.Next(4)];
            // The simple expression. Its bottom line is 1 - cos 2x, or a multiple of cos² x or sin² x.
            kind = Random.Next(3); sines = kind == 2; negative = Random.Next(2) == 0; size = new[] { 1, 2, 4 }[Random.Next(kind == 0 ? 2 : 3)];
            string above = sines ? "sin 3x + sin x" : negative ? "cos 3x - cos x" : "cos x - cos 3x", square = sines ? "sin^2 x" : "cos^2 x", m = size == 1 ? "" : $"{size}";
            string under = kind == 0 ? $"{size} - {m}cos 2x" : sines && negative ? $"{m}{square} - {size}" : $"{size} - {m}{square}"; expression = $"({above})/({under})";
            int c = (kind == 0 ? 2 : 4) / size; single = $"{(negative ? "-" : "")}{(c == 1 ? "" : $"{c}")}{(sines ? "sin" : "cos")} x"; holes = sines ? new[] { 90, 270 } : new[] { 0, 180, 360 };
            var e = Expr.Read(single); where = Range(v => e.At(_ => v), holes);
        }

        /// <summary>Where a ratio is not negative. For the sine the interval is open, because 0° and 360° would be single points of the answer.</summary>
        string Range(Func<double, double> f, int[] holes) => TrigonometryExam.NotNegative(f, sines ? holes.Concat(new[] { 0, 360 }).ToArray() : holes);
        string Interval => sines ? "`x elem (0° ; 360°)`" : "`x elem [0° ; 360°]`";

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryPlanetarium"; projector = Scene.Add("TrigonometryStarProjector");
            plane = new Plane(Scene, -1.2, 1.32, -0.17, 1.2, Big, Big) { Board = null, Grid = false, Axes = false, Numbers = false };
            var dome = plane.Line(Grey); dome.Points = Plane.Round(0, 0, 1, 0, 180); dome.Pixels = 2; floor = plane.Line(Ink, (-1, 0), (1, 0)); floor.Pixels = 2.5; op = plane.Line(R); op.Pixels = 4; ap = plane.Line(Violet); ap.Pixels = 4; bp = plane.Line("0E7490"); bp.Pixels = 4; pn = plane.Line(Y); pn.Pixels = 5; on = plane.Line(X); on.Pixels = 5; wall = plane.Line(Y); wall.Pixels = 5;
            arcO = plane.Line(Red); arcA = plane.Line(Red); arcO.Pixels = arcA.Pixels = 2.5; o = plane.Spot(Ink, 0, 0, "O", 270); sa = plane.Spot(Ink, -1, 0, "A", 225); sb = plane.Spot(Ink, 1, 0, "B", 300); p = plane.Spot(R, 0, 0, "P", 90); p.Pixels = 8; n = plane.Spot(Ink, 0, 0, "N", 270); t = plane.Spot(Y, 1, Tan(a), "T", 20);
            nameO = plane.Name("", 0, 0, 0, Red); nameA = plane.Name("", 0, 0, 0, Red); nameWall = plane.Name("`k`", 1, Tan(a) / 2, 0, Y); nameLong = plane.Name("", 0, 0, 90, R); nameFloor = plane.Name("`1`", 0.5, 0, 270, X); namePN = plane.Name("`sin 2x`", 0, 0, 0, Y); nameON = plane.Name("`cos 2x`", 0, 0, 270, X); nameAP = plane.Name("", 0, 0, 100, Violet);
            star = Slider("star", "Move the star: `x`", 5, 85, 1, h, "°", () => { stage = 1; half = false; sides = chords = true; Message = "The angle at O is always twice the angle at A."; }); shown = h;
            Read("Angle at A", () => stage == 0 ? half ? $"`{h}°`" : "half of the angle at O" : stage == 1 ? $"`x = {Num(star.Value, 0)}°`" : "`x`"); Read("Angle at O", () => stage == 0 ? $"`{a}°`" : stage == 1 ? $"`2x = {Num(2 * star.Value, 0)}°`" : "`2x`");
            Read(sines ? "BP" : "AP", () => { if (stage != 1 && stage != 4) return "?"; double u = Cos(2 * star.Value) + (sines ? -1 : 1), v = Sin(2 * star.Value); return Num(Math.Sqrt(u * u + v * v), 2); });
            Terms(); OneRatio(); Extreme();
            var one = Expr.Read(single); int up = Math.Abs(single.Contains("4") ? 4 : single.Contains("2") ? 2 : 1); root = new TrigonometryGraph(Scene, new V3(0, 2, -1.2), $"`y = {single}`", v => one.At(_ => v), -up, up).Named(sines ? 45 : 135, sines == negative ? 0 : 180);
            foreach (int hole in holes) root.Spot(hole, "", 90, true); foreach (var piece in where.Split(new[] { " or " }, StringSplitOptions.None)) { var ends = System.Text.RegularExpressions.Regex.Matches(piece, @"\d+").Cast<System.Text.RegularExpressions.Match>().Select(m => double.Parse(m.Value)).ToArray(); root.Mark(ends[0], ends[1], Y); }
            double low = Enumerable.Range(0, 361).Min(v => G(v)), high = Enumerable.Range(0, 361).Max(v => G(v)); wave = new TrigonometryGraph(Scene, new V3(0, 2, -1.2), "`g`", G, low, high).Named(200, 30); wave.Spot(extreme, $"`({extreme}° ; {top})`", highest ? 90 : 270);
            Formula = () => stage == 0 ? $"`tan {a}° = k`" : stage == 2 ? $"`{expression} = {single}`" : stage >= 3 ? $"`g(x) = {g}`" : "`B hat(O) P = 2 * B hat(A) P`"; Plain(); Message = "Read the problem. You can move the star with the slider.";
        }

        void Plain() { star.Value = h; stage = 0; half = sides = chords = false; }
        /// <summary>Stage 0 is the start of the show, 1 any place of the star, 2 the graph of question 1.2 and 3 the graph of g. Stage 4 is the dome, with the formula of g below it.</summary>
        Action Look(string say, int stage = 0, double x = double.NaN, bool half = false, bool sides = false, bool chords = false) => () => { Plain(); this.stage = stage; if (!double.IsNaN(x)) star.Value = x; this.half = half; this.sides = sides; this.chords = chords; Message = say; };

        protected override void Pose(double dt)
        {
            bool dome = stage < 2 || stage == 4; root.See(stage == 2); wave.See(stage == 3); if (dome) plane.Fill(66, 62, 10);
            shown += (star.Value - shown) * Math.Min(1, dt * 5); if (Math.Abs(shown - star.Value) < 0.1) shown = star.Value; double x = shown, u = Cos(2 * x), v = Sin(2 * x); bool given = stage == 0;
            foreach (var d in new Drawn[] { op, arcO, floor, o, sa, sb }) d.Visible = dome; foreach (var s in new[] { o, sa, sb }) s.Name.Visible = dome; projector.Visible = dome;
            p.Visible = p.Name.Visible = dome; p.To(u, v); p.Name.Side = given ? 100 : 2 * x; op.To((0, 0), given ? (1, Tan(a)) : (u, v)); arcO.Points = Plane.Round(0, 0, 0.2, 0, 2 * x); nameO.Visible = dome; nameO.Text = given ? $"`{a}°`" : "`2x`"; nameO.To(0.2 * Cos(x), 0.2 * Sin(x)); nameO.Side = x;
            bool edge = dome && (half || !given); ap.Visible = arcA.Visible = nameA.Visible = edge; ap.To((-1, 0), (u, v)); arcA.Points = Plane.Round(-1, 0, 0.34, 0, x); nameA.Text = given ? $"`{h}°`" : "`x`"; nameA.To(-1 + 0.34 * Cos(x / 2), 0.34 * Sin(x / 2)); nameA.Side = x / 2;
            wall.Visible = t.Visible = t.Name.Visible = nameWall.Visible = nameLong.Visible = nameFloor.Visible = dome && given; nameLong.Text = first.Closed ? "`sqrt(k^2 + 1)`" : "`?`"; nameLong.To(0.62, 0.62 * Tan(a)); nameLong.Side = 90 + a; wall.To((1, 0), (1, Tan(a)));
            bool legs = dome && !given && sides; pn.Visible = on.Visible = n.Visible = n.Name.Visible = namePN.Visible = legs; nameON.Visible = legs && Math.Abs(u) > 0.12; pn.To((u, 0), (u, v)); on.To((0, 0), (u, 0)); n.To(u, 0); namePN.To(u, v * 0.45); namePN.Side = u > 0 ? 0 : 180; nameON.To(u / 2, 0);
            bool answer = simplify.Closed && chords; bp.Visible = dome && !given && chords && sines; bp.To((1, 0), (u, v)); nameAP.Visible = dome && !given && answer; nameAP.Text = sines ? "`BP = 2sin x`" : "`AP = 2cos x`"; nameAP.Colour = sines ? "0E7490" : Violet; if (sines) nameAP.To((1 + u) / 2, v / 2); else nameAP.To((u - 1) / 2, v / 2); nameAP.Side = sines ? x : 90 + x;
        }

        static string Times(Fraction c, string of) { long top = Math.Abs(c.Top); string s = c.Top < 0 ? "-" : ""; return c.IsWhole ? $"{s}{(top == 1 ? "" : $"{top}")}{of}" : $"{s}{(top == 1 ? "" : $"{top}")}{of}/{c.Low}"; }
        static string Over(Fraction c, string of) => $"{(c.Top < 0 ? "-" : "")}{Math.Abs(c.Top)}/{(c.Low == 1 ? of : $"({c.Low}{of})")}";
        static Reply InK(string right) => Reply.Expression(right).With("k", "/", "√", "^", "(", ")", "−");

        void Terms()
        {
            string r = "sqrt(k^2 + 1)", right = $"{(sineOnTop ? "k" : "1")}/{r}", s = $"sin {a}°", c = $"cos {a}°";
            Questions.Add(first = new Question
            {
                Number = "1.1.1", Concept = "One ratio from tan, in terms of a letter", Marks = 2, Level = 2, Ask = $"Write `{asked}` in terms of `k`.", Reply = InK(right),
                Slips =
                {
                    new Slip { Code = "wrong-side-on-top", Typed = () => $"{(sineOnTop ? "1" : "k")}/{r}", Help = $"The long side is right. Is `{asked}` equal to `{s}` or to `{c}`?" },
                    new Slip { Code = "root-forgotten", Typed = () => $"{(sineOnTop ? "k" : "1")}/(k^2 + 1)", Help = "By Pythagoras, `k^2 + 1` is the square of the long side." },
                    new Slip { Code = "sides-added", Typed = () => $"{(sineOnTop ? "k" : "1")}/(k + 1)", Help = "The long side isn't the sum of the other two. Use Pythagoras." }
                },
                Working = () => new[] { $"`tan {a}° = k/1`: opposite `k`, adjacent 1, and by Pythagoras `r = {r}`", $"`{known} = {right}`" },
                Show = Look("The green line touches the dome at B. In the right-angled triangle OBT, the opposite side is `k` and the adjacent side is 1. How long is OT?"), Prove = Look($"OT is the longest side, so both {s} and {c} are less than 1.")
            });
            int over; bool minus, byCos; do { over = 1 + Random.Next(6); most = 2 + Random.Next(4); minus = Random.Next(2) == 0; byCos = Random.Next(2) == 0; flipped = Random.Next(3) == 0; } while (over == 5 || over == 2 && most == 2 || 2 * most == over);
            string upper = $"{(over == 1 ? "" : $"{over}")}sin {h}° * cos {h}°", square = byCos ? $"{2 * most}cos^2 {h}°" : $"{2 * most}sin^2 {h}°", lower = byCos != minus ? $"{square} - {most}" : $"{most} - {square}"; int sign = minus ? -1 : 1;
            part = flipped ? $"({lower})/({upper})" : $"({upper})/({lower})"; times = flipped ? new Fraction(2 * most * sign, over) : new Fraction(over * sign, 2 * most); value = flipped ? Over(times, "k") : Times(times, "k");
            string sin = Times(new Fraction(over, 2), s), cos = $"{(minus ? "-" : "")}{most}cos {a}°", form = byCos ? $"2cos^2 {h}° - 1" : $"1 - 2sin^2 {h}°";
            Questions.Add(new Question
            {
                Number = "1.1.2", Concept = "Double angles backwards, in terms of a letter", Marks = 5, Level = 3, Ask = $"Determine the value of `{part}` in terms of `k`.", Reply = InK(value),
                Slips =
                {
                    new Slip { Code = "upside-down", Typed = () => flipped ? Times(times, "k") : Over(times, "k"), Help = $"You have the right numbers. Is `(sin {a}°)/(cos {a}°)` above the line, or is it the other way round?" },
                    new Slip { Code = "sign-of-double-angle", Typed = () => flipped ? Over(-times, "k") : Times(-times, "k"), Help = $"The size is right. Compare your line for `cos {a}°` with `{form}`. Which sign comes out as a common factor?" },
                    new Slip { Code = "half-forgotten", Typed = () => flipped ? Over(times / 2, "k") : Times(times * 2, "k"), Help = $"`sin {a}° = 2sin {h}° * cos {h}°`. So how much is `sin {h}° * cos {h}°`?" }
                },
                Working = () => new[] { $"`{upper} = {sin}`", $"`{lower} = {(minus ? "-" : "")}{most}({form})`", $"`{form} = cos {a}°`", $"`{part} = {(flipped ? $"({cos})/({sin})" : $"({sin})/({cos})")}`", $"`{(flipped ? $"(cos {a}°)/(sin {a}°) = 1/k" : $"(sin {a}°)/(cos {a}°) = tan {a}° = k")}`, so the value is `{value}`" },
                Show = Look($"The angle at A is {h}° and the angle at O is {a}°: twice as large. Look for a double angle above the line, and for one below the line.", half: true), Prove = Look($"Both lines of the fraction use the angle {a}° in the end. That is why only `k` is left.", half: true)
            });
        }

        void OneRatio()
        {
            string other = sines ? "cos" : "sin", s = negative ? "-" : "", k = single.Replace("-", ""), above = expression.Substring(1, expression.IndexOf(")/(") - 1), under = expression.Substring(expression.IndexOf(")/(") + 3).TrimEnd(')'), wrong = sines ? "sin 4x" : negative ? "cos 2x" : "-cos 2x";
            string long3 = sines ? "sin 2x cos x + cos 2x sin x" : "cos 2x cos x - sin 2x sin x", long1 = sines ? "sin 2x cos x - cos 2x sin x" : "cos 2x cos x + sin 2x sin x", product = sines ? "2sin 2x cos x" : $"{s}2sin 2x sin x", squared = sines ? "cos^2 x" : "sin^2 x", m = size == 1 ? "" : $"{size}", low = (sines && negative ? "-" : "") + (kind == 0 ? $"{2 * size}sin^2 x" : m + squared);
            Questions.Add(simplify = new Question
            {
                Number = "1.2.1", Concept = "Simplify to one ratio", Marks = 6, Level = 3, Ask = $"The star now moves over the dome. Simplify `{expression}` to a single trigonometric ratio in `x`.", Reply = TrigonometryExam.OneRatio(single),
                Slips =
                {
                    new Slip { Code = "angles-added", Typed = () => $"({wrong})/({under})", Help = $"You can't add or subtract the angles of two ratios. Write `3x` as `2x + x` and `x` as `2x - x`." },
                    new Slip { Code = "sign-lost", Typed = () => negative ? k : "-" + k, Help = "The size is right. Check the signs in the two expansions, and the sign below the line." },
                    new Slip { Code = "wrong-ratio-left", Typed = () => single.Replace(sines ? "sin" : "cos", other), Help = $"What is left when you divide by `{squared}`? Write `sin 2x` with `sin x` and `cos x` first." },
                    new Slip { Code = "two-forgotten", Typed = () => $"({single})/2", Help = "You lost a 2. The two expansions give two equal terms, and `sin 2x` has a 2 as well." }
                },
                Working = () => new[]
                {
                    "`3x = 2x + x` and `x = 2x - x`", sines ? $"`{above} = ({long3}) + ({long1})`" : negative ? $"`{above} = ({long3}) - ({long1})`" : $"`{above} = ({long1}) - ({long3})`", $"`= {product}`", $"`= {(sines ? "2(2sin x cos x)cos x = 4sin x cos^2 x" : $"{s}2(2sin x cos x)sin x = {s}4sin^2 x cos x")}`",
                    kind == 0 ? $"`{under} = {(size == 1 ? "1 - (1 - 2sin^2 x)" : $"{size} - {size}(1 - 2sin^2 x)")} = {low}`" : $"`{under} = {low}`", $"`({(sines ? "4sin x cos^2 x" : $"{s}4sin^2 x cos x")})/({low}) = {single}`"
                },
                Show = Look("Move the star. At A you see `x`, and at O you see `2x`. Which two angles make `3x`? And which two make `x`?", 1, 32, sides: true),
                Prove = Look(sines ? "ABP is a right-angled triangle with `AB = 2`, so `BP = 2sin x`. Your answer belongs to the length of BP." : "ABP is a right-angled triangle with `AB = 2`, so `AP = 2cos x`. Your answer belongs to the length of AP.", 1, 32, chords: true)
            });
            string shows = string.Join(" or ", where.Split(new[] { " or " }, StringSplitOptions.None).Select(w => $"`{w}`")), ratio = sines ? "sin x" : "cos x", also = string.Join(" or ", holes.Select(v => $"`{v}°`"));
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "When a root is real", Marks = 3, Level = 4, Ask = $"Now `x` can be any angle in the interval {Interval}. Hence, determine all the values of `x` in this interval for which `sqrt({expression})` is real.", Reply = Reply.Interval(where).With("x", "<", "≤", ">", "≥", "or", "°", "∈", "[", "(", ";", ")", "]"),
                Follow = () => { if (!simplify.Missed) return null; try { var e = Expr.Read(simplify.Typed.Substring(simplify.Typed.LastIndexOf('=') + 1)); string own = Range(v => e.At(_ => v), holes); return own == null ? null : Reply.Interval(own); } catch (MathError) { return null; } },
                Slips =
                {
                    new Slip { Code = "undefined-angle-kept", Typed = () => Range(v => (negative ? -1 : 1) * (sines ? Sin(v) : Cos(v)), new int[0]), Help = $"There your ratio is not negative. But test each end and each middle value in the expression itself: can you divide by `{under}` there?" },
                    new Slip { Code = "other-half", Typed = () => Range(v => (negative ? 1 : -1) * (sines ? Sin(v) : Cos(v)), holes), Help = "There the ratio is negative, and the root of a negative number is not real." }
                },
                Working = () => new[] { $"`{single} >= 0`, so `{ratio} {(negative ? "<=" : ">=")} 0`", $"`{under} != 0`, so `x` can't be {also}", shows },
                Show = Look($"The dome shows only some of the angles here, so draw the graph of your ratio from 0° to 360° on paper. What must be true under the root? And can the expression divide by 0?", 1, 55),
                Prove = Look("The green lines on the axis are the answer. At the open points the expression divides by 0, so it has no value there.", 2)
            });
        }

        void Extreme()
        {
            int form = Random.Next(4), low = 1; highest = form == 3 || Random.Next(2) == 0; bool plus = Random.Next(2) == 0; string rule, simple, slip2, help2, code2, range; int c;
            if (form < 2)
            {   // (A - 2A sin² x)/n = A cos 2x / n
                do { c = 2 + Random.Next(8); low = new[] { 2, 3, 5 }[Random.Next(3)]; } while (Gcd(c, low) > 1 || c == 4 && low == 3); g = form == 0 ? $"({c} - {2 * c}sin^2 x)/{low}" : $"({2 * c}cos^2 x - {c})/{low}";
                rule = form == 0 ? $"`g(x) = ({c}(1 - 2sin^2 x))/{low}`" : $"`g(x) = ({c}(2cos^2 x - 1))/{low}`"; simple = $"({c}cos 2x)/{low}"; range = "-1 <= cos 2x <= 1"; top = new Fraction(highest ? c : -c, low); extreme = highest ? 180 : 90; code2 = "divided-by-forgotten"; slip2 = $"{(highest ? c : -c)}"; help2 = $"That belongs to `{c}cos 2x`. Don't lose the {low} below the line."; G = v => c * Cos(2 * v) / low;
            }
            else if (form == 2)
            {   // d + 2A sin x cos x = d + A sin 2x
                int d; do { c = 2 + Random.Next(5); d = 1 + Random.Next(9); } while (d == c); g = $"{d} + {2 * c}sin x cos x"; rule = $"`g(x) = {d} + {c}(2sin x cos x)`"; simple = $"{d} + {c}sin 2x"; range = "-1 <= sin 2x <= 1"; top = new Fraction(highest ? d + c : d - c); extreme = highest ? 45 : 135; code2 = "both-ratios-one"; slip2 = $"{(highest ? d + 2 * c : d - 2 * c)}";
                help2 = "`sin x` and `cos x` can't both be 1 or −1 at the same angle. Write their product with one ratio first."; G = v => d + c * Sin(2 * v);
            }
            else
            {   // A(sin x ± cos x)² = A(1 ± sin 2x)
                c = 2 + Random.Next(8); g = $"{c}(sin x {(plus ? "+" : "-")} cos x)^2"; rule = $"`g(x) = {c}(sin^2 x {(plus ? "+" : "-")} 2sin x cos x + cos^2 x)`"; simple = $"{c}(1 {(plus ? "+" : "-")} sin 2x)"; range = "-1 <= sin 2x <= 1"; top = new Fraction(2 * c); extreme = plus ? 45 : 135; code2 = "both-ratios-one"; slip2 = $"{4 * c}";
                help2 = "`sin x` and `cos x` can't both be 1 or −1 at the same angle. Multiply out the square first."; int f = plus ? 1 : -1; G = v => c * (1 + f * Sin(2 * v));
            }
            string word = highest ? "maximum" : "minimum", angle = form < 2 ? "cos 2x" : "sin 2x"; int atRatio = form == 3 && !plus ? -1 : highest ? 1 : -1; Fraction otherEnd = form == 2 ? new Fraction((int)Math.Round(G(extreme == 45 ? 135 : 45))) : form == 3 ? new Fraction(c) : -top; int twice = 2 * extreme;
            Questions.Add(maximum = new Question
            {
                Number = "1.3.1", Concept = "Greatest or smallest value of an expression", Marks = 3, Level = 3, Ask = $"Consider the function `g(x) = {g}`. Determine the {word} value of `g`.", Reply = Reply.Exact(top).With("/", "−"),
                Slips =
                {
                    new Slip { Code = form == 3 ? "middle-value" : "other-end", Typed = () => otherEnd.ToString(), Help = form == 3 ? "`sin^2 x + cos^2 x = 1` is right. But the middle term of the square also changes the value." : $"That is the {(highest ? "minimum" : "maximum")} value. The question asks the {word}." },
                    new Slip { Code = code2, Typed = () => slip2, Help = help2 }
                },
                Working = () => new[] { $"{rule} `= {simple}`", $"`{range}`", $"The {word} value is `{top}`, when `{angle} = {atRatio}`" },
                Show = Look("Write `g(x)` with one ratio of `2x`. The green side is `sin 2x` and the blue side is `cos 2x`. How long can they be?", 4, 32, sides: true), Prove = Look($"The graph of `g` turns at the {word} value.", 3)
            });
            Questions.Add(new Question
            {
                Number = "1.3.2", Concept = "Where the greatest or smallest value is", Marks = 1, Level = 2, Ask = $"Write down the smallest value of `x` in the interval `x elem (0° ; 360°]` for which `g` has this {word} value.", Reply = Reply.Values($"x = {extreme}°").With("x", "=", "°"),
                Slips = { new Slip { Code = "angle-not-halved", Typed = () => $"x = {twice}°", Help = $"That is the value of `2x`. What is `x`?" }, new Slip { Code = "zero-not-in-interval", Typed = () => "x = 0°", Help = "The interval has a round bracket at 0°. So 0° doesn't belong to it." } },
                Working = () => new[] { $"`{angle} = {atRatio}`: `2x = {twice}°`, so `x = {extreme}°`" },
                Show = Look($"For which angle `2x` does your ratio have the value that you need? The angle at O is `2x` and the angle at A is `x`.", 4, 32, sides: true), Prove = Look($"The graph of `g` has its first {(highest ? "highest" : "lowest")} point after 0° at `x = {extreme}°`.", 3)
            });
        }
    }
}
