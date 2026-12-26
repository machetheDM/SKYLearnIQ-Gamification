using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A real mirror stands on the line y = x. The learner puts the image of each point by hand, and then the sheet with the
    /// graph turns over the mirror and lands on the inverse. The parabola needs a restricted domain. 1 unit is 1 on the axes.
    /// </summary>
    public class MirrorInverse : FunctionsActivity
    {
        const string Violet = "7C3AED"; const double Half = 5;
        static readonly string[] Keeps = { "All of it", "The part with x ≥ 0", "The part with x ≤ 0" }, Inks = { "DC2626", "0369A1", "047857" };

        /// <summary>A function with its inverse. F and Inv are the graphs, and the texts are how a person writes them.</summary>
        class Pair { public string Text, Swap, Inverse, Domain = "x elem RR", Range = "y elem RR", InvDomain = "x elem RR", InvRange = "y elem RR", Lines = "none"; public Func<double, double> F; public Func<double, double>[] Inv; public (double x, double y)[] P = new (double, double)[0]; public double From = double.NegativeInfinity, To = double.PositiveInfinity; public double A; public bool Square; }

        Pair[] rounds; Pair now; int turn, which; readonly bool[] kept = new bool[3]; readonly (double x, double y)[] put = new (double, double)[3]; double angle, sweep = double.NaN; bool shown, own = true;
        Plane plane; Curve f; readonly Curve[] inverse = new Curve[2]; Outline line, upright; readonly Outline[] ties = new Outline[3]; readonly Spot[] points = new Spot[3], images = new Spot[3], twice = new Spot[2]; readonly Handle[] grips = new Handle[3]; Prop mirror; Name word; Shape sheet, copy; string sheetKey = ""; LabChoice pick, keep; LabSlider ix, iy;

        public override string Id => "mirror-inverse";
        public override string Title => "The mirror on y = x";
        public override string Aim => "Reflect a line, a parabola and an exponential graph in the mirror `y = x`, and find out what an inverse is.";
        public override string[] Method => new[]
        {
            "Three points lie on the graph of `f`. Drag each grip to the place where the mirror shows that point.",
            "Compare the coordinates of a point and its image. What does the mirror do to `x` and `y`?",
            "When all three are right, turn the sheet over the mirror. The new graph is the inverse.",
            "For the parabola, decide which part of the graph to keep, so that the inverse is a function too.",
            "Record all three functions, and then answer the questions."
        };
        public override string Model => "A real mirror shows the image behind the glass. Here the graph lands on the same wall, so that you can read the numbers.";
        public override string[] DataSheet => new[] { "The inverse of `y = f(x)` is `x = f(y)`: swap `x` and `y`, and make `y` the subject.", "`f^-1(x)` is the inverse. It is not `1/(f(x))`." };

        bool Right(int i) => i < now.P.Length && put[i].x == now.P[i].y && put[i].y == now.P[i].x;
        bool All => Enumerable.Range(0, 3).All(Right);
        bool Whole => now.Square && keep.Index == 0 && own;
        double From => now.Square && own && keep.Index == 1 ? 0 : now.From;
        double To => now.Square && own && keep.Index == 2 ? 0 : now.To;

        protected override void Build()
        {
            Scene.Room = "FunctionsStudio"; mirror = Scene.Add("FunctionsMirror", 0, 0, 0); mirror.Turn = new V3(0, 0, 45); mirror.Scale = 0.85;
            plane = new Plane(Scene, -7, 7, -5, 5) { StepX = 1, StepY = 1, BoardAlpha = 0.86 };
            line = plane.Line(Slate, (-5, -5), (5, 5)); line.Dashed = true; line.Pixels = 2;
            f = plane.Curve(LineP, x => now.F(x)); f.Pixels = 4.5; for (int i = 0; i < 2; i++) { int k = i; inverse[i] = plane.Curve(LineA, x => k < now.Inv.Length ? now.Inv[k](x) : double.NaN); inverse[i].Pixels = 4.5; }
            word = plane.Name("mirror `y = x`", -3.4, -3.4, -45, Slate); upright = plane.Line(Wait); upright.Pixels = 2.5; upright.To((0, -5), (0, 5)); for (int i = 0; i < 2; i++) twice[i] = plane.Spot(Wait, 1000, 1000);
            for (int i = 0; i < 3; i++) { int k = i; string n = "PQR"[i].ToString(); ties[i] = plane.Line(Inks[i], (0, 0), (0, 0)); ties[i].Dashed = true; ties[i].Pixels = 1.6; points[i] = plane.Spot(Inks[i], 0, 0, n, 130); images[i] = plane.Spot(Inks[i], 1000, 1000, n + "'", -50); grips[i] = plane.Grip("grip" + n, "image of " + n, 0, 0, (x, y) => Put(k, x, y), 0.5, Inks[i]); }
            sheet = Scene.Shape("93C5FD", 0.3, true); copy = Scene.Shape(LineP, 1, true); sheet.Visible = copy.Visible = false;

            pick = Choice("pick", "Point to reflect", new[] { "P", "Q", "R" }, () => { which = pick.Index; Follow(); }); pick.Visible = () => own && !All;
            ix = Slider("ix", "`x` of the image", -7, 7, 0.5, 0, "", () => Put(which, ix.Value, put[which].y)); iy = Slider("iy", "`y` of the image", -5, 5, 0.5, 0, "", () => Put(which, put[which].x, iy.Value)); ix.Visible = iy.Visible = () => own && !All;
            Button("turn", "Turn the sheet over the mirror", () => { angle = 0.001; Message = "Watch the sheet. Every point swaps its two numbers."; }, true).Visible = () => own ? All : shown;
            keep = Choice("keep", "Which part of the parabola do you keep?", Keeps); keep.Changed = () => Message = keep.Index == 0 ? "With all of the parabola, one `x` of the inverse has two `y`-values." : $"Now `f` is one-to-one, so the inverse is a function: `f^-1(x) = {Now(now)}`. Record it."; keep.Visible = () => own && now.Square && All;
            Button("next", "Next function", () => { turn++; Resume(); }, true).Visible = () => own && kept[turn] && turn < 2;
            BackButton("Back to my mirror");

            Formula = () => shown || own && All && !Whole ? $"`f^-1(x) = {Now(now)}`" : $"`f(x) = {now.Text}`";
            Read("Swap x and y", () => own ? All ? $"`x = {now.Swap}`" : "?" : shown ? $"`x = {now.Swap}`" : "–"); Read("Images in place", () => own ? $"{Enumerable.Range(0, 3).Count(Right)} of 3" : "–");
            Table.Columns = new[] { new Column("`f(x)`"), new Column("`f^-1(x)`"), new Column("`f`: domain and range"), new Column("`f^-1`: domain and range"), new Column("Asymptotes: `f`, `f^-1`") }; Table.Needed = 3; Table.MaxRows = 3;
            Deal(); now = rounds[0]; Ask(); Resume();
        }

        string Now(Pair p) => p.Square && own ? (keep.Index == 2 ? "-" : "") + p.Inverse : p.Inverse;

        // ---- the functions
        static Pair Line(Fraction m, Fraction c, params int[] at)
        { Fraction n = new Fraction(1) / m, d = -c / m; return new Pair { Text = Straight(m, c), Swap = Straight(m, c).Replace("x", "y"), Inverse = Straight(n, d), F = x => m.Value * x + c.Value, Inv = new Func<double, double>[] { x => n.Value * x + d.Value }, P = at.Select(x => ((double)x, m.Value * x + c.Value)).ToArray() }; }
        /// <summary>ax². Half is 1 or −1 for the part that is kept, or 0 for all of it.</summary>
        static Pair Bowl(Fraction a, int half, params double[] at)
        {
            Func<double, double> root = x => x / a.Value < 0 ? double.NaN : Math.Sqrt(x / a.Value); string in1 = a == 1 ? "x" : a == -1 ? "-x" : a.IsWhole ? (a.Top < 0 ? "-" : "") + $"x/{Math.Abs(a.Top)}" : $"{Sum((new Fraction(1) / a, "x"))}", r = a.Top > 0 ? "y >= 0" : "y <= 0";
            var both = new Func<double, double>[] { root, x => -root(x) };
            return new Pair { Square = true, A = a.Value, Text = Sum((a, "x^2")), Swap = Sum((a, "y^2")), Inverse = (half < 0 ? "-" : "") + $"sqrt({in1})", F = x => a.Value * x * x, Inv = half == 0 ? both : new[] { half > 0 ? both[0] : both[1] }, From = half > 0 ? 0 : double.NegativeInfinity, To = half < 0 ? 0 : double.PositiveInfinity, Range = r, InvDomain = r.Replace("y", "x"), P = at.Select(x => (x, a.Value * x * x)).ToArray() };
        }
        static Pair Power(Fraction b, params int[] at) => new Pair { Text = Exponential(1, b, 0, 0), Swap = Exponential(1, b, 0, 0).Replace("x", "y"), Inverse = b.IsWhole ? $"log_{b} x" : $"log_({b}) x", F = x => Math.Pow(b.Value, x), Inv = new Func<double, double>[] { x => x <= 0 ? double.NaN : Math.Log(x) / Math.Log(b.Value) }, Range = "y > 0", InvDomain = "x > 0", Lines = "`y = 0`, `x = 0`", P = at.Select(x => ((double)x, Math.Pow(b.Value, x))).ToArray() };

        void Deal() => rounds = new[]
        {
            One(Line(2, -3, 0, 1, 4), Line(2, 3, -4, -1, 1), Line(3, -2, -1, 0, 2), Line(-2, 1, -2, 0, 3), Line(new Fraction(1, 2), 2, -4, -2, 2)),
            One(Bowl(1, 0, 0, 1, 2), Bowl(-1, 0, 0, 1, 2), Bowl(new Fraction(1, 2), 0, 1, 2, 3), Bowl(new Fraction(-1, 2), 0, 1, 2, 3)),
            One(Power(2, 0, 1, 2), Power(new Fraction(1, 2), 0, -1, -2))
        };

        // ---- the learner's work
        void Follow() { ix.Value = put[which].x; iy.Value = put[which].y; }
        void Put(int i, double x, double y)
        {
            if (!own || Right(i) && All) return; put[i] = (x, y); which = i; pick.Index = i; Follow(); var p = now.P[i]; string n = "PQR"[i].ToString();
            Message = All ? (now.Square ? "All three images are right. Turn the sheet over, and look at the new graph with the orange line. Is it a function?" : "All three images are right. Turn the sheet over the mirror, and then record.")
                : Right(i) ? $"Right. `{n}{Point(p.x, p.y)}` and its image are equally far from the mirror. Now the next point." : x == p.x && y == p.y ? "That is the point itself. Where does the mirror show it?" : $"The image of {n} must be straight across the mirror, and equally far from it.";
        }

        protected override void Clear() { own = false; shown = false; angle = 0; sweep = double.NaN; for (int i = 0; i < 3; i++) put[i] = (1000, 1000); }
        protected override void Resume()
        {
            own = true; shown = false; angle = 0; now = rounds[turn]; keep.Index = 0; sweep = double.NaN; which = 0; pick.Index = 0;
            if (kept[turn]) { for (int i = 0; i < 3; i++) put[i] = (now.P[i].y, now.P[i].x); if (now.Square) keep.Index = 1; }
            else { double down = now.P.Any(p => p.y >= 5 || p.x < -3) || now.A < 0 ? 4.5 : -4.5; for (int i = 0; i < 3; i++) put[i] = (4.5 + i, down); }
            Follow(); Message = kept.All(k => k) ? "All three functions are recorded. Answer the questions." : $"Function {turn + 1} of 3: `f(x) = {now.Text}`. Drag the grips to the images of P, Q and R in the mirror.";
        }

        protected override void Tick(double dt)
        {
            plane.Fill(70, 64); bool roomy = Scene.ScreenHigh > 450; double from = From, to = To;
            if (angle > 0 && angle < 180) angle = Math.Min(180, angle + dt * 60);
            if (angle > 0 && angle < 180) { double lean = Math.Sin(angle * Math.PI / 180); Scene.Yaw = -26 * lean; Scene.Pitch = 16 * lean; }       // walk around a little, to see the sheet leave the wall
            word.Visible = roomy && own && !kept[turn];
            f.From = from; f.To = to;
            bool done = own ? All && (angle >= 180 || kept[turn] || now.Square && keep.Index > 0) : shown; for (int i = 0; i < 2; i++) { inverse[i].Visible = done && (angle <= 0 || angle >= 180); inverse[i].From = double.NegativeInfinity; }
            if (now.Square && own && keep.Index > 0) inverse[keep.Index == 1 ? 1 : 0].Visible = false;
            // a line that shows two y-values, while the learner keeps the whole parabola
            bool two = done && now.Square && now.Inv.Length == 2 && (!own || keep.Index == 0) || !double.IsNaN(sweep); double at = !double.IsNaN(sweep) ? sweep : 2 * Math.Sign(now.A == 0 ? 1 : now.A); upright.Visible = two; if (two) upright.To((at, -5), (at, 5));
            for (int i = 0; i < 2; i++) { double y = two && i < now.Inv.Length ? now.Inv[i](at) : double.NaN; if (inverse[i].Visible && !double.IsNaN(y)) twice[i].To(at, y); else Away(twice[i]); }
            for (int i = 0; i < 3; i++)
            {
                bool any = i < now.P.Length; string n = "PQR"[i].ToString(); var p = any ? now.P[i] : (1000, 1000); bool right = any && Right(i);
                points[i].To(p.Item1, p.Item2); points[i].Name.Visible = any; points[i].Name.Text = roomy || i == which || !own ? $"`{n}{Point(p.Item1, p.Item2)}`" : n;
                bool image = right || !own && any && shown; if (image) images[i].To(p.Item2, p.Item1); else Away(images[i]); images[i].Name.Visible = image && !(p.Item1 == p.Item2); images[i].Name.Text = roomy || i == which || !own ? $"`{n}'{Point(p.Item2, p.Item1)}`" : $"`{n}'`";
                ties[i].Visible = image && p.Item1 != p.Item2 && plane.Inside(p.Item1, p.Item2) && plane.Inside(p.Item2, p.Item1); if (ties[i].Visible) ties[i].To(p, (p.Item2, p.Item1));
                grips[i].Visible = own && any && !(All && right); grips[i].Colour = right ? Good : Inks[i]; if (own) plane.Put(grips[i], put[i].x, put[i].y);
            }
            Turning(from, to);
        }

        /// <summary>The sheet turns about the line y = x. A point keeps its distance along the mirror and swings around it.</summary>
        void Turning(double from, double to)
        {
            bool on = angle > 0 && angle < 180; sheet.Visible = copy.Visible = on; if (!on) return;
            string key = $"{angle:0.0}{from}{to}{now.Text}{Scene.Pixel:0.0000}"; if (key == sheetKey) return; sheetKey = key; double c = Math.Cos(angle * Math.PI / 180), s = Math.Sin(angle * Math.PI / 180);
            V3 At(double x, double y) { double u = (x + y) / 2, w = (x - y) / 2 * c; return plane.At(u + w, u - w, 5) + plane.Face * (Math.Abs(x - y) / Math.Sqrt(2) * s); }
            sheet.Set(new[] { At(-Half, -Half), At(-Half, Half), At(Half, Half), At(Half, -Half) }, new[] { 0, 1, 2, 0, 2, 3 });
            var runs = new List<IList<V3>>(); var run = new List<V3>();
            for (int i = 0; i <= 160; i++) { double x = -Half + 2 * Half * i / 160, y = x < from - 1e-9 || x > to + 1e-9 ? double.NaN : now.F(x); if (!double.IsNaN(y) && Math.Abs(y) <= Half) run.Add(At(x, y)); else if (run.Count > 0) { runs.Add(run); run = new List<V3>(); } }
            runs.Add(run); copy.Tubes(runs, 2.4 * Scene.Pixel, 6); copy.Colour = Mix(LineP, LineA, angle / 180);
        }

        protected override Cell[] Measure()
        {
            if (!own) { Message = "Go back to your mirror first."; return null; }
            if (kept[turn]) { Message = "This function is recorded already."; return null; }
            if (!All) { Message = "First put all three images in the right places."; return null; }
            if (Whole) { Message = "The inverse is not a function yet. Choose which part of the parabola you keep."; return null; }
            kept[turn] = true; string dom = now.Square ? keep.Index == 1 ? "x >= 0" : "x <= 0" : now.Domain, ran = now.Range, back = now.Square ? dom.Replace("x", "y") : now.InvRange;
            Message = turn < 2 ? "Recorded. Compare the domain of `f` with the range of `f^-1`. Then go to the next function." : "All three are recorded. Compare domains, ranges and asymptotes in the table, and answer the questions.";
            return new Cell[] { $"`{now.Text}`", $"`{Now(now)}`", $"`{dom}`, `{ran}`", $"`{now.InvDomain}`, `{back}`", now.Lines };
        }

        // ---- the questions
        Action Pose(Pair p, bool inverseToo, string say, double beam = double.NaN) => Look(say, () => { now = p; shown = inverseToo; sweep = beam; });

        void Ask()
        {
            int px = One(1, 2, 3, 4) * Side(), py = One(5, 6, 7, 8) * Side(); var easy = Line(2, 2, 0); var nearby = Line(2, new Fraction(1, 2));
            Questions.Add(new Question
            {
                Concept = "Image of a point", Marks = 1, Level = 1, Ask = $"`A({px} ; {py})` lies on the graph of `f`. Write down the coordinates of the image of A on the graph of `f^-1`.",
                Reply = Reply.Point($"({py} ; {px})"), Slips = { new Slip { Code = "sign-change", Typed = () => $"({-px} ; {py})", Help = "That is a reflection in the `y`-axis. The mirror `y = x` does something else." }, new Slip { Code = "point-itself", Typed = () => $"({px} ; {py})", Help = "That is A itself. Which two numbers change places?" } },
                Working = () => new[] { "The inverse swaps `x` and `y`.", $"`A'({py} ; {px})`" }, Show = Pose(easy, true, "Look at P and its image. What happened to the two numbers?")
            });
            int m = One(2, 3, 4) * Side(), c = One(2, 4, 6, 3, 5, 8) * Side(); var straight = Line(m, c, 0); string g = Straight(m, c);
            Questions.Add(new Question
            {
                Concept = "Inverse of a line", Marks = 2, Level = 2, Ask = $"`f(x) = {g}`. Determine the equation of `f^-1` in the form `y = …`",
                Reply = Reply.Equation($"y = {straight.Inverse}", "y"), Slips = { new Slip { Code = "reciprocal", Typed = () => $"y = 1/({g})", Help = "That is `1/(f(x))`. For the inverse, swap `x` and `y` first." }, new Slip { Code = "only-gradient", Typed = () => $"y = 1/{(m < 0 ? $"({m})" : $"{m}")}x {(c < 0 ? "-" : "+")} {Math.Abs(c)}", Help = "Your gradient is right. When you make `y` the subject, divide every term." } },
                Working = () => new[] { $"Swap `x` and `y`: `x = {straight.Swap}`", $"`{Straight(1, -c)} = {m}y`", $"`y = {straight.Inverse}`" },
                Show = Pose(new Pair { Text = g, Swap = "", Inverse = "", F = straight.F, Inv = straight.Inv }, false, "This is the graph of `f`. Which equation do you get when you swap `x` and `y`?"), Prove = Pose(straight, true, "The red graph is the inverse. It is the image of the blue one in the mirror.")
            });
            int k = One(2, 3, 4), h = One(1, 2, 4, 5, 7) * Side(), at = One(2, 3, 5) * Side(), value = k * at + h; while (value == 0 || value == at || k * value + h == 0) { h = One(1, 2, 4, 5, 7) * Side(); value = k * at + h; }
            Questions.Add(new Question
            {
                Concept = "The meaning of f⁻¹", Marks = 2, Level = 2, Ask = $"`f(x) = {Straight(k, h)}`. Calculate `f^-1({value})`.",
                Reply = Reply.Exact($"{at}"), Slips = { new Slip { Code = "reciprocal", Typed = () => $"{new Fraction(1, k * value + h)}", Help = $"You calculated `1/(f({value}))`. The −1 is not an exponent here. Which `x` gives `f(x) = {value}`?" }, new Slip { Code = "used-f", Typed = () => $"{k * value + h}", Help = $"That is `f({value})`. The inverse goes the other way: which `x` gives `f(x) = {value}`?" } },
                Working = () => new[] { $"`f^-1({value})` is the `x` with `f(x) = {value}`", $"`{Straight(k, h)} = {value}`", $"`x = {at}`, so `f^-1({value}) = {at}`" }
            });
            Questions.Add(new Question
            {
                Concept = "f⁻¹ is not 1/f", Marks = 1, Level = 1, Ask = $"Sipho says that `f^-1({value})` means `1/(f({value}))`. Test it with the same function, `f(x) = {Straight(k, h)}`. Calculate `1/(f({value}))`.",
                Reply = Reply.Exact(new Fraction(1, k * value + h)), Slips = { new Slip { Code = "inverse-for-reciprocal", Typed = () => $"{at}", Help = $"That is `f^-1({value})`. Here you first calculate `f({value})`, and then 1 divided by it." }, new Slip { Code = "forgot-reciprocal", Typed = () => $"{k * value + h}", Help = $"That is `f({value})`. Now calculate 1 divided by it." } },
                Working = () => new[] { $"`f({value}) = {k * value + h}`, so `1/(f({value})) = {new Fraction(1, k * value + h)}`", $"But `f^-1({value}) = {at}`. Sipho is wrong: the −1 in `f^-1` is not an exponent." }
            });
            int a = One(2, 3, 4, 5) * Side(), half = Side(); var bowl = Bowl(a, half); string cut = half > 0 ? "x >= 0" : "x <= 0"; var other = Bowl(a, -half);
            Questions.Add(new Question
            {
                Concept = "Inverse of a parabola", Marks = 3, Level = 3, Ask = $"`f(x) = {bowl.Text}`, for `{cut}`. Determine the equation of `f^-1` in the form `y = …`",
                Reply = Reply.Equation($"y = {bowl.Inverse}", "y"), Slips = { new Slip { Code = "wrong-root", Typed = () => $"y = {other.Inverse}", Help = $"The `y`-values of the inverse are the `x`-values of `f`. The domain is `{cut}`. Which root fits?" } },
                Working = () => new[] { $"`x = {bowl.Swap}`", $"`y^2 = {bowl.Inverse.Replace("-sqrt", "sqrt").Replace("sqrt(", "").TrimEnd(')')}`", $"`y = +-{bowl.Inverse.Replace("-sqrt", "sqrt")}`", $"The range of `f^-1` is `{cut.Replace("x", "y")}`, so `y = {bowl.Inverse}`" },
                Show = Pose(new Pair { Text = bowl.Text, F = bowl.F, Inv = bowl.Inv, From = bowl.From, To = bowl.To }, false, "Only this half of the parabola is used. On which side of the `x`-axis will its image be?"), Prove = Pose(bowl, true, "The red graph is the inverse. Every `y`-value has the right sign.")
            });
            var full = Bowl(1, 0);
            Questions.Add(new Question
            {
                Concept = "Why the domain is restricted", Marks = 1, Level = 2, Ask = "Why must we restrict the domain of `f(x) = x^2` before its inverse is a function?",
                Options = new[] { "`f` is many-to-one, so one `x` of the inverse would have two `y`-values.", "`f` is not a function when its domain is all real numbers.", "The graph of `f` does not meet the line `y = x`.", "`f(x)` cannot be negative." },
                Why = "Two `x`-values of `f` share a `y`-value. After the swap, one `x` has two `y`-values. With `x >= 0` or `x <= 0`, `f` is one-to-one.",
                Slips = { new Slip { Option = 1, Code = "f-not-function", Help = "Every `x` has one `y = x^2`, so `f` is a function. What about the inverse?" }, new Slip { Option = 3, Code = "range-reason", Help = "`2^x` is never negative either, and its inverse is a function." } },
                Show = Pose(full, true, "The orange line stands at one `x`. How many `y`-values does the red graph have there?")
            });
            int b = One(3, 4, 5); var power = Power(b, 0, 1); power.P = new[] { (0.0, 1.0) };
            Questions.Add(new Question
            {
                Concept = "The function and its inverse", Marks = 4, Level = 2, Ask = $"`f(x) = {b}^x`. Complete the table of `f` and `f^-1`.",
                Gaps = new Gaps
                {
                    Heads = new[] { "", "`f`", "`f^-1`" }, Rows = new[] { "Equation | `y = " + b + "^x` | [0]", "Domain | `x elem RR` | [1]", "Range | `y > 0` | `y elem RR`", "Intercept | `(0 ; 1)` | [2]", "Asymptote | `y = 0` | [3]", "Graph | increasing | increasing" },
                    All = new[] { new Gap($"`y = log_{b} x`", $"`y = 1/({b}^x)`", $"`y = x^{b}`") { Help = $"Swap: `x = {b}^y`. Which form has `y` as the subject? It is not `1/(f(x))`." }, new Gap("`x > 0`", "`x elem RR`", "`x >= 0`") { Help = "The domain of the inverse is the range of `f`." }, new Gap("`(1 ; 0)`", "`(0 ; 1)`", "`(0 ; -1)`") { Help = "Swap the two numbers of the intercept." }, new Gap("`x = 0`", "`y = 0`", "`x = 1`") { Help = "Swap `x` and `y` in the equation of the asymptote." } }
                },
                Why = $"The inverse swaps `x` and `y`: the domain of `f` becomes the range of `f^-1`, and the asymptote `y = 0` becomes `x = 0`. Both graphs increase when `b > 1`.",
                Show = Pose(new Pair { Text = $"{b}^x", F = power.F, Inv = power.Inv, P = power.P }, false, "This is the graph of `f`. Think of its image in the mirror, and swap `x` and `y` in each line of the table."), Prove = Pose(power, true, "Compare the blue graph and the red graph with your table.")
            });
            int n = One(2, 3), meet = One(1, 2, 3, 4) * Side(), d = meet - n * meet; var cross = Line(n, d);
            Questions.Add(new Question
            {
                Concept = "Where they meet", Marks = 2, Level = 3, Ask = $"`f(x) = {Straight(n, d)}`. Calculate the coordinates of the point where the graphs of `f` and `f^-1` meet.",
                Reply = Reply.Point($"({meet} ; {meet})"), Slips = { new Slip { Code = "y-intercept", Typed = () => $"(0 ; {d})", Help = "That is the `y`-intercept of `f`. A point that stays in its place must stand on the mirror." } },
                Working = () => new[] { "The graphs meet on the mirror, `y = x`.", $"`{Straight(n, d)} = x`", $"`x = {meet}`, so the point is `({meet} ; {meet})`" },
                Show = Pose(nearby, true, "This is another line with its inverse. On which line do they meet?"), Prove = Pose(cross, true, "Both graphs go through the same point on the mirror.")
            });
        }
    }
}
