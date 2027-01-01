using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The equation ax + b = cx + d on a balance: boxes that weigh x, blocks that weigh 1, and balloons that lift 1. The learner does the same to both sides until
    /// one box stands alone. Something done to one side only tips the balance.
    /// </summary>
    public class EquationBalance : MathsActivity
    {
        const double Block = 0.3, Box = 0.56; const string InkL = "7DB4FF", InkR = "4ADE9C";
        static readonly string[] Ops = { "Add", "Subtract", "Multiply by", "Divide by" };
        class State { public Fraction A, B, C, D; public string Left => Side(A, B); public string Right => Side(C, D); public string Text => Left + " = " + Right; static string Side(Fraction k, Fraction n) => k.IsWhole ? Sum((k, "x"), (n, "")) : Tail($"{(k.Top == 1 ? "" : $"{k.Top}")}x/{k.Low}", n); static string Tail(string s, Fraction n) => n.Top == 0 ? s : s + (n.Top < 0 ? " - " : " + ") + Num(Math.Abs(n.Value)); }
        readonly State[] start = new State[3]; readonly int[] solution = new int[3]; State now, before; int round, steps; bool tipped, guest, hide; double tilt; readonly HashSet<int> kept = new HashSet<int>();
        LabChoice op, what; LabSlider size; Prop balance, panL, panR; readonly Prop[] balloons = new Prop[24]; Shape boxL, boxR, unitL, unitR; Sign signL, signR, big; string drawn = "";
        int a1, b1, a2, b2, c2, d2, x2, a3, b3, c3, x3, p4, q4, x4, r5, s5, z6;

        public override string Id => "equation-balance";
        public override string Title => "Keep the scale level";
        public override string Topic => Grade9Maths.Equations;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve equations on a balance: do the same to both sides until one `x` stands alone.";
        public override string[] Method => new[]
        {
            "Each purple box weighs `x`, and each yellow block weighs 1. A balloon pulls up with 1, so it stands for `-1`.",
            "The balance is level, because the two sides of the equation are equal. You don't know how much a box weighs.",
            "Choose a step: add, subtract, multiply or divide. Then do it on both sides. What happens if you do it on one side only?",
            "Go on until one box stands alone. Then you know `x`. Record it, and do three equations."
        };
        public override string Model => "All boxes weigh exactly the same. The balance tips as far for a small difference as for a large one. In the third equation only a part of a box lies on the pan.";
        public override string[] DataSheet => new[] { "Adding and subtracting undo each other. Multiplying and dividing undo each other.", "Do the same to BOTH sides, and to EVERY term.", "If `A * B = 0`, then `A = 0` or `B = 0`.", "Test your answer: put it into both sides of the first equation." };

        protected override void Build()
        {
            Choose(); Scene.Room = "AlgebraHall"; balance = Scene.Add("AlgebraBalance"); panL = Scene.Add("AlgebraPan", -3, 2.2, 0); panR = Scene.Add("AlgebraPan", 3, 2.2, 0); for (int i = 0; i < balloons.Length; i++) balloons[i] = Scene.Add("AlgebraBalloon");
            boxL = Scene.Shape("7C3AED"); boxR = Scene.Shape("7C3AED"); unitL = Scene.Shape("EAB308"); unitR = Scene.Shape("EAB308"); signL = Scene.Label("", -3, 1.7, -1.2, 0.3, "1D4ED8"); signR = Scene.Label("", 3, 1.7, -1.2, 0.3, "047857"); big = Scene.Label("", 0, 3.2, -0.4, 0.3, "B91C1C"); foreach (var s in new[] { signL, signR, big }) s.Pixels = 18;
            op = Choice("op", "Step", Ops, () => Tell()); what = Choice("what", "What", new[] { "a number", "`x`" }, () => Tell()); size = Slider("size", "How many", 1, 12, 1, 1, "", () => Tell()); op.Index = 1;
            bool Free() => !guest && !tipped && !kept.Contains(round); op.Visible = size.Visible = Free; what.Visible = () => Free() && op.Index < 2; size.Format = v => op.Index < 2 && what.Index == 1 ? Sum(((int)v, "x")) : Num(v, 0);
            Button("both", "Do it on both sides", () => Do(true), true).Visible = Free; Button("one", "Do it on the left side only", () => Do(false)).Visible = Free;
            Button("undo", "Undo", () => { now = before; tipped = false; steps--; Tell(); }, true).Visible = () => !guest && tipped; Button("again", "Start this equation again", Lay).Visible = () => Free() && steps > 0;
            Button("next", "Next equation", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the balance", Lay, true).Visible = () => guest;
            Read("Equation", () => guest ? "?" : $"`{start[round].Text}`"); Read("Steps", () => guest ? "–" : $"{steps}");
            Formula = () => $"`col({InkL} ; {now.Left}) {(tipped ? "!=" : "=")} col({InkR} ; {now.Right})`"; Table.Columns = new[] { new Column("Equation"), new Column("Steps", "", 0), new Column("`x`", "", 0) }; Lay(); Ask();
        }

        void Choose()
        {
            int R(int m, int n) => Random.Next(m, n + 1); int a = R(2, 4), x = R(2, 6), b = R(1, 6), c; start[0] = new State { A = a, B = b, C = 0, D = a * x + b }; solution[0] = x;
            do { c = R(1, 2); a = c + R(2, 3); x = R(3, 6); b = R(1, 7); } while ((a - c) * x - b < 1 || x == solution[0]); start[1] = new State { A = a, B = -b, C = c, D = (a - c) * x - b }; solution[1] = x;
            int n; do { n = R(2, 4); x = R(2, 5); b = R(1, 6); } while (n * x == solution[1]); start[2] = new State { A = new Fraction(1, n), B = b, C = 0, D = x + b }; solution[2] = n * x;
            // the questions: a first step; ax - b = cx + d; a(x - b) = x + c; (x + p)/2 - x/3 = q; (x - r)(x + s) = 0; x² - zx = 0
            a1 = R(2, 6); b1 = R(2, 9); do { c2 = R(1, 4); a2 = c2 + R(2, 5); x2 = R(2, 9); b2 = R(2, 12); d2 = (a2 - c2) * x2 - b2; } while (d2 < 1 || d2 == b2); do { a3 = R(2, 5); x3 = R(3, 10); b3 = R(1, 6); c3 = a3 * (x3 - b3) - x3; } while (c3 < 1 || b3 == x3 || (a3 - 1) == 0);
            do { q4 = R(2, 6); p4 = R(1, 8); x4 = 6 * q4 - 3 * p4; } while (x4 < 2 || (x4 + p4) % 2 != 0 || x4 % 3 != 0); do { r5 = R(2, 9); s5 = R(2, 9); } while (r5 == s5); z6 = R(3, 9);
        }

        // ---- one step
        bool Alone(State s) => s.A == 1 && s.B == 0 && s.C == 0 || s.C == 1 && s.D == 0 && s.A == 0; double X => solution[round];
        string Sure => round == 2 ? "All three equations are solved. Go to the questions." : "This equation is solved. Press Next equation.";
        void Lay() { guest = hide = tipped = false; now = start[round]; steps = 0; if (kept.Contains(round)) now = new State { A = 1, B = 0, C = 0, D = solution[round] }; Tell(); }
        void Tell()
        {
            if (guest) return; Message = kept.Contains(round) ? Sure : tipped ? "The balance tipped: the two sides are not equal any more. Undo it." : Alone(now) ? $"One box stands alone, so `x = {solution[round]}`. Test it in `{start[round].Text}`. Then record it." : steps == 0 ? $"Equation {round + 1}: `{now.Text}`. What can you do on both sides to get closer to one `x` alone?" : $"Now you have `{now.Text}`. What is the next step?";
        }
        void Do(bool both)
        {
            if (guest || tipped || kept.Contains(round)) return; int n = (int)size.Value; bool withX = op.Index < 2 && what.Index == 1; Fraction Change(Fraction v, bool isX) => op.Index switch { 0 => isX == withX ? v + n : v, 1 => isX == withX ? v - n : v, 2 => v * n, _ => v / n };
            var next = new State { A = Change(now.A, true), B = Change(now.B, false), C = both ? Change(now.C, true) : now.C, D = both ? Change(now.D, false) : now.D }; var all = new[] { next.A, next.B, next.C, next.D };
            if (op.Index > 1 && n == 1) { Message = $"{(op.Index == 2 ? "Multiplying" : "Dividing")} by 1 changes nothing."; return; }
            if (next.A.Value < 0 || next.C.Value < 0) { Message = "There are not so many boxes on both pans. Take away the smaller number of boxes."; return; }
            if (op.Index == 3 && all.Any(v => !v.IsWhole)) { Message = $"You may divide by {n}, but then you get fractions, because {n} does not go into every term. Do another step first."; return; }
            if (next.A.Value > 9 || next.C.Value > 9 || Math.Abs(next.B.Value) > 48 || Math.Abs(next.D.Value) > 48) { Message = "That is allowed, but it makes the numbers larger, and the pans are too small. Which step makes the equation simpler?"; return; }
            before = now; now = next; steps++; tipped = !both && Math.Abs(next.A.Value * X + next.B.Value - next.C.Value * X - next.D.Value) > 1e-9; Tell();
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the balance first."; return null; } if (kept.Contains(round)) { Message = Sure; return null; } if (tipped || !Alone(now)) { Tell(); if (!tipped) Message = "First get one box alone on a pan, with no blocks beside it."; return null; }
            kept.Add(round); Message = Sure; return new Cell[] { $"`{start[round].Text}`", steps, solution[round] };
        }

        protected override void Tick(double dt)
        {
            double l = now.A.Value * X + now.B.Value, r = now.C.Value * X + now.D.Value, want = guest ? 0 : 13 * Math.Tanh((l - r) * 0.5); tilt += (want - tilt) * (dt == 0 ? 1 : 1 - Math.Exp(-7 * dt)); if (Math.Abs(want - tilt) < 0.01) tilt = want;
            balance["Beam"].Turn = new V3(0, 0, tilt); double c = Math.Cos(tilt * Math.PI / 180) * 3, s = Math.Sin(tilt * Math.PI / 180) * 3; panL.At = new V3(-c, 2.2 - s, 0); panR.At = new V3(c, 2.2 + s, 0); Scene.Look(0, 2.35, 0, 16.6, 0, 9); Scene.LowPitch = 2;
            string key = now.Text; if (key != drawn) { drawn = key; boxL.Boxes(Boxes(now.A.Value)); boxR.Boxes(Boxes(now.C.Value)); unitL.Boxes(Units(now.B.Value)); unitR.Boxes(Units(now.D.Value)); }
            foreach (var (shape, pan) in new[] { (boxL, panL), (unitL, panL), (boxR, panR), (unitR, panR) }) shape.At = pan.At + new V3(0, 0.62, 0);
            int used = 0; foreach (var (n, pan) in new[] { ((int)Math.Max(0, -now.B.Value), panL), ((int)Math.Max(0, -now.D.Value), panR) }) for (int i = 0; i < n && used < balloons.Length; i++) { var b = balloons[used++]; double side = i - (n - 1) / 2.0; b.Visible = true; b.Scale = 0.8; b.At = pan.At + new V3(side * (n > 7 ? 0.2 : 0.28), 0.6, -0.5 - 0.1 * (i % 2)); b.Turn = new V3(0, 0, -side * (n > 4 ? 9 : 14)); } for (; used < balloons.Length; used++) balloons[used].Visible = false;
            signL.Text = $"`{now.Left}`"; signR.Text = $"`{now.Right}`"; signL.At = panL.At + new V3(0, -0.45, -1.2); signR.At = panR.At + new V3(0, -0.45, -1.2); big.Visible = tipped; big.Text = tipped ? "not equal" : ""; big.At = new V3(0, 3.6, -0.4);
        }
        /// <summary>The boxes of x stand at the back of the pan. A part of a box is as high as the part.</summary>
        static IEnumerable<(V3, V3)> Boxes(double n) { for (int i = 0; i < Math.Ceiling(n - 1e-9); i++) { double part = Math.Min(1, n - i), x = (i % 3 - Math.Min(3, Math.Ceiling(n - 1e-9)) / 2) * Box, y = i / 3 * Box; yield return (new V3(x + 0.02, y, 0.05), new V3(x + Box - 0.02, y + Box * part - 0.02, 0.05 + Box)); } }
        static IEnumerable<(V3, V3)> Units(double n) { for (int i = 0; i < n - 1e-9; i++) { double x = (i % 5 - 2.5) * Block, z = -0.06 - (i % 10 / 5 + 1) * Block, y = i / 10 * Block; yield return (new V3(x + 0.02, y, z + 0.02), new V3(x + Block - 0.02, y + Block - 0.02, z + Block - 0.02)); } }

        // ---- the questions
        Action See(State s, string say) => () => { guest = true; tipped = false; now = s; Message = say; };
        void Ask()
        {
            string e2 = $"{a2}x - {b2} = {Sum((c2, "x"), (d2, ""))}", e3 = $"{a3}(x - {b3}) = x + {c3}";
            Questions.Add(new Question
            {
                Concept = "Undo a step", Marks = 1, Level = 1, Ask = $"You want to solve `{a1}x - {b1} = {a1 * 4 - b1}`. Which first step is the best one?", Options = new[] { $"Add {b1} on both sides", $"Subtract {b1} on both sides", $"Subtract {a1} on both sides", $"Divide only `{a1}x` by {a1}" },
                Why = $"Adding {b1} undoes `- {b1}`, and then only `{a1}x` stays on the left.", Slips = { new Slip { Option = 1, Code = "not-the-inverse", Help = $"Then you have −{2 * b1} on the left. What undoes a subtraction?" }, new Slip { Option = 2, Code = "coefficient-subtracted", Help = $"{a1}x means {a1} times x. What undoes a multiplication?" }, new Slip { Option = 3, Code = "one-term-only", Help = "You must divide every term on both sides." } },
                Show = See(new State { A = a1, B = -b1, C = 0, D = a1 * 4 - b1 }, $"The {b1} balloons pull the left side up. What takes their place?")
            });
            Questions.Add(new Question
            {
                Concept = "Solve an equation with x on both sides", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{e2}`", Reply = Reply.Exact($"{x2}"),
                Slips = { new Slip { Code = "x-terms-added", Typed = () => new Fraction(d2 + b2, a2 + c2).ToString(), Help = $"Subtract {c2}x on both sides. Then the x-terms are subtracted, and not added." }, new Slip { Code = "sign-across", Typed = () => new Fraction(d2 - b2, a2 - c2).ToString(), Help = $"Which step undoes − {b2}?" } },
                Working = () => new[] { $"`{a2}x - {c2}x = {d2} + {b2}`", $"`{Sum((a2 - c2, "x"))} = {d2 + b2}`", $"`x = {x2}`" }, Show = a2 <= 9 ? See(new State { A = a2, B = -b2, C = c2, D = d2 }, "Take the same number of boxes from both pans first.") : null
            });
            Questions.Add(new Question
            {
                Concept = "Solve an equation with a bracket", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{e3}`", Reply = Reply.Exact($"{x3}"),
                Slips = { new Slip { Code = "second-term-not-multiplied", Typed = () => new Fraction(c3 + b3, a3 - 1).ToString(), Help = $"The {a3} multiplies both terms in the bracket." }, new Slip { Code = "sign-across", Typed = () => new Fraction(c3 - a3 * b3, a3 - 1).ToString(), Help = "Check the sign of the number that you moved to the other side." } },
                Working = () => new[] { $"`{a3}x - {a3 * b3} = x + {c3}`", $"`{Sum((a3 - 1, "x"))} = {c3 + a3 * b3}`", $"`x = {x3}`" }, Show = See(new State { A = a3, B = -a3 * b3, C = 1, D = c3 }, $"Here the bracket is multiplied out already: {a3} boxes, and {a3} times {b3} balloons.")
            });
            Questions.Add(new Question
            {
                Concept = "Solve an equation with fractions", Marks = 4, Level = 3, Ask = $"Solve for `x`: `(x + {p4})/2 - x/3 = {q4}`", Reply = Reply.Exact($"{x4}"),
                Slips = { new Slip { Code = "one-term-not-multiplied", Typed = () => $"{q4 - 3 * p4}", Help = "Multiply EVERY term by 6, also the number on the right." }, new Slip { Code = "bracket-forgotten", Typed = () => $"{6 * q4 - p4}", Help = $"3(x + {p4}) has two terms: 3x and {3 * p4}." } },
                Working = () => new[] { "Multiply every term by 6, the LCM of 2 and 3.", $"`3(x + {p4}) - 2x = {6 * q4}`", $"`3x + {3 * p4} - 2x = {6 * q4}`", $"`x = {x4}`" }
            });
            Questions.Add(new Question
            {
                Concept = "A product that is zero", Marks = 2, Level = 2, Ask = $"Solve for `x`: `(x - {r5})(x + {s5}) = 0`", Reply = Reply.Values(Roots(r5, -s5)),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(-r5, s5), Help = "Which x makes each bracket exactly 0?" } }, Working = () => new[] { $"`x - {r5} = 0` or `x + {s5} = 0`", $"`{Roots(r5, -s5)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Factorise to solve, and keep both answers", Marks = 3, Level = 3, Ask = $"Solve for `x`: `x^2 = {z6}x`", Reply = Reply.Values($"x = 0 or x = {z6}"),
                Slips = { new Slip { Code = "divided-by-x", Typed = () => $"x = {z6}", Help = "You divided by x, and then the answer 0 is lost. Make one side 0 and factorise." }, new Slip { Code = "sign-of-roots", Typed = () => $"x = 0 or x = -{z6}", Help = "Test your second answer in the equation." } },
                Working = () => new[] { $"`x^2 - {z6}x = 0`", $"`x(x - {z6}) = 0`", $"`x = 0` or `x = {z6}`" }
            });
        }
    }
}
