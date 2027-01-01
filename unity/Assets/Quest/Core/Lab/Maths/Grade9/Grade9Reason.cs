using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The reasons of Grade 9 geometry in full words. A marking guideline takes the words and the usual short forms (corresp ∠s; AB ∥ CD). A learner of
    /// Grade 9 should first write what the reason says. The short forms stand in EuclidReason. Use these in every statement with a reason, and in Working.
    /// </summary>
    public static class Grade9Reason
    {
        public const string Line = "angles on a straight line", Point = "angles around a point", VertOpp = "vertically opposite angles", Sum = "sum of angles of a triangle", Exterior = "exterior angle of a triangle",
            Isosceles = "angles opposite equal sides", EqualAngles = "sides opposite equal angles", Equilateral = "equilateral triangle", Perpendicular = "perpendicular lines", Given = "given";
        /// <summary>The four cases of congruence, and the reasons around congruent and similar triangles.</summary>
        public const string SSS = "SSS", SAS = "SAS", AAS = "AAS", RHS = "RHS", Common = "common side", CommonAngle = "common angle", Congruent = "congruent triangles", Similar = "similar triangles", Equiangular = "all three angles are equal", Proportion = "sides in proportion";
        public const string QuadSum = "sum of angles of a quadrilateral", ParmSides = "opposite sides of a parallelogram", ParmAngles = "opposite angles of a parallelogram", ParmDiags = "diagonals of a parallelogram", RhombusSides = "sides of a rhombus", RhombusDiags = "diagonals of a rhombus", RectDiags = "diagonals of a rectangle", KiteDiags = "diagonals of a kite", KiteSides = "sides of a kite";
        /// <summary>A reason about parallel lines names the lines: Corresp("AB ∥ CD").</summary>
        public static string Corresp(string lines) => "corresponding angles; " + lines;
        public static string Alt(string lines) => "alternate angles; " + lines;
        public static string CoInt(string lines) => "co-interior angles; " + lines;

        static readonly string[] fixedOnes = { Line, Point, VertOpp, Sum, Exterior, Isosceles, EqualAngles, Equilateral, Perpendicular, Given, SSS, SAS, AAS, RHS, Common, CommonAngle, Congruent, Similar, Equiangular, Proportion, QuadSum, ParmSides, ParmAngles, ParmDiags, RhombusSides, RhombusDiags, RectDiags, KiteDiags, KiteSides };
        /// <summary>For tests: a text that may stand in the column Reason.</summary>
        public static bool Accepted(string reason) => fixedOnes.Contains(reason) || new[] { Corresp(""), Alt(""), CoInt("") }.Any(s => reason.StartsWith(s) && reason.Contains("∥") && reason.Length > s.Length);
    }
}
