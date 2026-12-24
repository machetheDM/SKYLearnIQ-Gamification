using System;

namespace Quest.Lab
{
    public static class WavesLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new DopplerAmbulance(), () => new DopplerMeasure(), () => new RedShift(),
            () => new Photoelectric(), () => new Spectra(), () => new NightVision()
        };
    }
}
