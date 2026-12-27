using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A lighthouse one unit from a straight harbour wall. Its beam reaches the wall at tan x. Another formula gives the same place, except where it
    /// divides by 0: there the light is still on the wall, but the formula has no value. The wall is the x-axis of the plane, and the lamp is at (0 ; -1).
    /// </summary>
    public class LighthouseIdentity : MathsProblem
    {
        const double Big = 2.6;
        bool cosines, minus, turnedBack; int near; string num, den, factor, m1, m2;         // the formula is num/den, and factor cancels
        int low, high; int[] zeros, bare; int kept, lost; string target; int a, b;           // LP - NP = a/b, or LP + NP = b/a

        Plane plane; Prop lamp; Outline front, back, lp, np, ln, arc, arrow; Spot p, n, l, goal; Name nameLP, nameNP, nameArc; LabSlider turn; double shown; bool second, marked, open;
        Question undefined;

        public override string Id => "exam-trig-prove-identity";
        public override string Title => "The beam of the lighthouse";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Two formulas give the place of a spot of light on a harbour wall. Prove that they are equal, and find the angles where one of them breaks down.";
        public override string[] Problem => new[]
        {
            "A small lighthouse stands in the water at L, in front of a long, straight harbour wall near Mossel Bay. N is the point of the wall that is nearest to L. We use the distance LN as 1 unit, and the wall is a number line with 0 at N.",
            "The lamp sends out two narrow beams in opposite directions: a front beam and a back beam. The front beam has turned through an angle `x`, clockwise from LN. One of the beams, or neither of them, reaches the wall. The spot of light on the wall is P.",
            "In the right-angled triangle LNP, `LN = 1`. So P is at the number `tan x` on the wall.",
            $"The computer of the lighthouse uses another formula for the place of P: `({num})/({den})`.",
            "Answer ALL the questions WITHOUT using a calculator."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 5.2", "NSC May/June 2024 P2, question 5.2", "NSC November 2023 P2, question 5.2", "NSC May/June 2023 P2, question 5.4", "NSC May/June 2022 P2, question 5.3" };
        public override string Model => "A real beam spreads out and becomes weaker with distance, and a real wall ends somewhere. Here the beams stay narrow and the wall is as long as you need.";
        public override string[] DataSheet => new[] { "`tan x = (sin x)/(cos x)`", "`sin^2 x + cos^2 x = 1`", "`sin 2x = 2sin x * cos x`", "`cos 2x = cos^2 x - sin^2 x`", "`cos 2x = 1 - 2sin^2 x`", "`cos 2x = 2cos^2 x - 1`" };

        void Choose()
        {
            // The factor is 2cos x + m or 2sin x + m. It is 0 at a special angle. m = 1 with cos, and m = -1 with sin, are in the activity.
            do { cosines = Random.Next(2) == 0; minus = Random.Next(2) == 0; near = new[] { 1, 2, 3 }[Random.Next(3)]; } while (near == 1 && minus != cosines);
            string size = near == 1 ? "" : $"sqrt({near}) ", sign = minus ? "-" : "+", f = cosines ? "cos" : "sin"; m1 = $"{sign} {size}sin x"; m2 = $"{sign} {size}cos x"; factor = $"2{f} x {sign} {(near == 1 ? "1" : $"sqrt({near})")}";
            num = cosines ? $"sin 2x {m1}" : $"1 - cos 2x {m1}"; den = cosines ? $"1 + cos 2x {m2}" : $"sin 2x {m2}";
            bool round = Random.Next(2) == 0; low = round ? 0 : -180; high = round ? 360 : 180;
            double k = (minus ? 1 : -1) * Math.Sqrt(near) / 2; var all = Enumerable.Range(low, high - low + 1).ToArray();
            bare = all.Where(t => t % 90 == 0 && t % 180 != 0).ToArray(); var gone = all.Where(t => Math.Abs((cosines ? Cos(t) : Sin(t)) - k) < 1e-9).ToArray(); zeros = bare.Concat(gone).OrderBy(t => t).ToArray();
            lost = gone[Random.Next(gone.Length)]; kept = lost + 180 <= high ? lost + 180 : lost - 180; target = Exact("tan", lost);
            (a, b) = new[] { (1, 2), (1, 3), (2, 3), (1, 4), (1, 5), (2, 5), (3, 4) }[Random.Next(7)]; turnedBack = Random.Next(2) == 0;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySeaWall"; lamp = Scene.Add("TrigonometryLighthouse", 0, 0, -Big);
            plane = new Plane(Scene, -2.6, 2.6, -2, 0.62, Big, Big, ground: true) { Grid = false, StepX = 1, StepY = 1, NameX = "", NameY = "", TextY = _ => "" };
            front = plane.Polygon("FACC15", "FDE047"); front.Alpha = 0.75; front.Pixels = 0; back = plane.Polygon("FACC15", "FDE047"); back.Alpha = 0.4; back.Pixels = 0;
            ln = plane.Line(X, (0, -1), (0, 0)); np = plane.Line(Y); lp = plane.Line(R); ln.Pixels = np.Pixels = lp.Pixels = 5; arc = plane.Line(Red); arc.Pixels = 2.5; arrow = plane.Line(Red); arrow.Arrow = true; arrow.Pixels = 4;
            goal = plane.Spot("7C3AED", Tan(lost), 0, $"`{target}`", 90); goal.Pixels = 10; goal.Open = true; p = plane.Spot(R, 0, 0, "P", 60); n = plane.Spot(X, 0, 0, "N", 110); l = plane.Spot(X, 0, -1, "L", 200);
            plane.Name("`1`", 0, -0.5, 180, X); nameLP = plane.Name("", 0, 0, 0, R); nameNP = plane.Name("", 0, 0, 90, Y); nameArc = plane.Name("`x`", 0, 0, 0, Red);
            turn = Slider("turn", "Turn the lamp: `x`", low, high, 5, 35, "°", () => { marked = false; Message = Say(); }); shown = 35;
            Read("`x`", () => $"`{Num(turn.Value, 1)}°`"); Read("P is at", () => Lit ? Num(Tan(turn.Value), 2) : "no P: parallel"); Read("The computer gives", () => !undefined.Closed ? "?" : zeros.Contains((int)Math.Round(turn.Value)) ? "no value" : Num(Tan(turn.Value), 2));
            Formula = () => second ? $"`{Left} = {Right}`" : $"`({num})/({den}) = tan x`"; First(); Second(); Plain(); Message = "Read the problem. Turn the lamp with the slider, and watch P on the wall.";
        }

        string Left => $"1/(cos x) {(turnedBack ? "+" : "-")} tan x"; string Right => $"(cos x)/(1 {(turnedBack ? "-" : "+")} sin x)";
        bool Lit => Cos(turn.Value) != 0;
        string Say() => !Lit ? "The beams are parallel to the wall, so they never reach it." : Cos(turn.Value) > 0 ? "The front beam reaches the wall at P." : "The front beam points away from the wall. The back beam reaches the wall at P.";
        void Plain() { turn.Value = shown = 35; second = marked = open = false; }
        Action Look(string say, double at, bool two = false, bool mark = false, bool hole = false) => () => { Plain(); turn.Value = at; second = two; marked = mark; open = hole; Message = say; };

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62, 8); shown += (turn.Value - shown) * Math.Min(1, dt * 6); if (Math.Abs(shown - turn.Value) < 0.2) shown = turn.Value; double u = Sin(shown), v = Cos(shown); lamp["Lamp"].Turn = new V3(0, -shown, 0);
            front.Points = Beam(u, v); back.Points = Beam(-u, -v); arrow.To((0.19 * u, -1 + 0.19 * v), (0.62 * u, -1 + 0.62 * v)); double place = Tan(shown); bool lit = Math.Abs(v) > 1e-9 && Math.Abs(place) < 2.59;
            p.Visible = np.Visible = lp.Visible = lit; if (lit) { p.To(place, 0); np.To((0, 0), (place, 0)); lp.To((0, -1), (place, 0)); }
            p.Open = open || undefined.Closed && zeros.Contains((int)Math.Round(shown)) && Math.Abs(shown - Math.Round(shown)) < 1e-6; goal.Visible = marked;
            arc.Points = Enumerable.Range(0, 41).Select(i => (0.42 * Sin(shown * i / 40), -1 + 0.42 * Cos(shown * i / 40))).ToArray(); arc.Visible = Math.Abs(shown) > 1;
            nameArc.To(0.42 * Sin(shown / 2), -1 + 0.42 * Cos(shown / 2)); nameArc.Side = 90 - shown / 2; nameArc.Visible = arc.Visible;
            nameLP.Visible = second && lit; nameNP.Visible = lit && Math.Abs(place) > 0.15; nameNP.Text = "`tan x`"; nameLP.Text = "`1/(cos x)`"; if (lit) { nameNP.To(place / 2, 0); nameLP.To(place / 2, -0.5); nameLP.Side = place > 0 ? -45 : 225; }
        }

        /// <summary>A beam from the lamp to the wall, or to the edge of the map. It is a little wider at its end.</summary>
        static (double x, double y)[] Beam(double u, double v)
        {
            double far = Math.Min(v > 1e-9 ? 1 / v : 99, Math.Min(v < -1e-9 ? -1 / v : 99, Math.Abs(u) > 1e-9 ? 2.6 / Math.Abs(u) : 99)), w = 0.022 + 0.018 * far;
            return new[] { (0.022 * v, -1 - 0.022 * u), (far * u + w * v, -1 + far * v - w * u), (far * u - w * v, -1 + far * v + w * u), (-0.022 * v, -1 + 0.022 * u) };
        }

        static string List(IEnumerable<int> angles) => string.Join(" or ", angles.Select(t => $"x = {t}°"));
        static string Shown(IEnumerable<int> angles) => string.Join(" or ", angles.Select(t => $"`x = {t}°`"));
        string Interval => $"`x elem [{low}° ; {high}°]`";

        void First()
        {
            string f = cosines ? "cos" : "sin", good = $"(sin x({factor}))/(cos x({factor}))", other = factor.Contains(" - ") ? factor.Replace(" - ", " + ") : factor.Replace(" + ", " - ");
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Prove an identity with double angles", Marks = 4, Level = 3, Ask = $"Prove that `({num})/({den}) = tan x`. Complete the proof.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Proof", "Reason" },
                    Rows = new[] { $"`\"LHS\" = ({num})/({den})` | given", "`sin 2x =` [0] | double angle", "`cos 2x =` [1] | double angle, in the form that takes the 1 away", "`\"LHS\" =` [2] | common factors", "`=` [3] | divide by the same factor", "`= tan x = \"RHS\"` | quotient identity" },
                    All = new[]
                    {
                        new Gap("`2sin x cos x`", "`2sin x`", "`cos^2 x - sin^2 x`") { Help = "`sin 2x` is `sin(x + x)`. Use the compound angle formula." },
                        cosines ? new Gap("`2cos^2 x - 1`", "`1 - 2cos^2 x`", "`2cos x`") { Help = "Test your form of `cos 2x` with `x = 0°`: `cos 0° = 1`." } : new Gap("`1 - 2sin^2 x`", "`2sin^2 x - 1`", "`1 - 2sin x`") { Help = "Test your form of `cos 2x` with `x = 0°`, and then with `x = 90°`." },
                        new Gap($"`{good}`", $"`(sin x({factor}))/(cos x({other}))`", $"`(cos x({factor}))/(sin x({factor}))`") { Help = "Multiply out the brackets to test your factors, above and below the line." },
                        new Gap("`(sin x)/(cos x)`", "`(cos x)/(sin x)`", "`sin x cos x`") { Help = "Which factor is the same above and below the line? What is left when you divide by it?" }
                    }
                },
                Why = $"`({(cosines ? $"2sin x cos x {m1}" : $"1 - (1 - 2sin^2 x) {m1}")})/({(cosines ? $"1 + 2cos^2 x - 1 {m2}" : $"2sin x cos x {m2}")}) = {good}`.",
                Show = Look("Both formulas must give the same place for P, for every turn of the lamp. Start with the side that has the double angles.", 35), Prove = Look("Turn the lamp. The two formulas give the same number, wherever both of them have a value.", 20)
            });
            Questions.Add(undefined = new Question
            {
                Number = "1.1.2", Concept = "Where an identity is undefined", Marks = 3, Level = 2, Ask = $"For which values of `x`, in the interval {Interval}, is the identity in question 1.1.1 undefined?", Reply = Reply.Values(List(zeros)).With("x", "=", "°", "or", "−"),
                Slips =
                {
                    new Slip { Code = "only-tan", Typed = () => List(bare), Help = $"There `tan x` is undefined. But the left side divides by `{den}`. When else is that equal to 0?" },
                    new Slip { Code = "only-factor", Typed = () => List(zeros.Except(bare)), Help = "Those values are right. But the denominator has two factors. Set the other factor equal to 0 too." },
                    new Slip { Code = "numerator-zero", Typed = () => List(new[] { low, low + 180, high }), Help = "There `sin x = 0`, so you divide 0 by a number, and that is allowed. Look at the denominator." }
                },
                Working = () => new[] { $"`{den} = cos x({factor}) = 0`", $"`cos x = 0`: {Shown(bare)}", $"`{f} x = {Exact(f, lost)}`: {Shown(zeros.Except(bare))}" },
                Show = Look("Two things can go wrong: the wall has no P, or the computer has to divide by 0. Look at the denominators.", 35), Prove = Look($"Here the beam does reach the wall, and `tan x` has a value. But the computer has to work out `0/0`. So the identity is undefined at `x = {lost}°`.", lost, hole: true)
            });
            Questions.Add(new Question
            {
                Number = "1.1.3", Concept = "Use an identity to solve, and test the values", Marks = 3, Level = 3, Ask = $"Hence, determine the value of `x` in the interval {Interval} for which `({num})/({den}) = {target}`.", Reply = Reply.Values(List(new[] { kept })).With("x", "=", "°", "or", "−"),
                Slips =
                {
                    new Slip { Code = "undefined-kept", Typed = () => List(new[] { kept, lost }), Help = "`tan x` has this value at both angles. But put both of them into the denominator of the left side." },
                    new Slip { Code = "undefined-chosen", Typed = () => List(new[] { lost }), Help = "Put this angle into the denominator of the left side. What do you get? `tan` has the same value at another angle too." }
                },
                Working = () => new[] { $"`tan x = {target}`", Shown(new[] { lost, kept }.OrderBy(t => t)), $"`{factor} = 0` at `x = {lost}°`, so the left side is undefined there. Only `x = {kept}°` is a solution." },
                Show = Look($"P must come to the purple ring, at `{target}`. Which turns of the lamp do that? Then test each angle in the formula of the computer.", 0, mark: true),
                Prove = Look($"At `x = {kept}°` P is in the ring and the formula has a value. At `x = {lost}°` P is there too, but the formula divides by 0.", kept, mark: true)
            });
        }

        void Second()
        {
            string s = turnedBack ? "+" : "-", o = turnedBack ? "-" : "+"; int h = a * a + b * b; double angle = Math.Acos(2.0 * a * b / h) * 180 / Math.PI;
            Fraction given = turnedBack ? new Fraction(b, a) : new Fraction(a, b), flipped = 1 / given, cos = new Fraction(2 * a * b, h), sin = new Fraction(b * b - a * a, h);
            Questions.Add(new Question
            {
                Number = "1.2.1", Concept = "Prove an identity with a fraction", Marks = 4, Level = 3, Ask = $"For `0° < x < 90°`, the front beam travels the distance `LP = 1/(cos x)`, and `NP = tan x`. Prove the identity `{Left} = {Right}`. Put the lines in order, starting with the left side. Two lines have mistakes: leave them out.",
                Steps = new Steps
                {
                    Lines = new[] { $"`\"LHS\" = 1/(cos x) {s} (sin x)/(cos x)`", $"`= (1 {s} sin x)/(cos x)`", $"`= (1 {s} sin x)/(cos x) * (1 {o} sin x)/(1 {o} sin x)`", $"`= (1 - sin^2 x)/(cos x(1 {o} sin x))`", $"`= (cos^2 x)/(cos x(1 {o} sin x))`", $"`= {Right} = \"RHS\"`" },
                    Extra = new[] { $"`\"LHS\" = 1/(cos x) {s} (cos x)/(sin x)`", $"`= (1 + sin^2 x)/(cos x(1 {o} sin x))`" }
                },
                Why = $"You may multiply by `(1 {o} sin x)/(1 {o} sin x)`, because that is 1. It makes a difference of two squares above the line.",
                Show = Look($"The brown side is LP and the green side is NP. Which side of the identity can you write with only `sin x` and `cos x`?", 40, true), Prove = Look("Both sides are the same for every place of P. When `cos x = 0` there is no P, and the identity is undefined.", 55, true)
            });
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "Use an identity to find a ratio", Marks = 4, Level = 4, Ask = $"At one moment `0° < x < 90°` and `LP {s} NP = {given}`. Hence, determine the value of `cos x`.", Reply = Reply.Exact(cos).With("/", "√", "−", "(", ")"),
                Slips =
                {
                    new Slip { Code = "sin-for-cos", Typed = () => sin.ToString(), Help = "That is `sin x`. The question asks `cos x`." }, new Slip { Code = "ratio-upside-down", Typed = () => (1 / cos).ToString(), Help = "That is the distance LP. How do you get `cos x` from it?" },
                    new Slip { Code = "sum-not-halved", Typed = () => (cos / 2).ToString(), Help = "When you add the two equations you get `2/(cos x)`, not `1/(cos x)`." }
                },
                Working = () => new[] { $"`{Right} = {given}`, so `(1 {o} sin x)/(cos x) = {flipped}`", $"`1/(cos x) {o} tan x = {flipped}`", $"Add: `2/(cos x) = {given} + {flipped} = {given + flipped}`", $"`cos x = {cos}`" },
                Show = Look($"You know `1/(cos x) {s} tan x`. Turn both sides of the identity upside down. What does that tell you about `1/(cos x) {o} tan x`?", 40, true),
                Prove = Look($"Here `LP = {1 / cos}` and `NP = {sin / cos}`. So `LP {s} NP = {given}` and `LP {o} NP = {flipped}`.", angle, true)
            });
        }
    }
}
