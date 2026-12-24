// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamElectrostatics
    {
        public static readonly Model[] All =
        {
            new Model("ElectrostaticsSphere", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsFoam", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsStand", new[] { "Base", "Rod" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsFrame", new[] { "Frame" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsHook", new[] { "Hook" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsProbe", new[] { "Ball", "Handle" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsMat", new[] { "Mat" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsBoard", new[] { "Board" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ElectrostaticsMeter", new[] { "Body", "Sensor" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.66, -0.96), ["Tip"] = new V3(0, 2.2, 0) }, new double[] {  }),
            new Model("ElectrostaticsTrack", new[] { "Track" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
