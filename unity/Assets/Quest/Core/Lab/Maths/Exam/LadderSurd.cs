using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A ladder of x + K metres reaches x metres up a wall, so its foot is √(2Kx + K²) metres from the wall. This distance must be x - D or D - x metres. A post on the
    /// ground stands at that distance. When it is negative, the post is on the other side of the wall: there the squares of the two sides are equal, but the sides are not.
    /// </summary>
    public class LadderSurd : MathsProblem
    {
        const string InkX = "1D4ED8", InkF = "B45309", InkR = "047857", InkL = "B91C1C", LightF = "FBBF24", LightR = "4ADE9C";
        /// <summary>The ladder is k longer than x. The right side is s(x - d). It is equal to the root at x = keep, and has the opposite sign at x = drop.</summary>
        static readonly (int k, int s, int d, int keep, int drop)[] Sets = { (1, 1, 7, 12, 4), (1, 1, 17, 24, 12), (2, 1, 7, 15, 3), (2, 1, 14, 24, 8), (1, -1, 7, 4, 12), (1, -1, 17, 12, 24), (2, -1, 14, 8, 24) };
        int k, s, d, keep, drop; double unit; bool posted, squares;
        LabSlider x; Shape wall, holes, ladder, foot, up, along, target, post, squareF, squareR; Sign signX, signF, signL, signR; Prop man; Question solve;

        public override string Id => "exam-algebra-ladder-surd";
        public override string Title => "The ladder at the fire station";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Solve equations with square roots. Find out why some answers must be rejected, even when the algebra has no mistake.";
        public override string[] Problem => new[]
        {
            "Firefighters in Kimberley practise at a high wall. Their ladder can be made longer and shorter. The ground is level, and the wall is vertical.",
            $"To reach a height of `x` metres, they make the ladder {k} m longer than `x`. The foot of the ladder is then `f` metres from the wall.",
            s == 1 ? $"Today the captain has a rule: the distance `f` must be {d} m less than the height `x`." : $"Today the captain has a rule: the distance `f` and the height `x` must add up to {d} m."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 1", "NSC May/June 2025 P1, question 1", "NSC November 2024 P1, question 1", "NSC May/June 2024 P1, question 1", "NSC November 2023 P1, question 1", "NSC November 2021 P1, question 1", "NSC November 2020 P1, question 1" };
        public override string Model => "A real ladder bends a little. It must also stand steeper than some ladders here: for safety, its foot is about 1 m from the wall for every 4 m of height.";
        public override string[] DataSheet => new[] { "Theorem of Pythagoras: `c^2 = a^2 + b^2`", "`(a - b)^2 = a^2 - 2ab + b^2`", "`sqrt(a)` is never negative." };

        string In => Poly("x", 2 * k, k * k); string Root => $"sqrt({In})"; string Right => s == 1 ? $"x - {d}" : $"{d} - x"; string Rule => $"{Root} = {Right}";
        double F => Math.Sqrt(2 * k * x.Value + k * k); double R => s * (x.Value - d);

        protected override void Build()
        {
            (k, s, d, keep, drop) = Sets[Random.Next(Sets.Length)]; int most = Math.Max(keep, drop) + 2; unit = 8.4 / most;
            Scene.Room = "AlgebraExamFireStation"; wall = Scene.Shape("D8CBB2"); holes = Scene.Shape("6B5D4A"); ladder = Scene.Shape("DC2626"); foot = Scene.Shape("334155"); up = Scene.Shape("2563EB"); along = Scene.Shape("F59E0B"); target = Scene.Shape("10B981"); post = Scene.Shape("10B981"); squareF = Scene.Shape("F59E0B", 0.55, true); squareR = Scene.Shape("10B981", 0.55, true);
            double top = 8.4 + 0.45; wall.Boxes(new[] { (new V3(0, 0, -1), new V3(0.4, top, 1.6)), (new V3(0.4, 0, 0.1), new V3(1.2, 1.2, 0.5)) }); holes.Boxes(Enumerable.Range(0, 4).Select(i => (new V3(-0.02, 1.1 + 2 * i, 0.75), new V3(0.42, 2.1 + 2 * i, 1.35))));
            man = Scene.Add("FunctionsPerson"); man["Shirt"].Colour = "F59E0B"; man.Scale = 1.15 * unit;
            Sign Tag(string c) { var g = Scene.Label("", 0, 0, 0, 0.2, c); g.Pixels = 16; return g; } signX = Tag(InkX); signF = Tag(InkF); signL = Tag(InkL); signR = Tag(InkR);
            x = Slider("x", "Height on the wall, `x`", 1, most, 0.5, s == 1 ? keep - 3 : keep + 3, "m"); Ask(); Open();
            Read("Height", () => $"{Num(x.Value)} m"); Read("Ladder", () => $"{Num(x.Value + k)} m"); ReadAfter(solve, "Foot to wall", () => $"{Num(F, 2)} m"); ReadAfter(solve, $"`{Right}`", () => $"{Num(R)}");
            Formula = () => !solve.Closed ? $"`\"ladder\" = x + {k}`" : $"`col({LightF} ; sqrt({Num(2 * k * x.Value + k * k)})) {(Math.Abs(F - R) < 1e-9 ? "=" : "!=")} col({LightR} ; {Num(R)})`";
            Message = "Move the slider. What happens to the foot of the ladder when it must reach higher?";
        }
        /// <summary>Until question 1.3 is closed, the green post stands there only in Show, and the learner can't slide to the place where the foot meets it.</summary>
        void Open() { bool free = solve.Closed || !posted; int most = Math.Max(keep, drop) + 2; x.Min = !free && s < 0 ? keep + 2 : 1; x.Max = !free && s > 0 ? keep - 2 : most; x.Value = Math.Max(x.Min, Math.Min(x.Max, x.Value)); }

        protected override void Pose(double dt)
        {
            Open(); bool open = solve.Closed; double f = F * unit, h = x.Value * unit, r = R * unit; var low = new V3(-f, 0.22, 0); var high = new V3(-0.03, h, 0); var step = high - low; int rungs = Math.Max(3, (int)Math.Round(step.Length / 0.36));
            V3 At(double part, double z) => low + step * part + new V3(0, 0, z);
            ladder.Tubes(new[] { -0.3, 0.3 }.Select(z => (IList<V3>)new[] { At(0, z), At(1, z) }).Concat(Enumerable.Range(0, rungs).Select(i => (IList<V3>)new[] { At((i + 0.5) / rungs, -0.3), At((i + 0.5) / rungs, 0.3) })), 0.045, 6);
            foot.Boxes(new[] { (new V3(-f - 0.28, 0.06, -0.42), new V3(-f + 0.2, 0.22, 0.42)), (new V3(-f - 0.36, 0, -0.5), new V3(-f - 0.12, 0.2, -0.36)), (new V3(-f - 0.36, 0, 0.36), new V3(-f - 0.12, 0.2, 0.5)) });
            up.Boxes(new[] { (new V3(0.12, 0, -1.06), new V3(0.28, h, -1)) }); along.Boxes(new[] { (new V3(-f, 0, -1.3), new V3(0, 0.05, -1.12)) });
            bool shown = open || posted; target.Visible = post.Visible = signR.Visible = shown; target.Boxes(new[] { (new V3(Math.Min(-r, 0), 0, -1.6), new V3(Math.Max(-r, 0) + 0.001, 0.05, -1.42)) }); post.Boxes(new[] { (new V3(-r - 0.05, 0, -1.56), new V3(-r + 0.05, 0.85, -1.46)) });
            bool sq = squares && open; squareF.Visible = squareR.Visible = sq; if (sq) { squareF.Boxes(new[] { (new V3(-f, 0, -1.75 - f), new V3(0, 0.03, -1.75)) }); double g = Math.Abs(r); squareR.Boxes(new[] { (new V3(Math.Min(-r, 0) + 0.06, 0.03, -1.69 - g), new V3(Math.Max(-r, 0) - 0.06, 0.06, -1.81)) }); }
            signX.Text = "`x`"; signX.At = new V3(0.75, h * 0.6, -1); signL.Text = $"`x + {k}`"; signL.At = At(0.55, -0.4) + new V3(-0.6, 0.2, 0); signF.Text = open ? $"`f = {Num(F, 2)}`" : "`f`"; signF.At = new V3(-f - 0.55, 0.35, -1.25); signR.Text = open ? $"`{Right} = {Num(R)}`" : $"`{Right}`"; signR.At = new V3(-r, 1.15, -1.5);
            man.At = new V3(-f - 0.9, 0, 0.9); man.Turn = new V3(0, 60, 0); Scene.Look(-0.5, 4.0, -0.3, 23, -14, 15);
        }
        Action Look(string say, Func<double> at, bool stands = false, bool square = false) => () => { posted = stands; squares = square; Open(); x.Value = Math.Max(x.Min, Math.Min(x.Max, at())); Message = say; };

        void Ask()
        {
            int side = s == 1 ? 1 : -1, back = Math.Abs(keep - d), off = Math.Abs(drop - d); string roots = $"x = {Math.Min(keep, drop)} or x = {Math.Max(keep, drop)}";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "An equation with a root from Pythagoras", Marks = 3, Level = 2, Ask = $"Show that `f = {Root}`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"`(x + {k})^2 = x^2 + f^2`", $"`{Poly("x", 1, 2 * k, k * k)} = x^2 + f^2`", $"`f^2 = {In}`", $"`f = {Root}`, because a distance is not negative" }, Extra = new[] { $"`x^2 + {k * k} = x^2 + f^2`" } },
                Why = $"The ladder is the hypotenuse, because the wall is vertical and the ground is level. The square of `x + {k}` has a middle term, `{2 * k}x`.", Show = Look($"The ladder, the wall and the ground make a triangle with a right angle. Which side is the hypotenuse?", () => (keep + drop) / 2.0)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A root is never negative", Marks = 2, Level = 1, Ask = $"The rule of the captain gives the equation `{Rule}`. A square root is never negative. For which values of `x` can the right side, `{Right}`, be equal to a square root? Write an inequality.", Reply = Reply.Interval(s == 1 ? $"x >= {d}" : $"x <= {d}"),
                Slips = { new Slip { Code = "zero-left-out", Typed = () => s == 1 ? $"x > {d}" : $"x < {d}", Help = "`sqrt(0) = 0`. So may the right side be 0?" }, new Slip { Code = "sign-turned", Typed = () => s == 1 ? $"x <= {d}" : $"x >= {d}", Help = $"Test a number. Is `{Right}` positive or negative there?" }, new Slip { Code = "looked-under-the-root", Typed = () => $"x >= -{new Fraction(k, 2)}", Help = "For these values the number under the root is not negative. But the question is about the right side of the equation." } },
                Working = () => new[] { $"`{Right} >= 0`", s == 1 ? $"`x >= {d}`" : $"`x <= {d}`" }, Show = Look($"The green post stands `{Right}` metres from the wall. Move `x`. When does it go to the other side of the wall?", () => d + side, true), Prove = Look($"At `x = {d}` the right side is 0, and the post is at the wall. {(s == 1 ? "For a smaller" : "For a larger")} `x` it is on the other side, because `{Right}` is negative.", () => d, true)
            });
            Questions.Add(solve = new Question
            {
                Number = "1.3", Concept = "Square both sides and test the roots", Marks = 4, Level = 3, Ask = $"Solve for `x`: `{Rule}`.", Reply = Reply.Values($"x = {keep}"),
                Slips = { new Slip { Code = "kept-both", Typed = () => roots, Help = $"Your algebra is right. Now put both values into `{Rule}`. Are the two sides equal each time?" }, new Slip { Code = "kept-the-wrong-one", Typed = () => $"x = {drop}", Help = $"Put this value into `{Right}`. What sign does it have?" } },
                Working = () => new[] { $"`{In} = ({Right})^2`", $"`{In} = {(s == 1 ? Poly("x", 1, -2 * d, d * d) : $"{d * d} - {2 * d}x + x^2")}`", $"`{Poly("x", 1, -2 * d - 2 * k, d * d - k * k)} = 0`", $"`{Factor("x", Math.Min(keep, drop))}{Factor("x", Math.Max(keep, drop))} = 0`, so `x = {Math.Min(keep, drop)}` or `x = {Math.Max(keep, drop)}`", $"Test: at `x = {drop}` the root is {off} and the right side is `-{off}`. At `x = {keep}` both are {back}. So only `x = {keep}`." },
                Show = Look("The foot of the ladder must stand at the green post. The slider can't go to that place, so use algebra.", () => s == 1 ? keep - 2 : keep + 2, true), Prove = Look($"At `x = {keep}` the foot of the ladder is at the green post. Both are {back} m from the wall.", () => keep, true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Why a root is rejected", Marks = 1, Level = 2, Ask = "After you square both sides, you get a quadratic equation with two roots. Why is one of them not a solution of the equation in 1.3?",
                Options = new[] { "There the two sides have opposite signs. Only their squares are equal.", "There the number under the root is negative.", "It is a negative number, and a height is positive.", "A quadratic equation from a square root always has one wrong root." },
                Why = $"At `x = {drop}` the left side is `sqrt({2 * k * drop + k * k}) = {off}`, and the right side is `-{off}`. Both squares are {off * off}, so squaring hides the minus sign.",
                Slips = { new Slip { Option = 1, Code = "under-the-root", Help = $"Put both roots into `{In}`. Is it negative?" }, new Slip { Option = 2, Code = "negative-root", Help = "Look at your two roots. Is one of them negative?" }, new Slip { Option = 3, Code = "always-one-wrong", Help = "Sometimes both roots are right, and sometimes none. That is why we test them." } },
                Show = () => Look(solve.Closed ? "The squares have sides that are as long as the two distances from the wall. Compare them, and look at the signs." : "The post is on the other side of the wall here. What does that say about the right side of the equation?", () => solve.Closed ? drop : d - side, true, true)(),
                Prove = Look($"Two equal squares, on different sides of the wall. The foot is {off} m from the wall, but `{Right} = -{off}`.", () => drop, true, true)
            });
            int p, q, b; do { p = Random.Next(1, 4); q = p + Random.Next(2, 5); b = Random.Next(1, 9); } while (p * q - b < 1 || p * q - b > 15 || b == p * p || b == q * q || p == 1 && b == 2); int c = q - p, m = p * q - b, good = p * p - b, bad = q * q - b;
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Get the root alone first", Marks = 4, Level = 3, Ask = $"This is another equation. Solve for `x`: `x + {c}sqrt(x + {b}) = {m}`.", Reply = Reply.Values($"x = {good}"),
                Slips = { new Slip { Code = "kept-both", Typed = () => $"x = {good} or x = {bad}", Help = "Your algebra is right. Now put both values into the first equation." }, new Slip { Code = "kept-the-wrong-one", Typed = () => $"x = {bad}", Help = "Put this value into the first equation. Is the left side equal to the right side?" } },
                Working = () => new[] { $"`{c}sqrt(x + {b}) = {m} - x`", $"`{c * c}(x + {b}) = {m * m} - {2 * m}x + x^2`", $"`{Poly("x", 1, -2 * m - c * c, m * m - c * c * b)} = 0`", $"`{Factor("x", good)}{Factor("x", bad)} = 0`, so `x = {good}` or `x = {bad}`", $"Test: at `x = {bad}` the left side is `{bad} + {c}({q}) = {bad + c * q}`, and not {m}. So only `x = {good}`." }
            });
            int u, v; do { u = Random.Next(2, 6); v = Random.Next(1, u); } while (u == 2); int a = u - v;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A root inside a root", Marks = 5, Level = 4, Ask = $"Solve for `x`: `sqrt({a}/sqrt(x) + {u * v}) = 1/sqrt(x)`.", Reply = Reply.Values($"x = 1/{u * u}"),
                Slips = { new Slip { Code = "kept-both", Typed = () => v == 1 ? $"x = 1/{u * u} or x = 1" : $"x = 1/{u * u} or x = 1/{v * v}", Help = "Can `1/sqrt(x)` be negative?" }, new Slip { Code = "stopped-at-k", Typed = () => $"x = {u}", Help = "Is that `x`, or is it `1/sqrt(x)`?" }, new Slip { Code = "upside-down", Typed = () => $"x = {u * u}", Help = $"If `1/sqrt(x) = {u}`, is `sqrt(x)` larger or smaller than 1?" }, new Slip { Code = "forgot-to-square", Typed = () => $"x = 1/{u}", Help = "That is the value of `sqrt(x)`. What is `x`?" } },
                Working = () => new[] { "Let `k = 1/sqrt(x)`.", $"`sqrt({(a == 1 ? "" : a + "")}k + {u * v}) = k`, so `{(a == 1 ? "" : a + "")}k + {u * v} = k^2`", $"`{Poly("k", 1, -a, -u * v)} = 0`", $"`{Factor("k", u)}{Factor("k", -v)} = 0`, so `1/sqrt(x) = {u}` or `1/sqrt(x) = -{v}`", $"`1/sqrt(x)` is positive, so `1/sqrt(x) = {u}` only.", $"`sqrt(x) = 1/{u}`, so `x = 1/{u * u}`" }
            });
        }
    }
}
