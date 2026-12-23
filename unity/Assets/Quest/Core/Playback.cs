using System;

namespace Quest
{
    /// <summary>
    /// Where everything is while a crash plays: slow motion, how far the noses fold, the drone and the
    /// camera. CrashYard copies these numbers onto the 3D models.
    /// </summary>
    public class Playback
    {
        public readonly Crash Crash;
        public double Clock { get; private set; }
        public Motion Motion { get; private set; }
        public bool Running { get; private set; }
        public bool Slow { get; private set; }
        public bool JustHit { get; private set; }

        public double Fold { get; private set; }        // metres each nose has folded
        public double Lean { get; private set; }        // radians the taxi's dummies tip forward
        public double OtherLean { get; private set; }
        public double Foam { get; private set; }        // metres the rubber barrier is pushed in
        public double DroneX { get; private set; }
        public double CameraX { get; private set; }
        public double CameraSpan { get; private set; }  // metres of road across the screen
        bool hit;

        public bool Pair => Crash.Kind == CrashKind.Pair;
        /// <summary>From the contact face to the middle of the vehicle the drone must follow.</summary>
        double DroneOffset => Crash.OtherIsBakkie ? 2.4 : -1;
        double End => Crash.ContactTime + (Crash.Kind == CrashKind.Wall ? 1.1 : Crash.Kind == CrashKind.Bounce ? 1.7 : Crash.OtherIsBakkie ? 1 : 1.9);

        /// <summary>Everything parked, before the test.</summary>
        public Playback(Crash crash)
        {
            Crash = crash;
            bool bakkie = crash.OtherIsBakkie;
            Motion = new Motion { X1 = Pair ? -4.2 : -3.6, X2 = bakkie ? 4.2 : 0.6 };
            DroneX = Motion.X2 + 1.9;
            CameraX = !Pair ? -2.6 : bakkie ? 0 : -2;
            CameraSpan = !Pair ? 12.5 : bakkie ? 22 : 15.5;
        }

        public void Start()
        {
            Clock = -Math.Min(1.5, 22 / Math.Max(Crash.V1, 4));
            Running = true;
            Pose();
        }

        public void Step(double seconds)
        {
            JustHit = false;
            if (!Running) return;
            seconds = Math.Min(seconds, 0.05);
            // The contact lasts about 0,1 s, so stretch it to about 1,5 s on screen.
            Slow = Clock > -0.01 && Clock < Crash.ContactTime * 1.1;
            Clock += Slow ? seconds * Math.Min(1, Crash.ContactTime / 1.5) : seconds * (Clock > 0 ? 0.8 : 1);
            if (!hit && Clock >= 0) hit = JustHit = true;
            Pose();
            if (Clock >= End) { Running = Slow = false; }
        }

        void Pose()
        {
            double t = Clock, c = Crash.ContactTime, after = Math.Max(0, t - c);
            var m = Motion = Crash.At(t);
            bool bounce = Crash.Kind == CrashKind.Bounce;
            Fold = bounce ? 0 : (Crash.Springy ? m.Squash : m.Peak) * (Pair ? 0.5 : 1);
            double jolt = t > 0 && t < c ? Math.Sin(Math.PI * t / c) : 0;
            Lean = jolt * 0.55 * Math.Sign(Crash.V1 - Crash.U1);
            OtherLean = jolt * (Crash.OtherIsBakkie ? 0.5 : 0);
            if (bounce) Foam = t < c ? Math.Max(0, m.X1) : Math.Min(Foam, Math.Max(Foam * 0.94, m.X1));
            if (Crash.Drone is double drone)
            {
                bool bakkie = Crash.OtherIsBakkie;
                var end = Crash.At(c);
                double from = bakkie ? DroneOffset : -1, over = (bakkie ? end.X2 : end.X1) + DroneOffset;
                DroneX = t <= 0 ? from : t < c ? from + (over - from) * t / c : over + drone * after;
                CameraX = t < 0 ? Math.Max(m.X1 * 0.5, -6) : bakkie ? (m.X1 + m.X2) / 2 : m.X1 + (drone - Crash.U1) * after / 2;
                CameraSpan = 15 + Math.Min(16, Math.Abs(drone - Crash.U2) * after) + (bakkie ? (m.X2 - m.X1) * 0.8 : 0);
            }
            else
            {
                CameraX = t < 0 ? Math.Max(m.X1 * 0.4 - 1.6, -7) : -2.2 + Math.Min(0, m.X1) * 0.6;
                CameraSpan = t < 0 ? 14 : 11;
            }
        }
    }
}
