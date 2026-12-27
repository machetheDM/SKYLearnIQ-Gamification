// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsTrigonometry
    {
        public static readonly Model[] All =
        {
            new Model("TrigonometryHarbour", new[] { "Mountain", "Quay", "Screen", "Sky", "Town", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryWheel", new[] { "Stand", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryCabin", new[] { "Body", "Hanger", "Window" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryHall", new[] { "Exhibits", "Floor", "Wall", "Windows" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryDial", new[] { "Face", "Rim", "Stand", "Ticks" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryMirror", new[] { "Frame", "Glass" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryHand", new[] { "Arm", "Pin" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryLadder", new[] { "Board1", "Board2", "Board3", "Board4", "Rails" }, new Dictionary<string, V3> { ["Board1"] = new V3(0, 1.3, -0.24), ["Board2"] = new V3(0, 3.05, -0.24), ["Board3"] = new V3(0, 4.8, -0.24), ["Board4"] = new V3(0, 6.55, -0.24) }, new double[] {  }),
            new Model("TrigonometryBalance", new[] { "Beam", "PanLeft", "PanRight", "Stand" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryPlinth", new[] { "Plinth" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryWorkshop", new[] { "Floor", "Rolls", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryPrinter", new[] { "Arm", "Frame", "Pen" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryVeld", new[] { "Bushes", "Ground", "Hills", "House", "Sheep", "Sky", "WindPump" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryPole", new[] { "Flag", "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryPlain", new[] { "Bushes", "Ground", "Hills", "Sky", "Trees", "Village" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryTower", new[] { "Base", "Head", "Mast" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryObserver", new[] { "Body", "Shirt", "Theodolite" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryTable", new[] { "Candle", "Cloth", "Floor", "Mug", "Table", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryMatch", new[] { "Head", "Stick" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TrigonometryMatchbox", new[] { "Box" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
