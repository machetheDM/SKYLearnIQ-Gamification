// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpMatter
    {
        public static readonly Model[] All =
        {
            new Model("AtpMatterBottle", new[] { "Bottle", "Thread" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.6, 0) }, new double[] { 0.3, 0.04, 0.345, 0.09, 0.345, 1.15, 0.31, 1.29, 0.215, 1.42, 0.215, 1.6 }),
            new Model("AtpMatterCap", new[] { "Cap" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpMatterVial", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.06, 0) }, new double[] { 0.001, 0.02, 0.07, 0.035, 0.12, 0.08, 0.14, 0.15, 0.14, 1.06 }),
            new Model("AtpMatterBoard", new[] { "Face", "Frame" }, new Dictionary<string, V3> { ["Low"] = new V3(-2.6, 0.16, -0.03), ["High"] = new V3(2.6, 3.46, -0.03) }, new double[] {  }),
            new Model("AtpMatterCylinder", new[] { "Base", "Glass", "Ice", "Inlet", "Jacket", "Lcd", "Marks", "Piston" }, new Dictionary<string, V3> { ["Inlet"] = new V3(-2.36, 0.14, 0), ["Display"] = new V3(-0.05, 0.13, -2.005), ["Floor"] = new V3(0, 0.3, 0), ["Top"] = new V3(0, 4.604, 0), ["One"] = new V3(0, 0.4624, 0) }, new double[] {  }),
            new Model("AtpMatterGasBottle", new[] { "Band", "Steel", "Valve", "Wheel" }, new Dictionary<string, V3> { ["Out"] = new V3(0.37, 1.52, 0), ["Label"] = new V3(0, 0.58, -0.36) }, new double[] {  }),
            new Model("AtpMatterSparkTube", new[] { "Glass", "Marks", "Wires" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 1.42, 0), ["Hundred"] = new V3(0, 0.3186, 0), ["Left"] = new V3(-0.13, 1.64, 0), ["Right"] = new V3(0.13, 1.64, 0), ["Gap"] = new V3(0, 1.27, 0) }, new double[] {  }),
            new Model("AtpMatterTrough", new[] { "Block", "Glass", "Rim", "Stand" }, new Dictionary<string, V3> { ["Tube"] = new V3(0, 0.12, 0), ["Water"] = new V3(0, 0.44, 0) }, new double[] {  }),
            new Model("AtpMatterSparker", new[] { "Button", "Case", "Front" }, new Dictionary<string, V3> { ["Red"] = new V3(-0.3, 0.49, 0.17), ["Black"] = new V3(0.3, 0.49, 0.17) }, new double[] {  }),
            new Model("AtpMatterChamber", new[] { "Case", "Coil", "Knob", "Panel", "Shelf", "Window" }, new Dictionary<string, V3> { ["Display"] = new V3(-0.42, 0.21, -0.77), ["Vessel"] = new V3(0, 0.565, 0), ["Roof"] = new V3(0, 2.42, 0) }, new double[] {  }),
            new Model("AtpMatterCell", new[] { "Glass", "Probe" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.33, 0), ["Middle"] = new V3(0, 0.37, 0), ["Wire"] = new V3(0, 2.05, 0) }, new double[] { 0.001, 0.03, 0.088, 0.04159, 0.17, 0.07555, 0.2404, 0.1296, 0.2944, 0.2, 0.3284, 0.282, 0.34, 0.37, 0.3284, 0.458, 0.2944, 0.54, 0.2404, 0.6104, 0.17, 0.6644, 0.15, 0.76, 0.14, 0.86, 0.14, 1.3 }),
            new Model("AtpMatterGauge", new[] { "Dial", "Marks", "Needle" }, new Dictionary<string, V3> { ["In"] = new V3(-0.62, 1.6, 0) }, new double[] {  }),
        };
    }
}
