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
        /// <summary>A reason about parallel lines names the lines: Corresp("AB ∥ CD").</summary>
        public static string Corresp(string lines) => "corresponding angles; " + lines;
        public static string Alt(string lines) => "alternate angles; " + lines;
        public static string CoInt(string lines) => "co-interior angles; " + lines;

        static readonly string[] fixedOnes = { Line, Point, VertOpp, Sum, Exterior, Isosceles, EqualAngles, Equilateral, Perpendicular, Given };
        /// <summary>For tests: a text that may stand in the column Reason.</summary>
        public static bool Accepted(string reason) => fixedOnes.Contains(reason) || new[] { Corresp(""), Alt(""), CoInt("") }.Any(s => reason.StartsWith(s) && reason.Contains("∥") && reason.Length > s.Length);
    }
}
