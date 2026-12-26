using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// An investigation: squares are cut from the corners of a metal sheet, and the sides are folded up. Which cut gives the largest box?
    /// The learner finds that it is one sixth of the side of a square sheet, and proves it with a derivative. 1 cm is Cm in the scene.
    /// </summary>
    public class FoldABox : MathsActivity
    {
        const double Cm = 0.2, Thick = 0.05; static readonly int[] Sides = { 12, 18, 24, 30 }; static readonly string[] Inks = { "2563EB", "059669", "D97706", "DC2626" };
        static readonly (int l, int b, int x)[] Sheets = { (24, 9, 2), (40, 25, 5), (30, 14, 3), (48, 18, 4), (24, 15, 3), (32, 20, 4), (16, 10, 2) };
        LabChoice sheet; LabSlider cut; bool folded, free, hide; double fold, pour, l = 24, b = 24; string key = "";
        Shape metal, corners, seeds, lines; Sign nameX, nameL, nameB;

        public override string Id => "fold-a-box";
        public override string Title => "The largest box from one sheet";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Cut a square from each corner of a metal sheet and fold up the sides. Investigate which cut gives the box with the largest volume, and prove your rule.";
        public override string[] Method => new[]
        {
            "Choose a square sheet. Choose the cut `x`, and press Cut and fold.",
            "Record the volume. Try other cuts until you are sure which one gives the largest volume.",
            "Do the same for at least two other sheets. Write the best cut for each sheet on paper.",
            "Look for a rule that connects the best cut with the side of the sheet. That is your conjecture.",
            "Prove your conjecture with a derivative in the questions."
        };
        public override (string name, string value)[] Variables => new[] { ("Independent", "the cut, x"), ("Dependent", "the volume of the box"), ("Kept the same", "the side of the sheet, while you look for its best cut") };
        public override string Model => "Real metal has a thickness, and the corners must be soldered, so a real box is a little smaller. The box is drawn twice as large as it is, and it fills with maize to show its volume.";
        public override string[] DataSheet => new[] { "Volume of a rectangular box: length × breadth × height", "A local maximum: `V'(x) = 0`, and `V''(x) < 0`" };

        double X => cut.Value; double Volume(double x) => x * (l - 2 * x) * (b - 2 * x);

        protected override void Build()
        {
            Scene.Room = "CalculusWorkshop"; metal = Scene.Shape("C3CDD6"); lines = Scene.Shape("475569", 1, true); corners = Scene.Shape("DC2626"); seeds = Scene.Shape("F2C230");
            nameX = Scene.Label("", 0, 0, 0, 0.2, "B91C1C"); nameL = Scene.Label("", 0, 0, 0); nameB = Scene.Label("", 0, 0, 0); foreach (var s in new[] { nameX, nameL, nameB }) s.Pixels = 15;
            sheet = Choice("sheet", "Side of the square sheet", Sides.Select(s => $"{s} cm").ToArray(), () => { if (free) return; l = b = Sides[sheet.Index]; cut.Max = l / 2 - 0.5; cut.Set(1); if (cut.Value > cut.Max) cut.Value = cut.Max; Flat(); Message = $"A sheet of {l} cm by {b} cm. Which cut gives the largest box?"; });
            sheet.Index = 2; sheet.Visible = () => !free;
            cut = Slider("x", "Side of each cut, `x`", 0.5, 11.5, 0.5, 1, "cm", Flat); cut.Visible = () => !free;
            Button("fold", "", () => { folded = !folded; pour = 0; if (!free) Message = folded ? $"The box is {Text.Num(l - 2 * X)} cm long, {Text.Num(b - 2 * X)} cm wide and {Text.Num(X)} cm high. Record its volume." : "The sheet is flat again. Choose another cut."; }, true).Text = () => folded ? "Make it flat again" : "Cut and fold";
            Button("back", "Back to my sheets", Ready).Visible = () => free;

            Formula = () => hide ? "`V = ` length × breadth × height" : !free && !folded ? "`V = x(s - 2x)(s - 2x)`" : $"`V = {Num(X)} * {Num(l - 2 * X)} * {Num(b - 2 * X)} = {Num(Volume(X))}` cm³";
            Read("Sheet", () => $"{l} cm × {b} cm"); Read("Cut", () => hide ? "?" : $"`x = {Num(X)}` cm"); Read("Volume", () => hide || !folded ? "?" : $"{Text.Num(Volume(X))} cm³");
            Table.Columns = new[] { new Column("Sheet", "cm", 0), new Column("Cut `x`", "cm", 1), new Column("Side of the floor", "cm", 0), new Column("Volume", "cm³", 1) }; Table.Needed = 6; Table.MaxRows = 24;
            Ready(); Ask();
        }

        void Flat() { folded = false; }
        void Ready() { free = hide = folded = false; l = b = Sides[sheet.Index]; cut.Min = 0.5; cut.Max = l / 2 - 0.5; if (cut.Value > cut.Max) cut.Value = 1; Message = "Choose a cut and press Cut and fold. A larger cut makes a higher box, but a smaller floor."; }

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null; var g = new Graph { Title = "Volume against the cut", X = "cut x (cm)", Y = "volume (cm³)" };
            for (int i = 0; i < Sides.Length; i++) { var p = Table.Rows.Where(r => (int)r[0].Number == Sides[i]).Select(r => (r[1].Number, r[3].Number)).ToList(); if (p.Count > 0) g.Series.Add(new Series { Name = $"sheet of {Sides[i]} cm", Colour = Inks[i], Points = p }); }
            return g;
        }

        protected override void Tick(double dt)
        {
            fold = dt == 0 ? (folded ? 1 : 0) : Ease(fold, folded ? 1 : 0, 5, dt); if (folded && fold > 0.98) pour = Math.Min(1, pour + dt * 0.9); if (!folded) pour = 0;
            double x = X * Cm, w = l / 2 * Cm - x, d = b / 2 * Cm - x, angle = fold * Math.PI / 2, c = Math.Cos(angle), s = Math.Sin(angle); string id = $"{l} {b} {X} {fold:0.000}";
            if (id != key)
            {
                key = id; var at = new List<V3>(); var tri = new List<int>(); var edge = new List<(V3, V3)>();
                // A plate of metal from a corner, with two sides, and its thickness on the inside.
                void Plate(V3 o, V3 u, V3 v, V3 n)
                {
                    void Side(V3 p, V3 e, V3 f) { int k = at.Count; at.AddRange(new[] { p, p + e, p + e + f, p + f }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
                    Side(o, u, v); Side(o + n, u, v); Side(o, u, n); Side(o + v, u, n); Side(o, v, n); Side(o + u, v, n);
                    foreach (var (p, q) in new[] { (o, o + u), (o + u, o + u + v), (o + u + v, o + v), (o + v, o) }) edge.Add((p + n, q + n));
                }
                var up = new V3(0, Thick, 0); Plate(new V3(-w, 0, -d), new V3(2 * w, 0, 0), new V3(0, 0, 2 * d), up);
                foreach (int k in new[] { -1, 1 })
                {
                    Plate(new V3(k * w, 0, -d), new V3(0, 0, 2 * d), new V3(k * c * x, s * x, 0), new V3(-k * s, c, 0) * Thick);
                    Plate(new V3(-w, 0, k * d), new V3(2 * w, 0, 0), new V3(0, s * x, k * c * x), new V3(0, c, -k * s) * Thick);
                }
                metal.Set(at, tri); lines.Tubes(edge.Select(e => (IList<V3>)new[] { e.Item1, e.Item2 }), 0.014, 4);
                corners.Boxes(new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) }.Select(q => { double away = 0.06 + fold * 0.5, u = q.Item1 * (w + away + x / 2), v = q.Item2 * (d + away + x / 2); return (new V3(u - x / 2, 0, v - x / 2), new V3(u + x / 2, Thick * 0.8, v + x / 2)); }));
            }
            corners.Alpha = 0.95; seeds.Visible = pour > 0.01; if (seeds.Visible) seeds.Boxes(new[] { (new V3(-w + Thick, Thick, -d + Thick), new V3(w - Thick, Thick + (x - Thick * 1.4) * pour, d - Thick)) });
            nameX.Text = hide ? "`x`" : $"`x` = {Text.Num(X)} cm"; nameL.Text = hide ? $"{l} − 2`x`" : $"{Text.Num(l - 2 * X)} cm"; nameB.Text = hide ? $"{b} − 2`x`" : $"{Text.Num(b - 2 * X)} cm";
            nameX.At = new V3(-w - c * x * 0.5 - s * 0.05, s * x * 0.6 + 0.1, -d - (1 - s) * x * 0.5); nameL.At = new V3(0, 0.12, -d - c * x - 0.28); nameB.At = new V3(w + c * x + 0.32, 0.12, -d * 0.3);
            double size = Math.Max(l, b * 1.25) * Cm; Scene.Look(0, 0.35, 0, (1.7 + size * 1.85) * Scene.Back(), 22, 38);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your sheets first."; return null; }
            if (!folded) { Message = "Fold the box first. Then you can measure it."; return null; }
            if (Table.Rows.Any(r => r[0].Number == l && r[1].Number == X)) { Message = "This box is in the table already. Try another cut."; return null; }
            var before = Table.Rows.Where(r => r[0].Number == l).ToArray(); double most = before.Length == 0 ? 0 : before.Max(r => r[3].Number);
            Message = before.Length == 0 ? "Recorded. Now try another cut for the same sheet." : Volume(X) > most ? "Recorded. This is the largest box from this sheet so far. Is there a larger one?" : "Recorded. You had a larger box from this sheet.";
            return new Cell[] { l, X, l - 2 * X, Volume(X) };
        }

        Action Look(double a, double c, double x, bool shut, string say, bool blind = false) => () => { free = true; hide = blind; l = a; b = c; cut.Min = 0.5; cut.Max = Math.Max(x, c / 2 - 0.5); cut.Value = x; folded = shut; pour = 0; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture for the best cut", Marks = 2, Level = 3, Ask = "Look at your table. Which cut `x` gives the largest volume for a square sheet with sides `s`? Write your conjecture as an expression with `s`.",
                Reply = Reply.Expression("s/6"), Slips = { new Slip { Code = "half-the-side", Typed = () => "s/2", Help = "Then nothing is left for the floor of the box." }, new Slip { Code = "a-third", Typed = () => "s/3", Help = "Test your rule: what does it give for the sheet of 24 cm? Is that the best cut in your table?" }, new Slip { Code = "a-quarter", Typed = () => "s/4", Help = "Test your rule for the sheet of 24 cm. Try the cuts just smaller than your answer too." } },
                Working = () => new[] { "Best cuts: 12 cm gives 2 cm, 18 cm gives 3 cm, 24 cm gives 4 cm, and 30 cm gives 5 cm.", "The best cut is one sixth of the side: `s/6`." },
                Show = Look(24, 24, 1.5, false, "Record the best cut for three sheets. Divide each side by its best cut. What do you see?", true), Prove = Look(24, 24, 4, true, "For a sheet of 24 cm the best cut is 24 ÷ 6 = 4 cm.")
            });
            int s0 = 36 + 6 * Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "Volume in terms of x", Marks = 2, Level = 2, Ask = $"A square sheet has sides of {s0} cm. Squares with sides of `x` cm are cut from its corners. Write the volume `V` of the box in terms of `x`.",
                Reply = Reply.Expression($"x({s0} - 2x)^2"), Slips = { new Slip { Code = "one-cut-only", Typed = () => $"x({s0} - x)^2", Help = "Each side of the sheet loses a square at BOTH ends." }, new Slip { Code = "height-forgotten", Typed = () => $"({s0} - 2x)^2", Help = "That is the area of the floor. How high is the box?" } },
                Working = () => new[] { $"Length and breadth: `{s0} - 2x`. Height: `x`", $"`V = x({s0} - 2x)^2`" },
                Show = Look(24, 24, 4, false, "How long is the floor, when a square is gone at both ends?", true)
            });
            Questions.Add(new Question
            {
                Concept = "Prove the conjecture", Marks = 4, Level = 3, Ask = "Prove your conjecture for every square sheet with sides `s`. Put the lines in order. Two lines have a mistake: leave them out.",
                Steps = new Steps
                {
                    Lines = new[] { "`V = x(s - 2x)^2`", "`V = 4x^3 - 4sx^2 + s^2 x`", "`V' = 12x^2 - 8sx + s^2`", "At a maximum: `12x^2 - 8sx + s^2 = 0`", "`(6x - s)(2x - s) = 0`", "One of the two answers leaves no floor for the box, so the other one is the best cut" },
                    Extra = new[] { "`V' = 12x^2 - 8sx + 2s`", "`V = 4x^3 + s^2 x`" }
                },
                Why = "`x = s/6`, because `x = s/2` leaves no floor. The letter `s` stands for a fixed number, so the derivative of `s^2 x` is `s^2`, just as the derivative of `9x` is 9.",
                Show = Look(30, 30, 5, true, "The letter s is a fixed number here. Only x changes.", true)
            });
            Questions.Add(new Question
            {
                Concept = "How we know it is a maximum", Marks = 1, Level = 3, Ask = "`V'' = 24x - 8s`. Put your best cut in the place of `x`. How does this show that the volume is a MAXIMUM there?",
                Options = new[] { "`V''` is negative there, so the graph is concave down", "`V''` is 0 there, so the graph is level", "`V''` is positive there, so the volume is large", "`V''` is not needed, because every answer of `V' = 0` is a maximum" },
                Why = "At `x = s/6`: `V'' = 24 * s/6 - 8s = 4s - 8s = -4s`. At `x = s/2` it is `+4s`: there the volume is a minimum, 0.",
                Slips = { new Slip { Option = 1, Code = "second-derivative-zero", Help = "It is `V'` that is 0 at a turning point. Substitute your best cut into `V''`." }, new Slip { Option = 3, Code = "every-zero-a-maximum", Help = "What happens at the other answer of `V' = 0`?" } }
            });
            var (len, wid, best) = Sheets[Random.Next(Sheets.Length)]; int sum = 2 * (len + wid); Question rect; var other = new Fraction(len * wid, 12 * best);
            Questions.Add(rect = new Question
            {
                Concept = "The best cut for a rectangle", Marks = 4, Level = 3, Unit = "cm", Ask = $"A sheet of {len} cm by {wid} cm is not a square, so your rule does not work. The volume is `V = x({len} - 2x)({wid} - 2x) = 4x^3 - {sum}x^2 + {len * wid}x`. Calculate the cut `x` that gives the largest volume.",
                Reply = Reply.Exact(best), Slips = { new Slip { Code = "impossible-cut", Typed = () => other.ToString(), Help = $"That is a solution of `V' = 0`. But the sheet is only {wid} cm wide. Can you cut two such squares from this side?" }, new Slip { Code = "used-the-rule", Typed = () => new Fraction(wid, 6) == best ? new Fraction(len, 6).ToString() : new Fraction(wid, 6).ToString(), Help = "The rule `s/6` is only for squares. Solve `V' = 0`." } },
                Working = () => new[] { $"`V' = 12x^2 - {2 * sum}x + {len * wid} = 0`", $"`x = ({2 * sum} +- sqrt({2 * sum}^2 - 4(12)({len * wid})))/(2(12))`", $"`x = {best}` or `x = {other}`", $"`x = {other}` is not possible, because `{wid} - 2x` must be positive. So `x = {best}` cm." },
                Show = Look(len, wid, Math.Max(0.5, best / 2.0), false, "This is the sheet. How large can the cut be at most?", true), Prove = Look(len, wid, best, true, "This is the box with the largest volume.")
            });
            Questions.Add(new Question
            {
                Concept = "The largest volume", Marks = 2, Level = 2, Unit = "cm³", Ask = "Now calculate the largest volume of this box.",
                Reply = Reply.Exact(best * (len - 2 * best) * (wid - 2 * best)), Follow = () => rect.Closed && rect.Got == 0 && Expr.Real(rect.TypedValue) ? Reply.Exact(Num(rect.TypedValue * (len - 2 * rect.TypedValue) * (wid - 2 * rect.TypedValue), 6), rounded: 2) : null,
                Slips = { new Slip { Code = "one-cut-only", Typed = () => $"{best * (len - best) * (wid - best)}", Help = "Take the cut away at both ends of each side." } },
                Working = () => new[] { $"`V = {best}({len} - {2 * best})({wid} - {2 * best})`", $"`V = {best} * {len - 2 * best} * {wid - 2 * best} = {best * (len - 2 * best) * (wid - 2 * best)}` cm³" }
            });
        }
    }
}
