// Prints every experiment and exam problem with its questions, to read or search: dotnet run --project tools/content [words] > content.txt
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

static class ContentText
{
    static string Plain(string s) => Regex.Replace(s ?? "", "<.*?>", "").Replace("\n", " ");

    static void Maths(Question q)
    {
        string T(string s) => Plain(Notation.Words(s));
        Console.WriteLine($"  Q{q.Number} [{q.Concept}] (marks {q.Marks}, level {q.Level}) {T(q.Ask)}");
        for (int i = 0; i < q.Options.Length; i++) Console.WriteLine($"     {((q.Rights ?? new[] { q.Right }).Contains(i) ? "+" : "-")} {T(q.Options[i])}");
        if (q.Reply != null) Console.WriteLine("     = " + q.Reply.Model + "\n     " + string.Join(" // ", q.Working().Select(T)));
        if (q.Steps != null) Console.WriteLine("     " + string.Join(" // ", q.Steps.Lines.Select(T)) + (q.Steps.Extra.Length > 0 ? "   NOT: " + string.Join(" // ", q.Steps.Extra.Select(T)) : ""));
        if (q.Gaps != null) { foreach (var r in q.Gaps.Rows) Console.WriteLine("     " + T(r)); for (int i = 0; i < q.Gaps.All.Length; i++) Console.WriteLine($"     [{i}] + {T(q.Gaps.All[i].Options[q.Gaps.All[i].Right])}   not: {string.Join(" / ", q.Gaps.All[i].Options.Where((_, k) => k != q.Gaps.All[i].Right).Select(T))}"); }
        foreach (var s in q.Slips) Console.WriteLine($"     slip {s.Code} {(s.Typed != null ? s.Typed() : s.Option >= 0 ? T(q.Options[s.Option]) : "")}: {T(s.Help)}");
        Console.WriteLine("     why: " + T(q.Why));
    }

    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "models")
        {   // the models that one subject uses, for web/build.sh
            Console.WriteLine(string.Join(" ", Catalogue.All.Where(make => make().Subject == args[1]).SelectMany(make => Enumerable.Range(1, 8).Select(seed => { var e = make(); e.Start(seed); return e; })).SelectMany(e => { return e.Scene.Props.Select(p => p.Model.Name).Append(e.Scene.Room); }).Where(n => n != "").Distinct()));
            return;
        }
        if (args.Length == 2 && args[0] == "models-maths-grade")
        {   // the models that one grade's Mathematics shelf uses, for web/build.sh
            int g = int.Parse(args[1]);
            Console.WriteLine(string.Join(" ", Catalogue.All.Where(make => { var x = make(); return x.Subject == "Mathematics" && MathsGrades.On(x, g); }).SelectMany(make => Enumerable.Range(1, 8).Select(seed => { var e = make(); e.Start(seed); return e; })).SelectMany(e => { return e.Scene.Props.Select(p => p.Model.Name).Append(e.Scene.Room); }).Where(n => n != "").Distinct()));
            return;
        }
        foreach (var make in Catalogue.All)
        {
            var e = make(); if (args.Length > 0 && !args.Any(a => (e.Subject + " " + e.Topic + " " + e.Id).Contains(a))) continue; e.Start(3);
            Console.WriteLine($"\n### {e.Subject} | {e.Topic} | {e.Kind} | {e.Id} | {e.Title}\nAim: {Plain(e.Aim)}");
            Console.WriteLine(e is ExamProblem x ? "Problem: " + Plain(string.Join(" ", x.Problem)) : "Method: " + Plain(string.Join(" ", e.Method)));
            foreach (var q in e.Questions)
            {
                if (e.Subject == "Mathematics") { Maths(q); continue; }
                Console.WriteLine($"  Q{q.Number} [{q.Concept}] {Plain(q.Ask)}");
                for (int i = 0; i < q.Options.Length; i++) Console.WriteLine($"     {((q.Rights ?? new[] { q.Right }).Contains(i) ? "+" : "-")} {Plain(q.Options[i])}");
                if (q.IsNumber) Console.WriteLine($"     = {q.Answer():0.####} {Plain(q.Unit)}");
                Console.WriteLine("     why: " + Plain(q.Why));
            }
        }
    }
}
