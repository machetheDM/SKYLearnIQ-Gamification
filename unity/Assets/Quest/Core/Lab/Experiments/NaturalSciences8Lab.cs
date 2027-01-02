using System;

namespace Quest.Lab
{
    /// <summary>Activities made for Grade 8 Natural Sciences, in the order of the plan in docs/natural-sciences-grade-8-plan.md.</summary>
    public static class NaturalSciences8Lab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new PhotosynthesisLab(), () => new RespirationTest(), () => new FoodWeb(), () => new EnergyPyramid(), () => new EcosystemTrainer(),
            () => new Microscope(), () => new StopTheSpread(), () => new YeastBalloon(),
            () => new CircuitSymbols(), () => new BulbsSeriesParallel(), () => new LightRays(), () => new LightColours(),
            () => new ParticleStates(), () => new Diffusion(),
            () => new AtomBuilder8(), () => new ElementCompoundMixture(),
            () => new DensityFloat(), () => new ExpansionPressure(),
            () => new StaticBalloon(), () => new CurrentEffects(),
            () => new AtomsRearranged(), () => new InvestigationTrainer(), () => new WordsLife(), () => new WordsMatter(), () => new WordsEnergy(),
            () => new SolarSystem(), () => new LifeZone(), () => new LightYears(), () => new LookingIntoSpace(), () => new WordsSpace()
        };
    }
}
