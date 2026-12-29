using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Calculus, from the easiest to the hardest.</summary>
    static class CalculusMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new CalculusFirstPrinciples(), () => new CalculusRules(), () => new TangentRoad(), () => new CubicGraph(), () => new StencilWall(), () => new LightWall(), () => new ReservoirRate(), () => new WarehouseRobots(), () => new SteelSnake(), () => new TroughAndTank(), () => new TruckAndTube(), () => new FloatingPanels(), () => new FarmDam(), () => new GlassMountain()
        };
    }
}
