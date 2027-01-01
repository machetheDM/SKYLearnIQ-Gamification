using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>
    /// docs/atp-coverage-maths.md, and the file of each grade below 12, may only name items that exist, and every item must have a place in it. An id that is
    /// planned has a star after it, and loses the star when the item is built.
    /// </summary>
    public static System.Collections.Generic.IEnumerable<(string, Action)> MathsCoverage()
    {
        yield return ("maths: the coverage table and the catalogue agree", () => Covers("atp-coverage-maths.md", e => e.Subject == "Mathematics" && e.SchoolGrade == 12));
        foreach (var shelf in MathsShelves.All) yield return ($"maths grade {shelf.Grade}: the coverage table and the shelf agree", () => Covers($"atp-coverage-maths-grade-{shelf.Grade}.md", shelf.Has));
    }

    static void Covers(string file, Func<Experiment, bool> belongs)
    {
        var folder = new DirectoryInfo(Environment.GetEnvironmentVariable("SKYLEARN_ROOT") ?? AppContext.BaseDirectory);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "docs", file))) folder = folder.Parent;
        if (folder == null) throw new Exception("docs/" + file + " was not found");
        var all = Regex.Matches(File.ReadAllText(Path.Combine(folder.FullName, "docs", file)), @"`([a-z0-9-]+)`(\\\*)?").Cast<Match>().Where(m => m.Groups[1].Value != "exam-" && m.Groups[1].Value != "example").ToArray();
        var built = all.Where(m => !m.Groups[2].Success).Select(m => m.Groups[1].Value).Distinct().ToArray(); var planned = all.Where(m => m.Groups[2].Success).Select(m => m.Groups[1].Value).Distinct().ToArray();
        var real = Catalogue.All.Select(make => make()).Where(belongs).Select(e => e.Id).ToArray();
        var wrong = built.Except(real).Select(x => x + " doesn't exist").Concat(real.Except(built).Select(x => x + (planned.Contains(x) ? " still has a star" : " isn't in the table"))).Concat(planned.Intersect(built).Select(x => x + " has a star in one place only")).ToArray();
        if (wrong.Length > 0) throw new Exception("docs/" + file + ": " + string.Join(", ", wrong));
    }
}
