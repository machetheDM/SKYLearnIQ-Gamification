using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A garden (Px + p)(x + q) with four beds. The learner sets the numbers in Px^2 + …x + …, and changes x: two expressions are equal only if the two areas
    /// stay the same for every x. In the questions the four beds become a table for multiplying, in which a side may also be negative.
    /// </summary>
    public class GardenBeds : MathsActivity
    {
        class Plot { public int P = 1, A, B; public int Mid => P * B + A; public int End => A * B; public string Product => AlgebraParts.Product(Bracket(P, A), Bracket(1, B)); public string Sum => Poly("x", P, Mid, End); }
        static readonly string[] Ground = { "C2703D", "4F9D5B", "3B82C4", "E0A526" }; const string InkA = "7DB4FF", InkB = "FBBF24";
        readonly Plot[] plots = new Plot[3]; Plot now; int round; bool guest, open; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<double> same = new HashSet<double>();
        LabSlider x, mid, end; Plane plane; readonly Outline[] beds = new Outline[4]; readonly Name[] inside = new Name[4]; Name top1, top2, side1, side2; readonly Prop[] plants = new Prop[100];
        int k1, k2, k3, l1, l2, l3, l4, m1, m2, e1, e2, sq, t1, t2, t3;

        public override string Id => "garden-beds";
        public override string Title => "Four beds in one garden";
        public override string Topic => Grade9Maths.Expressions;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Multiply two brackets with the help of four garden beds, and test with different values of `x` whether two expressions are always equal.";
        public override string[] Method => new[]
        {
            "The garden is a rectangle. Its two sides are the two brackets, and two paths divide it into four beds.",
            "Write the total area without brackets: set the two numbers in your expression with the sliders.",
            "Change `x`. The garden and your expression must have the same area for EVERY value of `x`, and not only for one.",
            "Press Record when you are sure. Do three gardens. Then look at the second one again: how many beds does a square garden have?"
        };
        public override string Model => "The paths between the beds have no width. Lengths are in metres. In the questions a side may be negative; then the four beds are only a table that helps you to multiply.";
        public override string[] DataSheet => new[] { "Area of a rectangle = length × breadth", "Like terms have the same letters with the same powers: `3x` and `5x` are like terms, `3x` and `3x^2` are not.", "The coefficient of `x` in `x^2 - 4x + 1` is `-4`." };

        protected override void Build()
        {
            Choose(); now = plots[0]; Scene.Room = "AlgebraExamGarden"; for (int i = 0; i < plants.Length; i++) plants[i] = Scene.Add("AlgebraExamSpinach"); plane = new Plane(Scene, -1, 14, -1, 14, 1, 1, new V3(-5, 0.12, -4), true) { Axes = false, Grid = false, Numbers = false };
            for (int i = 0; i < 4; i++) { beds[i] = plane.Polygon("FFFFFF", Ground[i]); beds[i].Alpha = 0.92; inside[i] = plane.Name("", 0, 0); inside[i].Middle = true; inside[i].Pixels = 17; }
            top1 = plane.Name("", 0, 0, 90); top2 = plane.Name("", 0, 0, 90); side1 = plane.Name("", 0, 0, 180); side2 = plane.Name("", 0, 0, 180); foreach (var n in new[] { top1, top2, side1, side2 }) n.Pixels = 17;
            x = Slider("x", "Value of `x`", 1, 8, 0.5, 3, "", () => Look()); mid = Slider("mid", "Number in front of `x`", 0, 16, 1, 0, "", () => { same.Clear(); Look(); }); end = Slider("end", "Number at the end", 0, 36, 1, 0, "", () => { same.Clear(); Look(); });
            x.Visible = () => !guest; mid.Visible = end.Visible = () => !guest && !kept.Contains(round);
            Button("next", "Next garden", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to my gardens", Lay, true).Visible = () => guest;
            Read("Garden", () => guest ? "?" : Num(Area) + " m²"); Read("Your expression", () => guest ? "?" : Num(Mine) + " m²");
            Formula = () => guest ? $"`{now.Product}{(open ? " = " + now.Sum : " = ?")}`" : $"`{now.Product} {(Equal ? "=" : "!=")} {Text}`";
            Table.Columns = new[] { new Column("Sides"), new Column("Beds"), new Column("Without brackets") }; Lay(); Ask();
        }

        void Choose()
        {
            int R(int a, int b) => Random.Next(a, b + 1); int a1, b1; do { a1 = R(2, 5); b1 = R(2, 6); } while (a1 == b1); plots[0] = new Plot { A = a1, B = b1 }; int c = R(3, 5); plots[1] = new Plot { A = c, B = c }; do { a1 = R(1, 4); b1 = R(2, 5); } while (a1 == b1 || a1 == 2 * b1); plots[2] = new Plot { P = 2, A = a1, B = b1 };
            k1 = R(2, 9); k2 = -R(3, 9); do k3 = R(2, 9); while (k3 == -k2 || k3 == k1);
            l1 = R(4, 9); l3 = R(1, l1 - 2); l2 = R(2, 6); do l4 = R(2, 7); while (l4 == l2); m1 = R(2, 5); m2 = R(2, 7);
            do { e1 = R(2, 8); e2 = R(2, 9); } while (e1 == e2); sq = R(4, 9); do { t1 = R(2, 7); t2 = R(2, 7); t3 = R(2, 9); } while (t1 == t2 || t1 - t2 + t3 == 0 || Math.Abs(t1 - t2 + t3) == 1);
        }

        // ---- the two areas
        double X => x.Value; double Area => (now.P * X + now.A) * (X + now.B); double Mine => now.P * X * X + mid.Value * X + end.Value; bool Equal => Math.Abs(Area - Mine) < 1e-9; bool Always => mid.Value == now.Mid && end.Value == now.End;
        string Text => Poly("x", now.P, (int)mid.Value, (int)end.Value);
        void Look()
        {
            if (guest) return; if (Equal) same.Add(X); else same.Clear();
            Message = kept.Contains(round) ? Ready : Equal ? same.Count < 3 ? $"The two areas are equal for `x = {Num(X)}`. Are they equal for other values of `x` too?" : "They were equal for every value that you tried. Record it." : same.Count == 0 && Close ? "The two areas are not the same. Change your two numbers." : Task;
        }
        bool Close => mid.Value > 0 || end.Value > 0;
        string Ready => round == 2 ? "All three gardens are done. Change `x` and see that the areas stay equal. Then go to the questions." : "This garden is done. Press Next garden.";
        string Task => $"Garden {round + 1} has the sides `{Poly("x", now.P, now.A)}` and `x + {now.B}`. What is its area without brackets? Set the two numbers.";
        void Lay() { guest = open = false; now = plots[round]; same.Clear(); bool done = kept.Contains(round); mid.Value = done ? now.Mid : 0; end.Value = done ? now.End : 0; x.Value = 3; Message = done ? Ready : Task; }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your gardens first."; return null; } if (kept.Contains(round)) { Message = Ready; return null; }
            if (!Always)
            {
                Message = Equal ? $"The areas are equal only for some values of `x`. Try another value, and compare again." : end.Value != now.End ? end.Value == now.A + now.B ? $"The bed in the corner has the sides {now.A} and {now.B}. Its area is their product, not their sum." : $"Look at the bed in the corner first. Its sides are {now.A} and {now.B}." : mid.Value == 0 ? "You have two beds. The garden has four: what are the areas of the other two?" : $"Two beds have a side with `x`: one is `{Sum((now.P, "x"))}` by {now.B}, and the other one is {now.A} by `x`. Add their areas.";
                return null;
            }
            if (same.Count < 2) { Message = "It fits for this `x`. Change `x` to see if it always fits, and then record."; return null; }
            kept.Add(round); Message = Ready; return new Cell[] { $"`{now.Product}`", $"`{Sum((now.P, "x^2"))}`, `{Sum((now.P * now.B, "x"))}`, `{Sum((now.A, "x"))}`, `{now.End}`", $"`{now.Sum}`" };
        }

        protected override void Tick(double dt)
        {
            double w = guest ? 4.6 : X * now.P, h = guest ? 4.6 : X, a = guest ? 3.6 : now.A, b = guest ? 3.6 : now.B, all = Math.Max(w + a, h + b), pad = Math.Max(1.1, all * 0.14);
            // the garden keeps its size on the screen and grows a little with x, so that the learner sees the beds change
            plane.Window(-pad * 1.5, w + a + pad * 0.7, -pad * 0.4, h + b + pad); plane.Fill(74, 60, 10);
            void Bed(int i, double x0, double x1, double y0, double y1, string area) { beds[i].Points = new[] { (x0, y0), (x1, y0), (x1, y1), (x0, y1) }; inside[i].To((x0 + x1) / 2, (y0 + y1) / 2); inside[i].Text = guest ? open ? $"`{area}`" : "?" : kept.Contains(round) ? $"`{area}`" : "?"; }
            Bed(0, 0, w, b, h + b, Sum((now.P, "x^2"))); Bed(1, w, w + a, b, h + b, Sum((now.A, "x"))); Bed(2, 0, w, 0, b, Sum((now.P * now.B, "x"))); Bed(3, w, w + a, 0, b, $"{now.End}");
            top1.Text = $"`{Sum((now.P, "x"))}`"; top1.To(w / 2, h + b); top2.Text = $"`{(guest && now.A > 0 ? "+" : "")}{now.A}`"; top2.To(w + a / 2, h + b); side1.Text = "`x`"; side1.To(0, b + h / 2); side2.Text = $"`{(guest && now.B > 0 ? "+" : "")}{now.B}`"; side2.To(0, b / 2);
            // plants in every bed, in rows. A table has no plants.
            int n = 0; double gap = all / 9.5; if (!guest) foreach (var (x0, x1, y0, y1) in new[] { (0, w, b, h + b), (w, w + a, b, h + b), (0, w, 0, b), (w, w + a, 0, b) })
            {
                int across = Math.Max(1, (int)((x1 - x0) / gap)), deep = Math.Max(1, (int)((y1 - y0) / gap));
                for (int i = 0; i < across; i++) for (int k = 0; k < deep && n < plants.Length; k++) { var s = plants[n++]; s.At = plane.At(x0 + (i + 0.5) * (x1 - x0) / across, y0 + (k + 0.5) * (y1 - y0) / deep); s.Scale = gap * 0.75; s.Visible = true; }
            }
            for (; n < plants.Length; n++) plants[n].Visible = false;
        }

        // ---- the questions
        Action Grid(int a, int b, string say, bool show = false) => () => { guest = true; now = new Plot { A = a, B = b }; open = show; Message = say; };
        void Ask()
        {
            string quad = Poly("x", k1, k2, k3);
            Questions.Add(new Question
            {
                Concept = "Coefficient of a term", Marks = 1, Level = 1, Ask = $"Write down the coefficient of `x` in `{quad}`.", Reply = Reply.Exact($"{k2}"),
                Slips = { new Slip { Code = "sign-left-out", Typed = () => $"{-k2}", Help = "The sign in front of a term belongs to its coefficient." }, new Slip { Code = "constant", Typed = () => $"{k3}", Help = "That is the constant term: it has no x." }, new Slip { Code = "other-term", Typed = () => $"{k1}", Help = "That is the coefficient of x². Look at the term with x only." } }, Working = () => new[] { $"The term with `x` is `{k2}x`, so its coefficient is `{k2}`." }
            });
            Questions.Add(new Question
            {
                Concept = "Add like terms", Marks = 2, Level = 1, Ask = $"Simplify: `{l1}x^2 + {l2}x - {l3}x^2 + {l4}x`", Reply = Reply.Expression(Poly("x", l1 - l3, l2 + l4, 0), Form.Simplest),
                Slips = { new Slip { Code = "unlike-terms", Typed = () => $"{l1 - l3 + l2 + l4}x^3", Help = "x² and x are not like terms, so you can't add them together." }, new Slip { Code = "unlike-terms", Typed = () => $"{l1 - l3 + l2 + l4}x^2", Help = "x² and x are not like terms, so you can't add them together." }, new Slip { Code = "sign-left-out", Typed = () => Poly("x", l1 + l3, l2 + l4, 0), Help = "Look at the sign in front of the third term." } },
                Working = () => new[] { $"`= {l1}x^2 - {l3}x^2 + {l2}x + {l4}x`", $"`= {Poly("x", l1 - l3, l2 + l4, 0)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Multiply a bracket by one term", Marks = 2, Level = 1, Ask = $"Multiply out: `-{m1}x(x - {m2})`", Reply = Reply.Expression(Poly("x", -m1, m1 * m2, 0), Form.Simplest),
                Slips = { new Slip { Code = "sign-of-second-term", Typed = () => Poly("x", -m1, -m1 * m2, 0), Help = "A negative number times a negative number is positive." }, new Slip { Code = "second-term-forgotten", Typed = () => $"{Poly("x", -m1, 0, 0)} - {m2}", Help = "The term in front multiplies BOTH terms in the bracket." } }, Working = () => new[] { $"`-{m1}x * x = -{m1}x^2`, and `-{m1}x * (-{m2}) = +{m1 * m2}x`", $"`= {Poly("x", -m1, m1 * m2, 0)}`" }
            });
            string both = $"(x + {e1})(x - {e2})", ans = Poly("x", 1, e1 - e2, -e1 * e2);
            Questions.Add(new Question
            {
                Concept = "Multiply two brackets", Marks = 2, Level = 2, Ask = $"Multiply out and simplify: `{both}`", Reply = Reply.Expression(ans, Form.Simplest),
                Slips = { new Slip { Code = "first-and-last-only", Typed = () => Poly("x", 1, 0, -e1 * e2), Help = "You multiplied the first terms and the last terms. What about the other two beds?" }, new Slip { Code = "sign-of-the-middle", Typed = () => Poly("x", 1, e2 - e1, -e1 * e2), Help = "Check the signs of the two terms with x." }, new Slip { Code = "sign-of-the-end", Typed = () => Poly("x", 1, e1 - e2, e1 * e2), Help = "A positive number times a negative number is negative." }, new Slip { Code = "added-not-subtracted", Typed = () => Poly("x", 1, e1 + e2, -e1 * e2), Help = "One of the two terms with x is negative." } },
                Working = () => new[] { $"`= x^2 - {e2}x + {e1}x - {e1 * e2}`", $"`= {ans}`" }, Show = Grid(e1, -e2, "A side can't be negative, but the four beds still help as a table. Multiply the two terms of every bed."), Prove = Grid(e1, -e2, "Every term of the one bracket meets every term of the other one. Add the two terms with `x`.", true)
            });
            Questions.Add(new Question
            {
                Concept = "The square of a bracket", Marks = 2, Level = 2, Ask = $"Multiply out and simplify: `(x - {sq})^2`", Reply = Reply.Expression(Poly("x", 1, -2 * sq, sq * sq), Form.Simplest),
                Slips = { new Slip { Code = "only-two-beds", Typed = () => Poly("x", 1, 0, sq * sq), Help = "You squared each term. A square garden has four beds too: which two did you leave out?" }, new Slip { Code = "only-two-beds", Typed = () => Poly("x", 1, 0, -sq * sq), Help = "You squared each term. A square garden has four beds too: which two did you leave out?" }, new Slip { Code = "middle-only-once", Typed = () => Poly("x", 1, -sq, sq * sq), Help = "Two beds have the same area. Count both." }, new Slip { Code = "sign-of-the-end", Typed = () => Poly("x", 1, -2 * sq, -sq * sq), Help = "The last term is a negative number times a negative number." } },
                Working = () => new[] { $"`= (x - {sq})(x - {sq})`", $"`= x^2 - {sq}x - {sq}x + {sq * sq}`", $"`= {Poly("x", 1, -2 * sq, sq * sq)}`" }, Show = Grid(-sq, -sq, "Write the bracket twice. Then multiply the two terms of every bed."), Prove = Grid(-sq, -sq, "The two beds with `x` are equal, so the middle term comes twice.", true)
            });
            string tail = Poly("x", 1, t3 == 0 ? 0 : -t3); int c1 = t1 - t2 + t3, c0 = -t1 * t2;
            Questions.Add(new Question
            {
                Concept = "Multiply out first, and then subtract", Marks = 4, Level = 3, Ask = $"Simplify: `(x + {t1})(x - {t2}) - x({tail})`", Reply = Reply.Expression(Sum((c1, "x"), (c0, "")), Form.Simplest),
                Slips = { new Slip { Code = "minus-only-first", Typed = () => Sum((t1 - t2 - t3, "x"), (c0, "")), Help = "The minus sign in front of x changes the sign of both terms: −x times −" + t3 + " is positive." }, new Slip { Code = "added-the-second", Typed = () => Poly("x", 2, t1 - t2 - t3, c0), Help = "The second product must be subtracted." } },
                Working = () => new[] { $"`= x^2 - {t2}x + {t1}x - {t1 * t2} - x^2 + {t3}x`", $"`= {Sum((c1, "x"), (c0, ""))}`" }, Show = Grid(t1, -t2, $"The table helps with the first product. Then multiply `-x` by both terms of `({tail})`."), Prove = Grid(t1, -t2, "These four terms come first. Then `-x^2` takes away the `x^2`.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Equal for every value", Marks = 1, Level = 2, Ask = $"Sipho says: `(x + {sq})^2 = x^2 + {sq * sq}`. He tests it with `x = 0`, and both sides are {sq * sq}. What do you tell him?", Options = new[] { $"Test another value, such as `x = 1`: then the left side is {(1 + sq) * (1 + sq)} and the right side is {1 + sq * sq}", "He is right, because both sides are equal", "He is right, but only if `x` is positive", "He made a mistake: with `x = 0` the sides are different" },
                Why = "Two expressions are equal only if they have the same value for EVERY `x`. One value that fits is not enough, but one value that does not fit shows that they are different.", Slips = { new Slip { Option = 1, Code = "one-value-tested", Help = "One value fits. Do other values fit too?" }, new Slip { Option = 2, Code = "one-value-tested", Help = "Try a positive number, such as 1, on both sides." } }
            });
        }
    }
}
