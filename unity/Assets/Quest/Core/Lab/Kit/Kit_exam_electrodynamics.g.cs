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
            new Model("ElectrodynamicsKitchen", new[] { "Room" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrodynamicsKettle", new[] { "Base", "Body", "Light" }, new Dictionary<string, V3> { ["Spout"] = new V3(-1.24, 1.92, 0), ["Cable"] = new V3(0.7, 0.08, 0.7) }, new double[] {  }),
            new Model("ElectrodynamicsHeater", new[] { "Bar1", "Bar2", "Case" }, new Dictionary<string, V3> { ["Cable"] = new V3(-1.2, 0.3, 0.5) }, new double[] {  }),
            new Model("ElectrodynamicsSocket", new[] { "Plate", "Plug", "Rocker" }, new Dictionary<string, V3> { ["Cable"] = new V3(0, -0.66, -0.3), ["Feed"] = new V3(0, 0.65, -0.04) }, new double[] {  }),
            new Model("ElectrodynamicsAmmeter", new[] { "Case" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.1, -0.33), ["In"] = new V3(-1.05, 0, -0.12), ["Out"] = new V3(1.05, 0, -0.12) }, new double[] {  }),
            new Model("ElectrodynamicsBattery", new[] { "Case", "Terminals" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.48, 1.2, 0), ["Minus"] = new V3(0.48, 1.2, 0) }, new double[] {  }),
        };
    }
}
