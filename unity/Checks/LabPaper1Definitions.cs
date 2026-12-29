using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Paper1Laws()
    {
        yield return ("Paper 1 laws drill: the 23 asked statements, 67 times in 8 sittings, each with two key words and wrong words that differ", () =>
        {
            Is(Paper1Definitions.Asked.Length == 23 && Paper1Definitions.Asked.Sum(t => t.Asked) == 67, "23 statements, asked 67 times");
            Is(Paper1Definitions.Asked.All(t => t.Asked <= Paper1Definitions.Sittings), "no statement is asked more often than there were sittings");
            Is(Paper1Definitions.All.Select(t => t.Name).Distinct().Count() == Paper1Definitions.All.Length, "every name is different");
            foreach (var t in Paper1Definitions.All)
            {
                Is(t.Wrong1.Length == 2 && t.Wrong2.Length == 2 && !t.Wrong1.Contains(t.Key1) && !t.Wrong2.Contains(t.Key2) && t.Wrong1.Distinct().Count() == 2 && t.Wrong2.Distinct().Count() == 2, t.Name);
                Is(t.Text.EndsWith(".") && !t.Hidden.Contains(t.Key1) && !t.Hidden.Contains(t.Key2) && !t.Text.Contains("  "), t.Name + " reads as a sentence, and hides its key words");
                Is(Paper1Definitions.Groups.Contains(t.Group), t.Name + " is in a group");
            }
            string P(string n) => Paper1Definitions.Phrase(Paper1Definitions.All.First(t => t.Name == n));
            Is(P("Newton's second law") == "Newton's second law" && P("Work function") == "the work function" && P("Projectile") == "a projectile" && P("Emf") == "emf"
               && P("Doppler effect") == "the Doppler effect" && P("Principle of conservation of linear momentum") == "the principle of conservation of linear momentum"
               && P("Non-conservative force") == "a non-conservative force" && P("rms current") == "the rms current" && P("Electric field at a point") == "the electric field at a point", "the terms read well in a sentence");
            Is(Paper1Definitions.All.First(t => t.Name == "Doppler effect").IsLaw && !Paper1Definitions.All.First(t => t.Name == "Work function").IsLaw && Paper1Definitions.All.First(t => t.Name == "Work-energy theorem").IsLaw, "laws are stated, terms are defined");
            var b = new Bench("paper1-definitions", 4);
            Is(b.E.Questions.Count(q => q.Gaps != null) == 23, "one question for each statement that was asked");
            Is(b.E.Questions.First().Concept == "State: Doppler effect", "the most asked comes first");
            Is(b.E.Subject == "Physics" && Catalogue.All.Count(m => m().Id == "paper1-definitions") == 1, "the drill is in the catalogue once");
        });
        yield return ("Paper 1 laws drill: Test me hides the key words of an asked statement, and Show brings them back", () =>
        {
            var b = new Bench("paper1-definitions", 7); var e = (Paper1Definitions)b.E;
            for (int i = 0; i < 15; i++)
            {
                b.Press("test"); var t = e.Now;
                Is(e.Hidden && t.Asked > 0 && !b.E.Scene.Signs.Any(s => s.Visible && s.Text.Replace("\n", " ").Contains(t.Key2)), t.Name + " is tested with its key words hidden");
                b.Press("hide"); Is(!e.Hidden && b.E.Scene.Signs.Any(s => s.Visible && s.Text.Replace("\n", " ").Contains(t.Key2)), t.Name + " shows its key words");
            }
            b.Pick("group", Paper1Definitions.Groups[3]).Pick("term3", "Ohm's law"); Is(e.Now.Name == "Ohm's law", "a law can be chosen");
        });
    }
}
