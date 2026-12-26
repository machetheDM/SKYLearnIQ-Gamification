// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsPatterns
    {
        public static readonly Model[] All =
        {
            new Model("PatternsStadium", new[] { "Aisle", "Back", "Field", "OtherBlock", "Sky", "Stand", "UpperTier" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsFlag", new[] { "Cloth", "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsCourtyard", new[] { "Ground", "Pile", "Plants", "Rake", "Roof", "School", "Tools" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsPallet", new[] { "Pallet" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsCourt", new[] { "Court", "Sky", "Town", "Trees", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsBall", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
