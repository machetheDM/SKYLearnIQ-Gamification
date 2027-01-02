using System;

namespace Quest.Lab
{
    /// <summary>The activities made for Grade 10 alone (IGrade10), in the order of the plan in docs/mathematics-grade-10-plan.md.</summary>
    static class Grade10Maths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new RoofTrussRatios(), () => new CliffLookout(), () => new LightRibbonGraphs(), () => new ConcreteCubeFactors(), () => new TaxiFareEquations(), () => new LaserShowGraphs(), () => new MidpointLadder(), () => new SchoolTripTimes(), () => new FarmPipes(), () => new TuckShopVenn(), () => new MatchPatterns(), () => new HirePurchaseShop(), () => new WaterTankSolids(),
        };
    }
}
