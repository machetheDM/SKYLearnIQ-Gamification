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

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Coverage()
    {
        yield return ("grade 10: the coverage table and the Grade 10 items agree, and the reciprocal ratios are read", () =>
        {
            var folder = new System.IO.DirectoryInfo(Environment.GetEnvironmentVariable("SKYLEARN_ROOT") ?? AppContext.BaseDirectory);
            while (folder != null && !System.IO.File.Exists(System.IO.Path.Combine(folder.FullName, "docs", "atp-coverage-maths-grade-10.md"))) folder = folder.Parent;
            if (folder == null) throw new Exception("docs/atp-coverage-maths-grade-10.md was not found");
            var named = System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(System.IO.Path.Combine(folder.FullName, "docs", "atp-coverage-maths-grade-10.md")), @"`([a-z0-9]+(-[a-z0-9]+)+)`")
                .Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value).Distinct().ToArray();
            var real = Catalogue.All.Select(make => make()).Where(e => e is IGrade10 || Grades.AlsoGrade10.ContainsKey(e.Id)).Select(e => e.Id).ToArray();
            var wrong = named.Except(real).Select(x => x + " isn't a Grade 10 item").Concat(real.Except(named).Select(x => x + " isn't in the table")).ToArray();
            if (wrong.Length > 0) throw new Exception("docs/atp-coverage-maths-grade-10.md: " + string.Join(", ", wrong));
            // cosec, sec and cot, as learners type them, and the word "second" stays letters
            foreach (var (text, v) in new[] { ("sec 60°", 2.0), ("cosec 30°", 2.0), ("cot 45°", 1.0), ("cosec^2 45°", 2.0), ("2sec(30° + 30°) - cot 45°", 3.0), ("sec^2 30° - tan^2 30°", 1.0) })
                Is(Math.Abs(Expr.Read(text).Value - v) < 1e-9, text + " is " + v);
            Is(double.IsNaN(Expr.Read("cot 0°").Value) && double.IsNaN(Expr.Read("sec 90°").Value), "cot 0° and sec 90° are undefined");
            Is(Lexer.Read("cosec x").Count(t => t.Kind == TokenKind.Name) == 1 && Lexer.Read("sec").Count(t => t.Kind == TokenKind.Name) == 1 && Lexer.Read("second").All(t => t.Kind == TokenKind.Letter), "cosec and sec are names, second is letters");
        });
    }
}
