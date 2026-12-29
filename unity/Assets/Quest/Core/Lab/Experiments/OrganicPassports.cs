using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// "Molecule passports": each organic compound is a card with its fields, as in the table of question 2 of Paper 2. One field
    /// is given, and the learner fills in the others: the IUPAC name or the condensed formula, the molecular formula, the series, the
    /// functional group, saturated or not, the strongest intermolecular force, the general formula, a structural isomer, and primary,
    /// secondary or tertiary for alcohols and haloalkanes. Every wrong option is a mistake that markers see.
    /// </summary>
    public class OrganicPassports : OrganicExperiment
    {
        // The compounds of the cards. For each of them the lab has every structural isomer that CAPS asks about, or there is none.
        static readonly string[] Cards =
        {
            "butane", "2-methylpropane", "pentane", "2-methylbutane", "hexane", "2-methylpentane",
            "but-1-ene", "but-2-ene", "pent-1-ene", "pent-2-ene", "2-methylbut-1-ene", "2-methylbut-2-ene",
            "1-chlorobutane", "2-chlorobutane", "1-bromobutane", "2-bromobutane", "2-bromopentane", "2-bromo-2-methylbutane",
            "propan-1-ol", "propan-2-ol", "butan-1-ol", "butan-2-ol", "2-methylpropan-1-ol", "2-methylpropan-2-ol", "pentan-2-ol", "2-methylbutan-2-ol",
            "butanal", "butan-2-one", "pentanal", "pentan-2-one", "pentan-3-one", "3-methylbutanal",
            "propanoic acid", "methyl ethanoate", "butanoic acid", "methyl propanoate", "ethyl ethanoate", "pentanoic acid", "methyl butanoate", "ethyl propanoate",
            // no structural isomer in CAPS: no rings, no ethers, and too few carbon atoms
            "ethane", "propane", "ethene", "propene", "methanol", "ethanol", "ethanal", "methanoic acid"
        };
        static readonly HashSet<string> None = new HashSet<string> { "ethane", "propane", "ethene", "propene", "methanol", "ethanol", "ethanal", "methanoic acid" };

        public enum Series { Alkane, Alkene, Haloalkane, Alcohol, Aldehyde, Ketone, CarboxylicAcid, Ester }
        static readonly string[] SeriesNames = { "Alkanes", "Alkenes", "Haloalkanes", "Alcohols", "Aldehydes", "Ketones", "Carboxylic acids", "Esters" };
        static readonly string[] Groups = { "None: only single bonds between C atoms", "A double bond between two C atoms", "A halogen atom", "Hydroxyl group", "Formyl group", "Carbonyl group", "Carboxyl group", "Ester group (–COO–)" };
        static readonly string[] Generals = { "C<sub>n</sub>H<sub>2n+2</sub>", "C<sub>n</sub>H<sub>2n</sub>", "C<sub>n</sub>H<sub>2n+1</sub>X", "C<sub>n</sub>H<sub>2n+1</sub>OH", "C<sub>n</sub>H<sub>2n</sub>O", "C<sub>n</sub>H<sub>2n</sub>O", "C<sub>n</sub>H<sub>2n</sub>O<sub>2</sub>", "C<sub>n</sub>H<sub>2n</sub>O<sub>2</sub>" };
        static readonly string[] Forces = { "London forces", "Dipole–dipole forces", "Hydrogen bonds" };
        static readonly string[] Kinds = { "chain isomer", "positional isomer", "functional isomer" };
        public const string NotPossible = "Not possible: it has no structural isomer";

        public static Series SeriesOf(string name) =>
            name.EndsWith("oate") ? Series.Ester : name.EndsWith("oic acid") ? Series.CarboxylicAcid : name.EndsWith("one") ? Series.Ketone : name.EndsWith("al") ? Series.Aldehyde
            : name.EndsWith("ol") ? Series.Alcohol : name.Contains("chloro") || name.Contains("bromo") ? Series.Haloalkane : name.EndsWith("ene") ? Series.Alkene : Series.Alkane;
        static readonly string[] Stems = { "meth", "eth", "prop", "but", "pent", "hex", "hept", "oct", "non" };
        /// <summary>The number of C atoms in the main chain, read from the name.</summary>
        public static int Chain(string name)
        {
            string p = name; while (true) { var m = Regex.Match(p, @"^(\d+(,\d+)*-)?(di|tri)?(methyl|ethyl|chloro|bromo)-?"); if (!m.Success || m.Length == 0 || m.Length == p.Length) break; p = p.Substring(m.Length); }
            for (int i = 0; i < Stems.Length; i++) if (p.StartsWith(Stems[i]) && !(i == 1 && p.StartsWith("meth"))) return i + 1; return 0;
        }
        /// <summary>The kind of structural isomer, or null for two molecules that are not isomers or are both esters.</summary>
        public static string IsomerKind(string a, string b)
        {
            if (a == b || FormulaOf(a) != FormulaOf(b)) return null;
            Series x = SeriesOf(a), y = SeriesOf(b);
            if (x != y) return x == Series.Aldehyde && y == Series.Ketone || x == Series.Ketone && y == Series.Aldehyde || x == Series.CarboxylicAcid && y == Series.Ester || x == Series.Ester && y == Series.CarboxylicAcid ? Kinds[2] : null;
            if (x == Series.Ester) return null; return Chain(a) != Chain(b) ? Kinds[0] : Kinds[1];
        }
        static readonly Dictionary<string, string> formulae = new Dictionary<string, string>();
        static string FormulaOf(string name) { lock (formulae) { if (!formulae.TryGetValue(name, out var f)) formulae[name] = f = OrganicNames.Get(name).Formula; return f; } }
        static readonly Dictionary<string, int> carbons = new Dictionary<string, int>();
        static int Carbons(string name) { lock (carbons) { if (!carbons.TryGetValue(name, out var n)) carbons[name] = n = OrganicNames.Get(name).Count("C"); return n; } }
        /// <summary>1, 2 or 3: primary, secondary or tertiary. 0 when it doesn't apply.</summary>
        public static int Degree(OrganicStructure m, Series s)
        {
            if (s != Series.Alcohol && s != Series.Haloalkane) return 0;
            var at = Enumerable.Range(0, m.Atoms.Count).Where(i => m.Atoms[i].El == "Cl" || m.Atoms[i].El == "Br" || m.Atoms[i].El == "O").ToArray(); if (at.Length != 1) return 0;
            int c = m.Next(at[0]).First(n => m.Atoms[n.atom].El == "C").atom; return Math.Max(1, m.Next(c).Count(n => m.Atoms[n.atom].El == "C"));
        }

        /// <summary>One field of a passport: its options, the right one, and a hint for each wrong one.</summary>
        class Field
        {
            public string Id, Label; public string[] Options; public int Right; public Dictionary<int, string> Help = new Dictionary<int, string>(); public bool Shown = true;
            public LabChoice Choice;
        }
        class Card { public string Name; public OrganicStructure M; public int Given; public Field[] Fields; public bool Done; }
        static readonly string[] GivenWords = { "the IUPAC name", "the condensed structural formula", "the structural formula" };

        readonly List<Card> cards = new List<Card>(), race = new List<Card>(); Card now; int at, raceAt; double clock;
        // Against the clock: six passports, no hints, one check each, then the score and what to practise again.
        public const int RaceCards = 6; public const double RaceTime = 720;
        LabChoice mode; double left; int raceRight, raceFields; bool over; readonly Dictionary<string, int> missed = new Dictionary<string, int>();
        bool Racing => mode != null && mode.Index == 1;
        List<Card> List => Racing ? race : cards;
        OrganicModel model; OrganicPage page; Sign given, title, hidden;
        readonly Dictionary<string, LabChoice> choices = new Dictionary<string, LabChoice>();
        static readonly string[] FieldIds = { "name", "condensed", "molecular", "series", "group", "saturated", "force", "general", "isomer", "degree" };
        static readonly string[] FieldLabels = { "IUPAC name", "Condensed structural formula", "Molecular formula", "Homologous series", "Functional group", "Saturated or unsaturated?", "Strongest intermolecular force", "General formula", "A structural isomer", "Primary, secondary or tertiary?" };

        public override string Id => "organic-passports";
        public override string Title => "Molecule passports: complete the table";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Each compound has a passport. One field is given. Fill in the others: the name, the formulae, the series, the functional group, the forces and an isomer.";
        public override string[] Method => new[]
        {
            "Read the field that is given: the name, the condensed formula or the structure.",
            "Fill in every other field of the passport.",
            "Check the passport. Right fields stay. Read the hint for a wrong field, and try again.",
            "When the passport is complete, the model and the structural formula appear. Record it, and go on to the next one.",
            "Every passport gives another field, so that you practise in all directions."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The compound, and the field that is given"), ("Dependent", "The other fields of its passport"), ("Controlled", "The IUPAC rules for naming") };
        public override string[] Safety => new[] { "Many organic compounds burn easily, and some are poisonous. In a real laboratory, keep them away from flames." };
        public override string Model => "The models show the atoms in space at their real angles. Their sizes are not to scale.";
        public override string[] DataSheet => new[] { "Saturated: only single bonds between the C atoms", "London forces in all molecules; dipole–dipole forces in polar molecules; hydrogen bonds where H is bonded to O", "Functional isomers in CAPS: aldehydes with ketones, carboxylic acids with esters" };

        Card Make(string name, int givenWay)
        {
            var m = OrganicNames.Get(name); var s = SeriesOf(name); int k = (int)s; var fields = new List<Field>();
            Field F(string id, string right, IEnumerable<(string text, string help)> wrong, bool shown = true)
            {
                var w = wrong.Where(x => x.text != right).GroupBy(x => x.text).Select(g => g.First()).Take(3).ToList();
                var all = w.Select(x => x.text).Append(right).OrderBy(_ => Random.Next()).ToArray(); var f = new Field { Id = id, Label = FieldLabels[Array.IndexOf(FieldIds, id)], Options = all, Right = Array.IndexOf(all, right), Shown = shown };
                foreach (var x in w) f.Help[Array.IndexOf(all, x.text)] = x.help; fields.Add(f); return f;
            }
            var isomers = Cards.Where(o => IsomerKind(name, o) != null).ToList();
            // Names that markers see: counted from the wrong end, an isomer's name, a chain that is one C atom too long.
            var names = new List<(string, string)>();
            var loc = Regex.Match(name, @"-(\d)-(ol|one|ene)$"); int n = Chain(name);
            if (loc.Success && n > 0) { int l = n + 1 - int.Parse(loc.Groups[1].Value); if (l.ToString() != loc.Groups[1].Value) names.Add((name.Substring(0, loc.Index) + "-" + l + "-" + loc.Groups[2].Value, "Number the chain from the end that is nearer to the functional group. Its number must be as small as possible.")); }
            if (s == Series.Aldehyde || s == Series.CarboxylicAcid) names.Add((name.Replace("anal", "an-1-al").Replace("anoic", "an-1-oic"), "The group of an aldehyde or an acid is always at C1, so it gets no number."));
            if (s == Series.Ester) { var p = name.Split(' '); names.Add(($"{p[1].Replace("anoate", "yl")} {p[0].Replace("yl", "anoate")}", "The alcohol part comes first, with -yl. The acid part, with the C=O, comes second, with -anoate.")); }
            foreach (var o in isomers) names.Add((o, "That is an isomer: the same formula, but another structure. Count the C atoms in the longest chain, and find where the group is."));
            foreach (var o in Cards.Where(o => SeriesOf(o) == s && Carbons(o) == m.Count("C") + 1)) names.Add((o, "Count the C atoms in the longest chain again."));
            foreach (var o in Cards.Where(o => SeriesOf(o) == s && Carbons(o) == m.Count("C") - 1)) names.Add((o, "Count the C atoms in the longest chain again."));
            F("name", name, names.OrderBy(_ => Random.Next()), givenWay != 0);
            F("condensed", m.Condensed, names.Where(x => OrganicNames.All.Contains(x.Item1)).Select(x => (OrganicNames.Get(x.Item1).Condensed, "Change the condensed formula into a structural formula, and count the C atoms and the groups.")).Concat(new[] { (m.Condensed.Replace("CH₃", "CH₂").Replace("OH", "O"), "Every C atom has four bonds. Count the H atoms on each C atom.") }), givenWay != 1);
            F("molecular", m.Formula, new[] { Molecular(m, 2), Molecular(m, -2), Molecular(m, 1) }.Select(t => (t, "Count every atom of each element: C, then H, then the others.")));
            F("series", SeriesNames[k], SeriesNames.Select((t, i) => (t, s == Series.Aldehyde && i == 5 || s == Series.Ketone && i == 4 ? "Is the C=O at the end of the chain, or between two C atoms?" : s == Series.Ester && i == 6 || s == Series.CarboxylicAcid && i == 7 ? "Is there an H on the O, or a C atom?" : "Find the functional group first. Which series has it?")).OrderBy(_ => Random.Next()));
            F("group", Groups[k], new[] { (SeriesNames[k].TrimEnd('s') + " group", "That is the name of the series. Give the name of the group, such as hydroxyl or carbonyl."), (Groups[(k + 1) % Groups.Length], "Look at the atoms that make this series different from an alkane."), (Groups[(k + 3) % Groups.Length], "Look at the atoms that make this series different from an alkane.") });
            bool unsat = s == Series.Alkene;
            F("saturated", unsat ? "Unsaturated" : "Saturated", new[] { (unsat ? "Saturated" : "Unsaturated", unsat ? "There is a double bond between two C atoms." : "Saturated means only single bonds between the C atoms. A C=O bond doesn't count.") });
            int force = s == Series.Alcohol || s == Series.CarboxylicAcid ? 2 : s == Series.Alkane || s == Series.Alkene ? 0 : 1;
            F("force", Forces[force], Forces.Select((t, i) => (t, i < force ? "This molecule has a polar group. Is there a stronger force than this one?" : force == 1 && i == 2 ? "Hydrogen bonds need an H atom on an O atom. Is there one?" : "An alkane or alkene has no polar group. Which force do all molecules have?")));
            F("general", Generals[k], Generals.Distinct().Select(t => (t, "Count the C and H atoms of this molecule. Which formula fits for n = " + m.Count("C") + "?")));
            // One right isomer, or Not possible. The wrong ones are an isomer of the wrong kind, the same molecule turned around, and a compound that is no isomer.
            var iso = new List<(string, string)>(); string right;
            if (None.Contains(name)) { right = NotPossible; iso.Add(($"{name}, drawn the other way round: {Kinds[1]}", "Turning a molecule around or drawing it backwards gives the same molecule.")); }
            else
            {
                string o = isomers[Random.Next(isomers.Count)]; right = $"{o}: {IsomerKind(name, o)}";
                iso.Add(($"{o}: {Kinds.First(x => x != IsomerKind(name, o))}", "Yes, that is an isomer. But which kind? Compare the chain, the place of the group, and the series."));
                iso.Add(($"{name}, drawn the other way round: {Kinds[1]}", "Turning a molecule around or drawing it backwards gives the same molecule."));
                iso.Add((NotPossible, "There is one. Move the group to another C atom, change the chain, or think of the other series with the same formula."));
            }
            var far = Cards.FirstOrDefault(o => SeriesOf(o) == s && o != name && IsomerKind(name, o) == null && !None.Contains(o)); if (far != null) iso.Add(($"{far}: {Kinds[0]}", "Isomers have the same molecular formula. Count the atoms of both."));
            F("isomer", right, iso);
            int d = Degree(m, s); string[] degrees = { "Primary", "Secondary", "Tertiary" };
            F("degree", d > 0 ? degrees[d - 1] : "", degrees.Select(t => (t, "Count the C atoms that are bonded to the C atom that carries the " + (s == Series.Alcohol ? "–OH" : "halogen") + ".")), d > 0);
            return new Card { Name = name, M = m, Given = givenWay, Fields = fields.ToArray() };
        }
        static string Molecular(OrganicStructure m, int dh) => string.Concat(new[] { "C", "H", "Br", "Cl", "O" }.Where(e => m.Count(e) > 0).Select(e => e + Molecule.Sub(m.Count(e) + (e == "H" ? dh : 0))));

        protected override void Build()
        {
            clock = 0;
            Scene.Room = ""; Scene.Look(0, 3.65, 0, 15, 0, 4);
            OrganicArt.Card(Scene, 0, 1.75, 0, 10, 4.1);
            model = new OrganicModel(Scene, 0.8); page = new OrganicPage(Scene) { Colours = true };
            title = Scene.Label("", 0, 4.05, -0.4, 0.3, "334155"); given = Scene.Label("", 0, 1.75, -0.4, 0.5, "0F172A"); hidden = Scene.Label("The model and the structural formula appear\nwhen the passport is complete.", 0, 5.9, -0.4, 0.26, "64748B");
            mode = Choice("mode", "Mode", new[] { "Practice, with hints", $"Against the clock: {RaceCards} passports in {RaceTime / 60:0} minutes" }, ModeChanged);
            for (int i = 0; i < FieldIds.Length; i++) { int k = i; var c = Choice(FieldIds[i], FieldLabels[i], new[] { "" }); c.Visible = () => now != null && !now.Done && now.Fields[k].Shown; choices[FieldIds[i]] = c; }
            var check = Button("check", "Check my passport", Check, true); check.Visible = () => !now.Done && !(Racing && over); check.Text = () => Racing ? "Hand in this passport" : "Check my passport";
            Button("next", "Next passport", Next, true).Visible = () => now.Done && !(Racing && over);
            Button("again", "Start a new round", StartRace, true).Visible = () => Racing && over;
            Read("Time left", () => Racing ? $"{(int)(left / 60)}:{(int)(left % 60):00}" : "–");
            Read("Score", () => Racing ? $"{raceRight} of {raceFields}" : "–");
            Table.Columns = new[] { new Column("Compound"), new Column("Series"), new Column("Strongest force"), new Column("A structural isomer") }; Table.Needed = 3; Table.MaxRows = 30;
            var order = Cards.OrderBy(_ => Random.Next()).ToList(); var first = order.First(c => !None.Contains(c) && SeriesOf(c) == Series.Alcohol); order.Remove(first); order.Insert(0, first);
            for (int i = 0; i < order.Count; i++) cards.Add(Make(order[i], i % 3));
            Open(0); Ask();
        }

        void ModeChanged() { if (Racing) StartRace(); else Open(at); }

        void StartRace()
        {
            race.Clear(); missed.Clear(); raceRight = raceFields = 0; over = false; left = RaceTime; raceAt = 0;
            var order = Cards.OrderBy(_ => Random.Next()).Take(RaceCards).ToList();
            for (int i = 0; i < order.Count; i++) race.Add(Make(order[i], (i + Random.Next(3)) % 3));
            Open(0);
            Message = $"Against the clock: {RaceCards} passports in {RaceTime / 60:0} minutes, with no hints. Each passport is handed in once. Passport 1: {GivenWords[now.Given]} is given.";
        }

        void Open(int i)
        {
            if (Racing) raceAt = i; else at = i;
            now = List[i];
            for (int k = 0; k < FieldIds.Length; k++) { var f = now.Fields[k]; var c = choices[FieldIds[k]]; c.Options = f.Options; c.Index = -1; c.Enabled = () => true; f.Choice = c; }
            title.Text = Racing ? $"Passport {i + 1} of {RaceCards}. Given: {GivenWords[now.Given]}" : $"Passport {i + 1}. Given: {GivenWords[now.Given]}";
            Message = Racing ? $"Passport {i + 1} of {RaceCards}: {GivenWords[now.Given]} is given. Fill in every other field, then hand it in." : $"Passport {i + 1}: {GivenWords[now.Given]} is given. Fill in every other field, then check your passport.";
        }

        void Check()
        {
            if (Racing) { HandIn(); return; }
            int wrong = 0; string help = null; Field first = null;
            foreach (var f in now.Fields.Where(f => f.Shown))
            {
                if (f.Choice.Index == f.Right) { f.Choice.Enabled = () => false; continue; }
                wrong++; if (first == null) { first = f; help = f.Choice.Index < 0 ? "Choose an answer here." : f.Help.TryGetValue(f.Choice.Index, out var h) ? h : "Try another answer."; }
            }
            if (wrong == 0) { now.Done = true; Message = "This passport is complete and right. Look at the model and the structural formula. Record it, then go on to the next one."; return; }
            Message = $"{now.Fields.Count(f => f.Shown) - wrong} fields are right. {first.Label}: {help}";
        }

        void HandIn()
        {
            if (over || now.Done) return;
            var shown = now.Fields.Where(f => f.Shown).ToList(); int right = shown.Count(f => f.Choice.Index == f.Right);
            foreach (var f in shown) { f.Choice.Enabled = () => false; if (f.Choice.Index != f.Right) missed[f.Label] = missed.TryGetValue(f.Label, out var n) ? n + 1 : 1; }
            raceRight += right; raceFields += shown.Count; now.Done = true;
            if (raceAt + 1 >= RaceCards) { End(); return; }
            Message = $"{right} of {shown.Count} fields right. The right answers show on the model. Go on to passport {raceAt + 2}.";
        }

        /// <summary>Time is up or every passport is in: the score, and the fields to practise again, most missed first.</summary>
        void End()
        {
            if (over) return;
            // A passport that is open when the time is up is marked as it stands; the ones after it count as not answered.
            for (int i = raceAt; i < race.Count; i++)
            {
                if (race[i].Done) continue; var shown = race[i].Fields.Where(f => f.Shown).ToList(); raceFields += shown.Count;
                foreach (var f in shown) { bool ok = i == raceAt && f.Choice != null && f.Choice.Index == f.Right; if (ok) raceRight++; else missed[f.Label] = missed.TryGetValue(f.Label, out var n) ? n + 1 : 1; }
                race[i].Done = i == raceAt;
            }
            over = true; double used = RaceTime - left;
            string again = missed.Count == 0 ? "Nothing to practise again: every field was right." : "Practise again: " + string.Join("; ", missed.OrderByDescending(x => x.Value).Select(x => $"{x.Key.ToLowerInvariant()} ({x.Value})")) + ".";
            Message = $"{(left <= 0 ? "Time is up." : $"Done in {(int)(used / 60)}:{(int)(used % 60):00}.")} You scored {raceRight} of {raceFields} ({Math.Round(100.0 * raceRight / Math.Max(1, raceFields))} %). {again}";
        }

        void Next()
        {
            if (Racing) { if (raceAt + 1 < race.Count) Open(raceAt + 1); return; }
            if (at + 1 < cards.Count) Open(at + 1); else Message = "You have done every passport.";
        }

        protected override Cell[] Measure()
        {
            if (Racing) { Message = "In a round against the clock only the score counts. Record your passports in Practice."; return null; }
            if (!now.Done) { Message = "Check your passport first. Only a complete, right passport can be recorded."; return null; }
            if (Table.Rows.Any(r => r[0].Text == now.Name)) { Message = "This passport is recorded already. Go on to the next one."; return null; }
            Message = "Recorded. Go on to the next passport.";
            var f = now.Fields; return new Cell[] { now.Name, f[3].Options[f[3].Right], f[6].Options[f[6].Right], f[8].Options[f[8].Right] };
        }

        protected override void Tick(double dt)
        {
            clock += dt; if (Racing && !over) { left = Math.Max(0, left - dt); if (left <= 0) End(); }
            var m = now.M; bool structure = now.Given == 2 || now.Done;
            model.Show(m, null, m.Group); model.Visible = structure;
            double size = Math.Min(7.8 / (m.Long + 0.9), 3.1 / (m.Tall + 0.4)) / model.Scale; model.Put(new V3(0, 5.9, 0), new V3(-14, 28 * Math.Sin(clock * 0.55), 0), Math.Min(1, size));
            page.Show(m, new V3(0, 1.75, -0.02), 9.4, 3.4, 0.85); page.Visible = structure;
            given.Visible = hidden.Visible = !structure; given.Text = now.Given == 0 ? now.Name : m.Condensed;
            if (now.Done) title.Text = $"Passport {at + 1}: {now.Name}, {m.Condensed}";
        }

        void Ask()
        {
            Ask("Saturated compounds", 2, "Which ONE of these compounds is UNSATURATED?", "Unsaturated means a double or triple bond between two C atoms. The C=O bond of an aldehyde or an ester doesn't count.",
                "But-2-ene", ("Butanal", "carbonyl-unsaturated", "The double bond in butanal is between C and O. Is there one between two C atoms?"), ("Ethyl ethanoate", "carbonyl-unsaturated", "The double bond in an ester is between C and O."), ("Butan-2-ol", "", ""));
            Ask("Functional isomers", 2, "Which pair are FUNCTIONAL isomers?", "Functional isomers have the same molecular formula but belong to different series: here an aldehyde and a ketone.",
                "Butanal and butan-2-one", ("Butan-1-ol and butan-2-ol", "positional-for-functional", "These are in the same series. The group is in another place."), ("Butane and 2-methylpropane", "chain-for-functional", "These are in the same series. The chain is different."), ("Propanoic acid and butanoic acid", "not-isomers", "Count the C atoms. Isomers have the same molecular formula."));
            Ask("Strongest intermolecular force", 2, "What is the STRONGEST intermolecular force between molecules of propanoic acid?", "The –COOH group has an H atom on an O atom, so the molecules form hydrogen bonds.",
                "Hydrogen bonds", ("Dipole–dipole forces", "dipole-not-hydrogen", "Look at the –OH part of the carboxyl group."), ("London forces", "london-only", "The carboxyl group is polar. Is there more than London forces?"), ("Covalent bonds", "bonds-for-forces", "Covalent bonds hold the atoms of one molecule together. The question is about forces between molecules."));
            Ask("Name from a condensed formula", 2, "Give the IUPAC name of CH₃CH(CH₃)CH₂OH.", "Write the structural formula first. The longest chain with the –OH has three C atoms, numbered from the –OH end, and there is a methyl group on C2.",
                "2-methylpropan-1-ol", ("Butan-1-ol", "branch-in-chain", "The CH₃ in brackets is a branch, not part of the main chain."), ("2-methylpropan-3-ol", "wrong-end", "Number from the end nearer to the –OH group."), ("2-methylpropanol", "missing-number", "An alcohol with three or more C atoms needs the number of the C atom with the –OH."));
            Ask("Primary, secondary or tertiary", 2, "Is 2-methylpropan-2-ol a primary, a secondary or a tertiary alcohol?", "The C atom with the –OH group is bonded to three other C atoms, so the alcohol is tertiary.",
                "Tertiary", ("Secondary", "degree-count", "Count the C atoms that are bonded to the C atom with the –OH. Don't forget the methyl branch."), ("Primary", "degree-count", "Count the C atoms that are bonded to the C atom with the –OH."));
            // Names built from tiles or typed: hyphens, commas, numbers and order are marked, each mistake with its own help.
            foreach (var n in TileNames.OrderBy(_ => Random.Next()).Take(4))
                Questions.Add(new Question
                {
                    Concept = "Build the IUPAC name", Marks = 2, Ask = $"Give the IUPAC name of {OrganicNames.Condensed(n)}. Build it from the tiles, or type it.",
                    Reply = NameReply.For(n),
                    Working = () => n.EndsWith("oate") ? new[] { $"{OrganicNames.Condensed(n)} is an ester: –COO– joins two parts", "The part from the alcohol is named first, as an alkyl group; the part from the acid, with the C=O, ends in -oate", $"Name: {n}" }
                        : new[] { $"{OrganicNames.Condensed(n)}: the longest chain with the functional group has {Chain(n)} C atoms", "Number it from the end that gives the functional group, and then the branches, the lowest numbers", $"Name: {n}" },
                    Why = $"{OrganicNames.Condensed(n)} is {n}. Draw the structural formula first: then find the longest chain with the functional group, number it, and name the branches in alphabetical order."
                });
        }

        /// <summary>Names with the hyphens, commas, numbers and branches that the reports say learners get wrong.</summary>
        public static readonly string[] TileNames =
        {
            "2-methylbutane", "2,2-dimethylbutane", "3-bromo-2-methylpentane", "4-chloro-2,2-dimethylpentane", "2-bromo-3,4-dimethylpentane", "1,2-dibromopropane",
            "but-2-ene", "2-methylbut-2-ene", "4-methylpent-2-yne", "butan-2-ol", "2-methylpropan-2-ol", "butanal", "3-methylbutanal", "pentan-2-one",
            "propanoic acid", "methyl propanoate", "ethyl ethanoate"
        };

        // ---- for the tests
        public string CardName => now.Name;
        public int GivenWay => now.Given;
        public string RightOf(string id) { var f = now.Fields[Array.IndexOf(FieldIds, id)]; return f.Shown ? f.Options[f.Right] : null; }
        public static IEnumerable<string> AllCards => Cards;
        public bool Over => over; public int RaceRight => raceRight; public int RaceFields => raceFields; public double Left => left; public IReadOnlyDictionary<string, int> Missed => missed;
        public IEnumerable<string> ShownFields => now.Fields.Where(f => f.Shown).Select(f => f.Id);
    }
}
