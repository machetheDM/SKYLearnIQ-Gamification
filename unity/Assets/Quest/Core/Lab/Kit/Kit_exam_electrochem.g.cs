// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamElectrochem
    {
        public static readonly Model[] All =
        {
            new Model("ElectrochemLens", new[] { "Back", "Rim" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrochemGasElectrode", new[] { "Arm", "Cork", "Glass", "Hose", "Metal" }, new Dictionary<string, V3> { ["Clip"] = new V3(0, 1.7, 0), ["Plate"] = new V3(0, 0.27, 0), ["Gas"] = new V3(0, 1.1, 0) }, new double[] {  }),
            new Model("ElectrochemCup", new[] { "Hook", "Metal" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrochemTubes", new[] { "Clamp", "Foot", "Marks", "PostLeft", "PostRight", "Rods", "Trough", "Tubes" }, new Dictionary<string, V3> { ["Left"] = new V3(-0.55, 0.24, -0.5), ["Right"] = new V3(0.55, 0.24, -0.5) }, new double[] {  }),
            new Model("ElectrochemCan", new[] { "Can", "Coat", "Cover", "Lid", "Pits" }, new Dictionary<string, V3> {  }, new double[] { 0.44, 0.036, 0.44, 0.9 }),
        };
    }
}
