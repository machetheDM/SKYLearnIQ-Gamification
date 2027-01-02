using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Which activity teaches each question of the exam problems, from docs/atp-coverage-maths.md. Every exam problem has a line here: its id, the
    /// activity that teaches most of it, and then other activities with the Concepts that they teach. A test checks the ids and the Concepts.
    /// </summary>
    public static class Teaches
    {
        static readonly Dictionary<string, (string main, Dictionary<string, string> other)> All = new Dictionary<string, (string, Dictionary<string, string>)>();
        static readonly List<string> Order = new List<string>(); static int grade = 12; static readonly Dictionary<string, int> Grades = new Dictionary<string, int>();

        static void Add(string problem, string main, params string[] others)
        {
            if (All.ContainsKey(problem)) throw new InvalidOperationException(problem + " has two lines.");
            var other = new Dictionary<string, string>();
            foreach (var line in others) { int at = line.IndexOf(": ", StringComparison.Ordinal); foreach (var concept in line.Substring(at + 2).Split('|')) other[concept.Trim()] = line.Substring(0, at); }
            All[problem] = (main, other); Order.Add(problem); Grades[problem] = grade;
        }

        static Teaches()
        {
            GradeNine(); grade = 12;
            // ---- Algebra
            Add("exam-algebra-garden-path", "algebra-tiles", "share-the-bus: Write a length with x | Reject a root that doesn't fit", "tunnel-inequality: A quadratic inequality in a real place", "roots-and-water-level: Quadratic formula in a problem");
            Add("exam-algebra-two-pumps", "share-the-bus", "roots-and-water-level: The quadratic formula | Prove that roots are always real");
            Add("exam-algebra-safe-depth", "tunnel-inequality", "algebra-tiles: Where the product is zero");
            Add("exam-algebra-hidden-quadratic", "power-blocks", "squaring-trap: A quadratic in the root of x", "roots-and-water-level: The smallest total, with the discriminant");
            Add("exam-algebra-ladder-surd", "squaring-trap");
            Add("exam-algebra-two-paths", "paths-that-meet", "power-blocks: A linear equation that hides in the exponents");
            Add("exam-algebra-surd-tiles", "surd-squares", "power-blocks: Powers that are too large for a calculator");
            Add("exam-algebra-drone-net", "roots-and-water-level");
            Add("exam-algebra-digits-and-powers", "power-blocks", "paths-that-meet: Simultaneous equations with 1/x and 1/y | Which solution fits the picture | Two numbers from two sentences");
            // ---- Patterns
            Add("exam-patterns-stadium-block", "stadium-rows");
            Add("exam-patterns-tile-border", "tile-pattern", "stadium-rows: The sum of the first differences");
            Add("exam-patterns-diver-depth", "tile-pattern");
            Add("exam-patterns-sigma-shelves", "sigma-conveyor", "stadium-rows: The difference between two terms");
            Add("exam-patterns-two-facts", "stadium-rows", "geometric-strips: Proof of the sum of a geometric series", "sigma-conveyor: A term from the sum", "bouncing-ball-series: Constant ratio from two sums | First term under a value");
            Add("exam-patterns-savings-chain", "bouncing-ball-series", "geometric-strips: How many more terms give a sum | A new term and the sum before it", "sigma-conveyor: An unknown lower value");
            Add("exam-patterns-converge-x", "bouncing-ball-series");
            Add("exam-patterns-bounce-forever", "bouncing-ball-series");
            Add("exam-patterns-two-in-one", "bouncing-ball-series", "stadium-rows: The next two terms of a mixed pattern | A term with a large position | An unknown from the sum of a mixed pattern");
            // ---- Functions
            Add("exam-functions-line-parabola", "water-jet-parabola", "compare-graphs: f(x) − g(x) > 0 from the graphs | The longest vertical distance | A line that is moved until it is a tangent | Roots when both graphs are shifted");
            Add("exam-functions-hyperbola", "hyperbola-share", "graph-shifter: Asymptotes after a translation | Which reflection keeps the asymptotes");
            Add("exam-functions-draw-graphs", "hyperbola-share", "compare-graphs: An inequality read from a hyperbola", "exponential-pond: Draw an exponential graph", "graph-shifter: The range of a·f(x) | A stretched graph that misses a line");
            Add("exam-functions-exponential-parabola", "exponential-pond", "water-jet-parabola: Turning point of the arch | Where the arch increases", "compare-graphs: f(x) = k with two positive roots | f(x) − k is always negative", "function-scanner: Why the arch is a function", "average-gradient-road: The point on a parabola with a given gradient");
            Add("exam-functions-bridge-cable", "water-jet-parabola", "average-gradient-road: Average gradient between two points of the cable | Equation of the tangent at a point", "compare-graphs: f(x) + k with no real roots | Where x times the gradient is negative | The gradients of the two tangents from a point");
            Add("exam-functions-hyperbola-line", "hyperbola-share", "compare-graphs: An inequality read from a hyperbola | A line that misses a hyperbola | f(x) + g(x) ≥ 0 from the graphs");
            Add("exam-functions-parabola-hyperbola", "compare-graphs", "hyperbola-share: Domain of the hyperbola", "water-jet-parabola: Range of the parabola | Equation of a parabola from its turning point | The x-intercept M of the parabola");
            Add("exam-functions-inverse-line", "mirror-inverse");
            Add("exam-functions-log-graph", "log-ladder", "mirror-inverse: The image of a point in y = x | The inverse of a logarithm | The area of a triangle between a graph and its inverse", "compare-graphs: The sign of x·f(x)");
            Add("exam-functions-log-inverse", "mirror-inverse", "exponential-pond: The asymptote of an exponential function | The x-intercept of an exponential function", "log-ladder: The inverse of an exponential function with a shift", "function-scanner: Why the inverse is a function", "graph-shifter: The y-values of the shifted inverse");
            Add("exam-functions-shift-reflect", "graph-shifter", "water-jet-parabola: The highest point of the jump", "compare-graphs: The longest distance to a reflected graph | Shift a parabola until a line is a tangent");
            Add("exam-functions-mirror-parabola", "mirror-inverse", "water-jet-parabola: The number a of the parabola", "compare-graphs: The widest place of the leaf");
            // ---- Finance
            Add("exam-finance-price-rise", "simple-or-compound", "taxi-loses-value: How long until a price doubles");
            Add("exam-finance-tractor", "taxi-loses-value", "house-loan: The interest in the first years of a loan");
            Add("exam-finance-sinking-fund", "savings-jar", "taxi-loses-value: The rate of depreciation", "simple-or-compound: The price of the new taxi", "payment-dates: Deposits that start at once and stop early", "money-timeline: A fund with yearly withdrawals");
            Add("exam-finance-home-loan", "house-loan");
            Add("exam-finance-two-banks", "loan-offers", "simple-or-compound: Simple interest | Finding the rate", "effective-rate: Two investments", "house-loan: The payment of a loan");
            Add("exam-finance-changing-rate", "money-timeline", "effective-rate: The effective rate before the change | The nominal rate from an effective rate", "savings-jar: One amount and monthly deposits | Interest is not her own money | New deposits with the new rate", "taxi-loses-value: How long, from the total interest");
            Add("exam-finance-how-long", "house-loan", "taxi-loses-value: How long an amount needs to grow", "simple-or-compound: The value on that day");
            Add("exam-finance-late-start", "house-loan", "payment-dates: The number of payments | A loan with a late first payment | The balance of a loan that started late");
            // ---- Calculus
            Add("exam-calculus-first-principles", "secant-to-tangent", "headlight-tangent: Where the tangent is parallel to a line");
            Add("exam-calculus-rules", "growing-square", "headlight-tangent: Equation of the tangent to a cubic | A common tangent: find a | A common tangent: find b");
            Add("exam-calculus-tangent-road", "headlight-tangent", "factor-theorem-box: Where the tangent meets the curve again", "cubic-coaster: Lines that cut a cubic three times");
            Add("exam-calculus-cubic-graph", "cubic-coaster", "factor-theorem-box: The x-intercepts of a cubic");
            Add("exam-calculus-shifted-cubic", "cubic-coaster", "growing-square: Derivative of a cubic", "headlight-tangent: The line perpendicular to a tangent | Tangent with a given angle of inclination", "three-graphs: Draw a cubic from facts about f and f′");
            Add("exam-calculus-cubic-concave", "cubic-coaster", "three-graphs: Where a cubic increases or decreases", "headlight-tangent: The tangent at the point of inflection", "fold-a-box: The largest vertical distance between f and its derivative");
            Add("exam-calculus-derivative-graph", "three-graphs");
            Add("exam-calculus-motion", "three-graphs");
            Add("exam-calculus-filling-dam", "filling-cone", "three-graphs: When something is at its lowest | When something falls fastest | When something falls more and more slowly");
            Add("exam-calculus-find-cubic", "cubic-coaster");
            Add("exam-calculus-water-tank", "least-metal-can", "fold-a-box: A volume in terms of one variable | The value of x for the largest volume | The largest volume");
            Add("exam-calculus-truck-and-tube", "least-metal-can", "fold-a-box: A volume in terms of one variable | The value of x for the largest volume | The largest volume", "filling-cone: A radius from a circumference");
            Add("exam-calculus-cone-and-sphere", "least-metal-can", "fold-a-box: The volume of a cone in a sphere | The value of x for the largest volume | The part of a sphere that the largest cone fills", "filling-cone: Choose the formula for a solid");
            Add("exam-calculus-rectangle-under-curve", "fold-a-box");
            // ---- Probability
            Add("exam-probability-venn-sports", "venn-field", "two-way-table: The product of two probabilities | Test for independent events | Use independence to find a number");
            Add("exam-probability-pin-codes", "number-plates");
            Add("exam-probability-table", "two-way-table");
            Add("exam-probability-bag-tree", "tree-roads");
            Add("exam-probability-events", "venn-field");
            Add("exam-probability-only-one", "venn-field", "two-way-table: Independent is not mutually exclusive | P(only A) for independent events");
            Add("exam-probability-rain-traffic", "tree-roads", "many-tries: Expected number from a probability | Pay-out for a planned profit");
            Add("exam-probability-seating", "seats-in-a-row");
            Add("exam-probability-word-letters", "seats-in-a-row", "number-plates: Two colours that don't go together | The same colour twice is not allowed | Space for all of them | Is there enough space? | Not exactly one of a digit", "venn-field: Test for mutually exclusive events", "tree-roads: Taking turns until the first hit");
            // ---- Statistics
            Add("exam-statistics-regression", "regression-line", "predict-or-not: Is the prediction reliable? | Outside the data", "move-the-mean: Every value changes by the same amount");
            Add("exam-statistics-deviation", "move-the-mean");
            Add("exam-statistics-box-plots", "box-and-whisker");
            Add("exam-statistics-ogive", "histogram-to-ogive", "box-and-whisker: Skewness from an ogive");
            Add("exam-statistics-histogram", "histogram-to-ogive", "box-and-whisker: Skewness from a histogram");
            Add("exam-statistics-missing-values", "move-the-mean", "histogram-to-ogive: Two missing frequencies | New values in two classes");
            Add("exam-statistics-outlier-line", "predict-or-not", "regression-line: Draw a scatter plot | Equation of the least squares line | Meaning of the gradient", "move-the-mean: More than one standard deviation from the mean");
            // ---- Analytical geometry
            Add("exam-analytical-triangle-farm", "town-map", "inclination-boom: Inclination of a side | Angle of a triangle", "shape-prover: Ratio of areas");
            Add("exam-analytical-parallelogram-roof", "shape-prover", "town-map: Intercept of a line | Equation of a perpendicular line | Where two lines meet");
            Add("exam-analytical-circle-expanded", "circle-equation", "two-circles: Where a circle cuts the x-axis | Lines that miss a circle", "triangle-lines: Equation of a chord with a known midpoint");
            Add("exam-mast-and-road", "circle-equation", "tangent-course: Radius and tangent | Equation of a tangent | Length of a tangent", "inclination-boom: Inclination of a line", "two-circles: Position of two circles | Lines that cut a circle");
            Add("exam-analytical-circle-triangle", "tangent-course", "town-map: Where a line cuts the x-axis | Length of a side", "shape-prover: Area of a right-angled triangle", "inclination-boom: Angle in a triangle with two radii", "circle-equation: Circle through the corners of a triangle");
            Add("exam-analytical-semicircle", "circle-equation", "inclination-boom: Angle between two chords", "two-circles: Where a line cuts a circle again", "tangent-course: Tangent at the second point | Two tangents that are perpendicular");
            Add("exam-analytical-two-circles", "two-circles", "town-map: The other end from the midpoint", "tangent-course: The centre from a common tangent");
            Add("exam-analytical-moved-circle", "two-circles", "circle-equation: Radius from the centre form | The centre of a reflected circle | The equation of a reflected circle", "shape-prover: Prove that a quadrilateral is a trapezium | Area of a triangle with a reflected point", "inclination-boom: Angle at the centre from an angle at the circle");
            Add("exam-analytical-kite", "shape-prover", "triangle-lines: Perpendicular bisector of a chord", "circle-equation: Centre of a circle from a chord | Inside or outside the larger circle", "town-map: A point on a line at a given distance");
            Add("exam-analytical-tangent-length", "tangent-course", "circle-equation: Centre from the equation | Distance from a circle to an axis", "inclination-boom: Angle between two tangents");
            Add("exam-analytical-inclination", "inclination-boom", "town-map: A midpoint on the x-axis | An unknown gradient from a point | An unknown coordinate from squared lengths", "shape-prover: Ratio of areas with a shared angle");
            // ---- Trigonometry
            Add("exam-trig-terminal-arm", "unit-circle-wheel", "reduction-mirrors: Reduce, and then use the point", "identity-balance: Double angle from a point", "compound-angle-ladder: Compound angle with two arms");
            Add("exam-trig-reduction", "reduction-mirrors", "identity-balance: Double angle in terms of a letter | Half of the angle", "compound-angle-ladder: Compound angle with a special angle");
            Add("exam-trig-exact-values", "identity-balance", "reduction-mirrors: Where tan = sin/cos comes from | Where sin² + cos² = 1 comes from | Co-function in terms of a letter | A long product of tan");
            Add("exam-trig-prove-identity", "identity-balance", "general-solution-coil: Use an identity to solve, and test the values");
            Add("exam-trig-general-solution", "general-solution-coil");
            Add("exam-trig-double-in-terms", "identity-balance", "reduction-mirrors: One ratio from tan, in terms of a letter", "wave-printer: Greatest or smallest value of an expression | Where the greatest or smallest value is");
            Add("exam-trig-compound", "compound-angle-ladder", "general-solution-coil: Equation from a sum of two ratios", "identity-balance: An unknown number in an identity");
            Add("exam-trig-graph-shift", "wave-printer");
            Add("exam-trig-graphs-cross", "wave-printer", "general-solution-coil: Where two trigonometric graphs meet");
            Add("exam-trig-rule-proof", "triangle-rules");
            Add("exam-trig-two-dimensions", "triangle-rules");
            Add("exam-trig-tower-letters", "tower-two-observers");
            Add("exam-trig-net-stage", "tower-two-observers", "triangle-rules: Proof of the cosine rule | A quadratic equation from the cosine rule");
            Add("exam-trig-conditions", "general-solution-coil", "wave-printer: Range of a trigonometric function | Period | Vertical distance between two graphs | Where the distance between two trigonometric graphs is greatest");
            // ---- Euclidean geometry
            Add("exam-euclid-chord-lengths", "chord-and-centre", "angle-at-centre: Angle in a semicircle");
            Add("exam-euclid-circle-angles", "angle-at-centre", "cyclic-quad-hinges: Opposite angles of a cyclic quadrilateral | Exterior angle of a cyclic quadrilateral");
            Add("exam-euclid-centre-proof", "angle-at-centre", "cyclic-quad-hinges: Opposite angles in terms of y", "kite-sticks: A rhombus with a corner at the centre");
            Add("exam-euclid-cyclic-proof", "cyclic-quad-hinges", "angle-at-centre: Angle at the centre in terms of x");
            Add("exam-euclid-tangent-chord", "tangent-chord-swing");
            Add("exam-euclid-prove-cyclic", "cyclic-quad-hinges", "angle-at-centre: Angles in the same segment | The centre of the circle through four points");
            Add("exam-euclid-proportion-proof", "parallel-line-ratio", "similar-shadows: Similar triangles from parallel lines");
            Add("exam-euclid-proportion", "parallel-line-ratio");
            Add("exam-euclid-similar-proof", "similar-shadows");
            Add("exam-euclid-similar-circle", "similar-shadows");
            Add("exam-euclid-equal-sides", "chord-and-centre", "cyclic-quad-hinges: Proof: two sides are equal | The third angle of an isosceles triangle in terms of x | An angle between parallel lines in terms of x", "tangent-chord-swing: Proof: a diameter, a tangent and a midpoint", "similar-shadows: A length from all the proofs");
            Add("exam-euclid-prove-tangent", "similar-shadows", "tangent-chord-swing: Angle in a triangle with a parallel tangent | Proof: a tangent to another circle");
            Add("exam-euclid-last-rider", "similar-shadows", "angle-at-centre: Three other angles equal to x", "tangent-chord-swing: A tangent parallel to a side");
        }

        /// <summary>The same for Grade 9, from docs/atp-coverage-maths-grade-9.md.</summary>
        static void GradeNine()
        {
            grade = 9;
            Add("exam-money-sewing", "money-grows", "share-and-rate: Simplify a ratio | Share in a ratio | Exchange rate | Work with a rate");
            Add("exam-integers-mine", "integer-steps");
            Add("exam-exponents-paper", "exponent-stacks");
            Add("exam-patterns-tables", "pattern-builder", "line-graphs: A pattern as a graph");
            Add("exam-functions-trip", "pattern-builder", "equation-balance: Where two rules give the same value", "line-graphs: From a rule to its graph");
            Add("exam-algebra-kraal", "garden-beds", "cut-the-square: Factorise to find a side | Factorise, and then divide");
            Add("exam-equations-hall", "equation-balance", "algebra-tiles: An area that leads to a quadratic equation");
            Add("exam-graphs-two-tanks", "line-graphs", "equation-balance: Where two graphs meet");
            Add("exam-angles-footbridge", "angle-detective", "triangle-corners: Names of triangles | Angles of an isosceles triangle between parallel lines | Make a triangle equilateral");
            Add("exam-triangles-river", "twin-triangles", "triangle-corners: An angle in a right-angled triangle", "scaled-triangles: Prove that triangles are similar | Calculate a side with a ratio", "measure-shapes: Pythagoras in a story");
            Add("exam-measurement-playground", "measure-shapes", "circle-slices: Area of a half circle | Perimeter of a composite shape", "nets-and-solids: Volume from an area");
            Add("exam-objects-tank", "nets-and-solids");
            Add("exam-transformations-wall", "move-the-shape", "measure-shapes: Area on a grid");
            Add("exam-data-mealies", "data-story");
            Add("exam-chance-two-boxes", "many-tries");
        }

        // ---- the Mathematics items of the catalogue, made once
        class Item { public string Title, Topic; public bool Exam; }
        static Dictionary<string, Item> items; static List<string> ids;
        static Dictionary<string, Item> Items
        {
            get
            {
                if (items != null) return items;
                var all = new Dictionary<string, Item>(); ids = new List<string>();
                foreach (var make in Catalogue.All) { var e = make(); if (e.Subject != "Mathematics" || e.SchoolGrade != 12 && e.SchoolGrade != 9) continue; all[e.Id] = new Item { Title = e.Title, Topic = e.Topic, Exam = e.Kind == Kind.Exam }; ids.Add(e.Id); }
                return items = all;
            }
        }
        /// <summary>Whether the lab has this Mathematics item now.</summary>
        public static bool Has(string id) => Items.ContainsKey(id ?? "") || Grade9Section.Is(id);
        public static string Title(string id) => Items.TryGetValue(id ?? "", out var x) ? x.Title : Grade9Section.Is(id) ? Grade9Section.TitleOf(id) + " in a mock paper" : "";
        public static bool IsProblem(string id) => Items.TryGetValue(id ?? "", out var x) && x.Exam;

        /// <summary>Whether the table has a line for this exam problem.</summary>
        public static bool Lists(string problem) => All.ContainsKey(problem);
        /// <summary>The Concepts that the line of a problem names, for the test.</summary>
        public static IEnumerable<string> Named(string problem) => All[problem].other.Keys;
        public static IEnumerable<string> Listed => ListedFor(12);
        public static IEnumerable<string> ListedFor(int grade) => Order.Where(p => Grades[p] == grade);

        /// <summary>The activity that teaches a question. An activity teaches its own questions. "" if the lab doesn't have the item.</summary>
        public static string Activity(string id, string concept)
        {
            if (!Has(id)) return ""; if (Grade9Section.Is(id)) return Grade9Bank.Find(concept)?.Activity ?? "";
            if (!IsProblem(id)) return id;
            if (All.TryGetValue(id, out var line)) return line.other.TryGetValue(concept ?? "", out var other) ? other : line.main;
            string topic = Items[id].Topic; return ids.FirstOrDefault(x => !Items[x].Exam && Items[x].Topic == topic) ?? "";
        }

        /// <summary>The topic of a question of a section that asks all topics. Null for every other item: then it is the topic of the item.</summary>
        public static string Topic(string id, string concept) => Grade9Section.Is(id) ? Grade9Bank.Find(concept)?.Topic : null;

        /// <summary>The exam problems that ask what an activity teaches, with those that ask most of it first. Some activities have none, such as pyramid schemes.</summary>
        public static string[] Problems(string activity, int grade = 12) =>
            ListedFor(grade).Where(p => Has(p) && (All[p].main == activity || All[p].other.ContainsValue(activity))).OrderBy(p => All[p].main == activity ? 0 : 1).ToArray();
    }
}
