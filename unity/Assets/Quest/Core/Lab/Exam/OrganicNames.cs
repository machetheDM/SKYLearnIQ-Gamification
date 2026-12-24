using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>Every molecule in the organic exam problems, by its IUPAC name. The tests work each name out again from the structure.</summary>
    public static class OrganicNames
    {
        static readonly Dictionary<string, (string code, string condensed)> all = new Dictionary<string, (string, string)>
        {
            // alkanes
            ["methane"] = ("C", "CH4"), ["ethane"] = ("CC", "CH3CH3"), ["propane"] = ("CCC", "CH3CH2CH3"), ["butane"] = ("CCCC", "CH3CH2CH2CH3"), ["pentane"] = ("CCCCC", "CH3CH2CH2CH2CH3"), ["hexane"] = ("CCCCCC", "CH3CH2CH2CH2CH2CH3"),
            ["heptane"] = ("CCCCCCC", "CH3(CH2)5CH3"), ["octane"] = ("CCCCCCCC", "CH3(CH2)6CH3"), ["nonane"] = ("CCCCCCCCC", "CH3(CH2)7CH3"),
            ["2-methylpropane"] = ("CC(C)C", "CH3CH(CH3)CH3"), ["2-methylbutane"] = ("CC(C)CC", "CH3CH(CH3)CH2CH3"), ["2,2-dimethylpropane"] = ("CC(C)(_C)C", "CH3C(CH3)2CH3"),
            ["2-methylpentane"] = ("CC(C)CCC", "CH3CH(CH3)CH2CH2CH3"), ["2,2-dimethylbutane"] = ("CC(C)(_C)CC", "CH3C(CH3)2CH2CH3"),
            // alkenes and alkynes
            ["ethene"] = ("C=C", "CH2=CH2"), ["propene"] = ("C=CC", "CH2=CHCH3"), ["but-1-ene"] = ("C=CCC", "CH2=CHCH2CH3"), ["but-2-ene"] = ("CC=CC", "CH3CH=CHCH3"), ["pent-1-ene"] = ("C=CCCC", "CH2=CHCH2CH2CH3"), ["pent-2-ene"] = ("CC=CCC", "CH3CH=CHCH2CH3"),
            ["2-methylbut-1-ene"] = ("C=C(C)CC", "CH2=C(CH3)CH2CH3"), ["2-methylbut-2-ene"] = ("CC(C)=CC", "CH3C(CH3)=CHCH3"),
            ["4,4-dimethylpent-2-yne"] = ("CC(C)(_C)C#CC", "CH3C(CH3)2C≡CCH3"), ["4-methylpent-2-yne"] = ("CC(C)C#CC", "CH3CH(CH3)C≡CCH3"), ["4-methylhex-2-yne"] = ("CCC(C)C#CC", "CH3CH2CH(CH3)C≡CCH3"),
            // haloalkanes
            ["3-bromo-2-methylpentane"] = ("CC(C)C(_Br)CC", "CH3CH(CH3)CHBrCH2CH3"), ["4-chloro-2,2-dimethylpentane"] = ("CC(Cl)CC(C)(_C)C", "CH3CHClCH2C(CH3)2CH3"), ["2-bromo-3,4-dimethylpentane"] = ("CC(Br)C(C)C(_C)C", "CH3CHBrCH(CH3)CH(CH3)CH3"),
            ["1-chloropropane"] = ("CCCCl", "CH3CH2CH2Cl"), ["1-bromopropane"] = ("CCCBr", "CH3CH2CH2Br"), ["1-chlorobutane"] = ("CCCCCl", "CH3CH2CH2CH2Cl"), ["1-bromobutane"] = ("CCCCBr", "CH3CH2CH2CH2Br"),
            ["2-bromobutane"] = ("CC(Br)CC", "CH3CHBrCH2CH3"), ["2-chlorobutane"] = ("CC(Cl)CC", "CH3CHClCH2CH3"), ["2-bromopentane"] = ("CC(Br)CCC", "CH3CHBrCH2CH2CH3"), ["2-chloropentane"] = ("CC(Cl)CCC", "CH3CHClCH2CH2CH3"), ["1-chloropentane"] = ("CCCCCCl", "CH3CH2CH2CH2CH2Cl"), ["1-bromopentane"] = ("CCCCCBr", "CH3CH2CH2CH2CH2Br"),
            ["2-bromo-2-methylbutane"] = ("CC(C)(_Br)CC", "CH3C(CH3)BrCH2CH3"), ["2-chloro-2-methylbutane"] = ("CC(C)(_Cl)CC", "CH3C(CH3)ClCH2CH3"), ["1-bromo-2-methylbutane"] = ("C(Br)C(C)CC", "CH2BrCH(CH3)CH2CH3"), ["1-chloro-2-methylbutane"] = ("C(Cl)C(C)CC", "CH2ClCH(CH3)CH2CH3"),
            ["1,2-dibromoethane"] = ("C(Br)C(Br)", "CH2BrCH2Br"), ["1,2-dibromopropane"] = ("C(Br)C(Br)C", "CH2BrCHBrCH3"),
            // alcohols
            ["methanol"] = ("CO", "CH3OH"), ["ethanol"] = ("CCO", "CH3CH2OH"), ["propan-1-ol"] = ("CCCO", "CH3CH2CH2OH"), ["propan-2-ol"] = ("CC(O)C", "CH3CH(OH)CH3"), ["butan-1-ol"] = ("CCCCO", "CH3CH2CH2CH2OH"), ["butan-2-ol"] = ("CC(O)CC", "CH3CH(OH)CH2CH3"),
            ["pentan-1-ol"] = ("CCCCCO", "CH3CH2CH2CH2CH2OH"), ["pentan-2-ol"] = ("CC(O)CCC", "CH3CH(OH)CH2CH2CH3"), ["2-methylpropan-1-ol"] = ("CC(C)CO", "CH3CH(CH3)CH2OH"), ["2-methylpropan-2-ol"] = ("CC(O)(_C)C", "(CH3)3COH"), ["2-methylbutan-2-ol"] = ("CC(C)(_O)CC", "CH3C(CH3)(OH)CH2CH3"),
            // aldehydes and ketones
            ["methanal"] = ("C=O", "HCHO"), ["ethanal"] = ("CC(=O)", "CH3CHO"), ["propanal"] = ("CCC(=O)", "CH3CH2CHO"), ["butanal"] = ("CCCC(=O)", "CH3CH2CH2CHO"), ["pentanal"] = ("CCCCC(=O)", "CH3CH2CH2CH2CHO"), ["3-methylbutanal"] = ("CC(C)CC(=O)", "CH3CH(CH3)CH2CHO"),
            ["butan-2-one"] = ("CC(=O)CC", "CH3COCH2CH3"), ["pentan-2-one"] = ("CC(=O)CCC", "CH3COCH2CH2CH3"), ["pentan-3-one"] = ("CCC(=O)CC", "CH3CH2COCH2CH3"),
            // carboxylic acids and esters
            ["methanoic acid"] = ("C(=O)O", "HCOOH"), ["ethanoic acid"] = ("CC(=O)O", "CH3COOH"), ["propanoic acid"] = ("CCC(=O)O", "CH3CH2COOH"), ["butanoic acid"] = ("CCCC(=O)O", "CH3CH2CH2COOH"), ["pentanoic acid"] = ("CCCCC(=O)O", "CH3CH2CH2CH2COOH"),
            ["methyl ethanoate"] = ("CC(=O)OC", "CH3COOCH3"), ["methyl propanoate"] = ("CCC(=O)OC", "CH3CH2COOCH3"), ["ethyl ethanoate"] = ("CC(=O)OCC", "CH3COOCH2CH3"), ["ethyl propanoate"] = ("CCC(=O)OCC", "CH3CH2COOCH2CH3"), ["methyl butanoate"] = ("CCCC(=O)OC", "CH3CH2CH2COOCH3"), ["propyl ethanoate"] = ("CC(=O)OCCC", "CH3COOCH2CH2CH3"),
            ["propyl methanoate"] = ("C(=O)OCCC", "HCOOCH2CH2CH3"), ["butyl methanoate"] = ("C(=O)OCCCC", "HCOOCH2CH2CH2CH3"), ["butyl ethanoate"] = ("CC(=O)OCCCC", "CH3COOCH2CH2CH2CH3"), ["propyl propanoate"] = ("CCC(=O)OCCC", "CH3CH2COOCH2CH2CH3"), ["butyl propanoate"] = ("CCC(=O)OCCCC", "CH3CH2COOCH2CH2CH2CH3")
        };

        public static IEnumerable<string> All => all.Keys;
        /// <summary>The molecule with this name. Code gives another way of writing it, when a reaction needs its atoms in another order.</summary>
        public static OrganicStructure Get(string name, string code = null) => all.TryGetValue(name, out var m) ? new OrganicStructure(code ?? m.code, name, m.condensed) : throw new ArgumentException("There is no molecule called " + name);
        public static string Condensed(string name) => OrganicStructure.Low(all[name].condensed);
    }
}
