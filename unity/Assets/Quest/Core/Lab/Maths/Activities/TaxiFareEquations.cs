using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, equations and inequalities. Two taxi companies charge a fixed amount and an amount for each kilometre, so each fare is a
    /// straight line. The trip where both cost the same is where the lines cross: the solution of two simultaneous equations. The
    /// trips where one is cheaper are the solution of an inequality. The questions practise every kind of equation in the Grade 10 papers.
    /// </summary>
    public class TaxiFareEquations : MathsActivity, IGrade10
    {
        const string InkA = "2563EB", InkB = "DC2626", Green = "16A34A";
        class Offer { public int M1, C1, M2, C2; public int Meet => (C2 - C1) / (M1 - M2); public int Fare => M1 * Meet + C1; }
        Offer[] offers; int round; bool secret; Offer now;
        Plane plane; Curve lineA, lineB; Outline trip; Spot atA, atB, meet; Region cheaper; Handle grip;
        LabSlider x;

        public override string Id => "taxi-fare-equations";
        public override string Title => "Two taxi fares";
        public override string Topic => "Equations and inequalities";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare two taxi companies. Find the trip where both fares are the same, by solving two equations at once, and the trips where one company is cheaper, by solving an inequality.";
        public override string[] Method => new[]
        {
            "Each company charges a fixed amount and an amount for each kilometre. The blue line is company A and the red line is company B.",
            "Drag the grip, or use the slider, to change the length of the trip. Read the two fares.",
            "Solve the two equations on paper first. Then set the trip where both fares are the same, and record it.",
            "Three pairs of companies make the rounds. Then answer the questions."
        };
        public override string Model => "Real taxis also charge for waiting in traffic, and round the fare. Here the fare is exactly the fixed amount and the amount for each kilometre.";
        public override string[] DataSheet => new[] { "Fare `y` in rand for a trip of `x` km: `y = (cost per km) * x + (fixed amount)`", "Dividing or multiplying both sides of an inequality by a negative number turns the sign around." };

        static Offer Make(Random r)
        {
            while (true)
            {
                int m1 = 8 + r.Next(7), m2 = 3 + r.Next(5), meet = 3 + r.Next(13), c1 = 10 + 5 * r.Next(5); int c2 = c1 + (m1 - m2) * meet;
                if (m1 > m2 && c2 <= 120 && m1 * 20 + c1 <= 340) return new Offer { M1 = m1, C1 = c1, M2 = m2, C2 = c2 };
            }
        }
        static string Line(int m, int c) => $"y = {m}x + {c}";

        protected override void Build()
        {
            Scene.Room = "AnalyticalStreet";
            offers = new[] { Make(Random), Make(Random), Make(Random) }; now = offers[0];
            plane = new Plane(Scene, 0, 20, 0, 340, 0.62, 0.031) { StepX = 2, StepY = 40, TextY = v => $"R{Num(v)}", BoardAlpha = 0.97, NameX = "trip `x` (km)", NameY = "fare `y`" };
            cheaper = plane.Region(Green, v => Math.Min(now.M1 * v + now.C1, now.M2 * v + now.C2), 0, 0, 0.32);
            lineA = plane.Curve(InkA, v => now.M1 * v + now.C1); lineA.Pixels = 5; lineB = plane.Curve(InkB, v => now.M2 * v + now.C2); lineB.Pixels = 5;
            trip = plane.Line("64748B"); trip.Dashed = true; trip.Pixels = 2;
            atA = plane.Spot(InkA, 0, 0, "A", 135); atB = plane.Spot(InkB, 0, 0, "B", 315); meet = plane.Spot(Green, 0, 0, "M", 90); meet.Visible = false;
            x = Slider("x", "Length of the trip `x`", 0, 20, 1, 1, "km"); x.Format = v => secret ? "?" : Num(v) + " km";
            grip = plane.Grip("trip", "length of the trip", 1, 0, (gx, gy) => x.Set(gx), 1, Green);
            Button("back", "Back to the rounds", () => { secret = false; now = offers[Math.Min(round, 2)]; Clue(); }, true).Visible = () => secret || now != offers[Math.Min(round, 2)];
            Formula = () => $"`col(7DB4FF ; {Line(now.M1, now.C1)})` and `col(F87171 ; {Line(now.M2, now.C2)})`";
            Read("Company A", () => secret ? "?" : $"R{Num(now.M1 * x.Value + now.C1)}"); Read("Company B", () => secret ? "?" : $"R{Num(now.M2 * x.Value + now.C2)}");
            Read("Cheaper", () => secret ? "?" : now.M1 * x.Value + now.C1 < now.M2 * x.Value + now.C2 ? "A" : now.M1 * x.Value + now.C1 > now.M2 * x.Value + now.C2 ? "B" : "the same");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("Company A"), new Column("Company B"), new Column("Trip `x`", "km", 0), new Column("Fare", "R", 0) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        void Clue() => Message = round > 2 ? "All three rounds are recorded. Answer the questions." : $"Round {round + 1} of 3: company A charges R{now.C1} plus R{now.M1} for each km, and company B charges R{now.C2} plus R{now.M2} for each km. Find the trip where both cost the same, set it, and record it.";

        protected override void Tick(double dt)
        {
            plane.Fill(66, 64); double v = x.Value, ya = now.M1 * v + now.C1, yb = now.M2 * v + now.C2;
            atA.To(v, ya); atB.To(v, yb); atA.Visible = atB.Visible = atA.Name.Visible = atB.Name.Visible = !secret; trip.To((v, 0), (v, Math.Max(ya, yb))); plane.Put(grip, v, 0);
            cheaper.To = secret ? 0 : now.Meet; cheaper.Visible = !secret;
            bool there = !secret && v == now.Meet; meet.Visible = meet.Name.Visible = there; meet.To(now.Meet, now.Fare); meet.Name.Text = $"`({now.Meet} ; {now.Fare})`";
        }

        protected override Cell[] Measure()
        {
            if (secret || now != offers[Math.Min(round, 2)]) { Message = "Go back to the rounds first."; return null; }
            if (round > 2) { Message = "All three rounds are recorded."; return null; }
            double ya = now.M1 * x.Value + now.C1, yb = now.M2 * x.Value + now.C2;
            if (ya != yb) { Message = $"Not yet: A costs R{Num(ya)} and B costs R{Num(yb)}. Solve `{now.M1}x + {now.C1} = {now.M2}x + {now.C2}`."; return null; }
            var row = new Cell[] { round + 1, Line(now.M1, now.C1), Line(now.M2, now.C2), x.Value, ya }; round++; if (round < 3) now = offers[round]; x.Value = 1;
            Clue(); Message = "Recorded. The lines cross here, so both equations are true. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, Offer o, double trip, bool hide = false) => () => { secret = hide; now = o; x.Value = trip; Message = say; };

        void Ask()
        {
            // 1. a linear equation with fractions
            int p1 = new[] { 2, 3, 4 }[Random.Next(3)], q1 = new[] { 3, 5, 6 }[Random.Next(3)]; while (q1 == p1 || q1 % p1 == 0) q1 = new[] { 3, 5, 7 }[Random.Next(3)];
            int root1 = Random.Next(19) - 9, a1 = 1 + Random.Next(5), b1 = 1 + Random.Next(5); Fraction r1 = new Fraction(root1 - a1, p1) - new Fraction(root1 + b1, q1);
            while (r1.Low != 1) { root1 = Random.Next(19) - 9; a1 = 1 + Random.Next(5); b1 = 1 + Random.Next(5); r1 = new Fraction(root1 - a1, p1) - new Fraction(root1 + b1, q1); }
            Questions.Add(new Question
            {
                Concept = "A linear equation with fractions", Marks = 3, Level = 2, Ask = $"Solve for `x`: `(x - {a1})/{p1} - (x + {b1})/{q1} = {r1}`", Reply = Reply.Values($"x = {root1}"),
                Slips = { new Slip { Code = "minus-into-bracket", Typed = () => { var w = (r1 * p1 * q1 + a1 * q1 - b1 * p1); return $"x = {w / (q1 - p1)}"; }, Help = $"The minus sign stands in front of the whole numerator `x + {b1}`. After you multiply by {p1 * q1}, it is `-{p1}(x + {b1})`." } },
                Working = () => new[] { $"Multiply by {p1 * q1}: `{q1}(x - {a1}) - {p1}(x + {b1}) = {r1 * p1 * q1}`", $"`{Terms((q1 - p1, "x"), (-q1 * a1 - p1 * b1, ""))} = {r1 * p1 * q1}`", $"`x = {root1}`" },
                Show = Look("Find the smallest number that both denominators divide into. Multiply EVERY term by it.", now, 1), Prove = Look("The answer makes both sides equal.", now, 1)
            });

            // 2. a quadratic equation by factors
            int r2a = 1 + Random.Next(8), r2b = -(1 + Random.Next(8)); while (r2a == -r2b) r2b = -(1 + Random.Next(8)); int n2 = -(r2a + r2b), m2 = -(r2a * r2b);   // x(x + n) = m
            Questions.Add(new Question
            {
                Concept = "A quadratic equation by factors", Marks = 3, Level = 2, Ask = $"Solve for `x`: `x({Terms((1, "x"), (n2, ""))}) = {m2}`", Reply = Reply.Values($"x = {r2a} or x = {r2b}"),
                Slips = { new Slip { Code = "factor-equals-m", Typed = () => $"x = {m2} or x = {m2 - n2}", Help = $"If `A * B = {m2}`, you can't tell what `A` or `B` is. Only a product equal to 0 tells you that one factor is 0. Make one side 0 first." }, new Slip { Code = "one-root", Typed = () => $"x = {r2a}", Help = "A quadratic equation can have two roots. Is there another one?" } },
                Working = () => new[] { $"`{Terms((1, "x^2"), (n2, "x"), (-m2, ""))} = 0`", $"`({Terms((1, "x"), (-r2a, ""))})({Terms((1, "x"), (-r2b, ""))}) = 0`", $"`x = {r2a}` or `x = {r2b}`" },
                Show = Look("Multiply out, and bring every term to one side so that the other side is 0.", now, 1), Prove = Look("Both roots make the product zero.", now, 1)
            });

            // 3. change the subject (the marking reads only x and y as letters, so both formulas use them)
            int p3 = 2 + Random.Next(4), c3 = 1 + Random.Next(9), d3 = 2 + Random.Next(5); while (d3 == p3) d3 = 2 + Random.Next(5);
            var (formula, answer, slip, words) = Random.Next(2) == 0
                ? ("y = 9/5 x + 32", "x = 5(y - 32)/9", "x = 5/9 y - 32", "A thermometer changes `x` degrees Celsius to `y` degrees Fahrenheit with the formula")
                : ($"y = ({p3}x - {c3})/{d3}", $"x = ({d3}y + {c3})/{p3}", $"x = {d3}y/{p3} + {c3}", "A straight line has the equation");
            Questions.Add(new Question
            {
                Concept = "Change the subject", Marks = 2, Level = 2, Ask = $"{words} `{formula}`. Make `x` the subject of the formula.", Reply = Reply.Equation(answer, "x"),
                Slips = { new Slip { Code = "divided-one-term", Typed = () => slip, Help = "Undo one step at a time, and do each step to the WHOLE of both sides: take away first, then divide." } },
                Working = () => new[] { $"`{answer}`" },
                Show = Look("Undo the steps in the opposite order, on both sides, until x stands alone.", now, 1), Prove = Look("Test it with a number: it gives back the x you started with.", now, 1)
            });

            // 4. an exponential equation with the same base
            var (bas, big, k4) = new[] { (2, 8, 3), (3, 27, 3), (2, 4, 2), (3, 9, 2), (5, 25, 2) }[Random.Next(5)]; int x4 = 1 + Random.Next(5);
            int d4 = 1 + Random.Next(3); int up4 = k4 * (x4 - d4) - x4;                       // b^(x + up) = big^(x - d), so x + up = k(x - d)
            Questions.Add(new Question
            {
                Concept = "An exponential equation", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{bas}^({Terms((1, "x"), (up4, ""))}) = {big}^({Terms((1, "x"), (-d4, ""))})`", Reply = Reply.Values($"x = {x4}"),
                Slips = { new Slip { Code = "power-on-x-only", Typed = () => $"x = {Num((double)(up4 + d4) / (k4 - 1))}", Help = $"`{big} = {bas}^{k4}`, so the power {k4} multiplies the WHOLE exponent: `{k4}(x - {d4})`." } },
                Working = () => new[] { $"`{bas}^({Terms((1, "x"), (up4, ""))}) = {bas}^({k4}({Terms((1, "x"), (-d4, ""))}))`", $"`{Terms((1, "x"), (up4, ""))} = {Terms((k4, "x"), (-k4 * d4, ""))}`", $"`x = {x4}`" },
                Show = Look($"{big} is a power of {bas}. Which power?", now, 1), Prove = Look("Equal bases: the exponents are equal.", now, 1)
            });

            // 5. a rational exponent
            int c5 = new[] { 2, 3, 4 }[Random.Next(3)], root5 = new[] { 4, 9, 16, 25 }[Random.Next(4)]; int cube5 = (int)Math.Round(Math.Pow(root5, 1.5)), rhs5 = c5 * cube5;
            Questions.Add(new Question
            {
                Concept = "A rational exponent", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{c5}x^(3/2) - {rhs5} = 0`", Reply = Reply.Values($"x = {root5}"),
                Slips = { new Slip { Code = "power-upside-down", Typed = () => $"x = {Num(Math.Pow(cube5, 1.5))}", Help = "To undo the power `3/2`, raise both sides to the power `2/3`." } },
                Working = () => new[] { $"`x^(3/2) = {cube5}`", $"`x = {cube5}^(2/3) = (root(3 ; {cube5}))^2 = {root5}`" },
                Show = Look("First get the power of x alone on one side.", now, 1), Prove = Look("Test it: the root first, then the power.", now, 1)
            });

            // 6. simultaneous equations from the taxis
            var o6 = Make(Random);
            Questions.Add(new Question
            {
                Concept = "Two equations at once", Marks = 4, Level = 2, Ask = $"Company A: `{Line(o6.M1, o6.C1)}`. Company B: `{Line(o6.M2, o6.C2)}`. Solve the two equations simultaneously to find the trip `x` and the fare `y` where both cost the same. Give the point `(x ; y)`.", Reply = Reply.Point($"({o6.Meet} ; {o6.Fare})"),
                Slips = { new Slip { Code = "added-the-fixed-amounts", Typed = () => $"({Num((double)(o6.C2 + o6.C1) / (o6.M1 - o6.M2))} ; {Num(o6.M1 * (double)(o6.C2 + o6.C1) / (o6.M1 - o6.M2) + o6.C1)})", Help = $"`{o6.M1}x + {o6.C1} = {o6.M2}x + {o6.C2}`: take {o6.C1} away from both sides." } },
                Working = () => new[] { $"`{o6.M1}x + {o6.C1} = {o6.M2}x + {o6.C2}`", $"`{o6.M1 - o6.M2}x = {o6.C2 - o6.C1}`, so `x = {o6.Meet}`", $"`y = {o6.M1}({o6.Meet}) + {o6.C1} = {o6.Fare}`" },
                Show = Look("These are the two companies. Where do the lines cross?", o6, 1, true), Prove = Look("Here both fares are the same.", o6, o6.Meet)
            });

            // 7. where one company is cheaper
            Questions.Add(new Question
            {
                Concept = "When is company A cheaper", Marks = 2, Level = 3, Ask = $"For the same two companies, for which trips `x` is company A cheaper than company B? Solve `{o6.M1}x + {o6.C1} < {o6.M2}x + {o6.C2}`.", Reply = Reply.Interval($"x < {o6.Meet}").With("x", "<", "≤", ">", "≥"),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"x > {o6.Meet}", Help = "Check it with a short trip of 1 km: which company is cheaper?" } },
                Working = () => new[] { $"`{o6.M1 - o6.M2}x < {o6.C2 - o6.C1}`", $"`x < {o6.Meet}`" },
                Show = Look("Which line is lower for short trips?", o6, 1), Prove = Look("A is cheaper where its line is under B's line: the green part.", o6, Math.Max(0, o6.Meet - 2))
            });

            // 8. an inequality with a negative coefficient
            int k8 = 2 + Random.Next(4), h8 = 1 + Random.Next(5), e8 = 1 + Random.Next(4), x8 = Random.Next(11) - 5; int rhs8 = -k8 * (x8 - h8) - e8 * x8;        // -k(x - h) > e x + rhs, boundary at x8
            Questions.Add(new Question
            {
                Concept = "An inequality with a negative number", Marks = 3, Level = 2, Ask = $"Solve for `x`, and write the answer in interval notation: `-{k8}(x - {h8}) > {Terms((e8, "x"), (rhs8, ""))}`", Reply = Reply.Interval($"x < {x8}").With("x", "<", ">", "(", ")", ";", "∞", "−"),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"x > {x8}", Help = $"You divided by `-{k8 + e8}`. Dividing by a negative number turns the sign around." } },
                Working = () => new[] { $"`{Terms((-k8, "x"), (k8 * h8, ""))} > {Terms((e8, "x"), (rhs8, ""))}`", $"`{Terms((-k8 - e8, "x"))} > {rhs8 - k8 * h8}`", $"`x < {x8}`, so `x elem (-oo ; {x8})`" },
                Show = Look("Move every x to one side. Watch the sign when you divide.", now, 1), Prove = Look("Test a number smaller than the answer in the inequality.", now, 1)
            });

            // 9. integers that make a double inequality true
            int lo9, hi9, m9, c9; List<int> ints; int wrongs;      // lo <= m x + c < hi, with exactly one end an integer, so that swapping the ends gives another count
            do
            {
                lo9 = -(1 + Random.Next(6)); hi9 = 3 + Random.Next(8); m9 = 2 + Random.Next(2); c9 = Random.Next(5) - 2; int l = lo9, h = hi9, m = m9, c = c9;
                ints = Enumerable.Range(-40, 81).Where(v => l <= m * v + c && m * v + c < h).ToList(); wrongs = Enumerable.Range(-40, 81).Count(v => l < m * v + c && m * v + c <= h);
            } while (wrongs == ints.Count);
            Questions.Add(new Question
            {
                Concept = "Count the integers", Marks = 2, Level = 2, Ask = $"How many integers `x` make `{lo9} <= {Terms((m9, "x"), (c9, ""))} < {hi9}` true?", Reply = Reply.Exact(ints.Count.ToString()),
                Slips = { new Slip { Code = "ends-swapped", Typed = () => wrongs.ToString(), Help = "Check the two ends: `<=` includes the end, `<` does not." } },
                Working = () => new[] { $"`{Num((double)(lo9 - c9) / m9)} <= x < {Num((double)(hi9 - c9) / m9)}`", $"The integers are {string.Join(" ; ", ints)}: there are {ints.Count}" },
                Show = Look("Solve for x first. Then list the integers between the two ends.", now, 1), Prove = Look("Only whole numbers count.", now, 1)
            });
        }

        static string Terms(params (long c, string x)[] terms) => Sum(terms.Select(t => (new Fraction(t.c), t.x)).ToArray());
    }
}
