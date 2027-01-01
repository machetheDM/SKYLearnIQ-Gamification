using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A kraal (2x + a) by (x + b) with a square shed x by x in one corner. Perimeter, area, what is left, a value for x, and then two other kraals of which the
    /// area and one side are known: factorise to find the other side.
    /// </summary>
    public class SheepKraal : MathsProblem
    {
        int a, b, at, p, q, k, r, about; LabSlider x; Plane plane; Outline land, shed; Shape ground, roof; Name top, side, in1, in2, mid; readonly Prop[] sheep = new Prop[7]; readonly Prop[] posts = new Prop[30]; Question round, whole, free, value, other, last;

        public override string Id => "exam-algebra-kraal";
        public override string Title => "The kraal with the shed";
        public override string Topic => Grade9Maths.Expressions;
        public override int SchoolGrade => 9;
        public override string Aim => "Write the perimeter and the area of a kraal with `x`, and factorise an area to find a missing side.";
        public override string[] Problem => new[]
        {
            "Mr Dlamini builds a rectangular kraal for his sheep near Matatiele. He does not know yet how large it must be, so he writes the lengths with `x`. All lengths are in metres.",
            $"The kraal is `2x + {a}` long and `x + {b}` wide. In one corner of the kraal stands a square shed with sides of `x`.",
            "Later he plans two other kraals, B and C."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 46 and 47", "GEC 2025 P1, question 62", "GEC 2023 P1, question 62" };
        public override string Model => "The fence and the walls of the shed are lines without a thickness. The sheep are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "Perimeter: the distance around the outside.", "Area of a rectangle = length × breadth", "To factorise: first a common factor, then two squares or a trinomial." };
        string Free => "Change `x`. The kraal and the shed grow together.";

        protected override void Build()
        {
            int R(int m, int n) => Random.Next(m, n + 1); do { a = R(1, 6); b = R(2, 7); } while (a == b || a == 2 * b || 2 * b + a == 0); at = R(3, 8); do { p = R(2, 6); q = R(2, 9); } while (p == q); do { k = R(2, 5); r = R(2, 6); } while (k == r);
            Scene.Room = "AlgebraExamGarden"; plane = new Plane(Scene, 0, 16, 0, 12, 1, 1, new V3(-7, 0.1, -5), true) { Axes = false, Grid = false, Numbers = false };
            ground = Scene.Shape("D9B77E"); roof = Scene.Shape("94A3B8"); land = plane.Line("7C4A21"); land.Pixels = 6; shed = plane.Line("334155"); shed.Pixels = 4; land.Closed = shed.Closed = true;
            Name N(double s, string c = "0F172A") { var n = plane.Name("", 0, 0, s, c); n.Pixels = 16; return n; } top = N(90); side = N(180); in1 = N(270, "1D4ED8"); in2 = N(180, "1D4ED8"); mid = N(0); mid.Middle = true;
            for (int i = 0; i < sheep.Length; i++) sheep[i] = Scene.Add("AnalyticalSheep"); for (int i = 0; i < posts.Length; i++) posts[i] = Scene.Add("AnalyticalPost");
            x = Slider("x", "Value of `x`", 2, 8, 0.5, 5, "m", () => { about = 0; Message = Free; }); Ask();
            Read("`x`", () => about >= 5 ? "?" : Num(x.Value) + " m"); ReadAfter(round, "Perimeter", () => about >= 5 ? "–" : Num(6 * x.Value + 2 * (a + b)) + " m"); ReadAfter(free, "For the sheep", () => about >= 5 ? "–" : Num((2 * x.Value + a) * (x.Value + b) - x.Value * x.Value) + " m²");
            Formula = () => about == 5 ? $"`({Sum((1, "x"), (p, ""))}) * ? = {Poly("x", 1, p + q, p * q)}`" : about == 6 ? $"`(x + {r}) * ? = {Poly("x", k, 0, -k * r * r)}`" : $"`\"length\" = 2x + {a}`, `\"width\" = x + {b}`"; Message = Free;
        }

        protected override void Pose(double dt)
        {
            bool plan = about >= 5; double X = x.Value, w = plan ? 11 : 2 * X + a, h = plan ? 7 : X + b, pad = Math.Max(1, Math.Max(w, h * 1.3) * 0.11); plane.Window(-pad * 1.9, w + pad * 0.8, -pad * 0.6, h + pad); plane.Fill(76, 60, 10);
            land.Points = new[] { (0.0, 0.0), (w, 0), (w, h), (0, h) }; shed.Visible = in1.Visible = in2.Visible = !plan; shed.Points = new[] { (w - X, 0.0), (w, 0), (w, X), (w - X, X) };
            V3 Low(double u, double v, double up) => plane.Origin + new V3(u, up, v); ground.Boxes(new[] { (Low(0, 0, -0.05), Low(w, h, 0)) }); roof.Visible = !plan; roof.Boxes(new[] { (Low(w - X, 0, 0), Low(w, X, 0.35)) });
            top.To(w / 2, h); side.To(0, h / 2); top.Text = plan ? about == 5 ? $"`x + {p}`" : $"`x + {r}`" : $"`2x + {a}`"; side.Text = plan ? about == 5 ? other.Closed ? $"`x + {q}`" : "?" : last.Closed ? $"`{k}(x - {r})`" : "?" : $"`x + {b}`"; in1.Text = in2.Text = "`x`"; in1.Side = 90; in1.To(w - X / 2, X); in2.To(w - X, X / 2);
            mid.Text = about == 5 ? $"`{Poly("x", 1, p + q, p * q)}`" : about == 6 ? $"`{Poly("x", k, 0, -k * r * r)}`" : "shed"; mid.To(plan ? w / 2 : w - X / 2, plan ? h / 2 : X / 2.6);
            // the sheep stand in the part that is left: to the left of the shed, and above it
            double one = Math.Min(w, h * 1.4) / 12; var spots = new[] { (0.2, 0.25), (0.55, 0.5), (0.25, 0.75), (0.8, 0.15), (0.5, 0.85), (0.15, 0.5), (0.85, 0.8) }; double free = plan ? w : w - X;
            for (int i = 0; i < sheep.Length; i++) { var s = sheep[i]; s.Visible = true; s.At = plane.At(one * 0.9 + spots[i].Item1 * (free - 1.8 * one), one * 0.9 + spots[i].Item2 * (h - 1.8 * one)); s.Turn = new V3(0, i * 77 % 360, 0); s.Scale = one * 2.4; if (plan && Math.Abs(spots[i].Item1 - 0.5) < 0.2 && Math.Abs(spots[i].Item2 - 0.5) < 0.2) s.Visible = false; }
            double round1 = 2 * (w + h); for (int i = 0; i < posts.Length; i++) { double d = round1 * i / posts.Length; var (u, v) = d < w ? (d, 0.0) : d < w + h ? (w, d - w) : d < 2 * w + h ? (2 * w + h - d, h) : (0, round1 - d); posts[i].At = plane.At(u, v); posts[i].Scale = one * 0.8; }
        }
        Action Look(int question, string say, double to = 5) => () => { about = question; x.Value = to; about = question; Message = say; };

        void Ask()
        {
            string area = Poly("x", 2, a + 2 * b, a * b), rest = Poly("x", 1, a + 2 * b, a * b); int v = at * at + (a + 2 * b) * at + a * b;
            Questions.Add(round = new Question
            {
                Number = "1.1", Concept = "Perimeter with x", Marks = 3, Level = 2, Ask = "Write the perimeter of the kraal in terms of `x`, in its simplest form.", Reply = Reply.Expression(Sum((6, "x"), (2 * (a + b), "")), Form.Simplest),
                Slips = { new Slip { Code = "two-sides-only", Typed = () => Sum((3, "x"), (a + b, "")), Help = "You walked along two sides. A rectangle has four." }, new Slip { Code = "area-for-perimeter", Typed = () => area, Help = "That is the area. The perimeter is the distance around." }, new Slip { Code = "unlike-terms", Typed = () => $"{6 + 2 * (a + b)}x", Help = "A term with x and a number are not like terms. You can't add them together." }, new Slip { Code = "second-term-not-doubled", Typed = () => Sum((6, "x"), (a + b, "")), Help = "The 2 multiplies both terms in the bracket." } },
                Working = () => new[] { $"`= 2(2x + {a}) + 2(x + {b})`", $"`= 4x + {2 * a} + 2x + {2 * b}`", $"`= {Sum((6, "x"), (2 * (a + b), ""))}`" }, Show = Look(1, "Walk around the kraal along the fence. Which four lengths do you add?")
            });
            Questions.Add(whole = new Question
            {
                Number = "1.2", Concept = "Multiply two brackets", Marks = 2, Level = 2, Ask = "Write the area of the whole kraal, with the shed, without brackets.", Reply = Reply.Expression(area, Form.Simplest),
                Slips = { new Slip { Code = "first-and-last-only", Typed = () => Poly("x", 2, 0, a * b), Help = "You multiplied the first terms and the last terms. What about the other two products?" }, new Slip { Code = "middle-half", Typed = () => Poly("x", 2, a + b, a * b), Help = $"Check the product of 2x and {b}." } },
                Working = () => new[] { $"`= (2x + {a})(x + {b})`", $"`= 2x^2 + {2 * b}x + {a}x + {a * b}`", $"`= {area}`" }, Show = Look(2, "Multiply the length and the width. Each term of the one bracket meets each term of the other one.")
            });
            Questions.Add(free = new Question
            {
                Number = "1.3", Concept = "Subtract an area", Marks = 2, Level = 2, Ask = "The sheep can't use the floor of the shed. Write the area that is left for the sheep in its simplest form.", Reply = Reply.Expression(rest, Form.Simplest),
                Follow = () => { if (!whole.Missed) return null; try { var typed = Expr.Read(whole.Typed); double c = typed.At(_ => 0), u = typed.At(_ => 1), m = typed.At(_ => -1), a2 = (u + m) / 2 - c, a1 = (u - m) / 2; if (typed.Vars().Count != 1 || Math.Abs(typed.At(_ => 2) - 4 * a2 - 2 * a1 - c) > 1e-9 || new[] { a2, a1, c }.Any(z => z != Math.Round(z))) return null; string s = Poly("x", (int)a2 - 1, (int)a1, (int)c); return s == rest || s == "0" ? null : Reply.Expression(s, Form.Simplest); } catch (MathError) { return null; } },
                Slips = { new Slip { Code = "shed-added", Typed = () => Poly("x", 3, a + 2 * b, a * b), Help = "The shed takes space away from the sheep." }, new Slip { Code = "side-for-area", Typed = () => Poly("x", 2, a + 2 * b - 1, a * b), Help = "You took x away. The floor of the shed is a square with sides of x." } },
                Working = () => new[] { $"`= {area} - x^2`", $"`= {rest}`" }, Show = Look(3, "The brown part is for the sheep. What is the area of the grey square?")
            });
            Questions.Add(value = new Question
            {
                Number = "1.4", Concept = "Substitute a value for x", Marks = 2, Level = 1, Unit = "m²", Ask = $"Calculate the area that is left for the sheep if `x = {at}`.", Reply = Reply.Exact($"{v}"),
                Slips = { new Slip { Code = "square-times-two", Typed = () => $"{2 * at + (a + 2 * b) * at + a * b}", Help = $"x² means x times x, and not 2 times x." }, new Slip { Code = "with-the-shed", Typed = () => $"{v + at * at}", Help = "That is the whole kraal. Take the shed away." } },
                Working = () => new[] { $"`= ({at})^2 + {a + 2 * b}({at}) + {a * b}`", $"`= {at * at} + {(a + 2 * b) * at} + {a * b} = {v}`" }, Show = Look(4, "Put the value in the place of every `x`. Use brackets."), Prove = Look(4, $"With `x = {at}`, the sheep have {v} m².", at)
            });
            string two = Poly("x", 1, p + q, p * q), three = Poly("x", k, 0, -k * r * r);
            Questions.Add(other = new Question
            {
                Number = "1.5", Concept = "Factorise to find a side", Marks = 2, Level = 3, Ask = $"Kraal B is a rectangle with an area of `{two}`. One side is `x + {p}`. Write down the length of the other side.", Reply = Reply.Expression($"x + {q}"),
                Slips = { new Slip { Code = "sum-not-product", Typed = () => $"x + {p * q - p}", Help = $"Multiply {p} by the number in your answer. Do you get the last term of the area?" }, new Slip { Code = "area-minus-side", Typed = () => Poly("x", 1, p + q - 1, p * q - p), Help = "You subtracted the side from the area. Length times width gives the area." } },
                Working = () => new[] { $"`{two} = (x + {p})(x + {q})`", $"The other side is `x + {q}`." }, Show = Look(5, $"Which number times {p} gives {p * q}? Test the middle term too.")
            });
            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "Factorise, and then divide", Marks = 4, Level = 3, Ask = $"Kraal C has an area of `{three}`, and one side is `x + {r}`. The other side is `({three})/(x + {r})`. Write it in its simplest form.", Reply = Reply.Expression($"{k}(x - {r})"),
                Slips = { new Slip { Code = "common-factor-lost", Typed = () => $"x - {r}", Help = $"Where is the {k}? It must stay in the answer." }, new Slip { Code = "cancelled-terms", Typed = () => $"{k}x - {k * r * r}", Help = "You may divide only by a FACTOR of the whole top. Factorise the top first." }, new Slip { Code = "sign-of-the-bracket", Typed = () => $"{k}(x + {r})", Help = "The top has two different brackets. Which one stays?" } },
                Working = () => new[] { $"`= ({k}(x^2 - {r * r}))/(x + {r})`", $"`= ({k}(x + {r})(x - {r}))/(x + {r})`", $"`= {k}(x - {r})`" }, Show = Look(6, "Factorise the area fully first. Then one of its factors is the side that you know.")
            });
        }
    }
}
