using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public enum TokenKind { Number, Letter, Name, Sign, Open, Close, Quote }

    /// <summary>One piece of a line of mathematics.</summary>
    public struct Token
    {
        public TokenKind Kind;
        public string Text;
        /// <summary>There was no space before it.</summary>
        public bool Glued;
        public bool Is(string text) => Text == text && Kind != TokenKind.Quote;
        public override string ToString() => Text;
    }

    /// <summary>
    /// Cuts a line of mathematics into pieces. Texts in the lab and answers that learners type use the same language, which
    /// docs/maths-authoring.md describes: x^2, 3/4, sqrt(5), x_1, >=, theta, and the signs ², √, ≥ and θ themselves.
    /// </summary>
    public static class Lexer
    {
        // Longer words come first. A run of letters that isn't in this list is a product of single letters.
        static readonly (string word, string text)[] Words = new[]
        {
            ("alpha", "α"), ("beta", "β"), ("gamma", "γ"), ("theta", "θ"), ("omega", "ω"), ("sigma", "σ"), ("phi", "φ"), ("Delta", "Δ"), ("pi", "π"),
            ("cosec", "cosec"), ("sec", "sec"), ("cot", "cot"),     // the reciprocal ratios of Grade 10, only as whole words
            ("sin", "sin"), ("cos", "cos"), ("tan", "tan"), ("log", "log"), ("lim", "lim"), ("sum", "sum"), ("sqrt", "sqrt"), ("root", "root"),
            ("hat", "hat"), ("bar", "bar"), ("col", "col"), ("elem", "∈"), ("perp", "⊥"), ("ang", "∠"), ("tri", "Δ"), ("deg", "°"), ("or", "or"), ("and", "and"),
            ("xx", "×"), ("oo", "∞"), ("RR", "ℝ"), ("ZZ", "ℤ"), ("NN", "ℕ")
        };
        static readonly HashSet<string> Names = new HashSet<string> { "sin", "cos", "tan", "cosec", "sec", "cot", "log", "lim", "sum", "sqrt", "root", "hat", "bar", "col", "or", "and" };
        // Longer signs come first.
        static readonly (string typed, string text)[] Signs = new[]
        {
            ("|||", "⫴"), ("<=>", "⇔"), ("...", "…"), ("<=", "≤"), ("=<", "≤"), (">=", "≥"), ("=>", "⇒"), ("!=", "≠"), ("==", "≡"), ("~=", "≈"), ("->", "→"), ("+-", "±"), (":.", "∴"), ("||", "∥"),
            ("-", "−"), ("–", "−"), ("*", "·"), ("∙", "·"), ("⋅", "·"), ("•", "·"), ("⩽", "≤"), ("⩾", "≥"), ("º", "°"), ("∆", "Δ"), ("'", "′"), ("’", "′"), ("÷", "/")
        };
        const string Raised = "⁰¹²³⁴⁵⁶⁷⁸⁹⁻⁺ⁿ", Plain = "0123456789−+n", Lowered = "₀₁₂₃₄₅₆₇₈₉ₙ", Low = "0123456789n";
        static readonly Dictionary<char, string> Parts = new Dictionary<char, string> { ['½'] = "(1/2)", ['¼'] = "(1/4)", ['¾'] = "(3/4)" };

        public static List<Token> Read(string line)
        {
            line = string.Concat((line ?? "").Select(c => Parts.TryGetValue(c, out var p) ? p : c.ToString()));
            var all = new List<Token>(); bool glued = false;
            void Add(TokenKind kind, string text) { all.Add(new Token { Kind = kind, Text = text, Glued = glued }); glued = true; }
            for (int i = 0; i < line.Length;)
            {
                char c = line[i];
                if (char.IsWhiteSpace(c)) { glued = false; i++; continue; }
                if (c == '"') { int end = line.IndexOf('"', i + 1); if (end < 0) end = line.Length; Add(TokenKind.Quote, line.Substring(i + 1, end - i - 1)); i = Math.Min(line.Length, end + 1); continue; }
                if (char.IsDigit(c) && c < 128) { int n = Number(line, i); if (all.Count > 0 && all[all.Count - 1].Text == "^") { int gap = line.IndexOfAny(new[] { ' ', '\u00a0' }, i, n); if (gap > 0) n = gap - i; } Add(TokenKind.Number, line.Substring(i, n).Replace(" ", "\u00a0").Replace('.', ',')); i += n; continue; }
                int up = Raised.IndexOf(c), low = Lowered.IndexOf(c);
                if (up >= 0 || low >= 0)
                {
                    // ² is ^(2), so that the rest of the program has one way to say it.
                    string from = up >= 0 ? Raised : Lowered, to = up >= 0 ? Plain : Low, inner = "";
                    while (i < line.Length && from.IndexOf(line[i]) >= 0) inner += to[from.IndexOf(line[i++])];
                    Add(TokenKind.Sign, up >= 0 ? "^" : "_"); Add(TokenKind.Open, "("); foreach (var t in Read(inner)) all.Add(t); Add(TokenKind.Close, ")");
                    continue;
                }
                if (IsLetter(c))
                {
                    var word = Words.FirstOrDefault(w => string.CompareOrdinal(line, i, w.word, 0, w.word.Length) == 0 && !(Whole.Contains(w.word) && i + w.word.Length < line.Length && IsLetter(line[i + w.word.Length])));
                    if (word.word == null) { Add(TokenKind.Letter, c.ToString()); i++; }
                    else { Add(Names.Contains(word.text) ? TokenKind.Name : IsLetter(word.text[0]) && word.text[0] != 'Δ' ? TokenKind.Letter : TokenKind.Sign, word.text); i += word.word.Length; }
                    continue;
                }
                if ("([{".IndexOf(c) >= 0) { Add(TokenKind.Open, c.ToString()); i++; continue; }
                if (")]}".IndexOf(c) >= 0) { Add(TokenKind.Close, c.ToString()); i++; continue; }
                if (c == '√') { Add(TokenKind.Name, "sqrt"); i++; continue; }
                if (c == '∑' || c == 'Σ') { Add(TokenKind.Name, "sum"); i++; continue; }
                var sign = Signs.FirstOrDefault(s => string.CompareOrdinal(line, i, s.typed, 0, s.typed.Length) == 0);
                if (sign.typed != null) { Add(TokenKind.Sign, sign.text); i += sign.typed.Length; }
                else { Add(TokenKind.Sign, c.ToString()); i++; }
            }
            return all;
        }

        static readonly HashSet<string> Whole = new HashSet<string> { "cosec", "sec", "cot" };
        static bool IsLetter(char c) => c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= 'α' && c <= 'ω' || c == 'Δ';

        /// <summary>The length of the number at a place: 12, 0,25, 0.25 or 12 500,00.</summary>
        static int Number(string s, int from)
        {
            bool Digit(int k) => k < s.Length && s[k] >= '0' && s[k] <= '9';
            int i = from; while (Digit(i)) i++;
            if (i - from <= 3) while (i + 3 < s.Length + 0 && (s[i] == ' ' || s[i] == '\u00a0') && Digit(i + 1) && Digit(i + 2) && Digit(i + 3) && !Digit(i + 4)) i += 4;
            if (i < s.Length && (s[i] == ',' || s[i] == '.') && Digit(i + 1)) { i++; while (Digit(i)) i++; }
            return i - from;
        }
    }
}
