// Tests the game rules without Unity.
//   dotnet run --project unity/Checks            run the tests
//   dotnet run --project unity/Checks -- dump    print every judgement as JSON, for compare.js
//   dotnet run --project unity/Checks -- part 1/4   run every fourth lab test, starting at the first. tools/test.sh runs all the parts together
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using Quest;

int failed = 0;
var all = Enumerable.Range(0, MomentumMissions.Sets).SelectMany(set => MomentumMissions.ForSet(set).Select(m => (set, m))).ToList();

IEnumerable<double> Steps(Control c) => Enumerable.Range(0, (int)Math.Round((c.Max - c.Min) / c.Step) + 1).Select(i => c.Clamp(c.Min + i * c.Step));
string[] Picks(Mission m) => m.Choices.Length > 0 ? m.Choices : new[] { "" };
string RightPick(Mission m) => Picks(m).First(p => m.Judge(m.Answer, p).Ok);

if (args.Contains("dump"))
{
    var rows = all.Select(x => new
    {
        x.set, x.m.Id, x.m.Title, x.m.Concept, x.m.Marks, x.m.Answer, x.m.Brief, x.m.Given, x.m.Note, x.m.Working,
        Tests = Steps(x.m.Control).SelectMany(v => Picks(x.m).Select(p =>
        {
            var j = x.m.Judge(v, p); var s = x.m.Run(v);
            return new { v, p, j.Ok, j.Code, j.Head, j.Why, s.BoardValue, s.Hurt, s.Force, At = new[] { -0.2, 0.05, 0.1, 0.7 }.Select(t => { var a = s.At(t); return new[] { a.X1, a.X2, a.W1, a.W2, a.Squash, a.Peak }; }) };
        }))
    });
    Console.WriteLine(JsonSerializer.Serialize(rows, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    return 0;
}

void Test(string name, Action body)
{
    var clock = System.Diagnostics.Stopwatch.StartNew();
    try { body(); Console.WriteLine("ok    " + name + (clock.Elapsed.TotalSeconds > 8 ? $"   SLOW: {clock.Elapsed.TotalSeconds:0} s" : "")); }
    catch (Exception e) { failed++; Console.WriteLine($"FAIL  {name}\n      {e.Message}" + (Environment.GetEnvironmentVariable("STACK") == "1" ? "\n" + e.StackTrace : "")); }
}
void Is(bool ok, string what) { if (!ok) throw new Exception(what); }
void Close(double a, double b, double e, string what) => Is(Math.Abs(a - b) <= e, $"{what}: {a} is not {b}");
Attempt New(int set = 0) => new Attempt(MomentumMissions.Topic, set, MomentumMissions.ForSet(set));

Test("only the right setting is accepted, and never the starting one", () =>
{
    foreach (var (set, m) in all)
    {
        var good = Steps(m.Control).Where(v => Picks(m).Any(p => m.Judge(v, p).Ok)).ToList();
        Is(good.Count == (m.Id == "crumple" ? 2 : 1), $"{m.Id} {set}: {string.Join(" ", good)}");
        Is(good.Any(v => Math.Abs(v - m.Answer) < 1e-9) && !good.Contains(m.Control.Start), $"{m.Id} {set}");
    }
});
Test("momentum is conserved and energy is never created", () =>
{
    foreach (var (_, m) in all)
    {
        var s = m.Run(m.Answer);
        Close(s.Force * s.ContactTime, s.M1 * (s.U1 - s.V1), 1e-6, m.Id);
        if (s.Kind != CrashKind.Pair) continue;
        Close(s.M1 * s.V1 + s.M2 * s.V2, s.M1 * s.U1 + s.M2 * s.U2, 1e-6, m.Id);
        Is(Crash.Kinetic(s.M1, s.U1) + Crash.Kinetic(s.M2, s.U2) <= Crash.Kinetic(s.M1, s.V1) + Crash.Kinetic(s.M2, s.V2) + 1e-6, m.Id);
    }
});
Test("solving everything first time gives 20 out of 20", () =>
{
    for (int set = 0; set < MomentumMissions.Sets; set++)
    {
        var a = New(set);
        while (!a.Finished)
        {
            a.SetValue(a.Mission.Answer); a.Choose(RightPick(a.Mission));
            Is(a.Test().Ok && a.Closed, a.Mission.Id); a.Next();
        }
        Is(a.Got == 20 && a.Percent == 100 && Attempt.Level(a.Percent) == 7, a.Report());
    }
});
Test("marks drop with each test, and three misses end the mission with none", () =>
{
    foreach (int misses in new[] { 0, 1, 2, 3 })
    {
        var a = New(); var got = new List<int>();
        while (!a.Finished)
        {
            for (int i = 0; i < misses; i++)
            {
                a.SetValue(a.Mission.Control.Start); a.Choose(Picks(a.Mission)[0]); Is(!a.Test().Ok, a.Mission.Id);
                Is(a.Closed == (i == 2) && a.TestsLeft == 2 - i, "tests left"); a.Next();
            }
            if (misses == 3) continue;
            a.SetValue(a.Mission.Answer); a.Choose(RightPick(a.Mission)); a.Test(); a.Next();
        }
        Is(string.Join(",", a.Results.Select(r => r.Got)) == new[] { "3,4,4,4,5", "2,2,2,2,3", "1,1,1,1,1", "0,0,0,0,0" }[misses], a.Report());
    }
});
Test("a retry keeps the learner's setting, and a new mission starts fresh", () =>
{
    var a = New(); a.SetValue(16.5); Is(a.Test().Code == "empty-mass", "code"); a.Next();
    Is(a.Value == 16.5 && a.Index == 0 && a.Previous != null, "retry");
    a.SetValue(12); a.Test(); a.SetValue(3); Is(a.Value == 12, "locked after a test"); a.Next();
    Is(a.Index == 1 && a.Value == 0 && a.Previous == null, "new mission");
});
Test("the head-on needs a collision type before it can be tested", () =>
{
    var a = new Attempt("x", 0, new[] { MomentumMissions.ForSet(0)[4] });
    Is(!a.CanTest, "no type"); a.Choose("Elastic"); Is(a.CanTest, "type chosen");
});
Test("NSC levels", () => Is(string.Join(",", new[] { 0, 29, 30, 40, 50, 60, 70, 79, 80, 100 }.Select(Attempt.Level)) == "1,1,2,3,4,5,6,6,7,7", "levels"));
Test("every crash plays to the end, hits once, and stays smooth", () =>
{
    foreach (var (_, m) in all) foreach (double v in new[] { m.Control.Min, m.Control.Start, m.Answer, m.Control.Max })
    {
        var s = m.Run(v); var p = new Playback(s); p.Start();
        int hits = 0, frames = 0; double x = p.DroneX, cam = p.CameraX;
        while (p.Running)
        {
            p.Step(1 / 60.0); frames++; if (p.JustHit) hits++;
            Is(p.Fold >= 0 && p.Fold < 2.6 && p.Foam >= 0 && p.Foam < 1.7, $"{m.Id} {v}: fold {p.Fold}, foam {p.Foam}");
            Is(Math.Abs(p.DroneX - x) < 0.6, $"{m.Id} {v}: drone jumped"); x = p.DroneX;
            Is(p.CameraSpan > 8 && p.CameraSpan < 45, $"{m.Id} {v}: camera span {p.CameraSpan}");
        }
        Is(hits == 1 && frames > 120 && frames < 480, $"{m.Id} {v}: {hits} hits, {frames} frames");
    }
});
Test("a correct drone stays above its vehicle", () =>
{
    foreach (var (_, m) in all.Where(x => x.m.Id == "conservation" || x.m.Id == "collision"))
    {
        var p = new Playback(m.Run(m.Answer)); p.Start(); while (p.Running) p.Step(0.02);
        double target = p.Crash.OtherIsBakkie ? p.Motion.X2 + 2.4 : p.Motion.X1 - 1;
        Close(p.DroneX, target, 1e-6, m.Id);
    }
});
Test("the report names every concept and mistake", () =>
{
    var a = New(); a.SetValue(16.5); a.Test(); a.Next(); a.SetValue(12); a.Test();
    Is(a.Report().EndsWith("Momentum: 2/3, 2 tests (empty-mass, correct)"), a.Report());
});

// ---- the virtual lab. Add words to run only matching lab tests: dotnet run --project unity/Checks -- titration
string root = Environment.GetEnvironmentVariable("SKYLEARN_ROOT") ?? System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, "../../../../.."));
Test("every lab model has its files", () => LabTests.ModelsExist(root));
var labs = Quest.Lab.Catalogue.All.Select(make => ("contract: " + make().Id, (Action)(() => LabTests.Contract(make))))
    .Concat(LabTests.Common()).Concat(LabTests.Mechanics()).Concat(LabTests.Waves()).Concat(LabTests.Electricity())
    .Concat(LabTests.Organic()).Concat(LabTests.RatesEquilibrium()).Concat(LabTests.Acids()).Concat(LabTests.Electrochem())
    .Concat(LabTests.AtpForces()).Concat(LabTests.AtpMotion()).Concat(LabTests.AtpMatter()).Concat(LabTests.AtpOrganic()).Concat(LabTests.AtpChange()).Concat(LabTests.AtpIons()).Concat(LabTests.AtpCoverage())
    .Concat(LabTests.RecreateGraph()).Concat(LabTests.RecreateProjectile()).Concat(LabTests.Passports()).Concat(LabTests.PassportsRace()).Concat(LabTests.Moves()).Concat(LabTests.FourSteps()).Concat(LabTests.Detective()).Concat(LabTests.Equations()).Concat(LabTests.Beads()).Concat(LabTests.BackVariations()).Concat(LabTests.Excess()).Concat(LabTests.PhLadder()).Concat(LabTests.TitrationMore()).Concat(LabTests.Definitions()).Concat(LabTests.Paper1Laws()).Concat(LabTests.KcTable()).Concat(LabTests.CircuitsChainTests()).Concat(LabTests.MomentumTable()).Concat(LabTests.TableFour()).Concat(LabTests.RateChainTests()).Concat(LabTests.ExplainRates()).Concat(LabTests.Strength()).Concat(LabTests.Pairs()).Concat(LabTests.IndicatorsKw()).Concat(LabTests.NameTiles()).Concat(LabTests.Draw()).Concat(LabTests.FourStepsMore()).Concat(LabTests.RecreateRate()).Concat(LabTests.RecreatePhoto()).Concat(LabTests.RecreateGenerator()).Concat(LabTests.RecreateEnergy()).Concat(LabTests.RecreateMaxwell()).Concat(LabTests.RecreateCircuit()).Concat(LabTests.RecreateMomentum()).Concat(LabTests.RecreateDoppler()).Concat(LabTests.RecreateFriction()).Concat(LabTests.RecreateField()).Concat(LabTests.RecreatePh()).Concat(LabTests.RecreateVapour()).Concat(LabTests.RecreatePlating()).Concat(LabTests.RecreateSlope()).Concat(LabTests.OrganicColours()).Concat(LabTests.Grade11()).Concat(LabTests.MathsEngine()).Concat(LabTests.MathsCoverage()).Concat(LabTests.MathsPapers()).Concat(LabTests.MathsMastery()).Concat(LabTests.NaturalSciences8())
    .Concat(LabTests.MathsAlgebra()).Concat(LabTests.MathsPatterns()).Concat(LabTests.MathsFunctions()).Concat(LabTests.MathsFinance()).Concat(LabTests.MathsCalculus()).Concat(LabTests.MathsProbability()).Concat(LabTests.MathsStatistics()).Concat(LabTests.MathsAnalytical()).Concat(LabTests.MathsTrigonometry()).Concat(LabTests.MathsEuclid())
    .Concat(LabTests.MathsExamAlgebra()).Concat(LabTests.MathsExamPatterns()).Concat(LabTests.MathsExamFunctions()).Concat(LabTests.MathsExamFinance()).Concat(LabTests.MathsExamCalculus()).Concat(LabTests.MathsExamProbability()).Concat(LabTests.MathsExamStatistics()).Concat(LabTests.MathsExamAnalytical()).Concat(LabTests.MathsExamTrigonometry()).Concat(LabTests.MathsExamEuclid())
    .Concat(LabTests.ExamNewton()).Concat(LabTests.ExamProjectile()).Concat(LabTests.ExamMomentum()).Concat(LabTests.ExamEnergy()).Concat(LabTests.ExamWaves()).Concat(LabTests.ExamElectrostatics()).Concat(LabTests.ExamCircuits()).Concat(LabTests.ExamElectrodynamics()).Concat(LabTests.ExamOrganic()).Concat(LabTests.ExamRatesEquilibrium()).Concat(LabTests.ExamAcids()).Concat(LabTests.ExamElectrochem());
// "part 2/4 words ..." runs the second quarter of the tests whose names have one of the words. Without words, a quarter of them all.
int[] part = args.Length > 1 && args[0] == "part" ? args[1].Split('/').Select(int.Parse).ToArray() : null; string[] wanted = part == null ? args : args.Skip(2).ToArray(); int at = 0;
foreach (var (name, body) in labs) if ((wanted.Length == 0 || wanted.Any(name.Contains)) && (part == null || at++ % part[1] == part[0] - 1)) Test(name, body);

Console.WriteLine(failed == 0 ? "All tests passed." : $"{failed} failed.");
return failed == 0 ? 0 : 1;
