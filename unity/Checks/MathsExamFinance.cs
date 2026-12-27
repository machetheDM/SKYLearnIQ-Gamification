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
        yield return ("exam-finance-how-long: the answers are right period by period", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-how-long", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var p0 = NumbersList(e.Problem[0]); double gift = p0[0], j = p0[1] / 400, goal = NumbersList(e.Problem[1])[0]; var p2 = NumbersList(e.Problem[2]); double i = p2[1] / 1200; var p3 = NumbersList(e.Problem[3]); decimal x = (decimal)p3[0]; int course = 12 * (int)p3[1]; Is(p2[0] == goal, "one goal");
                // The gift, quarter by quarter, and the account as a bank keeps it.
                decimal a = (decimal)gift; int n = 0; while (a < (decimal)goal) { a += a * (decimal)j; n++; } Close(Typed(b.Q("How long an amount needs to grow")), n, 0, at + ": quarters"); Cents(b.Q("The value on that day"), (double)a - goal, at + ": books");
                decimal left = (decimal)goal; int full = 0; while (true) { left += left * (decimal)i; if (left < x) break; left -= x; full++; } Close(Typed(b.Q("How many withdrawals an account can pay")), full, 0, at + ": withdrawals"); Cents(b.Q("The last, smaller withdrawal"), (double)left, at + ": the last one"); Is(full + 1 < course, at + ": the money does not last");
                Cents(b.Q("Withdrawals that last long enough"), Seek(w => Periods(goal, i, course, -w), 0, 100, 20000), at + ": equal withdrawals"); Cents(b.Q("Withdrawals that never end"), Seek(w => Periods(goal, i, 600, -w), goal, 1, 20000), at + ": for ever");
                // Show gives nothing away: no amounts, no numbers, and not all the columns.
                foreach (var s in e.Questions) { s.Show(); b.Wait(0.02); Is(!e.Message.Contains($"{n}") && !e.Message.Contains($"{full}"), at + ": Show hides the numbers"); b.Set(s.Number[2] < '3' ? "quarter" : "month", 11).Wait(0.02); Is(b.Read("In the account") == "?", "Show hides the amount"); if (s.Number[2] < '5') Is(((LabSlider)e.Controls.First(c => c.Id == (s.Number[2] < '3' ? "quarter" : "month"))).Value % (s.Number[2] < '3' ? 4 : 6) == 0, "some columns only"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money() { b.Wait(0.02); return NumbersList(b.Read("In the account"))[0]; }
                b.Q("How long an amount needs to grow").Prove(); Close(Money(), (double)a, 0.006, at + ": the scene at the goal"); b.Set("quarter", n - 1); Is(Money() < goal, at + ": not yet"); b.Q("How many withdrawals an account can pay").Prove(); Is(Money() is var m && m > 0 && m < (double)x && Math.Abs(m * (1 + i) - (double)left) < 0.02, at + ": less than one withdrawal"); b.Q("The last, smaller withdrawal").Prove(); Is(Money() == 0, at + ": empty");
                b.Q("Withdrawals that last long enough").Prove(); Is(Money() < 0.01 && b.Read("Withdrawal each month") == b.Q("Withdrawals that last long enough").Reply.Model, at + ": empty after the course"); b.Set("month", 20); Close(Money(), Periods(goal, i, 20, -Typed(b.Q("Withdrawals that last long enough"))), 0.2, at + ": month 20"); b.Q("Withdrawals that never end").Prove(); Is(Money() == goal, at + ": the same for ever");
            }
        });
        yield return ("exam-finance-how-long: a wrong number of periods is followed", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-how-long", seed); var e = (ExamProblem)b.E; var p0 = NumbersList(e.Problem[0]); var p2 = NumbersList(e.Problem[2]); double x = NumbersList(e.Problem[3])[0];
                void Follows(string wrong, int by, string next, Func<int, double> v) { var q = b.Q(wrong); int k = (int)Typed(q) + by; for (int t = 0; t < 2; t++) q.Type($"{k}"); Is(q.Closed && q.Got == 0, $"seed {seed}: {k} is wrong, and got {q.Got}: {q.Feedback}"); var f = b.Q(next); f.Type(Exact.Fixed(v(k), 2)); Is(f.Got == f.Marks && f.Codes[0] == "follow-through", $"seed {seed}: {v(k)} should follow, but {f.Feedback}"); }
                Follows("How long an amount needs to grow", 2, "The value on that day", k => Periods(p0[0], p0[1] / 400, k) - p2[0]); Follows("How many withdrawals an account can pay", -3, "The last, smaller withdrawal", k => Periods(p2[0], p2[1] / 1200, k, -x) * (1 + p2[1] / 1200));
            }
        });
        yield return ("exam-finance-changing-rate: the answers are right period by period", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-changing-rate", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var p0 = NumbersList(e.Problem[0]); double first = p0[0], x = p0[1]; var p1 = NumbersList(e.Problem[1]); int years = (int)p1[0]; double i = p1[1] / 1200; var p2 = NumbersList(e.Problem[2]); Is(p2[0] == years, "one change"); double j = p2[1] / 400;
                Question Q(int n) => e.Questions[n - 1]; Close(Typed(Q(1)), 100 * (Periods(1, i, 12) - 1), 0.0051, at + ": effective"); double other = NumbersIn(Q(2).Ask).x; double turned = Seek(v => 100 * Periods(1, v / 1200, 12) - 100, other, 0, 30); Is(Q(2).Reply.Model == Exact.Fixed(turned, 2) + "" && turned < other, at + $": nominal {turned}, not {Q(2).Reply.Model}"); Is(Q(2).Slips.Select(s => s.Typed()).Append(Q(2).Reply.Model).Distinct().Count() == 5, at + ": the slips are different"); double then = Periods(first, i, 12 * years, x); Cents(Q(3), then, at + ": the change"); Cents(Q(4), then - first - 12 * years * x, at + ": interest");
                int more = (int)NumbersList(Q(5).Ask)[0]; Cents(Q(5), Periods(then, j, 4 * more), at + ": no more deposits"); var q = NumbersList(Q(6).Ask); double price = q[0]; Is(q[1] == more, "the same day"); double y = Seek(v => Periods(then, j, 4 * more, v), price, 0, 50000); Cents(Q(6), y, at + ": new deposits"); Is(y > 1000 && y < 10000, at + $": a deposit of {y}");
                // The bank's book: interest quarter by quarter, until the total interest is the one in the question.
                q = NumbersList(Q(7).Ask); decimal a = (decimal)then, sum = a - (decimal)(first + 12 * years * x); int n = 0; while (sum < (decimal)q[1] - 0.006m) { decimal r = a * (decimal)j; a += r; sum += r; n++; } Is(q[0] == more && Math.Abs((double)sum - q[1]) < 0.006, at + $": the interest is {sum}"); Close(Typed(Q(7)), n, 0, at + ": quarters"); Is(n > 4 * more, at + ": longer than in 1.5");
                foreach (var s in e.Questions) { s.Show(); b.Wait(0.02); Is(b.Read("In the account") == "?" && b.Read("Interest so far") == "?", at + $": Show hides the amounts in {s.Number}"); if (s == Q(7)) Is(!e.Message.Contains($"{n}"), at + ": Show hides the number"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money(string what) => NumbersList(b.Read(what))[0];
                Q(4).Prove(); b.Wait(0.02); Close(Money("In the account"), then, 0.006, at + ": the scene on the day of the change"); Is(b.Read("Interest so far") == Q(4).Reply.Model, at + ": interest"); Q(5).Prove(); b.Wait(0.02); Is(b.Read("In the account") == Q(5).Reply.Model, at + ": without deposits"); Q(6).Prove(); b.Wait(0.02); Is(Money("In the account") == price, at + ": the price");
                Q(7).Prove(); b.Wait(0.02); Close(Money("Interest so far"), q[1], 0.006, at + ": the interest at the end"); b.Set("month", 12 * years + 4).Wait(0.02); Close(((LabSlider)e.Controls.First(c => c.Id == "month")).Value, 12 * years + 3, 0, "whole quarters"); Close(Money("In the account"), Periods(then, j, 1), 0.006, at + ": one quarter"); b.Set("month", 7).Wait(0.02); Close(Money("In the account"), Periods(first, i, 7, x), 0.006, at + ": month 7");
            }
        });
        yield return ("exam-finance-changing-rate: a wrong amount on the day of the change is followed to the end", () =>
        {
            for (int seed = 1; seed <= 20; seed++) for (int kind = 0; kind < 2; kind++)
            {
                var b = new Bench("exam-finance-changing-rate", seed); var e = (ExamProblem)b.E; Question Q(int n) => e.Questions[n - 1]; double then = Typed(Q(3)), put = then - Typed(Q(4)), j = NumbersList(e.Problem[2])[1] / 400; int n4 = 4 * (int)NumbersList(Q(5).Ask)[0]; double price = NumbersList(Q(6).Ask)[0], total = NumbersList(Q(7).Ask)[1];
                void Fail(Question q, double v) { for (int t = 0; t < 2; t++) q.Type(Exact.Fixed(v, 2)); Is(q.Closed && q.Got == 0, $"seed {seed}: {v} is wrong"); } void Follows(Question q, string v) { q.Type(v); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                double own = Math.Round(then * 0.93), left = Periods(own, j, n4); if (kind == 0) { Fail(Q(3), own); Follows(Q(4), Exact.Fixed(own - put, 2)); Follows(Q(5), Exact.Fixed(left, 2)); } else { left = Math.Round(Typed(Q(5)) * 0.95); Fail(Q(5), left); }
                Follows(Q(6), Exact.Fixed(Seek(v => Periods(left, j, n4, v) - Periods(left, j, n4) + left, price, 0, 50000), 2)); if (kind == 0) { int n = 0; for (double a = own, gap = 1e9; ; n++) { double g = Math.Abs(a - put - total); if (g > gap) break; gap = g; a += a * j; } if (n - 1 != (int)Typed(Q(7))) Follows(Q(7), $"{n - 1}"); }
            }
        });
        yield return ("exam-finance-late-start: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-late-start", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var p0 = NumbersList(e.Problem[0]); double loan = p0[0], i = p0[1] / 1200; int start = (int)NumbersList(e.Problem[1])[0], end = 12 * (int)NumbersList(e.Problem[2])[0];
                var o = NumbersList(b.Q("The balance of a loan that started late").Ask); double x = o[0]; int k = 12 * (int)o[1], missed = (int)NumbersList(b.Q("Missed payments").Ask)[0]; Is(k > start && k + missed < end, at + ": the dates");
                // The loan as a bank keeps it: interest every month, and a payment in the months that have one.
                double Bank(int to, Func<int, double> pay) { double owed = loan; for (int m = 1; m <= to; m++) owed += owed * i - pay(m); return owed; }
                int count = 0; for (int m = 1; m <= end; m++) if (m >= start) count++; Close(Typed(b.Q("The number of payments")), count, 0, at + ": payments"); double least = Seek(v => Bank(end, m => m >= start ? v : 0), 0, 100, 100000); Cents(b.Q("A loan with a late first payment"), least, at + ": the plan"); Is(x > least, at + ": she pays more than the bank asks");
                Cents(b.Q("The balance of a loan that started late"), Bank(k, m => m >= start ? x : 0), at + ": balance"); double Old(int m) => m >= start && (m <= k || m > k + missed) ? x : 0; Cents(b.Q("Missed payments"), Bank(k + missed, Old), at + ": after the hail");
                double fresh = Seek(v => Bank(end, m => m > k + missed ? v : Old(m)), 0, 100, 100000); Cents(b.Q("A new payment, to end on time"), fresh, at + ": the new payment"); Is(fresh > x, at + ": a larger payment");
                decimal left = (decimal)loan, last = 0; int month = 0; while (left > 0) { month++; left += left * (decimal)i; decimal pay = Math.Min(left, (decimal)Old(month)); left -= pay; last = pay; Is(month < 300, "the loan ends"); } Cents(b.Q("The last payment"), (double)last, at + ": the last payment"); Is(month > end && (double)last < x && month <= end + 12, at + ": it ends later, inside the scene");
                foreach (var s in e.Questions) { s.Show(); b.Wait(0.02); Is(b.Read("She owes") is "?" || b.E.Controls.OfType<LabSlider>().First().Value == 0, "Show hides the amount"); Is(!e.Message.Contains($"{count}") && !e.Message.Contains($"{month}"), at + ": Show hides the numbers"); }
                b.Set("month", month).Wait(0.02); Is(b.E.Controls.OfType<LabSlider>().First().Value % 6 == 0, "the end is hidden");
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money(string c) { b.Q(c).Prove(); b.Wait(0.02); return NumbersList(b.Read("She owes"))[0]; }
                Is(Money("A loan with a late first payment") == 0 && b.Read("Payment this month") == b.Q("A loan with a late first payment").Reply.Model, at + ": the plan ends"); foreach (var c in new[] { "The balance of a loan that started late", "Missed payments" }) Close(Money(c), Typed(b.Q(c)), 0.006, at + ": the scene agrees");
                Is(Money("A new payment, to end on time") == 0 && b.Read("Payment this month") == b.Q("A new payment, to end on time").Reply.Model, at + ": on time"); Is(Money("The last payment") == 0 && b.Read("Payment this month") == b.Q("The last payment").Reply.Model, at + ": the last payment in the scene");
                b.Set("month", start - 1).Wait(0.02); Close(NumbersList(b.Read("She owes"))[0], Periods(loan, i, start - 1), 0.006, "before the first payment"); b.Set("month", k + missed + 5).Wait(0.02); Close(NumbersList(b.Read("She owes"))[0], Bank(k + missed + 5, Old), 0.006, "five payments after the hail");
            }
        });
        yield return ("exam-finance-late-start: a wrong count or balance is followed to the end", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-late-start", seed); var e = (ExamProblem)b.E; var p0 = NumbersList(e.Problem[0]); double i = p0[1] / 1200; int start = (int)NumbersList(e.Problem[1])[0], end = 12 * (int)NumbersList(e.Problem[2])[0];
                void Fail(string c, double v) { var q = b.Q(c); for (int t = 0; t < 2; t++) q.Type(Exact.Fixed(v, 2)); Is(q.Closed && q.Got == 0, $"seed {seed}: {v} is wrong"); } void Follows(string c, double v) { var q = b.Q(c); q.Type(Exact.Fixed(v, 2)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                Fail("The number of payments", end - start); Follows("A loan with a late first payment", Seek(v => Periods(Periods(p0[0], i, start - 1), i, end - start, -v), 0, 100, 100000));
                var o = NumbersList(b.Q("The balance of a loan that started late").Ask); double x = o[0], own = Math.Round(Typed(b.Q("The balance of a loan that started late")) * 0.9); int k = 12 * (int)o[1], missed = (int)NumbersList(b.Q("Missed payments").Ask)[0]; Fail("The balance of a loan that started late", own);
                double now = Periods(own, i, missed); Follows("Missed payments", now); Follows("A new payment, to end on time", Seek(v => Periods(now, i, end - k - missed, -v), 0, 100, 100000)); double left = now; while (left * (1 + i) > x) left += left * i - x; Follows("The last payment", left * (1 + i));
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
        yield return ("exam-finance-two-banks: the answers are right period by period", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-two-banks", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Question Q(int n) => e.Questions[n - 1]; var p = NumbersList(e.Problem[0]); double money = p[0], s = p[2] / 100, h = p[3] / 200; int years = (int)p[1];
                double a = money; for (int y = 0; y < years; y++) a += money * s; double w = Periods(money, h, 2 * years); Cents(Q(1), a, at + ": Bank A"); Cents(Q(2), w - a, at + ": Bank B"); Is(s > 2 * h && w > a, at + ": the lower rate pays more");
                Close(Typed(Q(3)), Seek(r => Periods(money, r / 1200, 12 * years), w, 1, 20), 0.0051, at + ": the same worth");
                double loan = NumbersList(e.Problem[1])[0]; p = NumbersList(e.Problem[2]); double i = p[0] / 1200, y2 = p[3]; int na = 12 * (int)p[1], nb = (int)p[2]; double x = Seek(v => Periods(loan, i, na, -v), 0, 100, 50000); Cents(Q(4), x, at + ": payment"); x = Math.Round(x, 2);
                Cents(Q(5), nb * y2 - na * x, at + ": in total"); Is(y2 < x && Typed(Q(5)) > 0, at + ": smaller payments cost more"); double Owes(double r) => Periods(loan, r / 1200, nb, -y2); double rb = Seek(Owes, 0, 1, 30); Is(rb > 9 && rb < 1200 * i, at + $": Bank B asks {rb}%");
                p = NumbersList(Q(6).Ask); double z = p[0]; int k = 12 * (int)p[1]; Cents(Q(6), Periods(loan, i, k, -x) - Periods(loan, i, k, -z), at + ": extra"); Is(z > x && k < na && Periods(loan, i, k, -z) > 0, at + ": he still owes money");
                foreach (var q in e.Questions) { q.Show(); b.Wait(0.02); foreach (var r in e.Readings) Is(r.Value() == "?" || q == Q(3), at + $": Show hides the amounts in {q.Number}"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money(int n) => NumbersList(e.Readings[n].Value())[0]; void See(int n) { Q(n).Prove(); b.Wait(0.02); }
                See(2); Close(Money(0), a, 0.006, at + ": A in the scene"); Close(Money(1), w, 0.006, at + ": B in the scene"); See(3); Close(Money(0), Money(1), 0.006, at + ": the same"); See(5); Close(Money(1) - Money(0), Typed(Q(5)), 0.011, at + ": the totals"); See(6); Close(Money(0) - Money(1), Typed(Q(6)), 0.011, at + ": the green part"); Close(Money(1), Periods(loan, i, k, -z), 0.006, at + ": he owes");
            }
        });
        yield return ("exam-finance-two-banks: a wrong amount or payment is followed", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-two-banks", seed); var e = (ExamProblem)b.E; Question Q(int n) => e.Questions[n - 1]; var p = NumbersList(e.Problem[0]); double money = p[0]; int years = (int)p[1]; double a = Typed(Q(1)), w = a + Typed(Q(2)); p = NumbersList(e.Problem[2]); double i = p[0] / 1200, y = p[3]; int na = 12 * (int)p[1], nb = (int)p[2];
                void Fail(Question q, double v) { for (int t = 0; t < 2; t++) q.Type(Exact.Fixed(v, 2)); Is(q.Closed && q.Got == 0, $"seed {seed}: {v} is wrong"); } void Follows(Question q, double v) { q.Type(Exact.Fixed(v, 2)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                double own = Math.Round(a * 0.9), gap = Math.Round((w - own) * 1.3); Fail(Q(1), own); Follows(Q(2), w - own);
                b = new Bench("exam-finance-two-banks", seed); e = (ExamProblem)b.E; Fail(Q(2), gap); Follows(Q(3), Seek(r => Periods(money, r / 1200, 12 * years), a + gap, 0.1, 30));
                double x = Math.Round(Typed(Q(4)) * 0.97, 2); Fail(Q(4), x); Follows(Q(5), nb * y - na * x); p = NumbersList(Q(6).Ask); int k = 12 * (int)p[1]; Follows(Q(6), Periods(0, i, k, p[0] - x));
            }
        });
        yield return ("exam-finance-price-rise: the answers are right year by year", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-price-rise", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Question Q(int n) => e.Questions[n - 1];
                double now = NumbersList(e.Problem[0])[0], past = NumbersList(e.Problem[0])[1], rise = NumbersList(e.Problem[1])[0] / 100, have = NumbersList(e.Problem[2])[0]; int years = (int)NumbersList(e.Problem[2])[1], ago = (int)NumbersList(Q(1).Ask)[0]; var p = NumbersList(e.Problem[3]); double simple = p[0] / 100, bonus = p[2] / 100;
                Is(e.Problem[0].Contains(new[] { "", "", "", "Three", "Four", "Five" }[ago] + " years ago"), at + ": the same years"); Close(Typed(Q(1)), Seek(r => Periods(past, r / 100, ago), now, 0, 50), 0.0051, at + ": the past rate");
                double price = Periods(now, rise, years); Cents(Q(2), price, at + ": price"); double money = have; for (int y = 0; y < years; y++) money += have * simple; money += money * bonus; Cents(Q(3), price - money, at + ": still needed"); Is(money > have && money < price, at + ": the money is not enough");
                Close(Typed(Q(4)), Seek(r => Periods(have, r / 200, 2 * years), price, 0, 50), 0.0051, at + ": the rate");
                int n = 0; decimal c = (decimal)now; while (c <= 2 * (decimal)now) { c += c * (decimal)rise; n++; } Close(Typed(Q(5)), n, 0, at + ": double"); Close(NumbersList(Q(5).Ask)[0], rise * 100, 1e-9, at + ": the same rise");
                p = NumbersList(Q(6).Ask); Is(p[0] == have && Math.Abs(p[2] / 100 - rise) < 1e-9 && p[1] > p[2], at + ": the same money and rise"); n = 0; c = (decimal)now; decimal m = (decimal)have; while (m < c) { m += m * (decimal)p[1] / 100; c += c * (decimal)rise; n++; Is(n < 60, "the money wins"); } Close(Typed(Q(6)), n, 0, at + ": the race"); Is(n > years, at + ": later than planned");
                foreach (var q in e.Questions) { q.Show(); b.Wait(0.02); b.E.Controls.OfType<LabSlider>().First().Set(99); b.Wait(0.02); Is(e.Readings.All(r => r.Value() == "?"), at + $": Show hides the amounts in {q.Number}, and gives {e.Readings[0].Value()}"); }
                Q(2).Show(); b.Wait(0.02); Is(b.Read("Rise in this year") == "?", at + ": the rise of the last year gives the rate");
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money(int k) => NumbersList(e.Readings[k].Value())[0]; void See(int k) { Q(k).Prove(); b.Wait(0.02); } bool Plays() => e.Scene.Props.First(o => o.Model.Name == "FinanceMarimba")["Notes"].Visible;
                See(2); Close(Money(0), price, 0.006, at + ": the price in the scene"); See(3); Close(Money(0) - Money(1), Typed(Q(3)), 0.011, at + ": the gap in the scene"); Is(!Plays(), at + ": not enough"); See(4); Close(Money(0), Money(1), 0.006, at + ": enough"); Is(Plays(), at + ": the band plays"); See(5); Is(Money(1) >= 2, at + ": double in the scene"); See(6); Is(Money(1) > Money(0) && Plays(), at + ": the race in the scene");
                b.E.Controls.OfType<LabSlider>().First().Set(n - 1); b.Wait(0.02); Is(Money(1) < Money(0) && !Plays(), at + ": not a year earlier");
            }
        });
        yield return ("exam-finance-price-rise: a wrong price is followed", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-price-rise", seed); var e = (ExamProblem)b.E; Question Q(int n) => e.Questions[n - 1]; double price = Typed(Q(2)), club = price - Typed(Q(3)), have = NumbersList(e.Problem[2])[0], own = Math.Round(price * 1.07, 2); int years = (int)NumbersList(e.Problem[2])[1];
                for (int t = 0; t < 2; t++) Q(2).Type(Exact.Fixed(own, 2)); Is(Q(2).Closed && Q(2).Got == 0, "a wrong price"); void Follows(Question q, double v) { q.Type(Exact.Fixed(v, 2)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                Follows(Q(3), own - club); Follows(Q(4), Seek(r => Periods(have, r / 200, 2 * years), own, 0, 50));
            }
        });
        yield return ("exam-finance-tractor: the answers are right year by year", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-finance-tractor", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; Question Q(int n) => e.Questions[n - 1];
                double price = NumbersList(e.Problem[0])[0], line = NumbersList(e.Problem[1])[0] / 100, scrap = NumbersList(e.Problem[1])[1], insurer = NumbersList(e.Problem[3])[0] / 100; int k = (int)NumbersList(Q(1).Ask)[0]; int m = (int)NumbersList(Q(4).Ask.Replace("1.3", ""))[0];
                // Take the loss away year by year.
                double Straight(int t) { double v = price; for (int y = 0; y < t; y++) v -= price * line; return v; } double Reduce(double r, int t) => Periods(price, -r, t);
                Cents(Q(1), Straight(k), at + ": straight line");
                int n = 0; while (Straight(n) > scrap + 0.001) n++; Close(Straight(n), scrap, 0.001, at + ": the scrap value"); Close(Typed(Q(2)), n, 0, at + ": scrap"); double r = Seek(v => Reduce(v, n), scrap, 0.01, 0.6); Close(Typed(Q(3)), 100 * r, 0.0051, at + ": the dealer's rate");
                Cents(Q(4), Straight(m) - Reduce(Math.Round(r, 4), m), at + ": the gap"); Is(m < n && Typed(Q(4)) > 0, at + ": the dealer is lower");
                double limit = NumbersList(Q(5).Ask)[0]; int u = 0; while (Reduce(insurer, u) >= limit) u++; Close(Typed(Q(5)), u, 0, at + ": below the amount"); int t = 1; while (Reduce(insurer, t - 1) - Reduce(insurer, t) >= price * line) t++; Close(Typed(Q(6)), t, 0, at + ": the smaller loss"); Is(t > 2 && u > 3, at + ": not at once");
                var p = NumbersList(Q(7).Ask); double loan = p[0], i = p[1] / 1200, x = p[2]; int years = (int)p[3]; decimal owed = (decimal)loan, sum = 0; for (int q = 0; q < 12 * years; q++) { decimal add = owed * (decimal)i; sum += add; owed += add - (decimal)x; } Cents(Q(7), (double)sum, at + ": interest"); Is(owed > 0 && loan < price, at + ": she still owes money");
                foreach (var q in e.Questions) { q.Show(); b.Wait(0.02); b.E.Controls.OfType<LabSlider>().First().Set(99); b.Wait(0.02); Is(e.Readings.All(o => o.Value() == "?"), at + $": Show hides the amounts in {q.Number}"); }
                if (seed > 30) continue; b.AnswerAll(); Is(e.Percent == 100, "100%"); double Money(int o) => NumbersList(e.Readings[o].Value())[0]; void See(int o) { Q(o).Prove(); b.Wait(0.02); } void Back() { var s = b.E.Controls.OfType<LabSlider>().First(); s.Set(s.Value - 1); b.Wait(0.02); }
                See(1); Close(Money(0), Typed(Q(1)), 0.006, at + ": the bookkeeper in the scene"); See(2); Close(Money(0), scrap, 0.006, at + ": scrap in the scene"); See(3); Close(Money(0), Money(1), 0.006, at + ": the same end"); See(4); Close(Money(0) - Money(1), Typed(Q(4)), 0.011, at + ": the gap in the scene");
                See(5); Is(Money(0) < limit, at + ": below in the scene"); Back(); Is(Money(0) >= limit, at + ": not a year earlier"); See(6); Is(Money(1) < Money(0), at + ": a smaller loss in the scene"); Back(); Is(Money(1) >= Money(0), at + ": not in the year before"); See(7); Close(Money(1), Typed(Q(7)), 0.006, at + ": interest in the scene");
            }
        });
        yield return ("exam-finance-tractor: a wrong time or rate is followed", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-finance-tractor", seed); var e = (ExamProblem)b.E; Question Q(int n) => e.Questions[n - 1]; double price = NumbersList(e.Problem[0])[0], line = NumbersList(e.Problem[1])[0] / 100, scrap = NumbersList(e.Problem[1])[1]; int m = (int)NumbersList(Q(4).Ask.Replace("1.3", ""))[0], own = (int)Typed(Q(2)) + 1;
                void Fail(Question q, string v) { for (int t = 0; t < 2; t++) q.Type(v); Is(q.Closed && q.Got == 0, $"seed {seed}: {v} is wrong"); } void Follows(Question q, double v) { q.Type(Exact.Fixed(v, 2)); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", $"seed {seed}: {v} should follow, but {q.Feedback}"); }
                Fail(Q(2), $"{own}"); Follows(Q(3), 100 * Seek(r => Periods(price, -r, own), scrap, 0.01, 0.6));
                Bench.Answer(Q(5)); Q(5).Prove(); b.Wait(0.02); Is(b.Read("Loss in this year") == "?", $"seed {seed}: 1.5 must not give the answer to 1.6");
                b = new Bench("exam-finance-tractor", seed); e = (ExamProblem)b.E; double wrong = Math.Round(Typed(Q(3)) + 2.5, 2); Fail(Q(3), Exact.Fixed(wrong, 2)); Follows(Q(4), price * (1 - line * m) - Periods(price, -wrong / 100, m));
            }
        });
    }
}
