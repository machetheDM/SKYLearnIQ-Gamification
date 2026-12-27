using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Square cloths whose areas are whole numbers, so that their sides are surds. Cutting the cloth of 72 into 6 by 6 patches of 2 shows that
    /// √72 = 6√2. On the wall 1 unit is 1 dm (10 cm).
    /// </summary>
    public class SurdSquares : MathsActivity
    {
        /// <summary>
        /// What 0: one square cloth of area N. What 1: two square cloths of areas N and M side by side. What 2: a rectangle of area N that is √M high.
        /// What 3: one rectangle √N by √M.
        /// </summary>
        class Job { public int What, N, M; }
        const string Side = "B45309", Patch = "1D4ED8", InkN = "F87171";
        Job[] jobs; Job now; int round; bool guest, secret, ghost; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider n, m; Plane plane; Shape dark, light, motif; Outline frame, frame2, whole; Name foot, left, one, other, extra; string drawn = "";

        public override string Id => "surd-squares";
        public override string Title => "Squares of shweshwe cloth";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Cut square cloths into equal patches to see why `sqrt(72) = 6sqrt(2)`, and how surds are added and divided.";
        public override string[] Method => new[]
        {
            "A square cloth with an area of 72 has sides of exactly `sqrt(72)`. Cut each side into equal parts.",
            "Find the largest number of parts for which the area of one patch is still a whole number. Then the surd is in its simplest form.",
            "Do the same with two cloths next to each other. You can add their sides when the patches have the same size.",
            "Record each cloth, and answer the questions after three."
        };
        public override string Model => "The lines of a real cut have a width, and cloth stretches a little. Here the sides are exact. Areas are in dm² and lengths in dm (1 dm = 10 cm).";
        public override string[] DataSheet => new[] { "`sqrt(ab) = sqrt(a) * sqrt(b)`", "`sqrt(a/b) = sqrt(a)/sqrt(b)`", "`sqrt(a) * sqrt(a) = a`" };

        protected override void Build()
        {
            int[] big = { 72, 48, 50, 45, 32, 75, 98, 63, 80 }; int first = big[Random.Next(big.Length)]; int root = new[] { 2, 3 }[Random.Next(2)], p = 2, q = root == 2 ? 3 + Random.Next(2) : 3; if (first == q * q * root) q = root == 2 ? 7 - q : 4; int under = new[] { 2, 3 }[Random.Next(2)], times = under == 2 ? 3 + Random.Next(3) : 2 + Random.Next(3);
            jobs = new[] { new Job { N = first }, new Job { What = 1, N = p * p * root, M = q * q * root }, new Job { What = 2, N = under * times, M = under } }; now = jobs[0];
            Scene.Room = "AlgebraSewing"; plane = new Plane(Scene, -1, 10, -1, 10) { Axes = false, Grid = false, Numbers = false, Board = null };
            dark = Scene.Shape("1E3A8A"); light = Scene.Shape("2F55B8"); motif = Scene.Shape("F8FAFC");
            frame = plane.Line("7C2D12"); frame2 = plane.Line("7C2D12"); whole = plane.Line("DC2626"); frame.Closed = frame2.Closed = whole.Closed = true; whole.Dashed = true; whole.Pixels = 4;
            foot = plane.Name("", 0, 0, 270, Side); left = plane.Name("", 0, 0, 180, Side); one = plane.Name("", 0, 0, 90, Patch); other = plane.Name("", 0, 0, 90, Patch); extra = plane.Name("", 0, 0, 90, "DC2626"); foreach (var s in new[] { foot, left, one, other }) s.Pixels = 17;

            n = Slider("n", "Parts on each side", 1, 8, 1, 1, "", Changed); m = Slider("m", "Parts on each side, cloth 2", 1, 8, 1, 1, "", Changed); m.Visible = () => now.What == 1; n.Visible = () => now.What != 3;
            dark.Tap = light.Tap = "n";
            Button("next", "Next cloth", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the cloths", () => Go(), true).Visible = () => guest;
            Formula = Line; Read("Area", () => now.What == 1 ? $"{now.N} dm² and {now.M} dm²" : now.What == 3 ? secret ? "?" : Num(Math.Sqrt(now.N * now.M)) + " dm²" : now.N + " dm²"); Read("One patch", () => secret ? "?" : now.What == 0 ? Area(now.N, Nv) : now.What == 1 ? Area(now.N, Nv) + " and " + Area(now.M, Mv) : now.What == 2 ? $"{Num(now.N / Math.Sqrt(now.M) / Nv, 2)} by {Num(Math.Sqrt(now.M), 2)} dm" : "–");
            Table.Columns = new[] { new Column("Cloth"), new Column("Cut"), new Column("Simplest form") }; Go(); Ask();
        }

        int Nv => (int)n.Value; int Mv => (int)m.Value; static string Area(int area, int cuts) => $"{Num((double)area / (cuts * cuts), 2)} dm²"; static bool Neat(int area, int cuts) => area % (cuts * cuts) == 0;
        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
        /// <summary>Which number of cuts leaves no square number in the patch.</summary>
        static int Best(int area) => (int)Surd(area).outside;
        bool Solved => now.What == 0 ? Nv == Best(now.N) : now.What == 1 ? Nv == Best(now.N) && Mv == Best(now.M) : Nv * now.M == now.N;
        static string Times(int k, string root) => k == 1 ? root : $"{k}{root}";
        static string Split(int area, int cuts) => Neat(area, cuts) ? Patchy(cuts, area / (cuts * cuts)) : $"{cuts}sqrt({Num((double)area / (cuts * cuts), 2)})";
        static string Patchy(int k, int inside) => inside == 1 ? $"{k}" : Times(k, $"sqrt({inside})");

        string Line()
        {
            if (now.What == 3) return $"`sqrt({now.N}) * sqrt({now.M})" + (secret ? " = ?`" : $" = sqrt({now.N * now.M}) = {Root(now.N * now.M)}`");
            if (secret) return now.What == 0 ? $"`sqrt({now.N}) = ?`" : now.What == 1 ? $"`sqrt({now.N}) + sqrt({now.M}) = ?`" : $"`{now.N}/sqrt({now.M}) = ?`";
            if (now.What == 0) return Nv == 1 ? $"`sqrt({now.N})`" : Neat(now.N, Nv) ? $"`sqrt({now.N}) = sqrt(col({InkN} ; {Nv * Nv}) * {now.N / (Nv * Nv)}) = col({InkN} ; {Nv}) sqrt({now.N / (Nv * Nv)})`" : $"`sqrt({now.N}) = {Split(now.N, Nv)}`";
            // Two cloths without equal patches: only their areas can be compared.
            if (now.What == 1 && Solved && Nv + Mv == 2 && now.N != now.M) return $"`(sqrt({now.N}))^2 - (sqrt({now.M}))^2 = {now.N - now.M}`";
            if (now.What == 1) return Solved ? $"`{Split(now.N, Nv)} + {Split(now.M, Mv)} = {Patchy(Nv + Mv, now.N / (Nv * Nv))}`" : $"`sqrt({now.N}) + sqrt({now.M}) = {Split(now.N, Nv)} + {Split(now.M, Mv)}`";
            return Solved ? $"`{now.N}/sqrt({now.M}) = {Nv}sqrt({now.M})`" : $"`{now.N}/sqrt({now.M})`";
        }

        void Go()
        {
            guest = secret = ghost = false; now = jobs[round]; bool done = kept.Contains(round); n.Value = done ? now.What == 2 ? now.N / now.M : Best(now.N) : 1; m.Value = done && now.What == 1 ? Best(now.M) : 1;
            Message = done ? round == 2 ? "All three cloths are done. Go to the questions." : "This cloth is done. Press Next cloth." : now.What == 0 ? $"This cloth has an area of {now.N} dm². Cut its sides into as many parts as you can, but the area of a patch must stay a whole number." : now.What == 1 ? $"Two cloths, of {now.N} dm² and {now.M} dm². How long are they together? Cut both into the same patches, as small as possible." : $"This cloth has an area of {now.N} dm² and is `sqrt({now.M})` dm high. So its length is `{now.N}/sqrt({now.M})`. Cut it into squares.";
        }

        void Changed()
        {
            if (guest) return;
            if (now.What == 2) { double wide = now.N / Math.Sqrt(now.M) / Nv, high = Math.Sqrt(now.M); Message = Solved ? $"The patches are squares, with sides of `sqrt({now.M})`. So the length is {Nv} times `sqrt({now.M})`. Record it." : wide > high ? "The patches are wider than they are high. Cut more parts." : "The patches are too narrow. Cut fewer parts."; return; }
            if (now.What == 0)
            {
                if (!Neat(now.N, Nv)) { Message = $"`{now.N}/{Nv * Nv}` is not a whole number, so this cut does not help."; return; }
                int patch = now.N / (Nv * Nv); Message = Solved ? $"Each patch has an area of {patch}, and no square number except 1 divides {patch}. This is the simplest form. Record it." : Nv == 1 ? "One part is the whole side. Try more parts." : $"A patch has an area of {patch}. That is a whole number, but {patch} still has a square number in it. Try more parts."; return;
            }
            bool ok1 = Neat(now.N, Nv), ok2 = Neat(now.M, Mv); if (!ok1 || !ok2) { Message = $"The patches of the {(ok1 ? "second" : "first")} cloth don't have a whole number as area."; return; }
            int a = now.N / (Nv * Nv), b = now.M / (Mv * Mv); Message = Solved ? $"All the patches have the side `sqrt({a})`, so you can count them: {Nv} + {Mv}. Record it." : a == b ? "The patches are equal, but you can still cut them smaller." : $"The patches have areas of {a} and {b}. Their sides are different, so you can't count them together yet.";
        }

        protected override void Tick(double dt)
        {
            double a = Math.Sqrt(now.N), b = Math.Sqrt(now.M), high = now.What == 0 ? a : now.What == 1 ? Math.Max(a, b) : b, wide = now.What == 0 ? a : now.What == 1 ? a + b : now.What == 2 ? now.N / b : a, both = Math.Sqrt(now.N + now.M); if (ghost) { high = Math.Max(high, both); wide = Math.Max(wide, both); }
            double pad = Math.Max(wide, high) * 0.1; plane.Window(-pad * 1.6, wide + pad, -pad * 1.2, high + pad * 0.9); plane.Fill(66, 60, 14); Scene.Pitch = 4;
            string key = $"{now.What} {now.N} {now.M} {Nv} {Mv}"; if (key != drawn) { drawn = key; Make(); }
            frame.Points = Box(0, now.What == 1 ? a : wide0, now.What == 1 || now.What == 0 ? a : b); frame2.Visible = now.What == 1; frame2.Points = Box(a, a + b, b); whole.Visible = extra.Visible = ghost; whole.Points = Box(0, both, both); extra.Text = $"`sqrt({now.N + now.M})`"; extra.To(both, both); extra.Side = 0;
            left.Text = now.What == 0 || now.What == 1 ? $"`sqrt({now.N})`" : $"`sqrt({now.M})`"; left.To(0, (now.What < 2 ? a : b) / 2);
            foot.Text = now.What == 0 ? secret || Nv == 1 ? $"`sqrt({now.N})`" : $"`{Split(now.N, Nv)}`" : now.What == 1 ? secret || Nv == 1 ? $"`sqrt({now.N})`" : $"`{Split(now.N, Nv)}`" : now.What == 2 ? !secret && Solved ? $"`{Nv}sqrt({now.M})`" : $"`{now.N}/sqrt({now.M})`" : $"`sqrt({now.N})`"; foot.To((now.What == 1 ? a : wide0) / 2, 0);
            other.Visible = now.What == 1; other.Text = secret || Mv == 1 ? $"`sqrt({now.M})`" : $"`{Split(now.M, Mv)}`"; other.Colour = Side; other.Side = 270; other.To(a + b / 2, 0);
            // The area of one patch, written on the patch in the corner.
            double w = now.What == 2 ? wide0 / Nv : a / Nv, h = now.What < 2 ? a / Nv : b; one.Visible = now.What < 2 && !secret && Nv > 1; one.Middle = true; one.Text = Num((double)now.N / (Nv * Nv), 2); one.To(w / 2, h / 2); one.Pixels = 15;
        }
        double wide0 => now.What == 2 ? now.N / Math.Sqrt(now.M) : Math.Sqrt(now.N);
        static (double, double)[] Box(double x0, double x1, double y1) => new[] { (x0, 0.0), (x1, 0.0), (x1, y1), (x0, y1) };

        void Make()
        {
            var d = new List<(V3, V3)>(); var l = new List<(V3, V3)>(); var white = new List<V3>();
            void Cloth(double x0, double w, double h, int nx, int ny, int from)
            {
                double u = w / nx, v = h / ny, g = Math.Min(0.05, Math.Min(u, v) * 0.05);
                for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++)
                {
                    double x = x0 + i * u, y = j * v; ((i + j + from) % 2 == 0 ? d : l).Add((new V3(x + g, y + g, 0.02), new V3(x + u - g, y + v - g, 0.14)));
                    // A flower of small diamonds, as in printed shweshwe.
                    double cx = x + u / 2, cy = y + v / 2, s = Math.Min(u, v); void Diamond(double px, double py, double r) => white.AddRange(new[] { new V3(px - r, py, 0.012), new V3(px, py + r, 0.012), new V3(px + r, py, 0.012), new V3(px, py - r, 0.012) });
                    bool first = i == 0 && j == 0 && nx > 1; for (int k = 0; k < 8; k++) { double t = k * Math.PI / 4, r = s * (k % 2 == 0 ? 0.34 : 0.4); Diamond(cx + Math.Cos(t) * r, cy + Math.Sin(t) * r, s * (k % 2 == 0 ? 0.055 : 0.035)); } if (!first) { Diamond(cx, cy, s * 0.09); }
                }
            }
            double a = Math.Sqrt(now.N), b = Math.Sqrt(now.M);
            if (now.What == 0) Cloth(0, a, a, Nv, Nv, 0); else if (now.What == 1) { Cloth(0, a, a, Nv, Nv, 0); Cloth(a, b, b, Mv, Mv, Nv); } else if (now.What == 2) Cloth(0, wide0, b, Nv, 1, 0); else Cloth(0, a, b, 1, 1, 0);
            dark.Boxes(d); light.Boxes(l); motif.Set(white, Enumerable.Range(0, white.Count / 4).SelectMany(k => new[] { 4 * k, 4 * k + 1, 4 * k + 2, 4 * k, 4 * k + 2, 4 * k + 3 }));
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the cloths first."; return null; }
            if (kept.Contains(round)) { Message = "This cloth is recorded already."; return null; }
            if (!Solved) { Message = now.What == 2 ? "The patches must be exact squares before you record." : "Cut the sides until the patches are as small as possible, with a whole number as area."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next cloth." : "All three cloths are done. Go to the questions."; int area = now.N / (Nv * Nv);
            return now.What == 0 ? new Cell[] { $"`sqrt({now.N})`", $"{Nv} × {Nv} patches of {area}", $"`{Root(now.N)}`" } : now.What == 1 ? new Cell[] { $"`sqrt({now.N}) + sqrt({now.M})`", $"{Nv} + {Mv} sides of `sqrt({area})`", $"`{Times(Nv + Mv, $"sqrt({area})")}`" } : new Cell[] { $"`{now.N}/sqrt({now.M})`", $"{Nv} squares of {now.M}", $"`{Nv}sqrt({now.M})`" };
        }

        // ---- the questions
        Action See(string say, Job j, int cuts, int cuts2, bool hide, bool sum = false) => () => { guest = true; secret = hide; ghost = sum; now = j; n.Value = cuts; m.Value = cuts2; Message = say; };

        void Ask()
        {
            int r1 = new[] { 2, 3, 5, 6 }[Random.Next(4)], k1; do k1 = 2 + Random.Next(5); while (k1 * k1 * r1 > 160 || k1 * k1 * r1 == jobs[0].N); int n1 = k1 * k1 * r1; var j1 = new Job { N = n1 };
            Questions.Add(new Question
            {
                Concept = "Simplest form of a surd", Marks = 2, Level = 1, Uses = new[] { "n" }, Ask = $"Write `sqrt({n1})` in its simplest form.", Reply = Reply.Exact(Root(n1), true),
                Slips = { new Slip { Code = "square-outside", Typed = () => $"{k1 * k1}sqrt({r1})", Help = $"`sqrt({k1 * k1})` is not {k1 * k1}. What is the side of a square with an area of {k1 * k1}?" } },
                Working = () => new[] { $"`sqrt({n1}) = sqrt({k1 * k1} * {r1})`", $"`= sqrt({k1 * k1}) * sqrt({r1}) = {Root(n1)}`" },
                Show = See($"This cloth has an area of {n1}. Which square number divides {n1}?", j1, 1, 1, true), Prove = See($"{k1} by {k1} patches, and each has an area of {r1}.", j1, k1, 1, false)
            });

            int r2 = new[] { 2, 3 }[Random.Next(2)], a, b, c; do { a = 2 + Random.Next(4); b = 2 + Random.Next(4); c = 1 + Random.Next(3); } while (a == b || a == c || b == c || a + b - c == 0 || a + b - c == 1 || a * a * r2 == jobs[1].N && b * b * r2 == jobs[1].M || jobs[1].N == b * b * r2 && jobs[1].M == a * a * r2); int na = a * a * r2, nb = b * b * r2, nc = c * c * r2;
            Questions.Add(new Question
            {
                Concept = "Add and subtract surds", Marks = 3, Level = 2, Ask = $"Simplify `sqrt({na}) + sqrt({nb}) - sqrt({nc})` without a calculator.", Reply = Reply.Exact(Times(a + b - c, $"sqrt({r2})"), true),
                Slips = { new Slip { Code = "added-under-the-root", Typed = () => $"sqrt({na + nb - nc})", Help = "You can't add numbers under different roots. First write each surd in its simplest form." } },
                Working = () => new[] { $"`= {Root(na)} + {Root(nb)} - {Root(nc)}`", $"`= ({a} + {b} - {c})sqrt({r2})`", $"`= {Times(a + b - c, $"sqrt({r2})")}`" },
                Show = See($"These are the cloths of {na} and {nb}. Their sides lie next to each other. In which equal parts can you cut both?", new Job { What = 1, N = na, M = nb }, 1, 1, true), Prove = See($"The two sides are {a + b} times `sqrt({r2})`. Now take away {c} of them.", new Job { What = 1, N = na, M = nb }, a, b, false)
            });

            var (s1, s2) = new[] { (9, 16), (16, 9), (4, 9), (9, 4) }[Random.Next(4)]; int q1 = (int)Math.Sqrt(s1), q2 = (int)Math.Sqrt(s2);
            Questions.Add(new Question
            {
                Concept = "The root of a sum", Marks = 1, Level = 1, Ask = $"Which one is true for `sqrt({s1}) + sqrt({s2})`?", Options = new[] { $"It is {q1 + q2}, and `sqrt({s1 + s2})` is smaller than that", $"It is equal to `sqrt({s1 + s2})`", $"It is {q1 + q2}, and `sqrt({s1 + s2})` is larger than that", $"It is {q1 * q2}" },
                Why = $"The side of one square with both areas together is shorter than the two sides in a row. `sqrt(a) + sqrt(b)` is not `sqrt(a + b)`.",
                Slips = { new Slip { Option = 1, Code = "root-of-a-sum", Help = $"Work out both sides. What is `sqrt({s1})`, and what is `sqrt({s2})`?" } },
                Show = See($"The dashed square has the area {s1} + {s2}. Compare its side with the two sides in a row.", new Job { What = 1, N = s1, M = s2 }, 1, 1, true, true), Prove = See($"In patches of 1 dm² you can count: {q1} + {q2} = {q1 + q2}. That is longer than `sqrt({s1 + s2})`.", new Job { What = 1, N = s1, M = s2 }, q1, q2, false, true)
            });

            var (m1, m2) = new[] { (27, 3), (12, 3), (18, 2), (8, 2), (20, 5), (32, 2) }[Random.Next(6)]; int product = (int)Math.Round(Math.Sqrt(m1 * m2));
            Questions.Add(new Question
            {
                Concept = "Multiply surds", Marks = 2, Level = 2, Ask = $"Calculate `sqrt({m1}) * sqrt({m2})` without a calculator.", Reply = Reply.Exact(product.ToString()),
                Slips = { new Slip { Code = "forgot-the-root", Typed = () => Num(m1 * m2), Help = "That is the number under the root. One step is left." } },
                Working = () => new[] { $"`= sqrt({m1} * {m2}) = sqrt({m1 * m2})`", $"`= {product}`" },
                Show = See("The sides of this rectangle are the two surds. The answer is its area.", new Job { What = 3, N = m1, M = m2 }, 1, 1, true), Prove = See("Both sides are irrational, but the area is a whole number.", new Job { What = 3, N = m1, M = m2 }, 1, 1, false)
            });

            var (top, low) = new[] { (6, 2), (8, 2), (10, 2), (12, 3), (9, 3), (6, 3), (15, 5), (10, 5) }.Where(t => t.Item1 != jobs[2].N || t.Item2 != jobs[2].M).OrderBy(_ => Random.Next()).First(); var j5 = new Job { What = 2, N = top, M = low };
            Questions.Add(new Question
            {
                Concept = "No surd under the line", Marks = 2, Level = 2, Uses = new[] { "n" }, Ask = $"`{top}/sqrt({low}) = a sqrt({low})`, where `a` is a whole number. Determine the value of `a`.", Reply = Reply.Exact((top / low).ToString()),
                Slips = { new Slip { Code = "kept-the-top", Typed = () => top.ToString(), Help = $"Multiply above and below the line by `sqrt({low})`. What do you get below the line?" } },
                Working = () => new[] { $"`{top}/sqrt({low}) * sqrt({low})/sqrt({low}) = ({top}sqrt({low}))/{low}`", $"`= {Times(top / low, $"sqrt({low})")}`, so `a = {top / low}`" },
                Show = See($"This cloth has an area of {top} and is `sqrt({low})` high. How many squares of {low} fit in it?", j5, 1, 1, true), Prove = See($"{top / low} squares, each with the side `sqrt({low})`.", j5, top / low, 1, false)
            });

            int x, y, u, v, z; do { x = 2 + Random.Next(5); y = 2 + Random.Next(5); u = new[] { 2, 3, 5, 6, 7 }[Random.Next(5)]; v = new[] { 2, 3, 5, 7, 11 }[Random.Next(5)]; z = Math.Abs(x * x * u - y * y * v); } while (u == v || x == y || z == 0 || z > 3 || x * x * u > 200); bool firstLarger = x * x * u > y * y * v; string one_ = $"`{x}sqrt({u})`", two_ = $"`{y}sqrt({v})`";
            Questions.Add(new Question
            {
                Concept = "Compare surds", Marks = 2, Level = 3, Ask = $"Without a calculator: which is larger, {one_} or {two_}?", KeepOrder = true, Right = firstLarger ? 0 : 1, Options = new[] { $"{one_} is larger", $"{two_} is larger", "They are equal", "Nobody can say without a calculator" },
                Slips = { new Slip { Option = firstLarger ? 1 : 0, Code = "smaller-surd", Help = "Compare the areas of two squares with these sides. Square both surds." }, new Slip { Option = 3, Code = "square-to-compare", Help = "Square both surds. Then you compare whole numbers." } },
                Why = $"`({x}sqrt({u}))^2 = {x * x * u}` and `({y}sqrt({v}))^2 = {y * y * v}`. The larger square has the longer side."
            });

            // A long product: either the fractions under the roots cancel, or each pair of brackets is a difference of two squares.
            const string Long = "A long product with surds";
            if (Random.Next(2) == 0)
            {
                int s7 = 2 + Random.Next(2), t = s7 == 2 ? 4 + Random.Next(4) : 4 + Random.Next(3), end = s7 * t * t; string One(int d) => $"sqrt(1 + 1/{d})"; string Part(int d) => $"sqrt({d + 1}/{d})";
                Questions.Add(new Question
                {
                    Concept = Long, Marks = 3, Level = 4, Ask = $"Calculate `{One(s7)} * {One(s7 + 1)} * {One(s7 + 2)} * ... * {One(end - 1)}` without a calculator.", Reply = Reply.Exact(t.ToString(), true),
                    Slips = { new Slip { Code = "forgot-the-root", Typed = () => $"{t * t}", Help = "The fractions are right. What must you still do with the root?" }, new Slip { Code = "lost-the-first-number", Typed = () => $"sqrt({end})", Help = "Look at the first fraction again. Which number below a line does not cancel?" } },
                    Working = () => new[] { $"`= {Part(s7)} * {Part(s7 + 1)} * {Part(s7 + 2)} * ... * {Part(end - 1)}`", $"`= sqrt({end}/{s7})`, because all the other numbers cancel", $"`= sqrt({t * t}) = {t}`" },
                    Show = See($"First write each number under a root as one fraction. Then see what cancels. A shorter product that ends with `{Part(9 * s7 - 1)}` is `sqrt({9 * s7})/sqrt({s7})`. The cloth shows it: how many patches lie next to each other?", new Job { N = 9 * s7 }, 3, 1, true), Prove = See($"`sqrt({end})/sqrt({s7}) = {t}`: a side of `sqrt({end})` is {t} times as long as a side of `sqrt({s7})`.", new Job { N = end }, t, 1, false)
                });
            }
            else
            {
                int g, h; do { g = 5 + Random.Next(19); h = 2 + Random.Next(10); } while (g - h < 3 || Best(g) > 1 || Best(h) > 1 || Gcd(g, h) > 1); string p4 = $"root(4 ; {g})", q4 = $"root(4 ; {h})";
                Questions.Add(new Question
                {
                    Concept = Long, Marks = 3, Level = 4, Ask = $"Calculate `({p4} - {q4})({p4} + {q4})(sqrt({g}) + sqrt({h}))` without a calculator.", Reply = Reply.Exact((g - h).ToString(), true),
                    Slips = { new Slip { Code = "stopped-too-early", Typed = () => $"sqrt({g}) - sqrt({h})", Help = "That is the product of the first two brackets. Now multiply it by the last bracket." }, new Slip { Code = "sign-of-squares", Typed = () => $"{g + h}", Help = "`(a - b)(a + b)` is a difference. Which sign does the second square have?" } },
                    Working = () => new[] { $"`({p4} - {q4})({p4} + {q4}) = sqrt({g}) - sqrt({h})`", $"`(sqrt({g}) - sqrt({h}))(sqrt({g}) + sqrt({h})) = (sqrt({g}))^2 - (sqrt({h}))^2`", $"`= {g} - {h} = {g - h}`" },
                    Show = See("Don't multiply all the brackets at once. Start with the first two: `(a - b)(a + b) = a^2 - b^2`. The last bracket is the length of these two cloths together.", new Job { What = 1, N = g, M = h }, 1, 1, true), Prove = See($"The brackets give the difference of the squares of `sqrt({g})` and `sqrt({h})`. Those are the areas of the two cloths: `{g} - {h} = {g - h}`.", new Job { What = 1, N = g, M = h }, 1, 1, false)
                });
            }
        }
    }
}
