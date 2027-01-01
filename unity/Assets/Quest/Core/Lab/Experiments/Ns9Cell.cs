using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, cells: a quarter of the Term 1 marks. Only 6 % of South African learners could give two differences between plant and animal
    /// cells (see docs/natural-sciences-grade-9-plan.md). The learner builds each cell from the jobs of its parts, and then sorts what
    /// belongs to one cell or to both.
    /// </summary>
    public class Ns9BuildCell : Experiment, IGrade9
    {
        public static readonly string[] Parts = { "Cell membrane", "Cytoplasm", "Nucleus", "Mitochondria", "Vacuole", "Cell wall", "Chloroplasts" };
        static readonly string[] Jobs = { "It is the thin layer that controls what goes into the cell and out of it", "It is the jelly in which most of the reactions of the cell happen", "It controls the cell and holds the DNA", "They set energy free from food, in respiration", "It stores water and other substances", "It is a stiff layer outside the membrane that gives the cell its shape", "They are green, and they use sunlight to make food" };
        static readonly string[] Said = { "the cell membrane lets some substances through and keeps others out", "the cytoplasm fills the cell, and the other parts lie in it", "the nucleus controls the cell. Its DNA carries the plan for the whole body", "respiration happens in the mitochondria: they set energy free", "a vacuole stores water. Animal cells have small ones, and a plant cell has one large one", "the cell wall is stiff, because it has cellulose in it. Only the plant cell has one here", "chloroplasts have green chlorophyll in them, and photosynthesis happens there" };
        static readonly int[][] Needs = { new[] { 0, 1, 2, 3, 4 }, new[] { 5, 0, 1, 2, 3, 4, 6 } };
        LabChoice job; Ns9Steps steps; readonly Shape[][] bits = { new Shape[7], new Shape[7] }; readonly List<Shape>[] extra = { new List<Shape>(), new List<Shape>() }; readonly Sign[] names = new Sign[7]; readonly Shape[] leads = new Shape[7]; readonly Sign[] title = new Sign[2]; double t; int solved, drawn = -1; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-build-cell";
        public override string Title => "Build a cell, part by part";
        public override string Topic => "Cells as the basic units of life";
        public override string Subject => "Life";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Build an animal cell and a plant cell from the jobs of their parts, and say how the two are different.";
        public override string[] Method => new[] { "Read the job. Choose the part that does it, and it appears in the cell.", "Build the animal cell first, then the plant cell.", "Tell them apart: say which parts belong to one cell only.", "Draw both cells in your book from memory, with labels and a heading." };
        public override string Model => "Real cells are not flat, and they have no bright colours: scientists stain them to see the parts. Most cells are too small to see without a microscope. Root cells of a plant have no chloroplasts, because they get no light.";
        public override string[] DataSheet => new[] { "Cells → tissues → organs → systems → organism", "Most animal and plant cells are smaller than 0,1 mm" };
        public Ns9Steps Steps => steps; public int Solved => solved;

        static List<V3> Round(double x, double y, double rx, double ry, double square, double bump, double z) => Enumerable.Range(0, 60).Select(i => { double a = -2 * Math.PI * i / 60, c = Math.Cos(a), s = Math.Sin(a), k = Math.Pow(Math.Pow(Math.Abs(c), square) + Math.Pow(Math.Abs(s), square), -1 / square) * (1 + bump * Math.Sin(3 * a + 0.6) + bump * 0.7 * Math.Sin(5 * a)); return new V3(x + rx * k * c, y + ry * k * s, z); }).ToList();
        static (List<V3> p, List<int> t) Fan(IEnumerable<List<V3>> rounds) { var p = new List<V3>(); var t = new List<int>(); foreach (var r in rounds) { int n = p.Count; p.Add(r.Aggregate(V3.Zero, (a, b) => a + b) * (1.0 / r.Count)); p.AddRange(r); for (int k = 0; k < r.Count; k++) t.AddRange(new[] { n, n + 1 + k, n + 1 + (k + 1) % r.Count }); } return (p, t); }
        Shape Blob(string colour, params List<V3>[] rounds) { var (p, t3) = Fan(rounds); return Scene.Shape(colour, 1, true).Set(p, t3); }

        protected override void Build()
        {
            Scene.Room = ""; foreach (int plant in new[] { 0, 1 })
            {
                var b = bits[plant]; double sq = plant == 1 ? 6 : 2, bump = plant == 1 ? 0 : 0.035, w = plant == 1 ? 3.0 : 2.75, h = plant == 1 ? 2.5 : 2.35; if (plant == 1) b[5] = Blob("65A30D", Round(0, 3, w + 0.28, h + 0.28, 7, 0, 0.30)); b[0] = Blob(plant == 1 ? "166534" : "BE5A83", Round(0, 3, w, h, sq, bump, 0.25)); extra[plant].Add(Blob("FFFFFF", Round(0, 3, w - 0.1, h - 0.1, sq, bump, 0.2))); b[1] = Blob(plant == 1 ? "DCFCE7" : "FCE7F3", Round(0, 3, w - 0.1, h - 0.1, sq, bump, 0.15));
                double nx = plant == 1 ? -2.05 : 0.25, ny = plant == 1 ? 1.75 : 3.25; b[2] = Blob("7C3AED", Round(nx, ny, plant == 1 ? 0.52 : 0.8, plant == 1 ? 0.52 : 0.75, 2, 0, -0.05)); extra[plant].Add(Blob("C4B5FD", Round(nx + 0.1, ny + 0.1, 0.2, 0.18, 2, 0, -0.1)));
                b[3] = Blob("EA580C", (plant == 1 ? new[] { (2.3, 4.85), (-2.2, 2.75), (0.4, 0.98) } : new[] { (-1.6, 4.1), (1.75, 2.3), (-0.6, 1.5), (1.3, 4.5) }).Select(q => Round(q.Item1, q.Item2, 0.36, 0.17, 2, 0, -0.05)).ToArray()); b[4] = plant == 1 ? Blob("93C5FD", Round(0.35, 3.05, 1.75, 1.45, 3.5, 0, 0)) : Blob("93C5FD", new[] { (-1.7, 2.6), (1.9, 3.5), (0.5, 1.5) }.Select(q => Round(q.Item1, q.Item2, 0.24, 0.24, 2, 0, -0.05)).ToArray());
                if (plant == 1) b[6] = Blob("16A34A", new[] { (-2.3, 4.6), (-1.2, 5.0), (0.3, 5.05), (2.5, 3.6), (2.5, 2.2), (1.7, 0.98), (-0.8, 0.95) }.Select(q => Round(q.Item1, q.Item2, 0.4, 0.22, 2, 0, -0.05)).ToArray());
            }
            for (int i = 0; i < 7; i++) { names[i] = Scene.Label("", 0, 0, -0.6, 0.27); leads[i] = Scene.Shape("334155", 1, true); } for (int i = 0; i < 2; i++) title[i] = Scene.Label(i == 0 ? "Animal cell" : "Plant cell", 0, 6.15, -0.5, 0.36, "7C2D12");
            job = Choice("job", "What to do", new[] { "Animal cell", "Plant cell", "Tell them apart" }, Open); steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(job.Index); return steps.Went; } }; Button("next", "Next", () => { job.Index = (job.Index + 1) % 3; Open(); }, true).Visible = () => steps.Finished; Open(); Ask();
        }

        void Open()
        {
            if (job.Index < 2) { var need = Needs[job.Index]; steps.Begin(need.Select((k, i) => { var others = Enumerable.Range(0, 7).Where(o => o != k).OrderBy(_ => Random.Next()).Take(2); return Ns9Steps.Move($"{Jobs[k]}. Which part is this?", Said[k], Parts[k], others.Select(o => (Parts[o], Parts[o] + ": " + Ns9Draw.Low(Jobs[o]) + ".")).ToArray()); }), job.Index == 0 ? "An animal cell." : "A plant cell."); return; }
            var three = new[] { "Only the plant cell", "Only the animal cell", "Both cells" }; Ns9Move Who(string what, int right, string line, string a, string b) => Ns9Steps.Ordered(what, line, three, right, i => i == (right == 0 ? 1 : 0) ? a : b);
            steps.Begin(new[]
            {
                Who("Which cell has a cell wall?", 0, "only the plant cell has a cell wall. An animal cell has only a membrane", "Look at the outside of the animal cell. Is there a stiff layer?", "Look for a thick green border. Only one cell has it."),
                Who("Which cell has a nucleus?", 2, "both have a nucleus", "Look for the purple part in both cells.", "There is a purple part in the other cell too."),
                Who("Which cell has chloroplasts?", 0, "only the plant cell has them. Animals can't make their own food: they have to eat", "The green parts make food from sunlight. Do animals do that?", "Look for the green parts. Are they in both?"),
                Who("Which cell has mitochondria?", 2, "both need energy, so both have mitochondria", "Look for the small orange parts in both cells. Plants need energy too.", "The other cell needs energy too. Look for the small orange parts."),
                Ns9Steps.Move("How are the vacuoles different?", "the plant cell has one large vacuole that keeps the cell firm, and the animal cell has a few small ones", "The plant cell has one large one, and the animal cell has small ones", ("The animal cell has one large one, and the plant cell has none", "Look at the blue parts again."), ("There is no difference", "Compare the sizes of the blue parts.")),
                Ns9Steps.Move("Many cells of the same kind work together, such as muscle cells. What is that called?", "cells make tissues, tissues make organs, and organs make systems", "A tissue", ("An organ", "An organ, such as the heart, is made of several tissues."), ("An organism", "An organism is the whole living thing."))
            });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560, both = job.Index == 2; int d = steps.Done; t += dt; Scene.Look(0, phone ? 3.2 : 3.1, 0, phone ? both ? 22 : 18.5 : both ? 19 : 17.5, 0, 0);
            for (int c = 0; c < 2; c++)
            {
                bool here = both || job.Index == c; var at = new V3(both ? c == 0 ? -3.6 : 3.6 : 0, both ? 0.3 : 0, 0); title[c].Visible = here; title[c].At = new V3(at.X, both ? 6.75 : 6.25, -0.5); var need = Needs[c];
                for (int k = 0; k < 7; k++) if (bits[c][k] != null) { bits[c][k].Visible = here && (both || Array.IndexOf(need, k) < d); bits[c][k].At = at; }
                bool inside = bits[c][0].Visible; extra[c][0].Visible = inside; extra[c][1].Visible = bits[c][2].Visible; foreach (var x in extra[c]) x.At = at;
            }
            int j = Math.Min(job.Index, 1); if (drawn != job.Index) { drawn = job.Index; for (int k = 0; k < 7; k++) { var (lx, ly, tx, ty) = Lead(j, k); names[k].At = new V3(lx, ly, -0.6); names[k].Text = Parts[k]; leads[k].Strips(new[] { (new V3(lx, ly, -0.3), new V3(tx, ty, -0.3)) }, 0.035, new V3(0, 0, -1)); } }
            for (int k = 0; k < 7; k++) names[k].Visible = leads[k].Visible = !both && bits[j][k] != null && bits[j][k].Visible;
        }
        /// <summary>Where the name stands, and where its line ends.</summary>
        static (double, double, double, double) Lead(int plant, int k) => plant == 0 ? k == 0 ? (-5.0, 5.0, -1.9, 4.7) : k == 1 ? (-5.0, 3.5, -1.3, 3.3) : k == 2 ? (5.0, 3.1, 0.6, 3.1) : k == 3 ? (5.0, 5.0, 1.4, 4.5) : (-5.0, 1.9, -1.75, 2.55)
            : k == 5 ? (-5.0, 5.3, -3.15, 4.9) : k == 0 ? (-5.0, 4.0, -2.96, 3.9) : k == 1 ? (-5.0, 2.9, -1.75, 3.6) : k == 2 ? (-5.0, 1.5, -2.2, 1.7) : k == 3 ? (5.0, 5.0, 2.4, 4.85) : k == 4 ? (5.0, 3.0, 1.2, 3.0) : (5.0, 1.3, 2.45, 2.15);

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Parts and jobs", 4, "Which part of the cell does each job?", "Nucleus, mitochondria, chloroplasts and membrane.", new[] { "Job", "Part" }, new[] { "Controls the cell | [0]", "Sets energy free from food | [1]", "Makes food with sunlight | [2]", "Controls what goes in and out | [3]" }, Ns9Ask.Gap("The DNA is in it.", "Nucleus", "Vacuole", "Cytoplasm"), Ns9Ask.Gap("Respiration happens there.", "Mitochondria", "Chloroplasts", "Cell wall"), Ns9Ask.Gap("They are green.", "Chloroplasts", "Mitochondria", "Nucleus"), Ns9Ask.Gap("It is a thin layer round the cytoplasm.", "Cell membrane", "Cell wall", "Vacuole")));
            Questions.Add(Ns9Ask.Table("Two differences", 4, "Complete the table of differences.", "Cell wall, chloroplasts and one large vacuole: only in the plant cell.", new[] { "Part", "Plant cell", "Animal cell" }, new[] { "Cell wall | [0] | [1]", "Vacuole | [2] | [3]" }, Ns9Ask.Gap("The plant cell has a stiff shape.", "Has one", "Has none"), Ns9Ask.Gap("An animal cell has only a membrane on the outside.", "Has none", "Has one"), Ns9Ask.Gap("It fills most of the cell.", "One large one", "Small ones, or none"), Ns9Ask.Gap("They are tiny here.", "Small ones, or none", "One large one")));
            Questions.Add(Ns9Ask.Order("From small to large", 4, "Put these in order, from the smallest to the largest.", "Cell, tissue, organ, system, organism.", new[] { "Muscle cell", "Muscle tissue", "Heart", "Circulatory system", "Human being" }));
            Questions.Add(Ns9Ask.Pick("Root cells", 2, "Why do the root cells of a maize plant have no chloroplasts?", "Chloroplasts need light to make food, and there is none under the ground.", "It is dark under the ground, so they could not make food there", ("Roots are not alive", "alive", "Roots grow, so their cells are alive."), ("Roots belong to an animal", "animal", "Maize is a plant."), ("Root cells have no cell wall", "wall", "They do have one. Think of the job of a chloroplast.")));
        }
    }
}
