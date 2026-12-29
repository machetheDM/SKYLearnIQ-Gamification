using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    /// <summary>
    /// Draw the structure, for question 2 of Paper 2. Part 1: the learner builds the structural formula of a named compound from its
    /// main chain, its bond, its functional group and its branches, and every C atom must keep its four bonds. Part 2: the learner
    /// draws an isomer of a given kind. The lab names every drawing, so a molecule that is only turned around is seen at once:
    /// "This is the same molecule". Sometimes no isomer of that kind exists, and "Not possible" is the right answer.
    /// </summary>
    public class OrganicDraw : OrganicExperiment
    {
        public static readonly string[] Bonds = { "All single", "One double bond", "One triple bond" };
        public static readonly string[] Groups = { "None", "–OH (hydroxyl)", "–CHO on C1 (aldehyde)", "C=O inside the chain (ketone)", "–COOH on C1 (carboxyl)" };
        public static readonly string[] BranchKinds = { "None", "Methyl", "Ethyl", "Bromo", "Chloro" };
        static readonly string[] BranchCode = { "", "C", "CC", "Br", "Cl" };
        public const int Most = 8;

        /// <summary>What the controls say: the main chain, its one multiple bond, its functional group and up to three branches.</summary>
        public class Plan { public int N = 1, Bond, BondAt = 1, Group, GroupAt = 1; public (int kind, int at)[] Branches = { (0, 1), (0, 1), (0, 1) }; }

        class Task { public string Name, Kind; public bool Possible; }
        static readonly (string name, string kind, bool possible)[] IsomerTasks =
        {
            ("butane", Chain, true), ("pentane", Chain, true), ("but-1-ene", Position, true), ("pent-1-ene", Position, true), ("pent-1-ene", Chain, true),
            ("butan-1-ol", Position, true), ("butan-1-ol", Chain, true), ("pentan-2-ol", Position, true), ("1-bromobutane", Position, true), ("1-chlorobutane", Chain, true),
            ("butanal", Function, true), ("pentan-2-one", Function, true), ("pentan-2-one", Position, true), ("propanal", Function, true), ("butanoic acid", Chain, true),
            ("propane", Chain, false), ("propane", Position, false), ("ethanol", Position, false), ("propanal", Position, false), ("butane", Function, false), ("propan-1-ol", Chain, false), ("ethanal", Function, false)
        };
        public const string Chain = "chain isomer", Position = "positional isomer", Function = "functional isomer";

        readonly List<string> targets = new List<string>(); readonly List<Task> isomers = new List<Task>(); int at, iso; bool done; string drawnName = "";
        OrganicPage page; Sign title, result, problem; readonly Sign[] numbers = new Sign[Most];
        LabChoice part, bond, group; LabSlider chain, bondAt, groupAt; readonly LabChoice[] branch = new LabChoice[3]; readonly LabSlider[] branchAt = new LabSlider[3];

        public override string Id => "organic-draw-structure";
        public override string Title => "Draw the structure: from a name, and isomers";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Draw the structural formula of an organic compound from its IUPAC name, with four bonds on every C atom. Then draw chain, positional and functional isomers, and see when one is not possible.";
        public override string[] Method => new[]
        {
            "Read the end of the name first: it gives the main chain and the functional group.",
            "Set the number of C atoms in the main chain, and the place of the double bond or the functional group.",
            "Add the branches from the front of the name, each on its own C atom.",
            "Check. The lab names your drawing. Every C atom needs four bonds: the H atoms fill the bonds that are left.",
            "Part 2: draw an isomer of the kind that is asked. If no isomer of that kind exists, choose Not possible."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The main chain, the bonds, the group and the branches"), ("Dependent", "The name of the molecule"), ("Controlled", "Four bonds on every C atom") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is drawing only." };
        public override string Model => "The structure is drawn flat, with every bond and H atom, as the exam asks. The real molecule is three-dimensional.";
        public override string[] DataSheet => new[] { "Chain isomers: same formula, different main chain", "Positional isomers: same formula, the branch or group in another place", "Functional isomers in CAPS: aldehyde and ketone, carboxylic acid and ester" };

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.0, 0, 15, 0, 4);
            OrganicArt.Card(Scene, 0, 2.7, 0, 10.4, 5.2);
            page = new OrganicPage(Scene) { Colours = true };
            title = Scene.Label("", 0, 5.65, -0.4, 0.26, "0F172A"); result = Scene.Label("", 0, 0.45, -0.4, 0.22, "0F172A"); problem = Scene.Label("", 0, 2.7, -0.4, 0.22, "B91C1C");
            for (int i = 0; i < Most; i++) { numbers[i] = Scene.Label((i + 1).ToString(), 0, 0, -0.45, 0.16, "1D4ED8"); numbers[i].Card = false; }
            part = Choice("part", "Part", new[] { "1. Draw from the name", "2. Draw an isomer" }, () => { Fresh(); Message = Invite(); });
            chain = Slider("chain", "C atoms in the main chain", 1, Most, 1, 1, "", () => { Limits((int)chain.Value); Changed(); });
            bond = Choice("bond", "Bonds between C atoms in the main chain", Bonds, Changed); bondAt = Slider("bondAt", "The multiple bond starts at C", 1, Most - 1, 1, 1, "", Changed); bondAt.Visible = () => bond.Index > 0 && !done;
            group = Choice("group", "Functional group", Groups, Changed); groupAt = Slider("groupAt", "The group is on C", 1, Most, 1, 1, "", Changed); groupAt.Visible = () => (group.Index == 1 || group.Index == 3) && !done;
            for (int i = 0; i < 3; i++)
            {
                int k = i; branch[i] = Choice("branch" + (i + 1), $"Branch {i + 1}", BranchKinds, Changed); branchAt[i] = Slider("branch" + (i + 1) + "At", $"Branch {i + 1} is on C", 1, Most, 1, 2, "", Changed);
                branch[i].Visible = () => !done && (k == 0 || branch[k - 1].Index > 0); branchAt[i].Visible = () => !done && branch[k].Index > 0;
            }
            chain.Visible = bond.Visible = group.Visible = () => !done;
            Button("check", "Check my drawing", Check, true).Visible = () => !done;
            Button("none", "Not possible", NotPossible).Visible = () => !done && part.Index == 1;
            Button("next", "Next", Next, true).Visible = () => done;
            Table.Columns = new[] { new Column("Asked"), new Column("Drawn") }; Table.Needed = 3; Table.MaxRows = 30;
            targets.AddRange(Drawable.OrderBy(_ => Random.Next())); isomers.AddRange(IsomerTasks.Select(t => new Task { Name = t.name, Kind = t.kind, Possible = t.possible }).OrderBy(_ => Random.Next()));
            Fresh(); Message = Invite(); Ask();
        }

        /// <summary>Every compound of the lab's list that can be drawn here: all but the esters.</summary>
        public static IEnumerable<string> Drawable => OrganicNames.All.Where(n => !n.EndsWith("oate") && Parse(n) != null);

        string Invite() => part.Index == 0 ? $"Drawing {at + 1}: draw the structural formula of {targets[at]}. Start with the end of the name: the main chain and the group."
            : $"Isomer {iso + 1}: draw a {isomers[iso].Kind} of {isomers[iso].Name}, or choose Not possible if there is none.";

        void Fresh()
        {
            done = false; drawnName = ""; result.Text = "";
            chain.Set(part.Index == 1 ? OrganicNames.Get(isomers[iso].Name).Count("C") : 1); bond.Index = group.Index = 0; Limits((int)chain.Value);
            if (part.Index == 1) Set(Parse(isomers[iso].Name));   // start from the given molecule
            else foreach (var b in branch) b.Index = 0;
        }

        /// <summary>The places on the chain go up to its last C atom.</summary>
        void Limits(int n) { bondAt.Max = Math.Max(1, n - 1); groupAt.Max = n; foreach (var s in branchAt) s.Max = n; }

        void Changed() { if (!done) result.Text = ""; }
        void Next() { if (part.Index == 0) at = (at + 1) % targets.Count; else iso = (iso + 1) % isomers.Count; Fresh(); Message = Invite(); }

        /// <summary>The plan of the controls.</summary>
        public Plan Now => new Plan
        {
            N = (int)chain.Value, Bond = bond.Index, BondAt = (int)bondAt.Value, Group = group.Index, GroupAt = (int)groupAt.Value,
            Branches = Enumerable.Range(0, 3).Select(i => (branch[i].Index, (int)branchAt[i].Value)).ToArray()
        };

        /// <summary>Sets the controls to a plan. The tests and the given molecule of part 2 use it.</summary>
        public void Set(Plan p)
        {
            Limits(p.N); chain.Set(p.N); bond.Index = p.Bond; bondAt.Set(p.BondAt); group.Index = p.Group; groupAt.Set(p.GroupAt);
            for (int i = 0; i < 3; i++) { branch[i].Index = i < p.Branches.Length ? p.Branches[i].kind : 0; branchAt[i].Set(i < p.Branches.Length ? p.Branches[i].at : 2); }
        }

        /// <summary>The code of the molecule, or why it can't be drawn. Main holds the atom number of each C atom of the main chain.</summary>
        public static (string code, string problem, int[] main) Code(Plan p)
        {
            int n = p.N; var on = Enumerable.Range(0, n + 1).Select(_ => new List<string>()).ToArray(); var used = new int[n + 1];
            for (int i = 1; i <= n; i++) used[i] = (i > 1 ? 1 : 0) + (i < n ? 1 : 0);
            var branches = p.Branches.Where(b => b.kind > 0).ToArray();
            if (p.Bond > 0)
            {
                if (n < 2) return (null, "A double or triple bond needs at least two C atoms in the chain.", null);
                if (p.BondAt >= n) return (null, $"The bond starts at C{p.BondAt}, but the chain ends there. Move it.", null);
                used[p.BondAt] += p.Bond; used[p.BondAt + 1] += p.Bond;
            }
            if (p.Group > 0 && p.Bond > 0) return (null, "Keep to one functional group: a double or triple bond, or a group, not both.", null);
            if (branches.Any(b => b.kind >= 3) && (p.Group > 0 || p.Bond > 0)) return (null, "In Grade 12 a haloalkane has only single bonds, and no other functional group.", null);
            switch (p.Group)
            {
                case 1: if (p.GroupAt > n) return (null, $"There is no C{p.GroupAt} in a chain of {n}.", null); on[p.GroupAt].Add("O"); used[p.GroupAt] += 1; break;
                case 2: on[1].Add("=O"); used[1] += 2; break;
                case 3:
                    if (n < 3) return (null, "A ketone needs at least three C atoms: its C=O is inside the chain.", null);
                    if (p.GroupAt == 1 || p.GroupAt >= n) return (null, "A C=O at the end of the chain makes an aldehyde. A ketone's C=O is inside the chain.", null);
                    on[p.GroupAt].Add("=O"); used[p.GroupAt] += 2; break;
                case 4: on[1].Add("=O"); on[1].Add("O"); used[1] += 3; break;
            }
            foreach (var (kind, at) in branches)
            {
                if (at > n) return (null, $"There is no C{at} in a chain of {n}. Make the chain longer, or move the branch.", null);
                on[at].Add(BranchCode[kind]); used[at] += 1;
            }
            for (int i = 1; i <= n; i++)
            {
                if (used[i] > 4) return (null, $"C{i} would have {used[i]} bonds, but a C atom has four. Move a branch, the bond or the group.", null);
                if (on[i].Count > 2) return (null, $"Put at most two branches or groups on C{i}.", null);
            }
            var code = ""; var main = new int[n]; int atom = 0;
            for (int i = 1; i <= n; i++)
            {
                code += "C"; main[i - 1] = atom++;
                for (int k = 0; k < on[i].Count; k++) { code += "(" + (k > 0 ? "_" : "") + on[i][k] + ")"; atom += on[i][k] == "CC" ? 2 : 1; }
                if (i < n) code += p.Bond > 0 && p.BondAt == i ? (p.Bond == 1 ? "=" : "#") : "";
            }
            return (code, null, main);
        }

        /// <summary>The name of a drawing, as the lab names it, or null.</summary>
        public static string NameOf(Plan p)
        {
            var (code, problem, _) = Code(p); if (code == null) return null;
            // A chain longer than the stems of Grade 12 has no name here.
            try { return new AtpOrganicNamer(new OrganicStructure(code)).Name; } catch (Exception e) when (e is ArgumentException || e is IndexOutOfRangeException) { return null; }
        }

        /// <summary>The plan of a named compound, read from its name, or null if the lab can't draw it.</summary>
        public static Plan Parse(string name)
        {
            var p = new Plan(); string s = name; var list = new List<(int, int)>();
            while (true)
            {
                var m = Regex.Match(s, @"^(\d+(?:,\d+)*)-(di|tri)?(methyl|ethyl|bromo|chloro)-?"); if (!m.Success) break;
                int kind = Array.IndexOf(BranchKinds, char.ToUpperInvariant(m.Groups[3].Value[0]) + m.Groups[3].Value.Substring(1));
                foreach (var at in m.Groups[1].Value.Split(',')) list.Add((kind, int.Parse(at)));
                s = s.Substring(m.Length);
            }
            if (list.Count > 3) return null;
            var stems = new[] { "meth", "eth", "prop", "but", "pent", "hex", "hept", "oct" };
            int stem = Array.FindIndex(stems, x => s.StartsWith(x) && !(x == "eth" && s.StartsWith("meth"))); if (stem < 0) return null;
            p.N = stem + 1; s = s.Substring(stems[stem].Length);
            Match r;
            if (s == "ane") { }
            else if (s == "ene" || s == "yne") { p.Bond = s == "ene" ? 1 : 2; p.BondAt = 1; }
            else if ((r = Regex.Match(s, @"^-(\d+)-(ene|yne)$")).Success) { p.Bond = r.Groups[2].Value == "ene" ? 1 : 2; p.BondAt = int.Parse(r.Groups[1].Value); }
            else if (s == "anol") { p.Group = 1; p.GroupAt = 1; }
            else if ((r = Regex.Match(s, @"^an-(\d+)-ol$")).Success) { p.Group = 1; p.GroupAt = int.Parse(r.Groups[1].Value); }
            else if (s == "anal") p.Group = 2;
            else if (s == "anone") { p.Group = 3; p.GroupAt = 2; }
            else if ((r = Regex.Match(s, @"^an-(\d+)-one$")).Success) { p.Group = 3; p.GroupAt = int.Parse(r.Groups[1].Value); }
            else if (s == "anoic acid") p.Group = 4;
            else return null;
            p.Branches = list.Concat(Enumerable.Repeat((0, 2), 3 - list.Count)).ToArray();
            return NameOf(p) == name ? p : null;
        }

        /// <summary>The kind of isomer of two named molecules of the same formula, as CAPS names them, or null.</summary>
        public static string KindOf(string a, string b)
        {
            var x = OrganicPassports.SeriesOf(a); var y = OrganicPassports.SeriesOf(b); const OrganicPassports.Series Al = OrganicPassports.Series.Aldehyde, Ke = OrganicPassports.Series.Ketone, Ac = OrganicPassports.Series.CarboxylicAcid, Es = OrganicPassports.Series.Ester;
            if (x != y) return x == Al && y == Ke || x == Ke && y == Al || x == Ac && y == Es || x == Es && y == Ac ? Function : null;
            return OrganicPassports.Chain(a) != OrganicPassports.Chain(b) ? Chain : Position;
        }

        void Check()
        {
            var p = Now; var (code, why, _) = Code(p);
            if (code == null) { Message = why; return; }
            string name = NameOf(p); if (name == null) { Message = "The lab can't name this drawing. Keep to the compounds of Grade 12."; return; }
            if (part.Index == 0)
            {
                string want = targets[at];
                if (name == want) { Finish(name, $"Right: this is {name}. Every C atom has four bonds. Record it, then draw the next one."); return; }
                Message = $"You drew {name}, not {want}. {Hint(want, name)}"; result.Text = $"You drew: {name}"; return;
            }
            var t = isomers[iso]; var given = OrganicNames.Get(t.Name); var mine = new OrganicStructure(code);
            if (name == t.Name) { Message = $"This is the same molecule, {name}, only drawn another way: its name is the same. An isomer must have another name."; result.Text = "The same molecule"; return; }
            if (mine.Formula != given.Formula) { Message = $"An isomer has the same molecular formula. {t.Name} is {given.Formula}, and your drawing, {name}, is {mine.Formula}. Count the C, H and O atoms."; result.Text = $"You drew: {name}"; return; }
            string kind = KindOf(t.Name, name);
            if (!t.Possible) { Message = $"{name} is a {kind ?? "structural isomer"} of {t.Name}, but the question asks for a {t.Kind}. Can one exist?"; result.Text = $"You drew: {name}"; return; }
            if (kind != t.Kind) { Message = $"{name} is a {kind ?? "structural isomer"} of {t.Name}. The question asks for a {t.Kind}. {Explain(t.Kind)}"; result.Text = $"You drew: {name}"; return; }
            Finish(name, $"Right: {name} is a {t.Kind} of {t.Name}: the same formula, {given.Formula}. Record it, then go on.");
        }

        void NotPossible()
        {
            var t = isomers[iso];
            if (t.Possible) { Message = $"A {t.Kind} of {t.Name} does exist. {Explain(t.Kind)}"; return; }
            Finish(OrganicPassports.NotPossible, $"Right: {t.Name} has no {t.Kind}. {Why(t)} Record it, then go on.");
        }

        void Finish(string name, string message) { done = true; drawnName = name; result.Text = name == OrganicPassports.NotPossible ? "Not possible" : name; Message = message; }

        static string Explain(string kind) => kind == Chain ? "A chain isomer has another main chain: make the chain shorter and add a branch." : kind == Position ? "A positional isomer has the same main chain, with the group, the bond or the branch on another C atom." : "A functional isomer is in another series: an aldehyde and a ketone, or a carboxylic acid and an ester.";

        static string Why(Task t) => t.Kind == Chain ? "With so few C atoms, every branch makes the main chain longer again, or moves the group off the chain." : t.Kind == Position ? "The group or the bond has only one place: moving it gives the same molecule, numbered from the other end." : "In CAPS, only aldehydes and ketones, and carboxylic acids and esters, are functional isomers.";

        /// <summary>A hint from the difference between the name asked for and the drawing.</summary>
        static string Hint(string want, string drawn)
        {
            var a = Parse(want); var b = Parse(drawn);
            if (b == null || a == null) return "Read the name from the end to the front.";
            if (OrganicPassports.SeriesOf(want) != OrganicPassports.SeriesOf(drawn)) return "Look at the end of the name: it gives the functional group.";
            if (a.N != b.N) return $"The stem gives the main chain: {want} has {a.N} C atoms in it. Branches don't count.";
            if (a.Bond != b.Bond || a.BondAt != b.BondAt || a.GroupAt != b.GroupAt) return "Check the number in front of the ending: it says on which C atom the bond or the group is.";
            return "Check the branches at the front of the name: what they are, and the number of the C atom that each one is on.";
        }

        protected override Cell[] Measure()
        {
            if (!done) { Message = "Check your drawing first."; return null; }
            string asked = part.Index == 0 ? targets[at] : $"{isomers[iso].Kind} of {isomers[iso].Name}";
            if (Table.Rows.Any(r => r[0].Text == asked)) { Message = "This one is recorded already. Go on to the next one."; return null; }
            Message = "Recorded. Go on to the next one.";
            return new Cell[] { asked, drawnName };
        }

        protected override void Tick(double dt)
        {
            int n = (int)chain.Value;
            title.Text = part.Index == 0 ? $"Draw: {targets[at]}" : $"Draw a {isomers[iso].Kind} of {isomers[iso].Name}";
            var (code, why, main) = Code(Now);
            problem.Visible = code == null; problem.Text = why ?? "";
            OrganicStructure m = null; if (code != null) try { m = new OrganicStructure(code); } catch (ArgumentException) { m = null; }
            if (m != null) { page.Show(m, new V3(0, 2.75, -0.02), 9.6, 3.9, 0.85); page.Visible = true; } else page.Visible = false;
            for (int i = 0; i < Most; i++)
            {
                numbers[i].Visible = m != null && i < n;
                if (numbers[i].Visible) numbers[i].At = page.Point(main[i]) + new V3(0.3, 0.3, 0) * page.Scale + new V3(0, 0, -0.02);
            }
            result.Visible = result.Text != "";
        }

        void Ask()
        {
            Ask("Four bonds on every C atom", 2, "How many H atoms are on C2 of 2-methylbutane?", "C2 is bonded to C1, C3 and the methyl group: three bonds. The fourth bond is to one H atom.",
                "1", ("2", "branch-not-counted", "Count the methyl branch as one of the four bonds of C2."), ("0", "too-few-h", "C2 has three C neighbours. How many bonds are left?"), ("3", "end-carbon", "That is the number of H atoms on an end C atom."));
            Ask("Same molecule or isomer", 2, "A learner draws CH₃CH₂CH₂OH as an isomer of propan-1-ol, with the –OH on the left. Is it an isomer?", "Turned around, it is still propan-1-ol: the same name, so the same molecule. An isomer has the same formula and another structure.",
                "No: it is the same molecule", ("Yes: a positional isomer", "turned-is-isomer", "Name the drawing. Is the –OH on another C atom, or only on the other side of the page?"), ("Yes: a chain isomer", "turned-is-isomer", "Is the main chain any different?"));
            Ask("A functional isomer", 2, "Which compound is a FUNCTIONAL isomer of propanal?", "Propanal is an aldehyde, C₃H₆O. Propanone is a ketone with the same formula.",
                "Propanone", ("Propan-1-ol", "not-same-formula", "Count the H atoms: propan-1-ol is C₃H₈O."), ("Butanal", "not-same-formula", "Count the C atoms."), ("Propanoic acid", "not-same-formula", "Count the O atoms."));
        }

        // ---- for the tests
        public string Target => targets[at];
        public (string name, string kind, bool possible) Isomer => (isomers[iso].Name, isomers[iso].Kind, isomers[iso].Possible);
        public bool Done => done;
        public static IEnumerable<(string name, string kind, bool possible)> AllIsomerTasks => IsomerTasks;
    }
}
