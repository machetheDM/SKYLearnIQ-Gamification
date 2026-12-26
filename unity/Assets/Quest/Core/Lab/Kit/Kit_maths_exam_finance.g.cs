// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsExamFinance
    {
        public static readonly Model[] All =
        {
            new Model("FinanceStudent", new[] { "Body", "Cap", "Gown" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FinancePump", new[] { "Grapes", "Panel", "Tank", "Vines", "Water" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FinanceTrailer", new[] { "Body", "Food", "Hatch", "Shut" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FinanceMarimba", new[] { "Body", "Notes" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("FinanceTractor", new[] { "Body", "Rust1", "Rust2", "Rust3" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
