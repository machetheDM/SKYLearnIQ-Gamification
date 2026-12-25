using System;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the activities of the topic Trigonometry share: exact values, arcs and the camera.</summary>
    static class TrigonometryBoard
    {
        // One colour for each ratio's side everywhere: x is blue, y is green and r is amber. The light forms are for the dark strip.
        public const string X = "1D4ED8", Y = "047857", R = "B45309", Red = "DC2626", Grey = "64748B", Ink = "0F172A", LightX = "7DB4FF", LightY = "4ADE9C", LightR = "FBBF24", LightRed = "F87171";
        const double Rad = Math.PI / 180;
        public static double Sin(double degrees) => Tidy(Math.Sin(degrees * Rad));
        public static double Cos(double degrees) => Tidy(Math.Cos(degrees * Rad));
        /// <summary>Not a number where tan is undefined.</summary>
        public static double Tan(double degrees) => Cos(degrees) == 0 ? double.NaN : Sin(degrees) / Cos(degrees);
        static double Tidy(double v) => Math.Abs(v) < 1e-12 ? 0 : v;
        /// <summary>The angle of the arm to a point, from 0° to 360°.</summary>
        public static double Turn(double x, double y) { double a = Math.Atan2(y, x) / Rad; return a < 0 ? a + 360 : a; }
        public static double Value(string f, double degrees) => f == "sin" ? Sin(degrees) : f == "cos" ? Cos(degrees) : Tan(degrees);

        /// <summary>The exact value of sin, cos or tan of a multiple of 30° or 45°, or "undefined".</summary>
        public static string Exact(string f, int degrees)
        {
            double v = Value(f, degrees), size = Math.Abs(v); if (double.IsNaN(v)) return "undefined";
            var (text, _) = new[] { ("0", 0.0), ("1/2", 0.5), ("sqrt(2)/2", Math.Sqrt(0.5)), ("sqrt(3)/2", Math.Sqrt(0.75)), ("1", 1.0), ("sqrt(3)/3", Math.Sqrt(1 / 3.0)), ("sqrt(3)", Math.Sqrt(3)) }.First(p => Math.Abs(p.Item2 - size) < 1e-9);
            return v < 0 ? "-" + text : text;
        }
        public static string Quadrant(double degrees) { double a = (degrees % 360 + 360) % 360; return a % 90 == 0 ? "on an axis" : new[] { "first", "second", "third", "fourth" }[(int)(a / 90)] + " quadrant"; }
        /// <summary>The keys under the box for an answer with angles.</summary>
        public static Reply With(this Reply r, params string[] keys) { r.Keys = keys; return r; }

        /// <summary>The camera looks straight at a flat part of the scene at z = 0, and steps back just far enough to see it all, as Plane.Fill does for one plane.</summary>
        public static void See(Scene s, double x0, double x1, double y0, double y1, double top = 64, double bottom = 62, double side = 22)
        {
            double w = s.ScreenWide, h = s.ScreenHigh, unit = Math.Max((x1 - x0) / Math.Max(60, w - 2 * side), (y1 - y0) / Math.Max(60, h - top - bottom));
            s.Look((x0 + x1) / 2, (y0 + y1) / 2 + (top - bottom) / 2 * unit, 0, unit * h / 2 / Math.Tan(16 * Rad) / Math.Max(1, 1.25 * h / w), 0, 0);
            s.LowPitch = -20; s.HighPitch = 90;
        }
        /// <summary>Takes a plane away, or puts it back. What is drawn on it needs its own Visible.</summary>
        public static void Show(this Plane p, bool on, string board = "FFFFFF") { p.Axes = p.Grid = p.Numbers = on; p.Board = on ? board : null; }
    }
}
