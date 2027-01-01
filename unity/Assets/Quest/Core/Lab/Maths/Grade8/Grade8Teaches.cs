using System;

namespace Quest.Lab
{
    /// <summary>Which Grade 8 activity teaches each question of the exam problems, as in Teaches. Here an activity may be from another topic that the class did before, such as Pythagoras in a tent.</summary>
    static class Grade8Teaches
    {
        public delegate void Line(string problem, string main, params string[] others);
        public static void All(Line add)
        {
            // Term 1
            add("exam-g8-tuck-shop", "g8-hire-purchase", "g8-juice-ratio: Simplify a ratio | Share in a ratio", "g8-price-tag: Price after a discount | Percentage increase | Price before the discount");
            add("exam-g8-school-trip", "g8-taxi-trip", "g8-juice-ratio: Share in a ratio", "g8-price-tag: Percentage increase");
            add("exam-g8-food-parcels", "g8-equal-pieces");
            add("exam-g8-mine-lift", "g8-zero-pairs", "g8-root-tiles: Roots and powers together");
            add("exam-g8-water-tank", "g8-slab-of-slab", "g8-decimal-zoom: Divide by a decimal");
            add("exam-g8-garden-paving", "g8-match-pattern");
            // Term 2
            add("exam-g8-space-numbers", "g8-power-chain", "g8-big-numbers: Write in scientific notation | Scientific notation in a story");
            add("exam-g8-field-expression", "g8-expression-tiles");
            add("exam-g8-term-towers", "g8-expression-tiles");
            add("exam-g8-fence-equation", "g8-balance-steps", "g8-story-bars: Words to an equation | Solve the equation of a story | An equation from ages");
            add("exam-g8-bakkie-journey", "g8-journey-graph");
            add("exam-g8-plot-rule", "g8-number-machine");
            // Term 3
            add("exam-g8-goal-scores", "g8-fair-share");
            add("exam-g8-travel-survey", "g8-marble-bag", "g8-fair-share: Draw a histogram | Histogram or bar graph", "g8-price-tag: Percentage of a survey");
            add("exam-g8-bridge-angles", "g8-parallel-streets", "g8-crossing-lines: Angle on a straight line", "g8-angle-hunt: Why a triangle has 180°");
            add("exam-g8-park-paths", "g8-crossing-lines", "g8-parallel-streets: Prove that lines are parallel | Angle on parallel lines");
            add("exam-g8-kite-frame", "g8-two-sticks", "g8-torn-corners: Name the triangle | Isosceles triangle", "g8-size-copies: Prove that two angles are equal");
            add("exam-g8-loading-ramps", "g8-size-copies");
            // Term 4
            add("exam-g8-mast-cables", "g8-squares-on-sides");
            add("exam-g8-round-pond", "g8-circle-slices");
            add("exam-g8-wall-to-paint", "g8-cut-and-slide", "g8-squares-on-sides: Height with Pythagoras");
            add("exam-g8-school-tent", "g8-fill-the-box", "g8-unfold-box: Faces, edges and vertices | Cloth for a tent", "g8-squares-on-sides: Sloping side with Pythagoras");
            add("exam-g8-flag-moves", "g8-move-the-shape", "g8-cut-and-slide: Area of a triangle on squared paper");
        }
    }
}
