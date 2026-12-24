// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitWaves
    {
        public static readonly Model[] All =
        {
            new Model("Listener", new[] { "Body" }, new Dictionary<string, V3> { ["Ear"] = new V3(0.12, 1.52, 0) }, new double[] {  }),
            new Model("Ranger", new[] { "Body" }, new Dictionary<string, V3> { ["Goggles"] = new V3(0, 1.52, -0.33) }, new double[] {  }),
            new Model("Ambulance", new[] { "Body", "Glass", "LampA", "LampB", "Trim", "Wheel1", "Wheel2", "Wheel3", "Wheel4", "Windscreen" }, new Dictionary<string, V3> { ["Siren"] = new V3(1.2, 2.6, 0) }, new double[] {  }),
            new Model("FamilyCar", new[] { "Body", "Driver", "Glass", "Trim", "Wheel1", "Wheel2", "Wheel3", "Wheel4", "Windscreen" }, new Dictionary<string, V3> { ["Ear"] = new V3(0.12, 1.17, -0.36) }, new double[] {  }),
            new Model("Street", new[] { "Ground", "Town" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SchoolHall", new[] { "Floor", "Hall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("SoundTrack", new[] { "Cable", "Gate1", "Gate2", "Track" }, new Dictionary<string, V3> { ["Start"] = new V3(-5.4, 0.5, 0), ["End"] = new V3(4.2, 0.5, 0) }, new double[] {  }),
            new Model("SoundTrolley", new[] { "Body", "Wheel1", "Wheel2", "Wheel3", "Wheel4" }, new Dictionary<string, V3> { ["Speaker"] = new V3(0.55, 0.62, 0), ["Display"] = new V3(-0.02, 0.44, -0.37) }, new double[] {  }),
            new Model("Microphone", new[] { "Body" }, new Dictionary<string, V3> { ["Plug"] = new V3(0.13, 1.12, 0) }, new double[] {  }),
            new Model("FrequencyMeter", new[] { "Case" }, new Dictionary<string, V3> { ["Display"] = new V3(0, 0.78, -0.53), ["Plug"] = new V3(1, 0.26, -0.5) }, new double[] {  }),
            new Model("Rainbow", new[] { "Black", "Invisible", "White" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("NightSky", new[] { "Ground", "WallSky", "WallStars" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Galaxy", new[] { "Arms", "Haze", "Middle" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Telescope", new[] { "Building" }, new Dictionary<string, V3> { ["Opening"] = new V3(-0.5, 1.25, -0.36) }, new double[] {  }),
            new Model("Photocell", new[] { "Collector", "Ends", "Glass", "Plate", "Stand" }, new Dictionary<string, V3> { ["PlateFace"] = new V3(-1.71, 2.5, 0), ["CollectorFace"] = new V3(1.72, 2.5, 0), ["PlatePost"] = new V3(-2.78, 2.5, 0), ["CollectorPost"] = new V3(2.78, 2.5, 0) }, new double[] {  }),
            new Model("LightSource", new[] { "House", "Lens" }, new Dictionary<string, V3> { ["Lens"] = new V3(-0.2, 0, 0), ["Middle"] = new V3(0.75, 0, 0) }, new double[] {  }),
            new Model("LampPole", new[] { "Pole" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("DischargeTube", new[] { "Cover", "Gas", "Glass", "Stand" }, new Dictionary<string, V3> { ["Slit"] = new V3(0.1, 1.45, 0) }, new double[] {  }),
            new Model("WhiteLamp", new[] { "House", "Lens" }, new Dictionary<string, V3> { ["Lens"] = new V3(0.67, 1.45, 0) }, new double[] {  }),
            new Model("GasCell", new[] { "Gas", "Glass", "Stand" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Spectroscope", new[] { "Body", "Camera", "Grating" }, new Dictionary<string, V3> { ["Slit"] = new V3(-1.76, 1.45, 0), ["Grating"] = new V3(0.02, 1.45, 0), ["Plug"] = new V3(1.926, 1.45, -0.7011) }, new double[] {  }),
            new Model("BigScreen", new[] { "Frame", "Screen" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("Rhino", new[] { "Body", "Horns" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ThornTree", new[] { "Leaves", "Trunk" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("ImageTube", new[] { "Case", "Cathode", "Lens", "Screen" }, new Dictionary<string, V3> { ["Lens"] = new V3(-2.6, 0, 0), ["Cathode"] = new V3(-0.97, 0, 0), ["Screen"] = new V3(1.46, 0, 0), ["Out"] = new V3(2.4, 0, 0) }, new double[] {  }),
            new Model("GoggleView", new[] { "Animal", "Ground", "Horns", "Moon", "Rim", "Sky", "Tree" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
