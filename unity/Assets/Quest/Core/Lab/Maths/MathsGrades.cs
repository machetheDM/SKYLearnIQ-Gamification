using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A Mathematics item made for one grade below 12. Every other Mathematics item is Grade 12, and some of those stand on a lower grade's shelf too.</summary>
    public interface IMathsGrade { int Grade { get; } }

    /// <summary>
    /// Which grades' shelves show each Mathematics item. An item keeps its own topic (one of MathsTopic), so stars and mock papers still work;
    /// a grade may only show the topic under its own CAPS name. Grade 11: see docs/mathematics-grade-11-plan.md. Other grades add their own
    /// entries to Also and Names, and their own IMathsGrade items.
    /// </summary>
    public static class MathsGrades
    {
        /// <summary>Items made for Grade 12 that also stand on a lower grade's shelf, for each grade. Only items with no Grade 12 work in them.</summary>
        public static readonly Dictionary<int, HashSet<string>> Also = new Dictionary<int, HashSet<string>>
        {
            [11] = new HashSet<string>
            {
                // Algebra: every activity, and the exam problems of Question 1, which is Grade 11 work
                "algebra-tiles", "roots-and-water-level", "paths-that-meet", "share-the-bus", "tunnel-inequality", "power-blocks", "cube-powers", "surd-squares", "squaring-trap",
                "exam-algebra-garden-path", "exam-algebra-two-pumps", "exam-algebra-safe-depth", "exam-algebra-hidden-quadratic", "exam-algebra-ladder-surd", "exam-algebra-two-paths",
                "exam-algebra-surd-tiles", "exam-algebra-drone-net", "exam-algebra-digits-and-powers",
                // Number patterns: quadratic patterns only (the series, sums and geometric sequences are Grade 12)
                "tile-pattern", "exam-patterns-diver-depth",
                // Functions with p; no inverses, logarithms or derivatives
                "water-jet-parabola", "hyperbola-share", "exponential-pond", "graph-shifter", "average-gradient-road", "compare-graphs",
                "exam-functions-line-parabola", "exam-functions-hyperbola", "exam-functions-draw-graphs", "exam-functions-hyperbola-line", "exam-functions-parabola-hyperbola",
                "exam-functions-shift-reflect",
                // Finance: growth, decay and rates; no annuities or logarithms
                "simple-or-compound", "effective-rate", "money-timeline",
                // Probability: no counting
                "venn-field", "two-way-table", "tree-roads", "many-tries",
                "exam-probability-venn-sports", "exam-probability-table", "exam-probability-bag-tree", "exam-probability-only-one", "exam-probability-events", "exam-probability-rain-traffic",
                // Statistics: no regression
                "move-the-mean", "box-and-whisker", "histogram-to-ogive",
                "exam-statistics-deviation", "exam-statistics-box-plots", "exam-statistics-ogive", "exam-statistics-histogram", "exam-statistics-missing-values",
                // Analytical geometry: lines only, no circles
                "town-map", "triangle-lines", "inclination-boom", "shape-prover",
                "exam-analytical-triangle-farm", "exam-analytical-parallelogram-roof", "exam-analytical-inclination",
                // Trigonometry: no compound or double angles
                "unit-circle-wheel", "reduction-mirrors", "general-solution-coil", "wave-printer", "triangle-rules", "twelve-matches",
                "exam-trig-graph-shift", "exam-trig-rule-proof", "exam-trig-two-dimensions",
                // Euclidean geometry: the circle theorems and quadrilaterals; no proportion or similarity
                "chord-and-centre", "angle-at-centre", "cyclic-quad-hinges", "tangent-chord-swing", "kite-sticks",
                "exam-euclid-chord-lengths", "exam-euclid-circle-angles", "exam-euclid-centre-proof", "exam-euclid-cyclic-proof", "exam-euclid-tangent-chord", "exam-euclid-prove-cyclic",
            },
        };

        /// <summary>The topics of each lower grade, in the order of its papers, and the name that grade's CAPS gives each one.</summary>
        public static readonly Dictionary<int, (string topic, string name)[]> Names = new Dictionary<int, (string, string)[]>
        {
            [11] = new[]
            {
                (MathsTopic.Algebra, "Exponents, surds, equations and inequalities"), (MathsTopic.Patterns, "Number patterns"), (MathsTopic.Functions, "Functions and graphs"),
                (MathsTopic.Finance, "Finance, growth and decay"), (MathsTopic.Probability, "Probability"),
                (MathsTopic.Statistics, "Statistics"), (MathsTopic.Analytical, "Analytical geometry"), (MathsTopic.Trigonometry, "Trigonometry"),
                (MathsTopic.Euclid, "Euclidean geometry and measurement"),
            },
        };

        /// <summary>The grades whose shelf shows this item. Items that are not Mathematics are Grade 12 here.</summary>
        public static int[] Of(Experiment e)
        {
            if (e.Subject != "Mathematics") return new[] { 12 };
            if (e is IMathsGrade g) return new[] { g.Grade };
            return Also.Where(kv => kv.Value.Contains(e.Id)).Select(kv => kv.Key).Append(12).OrderBy(x => x).ToArray();
        }

        public static bool On(Experiment e, int grade) => Of(e).Contains(grade);

        /// <summary>What a grade calls the topic: its CAPS name, or the Grade 12 name.</summary>
        public static string TopicName(string topic, int grade) =>
            Names.TryGetValue(grade, out var names) && names.Any(n => n.topic == topic) ? names.First(n => n.topic == topic).name : topic;

        /// <summary>The topics that a grade's shelf has, in the order of its papers.</summary>
        public static string[] Topics(int grade) =>
            Names.TryGetValue(grade, out var names) ? names.Select(n => n.topic).ToArray() : MathsTopic.Paper1.Concat(MathsTopic.Paper2).ToArray();
    }
}
