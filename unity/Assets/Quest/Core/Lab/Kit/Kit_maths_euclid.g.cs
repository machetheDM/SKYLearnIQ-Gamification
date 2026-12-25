// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsEuclid
    {
        public static readonly Model[] All =
        {
            new Model("EuclidPlate", new[] { "Plate" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EuclidShard", new[] { "Shard" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EuclidMuseum", new[] { "Panel", "Pots", "Shelf", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EuclidHarbour", new[] { "Boats", "Mountain", "Quay", "Sea", "Sky", "Town" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EuclidWheel", new[] { "CabinsA", "CabinsB", "CabinsC", "Legs", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
