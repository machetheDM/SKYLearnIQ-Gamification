using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> IndicatorsKw()
    {
        yield return ("indicators and Kw: base turns each indicator to In⁻, acid turns it back, and the colour changes inside its range", () =>
        {
            foreach (var i in Quest.Lab.IndicatorsKw.Indicators)
            {
                Is(i.low < i.pka && i.pka < i.high, i.name + ": pKa inside the range");
                var b = new Bench("indicators-kw", 2); var e = (Quest.Lab.IndicatorsKw)b.E; b.Pick("indicator", i.name);
                Is(e.Fraction < 0.05, i.name + " starts as HIn");
                double last = e.Fraction; bool turned = false;
                for (int k = 0; k < 10; k++) { b.Press("base").Wait(1); Is(e.Fraction >= last, "more In⁻ with each drop of base"); if (!turned && e.Fraction > 0.5) { turned = true; Is(e.Ph >= i.low && e.Ph <= i.high, $"{i.name} turns at pH {e.Ph}"); } last = e.Fraction; }
                Is(e.Fraction > 0.95, i.name + " ends as In⁻");
                b.Press("acid").Wait(1); Is(e.Fraction < last, "acid shifts it back to HIn");
            }
        });
        yield return ("indicators and Kw: hot water has a lower pH and stays neutral, and each titration has its indicator", () =>
        {
            var w = Quest.Lab.IndicatorsKw.Water; Is(w.Zip(w.Skip(1), (a, c) => a.kw < c.kw).All(x => x), "Kw rises with temperature");
            var b = new Bench("indicators-kw", 2); var e = (Quest.Lab.IndicatorsKw)b.E; b.Pick("part", "2 Kw and temperature");
            b.Pick("temp", "25 °C"); Is(Math.Abs(e.WaterPh - 7) < 0.01, "pH 7 at 25 °C");
            b.Pick("temp", "60 °C"); Is(e.WaterPh < 6.6 && e.WaterPh > 6.4, $"pH {e.WaterPh} at 60 °C");
            foreach (var t in Quest.Lab.IndicatorsKw.Titrations) { var i = Quest.Lab.IndicatorsKw.Indicators[t.best]; Is(t.equivalence >= i.low && t.equivalence <= i.high, t.pair); }
            for (int seed = 1; seed <= 20; seed++)
                foreach (var q in new Bench("indicators-kw", seed).E.Questions.Where(q => q.IsNumber))
                    foreach (var s in q.Slips) { double a = q.Answer(), v = s.Value(); Is(Math.Abs(v - a) > (q.Unit == "" ? 0.1 : Math.Abs(a) * 0.1), $"{q.Concept}: {s.Code}"); }
        });
    }
}
