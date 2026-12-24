// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMechanics
    {
        public static readonly Model[] All =
        {
            new Model("TrolleyTrack", new[] { "Buffers", "Track" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Trolley", new[] { "Body", "Card", "Magnet", "Mass1", "Mass2", "Spring", "Trim", "Velcro", "WheelsBack", "WheelsFront" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("LightGate", new[] { "Frame", "Light" }, new Dictionary<string, V3> { ["Beam"] = new V3(0, 1.55, 0), ["Plug"] = new V3(0, 0.06, -0.86), ["Top"] = new V3(0, 2.2, 0) }, new double[] {  }),
            new Model("GateTimer", new[] { "Case" }, new Dictionary<string, V3> { ["Display1"] = new V3(-0.76, 0.37, -0.485), ["Display2"] = new V3(0.76, 0.37, -0.485), ["Plug1"] = new V3(-1.66, 0.4, 0.1), ["Plug2"] = new V3(1.66, 0.4, 0.1) }, new double[] {  }),
            new Model("CradleFrame", new[] { "Frame" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CradleBall", new[] { "Ball", "Putty" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TickerStand", new[] { "Arm", "Clip", "Stand", "Timer" }, new Dictionary<string, V3> { ["Red"] = new V3(0.72, 10.28, 0.1), ["Black"] = new V3(0.92, 10.28, 0.1), ["Strike"] = new V3(0, 9.7, -0.06), ["Roller"] = new V3(0, 10.5, 0.09) }, new double[] {  }),
            new Model("DropMass", new[] { "Body", "Hook" }, new Dictionary<string, V3> { ["Hook"] = new V3(0, 0.94, 0) }, new double[] {  }),
            new Model("FoamTray", new[] { "Foam", "Tray" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MetreRule", new[] { "Rule" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("TapeReader", new[] { "Frame", "Line" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("InclineBase", new[] { "Base" }, new Dictionary<string, V3> { ["Hinge"] = new V3(0, 0.3, 0) }, new double[] {  }),
            new Model("InclineBoard", new[] { "Board", "Drum", "Sensor", "Winch" }, new Dictionary<string, V3> { ["Pull"] = new V3(8.85, 0.61, 0), ["Top"] = new V3(9.2, 0, 0) }, new double[] {  }),
            new Model("Jack", new[] { "Foot", "Head", "Post" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SlideBlock", new[] { "Block", "Hook", "Load" }, new Dictionary<string, V3> { ["Hook"] = new V3(0.76, 0.51, 0) }, new double[] {  }),
            new Model("Learner", new[] { "ArmL", "ArmR", "FootL", "FootR", "HandL", "HandR", "ShinL", "ShinR", "ThighL", "ThighR", "Torso" }, new Dictionary<string, V3> { ["Hip"] = new V3(0, 0.86, 0) }, new double[] {  }),
            new Model("Ball", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("BalconyStreet", new[] { "Balcony", "Flats", "Ground", "Hills", "Shop", "Sky", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Stairs", new[] { "Ground", "Rail", "Steps", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("RaceClock", new[] { "Case" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0, -0.095) }, new double[] {  }),
            new Model("Truck", new[] { "Body", "Load", "Trim", "WheelsBack", "WheelsFront", "WheelsMiddle" }, new Dictionary<string, V3> { ["Smoke"] = new V3(-2.4, 0.5, -1.2), ["Front"] = new V3(3.05, 0.1, -1), ["Back"] = new V3(-2.4, 0.1, -1) }, new double[] {  }),
            new Model("EscapeBed", new[] { "Boards", "Gravel", "Hill" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("PassRoad", new[] { "Hill", "Rail", "Road", "Sign" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SandDrum", new[] { "Band", "Drum" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Pass", new[] { "Far", "Middle", "Sky" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
