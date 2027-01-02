using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, equations and inequalities. A school plans a concert: the stage, the tickets and the budget give a quadratic
    /// equation, two equations at once, an exponential equation and inequalities. The board shows the stage, the two ticket lines, or a
    /// number line, depending on the question.
    /// </summary>
    public class ConcertTickets10 : MathsProblem, IGrade10
    {
        enum View { Stage, Tickets, Line }
        int gap, breadth, all, adult, learner, adults, bas, power, k5, h5, e5, x5, lo6, hi6, m6;
        View view; Plane plane; Outline stage, lineA, lineB, axis, shade, axisA, axisL; Spot meet, end5; Name side1, side2, areaName, nameA, nameB, endName, nameAxisA, nameAxisL;
        LabSlider x; Question solveStage, together, inequality;

        public override string Id => "exam-g10-equations-concert-tickets";
        public override string Title => "The school concert";
        public override string Topic => "Equations and inequalities";
        public override string Aim => "Plan a school concert with equations: the size of the stage, the number of tickets of each kind, and the rules of the budget.";
        int Area => breadth * (breadth + gap); int Takings => adults * adult + (all - adults) * learner;
        public override string[] Problem => new[]
        {
            $"A school in Polokwane holds a concert in its hall. The stage is a rectangle whose length is {gap} m more than its breadth, and its floor has an area of {Area} m².",
            $"An adult ticket costs R{adult} and a learner ticket costs R{learner}. The school sold {all} tickets and took in R{Takings}.",
            "The organisers also work out how far the news of the concert spreads, and which prices keep them inside their budget."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P1, question 2", "Hudson Park HS November 2019 Grade 10 P1 (equations, a word problem with banknotes)", "NW November 2024 Grade 10 P1 (equations and inequalities)" };
        public override string Model => "The stage is drawn from above, and the lines of the tickets join whole numbers of tickets. A real budget has more costs than these.";
        public override string[] DataSheet => new[] { "A product is 0 when one of its factors is 0.", "When you multiply or divide an inequality by a negative number, the sign turns around." };

        protected override void Build()
        {
            gap = 2 + Random.Next(5); breadth = 4 + Random.Next(7);
            do { all = 20 * (10 + Random.Next(20)); adult = 10 * (6 + Random.Next(9)); learner = 5 * (4 + Random.Next(8)); adults = all / 4 + Random.Next(all / 2); } while (learner >= adult || adults <= 0 || adults >= all || 2 * adults == all);
            bas = new[] { 2, 3 }[Random.Next(2)]; power = 2 + Random.Next(4);
            do { k5 = 2 + Random.Next(4); h5 = 1 + Random.Next(5); e5 = 1 + Random.Next(4); x5 = Random.Next(9) - 4; } while (k5 == e5);
            do { lo6 = -(1 + Random.Next(6)); hi6 = 4 + Random.Next(9); m6 = 2 + Random.Next(2); } while ((lo6 - 1) % m6 == 0 == ((hi6 - 1) % m6 == 0));
            Scene.Room = "AnalyticalStreet";
            plane = new Plane(Scene, -1, 21, -2, 14, 0.6, 0.6) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            stage = plane.Polygon("B45309", "FDE68A", (0, 0)); stage.Alpha = 0.8; stage.Pixels = 3;
            lineA = plane.Line("2563EB"); lineA.Pixels = 4; lineB = plane.Line("DC2626"); lineB.Pixels = 4; axis = plane.Line("0F172A"); axis.Pixels = 3; shade = plane.Line("16A34A"); shade.Pixels = 9;
            meet = plane.Spot("16A34A", 0, 0, "M", 60); end5 = plane.Spot("16A34A", 0, 0, "E", 90);
            Name N(string c) { var n = plane.Name("", 0, 0, 0, c); n.Fixed = true; n.Pixels = 15; return n; }
            side1 = N("92400E"); side2 = N("92400E"); nameAxisA = N("0F172A"); nameAxisA.Text = "`a`"; nameAxisL = N("0F172A"); nameAxisL.Text = "`l`";
            axisA = plane.Line("0F172A"); axisA.Pixels = 3; axisA.Arrow = true; axisL = plane.Line("0F172A"); axisL.Pixels = 3; axisL.Arrow = true; areaName = N("0F172A"); nameA = N("1D4ED8"); nameB = N("B91C1C"); endName = N("15803D");
            x = Slider("x", "Breadth of the stage `x`", 1, 14, 0.5, 3, "m"); x.Visible = () => view == View.Stage;
            Ask();
            Formula = () => view == View.Stage ? $"`x(x + {gap}) = {Area}`" : view == View.Tickets ? $"`a + l = {all}` and `{adult}a + {learner}l = {Takings}`" : "The number line";
            Message = "Change the breadth of the stage. When is its area right?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(60, 60); bool st = view == View.Stage, tk = view == View.Tickets, ln = view == View.Line;
            stage.Visible = side1.Visible = side2.Visible = areaName.Visible = st; lineA.Visible = lineB.Visible = meet.Visible = meet.Name.Visible = nameA.Visible = nameB.Visible = axisA.Visible = axisL.Visible = nameAxisA.Visible = nameAxisL.Visible = tk; axis.Visible = shade.Visible = end5.Visible = end5.Name.Visible = endName.Visible = ln;
            if (st)
            {
                double b = x.Value, l = b + gap, s = Math.Min(18.0 / (14 + gap), 11.0 / 14); stage.To((1, 1), (1 + l * s, 1), (1 + l * s, 1 + b * s), (1, 1 + b * s)); stage.Closed = true;
                side1.To(1 + l * s / 2, 0.2); side1.Text = $"`x + {gap}`"; side2.To(0.2, 1 + b * s / 2); side2.Text = "`x`";
                areaName.To(1 + l * s / 2, 1 + b * s / 2); areaName.Text = $"{Num(b * l)} m²"; plane.Window(-1, 21, -1, 13);
            }
            if (tk)
            {
                // a across and l up, with the axes: the blue line a + l = all and the red line of the money, cut off at the top of the board
                double sx = 17.0 / all, sy = 10.5 / (1.25 * all); double Y(double l) => 1 + l * sy; double X(double av) => 1 + av * sx;
                axisA.To((1, 1), (19.5, 1)); axisL.To((1, 1), (1, 13.2)); lineA.To((X(0), Y(all)), (X(all), Y(0)));
                double top = 1.25 * all, a0 = Math.Max(0, (Takings - learner * top) / adult), a1 = Math.Min(all * 1.1, (double)Takings / adult);
                lineB.To((X(a0), Y((Takings - adult * a0) / learner)), (X(a1), Y((Takings - adult * a1) / learner)));
                meet.To(X(adults), Y(all - adults)); meet.Name.Text = together.Closed ? $"`({adults} ; {all - adults})`" : "?";
                nameA.To(X(all * 0.8) + 1.2, Y(all * 0.2) + 0.6); nameA.Text = "number of tickets"; nameB.To(X((a0 + a1) / 2) + 1.6, Y((Takings - adult * (a0 + a1) / 2) / learner) + 0.5); nameB.Text = "money taken in";
                nameAxisA.To(19, 0.2); nameAxisL.To(0.2, 13); plane.Window(-1, 21, -1, 14);
            }
            if (ln)
            {
                int end = inequality.Closed ? x5 : 0; double o = 10; axis.To((0.5, 5), (19.5, 5)); axis.Arrow = true; shade.To((0.5, 5), (o + end, 5));
                end5.To(o + end, 5); end5.Open = !inequality.Closed; end5.Name.Text = inequality.Closed ? $"{x5}" : "?"; endName.To(o, 3.8); endName.Text = "0"; plane.Window(-1, 21, 1, 9);
            }
        }

        Action Look(View to, string say, Action also = null) => () => { view = to; also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(solveStage = new Question
            {
                Number = "1.1", Concept = "A quadratic equation by factors", Marks = 4, Level = 3, Unit = "m", Ask = "Let the breadth of the stage be `x` metres. Write down an equation in `x`, solve it, and give the breadth of the stage.", Reply = Reply.Exact(breadth.ToString()),
                Slips = { new Slip { Code = "negative-root", Typed = () => (-(breadth + gap)).ToString(), Help = "That root of the equation is negative. A length can't be negative." }, new Slip { Code = "length-instead", Typed = () => (breadth + gap).ToString(), Help = "That is the length. The question asks for the breadth." } },
                Working = () => new[] { $"`x(x + {gap}) = {Area}`", $"`x^2 + {gap}x - {Area} = 0`", $"`(x - {breadth})(x + {breadth + gap}) = 0`", $"`x = {breadth}` or `x = {-(breadth + gap)}`, and a length is positive: the breadth is {breadth} m" },
                Show = Look(View.Stage, "Move x until the area is right. Then find it with an equation."), Prove = Look(View.Stage, $"With a breadth of {breadth} m the floor is {Area} m².", () => x.Value = breadth)
            });
            Questions.Add(together = new Question
            {
                Number = "1.2", Concept = "Two equations at once", Marks = 4, Level = 4, Ask = "Let `a` be the number of adult tickets and `l` the number of learner tickets. Solve the two equations at once to find how many adult tickets the school sold.", Reply = Reply.Exact(adults.ToString()),
                Slips = { new Slip { Code = "learners-instead", Typed = () => (all - adults).ToString(), Help = "That is the number of learner tickets. The question asks for adult tickets." } },
                Working = () => new[] { $"`a + l = {all}`, so `l = {all} - a`", $"`{adult}a + {learner}({all} - a) = {Takings}`", $"`{adult - learner}a = {Takings - learner * all}`", $"`a = {adults}`" },
                Show = Look(View.Tickets, "The blue line shows every way to sell the tickets. The red line shows every way to take in the money."), Prove = Look(View.Tickets, "Both lines pass through this point.")
            });
            string ask3 = bas == 2 ? $"`2^(x + 1) = {1 << (power + 1)}`" : $"`3^(x - 1) = {Pow3(power - 1)}`";
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "An exponential equation", Marks = 3, Level = 2, Ask = $"The number of people who know about the concert grows. Solve for `x`: {ask3}", Reply = Reply.Exact(power.ToString()),
                Slips = { new Slip { Code = "divided-by-base", Typed = () => bas == 2 ? Num((1 << (power + 1)) - 1) : Num(Pow3(power - 1) + 1), Help = "Write the right-hand side as a power of the same base. Then the exponents are equal." } },
                Working = () => bas == 2 ? new[] { $"`2^(x + 1) = 2^{power + 1}`", $"`x + 1 = {power + 1}`", $"`x = {power}`" } : new[] { $"`3^(x - 1) = 3^{power - 1}`", $"`x - 1 = {power - 1}`", $"`x = {power}`" }
            });
            int rhs5 = -k5 * (x5 - h5) - e5 * x5;
            Questions.Add(inequality = new Question
            {
                Number = "1.4", Concept = "An inequality with a negative number", Marks = 3, Level = 3, Ask = $"A rule of the budget gives the inequality `-{k5}(x - {h5}) >= {Sum((e5, "x"), (rhs5, ""))}`. Solve it, and write the answer in interval notation.", Reply = Reply.Interval($"x <= {x5}").With("x", "≤", "≥", "(", "]", ";", "∞", "−"),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"x >= {x5}", Help = $"You divided by `-{k5 + e5}`. Dividing by a negative number turns the sign around." }, new Slip { Code = "end-left-out", Typed = () => $"x < {x5}", Help = "`>=` includes the end point." } },
                Working = () => new[] { $"`{Sum((-k5, "x"), (k5 * h5, ""))} >= {Sum((e5, "x"), (rhs5, ""))}`", $"`{-k5 - e5}x >= {rhs5 - k5 * h5}`", $"`x <= {x5}`, so `x elem (-oo ; {x5}]`" },
                Show = Look(View.Line, "Where does the shaded part of the number line end, and is the end point included?"), Prove = Look(View.Line, "The solution goes to the left of the end point, and includes it.")
            });
            var ints = Enumerable.Range(-50, 101).Where(v => lo6 <= m6 * v + 1 && m6 * v + 1 < hi6).ToList(); var wrong = Enumerable.Range(-50, 101).Count(v => lo6 < m6 * v + 1 && m6 * v + 1 <= hi6);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Count the integers", Marks = 2, Level = 2, Ask = $"A second rule gives `{lo6} <= {m6}x + 1 < {hi6}`. How many integers `x` satisfy it?", Reply = Reply.Exact(ints.Count.ToString()),
                Slips = { new Slip { Code = "ends-swapped", Typed = () => wrong.ToString(), Help = "Check the two ends: `<=` includes its end, `<` does not." } },
                Working = () => new[] { $"`{Num((lo6 - 1) / (double)m6)} <= x < {Num((hi6 - 1) / (double)m6)}`", $"The integers are {string.Join(" ; ", ints)}: {ints.Count}" },
                Show = Look(View.Line, "Solve for x first, then count the whole numbers between the ends.")
            });
            int c6 = 2 + Random.Next(4), d6 = 1 + Random.Next(9), f6 = 2 + Random.Next(5); while (f6 == c6) f6++;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Change the subject", Marks = 2, Level = 2, Ask = $"The price `y` in rand of a programme with `x` pages is `y = ({c6}x + {d6})/{f6}`. Make `x` the subject of the formula.", Reply = Reply.Equation($"x = ({f6}y - {d6})/{c6}", "x"),
                Slips = { new Slip { Code = "divided-one-term", Typed = () => $"x = {f6}y/{c6} + {d6}", Help = "Undo the steps in the opposite order: multiply by the denominator, take away, then divide." } },
                Working = () => new[] { $"`{f6}y = {c6}x + {d6}`", $"`x = ({f6}y - {d6})/{c6}`" }
            });
        }

        static int Pow3(int n) { int v = 1; for (int i = 0; i < n; i++) v *= 3; return v; }
    }
}
