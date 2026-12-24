// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpMotion
    {
        public static readonly Model[] All =
        {
            new Model("AtpMotionTower", new[] { "Arm", "Carriage", "Mast" }, new Dictionary<string, V3> { ["Ball"] = new V3(2.6, 0, 0) }, new double[] {  }),
            new Model("AtpMotionPad", new[] { "Pad" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionBakkie", new[] { "Body", "Load", "Trim", "Wheel1", "Wheel2", "Wheel3", "Wheel4" }, new Dictionary<string, V3> { ["Dust"] = new V3(-1.75, 0.1, -0.6), ["Smoke"] = new V3(-2.72, 0.36, -0.55) }, new double[] {  }),
            new Model("AtpMotionRoad", new[] { "Ground", "Road", "Things" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionPole", new[] { "Pole" }, new Dictionary<string, V3> { ["Letter"] = new V3(0, 2.1, -0.075) }, new double[] {  }),
            new Model("AtpMotionDome", new[] { "Shell", "Stand" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionPage", new[] { "Board", "Paper" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
