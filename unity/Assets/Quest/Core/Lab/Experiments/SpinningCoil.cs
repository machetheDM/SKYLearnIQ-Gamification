using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The coil, magnets, rings and brushes that the DC motor and the generator share. North is on the left, so the
    /// field runs to the right. The coil's angle is 0 when it lies flat, and grows anticlockwise from the front.
    /// </summary>
    public abstract class SpinningCoil : ElectricityBase
    {
        public override string Topic => "Electrodynamics";
        public override Kind Kind => Kind.Demonstration;
        protected const double Axle = 1.85, Half = 0.84;            // units of 10 cm
        protected const double Turns = 50, SideLength = 0.2, Width = 0.17;   // turns, and metres
        protected const string FieldColour = "38BDF8", ForceColour = "16A34A";

        protected Prop Frame, Coil, Split, Slip, Left, Right;
        protected double Angle;                                     // degrees
        Shape field; Shape[] along; protected Shape[] Pushes;       // current arrows on sides A and B, and vertical arrows
        protected Sign[] Names;
        readonly Flow inCoil = new Flow();

        protected void AddMachine(double x, double z)
        {
            Frame = Scene.Add("MotorFrame", x, 0, z);
            Coil = Scene.Add("Armature", x, Axle, z);
            Split = Scene.Add("SplitRing", x, Axle, z); Slip = Scene.Add("SlipRings", x, Axle, z);
            Left = Scene.Add("Brush", x, 0, z - 1.8); Right = Scene.Add("Brush", x, 0, z - 1.8, 180);
            field = Scene.Shape(FieldColour, 0.6, true); field.At = new V3(x, Axle, z);
            along = new[] { -1, 1 }.Select(s => { var a = Scene.Shape(ChargeColour, 1, true).Arrow(new V3(0, 0, -0.42), new V3(0, 0, 0.42), 0.034); a.Parent = Coil; a.At = new V3(s * (Half + 0.02), 0.16, 0); return a; }).ToArray();
            Pushes = new[] { 0, 1 }.Select(_ => Scene.Shape(ForceColour, 1, true).Arrow(V3.Zero, V3.Up, 0.055)).ToArray();
            Names = new[] { Scene.Label("", 0, 0, 0, 0.23, "166534"), Scene.Label("", 0, 0, 0, 0.23, "166534"), Scene.Label("Field B →", x + 1.55, Axle + 0.85, z + 0.9, 0.24, "0369A1") };
        }

        /// <summary>A brush's terminal. The base is 0,16 high, so the lead lies on top of it first.</summary>
        protected static Post BrushPost(Prop brush) => new Post(brush.Anchor("Post"), V3.Up, default, 0.195);

        protected void SetSlipRings(bool slip)
        {
            Slip.Visible = slip; Split.Visible = !slip;
            // Each slip ring has its own brush, so one brush sits further back.
            Left.At = new V3(Left.At.X, 0, Coil.At.Z - (slip ? 1.6 : 1.8)); Right.At = new V3(Right.At.X, 0, Coil.At.Z - (slip ? 2.0 : 1.8));
        }

        /// <summary>Straight field lines from the north pole to the south pole. More lines show a stronger field.</summary>
        protected void SetField(int rows)
        {
            var all = new List<Shape>();
            for (int i = 0; i < rows; i++)
                for (int k = 0; k < rows; k++)
                {
                    double y = rows == 1 ? 0 : -0.45 + 0.9 * i / (rows - 1), z = -0.7 + 1.4 * k / Math.Max(1, rows - 1), w = Math.Sqrt(1.06 * 1.06 - y * y);
                    all.Add(new Shape().Tube(new[] { new V3(-w, y, z), new V3(w, y, z) }, 0.012, 5)); if (k == 0) all.Add(new Shape().Arrow(new V3(0.12, y, z), new V3(0.42, y, z), 0.03));
                }
            Join(field, all.ToArray());
        }

        /// <summary>True when side A is on the left.</summary>
        protected bool AOnLeft => Math.Cos(Angle * Math.PI / 180) >= 0;
        /// <summary>False at the moment when each brush is across a gap in the split ring.</summary>
        protected bool Touching => Math.Abs(Math.Cos(Angle * Math.PI / 180)) > 0.17;
        protected V3 Side(bool a) => Coil.Place(new V3(a ? -Half : Half, 0, 0));

        /// <summary>Turns the coil and puts the arrows on it. awayInA is the current in side A: positive runs away from the viewer.</summary>
        protected void Pose(double awayInA, double push, double dt, double dots)
        {
            var turn = new V3(0, 0, Angle % 360);
            Coil.Turn = turn; Split.Turn = turn; Slip.Turn = turn;
            for (int i = 0; i < 2; i++)
            {
                double way = i == 0 ? awayInA : -awayInA;
                along[i].Visible = Math.Abs(way) > 1e-6; along[i].Turn = new V3(0, way > 0 ? 0 : 180, 0);
                // push is the upward force or motion on side A; side B has the opposite.
                double up = (i == 0 ? push : -push), length = Math.Min(1.1, Math.Abs(up)); var at = Side(i == 0);
                Pushes[i].Visible = length > 0.06; Pushes[i].At = at + V3.Up * (Math.Sign(up) * 0.08); Pushes[i].Turn = new V3(0, 0, up < 0 ? 180 : 0); Pushes[i].Scale = new V3(1, Math.Max(0.1, length), 1);
                Names[i].Visible = Pushes[i].Visible; Names[i].At = at + V3.Up * (Math.Sign(up) * (length + 0.24));
            }
            // From the ring to side A, along it, across the back, and home along side B.
            V3[] way1 = { new V3(-0.15, 0, -1.6), new V3(-0.14, 0, -1.02), new V3(-Half, 0, -1.02), new V3(-Half, 0, 1.02), new V3(Half, 0, 1.02), new V3(Half, 0, -1.02), new V3(0.14, 0, -1.02), new V3(0.15, 0, -1.6) };
            inCoil.Set(way1.Select(p => Coil.Place(p + new V3(0, 0.09, 0))));
            Move(inCoil, dots * Math.Sign(awayInA), dt);
        }
    }
}
