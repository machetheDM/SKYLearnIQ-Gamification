// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsExamAnalytical
    {
        public static readonly Model[] All =
        {
            new Model("AnalyticalLand", new[] { "Ground", "Hills", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AnalyticalMast", new[] { "Mast" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 3.04, 0) }, new double[] {  }),
            new Model("AnalyticalFarm", new[] { "House" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AnalyticalGate", new[] { "Gate" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AnalyticalRankYard", new[] { "Ground", "Shops", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AnalyticalPole", new[] { "Foot", "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AnalyticalTaxi", new[] { "Taxi" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
