// Prints every experiment and exam problem with its questions, to read or search: dotnet run --project tools/content > content.txt
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

static class ContentText
{
    static string Plain(string s) => Regex.Replace(s ?? "", "<.*?>", "").Replace("\n", " ");

    static void Main()
    {
        foreach (var make in Catalogue.All)
        {
            var e = make(); e.Start(3);
            Console.WriteLine($"\n### {e.Subject} | {e.Topic} | {e.Kind} | {e.Id} | {e.Title}\nAim: {Plain(e.Aim)}");
            Console.WriteLine(e is ExamProblem x ? "Problem: " + Plain(string.Join(" ", x.Problem)) : "Method: " + Plain(string.Join(" ", e.Method)));
            foreach (var q in e.Questions)
            {
                Console.WriteLine($"  Q{q.Number} [{q.Concept}] {Plain(q.Ask)}");
                for (int i = 0; i < q.Options.Length; i++) Console.WriteLine($"     {((q.Rights ?? new[] { q.Right }).Contains(i) ? "+" : "-")} {Plain(q.Options[i])}");
                if (q.IsNumber) Console.WriteLine($"     = {q.Answer():0.####} {Plain(q.Unit)}");
                Console.WriteLine("     why: " + Plain(q.Why));
            }
        }
    }
}
