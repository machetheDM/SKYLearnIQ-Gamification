// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamWaves
    {
        public static readonly Model[] All =
        {
            new Model("WavesSirenPole", new[] { "Body", "Light" }, new Dictionary<string, V3> { ["Horn"] = new V3(0, 2.05, 0) }, new double[] {  }),
            new Model("WavesTrain", new[] { "Body" }, new Dictionary<string, V3> { ["Hooter"] = new V3(-1, 3.98, 0), ["Ear"] = new V3(-1.95, 2.75, 0) }, new double[] {  }),
            new Model("WavesWagon", new[] { "Body" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("WavesValley", new[] { "Cliff", "Far", "Ground", "Tunnel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("WavesElectroscope", new[] { "Case", "Disc", "Foil", "Glass", "Plug", "Stem" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 3.6, 0), ["Hinge"] = new V3(0.035, 2.28, 0) }, new double[] {  }),
        };
    }
}
