using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The detective board: a flow diagram of organic reactions, as in question 4 of Paper 2, with some compounds and some types
    /// of reaction hidden. The conditions on the arrows are the clues. The learner solves it in any order. It grows from two arrows
    /// to six, and every diagram is new.
    /// </summary>
    public class OrganicDetective : OrganicExperiment
    {
        class Edge { public string From, To, Type, Condition; }
        static Edge E(string from, string to, string type, string condition) => new Edge { From = from, To = to, Type = type, Condition = condition };
        const string H2 = "H₂, Pt or Ni catalyst", Water = "H₂O, a little H₃PO₄ as catalyst", Br2 = "Br₂", HBr = "HBr, no water", Acid = "Concentrated H₂SO₄, heat",
            Strong = "Concentrated NaOH in ethanol, strong heat", Dilute = "Dilute NaOH(aq), mild heat", Light = "Halogen, light or heat", Crack = "High temperature and pressure";
        public static readonly string[] Types = { "Hydrogenation", "Hydration", "Halogenation", "Hydrohalogenation", "Dehydration", "Dehydrohalogenation", "Hydrolysis", "Cracking" };
        // Major products only. Every name is one the lab can draw.
        static readonly Edge[] Edges =
        {
            E("ethene", "ethane", "Hydrogenation", H2), E("ethene", "ethanol", "Hydration", Water), E("ethanol", "ethene", "Dehydration", Acid), E("ethene", "1,2-dibromoethane", "Halogenation", Br2),
            E("propene", "propane", "Hydrogenation", H2), E("propene", "propan-2-ol", "Hydration", Water), E("propan-2-ol", "propene", "Dehydration", Acid), E("propene", "1,2-dibromopropane", "Halogenation", Br2),
            E("propane", "1-chloropropane", "Halogenation", Light), E("1-chloropropane", "propan-1-ol", "Hydrolysis", Dilute), E("1-chloropropane", "propene", "Dehydrohalogenation", Strong), E("propan-1-ol", "propene", "Dehydration", Acid),
            E("but-1-ene", "butane", "Hydrogenation", H2), E("but-1-ene", "butan-2-ol", "Hydration", Water), E("but-1-ene", "2-bromobutane", "Hydrohalogenation", HBr),
            E("butane", "2-bromobutane", "Halogenation", Light), E("2-bromobutane", "butan-2-ol", "Hydrolysis", Dilute), E("2-bromobutane", "but-2-ene", "Dehydrohalogenation", Strong),
            E("butan-2-ol", "but-2-ene", "Dehydration", Acid), E("but-2-ene", "butan-2-ol", "Hydration", Water), E("but-2-ene", "2-bromobutane", "Hydrohalogenation", HBr), E("but-2-ene", "butane", "Hydrogenation", H2),
            E("1-chlorobutane", "butan-1-ol", "Hydrolysis", Dilute), E("1-chlorobutane", "but-1-ene", "Dehydrohalogenation", Strong), E("butan-1-ol", "but-1-ene", "Dehydration", Acid),
            E("hexane", "butane", "Cracking", Crack), E("hexane", "ethene", "Cracking", Crack)
        };
        static readonly string[] Letters = { "A", "B", "C", "D", "E", "F", "G" };

        class Board { public string[] Names; public Edge[] Steps; public bool[] KnownBox, KnownType; public bool Done; }
        readonly List<Board> boards = new List<Board>(); Board now; int at;
        readonly Sign[] boxes = new Sign[7], arrows = new Sign[6]; readonly Shape[] lines = new Shape[6];
        readonly LabChoice[] boxChoice = new LabChoice[7], typeChoice = new LabChoice[6];

        public override string Id => "organic-detective";
        public override string Title => "The detective board: solve a flow diagram";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve flow diagrams of organic reactions like a detective: find the hidden compounds and the types of reaction from the clues on the arrows.";
        public override string[] Method => new[]
        {
            "Read the whole diagram first. Which compounds do you know? Often the key is in the middle or at the end.",
            "Read the condition on every arrow. Each condition belongs to one type of reaction.",
            "Count the C atoms. The number stays the same, except in cracking.",
            "Start where you know most, and go forwards or backwards.",
            "Choose each hidden compound and each hidden type, and check. A hint points to the next clue."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The conditions on the arrows"), ("Dependent", "The products, and the types of reaction"), ("Controlled", "The number of C atoms, except in cracking") };
        public override string[] Safety => new[] { "Concentrated acids and bases burn skin and eyes. Halogens are poisonous. Hydrocarbons burn easily." };
        public override string Model => "Each arrow gives the major product only, and leaves out the inorganic products.";
        public override string[] DataSheet => new[] { "Hydrogenation: H₂, catalyst. Hydration: H₂O, acid catalyst. Halogenation: X₂", "Dehydration: concentrated H₂SO₄ or H₃PO₄, heat", "Dehydrohalogenation: concentrated strong base in ethanol, strong heat. Hydrolysis: dilute strong base, mild heat" };

        Board Make(int arrowsWanted)
        {
            for (int guard = 0; guard < 5000; guard++)
            {
                var path = new List<Edge>(); string here = Edges[Random.Next(Edges.Length)].From; var seen = new HashSet<string> { here };
                while (path.Count < arrowsWanted) { var go = Edges.Where(e => e.From == here && !seen.Contains(e.To)).ToArray(); if (go.Length == 0) break; var e = go[Random.Next(go.Length)]; path.Add(e); here = e.To; seen.Add(here); }
                if (path.Count < arrowsWanted) continue;
                var names = new[] { path[0].From }.Concat(path.Select(p => p.To)).ToArray();
                // One or two compounds are known, and not always the first one. About half the types are hidden.
                var known = new bool[names.Length]; known[Random.Next(names.Length)] = true; if (names.Length > 4) known[Random.Next(names.Length)] = true;
                var type = path.Select(_ => Random.Next(2) == 0).ToArray(); if (type.All(t => t)) type[Random.Next(type.Length)] = false;
                var board = new Board { Names = names, Steps = path.ToArray(), KnownBox = known, KnownType = type };
                if (Ways(board, 0, null) == 1) return board;      // a detective needs one answer only
            }
            throw new InvalidOperationException("No diagram was found.");
        }

        /// <summary>How many diagrams fit the known compounds and the conditions on the arrows, from box k on.</summary>
        static int Ways(Board b, int k, string here)
        {
            if (k == b.Names.Length) return 1; int count = 0;
            var options = k == 0 ? Edges.SelectMany(e => new[] { e.From, e.To }).Distinct() : Edges.Where(e => e.From == here && e.Condition == b.Steps[k - 1].Condition).Select(e => e.To);
            foreach (var o in options.Distinct()) { if (b.KnownBox[k] && o != b.Names[k]) continue; count += Ways(b, k + 1, o); if (count > 1) return count; }
            return count;
        }

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.9, 0, 19.5, 0, 4);
            OrganicArt.Card(Scene, 0, 3.9, 0, 12.6, 7.0);
            for (int i = 0; i < 7; i++) { boxes[i] = Scene.Label("", 0, 0, -0.4, 0.26, "0F172A"); int k = i; boxChoice[i] = Choice("box" + Letters[i], "Compound " + Letters[i], new[] { "" }); boxChoice[i].Visible = () => k < now.Names.Length && !now.KnownBox[k] && !now.Done; }
            for (int i = 0; i < 6; i++)
            {
                arrows[i] = Scene.Label("", 0, 0, -0.4, 0.19, "1D4ED8"); lines[i] = Scene.Shape("475569", 1, true); int k = i;
                typeChoice[i] = Choice("type" + (i + 1), $"Type of reaction {i + 1}", Types); typeChoice[i].Visible = () => k < now.Steps.Length && !now.KnownType[k] && !now.Done;
            }
            var check = Button("check", "Check the board", Check, true); check.Visible = () => !now.Done;
            Button("next", "Next diagram", Next, true).Visible = () => now.Done;
            Table.Columns = new[] { new Column("Diagram"), new Column("Arrows"), new Column("Compounds") }; Table.Needed = 3; Table.MaxRows = 30;
            for (int i = 0; i < 5; i++) boards.Add(Make(2 + i)); Open(0); Ask();
        }

        void Open(int i)
        {
            at = i; now = boards[i];
            for (int k = 0; k < now.Names.Length; k++)
            {
                string n = now.Names[k]; int c = OrganicNames.Get(n).Count("C");
                // The other options: compounds with the same number of C atoms, so that the conditions decide.
                var others = Edges.SelectMany(e => new[] { e.From, e.To }).Distinct().Where(o => o != n && OrganicNames.Get(o).Count("C") == c).OrderBy(_ => Random.Next()).Take(3).ToList();
                if (others.Count < 3) others.AddRange(Edges.SelectMany(e => new[] { e.From, e.To }).Distinct().Where(o => o != n && !others.Contains(o)).OrderBy(_ => Random.Next()).Take(3 - others.Count));
                boxChoice[k].Options = others.Append(n).OrderBy(_ => Random.Next()).ToArray(); boxChoice[k].Index = -1; boxChoice[k].Enabled = () => true;
            }
            for (int k = 0; k < now.Steps.Length; k++) { typeChoice[k].Index = -1; typeChoice[k].Enabled = () => true; }
            for (int k = 0; k < now.Steps.Length; k++) { var (from, to, d) = Ends(k); var side = new V3(-d.Y, d.X, 0); lines[k].Tubes(new IList<V3>[] { new[] { from, to }, new[] { to - d * 0.28 + side * 0.16, to, to - d * 0.28 - side * 0.16 } }, 0.025, 6); }
            Message = $"Diagram {i + 1} has {now.Steps.Length} arrows. Read the whole diagram first: which compounds do you know, and what do the conditions tell you?";
        }

        void Next() { if (at + 1 == boards.Count) boards.Add(Make(Math.Min(6, 2 + boards.Count))); Open(at + 1); }

        bool Solved(int box) => now.KnownBox[box] || boxChoice[box].Index >= 0 && boxChoice[box].Picked == now.Names[box] && !boxChoice[box].Enabled();

        void Check()
        {
            int wrong = 0; string hint = null;
            for (int k = 0; k < now.Steps.Length; k++)
            {
                if (now.KnownType[k] || !typeChoice[k].Enabled()) continue;
                if (typeChoice[k].Index >= 0 && Types[typeChoice[k].Index] == now.Steps[k].Type) { typeChoice[k].Enabled = () => false; continue; }
                wrong++; hint ??= $"Arrow {k + 1}: the condition is \"{now.Steps[k].Condition}\". Which type of reaction uses it?";
            }
            for (int k = 0; k < now.Names.Length; k++)
            {
                if (now.KnownBox[k] || !boxChoice[k].Enabled()) continue;
                if (boxChoice[k].Index >= 0 && boxChoice[k].Picked == now.Names[k]) { boxChoice[k].Enabled = () => false; continue; }
                wrong++;
                if (hint != null) continue;
                // Point to a neighbour that is already known: the clue to follow.
                if (k > 0 && Solved(k - 1)) hint = $"Compound {Letters[k]}: start from {Letters[k - 1]}, {now.Names[k - 1]}. Arrow {k} has the condition \"{now.Steps[k - 1].Condition}\". What does that make from it?";
                else if (k + 1 < now.Names.Length && Solved(k + 1)) hint = $"Compound {Letters[k]}: work backwards from {Letters[k + 1]}, {now.Names[k + 1]}. Arrow {k + 1} has the condition \"{now.Steps[k].Condition}\". What must have been there before it?";
                else hint = $"Compound {Letters[k]}: first solve a compound next to it. Start where you know most.";
            }
            if (wrong == 0) { now.Done = true; Message = "Case closed: every compound and every type is right. Record it, then try the next diagram, which has one arrow more."; return; }
            Message = $"{wrong} still to solve. {hint}";
        }

        protected override Cell[] Measure()
        {
            if (!now.Done) { Message = "Solve the whole board first."; return null; }
            if (Table.Rows.Any(r => r[0].Text == $"Diagram {at + 1}")) { Message = "This diagram is recorded already. Go on to the next one."; return null; }
            Message = "Recorded. Go on to the next diagram.";
            return new Cell[] { $"Diagram {at + 1}", now.Steps.Length.ToString(), string.Join(" → ", now.Names) };
        }

        (V3 from, V3 to, V3 d) Ends(int i)
        {
            int n = now.Names.Length; V3 a = Place(i, n), b = Place(i + 1, n); bool down = Math.Abs(a.Y - b.Y) > 0.1; var d = (b - a).Unit;
            return (down ? a + new V3(0, -0.4, 0) : a + d * 1.3, down ? b + new V3(0, 0.4, 0) : b - d * 1.3, d);
        }

        /// <summary>Breaks each line of a label into lines of at most <paramref name="most"/> characters, at spaces.</summary>
        static string Wrap(string text, int most)
        {
            var lines = new List<string>();
            foreach (var line in text.Split('\n'))
            {
                string row = "";
                foreach (var word in line.Split(' '))
                {
                    if (row.Length > 0 && row.Length + 1 + word.Length > most) { lines.Add(row); row = word; }
                    else row = row.Length == 0 ? word : row + " " + word;
                }
                lines.Add(row);
            }
            return string.Join("\n", lines);
        }

        /// <summary>Where box i stands: a snake of rows with three boxes each, left to right, then right to left.</summary>
        static V3 Place(int i, int n) { int row = i / 3, col = i % 3; if (row == 1) col = 2 - col; double y = n <= 3 ? 3.6 : n <= 6 ? 4.85 - row * 2.5 : 6.1 - row * 2.5; return new V3(-3.6 + col * 3.6, y, -0.4); }

        protected override void Tick(double dt)
        {
            int n = now.Names.Length;
            for (int i = 0; i < 7; i++)
            {
                boxes[i].Visible = i < n; if (i >= n) continue; boxes[i].At = Place(i, n);
                boxes[i].Text = $"{Letters[i]}: " + (now.KnownBox[i] || now.Done || !boxChoice[i].Enabled() ? now.Names[i] : "?");
            }
            for (int i = 0; i < 6; i++)
            {
                bool on = i < now.Steps.Length; arrows[i].Visible = lines[i].Visible = on; if (!on) continue;
                var (from, to, _) = Ends(i); bool down = Math.Abs(from.Y - to.Y) > 0.1;
                string type = now.KnownType[i] || now.Done || !typeChoice[i].Enabled() ? now.Steps[i].Type : "?";
                string words = now.Steps[i].Condition.Replace(", ", ",\n"); if (down) words = Wrap(words, 18);
                arrows[i].Text = $"{i + 1}: {words}\n{type}"; arrows[i].At = V3.Lerp(from, to, 0.5) + (down ? new V3(from.X > 0 ? 1.35 : -1.35, 0, 0) : new V3(0, 0.62, 0));
            }
        }

        void Ask()
        {
            Ask("A hidden compound", 2, "Compound P reacts with concentrated NaOH in ethanol, with strong heat, to form but-2-ene. P has ONE Br atom. What is P?", "A concentrated strong base takes H and Br away: dehydrohalogenation. Work backwards: the Br atom was on C2 of a chain of four C atoms.",
                "2-bromobutane", ("Butan-2-ol", "alcohol-for-halo", "An alcohol needs concentrated acid to lose water. Here a base takes H and Br away."), ("1,2-dibromobutane", "two-bromine", "P has only one Br atom."), ("2-bromopropane", "carbon-count", "Count the C atoms. They stay the same in this reaction."));
            Ask("Two arrows", 2, "Propene reacts with water and a little H₃PO₄, and the product reacts with concentrated H₂SO₄ and heat. What is the final organic product?", "Hydration gives propan-2-ol, the major product. Dehydration of propan-2-ol gives propene again.",
                "Propene", ("Propan-2-ol", "first-step-only", "That is the product of the first arrow. Follow the second one too."), ("Propane", "hydrogenation", "No hydrogen is added in either step."), ("Propan-1-ol", "minor-product", "That is the minor product of the first step, and the second step removes the water again."));
            Ask("Count the C atoms", 2, "In which type of reaction does the number of C atoms in the main organic molecule change?", "Cracking breaks a long chain into shorter molecules. In addition, elimination and substitution the chain stays the same.",
                "Cracking", ("Hydrolysis", "", ""), ("Dehydration", "", ""), ("Hydrogenation", "", ""));
        }

        // ---- for the tests
        public string[] Names => now.Names;
        public string[] StepTypes => now.Steps.Select(s => s.Type).ToArray();
        public string[] Conditions => now.Steps.Select(s => s.Condition).ToArray();
        public bool[] KnownBoxes => now.KnownBox;
        public bool[] KnownTypes => now.KnownType;
        public static IEnumerable<(string from, string to, string type)> AllEdges => Edges.Select(e => (e.From, e.To, e.Type));
    }
}
