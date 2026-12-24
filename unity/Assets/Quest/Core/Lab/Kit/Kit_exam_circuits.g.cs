// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamCircuits
    {
        public static readonly Model[] All =
        {
            new Model("CircuitsMeter", new[] { "Case", "PostsX", "PostsZ", "Screen" }, new Dictionary<string, V3> { ["A"] = new V3(-0.42, 0.64, 0.2), ["B"] = new V3(0.42, 0.64, 0.2), ["Back"] = new V3(0, 0.22, 0.36), ["Front"] = new V3(0, 0.22, -0.36), ["Display"] = new V3(0, 0.39, -0.11) }, new double[] {  }),
            new Model("CircuitsBattery", new[] { "Cells", "Tray" }, new Dictionary<string, V3> { ["A"] = new V3(-0.47, 0.27, 0), ["B"] = new V3(0.5, 0.27, 0) }, new double[] {  }),
            new Model("CircuitsInner", new[] { "Coil", "Core" }, new Dictionary<string, V3> { ["A"] = new V3(-0.27, 0.27, 0), ["B"] = new V3(0.27, 0.27, 0) }, new double[] {  }),
            new Model("CircuitsHeadlight", new[] { "Holder", "Lens", "Shell" }, new Dictionary<string, V3> { ["A"] = new V3(-0.42, 0.22, 0), ["B"] = new V3(0.42, 0.22, 0), ["Light"] = new V3(0, 0.46, -0.2) }, new double[] {  }),
            new Model("CircuitsStarter", new[] { "Body", "Gear" }, new Dictionary<string, V3> { ["A"] = new V3(-0.45, 0.22, -0.16), ["B"] = new V3(0.45, 0.22, -0.16) }, new double[] {  }),
            new Model("CircuitsWhiteboard", new[] { "Face", "Frame" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
