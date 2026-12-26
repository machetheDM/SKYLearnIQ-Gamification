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
        yield return ("exam-finance-sinking-fund: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-sinking-fund", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var q = NumbersList(e.Problem[0]); double cost = q[0], sale = q[2], rises = NumbersList(e.Problem[1])[0]; int years = (int)q[1]; q = NumbersList(e.Problem[2]); int gap = (int)q[0]; double i = q[1] / 1200;
                Close(Typed(b.Q("The rate of depreciation")), Seek(r => Periods(cost, -r / 100, years), sale, 1, 60), 0.0051, at + ": depreciation"); double price = Periods(cost, rises / 100, years); Cents(b.Q("The price of the new taxi"), price, at + ": the price");
                // The fund as a bank keeps it: interest every month, a deposit in month 0 and up to the last one, and a withdrawal at the end of a year.
                double End(double x, double service) { double f = 0; for (int m = 0; m <= 12 * years; m++) { f += f * i; if (m <= 12 * years - gap) f += x; if (m > 0 && m < 12 * years && m % 12 == 0) f -= service; } return f; }
                double one = Seek(x => End(x, 0), price - sale, 100, 50000); Cents(b.Q("Deposits that start at once and stop early"), one, at + ": the deposit");
                int count = 0; for (int m = 0; m <= 12 * years - gap; m++) count++; Cents(b.Q("The interest that the fund earns"), price - sale - count * Math.Round(one, 2), at + ": interest");
                double service = NumbersList(b.Q("A fund with yearly withdrawals").Ask)[0], two = Seek(x => End(x, service), price - sale, 100, 50000); Cents(b.Q("A fund with yearly withdrawals"), two, at + ": with withdrawals"); Is(two > one, "a larger deposit");
                foreach (var s in e.Questions) { s.Show(); b.Wait(0.02); Is(b.Read("New taxi") == "?" && b.Read("In the fund") == "?", "Show hides the amounts"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%");
                foreach (var c in new[] { "Deposits that start at once and stop early", "A fund with yearly withdrawals" }) { b.Q(c).Prove(); b.Wait(0.02); Is(Math.Abs(NumbersList(b.Read("In the fund"))[0] + sale - NumbersList(b.Read("New taxi"))[0]) < 0.011, at + ": the fund and the sale pay for the taxi"); Close(NumbersList(b.Read("Old taxi"))[0], sale, 0.006, "the sale"); }
                b.Set("month", 13).Wait(0.02); double f13 = 0; for (int m = 0; m <= 13; m++) f13 = f13 * (1 + i) + two - (m == 12 ? service : 0); Close(NumbersList(b.Read("In the fund"))[0], f13, 0.2, at + ": the fund in month 13");
            }
        });
        yield return ("exam-finance-sinking-fund: a wrong price is followed to the end", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-sinking-fund", seed); var e = (ExamProblem)b.E; double sale = NumbersList(e.Problem[0])[2]; var p = b.Q("The price of the new taxi"); double price = Typed(p), wrong = Math.Round(price * 1.1), part = (wrong - sale) / (price - sale); for (int t = 0; t < 2; t++) p.Type($"{wrong}"); Is(p.Closed && p.Got == 0, "a wrong price");
                var d = b.Q("Deposits that start at once and stop early"); double x = Math.Round(Typed(d) * part, 2); void Follows(Question q, double v) { q.Type(Exact.Fixed(v, 2)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                var g = b.Q("The interest that the fund earns"); int n = (int)Math.Round((price - sale - Typed(g)) / Typed(d)); double extra = Typed(b.Q("A fund with yearly withdrawals")) - Typed(d); Follows(d, x); Follows(g, wrong - sale - n * x); Follows(b.Q("A fund with yearly withdrawals"), x + extra);
            }
        });
    }
}
