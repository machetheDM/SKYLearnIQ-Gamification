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
            new Model("ProbabilityVeld", new[] { "Ground", "Hills", "Sky", "Trees", "Tufts" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityBasket", new[] { "Bowl", "Stump" }, new Dictionary<string, V3> { ["Balls"] = new V3(0, 0.8, 0) }, new double[] {  }),
            new Model("ProbabilityFlag", new[] { "Cloth", "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityGate", new[] { "Boom", "Posts" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityYard", new[] { "Ground", "Sky", "Trees", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityPost", new[] { "Post" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityGames", new[] { "Table", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityDie", new[] { "Cube", "Pips" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
