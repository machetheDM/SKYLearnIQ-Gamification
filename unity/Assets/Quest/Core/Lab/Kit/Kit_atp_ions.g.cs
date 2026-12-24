// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpIons
    {
        public static readonly Model[] All =
        {
            new Model("AtpIonsScale", new[] { "Board", "Line", "Pointer", "Posts", "Strips" }, new Dictionary<string, V3> { ["Zero"] = new V3(-2.05, 4.82, -0.07), ["Face"] = new V3(0, 4.2, -0.04) }, new double[] {  }),
            new Model("AtpIonsLadder", new[] { "Numbers", "Post", "Rungs" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 1.65, -0.05) }, new double[] {  }),
            new Model("AtpIonsLemons", new[] { "Half", "Lemon" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpIonsRainGauge", new[] { "Glass", "Marks", "Pot", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpIonsBucket", new[] { "Bucket", "Handle", "Shell", "Spade", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
