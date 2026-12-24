using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A problem about a flow diagram. The diagram stands in front, and the chosen reaction plays above it, in space and on
    /// the page. A compound stays a letter, and the last part of a reaction stays hidden, until the question about it is closed.
    /// </summary>
    public abstract class OrganicDiagram : OrganicProblem
    {
        protected class Stage
        {
            public string From, To; public OrganicStructure[] Before, After, Other; public Func<string> Over;
            public Func<bool> Free = () => false;       // true shows the products even while the compound has no name yet
            public Func<bool> Held = () => false;       // true hides the products although the compound has a name
        }
        protected Stage[] stages;
        protected readonly Dictionary<string, (Func<string> name, Question by)> boxes = new Dictionary<string, (Func<string>, Question)>();
        protected OrganicMap map; internal OrganicReaction stage; protected LabChoice reaction, path; protected Sign title, wait;
        protected double Moment { get; private set; }
        protected bool Seen { get; private set; }
        int shown = -1; bool ready;
        protected const double Hold = 0.27;         // bonds are breaking, and nothing has formed yet

        protected static OrganicStructure M(string name, string code = null) => OrganicNames.Get(name, code);
        protected static OrganicStructure I(string code) => new OrganicStructure(code);

        /// <summary>Call after the stages and the map exist. Paths is null, or the names of two ways in which some reactions can go.</summary>
        protected void Set_(string[] paths = null)
        {
            Scene.Room = ""; Scene.Look(0, 3.75, 0, 15.6, 0, 4);
            OrganicArt.Card(Scene, 0, 3.15, 0, 10.4, 2.5);
            title = Scene.Label("", 0, 4.55, -0.3, 0.3, "1D4ED8"); wait = Scene.Label("", 0, 6.1, -0.3, 0.5, "B45309"); stage = new OrganicReaction(Scene);
            reaction = Choice("reaction", "Reaction", Enumerable.Range(1, stages.Length).Select(i => i.ToString()).ToArray(), () => Go(reaction.Index, 0, 0));
            if (paths != null) { path = Choice("path", "Path", paths, () => Go(reaction.Index, 0, 0)); path.Visible = () => stages[reaction.Index].Other != null; }
            Timeline(5, 1, "s", 1);
        }

        protected bool Known(string box) => boxes[box].by == null || boxes[box].by.Closed;
        bool Whole(Stage s) => s.Free() || Known(s.To) && !s.Held();

        /// <summary>Puts a reaction on the stage, and runs it from one part of its time to another.</summary>
        protected void Go(int i, double from, double to, string say = "", int way = -1)
        {
            reaction.Index = i; if (way >= 0) path.Index = way; var s = stages[i]; (to > from ? Run(() => from * End, () => to * End, say) : Freeze(() => from * End, say))();
            if (!Known(s.From)) Message = $"Compound {s.From} is still unknown. Answer question {boxes[s.From].by.Number} first, and then come back.";
            else if (say == "") Message = Whole(s) ? "Press Play to follow the atoms." : $"Press Play. The bonds that break turn orange. Answer question {boxes[s.To].by.Number} to see the rest.";
        }

        protected override void Pose(double dt)
        {
            clock += dt; int i = reaction.Index, way = path != null && stages[i].Other != null ? path.Index : 0; var s = stages[i]; bool known = Known(s.From);
            if (shown != 2 * i + way) { shown = 2 * i + way; ready = !known; stage.Load(s.Before, way == 1 ? s.Other : s.After, 9.6, 0.72, new V3(0, 3.1, -0.02), 9.9, 2.2, 0.66, 1.35); }
            if (known != ready) { stage.Visible = known; ready = known; }
            bool whole = Whole(s); double t = Now / End; if (!whole) t = Math.Min(t, Hold);
            stage.Pose(new V3(0, 6.15, 0), Rock(16, -12), t); Moment = t; Seen = known;
            title.Text = s.Over(); wait.Text = !known ? $"Compound {s.From} = ?" : !whole && t > Hold - 0.01 ? "What forms now?" : ""; wait.At = known ? new V3(2.8, 7.75, -0.3) : new V3(0, 6.1, -0.3); wait.Size = known ? 0.34 : 0.5;
            map.Light(i); foreach (var b in boxes) map.Name(b.Key, b.Value.by == null ? b.Key + ": " + b.Value.name() : Known(b.Key) ? b.Value.name() : b.Key);
        }
    }
}
