// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsAlgebra
    {
        public static readonly Model[] All =
        {
            new Model("AlgebraStoep", new[] { "Floor", "House", "Openings", "Pots" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraTileLarge", new[] { "Tile" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraTileStrip", new[] { "Tile" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraTileSmall", new[] { "Tile" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraKloof", new[] { "Koppies", "Plants", "Sky", "Veld" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraReeds", new[] { "Reeds" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AlgebraHippo", new[] { "Body" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
