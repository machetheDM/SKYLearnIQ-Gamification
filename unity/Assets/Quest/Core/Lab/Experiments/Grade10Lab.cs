using System;

namespace Quest.Lab
{
    /// <summary>Activities made for Grade 10, in the order of the plan in docs/physical-sciences-grade-10-plan.md.</summary>
    public static class Grade10Lab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new RecreateTrolleyGraph(), () => new MotionTwoVehicles(), () => new WaterOfCrystallisation(), () => new WaveReader(), () => new SpeedOfSound(), () => new CircuitChain10(), () => new EnergyTrack(), () => new CurveReader(), () => new AtomBuilder(), () => new PeriodicTrends(), () => new TouchingSpheres(), () => new LewisBonding(), () => new EquationBalancer(), () => new EmSpectrum(), () => new VectorsInLine(), () => new DefinitionsDrill10(), () => new ClassifyMatter()
        };
    }
}
