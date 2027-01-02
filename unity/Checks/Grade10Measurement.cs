// Tests of the Grade 10 Measurement activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Measurement()
    {
        yield return ("water-tank-solids: an order is recorded only at its k, and the ratios are k³ and k²", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("water-tank-solids", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    int rows = b.E.Table.Rows.Count, hits = 0;
                    foreach (var k in new[] { 0.5, 1, 1.5, 2, 2.5, 3 }) { if (b.E.Table.Rows.Count > rows) break; b.Set("k", k); b.E.Record(); if (b.E.Table.Rows.Count > rows) hits++; }
                    Is(hits == 1, at + "order " + (round + 1)); var r = b.E.Table.Rows.Last(); double kk = r[2].Number;
                    Close(r[3].Number, kk * kk * kk, 1e-12, at + "volume ratio"); Close(r[4].Number, kk * kk, 1e-12, at + "area ratio");
                    string want = r[1].Text; double asked = NumbersList(want.Replace("an eighth", "0,125")).FirstOrDefault(); Close(want.Contains("volume") ? kk * kk * kk : kk * kk, asked, 1e-9, at + "the order: " + want);
                }
                b.E.Record(); Is(b.E.Table.Rows.Count == 3, at + "three orders");
            }
        });
        yield return ("water-tank-solids: the formulas agree with a solid built from slices", () =>
        {
            // a solid of revolution from thin slices, and a pyramid from square slices
            double Slices(Func<double, double> radius, double h, bool square) { int n = 20000; double v = 0; for (int i = 0; i < n; i++) { double y = (i + 0.5) / n * h, r = radius(y); v += (square ? r * r : Math.PI * r * r) * h / n; } return v; }
            Close(WaterTankSolids.Volume(0, 1.5, 2), Slices(_ => 1.5, 2, false), 1e-6, "cylinder");
            Close(WaterTankSolids.Volume(1, 1.5, 2), Slices(y => 1.5 * (1 - y / 2), 2, false), 1e-6, "cone");
            Close(WaterTankSolids.Volume(2, 1.5, 0), Slices(y => Math.Sqrt(Math.Max(0, 1.5 * 1.5 - (y - 1.5) * (y - 1.5))), 3, false), 1e-4, "sphere");
            Close(WaterTankSolids.Volume(3, 4, 3), Slices(y => 4 * (1 - y / 3), 3, true), 1e-6, "pyramid");
            Close(WaterTankSolids.Area(3, 6, 4), 36 + 4 * 0.5 * 6 * 5, 1e-9, "pyramid area with slant height 5");
            Close(WaterTankSolids.Area(1, 3, 4), Math.PI * 9 + Math.PI * 3 * 5, 1e-9, "cone area with slant height 5");
        });
        yield return ("water-tank-solids: the answers agree with the formulas, and every slip is marked wrong", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("water-tank-solids", seed); string at = $"seed {seed}: ";
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; List<double> N(string c) => NumbersList(b.Q(c).Ask);
                { var n = N("The volume of a cylinder"); Close(A("The volume of a cylinder"), Math.PI * n[0] * n[0] * n[1], 0.005, at + "cylinder"); }
                { var n = N("The surface area of a cylinder"); Close(A("The surface area of a cylinder"), 2 * Math.PI * n[0] * (n[0] + n[1]), 0.005, at + "cylinder area"); }
                { var n = N("The surface area of a cone"); double s = Math.Sqrt(n[0] * n[0] + n[1] * n[1]); Close(A("The surface area of a cone"), Math.PI * n[0] * (n[0] + s), 0.005, at + "cone area"); }
                { var n = N("The volume of a cone"); Close(A("The volume of a cone"), Math.PI * n[0] * n[0] * n[1] / 3, 0.005, at + "cone"); }
                { var n = N("The volume of a sphere"); Close(A("The volume of a sphere"), 4 * Math.PI * Math.Pow(n[0] / 2, 3) / 3, 0.005, at + "sphere"); }
                { var n = N("The surface area of a square pyramid"); double s = Math.Sqrt(n[2] * n[2] + n[0] * n[0] / 4); Close(A("The surface area of a square pyramid"), n[0] * n[0] + 2 * n[0] * s, 0.005, at + "pyramid"); }
                { var q = b.Q("Multiply every dimension by k"); var n = NumbersList(q.Ask.Replace("m³", "").Replace("m²", "")); Close(A(q.Concept), n[0] * Math.Pow(n[1], q.Ask.Contains("volume") ? 3 : 2), 1e-9, at + "scaled"); }
                { var n = N("A cylinder with a dome"); Close(A("A cylinder with a dome"), Math.PI * n[0] * n[0] * n[1] + 2 * Math.PI * Math.Pow(n[0], 3) / 3, 0.005, at + "silo"); }
            }
        });
    }
}
