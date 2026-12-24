// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpChange
    {
        public static readonly Model[] All =
        {
            new Model("AtpChangeCup", new[] { "Cup" }, new Dictionary<string, V3> { ["Mouth"] = new V3(0, 1, 0) }, new double[] { 0.25, 0.04, 0.27, 0.08, 0.345, 0.98 }),
            new Model("AtpChangeProbe", new[] { "Head", "Rod" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 1.47, -0.098) }, new double[] {  }),
            new Model("AtpChangeStage", new[] { "Base", "Catalyst" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpChangeGauge", new[] { "Base", "Fill", "Glass" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 1.9, 0) }, new double[] {  }),
            new Model("AtpChangeSyringe", new[] { "Barrel", "Marks", "Plunger", "Stopper" }, new Dictionary<string, V3> { ["Zero"] = new V3(0, 0.42, 0), ["Sixty"] = new V3(0, 1.55, 0) }, new double[] {  }),
            new Model("AtpChangeRail", new[] { "Card", "Rail" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpChangeStrip", new[] { "Metal", "Thread" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpChangeWool", new[] { "Thread", "Wool" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpChangeFurnace", new[] { "Body", "Coils", "Door", "Window" }, new Dictionary<string, V3> { ["Display"] = new V3(-1.05, 0.18, -0.945), ["Low"] = new V3(-1.6, 0.48, -0.65), ["High"] = new V3(1.62, 2, 0.57) }, new double[] {  }),
            new Model("AtpChangeLumps", new[] { "Lump1", "Lump10", "Lump11", "Lump12", "Lump2", "Lump3", "Lump4", "Lump5", "Lump6", "Lump7", "Lump8", "Lump9" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
