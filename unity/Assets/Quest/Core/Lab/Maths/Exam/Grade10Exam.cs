using System;

namespace Quest.Lab
{
    /// <summary>
    /// The exam problems made for Grade 10 alone, in the order of the papers. They are kept out of the Grade 12 lists of each topic,
    /// so the Grade 12 mock papers never take them. See docs/mathematics-grade-10-plan.md.
    /// </summary>
    static class Grade10Exam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new GardenPlots10(), () => new ConcertTickets10(), () => new TilePath10(), () => new SkateBowl10(), () => new ClubLogo10(), () => new SavingsPlan10(), () => new ClubsVenn10(), () => new SchoolRamp10(), () => new LighthouseTide10(), () => new WaveBoard10(), () => new ShadeFrame10(), () => new RunningTimes10(), () => new TownMap10(), () => new GrainSilo10(),
        };
    }
}
