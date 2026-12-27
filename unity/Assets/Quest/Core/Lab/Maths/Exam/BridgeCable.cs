using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// The main cable of a footbridge is the parabola f(x) = a(x - p)² + q, above the deck, which is the x-axis. The learner moves an inspector along the cable, or moves
    /// the whole cable up and down, f(x) + k, or turns the beam y = mx + n of a lamp at L(0 ; n) until it is a tangent. It touches the cable at x = t or x = -t.
    /// </summary>
    public class BridgeCable : MathsProblem
    {
        const string Cable = "1D4ED8", Beam = "B45309", Moved = "0F766E", Red = "DC2626", Good = "10B981", LightF = "7DB4FF", LightK = "5EEAD4", LightM = "FBBF24"; const double Wide = 14.5, High = 10.2, TowerHigh = 6;
        Fraction a; int p, q, n, t, u, v; double half, x0, x1, y0, y1, ux, uy;                                    // B is at x = u and D at x = v, and the towers are `half` to the left and right of C
        Fraction B => -2 * a * p; Fraction C0 => a * p * p + q; Fraction Y(int x) => a * (x - p) * (x - p) + q; double F(double x) => a.Value * (x - p) * (x - p) + q; Fraction Slope(int x) => 2 * a * (x - p);
        Fraction Mean => a * (u + v - 2 * p); Fraction M1 => Math.Min(Slope(t).Value, Slope(-t).Value) == Slope(t).Value ? Slope(t) : Slope(-t); Fraction M2 => M1 == Slope(t) ? Slope(-t) : Slope(t);
        string TextF => Poly("x", a, B, C0); string Turn => $"{Lead(a)}{Factor("x", p)}^2 + {q}"; static string Lead(Fraction k) => k == 1 ? "" : $"{k} "; string Line(Fraction m, Fraction c) => Sum((m, "x"), (c, ""));

        Plane plane; Curve main; readonly Curve[] far = new Curve[2]; Curve old; Outline chord, run, rise, axis, floor, beam, second, pole; readonly Outline[] bars = new Outline[2]; Spot sB, sC, sD, sL, touch, other; Name nameF, nameM; Shape hangers; readonly Prop[] towers = new Prop[2]; Prop person, lamp;
        LabChoice mode; LabSlider x, k, m; Handle grip; Question show, falls, mean, tangent, none, product, touches; string built = ""; bool follow;                                // follow: the red line goes from D to the inspector

        public override string Id => "exam-functions-bridge-cable";
        public override string Title => "The cable of the footbridge";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "The cable of a bridge is a parabola. Find its equation, its average gradient, and its tangent at a point. Move the cable until the equation has no real roots, and turn a beam of light until it is a tangent.";
        public override string[] Problem => new[]
        {
            "A long footbridge hangs over a river near Port St Johns, in the Eastern Cape. The picture shows the bridge from the side. The `x`-axis is the deck, where people walk. On the `x`-axis 1 unit is 10 m, and on the `y`-axis 1 unit is 1 m.",
            $"The main cable hangs between two towers along the graph of `f`, which is a parabola. Its lowest point is the turning point `C({p} ; {q})`. `B({u} ; {Y(u)})` is a point on the cable, and D is the point on the cable where `x = {v}`.",
            $"There is a lamp on a pole, at the point `L(0 ; {n})`. At night it sends a straight beam of light upwards, to the left or to the right. The beam lies on the line `y = mx + {n}`.",
            "Nomvula inspects the cable and moves along it. Give your answers in the units of the axes."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 5", "NSC May/June 2025 P1, question 5", "NSC May/June 2022 P1, question 6", "NSC May/June 2021 P1, question 5", "NSC November 2020 P1, question 4.2" };
        public override string Model => "A cable that carries a heavy, level deck really hangs in the form of a parabola. The two axes have different units, so the real cable looks much flatter than in the picture. The people, the towers and the lamp are not drawn to scale. In question 1.5 the cable moves, but the towers and the thin hanging cables do not.";
        public override string[] DataSheet => new[] { "`y = a(x + p)^2 + q`", "average gradient `= (f(b) - f(a))/(b - a)`", "`y - y_1 = m(x - x_1)`", "`Delta = b^2 - 4ac`" };

        void Choose()
        {
            var all = new List<Action>();
            foreach (var (k, w, s) in new[] { (new Fraction(1, 4), 2, 4), (new Fraction(1, 4), 1, 3), (new Fraction(1, 4), 1, 5), (new Fraction(1, 2), 1, 3), (new Fraction(1, 8), 2, 6), (new Fraction(1), 1, 2) }) foreach (int side in new[] { -1, 1 }) for (int low = 3; low <= 8; low++) for (int i = -10; i <= 10; i++) for (int j = -10; j <= 10; j++)
            {
                int c = w * side; var drop = k * (s * s - w * w); if (!drop.IsWhole || low - drop.Top < 1 || low - drop.Top > 4 || Math.Abs(i - j) < 2 || i == 0 || j == 0 || i == c || j == c || i + j == 2 * c || Math.Abs(j) == s || Math.Max(Math.Abs(i - c), Math.Abs(j - c)) > s + w) continue;
                Fraction yi = k * (i - c) * (i - c), yj = k * (j - c) * (j - c); if (!yi.IsWhole || !yj.IsWhole) continue;
                int q0 = low, i0 = i, j0 = j; all.Add(() => { a = k; p = c; q = q0; t = s; n = (int)(q0 - drop.Top); u = i0; v = j0; });
            }
            // First the parabola, and then its points: otherwise most problems would have the same wide parabola.
            var shape = Random.Next(6); for (int tries = 0; tries < 400; tries++) { all[Random.Next(all.Count)](); if (tries > 200 || Family == shape) return; }
        }
        int Family => a.Low == 4 ? (Math.Abs(p) == 2 ? 0 : t == 3 ? 1 : 2) : a.Low == 2 ? 3 : a.Low == 8 ? 4 : 5;

        protected override void Build()
        {
            Choose(); half = t + Math.Abs(p) + 0.5; double tall = F(p + half); x0 = p - half * 1.13; x1 = p + half * 1.13; y1 = tall + 1.6; y0 = -Math.Max(2.4, tall * 0.18); ux = Wide / (x1 - x0); uy = High / (y1 - y0); Scene.Room = "FunctionsExamRiverMouth";
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-p * ux, 0, 0)) { StepX = 1, StepY = tall > 11 ? 2 : 1, BoardAlpha = 0.5 }; hangers = Scene.Shape("475569", 1, true);
            for (int i = 0; i < 2; i++) { far[i] = plane.Curve(Cable, F); far[i].Pixels = 1.8; far[i].Dashed = true; towers[i] = Scene.Add("FunctionsExamTower"); towers[i].At = plane.At(p + (i == 0 ? -half : half), 0) + new V3(0, 0, 0.05); towers[i].Scale = tall * uy / TowerHigh; } far[0].To = p - half; far[1].From = p + half;
            old = plane.Curve("64748B", F); old.Dashed = true; old.Pixels = 2.2; main = plane.Curve(Cable, z => F(z) + (mode.Index == 1 ? k.Value : 0)); main.Pixels = 5; old.From = main.From = p - half; old.To = main.To = p + half;
            Outline Thin(string colour, double pixels, bool dashed = false) { var o = plane.Line(colour); o.Pixels = pixels; o.Dashed = dashed; return o; }
            axis = Thin("475569", 2.2, true); floor = Thin("475569", 2.2, true); chord = Thin(Red, 3); run = Thin(Red, 2.2, true); rise = Thin(Red, 2.2, true); pole = Thin("1F2937", 5); beam = Thin("F59E0B", 4.5); second = Thin("F59E0B", 4.5); for (int i = 0; i < 2; i++) bars[i] = Thin(Good, 9);
            sC = plane.Spot("0F172A", p, q, $"`C({p} ; {q})`", -90); sB = plane.Spot("0F172A", u, Y(u).Value, $"`B({u} ; {Y(u)})`", u > p ? -30 : 210); sD = plane.Spot("0F172A", v, Y(v).Value, "D", v > p ? -30 : 210); sL = plane.Spot("0F172A", 0, n, "L", p > 0 ? 180 : 0); touch = plane.Spot(Good, 0, 0); other = plane.Spot(Good, 0, 0); touch.Pixels = other.Pixels = 8;
            nameF = plane.Name("`f`", 0, 0, 45, Cable); nameM = plane.Name("", 0, 0, 45, Beam); person = Scene.Add("FunctionsExamRider"); lamp = Scene.Add("FunctionsExamLamp");

            mode = Choice("mode", "What do you want to move?", new[] { "Nomvula, along the cable", "The whole cable, up or down", "The beam of the lamp" }, () => Clear());
            x = Slider("x", "Nomvula, at `x`", Math.Ceiling((p - half) * 4) / 4, Math.Floor((p + half) * 4) / 4, 0.25, p + (p > 0 ? 1 : -1) * Math.Floor(half * 0.6)); x.Visible = () => mode.Index == 0;
            k = Slider("k", "The cable goes up by `k`", -q - 2, 2, 0.5, 0); k.Visible = () => mode.Index == 1; m = Slider("m", "The gradient `m` of the beam", M1.Value - 1, M2.Value + 1, 0.25, 0.25); m.Visible = () => mode.Index == 2; grip = plane.Grip("person", "Nomvula", 0, 0, (z, _) => x.Set(z), 0.25, Red); Ask();
            k.Format = z => none.Closed ? Text.Num(z) : "?"; m.Format = z => touches.Closed ? Text.Num(z) : "?";
            Formula = () => mode.Index == 1 ? $"`y = col({LightF} ; f(x)) + col({LightK} ; {(none.Closed ? Sub(Number(k.Value)) : "k")})`" : mode.Index == 2 ? $"`y = col({LightM} ; {(touches.Closed ? Line(Number(m.Value), n) : $"mx + {n}")})`" : $"`f(x) = col({LightF} ; {(show.Closed ? TextF : $"a{Factor("x", p)}^2 + {q}")})`";
            Read("Nomvula", () => mode.Index == 0 && mean.Closed ? $"`({Num(x.Value)} ; {Num(F(x.Value), 2)})`" : "–"); ReadAfter(product, "Gradient there", () => mode.Index == 0 ? Text.Num(2 * a.Value * (x.Value - p), 3) : "–");
            Read("Places in common", () => mode.Index == 0 ? "–" : mode.Index == 1 ? $"{Roots(q + k.Value)}" : $"{Meets(m.Value)}"); Clear(); Message = "Drag the red circle, and Nomvula moves along the cable. Below, you can also choose the cable or the beam.";
        }
        static Fraction Number(double z) => new Fraction((long)Math.Round(z * 4), 4);
        /// <summary>How often a parabola that opens upwards meets a level line, if its lowest point is so far above the line.</summary>
        static int Roots(double above) => Math.Abs(above) < 1e-9 ? 1 : above > 0 ? 0 : 2;
        /// <summary>How often the beam meets the cable: the discriminant of f(x) = mx + n.</summary>
        int Meets(double g) => Roots((C0.Value - n) * 4 * a.Value - (B.Value - g) * (B.Value - g));
        /// <summary>The part of a line through (z ; h) that is inside the window. To the left is -1, to the right is 1, and 0 is both.</summary>
        (double, double)[] Ray(double g, double z, double h, int side)
        {
            double End(int s) { double e = s > 0 ? x1 : x0; if (Math.Abs(g) > 1e-9) { double top = z + (y1 - h) / g, low = z + (y0 - h) / g, stop = s * g > 0 ? top : low; e = s > 0 ? Math.Min(e, stop) : Math.Max(e, stop); } return e; }
            double from = side > 0 ? z : End(-1), to = side < 0 ? z : End(1); return new[] { (from, h + g * (from - z)), (to, h + g * (to - z)) };
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); int way = mode.Index; bool ride = way == 0; double z = x.Value, h = F(z), pix = plane.Pixel; string key = $"{pix:R} {way == 1}";
            if (key != built) { built = key; var lines = new List<IList<V3>>(); int count = 24; for (int i = 1; i < count; i++) { double at = p - half + 2 * half * i / count; lines.Add(new[] { plane.At(at, 0, 1), plane.At(at, F(at), 1) }); } hangers.Tubes(lines, 0.7 * pix, 5); hangers.Alpha = way == 1 ? 0.35 : 1; }
            main.Colour = way == 1 ? Moved : Cable; old.Visible = way == 1; far[0].Visible = far[1].Visible = way != 1; nameF.Text = way == 1 ? "`y = f(x) + k`" : "`f`"; nameF.Colour = way == 1 ? Moved : Cable; double side = p > 0 ? -1 : 1, letter = p + side * half * 0.62; if (Math.Abs(letter - u) < 0.8 || Math.Abs(letter - v) < 0.8) letter = p + side * half * 0.82; nameF.To(letter, F(letter) + (way == 1 ? k.Value : 0)); nameF.Side = side > 0 ? 160 : 20;
            sB.Visible = sB.Name.Visible = sD.Visible = sD.Name.Visible = sC.Visible = sC.Name.Visible = way != 1;
            pole.To((0, 0), (0, n)); sL.To(0, n); bool shine = way == 2; double g = m.Value; beam.Visible = nameM.Visible = shine; beam.To(Ray(g, 0, n, g < 0 ? -1 : 1)); var end = beam.Points[g < 0 ? 0 : 1]; nameM.Text = $"`y = mx + {n}`"; nameM.To(end.x * 0.72, n + g * end.x * 0.72); nameM.Side = g < 0 ? 210 : -30; if (shine && !second.Visible) { touch.Visible = Meets(g) == 1; int at = g < 0 ? -t : t; touch.To(at, F(at)); }
            if (follow) { double slope = Math.Abs(z - v) < 1e-9 ? Slope(v).Value : (h - F(v)) / (z - v); chord.To(Ray(slope, v, F(v), 0)); chord.Visible = ride; }
            grip.Visible = person.Visible = ride; plane.Put(grip, z, 0);
            // Nomvula and the lamp stand a little in front of the plane, but on the screen they are exactly at their points.
            double near = 1 - 0.5 / Math.Max(4, Scene.Distance); V3 Front(double b, double c) { var s = plane.At(b, c); return new V3(Scene.Target.X + (s.X - Scene.Target.X) * near, Scene.Target.Y + (s.Y - Scene.Target.Y) * near, -0.5); }
            person.At = Front(z, h); person.Scale = Math.Min(Math.Max(0.9, 28 * pix), h * uy / 2); person["Wheels"].Turn = new V3(0, 0, Math.Atan(2 * a.Value * (z - p) * uy / ux) * 180 / Math.PI); lamp.At = Front(0, n); lamp.Scale = Math.Max(1.1, 32 * pix);
        }

        void Clear() { follow = false; foreach (var o in new Drawn[] { chord, run, rise, axis, floor, second, bars[0], bars[1], touch, other }) o.Visible = false; }
        Action Look(int what, string say, Action also = null) => () => { mode.Index = what; Clear(); also?.Invoke(); Message = say; };
        Action At(double where, string say, Action also = null) => Look(0, say, () => { x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(where * 4) / 4)); also?.Invoke(); });
        void Axis() { axis.To((p, y0), (p, y1)); axis.Visible = true; }
        void Legs() { int l = Math.Min(u, v), r = Math.Max(u, v); chord.To((l, F(l)), (r, F(r))); double low = Math.Min(F(l), F(r)); run.To((l, low), (r, low)); int up = F(l) > F(r) ? l : r; rise.To((up, low), (up, Math.Max(F(l), F(r)))); chord.Visible = run.Visible = rise.Visible = true; }
        void Bar(int i, double from, double to) { bars[i].To((Math.Max(x0, from), 0), (Math.Min(x1, to), 0)); bars[i].Visible = true; }

        void Ask()
        {
            Fraction yB = Y(u), yD = Y(v), g = Slope(v), c = yD - g * v; int d = u - p; string set = p > 0 ? $"0 < x < {p}" : $"{p} < x < 0";
            Questions.Add(show = new Question
            {
                Number = "1.1", Concept = "Equation of a parabola from its turning point", Marks = 3, Level = 2, Ask = $"Show that the equation of the cable is `f(x) = {TextF}`. Tap the lines of the solution in the right order. Two lines do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"The turning point is `C({p} ; {q})`, so `f(x) = a{Factor("x", p)}^2 + {q}`", $"`B({u} ; {yB})` is on the graph: `{yB} = a({u} - {Sub(p)})^2 + {q}`", $"`{yB - q} = {(d * d == 1 ? "" : $"{d * d}")}a`, so `a = {a}`", $"`f(x) = {Turn}`", $"`f(x) = {Lead(a)}({Poly("x", 1, -2 * p, p * p)}) + {q} = {TextF}`" },
                    Extra = new[] { $"The turning point is `C({p} ; {q})`, so `f(x) = a{Factor("x", -p)}^2 + {q}`", $"`B({u} ; {yB})` is on the graph: `{u} = a({yB} - {Sub(p)})^2 + {q}`" }
                },
                Why = "The turning point gives `p` and `q`. One more point gives `a`. Then multiply the brackets out.",
                Show = At(p, "You know two points: the lowest point C and the point B. C tells you where the bracket is 0 and how high the cable is there. What does B tell you?", Axis), Prove = At(u, $"Put `x = {u}` into the equation, and you get `{yB}`, the height at B. The smallest value is `{q}`, at `x = {p}`.")
            });
            Questions.Add(falls = new Question
            {
                Number = "1.2", Concept = "Where the cable decreases", Marks = 1, Level = 1, Uses = new[] { "x" }, Ask = "Write down the values of `x` for which `f` is decreasing. The graph of `f` also goes on past the towers.", Reply = Hinted(Reply.Increasing($"x < {p}"), "such as x > 7"),
                Slips = { new Slip { Code = "increasing", Typed = () => $"x > {p}", Help = "There the graph goes up from left to right. Where does it go down?" }, new Slip { Code = "used-y-values", Typed = () => $"x < {q}", Help = "That is the lowest height. The question asks for values of `x`." }, new Slip { Code = "below-the-axis", Typed = () => "x < 0", Help = "The graph does not turn at the `y`-axis. It turns at C." } },
                Working = () => new[] { $"The graph goes down until its turning point `C({p} ; {q})`: `x < {p}`" },
                Show = At(p - half * 0.7, "Move Nomvula slowly from the left to the right. Where does the cable go down, and where does it start to go up?"), Prove = At(p, $"The cable goes down over the green part of the `x`-axis, to the left of {Say(p)}. At C it turns.", () => { Axis(); Bar(0, x0, p); })
            });
            Questions.Add(mean = new Question
            {
                Number = "1.3", Concept = "Average gradient between two points of the cable", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = "Calculate the average gradient of the cable between B and D.", Reply = Reply.Exact(Mean, rounded: 2),
                Slips = { new Slip { Code = "sign", Typed = () => $"{-Mean}", Help = "Subtract in the same order above and below the line. Does the line from the left point to the right point go up or down?" }, new Slip { Code = "only-the-rise", Typed = () => $"{yD - yB}", Help = "That is the change in height. Now divide it by the change in `x`." }, new Slip { Code = "gradient-at-d", Typed = () => $"{g}", Help = "That is the gradient at D only. The average gradient uses B and D." } },
                Working = () => new[] { $"`f({v}) = {yD}`, so `D({v} ; {yD})`", $"average gradient `= ({yD} - {yB})/({v} - {Sub(u)})`", $"`= {Mean}`" },
                Show = At(v, "The red line goes straight from B to D. The average gradient of the cable is the gradient of this line. The dashed lines are the change in `x` and the change in `y`.", Legs), Prove = At(v, $"From B to D, `x` changes by {Say(v - u)} and `y` changes by {Say((yD - yB).Value)}. The gradient of the red line is {Say(Mean.Value)}.", Legs)
            });
            if (Mean != 1 && Mean != -1) mean.Slips.Insert(0, new Slip { Code = "upside-down", Typed = () => $"{1 / Mean}", Help = "You divided the change in `x` by the change in `y`. Gradient is the change in `y` divided by the change in `x`." });
            Questions.Add(tangent = new Question
            {
                Number = "1.4", Concept = "Equation of the tangent at a point", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = "Determine the equation of the tangent to `f` at D. Write it in the form `y = ...`", Reply = Hinted(Reply.Equation($"y = {Line(g, c)}", "y"), "y = …"),
                Slips = { new Slip { Code = "used-average-gradient", Typed = () => $"y = {Line(Mean, yD - Mean * v)}", Help = "That is the line through B and D. It cuts the cable. The gradient of the tangent is `f'(x)` at D." }, new Slip { Code = "used-y-intercept-of-f", Typed = () => $"y = {Line(g, C0)}", Help = "The gradient is right. But the tangent does not cut the `y`-axis where `f` does. Substitute the coordinates of D." }, new Slip { Code = "sign-of-gradient", Typed = () => $"y = {Line(-g, yD + g * v)}", Help = "Look at the cable at D. Does it go up or down from left to right?" }, new Slip { Code = "y-of-d-as-c", Typed = () => $"y = {Line(g, yD)}", Help = "The gradient is right. The height at D is `y` when `x` is not 0. Substitute both coordinates of D." } },
                Working = () => new[] { $"`f'(x) = {Poly("x", 2 * a, B)}`", $"`m = f'({v}) = {g}`", $"`{yD} = {Sub(g)}({v}) + c`, so `c = {c}`", $"`y = {Line(g, c)}`" },
                Show = At(p, "The red line goes through D and Nomvula. Move Nomvula nearer and nearer to D. The line turns until it only touches the cable at D. Then it is the tangent. How do you calculate its gradient?", () => follow = true), Prove = At(v, $"Now the red line is the tangent at D. Its gradient is {Say(g.Value)}, and it goes through D and through `{Point(0, c)}`.", () => follow = true)
            });
            Questions.Add(none = new Question
            {
                Number = "1.5", Concept = "f(x) + k with no real roots", Marks = 2, Level = 3, Uses = new[] { "k" }, Ask = "The engineers want to hang the cable higher or lower. Then it is the graph of `h(x) = f(x) + k`. Determine the values of `k` for which `h(x) = 0` has no real roots.", Reply = Hinted(Reply.Interval($"k > {-q}"), "such as k < 7"),
                Slips = { new Slip { Code = "wrong-direction", Typed = () => $"k < {-q}", Help = "Then the lowest point is below the deck, and the cable cuts the deck twice." }, new Slip { Code = "sign-of-k", Typed = () => $"k > {q}", Help = "`f` itself, with `k = 0`, does not touch the deck. How far may it go down?" }, new Slip { Code = "sign-and-direction", Typed = () => $"k < {q}", Help = "The number tells you how far the cable can move. But a move down needs a negative `k`." }, new Slip { Code = "equal-roots", Typed = () => $"k >= {-q}", Help = $"At `k = {-q}` the cable just touches the deck. Does the equation have a real root then?" } },
                Working = () => new[] { $"The lowest point of `h` is `({p} ; {q} + k)`. No real roots: the whole graph is above the `x`-axis.", $"`{q} + k > 0`, so `k > {-q}`" },
                Show = Look(1, "Move the whole cable up and down. A real root of `h(x) = 0` is a place where the cable meets the deck. Which point of the cable reaches the deck first?", () => k.Value = 0), Prove = Look(1, $"Here `k = {-q}`. The cable just touches the deck at one place, so there are equal roots. If `k` is a little larger, the cable and the deck have no place in common.", () => { k.Value = -q; Axis(); })
            });
            Questions.Add(product = new Question
            {
                Number = "1.6", Concept = "Where x times the gradient is negative", Marks = 2, Level = 3, Uses = new[] { "x" }, Ask = "For which values of `x` is `x * f'(x) < 0`?", Reply = Hinted(Reply.Interval(set), "such as −9 < x < −7"), Follow = () => After(falls, OwnProduct),
                Slips = { new Slip { Code = "only-the-gradient", Typed = () => $"x < {p}", Help = "There `f'(x)` is negative. But you also multiply by `x`. Which sign must `x` have?" }, new Slip { Code = "same-signs", Typed = () => $"x < {Math.Min(0, p)} or x > {Math.Max(0, p)}", Help = "There `x` and the gradient have the same sign, so their product is positive." }, new Slip { Code = "with-the-ends", Typed = () => set.Replace("<", "<="), Help = "At the ends the product is 0. Is 0 smaller than 0?" } },
                Working = () => new[] { $"`f'(x) < 0` for `x < {p}`, and `f'(x) > 0` for `x > {p}`", p > 0 ? $"The product is negative when `x > 0` and `f'(x) < 0`: `{set}`" : $"The product is negative when `x < 0` and `f'(x) > 0`: `{set}`" },
                Show = At(p + half * 0.7, "Two numbers are multiplied: `x`, and the gradient of the cable at this `x`. Move Nomvula along the cable, and say the two signs at each place. Where is only one of them negative?", Axis), Prove = At(p / 2.0, p > 0 ? $"Over the green part `x` is positive, but the cable goes down. So the product is negative between 0 and {p}." : $"Over the green part `x` is negative, but the cable goes up. So the product is negative between {p} and 0.", () => { Axis(); Bar(0, Math.Min(0, p), Math.Max(0, p)); })
            });
            Fraction less = C0 - n; string bm = $"({Sum((B, ""), (-1, "m"))})";
            Questions.Add(touches = new Question
            {
                Number = "1.7", Concept = "The gradients of the two tangents from a point", Marks = 5, Level = 4, Uses = new[] { "m" }, Ask = $"The beam `y = mx + {n}` starts at L and just touches the cable, so it is a tangent to `f`. There are two such beams. Calculate the two values of `m`.", Reply = Hinted(Reply.Values($"m = {M1} or m = {M2}"), "m = … or m = …"),
                Slips =
                {
                    new Slip { Code = "forgot-the-x-term", Typed = () => $"m = {-2 * a * t} or m = {2 * a * t}", Help = $"The equation is `{TextF} = mx + {n}`. Take `mx` to the left side. What is the coefficient of `x` now?" }, new Slip { Code = "sign-of-b", Typed = () => $"m = {-M2} or m = {-M1}", Help = "Check the sign of `m` in the discriminant, or in the last step." },
                    new Slip { Code = "gave-x-values", Typed = () => $"m = {-t} or m = {t}", Help = "Those are the places where the two beams touch the cable. Now calculate the gradients there." }
                },
                Working = () => new[]
                {
                    $"`{TextF} = mx + {n}`", $"`{(a == 1 ? "" : $"{a} ")}x^2 + {bm}x + {less} = 0`", $"A tangent has equal roots: `Delta = {bm}^2 - 4({a})({less}) = 0`", $"`{bm}^2 = {4 * a * less}`, so `{Sum((B, ""), (-1, "m"))} = +-{2 * a * t}`", $"`m = {M1}` or `m = {M2}`",
                    $"Or: at the point where it touches, `m = f'(x) = {Poly("x", 2 * a, B)}`. Then `{TextF} = ({Poly("x", 2 * a, B)})x + {n}` gives `x = +-{t}`."
                },
                Show = Look(2, "Turn the beam slowly, first to the right and then to the left. Count the places that it has in common with the cable. What do you know about the roots of an equation when a line only touches a parabola?", () => m.Value = Math.Max(m.Min, 0)),
                Prove = Look(2, $"Both beams start at L and touch the cable once, at `x = {-t}` and at `x = {t}`. Their gradients are {Say(Slope(-t).Value)} and {Say(Slope(t).Value)}.", () => { m.Value = Slope(t).Value; second.To(Ray(Slope(-t).Value, 0, n, -1)); second.Visible = true; touch.To(t, F(t)); other.To(-t, F(-t)); touch.Visible = other.Visible = true; })
            });
        }
        /// <summary>The answer to 1.6 if the graph turned where the learner says in 1.2.</summary>
        static Reply OwnProduct(string typed)
        {
            var piece = NumberLine.Read(typed).Pieces; if (piece.Count != 1) return null; double turn = piece[0].High, low = piece[0].Low; if (double.IsInfinity(turn) || !double.IsInfinity(low) || Math.Abs(turn) < 1e-9 || Math.Abs(turn) > 1e6) return null;
            return Reply.Interval(turn > 0 ? $"0 < x < {Num(turn, 6)}" : $"{Num(turn, 6)} < x < 0");
        }
    }
}
