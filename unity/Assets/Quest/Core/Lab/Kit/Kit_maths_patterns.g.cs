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
            new Model("PatternsPackhouse", new[] { "Belt", "Floor", "Racks", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsCrate", new[] { "Crate" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsMachine", new[] { "Hopper", "Screen", "Shell" }, new Dictionary<string, V3> { ["Screen"] = new V3(0, 3.05, -1.45) }, new double[] {  }),
            new Model("PatternsMarket", new[] { "Flags", "Floor", "Posts", "Shelves", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PatternsRail", new[] { "Rail" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
