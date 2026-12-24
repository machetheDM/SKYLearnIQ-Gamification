// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamElectrodynamics
    {
        public static readonly Model[] All =
        {
            new Model("ElectrodynamicsFrame", new[] { "Base", "Bearing", "LeftN", "LeftS", "PoleL", "PoleR", "RightN", "RightS" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrodynamicsCoil", new[] { "Axle", "SideA", "SideB" }, new Dictionary<string, V3> { ["A"] = new V3(-1.22, 0, 0), ["B"] = new V3(1.22, 0, 0) }, new double[] {  }),
            new Model("ElectrodynamicsRightHand", new[] { "Cuff", "Hand", "Nails" }, new Dictionary<string, V3> { ["Thumb"] = new V3(-0.03, 0.88, -0.3), ["First"] = new V3(0, 0.13, 0.86), ["Second"] = new V3(-0.92, -0.03, 0.12) }, new double[] {  }),
            new Model("ElectrodynamicsLeftHand", new[] { "Cuff", "Hand", "Nails" }, new Dictionary<string, V3> { ["Thumb"] = new V3(0.03, 0.88, -0.3), ["First"] = new V3(0, 0.13, 0.86), ["Second"] = new V3(0.92, -0.03, 0.12) }, new double[] {  }),
            new Model("ElectrodynamicsBoard", new[] { "Legs", "Screen" }, new Dictionary<string, V3> { ["Screen"] = new V3(0, 0, 0) }, new double[] {  }),
        };
    }
}
