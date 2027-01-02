using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the four kinds of micro-organisms under a microscope: shape, size, harm and use; then diseases, how they spread and how to stop them.
    /// Micro-organisms are 19 % of the marks of the Term 1 tests of 2024 to 2026 (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class Microscope : Grade8Scene
    {
        public class Type { public string Name, Many, Size, Seen, Harm, Use, Tell; }
        public static readonly Type[] All =
        {
            new Type { Name = "Virus", Many = "viruses", Size = "about 0,0001 mm", Seen = "only with an electron microscope", Harm = "flu, HIV and measles", Use = "weakened ones in some vaccines", Tell = "A virus is the smallest. It multiplies only inside a living cell, so many scientists don't call it living." },
            new Type { Name = "Bacterium", Many = "bacteria", Size = "about 0,002 mm", Seen = "with a light microscope", Harm = "TB, cholera and tetanus", Use = "yoghurt, cheese and compost", Tell = "A bacterium is one cell without a nucleus. Most kinds are harmless, and many are useful." },
            new Type { Name = "Protist", Many = "protists", Size = "about 0,05 mm", Seen = "with a light microscope", Harm = "malaria", Use = "algae make oxygen and feed fish", Tell = "Most protists are single cells with a nucleus, such as an amoeba. They live in water or in a host." },
            new Type { Name = "Fungus", Many = "fungi", Size = "yeast cells: about 0,005 mm", Seen = "moulds and mushrooms without a microscope", Harm = "ringworm, athlete's foot and thrush", Use = "bread, penicillin and breaking down dead matter", Tell = "Yeast is a single cell. Moulds grow as fine threads, and feed on what they grow on." }
        };
        /// <summary>A disease, its kind (a place in All), how it spreads and what prevents it.</summary>
        public static readonly (string name, int type, string spread, string stop)[] Diseases =
        {
            ("TB", 1, "Through the air, when an ill person coughs", "Open the windows, cover each cough and finish all the medicine"), ("Malaria", 2, "By the bite of an infected mosquito", "Sleep under a net and keep mosquitoes away"), ("Cholera", 1, "In dirty water and food", "Drink clean or boiled water and use a toilet"),
            ("HIV", 0, "By infected blood and other body fluids", "Avoid contact with blood and have only protected sex"), ("Flu", 0, "By drops from a cough or a sneeze, and on hands", "Wash your hands, cover your cough and get the vaccine"), ("Ringworm", 3, "By touching infected skin or a shared towel", "Don't share towels, and keep your skin clean and dry")
        };
        public static readonly string[] Kinds = { "Look", "Harmful and useful" };
        LabChoice kind, type; Grade8Trail trail; Shape view, back, a, b, c; Sign title, tell, tell2; readonly Sign[] heads = new Sign[4], facts = new Sign[4]; double phase; int round;
        public Grade8Trail Trail => trail;

        public override string Id => "microscope-microbes";
        public override string Title => "Micro-organisms under the microscope";
        public override string Topic => "Micro-organisms";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Recognise viruses, bacteria, protists and fungi, and say how they harm us and how we use them.";
        public override string[] Method => new[] { "Look at each of the four kinds. Compare the shape and the size.", "Read what each kind causes, and what it is used for.", "Draw one bacterium and one amoeba in your book, with labels.", "Choose Harmful and useful. For each disease, say what causes it, how it spreads and how to stop it." };
        public override string[] Safety => new[] { "Never open a dish in which micro-organisms were grown.", "Wash your hands after the work, and before you eat.", "If you are ill or afraid that you were infected, go to a clinic." };
        public override string Model => "The colours are only to help you see the parts. The four pictures are not at the same scale: a protist is hundreds of times as long as a virus.";

        protected override void Build()
        {
            Paper(); back = Disc("F0FDFA", 2.7, -3.5, -0.35, 0.02); view = Pen("334155", 0.05); Draw(view, Ring(-3.5, -0.35, 2.72, 48), 0.12); a = Pen("0F766E", 0.035); b = Pen("7C3AED", 0.04); c = Pen("DC2626", 0.045); title = Words("", 0, 3.3, 0.42, "0F766E"); string[] h = { "Size", "You can see it", "Harm", "Use" };
            for (int i = 0; i < 4; i++) { heads[i] = Words(h[i], 3.1, 2.25 - 1.2 * i, 0.27, "0F766E"); facts[i] = Words("", 3.1, 1.8 - 1.2 * i, 0.3); } tell = Words("", 3.1, 1.5, 0.5, "0F766E"); tell2 = Words("", 3.1, 0.6, 0.3);
            kind = Choice("kind", "What to do", Kinds, () => { if (kind.Index == 0) Tell(); else New(); }); type = Choice("type", "Put under the microscope", All.Select(t => t.Name).ToArray(), Tell); type.Index = 1; type.Visible = () => kind.Index == 0; trail = new Grade8Trail(this, Random, () => kind.Index == 1, "Next one", New) { Ending = () => "" };
            Read("You see", () => kind.Index == 0 || trail.Done > 0 ? All[type.Index].Name : "?"); Tell(); Ask();
        }
        void Tell() => Message = All[type.Index].Tell; static string Low(string t) => char.ToLowerInvariant(t[0]) + t.Substring(1); string asked = "";

        public void New() { int k = round++; if (k % 4 == 3) Useful(); else Disease(k % 4 + k / 4 % 2 * 3); }
        public void Disease(int k)
        {
            trail.Clear(); var d = Diseases[k]; asked = d.name; type.Index = d.type; var no = Diseases.Where(o => o.name != d.name).OrderBy(_ => Random.Next()).Take(2).ToArray(); var t = All[d.type];
            trail.AddOrder($"Which kind of micro-organism causes {d.name}?", $"{d.name} is caused by a {t.Name.ToLowerInvariant()}.", All.Select(o => o.Name).ToArray(), d.type, $"Choose Look, and read which diseases each kind causes.");
            trail.Add($"How does {d.name} spread?", $"{Low(d.spread)}.", d.spread, no.Select(o => (o.spread, $"That is how {o.name} spreads.")).ToArray()); trail.Add($"How can we prevent {d.name}?", $"{Low(d.stop)}.", d.stop, no.Select(o => (o.stop, $"That works against {o.name}.")).ToArray());
            trail.Add($"Will an antibiotic cure {d.name}?", d.type == 1 ? "antibiotics kill bacteria. Finish the whole course." : "antibiotics work on bacteria only.", d.type == 1 ? "Yes, if you finish the whole course" : "No, antibiotics work only on bacteria", d.type == 1 ? ("No, antibiotics kill only viruses", "It is the other way round.") : ("Yes, antibiotics kill every micro-organism", $"{d.name} is not caused by a bacterium."), ("Yes, and you can stop when you feel better", "Then the strongest bacteria stay alive, and the medicine works less well next time.")); trail.Start();
        }
        public void Useful()
        {
            trail.Clear(); asked = "Useful micro-organisms"; type.Index = 3; trail.Add("Which micro-organism makes bread rise?", "yeast, a fungus, makes carbon dioxide.", "Yeast, a fungus", ("A virus", "A virus can't live on sugar. It needs a living cell."), ("The flu bacterium", "Flu is caused by a virus, and it has nothing to do with bread."));
            trail.Add("What turns milk into yoghurt?", "bacteria turn the sugar in milk into acid, and the milk gets thick.", "Bacteria", ("Protists", "Look again under Bacterium."), ("Cold air", "Warm milk turns into yoghurt. What grows in it?")).Then = () => type.Index = 1;
            trail.Add("What do bacteria and fungi do in a compost heap?", "they break down dead plants and give minerals back to the soil.", "They break down dead plants into minerals", ("They make the plants grow again", "The plants are dead. What happens to them?"), ("They keep the compost cold", "A compost heap gets warm.")); trail.Add("Where does the first antibiotic, penicillin, come from?", "from a mould, which is a fungus.", "From a mould", ("From a virus", "It is made by something that grows on old bread or fruit."), ("From cow's milk", "Alexander Fleming saw it in a dish with something green and fluffy.")).Then = () => type.Index = 3; trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); phase += dt; int k = type.Index; bool look = kind.Index == 0, show = look || trail.Done > 0 || asked.StartsWith("Useful"); var t = All[k]; title.Text = look ? t.Name : asked; foreach (var s in heads.Concat(facts)) s.Visible = look; tell.Visible = tell2.Visible = !look; Scene.Dots.Clear();
            string[] f = { t.Size, t.Seen, t.Harm, t.Use }; for (int i = 0; i < 4; i++) facts[i].Text = f[i]; tell.Text = show ? t.Name : "?"; var last = trail.Done > 1 ? trail.Lines.Last() : ""; tell2.Text = last.Length > 62 ? "" : Cap(last.Length == 0 ? " " : last); foreach (var s in new[] { a, b, c }) s.Visible = show; if (!show) return; double x = -3.5, y = -0.35; var A = new List<(V3, V3)>(); var B = new List<(V3, V3)>(); var C = new List<(V3, V3)>(); V3 P(double u, double v) => new V3(x + u, y + v, 0);
            if (k == 0)
            {   // three viruses: a coat with spikes, and the genetic material inside
                foreach (var (u, v, r) in new[] { (-0.9, 0.6, 0.72), (1.1, 0.9, 0.5), (0.5, -1.2, 0.6) }) { double turn = phase * 0.25 + u; A.AddRange(Ring(x + u, y + v, r, 24)); for (int i = 0; i < 12; i++) { double w = turn + Math.PI * i / 6; var d = new V3(Math.Cos(w), Math.Sin(w), 0); B.Add((P(u, v) + d * r, P(u, v) + d * (r + 0.22))); Ball(x + u + d.X * (r + 0.26), y + v + d.Y * (r + 0.26), 0.07, "7C3AED", false, 0.08); } for (int i = 0; i < 10; i++) { double s = -0.55 + 0.11 * i; C.Add((P(u + r * s, v + 0.2 * r * Math.Sin(i * 1.6)), P(u + r * (s + 0.11), v + 0.2 * r * Math.Sin((i + 1) * 1.6)))); } }
                a.Colour = "0F766E"; b.Colour = "7C3AED"; c.Colour = "DC2626";
            }
            else if (k == 1)
            {   // rods with a tail, and a chain of round ones
                foreach (var (u, v, w) in new[] { (-0.9, 0.9, 0.3), (0.8, 0.2, -0.5), (-0.5, -1.1, 0.1) }) { double wig = w + 0.08 * Math.Sin(phase + u); V3 d = new V3(Math.Cos(wig), Math.Sin(wig), 0), n = new V3(-d.Y, d.X, 0), q = P(u, v); const double L = 0.55, R = 0.27; A.Add((q - d * L + n * R, q + d * L + n * R)); A.Add((q - d * L - n * R, q + d * L - n * R)); for (int i = 0; i < 8; i++) { double s = -Math.PI / 2 + Math.PI * i / 8, e = s + Math.PI / 8; A.Add((q + d * (L + R * Math.Cos(s)) + n * (R * Math.Sin(s)), q + d * (L + R * Math.Cos(e)) + n * (R * Math.Sin(e)))); A.Add((q - d * (L + R * Math.Cos(s)) + n * (R * Math.Sin(s)), q - d * (L + R * Math.Cos(e)) + n * (R * Math.Sin(e)))); } for (int i = 0; i < 10; i++) { V3 T(int j) => q - d * (L + R + 0.09 * j) + n * (0.11 * Math.Sin(j * 0.9 - phase * 7)); B.Add((T(i), T(i + 1))); } for (int i = 0; i < 8; i++) C.Add((q + d * (-0.4 + 0.1 * i) + n * (0.1 * Math.Sin(i * 1.9)), q + d * (-0.3 + 0.1 * i) + n * (0.1 * Math.Sin((i + 1) * 1.9)))); }
                for (int i = 0; i < 6; i++) Ball(x + 0.5 + 0.3 * i, y + 1.5 - 0.09 * i * (i % 2 + 1), 0.17, "34D399", false, 0.1); a.Colour = "0F766E"; b.Colour = "0F766E"; c.Colour = "DC2626";
            }
            else if (k == 2)
            {   // an amoeba that changes its shape, with a nucleus and food
                V3 E(int i) { double w = 2 * Math.PI * i / 48, r = 1.45 + 0.32 * Math.Sin(3 * w + phase * 0.6) + 0.22 * Math.Sin(5 * w - phase * 0.9); return P(r * Math.Cos(w), r * 0.85 * Math.Sin(w)); } for (int i = 0; i < 48; i++) A.Add((E(i), E(i + 1))); B.AddRange(Ring(x + 0.1, y + 0.1, 0.45, 24)); Ball(x + 0.1, y + 0.1, 0.3, "A78BFA", false, 0.08); C.AddRange(Ring(x - 0.75, y - 0.45, 0.2, 16)); C.AddRange(Ring(x + 0.8, y - 0.4, 0.15, 16)); for (int i = 0; i < 14; i++) Ball(x + 0.95 * Math.Cos(i * 2.4) * (0.5 + 0.04 * i), y + 0.75 * Math.Sin(i * 2.4) * (0.5 + 0.04 * i), 0.045, "86EFAC", false, 0.06); a.Colour = "15803D"; b.Colour = "7C3AED"; c.Colour = "D97706";
            }
            else
            {   // mould: threads with spore heads, and budding yeast
                foreach (var (u, h) in new[] { (-1.5, 1.5), (-0.7, 2.2), (0.1, 1.7) }) { double sway = 0.06 * Math.Sin(phase + u); A.Add((P(u, -1.3), P(u + sway, -1.3 + h))); for (int i = 0; i < 9; i++) { double w = Math.PI * i / 8; Ball(x + u + sway + 0.24 * Math.Cos(w), y - 1.3 + h + 0.24 * Math.Sin(w), 0.08, "0F766E", false, 0.08); } Ball(x + u + sway, y - 1.2 + h, 0.17, "5EEAD4", false, 0.07); } for (int i = 0; i < 12; i++) A.Add((P(-2.0 + 0.24 * i, -1.3 + 0.07 * Math.Sin(i * 1.7)), P(-1.76 + 0.24 * i, -1.3 + 0.07 * Math.Sin((i + 1) * 1.7)))); foreach (var (u, v, r) in new[] { (1.3, 0.9, 0.38), (1.5, -0.3, 0.33), (1.0, -0.9, 0.3) }) { B.AddRange(Ring(x + u, y + v, r, 20)); double bud = r * (0.35 + 0.2 * Math.Sin(phase * 0.5 + u)); B.AddRange(Ring(x + u + r + bud, y + v + 0.1, bud, 14)); C.AddRange(Ring(x + u, y + v, r * 0.35, 12)); } a.Colour = "0F766E"; b.Colour = "B45309"; c.Colour = "7C3AED";
            }
            Draw(a, A, 0.06); Draw(b, B, 0.055); Draw(c, C, 0.045);
        }

        void Ask()
        {
            Questions.Add(new Question { Concept = "Four kinds", Marks = 4, Ask = "Which kind of micro-organism is each one?", Gaps = new Gaps { Heads = new[] { "Example", "Kind" }, Rows = new[] { "Causes TB | [0]", "Causes flu | [1]", "Yeast in bread | [2]", "An amoeba in a pond | [3]" }, All = new[] { new Gap("bacterium", "virus", "fungus", "protist") { Help = "Antibiotics can cure TB." }, new Gap("virus", "bacterium", "fungus", "protist") { Help = "Antibiotics don't help against flu." }, new Gap("fungus", "bacterium", "virus", "protist") { Help = "Moulds and mushrooms belong here too." }, new Gap("protist", "bacterium", "virus", "fungus") { Help = "A single cell with a nucleus." } } }, Why = "Look at each kind under the microscope again if you mixed them up." });
            Questions.Add(new Question
            {
                Concept = "Antibiotics", Marks = 2, Ask = "Why does a doctor not give antibiotics for a cold?", Options = new[] { "A cold is caused by a virus, and antibiotics work only on bacteria", "Antibiotics are only for children", "A cold is not an infection", "Antibiotics make a cold last for ever" }, Why = "Used when they are not needed, antibiotics also work less well later.",
                Slips = { new Slip { Option = 2, Code = "cold-not-infection", Help = "You catch it from another person." } }
            });
            Questions.Add(new Question
            {
                Concept = "Clean water", Marks = 2, Ask = "Cholera breaks out near a river. What is the best advice?", Options = new[] { "Boil the water before you drink it", "Sleep under a mosquito net", "Open the windows", "Drink only from the middle of the river" }, Why = "Cholera bacteria spread in dirty water. Boiling kills them.",
                Slips = { new Slip { Option = 1, Code = "malaria", Help = "That is for malaria." }, new Slip { Option = 3, Code = "clean-looking", Help = "Water can look clean and still carry bacteria." } }
            });
            Questions.Add(new Question
            {
                Concept = "Useful too", Marks = 2, Ask = "Which statement is true?", Options = new[] { "Most micro-organisms are harmless, and many are useful", "All micro-organisms cause diseases", "Micro-organisms live only in dirty places", "All micro-organisms are bacteria" }, Why = "They make yoghurt and bread, and they break down dead matter.",
                Slips = { new Slip { Option = 1, Code = "all-harmful", Help = "Think of bread and yoghurt." }, new Slip { Option = 2, Code = "only-dirty", Help = "They live everywhere: on clean skin and inside you too." } }
            });
        }
    }

    /// <summary>Grade 8, how a disease spreads and how vaccines and clean hands stop it: an investigation with people as dots.</summary>
    public class StopTheSpread : Grade8Scene
    {
        public const int People = 80, Ill = 2; const double Days = 6, X0 = -6.3, X1 = 2.3, Y0 = -3.2, Y1 = 2.5;
        public static readonly string[] Habits = { "Nothing special", "Wash hands, cover coughs" }, Kinds = { "Let it spread", "Explain" };
        /// <summary>How many people have been ill when a number of days has gone by. One ill person infects three others at first, or half as many with clean habits.</summary>
        public static double EverIll(int vaccinated, int habit, double days)
        {
            double n = People, s = n * (1 - 0.95 * vaccinated / 100.0) - Ill, i = Ill, all = Ill, rate = (habit == 0 ? 3.0 : 1.5) / Days; for (double t = 0; t < days; t += 0.25) { double more = Math.Min(s, rate * i * s / n * 0.25); s -= more; all += more; i += more - i / Days * 0.25; } return all;
        }
        LabChoice kind, habit; LabSlider vaccine; LabButton go, again; Grade8Trail trail; Shape box, graph, axes; Sign title, dayText, count, graphName, key; readonly V3[] at = new V3[People], v = new V3[People]; readonly double[] since = new double[People]; readonly bool[] safe = new bool[People]; readonly Random shake = new Random(12); double day = -1; readonly List<double> curve = new List<double>(); int round;
        public Grade8Trail Trail => trail; public int Caught => since.Count(t => t >= 0); public bool Over => day >= 90; bool Testing => kind.Index == 0;

        public override string Id => "stop-the-spread";
        public override string Title => "Stop the spread: vaccines and clean hands";
        public override string Topic => "Micro-organisms";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how vaccination and clean habits change the number of people who fall ill.";
        public override string[] Method => new[] { "Leave the vaccination at 0 %. Let the disease spread for 90 days, and record how many people were ill.", "Vaccinate 30 %, and then 60 %. Record each time.", "Put the vaccination back at 0 %, and let everyone wash hands and cover coughs.", "Compare the rows. Then choose Explain." };
        public override (string, string)[] Variables => new[] { ("Independent", "The percentage of people who are vaccinated"), ("Dependent", "The number of people who fall ill"), ("Controlled", "The disease, the number of people and their habits") };
        public override string Model => "This is an invented disease: each ill person infects about three others at first, and is ill for six days. The vaccine protects 95 of every 100 people. Real diseases differ, and people don't move about like dots.";

        protected override void Build()
        {
            Paper(); box = Pen("334155", 0.03); Draw(box, Box(X0, Y0, X1, Y1), 0.08); title = Words("", -2.0, 3.1, 0.34); dayText = Words("", 4.6, 3.1, 0.4, "1D4ED8"); count = Words("", 4.6, 2.35, 0.34, "DC2626"); axes = Pen("334155", 0.03); Draw(axes, new[] { Seg(2.95, -2.2, 6.3, -2.2), Seg(2.95, -2.2, 2.95, 1.5) }, 0.05); graph = Pen("DC2626", 0.04); graphName = Words("people who were ill, by day", 4.6, -2.6, 0.24, "475569"); key = Words("blue: healthy   red: ill   green: vaccinated   grey: was ill", -2.0, -3.5, 0.25, "475569");
            kind = Choice("kind", "What to do", Kinds, () => { if (Testing) Reset(); else New(); }); vaccine = Slider("vaccine", "Vaccinated", 0, 90, 10, 0, "%", Reset); habit = Choice("habit", "What everyone does", Habits, Reset); vaccine.Visible = habit.Visible = () => Testing;
            go = Button("go", "Let 90 days go by", () => { if (day >= 90) Reset(); day = 0; Message = "Two people are ill. Watch who catches it."; }, true); go.Visible = () => Testing && day < 0; again = Button("again", "Start again", Reset); again.Visible = () => Testing && day >= 0; trail = new Grade8Trail(this, Random, () => !Testing, "Next one", New);
            Read("Day", () => Num(Math.Max(0, Math.Floor(day)), 0)); Read("Were ill", () => $"{Caught} of {People}"); Table.Columns = new[] { new Column("Vaccinated", "%", 0), new Column("Habits"), new Column("People who were ill", "", 0) }; Table.Needed = 4; Table.MaxRows = 10; Reset(); Ask();
        }

        void Reset()
        {
            day = -1; curve.Clear(); int vac = (int)Math.Round(People * vaccine.Value / 100); for (int i = 0; i < People; i++) { at[i] = new V3(X0 + 0.5 + i % 10 * 0.85, Y0 + 0.45 + i / 10 * 0.69, 0); double w = shake.NextDouble() * 7; v[i] = new V3(Math.Cos(w), Math.Sin(w), 0) * 0.8; since[i] = -1; safe[i] = false; }
            var order = Enumerable.Range(0, People).Where(i => i != 44 && i != 27).OrderBy(_ => shake.Next()).Take(Math.Min(People - 2, vac)).ToArray(); foreach (int i in order) safe[i] = true; since[44] = since[27] = 0; Message = $"{Num(vaccine.Value, 0)} % of the people are vaccinated. How many will fall ill? Predict, then let the days go by.";
        }

        public void New() => Make(round++ % 3);
        /// <summary>0 how vaccines work, 1 how diseases spread, 2 why the others are safe too.</summary>
        public void Make(int which)
        {
            trail.Clear(); vaccine.Value = which == 2 ? 70 : which == 0 ? 40 : 0; habit.Index = 0; Reset(); day = 0;
            if (which == 0)
            {
                trail.Add("What is in a vaccine?", "a dead or weakened form of the germ, or a small part of it.", "A dead or weakened germ, or a part of it", ("A strong dose of the disease", "Then people would fall ill from it."), ("An antibiotic", "An antibiotic cures an infection with bacteria. A vaccine works before you are ill."));
                trail.Add("What does your body do after a vaccination?", "it learns to make antibodies against the germ.", "It learns to make antibodies", ("It kills all its own bacteria", "You need the useful ones."), ("Nothing, until you fall ill", "It prepares now, so that it is ready later."));
                trail.Add("When must you be vaccinated?", "before you meet the germ, so your body is ready.", "Before you meet the germ", ("When you are already very ill", "Then your body has no time to prepare."), ("After you are better", "Your body has then learned it the hard way."));
            }
            else if (which == 1)
            {
                trail.Add("Why does one cough infect many people?", "tiny drops with germs fly through the air, and land on hands and things.", "Tiny drops with germs reach the people around", ("The sound carries the germs", "Sound has no germs in it. What flies out of your mouth?"), ("Germs can jump several metres", "They don't move that far by themselves. What carries them?"));
                trail.Add("Why does soap help?", "soap loosens the germs, and the water washes them away.", "It loosens germs, and the water takes them away", ("It makes your hands cold", "Warm water with soap works too."), ("It is a vaccine for your skin", "A vaccine prepares the whole body, from the inside."));
                trail.Add("Why should an ill learner stay at home?", "fewer people meet the germ, so it spreads more slowly.", "Fewer people then meet the germ", ("Germs can't live in a house", "They can. Who is there to catch them?"), ("School work makes germs grow", "It is about the people in the classroom."));
            }
            else
            {
                trail.Add("Seven out of ten are vaccinated. Why are the other three safer too?", "the disease finds few people to infect, so it dies out.", "The disease finds too few people to infect", ("The vaccine jumps to them", "A vaccine protects only the body that got it. What stops the chain?"), ("They are stronger people", "They are the same as the rest. Look at who stands around them."));
                trail.Add("Who needs this protection most?", "babies and ill people who can't be vaccinated.", "Babies and people who are too ill for a vaccine", ("People who are vaccinated", "They are protected already."), ("Nobody", "Some people can't get a vaccine. Who?"));
                trail.Add("Edward Jenner made the first vaccine. Against which disease?", "smallpox. Since 1980 nobody has had it, because of vaccines.", "Smallpox", ("HIV", "There is still no vaccine against HIV."), ("Broken bones", "A vaccine works only against germs."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); title.Text = $"{People} people, {Num(vaccine.Value, 0)} % vaccinated"; dt = Math.Min(dt, 0.05); bool run = day >= 0 && day < 90; if (run) { day = Math.Min(90, day + dt * 6); int want = (int)Math.Round(EverIll((int)vaccine.Value, habit.Index, day));
                while (Caught < want)
                {   // the next to fall ill is the person nearest to someone who is ill now
                    int best = -1; double near = 1e9; for (int i = 0; i < People; i++) { if (since[i] >= 0 || safe[i]) continue; for (int j = 0; j < People; j++) { if (since[j] < 0 || day - since[j] > Days + 1) continue; double d = (at[i] - at[j]).Length; if (d < near) { near = d; best = i; } } } if (best < 0) best = Enumerable.Range(0, People).FirstOrDefault(i => since[i] < 0); if (best < 0 || since[best] >= 0) break; since[best] = day;
                }
                curve.Add(Caught); if (day >= 90 && Testing) Message = $"{Caught} of {People} people were ill. Record it, and change one thing."; }
            Scene.Dots.Clear(); for (int i = 0; i < People; i++) { at[i] += v[i] * dt; if (at[i].X < X0 + 0.2 || at[i].X > X1 - 0.2) v[i] = new V3(Math.Sign(-2.0 - at[i].X) * Math.Abs(v[i].X), v[i].Y, 0); if (at[i].Y < Y0 + 0.2 || at[i].Y > Y1 - 0.2) v[i] = new V3(v[i].X, Math.Sign(-0.35 - at[i].Y) * Math.Abs(v[i].Y), 0); bool was = since[i] >= 0, ill = was && Math.Max(0, day) - since[i] < Days; Ball(at[i].X, at[i].Y, ill ? 0.19 : 0.15, ill ? "DC2626" : was ? "94A3B8" : safe[i] ? "22C55E" : "60A5FA"); }
            dayText.Text = "day " + Num(Math.Max(0, Math.Floor(day)), 0); count.Text = $"{Caught} were ill"; graph.Visible = curve.Count > 3; if (graph.Visible) { int step = Math.Max(1, curve.Count / 60); V3 G(int k) => new V3(2.95 + 3.3 * (day * (k + 1) / curve.Count) / 90, -2.2 + 3.6 * curve[k] / People, 0); var l = new List<(V3, V3)>(); for (int k = 0; k + step < curve.Count; k += step) l.Add((G(k), G(k + step))); Draw(graph, l, 0.07); }
        }

        protected override Cell[] Measure()
        {
            if (!Testing) { Message = "Choose Let it spread to record."; return null; } if (day < 90) { Message = "Let the 90 days go by first."; return null; } if (Table.Rows.Any(r => r[0].Number == vaccine.Value && r[1].Text == Habits[habit.Index])) { Message = "You already have this row. Change one thing."; return null; }
            Message = "Recorded. Change only one thing for the next row."; return new Cell[] { vaccine.Value, Habits[habit.Index], Caught };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conclusion", Marks = 2, Ask = "Which conclusion fits your rows?", Options = new[] { "The more people are vaccinated, the fewer fall ill", "The more people are vaccinated, the more fall ill", "Vaccination makes no difference", "Vaccines are good" }, Why = "It names both variables and says how one changes with the other.",
                Slips = { new Slip { Option = 3, Code = "no-relation", Help = "That is an opinion. Name the two variables." } }
            });
            Questions.Add(new Question { Concept = "Variables", Marks = 3, Ask = "You compare 0 %, 30 % and 60 % vaccinated. Complete the table.", Gaps = new Gaps { Heads = new[] { "Variable", "In this test" }, Rows = new[] { "Independent | [0]", "Dependent | [1]", "Controlled | [2]" }, All = new[] { new Gap("The percentage vaccinated", "The number who fall ill", "The habits of the people") { Help = "Which one did you change?" }, new Gap("The number who fall ill", "The percentage vaccinated", "The habits of the people") { Help = "Which one did you count?" }, new Gap("The habits of the people", "The percentage vaccinated", "The number who fall ill") { Help = "Which one stayed the same?" } } }, Why = "Change one, count one, and keep the others the same." });
            Questions.Add(new Question
            {
                Concept = "How a vaccine works", Marks = 2, Ask = "How does a vaccine protect you?", Options = new[] { "It teaches your body to make antibodies before you meet the germ", "It kills the germs in the air around you", "It cures you when you are ill", "It makes your skin too thick for germs" }, Why = "When the real germ comes, your body is ready for it.",
                Slips = { new Slip { Option = 2, Code = "vaccine-cure", Help = "That is the work of medicine. When do you get a vaccine?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Habits", Marks = 2, Ask = "Which habit slows the spread of flu most directly?", Options = new[] { "Covering a cough and washing your hands", "Drinking more milk", "Sleeping under a mosquito net", "Taking antibiotics every day" }, Why = "Flu spreads with drops from a cough and with hands.",
                Slips = { new Slip { Option = 2, Code = "malaria", Help = "Flu is not carried by mosquitoes." }, new Slip { Option = 3, Code = "antibiotic-virus", Help = "Flu is caused by a virus." } }
            });
        }
    }

    /// <summary>Grade 8, a useful micro-organism: yeast, sugar and temperature, with the gas caught in a balloon.</summary>
    public class YeastBalloon : Grade8Scene
    {
        static readonly double[] Speed = { 0, 0.1, 0.35, 0.75, 1, 0.5, 0, 0, 0 };
        /// <summary>The gas in millilitres after 20 minutes. Yeast works best near 40 degrees Celsius, and dies near 60.</summary>
        public static double Gas(double t, int spoons) { int k = Math.Min(7, (int)(t / 10)); double f = Speed[k] + (Speed[k + 1] - Speed[k]) * (t / 10 - k); return Math.Round(400 * f * spoons / (spoons + 1.0) / 5) * 5; }
        public static readonly string[] Kinds = { "Grow the balloon", "Explain" };
        LabChoice kind; LabSlider heat, sugar; LabButton wait; Grade8Trail trail; Shape glass, mix, balloon, skin, bath, bathIn; Sign title, state, vol; double time = -1, phase; int round;
        public Grade8Trail Trail => trail; bool Testing => kind.Index == 0; double Now => Gas(heat.Value, (int)sugar.Value) * Math.Min(1, Math.Max(0, time));

        public override string Id => "yeast-balloon";
        public override string Title => "Yeast at work: the balloon that blows itself up";
        public override string Topic => "Micro-organisms";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the temperature at which yeast makes gas fastest, and explain why bread rises.";
        public override string[] Method => new[] { "Put two spoons of sugar in the bottle and keep it in water of 20 °C. Wait 20 minutes and record the gas.", "Do the same at 30, 40, 50 and 60 °C. Keep the sugar the same.", "Find the best temperature. What happens above it?", "Now keep the temperature the same and leave out the sugar." };
        public override (string, string)[] Variables => new[] { ("Independent", "The temperature of the water"), ("Dependent", "The volume of gas in the balloon"), ("Controlled", "The sugar, the yeast, the water and the time") };
        public override string[] Safety => new[] { "Water above 50 °C burns. Let your teacher pour it.", "Don't drink the mixture." };
        public override string Model => "Twenty minutes take four seconds. The gas follows a smooth rule here. Real yeast also needs some minutes to start, and its best temperature differs a little between kinds.";

        protected override void Build()
        {
            Paper(); title = Words("", 3.9, 2.3, 0.36); bathIn = Pen("DBEAFE", 0.018); bath = Pen("475569", 0.05); mix = Pen("E7D3A1", 0.03); glass = Pen("334155", 0.045); balloon = Pen("F87171", 0.035); skin = Pen("991B1B", 0.04); Draw(bath, new[] { Seg(-4.6, -0.6, -4.6, -3.2), Seg(-4.6, -3.2, 0.6, -3.2), Seg(0.6, -3.2, 0.6, -0.6) }, 0.1); Draw(glass, new[] { Seg(-2.9, -0.3, -2.9, -2.9), Seg(-2.9, -2.9, -1.1, -2.9), Seg(-1.1, -2.9, -1.1, -0.3), Seg(-2.9, -0.3, -2.3, 0.3), Seg(-1.1, -0.3, -1.7, 0.3), Seg(-2.3, 0.3, -2.3, 0.7), Seg(-1.7, 0.3, -1.7, 0.7) }, 0.09);
            state = Words("", 3.9, 1.2, 0.36, "475569"); vol = Words("", 3.9, 0.3, 0.7, "B91C1C"); kind = Choice("kind", "What to do", Kinds, () => { if (Testing) Reset(); else New(); }); heat = Slider("heat", "Temperature of the water", 0, 80, 10, 20, "°C", Reset); sugar = Slider("sugar", "Sugar", 0, 3, 1, 2, "spoons", Reset); heat.Visible = sugar.Visible = () => Testing; wait = Button("wait", "Wait 20 minutes", () => { time = 0; Message = "The yeast feeds on the sugar and gives off a gas."; }, true); wait.Visible = () => Testing && time < 0;
            trail = new Grade8Trail(this, Random, () => !Testing, "Next one", New); Read("Time", () => Num(Math.Floor(20 * Math.Min(1, Math.Max(0, time))), 0) + " min"); Read("Gas", () => Num(Math.Round(Now), 0) + " mL"); Table.Columns = new[] { new Column("Temperature", "°C", 0), new Column("Sugar", "spoons", 0), new Column("Gas", "mL", 0) }; Table.Needed = 4; Table.MaxRows = 12; Reset(); Ask();
        }
        void Reset() { time = -1; Message = sugar.Value == 0 ? "No sugar: the yeast has nothing to feed on. What will happen?" : $"Yeast, {Num(sugar.Value, 0)} spoon{(sugar.Value == 1 ? "" : "s")} of sugar and water of {Num(heat.Value, 0)} °C. Predict, then wait 20 minutes."; }

        public void New() => Make(round++ % 2);
        public void Make(int which)
        {
            trail.Clear(); heat.Value = which == 0 ? 40 : 60; sugar.Value = 2; time = 0;
            if (which == 0)
            {
                trail.Add("What is yeast?", "yeast is a fungus of single cells.", "A fungus: living single cells", ("A kind of sugar", "Sugar is its food."), ("A white powder that is not alive", "It only looks dead while it is dry. What happens in warm water?"));
                trail.Add("Which gas fills the balloon?", "the yeast respires and gives off carbon dioxide.", "Carbon dioxide", ("Oxygen", "Plants give off oxygen in the light. Yeast has no chlorophyll."), ("Steam", "The water does not boil."));
                trail.Add("Why does bread dough rise?", "the gas makes bubbles in the dough, and they make it swell.", "Bubbles of carbon dioxide make it swell", ("The flour grows", "Flour is not alive. What is?"), ("The dough takes in water from the air", "The dough becomes larger, not wetter."));
            }
            else
            {
                trail.Add("At 60 °C the balloon stays empty. Why?", "the heat killed the yeast.", "The heat killed the yeast", ("The sugar burned away", "Sugar burns far above 60 °C."), ("The yeast sleeps, as in the fridge", "That is true at 5 °C. What does great heat do to living cells?"));
                trail.Add("Why does dough rise slowly in winter?", "cold yeast works slowly.", "The yeast works slowly in the cold", ("The cold kills yeast at once", "It wakes up again when it gets warm."), ("There is less sugar in winter", "The recipe is the same all year."));
                trail.Add("How does a fridge keep food fresh for longer?", "micro-organisms grow slowly in the cold.", "Micro-organisms grow slowly in the cold", ("The cold kills them all", "Food in a fridge still goes off after some days."), ("The light in the fridge scares them", "The light goes off when you close the door.")); } trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); phase += dt; if (time >= 0 && time < 1) { time = Math.Min(1, time + dt / 4); if (time >= 1 && Testing) { double g = Gas(heat.Value, (int)sugar.Value); Message = g == 0 ? (sugar.Value == 0 ? "No gas. Without food the yeast does no work." : heat.Value < 10 ? "No gas: it is too cold for the yeast to work." : "No gas: the heat has killed the yeast.") : $"{Num(g, 0)} mL of carbon dioxide. Record it, and change one thing."; } }
            title.Text = "Yeast, sugar and warm water"; Rect(bathIn, -4.55, -3.15, 0.55, -1.0); bathIn.Colour = Mix("BFDBFE", "FECACA", heat.Value / 80); Rect(mix, -2.86, -2.86, -1.14, -1.2); state.Text = $"{Num(heat.Value, 0)} °C, {Num(sugar.Value, 0)} spoon{(sugar.Value == 1 ? "" : "s")} of sugar"; vol.Text = Num(Math.Round(Now), 0) + " mL"; double r = 0.28 + 0.95 * Math.Sqrt(Now / 300), cy = 0.75 + r * 0.95; bool limp = Now < 8; var p = Enumerable.Range(0, 32).Select(i => { double w = -2 * Math.PI * i / 32; return new V3(-2.0 + (limp ? 0.2 : r) * Math.Cos(w), (limp ? 1.05 : cy) + (limp ? 0.38 : r * 1.05) * Math.Sin(w), 0); }).ToArray(); balloon.Fill(p, new V3(0, 0, -1)); Draw(skin, Enumerable.Range(0, 32).Select(i => (p[i], p[(i + 1) % 32])), 0.05);
            Scene.Dots.Clear(); double speed = Gas(heat.Value, (int)sugar.Value) / 270; for (int i = 0; i < 16; i++) Ball(-2.7 + i % 8 * 0.2, -2.7 + i / 8 * 0.16, 0.06, "B45309", false, 0.06); if (time >= 0) for (int i = 0; i < 2 + 14 * speed && speed > 0; i++) { double s = (phase * (0.3 + 0.5 * speed) + i * 0.37) % 1; Ball(-2.65 + (i * 0.53) % 1.3, -2.6 + 1.5 * s, 0.05, "FFFFFF", false, 0.08); }
        }

        protected override Cell[] Measure()
        {
            if (!Testing) { Message = "Choose Grow the balloon to record."; return null; } if (time < 1) { Message = "Wait 20 minutes first."; return null; } if (Table.Rows.Any(r => r[0].Number == heat.Value && r[1].Number == sugar.Value)) { Message = "You already have this row. Change one thing."; return null; } Message = "Recorded. Change only one thing for the next row."; return new Cell[] { heat.Value, sugar.Value, Gas(heat.Value, (int)sugar.Value) };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The best temperature", Marks = 2, KeepOrder = true, Ask = "At which temperature does this yeast make the most gas?", Options = new[] { "0 °C", "20 °C", "40 °C", "80 °C" }, Right = 2, Why = "Below 40 °C it works more slowly, and above it the heat harms it.",
                Slips = { new Slip { Option = 3, Code = "hotter-better", Help = "Try 60 °C. Does the balloon still grow?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The control", Marks = 2, Ask = "Why do you also test a bottle without sugar?", Options = new[] { "To show that the yeast needs sugar to make the gas", "To save sugar", "To make the balloon larger", "Because yeast dies in sugar" }, Why = "Everything is the same but the sugar, so the sugar makes the difference.",
                Slips = { new Slip { Option = 2, Code = "control-purpose", Help = "Try it: how large does that balloon get?" } }
            });
            Questions.Add(new Question
            {
                Concept = "A fair test", Marks = 2, Ask = "You test 20 °C with one spoon of sugar and 40 °C with three. Why is this not fair?", Options = new[] { "Two things changed, so you can't tell which one made the difference", "The bottles are too small", "Yeast does not like sugar", "It is fair, because both have yeast" }, Why = "Change the temperature or the sugar, but not both.",
                Slips = { new Slip { Option = 3, Code = "two-variables", Help = "Count how many things differ between the two bottles." } }
            });
            Questions.Add(new Question
            {
                Concept = "Keeping food", Marks = 2, Ask = "Why does milk stay fresh for longer in a fridge?", Options = new[] { "Bacteria grow slowly in the cold", "The cold kills all bacteria", "Bacteria can't get into a fridge", "Cold milk has no sugar" }, Why = "Slowly is not the same as never: after some days it still turns sour.",
                Slips = { new Slip { Option = 1, Code = "cold-kills", Help = "Then the milk would never turn sour in a fridge." } }
            });
        }
    }

    /// <summary>Term 1: life and living.</summary>
    public class WordsLife : Grade8Words
    {
        public override string Id => "words-life"; public override string Title => "Words of Term 1: life and living"; public override string Subject => "Chemistry";
        protected override (string, string[])[] Groups => new[]
        {
            ("Photosynthesis and respiration", new[] { "Photosynthesis: plants make glucose with the energy of light", "Respiration: cells release energy from glucose", "Chlorophyll: the green substance that absorbs light", "Glucose: the sugar that plants make first", "Starch: the food that plants store", "Iodine solution: turns blue-black with starch", "Lime water: turns milky with carbon dioxide" }),
            ("Who eats whom", new[] { "Producer: an organism that makes its own food", "Herbivore: an animal that eats only plants", "Carnivore: an animal that eats other animals", "Omnivore: an animal that eats plants and animals", "Decomposer: an organism that breaks down dead matter", "Food chain: one line of who eats whom", "Food web: many food chains that are joined", "Predator: an animal that hunts others" }),
            ("Ecosystems", new[] { "Ecosystem: living and non-living things that affect each other in one area", "Habitat: the place where an organism lives", "Population: all the organisms of one kind in an area", "Community: all the populations in an area", "Biosphere: every place on Earth where there is life", "Biotic: living", "Abiotic: non-living", "Ecology: the study of living things and their surroundings" }),
            ("Change and balance", new[] { "Adaptation: a feature or behaviour that helps an organism to survive", "Interdependence: living things need each other", "Competition: two need the same food or space", "Camouflage: looking like the surroundings", "Extinct: not one is left alive", "Conservation: protecting nature for the future", "Overgrazing: animals eat plants faster than they grow back" }),
            ("Micro-organisms", new[] { "Micro-organism: a living thing too small to see with the eye", "Virus: it multiplies only inside a living cell", "Bacterium: one cell without a nucleus", "Protist: mostly one cell with a nucleus, such as an amoeba", "Fungus: yeast, mould or a mushroom", "Vaccine: it prepares your body for a germ", "Antibiotic: a medicine against bacteria", "Antibodies: what your body makes to fight a germ" })
        };
        protected override void Ask() { Match(0, "Photosynthesis and respiration", "Photosynthesis", "Respiration", "Chlorophyll"); Match(1, "Who eats whom", "Producer", "Herbivore", "Omnivore", "Decomposer"); Match(2, "Ecosystems", "Population", "Community", "Ecosystem"); Match(4, "Micro-organisms", "Virus", "Bacterium", "Vaccine", "Antibiotic"); }
    }
}
