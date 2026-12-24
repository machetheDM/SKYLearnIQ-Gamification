// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamProjectile
    {
        public static readonly Model[] All =
        {
            new Model("ProjectileVeld", new[] { "Clouds", "Ground", "Koppies", "Rocks", "Sky", "Tufts" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileField", new[] { "Clouds", "Ground", "Hills", "Sky", "Stand", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileTown", new[] { "Clouds", "Ground", "Sky", "Skyline", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileTower", new[] { "Roof", "Trim", "Walls", "Windows" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileDoor", new[] { "Frame", "Leaf" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileBalloon", new[] { "Basket", "Envelope", "Flame", "People", "Ropes" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileWindpump", new[] { "Dam", "Tower", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileThorn", new[] { "Tree" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileLauncher", new[] { "Base" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ProjectileMast", new[] { "Lamps", "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
