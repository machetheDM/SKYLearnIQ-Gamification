using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    public static System.Collections.Generic.IEnumerable<(string, Action)> AtpCoverage() { yield return ("atp coverage table: every activity has a place", AtpTable); }

    /// <summary>docs/atp-coverage.md may only name activities that exist, and every activity must have a place in it.</summary>
    static void AtpTable()
    {
        var folder = new DirectoryInfo(Environment.GetEnvironmentVariable("SKYLEARN_ROOT") ?? AppContext.BaseDirectory);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "docs", "atp-coverage.md"))) folder = folder.Parent;
        if (folder == null) throw new Exception("docs/atp-coverage.md was not found");
        var named = Regex.Matches(File.ReadAllText(Path.Combine(folder.FullName, "docs", "atp-coverage.md")), "`([a-z0-9-]+)`").Cast<Match>().Select(m => m.Groups[1].Value).Where(x => x != "exam-").Distinct().ToArray();
        var real = Catalogue.All.Select(make => make()).Where(e => e.Subject != "Mathematics").Select(e => e.Id).ToArray();
        var wrong = named.Except(real).Select(x => x + " doesn't exist").Concat(real.Except(named).Select(x => x + " isn't in the table")).ToArray();
        if (wrong.Length > 0) throw new Exception("docs/atp-coverage.md: " + string.Join(", ", wrong));
    }
}
