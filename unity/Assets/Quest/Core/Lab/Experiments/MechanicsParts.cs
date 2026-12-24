using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>An arrow for a force or velocity. Its surface is made again only when its length or direction changes.</summary>
    class VectorArrow
    {
        public readonly Shape Shape;
        readonly double radius;
        V3 made;
        public VectorArrow(Scene scene, string colour, double radius = 0.045) { Shape = scene.Shape(colour, 1, true); this.radius = radius; Shape.Visible = false; }

        /// <summary>Shows the arrow from a point. An arrow that is too short to see is hidden.</summary>
        public void Show(V3 from, V3 along, bool visible = true)
        {
            Shape.At = from;
            Shape.Visible = visible && along.Length > radius * 4;
            if (!Shape.Visible || (along - made).Length < 0.015) return;
            made = along; Shape.Arrow(V3.Zero, along, radius);
        }
    }

    /// <summary>Poses the Blender model Learner. Points are in metres from the model's own origin, x forwards and y up.</summary>
    class Figure
    {
        const double Leg = 0.39, Hip = 0.86, Ankle = 0.08, Upper = 0.25;
        public readonly Prop Prop;
        public Figure(Prop prop) { Prop = prop; }

        /// <summary>Hip height is about 0,8. Feet are where the ankles go; lean is in degrees forwards.</summary>
        public void Pose(V3 hip, V3 left, V3 right, double lean)
        {
            Put("Torso", 0, Hip, hip, -lean);
            LegTo("L", hip, left); LegTo("R", hip, right);
            this.hip = hip; this.lean = lean;
        }
        V3 hip; double lean;

        /// <summary>Swings an arm forwards by an angle from straight down, and bends its elbow by another, in degrees.</summary>
        public void Arm(string side, double swing, double bend)
        {
            var shoulder = hip + new V3(0, 0.47, 0).Turned(new V3(0, 0, -lean));
            Put("Arm" + side, 0, 1.33, shoulder, swing);
            Put("Hand" + side, 0, 1.08, shoulder + new V3(0, -Upper, 0).Turned(new V3(0, 0, swing)), swing + bend);
        }

        void LegTo(string side, V3 from, V3 ankle)
        {
            var d = ankle - from; double far = Math.Min(d.Length, 2 * Leg - 0.002);
            var along = d.Unit; ankle = from + along * far;
            var knee = from + along * (far / 2) + new V3(-along.Y, along.X, 0) * Math.Sqrt(Leg * Leg - far * far / 4);
            Put("Thigh" + side, 0, Hip, from, Angle(knee - from));
            Put("Shin" + side, 0, 0.47, knee, Angle(ankle - knee));
            Put("Foot" + side, 0, Ankle, ankle, 0);
        }

        static double Angle(V3 d) => Math.Atan2(d.X, -d.Y) * 180 / Math.PI;
        void Put(string part, double x, double y, V3 at, double turn) { var p = Prop[part]; p.Move = new V3(at.X - x, at.Y - y, 0); p.Turn = new V3(0, 0, turn); }
    }

    static class MechanicsShapes
    {
        /// <summary>A number with all its decimals, as an instrument shows it: 0,60 and not 0,6.</summary>
        public static string Fix(double v, int places)
        {
            string s = Quest.Text.Num(v, places);
            if (places <= 0) return s;
            int comma = s.IndexOf(',');
            if (comma < 0) { s += ","; comma = s.Length - 1; }
            return s.PadRight(comma + 1 + places, '0');
        }

        /// <summary>Several flat dots as one surface facing the viewer, such as the marks on a ticker tape.</summary>
        public static Shape Specks(this Shape s, IReadOnlyList<V3> at, double radius)
        {
            const int n = 10;
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var c in at)
            {
                int first = points.Count; points.Add(c);
                for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; points.Add(c + new V3(Math.Cos(a) * radius, Math.Sin(a) * radius, 0)); tri.AddRange(new[] { first, first + 1 + k, first + 1 + (k + 1) % n }); }
            }
            return s.Set(points, tri);
        }
    }
}
