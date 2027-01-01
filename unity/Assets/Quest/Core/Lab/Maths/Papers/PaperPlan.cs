using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>One question of an exam problem, as the plan of a paper sees it.</summary>
    class PlanQuestion
    {
        /// <summary>The number in the problem without "1.", such as 2.1 for question 1.2.1.</summary>
        public string Number = "";
        public int Marks, Level;
        /// <summary>Always: the problem, or a control of its scene, names this question. Never: it can't be answered while the paper is sealed. Bookwork: a proof to know by heart.</summary>
        public bool Always, Never, Bookwork;
        /// <summary>The earlier questions that this one can't do without.</summary>
        public int[] Needs = new int[0];
    }

    /// <summary>
    /// What a mock paper may do with one exam problem. In Questions, "4:2:3!&lt;1,2" is question 1.4 with 2 marks at level 3. ! means that the paper always asks it,
    /// x never, b that it is bookwork, and &lt; that it is asked only together with 1.1 and 1.2. The tests compare this with the problems.
    /// </summary>
    class Plan
    {
        public readonly string Topic, Id; public readonly PlanQuestion[] Questions;
        Plan(string topic, string id, string questions)
        {
            Topic = topic; Id = id; var all = questions.Split(' '); var numbers = all.Select(q => q.Split(':')[0]).ToList();
            Questions = all.Select(q =>
            {
                var half = q.Split('<'); var part = half[0].Split(':'); string mark = part[2].Substring(1);
                return new PlanQuestion { Number = part[0], Marks = int.Parse(part[1]), Level = part[2][0] - '0', Always = mark.Contains("!"), Never = mark.Contains("x"), Bookwork = mark.Contains("b"), Needs = half.Length < 2 ? new int[0] : half[1].Split(',').Select(n => numbers.IndexOf(n)).ToArray() };
            }).ToArray();
            foreach (var q in Questions) if (q.Needs.Any(n => Questions[n].Never)) q.Never = true;
        }

        /// <summary>
        /// A question needs another one when the marking follows it (Follow), when its words or its memo name it, when it says "hence", or when a value, a name or an
        /// equation stands only there. When in doubt, it needs it. A new exam problem works without a line here (see Whole), and gives more choice with one.
        /// </summary>
        static readonly Plan[] written =
        {
            // Algebra
            new Plan(MathsTopic.Algebra, "exam-algebra-garden-path", "1:1:1 2:3:2 3:3:1 4:2:2<3 5:2:1 6:4:3 7:4:3"),
            new Plan(MathsTopic.Algebra, "exam-algebra-two-pumps", "1:2:1 2:2:1 3:3:2 4:3:2 5:2:2<4 6:4:3 7:4:4"),
            new Plan(MathsTopic.Algebra, "exam-algebra-safe-depth", "1:2:1 2:4:2 3:2:3<2 4:4:3<1 5:4:2 6:3:4"),
            new Plan(MathsTopic.Algebra, "exam-algebra-hidden-quadratic", "1:1:1 2:3:2 3:3:3<1,2 4:4:3 5:4:3 6:4:4<1"),
            new Plan(MathsTopic.Algebra, "exam-algebra-ladder-surd", "1:3:2 2:2:1 3:4:3 4:1:2<3 5:4:3 6:5:4"),
            new Plan(MathsTopic.Algebra, "exam-algebra-two-paths", "1:1:1 2:1:1 3:3:2<1,2 4:1:2<3 5:2:2<3 6:4:4 7:5:3 8:1:1<7"),
            new Plan(MathsTopic.Algebra, "exam-algebra-surd-tiles", "1:1:1 2:3:2 3:2:2 4:2:4<3 5:5:3 6:4:3<5 7:4:3"),
            new Plan(MathsTopic.Algebra, "exam-algebra-drone-net", "1:3:2 2:2:1<1 3:3:3 4:3:3<3 5:5:3 6:4:4"),
            new Plan(MathsTopic.Algebra, "exam-algebra-digits-and-powers", "1:4:3 2:2:2<1 3:3:3 4:4:4<3 5:3:3 6:4:4 7:4:3"),
            // Patterns
            new Plan(MathsTopic.Patterns, "exam-patterns-stadium-block", "1:2:1 2:2:2<1 3:2:2 4:2:1<2 5:3:3 6:3:3<2 7:4:4<6"),
            new Plan(MathsTopic.Patterns, "exam-patterns-tile-border", "1:1:1 2:4:2 3:2:2 4:3:3<2 5:3:3<2 6:4:3<2 7:4:4<2"),
            new Plan(MathsTopic.Patterns, "exam-patterns-diver-depth", "1:1:1 2:4:2 3:3:2<2 4:3:2<3 5:3:3<3 6:3:4<4 7:3:3"),
            new Plan(MathsTopic.Patterns, "exam-patterns-sigma-shelves", "1:2:1 2:3:2 3:5:3 4:4:3<3 5:4:3"),
            new Plan(MathsTopic.Patterns, "exam-patterns-savings-chain", "1:2:2 2:1:1<1 3:2:2<2 4:4:3<1 5:5:3<2 6:3:4<2"),
            new Plan(MathsTopic.Patterns, "exam-patterns-converge-x", "1:3:2! 2:2:1<1 3:2:1<1 4:3:4<1 5:4:3! 6:3:3<5"),
            new Plan(MathsTopic.Patterns, "exam-patterns-bounce-forever", "1:2:1 2:4:3 3:4:3 4:2:3 5:4:4 6:3:3"),
            new Plan(MathsTopic.Patterns, "exam-patterns-two-in-one", "1:2:1! 2:3:2 3:6:3 4:5:3 5:4:4"),
            new Plan(MathsTopic.Patterns, "exam-patterns-two-facts", "1:4:1 2:4:1 3:4:2 4:3:4 5:4:3 6:4:3<5"),
            // Functions
            new Plan(MathsTopic.Functions, "exam-functions-line-parabola", "1:3:1 2:2:2 3:1:1<2 4:3:2<1 5:2:2<1 6:4:3<4 7:2:3<6 8:2:4<4"),
            new Plan(MathsTopic.Functions, "exam-functions-hyperbola", "1:2:1 2:1:1<1 3:2:2 4:3:3<3 5:2:2<1 6:3:3<5 7:2:2<1 8:2:4 9:4:3"),
            new Plan(MathsTopic.Functions, "exam-functions-exponential-parabola", "1:3:2 2:1:1<1 3:2:3<1 4:2:3<1 5:3:2 6:1:1 7:4:3<1 8:2:2<7 9:2:2<7 10:2:4<7"),
            new Plan(MathsTopic.Functions, "exam-functions-hyperbola-line", "1:5:2 2:1:1<1 3:2:2<1 4:2:3<3 5:2:2<1 6:5:3<1 7:3:4<1"),
            new Plan(MathsTopic.Functions, "exam-functions-parabola-hyperbola", "1:1:1 2:1:1 3:2:2 4:3:2 5:3:2<4 6:3:3<5 7:3:3<5 8:4:4<5"),
            new Plan(MathsTopic.Functions, "exam-functions-inverse-line", "1:4:3 2:2:2<1 3:1:1<1 4:3:2<1 5:2:2<2,4 6:2:1<4 7.1:1:1<3 7.2:4:4<4,7.1"),
            new Plan(MathsTopic.Functions, "exam-functions-log-graph", "1:1:1 2:1:1 3:2:2 4:2:2<3 5:2:1<4 6:1:1<3 7:2:2<3 8:2:3<3 9:4:3<5"),
            new Plan(MathsTopic.Functions, "exam-functions-log-inverse", "1:1:1 2:2:2 3:3:2 4:1:1<3 5:2:2<3 6:1:1<1,3 7:3:2x 8:2:3<3 9:3:4<3"),
            new Plan(MathsTopic.Functions, "exam-functions-shift-reflect", "1:2:2 2:2:2 3:3:2<1 4:2:3<1 5:1:1<1 6:5:3 7:5:4"),
            new Plan(MathsTopic.Functions, "exam-functions-mirror-parabola", "1:2:1 2:3:2<1 3:1:1 4:2:3<1 5:3:2<2 6:2:2<2 7:5:4<2"),
            new Plan(MathsTopic.Functions, "exam-functions-bridge-cable", "1:3:2 2:1:1<1 3:3:2<1 4:3:2<1 5:2:3<1 6:2:3<1,2 7:5:4<1"),
            new Plan(MathsTopic.Functions, "exam-functions-draw-graphs", "1:2:1 2:2:1 3:1:1 4:2:2 5:3:2<1,2,4 6:2:3<5 7:3:2 8:2:3 9:3:4"),
            // Finance
            new Plan(MathsTopic.Finance, "exam-finance-price-rise", "1:3:2 2:2:1 3:4:3<2 4:4:2<2 5:3:3 6:4:4<2"),
            new Plan(MathsTopic.Finance, "exam-finance-tractor", "1:2:1 2:2:2 3:3:2<2 4:3:3<3 5:3:2 6:3:4 7:4:3"),
            new Plan(MathsTopic.Finance, "exam-finance-sinking-fund", "1:4:2 2:2:1 3:5:3<2 4:2:2<3 5:5:4<3"),
            new Plan(MathsTopic.Finance, "exam-finance-home-loan", "1:1:1 2:5:3 3:5:2 4:3:2<3 5:4:4<4 6:2:2<5"),
            new Plan(MathsTopic.Finance, "exam-finance-two-banks", "1:2:1 2:3:2<1 3:4:3<2 4:3:2 5:2:1<4 6:4:4<4"),
            new Plan(MathsTopic.Finance, "exam-finance-changing-rate", "1:2:1 2:3:2 3:4:2 4:2:1<3 5:3:2<3 6:4:3<5 7:5:4<5"),
            new Plan(MathsTopic.Finance, "exam-finance-how-long", "1:4:2 2:2:1<1 3:5:3 4:4:3<3 5:3:2 6:2:4"),
            new Plan(MathsTopic.Finance, "exam-finance-late-start", "1:2:1 2:5:3<1 3:4:3 4:2:2<3 5:3:3<2,4 6:4:4<5"),
            // Calculus
            new Plan(MathsTopic.Calculus, "exam-calculus-first-principles", "1.1:2:2<1.3 1.2:2:2<1.1 1.3:1:1<1.2 2:5:3 3:4:2 4:3:3<1.3 5:2:3<2"),
            new Plan(MathsTopic.Calculus, "exam-calculus-rules", "1.1:3:1 1.2:3:2 1.3:3:2 1.4:4:3 1.5:2:2 2:3:2<1.1 3.1:3:4<2 3.2:1:2<3.1"),
            new Plan(MathsTopic.Calculus, "exam-calculus-tangent-road", "1:2:1 2:3:2 3:5:3<2 4:2:2<2 5:4:3<2 6:3:4<2,5"),
            new Plan(MathsTopic.Calculus, "exam-calculus-cubic-graph", "1:4:2 2:2:1 3:3:2 4:4:3<1,3 5:3:2 6:3:3<4,5 7:2:2<4 8:3:4<4,7"),
            new Plan(MathsTopic.Calculus, "exam-calculus-cubic-concave", "1:2:1 2:4:2 3:2:2 4:4:2 5:3:3<4 6:6:3"),
            new Plan(MathsTopic.Calculus, "exam-calculus-derivative-graph", "1:1:1 2:2:2 3:1:2 4:2:2 5:2:2<4 6:4:3<2,3 7:5:3 8:3:4<7"),
            new Plan(MathsTopic.Calculus, "exam-calculus-motion", "1.1:1:1 1.2:2:2 1.3:3:2 1.4:2:2 1.5:4:4<1.3 2.1:3:2 2.2:5:3"),
            new Plan(MathsTopic.Calculus, "exam-calculus-find-cubic", "1:1:1 2:5:3 3:4:2<2 4:5:3 5:4:4"),
            new Plan(MathsTopic.Calculus, "exam-calculus-water-tank", "1.1:4:3 1.2:3:2<1.1 1.3:2:2<1.2 2.1:1:2 2.2:4:3<2.1 2.3:4:3<2.2 2.4:2:4<2.3"),
            new Plan(MathsTopic.Calculus, "exam-calculus-truck-and-tube", "1.1:1:1 1.2:3:3<1.1 1.3:4:3<1.2 1.4:2:2<1.3 2.1:1:2 2.2:3:3<2.1 2.3:3:2<2.2 2.4:2:2<2.3"),
            new Plan(MathsTopic.Calculus, "exam-calculus-rectangle-under-curve", "1:3:2 2:4:3<1 3:5:3 4:3:3 5:5:4<4"),
            new Plan(MathsTopic.Calculus, "exam-calculus-filling-dam", "1.1:3:2 1.2:2:1 1.3:2:2 1.4:3:2 1.5:2:3 1.6:2:4<1.4,1.5 2.1:3:3 2.2:2:2<2.1 2.3:2:2<2.1"),
            new Plan(MathsTopic.Calculus, "exam-calculus-cone-and-sphere", "1.1:1:1 1.2:2:1 1.3:3:3 1.4:3:2 1.5:2:4<1.4 2.1:2:1 2.2:4:3 2.3:3:2"),
            new Plan(MathsTopic.Calculus, "exam-calculus-shifted-cubic", "1:2:1 2:1:1 3:1:1 4:1:1<3 5:3:2<1 6:5:3<1 7:3:4 8:4:3"),
            // Probability
            new Plan(MathsTopic.Probability, "exam-probability-venn-sports", "1:1:1 2:3:2<1 3:3:3<2 4:2:2<3 5:2:2<3 6.1:3:2<3 6.2:2:3<6.1 7:3:4<6.2"),
            new Plan(MathsTopic.Probability, "exam-probability-pin-codes", "1:2:1 2:1:1<1 3:2:2 4:4:3 5:2:2<3,4 6:3:3<1 7:2:3<4 8:4:4"),
            new Plan(MathsTopic.Probability, "exam-probability-table", "1:1:1 2:3:2<1 3:3:2<2 4:2:1<2 5.1:1:2 5.2:2:2<5.1 5.3:2:3<5.2 6:5:4"),
            new Plan(MathsTopic.Probability, "exam-probability-bag-tree", "1:3:2 2:3:2<1 3:3:3 4:1:1 5.1:2:3 5.2:4:4<5.1 5.3:2:2<5.2"),
            new Plan(MathsTopic.Probability, "exam-probability-events", "1.1:1:1 1.2:2:2 2.1:1:1 2.2:3:3 2.3:2:3<2.2 2.4:2:3<2.2 3.1:3:3 3.2:3:2<3.1 3.3:3:4<3.2"),
            new Plan(MathsTopic.Probability, "exam-probability-rain-traffic", "1:3:2 2:3:2<1 3:4:3 4:2:1 5:3:3 6.1:3:3 6.2:3:4<6.1"),
            new Plan(MathsTopic.Probability, "exam-probability-seating", "1:1:1 2:1:1 3:2:2 4:4:3<1 5:3:3<1 6:4:3<1 7:2:2 8:4:4<1"),
            new Plan(MathsTopic.Probability, "exam-probability-word-letters", "1:2:1 2:3:3 3.1:4:3 3.2:1:2<3.1 3.3:1:1<3.2 4:4:3 5:2:2 6:3:4"),
            new Plan(MathsTopic.Probability, "exam-probability-only-one", "1.1:1:1 1.2:1:1<1.1 1.3:2:1<1.2 2.1:1:1 2.2:4:3 3:3:3 4.1:4:3 4.2:3:2"),
            // Statistics
            new Plan(MathsTopic.Statistics, "exam-statistics-regression", "1:3:1 2:2:2<1 3:2:1<1 4:1:1 5:2:2<3 6:3:3<1 7:1:2<1 8:2:3<1"),
            new Plan(MathsTopic.Statistics, "exam-statistics-deviation", "1:2:1 2:1:1<1 3:2:2<2 4:3:2<2 5:3:3<2 6:2:3<2 7:4:4<2 8:4:4<1"),
            new Plan(MathsTopic.Statistics, "exam-statistics-box-plots", "1:2:1 2:3:2 3:2:2!<1,2 4:2:1<2 5:1:1 6:3:3<3,5 7:3:3 8:3:3"),
            new Plan(MathsTopic.Statistics, "exam-statistics-ogive", "1:1:1 2:3:2<1 3:1:1<2 4:2:1<1 5:3:2<4 6:3:3<1 7:1:1<2 8:4:4<2"),
            new Plan(MathsTopic.Statistics, "exam-statistics-histogram", "1:2:1 2:3:2<1 3:2:2<1 4:2:3<3 5:3:2 6:1:1<5 7:4:3<5 8:2:3<2"),
            new Plan(MathsTopic.Statistics, "exam-statistics-outlier-line", "1:3:1 2:3:1<1 3:2:3<2 4:1:2<2 5:4:3<1 6:1:2<1 7:2:3<2 8:1:3<6"),
            new Plan(MathsTopic.Statistics, "exam-statistics-missing-values", "1.1:2:2 1.2:1:1<1.1 1.3:2:2<1.2 1.4:3:3<1.1 2:2:2 3.1:5:3 3.2:4:3<3.1"),
            // Analytical
            new Plan(MathsTopic.Analytical, "exam-analytical-triangle-farm", "1:2:1 2:3:2 3:2:2 4:4:2 5:4:3<3 6:3:3<2 7:5:4"),
            new Plan(MathsTopic.Analytical, "exam-analytical-parallelogram-roof", "1:2:1 2:2:2<1 3:2:1<1 4:3:3<2 5:4:2 6:3:3<5 7:4:3<6,1 8:3:4<6,1"),
            new Plan(MathsTopic.Analytical, "exam-analytical-circle-expanded", "1:3:2 2:1:1<1 3:3:2<1 4:2:1<1 5:1:1<2,4 6:4:3<1 7:6:4<2"),
            new Plan(MathsTopic.Analytical, "exam-mast-and-road", "1:3:2 2:2:1<1 3:3:1<2 4:3:2<3 5:2:2<4 6:4:3<2 7:3:3<2 8:4:4<4"),
            new Plan(MathsTopic.Analytical, "exam-analytical-circle-triangle", "1:1:1 2:4:2<1 3:2:1<2 4:2:1<3 5:2:2<4 6:5:3<4 7:4:4<3"),
            new Plan(MathsTopic.Analytical, "exam-analytical-semicircle", "1:2:1 2:2:2 3:5:3<1,2 4:4:3<1 5:4:2<4 6:3:3<5"),
            new Plan(MathsTopic.Analytical, "exam-analytical-two-circles", "1:3:2 2:4:3<1 3:3:2<2 4:3:3<3 5:6:4<4 6:1:2<1"),
            new Plan(MathsTopic.Analytical, "exam-analytical-kite", "1:2:1 2:4:2<1 3:1:2<2 4:5:4<3 5:3:3<4 6:2:2<4 7:3:3<6"),
            new Plan(MathsTopic.Analytical, "exam-analytical-tangent-length", "1:2:1 2:2:2<1 3:4:2<1 4:5:3<2,3 5:2:3<4 6:4:3<3 7:1:2<1"),
            new Plan(MathsTopic.Analytical, "exam-analytical-inclination", "1:2:2 2:2:1 3:2:2<1,2 4:1:1<3 5:2:2<4 6:3:3<5 7:4:3<3 8:4:4<4"),
            new Plan(MathsTopic.Analytical, "exam-analytical-moved-circle", "1:1:1 2:2:1 3:2:1<2 4:3:2 5:3:2<2 6:4:3 7:3:3<2 8:2:4<1,7"),
            // Trigonometry
            new Plan(MathsTopic.Trigonometry, "exam-trig-terminal-arm", "1:2:1 2.1:1:1<1 2.2:2:2<1 3:3:2<1 4:3:2 5:4:3<1,4 6:4:4<1"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-reduction", "1.1:2:1! 1.2:3:2 1.3:3:2 1.4:4:3 1.5:3:4 2:5:3"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-exact-values", "1.1:2:1b 1.2:2:1b 2.1:1:1 2.2:3:2<2.1 3:4:3 4:4:3 5:4:4"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-prove-identity", "1.1:4:3 1.2:3:2<1.1 1.3:3:3<1.2 2.1:4:3 2.2:4:4<2.1"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-general-solution", "1.1:3:2! 1.2:4:2<1.1 2.1:5:3! 2.2:3:3<2.1 3:5:3!"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-double-in-terms", "1.1:2:2 1.2:5:3 2.1:6:3 2.2:3:4<2.1 3.1:3:3 3.2:1:2<3.1"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-compound", "1:3:1b 2.1:2:2 2.2:2:3<2.1 2.3:5:3!<2.2 3:3:3 4:3:4"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-graph-shift", "1:1:1 2:3:2 3:2:2 4:2:3 5.1:2:3 5.2:4:4<2 6:2:2"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-graphs-cross", "1:1:1 2:1:2 3:2:2 4:5:3<2 5.1:2:2<2 5.2:2:3<4 6:2:3<4 7:3:4"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-rule-proof", "1.1:2:1b 1.2:1:1b<1.1 2:4:1b 3:3:2 4:4:3 5:4:3<1.2"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-two-dimensions", "1:3:2 2:3:2<1 3:4:3<2 4:4:3<3 5:4:4<2"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-tower-letters", "1:2:2 2:4:3<1 3:3:3<2 4:5:3<1 5:3:2<2 6:3:4<5"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-net-stage", "1:5:1b 2:2:2 3:2:1<2 4:3:2<2,1 5:4:3<3,4 6:4:3<2"),
            new Plan(MathsTopic.Trigonometry, "exam-trig-conditions", "1:2:1 2:1:1 3:2:1 4:5:3 5.1:4:4 5.2:2:2<5.1 6:6:3"),
            // Euclid
            new Plan(MathsTopic.Euclid, "exam-euclid-chord-lengths", "1:5:1b 2:3:2 3:1:2<2 4:4:3<2 5:2:1! 6:4:3!<5"),
            new Plan(MathsTopic.Euclid, "exam-euclid-circle-angles", "1:2:2 2:1:1<1 3:2:2<1,2 4:2:1<1 5:3:2<3 6:3:3<5 7:5:3"),
            new Plan(MathsTopic.Euclid, "exam-euclid-centre-proof", "1:5:1b 2:3:2 3:5:3 4:2:2<3 5.1:2:1 5.2:3:4<5.1"),
            new Plan(MathsTopic.Euclid, "exam-euclid-cyclic-proof", "1:5:1b 2:3:2 3:4:3<2 4:1:1<2 5:3:3<3,4 6:4:4<2"),
            new Plan(MathsTopic.Euclid, "exam-euclid-tangent-chord", "1:5:1b 2:3:2 3:2:1<2 4:2:2<2,3 5:4:3<3 6:4:3"),
            new Plan(MathsTopic.Euclid, "exam-euclid-prove-cyclic", "1:5:3 2:4:3<1 3:3:2 4:2:2<3 5:3:3<3 6:3:4<4"),
            new Plan(MathsTopic.Euclid, "exam-euclid-proportion-proof", "1:6:1b 2:4:2 3:2:2<2 4:4:3 5:4:3<4"),
            new Plan(MathsTopic.Euclid, "exam-euclid-proportion", "1:3:2 2:3:3<1 3:3:3<2 4:4:4<3 5:2:1 6:4:4<5"),
            new Plan(MathsTopic.Euclid, "exam-euclid-prove-tangent", "1:3:2 2:5:3<1 3:4:3 4:2:2<3 5:4:4<1,4 6:2:3<5"),
            new Plan(MathsTopic.Euclid, "exam-euclid-equal-sides", "1:5:1b 2:2:2 3:2:2<2 4:3:3<3 5:3:3<4 6:5:4<2,5"),
            new Plan(MathsTopic.Euclid, "exam-euclid-last-rider", "1:5:1 2:1:1<1 3:4:3 4:2:2<3 5:4:3<4 6:4:4<3"),
            new Plan(MathsTopic.Euclid, "exam-euclid-similar-proof", "1:6:1b 2:3:2 3:3:2<2 4:4:3<2,3 5:4:4<2"),
            new Plan(MathsTopic.Euclid, "exam-euclid-similar-circle", "1:3:2 2:3:2<1 3:2:2<2 4:4:3 5:3:3<2,4 6:4:4<2")        };

        static readonly Dictionary<string, Func<Experiment>> grade12 = new[]
        {
            AlgebraMathsExam.All, PatternsMathsExam.All, FunctionsMathsExam.All, FinanceMathsExam.All, CalculusMathsExam.All, ProbabilityMathsExam.All, StatisticsMathsExam.All, AnalyticalMathsExam.All, TrigonometryMathsExam.All, EuclidMathsExam.All
        }.SelectMany(x => x).ToDictionary(make => make().Id);
        /// <summary>One plan for each exam problem, in the order of the papers and from the easiest to the hardest.</summary>
        public static readonly Plan[] All;
        /// <summary>The plans of Grade 8, in the order of its papers.</summary>
        public static readonly Plan[] Grade8;
        static readonly Dictionary<string, Func<Experiment>> makers;
        static Plan()
        {
            var grade8 = Grade8Lab.All.Select(make => (make, e: make())).Where(x => x.e.Kind == Kind.Exam).ToArray();
            makers = grade12.Concat(grade8.Select(x => new KeyValuePair<string, Func<Experiment>>(x.e.Id, x.make))).ToDictionary(x => x.Key, x => x.Value);
            All = grade12.Keys.Select(id => written.FirstOrDefault(p => p.Id == id) ?? Whole(id)).ToArray();
            Grade8 = grade8.OrderBy(x => Array.IndexOf(Grade8Paper.Topics, x.e.Topic)).Select(x => Grade8Paper.Questions.TryGetValue(x.e.Id, out string q) ? new Plan(x.e.Topic, x.e.Id, q) : Whole(x.e.Id)).ToArray();
        }

        /// <summary>
        /// The careful plan of a problem that has no line yet: each question needs the one before it, so a paper can only leave out the last ones. A question that the
        /// problem or a control names is always asked, and a drawing that can't be made while the paper is sealed is never asked, nor are the questions after it.
        /// </summary>
        internal static Plan Whole(string id)
        {
            var e = Open(id, 1); var all = e.Questions; string named = string.Join(" ", e.Problem.Concat(e.Controls.Select(c => c.Label)).Concat(e.Controls.OfType<LabChoice>().SelectMany(c => c.Options)));
            bool Shut(Question q) => q.Check != null && q.Uses.Select(u => e.Controls.FirstOrDefault(c => c.Id == u)).All(c => c == null || !c.Visible() || !c.Enabled());
            return new Plan(e.Topic, id, string.Join(" ", all.Select((q, i) => $"{q.Number.Substring(2)}:{q.Marks}:{q.Level}{(Shut(q) ? "x" : named.Contains(q.Number) ? "!" : "")}{(q.Ask.Contains("Prove the theorem") ? "b" : "")}{(i > 0 ? "<" + all[i - 1].Number.Substring(2) : "")}")));
        }
        /// <summary>Opens a problem, or gives null when there is no such problem any more.</summary>
        public static ExamProblem Open(string id, int seed) { if (!makers.TryGetValue(id, out var make)) return null; var e = (ExamProblem)make(); e.Start(seed); return e; }
    }

    /// <summary>Chooses the problems of a paper, and which of their questions it leaves out.</summary>
    static class PaperPlan
    {
        /// <summary>
        /// The marks of each topic in the exam guidelines, which allow 3 marks more or less, and the kinds of problem that share them, as in the real papers: Statistics
        /// has a question with a line and one with a set of data, and Analytical geometry one with lines and one with circles. "" takes every problem that no other
        /// kind of the topic names, so a new problem finds a place by itself.
        /// </summary>
        public static readonly (string topic, int marks, string[] kinds)[][] Topics =
        {
            new[]
            {
                (MathsTopic.Algebra, 25, new[] { "", "" }), (MathsTopic.Patterns, 25, new[] { "tile-border diver-depth", "" }),
                (MathsTopic.Functions, 35, new[] { "exponential-parabola inverse-line log-graph log-inverse mirror-parabola", "" }), (MathsTopic.Finance, 15, new[] { "" }),
                (MathsTopic.Calculus, 35, new[] { "first-principles rules", "water-tank truck-and-tube rectangle-under-curve cone-and-sphere filling-dam motion", "" }), (MathsTopic.Probability, 15, new[] { "pin-codes seating word-letters", "" })
            },
            new[]
            {
                (MathsTopic.Statistics, 20, new[] { "regression outlier-line", "" }), (MathsTopic.Analytical, 40, new[] { "triangle-farm parallelogram-roof inclination kite", "" }),
                (MathsTopic.Trigonometry, 50, new[] { "graph-shift graphs-cross", "rule-proof two-dimensions tower-letters net-stage", "" }), (MathsTopic.Euclid, 40, new[] { "proportion-proof proportion similar-proof similar-circle prove-tangent last-rider", "" })
            }
        };
        static bool Is(Plan p, string name) => p.Id.EndsWith("-" + name, StringComparison.Ordinal) && p.Id.Split('-').Length == 2 + name.Split('-').Length;
        /// <summary>The problems of one kind of a topic, in the papers of a grade.</summary>
        public static Plan[] Kind(string topic, string[] kinds, string kind, PaperRules rules = null) => (rules ?? PaperRules.Grade12).Plans.Where(p => (rules ?? PaperRules.Grade12).Part(p.Topic) == topic && (kind == "" ? !kinds.Any(k => k.Split(' ').Any(n => Is(p, n))) : kind.Split(' ').Any(n => Is(p, n)))).ToArray();
        public const int Marks = 150, TopicTolerance = 3, Bookwork = 12, LeastOfProblem = 8;
        /// <summary>The marks at levels 1 to 4 that the guidelines ask: 20 %, 35 %, 30 % and 15 %, times ten.</summary>
        public static readonly int[] Levels = { 300, 525, 450, 225 };
        /// <summary>
        /// How far a paper may be from them, in marks times ten: 2 %, 5 %, 5 % and 4 % of the paper. The search goes on until a paper is inside, and takes the closest of its
        /// round. Level 1 had 6 % of room until December 2026, and papers then had only 16 % at level 1. With more questions of level 1 in the problems, 100 papers now
        /// have 19 % (Paper 1) and 20 % (Paper 2) at level 1, and a paper takes less time to find.
        /// </summary>
        public static readonly int[] LevelTolerance = { 30, 75, 75, 60 };

        class Try
        {
            public Plan[] Plans; public bool[][] Asked;
            readonly (string topic, int marks, string[] kinds)[] topics; readonly PaperRules rules; readonly bool theorems;
            public Try(PaperRules rules, int paper, Random random)
            {
                this.rules = rules; topics = rules.Topics[paper - 1]; theorems = rules.Theorems && paper == 2;
                var plans = new List<Plan>();
                foreach (var t in topics) foreach (string kind in t.kinds) { var free = Kind(t.topic, t.kinds, kind, rules).Where(p => !plans.Contains(p)).ToArray(); plans.Add(free[random.Next(free.Length)]); }
                Plans = plans.OrderBy(p => Array.IndexOf(rules.Plans, p)).ToArray();
                Asked = Plans.Select(p => p.Questions.Select(q => !q.Never).ToArray()).ToArray();
            }

            public Try(PaperRules rules, int paper, Plan[] plans, bool[][] asked) { this.rules = rules; topics = rules.Topics[paper - 1]; theorems = rules.Theorems && paper == 2; Plans = plans; Asked = asked; }

            /// <summary>Asks a question that was left out, with those that it needs, or leaves one out, with those that need it. False when that may not be done.</summary>
            public bool Turn(int p, int q, List<(int p, int q)> turned)
            {
                bool on = !Asked[p][q]; var all = Plans[p].Questions; if (on ? all[q].Never : all[q].Always) return false;
                Asked[p][q] = on; turned.Add((p, q));
                var asked = Asked[p]; var mine = all[q].Needs; if (on && mine.Length == 0) return true;       // this runs thousands of times, also on a slow phone
                for (int i = 0; i < all.Length; i++)
                {
                    if (asked[i] == on) continue;
                    var needs = on ? mine : all[i].Needs; if (needs.Length == 0 || Array.IndexOf(needs, on ? i : q) < 0) continue;
                    if (!Turn(p, i, turned)) return false;
                }
                return true;
            }

            /// <summary>0 for a paper that keeps every rule, and more for one that is further away. Near says that it keeps them all, also those for the levels.</summary>
            public int Cost(out bool near)
            {
                int total = 0, bookwork = 0, theorem = 0, left = 0, broken = 0, cost = 0; var level = new int[4]; int at = 0;
                foreach (var t in topics)
                {
                    int marks = 0;
                    for (int n = 0; n < t.kinds.Length; n++, at++)
                    {
                        int part = 0, count = 0; var all = Plans[at].Questions;
                        for (int i = 0; i < all.Length; i++)
                        {
                            var q = all[i]; if (!Asked[at][i]) { left += q.Marks; continue; }
                            part += q.Marks; count++; level[q.Level - 1] += q.Marks; if (q.Bookwork) { bookwork += q.Marks; if (t.topic == MathsTopic.Euclid) theorem++; }
                        }
                        marks += part; broken += Math.Max(0, rules.Least - part) + 4 * Math.Max(0, 3 - count);
                    }
                    total += marks; broken += Math.Max(0, Math.Abs(marks - t.marks) - rules.TopicTolerance); cost += Math.Abs(marks - t.marks);
                }
                broken += 2 * Math.Abs(total - rules.Marks);
                if (theorems) broken += Math.Max(0, bookwork - Bookwork) + (theorem == 0 ? 5 : 0);      // Paper 2 asks the proof of a theorem
                bool close = true;
                for (int i = 0; i < 4; i++) { int off = Math.Abs(10 * level[i] - rules.Levels[i]); cost += off * off / 200; if (off > rules.LevelTolerance[i]) { close = false; cost += 200; } }
                near = broken == 0 && close; return cost + 100 * broken + left / 8;
            }
        }

        /// <summary>
        /// The problems in the order of the paper, each with the numbers of its questions. Each round takes other problems at random and turns a few of their questions at a
        /// time: at first a worse paper is often kept, and at the end never. The first round whose best paper keeps every rule is taken, so the papers stay different.
        /// </summary>
        public static (string id, string[] numbers)[] Choose(int paper, Random random, PaperRules rules = null)
        {
            rules = rules ?? PaperRules.Grade12;
            Plan[] plans = null; bool[][] asked = null; int least = int.MaxValue; bool near = false;
            for (int round = 0; round < Rounds && !near; round++)
            {
                var t = new Try(rules, paper, random); int cost = t.Cost(out near); var turned = new List<(int p, int q)>();
                for (int step = 0; step < Steps; step++)
                {
                    // Two or three questions at a time, because one alone changes the number of marks.
                    int room = 160 * (Steps - 1 - step) / Steps * (Steps - step) / Steps; bool may = true; turned.Clear();
                    for (int n = 1 + random.Next(3); n > 0 && may; n--) { int p = random.Next(t.Plans.Length); may = t.Turn(p, random.Next(t.Plans[p].Questions.Length), turned); }
                    int now = may ? t.Cost(out near) : int.MaxValue;
                    if (may && now <= cost + (room > 0 ? random.Next(room) : 0)) cost = now; else { for (int i = turned.Count - 1; i >= 0; i--) t.Asked[turned[i].p][turned[i].q] ^= true; continue; }
                    if (cost < least) { least = cost; plans = t.Plans; asked = t.Asked.Select(a => a.ToArray()).ToArray(); }
                }
                near = least < int.MaxValue && new Try(rules, paper, plans, asked).Cost(out near) >= 0 && near;
            }
            return plans.Select((p, i) => (p.Id, p.Questions.Where((_, k) => asked[i][k]).Select(q => q.Number).ToArray())).ToArray();
        }
        const int Rounds = 100, Steps = 4000;
    }
}
