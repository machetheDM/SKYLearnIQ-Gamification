using System;

namespace Quest.Lab
{
    public static class ElectrochemLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new GalvanicCell(), () => new TableFourEquations(), () => new MetalDisplacement(), () => new HalogenDisplacement(), () => new CopperChlorideElectrolysis(),
            () => new CopperRefining(), () => new RecreatePlatingGraph(), () => new BrineElectrolysis(), () => new AluminiumSmelter(), () => new RustingProtection()
        };
    }
}
