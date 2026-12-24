// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitElectricity
    {
        public static readonly Model[] All =
        {
            new Model("Battery6V", new[] { "Case", "Terminals" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.27, 1.15, 0), ["Minus"] = new V3(0.27, 1.15, 0) }, new double[] {  }),
            new Model("Galvanometer", new[] { "Case", "Marks", "Needle" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.45, 1.52, 0), ["Minus"] = new V3(0.45, 1.52, 0), ["Label"] = new V3(0, 0.23, -0.275) }, new double[] {  }),
            new Model("InductionCoil", new[] { "Ends", "Frame", "Tube", "Turns200", "Turns400", "Turns600" }, new Dictionary<string, V3> { ["A"] = new V3(-0.56, 0.24, -0.48), ["B"] = new V3(0.56, 0.24, -0.48), ["Middle"] = new V3(0, 0.85, 0) }, new double[] {  }),
            new Model("MagnetTrack", new[] { "Track" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MagnetCart", new[] { "Cart", "Magnet", "Magnet2" }, new Dictionary<string, V3> { ["Magnet"] = new V3(0, 0.85, 0) }, new double[] {  }),
            new Model("MotorFrame", new[] { "Base", "North", "South", "Yoke" }, new Dictionary<string, V3> { ["Axle"] = new V3(0, 1.85, 0) }, new double[] {  }),
            new Model("Armature", new[] { "Axle", "Coil", "SleeveA", "SleeveB" }, new Dictionary<string, V3> { ["A"] = new V3(-0.84, 0, 0), ["B"] = new V3(0.84, 0, 0), ["Back"] = new V3(0, 0, 1.02), ["Front"] = new V3(0.13, 0, -1.02), ["Ring"] = new V3(0.15, 0, -1.6) }, new double[] {  }),
            new Model("SplitRing", new[] { "Core", "HalfA", "HalfB" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SlipRings", new[] { "Core", "RingA", "RingB" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Brush", new[] { "Arm", "Carbon" }, new Dictionary<string, V3> { ["Post"] = new V3(-1.25, 0.3, 0), ["Tip"] = new V3(-0.23, 1.85, 0) }, new double[] {  }),
            new Model("Crank", new[] { "Crank" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Oscilloscope", new[] { "Case" }, new Dictionary<string, V3> { ["Plus"] = new V3(0.56, 0.36, -0.7), ["Minus"] = new V3(0.84, 0.36, -0.7), ["Screen"] = new V3(-0.28, 0.7, -0.6) }, new double[] {  }),
            new Model("PowerPack", new[] { "Case", "Knob" }, new Dictionary<string, V3> { ["Ac1"] = new V3(-0.7, 0.34, -0.7), ["Ac2"] = new V3(-0.34, 0.34, -0.7), ["Plus"] = new V3(0.32, 0.34, -0.7), ["Minus"] = new V3(0.68, 0.34, -0.7), ["Display"] = new V3(-0.45, 1, -0.59) }, new double[] {  }),
            new Model("LightMeter", new[] { "Body" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.82, -0.17), ["Sensor"] = new V3(-0.86, 0.62, 0) }, new double[] {  }),
            new Model("GridLand", new[] { "Ground", "Hills", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GridStation", new[] { "Station", "Windows" }, new Dictionary<string, V3> { ["Steam1"] = new V3(-1.5, 2.15, 0.5), ["Steam2"] = new V3(0.1, 2.15, 0.9), ["Stack1"] = new V3(1.75, 3.02, 0.3), ["Stack2"] = new V3(2.1, 3.02, 0.3), ["Out"] = new V3(1, 0.55, -1.1) }, new double[] {  }),
            new Model("GridTransformer", new[] { "HighSide", "LowSide", "Tank" }, new Dictionary<string, V3> { ["Low"] = new V3(-0.36, 1.16, 0), ["High1"] = new V3(0.38, 1.52, -0.2), ["High2"] = new V3(0.38, 1.52, 0), ["High3"] = new V3(0.38, 1.52, 0.2), ["Top"] = new V3(0, 1.9, 0) }, new double[] {  }),
            new Model("GridPylon", new[] { "Tower" }, new Dictionary<string, V3> { ["Line1"] = new V3(0, 1.95, -0.85), ["Line2"] = new V3(0, 1.95, 0.85), ["Line3"] = new V3(0, 2.45, -0.62) }, new double[] {  }),
            new Model("GridHouse", new[] { "Frames", "House", "Windows" }, new Dictionary<string, V3> { ["Supply"] = new V3(-0.6, 1.24, 0.2) }, new double[] {  }),
        };
    }
}
