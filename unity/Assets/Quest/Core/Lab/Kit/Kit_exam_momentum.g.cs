// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitExamMomentum
    {
        public static readonly Model[] All =
        {
            new Model("MomentumBoard", new[] { "Board", "Legs" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumRampTrack", new[] { "Buffer", "Track" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumSpring", new[] { "Coil" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumLoad", new[] { "Block" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumPitch", new[] { "Goal", "Lines", "Sky", "Trees", "Turf" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumStickRig", new[] { "Rail", "Stick" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumHockeyBall", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumBarrel", new[] { "Barrel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumBlockTrolley", new[] { "Block", "Body", "WheelsBack", "WheelsFront" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumBullet", new[] { "Bullet" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumFair", new[] { "Fence", "Floor", "Sky", "Tents", "Tiles", "Wheel" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumBumperCar", new[] { "Body", "Bumper", "Trim" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumPark", new[] { "Flowers", "Ground", "Houses", "Sky", "Trees", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumSkateboard", new[] { "Deck", "WheelsBack", "WheelsFront" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumMedicineBall", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumBasketball", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumGym", new[] { "Boards", "Floor", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumMine", new[] { "Dumps", "Ground", "Headgear", "Rails", "Sky" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumCocopan", new[] { "Frame", "Ore", "Tub", "WheelsBack", "WheelsFront" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumCrashLab", new[] { "Barrier", "Floor", "Lines", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumCrashCar", new[] { "Cabin", "Nose", "Seat", "Wheel", "WheelBack", "WheelFront" }, new Dictionary<string, V3> { ["Wheel"] = new V3(-1.55, 0.98, -0.2) }, new double[] {  }),
            new Model("MomentumAirBag", new[] { "Bag" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("MomentumDummy", new[] { "Legs", "Upper" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
