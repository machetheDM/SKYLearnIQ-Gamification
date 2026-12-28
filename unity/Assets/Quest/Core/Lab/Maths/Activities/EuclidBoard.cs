using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The reasons that earn marks in Euclidean geometry, exactly as the exam guidelines of 2021 write them (section 4.1).
    /// Where the guidelines accept more than one, this is the first or the shortest. Use these in every proof, and in Working.
    /// </summary>
    public static class EuclidReason
    {
        // ---- lines
        public const string StraightLine = "∠s on a str line", AdjSupp = "adj ∠s supp", RoundPoint = "∠s round a pt", VertOpp = "vert opp ∠s =", AltEqual = "alt ∠s =", CorrespEqual = "corresp ∠s =", CoIntSupp = "coint ∠s supp";
        /// <summary>For two parallel lines, name them: Alt("AB ∥ CD").</summary>
        public static string Alt(string lines) => "alt ∠s; " + lines;
        public static string Corresp(string lines) => "corresp ∠s; " + lines;
        public static string CoInt(string lines) => "co-int ∠s; " + lines;
        // ---- triangles
        public const string AngleSum = "∠ sum in Δ", ExtAngle = "ext ∠ of Δ", OppEqualSides = "∠s opp equal sides", OppEqualAngles = "sides opp equal ∠s", Pythagoras = "Pythagoras", ConversePythagoras = "Converse Pythagoras",
            SSS = "SSS", SAS = "SAS", AAS = "AAS", RHS = "RHS", Midpt = "Midpt Theorem", ThroughMidpt = "line through midpt ∥ to 2nd side", PropLine = "line ∥ one side of Δ", ConverseProp = "line divides two sides of Δ in prop",
            Similar = "`|||` Δs", Equiangular = "equiangular Δs", SidesInProp = "Sides of Δ in prop", SameBase = "same base; same height", EqualBases = "equal bases; equal height";
        /// <summary>The other accepted way to say PropLine: Prop("DE ∥ BC").</summary>
        public static string Prop(string lines) => "prop theorem; " + lines;
        // ---- circles
        public const string TanRadius = "tan ⊥ radius", TanDiameter = "tan ⊥ diameter", ConverseTanRadius = "converse tan ⊥ radius", ToMidpt = "line from centre to midpt of chord", PerpToChord = "line from centre ⊥ to chord",
            PerpBisector = "perp bisector of chord", AtCentre = "∠ at centre = 2 × ∠ at circumference", SemiCircle = "∠s in semi-circle", ConverseSemiCircle = "converse ∠s in semi-circle", SameSeg = "∠s in the same seg", ConverseSameSeg = "converse ∠s in the same seg",
            EqualChords = "equal chords; equal ∠s", EqualCircles = "equal circles; equal chords; equal ∠s", OppCyclic = "opp ∠s of cyclic quad", ConverseOppCyclic = "converse opp ∠s of cyclic quad", ExtCyclic = "ext ∠ of cyclic quad", ConverseExtCyclic = "converse ext ∠ of cyclic quad",
            Tangents = "Tans from same pt", TanChord = "tan chord theorem", ConverseTanChord = "converse tan chord theorem";
        // ---- quadrilaterals
        public const string QuadSum = "sum of ∠s in quad", ParmSides = "opp sides of ∥m", ParmAngles = "opp ∠s of ∥m", ParmDiags = "diag of ∥m", ParmArea = "diag bisect area of ∥m",
            ConverseParmParallel = "opp sides of quad are ∥", ConverseParmSides = "opp sides of quad are =", ConverseParmAngles = "opp ∠s of quad are =", ConverseParmDiags = "diags of quad bisect each other", ParmPair = "pair of opp sides = and ∥",
            RhombusDiags = "diags of rhombus", RhombusSides = "sides of rhombus", SquareSides = "sides of square", RectDiags = "diags of rect", KiteDiags = "diags of kite", KiteDiag = "diag of kite";
        // ---- not in section 4.1, but the marking guidelines use them inside proofs
        public const string Given = "given", Radii = "radii", Common = "common", Construction = "construction", Congruent = "≡ Δs", SameHeight = "same height", Proved = "proved";

        static readonly string[] fixedOnes = { StraightLine, AdjSupp, RoundPoint, VertOpp, AltEqual, CorrespEqual, CoIntSupp, AngleSum, ExtAngle, OppEqualSides, OppEqualAngles, Pythagoras, ConversePythagoras, SSS, SAS, AAS, RHS, Midpt, ThroughMidpt, PropLine, ConverseProp, Similar, Equiangular, SidesInProp, SameBase, EqualBases,
            TanRadius, TanDiameter, ConverseTanRadius, ToMidpt, PerpToChord, PerpBisector, AtCentre, SemiCircle, ConverseSemiCircle, SameSeg, ConverseSameSeg, EqualChords, EqualCircles, OppCyclic, ConverseOppCyclic, ExtCyclic, ConverseExtCyclic, Tangents, TanChord, ConverseTanChord, QuadSum, ParmSides, ParmAngles, ParmDiags,
            ParmArea, ConverseParmParallel, ConverseParmSides, ConverseParmAngles, ConverseParmDiags, ParmPair, RhombusDiags, RhombusSides, SquareSides, RectDiags, KiteDiags, KiteDiag,
            Given, Radii, Common, Construction, Congruent, SameHeight, Proved };
        /// <summary>The reasons of section 4.1 of the exam guidelines that need no names of lines (all but given, radii, common and the like).</summary>
        public static string[] Section41 => fixedOnes.Take(Array.IndexOf(fixedOnes, Given)).ToArray();
        /// <summary>For tests: a text that may stand in the column Reason.</summary>
        public static bool Accepted(string reason) => fixedOnes.Contains(reason) || new[] { Alt(""), Corresp(""), CoInt(""), Prop("") }.Any(s => reason.StartsWith(s) && reason.Contains("∥") && reason.Length > s.Length);
    }

    /// <summary>A circle on a EuclidBoard. Change X, Y and R at any time: the pins on its rim move with it.</summary>
    public class EuclidCircle
    {
        public double X, Y, R; public readonly Outline Line; internal string Key = "";
        internal EuclidCircle(Outline line) { Line = line; }
        public bool Visible { get => Line.Visible; set => Line.Visible = value; }
        /// <summary>The place on the rim at so many degrees, counted from the right and to the left.</summary>
        public (double x, double y) Rim(double degrees) => (X + R * Math.Cos(degrees * Math.PI / 180), Y + R * Math.Sin(degrees * Math.PI / 180));
    }

    /// <summary>
    /// A pin with a name. It is free (To), it sits on the rim of a circle (Turn, in degrees), or it sits on the line between two
    /// other pins (Along, a distance from the first one). Give it a slider with Board.Slide, and it gets a grip too.
    /// </summary>
    public class EuclidPin
    {
        public readonly Spot Spot; public double X, Y;
        /// <summary>The circle that it sits on, or null.</summary>
        public EuclidCircle Rim; public double Turn;
        /// <summary>The line that it sits on, or null.</summary>
        public EuclidPin From, Towards; public double Along;
        /// <summary>True makes Along a percentage of the line: 50 is the midpoint, however long the line is.</summary>
        public bool Share;
        /// <summary>How long 1 of the slider is on the board, when the slider counts metres and the board is a scale drawing.</summary>
        public double Unit = 1;
        /// <summary>The learner's grip, or null. Without a slider it is hidden: set Slider to null when the pin must stand still.</summary>
        public Handle Grip; internal LabSlider Slider;
        /// <summary>Where the name should stand, in degrees. Leave it null, and the name stands away from the bands at this pin.</summary>
        public double? Side;
        public bool Visible = true;
        internal EuclidPin(Spot spot) { Spot = spot; }
        public string Name { get => Spot.Name?.Text ?? ""; set { if (Spot.Name != null) Spot.Name.Text = value; } }
        public (double x, double y) At => (X, Y);
        public EuclidPin To(double x, double y) { X = x; Y = y; return this; }
        public EuclidPin To((double x, double y) p) => To(p.x, p.y);
        internal void Place()
        {
            if (Slider != null) { if (Rim != null) Turn = Slider.Value; else if (From != null) Along = Slider.Value * Unit; }
            if (Rim != null) To(Rim.Rim(Turn));
            else if (From != null) { double d = EuclidBoard.Length(From.At, Towards.At); if (Share) d = 100; if (d > 1e-9) To(From.X + (Towards.X - From.X) * Along / d, From.Y + (Towards.Y - From.Y) * Along / d); }
        }
    }

    /// <summary>A coloured elastic band around pins. Before and After make it go on past its ends, for a produced side or a tangent.</summary>
    public class EuclidBand
    {
        public readonly Outline Line; public EuclidPin[] Pins; public double Before, After;
        internal EuclidBand(Outline line, EuclidPin[] pins) { Line = line; Pins = pins; }
        public bool Visible { get => Line.Visible; set => Line.Visible = value; }
        public string Colour { get => Line.Colour; set => Line.Colour = value; }
    }

    /// <summary>
    /// The angle at the pin V between VA and VC: an arc, a coloured corner and a name, measured again at every step. An angle of 90°
    /// gets the small square. Text says what stands in the corner: a name such as "`x`", or null for the size.
    /// </summary>
    public class EuclidAngle
    {
        public EuclidPin A, V, C; public string Colour; public bool Visible = true;
        /// <summary>True for the angle on the other side, which is more than 180° (reflex).</summary>
        public bool Reflex;
        /// <summary>The words in the corner. Null writes the size with Places decimals, and "" writes nothing.</summary>
        public Func<string> Text; public int Places;
        /// <summary>Two or three arcs show which angles are equal, as in a textbook.</summary>
        public int Arcs = 1;
        /// <summary>How far the arc is from the pin, in points of the screen.</summary>
        public double Reach = 22;
        /// <summary>False keeps the arc at 90°, so that the picture doesn't give the answer away.</summary>
        public bool Square = true;
        /// <summary>The colour inside the corner is this strong. 0 is none.</summary>
        public double Alpha = 0.3;
        internal Shape Arc, Wedge; internal Name Label; internal string Key = "";
        /// <summary>The size now, in degrees, from 0 to 360.</summary>
        public double Size { get { double a = EuclidBoard.Angle(A.At, V.At, C.At); return Reflex ? 360 - a : a; } }
    }

    /// <summary>Small strokes for equal lengths, or arrows for parallel lines, on the line between two pins.</summary>
    public class EuclidMark
    {
        public EuclidPin A, B; public int Count = 1; public bool Arrows, Visible = true;
        /// <summary>Where it stands: 0,5 is the middle.</summary>
        public double At = 0.5;
        internal Shape Shape; internal string Key = "";
    }

    /// <summary>The length of the line between two pins, or any other words, beside its middle.</summary>
    public class EuclidLength
    {
        public EuclidPin A, B; public Func<string> Text; public bool Visible = true;
        /// <summary>True puts it on the other side of the line.</summary>
        public bool Other; internal Name Label;
        public double Size => EuclidBoard.Length(A.At, B.At);
    }

    /// <summary>A flat piece of wood, card or sail with the pins as its corners, and with a real thickness when the learner turns the view.</summary>
    public class EuclidPiece
    {
        public EuclidPin[] Pins; public string Colour; public bool Visible = true; public double Alpha = 1, Thick = 0.1, Lift;
        internal Shape Shape; internal string Key = "";
    }

    /// <summary>
    /// A board for Euclidean geometry: pins, elastic bands, angles that measure themselves, marks for equal and for parallel lines.
    /// It stands upright in the scene, or lies on the ground, and it draws everything on a Plane without axes. All activities and
    /// exam problems of the topic can use it:
    /// <code>
    /// board = new EuclidBoard(Scene, -7, 7, -5.5, 5.5);
    /// circle = board.Circle(EuclidBoard.Ink, 0, 0, 5);  O = board.Pin("O", 0, 0);
    /// A = board.OnRim(circle, "A", 200);  B = board.OnRim(circle, "B", 340);  P = board.OnRim(circle, "P", 100);
    /// board.Slide(P, Slider("p", "Move P", 0, 355, 5, 100, "°"));      // a grip and a slider that do the same
    /// board.Band(EuclidBoard.Blue, A, P, B);                            // a band around the pins, in this order
    /// atP = board.Angle(A, P, B, EuclidBoard.Red);                      // shows its size. atP.Text = () => "`x`" shows a name
    /// board.Equal(O, A);  board.Equal(O, B);                            // equal marks
    /// protected override void Tick(double dt) { ... board.Update(); }   // last, when everything has its new place
    /// </code>
    /// Names must be different on one board. A property Visible hides any of them. For a pin on a line use OnLine.
    /// </summary>
    public class EuclidBoard
    {
        /// <summary>Colours that are easy to tell apart, also on a light wood. Ink is for circles and given lines.</summary>
        public const string Ink = "0F172A", Blue = "1D4ED8", Red = "DC2626", Green = "047857", Purple = "7C3AED", Amber = "B45309", Pink = "BE185D", Grey = "64748B";
        /// <summary>The same colours on the dark strip of the formula.</summary>
        public const string OnDarkBlue = "7DB4FF", OnDarkRed = "F87171", OnDarkGreen = "4ADE9C", OnDarkAmber = "FBBF24";

        public readonly Scene Scene; public readonly Plane Plane;
        /// <summary>Points of the screen that stay free above the board, below it and beside it.</summary>
        public double Top = 64, Bottom = 62, Side = 14;
        /// <summary>False leaves the camera alone, for an activity that sets its own.</summary>
        public bool Fill = true;
        public readonly List<EuclidPin> Pins = new List<EuclidPin>(); public readonly List<EuclidAngle> Angles = new List<EuclidAngle>(); public readonly List<EuclidBand> Bands = new List<EuclidBand>();
        readonly List<EuclidCircle> circles = new List<EuclidCircle>(); readonly List<EuclidMark> marks = new List<EuclidMark>(); readonly List<EuclidLength> lengths = new List<EuclidLength>(); readonly List<EuclidPiece> pieces = new List<EuclidPiece>();

        /// <summary>A board from (x0 ; y0) to (x1 ; y1). One unit of the board is `unit` units of the scene. Ground lays it down, with y away from the viewer.</summary>
        public EuclidBoard(Scene scene, double x0, double x1, double y0, double y1, double unit = 1, V3 origin = default, bool ground = false)
        { Scene = scene; Plane = new Plane(scene, x0, x1, y0, y1, unit, unit, origin, ground) { Axes = false, Grid = false, Numbers = false, Board = null }; }

        // ---- what stands on the board
        public EuclidCircle Circle(string colour, double x, double y, double r) { var c = new EuclidCircle(Plane.Circle(colour, x, y, r)) { X = x, Y = y, R = r }; circles.Add(c); return c; }
        /// <summary>A pin that you move with To.</summary>
        public EuclidPin Pin(string name, double x, double y, string colour = Ink) { var p = new EuclidPin(Plane.Spot(colour, x, y, name)) { X = x, Y = y }; Pins.Add(p); return p; }
        /// <summary>A pin on the rim of a circle, at so many degrees.</summary>
        public EuclidPin OnRim(EuclidCircle circle, string name, double degrees, string colour = Ink) { var p = Pin(name, 0, 0, colour); p.Rim = circle; p.Turn = degrees; p.Place(); return p; }
        /// <summary>A pin on the line from one pin towards another, at a distance from the first.</summary>
        public EuclidPin OnLine(EuclidPin from, EuclidPin towards, string name, double along, string colour = Ink) { var p = Pin(name, 0, 0, colour); p.From = from; p.Towards = towards; p.Along = along; p.Place(); return p; }

        /// <summary>Gives a pin on a rim or on a line a grip that works a slider. The slider is the angle, or the distance (or percentage) along the line.</summary>
        public EuclidPin Slide(EuclidPin pin, LabSlider slider, string colour = Red)
        {
            pin.Slider = slider; pin.Place();
            pin.Grip = Plane.Grip(slider.Id, Notation.Words(slider.Label), pin.X, pin.Y, (x, y) =>
            {
                if (pin.Rim != null)
                {
                    double at = Math.Atan2(y - pin.Rim.Y, x - pin.Rim.X) * 180 / Math.PI, best = slider.Min, off = 999;
                    for (int k = -2; k <= 2; k++) { double v = Math.Min(slider.Max, Math.Max(slider.Min, at + 360 * k)), d = Math.Abs(v - at - 360 * k); if (d < off - 1e-9 || Math.Abs(d - off) < 1e-9 && Math.Abs(v - slider.Value) < Math.Abs(best - slider.Value)) { off = d; best = v; } }
                    slider.Set(best);
                }
                else if (pin.From != null) { double ux = pin.Towards.X - pin.From.X, uy = pin.Towards.Y - pin.From.Y, d = Math.Sqrt(ux * ux + uy * uy); if (d > 1e-9) slider.Set(((x - pin.From.X) * ux + (y - pin.From.Y) * uy) / d * (pin.Share ? 100 / d : 1 / pin.Unit)); }
            }, 0, colour);
            pin.Grip.Enabled = () => slider.Enabled() && slider.Visible(); return pin;
        }

        public EuclidBand Band(string colour, params EuclidPin[] pins) { var b = new EuclidBand(Plane.Line(colour), pins); b.Line.Pixels = 4.5; Bands.Add(b); return b; }
        /// <summary>A thin dashed line, for a construction.</summary>
        public EuclidBand Dashed(string colour, params EuclidPin[] pins) { var b = Band(colour, pins); b.Line.Pixels = 3; b.Line.Dashed = true; return b; }
        public EuclidAngle Angle(EuclidPin a, EuclidPin v, EuclidPin c, string colour, Func<string> text = null)
        {
            var n = Plane.Name("", 0, 0, 90, colour); n.Middle = true; n.Pixels = 15; n.Sign.Card = false;
            var g = new EuclidAngle { A = a, V = v, C = c, Colour = colour, Text = text, Label = n, Wedge = Scene.Shape(colour, 0.3, true), Arc = Scene.Shape(colour, 1, true) }; Angles.Add(g); return g;
        }
        /// <summary>1, 2 or 3 small strokes: this line is as long as the others with the same number of strokes.</summary>
        public EuclidMark Equal(EuclidPin a, EuclidPin b, int strokes = 1, string colour = Ink) { var m = new EuclidMark { A = a, B = b, Count = strokes, Shape = Scene.Shape(colour, 1, true) }; marks.Add(m); return m; }
        /// <summary>1 or 2 arrows: this line is parallel to the others with the same number of arrows.</summary>
        public EuclidMark Parallel(EuclidPin a, EuclidPin b, int arrows = 1, string colour = Ink) { var m = Equal(a, b, arrows, colour); m.Arrows = true; return m; }
        public EuclidLength Length(EuclidPin a, EuclidPin b, Func<string> text, string colour = Ink) { var l = new EuclidLength { A = a, B = b, Text = text, Label = Plane.Name("", 0, 0, 90, colour) }; l.Label.Pixels = 14; lengths.Add(l); return l; }
        public EuclidPiece Piece(string colour, params EuclidPin[] pins) { var p = new EuclidPiece { Pins = pins, Colour = colour, Shape = Scene.Shape(colour) }; pieces.Add(p); return p; }
        /// <summary>Lays a model that is 1 unit long, from its origin to the right, between two pins on an upright board. Part is stretched to the length.</summary>
        public void Lay(Prop rod, string part, EuclidPin a, EuclidPin b, double lift = 0)
        {
            var from = Plane.At(a.X, a.Y, lift); rod.At = from; rod.Turn = new V3(0, 0, Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI);
            rod[part].Scale = new V3(Length(a.At, b.At) * Plane.UnitX / rod.Scale, 1, 1);
        }

        // ---- measuring
        /// <summary>The angle at v, from 0° to 180°.</summary>
        public static double Angle((double x, double y) a, (double x, double y) v, (double x, double y) c)
        { double ux = a.x - v.x, uy = a.y - v.y, wx = c.x - v.x, wy = c.y - v.y; return Math.Atan2(Math.Abs(ux * wy - uy * wx), ux * wx + uy * wy) * 180 / Math.PI; }
        public static double Length((double x, double y) a, (double x, double y) b) => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));
        public static (double x, double y) Middle((double x, double y) a, (double x, double y) b) => ((a.x + b.x) / 2, (a.y + b.y) / 2);
        /// <summary>Where the line through a and b meets the line through c and d. It is not a number when they are parallel.</summary>
        public static (double x, double y) Meet((double x, double y) a, (double x, double y) b, (double x, double y) c, (double x, double y) d)
        { double k = (b.x - a.x) * (d.y - c.y) - (b.y - a.y) * (d.x - c.x); if (Math.Abs(k) < 1e-12) return (double.NaN, double.NaN); double t = ((c.x - a.x) * (d.y - c.y) - (c.y - a.y) * (d.x - c.x)) / k; return (a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t); }
        /// <summary>The place on the line through a and b that is nearest to p.</summary>
        public static (double x, double y) Foot((double x, double y) p, (double x, double y) a, (double x, double y) b)
        { double ux = b.x - a.x, uy = b.y - a.y, t = ((p.x - a.x) * ux + (p.y - a.y) * uy) / (ux * ux + uy * uy); return (a.x + ux * t, a.y + uy * t); }
        /// <summary>The circle through three points.</summary>
        public static (double x, double y, double r) Through((double x, double y) a, (double x, double y) b, (double x, double y) c)
        {
            (double, double) Up((double x, double y) p, (double x, double y) q) { var m = Middle(p, q); return (m.x - (q.y - p.y), m.y + (q.x - p.x)); }
            var o = Meet(Middle(a, b), Up(a, b), Middle(b, c), Up(b, c)); return (o.x, o.y, Length(o, a));
        }

        // ---- every step
        /// <summary>Call it at the end of Tick. It moves the pins, measures the angles and writes the names, and the board fills the screen.</summary>
        public void Update()
        {
            if (Fill) Plane.Fill(Top, Bottom, Side);
            foreach (var c in circles) { string key = $"{c.X:R} {c.Y:R} {c.R:R}"; if (key != c.Key) { c.Key = key; c.Line.Points = Plane.Round(c.X, c.Y, c.R).ToArray(); } }
            foreach (var p in Pins) p.Place();
            foreach (var p in Pins)
            {
                p.Spot.To(p.X, p.Y); p.Spot.Visible = p.Visible; if (p.Grip != null) { p.Grip.Visible = p.Visible && p.Slider != null && p.Slider.Visible(); Plane.Put(p.Grip, p.X, p.Y); }
                if (p.Spot.Name != null) p.Spot.Name.Side = p.Side ?? Away(p);
            }
            foreach (var b in Bands) if (b.Visible) b.Line.Points = Stretch(b);
            written.Clear(); foreach (var a in Angles) Draw(a);
            foreach (var m in marks) Draw(m);
            foreach (var l in lengths)
            {
                l.Label.Visible = l.Visible; if (!l.Visible) continue; l.Label.Text = l.Text(); l.Label.To((l.A.X + l.B.X) / 2, (l.A.Y + l.B.Y) / 2);
                l.Label.Side = Math.Round(Math.Atan2(l.B.Y - l.A.Y, l.B.X - l.A.X) * 180 / Math.PI + (l.Other ? -90 : 90));
            }
            foreach (var p in pieces) Draw(p);
        }

        /// <summary>A name stands on the side of the pin where no band goes.</summary>
        double Away(EuclidPin p)
        {
            double sx = 0, sy = 0;
            foreach (var b in Bands) if (b.Visible) for (int i = 0; i < b.Pins.Length; i++) if (b.Pins[i] == p) foreach (int k in new[] { i - 1, i + 1 }) if (k >= 0 && k < b.Pins.Length) { double d = Length(b.Pins[k].At, p.At); if (d > 1e-9) { sx += (b.Pins[k].X - p.X) / d; sy += (b.Pins[k].Y - p.Y) / d; } }
            if (p.Rim != null) { sx += (p.Rim.X - p.X) / p.Rim.R * 1.5; sy += (p.Rim.Y - p.Y) / p.Rim.R * 1.5; }
            return Math.Abs(sx) + Math.Abs(sy) < 0.2 ? 60 : Math.Round(Math.Atan2(-sy, -sx) * 180 / Math.PI / 5) * 5;
        }

        static (double x, double y)[] Stretch(EuclidBand b)
        {
            var at = b.Pins.Select(p => p.At).ToArray(); int n = at.Length; if (n < 2) return at;
            (double, double) Past((double x, double y) from, (double x, double y) end, double by) { double d = Length(from, end); return d < 1e-9 ? end : (end.x + (end.x - from.x) * by / d, end.y + (end.y - from.y) * by / d); }
            var first = Past(at[1], at[0], b.Before); var last = Past(at[n - 2], at[n - 1], b.After); at[0] = first; at[n - 1] = last; return at;
        }

        readonly List<(double x, double y, double w, double h)> written = new List<(double, double, double, double)>();
        void Draw(EuclidAngle g)
        {
            double size = g.Size, px = Plane.UnitX / Plane.Pixel, one = Length(g.V.At, g.A.At) * px, two = Length(g.V.At, g.C.At) * px; bool seen = g.Visible && size > 0.3 && Math.Min(one, two) > 6;
            g.Arc.Visible = seen; g.Wedge.Visible = seen && g.Alpha > 0; g.Label.Visible = seen; if (!seen) return;
            string text = g.Text != null ? g.Text() : Quest.Text.Num(size, g.Places) + "°"; bool square = g.Square && Math.Abs(size - 90) < 1e-6;
            double from = Math.Atan2(g.A.Y - g.V.Y, g.A.X - g.V.X), to = Math.Atan2(g.C.Y - g.V.Y, g.C.X - g.V.X), turn = to - from; while (turn > Math.PI) turn -= 2 * Math.PI; while (turn <= -Math.PI) turn += 2 * Math.PI;
            if (g.Reflex) turn += turn > 0 ? -2 * Math.PI : 2 * Math.PI;
            double reach = Math.Min(g.Reach, Math.Min(one, two) * 0.7), half = Math.Abs(turn) / 2, middle = from + turn / 2;
            g.Arc.Colour = g.Wedge.Colour = g.Colour; g.Wedge.Alpha = g.Alpha; g.Label.Colour = g.Colour; g.Label.Text = text;
            // the name stands outside the arc, and far enough from the pin to lie between the arms
            var box = Notation.Has(text) ? Notation.Line(text, true).Width : Widths.Of(text, true); double w = box * g.Label.Pixels / 2 + 2, h = g.Label.Pixels * 0.55;
            // Try the middle of the corner first, and then places beside it and further out, until the name covers no other angle and no pin.
            double best = double.MaxValue, bx = 0, by = 0, vx = g.V.X * px, vy = g.V.Y * px;
            foreach (double lean in half > 0.4 ? new[] { 0, 0.3, -0.3, 0.55, -0.55 } : new[] { 0.0 }) foreach (double extra in new[] { 0, 10, 20, 32 })
            {
                double at = middle + lean * half, c = Math.Abs(Math.Cos(at)), s = Math.Abs(Math.Sin(at)), off = reach + (g.Arcs - 1) * 4 + 3 + c * w + s * h; if (half < Math.PI / 2) off = Math.Max(off, Math.Min(reach + 46, (s * w + c * h) / Math.Max(0.05, Math.Sin(half))));
                double x = vx + Math.Cos(at) * (off + extra), y = vy + Math.Sin(at) * (off + extra), cost = Math.Abs(lean) * 12 + extra * 0.4;
                foreach (var (ox, oy, ow, oh) in written) cost += 3 * Math.Max(0, w + ow - Math.Abs(x - ox)) * Math.Max(0, h + oh - Math.Abs(y - oy)); foreach (var q in Pins) if (q.Visible && q != g.V) cost += Math.Max(0, w + 7 - Math.Abs(x - q.X * px)) * Math.Max(0, h + 7 - Math.Abs(y - q.Y * px));
                if (cost < best - 1e-9) { best = cost; bx = x; by = y; }
            }
            if (text != "") written.Add((bx, by, w, h)); g.Label.To(bx / px, by / px);
            string key = $"{g.V.X:0.####} {g.V.Y:0.####} {from:0.####} {turn:0.####} {reach:0.#} {Plane.Pixel:R} {g.Arcs} {square}"; if (key == g.Key) return; g.Key = key;
            V3 P(double a, double r, double lift) => Plane.At(g.V.X + Math.Cos(a) * r / px, g.V.Y + Math.Sin(a) * r / px, lift);
            var lines = new List<(V3, V3)>(); var corner = new List<V3> { P(0, 0, 1.5) };
            if (square)
            {
                double r = Math.Min(13, reach); V3 far(double lift) => P(middle, r * Math.Sqrt(2), lift);
                lines.Add((P(from, r, 3), far(3))); lines.Add((far(3), P(to, r, 3))); corner.AddRange(new[] { P(from, r, 1.5), far(1.5), P(to, r, 1.5) });
            }
            else
            {
                int n = Math.Max(4, (int)(Math.Abs(turn) * 180 / Math.PI / 6));
                for (int k = 0; k < g.Arcs; k++) for (int i = 0; i < n; i++) lines.Add((P(from + turn * i / n, reach + 4 * k, 3), P(from + turn * (i + 1) / n, reach + 4 * k, 3)));
                for (int i = 0; i <= n; i++) corner.Add(P(from + turn * i / n, reach, 1.5));
            }
            g.Arc.Strips(lines, 2.2 * Plane.Pixel, Plane.Face); g.Wedge.Set(corner, Enumerable.Range(1, corner.Count - 2).SelectMany(i => new[] { 0, i, i + 1 }));
        }

        void Draw(EuclidMark m)
        {
            double px = Plane.UnitX / Plane.Pixel, d = Length(m.A.At, m.B.At); m.Shape.Visible = m.Visible && d * px > 14; if (!m.Shape.Visible) return;
            string key = $"{m.A.X:0.####} {m.A.Y:0.####} {m.B.X:0.####} {m.B.Y:0.####} {m.At} {m.Count} {Plane.Pixel:R}"; if (key == m.Key) return; m.Key = key;
            double ux = (m.B.X - m.A.X) / d / px, uy = (m.B.Y - m.A.Y) / d / px, x = m.A.X + (m.B.X - m.A.X) * m.At, y = m.A.Y + (m.B.Y - m.A.Y) * m.At; var lines = new List<(V3, V3)>();
            V3 P(double along, double side) => Plane.At(x + ux * along - uy * side, y + uy * along + ux * side, 7);
            for (int i = 0; i < m.Count; i++)
            {
                double at = (i - (m.Count - 1) / 2.0) * (m.Arrows ? 8 : 5);
                if (m.Arrows) { lines.Add((P(at - 5, 6), P(at + 3, 0))); lines.Add((P(at + 3, 0), P(at - 5, -6))); } else lines.Add((P(at, -7), P(at, 7)));
            }
            m.Shape.Strips(lines, 2.4 * Plane.Pixel, Plane.Face);
        }

        void Draw(EuclidPiece p)
        {
            p.Shape.Visible = p.Visible; if (!p.Visible) return; p.Shape.Colour = p.Colour; p.Shape.Alpha = p.Alpha;
            string key = string.Join(" ", p.Pins.Select(q => $"{q.X:0.####},{q.Y:0.####}")) + $"|{p.Thick}|{p.Lift}"; if (key == p.Key) return; p.Key = key;
            int n = p.Pins.Length; var front = p.Pins.Select(q => Plane.At(q.X, q.Y) + Plane.Face * (p.Lift + p.Thick)).ToArray(); var back = front.Select(v => v - Plane.Face * p.Thick).ToArray();
            p.Shape.Fill(front, Plane.Face); var tri = p.Shape.Triangles.ToList(); var at = front.ToList(); int m = tri.Count; at.AddRange(back); for (int i = 0; i < m; i += 3) tri.AddRange(new[] { tri[i] + n, tri[i + 2] + n, tri[i + 1] + n });
            double around = 0; for (int i = 0; i < n; i++) around += V3.Dot(V3.Cross(front[i] - front[0], front[(i + 1) % n] - front[0]), Plane.Face);
            for (int i = 0; i < n; i++)
            {   // each side has its own corners, so that the edges look sharp
                int j = (i + 1) % n, k = at.Count; at.AddRange(new[] { front[i], front[j], back[j], back[i] }); tri.AddRange(around > 0 ? new[] { k, k + 2, k + 1, k, k + 3, k + 2 } : new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
            }
            p.Shape.Set(at, tri);
        }
    }
}
