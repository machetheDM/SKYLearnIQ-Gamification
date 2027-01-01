using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, magnetism. The papers ask for the field pattern round one bar magnet and between two (drawing it is 27 % of the marks on
    /// this topic, see docs/natural-sciences-grade-9-plan.md). The learner predicts what two poles do and how the lines run, and then the
    /// lines are drawn. A small compass can be dragged through the field: it always points along the line, from north to south.
    /// </summary>
    public class Ns9MagnetField : Experiment, IGrade9
    {
        public static readonly string[] Ways = { "One magnet", "N facing S", "N facing N", "S facing S" };
        const double Half = 1.05, Gap0 = 1.5;      // half the length of a magnet, and the gap between two at the start

        LabChoice way; Ns9Steps steps; Shape lines, heads, red, blue, paper, needleN, needleS, dial, rim; readonly Sign[] letters = new Sign[4]; Sign move; Handle grip; V3 compass = new V3(0, 1.1, 0);
        double gap = Gap0, drawnGap = -1; int drawnWay = -1; bool show;

        public override string Id => "ns9-magnet-field";
        public override string Title => "Magnets: predict the field, then see it";
        public override string Topic => "Forces";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Predict if two magnets attract or repel, and how their field lines run. Then see the lines, and follow them with a compass.";
        public override string[] Method => new[] { "Choose how the magnets lie.", "Answer each step. The field lines appear as you get them right.", "Drag the small compass through the field. Its red end shows the direction of the line.", "Do all four, and draw each pattern in your book." };
        public override string Model => "You look down on a table. A real field goes on all round the magnet, in front and behind too. The lines are only a way to draw it: they are not real threads.";
        public override string[] Safety => new[] { "Keep strong magnets away from cellphones, bank cards and heart pacemakers." };

        public int Way => way.Index; public Ns9Steps Steps => steps; public double GapNow => gap;

        /// <summary>The poles as (x, sign): plus is north. Magnet A is on the left.</summary>
        public static (double x, int pole)[] Poles(int way, double gap)
        {
            if (way == 0) return new[] { (-Half, 1), (Half, -1) };
            double a = -gap / 2, b = gap / 2, far = 2 * Half; int inA = way == 3 ? -1 : 1, inB = way == 1 ? -1 : way == 2 ? 1 : -1;
            return new[] { (a - far, -inA), (a, inA), (b, inB), (b + far, -inB) };
        }
        /// <summary>The direction and size of the field at a point.</summary>
        public static V3 Field(int way, double gap, V3 p)
        {
            var f = V3.Zero; foreach (var (x, pole) in Poles(way, gap)) { var d = p - new V3(x, 0, 0); double r = Math.Max(0.12, d.Length); f += d * (pole / (r * r * r)); }
            return f;
        }

        protected override void Build()
        {
            Scene.Room = ""; paper = Scene.Shape("FFFFFF", 1, true).Panel(11, 7.4); paper.At = new V3(0, 0, 0.25);
            lines = Scene.Shape("475569", 1, true); heads = Scene.Shape("475569", 1, true); red = Scene.Shape("DC2626", 1, true); blue = Scene.Shape("2563EB", 1, true);
            for (int i = 0; i < 4; i++) { letters[i] = Scene.Label("", 0, 0, 0, 0.36, "FFFFFF"); letters[i].Floats = false; } move = Scene.Label("", 0, -2.65, -0.2, 0.3, "0F172A");
            rim = Scene.Shape("334155", 1, true); Disc(rim, 0.36); dial = Scene.Shape("FFFFFF", 1, true); Disc(dial, 0.31); needleN = Scene.Shape("DC2626", 1, true).Set(new[] { new V3(0, -0.07, 0), new V3(0, 0.07, 0), new V3(0.27, 0, 0) }, new[] { 0, 1, 2 }); needleS = Scene.Shape("94A3B8", 1, true).Set(new[] { new V3(0, 0.07, 0), new V3(0, -0.07, 0), new V3(-0.27, 0, 0) }, new[] { 0, 1, 2 });
            grip = Scene.Handle("compass", "Compass", compass, p => { compass = new V3(Math.Max(-5, Math.Min(5, p.X)), Math.Max(-3.3, Math.Min(3.3, p.Y)), 0); }, "0F172A"); grip.Pixels = 5;
            way = Choice("way", "The magnets", Ways, Open);
            steps = new Ns9Steps(this, Random) { End = () => "Drag the compass along a line. " + steps.Went };
            Button("next", "Next arrangement", () => { way.Index = (way.Index + 1) % 4; Open(); }, true).Visible = () => steps.Finished;
            Open(); Ask();
        }
        static void Disc(Shape s, double r) { const int n = 28; var p = new List<V3> { V3.Zero }; var t = new List<int>(); for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; p.Add(new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0)); t.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); } s.Set(p, t); }

        void Open()
        {
            show = false; gap = Gap0; int w = way.Index; compass = new V3(0, w == 0 ? 1.1 : 1.3, 0);
            var direction = Ns9Steps.Move("In which direction do the arrows on the field lines point?", "outside a magnet, field lines run from north to south", "From the north pole to the south pole", ("From the south pole to the north pole", "The red end of a compass is a north pole. Which pole of the magnet pulls it?"), ("They have no direction", "A compass always points one way along the line."));
            direction.Then = () => show = true;
            var strong = Ns9Steps.Move("Where is the field the strongest?", "the field is strongest at the poles, where the lines are closest together", "At the poles, where the lines are closest together", ("In the middle of the magnet, between the poles", "Count the lines that leave the magnet there. There are almost none."), ("Far away from the magnet, where the lines are wide apart", "Lines that are far apart show a weak field."));
            if (w == 0) { steps.Begin(new[] { direction, strong }, "One bar magnet."); return; }
            bool attract = w == 1;
            steps.Begin(new[]
            {
                Ns9Steps.Move($"A {(w == 3 ? "south" : "north")} pole faces a {(w == 2 ? "north" : "south")} pole. What do the magnets do?", attract ? "unlike poles attract" : "like poles repel", attract ? "They attract each other" : "They repel each other", (attract ? "They repel each other" : "They attract each other", attract ? "These two poles are different. Unlike poles attract." : "These two poles are the same. Like poles repel."), ("Nothing, because they don't touch", "A magnetic force is a field force. It acts without touching.")),
                direction,
                attract ? Ns9Steps.Move("What do the lines do between the two poles?", "the lines run straight across, from the north pole to the south pole", "They go across from one magnet to the other", ("They bend away from each other", "That is what happens between like poles."), ("They cross each other", "Field lines never cross. A compass can't point in two directions."))
                        : Ns9Steps.Move("What do the lines do between the two poles?", "the lines bend away from each other, and in the middle there is a place with no field", "They bend away from each other", ("They go across from one magnet to the other", "Lines run from north to south. Here the two poles are the same."), ("They cross each other", "Field lines never cross. A compass can't point in two directions."))
            }, Ways[w] + ".");
        }

        void Draw()
        {
            int w = way.Index; drawnWay = w; drawnGap = gap; var poles = Poles(w, gap); var paths = new List<IList<V3>>(); var tips = new List<(V3, V3)>();
            bool Inside(V3 p) => Math.Abs(p.Y) < 0.29 && (w == 0 ? Math.Abs(p.X) < Half + 0.02 : Math.Abs(Math.Abs(p.X) - gap / 2 - Half) < Half + 0.02);
            foreach (var (x, pole) in poles.Where(q => q.pole > 0).Concat(w == 3 ? poles.Where(q => q.pole < 0) : new (double, int)[0]))
            {
                int step = pole; const int n = 14;
                for (int k = 0; k < n; k++)
                {
                    double a = 2 * Math.PI * (k + 0.5) / n; var p = new V3(x + 0.2 * Math.Cos(a), 0.2 * Math.Sin(a), 0); var path = new List<V3>(); bool seen = false;
                    for (int i = 0; i < 900; i++)
                    {
                        bool inside = Inside(p); if (!inside) { path.Add(p); seen = true; } else if (seen) break;
                        var f = Field(w, gap, p).Unit; var mid = p + f * (0.02 * step); p += Field(w, gap, mid).Unit * (0.04 * step);
                        if (Math.Abs(p.X) > 5.2 || Math.Abs(p.Y) > 3.5) break; if (poles.Any(q => q.pole == -step && (p - new V3(q.x, 0, 0)).Length < 0.1)) break;
                    }
                    if (path.Count < 6) continue; if (w == 3 && pole < 0 && Math.Abs(path[path.Count - 1].X) < 5.1 && Math.Abs(path[path.Count - 1].Y) < 3.4) continue;      // drawn from its north pole already
                    if (step < 0) path.Reverse(); int m = path.Count / 2; if (path.Count > 12) tips.Add((path[m], (path[m + 2] - path[m - 2]).Unit)); paths.Add(path.Where((_, i) => i % 3 == 0 || i == path.Count - 1).ToList());
                }
            }
            lines.Strips(paths.SelectMany(p => p.Zip(p.Skip(1), (a, b) => (a, b))), 0.035, new V3(0, 0, -1));
            var at = new List<V3>(); var tri = new List<int>(); foreach (var (p, d) in tips) { var side = new V3(-d.Y, d.X, 0); int n = at.Count; at.Add(p - d * 0.1 + side * 0.1); at.Add(p + d * 0.13); at.Add(p - d * 0.1 - side * 0.1); tri.AddRange(new[] { n, n + 1, n + 2 }); } heads.Set(at, tri);
            // the magnets: each has a red north half and a blue south half
            var r = new List<(V3, V3)>(); var b = new List<(V3, V3)>(); int l = 0; foreach (var s in letters) s.Visible = false;
            for (int i = 0; i + 1 < poles.Length; i += 2) for (int j = 0; j < 2; j++)
            {
                double x = poles[i + j].x + (j == 0 ? Half / 2 : -Half / 2); (poles[i + j].pole > 0 ? r : b).Add(Ns9Draw.Box(x, 0, 0, Half, 0.56, 0.3)); letters[l].Visible = true; letters[l].Text = poles[i + j].pole > 0 ? "N" : "S"; letters[l++].At = new V3(x, 0, -0.18);
            }
            red.Boxes(r); blue.Boxes(b);
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 0.35 : 0.2, 0, phone ? 14.2 : 15.2, 0, 2);
            int w = way.Index; if (w > 0 && steps.Done > 0) { double to = w == 1 ? 0.75 : 2.3; gap = Ease(gap, to, 1.2, dt); if (Math.Abs(gap - to) < 0.02) gap = to; }
            if (drawnWay != w || Math.Abs(drawnGap - gap) > 0.06 || gap != drawnGap && (gap == 0.75 || gap == 2.3)) Draw();
            lines.Visible = heads.Visible = show; lines.At = new V3(0, 0, 0.05); heads.At = new V3(0, 0, 0.0);
            move.Text = w == 0 || steps.Done == 0 ? "" : w == 1 ? "They attract each other" : "They repel each other";
            bool on = show; rim.Visible = dial.Visible = needleN.Visible = needleS.Visible = grip.Visible = on; double a = 0; if (on) { var f = Field(w, gap, compass); a = Math.Atan2(f.Y, f.X) * 180 / Math.PI; }
            grip.At = compass + new V3(0, -0.02, -0.5); rim.At = compass + new V3(0, 0, -0.3); dial.At = compass + new V3(0, 0, -0.32); needleN.At = needleS.At = compass + new V3(0, 0, -0.34); needleN.Turn = needleS.Turn = new V3(0, 0, a);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Pick("Poles", 1, "The south poles of two magnets face each other. What happens?", "Like poles repel, unlike poles attract.", "The magnets repel each other", ("The magnets attract each other", "like-attract", "The two poles are the same."), ("Nothing happens, because only north poles are magnetic", "north-only", "Both poles of a magnet are magnetic.")));
            Questions.Add(Ns9Ask.Table("Drawing a field", 3, "A learner draws the magnetic field of a bar magnet. Complete the rules for the drawing.", "From north to south, never crossing, and closest together at the poles: one mark for each.", new[] { "Rule" },
                new[] { "The arrows point from the [0] pole to the [1] pole.", "The lines [2]." }, Ns9Ask.Gap("Think of the red end of the compass.", "north", "south"), Ns9Ask.Gap("Think of the red end of the compass.", "south", "north"), Ns9Ask.Gap("A compass can't point in two directions.", "never cross each other", "cross at the poles", "cross in the middle")));
            Questions.Add(Ns9Ask.Pick("Strength of the field", 2, "How can you see from a drawing where a magnetic field is strong?", "Lines that are close together show a strong field. That is at the poles.", "The field lines are close together there", ("The field lines are far apart there", "wide-strong", "Look at the lines far away from the magnet. Is the field strong there?"), ("The field lines are longer there", "long", "The length of a line says nothing about the strength."), ("The arrows are red there", "colour", "The colour is only a choice of the drawer.")));
            Questions.Add(Ns9Ask.Pick("Magnetic materials", 1, "Which group has only things that a magnet attracts?", "Iron, nickel and cobalt are magnetic, and so is most steel. Copper, aluminium and gold are metals, but a magnet doesn't attract them.", "An iron nail, a steel pin and a nickel ring", ("An iron nail, a copper wire and a steel pin", "all-metals", "Not every metal is magnetic. Look at the copper."), ("A gold ring, a copper wire and a silver spoon", "all-metals", "None of these three is magnetic."), ("An aluminium can, a steel pin and an iron nail", "all-metals", "Look at the aluminium.")));
            Questions.Add(Ns9Ask.Pick("The Earth's field", 2, "Why does the needle of a compass turn until it points north?", "The Earth has a magnetic field, as if there were a large bar magnet inside it. The needle is a small magnet.", "The needle is a small magnet, and the Earth's magnetic field turns it", ("The force of gravity pulls the needle to the north", "gravity", "Gravity pulls down, not to the north."), ("There is a large iron mountain at the North Pole", "iron-mountain", "The field comes from inside the Earth."), ("The needle is electrically charged", "charge", "A compass needle is magnetised, not charged.")));
        }
    }
}
