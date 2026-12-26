using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A straight road that crosses a curved path, a ring road or a river. A taxi drives on the road, and the numbers of its place are put into the equation
    /// of the curve: that is substitution. The map lies on the ground, and 1 unit is 1 km.
    /// </summary>
    public class PathsThatMeet : MathsActivity
    {
        /// <summary>The road y = Mx + C and a curve. What 0: y = x² + Bx + K. What 1: x² + y² = K. What 2: xy = K. X1 and X2 are where they meet.</summary>
        class Trip
        {
            public int What, M, C, B, K; public Fraction X1, X2; public Fraction Y(Fraction x) => M * x + C;
            public string Road => $"y = {Sum((M, "x"), (C, ""))}"; public string Curve => What == 0 ? $"y = {Poly("x", 1, B, K)}" : What == 1 ? $"x^2 + y^2 = {K}" : $"xy = {K}";
            public string Put { get { string r = Sum((M, "x"), (C, "")); return What == 0 ? $"{Poly("x", 1, B, K)} = {r}" : What == 1 ? $"x^2 + ({r})^2 = {K}" : $"x({r}) = {K}"; } }
            /// <summary>The curve's equation at a place on the road: what comes out, and what it must be.</summary>
            public (double got, double must) Test(double x) { double y = M * x + C; return What == 0 ? (x * x + B * x + K, y) : What == 1 ? (x * x + y * y, K) : (x * y, K); }
            /// <summary>Everything on one side: a, b and c of the quadratic equation.</summary>
            public (int a, int b, int c) Standard => What == 0 ? (1, B - M, K - C) : What == 1 ? (1 + M * M, 2 * M * C, C * C - K) : (M, C, -K);
        }
        static readonly string[] Names = { "cycle path", "ring road", "river" }; const string Line = "B45309", Bend = "1D4ED8";
        Trip[] trips; Trip now; int round; bool guest, secret, shift; readonly HashSet<int> kept = new HashSet<int>(); readonly List<double> found = new List<double>();
        LabSlider x, k; Plane plane; Outline road, ring, gap; Curve curve; Prop taxi; readonly Prop[] flags = new Prop[2]; readonly Spot[] meets = new Spot[2]; Name roadName, curveName; Handle wheel;

        public override string Id => "paths-that-meet";
        public override string Title => "Where the roads meet";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Drive along a straight road to the places where it meets a curve, and see what substitution does in simultaneous equations.";
        public override string[] Method => new[]
        {
            "Every place on the brown road makes the road's equation true. Every place on the blue curve makes the curve's equation true.",
            "Work on paper: put the `y` of the road into the equation of the curve, and solve for `x`.",
            "Drag the taxi to that `x`. The test in the reading shows if the taxi is also on the curve.",
            "Put a flag at both meeting points, and record. Answer the questions after three maps."
        };
        public override string Model => "Real roads are wide, and they are not exactly straight or exactly curved like a graph. The taxi and the flags are drawn much too large.";
        public override string[] DataSheet => new[] { "Substitution: make `x` or `y` the subject in the linear equation, and put it into the other one.", "`(a + b)^2 = a^2 + 2ab + b^2`" };

        protected override void Build()
        {
            trips = new[] { Bent(null), Ring(null), River(null) }; now = trips[0]; Scene.Room = "AlgebraMap";
            plane = new Plane(Scene, -8, 8, -6.5, 8, ground: true) { StepX = 1, StepY = 1 };
            curve = plane.Curve(Bend, v => now.What == 0 ? v * v + now.B * v + now.K : now.What == 2 && Math.Abs(v) > 1e-9 ? now.K / v : double.NaN); ring = plane.Circle(Bend, 0, 0, 5); road = plane.Line(Line); curve.Pixels = ring.Pixels = 7; road.Pixels = 7; gap = plane.Line("DC2626"); gap.Dashed = true;
            for (int i = 0; i < 2; i++) { flags[i] = Scene.Add("AlgebraFlag"); meets[i] = plane.Spot("DC2626", 0, 0, " ", i == 0 ? 200 : 340); meets[i].Pixels = 6; } taxi = Scene.Add("AlgebraTaxi"); roadName = plane.Name("", 0, 0, 0, Line); curveName = plane.Name("", 0, 0, 0, Bend);
            x = Slider("x", "The taxi's `x`", -8, 8, 0.5, 0, "", Moved); x.Visible = () => !shift; k = Slider("k", "`k`: move the road", -9, 9, 0.25, 0, "", () => { }); k.Visible = () => shift;
            Button("flag", "Put a flag here", Flag, true).Visible = () => !guest && found.Count < 2; Button("next", "Next map", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the map", () => Go(), true).Visible = () => guest;
            wheel = plane.Grip("wheel", "the taxi", 0, 0, (a, b) => { double m = now.M; x.Set((a + m * (b - now.C)) / (1 + m * m)); }, 0, "F59E0B");
            Formula = () => shift ? $"`{Poly("x", 1, now.B, now.K)} = {(now.M == 1 ? "" : Num(now.M))}x + k`" : secret ? "Put `y` of the road into the curve" : $"`{now.Put}`";
            Read("Road", () => shift ? $"`y = {(now.M == 1 ? "" : Num(now.M))}x + k`" : $"`{now.Road}`"); Read("Curve", () => $"`{now.Curve}`"); Read("Test at the taxi", Test);
            Table.Columns = new[] { new Column("Road and curve"), new Column("After substitution"), new Column("They meet at") }; Go(); Ask();
        }

        // ---- maps with whole or half answers, inside the window
        bool Fits(Trip t) { foreach (var v in new[] { t.X1, t.X2 }) { double y = t.Y(v).Value; if (Math.Abs(v.Value) > 6.5 || y < -5.5 || y > 6.5) return false; } return Math.Abs(t.X1.Value - t.X2.Value) >= 1.4; }
        Trip Bent(Trip[] not)
        {
            while (true)
            {
                int a = Random.Next(-4, 3), b = a + 2 + Random.Next(4), m = new[] { -2, -1, 1, 2 }[Random.Next(4)], c = Random.Next(-4, 6); var t = new Trip { M = m, C = c, B = m - a - b, K = c + a * b, X1 = a, X2 = b };
                if (Fits(t) && c != 0 && t.B != 0 && t.K != 0 && a != 0 && b != 0 && a + b != 0 && t.K - t.B * t.B / 4.0 > -6 && (not == null || not.All(o => o.B != t.B || o.K != t.K))) return t;
            }
        }
        Trip Ring(Trip not)
        {
            var some = new[] { (-1, 7, 3, 4), (-1, 1, -3, 4), (1, 1, -4, 3), (-2, 5, 0, 4), (2, -5, 0, 4), (-2, 10, 3, 5), (1, -1, -3, 4), (-1, -1, -4, 3), (2, 5, -4, 0) }.Where(v => not == null || v.Item1 != not.M || v.Item2 != not.C).ToArray(); var (m, c, a, b) = some[Random.Next(some.Length)]; return new Trip { What = 1, M = m, C = c, K = 25, X1 = a, X2 = b };
        }
        Trip River(Trip not)
        {
            var some = new[] { (1, 1, 6, new Fraction(-3), new Fraction(2)), (1, -1, 6, new Fraction(-2), new Fraction(3)), (2, 2, 4, new Fraction(-2), new Fraction(1)), (2, -1, 6, new Fraction(-3, 2), new Fraction(2)), (2, 1, 3, new Fraction(-3, 2), new Fraction(1)), (1, 3, 4, new Fraction(-4), new Fraction(1)), (2, 3, 5, new Fraction(-5, 2), new Fraction(1)) }.Where(v => not == null || v.Item1 != not.M || v.Item2 != not.C || v.Item3 != not.K).ToArray();
            var (m, c, kk, a, b) = some[Random.Next(some.Length)]; return new Trip { What = 2, M = m, C = c, K = kk, X1 = a, X2 = b };
        }

        void Go()
        {
            guest = secret = shift = false; now = trips[round]; found.Clear(); if (kept.Contains(round)) { found.Add(now.X1.Value); found.Add(now.X2.Value); }
            x.Value = 0; if (now.X1.Value == 0 || now.X2.Value == 0) x.Value = 1; Message = kept.Contains(round) ? round == 2 ? "All three maps are done. Go to the questions." : "This map is done. Press Next map." : $"Map {round + 1}. The straight road meets the {Names[now.What]} in two places. {(now.What == 2 ? "We must build a bridge at each of them." : now.What == 1 ? "Each of them needs a traffic light." : "Each of them needs a stop sign.")} Find both, and mark them with flags.";
        }

        double Yv => now.M * x.Value + now.C; bool OnCurve { get { var (got, must) = now.Test(x.Value); return Math.Abs(got - must) < 1e-9; } }
        string Test()
        {
            if (secret || shift) return "?"; var (got, must) = now.Test(x.Value); string sign = OnCurve ? "=" : "!="; double y = Yv;
            return now.What == 0 ? $"path `{Num(got)} {sign} {Num(must)}` road" : now.What == 1 ? $"`{Sq(x.Value)} + {Sq(y)} = {Num(got)} {(OnCurve ? "" : "!= " + Num(must))}`" : $"`({Num(x.Value)})({Num(y)}) = {Num(got)} {(OnCurve ? "" : "!= " + Num(must))}`";
        }
        static string Sq(double v) => v < 0 ? $"({Num(v)})^2" : $"{Num(v)}^2";

        void Moved()
        {
            if (guest) return; string at = $"`{Point(x.Value, Yv)}`";
            Message = !OnCurve ? $"The taxi is at {at}. That is on the road, but not on the {Names[now.What]}." : found.Contains(x.Value) ? $"There is a flag at {at} already." : $"At {at} both equations are true. Put a flag here.";
        }
        void Flag()
        {
            string at = $"`{Point(x.Value, Yv)}`"; if (!OnCurve) { var (got, must) = now.Test(x.Value); Message = now.What == 0 ? $"They don't meet here. At `x = {Num(x.Value)}` the path is at `y = {Num(got)}` and the road at `y = {Num(must)}`." : $"They don't meet here. At {at} the left side is {Num(got)}, but it must be {Num(must)}."; return; }
            if (found.Contains(x.Value)) { Message = $"There is a flag at {at} already. Find the other place."; return; }
            found.Add(x.Value); Message = found.Count < 2 ? $"A flag stands at {at}. Now find the other place." : "Both places have a flag. Record them.";
        }

        protected override void Tick(double dt)
        {
            plane.Numbers = !secret; plane.Fill(56, 58, 8); Scene.Pitch = 52; Scene.Yaw = 0; Scene.Distance *= 0.95; Scene.LowPitch = 15; double c = shift ? k.Value : now.C, m = now.M;
            var ends = new[] { (plane.X0, m * plane.X0 + c), (plane.X1, m * plane.X1 + c), ((plane.Y0 - c) / m, plane.Y0), ((plane.Y1 - c) / m, plane.Y1) }.Where(e => plane.Inside(e.Item1, e.Item2)).OrderBy(e => e.Item1).ToArray(); road.Points = ends.Length < 2 ? new (double, double)[0] : new[] { ends[0], ends[ends.Length - 1] };
            curve.Visible = now.What != 1; ring.Visible = now.What == 1; double y = m * x.Value + c, seen = Math.Max(plane.Y0, Math.Min(plane.Y1, y)); bool here = !shift && plane.Inside(x.Value, y);
            taxi.Visible = here; taxi.At = new V3(x.Value, 0.03, y); taxi.Turn = new V3(0, -Math.Atan(m) * 180 / Math.PI, 0); taxi.Scale = 0.95; wheel.Visible = !shift && !secret; double px = shift ? 0 : x.Value; if (!here && !shift) { px = (seen - c) / m; px = Math.Max(plane.X0, Math.Min(plane.X1, px)); } plane.Put(wheel, px, Math.Max(plane.Y0, Math.Min(plane.Y1, m * px + c)));
            double on = x.Value * x.Value + now.B * x.Value + now.K; gap.Visible = here && now.What == 0 && !secret && !OnCurve; gap.Points = new[] { (x.Value, y), (x.Value, Math.Max(plane.Y0, Math.Min(plane.Y1, on))) };
            var at = shift ? Crossings(c) : found.OrderBy(v => v).ToList(); for (int i = 0; i < 2; i++)
            {
                bool any = i < at.Count; double fy = any ? m * at[i] + c : 0; any = any && plane.Inside(at[i], fy); flags[i].Visible = any && !shift; meets[i].Visible = any; meets[i].Name.Visible = any && !shift; if (!any) continue; flags[i].At = new V3(at[i], 0, fy); flags[i].Scale = 1.25; meets[i].To(at[i], fy); meets[i].Name.Text = $"`{Point(at[i], fy)}`"; meets[i].Name.Side = i == 0 ? 200 : 340;
            }
            var (rx, ry) = ends.Length > 1 ? ends[ends.Length - 1] : (0, 0); roadName.Visible = ends.Length > 1; roadName.Text = "road"; roadName.To(rx - 0.06 * (rx - ends[0].Item1), ry - 0.06 * (ry - ends[0].Item2)); roadName.Side = m > 0 ? 340 : 20;
            curveName.Text = Names[now.What]; double qx = now.What == 0 ? -now.B / 2.0 : now.What == 1 ? -3.6 : now.K / -5.4, qy = now.What == 0 ? now.K - now.B * now.B / 4.0 : now.What == 1 ? 3.47 : -5.4; curveName.To(qx, Math.Max(plane.Y0, qy)); curveName.Side = now.What == 0 ? 270 : 150;
        }
        List<double> Crossings(double c) { double b = now.B - now.M, d = b * b - 4 * (now.K - c); return d < -1e-9 ? new List<double>() : d < 1e-9 ? new List<double> { -b / 2 } : new List<double> { (-b - Math.Sqrt(d)) / 2, (-b + Math.Sqrt(d)) / 2 }; }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the map first."; return null; }
            if (kept.Contains(round)) { Message = "This map is recorded already."; return null; }
            if (found.Count < 2) { Message = "Put a flag at both meeting points first."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next map." : "All three maps are done. Go to the questions."; var (a, b, c) = now.Standard;
            return new Cell[] { $"`{now.Road}` and `{now.Curve}`", $"`{Poly("x", a, b, c)} = 0`", $"`{Point(now.X1, now.Y(now.X1))}` and `{Point(now.X2, now.Y(now.X2))}`" };
        }

        // ---- the questions
        Action See(string say, Trip t, bool hide, bool move = false, double at = 0, double level = 0) => () => { guest = true; secret = hide; shift = move; now = t; found.Clear(); if (!hide && !move) { found.Add(t.X1.Value); found.Add(t.X2.Value); } x.Value = at; k.Value = level; Message = say; };

        void Ask()
        {
            var one = Bent(new[] { trips[0] }); var (a1, b1, c1) = one.Standard; Fraction far = one.X2, near = one.X1;
            Questions.Add(new Question
            {
                Concept = "Substitute", Marks = 2, Level = 2, Ask = $"A path is `{one.Curve}` and a road is `{one.Road}`. Substitute, and write the result as a quadratic equation in `x` with 0 on one side.", Reply = Reply.Equation($"{Poly("x", a1, b1, c1)} = 0"),
                Slips = { new Slip { Code = "signs-not-changed", Typed = () => $"{Poly("x", 1, one.B + one.M, one.K + one.C)} = 0", Help = "When a term goes to the other side of the equation, its sign changes." } },
                Working = () => new[] { $"`{one.Put}`", $"`{Poly("x", a1, b1, c1)} = 0`" },
                Show = See("At a meeting point, the path and the road have the same `y`. So the two right sides are equal there.", one, true, false, 0)
            });
            Questions.Add(new Question
            {
                Concept = "Values of x", Marks = 2, Level = 2, Ask = "Calculate the `x`-values of the two meeting points in question 1.", Reply = Reply.Values(Roots(near, far)),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(-near, -far), Help = "Which `x` makes each bracket 0?" } },
                Working = () => new[] { $"`{Factor("x", near)}{Factor("x", far)} = 0`", $"`{Roots(near, far)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Both coordinates", Marks = 2, Level = 2, Ask = "Write down the coordinates of the meeting point in question 1 that has the larger `x`-value.", Reply = Reply.Point(far, one.Y(far)),
                Slips = { new Slip { Code = "other-point", Typed = () => Point(near, one.Y(near)), Help = "That is a meeting point, but it is the one with the smaller `x`-value." } },
                Working = () => new[] { $"`y = {(one.M == 1 ? "" : one.M == -1 ? "-" : Num(one.M))}({far}) {(one.C < 0 ? "-" : "+")} {Math.Abs(one.C)} = {one.Y(far)}`", $"`{Point(far, one.Y(far))}`" },
                Prove = See("The two meeting points of question 1 are marked.", one, false, false, far.Value)
            });
            var three = River(trips[2]); var (a3, b3, c3) = three.Standard; Fraction minus = three.X1;
            Questions.Add(new Question
            {
                Concept = "A river xy = k", Marks = 4, Level = 3, Ask = $"Solve `{Sum((three.M, "x"), (-1, "y"))} = {-three.C}` and `xy = {three.K}` simultaneously. Give the point with the negative `x`-value.", Reply = Reply.Point(minus, three.Y(minus)),
                Slips = { new Slip { Code = "other-point", Typed = () => Point(three.X2, three.Y(three.X2)), Help = "That point is right for both equations, but its `x`-value is positive." } },
                Working = () => new[] { $"`{three.Road}`", $"`{three.Put}`", $"`{Poly("x", a3, b3, c3)} = 0`", $"`{(a3 == 2 && minus.IsWhole ? "2" : "")}{Factor("x", minus)}{Factor("x", three.X2)} = 0`, so `{Roots(minus, three.X2)}`", $"`{Point(minus, three.Y(minus))}`" },
                Show = See("This is the river with its two arms. The road crosses each arm once.", three, true, false, 0), Prove = See("Both flags stand on the road and on the river.", three, false, false, minus.Value)
            });
            var two = Ring(trips[1]); int n = Math.Abs(two.C); string r = Sum((two.M, "x"), (two.C, "")), mm = two.M * two.M == 1 ? "" : $"{two.M * two.M}";
            Questions.Add(new Question
            {
                Concept = "Find the mistake", Marks = 2, Level = 2, IsSolution = true, Right = 2, Ask = $"Bongani puts `{two.Road}` into `x^2 + y^2 = 25`. Which line has the first mistake?", Options = new[] { $"`x^2 + y^2 = 25`", $"`x^2 + ({r})^2 = 25`", $"`x^2 + {mm}x^2 + {two.C * two.C} = 25`", $"`{1 + two.M * two.M}x^2 = {25 - two.C * two.C}`" },
                Why = $"`({r})^2 = {Poly("x", two.M * two.M, 2 * two.M * two.C, two.C * two.C)}`. The middle term is missing.",
                Slips = { new Slip { Option = 3, Code = "mistake-later", Help = "This line follows from the one above it. Look earlier." }, new Slip { Option = 1, Code = "substitution-is-right", Help = "Putting the whole right side in a bracket is correct." } }
            });
            Trip touch; do touch = Bent(new[] { trips[0], one }); while (Math.Abs(Once(touch)) > 8 || touch.M < 0); double at = Once(touch);
            Questions.Add(new Question
            {
                Concept = "A road that only touches", Marks = 3, Level = 3, Uses = new[] { "k" }, Ask = $"For which value of `k` does the road `y = {(touch.M == 1 ? "" : Num(touch.M))}x + k` meet the path `{touch.Curve}` in only one point?", Reply = Reply.Values($"k = {new Fraction((long)Math.Round(at * 4), 4)}"),
                Working = () => { var (a, b, c) = (1, touch.B - touch.M, touch.K); return new[] { $"`{Poly("x", a, b, c)} - k = 0`", "One meeting point: `Delta = 0`", $"`{Sub(b)}^2 - 4(1)({c} - k) = 0`", $"`k = {new Fraction((long)Math.Round(at * 4), 4)}`" }; },
                Show = See("Move the road with `k`. How many meeting points does each road have?", touch, true, true, 0, Math.Min(8, Math.Ceiling(at) + 3)), Prove = See("Now the road touches the path in one point.", touch, false, true, 0, at)
            });
        }
        /// <summary>The k for which the road only touches the path, from Δ = 0.</summary>
        static double Once(Trip t) => t.K - (t.B - t.M) * (t.B - t.M) / 4.0;
    }
}
