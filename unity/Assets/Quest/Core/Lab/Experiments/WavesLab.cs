using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public static class WavesLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new DopplerAmbulance(), () => new DopplerMeasure(), () => new RedShift(),
            () => new Photoelectric(), () => new Spectra(), () => new NightVision()
        };

        /// <summary>Puts the options of each question in another order for each attempt, so that the right one is not always first.</summary>
        internal static void Mix(IEnumerable<Question> questions, int seed)
        {
            var random = new Random(seed * 7919 + 17);
            foreach (var q in questions.Where(q => !q.IsNumber))
            {
                var order = Enumerable.Range(0, q.Options.Length).OrderBy(_ => random.Next()).ToArray();
                q.Options = order.Select(i => q.Options[i]).ToArray();
                q.Right = Array.IndexOf(order, q.Right);
                foreach (var slip in q.Slips) slip.Option = Array.IndexOf(order, slip.Option);
            }
        }
    }
}
