// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitRatesEquilibrium
    {
        public static readonly Model[] All =
        {
            new Model("WideFlask", new[] { "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.97, 0) }, new double[] { 0.45, 0.04, 0.49, 0.09, 0.475, 0.18, 0.34, 0.7, 0.32, 0.78, 0.32, 0.94 }),
            new Model("CrossCard", new[] { "Card", "Cross" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("WaterBath", new[] { "Body", "Knob", "Lamp" }, new Dictionary<string, V3> { ["Display"] = new V3(-0.3, 0.42, -0.775), ["Floor"] = new V3(0, 0.16, 0), ["Water"] = new V3(0, 0.62, 0) }, new double[] {  }),
            new Model("CylinderSmall", new[] { "Foot", "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.87, 0) }, new double[] { 0.07, 0.07, 0.07, 0.85 }),
            new Model("HotPlate", new[] { "Body", "Front", "Plate" }, new Dictionary<string, V3> { ["Display"] = new V3(-0.16, 0.15, -0.545), ["Top"] = new V3(0, 0.3, 0) }, new double[] {  }),
            new Model("FlaskSmall", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.98, 0) }, new double[] { 0.27, 0.04, 0.3, 0.08, 0.285, 0.17, 0.13, 0.68, 0.12, 0.76, 0.12, 0.96 }),
            new Model("Bung", new[] { "Stopper", "Tube" }, new Dictionary<string, V3> { ["Outlet"] = new V3(0.29, 0.4, 0) }, new double[] {  }),
            new Model("SyringeStand", new[] { "Stand" }, new Dictionary<string, V3> { ["Cradle"] = new V3(0, 1.75, 0) }, new double[] {  }),
            new Model("SyringeCap", new[] { "Cap" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Granules", new[] { "Metal" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Powder", new[] { "Heap" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PowderBoat", new[] { "Boat" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Trough", new[] { "Glass", "Rim", "Shelf" }, new Dictionary<string, V3> { ["Shelf"] = new V3(0.35, 0.2, 0) }, new double[] {  }),
            new Model("GasJar", new[] { "Foot", "Glass", "Marks" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 1.3, 0), ["Hundred"] = new V3(0, 0.1986, 0) }, new double[] {  }),
            new Model("JarStand", new[] { "Base", "Clamp" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Splint", new[] { "Ember", "Flame", "Heart", "Stick" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ParticleBox", new[] { "Back", "Floor", "Frame" }, new Dictionary<string, V3> { ["Low"] = new V3(-1.8, 0.1, -1), ["High"] = new V3(1.8, 2.3, 1) }, new double[] {  }),
            new Model("ParticleHeater", new[] { "Body", "Lcd", "Plate" }, new Dictionary<string, V3> { ["Display"] = new V3(-1.2, 0.13, -1.17) }, new double[] {  }),
            new Model("WallScreen", new[] { "Axes", "Body" }, new Dictionary<string, V3> { ["Origin"] = new V3(-1.6, 0.45, -0.09), ["Corner"] = new V3(1.8, 2.1, -0.09), ["XLabel"] = new V3(0.12, 0.26, -0.09), ["Title"] = new V3(0.12, 2.25, -0.09) }, new double[] {  }),
            new Model("HotTube", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.53, 0) }, new double[] { 0.001, 0.02, 0.07, 0.04, 0.105, 0.09, 0.118, 0.16, 0.118, 1.5 }),
            new Model("BoilingRack", new[] { "Card", "Rack" }, new Dictionary<string, V3> { ["Tube1"] = new V3(-0.93, 0.17, 0), ["Label1"] = new V3(-0.93, 0.09, -0.325), ["Tube2"] = new V3(-0.31, 0.17, 0), ["Label2"] = new V3(-0.31, 0.09, -0.325), ["Tube3"] = new V3(0.31, 0.17, 0), ["Label3"] = new V3(0.31, 0.09, -0.325), ["Tube4"] = new V3(0.93, 0.17, 0), ["Label4"] = new V3(0.93, 0.09, -0.325) }, new double[] {  }),
            new Model("PairRack", new[] { "Card", "Rack" }, new Dictionary<string, V3> { ["Tube1"] = new V3(-0.31, 0.17, 0), ["Label1"] = new V3(-0.31, 0.09, -0.325), ["Tube2"] = new V3(0.31, 0.17, 0), ["Label2"] = new V3(0.31, 0.09, -0.325) }, new double[] {  }),
            new Model("Ice", new[] { "Ice" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RatePipette", new[] { "Bulb", "Fill", "Glass" }, new Dictionary<string, V3> { ["Tip"] = new V3(0, 0, 0) }, new double[] {  }),
            new Model("GasTube", new[] { "Glass" }, new Dictionary<string, V3> {  }, new double[] { 0.001, 0.015, 0.09, 0.035, 0.15, 0.11, 0.165, 0.2, 0.165, 1.1, 0.135, 1.2, 0.045, 1.28, 0.012, 1.4 }),
            new Model("PistonVessel", new[] { "Base", "Coil", "Glass", "Marks", "Piston", "Rings", "Valve" }, new Dictionary<string, V3> { ["Display"] = new V3(-0.55, 0.27, -1.13), ["Floor"] = new V3(0, 0.55, 0), ["Inlet"] = new V3(1, 0.75, 0), ["Valve"] = new V3(1.65, 0.75, 0) }, new double[] {  }),
            new Model("PlantYard", new[] { "Lines", "Yard" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Converter", new[] { "Beds", "Shell", "Trays" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 5.12, 0), ["Foot"] = new V3(0.78, 1, 0) }, new double[] {  }),
            new Model("Compressor", new[] { "Body", "Needle", "Wheel" }, new Dictionary<string, V3> { ["In"] = new V3(-1.1, 0.45, 0), ["Out"] = new V3(0.55, 1.45, 0) }, new double[] {  }),
            new Model("Condenser", new[] { "Coil", "Frame", "Glass", "Level" }, new Dictionary<string, V3> { ["In"] = new V3(-0.55, 2.4, 0), ["Out"] = new V3(0.55, 0.9, 0), ["Top"] = new V3(0, 2.8, 0) }, new double[] {  }),
            new Model("AmmoniaSphere", new[] { "Name", "Tank" }, new Dictionary<string, V3> { ["In"] = new V3(-1, 2.3, 0) }, new double[] {  }),
            new Model("FertiliserTruck", new[] { "Truck" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
