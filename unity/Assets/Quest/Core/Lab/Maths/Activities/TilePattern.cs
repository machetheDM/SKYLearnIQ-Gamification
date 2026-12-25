using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// An investigation of a quadratic pattern. Stage n of a paved pattern is made of squares of n by n tiles, strips of n tiles and
    /// single tiles, so T_n = an² + bn + c. The learner finds the formula from the differences, and then cuts the pattern into its
    /// parts to see why it is true for every n. 1 unit is one tile. The pattern lies around the origin.
    /// </summary>
    public class TilePattern : MathsActivity
    {
        const string Clay = "C97B5C", Joint = "F59E0B"; const int Last = 5;

        /// <summary>
        /// Columns go strip, square, strip, square, strip. Strips says which upright strips are there. Below and Above are rows of
        /// lying strips along the squares, and the corners are single tiles at the ends of upright strips.
        /// </summary>
        class Plan { public int Squares; public bool[] Strips; public bool Below, Above; public bool[] Low, Top; }
        static bool[] Bits(string s) => s.Select(c => c == '1').ToArray();
        static readonly Plan[] Plans =
        {
            new Plan { Squares = 1, Strips = Bits("11"), Below = true, Above = true, Low = Bits("11"), Top = Bits("11") },      // n² + 4n + 4
            new Plan { Squares = 1, Strips = Bits("11"), Above = true, Low = Bits("00"), Top = Bits("11") },                    // n² + 3n + 2
            new Plan { Squares = 2, Strips = Bits("010"), Above = true, Low = Bits("000"), Top = Bits("010") },                 // 2n² + 3n + 1
            new Plan { Squares = 2, Strips = Bits("111"), Low = Bits("000"), Top = Bits("111") },                               // 2n² + 3n + 3
            new Plan { Squares = 2, Strips = Bits("010"), Below = true, Above = true, Low = Bits("010"), Top = Bits("010") },   // 2n² + 5n + 2
            new Plan { Squares = 2, Strips = Bits("101"), Above = true, Low = Bits("101"), Top = Bits("101") },                 // 2n² + 4n + 4
            new Plan { Squares = 3, Strips = Bits("0110"), Low = Bits("0000"), Top = Bits("0110") }                             // 3n² + 2n + 2
        };

        /// <summary>A part of the pattern that stays whole: a square, a strip or a single tile.</summary>
        class Piece { public char Kind; public int Column; public bool High; public int Order; public Shape Old, New; public Sign Name; }
        Plan plan; int qa, qb, qc; readonly List<Piece> pieces = new List<Piece>();
        int stage = 1, before = 1; double grow = 1, cut; bool parts, tested, towers, open = true; int tall; string built = "";
        LabSlider guess; Shape light, dark; readonly Prop[] pallets = new Prop[Days]; readonly Sign[] days = new Sign[Days], heights = new Sign[Days]; const int Days = 9;
        Func<int, int> stock = k => 0; Question conjecture;

        public override string Id => "tile-pattern";
        public override string Title => "Investigation: a pattern of tiles";
        public override string Topic => MathsTopic.Patterns;
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Investigate how many tiles each stage of a paved pattern needs. Find a formula of the form `T_n = an^2 + bn + c`, test it, and explain why it is true for every stage.";
        public override string[] Method => new[]
        {
            "Look at stage 1, and record the number of tiles. Build the next stage. The orange tiles are new.",
            "Record stages 1 to 4. How does the number of new tiles change?",
            "Predict how many tiles stage 5 needs. Then build it, and test your prediction.",
            "Answer questions 1 and 2: find the differences, and make a conjecture. A conjecture is a formula that you think is true.",
            "Cut the pattern into its parts, and prove your conjecture in question 3."
        };
        public override string Model => "Real tiles have gaps for grout, and a paver cuts some of them. Here every tile is whole.";
        public override string[] DataSheet => new[] { "`T_n = an^2 + bn + c`", "second difference `= 2a`", "`T_2 - T_1 = 3a + b`", "`T_1 = a + b + c`" };

        int Tiles(int n) => qa * n * n + qb * n + qc;
        string Rule => Exact.Poly("n", qa, qb, qc);

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; plan = Plans[Random.Next(Plans.Length)]; int k = plan.Strips.Length, order = 0;
            void Add(char kind, int column, bool high = false) { var p = new Piece { Kind = kind, Column = column, High = high, Order = order++, Old = Scene.Shape(Clay), New = Scene.Shape(Joint), Name = Scene.Label("", 0, 0, 0) }; p.Name.Pixels = 15; pieces.Add(p); }
            for (int i = 0; i < plan.Squares; i++) Add('S', i);
            for (int i = 0; i < k; i++) if (plan.Strips[i]) Add('V', i);
            for (int i = 0; i < plan.Squares; i++) { if (plan.Below) Add('H', i); if (plan.Above) Add('H', i, true); }
            for (int i = 0; i < k; i++) { if (plan.Low[i]) Add('C', i); if (plan.Top[i]) Add('C', i, true); }
            qa = pieces.Count(p => p.Kind == 'S'); qb = pieces.Count(p => p.Kind == 'V' || p.Kind == 'H'); qc = pieces.Count(p => p.Kind == 'C');
            light = Scene.Shape("E0A184"); dark = Scene.Shape("B8644A"); for (int i = 0; i < Days; i++) { pallets[i] = Scene.Add("PatternsPallet"); days[i] = Scene.Label($"day {i + 1}", 0, 0, 0); days[i].Pixels = 12; heights[i] = Scene.Label("", 0, 0, 0); heights[i].Pixels = 14; }

            guess = Slider("guess", "My prediction for stage 5", 10, 100, 1, 10); guess.Visible = () => stage == Last - 1 && !tested && !parts && !towers;
            var next = Button("next", "", Next, true); next.Text = () => stage == Last - 1 && !tested ? "Build stage 5 and test my prediction" : $"Build stage {Math.Min(Last, stage + 1)}"; next.Visible = () => stage < Last && !towers && !parts;
            Button("first", "Go back to stage 1", () => Go(1)).Visible = () => stage > 1 && !towers && !parts;
            var cutter = Button("cut", "", () => Cut(!parts)); cutter.Text = () => parts ? "Put the pattern together again" : "Cut the pattern into its parts"; cutter.Visible = () => conjecture.Closed && !towers;
            Button("back", "Back to the pattern", () => { towers = false; Message = "This is the pattern again."; }, true).Visible = () => towers;

            Formula = () => towers || !open ? "`T_n = ?`" : cut >= 1 ? $"`T_{stage} = {Ink(InkFirst, qa)} * {stage}^2 + {Ink(InkChange, qb)} * {stage} + {Ink(InkCount, qc)} = {Tiles(stage)}`" : $"`T_{stage} = {Tiles(stage)}`";
            Read("Stage", () => towers ? "–" : $"`n = {stage}`"); Read("New tiles", () => towers || stage == 1 ? "–" : (Tiles(stage) - Tiles(stage - 1)).ToString());
            Table.Columns = new[] { new Column("Stage `n`", "", 0), new Column("Tiles `T_n`", "", 0), new Column("New tiles", "", 0) }; Table.Needed = 4;
            Message = "This is stage 1. Count its tiles. Is the number under the scene right? Then record it."; Ask();
        }

        void Next()
        {
            if (stage >= Last) return;
            if (stage == Last - 1 && !tested) { tested = true; int off = (int)guess.Value - Tiles(Last); Go(Last); Message = off == 0 ? $"Your prediction was right: stage 5 needs {Tiles(Last)} tiles. Record it, and go to the questions." : $"You predicted {Quest.Text.Num(guess.Value)}, and stage 5 needs {Tiles(Last)}. Look at the new tiles: by how much do they grow each time? Record it, and go to the questions."; return; }
            Go(stage + 1); int now = stage; Message = now == Last - 1 ? "Record stage 4. Then predict stage 5 before you build it." : Table.Rows.Any(r => r[0].Number == now) ? "The orange tiles are new." : "The orange tiles are new. Record this stage.";
        }
        void Go(int to) { before = to > stage ? stage : to; stage = to; grow = before == to ? 1 : 0; parts = false; if (to == 1) Message = "This is stage 1."; }
        void Cut(bool on) { parts = on; grow = 1; Message = on ? "Red: squares of `n` by `n`. Blue: strips of `n`. Green: single tiles. Which of these grow when `n` grows?" : "This is the whole pattern again."; }

        // ---- where the pieces lie. All the places are of the near left corner of a piece.
        double Wide(int n) => plan.Squares * n + plan.Strips.Count(s => s);
        bool Under => plan.Below || plan.Low.Any(x => x); bool Over => plan.Above || plan.Top.Any(x => x);
        double Long(int n) => n + (Under ? 1 : 0) + (Over ? 1 : 0);
        static (int x, int z) Size(Piece p, int n) => p.Kind == 'S' ? (n, n) : p.Kind == 'V' ? (1, n) : p.Kind == 'H' ? (n, 1) : (1, 1);
        (double x, double z) Corner(Piece p, int n)
        {
            double x = -Wide(n) / 2, z = -Long(n) / 2 + (Under ? 1 : 0); bool strip = p.Kind == 'V' || p.Kind == 'C';
            for (int i = 0; i < (strip ? p.Column : p.Column + 1); i++) { if (plan.Strips[i]) x++; if (strip || i < p.Column) x += n; }
            return (x, p.Kind == 'S' || p.Kind == 'V' ? z : p.High ? z + n : z - 1);
        }
        V3 Together(Piece p, int n) { var (x, z) = Corner(p, n); var (w, l) = Size(p, n); return new V3(x + w / 2.0, 0, z + l / 2.0); }

        /// <summary>The middle of each piece when the pattern is cut up: the squares, then the strips, and then the single tiles.</summary>
        V3 Sorted(Piece p, int n, out double width)
        {
            double squares = qa * (n + 0.7), strips = qb * 1.5, single = 1; width = squares + 0.5 + strips + 0.5 + single; double left = -width / 2;
            int i = pieces.Where(q => (q.Kind == 'S' ? 0 : q.Kind == 'C' ? 2 : 1) == (p.Kind == 'S' ? 0 : p.Kind == 'C' ? 2 : 1)).ToList().IndexOf(p);
            if (p.Kind == 'S') return new V3(left + i * (n + 0.7) + n / 2.0, 0, 0);
            if (p.Kind != 'C') return new V3(left + squares + 0.5 + i * 1.5 + 0.5, 0, 0);
            return new V3(left + squares + 0.5 + strips + 0.5 + 0.5, 0, -n / 2.0 + 0.5 + i * 1.3);
        }

        void Lay()
        {
            string key = $"{stage} {before}"; if (key == built) return; built = key;
            foreach (var p in pieces)
            {
                PatternsMesh old = new PatternsMesh(), add = new PatternsMesh(); var (w, l) = Size(p, stage); var (w0, l0) = Size(p, before);
                for (int i = 0; i < w; i++) for (int j = 0; j < l; j++) (i < w0 && j < l0 ? old : add).Tile(new V3(i + 0.5 - w / 2.0, 0.12, j + 0.5 - l / 2.0), new V3(0.94, 0.24, 0.94), 0.07);
                old.Into(p.Old); add.Into(p.New);
            }
        }

        protected override void Tick(double dt)
        {
            Lay(); grow = Math.Min(1, grow + dt / 1.3); cut = Math.Min(1, Math.Max(0, cut + (parts ? dt : -dt) / 1.5)); if (dt <= 0) cut = parts ? 1 : 0;
            double t = Smooth(cut), slide = Smooth(grow / 0.55), drop = Smooth((grow - 0.4) / 0.6), sorted = 0;
            foreach (var p in pieces)
            {
                var (w, l) = Size(p, stage); var (w0, l0) = Size(p, before); V3 at = Together(p, stage), sort = Sorted(p, stage, out sorted); var place = V3.Lerp(at, sort, t) + V3.Up * (Math.Sin(Math.PI * t) * (0.6 + p.Order * 0.25));
                double turn = p.Kind == 'H' ? 90 * t : 0; var (ox, oz) = Corner(p, before); var (nx, nz) = Corner(p, stage);
                p.Old.At = place + new V3(ox - nx, 0, oz - nz) * (1 - slide); p.New.At = place + V3.Up * (4 * (1 - drop)); p.Old.Turn = p.New.Turn = new V3(0, turn, 0);
                p.Old.Visible = !towers; p.New.Visible = !towers && grow > 0.4;
                string own = p.Kind == 'S' ? "E05A4E" : p.Kind == 'C' ? "10B981" : "3B82F6"; p.Old.Colour = Mix(Clay, own, t); p.New.Colour = Mix(Joint, own, t);
                p.Name.Visible = !towers && cut >= 1; p.Name.Pixels = p.Kind == 'C' ? Math.Max(9.5, Math.Min(15, 0.6 / Scene.Pixel)) : 15; p.Name.Text = p.Kind == 'S' ? $"`{stage}^2`" : p.Kind == 'C' ? "`1`" : $"`{stage}`"; p.Name.Colour = p.Kind == 'S' ? First : p.Kind == 'C' ? Count : Change; p.Name.At = place + V3.Up * 0.5;
            }
            BuildTowers();
            if (towers) { Frame(Scene, new V3(0, tallest / 2, 0), tall * 2.1, tallest + 2.4, 0, 14, 76, 72); Scene.LowPitch = 4; }
            else { double wide = Math.Max(6.5, t > 0.02 ? sorted : Wide(stage)), deep = Math.Max(4.5, t > 0.02 ? Math.Max(stage, qc * 1.3) : Long(stage)); Frame(Scene, new V3(0, 0, t > 0.02 ? Math.Max(0, (qc * 1.3 - stage) / 2) * t : 0), wide + 0.8, deep * 0.85 + 0.8, 0, 56, 72, 68); Scene.LowPitch = 12; }
            Scene.HighPitch = 90;
        }

        // ---- the second scene: piles of tiles, one for each day
        string piled = ""; double tallest = 4; const double Thick = 0.09;
        void BuildTowers()
        {
            light.Visible = dark.Visible = towers; for (int i = 0; i < Days; i++) pallets[i].Visible = days[i].Visible = heights[i].Visible = towers && i < tall; if (!towers) return;
            string key = tall + " " + stock(1) + " " + stock(2); if (key != piled)
            {
                piled = key; PatternsMesh a = new PatternsMesh(), b = new PatternsMesh(); tallest = Enumerable.Range(1, tall).Max(k => stock(k)) * Thick;
                for (int i = 0; i < tall; i++) for (int k = 0; k < stock(i + 1); k += 5) { int here = Math.Min(5, stock(i + 1) - k); (k / 5 % 2 == 0 ? a : b).Box(new V3((i - (tall - 1) / 2.0) * 2.1, 0.3 + (k + here / 2.0) * Thick, 0), new V3(1.2, here * Thick - 0.012, 1.2)); }
                a.Into(light); b.Into(dark);
            }
            for (int i = 0; i < tall; i++) { double x = (i - (tall - 1) / 2.0) * 2.1; pallets[i].At = new V3(x, 0, 0); days[i].At = new V3(x, -0.02, -1.2); days[i].Text = tall > 4 && Scene.ScreenWide < 480 ? (i + 1).ToString() : $"day {i + 1}"; heights[i].Text = stock(i + 1).ToString(); heights[i].At = new V3(x, 0.3 + stock(i + 1) * Thick + 11 * Scene.Pixel, 0); }
        }

        protected override Cell[] Measure()
        {
            if (towers || parts) { Message = "Go back to the whole pattern first."; return null; }
            if (Table.Rows.Any(r => r[0].Number == stage)) { Message = "This stage is recorded already."; return null; }
            Message = stage == 1 ? "Recorded. Build stage 2." : stage < Last - 1 ? "Recorded. Build the next stage." : stage == Last - 1 ? "Recorded. Now predict: how many tiles will stage 5 need? Set the slider, and then build it." : "Recorded. Go to the questions.";
            return new Cell[] { stage, Tiles(stage), stage == 1 ? (Cell)"–" : Tiles(stage) - Tiles(stage - 1) };
        }

        // ---- the questions
        Action Look(string say, int toStage = 4, bool sorted = false) => () => { towers = false; stage = toStage; before = Math.Max(1, toStage - 1); grow = 1; parts = sorted; Message = say; };
        Action Piles(string say, int count, Func<int, int> of) => () => { towers = true; parts = false; tall = count; stock = of; Message = say; };

        void Ask()
        {
            int D(int k) => Tiles(k + 1) - Tiles(k); string[] Near(int v) => new[] { v.ToString(), (v + 2).ToString(), (v - 1).ToString() };
            Questions.Add(new Question
            {
                Concept = "First and second differences", Marks = 2, Level = 1, Ask = "Use your table. Complete the differences of the pattern.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Difference", "Value" }, Rows = new[] { "`T_2 - T_1` | [0]", "`T_3 - T_2` | [1]", "`T_4 - T_3` | [2]", "second difference | [3]" },
                    All = new[] { new Gap(Near(D(1))), new Gap(Near(D(2))), new Gap(Near(D(3))), new Gap((2 * qa).ToString(), qa.ToString(), (4 * qa).ToString()) { Help = "Subtract the first differences from each other. The answer must be the same each time." } }
                },
                Why = "The first differences are the numbers of new tiles. They grow by the same number each time. When the second difference is constant, the pattern is quadratic.",
                Show = Look("The orange tiles of this stage are one of the first differences.", 3)
            });
            for (int i = 0; i < 3; i++) Questions[0].Gaps.All[i].Help = "Subtract the number of tiles in the stage before.";
            int wrongA = 2 * qa, wrongB = D(1) - 3 * wrongA, wrongC = Tiles(1) - wrongA - wrongB;
            Questions.Add(conjecture = new Question
            {
                Concept = "Conjecture: the general term", Marks = 4, Level = 2, Ask = "Make a conjecture. Determine a formula for `T_n`, the number of tiles in stage `n`, in the form `T_n = an^2 + bn + c`.",
                Reply = InN($"T_n = {Rule}"),
                Slips = { new Slip { Code = "a-not-halved", Typed = () => Exact.Poly("n", wrongA, wrongB, wrongC), Help = "The second difference is `2a`. What is `a`?" }, new Slip { Code = "c-is-first-term", Typed = () => Exact.Poly("n", qa, qb, Tiles(1)), Help = "`T_1` is `a + b + c`, not only `c`." } },
                Working = () => new[] { $"`2a = {2 * qa}`, so `a = {qa}`", $"`3a + b = {D(1)}`, so `b = {qb}`", $"`a + b + c = {Tiles(1)}`, so `c = {qc}`", $"`T_n = {Rule}`" },
                Show = Look("Find `a` from the second difference. Then find `b` and `c` from the first two stages.", 2)
            });
            string A(int v) => v == 1 ? "n^2" : v + "n^2"; string B(int v) => v == 1 ? "n" : v + "n";
            Questions.Add(new Question
            {
                Concept = "Proof from the picture", Marks = 3, Level = 3, Ask = "A formula that fits five stages could still be wrong for stage 100. Cut the pattern into its parts, and complete the proof for stage `n`. Do question 2 first.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part of stage `n`", "Tiles" }, Rows = new[] { "all the squares | [0]", "all the strips | [1]", "all the single tiles | [2]", "Why is the total right for every `n`? | [3]" },
                    All = new[]
                    {
                        new Gap($"`{A(qa)}`", $"`{A(qa + 1)}`", $"`{B(2 * qa)}`") { Help = "Count the red squares. How many tiles are in one square with sides of `n` tiles?" }, new Gap($"`{B(qb)}`", $"`{B(qb + 1)}`", $"`n^{Math.Max(3, qb)}`") { Help = "Count the blue strips. Each has `n` tiles." },
                        new Gap($"`{qc}`", $"`{B(qc)}`", $"`{qc + 1}`") { Help = "Do the green tiles become more when `n` grows?" },
                        new Gap("each stage is built from the same parts", "it worked for stages 1 to 5", "the numbers become larger each time") { Help = "Testing some stages is not a proof. What do all the stages have in common?" }
                    }
                },
                Why = $"Every stage has {qa} {(qa == 1 ? "square" : "squares")} of `n` by `n`, {qb} strips of `n`, and {qc} single {(qc == 1 ? "tile" : "tiles")}. So `T_n = {Rule}` for every `n`, and not only for the stages that we counted.",
                Show = () => { if (conjecture.Closed) Look("The pattern is cut into squares, strips and single tiles.", 4, true)(); else Look("First make your conjecture in question 2. Then the pattern can be cut.")(); },
                Prove = Look("The same parts in stage 5: only the sides of the squares and strips grew.", 5, true)
            });
            int N = 9 + Random.Next(9); var other = new Fraction(-qb, qa) - N;
            Questions.Add(new Question
            {
                Concept = "Which stage", Marks = 3, Level = 2, Ask = $"A paver has {Tiles(N)} tiles. She wants to use all of them for one stage of this pattern. Which stage can she build?",
                Reply = Whole(N, "the number of the stage"), Follow = FollowStage(Tiles(N)), Slips = { new Slip { Code = "negative-stage", Typed = () => other.ToString(), Help = "That is a root of the equation, but `n` counts the stages. Which root can be a stage?" } },
                Working = () => new[] { $"`{Rule} = {Tiles(N)}`", $"`{Exact.Poly("n", qa, qb, qc - Tiles(N))} = 0`", $"`n = {N}` or `n = {other}`", $"`n` must be a natural number, so `n = {N}`" },
                Show = Look("Which equation says that a stage has this many tiles?")
            });
            int F = 20 + Random.Next(20);
            Questions.Add(new Question
            {
                Concept = "First differences are arithmetic", Marks = 2, Level = 3, Ask = $"Stage {F} is finished. How many new tiles are needed to make stage {F + 1} from it?",
                Reply = Whole(Tiles(F + 1) - Tiles(F)), Follow = FollowNew(F),
                Slips = { new Slip { Code = "whole-stage", Typed = () => Tiles(F + 1).ToString(), Help = $"That is the whole of stage {F + 1}. The tiles of stage {F} are there already." }, new Slip { Code = "one-difference-late", Typed = () => (Tiles(F + 2) - Tiles(F + 1)).ToString(), Help = $"That is the step from stage {F + 1} to stage {F + 2}." } },
                Working = () => new[] { $"First differences: `{Row(D(1), D(2), D(3))}`, an arithmetic sequence with `a = {D(1)}` and `d = {2 * qa}`", $"Difference {F}: `{D(1)} + ({F} - 1)({2 * qa}) = {Tiles(F + 1) - Tiles(F)}`", $"Or: `T_{F + 1} - T_{F} = {Tiles(F + 1)} - {Tiles(F)} = {Tiles(F + 1) - Tiles(F)}`" },
                Show = Look("The orange tiles changed stage 3 into stage 4. How do the numbers of orange tiles grow?")
            });
            int day = 4 + Random.Next(3), least = 6 + Random.Next(12); int Left(int k) => (k - day) * (k - day) + least;
            Questions.Add(new Question
            {
                Concept = "Smallest term", Marks = 2, Level = 3, Ask = $"The number of tiles in a store at the end of day `n` is `T_n = {Exact.Poly("n", 1, -2 * day, day * day + least)}`. What is the smallest number of tiles that the store had?",
                Reply = Whole(least), Slips = { new Slip { Code = "gave-n", Typed = () => (day == least ? 0 : day).ToString(), Help = "That is the day. How many tiles were there on that day?" }, new Slip { Code = "used-c", Typed = () => (day * day + least).ToString(), Help = "That is `T_n` for `n = 0`. Find the turning point." } },
                Working = () => new[] { $"`n = -b/(2a) = {2 * day}/2 = {day}`", $"`T_{day} = {day}^2 - {2 * day}({day}) + {day * day + least} = {least}`" },
                Show = Piles("These are the piles of the first three days. The number falls and later rises again. When is it smallest?", 3, Left), Prove = Piles($"The pile is lowest on day {day}. After that it grows again.", Days, Left)
            });
        }

        /// <summary>What the learner's own formula in question 2 gives, when it was wrong.</summary>
        Expr Mine() { if (!conjecture.Closed || conjecture.Got > 0) return null; try { return Expr.Read(conjecture.Typed.Split('=').Last()); } catch (MathError) { return null; } }
        Func<Reply> FollowNew(int from) => () => { var e = Mine(); if (e == null) return null; double v = e.At(_ => from + 1) - e.At(_ => from); return Expr.Real(v) && v > 0 && v == Math.Round(v) ? Whole((long)v) : null; };
        Func<Reply> FollowStage(int tiles) => () => { var e = Mine(); if (e == null) return null; for (int k = 1; k < 200; k++) if (e.At(_ => k) == tiles) return Whole(k); return null; };
    }
}
