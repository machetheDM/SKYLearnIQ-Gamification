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
        };
    }
}
