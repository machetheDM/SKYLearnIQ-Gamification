// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpMotion
    {
        public static readonly Model[] All =
        {
            new Model("AtpMotionTower", new[] { "Arm", "Carriage", "Mast" }, new Dictionary<string, V3> { ["Ball"] = new V3(2.6, 0, 0) }, new double[] {  }),
            new Model("AtpMotionPad", new[] { "Pad" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
