// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsFunctions
    {
        public static readonly Model[] All =
        {
            new Model("FunctionsPark", new[] { "Benches", "Flowers", "Ground", "Sky", "Town", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsFountain", new[] { "Basin", "Nozzle" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsHoop", new[] { "Foot", "Pole", "Ring" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
