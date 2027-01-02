using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The plan of a mock paper of Grade 9, in the layout of the GEC papers of 2026: Section A has 30 multiple-choice questions, Section B has 15 short answers of 1 mark, and
    /// Section C has 30 marks from three exam problems. Together 75 marks in 2 hours.
    /// </summary>
    static class Grade9Paper
    {
        public const int Marks = 75, Choices = 30, Shorts = 15, Written = 30, Least = 8, Most = 12;
        public const double Time = 2 * 60 * 60;

        /// <summary>For each topic: how many of the 45 questions of Sections A and B it gets, and how many of these are short answers. The shares follow the GEC papers of 2026.</summary>
        public static readonly Dictionary<string, (int all, int brief)> Share = new Dictionary<string, (int, int)>
        {
            [Grade9Maths.Numbers] = (7, 2), [Grade9Maths.Integers] = (5, 2), [Grade9Maths.Exponents] = (6, 2), [Grade9Maths.Patterns] = (4, 2), [Grade9Maths.Functions] = (3, 1), [Grade9Maths.Expressions] = (10, 3), [Grade9Maths.Equations] = (5, 2), [Grade9Maths.Graphs] = (5, 1),
            [Grade9Maths.Lines] = (6, 2), [Grade9Maths.Shapes] = (11, 3), [Grade9Maths.Measurement] = (5, 2), [Grade9Maths.Data] = (7, 2), [Grade9Maths.Chance] = (5, 2), [Grade9Maths.Objects] = (5, 2), [Grade9Maths.Transformations] = (6, 2)
        };
        /// <summary>How many of the 45 questions should have level 1, 2 and 3. Section C has most of the marks at levels 3 and 4.</summary>
        static readonly int[] Levels = { 16, 20, 9 };

        /// <summary>The items of Sections A and B, in the order of the topics. The best of a few draws is taken, by its levels.</summary>
        public static (BankItem[] choices, BankItem[] shorts) Questions(int paper, int seed)
        {
            var random = new Random(unchecked(seed * 31 + paper)); BankItem[] one = null, two = null; int least = int.MaxValue;
            for (int i = 0; i < 20; i++)
            {
                var choices = new List<BankItem>(); var shorts = new List<BankItem>();
                foreach (var t in Grade9Maths.Shelf.Topics.Where(t => t.Paper == paper))
                {
                    var (all, brief) = Share[t.Name]; var mixed = Grade9Bank.All.Where(x => x.Topic == t.Name).OrderBy(_ => random.Next()).ToArray();
                    var some = mixed.Where(x => x.Short).Take(brief).ToArray(); shorts.AddRange(some); choices.AddRange(mixed.Where(x => !some.Contains(x)).Take(all - brief));
                }
                int cost = Enumerable.Range(1, 3).Sum(l => { int off = choices.Concat(shorts).Count(x => x.Level == l) - Levels[l - 1]; return off * off; });
                if (cost < least) { least = cost; one = choices.ToArray(); two = shorts.ToArray(); }
            }
            return (one, two);
        }

        /// <summary>What a paper may do with each exam problem, as in Plan. The tests compare it with the problems.</summary>
        public static readonly Plan[] Problems =
        {
            new Plan(Grade9Maths.Numbers, "exam-money-sewing", "1:1:1 2:2:2 3:3:2 4:2:2 5:3:2 6:1:2<5 7:2:3"),
            new Plan(Grade9Maths.Integers, "exam-integers-mine", "1:2:1 2:2:2 3:3:2 4:3:3 5:2:2 6:1:1"),
            new Plan(Grade9Maths.Exponents, "exam-exponents-paper", "1:1:1 2:1:2 3:2:2 4:2:2 5:1:1 6:1:2 7:2:3"),
            new Plan(Grade9Maths.Patterns, "exam-patterns-tables", "1:1:1 2:2:2 3:1:2<2 4:3:3<2 5:1:2 6:2:3<2,5 7:1:3<2"),
            new Plan(Grade9Maths.Functions, "exam-functions-trip", "1:1:1 2:2:2 3:1:1 4:3:2 5:3:3<4 6:1:2<4 7:1:2"),
            new Plan(Grade9Maths.Expressions, "exam-algebra-kraal", "1:3:2 2:2:2 3:2:2<2 4:2:1<3 5:2:3 6:4:3"),
            new Plan(Grade9Maths.Equations, "exam-equations-hall", "1:1:1 2:2:3<1 3:2:2<2 4:1:2<3 5:4:3 6:4:4"),
            new Plan(Grade9Maths.Graphs, "exam-graphs-two-tanks", "1:1:1 2:1:1 3:2:2<1,2 4:1:2<3 5:2:2 6:3:3<3,5 7:1:2<6 8:1:2"),
            new Plan(Grade9Maths.Lines, "exam-angles-footbridge", "1:1:1 2:6:2 3:2:2 4:4:3 5:2:3<4 6:2:4"),
            new Plan(Grade9Maths.Shapes, "exam-triangles-river", "1:4:3 2:1:1<1 3:2:2 4:3:3 5:3:2<4 6:2:3<5"),
            new Plan(Grade9Maths.Measurement, "exam-measurement-playground", "1:2:2 2:3:2 3:2:2 4:4:3<1 5:2:2<3 6:2:2"),
            new Plan(Grade9Maths.Objects, "exam-objects-tank", "1:1:1 2:2:2 3:1:2<2 4:3:2 5:2:3<2,4 6:3:3 7:1:3"),
            new Plan(Grade9Maths.Transformations, "exam-transformations-wall", "1:1:1 2:2:2 3:1:2 4:2:2<3 5:2:2 6:2:3<5 7:2:3"),
            new Plan(Grade9Maths.Data, "exam-data-mealies", "1:1:1 2:1:1 3:1:2 4:2:2 5:3:3<3 6:2:2 7:1:2 8:1:3"),
            new Plan(Grade9Maths.Chance, "exam-chance-two-boxes", "1:1:1 2:1:1 3:4:2 4:2:2 5:3:3 6:2:2<4 7:1:1 8:1:3<7")
        };
        /// <summary>Each written question of a paper comes from one of these groups.</summary>
        public static readonly string[][][] Groups =
        {
            new[] { new[] { Grade9Maths.Expressions, Grade9Maths.Equations }, new[] { Grade9Maths.Patterns, Grade9Maths.Functions, Grade9Maths.Graphs }, new[] { Grade9Maths.Numbers, Grade9Maths.Integers, Grade9Maths.Exponents } },
            new[] { new[] { Grade9Maths.Lines, Grade9Maths.Shapes }, new[] { Grade9Maths.Measurement, Grade9Maths.Objects, Grade9Maths.Transformations }, new[] { Grade9Maths.Data, Grade9Maths.Chance } }
        };

        /// <summary>Every problem that a paper of Grade 9 can open, and the sections.</summary>
        public static readonly Dictionary<string, Func<Experiment>> Makers = Grade9Maths.Shelf.Items.Where(make => make() is MathsProblem).Concat(new Func<Experiment>[]
        {
            () => new Grade9Section(1, false), () => new Grade9Section(1, true), () => new Grade9Section(2, false), () => new Grade9Section(2, true)
        }).ToDictionary(make => make().Id);

        /// <summary>The parts of a paper: the id of each, its seed and the numbers of its questions.</summary>
        public static (string id, int seed, string[] numbers)[] Choose(int paper, Random random)
        {
            int seed = random.Next(1, 1000000); string[] Count(int n) => Enumerable.Range(1, n).Select(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var parts = new List<(string, int, string[])> { (Grade9Section.IdOf(paper, false), seed, Count(Choices)), (Grade9Section.IdOf(paper, true), seed, Count(Shorts)) };
            while (true)
            {
                var plans = Groups[paper - 1].Select(g => { var mine = Problems.Where(p => g.Contains(p.Topic)).ToArray(); return mine[random.Next(mine.Length)]; }).ToArray();
                for (int n = 0; n < 200; n++)      // a small problem needs two large ones beside it, so give each set of problems a real chance
                {
                    var some = plans.Select(p => Some(p, random)).ToArray(); if (some.Sum(x => x.Sum(q => q.Marks)) != Written) continue;
                    for (int i = 0; i < 3; i++) parts.Add((plans[i].Id, random.Next(1, 1000000), some[i].Select(q => q.Number).ToArray()));
                    return parts.ToArray();
                }
            }
        }

        /// <summary>Some of the questions of a problem, with those that they need: 8 to 12 marks from three questions or more, and at most two questions of 1 mark, because Sections A and B have enough of these.</summary>
        static PlanQuestion[] Some(Plan plan, Random random)
        {
            var all = plan.Questions; int marks = all.Sum(q => q.Marks), small = Math.Max(2, all.Where(q => q.Marks == 1).Count() - (marks - Least));
            while (true)
            {
                int set = random.Next(1, 1 << all.Length); bool In(int i) => (set >> i & 1) == 1;
                if (Enumerable.Range(0, all.Length).Any(i => In(i) && all[i].Needs.Any(n => !In(n)))) continue;
                var mine = all.Where((_, i) => In(i)).ToArray(); int sum = mine.Sum(q => q.Marks);
                if (sum >= Least && sum <= Most && mine.Length >= 3 && mine.Count(q => q.Marks == 1) <= small) return mine;
            }
        }
    }
}
