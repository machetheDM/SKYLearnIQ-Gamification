using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10()
    {
        yield return ("grade 10 shelf: every item exists, is Mathematics, and stands under a topic of the Grade 10 papers", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var kv in Grades.AlsoGrade10)
            {
                Is(all.Any(e => e.Id == kv.Key && e.Subject == "Mathematics"), "the Grade 10 shelf names " + kv.Key + ", a Mathematics item that exists");
                Is(Grades.Grade10Topics.Contains(kv.Value), kv.Key + ": the topic " + kv.Value + " is in the Grade 10 papers");
            }
            foreach (var e in all)
            {
                if (e.Subject != "Mathematics") Is(Grades.Of(e).SequenceEqual(new[] { 12 }), e.Id + " is Grade 12 only");
                if (e is IGrade10) Is(e.Subject == "Mathematics" && Grades.Grade10Topics.Contains(e.Topic) && !Grades.AlsoGrade10.ContainsKey(e.Id), e.Id + ": a Grade 10 item has a Grade 10 topic");
                if (Grades.On(e, 10))
                {
                    Is(Grades.Grade10Topics.Contains(Grades.TopicIn(e, 10)), e.Id + ": its Grade 10 topic is in the papers");
                    Is(Grades.PaperIn(e, 10) == (Grades.Grade10Paper1.Contains(Grades.TopicIn(e, 10)) ? 1 : 2), e.Id + ": its Grade 10 paper");
                }
                if (Grades.On(e, 12)) Is(Grades.TopicIn(e, 12) == e.Topic && Grades.PaperIn(e, 12) == e.PaperNumber, e.Id + ": the Grade 12 topic and paper are its own");
            }
            Is(all.Count(e => Grades.On(e, 10)) >= Grades.AlsoGrade10.Count, "the shelf has the items already in the lab");
        });
    }
}
