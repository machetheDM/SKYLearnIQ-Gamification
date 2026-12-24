// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAcids
    {
        public static readonly Model[] All =
        {
            new Model("FineBurette", new[] { "Glass", "Jet", "Tap", "Valve", "WallMarks" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 4.75, -0.07), ["Fifty"] = new V3(0, 0.95, -0.07), ["Tip"] = new V3(0, 0, 0), ["Mouth"] = new V3(0, 4.98, 0) }, new double[] { 0.001, 0.62, 0.03, 0.66, 0.0647, 0.78, 0.0647, 4.95 }),
            new Model("MeasuringFlask", new[] { "Glass", "Mark", "Stopper" }, new Dictionary<string, V3> { ["Mark"] = new V3(0, 1.32, 0), ["Mouth"] = new V3(0, 1.77, 0), ["Label"] = new V3(0, 0.4, -0.42) }, new double[] { 0.001, 0.05, 0.1945, 0.054, 0.2119, 0.0583, 0.2722, 0.1066, 0.3217, 0.1659, 0.3586, 0.2338, 0.3813, 0.3076, 0.389, 0.3845, 0.3813, 0.4614, 0.3586, 0.5353, 0.3217, 0.6032, 0.2722, 0.6624, 0.2119, 0.7107, 0.1432, 0.7462, 0.105, 0.7912, 0.079, 0.8462, 0.066, 0.9162, 0.066, 1.74 }),
            new Model("Funnel", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.36, 0) }, new double[] {  }),
            new Model("WashBottle", new[] { "Band", "Body", "Cap", "Tube" }, new Dictionary<string, V3> { ["Tip"] = new V3(-0.56, 1.34, 0), ["Label"] = new V3(0, 0.48, -0.33) }, new double[] {  }),
            new Model("WeighBoat", new[] { "Boat" }, new Dictionary<string, V3> { ["Middle"] = new V3(0, 0.016, 0) }, new double[] {  }),
            new Model("CrystalPile", new[] { "Crystals" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ChemicalTub", new[] { "Jar", "Label", "Lid", "Solid" }, new Dictionary<string, V3> { ["Label"] = new V3(0, 0.44, -0.44), ["Mouth"] = new V3(0, 0.8, 0) }, new double[] {  }),
            new Model("Spatula", new[] { "Load", "Steel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GlassRod", new[] { "Rod" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("DropPipette", new[] { "Bulb", "Contents", "Glass" }, new Dictionary<string, V3> { ["Tip"] = new V3(0, 0, 0) }, new double[] {  }),
            new Model("VinegarBottle", new[] { "Band", "Cap", "Glass", "Label" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 2.02, 0), ["Name"] = new V3(0, 1, -0.35), ["Label"] = new V3(0, 0.58, -0.35) }, new double[] { 0.001, 0.03, 0.29, 0.035, 0.32, 0.08, 0.32, 1.25, 0.28, 1.4, 0.13, 1.68, 0.11, 1.76, 0.11, 2 }),
            new Model("PhMeter", new[] { "Case" }, new Dictionary<string, V3> { ["Socket"] = new V3(0.45, 0.62, 0.45), ["Display"] = new V3(-0.12, 0.505, -0.26) }, new double[] {  }),
            new Model("PhProbe", new[] { "Bulb", "Shaft" }, new Dictionary<string, V3> { ["Cable"] = new V3(0, 1.37, 0) }, new double[] {  }),
            new Model("Stirrer", new[] { "Body", "Flea" }, new Dictionary<string, V3> { ["Plate"] = new V3(0, 0.415, 0) }, new double[] {  }),
            new Model("ElectrodePair", new[] { "Holder", "Rods" }, new Dictionary<string, V3> { ["A"] = new V3(-0.16, 0.22, 0), ["B"] = new V3(0.16, 0.22, 0) }, new double[] {  }),
            new Model("SideBung", new[] { "Bung", "Tube" }, new Dictionary<string, V3> { ["End"] = new V3(0.42, 0.42, 0) }, new double[] {  }),
            new Model("MagnesiumCoil", new[] { "Ribbon" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AcidLens", new[] { "Back", "Handle", "Rim" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ColourChart", new[] { "Board", "Pointer" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MineSite", new[] { "Grass", "Ground", "Mine", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TreatmentTank", new[] { "Bridge", "Paddle", "Wall" }, new Dictionary<string, V3> { ["Rim"] = new V3(0, 1.7, 0) }, new double[] { 2.59, 0.06, 2.59, 1.7 }),
            new Model("LimeSilo", new[] { "Frame", "Name", "Silo" }, new Dictionary<string, V3> { ["Spout"] = new V3(2.12, 2, 0) }, new double[] {  }),
            new Model("PhBoard", new[] { "Board" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 2.35, -0.14) }, new double[] {  }),
            new Model("RiverBed", new[] { "Bed", "Pipe", "Reeds", "Stones" }, new Dictionary<string, V3> { ["Outlet"] = new V3(0, 0.36, 1.28) }, new double[] {  }),
            new Model("Fish", new[] { "Body", "Eyes" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
