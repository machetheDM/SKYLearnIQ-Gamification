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
            new Model("AtpMotionCase", new[] { "Ends", "Feet", "North", "Shell", "South" }, new Dictionary<string, V3> { ["N"] = new V3(0, 1.42, -1), ["S"] = new V3(0, -1.42, -1) }, new double[] {  }),
            new Model("AtpMotionCover", new[] { "Shell", "Slots" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionCoil", new[] { "Coil", "Frame", "SleeveA", "SleeveB" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionShaft", new[] { "Shaft" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionSplit", new[] { "Core", "Rings" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionSlip", new[] { "Core", "Rings" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionBrush", new[] { "Carbon", "Holder" }, new Dictionary<string, V3> { ["Post"] = new V3(0, 1.2, 0) }, new double[] {  }),
            new Model("AtpMotionTurbine", new[] { "Casing", "Wheel" }, new Dictionary<string, V3> { ["Jet"] = new V3(2.1, 0.7, 0.5) }, new double[] {  }),
            new Model("AtpMotionEngine", new[] { "Belt", "Block", "Large", "Small" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMotionDrill", new[] { "Body", "Chuck", "Pack", "Wood" }, new Dictionary<string, V3> { ["Plus"] = new V3(0.36, -1.9, 0.2), ["Minus"] = new V3(0.36, -2.1, -0.3), ["Hole"] = new V3(4.18, 0, 0) }, new double[] {  }),
            new Model("AtpMotionFan", new[] { "Blades", "Radiator" }, new Dictionary<string, V3> { ["Air"] = new V3(2.6, 0, 0) }, new double[] {  }),
        };
    }
}
