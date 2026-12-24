// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamRatesEquilibrium
    {
        public static readonly Model[] All =
        {
            new Model("RatesChips", new[] { "Chip1", "Chip2", "Chip3", "Chip4", "Chip5", "Chip6", "Chip7" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RatesCotton", new[] { "Plug" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RatesLens", new[] { "Back", "Marble", "Rim" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RatesRibbon", new[] { "Metal" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EquilibriumFurnace", new[] { "Body", "Coils", "Piston", "Window" }, new Dictionary<string, V3> { ["Low"] = new V3(-1.95, 0.45, -0.65), ["High"] = new V3(1.95, 2.15, 0.65), ["Display"] = new V3(-1.2, 0.18, -0.925) }, new double[] {  }),
            new Model("EquilibriumCoal", new[] { "Lump1", "Lump2", "Lump3", "Lump4", "Lump5", "Lump6" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EquilibriumGlobe", new[] { "Glass", "Heater", "Tap" }, new Dictionary<string, V3> { ["Middle"] = new V3(0, 1.75, 0), ["Inlet"] = new V3(0, 2.9, 0), ["Display"] = new V3(-0.5, 0.22, -1.075) }, new double[] {  }),
        };
    }
}
