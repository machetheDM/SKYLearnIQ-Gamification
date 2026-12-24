using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A reaction that the learner can run to and fro. Every atom on the left is followed to its place on the right, in
    /// space and on the page at the same time: bonds that break turn orange, and bonds that form are green.
    /// </summary>
    class OrganicReaction
    {
        class Follow { public string El; public V3 From, To, PageFrom, PageTo; public int ChargeFrom, ChargeTo, Shown; public bool Jumps; public Shape Ball, Letter; }
        class Link { public int A, B, Before, After; public readonly List<Shape> Rods = new List<Shape>(), Lines = new List<Shape>(); }

        readonly Scene scene; readonly bool paper; readonly List<Shape> balls = new List<Shape>(), letters = new List<Shape>(), rods = new List<Shape>(), lines = new List<Shape>();
        readonly List<Follow> atoms = new List<Follow>(); readonly List<Link> links = new List<Link>(); readonly List<(Shape s, V3 at, bool left)> pluses = new List<(Shape, V3, bool)>();
        readonly Shape[] plus;
        /// <summary>The space between molecules in the row, in ångström.</summary>
        public double Gap = 1.9;
        double scale, page; V3 pageAt; bool visible = true;

        public OrganicReaction(Scene scene, bool paper = true) { this.scene = scene; this.paper = paper; plus = Enumerable.Range(0, paper ? 8 : 0).Select(_ => scene.Shape("111827", 1, true)).ToArray(); }

        public double Scale => scale;
        /// <summary>Bonds that are different after the reaction, as (first atom, second atom, order before, order after).</summary>
        public IEnumerable<(string a, string b, int before, int after)> Changes => links.Where(l => l.Before != l.After).Select(l => (atoms[l.A].El, atoms[l.B].El, l.Before, l.After));
        public int AtomCount(string el) => atoms.Count(a => a.El == el);

        static Shape Take(List<Shape> pool, int i, Func<Shape> make) { while (pool.Count <= i) pool.Add(make()); return pool[i]; }

        /// <summary>Lines up the molecules of one side in a row. Gives each atom its place.</summary>
        static (List<(OrganicStructure.Atom atom, V3 at, V3 page, int up)> atoms, List<(int a, int b, int order)> bonds, double width, double pageWidth, List<double> gaps) Row(OrganicStructure[] side, double Gap)
        {
            const double PageGap = 1.7;
            // The charge of an ion is written after its letter, so the next plus sign needs more space.
            double Charge(OrganicStructure m) => m.Atoms.Count == 1 && m.Atoms[0].Charge != 0 ? 0.6 : 0;
            double width = side.Sum(m => m.Long) + Gap * (side.Length - 1), wide = side.Sum(m => m.Width) + PageGap * (side.Length - 1) + side.Take(side.Length - 1).Sum(Charge), x = -width / 2, px = -wide / 2;
            var all = new List<(OrganicStructure.Atom, V3, V3, int)>(); var bonds = new List<(int, int, int)>(); var gaps = new List<double>();
            foreach (var m in side)
            {
                int n = all.Count; double low = m.Atoms.Min(a => a.At.X), left = m.Atoms.Min(a => a.X);
                foreach (var a in m.Atoms) all.Add((a, a.At + new V3(x - low, 0, 0), new V3(a.X + px - left, a.Y, 0), a.Up < 0 ? -1 : a.Up + n));
                bonds.AddRange(m.Bonds.Select(b => (b.a + n, b.b + n, b.order)));
                x += m.Long + Gap; px += m.Width + Charge(m) + PageGap; gaps.Add(px - PageGap / 2);
            }
            gaps.RemoveAt(gaps.Count - 1);
            return (all, bonds, width, wide, gaps);
        }

        public void Load(OrganicStructure[] before, OrganicStructure[] after, double width, double mostScale, V3 pageAt = default, double pageWidth = 0, double pageHeight = 0, double mostPage = 0.8, double mostHeight = 0)
        {
            var (l, lb, lw, lpw, lg) = Row(before, Gap); var (r, rb, rw, rpw, rg) = Row(after, Gap);
            if (l.Count != r.Count) throw new ArgumentException($"{string.Join(" + ", before.Select(m => m.Code))}: {l.Count} atoms, but {string.Join(" + ", after.Select(m => m.Code))} has {r.Count}");
            scale = Math.Min(mostScale, width / (Math.Max(lw, rw) + 1)); if (mostHeight > 0) scale = Math.Min(scale, mostHeight / (l.Concat(r).Max(k => Math.Abs(k.at.Y)) + 0.6)); this.pageAt = pageAt;
            if (paper) page = Math.Min(mostPage, Math.Min(pageWidth / (Math.Max(lpw, rpw) + 0.9), pageHeight / (before.Concat(after).Max(m => m.Height) + 0.9)));

            // Which atom is which? Tags first, then the order in which atoms are written. Hydrogen stays with its atom if it can.
            var to = Enumerable.Repeat(-1, l.Count).ToArray(); var taken = new bool[r.Count];
            void Pair(int i, int j) { to[i] = j; taken[j] = true; }
            for (int i = 0; i < l.Count; i++) if (l[i].atom.Tag > 0) { int j = r.FindIndex(a => a.atom.Tag == l[i].atom.Tag && a.atom.El == l[i].atom.El); if (j >= 0) Pair(i, j); }
            for (int i = 0; i < l.Count; i++) if (to[i] < 0 && l[i].atom.El != "H") { string el = l[i].atom.El; int j = -1; for (int k = r.Count - 1; k >= 0; k--) if (!taken[k] && r[k].atom.El == el && r[k].atom.Tag == 0) j = k; if (j < 0) throw new ArgumentException($"{l[i].atom.El} is lost in {string.Join(" + ", before.Select(m => m.Code))}"); Pair(i, j); }
            var heavy = to.ToArray();
            for (int i = 0; i < l.Count; i++)
            {
                if (heavy[i] < 0) continue; var mine = Beside(l, lb, i).Where(h => to[h] < 0).ToList(); var next = Beside(r, rb, heavy[i]).Where(h => !taken[h]).ToList();
                foreach (var (h, k) in mine.SelectMany(h => next.Select(k => (h, k))).OrderBy(p => ((l[p.h].at - l[i].at) - (r[p.k].at - r[heavy[i]].at)).Length).ToList()) if (to[h] < 0 && !taken[k]) Pair(h, k);
            }
            foreach (var (h, k) in Enumerable.Range(0, l.Count).Where(i => to[i] < 0).SelectMany(h => Enumerable.Range(0, r.Count).Where(k => !taken[k] && r[k].atom.El == l[h].atom.El).Select(k => (h, k))).OrderBy(p => (l[p.h].at - r[p.k].at).Length).ToList())
                if (to[h] < 0 && !taken[k]) Pair(h, k);

            atoms.Clear(); links.Clear();
            for (int i = 0; i < l.Count; i++)
            {
                string el = l[i].atom.El;
                var f = new Follow { El = el, From = l[i].at, To = r[to[i]].at, PageFrom = l[i].page, PageTo = r[to[i]].page, ChargeFrom = l[i].atom.Charge, ChargeTo = r[to[i]].atom.Charge, Shown = 99 };
                f.Ball = Take(balls, i, () => { var s = scene.Shape("FFFFFF"); s.Ball(1); return s; }); double size = OrganicArt.Radius(el) * scale; f.Ball.Colour = OrganicArt.Ball(el); f.Ball.Scale = new V3(size, size, size);
                if (paper) { f.Letter = Take(letters, i, () => scene.Shape("111827", 1, true)); f.Letter.Colour = OrganicArt.Ink(el); }
                atoms.Add(f);
            }
            foreach (var (a, b, order) in lb) links.Add(new Link { A = a, B = b, Before = order });
            var back = new int[r.Count]; for (int i = 0; i < l.Count; i++) back[to[i]] = i;
            foreach (var (a, b, order) in rb)
            {
                int x = back[a], y = back[b]; var k = links.FirstOrDefault(q => q.A == x && q.B == y || q.A == y && q.B == x);
                if (k == null) links.Add(k = new Link { A = x, B = y }); k.After = order;
            }
            foreach (var k in links.Where(k => k.Before != k.After)) { if (k.Before == 0 || k.After == 0) foreach (int i in new[] { k.A, k.B }) if (atoms[i].El == "H" || atoms[i].El == "Br" || atoms[i].El == "Cl") atoms[i].Jumps = true; }
            int used = 0;
            foreach (var k in links) for (int i = 0; i < Math.Max(k.Before, k.After); i++, used++)
            {
                k.Rods.Add(Take(rods, used, () => { var s = scene.Shape("94A3B8"); s.Spin(new[] { (1.0, 0.0), (1.0, 1.0) }, 8); return s; }));
                if (paper) k.Lines.Add(Take(lines, used, () => { var s = scene.Shape("334155", 1, true); s.Panel(1, 1); return s; }));
            }
            pluses.Clear();
            if (paper) for (int i = 0; i < plus.Length; i++)
            {
                bool left = i < lg.Count; int j = left ? i : i - lg.Count; if (!left && j >= rg.Count) { plus[i].Visible = false; continue; }
                plus[i].Letters("+", 0.75 * page); pluses.Add((plus[i], new V3((left ? lg : rg)[j], 0, 0), left));
            }
            Visible = visible;
        }
        static IEnumerable<int> Beside(List<(OrganicStructure.Atom atom, V3 at, V3 page, int up)> atoms, List<(int a, int b, int order)> bonds, int i) => bonds.Where(b => b.a == i || b.b == i).Select(b => b.a == i ? b.b : b.a).Where(k => atoms[k].atom.El == "H" && atoms[i].atom.El != "H");

        public bool Visible
        {
            set
            {
                visible = value;
                for (int i = 0; i < balls.Count; i++) balls[i].Visible = value && i < atoms.Count;
                for (int i = 0; i < letters.Count; i++) letters[i].Visible = value && i < atoms.Count;
                if (!value) foreach (var s in rods.Concat(lines).Concat(plus)) s.Visible = false;
            }
        }

        static double Part(double t, double from, double to) { t = Math.Min(1, Math.Max(0, (t - from) / (to - from))); return t * t * (3 - 2 * t); }

        /// <summary>Where atom i is on the page now, and in space.</summary>
        public V3 Page(int i) => atoms[i].Letter.At;
        public V3 Space(int i) => atoms[i].Ball.At;

        /// <summary>Puts everything where it is at t: 0 is before the reaction and 1 is after it.</summary>
        public void Pose(V3 at, V3 turn, double t)
        {
            if (!visible) return;
            double go = Part(t, 0.22, 0.8); var places = new V3[atoms.Count]; var sheet = new V3[atoms.Count];
            for (int i = 0; i < atoms.Count; i++)
            {
                var a = atoms[i]; var p = V3.Lerp(a.From, a.To, go) - (a.Jumps ? new V3(0, 0, 1.5 * Math.Sin(Math.PI * go)) : V3.Zero);
                places[i] = at + (p * scale).Turned(turn); a.Ball.At = places[i];
                if (!paper) continue;
                sheet[i] = pageAt + V3.Lerp(a.PageFrom, a.PageTo, go) * page; a.Letter.At = sheet[i] - new V3(0, 0, 0.05);
                int charge = go < 0.5 ? a.ChargeFrom : a.ChargeTo; if (charge != a.Shown) { a.Shown = charge; a.Letter.Letters(a.El, 0.5 * page, charge); }
            }
            foreach (var k in links)
            {
                var d = places[k.B] - places[k.A]; int most = Math.Max(k.Before, k.After), now = go < 0.5 ? k.Before : k.After, i = 0;
                foreach (var side in OrganicArt.Beside(d, now == 0 ? most : now, 0.21 * scale))
                {
                    if (i >= most) break;
                    // The first rods are the bond that stays. The others break or form.
                    bool stays = i < Math.Min(k.Before, k.After), breaks = !stays && i < k.Before; double size = stays ? 1 : breaks ? 1 - 0.45 * Part(t, 0.12, 0.27) - 0.55 * Part(t, 0.27, 0.4) : Part(t, 0.72, 0.92);
                    string colour = stays ? "94A3B8" : breaks ? (t > 0.02 ? "F97316" : "94A3B8") : t < 0.99 ? "22C55E" : "94A3B8";
                    var rod = k.Rods[i]; double thick = (now > 1 ? 0.065 : 0.09) * scale * (stays ? 1 : 1.35 * size - 0.35 * size * (t < 0.02 || t > 0.98 ? 1 : 0));
                    rod.Visible = size > 0.02; rod.Colour = colour; rod.At = places[k.A] + side; rod.Turn = OrganicArt.Along(d); rod.Scale = new V3(thick, d.Length, thick);
                    if (paper)
                    {
                        var e = sheet[k.B] - sheet[k.A]; double run = Math.Max(0.02, e.Length - 0.7 * page), thin = 0.056 * page * (stays ? 1 : size * (t < 0.02 || t > 0.98 ? 1 : 1.9)); var u = e.Unit; var n = new V3(-u.Y, u.X, 0) * ((i - (Math.Max(1, now) - 1) / 2.0) * 0.15 * page);
                        var line = k.Lines[i]; line.Visible = size > 0.02; line.Colour = stays ? "334155" : colour == "94A3B8" ? "334155" : colour; line.At = sheet[k.A] + e * 0.5 + n - new V3(0, 0, 0.04); line.Turn = new V3(0, 0, Math.Atan2(e.Y, e.X) * 180 / Math.PI); line.Scale = new V3(run, thin, 1);
                    }
                    i++;
                }
                for (; i < most; i++) { k.Rods[i].Visible = false; if (paper) k.Lines[i].Visible = false; }
            }
            foreach (var (s, x, left) in pluses) { s.Visible = left ? t < 0.12 : t > 0.93; s.At = pageAt + x * page - new V3(0, 0, 0.05); }
            for (int i = 0, used = links.Sum(k => k.Rods.Count); i < rods.Count; i++) if (i >= used) { rods[i].Visible = false; if (paper) lines[i].Visible = false; }
        }
    }

    /// <summary>What every organic exam problem shares.</summary>
    public abstract class OrganicProblem : ExamProblem
    {
        public override string Topic => "Organic chemistry";
        public override string Subject => "Chemistry";
        protected double clock;

        /// <summary>A gentle turn to and fro, so that a model shows its depth and is never seen end on.</summary>
        protected V3 Rock(double most = 24, double tilt = -10) => new V3(tilt, most * Math.Sin(clock * 0.55), 0);
        protected static double Smooth(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }
        /// <summary>Writes a formula with subscripts.</summary>
        protected static string F(string formula) => OrganicStructure.Low(formula);

        /// <summary>Adds a question with one right option, which comes first. A wrong option without help has an empty code.</summary>
        protected Question Pick(string number, string concept, int marks, string ask, string why, string right, params (string text, string code, string help)[] wrong)
        {
            var q = new Question { Number = number, Concept = concept, Marks = marks, Ask = ask, Why = why, Options = new[] { right }.Concat(wrong.Select(w => w.text)).ToArray() };
            for (int i = 0; i < wrong.Length; i++) if (wrong[i].code != "") q.Slips.Add(new Slip { Option = i + 1, Code = wrong[i].code, Help = wrong[i].help });
            Questions.Add(q); return q;
        }
        /// <summary>Adds a question with several right options, which come first.</summary>
        protected Question PickAll(string number, string concept, int marks, string ask, string why, string[] right, params (string text, string code, string help)[] wrong)
        {
            var q = new Question { Number = number, Concept = concept, Marks = marks, Ask = ask, Why = why, Options = right.Concat(wrong.Select(w => w.text)).ToArray(), Rights = Enumerable.Range(0, right.Length).ToArray() };
            for (int i = 0; i < wrong.Length; i++) if (wrong[i].code != "") q.Slips.Add(new Slip { Option = right.Length + i, Code = wrong[i].code, Help = wrong[i].help });
            Questions.Add(q); return q;
        }
        /// <summary>Adds a question whose options have a natural order, such as letters.</summary>
        protected Question InOrder(string number, string concept, int marks, string ask, string why, string[] options, int right, params (int option, string code, string help)[] slips)
        {
            var q = new Question { Number = number, Concept = concept, Marks = marks, Ask = ask, Why = why, Options = options, Right = right, KeepOrder = true };
            foreach (var s in slips) if (s.option != right) q.Slips.Add(new Slip { Option = s.option, Code = s.code, Help = s.help });
            Questions.Add(q); return q;
        }
    }
}
