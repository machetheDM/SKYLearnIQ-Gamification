using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, vectors and scalars. Five of the six Grade 10 Paper 1s counted in docs/physical-sciences-grade-10-plan.md ask for a
    /// resultant in one dimension, about 6 of 100 marks: forces on a crate in a line, or a walk there and back that needs the distance
    /// and the displacement. The marks go to a direction chosen as positive, the sum with signs, and a resultant with its direction.
    /// The board draws the vectors head to tail on a number line and the resultant from the first tail to the last head.
    /// Each wrong choice is a slip the memos name, with its own help.
    /// </summary>
    public class VectorsInLine : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public static readonly string[] Kinds = { "Forces in a line", "A walk: distance and displacement" };
        public readonly List<double> Parts = new List<double>(); public readonly List<Move> Steps = new List<Move>(); int done, tries;
        Plane plane; readonly List<Outline> arrows = new List<Outline>(); readonly List<Name> tags = new List<Name>(); Outline result; Name resultTag, title; LabChoice kind, pick;

        public override string Id => "vectors-in-line";
        public override string Title => "Vectors in a line: the resultant with its direction";
        public override string Topic => "Vectors and scalars";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Add vectors that act in one line, with a direction chosen as positive, to find the resultant and its direction, and tell distance from displacement.";
        public override string[] Method => new[]
        {
            "Choose forces or a walk. Read the vectors on the number line.",
            "Choose the answer to each step. A wrong choice gives help. The board draws the resultant when you find it.",
            "Record it, then press New vectors."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The vectors: their sizes and directions"), ("Dependent", "The resultant and its direction"), ("Controlled", "All the vectors act in one line") };
        public override string[] Safety => new[] { "Nothing to look out for: the vectors are drawn." };
        public override string Model => "Each vector is drawn to scale as an arrow. Arrows to the right are east (or right); arrows to the left are west (or left).";
        public override string[] DataSheet => new[] { "Resultant: the single vector that has the same effect as all the vectors together", "Choose one direction as positive; vectors the other way are negative" };

        public int Done => done; public bool Solved => done == Steps.Count; public int KindNow => kind.Index;
        public double Resultant => Parts.Sum(); public double Distance => Parts.Sum(Math.Abs);
        string Unit => kind.Index == 0 ? "N" : "m"; string Pos => kind.Index == 0 ? "right" : "east"; string Neg => kind.Index == 0 ? "left" : "west";
        string Dir(double v) => v > 0 ? Pos : Neg;
        string Size(double v) => Num(Math.Abs(v)) + " " + Unit;

        protected override void Build()
        {
            Scene.Look(0, 1.9, 0, 8.8, 0, 2);
            plane = new Plane(Scene, -12, 12, -1, 5.5, 0.23, 0.42, new V3(0, 0.55, 0)) { Grid = false, Numbers = true, Axes = true, BoardAlpha = 0.97, NameX = "", NameY = "", StepX = 2, StepY = 100 };
            for (int i = 0; i < 4; i++) { var a = plane.Line("2563EB"); a.Arrow = true; a.Pixels = 4; arrows.Add(a); var t = plane.Name("", 0, 0, 45, "1D4ED8"); t.Middle = true; t.Pixels = 14; tags.Add(t); }
            result = plane.Line("DC2626"); result.Arrow = true; result.Pixels = 5; resultTag = plane.Name("", 0, 0.55, 45, "B91C1C"); resultTag.Middle = true; resultTag.Pixels = 15;
            title = plane.Name("", 0, 5.0, 45, "0F172A"); title.Middle = true; title.Pixels = 15;
            kind = Choice("kind", "Problem", Kinds, Fresh);
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Chosen, true).Visible = () => !Solved;
            Button("new", "New vectors", Fresh, true).Visible = () => Solved;
            Read("Steps done", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Problem"), new Column("Resultant"), new Column("Distance") }; Table.Needed = 2;
            Fresh(); Ask();
        }

        void Add(string ask, string line, string right, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList();
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = all.FindIndex(x => x.Item2 == ""), Help = all.Select(x => x.Item2).ToArray() });
        }

        void Fresh()
        {
            for (int i = 0; i < 200; i++)
            {
                Parts.Clear(); int n = kind.Index == 0 ? Random.Next(2, 5) : 2;
                for (int k = 0; k < n; k++) Parts.Add((Random.Next(2) == 0 ? 1 : -1) * Random.Next(2, 10));
                if (kind.Index == 1 && Math.Sign(Parts[0]) == Math.Sign(Parts[1])) Parts[1] = -Parts[1];
                double run = 0, lo = 0, hi = 0; foreach (var p in Parts) { run += p; lo = Math.Min(lo, run); hi = Math.Max(hi, run); }
                if (Resultant != 0 && lo >= -11 && hi <= 11 && Parts.Any(p => p > 0) && Parts.Any(p => p < 0) && (i > 150 || !Recorded())) break;
            }
            Steps.Clear(); done = 0;
            string sum = string.Join(" + ", Parts.Select(p => p > 0 ? Num(p) : "(" + Num(p) + ")"));
            if (kind.Index == 0)
            {
                Add("1. Choose a positive direction", $"Take {Pos} as positive: forces to the {Neg} are negative.", $"To the {Pos} is positive, to the {Neg} negative",
                    ("Every force is positive", "Forces in opposite directions work against each other: give them opposite signs."));
                Add("2. Add the forces with their signs", $"F(net) = {sum} = {Num(Resultant)} N", Num(Resultant) + " N",
                    (Num(Distance) + " N", "That adds the sizes only. Forces to the left take away from forces to the right."),
                    (Num(-Resultant) + " N", $"Keep {Pos} as positive, as you chose."));
                Add("3. The resultant force", $"The resultant is {Size(Resultant)} to the {Dir(Resultant)}.", $"{Size(Resultant)} to the {Dir(Resultant)}",
                    ($"{Size(Resultant)} to the {Dir(-Resultant)}", $"The sign gives the direction: {(Resultant > 0 ? "positive" : "negative")} means to the {Dir(Resultant)}."),
                    ($"{Size(Resultant)}", "A vector needs its direction too."));
            }
            else
            {
                Add("1. The distance walked", $"Distance = {Num(Math.Abs(Parts[0]))} + {Num(Math.Abs(Parts[1]))} = {Num(Distance)} m: a scalar, the whole path.", Num(Distance) + " m",
                    (Num(Math.Abs(Resultant)) + " m", "That is the displacement. Distance is the whole length of the path."),
                    (Num(Math.Abs(Parts[0])) + " m", "Add both parts of the walk."));
                Add("2. The displacement, with signs", $"Δx = {sum} = {Num(Resultant)} m (east positive)", Num(Resultant) + " m",
                    (Num(Distance) + " m", "The walk back undoes part of the walk there: subtract it."), (Num(-Resultant) + " m", "Keep east positive."));
                Add("3. The displacement as a vector", $"The displacement is {Size(Resultant)} {Dir(Resultant)}: from the start to the end, in a straight line.", $"{Size(Resultant)} {Dir(Resultant)}",
                    ($"{Size(Resultant)} {Dir(-Resultant)}", "The displacement points from the start to where the walk ends."), ($"{Num(Distance)} m {Dir(Resultant)}", "Displacement is only from the start to the end."));
            }
            if (Steps.Any(m => m.Options.Distinct().Count() < m.Options.Length) && tries++ < 50) { Fresh(); return; }
            tries = 0; Offer();
            Message = kind.Index == 0 ? $"{Parts.Count} forces act on a crate in a line. Find the resultant force." : $"A learner walks {Size(Parts[0])} {Dir(Parts[0])}, then {Size(Parts[1])} {Dir(Parts[1])}. Find the distance and the displacement.";
        }

        void Offer() { if (Solved) return; var m = Steps[done]; pick.Label = m.Ask; pick.Options = m.Options; pick.Index = 0; }

        void Chosen()
        {
            if (Solved) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = m.Line + (Solved ? "  Done. Record it, or press New vectors." : ""); Offer();
        }

        protected override void Tick(double dt)
        {
            double run = 0;
            for (int i = 0; i < 4; i++)
            {
                bool on = i < Parts.Count; double y = 1.4 + 0.85 * i, p = on ? Parts[i] : 0;
                arrows[i].Points = on ? new[] { (run, y), (run + p, y) } : new (double, double)[0];
                tags[i].Text = on ? (kind.Index == 0 ? $"F{"₁₂₃₄"[i]} = {Size(p)}" : $"{Size(p)} {Dir(p)}") : ""; tags[i].To(run + p / 2, y + 0.42);
                run += p;
            }
            bool shown = Solved; result.Points = shown ? new[] { (0.0, 0.5), (Resultant, 0.5) } : new (double, double)[0];
            resultTag.Text = shown ? (kind.Index == 0 ? "F(net) = " : "Δx = ") + $"{Size(Resultant)} {(kind.Index == 0 ? "to the " : "")}{Dir(Resultant)}" : ""; resultTag.To(Resultant / 2, 0.95);
            title.Text = kind.Index == 0 ? "Forces head to tail (N)" : "The walk, head to tail (m)";
        }

        (string r, string d) Row() => ($"{Size(Resultant)} {(kind.Index == 0 ? "to the " : "")}{Dir(Resultant)}", kind.Index == 1 ? Num(Distance) + " m" : "-");
        bool Recorded() { var (r, d) = Row(); return Table.Rows.Any(x => x[0].Text == Kinds[kind.Index] && x[1].Text == r && x[2].Text == d); }

        protected override Cell[] Measure()
        {
            if (!Solved) { Message = "Finish the steps first."; return null; }
            var (r, d) = Row();
            if (Recorded()) { Message = "This one is recorded already. Press New vectors."; return null; }
            return new Cell[] { Kinds[kind.Index], r, d };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A vector in words", Marks = 2, Ask = "Which statement defines a vector?",
                Options = new[] { "A physical quantity with both magnitude and direction", "A physical quantity with magnitude only", "Any quantity that can be measured", "A quantity that is always positive" },
                Why = "Force, displacement, velocity and acceleration are vectors. Mass, distance, speed, time and energy are scalars.",
                Slips = { new Slip { Option = 1, Code = "scalar", Help = "That is a scalar." } }
            });
            Questions.Add(new Question
            {
                Concept = "Scalars and vectors", Marks = 1, Ask = "Which of these is a scalar?",
                Options = new[] { "Distance", "Displacement", "Force", "Velocity" },
                Why = "Distance has only a size. Displacement, force and velocity each have a direction too.",
                Slips = { new Slip { Option = 1, Code = "displacement", Help = "Displacement has a direction: from the start to the end." } }
            });
            double f1 = new[] { 12.0, 15, 20 }[Random.Next(3)], f2 = new[] { 5.0, 7, 8 }[Random.Next(3)], f3 = new[] { 3.0, 4 }[Random.Next(2)];
            Questions.Add(new Question
            {
                Concept = "The resultant of three forces", Marks = 3, Unit = "N",
                Ask = $"Forces of {Num(f1)} N to the right, {Num(f2)} N to the left and {Num(f3)} N to the left act on a crate. Calculate the size of the resultant force.",
                Answer = () => f1 - f2 - f3,
                Working = () => new[] { "Take right as positive.", $"F(net) = {Num(f1)} + (−{Num(f2)}) + (−{Num(f3)}) = {Num(f1 - f2 - f3)} N, to the right" },
                Why = "Forces to the left take away from forces to the right.",
                Slips = { new Slip { Value = () => f1 + f2 + f3, Code = "all-positive", Help = "Forces to the left are negative." } }
            });
            double a = new[] { 6.0, 8, 10 }[Random.Next(3)], b = new[] { 2.0, 3, 4 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Distance in a walk", Marks = 2, Unit = "m",
                Ask = $"A dog runs {Num(a)} m east and then {Num(b)} m west. Calculate the distance it runs.",
                Answer = () => a + b, Working = () => new[] { $"Distance = {Num(a)} + {Num(b)} = {Num(a + b)} m" },
                Why = "Distance is the length of the whole path, whatever the direction.",
                Slips = { new Slip { Value = () => a - b, Code = "displacement", Help = "That is the displacement. Distance counts the whole path." } }
            });
            Questions.Add(new Question
            {
                Concept = "The resultant in words", Marks = 2, Ask = "What is a resultant vector?",
                Options = new[] { "The single vector that has the same effect as all the original vectors together", "The largest of the vectors", "The vector that balances all the others", "The sum of the sizes of the vectors" },
                Why = "The resultant replaces all the vectors. The vector that balances them (the equilibrant) is the same size, in the opposite direction.",
                Slips = { new Slip { Option = 2, Code = "equilibrant", Help = "That is the equilibrant." }, new Slip { Option = 3, Code = "sizes", Help = "Directions matter: vectors the other way take away." } }
            });
        }
    }
}
