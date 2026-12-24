// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamEnergy
    {
        public static readonly Model[] All =
        {
            new Model("EnergyDepot", new[] { "Floor", "Shelves", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyChute", new[] { "Chute" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyMat", new[] { "Mat" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyParcel", new[] { "Parcel" }, new Dictionary<string, V3> { ["Middle"] = new V3(0, 0.22, 0), ["Label"] = new V3(0, 0.2, -0.262) }, new double[] {  }),
            new Model("EnergyCrate", new[] { "Crate", "Hook" }, new Dictionary<string, V3> { ["Middle"] = new V3(0, 0.26, 0), ["Label"] = new V3(0, 0.27, -0.297), ["Hook"] = new V3(0.42, 0.31, 0), ["Top"] = new V3(0, 0.523, 0) }, new double[] {  }),
            new Model("EnergyBag", new[] { "Bag" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyWedge", new[] { "Wedge" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyPlatform", new[] { "Platform" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyRollers", new[] { "Rollers" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergySite", new[] { "Ground", "Hills", "House", "Scaffold", "Sky", "Stuff", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyWinch", new[] { "Drum", "Motor" }, new Dictionary<string, V3> { ["Rope"] = new V3(-0.05, 0.55, 0) }, new double[] {  }),
            new Model("EnergyStone", new[] { "Stone" }, new Dictionary<string, V3> { ["Middle"] = new V3(0, 0.21, 0), ["Label"] = new V3(0, 0.21, -0.262) }, new double[] {  }),
            new Model("EnergyFarm", new[] { "Earth", "Feed", "Hills", "Sky", "Tank", "Trees", "Veld", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyPump", new[] { "Fan", "Pump" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyPipe", new[] { "Glass", "Rings" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyCrane", new[] { "Body", "Boom" }, new Dictionary<string, V3> { ["Tip"] = new V3(0, 11, 0) }, new double[] {  }),
            new Model("EnergyWrecker", new[] { "Ball" }, new Dictionary<string, V3> { ["Eye"] = new V3(0, 0.76, 0) }, new double[] {  }),
            new Model("EnergyWall", new[] { "B0", "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "Wall" }, new Dictionary<string, V3> { ["Hit"] = new V3(0, 1.75, 0) }, new double[] {  }),
            new Model("EnergyLauncher", new[] { "Case", "Plunger" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("EnergyBlock", new[] { "Block" }, new Dictionary<string, V3> { ["Middle"] = new V3(0.45, 0.3, 0) }, new double[] {  }),
            new Model("EnergyCarpet", new[] { "Carpet" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
