using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The questions of 1 mark for the mock papers of Grade 9. An item makes the same kind of question with new numbers each time. Most items can be a multiple-choice
    /// question and a short answer; an item without a Reply is always multiple choice. See "Mock papers of Grade 9" in docs/maths-authoring.md.
    /// </summary>
    public class BankItem
    {
        /// <summary>The name for the tests, and the name of the idea for the learner. Both belong to one item only.</summary>
        public string Key = "", Concept = "";
        /// <summary>One of Grade9Maths, and the id of the activity that teaches it.</summary>
        public string Topic = "", Activity = "";
        public int Level;
        internal Func<Dice, BankDraft> Make;
        /// <summary>Whether it can be asked without options.</summary>
        public bool Short { get; internal set; }

        /// <summary>A question with new numbers. An answer by accident that is equal to a wrong one is thrown away, and the numbers are drawn again.</summary>
        internal BankDraft Draw(Random random)
        {
            var dice = new Dice(random);
            for (int i = 0; i < 200; i++) { var d = Make(dice); if (d != null && d.Sound) return d; }
            throw new InvalidOperationException("The numbers of " + Key + " never fit.");
        }
    }

    /// <summary>One question before it is a multiple-choice question or a short answer.</summary>
    class BankDraft
    {
        public string Ask = "", Right = "", Unit = "", Why = ""; public Reply Reply; public bool Rand;
        /// <summary>Wrong answers that learners give. The first one has help.</summary>
        public (string text, string help)[] Wrong = new (string, string)[0];
        /// <summary>Draws what the question is about, or null.</summary>
        public Action<BankFigure> See;
        public BankDraft In(string unit) { Unit = unit; return this; }
        public BankDraft Rands() { Rand = true; Reply = Reply.Money(Expr.Read(Right).Value); return this; }
        public BankDraft As(Reply reply) { Reply = reply; return this; }
        public BankDraft Look(Action<BankFigure> see) { See = see; return this; }

        string Text(string s) => Rand ? "R" + s : Reply == null ? s : "`" + s + "`" + (Unit == "" ? "" : Unit == "°" ? "°" : "\u00a0" + Unit);
        /// <summary>The right answer first, then the first three wrong ones.</summary>
        public string[] Options => new[] { Right }.Concat(Wrong.Take(3).Select(w => w.text)).Select(Text).ToArray();
        /// <summary>Four options that differ, and no wrong one that the marking would take for the right one.</summary>
        internal bool Sound => Options.Distinct().Count() == 4 && (Reply == null || Wrong.All(w => Reply.Judge(w.text).Is == Judged.Wrong));
    }

    /// <summary>Numbers by chance, in the words of the bank.</summary>
    class Dice
    {
        readonly Random random;
        public Dice(Random random) { this.random = random; }
        public int N(int from, int to) => random.Next(from, to + 1);
        /// <summary>A number from 1 to most, or its opposite.</summary>
        public int Signed(int from, int to) => N(from, to) * (random.Next(2) == 0 ? 1 : -1);
        public T One<T>(params T[] all) => all[random.Next(all.Length)];
        public T[] Mix<T>(params T[] all) => all.OrderBy(_ => random.Next()).ToArray();
        /// <summary>Two different numbers.</summary>
        public (int, int) Two(int from, int to) { int a = N(from, to), b; do b = N(from, to); while (b == a); return (a, b); }
        public (int a, int b, int c) Triple() => One((3, 4, 5), (6, 8, 10), (5, 12, 13), (9, 12, 15), (8, 15, 17), (12, 16, 20), (7, 24, 25), (15, 20, 25), (10, 24, 26));
    }

    public static partial class Grade9Bank
    {
        static readonly List<BankItem> all = new List<BankItem>(); static string topic = "", teaches = "";
        /// <summary>Every item, in the order of the topics.</summary>
        public static IReadOnlyList<BankItem> All => all;
        static Dictionary<string, BankItem> byConcept;
        /// <summary>The item with this Concept, or null.</summary>
        public static BankItem Find(string concept) => (byConcept ??= all.ToDictionary(i => i.Concept)).TryGetValue(concept ?? "", out var item) ? item : null;

        static Grade9Bank() { PaperOne(); PaperTwo(); var dice = new Random(1); foreach (var i in all) i.Short = i.Draw(dice).Reply != null; }

        static void Of(string name, string activity) { topic = name; teaches = activity; }
        static void Add(string key, string concept, int level, Func<Dice, BankDraft> make, string activity = null) => all.Add(new BankItem { Key = key, Concept = concept, Topic = topic, Activity = activity ?? teaches, Level = level, Make = make });

        /// <summary>A question with a typed answer: words, right answer, working, and wrong answers as mathematics. The marking takes every equal form.</summary>
        static BankDraft T(string ask, object right, string why, params (object text, string help)[] wrong) => new BankDraft { Ask = ask, Right = Say(right), Reply = Reply.Exact(Say(right)), Why = why, Wrong = wrong.Select(w => (Say(w.text), w.help)).ToArray() };
        /// <summary>The same for an expression.</summary>
        static BankDraft E(string ask, string right, Form form, string why, params (object text, string help)[] wrong) => T(ask, right, why, wrong).As(Reply.Expression(right, form));
        /// <summary>A multiple-choice question only. The options are texts, with ` signs around mathematics.</summary>
        static BankDraft C(string ask, string right, string why, params (string text, string help)[] wrong) => new BankDraft { Ask = ask, Right = right, Why = why, Wrong = wrong };
        static string Say(object v) => v switch { double d => Num(d, 6), int i when Math.Abs(i) >= 10000 => Num(i), _ => Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) };
        static string M(string maths) => "`" + maths + "`";
        static string Row(params int[] terms) => string.Join("; ", terms.Select(t => Quest.Text.Num(t))) + "; …";
        static string Ratio(int a, int b) => $"{a}\u00a0:\u00a0{b}";
        static int Gcd(int a, int b) => b == 0 ? Math.Abs(a) : Gcd(b, a % b);
        static string P(object x, object y) => $"({Say(x)} ; {Say(y)})";
        static string Neg(int n) => n < 0 ? $"({n})" : $"{n}";
    }
}
