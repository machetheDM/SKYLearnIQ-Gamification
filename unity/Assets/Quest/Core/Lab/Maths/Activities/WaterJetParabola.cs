using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A jet of water in a park is the graph of y = a(x − p)² + q. The learner drags it through points. 1 unit is 1 m, the
    /// ground is the x-axis, and the lamp-lit path runs along it. This is the pattern for a concept activity in Mathematics.
    /// </summary>
    public class WaterJetParabola : MathsActivity
    {
        // On the dark strip of the formula, and in the scene. a is red, p is blue and q is green everywhere.
        const string InkA = "F87171", InkP = "7DB4FF", InkQ = "4ADE9C", A = "DC2626", P = "1D4ED8", Q = "047857", Amber = "F59E0B", Green = "10B981";
        /// <summary>A jet with whole x-intercepts: a, half its width, and its height.</summary>
        static readonly (double a, int half, double top)[] Jets = { (-0.25, 4, 4), (-1, 2, 4), (-0.2, 5, 5), (-0.75, 2, 3), (-1.5, 2, 6), (-0.5, 4, 8) };

        class Round { public double A, P, Q; public (double x, double y)[] Points; public string Task; }
        Round[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider a, p, q; Plane plane; Curve jet, ghost; Prop fountain; Handle top, lands; Emitter splash; readonly Prop[] hoops = new Prop[3]; readonly Spot[] marks = new Spot[3];
        double time; bool open = true, shown = true;                        // the tap is open; the task's points are shown

        public override string Id => "water-jet-parabola";
        public override string Title => "Aim the water jet";
        public override string Topic => MathsTopic.Functions;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Drag a jet of water through hoops, and find out what `a`, `p` and `q` do in `y = a(x - p)^2 + q`.";
        public override string[] Method => new[]
        {
            "Drag the red grip to move the highest point. Drag the blue grip to where the water must land. The sliders do the same.",
            "Read the formula under the scene. Which number changed?",
            "Make the jet pass through all three points. Work out `a` on paper when you can. It is faster than guessing.",
            "Record each jet, and answer the questions after three rounds."
        };
        public override string Model => "Real water also slows down in the air, so its path is a little shorter on the way down. The fountain moves by itself to the place where the jet starts.";
        public override string[] DataSheet => new[] { "`y = a(x - p)^2 + q` has its turning point at `(p ; q)`.", "`y = a(x - x_1)(x - x_2)` has `x`-intercepts `x_1` and `x_2`." };

        /// <summary>a(x − p)² + q as a person writes it, with a colour for each number when asked.</summary>
        static string Vertex(double a, double p, double q, bool ink = false)
        {
            string Ink(string c, double v) => ink ? $"col({c} ; {Num(Math.Abs(v))})" : Num(Math.Abs(v));       // the sign stays between the numbers
            string k = Math.Abs(a) == 1 ? "" : Ink(InkA, a), inside = p == 0 ? "x^2" : $"(x {(p > 0 ? "-" : "+")} {Ink(InkP, p)})^2";
            return (a < 0 ? "-" : "") + k + inside + (q == 0 ? "" : $" {(q > 0 ? "+" : "-")} {Ink(InkQ, q)}");
        }

        protected override void Build()
        {
            Scene.Room = "FunctionsPark"; fountain = Scene.Add("FunctionsFountain");
            plane = new Plane(Scene, -7, 7, 0, 8.5) { StepX = 1, StepY = 1, BoardAlpha = 0.5, NameX = "`x` (m)", NameY = "`y` (m)" };
            ghost = plane.Curve("64748B", x => 0); ghost.Dashed = true; ghost.Visible = false;
            jet = plane.Curve("1786C8", F); jet.Pixels = 7;
            for (int i = 0; i < 3; i++) { hoops[i] = Scene.Add("FunctionsHoop"); hoops[i].Scale = 1.1; marks[i] = plane.Spot("0F172A", 0, 0, "A", i == 1 ? 90 : i == 0 ? 160 : 20); marks[i].Pixels = 4.5; }
            splash = Scene.Emit(new Emitter { Rate = 34, Life = 0.55, Speed = new V3(0, 2.0, 0), Wander = 1.1, Gravity = 9.8, Size = 0.05, Colour = "BFE3F7", Floor = 0, Alpha = 0.9 });

            a = Slider("a", "`a` opens or closes the jet", -2, -0.1, 0.05, -1);
            p = Slider("p", "`p` moves it left or right", -6, 6, 0.5, 0);
            q = Slider("q", "`q` moves it up or down", 0.5, 8, 0.5, 2);
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Set(-1, 0, 2); Task(); }, true).Visible = () => shown && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", () => Task(), true).Visible = () => !shown || !open || ghost.Visible;
            top = plane.Grip("top", "highest point of the jet", 0, 2, (x, y) => { p.Set(Math.Max(-6, Math.Min(6, x))); q.Set(y); }, 0.5, A);
            lands = plane.Grip("lands", "place where the water lands", 1, 0, (x, y) => { double w = Math.Max(0.5, x - p.Value); a.Set(-q.Value / (w * w)); }, 0, P);

            Formula = () => open ? $"`y = {Vertex(a.Value, p.Value, q.Value, true)}`" : "`y = ?`";
            Read("Turning point", () => open ? $"`{Point(p.Value, q.Value)}`" : "?");
            Read("Water starts and lands at", () => open ? $"`x = {Num(p.Value - Half, 2)}` and `x = {Num(p.Value + Half, 2)}`" : "?");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`a`"), new Column("`p`", "", 1), new Column("`q`", "", 1), new Column("`x`-intercepts") };
            MakeRounds(); Task(); Ask();
        }

        double Half => Math.Sqrt(-q.Value / a.Value);
        double F(double x) { double y = a.Value * (x - p.Value) * (x - p.Value) + q.Value; return y < -1e-9 ? double.NaN : y; }
        void Set(double toA, double toP, double toQ) { a.Set(toA); p.Set(toP); q.Set(toQ); }

        void MakeRounds()
        {
            var some = Jets.OrderBy(_ => Random.Next()).ToArray(); int Side() => Random.Next(2) == 0 ? -1 : 1;
            Round Make((double a, int half, double top) j, int move) => new Round { A = j.a, P = move * (j.half > 4 ? 1 : 1 + Random.Next(2)), Q = j.top };
            double Y(Round r, double x) => r.A * (x - r.P) * (x - r.P) + r.Q;
            Round one = Make(some[0], Side()), two = Make(some[1], Side()), three = Make(some[2], Side());
            int near = Math.Max(1, some[0].half / 2), far = Math.Max(1, some[2].half - 1);
            one.Points = new[] { (one.P - some[0].half, 0), (one.P, one.Q), (one.P + near, Y(one, one.P + near)) };
            one.Task = "Round 1. The highest point is given. Put the red grip there first, and then find `a`.";
            two.Points = new[] { (two.P - some[1].half, 0.0), (two.P + 1, Y(two, two.P + 1)), (two.P + some[1].half, 0.0) };
            two.Task = "Round 2. The water starts at A and lands at C. Where must the highest point be between them?";
            double other = far == 1 ? three.P + some[2].half : three.P + 1;             // B must not be the same point as C
            three.Points = new[] { (three.P - far, Y(three, three.P - far)), (other, Y(three, other)), (three.P + far, Y(three, three.P + far)) };
            three.Task = $"Round 3. A and C are equally high, and the jet is {Num(three.Q)} m high at its highest point.";
            rounds = new[] { one, two, three };
        }

        void Points((double x, double y)[] points, Func<double, double> slope)
        {
            for (int i = 0; i < 3; i++)
            {
                bool any = i < points.Length; marks[i].Visible = any; marks[i].Name.Visible = any; hoops[i].Visible = any && points[i].y > 0.3; if (!any) continue;
                var (x, y) = points[i]; marks[i].To(x, y); marks[i].Name.Text = $"{"ABC"[i]}`{Point(x, y)}`";
                hoops[i].At = new V3(x, y, 0.02); hoops[i]["Ring"].Turn = new V3(0, 38, Math.Atan(slope(x)) * 180 / Math.PI);
                hoops[i]["Pole"].Scale = new V3(1, y / hoops[i].Scale, 1); hoops[i]["Foot"].Move = new V3(0, -y / hoops[i].Scale, 0);
            }
        }

        void Task()
        {
            var r = rounds[round]; open = shown = true; ghost.Visible = false;
            Points(r.Points, x => 2 * r.A * (x - r.P)); Message = kept.Contains(round) && round == 2 ? "All three rounds are done. Answer the questions, or play with the jet." : r.Task;
        }

        bool Hit(int i) => open && Math.Abs(a.Value * Math.Pow(marks[i].X - p.Value, 2) + q.Value - marks[i].Y) < 0.06;
        bool Solved => shown && Enumerable.Range(0, 3).All(Hit);

        bool was;
        protected override void Tick(double dt)
        {
            time += dt; plane.Fill(70, 66);
            jet.Visible = fountain.Visible = open; double w = Half, start = p.Value - w, end = p.Value + w;
            fountain.At = new V3(start, 0, 0.02); fountain["Nozzle"].Turn = new V3(0, 0, Math.Atan(-2 * a.Value * w) * 180 / Math.PI - 90);
            plane.Put(top, p.Value, q.Value); plane.Put(lands, end, 0); top.Visible = lands.Visible = open; if (end > 7) lands.Visible = false;
            for (int i = 0; i < 3; i++) { string c = Hit(i) ? Green : Amber; hoops[i]["Ring"].Colour = c; marks[i].Colour = Hit(i) ? Green : "0F172A"; }
            // Drops move along the jet as real drops do: the same distance sideways in every second.
            Scene.Dots.Clear(); splash.At = new V3(Math.Min(7, end), 0.02, 0); splash.Rate = open && end < 7.2 ? 34 : 0;
            double across = Math.Sqrt(4.9 / -a.Value), flight = 2 * w / across; int n = Math.Min(46, (int)(flight / 0.035));
            if (open) for (int i = 0; i < n; i++) { double t = (time * 0.8 + i * flight / n) % flight, x = start + across * t, y = a.Value * (x - p.Value) * (x - p.Value) + q.Value; if (Math.Abs(x) < 7.1) Scene.Dots.Add(new Dot { At = new V3(x, Math.Max(0, y) + 0.05 * Math.Sin(i * 2.4), -0.1 + 0.05 * Math.Cos(i * 1.7)), Size = 0.05, Alpha = 0.9, Colour = i % 3 == 0 ? "FFFFFF" : "9CD3F0" }); }
            bool now = Solved; if (now && !was && !kept.Contains(round)) Message = "The jet passes through all three points. Record it."; was = now;
        }

        protected override Cell[] Measure()
        {
            if (!shown) { Message = "Go back to the round first."; return null; }
            if (!Solved) { Message = "The jet must pass through all three points before you record it. An amber hoop is still missed."; return null; }
            if (!kept.Add(round)) { Message = "This round is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions.";
            return new Cell[] { round + 1, a.Value, p.Value, q.Value, $"{Num(p.Value - Half, 2)} ; {Num(p.Value + Half, 2)}".Replace("-", "−") };
        }

        // ---- the questions. Show and Prove set the scene to another jet, and the button Back to the round returns.
        Action Look(string say, Action set) => () => { shown = open = true; ghost.Visible = false; Points(new (double, double)[0], _ => 0); shown = false; set(); Message = say; };

        void Ask()
        {
            int from = 1 + Random.Next(2), by = 2 + Random.Next(3); double tp = 2 + Random.Next(4), tq = 3 + Random.Next(4), ta = new[] { -0.5, -1.5, -2 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "What p does", Marks = 1, Level = 1, Uses = new[] { "p" }, Ask = $"In `y = -(x - p)^2 + 4`, `p` changes from {from} to {from + by}. What happens to the jet?",
                Options = new[] { $"It moves {by} units to the right and keeps its shape", $"It moves {by} units to the left and keeps its shape", $"It moves {by} units up and keeps its shape", $"It becomes {by} units wider" },
                Why = "The turning point is `(p ; 4)`, so a larger `p` moves the whole graph to the right.",
                Slips = { new Slip { Option = 1, Code = "p-direction", Help = "Look at the turning point `(p ; 4)`. Is the new `p` larger or smaller?" }, new Slip { Option = 2, Code = "p-for-q", Help = "Which number tells you how high the turning point is?" } },
                Show = Look($"This jet has p = {from}. Move the slider p and watch.", () => Set(-1, from, 4)), Prove = Look($"Now p = {from + by}. The jet has the same shape.", () => Set(-1, from + by, 4))
            });
            Questions.Add(new Question
            {
                Concept = "Turning point from the equation", Marks = 2, Level = 1, Ask = $"Write down the coordinates of the turning point of `y = {Vertex(ta, -tp, tq)}`.",
                Reply = Reply.Point(Point(-tp, tq)), Slips = { new Slip { Code = "sign-of-p", Typed = () => Point(tp, tq), Help = "Compare with `(x - p)`. Which `p` makes a plus sign in the bracket?" }, new Slip { Code = "sign-of-q", Typed = () => Point(-tp, -tq), Help = "`q` keeps the sign that you see." } },
                Working = () => new[] { $"`(x + {Num(tp)}) = (x - (-{Num(tp)}))`, so `p = -{Num(tp)}`", $"`q = {Num(tq)}`", $"Turning point: `{Point(-tp, tq)}`" },
                Show = () => { Look("The formula is hidden. For which x is the bracket 0?", () => { }) (); open = false; }, Prove = Look("The red grip stands on the turning point.", () => Set(ta, -tp, tq))
            });
            Questions.Add(new Question
            {
                Concept = "What a does", Marks = 2, Level = 1, Uses = new[] { "a" }, Ask = "`a` changes from `-0,25` to `-1`, while `p` and `q` stay the same. What happens to the jet?",
                Options = new[] { "It becomes narrower, and its highest point stays where it is", "It becomes wider, and its highest point stays where it is", "It becomes narrower, and its highest point moves down", "It turns upside down" },
                Why = "The turning point `(p ; q)` has no `a` in it. A larger number in front makes `y` fall faster on both sides.",
                Slips = { new Slip { Option = 1, Code = "a-width", Help = "How far does `y` fall when you go 1 unit away from the middle?" }, new Slip { Option = 3, Code = "a-sign", Help = "The sign of `a` did not change." } },
                Show = Look("Here a = −0,25. Move the slider a and watch the two sides.", () => Set(-0.25, 0, 4)), Prove = Look("Now a = −1. The highest point did not move.", () => Set(-1, 0, 4))
            });

            var j = Jets[Random.Next(Jets.Length)]; while (rounds.Any(r => r.A == j.a)) j = Jets[Random.Next(Jets.Length)];
            double jp = (Random.Next(2) == 0 ? -1 : 1) * (j.half > 4 ? 1 : 1 + Random.Next(2)), r1 = jp - j.half, r2 = jp + j.half, kx = jp + (jp > 0 ? -1 : 1) * Math.Max(1, j.half / 2), ky = j.a * Math.Pow(kx - jp, 2) + j.top; var three = new[] { (r1, 0.0), (kx, ky), (r2, 0.0) };
            string Bracket(double r) => r == 0 ? "x" : $"(x {(r > 0 ? "-" : "+")} {Num(Math.Abs(r))})";
            Questions.Add(new Question
            {
                Concept = "Equation from three points", Marks = 4, Level = 2, Ask = $"A jet starts at `{Point(r1, 0)}`, passes through `{Point(kx, ky)}` and lands at `{Point(r2, 0)}`. Determine its equation.",
                Reply = Reply.Equation($"y = {Num(j.a)}{(r1 == 0 ? "x" : Bracket(r1))}{Bracket(r2)}"),
                Slips = { new Slip { Code = "forgot-a", Typed = () => $"y = {Bracket(r1)}{Bracket(r2)}", Help = "Your intercepts are right. Now use the third point to find `a`." }, new Slip { Code = "sign-of-a", Typed = () => $"y = {Num(-j.a)}{Bracket(r1)}{Bracket(r2)}", Help = "This graph has a highest point. What does that say about the sign of `a`?" }, new Slip { Code = "sign-of-roots", Typed = () => $"y = {Num(j.a)}{Bracket(-r1)}{Bracket(-r2)}", Help = "Each bracket must be 0 at its own `x`-intercept." } },
                Working = () => new[] { $"`y = a{Bracket(r1)}{Bracket(r2)}`", $"Substitute `{Point(kx, ky)}`: `{Num(ky)} = a({Num(kx - r1)})({Num(kx - r2)})`", $"`a = {Num(j.a)}`", $"`y = {Num(j.a)}{Bracket(r1)}{Bracket(r2)}`, or `y = {Vertex(j.a, jp, j.top)}`" },
                Show = () => { Look("These are the three points. Which form of the equation uses the two points on the ground?", () => { })(); open = false; Points(three, x => 2 * j.a * (x - jp)); },
                Prove = () => { Look("The jet with your equation passes through all three points.", () => Set(j.a, jp, j.top))(); Points(three, x => 2 * j.a * (x - jp)); }
            });

            var (ga, gHalf, gTop) = Jets[Random.Next(Jets.Length)]; double gp = 1 + Random.Next(2); int m = gHalf > 2 ? 2 : 1; double level = ga * m * m + gTop; if (gHalf > 4) gp = 1;
            Questions.Add(new Question
            {
                Concept = "Range", Marks = 1, Level = 1, Ask = $"Write down the range of `f(x) = {Vertex(ga, gp, gTop)}`, for all real values of `x`.",
                Reply = Reply.Interval($"y <= {Num(gTop)}"), Slips = { new Slip { Code = "range-direction", Typed = () => $"y >= {Num(gTop)}", Help = "Is the turning point the highest or the lowest point?" }, new Slip { Code = "range-for-domain", Typed = () => $"y <= {Num(gp)}", Help = "The range is about the `y`-values. Use `q`." } },
                Working = () => new[] { $"`a < 0`, so `{Point(gp, gTop)}` is the highest point.", $"`y <= {Num(gTop)}`" },
                Show = Look("Look at the highest point of this jet. How high does the graph reach?", () => Set(ga, gp, gTop))
            });
            Questions.Add(new Question
            {
                Concept = "Where the graph is higher", Marks = 3, Level = 3, Ask = $"The water is `f(x) = {Vertex(ga, gp, gTop)}` metres high at `x`. For which values of `x` is the water higher than {Num(level)} m?",
                Reply = Reply.Interval($"{Num(gp - m)} < x < {Num(gp + m)}"),
                Slips = { new Slip { Code = "outside", Typed = () => $"x < {Num(gp - m)} or x > {Num(gp + m)}", Help = "Your two numbers are right. Is the water higher between them, or outside them?" } },
                Working = () => new[] { $"`{Vertex(ga, gp, gTop)} = {Num(level)}`", $"`(x - {Num(gp)})^2 = {m * m}`", $"`x = {Num(gp - m)}` or `x = {Num(gp + m)}`", $"The graph is above {Num(level)} between them: `{Num(gp - m)} < x < {Num(gp + m)}`" },
                Show = () => { Look("The dashed line shows the height. Where is the water above it?", () => Set(ga, gp, gTop))(); ghost.F = _ => level; ghost.Visible = true; },
                Prove = () => { Look("Read the two crossing points on the x-axis.", () => Set(ga, gp, gTop))(); ghost.F = _ => level; ghost.Visible = true; Points(new[] { (gp - m, level), (gp + m, level) }, x => 2 * ga * (x - gp)); }
            });

            double ra = new[] { -0.5, -1, -0.25 }[Random.Next(3)], rp = 2 + 0.5 * Random.Next(4), rq = 3 + Random.Next(3); Func<double, double> given = x => ra * (x - rp) * (x - rp) + rq;
            Questions.Add(new Question
            {
                Concept = "Reflection in the y-axis", Marks = 2, Level = 3, Uses = new[] { "a", "p", "q" }, Ask = $"Make the jet in the scene the reflection of `y = {Vertex(ra, rp, rq)}` in the `y`-axis. Press Show me first. The dashed graph is the given one. Then drag the jet or use the sliders, and check your drawing.",
                Check = () => a.Value == ra && p.Value == -rp && q.Value == rq ? Verdict.Right() : a.Value == ra && p.Value == rp && q.Value == rq ? Verdict.Wrong("not-reflected", "Your jet lies on the given graph. The `y`-axis must be the mirror.") : p.Value == -rp && q.Value == rq ? Verdict.Wrong("shape-changed", "The turning point is right. A reflection keeps the shape, so check `a`.", 0.5) : Verdict.Wrong("reflection-place", "Which point is as far to the left of the `y`-axis as the given turning point is to the right?"),
                Solve = () => Set(ra, -rp, rq), Why = $"The reflection is `y = {Vertex(ra, -rp, rq)}`. Only the sign of `p` changes.",
                Show = () => { Look("The dashed graph is given. Make its mirror image with the jet.", () => Set(-1, 0, 2))(); ghost.F = given; ghost.Visible = true; },
                Prove = () => { Look("Both graphs are equally far from the y-axis.", () => Set(ra, -rp, rq))(); ghost.F = given; ghost.Visible = true; }
            });
        }
    }
}
