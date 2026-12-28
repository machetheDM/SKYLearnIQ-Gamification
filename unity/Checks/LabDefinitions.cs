using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Definitions()
    {
        yield return ("definitions drill: the nine asked definitions, each with two key words and wrong words that differ", () =>
        {
            Is(AcidsDefinitions.Asked.Length == 9 && AcidsDefinitions.Asked.Sum(t => t.Asked) == 15, "nine definitions, asked 15 times in 14 sittings");
            foreach (var t in AcidsDefinitions.All)
            {
                Is(t.Wrong1.Length == 2 && t.Wrong2.Length == 2 && !t.Wrong1.Contains(t.Key1) && !t.Wrong2.Contains(t.Key2), t.Name);
                Is(t.Text.EndsWith(".") && !t.Hidden.Contains(t.Key1), t.Name + " reads as a sentence, and hides its key words");
            }
            Is(AcidsDefinitions.Phrase(AcidsDefinitions.All[0]) == "an Arrhenius acid" && AcidsDefinitions.Phrase(AcidsDefinitions.All.First(t => t.Name == "Dilute acid")) == "a dilute acid", "the terms read well in a sentence");
            var b = new Bench("acids-definitions", 4); var e = (AcidsDefinitions)b.E;
            Is(b.E.Questions.Count(q => q.Gaps != null) == 9, "one question for each definition that was asked");
        });
        yield return ("definitions drill: Test me hides the key words of an asked term, and Show brings them back", () =>
        {
            var b = new Bench("acids-definitions", 4); var e = (AcidsDefinitions)b.E;
            for (int i = 0; i < 12; i++)
            {
                b.Press("test"); var t = e.Now;
                Is(e.Hidden && t.Asked > 0 && !b.E.Scene.Signs.Any(s => s.Visible && s.Text.Contains(t.Key2)), t.Name + " is tested with its key words hidden");
                b.Press("hide"); Is(!e.Hidden && b.E.Scene.Signs.Any(s => s.Visible && s.Text.Contains(t.Key2)), t.Name + " shows its key words");
            }
            b.Pick("group", AcidsDefinitions.Groups[2]).Pick("term2", "End point"); Is(e.Now.Name == "End point", "a term can be chosen");
        });
    }
}
