using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// The rows of a stadium block are the terms of an arithmetic sequence. A second block, turned round, fits on it and makes
    /// all the rows equally long: that is the proof of the sum. 1 unit is 1 m. A seat is half a metre wide, and row k stands on a step
    /// that is 0,5(k − 1) m high and starts at z = k − 1.
    /// </summary>
    public class StadiumRows : MathsActivity
    {
        const double Seat = 0.5, High = 0.5; const int Most = 10; const double View = 44;
        // The slope of the block: Upward runs from row to row, and Out points to the viewer.
        static readonly double Lean = Math.Atan(High), Pitch = Math.Sqrt(1 + High * High);
        static readonly V3 Upward = new V3(0, Math.Sin(Lean), Math.Cos(Lean)), Out = new V3(0, Math.Cos(Lean), -Math.Sin(Lean));
        static readonly double Middle = Math.Sin(Lean) * 0.5 + Math.Cos(Lean) * 0.6;           // how far up the slope the seats of row 1 are

        class Round { public int A, D, N, P, Q; public string Task; }
        Round[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider a, d, n; LabButton turn; Shape first, more, copyFirst, copyMore; Handle gripA, gripD, gripN; readonly Prop[] flags = new Prop[2]; readonly Sign[] ends = new Sign[Most], names = new Sign[Most], must = new Sign[2];
        bool copy, open = true, free; double fit; string built = ""; int[] only;            // free: a question has set the scene; only: the rows that are shown, or null for all
        Question general;

        public override string Id => "stadium-rows";
        public override string Title => "Rows of a stadium block";
        public override string Topic => MathsTopic.Patterns;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Build a block of seats in which each row is longer than the one below it. Find `T_n` and `S_n` of an arithmetic sequence, and see why the formula for the sum is true.";
        public override string[] Method => new[]
        {
            "Drag the red grip to change row 1, and the blue grip to change how many seats are added in each row. The sliders do the same.",
            "Read the formula under the scene. Where do you see `a`, `d` and `n` in the block?",
            "Finish the three rounds. Work on paper first. It is faster than guessing.",
            "Press the button to add a second block that is turned round. Now every row has `a + l` seats, where `l` is the top row. Why?"
        };
        public override string Model => "Real blocks have more aisles, and their rows are often curved. The second block is only there to help you count. Nobody builds it.";
        public override string[] DataSheet => new[] { "`T_n = a + (n - 1)d`", "`S_n = n/2 [2a + (n - 1)d]`", "`S_n = n/2 (a + l)`, where `l` is the last term" };

        int A => (int)a.Value; int D => (int)d.Value; int N => (int)n.Value;
        static int Term(int a, int d, int k) => a + (k - 1) * d;
        static int Sum(int a, int d, int n) => n * (2 * a + (n - 1) * d) / 2;
        static string Linear(int d, int c) => Exact.Poly("n", d, c);

        protected override void Build()
        {
            Scene.Room = "PatternsStadium";
            first = Scene.Shape(First); more = Scene.Shape("3B82F6"); copyFirst = Scene.Shape("F59E0B"); copyMore = Scene.Shape("FCD34D");
            for (int i = 0; i < 2; i++) { flags[i] = Scene.Add("PatternsFlag"); must[i] = Scene.Label("", 0, 0, 0, 0.2, "B45309"); must[i].Pixels = 13; }
            for (int i = 0; i < Most; i++) { ends[i] = Scene.Label("", 0, 0, 0); ends[i].Pixels = 14; names[i] = Scene.Label((i + 1).ToString(), 0, 0, 0); names[i].Pixels = 12; names[i].Card = false; names[i].Colour = "334155"; }
            a = Slider("a", "`a`: seats in row 1", 1, 10, 1, 5); d = Slider("d", "`d`: seats added in each row", 1, 4, 1, 1); n = Slider("n", "`n`: number of rows", 1, Most, 1, 5);
            a.Enabled = d.Enabled = () => free || round == 0; n.Enabled = () => free || round > 0;
            turn = Button("turn", "", () => copy = !copy); turn.Text = () => copy ? "Take the second block away" : "Add a second block, turned round";
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Task, true).Visible = () => free;
            gripA = Scene.Handle("gripA", "end of row 1", V3.Zero, p => a.Set(Math.Round(p.X / Seat)), First); gripD = Scene.Handle("gripD", "end of the top row", V3.Zero, p => { if (N > 1) d.Set(Math.Round((p.X / Seat - A) / (N - 1))); }, Change);
            gripN = Scene.Handle("gripN", "top row", V3.Zero, p => n.Set(Math.Round(V3.Dot(p, Upward) / Pitch)), Count);
            foreach (var g in new[] { gripA, gripD, gripN }) g.Face = Out; gripA.Enabled = a.Enabled; gripD.Enabled = d.Enabled; gripN.Enabled = n.Enabled;

            Formula = () => !open ? "`T_n = ?`" : copy ? $"`2S_{N} = {Ink(InkCount, N)} * ({Ink(InkFirst, A)} + {Term(A, D, N)}) = {2 * Sum(A, D, N)}`" : $"`T_{N} = {Ink(InkFirst, A)} + ({Ink(InkCount, N)} - 1) * {Ink(InkChange, D)} = {Term(A, D, N)}`";
            Read("Top row", () => open ? $"`T_{N} = {Term(A, D, N)}`" : "?");
            Read("All the seats", () => open && !Hidden ? $"`S_{N} = {Sum(A, D, N)}`" : "?");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`a`", "", 0), new Column("`d`", "", 0), new Column("`n`", "", 0), new Column("`T_n`", "", 0), new Column("`S_n`", "", 0) };
            MakeRounds(); Task(); Ask();
        }

        bool Hidden => !free && round == 2 && !kept.Contains(2);

        void MakeRounds()
        {
            int A1() => 3 + Random.Next(6); int D1() => 2 + Random.Next(3);
            Round one = new Round { A = A1(), D = D1(), P = 2 + Random.Next(3) }, two = new Round { A = A1(), D = D1(), N = 6 + Random.Next(4) }, three = new Round { A = A1(), D = D1(), N = 7 + Random.Next(4) };
            one.Q = one.N = one.P + 4 + Random.Next(2); while (one.A == 5 && one.D == 2) one.A = A1();
            while (two.D == one.D) two.D = D1(); while (three.A == two.A) three.A = A1();
            one.Task = $"Round 1. Row {one.P} must have {Term(one.A, one.D, one.P)} seats, and row {one.Q} must have {Term(one.A, one.D, one.Q)}. The flags show where they must end. Find `a` and `d`.";
            two.Task = $"Round 2. Row 1 has {two.A} seats, and each next row has {two.D} more. The top row must have {Term(two.A, two.D, two.N)} seats. How many rows?";
            three.Task = $"Round 3. Row 1 has {three.A} seats, and each next row has {three.D} more. The block must have {Sum(three.A, three.D, three.N)} seats in total. How many rows? The second block can help you.";
            rounds = new[] { one, two, three };
        }

        void Task()
        {
            var r = rounds[round]; bool done = kept.Contains(round); free = copy = false; open = true; only = null;
            if (round == 0) { n.Set(r.N); if (!done) { a.Set(5); d.Set(1); } else { a.Set(r.A); d.Set(r.D); } } else { a.Set(r.A); d.Set(r.D); n.Set(done ? r.N : 3); }
            Message = done && round == 2 ? "All three rounds are done. Answer the questions." : r.Task;
        }

        bool Solved => !free && A == rounds[round].A && D == rounds[round].D && N == rounds[round].N;

        // ---- the scene
        static V3 Slope(double x, double up, double forward = 0) => new V3(x, 0, 0) + Upward * up + Out * forward;
        bool Shows(int row) => only == null || only.Contains(row);

        void BuildSeats()
        {
            string key = $"{A} {D} {N} {(only == null ? "" : string.Join(",", only))}"; if (key == built) return; built = key;
            // The second block is the same block in its own space, so that it can turn about its middle.
            double half = Term(A, D, N) * Seat / 2, centre = Middle + (N - 1) * Pitch / 2;
            V3 Own(V3 p) => new V3(p.X - half, V3.Dot(p, Upward) - centre, -V3.Dot(p, Out));
            PatternsMesh red = new PatternsMesh(), blue = new PatternsMesh(), amber = new PatternsMesh { To = Own }, yellow = new PatternsMesh { To = Own };
            for (int k = 1; k <= N; k++)
            {
                if (!Shows(k)) continue;
                for (int i = 0; i < Term(A, D, k); i++) foreach (var m in i < A ? new[] { red, amber } : new[] { blue, yellow })
                {
                    double x = (i + 0.5) * Seat, y = (k - 1) * High, z = k - 1;
                    m.Box(new V3(x, y + 0.36, z + 0.5), new V3(0.42, 0.16, 0.44)).Box(new V3(x, y + 0.62, z + 0.76), new V3(0.42, 0.42, 0.09));
                }
            }
            red.Into(first); blue.Into(more); amber.Into(copyFirst); yellow.Into(copyMore);
        }

        protected override void Tick(double dt)
        {
            fit = dt <= 0 ? (copy ? 1 : 0) : Math.Min(1, Math.Max(0, fit + (copy ? dt : -dt) / 1.6)); BuildSeats();
            int last = Term(A, D, N), all = last + A; double t = Smooth(fit), centre = Middle + (N - 1) * Pitch / 2;
            copyFirst.Visible = copyMore.Visible = fit > 0;
            // It rises from the first block, turns half a circle, and comes down beside it.
            var at = Slope((last / 2.0 + t * (all - last)) * Seat, centre, 2.6 * Math.Sin(Math.PI * t)); foreach (var s in new[] { copyFirst, copyMore }) { s.At = at; s.Turn = new V3(90 - Lean * 180 / Math.PI, 0, 180 * t); }

            var one = rounds[0]; bool flagged = !free && round == 0 && fit == 0, joined = fit >= 1, grips = fit == 0 && only == null && open; double px = Scene.Pixel, right = t > 0.02 ? 100 : flagged ? 92 : 46, line = Pitch * Math.Sin(View * Math.PI / 180 + Lean) / px;
            int wide = Math.Max(18, t > 0.02 ? all : last), rows = Math.Max(6, N); if (flagged) wide = Math.Max(wide, Term(one.A, one.D, one.Q));
            Frame(Scene, Slope(wide * Seat / 2, rows * Pitch / 2, 0.3), wide * Seat, rows * Pitch * 0.97 + 0.6, 0, View, 70, 66, 44, right); Scene.LowPitch = 5; Scene.HighPitch = 75;
            gripA.Visible = grips && a.Enabled(); gripD.Visible = grips && d.Enabled() && N > 1; gripN.Visible = grips && n.Enabled();

            for (int k = 1; k <= Most; k++)
            {
                Sign e = ends[k - 1], w = names[k - 1]; e.Visible = w.Visible = k <= N && Shows(k); if (k > N) continue;
                int seats = Term(A, D, k), f = !flagged ? -1 : k == one.P ? 0 : k == one.Q ? 1 : -1, aim = f < 0 ? round == 1 && !free && k == N ? Term(rounds[1].A, rounds[1].D, rounds[1].N) : -1 : Term(one.A, one.D, k);
                e.Text = joined ? $"{seats} + {Term(A, D, N + 1 - k)} = {all}" : seats.ToString(); e.Colour = aim < 0 ? "0F172A" : aim == seats ? Count : "B45309"; e.Pixels = Math.Max(10.5, Math.Min(14, line * 0.92)); w.Pixels = Math.Min(12, e.Pixels);
                double gap = k == 1 && gripA.Visible || k == N && gripD.Visible ? 24 : f >= 0 && seats == aim ? 0.95 / px : 8, end = (joined ? all : seats) * Seat;
                e.At = Slope(end + gap * px + e.Wide / 2, Middle + (k - 1) * Pitch, 0.5); w.At = Slope(-0.18 - 9 * px, Middle + (k - 1) * Pitch, 0.3); if (fit > 0 && fit < 1) e.Visible = false;
                if (f >= 0) { must[f].Text = $"must be {aim}"; must[f].Visible = seats != aim; must[f].At = Slope(Math.Max(aim * Seat + 0.9, end + gap * px + e.Wide) + 6 * px + must[f].Wide / 2, Middle + (k - 1) * Pitch, 0.5); flags[f].At = new V3(aim * Seat + 0.04, (k - 1) * High, k - 0.7); flags[f]["Cloth"].Colour = seats == aim ? Good : Amber; }
            }
            for (int i = 0; i < 2; i++) { flags[i].Visible = flagged; if (!flagged) must[i].Visible = false; }
            gripA.At = Slope(A * Seat + 10 * px, Middle, 0.5); gripD.At = Slope(last * Seat + 10 * px, Middle + (N - 1) * Pitch, 0.5); gripN.At = Slope(1.1, N * Pitch + 0.45, 0.3);
            bool now = Solved; if (now && !was && !kept.Contains(round) && round < 2) Message = "That is right. Record it."; was = now;
        }
        bool was;

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the round first."; return null; }
            var r = rounds[round]; int off = Sum(A, D, N) - Sum(r.A, r.D, r.N);
            if (!Solved) { Message = round == 0 ? "Both rows must end at their flags before you record." : round == 1 ? $"The top row must have {Term(r.A, r.D, r.N)} seats. Now it has {Term(A, D, N)}." : $"This block has {Math.Abs(off)} seats too {(off > 0 ? "many" : "few")}."; return null; }
            if (!kept.Add(round)) { Message = "This round is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions.";
            return new Cell[] { round + 1, A, D, N, Term(A, D, N), Sum(A, D, N) };
        }

        // ---- the questions
        Action Look(string say, int toA, int toD, int toN, bool two = false, bool known = true, int[] rows = null) => () => { free = true; copy = two; open = known; only = rows; a.Set(toA); d.Set(toD); n.Set(toN); Message = say; };

        void Ask()
        {
            int ga = 3 + Random.Next(7), gd = 2 + Random.Next(3), gn = 21 + Random.Next(20); if (ga == gd) ga += 3; int gt = Term(ga, gd, gn);
            Questions.Add(general = new Question
            {
                Concept = "General term", Marks = 2, Level = 1, Ask = $"The rows of a block have `{Row(ga, ga + gd, ga + 2 * gd)}` seats. Determine a formula for `T_n`, the number of seats in row `n`.",
                Reply = InN($"T_n = {Linear(gd, ga - gd)}"),
                Slips = { new Slip { Code = "n-not-n-minus-1", Typed = () => Linear(gd, ga), Help = "Test your formula with `n = 1`. Does it give the first row? Row 1 has no added seats." }, new Slip { Code = "a-and-d-swapped", Typed = () => Linear(ga, gd - ga), Help = "`a` is the first term, and `d` is what you add each time." } },
                Working = () => new[] { $"`a = {ga}` and `d = {gd}`", $"`T_n = {ga} + (n - 1)({gd})`", $"`T_n = {Linear(gd, ga - gd)}`" },
                Show = Look("How many seats are added from row 1 to row 3? How many steps is that?", ga, gd, 3, known: false), Prove = Look($"The red part is always {ga}. In row `n` the blue part is `(n - 1)` times {gd}.", ga, gd, 8)
            });
            Questions.Add(new Question
            {
                Concept = "Which term", Marks = 2, Level = 2, Ask = $"The block goes on in the same way: `{Row(ga, ga + gd, ga + 2 * gd)}` Which row has {gt} seats?",
                Reply = Whole(gn, "the number of the row"), Follow = FollowGeneral(gt),
                Slips = { new Slip { Code = "steps-not-rows", Typed = () => (gn - 1).ToString(), Help = $"You counted the steps between the rows. Test it: how many steps are there from row 1 to row 2?" } },
                Working = () => new[] { $"`{Linear(gd, ga - gd)} = {gt}`", $"`{gd}n = {gt - ga + gd}`", $"`n = {gn}`" },
                Show = Look($"These are the first rows. Put `T_n` equal to {gt}, and solve for `n`.", ga, gd, 4, known: false)
            });
            int ta = 4 + Random.Next(6), td = 2 + Random.Next(3), p = 3 + Random.Next(2), q = 8 + Random.Next(3); if (ta == td) ta++;
            Questions.Add(new Question
            {
                Concept = "First term from two terms", Marks = 3, Level = 2, Ask = $"In another block, row {p} has {Term(ta, td, p)} seats and row {q} has {Term(ta, td, q)} seats. The number of seats grows by the same number in each row. Calculate the number of seats in row 1.",
                Reply = Whole(ta), Slips = { new Slip { Code = "gave-d", Typed = () => td.ToString(), Help = "That is `d`. Now go back from the lower row to row 1." }, new Slip { Code = "one-step-too-many", Typed = () => (ta - td).ToString(), Help = $"From row {p} back to row 1 there are {p - 1} steps, not {p}." } },
                Working = () => new[] { $"`a + {p - 1}d = {Term(ta, td, p)}` and `a + {q - 1}d = {Term(ta, td, q)}`", $"`{q - p}d = {Term(ta, td, q) - Term(ta, td, p)}`, so `d = {td}`", $"`a = {Term(ta, td, p)} - {p - 1}({td}) = {ta}`" },
                Show = Look($"Only these two rows are shown. How many steps are there from row {p} to row {q}?", ta, td, q, known: false, rows: new[] { p, q }), Prove = Look("Here are all the rows. Count row 1.", ta, td, q)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the sum of an arithmetic series", Marks = 4, Level = 2, Ask = "Prove that `S_n = n/2 [2a + (n - 1)d]`. Put the lines of the proof in the right order. Leave out the lines with a mistake.",
                Steps = new Steps
                {
                    Lines = new[] { "`S_n = a + (a + d) + ... + [a + (n - 1)d]`", "`S_n = [a + (n - 1)d] + ... + (a + d) + a`", "`2S_n = [2a + (n - 1)d] + [2a + (n - 1)d] + ... (n \"terms\")`", "`2S_n = n[2a + (n - 1)d]`", "`S_n = n/2 [2a + (n - 1)d]`" },
                    Extra = new[] { "`2S_n = 2n[2a + (n - 1)d]`", "`S_n = a + (a + d) + ... + (a + nd)`" }, Rank = new[] { 0, 0, 1, 2, 3 }
                },
                Why = "Write the sum forwards and backwards, and add. Each pair makes the same total, `2a + (n - 1)d`, and there are `n` pairs. Two blocks have twice the seats, so we divide by 2. The last term is `l = a + (n - 1)d`, so you may also write `S_n = n/2 (a + l)`.",
                Show = Look("Red and blue is the sum forwards. Yellow is the same sum backwards. What do you see in every row?", 4, 3, 7, true), Prove = Look("Two blocks make a rectangle: `n` rows with `2a + (n - 1)d` seats each.", 4, 3, 9, true)
            });
            int sa = 6 + Random.Next(5), sd = 2 + Random.Next(3), sn = 2 * (9 + Random.Next(7)), ss = Sum(sa, sd, sn);
            Questions.Add(new Question
            {
                Concept = "Sum of a series", Marks = 2, Level = 2, Ask = $"A block has {sn} rows. Row 1 has {sa} seats, the top row has {Term(sa, sd, sn)} seats, and the rows grow by the same number each time. How many seats does the block have?",
                Reply = Whole(ss), Slips = { new Slip { Code = "forgot-half", Typed = () => (2 * ss).ToString(), Help = "That is two blocks. Which part of the formula takes care of that?" }, new Slip { Code = "ends-only", Typed = () => (sa + Term(sa, sd, sn)).ToString(), Help = "That is only the first row and the last row. How many such pairs are there?" }, new Slip { Code = "last-times-n", Typed = () => (sn * Term(sa, sd, sn)).ToString(), Help = "Not every row is as long as the top row." } },
                Working = () => new[] { "You know the last term `l`, so use `S_n = n/2 (a + l)`.", $"`S_{sn} = {sn}/2 ({sa} + {Term(sa, sd, sn)})`", $"`S_{sn} = {sn / 2} * {sa + Term(sa, sd, sn)} = {ss}`", $"`S_n = n/2 [2a + (n - 1)d]` gives the same, but then you must first find `d = {sd}`." },
                Show = Look($"These are the first 6 rows and their copy. Every row has `a + l` seats. How long would the rows be with {sn} rows?", sa, sd, 6, true)
            });
            int ba = 3 + Random.Next(5), bd = 2 * (1 + Random.Next(2)), bn = 14 + Random.Next(9), bs = Sum(ba, bd, bn), rest = bd * bn + 2 * ba - bd;
            Questions.Add(new Question
            {
                Concept = "Number of terms from the sum", Marks = 3, Level = 3, Ask = $"Row 1 of a block has {ba} seats, and each next row has {bd} more. The block has {bs} seats in total. How many rows does it have?",
                Reply = Whole(bn), Slips = { new Slip { Code = "used-tn", Typed = () => new Fraction(bs - ba + bd, bd).ToString(), Help = $"{bs} is the number of all the seats, so it is `S_n` and not `T_n`." } },
                Working = () => new[] { $"`n/2 [2({ba}) + (n - 1)({bd})] = {bs}`", $"`{Exact.Poly("n", new Fraction(bd, 2), new Fraction(2 * ba - bd, 2), -bs)} = 0`", $"`n = {bn}` or `n = {new Fraction(-rest, bd)}`", $"`n` is a number of rows, so `n = {bn}`" },
                Show = Look("Each row is another term. Which formula has the total in it?", ba, bd, 5, known: false)
            });
        }

        /// <summary>The row that follows from the learner's own formula in the first question.</summary>
        Func<Reply> FollowGeneral(int seats) => () =>
        {
            if (!general.Closed || general.Got > 0) return null;
            try { var e = Expr.Read(general.Typed.Split('=').Last()); double c = e.At(_ => 0), m = e.At(_ => 1) - c, row = (seats - c) / m; return Expr.Real(row) && Math.Abs(e.At(_ => 2) - 2 * m - c) < 1e-9 && row > 0 && Math.Abs(row - Math.Round(row)) < 1e-9 ? Whole((long)Math.Round(row)) : null; } catch (MathError) { return null; }
        };
    }
}
