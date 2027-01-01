using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The Grade 11 Mathematics shelf: see docs/mathematics-grade-11-plan.md.</summary>
    public static IEnumerable<(string, Action)> MathsGrade11()
    {
        yield return ("maths grade 11 shelf: every item exists, is Mathematics, and stands under a Grade 11 topic; calculus stays on Grade 12", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            var topics = MathsGrades.Topics(11);
            Is(!topics.Contains(MathsTopic.Calculus), "Grade 11 has no calculus");
            foreach (var id in MathsGrades.Also[11])
            {
                var e = all.FirstOrDefault(x => x.Id == id);
                Is(e != null, "the Grade 11 shelf names " + id + ", which exists");
                if (e == null) continue;
                Is(e.Subject == "Mathematics" && !(e is IMathsGrade), id + " is a Grade 12 Mathematics item");
                Is(topics.Contains(e.Topic), id + ": its topic " + e.Topic + " has a place in Grade 11");
            }
            foreach (var e in all)
            {
                var g = MathsGrades.Of(e);
                if (e.Subject != "Mathematics") Is(g.SequenceEqual(new[] { 12 }), e.Id + " is not on a Mathematics grade shelf");
                if (e is IMathsGrade m) Is(g.SequenceEqual(new[] { m.Grade }) && MathsGrades.Topics(m.Grade).Contains(e.Topic), e.Id + ": an item of one grade has a topic of that grade");
            }
            foreach (var t in topics) Is(MathsGrades.TopicName(t, 11) != "", t + " has a Grade 11 name");
            Is(MathsGrades.TopicName(MathsTopic.Patterns, 11) == "Number patterns" && MathsGrades.TopicName(MathsTopic.Calculus, 12) == MathsTopic.Calculus, "names of topics");
            Is(all.Count(e => MathsGrades.On(e, 11)) >= 70, "the shelf has the items already in the lab");
            foreach (var t in topics) Is(all.Any(e => MathsGrades.On(e, 11) && e.Topic == t), "the Grade 11 shelf has something for " + t);
        });

        yield return ("maths grade 11 shelf: no question asks Grade 12 work (double and compound angles, logarithms, annuities, derivatives, series, similarity, circles in the plane)", () =>
        {
            // Words that only Grade 12 work uses. "sin 2x = ..." as an equation is Grade 11, so a double angle is looked for by its formula. σ is the standard deviation, and x² + y² = 25 may stand in simultaneous equations.
            var grade12 = new Regex(@"double angle formula|compound angle|cos ?\(x ?[−-] ?y\)|sin ?\(x ?[+−-] ?y\)|\blog\b|log_|annuit|instalment|sinking fund|derivative|f′|first principles|S_n|S_∞|sigma notation|Σ|geometric (sequence|series)|similar triangles|equiangular|proportion theorem|equation of the circle|centre and radius|factorial|regression|correlation", RegexOptions.IgnoreCase);
            var wrong = new List<string>();
            foreach (var make in Catalogue.All)
            {
                var first = make(); if (!MathsGrades.On(first, 11)) continue;
                foreach (int seed in new[] { 1, 2, 3, 7 })
                {
                    var e = make(); e.Start(seed);
                    foreach (var q in e.Questions)
                    {
                        string text = string.Join(" ", new[] { q.Concept, q.Ask, q.Why }.Concat(q.Options));
                        var hit = grade12.Match(text);
                        if (hit.Success) wrong.Add($"{e.Id} (seed {seed}) \"{q.Concept}\": {hit.Value}");
                    }
                }
            }
            if (wrong.Count > 0) throw new Exception("Grade 12 work on the Grade 11 shelf: " + string.Join("; ", wrong.Distinct().Take(20)));
        });
    }
}
