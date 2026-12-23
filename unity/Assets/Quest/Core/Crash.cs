using System;

namespace Quest
{
    public enum CrashKind { Wall, Bounce, Pair }

    /// <summary>
    /// One crash test. Right (towards the barrier) is positive. Each body's contact face is at x = 0
    /// when t = 0, and velocity changes evenly during the contact time, so the net force is constant.
    /// </summary>
    public class Crash
    {
        /// <summary>Metres of taxi in front of the driver. The Blender models use the same length.</summary>
        public const double Nose = 1.2;

        public CrashKind Kind;
        public double M1, V1, U1;       // the taxi: mass, velocity before and velocity after
        public double M2, V2, U2;       // the other vehicle, in a Pair
        public double ContactTime;
        public double? Drone;           // the learner's drone speed
        public bool OtherIsBakkie, Springy, Hurt;
        public double SafeLimit;        // newtons, or 0 when there is none
        public string BoardValue = "", BoardUnit = "";

        public double Force => M1 * (U1 - V1) / ContactTime;

        public static double Kinetic(double m, double v) => m * v * v / 2;

        public Motion At(double t)
        {
            var m = new Motion { X1 = Place(V1, U1, t), W1 = Speed(V1, U1, t), Peak = PeakSquash(t) };
            if (Kind == CrashKind.Pair) { m.X2 = Place(V2, U2, t); m.W2 = Speed(V2, U2, t); }
            m.Squash = Math.Max(0, m.X1 - m.X2);
            return m;
        }

        double Place(double v, double u, double t)
        {
            double c = ContactTime;
            return t <= 0 ? v * t : t <= c ? v * t + (u - v) * t * t / (2 * c) : (v + u) / 2 * c + u * (t - c);
        }

        double Speed(double v, double u, double t) =>
            t <= 0 ? v : t >= ContactTime ? u : v + (u - v) * t / ContactTime;

        /// <summary>The deepest overlap reached up to time t. A crumpled nose stays crumpled.</summary>
        double PeakSquash(double t)
        {
            if (t <= 0) return 0;
            double v = V1 - V2, u = U1 - U2;
            double turn = u < 0 ? ContactTime * v / (v - u) : ContactTime;
            return Math.Max(0, Place(v, u, Math.Min(t, turn)));
        }
    }

    public struct Motion
    {
        public double X1, W1, X2, W2;   // positions of the contact faces, and velocities
        public double Squash, Peak;     // overlap now, and the deepest so far
    }
}
