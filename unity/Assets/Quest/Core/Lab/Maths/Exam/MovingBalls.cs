using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// Three moving artworks. One motor turns through x, and balls slide up and down on rails. 1.1 to 1.4: an elastic cord between two balls, and where it is
    /// longest. 1.5: a light bar that shines on a ball, a tan x = b cos x, which has only one value of sin x. 1.6: three balls in one straight line, so that
    /// their heights are an arithmetic sequence, and an equation of four terms that factorises by grouping.
    /// </summary>
    public class MovingBalls : MathsProblem
    {
        const string Top = "DC2626", Low = "1D4ED8", Cord = "B45309", Third = "7C3AED", Good = "047857"; const double Mid = 3.9, RailA = -4.4, Light = -2.2, Gap = 3.6, Motor = -6.45, MotorHigh = 1.95;
        static readonly string[] Works = { "Two balls", "The light", "Three balls" };

        int c, a, q; bool sine; int from, to; double longest, ratioX;                 // f = q ± c cos 2x above g = a sin x or a cos x
        int p, r, way; double reach, near;                                           // (p² − r²) tan x = way·p·r cos x, so sin x = way·r/p
        int n, k, s; bool turned; double steep, big;                                 // n sin x cos x ; k(cos² x + s cos x) ; s n sin x

        Plane graph, stage; Curve f, g; Outline cord, cord2, linkF, linkG, zero, level, beam, back, arc, stick; Spot spotP, spotQ, dot; Name nameF, nameG, nameX, nameP, nameQ, nameZero, nameL; readonly Name[] tags = new Name[3];
        readonly Prop[] rails = new Prop[3], balls = new Prop[3]; Prop motor, light, wall; LabChoice work; LabSlider turn; double shown; Question range, cut, length, longestAt, only, general, line;

        double F(double x) => q + (sine ? c : -c) * Cos(2 * x); double G(double x) => a * Value(sine ? "sin" : "cos", x);
        string TextF => sine ? $"{q} + {Wave(c, "cos", 2)}" : $"{q} - {Wave(c, "cos", 2)}"; string TextG => Wave(a, sine ? "sin" : "cos", 1);
        int TanSize => p * p - r * r; int CosSize => way * p * r; string TextTan => Wave(TanSize, "tan", 1); string TextCos => Wave(CosSize, "cos", 1);
        double[] Three(double x) { var h = new[] { n * Sin(x) * Cos(x), k * (Cos(x) * Cos(x) + s * Cos(x)), s * n * Sin(x) }; if (turned) Array.Reverse(h); return h; }
        string[] ThreeText { get { var t = new[] { (n == 1 ? "" : $"{n}") + "sin x * cos x", Sum((k, "cos^2 x"), (s * k, "cos x")), Wave(s * n, "sin", 1) }; if (turned) Array.Reverse(t); return t; } }

        public override string Id => "exam-trig-conditions";
        public override string Title => "The moving artworks";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "One motor moves the balls of three artworks. Find out when an elastic cord is longest, when a light shines on a ball, and when three balls lie in one straight line.";
        public override string[] Problem => new[]
        {
            "Anele makes moving artworks for an art centre in Makhanda. In each artwork, balls slide up and down on rails. A motor turns through an angle `x` and moves them. Heights are in decimetres (dm) above the level of the grey line. A height below that line is negative.",
            $"Two balls. The red ball P has the height `f(x) = {TextF}`, and the blue ball Q has the height `g(x) = {TextG}`. They are on the same rail, and an elastic cord PQ joins them. The graphs of `f` and `g` are drawn for `x elem [0° ; 360°]`. PQ is parallel to the `y`-axis.",
            $"The light. A light bar turns through `x`. Its red end and its blue end shine in opposite directions. One of the two lights shines on a tall wall, at the height `{TextTan}`. A ball slides up and down at this wall, and it has the height `{TextCos}`.",
            $"Three balls. Three rails stand at equal distances from each other. From left to right, the balls have the heights `{ThreeText[0]}`, `{ThreeText[1]}` and `{ThreeText[2]}`. A straight stick can touch all three balls only when these heights form an arithmetic sequence.",
            "Round angles to TWO decimal places where necessary."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 6.2", "NSC November 2025 P2, question 6.2", "NSC May/June 2023 P2, question 5.5", "NSC May/June 2022 P2, question 5.2", "NSC November 2021 P2, question 6.2", "NSC November 2019 P2, question 6" };
        public override string Model => "In a real artwork a computer or a set of cams must move each ball. Here every ball follows its equation exactly. Each artwork is drawn with its own scale.";
        public override string[] DataSheet => new[] { "`sin 2x = 2sin x * cos x`", "`cos 2x = cos^2 x - sin^2 x = 1 - 2sin^2 x = 2cos^2 x - 1`", "`T_n = a + (n - 1)d`" };

        void Choose()
        {
            int Sign() => Random.Next(2) == 0 ? 1 : -1; int size;
            (c, size) = new[] { (1, 2), (1, 3), (2, 3), (2, 5), (3, 4), (3, 5), (3, 8) }[Random.Next(7)]; a = size * Sign(); q = c + size + 1 + Random.Next(2); sine = Random.Next(2) == 0;
            // PQ = q + c - 2c u² - a u, where u is sin x or cos x: it is longest when u = -a/(4c).
            double u = -(double)a / (4 * c), inv = sine ? Math.Asin(u) * 180 / Math.PI : Math.Acos(u) * 180 / Math.PI; bool inner = Random.Next(2) == 0;
            if (sine) { (from, to, longest) = inner ? (90, 270, 180 - inv) : u > 0 ? (0, 90, inv) : (270, 360, 360 + inv); } else (from, to, longest) = inner ? (0, 180, inv) : (180, 360, 360 - inv);
            ratioX = u;
            (p, r) = new[] { (3, 1), (3, 2), (4, 3), (4, 1) }[Random.Next(4)]; way = Sign(); near = Math.Asin((double)r / p) * 180 / Math.PI; reach = Math.Min(2.6, 3 * TanSize / (double)(p * r));
            (n, k) = new[] { (1, 1), (1, 2), (3, 1), (3, 2), (5, 2), (5, 3), (3, 4) }[Random.Next(7)]; k *= Sign(); s = Sign(); turned = Random.Next(2) == 0; steep = Math.Atan(2.0 * k / n) * 180 / Math.PI; if (steep < 0) steep += 180; big = Math.Max(n, 2 * Math.Abs(k));
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometryArtRoom"; motor = Scene.Add("TrigonometryArtMotor", Motor, MotorHigh); light = Scene.Add("TrigonometryArtLight", Light, Mid); wall = Scene.Add("TrigonometryArtWall", Light + reach, 0);
            for (int i = 0; i < 3; i++) { rails[i] = Scene.Add("TrigonometryArtRail"); balls[i] = Scene.Add("TrigonometryArtBall"); }
            double lo = -Math.Abs(a), hi = q + c, unit = 9.3 / 392, tall = 5.1 / (hi - lo), zeroAt = Mid - (lo + hi) / 2 * tall;
            graph = new Plane(Scene, -14, 378, lo - 0.75 / tall, hi + 0.75 / tall, unit, tall, new V3(-1.9 + 14 * unit, zeroAt, 0)) { StepX = 90, StepY = hi - lo <= 10 ? 1 : hi - lo <= 20 ? 2 : 5, TextX = v => $"{Num(v)}°", BoardAlpha = 1 };
            stage = new Plane(Scene, -7.6, 7.6, -3.3, 3.4, 1, 1, new V3(0, Mid, 0)) { Board = null, Grid = false, Numbers = false, Axes = false };
            f = graph.Curve(Top, F); g = graph.Curve(Low, G); f.From = g.From = 0; f.To = g.To = 360; nameF = graph.Name("`f`", 0, 0, 90, Top); nameG = graph.Name("`g`", 0, 0, 270, Low); double at = sine ? 180 : 90; nameF.To(at, F(at)); nameG.To(at, G(at)); nameF.Side = 90; nameG.Side = 270;
            zero = stage.Line(Grey); zero.Pixels = 2; nameZero = stage.Name("0", 0, 0, 180, Grey); linkF = stage.Line(Top); linkG = stage.Line(Low); linkF.Dashed = linkG.Dashed = true; linkF.Pixels = linkG.Pixels = 2; cord = stage.Line(Cord); cord.Pixels = 5; cord2 = graph.Line(Cord); cord2.Pixels = 5;
            spotP = graph.Spot(Top, 0, 0, "P", 0); spotQ = graph.Spot(Low, 0, 0, "Q", 0); nameP = stage.Name("P", 0, 0, 180, Top); nameQ = stage.Name("Q", 0, 0, 180, Low); nameX = stage.Name("`x`", 0, 0, 0, Third); arc = stage.Line(Third); arc.Pixels = 3;
            level = stage.Line(Grey); level.Dashed = true; level.Pixels = 2; beam = stage.Line("EF4444"); back = stage.Line("3B82F6"); beam.Pixels = back.Pixels = 4; dot = stage.Spot("EF4444", 0, 0); dot.Pixels = 6; nameL = stage.Name("", 0, 0, 0, Ink); stick = stage.Line(Grey); stick.Pixels = 5; for (int i = 0; i < 3; i++) tags[i] = stage.Name("", 0, 0, 90, new[] { Top, Cord, Low }[i]);

            Cords(); Lights(); Lines();
            work = Choice("work", "Look at", Works); turn = Slider("turn", "The motor has turned through `x`", 0, 360, 5, 30, "°"); shown = 30;
            Read("`x`", () => $"`{Num(turn.Value, 2)}°`"); Read("Heights in dm", Heights); Read("Cord PQ", () => work.Index != 0 ? "–" : longestAt.Closed ? $"{Num(F(turn.Value) - G(turn.Value), 2)} dm" : "?");
            Formula = () => work.Index == 0 ? $"`col(F87171 ; f(x) = {TextF})` and `col(7DB4FF ; g(x) = {TextG})`" : work.Index == 1 ? $"`col(F87171 ; {TextTan}) = col(7DB4FF ; {TextCos})`" : $"`{ThreeText[0]}` ; `{ThreeText[1]}` ; `{ThreeText[2]}`"; Message = "Read the problem. Turn the motor, and look at the three artworks.";
        }
        string Heights()
        {
            double x = turn.Value; string Dm(double v) => double.IsNaN(v) ? "none" : Num(v, 2); if (work.Index == 0) return length.Closed ? $"P {Dm(F(x))}, Q {Dm(G(x))}" : "?";
            if (work.Index == 1) return general.Closed ? $"light {Dm(TanSize * Tan(x))}, ball {Dm(CosSize * Cos(x))}" : "?"; return line.Closed ? string.Join("; ", Three(x).Select(Dm)) : "?";
        }

        Action Look(int which, string say, double x) => () => { work.Index = which; turn.Value = x; Message = say; };

        protected override void Pose(double dt)
        {
            See(Scene, -7.6, 7.6, Mid - 3.35, Mid + 3.45, 66, 62, 6); int w = work.Index; shown += (turn.Value - shown) * Math.Min(1, dt * 5); if (Math.Abs(shown - turn.Value) < 0.2) shown = turn.Value; double x = shown; bool two = w == 0, lit = w == 1, three = w == 2;
            graph.Show(two); f.Visible = g.Visible = nameF.Visible = nameG.Visible = spotP.Visible = spotQ.Visible = cord.Visible = cord2.Visible = linkF.Visible = linkG.Visible = nameP.Visible = nameQ.Visible = two; spotP.Name.Visible = spotQ.Name.Visible = two; motor.Visible = !lit; light.Visible = wall.Visible = beam.Visible = back.Visible = level.Visible = nameL.Visible = lit; stick.Visible = three; foreach (var t in tags) t.Visible = three;
            motor["Dial"].Turn = light["Bar"].Turn = new V3(0, 0, x); for (int i = 0; i < 3; i++) rails[i].Visible = balls[i].Visible = three || i == 0;
            void Ball(int i, double at, double high, string colour) { rails[i].At = new V3(at, 0, 0); balls[i].At = new V3(at, Mid + high, 0); balls[i]["Ball"].Colour = colour; }
            double ax = lit ? Light : Motor, ay = lit ? 0 : MotorHigh - Mid, ar = lit ? 0.95 : 0.72; arc.Points = Plane.Round(ax, ay, ar, 0, Math.Max(0.5, x)); arc.Visible = nameX.Visible = x > 4; double half = Math.Min(x / 2, 60); nameX.To(ax + ar * Cos(half), ay + ar * Sin(half)); nameX.Side = half;
            if (two)
            {
                double tall = graph.UnitY, up = graph.Origin.Y - Mid, y1 = F(x) * tall + up, y2 = G(x) * tall + up, at = graph.Origin.X + x * graph.UnitX; Ball(0, RailA, y1, Top); balls[1].Visible = true; balls[1].At = new V3(RailA, Mid + y2, 0); balls[1]["Ball"].Colour = Low;
                cord.To((RailA, y1 - 0.2), (RailA, y2 + 0.2)); cord2.To((x, F(x)), (x, G(x))); spotP.To(x, F(x)); spotQ.To(x, G(x)); spotP.Name.Side = spotQ.Name.Side = x > 300 ? 180 : 0; linkF.To((RailA + 0.2, y1), (at, y1)); linkG.To((RailA + 0.2, y2), (at, y2)); nameP.To(RailA - 0.2, y1); nameQ.To(RailA - 0.2, y2);
                zero.To((-5.3, up), (-3.4, up)); nameZero.To(-5.3, up);
            }
            else if (lit)
            {
                double end = Light + reach, u = reach / TanSize, ball = CosSize * Cos(x) * u, tan = Tan(x), high = reach * tan; bool hits = !double.IsNaN(tan) && Math.Abs(high) <= 3.25, red = Cos(x) > 0; Ball(0, end, ball, Third); rails[0].Visible = false;
                // Each light goes on to the wall, or to the edge of the picture.
                (double, double) Ray(int sign) { double cx = Cos(x) * sign, sy = Sin(x) * sign, far = cx > 1e-9 ? reach / cx : cx < -1e-9 ? (Light + 7.4) / -cx : 99; if (sy > 1e-9) far = Math.Min(far, 3.3 / sy); if (sy < -1e-9) far = Math.Min(far, 3.2 / -sy); return (Light + far * cx, far * sy); }
                beam.To((Light + 0.5 * Cos(x), 0.5 * Sin(x)), Ray(1)); back.To((Light - 0.5 * Cos(x), -0.5 * Sin(x)), Ray(-1)); dot.To(end, hits ? high : 0); dot.Visible = hits; dot.Colour = red ? "EF4444" : "3B82F6";
                level.To((end, ball), (end + 2.2, ball)); level.Colour = hits && Math.Abs(high - ball) < 1e-3 ? Good : Third; nameL.To(end + 0.25, ball); nameL.Text = hits && Math.Abs(high - ball) < 1e-3 ? "The light shines on the ball." : $"`{TextCos}`"; nameL.Side = 60; nameL.Colour = level.Colour; zero.To((-7.3, 0), (6.8, 0)); nameZero.To(6.8, 0); nameZero.Side = 0;
            }
            else
            {
                double u = 2.75 / big; var h = Three(x).Select(v => v * u).ToArray(); var text = ThreeText; for (int i = 0; i < 3; i++) { double at = -2.6 + i * Gap; Ball(i, at, h[i], new[] { Top, Cord, Low }[i]); tags[i].Text = $"`{text[i]}`"; tags[i].To(at, i == 1 ? 3.15 : -3.05); tags[i].Side = 0; tags[i].Middle = true; }
                double slope = (h[2] - h[0]) / (2 * Gap); double Stick(double at) => h[0] + slope * (at + 2.6); bool fits = Math.Abs((h[0] + h[2]) / 2 - h[1]) < 1e-3; stick.To((-3.4, Stick(-3.4)), (-2.6 + 2 * Gap + 0.8, Stick(-2.6 + 2 * Gap + 0.8))); stick.Colour = !fits ? "94A3B8" : Math.Abs(slope) > 1e-3 ? Good : Top; zero.To((-3.9, 0), (6.4, 0)); nameZero.To(-3.9, 0); nameZero.Side = 180;
            }
            if (!lit) dot.Visible = false; if (two) nameZero.Side = 180;
        }

        static readonly string[] Keys = { "x", "=", "°", "k", "·", "or", "−", "±", "∈", "ℤ" };
        static string Deg(double v) => $"{Fixed(v, 2)}°";
        static string Family(double start, int step) => $"x = {Deg(start)} + k*{step}°";
        static string Whole(int start, int step) => $"x = {start}° + k*{step}°";

        void Cords()
        {
            int most = q + c, least = q - c, size = Math.Abs(a); string cos = $"cos 2x";
            Questions.Add(range = new Question
            {
                Number = "1.1", Concept = "Range of a trigonometric function", Marks = 2, Level = 1, Ask = "Look at the artwork with two balls. Write down the range of `f`.", Reply = Reply.Interval($"{least} <= y <= {most}").With("y", "≤", "<", "≥", ">", "∈", "[", ";", "]", "−"),
                Slips =
                {
                    new Slip { Code = "middle-forgotten", Typed = () => $"{-c} <= y <= {c}", Help = $"That is the range without the number {q}. This number moves the whole graph up." }, new Slip { Code = "ends-left-out", Typed = () => $"{least} < y < {most}", Help = "The numbers are right. But the ball does reach its highest and its lowest place." },
                    new Slip { Code = "other-graph", Typed = () => $"{-size} <= y <= {size}", Help = "That is the range of `g`. Look at the red graph." }, new Slip { Code = "domain-for-range", Typed = () => "0 <= y <= 360", Help = "Those are values of `x`. The range is about the heights." }
                },
                Working = () => new[] { $"`-1 <= {cos} <= 1`, so the graph goes {c} up and {c} down from {q}.", $"`{least} <= y <= {most}`, or `y elem [{least} ; {most}]`" },
                Show = Look(0, "Turn the motor. The red ball P moves between a lowest and a highest height.", 45), Prove = Look(0, $"Here the red ball is at the end of its movement. It never leaves the heights from {least} to {most}.", sine ? 0 : 90)
            });
            Questions.Add(cut = new Question
            {
                Number = "1.2", Concept = "Period", Marks = 1, Level = 1, Ask = "Write down the period of `f`, in degrees.", Reply = Reply.Exact("180").With("°"),
                Slips = { new Slip { Code = "k-forgotten", Typed = () => "360", Help = "That is the period of `g`. How many whole waves does the red graph have from 0° to 360°?" }, new Slip { Code = "times-k", Typed = () => "720", Help = "The 2 before `x` makes the waves shorter, not longer." }, new Slip { Code = "half-period", Typed = () => "90", Help = "That is from a highest point to the next lowest point. A period is a whole wave." } },
                Working = () => new[] { "`(360°)/2 = 180°`" }, Show = Look(0, "Turn the motor from 0°. After how many degrees does the red ball start the same movement again?", 0), Prove = Look(0, "The red ball is back at the height that it had at 0°, and its movement starts again.", 180)
            });
            int x0 = sine ? new[] { 90, 270 }[Random.Next(2)] : new[] { 180, 360 }[Random.Next(2)], y1 = (int)Math.Round(F(x0)), y2 = (int)Math.Round(G(x0)), pq = y1 - y2; string ratio = sine ? "sin" : "cos"; double c2 = Cos(2 * x0);
            Questions.Add(length = new Question
            {
                Number = "1.3", Concept = "Vertical distance between two graphs", Marks = 2, Level = 1, Unit = "dm", Ask = $"Calculate the length of the cord PQ when `x = {x0}°`.", Reply = Reply.Exact($"{pq}").With("PQ", "=", "−"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "added-heights", Typed = () => $"{y1 + y2}", Help = "Subtract the height of Q from the height of P. Be careful when a height is negative." }, new Slip { Code = "only-p", Typed = () => $"{y1}", Help = "That is the height of P above the grey line. Where is Q?" },
                    new Slip { Code = "angle-not-doubled", Typed = () => $"{(sine ? q : q - c * (int)Math.Round(Cos(x0))) - y2}", Help = $"In `f`, the angle is `2x`. So you need `cos {2 * x0}°`." }
                }.Where(t => t.Typed() != $"{pq}").ToList(),
                Working = () => new[] { $"`f({x0}°) = {q} {(sine ? "+" : "-")} {(c == 1 ? "" : $"{c}")}cos {2 * x0}° = {y1}` and `g({x0}°) = {(a == 1 ? "" : a == -1 ? "-" : $"{a}")}{ratio} {x0}° = {y2}`", $"`PQ = {y1} - {Sub(y2)} = {pq}`" },
                Show = Look(0, $"The motor is at {x0}°. The brown line PQ on the graph is as long as the cord. How high is P, and how high is Q?", x0), Prove = Look(0, $"The red ball is at {y1} dm and the blue ball at {y2} dm.".Replace("at -", "at −"), x0)
            });
            string square = $"{ratio}^2 x", one = $"{ratio} x", identity = sine ? "1 - 2sin^2 x" : "2cos^2 x - 1", quadratic = Sum((-2 * c, square), (-a, one), (q + c, "")); var root = new Fraction(-a, 4 * c); double Mirror(double u) { double v = sine ? Math.Asin(u) * 180 / Math.PI : Math.Acos(u) * 180 / Math.PI; return new[] { v, sine ? 180 - v : -v, v + 360, 360 - v }.First(t => t > from && t < to); }
            bool flipped = sine ? from == 90 : true; double other = longest <= 180 ? (sine ? longest > 90 ? 180 - longest : 180 - longest : 360 - longest) : sine ? 540 - longest : 360 - longest; if (other > 360) other -= 360; if (other < 0) other += 360;
            string signs = $"{q} {(sine ? "+" : "-")} {(c == 1 ? "" : $"{c}")}";
            Questions.Add(longestAt = new Question
            {
                Number = "1.4", Concept = "Where the distance between two trigonometric graphs is greatest", Marks = 5, Level = 3, Ask = $"Calculate the value of `x`, with `{from}° <= x <= {to}°`, for which the length of the cord PQ is a MAXIMUM.", Reply = Reply.Rounded(longest, 2).With("x", "=", "°"),
                Slips = new List<Slip>
                {
                    new Slip { Code = "sign-lost", Typed = () => flipped ? Fixed(Mirror(-ratioX), 2) : Fixed(Math.Abs(Math.Asin(ratioX) * 180 / Math.PI), 2), Help = $"Look at the signs again. At the turning point `{one} = -b/(2a)`. And `PQ = f(x) - g(x)`, so the sign of `{TextG}` changes." },
                    new Slip { Code = "outside-the-interval", Typed = () => Fixed(other, 2), Help = $"At that angle the cord is longest too. But it doesn't lie between {from}° and {to}°. In which other quadrant does `{one}` have the same value?" },
                    new Slip { Code = "highest-point", Typed = () => sine ? from == 90 ? "180" : $"{(from == 0 ? 0 : 360)}" : $"{from + 90}", Help = "There the red ball P is at its highest place. But the blue ball Q moves too. Work with the length PQ." }
                }.Where(t => t.Typed() != Fixed(longest, 2)).ToList(),
                Working = () => new[]
                {
                    $"`PQ = f(x) - g(x) = {TextF} {(a < 0 ? "+" : "-")} {Wave(size, ratio, 1)}`", $"`PQ = {signs}({identity}) {(a < 0 ? "+" : "-")} {Wave(size, ratio, 1)} = {quadratic}`", $"This is a parabola in `{one}` that opens downwards. The maximum is where `{one} = -b/(2a) = -({-a})/(2({-2 * c}))`", $"`{one} = {root}`", $"`x = {Deg(longest)}`"
                },
                Show = Look(0, $"Turn the motor from {from}° to {to}°. The cord becomes longer and then shorter. Write PQ with only `{one}` in it. What kind of expression is it?", from), Prove = Look(0, $"Here the cord is longest. A little more or a little less, and it is shorter.", longest)
            });
        }

        void Lights()
        {
            int m = TanSize, b = Math.Abs(CosSize); string minus = way > 0 ? "" : "-", back = $"{m}sin x = {minus}{b}"; var root = new Fraction(way * r, p); var none = new Fraction(-way * p, r); string factors = $"({p}sin x {(way > 0 ? "-" : "+")} {r})({(r == 1 ? "" : $"{r}")}sin x {(way > 0 ? "+" : "-")} {p})";
            // m sin x = way b (1 - sin² x) gives b sin² x + way m sin x - b = 0.
            string quad = Sum((b, "sin^2 x"), (way * m, "sin x"), (-b, "")); double angle = way > 0 ? 180 - near : 180 + near, second = way > 0 ? near : 360 - near;
            Questions.Add(only = new Question
            {
                Number = "1.5.1", Concept = "Show that there is only one solution", Marks = 4, Level = 4, Ask = $"Look at the artwork with the light. The light shines on the ball when `{TextTan} = {TextCos}`. Show, WITHOUT using a calculator, that `sin x = {root}` is the ONLY solution of this equation. Put the lines in order, and leave out the two wrong lines.",
                Steps = new Steps
                {
                    Lines = new[] { $"`({m}sin x)/(cos x) = {TextCos}`", $"`{back}cos^2 x`", $"`{back}(1 - sin^2 x)`", $"`{quad} = 0`", $"`{factors} = 0`", $"`sin x = {root}` or `sin x = {none}`", $"But `-1 <= sin x <= 1`, so only `sin x = {root}` is possible." },
                    Extra = new[] { $"`{back}(1 + sin^2 x)`", $"But `tan x` has no value where `cos x = 0`, so only `sin x = {none}` is possible." }
                },
                Why = $"Write `tan x` as `(sin x)/(cos x)`, and `cos^2 x` as `1 - sin^2 x`. Then you have a quadratic equation in `sin x`. One factor gives a value outside the range of `sin x`. You may multiply by `cos x`, because `cos x` is not 0 where `tan x` has a value.",
                Show = Look(1, "Turn the light bar. One of its two lights shines on the wall. The purple ball moves up and down at the same wall.", way > 0 ? 75 : 285), Prove = Look(1, $"Here `sin x = {root}`, and the light shines on the ball.", second)
            });
            Questions.Add(general = new Question
            {
                Number = "1.5.2", Concept = "General solution with a condition", Marks = 2, Level = 2, Ask = $"When `cos x < 0`, the BLUE light shines on the wall. Hence, determine the general solution of `{TextTan} = {TextCos}` if `cos x < 0`.", Reply = Reply.General(Family(angle, 360)).With(Keys),
                Slips =
                {
                    new Slip { Code = "condition-forgotten", Typed = () => $"{Family(angle, 360)} or {Family(second, 360)}", Help = "Both parts are solutions of the equation. But in one of them `cos x` is positive." }, new Slip { Code = "wrong-quadrant", Typed = () => Family(second, 360), Help = "There `cos x` is positive, and the red light shines on the wall." },
                    new Slip { Code = "wrong-period", Typed = () => Family(angle, 180), Help = "Is `sin x` the same after half a turn? Its period is 360°." }, new Slip { Code = "sign-lost", Typed = () => Family(way > 0 ? 180 + near : 180 - near, 360), Help = $"There `sin x` has the wrong sign. It must be `{root}`." }
                },
                Working = () => new[] { $"`sin x = {root}`: the reference angle is {Deg(near)}", $"`sin x {(way > 0 ? ">" : "<")} 0` and `cos x < 0`: `x` is in the {(way > 0 ? "second" : "third")} quadrant.", $"`{Family(angle, 360)}`, `k elem ZZ`" },
                Show = Look(1, $"Here the blue light shines on the wall. You know that `sin x = {root}`. In which quadrant is `x`, if `cos x` is negative?", 180), Prove = Look(1, "The blue light shines on the ball. After every full turn it does so again.", angle)
            });
        }

        void Lines()
        {
            var t = ThreeText; string plus = s > 0 ? "+" : "-", bracket = $"(cos x {plus} 1)"; var tan = new Fraction(2 * k, n); double other = Math.Atan((double)n / (2 * k)) * 180 / Math.PI; if (other < 0) other += 180; int flat = s > 0 ? 180 : 0; string own = Family(steep, 180);
            string In(string text) => text[0] == '-' || text.Contains(" + ") || text.Contains(" - ") ? $"({text})" : text;
            Questions.Add(line = new Question
            {
                Number = "1.6", Concept = "Group four terms, and then use tan", Marks = 6, Level = 3,
                Ask = $"Look at the artwork with three balls. The heights `{t[0]}` ; `{t[1]}` ; `{t[2]}` are the first three terms of an arithmetic sequence when the stick touches all three balls. The constant difference of the sequence is NOT zero. Determine the general solution for `x`.", Reply = Reply.General(own).With(Keys),
                Slips =
                {
                    new Slip { Code = "zero-difference-kept", Typed = () => $"{Whole(flat, 360)} or {own}", Help = $"The equation has both parts. But when `cos x = {-s}`, all three heights are 0. What is the constant difference then?" }, new Slip { Code = "only-zero-difference", Typed = () => Whole(flat, 360), Help = "There all three heights are 0, so the constant difference is 0. The other factor gives the solutions that you need." },
                    new Slip { Code = "wrong-period", Typed = () => Family(steep, 360), Help = "The angle is right. But the period of `tan x` is 180°." }, new Slip { Code = "tan-upside-down", Typed = () => Family(other, 180), Help = "`tan x = (sin x)/(cos x)`. Divide both sides by `cos x`, and then by the number before `sin x`." }, new Slip { Code = "sign-lost", Typed = () => Family(180 - steep, 180), Help = "The size of the angle is right, but `tan x` has the wrong sign." }
                },
                Working = () => new[]
                {
                    $"`{In(t[1])} - {In(t[0])} = {In(t[2])} - {In(t[1])}`, so `{Sum((2 * k, "cos^2 x"), (2 * k * s, "cos x"))} = {Sum((n, "sin x * cos x"), (s * n, "sin x"))}`", $"`{Sum((n, $"sin x{bracket}"), (-2 * k, $"cos x{bracket}"))} = 0`", $"`{bracket}({Sum((n, "sin x"), (-2 * k, "cos x"))}) = 0`",
                    $"`cos x = {-s}` or `{Sum((n, "sin x"))} = {Sum((2 * k, "cos x"))}`. When `cos x = {-s}`, the heights are 0 ; 0 ; 0 and the difference is 0, so this is not a solution.", $"`tan x = {tan}`", $"`{own}`, `k elem ZZ`"
                },
                Show = Look(2, "The stick lies on the first and the last ball. When does it touch the ball in the middle too? Then the three heights go up, or down, by equal steps.", Far()), Prove = Look(2, $"The green stick touches all three balls. At {flat}° it does too, but there it is level: the constant difference is 0.", steep)
            });
        }
        /// <summary>An angle where the stick is far from the ball in the middle.</summary>
        double Far() => Enumerable.Range(1, 35).Select(i => i * 10.0).OrderByDescending(x => { var h = Three(x); return Math.Abs((h[0] + h[2]) / 2 - h[1]); }).First();
    }
}
