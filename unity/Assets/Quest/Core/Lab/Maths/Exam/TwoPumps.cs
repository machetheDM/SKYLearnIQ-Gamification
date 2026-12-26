using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Pump A fills a dam in x hours and pump B in x + D hours. Together they need T hours: 1/x + 1/(x + D) = 1/T, which becomes x² + (D - 2T)x - DT = 0.
    /// The water of each pump has its own colour, so that the scene shows the two fractions on top of each other.
    /// </summary>
    public class TwoPumps : MathsProblem
    {
        const string InkA = "1D4ED8", InkB = "0F766E", LightA = "7DB4FF", LightB = "4ADE9C"; const double Wide = 3.6, High = 4.2;
        int d, t; double root, minus;
        LabSlider x, time; Shape walls, front, waterA, waterB; Prop pumpA, pumpB; Emitter jetA, jetB, over; Sign nameA, nameB, partA, partB; Question solve;

        public override string Id => "exam-algebra-two-pumps";
        public override string Title => "Two pumps fill a dam";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Two pumps work together. Make an equation with fractions, and solve it with the quadratic formula.";
        public override string[] Problem => new[]
        {
            $"A farmer near Cradock fills an empty cement dam with two pumps. Pump A alone needs `x` hours to fill it. Pump B is weaker. Alone it needs {d} hours more than pump A.",
            $"When both pumps work together, they fill the dam in exactly {t} hours. Then `1/x + 1/(x+{d}) = 1/{t}`."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 1", "NSC November 2023 P1, question 1", "NSC May/June 2022 P1, question 1" };
        public override string Model => "The water of the two pumps would mix. Here each part keeps its own colour, so that you can compare them. We also say that each pump always works at the same rate.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "A pump that needs `n` hours fills `1/n` of the dam in 1 hour." };

        protected override void Build()
        {
            do { t = Random.Next(3, 9); d = Random.Next(2, 10); } while (IsSquare(d * d + 4 * t * t) || d == 2 * t || d > t + 4);
            (minus, root) = Solve(1, d - 2 * t, -d * t);
            Scene.Room = "CalculusFarm"; Scene.Look(0, 2.2, 0, 16.4, 0, 12); walls = Scene.Shape("C9C2B4"); front = Scene.Shape("BFE3F2", 0.22, true); waterA = Scene.Shape("3B82F6", 0.85, true); waterB = Scene.Shape("14B8A6", 0.85, true);
            walls.Boxes(new[] { (new V3(-Wide - 0.25, 0, 1.5), new V3(Wide + 0.25, High + 0.3, 1.75)), (new V3(-Wide - 0.25, 0, -1.5), new V3(-Wide, High + 0.3, 1.5)), (new V3(Wide, 0, -1.5), new V3(Wide + 0.25, High + 0.3, 1.5)), (new V3(-Wide - 0.25, -0.1, -1.5), new V3(Wide + 0.25, 0.1, 1.75)) });
            front.Boxes(new[] { (new V3(-Wide, 0.1, -1.5), new V3(Wide, High + 0.3, -1.46)) });
            pumpA = Scene.Add("AlgebraExamPump", -Wide - 0.2, 0, 0); pumpB = Scene.Add("AlgebraExamPump", Wide + 0.2, 0, 0, 180); pumpA["Body"].Colour = "2563EB"; pumpB["Body"].Colour = "0D9488";
            Emitter Jet(double at, string c) => Scene.Emit(new Emitter { At = new V3(at, High + 0.62, 0), Speed = new V3(at < 0 ? 0.7 : -0.7, -0.6, 0), Gravity = 6, Life = 1.3, Size = 0.07, Wander = 0.12, Colour = c, Alpha = 0.8 }); jetA = Jet(-Wide + 0.62, "60A5FA"); jetB = Jet(Wide - 0.62, "5EEAD4");
            over = Scene.Emit(new Emitter { Speed = new V3(0, 0.2, -0.6), Gravity = 5, Life = 1.2, Size = 0.07, Spread = 0.2, Wander = 0.5, Colour = "93C5FD" });
            Sign Tag(string c, double px, double py, string text) { var s = Scene.Label(text, px, py, -1.6, 0.2, c); s.Pixels = 16; return s; }
            nameA = Tag(InkA, -Wide - 0.5, 2.5, "pump A"); nameB = Tag(InkB, Wide + 0.5, 2.5, "pump B"); partA = Tag(InkA, 0, 0, "from A"); partB = Tag(InkB, 0, 0, "from B");
            x = Slider("x", "Pump A alone needs `x`", t, 2 * t + 2, 0.1, t + 1, "h"); time = Slider("time", "Time that both pumps work", 0, t, t / 40.0, t / 2.0, "h"); time.Format = v => Num(v, 2) + " h"; Ask();
            Read("Pump A alone", () => $"{Num(x.Value)} h"); Read("Pump B alone", () => $"{Num(x.Value + d)} h"); ReadAfter(solve, "Dam after " + t + " h", () => $"{Num(100 * Full(t), 1)} % full");
            Formula = () => $"`col({LightA} ; 1/x) + col({LightB} ; 1/(x+{d})) = 1/{t}`"; Message = $"Move `x`, and look at the water after {t} hours. The dam must then be exactly full.";
        }
        double Full(double hours) => hours / x.Value + hours / (x.Value + d);

        protected override void Pose(double dt)
        {
            double a = time.Value / x.Value, b = time.Value / (x.Value + d), all = a + b; bool spill = all > 1 + 1e-9; if (spill) { a /= all; b /= all; }
            double ha = 0.1 + a * High, hb = ha + b * High; waterA.Boxes(new[] { (new V3(-Wide, 0.1, -1.44), new V3(Wide, ha, 1.5)) }); waterB.Boxes(new[] { (new V3(-Wide, ha, -1.44), new V3(Wide, hb, 1.5)) }); waterA.Visible = a > 0.001; waterB.Visible = b > 0.001;
            bool runs = time.Value > 0 && time.Value < t - 1e-9; jetA.Rate = runs ? 45 : 0; jetB.Rate = runs ? 45 * x.Value / (x.Value + d) : 0; jetA.Floor = jetB.Floor = hb; over.Rate = all > 1.02 ? 30 : 0; over.At = new V3(0.8 * Math.Sin(Now), High + 0.3, -1.5);
            partA.Visible = a > 0.12; partB.Visible = b > 0.12; partA.At = new V3(-1.1, (0.1 + ha) / 2, -1.6); partB.At = new V3(1.1, (ha + hb) / 2, -1.6);
        }
        Action Look(string say, double hours, double at) => () => { time.Value = hours; x.Value = Math.Max(x.Min, Math.Min(x.Max, at)); Message = say; };

        void Ask()
        {
            string q = Poly("x", 1, d - 2 * t, -d * t);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Values that are not allowed", Marks = 2, Level = 1, Ask = "Write down the values of `x` for which the left side of the equation is not defined.", Reply = Reply.Values($"x = -{d} or x = 0"),
                Slips = { new Slip { Code = "zero-only", Typed = () => "x = 0", Help = "That value is right. Now look at the denominator of the second fraction." }, new Slip { Code = "signs", Typed = () => $"x = 0 or x = {d}", Help = $"Put your values into `x + {d}`. Which one makes it 0?" } },
                Working = () => new[] { "`x = 0` makes the first denominator 0.", $"`x + {d} = 0`, so `x = -{d}`" },
                Show = Look("The colours belong together: the blue fraction is pump A, and the green one is pump B. When does a fraction have no value?", t / 2.0, t + 1)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Part of a job in one hour", Marks = 2, Level = 1, Ask = "What does the left side of the equation tell you?",
                Options = new[] { "The part of the dam that both pumps together fill in 1 hour", "The number of hours that both pumps together need", $"The part of the dam that both pumps together fill in {t} hours", "The difference between the hours of the two pumps" },
                Why = $"Pump A fills `1/x` of the dam in 1 hour, and pump B fills `1/(x+{d})`. Together they fill `1/{t}` of it in 1 hour, because they need {t} hours for the whole dam.",
                Slips = { new Slip { Option = 1, Code = "hours-not-part", Help = "If `x` is 10, then `1/x` is one tenth. One tenth of what?" }, new Slip { Option = 2, Code = "whole-job", Help = $"After {t} hours the whole dam is full. Is the right side 1?" } },
                Show = Look("One hour has passed. Each colour shows the part of the dam that one pump filled.", 1, t + 2)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Fractions: multiply by the LCD", Marks = 3, Level = 2, Ask = $"Show that `{q} = 0`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"`{t}(x+{d}) + {t}x = x(x+{d})`", $"`{2 * t}x + {t * d} = x^2 + {d}x`", $"`0 = {q}`" }, Extra = new[] { $"`{2 * t}x + {d} = x^2 + {d}x`" } },
                Why = $"Multiply every term by the lowest common denominator, `{t}x(x+{d})`. Then make one side 0.",
                Show = Look("Look at the three denominators in the equation. By which product can you multiply every term, so that no fraction is left?", t / 2.0, t + 1)
            });
            Questions.Add(solve = new Question
            {
                Number = "1.4", Concept = "The quadratic formula", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{q} = 0`. Give your answers correct to TWO decimal places.", Reply = Reply.Values(Two(minus, root), 2), Slips = FormulaSlips(1, d - 2 * t, -d * t).ToList(), Working = () => ByFormula(1, d - 2 * t, -d * t),
                Show = Look($"Move `x` until the dam is just full after {t} hours. That tells you about how large one of the roots is.", t, t + 1), Prove = Look($"With `x` near {Fixed(root, 2)} the dam is just full after {t} hours. The slider moves in steps of 0,1 h.", t, Math.Round(root, 1))
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Reject a root and answer the question", Marks = 2, Level = 2, Unit = "h", Ask = "How long does pump B need to fill the dam alone? Give your answer in hours, correct to TWO decimal places.",
                Reply = Reply.Rounded(root + d, 2), Follow = () => After(solve, s => { double most = Values(s).Max(); return most > 0 ? Reply.Rounded(most + d, 2) : null; }),
                Slips = { new Slip { Code = "answered-for-x", Typed = () => Fixed(root, 2), Help = "That is the time of pump A. Read the question again." }, new Slip { Code = "used-negative-root", Typed = () => Fixed(minus + d, 2), Help = "Which of the two roots can be a number of hours?" } },
                Working = () => new[] { $"`x = {Fixed(minus, 2)}` is not possible, because a time is positive.", $"`x + {d} = {Fixed(root, 2)} + {d} = {Fixed(root + d, 2)}` hours" },
                Show = () => Look("In the same time, pump B gives less water than pump A. So does it need more or fewer hours for the whole dam?", t / 2.0, solve.Closed ? Math.Round(root, 1) : t + 1)()
            });
            int p, r; do { p = Random.Next(2, 6); r = Random.Next(1, 7); } while (r == p || r == 2 * p); int gone = -(r + 2 * p);
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A root that makes a denominator zero", Marks = 4, Level = 3, Ask = $"Solve for `x`: `x/(x-{p}) + {r}/(x+{p}) = {2 * p * p}/(x^2-{p * p})`.", Reply = Reply.Values($"x = {gone}"),
                Slips = { new Slip { Code = "kept-not-allowed", Typed = () => $"x = {p} or x = {gone}", Help = $"Put each root into the denominators. What is `x - {p}` when `x = {p}`?" }, new Slip { Code = "kept-wrong-one", Typed = () => $"x = {p}", Help = "That root makes a denominator 0." } },
                Working = () => new[] { $"`x != {p}` and `x != -{p}`. The LCD is `(x-{p})(x+{p})`.", $"`x(x+{p}) + {(r == 1 ? "" : r + "")}(x-{p}) = {2 * p * p}`", $"`{Poly("x", 1, p + r, -r * p - 2 * p * p)} = 0`", $"`{Factor("x", p)}{Factor("x", gone)} = 0`", $"`x = {p}` is not allowed, so only `x = {gone}`." }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Prove that roots are always real", Marks = 4, Level = 4, Ask = $"On another day the pumps are older, and together they need `k` hours, where `k > 0`. The equation becomes `x^2 + ({d}-2k)x - {d}k = 0`. Prove that it has two different real roots for every value of `k`. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { "`Delta = b^2 - 4ac`", $"`Delta = ({d}-2k)^2 - 4(1)(-{d}k)`", $"`Delta = {d * d} - {4 * d}k + 4k^2 + {4 * d}k`", $"`Delta = {d * d} + 4k^2`", "`k^2 >= 0`, so `Delta > 0` for every `k`. The roots are real and unequal." }, Extra = new[] { $"`Delta = {d * d} - {8 * d}k + 4k^2`" } },
                Why = $"A square is never negative. So `{d * d} + 4k^2` is at least {d * d}, and the root of `Delta` always exists."
            });
        }
    }
}
