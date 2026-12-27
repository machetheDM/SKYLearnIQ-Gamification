// Written by blender/build_lab.py. Do not edit.
using System.Collections.Generic;

namespace Quest.Lab
{
    static class KitMathsExamCalculus
    {
        public static readonly Model[] All =
        {
            new Model("CalculusExamHills", new[] { "Bushes", "Ground", "Hills" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamRondavel", new[] { "Roof", "Wall" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamTree", new[] { "Tree" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamCoast", new[] { "Clouds", "Sky" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamHallWall", new[] { "Ladder", "Pavement", "Pots", "Reel", "Roof", "Sky", "Wall", "Windows" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamRobot", new[] { "Body", "Rest" }, new Dictionary<string, V3> {  }, new double[] {  }),
            new Model("CalculusExamTable", new[] { "Table" }, new Dictionary<string, V3> {  }, new double[] {  }),
        };
    }
}
