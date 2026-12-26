using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Two hands of a dial, each 1 long, with a rope between their tips. The rope gives cos(α − β), and the other three compound
    /// angles are the same formula with other hands: −β in the place of β, or 90° − α in the place of α. The circle is drawn 3 units large.
    /// </summary>
    public class CompoundLadder : MathsActivity
    {
        const double Big = 3, Mid = -1.95; const string A1 = "DC2626", B1 = "1D4ED8", Rope = "B45309", Violet = "7C3AED";
        class Rung { public string Name, Rule, Hint; public int A, B; public Func<double, double, double> Value; }
        static readonly Rung[] Rungs =
        {
            new Rung { Name = "cos(alpha - beta)", Rule = "cos alpha cos beta + sin alpha sin beta", A = 0, B = 0, Value = (a, b) => Cos(a - b) },
            new Rung { Name = "cos(alpha + beta)", Rule = "cos alpha cos beta - sin alpha sin beta", A = 0, B = 1, Value = (a, b) => Cos(a + b), Hint = "The angle between the hands must be `alpha + beta`. On which side of the `x`-axis must the blue hand be?" },
            new Rung { Name = "sin(alpha + beta)", Rule = "sin alpha cos beta + cos alpha sin beta", A = 1, B = 0, Value = (a, b) => Sin(a + b), Hint = "Write the sine as a cosine: `sin(alpha + beta) = cos(90° - alpha - beta)`. Which two hands have this angle between them?" },
            new Rung { Name = "sin(alpha - beta)", Rule = "sin alpha cos beta - cos alpha sin beta", A = 1, B = 1, Value = (a, b) => Sin(a - b), Hint = "Write the sine as a cosine: `sin(alpha - beta) = cos(90° - alpha + beta)`. Which two hands have this angle between them?" }
        };

        Plane plane; LabSlider alpha, beta; LabChoice first, second; Handle gripA, gripB; Outline rope, arcA, arcB, between; Spot p, q; Name nameA, nameB, nameC; Prop handA, handB, ladder; readonly Sign[] boards = new Sign[4];
        double back; bool home, turned, asking;                   // back goes from 0 to 1 while both hands turn back by the angle of the second one

        public override string Id => "compound-angle-ladder";
        public override string Title => "The ladder of compound angles";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find `cos(alpha - beta)` with a rope between two hands. Then climb the ladder: get three more formulae from this one.";
        public override string[] Method => new[]
        {
            "Both hands are 1 long. The red hand is at `alpha` and the blue hand is at `beta`. A rope joins their tips P and Q.",
            "Turn both hands back by `beta`. Does the rope become longer or shorter? Then record the first rung.",
            "For the other rungs, choose which hands to use. The angle between them must fit the name on the rung.",
            "Look at your table: `cos alpha - cos beta` is not the same as `cos(alpha - beta)`."
        };
        public override string Model => "`alpha` and `beta` stay between 10° and 170° here, so that you can see the hands. The formulae are true for angles of every size.";
        public override string[] DataSheet => new[] { "`PQ^2 = (x_P - x_Q)^2 + (y_P - y_Q)^2`", "Cosine rule: `a^2 = b^2 + c^2 - 2bc cos A`", "`sin A = cos(90° - A)`, `cos(-A) = cos A` and `sin(-A) = -sin A`" };

        int At => Math.Min(3, Table.Rows.Count); Rung R1 => Rungs[At]; bool Done => Table.Rows.Count > 3;
        double A => first.Index == 1 ? 90 - alpha.Value : alpha.Value; double B => second.Index == 1 ? -beta.Value : beta.Value;
        bool Fits => first.Index == R1.A && second.Index == R1.B;

        protected override void Build()
        {
            Scene.Room = "TrigonometryHall"; Scene.Add("TrigonometryDial", Mid, 4.25, 0.1); ladder = Scene.Add("TrigonometryLadder", 4.15, 0, 0.6);
            for (int i = 0; i < 4; i++) { var a = ladder.Anchor($"Board{i + 1}"); boards[i] = Scene.Label($"`{Rungs[i].Name}`", a.X, a.Y, a.Z, 0.3); boards[i].Card = false; boards[i].Pixels = 15; }
            handB = Scene.Add("TrigonometryHand", Mid, 4.25, 0); handA = Scene.Add("TrigonometryHand", Mid, 4.25, -0.05); handA.Scale = handB.Scale = Big; handA["Arm"].Colour = A1; handB["Arm"].Colour = B1;
            plane = new Plane(Scene, -1.22, 1.22, -1.22, 1.22, Big, Big, new V3(Mid, 4.25, -0.12)) { Board = null, Grid = false, StepX = 1, StepY = 1 };
            var circle = plane.Circle(Grey, 0, 0, 1); circle.Pixels = 1.5;
            rope = plane.Line(Rope); rope.Pixels = 5; arcA = plane.Line(A1); arcB = plane.Line(B1); between = plane.Line(Violet); arcA.Pixels = arcB.Pixels = 2.5; between.Pixels = 3;
            p = plane.Spot(A1, 1, 0, "P", 45); q = plane.Spot(B1, 1, 0, "Q", 0); nameA = plane.Name("`alpha`", 0, 0, 45, A1); nameB = plane.Name("`beta`", 0, 0, 0, B1); nameC = plane.Name("", 0, 0, 45, Violet);

            first = Choice("first", "The red hand is at", new[] { "`alpha`", "`90° - alpha`" }, () => home = false); second = Choice("second", "The blue hand is at", new[] { "`beta`", "`-beta`" }, () => home = false); first.Visible = second.Visible = () => At > 0 && !asking;
            alpha = Slider("alpha", "`alpha`", 10, 170, 5, 80, "°"); beta = Slider("beta", "`beta`", 10, 80, 5, 30, "°"); alpha.Visible = beta.Visible = () => !asking;
            var turn = Button("turn", "Turn both hands back", () => { home = !home; turned = true; Message = home ? "Now Q is at `(1 ; 0)`, and P is at the angle between the hands. The rope did not change." : "The hands are where they were. The rope still has the same length."; }); turn.Text = () => home ? "Turn both hands forward again" : "Turn both hands back until Q is on the x-axis"; turn.Visible = () => At == 0 && !asking;
            Button("on", "Back to the ladder", () => { asking = home = false; first.Index = second.Index = 0; alpha.Value = 80; beta.Value = 30; Say(); }, true).Visible = () => asking;
            double Bent(double x, double y) => Turn(x, y) + B * back;             // where the finger is, before the hands turned back
            gripA = plane.Grip("tipA", "tip of the red hand", 1, 0, (x, y) => { if (x * x + y * y < 0.05) return; double t = Bent(x, y); t = first.Index == 1 ? 90 - t : t; alpha.Set(Math.Round(((t + 90) % 360 + 360) % 360 - 90)); }, 0, A1);
            gripB = plane.Grip("tipB", "tip of the blue hand", 1, 0, (x, y) => { if (x * x + y * y < 0.05 || back > 0) return; double t = Turn(x, y); if (second.Index == 1) t = -t; beta.Set(Math.Round(((t + 90) % 360 + 360) % 360 - 90)); }, 0, B1);
            gripA.Enabled = gripB.Enabled = () => !asking;

            Formula = () => asking ? (Questions[0].Closed ? "`cos(alpha - beta) = cos alpha cos beta + sin alpha sin beta`" : "`cos(alpha - beta) = ?`") : Done ? $"`{Rungs[3].Name} = {Rungs[3].Rule}`" : At == 0 ? (turned ? $"`{R1.Name} = {R1.Rule}`" : $"`{R1.Name} = ?`") : $"`{R1.Name} = {(Fits ? R1.Rule : "?")}`";
            Read("Rope squared `PQ^2`", () => asking ? "?" : Num(2 - 2 * Cos(A - B), 3)); Read("Between the hands", () => asking ? "?" : $"{Num(Math.Abs(A - B))}°");
            Table.Columns = new[] { new Column("Rung"), new Column("Value"), new Column("With the rule"), new Column("`cos alpha - cos beta`") }; Table.Needed = 4; Table.MaxRows = 4;
            Say(); Ask();
        }

        void Say() => Message = Done ? "You are at the top of the ladder. Answer the questions." : At == 0 ? "Rung 1. Move the two hands and watch the rope. Then turn both hands back by `beta`." : $"Rung {At + 1}: `{R1.Name}`. Use rung 1 again, but with other hands. Which two hands do you need?";

        protected override void Tick(double dt)
        {
            See(Scene, -5.5, 6.0, 0.65, 8.0, 62, 58, 10); back = home ? Math.Min(1, back + dt * 0.8) : Math.Max(0, back - dt * 0.8); double off = B * back, a = A - off, b = B - off;
            handA.Turn = new V3(0, 0, a); handB.Turn = new V3(0, 0, b); (double x, double y) P = (Cos(a), Sin(a)), Q = (Cos(b), Sin(b));
            p.To(P.x, P.y); q.To(Q.x, Q.y); p.Name.Side = a; q.Name.Side = b; rope.To(P, Q); plane.Put(gripA, P.x, P.y); plane.Put(gripB, Q.x, Q.y); gripB.Visible = back == 0;
            bool still = back == 0; arcA.Visible = nameA.Visible = still; arcB.Visible = nameB.Visible = still; Arc(arcA, nameA, 0.3, 0, a); Arc(arcB, nameB, 0.48, 0, b); nameA.Text = $"`{(first.Index == 1 ? "90° - alpha" : "alpha")}`"; nameB.Text = $"`{(second.Index == 1 ? "-beta" : "beta")}`";
            Arc(between, nameC, 0.68, b, a); nameC.Text = $"`{Between}`"; between.Visible = nameC.Visible = Math.Abs(a - b) > 4;
            for (int i = 0; i < 4; i++) { bool lit = i < Table.Rows.Count; ladder[$"Board{i + 1}"].Colour = lit ? "86EFAC" : i == At && !asking ? "FDE68A" : "E2E8F0"; }
        }
        string Between => first.Index == 1 ? (second.Index == 1 ? "90° - alpha + beta" : "90° - alpha - beta") : second.Index == 1 ? "alpha + beta" : "alpha - beta";
        static void Arc(Outline o, Name n, double r, double from, double to)
        { o.Points = Math.Abs(to - from) < 2 ? new (double, double)[0] : Plane.Round(0, 0, r, from, to); double m = (from + to) / 2; n.To(r * Cos(m), r * Sin(m)); n.Side = m; }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the ladder first."; return null; }
            if (At == 0 && !turned) { Message = "First turn both hands back, and watch the rope."; return null; }
            if (!Fits) { Message = $"The angle between these hands is `{Between}`. {R1.Hint}"; return null; }
            double a = alpha.Value, b = beta.Value; var r = R1; int n = At; home = false; if (Math.Abs(a - b) < 1e-9 && n == 0) { Message = "Move the hands apart first."; return null; }
            var row = new Cell[] { $"`{r.Name}`", r.Value(a, b), Cos(A) * Cos(B) + Sin(A) * Sin(B), Cos(a) - Cos(b) }; Message = n == 3 ? "You are at the top of the ladder. Answer the questions." : $"Rung {n + 1} is done: `{r.Name} = {r.Rule}`. Next is `{Rungs[n + 1].Name}`. Which two hands do you need?"; return row;
        }

        // ---- the questions
        Action Look(string say, double a, double b, bool toHome = false, int second = 0) => () => { asking = true; home = toHome; first.Index = 0; this.second.Index = second; alpha.Value = a; beta.Value = b; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Proof of cos(α − β)", Marks = 4, Level = 2, Ask = "P and Q are the tips of the two hands: `P(cos alpha ; sin alpha)` and `Q(cos beta ; sin beta)`. Complete the proof of the formula for `cos(alpha - beta)`.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`PQ^2 = (cos alpha - cos beta)^2 +` [0] | distance formula", "`PQ^2 = 2 - 2(cos alpha cos beta + sin alpha sin beta)` | [1]", "`PQ^2 = 1^2 + 1^2 - 2(1)(1) *` [2] | cosine rule in `tri OPQ`", "`cos(alpha - beta) =` [3] | both are equal to `PQ^2`" },
                    All = new[]
                    {
                        new Gap("`(sin alpha - sin beta)^2`", "`(sin alpha + sin beta)^2`", "`sin^2 alpha - sin^2 beta`") { Help = "The distance formula uses the difference of the `y`-coordinates, squared." },
                        new Gap("`sin^2 A + cos^2 A = 1`", "`tan A = sin A/cos A`", "`sin A = cos(90° - A)`") { Help = "When you multiply out, you get `cos^2 alpha + sin^2 alpha`. What is it equal to?" },
                        new Gap("`cos(alpha - beta)`", "`cos(alpha + beta)`", "`sin(alpha - beta)`") { Help = "The cosine rule uses the angle between the two hands, at O." },
                        new Gap("`cos alpha cos beta + sin alpha sin beta`", "`cos alpha cos beta - sin alpha sin beta`", "`cos alpha - cos beta`") { Help = "Compare the second line with the third line." }
                    }
                },
                Why = "The rope PQ is measured in two ways. The two answers must be the same.", Show = Look("O, P and Q make a triangle with two sides of length 1. How large is the angle at O?", 110, 35), Prove = Look("After the turn, P is at the angle α − β, and the rope is just as long.", 110, 35, true)
            });
            int pick = Random.Next(3); Rung to = Rungs[pick + 1];
            Questions.Add(new Question
            {
                Concept = "Derive another formula", Marks = 3, Level = 3, Ask = $"Use the formula for `cos(alpha - beta)` to derive a formula for `{to.Name}`. Put the lines in order, and leave out the wrong line.",
                Steps = new Steps
                {
                    Lines = pick == 0 ? new[] { "`cos(alpha + beta) = cos(alpha - (-beta))`", "`= cos alpha cos(-beta) + sin alpha sin(-beta)`", "`= cos alpha cos beta - sin alpha sin beta`" }
                        : pick == 1 ? new[] { "`sin(alpha + beta) = cos(90° - (alpha + beta))`", "`= cos((90° - alpha) - beta)`", "`= cos(90° - alpha) cos beta + sin(90° - alpha) sin beta`", "`= sin alpha cos beta + cos alpha sin beta`" }
                        : new[] { "`sin(alpha - beta) = cos(90° - (alpha - beta))`", "`= cos((90° - alpha) - (-beta))`", "`= cos(90° - alpha) cos(-beta) + sin(90° - alpha) sin(-beta)`", "`= sin alpha cos beta - cos alpha sin beta`" },
                    Extra = new[] { pick == 0 ? "`= cos alpha - cos(-beta)`" : pick == 1 ? "`= cos(90° - alpha) - cos beta`" : "`= cos(90° - alpha) - cos(-beta)`" }
                },
                Why = pick == 0 ? "`cos(-beta) = cos beta`, but `sin(-beta) = -sin beta`. That gives the minus sign." : "`cos(90° - alpha) = sin alpha` and `sin(90° - alpha) = cos alpha`.",
                Show = Look("The formula for cos(α − β) works for every two hands. Which angles can you put in it?", 75, 30)
            });
            var (f, angle, one, two, plus) = new[] { ("cos", 15, 45, 30, false), ("sin", 75, 45, 30, true), ("cos", 75, 45, 30, true), ("sin", 15, 45, 30, false), ("cos", 105, 60, 45, true), ("sin", 105, 60, 45, true) }[Random.Next(6)];
            string r6 = Value(f, angle) < 0 ? "(sqrt(2) - sqrt(6))/4" : Value(f, angle) > 0.5 ? "(sqrt(6) + sqrt(2))/4" : "(sqrt(6) - sqrt(2))/4";
            string line1 = f == "cos" ? $"`= cos {one}° cos {two}° {(plus ? "-" : "+")} sin {one}° sin {two}°`" : $"`= sin {one}° cos {two}° {(plus ? "+" : "-")} cos {one}° sin {two}°`", line2 = f == "cos" ? $"`= {Exact("cos", one)} * {Exact("cos", two)} {(plus ? "-" : "+")} {Exact("sin", one)} * {Exact("sin", two)}`" : $"`= {Exact("sin", one)} * {Exact("cos", two)} {(plus ? "+" : "-")} {Exact("cos", one)} * {Exact("sin", two)}`";
            Questions.Add(new Question
            {
                Concept = "Exact value of a new angle", Marks = 3, Level = 2, Ask = $"Determine the exact value of `{f} {angle}°` without a calculator. Leave your answer in surd form.", Reply = Reply.Exact(r6).With("√", "/", "(", ")", "+", "−"),
                Slips =
                {
                    new Slip { Code = "split-the-ratio", Typed = () => { string x = Exact(f, one), y = Exact(f, two); return $"{x} {(plus ? "+" : "-")} {y}"; }, Help = $"`{f}({one}° {(plus ? "+" : "-")} {two}°)` is not `{f} {one}° {(plus ? "+" : "-")} {f} {two}°`. Use the compound angle formula." },
                    new Slip { Code = "sign-in-the-middle", Typed = () => Value(f, angle) < 0 || Value(f, angle) > 0.5 ? "(sqrt(6) - sqrt(2))/4" : "(sqrt(6) + sqrt(2))/4", Help = "The two products are right, but check the sign between them." }
                },
                Working = () => new[] { $"`{f} {angle}° = {f}({one}° {(plus ? "+" : "-")} {two}°)`", line1, line2, $"`= {r6}`" },
                Show = Look($"These hands are at {one}° and {two}°. You know the ratios of both angles.", one, two), Prove = Look(plus ? $"The two angles together make {angle}°." : $"The angle between the hands is {angle}°.", one, two, !plus, plus ? 1 : 0)
            });
            int s = new[] { 30, 45, 60 }[Random.Next(3)], small = 8 + Random.Next(20), kind = Random.Next(4), large = kind == 1 || kind == 2 ? s - small : s + small; if (large < 4) { small = 11; large = s - small; }
            string asked = kind == 0 ? $"cos {large}° cos {small}° + sin {large}° sin {small}°" : kind == 1 ? $"cos {large}° cos {small}° - sin {large}° sin {small}°" : kind == 2 ? $"sin {large}° cos {small}° + cos {large}° sin {small}°" : $"sin {large}° cos {small}° - cos {large}° sin {small}°", g = kind < 2 ? "cos" : "sin", other = kind < 2 ? "sin" : "cos", sum = kind == 1 || kind == 2 ? "+" : "-", v4 = Exact(g, s);
            Questions.Add(new Question
            {
                Concept = "Read the formula backwards", Marks = 2, Level = 2, Ask = $"Determine the value of `{asked}` without a calculator.", Reply = Reply.Exact(v4).With("√", "/", "(", ")", "−"),
                Slips = { new Slip { Code = "other-compound-angle", Typed = () => s == 45 ? "0" : Exact(other, s), Help = "Compare the order of `sin` and `cos` with the four formulae on the ladder." } }, Working = () => new[] { $"`= {g}({large}° {sum} {small}°)`", $"`= {g} {s}° = {v4}`" },
                Show = Look("Which rung of the ladder has these products, in this order and with this sign?", Math.Max(10, large), Math.Max(10, small))
            });
            var t = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) }; var (y1, x1, h1) = t[Random.Next(6)]; (int, int, int) u; do u = t[Random.Next(6)]; while (u.Item3 == h1); var (y2, x2, h2) = u; bool four = Random.Next(2) == 0;
            // α is in the second quadrant, and β in the third or the fourth.
            Fraction sinA = new Fraction(y1, h1), cosA = new Fraction(-x1, h1), sinB = new Fraction(-y2, h2), cosB = new Fraction(four ? x2 : -x2, h2); int ask = Random.Next(3); var rung = new[] { Rungs[0], Rungs[1], Rungs[2] }[ask];
            Fraction cc = cosA * cosB, ss = sinA * sinB, sc = sinA * cosB, cs = cosA * sinB, answer = ask == 0 ? cc + ss : ask == 1 ? cc - ss : sc + cs, wrong = ask == 0 ? cc - ss : ask == 1 ? cc + ss : sc - cs, unsigned = ask == 0 ? -cc + ss : ask == 1 ? -cc - ss : -sc + cs;
            string rule = rung.Rule.Replace("cos alpha", Sub(cosA)).Replace("sin alpha", Sub(sinA)).Replace("cos beta", Sub(cosB)).Replace("sin beta", Sub(sinB)).Replace(")(", ") * (").Replace(") (", ") * (");
            var q5 = new Question
            {
                Concept = "Two angles from two ratios", Marks = 4, Level = 3, Ask = $"`sin alpha = {sinA}` with `90° < alpha < 180°`, and `sin beta = {sinB}` with `{(four ? "270° < beta < 360°" : "180° < beta < 270°")}`. Determine `{rung.Name}` without a calculator.", Reply = Reply.Exact(answer).With("/", "−", "√"),
                Working = () => new[] { $"`cos alpha = {cosA}`, because `alpha` is in the second quadrant", $"`cos beta = {cosB}`, because `beta` is in the {(four ? "fourth" : "third")} quadrant", $"`{rung.Name} = {rung.Rule}`", $"`= {rule} = {answer}`" },
                Show = Look("Draw a triangle in the right quadrant for each angle. Which signs do the two cosines have?", 120, 30)
            };
            if (wrong != answer) q5.Slips.Add(new Slip { Code = "sign-in-the-middle", Typed = () => wrong.ToString(), Help = "Your four ratios are right. Check the sign in the compound angle formula." });
            if (unsigned != answer && unsigned != wrong) q5.Slips.Add(new Slip { Code = "sign-of-a-cosine", Typed = () => unsigned.ToString(), Help = "Check the sign of `cos alpha`. In which quadrant is `alpha`?" });
            Questions.Add(q5);
        }
    }
}
