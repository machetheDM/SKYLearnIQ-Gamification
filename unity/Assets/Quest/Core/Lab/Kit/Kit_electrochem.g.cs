// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitElectrochem
    {
        public static readonly Model[] All =
        {
            new Model("CellBeaker", new[] { "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.03, 0) }, new double[] { 0.39, 0.04, 0.42, 0.08, 0.42, 1 }),
            new Model("MetalStrip", new[] { "Bar", "Clip", "Coat", "Dipped", "Top" }, new Dictionary<string, V3> { ["Clip"] = new V3(0, 1.54, 0) }, new double[] {  }),
            new Model("SaltBridge", new[] { "Filling", "Glass", "Plugs" }, new Dictionary<string, V3> { ["Left"] = new V3(-0.74, 0.2, 0), ["Right"] = new V3(0.74, 0.2, 0) }, new double[] {  }),
            new Model("MeterStool", new[] { "Stand" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 1.5, 0) }, new double[] {  }),
            new Model("CellFan", new[] { "Body", "Fan" }, new Dictionary<string, V3> { ["A"] = new V3(-0.36, 0.22, 0), ["B"] = new V3(0.36, 0.22, 0) }, new double[] {  }),
            new Model("RedoxTube", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.53, 0) }, new double[] { 0.001, 0.02, 0.07, 0.04, 0.115, 0.09, 0.13, 0.15, 0.13, 1.5 }),
            new Model("RedoxRack", new[] { "Rack" }, new Dictionary<string, V3> { ["Tube1"] = new V3(-1.24, 0.1, 0), ["Tube2"] = new V3(-0.62, 0.1, 0), ["Tube3"] = new V3(0, 0.1, 0), ["Tube4"] = new V3(0.62, 0.1, 0), ["Tube5"] = new V3(1.24, 0.1, 0) }, new double[] {  }),
            new Model("RedoxStrip", new[] { "Coat", "Metal", "Needles" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RedoxPipette", new[] { "Fill", "Glass", "Teat" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RedoxBung", new[] { "Rubber" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GraphiteRod", new[] { "Clip", "Copper", "Rod" }, new Dictionary<string, V3> { ["Clip"] = new V3(0, 1.56, 0) }, new double[] {  }),
            new Model("RodHolder", new[] { "Strip" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RedoxLitmus", new[] { "Paper", "Tweezers" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PlateTank", new[] { "Glass", "Rails" }, new Dictionary<string, V3> { ["Left"] = new V3(-0.55, 1.24, -0.6), ["Right"] = new V3(0.55, 1.24, -0.6) }, new double[] {  }),
            new Model("ImpureBar", new[] { "Bar", "Hook" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MetalSheet", new[] { "Hook", "Sheet" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PlatingSpoon", new[] { "Hook", "Metal" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Sludge", new[] { "Heap" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MembraneCell", new[] { "Anode", "Cathode", "Frame", "Glass", "Marks", "Membrane", "Pipes", "PostAnode", "PostCathode", "Taps", "Tubes" }, new Dictionary<string, V3> { ["Plus"] = new V3(-0.42, 1.44, -0.3), ["Minus"] = new V3(0.42, 1.44, -0.3), ["GasLeft"] = new V3(-0.92, 3, 0), ["TapLeft"] = new V3(-0.92, 3.36, 0), ["GasRight"] = new V3(0.92, 3, 0), ["TapRight"] = new V3(0.92, 3.36, 0), ["Water"] = new V3(1.55, 0.95, 0) }, new double[] {  }),
            new Model("RedoxSplint", new[] { "Flame", "Wood" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SmelterHall", new[] { "Crane", "Hall", "Potline" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SmelterPot", new[] { "Bath", "Beam", "Brick", "Carbon", "Cathode", "Collector", "Crust", "Duct", "Hopper", "Metal", "Rods", "Shell" }, new Dictionary<string, V3> { ["Minus"] = new V3(-3.22, 0.76, -1.3), ["Plus"] = new V3(-2.5, 3.95, -0.9), ["Spout"] = new V3(0, 2.13, -1.25), ["Duct"] = new V3(-1.6, 2.5, 1.3) }, new double[] {  }),
            new Model("TapLadle", new[] { "Ladle", "Pipe", "Wheels" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("HarbourView", new[] { "Ground", "Mountain", "Quay" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ShipStern", new[] { "Copper", "Creep", "Deck", "Gear", "Line", "Propeller", "Rust1", "Rust2", "Rust3", "Rust4", "Rust5", "Rust6", "Rust7", "Scrape", "Topside", "Under", "Zinc1", "Zinc2", "Zinc3", "Zinc4" }, new Dictionary<string, V3> { ["Zinc1"] = new V3(-0.35, 1.45, -0.486), ["Zinc2"] = new V3(0.55, 1.95, -0.3912), ["Zinc3"] = new V3(1.05, 2.3, -0.3515), ["Zinc4"] = new V3(-2.4, 1.6, -1.14), ["Copper"] = new V3(-0.2, 2.35, -0.804), ["SpotA"] = new V3(-3.1, 1.9, -1.316), ["SpotB"] = new V3(-1.9, 2.45, -1.231), ["SpotC"] = new V3(-0.7, 1.75, -0.7408), ["SpotD"] = new V3(0.35, 2.35, -0.6395), ["SpotE"] = new V3(-2.2, 1.2, -0.9481), ["Scrape"] = new V3(-1.35, 2.05, -1.02) }, new double[] {  }),
        };
    }
}
