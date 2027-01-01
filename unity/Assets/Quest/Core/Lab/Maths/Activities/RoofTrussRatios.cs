using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10. A carpenter sets the pitch of a roof truss. The rafter AB is the hypotenuse, the rise BC is the side opposite θ and the
    /// run AC is the side adjacent to it, with the right angle at C. The learner builds four roofs from clues about the sides, and finds the
    /// special angles 30°, 45° and 60°, and their exact ratios. 1 unit is 1 m.
    /// </summary>
    public class RoofTrussRatios : MathsActivity, IGrade10
    {
        static readonly string[] Ratios = { "sin", "cos", "tan", "cosec", "sec", "cot" };
        class Roof { public string Clue; public int Angle; }
        Roof[] roofs; int roof; bool secret;
        Plane plane; Outline rafter, rise, run, corner, arc, post; Name nameA, nameB, nameC, nameTheta, nameRise, nameRun, nameRafter; Handle grip;
        LabSlider theta, length; LabChoice ratio;

        public override string Id => "roof-truss-ratios";
        public override string Title => "Pitch the roof";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Set the rafter of a roof truss, and see how the sides of a right-angled triangle give `sin`, `cos`, `tan` and their reciprocals `cosec`, `sec` and `cot`. Find the exact ratios of 30°, 45° and 60°.";
        public override string[] Method => new[]
        {
            "The rafter `AB` is the hypotenuse. The rise `BC` is opposite `theta`, and the run `AC` is adjacent to `theta`. The right angle is at `C`.",
            "Drag the red grip at `B`, or use the sliders. The angle moves in steps of 5°.",
            "Read the clue for a roof. Set the roof, and record it. You need four roofs.",
            "Choose the ratio that the formula shows. Make the rafter longer: does the ratio change?"
        };
        public override string Model => "A real truss has more pieces of wood inside it, and the rafter hangs over the wall. Here only the triangle of the rafter, the rise and the run is drawn.";
        public override string[] DataSheet => new[]
        {
            "`sin theta = (opposite)/(hypotenuse)`, `cos theta = (adjacent)/(hypotenuse)`, `tan theta = (opposite)/(adjacent)`",
            "`cosec theta = 1/(sin theta)`, `sec theta = 1/(cos theta)`, `cot theta = 1/(tan theta)`"
        };

        double A => theta.Value; double L => length.Value; double Run => L * Cos(A); double Rise => L * Sin(A);
        string F => Ratios[ratio.Index];
        /// <summary>The value of a ratio at an angle in degrees.</summary>
        public static double Of(string f, double degrees) => f == "sin" ? Sin(degrees) : f == "cos" ? Cos(degrees) : f == "tan" ? Tan(degrees) : 1 / Of(f == "cosec" ? "sin" : f == "sec" ? "cos" : "tan", degrees);

        protected override void Build()
        {
            Scene.Room = "TrigonometryWorkshop";
            plane = new Plane(Scene, -0.6, 12.6, -0.6, 9.6) { StepX = 1, StepY = 1, BoardAlpha = 0.85, NameX = "`x` (m)", NameY = "`y` (m)" };
            run = plane.Line(X); run.Pixels = 6; rise = plane.Line(Y); rise.Pixels = 6; rafter = plane.Line(R); rafter.Pixels = 8; post = plane.Line("94A3B8"); post.Pixels = 3; post.Dashed = true;
            corner = plane.Line(Ink); corner.Pixels = 1.5; arc = plane.Line(Red); arc.Pixels = 2.5;
            nameA = plane.Name("A", 0, 0, 225); nameB = plane.Name("B", 0, 0, 45); nameC = plane.Name("C", 0, 0, 315); nameTheta = plane.Name("`theta`", 0, 0, 0, Red);
            nameRise = plane.Name("", 0, 0, 0, Y); nameRun = plane.Name("", 0, 0, 270, X); nameRafter = plane.Name("", 0, 0, 120, R);

            theta = Slider("theta", "Pitch `theta`", 5, 85, 5, 35, "°"); theta.Format = v => secret ? "?" : Num(v) + "°";
            length = Slider("length", "Rafter `AB`", 2, 12, 1, 8, "m");
            ratio = Choice("ratio", "The formula shows", Ratios.Select(r => $"`{r} theta`").ToArray());
            Button("back", "Back to the roofs", () => { secret = false; Clue(); }, true).Visible = () => secret;
            grip = plane.Grip("rafter", "top of the rafter", 0, 0, (x, y) => { double t = Math.Round(Turn(x, y) / 5) * 5; if (t >= 5 && t <= 85) theta.Set(t); length.Set(Math.Max(2, Math.Min(12, Math.Round(Math.Sqrt(x * x + y * y))))); }, 0, Red);

            Formula = () =>
            {
                if (secret) return $"`{F} theta = ?`";
                var (top, under, inkT, inkU) = F == "sin" ? ("BC", "AB", LightY, LightR) : F == "cos" ? ("AC", "AB", LightX, LightR) : F == "tan" ? ("BC", "AC", LightY, LightX)
                    : F == "cosec" ? ("AB", "BC", LightR, LightY) : F == "sec" ? ("AB", "AC", LightR, LightX) : ("AC", "BC", LightX, LightY);
                double Side(string s) => s == "AB" ? L : s == "BC" ? Rise : Run;
                return $"`{F} theta = col({inkT} ; {top})/col({inkU} ; {under}) = col({inkT} ; {Num(Side(top), 2)})/col({inkU} ; {Num(Side(under), 2)}) = {Num(Of(F, A), 2)}`";
            };
            Read("Pitch", () => secret ? "?" : $"`theta = {Num(A)}°`");
            Read("Rise BC", () => secret ? "?" : $"{Num(Rise, 2)} m");
            Read("Run AC", () => secret ? "?" : $"{Num(Run, 2)} m");
            Read("Rafter AB", () => $"{Num(L)} m");
            Table.Columns = new[] { new Column("Roof"), new Column("`theta`", "°", 0), new Column("`sin theta`"), new Column("`cos theta`"), new Column("`tan theta`") }; Table.Needed = 4; Table.MaxRows = 4;
            roofs = new[]
            {
                new Roof { Angle = 30, Clue = "the rise `BC` is half as long as the rafter `AB`" },
                new Roof { Angle = 45, Clue = "the rise `BC` is as long as the run `AC`" },
                new Roof { Angle = 60, Clue = "the run `AC` is half as long as the rafter `AB`" },
                new Roof { Angle = new[] { 15, 20, 25 }[Random.Next(3)] }
            };
            roofs[3].Clue = $"a flat carport roof with `tan theta` = {Num(Tan(roofs[3].Angle), 2)}";
            roofs = roofs.OrderBy(_ => Random.Next()).ToArray();
            Clue(); Ask();
        }

        void Clue() => Message = roof > 3 ? "All four roofs are recorded. Look at the table: which rows have exact values? Then answer the questions." : $"Roof {roof + 1} of 4: set a roof where {roofs[roof].Clue}. Then record it.";

        protected override void Tick(double dt)
        {
            if (Rise > 9.2) length.Value = Math.Floor(9.2 / Sin(A));                     // the top of the rafter stays on the board
            plane.Fill(66, 64); bool narrow = Scene.ScreenWide < 520;
            double cx = Run, by = Rise;
            run.To((0, 0), (cx, 0)); rise.To((cx, 0), (cx, by)); rafter.To((0, 0), (cx, by)); post.To((cx, by), (2 * cx, 0)); post.Visible = 2 * cx < 12.5;
            double c = Math.Min(0.5, Math.Min(cx, by) / 3); corner.To((cx - c, 0), (cx - c, c), (cx, c));
            double size = Math.Min(1.4, cx / 2); arc.Points = Plane.Round(0, 0, size, 0, A); nameTheta.To(size * 1.5 * Cos(A / 2), size * 1.5 * Sin(A / 2)); nameTheta.Side = A / 2;
            nameA.To(0, 0); nameB.To(cx, by); nameC.To(cx, 0); plane.Put(grip, cx, by);
            nameRise.To(cx, by / 2); nameRun.To(cx / 2, 0); nameRafter.To(cx / 2, by / 2);
            string Say(string side, double v, bool hide) => narrow ? (hide ? "?" : $"{Num(v, narrow ? 1 : 2)} m") : hide ? side : $"{side} {Num(v, 2)} m";
            nameRise.Text = Say("opposite", Rise, secret); nameRun.Text = Say("adjacent", Run, secret); nameRafter.Text = Say("hypotenuse", L, false);
        }

        protected override Cell[] Measure()
        {
            if (secret) { Message = "Go back to the roofs first."; return null; }
            if (roof > 3) { Message = "All four roofs are recorded."; return null; }
            var want = roofs[roof];
            if (Math.Round(A) != want.Angle)
            {
                Message = want.Angle == 30 ? $"Not yet. Here `BC/AB = {Num(Rise / L, 2)}`. Half as long means `BC/AB = 0,5`."
                    : want.Angle == 45 ? $"Not yet. Here `BC/AC = {Num(Rise / Run, 2)}`. Equal sides mean `BC/AC = 1`."
                    : want.Angle == 60 ? $"Not yet. Here `AC/AB = {Num(Run / L, 2)}`. Half as long means `AC/AB = 0,5`."
                    : $"Not yet. Here `tan theta = BC/AC = {Num(Tan(A), 2)}`. The carport needs {Num(Tan(want.Angle), 2)}.";
                return null;
            }
            var row = new Cell[] { want.Clue, A, Sin(A), Cos(A), Tan(A) }; roof++;
            string why = want.Angle == 30 ? "`sin 30° = 1/2` exactly, for every length of the rafter." : want.Angle == 45 ? "`tan 45° = 1` exactly: the triangle is isosceles." : want.Angle == 60 ? "`cos 60° = 1/2` exactly, for every length of the rafter." : "This angle has no simple exact ratios, so use a calculator for it.";
            Clue(); Message = $"Recorded. {why} " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, double angle, double rafterLength = 8, int show = 0, bool hide = false) => () => { secret = hide; theta.Value = angle; length.Value = rafterLength; ratio.Index = show; Message = say; };

        /// <summary>Expressions in special angles, with their exact value, the lines of the memo, and a common wrong answer with its help.</summary>
        static readonly (string ask, string value, string[] lines, string wrong, string help)[] Specials =
        {
            ("(sin 30° + cos 60°)/tan 45°", "1", new[] { "`= (1/2 + 1/2)/1`", "`= 1`" }, "1/2", "Add the two halves first. Then divide by `tan 45°`."),
            ("sin^2 60° + cos 45° * sin 45°", "5/4", new[] { "`= (sqrt(3)/2)^2 + sqrt(2)/2 * sqrt(2)/2`", "`= 3/4 + 2/4 = 5/4`" }, "sqrt(3)/2 + 1/2", "`sin^2 60°` means `(sin 60°)^2`. Square the value."),
            ("cosec 60° * cot 30° + cos 45° * cosec 45°", "3", new[] { "`= 2/sqrt(3) * sqrt(3) + sqrt(2)/2 * 2/sqrt(2)`", "`= 2 + 1 = 3`" }, "5/3", "`cot 30° = 1/(tan 30°) = sqrt(3)`, not `1/sqrt(3)`."),
            ("sec^2 30° - tan^2 30°", "1", new[] { "`= (2/sqrt(3))^2 - (1/sqrt(3))^2`", "`= 4/3 - 1/3 = 1`" }, "11/3", "`sec 30° = 1/(cos 30°)`, not `1/(sin 30°)`."),
            ("(tan 60° * cos 30°)/sin 30°", "3", new[] { "`= (sqrt(3) * sqrt(3)/2)/(1/2)`", "`= (3/2)/(1/2) = 3`" }, "3/4", "Dividing by `1/2` is the same as multiplying by 2."),
            ("4 sin 30° * cos^2 30° - cot^2 60°", "7/6", new[] { "`= 4 * 1/2 * (sqrt(3)/2)^2 - (1/sqrt(3))^2`", "`= 3/2 - 1/3 = 7/6`" }, "-3/2", "`cot 60° = 1/(tan 60°) = 1/sqrt(3)`."),
            ("(cos^2 45° + sin^2 30°) * sec 60°", "3/2", new[] { "`= ((sqrt(2)/2)^2 + (1/2)^2) * 2`", "`= (1/2 + 1/4) * 2 = 3/2`" }, "3/8", "`sec 60° = 1/(cos 60°) = 2`. Multiply by 2."),
            ("tan^2 60° - 2 sin 30° * sec 60°", "1", new[] { "`= (sqrt(3))^2 - 2 * 1/2 * 2`", "`= 3 - 2 = 1`" }, "sqrt(3) - 2", "`tan^2 60°` means `(tan 60°)^2`. Square the value."),
        };

        void Ask()
        {
            // 1. A reciprocal ratio from two sides
            var triples = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17), (7, 24, 25), (24, 7, 25) };
            var (opp, adj, hyp) = triples[Random.Next(triples.Length)]; string f1 = new[] { "cosec", "sec", "cot" }[Random.Next(3)];
            Fraction want1 = f1 == "cosec" ? new Fraction(hyp, opp) : f1 == "sec" ? new Fraction(hyp, adj) : new Fraction(adj, opp);
            Fraction own = f1 == "cosec" ? new Fraction(opp, hyp) : f1 == "sec" ? new Fraction(adj, hyp) : new Fraction(opp, adj);
            Fraction swap = f1 == "cosec" ? new Fraction(hyp, adj) : f1 == "sec" ? new Fraction(hyp, opp) : new Fraction(opp, adj);
            double angle1 = Math.Atan2(opp, adj) * 180 / Math.PI;
            Questions.Add(new Question
            {
                Concept = "A reciprocal ratio from two sides", Marks = 3, Level = 2, Ask = $"In `tri ABC`, `hat(C) = 90°`, `AC = {adj}` and `BC = {opp}`. Determine `{f1} A` without a calculator.", Reply = Reply.Exact(want1).With("/", "√"),
                Slips =
                {
                    new Slip { Code = "ratio-not-reciprocal", Typed = () => own.ToString(), Help = $"That is `{(f1 == "cosec" ? "sin" : f1 == "sec" ? "cos" : "tan")} A`. `{f1} A` is 1 divided by it." },
                    new Slip { Code = "wrong-side", Typed = () => swap.ToString(), Help = f1 == "cot" ? "`cot A` is the adjacent side over the opposite side." : $"`{f1} A` uses the hypotenuse and the side {(f1 == "cosec" ? "opposite" : "adjacent to")} `A`." }
                },
                Working = () => new[] { $"`AB^2 = {adj}^2 + {opp}^2 = {hyp * hyp}`, so `AB = {hyp}`", f1 == "cosec" ? $"`cosec A = (AB)/(BC) = {want1}`" : f1 == "sec" ? $"`sec A = (AB)/(AC) = {want1}`" : $"`cot A = (AC)/(BC) = {want1}`" },
                Show = Look("This roof has the same angle as the triangle. Which side is opposite θ, and which is the hypotenuse?", angle1, 10, Array.IndexOf(Ratios, f1), true),
                Prove = Look("The sides are 10/" + hyp + " as long as in the question, so the ratio is the same.", angle1, 10, Array.IndexOf(Ratios, f1))
            });

            // 2. Special angles without a calculator
            var s = Specials[Random.Next(Specials.Length)];
            Questions.Add(new Question
            {
                Concept = "Special angles without a calculator", Marks = 4, Level = 2, Ask = $"Without a calculator, determine the value of `{s.ask}`.", Reply = Reply.Exact(s.value, simplest: true).With("/", "√"),
                Slips = { new Slip { Code = "special-angle", Typed = () => s.wrong, Help = s.help } },
                Working = () => s.lines,
                Show = Look("Set the roofs of 30°, 45° and 60°. Which sides are equal, or half as long?", 45, 8, 2), Prove = Look("In this roof the rise is half the rafter: sin 30° = 1/2.", 30, 8, 0)
            });

            // 3. A calculator, in degrees
            int p = 2 + Random.Next(4), a = 5 * (4 + Random.Next(11)), c = 5 * (2 + Random.Next(14));
            double v3 = p * Cos(a) - 1 / Cos(c), rad = p * Math.Cos(a) - 1 / Math.Cos(c), asCos = p * Cos(a) - Cos(c);
            Questions.Add(new Question
            {
                Concept = "Evaluate with a calculator", Marks = 2, Level = 1, Ask = $"Use a calculator to determine `{p} cos {a}° - sec {c}°`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(v3, 2),
                Slips =
                {
                    new Slip { Code = "radians", Typed = () => Fixed(rad, 2), Help = "Your calculator is in radians. Set it to degrees (DEG) first." },
                    new Slip { Code = "sec-as-cos", Typed = () => Fixed(asCos, 2), Help = $"`sec {c}° = 1/(cos {c}°)`. There is no sec key: divide 1 by `cos {c}°`." }
                },
                Working = () => new[] { $"`= {p} cos {a}° - 1/(cos {c}°)`", $"`= {Fixed(v3, 2)}`" },
                Show = Look("Choose sec θ in the formula: it is the hypotenuse over the adjacent side, so it is 1 divided by cos θ.", c, 8, 4), Prove = Look($"At {c}° the formula shows sec θ.", c, 8, 4)
            });

            // 4. One ratio from another, with a sketch
            var (y0, x0, r0) = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) }[Random.Next(6)];
            int kind = Random.Next(3);      // 0: cos > 0 and sin < 0 (fourth), 1: cos < 0 and tan > 0 (third), 2: cos < 0 and sin > 0 (second)
            int x4 = kind == 0 ? x0 : -x0, y4 = kind == 2 ? y0 : -y0; string cond = kind == 0 ? "`sin theta < 0`" : kind == 1 ? "`tan theta > 0`" : "`sin theta > 0`";
            Fraction sin4 = new Fraction(y4, r0), tan4 = new Fraction(y4, x4), want4 = sin4 + tan4, flipped = new Fraction(-y4, r0) + new Fraction(-y4, x4);
            Questions.Add(new Question
            {
                Concept = "One ratio from another, with a sketch", Marks = 4, Level = 2, Ask = $"`{r0} cos theta = {x4}` and {cond}. Use a sketch to determine `sin theta + tan theta` without a calculator.", Reply = Reply.Exact(want4, simplest: true).With("/", "−", "√"),
                Slips =
                {
                    new Slip { Code = "sign-of-y", Typed = () => flipped.ToString(), Help = $"In which quadrant is the arm? {(kind == 2 ? "Above" : "Below")} the `x`-axis, `y` is {(kind == 2 ? "positive" : "negative")}." },
                    new Slip { Code = "tan-upside-down", Typed = () => (sin4 + new Fraction(x4, y4)).ToString(), Help = "`tan theta = y/x`." }
                },
                Working = () => new[] { $"`x = {x4}` and `r = {r0}`", $"`y^2 = {r0}^2 - {Sub(x4)}^2 = {y0 * y0}`, so `y = {y4}`", $"`sin theta + tan theta = {sin4} + {Sub(tan4)} = {want4}`" },
                Show = Look("Draw the angle on paper. The roof only shows the size of the sides, not their signs.", Math.Atan2(y0, x0) * 180 / Math.PI, 10, 0, true),
                Prove = Look($"The sides {x0}, {y0} and {r0} belong to this triangle. The signs come from the quadrant.", Math.Atan2(y0, x0) * 180 / Math.PI, 10, 0)
            });

            // 5. A simple equation for 0° to 90°
            string f5 = new[] { "sin", "cos", "tan" }[Random.Next(3)]; int k5 = 2 + Random.Next(8), m5 = f5 == "tan" ? 1 + Random.Next(12) : 1 + Random.Next(k5 - 1); if (m5 == k5) m5 = 1;
            double q5 = (double)m5 / k5, t5 = (f5 == "sin" ? Math.Asin(q5) : f5 == "cos" ? Math.Acos(q5) : Math.Atan(q5)) * 180 / Math.PI;
            double wrong5 = f5 == "tan" ? Math.Atan((double)k5 / m5) * 180 / Math.PI : double.NaN;
            var slips5 = new List<Slip> { new Slip { Code = "radians", Typed = () => Fixed(t5 * Math.PI / 180, 2), Help = "Your calculator is in radians. Set it to degrees (DEG), and work out the angle again." } };
            if (f5 == "tan") slips5.Add(new Slip { Code = "fraction-upside-down", Typed = () => Fixed(wrong5, 2), Help = $"Divide by {k5} first: `tan theta = {m5}/{k5}`." });
            Questions.Add(new Question
            {
                Concept = "An equation for 0° to 90°", Marks = 2, Level = 2, Unit = "°", Ask = $"Solve for `theta` if `{k5} {f5} theta = {m5}` and `0° <= theta <= 90°`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(t5, 2),
                Working = () => new[] { $"`{f5} theta = {m5}/{k5}`", $"`theta = {Fixed(t5, 2)}°`" },
                Show = Look($"Choose {f5} θ in the formula, and turn the roof until it shows {Num(q5, 2)}.", 45, 8, Array.IndexOf(Ratios, f5)), Prove = Look("Here the ratio is right. The slider moves in steps of 5°, so this is only close to the answer.", Math.Round(t5 / 5) * 5, 8, Array.IndexOf(Ratios, f5))
            }.With(slips5));

            // 6. A reciprocal ratio and an angle that is changed
            int form = Random.Next(3); string ask6; double t6, not6, wrong6; string[] lines6; string help6, code6;
            if (form == 0)
            {   // p cot 2θ = q: tan 2θ = p/q
                int pp = 1 + Random.Next(5), qq = 1 + Random.Next(6); if (pp == qq) qq++; double two = Math.Atan((double)pp / qq) * 180 / Math.PI; t6 = two / 2; not6 = two; wrong6 = Math.Atan((double)qq / pp) * 90 / Math.PI;
                ask6 = $"`{(pp == 1 ? "" : pp.ToString())} cot 2theta = {qq}`"; lines6 = new[] { $"`tan 2theta = {pp}/{qq}`", $"`2theta = {Fixed(two, 2)}°`", $"`theta = {Fixed(t6, 2)}°`" }; code6 = "cot-as-tan"; help6 = "`cot 2theta = 1/(tan 2theta)`, so `tan 2theta` is the fraction upside down.";
            }
            else if (form == 1)
            {   // p sec θ − q = 0: cos θ = p/q
                int pp = 2 + Random.Next(8), qq = pp + 1 + Random.Next(7); t6 = Math.Acos((double)pp / qq) * 180 / Math.PI; not6 = double.NaN; wrong6 = Math.Asin((double)pp / qq) * 180 / Math.PI;
                ask6 = $"`{pp} sec theta - {qq} = 0`"; lines6 = new[] { $"`sec theta = {qq}/{pp}`", $"`cos theta = {pp}/{qq}`", $"`theta = {Fixed(t6, 2)}°`" }; code6 = "sec-as-sin"; help6 = "`sec theta = 1/(cos theta)`. Use `cos^-1`, not `sin^-1`.";
            }
            else
            {   // cosec(θ + k) = m: sin(θ + k) = 1/m
                int kk = 10 * (1 + Random.Next(2)); double mm = new[] { 1.2, 1.25, 1.4, 1.5, 1.6 }[Random.Next(5)], whole = Math.Asin(1 / mm) * 180 / Math.PI; t6 = whole - kk; not6 = whole; wrong6 = Math.Asin(mm / 10) * 180 / Math.PI - kk;
                ask6 = $"`cosec(theta + {kk}°) = {Num(mm)}`"; lines6 = new[] { $"`sin(theta + {kk}°) = 1/{Num(mm)}`", $"`theta + {kk}° = {Fixed(whole, 2)}°`", $"`theta = {Fixed(t6, 2)}°`" }; code6 = "forgot-the-shift"; help6 = "";
            }
            var slips6 = new List<Slip>();
            if (form == 0) slips6.Add(new Slip { Code = "not-halved", Typed = () => Fixed(not6, 2), Help = "That is `2theta`. Divide by 2 to get `theta`." });
            if (form == 2) slips6.Add(new Slip { Code = "forgot-the-shift", Typed = () => Fixed(not6, 2), Help = $"That is `theta + {ask6.Split('+')[1].Split('°')[0].Trim()}°`. Subtract to get `theta`." });
            if (form != 2) slips6.Add(new Slip { Code = code6, Typed = () => Fixed(wrong6, 2), Help = help6 });
            Questions.Add(new Question
            {
                Concept = "An equation with a reciprocal ratio", Marks = 3, Level = 3, Unit = "°", Ask = $"Solve for `theta` if {ask6} and `0° < theta < 90°`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(t6, 2),
                Working = () => lines6,
                Show = Look("First write the reciprocal ratio as sin, cos or tan. Which ratio is 1 divided by the one in the question?", 45, 8, form == 0 ? 5 : form == 1 ? 4 : 3), Prove = Look("Near this angle the formula shows the value of the equation.", Math.Max(5, Math.Min(85, Math.Round((form == 0 ? not6 : form == 2 ? not6 : t6) / 5) * 5)), 8, form == 0 ? 5 : form == 1 ? 4 : 3)
            }.With(slips6));

            // 7. sin 2θ is not 2 sin θ
            int t7 = new[] { 20, 25, 30, 35, 40 }[Random.Next(5)];
            Questions.Add(new Question
            {
                Concept = "sin 2θ is not 2 sin θ", Marks = 2, Level = 1, Uses = new[] { "theta" }, Ask = $"Set the roof to `theta = {t7}°` and read `sin theta`. Then set it to `{2 * t7}°`. Which statement is true?",
                Options = new[] { "`sin 2theta != 2 sin theta`: when the angle doubles, the ratio does not double", "`sin 2theta = 2 sin theta` for every angle", "`sin 2theta = 2 sin theta`, but only for angles smaller than 45°", "`sin 2theta = sin^2 theta`" },
                Right = 0, Why = $"`sin {t7}° = {Num(Sin(t7), 2)}`, so `2 sin {t7}° = {Num(2 * Sin(t7), 2)}`. But `sin {2 * t7}° = {Num(Sin(2 * t7), 2)}`.",
                Slips = { new Slip { Option = 1, Code = "ratio-doubles", Help = "Compare the two readings of sin θ. Is the second one twice as large?" }, new Slip { Option = 2, Code = "ratio-doubles", Help = "Try it at 30°: `sin 60°` and `2 sin 30°`." } },
                Show = Look("Read sin θ here. Then set the roof to twice this angle.", t7, 8, 0), Prove = Look($"sin {2 * t7}° is {Num(Sin(2 * t7), 2)}, not twice {Num(Sin(t7), 2)}.", 2 * t7, 8, 0)
            });
        }
    }

    static class Grade10Slips
    {
        /// <summary>Adds slips that were made before the question.</summary>
        public static Question With(this Question q, IEnumerable<Slip> slips) { q.Slips.AddRange(slips); return q; }
    }
}
