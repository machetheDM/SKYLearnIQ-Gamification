using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, matter and classification. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md opens with it,
    /// about 5 of 100 marks: is a substance an element, a compound, or a homogeneous or heterogeneous mixture; and what its properties
    /// say (a pure substance melts at one temperature; a metal conducts and bends). The learner sorts substances one at a time. After
    /// each answer the board draws its particles: atoms of one kind, atoms of two kinds joined in a fixed ratio, particles mixed evenly,
    /// or two parts that can be told apart. Each wrong choice gets help.
    /// </summary>
    public class ClassifyMatter : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; public int Item; }
        public static readonly string[] Classes = { "Element", "Compound", "Homogeneous mixture", "Heterogeneous mixture" };
        public static readonly (string name, int kind, string why)[] Items =
        {
            ("Copper wire", 0, "Only copper atoms."), ("Oxygen gas, O₂", 0, "Molecules of one kind of atom only."), ("Diamond", 0, "Only carbon atoms."), ("Mercury", 0, "Only mercury atoms."), ("Sulphur powder", 0, "Only sulphur atoms."),
            ("Table salt, NaCl", 1, "Na and Cl in a fixed 1 : 1 ratio."), ("Pure water, H₂O", 1, "H and O joined in a fixed 2 : 1 ratio."), ("Carbon dioxide, CO₂", 1, "C and O joined in a fixed ratio."), ("Glucose, C₆H₁₂O₆", 1, "C, H and O joined in a fixed ratio."), ("Ammonia gas, NH₃", 1, "N and H joined in a fixed ratio."),
            ("Salt water", 2, "The salt spreads evenly: one phase that looks the same everywhere."), ("Air", 2, "Gases mix evenly."), ("Brass, an alloy", 2, "Copper and zinc mixed evenly."), ("Sugar dissolved in tea", 2, "Dissolved evenly: one phase."), ("Steel", 2, "Iron and carbon mixed evenly."),
            ("Sand in water", 3, "You can see the sand apart from the water."), ("Oil and water", 3, "Two layers that you can tell apart."), ("Iron filings and sulphur", 3, "A magnet pulls the iron out: two parts you can see."), ("Granite", 3, "Grains of different minerals you can see."), ("Muesli", 3, "Oats, nuts and fruit you can pick apart.")
        };
        static readonly string[] Help =
        {
            "An element has atoms of one kind only, and can't be broken down by chemical means.",
            "A compound has two or more elements joined in a fixed ratio. Only a chemical change breaks it down.",
            "A homogeneous mixture looks the same everywhere, but its parts are not joined: they can be in any ratio.",
            "A heterogeneous mixture has parts that you can tell apart."
        };

        public readonly List<Move> Steps = new List<Move>(); int done, last = -1;
        Plane plane; readonly List<Outline> dots = new List<Outline>(); readonly List<Outline> links = new List<Outline>(); Outline split; Name caption, name; LabChoice pick;

        public override string Id => "classify-matter";
        public override string Title => "Classify matter: elements, compounds and mixtures";
        public override string Topic => "Matter and classification";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Classify substances as elements, compounds, or homogeneous or heterogeneous mixtures, and see why from their particles.";
        public override string[] Method => new[]
        {
            "Read the substance. Choose what kind of matter it is, and press Check.",
            "A wrong choice gives help. A right one shows the particles.",
            "Sort eight substances, then press New substances."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The substance"), ("Dependent", "The kind of matter it is"), ("Controlled", "Room temperature and pressure") };
        public override string[] Safety => new[] { "Mercury is poisonous: it is shown, not handled." };
        public override string Model => "The particles are drawn as circles: one colour for each element. Real particles are far too small to see and move all the time.";
        public override string[] DataSheet => new[] { "Pure substance: an element or a compound", "A pure substance melts and boils at one temperature; a mixture melts over a range" };

        public int Done => done; public bool Solved => done == Steps.Count;

        protected override void Build()
        {
            Scene.Look(0, 1.9, 0, 8.8, 0, 2);
            plane = new Plane(Scene, 0, 10, 0, 7, 0.55, 0.55, new V3(-2.75, 0.05, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            plane.Polygon("94A3B8", null, (2, 1.3), (8, 1.3), (8, 5.6), (2, 5.6)).Pixels = 2;
            for (int i = 0; i < 40; i++) { dots.Add(plane.Circle("0F172A", 0, 0, 0.2, "60A5FA")); }
            for (int i = 0; i < 20; i++) { var l = plane.Line("334155"); l.Pixels = 3; links.Add(l); }
            split = plane.Line("94A3B8"); split.Pixels = 2; split.Dashed = true;
            name = plane.Name("", 5, 6.3); name.Middle = true; name.Pixels = 20;
            caption = plane.Name("", 5, 0.6, 45, "047857"); caption.Middle = true; caption.Pixels = 14;
            pick = Choice("pick", "What kind of matter?", Classes); pick.Visible = () => !Solved;
            Button("check", "Check", Chosen, true).Visible = () => !Solved;
            Button("new", "New substances", Fresh, true).Visible = () => Solved;
            Read("Sorted", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Substance"), new Column("Kind of matter") }; Table.Needed = 4; Table.MaxRows = 20;
            Fresh(); Ask();
        }

        void Fresh()
        {
            Steps.Clear(); done = 0;
            // Two of each kind, in a new order, so that every kind comes up.
            var picks = Enumerable.Range(0, 4).SelectMany(k => Enumerable.Range(0, Items.Length).Where(i => Items[i].kind == k && !Table.Rows.Any(r => r[0].Text == Items[i].name)).OrderBy(_ => Random.Next()).Take(2)).OrderBy(_ => Random.Next()).ToList();
            if (picks.Count < 8) picks = Enumerable.Range(0, 4).SelectMany(k => Enumerable.Range(0, Items.Length).Where(i => Items[i].kind == k).OrderBy(_ => Random.Next()).Take(2)).OrderBy(_ => Random.Next()).ToList();
            foreach (var i in picks) Steps.Add(new Move { Item = i, Ask = Items[i].name, Options = Classes, Right = Items[i].kind, Help = Enumerable.Range(0, 4).Select(k => k == Items[i].kind ? "" : Help[Items[i].kind] + " " + Items[i].name + "?").ToArray(), Line = $"{Items[i].name}: {Classes[Items[i].kind].ToLowerInvariant()}. {Items[i].why}" });
            last = -1; Offer(); Message = "What kind of matter is each substance?";
        }

        void Offer() { if (Solved) return; pick.Label = "What kind of matter is " + Steps[done].Ask.Split(',')[0].ToLowerInvariant() + "?"; pick.Index = 0; }

        void Chosen()
        {
            if (Solved) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            last = m.Item; done++; Message = m.Line + (Solved ? "  All sorted. Record them, or press New substances." : ""); Offer();
            if (!Table.Rows.Any(r => r[0].Text == Items[m.Item].name) && Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Items[m.Item].name, Classes[m.Item < 0 ? 0 : Items[m.Item].kind] });
        }

        protected override void Tick(double dt)
        {
            foreach (var d in dots) d.Visible = false; foreach (var l in links) l.Visible = false; split.Visible = false;
            int show = last; name.Text = Solved ? "All sorted" : "Sort: " + Steps[done].Ask; caption.Text = show >= 0 ? $"The particles of {Items[show].name.Split(',')[0].ToLowerInvariant()}: {Classes[Items[show].kind].ToLowerInvariant()}" : "The particles show after a right answer";
            if (show < 0) return;
            int kind = Items[show].kind, used = 0, joined = 0; var rng = new System.Random(show * 7 + 3);
            void Dot(double x, double y, string c, double r = 0.22) { if (used >= dots.Count) return; var d = dots[used++]; d.Points = Plane.Round(x, y, r); d.Inside = c; d.Alpha = 0.9; d.Visible = true; }
            void Link(double x1, double y1, double x2, double y2) { if (joined >= links.Count) return; var l = links[joined++]; l.Points = new[] { (x1, y1), (x2, y2) }; l.Visible = true; }
            (double x, double y) Spot(int i, int n) { int cols = 5; double x = 2.6 + (i % cols) * 1.2 + rng.NextDouble() * 0.25, y = 1.75 + (i / cols) * 1.0 + rng.NextDouble() * 0.25; return (x, y); }
            if (kind == 0) { bool two = Items[show].name.Contains("₂"); for (int i = 0; i < 15; i++) { var (x, y) = Spot(i, 15); Dot(x, y, "F59E0B"); if (two) { Dot(x + 0.38, y, "F59E0B"); Link(x, y, x + 0.38, y); } } }
            else if (kind == 1) for (int i = 0; i < 12; i++) { var (x, y) = Spot(i, 12); Dot(x, y, "EF4444", 0.24); Dot(x + 0.4, y + 0.15, "60A5FA", 0.16); Link(x, y, x + 0.4, y + 0.15); if (show == 6 || show == 7 || show == 9) { Dot(x - 0.38, y + 0.15, "60A5FA", 0.16); Link(x, y, x - 0.38, y + 0.15); } }
            else if (kind == 2) for (int i = 0; i < 20; i++) { var (x, y) = Spot(i, 20); Dot(x, y, i % 3 == 0 ? "A855F7" : "60A5FA", i % 3 == 0 ? 0.16 : 0.2); }
            else { split.Points = new[] { (2.0, 3.35), (8.0, 3.35) }; split.Visible = true; for (int i = 0; i < 20; i++) { var (x, y) = Spot(i, 20); Dot(x, y, i < 10 ? "A16207" : "60A5FA", i < 10 ? 0.26 : 0.18); } }
        }

        protected override Cell[] Measure() { Message = "Each substance you sort is recorded by itself."; return null; }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A pure substance from its melting point", Marks = 2, Ask = "A solid melts over a range from 72 °C to 78 °C. What does this show?",
                Options = new[] { "It is a mixture (impure)", "It is a pure element", "It is a pure compound", "It is a metal" },
                Why = "A pure substance melts at one fixed temperature. A mixture melts over a range of temperatures.",
                Slips = { new Slip { Option = 2, Code = "pure", Help = "A pure compound melts at one temperature." } }
            });
            Questions.Add(new Question
            {
                Concept = "A compound in words", Marks = 2, Ask = "Which statement describes a compound?",
                Options = new[] { "Two or more elements chemically combined in a fixed ratio", "Two or more substances mixed in any ratio", "A substance with one kind of atom only", "A mixture that looks the same everywhere" },
                Why = "The elements in a compound are joined by bonds, always in the same ratio. Only a chemical change separates them.",
                Slips = { new Slip { Option = 1, Code = "mixture", Help = "That is a mixture." }, new Slip { Option = 3, Code = "homogeneous", Help = "That is a homogeneous mixture." } }
            });
            Questions.Add(new Question
            {
                Concept = "Properties of metals", Marks = 2, Ask = "Which set of properties belongs to a metal?",
                Options = new[] { "Shiny, conducts electricity and heat, malleable and ductile", "Dull, brittle and an insulator", "Shiny and brittle, a semiconductor", "Dull and conducts only when melted" },
                Why = "Metals have delocalised electrons, so they conduct, and their layers of ions slide, so they bend and can be drawn into wires.",
                Slips = { new Slip { Option = 1, Code = "non-metal", Help = "Those are the properties of a non-metal." }, new Slip { Option = 2, Code = "metalloid", Help = "That describes a metalloid, such as silicon." } }
            });
            Questions.Add(new Question
            {
                Concept = "Separating a mixture", Marks = 2, Ask = "How can you separate iron filings from sulphur powder?",
                Options = new[] { "With a magnet", "By heating them together", "By adding water and stirring", "They can't be separated" },
                Why = "It is a mixture, so a physical method works: iron is magnetic and sulphur isn't. Heating them together would make a compound, iron sulphide.",
                Slips = { new Slip { Option = 1, Code = "heating", Help = "Heating them together makes a new compound, iron sulphide." } }
            });
            Questions.Add(new Question
            {
                Concept = "Homogeneous or heterogeneous", Marks = 1, Ask = "Which of these is a homogeneous mixture?",
                Options = new[] { "Salt dissolved in water", "Sand and water", "Oil and water", "Pure water" },
                Why = "Dissolved salt spreads evenly through the water: one phase that looks the same everywhere.",
                Slips = { new Slip { Option = 3, Code = "pure", Help = "Pure water is a compound, not a mixture." } }
            });
        }
    }
}
