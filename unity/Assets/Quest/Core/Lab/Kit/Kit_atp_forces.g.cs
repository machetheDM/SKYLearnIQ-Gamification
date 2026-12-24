// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitAtpForces
    {
        public static readonly Model[] All =
        {
            new Model("AtpForcesLift", new[] { "Cabin", "Display", "Frame", "Wings" }, new Dictionary<string, V3> { ["Cable"] = new V3(0, 2.82, 0.1), ["Display"] = new V3(-0.42, 1.93, 0.74) }, new double[] {  }),
            new Model("AtpForcesScale", new[] { "Base" }, new Dictionary<string, V3> { ["Top"] = new V3(0, 0.08, 0) }, new double[] {  }),
            new Model("AtpForcesTower", new[] { "Floors", "Rails" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesPlaces", new[] { "EarthLand", "EarthSky", "MarsLand", "MarsSky", "MoonLand", "MoonSky", "OrbitEarth", "OrbitSky" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesRunway", new[] { "Board", "Sand" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesBlock", new[] { "Block", "Hook" }, new Dictionary<string, V3> { ["Hook"] = new V3(1.13, 0, 0) }, new double[] {  }),
            new Model("AtpForcesMass", new[] { "Mass" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesBalance", new[] { "Body", "Rider", "Rod", "Spring", "Tube" }, new Dictionary<string, V3> { ["Ring"] = new V3(3.44, 0, 0), ["Disc"] = new V3(2.75, 0, 0), ["End"] = new V3(3.14, 0, 0) }, new double[] {  }),
            new Model("AtpForcesWinch", new[] { "Drum", "Head", "Post" }, new Dictionary<string, V3> { ["Cord"] = new V3(0, 0.16, 0) }, new double[] {  }),
            new Model("AtpForcesRoad", new[] { "Road", "Side", "Soil" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesSkyline", new[] { "Hills", "Homes", "Sky" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesBarrier", new[] { "Block" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesTaxi", new[] { "Body", "Dash", "Glass", "Nose", "SeatBack", "SeatFront", "WheelBack", "WheelFront" }, new Dictionary<string, V3> { ["Front"] = new V3(0.35, 0.87, -0.15), ["Back"] = new V3(-1.15, 0.87, -0.15) }, new double[] {  }),
            new Model("AtpForcesRocket", new[] { "Body", "Flame" }, new Dictionary<string, V3> { ["Nozzle"] = new V3(-2.2, 0, 0) }, new double[] {  }),
            new Model("AtpForcesSoccerBall", new[] { "Ball" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("AtpForcesField", new[] { "Goal", "Grass", "School", "Soil", "Trees" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
