// Tests of the Mathematics exam problems of the topic Finance. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamFinance()
    {
        yield return ("exam-finance-home-loan: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-home-loan", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; double part = NumbersList(e.Problem[0])[0] / 100, i = NumbersList(e.Problem[1])[0] / 1200; var plan = NumbersList(e.Problem[2]);
                // The largest loan is 0 after the last instalment, and the deposit is the right part of the price.
                double loan = Seek(p => Periods(p, i, (int)plan[1] * 12, -plan[0]), 0, 1000, 5e6); Cents(b.Q("The deposit is a part of the price"), part * Seek(p => p - part * p, loan, 0, 1e7), at + ": the deposit");
                var q = NumbersList(b.Q("How many payments a loan needs").Ask); double price = q[0], deposit = q[1], x = q[2], P = price - deposit; Is(deposit >= part * price && price < Seek(p => p - part * p, loan, 0, 1e7), at + ": the bank and the plan allow this house");
                (int n, double paid) Pay(int month, double extra) { decimal owed = (decimal)P, sum = 0; int n = 0; while (owed > 0.004m) { owed += owed * (decimal)i; decimal pay = Math.Min(owed, (decimal)x); owed -= pay; sum += pay; n++; if (n == month) { owed -= (decimal)extra; sum += (decimal)extra; } Is(n < 400, "the loan ends"); } return (n, (double)sum); }
                var plain = Pay(0, 0); Close(Typed(b.Q("How many payments a loan needs")), plain.n, 0, at + ": payments");
                var o = NumbersList(b.Q("The balance after some years").Ask); int k = (int)o[^1]; Is(k == 12 * o[^2], at + ": months"); Cents(b.Q("The balance after some years"), Periods(P, i, k, -x), at + ": balance");
                var m = NumbersList(b.Q("An extra payment ends the loan earlier").Ask); Is(m[0] == k && m[2] == x, at + ": the same loan"); var early = Pay(k, m[1]); Close(Typed(b.Q("An extra payment ends the loan earlier")), plain.n - early.n, 0, at + ": months earlier");
                var why = b.Q("Why an early extra payment helps more"); var late = Pay((int)NumbersList(why.Ask)[1] * 12, m[1]); Is(late.n > early.n && late.paid > early.paid && late.n <= plain.n, at + ": a later extra payment"); Is(why.Options[why.Right].Contains("ends later") && why.Options[why.Right].Contains("more interest"), "the right option");
                // Show gives nothing away, and Prove agrees with the answers.
                foreach (var s in e.Questions) { s.Show(); b.Wait(0.02); Is(b.Read("Still owed") == "?", "Show hides the amount"); Is(!e.Message.Contains($"{plain.n}"), "Show hides the number"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%");
                b.Q("The balance after some years").Prove(); b.Wait(0.02); Is(b.Read("Still owed") == b.Q("The balance after some years").Reply.Model, at + ": the scene shows the balance"); b.Q("An extra payment ends the loan earlier").Prove(); b.Wait(0.02); Is(b.Read("Number of payments") == $"{early.n}" && b.Read("Still owed") == "R0,00", at + ": the scene shows the end"); why.Prove(); b.Wait(0.02); Is(b.Read("Number of payments") == $"{late.n}", at + ": the later payment in the scene");
            }
        });
        yield return ("exam-finance-home-loan: a wrong balance or number of payments is followed", () =>
        {
            for (int seed = 1; seed <= 20; seed++) for (int kind = 0; kind < 2; kind++)
            {
                var b = new Bench("exam-finance-home-loan", seed); var e = (ExamProblem)b.E; double i = NumbersList(e.Problem[1])[0] / 1200; var m = NumbersList(b.Q("An extra payment ends the loan earlier").Ask); int all = (int)Typed(b.Q("How many payments a loan needs")); double owed = Typed(b.Q("The balance after some years"));
                var first = b.Q(kind == 0 ? "How many payments a loan needs" : "The balance after some years"); if (kind == 0) all += 7; else owed = Math.Round(owed * 0.9); for (int t = 0; t < 2; t++) first.Type($"{(kind == 0 ? all : owed)}"); Is(first.Closed && first.Got == 0, "a wrong answer"); double left = owed - m[1]; int n = 0; while (left > 0.004) { left += left * i - m[2]; n++; }
                var q = b.Q("An extra payment ends the loan earlier"); q.Type($"{all - m[0] - n}"); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {all - m[0] - n} should follow, but {q.Feedback}");
            }
        });
    }
}
