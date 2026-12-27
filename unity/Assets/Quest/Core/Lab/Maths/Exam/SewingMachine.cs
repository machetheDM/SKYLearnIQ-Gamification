using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// A sewing machine. The hand wheel turns by x; the needle has the height f(x), a sine or cosine that is shifted by 45°, and the thread lever the height g(x)
    /// with half of the period. Where the graphs meet, the needle and the lever are equally high. The size of both graphs is A, so f(x) = g(x) can be solved exactly.
    /// </summary>
    public class SewingMachine : MathsProblem
    {
        const string Needle = "DC2626", Lever = "1D4ED8", Mine = "7C3AED", Answer = "16A34A"; const double Mid = 3.9, Tall = 2.4, NeedleX = -6.35, LeverX = -4.3, Low = -180, High = 180;
        int A, s1, s2, p; string F1, F2; int[] meet; int atB, first;                   // f(x) = s1 A F1(x + p) and g(x) = s2 A F2 2x; they meet at these angles
        int from, to, from2, to2, by, t1, t2, count; bool up; string sign, inside; int[] after;

        Plane plane, stage; Curve f, g, extra, extra2; Outline linkF, linkG, thread, level, level2, shift; readonly Outline[] marks = new Outline[2]; readonly Spot[] spots = new Spot[5]; Spot spotP, spotB, walkF, walkG, pinF, pinG; Name nameF, nameG, nameE; Prop wheel, needle, lever;
        LabSlider x; Question period, letter, height, cross; string mark = "", view = "";

        double Of(double v) => s1 * A * Value(F1, v + p); double Lift(double v) => s2 * A * Value(F2, 2 * v);
        string LetterF => Wave(s1 * A, F1, 1, 1).Replace("x + 1°", "x + a"); string TextF => Wave(s1 * A, F1, 1, p); string TextG => Wave(s2 * A, F2, 2); static string Interval(int l, int h) => $"x elem [{l}° ; {h}°]";
        static string List(IEnumerable<int> v, string of = "x") => string.Join(" or ", v.Select(t => $"{of} = {t}°"));

        public override string Id => "exam-trig-graphs-cross";
        public override string Title => "The needle and the thread lever";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "The needle and the thread lever of a sewing machine move up and down. Find out where their graphs meet, and use the two graphs for inequalities and for the number of solutions of an equation.";
        public override string[] Problem => new[]
        {
            "Nomsa sews shweshwe dresses in Qonce. The hand wheel of the sewing machine turns through the angle `x`. A negative angle is a turn in the other direction.",
            $"The needle holder (red) is `f(x) = {LetterF}` centimetres above its middle place, with `-90° < a < 90°`. The thread lever (blue) is `g(x) = {TextG}` centimetres above its middle place.",
            $"The graphs of `f` and `g` are drawn for `{Interval(-180, 180)}`. `P({first}° ; {s1 * A})` is a turning point of `f`. The graphs meet at `B({atB}° ; k)` and at other points.",
            "Answer ALL the questions WITHOUT using a calculator."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 7", "NSC May/June 2024 P2, question 6", "NSC November 2023 P2, question 6", "NSC November 2022 P2, question 6" };
        public override string Model => "In a real machine a crank and a cam move the needle and the lever, so their graphs are not exact sine graphs. The movements are drawn much larger than they are, and the whole machine is simpler.";
        public override string[] DataSheet => new[] { "`sin 2x = 2sin x * cos x`", "`cos 2x = cos^2 x - sin^2 x`", "`cos(90° - x) = sin x` and `sin(90° - x) = cos x`" };

        /// <summary>f and g as cos(x + alpha) and cos(2x + beta), which meet at x = alpha - beta and at x = (-alpha - beta)/3, and after whole turns.</summary>
        double[] Meet(double shift)
        {
            double Turn(int s, string w) => (w == "sin" ? -90 : 0) + (s < 0 ? 180 : 0); double alpha = shift + Turn(s1, F1), beta = Turn(s2, F2);
            return Enumerable.Range(-6, 13).SelectMany(n => new[] { alpha - beta + 360 * n, (360 * n - alpha - beta) / 3 }).Where(v => v >= Low - 1e-9 && v <= High + 1e-9).Select(v => Math.Round(v, 6)).Distinct().OrderBy(v => v).ToArray();
        }

        void Choose()
        {
            int Pick(params int[] v) => v[Random.Next(v.Length)];
            while (true)
            {
                A = Pick(1, 2, 3); s1 = Pick(1, 1, -1); s2 = Pick(1, 1, -1); p = Pick(-45, 45); F1 = Random.Next(2) == 0 ? "sin" : "cos"; F2 = Random.Next(2) == 0 ? "sin" : "cos";
                if (F2 == "sin" && s2 == 1 && Math.Abs(Of(45) - A) < 1e-9) continue;                            // the graphs of a paper
                meet = Meet(p).Select(v => (int)Math.Round(v)).ToArray(); var some = meet.Where(v => v % 45 != 0).ToArray(); atB = some[Random.Next(some.Length)]; first = (F1 == "sin" ? 90 : 0) - p;
                int other = first > 0 ? first - 180 : first + 180; t1 = Math.Min(first, other); t2 = Math.Max(first, other); up = Of(t1) < 0;
                var parts = new[] { (-180, 0), (0, 180), (-90, 90), (-90, 180), (-180, 90), (-180, 180) }; (from, to) = parts[Random.Next(6)]; sign = new[] { "<", ">", "<=", ">=" }[Random.Next(4)];
                inside = Where(v => (sign[0] == '>' ? 1 : -1) * (Of(v) - Lift(v)), from, to, sign.Length > 1); if (inside == null || inside.Contains("or")) continue; var (l, h) = Ends(inside); if (h - l < 30 || l == from && h == to || !meet.Contains(l) && !meet.Contains(h)) continue;
                (from2, to2) = parts[Random.Next(6)]; by = Pick(-1, 1) * Pick(10, 20, 25, 35); after = Moved(-by); if (after.Length != 2 || after.Contains(from2) || after.Contains(to2) || Moved(by).SequenceEqual(after)) continue;
                count = F2 == "sin" ? Pick(0, 2) : Pick(0, 2, 3); return;
            }
        }
        /// <summary>The angles where the graphs meet, after a shift by d, in the interval of question 1.6. The graphs go on outside the picture, with the period 360°.</summary>
        int[] Moved(int d) => new[] { -360, 0, 360 }.SelectMany(turn => meet.Select(v => v + d + turn)).Where(v => v >= from2 && v <= to2).ToArray();
        static (int low, int high) Ends(string text) { var n = Regex.Matches(text, @"-?\d+(?=°)"); return (int.Parse(n[0].Value), int.Parse(n[1].Value)); }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySewingRoom"; Scene.Add("TrigonometrySewingHead"); wheel = Scene.Add("TrigonometryHandWheel", (NeedleX + LeverX) / 2, 5.35); needle = Scene.Add("TrigonometryNeedle", NeedleX, Mid); lever = Scene.Add("TrigonometryThreadLever", LeverX, Mid);
            double unit = 9.7 / 394, tall = Tall / A; plane = new Plane(Scene, -188, 206, -1.22 * A, 1.28 * A, unit, tall, new V3(-2.3 + 188 * unit, Mid, 0)) { StepX = 45, StepY = A == 1 ? 0.5 : 1, TextX = v => $"{Num(v)}°", BoardAlpha = 1 };
            stage = new Plane(Scene, -7.5, -3, -1.3 * A, 1.3 * A, 1, tall, new V3(0, Mid, 0)) { Board = null, Grid = false, Numbers = false, Axes = false };
            f = plane.Curve(Needle, Of); g = plane.Curve(Lever, Lift); extra = plane.Curve(Mine, Of); extra2 = plane.Curve("0E7490", Lift); extra.Dashed = extra2.Dashed = true; foreach (var c in new[] { f, g, extra, extra2 }) { c.From = Low; c.To = High; }
            level = plane.Line(Mine); level2 = plane.Line(Mine); level.Pixels = level2.Pixels = 3; shift = plane.Line(Mine); shift.Arrow = true; for (int i = 0; i < marks.Length; i++) { marks[i] = plane.Line(Answer); marks[i].Pixels = 7; }
            linkF = plane.Line(Needle); linkG = plane.Line(Lever); linkF.Dashed = linkG.Dashed = true; linkF.Pixels = linkG.Pixels = 2; walkF = plane.Spot(Needle, 0, 0); walkG = plane.Spot(Lever, 0, 0);
            thread = stage.Line("F59E0B"); thread.Pixels = 2; pinF = stage.Spot(Needle, 0, 0, "`f`", 180); pinG = stage.Spot(Lever, 0, 0, "`g`", 0); pinF.Pixels = pinG.Pixels = 7;
            spotP = plane.Spot(Ink, first, s1 * A, $"`P({first}° ; {s1 * A})`", s1 > 0 ? 90 : 270); spotB = plane.Spot(Ink, atB, Of(atB), $"`B({atB}° ; k)`", 0); spotB.Name.Side = SideOfB(unit, tall); spotB.Name.Fixed = spotP.Name.Fixed = true; for (int i = 0; i < spots.Length; i++) spots[i] = plane.Spot(Ink, 0, 0, "x", 90);
            int f0 = Free(t => Math.Min(Math.Abs(t - first), meet.Min(m => Math.Abs(m - t)))), g0 = Free(t => Math.Min(meet.Min(m => Math.Abs(m - t)), Math.Abs(t - f0) * 0.6)); nameF = plane.Name("`f`", f0, Of(f0), 0, Needle); nameG = plane.Name("`g`", g0, Lift(g0), 0, Lever); nameE = plane.Name("", 0, 0, 90, Mine);

            x = Slider("x", "The hand wheel has turned by `x`", -180, 180, 5, -90, "°", () => { Plain(); Message = "The needle holder and the lever have the same heights as the two points on the graphs."; }); Ask();
            bool Known() => height.Closed && cross.Closed; Read("`x`", () => $"`{Num(x.Value)}°`"); Read("Needle `f(x)`", () => Known() ? Num(Of(x.Value), 2) + " cm" : "?"); Read("Lever `g(x)`", () => Known() ? Num(Lift(x.Value), 2) + " cm" : "?");
            Formula = () => $"`f(x) = {(letter.Closed ? TextF : LetterF)}` and `g(x) = {TextG}`"; Plain(); Message = "Read the problem. Then turn the hand wheel with the slider and watch the two graphs.";
        }
        /// <summary>A place for a name, far from the points where the graphs meet.</summary>
        static int Free(Func<int, double> far) => Enumerable.Range(-11, 23).Select(i => i * 15).OrderByDescending(far).First();

        /// <summary>The side of B where its name covers least of the graphs and stays inside the picture on a phone, where one unit of the scene is about 25 points.</summary>
        double SideOfB(double unit, double tall)
        {
            const double phone = 25, half = 46, high = 12, gap = 8; double best = 0, least = double.MaxValue; double X(double v) => v * unit * phone; double Y(double v) => v * tall * phone;
            for (int side = 0; side < 360; side += 15)
            {
                double cx = X(atB) + Cos(side) * (half + gap), cy = Y(Of(atB)) + Sin(side) * (high + gap), cost = 0; bool In(double u, double w) => Math.Abs(u - cx) < half && Math.Abs(w - cy) < high;
                for (int v = -180; v <= 180; v += 3) { if (In(X(v), Y(Of(v)))) cost++; if (In(X(v), Y(Lift(v)))) cost++; if (In(X(v), 0)) cost += 0.5; if (In(X(v), -13)) cost += 0.5; }
                double py = Y(s1 * A) + s1 * 20; if (Math.Abs(X(first) - cx) < 2 * half && Math.Abs(py - cy) < 2 * high) cost += 20; if (cx + half > X(206)) cost += (cx + half - X(206)) * 3; if (cx - half < X(-188) - 10) cost += 30; if (Math.Abs(cy) + high > Y(1.28 * A) + 8) cost += 30;
                if (cost < least) { least = cost; best = side; }
            }
            return best;
        }

        void Plain() { mark = view = ""; }
        Action Look(string say, double turn, string view = "", string mark = "") => () => { x.Value = turn; this.view = view; this.mark = mark; Message = say; };

        protected override void Pose(double dt)
        {
            See(Scene, -7.6, 7.6, Mid - 3.25, Mid + 3.35, 66, 62, 6); double v = x.Value, a = Of(v), b = Lift(v), tall = Tall / A;
            wheel["Wheel"].Turn = new V3(0, 0, -v); needle.At = new V3(NeedleX, Mid + a * tall, 0); lever.At = new V3(LeverX, Mid + b * tall, 0); pinF.To(NeedleX, a); pinG.To(LeverX, b); double top = 3.05 / tall; thread.To((LeverX - 0.45, top), (LeverX - 0.12, b), (NeedleX + 0.32, top * 0.93), (NeedleX, a), (NeedleX, a - 0.85 / tall));
            double Left(double at) => plane.Of(new V3(at, 0, 0)).x; bool own = view == "count"; walkF.To(v, a); walkG.To(v, b); linkF.To((Left(NeedleX), a), (v, a)); linkG.To((Left(LeverX), b), (v, b)); walkF.Visible = linkF.Visible = nameF.Visible = f.Visible = !own; walkG.Visible = linkG.Visible = nameG.Visible = g.Visible = !own;
            // The other curves: f without its shift, both graphs after a shift, or the left side of the last equation.
            bool moved = view == "moved", plain = view == "plain"; extra.Visible = moved || plain || own; extra2.Visible = moved; extra.Dashed = !own; if (extra.Visible) extra.F = own ? u => A * Value(F2, 2 * u) : moved ? u => Of(u + by) : (Func<double, double>)(u => s1 * A * Value(F1, u)); if (moved) extra2.F = u => Lift(u + by);
            shift.Visible = plain; if (plain) { int start = F1 == "sin" ? 90 : 0; double h = s1 * A * 1.12; shift.To((start, h), (first, h)); }
            var peak = own ? (F2 == "cos" ? new[] { -180, 0, 180 } : new[] { -135, 45 }) : new int[0]; var dip = own ? (F2 == "cos" ? new[] { -90, 90 } : new[] { -45, 135 }) : new int[0]; level.Visible = level2.Visible = own; level.To((Low, A), (High, A)); level2.To((Low, -A), (High, -A));
            var show = own ? peak.Concat(dip).ToArray() : moved ? after : view == "meet" ? meet : new int[0]; for (int i = 0; i < spots.Length; i++) { spots[i].Visible = i < show.Length; if (i >= show.Length) continue; double y = own ? A * Value(F2, 2 * show[i]) : moved ? Of(show[i] + by) : Of(show[i]); spots[i].To(show[i], y); spots[i].Name.Text = $"`{show[i]}°`"; spots[i].Name.Fixed = Math.Abs(show[i]) == 180; spots[i].Name.Side = show[i] == 180 ? 100 : show[i] == -180 ? 80 : y > 0 ? 90 : 270; }
            spotP.Visible = view == "" || plain; spotB.Visible = view == ""; if (height.Closed) spotB.Name.Text = $"`B({atB}° ; {ValueB})`"; nameE.Visible = own || plain; nameE.Text = own ? $"`y = {Sides(false)}`" : $"`y = {Wave(s1 * A, F1, 1)}`"; double e = own ? 0 : Enumerable.Range(-9, 12).Select(i => i * 15).OrderByDescending(t => Math.Abs(Value(F1, t) - Value(F1, t + p))).First(); nameE.To(e, own ? 0 : s1 * A * Value(F1, e)); nameE.Side = 0;
            marks[0].Visible = mark != ""; marks[1].Visible = false; if (mark != "") { var (l, h) = Ends(mark); marks[0].To((l, 0), (h, 0)); }
        }

        string ValueB { get { double v = Lift(atB); return Times(new Fraction(v > 0 ? A : -A, 2), Math.Abs(Math.Abs(v) - A / 2.0) < 1e-9 ? 1 : 3); } }
        /// <summary>The left side of the last question, which is A sin 2x or A cos 2x: as it is asked, or with the double angle.</summary>
        string Sides(bool asked) => !asked ? Wave(A, F2, 2) : F2 == "sin" ? $"{2 * A}sin x * cos x" : Sum((A, "cos^2 x"), (-A, "sin^2 x"));

        /// <summary>The learner's own angles where the graphs meet, if there are as many as there should be.</summary>
        double[] Own() { if (!cross.Missed) return null; var n = Regex.Matches(cross.Typed.Replace('−', '-'), @"-?\s*\d+([.,]\d+)?").Cast<Match>().Select(m => Expr.TryValue(m.Value, out double v) ? v : double.NaN).OrderBy(v => v).ToArray(); return n.Length == meet.Length && n.All(Expr.Real) && n.Distinct().Count() == n.Length ? n : null; }
        static string Angle(double v) => $"{Num(v, 2)}°";

        void Ask()
        {
            int kind = Random.Next(3); string asked = kind == 0 ? "the amplitude of `g`" : kind == 1 ? "the period of `f`, in degrees" : "the period of `g`, in degrees";
            Questions.Add(period = new Question
            {
                Number = "1.1", Concept = "Amplitude or period", Marks = 1, Level = 1, Ask = $"Write down {asked}.", Reply = Reply.Exact(kind == 0 ? $"{A}" : kind == 1 ? "360" : "180").With("°"),
                Slips = kind == 0 ? new List<Slip> { new Slip { Code = "doubled", Typed = () => $"{2 * A}", Help = "That is the distance from the lowest to the highest point. The amplitude is measured from the middle." }, new Slip { Code = "k-for-a", Typed = () => A == 2 ? "180" : "2", Help = "Which number makes the wave taller?" } }
                    : kind == 1 ? new List<Slip> { new Slip { Code = "other-graph", Typed = () => "180", Help = "That is the period of `g`. Look at the red graph." } } : new List<Slip> { new Slip { Code = "k-forgotten", Typed = () => "360", Help = "Count the waves of the blue graph from −180° to 180°." }, new Slip { Code = "times-k", Typed = () => "720", Help = "A larger number before `x` makes the waves shorter." } },
                Working = () => new[] { kind == 0 ? $"The size of the number before `{F2}` is {A}. An amplitude is never negative." : kind == 1 ? "`(360°)/1 = 360°`" : "`(360°)/2 = 180°`" },
                Show = Look(kind == 0 ? "Turn the wheel. How far does the blue lever go up from its middle place?" : $"Turn the wheel from here. After how many degrees does the {(kind == 1 ? "red needle holder" : "blue lever")} make the same movement again?", -180), Prove = Look(kind == 0 ? "The highest and the lowest places are equally far from the middle." : kind == 1 ? "The red graph is one whole wave from −180° to 180°." : "The blue graph has two whole waves from −180° to 180°.", -180)
            });
            int start = F1 == "sin" ? 90 : 0; string turning = s1 > 0 ? "highest" : "lowest";
            Questions.Add(letter = new Question
            {
                Number = "1.2", Concept = "The shift of a graph", Marks = 1, Level = 2, Unit = "°", Ask = "Write down the value of `a`, in degrees.", Reply = Reply.Exact($"{p}").With("a", "=", "°", "−"),
                Slips = new List<Slip> { new Slip { Code = "p-direction", Typed = () => $"{-p}", Help = $"The size is right. To move a graph to the {(p > 0 ? "left" : "right")}, do you write `x + 45°` or `x - 45°`?" }, new Slip { Code = "x-of-point", Typed = () => $"{first}", Help = $"That is the `x`-coordinate of P. Where does the graph of `y = {Wave(s1 * A, F1, 1)}` have this turning point?" } }.Where(t => t.Typed() != $"{p}").ToList(),
                Working = () => new[] { $"`y = {Wave(s1 * A, F1, 1)}` has a {turning} point at {start}°, and `f` has it at `{first}°`.", $"The graph moved 45° to the {(p > 0 ? "left" : "right")}: `a = {p}°`" },
                Show = Look($"Think of the graph of `y = {Wave(s1 * A, F1, 1)}`. Where is its {turning} point? Compare it with P.", first), Prove = Look($"The purple dashed graph has no shift. The arrow shows how it moves to become `f`.", first, "plain")
            });
            double yB = Lift(atB); int angle = 2 * atB; string k = ValueB, sized = Times(new Fraction(yB * s2 > 0 ? 1 : -1, 2), k.Contains("sqrt") ? 3 : 1), swap = Times(new Fraction(yB > 0 ? A : -A, 2), k.Contains("sqrt") ? 1 : 3);
            Questions.Add(height = new Question
            {
                Number = "1.3", Concept = "The height of a point where graphs meet", Marks = 2, Level = 2, Ask = "Calculate the value of `k`, the `y`-coordinate of B. Give an exact answer.", Reply = Reply.Exact(k).With("k", "=", "√", "/", "−"),
                Slips = new List<Slip> { new Slip { Code = "sin-cos-swapped", Typed = () => swap, Help = $"Look again at the special angles: is it the value for 30° or for 60° that you need?" }, new Slip { Code = "amplitude-forgotten", Typed = () => Times(new Fraction(yB > 0 ? 1 : -1, 2), k.Contains("sqrt") ? 3 : 1), Help = $"That is only the ratio. The equation of `g` has the number {A} in front of it." }, new Slip { Code = "angle-not-doubled", Typed = () => "0", Help = "Put the angle of B in the place of `x`." } }.Where(t => t.Code != "amplitude-forgotten" || A > 1).ToList(),
                Working = () => new[] { $"`k = g({atB}°) = {Wave(s2 * A, F2, 1).Replace(" x", $"({angle}°)")}`", $"`{F2}({angle}°) = {sized}`", $"`k = {k}`" },
                Show = Look("B lies on both graphs. Which of the two equations has no letter `a` in it? Put the angle of B in that equation.", atB), Prove = Look("At B the needle holder and the lever are at the same height.", atB)
            });
            Meeting(); Reading(); Roots();
        }

        void Meeting()
        {
            // F1(x + p) = F1(E) with E = e0 + e1 * 2x. The two cases are E, and -E for cos or 180° - E for sin.
            int s = s1 * s2; var (e0, e1) = F1 == "cos" ? (F2 == "cos" ? (s > 0 ? (0, 1) : (180, -1)) : (90, s > 0 ? -1 : 1)) : F2 == "sin" ? (0, s) : s > 0 ? (90, -1) : (-90, 1); var (d0, d1) = F1 == "cos" ? (-e0, -e1) : (180 - e0, -e1);
            string E(int c, int sg) => c == 0 ? (sg > 0 ? "2x" : "-2x") : c > 0 ? $"{c}° {(sg > 0 ? "+" : "-")} 2x" : sg > 0 ? $"2x - {-c}°" : $"-2x - {-c}°"; string left = $"x {(p > 0 ? "+" : "-")} 45°"; int c1 = e1 < 0 ? e0 : d0, c2 = e1 > 0 ? e0 : d0; int thirds = (c1 - p) / 3, whole = p - c2; string right = Wave(s, F2, 2), e = E(e0, e1), inner = e == "2x" ? " 2x" : $"({e})", minus = e == "2x" ? "2x" : $"({e})";
            var three = Enumerable.Range(-4, 9).Select(n => thirds + 120 * n).Where(v => v >= -180 && v <= 180).ToArray(); var single = Enumerable.Range(-2, 5).Select(n => whole + 360 * n).Where(v => v >= -180 && v <= 180).ToArray(); bool touch = three.Contains(single[0]);
            Questions.Add(cross = new Question
            {
                Number = "1.4", Concept = "Where two trigonometric graphs meet", Marks = 5, Level = 3, Ask = $"Calculate the `x`-coordinates of ALL the points where the graphs of `f` and `g` meet, for `{Interval(-180, 180)}`.", Reply = Reply.Values(List(meet), 2).With("x", "=", "°", "or", "−"),
                Follow = () => { if (!letter.Missed || !Expr.Real(letter.TypedValue) || Math.Abs(letter.TypedValue) > 360) return null; var own = Meet(letter.TypedValue); return own.Length == 0 ? null : Reply.Values(string.Join(" or ", own.Select(v => $"x = {Angle(v)}")), 2); },
                Slips = new List<Slip>
                {
                    new Slip { Code = "second-case-lost", Typed = () => touch ? List(new[] { thirds > 180 ? thirds - 360 : thirds }) : List(three), Help = touch ? "That is one of the points. Add the period 120° again and again, forwards and backwards." : $"These are right. But `{F1}` has the same value at a second angle too, so there is a second equation." },
                    new Slip { Code = "only-one-point", Typed = () => List(single), Help = "That point is right. Now use the other equation too: it gives three more." }, new Slip { Code = "only-b", Typed = () => $"x = {atB}°", Help = "That is B, which is given. The graphs meet at more points." }
                }.Where(t => t.Code != "only-one-point" || !touch).ToList(),
                Working = () => new[]
                {
                    $"`{TextF} = {TextG}`, so `{F1}({left}) = {right}`", $"`{F1}({left}) = {F1}{inner}`", $"`{left} = {E(e0, e1)} + k * 360°` or `{left} = {(F1 == "cos" ? $"-{minus}" : $"180° - {minus}")} + k * 360°`",
                    $"`3x = {c1 - p}° + k * 360°`, so `x = {thirds}° + k * 120°`; or `x = {whole}° + k * 360°`", $"`{List(meet)}`".Replace("° or x", "°` or `x")
                },
                Show = Look($"At B the needle holder and the lever are equally high. Turn the wheel and count how often this happens. Then write both sides of `f(x) = g(x)` with the same ratio.", atB), Prove = Look(touch ? $"The graphs meet at {meet.Length} points. At one of them they only touch." : $"The graphs cross at {meet.Length} points.", atB, "meet")
            });
        }

        void Reading()
        {
            string way = up ? "increasing" : "decreasing", rest = $"-180° < x < {t1}° or {t2}° < x < 180°";
            Questions.Add(new Question
            {
                Number = "1.5.1", Concept = "Where a graph increases or decreases", Marks = 2, Level = 2, Ask = $"For which values of `x`, with `{Interval(-180, 180)}`, is `f` {way}?", Reply = Reply.Increasing($"{t1}° < x < {t2}°").With("x", "<", "≤", ">", "≥", "°", "or", "−"),
                Slips = { new Slip { Code = "wrong-direction", Typed = () => rest, Help = $"There `f` is {(up ? "decreasing" : "increasing")}. Read the graph from left to right." }, new Slip { Code = "sign-for-slope", Typed = () => { var l = (t1 + t2) / 2; return Of(l + 45) > 0 ? $"{l}° < x < {Math.Min(180, l + 180)}°" : $"{Math.Max(-180, l - 180)}° < x < {l}°"; }, Help = $"There `f` is positive. {(up ? "Increasing" : "Decreasing")} means that the graph goes {(up ? "up" : "down")} from left to right." } },
                Working = () => new[] { $"`f` has its turning points at `x = {t1}°` and `x = {t2}°`.", $"Between them the graph goes {(up ? "up" : "down")}: `{t1}° < x < {t2}°`" },
                Show = Look($"Turn the wheel forwards from here. When does the red needle holder move {(up ? "up" : "down")}?", -180), Prove = Look($"On the green part of the `x`-axis the needle holder moves {(up ? "up" : "down")}.", (t1 + t2) / 2, "marks", $"{t1}° < x < {t2}°")
            });
            string other = Where(v => (sign[0] == '>' ? -1 : 1) * (Of(v) - Lift(v)), from, to, sign.Length > 1); var (l1, h1) = Ends(inside); string above = sign[0] == '>' ? "above" : "below";
            Questions.Add(new Question
            {
                Number = "1.5.2", Concept = "Where one graph is above the other", Marks = 2, Level = 3, Ask = $"For which values of `x`, with `{Interval(from, to)}`, is `f(x) {sign} g(x)`?", Reply = Reply.Interval(inside, 2).With("x", "<", "≤", ">", "≥", "°", "or", "−"),
                Follow = () =>
                {
                    var own = Own(); if (own == null) return null; double Mine(int v) { int i = Array.IndexOf(meet, v); return i < 0 ? v : own[i]; } double a = Mine(l1), b = Mine(h1); var m = Regex.Match(inside, @"° (<=?) x (<=?)"); return a < b ? Reply.Interval($"{Angle(a)} {m.Groups[1].Value} x {m.Groups[2].Value} {Angle(b)}", 2) : null;
                },
                Slips = other == null ? new List<Slip>() : new List<Slip> { new Slip { Code = "g-above-f", Typed = () => other, Help = $"Your angles are right. But there the red graph is {(above == "above" ? "below" : "above")} the blue one." } },
                Working = () => new[] { $"The graphs meet at {string.Join(" and ", meet.Where(v => v >= from && v <= to).Select(v => $"`{v}°`"))} in this interval.", $"The red graph is {above} the blue graph: `{inside}`" },
                Show = Look($"Where is the red graph {above} the blue graph? You know the angles where they meet.", from), Prove = Look($"On the green part of the `x`-axis the needle holder is {(above == "above" ? "higher" : "lower")} than the lever.", (l1 + h1) / 2, "marks", inside)
            });
            string plus = by > 0 ? $"+ {by}°" : $"- {-by}°", side = by > 0 ? "left" : "right"; var wrong = Moved(by); var still = meet.Where(v => v >= from2 && v <= to2).ToArray();
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Solutions after a shift of both graphs", Marks = 2, Level = 3, Ask = $"Write down the solutions of `f(x {plus}) = g(x {plus})` for `{Interval(from2, to2)}`.", Reply = Reply.Values(List(after), 2).With("x", "=", "°", "or", "−"),
                Follow = () => { var own = Own(); if (own == null) return null; var mine = new[] { -360, 0, 360 }.SelectMany(turn => own.Select(v => v - by + turn)).Where(v => v >= from2 && v <= to2).ToArray(); return mine.Length == 0 ? null : Reply.Values(string.Join(" or ", mine.Select(v => $"x = {Angle(v)}")), 2); },
                Slips = new List<Slip> { new Slip { Code = "p-direction", Typed = () => List(wrong), Help = $"With `x {plus}` in the place of `x`, do the graphs move to the left or to the right?" }, new Slip { Code = "shift-forgotten", Typed = () => List(still), Help = "These are solutions of `f(x) = g(x)`. Both graphs moved now." } }.Where(t => t.Code == "p-direction" ? wrong.Length > 0 : still.Length > 0).ToList(),
                Working = () => new[] { $"Both graphs move {Math.Abs(by)}° to the {side}, and so do the points where they meet.", $"`{List(after)}`".Replace("° or x", "°` or `x") },
                Show = Look($"Both graphs move by the same angle. What happens to the points where they meet? Look out for a point that moves into or out of the interval.", atB), Prove = Look($"The dashed graphs are `f(x {plus})` and `g(x {plus})`. They meet {Math.Abs(by)}° further to the {side}.", atB, "moved")
            });
        }

        void Roots()
        {
            string left = Sides(true), twice = Sides(false), tops = F2 == "sin" ? "two" : "three"; string answer = count == 0 ? $"p < {-A} or p > {A}" : F2 == "sin" ? $"p = {-A} or p = {A}" : count == 2 ? $"p = {-A}" : $"p = {A}";
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "The number of solutions from a graph", Marks = 3, Level = 4, Ask = $"Determine the value(s) of `p` for which the equation `{left} = p` has {(count == 0 ? "NO solutions" : count == 2 ? "EXACTLY TWO solutions" : "EXACTLY THREE solutions")} in the interval `{Interval(-180, 180)}`.", Reply = count == 0 ? Reply.Interval(answer).With("p", "<", ">", "≤", "≥", "or", "−") : Reply.Values(answer).With("p", "=", "or", "−"),
                Slips = count == 0 ? new List<Slip> { new Slip { Code = "has-solutions", Typed = () => $"{-A} <= p <= {A}", Help = "For these values there are solutions. Where does a level line miss the graph?" }, new Slip { Code = "double-angle-lost", Typed = () => $"p < {-2 * A} or p > {2 * A}", Help = $"Write the left side with `{F2} 2x` first. What is its amplitude?" } }
                    : F2 == "sin" ? new List<Slip> { new Slip { Code = "only-the-highest", Typed = () => $"p = {A}", Help = "That value is right. A level line can touch the graph at another height too." }, new Slip { Code = "double-angle-lost", Typed = () => $"p = {-2 * A} or p = {2 * A}", Help = "Write the left side with `sin 2x` first. What is its amplitude?" } }
                    : new List<Slip> { new Slip { Code = "ends-not-counted", Typed = () => $"p = {-A} or p = {A}", Help = "One of the two values is right. Count the points for each value, also at −180° and 180°." }, new Slip { Code = "other-end", Typed = () => $"p = {(count == 2 ? A : -A)}", Help = "Count the points again. The ends of the interval, −180° and 180°, belong to it." } },
                Working = () => new[] { $"`{left} = {twice}`", $"The range of `y = {twice}` is `{-A} <= y <= {A}`.", count == 0 ? "The line `y = p` misses the graph above and below this range." : F2 == "sin" ? "The line `y = p` touches the graph at its two highest points or at its two lowest points." : "There are three highest points (at −180°, 0° and 180°) and two lowest points (at −90° and 90°).", $"`{answer}`" },
                Show = Look($"Write the left side of the equation as one ratio of `2x`. Compare it with `g`. Then think of a level line `y = p`: how often does it meet the graph?", 0), Prove = Look($"The purple graph is the left side of the equation. The level lines at {A} and −{A} only touch it: at {tops} highest points and at two lowest points. Between them a line meets the graph more often.", 0, "count")
            });
            if (count > 0) Questions[Questions.Count - 1].Reply.Hint = "p = …";
        }
    }
}
