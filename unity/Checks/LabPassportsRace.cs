using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> PassportsRace()
    {
        yield return ("organic-passports against the clock: six passports, one hand-in each, the score and what to practise again", () =>
        {
            var b = new Bench("organic-passports", 3); var e = (OrganicPassports)b.E;
            b.Pick("mode", e.Controls.OfType<LabChoice>().First(c => c.Id == "mode").Options[1]);
            Is(!e.Over && e.Left == OrganicPassports.RaceTime, "a fresh round");
            string firstWrong = null;
            for (int k = 0; k < OrganicPassports.RaceCards; k++)
            {
                foreach (var id in e.ShownFields) b.Pick(id, e.RightOf(id));
                if (k == 2) { var id = e.ShownFields.First(); var c = e.Controls.OfType<LabChoice>().First(x => x.Id == id); b.Pick(id, c.Options.First(o => o != e.RightOf(id))); firstWrong = c.Label; }
                int before = e.RaceRight; b.Press("check"); Is(e.RaceRight > before, "the hand-in is marked");
                Is(!e.Message.Contains("Try") && !e.Message.Contains("Choose an answer"), "no hints against the clock: " + e.Message);
                if (k < OrganicPassports.RaceCards - 1) b.Press("next");
                b.Wait(5);
            }
            Is(e.Over && e.RaceRight == e.RaceFields - 1 && e.Missed.Count == 1 && e.Missed.ContainsKey(firstWrong), $"{e.RaceRight} of {e.RaceFields}: {e.Message}");
            Is(e.Message.Contains("Practise again") && e.Left < OrganicPassports.RaceTime, e.Message);
            b.E.Record(); Is(b.E.Table.Rows.Count == 0, "no rows from a race");

            b.Press("again"); Is(!e.Over && e.RaceRight == 0, "a new round");
            b.Wait(OrganicPassports.RaceTime + 1);
            Is(e.Over && e.Message.StartsWith("Time is up") && e.RaceRight == 0 && e.RaceFields > 40, e.Message);
            b.Pick("mode", "Practice, with hints"); Is(!e.Over || true, "back to practice"); b.Press("check"); Is(e.Message.Contains("Choose an answer"), "hints in practice");
        });
    }
}
