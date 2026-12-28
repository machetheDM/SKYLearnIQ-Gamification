using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public static class WavesLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new DopplerAmbulance(), () => new DopplerMeasure(), () => new RecreateDopplerGraph(), () => new RedShift(),
            () => new Photoelectric(), () => new RecreatePhotoGraph(), () => new Spectra(), () => new NightVision()
        };
    }
}
