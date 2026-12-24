// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamAcids
    {
        public static readonly Model[] All =
        {
            new Model("AcidsBoard", new[] { "Board", "Frame" }, new Dictionary<string, V3> { ["Face"] = new V3(0, 4.05, -0.04) }, new double[] {  }),
            new Model("AcidsTablet", new[] { "Line", "Tablet" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AcidsTabletBox", new[] { "Box" }, new Dictionary<string, V3> { ["Label"] = new V3(0, 0.34, -0.19) }, new double[] {  }),
            new Model("AcidsLimestone", new[] { "Rock", "Sand" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AcidsCleanerBottle", new[] { "Band", "Body", "Cap", "Handle", "Paper" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.5, 0), ["Name"] = new V3(0, 0.82, -0.425), ["Label"] = new V3(0, 0.42, -0.425) }, new double[] {  }),
            new Model("AcidsHotplate", new[] { "Body", "Knob", "Ring" }, new Dictionary<string, V3> { ["Plate"] = new V3(0, 0.4, 0) }, new double[] {  }),
        };
    }
}
