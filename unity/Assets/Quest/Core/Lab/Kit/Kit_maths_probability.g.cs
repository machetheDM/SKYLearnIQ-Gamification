// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsProbability
    {
        public static readonly Model[] All =
        {
            new Model("ProbabilityLearner", new[] { "Dark", "Shirt", "Skin" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityBalloon", new[] { "Balloon", "String" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityField", new[] { "Goals", "Ground", "School", "Sky", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
