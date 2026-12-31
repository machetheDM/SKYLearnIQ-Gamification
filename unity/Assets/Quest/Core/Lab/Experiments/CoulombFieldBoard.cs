using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, electrostatics: the Coulomb and field board. Electrostatics is about a fifth of the written marks of Paper 1 in the
    /// November papers of 2022 to 2025, and most of those marks are one calculation: the net force on a charge, or the net field at a
    /// point, because of two other charges, in a line or at a right angle (see docs/physical-sciences-grade-11-plan.md). The memos
    /// mark it the same way every time: the direction of each force or field, its size from Coulomb's law or E = kQ/r², then the two
    /// added as vectors. The board makes the learner take those steps one at a time. Each step is a choice, and each wrong choice is a
    /// slip that the papers' examiners report, such as a distance that is not squared or not changed from cm into m. The board draws
    /// each arrow as its step is done, so that the vector sum can be seen.
    /// </summary>
    public class CoulombFieldBoard : Experiment, IGrade11
    {
        public const double K = 9e9;
        public static readonly string[] Kinds = { "Force: three charges in a line", "Force: at a right angle", "Field: a point in a line", "Field: at a right angle" };
        public static readonly string[] Ways = { "Add: they point the same way", "Subtract: they point in opposite ways", "Pythagoras: they are at right angles" };

        /// <summary>A charge on the board. Q is in µC or nC, as the problem gives it; At is where it is drawn.</summary>
        public class Body { public string Name; public double Q; public double X, Y; public V3 At; }

        /// <summary>One step: what to choose, the choices, the right one, the help for each other one and the line of working.</summary>
        public class Move { public string Ask; public string[] Options; public int Right; public string[] Help; public string Line; public int Source = -1; public bool Size, Net; }

        public class Problem
        {
            public int Kind; public string Story, Unit, Prefix; public bool Field, Square, Cm;
            public Body Target; public Body[] Sources; public double[] Size; public V3[] Way; public double Net; public V3 NetWay; public string NetWords;
            public List<Move> Steps = new List<Move>();
        }

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign story, result; readonly Sign[] log = new Sign[6];
        readonly List<Sign> names = new List<Sign>(); readonly List<Shape> dots = new List<Shape>(); readonly List<Shape> lines = new List<Shape>();
        AtpForcesArrow one, two, net; LabChoice kind, pick;

        public override string Id => "coulomb-field-board";
        public override string Title => "The Coulomb and field board: one force at a time";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the net electrostatic force on a charge, or the net electric field at a point, because of two other charges, in a line or at a right angle. Take the steps that the memos mark: the direction of each part, its size, and then the vector sum.";
        public override string[] Method => new[]
        {
            "Choose a kind of problem. Read the charges and the distances on the board.",
            "For each of the two charges, choose which way its force or field points, then choose its size. The board draws its arrow.",
            "Choose how to add the two arrows: in a line, add or subtract them; at a right angle, use Pythagoras.",
            "Choose the direction of the net force or field. The answer shows, with every line of working."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The charges, the distances and how they are placed"), ("Dependent", "The net force or the net field"), ("Controlled", "The charges act as point charges in air") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is calculation only." };
        public override string Model => "Every charge acts as a point charge, and only the two charges on the board act on the target. The arrows are drawn to scale with one another.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = kQ/r²", "E = F/q", "k = 9,0 × 10⁹ N·m²·C⁻²", "1 µC = 10⁻⁶ C, 1 nC = 10⁻⁹ C" };

        public Problem Now => now; public int Done => done; public bool Solved => now != null && done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.4, 0.3);
            result = board.Words("", 0, -0.5, 0.32, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, -1.0 - 0.4 * i, 0.25, "0F172A");
            one = new AtpForcesArrow(Scene, "", "EA580C", "9A3412", 0.07, 0.28); two = new AtpForcesArrow(Scene, "", "7C3AED", "5B21B6", 0.07, 0.28);
            net = new AtpForcesArrow(Scene, "", "059669", "065F46", 0.1, 0.3);

            kind = Choice("kind", "Kind of problem", Kinds, New);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Kind"), new Column("Answer"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        // ── Numbers ──────────────────────────────────────────────────────────────────────

        static string Sci(double v)
        {
            int e = (int)Math.Floor(Math.Log10(Math.Abs(v))); double m = v / Math.Pow(10, e);
            if (Math.Round(m, 2) >= 10) { m /= 10; e++; }
            const string sup = "⁰¹²³⁴⁵⁶⁷⁸⁹"; string p = string.Concat(Math.Abs(e).ToString().Select(ch => sup[ch - '0']));
            return $"{Num(m, 2)} × 10{(e < 0 ? "⁻" : "")}{p}";
        }

        /// <summary>A size with three significant figures, in powers of ten when it is very large or very small.</summary>
        public static string Size(double v)
        {
            double a = Math.Abs(v); if (a == 0) return "0";
            if (a >= 1e4 || a < 0.01) return Sci(v);
            int places = a >= 100 ? 0 : a >= 10 ? 1 : a >= 1 ? 2 : 3; return Num(v, places);
        }

        static string Charge(double q, string prefix) => (q > 0 ? "+" : "−") + Num(Math.Abs(q), 1) + " " + prefix;
        static string Power(string prefix) => prefix == "µC" ? "10⁻⁶" : "10⁻⁹";
        static double Of(string prefix) => prefix == "µC" ? 1e-6 : 1e-9;
        static string Metres(Problem p, double r) => p.Cm ? Num(r * 100, 0) + " cm" : Num(r, 2) + " m";

        // ── Problems ─────────────────────────────────────────────────────────────────────

        public void New()
        {
            done = 0; wrong = 0; Problem p = null;
            for (int tries = 0; p == null && tries < 200; tries++) p = Make(kind.Index);
            now = p; Draw(); Begin();
        }

        /// <summary>A problem of a kind with its steps, or null when its numbers come out awkward and another one should be drawn.</summary>
        Problem Make(int k)
        {
            var p = new Problem { Kind = k, Field = k >= 2, Cm = Random.Next(2) == 0 };
            p.Prefix = p.Field && Random.Next(2) == 0 ? "nC" : "µC"; p.Unit = p.Field ? "N·C⁻¹" : "N";
            double Q() => (Random.Next(2) == 0 ? 1 : -1) * Random.Next(1, 9);
            double D() => 0.05 * Random.Next(2, 9);
            bool line = k == 0 || k == 2;
            if (k == 0)
            {
                double d1 = D(), d2 = D(); var all = new[] { new Body { Name = "A", Q = Q(), X = 0 }, new Body { Name = "B", Q = Q(), X = d1 }, new Body { Name = "C", Q = Q(), X = d1 + d2 } };
                int t = Random.Next(10) < 7 ? 1 : Random.Next(2) * 2; p.Target = all[t]; p.Sources = all.Where((b, i) => i != t).ToArray();
            }
            else if (k == 2)
            {
                double d = 0.05 * Random.Next(6, 13); var q1 = new Body { Name = "Q₁", Q = Q(), X = 0 }; var q2 = new Body { Name = "Q₂", Q = Q(), X = d };
                double x = Random.Next(10) < 7 ? 0.05 * Random.Next(1, (int)Math.Round(d / 0.05)) : d + 0.05 * Random.Next(2, 6);
                p.Target = new Body { Name = "P", X = x }; p.Sources = new[] { q1, q2 };
            }
            else
            {
                double a = D(), b = D(); string t = k == 1 ? "T" : "P";
                p.Target = new Body { Name = t, Q = k == 1 ? Q() : 0, X = 0, Y = 0 };
                p.Sources = new[] { new Body { Name = k == 1 ? "P" : "Q₁", Q = Q(), X = 0, Y = a }, new Body { Name = k == 1 ? "S" : "Q₂", Q = Q(), X = b, Y = 0 } };
            }

            // sizes and directions, in the real numbers
            p.Size = new double[2]; p.Way = new V3[2]; var sum = V3.Zero;
            for (int i = 0; i < 2; i++)
            {
                var s = p.Sources[i]; double r = R(p, s); if (r < 0.04) return null;
                p.Size[i] = p.Field ? K * Math.Abs(s.Q) * Of(p.Prefix) / (r * r) : K * Math.Abs(s.Q * p.Target.Q) * 1e-12 / (r * r);
                var away = new V3(p.Target.X - s.X, p.Target.Y - s.Y, 0).Unit;
                bool outward = p.Field ? s.Q > 0 : s.Q * p.Target.Q > 0; p.Way[i] = outward ? away : away * -1;
                sum += p.Way[i] * p.Size[i];
            }
            double big = Math.Max(p.Size[0], p.Size[1]), small = Math.Min(p.Size[0], p.Size[1]);
            if (small / big < 0.2 || line && Math.Abs(sum.Length - big) < 0.01 * big) return null;
            if (line && Math.Abs(p.Size[0] - p.Size[1]) < 0.15 * big) return null;   // a net close to zero is no good to learn from
            p.Net = sum.Length; p.NetWay = sum.Unit;

            // the story
            string Set(Body b) => $"{b.Name} ({Charge(b.Q, p.Prefix)})";
            var inLine = p.Sources.Concat(new[] { p.Target }).OrderBy(b => b.X).ToArray();
            if (k == 0) p.Story = $"Point charges {Set(inLine[0])}, {Set(inLine[1])} and {Set(inLine[2])} lie in a line. Find the net force on {p.Target.Name}.";
            else if (k == 1) p.Story = $"{Set(p.Sources[0])} is north of {Set(p.Target)}, and {Set(p.Sources[1])} is east of it. Find the net force on {p.Target.Name}.";
            else if (k == 2) p.Story = $"{Set(p.Sources[0])} and {Set(p.Sources[1])} are fixed in a line. Find the net electric field at point P.";
            else p.Story = $"{Set(p.Sources[0])} is north of point P, and {Set(p.Sources[1])} is east of it. Find the net electric field at P.";

            // the steps the memo marks
            string what = p.Field ? "field" : "force", sym = p.Field ? "E" : "F";
            for (int i = 0; i < 2; i++)
            {
                var s = p.Sources[i]; double r = R(p, s); string by = $"{sym}({s.Name})";
                bool toward = V3.Dot(p.Way[i], new V3(s.X - p.Target.X, s.Y - p.Target.Y, 0)) > 0;
                string why = p.Field ? (s.Q > 0 ? $"{s.Name} is positive, so its field points away from it." : $"{s.Name} is negative, so its field points towards it.")
                                     : (s.Q * p.Target.Q > 0 ? $"{s.Name} and {p.Target.Name} have the same sign, so they repel." : $"{s.Name} and {p.Target.Name} have opposite signs, so they attract.");
                var dir = new Move
                {
                    Source = i, Ask = $"Which way does the {what} of {s.Name} on {p.Target.Name} point?",
                    Options = new[] { $"Towards {s.Name}", $"Away from {s.Name}" }, Right = toward ? 0 : 1,
                    Line = $"{by}: {Words(p, p.Way[i])}. {why}"
                };
                dir.Help = new[] { "", "" }; dir.Help[1 - dir.Right] = p.Field
                    ? "The field at a point is the force that a positive test charge would feel there. It points away from a positive charge and towards a negative one."
                    : $"Look at the signs of {s.Name} and {p.Target.Name}. Like charges repel, and unlike charges attract.";
                p.Steps.Add(dir);

                // the size, with the slips the examiners report
                double q = Math.Abs(s.Q) * Of(p.Prefix), qt = Math.Abs(p.Target.Q) * Of(p.Prefix), other = R(p, p.Sources[1 - i]);
                double right = p.Size[i];
                var choices = new List<(double v, string help)> { (right, "") };
                void Add(double v, string help) { if (v > 0 && !double.IsInfinity(v) && choices.All(c => Math.Abs(c.v - v) > 0.05 * Math.Max(c.v, v))) choices.Add((v, help)); }
                Add(right * r, "Coulomb's law has r²: square the distance.");
                if (p.Cm) Add(right * 1e-4, $"Change cm into m before you square: {Num(r * 100, 0)} cm = {Num(r, 2)} m.");
                Add(right * r * r / (other * other), $"Use the distance between {s.Name} and {p.Target.Name}, not the distance to the other charge.");
                if (!p.Field) Add(K * q / (r * r), "A force between two charges needs both of them: F = kQ₁Q₂/r².");
                else Add(right * Math.Abs(p.Sources[1 - i].Q) * Of(p.Prefix), $"The field of {s.Name} needs only its own charge: E = kQ/r².");
                Add(right / Of(p.Prefix), $"Change {p.Prefix} into C: 1 {p.Prefix} = {Power(p.Prefix)} C.");
                choices = choices.Take(4).ToList(); var order = Enumerable.Range(0, choices.Count).OrderBy(_ => Random.Next()).ToList();
                string sub = p.Field ? $"kQ/r² = 9 × 10⁹ × {Num(Math.Abs(s.Q), 1)} × {Power(p.Prefix)} / {Num(r, 2)}²"
                                     : $"kQ₁Q₂/r² = 9 × 10⁹ × {Num(Math.Abs(s.Q), 1)} × {Power(p.Prefix)} × {Num(Math.Abs(p.Target.Q), 1)} × {Power(p.Prefix)} / {Num(r, 2)}²";
                p.Steps.Add(new Move
                {
                    Source = i, Size = true, Ask = $"How big is the {what} of {s.Name}? The distance is {Metres(p, r)}.",
                    Options = order.Select(j => Size(choices[j].v) + " " + p.Unit).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => choices[j].help).ToArray(),
                    Line = $"{by} = {sub} = {Size(right)} {p.Unit}"
                });
            }

            // the vector sum
            int way = !line ? 2 : V3.Dot(p.Way[0], p.Way[1]) > 0 ? 0 : 1;
            var add = new Move { Ask = $"How do the two {what}s add up?", Options = Ways, Right = way, Help = new string[3] };
            for (int j = 0; j < 3; j++) add.Help[j] = j == way ? "" : !line ? $"The two {what}s are at right angles, so use Pythagoras: {sym}² = {sym}₁² + {sym}₂²." : j == 2 ? $"The two {what}s act along one line. Choose one direction as positive and add them with their signs." : way == 0 ? $"Both {what}s point {Words(p, p.Way[0])}, so add them." : $"The {what}s point in opposite directions, so one takes away from the other.";
            if (line)
            {
                double s0 = p.Way[0].X > 0 ? p.Size[0] : -p.Size[0], s1 = p.Way[1].X > 0 ? p.Size[1] : -p.Size[1];
                string Signed(double v) => (v > 0 ? "+" : "−") + Size(Math.Abs(v));
                add.Line = $"Take right as positive: {sym}(net) = ({Signed(s0)}) + ({Signed(s1)}) = {Signed(s0 + s1)} {p.Unit}";
            }
            else
            {
                string Sq(double v) { var t = Size(v); return t.Contains("×") ? $"({t})²" : t + "²"; }
                add.Line = $"{sym}(net) = √({Sq(p.Size[0])} + {Sq(p.Size[1])}) = {Size(p.Net)} {p.Unit}";
            }
            p.Steps.Add(add);

            if (line)
            {
                p.NetWords = Words(p, p.NetWay);
                var end = new Move { Net = true, Ask = $"Which way does the net {what} point?", Options = new[] { "To the left", "To the right" }, Right = p.NetWay.X > 0 ? 1 : 0, Help = new string[2] };
                end.Help[1 - end.Right] = $"The bigger {what} decides the direction. Which arrow is longer?";
                end.Line = $"{sym}(net) = {Size(p.Net)} {p.Unit} {p.NetWords}";
                p.Steps.Add(end);
            }
            else
            {
                string ns = p.NetWay.Y > 0 ? "north" : "south", ew = p.NetWay.X > 0 ? "east" : "west";
                double angle = Math.Atan(Math.Abs(p.NetWay.X / p.NetWay.Y)) * 180 / Math.PI;
                p.NetWords = $"at {Num(angle, 1)}° {ew} of {ns}";
                var opts = new[] { "North-east", "North-west", "South-east", "South-west" };
                var end = new Move { Net = true, Ask = $"In which quarter does the net {what} point?", Options = opts, Right = Array.IndexOf(opts, char.ToUpper(ns[0]) + ns.Substring(1) + "-" + ew), Help = new string[4] };
                for (int j = 0; j < 4; j++) end.Help[j] = j == end.Right ? "" : $"One part points {Words(p, p.Way[0])} and the other points {Words(p, p.Way[1])}. The net {what} lies between them.";
                end.Line = $"tan θ = {Size(p.Size[1])}/{Size(p.Size[0])}, so {sym}(net) = {Size(p.Net)} {p.Unit} {p.NetWords}";
                p.Steps.Add(end);
            }
            return p;
        }

        static double R(Problem p, Body s) => Math.Sqrt((p.Target.X - s.X) * (p.Target.X - s.X) + (p.Target.Y - s.Y) * (p.Target.Y - s.Y));
        static string Words(Problem p, V3 w) => p.Kind == 0 || p.Kind == 2 ? (w.X > 0 ? "to the right" : "to the left") : Math.Abs(w.Y) > Math.Abs(w.X) ? (w.Y > 0 ? "north" : "south") : (w.X > 0 ? "east" : "west");

        // ── The board ────────────────────────────────────────────────────────────────────

        void Draw()
        {
            foreach (var s in names) s.Visible = false; foreach (var d in dots) d.Visible = false; foreach (var l in lines) l.Visible = false;
            names.Clear(); dots.Clear(); lines.Clear();
            var p = now; var all = p.Sources.Concat(new[] { p.Target }).ToList();
            if (p.Kind == 0 || p.Kind == 2)
            {
                // leave room for the arrows on the side of the target when it is at an end
                double lo = all.Min(b => b.X), hi = all.Max(b => b.X), left = -4.6, right = 4.6;
                if (p.Target.X == hi) { left = -5.6; right = 2.6; } else if (p.Target.X == lo) { left = -2.6; right = 5.6; }
                foreach (var b in all) { b.At = board.At(left + (right - left) * (b.X - lo) / (hi - lo), 1.6, 0.07); }
                var sorted = all.OrderBy(b => b.X).ToList();
                lines.Add(board.Line("CBD5E1", 0.05, sorted[0].At - board.At(0, 0, 0) + new V3(0, 0, 0.04), sorted[2].At - board.At(0, 0, 0) + new V3(0, 0, 0.04)));
                for (int i = 0; i < 2; i++)
                {
                    var a = sorted[i]; var b = sorted[i + 1]; double mid = ((a.At + b.At) * 0.5).X - board.At(0, 0, 0).X;
                    names.Add(board.Words(Metres(p, b.X - a.X), mid, 2.3, 0.26, "475569"));
                }
            }
            else
            {
                p.Target.At = board.At(-2.2, 0.55, 0.07); p.Sources[0].At = board.At(-2.2, 2.55, 0.07); p.Sources[1].At = board.At(2.6, 0.55, 0.07);
                var c = p.Target.At - board.At(0, 0, 0) + new V3(0, 0, 0.04);
                lines.Add(board.Line("CBD5E1", 0.05, c, p.Sources[0].At - board.At(0, 0, 0) + new V3(0, 0, 0.04)));
                lines.Add(board.Line("CBD5E1", 0.05, c, p.Sources[1].At - board.At(0, 0, 0) + new V3(0, 0, 0.04)));
                names.Add(board.Words(Metres(p, p.Sources[0].Y), -3.05, 1.55, 0.26, "475569")); names.Add(board.Words(Metres(p, p.Sources[1].X), 0.2, 0.2, 0.26, "475569"));
                names.Add(board.Words("N ↑", 5.6, 2.6, 0.28, "475569"));
            }
            foreach (var b in all)
            {
                bool point = p.Field && b == p.Target; var o = b.At - board.At(0, 0, 0);
                dots.Add(board.Mark(point ? "0F172A" : b.Q > 0 ? "DC2626" : "2563EB", point ? 0.09 : 0.22, o.X, o.Y));
                string text = point ? b.Name : $"{b.Name}  {Charge(b.Q, p.Prefix)}";
                // in a line the names go below the charges, clear of the arrows; at a right angle beside them
                bool square = p.Kind == 1 || p.Kind == 3, corner = square && b == p.Target, top = square && b == p.Sources[0];
                double nx = corner ? -1.1 : 0, ny = corner ? -0.4 : square ? 0.45 : -0.5;
                names.Add(board.Words(text, o.X + nx, o.Y + ny, 0.28, point ? "0F172A" : b.Q > 0 ? "B91C1C" : "1D4ED8"));
            }
        }

        void Begin() { pick.Options = now.Steps[0].Options; pick.Index = 0; Message = now.Story + " " + now.Steps[0].Ask; }

        /// <summary>The help for a choice at this step, or "" when it is right.</summary>
        public string Help(int choice) => Solved ? "" : choice == now.Steps[done].Right ? "" : now.Steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++;
                Message = $"Solved: {Answer()}. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[now.Kind], Answer(), wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line.TrimEnd('.') + ". " + now.Steps[done].Ask;     // the line just written, readable on a phone
        }

        public string Answer() => $"{Size(now.Net)} {now.Unit} {now.NetWords}";

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 2.4 : 2.9, 0, phone ? 21.5 : 20, 0, 3);
            story.Text = phone ? "" : now.Story.Length > 92 ? now.Story.Substring(0, now.Story.LastIndexOf(' ', 92)) + " …" : now.Story;
            // the log keeps the last lines that fit
            var shown = now.Steps.Take(done).Select(s => s.Line).ToList(); int skip = Math.Max(0, shown.Count - log.Length);
            for (int i = 0; i < log.Length; i++) log[i].Text = i + skip < shown.Count ? shown[i + skip] : "";
            result.Text = Solved ? "Answer: " + Answer() : "";

            bool line = now.Kind == 0 || now.Kind == 2; double room = line ? 2.3 : 1.45, big = Math.Max(Math.Max(now.Size[0], now.Size[1]), now.Net);
            var from = now.Target.At + new V3(0, 0, -0.03); string sym = now.Field ? "E" : "F";
            var arrows = new[] { one, two };
            for (int i = 0; i < 2; i++)
            {
                bool way = now.Steps.Take(done).Any(s => s.Source == i && !s.Size), size = now.Steps.Take(done).Any(s => s.Source == i && s.Size);
                double length = size ? room * now.Size[i] / big : room * 0.55;
                var along = now.Way[i] * length; var lift = line ? new V3(0, i == 0 ? 0.28 : -0.28, 0) : V3.Zero;
                arrows[i].Name.Text = $"{sym}({now.Sources[i].Name})" + (size ? " = " + Size(now.Size[i]) : "");
                var label = line ? now.Way[i] * 1.05 + new V3(0, 0, -0.02) : now.Way[i] * 0.3 + new V3(Math.Abs(now.Way[i].Y) > 0.5 ? 0.9 : 0, Math.Abs(now.Way[i].X) > 0.5 ? 0.3 : 0, -0.02);
                if (way) arrows[i].Show(from + lift, along, label); else arrows[i].Hide();
            }
            if (Solved) { net.Name.Text = $"{sym}(net)"; var n = now.NetWay; net.Show(from + (line ? new V3(0, -0.75, 0) : V3.Zero), n * (room * now.Net / big), line ? n * 0.75 + new V3(0, 0, -0.02) : n * 0.35 + new V3(n.X > 0 ? 0.55 : -0.55, 0, -0.02)); } else net.Hide();
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        // ── Questions ────────────────────────────────────────────────────────────────────

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Coulomb's law in words", Marks = 2,
                Ask = "Which statement is Coulomb's law?",
                Options = new[]
                {
                    "The magnitude of the electrostatic force between two point charges is directly proportional to the product of the charges and inversely proportional to the square of the distance between them.",
                    "The magnitude of the electrostatic force between two point charges is directly proportional to the product of the charges and inversely proportional to the distance between them.",
                    "The magnitude of the electrostatic force between two point charges is directly proportional to the sum of the charges and inversely proportional to the square of the distance between them.",
                    "The electrostatic force between two charges is the force per unit positive charge."
                },
                Why = "Both parts earn a mark: the product of the charges, and the square of the distance.",
                Slips =
                {
                    new Slip { Option = 1, Code = "not-squared", Help = "The force falls with the square of the distance." },
                    new Slip { Option = 2, Code = "sum-of-charges", Help = "It is the product of the charges, not their sum." },
                    new Slip { Option = 3, Code = "field-for-force", Help = "That describes the electric field, not the force." }
                }
            });

            double q1 = Random.Next(2, 9), q2 = Random.Next(2, 9), cm = 5 * Random.Next(2, 9), r = cm / 100, f = K * q1 * q2 * 1e-12 / (r * r);
            Questions.Add(new Question
            {
                Concept = "Force between two charges", Marks = 4, Unit = "N", Within = 0.02,
                Ask = $"Two small spheres carry charges of +{Num(q1, 0)} µC and −{Num(q2, 0)} µC. Their centres are {Num(cm, 0)} cm apart. Calculate the size of the electrostatic force between them.",
                Answer = () => f,
                Working = () => new[] { $"r = {Num(cm, 0)} cm = {Num(r, 2)} m", $"F = kQ₁Q₂/r² = 9 × 10⁹ × {Num(q1, 0)} × 10⁻⁶ × {Num(q2, 0)} × 10⁻⁶ / {Num(r, 2)}²", $"F = {Size(f)} N" },
                Why = "Use the sizes of the charges in C and the distance in m, and square the distance.",
                Slips =
                {
                    new Slip { Value = () => f * r, Code = "not-squared", Help = "Square the distance." },
                    new Slip { Value = () => f * 1e-4, Code = "cm-not-m", Help = "Change cm into m before you square it." }
                }
            });

            double a = 0.05 * Random.Next(2, 6), b = 0.05 * Random.Next(2, 6), qa = Random.Next(2, 7), qb = Random.Next(1, 5), qc = Random.Next(2, 7);
            double fa = K * qa * qb * 1e-12 / (a * a), fc = K * qc * qb * 1e-12 / (b * b);
            if (Math.Abs(fa - fc) < 0.1 * Math.Max(fa, fc)) { qc += 3; fc = K * qc * qb * 1e-12 / (b * b); }
            Questions.Add(new Question
            {
                Concept = "Net force on a charge in a line", Marks = 5, Unit = "N", Within = 0.02,
                Ask = $"Three point charges lie in a line: A (+{Num(qa, 0)} µC), then B (+{Num(qb, 0)} µC) {Num(a * 100, 0)} cm to the right of A, then C (+{Num(qc, 0)} µC) {Num(b * 100, 0)} cm to the right of B. Calculate the size of the net electrostatic force on B.",
                Answer = () => Math.Abs(fa - fc),
                Working = () => new[] { $"F(A on B) = 9 × 10⁹ × {Num(qa, 0)} × 10⁻⁶ × {Num(qb, 0)} × 10⁻⁶ / {Num(a, 2)}² = {Size(fa)} N to the right", $"F(C on B) = 9 × 10⁹ × {Num(qc, 0)} × 10⁻⁶ × {Num(qb, 0)} × 10⁻⁶ / {Num(b, 2)}² = {Size(fc)} N to the left", $"F(net) = {Size(Math.Abs(fa - fc))} N to the {(fa > fc ? "right" : "left")}" },
                Why = "All three are positive, so A and C both push B, in opposite directions: one force takes away from the other.",
                Slips =
                {
                    new Slip { Value = () => fa + fc, Code = "added-opposite", Help = "A and C push B in opposite directions, so subtract." },
                    new Slip { Value = () => K * qa * qb * 1e-12 / ((a + b) * (a + b)) + fc, Code = "wrong-distance", Help = "The distance from A to B is the distance between them only." }
                }
            });

            Questions.Add(new Question
            {
                Concept = "The electric field in words", Marks = 2,
                Ask = "Which statement defines the electric field at a point?",
                Options = new[] { "The force per unit positive charge placed at that point", "The force per unit negative charge placed at that point", "The force on any charge placed at that point", "The energy per unit charge at that point" },
                Why = "The field is the force that one coulomb of positive charge would feel there: E = F/q.",
                Slips =
                {
                    new Slip { Option = 1, Code = "negative-test", Help = "The test charge is positive by agreement." },
                    new Slip { Option = 2, Code = "force-not-per-charge", Help = "It is the force for each coulomb of charge." },
                    new Slip { Option = 3, Code = "potential", Help = "Energy per unit charge is a potential difference, not a field." }
                }
            });

            double d, x, n1, n2, e1, e2;
            do
            {
                d = 0.05 * Random.Next(6, 13); x = 0.05 * Random.Next(2, (int)Math.Round(d / 0.05) - 1); n1 = Random.Next(2, 9); n2 = Random.Next(2, 9);
                e1 = K * n1 * 1e-9 / (x * x); e2 = K * n2 * 1e-9 / ((d - x) * (d - x));
            } while (Math.Min(e1, e2) < 0.15 * Math.Max(e1, e2));
            Questions.Add(new Question
            {
                Concept = "Net field between two charges", Marks = 5, Unit = "N·C⁻¹", Within = 0.02,
                Ask = $"A charge of +{Num(n1, 0)} nC is {Num(d, 2)} m from a charge of −{Num(n2, 0)} nC. Point P lies between them, {Num(x, 2)} m from the positive charge. Calculate the size of the net electric field at P.",
                Answer = () => e1 + e2,
                Working = () => new[] { $"E(+) = kQ/r² = 9 × 10⁹ × {Num(n1, 0)} × 10⁻⁹ / {Num(x, 2)}² = {Size(e1)} N·C⁻¹, away from the positive charge", $"E(−) = 9 × 10⁹ × {Num(n2, 0)} × 10⁻⁹ / {Num(d - x, 2)}² = {Size(e2)} N·C⁻¹, towards the negative charge", $"Both point the same way: E(net) = {Size(e1 + e2)} N·C⁻¹" },
                Why = "Between a positive and a negative charge, both fields point from the positive charge towards the negative one, so they add.",
                Slips =
                {
                    new Slip { Value = () => Math.Abs(e1 - e2), Code = "subtracted", Help = "Both fields point towards the negative charge, so add them." },
                    new Slip { Value = () => K * n1 * 1e-9 / (x * x) + K * n2 * 1e-9 / (d * d), Code = "wrong-distance", Help = "Use the distance from each charge to P." }
                }
            });
        }
    }
}
