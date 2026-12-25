// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsFunctions
    {
        public static readonly Model[] All =
        {
            new Model("FunctionsPark", new[] { "Benches", "Flowers", "Ground", "Sky", "Town", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsFountain", new[] { "Basin", "Nozzle" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsHoop", new[] { "Foot", "Pole", "Ring" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsScanHall", new[] { "Floor", "Lamps", "Stripes", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsScanFrame", new[] { "Frame" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsScanHead", new[] { "Head" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsBin", new[] { "Bin", "Card1", "Card2", "Card3", "Card4", "Card5", "Card6" }, new Dictionary<string, V3> { ["Label"] = new V3(0, 0.55, -0.78) }, new double[] {  }),
            new Model("FunctionsBeach", new[] { "Hills", "Sand", "Sea", "Sky", "Umbrellas" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsPerson", new[] { "Body", "Shirt" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsDam", new[] { "Hills", "Sky", "Trees", "Veld", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FunctionsPond", new[] { "Bank", "Pad1", "Pad10", "Pad11", "Pad12", "Pad13", "Pad14", "Pad15", "Pad16", "Pad17", "Pad18", "Pad19", "Pad2", "Pad20", "Pad21", "Pad22", "Pad23", "Pad24", "Pad25", "Pad26", "Pad27", "Pad28", "Pad29", "Pad3", "Pad30", "Pad31", "Pad32", "Pad4", "Pad5", "Pad6", "Pad7", "Pad8", "Pad9", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
