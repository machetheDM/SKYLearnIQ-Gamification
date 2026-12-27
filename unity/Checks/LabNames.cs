using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> NameTiles()
    {
        yield return ("name tiles: each kind of naming mistake gets its own help", () =>
        {
            (string typed, string right, string code)[] cases =
            {
                ("2-Methylbutane", "2-methylbutane", ""), (" 2-methylbutane ", "2-methylbutane", ""),
                ("2 methylbutane", "2-methylbutane", "name-punctuation"), ("2-2-dimethylbutane", "2,2-dimethylbutane", "name-punctuation"), ("2,2dimethylbutane", "2,2-dimethylbutane", "name-punctuation"), ("ethylethanoate", "ethyl ethanoate", "name-punctuation"),
                ("butan-2-ene", "but-2-ene", "an-in-alkene"), ("4-methylpentan-2-yne", "4-methylpent-2-yne", "an-in-alkene"),
                ("butan-1-al", "butanal", "needless-number"), ("propan-1-oic acid", "propanoic acid", "needless-number"),
                ("methylbutane", "2-methylbutane", "missing-number"), ("butanol", "butan-2-ol", "missing-number"),
                ("3-methylbutane", "2-methylbutane", "numbering"), ("2-chloro-4,4-dimethylpentane", "4-chloro-2,2-dimethylpentane", "numbering"), ("butan-3-ol", "butan-2-ol", "numbering"),
                ("2-methyl-3-bromopentane", "3-bromo-2-methylpentane", "alphabetical"), ("3,4-dimethyl-2-bromopentane", "2-bromo-3,4-dimethylpentane", "alphabetical"),
                ("2,2-methylbutane", "2,2-dimethylbutane", "multiplier"),
                ("2-methylpentane", "2-methylbutane", "chain-length"), ("pentan-2-ol", "butan-2-ol", "chain-length"),
                ("butan-2-al", "butan-2-one", "wrong-ending"), ("methyl propanol", "methyl propanoate", "wrong-ending")
            };
            foreach (var (typed, right, code) in cases)
            {
                var v = NameReply.Mark(typed, right);
                Is(code == "" ? v.Is == Judged.Right : v.Is == Judged.Wrong && v.Code == code && v.Help.Length > 20, $"{typed} for {right}: {v.Is} {v.Code}");
            }
            foreach (var n in OrganicPassports.TileNames) { Is(OrganicNames.All.Contains(n), n); Is(NameReply.Mark(n, n).Is == Judged.Right, n); Is(n.EndsWith("oate") || OrganicPassports.Chain(n) == OrganicNames.Get(n).Longest().Count, n + ": chain"); }
        });
        yield return ("organic-passports: the tile questions take the right name and help with a wrong one", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("organic-passports", seed); var qs = b.E.Questions.Where(q => q.Concept == "Build the IUPAC name").ToList();
                Is(qs.Count == 4 && qs.Select(q => q.Reply.Model).Distinct().Count() == 4, "four different names");
                foreach (var q in qs) Is(q.Ask.Contains(OrganicNames.Condensed(q.Reply.Model)) && !q.Ask.Contains(q.Reply.Model) && q.Working().Last().EndsWith(q.Reply.Model), q.Ask);
            }
        });
    }
}
