using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A laser scanner tests graphs in a factory hall. The upright laser is the vertical line test, and the flat laser shows
    /// whether a function is one-to-one. The learner sorts six graphs into three bins. 1 unit is 1 on the axes.
    /// </summary>
    public class FunctionScanner : FunctionsActivity
    {
        const string Red = "E11D48", Violet = "7C3AED", Ink = "1D4ED8";
        static readonly string[] Bins = { "one-to-one", "many-to-one", "not a function" }, Verdicts = { "I must still scan it", "A one-to-one function", "A many-to-one function", "Not a function" };

        /// <summary>One graph: its equation, its parts, and where an upright or a flat line meets it.</summary>
        class Card { public string Text; public Func<double, double>[] F; public double From = double.NegativeInfinity, To = double.PositiveInfinity; public Func<double, double[]> Up, Flat; public int Bin; public bool Tall; }

        Card[] cards; Card now, circle, side, valley; int turn; double cut = double.NegativeInfinity;
        readonly HashSet<double> doneUp = new HashSet<double>(), doneFlat = new HashSet<double>(); int mostUp, mostFlat;
        Plane plane; readonly Curve[] curves = new Curve[2]; Outline beam; readonly Spot[] hits = new Spot[2]; LabChoice laser, verdict; LabSlider x, y; Handle grip; Prop headUp, headFlat; readonly Prop[] bins = new Prop[3]; Shape paper;
        double sweep = -1, fly = -1; int flyTo; readonly int[] kept = new int[3];

        public override string Id => "function-scanner";
        public override string Title => "The graph scanner";
        public override string Aim => "Scan graphs with two lasers, and sort them: is it a function, and is it one-to-one?";
        public override string[] Method => new[]
        {
            "Slide the upright laser over the whole graph. At how many points does it meet the graph at the same time?",
            "Slide the flat laser over the graph too.",
            "Choose what the graph is, and press Record. Do this for all six graphs.",
            "Answer the questions when you have sorted at least four graphs."
        };
        public override string Model => "The scanner shows only a part of each graph. A graph without an end point goes on outside the picture, in the same way.";
        public override string[] DataSheet => new[] { "Function: each `x`-value in the domain has exactly one `y`-value.", "One-to-one function: each `y`-value also comes from only one `x`-value." };

        protected override void Build()
        {
            Scene.Room = "FunctionsScanHall"; Scene.Add("FunctionsScanFrame");
            plane = new Plane(Scene, -6, 6, -4, 4) { StepX = 1, StepY = 1, BoardAlpha = 0.95 };
            for (int i = 0; i < 2; i++) { curves[i] = plane.Curve(Ink, _ => double.NaN); curves[i].Pixels = 4; }
            beam = plane.Line(Red); beam.Pixels = 3; for (int i = 0; i < 2; i++) { hits[i] = plane.Spot("F59E0B", 0, 0); hits[i].Pixels = 7; }
            headUp = Scene.Add("FunctionsScanHead"); headFlat = Scene.Add("FunctionsScanHead"); headFlat.Turn = new V3(0, 0, 90);
            for (int i = 0; i < 3; i++) { bins[i] = Scene.Add("FunctionsBin", -4 + 4 * i, -5, -2.2); bins[i]["Bin"].Colour = new[] { "059669", "2563EB", "B45309" }[i]; var name = Scene.Display(bins[i], "Label", 0.36, "FFFFFF"); name.Text = Bins[i]; for (int k = 1; k <= 6; k++) bins[i]["Card" + k].Visible = false; }
            paper = Scene.Shape("FFFFFF", 1, true).Panel(2.4, 1.6); paper.Visible = false;

            laser = Choice("laser", "Which laser is on?", new[] { "Upright", "Flat" }, () => { sweep = -1; });
            x = Slider("x", "Place of the upright laser, `x`", -6, 6, 0.25, -6); x.Visible = () => laser.Index == 0;
            y = Slider("y", "Height of the flat laser, `y`", -4, 4, 0.25, -4); y.Visible = () => laser.Index == 1;
            var go = Button("sweep", "Sweep the whole graph", () => sweep = sweep >= 0 ? -1 : 0, true); go.Text = () => sweep >= 0 ? "Stop" : "Sweep the whole graph";
            verdict = Choice("verdict", "This graph is", Verdicts); verdict.Visible = () => !Looking && turn < 6;
            BackButton("Back to my graphs");
            grip = plane.Grip("grip", "laser", -6, 3.4, (a, b) => { sweep = -1; if (laser.Index == 0) x.Set(a); else y.Set(b); }, 0.25, Red);

            Formula = () => now.Text; Read("The laser meets the graph at", () => { int n = Meets().Length; return n == 1 ? "1 point" : n + " points"; });
            Read("Most at the same time", () => $"upright {(doneUp.Count > 8 ? mostUp.ToString() : "?")}, flat {(doneFlat.Count > 8 ? mostFlat.ToString() : "?")}");
            Table.Columns = new[] { new Column("Graph"), new Column("Upright: most points", "", 0), new Column("Flat: most points", "", 0), new Column("It is") }; Table.Needed = 4; Table.MaxRows = 6;
            Deal(); Ask(); Resume();
        }

        // ---- the graphs
        static double[] Real(params double[] some) => some.Where(v => !double.IsNaN(v)).Distinct().ToArray();
        static double Root(double v) => v < -1e-12 ? double.NaN : Math.Sqrt(Math.Max(0, v));
        static Card Curved(string text, int bin, Func<double, double> f, Func<double, double[]> flat, double from = double.NegativeInfinity) => new Card { Text = text, Bin = bin, F = new[] { f }, Flat = flat, From = from, Up = v => v < from ? new double[0] : Real(f(v)) };
        static Card Valley(double a, double p, double q) => Curved($"`y = {Parabola(a, p, q)}`", 1, v => a * (v - p) * (v - p) + q, h => { double r = Root((h - q) / a); return Real(p - r, p + r); });
        static Card Sideways(double a, double k, double h) => new Card { Text = $"`x = {Parabola(a, k, h).Replace("x", "y")}`", Bin = 2, F = new Func<double, double>[] { v => k + Root((v - h) / a), v => k - Root((v - h) / a) }, Up = v => { double r = Root((v - h) / a); return Real(k - r, k + r); }, Flat = w => new[] { a * (w - k) * (w - k) + h } };
        static Card Ring(int r2) => new Card { Text = $"`x^2 + y^2 = {r2}`", Bin = 2, F = new Func<double, double>[] { v => Root(r2 - v * v), v => -Root(r2 - v * v) }, Up = v => { double r = Root(r2 - v * v); return Real(-r, r); }, Flat = w => { double r = Root(r2 - w * w); return Real(-r, r); } };

        void Deal()
        {
            int s = Side(), c = Random.Next(-1, 2), q = Random.Next(-3, 0), k = One(4, 6) * Side(), p = One(1, 2) * Side(), r = One(9, 16);
            Fraction m = One(new Fraction(1, 2), 1, 2) * s;
            var one = new[]
            {
                Curved($"`y = {Straight(m, c)}`", 0, v => m.Value * v + c, h => new[] { (h - c) / m.Value }),
                Curved($"`y = 2^x{Plus(q)}`", 0, v => Math.Pow(2, v) + q, h => h > q ? new[] { Math.Log(h - q) / Math.Log(2) } : new double[0]),
                Curved($"`y = {Hyperbola(k, 0, 0)}`", 0, v => Math.Abs(v) < 1e-9 ? double.NaN : k / v, h => Math.Abs(h) < 1e-9 ? new double[0] : new[] { k / h })
            };
            var many = new[]
            {
                Valley(One(1, -1, 0.5), p, -2 * Side()),
                Curved($"`y = sqrt({r} - x^2)`", 1, v => Root(r - v * v), h => h < 0 ? new double[0] : Real(-Root(r - h * h), Root(r - h * h))),
                Curved($"`y = {c + 2}`", 1, _ => c + 2, h => Math.Abs(h - c - 2) < 1e-9 ? new[] { -5.0, 5.0 } : new double[0])
            };
            many[2].Tall = true;                                                                        // the flat laser lies on this graph at one height
            var not = new[] { Sideways(One(1, 0.5) * s, One(-1, 0, 1), -3 * s), Ring(One(4, 9, 16)) };
            one = one.OrderBy(_ => Random.Next()).Take(2).ToArray(); many = many.OrderBy(_ => Random.Next()).Take(2).ToArray();
            do cards = one.Concat(many).Concat(not).OrderBy(_ => Random.Next()).ToArray(); while (cards[0].Bin == cards[1].Bin || cards[1].Bin == cards[2].Bin);
            now = cards[0];
        }

        double[] Meets()
        {
            var on = laser.Index == 0 ? now.Up(x.Value).Where(v => Math.Abs(v) <= 4 + 1e-9) : now.Flat(y.Value).Where(v => Math.Abs(v) <= 6 + 1e-9 && v >= cut - 1e-9);
            return on.ToArray();
        }

        void Put(Card c) { now = c; cut = double.NegativeInfinity; doneUp.Clear(); doneFlat.Clear(); mostUp = mostFlat = 0; sweep = -1; }
        protected override void Clear() { beam.Visible = true; }
        protected override void Resume()
        {
            Put(cards[Math.Min(turn, 5)]); verdict.Index = 0; x.Value = -6; y.Value = -4; laser.Index = 0;
            Message = turn >= 6 ? "All six graphs are sorted. Answer the questions." : $"Graph {turn + 1} of 6. Slide the lasers over it, and choose what it is.";
        }

        protected override void Tick(double dt)
        {
            bool roomy = Scene.ScreenHigh > 450; plane.Fill(roomy ? 106 : 96, roomy ? 132 : 62, 40);
            if (sweep >= 0) { sweep += dt / 3.2; if (laser.Index == 0) x.Set(-6 + 12 * Math.Min(1, sweep)); else y.Set(-4 + 8 * Math.Min(1, sweep)); if (sweep >= 1) sweep = -1; }
            for (int i = 0; i < 2; i++) { curves[i].Visible = i < now.F.Length; if (i < now.F.Length) { curves[i].F = now.F[i]; curves[i].From = Math.Max(now.From, cut); curves[i].To = now.To; } }
            bool up = laser.Index == 0; string tint = up ? Red : Violet;
            beam.To(up ? new[] { (x.Value, -4.0), (x.Value, 4.0) } : new[] { (-6.0, y.Value), (6.0, y.Value) }); beam.Colour = grip.Colour = tint;
            plane.Put(grip, up ? x.Value : 5.4, up ? 3.4 : y.Value);
            headUp.At = new V3(x.Value, 4.22, -0.1); headFlat.At = new V3(-6.25, y.Value, -0.1); headUp["Head"].Glow = up ? 0.35 : 0; headFlat["Head"].Glow = up ? 0 : 0.35; headFlat["Head"].Colour = "7C3AED";
            var met = Meets(); for (int i = 0; i < 2; i++) { if (i < met.Length) hits[i].To(up ? x.Value : met[i], up ? met[i] : y.Value); else Away(hits[i]); }
            if (up) { doneUp.Add(Math.Round(x.Value)); mostUp = Math.Max(mostUp, met.Length); } else { doneFlat.Add(Math.Round(y.Value)); mostFlat = Math.Max(mostFlat, met.Length); }
            for (int i = 0; i < 3; i++) { bins[i].Visible = roomy; for (int k = 1; k <= 6; k++) bins[i]["Card" + k].Visible = k <= kept[i]; }
            if (fly >= 0)
            {   // the sorted card hops into its bin
                fly += dt / 0.8; double t = Math.Min(1, fly); paper.Visible = roomy; paper.At = V3.Lerp(new V3(0, 0, -0.6), new V3(-4 + 4 * flyTo, -4.2, -2.2), t) + V3.Up * (2.4 * t * (1 - t)); paper.Scale = V3.One * (2.2 - 1.3 * t);
                if (fly >= 1) { fly = -1; paper.Visible = false; kept[flyTo]++; }
            }
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your graphs first."; return null; }
            if (turn >= 6) { Message = "All six graphs are sorted already."; return null; }
            if (verdict.Index == 0) { Message = "Choose first what this graph is."; return null; }
            if (doneUp.Count < 9) { Message = "First sweep the upright laser over the whole graph."; return null; }
            int said = verdict.Index - 1;
            if (said != 2 && now.Bin != 2 && doneFlat.Count < 7) { Message = "To tell one-to-one from many-to-one, sweep with the flat laser too."; return null; }
            if (said != now.Bin)
            {
                Message = now.Bin == 2 ? "Look again. Can you stop the upright laser at a place where it meets the graph two times?" : said == 2 ? "The upright laser never meets this graph more than once. What does that tell you?" : now.Bin == 1 ? "Stop the flat laser at a height where it meets the graph more than once. What does that mean?" : "The flat laser never meets this graph more than once. What does that mean?";
                verdict.Index = 0; return null;
            }
            var row = new Cell[] { now.Text, mostUp, now.Tall ? (Cell)"all its points" : mostFlat, Bins[now.Bin] };
            string why = now.Bin == 2 ? "Right: one `x`-value has two `y`-values." : now.Bin == 1 ? "Right: it is a function, but some `y`-values come from more than one `x`-value." : "Right: each `x`-value has one `y`-value, and each `y`-value has one `x`-value.";
            flyTo = now.Bin; fly = 0; turn++; Resume(); Message = why + (turn < 6 ? " Here is the next graph." : " All six are sorted. Go to the questions."); return row;
        }

        // ---- the questions
        void Ask()
        {
            int m = One(2, 3), c = m == 2 ? Random.Next(1, 4) : Random.Next(4, 8), at = m * m - c; side = Sideways(1, 0, -c); circle = Ring(9);
            int p = One(1, 2, 3) * Side(), d = One(1, 2), q = -One(1, 2, 3), level = q + d * d; valley = Valley(1, p, q); string f = Parabola(1, p, q);
            void Beam(Card card, int which, double place) { Put(card); laser.Index = which; if (which == 0) x.Set(place); else y.Set(place); }

            Questions.Add(new Question
            {
                Concept = "What a function is", Marks = 1, Level = 1, Ask = "A relation is a function when",
                Options = new[] { "each `x`-value in the domain has exactly one `y`-value", "each `y`-value in the range has exactly one `x`-value", "its graph is one line without gaps", "each `x`-value has at least one `y`-value" },
                Why = "Each `x`-value may have only one `y`-value. Two `x`-values may share a `y`-value. The graph may have gaps, as a hyperbola does.",
                Slips = { new Slip { Option = 1, Code = "function-reversed", Help = "That is what makes a function one-to-one. A parabola is a function too." }, new Slip { Option = 2, Code = "function-no-gaps", Help = "A hyperbola has a gap, and it is a function." }, new Slip { Option = 3, Code = "function-at-least", Help = "Can one `x`-value have two `y`-values in a function?" } }
            });
            Questions.Add(new Question
            {
                Concept = "y-values for one x-value", Marks = 2, Level = 2, Ask = $"A relation is given by {side.Text}. The upright laser stands at `x = {at}`. Calculate the `y`-values where it meets the graph.",
                Reply = Hinted(Reply.Values($"y = {m} or y = -{m}"), "y = … or y = …"), Slips = { new Slip { Code = "squared-not-rooted", Typed = () => $"y = {m * m}", Help = "You found `y^2`. What is `y`?" } },
                Working = () => new[] { $"`{at} = y^2 - {c}`", $"`y^2 = {m * m}`", $"`y = {m}` or `y = -{m}`" },
                Show = Look($"This is the graph of the relation. Think where the laser must stand, and use the equation.", () => Beam(side, 0, -6)), Prove = Look($"At `x = {at}` the laser meets the graph at two points.", () => Beam(side, 0, at))
            });
            Questions.Add(new Question
            {
                Concept = "Why it is not a function", Marks = 1, Level = 1, Ask = $"Why is `y` not a function of `x` in {side.Text}?",
                Options = new[] { "One `x`-value can have two `y`-values.", "Two `x`-values can have the same `y`-value.", "The graph has no turning point.", "The equation starts with `x`, not with `y`." },
                Why = "An upright line can meet this graph two times, so one `x`-value has two `y`-values.",
                Slips = { new Slip { Option = 1, Code = "many-to-one-is-fine", Help = "A function may do that. Think of a parabola that opens up." }, new Slip { Option = 3, Code = "form-of-equation", Help = "`x = 2y` can be written as `y = 1/2 x`, and that is a function." } },
                Show = Look("Slide the upright laser over the graph.", () => Beam(side, 0, -6))
            });
            Questions.Add(new Question
            {
                Concept = "Which equations are functions", Marks = 3, Level = 2, Ask = "In which of these equations is `y` a function of `x`? Choose all of them.",
                Options = new[] { $"`y = {Parabola(-2, p, 3)}`", $"`y = {Hyperbola(5, p, 1)}`", $"`y = 3^x - {d}`", $"`x^2 + y^2 = {One(25, 36, 49)}`", $"`x = 3y^2 + {d}`" }, Rights = new[] { 0, 1, 2 },
                Why = "Where the equation says `y = …`, each `x` gives one `y`. In a circle, and where the equation has `y^2`, one `x` can give a positive and a negative `y`.",
                Slips = { new Slip { Option = 3, Code = "circle-function", Help = "Put `x = 0` into the equation of the circle. How many `y`-values do you find?" }, new Slip { Option = 4, Code = "y-squared-function", Help = "Look for `y^2`. Can `y` be positive and negative?" } }
            });
            Questions.Add(new Question
            {
                Concept = "x-values for one y-value", Marks = 2, Level = 2, Ask = $"`f(x) = {f}`. The flat laser is at `y = {level}`. Calculate the `x`-values where it meets the graph of `f`.",
                Reply = Reply.Values($"x = {p - d} or x = {p + d}"), Slips = { new Slip { Code = "sign-of-p", Typed = () => $"x = {-p - d} or x = {-p + d}", Help = "Check the sign when you move the number out of the bracket." } },
                Working = () => new[] { $"`{f} = {level}`", $"`({Moved(p)})^2 = {d * d}`", $"`{Moved(p)} = {d}` or `{Moved(p)} = -{d}`", $"`x = {p + d}` or `x = {p - d}`" },
                Show = Look("This is the graph of `f`. Where will the flat laser meet it?", () => Beam(valley, 1, -4)), Prove = Look("Two `x`-values have the same `y`-value, so `f` is many-to-one.", () => Beam(valley, 1, level))
            });
            Questions.Add(new Question
            {
                Concept = "Restrict the domain", Marks = 2, Level = 3, Ask = $"`f(x) = {f}` is many-to-one. We keep only the part with `x >= k`. What is the smallest value of `k` that makes `f` one-to-one?",
                Reply = Reply.Exact($"{p}"), Slips = { new Slip { Code = "sign-of-p", Typed = () => $"{-p}", Help = "For which `x` is the bracket equal to 0?" }, new Slip { Code = "y-of-turning-point", Typed = () => $"{q}", Help = "`k` is an `x`-value. You used the `y`-value of the turning point." } },
                Working = () => new[] { $"The turning point is `{Point(p, q)}`.", $"To the right of it `f` only increases, so each `y`-value comes once: `k = {p}`" },
                Show = Look("Move the flat laser. Which part of the graph must go?", () => Beam(valley, 1, level)), Prove = Look("Only the right half is left. The flat laser meets it once.", () => { Beam(valley, 1, level); cut = p; })
            });
            Questions.Add(new Question
            {
                Concept = "Show it with the laser", Marks = 2, Level = 1, Uses = new[] { "laser", "x", "y" }, Ask = $"Press Show me first, to load the graph of {circle.Text}. Then put the right laser at a place that proves that the graph is not a function.",
                Check = () => now != circle ? Verdict.Unread("Press Show me first, to load the circle.") : laser.Index == 1 ? Verdict.Wrong("wrong-laser", "The flat laser tests if a function is one-to-one. Which laser stands at one `x`-value?") : Meets().Length == 2 ? Verdict.Right() : Verdict.Wrong("laser-misses", "The upright laser is the right one. It must meet the graph at two points.", 0.5),
                Solve = () => Beam(circle, 0, 1), Why = "The upright laser stands at one `x`-value and meets the graph two times, so this `x` has two `y`-values.",
                Show = Look("Choose a laser and slide it to a good place. Then press Check.", () => Beam(circle, 1, -4))
            });
            Questions.Add(new Question
            {
                Concept = "One-to-one and the inverse", Marks = 1, Level = 2, Ask = "`f` is a function. When is the inverse of `f` also a function?",
                Options = new[] { "when no flat line meets the graph of `f` more than once", "when no upright line meets the graph of `f` more than once", "when the graph of `f` cuts both axes", "always, because `f` is a function" },
                Why = "The inverse swaps `x` and `y`. So each `y`-value of `f` must come from only one `x`-value: `f` must be one-to-one.",
                Slips = { new Slip { Option = 1, Code = "vertical-for-inverse", Help = "That is true for every function. The inverse swaps `x` and `y`." }, new Slip { Option = 3, Code = "inverse-always-function", Help = "Think of a parabola. Which `x`-values give `y = 4` in `y = x^2`?" } },
                Show = Look("Compare the two lasers on this many-to-one graph.", () => Beam(valley, 1, level))
            });
        }
    }
}
