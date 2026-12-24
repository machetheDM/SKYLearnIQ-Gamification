// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamNewton
    {
        public static readonly Model[] All =
        {
            new Model("NewtonCrate", new[] { "Box", "Left", "Right" }, new Dictionary<string, V3> { ["Left"] = new V3(-0.97, 0.6, 0), ["Right"] = new V3(0.97, 0.6, 0), ["Face"] = new V3(0, 0.6, -0.67) }, new double[] {  }),
            new Model("NewtonCrateBig", new[] { "Box", "Left", "Right" }, new Dictionary<string, V3> { ["Left"] = new V3(-1.12, 0.6, 0), ["Right"] = new V3(1.12, 0.6, 0), ["Face"] = new V3(0, 0.8, -0.72) }, new double[] {  }),
            new Model("NewtonCrateTall", new[] { "Box", "Left", "Right" }, new Dictionary<string, V3> { ["Right"] = new V3(1.02, 1.2, 0), ["Left"] = new V3(-1.02, 1.2, 0), ["Face"] = new V3(0, 1.3, -0.72) }, new double[] {  }),
            new Model("NewtonBlock", new[] { "Box", "Ring" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 1.29, 0), ["Face"] = new V3(0, 0.55, -0.48) }, new double[] {  }),
            new Model("NewtonHanger", new[] { "Plate", "Rod" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonTable", new[] { "Rough", "Table" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonPulley", new[] { "Frame", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonHoist", new[] { "Beam", "Frame", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonRamp", new[] { "Board", "Hinge", "Rough" }, new Dictionary<string, V3> { ["Prop"] = new V3(12.6, -0.57, 0) }, new double[] {  }),
            new Model("NewtonStrut", new[] { "Foot", "Head", "Post" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonFloor", new[] { "Slab" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonHall", new[] { "Floor", "Room" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonYard", new[] { "Ground", "Shed", "Sky", "WallHills" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonPlanet", new[] { "Land", "Sea" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NewtonSatellite", new[] { "Body" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
