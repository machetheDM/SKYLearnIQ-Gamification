using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RecreatePhoto()
    {
        yield return ("photoelectric-recreate-graph: the lines are parallel, each metal has its own threshold, and the brightness changes nothing", () =>
        {
            for (int m = 0; m < RecreatePhotoGraph.MetalCount; m++)
            {
                double f0 = RecreatePhotoGraph.Threshold(m); Is(f0 > 4 && f0 < 12, $"f0 {f0}");
                Close(RecreatePhotoGraph.Energy(m, f0 + 2) - RecreatePhotoGraph.Energy(m, f0 + 1), 0.663, 1e-9, "gradient h");
                Is(RecreatePhotoGraph.Energy(m, f0 - 0.5) == 0, "nothing below the threshold");
                if (m > 0) Is(f0 > RecreatePhotoGraph.Threshold(m - 1) + 0.3, "thresholds far enough apart to read");
            }
            for (int seed = 1; seed <= 3; seed++)
            {
                var b = new Bench("photoelectric-recreate-graph", seed); var e = (RecreatePhotoGraph)b.E; string[] names = { "Caesium", "Sodium", "Calcium", "Zinc" };
                for (int round = 0; round < 5; round++)
                {
                    var t = e.Target; b.Press("draw"); Is(e.Message.StartsWith("First choose"), e.Message);
                    b.Pick("metal", names[(t[0] + 1) % 4]); if (e.Free[1]) b.Pick("bright", "Dim");
                    b.Press("draw").Until(() => !e.Running); Is(e.Message.Contains("threshold frequency") && !e.Matched, e.Message);
                    b.Pick("metal", names[t[0]]); if (e.Free[1]) b.Pick("bright", t[1] == 0 ? "Bright" : "Dim");
                    b.Press("draw").Until(() => !e.Running); Is(e.Matched && (!e.Free[1] || e.Message.Contains("still matches")), e.Message);
                    b.Pick("gradient", "The work function").Pick("crossing", "The threshold frequency"); b.E.Record(); Is(e.Message.Contains("in front of f"), e.Message);
                    b.Pick("gradient", "Planck's constant, h").Record(); b.Press("next");
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
