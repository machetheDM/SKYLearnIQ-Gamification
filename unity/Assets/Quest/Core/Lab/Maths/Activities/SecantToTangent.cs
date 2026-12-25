using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The side of a skate ramp is a graph. A secant PQ turns into the tangent at P when h becomes small, and the learner zooms in until
    /// the ramp looks straight. 1 unit is 1 m. The plane's window shrinks for the zoom, so the camera really moves to P.
    /// </summary>
    public class SecantToTangent : MathsActivity
    {
        // h is blue, the rise f(x + h) − f(x) is red and the gradient is green, in the scene and in the formula.
        const string InkH = "7DB4FF", InkRise = "F87171", InkM = "4ADE9C", H = "1D4ED8", Rise = "DC2626", Secant = "7C3AED", Laser = "E11D48", Good = "059669";
        static readonly double[] Sizes = { 2, 1, 0.5, 0.1, 0.05, 0.01 }, Zooms = { 1, 2, 5, 10, 20, 50, 100 };

        class Ramp { public Func<double, double> F; public string Text; public double P, M, X0 = -5, X1 = 5, From = -5, To = 5; public bool Named = true; }
        Ramp[] ramps; Ramp now; int round; bool free, bare; readonly HashSet<int> done = new HashSet<int>();
        Plane plane; Curve edge; Outline secant, run, rise, laser; Spot p, q; Name nameH, nameRise; Shape front, top; Handle grip; LabSlider size, zoom, guess; LabChoice side; double z = 1; string key = "";

        public override string Id => "secant-to-tangent";
        public override string Title => "Zoom in on a skate ramp";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how steep a curved ramp is at ONE point. That is the idea behind `f'(x) = lim_(h->0) col( ; (f(x+h) - f(x))/h)`.";
        public override string[] Method => new[]
        {
            "P stays still. Drag Q towards P, or make `h` smaller with the slider.",
            "Zoom in on P. What does the ramp look like now?",
            "Record the gradient of PQ for a few values of `h`, also with Q on the other side of P. To which number does it come close?",
            "Set the laser line to that number and press Test my laser. There are three ramps."
        };
        public override string Model => "A real ramp is not perfectly smooth. If you zoom in on concrete you will see bumps, and not a straight line. A mathematical graph stays smooth.";
        public override string[] DataSheet => new[] { "Average gradient between two points: `m = (y_2 - y_1)/(x_2 - x_1)`", "`f'(x) = lim_(h->0) col( ; (f(x+h) - f(x))/h)`" };

        protected override void Build()
        {
            Scene.Room = "CalculusSkatePark"; top = Scene.Shape("E8EBEE"); front = Scene.Shape("B9C0C8", 1, true);
            plane = new Plane(Scene, -5, 5, 0, 8) { BoardAlpha = 0.6, NameX = "`x` (m)", NameY = "`y` (m)" };
            edge = plane.Curve("0F172A", x => 0); edge.Pixels = 4; laser = plane.Line(Laser); laser.Pixels = 4; secant = plane.Line(Secant); secant.Pixels = 3.5;
            run = plane.Line(H); rise = plane.Line(Rise); run.Dashed = rise.Dashed = true;
            nameH = plane.Name("`h`", 0, 0, -90, H); nameRise = plane.Name("`f(x+h) - f(x)`", 0, 0, 0, Rise); p = plane.Spot("0F172A", 0, 0, "P", 120); q = plane.Spot(H, 0, 0, "Q", 60);
            MakeRamps(); now = ramps[0];

            size = Slider("h", "`h`: how far Q is from P", 0, Sizes.Length - 1, 1, 0); size.Format = _ => $"{Text.Num(Sizes[(int)size.Value])} m";
            side = Choice("side", "Q comes from", new[] { "the right", "the left" });
            zoom = Slider("zoom", "Zoom in on P", 0, Zooms.Length - 1, 1, 0); zoom.Format = _ => $"{Zooms[(int)zoom.Value]} times";
            guess = Slider("guess", "Gradient of the laser line", -5, 5, 0.25, 0); guess.Visible = () => !free && !done.Contains(round); laser.Visible = false; guess.Changed = () => laser.Visible = true;
            Button("test", "Test my laser", Test).Visible = () => !free && !done.Contains(round);
            Button("next", "Next ramp", () => { round++; Ready(); }, true).Visible = () => !free && round < 2 && done.Contains(round);
            Button("back", "Back to my ramp", Ready, true).Visible = () => free;
            grip = plane.Grip("q", "Q, on the ramp", 0, 0, Pull, 0, H);

            Formula = () => bare ? "`m_PQ = (f(x+h) - f(x))/h`" : $"`m_PQ = (f({Num(now.P)} {(Hop < 0 ? "-" : "+")} col({InkH} ; {Num(Math.Abs(Hop))})) - f({Num(now.P)}))/(col({InkH} ; {Num(Hop)})) = col({InkM} ; {Num(Secants, 4)})`";
            Read("The ramp", () => now.Named ? $"`{now.Text}`" : "?"); Read("`h`", () => $"{Text.Num(Hop)} m"); Read("Gradient of PQ", () => bare ? "?" : Text.Num(Secants, 4));
            Table.Columns = new[] { new Column("Ramp", "", 0), new Column("`x` at P"), new Column("`h`"), new Column("Gradient of PQ", "", 4) }; Table.Needed = 5; Table.MaxRows = 14;
            Ready(); Ask();
        }

        double Hop => Sizes[(int)size.Value] * (side.Index == 0 ? 1 : -1);
        double QX => now.P + Hop;
        double Secants => (now.F(QX) - now.F(now.P)) / Hop;

        void MakeRamps()
        {
            double c = Random.Next(2); double k = new[] { 1, -1, -2 }[Random.Next(3)]; var steep = new[] { (4.0, 2.0), (6, 2), (2, 2) }[Random.Next(3)]; var (a, at) = new[] { (0.25, 2.0), (0.5, 1), (0.25, 1) }[Random.Next(3)];
            ramps = new[]
            {
                new Ramp { F = x => x * x / 2 + c, Text = c == 0 ? "f(x) = 1/2 x^2" : "f(x) = 1/2 x^2 + 1", P = k, M = k, From = -4, To = 4 },
                new Ramp { F = x => steep.Item1 / x, Text = $"f(x) = {Num(steep.Item1)}/x", P = steep.Item2, M = -steep.Item1 / 4, X0 = -1, X1 = 9, From = steep.Item1 / 8, To = 9 },
                new Ramp { F = x => a * x * x * x, Text = $"f(x) = {(a == 0.5 ? "1/2" : "1/4")} x^3", P = at, M = 3 * a * at * at, X0 = -4, X1 = 6, From = 0, To = a == 0.5 ? 2.5 : 3.1 }
            };
        }

        void Ready()
        {
            free = bare = still = false; now = ramps[round]; size.Min = round == 0 ? 0 : 1; size.Set(size.Min); zoom.Set(0); side.Set(0); laser.Visible = done.Contains(round); laser.Colour = done.Contains(round) ? Good : Laser; if (!done.Contains(round)) { guess.Set(0); laser.Visible = false; }
            Message = done.Contains(round) ? "This ramp is done." : $"Ramp {round + 1} of 3. How steep is it exactly at P? Move Q closer to P and watch the gradient of PQ.";
        }

        /// <summary>Q follows the finger along the ramp and jumps to the nearest h of the slider.</summary>
        void Pull(double x, double y)
        {
            double d = x - now.P; if (Math.Abs(d) < Sizes[Sizes.Length - 1] / 2) return; side.Set(d < 0 ? 1 : 0);
            size.Set(Enumerable.Range(0, Sizes.Length).OrderBy(i => Math.Abs(Math.Log(Sizes[i] / Math.Abs(d)))).First());
        }

        void Test()
        {
            laser.Visible = true; bool near = Table.Rows.Any(r => (int)r[0].Number == round + 1 && Math.Abs(r[2].Number) <= 0.1);
            if (!near) { Message = "First record the gradient of PQ with a small h, such as 0,1 or less. Then you know instead of guessing."; return; }
            if (Math.Abs(guess.Value - now.M) < 1e-9) { done.Add(round); laser.Colour = Good; zoom.Set(3); Message = round < 2 ? "Yes! Near P the laser and the ramp are the same line. It is the tangent. Press Next ramp." : "Yes! You found three tangents. Go to the questions when your table has five rows."; return; }
            zoom.Set(3); Message = $"Not yet. At P the ramp {(Math.Sign(guess.Value) != Math.Sign(now.M) ? "slopes the other way" : Math.Abs(guess.Value) < Math.Abs(now.M) ? "is steeper than your line" : "is less steep than your line")}. Make h smaller and read the gradient again.";
        }

        protected override void Tick(double dt)
        {
            // The window closes around P, in equal steps of zoom for each moment.
            double want = Zooms[(int)zoom.Value]; z = dt == 0 ? want : Math.Exp(Ease(Math.Log(z), Math.Log(want), 5, dt)); if (Math.Abs(z / want - 1) < 0.004) z = want;
            double px = now.P, py = now.F(px), near = Math.Pow(z, -1.7), cx = px + ((now.X0 + now.X1) / 2 - px) * near, cy = py + (4 - py) * near, wide = (now.X1 - now.X0) / 2 / z, high = 4 / z;
            plane.Window(cx - wide, cx + wide, cy - high, cy + high); plane.StepX = plane.StepY = z < 1.01 ? 1 : 0; plane.Fill(78, 96);
            edge.F = now.F; edge.From = now.From; edge.To = now.To;
            string k = $"{now.Text}{plane.X0:R}{plane.Y0:R}{z:R}{now.P}";
            if (k != key)
            {   // The solid ramp, as finely as this zoom needs. Its depth shrinks too, or it would hide the point.
                key = k; double a = Math.Max(now.From, cx - wide * 3), b = Math.Min(now.To, cx + wide * 3), low = z < 1.01 ? 0 : cy - high * 3, up = cy + high * 3; if (z >= 1.01) low = Math.Max(0, low);
                if (b > a) { front.Front(now.F, a, b, low, up, 0, 160); top.Top(now.F, a, b, low, up, 0, 2.4 / z, 160); }
            }
            double qx = QX, qy = now.F(qx), m = Secants, far = plane.X1 - plane.X0 + 1; bool ok = qx >= now.From - 1e-9 && qx <= now.To + 1e-9;
            p.To(px, py); q.To(qx, qy); plane.Put(grip, qx, qy); grip.Visible = ok && plane.Inside(qx, qy); q.Visible = ok; p.Name.Text = bare || z > 3 ? "P" : $"P`{Point(px, py)}`"; q.Name.Text = bare || z > 3 ? "Q" : $"Q`{Point(qx, qy, 2)}`"; q.Name.Side = side.Index == 0 ? 0 : 180;
            secant.Visible = ok && !still; if (secant.Visible) secant.To(Ends(px, py, m)); run.To((px, py), (qx, py)); rise.To((qx, py), (qx, qy));
            double unit = plane.Pixel, wideH = Math.Abs(Hop) / unit, tallH = Math.Abs(qy - py) / unit; run.Visible = rise.Visible = ok && wideH > 8 && !still; nameH.Visible = run.Visible && wideH > 26; nameRise.Visible = run.Visible && tallH > 30 && wideH > 26;
            nameH.To((px + qx) / 2, py); nameH.Side = qy > py ? -90 : 90; nameRise.To(qx, (py + qy) / 2); nameRise.Side = side.Index == 0 ? 0 : 180;
            if (laser.Visible) laser.To(Ends(px, py, free ? now.M : guess.Value));
        }
        bool still;            // only the ramp and its tangent, without Q

        /// <summary>Where a line through a point leaves the window.</summary>
        (double, double)[] Ends(double x, double y, double m)
        {
            double a = plane.X0, b = plane.X1; if (Math.Abs(m) > 1e-9) { double u = x + (plane.Y0 - y) / m, v = x + (plane.Y1 - y) / m; a = Math.Max(a, Math.Min(u, v)); b = Math.Min(b, Math.Max(u, v)); }
            return new[] { (a, y + m * (a - x)), (b, y + m * (b - x)) };
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your ramp first."; return null; }
            if (Table.Rows.Any(r => (int)r[0].Number == round + 1 && Math.Abs(r[2].Number - Hop) < 1e-9)) { Message = "This h is in the table already. Choose another one."; return null; }
            if (QX < now.From || QX > now.To) { Message = "Q is not on the ramp. Choose a smaller h."; return null; }
            Message = Math.Abs(Hop) > 0.1 ? "Recorded. Now make h smaller." : "Recorded. To which number does the gradient come close? Set the laser line to it.";
            return new Cell[] { round + 1, now.P, Hop, Secants };
        }

        // ---- the questions
        Action Look(Ramp r, int h, int zoomed, string say, bool hide = false, bool tangent = false, bool alone = false) => () =>
        { free = true; now = r; bare = hide; still = alone; size.Min = 0; size.Value = h; side.Index = 0; zoom.Value = zoomed; laser.Visible = tangent; laser.Colour = Good; Message = say; };

        void Ask()
        {
            // f(x) = x² − bx + c lies above the ground, with P and Q inside the window.
            int b = 4 + 2 * Random.Next(2), c = b * b / 4 + 1 + Random.Next(2), at = b / 2 - 2 * Random.Next(2); Fraction F(Fraction x) => x * x - b * x + c; int far = 2;
            var one = new Ramp { F = x => x * x - b * x + c, Text = $"f(x) = {Poly("x", 1, -b, c)}", P = at, M = 2 * at - b, X0 = b / 2 - 5, X1 = b / 2 + 5, From = b / 2 - 2.4, To = b / 2 + 2.4 };
            Fraction average = (F(at + far) - F(at)) / far;
            Questions.Add(new Question
            {
                Concept = "Average gradient", Marks = 2, Level = 1, Ask = $"Given `f(x) = {Poly("x", 1, -b, c)}`. Calculate the average gradient of `f` between `x = {at}` and `x = {at + far}`.",
                Reply = Reply.Exact(average), Slips = { new Slip { Code = "no-division", Typed = () => (F(at + far) - F(at) == average ? average + 5 : F(at + far) - F(at)).ToString(), Help = "You have the difference in height. Divide it by the difference in `x`." }, new Slip { Code = "derivative-at-end", Typed = () => $"{2 * (at + far) - b}", Help = "That is the gradient at one point. Here you need the line through TWO points." } },
                Working = () => new[] { $"`m = (f({at + far}) - f({at}))/({at + far} - {at})`", $"`= ({F(at + far)} - {F(at)})/{far} = {average}`" },
                Show = Look(one, 0, 0, "The purple line goes through the two points. Its gradient is the average gradient.", true), Prove = Look(one, 0, 0, "Read the gradient of PQ.")
            });
            Questions.Add(new Question
            {
                Concept = "Why h goes to 0", Marks = 1, Level = 1, Ask = "Why do we let `h` come closer and closer to 0, and not just make `h = 0` at the start?",
                Options = new[] { "With `h = 0` the fraction is `0/0`, which has no value: one point does not fix a line", "With `h = 0` the gradient is always 0", "With `h = 0` the answer is too large for a calculator", "It is only a habit, and `h = 0` gives the same answer at once" },
                Why = "P and Q would be the same point. So we first simplify the fraction until `h` is no longer below the line, and only then `h` may become 0.",
                Slips = { new Slip { Option = 1, Code = "zero-over-zero", Help = "The top AND the bottom of the fraction become 0." } },
                Show = Look(one, 5, 4, "Here h is very small, but it is not 0. There are still two points.", true)
            });

            int a2 = 2 + Random.Next(3), b2 = 2 + Random.Next(4), c2 = 1 + Random.Next(6); bool less = Random.Next(2) == 0; if (less) b2 = -b2; string S(int v) => v < 0 ? "-" : "+"; int n2 = Math.Abs(b2); string bx = n2 == 1 ? "x" : $"{n2}x", bh = n2 == 1 ? "h" : $"{n2}h";
            string L = "lim_(h->0)", whole = $"{a2}x^2 {S(b2)} {bx} - {c2}";
            Questions.Add(new Question
            {
                Concept = "First principles for a quadratic", Marks = 4, Level = 2, Ask = $"Determine `f'(x)` from first principles if `f(x) = {whole}`. Put the lines in order. Two lines have a mistake: leave them out.",
                Steps = new Steps
                {
                    Lines = new[]
                    {
                        $"`f'(x) = {L} col( ; (f(x+h) - f(x))/h)`", $"`= {L} col( ; ({a2}(x+h)^2 {S(b2)} {n2}(x+h) - {c2} - ({whole}))/h)`", $"`= {L} col( ; ({2 * a2}xh + {a2}h^2 {S(b2)} {bh})/h)`",
                        $"`= {L} col( ; (h({2 * a2}x + {a2}h {S(b2)} {n2}))/h)`", $"`= {L} ({2 * a2}x + {a2}h {S(b2)} {n2})`", $"`f'(x) = {2 * a2}x {S(b2)} {n2}`"
                    },
                    Extra = new[] { $"`= {L} col( ; ({a2}(x+h)^2 {S(b2)} {n2}x - {c2} - ({whole}))/h)`", $"`= {2 * a2}x + {a2}h {S(b2)} {n2}`" }
                },
                Why = "Put `(x+h)` in the place of EVERY `x`. Keep `lim` until you let `h` become 0. Then `lim` and `h` go away together.",
                Show = Look(one, 2, 0, "The formula at the foot of the scene is the start of every first principles question.", true)
            });

            int a3 = 2 + Random.Next(4), wrong = Random.Next(4); string[] lines = { $"`f'(x) = {L} col( ; (f(x+h) - f(x))/h)`", $"`= {L} col( ; (-{a3}(x+h)^2 + {a3}x^2)/h)`", $"`= {L} col( ; (-{2 * a3}xh - {a3}h^2)/h)`", $"`= {L} (-{2 * a3}x - {a3}h)`", $"`= -{2 * a3}x`" };
            lines[wrong] = wrong == 0 ? $"`f(x) = {L} col( ; (f(x+h) - f(x))/h)`" : wrong == 1 ? $"`= (-{a3}(x+h)^2 + {a3}x^2)/h`" : wrong == 2 ? $"`= (-{2 * a3}xh - {a3}h^2)/h`" : $"`= -{2 * a3}x - {a3}h`";
            Questions.Add(new Question
            {
                Concept = "Notation that loses a mark", Marks = 2, Level = 2, Ask = $"Lerato's answer for `f(x) = -{a3}x^2` is right, but the marker takes off a mark for notation. Tap the line with the mistake.",
                IsSolution = true, Options = lines, Right = wrong,
                Why = wrong == 0 ? "The left side must be `f'(x)`, the derivative. `f(x)` is the graph itself." : "`lim` must stand in every line in which there is still an `h` that has to go to 0. This line has an `h`, but no `lim`.",
                Slips = { new Slip { Option = 4, Code = "last-line-without-lim", Help = "The last line has no `h` any more, so it needs no `lim`." } }
            });

            int k = 2 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "First principles for a hyperbola", Marks = 4, Level = 3, Ask = $"Now `f(x) = {k}/x`. Complete the work from first principles. It starts with `f'(x) = {L} col( ; ({k}/(x+h) - {k}/x)/h)`.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Working" },
                    Rows = new[] { "Lowest common denominator of the two small fractions | [0]", "The numerator over this denominator, when it is simplified | [1]", $"After dividing by `h` | [2]", "Let `h` go to 0 | `f'(x) =` [3]" },
                    All = new[]
                    {
                        new Gap("`x(x+h)`", "`2x + h`", "`x^2`") { Help = "Both `x` and `x + h` must divide into it." },
                        new Gap($"`-{k}h`", $"`{k}h`", $"`2 * {k}x + {k}h`") { Help = $"The numerator is `{k}x - {k}(x+h)`. Watch the minus sign before the bracket." },
                        new Gap($"`{L} col( ; (-{k})/(x(x+h)))`", $"`{L} col( ; (-{k}h)/(x(x+h)))`", $"`(-{k})/(x(x+h))`") { Help = "The `h` in the numerator is divided away. There is still an `h` below the line, so what must stay in front?" },
                        new Gap($"`-{k}/x^2`", $"`{k}/x^2`", $"`-{k}/x`", $"`-{k}`") { Help = "Put 0 in the place of `h` in the line before." }
                    }
                },
                Why = $"`f'(x) = -{k}/x^2`. It is negative for every `x`, because this ramp always goes down from left to right.",
                Show = Look(new Ramp { F = x => k / x, Text = $"f(x) = {k}/x", P = k > 3 ? 2 : 1, M = -k / (k > 3 ? 4.0 : 1), X0 = -1, X1 = 9, From = k / 7.9, To = 9 }, 1, 0, "Does this ramp go up or down? What does that say about the sign of the gradient?", true),
                Prove = Look(new Ramp { F = x => k / x, Text = $"f(x) = {k}/x", P = k > 3 ? 2 : 1, M = -k / (k > 3 ? 4.0 : 1), X0 = -1, X1 = 9, From = k / 7.9, To = 9 }, 4, 0, $"At x = {(k > 3 ? 2 : 1)} your rule gives {Text.Num(-k / (k > 3 ? 4.0 : 1))}. Compare it with the gradient of PQ.", false, true)
            });

            int g = 2 + Random.Next(3);
            Questions.Add(new Question
            {
                Concept = "First principles for a cubic", Marks = 2, Level = 3, Ask = $"`f(x) = {g}x^3`, and `(x+h)^3 = x^3 + 3x^2 h + 3xh^2 + h^3`. What is `(f(x+h) - f(x))/h` when it is simplified?",
                Options = new[] { $"`{3 * g}x^2 + {3 * g}xh + {g}h^2`", $"`{3 * g}x^2 + {g}h^2`", $"`{3 * g}x^2 h + {3 * g}xh^2 + {g}h^3`", $"`3x^2 + 3xh + h^2`" },
                Why = $"Now let `h` go to 0: `f'(x) = {3 * g}x^2`.",
                Slips = { new Slip { Option = 1, Code = "cube-of-a-sum", Help = "Use all four terms of `(x+h)^3`." }, new Slip { Option = 2, Code = "not-divided", Help = "Divide every term by `h`." }, new Slip { Option = 3, Code = "lost-factor", Help = $"What happened to the {g} in front?" } }
            });
            int flat = 2 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "Derivative of a constant", Marks = 1, Level = 1, Ask = $"The floor of a platform is the graph of `f(x) = {flat}`. Write down `f'(x)`.",
                Reply = Reply.Expression("0"), Slips = { new Slip { Code = "constant-stays", Typed = () => $"{flat}", Help = "How steep is a level floor?" }, new Slip { Code = "constant-to-x", Typed = () => $"{flat}x", Help = "How steep is a level floor?" } },
                Working = () => new[] { $"`f'(x) = {L} col( ; ({flat} - {flat})/h) = {L} col( ; 0/h)`", "`f'(x) = 0`" },
                Show = Look(new Ramp { F = _ => flat, Text = $"f(x) = {flat}", P = 0, M = 0 }, 0, 0, "How steep is this floor?", true)
            });
        }
    }
}
