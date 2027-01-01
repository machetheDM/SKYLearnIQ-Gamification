using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A chicken run with an unknown width and a known length of fence, and four more equations.</summary>
    public class FenceEquation : Grade8Problem
    {
        int more, width, fence; LabSlider x; G8Shape grass, wire, posts; readonly Sign[] names = new Sign[2];
        public override string Id => "exam-g8-fence-equation"; public override string Title => "Fence for the chicken run"; public override string Topic => Grade8Topic.Equations;
        public override string Aim => "Write an equation from a story, and solve equations of different kinds.";
        public override string Model => "The gate is a part of the fence.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 9", "Gauteng, Grade 8 November 2018, question 7", "Gauteng, Grade 8 November 2017, question 3", "Gauteng, Grade 8 November 2020, question 6" };
        public override string[] Problem => new[] { $"A farmer builds a run for chickens. It is a rectangle that is {more} metres longer than it is wide. The fence around it is {fence} metres long.", "The width is `x` metres." };
        protected override void Build()
        {
            Scene.Room = "AlgebraExamGarden"; more = From(Random, 2, 7); width = From(Random, 4, 11); fence = 4 * width + 2 * more; grass = new G8Shape(Scene, "D9C08A"); wire = new G8Shape(Scene, "94A3B8", 0.5); posts = new G8Shape(Scene, "7C4A1E"); for (int i = 0; i < 2; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 16; }
            x = Slider("x", "Width of the run", 2, 14, 0.5, 2, "m"); Message = "Change the width. The length changes with it."; Read("Fence needed", () => Sealed || Questions.Count > 1 && !Questions[1].Closed ? "?" : $"{Exact.Num(4 * x.Value + 2 * more)} m"); Ask();
        }
        protected override void Pose(double dt)
        {
            double w = x.Value, l = w + more, u = Math.Min(8 / l, 4.6 / w), a = l * u / 2, b = w * u / 2; string key = $"{w}"; grass.Draw(key, m => m.Box(new V3(-a, 0, -b), new V3(a, 0.04, b))); wire.Draw(key, m => { foreach (double z in new[] { -b, b }) m.Box(new V3(-a, 0.05, z - 0.02), new V3(a, 0.7, z + 0.02)); foreach (double q in new[] { -a, a }) m.Box(new V3(q - 0.02, 0.05, -b), new V3(q + 0.02, 0.7, b)); return m; });
            posts.Draw(key, m => { foreach (double z in new[] { -b, b }) for (int i = 0; i <= 6; i++) { double q = -a + 2 * a * i / 6; m.Box(new V3(q - 0.05, 0, z - 0.05), new V3(q + 0.05, 0.8, z + 0.05)); } return m; }); double px = Scene.Pixel; names[0].Text = $"`x + {more}`"; names[0].At = new V3(0, 0, -b - 18 * px); names[1].Text = "`x`"; names[1].At = new V3(-a - 16 * px, 0.2, 0); PatternsParts.Frame(Scene, new V3(0, 0.2, 0), 9.4, 5.6, 0, 46); Scene.LowPitch = 10; Scene.HighPitch = 90;
        }
        Action See(double v, string h) => () => { x.Set(v); Message = h; };
        void Ask()
        {
            var eq = new StoryReply($"2x + 2(x + {more}) = {fence}");
            Add("1.1", Typed("Words to an equation", 2, 2, "Write an equation in `x` for the length of the fence.", eq, new[] { $"Length: `x + {more}`", $"`2x + 2(x + {more}) = {fence}`" }, See(3, "Walk along the fence. Which four sides do you pass?"), S("two-sides", $"x + x + {more} = {fence}", "You have only one length and one width. A rectangle has four sides."), S("more-once", $"4x + {more} = {fence}", $"Both long sides are {more} metres longer.")));
            Add("1.2", Typed("Solve the equation of a story", 3, 3, "How wide is the run?", Num(width, "m"), new[] { $"`2x + 2x + {2 * more} = {fence}`", $"`4x = {fence - 2 * more}`", $"`x = {width}`, so it is {width} m wide" }, See(4, "Multiply out the bracket first."), S("the-length", (width + more).ToString(), "That is the length. The question asks for the width."), S("forgot-the-more", Exact.Num(fence / 4.0), "That would be right for a square.")), See(width, "With this width the fence has the right length."));
            int x1 = -From(Random, 2, 8), p = From(Random, 5, 9), q = From(Random, 2, p - 2), b = From(Random, 2, 11), d = (p - q) * x1 + b; Reply X(Fraction v) => BalanceSteps.X(v);
            Add("1.3", Typed("Letters on both sides", 3, 2, $"Solve for `x`: `{Exact.Poly("x", p, b)} = {Exact.Poly("x", q, d)}`.", X(x1), new[] { $"`{p}x - {q}x = {d} - {b}`".Replace("-" + "-", "+"), $"`{p - q}x = {d - b}`", $"`x = {x1}`" }, () => Message = "Get the letters on one side and the numbers on the other.", S("sign", (-x1).ToString(), "Check the sign when you divide."), S("added-the-number", new Fraction(d + b, p - q).ToString(), $"Take {b} away on both sides.")));
            int v, k, m, x2, r; do { v = From(Random, 2, 5); k = From(Random, 1, 5); m = From(Random, 2, 8); x2 = v * m - k; r = m; } while (x2 <= 0); Add("1.4", Typed("Equation with a fraction", 3, 2, $"Solve for `x`: `(x + {k})/{v} = {r}`.", X(x2), new[] { $"`x + {k} = {r} * {v}`", $"`x + {k} = {r * v}`", $"`x = {x2}`" }, () => Message = $"The whole line above is divided by {v}. Undo that first.", S("subtracted-first", new Fraction((r - k) * v, 1).ToString(), $"First multiply both sides by {v}. Then take {k} away."), S("divided", new Fraction(r - k * v, v).ToString(), $"To undo dividing by {v}, multiply by {v}.")));
            int c = Of(Random, 2, 3), e = c == 2 ? From(Random, 3, 6) : From(Random, 2, 4), pow = (int)Math.Pow(c, e); Add("1.5", Typed("The letter as an exponent", 1, 2, $"Solve for `x`: `{c}^x = {pow}`.", X(e), new[] { $"`{pow} = {c}^{e}`, so `x = {e}`" }, () => Message = $"Write {pow} as a power of {c}.", S("divided", new Fraction(pow, c).ToString(), $"`{c}^x` is not `{c} * x`.")));
            var (kk, yy) = Of(Random, (4, 3), (4, 4), (4, 5), (5, 2), (5, 3), (4, 6)); int son = (kk - 2) * yy;
            Add("1.6", Typed("An equation from ages", 4, 4, $"A mother is {kk} times as old as her son. In {yy} years she will be {kk - 1} times as old as he is then. How old is the son now?", Num(son, "years"), new[] { $"Now: son `x`, mother `{kk}x`. In {yy} years: `x + {yy}` and `{kk}x + {yy}`", $"`{kk}x + {yy} = {kk - 1}(x + {yy})`", $"`{kk}x + {yy} = {kk - 1}x + {(kk - 1) * yy}`", $"`x = {son}`" }, () => Message = $"Write the four ages in `x`: two for now, and two for {yy} years later.", S("mother-stays-the-same", ((kk - 1) * yy).ToString(), $"The mother also becomes {yy} years older."), S("the-mother", (kk * son).ToString(), "That is the age of the mother."), S("years-later", (son + yy).ToString(), $"That is his age in {yy} years.")));
        }
    }
}
