// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitOrganic
    {
        public static readonly Model[] All =
        {
            new Model("WarmPlate", new[] { "Body", "Knob", "Light", "Plate" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 0.4, 0), ["Display"] = new V3(-0.32, 0.18, -0.77) }, new double[] {  }),
            new Model("BeakerLarge", new[] { "Glass", "Marks" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.23, 0) }, new double[] { 0.42, 0.04, 0.46, 0.09, 0.46, 1.2 }),
            new Model("BoilingTube", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1.5, 0) }, new double[] { 0.001, 0.02, 0.07, 0.035, 0.11, 0.08, 0.122, 0.14, 0.122, 1.48 }),
            new Model("SideStand", new[] { "Base", "Clamp" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TeatPipette", new[] { "Glass", "Teat" }, new Dictionary<string, V3> { ["Tip"] = new V3(0, 0, 0) }, new double[] {  }),
            new Model("StillFlask", new[] { "Arm", "Bung", "Glass" }, new Dictionary<string, V3> { ["Bulb"] = new V3(0, 1.68, 0), ["Neck"] = new V3(0, 1.3, 0) }, new double[] { 0.001, 0.04, 0.05658, 0.04557, 0.111, 0.06207, 0.1611, 0.08887, 0.2051, 0.1249, 0.2411, 0.1689, 0.2679, 0.219, 0.2844, 0.2734, 0.29, 0.33, 0.2844, 0.3866, 0.2679, 0.441, 0.2411, 0.4911, 0.2051, 0.5351, 0.1611, 0.5711, 0.111, 0.5979, 0.1, 0.66, 0.1, 2 }),
            new Model("StillCondenser", new[] { "Collars", "Hoses", "Jacket", "Tube" }, new Dictionary<string, V3> { ["Middle"] = new V3(1.753, 1.084, 0), ["Drip"] = new V3(3.02, 0.36, 0), ["Start"] = new V3(0.1, 1.7, 0), ["End"] = new V3(2.942, 0.6416, 0) }, new double[] {  }),
            new Model("StillThermometer", new[] { "Bulb", "Glass", "Marks", "Thread" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 0.5, 0), ["TwoHundred"] = new V3(0, 2.3, 0) }, new double[] {  }),
            new Model("SunLamp", new[] { "Beam", "Body", "Bulb", "Shade" }, new Dictionary<string, V3> { ["Bulb"] = new V3(-0.5644, 2.282, 0) }, new double[] {  }),
            new Model("DarkBox", new[] { "Card", "Word" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CrackTube", new[] { "Bung", "Catalyst", "Crack", "Glass", "Outlet", "Wool" }, new Dictionary<string, V3> { ["Outlet"] = new V3(1.42, 0, 0), ["Wool"] = new V3(-0.7, 0, 0), ["Catalyst"] = new V3(0.02, 0, 0) }, new double[] {  }),
            new Model("CrackStand", new[] { "Base", "Clamp" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GasTrough", new[] { "Glass", "Shelf" }, new Dictionary<string, V3> { ["Hole"] = new V3(0, 0.4, 0) }, new double[] { 0.86, 0.04, 0.9, 0.08, 0.9, 0.85 }),
            new Model("DeliveryJ", new[] { "Glass" }, new Dictionary<string, V3> { ["Top"] = new V3(-0.95, 1.95, 0), ["Tip"] = new V3(0, 0.34, 0) }, new double[] {  }),
            new Model("GasRack", new[] { "Rack" }, new Dictionary<string, V3> { ["Tube1"] = new V3(-0.6, 0.1, 0), ["Tube2"] = new V3(-0.2, 0.1, 0), ["Tube3"] = new V3(0.2, 0.1, 0), ["Tube4"] = new V3(0.6, 0.1, 0) }, new double[] {  }),
            new Model("TubeBung", new[] { "Bung" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MixCup", new[] { "Glass" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 0.88, 0) }, new double[] { 0.27, 0.03, 0.36, 0.85 }),
            new Model("StirStick", new[] { "Stick" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GlueBottle", new[] { "Band", "Body", "Cap" }, new Dictionary<string, V3> { ["Label"] = new V3(0, 0.49, -0.335) }, new double[] {  }),
            new Model("SlimeBoard", new[] { "Board", "Marks", "Rail" }, new Dictionary<string, V3> { ["Zero"] = new V3(-2.05, 1.42, 0), ["Forty"] = new V3(1.795, 0.3175, 0) }, new double[] {  }),
            new Model("SlimePeg", new[] { "Peg" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("DropRule", new[] { "Body", "Marks" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 0.1, 0) }, new double[] {  }),
            new Model("ZoomLens", new[] { "Glass", "Rim" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MoleculeStand", new[] { "Base", "Top" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("HomeKitchen", new[] { "Room", "Sash", "TopSash" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("GasAlarm", new[] { "Case", "Light" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.16, -0.24) }, new double[] {  }),
            new Model("GasRing", new[] { "Burner", "Cylinder", "Knob", "Word" }, new Dictionary<string, V3> { ["Ring"] = new V3(0, 3.08, 0), ["Top"] = new V3(0, 3.55, 0) }, new double[] {  }),
            new Model("WickStove", new[] { "Body", "Holes", "Knob", "Wick", "Word" }, new Dictionary<string, V3> { ["Ring"] = new V3(0, 2.66, 0), ["Top"] = new V3(0, 3.35, 0) }, new double[] {  }),
            new Model("CookPot", new[] { "Lid", "Pot", "Soot" }, new Dictionary<string, V3> { ["Steam"] = new V3(0.9, 1.5, -0.5) }, new double[] {  }),
            new Model("StreetGarage", new[] { "Door", "Room" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TaxiVan", new[] { "Body", "Pipe", "Wheels" }, new Dictionary<string, V3> { ["Exhaust"] = new V3(-5.32, 0.5, -0.9) }, new double[] {  }),
        };
    }
}
