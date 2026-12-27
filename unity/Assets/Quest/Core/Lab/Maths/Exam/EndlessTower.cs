using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A tower of cubes in a park. The edge of every cube is r times the edge of the one below it, so the heights form an infinite geometric
    /// series, the areas have the ratio r^2, and a tower without end still has a height and an area. "Look closer" moves the camera to the top,
    /// where the tower always looks the same. The last question is about loose cubes on the grass, and a glass with the paint for all of them.
    /// </summary>
    public class EndlessTower : MathsProblem
    {
        const double High = 6; const int Cubes = 12, Endless = 40; const string Gold = "FBBF24", Grey = "94A3B8", Green = "10B981", Line = "C2410C";
        static readonly string[] Coats = { "D9574A", "3F8F86", "E0A03A", "4C6CB3" };
        static readonly (int a, int top, int low)[] Plans = { (81, 2, 3), (90, 2, 3), (54, 2, 3), (108, 2, 3), (64, 3, 4), (48, 3, 4), (75, 3, 5), (100, 3, 5), (125, 3, 5), (50, 4, 5) };
        int a, some, which, goal, c, q; Fraction r; double unit;           // some: the cubes in 1.2, which: the cube of 1.3, goal: the height of 1.4, and T_n = c * q^(n - 1) in 1.6
        LabSlider n, near; readonly Shape[] coats = new Shape[4]; Shape front, tops, tops2, limit, aim, glass, paint, paint2; Prop person; readonly Sign[] names = new Sign[4]; Sign end; Question edge, find, never, litres;
        int mode; bool all; string line, built = "";                       // mode: 0 the tower, 1 its front faces, 2 from above, 3 the loose cubes, 4 the tower and the height of 1.4

        public override string Id => "exam-patterns-bounce-forever";
        public override string Title => "The tower without a last cube";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "Cubes stand on top of one another, and each one is smaller than the one below it. Find out how high such a tower can be, and how much paint it needs, when there is no last cube.";
        public override string[] Problem => new[]
        {
            "For the arts festival in Makhanda, Lindiwe builds a tower of wooden cubes in the park. The largest cube stands on the ground, and every next cube stands on the middle of the cube below it.",
            $"The edge of the first cube is {a} cm. The edge of every next cube is `{r}` of the edge of the cube below it. So the edges of the cubes form a geometric sequence.",
            "Lindiwe has only a few cubes. But she asks herself: \"What if I never stop?\""
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 3", "NSC May/June 2025 P1, question 2.2", "NSC November 2024 P1, question 3" };
        public override string Model => "Nobody can build a tower without a last cube: soon the cubes are too small to see. The scene draws at most 40 cubes.";
        public override string[] DataSheet => new[] { "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`", "`S_oo = a/(1 - r)`, `-1 < r < 1`" };

        static Fraction Pow(Fraction b, int e) { Fraction v = 1; while (e-- > 0) v *= b; return v; }
        Fraction T(int i) => a * Pow(r, i - 1); Fraction Whole => a / (1 - r); Fraction Square => r * r;
        double E(int i) => a * Math.Pow(r.Value, i - 1); double S(double i) => a * (1 - Math.Pow(r.Value, i)) / (1 - r.Value);
        double Faces(int i) => a * a * (1 - Math.Pow(r.Value, 2 * i)) / (1 - Square.Value); Fraction Sides => 4 * a * a / (1 - Square); Fraction Outside => Sides + a * a; Fraction Round => 4 * T(which); Fraction Paint => new Fraction(q, (long)c * (q - 1));

        protected override void Build()
        {
            int top, low; (a, top, low) = Plans[Random.Next(Plans.Length)]; r = new Fraction(top, low);
            var able = Enumerable.Range(6, 4).Where(i => (4 * T(i)).Top < 20000 && !(4 * T(i)).IsWhole).ToArray(); which = able[Random.Next(able.Length)]; do some = 6 + Random.Next(5); while (some == which); goal = (int)Math.Ceiling(Whole.Value) + 4 + Random.Next(8);
            q = Random.Next(2) == 0 ? 4 : 9; c = new[] { 5, 6, 7, 8, 10, 12 }[Random.Next(6)]; unit = High / Whole.Value;

            Scene.Room = "FunctionsPark"; for (int i = 0; i < 4; i++) coats[i] = Scene.Shape(Coats[i]); front = Scene.Shape(Gold); tops = Scene.Shape(Green); tops2 = Scene.Shape("6EE7B7"); limit = Scene.Shape("1D4ED8"); aim = Scene.Shape(Line); paint = Scene.Shape("2563EB"); paint2 = Scene.Shape("93C5FD"); glass = Scene.Shape("E2E8F0", 0.3);
            person = Scene.Add("FunctionsPerson"); person["Shirt"].Colour = "7C3AED"; for (int i = 0; i < 4; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 14; } end = Scene.Label("", 0, 0, 0, 0.2, "047857"); end.Pixels = 14;
            n = Slider("n", "Cubes in the tower", 1, Cubes, 1, 2, "", () => { all = false; if (mode > 0 && mode < 4) { mode = 0; line = null; } });
            near = Slider("near", "Look closer at the top", 0, 4, 1, 0, "", () => { if (mode == 2 || mode == 3) { mode = 0; line = null; } });
            Button("next", "Put the next cube on the tower", () => { all = false; if (mode > 0 && mode < 4) { mode = 0; line = null; } n.Value++; }, true).Enabled = () => all || n.Value < Cubes;
            Button("all", "Show the tower without a last cube", () => { mode = 0; line = null; all = true; Message = "Now look closer at the top. Each time, you see the same tower again, only smaller."; }).Visible = () => never.Closed; Ask();
            Read("Cubes", () => mode == 3 ? "–" : all ? "no end" : $"{n.Value}"); Read("Edge of the top cube", () => mode == 3 || all ? "–" : n.Value <= 2 || n.Value == 3 && edge.Closed || find.Closed ? $"{Quest.Text.Num(E((int)n.Value), 2)} cm" : "?"); Read("Height", () => mode == 3 ? "–" : n.Value > 2 && !never.Closed ? "?" : $"{Quest.Text.Num(all ? Whole.Value : S(n.Value), 2)} cm");
            Formula = () => line ?? (never.Closed && all ? $"`S_oo = {Ink(InkFirst, a)}/(1 - {Ink(InkChange, r)}) = {Ink(InkSum, Whole)}`" : $"`T_2 = {Ink(InkFirst, a)} * {Ink(InkChange, r)} = {T(2)}`");
            Message = "Put more cubes on the tower. How does the height grow? Look closer at the top to see the small cubes.";
        }

        protected override void Pose(double dt)
        {
            int many = mode == 3 ? 5 : all ? Endless : (int)n.Value; double px = Scene.Pixel; bool phone = Scene.ScreenWide < 480, loose = mode == 3;
            string key = $"{mode} {many} {litres.Closed} {never.Closed}"; if (key != built) { built = key; Lay(many); }
            person.Visible = mode != 3 && mode != 2; double foot = a * unit / 2; person.At = new V3(-foot - 1.3, 0, 0.3); person.Scale = 160 * unit / 1.5; person.Turn = new V3(0, 0, 0);
            void Tag(int i, bool on, string text, V3 at, string colour = "0F172A") { var t = names[i]; t.Visible = on; if (!on) return; t.Text = text; t.Colour = colour; t.At = at; }
            Scene.LowPitch = 0; Scene.HighPitch = 89; end.Visible = false;
            if (loose)
            {
                bool done = litres.Closed; double wide = done ? 9.6 : 5.6; Frame(Scene, new V3(done ? 1.7 : 0, 1.6, 0), wide, 4.2, 14, 12, 70, 66);
                for (int i = 0; i < 3; i++) { var (x, e) = Loose(i + 1); long t = (long)(c * Math.Pow(q, i)); Tag(i, true, done ? $"`1/{t}`" : phone ? $"`T_{i + 1} = {t}`" : $"{t} cubes for 1 litre", new V3(x, e + (18 + (i % 2 == 1 && !done ? 26 : 0)) * px, 0)); }
                Tag(3, done, $"`S_oo = {Paint}` litre", new V3(GlassX, 2 * Paint.Value * c + 20 * px, 0), "047857"); return;
            }
            double part = Math.Pow(r.Value, near.Value), window = High * part, bottom = High - window; if (mode == 4) { window += goal * unit - High; }
            if (mode == 2) Frame(Scene, new V3(0, 0, 0), 2.4 * foot, 2.2 * foot, 0, 88, 70, 66); else Frame(Scene, new V3(near.Value > 0 || mode == 1 ? 0 : -0.35, bottom + window / 2, 0), window * (near.Value > 0 ? 0.8 : 0.72), window * 1.1, mode == 1 ? 0 : 20, mode == 1 ? 4 : 10, mode == 4 ? 104 : 84, 66, 16, phone ? 60 : 120);
            int from = 1; while (S(from - 1) * unit < bottom - 1e-6) from++;
            for (int k = 0; k < 4; k++)
            {
                int i = from + k; double e = E(i) * unit, y = S(i - 1) * unit + e / 2; bool known = i <= 2 || i == 3 && edge.Closed || find.Closed, on = mode != 2 && i <= many && e > 20 * px;
                Tag(k, on, known ? $"{Quest.Text.Num(E(i), 2)} cm" : $"cube {i}", new V3(e / 2 + names[k].Wide / 2 + 10 * px, y, -e / 2));
            }
            if (mode == 4) { end.Visible = true; end.Text = $"{goal} cm"; end.Colour = Line; end.At = new V3(0, goal * unit + 16 * px, 0); }
            else if (never.Closed && mode != 2) { end.Visible = true; end.Text = $"{Quest.Text.Num(Whole.Value, 2)} cm"; end.Colour = "1D4ED8"; end.At = new V3(0, High + 16 * px, 0); }
        }
        double GlassX => 5.3;
        (double x, double e) Loose(int i) { double step = Math.Sqrt(q), x = -1.6; for (int j = 1; j < i; j++) x += 1.1 / Math.Pow(step, j - 1) + 1.1 / Math.Pow(step, j) + 0.75; return (x, 2.2 / Math.Pow(step, i - 1)); }

        void Lay(int many)
        {
            var own = Enumerable.Range(0, 4).Select(_ => new List<(V3, V3)>()).ToArray(); var gold = new List<(V3, V3)>(); var green = new[] { new List<(V3, V3)>(), new List<(V3, V3)>() }; double flat = mode == 2 ? 0.03 : 1;       // from above the tower is drawn low, so that its near parts don't look too large
            bool loose = mode == 3; double up = 0;
            for (int i = 1; i <= many; i++)
            {
                double e = loose ? Loose(i).e : E(i) * unit, h = e / 2, x = loose ? Loose(i).x : 0, y = loose ? 0 : up, thin = Math.Min(0.02, e * 0.02); up += e * flat;
                own[(i - 1) % 4].Add((new V3(x - h, y, -h), new V3(x + h, y + e * flat, h)));
                if (mode == 1) gold.Add((new V3(-h, y, -h - thin), new V3(h, y + e, -h))); if (mode == 2) green[i % 2].Add((new V3(-h, y, -h), new V3(h, y + e * flat + 0.002, h)));
            }
            for (int i = 0; i < 4; i++) { coats[i].Boxes(own[i]); coats[i].Colour = mode == 1 || mode == 2 ? Grey : Coats[i]; }
            front.Visible = gold.Count > 0; if (front.Visible) front.Boxes(gold); tops.Visible = tops2.Visible = mode == 2; if (mode == 2) { tops.Boxes(green[0]); tops2.Boxes(green[1]); }
            double foot = a * unit / 2 + 0.6; aim.Visible = mode == 4; if (aim.Visible) aim.Boxes(new[] { (new V3(-foot, goal * unit - 0.015, -0.03), new V3(foot, goal * unit + 0.015, 0.03)) });
            limit.Visible = never.Closed && !loose && mode != 2; if (limit.Visible) limit.Boxes(new[] { (new V3(-foot, High, -0.03), new V3(foot, High + 0.03, 0.03)) });
            glass.Visible = paint.Visible = paint2.Visible = loose && litres.Closed; if (!paint.Visible) return;
            // One layer of paint for each cube. The first one is 2 units high.
            var blue = new List<(V3, V3)>(); var pale = new List<(V3, V3)>(); double at = 0, high = 2; for (int i = 0; i < 12; i++) { (i % 2 == 0 ? blue : pale).Add((new V3(GlassX - 0.55, at, -0.55), new V3(GlassX + 0.55, at + high, 0.55))); at += high; high /= q; }
            paint.Boxes(blue); paint2.Boxes(pale); glass.Boxes(new[] { (new V3(GlassX - 0.62, 0, -0.62), new V3(GlassX + 0.62, 3.1, 0.62)) });
        }

        Action Look(string say, int view, int cubes, string formula = null, bool endless = false) => () => { mode = view; all = endless; near.Value = 0; if (view < 3 || view == 4) n.Value = Math.Min(cubes, Cubes); line = formula; built = ""; Message = say; };

        void Ask()
        {
            double sum = Faces(some); string square = Num(a * a); Reply Cm(Fraction v, string hint) { var y = Reply.Exact(v, rounded: 2); y.Hint = hint; y.Keys = new[] { "/", "(", ")", "," }; return y; }
            Questions.Add(edge = new Question
            {
                Number = "1.1", Concept = "A term of a geometric sequence", Marks = 2, Level = 1, Unit = "cm", Ask = "Write down the edge of the third cube.", Reply = Cm(T(3), "a length"),
                Slips = { new Slip { Code = "second-term", Typed = () => T(2).ToString(), Help = "That is the edge of the second cube." }, new Slip { Code = "arithmetic", Typed = () => (T(2) + T(2) - a).ToString(), Help = "You took away the same length each time. But here you multiply by the same number each time." } },
                Working = () => new[] { $"Second cube: `{a} * {r} = {T(2)}` cm", $"Third cube: `{T(2)} * {r} = {T(3)}` cm" },
                Show = Look($"The label gives the edge of cube 2. What do you do with {a} cm to get this edge? Do it once more.", 0, 3), Prove = Look($"The third cube has an edge of {T(3)} cm.", 0, 3, $"`T_3 = {a} * ({r})^2 = {T(3)}`")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The sum of areas", Marks = 4, Level = 3, Unit = "cm²", Ask = $"Lindiwe covers the front face of each cube with gold paper. Calculate the area of the paper on the first {some} cubes, correct to two decimals.", Reply = Reply.Rounded(sum),
                Slips = { new Slip { Code = "ratio-of-the-edges", Typed = () => Fixed(a * a * (1 - Math.Pow(r.Value, some)) / (1 - r.Value), 2), Help = $"You used `r = {r}`. That is the ratio of the edges. What is the ratio of the areas?" }, new Slip { Code = "sum-of-the-edges", Typed = () => Fixed(S(some), 2), Help = "That is the sum of the edges. The question asks for the areas of the squares." }, new Slip { Code = "sum-to-infinity", Typed = () => Fixed((a * a / (1 - Square)).Value, 2), Help = $"That is the sum for a tower without a last cube. Here are only {some} cubes." } },
                Working = () => new[] { $"The areas are `{a}^2 = {square}`, `{T(2)}^2 = {T(2) * T(2)}`, ... So `a = {square}`.", $"`r = ({r})^2 = {Square}`", $"`S_{some} = ({square}(({Square})^{some} - 1))/({Square} - 1)`", $"`S_{some} = {Fixed(sum, 2)}` cm²" },
                Show = Look("The front faces are gold now. Each one is a square. Calculate the areas of the first two squares, and compare them.", 1, some, "`a = ?` and `r = ?` for the areas"), Prove = Look($"The edges have the ratio `{r}`, but the gold squares have the ratio `{Square}`.", 1, some, $"`S_{some} = {Ink(InkSum, Fixed(sum, 2))}`")
            });
            Fraction power = Pow(r, which - 1);
            Questions.Add(find = new Question
            {
                Number = "1.3", Concept = "Which term has this value?", Marks = 4, Level = 3, Ask = $"Lindiwe puts a gold ribbon around the four edges of one front face. The ribbon is exactly `{Round}` cm long. Which cube is it? Count from the ground.", Reply = PatternsParts.Whole(which, "the number of the cube"),
                Slips = { new Slip { Code = "n-minus-1", Typed = () => (which - 1).ToString(), Help = "That is the value of `n - 1`. What is `n`?" }, new Slip { Code = "one-too-many", Typed = () => (which + 1).ToString(), Help = "Test your answer: the first cube has `n = 1`." } },
                Working = () => new[] { $"The edge of this cube is `{Round} / 4 = {T(which)}`", $"`{a}({r})^(n-1) = {T(which)}`", $"`({r})^(n-1) = {power} = ({r})^{which - 1}`. Or use a logarithm: `n - 1 = log_r ({power})`", $"`n - 1 = {which - 1}`, so `n = {which}`" },
                Show = Look("The ribbon goes around one gold square, so it is as long as four edges. How long is one edge of this cube?", 1, Cubes, $"`4 * T_n = {Round}`"), Prove = Look($"Cube {which} is the top cube now. Its edge is `{T(which)}` cm, and that is about {Quest.Text.Num(E(which), 2)} cm.", 1, which, $"`4 * T_{which} = {Round}`")
            });
            Questions.Add(never = new Question
            {
                Number = "1.4", Concept = "A value that the sum never reaches", Marks = 2, Level = 3, Ask = $"Themba says: \"If we put more and more cubes on the tower, one day it will be {goal} cm high.\" Is he right? First calculate, and then choose the answer with the right reason.",
                Options = new[] { $"No, because `S_oo = {Whole}`, and this is less than {goal}.", "Yes, because every cube makes the tower higher.", "Yes, because a tower without a last cube has no greatest height.", $"No, because `S_oo = {Whole - a}`, and this is less than {goal}.", "No, because nobody can see such small cubes." }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "always-higher", Help = "It is true that every cube makes the tower higher. But how much is that in all? Calculate `S_oo`." }, new Slip { Option = 2, Code = "endless-is-large", Help = "A sum with endless terms can still have a limit. What is `r` here?" }, new Slip { Option = 3, Code = "wrong-first-term", Help = "Did you use the second cube as the first term? The tower starts with the largest cube." }, new Slip { Option = 4, Code = "not-mathematics", Help = "In mathematics, cubes can be as small as you like. Use a calculation as your reason." } },
                Why = $"`S_oo = a/(1 - r) = {a}/(1 - {r}) = {Whole}`. The height comes as close to {Quest.Text.Num(Whole.Value, 2)} cm as you like, but it is never more. So the tower never reaches {goal} cm.",
                Show = Look($"The orange line is at {goal} cm. These are only the first three cubes. Which formula gives the height of a tower without a last cube?", 4, 3, "`S_oo = ?`"), Prove = Look($"The blue line is at {Quest.Text.Num(Whole.Value, 2)} cm. Even without a last cube, the tower is not higher than this line.", 4, Cubes, $"`S_oo = {a}/(1 - {r}) = {Ink(InkSum, Whole)}`", true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The outside of a tower without end", Marks = 4, Level = 4, Unit = "cm²", Ask = "Imagine that the tower has no last cube. Lindiwe paints everything that she can see: the four sides of each cube, and the part of each top that is not under the next cube. Calculate the painted area. If you round, use two decimals.", Reply = Cm(Outside, "an area"),
                Slips = { new Slip { Code = "sides-only", Typed = () => Sides.ToString(), Help = "That is the area of all the sides. What about the tops?" }, new Slip { Code = "whole-tops", Typed = () => (5 * a * a / (1 - Square)).ToString(), Help = "You counted the whole top of each cube. But the next cube covers a part of it." }, new Slip { Code = "ratio-of-the-edges", Typed = () => (4 * a * a / (1 - r) + a * a).ToString(), Help = $"You used `r = {r}` for the areas. What is the ratio of the areas?" }, new Slip { Code = "one-side", Typed = () => (a * a / (1 - Square) + a * a).ToString(), Help = "Every cube has four sides." } },
                Working = () => new[] { $"The sides of cube 1: `4 * {a}^2 = {Num(4 * a * a)}`. The ratio of the areas is `{Square}`.", $"All the sides: `S_oo = {Num(4 * a * a)}/(1 - {Square}) = {Sides}`", $"From above, all the parts of the tops together make one square, as large as the top of cube 1: `{a}^2 = {square}`", $"Painted area: `{Sides} + {square} = {Outside}`{(Outside.IsWhole ? "" : $", which is {(Math.Abs(Outside.Value * 100 - Math.Round(Outside.Value * 100)) < 1e-6 ? "" : "about ")}{Fixed(Outside.Value, 2)}")} cm²" },
                Show = Look("You look at the tower from high above. The green parts are the parts of the tops that need paint. Look at all of them together. Do you need the area of each part?", 2, Cubes, "sides + tops = ?"), Prove = Look($"From above, the green parts make one square with an edge of {a} cm. The sides need `{Sides}` cm² more.", 2, Cubes, $"`{Sides} + {square} = {Ink(InkSum, Outside)}`", true)
            });
            string term = $"{c} * {q}^(n-1)"; Reply amount = Reply.Exact(Paint, rounded: 4); amount.Hint = "a fraction"; amount.Keys = new[] { "/", "(", ")", "," };
            Questions.Add(litres = new Question
            {
                Number = "1.6", Concept = "The sum of 1/T_n", Marks = 3, Level = 3, Unit = "litre", Ask = $"Lindiwe also paints loose cubes for the grass. Each next cube is smaller, and one litre of paint is enough for `T_n = {term}` cubes of size `n`. She paints one cube of each size, without end. Calculate how much paint she needs: `sum_(n=1)^(oo) 1/T_n`. Give your answer as a fraction.", Reply = amount,
                Slips = { new Slip { Code = "ratio-not-turned", Typed = () => (new Fraction(1, c) / (1 - q)).ToString(), Help = $"The terms `1/T_n` become smaller. Is their ratio {q}?" }, new Slip { Code = "first-term-not-turned", Typed = () => (c / (1 - new Fraction(1, q))).ToString(), Help = $"The first term is `1/T_1`, and not `T_1`. One cube of size 1 doesn't need {c} litres." }, new Slip { Code = "first-term-only", Typed = () => new Fraction(1, c).ToString(), Help = "That is the paint for the first cube only." } },
                Working = () => new[] { $"`1/{c} + 1/{c * q} + 1/{c * q * q} + ...`", $"`S_oo = (1/{c})/(1 - 1/{q})`", $"`S_oo = {Paint}`" },
                Show = Look($"One litre is enough for {c} cubes of size 1. How much of a litre does only one of them need? And one cube of size 2?", 3, 0, $"`T_n = {term}`"), Prove = Look("In the glass, there is one layer of paint for each cube. The layers get so thin that they never fill more than this.", 3, 0, $"`S_oo = (1/{c})/(1 - 1/{q}) = {Ink(InkSum, Paint)}`")
            });
        }
    }
}
