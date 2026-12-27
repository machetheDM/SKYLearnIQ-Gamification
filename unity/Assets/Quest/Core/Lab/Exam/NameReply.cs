using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    /// <summary>
    /// A typed IUPAC name, built from tiles or typed. Each kind of mistake that the diagnostic reports name has its own help:
    /// hyphens and commas, numbering, the order of the branches, a number where none belongs, "butan-2-ene", the chain and the
    /// ending.
    /// </summary>
    public class NameReply : Reply
    {
        public static readonly string[] Tiles = { "-", ",", "di", "tri", "methyl", "ethyl", "bromo", "chloro", "meth", "eth", "prop", "but", "pent", "hex", "an", "ene", "yne", "ol", "al", "one", "oic acid", "oate" };

        public static NameReply For(string name) => new NameReply { right = () => name, Hint = "an IUPAC name", Keys = Tiles };

        protected override Verdict Compare(string typed, string right) => Mark(typed, right);

        static string Clean(string s) => Regex.Replace(s.Trim().ToLowerInvariant().Replace('–', '-').Replace('−', '-').Replace('‑', '-'), @"\s+", " ");
        static string Letters(string s) => Regex.Replace(s, @"[\d,\-\s]", "");
        static string Digits(string s) => string.Concat(s.Where(char.IsDigit));
        static readonly Regex Branch = new Regex(@"(?:di|tri|tetra)?(bromo|chloro|fluoro|iodo|methyl|ethyl|propyl)");
        static readonly Regex Stem = new Regex(@"(meth|eth|prop|but|pent|hex|hept|oct|non)(?=an|en|yn|-\d|ol|al|on|oic|oate)");

        /// <summary>Marks a name. A wrong name gets the help for its first mistake.</summary>
        public static Verdict Mark(string typed, string right)
        {
            string t = Clean(typed), r = Clean(right);
            if (t == r) return Verdict.Right();
            if (Regex.IsMatch(t, @"an-?\d+-?(ene|yne)") && Regex.IsMatch(r, @"-(ene|yne)$|-\d+-(ene|yne)"))
                return Verdict.Wrong("an-in-alkene", "An alkene or alkyne has no -an- in its name: but-2-ene, not butan-2-ene.", 0.5);
            string bareT = Regex.Replace(t, @"[,\-\s]", ""), bareR = Regex.Replace(r, @"[,\-\s]", "");
            if (bareT == bareR)
                return Verdict.Wrong("name-punctuation", "Check the hyphens and commas: a comma goes between two numbers, as in 2,3-, and a hyphen between a number and a letter, as in 2-methyl. There are no spaces, except before acid in an acid and between the two words of an ester.", 0.5);
            if (Letters(t) == Letters(r))
            {
                bool needless = Regex.IsMatch(t, @"-1-(al|oic)") && !Regex.IsMatch(r, @"-1-(al|oic)");
                if (needless) return Verdict.Wrong("needless-number", "An aldehyde or a carboxylic acid group is always on C1, so it gets no number: butanal, not butan-1-al.", 0.5);
                if (Digits(t).Length < Digits(r).Length) return Verdict.Wrong("missing-number", "Give every branch and functional group its number, so that the name fits one molecule only.", 0.5);
                return Verdict.Wrong("numbering", "Number the longest chain from the end that gives the functional group the lowest number. Then give the branches the lowest numbers. A halogen counts the same as an alkyl group.", 0.5);
            }
            var bt = Branch.Matches(t).Cast<Match>().Select(m => m.Groups[1].Value).ToList(); var br = Branch.Matches(r).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
            if (bt.Count > 1 && bt.OrderBy(x => x).SequenceEqual(br.OrderBy(x => x)) && !bt.SequenceEqual(br))
                return Verdict.Wrong("alphabetical", "Put the branches in alphabetical order: bromo, chloro, ethyl, methyl. Leave out di and tri when you sort them.", 0.5);
            if (bt.Count == br.Count && bt.OrderBy(x => x).SequenceEqual(br.OrderBy(x => x)) && Regex.Matches(t, "di|tri").Count != Regex.Matches(r, "di|tri").Count)
                return Verdict.Wrong("multiplier", "Two of the same branch is di-, three is tri-, and each one gets its own number: 2,2-dimethyl.", 0.5);
            var st = Stem.Matches(t).Cast<Match>().Select(m => m.Value).LastOrDefault(); var sr = Stem.Matches(r).Cast<Match>().Select(m => m.Value).LastOrDefault();
            if (st != null && sr != null && st != sr)
                return Verdict.Wrong("chain-length", "Count the C atoms in the longest chain that holds the functional group. Branches may bend: the longest chain is not always drawn in a straight line.");
            if (End(t) != End(r)) return Verdict.Wrong("wrong-ending", "Look at the functional group: it decides how the name ends, such as -ol for an alcohol and -one for a ketone.");
            return Verdict.Wrong("name-other", "Draw the structural formula first. Then find the longest chain with the functional group, number it, and name the branches.");
        }

        static string End(string s) { var m = Regex.Match(s, @"(oic acid|oate|ane|ene|yne|ol|al|one)$"); return m.Success ? m.Value : ""; }
    }
}
