using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A square cloth x by x loses a square corner b by b. One cut and one quarter turn make the rest into a rectangle (x + b)(x - b): the difference of two squares.
    /// In the third round there are two such cloths, so a common factor comes first. The questions practise the order: common factor, two squares, trinomial.
    /// </summary>
    public class CutTheSquare : MathsActivity
    {
        const string Cloth = "2F55B8", Strip = "C2410C", Corner = "94A3B8", InkK = "4ADE9C", InkA = "7DB4FF", InkB = "FBBF24";
        readonly (int b, int k)[] jobs = new (int, int)[3]; (int b, int k) now; int round, stage; double cut, turn; bool guest, told; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider x, plus, minus, front; Plane plane; Outline big, strip, corner, big2, strip2, frame; Name wide, high, small, left; int c1, c2, c3, d, f, r1, r2, q, n;

        public override string Id => "cut-the-square";
        public override string Title => "Cut a square from a square";
        public override string Topic => Grade9Maths.Expressions;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Cut and turn a piece of cloth to see why `x^2 - 9 = (x + 3)(x - 3)`, and factorise in a fixed order until nothing is left to factorise.";
        public override string[] Method => new[]
        {
            "A square cloth has sides of `x`. A square corner is cut out of it, so the area that is left is `x^2` minus the area of the corner.",
            "Make the two cuts. Then the strip turns, and the cloth is a rectangle.",
            "Set the two sides of the red frame so that it fits around the rectangle. Its sides are the factors.",
            "Change `x`. The frame must still fit. Record each cloth.",
            "In the third round there are two equal cloths. What comes in front of the brackets?"
        };
        public override string Model => "The cloth does not stretch, and a cut takes no cloth away. In a real workshop the tailor adds a little cloth for the seam. In the questions the drawing is not to scale.";
        public override string[] DataSheet => new[] { "To factorise is to write an expression as a product.", "First look for a common factor in ALL the terms.", "`a^2 - b^2 = (a + b)(a - b)`", "Then look at every factor again. Can it be factorised once more?" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AlgebraSewing"; plane = new Plane(Scene, -1, 16, -1, 11) { Axes = false, Grid = false, Numbers = false, Board = null };
            Outline Piece(string colour) { var o = plane.Polygon("0F172A", colour); o.Alpha = 1; o.Pixels = 2; return o; } big2 = Piece("93A9DC"); strip2 = Piece("E8A27E"); big2.Pixels = strip2.Pixels = 0.01; corner = Piece(Corner); big = Piece(Cloth); strip = Piece(Strip); frame = plane.Line("DC2626"); frame.Closed = true; frame.Pixels = 5;
            wide = plane.Name("", 0, 0, 270, "1D4ED8"); high = plane.Name("", 0, 0, 180, "1D4ED8"); small = plane.Name("", 0, 0); small.Middle = true; left = plane.Name("", 0, 0, 0, "B45309"); foreach (var s in new[] { wide, high, small, left }) s.Pixels = 17;
            x = Slider("x", "Length of `x` in the scene", 7, 10, 0.5, 8, "", () => Look()); plus = Slider("plus", "Long side: `x` +", 0, 9, 1, 0, "", () => Look()); minus = Slider("minus", "Short side: `x` −", 0, 6, 1, 0, "", () => Look()); front = Slider("front", "Number in front", 1, 5, 1, 1, "", () => Look());
            x.Visible = () => !guest; plus.Visible = minus.Visible = () => !guest && stage == 2; front.Visible = () => !guest && stage == 2 && now.k > 1;
            Button("corner", "Cut out the corner", () => { stage = 1; Look(); }, true).Visible = () => !guest && stage == 0; Button("strip", "Cut off the strip and turn it", () => { stage = 2; Look(); }, true).Visible = () => !guest && stage == 1;
            Button("next", "Next cloth", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to my cloths", Lay, true).Visible = () => guest;
            Read("Area", () => $"`{Area}`"); Read("Factors", () => guest ? told ? $"`{Right}`" : "?" : stage < 2 ? "?" : Fits ? $"`{Right}`" : "?");
            Formula = () => guest ? $"`{Area} = {(told ? Right : "?")}`" : stage < 2 ? $"`{Area} = ?`" : $"`{Area} {(Fits ? "=" : "!=")} {(now.k > 1 && front.Value > 1 ? $"col({InkK} ; {front.Value})" : "")}col({InkA} ; ({Sum((1, "x"), ((int)plus.Value, ""))}))col({InkB} ; ({Sum((1, "x"), (-(int)minus.Value, ""))}))`";
            Table.Columns = new[] { new Column("Area"), new Column("Long side"), new Column("Short side"), new Column("Factors") }; Lay(); Ask();
        }

        void Choose()
        {
            int R(int a, int b) => Random.Next(a, b + 1); var b3 = new[] { 2, 3, 4, 5 }.OrderBy(_ => Random.Next()).ToArray(); jobs[0] = (b3[0], 1); jobs[1] = (b3[1], 1); jobs[2] = (b3[2], 2);
            c1 = R(2, 6); do { c2 = R(2, 5); c3 = R(2, 9); } while (c2 == c3 || Gcd(c2, c3) > 1); d = R(6, 11); f = new[] { 2, 3, 5 }[R(0, 2)]; do { r1 = R(2, 6); r2 = -R(2, 7); } while (r1 + r2 == 0); q = R(3, 9); n = 10 * R(3, 9);
            do e = R(3, 9); while (e == d); g = R(2, 4);
        }
        int e, g;
        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

        string Area => Poly("x", now.k, 0, -now.k * now.b * now.b); string Right => $"{(now.k > 1 ? $"{now.k}" : "")}(x + {now.b})(x - {now.b})";
        bool Frame => plus.Value == now.b && minus.Value == now.b; bool Fits => Frame && front.Value == now.k;
        string Task => $"{(now.k > 1 ? "Two equal cloths lie on each other. Each one" : "The cloth")} is `x` by `x`, and a corner of {now.b} by {now.b} must go. The area that stays is `{Area}`.";
        string Ready => round == 2 ? "All three cloths are done. Go to the questions." : "This cloth is done. Press Next cloth.";
        void Lay() { guest = told = false; now = jobs[round]; bool done = kept.Contains(round); stage = done ? 2 : 0; cut = turn = done ? 1 : 0; plus.Value = minus.Value = done ? now.b : 0; front.Value = done ? now.k : 1; Message = done ? Ready : Task; }
        void Look()
        {
            if (guest) return; Message = kept.Contains(round) ? Ready : stage == 0 ? Task : stage == 1 ? "The area is now right, but the shape is not a rectangle. Cut off the strip at the top, and turn it." : Fits ? "The frame fits. Change `x`: it still fits. Record this cloth." : Frame ? "The frame fits around each cloth. How many cloths are there? Set the number in front." : "Now the cloth is a rectangle. Set the red frame so that it fits around it.";
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your cloths first."; return null; } if (kept.Contains(round)) { Message = Ready; return null; }
            if (stage < 2) { Message = "First make the two cuts."; return null; }
            if (!Frame) { Message = plus.Value != now.b ? $"Look at the long side. The turned strip is {now.b} wide. By how much is the side longer than `x`?" : $"Look at the short side. The corner took {now.b} away from `x`."; return null; } if (!Fits) { Look(); return null; }
            kept.Add(round); Message = Ready; return new Cell[] { $"`{Area}`", $"`x + {now.b}`", $"`x - {now.b}`", $"`{Right}`" };
        }

        protected override void Tick(double dt)
        {
            double Go(double v, bool on) => on ? Math.Min(1, v + dt / 0.9) : Math.Max(0, v - dt / 0.9); cut = Go(cut, stage >= 1); turn = Go(turn, stage >= 2); double X = guest ? 8 : x.Value, b = guest ? 3 : now.b, t = turn * turn * (3 - 2 * turn), u = cut * cut * (3 - 2 * cut);
            plane.Window(-1.6, 10 + 5 + 0.6, -1.4, 10.9); plane.Fill(70, 60, 8); double y0 = (10 - X) / 2 * 0.6;
            (double, double)[] Box(double cx, double cy, double w, double h, double a, double dx = 0) { double c = Math.Cos(a), s = Math.Sin(a); (double, double) P(double p, double r) => (cx + dx + p * c - r * s, cy - dx + y0 + p * s + r * c); return new[] { P(-w / 2, -h / 2), P(w / 2, -h / 2), P(w / 2, h / 2), P(-w / 2, h / 2) }; }
            // the strip on top is (x - b) by b. It turns by 90° and stands at the right of the rest.
            double fx = (X - b) / 2, fy = X - b / 2, tx = X + b / 2, ty = (X - b) / 2, cx = fx + (tx - fx) * t, cy = fy + (ty - fy) * t + Math.Sin(Math.PI * t) * 1.2, a = -Math.PI / 2 * t; bool two = now.k > 1;
            big.Points = Box(X / 2, (X - b) / 2, X, X - b, 0); strip.Points = Box(cx, cy, X - b, b, a); big2.Visible = strip2.Visible = two; big2.Points = Box(X / 2, (X - b) / 2, X, X - b, 0, 0.32); strip2.Points = Box(cx, cy, X - b, b, a, 0.32);
            strip.Inside = stage == 2 || turn > 0 ? Strip : Cloth; corner.Visible = cut < 1; corner.Points = Box(X - b / 2 + u * 5, X - b / 2 + u * 1.5, b, b, -u * 1.2); corner.Alpha = 1 - u * 0.9;
            bool set = stage == 2 && turn == 1 && !guest; frame.Visible = set; double fw = X + plus.Value, fh = Math.Max(0.5, X - minus.Value); frame.Points = Box(fw / 2, fh / 2, fw, fh, 0); frame.Colour = Frame ? "047857" : "DC2626";
            bool done = turn == 1; string letter = guest && !told ? "?" : $"{now.b}"; wide.Text = done ? $"`x + {letter}`" : "`x`"; wide.To(done ? (X + b) / 2 : X / 2, y0 - (two ? 0.32 : 0)); high.Text = done ? $"`x - {letter}`" : "`x`"; high.To(0, y0 + (done ? (X - b) / 2 : X / 2)); wide.Visible = high.Visible = turn == 0 || done; if (set && !Frame) { wide.Text = Sum((1, "x"), ((int)plus.Value, "")); wide.Text = "`" + wide.Text + "`"; wide.To(fw / 2, y0 - (two ? 0.32 : 0)); high.Text = $"`{Sum((1, "x"), (-(int)minus.Value, ""))}`"; high.To(0, y0 + fh / 2); }
            small.Visible = cut < 0.05; small.Text = guest ? $"`{now.b * now.b}`" : $"{now.b * now.b}"; small.To(X - b / 2, y0 + X - b / 2); left.Visible = turn == 0; left.Text = guest ? "`?`" : $"`{now.b}`"; left.To(X, y0 + X - b / 2);
        }

        // ---- the questions
        Action See(int b, int k, string say, bool show = false) => () => { guest = true; told = show; now = (b, k); stage = show ? 2 : 0; cut = turn = 0; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The first step of factorising", Marks = 1, Level = 1, Ask = "You must factorise an expression fully. What do you ALWAYS look for first?", Options = new[] { "A common factor in all the terms", "Two squares with a minus sign between them", "Two numbers with the right sum and product", "The value of `x`" },
                Why = "Take the common factor out first. Then the numbers that stay are smaller, and you can see if there are two squares or a trinomial.", Slips = { new Slip { Option = 3, Code = "solved-not-factorised", Help = "There is no = sign, so there is nothing to solve. To factorise is to write a product." } }
            });
            string one = Poly("x", c1 * c2, -c1 * c3, 0);
            Questions.Add(new Question
            {
                Concept = "Factorise with a common factor", Marks = 2, Level = 2, Ask = $"Factorise fully: `{one}`", Reply = Reply.Expression($"{c1}x({Sum((c2, "x"), (-c3, ""))})", Form.Full),
                Slips = { new Slip { Code = "inside-not-divided", Typed = () => $"{c1}x({Sum((c2, "x"), (-c1 * c3, ""))})", Help = "Divide BOTH terms by the common factor. Multiply out to test your answer." } }, Working = () => new[] { $"The common factor of both terms is `{c1}x`.", $"`= {c1}x({Sum((c2, "x"), (-c3, ""))})`" }
            });
            Questions.Add(new Question
            {
                Concept = "Difference of two squares", Marks = 2, Level = 2, Ask = $"Factorise: `x^2 - {d * d}`", Reply = Reply.Expression($"(x + {d})(x - {d})", Form.Full),
                Slips = { new Slip { Code = "square-of-a-bracket", Typed = () => $"(x - {d})^2", Help = $"Multiply out (x − {d})². It has a middle term, and your expression has none." }, new Slip { Code = "half-not-root", Typed = () => $"(x + {d * d})(x - 1)", Help = "Which number times itself gives the last term?" } },
                Working = () => new[] { $"`= x^2 - {d}^2`", $"`= (x + {d})(x - {d})`" }, Show = See(d, 1, $"The corner has an area of {d * d}. How long is its side?"), Prove = See(d, 1, "Two cuts and one turn: the long side and the short side are the factors.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Factorise fully: common factor and two squares", Marks = 3, Level = 3, Ask = $"Factorise fully: `{Poly("x", g, 0, -g * e * e)}`", Reply = Reply.Expression($"{g}(x + {e})(x - {e})", Form.Full),
                Slips = { new Slip { Code = "common-factor-lost", Typed = () => $"(x + {e})(x - {e})", Help = $"Where is the {g}? You may not divide it away, because there is no = sign." }, new Slip { Code = "square-of-a-bracket", Typed = () => $"{g}(x - {e})^2", Help = "There is no middle term, so it is not the square of a bracket." } },
                Working = () => new[] { $"`= {g}(x^2 - {e * e})`", $"`= {g}(x + {e})(x - {e})`" }, Show = See(e, g, $"There are {g} equal cloths, one on top of the other. What is the area of one of them?"), Prove = See(e, g, $"{g} cloths, and each one has the sides `x + {e}` and `x - {e}`.", true)
            });
            string tri = Poly("x", f, f * (r1 + r2), f * r1 * r2), inner = Poly("x", 1, r1 + r2, r1 * r2);
            Questions.Add(new Question
            {
                Concept = "Factorise fully: common factor and trinomial", Marks = 3, Level = 3, Ask = $"Factorise fully: `{tri}`", Reply = Reply.Expression($"{f}({Sum((1, "x"), (r1, ""))})({Sum((1, "x"), (r2, ""))})", Form.Full),
                Slips = { new Slip { Code = "signs-swapped", Typed = () => $"{f}({Sum((1, "x"), (-r1, ""))})({Sum((1, "x"), (-r2, ""))})", Help = "The product is right. Check the sum of your two numbers, with their signs." }, new Slip { Code = "common-factor-lost", Typed = () => $"({Sum((1, "x"), (r1, ""))})({Sum((1, "x"), (r2, ""))})", Help = $"Where is the {f}? It must stay in front." } },
                Working = () => new[] { $"`= {f}({inner})`", $"Two numbers with the product `{r1 * r2}` and the sum `{r1 + r2}`: `{r1}` and `{r2}`", $"`= {f}({Sum((1, "x"), (r1, ""))})({Sum((1, "x"), (r2, ""))})`" }
            });
            Questions.Add(new Question
            {
                Concept = "Simplify an algebraic fraction", Marks = 3, Level = 3, Ask = $"Simplify: `(x^2 - {q * q})/(x^2 + {q}x)`. (`x != 0` and `x != -{q}`)", Reply = Reply.Expression($"(x - {q})/x", Form.Simplest),
                Slips = { new Slip { Code = "cancelled-terms", Typed = () => $"-{q}/x", Help = "You may divide only by a FACTOR of the whole top and the whole bottom, and x² is a term. Factorise first." }, new Slip { Code = "cancelled-terms", Typed = () => $"-{q}", Help = "You may divide only by a FACTOR of the whole top and the whole bottom. Factorise first." }, new Slip { Code = "upside-down", Typed = () => $"x/(x - {q})", Help = "Which part was on top?" } },
                Working = () => new[] { $"`= ((x + {q})(x - {q}))/(x(x + {q}))`", $"`= (x - {q})/x`" }
            });
            Questions.Add(new Question
            {
                Concept = "Two squares without a calculator", Marks = 2, Level = 4, Ask = $"Calculate `{n + 1}^2 - {n - 1}^2` without a calculator.", Reply = Reply.Exact($"{4 * n}"), Slips = { new Slip { Code = "subtracted-first", Typed = () => "4", Help = "(a − b)² is not the same as a² − b². Use (a + b)(a − b)." }, new Slip { Code = "only-the-sum", Typed = () => $"{2 * n}", Help = "That is a + b. Multiply it by a − b." } },
                Working = () => new[] { $"`= ({n + 1} + {n - 1})({n + 1} - {n - 1})`", $"`= {2 * n} * 2 = {4 * n}`" }
            });
        }
    }
}
