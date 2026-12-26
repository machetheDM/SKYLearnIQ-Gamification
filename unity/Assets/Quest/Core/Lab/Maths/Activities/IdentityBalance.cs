using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A balance with the two sides of an identity in its pans. The learner proves the identity by putting down one line after
    /// another: a right line keeps the balance level for every x, and a wrong one tips it. At some x the identity is undefined.
    /// </summary>
    public class IdentityBalance : MathsActivity
    {
        const string LeftInk = "C2410C", RightInk = "1D4ED8", Gold = "D4A73C"; const double Pivot = 3.35;
        /// <summary>One line of a proof: the right card, two cards with a known mistake, and what to look at.</summary>
        class Line { public string Right, Wrong1, Wrong2, Help; public Line(string right, string wrong1, string wrong2, string help) { Right = right; Wrong1 = wrong1; Wrong2 = wrong2; Help = help; } }
        class Identity { public string Left, Right, Under; public Line[] Lines; public int[] Gaps; }
        static readonly Identity[] Pool =
        {
            new Identity { Left = "(sin 2x)/(1 + cos 2x)", Right = "tan x", Under = "1 + cos 2x", Gaps = new[] { 90, 270 }, Lines = new[] {
                new Line("(2sin x cos x)/(1 + (2cos^2 x - 1))", "(2sin x cos x)/(1 + (1 - 2cos^2 x))", "(2sin x)/(1 + (2cos^2 x - 1))", "Write `sin 2x` as `2sin x cos x`, and choose the form of `cos 2x` that has only `cos x` in it."),
                new Line("(2sin x cos x)/(2cos^2 x)", "(2sin x cos x)/(2 + 2cos^2 x)", "(sin x cos x)/(2cos^2 x)", "Below the line, what is `1 - 1`?"),
                new Line("(sin x)/(cos x)", "sin x cos x", "(cos x)/(sin x)", "Divide above and below by `2cos x`. What is left?") } },
            new Identity { Left = "(1 - cos 2x)/(sin 2x)", Right = "tan x", Under = "sin 2x", Gaps = new[] { 0, 90, 180, 270, 360 }, Lines = new[] {
                new Line("(1 - (1 - 2sin^2 x))/(2sin x cos x)", "(1 - (2sin^2 x - 1))/(2sin x cos x)", "(1 - 1 - 2sin^2 x)/(2sin x cos x)", "Use `cos 2x = 1 - 2sin^2 x`, in brackets, because there is a minus sign in front of it."),
                new Line("(2sin^2 x)/(2sin x cos x)", "(2 - 2sin^2 x)/(2sin x cos x)", "(-2sin^2 x)/(2sin x cos x)", "The minus sign in front of the bracket changes both signs in it."),
                new Line("(sin x)/(cos x)", "(sin^2 x)/(cos x)", "(cos x)/(sin x)", "Divide above and below by `2sin x`. What is left?") } },
            new Identity { Left = "(cos 2x)/(cos x - sin x)", Right = "cos x + sin x", Under = "cos x - sin x", Gaps = new[] { 45, 225 }, Lines = new[] {
                new Line("(cos^2 x - sin^2 x)/(cos x - sin x)", "(cos^2 x + sin^2 x)/(cos x - sin x)", "(2cos x)/(cos x - sin x)", "`cos 2x` has three forms. Which one can you factorise?"),
                new Line("((cos x - sin x)(cos x + sin x))/(cos x - sin x)", "((cos x - sin x)(cos x - sin x))/(cos x - sin x)", "(cos x(cos x - sin x))/(cos x - sin x)", "This is a difference of two squares: `a^2 - b^2 = (a - b)(a + b)`."),
                new Line("cos x + sin x", "cos x - sin x", "1 + sin x", "Divide above and below by `cos x - sin x`. Which factor is left?") } },
            new Identity { Left = "(1 + sin 2x)/(cos 2x)", Right = "(cos x + sin x)/(cos x - sin x)", Under = "cos 2x", Gaps = new[] { 45, 135, 225, 315 }, Lines = new[] {
                new Line("(sin^2 x + cos^2 x + 2sin x cos x)/(cos^2 x - sin^2 x)", "(sin^2 x + cos^2 x + 2sin x)/(cos^2 x - sin^2 x)", "(1 + 2sin x cos x)/(cos^2 x + sin^2 x)", "Write the 1 as `sin^2 x + cos^2 x`, and use both double angles."),
                new Line("((cos x + sin x)^2)/((cos x - sin x)(cos x + sin x))", "((cos x - sin x)^2)/((cos x - sin x)(cos x + sin x))", "((cos x + sin x)^2)/((cos x - sin x)^2)", "Above is a perfect square, and below is a difference of two squares."),
                new Line("(cos x + sin x)/(cos x - sin x)", "(cos x - sin x)/(cos x + sin x)", "cos x + sin x", "Divide above and below by `cos x + sin x`. What is left?") } },
            new Identity { Left = "(cos x)/(1 - sin x) - tan x", Right = "1/(cos x)", Under = "cos x(1 - sin x)", Gaps = new[] { 90, 270 }, Lines = new[] {
                new Line("(cos x)/(1 - sin x) - (sin x)/(cos x)", "(cos x)/(1 - sin x) - (cos x)/(sin x)", "(cos x)/(1 - sin x) + (sin x)/(cos x)", "Write `tan x` with `sin x` and `cos x`."),
                new Line("(cos^2 x - sin x(1 - sin x))/(cos x(1 - sin x))", "(cos x - sin x)/(cos x(1 - sin x))", "(cos^2 x - sin x)/(cos x(1 - sin x))", "Use the denominator `cos x(1 - sin x)`. Multiply each numerator by the part that its own denominator lacks."),
                new Line("(1 - sin x)/(cos x(1 - sin x))", "(1 + sin x)/(cos x(1 - sin x))", "(-sin x)/(cos x(1 - sin x))", "Above is `cos^2 x - sin x + sin^2 x`. What is `cos^2 x + sin^2 x`?"),
                new Line("1/(cos x)", "cos x", "1/(1 - sin x)", "Divide above and below by `1 - sin x`. What is left?") } },
            new Identity { Left = "(sin x + sin 2x)/(1 + cos x + cos 2x)", Right = "tan x", Under = "1 + cos x + cos 2x", Gaps = new[] { 90, 120, 240, 270 }, Lines = new[] {
                new Line("(sin x + 2sin x cos x)/(1 + cos x + 2cos^2 x - 1)", "(sin x + 2sin x cos x)/(1 + cos x + 1 - 2cos^2 x)", "(sin x + 2sin x)/(1 + cos x + 2cos^2 x - 1)", "Choose the form of `cos 2x` that has only `cos x` in it. It must cancel the 1."),
                new Line("(sin x(1 + 2cos x))/(cos x(1 + 2cos x))", "(sin x(1 + 2cos x))/(cos x(2 + cos x))", "(sin x(2 + cos x))/(cos x(1 + 2cos x))", "Take out a common factor above, and another one below. Then multiply out to test it."),
                new Line("(sin x)/(cos x)", "(cos x)/(sin x)", "sin x cos x", "Divide above and below by `1 + 2cos x`. What is left?") } },
            new Identity { Left = "(1 - cos 2x - sin x)/(sin 2x - cos x)", Right = "tan x", Under = "sin 2x - cos x", Gaps = new[] { 30, 90, 150, 270 }, Lines = new[] {
                new Line("(2sin^2 x - sin x)/(2sin x cos x - cos x)", "(-2sin^2 x - sin x)/(2sin x cos x - cos x)", "(2 - 2sin^2 x - sin x)/(2sin x cos x - cos x)", "`1 - cos 2x = 1 - (1 - 2sin^2 x)`. Take care with the signs."),
                new Line("(sin x(2sin x - 1))/(cos x(2sin x - 1))", "(sin x(2sin x - 1))/(cos x(1 - 2sin x))", "(sin x(sin x - 1))/(cos x(2sin x - 1))", "Take out a common factor above, and another one below. Then multiply out to test it."),
                new Line("(sin x)/(cos x)", "(cos x)/(sin x)", "sin x cos x", "Divide above and below by `2sin x - 1`. What is left?") } }
        };

        Identity[] rounds; readonly LabChoice[][] cards = new LabChoice[3][]; int round, step, misses; bool asking, blind;
        string left = "", right = ""; int[] gaps = new int[0]; bool wrong; Expr readLeft, readRight; string readKey = ""; double tilt; bool[] taken = new bool[3];
        Plane plane, front; Curve graphLeft, graphRight; Spot dotLeft, dotRight, hole; LabSlider x; Prop balance; Shape weightLeft, weightRight; Sign signLeft, signRight, valueLeft, valueRight;

        public override string Id => "identity-balance";
        public override string Title => "Keep the balance level";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Prove three identities with double angles, one line at a time. A right line keeps the balance level for every `x`.";
        public override string[] Method => new[]
        {
            "The left pan holds the left side of the identity, and the right pan holds the right side. Move `x`: the balance stays level.",
            "Choose the next line for the left pan. A line with a mistake tips the balance, and the two graphs come apart.",
            "Go on until the left side looks the same as the right side. Then the identity is proved.",
            "Last, find an `x` for which the identity is undefined: you may never divide by 0. Record it."
        };
        public override string Model => "Real weights can't be negative. Here the pan with the greater value goes down, also when both values are negative. A level balance at a few values of `x` is a good test, but only the steps are a proof.";
        public override string[] DataSheet => new[] { "`sin 2x = 2sin x cos x`", "`cos 2x = cos^2 x - sin^2 x = 2cos^2 x - 1 = 1 - 2sin^2 x`", "`tan x = sin x/cos x` and `sin^2 x + cos^2 x = 1`" };

        protected override void Build()
        {
            Scene.Room = "TrigonometryHall"; balance = Scene.Add("TrigonometryBalance", 0, Pivot, 0.4); balance.Scale = 1;
            plane = new Plane(Scene, 0, 360, -3, 3, 9.4 / 360, 0.6, new V3(-4.7, 6.1, 0)) { StepX = 30, StepY = 1, TextX = v => $"{Num(v)}°" };
            front = new Plane(Scene, 0, 360, -3, 3, 9.4 / 360, 0.6, new V3(-4.7, 6.1, -0.15)); front.Show(false);       // the graph of the left pan runs in front of the other one
            graphRight = plane.Curve("60A5FA", v => At(readRight, v)); graphRight.Pixels = 8; graphLeft = front.Curve(LeftInk, v => At(readLeft, v)); graphLeft.Pixels = 3;
            hole = front.Spot(LeftInk, 0, 0); hole.Open = true; hole.Pixels = 6; dotRight = plane.Spot("60A5FA", 0, 0); dotRight.Pixels = 7; dotLeft = front.Spot(LeftInk, 0, 0); dotLeft.Pixels = 4.5;
            Shape Weight(string c) => Scene.Shape(c).Spin(new[] { (0.0, 0.0), (0.42, 0.0), (0.46, 0.05), (0.42, 0.5), (0.16, 0.56), (0.13, 0.66), (0.0, 0.7) }, 20); weightLeft = Weight(LeftInk); weightRight = Weight(RightInk);
            Sign Tag(string c, double px) { var s = Scene.Label("", 0, 0, 0, 0.2, c); s.Pixels = px; return s; }
            signLeft = Tag(LeftInk, 14.5); signRight = Tag(RightInk, 14.5); valueLeft = Tag(LeftInk, 14); valueRight = Tag(RightInk, 14);

            var some = Pool.OrderBy(_ => Random.Next()).ToArray(); int Of(params int[] of) => of[Random.Next(of.Length)]; rounds = new[] { Pool[Of(0, 1)], Pool[Of(2, 3)], Pool[Of(4, 5, 6)] };
            x = Slider("x", "`x`", 0, 360, 5, 20, "°");
            for (int r = 0; r < 3; r++)
            {
                int me = r; cards[r] = new LabChoice[rounds[r].Lines.Length];
                for (int s = 0; s < rounds[r].Lines.Length; s++)
                {
                    int here = s; var line = rounds[r].Lines[s]; var three = new[] { line.Right, line.Wrong1, line.Wrong2 }.OrderBy(_ => Random.Next()).Select(t => $"`{t}`").ToArray(); LabChoice c = null;
                    c = Choice($"card{r + 1}{s + 1}", $"Line {s + 1}: what comes next in the left pan?", three, () => Play(me, here, c.Options[c.Index].Trim('`'))); c.Index = -1; c.Visible = () => !asking && round == me && step == here; cards[r][s] = c;
                }
            }
            Button("next", "Next identity", () => { round++; Begin(); }, true).Visible = () => !asking && taken[round] && round < 2;
            Button("back", "Back to the balance", () => { asking = blind = false; Put(); Say(); }, true).Visible = () => asking;
            Formula = () => asking ? (right == "2cos x" ? $"Is `{left} = {right}` for every `x`?" : $"`{left} = {right}`") : $"`{rounds[round].Left} = {rounds[round].Right}`";
            Read("Left pan", () => Shown(readLeft)); Read("Right pan", () => Shown(readRight));
            Table.Columns = new[] { new Column("Identity"), new Column("Lines"), new Column("Wrong lines", "", 0), new Column("Undefined at `x =`") };
            Begin(); Ask();
        }

        void Begin() { step = misses = 0; wrong = false; x.Set(20); foreach (var c in cards[round]) c.Index = -1; Put(); Say(); }
        void Say() => Message = taken[round] ? (round < 2 ? "This identity is done. Press Next identity." : "All three identities are done. Answer the questions.") : step == 0 ? $"Identity {round + 1} of 3. Move `x`: the balance stays level. Choose the first line of the proof." : step < rounds[round].Lines.Length ? "Level for every `x`. Choose the next line." : "Both sides look the same now: the identity is proved. Next, find an `x` where it is undefined, and record it.";
        /// <summary>Puts the last right line of the proof in the left pan.</summary>
        void Put() { var r = rounds[round]; left = step == 0 ? r.Left : r.Lines[step - 1].Right; right = r.Right; gaps = r.Gaps; wrong = false; }

        void Play(int r, int s, string card)
        {
            if (asking || r != round || s != step) return; var line = rounds[r].Lines[s];
            if (card == line.Right) { step++; Put(); Say(); return; }
            misses++; left = card; wrong = true; Message = "This line tips the balance: it is not equal to the line before it. " + line.Help + " Take another card.";
        }

        bool Undefined => gaps.Contains((int)Math.Round(x.Value));
        double At(Expr e, double v) => gaps.Any(g => Math.Abs(g - v) < 1e-6) ? double.NaN : e.At(_ => v);
        string Shown(Expr e) { if (blind) return "?"; double v = At(e, x.Value); return !Expr.Real(v) ? "undefined" : Num(v, 3); }

        protected override void Tick(double dt)
        {
            string key = left + "|" + right; if (key != readKey) { readKey = key; readLeft = Expr.Read(left); readRight = Expr.Read(right); }
            See(Scene, -5.1, 5.1, 0.15, 8.15, 60, 58, 14); double a = At(readLeft, x.Value), b = At(readRight, x.Value); bool ok = Expr.Real(a) && Expr.Real(b);
            double goal = ok ? Math.Max(-13, Math.Min(13, (a - b) * 11)) : 0; if (ok && Math.Abs(a - b) > 1e-9 && Math.Abs(goal) < 2) goal = a > b ? 2 : -2; tilt = dt > 0 ? Ease(tilt, goal, 5, dt) : goal; if (Math.Abs(tilt - goal) < 0.005) tilt = goal;
            balance["Beam"].Turn = new V3(0, 0, tilt); balance["Beam"].Colour = ok ? null : "DC2626"; double dy = -2.6 * Sin(tilt), dx = 2.6 * (1 - Cos(tilt)); balance["PanLeft"].Move = new V3(dx, dy, 0); balance["PanRight"].Move = new V3(-dx, -dy, 0);
            V3 l = new V3(-2.6 + dx, Pivot + dy, 0.4), r = new V3(2.6 - dx, Pivot - dy, 0.4); weightLeft.At = l + new V3(0, -1.86, 0); weightRight.At = r + new V3(0, -1.86, 0); weightLeft.Visible = weightRight.Visible = ok;
            signLeft.Text = $"`{left}`"; signRight.Text = $"`{right}`"; signLeft.At = l + new V3(0, -0.75, -1.3); signRight.At = r + new V3(0, -0.75, -1.3); signLeft.Colour = wrong ? "B91C1C" : LeftInk;
            string Under(double v) => blind ? "?" : ok && Expr.Real(v) ? $"`= {Num(v, 2)}`" : "undefined"; valueLeft.Text = Under(a); valueRight.Text = Under(b); valueLeft.At = l + new V3(0, -2.35, -1.3); valueRight.At = r + new V3(0, -2.35, -1.3);
            dotLeft.To(x.Value, ok ? a : 99); dotRight.To(x.Value, ok ? b : 99); double h = readRight.At(_ => x.Value); hole.To(x.Value, h); hole.Visible = !ok && Expr.Real(h) && Math.Abs(h) < 3;
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the balance first."; return null; }
            if (taken[round]) { Message = "This identity is in your table already."; return null; }
            if (step < rounds[round].Lines.Length) { Message = "First finish the proof: choose the next line."; return null; }
            if (!Undefined) { Message = $"The identity is defined here. For which `x` is `{rounds[round].Under}` equal to 0, or is `{(rounds[round].Right.Contains("tan") ? "tan x" : "the other side")}` undefined?".Replace("`the other side`", "the other side"); return null; }
            taken[round] = true; var row = new Cell[] { $"`{rounds[round].Left} = {rounds[round].Right}`", $"{rounds[round].Lines.Length} right", misses, $"{Num(x.Value)}°" }; Say(); Message = "Recorded: here you would divide by 0. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, string l, string r, double at, int[] holes = null, bool hide = true) => () => { asking = true; blind = hide; left = l; right = r; gaps = holes ?? new int[0]; wrong = false; x.Value = at; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The three forms of cos 2x", Marks = 2, Level = 1, Ask = "Choose every expression that is equal to `cos 2x` for all values of `x`.",
                Options = new[] { "`cos^2 x - sin^2 x`", "`2cos^2 x - 1`", "`1 - 2sin^2 x`", "`2sin^2 x - 1`", "`2cos x`" }, Rights = new[] { 0, 1, 2 }, Why = "All three come from `cos(x + x)` and `sin^2 x + cos^2 x = 1`.",
                Slips = { new Slip { Option = 3, Code = "sign-of-double-angle", Help = "Test the forms with `x = 0`: `cos 0° = 1`." }, new Slip { Option = 4, Code = "double-the-ratio", Help = "`cos 2x` is the cosine of a double angle, not two times the cosine. Test it with `x = 0`." } },
                Show = Look("Here cos 2x is weighed against 2cos x. Move x. Is the balance always level?", "cos 2x", "2cos x", 20)
            });
            bool sine = Random.Next(2) == 0;
            Questions.Add(new Question
            {
                Concept = "Derive a double angle", Marks = 3, Level = 2, Ask = sine ? "Use the compound angle formula for `sin(alpha + beta)` to derive the formula for `sin 2x`. Put the lines in order, and leave out the wrong line." : "Use the compound angle formula for `cos(alpha + beta)` to show that `cos 2x = 1 - 2sin^2 x`. Put the lines in order, and leave out the wrong line.",
                Steps = new Steps { Lines = sine ? new[] { "`sin 2x = sin(x + x)`", "`= sin x cos x + cos x sin x`", "`= 2sin x cos x`" } : new[] { "`cos 2x = cos(x + x)`", "`= cos x cos x - sin x sin x`", "`= (1 - sin^2 x) - sin^2 x`", "`= 1 - 2sin^2 x`" }, Extra = new[] { sine ? "`= sin x + sin x`" : "`= (1 + sin^2 x) - sin^2 x`" } },
                Why = sine ? "The two products are the same, so there are two of them." : "`cos^2 x = 1 - sin^2 x`, because `sin^2 x + cos^2 x = 1`.", Show = sine ? Look("Both sides are equal for every x. The formula for sin(α + β) shows why.", "sin 2x", "sin(x + x)", 35) : Look("Both sides are equal for every x. The formula for cos(α + β) shows why.", "cos 2x", "cos(x + x)", 35)
            });
            var (y, w, h) = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) }[Random.Next(6)]; bool third = Random.Next(2) == 0, two = Random.Next(2) == 0; Fraction s = new Fraction(third ? -y : y, h), c = new Fraction(-w, h), answer = two ? 2 * s * c : 1 - 2 * s * s;
            Questions.Add(new Question
            {
                Concept = "Double angle from one ratio", Marks = 3, Level = 2, Ask = $"`sin theta = {s}` and `{(third ? "180° < theta < 270°" : "90° < theta < 180°")}`. Determine `{(two ? "sin" : "cos")} 2theta` without a calculator.", Reply = Reply.Exact(answer).With("/", "−", "√"),
                Slips = { new Slip { Code = two ? "sign-of-cos" : "sign-of-double-angle", Typed = () => (-answer).ToString(), Help = two ? "Check the sign of `cos theta` in this quadrant." : "Use `cos 2theta = 1 - 2sin^2 theta`. Which term comes first?" }, new Slip { Code = "double-the-ratio", Typed = () => (2 * (two ? s : c)).ToString(), Help = "The sine or cosine of a double angle is not two times the ratio. Use a double angle formula." } },
                Working = () => two ? new[] { $"`cos theta = {c}`, because `theta` is in the {(third ? "third" : "second")} quadrant", "`sin 2theta = 2sin theta cos theta`", $"`= 2({s})({c}) = {answer}`" } : new[] { "`cos 2theta = 1 - 2sin^2 theta`", $"`= 1 - 2({s})^2`", $"`= {answer}`" },
                Show = two ? Look("Which two ratios do you need for sin 2θ? One of them is given.", "sin 2x", "2sin x cos x", 20) : Look("Which form of cos 2θ uses only the ratio that is given?", "cos 2x", "cos^2 x - sin^2 x", 20)
            });
            var other = Pool.Where(i => !rounds.Contains(i)).ToArray(); var prove = other[Random.Next(other.Length)]; int bad = Random.Next(prove.Lines.Length - 1);
            Questions.Add(new Question
            {
                Concept = "Prove an identity", Marks = 4, Level = 3, Ask = $"Prove that `{prove.Left} = {prove.Right}`. Put the lines in order, starting with the left side, and leave out the wrong line.",
                Steps = new Steps { Lines = new[] { $"`\"LHS\" = {prove.Left}`" }.Concat(prove.Lines.Select((l, i) => $"`= {l.Right}{(i == prove.Lines.Length - 1 && l.Right != prove.Right ? $" = {prove.Right}" : "")}{(i == prove.Lines.Length - 1 ? " = \"RHS\"" : "")}`")).ToArray(), Extra = new[] { $"`= {prove.Lines[bad].Wrong1}`" } },
                Why = "Work with one side only, and end at the other side. " + prove.Lines[bad].Help, Show = Look("The two sides are equal for every x where they are defined. Which side has the double angles?", prove.Left, prove.Right, 20, prove.Gaps), Prove = Look("Compare the denominator with 0. Where the balance is level, the identity is undefined.", prove.Under, "0", 20)
            });
            var (under, holes, step1) = new[] { ("1 + cos 2x", new[] { 90 }, "`cos 2x = -1`, so `2x = 180°`"), ("1 - 2sin x", new[] { 30, 150 }, "`sin x = 1/2`"), ("2cos x + 1", new[] { 120 }, "`cos x = -1/2`"), ("cos x - sin x", new[] { 45 }, "`sin x = cos x`, so `tan x = 1`"), ("sin 2x - cos x", new[] { 30, 90, 150 }, "`cos x(2sin x - 1) = 0`, so `cos x = 0` or `sin x = 1/2`") }[Random.Next(5)];
            string top = under.Contains("2x") ? "sin x" : "cos 2x", model = string.Join(" or ", holes.Select(v => $"x = {v}°"));
            Questions.Add(new Question
            {
                Concept = "Where an expression is undefined", Marks = 2, Level = 3, Ask = $"For which value or values of `x`, with `0° < x < 180°`, is `({top})/({under})` undefined?", Reply = Reply.Values(model).With("x", "=", "°", "or"),
                Slips = { new Slip { Code = "numerator-zero", Typed = () => top == "sin x" ? "x = 0° or x = 180°" : "x = 45° or x = 135°", Help = "There the numerator is 0, and that is allowed. Look at the denominator." } },
                Working = () => new[] { $"`{under} = 0`", step1, $"`{model.Replace(" or ", "` or `")}`" }, Show = Look("The left pan holds the denominator, and the right pan holds 0. Move x.", under, "0", 5), Prove = Look("The balance is level here: the denominator is 0.", under, "0", holes[0], null, false)
            });
            var (ask, value, back) = new[] { ("2sin 15° cos 15°", "1/2", "sin 30°"), ("1 - 2sin^2 15°", "sqrt(3)/2", "cos 30°"), ("2cos^2 75° - 1", "-sqrt(3)/2", "cos 150°"), ("cos^2 60° - sin^2 60°", "-1/2", "cos 120°"), ("2sin 75° cos 75°", "1/2", "sin 150°"), ("1 - 2sin^2 (22,5°)", "sqrt(2)/2", "cos 45°"), ("2cos^2 (67,5°) - 1", "-sqrt(2)/2", "cos 135°") }[Random.Next(7)];
            Questions.Add(new Question
            {
                Concept = "Read a double angle backwards", Marks = 2, Level = 2, Ask = $"Determine the value of `{ask}` without a calculator.", Reply = Reply.Exact(value).With("/", "√", "−"),
                Slips = { new Slip { Code = "sign-of-value", Typed = () => value.StartsWith("-") ? value.Substring(1) : "-" + value, Help = "The size is right. Which double angle is it, and in which quadrant does it lie?" } },
                Working = () => new[] { $"`= {back}`", $"`= {value}`" }, Show = Look("Both pans are equal for every x. Which x do you have in your question, and what is 2x?", ask.StartsWith("2sin") ? "2sin x cos x" : ask.StartsWith("1") ? "1 - 2sin^2 x" : ask.StartsWith("2cos") ? "2cos^2 x - 1" : "cos^2 x - sin^2 x", ask.StartsWith("2sin") ? "sin 2x" : "cos 2x", 100)
            });
        }
    }
}
