using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// A vertical mast TM with cables to three pegs P, Q and R on level ground. Two triangles lie on the ground, one is vertical, and a shade cloth is a sloping
    /// triangle. Lengths are found in letters, and at the end with numbers. The mast stands at the origin, and 1 unit is 2 m.
    /// </summary>
    public class ShadeMast : MathsProblem
    {
        const string Vertical = "1D4ED8", Amber = "B45309", Green = "047857", Purple = "7C3AED", Slate = "475569"; const double High = 6, Unit = 0.5;
        int r, yn; double hn, pqn, xn, tq, up, area;                                        // the angle at R; then the height, y, PQ and x with numbers, TQ, the height of the cloth, and its area
        bool numbers; LabSlider sx, sy, st; LabChoice view; TrigonometrySolid solid; TrigonometrySolid.Face[] faces; Prop mast; readonly Dictionary<char, Prop> pegs = new Dictionary<char, Prop>(); Question first, side, ground, second, angle, cloth;
        double H => numbers ? hn : High; double Yv => numbers ? yn : sy.Value; double Xv => numbers ? xn : sx.Value; double Theta => st.Value;

        public override string Id => "exam-trig-tower-letters";
        public override string Title => "The mast and the shade cloth";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Find lengths in three dimensions in letters: go from a vertical triangle to the triangles on the ground. Then use numbers.";
        public override string[] Problem => new[]
        {
            "A school in Mbombela puts up a mast in its park. TM is the vertical mast. Straight cables join its top T to three pegs P, Q and R. The points M, P, Q and R lie in the same horizontal plane.",
            "The mast is `h` metres high. The angle of depression of Q from T is `y`.",
            $"On the ground, `MP = MQ` and `M hat(P) Q = x`. Also, `M hat(Q) R = theta` and `M hat(R) Q = {r}°`.",
            "Lindiwe ties a flat shade cloth to T, P and Q. It covers `tri TPQ`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 8.2", "NSC May/June 2025 P2, question 8", "NSC May/June 2024 P2, question 7.2", "NSC November 2023 P2, question 7", "NSC November 2022 P2, question 7", "NSC May/June 2021 P2, question 7" };
        public override string Model => "The ground is perfectly level, and the cables are straight. A real shade cloth sags a little, and its edges are curved.";
        public override string[] DataSheet => new[] { "In any `tri ABC`: `a/(sin A) = b/(sin B) = c/(sin C)`", "Area of `tri ABC = 1/2 ab sin C`", "`sin(alpha + beta) = sin alpha cos beta + cos alpha sin beta`", "`sin 2 alpha = 2 sin alpha cos alpha`" };

        void Choose()
        {
            r = Random.Next(2) == 0 ? 30 : 60;
            do
            {
                hn = Random.Next(10, 17) / 2.0; yn = Random.Next(47, 63); pqn = Random.Next(50, 100) / 10.0; double c = pqn * Tan(yn) / (2 * hn); if (c >= 1) { xn = 0; continue; }
                xn = Arc(c); tq = hn / Sin(yn); up = Math.Sqrt(tq * tq - pqn * pqn / 4); area = pqn * up / 2;
            } while (xn < 40 || xn > 62 || yn % 5 == 0 || hn == High || Math.Abs(hn - pqn) < 0.3 || Math.Abs(xn - yn) < 2);
        }
        static double Arc(double cosine) => Math.Acos(cosine) * 180 / Math.PI;
        static V3 On(double far, double way) => new V3(far * Unit * Cos(way), 0, far * Unit * Sin(way));

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySchoolPark"; mast = Scene.Add("TrigonometryMast"); foreach (char c in "PQR") pegs[c] = Scene.Add("TrigonometryPeg");
            solid = new TrigonometrySolid(Scene, "TMPQRH") { Hidden = "H", Yaw = -24, Pitch = 17 }; faces = new[] { solid.Add("TMQ", Vertical, "vertical"), solid.Add("MPQ", "D97706", "horizontal", 0.5), solid.Add("MQR", Green, "horizontal", 0.32), solid.Add("TPQ", "9333EA", "sloping", 0.2) };
            solid.Join("TM", Red, () => numbers ? $"`{Fixed(hn, 1)}` m" : "`h`").Pixels = 3; foreach (var s in new[] { "MP", "MQ" }) solid.Join(s, Ink).Tick = true; solid.Join("PQ", Ink, () => numbers ? $"`{Fixed(pqn, 1)}` m" : ""); solid.Join("MR", Ink); solid.Join("QR", Ink);
            foreach (var s in new[] { "TP", "TQ" }) solid.Join(s, Slate, () => numbers && cloth.Closed ? $"`{Fixed(tq, 2)}` m" : ""); solid.Join("TR", Slate); var level = solid.Join("TH", "94A3B8"); level.Pixels = 1.6;
            solid.Square("TMQ", Vertical); solid.Angle("HTQ", Vertical, () => numbers ? $"`{yn}°`" : "`y`"); solid.Angle("TQM", Vertical, () => !first.Closed ? "" : numbers ? $"`{yn}°`" : "`y`");
            solid.Angle("MPQ", Amber, () => numbers && angle.Closed ? $"`{Fixed(xn, 2)}°`" : "`x`"); solid.Angle("MQR", Green, () => "`theta`"); solid.Angle("MRQ", Green, () => $"`{r}°`");
            view = Choice("view", "Look", new[] { "At the whole scene", "Straight at `tri TMQ` (vertical)", "Straight at `tri MPQ` (on the ground)", "Straight at `tri MQR` (on the ground)", "Straight at `tri TPQ` (sloping)" }, () => Message = About());
            Action moved = () => { numbers = false; Message = About(); }; sx = Slider("x", "Size of `x`, at P", 40, 65, 5, 50, "°", moved); sy = Slider("y", "Size of `y`, at T", 45, 65, 5, 50, "°", moved); st = Slider("theta", "Size of `theta`, at Q", 30, 60, 5, 45, "°", moved);

            Ask(); double Metres(string s) => solid.Length(s) / Unit; ReadAfter(first, "MQ", () => $"{Fixed(Metres("MQ"), 2)} m"); ReadAfter(side, "PQ", () => $"{Fixed(Metres("PQ"), 2)} m"); ReadAfter(second, "QR", () => $"{Fixed(Metres("QR"), 2)} m");
            Formula = Strip; Message = About(); Place();
        }

        string Strip()
        {
            string C(string colour, string text) => $"col({colour} ; {text})"; const string red = "F87171", blue = "7DB4FF", green = "4ADE9C", amber = "FBBF24"; string h = C(red, Num(H, 1)), y = C(blue, $"{Yv}°"), x = C(amber, $"{Num(Xv, 2)}°"), t = C(green, $"{Theta}°"); double mq = H / Tan(Yv);
            if (view.Index == 4) return cloth.Closed && numbers ? $"Area `= 1/2 * {Fixed(pqn, 1)} * {Fixed(up, 2)} = {Fixed(area, 1)}` m²" : "`TP = TQ`";
            if (view.Index == 3 && second.Closed) { double sum = r == 30 ? Math.Sqrt(3) * Sin(Theta) + Cos(Theta) : (Sin(Theta) + Math.Sqrt(3) * Cos(Theta)) / Math.Sqrt(3); return r == 30 ? $"`QR = ({h}(sqrt(3) sin {t} + cos {t}))/(tan {y}) = {Fixed(mq * sum, 2)}` m" : $"`QR = ({h}(sin {t} + sqrt(3) cos {t}))/(sqrt(3) tan {y}) = {Fixed(mq * sum, 2)}` m"; }
            if (view.Index == 2 && side.Closed && !(numbers && !angle.Closed)) return $"`PQ = (2 * {h} cos {x})/(tan {y}) = {Fixed(2 * mq * Cos(Xv), 2)}` m";
            if (view.Index == 1 && first.Closed) return $"`MQ = {h}/(tan {y}) = {Fixed(mq, 2)}` m";
            return numbers ? $"`{C(red, $"h = {Num(hn, 1)}")}` m, `{C(blue, $"y = {yn}°")}`, `PQ = {Fixed(pqn, 1)}` m" : $"`{C(red, "h")}`, `{C(amber, $"x = {Num(Xv)}°")}`, `{C(blue, $"y = {Yv}°")}`, `{C(green, $"theta = {Theta}°")}`";
        }
        string About() => new[]
        {
            "The mast is vertical. The amber triangle and the green triangle lie on the ground. The purple cloth is sloping. Look straight at each triangle.", "This triangle is vertical. The mast makes an angle of 90° with every line on the ground through M. The thin grey line at T is horizontal.",
            "You look down at the ground. This triangle is horizontal. The short marks show that `MP = MQ`.", "You look down at the ground. This triangle is horizontal, and it shares the side MQ with two other triangles.", "This is the cloth. Its plane is sloping, so M does not lie in it. The cables TP and TQ are equally long."
        }[view.Index];
        Action Look(int to, string say, bool values = false) => () => { view.Index = to; numbers = values; Message = say; };

        void Place()
        {
            double mq = H / Tan(Yv), mr = mq * Sin(Theta) / Sin(r), atQ = 272;
            solid.At['T'] = V3.Up * (H * Unit); solid.At['M'] = V3.Zero; solid.At['Q'] = On(mq, atQ); solid.At['P'] = On(mq, atQ - 180 + 2 * Xv); solid.At['R'] = On(mr, atQ + 180 - r - Theta); solid.At['H'] = solid.At['T'] + On(0.55 * mq, atQ);
        }
        protected override void Pose(double dt)
        {
            Place(); var face = view.Index == 0 ? null : faces[view.Index - 1]; solid.Update(face, view.Index == 1 ? "H" : ""); mast["Mast"].Scale = new V3(1, H * Unit, 1); mast["Head"].Move = new V3(0, H * Unit, 0); mast.Visible = face == null || face.Has("M"); mast["Mast"].Visible = mast["Head"].Visible = face == null || face.Has("T");
            foreach (var p in pegs) { p.Value.At = solid.At[p.Key]; p.Value.Visible = face == null || face.Has(p.Key.ToString()); }
        }

        /// <summary>An answer in letters that uses the learner's own wrong expression for an earlier one, or null.</summary>
        static Reply From(Question earlier, Func<string, string> with, string[] keys)
        {
            if (!earlier.Missed) return null; string own = earlier.Typed.Substring(earlier.Typed.LastIndexOf('=') + 1); try { Expr.Read(own); } catch (MathError) { return null; }
            return Reply.Expression(with(own)).With(keys);
        }

        void Ask()
        {
            string[] keys = { "h", "x", "y", "sin", "cos", "tan", "/", "^", "(", ")" };
            Questions.Add(first = new Question
            {
                Number = "1.1", Concept = "A length on the ground from a vertical triangle", Marks = 2, Level = 2, Ask = "Write the length of MQ in terms of `h` and `y`.", Reply = Reply.Expression("h/(tan y)").With("h", "y", "sin", "cos", "tan", "/", "(", ")"),
                Slips =
                {
                    new Slip { Code = "tan-upside-down", Typed = () => "h tan y", Help = "The angle of depression lies between the horizontal line at T and the cable TQ. Which angle in `tri TMQ` is equal to it?" }, new Slip { Code = "sin-for-tan", Typed = () => "h/(sin y)", Help = "That is the length of the cable TQ. MQ lies on the ground." },
                    new Slip { Code = "cos-for-tan", Typed = () => "h/(cos y)", Help = "TM lies opposite the angle at Q, and MQ lies next to it. Which ratio uses these two sides?" }, new Slip { Code = "no-ratio", Typed = () => "tan y", Help = "`tan y` is only a ratio. Write it as TM over MQ, and make MQ the subject." }
                },
                Working = () => new[] { "`T hat(Q) M = y` and `tan y = (TM)/(MQ) = h/(MQ)`", "`MQ = h/(tan y)`" }, Why = "The horizontal line at T is parallel to QM, so the angle of depression at T is equal to the angle of elevation at Q (alternate angles).",
                Show = Look(1, "The thin grey line at T is horizontal, so it is parallel to QM. `y` is the angle between this line and the cable. Which angle of the triangle is equal to it?"), Prove = Look(1, "The two angles `y` are equal. Move the slider for `y`. When `y` is larger, Q is nearer to the mast.")
            });

            Questions.Add(side = new Question
            {
                Number = "1.2", Concept = "Show that, with the sine rule and a double angle", Marks = 4, Level = 3, Ask = "Show that `PQ = (2h cos x)/(tan y)`. Put the lines in order, and leave out the two wrong lines.",
                Steps = new Steps
                {
                    Lines = new[] { "In `tri MPQ`: `M hat(Q) P = x`, so `P hat(M) Q = 180° - 2x`", "`(PQ)/(sin(180° - 2x)) = (MQ)/(sin x)`", "`PQ = (MQ sin 2x)/(sin x)`", "`PQ = (MQ * 2 sin x cos x)/(sin x) = 2MQ cos x`", "`PQ = 2 * h/(tan y) * cos x = (2h cos x)/(tan y)`" },
                    Extra = new[] { "`(PQ)/(sin x) = (MQ)/(sin(180° - 2x))`", "`PQ = (MQ * 2 sin x)/(sin x) = 2MQ`" }
                },
                Working = () => new[] { "`P hat(M) Q = 180° - 2x`, because `MP = MQ`. Sine rule: `(PQ)/(sin(180° - 2x)) = (MQ)/(sin x)`", "`sin(180° - 2x) = sin 2x`", "`sin 2x = 2 sin x cos x`, so `PQ = 2MQ cos x`", "`MQ = h/(tan y)`, so `PQ = (2h cos x)/(tan y)`" },
                Why = "MQ is the common side. You found it in the vertical triangle, and you use it in the triangle on the ground.",
                Show = Look(2, "`MP = MQ`. What do you know about the angles opposite these two sides? Which side lies opposite the angle at M?"), Prove = Look(2, "Move the sliders for `x` and `y`. The length of PQ in the scene is always the same as the value of the formula.")
            });

            Questions.Add(ground = new Question
            {
                Number = "1.3", Concept = "An area in letters", Marks = 3, Level = 3, Ask = "Write the area of `tri MPQ`, on the ground, in terms of `h`, `x` and `y`. Give your answer in its simplest form.", Reply = Reply.Expression("(h^2 sin 2x)/(2 tan^2 y)").With(keys),
                Follow = () => From(first, own => $"1/2 ({own})^2 sin(2x)", keys),
                Slips =
                {
                    new Slip { Code = "forgot-half", Typed = () => "(h^2 sin 2x)/(tan^2 y)", Help = "The area rule starts with a half." }, new Slip { Code = "angle-not-between", Typed = () => "(h^2 sin x)/(2 tan^2 y)", Help = "Which angle lies between MP and MQ? It is not `x`." },
                    new Slip { Code = "tan-not-squared", Typed = () => "(h^2 sin 2x)/(2 tan y)", Help = "MP and MQ are both `h/(tan y)`. Square the numerator and the denominator." }, new Slip { Code = "sign-of-reduction", Typed = () => "-(h^2 sin 2x)/(2 tan^2 y)", Help = "What is the sign of `sin(180° - 2x)`? An area can't be negative." },
                    new Slip { Code = "not-squared", Typed = () => "(h sin 2x)/(2 tan y)", Help = "The area rule needs two sides, MP and MQ. You used only one." }
                },
                Working = () => new[] { "Area of `tri MPQ = 1/2 * MP * MQ * sin P hat(M) Q`", "`= 1/2 * h/(tan y) * h/(tan y) * sin(180° - 2x)`", "`= (h^2 sin 2x)/(2 tan^2 y)`" },
                Show = Look(2, "You know MP and MQ in letters. Which angle lies between them? The area rule needs that angle."), Prove = Look(2, "In a right-angled triangle `sin 2x` is 1. Move `x` to 45° to see it: then the area is half of `MP * MQ`.")
            });

            string sum = $"sin(theta + {r}°)", root30 = "`(sqrt(3) sin theta + cos theta)/2`", root60 = "`(sin theta + sqrt(3) cos theta)/2`", goal = r == 30 ? "(h(sqrt(3) sin theta + cos theta))/(tan y)" : "(h(sin theta + sqrt(3) cos theta))/(sqrt(3) tan y)";
            Questions.Add(second = new Question
            {
                Number = "1.4", Concept = "Show that, with a compound angle", Marks = 5, Level = 3, Ask = $"Show that `QR = {goal}`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`Q hat(M) R =` [0] | sum of ∠s in Δ", "`(QR)/(sin Q hat(M) R) =` [1] | sine rule in `tri MQR`", "`sin Q hat(M) R =` [2] | reduction", "`=` [3] | compound angle", "`=` [4] | special angles", $"`:. QR = {goal}` | `MQ = h/(tan y)`" },
                    All = new[]
                    {
                        new Gap($"`180° - (theta + {r}°)`", $"`theta + {r}°`", $"`180° - (theta - {r}°)`") { Help = "The three angles of a triangle add up to 180°. Subtract both angles that you know." },
                        new Gap($"`(MQ)/(sin {r}°)`", "`(MQ)/(sin theta)`", $"`(MR)/(sin {r}°)`") { Help = "Put a side above the sine of the angle opposite it. Which angle lies opposite MQ?" },
                        new Gap($"`{sum}`", $"`-{sum}`", $"`cos(theta + {r}°)`") { Help = "`180° - A` lies in the second quadrant if A is acute. What happens to sin there?" },
                        new Gap($"`sin theta cos {r}° + cos theta sin {r}°`", $"`sin theta cos {r}° - cos theta sin {r}°`", $"`cos theta cos {r}° - sin theta sin {r}°`") { Help = "Look at the formula for `sin(alpha + beta)` on the information sheet." },
                        new Gap(r == 30 ? root30 : root60, r == 30 ? root60 : root30, "`(sqrt(2) sin theta + sqrt(2) cos theta)/2`") { Help = $"Write down `cos {r}°` and `sin {r}°`. Which one stands next to `sin theta`?" }
                    }
                },
                Working = () => new[]
                {
                    $"`Q hat(M) R = 180° - (theta + {r}°)`", $"`(QR)/(sin(180° - (theta + {r}°))) = (MQ)/(sin {r}°)`, so `QR = (MQ {sum})/(sin {r}°)`", $"`{sum} = sin theta cos {r}° + cos theta sin {r}°`", $"`= {(r == 30 ? root30 : root60).Trim('`')}`, and `sin {r}° = {Exact("sin", r)}`",
                    r == 30 ? "`QR = MQ (sqrt(3) sin theta + cos theta)`, and `MQ = h/(tan y)`" : "`QR = (MQ (sin theta + sqrt(3) cos theta))/(sqrt(3))`, and `MQ = h/(tan y)`"
                },
                Why = "`sin(180° - A) = sin A`, so the angle at M needs no other formula than the one for `sin(alpha + beta)`.",
                Show = Look(3, "This triangle has the side MQ too. You know two of its angles. Which side lies opposite the angle at M?"), Prove = Look(3, "Move the slider for `theta`. The length of QR in the scene is always the same as the value of the formula.")
            });

            double wrongHalf = pqn * Tan(yn) / hn, flipped = pqn / (2 * hn * Tan(yn)), given = pqn * Tan(yn) / (2 * hn); string data = $"`h = {Fixed(hn, 1)}` m, `y = {yn}°` and `PQ = {Fixed(pqn, 1)}` m";
            Questions.Add(angle = new Question
            {
                Number = "1.5", Concept = "An angle from the formula", Marks = 3, Level = 2, Unit = "°", Ask = $"It is further given that {data}. Calculate the size of `x`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(xn, 2),
                Slips =
                {
                    new Slip { Code = "sin-for-cos", Typed = () => Fixed(90 - xn, 2), Help = "The formula has `cos x`. Did you use `sin^-1` in place of `cos^-1`?" },
                    new Slip { Code = "tan-upside-down", Typed = () => Fixed(Arc(flipped), 2), Help = "To get `cos x` alone, multiply both sides by `tan y`." }, new Slip { Code = "ratio-only", Typed = () => Fixed(given, 2), Help = "That is `cos x`. Now find the angle." }
                },
                Working = () => new[] { $"`{Fixed(pqn, 1)} = (2 * {Fixed(hn, 1)} * cos x)/(tan {yn}°)`", $"`cos x = ({Fixed(pqn, 1)} * tan {yn}°)/(2 * {Fixed(hn, 1)}) = {Fixed(given, 4)}`", $"`x = {Fixed(xn, 2)}°`" },
                Show = Look(0, "The numbers stand in the scene now. Which formula of this problem has all four of `h`, `x`, `y` and PQ?", true), Prove = Look(2, "The scene has the numbers of this question now. PQ in the scene is as long as it must be.", true)
            });

            if (wrongHalf < 1) angle.Slips.Add(new Slip { Code = "forgot-two", Typed = () => Fixed(Arc(wrongHalf), 2), Help = "Look at the formula in 1.2 again. There is a 2 in front of `h`." });

            double T2(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero); double tq2 = T2(tq), half = pqn / 2, up2 = Math.Sqrt(tq2 * tq2 - half * half); var others = new List<double>();
            foreach (double s in new[] { tq, tq2 }) { double top = T2(Arc(1 - pqn * pqn / (2 * s * s))), low = T2(Arc(half / s)); others.AddRange(new[] { half * Math.Sqrt(s * s - half * half), half * T2(Math.Sqrt(s * s - half * half)), 0.5 * s * s * Sin(top), half * s * Sin(low) }); }
            Questions.Add(cloth = new Question
            {
                Number = "1.6", Concept = "The area of a sloping triangle", Marks = 3, Level = 4, Unit = "m²", Ask = $"Use the values in 1.5: {data}. Calculate the area of the shade cloth, `tri TPQ`. Round your answer to ONE decimal place.", Reply = Chained(area, 1, others),
                Slips =
                {
                    new Slip { Code = "mast-as-height", Typed = () => Fixed(half * hn, 1), Help = "The mast is not a height of `tri TPQ`, because M does not lie in the plane of the cloth. Start with the length of the cable TQ." }, new Slip { Code = "forgot-half", Typed = () => Fixed(2 * area, 1), Help = "The area of a triangle has a factor of a half." },
                    new Slip { Code = "cable-as-height", Typed = () => Fixed(half * tq, 1), Help = "TQ is not perpendicular to PQ. `tri TPQ` is isosceles: where does its height from T meet PQ?" }, new Slip { Code = "triangle-on-the-ground", Typed = () => Fixed(half * hn / Tan(yn) * Sin(xn), 1), Help = "That is the area of `tri MPQ`, on the ground. The cloth has its corner at T." }
                },
                Working = () => new[] { $"`TQ = h/(sin y) = {Fixed(hn, 1)}/(sin {yn}°) = {Fixed(tq, 2)}` m, and `TP = TQ`", $"The height from T meets PQ in the middle: height `= sqrt({Fixed(tq, 2)}^2 - {Fixed(half, 2)}^2) = {Fixed(up, 2)}` m", $"Area of `tri TPQ = 1/2 * {Fixed(pqn, 1)} * {Fixed(up, 2)} = {Fixed(area, 1)}` m²" },
                Why = "You can also find an angle of `tri TPQ` with the cosine rule, and then use the area rule.",
                Show = Look(4, "You look straight at the cloth. `MP = MQ`, so the cables TP and TQ are equally long too. In which vertical triangle can you calculate TQ?", true), Prove = Look(4, "This is the real shape of the cloth, with the lengths of the cables.", true)
            });
        }
    }
}
