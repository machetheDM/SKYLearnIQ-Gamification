using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// The key panel of the lockers in a library. A code has a letter and four digits, and every place of the code has its own row of keys. A key
    /// that may not be used sinks into the panel, so the keys that stand out in a row are the number of choices for that place.
    /// </summary>
    public class LockerCodes : MathsProblem
    {
        const string Up = "F1F5F9", Down = "FACC15", Sunk = "8492A6";
        static readonly string[] Places = { "letter", "digit 1", "digit 2", "digit 3", "digit 4" };

        int letters, more, vowels, no1, no2, one, limit, third; bool odd, evenEnd;   // the numbers of the problem
        LabChoice rule; readonly int[] pick = { -1, -1, -1, -1, -1 }; int seen; bool counting; string formula; Func<int, int, bool> allowed = (r, k) => true;
        readonly Prop[,] keys = new Prop[5, 10]; readonly Sign[,] marks = new Sign[5, 10]; readonly Sign[] counts = new Sign[5];
        Question noRepeat, strict;

        public override string Id => "exam-probability-pin-codes";
        public override string Title => "Codes for the library lockers";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use the counting principle to find how many codes a rule allows, and use these numbers to calculate probabilities.";
        public override string[] Problem => new[]
        {
            "The lockers in a library in Polokwane open with a code: one letter and then four digits, such as `B 5 0 5 8`.",
            $"The letter is one of the first {letters} letters of the alphabet, A to {Letter(letters - 1)}. The digits are 0 to 9.",
            "A computer chooses each code at random. Every code that the rules allow has the same chance."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 11", "NSC November 2024 P1, question 12", "NSC November 2022 P1, question 10" };
        public override string Model => "Real locks count your tries. After a few wrong codes they stay closed for some time.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`" };

        static string Letter(int k) => ((char)('A' + k)).ToString();
        static bool Vowel(int k) => k == 0 || k == 4 || k == 8;
        static int Consonants(int n) => Enumerable.Range(0, n).Count(k => !Vowel(k));
        /// <summary>The rules of question 1.4, without the rule about repeats.</summary>
        bool Strict(int row, int key) => row == 0 ? !Vowel(key) : row == 1 ? key != no1 && key != no2 : row < 4 || key % 2 == (odd ? 1 : 0);
        /// <summary>What Naledi remembers in question 1.8.</summary>
        bool Remembered(int row, int key) => row == 0 ? key == 2 : row == 1 ? key >= limit : row == 3 ? key == third : row < 4 || key % 2 == (evenEnd ? 0 : 1);

        protected override void Build()
        {
            letters = Random.Next(5, 9); do more = Random.Next(letters + 1, 11); while (Consonants(more) == Consonants(letters) || more * Consonants(letters) == Consonants(more) * letters); vowels = letters - Consonants(letters);
            odd = Random.Next(2) == 0; var ban = Any(Random, odd ? new[] { (0, 0), (0, 6), (0, 8), (6, 8) } : new[] { (1, 1), (1, 7), (3, 9), (5, 5) }); (no1, no2) = ban;
            one = Random.Next(1, 10); evenEnd = !odd; do { limit = Random.Next(4, 8); third = Random.Next(1, 10); } while (Firsts(true) == 0 || Firsts(false) == 0 || third == one || third < limit && third % 2 == 0 != evenEnd);

            Scene.Room = "ProbabilityExamLockers"; rule = Choice("rule", "Rule for the digits", new[] { "Digits may repeat", "No digit twice" }, () => Clear("Press one key in each row to make a code. Watch the other rows."));
            for (int r = 0; r < 5; r++)
            {
                int row = r; double y = 4.5 - r; var name = Scene.Label(Places[r], -6.05, y, -0.1, 0.2, "0F172A"); name.Pixels = 14; counts[r] = Scene.Label("", 5.85, y, -0.1, 0.2, "B45309"); counts[r].Pixels = 16;
                for (int k = 0; k < 10; k++)
                {
                    int key = k; string id = $"key{r}{k}"; keys[r, k] = Scene.Add("ProbabilityExamKey", k - 4.5, y, 0); keys[r, k].Tap = id; var b = Button(id, "A key", () => Press(row, key)); b.InScene = true; b.Visible = () => keys[row, key].Visible;
                    marks[r, k] = Scene.Label(r == 0 ? Letter(k) : $"{k}", k - 4.5, y, -0.45); marks[r, k].Pixels = 14; marks[r, k].Card = false;
                }
            }
            Ask(); Read("Code", () => string.Join(" ", pick.Select((p, r) => p < 0 ? "–" : r == 0 ? Letter(p) : $"{p}")));
            Formula = () => formula ?? "`\"codes\" = ? * ? * ? * ? * ?`"; Clear("Press one key in each row to make a code. Then change the rule for the digits."); Pose(9);
        }
        /// <summary>How many first digits are possible in question 1.8, even or odd.</summary>
        int Firsts(bool even) => Enumerable.Range(limit, 10 - limit).Count(k => k != third && k % 2 == 0 == even);

        // ---- the keys
        bool Repeats => rule.Index == 0;
        bool Used(int row, int key) => !Repeats && row > 0 && Enumerable.Range(1, 4).Any(r => r != row && pick[r] == key);
        bool Free(int row, int key) => allowed(row, key) && !Used(row, key);
        void Press(int row, int key)
        {
            if (pick[row] == key) { pick[row] = -1; return; }
            if (Free(row, key)) { pick[row] = key; Message = pick.All(p => p >= 0) ? "This is one code. Press other keys to make another one." : "Go on: one key in each row, in any order."; }
            else Message = Used(row, key) ? $"The digit {key} is already in this code." : "The rule does not allow this key here.";
        }
        void Clear(string say) { for (int r = 0; r < 5; r++) pick[r] = -1; allowed = (r, k) => true; counting = false; formula = null; seen = letters; Message = say; }

        protected override void Pose(double dt)
        {
            Fit(Scene, Box(-7.1, 6.5, -0.05, 5.05, -0.4, 0), 6, 9, 58, 54, 4);
            for (int r = 0; r < 5; r++)
            {
                int free = 0;
                for (int k = 0; k < 10; k++)
                {
                    bool there = r > 0 || k < seen, ok = Free(r, k), on = pick[r] == k; var p = keys[r, k]; p.Visible = marks[r, k].Visible = there; if (there && ok) free++;
                    double z = ok ? on ? 0.2 : 0 : 0.36; z = p.At.Z + (z - p.At.Z) * (1 - Math.Exp(-10 * dt)); p.At = new V3(p.At.X, p.At.Y, z); p["Key"].Colour = on ? Down : ok ? Up : Sunk;
                    marks[r, k].At = new V3(p.At.X, p.At.Y, z - 0.42); marks[r, k].Colour = ok ? "0F172A" : "334155";
                }
                counts[r].Text = counting || noRepeat.Closed ? $"{free}" : "?";
            }
        }

        /// <summary>Puts the panel in a state for a question. The code is made in the order of the rows in by.</summary>
        Action Look(string say, bool repeat, string form = null, Func<int, int, bool> only = null, int many = 0, params (int row, int key)[] by) => () =>
        { rule.Index = repeat ? 0 : 1; Clear(say); allowed = only ?? allowed; formula = form; counting = many != 0; if (many > 0) seen = many; foreach (var (row, key) in by) pick[row] = key; };

        // ---- the questions
        void Ask()
        {
            string N(long v) => Num(v, 0); int c = Consonants(letters), c2 = Consonants(more), b = no1 == no2 ? 1 : 2;
            long any = letters * 10000L, differ = letters * 5040L, strictly = c * (9L - b) * 8 * 7 * 5; string kind = odd ? "odd" : "even", ends = evenEnd ? "even" : "odd", list = string.Join(", ", Enumerable.Range(0, letters).Where(Vowel).Select(Letter)).Replace(", ", " or "), banned = b == 1 ? $"{no1}" : $"{no1} or {no2}";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Count codes with repeats", Marks = 2, Level = 1, Uses = new[] { "rule" }, Ask = "How many different codes are possible if digits may be repeated?", Reply = Reply.Exact($"{any}"),
                Slips = { new Slip { Code = "letter-forgotten", Typed = () => "10000", Help = "That counts the four digits. Every one of them can follow every letter." }, new Slip { Code = "added-choices", Typed = () => $"{letters + 40}", Help = "Each choice goes with every choice in the next row. Do you add or multiply?" }, new Slip { Code = "added-letter", Typed = () => $"{letters + 10000}", Help = "Every letter goes with all the digits. Do you add or multiply?" }, new Slip { Code = "zero-left-out", Typed = () => $"{letters * 6561}", Help = "How many digits are there from 0 to 9?" }, new Slip { Code = "all-letters", Typed = () => "260000", Help = $"Only the letters A to {Letter(letters - 1)} are used." } },
                Working = () => new[] { $"`{letters} * 10 * 10 * 10 * 10`", $"`= {N(any)}`" }, Show = Look("How many keys can you choose from in each row? Press the same digit in two rows: may you do that?", true),
                Prove = Look("Digits may repeat, so no key sinks. Multiply the numbers at the end of the rows.", true, $"`{letters} * 10^4 = {N(any)}`", null, -1, (0, 1), (1, one), (2, 3), (3, one), (4, one))
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A probability from equal chances", Marks = 1, Level = 1, Ask = "Digits may be repeated, as in 1.1. What is the probability that a code starts with the letter A? Give a fraction.", Reply = Reply.Exact(new Fraction(1, letters)),
                Slips = { new Slip { Code = "one-in-26", Typed = () => "1/26", Help = $"Only the first {letters} letters of the alphabet are used." }, new Slip { Code = "count-not-probability", Typed = () => $"{any / letters}", Help = "That is the number of codes that start with A. Divide it by the number of all the codes." } },
                Working = () => new[] { $"Each of the {letters} letters has the same chance, and the digits don't matter: `P(A) = 1/{letters}`", $"Or: `{N(any / letters)}/{N(any)} = 1/{letters}`" },
                Show = Look("Look at the row of the letter. How many keys can the computer choose from, and how many of them are A?", true)
            });
            Questions.Add(noRepeat = new Question
            {
                Number = "1.3", Concept = "Count codes without repeats", Marks = 2, Level = 2, Uses = new[] { "rule" }, Ask = "How many different codes are possible if no digit may be repeated?", Reply = Reply.Exact($"{differ}"),
                Slips = { new Slip { Code = "used-repeats", Typed = () => $"{any}", Help = "That is right if digits may repeat. How many digits are left after the first one?" }, new Slip { Code = "letter-forgotten", Typed = () => "5040", Help = "That counts the four digits. Which letters can stand in front of them?" }, new Slip { Code = "letter-as-digit", Typed = () => $"{letters * 3024}", Help = "The letter does not use up a digit. How many choices are there for the first digit?" } },
                Working = () => new[] { $"`{letters} * 10 * 9 * 8 * 7`", $"`= {N(differ)}`" }, Show = Look("Press a digit. What happens to the same digit in the other rows?", false),
                Prove = Look("Now fill the rows from the top. Before you press, count the keys that stand out: one less in each next row.", false, $"`{letters} * 10 * 9 * 8 * 7 = {N(differ)}`")
            });
            int l1 = Enumerable.Range(0, letters).First(k => !Vowel(k)); int last = odd ? 7 : 4;
            Questions.Add(strict = new Question
            {
                Number = "1.4", Concept = "Fill the places with rules first", Marks = 4, Level = 3, Ask = $"The library makes new rules. The letter may not be a vowel ({list}). The first digit may not be {banned}. The last digit must be {kind}. No digit may be repeated. How many different codes are possible now?", Reply = Reply.Exact($"{strictly}"),
                Slips =
                {
                    new Slip { Code = "rule-place-last", Typed = () => $"{c * (10 - b) * 9 * 8 * 5}", Help = "The last digit uses up a digit too. Fill the last place before the other digits." }, new Slip { Code = "vowels-counted", Typed = () => $"{letters * (9 - b) * 8 * 7 * 5}", Help = "Which letters are not vowels?" },
                    new Slip { Code = "forgot-last-rule", Typed = () => $"{c * (10 - b) * 9 * 8 * 7}", Help = $"The last digit must be {kind}." }, new Slip { Code = "forgot-first-rule", Typed = () => $"{c * 9 * 8 * 7 * 5}", Help = $"The first digit may not be {banned}." }, new Slip { Code = "used-repeats", Typed = () => $"{c * (10 - b) * 500}", Help = "No digit may be used twice." }
                },
                Working = () => new[] { $"Letter: {c} choices. Last digit: 5 choices.", $"First digit: not {banned}, and not the last digit: `{10 - b} - 1 = {9 - b}` choices", "Then 8 and 7 choices for the digits between them", $"`{c} * {9 - b} * 8 * 7 * 5 = {N(strictly)}`" },
                Show = Look("Two of the rows for digits have a rule of their own. Which of them has the fewest keys left? Fill that row first.", false),
                Prove = Look($"The last digit is chosen first. Then count the keys in row \"digit 1\", and fill the other rows from the top.", false, $"`{c} * {9 - b} * 8 * 7 * 5 = {N(strictly)}`", Strict, -1, (0, l1), (4, last))
            });
            double Typed(Question q, long right) => q.Missed ? q.TypedValue : right; bool Count(double v) => v >= 1 && v < 1e7 && v == Math.Floor(v); var part = new Fraction(strictly, differ);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Probability from two counts", Marks = 2, Level = 2, Ask = "The computer chooses a code in which no digit is repeated, as in 1.3. What is the probability that this code follows all the rules of 1.4?", Reply = Reply.Exact(part, rounded: 2),
                Slips = { new Slip { Code = "wrong-sample-space", Typed = () => new Fraction(strictly, any).ToString(), Help = "The computer chooses only from codes without repeated digits. How many are there?" }, new Slip { Code = "upside-down", Typed = () => new Fraction(differ, strictly).ToString(), Help = "A probability is never more than 1." } },
                Follow = () => { double top = Typed(strict, strictly), under = Typed(noRepeat, differ); return Count(top) && Count(under) && top <= under && (top != strictly || under != differ) ? Reply.Exact(new Fraction((long)top, (long)under), rounded: 2) : null; },
                Working = () => new[] { $"`P = {N(strictly)}/({N(differ)})`", $"`= {part}`" }, Show = Look("All the codes of 1.3 can be chosen. Only some of them follow the rules of 1.4.", false),
                Prove = Look($"Of the {N(differ)} codes of 1.3, only {N(strictly)} follow the rules of 1.4.", false, $"`P = {N(strictly)}/({N(differ)}) = {part}`", Strict, -1, (0, l1), (4, last))
            });
            long exactly = letters * 4L * 729;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Exactly one of a digit", Marks = 3, Level = 3, Ask = $"Digits may be repeated again, as in 1.1. How many codes have exactly one {one} in them?", Reply = Reply.Exact($"{exactly}"),
                Slips = { new Slip { Code = "one-place-only", Typed = () => $"{letters * 729}", Help = $"That counts the codes with the {one} in one fixed place. Where else can it stand?" }, new Slip { Code = "at-least-one", Typed = () => $"{letters * 4000}", Help = $"With 10 choices for the other places, a second {one} can come in." }, new Slip { Code = "letter-forgotten", Typed = () => "2916", Help = "Which letters can stand in front of the digits?" }, new Slip { Code = "used-no-repeats", Typed = () => $"{letters * 4 * 504}", Help = "The other digits may be repeated." } },
                Working = () => new[] { $"The {one} can stand in 4 places.", "Each of the other three digits has 9 choices.", $"`{letters} * 4 * 9 * 9 * 9 = {N(exactly)}`" },
                Show = Look($"First choose a row for the {one}. Then look at the other three rows. Which digits may stand there?", true),
                Prove = Look($"Here the {one} is the first digit: `{letters} * 9 * 9 * 9 = {N(letters * 729)}` codes. It can also be digit 2, 3 or 4, so multiply by 4.", true, $"`{letters} * 4 * 9^3 = {N(exactly)}`", (r, k) => r == 0 || k == one == (r == 1), -1, (1, one))
            });
            var rise = new Fraction(100 * (c2 - c), c);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Percentage increase of a count", Marks = 2, Level = 3, Unit = "%", Ask = $"The library buys more lockers. Now the letter may be one of the first {more} letters of the alphabet, A to {Letter(more - 1)}. The rules of 1.4 stay the same. By what percentage does the number of codes of 1.4 increase? Round to ONE decimal place if you need to.",
                Reply = Reply.Exact(rise, rounded: 1), Slips = { new Slip { Code = "vowels-counted", Typed = () => Fixed(100.0 * (more - letters) / letters, 1), Help = "Which of the letters are allowed by the rules of 1.4?" }, new Slip { Code = "new-as-percentage", Typed = () => Fixed(100.0 * c2 / c, 1), Help = "That is the new number as a percentage of the old one. How much is the increase?" }, new Slip { Code = "divided-by-new", Typed = () => Fixed(100.0 * (c2 - c) / c2, 1), Help = "Compare the increase with the old number, not with the new one." } },
                Working = () => new[] { $"The new number is `{c2} * {9 - b} * 8 * 7 * 5 = {N(strictly / c * c2)}`. Only the choices for the letter change.", $"`\"increase\" = ({c2} - {c})/{c} * 100 {(rise.IsWhole ? "=" : "≈")} {Num(rise.Value, 1)}`%" },
                Show = Look("In which rows of keys does the number of choices change? In which rows does it stay the same?", false),
                Prove = Look($"There are {c2} letters that may be used, and there were {c}. The other rows did not change.", false, $"`({c2} - {c})/{c} * 100 {(rise.IsWhole ? "=" : "≈")} {Num(rise.Value, 1)}`%", Strict, more)
            });
            int fe = Firsts(true), fo = Firsts(false), left = third % 2 == 0 == evenEnd ? 4 : 5, same = evenEnd ? fe : fo, other = evenEnd ? fo : fe, tries = 7 * (same * (left - 1) + other * left); string not = evenEnd ? "odd" : "even"; int start = Enumerable.Range(limit, 10 - limit).First(k => k != third && k % 2 == 0 == evenEnd);
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Two cases for one code", Marks = 4, Level = 4, Ask = $"Naledi forgot her code. She remembers that the letter is C, that no digit is repeated, that the third digit is {third} and that the last digit is {ends}. The four digits make a number greater than {N(limit * 1000)}. She tries one code that fits. What is the probability that the locker opens? Give a fraction.", Reply = Reply.Exact(new Fraction(1, tries), rounded: 4),
                Slips =
                {
                    new Slip { Code = "count-for-probability", Typed = () => $"{tries}", Help = "That is the number of codes that fit. Only one of them opens the locker." }, new Slip { Code = "no-cases", Typed = () => $"1/{7 * (fe + fo) * left}", Help = $"If the first digit is {ends}, how many {ends} digits are left for the last place?" },
                    new Slip { Code = "no-cases", Typed = () => $"1/{7 * (fe + fo) * (left - 1)}", Help = $"The first digit is not always {ends}. Work with two cases." }, new Slip { Code = "third-digit-ignored", Typed = () => $"1/{7 * ((same + (third >= limit && third % 2 == 0 == evenEnd ? 1 : 0)) * 4 + (other + (third >= limit && third % 2 == 0 != evenEnd ? 1 : 0)) * 5)}", Help = $"The {third} is already in the third place. It can't be used again." }
                },
                Working = () => new[] { $"First digit {ends}: `{same} * 7 * 1 * {left - 1} = {same * 7 * (left - 1)}`", $"First digit {not}: `{other} * 7 * 1 * {left} = {other * 7 * left}`", $"Codes that fit: `{same * 7 * (left - 1)} + {other * 7 * left} = {tries}`", $"`P = 1/{tries}`" },
                Show = Look("Press the third digit first. The first digit can use up a key of the last row. When does this happen, and when not?", false),
                Prove = Look($"The first digit is {ends} here, so the last row has {left - 1} keys left. Press a first digit that is {not}: then it has {left}.", false, $"`P = 1/({same * 7 * (left - 1)} + {other * 7 * left}) = 1/{tries}`", Remembered, -1, (0, 2), (3, third), (1, start))
            });
        }
    }
}
