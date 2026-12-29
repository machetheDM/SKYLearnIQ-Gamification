using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A machine cuts patterns out of a sheet of wood. Its blade must lie along the tangent, so its computer needs the derivative of each
    /// pattern. The sheet lies on a workbench; 1 unit on the axes is 10 cm, and the drawing is wider than the numbers say.
    /// </summary>
    public class CalculusRules : MathsProblem
    {
        const string Cut = "0F172A", Steel = "DC2626", Tangent = "047857", Parabola = "7C3AED"; const double UX = 1.6, X0 = -0.5, X1 = 5.4, Y0 = -0.5, Y1 = 6.4, Thick = 0.35;
        int s, b2, b1, b0;                                   // f(x) = sx³ + b2x² + b1x + b0
        int c, d;                                            // y = (x³ − cx² + d)/x²
        int k, n, e;                                         // the third pattern: ∛(k³xⁿ) + e/x²
        int q, r;                                            // g(x) = q√x (x − r)²
        int at, u;                                           // the tangent to f is at x = at, and v(x) = ux² + wx + t has the same tangent there
        int ta, tb, tc;                                      // the pattern in sizes: y = ta·t·x² − tb·t²·x + tc·x, differentiated with respect to t
        double[] low = new double[4], high = new double[4];

        int F(int x) => s * x * x * x + b2 * x * x + b1 * x + b0; int M => 3 * s * at * at + 2 * b2 * at + b1; int C0 => F(at) - M * at; int W => M - 2 * u * at; int V0 => C0 + u * at * at;
        double On(int p, double x) => p == 0 ? ((s * x + b2) * x + b1) * x + b0 : p == 1 ? x - c + d / (x * x) : p == 2 ? k * Math.Pow(x, n / 3.0) + e / (x * x) : q * Math.Sqrt(x) * (x - r) * (x - r);
        double Slope(int p, double x) => p == 0 ? (3 * s * x + 2 * b2) * x + b1 : p == 1 ? 1 - 2 * d / (x * x * x) : p == 2 ? k * n / 3.0 * Math.Pow(x, n / 3.0 - 1) - 2 * e / (x * x * x) : q * (2.5 * Math.Pow(x, 1.5) - 3 * r * Math.Sqrt(x) + r * r / 2.0 / Math.Sqrt(x));

        string TextF => Sum((s, "x^3"), (b2, "x^2"), (b1, "x"), (b0, "")); string SlopeF => Sum((3 * s, "x^2"), (2 * b2, "x"), (b1, ""));
        string TextY => $"(x^3 - {(c == 1 ? "" : $"{c}")}x^2 + {d})/x^2"; string SlopeY => $"1 - {2 * d}x^(-3)";
        string TextD => $"root(3 ; {k * k * k}{Power(n)}) + {e}/x^2"; string SlopeD => Sum((new Fraction(k * n, 3), $"x^({n - 3}/3)"), (-2 * e, "x^(-3)"));
        string TextG => $"{(q == 1 ? "" : $"{q}")}sqrt(x) (x - {r})^2"; string SlopeG => Sum((new Fraction(5 * q, 2), "x^(3/2)"), (-3 * q * r, "x^(1/2)"), (new Fraction(q * r * r, 2), "x^(-1/2)"));
        static string Power(int n) => n == 1 ? "x" : $"x^{n}";
        string TangentLine => $"y = {Sum((M, "x"), (C0, ""))}"; string TextV => $"ax^2 + bx {(V0 < 0 ? "-" : "+")} {Math.Abs(V0)}";

        Plane plane; Curve cut, other; Region piece; Outline tangent; Spot contact; Name name, nameV, nameT; Shape sheet, blade, grip; Handle finger; LabChoice pattern, view; LabSlider place;
        double open = double.NaN;                            // Prove shows the gradient at this x only
        Question[] rules; Question line, first, second;

        public override string Id => "exam-calculus-rules";
        public override string Title => "The derivative guides the blade";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Write roots, fractions and brackets as powers of `x`, and then use the rules of differentiation. Use a derivative to find the equation of a tangent.";
        public override string[] Problem => new[]
        {
            "Bongani has a furniture workshop in Umlazi. A computer moves a machine that cuts patterns out of a sheet of wood. On the axes, 1 unit is 10 cm.",
            "The blade is flat, so it must always lie along the tangent to the pattern. If it does not, the wood breaks. That is why the computer needs the derivative of each pattern.",
            $"There are four patterns, for `x > 0`: `f(x) = {TextF}`, `y = {TextY}`, `y = {TextD}` and `g(x) = {TextG}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 7.2", "NSC November 2025 P1, question 8.2", "NSC May/June 2025 P1, question 8", "NSC November 2024 P1, question 8", "NSC May/June 2022 P1, question 8.2" };
        public override string Model => "The machine is much simpler than a real one, and a real cut is a few millimetres wide. The drawing is wider than the numbers say, so the blade looks less steep than it is.";
        public override string[] DataSheet => new[] { "`D_x[ax^n] = nax^(n-1)`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusWorkshop"; sheet = Scene.Shape("E9CFA0"); blade = Scene.Shape("475569"); grip = Scene.Shape(Steel);
            plane = new Plane(Scene, X0, X1, Y0, Y1, UX, 1, new V3(-(X0 + X1) / 2 * UX, Thick, -(Y0 + Y1) / 2), true) { StepX = 1, StepY = 1 };
            V3 a = plane.At(0, 0), z = plane.At(5, 6); sheet.Boxes(new[] { (new V3(a.X, 0.02, a.Z), new V3(z.X, Thick - 0.02, z.Z)) });
            blade.Boxes(new[] { (new V3(-0.5, 0.03, -0.05), new V3(0.5, 0.5, 0.05)) }); grip.Boxes(new[] { (new V3(-0.16, 0.5, -0.1), new V3(0.16, 0.95, 0.1)) });
            piece = plane.Region("B7793F", x => On(pattern.Index, x), 0, 5, 0.55); cut = plane.Curve(Cut, x => On(pattern.Index, x)); cut.Pixels = 4;
            tangent = plane.Line(Tangent); tangent.Pixels = 3.5; other = plane.Curve(Parabola, x => (u * x + W) * x + V0); other.Pixels = 3.5; contact = plane.Spot(Tangent, at, F(at), "K", 100); name = plane.Name("", 0, 0, 0); nameV = plane.Name("`v`", 0, 0, 0, Parabola); nameT = plane.Name("", 0, 0, 0, Tangent);

            pattern = Choice("pattern", "The pattern", new[] { "`f`", "`y`, a fraction", "`y`, with a cube root", "`g`" }, () => { Clear(); Fit(); });
            view = Choice("view", "Look from", new[] { "Straight above", "The side of the bench" });
            place = Slider("x", "`x` at the blade", 0, 5, 0.05, 1, "", () => { if (Math.Abs(place.Value - open) > 1e-9) open = double.NaN; }); place.Format = v => Text.Num(v);
            finger = plane.Grip("blade", "the blade", 1, 1, (x, y) => place.Set(x), 0.05, Steel);
            Ask(); Clear(); Fit();
            Formula = () => { int p = pattern.Index; return rules[p].Closed ? $"`{(p == 0 ? "f'(x)" : p == 3 ? "g'(x)" : "(dy)/(dx)")} = {new[] { SlopeF, SlopeY, SlopeD, SlopeG }[p]}`" : $"`{(p == 0 ? "f(x)" : p == 3 ? "g(x)" : "y")} = {new[] { TextF, TextY, TextD, TextG }[p]}`"; };
            Read("`x`", () => Text.Num(place.Value)); Read("Gradient of the blade", () => Known ? Text.Num(Slope(pattern.Index, place.Value), 3) : "?");
            Message = "Move the blade along the pattern. Where does it lie level?";
        }

        bool Known => Math.Abs(place.Value - open) < 1e-9 || (pattern.Index == 0 ? line : rules[pattern.Index]).Closed;

        void Choose()
        {
            do
            {
                s = Random.Next(2) * 2 - 1; b2 = -s * Random.Next(4, 8); b1 = s * Random.Next(3, 13); b0 = Random.Next(1, 6); at = 1 + Random.Next(3); u = (1 + Random.Next(2)) * (Random.Next(2) * 2 - 1); Range(0);
            } while (high[0] < 3.2 || at > high[0] - 0.3 || M == 0 || Math.Abs(M) > 5 || M == F(at) || F(at) < 1 || C0 == 0 || V0 == 0 || W == 0 || Math.Abs(V0) > 12 || !Level());
            c = 1 + Random.Next(2); d = 2 + Random.Next(4); k = 2 + Random.Next(2); n = 1 + Random.Next(2); e = 1 + Random.Next(2); (q, r) = new[] { (1, 3), (2, 2), (3, 2) }[Random.Next(3)];
            for (int p = 1; p < 4; p++) Range(p);
            ta = 1 + Random.Next(3); tb = 2 + Random.Next(4); tc = 2 + Random.Next(5);
        }

        /// <summary>There is a place on the sheet where the pattern f is level, away from its ends.</summary>
        bool Level() => Enumerable.Range(6, (int)(high[0] * 20) - 12).Any(i => Slope(0, i / 20.0) * Slope(0, (i + 1) / 20.0) <= 0);

        /// <summary>The part of a pattern that lies on the sheet, from x = 1 to both sides.</summary>
        void Range(int p)
        {
            bool Fits(int i) => i >= (p == 0 ? 0 : 1) && i <= 100 && On(p, i / 20.0) >= (p == 3 ? 0 : 0.15) && On(p, i / 20.0) <= 5.85;
            int a = 20, z = 20; if (!Fits(20)) { low[p] = high[p] = 0; return; } while (Fits(a - 1)) a--; while (Fits(z + 1)) z++; low[p] = a / 20.0; high[p] = z / 20.0; if (p == 0 && a > 0) high[p] = 0;
        }

        void Fit() { int p = pattern.Index; place.Min = low[p]; place.Max = high[p]; place.Value = Math.Max(low[p], Math.Min(high[p], place.Value)); }
        void Clear() { open = double.NaN; tangent.Visible = other.Visible = contact.Visible = nameV.Visible = nameT.Visible = false; }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 72); if (view.Index == 1) { Scene.Pitch = 42; Scene.Yaw = 14; Scene.Distance *= 1.12; Scene.Target += new V3(0, 0, -0.5); }
            int p = pattern.Index; double x = place.Value, y = On(p, x); cut.From = piece.From = low[p]; cut.To = piece.To = high[p];
            var foot = plane.At(x, y); double turn = -Math.Atan2(Slope(p, x), UX) * 180 / Math.PI; blade.At = grip.At = foot; blade.Turn = grip.Turn = new V3(0, turn, 0); blade.Scale = new V3(Math.Max(1.7, 74 * plane.Pixel), 1, 1);          // long enough to see its direction on a phone
            plane.Put(finger, x, y);
            contact.Name.Visible = contact.Visible; name.Text = p == 0 ? "`f`" : p == 3 ? "`g`" : "`y`"; name.To(high[p], On(p, high[p]));
            if (nameV.Visible) { double w = u > 0 ? Top() : Foot(); nameV.To(w, (u * w + W) * w + V0); }
        }
        /// <summary>A place near the edge of the window where the name of the parabola can stand.</summary>
        double Top() => Edge(v => v < Y1 - 0.6); double Foot() => Edge(v => v > 0.5);
        double Edge(Func<double, bool> inside) { double x = at; while (x < X1 - 0.5 && inside((u * x + W) * x + V0)) x += 0.05; return x; }

        Action Look(int p, double x, string say, bool show = false, Action also = null) => () => { pattern.Index = p; view.Index = 0; Clear(); Fit(); place.Value = Math.Max(low[p], Math.Min(high[p], x)); open = show ? place.Value : double.NaN; also?.Invoke(); Message = say; };
        void ShowTangent() { tangent.Points = plane.Ends(at, F(at), M); tangent.Visible = contact.Visible = nameT.Visible = true; var end = tangent.Points[M > 0 ? 0 : 1]; nameT.Text = $"`{TangentLine}`"; nameT.To(end.x + (at - end.x) * 0.25, end.y + (F(at) - end.y) * 0.25); nameT.Side = M > 0 ? -45 : 45; }
        void ShowBoth() { other.Visible = nameV.Visible = contact.Visible = true; if (line.Closed) { ShowTangent(); nameT.Visible = false; } }

        void Ask()
        {
            const string level = "Move the blade until it lies level. There your derivative must be 0, so you can test your answer.";
            string Checks(int p) => $"The derivative gives {Text.Num(Slope(p, 1), 3)} where x = 1, and that is the gradient of the blade there."; string x2 = c == 1 ? "x^2" : $"{c}x^2", root = $"{k}x^({n}/3)", front = q == 1 ? "" : $"{q}";
            var power = Sum((q, "x^(5/2)"), (-2 * q * r, "x^(3/2)"), (q * r * r, "x^(1/2)"));
            rules = new[]
            {
                new Question
                {
                    Number = "1.1.1", Concept = "Derivative of a cubic", Marks = 3, Level = 1, Uses = new[] { "x" }, Ask = $"Determine `f'(x)` if `f(x) = {TextF}`.",
                    Reply = Reply.Expression(SlopeF),
                    Slips =
                    {
                        new Slip { Code = "constant-stays", Typed = () => Sum((3 * s, "x^2"), (2 * b2, "x"), (b1 + b0, "")), Help = "How much does a constant change when `x` changes? Its derivative is 0." },
                        new Slip { Code = "not-multiplied", Typed = () => Sum((s, "x^2"), (b2, "x"), (b1, "")), Help = "Multiply by the old exponent, and then make the exponent 1 less." },
                        new Slip { Code = "exponent-kept", Typed = () => Sum((3 * s, "x^3"), (2 * b2, "x^2"), (b1, "x")), Help = "The exponent becomes 1 less." }
                    },
                    Working = () => new[] { $"`f(x) = {TextF}`", $"`f'(x) = {SlopeF}`" },
                    Show = Look(0, 1, level), Prove = Look(0, 1, Checks(0), true)
                },
                new Question
                {
                    Number = "1.1.2", Concept = "Derivative of a fraction with one term below the line", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = $"Determine `(dy)/(dx)` if `y = {TextY}`.",
                    Reply = Reply.Expression(SlopeY),
                    Slips =
                    {
                        new Slip { Code = "top-and-bottom", Typed = () => $"(3x^2 - {2 * c}x)/(2x)", Help = "You can't differentiate the top and the bottom on their own. First divide each term by `x^2`." },
                        new Slip { Code = "divided-one-term", Typed = () => $"1 - {2 * c}x", Help = "`x^2` divides EVERY term above the line." },
                        new Slip { Code = "exponent-up", Typed = () => $"1 - {2 * d}x^(-1)", Help = "The exponent becomes 1 less. What is `-2 - 1`?" },
                        new Slip { Code = "negative-exponent-sign", Typed = () => $"1 + {2 * d}x^(-3)", Help = $"Multiply {d} by the exponent `-2`." }
                    },
                    Working = () => new[] { $"`y = x^3/x^2 - {x2}/x^2 + {d}/x^2`", $"`y = x - {c} + {d}x^(-2)`", $"`(dy)/(dx) = 1 - {2 * d}x^(-3)`" },
                    Show = Look(1, 1, level), Prove = Look(1, 1, Checks(1), true)
                },
                new Question
                {
                    Number = "1.1.3", Concept = "Derivative of a cube root", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = $"Determine `D_x[{TextD}]`.",
                    Reply = Reply.Expression(SlopeD),
                    Slips =
                    {
                        new Slip { Code = "root-of-number", Typed = () => Sum((new Fraction(k * k * k * n, 3), $"x^({n - 3}/3)"), (-2 * e, "x^(-3)")), Help = $"The root is also a root of {k * k * k}. What is `root(3 ; {k * k * k})`?" },
                        new Slip { Code = "exponent-upside-down", Typed = () => Sum((new Fraction(3 * k, n), $"x^({3 - n}/{n})"), (-2 * e, "x^(-3)")), Help = $"`root(3 ; {Power(n)}) = x^({n}/3)`: the root goes below the line of the exponent." },
                        new Slip { Code = "negative-exponent-sign", Typed = () => Sum((new Fraction(k * n, 3), $"x^({n - 3}/3)"), (2 * e, "x^(-3)")), Help = $"Write `{e}/x^2` as `{(e == 1 ? "" : $"{e}")}x^(-2)`. Then multiply by the exponent `-2`." }
                    },
                    Working = () => new[] { $"`D_x[{TextD}]`", $"`= D_x[{root} + {(e == 1 ? "" : $"{e}")}x^(-2)]`", $"`= {SlopeD}`" },
                    Show = Look(2, 1, level), Prove = Look(2, 1, Checks(2), true)
                },
                new Question
                {
                    Number = "1.1.4", Concept = "Derivative of a product with a root", Marks = 4, Level = 3, Uses = new[] { "x" }, Ask = $"Determine `g'(x)` if `g(x) = {TextG}`.",
                    Reply = Reply.Expression(SlopeG),
                    Slips =
                    {
                        new Slip { Code = "factor-by-factor", Typed = () => $"{front}(x - {r}) x^(-1/2)", Help = "The derivative of a product is NOT the product of the derivatives. Multiply everything out first." },
                        new Slip { Code = "square-of-a-difference", Typed = () => Sum((new Fraction(5 * q, 2), "x^(3/2)"), (new Fraction(q * r * r, 2), "x^(-1/2)")), Help = $"`(x - {r})^2` has three terms." },
                        new Slip { Code = "not-differentiated", Typed = () => power, Help = "That is `g(x)` as powers of `x`. Now differentiate each term." }
                    },
                    Working = () => new[] { $"`g(x) = {front}x^(1/2) (x^2 - {2 * r}x + {r * r})`", $"`g(x) = {power}`", $"`g'(x) = {SlopeG}`" },
                    Show = Look(3, 1, level), Prove = Look(3, 1, Checks(3), true)
                }
            };
            Questions.AddRange(rules);

            string Coef(int n) => n == 1 ? "" : $"{n}"; string sizes = $"y = {Coef(ta)}tx^2 - {tb}t^2 x + {tc}x", byT = $"{Coef(ta)}x^2 - {2 * tb}tx";
            Questions.Add(new Question
            {
                Number = "1.1.5", Concept = "Derivative with respect to another letter", Marks = 2, Level = 2,
                Ask = $"Bongani cuts one pattern in many sizes. For a size `t`, the pattern is `{sizes}`. The computer needs to know how `y` changes when ONLY the size changes. Determine `(dy)/(dt)`.",
                Reply = Reply.Expression(byT),
                Slips =
                {
                    new Slip { Code = "wrong-letter", Typed = () => $"{2 * ta}tx - {tb}t^2 + {tc}", Help = "That is `(dy)/(dx)`. Here `t` changes and `x` stays the same, so treat `x` as a number." },
                    new Slip { Code = "other-letter-term", Typed = () => $"{Coef(ta)}x^2 - {2 * tb}tx + {tc}x", Help = $"`{tc}x` has no `t` in it. When only `t` changes, it is a constant, and its derivative is 0." },
                    new Slip { Code = "exponent-kept", Typed = () => $"{Coef(ta)}x^2 - {tb}tx", Help = "Multiply by the old exponent of `t`, and then make the exponent 1 less." }
                },
                Working = () => new[] { $"`{sizes}`", "`x` stays the same, so treat it as a number.", $"`(dy)/(dt) = {byT}`" },
                Show = Look(0, 1, "Only the size t changes here. Treat x as a number, just as the 5 in 5t is a number.")
            });

            Questions.Add(line = new Question
            {
                Number = "1.2", Concept = "Equation of the tangent to a cubic", Marks = 3, Level = 2, Ask = $"The blade slips where `x = {at}` on the pattern `f(x) = {TextF}`. It cuts straight on, along the tangent. Determine the equation of this tangent in the form `y = mx + c`.",
                Reply = Reply.Equation(TangentLine, "y"), Follow = FollowLine,
                Slips =
                {
                    new Slip { Code = "height-as-gradient", Typed = () => $"y = {Sum((F(at), "x"), (F(at) - F(at) * at, ""))}", Help = $"`f({at})` is the height of the point. The gradient is `f'({at})`." },
                    new Slip { Code = "height-as-c", Typed = () => $"y = {Sum((M, "x"), (F(at), ""))}", Help = "The gradient is right. `c` is the value of `y` where `x = 0`, and not at the point of contact." },
                    new Slip { Code = "sign-of-c", Typed = () => $"y = {Sum((M, "x"), (-C0, ""))}", Help = "The gradient is right. Substitute the point of contact again to find `c`." }
                },
                Working = () => new[] { $"`m = f'({at}) = {M}`", $"`f({at}) = {F(at)}`, so the point is `{Point(at, F(at))}`", $"`y - {Sub(F(at))} = {M}(x - {at})`", $"`{TangentLine}`" },
                Show = Look(0, at, $"The blade is at the point where x = {at}. You need two things: the point and the gradient there."), Prove = Look(0, at, "The green line touches the pattern at K and has the direction of the blade.", true, ShowTangent)
            });

            Questions.Add(first = new Question
            {
                Number = "1.3.1", Concept = "A common tangent: find a", Marks = 3, Level = 4, Ask = $"Another pattern is `v(x) = {TextV}`. The tangent of 1.2 is also a tangent to `v`, at the same point of contact, K. Calculate the value of `a`.",
                Reply = Reply.Exact($"{u}"), Follow = FollowFirst,
                Slips = { new Slip { Code = "gradient-only", Typed = () => new Fraction(M, 2 * at).ToString(), Help = $"`v'(x) = 2ax + b`. Did you leave out `b`? You need two equations: one from the gradient at K, and one from the coordinates of K." } },
                Working = () => new[]
                {
                    $"`v'(x) = 2ax + b`, and `v'({at}) = {M}`", $"`{2 * at}a + b = {M}` … (1)", $"`v({at}) = {F(at)}`: `{(at == 1 ? "" : $"{at * at}")}a + {(at == 1 ? "" : $"{at}")}b {(V0 < 0 ? "-" : "+")} {Math.Abs(V0)} = {F(at)}` … (2)",
                    $"From (1): `b = {M} - {2 * at}a`. Substitute in (2).", $"`{(at == 1 ? "" : $"{at * at}")}a + {(at == 1 ? "" : $"{at} * ")}({M} - {2 * at}a) {(V0 < 0 ? "-" : "+")} {Math.Abs(V0)} = {F(at)}`", $"`a = {u}`"
                },
                Show = Look(0, at, "The purple graph is v. At K the two patterns have the same height AND the same gradient. That gives two equations.", false, ShowBoth), Prove = Look(0, at, "The green line is a tangent to both patterns at K.", true, () => { ShowBoth(); ShowTangent(); nameT.Visible = false; })
            });
            Questions.Add(second = new Question
            {
                Number = "1.3.2", Concept = "A common tangent: find b", Marks = 1, Level = 2, Ask = "Hence write down the value of `b`.",
                Reply = Reply.Exact($"{W}"), Follow = FollowSecond,
                Working = () => new[] { $"`b = {M} - {2 * at}a = {M} - {2 * at}({u}) = {W}`" },
                Show = Look(0, at, "Use the equation that you made from the gradient at K.", false, ShowBoth)
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowLine()
        {
            if (!rules[0].Missed) return null; var own = Learners(rules[0].Typed, "x"); if (own == null) return null; double m = own.At(_ => at), y = F(at) - m * at;
            return Expr.Real(m) ? Reply.Equation($"y = {Neat(m)}x + ({Neat(y)})", "y") : null;
        }
        /// <summary>The tangent that the learner found in 1.2, when it is wrong.</summary>
        bool Own(out double m, out double y) { m = M; y = C0; if (!line.Missed) return false; var own = Learners(line.Typed, "x"); return own != null && IsLine(own, out m, out y); }
        Reply FollowFirst() => Own(out double m, out double y) ? Reply.Exact(Neat((V0 - y) / (at * at)), rounded: 2) : null;
        Reply FollowSecond()
        {
            if (!first.Closed) return null; bool own = Own(out double m, out _); if (!own) m = M; if (!own && !first.Missed) return null;
            var typed = Learners(first.Typed); return typed != null && Expr.Real(typed.Value) ? Reply.Exact(Neat(m - 2 * typed.Value * at), rounded: 2) : null;
        }
    }
}
