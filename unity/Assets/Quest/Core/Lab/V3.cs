using System;

namespace Quest.Lab
{
    /// <summary>A point or direction. x is right, y is up, z is away from the viewer. 1 unit is 10 cm on the bench.</summary>
    public readonly struct V3
    {
        public readonly double X, Y, Z;
        public V3(double x, double y, double z) { X = x; Y = y; Z = z; }

        public static readonly V3 Zero = new V3(0, 0, 0), One = new V3(1, 1, 1), Up = new V3(0, 1, 0);
        public static V3 operator +(V3 a, V3 b) => new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static V3 operator -(V3 a, V3 b) => new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static V3 operator *(V3 a, double k) => new V3(a.X * k, a.Y * k, a.Z * k);
        public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
        public V3 Unit => Length < 1e-12 ? Up : this * (1 / Length);
        public static double Dot(V3 a, V3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static V3 Cross(V3 a, V3 b) => new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        public static V3 Lerp(V3 a, V3 b, double t) => a + (b - a) * t;

        /// <summary>Turns by angles in degrees, in Unity's order: z, then x, then y.</summary>
        public V3 Turned(V3 degrees)
        {
            const double r = Math.PI / 180;
            double c = Math.Cos(degrees.Z * r), s = Math.Sin(degrees.Z * r);
            double x = X * c - Y * s, y = X * s + Y * c, z = Z;
            c = Math.Cos(degrees.X * r); s = Math.Sin(degrees.X * r);
            double y2 = y * c - z * s, z2 = y * s + z * c;
            c = Math.Cos(degrees.Y * r); s = Math.Sin(degrees.Y * r);
            return new V3(x * c + z2 * s, y2, -x * s + z2 * c);
        }
    }
}
