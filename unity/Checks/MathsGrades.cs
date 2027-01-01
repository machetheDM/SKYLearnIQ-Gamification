using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

/// <summary>The shelves of the grades below Grade 12: see Maths/Shelves.cs. A new grade is tested here without more code.</summary>
public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsGrades()
    {
        foreach (var shelf in MathsShelves.All)
            yield return ($"maths grade {shelf.Grade}: every item stands once under a topic of the shelf, and none is in the lab of Grade 12 by accident", () =>
            {
                var all = Catalogue.All.Select(make => make()).ToList(); var own = shelf.Items.Select(make => make()).ToList();
                Is(shelf.Topics.Select(t => t.Name).Distinct().Count() == shelf.Topics.Length && shelf.Topics.All(t => t.Paper is 1 or 2), "the topics differ, and each has a paper");
                foreach (var e in own) { Is(e.SchoolGrade == shelf.Grade && e.Subject == "Mathematics", e.Id + " says its grade"); Is(shelf.Order(e.Topic) >= 0, e.Id + ": its topic " + e.Topic + " is on the shelf"); Is(!shelf.Also.ContainsKey(e.Id), e.Id + " is not also borrowed"); }
                foreach (var kv in shelf.Also) { var e = all.FirstOrDefault(x => x.Id == kv.Key); Is(e != null && e.SchoolGrade == 12 && e.Subject == "Mathematics", kv.Key + " is a Grade 12 Mathematics item"); Is(shelf.Order(kv.Value) >= 0, kv.Key + ": the topic " + kv.Value + " is on the shelf"); }
                Is(all.Count(e => e.SchoolGrade == shelf.Grade) == own.Count, "the catalogue has every item of the shelf");
            });
        yield return ("maths grades: every item has a place, and a lab shows an item once", () =>
        {
            foreach (var make in Catalogue.All)
            {
                var e = make(); var places = MathsShelves.Places(e).ToArray();
                Is(places.Length > 0 && places.Select(p => p.Field).Distinct().Count() == places.Length, e.Id + " stands once in each of its labs");
                Is(places[0].Field == (e.Subject == "Mathematics" ? MathsShelves.FieldOf(e.SchoolGrade) : "Physical Sciences") && places[0].Topic == e.Topic && places[0].Paper == e.PaperNumber, e.Id + ": its own lab comes first");
            }
        });
        yield return ("maths grades: the progress of Grade 12 does not take in an item of another grade", () =>
        {
            foreach (var shelf in MathsShelves.All)
                foreach (var make in shelf.Items) { var e = make(); e.Start(4); foreach (var q in e.Questions) Bench.Answer(q); Is(e.Questions.All(q => q.Closed) && new Progress().Add(e, new DateTime(2027, 2, 1)) == null, e.Id + " stays out of the stars of Grade 12"); }
        });
    }
}
