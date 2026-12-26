using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Three rides of a fun park are graphs: a grass hill (quadratic), a curved slide (hyperbola) and a straight ramp. The learner lets Q
    /// come to P and finds each derivative from first principles. 1 unit is 1 m, but the drawing is 1,8 times as wide as the numbers say.
    /// </summary>
    public class CalculusFirstPrinciples : MathsProblem
    {
        const string InkH = "7DB4FF", InkRise = "F87171", H = "1D4ED8", Rise = "DC2626", Secant = "7C3AED", Good = "047857"; const double UX = 1.8, X0 = -0.7, X1 = 7.3;
        int a, b, k, m, c, x0;                               // f(x) = −ax² + bx, g(x) = k/x, p(x) = −mx + c; question 1.5 is about x = x0 on the slide
        Fraction T => new Fraction(b + m, 2 * a);            // where a tangent to the hill is parallel to the ramp
        string F => Sum((-a, "x^2"), (b, "x")); string P => Sum((-m, "x"), (c, ""));
        double At(int ride, double x) => ride == 0 ? x * (b - a * x) : ride == 1 ? k / x : c - m * x;
        double Slope(int ride, double x) => ride == 0 ? b - 2 * a * x : ride == 1 ? -k / (x * x) : -m;
        double Low(int ride) => ride == 1 ? k / 8.0 : 0; double High(int ride) => ride == 0 ? (double)b / a : ride == 1 ? 6.25 : (double)c / m;
        static readonly string[] Letters = { "f", "g", "p" };

        Plane plane; CalculusSolid ground; Curve edge; Outline secant, run, rise, plank; Spot p, q; Name nameH, nameRise, nameT; LabChoice ride, line; LabSlider place, size; Handle gripP, gripQ;
        double open = double.NaN;                            // Prove shows the gradient at this x only, so that the reading doesn't answer a later question
        Question first, quotient, derivative, hyperbola, straight, touch, limit;

        public override string Id => "exam-calculus-first-principles";
        public override string Title => "Three rides from first principles";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Determine derivatives from first principles, with the notation that earns every mark, and use them for the gradient of a ride.";
        public override string[] Problem => new[]
        {
            "Naledi designs three rides for a fun park near Polokwane. She draws the side of each ride on axes, where 1 unit is 1 m and the `x`-axis is the ground.",
            $"The edge of a grass hill is the graph of `f(x) = {F}`. The edge of a curved slide is the graph of `g(x) = {k}/x`, with `x > 0`. The edge of a straight ramp is the graph of `p(x) = {P}`.",
            "To find how steep a ride is at a point P, she takes a second point Q on the ride, a horizontal distance `h` from P, and lets `h` go to 0."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 7.1", "NSC November 2025 P1, question 8.1", "NSC November 2024 P1, question 8.3", "NSC May/June 2024 P1, question 8.1" };
        public override string Model => "The rides are perfectly smooth, and we look only at their edges. The drawing is wider than the numbers say, so each ride looks less steep than it is. Real rides are less steep too, for safety.";
        public override string[] DataSheet => new[] { $"`f'(x) = {LimOf("f(x+h) - f(x)", "h")}`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusFair";
            plane = new Plane(Scene, X0, X1, -0.6, 9.6, UX, 1, new V3(-(X0 + X1) / 2 * UX, 0, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.72, NameX = "`x` (m)", NameY = "`y` (m)" };
            ground = new CalculusSolid(Scene, plane, "79A84F", "8FC160");
            edge = plane.Curve("0F172A", x => At(ride.Index, x)); edge.Pixels = 4; plank = plane.Line("B45309"); plank.Pixels = 6; plank.Visible = false; secant = plane.Line(Secant); secant.Pixels = 3.5; run = plane.Line(H); rise = plane.Line(Rise); run.Dashed = rise.Dashed = true;
            nameH = plane.Name("`h`", 0, 0, -90, H); nameRise = plane.Name("", 0, 0, 0, Rise); nameT = plane.Name("T", 0, 0, 70, "B45309"); p = plane.Spot("0F172A", 0, 0, "P", 130); q = plane.Spot(H, 0, 0, "Q", 50);

            ride = Choice("ride", "The ride", new[] { "Grass hill, `f`", "Curved slide, `g`", "Straight ramp, `p`" }, () => { open = double.NaN; Fit(); });
            line = Choice("line", "The line through P", new[] { "Through P and Q", "The tangent at P" }, () => open = double.NaN);
            place = Slider("x", "`x` at P", 0, 5, 0.25, 1, "", () => { if (Math.Abs(place.Value - open) > 1e-9) open = double.NaN; }); place.Format = v => Text.Num(v);
            size = Slider("h", "`h`: how far Q is from P", 0.01, 2, 0.01, 1.5); size.Format = v => Text.Num(v) + " m"; size.Visible = () => line.Index == 0;
            gripP = plane.Grip("p", "P, on the ride", 0, 0, (x, y) => place.Set(x), 0.25, "0F172A"); gripQ = plane.Grip("q", "Q, on the ride", 0, 0, (x, y) => size.Set(Math.Max(0.01, x - place.Value)), 0.01, H);
            Ask();
            Formula = () => line.Index == 0 ? $"`m_PQ = (col({InkRise} ; {Letters[ride.Index]}(x+h) - {Letters[ride.Index]}(x)))/(col({InkH} ; h))`" : $"`{Letters[ride.Index]}'(x) = {LimOf($"{Letters[ride.Index]}(x+h) - {Letters[ride.Index]}(x)", "h")}`";
            Read("The ride", () => ride.Index == 0 ? $"`f(x) = {F}`" : ride.Index == 1 ? $"`g(x) = {k}/x`" : $"`p(x) = {P}`");
            Read("`h`", () => line.Index == 0 ? Text.Num(Hop) + " m" : "goes to 0"); Read("Gradient", () => !Known ? "?" : Text.Num(line.Index == 0 ? (At(ride.Index, place.Value + Hop) - At(ride.Index, place.Value)) / Hop : Slope(ride.Index, place.Value), 4));
            Fit(); Message = "Move Q towards P, or make h smaller. What happens to the line PQ?";
        }

        void Choose()
        {
            do { a = 1 + Random.Next(2); b = 5 + Random.Next(4); k = 4 + 2 * Random.Next(3); m = 2 + Random.Next(3); c = 6 + Random.Next(4); x0 = 2 + Random.Next(3); }
            while (b * b > 36 * a || m >= b - 1 || c == b || c < 2 * m || !(T * 2).IsWhole || (double)b / a > 6.5 || At(0, T.Value) < 1.5 || T == new Fraction(b, a));
        }

        bool Known => Math.Abs(place.Value - open) < 1e-9 || (ride.Index == 0 ? touch : ride.Index == 1 ? limit : straight).Closed;
        double Hop => Math.Min(size.Value, High(ride.Index) - place.Value);

        /// <summary>P stays on the ride, with room for Q on its right.</summary>
        void Fit()
        {
            int r = ride.Index; place.Min = Math.Ceiling(Low(r) * 4 - 1e-9) / 4; place.Max = Math.Floor((High(r) - 0.25) * 4 + 1e-9) / 4; place.Value = Math.Max(place.Min, Math.Min(place.Max, place.Value));
        }

        protected override void Pose(double dt)
        {
            plane.Fill(80, 66); int r = ride.Index; double px = place.Value, py = At(r, px), hop = Hop, qx = px + hop, qy = At(r, qx); bool two = line.Index == 0;
            edge.From = Low(r); edge.To = High(r); ground.Colour(r == 0 ? "79A84F" : r == 1 ? "5B8FD6" : "C99E68", r == 0 ? "8FC160" : r == 1 ? "7DB0EE" : "DDB680"); ground.Draw($"{r}", x => At(r, x), Low(r), High(r));
            p.To(px, py); q.To(qx, qy); q.Visible = two; plane.Put(gripP, px, py); plane.Put(gripQ, qx, qy); gripQ.Visible = two;
            secant.Colour = two ? Secant : Good; secant.Points = plane.Ends(px, py, two ? (qy - py) / hop : Slope(r, px)); run.To((px, py), (qx, py)); rise.To((qx, py), (qx, qy));
            double wide = hop * UX / plane.Pixel, tall = Math.Abs(qy - py) / plane.Pixel; run.Visible = rise.Visible = two && wide > 8; nameH.Visible = run.Visible && wide > 26; nameRise.Visible = nameH.Visible && tall > 30; nameRise.Text = $"`{Letters[r]}(x+h) - {Letters[r]}(x)`";
            nameH.To((px + qx) / 2, py); nameH.Side = qy > py ? -90 : 90; nameRise.To(qx, (py + qy) / 2); plank.Visible = nameT.Visible = plank.Visible && r == 0; nameT.To(T.Value, At(0, T.Value));
        }

        Action Look(int which, double x, double h, string say, bool tangent = false, bool show = false, bool flat = false) => () =>
        { ride.Index = which; line.Index = tangent ? 1 : 0; Fit(); place.Value = Math.Max(place.Min, Math.Min(place.Max, x)); size.Value = h; open = show ? place.Value : double.NaN; plank.Visible = flat; Message = say; };

        void Ask()
        {
            string open2 = Sum((-a, "x^2"), (-2 * a, "xh"), (-a, "h^2"), (b, "x"), (b, "h")), over = Sum((-2 * a, "x"), (-a, "h"), (b, "")), slope = Sum((-2 * a, "x"), (b, "")); string sq = a == 1 ? "-" : $"-{a}";
            Questions.Add(first = new Question
            {
                Number = "1.1.1", Concept = "First principles: f(x + h)", Marks = 2, Level = 2, Ask = $"In 1.1.1 to 1.1.3 you determine `f'(x)` from first principles if `f(x) = {F}`. First determine `f(x+h)`, and write it without brackets.",
                Reply = Reply.Expression(open2, Form.NoBrackets),
                Slips =
                {
                    new Slip { Code = "square-of-a-sum", Typed = () => Sum((-a, "x^2"), (-a, "h^2"), (b, "x"), (b, "h")), Help = "`(x+h)^2` has three terms. Multiply `(x+h)(x+h)`." },
                    new Slip { Code = "added-h", Typed = () => $"{F} + h", Help = "That is `f(x) + h`. Put `(x+h)` in the place of EVERY `x`." },
                    new Slip { Code = "minus-only-first", Typed = () => Sum((-a, "x^2"), (2 * a, "xh"), (a, "h^2"), (b, "x"), (b, "h")), Help = "The minus sign multiplies every term of `(x+h)^2`." },
                    new Slip { Code = "second-term-kept", Typed = () => Sum((-a, "x^2"), (-2 * a, "xh"), (-a, "h^2"), (b, "x")), Help = "The last term of `f(x)` has an `x` too. Put `(x+h)` there as well." }
                },
                Working = () => new[] { $"`f(x+h) = {sq}(x+h)^2 + {b}(x+h)`", $"`= {sq}(x^2 + 2xh + h^2) + {b}x + {b}h`", $"`= {open2}`" },
                Show = Look(0, 1, 1.5, "P is the point where the x-value is x. What is the x-value of Q? Its height is f of that x-value.")
            });
            Questions.Add(quotient = new Question
            {
                Number = "1.1.2", Concept = "First principles: the difference divided by h", Marks = 2, Level = 2, Ask = "Now simplify `(f(x+h) - f(x))/h` fully. Write your answer without a fraction.",
                Reply = Reply.Expression(over, Form.NoBrackets), Follow = FollowQuotient,
                Slips =
                {
                    new Slip { Code = "not-divided", Typed = () => Sum((-2 * a, "xh"), (-a, "h^2"), (b, "h")), Help = "That is `f(x+h) - f(x)`. Take out `h` as a common factor and divide by `h`." },
                    new Slip { Code = "divided-one-term", Typed = () => Sum((-2 * a, "x"), (-a, "h^2"), (b, "")), Help = "Divide EVERY term by `h`, also the term with `h^2`." },
                    new Slip { Code = "sign-of-f", Typed = () => Sum((-2 * a, "x"), (-a, "h"), (-b, "")), Help = $"Put `f(x)` in brackets: `-({F})`. Then look at the signs of the terms with `{b}`." }
                },
                Working = () => new[] { $"`(f(x+h) - f(x))/h = ({open2} - ({F}))/h`", $"`= ({Sum((-2 * a, "xh"), (-a, "h^2"), (b, "h"))})/h`", $"`= (h({over}))/h`", $"`= {over}`" },
                Show = Look(0, 1, 1.5, "This is the gradient of PQ: the red distance divided by the blue distance."), Prove = Look(0, 1, 0.5, $"Here x = 1 and h = 0,5. The right expression and the gradient of PQ both give {Text.Num(b - 2.5 * a)}.", false, true)
            });
            Questions.Add(derivative = new Question
            {
                Number = "1.1.3", Concept = "First principles: let h go to 0", Marks = 1, Level = 2, Ask = "Hence write down `f'(x)`.",
                Reply = Reply.Expression(slope), Follow = FollowDerivative,
                Slips = { new Slip { Code = "h-still-there", Typed = () => over.Replace("h", "x"), Help = "Put 0 in the place of `h`, not `x`." }, new Slip { Code = "lost-constant", Typed = () => Sum((-2 * a, "x")), Help = "Only the term with `h` becomes 0. What happens to the other terms?" } },
                Working = () => new[] { $"`f'(x) = {Lim} ({over})`", $"`f'(x) = {slope}`", "Keep `lim` in every line in which there is still an `h`. Then you lose no mark for notation." },
                Show = Look(0, 1, 0.5, "Make h smaller with the slider. The term with h goes to 0."), Prove = Look(0, 1, 0.01, $"The derivative is {Text.Num(b - 2 * a)} where x = 1. With h = 0,01 the gradient of PQ is almost the same.", false, true)
            });

            Questions.Add(hyperbola = new Question
            {
                Number = "1.2", Concept = "First principles for a hyperbola, with notation", Marks = 5, Level = 3, Ask = $"Determine `g'(x)` from first principles if `g(x) = {k}/x`. Put the lines in the right order. Leave out TWO lines that lose a mark.",
                Steps = new Steps
                {
                    Lines = new[]
                    {
                        $"`g'(x) = {LimOf("g(x+h) - g(x)", "h")}`", $"`= {LimOf($"{k}/(x+h) - {k}/x", "h")}`", $"`= {Lim} col( ; ({k}x - {k}(x+h))/(x(x+h)) * 1/h)`",
                        $"`= {Lim} col( ; (-{k}h)/(x(x+h)) * 1/h)`", $"`= {LimOf($"-{k}", "x(x+h)")}`", $"`g'(x) = -{k}/x^2`"
                    },
                    Extra = new[] { $"`= (-{k})/(x(x+h))`", $"`= {Lim} col( ; ({k}x - {k}x + {k}h)/(x(x+h)) * 1/h)`" }
                },
                Why = "While there is still an `h`, `lim` must stand in the line. When you let `h` become 0, `lim` and `h` go away together. And the minus sign multiplies both terms in the bracket `(x+h)`.",
                Show = Look(1, 1, 1, "Does the slide go up or down from left to right? So what must the sign of its gradient be?"), Prove = Look(1, 1, 0.01, $"The derivative is −{k} where x = 1. With h = 0,01 the gradient of PQ is almost the same.", false, true)
            });

            Questions.Add(straight = new Question
            {
                Number = "1.3", Concept = "First principles for a straight line", Marks = 4, Level = 2, Ask = $"Complete the work that determines `p'(x)` from first principles if `p(x) = {P}`.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Expression", "Is equal to" }, Rows = new[] { "`p(x+h)` | [0]", "`p(x+h) - p(x)` | [1]", $"`p'(x) = {LimOf("p(x+h) - p(x)", "h")}` | [2]", "`p'(x)`, when `h` goes to 0 | [3]" },
                    All = new[]
                    {
                        new Gap($"`{Sum((-m, "x"), (-m, "h"), (c, ""))}`", $"`{Sum((-m, "x"), (1, "h"), (c, ""))}`", $"`{Sum((-m, "x"), (m, "h"), (c, ""))}`") { Help = $"Put `(x+h)` in the place of `x`, and multiply both terms by `-{m}`." },
                        new Gap($"`-{m}h`", $"`{Sum((-m, "h"), (2 * c, ""))}`", $"`{Sum((-2 * m, "x"), (-m, "h"))}`") { Help = $"Subtract the whole of `p(x)`: `-({P})`." },
                        new Gap($"`{Lim} (-{m})`", $"`{Lim} (-{m}h)`", $"`{Lim} 0`") { Help = "Divide by `h`. `h` divided by `h` is 1." },
                        new Gap($"`-{m}`", "`0`", $"`-{m}x`") { Help = "There is no `h` left in the expression. So what changes when `h` goes to 0?" }
                    }
                },
                Why = $"A straight ramp has the same gradient everywhere, so the answer has no `x` in it: `p'(x) = -{m}`. It is the `m` of `y = mx + c`.",
                Show = Look(2, 0.5, 1.5, "Move P and Q along the ramp. Does the line PQ ever turn?"), Prove = Look(2, 0.5, 0.75, $"For every P and every h the gradient of PQ is −{m}.", false, true)
            });

            Questions.Add(touch = new Question
            {
                Number = "1.4", Concept = "Where the tangent is parallel to a line", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = $"A plank is parallel to the straight ramp `p`. It touches the hill `f` only at the point T, as a tangent. Use `f'(x)` to calculate the value of `x` at T.",
                Reply = Reply.Exact(T), Follow = FollowTouch,
                Slips =
                {
                    new Slip { Code = "sign-of-gradient", Typed = () => new Fraction(b - m, 2 * a).ToString(), Help = "The ramp goes DOWN from left to right. What is its gradient?" },
                    new Slip { Code = "turning-point", Typed = () => new Fraction(b, 2 * a).ToString(), Help = "There the tangent is horizontal. The plank has the same gradient as the ramp." },
                    new Slip { Code = "sign-when-solving", Typed = () => (-T).ToString(), Help = "The hill lies where `x` is positive. Check the signs when you solve the equation." }
                },
                Working = () => new[] { $"Parallel lines have equal gradients, so `f'(x) = -{m}`.", $"`{slope} = -{m}`", $"`-{2 * a}x = -{b + m}`", $"`x = {T}`" },
                Show = Look(0, 1, 1, $"Move P with the slider until the green tangent goes down as steeply as the ramp: {m} m down for every 1 m to the right.", true), Prove = Look(0, T.Value, 1, $"The brown plank lies on the hill at T. Its gradient is −{m}.", true, true, true)
            });
            touch.Prove = Then(touch.Prove, () => plank.Points = plane.Ends(T.Value, At(0, T.Value), -m));

            var answer = new Fraction(-k, x0 * x0);
            Questions.Add(limit = new Question
            {
                Number = "1.5", Concept = "Recognise a limit as a derivative", Marks = 2, Level = 3, Ask = $"Use your work in 1.2 to write down the value of `{LimOf($"{k}/({x0}+h) - {k}/{x0}", "h")}`.",
                Reply = Reply.Exact(answer, rounded: 2),
                Slips =
                {
                    new Slip { Code = "height-not-gradient", Typed = () => new Fraction(k, x0).ToString(), Help = $"That is the height `g({x0})`. The limit is a gradient." }, new Slip { Code = "lost-minus", Typed = () => (-answer).ToString(), Help = "Does the slide go up or down there?" },
                    new Slip { Code = "zero-over-zero", Typed = () => "0", Help = "`h` comes close to 0, and so does the numerator. Compare the limit with the definition of `g'(x)`." }, new Slip { Code = "forgot-square", Typed = () => new Fraction(-k, x0).ToString(), Help = "There is a square in `g'(x)`." }
                },
                Working = () => new[] { $"It is the definition of the derivative of `g(x) = {k}/x`, with `x = {x0}`.", $"`g'({x0}) = -{k}/{x0}^2" + (Gcd(k, x0 * x0) == 1 ? "" : $" = {answer}") + "`" },
                Show = Look(1, x0, 1, "Compare the limit with the formula at the foot of the scene. What is x at P?"), Prove = Look(1, x0, 1, $"The green line is the tangent to the slide where x = {x0}. Read its gradient.", true, true)
            });
        }
        static Action Then(Action one, Action two) => () => { one(); two(); };

        /// <summary>Marks for 1.1.2 when it follows from the learner's own f(x + h). There must be an h in every term that is left, or nothing can be divided.</summary>
        Reply FollowQuotient()
        {
            if (!first.Closed || first.Got > 0) return null; var e = Learners(first.Typed, "x", "h"); if (e == null) return null;
            foreach (double x in new[] { 1.0, 2, 5 }) if (Math.Abs(e.At(n => n == "x" ? x : 0) - At(0, x)) > 1e-9) return null;
            return Reply.Expression($"(({After(first.Typed)}) - ({F}))/h");
        }
        Reply FollowDerivative()
        {
            if (!quotient.Closed || quotient.Got > 0) return null; var e = Learners(quotient.Typed, "x", "h"); if (e == null) return null;
            return IsLine(Zero(quotient.Typed), out double g, out double d) ? Reply.Expression($"{Neat(g)}x + ({Neat(d)})") : null;
        }
        /// <summary>The expression with 0 in the place of h.</summary>
        static Expr Zero(string typed) => Expr.Read(After(typed).Replace("h", "(0)"));
        Reply FollowTouch()
        {
            if (!derivative.Closed || derivative.Got > 0) return null; var e = Learners(derivative.Typed, "x");
            return e != null && IsLine(e, out double g, out double d) && Math.Abs(g) > 1e-9 ? Reply.Exact(Neat((-m - d) / g), rounded: 2) : null;
        }
    }
}
