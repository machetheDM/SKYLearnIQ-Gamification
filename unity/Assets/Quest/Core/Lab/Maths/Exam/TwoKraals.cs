using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A kraal of x by y metres with one side against a stone wall, so x + 2y = L and xy = A. All the corners that use the whole fence lie on a straight path, and all the corners
    /// that give the right area lie on a curved path. The two paths meet at the two solutions (L - 2y ; y). With the largest area they only touch.
    /// </summary>
    public class TwoKraals : MathsProblem
    {
        const string InkF = "B45309", InkA = "1D4ED8", LightF = "FBBF24", LightA = "7DB4FF";
        /// <summary>The two widths, the smaller one first. Then L = 2(p + q) and A = 2pq.</summary>
        static readonly (Fraction p, Fraction q)[] Sets = { (3, 5), (3, 7), (4, 7), (4, 6), (5, 8), (3, 8), (new Fraction(5, 2), 6), (new Fraction(7, 2), 6), (new Fraction(9, 2), 7), (new Fraction(5, 2), 8), (new Fraction(7, 2), 8) };
        Fraction p, q; int l, a; double unit, k, clock; bool both, swing, top;
        LabChoice keep; LabSlider y; Plane plane; Outline line; Curve curve; Spot corner, one, two; Name nameX, nameY, nameF, nameA; Shape stones, posts, rails, grass; readonly Prop[] sheep = new Prop[4]; Question fence, area, solve, most;

        public override string Id => "exam-algebra-two-paths";
        public override string Title => "Two kraals with the same fence";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Write two equations from a story, one linear and one quadratic. Solve them together, and see why there are two answers.";
        public override string[] Problem => new[]
        {
            "Lesedi keeps sheep near Calvinia. She builds a kraal in the shape of a rectangle against a long stone wall. The wall is one side of the kraal, so that side needs no fence.",
            $"The kraal is `x` metres long, measured along the wall. It is `y` metres wide, measured away from the wall.",
            $"She has {l} m of fence and uses all of it for the other three sides. The area of the kraal must be {a} m²."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 1", "NSC November 2025 P1, question 1", "NSC May/June 2025 P1, question 1", "NSC November 2024 P1, question 1", "NSC May/June 2024 P1, question 1", "NSC May/June 2023 P1, question 1", "NSC November 2022 P1, question 1" };
        public override string Model => "A real kraal has a gate, and the fence has some thickness. The sheep are drawn a little too large.";
        public override string[] DataSheet => new[] { "Area of a rectangle = length × breadth", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`Delta = b^2 - 4ac`" };

        bool Curved => keep.Index == 1; double Y => top ? l / 4.0 : y.Value; double X => top ? l / 2.0 : Curved ? a / Y : l - 2 * Y; double Most => l * l / 8.0;

        protected override void Build()
        {
            (p, q) = Sets[Random.Next(Sets.Length)]; l = (int)(2 * (p + q)).Value; a = (int)(2 * p * q).Value; k = a; unit = 16.0 / (l + 3.5); double high = Math.Ceiling(l / 2.0) + 1;
            Scene.Room = "AnalyticalKaroo"; plane = new Plane(Scene, -1.5, l + 2, -1.5, high, unit, unit, new V3(-(l + 0.5) / 2 * unit, 0, -(high - 1.5) / 2 * unit), true) { StepX = 2, StepY = 1, Grid = false };
            stones = Scene.Shape("A8A29E"); posts = Scene.Shape("7A5230"); rails = Scene.Shape("B98B56"); grass = Scene.Shape("9DB26A"); for (int i = 0; i < sheep.Length; i++) { sheep[i] = Scene.Add("AnalyticalSheep"); sheep[i].Scale = 2.1 * unit; }
            var wall = new List<(V3, V3)>(); for (int row = 0; row < 3; row++) for (double at = -1.4 - 0.4 * row; at < l + 1.7; at += 1.3) wall.Add((plane.At(Math.Max(-1.4, at) + 0.03, -0.62) + new V3(0, row * 0.24, 0), plane.At(Math.Min(l + 1.9, at + 1.27), -0.08) + new V3(0, row * 0.24 + 0.22, 0))); stones.Boxes(wall);
            line = plane.Line(InkF, (0, l / 2.0), (l, 0)); curve = plane.Curve(InkA, v => v > 0 ? k / v : double.NaN); line.Pixels = curve.Pixels = 5; curve.From = 0.5; curve.To = l + 2;
            one = plane.Spot("DC2626", 0, 0, " ", 30); two = plane.Spot("DC2626", 0, 0, " ", 30); corner = plane.Spot("0F172A", 0, 0); one.Pixels = two.Pixels = corner.Pixels = 6;
            nameX = plane.Name("`x`", 0, 0, 90); nameY = plane.Name("`y`", 0, 0, 0); nameF = plane.Name($"{l} m of fence", 0, 0, 200, InkF); nameA = plane.Name($"area {a} m²", 0, 0, 40, InkA);
            keep = Choice("keep", "Which rule must the kraal follow?", new[] { $"It uses {l} m of fence", $"Its area is {a} m²" }, Moved); y = Slider("y", "Width of the kraal, `y`", 0.5, (l - 1) / 2.0, 0.5, 2, "m", Moved); y.Visible = () => !both || solve.Closed; Ask(); Fit();
            Read("Length `x`", () => Hidden ? "?" : $"{Num(X, 2)} m"); Read("Width `y`", () => Hidden ? "?" : $"{Num(Y, 2)} m"); ReadAfter(solve, "Fence", () => Hidden ? "?" : $"{Num(X + 2 * Y, 2)} m"); ReadAfter(solve, "Area", () => Hidden ? "?" : $"{Num(X * Y, 2)} m²");
            Formula = () => $"`{(fence.Closed ? $"col({LightF} ; x + 2y = {l})" : $"\"fence\" = col({LightF} ; {l}) \"m\"")}` and `{(area.Closed ? $"col({LightA} ; xy = {(swing ? "k" : top ? Num(Most) : a + "")})" : $"\"area\" = col({LightA} ; {a}) \"m²\"")}`";
            Message = "Move the width. The corner of the kraal moves on a path. Then choose the other rule, and look at its path.";
        }
        /// <summary>No sizes while the two paths are seen together, before the question about them is closed.</summary>
        bool Hidden => both && !solve.Closed || swing && !most.Closed;
        void Moved() { both = swing = top = false; k = a; Fit(); Message = Curved ? $"Every corner on the blue path gives an area of {a} m². Does it also use {l} m of fence?" : $"Every corner on the brown path uses {l} m of fence. Does it also give an area of {a} m²?"; }
        /// <summary>With a given area, a very narrow kraal would be longer than the map.</summary>
        void Fit() { y.Min = Curved ? Math.Ceiling(2.0 * a / (l + 1)) / 2 : 0.5; y.Value = Math.Max(y.Min, Math.Min(y.Max, y.Value)); }

        protected override void Pose(double dt)
        {
            bool open = solve.Closed; clock += dt; if (swing) k = Most * (0.93 - 0.17 * Math.Cos(clock * 0.8)); plane.Numbers = open && !Hidden; plane.Fill(60, 58, 8); Scene.Pitch = 50; Scene.Yaw = 0; Scene.LowPitch = 15; Scene.Distance *= 0.97;
            bool two2 = open || both || swing || top; line.Visible = nameF.Visible = two2 || !Curved; curve.Visible = nameA.Visible = two2 || Curved; nameF.To(l * 0.17, l * 0.415); double far = l * 0.79; nameA.To(far, k / far); nameA.Text = swing ? "area `k`" : top ? $"area {Num(Most)} m²" : $"area {a} m²"; nameF.Side = 225;
            one.Visible = one.Name.Visible = two.Visible = two.Name.Visible = open && !swing && !top; Put(one, p); Put(two, q);
            double x0 = X, y0 = Y; bool kraal = !swing; corner.Visible = nameX.Visible = nameY.Visible = kraal && !Hidden; corner.To(x0, y0); nameX.To(x0 / 2, y0); nameY.To(x0, y0 / 2); if (Hidden) kraal = false;
            posts.Visible = rails.Visible = grass.Visible = kraal; V3 P(double u, double v, double h) => plane.At(u, v) + new V3(0, h, 0);
            if (kraal)
            {
                var at = new List<(double u, double v)>(); void Row(double u0, double v0, double u1, double v1) { int n = Math.Max(1, (int)Math.Round((Math.Abs(u1 - u0) + Math.Abs(v1 - v0)) / 1.5)); for (int i = 0; i <= n; i++) at.Add((u0 + (u1 - u0) * i / n, v0 + (v1 - v0) * i / n)); }
                Row(0, 0, 0, y0); Row(0, y0, x0, y0); Row(x0, y0, x0, 0); posts.Boxes(at.Select(c => (P(c.u, c.v, 0) - new V3(0.05, 0, 0.05), P(c.u, c.v, 0.62) + new V3(0.05, 0, 0.05))));
                rails.Boxes(new[] { 0.24, 0.48 }.SelectMany(h => new[] { (P(0, 0, h) - new V3(0.025, 0, 0), P(0, y0, h + 0.07) + new V3(0.025, 0, 0)), (P(0, y0, h) - new V3(0, 0, 0.025), P(x0, y0, h + 0.07) + new V3(0, 0, 0.025)), (P(x0, 0, h) - new V3(0.025, 0, 0), P(x0, y0, h + 0.07) + new V3(0.025, 0, 0)) }));
                grass.Boxes(new[] { (P(0, 0, 0), P(x0, y0, 0.012)) });
            }
            var places = new[] { (0.2, 0.3, 20), (0.45, 0.68, 160), (0.66, 0.32, -30), (0.84, 0.66, 200) }; for (int i = 0; i < sheep.Length; i++) { var (u, v, turn) = places[i]; sheep[i].Visible = kraal && y0 > 1.4 && (x0 > 5 || i % 2 == 0); sheep[i].At = P(x0 * u, y0 * v, 0); sheep[i].Turn = new V3(0, turn, 0); }
        }
        void Put(Spot s, Fraction width) { Fraction x = l - 2 * width; s.To(x.Value, width.Value); s.Name.Text = $"`{Point(x, width)}`"; }
        Action Look(string say, int rule, double width, bool all = false, bool moves = false, bool largest = false) => () => { keep.Index = rule; both = all; swing = moves; top = largest; clock = 0; k = largest ? Most : a; y.Value = width; Fit(); Message = say; };

        void Ask()
        {
            Fraction x1 = l - 2 * p, x2 = l - 2 * q; string Half(Fraction r) => r.IsWhole ? Factor("y", r) : $"(2y - {(2 * r)})"; string std = Poly("y", 2, -l, a), ys = $"y = {p} or y = {q}"; bool whole = p.IsWhole && q.IsWhole; double mid = 2;
            Questions.Add(fence = new Question
            {
                Number = "1.1", Concept = "An equation from the length of a fence", Marks = 1, Level = 1, Ask = "Write down an equation in `x` and `y` for the length of the fence.", Reply = Reply.Equation($"x + 2y = {l}"),
                Slips = { new Slip { Code = "all-four-sides", Typed = () => $"2x + 2y = {l}", Help = "Does the side at the stone wall need a fence?" }, new Slip { Code = "two-sides-only", Typed = () => $"x + y = {l}", Help = "Walk along the fence from the wall and back to the wall. How many sides do you pass?" }, new Slip { Code = "sides-mixed-up", Typed = () => $"2x + y = {l}", Help = "Which side is measured along the wall, `x` or `y`? How often do you see it in the fence?" } },
                Working = () => new[] { "The fence has two sides of `y` metres and one side of `x` metres.", $"`x + 2y = {l}`" }, Show = Look("The wall is at the front. Follow the wooden fence around the other three sides.", 0, mid)
            });
            Questions.Add(area = new Question
            {
                Number = "1.2", Concept = "An equation from an area", Marks = 1, Level = 1, Ask = "Write down an equation in `x` and `y` for the area of the kraal.", Reply = Reply.Equation($"xy = {a}"),
                Slips = { new Slip { Code = "added-the-sides", Typed = () => $"x + y = {a}", Help = "How do you find the area of a rectangle?" }, new Slip { Code = "used-the-fence", Typed = () => $"x * 2y = {a}", Help = "The fence has two sides of `y` metres. But how wide is the kraal?" } }, Working = () => new[] { "Area = length × breadth", $"`xy = {a}`" },
                Show = Look($"Now the area stays at {a} m². When the kraal gets wider, what happens to its length?", 1, Math.Round((p + q).Value) / 2)
            });
            Questions.Add(solve = new Question
            {
                Number = "1.3", Concept = "Substitute the linear equation into the other one", Marks = 3, Level = 2, Ask = "Solve your two equations simultaneously. Calculate both possible values of `y`.", Reply = Reply.Values(ys),
                Slips = { new Slip { Code = "found-x", Typed = () => $"y = {x1} or y = {x2}", Help = "Those are the values of `x`. What are the values of `y`?" }, new Slip { Code = "sign-of-roots", Typed = () => $"y = -{p} or y = -{q}", Help = "Which `y` makes each bracket 0?" }, new Slip { Code = "one-value-only", Typed = () => $"y = {p}", Help = "That value is right. A quadratic equation can have one more." }, new Slip { Code = "one-value-only", Typed = () => $"y = {q}", Help = "That value is right. A quadratic equation can have one more." } },
                Working = () => new[] { $"`x = {l} - 2y`", $"`({l} - 2y)y = {a}`", $"`{std} = 0`" }.Concat(whole ? new[] { $"`{Poly("y", 1, -l / 2, a / 2)} = 0`" } : new string[0]).Concat(new[] { $"`{Half(p)}{Half(q)} = 0`", $"`y = {p}` or `y = {q}`" }).ToArray(),
                Show = Look("Here are both paths. The corner of the kraal must lie on the two paths at the same time. Make `x` the subject of one equation, and put it into the other one.", 0, mid, true), Prove = Look($"With `y = {p}`, the corner is on both paths. Set the width to {q} m to see the other kraal.", 0, p.Value, true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Each value has its own partner", Marks = 1, Level = 2, Ask = "Which of the two kraals is the longer one along the wall? Write its size as a point `(x ; y)`.", Reply = Reply.Point(x1, p),
                Follow = () => After(solve, s => { var v = Values(s); double w = v.Min(); return w > 0 && l - 2 * w > 0 ? Reply.Point($"({Expr.Read($"{l} - 2({w.ToString("R", System.Globalization.CultureInfo.InvariantCulture)})").Value.ToString("R", System.Globalization.CultureInfo.InvariantCulture)} ; {w.ToString("R", System.Globalization.CultureInfo.InvariantCulture)})") : null; }),
                Slips = { new Slip { Code = "other-kraal", Typed = () => Point(x2, q), Help = "That is one of the two kraals, but it is the shorter one along the wall." }, new Slip { Code = "partners-mixed-up", Typed = () => Point(x1, q), Help = $"Put your point into the equation for the area. Do you get {a}?" }, new Slip { Code = "order", Typed = () => Point(p, x1), Help = "The value of `x` comes first." } },
                Working = () => new[] { $"`x = {l} - 2({p}) = {x1}` or `x = {l} - 2({q}) = {x2}`", $"The kraals are `{Point(x1, p)}` and `{Point(x2, q)}`. The first one is longer along the wall." },
                Show = Look("The kraal gets wider when you move the slider. What happens to its length along the wall?", 0, mid), Prove = Look($"This kraal is {x1} m long and {p} m wide.", 0, p.Value, true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "What the meeting points mean", Marks = 2, Level = 2, Ask = $"The corner of the kraal is on the brown path when she uses {l} m of fence. It is on the blue path when the area is {a} m². What do the two meeting points of the paths tell you?",
                Options = new[] { "At each of them both equations are true. Each point is one solution.", "One of them makes the first equation true, and the other one makes the second equation true.", "Their `x`-values solve the first equation, and their `y`-values solve the second equation.", "At these points the kraal has the largest possible area." },
                Why = $"`{Point(x1, p)}` gives `{x1} + 2({p}) = {l}` and `{x1} * {p} = {a}`. `{Point(x2, q)}` gives `{x2} + 2({q}) = {l}` and `{x2} * {q} = {a}`.",
                Slips = { new Slip { Option = 1, Code = "one-equation-each", Help = "Each meeting point lies on the brown path and on the blue path." }, new Slip { Option = 2, Code = "coordinates-apart", Help = "An equation with `x` and `y` needs both numbers of a point." }, new Slip { Option = 3, Code = "largest-area", Help = $"The area is {a} m² everywhere on the blue path." } },
                Show = Look("Look at the places where the brown path and the blue path meet.", 0, mid, true)
            });
            var largest = new Fraction(l * l, 8);
            Questions.Add(most = new Question
            {
                Number = "1.6", Concept = "When do the paths still meet?", Marks = 4, Level = 4, Unit = "m²", Ask = $"Lesedi wants a larger kraal with the same {l} m of fence and the same wall. Let its area be `k` m². Calculate the largest possible value of `k`.", Reply = Reply.Exact(largest, rounded: 2),
                Slips = { new Slip { Code = "chose-a-square", Typed = () => new Fraction(l * l, 9).ToString(), Help = "That is the area of a square kraal. But is a square the best shape when the wall is one side?" }, new Slip { Code = "area-given", Typed = () => $"{a}", Help = $"With {a} m² the paths meet in two points. Can the blue path still move away a little?" }, new Slip { Code = "found-y", Typed = () => new Fraction(l, 4).ToString(), Help = "That is the width of this kraal. What is its area?" } },
                Working = () => new[] { $"`({l} - 2y)y = k`, so `2y^2 - {l}y + k = 0`", $"`y` is real, so `Delta = ({-l})^2 - 4(2)(k) >= 0`", $"`{l * l} - 8k >= 0`", $"`k <= {Num(largest.Value, 3)}`, so the largest area is {Num(largest.Value, 3)} m²." },
                Show = Look("The blue path is drawn for smaller and larger areas `k`. When does it still meet the brown path?", 0, mid, false, true), Prove = Look($"The two paths only touch, at `{Point(new Fraction(l, 2), new Fraction(l, 4))}`. With a larger area they don't meet at all.", 0, mid, false, false, true)
            });
            var (d, r) = new[] { (2, 3), (2, 4), (2, 5), (3, 2), (3, 4), (3, 5), (4, 3), (4, 5) }[Random.Next(8)]; int c = d == 2 ? 3 : Random.Next(2, 4), power = 1; for (int i = 0; i < d; i++) power *= c; int n = 2 * r * r - d * r; Fraction low = new Fraction(d, 2) - r; Question xs;
            string Bracket(Fraction v) => v.IsWhole ? Factor("x", v) : $"(2x + {(-2 * v)})"; int g = d % 2 == 0 ? 2 : 1;
            Questions.Add(xs = new Question
            {
                Number = "1.7", Concept = "A linear equation that hides in the exponents", Marks = 5, Level = 3, Ask = $"This is another pair of equations: `{c}^x = {power} * {c}^y` and `x^2 + xy = {n}`. Solve them simultaneously. Calculate both values of `x`.", Reply = Reply.Values($"x = {low} or x = {r}"),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => $"x = {-low} or x = -{r}", Help = "Which `x` makes each bracket 0?" }, new Slip { Code = "found-y", Typed = () => $"x = {low - d} or x = {r - d}", Help = "Those are the values of `y`. What are the values of `x`?" }, new Slip { Code = "one-value-only", Typed = () => $"x = {r}", Help = "That value is right. There is one more, and it may be negative." } },
                Working = () => new[] { $"`{c}^x = {c}^{d} * {c}^y = {c}^(y+{d})`", $"`x = y + {d}`, so `y = x - {d}`", $"`x^2 + x(x - {d}) = {n}`", $"`{Poly("x", 2 / g, -d / g, -n / g)} = 0`", $"`{Bracket(low)}{Factor("x", r)} = 0`, so `x = {low}` or `x = {r}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "The values of the other letter", Marks = 1, Level = 1, Ask = "Now write down both values of `y` for the equations in 1.7.", Reply = Reply.Values($"y = {low - d} or y = {r - d}"),
                Follow = () => After(xs, s => Reply.Values(string.Join(" or ", Values(s).Select(v => "y = " + (v - d).ToString("R", System.Globalization.CultureInfo.InvariantCulture))))),
                Slips = { new Slip { Code = "added", Typed = () => $"y = {low + d} or y = {r + d}", Help = $"Which one is larger, `x` or `y`? Test your values: `{c}^x` must be {power} times `{c}^y`." } },
                Working = () => new[] { $"`y = x - {d}`", $"For `x = {low}`: `y = {low - d}`. For `x = {r}`: `y = {r - d}`." }
            });
        }
    }
}
