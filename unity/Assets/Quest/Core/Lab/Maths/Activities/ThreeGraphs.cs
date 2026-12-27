using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A drone brings medicine to a clinic. Its height is the graph of s, beside which it flies, and below it stands the graph of its velocity
    /// on the same time axis. The learner draws the velocity, and the drone flies as that graph says. The velocity is always k(t − p)(t − q).
    /// </summary>
    public class ThreeGraphs : MathsActivity
    {
        const double UX = 2.6, US = 0.42, UV = 0.21, Low = -2.55; const string InkV = "4ADE9C", InkS = "7DB4FF", S = "1D4ED8", V = "047857", Acc = "B45309", Mine = "EA580C";
        class Flight
        {
            public bool Plain;                          // a function f of x, and not a real flight
            public double P, Q, K, C;                    // velocity k(t − p)(t − q), and the height at t = 0
            public double Wide = 1;                      // 1 on the plane is so many units on the x-axis
            public double At(double t) => Wide * K * (t * t * t / 3 - (P + Q) * t * t / 2 + P * Q * t) + C;
            public double Speed(double t) => K * (t - P) * (t - Q); public double Push(double t) => K * (2 * t - P - Q); public double Middle => (P + Q) / 2; public double Peak => Speed(Middle);
            public double Highest => Enumerable.Range(0, 81).Max(i => At(i * 0.05)); public double Fastest => Enumerable.Range(0, 81).Max(i => Math.Abs(Speed(i * 0.05)));
        }
        Flight[] flights; Flight now; int round; bool free, named = true, upper = true, lower, playing; double time, sS = 1, sV = 1; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider clock, t1, t2, peak; LabChoice below; Plane high, speed; Curve path, trace, velocity, truth, push; Outline lineS, lineV, tangent; Spot dot, dotV; Handle g1, g2, g3; Prop drone;

        public override string Id => "three-graphs";
        public override string Title => "Fly the drone with a graph";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Draw the velocity graph that makes a drone follow a planned flight. The gradient of `s` is `v = s'(t)`, and the gradient of `v` is `a = s''(t)`.";
        public override string[] Method => new[]
        {
            "The blue graph is the planned height `s` of the drone. Move the time and look at the gradient of the tangent.",
            "Draw the velocity graph below it: drag the two green grips to the times when the velocity is 0, and the third grip to the turning point.",
            "Press Play. The drone flies as YOUR velocity graph says. Does it follow the plan?",
            "Record each flight, and look at the acceleration graph too."
        };
        public override string Model => "The drone only goes up and down, and its height follows a cubic formula. Wind and the weight of its box do not matter here.";
        public override string[] DataSheet => new[] { "Velocity: `v = s'(t)`", "Acceleration: `a = v'(t) = s''(t)`", "`f` increases where `f'(x) > 0`, and decreases where `f'(x) < 0`." };

        protected override void Build()
        {
            Scene.Room = "CalculusVillage"; Scene.LowPitch = -10;
            high = new Plane(Scene, 0, 4, 0, 10, UX, US) { StepX = 1, StepY = 2, NameX = "`t` (s)", BoardAlpha = 0.86, TextX = v => Text.Num(v * now.Wide), TextY = v => Text.Num(v * sS) }; speed = new Plane(Scene, 0, 4, -9, 9, UX, UV, new V3(0, Low, 0)) { StepX = 1, StepY = 3, NameX = "`t` (s)", BoardAlpha = 0.95, TextX = v => Text.Num(v * now.Wide), TextY = v => Text.Num(v * sV) };
            path = high.Curve(S, t => now.At(t) / sS); path.Pixels = 4; trace = high.Curve(Mine, t => Own.At(t) / sS); trace.Pixels = 5; tangent = high.Line("DC2626"); tangent.Pixels = 3; lineS = high.Line("64748B"); lineV = speed.Line("64748B"); lineS.Dashed = lineV.Dashed = true; lineS.Pixels = lineV.Pixels = 2;
            velocity = speed.Curve(V, t => Own.Speed(t) / sV); velocity.Pixels = 4; truth = speed.Curve(V, t => now.Speed(t) / sV); truth.Pixels = 4; truth.Visible = false; push = speed.Curve(Acc, t => now.Push(t) / sV); push.Pixels = 4; push.Visible = false;
            dot = high.Spot(S, 0, 0); dotV = speed.Spot(V, 0, 0); drone = Scene.Add("CalculusDrone"); drone.Scale = 1.4; drone.Tap = "play";
            flights = new[] { Make(1, 3), Make(0, 4), Random.Next(2) == 0 ? Make(0, 2) : Make(2, 4) }; now = flights[0];

            Button("play", "", Play, true).Text = () => playing ? "Stop" : "Play the flight"; clock = Slider("t", "Time `t`", 0, 4, 0.05, 0, "s", () => { if (!moving) { playing = false; time = clock.Value; } });
            Func<bool> draws = () => velocity.Visible && !playing;
            t1 = Slider("t1", "The velocity is 0 for the first time", 0, 3.5, 0.5, 0.5, "s", () => { Drawn(); if (t2.Value <= t1.Value) t2.Set(t1.Value + 0.5); }); t2 = Slider("t2", "The velocity is 0 for the second time", 0.5, 4, 0.5, 3.5, "s", () => { Drawn(); if (t1.Value >= t2.Value) t1.Set(t2.Value - 0.5); });
            peak = Slider("peak", "Velocity at the turning point", -6, 6, 1, 1, "m/s", Drawn); t1.Visible = t2.Visible = peak.Visible = draws;
            below = Choice("below", "Lower graph", new[] { "Velocity", "Acceleration" }, () => { if (!free) Message = below.Index == 1 ? "The velocity is a parabola, so its gradient is a straight line. When is the acceleration 0?" : Task; }); below.Visible = () => !free && kept.Contains(round);
            Button("next", "Next flight", () => { round++; Ready(); }).Visible = () => !free && round < 2 && kept.Contains(round); Button("back", "Back to my flight", Ready).Visible = () => free;
            g1 = speed.Grip("g1", "first time with velocity 0", 1, 0, (x, y) => t1.Set(x), 0.5, V); g2 = speed.Grip("g2", "second time with velocity 0", 3, 0, (x, y) => t2.Set(x), 0.5, V); g3 = speed.Grip("g3", "turning point of the velocity graph", 2, 1, (x, y) => peak.Set(y * sV), 0, Mine);

            Formula = () => now.Plain ? "`f'(x)`" : push.Visible ? $"`a = s''(t) = {Line2(now.K)}`" : velocity.Visible ? $"`v = s'(t) = {Quad(Own)}`" : "`v = s'(t)`";
            Read("Time", () => now.Plain ? "–" : $"{Text.Num(time)} s"); Read("Planned height", () => now.Plain ? "–" : quiet ? "?" : $"{Text.Num(now.At(time))} m"); Read("Gradient of the tangent", () => now.Plain ? "–" : quiet ? "?" : $"{Text.Num(Math.Round(now.Speed(time), 2))} m/s");
            Table.Columns = new[] { new Column("Flight", "", 0), new Column("`v = 0` at"), new Column("Turning point of `v`"), new Column("`a = 0` at", "s", 1) };
            Ready(); Ask();
        }
        bool moving, quiet;
        /// <summary>The flight that the learner's velocity graph gives. It starts at the same height as the plan.</summary>
        Flight Own => new Flight { P = t1.Value, Q = t2.Value, K = -4 * peak.Value / ((t2.Value - t1.Value) * (t2.Value - t1.Value)), C = now.C };
        string Quad(Flight f) { string N(double v) => Num(Math.Abs(v), 2); string s = ""; foreach (var (v, of) in new[] { (f.K, "t^2"), (-f.K * (f.P + f.Q), "t"), (f.K * f.P * f.Q, "") }) { double w = Math.Round(v, 2); if (w == 0) continue; s += (s == "" ? (w < 0 ? "-" : "") : w < 0 ? " - " : " + ") + (Math.Abs(w) == 1 && of != "" ? "" : N(w)) + of; } return s == "" ? "0" : s; }
        string Line2(double k) { double a = 2 * k, b = -k * (now.P + now.Q); return $"{(Math.Abs(a) == 1 ? (a < 0 ? "-" : "") : Num(a, 2))}t {(b < 0 ? "-" : "+")} {Num(Math.Abs(b), 2)}"; }

        Flight Make(double p, double q)
        {
            int size = q - p == 4 ? 2 + Random.Next(2) : p == 1 ? 2 + Random.Next(2) : 1; double h = size * (Random.Next(2) * 2 - 1); var f = new Flight { P = p, Q = q, K = -4 * h / ((q - p) * (q - p)) };
            double low = Enumerable.Range(0, 81).Min(i => f.At(i * 0.05)), top = f.Highest; f.C = Math.Ceiling(1 - low); while (top + f.C + 1 < 9 && Random.Next(2) == 0) f.C++; return f;
        }
        string Task => $"Flight {round + 1} of 3. When is the drone at a highest or lowest point? There the velocity is 0. Draw the velocity graph and press Play.";

        void Ready()
        {
            free = quiet = playing = false; named = upper = true; now = flights[round]; sS = sV = 1; time = 0; below.Index = 0; lower = true; if (!kept.Contains(round)) { t1.Value = 0.5; t2.Value = 3.5; peak.Value = 1; } else { t1.Value = now.P; t2.Value = now.Q; peak.Value = Math.Round(now.Peak); }
            Message = kept.Contains(round) ? "This flight is recorded." : Task;
        }
        void Drawn() { if (free) return; time = 0; playing = false; }
        void Play() { if (playing) { playing = false; return; } if (time > 3.95) time = 0; playing = true; }
        bool Same => Math.Abs(t1.Value - now.P) < 1e-9 && Math.Abs(t2.Value - now.Q) < 1e-9 && Math.Abs(peak.Value - now.Peak) < 1e-9;

        protected override void Tick(double dt)
        {
            if (playing) { time = Math.Min(4, time + dt * 0.8); if (time >= 4) { playing = false; if (!free && !kept.Contains(round)) Message = Same ? "The drone followed the plan. Record this flight." : "The orange path is not the planned one. Where did the two paths go apart? Look at the velocity at that time."; } }
            moving = true; clock.Set(Math.Round(time / 0.05) * 0.05); moving = false;
            Scene.Fit(-2.5, 4 * UX + 0.35, Low - 9 * UV - 0.15, 10 * US + 0.1, Scene.ScreenHigh < 400 ? 66 : 78, Scene.ScreenHigh < 400 ? 50 : 66);
            bool pushes = below.Index == 1 && !free; velocity.Visible = lower && !pushes; push.Visible = pushes; truth.Visible = !lower && !pushes && !quiet; if (!free) sV = pushes ? 2 : 1;
            bool words = !now.Plain; speed.NameY = !words ? "`f'(x)`" : pushes ? "`a` (m/s²)" : "`v` (m/s)"; high.NameY = words ? "`s` (m)" : "`f(x)`"; high.NameX = speed.NameX = words ? "`t` (s)" : "`x`";
            high.StepX = speed.StepX = words ? 1 : 0.5; high.Scaled(2, sS); speed.Scaled(3, sV); path.Visible = upper; trace.Visible = velocity.Visible && time > 0.02 && upper; trace.To = time; double s = now.At(time) / sS, m = now.Speed(time), up = m * now.Wide;
            dot.Visible = upper && named; dot.To(time, s); dotV.Visible = named && !quiet; dotV.To(time, (pushes ? now.Push(time) : lower ? Own.Speed(time) : m) / sV); lineS.Visible = lineV.Visible = named; lineS.To((time, 0), (time, 10)); lineV.To((time, -9), (time, 9));
            double wide = 0.55 / Math.Sqrt(1 + Math.Pow(up / sS * US / UX, 2)); tangent.Visible = upper && named; double from = Math.Max(0, time - wide), to = Math.Min(4, time + wide); tangent.To((from, s + (from - time) * up / sS), (to, s + (to - time) * up / sS));
            speed.Put(g1, t1.Value, 0); speed.Put(g2, t2.Value, 0); speed.Put(g3, (t1.Value + t2.Value) / 2, peak.Value / sV); g1.Visible = g2.Visible = g3.Visible = velocity.Visible && !playing;
            double fly = lower && !pushes ? Own.At(time) / sS : s; drone.Visible = words && upper; drone.At = new V3(-1.35, Math.Min(11, Math.Max(0.35, fly * US)), 0.1); for (int i = 1; i <= 4; i++) drone["Rotor" + i].Turn = new V3(0, (drone["Rotor" + i].Turn.Y + dt * 900 + i * 0.01) % 360, 0);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your flight first."; return null; }
            if (!Same) { Message = "Your velocity graph does not give the planned flight yet. Press Play and compare the two paths."; return null; }
            if (!kept.Add(round)) { Message = "This flight is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Look at the acceleration graph, or press Next flight." : "All three flights are done. Go to the questions.";
            return new Cell[] { round + 1, $"{Text.Num(now.P)} s and {Text.Num(now.Q)} s", $"`{Point(now.Middle, now.Peak)}`", now.Middle };
        }

        // ---- the questions
        static double Times(double most, double room) => new double[] { 1, 2, 3, 4, 5 }.First(k => most <= room * k);
        Action Look(Flight f, string say, bool still = false, double at = 0, bool hidden = false, bool draw = false) => () =>
        { free = true; named = upper = true; now = f; sS = Times(f.Highest, 9.8); sV = Times(f.Fastest, 9); below.Index = 0; lower = draw; playing = false; time = at; quiet = hidden; if (still) upper = named = false; Message = say; };

        void Ask()
        {
            var plan = Make(1, 3); while (Math.Abs(plan.Peak - flights[0].Peak) < 1e-9) plan = Make(1, 3);
            Questions.Add(new Question
            {
                Concept = "Draw the graph of the velocity", Marks = 3, Level = 3, Uses = new[] { "t", "t1", "t2", "peak" }, Ask = "Press Show me. The blue graph is a new flight. Draw the graph of its velocity with the grips or the sliders, and check your drawing.",
                Check = () =>
                {
                    if (!free || now != plan || !lower) return Verdict.Unread("Press Show me first. Then draw the graph for the flight in the scene.");
                    bool zeros = t1.Value == plan.P && t2.Value == plan.Q; if (Same) return Verdict.Right();
                    return zeros && peak.Value * plan.Peak < 0 ? Verdict.Wrong("sign-of-velocity", "The times are right. But between them, does the drone go up or down? What is the sign of its velocity then?", 0.5)
                        : zeros ? Verdict.Wrong("size-of-velocity", "The times are right. Move the time to the middle, and read the gradient of the tangent there.", 0.7) : Verdict.Wrong("zeros-of-velocity", "The velocity is 0 where the height graph has a turning point.");
                },
                Solve = () => { Look(plan, "", false, 0, false, true)(); t1.Value = plan.P; t2.Value = plan.Q; peak.Value = Math.Round(plan.Peak); },
                Why = $"The height has turning points at `t = 1` and `t = 3`, so the velocity is 0 there. In the middle the gradient is `{Num(plan.Peak)}`.",
                Show = () => { Look(plan, "Move the time to read the gradient of the blue graph. Then draw the velocity graph.", false, 2, false, true)(); t1.Value = 0.5; t2.Value = 3.5; peak.Value = 1; },
                Prove = () => { Look(plan, "The drone follows the plan with this velocity graph.", false, 0, false, true)(); t1.Value = plan.P; t2.Value = plan.Q; peak.Value = Math.Round(plan.Peak); playing = true; }
            });

            var (p, q, k) = new[] { (1, 3, 3), (1, 3, 6), (0, 2, 3), (2, 4, 3) }[Random.Next(4)]; var f = new Flight { P = p, Q = q, K = k, C = (p == 0 ? 5 : 1) + Random.Next(4) }; Fraction k3 = new Fraction(k, 3), k2 = new Fraction(-k * (p + q), 2); string text = Poly("t", k3, k2, k * p * q, (long)f.C), slope = Poly("t", k, -k * (p + q), k * p * q);
            int at; do at = Random.Next(0, 5); while (at == p || at == q || at == 0 && p == 0); int v = (int)f.Speed(at), a = (int)f.Push(at);
            Questions.Add(new Question
            {
                Concept = "Velocity at one time", Marks = 2, Level = 1, Unit = "m/s", Ask = $"The height of another drone is `s(t) = {text}` metres after `t` seconds, for `0 <= t <= 4`. Calculate its velocity at `t = {at}`.",
                Reply = Reply.Exact(v), Slips = { new Slip { Code = "height-for-velocity", Typed = () => $"{(f.At(at) == v ? v + 1 : (int)Math.Round(f.At(at)))}", Help = "That is the height at this time. The velocity is `s'(t)`." }, new Slip { Code = "acceleration-for-velocity", Typed = () => $"{(a == v ? v + 2 : a)}", Help = "You used `s''(t)`. That is the acceleration." } },
                Working = () => new[] { $"`v = s'(t) = {slope}`", $"`s'({at}) = {v}` m/s" }, Show = Look(f, "This is the flight. The red line is the tangent at that time.", false, at, true), Prove = Look(f, "Read the gradient of the tangent.", false, at)
            });
            Questions.Add(new Question
            {
                Concept = "Acceleration at one time", Marks = 2, Level = 2, Unit = "m/s²", Ask = $"Calculate the acceleration of this drone at `t = {at}`.",
                Reply = Reply.Exact(a), Slips = { new Slip { Code = "velocity-for-acceleration", Typed = () => $"{(a == v ? v + 1 : v)}", Help = "That is the velocity. Differentiate once more." } },
                Working = () => new[] { $"`a = s''(t) = {Poly("t", 2 * k, -k * (p + q))}`", $"`s''({at}) = {a}` m/s²" }
            });
            Questions.Add(new Question
            {
                Concept = "When does the drone go down", Marks = 2, Level = 3, Ask = "For which values of `t` does this drone go DOWN?",
                Reply = Reply.Interval($"{p} < t < {q}"), Slips = { new Slip { Code = "up-for-down", Typed = () => $"t < {p} or t > {q}", Help = "There the velocity is positive, so the drone goes up." }, new Slip { Code = "acceleration-for-velocity", Typed = () => $"t < {(p + q) / 2}", Help = "There the acceleration is negative. Going down means that the VELOCITY is negative." } },
                Working = () => new[] { "Down: `s'(t) < 0`", $"`{slope} < 0`", $"`{(k == 1 ? "" : $"{k}")}{Factor("t", p)}{Factor("t", q)} < 0`", $"`{p} < t < {q}`" }, Show = Look(f, "Look at the blue graph. When does the drone go down?", false, 0, true), Prove = Look(f, "The velocity graph lies below the t-axis between these two times.", false, (p + q) / 2.0)
            });
            Questions.Add(new Question
            {
                Concept = "When is the velocity least", Marks = 2, Level = 3, Unit = "s", Ask = "At what time does this drone go down fastest?",
                Reply = Reply.Exact((p + q) / 2), Slips = { new Slip { Code = "turning-point-of-height", Typed = () => $"{q}", Help = "There the drone stands still for a moment. You need the turning point of the VELOCITY." } },
                Working = () => new[] { "The velocity has its turning point where `s''(t) = 0`.", $"`{Poly("t", 2 * k, -k * (p + q))} = 0`", $"`t = {(p + q) / 2}` s" }, Show = Look(f, "Where between the highest and the lowest point is the blue graph steepest?", false, 0, true), Prove = Look(f, "Here is the turning point of the velocity graph, and the point of inflection of the height graph.", false, (p + q) / 2.0)
            });

            // Both zeros lie well inside the window, so that the learner sees the sign of f' on both sides of each one. The plane is 4 wide, and shows x from 0 to 8.
            int u = Random.Next(2) * 2 - 1, z1 = 1 + Random.Next(3), z2 = z1 + 4 + (z1 < 3 ? Random.Next(2) : 0); var g = new Flight { Wide = 2, P = z1 / 2.0, Q = z2 / 2.0, K = u * 12.0 / ((z2 - z1) * (z2 - z1) / 4.0), Plain = true }; g.C = Math.Ceiling(1 - Enumerable.Range(0, 81).Min(i => g.At(i * 0.05)));
            Questions.Add(new Question
            {
                Concept = "Read a turning point from the graph of f′", Marks = 2, Level = 3, Ask = "Press Show me. The scene now shows only the graph of `f'`, the DERIVATIVE of a function `f`. For which value of `x` does `f` have a local MAXIMUM?",
                Reply = Reply.Exact(u > 0 ? z1 : z2), Slips = { new Slip { Code = "minimum-for-maximum", Typed = () => $"{(u > 0 ? z2 : z1)}", Help = "At a local maximum, `f` first increases and then decreases. So `f'` changes from positive to negative." }, new Slip { Code = "turning-point-of-derivative", Typed = () => Num((z1 + z2) / 2.0), Help = "That is the turning point of `f'`. There `f` has a point of inflection." } },
                Working = () => new[] { $"`f'(x) = 0` at `x = {z1}` and `x = {z2}`.", $"At `x = {(u > 0 ? z1 : z2)}` the graph of `f'` goes from above the `x`-axis to below it.", "So `f` increases before this point and decreases after it: a local maximum." },
                Show = Look(g, "This is the graph of the derivative, and not of f itself. Where is it 0?", true), Prove = Look(g, "Now the graph of f stands above the graph of its derivative.", false, (u > 0 ? z1 : z2) / 2.0)
            });
            Questions.Add(new Question
            {
                Concept = "Where f increases or decreases", Marks = 2, Level = 3, Ask = $"Use the same graph of `f'`. For which values of `x` does `f` {(u > 0 ? "DECREASE" : "INCREASE")}?",
                Reply = Reply.Increasing($"{z1} < x < {z2}"), Slips = { new Slip { Code = "read-slope-of-derivative", Typed = () => u > 0 ? $"x < {Num((z1 + z2) / 2.0)}" : $"x < {Num((z1 + z2) / 2.0)}", Help = "There the graph of `f'` itself goes one way. But look at its SIGN: does it lie above or below the `x`-axis?" }, new Slip { Code = "other-side", Typed = () => $"x < {z1} or x > {z2}", Help = $"`f` {(u > 0 ? "decreases" : "increases")} where `f'(x) {(u > 0 ? "<" : ">")} 0`." } },
                Working = () => new[] { $"`f` {(u > 0 ? "decreases" : "increases")} where `f'(x) {(u > 0 ? "<" : ">")} 0`.", $"The graph of `f'` lies {(u > 0 ? "below" : "above")} the `x`-axis for `{z1} < x < {z2}`." },
                Show = Look(g, "Look where the graph lies above or below the x-axis.", true), Prove = Look(g, "Compare the two graphs between the two zeros.", false, (z1 + z2) / 4.0)
            });
        }
    }
}
