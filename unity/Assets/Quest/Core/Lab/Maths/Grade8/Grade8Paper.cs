using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The two mock papers of Grade 8. The marks of the parts come from CAPS and from 20 past papers: see docs/mathematics-grade-8-plan.md. Paper 1 has the work of
    /// Terms 1 and 2, and Paper 2 that of Terms 3 and 4.
    /// </summary>
    static class Grade8Paper
    {
        public const string Numbers = "Numbers", Algebra = "Patterns and algebra", Data = "Data and probability", Geometry = "Geometry", Measurement = "Measurement";
        static readonly (string part, string[] topics)[] parts =
        {
            (Numbers, new[] { Grade8Topic.Money, Grade8Topic.Whole, Grade8Topic.Integers, Grade8Topic.Fractions, Grade8Topic.Exponents }),
            (Algebra, new[] { Grade8Topic.Patterns, Grade8Topic.Expressions, Grade8Topic.Equations, Grade8Topic.Graphs }),
            (Data, new[] { Grade8Topic.Data }),
            (Geometry, new[] { Grade8Topic.Lines, Grade8Topic.Shapes, Grade8Topic.Moves }),
            (Measurement, new[] { Grade8Topic.Pythagoras, Grade8Topic.Area, Grade8Topic.Solids })
        };
        /// <summary>The topics in the order in which a paper asks them.</summary>
        public static readonly string[] Topics = parts.SelectMany(p => p.topics).ToArray();
        public static string Part(string topic) => parts.First(p => p.topics.Contains(topic)).part;

        /// <summary>The marks of each part, and the kinds of problem that share them. "" takes every problem of the part that no other kind names.</summary>
        public static readonly (string topic, int marks, string[] kinds)[][] Parts =
        {
            new[] { (Numbers, 27, new[] { "tuck-shop school-trip", "", "" }), (Algebra, 33, new[] { "garden-paving", "field-expression term-towers", "fence-equation", "bakkie-journey plot-rule" }) },
            new[] { (Data, 13, new[] { "" }), (Geometry, 27, new[] { "bridge-angles park-paths", "kite-frame loading-ramps", "flag-moves" }), (Measurement, 20, new[] { "mast-cables school-tent", "" }) }
        };

        /// <summary>What a paper may do with each problem. See Plan for the signs: "3:2:2&lt;2" is question 1.3, with 2 marks at level 2, and only together with 1.2.</summary>
        public static readonly Dictionary<string, string> Questions = new Dictionary<string, string>
        {
            ["exam-g8-tuck-shop"] = "1:1:1 2:3:2 3:2:2 4:3:2 5:3:3<4 6:3:4",
            ["exam-g8-school-trip"] = "1:2:2 2:3:2 3:1:1 4:3:2 5:2:2",
            ["exam-g8-food-parcels"] = "1:3:3 2:1:1<1 3:3:3 4:1:1 5:2:2 6:3:4",
            ["exam-g8-mine-lift"] = "1:1:1 2:2:2 3:3:2 4:3:2 5:3:2 6:3:4",
            ["exam-g8-water-tank"] = "1:2:1 2:3:2 3:2:2<2 4:3:2<3 5:2:2",
            ["exam-g8-space-numbers"] = "1:2:1 2:2:2 3:3:2 4:3:2 5:2:2 6:3:4",
            ["exam-g8-garden-paving"] = "1:2:1 2:1:1 3:3:2 4:1:2<3 5:3:3 6:1:2<5 7:3:4",
            ["exam-g8-field-expression"] = "1:3:2 2:2:2 3:3:3<2 4:2:2 5:2:2<3 6:4:4",
            ["exam-g8-term-towers"] = "1:3:1 2:3:2 3:2:2 4:3:3 5:1:2",
            ["exam-g8-fence-equation"] = "1:2:2 2:3:3 3:3:2 4:3:2 5:1:2 6:4:4",
            ["exam-g8-bakkie-journey"] = "1:1:1 2:1:1 3:3:2 4:3:1 5:2:3",
            ["exam-g8-plot-rule"] = "1:3:1 2:3:2<1 3:1:1<2 4:2:2 5:2:2 6:3:4",
            ["exam-g8-goal-scores"] = "1:3:2 2:1:1 3:1:1 4:2:2 5:3:2 6:3:3",
            ["exam-g8-travel-survey"] = "1:1:1 2:2:2 3:2:2 4:2:3 5:4:2 6:1:2<5",
            ["exam-g8-bridge-angles"] = "1:1:1 2:2:1 3:3:3 4:3:2<3 5:4:4",
            ["exam-g8-park-paths"] = "1:3:2 2:1:1<1 3:2:1 4:3:3 5:2:2<4",
            ["exam-g8-kite-frame"] = "1:1:1 2:1:1 3:3:2 4:3:3 5:3:3 6:4:4",
            ["exam-g8-loading-ramps"] = "1:1:1 2:2:1 3:3:2<2 4:3:2 5:2:3 6:2:2<2",
            ["exam-g8-flag-moves"] = "1:1:1 2:3:2 3:2:2 4:2:2 5:2:2 6:2:3<5",
            ["exam-g8-mast-cables"] = "1:1:1 2:3:2 3:3:3<2 4:4:4<3 5:2:3<2",
            ["exam-g8-round-pond"] = "1:1:1 2:2:2<1 3:3:2<2 4:3:3<1 5:4:4",
            ["exam-g8-wall-to-paint"] = "1:1:1 2:3:2 3:4:3<2 4:2:2<3 5:3:2 6:2:2",
            ["exam-g8-school-tent"] = "1:3:1 2:2:2 3:3:2 4:4:3<2 5:3:2"
        };
    }
}
