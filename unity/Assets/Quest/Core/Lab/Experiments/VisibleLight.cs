using System;

namespace Quest.Lab
{
    /// <summary>Colours, names and energies of light, used by the light and matter experiments.</summary>
    static class VisibleLight
    {
        public const double H = 6.63e-34, C = 3.0e8, E = 1.6e-19;     // J·s, m·s⁻¹, C, from the data sheet
        /// <summary>Drawn for light that an eye can't see. A label must always say so.</summary>
        public const string Unseen = "94A3B8";

        public static bool Seen(double nm) => nm >= 380 && nm <= 750;
        /// <summary>Photon energy in units of 10⁻¹⁹ J.</summary>
        public static double Energy(double nm) => H * C / (nm * 1e-9) * 1e19;

        public static string Name(double nm) =>
            nm < 380 ? "ultraviolet" : nm < 440 ? "violet" : nm < 485 ? "blue" : nm < 500 ? "blue-green" : nm < 565 ? "green" :
            nm < 592 ? "yellow" : nm < 625 ? "orange" : nm <= 750 ? "red" : "infrared";

        /// <summary>What a screen can show of one wavelength. blender/lab/waves.py paints the rainbow with the same rule.</summary>
        public static string Colour(double nm)
        {
            if (!Seen(nm)) return Unseen;
            double r, g, b;
            if (nm < 440) { r = (440 - nm) / 60; g = 0; b = 1; }
            else if (nm < 490) { r = 0; g = (nm - 440) / 50; b = 1; }
            else if (nm < 510) { r = 0; g = 1; b = (510 - nm) / 20; }
            else if (nm < 580) { r = (nm - 510) / 70; g = 1; b = 0; }
            else if (nm < 645) { r = 1; g = (645 - nm) / 65; b = 0; }
            else { r = 1; g = 0; b = 0; }
            double k = nm < 420 ? 0.3 + 0.7 * (nm - 380) / 40 : nm > 700 ? 0.3 + 0.7 * (750 - nm) / 50 : 1;
            string Part(double v) => ((int)Math.Round(255 * Math.Pow(Math.Max(0, v) * k, 0.8))).ToString("X2");
            return Part(r) + Part(g) + Part(b);
        }
    }
}
