using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Every reduction formula is one or two flips of the same right-angled triangle: over the y-axis, over the x-axis, or over
    /// the line y = x. The learner predicts the sine and cosine of the new angle, and then flips. The circle has a radius of 1, drawn 3 units large.
    /// </summary>
    public class ReductionMirrors : MathsActivity
    {
        const double Big = 3; const string Amber = "F59E0B", Violet = "7C3AED"; static readonly V3 Centre = new V3(0, 4.25, 0);
        class Way { public string Angle; public string Flips; public Func<double, double> To; public string Sin, Cos, Tan, X, Y; }
        // Y, X and D are the mirrors: the y-axis, the x-axis and the line y = x.
        static readonly Way[] Ways =
        {
            new Way { Angle = "180° - theta", Flips = "Y", To = t => 180 - t, Sin = "sin theta", Cos = "-cos theta", Tan = "-tan theta", X = "-a", Y = "b" },
            new Way { Angle = "180° + theta", Flips = "YX", To = t => 180 + t, Sin = "-sin theta", Cos = "-cos theta", Tan = "tan theta", X = "-a", Y = "-b" },
            new Way { Angle = "360° - theta", Flips = "X", To = t => 360 - t, Sin = "-sin theta", Cos = "cos theta", Tan = "-tan theta", X = "a", Y = "-b" },
            new Way { Angle = "-theta", Flips = "X", To = t => -t, Sin = "-sin theta", Cos = "cos theta", Tan = "-tan theta", X = "a", Y = "-b" },
            new Way { Angle = "90° - theta", Flips = "D", To = t => 90 - t, Sin = "cos theta", Cos = "sin theta", Tan = "1/(tan theta)", X = "b", Y = "a" },
            new Way { Angle = "90° + theta", Flips = "DY", To = t => 90 + t, Sin = "cos theta", Cos = "-sin theta", Tan = "-1/(tan theta)", X = "-b", Y = "a" }
        };
        static readonly string[] Guesses = { "`sin theta`", "`-sin theta`", "`cos theta`", "`-cos theta`" };

        Plane plane; LabSlider theta; LabChoice to, sine, cosine; Handle grip; Outline arm, legX, legY, small, wide; Spot p, q; Name nameA, nameNew, sideX, sideY; Prop mirrorX, mirrorY, mirrorD;
        Shape face, side1, side2, side3; double done; int aim; string drawn = ""; readonly HashSet<string> kept = new HashSet<string>(); string guess = ""; bool asking;

        public override string Id => "reduction-mirrors";
        public override string Title => "Flip the triangle";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Flip one right-angled triangle over mirrors, and find `sin` and `cos` of angles such as `180° - theta`, `-theta` and `90° + theta`.";
        public override string[] Method => new[]
        {
            "The blue side of the triangle is `a = cos theta`, and the green side is `b = sin theta`. The arm is 1 long.",
            "Choose a new angle. The mirrors show how the triangle will flip.",
            "Before you flip, predict: is each new ratio `sin theta` or `cos theta`, and is it positive or negative?",
            "Flip the triangle, check your prediction and record it. Then change `theta`, and see that it is true for every `theta`."
        };
        public override string Model => "`theta` stays between 5° and 85° here, so that you can see the triangle. The formulae are true for every size of `theta`.";
        public override string[] DataSheet => new[] { "On a circle with radius 1, the arm at an angle `A` ends at `(cos A ; sin A)`.", "`tan A = sin A/cos A`" };

        Way W => Ways[Math.Max(0, to.Index)]; double A => theta.Value; bool Chosen => to.Index >= 0; bool Flipped => Chosen && done >= W.Flips.Length - 1e-9 && aim > 0;

        protected override void Build()
        {
            Scene.Room = "TrigonometryHall"; Scene.Add("TrigonometryDial", Centre.X, Centre.Y, 0.1);
            mirrorY = Scene.Add("TrigonometryMirror", Centre.X, Centre.Y, 0); mirrorX = Scene.Add("TrigonometryMirror", Centre.X, Centre.Y, 0); mirrorX.Turn = new V3(0, 0, 90); mirrorD = Scene.Add("TrigonometryMirror", Centre.X, Centre.Y, 0); mirrorD.Turn = new V3(0, 0, -45);
            plane = new Plane(Scene, -1.22, 1.22, -1.22, 1.22, Big, Big, Centre) { Board = null, Grid = false, StepX = 1, StepY = 1 };
            var circle = plane.Circle(Grey, 0, 0, 1); circle.Pixels = 2; small = plane.Line(Red); small.Pixels = 2.5; wide = plane.Line(Violet); wide.Pixels = 2.5;
            arm = plane.Line(R); legX = plane.Line(X); legX.Pixels = 5; legY = plane.Line(Y); legY.Pixels = 5;
            p = plane.Spot(R, 1, 0, "`P(a ; b)`", 45); q = plane.Spot(Violet, 0, 0, "Q", 45); q.Pixels = 6; nameA = plane.Name("`theta`", 0, 0, 20, Red); nameNew = plane.Name("", 0, 0, 90, Violet); sideX = plane.Name("`a`", 0, 0, 270, X); sideY = plane.Name("`b`", 0, 0, 0, Y);
            face = Scene.Shape(Amber, 0.4, true); side1 = Scene.Shape(X, 1, true); side2 = Scene.Shape(Y, 1, true); side3 = Scene.Shape(Violet, 1, true);

            to = Choice("to", "1. Choose the new angle", Ways.Select(w => $"`{w.Angle}`").ToArray(), Fresh); to.Index = -1;
            sine = Choice("sine", "2. Its sine will be", Guesses, Ready); cosine = Choice("cosine", "3. Its cosine will be", Guesses, Ready); sine.Index = cosine.Index = -1;
            sine.Visible = cosine.Visible = () => Chosen && aim == 0 && !asking;
            var flip = Button("flip", "Flip the triangle", Flip, true); flip.Visible = () => Chosen && aim == 0 && !asking; flip.Enabled = () => sine.Index >= 0 && cosine.Index >= 0;
            theta = Slider("theta", "`theta`", 5, 85, 1, 30, "°"); theta.Visible = () => aim > 0 || !Chosen || asking;
            grip = plane.Grip("arm", "end of the arm", 1, 0, (x, y) => { if (x * x + y * y > 0.02) theta.Set(Math.Round(Math.Atan2(Math.Max(0, y), Math.Max(0, x)) * 180 / Math.PI)); }, 0, R);
            Formula = () => !Chosen || asking ? "`P(a ; b) = (cos theta ; sin theta)`" : Flipped ? $"`sin({W.Angle}) = {W.Sin}`" : $"`sin({W.Angle}) = ?`";
            Read("At `theta`", () => $"`{Point(Cos(A), Sin(A))}`"); Read("At the new angle", () => Flipped && !asking ? $"`{Point(Cos(W.To(A)), Sin(W.To(A)))}`" : "?");
            Table.Columns = new[] { new Column("Angle"), new Column("sin"), new Column("cos"), new Column("tan"), new Column("I predicted") }; Table.Needed = 4; Table.MaxRows = 6;
            Message = "Choose a new angle, such as `180° - theta`."; Ask();
        }

        void Fresh() { done = 0; aim = 0; sine.Index = cosine.Index = -1; asking = false; Message = $"Look at the mirror{(W.Flips.Length > 1 ? "s" : "")}. Where will the blue side `a` and the green side `b` lie? Predict the sine and the cosine."; }
        void Ready() { if (sine.Index >= 0 && cosine.Index >= 0) Message = "Flip the triangle and see if you are right."; }
        void Flip()
        {
            aim = W.Flips.Length; bool s = Guesses[sine.Index] == $"`{W.Sin}`", c = Guesses[cosine.Index] == $"`{W.Cos}`"; guess = s && c ? "both right" : s || c ? "one right" : "none right";
            string truth = $"`sin({W.Angle}) = {W.Sin}` and `cos({W.Angle}) = {W.Cos}`.";
            Message = (s && c ? "Both your predictions are right: " : s ? "Your sine is right, but look at the cosine again: " : c ? "Your cosine is right, but look at the sine again: " : "Look at the sides of the new triangle: ") + truth + " Record it.";
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Choose a new angle first."; return null; }
            if (!Flipped) { Message = Chosen ? "Predict and flip the triangle first." : "Choose a new angle first."; return null; }
            kept.RemoveWhere(k => !Table.Rows.Any(r => r[0].Text == k)); if (!kept.Add($"`{W.Angle}`")) { Message = "This angle is in your table already. Choose another one."; return null; }
            Message = Table.Rows.Count + 1 < 4 ? "Recorded. Choose another angle." : Table.Rows.Count + 1 < 6 ? "Recorded. You can answer the questions now, or finish all six angles." : "All six angles are done. Answer the questions.";
            return new Cell[] { $"`{W.Angle}`", $"`{W.Sin}`", $"`{W.Cos}`", $"`{W.Tan}`", guess };
        }

        /// <summary>The place of a point of the circle after so many flips; a half flip stands out of the board towards the viewer.</summary>
        V3 Place(double x, double y, double flips)
        {
            double z = 0;
            for (int i = 0; i < W.Flips.Length; i++)
            {
                double part = Math.Min(1, Math.Max(0, flips - i)); if (part <= 0) break; double turn = 180 * part, c = TrigonometryBoard.Cos(turn), s = TrigonometryBoard.Sin(turn);
                if (W.Flips[i] == 'Y') { double d = x; x = d * c; z = -Math.Abs(d) * s; }
                else if (W.Flips[i] == 'X') { double d = y; y = d * c; z = -Math.Abs(d) * s; }
                else { double along = (x + y) / 2, off = (x - y) / 2; z = -Math.Abs(off) * Math.Sqrt(2) * s; x = along + off * c; y = along - off * c; }
            }
            return Centre + new V3(x * Big, y * Big, z * Big - 0.06);
        }

        protected override void Tick(double dt)
        {
            plane.Fill(60, 58, 14); if (done < aim) done = Math.Min(aim, done + dt * 0.9);
            double x = Cos(A), y = Sin(A); plane.Put(grip, x, y); p.To(x, y); arm.To((0, 0), (x, y)); legX.To((0, 0), (x, 0)); legY.To((x, 0), (x, y));
            small.Points = Plane.Round(0, 0, 0.3, 0, A); nameA.To(0.3 * Cos(A / 2), 0.3 * Sin(A / 2)); nameA.Side = A / 2; p.Name.Side = A;
            string f = Chosen ? W.Flips : ""; mirrorX.Visible = f.Contains("X"); mirrorY.Visible = f.Contains("Y"); mirrorD.Visible = f.Contains("D");
            bool moving = Chosen && (aim > 0 || asking); face.Visible = side1.Visible = side2.Visible = side3.Visible = moving;
            bool there = Flipped; wide.Visible = there || Chosen; q.Visible = there; sideX.Visible = sideY.Visible = true;
            sideX.To(x / 2, 0); sideY.To(x, y / 2);
            if (Chosen) { double t = W.To(A), size = 0.46; wide.Points = Plane.Round(0, 0, size, 0, t); nameNew.Text = $"`{W.Angle}`"; double mid = Math.Abs(t) > 200 ? 150 : t < 0 ? t / 2 : Math.Max(t / 2, A + (t - A) / 2); nameNew.To(size * Cos(mid), size * Sin(mid)); nameNew.Side = mid; q.To(Cos(t), Sin(t)); q.Name.Text = asking ? "Q" : $"`Q({W.X} ; {W.Y})`"; q.Name.Side = t; }
            nameNew.Visible = Chosen;
            string key = $"{to.Index} {done:0.###} {A} {Scene.Pixel:0.#####} {moving}"; if (!moving || key == drawn) return; drawn = key;
            V3 o = Place(0, 0, done), foot = Place(x, 0, done), end = Place(x, y, done); double thick = 2.4 * Scene.Pixel;
            face.Set(new[] { o, foot, end }, new[] { 0, 1, 2 }); side1.Tube(new[] { o, foot }, thick); side2.Tube(new[] { foot, end }, thick); side3.Tube(new[] { o, end }, thick * 0.75);
        }

        // ---- the questions. A view shows a flipped triangle without its values.
        Action Look(string say, int way, double angle, bool flipped) => () => { to.Index = way; asking = true; theta.Value = angle; aim = flipped ? Ways[Math.Max(0, way)].Flips.Length : 0; done = 0; sine.Index = cosine.Index = -1; Message = say; };
        /// <summary>The way that takes a sharp angle to this one, for angles from −90° to 360°.</summary>
        static (int way, int small) Reduce(int angle) { int a = ((angle % 360) + 360) % 360; return a > 270 ? (2, 360 - a) : a > 180 ? (1, a - 180) : a > 90 ? (0, 180 - a) : (4, 90 - a); }

        void Ask()
        {
            string f = new[] { "sin", "cos", "tan" }[Random.Next(3)]; int angle; do angle = new[] { 30, 45, 60 }[Random.Next(3)] is int s && Random.Next(3) is int k ? k == 0 ? 180 - s : k == 1 ? 180 + s : 360 - s : 0; while (Exact(f, angle) == "1");
            var (way, sharp) = Reduce(angle); string value = Exact(f, angle), plain = Exact(f, sharp), sign = value.StartsWith("-") ? "-" : "";
            Questions.Add(new Question
            {
                Concept = "Special angle in another quadrant", Marks = 2, Level = 2, Ask = $"Determine the value of `{f} {angle}°` without a calculator.", Reply = Reply.Exact(value).With("/", "√", "−"),
                Slips = { new Slip { Code = "sign-in-quadrant", Typed = () => sign == "-" ? plain : "-" + plain, Help = $"The size is right. Is `{f}` positive or negative in the {Quadrant(angle)}?" } },
                Working = () => new[] { $"`{f} {angle}° = {f}({(way == 0 ? "180° -" : way == 1 ? "180° +" : "360° -")} {sharp}°)`", $"`= {sign}{f} {sharp}°`", $"`= {value}`" },
                Show = Look("Which small angle does the arm make with the x-axis at this place?", way, sharp, false), Prove = Look($"The flipped triangle has the same sides. Only the signs can change in the {Quadrant(angle)}.", way, sharp, true)
            });
            int big; string g; do { big = new[] { 390, 405, 420, 480, 495, 510, 570, 585, 600, 660, 675, 690 }[Random.Next(12)]; g = new[] { "sin", "cos", "tan" }[Random.Next(3)]; } while (Exact(g, big) == "1" || Exact(g, big) == value || g == f);
            bool minus = Random.Next(2) == 0; int whole = minus ? -(big % 360) : big; if (minus && whole > -90) { minus = false; whole = big; } string v2 = Exact(g, whole); var (way2, sharp2) = Reduce(whole);
            string first = minus ? $"`{g}({whole}°) = {g}({whole}° + 360°) = {g} {whole + 360}°`" : $"`{g} {whole}° = {g}({whole}° - 360°) = {g} {whole - 360}°`"; int inside = minus ? whole + 360 : whole - 360;
            string second = inside < 90 ? "This is a special angle in the first quadrant." : $"`= {(v2.StartsWith("-") ? "-" : "")}{g} {(inside > 270 ? 360 - inside : inside > 180 ? inside - 180 : 180 - inside)}°`";
            Questions.Add(new Question
            {
                Concept = "More than one turn, or a negative angle", Marks = 2, Level = 2, Ask = $"Determine the value of `{g}{(minus ? $"({whole}°)" : $" {whole}°")}` without a calculator.", Reply = Reply.Exact(v2).With("/", "√", "−"),
                Slips = { new Slip { Code = "sign-in-quadrant", Typed = () => v2.StartsWith("-") ? v2.Substring(1) : "-" + v2, Help = "The size is right. Add or subtract 360° first. In which quadrant is the arm then?" } },
                Working = () => new[] { first, second, $"`= {v2}`" },
                Show = Look("First add or subtract a whole turn of 360°. It brings the arm back to the same place.", -1, sharp2, false)
            });
            int c = 10 + Random.Next(31); if (c == 30) c = 32; var pick = new[] { ($"cos {90 + c}°", $"cos(90° + {c}°)", 5, "-k", "k"), ($"sin {180 + c}°", $"sin(180° + {c}°)", 1, "-k", "k"), ($"cos {90 - c}°", $"cos(90° - {c}°)", 4, "k", "-k"), ($"sin {360 - c}°", $"sin(360° - {c}°)", 2, "-k", "k") }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Co-functions in terms of k", Marks = 2, Level = 2, Ask = $"`sin {c}° = k`. Write `{pick.Item1}` in terms of `k`.", Reply = Reply.Expression(pick.Item4).With("k", "/", "√", "^", "(", ")", "−"),
                Slips = { new Slip { Code = "sign-of-k", Typed = () => pick.Item5, Help = "The size is right. Check the sign in the quadrant of the new angle." }, new Slip { Code = "cos-of-angle", Typed = () => "sqrt(1 - k^2)", Help = $"That is `cos {c}°`. Look again: does this flip swap the sides `a` and `b`?" } },
                Working = () => new[] { $"`{pick.Item1} = {pick.Item2}`", $"`= {(pick.Item4 == "k" ? "" : "-")}sin {c}° = {pick.Item4}`" },
                Show = Look($"Here θ = {c}°. The green side is k. Where will it lie after the flip?", pick.Item3, c, false), Prove = Look("Look where the green side k lies now, and on which side of the axis.", pick.Item3, c, true)
            });
            var pick2 = new[] { ($"cos {180 - c}°", 0, "-sqrt(1 - k^2)", "sqrt(1 - k^2)"), ($"tan {180 + c}°", 1, "k/sqrt(1 - k^2)", "sqrt(1 - k^2)/k"), ($"tan {360 - c}°", 2, "-k/sqrt(1 - k^2)", "k/sqrt(1 - k^2)"), ($"sin {90 + c}°", 5, "sqrt(1 - k^2)", "-sqrt(1 - k^2)") }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "The missing side in terms of k", Marks = 3, Level = 3, Ask = $"Again, `sin {c}° = k`. Write `{pick2.Item1}` in terms of `k`.", Reply = Reply.Expression(pick2.Item3).With("k", "/", "√", "^", "(", ")", "−"),
                Slips = { new Slip { Code = "sign-of-k", Typed = () => pick2.Item4, Help = pick2.Item1.StartsWith("tan 1") || pick2.Item1.StartsWith("tan 2") ? "`tan` is the opposite side divided by the adjacent side." : "The size is right. Check the sign in the quadrant of the new angle." }, new Slip { Code = "side-without-root", Typed = () => pick2.Item1.StartsWith("tan") ? "k/(1 - k)" : "1 - k", Help = "Use Pythagoras: the squares of the sides add up to 1." } },
                Working = () => new[] { "Triangle with hypotenuse 1 and opposite side `k`", "Adjacent side `= sqrt(1 - k^2)`", $"`{pick2.Item1} = {pick2.Item3}`" },
                Show = Look("The arm is 1 and the green side is k. How long is the blue side?", pick2.Item2, c, false), Prove = Look("The flip keeps the lengths of the sides.", pick2.Item2, c, true)
            });
            Simplify(); Mistake();
        }

        void Simplify()
        {
            (string text, int sign)[] sines = { ("sin(180° - x)", 1), ("sin(180° + x)", -1), ("sin(360° - x)", -1), ("sin(-x)", -1), ("cos(90° - x)", 1), ("cos(90° + x)", -1) }, cosines = { ("cos(180° - x)", -1), ("cos(180° + x)", -1), ("cos(360° - x)", 1), ("cos(-x)", 1), ("sin(90° - x)", 1), ("sin(90° + x)", 1) }, tans = { ("tan(180° - x)", -1), ("tan(180° + x)", 1), ("tan(360° - x)", -1), ("tan(-x)", -1) };
            var s = sines.OrderBy(_ => Random.Next()).ToArray(); var c = cosines.OrderBy(_ => Random.Next()).ToArray(); var t = tans[Random.Next(4)]; bool toSine = Random.Next(2) == 0;
            // sin sin/(tan cos) is sin x, and sin cos/(tan cos) is cos x, with a sign.
            var top = toSine ? new[] { s[0], s[1] } : new[] { s[0], c[1] }; int sign = top[0].sign * top[1].sign * t.sign * c[0].sign; string one = toSine ? "sin x" : "cos x", right = (sign < 0 ? "-" : "") + one;
            string Term(int k, string f) => k < 0 ? $"(-{f})" : f;
            Questions.Add(new Question
            {
                Concept = "Simplify to one ratio", Marks = 5, Level = 3, Ask = $"Simplify to a single trigonometric ratio of `x`: `({top[0].text} * {top[1].text})/({t.text} * {c[0].text})`", Reply = Reply.Expression(right).With("sin", "cos", "tan", "x", "−", "^", "/"),
                Slips = { new Slip { Code = "sign-lost", Typed = () => sign < 0 ? one : "-" + one, Help = "The ratio is right, but the sign is wrong. Count your minus signs." }, new Slip { Code = "co-function-missed", Typed = () => toSine ? "cos x" : "sin x", Help = "With 90° the ratio changes to its co-function. And write `tan x` as `sin x/cos x`." } },
                Working = () => new[] { $"`= ({Term(top[0].sign, "sin x")} * {Term(top[1].sign, toSine ? "sin x" : "cos x")})/({Term(t.sign, "tan x")} * {Term(c[0].sign, "cos x")})`", "`tan x = sin x/cos x`, so the bottom is " + $"`{(t.sign * c[0].sign < 0 ? "-" : "")}sin x`", $"`= ({(top[0].sign * top[1].sign < 0 ? "-" : "")}sin x * {one})/({(t.sign * c[0].sign < 0 ? "-" : "")}sin x) = {right}`" },
                Show = Look("Reduce one ratio at a time. Choose an angle above, and flip.", -1, 35, false)
            });
        }

        void Mistake()
        {
            int wrong = Random.Next(3); string who = new[] { "Naledi", "Sipho", "Ayesha", "Pieter" }[Random.Next(4)];
            string[] lines = { "`= sin(180° + 30°) + cos(360° - 60°) * tan(180° - 45°)`", wrong == 0 ? "`= sin 30° + cos 60° * (-tan 45°)`" : wrong == 1 ? "`= -sin 30° + (-cos 60°) * (-tan 45°)`" : "`= -sin 30° + cos 60° * tan 45°`", wrong == 0 ? "`= 1/2 + 1/2 * (-1)`" : wrong == 1 ? "`= -1/2 + (-1/2) * (-1)`" : "`= -1/2 + 1/2 * 1`", "`= 0`" };
            string[] why = { "`sin(180° + 30°) = -sin 30°`, because the arm is below the `x`-axis.", "`cos(360° - 60°) = cos 60°`, because the arm is on the right.", "`tan(180° - 45°) = -tan 45°`, because `x` is negative and `y` is positive." };
            Questions.Add(new Question
            {
                Concept = "Find the line with the mistake", Marks = 2, Level = 3, IsSolution = true, Ask = $"{who} works out `sin 210° + cos 300° * tan 135°` without a calculator. In which line is the first mistake?", Options = lines, Right = 1, Why = why[wrong] + " The right answer is `-1`.",
                Slips = { new Slip { Option = 0, Code = "blamed-the-split", Help = "Check it: do the two angles in each bracket give the angle in the question?" }, new Slip { Option = 2, Code = "blamed-the-values", Help = "These values of the special angles are right. Look one step earlier." }, new Slip { Option = 3, Code = "blamed-the-end", Help = "This follows from the line above it. Look earlier." } },
                Show = Look("Look at each of the three angles. In which quadrant is it?", 1, 30, false), Prove = Look(wrong == 0 ? "At 180° + 30° the green side points down." : wrong == 1 ? "At 360° − 60° the blue side still points to the right." : "At 180° − 45° the blue side points to the left.", wrong == 0 ? 1 : wrong == 1 ? 2 : 0, wrong == 0 ? 30 : wrong == 1 ? 60 : 45, true)
            });
        }
    }
}
