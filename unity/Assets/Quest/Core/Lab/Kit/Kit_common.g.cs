// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitCommon
    {
        public static readonly Model[] All =
        {
            new Model("Bench", new[] { "Room", "Worktop" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Beaker", new[] { "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.98, 0) }, new double[] { 0.32, 0.04, 0.35, 0.08, 0.35, 0.95 }),
            new Model("BeakerSmall", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.7, 0) }, new double[] { 0.23, 0.04, 0.255, 0.07, 0.255, 0.68 }),
            new Model("Flask", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.36, 0) }, new double[] { 0.38, 0.04, 0.42, 0.09, 0.4, 0.2, 0.17, 0.98, 0.15, 1.08, 0.15, 1.32 }),
            new Model("VolumetricFlask", new[] { "Glass", "Mark", "Stopper" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.88, 0) }, new double[] { 0.001, 0.05, 0.24, 0.06, 0.38, 0.2, 0.41, 0.4, 0.36, 0.6, 0.2, 0.78, 0.09, 0.9, 0.07, 1, 0.07, 1.85 }),
            new Model("TestTube", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.52, 0) }, new double[] { 0.001, 0.02, 0.05, 0.035, 0.075, 0.075, 0.083, 0.12, 0.083, 1.5 }),
            new Model("TubeRack", new[] { "Rack" }, new Dictionary<string, V3> { ["Tube1"] = new V3(-1.05, 0.1, 0), ["Tube2"] = new V3(-0.63, 0.1, 0), ["Tube3"] = new V3(-0.21, 0.1, 0), ["Tube4"] = new V3(0.21, 0.1, 0), ["Tube5"] = new V3(0.63, 0.1, 0), ["Tube6"] = new V3(1.05, 0.1, 0) }, new double[] {  }),
            new Model("Burette", new[] { "Glass", "Jet", "Marks", "Tap", "Valve" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 4.75, -0.07), ["Fifty"] = new V3(0, 0.95, -0.07), ["Tip"] = new V3(0, 0, 0), ["Mouth"] = new V3(0, 4.98, 0) }, new double[] { 0.001, 0.62, 0.03, 0.66, 0.055, 0.76, 0.055, 4.95 }),
            new Model("Stand", new[] { "Base", "Clamp" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Pipette", new[] { "Bulb", "Glass", "Mark" }, new Dictionary<string, V3> { ["Tip"] = new V3(0, 0, 0) }, new double[] { 0.012, 0.02, 0.02, 0.3, 0.028, 0.9, 0.1, 1.1, 0.115, 1.25, 0.115, 1.95, 0.1, 2.1, 0.028, 2.3, 0.028, 3.4 }),
            new Model("Cylinder", new[] { "Foot", "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 2.02, 0) }, new double[] { 0.135, 0.09, 0.135, 2 }),
            new Model("Thermometer", new[] { "Bulb", "Glass", "Marks", "Thread" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 0.45, 0), ["Hundred"] = new V3(0, 2.45, 0) }, new double[] {  }),
            new Model("Balance", new[] { "Body", "Pan" }, new Dictionary<string, V3> { ["Pan"] = new V3(0, 0.53, 0.15), ["Display"] = new V3(-0.15, 0.23, -0.82) }, new double[] {  }),
            new Model("Burner", new[] { "Body", "Cone", "Flame" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 1.08, 0) }, new double[] {  }),
            new Model("Tripod", new[] { "Frame" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 2.07, 0) }, new double[] {  }),
            new Model("GasSyringe", new[] { "Glass", "Marks", "Nozzle", "Plunger" }, new Dictionary<string, V3> { ["Nozzle"] = new V3(-1.22, 0, 0), ["Zero"] = new V3(-0.75, 0, -0.18) }, new double[] {  }),
            new Model("Stopwatch", new[] { "Body" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.47, -0.095) }, new double[] {  }),
            new Model("Dropper", new[] { "Cap", "Contents", "Glass" }, new Dictionary<string, V3> {  }, new double[] { 0.2, 0.03, 0.2, 0.5, 0.09, 0.64, 0.09, 0.72 }),
            new Model("Bottle", new[] { "Glass", "Label", "Lid" }, new Dictionary<string, V3> { ["Label"] = new V3(0, 0.48, -0.36) }, new double[] {  }),
            new Model("Dish", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.2, 0) }, new double[] { 0.42, 0.03, 0.48, 0.06, 0.5, 0.2 }),
            new Model("Tile", new[] { "Tile" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Meter", new[] { "Case", "Front", "Knob" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.26, 1.51, -0.03), ["Minus"] = new V3(0.26, 1.51, -0.03), ["Display"] = new V3(0, 1.06, -0.2) }, new double[] {  }),
            new Model("Cell", new[] { "Battery", "Holder" }, new Dictionary<string, V3> { ["Minus"] = new V3(-0.57, 0.22, 0), ["Plus"] = new V3(0.57, 0.22, 0) }, new double[] {  }),
            new Model("Resistor", new[] { "Bands", "Board", "Body" }, new Dictionary<string, V3> { ["A"] = new V3(-0.42, 0.22, 0), ["B"] = new V3(0.42, 0.22, 0), ["Label"] = new V3(0, 0.05, -0.22) }, new double[] {  }),
            new Model("Rheostat", new[] { "Body", "Slider" }, new Dictionary<string, V3> { ["A"] = new V3(-1.02, 0.86, 0), ["B"] = new V3(1.02, 0.86, 0) }, new double[] {  }),
            new Model("Switch", new[] { "Base", "Lever" }, new Dictionary<string, V3> { ["A"] = new V3(-0.42, 0.22, 0), ["B"] = new V3(0.42, 0.22, 0) }, new double[] {  }),
            new Model("Lamp", new[] { "Bulb", "Filament", "Holder" }, new Dictionary<string, V3> { ["A"] = new V3(-0.42, 0.22, 0), ["B"] = new V3(0.42, 0.22, 0) }, new double[] {  }),
            new Model("PowerSupply", new[] { "Case", "Knob" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.6, 0.32, -0.76), ["Minus"] = new V3(-0.2, 0.32, -0.76), ["Display"] = new V3(-0.42, 0.88, -0.64) }, new double[] {  }),
        };
    }
}
