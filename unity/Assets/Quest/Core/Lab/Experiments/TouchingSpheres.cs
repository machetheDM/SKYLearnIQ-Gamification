using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, electrostatics. Every Grade 10 Paper 1 counted in docs/physical-sciences-grade-10-plan.md has two identical metal
    /// spheres on insulating stands that touch and then separate, about 12 of 100 marks. The questions come in the same order: the
    /// charge on each sphere afterwards, the number of electrons that moved (n = ΔQ/e), and which way they moved; now and then the
    /// charge one sphere had before, worked back from the charge after, or a third sphere touched in turn. The learner touches the
    /// spheres, watches them share, and takes each step as a choice. Each wrong choice is a slip the memos name, with its own help.
    /// </summary>
    public class TouchingSpheres : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public static readonly string[] Kinds = { "Two spheres touch", "The charge before", "Three spheres in turn" };
        public const double E = 1.6e-19;
        public double QA, QB, QC, Q1, Q2; public readonly List<Move> Steps = new List<Move>(); int done, tries;
        ElectrostaticsBall a, b, c; Sign board; LabChoice kind, pick; double clock = -1; public bool Touched { get; private set; }

        public override string Id => "touching-spheres";
        public override string Title => "Touching spheres: sharing charge and counting electrons";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Let identical charged spheres touch and separate, find the charge on each, the number of electrons that moved and which way, and work back to a charge before contact.";
        public override string[] Method => new[]
        {
            "Choose a kind of problem. Read the charges on the spheres.",
            "Press Touch: the spheres touch and separate.",
            "Choose the answer to each step. A wrong choice gives help.",
            "When the steps are done, record the result and press New charges."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The charges on the spheres before they touch"), ("Dependent", "The charge on each after they separate, and the electrons that move"), ("Controlled", "The spheres are identical, and the stands insulate them") };
        public override string[] Safety => new[] { "Touch the spheres only by their insulating stands: your hand would let charge flow to earth.", "A large charge can give a small shock. Use a small source." };
        public override string Model => "The spheres are identical, so the total charge shares equally between them. No charge leaks into the air or the stands. Only electrons move: the protons stay in the nuclei.";
        public override string[] DataSheet => new[] { "Q = (Q<sub>1</sub> + Q<sub>2</sub>)/2 for identical spheres", "n = ΔQ/e", "e = 1,6 × 10⁻¹⁹ C", "1 nC = 10⁻⁹ C" };

        public int Done => done; public bool Solved => done == Steps.Count; public int KindNow => kind.Index;
        /// <summary>The number of electrons in a change of charge given in nC.</summary>
        public static double Electrons(double nC) => Math.Abs(nC) * 1e-9 / E;
        static string Nc(double q) => (q > 0 ? "+" : "") + Num(q) + " nC";
        static string Count(double n) => n == 0 ? "0" : ElectrostaticsText.Sci(n);

        protected override void Build()
        {
            Scene.Look(0, 1.15, 0, 9.4, 4, 10);
            a = new ElectrostaticsBall(Scene, "A"); b = new ElectrostaticsBall(Scene, "B"); c = new ElectrostaticsBall(Scene, "C");
            foreach (var x in new[] { a, b, c }) x.Name.Size = 0.27;
            board = Scene.Label("", 0, 2.25, 0, 0.17, "0F172A");
            kind = Choice("kind", "Problem", Kinds, () => { Make(); });
            Button("touch", "Touch and separate", Touch, true).Visible = () => !Touched && clock < 0;
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => Touched && !Solved;
            Button("check", "Check this step", Chosen, true).Visible = () => Touched && !Solved;
            Button("new", "New charges", () => { Make(); }, true).Visible = () => Solved;
            Read("Steps done", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Problem"), new Column("Charge after", "nC", 1), new Column("Electrons moved") }; Table.Needed = 2;
            Make(); Ask();
        }

        void Make()
        {
            for (int i = 0; i < 400; i++)
            {
                QA = Random.Next(-9, 10); QB = Random.Next(-9, 10); QC = Random.Next(-9, 10);
                Q1 = (QA + QB) / 2; Q2 = (Q1 + QC) / 2;
                bool even = Q1 == Math.Round(Q1) && (kind.Index < 2 || Q2 == Math.Round(Q2));
                if (even && QA != 0 && QA != QB && QB != 0 && Q1 != 0 && (kind.Index < 2 || (QC != Q1 && Q2 != 0))) break;
            }
            Steps.Clear(); done = 0; Touched = false; clock = -1;
            if (kind.Index == 0) Two(); else if (kind.Index == 1) Before(); else Three();
            if (Steps.Any(m => m.Options.Distinct().Count() < m.Options.Length) && tries++ < 60) { Make(); return; }
            tries = 0; Offer();
            Message = kind.Index == 0 ? $"A has {Nc(QA)} and B has {Nc(QB)}. Press Touch." :
                      kind.Index == 1 ? $"A has {Nc(QA)}. After A and B touch and separate, each has {Nc(Q1)}. Press Touch to see it." :
                      $"A has {Nc(QA)}, B has {Nc(QB)} and C has {Nc(QC)}. B touches A, then C. Press Touch.";
        }

        void Add(string ask, string line, string right, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList();
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = all.FindIndex(x => x.Item2 == ""), Help = all.Select(x => x.Item2).ToArray() });
        }

        void Electrons(string who, string other, double before, double after)
        {
            double dq = after - before, n = Electrons(dq);
            Add("3. The number of electrons transferred", $"n = ΔQ/e = {Num(Math.Abs(dq))} × 10⁻⁹/1,6 × 10⁻¹⁹ = {Count(n)}", Count(n),
                (Count(Electrons(after)), "Use the change in charge of one sphere, not the charge it ends with."),
                (ElectrostaticsText.Sci(Math.Abs(dq) * 1e-9 * E), "n = ΔQ/e: divide by the charge of an electron."));
            // A sphere whose charge rises (grows more positive) lost electrons.
            string right = dq > 0 ? $"From {who} to {other}" : $"From {other} to {who}", wrong = dq > 0 ? $"From {other} to {who}" : $"From {who} to {other}";
            Add("4. Which way the electrons move", $"{who}'s charge {(dq > 0 ? "rises" : "falls")}, so {who} {(dq > 0 ? "lost" : "gained")} electrons: they move {right.ToLowerInvariant().Replace("from a", "from A").Replace("from b", "from B").Replace("from c", "from C").Replace("to a", "to A").Replace("to b", "to B").Replace("to c", "to C")}.", right,
                (wrong, $"{who} went from {Nc(before)} to {Nc(after)}. A sphere that becomes more positive has lost electrons."),
                ("Protons move the other way", "Only electrons move. The protons stay in the nuclei."));
        }

        void Two()
        {
            Add("1. The charge on each sphere after they separate", $"Q = (Q(A) + Q(B))/2 = ({Nc(QA)} + {Nc(QB)})/2 = {Nc(Q1)}", Nc(Q1),
                (Nc(QA + QB), "The spheres are identical: they share the total equally. Halve it."),
                (Nc(QA - QB == 0 ? 99 : (QA - QB) / 2), "Add the charges with their signs, then halve."),
                (Nc((Math.Abs(QA) + Math.Abs(QB)) / 2), "Keep the signs: a negative charge cancels part of a positive one."));
            Add("2. The change in the charge of A", $"ΔQ(A) = Q(after) − Q(before) = {Nc(Q1)} − ({Nc(QA)}) = {Nc(Q1 - QA)}", Nc(Q1 - QA),
                (Nc(QA - Q1), "ΔQ = final − initial."), (Nc(Q1), "That is the charge after. How much did it change?"));
            Electrons("A", "B", QA, Q1);
        }

        void Before()
        {
            Add("1. The charge on B before they touched", $"Total = 2 × {Nc(Q1)} = {Nc(2 * Q1)}, so Q(B) = {Nc(2 * Q1)} − ({Nc(QA)}) = {Nc(QB)}", Nc(QB),
                (Nc(Q1 - QA), "Each sphere ends with half the total. The total is twice the final charge."),
                (Nc(2 * Q1 + QA), "Subtract A's charge from the total."),
                (Nc(Q1), "That is the charge after touching."));
            Add("2. The change in the charge of B", $"ΔQ(B) = {Nc(Q1)} − ({Nc(QB)}) = {Nc(Q1 - QB)}", Nc(Q1 - QB),
                (Nc(QB - Q1), "ΔQ = final − initial."), (Nc(QB), "That is B's charge before. How much did it change?"));
            Electrons("B", "A", QB, Q1);
        }

        void Three()
        {
            Add("1. The charge on A and B after they separate", $"Q = ({Nc(QA)} + {Nc(QB)})/2 = {Nc(Q1)}", Nc(Q1),
                (Nc(QA + QB), "Identical spheres share the total equally. Halve it."),
                (Nc((QA + QB + QC) / 3), "C isn't touched yet. Only A and B share first."));
            Add("2. The charge on B and C after they separate", $"B now has {Nc(Q1)}: Q = ({Nc(Q1)} + {Nc(QC)})/2 = {Nc(Q2)}", Nc(Q2),
                (Nc((QB + QC) / 2), "B carries its new charge from touching A, not its first charge."),
                (Nc((QA + QB + QC) / 3), "The spheres touch two at a time: B shares with C only."));
            Electrons("C", "B", QC, Q2);
        }

        void Offer() { if (Solved) return; var m = Steps[done]; pick.Label = m.Ask; pick.Options = m.Options; pick.Index = 0; }

        void Touch() { if (Touched || clock >= 0) return; clock = 0; Message = "The spheres touch: electrons flow until they share the charge equally. Then they separate."; }

        void Chosen()
        {
            if (Solved || !Touched) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = m.Line + (Solved ? "  All the steps are done. Record them, or press New charges." : ""); Offer();
        }

        /// <summary>How far B has moved towards the sphere it touches, from 0 to 1, in each of the two touches.</summary>
        (double first, double second) Reach()
        {
            if (clock < 0) return Touched ? (0, 0) : (0, 0);
            double One(double t) => t < 0 ? 0 : t < 0.7 ? t / 0.7 : t < 1.3 ? 1 : t < 2 ? 1 - (t - 1.3) / 0.7 : 0;
            return (One(clock), kind.Index == 2 ? One(clock - 2.2) : 0);
        }

        protected override void Tick(double dt)
        {
            bool three = kind.Index == 2; double H = 1.1, R = 0.36;
            double xa = three ? -1.9 : -1.1, xb = three ? 0 : 1.1, xc = 1.9;
            if (clock >= 0) { clock += dt; if (clock > (three ? 4.3 : 2.1)) { clock = -1; Touched = true; Offer(); Message = "They have separated. Work out the charges, one step at a time."; } }
            var (r1, r2) = Reach();
            double bx = xb + (xa + 2 * R + 0.01 - xb) * Ease(r1) + (xc - 2 * R - 0.01 - xb) * Ease(r2);
            a.Put(new V3(xa, H, 0), 0.62); b.Put(new V3(bx, H, 0), 0.62); c.Put(new V3(xc, H, 0), 0.62);
            c.Ball.Visible = c.Stand.Visible = c.Name.Visible = three;
            bool sharedAB = Touched || (clock >= 0 && clock > 0.9), sharedBC = Touched || (three && clock > 3.1);
            double qa = sharedAB ? Q1 : QA, qb = sharedBC && three ? Q2 : sharedAB ? Q1 : QB, qc = sharedBC && three ? Q2 : QC;
            bool hideB = kind.Index == 1 && !sharedAB;
            bool askAB = kind.Index != 1 && sharedAB && done < 1, askBC = three && sharedBC && done < 2;
            // A charge still to be worked out shows no signs, so the picture doesn't give the answer away.
            a.Charge(askAB ? 0 : (int)Math.Round(qa)); b.Charge(hideB || askAB || askBC ? 0 : (int)Math.Round(qb)); c.Charge(three && !askBC ? (int)Math.Round(qc) : 0);
            a.Name.Text = "A  " + (askAB ? "?" : Nc(qa));
            b.Name.Text = "B  " + (hideB || askAB || askBC ? "?" : Nc(qb));
            c.Name.Text = "C  " + (askBC ? "?" : Nc(qc));
            string start = kind.Index == 1 ? $"Before: A {Nc(QA)}, B ?   After: each {Nc(Q1)}" : $"Before: A {Nc(QA)}, B {Nc(QB)}" + (three ? $", C {Nc(QC)}" : "");
            board.Text = Solved ? Steps.Last().Line : start;
        }

        static double Ease(double t) => t * t * (3 - 2 * t);

        protected override Cell[] Measure()
        {
            if (!Solved) { Message = "Finish the steps first."; return null; }
            double after = kind.Index == 2 ? Q2 : Q1, before = kind.Index == 0 ? QA : kind.Index == 1 ? QB : QC;
            if (Table.Rows.Any(r => r[0].Text == Kinds[kind.Index] && Math.Abs(r[1].Number - after) < 1e-9 && r[2].Text == Count(Electrons(after - before)))) { Message = "This one is recorded already. Press New charges."; return null; }
            return new Cell[] { Kinds[kind.Index], after, Count(Electrons(after - before)) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The principle of conservation of charge", Marks = 2, Ask = "Which statement is the principle of conservation of charge?",
                Options = new[] { "The net charge of an isolated system remains constant", "Charge can be created by rubbing", "Identical spheres always end with zero charge", "Electrons and protons move between objects" },
                Why = "Charge is neither created nor destroyed. Rubbing or touching only moves electrons from one object to another.",
                Slips = { new Slip { Option = 1, Code = "created", Help = "Rubbing moves electrons: it creates no charge." }, new Slip { Option = 3, Code = "protons-move", Help = "Only electrons move." } }
            });
            Questions.Add(new Question
            {
                Concept = "Charge comes in whole electrons", Marks = 2, Ask = "Which of these charges can NOT be the charge on an object?",
                Options = new[] { "2,4 × 10⁻¹⁹ C", "3,2 × 10⁻¹⁹ C", "4,8 × 10⁻¹⁹ C", "1,6 × 10⁻¹⁸ C" },
                Why = "Every charge is a whole number of electron charges, Q = ne. 2,4 × 10⁻¹⁹ C would be 1,5 electrons.",
                Slips = { new Slip { Option = 3, Code = "power", Help = "1,6 × 10⁻¹⁸ C is 10 electrons." } }
            });
            double q = new[] { 4.8, 3.2, 8.0, 6.4 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Counting excess electrons", Marks = 3, Unit = "electrons",
                Ask = $"A sphere has a charge of −{Num(q, 1)} nC. Calculate the number of excess electrons on it.",
                Answer = () => q * 1e-9 / E,
                Working = () => new[] { $"n = Q/e = {Num(q, 1)} × 10⁻⁹/1,6 × 10⁻¹⁹", $"n = {ElectrostaticsText.Sci(q * 1e-9 / E)}" },
                Why = "Each electron carries 1,6 × 10⁻¹⁹ C, so the number of electrons is the charge divided by e.",
                Slips = { new Slip { Value = () => q * 1e-9 * E, Code = "times-e", Help = "n = Q/e: divide." }, new Slip { Value = () => q / E, Code = "no-nano", Help = "Change nC into C first: 1 nC = 10⁻⁹ C." } }
            });
            var pair = new[] { (8.0, -2.0), (10.0, -4.0), (5.0, -1.0), (-8.0, 2.0) }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "The charge after touching", Marks = 2, Unit = "nC",
                Ask = $"Identical spheres with charges of {Nc(pair.Item1)} and {Nc(pair.Item2)} touch and separate. Calculate the charge on each.",
                Answer = () => (pair.Item1 + pair.Item2) / 2,
                Working = () => new[] { $"Q = (Q₁ + Q₂)/2 = ({Nc(pair.Item1)} + {Nc(pair.Item2)})/2 = {Nc((pair.Item1 + pair.Item2) / 2)}" },
                Why = "Identical spheres share the total charge equally.",
                Slips = { new Slip { Value = () => pair.Item1 + pair.Item2, Code = "not-halved", Help = "Share the total between the two: halve it." }, new Slip { Value = () => Math.Sign(pair.Item1) * (Math.Abs(pair.Item1) + Math.Abs(pair.Item2)) / 2, Code = "signs", Help = "Keep the signs: the negative charge cancels part of the positive one." } }
            });
            Questions.Add(new Question
            {
                Concept = "A charged rod and a neutral object", Marks = 2, Ask = "A negatively charged rod attracts small pieces of neutral paper. Why?",
                Options = new[] { "The rod repels electrons in the paper, so the near side becomes positive and is attracted", "The paper is positive", "The rod gives electrons to the paper from a distance", "Neutral objects are always attracted to everything" },
                Why = "The charges in the paper separate (polarise): the near side is positive and closer to the rod, so the attraction is stronger than the repulsion.",
                Slips = { new Slip { Option = 1, Code = "paper-charged", Help = "The paper is neutral: its charges only move apart." }, new Slip { Option = 2, Code = "transfer", Help = "No charge moves across the air gap." } }
            });
        }
    }
}
