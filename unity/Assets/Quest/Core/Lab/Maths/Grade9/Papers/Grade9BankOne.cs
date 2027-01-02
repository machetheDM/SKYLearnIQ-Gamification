using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>The questions of Paper 1: numbers, patterns, algebra and graphs.</summary>
    public static partial class Grade9Bank
    {
        static void PaperOne()
        {
            NumbersOne(); IntegersOne(); ExponentsOne(); PatternsOne(); FunctionsOne(); ExpressionsOne(); EquationsOne(); GraphsOne();
        }

        static void NumbersOne()
        {
            Of(Grade9Maths.Numbers, "tile-rows");
            Add("lcm", "Lowest common multiple", 1, r =>
            {
                int g = r.N(2, 6); var (p, q) = r.One((2, 3), (3, 4), (2, 5), (3, 5), (4, 5)); int a = g * p, b = g * q, l = g * p * q;
                return T($"What is the lowest common multiple (LCM) of {a} and {b}?", l, $"{l} is the first number that is in the table of {a} and in the table of {b}.", (g, "That number divides both. It is a factor, and not a multiple."), (a * b, "That is a common multiple, but there is a smaller one."), (a + b, "Write down the multiples of both numbers. Don't add the numbers."));
            });
            Add("hcf", "Highest common factor", 1, r =>
            {
                int g = r.One(6, 8, 9, 12, 15); var (p, q) = r.One((2, 3), (3, 4), (2, 5), (3, 5), (4, 5)); int a = g * p, b = g * q, small = g % 2 == 0 ? 2 : 3;
                return T($"What is the highest common factor (HCF) of {a} and {b}?", g, $"`{a} = {g} xx {p}` and `{b} = {g} xx {q}`. {p} and {q} share no factor except 1.", (small, "That is a common factor, but there is a larger one."), (g * p * q, "That is a multiple of both numbers, and not a factor."), (b - a == g ? a : b - a, "A factor must divide both numbers without a remainder."));
            });
            Add("prime-factors", "Product of prime factors", 1, r =>
            {
                var (a, b, n) = r.One((3, 2, 72), (2, 3, 108), (4, 1, 48), (2, 2, 36), (3, 1, 24), (1, 3, 54), (4, 2, 144)); string W(int i, int j) => M((i == 1 ? "2" : $"2^{i}") + " xx " + (j == 1 ? "3" : $"3^{j}"));
                return C($"Which one is {n} as a product of its PRIME factors?", W(a, b), $"{W(a, b)} is {n}, and 2 and 3 are prime numbers.", (M($"{n / 6} xx 6"), "The product is right, but these factors are not prime numbers."), (W(b + (a == b ? 1 : 0), a), "Count again how often you can divide by 2, and how often by 3."), (W(a + 1, b + 1), ""));
            });
            Of(Grade9Maths.Numbers, "share-and-rate");
            Add("ratio-units", "Ratio of quantities with different units", 2, r =>
            {
                var (p, q) = r.One((2, 3), (3, 4), (2, 5), (3, 5), (3, 10), (1, 4)); int cm = 100 * r.N(1, 3); cm = q * (cm / q); int a = p * (cm / q); string m = Num(cm / 100.0);
                if (cm % 10 != 0) return null; int g = Gcd(a * 100, cm);
                return C($"Write the ratio {a} cm : {m} m in its simplest form.", Ratio(p, q), $"{m} m is {cm} cm, and {a} : {cm} is {Ratio(p, q)}.", (Ratio(a * 100 / g, cm / g), "First write both lengths in the same unit."), (Ratio(q, p), "Keep the order of the question."), (Ratio(p, p + q), "The second number is not the two parts together."));
            });
            Add("ratio-share", "Share an amount in a ratio", 2, r =>
            {
                var (a, b) = r.One((2, 3), (3, 4), (2, 5), (3, 5), (1, 4)); int one = 10 * r.N(3, 12), all = one * (a + b); var (x, y) = r.One(("Lwazi", "Aisha"), ("Zanele", "Pieter"), ("Thabo", "Naledi"));
                return T($"{x} and {y} share R{all} in the ratio {Ratio(a, b)}. How much does {y} get?", b * one, $"One part is `{all} -: {a + b} = {one}`, and {y} gets {b} parts.", (a * one, $"That is the share of {x}."), (all / 2, "The parts are not equal."), (Math.Round((double)all / b, 2), $"There are {a + b} parts altogether, and not {b}.")).Rands();
            });
            Add("trip-time", "Time of a trip", 2, r =>
            {
                int h = r.N(1, 4), speed = r.One(60, 80, 100), part = r.One(15, 30, 45); double t = h + part / 60.0, far = speed * t; string dec = Num(t), digits = dec.Substring(dec.IndexOf(',') + 1); string W(int hours, int min) => $"{hours} h {min} min"; string H = h == 1 ? "1 hour" : h + " hours";
                return C($"A bus travels {Num(far)} km at an average speed of {speed} km/h. How long does the trip take?", W(h, part), $"`{Num(far)} -: {speed} = {dec}`. {dec} hours is {H} and {part} minutes, because an hour has 60 minutes.", (W(h, int.Parse(digits)), $"{dec} hours is not {H} and {digits} minutes. An hour has 60 minutes."), (W(h + 1, part), ""), (W(h, part == 30 ? 20 : 60 - part), ""));
            });
            Add("inverse-proportion", "More workers need less time", 2, r =>
            {
                int w = r.N(2, 6), k = r.N(2, 3), d = k * r.N(2, 6), w2 = w * k;
                return T($"{w} workers build a wall in {d} days. How many days do {w2} workers need, if everybody works at the same speed?", d / k, $"The wall takes `{w} xx {d} = {w * d}` days of work, and `{w * d} -: {w2} = {d / k}`.", (d * k, "More workers need LESS time."), (d, "The number of workers changes the time."), (d + w2 - w, "Don't add. Work out how many days ONE worker would need.")).In("days");
            });
            Add("best-buy", "Compare prices", 2, r =>
            {
                int kg = r.N(18, 30); string W(int k, int each) => $"{k} kg for R{k * each}"; var size = r.Mix(1, 2, 5, 10);
                return C("Which bag of rice is the cheapest per kilogram?", W(size[0], kg), $"It costs R{kg} per kilogram. The other bags cost more per kilogram.", (W(size[1], kg + 2), size[1] < size[0] ? "You pay less for this bag, but you also get less rice." : "A large bag is not always cheaper. Divide the price by the kilograms."), (W(size[2], kg + 1), "Divide each price by the number of kilograms."), (W(size[3], kg + 4), ""));
            });
            Of(Grade9Maths.Numbers, "money-grows");
            Add("simple-interest", "Simple interest", 2, r =>
            {
                int p = 1000 * r.N(2, 9), i = r.One(5, 6, 8, 10), n = r.N(2, 5), all = p * i * n / 100;
                return T($"Sipho saves R{p} at {i}% SIMPLE interest per year. How much INTEREST does Sipho get in {n} years?", all, $"`{p} xx {Num(i / 100.0)} xx {n} = {all}`", (p + all, "That is the whole amount. The question asks only for the interest."), (p * i / 100, "That is the interest for one year."), (p * i * n / 10, "")).Rands();
            });
            Add("compound-formula", "Formula for compound interest", 2, r =>
            {
                int p = 1000 * r.N(2, 9), i = r.One(5, 6, 8, 12), n = r.N(3, 6); string d = Num(i / 100.0);
                return C($"R{p} is saved for {n} years at {i}% COMPOUND interest per year. Which calculation gives the final amount?", M($"{p}(1 + {d})^{n}"), $"Every year the amount is multiplied by `1 + {d}`, and that happens {n} times.", (M($"{p}(1 + {d} xx {n})"), "That is simple interest."), (M($"{p}(1 + {i})^{n}"), $"{i}% is {d}."), (M($"{p} xx {d}^{n}"), "The money that was there must stay: use 1 plus the rate."));
            });
            Add("discount", "Price after a discount", 1, r =>
            {
                int p = 40 * r.N(5, 20), i = r.One(10, 15, 20, 25), off = p * i / 100;
                return T($"A jacket costs R{p}. In a sale it costs {i}% less. What is the sale price?", p - off, $"{i}% of R{p} is R{off}, and `{p} - {off} = {p - off}`.", (off, "That is how much you save. Subtract it from the price."), (p + off, "The price goes down in a sale."), (p - i, $"{i}% is not R{i}.")).Rands();
            });
        }

        static void IntegersOne()
        {
            Of(Grade9Maths.Integers, "integer-steps");
            Add("integer-order", "Multiply before you add", 1, r =>
            {
                int a = r.N(2, 9), b = r.N(3, 12), c = r.N(2, 5);
                return T($"Calculate: `-{b} + {a} xx (-{c})`", -b - a * c, $"`{a} xx (-{c}) = -{a * c}`, and `-{b} - {a * c} = {-b - a * c}`.", ((a - b) * -c, "First multiply, and then add."), (-b + a * c, "A positive number times a negative number is negative."), (b - a * c, ""));
            });
            Add("integer-product", "Signs in a product", 1, r =>
            {
                int a = r.N(2, 6), b = r.N(2, 5), c = r.N(2, 4); bool three = r.N(0, 1) == 0; int v = three ? -a * b * c : a * b * c;
                return T($"Calculate: `(-{a})({(three ? "-" : "")}{b})(-{c})`", v, three ? "Three negative factors give a negative product." : "Two negative factors give a positive product.", (-v, "Count the minus signs. An even number gives a positive product, and an odd number a negative one."), (-a - b - c, "The brackets stand next to each other, so you multiply."), (three ? -a * b - c : a * b - c, ""));
            });
            Add("minus-square", "A minus sign in front of a square", 2, r =>
            {
                int a = r.N(3, 9), b = r.N(2, 20);
                return T($"Calculate: `-{a}^2 + {b}`", b - a * a, $"Only the {a} is squared: `-{a * a} + {b} = {b - a * a}`.", (a * a + b, $"`-{a}^2` means `-({a} xx {a})`."), (b - 2 * a, $"`{a}^2` is `{a} xx {a}`, and not `{a} xx 2`."), (-(a + b) * (a + b), ""));
            });
            Add("root-of-sum", "The root of a sum", 2, r =>
            {
                var (a, b, c) = r.Triple(); return T($"Calculate: `sqrt({a * a} + {b * b})`", c, $"First add under the root: `sqrt({c * c}) = {c}`.", (a + b, "First add under the root. The root of a sum is not the sum of the roots."), (c * c, "You still have to take the root."), ((c * c) / 2.0, "A root is not half of the number."));
            });
            Add("kinds-of-numbers", "Rational and irrational numbers", 1, r =>
            {
                bool rational = r.N(0, 1) == 0; int p = r.One(3, 5, 7, 11), s = r.N(3, 9), d = r.One(3, 7, 9);
                return rational ? C("Which one of these numbers is RATIONAL?", M($"sqrt({s * s})"), $"`sqrt({s * s}) = {s}`, and every whole number is rational.", (M($"sqrt({p})"), $"{p} is not a square, so its root goes on for ever without a pattern."), (M("pi"), "3,14 is only close to π."), (M($"sqrt({p * 2})"), ""))
                    : C("Which one of these numbers is IRRATIONAL?", M($"sqrt({p})"), $"{p} is not a square. Its root goes on for ever without a pattern.", (M($"sqrt({s * s})"), $"`sqrt({s * s}) = {s}`"), (M($"1/{d}"), "A fraction of two whole numbers is rational, even if its decimals go on for ever."), (M($"-{s},5"), "A decimal that ends is rational."));
            });
            Add("subtract-fractions", "Subtract fractions", 2, r =>
            {
                var (b, d) = r.One((3, 4), (4, 5), (2, 5), (3, 5), (2, 7)); int a = r.N(1, b - 1), c = r.N(1, d - 1); var v = new Fraction(a, b) - new Fraction(c, d); if (v.Top == 0 || a == c || Gcd(a, b) > 1 || Gcd(c, d) > 1) return null;
                return T($"Calculate: `{a}/{b} - {c}/{d}`", v, $"`{a * d}/{b * d} - {c * b}/{b * d} = {v}`", (new Fraction(a - c, b - d), "Don't subtract the tops and the bottoms. Write both fractions with the same bottom number."), (new Fraction(a - c, b * d), "Change the top numbers too."), (new Fraction(a, b) + new Fraction(c, d), ""));
            });
            Add("part-of-a-part", "A part that is used", 3, r =>
            {
                var (a, b) = r.One((3, 4), (2, 3), (4, 5), (5, 6)); var (c, d) = r.One((2, 5), (1, 3), (3, 8), (1, 4), (3, 5)); var full = new Fraction(a, b); var used = full * new Fraction(c, d); var v = full - used;
                return T($"A water tank is `{a}/{b}` full. A family uses `{c}/{d}` of the water IN the tank. What fraction of the tank is full now?", v, $"`{new Fraction(d - c, d)}` of the water is left, and `{new Fraction(d - c, d)} xx {a}/{b} = {v}`.", (full - new Fraction(c, d), "They used a part of the WATER, and not of the whole tank."), (used, "That is the part that they used."), (new Fraction(d - c, d), "The tank was not full at the start."));
            });
            Add("divide-by-fraction", "Divide by a fraction", 1, r =>
            {
                var (b, c) = r.One((2, 3), (3, 4), (2, 5), (3, 5)); int a = b * r.N(2, 6);
                return T($"Calculate: `{a} -: {b}/{c}`", a * c / b, $"`{a} xx {c}/{b} = {a * c / b}`", (new Fraction(a * b, c), $"You multiplied. Turn `{b}/{c}` around first."), (new Fraction(a, b * c), ""), (new Fraction(b, a * c), ""));
            });
            Add("temperature", "The difference between two temperatures", 1, r =>
            {
                int a = r.N(2, 9), b = r.N(10, 19); var place = r.One("Sutherland", "Bethlehem", "Barkly East");
                return T($"In {place} it was `-{a}`°C at six in the morning and {b}°C at noon. By how many degrees did the temperature rise?", a + b, $"`{b} - (-{a}) = {a + b}`", (b - a, "From below zero, it first rises to 0 and then further up."), (-a - b, "The temperature went up, so the change is positive."), (b, ""));
            });
        }

        static void ExponentsOne()
        {
            Of(Grade9Maths.Exponents, "exponent-stacks");
            Add("powers-multiplied", "Multiply powers of the same base", 1, r =>
            {
                int b = r.N(2, 7); var (m, n) = r.Two(3, 7);
                return T($"`{b}^{m} xx {b}^{n} = {b}^k`. What is the value of `k`?", m + n, $"There are `{m} + {n}` factors {b} altogether.", (m * n, "Count the factors: add the exponents when you multiply powers."), (b * b, ""), (Math.Abs(m - n), "You subtract the exponents only when you DIVIDE powers."));
            });
            Add("powers-divided", "Divide powers", 2, r =>
            {
                int d = r.N(2, 4), q = r.N(2, 5), low = r.N(2, 4), high = low * r.N(2, 3) + r.N(0, 1); if (high / low == high - low) return null; string X(int k, int e) => M($"{k}x^{(e > 9 ? $"({e})" : $"{e}")}");
                return C($"Simplify: `({q * d}x^{high})/({d}x^{low})`", X(q, high - low), $"`{q * d} -: {d} = {q}`, and `{high} - {low} = {high - low}`.", (X(q, high / low), "Subtract the exponents. Don't divide them."), (X(q * d - d, high - low), "DIVIDE the numbers in front."), (X(q, high + low), "You add the exponents only when you multiply."));
            });
            Add("power-of-power", "A power of a product", 2, r =>
            {
                int k = r.N(2, 5), n = r.N(3, 5);
                return C($"Simplify: `({k}x^{n})^2`", M($"{k * k}x^({2 * n})"), $"`{k}x^{n} xx {k}x^{n} = {k * k}x^({2 * n})`", (M($"{k}x^({2 * n})"), $"The {k} is squared too."), (M($"{k * k}x^({n + 2})"), "A power of a power: multiply the exponents."), (M($"{k * 2 + (k == 2 ? 2 : 0)}x^({2 * n})"), $"`{k}^2` is `{k} xx {k}`."));
            });
            Add("exponent-zero", "An exponent of zero", 1, r =>
            {
                int k = r.N(3, 9), c = r.N(2, 8);
                return T($"What is the value of `{k}x^0 + {c}`, if `x` is not 0?", k + c, $"`x^0 = 1`, so this is `{k} xx 1 + {c}`.", (c, "`x^0` is 1, and not 0."), (1 + c, $"Only the `x` has the exponent 0. The {k} stays."), (k * c, ""));
            });
            Add("negative-exponent", "A negative exponent", 1, r =>
            {
                int b = r.N(2, 5), n = r.N(2, 3), v = (int)Math.Pow(b, n);
                return T($"Calculate: `{b}^(-{n})`", new Fraction(1, v), $"`{b}^(-{n}) = 1/{b}^{n} = 1/{v}`", (-v, "A negative exponent means 1 divided by the power. It doesn't make the number negative."), (-b * n, "An exponent does not mean: times."), (v, "What does the minus sign in the exponent do?"));
            });
            Add("scientific-large", "Large numbers in scientific notation", 1, r =>
            {
                int a = r.N(1, 9), b = r.N(1, 9), c = r.N(1, 9), e = r.N(6, 8); string n = Quest.Text.Num((a * 100 + b * 10 + c) * Math.Pow(10, e - 2));
                return C($"Write {n} in scientific notation.", M($"{a},{b}{c} xx 10^{e}"), $"The comma moves {e} places to the left.", (M($"{a}{b}{c} xx 10^{e - 2}"), "The value is right, but the first number must be between 1 and 10."), (M($"{a},{b}{c} xx 10^(-{e})"), "A large number has a positive exponent."), (M($"{a},{b}{c} xx 10^{e - 2}"), "Count the places that the comma moves, and not the zeros."));
            });
            Add("scientific-small", "Small numbers in scientific notation", 2, r =>
            {
                int a = r.N(1, 9), b = r.N(1, 9), e = r.N(3, 6); string n = "0," + new string('0', e - 1) + a + b;
                return C($"Write {n} in scientific notation.", M($"{a},{b} xx 10^(-{e})"), $"The comma moves {e} places to the right.", (M($"{a},{b} xx 10^{e}"), "A number smaller than 1 has a negative exponent."), (M($"{a},{b} xx 10^(-{e - 1})"), "Count the places that the comma moves, and not the zeros."), (M($"{a}{b} xx 10^(-{e + 1})"), "The value is right, but the first number must be between 1 and 10."));
            });
            Add("exponent-equation", "An equation with x in the exponent", 2, r =>
            {
                var (b, x) = r.One((2, 5), (2, 6), (3, 4), (3, 3), (5, 3), (4, 3), (2, 7)); int v = (int)Math.Pow(b, x);
                return T($"Solve for `x`: `{b}^x = {v}`", x, $"`{v} = {b}^{x}`", (new Fraction(v, b), $"`{b}^x` is not `{b} xx x`."), (v - b, ""), (x + 1, $"Count again: how many factors {b} give {v}?"));
            });
            Add("equal-powers-added", "Add two equal powers", 3, r =>
            {
                int n = r.N(3, 8); string W(int b, int e) => M($"{b}^{(e > 9 ? $"({e})" : $"{e}")}");
                return C($"Which one is equal to `2^{n} + 2^{n}`?", W(2, n + 1), $"`2^{n} + 2^{n} = 2 xx 2^{n} = 2^{n + 1}`", (W(4, n), "You may not add the bases."), (W(2, 2 * n), $"That is `2^{n} xx 2^{n}`."), (W(4, 2 * n), ""));
            });
        }

        static void PatternsOne()
        {
            Of(Grade9Maths.Patterns, "pattern-builder");
            Add("next-term", "The next term with a constant difference", 1, r =>
            {
                int d = r.Signed(3, 8), a = r.N(-9, 9); int t(int n) => a + (n - 1) * d;
                return T($"What is the next term of this pattern? {Row(t(1), t(2), t(3), t(4))}", t(5), d > 0 ? $"Each term is {d} more than the one before." : $"Each term is {-d} less than the one before.", (t(6), "That is one term too far."), (t(4) - d, "The pattern goes the other way."), (t(4) + (d > 0 ? d + 1 : d - 1), $"The difference is always the same: `{d}`."));
            });
            Add("next-term-ratio", "The next term with a constant ratio", 1, r =>
            {
                int q = r.One(2, 3, -2, -3), a = r.N(1, 4); int t(int n) => a * (int)Math.Pow(q, n - 1);
                return T($"What is the next term of this pattern? {Row(t(1), t(2), t(3), t(4))}", t(5), $"Each term is the one before, times `{q}`.", (2 * t(4) - t(3), "The difference is not constant. Divide each term by the one before it."), (-t(5), "Look at the signs of the terms."), (t(4) + q, "Multiply, and don't add."));
            });
            Add("general-term", "The general term of a pattern", 2, r =>
            {
                int d = r.Signed(2, 7), c = r.Signed(1, 9); int t(int n) => d * n + c; if (c == d) return null;
                return E($"Write down the general term, `T_n`, of this pattern: {Row(t(1), t(2), t(3), t(4))}", Sum((d, "n"), (c, "")), Form.Any, $"The difference is `{d}`, and the term before the first one would be `{c}`.", (Sum((1, "n"), (d, "")), $"The difference goes in FRONT of `n`. Test your rule with `n = 1`."), (Sum((d, "n"), (t(1), "")), "Test your rule with `n = 1`. It must give the first term."), (Sum((-d, "n"), (c, "")), ""));
            });
            Add("which-term", "Find the place of a term", 2, r =>
            {
                int d = r.N(3, 7), c = r.Signed(1, 8), n = r.N(9, 25), v = d * n + c;
                return T($"The general term of a pattern is `T_n = {Sum((d, "n"), (c, ""))}`. Which term is equal to {v}?", n, $"Solve `{Sum((d, "n"), (c, ""))} = {v}`: `n = {n}`.", (d * v + c, $"{v} is the term, and not its place."), (new Fraction(v + c, d), "Do the opposite: first take away the number at the end."), (v, ""));
            });
            Add("term-of-square-rule", "A term from a rule with a square", 1, r =>
            {
                int c = r.Signed(1, 9), n = r.N(4, 9);
                return T($"`T_n = {Sum((1, "n^2"), (c, ""))}`. Calculate `T_{n}`.", n * n + c, $"`{n}^2 {(c < 0 ? "-" : "+")} {Math.Abs(c)} = {n * n + c}`", (2 * n + c, $"`{n}^2` is `{n} xx {n}`."), ((n + c) * (n + c), "Square first, and then add."), (n * n - c, ""));
            });
            Add("square-pattern", "The rule of a pattern with squares or cubes", 2, r =>
            {
                int kind = r.N(0, 2), c = r.N(1, 6); int t(int n) => kind == 0 ? n * n + c : kind == 1 ? n * n * n : n * n - c; string rule = kind == 0 ? $"n^2 + {c}" : kind == 1 ? "n^3" : $"n^2 - {c}";
                return C($"Which rule gives this pattern? {Row(t(1), t(2), t(3), t(4))}", M("T_n = " + rule), $"Test it with `n = 3`: it gives `{t(3)}`, and that is the third term.", (M("T_n = " + Sum((t(2) - t(1), "n"), (2 * t(1) - t(2), ""))), "That rule is right for the first two terms only. Test it with `n = 3`."), (M(kind == 1 ? "T_n = 3n" : $"T_n = 2n {(kind == 0 ? "+" : "-")} {c}"), kind == 1 ? "`n^3` is not `3n`." : "`n^2` is not `2n`."), (M(kind == 1 ? "T_n = n^2" : "T_n = n^2"), "Test your rule with `n = 1` and with `n = 3`."));
            });
            Add("matches", "A rule for figures of matches", 2, r =>
            {
                int d = r.N(2, 5), a = d + r.N(1, 2), n = r.One(20, 25, 30, 40), v = a + (n - 1) * d;
                return T($"Figure 1 is made of {a} matches. Every next figure needs {d} matches more than the one before. How many matches does figure {n} need?", v, $"Figure {n} comes {n - 1} steps after figure 1: `{a} + {n - 1} xx {d} = {v}`.", (a + n * d, $"From figure 1 to figure {n} there are only {n - 1} steps."), (a * n, "Only the first figure has so many new matches."), (n * d, "Don't forget figure 1."));
            });
        }

        static void FunctionsOne()
        {
            Of(Grade9Maths.Functions, "pattern-builder");
            Add("use-a-rule", "Put a negative number into a rule", 1, r =>
            {
                int m = -r.N(2, 6), c = r.Signed(1, 9), x = -r.N(2, 6);
                return T($"`y = {Sum((m, "x"), (c, ""))}`. Calculate `y` if `x = {x}`.", m * x + c, $"`{m} xx ({x}) = {m * x}`, and `{m * x} {(c < 0 ? "-" : "+")} {Math.Abs(c)} = {m * x + c}`.", (-m * x + c, "Two negative numbers give a positive product."), (m + x + c, $"`{m}x` means `{m}` TIMES `x`."), (m * x - c, ""));
            });
            Add("output-to-input", "From the output back to the input", 2, r =>
            {
                int m = r.N(2, 7), c = r.Signed(2, 9), x = r.N(3, 9), y = m * x + c;
                return T($"The rule of a table is `y = {Sum((m, "x"), (c, ""))}`. For which value of `x` is `y = {y}`?", x, $"Go back: `{y} {(c < 0 ? "+" : "-")} {Math.Abs(c)} = {m * x}`, and `{m * x} -: {m} = {x}`.", (m * y + c, $"{y} is the output. Work back to the input."), (new Fraction(y + c, m), "Do the opposite of the last step first."), (m * x, "One step is left."));
            });
            Add("rule-of-table", "Choose the rule of a table", 2, r =>
            {
                int m = r.N(2, 6), c = r.Signed(1, 7); string W(int a, int b) => M("y = " + Sum((a, "x"), (b, "")));
                return C($"In a table, the `x`-values 1, 2, 3 and 4 have the `y`-values {string.Join(", ", new[] { 1, 2, 3, 4 }.Select(x => Quest.Text.Num(m * x + c)).Take(3))} and {Quest.Text.Num(4 * m + c)}. What is the rule?", W(m, c), $"`y` changes by {m} for every step of `x`. Before the first step it would be `{c}`.", (W(1, m), $"`y` changes by {m} each time, so `x` is multiplied by {m}."), (W(m + c, 0), "That rule works for `x = 1` only."), (W(m, -c), "Test the rule with `x = 1`."));
            });
            Add("flow-diagram", "The steps of a flow diagram", 1, r =>
            {
                int m = r.N(2, 6), c = r.N(2, 9), x = -r.N(2, 7);
                return T($"A flow diagram multiplies the input by {m}, and then subtracts {c}. The input is `{x}`. What is the output?", m * x - c, $"`{x} xx {m} = {m * x}`, and `{m * x} - {c} = {m * x - c}`.", (m * (x - c), "Keep the order: first multiply, and then subtract."), (-m * x - c, "Mind the sign of the input."), (m * x + c, "The second step subtracts."));
            });
            Add("dependent-variable", "Which variable depends on the other", 1, r =>
            {
                var (one, two, say) = r.One(("The cost", "The distance", "The cost of a taxi trip grows with the distance."), ("The height of the water", "The time", "A tap fills a bath, and the water rises as time passes."), ("The pay", "The number of hours", "Ayanda gets R45 for every hour of work."));
                return C($"{say} Which one is the DEPENDENT variable?", one, $"{one} depends on {two.Substring(0, 1).ToLowerInvariant() + two.Substring(1)}.", (two, "That one is independent: the other one follows from it."), ("Both", "One of them follows from the other."), ("Neither", "One of them follows from the other."));
            });
            Add("square-of-negative", "The square of a negative input", 2, r =>
            {
                int x = -r.N(2, 7), c = r.N(1, 9);
                return T($"`y = x^2 - {c}`. Calculate `y` if `x = {x}`.", x * x - c, $"`({x})^2 = {x * x}`, and `{x * x} - {c} = {x * x - c}`.", (-x * x - c, $"`({x})^2` is `({x}) xx ({x})`, and that is positive."), (2 * x - c, $"Squaring is not the same as multiplying by 2."), (x * x + c, ""));
            });
        }

        static void ExpressionsOne()
        {
            Of(Grade9Maths.Expressions, "garden-beds");
            Add("coefficient", "Coefficient", 1, r =>
            {
                int a = -r.N(2, 9), b = r.N(2, 9), c = r.N(2, 9); if (b == c || b == -a || c == -a) return null;
                return T($"What is the coefficient of `x^2` in `{c} {(a < 0 ? "-" : "+")} {Math.Abs(a)}x^2 + {b}x`?", a, "The coefficient is the number in front of `x^2`, with its sign.", (-a, "The minus sign belongs to the coefficient."), (2, "That is the exponent."), (b, "That is the coefficient of `x`."));
            });
            Add("degree", "Degree of an expression", 1, r =>
            {
                int top = r.N(4, 6), k = r.N(2, 9), c = r.One(7, 8, 9); if (k == top || k == 3) return null;
                return T($"What is the degree of `{k}x^3 - x^{top} + {c}`?", top, $"The highest exponent of `x` is {top}.", (3, "Look for the HIGHEST exponent. It needn't stand in the first term."), (k, "The degree is an exponent, and not a number in front."), (top + 3, "Don't add the exponents."));
            });
            Add("like-terms", "Add like terms with two letters", 1, r =>
            {
                int a = r.N(5, 9), b = r.N(2, 6), c = r.N(2, 4), d = b + r.N(1, 5);
                return E($"Simplify: `{a}x - {b}y - {c}x + {d}y`", Sum((a - c, "x"), (d - b, "y")), Form.Simplest, $"`{a}x - {c}x = {Sum((a - c, "x"))}` and `-{b}y + {d}y = {Sum((d - b, "y"))}`", (Sum((a + c, "x"), (d - b, "y")), "The sign in FRONT of a term belongs to it."), (Sum((a - c, "x"), (b + d, "y")), "The sign in FRONT of a term belongs to it."), ($"{a - c + d - b}xy", "`x` and `y` are not like terms."));
            });
            Add("like-terms-square", "x² and x are not like terms", 1, r =>
            {
                int a = r.N(3, 8), b = r.N(2, 6), c = r.N(1, 2), d = r.N(2, 6);
                return E($"Simplify: `{a}x^2 + {b}x - {Sum((c, "x^2"))} + {d}x`", Sum((a - c, "x^2"), (b + d, "x")), Form.Simplest, $"`{a}x^2 - {Sum((c, "x^2"))} = {Sum((a - c, "x^2"))}` and `{b}x + {d}x = {b + d}x`", ($"{a - c + b + d}x^3", "`x^2` and `x` are not like terms. Keep them apart."), (Sum((a - c, "x^4"), (b + d, "x^2")), "When you add like terms, the exponents stay the same."), (Sum((a + c, "x^2"), (b + d, "x")), "One of the terms is subtracted."));
            });
            Add("minus-times-bracket", "A negative number times a bracket", 1, r =>
            {
                int k = r.N(2, 6), a = r.N(2, 5), b = r.N(2, 9);
                return E($"Multiply: `-{k}({a}x - {b})`", Sum((-k * a, "x"), (k * b, "")), Form.NoBrackets, $"`-{k} xx {a}x = -{k * a}x` and `-{k} xx (-{b}) = {k * b}`", (Sum((-k * a, "x"), (-k * b, "")), "A negative number times a negative number is positive."), (Sum((-k * a, "x"), (-b, "")), "Multiply BOTH terms in the bracket."), (Sum((k * a, "x"), (-k * b, "")), ""));
            });
            Add("two-brackets", "Multiply two brackets", 2, r =>
            {
                var (a, b) = r.Two(2, 9); if (a == b) return null;
                return E($"Multiply: `(x + {a})(x - {b})`", Poly("x", 1, a - b, -a * b), Form.NoBrackets, $"`x^2 - {b}x + {a}x - {a * b}`", (Poly("x", 1, 0, -a * b), $"There are two more products: `x xx (-{b})` and `{a} xx x`."), (Poly("x", 1, b - a, -a * b), "Check the signs of the two middle terms."), (Poly("x", 1, a - b, a * b), $"`{a} xx (-{b})` is negative."));
            });
            Add("square-of-bracket", "The square of a bracket", 2, r =>
            {
                int a = r.Signed(3, 9), m = Math.Abs(a); string s = a < 0 ? "-" : "+";
                return E($"Multiply: `(x {s} {m})^2`", Poly("x", 1, 2 * a, a * a), Form.NoBrackets, $"`(x {s} {m})(x {s} {m})` has two equal middle terms: `{s}{m}x` and `{s}{m}x`.", (Poly("x", 1, 0, a * a), "The square of a bracket has a middle term. Write the bracket twice."), (Poly("x", 1, a, a * a), "There are TWO equal middle terms."), (Poly("x", 1, 2 * a, -a * a), "A square is never negative."));
            });
            Add("sum-times-difference", "A sum times a difference", 2, r =>
            {
                int k = r.N(2, 5), b = r.N(2, 9); if (k == b) return null;
                return E($"Multiply: `({k}x + {b})({k}x - {b})`", Poly("x", k * k, 0, -b * b), Form.NoBrackets, $"The middle terms are `-{k * b}x` and `+{k * b}x`, and together they are 0.", (Poly("x", k * k, 0, b * b), $"`{b} xx (-{b})` is negative."), (Poly("x", k, 0, -b * b), $"`{k}x xx {k}x = {k * k}x^2`"), (Poly("x", k * k, -2 * k * b, -b * b), "The two middle terms have different signs."));
            });
            Add("substitute", "Put a negative number into an expression", 2, r =>
            {
                int a = r.N(2, 4), b = r.N(2, 6), x = -r.N(2, 5), v = a * x * x - b * x;
                return T($"Calculate the value of `{a}x^2 - {b}x` if `x = {x}`.", v, $"`{a} xx {x * x} - {b} xx ({x}) = {a * x * x} + {-b * x} = {v}`", (a * x * x + b * x, $"`-{b} xx ({x})` is positive."), (a * a * x * x - b * x, $"Only the `x` is squared, and not the {a}."), (-a * x * x - b * x, $"`({x})^2` is positive."));
            });
            Add("words-to-algebra", "From words to an expression", 1, r =>
            {
                int a = r.N(3, 9), b = r.N(2, 9); bool sum = r.N(0, 1) == 0; if (a == b) return null;
                return sum ? C($"Which expression means: the product of {a}, and the sum of `x` and {b}?", M($"{a}(x + {b})"), $"First the sum `x + {b}`, and then {a} times the WHOLE sum.", (M($"{a}x + {b}"), $"There, only `x` is multiplied by {a}."), (M($"{a} + x + {b}"), "A product means: multiply."), (M($"{a} + {b}x"), ""))
                    : C($"Which expression means: {b} less than {a} times `x`?", M($"{a}x - {b}"), $"Take {b} away from `{a}x`.", (M($"{b} - {a}x"), $"{b} is taken away. It comes second."), (M($"{a}(x - {b})"), $"The {b} is taken away after the multiplication."), (M($"{b} - {a} + x"), ""));
            });
            Add("area-with-x", "Area of a rectangle with x", 2, r =>
            {
                int k = r.N(2, 5), b = r.N(2, 9);
                return E($"A rectangle is `{k}x` long and `x + {b}` wide. Write its area without brackets.", Poly("x", k, k * b, 0), Form.NoBrackets, $"`{k}x(x + {b}) = {k}x^2 + {k * b}x`", (Poly("x", k, b), "Multiply BOTH terms of the width by the length."), (Poly("x", 2 * k + 2, 2 * b), "That is the perimeter."), (Poly("x", k + k * b, 0), "`x` times `x` is `x^2`."));
            });
            Of(Grade9Maths.Expressions, "cut-the-square");
            Add("common-factor", "Take out a common factor", 2, r =>
            {
                int g = r.N(2, 6); var (a, b) = r.One((2, 3), (3, 2), (1, 2), (3, 4), (2, 5)); string inner = Sum((a, "x"), (-b, ""));
                return E($"Factorise fully: `{g * a}x^2 - {g * b}x`", $"{g}x({inner})", Form.Full, $"`{g}x` divides both terms: `{g}x xx {Sum((a, "x"))}` and `{g}x xx {b}`.", ($"{g}x({Sum((a, "x"), (-g * b, ""))})", "Divide BOTH terms by the common factor."), ($"{g}x^2({Sum((a, ""), (-b, ""))})", "The second term has only one `x`."), ($"{g}x({Sum((a, "x"), (b, ""))})", "Check your answer: multiply it out again."));
            });
            Add("difference-of-squares", "Difference of two squares", 2, r =>
            {
                int a = r.N(1, 1) * r.One(1, 2, 3), b = r.One(4, 5, 7, 8, 9, 10); string ax = Sum((a, "x")); if (Gcd(a, b) > 1) return null;
                return E($"Factorise: `{Sum((a * a, "x^2"), (-b * b, ""))}`", $"({ax} + {b})({ax} - {b})", Form.Full, a == 1 ? $"`{b * b} = {b}^2`, so the two squares are `x^2` and `{b}^2`." : $"`{a * a}x^2 = ({ax})^2` and `{b * b} = {b}^2`", ($"({ax} - {b})^2", "That gives a middle term when you multiply it out."), ($"({ax} - {b * b})({ax} + 1)", "Use the ROOTS of the two squares."), ($"({ax} + {b})^2", "One bracket has a plus, and the other one a minus."));
            });
            Add("factorise-twice", "Factorise in two steps", 3, r =>
            {
                int k = r.N(2, 5), b = r.N(2, 6);
                return C($"Factorise FULLY: `{k}x^2 - {k * b * b}`", M($"{k}(x + {b})(x - {b})"), $"First take out {k}: `{k}(x^2 - {b * b})`. Then there is a difference of two squares in the bracket.", (M($"{k}(x^2 - {b * b})"), "This is right so far, but the bracket can be factorised too."), (M($"{k}(x - {b})^2"), "That gives a middle term when you multiply it out."), (M($"({k}x + {b})(x - {b})"), "Check your answer: multiply it out again."));
            });
            Add("trinomial", "Factorise a trinomial", 2, r =>
            {
                int p = r.Signed(2, 7), q = r.Signed(2, 7); if (p == q || p == -q) return null; string F(int i, int j) => $"({Sum((1, "x"), (i, ""))})({Sum((1, "x"), (j, ""))})";
                return E($"Factorise: `{Poly("x", 1, p + q, p * q)}`", F(p, q), Form.Full, $"`{p}` and `{q}` have the product `{p * q}` and the sum `{p + q}`.", (F(-p, -q), $"The two numbers must have the sum `{p + q}`."), (F(p, -q), $"The two numbers must have the product `{p * q}`."), (F(1, p * q), $"The product is right, but the sum must be `{p + q}`."));
            });
            Add("divide-by-monomial", "Divide by one term", 2, r =>
            {
                int d = r.N(2, 4), a = r.N(2, 5), b = r.N(2, 7);
                return E($"Simplify: `({d * a}x^2 - {d * b}x)/({d}x)`, where `x` is not 0.", Sum((a, "x"), (-b, "")), Form.Simplest, $"Divide each term by `{d}x`: `{a}x` and `{b}`.", (Sum((a, "x"), (-d * b, "x")), "Divide BOTH terms."), (Sum((a, "x^2"), (-b, "x")), "Divide the letters too."), (Sum((a, ""), (-b, "")), "`x^2` divided by `x` is `x`."));
            });
            Add("add-fractions-x", "Add fractions with x", 3, r =>
            {
                var (a, b) = r.One((2, 3), (3, 4), (2, 5), (3, 5), (4, 5)); int s = a + b, m = a * b;
                return C($"Simplify: `x/{a} + x/{b}`", M($"({s}x)/{m}"), $"`({b}x)/{m} + ({a}x)/{m} = ({s}x)/{m}`", (M($"(2x)/{s}"), "Don't add the bottoms. Write both fractions with the same bottom number."), (M($"(2x)/{m}"), "Change the top numbers too."), (M($"(x^2)/{m}"), "That is the product of the two fractions."));
            });
            Add("cancel-a-bracket", "Factorise before you cancel", 3, r =>
            {
                int b = r.N(2, 9);
                return E($"Simplify: `(x^2 - {b * b})/(x - {b})`, where `x` is not {b}.", $"x + {b}", Form.Simplest, $"`((x + {b})(x - {b}))/(x - {b}) = x + {b}`", ($"x - {b}", $"Factorise the top: one factor is `x - {b}`. What is the other one?"), ($"x^2 + {b}", "You can't cancel single terms. Factorise the top first."), ($"x + {b * b}", ""));
            });
        }

        static void EquationsOne()
        {
            Of(Grade9Maths.Equations, "equation-balance");
            Add("equation-two-steps", "An equation with two steps", 1, r =>
            {
                int a = r.N(2, 8), b = r.N(2, 15), x = r.N(2, 12); bool plus = r.N(0, 1) == 0; int c = plus ? a * x + b : a * x - b;
                return T($"Solve for `x`: `{a}x {(plus ? "+" : "-")} {b} = {c}`", x, $"`{a}x = {a * x}`, so `x = {x}`.", (new Fraction(plus ? c + b : c - b, a), $"Do the opposite: {(plus ? $"subtract {b}" : $"add {b}")} on both sides."), (a * x, "One step is left."), (a * x - a, $"`{a}x` means {a} TIMES `x`, so divide."));
            });
            Add("equation-both-sides", "An equation with x on both sides", 2, r =>
            {
                int c = r.N(1, 4), a = c + r.N(2, 5), x = r.Signed(2, 9), b = r.N(2, 12), d = (a - c) * x + b; if (d == 0) return null;
                return T($"Solve for `x`: `{a}x + {b} = {Sum((c, "x"), (d, ""))}`", x, $"`{a - c}x = {(a - c) * x}`, so `x = {x}`.", (new Fraction(d - b, a + c), "Take the same number of x's away on both sides."), (new Fraction(d + b, a - c), $"Subtract {b} on both sides."), (-x, "Check the signs: put your answer into the equation."));
            });
            Add("equation-bracket", "An equation with a bracket", 2, r =>
            {
                int a = r.N(2, 6), b = r.N(2, 9), x = r.N(-4, 12); if (x == 0) return null; int c = a * (x - b);
                return T($"Solve for `x`: `{a}(x - {b}) = {c}`", x, $"`{a}x - {a * b} = {c}`, so `{a}x = {a * x}`.", (new Fraction(c + b, a), $"The {a} multiplies BOTH terms of the bracket."), (x - b, $"Add {b} too."), (x - 2 * b, $"Do the opposite of subtracting {b}."));
            });
            Add("equation-fraction", "An equation with a fraction", 2, r =>
            {
                int a = r.N(2, 6), b = r.N(2, 9), k = r.N(2, 9), x = a * k;
                return T($"Solve for `x`: `x/{a} + {b} = {k + b}`", x, $"`x/{a} = {k}`, so `x = {k} xx {a}`.", (new Fraction(k, a), $"Do the opposite of dividing by {a}."), (a * (k + b) - b, $"First subtract {b}, and then multiply."), (a * (k + 2 * b), $"Subtract {b} on both sides."));
            });
            Add("square-equation", "An equation with a square", 2, r =>
            {
                int n = r.N(4, 12);
                return C($"Solve for `x`: `x^2 = {n * n}`", M($"x = {n}") + " or " + M($"x = -{n}"), $"`{n}^2 = {n * n}` and `(-{n})^2 = {n * n}` too.", (M($"x = {n}") + " only", "There is a negative number with this square too."), (M($"x = {Num(n * n / 2.0)}"), "A square root is not half of the number."), (M($"x = {n * n}") + " or " + M($"x = -{n * n}"), "Take the root."));
            });
            Add("consecutive", "Words that become an equation", 3, r =>
            {
                int n = r.N(12, 60), s = 3 * n + 3;
                return T($"Three whole numbers follow each other, such as 7, 8 and 9. Their sum is {s}. What is the SMALLEST of the three numbers?", n, $"`x + (x + 1) + (x + 2) = {s}`, so `3x = {3 * n}` and `x = {n}`.", (n + 1, "That is the middle number."), (n + 2, "That is the largest number."), (s / 3 - 2 == n ? n + 3 : s / 3 - 2, ""));
            });
            Add("equation-from-ages", "Choose the equation for a story", 2, r =>
            {
                int k = r.N(3, 5), x = r.N(8, 14), s = (k + 1) * x; var (child, parent) = r.One(("Thabo", "Thabo's mother"), ("Lerato", "Lerato's father"), ("Imran", "Imran's uncle"));
                return C($"{child} is `x` years old. {parent} is {k} times as old. Together they are {s} years old. Which equation fits?", M($"x + {k}x = {s}"), $"The two ages are `x` and `{k}x`, and their sum is {s}.", (M($"x + {k} = {s}"), $"{k} TIMES as old means `{k}x`."), (M($"{k}x = {s}"), $"{s} is the sum of BOTH ages."), (M($"x + (x + {k}) = {s}"), $"That is {k} years older, and not {k} times as old."));
            });
            Of(Grade9Maths.Equations, "algebra-tiles");
            Add("zero-product", "A product that is zero", 2, r =>
            {
                int a = r.N(2, 9), b = r.N(2, 9); if (a == b) return null; string W(int p, int q) => $"x = {p} or x = {q}";
                return T($"Solve for `x`: `(x - {a})(x + {b}) = 0`", W(a, -b), $"One of the brackets must be 0: `x - {a} = 0` or `x + {b} = 0`.", (W(-a, b), $"Ask for each bracket: for which `x` is it 0? `{a} - {a} = 0`."), (W(a, b), $"`{b} + {b}` is not 0."), (W(0, a), "")).As(Reply.Values(W(a, -b)));
            });
            Add("factor-equation", "An equation without a number term", 3, r =>
            {
                int a = r.N(2, 9); string W(int p, int q) => $"x = {p} or x = {q}";
                return T($"Solve for `x`: `x^2 - {a}x = 0`", W(0, a), $"`x(x - {a}) = 0`, so `x = 0` or `x = {a}`.", ($"x = {a}", "Don't divide by `x`, because then you lose an answer. Factorise."), (W(0, -a), $"`x - {a} = 0` if `x = {a}`."), (W(a, -a), "")).As(Reply.Values(W(0, a)));
            });
        }

        static void GraphsOne()
        {
            Of(Grade9Maths.Graphs, "line-graphs");
            Add("y-intercept", "Read the y-intercept from an equation", 1, r =>
            {
                int m = r.Signed(2, 5), c = r.Signed(2, 9); if (Math.Abs(m) == Math.Abs(c)) return null;
                return T($"Write down the coordinates of the point where the graph of `y = {Sum((m, "x"), (c, ""))}` cuts the `y`-axis.", P(0, c), "On the `y`-axis, `x = 0`.", (P(c, 0), "That point is on the `x`-axis."), (P(0, m), "The number in front of `x` is the gradient."), (P(0, -c), "")).As(Reply.Point(P(0, c)));
            });
            Add("x-intercept", "Calculate the x-intercept", 2, r =>
            {
                int m = r.Signed(2, 5), x = r.Signed(1, 6), c = -m * x; if (c == x) return null;
                return T($"Calculate the coordinates of the point where the graph of `y = {Sum((m, "x"), (c, ""))}` cuts the `x`-axis.", P(x, 0), $"On the `x`-axis, `y = 0`: `{m}x = {-c}`, so `x = {x}`.", (P(0, c), "That is the `y`-intercept."), (P(-x, 0), "Check the sign when you solve the equation."), (P(0, x), "On the `x`-axis, the SECOND number is 0.")).As(Reply.Point(P(x, 0)));
            });
            Add("gradient-two-points", "Gradient from two points", 2, r =>
            {
                int m = r.Signed(2, 4), run = r.N(2, 4), x = r.N(-3, 2), y = r.N(-4, 4);
                return T($"Calculate the gradient of the line through `{P(x, y)}` and `{P(x + run, y + m * run)}`.", m, $"`y` changes by `{m * run}` while `x` changes by `{run}`, and `{m * run} -: {run} = {m}`.", (new Fraction(1, m), "The change of `y` goes on top."), (-m, "Subtract in the same order on top and at the bottom."), (m * run, "Divide by the change of `x` too."));
            });
            Add("flat-line", "Lines parallel to the axes", 2, r =>
            {
                int a = r.Signed(2, 8), b = r.Signed(2, 8); bool flat = r.N(0, 1) == 0; if (a == b) return null;
                return C($"Which line goes through `{P(a, b)}` and is parallel to the `{(flat ? "x" : "y")}`-axis?", M(flat ? $"y = {b}" : $"x = {a}"), flat ? $"Every point of this line has the `y`-value `{b}`." : $"Every point of this line has the `x`-value `{a}`.", (M(flat ? $"x = {a}" : $"y = {b}"), $"That line is parallel to the `{(flat ? "y" : "x")}`-axis."), (M(flat ? $"y = {a}" : $"x = {b}"), "You used the other coordinate."), (M($"y = {Sum((b, "x"))}"), "That line is not parallel to an axis."));
            });
            Add("parallel-line", "Equations of parallel lines", 2, r =>
            {
                int m = r.Signed(2, 6), c = r.N(1, 8), d = r.N(1, 8); if (c == d || d == m) return null; string L(Fraction a, int b) => M("y = " + Sum((a, "x"), (b, "")));
                return C($"Which line is parallel to the line {L(m, c)}?", L(m, -d), "Parallel lines have the same gradient.", (L(-m, c), "This line goes the other way."), (L(1, c), "The same number at the end means the same `y`-intercept, and not the same direction."), (L(new Fraction(1, m), -d), ""));
            });
            Add("point-on-line", "Test if a point lies on a line", 1, r =>
            {
                int m = r.Signed(2, 4), c = r.Signed(1, 6), x = r.Signed(1, 4), y = m * x + c; string rule = Sum((m, "x"), (c, ""));
                return C($"Which point lies on the line `y = {rule}`?", M(P(x, y)), $"Put in `x = {x}`: `y = {y}`.", (M(P(y, x)), "The `x`-value comes first."), (M(P(x, y + (c > 0 ? -2 * c : 1))), $"Put in `x = {x}` and calculate `y`."), (M(P(c, 0)), "")); 
            });
            Add("falling-line", "Which line goes down", 1, r =>
            {
                int a = r.N(2, 5), b = r.N(2, 9), c = r.N(2, 9);
                return C("Which one of these graphs goes DOWN from left to right?", M($"y = {Sum((-a, "x"), (b, ""))}"), "Its gradient is negative.", (M($"y = {a}x - {c}"), "Here only the `y`-intercept is negative. Look at the number in front of `x`."), (M($"y = {b}"), "This line is horizontal."), (M("y = x"), "Its gradient is 1, so it goes up."));
            });
            Add("line-in-picture", "Equation of a line in a picture", 2, r =>
            {
                int m = r.One(1, 2, -1, -2), c = r.One(-3, -2, 2, 3); string L(int a, int b) => M("y = " + Sum((a, "x"), (b, "")));
                return C("What is the equation of the line in the picture?", L(m, c), $"The line cuts the `y`-axis at `{c}`, and it goes {(m > 0 ? "up" : "down")} {Math.Abs(m)} for every step to the right.", (L(-m, c), "Does the line go up or down from left to right?"), (L(m, -c), "Read where the line cuts the `y`-axis."), (L(c, m), "You changed the gradient and the `y`-intercept around."))
                    .Look(f => { f.Axes(); f.Long(m, c); f.Dot(0, c); });
            });
            Add("gradient-in-picture", "Gradient of a line in a picture", 2, r =>
            {
                int m = r.One(2, 3, -2, -3), c = m > 0 ? r.N(-3, 0) : r.N(0, 3), x = 1;
                return T("Determine the gradient of the line in the picture. The two points have whole numbers as coordinates.", m, $"From one point to the other, `x` changes by 1 and `y` by `{m}`.", (-m, "Does the line go up or down from left to right?"), (new Fraction(1, m), "The change of `y` goes on top."), (c == m ? c + 1 : c, "The gradient is not the `y`-intercept."))
                    .Look(f => { f.Axes(); f.Long(m, c); f.Dot(0, c); f.Dot(x, m + c); });
            });
            Add("story-graph", "Read a graph of a trip", 1, r =>
            {
                int rest = r.N(1, 2), a = rest == 1 ? 2 : 3; var who = r.One("Nomsa", "Ruan", "Yusuf"); Action<BankFigure> trip = f => f.Trip((0, 0), (a, 3), (a + 3, 3), (a + (rest == 1 ? 7 : 6), 0));
                if (r.N(0, 2) == 0) return C($"The graph in the picture shows how far {who} is from home during a walk. What does {who} do between C and D?", $"{who} walks back home", "The distance from home gets smaller, until it is 0.", ($"{who} walks down a hill", "The graph shows the distance from home, and not the shape of the road."), ($"{who} walks away from home", "Then the graph would go up."), ($"{who} stands still", "Then the graph would be horizontal.")).Look(trip);
                return C($"The graph in the picture shows how far {who} is from home during a walk. What does {who} do between B and C?", $"{who} stands still", "The distance from home stays the same while time passes.", ($"{who} walks on a flat road", "The graph shows the distance from home, and not the shape of the road."), ($"{who} walks back home", "Then the graph would go down."), ($"{who} walks faster", "Then the graph would be steeper.")).Look(trip);
            });
        }
    }
}
