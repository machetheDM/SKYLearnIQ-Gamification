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
            new Model("ProbabilityStore", new[] { "Door", "Floor", "Shelves", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityPlate", new[] { "Plate", "Stand" }, new Dictionary<string, V3> { ["Slot1"] = new V3(-0.95, 0.9424, -0.08251), ["Slot2"] = new V3(0.33, 0.9424, -0.08251), ["Slot3"] = new V3(1.61, 0.9424, -0.08251) }, new double[] {  }),
            new Model("ProbabilityTile", new[] { "Tile" }, new Dictionary<string, V3> { ["Face"] = new V3(0, 0.5, -0.19) }, new double[] {  }),
            new Model("ProbabilityHall", new[] { "Board", "Curtains", "Floor", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityChair", new[] { "Frame", "Seat" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProbabilityShirt", new[] { "Pegs", "Shirt" }, new Dictionary<string, V3> { ["Letter"] = new V3(0, -0.8, -0.09) }, new double[] {  }),
        };
    }
}
