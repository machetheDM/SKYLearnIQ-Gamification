using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Equations such as x^(2/3) = 4. A cube has the side s, faces of s² and the volume s³, so x^(1/3) is the side and x^(2/3) a face of a cube with the volume x.
    /// A negative volume is a pit of the same size: its floor has the same area as the top of the block, so x^(2/3) = 4 has two answers. 1 unit is 1 m.
    /// </summary>
    public class CubePowers : MathsActivity
    {
        /// <summary>x^(P/Q) = T.</summary>
        class Job { public int P, Q, T; public string Power => $"x^({P}/{Q})"; public string Text => $"{Power} = {T}"; }
        const string Ink = "FBBF24"; Job[] jobs; Job now; int round; bool guest, secret; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<double> found = new HashSet<double>();
        LabSlider side; LabChoice count; Shape block, blockB, tiles, tilesB, soil, grass; Handle pull; readonly Sign[] signs = new Sign[3]; string drawn = ""; double shown = 1, far = 9;

        public override string Id => "cube-powers";
        public override string Title => "The block and the pit";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve equations such as `x^(2/3) = 4` with cubes, and find out when there are two answers.";
        public override string[] Method => new[]
        {
            "A cube with the volume `x` has sides of `x^(1/3)` and faces of `x^(2/3)`. A pit is a cube too: its volume and its side are negative.",
            "Drag the red grip up to build a block, or down to dig a pit.",
            "Keep every `x` that makes the equation true. Test the block and the pit.",
            "Say how many answers there are, and record. Answer the questions after three equations."
        };
        public override string Model => "The soil from a pit and the concrete of a block are different things, of course. The minus sign only says which side of the ground the cube is on.";
        public override string[] DataSheet => new[] { "`x^(m/n) = root(n ; x^m)`", "`(x^(m/n))^(n/m) = x`, but if `m` is even, `x` can be positive or negative.", "An even root, such as `sqrt(x)`, needs `x >= 0`, and it is never negative." };

        protected override void Build()
        {
            int a = 2 + Random.Next(3), b = 2 + Random.Next(4), c; do c = 2 + Random.Next(3); while (c == b); jobs = new[] { new Job { P = 1, Q = 3, T = -a }, new Job { P = 2, Q = 3, T = b * b }, new Job { P = 3, Q = 2, T = c * c * c } }; now = jobs[0]; Scene.Room = "AlgebraYard";
            block = Scene.Shape("B9A48C"); blockB = Scene.Shape("A8927A"); tiles = Scene.Shape("F2B632"); tilesB = Scene.Shape("F9D071"); soil = Scene.Shape("8E6A45"); grass = Scene.Shape("9DB86A"); for (int i = 0; i < 3; i++) { signs[i] = Scene.Label("", 0, 0, 0); signs[i].Pixels = 16; }
            side = Slider("side", "Side of the cube (below 0 is a pit)", -5, 5, 1, 1, "m", Moved); pull = Scene.Handle("pull", "top of the block or floor of the pit", new V3(0, 1, 0), p => side.Set(Math.Round(p.Y)));
            Button("keep", "Keep this `x`", Keep, true).Visible = () => !guest && !kept.Contains(round); count = Choice("count", "How many answers are there?", new[] { "None", "One", "Two" }); count.Visible = () => !guest;
            Button("next", "Next equation", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the equations", () => Go(), true).Visible = () => guest;
            Formula = Line; Read("Solve", () => $"`{now.Text}`"); Read("`x` now", () => now.Q == 3 ? $"`{Num(X)}`, the volume" : S < 0 ? "–" : $"`{Num(X)}`, the area of a face"); Read("Kept", () => found.Count == 0 ? "–" : "`" + string.Join("` and `", found.OrderBy(v => v).Select(v => Num(v))) + "`");
            Table.Columns = new[] { new Column("Equation"), new Column("Answers"), new Column("Number of answers", "", 0) }; Go(); Ask();
        }

        int S => (int)side.Value; double X => now.Q == 3 ? S * S * S : S * S; double Value => now.Q == 3 ? Math.Pow(S, now.P) : S * S * S;
        double[] Answers => now.Q == 3 ? now.P == 1 ? new[] { Math.Pow(now.T, 3) } : new[] { -Math.Pow(Math.Sqrt(now.T), 3), Math.Pow(Math.Sqrt(now.T), 3) } : new[] { Math.Round(Math.Pow(now.T, 2 / 3.0)) };

        string Line()
        {
            string s = $"col({Ink} ; {(S < 0 ? $"({S})" : S.ToString())})";
            if (secret) return $"`{now.Text}`"; if (now.Q == 2) return S < 0 ? "`sqrt(x)` is never negative, so no pit" : $"`{now.Power} = (sqrt({Num(X)}))^3 = {s}^3 = {Num(Value)}`";
            return now.P == 1 ? $"`{now.Power} = root(3 ; {Num(X)}) = col({Ink} ; {S})`" : $"`{now.Power} = (root(3 ; {Num(X)}))^2 = {s}^2 = {Num(Value)}`";
        }

        void Go()
        {
            guest = secret = false; now = jobs[round]; found.Clear(); bool done = kept.Contains(round); if (done) foreach (double v in Answers) found.Add(v); side.Value = done ? (int)Math.Round(Math.Pow(Math.Abs(Answers.Last()), 1.0 / now.Q)) * Math.Sign(Answers.Last()) : 1; count.Index = done ? Answers.Length : 0;
            Message = done ? round == 2 ? "All three equations are done. Go to the questions." : "This equation is done. Press Next equation." : now.P == 1 ? $"Equation 1: `{now.Text}`. The side of the cube must be `{now.T}` m. Which volume `x` does it have?" : now.P == 2 ? $"Equation 2: `{now.Text}`. The yellow face must have an area of {now.T} m². Find every volume `x` for which this is true." : $"Equation 3: `{now.Text}`. Now `x` is the area of one face, and the volume must be {now.T} m³.";
        }

        void Moved()
        {
            if (guest) return; string size = Math.Abs(S).ToString(); if (S == 0) { Message = "There is no cube when the side is 0."; return; }
            if (now.Q == 2 && S < 0) { Message = "The side is `sqrt(x)`, and a square root is never negative. So a pit does not belong to this equation."; return; }
            Message = now.Q == 3 ? $"{(S > 0 ? "A block" : "A pit")} with sides of {size} m. Its volume is `x = {Num(X)}`, and its yellow face is {S * S} m²." : $"A block with faces of `x = {Num(X)}` m². Its volume is {Num(Value)} m³.";
        }

        void Keep()
        {
            if (S == 0 || now.Q == 2 && S < 0 || Math.Abs(Value - now.T) > 1e-9) { Message = now.Q == 2 && S < 0 ? "`sqrt(x)` is never negative, so this cube is no answer." : $"Here `{now.Power} = {Num(Value)}`, and it must be `{now.T}`."; return; }
            Message = found.Add(X) ? $"`x = {Num(X)}` is kept. Are there other answers? Test, and then say how many there are." : "You have this answer already.";
        }

        protected override void Tick(double dt)
        {
            double want = S; shown += (want - shown) * (dt == 0 ? 1 : 1 - Math.Exp(-9 * dt)); if (Math.Abs(want - shown) < 0.02) shown = want; double a = Math.Abs(shown), n = Math.Max(1, Math.Abs(S)); string key = $"{shown:0.###} {S}"; if (key != drawn) { drawn = key; Make(a, (int)n); }
            far += (Math.Max(9, 6.5 + 2.6 * n) - far) * (dt == 0 ? 1 : 1 - Math.Exp(-4 * dt)); Scene.Look(0, shown > 0 ? shown * 0.42 : shown * 0.4, 0, far * 1.15, -26, shown < 0 ? 66 : 27); Scene.LowPitch = 12;
            pull.At = new V3(0, shown, shown < 0 ? 0 : -a / 2); pull.Visible = !secret; string area = secret ? "?" : $"{S * S} m²";
            signs[0].Text = S == 0 ? "" : area; signs[0].Colour = "92400E"; signs[0].At = new V3(a * 0.22, shown + 0.1, a * 0.2); signs[1].Text = S == 0 || secret ? "" : $"side `{S}` m"; signs[1].Colour = "1D4ED8"; signs[1].At = new V3(-a / 2 - 0.35, shown < 0 ? 0.1 : shown / 2, shown < 0 ? 0 : -a / 2); signs[2].Text = S == 0 || secret ? "" : $"volume `{S * S * S}` m³"; signs[2].Colour = "047857"; signs[2].At = new V3(a / 2 + 0.7, shown > 0 ? shown * 0.3 : 0.1, shown > 0 ? -a / 2 : -a / 4); foreach (var s in signs) s.Visible = s.Text != "";
        }

        void Make(double a, int n)
        {
            var one = new List<(V3, V3)>(); var two = new List<(V3, V3)>(); var top = new List<(V3, V3)>(); var topB = new List<(V3, V3)>(); double u = a / n, h = a / 2, g = 0.015; bool pit = shown < 0; double y = pit ? shown : shown + 0.001;
            for (int i = 0; i < n; i++) for (int k = 0; k < n; k++)
            {
                if (a > 0.05) (i % 2 == k % 2 ? top : topB).Add((new V3(-h + i * u + g, y, -h + k * u + g), new V3(-h + (i + 1) * u - g, y + 0.03, -h + (k + 1) * u - g)));
                if (!pit && a > 0.05) for (int j = 0; j < n; j++) if (i == 0 || i == n - 1 || k == 0 || k == n - 1) ((i + j + k) % 2 == 0 ? one : two).Add((new V3(-h + i * u + g, j * u + g, -h + k * u + g), new V3(-h + (i + 1) * u - g, (j + 1) * u - g, -h + (k + 1) * u - g)));
            }
            block.Boxes(one); blockB.Boxes(two); tiles.Boxes(top); tilesB.Boxes(topB); double w = pit ? h : 0; (V3, V3)[] Around(double low, double high) => new[] { (new V3(-60, low, -30), new V3(-w, high, 8)), (new V3(w, low, -30), new V3(60, high, 8)), (new V3(-w, low, -30), new V3(w, high, -w)), (new V3(-w, low, w), new V3(w, high, 8)) };
            soil.Boxes(Around(-7, -0.12)); grass.Boxes(Around(-0.12, 0));
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the equations first."; return null; }
            if (kept.Contains(round)) { Message = "This equation is recorded already."; return null; }
            if (found.Count == 0) { Message = "First find and keep an `x` that makes the equation true."; return null; }
            if (count.Index != Answers.Length) { Message = now.Q == 2 ? "Think about the pit again. Does `sqrt(x)` allow a negative side?" : "Did you test both a block and a pit? Say again how many answers there are."; return null; }
            if (found.Count < Answers.Length) { Message = "You say there are two answers, so find and keep the other one."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next equation." : "All three equations are done. Go to the questions."; return new Cell[] { $"`{now.Text}`", "`x = " + string.Join("` or `x = ", Answers.Select(v => Num(v))) + "`", Answers.Length };
        }

        // ---- the questions
        Action See(string say, Job j, int s, bool hide) => () => { guest = true; secret = hide; now = j; found.Clear(); side.Value = s; Message = say; };

        void Ask()
        {
            int a; do a = 2 + Random.Next(4); while (a * a == jobs[1].T); int cube = a * a * a, sq = a * a; var j1 = new Job { P = 2, Q = 3, T = sq };
            Questions.Add(new Question
            {
                Concept = "An even number above the line", Marks = 3, Level = 2, Ask = $"Solve for `x`: `x^(2/3) = {sq}`.", Reply = Reply.Values($"x = -{cube} or x = {cube}"),
                Slips = { new Slip { Code = "one-sign", Typed = () => $"x = {cube}", Help = $"That value is right. But `(root(3 ; x))^2 = {sq}`: which two numbers have the square {sq}?" }, new Slip { Code = "stopped-at-root", Typed = () => $"x = -{a} or x = {a}", Help = "Those are the values of `root(3 ; x)`. Now find `x`." } },
                Working = () => new[] { $"`(root(3 ; x))^2 = {sq}`", $"`root(3 ; x) = +-{a}`", $"`x = {a}^3 = {cube}` or `x = (-{a})^3 = -{cube}`" },
                Show = See($"The face must have an area of {sq}. Think of a block, and of a pit.", j1, 1, true), Prove = See($"The pit has the volume `-{cube}`, and its floor is also {sq} m². Drag the grip up to the block.", j1, -a, false)
            });
            int p = 2 + Random.Next(2), four = p * p * p * p, three = p * p * p;
            Questions.Add(new Question
            {
                Concept = "An even root", Marks = 2, Level = 2, Ask = $"Solve for `x`: `x^(3/4) = {three}`.", Reply = Reply.Values($"x = {four}"),
                Slips = { new Slip { Code = "two-signs", Typed = () => $"x = -{four} or x = {four}", Help = $"Test `-{four}`. Can you take its fourth root?" }, new Slip { Code = "stopped-at-root", Typed = () => $"x = {p}", Help = "That is `root(4 ; x)`. One more step." } },
                Working = () => new[] { $"`(root(4 ; x))^3 = {three}`, so `root(4 ; x) = {p}`", $"`x = {p}^4 = {four}`. An even root needs `x >= 0`, so this is the only answer." }
            });
            Questions.Add(new Question
            {
                Concept = "One answer or two", Marks = 2, Level = 3, Ask = "Why does `x^(2/3) = 4` have two answers, but `x^(3/2) = 8` only one?", Options = new[] { "The first one squares the root, and a square hides the sign. The second one has a square root, which is never negative", "`2/3` is smaller than 1, and `3/2` is larger than 1", "4 is a square number, and 8 is not", "8 is larger than 4" },
                Why = "`(root(3 ; x))^2 = 4` gives `root(3 ; x) = +-2`. But `(sqrt(x))^3 = 8` gives only `sqrt(x) = 2`.", Slips = { new Slip { Option = 2, Code = "square-number", Help = "Try `x^(2/3) = 5`. It also has two answers, but they are not whole." } },
                Show = See("Drag the grip from a block to a pit of the same size. What happens to the yellow area?", new Job { P = 2, Q = 3, T = 4 }, 3, false)
            });
            int b; do b = 2 + Random.Next(3); while (b == a); int bc = b * b * b;
            Questions.Add(new Question
            {
                Concept = "A negative exponent", Marks = 3, Level = 3, Ask = $"Solve for `x`: `x^(-2/3) = 1/{b * b}`.", Reply = Reply.Values($"x = -{bc} or x = {bc}"),
                Slips = { new Slip { Code = "one-sign", Typed = () => $"x = {bc}", Help = "That value is right. Is there one with the other sign?" }, new Slip { Code = "forgot-to-invert", Typed = () => $"x = -1/{bc} or x = 1/{bc}", Help = "`x^(-2/3) = 1/x^(2/3)`. What must `x^(2/3)` be?" } },
                Working = () => new[] { $"`1/x^(2/3) = 1/{b * b}`, so `x^(2/3) = {b * b}`", $"`root(3 ; x) = +-{b}`", $"`x = -{bc}` or `x = {bc}`" }
            });
            var (u, v) = new[] { (3, -2), (4, -1), (2, -3), (3, -1), (4, -2), (5, -2) }[Random.Next(6)];
            Questions.Add(new Question
            {
                Concept = "The k-method with a cube root", Marks = 4, Level = 3, Ask = $"Solve for `x`: `{Sum((1, "x^(2/3)"), (-(u + v), "x^(1/3)"), (u * v, ""))} = 0`.", Reply = Reply.Values($"x = {v * v * v} or x = {u * u * u}"),
                Slips = { new Slip { Code = "stopped-at-k", Typed = () => $"x = {v} or x = {u}", Help = "Those are the values of `k = x^(1/3)`. What is `x`?" }, new Slip { Code = "threw-away-negative", Typed = () => $"x = {u * u * u}", Help = "A cube root may be negative. Don't throw that value of `k` away." } },
                Working = () => new[] { "Let `k = x^(1/3)`. Then `x^(2/3) = k^2`.", $"`{Poly("k", 1, -(u + v), u * v)} = 0`", $"`{Factor("k", v)}{Factor("k", u)} = 0`", $"`x^(1/3) = {v}` or `x^(1/3) = {u}`", $"`x = {v * v * v}` or `x = {u * u * u}`" }
            });
            Questions.Add(new Question
            {
                Concept = "No answer", Marks = 1, Level = 2, Ask = $"How many real answers does `x^(2/3) = -{sq}` have?", Options = new[] { "None", "One", "Two" }, KeepOrder = true, Why = "`(root(3 ; x))^2` is a square, and a square is never negative. No face has a negative area.",
                Slips = { new Slip { Option = 1, Code = "negative-face", Help = "Is the area of the floor of a pit negative?" } }
            });
        }
    }
}
