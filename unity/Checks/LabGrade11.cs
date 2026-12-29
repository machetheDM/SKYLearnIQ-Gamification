using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade11()
    {
        yield return ("grade 11 shelf: every item exists, stands under a topic of the Grade 11 ATP, and Mathematics stays on Grade 12", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var kv in Grades.AlsoGrade11)
            {
                Is(all.Any(e => e.Id == kv.Key), "the Grade 11 shelf names " + kv.Key + ", which exists");
                Is(Grades.Grade11Topics.Contains(kv.Value), kv.Key + ": the topic " + kv.Value + " is in the Grade 11 ATP");
            }
            foreach (var e in all)
            {
                var g = Grades.Of(e);
                if (e.Subject == "Mathematics") Is(g.SequenceEqual(new[] { 12 }), e.Id + " is Grade 12 only");
                if (e is IGrade11) Is(Grades.Grade11Topics.Contains(e.Topic) && !Grades.AlsoGrade11.ContainsKey(e.Id), e.Id + ": a Grade 11 item has a Grade 11 topic");
                if (Grades.On(e, 11)) Is(Grades.Grade11Topics.Contains(Grades.TopicIn(e, 11)), e.Id + ": its Grade 11 topic is in the ATP");
                else Is(Grades.TopicIn(e, 12) == e.Topic, e.Id + ": the Grade 12 topic is its own");
            }
            Is(all.Count(e => Grades.On(e, 11)) >= 40, "the shelf has the items already in the lab");
        });
    }
}
