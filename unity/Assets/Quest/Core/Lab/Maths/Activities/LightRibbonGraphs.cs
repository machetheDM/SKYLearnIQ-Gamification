using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, the graphs of y = a sin x + q, y = a cos x + q and y = a tan x + q for 0° ≤ x ≤ 360°. A ribbon of lights for the school
    /// concert must follow the designer's pattern. The learner sets the controller (the function, a and q) until the ribbon covers the
    /// pattern, and sees what a and q do to the amplitude, the range and the asymptotes. Grade 10 has no k and no p.
    /// </summary>
    public class LightRibbonGraphs : MathsActivity, IGrade10
    {
        static readonly string[] Fs = { "sin", "cos", "tan" };
        class Round { public int F; public double A, Q; }
        Round[] rounds; int round; bool secret, asked;
        Plane plane; Curve ribbon, ghost; Outline top, bottom, middle; Name amp;
        LabChoice f; LabSlider a, q;

        public override string Id => "light-ribbon-graphs";
        public override string Title => "The light ribbon";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Set a ribbon of lights to follow the pattern for the school concert, and find out what `a` and `q` do in `y = a sin x + q`, `y = a cos x + q` and `y = a tan x + q`.";
        public override string[] Method => new[]
        {
            "The grey dashed line is the designer's pattern. The blue line is the ribbon of lights.",
            "Choose the function, and set `a` and `q` until the ribbon covers the pattern. Then record it.",
            "Watch the range and the amplitude under the scene. Which of them does `a` change, and which does `q` change?",
            "Three patterns make the show. Then answer the questions."
        };
        public override string Model => "A real ribbon of lights has separate lamps. Here it is drawn as one smooth line from 0° to 360°.";
        public override string[] DataSheet => new[] { "`y = sin x` and `y = cos x`: period 360°, amplitude 1, range `-1 <= y <= 1`", "`y = tan x`: period 180°, asymptotes at `x = 90°` and `x = 270°`" };

        static double Of(int fn, double x) => fn == 0 ? Sin(x) : fn == 1 ? Cos(x) : Tan(x);
        double Y(double x) => a.Value * Of(f.Index, x) + q.Value;
        /// <summary>a sin x + q as a person writes it.</summary>
        public static string Text(int fn, double a, double q) => (a == 1 ? "" : a == -1 ? "-" : Num(a)) + $"{Fs[fn]} x" + (q == 0 ? "" : $" {(q > 0 ? "+" : "-")} {Num(Math.Abs(q))}");

        protected override void Build()
        {
            Scene.Room = "TrigonometryWorkshop";
            plane = new Plane(Scene, 0, 360, -5.2, 5.2, 14.0 / 360, 0.95) { StepX = 30, StepY = 1, TextX = v => $"{Num(v)}°", Board = "FFFFFF", BoardAlpha = 0.92, NameX = "`x`", NameY = "`y`" };
            ghost = plane.Curve(Grey, x => rounds == null ? 0 : (secret ? double.NaN : rounds[Math.Min(round, 2)].A * Of(rounds[Math.Min(round, 2)].F, x) + rounds[Math.Min(round, 2)].Q)); ghost.Dashed = true; ghost.Pixels = 4;
            ribbon = plane.Curve("2563EB", Y); ribbon.Pixels = 6;
            top = plane.Line("16A34A"); top.Dashed = true; top.Pixels = 2; bottom = plane.Line("16A34A"); bottom.Dashed = true; bottom.Pixels = 2; middle = plane.Line(Red); middle.Dashed = true; middle.Pixels = 2;
            amp = plane.Name("", 0, 0, 0, Red);

            f = Choice("f", "The controller draws", new[] { "`a sin x + q`", "`a cos x + q`", "`a tan x + q`" });
            a = Slider("a", "`a`", -3, 3, 0.5, 1); a.Format = v => Num(v);
            q = Slider("q", "`q`", -3, 3, 0.5, 0); q.Format = v => Num(v);
            Button("back", "Back to the patterns", () => { secret = false; Clue(); }, true).Visible = () => secret || asked;

            Formula = () => $"`y = {Text(f.Index, a.Value == 0 ? 0.5 : a.Value, q.Value)}`";
            Read("Range", () => f.Index == 2 ? "`y elem RR`" : $"`{Num(q.Value - Math.Abs(a.Value))} <= y <= {Num(q.Value + Math.Abs(a.Value))}`");
            Read("Amplitude", () => f.Index == 2 ? "none" : Num(Math.Abs(a.Value)));
            Read("Period", () => f.Index == 2 ? "180°" : "360°");
            Table.Columns = new[] { new Column("Pattern", "", 0), new Column("Function"), new Column("`a`", "", 1), new Column("`q`", "", 1), new Column("Range") }; Table.Needed = 3; Table.MaxRows = 3;
            rounds = new Round[3]; int first = Random.Next(2);
            for (int i = 0; i < 3; i++)
            {
                var r = new Round { F = i == 0 ? first : i == 1 ? 1 - first : 2 };
                do
                {
                    r.A = r.F == 2 ? new[] { -2, -1, -0.5, 0.5, 2 }[Random.Next(5)] : (Random.Next(2) == 0 ? -1 : 1) * new[] { 1.5, 2, 2.5, 3 }[Random.Next(4)];
                    r.Q = 0.5 * (Random.Next(9) - 4);
                } while (r.F != 2 && Math.Abs(r.A) + Math.Abs(r.Q) > 4.5);
                rounds[i] = r;
            }
            Clue(); Ask();
        }

        void Clue() { asked = false; Message = round > 2 ? "All three patterns are recorded. Compare `a` and `q` with the range in the table. Then answer the questions." : $"Pattern {round + 1} of 3: make the blue ribbon cover the grey dashed pattern. Then record it."; }

        bool Covers(Round r) => f.Index == r.F && a.Value == r.A && q.Value == r.Q;

        protected override void Tick(double dt)
        {
            plane.Fill(66, 64); if (a.Value == 0) a.Value = 0.5;
            bool wave = f.Index != 2; double hi = q.Value + Math.Abs(a.Value), lo = q.Value - Math.Abs(a.Value);
            top.Visible = bottom.Visible = amp.Visible = wave; middle.To((0, q.Value), (360, q.Value));
            top.To((0, hi), (360, hi)); bottom.To((0, lo), (360, lo));
            double at = f.Index == 0 ? (a.Value > 0 ? 90 : 270) : (a.Value > 0 ? 360 : 180); amp.To(Math.Min(345, at + 10), (q.Value + hi) / 2); amp.Side = 0; amp.Text = $"amplitude {Num(Math.Abs(a.Value))}";
            ghost.Visible = round <= 2 && !asked;
        }

        protected override Cell[] Measure()
        {
            if (secret || asked) { Message = "Go back to the patterns first."; return null; }
            if (round > 2) { Message = "All three patterns are recorded."; return null; }
            var r = rounds[round];
            if (f.Index != r.F) { Message = r.F == 2 ? "This pattern has asymptotes, where it goes up without end. Which function does that?" : f.Index == 2 ? "This pattern has no asymptotes. Choose sin or cos." : $"Look at `x = 0°`. The pattern has its {(r.F == 1 ? "highest or lowest value" : "middle value")} there. Which function does that?"; return null; }
            if (q.Value != r.Q) { Message = r.F == 2 ? "The ribbon is too high or too low. Compare the values at `x = 0°`, `x = 180°` and `x = 360°`." : "The middle line of the ribbon (red) is not the middle of the pattern. Change `q`."; return null; }
            if (a.Value != r.A) { Message = Math.Abs(a.Value) != Math.Abs(r.A) ? (r.F == 2 ? "Compare the values at `x = 45°`: `tan 45° = 1`, so `y = a + q` there." : "The pattern goes higher or lower than the ribbon. Change the size of `a`.") : "The ribbon is upside down against the pattern. What does a negative `a` do?"; return null; }
            string range = r.F == 2 ? "all real numbers" : $"{Num(r.Q - Math.Abs(r.A))} to {Num(r.Q + Math.Abs(r.A))}";
            var row = new Cell[] { round + 1, Fs[r.F], r.A, r.Q, range }; round++; Clue(); Message = "Recorded. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, int fn, double toA, double toQ, bool hide = false) => () => { asked = true; secret = hide; f.Index = fn; a.Value = toA; q.Value = toQ; Message = say; };

        void Ask()
        {
            double Pick(params double[] v) => v[Random.Next(v.Length)];
            // 1 and 2: a and q from the highest and lowest points
            int f1 = Random.Next(2); double a1 = Pick(1.5, 2, 2.5, 3) * (Random.Next(2) == 0 ? 1 : -1), q1 = Pick(-2, -1.5, -1, 0.5, 1, 1.5, 2); double hi = q1 + Math.Abs(a1), lo = q1 - Math.Abs(a1);
            double xHi = f1 == 0 ? (a1 > 0 ? 90 : 270) : (a1 > 0 ? 0 : 180), xLo = f1 == 0 ? (a1 > 0 ? 270 : 90) : (a1 > 0 ? 180 : 0);
            string given = $"The graph of `f(x) = a {Fs[f1]} x + q` has a highest point at `({Num(xHi)}° ; {Num(hi)})` and a lowest point at `({Num(xLo)}° ; {Num(lo)})`.";
            Questions.Add(new Question
            {
                Concept = "q from the graph", Marks = 1, Level = 1, Ask = given + " Determine `q`.", Reply = Reply.Exact(Num(q1)).With("−", ","),
                Slips = { new Slip { Code = "q-is-the-top", Typed = () => Num(hi), Help = "`q` is the middle line of the graph: halfway between the highest and the lowest value." } },
                Working = () => new[] { $"`q = ({Num(hi)} + {(lo < 0 ? $"({Num(lo)})" : Num(lo))})/2 = {Num(q1)}`" },
                Show = Look("The red dashed line is the middle line. It lies halfway between the two green lines.", f1, 1, 0), Prove = Look("This graph has that highest and lowest point.", f1, a1, q1)
            });
            Questions.Add(new Question
            {
                Concept = "a from the graph", Marks = 2, Level = 2, Ask = given + " Determine `a`.", Reply = Reply.Exact(Num(a1)).With("−", ","),
                Slips = { new Slip { Code = "sign-of-a", Typed = () => Num(-a1), Help = $"Look where the highest point is. `{Fs[f1]} x` has its highest point at {(f1 == 0 ? "90°" : "0°")}. Is this graph the right way up?" }, new Slip { Code = "a-is-the-distance", Typed = () => Num(hi - lo), Help = "That is the distance from the lowest to the highest value. The amplitude is half of it." } },
                Working = () => new[] { $"amplitude `= ({Num(hi)} - {(lo < 0 ? $"({Num(lo)})" : Num(lo))})/2 = {Num(Math.Abs(a1))}`", a1 > 0 ? $"The highest point is where `{Fs[f1]} x = 1`, so `a = {Num(a1)}`" : $"The highest point is where `{Fs[f1]} x = -1`, so `a = {Num(a1)}`" },
                Show = Look("Compare the highest point of this graph with the highest point of the graph in the question.", f1, 1, q1), Prove = Look("This graph has that highest and lowest point.", f1, a1, q1)
            });

            // 3. the range
            int f3 = Random.Next(2); double a3 = Pick(1, 2, 3, 0.5, 1.5) * (Random.Next(2) == 0 ? 1 : -1), q3 = Pick(-3, -2, -1, 1, 2, 3); double lo3 = q3 - Math.Abs(a3), hi3 = q3 + Math.Abs(a3);
            Questions.Add(new Question
            {
                Concept = "The range of a graph", Marks = 2, Level = 2, Ask = $"Write down the range of `g(x) = {Text(f3, a3, q3)}`.", Reply = Reply.Interval($"{Num(lo3)} <= y <= {Num(hi3)}").With("y", "≤", "<", "−", ","),
                Slips = { new Slip { Code = "range-with-a", Typed = () => $"{Num(-Math.Abs(a3))} <= y <= {Num(Math.Abs(a3))}", Help = $"That is the range of `{Text(f3, a3, 0)}`. What does `{(q3 > 0 ? "+" : "-")} {Num(Math.Abs(q3))}` do to it?" } },
                Working = () => new[] { $"`{Fs[f3]} x` goes from −1 to 1, so `{Text(f3, a3, 0)}` goes from {Num(-Math.Abs(a3))} to {Num(Math.Abs(a3))}", $"Add {Num(q3)}: `{Num(lo3)} <= y <= {Num(hi3)}`" },
                Show = Look("The green lines show the highest and the lowest value of the ribbon.", f3, a3, 0), Prove = Look("The ribbon moves up or down by q.", f3, a3, q3)
            });

            // 4. the period and the asymptotes of tan
            double a4 = Pick(1, 2, 3, 0.5, -1, -2), q4 = Pick(-2, -1, 1, 2);
            Questions.Add(new Question
            {
                Concept = "The asymptotes of a tan graph", Marks = 2, Level = 1, Ask = $"Write down the equations of the asymptotes of `h(x) = {Text(2, a4, q4)}` for `0° <= x <= 360°`.", Reply = Reply.Values("x = 90° or x = 270°").With("x", "=", "°", "or"),
                Slips = { new Slip { Code = "asymptote-as-y", Typed = () => $"x = {Num(q4)}", Help = "The asymptotes of a tan graph are upright lines `x = …`. `a` and `q` don't move them." }, new Slip { Code = "one-asymptote", Typed = () => "x = 90°", Help = "The period of `tan x` is 180°. Is there another asymptote before 360°?" } },
                Working = () => new[] { "`tan x` is undefined where `cos x = 0`", "`x = 90°` or `x = 270°`" },
                Show = Look("Where does the ribbon go up without end?", 2, a4, q4), Prove = Look("The ribbon never reaches 90° or 270°.", 2, a4, q4)
            });

            // 5. where the graph is below the axis
            int f5 = Random.Next(2); double a5 = Pick(1, 2, 3) * (Random.Next(2) == 0 ? 1 : -1); bool up5 = a5 > 0;
            string answer5 = f5 == 0 ? (up5 ? "180° < x < 360°" : "0° < x < 180°") : (up5 ? "90° < x < 270°" : "0° <= x < 90° or 270° < x <= 360°");
            string wrong5 = f5 == 0 ? (up5 ? "0° < x < 180°" : "180° < x < 360°") : (up5 ? "0° <= x < 90° or 270° < x <= 360°" : "90° < x < 270°");
            Questions.Add(new Question
            {
                Concept = "Where the graph is below the axis", Marks = 2, Level = 2, Ask = $"For which values of `x` is `{Text(f5, a5, 0)} < 0`, for `0° <= x <= 360°`?", Reply = Reply.Interval(answer5).With("x", "<", "≤", "°", "or"),
                Slips = { new Slip { Code = "sign-of-a", Typed = () => wrong5, Help = "That is where the graph is above the axis. A negative `a` turns the graph upside down." } },
                Working = () => new[] { $"`{Text(f5, a5, 0)} < 0` where the graph is under the `x`-axis", $"`{answer5}`" },
                Show = Look("Look at the ribbon. Where is it under the x-axis?", f5, a5, 0), Prove = Look("The ribbon is under the axis only there.", f5, a5, 0)
            });

            // 6. how many solutions
            int f6 = Random.Next(2); double a6 = Pick(1, 2, 3), q6 = Pick(-1, 0, 1); int kind = Random.Next(3); double k6 = kind == 0 ? q6 + a6 : kind == 1 ? q6 + a6 / 2 : q6 + a6 + 1; int n6 = kind == 0 ? (f6 == 1 ? 2 : 1) : kind == 1 ? 2 : 0;
            Questions.Add(new Question
            {
                Concept = "How many solutions", Marks = 1, Level = 2, Uses = new[] { "f", "a", "q" }, Ask = $"How many solutions does `{Text(f6, a6, q6)} = {Num(k6)}` have for `0° <= x <= 360°`? Set the ribbon to `y = {Text(f6, a6, q6)}` to see it.", Reply = Reply.Exact(n6.ToString()),
                Slips = { new Slip { Code = "solutions-always-two", Typed = () => n6 == 2 ? "1" : "2", Help = $"Picture the line `y = {Num(k6)}`. How often does it meet the ribbon between 0° and 360°?" } },
                Working = () => new[] { $"The line `y = {Num(k6)}` meets the graph {(n6 == 0 ? "nowhere" : n6 == 1 ? "once" : "twice")} for `0° <= x <= 360°`", n6.ToString() },
                Show = Look("Set the ribbon to the graph in the question. Then picture a level line at the height in the question.", f6, 1, 0), Prove = Look($"Follow the level line y = {Num(k6)}.", f6, a6, q6)
            });

            // 7. reflect and move
            int f7 = Random.Next(2); double a7 = Pick(1, 2, 3), q7 = Pick(-1, 1, 2), down = Pick(1, 2, 3); double newQ = -q7 - down;
            Questions.Add(new Question
            {
                Concept = "Reflect and move", Marks = 2, Level = 2, Ask = $"The graph of `f(x) = {Text(f7, a7, q7)}` is reflected in the `x`-axis, and then moved {Num(down)} {(down == 1 ? "unit" : "units")} down. This gives the graph of `h`. Write down the equation of `h`.", Reply = Reply.Equation($"y = {Text(f7, -a7, newQ)}").With("h(x) =", "sin", "cos", "x", "−"),
                Slips = { new Slip { Code = "reflect-only-a", Typed = () => $"y = {Text(f7, -a7, q7 - down)}", Help = "The reflection in the `x`-axis changes the sign of the WHOLE of `f(x)`, also of `q`." }, new Slip { Code = "moved-up", Typed = () => $"y = {Text(f7, -a7, -q7 + down)}", Help = "Moving down means that you subtract." } },
                Working = () => new[] { $"Reflect in the `x`-axis: `y = -f(x) = {Text(f7, -a7, -q7)}`", $"Move {Num(down)} down: `h(x) = {Text(f7, -a7, newQ)}`" },
                Show = Look("This is f. Picture it upside down, with the x-axis as a mirror.", f7, a7, q7), Prove = Look("This is h.", f7, -a7, newQ)
            });

            // 8. set the ribbon to a graph
            int f8 = Random.Next(3); double a8 = f8 == 2 ? Pick(-1, 2, -2) : Pick(-2, -1.5, 2.5, -3), q8 = Pick(-2, -1, 1, 1.5);
            Questions.Add(new Question
            {
                Concept = "Draw the graph", Marks = 2, Level = 2, Uses = new[] { "f", "a", "q" }, Ask = $"Set the ribbon in the scene to the graph of `y = {Text(f8, a8, q8)}`. Then check your drawing.",
                Check = () => f.Index == f8 && a.Value == a8 && q.Value == q8 ? Verdict.Right()
                    : f.Index != f8 ? Verdict.Wrong("function", "Check the function: sin, cos or tan?", 0) : a.Value == -a8 && q.Value == q8 ? Verdict.Wrong("sign-of-a", "The ribbon is upside down. Check the sign of `a`.", 0.5) : Verdict.Wrong("a-or-q", "Compare `a` and `q` with the equation.", 0.5),
                Solve = Look("", f8, a8, q8), Why = $"`a = {Num(a8)}` and `q = {Num(q8)}` with `{Fs[f8]} x`.",
                Show = Look("Set the function first, then a and q.", 0, 1, 0), Prove = Look("This is the graph.", f8, a8, q8)
            });
        }
    }
}
