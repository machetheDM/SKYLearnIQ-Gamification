using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10()
    {
        yield return ("grade 10 shelf: every item exists, stands under a topic of the Grade 10 ATP, and Mathematics stays on Grade 12", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var kv in Grades.AlsoGrade10)
            {
                Is(all.Any(e => e.Id == kv.Key), "the Grade 10 shelf names " + kv.Key + ", which exists");
                Is(Grades.Grade10Topics.Contains(kv.Value), kv.Key + ": the topic " + kv.Value + " is in the Grade 10 ATP");
            }
            Is(Grades.Grade10Topics.Distinct().Count() == Grades.Grade10Topics.Length, "each Grade 10 topic is named once");
            foreach (var e in all)
            {
                var g = Grades.Of(e);
                Is(g.Length > 0 && g.Distinct().Count() == g.Length, e.Id + ": its grades are listed once each");
                if (e.Subject == "Mathematics") Is(g.SequenceEqual(new[] { 12 }), e.Id + " is Grade 12 only");
                if (e is IGrade10) Is(Grades.Grade10Topics.Contains(e.Topic) && !Grades.AlsoGrade10.ContainsKey(e.Id) && !(e is IGrade11), e.Id + ": a Grade 10 item has a Grade 10 topic");
                if (Grades.On(e, 10)) Is(Grades.Grade10Topics.Contains(Grades.TopicIn(e, 10)), e.Id + ": its Grade 10 topic is in the ATP");
                if (!(e is IGrade10) && !(e is IGrade11)) Is(Grades.On(e, 12) && Grades.TopicIn(e, 12) == e.Topic, e.Id + ": a Grade 12 item keeps its own topic on Grade 12");
            }
            Is(Grades.On(all.First(e => e.Id == "mole-road-map"), 10) && Grades.On(all.First(e => e.Id == "mole-road-map"), 11), "an item can stand on the Grade 10 and the Grade 11 shelf");
            Is(all.Count(e => Grades.On(e, 10)) >= 7, "the shelf has the items already in the lab");
        });
    }
}
