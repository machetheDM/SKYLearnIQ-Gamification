using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Equations()
    {
        yield return ("organic-equations: every equation balances, and the minor product is an isomer of the major one", () =>
        {
            foreach (var (from, to, inorganic, others, type, minor) in OrganicEquations.AllEquations)
            {
                string In(string s) => s == OrganicEquations.None ? "" : s;
                var left = Atoms(from + " + " + In(inorganic)); var right = Atoms(to + " + " + In(others));
                foreach (var el in left.Keys.Union(right.Keys)) Is(left.TryGetValue(el, out var p) && right.TryGetValue(el, out var q) && p == q, $"{from} + {inorganic} → {to} + {others}: {el}");
                Is(OrganicNames.Get(from).Count("C") == OrganicNames.Get(to).Count("C"), $"{from} → {to}: C atoms");
                bool add = type.StartsWith("Addition"), take = type.StartsWith("Elimination");
                Is(add ? Unsaturated(from) && !Unsaturated(to) : take ? !Unsaturated(from) && Unsaturated(to) : !Unsaturated(from) && !Unsaturated(to), $"{from} → {to}: {type}");
                if (minor != null) Is(minor != to && OrganicNames.Get(minor).Formula == OrganicNames.Get(to).Formula, $"{minor} is an isomer of {to}");
            }
        });

        yield return ("organic-equations: each point has one right answer, and each mistake is marked on its own point", () =>
        {
            var b = new Bench("organic-equations", 3); var e = (OrganicEquations)b.E; var ids = new[] { "reactant", "inorganic", "condition", "product", "others" };
            b.Press("check"); Is(e.Message.StartsWith("Fill in"), e.Message);
            for (int k = 0; k < e.Rounds; k++)
            {
                var n = e.Now; string[] want = { OrganicNames.Condensed(n.from), n.inorganic, n.condition, OrganicNames.Condensed(n.to), n.others };
                for (int i = 0; i < 5; i++) Is(e.Controls.OfType<LabChoice>().First(c => c.Id == ids[i]).Options.Count(o => o == want[i]) == 1, $"{n.from}: {ids[i]} is offered once");
                void All() { for (int i = 0; i < 5; i++) b.Pick(ids[i], want[i]); }
                // A molecular formula costs the reactant point only.
                All(); b.Pick("reactant", OrganicNames.Get(n.from).Formula).Press("check");
                Is(e.Message.StartsWith("4 out of 5") && e.Message.Contains("molecular formula") && !e.Right[0] && e.Right.Skip(1).All(r => r), e.Message);
                if (n.minor != null) { All(); b.Pick("product", OrganicNames.Condensed(n.minor)).Press("check"); Is(e.Message.Contains("minor product") && !e.Right[3], e.Message); }
                if (n.twin != null) { All(); b.Pick("product", OrganicNames.Condensed(n.twin)).Press("check"); Is(e.Message.Contains("base") && !e.Right[3], e.Message); }
                if (n.condition == OrganicEquations.Dehydrate) { All(); b.Pick("inorganic", "H₂SO₄").Press("check"); Is(e.Message.Contains("catalyst") && !e.Right[1], e.Message); }
                if (n.others.Contains("+")) { All(); b.Pick("others", n.others.Split('+')[0].Trim()).Press("check"); Is(e.Message.Contains("water") && !e.Right[4], e.Message); }
                foreach (var o in e.Controls.OfType<LabChoice>().First(c => c.Id == "condition").Options.Where(o => o != n.condition)) { All(); b.Pick("condition", o).Press("check"); Is(!e.Right[2] && e.Right.Count(r => r) == 4, o); }
                All(); b.Press("check"); Is(e.Message.StartsWith("5 out of 5"), e.Message); b.Wait(0.1);
                // The equation fits on the card.
                foreach (var s in e.Scene.Signs.Where(s => s.Visible && Math.Abs(s.At.Y - 1.6) < 0.01)) Is(Math.Abs(s.At.X) + s.Wide / 2 < 5.3, $"{s.Text} fits");
                if (k < 3) { b.Record(); Is(b.E.Table.Rows.Last()[2].Text == "4 out of 5", b.E.Table.Rows.Last()[2].Text); }
                b.Press("next");
            }
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
    }
}
