using System;

namespace Quest.Lab
{
    /// <summary>Activities made for Grade 11, in the order of the plan in docs/physical-sciences-grade-11-plan.md.</summary>
    public static class Grade11Lab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new FreeBodyDiagrams(), () => new NewtonJoined(), () => new RecreateNewtonGraph(), () => new MoleRoadMap(), () => new CoulombFieldBoard(), () => new CircuitSolver(), () => new LewisShapes(), () => new RecreateBoyleGraph(), () => new RedoxBalancer(), () => new ForcesPointByPoint(), () => new AcidBasePairs(), () => new FaradayFlux(), () => new DefinitionsDrill(), () => new GravitationRatios(), () => new VectorResultant(), () => new BondEnergyGraph()
        };
    }
}
